using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.ThuyLuc
{
    // Mục 4.2: DuLieuQuet → MangOng — gộp nút, tách chữ T / chữ thập, gộp hai tờ của một tầng, nối chỗ vẽ hở, gắn đầu phun, tủ họng, ống đứng nhiều tầng,
    // chữ DN + lan DN theo dãy ống, chọn nguồn (sprinkler + mạch họng riêng), đếm thành phần rời.
    public static class DungDoThi
    {
        static readonly int[] DN_HOP_LE = { 15, 20, 25, 32, 40, 50, 65, 80, 90, 100, 125, 150, 200, 250, 300, 350 };

        public static MangOng Dung(DuLieuQuet dq, DauVaoMang dv)
        {
            if (dv == null) dv = DauVaoMang.MacDinhQuet();
            try { return new BoDung(dq ?? new DuLieuQuet(), dv).Chay(); }
            catch (Exception ex)
            {
                // dữ liệu quét hỏng (tầng không có, số NaN…) ⇒ mạng rỗng + thông báo, không ném ra lệnh CAD
                MangOng m = new MangOng();
                if (dq != null) m.Tang.AddRange(dq.Tang);
                m.CanhBao.Add("Lỗi dựng mạng ống từ dữ liệu quét: " + ex.Message + " — kiểm tra bảng tầng / quét lại.");
                return m;
            }
        }

        // cao miệng họng mặc định khi chưa có tham số họng: QCVN 10 H.2.12 đọc từ JSON; thiếu file ⇒ giá trị mặc định của HongTl (cùng điều khoản)
        static double CaoVanMacDinh()
        {
            try { return Bang7336.CaoVanH212(); } catch (Exception) { return new HongTl().CaoVan; }
        }

        internal static int ChuanDn(int v)
        {
            if (v == 70) return 65;
            foreach (int d in DN_HOP_LE) if (d == v) return v;
            return 0;
        }

        // cấp cỡ để so chữ với layer; DN90 cùng cấp DN80
        static readonly int[] CAP_DN = { 15, 20, 25, 32, 40, 50, 65, 80, 100, 125, 150, 200, 250, 300, 350 };
        static int Lech(int a, int b) { return Math.Abs(Array.IndexOf(CAP_DN, a == 90 ? 80 : a) - Array.IndexOf(CAP_DN, b == 90 ? 80 : b)); }

        static bool KhacXa(int a, int b) { a = ChuanDn(a); b = ChuanDn(b); return a > 0 && b > 0 && Lech(a, b) >= 2; }

        class NutT { public int Tang; public bool Bo; /* đầu hở đã dời sang nút khác */ public double X, Y, Z; public LoaiNut Loai; public double K = double.NaN, ZDau = double.NaN; public int Huong; public string Handle = "", NguonK = ""; }
        class DoanT
        {
            public int A, B, Tang, Dn; public string NguonDn = "", Khoa = "", NguonZ = "";
            public double Kt = double.NaN, LCung = double.NaN, LCo = double.NaN; public bool OngDung, NhanhHong, Song = true;
            public string Ky = ""; /* chữ ký nét; thiếu thì tên layer */ public int To = 1; /* bit tờ bản vẽ có ống này */
            public DoanT Chep() { return (DoanT)MemberwiseClone(); }
        }

        class BoDung
        {
            DuLieuQuet dq; DauVaoMang dv; MangOng m = new MangOng();
            List<NutT> nut = new List<NutT>(); List<DoanT> doan = new List<DoanT>();
            Dictionary<long, List<int>> luoiGop = new Dictionary<long, List<int>>();   // ô cạnh csGop: gộp nút
            Dictionary<long, List<int>> luoiNut = new Dictionary<long, List<int>>();   // ô 1 m: tìm nút
            Dictionary<long, List<int>> luoiDoan = new Dictionary<long, List<int>>();  // ô 1 m: tìm đoạn
            Dictionary<long, int> capDoan = new Dictionary<long, int>();
            Dictionary<int, TangQuet> tangTheoChi = new Dictionary<int, TangQuet>();
            Dictionary<int, int> thuBacTang = new Dictionary<int, int>();             // chỉ số tầng → hạng theo CaoSan
            double csGop, dsNut;
            HashSet<string> daBao = new HashSet<string>();

            public BoDung(DuLieuQuet dq, DauVaoMang dv)
            {
                this.dq = dq; this.dv = dv;
                dsNut = dv.DsNut > 0 ? dv.DsNut : 0.05;
                csGop = Math.Max(dsNut, 0.01);
            }

            void Bao(string s) { if (daBao.Add(s)) m.CanhBao.Add(s); }

            public MangOng Chay()
            {
                ChuanBiTang();
                GopTo();
                NapDoan();
                TachGiao();
                TachChuT();
                DungLuoiDoan();
                NoiHo();
                GanDau();
                GanHong();
                GanOngDung();
                GanChuDn();
                LanDn();
                LanKyVaThang();
                DnOngDung();
                ChonNguon();
                return XuatMang();
            }

            // ---------- tầng ----------
            void ChuanBiTang()
            {
                m.Tang = dq.Tang;
                for (int i = 0; i < dq.Tang.Count; i++)
                {
                    TangQuet t = dq.Tang[i];
                    if (!tangTheoChi.ContainsKey(t.Chi)) tangTheoChi[t.Chi] = t;
                    if (double.IsNaN(t.CaoOng)) Bao(TenTang(t) + ": chưa nhập cao độ tim ống so với sàn — tạm lấy 0 m (nhập ở thẻ Tầng).");
                }
                List<TangQuet> s = new List<TangQuet>(dq.Tang);
                s.Sort(delegate(TangQuet a, TangQuet b) { return a.CaoSan.CompareTo(b.CaoSan); });
                for (int i = 0; i < s.Count; i++) thuBacTang[s[i].Chi] = i;
            }

            TangQuet Tang(int chi)
            {
                TangQuet t;
                if (tangTheoChi.TryGetValue(chi, out t)) return t;
                if (chi >= 0 && chi < dq.Tang.Count) return dq.Tang[chi];
                t = new TangQuet(); t.Chi = chi; t.Ten = (chi + 1).ToString();
                tangTheoChi[chi] = t;
                Bao("Tầng chỉ số " + chi + " không có trong bảng tầng — tạm cao độ sàn 0, tim ống 0.");
                return t;
            }

            int HangTang(int chi) { int h; return thuBacTang.TryGetValue(chi, out h) ? h : chi; }

            double CaoOng(TangQuet t) { return double.IsNaN(t.CaoOng) ? 0 : t.CaoOng; }

            double CaoTang(TangQuet t)
            {
                double tren = double.NaN;
                foreach (TangQuet u in dq.Tang)
                    if (u.CaoSan > t.CaoSan + 1e-9 && (double.IsNaN(tren) || u.CaoSan < tren)) tren = u.CaoSan;
                return double.IsNaN(tren) ? 3.0 : tren - t.CaoSan;   // tầng trên cùng: 3 m (mục 4.2 bước 1, quy ước plugin)
            }

            double ZDoan(TangQuet t, double z, string nguonZ, string khoa, bool tangCoNaN)
            {
                if (double.IsNaN(z)) return t.CaoSan + CaoOng(t);
                if (nguonZ == "z" && tangCoNaN)
                {
                    // tầng trộn ống Z thật với ống chưa có Z: hai loại chỉ nối được khi cùng cao độ tim ống
                    double dzMax = Math.Max(0.1, dsNut);
                    if (!dv.ZThatTuyetDoi && Math.Abs(z) < dzMax)
                    {
                        Bao("Ống " + khoa + ": Z thật " + SoVn.VietGon(z, 4) + " m ≈ 0 (thường do bắt điểm 3D) — coi như chưa có Z, lấy cao độ tim ống " + TenTang(t) + ".");
                        return t.CaoSan + CaoOng(t);
                    }
                    double zSan = dv.ZThatTuyetDoi ? z - t.CaoSan : z;
                    if (Math.Abs(zSan - CaoOng(t)) > dzMax)
                        Bao("Ống " + khoa + ": Z = " + SoVn.VietGon(zSan, 3) + " m so với sàn, khác cao độ tim ống " + TenTang(t) + " (" + SoVn.VietGon(CaoOng(t), 3) +
                            " m) — không nối với ống chưa có Z (sửa Z hoặc cao tim ống).");
                }
                if (nguonZ == "z")
                {
                    if (dv.ZThatTuyetDoi) return z;
                    if (z >= 0.5 * CaoTang(t)) Bao("Z thật có thể là cao độ TUYỆT ĐỐI: đổi TL_Z_THAT (đang hiểu Z so với sàn tầng).");
                }
                return t.CaoSan + z;
            }

            // ---------- hai tờ của cùng một tầng (sprinkler + họng) ----------
            const double LECH_TO = 0.45;     // m, quy ước plugin: ống vẽ lại trên tờ kia lệch song song tới đây vẫn là một ống
            static readonly MethodInfo CHEP = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);
            static T Ban<T>(T o) { return (T)CHEP.Invoke(o, null); }
            Dictionary<DoanTho, int> bitTo = new Dictionary<DoanTho, int>();

            // Tờ không có đầu phun, cùng cao sàn + cao tim ống với tờ khác ⇒ một tầng: mọi thứ chuyển sang tờ kia (bản chép, không sửa dữ liệu quét)
            void GopTo()
            {
                HashSet<int> coDau = new HashSet<int>(), coOng = new HashSet<int>();
                foreach (DauTho d in dq.Dau) coDau.Add(d.Tang);
                foreach (DoanTho d in dq.Doan) coOng.Add(d.Tang);
                Dictionary<int, int> ve = new Dictionary<int, int>();
                for (int i = dq.Tang.Count - 1; i >= 0; i--)
                {
                    TangQuet t = dq.Tang[i], nhan = null;
                    if (coDau.Contains(t.Chi) || !coOng.Contains(t.Chi)) continue;
                    foreach (TangQuet u in dq.Tang)
                    {
                        if (u.Chi == t.Chi || ve.ContainsKey(u.Chi) || !coOng.Contains(u.Chi) || Math.Abs(u.CaoSan - t.CaoSan) > 0.05 || Math.Abs(CaoOng(u) - CaoOng(t)) > 0.05) continue;
                        if (nhan == null || (coDau.Contains(u.Chi) && !coDau.Contains(nhan.Chi))) nhan = u;
                    }
                    if (nhan != null) ve[t.Chi] = nhan.Chi;
                }
                if (ve.Count == 0) return;
                DuLieuQuet g = Ban(dq);
                foreach (KeyValuePair<int, int> kv in ve)
                {
                    int tu = kv.Key, toi = kv.Value, gop;
                    List<DoanTho> chinh = g.Doan.FindAll(d => d.Tang == toi), phu = g.Doan.FindAll(d => d.Tang == tu).ConvertAll(d => Ban(d));
                    foreach (DoanTho d in phu) d.Tang = toi;
                    phu = GopOng(chinh, phu, 1 << (tu & 15), out gop);
                    List<DoanTho> ds = g.Doan.FindAll(d => d.Tang != tu); ds.AddRange(phu); g.Doan = ds;
                    g.Hong = g.Hong.ConvertAll(h => { if (h.Tang != tu) return h; h = Ban(h); h.Tang = toi; return h; });
                    g.Chu = g.Chu.ConvertAll(c => { if (c.Tang != tu) return c; c = Ban(c); c.Tang = toi; return c; });
                    List<OngDungTho> dung = g.OngDung.FindAll(o => o.Tang == toi);
                    g.OngDung = g.OngDung.FindAll(o => o.Tang != tu || !dung.Exists(p => HopTruc(o, p) && Kc(o.X, o.Y, p.X, p.Y) <= LECH_TO))
                        .ConvertAll(o => { if (o.Tang != tu) return o; o = Ban(o); o.Tang = toi; return o; });
                    Converter<double[], double[]> doi = p => { if (p == null || (int)p[2] != tu) return p; p = (double[])p.Clone(); p[2] = toi; return p; };
                    g.UngVienNguon = g.UngVienNguon.ConvertAll(doi); g.NguonThem = g.NguonThem.ConvertAll(doi); g.Nguon = doi(g.Nguon); g.NguonHong = doi(g.NguonHong);
                    TangQuet a = Tang(tu), b = Tang(toi);
                    Bao("Tờ «" + a.Ten + "» cùng cao sàn " + SoVn.VietGon(a.CaoSan, 2) + " m, cùng cao tim ống với «" + b.Ten + "»: coi là một tầng" + (gop > 0 ? ", gộp " + gop + " cạnh ống vẽ lại" : "") +
                        " — nếu là hai tầng khác nhau thì sửa cao sàn ở thẻ Tầng.");
                }
                dq = g;
            }

            // Bỏ quãng ống tờ phụ trùng (song song, lệch ≤ LECH_TO) ống tờ chính; đầu các ống còn lại dời sang ống tờ chính để không mất chỗ nối
            List<DoanTho> GopOng(List<DoanTho> chinh, List<DoanTho> phu, int bit, out int gop)
            {
                gop = 0;
                List<DoanTho> giu = new List<DoanTho>();
                List<KeyValuePair<DoanTho, List<double[]>>> trung = new List<KeyValuePair<DoanTho, List<double[]>>>();   // ống phụ + {a, b, chỉ số ống chính | −1 = quãng còn hở}
                List<KeyValuePair<DoanTho, bool>> dau = new List<KeyValuePair<DoanTho, bool>>();                       // đầu ống phải dời (true = đầu 1)
                foreach (DoanTho p in phu)
                {
                    double l = Kc(p.X1, p.Y1, p.X2, p.Y2); List<double[]> q = new List<double[]>();
                    if (l > dsNut && !p.BoQua && double.IsNaN(p.LCung))
                    {
                        double ux = (p.X2 - p.X1) / l, uy = (p.Y2 - p.Y1) / l;
                        for (int i = 0; i < chinh.Count; i++)
                        {
                            DoanTho c = chinh[i]; double lc = Kc(c.X1, c.Y1, c.X2, c.Y2);
                            if (c.BoQua || !double.IsNaN(c.LCung) || lc <= dsNut || KhacXa(c.Dn, p.Dn) || Math.Abs(ux * (c.Y2 - c.Y1) - uy * (c.X2 - c.X1)) > 0.1 * lc) continue;
                            double u1 = (c.X1 - p.X1) * ux + (c.Y1 - p.Y1) * uy, u2 = (c.X2 - p.X1) * ux + (c.Y2 - p.Y1) * uy;
                            double v1 = (c.Y1 - p.Y1) * ux - (c.X1 - p.X1) * uy, v2 = (c.Y2 - p.Y1) * ux - (c.X2 - p.X1) * uy;
                            double a = Math.Max(0, Math.Min(u1, u2)), b = Math.Min(l, Math.Max(u1, u2)), giua = v1 + (v2 - v1) * (0.5 * (a + b) - u1) / (u2 - u1);
                            if (b - a < Math.Min(LECH_TO, 0.5 * l) || Math.Abs(giua) > LECH_TO) continue;
                            // tờ phụ có ống khác sát ống chính hơn tại chỗ đó ⇒ ống chính là ống ấy, p là ống riêng đi cạnh
                            double mx = p.X1 + ux * 0.5 * (a + b) - uy * giua, my = p.Y1 + uy * 0.5 * (a + b) + ux * giua;
                            if (!phu.Exists(k => k != p && SatHon(k, mx, my, ux, uy, Math.Abs(giua) - dsNut))) q.Add(new double[] { a, b, i });
                        }
                    }
                    if (q.Count == 0) { giu.Add(p); dau.Add(new KeyValuePair<DoanTho, bool>(p, true)); dau.Add(new KeyValuePair<DoanTho, bool>(p, false)); continue; }
                    gop++;
                    q.Sort((x, y) => x[0].CompareTo(y[0]));
                    foreach (double[] c in q) { int cu; if (!bitTo.TryGetValue(chinh[(int)c[2]], out cu)) cu = 1 << (chinh[(int)c[2]].Tang & 15); bitTo[chinh[(int)c[2]]] = cu | bit; }
                    double den = 0; List<double[]> ho = new List<double[]>();
                    foreach (double[] c in q) { if (c[0] - den > LECH_TO) ho.Add(new double[] { den, c[0], -1 }); den = Math.Max(den, c[1]); }
                    if (l - den > LECH_TO) ho.Add(new double[] { den, l, -1 });
                    trung.Add(new KeyValuePair<DoanTho, List<double[]>>(p, q)); q.AddRange(ho);
                    foreach (double[] h in ho)
                    {
                        DoanTho d = Ban(p); giu.Add(d);
                        double ux = (p.X2 - p.X1) / l, uy = (p.Y2 - p.Y1) / l;
                        if (h[0] > 0) { d.X1 = p.X1 + ux * h[0]; d.Y1 = p.Y1 + uy * h[0]; Chieu(chinh, q, h[0], ref d.X1, ref d.Y1); } else dau.Add(new KeyValuePair<DoanTho, bool>(d, true));
                        if (h[1] < l) { d.X2 = p.X1 + ux * h[1]; d.Y2 = p.Y1 + uy * h[1]; Chieu(chinh, q, h[1], ref d.X2, ref d.Y2); } else dau.Add(new KeyValuePair<DoanTho, bool>(d, false));
                    }
                }
                // mẩu đầu ≤ LECH_TO của ống bị gộp bỏ đi thì không sao, trừ khi đó là chỗ nó rẽ ra từ giữa một ống còn giữ
                foreach (KeyValuePair<DoanTho, List<double[]>> t in trung)
                    foreach (bool dau1 in new bool[] { true, false })
                    {
                        DoanTho p = t.Key; double l = Kc(p.X1, p.Y1, p.X2, p.Y2), x = dau1 ? p.X1 : p.X2, y = dau1 ? p.Y1 : p.Y2, u = dau1 ? 0 : l, cx = x, cy = y;
                        if (t.Value.Exists(h => u >= h[0] - dsNut && u <= h[1] + dsNut)) continue;
                        if (!giu.Exists(k => CachDoan(k, x, y) <= dsNut && Kc(k.X1, k.Y1, x, y) > dsNut && Kc(k.X2, k.Y2, x, y) > dsNut)) continue;
                        Chieu(chinh, t.Value, u, ref cx, ref cy);
                        DoanTho d = Ban(p); d.X1 = cx; d.Y1 = cy; d.X2 = x; d.Y2 = y; giu.Add(d);
                    }
                foreach (DoanTho d in giu) bitTo[d] = bit;
                foreach (KeyValuePair<DoanTho, bool> e in dau)
                {
                    double x = e.Value ? e.Key.X1 : e.Key.X2, y = e.Value ? e.Key.Y1 : e.Key.Y2;
                    foreach (KeyValuePair<DoanTho, List<double[]>> t in trung)
                    {
                        DoanTho p = t.Key; double l = Kc(p.X1, p.Y1, p.X2, p.Y2), ux = (p.X2 - p.X1) / l, uy = (p.Y2 - p.Y1) / l;
                        double u = (x - p.X1) * ux + (y - p.Y1) * uy;
                        if (u < -dsNut || u > l + dsNut || Math.Abs((y - p.Y1) * ux - (x - p.X1) * uy) > dsNut) continue;
                        if (t.Value.Exists(h => h[2] < 0 && (u >= h[0] || h[0] <= 0) && (u <= h[1] || h[1] >= l))) continue;
                        Chieu(chinh, t.Value, u, ref x, ref y);
                        if (e.Value) { e.Key.X1 = x; e.Key.Y1 = y; } else { e.Key.X2 = x; e.Key.Y2 = y; }
                        break;
                    }
                }
                return giu;
            }

            static double CachDoan(DoanTho k, double x, double y)
            {
                double rx = k.X2 - k.X1, ry = k.Y2 - k.Y1, t = Math.Max(0, Math.Min(1, ((x - k.X1) * rx + (y - k.Y1) * ry) / Math.Max(1e-12, rx * rx + ry * ry)));
                return Kc(k.X1 + t * rx, k.Y1 + t * ry, x, y);
            }

            // ống k song song (ux, uy) đi qua cách (x, y) dưới r
            static bool SatHon(DoanTho k, double x, double y, double ux, double uy, double r)
            {
                double rx = k.X2 - k.X1, ry = k.Y2 - k.Y1, l2 = rx * rx + ry * ry;
                if (r <= 0 || l2 < 1e-9 || Math.Abs(ux * ry - uy * rx) > 0.1 * Math.Sqrt(l2)) return false;
                double t = ((x - k.X1) * rx + (y - k.Y1) * ry) / l2;
                return t >= 0 && t <= 1 && Kc(k.X1 + t * rx, k.Y1 + t * ry, x, y) < r;
            }

            // (x, y) ở vị trí u trên ống phụ ⇒ điểm gần nhất trên ống chính trùng với nó tại đó
            void Chieu(List<DoanTho> chinh, List<double[]> q, double u, ref double x, ref double y)
            {
                DoanTho c = null; double tot = double.MaxValue;
                foreach (double[] h in q) if (h[2] >= 0) { double d = Math.Max(0, Math.Max(h[0] - u, u - h[1])); if (d < tot) { tot = d; c = chinh[(int)h[2]]; } }
                double rx = c.X2 - c.X1, ry = c.Y2 - c.Y1, t = Math.Max(0, Math.Min(1, ((x - c.X1) * rx + (y - c.Y1) * ry) / (rx * rx + ry * ry)));
                x = c.X1 + t * rx; y = c.Y1 + t * ry;
            }

            // ---------- bước 1–2: đoạn + gộp nút ----------
            static long Khoa(int tang, long ix, long iy) { return ((long)(tang & 0xFFFF) << 48) ^ ((ix & 0xFFFFFF) << 24) ^ (iy & 0xFFFFFF); }

            int LayNut(int tang, double x, double y, double z)
            {
                long ix = (long)Math.Floor(x / csGop), iy = (long)Math.Floor(y / csGop);
                int tot = -1; double dTot = double.MaxValue;
                for (long a = ix - 1; a <= ix + 1; a++)
                    for (long b = iy - 1; b <= iy + 1; b++)
                    {
                        List<int> ds;
                        if (!luoiGop.TryGetValue(Khoa(tang, a, b), out ds)) continue;
                        foreach (int i in ds)
                        {
                            NutT n = nut[i];
                            if (n.Tang != tang) continue;
                            double d = Math.Sqrt(Sq(n.X - x) + Sq(n.Y - y) + Sq(n.Z - z));
                            if (d <= dsNut && d < dTot) { dTot = d; tot = i; }
                        }
                    }
                if (tot >= 0) return tot;
                return TaoNut(tang, x, y, z);
            }

            int TaoNut(int tang, double x, double y, double z)
            {
                NutT n = new NutT(); n.Tang = tang; n.X = x; n.Y = y; n.Z = z; n.Loai = LoaiNut.Thuong;
                nut.Add(n);
                int id = nut.Count - 1;
                long k = Khoa(tang, (long)Math.Floor(x / csGop), (long)Math.Floor(y / csGop));
                List<int> ds;
                if (!luoiGop.TryGetValue(k, out ds)) { ds = new List<int>(); luoiGop[k] = ds; }
                ds.Add(id);
                ThemLuoiNut(id);
                return id;
            }

            void ThemLuoiNut(int id)
            {
                NutT n = nut[id];
                long k = Khoa(n.Tang, (long)Math.Floor(n.X), (long)Math.Floor(n.Y));
                List<int> ds;
                if (!luoiNut.TryGetValue(k, out ds)) { ds = new List<int>(); luoiNut[k] = ds; }
                ds.Add(id);
            }

            List<string> chong = new List<string>();
            int ThemDoan(DoanT d)
            {
                if (d.A == d.B) return -1;
                long k = (long)Math.Min(d.A, d.B) * 10000000L + Math.Max(d.A, d.B);
                int cu;
                if (capDoan.TryGetValue(k, out cu) && doan[cu].Song)
                {
                    // hai ống vẽ đè nhau: nước đi ống lớn
                    string bo = d.Khoa; if (d.Dn > doan[cu].Dn && doan[cu].Dn > 0) { bo = doan[cu].Khoa; doan[cu] = d; }
                    if (!chong.Contains(bo)) chong.Add(bo);
                    return -1;
                }
                doan.Add(d);
                capDoan[k] = doan.Count - 1;
                return doan.Count - 1;
            }

            void NapDoan()
            {
                HashSet<int> tangCoNaN = new HashSet<int>();
                foreach (DoanTho d in dq.Doan) if (!d.BoQua && (double.IsNaN(d.Z1) || double.IsNaN(d.Z2))) tangCoNaN.Add(d.Tang);
                foreach (DoanTho d in dq.Doan)
                {
                    if (d.BoQua) continue;
                    TangQuet t = Tang(d.Tang);
                    bool tron = tangCoNaN.Contains(d.Tang);
                    double z1 = ZDoan(t, d.Z1, d.NguonZ, d.Khoa, tron), z2 = ZDoan(t, d.Z2, d.NguonZ, d.Khoa, tron);
                    double l = !double.IsNaN(d.LCung) ? d.LCung : Math.Sqrt(Sq(d.X2 - d.X1) + Sq(d.Y2 - d.Y1) + Sq(z2 - z1));
                    if (l < dsNut) continue;
                    DoanT s = new DoanT();
                    s.A = LayNut(d.Tang, d.X1, d.Y1, z1); s.B = LayNut(d.Tang, d.X2, d.Y2, z2);
                    s.Tang = d.Tang; s.Dn = ChuanDn(d.Dn); s.NguonDn = s.Dn > 0 ? d.NguonDn : ""; s.Khoa = d.Khoa; s.NguonZ = d.NguonZ;
                    s.Kt = d.KtGhiDe; s.LCung = d.LCung; s.Ky = string.IsNullOrEmpty(d.Ky) ? d.Layer ?? "" : d.Ky;
                    if (!bitTo.TryGetValue(d, out s.To)) s.To = 1 << (d.Tang & 15);
                    ThemDoan(s);
                }
            }

            // ---------- bước 3: chữ thập (tạo nút tại giao) rồi tách chữ T ----------
            void DangKyDoan(Dictionary<long, List<int>> luoi, int i, double dem)
            {
                DoanT s = doan[i];
                DuyetO(nut[s.A], nut[s.B], dem, delegate(long x, long y)
                {
                    if (++soO > O_TOI_DA)
                        throw new InvalidOperationException("lưới tìm ống vượt " + O_TOI_DA + " ô 1 m — ống dài bất thường: kiểm đơn vị bản vẽ (INSUNITS) / hệ số đổi ra m");
                    long k = Khoa(s.Tang, x, y);
                    List<int> ds;
                    if (!luoi.TryGetValue(k, out ds)) { ds = new List<int>(); luoi[k] = ds; }
                    ds.Add(i);
                });
            }
            long soO;
            const long O_TOI_DA = 1000000;   // chặn bộ nhớ (quy ước plugin, ~100 MB): ~1000 km ống thật mới chạm ⇒ chạm là đơn vị sai

            // ô 1 m mà đoạn ab (nới dem) đi qua: quét từng cột x, mỗi cột chỉ dải y của phần đoạn trong cột ⇒ O(Lx + Ly), không phải O(Lx·Ly) của hộp bao
            static void DuyetO(NutT a, NutT b, double dem, Action<long, long> f)
            {
                double xa = Math.Min(a.X, b.X), xb = Math.Max(a.X, b.X), rx = b.X - a.X, ry = b.Y - a.Y;
                long x0 = (long)Math.Floor(xa - dem), x1 = (long)Math.Floor(xb + dem);
                for (long x = x0; x <= x1; x++)
                {
                    double ya, yb;
                    if (Math.Abs(rx) < 1e-12) { ya = Math.Min(a.Y, b.Y); yb = Math.Max(a.Y, b.Y); }
                    else
                    {
                        double u0 = Math.Max(xa, x - dem), u1 = Math.Min(xb, x + 1 + dem);
                        double p = a.Y + (u0 - a.X) / rx * ry, q = a.Y + (u1 - a.X) / rx * ry;
                        ya = Math.Min(p, q); yb = Math.Max(p, q);
                    }
                    long y0 = (long)Math.Floor(ya - dem), y1 = (long)Math.Floor(yb + dem);
                    for (long y = y0; y <= y1; y++) f(x, y);
                }
            }

            void TachGiao()
            {
                if (!dv.NoiGiao) return;
                Dictionary<long, List<int>> luoi = new Dictionary<long, List<int>>();
                int soDoan = doan.Count;
                for (int i = 0; i < soDoan; i++) if (doan[i].Song) DangKyDoan(luoi, i, 0);
                HashSet<long> daXet = new HashSet<long>(); List<string> vuot = new List<string>();
                double dzMax = Math.Max(0.1, dsNut);
                Dictionary<string, List<int>> cap = new Dictionary<string, List<int>>(StringComparer.Ordinal);   // nét ⇒ các ống lớn hơn nó ≥ 2 cấp có đầu mút của nó nằm trên
                for (int i = 0; i < soDoan; i++)
                {
                    DoanT s = doan[i]; if (!s.Song || s.Dn == 0) continue;
                    foreach (int u in new int[] { s.A, s.B })
                    {
                        List<int> ds; NutT n = nut[u];
                        for (int o = 0; o < 9; o++)
                        {
                            if (!luoi.TryGetValue(Khoa(s.Tang, (long)Math.Floor(n.X + (o % 3 - 1) * dsNut), (long)Math.Floor(n.Y + (o / 3 - 1) * dsNut)), out ds)) continue;
                            foreach (int j in ds)
                            {
                                if (doan[j].Dn < s.Dn || !KhacXa(doan[j].Dn, s.Dn) || (doan[j].To & s.To) == 0) continue;
                                NutT a = nut[doan[j].A], b = nut[doan[j].B]; double rx = b.X - a.X, ry = b.Y - a.Y, t = Math.Max(0, Math.Min(1, ((n.X - a.X) * rx + (n.Y - a.Y) * ry) / Math.Max(1e-12, rx * rx + ry * ry)));
                                if (Kc(a.X + t * rx, a.Y + t * ry, n.X, n.Y) > dsNut || Math.Abs(a.Z + t * (b.Z - a.Z) - n.Z) > dzMax) continue;
                                List<int> c; if (!cap.TryGetValue(Net(s.Khoa), out c)) cap[Net(s.Khoa)] = c = new List<int>();
                                c.Add(j);
                            }
                        }
                    }
                }
                foreach (List<int> ds in luoi.Values)
                    for (int p = 0; p < ds.Count; p++)
                        for (int q = p + 1; q < ds.Count; q++)
                        {
                            int i = Math.Min(ds[p], ds[q]), j = Math.Max(ds[p], ds[q]);
                            if (!daXet.Add((long)i * 10000000L + j)) continue;
                            DoanT s1 = doan[i], s2 = doan[j];
                            if (s1.Tang != s2.Tang || s1.A == s2.A || s1.A == s2.B || s1.B == s2.A || s1.B == s2.B) continue;
                            if ((s1.To & s2.To) == 0) continue;     // ống họng vẽ trên tờ riêng cắt ngang ống nhánh sprinkler: hai ống khác nhau
                            if ((s1.NguonZ == "xdata" || s2.NguonZ == "xdata") && s1.NguonZ != s2.NguonZ) continue;
                            NutT a = nut[s1.A], b = nut[s1.B], c = nut[s2.A], d = nut[s2.B];
                            double rx = b.X - a.X, ry = b.Y - a.Y, sx = d.X - c.X, sy = d.Y - c.Y;
                            double den = rx * sy - ry * sx;
                            if (Math.Abs(den) < 1e-12) continue;
                            double t = ((c.X - a.X) * sy - (c.Y - a.Y) * sx) / den;
                            double u = ((c.X - a.X) * ry - (c.Y - a.Y) * rx) / den;
                            if (t <= 0 || t >= 1 || u <= 0 || u >= 1) continue;
                            double x = a.X + t * rx, y = a.Y + t * ry;
                            double l1 = Math.Sqrt(rx * rx + ry * ry), l2 = Math.Sqrt(sx * sx + sy * sy);
                            if (t * l1 <= dsNut || (1 - t) * l1 <= dsNut || u * l2 <= dsNut || (1 - u) * l2 <= dsNut) continue;
                            double z1 = a.Z + t * (b.Z - a.Z), z2 = c.Z + u * (d.Z - c.Z);
                            if (Math.Abs(z1 - z2) > dzMax) continue;
                            // ống nhỏ đã lấy nước ở đầu mút từ ống lớn khác: chỗ cắt này là nó đi vượt qua, không phải tê
                            int nho = !KhacXa(s1.Dn, s2.Dn) ? -1 : s1.Dn < s2.Dn ? i : j; List<int> tu;
                            if (nho >= 0 && cap.TryGetValue(Net(doan[nho].Khoa), out tu) && tu.Exists(k => k != i && k != j)) { NutT v = new NutT(); v.Tang = s1.Tang; v.X = x; v.Y = y; vuot.Add(Cho(v)); continue; }
                            LayNut(s1.Tang, x, y, 0.5 * (z1 + z2));
                        }
                if (vuot.Count > 0) Bao(vuot.Count + " chỗ ống nhỏ vượt qua ống lớn (nhỏ hơn ≥ 2 cấp, đã lấy nước ở đầu mút từ ống lớn khác): không nối, tại " + Ke(vuot) + " — nếu là tê thì tách ống nhỏ tại chỗ giao.");
            }

            void TachChuT()
            {
                double dzMax = Math.Max(0.1, dsNut);
                int soDoan = doan.Count;
                for (int i = 0; i < soDoan; i++)
                {
                    DoanT s = doan[i];
                    if (!s.Song) continue;
                    NutT a = nut[s.A], b = nut[s.B];
                    double rx = b.X - a.X, ry = b.Y - a.Y, l2 = rx * rx + ry * ry;
                    if (l2 <= 0) continue;
                    double l = Math.Sqrt(l2);
                    List<double[]> cat = new List<double[]>();   // {t, nút}
                    DuyetO(a, b, dsNut, delegate(long x, long y)
                    {
                        List<int> ds;
                        if (!luoiNut.TryGetValue(Khoa(s.Tang, x, y), out ds)) return;
                        foreach (int ni in ds)
                        {
                            if (ni == s.A || ni == s.B) continue;
                            NutT n = nut[ni];
                            if (n.Tang != s.Tang) continue;
                            double t = ((n.X - a.X) * rx + (n.Y - a.Y) * ry) / l2;
                            if (t <= 0 || t >= 1 || t * l <= dsNut || (1 - t) * l <= dsNut) continue;
                            double d = Math.Sqrt(Sq(a.X + t * rx - n.X) + Sq(a.Y + t * ry - n.Y));
                            if (d > dsNut) continue;
                            if (Math.Abs(a.Z + t * (b.Z - a.Z) - n.Z) > dzMax) continue;
                            bool co = false;
                            foreach (double[] c in cat) if ((int)c[1] == ni) co = true;
                            if (!co) cat.Add(new double[] { t, ni });
                        }
                    });
                    if (cat.Count == 0) continue;
                    cat.Sort(delegate(double[] p, double[] q) { return p[0].CompareTo(q[0]); });
                    TachNhieu(i, cat);
                }
            }

            // tách đoạn i tại các nút đã sắp theo tham số t (đoạn con giữ Dn, NguonDn, Khoa, Kt; LCung chia theo tỉ lệ dây)
            List<int> TachNhieu(int i, List<double[]> cat)
            {
                DoanT s = doan[i];
                s.Song = false;
                long kc = (long)Math.Min(s.A, s.B) * 10000000L + Math.Max(s.A, s.B);
                capDoan.Remove(kc);
                List<int> moi = new List<int>();
                int truoc = s.A; double tTruoc = 0;
                for (int k = 0; k <= cat.Count; k++)
                {
                    int sau = k < cat.Count ? (int)cat[k][1] : s.B;
                    double tSau = k < cat.Count ? cat[k][0] : 1;
                    DoanT c = s.Chep(); c.Song = true;
                    c.A = truoc; c.B = sau;
                    if (!double.IsNaN(s.LCung)) c.LCung = s.LCung * (tSau - tTruoc);
                    int id = ThemDoan(c);
                    if (id >= 0) moi.Add(id);
                    truoc = sau; tTruoc = tSau;
                }
                return moi;
            }

            // ---------- tìm điểm gần nhất trên mạng ----------
            void DungLuoiDoan()
            {
                luoiDoan.Clear();
                for (int i = 0; i < doan.Count; i++) if (doan[i].Song && !doan[i].OngDung && !doan[i].NhanhHong) DangKyDoan(luoiDoan, i, 0);
            }

            // điểm 1 (cách d1) gần hơn điểm 0 (cách d0); cách đều ⇒ toạ độ nhỏ hơn, không theo thứ tự vẽ
            static bool GanHon(double d1, double x1, double y1, double d0, double x0, double y0)
            {
                if (Math.Abs(d1 - d0) > TriSoTl.HOA) return d1 < d0;
                return x1 < x0 - TriSoTl.HOA || (x1 <= x0 + TriSoTl.HOA && y1 < y0 - TriSoTl.HOA);
            }

            // trả nút gần nhất (≤ r, khoảng cách bằng) đã gắn vào mạng; tách đoạn nếu cần; −1 nếu không có. chiXem: chỉ đo, không tách
            int GanVao(int tang, double x, double y, double r, bool chiXem, out double kc)
            {
                kc = double.MaxValue;
                int nTot = -1, sTot = -1; double tTot = 0, xTot = 0, yTot = 0;
                long x0 = (long)Math.Floor(x - r), x1 = (long)Math.Floor(x + r), y0 = (long)Math.Floor(y - r), y1 = (long)Math.Floor(y + r);
                for (long gx = x0; gx <= x1; gx++)
                    for (long gy = y0; gy <= y1; gy++)
                    {
                        List<int> ds;
                        if (luoiDoan.TryGetValue(Khoa(tang, gx, gy), out ds))
                            foreach (int i in ds)
                            {
                                DoanT s = doan[i];
                                if (!s.Song || s.Tang != tang) continue;
                                NutT a = nut[s.A], b = nut[s.B];
                                double rx = b.X - a.X, ry = b.Y - a.Y, l2 = rx * rx + ry * ry;
                                double t = l2 > 0 ? Math.Max(0, Math.Min(1, ((x - a.X) * rx + (y - a.Y) * ry) / l2)) : 0;
                                double cx = a.X + t * rx, cy = a.Y + t * ry, d = Math.Sqrt(Sq(cx - x) + Sq(cy - y));
                                if (GanHon(d, cx, cy, kc, xTot, yTot)) { kc = d; xTot = cx; yTot = cy; sTot = i; tTot = t; nTot = -1; }
                            }
                        if (luoiNut.TryGetValue(Khoa(tang, gx, gy), out ds))
                            foreach (int ni in ds)
                            {
                                NutT n = nut[ni];
                                if (n.Tang != tang || n.Bo || n.Loai == LoaiNut.Hong) continue;
                                double d = Math.Sqrt(Sq(n.X - x) + Sq(n.Y - y));
                                if (GanHon(d, n.X, n.Y, kc, xTot, yTot)) { kc = d; xTot = n.X; yTot = n.Y; nTot = ni; sTot = -1; }
                            }
                    }
                if (kc > r) return -1;
                if (nTot >= 0) return nTot;
                DoanT sd = doan[sTot];
                NutT na = nut[sd.A], nb = nut[sd.B];
                double px = na.X + tTot * (nb.X - na.X), py = na.Y + tTot * (nb.Y - na.Y), pz = na.Z + tTot * (nb.Z - na.Z);
                double la = Math.Sqrt(Sq(na.X - px) + Sq(na.Y - py)), lb = Math.Sqrt(Sq(nb.X - px) + Sq(nb.Y - py));
                if (la <= dsNut) return sd.A;
                if (lb <= dsNut) return sd.B;
                if (chiXem) return sd.A;
                int moi = TaoNut(tang, px, py, pz);
                List<double[]> cat = new List<double[]>();
                cat.Add(new double[] { tTot, moi });
                foreach (int id in TachNhieu(sTot, cat)) DangKyDoan(luoiDoan, id, 0);
                return moi;
            }

            // ---------- nối chỗ vẽ hở (cự ly: quy ước plugin) ----------
            const double HO_DAU = 0.3, HO_VAN = 0.5, HO_THAN = 0.2, HO_NGANG = 0.05;   // m: tới tâm đầu phun, qua van, tới thân ống kia; lệch ngang

            // chỗ (x, y) trên mạng (tách ống nếu cần) hoặc nút mới
            int NutTaiCho(int tang, double x, double y, double z)
            {
                double kc; int j = GanVao(tang, x, y, dsNut, false, out kc);
                return j >= 0 && Math.Abs(nut[j].Z - z) <= Math.Max(0.1, dsNut) ? j : TaoNut(tang, x, y, z);
            }

            // dời đầu ống hở i tới nút j; mẩu cụt i–j thì bỏ
            bool NoiVe(int i, int j)
            {
                NutT n = nut[i]; List<int> ds;
                if (i == j || !luoiDoan.TryGetValue(Khoa(n.Tang, (long)Math.Floor(n.X), (long)Math.Floor(n.Y)), out ds)) return false;
                int k = ds.FindIndex(x => doan[x].Song && (doan[x].A == i || doan[x].B == i));
                if (k < 0) return false;
                DoanT s = doan[ds[k]], c = s.Chep();
                s.Song = false; capDoan.Remove((long)Math.Min(s.A, s.B) * 10000000L + Math.Max(s.A, s.B)); n.Bo = true;
                if (c.A == i) c.A = j; else c.B = j;
                if (c.A == c.B) return true;
                if (!double.IsNaN(c.LCung)) c.LCung += Kc(n.X, n.Y, nut[j].X, nut[j].Y);
                int id = ThemDoan(c); if (id >= 0) DangKyDoan(luoiDoan, id, 0);
                return true;
            }

            void NoiHo()
            {
                List<int>[] ke = KeNut(); double dzMax = Math.Max(0.1, dsNut);
                List<int> ho = new List<int>(); Dictionary<int, double[]> huong = new Dictionary<int, double[]>(); Dictionary<int, string> ky = new Dictionary<int, string>();
                for (int i = 0; i < nut.Count; i++)
                {
                    if (ke[i].Count != 1) continue;
                    DoanT s = doan[ke[i][0]]; NutT a = nut[s.A == i ? s.B : s.A], n = nut[i]; double l = Kc(a.X, a.Y, n.X, n.Y);
                    if (l < 1e-9 || !double.IsNaN(s.LCung)) continue;
                    ho.Add(i); huong[i] = new double[] { (n.X - a.X) / l, (n.Y - a.Y) / l }; ky[i] = s.Ky;
                }
                // ống cắt ở mép ký hiệu đầu phun ⇒ kéo tới tâm (hai nửa hai bên ký hiệu nối lại). shortcut: duyệt đầu hở × đầu phun, lưới ô khi bản vẽ quá ~10 000 đầu
                List<string> keo = new List<string>(), noi = new List<string>(); HashSet<int> coDau = new HashSet<int>();
                foreach (int i in ho)
                {
                    NutT n = nut[i]; double[] u = huong[i]; DauTho tot = null; double dTot = HO_DAU;
                    foreach (DauTho d in dq.Dau)
                    {
                        double dx = d.X - n.X, dy = d.Y - n.Y;
                        if (d.Tang != n.Tang || Math.Abs(dx) > dv.DsDau || Math.Abs(dy) > dv.DsDau) continue;
                        coDau.Add(i);
                        double doc = dx * u[0] + dy * u[1];
                        if (doc > 1e-6 && doc <= dTot && Math.Abs(dx * u[1] - dy * u[0]) <= HO_NGANG) { dTot = doc; tot = d; }
                    }
                    if (tot != null && NoiVe(i, NutTaiCho(n.Tang, tot.X, tot.Y, n.Z)) && dTot > dsNut) keo.Add(Cho(n));
                }
                // ống cắt ở mép ký hiệu ống đứng ⇒ tâm trục
                foreach (OngDungTho o in dq.OngDung)
                    foreach (int i in ho)
                    {
                        NutT n = nut[i];
                        if (n.Bo || !(o.R > 0) || n.Tang != o.Tang || Kc(n.X, n.Y, o.X, o.Y) > Math.Min(o.R, HO_DAU) + dsNut) continue;
                        NoiVe(i, NutTaiCho(n.Tang, o.X, o.Y, n.Z)); coDau.Add(i);
                    }
                ho.RemoveAll(i => nut[i].Bo || coDau.Contains(i));
                // đầu ống dừng ngay trước thân ống kia
                foreach (int i in ho)
                {
                    NutT n = nut[i]; double[] u = huong[i]; double tTot = HO_THAN + 1e-9;
                    HashSet<int> gan = new HashSet<int>(); List<int> ds;
                    foreach (double t in new double[] { 0, 0.5 * HO_THAN, HO_THAN })
                        if (luoiDoan.TryGetValue(Khoa(n.Tang, (long)Math.Floor(n.X + t * u[0]), (long)Math.Floor(n.Y + t * u[1])), out ds)) gan.UnionWith(ds);
                    foreach (int k in gan)
                    {
                        DoanT s = doan[k]; if (!s.Song || s.A == i || s.B == i) continue;
                        NutT a = nut[s.A], b = nut[s.B]; double sx = b.X - a.X, sy = b.Y - a.Y, l = Math.Sqrt(sx * sx + sy * sy), den = u[0] * sy - u[1] * sx;
                        if (l < 1e-9 || Math.Abs(den) < 0.3 * l) continue;
                        double t = ((a.X - n.X) * sy - (a.Y - n.Y) * sx) / den, w = ((a.X - n.X) * u[1] - (a.Y - n.Y) * u[0]) / den;
                        if (t > 0 && t < tTot && w * l >= -dsNut && (w - 1) * l <= dsNut && Math.Abs(a.Z + Math.Max(0, Math.Min(1, w)) * (b.Z - a.Z) - n.Z) <= dzMax) tTot = t;
                    }
                    if (tTot <= HO_THAN && NoiVe(i, NutTaiCho(n.Tang, n.X + tTot * u[0], n.Y + tTot * u[1], n.Z))) noi.Add(Cho(n));
                }
                // hai đầu hở đối nhau, thẳng hàng, cùng chữ ký: nét ngắt tại van / công tắc dòng chảy
                List<double[]> cap = new List<double[]>(); Dictionary<long, List<int>> luoiHo = new Dictionary<long, List<int>>(); // ô cạnh HO_VAN
                Func<int, int, int, long> oHo = delegate(int i, int dx, int dy) { return Khoa(nut[i].Tang, (long)Math.Floor(nut[i].X / HO_VAN) + dx, (long)Math.Floor(nut[i].Y / HO_VAN) + dy); };
                for (int p = 0; p < ho.Count; p++) { List<int> ds; if (!luoiHo.TryGetValue(oHo(ho[p], 0, 0), out ds)) luoiHo[oHo(ho[p], 0, 0)] = ds = new List<int>(); ds.Add(p); }
                for (int p = 0; p < ho.Count; p++)
                {
                    List<int> gan = new List<int>(), ds;
                    for (int o = 0; o < 9; o++) if (luoiHo.TryGetValue(oHo(ho[p], o % 3 - 1, o / 3 - 1), out ds)) foreach (int q in ds) if (q > p) gan.Add(q);
                    gan.Sort(); // theo thứ tự đầu hở: cặp cách đều nhau không đổi theo ô lưới
                    foreach (int q in gan)
                    {
                        NutT a = nut[ho[p]], b = nut[ho[q]]; double dx = b.X - a.X, dy = b.Y - a.Y, d = Math.Sqrt(dx * dx + dy * dy);
                        if (a.Bo || b.Bo || a.Tang != b.Tang || d > HO_VAN || Math.Abs(a.Z - b.Z) > dzMax || ky[ho[p]] != ky[ho[q]]) continue;
                        double[] u = huong[ho[p]], v = huong[ho[q]];
                        if (u[0] * v[0] + u[1] * v[1] > -0.99 || dx * u[0] + dy * u[1] <= 0 || Math.Abs(dx * u[1] - dy * u[0]) > HO_NGANG) continue;
                        cap.Add(new double[] { d, ho[p], ho[q] });
                    }
                }
                cap.Sort((p, q) => p[0].CompareTo(q[0])); HashSet<int> daNoi = new HashSet<int>();
                foreach (double[] c in cap)
                    if (!nut[(int)c[1]].Bo && !nut[(int)c[2]].Bo && !daNoi.Contains((int)c[2]) && !daNoi.Contains((int)c[1]) && NoiVe((int)c[1], (int)c[2])) { daNoi.Add((int)c[2]); noi.Add(Cho(nut[(int)c[1]])); }
                if (keo.Count > 0) Bao(keo.Count + " đầu ống vẽ dừng ở mép ký hiệu đầu phun: đã kéo tới tâm đầu, tại " + Ke(keo) + ".");
                if (noi.Count > 0) Bao("Tự nối " + noi.Count + " chỗ ống vẽ hở (ngắt ≤ " + SoVn.VietGon(HO_VAN, 1) + " m tại van, hụt ≤ " + SoVn.VietGon(HO_THAN, 1) + " m trước ống kia): " + Ke(noi) + " — không đúng thì sửa nét trên bản vẽ.");
            }
            string Cho(NutT n) { return Cho(n.Tang, n.X, n.Y); }
            string Cho(int tang, double x, double y) { return "(" + SoVn.VietGon(x, 2) + "; " + SoVn.VietGon(y, 2) + (dq.Tang.Count > 1 ? " " + TenTang(Tang(tang)) : "") + ")"; }
            // "1" ⇒ "Tầng 1"; tên có chữ sẵn ("Tầng 1", "Mái") giữ nguyên
            static string TenTang(TangQuet t) { return t.Ten.Length > 0 && char.IsDigit(t.Ten[0]) ? "Tầng " + t.Ten : t.Ten; }
            static string Ke(List<string> ds) { return string.Join(", ", ds.GetRange(0, Math.Min(6, ds.Count)).ToArray()) + (ds.Count > 6 ? ", …" : ""); }

            // ---------- bước 4: đầu phun ----------
            void GanDau()
            {
                int soZRac = 0; List<string> le = new List<string>();
                foreach (DauTho d in dq.Dau)
                {
                    double kc;
                    int ni = GanVao(d.Tang, d.X, d.Y, dv.DsDau, false, out kc);
                    if (ni < 0) { m.DauLe.Add(d.Handle); le.Add(Cho(d.Tang, d.X, d.Y)); continue; }
                    NutT n = nut[ni];
                    if (n.Loai == LoaiNut.DauPhun) { Bao("Hai đầu phun trùng chỗ: bỏ đầu " + d.Handle + " (giữ " + n.Handle + ")."); continue; }
                    n.Loai = LoaiNut.DauPhun; n.K = d.K; n.NguonK = d.NguonK; n.Huong = d.Huong; n.Handle = d.Handle;
                    TangQuet t = Tang(d.Tang);
                    double dau = d.Huong == 0 ? -1 : (d.Huong == 1 ? 1 : 0);
                    // quy tắc bước 1 của ống (4.2): chỉ NguonZ "z" mới tuyệt đối; XData z luôn so với sàn
                    // Z thật ≈ 0 so với sàn (bắt điểm 3D, block chèn ở Z 1 mm): đầu phun không nằm sát sàn ⇒ coi như chưa có Z, như "Z rác" của ống
                    bool zRac = d.NguonZ == "z" && !dv.ZThatTuyetDoi && Math.Abs(d.Z) < Math.Max(0.1, dsNut);
                    if (zRac) soZRac++;
                    n.ZDau = double.IsNaN(d.Z) || zRac ? n.Z + dau * dv.ChenhDau : ZDoan(t, d.Z, d.NguonZ, "đầu " + d.Handle, false);
                }
                if (soZRac > 0) m.CanhBao.Add(soZRac + " đầu phun có Z thật ≈ 0 so với sàn (thường do bắt điểm 3D): coi như chưa có Z, lấy cao tim ống ± chênh đầu (TL_CHENH_DAU).");
                if (le.Count > 0) m.CanhBao.Add(le.Count + " đầu phun không nối ống (cách ống > " + SoVn.VietGon(dv.DsDau, 2) + " m): không tính, có vẽ, tại " + Ke(le) + " (m, từ gốc tầng).");
            }

            // ---------- bước 5: tủ họng ----------
            void GanHong()
            {
                HongTl mau = dv.Hong ?? new HongTl();
                foreach (HongTho h in dq.Hong)
                {
                    double kc;
                    int ni = GanVao(h.Tang, h.X, h.Y, dv.DsHong, false, out kc);
                    if (ni < 0) { Bao("Tủ họng " + h.Handle + " không chạm ống (cách > " + SoVn.VietGon(dv.DsHong, 2) + " m): bỏ qua."); continue; }
                    TangQuet t = Tang(h.Tang);
                    int nh = TaoNut(h.Tang, h.X, h.Y, t.CaoSan + (dv.Hong != null ? dv.Hong.CaoVan : CaoVanMacDinh()));
                    nut[nh].Loai = LoaiNut.Hong; nut[nh].Handle = h.Handle;
                    NutT a = nut[ni], b = nut[nh];
                    DoanT s = new DoanT();
                    s.A = ni; s.B = nh; s.Tang = h.Tang; s.NhanhHong = true;
                    s.Dn = h.Dn > 0 ? h.Dn : mau.Dn; s.NguonDn = h.DnGoc >= 0 ? "nhap" : "hong"; s.Khoa = "hong:" + h.Handle;
                    s.LCo = Math.Sqrt(Sq(a.X - b.X) + Sq(a.Y - b.Y)) + Math.Abs(a.Z - b.Z);
                    ThemDoan(s);
                }
            }

            // ---------- bước 6: ống đứng ----------
            void GanOngDung()
            {
                int n = dq.OngDung.Count;
                if (n == 0) return;
                string[] ten = new string[n];
                for (int i = 0; i < n; i++)
                {
                    OngDungTho o = dq.OngDung[i];
                    ten[i] = (o.Ten ?? "").Trim();
                    if (ten[i] != "") continue;
                    double tot = 1.0 + 1e-9;
                    foreach (ChuTho c in dq.Chu)
                    {
                        if (c.Loai != "ongdung" || c.Tang != o.Tang) continue;
                        double d = Math.Sqrt(Sq(c.X - o.X) + Sq(c.Y - o.Y));
                        if (d <= tot) { tot = d; ten[i] = (c.Chu ?? "").Trim(); }
                    }
                }
                // nhóm: theo tên; không tên, hoặc một tên có hai ký hiệu cùng tầng (chữ ghi loại trục "Trục cấp DN100") ⇒ tách thành trục theo vị trí
                Dictionary<string, List<int>> nhom = new Dictionary<string, List<int>>(StringComparer.Ordinal);
                for (int i = 0; i < n; i++) { List<int> ds; if (!nhom.TryGetValue(ten[i], out ds)) nhom[ten[i]] = ds = new List<int>(); ds.Add(i); }
                List<List<int>> dsNhom = new List<List<int>>();
                foreach (KeyValuePair<string, List<int>> kv in nhom)
                {
                    HashSet<int> tg = new HashSet<int>(); bool trung = false;
                    foreach (int i in kv.Value) if (!tg.Add(dq.OngDung[i].Tang)) trung = true;
                    if (kv.Key != "" && !trung) { dsNhom.Add(kv.Value); continue; }
                    if (kv.Value.Exists(i => kv.Value.Exists(j => j > i && dq.OngDung[i].Tang == dq.OngDung[j].Tang && Kc(dq.OngDung[i].X, dq.OngDung[i].Y, dq.OngDung[j].X, dq.OngDung[j].Y) <= dv.DsOngDung)))
                        Bao("Có ký hiệu ống đứng " + (kv.Key == "" ? "không tên" : "cùng tên " + kv.Key) + " cách nhau ≤ " + SoVn.VietGon(dv.DsOngDung, 2) + " m trên cùng tầng — đã ghép cả nhóm trục giữa các tầng theo vị trí; nên đặt tên trục (XData / chữ \"ongdung\").");
                    dsNhom.AddRange(TachTruc(kv.Value));
                }
                int soVoDanh = 0; List<string> khongCham = new List<string>(); HashSet<string> tenDung = new HashSet<string>(StringComparer.Ordinal);
                foreach (List<int> ds in dsNhom)
                {
                    string tn = ten[ds[0]];
                    if (tn == "") tn = "?" + (++soVoDanh);
                    if (!tenDung.Add(tn)) { int so = 2; while (!tenDung.Add(tn + " (" + so + ")")) so++; tn += " (" + so + ")"; }
                    ds.Sort(delegate(int a, int b) { return Tang(dq.OngDung[a].Tang).CaoSan.CompareTo(Tang(dq.OngDung[b].Tang).CaoSan); });
                    TrucT tr = new TrucT(); tr.Ten = tn; int soCham = 0;
                    foreach (int i in ds)
                    {
                        OngDungTho o = dq.OngDung[i];
                        double kc;
                        int ni = GanVao(o.Tang, o.X, o.Y, dv.DsDau, false, out kc);
                        // ống sát đó là của ký hiệu khác gần hơn (trục xả cạnh trục cấp) ⇒ ký hiệu này không chạm ống
                        if (ni >= 0 && dq.OngDung.Exists(p => p != o && p.Tang == o.Tang && Kc(p.X, p.Y, nut[ni].X, nut[ni].Y) < Kc(o.X, o.Y, nut[ni].X, nut[ni].Y) - TriSoTl.HOA)) ni = -1;
                        if (ni >= 0) soCham++;
                        else
                        {
                            TangQuet t = Tang(o.Tang);
                            ni = TaoNut(o.Tang, o.X, o.Y, t.CaoSan + CaoOng(t));
                            if (!GanNguon(o.Tang, o.X, o.Y, 2 * dv.DsDau)) khongCham.Add(Cho(nut[ni])); // chân ống đứng tại cụm van nguồn: không phải lỗi vẽ
                        }
                        if (nut[ni].Loai == LoaiNut.Thuong) nut[ni].Loai = LoaiNut.OngDung;
                        if (nut[ni].Handle == "") nut[ni].Handle = o.Handle;
                        tr.Nut.Add(ni); tr.KyHieu.Add(o);
                    }
                    if (tr.Nut.Count < 2) { dungLe.Add(tr.Nut[0]); continue; }
                    if (soCham == 0) continue;
                    m.KyHieuDung["dung:" + tn] = tr.KyHieu.ConvertAll(o => o.Handle);
                    for (int k = 0; k + 1 < tr.Nut.Count; k++)
                    {
                        NutT a = nut[tr.Nut[k]], b = nut[tr.Nut[k + 1]];
                        DoanT s = new DoanT();
                        s.A = tr.Nut[k]; s.B = tr.Nut[k + 1]; s.Tang = a.Tang; s.OngDung = true;
                        s.Khoa = "dung:" + tn + "#" + a.Tang;
                        s.LCo = Math.Abs(b.Z - a.Z) + Math.Sqrt(Sq(a.X - b.X) + Sq(a.Y - b.Y));
                        if (ThemDoan(s) >= 0) tr.Doan.Add(s);
                    }
                    truc.Add(tr);
                }
                if (khongCham.Count > 0) Bao(khongCham.Count + " ký hiệu ống đứng không chạm ống (cách > " + SoVn.VietGon(dv.DsDau, 2) + " m), tại " + Ke(khongCham) + ".");
            }
            List<int> dungLe = new List<int>();     // nút của ký hiệu ống đứng chỉ có ở một tầng

            class TrucT { public string Ten; public List<OngDungTho> KyHieu = new List<OngDungTho>(); public List<int> Nut = new List<int>(); public List<DoanT> Doan = new List<DoanT>(); }
            List<TrucT> truc = new List<TrucT>();

            // DN ống đứng: ký hiệu (câu "Trục đứng DN…" chỉ vào nó, XData) > tên trục "… DN100" > chữ DN ≤ 1 m không thuộc ống nào > ống nối (có chữ / XData thắng layer, tầng dưới trước, lớn nhất tại nút)
            void DnOngDung()
            {
                List<int>[] ke = null; List<string> doan_ = new List<string>();
                foreach (TrucT tr in truc)
                {
                    int dn = 0; string nguon = "";
                    OngDungTho co = tr.KyHieu.Find(o => ChuanDn(o.Dn) > 0);
                    Match mt = Regex.Match(tr.Ten, @"DN\s*(\d{2,3})", RegexOptions.IgnoreCase);
                    if (co != null) { dn = ChuanDn(co.Dn); nguon = co.DnGoc >= 0 ? "nhap" : co.DnXd ? "xdata" : "chu"; }
                    else if (mt.Success && ChuanDn(int.Parse(mt.Groups[1].Value)) > 0) { dn = ChuanDn(int.Parse(mt.Groups[1].Value)); nguon = "chu"; }
                    for (int i = 0; dn == 0 && i < tr.KyHieu.Count; i++)
                    {
                        OngDungTho o = tr.KyHieu[i];
                        ChuTho c = dq.Chu.Find(x => x.Loai == "dn" && x.Tang == o.Tang && !chuCuaOng.Contains(x) && Kc(x.X, x.Y, o.X, o.Y) <= 1.0 && DocDn(x.Chu) > 0);
                        if (c != null) { dn = DocDn(c.Chu); nguon = "chu"; }
                    }
                    if (dn == 0)
                    {
                        if (ke == null) ke = KeNut();
                        bool ro = false;
                        foreach (int u in tr.Nut)
                        {
                            int lon = 0; bool roU = false;
                            foreach (int i in ke[u])
                            {
                                DoanT s = doan[i]; bool r = CoDinh(s);
                                if (s.OngDung || s.NhanhHong || s.Dn == 0) continue;
                                if ((r && !roU) || (r == roU && s.Dn > lon)) { lon = s.Dn; roU = r; }
                            }
                            if (lon > 0 && (dn == 0 || (roU && !ro))) { dn = lon; ro = roU; }
                        }
                        if (dn > 0) { nguon = "lan"; doan_.Add(tr.Ten + " DN" + dn); }
                    }
                    foreach (DoanT s in tr.Doan) { s.Dn = dn; s.NguonDn = nguon; }
                }
                if (doan_.Count > 0) Bao("DN ống đứng đoán theo ống nối: " + Ke(doan_) + " — kiểm ở thẻ Đoạn ống.");
            }

            // hai ký hiệu có thể là một trục: cỡ đã biết không lệch quá 2 cấp (trục cấp DN125 ≠ ống xả DN32); không biết cỡ thì so bán kính ký hiệu
            static bool HopTruc(OngDungTho a, OngDungTho b)
            {
                int da = ChuanDn(a.Dn), db = ChuanDn(b.Dn);
                if (da > 0 && db > 0) return Lech(da, db) <= 2;
                return !(a.R > 0 && b.R > 0) || Math.Max(a.R, b.R) <= 1.5 * Math.Min(a.R, b.R);
            }

            const double DOI_NHOM = 1.0, LECH_TRUC = 0.1;    // m, quy ước plugin: độ dời chung lớn nhất của nhóm trục giữa hai tầng; sai số từng trục sau khi dời
            // Ký hiệu ⇒ các trục, từ tầng thấp lên. Gốc hai tầng bấm lệch / hai mặt bằng vẽ lệch thì CẢ NHÓM trục lệch như nhau: lấy độ dời khớp nhiều trục nhất
            // rồi tổng lệch nhỏ nhất, ghép, lặp lại với phần còn lại. Một trục lẻ chỉ ghép khi lệch ≤ DsOngDung. Tầng giữa không có ký hiệu thì trục vẫn mở cho tầng trên.
            List<List<int>> TachTruc(List<int> ds)
            {
                List<int> s = new List<int>(ds);
                s.Sort(delegate(int a, int b) { int c = Tang(dq.OngDung[a].Tang).CaoSan.CompareTo(Tang(dq.OngDung[b].Tang).CaoSan); if (c == 0) c = dq.OngDung[a].Tang.CompareTo(dq.OngDung[b].Tang); return c != 0 ? c : a.CompareTo(b); });
                List<List<int>> truc = new List<List<int>>();
                int k = 0;
                while (k < s.Count)
                {
                    int tang = dq.OngDung[s[k]].Tang;
                    List<int> tg = new List<int>();
                    while (k < s.Count && dq.OngDung[s[k]].Tang == tang) tg.Add(s[k++]);
                    List<double[]> cap = new List<double[]>();   // {dx, dy, trục, ký hiệu}
                    for (int t = 0; t < truc.Count; t++)
                        foreach (int i in tg)
                        {
                            OngDungTho e = dq.OngDung[truc[t][truc[t].Count - 1]], o = dq.OngDung[i];
                            if (Kc(e.X, e.Y, o.X, o.Y) <= DOI_NHOM && HopTruc(e, o)) cap.Add(new double[] { o.X - e.X, o.Y - e.Y, t, i });
                        }
                    // cụm trục sát nhau (phòng bơm) trước, mỗi cụm một độ dời riêng; rồi cả tầng một độ dời; sau cùng từng trục lẻ
                    HashSet<double> trucXet = new HashSet<double>();
                    foreach (double[] c0 in cap.ToArray())
                    {
                        if (!trucXet.Add(c0[2])) continue;
                        HashSet<double> tr = new HashSet<double> { c0[2] }, kh = new HashSet<double>();
                        for (bool them = true; them; ) { them = false; foreach (double[] c in cap) if (tr.Contains(c[2]) != kh.Contains(c[3])) { tr.Add(c[2]); kh.Add(c[3]); them = true; } }
                        trucXet.UnionWith(tr);
                        if (tr.Count > 1 && kh.Count > 1) GhepTruc(cap.FindAll(c => tr.Contains(c[2])), 2, truc, tg);
                    }
                    cap.RemoveAll(c => !tg.Contains((int)c[3]) || truc[(int)c[2]].Exists(i => dq.OngDung[i].Tang == tang));
                    GhepTruc(cap, 1, truc, tg);
                    foreach (int i in tg) truc.Add(new List<int> { i });
                }
                return truc;
            }

            // ghép trục – ký hiệu theo độ dời chung, lặp tới khi độ dời tốt nhất khớp dưới toiThieu cặp
            void GhepTruc(List<double[]> cap, int toiThieu, List<List<int>> truc, List<int> tg)
            {
                    while (cap.Count > 0)
                    {
                        List<double[]> tot = null; double tongTot = 0;
                        foreach (double[] u in cap)
                        {
                            List<double[]> hop = cap.FindAll(c => Kc(c[0], c[1], u[0], u[1]) <= LECH_TRUC);
                            hop.Sort((p, q) => Kc(p[0], p[1], u[0], u[1]).CompareTo(Kc(q[0], q[1], u[0], u[1])));
                            HashSet<double> tr = new HashSet<double>(), kh = new HashSet<double>(); double tong = 0;
                            hop = hop.FindAll(c => { if (tr.Contains(c[2]) || kh.Contains(c[3])) return false; tr.Add(c[2]); kh.Add(c[3]); tong += Kc(c[0], c[1], 0, 0); return true; });
                            if (hop.Count == 1 && tong > dv.DsOngDung) continue;
                            if (tot == null || hop.Count > tot.Count || (hop.Count == tot.Count && tong < tongTot - TriSoTl.HOA)) { tot = hop; tongTot = tong; }
                        }
                        if (tot == null || tot.Count < toiThieu) break;
                        foreach (double[] c in tot) { truc[(int)c[2]].Add((int)c[3]); tg.Remove((int)c[3]); }
                        cap.RemoveAll(c => tot.Exists(d => d[2] == c[2] || d[3] == c[3]));
                    }
            }

            static int DocDn(string chu)
            {
                if (chu == null) return 0;
                Match mm = Regex.Match(chu, @"(\d{2,3})");
                return mm.Success ? ChuanDn(int.Parse(mm.Groups[1].Value)) : 0;
            }

            // ---------- bước 7–8: chữ DN, lan DN ----------
            HashSet<ChuTho> chuCuaOng = new HashSet<ChuTho>();
            static bool CoDinh(DoanT s) { return s.Dn > 0 && (s.NguonDn == "xdata" || s.NguonDn == "nhap" || s.NguonDn == "chu"); }
            // m, quy ước plugin: chữ cách ống tới CHU_XA vẫn nhận khi chỉ có một ống hợp hướng, hợp cỡ quanh nó; tới CHU_KHOP khi khớp đúng cỡ layer của ống
            const double CHU_XA = 0.95, CHU_KHOP = 1.5, PHAT_CAP = 0.3;      // PHAT_CAP: mỗi cấp cỡ lệch layer (chưa biết cỡ, không song song: một cấp) coi như xa thêm 0,3 m

            // Chữ DN ⇒ ống song song gần nhất, lệch cấp cỡ với layer thì kém ưu tiên; chữ khớp đúng cỡ layer của ống không song song sát đó là chữ của ống ấy.
            // Rồi lan theo dãy ống cùng chữ ký. Chữ thắng layer; riêng chữ lẻ khác layer ≥ 2 cấp mà không chữ nào khác cùng dãy đồng ý (hoặc chữ hợp layer nhiều hơn) thì giữ layer.
            void GanChuDn()
            {
                Dictionary<int, List<double[]>> chu = new Dictionary<int, List<double[]>>();   // đoạn ⇒ {DN, cách ống, x, y}
                foreach (ChuTho c in dq.Chu)
                {
                    int v = c.Loai == "dn" ? DocDn(c.Chu) : 0;
                    if (v <= 0) continue;
                    List<double[]> uv = new List<double[]>(); HashSet<int> da = new HashSet<int>();      // {điểm phạt, cách, đoạn, lệch ngang có dấu, 1 = song song}
                    for (long gx = (long)Math.Floor(c.X - CHU_KHOP); gx <= (long)Math.Floor(c.X + CHU_KHOP); gx++)
                        for (long gy = (long)Math.Floor(c.Y - CHU_KHOP); gy <= (long)Math.Floor(c.Y + CHU_KHOP); gy++)
                        {
                            List<int> ds;
                            if (!luoiDoan.TryGetValue(Khoa(c.Tang, gx, gy), out ds)) continue;
                            foreach (int i in ds)
                            {
                                DoanT s = doan[i];
                                if (!s.Song || s.Tang != c.Tang || !da.Add(i)) continue;
                                NutT a = nut[s.A], b = nut[s.B];
                                double rx = b.X - a.X, ry = b.Y - a.Y, l = Math.Sqrt(rx * rx + ry * ry);
                                if (l <= 0) continue;
                                double t = Math.Max(0, Math.Min(1, ((c.X - a.X) * rx + (c.Y - a.Y) * ry) / (l * l)));
                                double d = Kc(a.X + t * rx, a.Y + t * ry, c.X, c.Y);
                                bool ss = double.IsNaN(c.Goc) || Math.Abs(rx * Math.Sin(c.Goc) - ry * Math.Cos(c.Goc)) <= 0.17 * l;   // sin 10°
                                if (d > (s.Dn == v ? CHU_KHOP : CHU_XA) || (!ss && s.Dn != v)) continue;
                                uv.Add(new double[] { d + PHAT_CAP * (ss && s.Dn > 0 ? Lech(s.Dn, v) : 1), d, i, ((c.X - a.X) * ry - (c.Y - a.Y) * rx) / l * (rx + 1e-9 * ry < 0 ? -1 : 1), ss ? 1 : 0 });
                            }
                        }
                    if (uv.Count == 0) continue;
                    uv.Sort((p, q) => { int s = p[0].CompareTo(q[0]); return s != 0 ? s : p[2].CompareTo(q[2]); });
                    double[] g = uv[0];
                    if (g[1] > dv.DsChuDn && g[4] == 1 && uv.Exists(q => q[4] == 1 && Math.Abs(q[3] - g[3]) > 0.05 && (doan[(int)q[2]].Dn == 0 || Lech(doan[(int)q[2]].Dn, v) < 2))) continue;
                    chuCuaOng.Add(c);
                    if (g[4] == 0) continue;
                    List<double[]> cu; if (!chu.TryGetValue((int)g[2], out cu)) chu[(int)g[2]] = cu = new List<double[]>();
                    cu.Add(new double[] { v, g[1], c.X, c.Y });
                }
                if (chu.Count == 0) return;

                List<int>[] ke = KeNut(); int[] day = new int[doan.Count];     // dãy ống liền cùng chữ ký
                for (int i = 0; i < day.Length; i++) day[i] = -1;
                foreach (int i0 in chu.Keys)
                {
                    if (day[i0] >= 0) continue;
                    Stack<int> st = new Stack<int>(); st.Push(i0); day[i0] = i0;
                    while (st.Count > 0) { int s = st.Pop(); foreach (int[] t in TiepTheo(ke, s, true)) if (day[t[0]] < 0) { day[t[0]] = i0; st.Push(t[0]); } }
                }
                Dictionary<int, int> soXa = new Dictionary<int, int>(), soGan = new Dictionary<int, int>();       // dãy ⇒ số chữ khác layer ≥ 2 cấp | số chữ cùng, kề cấp layer
                foreach (KeyValuePair<int, List<double[]>> kv in chu)
                    foreach (double[] c in kv.Value)
                    {
                        Dictionary<int, int> so = doan[kv.Key].Dn > 0 && Lech(doan[kv.Key].Dn, (int)c[0]) >= 2 ? soXa : soGan;
                        int n; so.TryGetValue(day[kv.Key], out n); so[day[kv.Key]] = n + 1;
                    }

                Dictionary<int, KeyValuePair<int, string>> layerGoc = new Dictionary<int, KeyValuePair<int, string>>(); Dictionary<int, double[]> choChu = new Dictionary<int, double[]>();   // đoạn ⇒ DN trước khi có chữ | chữ đã nhận
                Queue<int> hang = new Queue<int>(); int[] layer = new int[doan.Count]; List<string> le = new List<string>();
                for (int i = 0; i < layer.Length; i++) layer[i] = doan[i].NguonDn == "layer" ? doan[i].Dn : 0;
                foreach (KeyValuePair<int, List<double[]>> kv in chu)
                {
                    DoanT s = doan[kv.Key]; int xa, gan; soXa.TryGetValue(day[kv.Key], out xa); soGan.TryGetValue(day[kv.Key], out gan);
                    if (s.NguonDn == "xdata" || s.NguonDn == "nhap") continue;
                    double[] tot = null; int nTot = 0;
                    layerGoc[kv.Key] = new KeyValuePair<int, string>(s.Dn, s.NguonDn);
                    foreach (double[] c in kv.Value)
                    {
                        if (layer[kv.Key] > 0 && Lech(layer[kv.Key], (int)c[0]) >= 2 && (xa < 2 || xa <= gan)) { le.Add("chữ DN" + c[0] + " cạnh ống layer DN" + layer[kv.Key] + " (" + SoVn.VietGon(c[2], 1) + "; " + SoVn.VietGon(c[3], 1) + ")"); continue; }
                        int n = kv.Value.FindAll(q => q[0] == c[0]).Count;
                        if (tot == null || n > nTot || (n == nTot && c[1] < tot[1])) { tot = c; nTot = n; }
                    }
                    if (tot == null) continue;
                    s.Dn = (int)tot[0]; s.NguonDn = "chu"; hang.Enqueue(kv.Key); choChu[kv.Key] = tot;
                }
                // cỡ nhỏ kẹp giữa hai quãng lớn hơn ≥ 2 cấp của cùng đường ống: chữ của ống khác đặt sát hơn
                List<int> lac = new List<int>(); foreach (int i in hang) if (KepGiua(ke, i)) lac.Add(i);
                List<string> keLac = new List<string>();
                foreach (int i in lac) { keLac.Add("DN" + doan[i].Dn + " (" + SoVn.VietGon(choChu[i][2], 2) + "; " + SoVn.VietGon(choChu[i][3], 2) + ")"); doan[i].Dn = layerGoc[i].Key; doan[i].NguonDn = layerGoc[i].Value; }
                if (lac.Count > 0) Bao(lac.Count + " chữ DN nhỏ nằm giữa hai quãng lớn hơn của cùng một ống: coi là chữ của ống khác, bỏ — " + Ke(keLac) + " — sai thì sửa ở thẻ Đoạn ống.");
                HashSet<int> daLan = new HashSet<int>(hang); daLan.ExceptWith(lac);
                foreach (bool cungNet in new bool[] { true, false })      // cạnh cùng polyline trước, rồi mới sang ống khác
                for (hang = new Queue<int>(daLan); hang.Count > 0; )
                {
                    int i = hang.Dequeue();
                    foreach (int[] t in TiepTheo(ke, i, true))
                    {
                        DoanT s = doan[t[0]];
                        if (CoDinh(s) || daLan.Contains(t[0]) || (cungNet && Net(s.Khoa) != Net(doan[i].Khoa))) continue;
                        // nhánh rẽ lớn hơn cấp vào giữa dãy: bên kia có thể cỡ khác
                        bool lon = false; foreach (int x in ke[t[1]]) if (x != i && x != t[0] && doan[x].Dn > doan[i].Dn) lon = true;
                        if (lon) continue;
                        if (s.Dn != doan[i].Dn) { s.Dn = doan[i].Dn; s.NguonDn = "lan"; }
                        daLan.Add(t[0]); hang.Enqueue(t[0]);
                    }
                }
                SortedDictionary<string, int> khac = new SortedDictionary<string, int>(StringComparer.Ordinal);
                for (int i = 0; i < layer.Length; i++)
                    if (doan[i].Song && layer[i] > 0 && layer[i] != doan[i].Dn) { string c = "layer DN" + layer[i] + " / chữ DN" + doan[i].Dn; int n; khac.TryGetValue(c, out n); khac[c] = n + 1; }
                if (khac.Count > 0)
                {
                    List<string> ds = new List<string>(); foreach (KeyValuePair<string, int> kv in khac) ds.Add(kv.Key + ": " + kv.Value + " đoạn");
                    Bao("Layer và chữ ghi cỡ khác nhau, lấy theo CHỮ — " + string.Join("; ", ds.ToArray()) + ". Kiểm ở thẻ Đoạn ống.");
                }
                if (le.Count > 0) Bao(le.Count + " chữ DN lẻ khác xa layer, giữ theo layer: " + Ke(le) + " — sai thì sửa ở thẻ Đoạn ống.");
            }

            // đi từ mỗi đầu đoạn i theo cùng nét (hoặc qua nút 2 ống): hai phía gặp hai quãng khác nhau có cỡ chắc chắn lớn hơn i ≥ 2 cấp
            bool KepGiua(List<int>[] ke, int i)
            {
                List<HashSet<int>> phia = new List<HashSet<int>>();
                foreach (int dau in new int[] { doan[i].A, doan[i].B })
                {
                    HashSet<int> lon = new HashSet<int>(), da = new HashSet<int> { i }; Stack<int> st = new Stack<int>(); st.Push(i); phia.Add(lon);
                    while (st.Count > 0)
                    {
                        int s = st.Pop();
                        foreach (int[] t in TiepTheo(ke, s, true))
                        {
                            DoanT q = doan[t[0]];
                            if ((s == i && t[1] != dau) || (ke[t[1]].Count != 2 && Net(q.Khoa) != Net(doan[s].Khoa)) || !da.Add(t[0])) continue;
                            if (CoDinh(q) && q.Dn > doan[i].Dn && KhacXa(q.Dn, doan[i].Dn)) lon.Add(t[0]); else st.Push(t[0]);
                        }
                    }
                }
                foreach (int a in phia[0]) foreach (int b in phia[1]) if (a != b) return true;
                return false;
            }

            // {đoạn, nút chung} nối tiếp đoạn s: qua co (nút 2 ống), cạnh kề của cùng nét, hoặc thẳng hàng; cungKy = chỉ khi cùng chữ ký nét
            List<int[]> TiepTheo(List<int>[] ke, int s, bool cungKy)
            {
                List<int[]> ds = new List<int[]>(); DoanT p = doan[s];
                foreach (int u in new int[] { p.A, p.B })
                    foreach (int j in ke[u])
                    {
                        DoanT q = doan[j];
                        if (j == s || q.OngDung || q.NhanhHong || (cungKy && q.Ky != p.Ky)) continue;
                        NutT o = nut[u], a = nut[p.A == u ? p.B : p.A], b = nut[q.A == u ? q.B : q.A];
                        double cos = ((a.X - o.X) * (b.X - o.X) + (a.Y - o.Y) * (b.Y - o.Y)) / Math.Max(1e-9, Kc(a.X, a.Y, o.X, o.Y) * Kc(b.X, b.Y, o.X, o.Y));
                        if (cos < -0.985 || ke[u].Count == 2 || (cungKy && Net(p.Khoa) == Net(q.Khoa))) ds.Add(new int[] { j, u });
                    }
                return ds;
            }
            static string Net(string khoa) { int i = khoa.LastIndexOf('#'); return i < 0 ? khoa : khoa.Substring(0, i); }

            // Đoạn vẫn thiếu DN: cỡ của đa số tuyệt đối các đoạn cùng chữ ký nét, rồi cỡ ống thẳng hàng liền nó có chữ (ống khai cỡ bằng layer / XData mà thiếu là người vẽ bỏ sót: phải hỏi). Không có ⇒ để thiếu, không đoán
            void LanKyVaThang()
            {
                Dictionary<string, Dictionary<int, int>> phieu = new Dictionary<string, Dictionary<int, int>>(StringComparer.Ordinal);
                List<int> thieu = new List<int>();
                for (int i = 0; i < doan.Count; i++)
                {
                    DoanT s = doan[i]; if (!s.Song || s.OngDung || s.NhanhHong) continue;
                    if (s.Dn == 0) { thieu.Add(i); continue; }
                    Dictionary<int, int> p; if (!phieu.TryGetValue(s.Ky, out p)) phieu[s.Ky] = p = new Dictionary<int, int>();
                    int n; p.TryGetValue(s.Dn, out n); p[s.Dn] = n + 1;
                }
                if (thieu.Count == 0) return;
                int soKy = 0;
                foreach (int i in thieu)
                {
                    Dictionary<int, int> p; if (!doan[i].Ky.Contains("|") || !phieu.TryGetValue(doan[i].Ky, out p)) continue;     // chỉ có tên layer: chưa đủ để suy cỡ
                    int tong = 0; foreach (int n in p.Values) tong += n;
                    foreach (KeyValuePair<int, int> kv in p) if (2 * kv.Value > tong) { doan[i].Dn = kv.Key; doan[i].NguonDn = "lan"; soKy++; }
                }
                if (soKy > 0) Bao(soKy + " đoạn ống không có chữ DN: lấy cỡ của đa số ống cùng kiểu nét (layer, màu, bề rộng) — kiểm ở thẻ Đoạn ống.");
                List<int>[] ke = KeNut(); Queue<int> hang = new Queue<int>();
                foreach (int i in thieu) if (doan[i].Dn == 0) foreach (int[] t in TiepTheo(ke, i, false)) if (doan[t[0]].NguonDn == "chu" || doan[t[0]].NguonDn == "lan") hang.Enqueue(t[0]);
                while (hang.Count > 0)
                {
                    int i = hang.Dequeue();
                    foreach (int[] t in TiepTheo(ke, i, false)) if (doan[t[0]].Dn == 0) { doan[t[0]].Dn = doan[i].Dn; doan[t[0]].NguonDn = "lan"; hang.Enqueue(t[0]); }
                }
            }

            void LanDn()
            {
                List<int>[] ke = KeNut();
                bool[] tham = new bool[doan.Count];
                for (int i = 0; i < doan.Count; i++)
                {
                    if (!doan[i].Song || tham[i] || doan[i].OngDung || doan[i].NhanhHong) continue;
                    List<int> chay = new List<int>();
                    Stack<int> st = new Stack<int>();
                    st.Push(i); tham[i] = true;
                    while (st.Count > 0)
                    {
                        int s = st.Pop(); chay.Add(s);
                        foreach (int u in new int[] { doan[s].A, doan[s].B })
                        {
                            if (nut[u].Loai != LoaiNut.Thuong || ke[u].Count != 2) continue;
                            foreach (int s2 in ke[u])
                                if (!tham[s2] && !doan[s2].OngDung && !doan[s2].NhanhHong) { tham[s2] = true; st.Push(s2); }
                        }
                    }
                    int gt = 0; bool nhieu = false;
                    foreach (int s in chay) if (doan[s].Dn > 0) { if (gt == 0) gt = doan[s].Dn; else if (gt != doan[s].Dn) nhieu = true; }
                    if (gt == 0 || nhieu) continue;
                    foreach (int s in chay) if (doan[s].Dn == 0) { doan[s].Dn = gt; doan[s].NguonDn = "lan"; }
                }
            }

            List<int>[] KeNut()
            {
                List<int>[] ke = new List<int>[nut.Count];
                for (int i = 0; i < nut.Count; i++) ke[i] = new List<int>();
                for (int i = 0; i < doan.Count; i++) if (doan[i].Song) { ke[doan[i].A].Add(i); ke[doan[i].B].Add(i); }
                return ke;
            }

            int[] ThanhPhan(List<int>[] ke)
            {
                int[] tp = new int[nut.Count];
                for (int i = 0; i < tp.Length; i++) tp[i] = -1;
                int c = 0;
                for (int i = 0; i < nut.Count; i++)
                {
                    if (tp[i] >= 0) continue;
                    Stack<int> st = new Stack<int>(); st.Push(i); tp[i] = c;
                    while (st.Count > 0)
                    {
                        int u = st.Pop();
                        foreach (int s in ke[u]) { int v = doan[s].A == u ? doan[s].B : doan[s].A; if (tp[v] < 0) { tp[v] = c; st.Push(v); } }
                    }
                    c++;
                }
                return tp;
            }

            int DnKeMax(List<int>[] ke, int u) { int d = 0; foreach (int s in ke[u]) d = Math.Max(d, doan[s].Dn); return d; }

            // ---------- bước 9: nguồn ----------
            static int LaCtdc(double[] p) { return p.Length > 3 && p[3] == 1 ? 1 : 0; }
            const double CUM_VAN = 3;      // m: van báo động và công tắc dòng chảy liền nhau là MỘT cụm, không báo "2 cụm van như nhau"
            void ChonNguon()
            {
                int ng = -1;
                double r = 2 * dv.DsDau;
                bool coDau = nut.Exists(n => n.Loai == LoaiNut.DauPhun);
                List<double[]> them = new List<double[]>(dq.NguonThem);
                if (!coDau) { }                                  // chỉ có họng nước: nguồn (cả điểm bấm Nguồn nước…) dành cho mạch họng ở dưới
                else if (dq.Nguon != null)
                {
                    double kc;
                    ng = GanVao((int)dq.Nguon[2], dq.Nguon[0], dq.Nguon[1], r, false, out kc);
                    if (ng < 0) Bao("Điểm nguồn sprinkler không chạm mạng ống (cách > " + SoVn.VietGon(r, 2) + " m): chọn lại nguồn.");
                }
                else
                {
                    List<int>[] ke0 = KeNut();
                    int[] tp0 = ThanhPhan(ke0);
                    Dictionary<int, int> dauTp = new Dictionary<int, int>();
                    for (int i = 0; i < nut.Count; i++) if (nut[i].Loai == LoaiNut.DauPhun) { int c; dauTp.TryGetValue(tp0[i], out c); dauTp[tp0[i]] = c + 1; }
                    int tot = -1, dauTot = -1, soHoa = 0; double zTot = 0;        // soHoa: số chỗ khác như chỗ đang chọn ⇒ lấy toạ độ nhỏ (không theo thứ tự vẽ) + cảnh báo
                    for (int u = 0; u < dq.UngVienNguon.Count; u++)
                    {
                        double[] p = dq.UngVienNguon[u]; double kc;
                        int ni = GanVao((int)p[2], p[0], p[1], r, true, out kc);
                        if (ni < 0) continue;
                        int c; dauTp.TryGetValue(tp0[ni], out c);
                        double z = nut[ni].Z;
                        int s = tot < 0 ? 1 : c.CompareTo(dauTot);
                        if (s == 0) s = LaCtdc(dq.UngVienNguon[tot]).CompareTo(LaCtdc(p));      // công tắc dòng chảy đặt SAU van báo động: lấy nó làm nguồn thì bỏ sót ống từ van tới nó
                        if (s == 0 && Math.Abs(z - zTot) > TriSoTl.HOA) s = z < zTot ? 1 : -1;
                        if (s == 0)
                        {
                            double[] p0 = dq.UngVienNguon[tot];
                            if (Math.Abs(p[0] - p0[0]) + Math.Abs(p[1] - p0[1]) > CUM_VAN) soHoa++;
                            if (GanHon(0, p[0], p[1], 0, p0[0], p0[1])) s = 1;
                        }
                        else if (s > 0) soHoa = 0;
                        if (s > 0) { tot = u; dauTot = c; zTot = z; }
                    }
                    if (tot >= 0)
                    {
                        double[] p = dq.UngVienNguon[tot]; double kc;
                        ng = GanVao((int)p[2], p[0], p[1], r, false, out kc);
                    }
                    else
                    {
                        // đầu ống hở (kể cả chân / đỉnh ống đứng) của thành phần nhiều đầu phun nhất — như nhánh cụm van
                        List<int> hoa;
                        ng = DauHoTot(ke0, i => { int c; return dauTp.TryGetValue(tp0[i], out c) ? c : -1; }, out hoa);
                        soHoa = hoa.Count;
                        // đúng hai đầu như nhau, đều đi từ ký hiệu ống đứng hoặc song song sát nhau: hai trục cấp của một ống góp, không phải chọn một
                        if (soHoa == 1 && tp0[hoa[0]] == tp0[ng] && ((TuOngDung(ke0, ng) && TuOngDung(ke0, hoa[0])) || SongDoi(ke0, ng, hoa[0])))
                        {
                            NutT a = nut[ng], b = nut[hoa[0]]; soHoa = 0; them.Add(new double[] { b.X, b.Y, b.Tang });
                            Bao("Nguồn tự nhận: hai trục cấp như nhau tại " + Cho(a) + " và " + Cho(b) + ", coi là lấy nước từ một ống góp — chỉ có một trục cấp thì chọn lại bằng nút Nguồn nước….");
                        }
                        if (ng < 0) Bao("Không tìm được nguồn sprinkler: mạng kín, không có đầu ống hở nào và không có cụm van — bấm nút Nguồn nước… rồi chỉ chỗ nước vào mạng.");
                    }
                    if (soHoa > 0 && ng >= 0) BaoHoa("nguồn sprinkler", tot >= 0 ? "cụm van" : "đầu ống hở", soHoa + 1, nut[ng]);
                }
                if (ng >= 0) nut[ng].Loai = LoaiNut.Nguon;
                nguonSp = ng;
                // chỗ nước vào thứ 2, 3…: nối về nút nguồn bằng cạnh ảo gần như không tổn thất ⇒ ống chính giữa các trục thành vòng
                if (ng >= 0)
                    foreach (double[] p in them)
                    {
                        double kc; int n2 = GanVao((int)p[2], p[0], p[1], r, false, out kc);
                        if (n2 < 0) { Bao("Điểm nguồn thêm (" + SoVn.VietGon(p[0], 2) + "; " + SoVn.VietGon(p[1], 2) + ") không chạm mạng ống (cách > " + SoVn.VietGon(r, 2) + " m): bỏ."); continue; }
                        List<int>[] ke = KeNut(); int dn = Math.Max(DnKeMax(ke, ng), DnKeMax(ke, n2));
                        DoanT v = new DoanT(); v.A = ng; v.B = n2; v.Tang = nut[ng].Tang; v.Khoa = MangOng.KHOA_NGUON_AO; v.NguonDn = "ao"; v.Dn = dn > 0 ? dn : 100; v.LCo = 0.001; v.Kt = 1e9;
                        ThemDoan(v);
                    }

                if (ng >= 0) NoiTangRoi(ng);
                List<int> le = dungLe.FindAll(i => !doan.Exists(s => s.Song && s.OngDung && (s.A == i || s.B == i)));
                if (le.Count > 0) Bao(le.Count + " ký hiệu ống đứng " + (dq.Tang.Count > 1 ? "không có ký hiệu cùng chỗ ở tầng khác" : "(mới quét một tầng)") + ": chưa nối tầng, tại " + Ke(le.ConvertAll(i => Cho(nut[i]))) + ".");

                // nguồn mạch họng riêng: mỗi thành phần không chứa nguồn sprinkler mà có tủ
                List<int>[] k2 = KeNut();
                int[] tp = ThanhPhan(k2);
                HashSet<int> tpTu = new HashSet<int>();
                for (int i = 0; i < nut.Count; i++) if (nut[i].Loai == LoaiNut.Hong && (ng < 0 || tp[i] != tp[ng])) tpTu.Add(tp[i]);
                List<string> tuLay = new List<string>();     // mạch họng riêng không có nguồn người dùng bấm
                double[] bam = dq.NguonHong ?? (coDau ? null : dq.Nguon);
                foreach (int c in tpTu)
                {
                    int nh = -1;
                    if (bam != null)
                    {
                        double kc;
                        int thu = GanVao((int)bam[2], bam[0], bam[1], r, true, out kc);
                        if (thu >= 0 && thu < tp.Length && tp[thu] == c) nh = GanVao((int)bam[2], bam[0], bam[1], r, false, out kc);
                    }
                    bool tu = nh < 0;
                    if (tu)
                    {
                        List<int> hoa;
                        nh = DauHoTot(KeNut(), i => i < tp.Length && tp[i] == c ? 0 : -1, out hoa);
                        if (hoa.Count > 0) BaoHoa("nguồn mạch họng riêng", "đầu ống hở", hoa.Count + 1, nut[nh]);
                    }
                    if (nh < 0) { Bao("Mạch họng riêng không có đầu ống để làm nguồn: tủ trong mạch đó tính như tủ ảo."); continue; }
                    if (tu) tuLay.Add("(" + SoVn.VietGon(nut[nh].X, 2) + "; " + SoVn.VietGon(nut[nh].Y, 2) + ")" + (dq.Tang.Count > 1 ? " " + TenTang(Tang(nut[nh].Tang)) : ""));
                    nut[nh].Loai = LoaiNut.Nguon;
                    nguonHong.Add(nh);
                }
                // một mạch, chưa bấm nguồn: tự lấy là bình thường. Còn lại thường do ống vẽ hở: bỏ sót tổn thất đoạn phía trước mà PB vẫn ra
                if (tuLay.Count > 0 && (bam != null || tpTu.Count > 1))
                    Bao(tuLay.Count + " mạch họng riêng " + (bam != null ? "không nối tới nguồn họng đã chọn" : "rời nhau") + ", tự lấy nguồn tại đầu ống hở " +
                        string.Join(", ", tuLay.GetRange(0, Math.Min(6, tuLay.Count)).ToArray()) + (tuLay.Count > 6 ? ", …" : "") + " (m): nối lại ống nếu vẽ hở, hoặc chọn lại nguồn.");
            }
            // đầu ống hở tốt nhất: diem lớn (< 0 = loại), đi từ ký hiệu ống đứng (chỗ nước lên tầng), DN lớn, Z thấp, tầng thấp, toạ độ nhỏ; hoa = các đầu khác như nhau
            // có chữ chỉ chỗ bơm cấp vào thì đầu gần chữ ấy trước; đầu của họng tiếp nước xe chữa cháy không phải nguồn
            int DauHoTot(List<int>[] ke, Func<int, int> diem, out List<int> hoa)
            {
                int ng = -1; hoa = new List<int>(); List<int> ho = new List<int>(), tiep = new List<int>();
                for (int i = 0; i < ke.Length; i++) if ((nut[i].Loai == LoaiNut.Thuong || nut[i].Loai == LoaiNut.OngDung) && ke[i].Count == 1 && diem(i) >= 0) ho.Add(i);
                foreach (ChuTho c in dq.Chu)
                {
                    if (c.Loai != "tiep_nuoc") continue;
                    int t = -1; double kt = GAN_TIEP;
                    foreach (int i in ho) { int dn = DnKeMax(ke, i); double d = Kc(c.X, c.Y, nut[i].X, nut[i].Y); if (nut[i].Tang == c.Tang && d <= kt && (dn == 0 || dn >= 50)) { t = i; kt = d; } }
                    if (t >= 0 && !tiep.Contains(t)) tiep.Add(t);
                }
                if (tiep.Count > 0)
                {
                    bool het = tiep.Count == ho.Count; string cho = Ke(tiep.ConvertAll(i => Cho(nut[i])));
                    Bao(het ? "Chỉ có đầu ống hở của họng tiếp nước xe chữa cháy " + cho + ": tạm lấy làm nguồn — chỉ lại chỗ nước từ bơm vào mạng bằng nút Nguồn nước…." : "Đầu ống hở " + cho + " là họng tiếp nước xe chữa cháy: không lấy làm nguồn.");
                    if (!het) ho.RemoveAll(i => tiep.Contains(i));
                }
                foreach (int i in ho)
                {
                    int s = ng < 0 ? 1 : diem(i).CompareTo(diem(ng));
                    if (s == 0) s = (XaBom(i) <= GAN_BOM).CompareTo(XaBom(ng) <= GAN_BOM);
                    if (s == 0) s = TuOngDung(ke, i).CompareTo(TuOngDung(ke, ng));
                    if (s == 0) s = DnKeMax(ke, i).CompareTo(DnKeMax(ke, ng));
                    if (s == 0 && Math.Abs(nut[i].Z - nut[ng].Z) > TriSoTl.HOA) s = nut[i].Z < nut[ng].Z ? 1 : -1;
                    if (s == 0) s = HangTang(nut[ng].Tang).CompareTo(HangTang(nut[i].Tang));
                    if (s == 0 && XaBom(i) <= GAN_BOM && Math.Abs(XaBom(i) - XaBom(ng)) > SAT_DOI) s = XaBom(ng).CompareTo(XaBom(i));
                    if (s > 0) { hoa.Clear(); ng = i; }
                    else if (s == 0 && GanHon(0, nut[i].X, nut[i].Y, 0, nut[ng].X, nut[ng].Y)) { hoa.Add(ng); ng = i; }
                    else if (s == 0) hoa.Add(i);
                }
                return ng;
            }
            const double GAN_TIEP = 5, GAN_BOM = 10, SAT_DOI = 1;       // m trên mặt bằng, quy ước plugin
            double XaBom(int i) { double d = double.MaxValue; foreach (ChuTho c in dq.Chu) if (c.Loai == "bom" && c.Tang == nut[i].Tang) d = Math.Min(d, Kc(c.X, c.Y, nut[i].X, nut[i].Y)); return d; }
            // hai đầu hở cách nhau ≤ SAT_DOI, ống tới hai đầu cùng hướng
            bool SongDoi(List<int>[] ke, int i, int j)
            {
                NutT a = nut[i], b = nut[j], c = nut[doan[ke[i][0]].A == i ? doan[ke[i][0]].B : doan[ke[i][0]].A], d = nut[doan[ke[j][0]].A == j ? doan[ke[j][0]].B : doan[ke[j][0]].A];
                return a.Tang == b.Tang && Kc(a.X, a.Y, b.X, b.Y) <= SAT_DOI && (a.X - c.X) * (b.X - d.X) + (a.Y - c.Y) * (b.Y - d.Y) > 0.9 * Kc(a.X, a.Y, c.X, c.Y) * Kc(b.X, b.Y, d.X, d.Y);
            }
            const double GAN_TANG = 3;       // m trên mặt bằng, quy ước plugin
            // tầng có đầu phun mà cả tầng chưa có nước: chỗ hở (hoặc ký hiệu ống đứng lẻ) gần nguồn / ống đứng của mạng chính ⇒ nối bằng ống đứng
            void NoiTangRoi(int ng)
            {
                List<TangQuet> ds = new List<TangQuet>(dq.Tang); ds.Sort((a, b) => HangTang(a.Chi).CompareTo(HangTang(b.Chi)));
                foreach (TangQuet t in ds)
                {
                    List<int>[] ke = KeNut(); int[] tp = ThanhPhan(ke); int[] dau = new int[nut.Count], lon = new int[nut.Count]; int tong = 0; bool co = false;
                    for (int i = 0; i < nut.Count; i++)
                    {
                        lon[tp[i]] = Math.Max(lon[tp[i]], DnKeMax(ke, i));
                        if (nut[i].Tang == t.Chi && nut[i].Loai == LoaiNut.DauPhun) { tong++; dau[tp[i]]++; co |= tp[i] == tp[ng]; }
                    }
                    if (tong == 0 || co || t.Chi == nut[ng].Tang) continue;
                    int u = -1, v = -1, dnU = 0; double kc = 0;
                    for (int i = 0; i < nut.Count; i++)
                    {
                        if (nut[i].Tang != t.Chi || dau[tp[i]] == 0 || !(dungLe.Contains(i) || (nut[i].Loai == LoaiNut.Thuong && ke[i].Count == 1))) continue;
                        OngDungTho o = dungLe.Contains(i) ? dq.OngDung.Find(q => q.Tang == t.Chi && q.Handle == nut[i].Handle) : null;
                        int dn = o != null && ChuanDn(o.Dn) > 0 ? ChuanDn(o.Dn) : DnKeMax(ke, i);
                        if (dn < lon[tp[i]] && KhacXa(dn, lon[tp[i]])) continue;       // đầu bịt của ống nhánh
                        for (int j = 0; j < nut.Count; j++)
                        {
                            if (tp[j] != tp[ng] || nut[j].Tang == t.Chi || !(j == ng || nut[j].Loai == LoaiNut.OngDung || ke[j].Exists(e => doan[e].Khoa == MangOng.KHOA_NGUON_AO))) continue;
                            double d = Kc(nut[i].X, nut[i].Y, nut[j].X, nut[j].Y); if (d > GAN_TANG) continue;
                            int s = u < 0 ? 1 : dau[tp[i]].CompareTo(dau[tp[u]]);
                            if (s == 0) s = dn.CompareTo(dnU);
                            if (s == 0 && Math.Abs(d - kc) > TriSoTl.HOA) s = d < kc ? 1 : -1;
                            if (s == 0) s = Math.Abs(nut[v].Z - nut[i].Z).CompareTo(Math.Abs(nut[j].Z - nut[i].Z));
                            if (s > 0) { u = i; v = j; dnU = dn; kc = d; }
                        }
                    }
                    if (u < 0) { tangRoi.Add(t.Chi); Bao(TenTang(t) + ": " + tong + " đầu phun chưa có đường cấp — vẽ ký hiệu ống đứng hoặc bấm Nguồn nước… thêm."); continue; }
                    bool duoi = nut[v].Z <= nut[u].Z; DoanT x = new DoanT(); x.A = duoi ? v : u; x.B = duoi ? u : v; x.Tang = nut[x.A].Tang; x.OngDung = true; x.Dn = dnU; x.NguonDn = "lan";
                    x.Khoa = "dung:tự nối " + t.Ten + "#" + x.Tang; x.LCo = Math.Abs(nut[u].Z - nut[v].Z) + kc; ThemDoan(x);
                    foreach (int i in new int[] { u, v }) if (nut[i].Loai == LoaiNut.Thuong) nut[i].Loai = LoaiNut.OngDung;
                    List<string> h = dq.OngDung.FindAll(o => o.Tang == t.Chi && o.Handle == nut[u].Handle).ConvertAll(o => o.Handle); if (h.Count > 0) m.KyHieuDung["dung:tự nối " + t.Ten] = h;
                    Bao(TenTang(t) + ": " + dau[tp[u]] + " đầu phun không có ống đứng tới mạng chính, đã tự nối ống đứng" + (dnU > 0 ? " DN" + dnU : "") + " từ " + Cho(nut[v]) + " tới " + Cho(nut[u]) + " (lệch " + SoVn.VietGon(kc, 2) + " m trên mặt bằng) — sai thì vẽ ký hiệu ống đứng cùng chỗ ở cả hai tầng hoặc bấm Nguồn nước… thêm.");
                }
            }
            HashSet<int> tangRoi = new HashSet<int>();
            const double GAN_TRUC = 5;       // m ống, quy ước plugin
            // đầu hở i cách ký hiệu ống đứng ≤ GAN_TRUC đường ống, không đi qua đầu phun / tủ (đoạn ngắn từ cụm bơm, van tới chân trục)
            bool TuOngDung(List<int>[] ke, int i)
            {
                Dictionary<int, double> xa = new Dictionary<int, double>(); xa[i] = 0; Queue<int> hang = new Queue<int>(); hang.Enqueue(i);
                while (hang.Count > 0)
                {
                    int u = hang.Dequeue();
                    if (nut[u].Loai == LoaiNut.OngDung) return true;
                    if (nut[u].Loai == LoaiNut.DauPhun || nut[u].Loai == LoaiNut.Hong) continue;
                    foreach (int s in ke[u])
                    {
                        int v = doan[s].A == u ? doan[s].B : doan[s].A; double cu, d = xa[u] + Kc(nut[u].X, nut[u].Y, nut[v].X, nut[v].Y);
                        if (d <= GAN_TRUC && (!xa.TryGetValue(v, out cu) || d < cu - 1e-9)) { xa[v] = d; hang.Enqueue(v); }
                    }
                }
                return false;
            }
            void BaoHoa(string gi, string cho, int so, NutT n) { Bao(so + " " + cho + " như nhau để làm " + gi + ": tạm lấy " + cho + " tại (" + SoVn.VietGon(n.X, 2) + "; " + SoVn.VietGon(n.Y, 2) + " m) — chọn nguồn bằng nút Nguồn nước…."); }
            int nguonSp = -1; List<int> nguonHong = new List<int>();

            // ---------- bước 10: BFS, đánh Id, Ke ----------
            MangOng XuatMang()
            {
                if (chong.Count > 0) Bao(chong.Count + " ống vẽ chồng ống khác (trùng hai mút), chỉ giữ ống lớn hơn, đã bỏ: " + Ke(chong) + ".");
                List<int>[] ke = KeNut();
                int[] tp = ThanhPhan(ke);
                HashSet<int> tpNguon = new HashSet<int>();
                if (nguonSp >= 0) tpNguon.Add(tp[nguonSp]);
                else foreach (int h in nguonHong) tpNguon.Add(tp[h]);     // có nguồn sprinkler: đầu phun nằm trên mạch họng riêng cũng là chưa có nước
                Dictionary<int, List<int>> dauRoi = new Dictionary<int, List<int>>();
                for (int i = 0; i < nut.Count; i++)
                    if (nut[i].Loai == LoaiNut.DauPhun && !tpNguon.Contains(tp[i])) { List<int> c; if (!dauRoi.TryGetValue(tp[i], out c)) dauRoi[tp[i]] = c = new List<int>(); c.Add(i); }
                m.SoThanhPhanRoi = dauRoi.Count;
                List<List<int>> cum = new List<List<int>>(dauRoi.Values); cum.RemoveAll(c => c.TrueForAll(i => tangRoi.Contains(nut[i].Tang)));     // cả tầng rời đã có câu riêng
                foreach (List<int> c in cum) c.Sort((a, b) => nut[a].Tang != nut[b].Tang ? nut[a].Tang.CompareTo(nut[b].Tang) : GanHon(0, nut[a].X, nut[a].Y, 0, nut[b].X, nut[b].Y) ? -1 : GanHon(0, nut[b].X, nut[b].Y, 0, nut[a].X, nut[a].Y) ? 1 : a.CompareTo(b));
                cum.Sort((a, b) => a.Count != b.Count ? b.Count.CompareTo(a.Count) : a[0].CompareTo(b[0]));
                int tongRoi = 0; foreach (List<int> c in cum) tongRoi += c.Count;
                if (tongRoi > 0) m.CanhBao.Add("Phần mạng không nối nguồn: " + tongRoi + " đầu phun trong " + cum.Count + " cụm không được tính, tại " + string.Join(", ", cum.GetRange(0, Math.Min(4, cum.Count)).ConvertAll(c => c.Count + " đầu " + Cho(nut[c[0]])).ToArray()) + (cum.Count > 4 ? ", …" : "") + " (m, từ gốc tầng): nối ống hoặc chọn lại nguồn.");

                // đánh số theo toạ độ (làm tròn mm), không theo thứ tự vẽ: bộ giải hoà nhau thì lấy chỉ số nhỏ ⇒ xoá vẽ lại ống y chỗ cũ không đổi kết quả
                int[] moi = new int[nut.Count];
                List<int> ttNut = new List<int>(), ttDoan = new List<int>();
                for (int i = 0; i < nut.Count; i++) { moi[i] = -1; ttNut.Add(i); }
                ttNut.Sort(delegate(int a, int b)
                {
                    NutT p = nut[a], q = nut[b];
                    int c = p.Tang.CompareTo(q.Tang);
                    if (c == 0) c = Math.Round(p.X, 3).CompareTo(Math.Round(q.X, 3));
                    if (c == 0) c = Math.Round(p.Y, 3).CompareTo(Math.Round(q.Y, 3));
                    if (c == 0) c = Math.Round(p.Z, 3).CompareTo(Math.Round(q.Z, 3));
                    return c != 0 ? c : a.CompareTo(b);
                });
                foreach (int i in ttNut)
                {
                    bool giu = ke[i].Count > 0 || i == nguonSp || nguonHong.Contains(i) || nut[i].Loai == LoaiNut.OngDung;
                    if (!giu) continue;
                    NutT t = nut[i];
                    NutMang n = new NutMang();
                    n.Id = m.Nut.Count; n.Tang = t.Tang; n.X = t.X; n.Y = t.Y; n.Z = t.Z; n.Loai = t.Loai; n.K = t.K; n.NguonK = t.NguonK; n.ZDau = t.ZDau;
                    n.Huong = t.Huong; n.Handle = t.Handle;
                    if (n.Loai == LoaiNut.Hong) n.ZDau = t.Z;
                    moi[i] = n.Id;
                    m.Nut.Add(n);
                }
                for (int i = 0; i < doan.Count; i++) if (doan[i].Song) ttDoan.Add(i);
                ttDoan.Sort(delegate(int a, int b)
                {
                    DoanT p = doan[a], q = doan[b];
                    int c = Math.Min(moi[p.A], moi[p.B]).CompareTo(Math.Min(moi[q.A], moi[q.B]));
                    if (c == 0) c = Math.Max(moi[p.A], moi[p.B]).CompareTo(Math.Max(moi[q.A], moi[q.B]));
                    if (c == 0) c = p.Dn.CompareTo(q.Dn);
                    return c != 0 ? c : a.CompareTo(b);
                });
                foreach (int i in ttDoan)
                {
                    DoanT s = doan[i];
                    DoanMang d = new DoanMang();
                    d.Id = m.Doan.Count; d.Tu = moi[s.A]; d.Toi = moi[s.B]; d.Dn = s.Dn; d.KtGhiDe = s.Kt;
                    d.OngDung = s.OngDung; d.NhanhHong = s.NhanhHong; d.Khoa = s.Khoa; d.NguonDn = s.Dn > 0 ? s.NguonDn : "";
                    NutT a = nut[s.A], b = nut[s.B];
                    d.L = !double.IsNaN(s.LCo) ? s.LCo : (!double.IsNaN(s.LCung) ? s.LCung : Math.Sqrt(Sq(a.X - b.X) + Sq(a.Y - b.Y) + Sq(a.Z - b.Z)));
                    m.Doan.Add(d);
                    m.Nut[d.Tu].Ke.Add(d.Id); m.Nut[d.Toi].Ke.Add(d.Id);
                }
                m.NutNguon = nguonSp >= 0 ? moi[nguonSp] : -1;
                foreach (int h in nguonHong) if (moi[h] >= 0) m.NutNguonHong.Add(moi[h]);
                return m;
            }

            static double Sq(double x) { return x * x; }
            static double Kc(double x1, double y1, double x2, double y2) { return Math.Sqrt(Sq(x1 - x2) + Sq(y1 - y2)); }
            // điểm (tang, x, y) nằm trong r của nguồn chọn tay hoặc một cụm van ứng viên
            bool GanNguon(int tang, double x, double y, double r)
            {
                if (dq.Nguon != null && (int)dq.Nguon[2] == tang && Math.Sqrt(Sq(dq.Nguon[0] - x) + Sq(dq.Nguon[1] - y)) <= r) return true;
                foreach (double[] p in dq.UngVienNguon)
                    if ((int)p[2] == tang && Math.Sqrt(Sq(p[0] - x) + Sq(p[1] - y)) <= r) return true;
                return false;
            }
        }
    }
}
