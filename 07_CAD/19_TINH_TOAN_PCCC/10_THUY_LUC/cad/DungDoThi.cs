using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.ThuyLuc
{
    // Mục 4.2: DuLieuQuet → MangOng — gộp nút, tách chữ T / chữ thập, gắn đầu phun, tủ họng, ống đứng nhiều tầng,
    // chữ DN + lan DN theo đường chạy, chọn nguồn (sprinkler + mạch họng riêng), đếm thành phần rời.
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

        class NutT { public int Tang; public double X, Y, Z; public LoaiNut Loai; public double K = double.NaN, ZDau = double.NaN; public int Huong; public string Handle = "", NguonK = ""; }
        class DoanT
        {
            public int A, B, Tang, Dn; public string NguonDn = "", Khoa = "", NguonZ = "";
            public double Kt = double.NaN, LCung = double.NaN, LCo = double.NaN; public bool OngDung, NhanhHong, Song = true;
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
                NapDoan();
                TachGiao();
                TachChuT();
                DungLuoiDoan();
                GanDau();
                GanHong();
                GanOngDung();
                GanChuDn();
                LanDn();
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
                    if (double.IsNaN(t.CaoOng)) Bao("Tầng " + t.Ten + ": chưa nhập cao độ tim ống so với sàn — tạm lấy 0 m (nhập ở thẻ Tầng).");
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
                        Bao("Ống " + khoa + ": Z thật " + SoVn.VietGon(z, 4) + " m ≈ 0 (thường do bắt điểm 3D) — coi như chưa có Z, lấy cao độ tim ống tầng " + t.Ten + ".");
                        return t.CaoSan + CaoOng(t);
                    }
                    double zSan = dv.ZThatTuyetDoi ? z - t.CaoSan : z;
                    if (Math.Abs(zSan - CaoOng(t)) > dzMax)
                        Bao("Ống " + khoa + ": Z = " + SoVn.VietGon(zSan, 3) + " m so với sàn, khác cao độ tim ống tầng " + t.Ten + " (" + SoVn.VietGon(CaoOng(t), 3) +
                            " m) — không nối với ống chưa có Z (sửa Z hoặc cao tim ống).");
                }
                if (nguonZ == "z")
                {
                    if (dv.ZThatTuyetDoi) return z;
                    if (z >= 0.5 * CaoTang(t)) Bao("Z thật có thể là cao độ TUYỆT ĐỐI: đổi TL_Z_THAT (đang hiểu Z so với sàn tầng).");
                }
                return t.CaoSan + z;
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

            int ThemDoan(DoanT d)
            {
                if (d.A == d.B) return -1;
                long k = (long)Math.Min(d.A, d.B) * 10000000L + Math.Max(d.A, d.B);
                int cu;
                if (capDoan.TryGetValue(k, out cu) && doan[cu].Song)
                {
                    Bao("Đoạn chồng (trùng hai mút với đoạn đã có) đã bỏ: " + d.Khoa);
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
                    s.Kt = d.KtGhiDe; s.LCung = d.LCung;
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
                HashSet<long> daXet = new HashSet<long>();
                double dzMax = Math.Max(0.1, dsNut);
                foreach (List<int> ds in luoi.Values)
                    for (int p = 0; p < ds.Count; p++)
                        for (int q = p + 1; q < ds.Count; q++)
                        {
                            int i = Math.Min(ds[p], ds[q]), j = Math.Max(ds[p], ds[q]);
                            if (!daXet.Add((long)i * 10000000L + j)) continue;
                            DoanT s1 = doan[i], s2 = doan[j];
                            if (s1.Tang != s2.Tang || s1.A == s2.A || s1.A == s2.B || s1.B == s2.A || s1.B == s2.B) continue;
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
                            LayNut(s1.Tang, x, y, 0.5 * (z1 + z2));
                        }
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
                    DoanT c = new DoanT();
                    c.A = truoc; c.B = sau; c.Tang = s.Tang; c.Dn = s.Dn; c.NguonDn = s.NguonDn; c.Khoa = s.Khoa; c.NguonZ = s.NguonZ;
                    c.Kt = s.Kt; c.OngDung = s.OngDung; c.NhanhHong = s.NhanhHong;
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
                                if (n.Tang != tang || n.Loai == LoaiNut.Hong) continue;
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

            // ---------- bước 4: đầu phun ----------
            void GanDau()
            {
                int soLe = 0, soZRac = 0;
                foreach (DauTho d in dq.Dau)
                {
                    double kc;
                    int ni = GanVao(d.Tang, d.X, d.Y, dv.DsDau, false, out kc);
                    if (ni < 0) { m.DauLe.Add(d.Handle); soLe++; continue; }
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
                if (soLe > 0) m.CanhBao.Add(soLe + " đầu phun không nối ống (cách ống > " + SoVn.VietGon(dv.DsDau, 2) + " m): không tính, có vẽ.");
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
                // nhóm: theo tên; không tên ⇒ theo vị trí (≤ DsOngDung, khác tầng; union–find)
                int[] me = new int[n];
                for (int i = 0; i < n; i++) me[i] = i;
                for (int i = 0; i < n; i++)
                    for (int j = i + 1; j < n; j++)
                    {
                        OngDungTho a = dq.OngDung[i], b = dq.OngDung[j];
                        bool cung = ten[i] != "" && ten[i] == ten[j];
                        if (ten[i] == "" && ten[j] == "" && a.Tang != b.Tang && Math.Sqrt(Sq(a.X - b.X) + Sq(a.Y - b.Y)) <= dv.DsOngDung) cung = true;
                        if (cung) { int ra = GocUf(me, i), rb = GocUf(me, j); if (ra != rb) me[ra] = rb; }
                    }
                Dictionary<int, List<int>> nhom = new Dictionary<int, List<int>>();
                for (int i = 0; i < n; i++)
                {
                    int r = GocUf(me, i); List<int> ds;
                    if (!nhom.TryGetValue(r, out ds)) { ds = new List<int>(); nhom[r] = ds; }
                    ds.Add(i);
                }
                // nhóm không tên có hai ký hiệu cùng tầng (hai trục sát nhau, hợp bắc cầu) ⇒ tách thành trục bằng ghép một-một giữa tầng kề, không bỏ ký hiệu
                List<List<int>> dsNhom = new List<List<int>>();
                foreach (List<int> ds in nhom.Values)
                {
                    HashSet<int> tg = new HashSet<int>(); bool trung = false;
                    foreach (int i in ds) if (!tg.Add(dq.OngDung[i].Tang)) trung = true;
                    if (ten[ds[0]] != "" || !trung) { dsNhom.Add(ds); continue; }
                    Bao("Ống đứng không tên: " + ds.Count + " ký hiệu cách nhau ≤ " + SoVn.VietGon(dv.DsOngDung, 2) + " m có hai ký hiệu cùng tầng — đã ghép trục theo khoảng cách gần nhất giữa các tầng; nên đặt tên trục (XData / chữ \"ongdung\").");
                    dsNhom.AddRange(TachTruc(ds));
                }
                int soVoDanh = 0;
                foreach (List<int> ds in dsNhom)
                {
                    string tn = ten[ds[0]];
                    if (tn == "") tn = "?" + (++soVoDanh);
                    ds.Sort(delegate(int a, int b) { return Tang(dq.OngDung[a].Tang).CaoSan.CompareTo(Tang(dq.OngDung[b].Tang).CaoSan); });
                    List<int> nutDung = new List<int>(); List<int> moc = new List<int>();
                    HashSet<int> tangDaCo = new HashSet<int>();
                    foreach (int i in ds)
                    {
                        OngDungTho o = dq.OngDung[i];
                        if (!tangDaCo.Add(o.Tang)) { Bao("Ống đứng " + tn + ": hai ký hiệu cùng tầng " + Tang(o.Tang).Ten + " — bỏ ký hiệu " + o.Handle + "."); continue; }
                        double kc;
                        int ni = GanVao(o.Tang, o.X, o.Y, dv.DsDau, false, out kc);
                        if (ni < 0)
                        {
                            TangQuet t = Tang(o.Tang);
                            ni = TaoNut(o.Tang, o.X, o.Y, t.CaoSan + CaoOng(t));
                            if (!GanNguon(o.Tang, o.X, o.Y, 2 * dv.DsDau)) // chân ống đứng tại cụm van nguồn: không phải lỗi vẽ
                                Bao("Ống đứng " + tn + " tầng " + t.Ten + " không chạm ống.");
                        }
                        if (nut[ni].Loai == LoaiNut.Thuong) nut[ni].Loai = LoaiNut.OngDung;
                        if (nut[ni].Handle == "") nut[ni].Handle = o.Handle;
                        nutDung.Add(ni); moc.Add(i);
                    }
                    if (nutDung.Count < 2) { if (nutDung.Count == 1) Bao("Ống đứng " + tn + " chỉ có ở một tầng: chưa nối tầng nào."); continue; }
                    m.KyHieuDung["dung:" + tn] = moc.ConvertAll(i => dq.OngDung[i].Handle);
                    // DN: ký hiệu > chữ "dn" ≤ 1 m > DN lớn nhất các đoạn chạm nút dưới ("lan", đoán) > 0
                    int dn = 0; string nguon = "";
                    foreach (int i in moc) if (dq.OngDung[i].Dn > 0) { dn = ChuanDn(dq.OngDung[i].Dn); nguon = dq.OngDung[i].DnGoc >= 0 ? "nhap" : "xdata"; break; }
                    if (dn == 0)
                        foreach (int i in moc)
                        {
                            OngDungTho o = dq.OngDung[i];
                            foreach (ChuTho c in dq.Chu)
                                if (c.Loai == "dn" && c.Tang == o.Tang && Math.Sqrt(Sq(c.X - o.X) + Sq(c.Y - o.Y)) <= 1.0 && DocDn(c.Chu) > 0)
                                { dn = DocDn(c.Chu); nguon = "chu"; break; }
                            if (dn > 0) break;
                        }
                    bool doan_ = false;
                    if (dn == 0)
                    {
                        foreach (DoanT s in doan) if (s.Song && (s.A == nutDung[0] || s.B == nutDung[0]) && s.Dn > dn) dn = s.Dn;
                        if (dn > 0) { nguon = "lan"; doan_ = true; }
                    }
                    if (doan_) Bao("DN ống đứng " + tn + " đoán theo ống nối ở chân (DN" + dn + ") — kiểm ở thẻ Đoạn ống.");
                    for (int k = 0; k + 1 < nutDung.Count; k++)
                    {
                        NutT a = nut[nutDung[k]], b = nut[nutDung[k + 1]];
                        DoanT s = new DoanT();
                        s.A = nutDung[k]; s.B = nutDung[k + 1]; s.Tang = a.Tang; s.OngDung = true; s.Dn = dn; s.NguonDn = nguon;
                        s.Khoa = "dung:" + tn + "#" + a.Tang;
                        s.LCo = Math.Abs(b.Z - a.Z) + Math.Sqrt(Sq(a.X - b.X) + Sq(a.Y - b.Y));
                        ThemDoan(s);
                    }
                }
            }

            // ký hiệu không tên của một cụm ⇒ các trục: đi từ tầng thấp lên, mỗi tầng ghép tham lam theo khoảng cách ngang (≤ DsOngDung) một ký hiệu với
            // một trục đang mở; ký hiệu thừa mở trục mới. Trục không có ký hiệu ở tầng giữa vẫn mở cho tầng trên (như hợp nhất cũ).
            List<List<int>> TachTruc(List<int> ds)
            {
                List<int> s = new List<int>(ds);
                s.Sort(delegate(int a, int b) { int c = Tang(dq.OngDung[a].Tang).CaoSan.CompareTo(Tang(dq.OngDung[b].Tang).CaoSan); return c != 0 ? c : a.CompareTo(b); });
                List<List<int>> truc = new List<List<int>>();
                int k = 0;
                while (k < s.Count)
                {
                    int tang = dq.OngDung[s[k]].Tang;
                    List<int> tg = new List<int>();
                    while (k < s.Count && dq.OngDung[s[k]].Tang == tang) tg.Add(s[k++]);
                    List<double[]> cap = new List<double[]>();   // {khoảng cách, trục, ký hiệu}
                    for (int t = 0; t < truc.Count; t++)
                    {
                        OngDungTho e = dq.OngDung[truc[t][truc[t].Count - 1]];
                        foreach (int i in tg)
                        {
                            double d = Math.Sqrt(Sq(e.X - dq.OngDung[i].X) + Sq(e.Y - dq.OngDung[i].Y));
                            if (d <= dv.DsOngDung) cap.Add(new double[] { d, t, i });
                        }
                    }
                    cap.Sort(delegate(double[] p, double[] q) { int c = p[0].CompareTo(q[0]); return c != 0 ? c : p[1].CompareTo(q[1]); });
                    HashSet<int> trucDung = new HashSet<int>(), khDung = new HashSet<int>();
                    foreach (double[] c in cap)
                    {
                        int t = (int)c[1], i = (int)c[2];
                        if (trucDung.Contains(t) || khDung.Contains(i)) continue;
                        trucDung.Add(t); khDung.Add(i); truc[t].Add(i);
                    }
                    foreach (int i in tg) if (!khDung.Contains(i)) truc.Add(new List<int> { i });
                }
                return truc;
            }

            static int GocUf(int[] me, int x) { while (me[x] != x) { me[x] = me[me[x]]; x = me[x]; } return x; }

            static int DocDn(string chu)
            {
                if (chu == null) return 0;
                Match mm = Regex.Match(chu, @"(\d{2,3})");
                return mm.Success ? ChuanDn(int.Parse(mm.Groups[1].Value)) : 0;
            }

            // ---------- bước 7–8: chữ DN, lan DN ----------
            void GanChuDn()
            {
                foreach (ChuTho c in dq.Chu)
                {
                    if (c.Loai != "dn") continue;
                    int v = DocDn(c.Chu);
                    if (v <= 0) continue;
                    int tot = -1; double dTot = dv.DsChuDn + 1e-12;
                    long x0 = (long)Math.Floor(c.X - dv.DsChuDn), x1 = (long)Math.Floor(c.X + dv.DsChuDn);
                    long y0 = (long)Math.Floor(c.Y - dv.DsChuDn), y1 = (long)Math.Floor(c.Y + dv.DsChuDn);
                    for (long gx = x0; gx <= x1; gx++)
                        for (long gy = y0; gy <= y1; gy++)
                        {
                            List<int> ds;
                            if (!luoiDoan.TryGetValue(Khoa(c.Tang, gx, gy), out ds)) continue;
                            foreach (int i in ds)
                            {
                                DoanT s = doan[i];
                                if (!s.Song || s.Tang != c.Tang) continue;
                                NutT a = nut[s.A], b = nut[s.B];
                                double rx = b.X - a.X, ry = b.Y - a.Y, l2 = rx * rx + ry * ry;
                                if (l2 <= 0) continue;
                                double t = ((c.X - a.X) * rx + (c.Y - a.Y) * ry) / l2;
                                if (t < 0 || t > 1) continue;
                                double d = Math.Sqrt(Sq(a.X + t * rx - c.X) + Sq(a.Y + t * ry - c.Y));
                                if (d < dTot) { dTot = d; tot = i; }
                            }
                        }
                    if (tot >= 0 && doan[tot].Dn == 0) { doan[tot].Dn = v; doan[tot].NguonDn = "chu"; }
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
                if (dq.Nguon != null)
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
                        // đầu ống hở (kể cả chân / đỉnh ống đứng) của thành phần nhiều đầu phun nhất — như nhánh cụm van; rồi DN lớn, Z thấp, tầng thấp
                        List<int>[] ke = ke0;
                        int dauNg = -1;
                        for (int i = 0; i < nut.Count; i++)
                        {
                            if ((nut[i].Loai != LoaiNut.Thuong && nut[i].Loai != LoaiNut.OngDung) || ke[i].Count != 1) continue;
                            int c; dauTp.TryGetValue(tp0[i], out c);
                            int s = ng < 0 ? 1 : c.CompareTo(dauNg);
                            if (s == 0) s = DnKeMax(ke, i).CompareTo(DnKeMax(ke, ng));
                            if (s == 0 && Math.Abs(nut[i].Z - nut[ng].Z) > TriSoTl.HOA) s = nut[i].Z < nut[ng].Z ? 1 : -1;
                            if (s == 0) s = HangTang(nut[ng].Tang).CompareTo(HangTang(nut[i].Tang));
                            if (s == 0) { soHoa++; if (GanHon(0, nut[i].X, nut[i].Y, 0, nut[ng].X, nut[ng].Y)) s = 1; } else if (s > 0) soHoa = 0;
                            if (s > 0) { ng = i; dauNg = c; }
                        }
                        if (ng < 0 && nut.Count > 0) Bao("Không tìm được nguồn sprinkler (không có cụm van, không có đầu ống hở): chọn nguồn bằng nút Nguồn….");
                    }
                    if (soHoa > 0 && ng >= 0) BaoHoa("nguồn sprinkler", tot >= 0 ? "cụm van" : "đầu ống hở", soHoa + 1, nut[ng]);
                }
                if (ng >= 0) nut[ng].Loai = LoaiNut.Nguon;
                nguonSp = ng;

                // nguồn mạch họng riêng: mỗi thành phần không chứa nguồn sprinkler mà có tủ
                List<int>[] k2 = KeNut();
                int[] tp = ThanhPhan(k2);
                HashSet<int> tpTu = new HashSet<int>();
                for (int i = 0; i < nut.Count; i++) if (nut[i].Loai == LoaiNut.Hong && (ng < 0 || tp[i] != tp[ng])) tpTu.Add(tp[i]);
                List<string> tuLay = new List<string>();     // mạch họng riêng không có nguồn người dùng bấm
                foreach (int c in tpTu)
                {
                    int nh = -1;
                    if (dq.NguonHong != null)
                    {
                        double kc;
                        int thu = GanVao((int)dq.NguonHong[2], dq.NguonHong[0], dq.NguonHong[1], r, true, out kc);
                        if (thu >= 0 && thu < tp.Length && tp[thu] == c) nh = GanVao((int)dq.NguonHong[2], dq.NguonHong[0], dq.NguonHong[1], r, false, out kc);
                    }
                    bool tu = nh < 0;
                    if (tu)
                    {
                        List<int>[] ke = KeNut(); int soHoa = 0;
                        for (int i = 0; i < nut.Count; i++)
                        {
                            if (tp.Length <= i || tp[i] != c || nut[i].Loai != LoaiNut.Thuong || ke[i].Count != 1) continue;
                            int s = nh < 0 ? 1 : DnKeMax(ke, i).CompareTo(DnKeMax(ke, nh));
                            if (s == 0) { soHoa++; if (GanHon(0, nut[i].X, nut[i].Y, 0, nut[nh].X, nut[nh].Y)) s = 1; } else if (s > 0) soHoa = 0;
                            if (s > 0) nh = i;
                        }
                        if (soHoa > 0) BaoHoa("nguồn mạch họng riêng", "đầu ống hở", soHoa + 1, nut[nh]);
                    }
                    if (nh < 0) { Bao("Mạch họng riêng không có đầu ống để làm nguồn: tủ trong mạch đó tính như tủ ảo."); continue; }
                    if (tu) tuLay.Add("(" + SoVn.VietGon(nut[nh].X, 2) + "; " + SoVn.VietGon(nut[nh].Y, 2) + ")" + (dq.Tang.Count > 1 ? " tầng " + dq.Tang[nut[nh].Tang].Ten : ""));
                    nut[nh].Loai = LoaiNut.Nguon;
                    nguonHong.Add(nh);
                }
                // một mạch, chưa bấm nguồn: tự lấy là bình thường. Còn lại thường do ống vẽ hở: bỏ sót tổn thất đoạn phía trước mà PB vẫn ra
                if (tuLay.Count > 0 && (dq.NguonHong != null || tpTu.Count > 1))
                    Bao(tuLay.Count + " mạch họng riêng " + (dq.NguonHong != null ? "không nối tới nguồn họng đã chọn" : "rời nhau") + ", tự lấy nguồn tại đầu ống hở " +
                        string.Join(", ", tuLay.GetRange(0, Math.Min(6, tuLay.Count)).ToArray()) + (tuLay.Count > 6 ? ", …" : "") + " (m): nối lại ống nếu vẽ hở, hoặc chọn lại nguồn.");
            }
            void BaoHoa(string gi, string cho, int so, NutT n) { Bao(so + " " + cho + " như nhau để làm " + gi + ": tạm lấy " + cho + " tại (" + SoVn.VietGon(n.X, 2) + "; " + SoVn.VietGon(n.Y, 2) + " m) — chọn nguồn bằng nút Nguồn…."); }
            int nguonSp = -1; List<int> nguonHong = new List<int>();

            // ---------- bước 10: BFS, đánh Id, Ke ----------
            MangOng XuatMang()
            {
                List<int>[] ke = KeNut();
                int[] tp = ThanhPhan(ke);
                HashSet<int> tpNguon = new HashSet<int>();
                if (nguonSp >= 0) tpNguon.Add(tp[nguonSp]);
                foreach (int h in nguonHong) tpNguon.Add(tp[h]);
                Dictionary<int, int> dauRoi = new Dictionary<int, int>();
                for (int i = 0; i < nut.Count; i++)
                    if (nut[i].Loai == LoaiNut.DauPhun && !tpNguon.Contains(tp[i])) { int c; dauRoi.TryGetValue(tp[i], out c); dauRoi[tp[i]] = c + 1; }
                m.SoThanhPhanRoi = dauRoi.Count;
                foreach (KeyValuePair<int, int> kv in dauRoi)
                    m.CanhBao.Add("Phần mạng không nối nguồn: " + kv.Value + " đầu phun không được tính (nối ống hoặc chọn lại nguồn).");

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
