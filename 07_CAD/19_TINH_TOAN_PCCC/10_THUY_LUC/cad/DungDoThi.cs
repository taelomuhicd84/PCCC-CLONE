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

        // Ống đứng tự nối không có ký hiệu nào: MangOng.KyHieuDung ghi KHOA_TU_NOI + chỉ số tầng thay cho handle; DN sửa tay của nó vào DuLieuQuet.Chu, Loai = CHU_TU_NOI (PhienThuyLuc.ApDn)
        internal const string KHOA_TU_NOI = "tự nối ", CHU_TU_NOI = "tu_noi";

        class NutT { public int Tang; public bool Bo; /* đầu hở đã dời sang nút khác */ public bool MayDoan; /* ống đứng: mọi ký hiệu ở đây do máy đoán */ public double X, Y, Z; public LoaiNut Loai; public double K = double.NaN, ZDau = double.NaN; public bool ZDauRieng; public int Huong; public string Handle = "", NguonK = ""; }
        class DoanT
        {
            public int A, B, Tang, Dn; public string NguonDn = "", Khoa = "", NguonZ = "";
            public double Kt = double.NaN, LCung = double.NaN, LCo = double.NaN; public bool OngDung, NhanhHong, Song = true;
            public string Ky = ""; /* chữ ký nét; thiếu thì tên layer */ public int To = 1; /* bit tờ bản vẽ có ống này */
            public int DnBv = -1; /* cỡ trên bản vẽ, chưa kể số sửa tay (gồm cỡ của ống trùng nó); 0 = chưa có cỡ; −1 = không phải ống quét được */ public bool KhongCo; /* chính nét này không ghi cỡ */
            public string NguonBv = ""; /* nguồn của DnBv */ public int DnSua, DnLan; public string NguonSua = ""; /* số sửa tay / XData cất trong lúc gán, lan cỡ của bản vẽ (0 = không có); DnLan: cỡ của bản vẽ mà đoạn này đã lan đi, ghi lúc đặt lại số cất */
            public bool Mau; /* mẩu tự nối chỗ vẽ hở, không phải ống trên bản vẽ */
            public double ZA = double.NaN, ZB = double.NaN; /* cao độ ống ở đầu A, B khi khác nút (đoạn đứng nối nằm trong ống này); NaN = theo nút */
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

            // cùng bản vẽ, chưa áp số sửa tay ở thẻ Đoạn ống: chỗ lấy nguồn, chỗ nối tầng chọn theo cỡ ở đây; null = không có số sửa tay
            BoDung goc;
            static DuLieuQuet ChuaSua(DuLieuQuet dq)
            {
                DuLieuQuet g = Ban(dq);
                g.Doan = dq.Doan.ConvertAll(d => { if (d.DnGoc < 0) return d; d = Ban(d); d.Dn = d.DnGoc; d.NguonDn = d.NguonDnGoc; d.DnGoc = -1; return d; });
                g.OngDung = dq.OngDung.ConvertAll(o => { if (o.DnGoc < 0) return o; o = Ban(o); o.Dn = o.DnGoc; o.DnGoc = -1; return o; });
                return g;
            }

            public MangOng Chay()
            {
                if (dq.Doan.Exists(d => d.DnGoc >= 0) || dq.OngDung.Exists(o => o.DnGoc >= 0)) { goc = new BoDung(ChuaSua(dq), dv); goc.DungOng(); }
                DungOng();
                ChonNguon();
                BaoLanNhanh(true);
                MangOng kq = XuatMang(); MaiNha.Ap(kq, dq.Noc);
                return kq;
            }

            // mọi bước trước khi chọn nguồn
            void DungOng()
            {
                ChuanBiTang();
                GopTo();
                NapDoan();
                TachGiao();
                TachChuT();
                DungLuoiDoan();
                NoiKhacZ();
                NoiHo();
                GanDau();
                GanHong();
                GanOngDung();
                CatSua();
                GanChuDn();
                LanDn();
                LanKyVaThang();
                TraSua();
                if (quaGoc.Count > 0) Bao("Cỡ ống chính lan qua góc sang ống chỉ mang đầu phun, không có nhánh song song cùng kiểu nét nào ghi cỡ nhỏ hơn để so, tại " + string.Join(", ", quaGoc.ToArray()) + " — nếu đó là nhánh cuối thì ghi chữ DN hoặc nhập ở thẻ Đoạn ống.");
                if (nguocGoc.Count > 0) Bao("Cỡ ghi ở nhánh cuối lan ngược sang ống chính vẽ chung polyline, vì ống chính không ghi cỡ, tại " + Ke(nguocGoc) + " — ghi chữ DN cạnh ống chính hoặc nhập ở thẻ Đoạn ống.");
                BaoLanNhanh(false);
                SoCoTruc();
                DnOngDung();
                BaoChuLac();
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

            double ZDoan(TangQuet t, double z, string nguonZ, string cho, bool tangCoNaN)
            {
                if (double.IsNaN(z)) return t.CaoSan + CaoOng(t);
                if (nguonZ == "z" && tangCoNaN)
                {
                    // tầng trộn ống Z thật với ống chưa có Z: hai loại chỉ nối được khi cùng cao độ tim ống
                    double dzMax = Math.Max(0.1, dsNut);
                    if (!dv.ZThatTuyetDoi && Math.Abs(z) < dzMax)
                    {
                        if (!zKhong.Contains(cho)) zKhong.Add(cho);
                        return t.CaoSan + CaoOng(t);
                    }
                    double zSan = dv.ZThatTuyetDoi ? z - t.CaoSan : z;
                    if (Math.Abs(zSan - CaoOng(t)) > dzMax && !zLech.Exists(x => x.Key == cho)) zLech.Add(new KeyValuePair<string, string>(cho, " Z " + SoVn.VietGon(zSan, 3) + " m, tim ống tầng " + SoVn.VietGon(CaoOng(t), 3) + " m"));
                }
                if (nguonZ == "z")
                {
                    if (dv.ZThatTuyetDoi) return z;
                    if (z >= 0.5 * CaoTang(t)) Bao("Z thật có thể là cao độ TUYỆT ĐỐI: đổi TL_Z_THAT (đang hiểu Z so với sàn tầng).");
                }
                return t.CaoSan + z;
            }

            List<string> zKhong = new List<string>(); List<KeyValuePair<string, string>> zLech = new List<KeyValuePair<string, string>>();     // chỗ (giữa ống) của ống có Z thật ≈ 0 | khác cao tim ống, và hai cao độ

            // ---------- hai tờ của cùng một tầng (sprinkler + họng) ----------
            const double LECH_TO = 0.45;     // m, quy ước plugin: ống vẽ lại trên tờ kia lệch song song tới đây vẫn là một ống
            static readonly MethodInfo CHEP = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);
            static T Ban<T>(T o) { return (T)CHEP.Invoke(o, null); }
            Dictionary<DoanTho, int> bitTo = new Dictionary<DoanTho, int>();
            Dictionary<object, int> toGoc = new Dictionary<object, int>();   // tủ, chữ, ký hiệu ống đứng của tờ phụ ⇒ bit tờ
            // bit tờ của tủ, chữ, đầu phun, ký hiệu; tờ chính là 1; 0 = không có tờ nào gộp, khỏi xét
            int ToCua(object o) { int b; return toGoc.TryGetValue(o, out b) ? b : bitTo.Count > 0 ? 1 : 0; }
            // tủ, ký hiệu ống đứng: tờ sprinkler hay giữ ký hiệu của hệ họng làm nền, nên ký hiệu ở tờ chính không nói được nó thuộc ống tờ nào (0 = lấy ống gần nhất)
            int ToPhu(object o) { int b; return toGoc.TryGetValue(o, out b) ? b : 0; }

            // Gốc hai tờ để mặc định ở góc khung thì lệch nhau tuỳ tay khoanh: độ dời tờ phụ cho ống vẽ lại nằm trùng ống tờ chính; {0, 0} = đang khớp; null = không thấy, nhiều chỗ khớp như nhau, hoặc chưa đủ dấu hiệu hai tờ vẽ cùng một mạng; hai ca sau mà gần hết ống tờ phụ trùng ống cùng cỡ của tờ chính thì ngo = độ dời đó
            static double[] LechTo(List<DoanTho> ds, int toi, int tu, out double[] ngo)
            {
                const double O = 0.02, TRUNG = 0.1, GAN_HET = 0.65; // m: ô gom độ dời, ô ống tờ chính; phần ống tờ phụ trùng ống tờ chính
                ngo = null;
                Func<DoanTho, double> dai = d => Kc(d.X1, d.Y1, d.X2, d.Y2); Func<double, double, double, long> o = (x, y, r) => ((long)Math.Round(x / r) << 32) ^ (uint)(int)Math.Round(y / r);
                Func<int, List<DoanTho>> lay = t => { List<DoanTho> l = ds.FindAll(d => d.Tang == t); l.Sort((x, y) => dai(y).CompareTo(dai(x))); return l.GetRange(0, Math.Min(400, l.Count)); };
                Func<DoanTho, double[][]> mut = d => new double[][] { new double[] { d.X1, d.Y1 }, new double[] { d.X2, d.Y2 } };
                List<DoanTho> chinh = lay(toi), phu = lay(tu); Dictionary<long, int> nen = new Dictionary<long, int>(); List<double[]> diem = new List<double[]>();
                foreach (DoanTho d in chinh)
                    for (int i = 0, n = 1 + (int)(dai(d) / TRUNG); i <= n; i++)
                        for (int k = 0; k < 9; k++) { long e = o(d.X1 + (d.X2 - d.X1) * i / n + (k / 3 - 1) * TRUNG, d.Y1 + (d.Y2 - d.Y1) * i / n + (k % 3 - 1) * TRUNG, TRUNG); if (!nen.ContainsKey(e)) nen[e] = ChuanDn(d.Dn); }
                foreach (DoanTho d in phu) for (int i = 0, n = 1 + (int)dai(d); i < n; i++) diem.Add(new double[] { d.X1 + (d.X2 - d.X1) * (i + 0.5) / n, d.Y1 + (d.Y2 - d.Y1) * (i + 0.5) / n, ChuanDn(d.Dn) });
                Func<double, double, int> trung = (dx, dy) => diem.FindAll(p => nen.ContainsKey(o(p[0] + dx, p[1] + dy, TRUNG))).Count;
                // mỗi cặp đầu mút bỏ phiếu cho một độ dời; độ dời nhiều phiếu mới đo ống trùng
                Dictionary<long, double[]> phieu = new Dictionary<long, double[]>(); double[] v;
                foreach (DoanTho p in phu) foreach (double[] a in mut(p)) foreach (DoanTho q in chinh) foreach (double[] b in mut(q))
                {
                    long k = o(b[0] - a[0], b[1] - a[1], O); if (!phieu.TryGetValue(k, out v)) phieu[k] = v = new double[3];
                    v[0]++; v[1] += b[0] - a[0]; v[2] += b[1] - a[1];
                }
                List<double[]> xep = new List<double[]>(phieu.Values); xep.Sort((x, y) => y[0].CompareTo(x[0]));
                int khong = trung(0, 0), tot = 0, nhi = 0; double[] kq = null;
                for (int i = 0; i < xep.Count && i < 40; i++)
                {
                    double dx = xep[i][1] / xep[i][0], dy = xep[i][2] / xep[i][0]; int s = trung(dx, dy); bool cung = kq != null && Kc(dx, dy, kq[0], kq[1]) < LECH_TO;
                    if (s > tot) { if (!cung) nhi = tot; tot = s; kq = new double[] { dx, dy }; } else if (!cung) nhi = Math.Max(nhi, s);
                }
                bool lech = kq != null && Kc(kq[0], kq[1], 0, 0) > LECH_TO && tot > 2 * khong;
                if (lech && diem.FindAll(p => { int dn; return nen.TryGetValue(o(p[0] + kq[0], p[1] + kq[1], TRUNG), out dn) && (dn == 0 || p[2] == 0 || dn == (int)p[2]); }).Count >= GAN_HET * diem.Count) ngo = kq;
                if (!lech || tot * 2 < diem.Count || nhi > 0.9 * tot) return khong * 5 >= diem.Count ? new double[2] : null;
                // ống họng đi riêng song song ống sprinkler cũng trùng nét khi dời: chỉ tin khi từ 3 đầu mút tờ phụ (cách nhau > MUT_XA), không thẳng hàng, rơi đúng đầu mút tờ chính
                const double MUT_XA = 1; List<double[]> chung = new List<double[]>(); double[] a0 = null, b0 = null; double xa = 0;
                foreach (DoanTho p in phu) foreach (double[] a in mut(p))
                {
                    double x = a[0] + kq[0], y = a[1] + kq[1];
                    if (!chung.Exists(c => Kc(c[0], c[1], x, y) <= MUT_XA) && chinh.Exists(q => Kc(q.X1, q.Y1, x, y) <= TRUNG || Kc(q.X2, q.Y2, x, y) <= TRUNG)) chung.Add(new double[] { x, y });
                }
                foreach (double[] a in chung) foreach (double[] b in chung) { double d = Kc(a[0], a[1], b[0], b[1]); if (d > xa) { xa = d; a0 = a; b0 = b; } }
                return chung.Count > 2 && chung.Exists(c => Math.Abs((b0[0] - a0[0]) * (c[1] - a0[1]) - (b0[1] - a0[1]) * (c[0] - a0[0])) > MUT_XA * xa) ? kq : null;
            }

            // độ dời tờ tu về tờ toi; tờ nào có gốc người dùng đặt riêng thì tin, không dời; null = phải báo chọn gốc; ngo: không dời mà ống hai tờ sẽ trùng nhau nếu dời chừng đó
            double[] DoDoi(List<DoanTho> ds, int toi, int tu, out double[] ngo)
            {
                TangQuet a = Tang(tu), b = Tang(toi); ngo = null; bool gocA = a.Khung != null && !a.GocTuDong, gocB = b.Khung != null && !b.GocTuDong;
                if ((gocA && gocB) || (a.Khung == null && b.Khung == null)) return new double[2];
                double[] d = LechTo(ds, toi, tu, out ngo);
                if (gocA || gocB) { ngo = d ?? ngo; return new double[2]; }
                if (d != null) ngo = null;
                // hai khung cùng cỡ thường bắt cùng hai góc nhà: không thấy mạng trùng nhau (họng đi ống riêng) thì khỏi báo. Khung tên cùng khổ giấy cũng cùng cỡ mà nhà đặt lệch nhau: thấy mạng trùng nhau thì vẫn dời
                return d ?? (CungCo(a, b) ? new double[2] : null);
            }

            bool CungCo(TangQuet a, TangQuet b)
            {
                return a.Khung != null && b.Khung != null && Math.Max(Math.Abs(a.Khung[2] - a.Khung[0] - b.Khung[2] + b.Khung[0]), Math.Abs(a.Khung[3] - a.Khung[1] - b.Khung[3] + b.Khung[1])) * dq.HeSoMet <= 0.1;
            }

            static void DoiTo(DuLieuQuet g, int tu, double dx, double dy)
            {
                Converter<DoanTho, DoanTho> ong = d => { if (d.Tang != tu) return d; d = Ban(d); d.X1 += dx; d.X2 += dx; d.Y1 += dy; d.Y2 += dy; return d; };
                g.Doan = g.Doan.ConvertAll(ong); g.DoanNgoai = g.DoanNgoai.ConvertAll(ong); g.DoanLa = g.DoanLa.ConvertAll(ong);
                g.Hong = g.Hong.ConvertAll(d => { if (d.Tang != tu) return d; d = Ban(d); d.X += dx; d.Y += dy; return d; });
                g.OngDung = g.OngDung.ConvertAll(d => { if (d.Tang != tu) return d; d = Ban(d); d.X += dx; d.Y += dy; return d; });
                g.Chu = g.Chu.ConvertAll(d => { if (d.Tang != tu) return d; d = Ban(d); d.X += dx; d.Y += dy; if (d.Hop != null) d.Hop = new double[] { d.Hop[0] + dx, d.Hop[1] + dy, d.Hop[2] + dx, d.Hop[3] + dy }; return d; });
                g.Noc = g.Noc.ConvertAll(d => { if (d.Tang != tu) return d; d = Ban(d); d.X1 += dx; d.X2 += dx; d.Y1 += dy; d.Y2 += dy; return d; });
                Converter<double[], double[]> doi = p => { if (p == null || (int)p[2] != tu) return p; p = (double[])p.Clone(); p[0] += dx; p[1] += dy; return p; };
                g.UngVienNguon = g.UngVienNguon.ConvertAll(doi); g.NguonThem = g.NguonThem.ConvertAll(doi); g.Nguon = doi(g.Nguon); g.NguonHong = doi(g.NguonHong);
            }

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
                DuLieuQuet g = Ban(dq); Dictionary<int, int> soPhu = new Dictionary<int, int>(); Dictionary<OngDungTho, string> tenPhu = new Dictionary<OngDungTho, string>();     // ký hiệu giữ lại chưa có tên ⇒ tên ở tờ phụ
                foreach (KeyValuePair<int, int> kv in ve)
                {
                    int tu = kv.Key, toi = kv.Value, thu; List<string> gop;
                    double[] ngo, dich = DoDoi(g.Doan, toi, tu, out ngo); bool dichDuoc = dich != null && (dich[0] != 0 || dich[1] != 0);
                    if (dichDuoc) DoiTo(g, tu, dich[0], dich[1]);
                    // đánh số riêng trong từng tầng gộp: lấy theo chỉ số tờ thì hai tờ cách nhau 16 trùng bit
                    soPhu.TryGetValue(toi, out thu); soPhu[toi] = ++thu; int bit = 1 << Math.Min(thu, 30);
                    List<DoanTho> chinh = g.Doan.FindAll(d => d.Tang == toi), phu = g.Doan.FindAll(d => d.Tang == tu).ConvertAll(d => Ban(d));
                    foreach (DoanTho d in phu) d.Tang = toi;
                    phu = GopOng(chinh, phu, bit, out gop);
                    List<DoanTho> ds = g.Doan.FindAll(d => d.Tang != tu); ds.AddRange(phu); g.Doan = ds;
                    Converter<DoanTho, DoanTho> sangTo = d => { if (d.Tang != tu) return d; d = Ban(d); d.Tang = toi; toGoc[d] = bit; return d; };
                    g.DoanNgoai = g.DoanNgoai.ConvertAll(sangTo); g.DoanLa = g.DoanLa.ConvertAll(sangTo);
                    g.Hong = g.Hong.ConvertAll(h => { if (h.Tang != tu) return h; h = Ban(h); h.Tang = toi; toGoc[h] = bit; return h; });
                    g.Chu = g.Chu.ConvertAll(c => { if (c.Tang != tu) return c; c = Ban(c); c.Tang = toi; toGoc[c] = bit; return c; });
                    // ký hiệu trùng chỗ ở tờ phụ bị bỏ: nó chắc chắn thì ký hiệu giữ lại cũng chắc chắn; cỡ, tên của nó chuyển sang ký hiệu giữ lại gần nó nhất
                    List<OngDungTho> cu = g.OngDung;
                    g.OngDung = cu.ConvertAll(p =>
                    {
                        if (p.Tang != toi) return p;
                        List<OngDungTho> bo = cu.FindAll(o => o.Tang == tu && HopTruc(o, p) && Kc(o.X, o.Y, p.X, p.Y) <= LECH_TO); if (bo.Count == 0) return p;
                        int gocP; string tenP; OngDungTho q = Ban(p); if (toGoc.TryGetValue(p, out gocP)) toGoc[q] = gocP; if (tenPhu.TryGetValue(p, out tenP)) tenPhu[q] = tenP;
                        if (bo.Exists(o => !o.MayDoan)) q.MayDoan = false;
                        bo.RemoveAll(o => cu.Exists(k => k != p && k.Tang == toi && HopTruc(o, k) && Kc(o.X, o.Y, k.X, k.Y) < Kc(o.X, o.Y, p.X, p.Y) - TriSoTl.HOA));
                        bo.Sort((x, y) => Kc(x.X, x.Y, p.X, p.Y).CompareTo(Kc(y.X, y.Y, p.X, p.Y)));
                        foreach (OngDungTho o in bo)
                        {
                            if (!HopTruc(o, q)) continue;
                            int dn = ChuanDn(o.Dn), dnQ = ChuanDn(q.Dn);
                            if (dn > 0 && dnQ == 0) { q.Dn = o.Dn; q.DnGoc = o.DnGoc; q.DnXd = o.DnXd; }
                            else if (dn > 0 && dn != dnQ && q.DnGoc < 0) Bao("Ống đứng tại " + Cho(toi, p.X, p.Y) + ": tờ «" + Tang(toi).Ten + "» ghi DN" + dnQ + ", tờ «" + Tang(tu).Ten + "» ghi DN" + dn + " — lấy DN" + dnQ + ", kiểm ở thẻ Đoạn ống.");
                            if ((q.Ten ?? "").Trim() == "" && !tenPhu.ContainsKey(q) && (o.Ten ?? "").Trim() != "") tenPhu[q] = o.Ten;
                        }
                        return q;
                    });
                    List<OngDungTho> dung = g.OngDung.FindAll(o => o.Tang == toi);
                    g.OngDung = g.OngDung.FindAll(o => o.Tang != tu || !dung.Exists(p => HopTruc(o, p) && Kc(o.X, o.Y, p.X, p.Y) <= LECH_TO))
                        .ConvertAll(o => { if (o.Tang != tu) return o; o = Ban(o); o.Tang = toi; toGoc[o] = bit; return o; });
                    Converter<double[], double[]> doi = p => { if (p == null || (int)p[2] != tu) return p; p = (double[])p.Clone(); p[2] = toi; return p; };
                    g.Noc = g.Noc.ConvertAll(n => { if (n.Tang != tu) return n; n = Ban(n); n.Tang = toi; return n; });
                    g.UngVienNguon = g.UngVienNguon.ConvertAll(doi); g.NguonThem = g.NguonThem.ConvertAll(doi); g.Nguon = doi(g.Nguon); g.NguonHong = doi(g.NguonHong);
                    TangQuet a = Tang(tu), b = Tang(toi);
                    Bao("Tờ «" + a.Ten + "» cùng cao sàn " + SoVn.VietGon(a.CaoSan, 2) + " m, cùng cao tim ống với «" + b.Ten + "»: coi là một tầng" + (dichDuoc ? ", dời tờ này (" + SoVn.VietGon(dich[0], 2) + "; " + SoVn.VietGon(dich[1], 2) + ") m cho ống hai tờ trùng nhau" : "") + (gop.Count > 0 ? ", gộp " + gop.Count + " cạnh ống vẽ lại tại " + Ke(gop) : "") +
                        " — nếu là hai tầng khác nhau thì sửa cao sàn ở thẻ Tầng.");
                    if (ngo != null && (ngo[0] != 0 || ngo[1] != 0)) Bao("Ống của tờ «" + a.Ten + "» trùng ống tờ «" + b.Ten + "» nếu dời (" + SoVn.VietGon(ngo[0], 2) + "; " + SoVn.VietGon(ngo[1], 2) + ") m, plugin không tự dời vì " + ((a.Khung != null && !a.GocTuDong) || (b.Khung != null && !b.GocTuDong) ? "một tờ có điểm gốc đặt riêng" : "chưa chắc hai tờ vẽ cùng một mạng") + " — hai tờ đang lệch nhau thì chọn điểm gốc (giao trục chung) của cả hai tờ ở thẻ Tầng.");
                    else if (dich == null) Bao("Không thấy ống của tờ «" + a.Ten + "» trùng ống tờ «" + b.Ten + "» để tự khớp vị trí: hai tờ đang xếp theo góc khung — chọn điểm gốc (giao trục chung) của hai tờ ở thẻ Tầng.");
                }
                // tên của tờ phụ chỉ dùng khi ký hiệu cùng chỗ ở mọi tầng khác cũng có tên: trục được ghép theo tên, một tầng có tên một tầng không thì đứt trục
                foreach (KeyValuePair<OngDungTho, string> e in tenPhu)
                    if (!g.OngDung.Exists(o => o.Tang != e.Key.Tang && (o.Ten ?? "").Trim() == "" && !tenPhu.ContainsKey(o) && HopTruc(o, e.Key) && Kc(o.X, o.Y, e.Key.X, e.Key.Y) <= DOI_NHOM)) e.Key.Ten = e.Value;
                dq = g;
            }

            // Bỏ quãng ống tờ phụ trùng (song song, lệch ≤ LECH_TO) ống tờ chính; đầu các ống còn lại dời sang ống tờ chính để không mất chỗ nối
            List<DoanTho> GopOng(List<DoanTho> chinh, List<DoanTho> phu, int bit, out List<string> gop)
            {
                gop = new List<string>();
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
                            if (c.BoQua || !double.IsNaN(c.LCung) || lc <= dsNut || KhacXa(c.DnGoc >= 0 ? c.DnGoc : c.Dn, p.DnGoc >= 0 ? p.DnGoc : p.Dn) || Math.Abs(ux * (c.Y2 - c.Y1) - uy * (c.X2 - c.X1)) > 0.1 * lc) continue;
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
                    gop.Add(Cho(p.Tang, 0.5 * (p.X1 + p.X2), 0.5 * (p.Y1 + p.Y2)));
                    q.Sort((x, y) => x[0].CompareTo(y[0]));
                    foreach (double[] c in q) { int cu; if (!bitTo.TryGetValue(chinh[(int)c[2]], out cu)) cu = 1; bitTo[chinh[(int)c[2]]] = cu | bit; }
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
                    DoanT o = doan[cu], bo = d;
                    if (d.DnBv < 0 || o.DnBv < 0) { if (d.Dn > o.Dn && o.Dn > 0) { bo = o; doan[cu] = d; } }
                    else
                    {
                        if (GiuHon(d, o)) { bo = o; doan[cu] = d; }
                        DoanT giu = doan[cu]; giu.To |= bo.To;
                        if (HonCo(bo, giu) > 0) { if (giu.NguonDn != "nhap") { giu.Dn = bo.Dn; giu.NguonDn = bo.NguonDn; } giu.DnBv = bo.DnBv; giu.NguonBv = bo.NguonBv; }
                    }
                    if (!chong.Contains(bo.Khoa)) chong.Add(bo.Khoa);
                    return -1;
                }
                doan.Add(d);
                capDoan[k] = doan.Count - 1;
                return doan.Count - 1;
            }

            static int Bac(string nguon) { return nguon == "nhap" ? 2 : nguon == "xdata" ? 1 : 0; }
            // cỡ của BẢN VẼ trước, nguồn sau: số sửa tay nhỏ hơn không làm ống đang sửa thua ống trùng nó, nhánh nhỏ có XData không thắng ống chính nó đè lên
            static int HonCo(DoanT a, DoanT b) { int s = a.DnBv.CompareTo(b.DnBv); return s != 0 ? s : Bac(a.NguonDn).CompareTo(Bac(b.NguonDn)); }
            // giữ nét a hơn b: nét chưa có cỡ trước (thường là ống chính chờ chữ DN; nó nhận cỡ của nét kia nên chữ vẫn sửa lại được), rồi nét lớn; như nhau thì theo chữ ký, khoá, không theo thứ tự vẽ
            static bool GiuHon(DoanT a, DoanT b)
            {
                if (a.KhongCo != b.KhongCo) return a.KhongCo;
                int s = a.KhongCo ? (a.NguonDn == "nhap").CompareTo(b.NguonDn == "nhap") : HonCo(a, b); if (s == 0) s = string.CompareOrdinal(b.Ky, a.Ky); if (s == 0) s = string.CompareOrdinal(b.Khoa, a.Khoa);
                return s > 0;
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
                    string cho = tron && d.NguonZ == "z" ? Cho(d.Tang, 0.5 * (d.X1 + d.X2), 0.5 * (d.Y1 + d.Y2)) : "";
                    double z1 = ZDoan(t, d.Z1, d.NguonZ, cho, tron), z2 = ZDoan(t, d.Z2, d.NguonZ, cho, tron);
                    double l = !double.IsNaN(d.LCung) ? d.LCung : Math.Sqrt(Sq(d.X2 - d.X1) + Sq(d.Y2 - d.Y1) + Sq(z2 - z1));
                    if (l < dsNut) continue;
                    DoanT s = new DoanT();
                    s.A = LayNut(d.Tang, d.X1, d.Y1, z1); s.B = LayNut(d.Tang, d.X2, d.Y2, z2);
                    s.Tang = d.Tang; s.Dn = ChuanDn(d.Dn); s.NguonDn = s.Dn > 0 ? d.NguonDn : ""; s.Khoa = d.Khoa;
                    s.NguonZ = d.NguonZ == "z" && !dv.ZThatTuyetDoi && Math.Max(Math.Abs(d.Z1), Math.Abs(d.Z2)) < Math.Max(0.1, dsNut) ? "" : d.NguonZ;     // Z thật ≈ 0: ống không có cao độ riêng
                    s.DnBv = ChuanDn(d.DnGoc >= 0 ? d.DnGoc : d.Dn); s.KhongCo = s.DnBv == 0; s.NguonBv = s.KhongCo ? "" : d.DnGoc >= 0 ? d.NguonDnGoc : d.NguonDn;
                    s.Kt = d.KtGhiDe; s.LCung = d.LCung; s.Ky = string.IsNullOrEmpty(d.Ky) ? d.Layer ?? "" : d.Ky;
                    if (!bitTo.TryGetValue(d, out s.To)) s.To = 1;
                    ThemDoan(s);
                }
                if (zKhong.Count > 0) Bao(zKhong.Count + " ống có Z thật ≈ 0 (thường do bắt điểm 3D): coi như chưa có Z, lấy cao độ tim ống của tầng, tại " + Ke(zKhong) + ".");
                if (zLech.Count > 0) Bao(zLech.Count + " ống có Z so với sàn khác cao độ tim ống tầng: không nối với ống chưa có Z, tại " + Ke(zLech.ConvertAll(x => x.Key + x.Value)) + " (sửa Z hoặc cao tim ống).");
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
                    DoanT s = doan[i]; if (!s.Song || s.DnBv == 0) continue;      // cỡ của bản vẽ: DN sửa tay chỉ đổi cỡ, không đổi chỗ nối
                    foreach (int u in new int[] { s.A, s.B })
                    {
                        List<int> ds; NutT n = nut[u];
                        for (int o = 0; o < 9; o++)
                        {
                            if (!luoi.TryGetValue(Khoa(s.Tang, (long)Math.Floor(n.X + (o % 3 - 1) * dsNut), (long)Math.Floor(n.Y + (o / 3 - 1) * dsNut)), out ds)) continue;
                            foreach (int j in ds)
                            {
                                if (doan[j].DnBv < s.DnBv || !KhacXa(doan[j].DnBv, s.DnBv) || (doan[j].To & s.To) == 0) continue;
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
                            int nho = !KhacXa(s1.DnBv, s2.DnBv) ? -1 : s1.DnBv < s2.DnBv ? i : j; List<int> tu;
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
                    if (k > 0) c.ZA = double.NaN; if (k < cat.Count) c.ZB = double.NaN;
                    int id = ThemDoan(c);
                    if (id >= 0) moi.Add(id);
                    truoc = sau; tTruoc = tSau;
                }
                return moi;
            }

            // cao độ ống s tại tham số t (0 = đầu A)
            double ZTai(DoanT s, double t) { double a = double.IsNaN(s.ZA) ? nut[s.A].Z : s.ZA, b = double.IsNaN(s.ZB) ? nut[s.B].Z : s.ZB; return a + t * (b - a); }

            // các ống tại nút i khi ống nào cũng HẾT ở đó; null = có nét đi qua i (đỉnh giữa polyline, thân ống)
            List<int> DauMut(int i) { List<int> ds = OngTai(i); HashSet<string> net = new HashSet<string>(); return ds.Count > 0 && ds.TrueForAll(k => net.Add(Net(doan[k].Khoa))) ? ds : null; }

            // Đầu mút ống chạm ống khác cao độ (tê, cút, thẳng), ít nhất một bên có XData z ⇒ nối, đoạn đứng nằm trong ống có đầu mút. Hai ống cắt nhau giữa thân: vượt qua, không nối.
            void NoiKhacZ()
            {
                if (!doan.Exists(s => s.Song && s.NguonZ == "xdata")) return;
                for (int i = 0, so = nut.Count; i < so; i++)
                {
                    List<int> cua = DauMut(i), ds; if (cua == null) continue;
                    NutT n = nut[i]; bool xd = cua.Exists(k => doan[k].NguonZ == "xdata"); int tot = -1; double dzTot = double.MaxValue, tTot = 0;
                    for (int o = 0; o < 9; o++)
                    {
                        if (!luoiDoan.TryGetValue(Khoa(n.Tang, (long)Math.Floor(n.X + (o % 3 - 1) * dsNut), (long)Math.Floor(n.Y + (o / 3 - 1) * dsNut)), out ds)) continue;
                        foreach (int k in ds)
                        {
                            DoanT d = doan[k]; if (!d.Song || d.A == i || d.B == i || !(xd || d.NguonZ == "xdata") || !cua.Exists(e => (doan[e].To & d.To) != 0)) continue;
                            NutT a = nut[d.A], b = nut[d.B]; double rx = b.X - a.X, ry = b.Y - a.Y, t = Math.Max(0, Math.Min(1, ((n.X - a.X) * rx + (n.Y - a.Y) * ry) / Math.Max(1e-12, rx * rx + ry * ry)));
                            double dz = Math.Abs(ZTai(d, t) - n.Z); if (Kc(a.X + t * rx, a.Y + t * ry, n.X, n.Y) <= dsNut && dz < dzTot) { dzTot = dz; tot = k; tTot = t; }
                        }
                    }
                    if (tot < 0) continue;
                    DoanT kia = doan[tot]; NutT p = nut[kia.A], q = nut[kia.B]; double l = Kc(p.X, p.Y, q.X, q.Y); int j = tTot * l <= dsNut ? kia.A : (1 - tTot) * l <= dsNut ? kia.B : -1, bo = i;
                    if (j < 0)
                    {
                        j = TaoNut(n.Tang, p.X + tTot * (q.X - p.X), p.Y + tTot * (q.Y - p.Y), ZTai(kia, tTot));
                        foreach (int id in TachNhieu(tot, new List<double[]> { new double[] { tTot, j } })) DangKyDoan(luoiDoan, id, 0);
                    }
                    else
                    {
                        // hai bên đều là đầu mút: đoạn đứng theo ống nhỏ, bằng nhau thì theo ống cao; không theo thứ tự vẽ
                        List<int> cuaJ = DauMut(j); Converter<List<int>, int> lon = x => { int v = 0; foreach (int e in x) v = Math.Max(v, doan[e].DnBv); return v; };
                        if (cuaJ != null && (lon(cua) != lon(cuaJ) ? lon(cua) > lon(cuaJ) : n.Z < nut[j].Z)) { bo = j; j = i; cua = cuaJ; }
                    }
                    if (cua.Exists(e => { int v = doan[e].A == bo ? doan[e].B : doan[e].A; return v == j || OngTai(j).Exists(k => doan[k].A == v || doan[k].B == v); })) continue;     // hai ống chồng nhau trên mặt bằng, khác cao độ: đã nối ở đầu kia
                    nut[bo].Bo = true;
                    foreach (int e in cua)
                    {
                        DoanT s = doan[e], c = s.Chep(); s.Song = false; capDoan.Remove((long)Math.Min(s.A, s.B) * 10000000L + Math.Max(s.A, s.B));
                        if (c.A == bo) { if (double.IsNaN(c.ZA)) c.ZA = nut[bo].Z; c.A = j; } else { if (double.IsNaN(c.ZB)) c.ZB = nut[bo].Z; c.B = j; }
                        int id = ThemDoan(c); if (id >= 0) DangKyDoan(luoiDoan, id, 0);
                    }
                }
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

            // như GanVao, ống của tờ mình trước; tờ mình không có ống trong tầm mới lấy ống tờ gộp chung
            int GanVaoTo(int tang, double x, double y, double r, int to, out double kc)
            {
                int i = GanVao(tang, x, y, r, false, out kc, to);
                return i >= 0 || to == 0 ? i : GanVao(tang, x, y, r, false, out kc);
            }

            // trả nút gần nhất (≤ r, khoảng cách bằng) đã gắn vào mạng; tách đoạn nếu cần; −1 nếu không có. chiXem: chỉ đo, không tách; to ≠ 0: chỉ ống của tờ đó
            int GanVao(int tang, double x, double y, double r, bool chiXem, out double kc, int to = 0)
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
                                if (!s.Song || s.Tang != tang || (to != 0 && (s.To & to) == 0)) continue;
                                NutT a = nut[s.A], b = nut[s.B];
                                double rx = b.X - a.X, ry = b.Y - a.Y, l2 = rx * rx + ry * ry;
                                double t = l2 > 0 ? Math.Max(0, Math.Min(1, ((x - a.X) * rx + (y - a.Y) * ry) / l2)) : 0;
                                double cx = a.X + t * rx, cy = a.Y + t * ry, d = Math.Sqrt(Sq(cx - x) + Sq(cy - y));
                                if (GanHon(d, cx, cy, kc, xTot, yTot)) { kc = d; xTot = cx; yTot = cy; sTot = i; tTot = t; nTot = -1; }
                            }
                        if (to == 0 && luoiNut.TryGetValue(Khoa(tang, gx, gy), out ds))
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
                double px = na.X + tTot * (nb.X - na.X), py = na.Y + tTot * (nb.Y - na.Y), pz = ZTai(sd, tTot);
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
            int NutTaiCho(int tang, double x, double y, double z, int to)
            {
                double kc; int j = GanVao(tang, x, y, dsNut, false, out kc, to);
                return j >= 0 && Math.Abs(nut[j].Z - z) <= Math.Max(0.1, dsNut) ? j : TaoNut(tang, x, y, z);
            }

            // các đoạn còn sống tại nút i (nới 1e-6 m vì nút nằm đúng mép ô lưới)
            List<int> OngTai(int i)
            {
                NutT n = nut[i]; List<int> ds; SortedSet<int> kq = new SortedSet<int>();
                foreach (double dx in new double[] { -1e-6, 1e-6 })
                    foreach (double dy in new double[] { -1e-6, 1e-6 })
                        if (luoiDoan.TryGetValue(Khoa(n.Tang, (long)Math.Floor(n.X + dx), (long)Math.Floor(n.Y + dy)), out ds))
                            foreach (int k in ds) if (doan[k].Song && (doan[k].A == i || doan[k].B == i)) kq.Add(k);
                return new List<int>(kq);
            }

            // ống tại nút i đi thẳng tiếp sang j nhất
            DoanT OngThang(List<int> ds, int i, int j)
            {
                NutT n = nut[i], g = nut[j]; DoanT tot = null; double cTot = 0;
                foreach (int k in ds)
                {
                    NutT a = nut[doan[k].A == i ? doan[k].B : doan[k].A]; double c = ((n.X - a.X) * (g.X - n.X) + (n.Y - a.Y) * (g.Y - n.Y)) / Math.Max(1e-9, Kc(n.X, n.Y, a.X, a.Y));
                    if (tot == null || c > cTot + 1e-9) { tot = doan[k]; cTot = c; }
                }
                return tot;
            }

            // dời đầu ống hở i tới nút j; mẩu cụt i–j thì bỏ. Nút i đã có ống khác bám vào thì thêm mẩu ống i–j: dời một ống sẽ bỏ rơi ống kia
            bool NoiVe(int i, int j)
            {
                if (i == j) return false;
                List<int> ds = OngTai(i); if (ds.Count == 0) return false;
                if (ds.Count > 1) { ThemMau(OngThang(ds, i, j), i, j); return true; }
                NutT n = nut[i]; DoanT s = doan[ds[0]], c = s.Chep();
                s.Song = false; capDoan.Remove((long)Math.Min(s.A, s.B) * 10000000L + Math.Max(s.A, s.B)); n.Bo = true;
                if (c.A == i) c.A = j; else c.B = j;
                if (c.A == c.B) return true;
                if (!double.IsNaN(c.LCung)) c.LCung += Kc(n.X, n.Y, nut[j].X, nut[j].Y);
                int id = ThemDoan(c); if (id >= 0) DangKyDoan(luoiDoan, id, 0);
                return true;
            }

            void ThemMau(DoanT mau, int i, int j)
            {
                DoanT c = mau.Chep(); c.A = i; c.B = j; c.LCung = c.ZA = c.ZB = double.NaN; c.Mau = true;
                int id = ThemDoan(c); if (id >= 0) DangKyDoan(luoiDoan, id, 0);
            }

            void NoiHo()
            {
                List<int>[] ke = KeNut(); double dzMax = Math.Max(0.1, dsNut);
                List<int> ho = new List<int>(); Dictionary<int, double[]> huong = new Dictionary<int, double[]>(); Dictionary<int, DoanT> ong = new Dictionary<int, DoanT>();
                for (int i = 0; i < nut.Count; i++)
                {
                    if (ke[i].Count != 1) continue;
                    DoanT s = doan[ke[i][0]]; NutT a = nut[s.A == i ? s.B : s.A], n = nut[i]; double l = Kc(a.X, a.Y, n.X, n.Y);
                    if (l < 1e-9 || !double.IsNaN(s.LCung)) continue;
                    ho.Add(i); huong[i] = new double[] { (n.X - a.X) / l, (n.Y - a.Y) / l }; ong[i] = s;
                }
                // ống cắt ở mép ký hiệu đầu phun ⇒ kéo tới tâm (hai nửa hai bên ký hiệu nối lại). shortcut: duyệt đầu hở × đầu phun, lưới ô khi bản vẽ quá ~10 000 đầu
                List<string> keo = new List<string>(), noi = new List<string>(); HashSet<int> coDau = new HashSet<int>();
                foreach (int i in ho)
                {
                    NutT n = nut[i]; double[] u = huong[i]; DauTho tot = null; double dTot = HO_DAU;
                    foreach (DauTho d in dq.Dau)
                    {
                        double dx = d.X - n.X, dy = d.Y - n.Y;
                        if (d.Tang != n.Tang || Kc(d.X, d.Y, n.X, n.Y) > dv.DsDau + HO_NGANG) continue;
                        coDau.Add(i);
                        double doc = dx * u[0] + dy * u[1];
                        if (doc > 1e-6 && doc <= dTot && Math.Abs(dx * u[1] - dy * u[0]) <= HO_NGANG) { dTot = doc; tot = d; }
                    }
                    if (tot != null && NoiVe(i, NutTaiCho(n.Tang, tot.X, tot.Y, n.Z, ong[i].To)) && dTot > dsNut) keo.Add(Cho(n));
                }
                // ống cắt ở mép ký hiệu ống đứng ⇒ tâm trục
                foreach (OngDungTho o in dq.OngDung)
                    foreach (int i in ho)
                    {
                        NutT n = nut[i];
                        if (n.Bo || !(o.R > 0) || n.Tang != o.Tang || Kc(n.X, n.Y, o.X, o.Y) > Math.Min(o.R, HO_DAU) + dsNut) continue;
                        NoiVe(i, NutTaiCho(n.Tang, o.X, o.Y, n.Z, ong[i].To)); coDau.Add(i);
                    }
                ho.RemoveAll(i => nut[i].Bo || coDau.Contains(i));
                // đầu ống dừng ngay trước thân ống kia (cùng tờ, như TachGiao: ống họng dừng cạnh nhánh sprinkler của tờ kia là hai ống khác nhau)
                List<string> khacTo = new List<string>();
                foreach (int i in ho)
                {
                    NutT n = nut[i]; double[] u = huong[i]; double tTot = HO_THAN + 1e-9; bool kia = false;
                    HashSet<int> gan = new HashSet<int>(); List<int> ds;
                    NutT toi = new NutT(); toi.X = n.X + HO_THAN * u[0]; toi.Y = n.Y + HO_THAN * u[1];
                    DuyetO(n, toi, 1e-6, delegate(long x, long y) { if (luoiDoan.TryGetValue(Khoa(n.Tang, x, y), out ds)) gan.UnionWith(ds); });     // mọi ô trên đường kéo, kể cả góc ô chỉ lướt qua
                    foreach (int k in gan)
                    {
                        DoanT s = doan[k]; if (!s.Song || s.A == i || s.B == i) continue;
                        NutT a = nut[s.A], b = nut[s.B]; double sx = b.X - a.X, sy = b.Y - a.Y, l = Math.Sqrt(sx * sx + sy * sy), den = u[0] * sy - u[1] * sx;
                        if (l < 1e-9 || Math.Abs(den) < 0.3 * l) continue;
                        double t = ((a.X - n.X) * sy - (a.Y - n.Y) * sx) / den, w = ((a.X - n.X) * u[1] - (a.Y - n.Y) * u[0]) / den;
                        if (t > 0 && t < tTot && w * l >= -dsNut && (w - 1) * l <= dsNut && Math.Abs(ZTai(s, Math.Max(0, Math.Min(1, w))) - n.Z) <= dzMax) { if ((s.To & ong[i].To) != 0) tTot = t; else kia = true; }
                    }
                    if (tTot <= HO_THAN && NoiVe(i, NutTaiCho(n.Tang, n.X + tTot * u[0], n.Y + tTot * u[1], n.Z, ong[i].To))) noi.Add(Cho(n));
                    else if (kia && TuGan(n) == null) khacTo.Add(Cho(n));     // ống hết tại tủ của nó thì không phải vẽ hụt
                }
                // hai đầu hở đối nhau, thẳng hàng, cùng chữ ký: nét ngắt tại van / công tắc dòng chảy
                List<double[]> cap = new List<double[]>();
                for (int p = 0; p < ho.Count; p++)
                    for (int q = p + 1; q < ho.Count; q++)
                    {
                        NutT a = nut[ho[p]], b = nut[ho[q]]; double dx = b.X - a.X, dy = b.Y - a.Y, d = Math.Sqrt(dx * dx + dy * dy);
                        if (a.Bo || b.Bo || a.Tang != b.Tang || d > HO_VAN || Math.Abs(a.Z - b.Z) > dzMax || ong[ho[p]].Ky != ong[ho[q]].Ky) continue;
                        double[] u = huong[ho[p]], v = huong[ho[q]];
                        if (u[0] * v[0] + u[1] * v[1] > -0.99 || dx * u[0] + dy * u[1] <= 0 || Math.Abs(dx * u[1] - dy * u[0]) > HO_NGANG) continue;
                        HongTho ta = TuGan(a), tb = TuGan(b); if (ta != null && tb != null && ta != tb) continue;     // hai tủ lưng đối lưng, mỗi tủ một ống cấp; ống cắt hai bên ký hiệu của một tủ thì vẫn nối
                        if ((ong[ho[p]].To & ong[ho[q]].To) == 0) { if (ta == null && tb == null) khacTo.Add(Cho(a)); continue; }
                        cap.Add(new double[] { d, ho[p], ho[q] });
                    }
                cap.Sort((p, q) => p[0].CompareTo(q[0])); HashSet<int> daNoi = new HashSet<int>();
                foreach (double[] c in cap)
                {
                    int p = (int)c[1], q = (int)c[2]; if (nut[p].Bo || nut[q].Bo || daNoi.Contains(p) || daNoi.Contains(q)) continue;
                    // thêm mẩu ống, không dời đầu nào: nhánh vừa nối vào đầu hở còn nguyên, và nút không đổi chỗ theo ống nào vẽ trước
                    DoanT a = OngThang(OngTai(p), p, q), b = OngThang(OngTai(q), q, p); if (a == null || b == null) continue;
                    ThemMau(GiuHon(a, b) ? a : b, p, q); daNoi.Add(p); daNoi.Add(q); noi.Add(Cho(nut[p]));
                }
                if (khacTo.Count > 0) Bao(khacTo.Count + " đầu ống dừng ngay trước ống của tờ khác: không tự nối vì có thể là hai hệ ống riêng, tại " + Ke(khacTo) + " — nếu nước đi từ ống kia sang thì vẽ đầu ống chạm vào ống đó.");
                if (keo.Count > 0) Bao(keo.Count + " đầu ống vẽ dừng ở mép ký hiệu đầu phun: đã kéo tới tâm đầu, tại " + Ke(keo) + ".");
                if (noi.Count > 0) Bao("Tự nối " + noi.Count + " chỗ ống vẽ hở (ngắt ≤ " + SoVn.VietGon(HO_VAN, 1) + " m tại van, hụt ≤ " + SoVn.VietGon(HO_THAN, 1) + " m trước ống kia): " + Ke(noi) + " — không đúng thì sửa nét trên bản vẽ.");
            }
            HongTho TuGan(NutT n)
            {
                HongTho tot = null; double d = HO_DAU + TriSoTl.HOA;
                foreach (HongTho h in dq.Hong) if (h.Tang == n.Tang && Kc(h.X, h.Y, n.X, n.Y) < d) { d = Kc(h.X, h.Y, n.X, n.Y); tot = h; }
                return tot;
            }
            string Cho(NutT n) { return Cho(n.Tang, n.X, n.Y); }
            string Cho(DoanT s) { return Cho(s.Tang, 0.5 * (nut[s.A].X + nut[s.B].X), 0.5 * (nut[s.A].Y + nut[s.B].Y)); }
            string Cho(int tang, double x, double y) { return "(" + SoVn.VietGon(x, 2) + "; " + SoVn.VietGon(y, 2) + (dq.Tang.Count > 1 ? " " + Tang(tang).Ten : "") + ")"; }
            static string Ke(List<string> ds) { return string.Join(", ", ds.GetRange(0, Math.Min(6, ds.Count)).ToArray()) + (ds.Count > 6 ? ", …" : ""); }

            // ---------- bước 4: đầu phun ----------
            void GanDau()
            {
                int soLe = 0, soZRac = 0; List<string> trung = new List<string>();
                foreach (DauTho d in dq.Dau)
                {
                    double kc;
                    int ni = GanVaoTo(d.Tang, d.X, d.Y, dv.DsDau, ToCua(d), out kc);
                    if (ni < 0) { m.DauLe.Add(d.Handle); soLe++; continue; }
                    NutT n = nut[ni];
                    if (n.Loai == LoaiNut.DauPhun) { trung.Add(Cho(n)); continue; }
                    n.Loai = LoaiNut.DauPhun; n.K = d.K; n.NguonK = d.NguonK; n.Huong = d.Huong; n.Handle = d.Handle;
                    TangQuet t = Tang(d.Tang);
                    double dau = d.Huong == 0 ? -1 : (d.Huong == 1 ? 1 : 0);
                    // quy tắc bước 1 của ống (4.2): chỉ NguonZ "z" mới tuyệt đối; XData z luôn so với sàn
                    // Z thật ≈ 0 so với sàn (bắt điểm 3D, block chèn ở Z 1 mm): đầu phun không nằm sát sàn ⇒ coi như chưa có Z, như "Z rác" của ống
                    bool zRac = d.NguonZ == "z" && !dv.ZThatTuyetDoi && Math.Abs(d.Z) < Math.Max(0.1, dsNut);
                    if (zRac) soZRac++;
                    n.ZDauRieng = !double.IsNaN(d.Z) && !zRac;
                    n.ZDau = n.ZDauRieng ? ZDoan(t, d.Z, d.NguonZ, "", false) : n.Z + dau * dv.ChenhDau;
                }
                if (trung.Count > 0) Bao(trung.Count + " đầu phun trùng chỗ đầu khác: đã bỏ, mỗi chỗ giữ một đầu, tại " + Ke(trung) + ".");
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
                    int ni = GanVaoTo(h.Tang, h.X, h.Y, dv.DsHong, ToPhu(h), out kc);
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
                    TrucT tr = new TrucT(); tr.Ten = tn; int soCham = 0; bool doan1 = ten[ds[0]] == "" && ds.TrueForAll(i => dq.OngDung[i].MayDoan);     // một tầng chắc chắn thì cả trục chắc chắn
                    foreach (int i in ds)
                    {
                        OngDungTho o = dq.OngDung[i];
                        double kc;
                        int ni = GanVaoTo(o.Tang, o.X, o.Y, dv.DsDau, ToPhu(o), out kc);
                        // ống sát đó là của ký hiệu khác gần hơn (trục xả cạnh trục cấp) ⇒ ký hiệu này không chạm ống
                        if (ni >= 0 && dq.OngDung.Exists(p => p != o && p.Tang == o.Tang && Kc(p.X, p.Y, nut[ni].X, nut[ni].Y) < Kc(o.X, o.Y, nut[ni].X, nut[ni].Y) - TriSoTl.HOA)) ni = -1;
                        if (ni >= 0) soCham++;
                        else
                        {
                            TangQuet t = Tang(o.Tang);
                            ni = TaoNut(o.Tang, o.X, o.Y, t.CaoSan + CaoOng(t));
                            if (!GanNguon(o.Tang, o.X, o.Y, 2 * dv.DsDau)) khongCham.Add(Cho(nut[ni])); // chân ống đứng tại cụm van nguồn: không phải lỗi vẽ
                        }
                        nut[ni].MayDoan = doan1 && (nut[ni].Loai != LoaiNut.OngDung || nut[ni].MayDoan);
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
                        OngDungTho o = tr.KyHieu[i]; ChuTho lay = null;
                        double gan = double.MaxValue, ng;
                        foreach (ChuTho x in dq.Chu)
                        {
                            double d = Kc(x.X, x.Y, o.X, o.Y); int v = x.Loai == "dn" && x.Tang == o.Tang && !chuCuaOng.Contains(x) && d <= 1.0 ? DocDn(x.Chu) : 0;
                            if (v == 0 || dq.OngDung.Exists(p => p != o && p.Tang == o.Tang && Kc(x.X, x.Y, p.X, p.Y) < d - TriSoTl.HOA)) continue;     // chữ của trục khác gần nó hơn
                            if (chuNgoai.TryGetValue(x, out ng) && ng < d - TriSoTl.HOA) continue;     // chữ của ống hệ khác
                            if (d < gan - TriSoTl.HOA || (d <= gan + TriSoTl.HOA && v < dn)) { gan = d; dn = v; nguon = "chu"; lay = x; }
                        }
                        if (lay != null) chuCuaOng.Add(lay);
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

            // Cỡ ống đứng đọc ở mũi chỉ, ở chữ cạnh ký hiệu nhỏ hơn mọi ống nối vào nó từ 2 cấp: có thể là mũi của trục khác đứng sát bên. So sau khi cỡ ống đã gán, lan xong
            void SoCoTruc()
            {
                foreach (OngDungTho o in dq.OngDung)
                {
                    int ong = 0, dn = ChuanDn(o.Dn), to = ToCua(o); if (dn == 0 || o.DnXd || o.DnGoc >= 0) continue;
                    foreach (DoanT s in doan)
                    {
                        if (!s.Song || s.OngDung || s.NhanhHong || s.Dn == 0 || s.Tang != o.Tang || (to != 0 && (s.To & to) == 0) || (ong > 0 && s.Dn >= ong)) continue;
                        NutT a = nut[s.A], b = nut[s.B]; double rx = b.X - a.X, ry = b.Y - a.Y, t = Math.Max(0, Math.Min(1, ((o.X - a.X) * rx + (o.Y - a.Y) * ry) / Math.Max(1e-12, rx * rx + ry * ry)));
                        if (Kc(a.X + t * rx, a.Y + t * ry, o.X, o.Y) <= NhanDang.R_MUI_DUNG) ong = s.Dn;
                    }
                    if (ong > dn && KhacXa(dn, ong)) Bao("Ống đứng tại " + Cho(o.Tang, o.X, o.Y) + " (m) lấy DN" + dn + " theo chữ ở mũi chỉ hoặc chữ viết cạnh ký hiệu, nhỏ hơn ống nối vào nó (DN" + ong + "): kiểm lại chữ đó có đúng của trục này không.");
                }
            }

            // hai ký hiệu có thể là một trục: cỡ đã biết không lệch quá 2 cấp (trục cấp DN125 ≠ ống xả DN32); không biết cỡ thì so bán kính ký hiệu
            static bool HopTruc(OngDungTho a, OngDungTho b)
            {
                int da = ChuanDn(a.DnGoc >= 0 ? a.DnGoc : a.Dn), db = ChuanDn(b.DnGoc >= 0 ? b.DnGoc : b.Dn);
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
            // m, quy ước plugin: chữ cách ống tới chuXa vẫn nhận khi chỉ có một ống hợp hướng, hợp cỡ quanh nó; tới chuKhop khi khớp đúng cỡ layer của ống. Hai số ứng với
            // TL_DS_CHU_DN mặc định 0,6 m và đổi theo ô đó; chặn ở CHU_TRAN vì ô nhận tới 2 000 m, lưới quanh mỗi chữ sẽ thành hàng triệu ô
            const double DS_CHU = 0.6, CHU_XA = 0.95, CHU_KHOP = 1.5, CHU_TRAN = 5, PHAT_CAP = 0.3;      // PHAT_CAP: mỗi cấp cỡ lệch layer (chưa biết cỡ, không song song: một cấp) coi như xa thêm 0,3 m

            // Gán chữ và lan cỡ chạy trên cỡ của BẢN VẼ; số sửa tay cất đi, đặt lại sau cùng, đúng đoạn được sửa ⇒ sửa một đoạn không đổi cỡ đoạn khác
            void CatSua()
            {
                foreach (DoanT s in doan)
                {
                    if (s.NguonDn != "nhap" || s.DnBv < 0) continue;
                    s.DnSua = s.Dn; s.NguonSua = s.NguonDn; s.Dn = s.DnBv; s.NguonDn = s.NguonBv == "nhap" ? "layer" : s.NguonBv;
                }
            }
            void TraSua()
            {
                bool co = false;
                foreach (DoanT s in doan)
                {
                    if (s.DnBv >= 0 && s.NguonBv != "xdata") s.DnBv = s.Dn;
                    if (s.DnSua <= 0) continue;
                    s.DnLan = s.Dn; s.Dn = s.DnSua; s.NguonDn = s.NguonSua; coNgo.Remove(s); co = true;
                }
                if (co) { LanDn(); LanKyVaThang(); }      // đoạn bản vẽ để thiếu cỡ thì vẫn lấy theo số vừa nhập
            }

            List<KeyValuePair<ChuTho, int>> chuLac = new List<KeyValuePair<ChuTho, int>>();      // chữ DN không gán được cho ống nào
            Dictionary<ChuTho, double> chuNgoai = new Dictionary<ChuTho, double>();              // chữ ⇒ cách ống ngoài mạng gần nhất
            const double GAN_CHU = 2;        // m, quy ước plugin: chữ cách ống xa hơn thì không phải chữ của ống trong mạng, khỏi báo
            // chữ không ống nào, không trục nào nhận, mà ống gần nhất đang mang cỡ khác
            void BaoChuLac()
            {
                List<string> ds = new List<string>();
                foreach (KeyValuePair<ChuTho, int> kv in chuLac)
                {
                    ChuTho c = kv.Key; if (chuCuaOng.Contains(c)) continue;
                    double gan = GAN_CHU, ng; bool dung = false, co = false;
                    foreach (DoanT s in doan)
                    {
                        if (!s.Song || s.OngDung || s.NhanhHong || s.Tang != c.Tang) continue;
                        NutT a = nut[s.A], b = nut[s.B]; double rx = b.X - a.X, ry = b.Y - a.Y, t = Math.Max(0, Math.Min(1, ((c.X - a.X) * rx + (c.Y - a.Y) * ry) / Math.Max(1e-12, rx * rx + ry * ry))), d = Kc(a.X + t * rx, a.Y + t * ry, c.X, c.Y);
                        if (d > gan + TriSoTl.HOA) continue;
                        if (d < gan - TriSoTl.HOA) { gan = d; dung = false; }
                        co = true; if (s.Dn == kv.Value) dung = true;
                    }
                    if (co && !dung && !(chuNgoai.TryGetValue(c, out ng) && ng < gan - TriSoTl.HOA)) ds.Add("DN" + kv.Value + " " + Cho(c.Tang, c.X, c.Y));
                }
                if (ds.Count > 0) Bao(ds.Count + " chữ DN không gán cho ống nào, tại " + Ke(ds) + " — chữ xa ống quá, nằm giữa hai ống hoặc không viết dọc theo ống: đặt lại chữ hoặc nhập DN ở thẻ Đoạn ống.");
            }

            // ống ngoài mạng (hệ khác, nét người dùng bỏ) cùng tờ, song song với chữ, trong tầm nhận chữ: {điểm phạt, cách} của ống hợp nhất; null = không có. shortcut: duyệt chữ × nét ngoài, lưới ô khi bản vẽ quá ~10 000 nét ngoài
            double CachThang(DoanT o, double x, double y) { NutT a = nut[o.A], b = nut[o.B]; double rx = b.X - a.X, ry = b.Y - a.Y; return Math.Abs((x - a.X) * ry - (y - a.Y) * rx) / Math.Sqrt(rx * rx + ry * ry); }
            double[] NgoaiGan(List<DoanTho> ds, ChuTho c, int v, double chuXa, double chuKhop, DoanT o)
            {
                double[] tot = null; int to = ToCua(c);
                foreach (DoanTho s in ds)
                {
                    if (s.Tang != c.Tang || Math.Min(s.X1, s.X2) > c.X + chuKhop || Math.Max(s.X1, s.X2) < c.X - chuKhop || Math.Min(s.Y1, s.Y2) > c.Y + chuKhop || Math.Max(s.Y1, s.Y2) < c.Y - chuKhop || ToCua(s) != to) continue;
                    if (o != null && Math.Max(CachThang(o, s.X1, s.Y1), CachThang(o, s.X2, s.Y2)) <= 0.15) continue;
                    double l = Kc(s.X1, s.Y1, s.X2, s.Y2), d = CachDoan(s, c.X, c.Y); int dn = ChuanDn(s.Dn);
                    if (l <= 0 || d > (dn == v ? chuKhop : chuXa) || !(double.IsNaN(c.Goc) || Math.Abs((s.X2 - s.X1) * Math.Sin(c.Goc) - (s.Y2 - s.Y1) * Math.Cos(c.Goc)) <= 0.17 * l)) continue;
                    double[] q = { d + PHAT_CAP * (dn > 0 ? Lech(dn, v) : 1), d };
                    if (tot == null || q[0] < tot[0] - TriSoTl.HOA || (q[0] <= tot[0] + TriSoTl.HOA && q[1] < tot[1])) tot = q;
                }
                return tot;
            }

            // Chữ DN ⇒ ống song song gần nhất, lệch cấp cỡ với layer thì kém ưu tiên; chữ khớp đúng cỡ layer của ống không song song sát đó là chữ của ống ấy.
            // Rồi lan theo dãy ống cùng chữ ký. Chữ thắng layer; riêng chữ lẻ khác layer ≥ 2 cấp mà không chữ nào khác cùng dãy đồng ý (hoặc chữ hợp layer nhiều hơn) thì giữ layer.
            void GanChuDn()
            {
                Dictionary<int, List<double[]>> chu = new Dictionary<int, List<double[]>>();   // đoạn ⇒ {DN, cách ống, x, y}
                double chuXa = Math.Min(CHU_TRAN, CHU_XA * (dv.DsChuDn / DS_CHU)), chuKhop = Math.Min(CHU_TRAN, CHU_KHOP * (dv.DsChuDn / DS_CHU)); List<string> giua = new List<string>(), heKhac = new List<string>(), canhXd = new List<string>();
                List<int>[] ke = KeNut(); List<KeyValuePair<ChuTho, List<double[]>>> hoaChu = new List<KeyValuePair<ChuTho, List<double[]>>>();      // chữ cách đều nhiều ống ⇒ các ống đó
                List<KeyValuePair<int, double[]>> canhLa = new List<KeyValuePair<int, double[]>>();      // chữ đã gán cho ống mà có nét lạ song song sát hơn: đoạn, chữ
                foreach (ChuTho c in dq.Chu)
                {
                    int v = c.Loai == "dn" ? DocDn(c.Chu) : 0;
                    if (v <= 0) continue;
                    List<double[]> uv = new List<double[]>(); HashSet<int> da = new HashSet<int>();      // {điểm phạt, cách, đoạn, lệch ngang có dấu theo chiều đoạn, 1 = song song, hướng x, hướng y, dài}
                    for (long gx = (long)Math.Floor(c.X - chuKhop); gx <= (long)Math.Floor(c.X + chuKhop); gx++)
                        for (long gy = (long)Math.Floor(c.Y - chuKhop); gy <= (long)Math.Floor(c.Y + chuKhop); gy++)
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
                                if (d > (s.Dn == v ? chuKhop : chuXa) || (!ss && s.Dn != v)) continue;
                                uv.Add(new double[] { d + PHAT_CAP * (ss && s.Dn > 0 ? Lech(s.Dn, v) : 1), d, i, ((c.X - a.X) * ry - (c.Y - a.Y) * rx) / l, ss ? 1 : 0, rx / l, ry / l, l });
                            }
                        }
                    int toC = ToCua(c); if (uv.Exists(q => (doan[(int)q[2]].To & toC) != 0)) uv.RemoveAll(q => (doan[(int)q[2]].To & toC) == 0);     // ống của tờ mình trước
                    if (uv.Count == 0) { double[] n0 = NgoaiGan(dq.DoanNgoai, c, v, chuXa, chuKhop, null); if (n0 != null) chuNgoai[c] = n0[1]; chuLac.Add(new KeyValuePair<ChuTho, int>(c, v)); continue; }
                    double[] g = uv[0]; foreach (double[] q in uv) if (HonChu(q, g)) g = q;
                    double[] ng = NgoaiGan(dq.DoanNgoai, c, v, chuXa, chuKhop, doan[(int)g[2]]); if (ng != null) chuNgoai[c] = ng[1];
                    if (g[4] == 1 && ng != null)
                    {
                        if (ng[0] < g[0] - TriSoTl.HOA && ng[1] < g[1] - TriSoTl.HOA) { chuCuaOng.Add(c); heKhac.Add("DN" + v + " " + Cho(c.Tang, c.X, c.Y)); continue; }
                        if (Math.Abs(ng[0] - g[0]) <= TriSoTl.HOA && Math.Abs(ng[1] - g[1]) <= TriSoTl.HOA) { chuCuaOng.Add(c); giua.Add("DN" + v + " " + Cho(c.Tang, c.X, c.Y)); continue; }
                    }
                    List<double[]> deu = uv.FindAll(q => q[4] == 1 && Math.Abs(q[0] - g[0]) <= TriSoTl.HOA && Math.Abs(q[1] - g[1]) <= TriSoTl.HOA);
                    if (g[4] == 1 && deu.Exists(q => !CungTruc(q, g))) { chuCuaOng.Add(c); hoaChu.Add(new KeyValuePair<ChuTho, List<double[]>>(c, deu)); continue; }
                    if (g[1] > dv.DsChuDn && g[4] == 1 && ((ng != null && ng[0] - ng[1] < 1.5 * PHAT_CAP) || uv.Exists(q => q[4] == 1 && !CungTruc(q, g) && (doan[(int)q[2]].Dn == 0 || Lech(doan[(int)q[2]].Dn, v) < 2)))) { chuLac.Add(new KeyValuePair<ChuTho, int>(c, v)); continue; }
                    chuCuaOng.Add(c);
                    if (g[4] == 0) continue;
                    // XData không cho biết cỡ bản vẽ ghi: chữ có thể là của ống sát nó hơn mà đã gán cỡ khác
                    if (uv.Exists(q => q[4] == 1 && q[1] < g[1] - TriSoTl.HOA && doan[(int)q[2]].NguonDn == "xdata" && !CungTruc(q, g))) canhXd.Add("DN" + v + " " + Cho(c.Tang, c.X, c.Y));
                    List<double[]> cu; if (!chu.TryGetValue((int)g[2], out cu)) chu[(int)g[2]] = cu = new List<double[]>();
                    double[] moi = { v, g[1], c.X, c.Y }, la = NgoaiGan(dq.DoanLa, c, v, chuXa, chuKhop, doan[(int)g[2]]); cu.Add(moi);
                    if (la != null && la[1] < g[1] - TriSoTl.HOA) canhLa.Add(new KeyValuePair<int, double[]>((int)g[2], moi));
                }
                // chữ cách đều hai ống (hay gặp: mũi chỉ bắt đúng nút tê): loại ống mà dãy của nó đã có chữ riêng khác cỡ, còn đúng một ống thì của ống đó
                List<string> re = new List<string>(); List<KeyValuePair<int, double[]>> nhan = new List<KeyValuePair<int, double[]>>();
                foreach (KeyValuePair<ChuTho, List<double[]>> kv in hoaChu)
                {
                    ChuTho c = kv.Key; int v = DocDn(c.Chu), lon = 0; List<double[]> con = new List<double[]>();
                    foreach (double[] q in kv.Value) { List<double> co = CoGhi(ke, (int)q[2], chu); if (co.Count == 0 || co.Contains(v)) con.Add(q); else foreach (double x in co) lon = Math.Max(lon, (int)x); }
                    string cho = "DN" + v + " " + Cho(c.Tang, c.X, c.Y);
                    if (con.Count == 0 || con.Exists(q => !CungTruc(q, con[0])) || (con.Count == 1 && lon > 0 && v > lon)) { giua.Add(cho); continue; }
                    double[] g = con[0]; foreach (double[] q in con) if (HonChu(q, g)) g = q;
                    nhan.Add(new KeyValuePair<int, double[]>((int)g[2], new double[] { v, g[1], c.X, c.Y })); if (lon > v) re.Add(cho);      // ống kia ghi cỡ lớn hơn: chữ cũng có thể là chỗ ống kia thu nhỏ
                }
                foreach (KeyValuePair<int, double[]> n in nhan) { List<double[]> cu; if (!chu.TryGetValue(n.Key, out cu)) chu[n.Key] = cu = new List<double[]>(); cu.Add(n.Value); }
                if (re.Count > 0) Bao(re.Count + " chữ DN ở đúng chỗ ống rẽ: lấy cho ống chưa có chữ, ống kia giữ cỡ lớn hơn đã ghi, tại " + Ke(re) + " — nếu đó là chỗ ống lớn thu nhỏ thì nhập DN ở thẻ Đoạn ống.");
                if (heKhac.Count > 0) Bao(heKhac.Count + " chữ DN sát ống của hệ khác (hoặc nét đã chọn bỏ) hơn ống của mạng: coi là chữ của ống đó, không dùng, tại " + Ke(heKhac) + " — sai thì nhập DN ở thẻ Đoạn ống.");
                if (canhXd.Count > 0) Bao(canhXd.Count + " chữ DN nằm sát ống đã gán cỡ khác bằng XData, đang lấy cho ống bên cạnh, tại " + Ke(canhXd) + " — kiểm ở thẻ Đoạn ống.");
                if (giua.Count > 0) Bao(giua.Count + " chữ DN nằm đúng giữa hai ống: không biết của ống nào nên không dùng, tại " + Ke(giua) + " — đặt chữ sát ống của nó hoặc nhập DN ở thẻ Đoạn ống.");
                if (chu.Count == 0) return;

                int[] day = new int[doan.Count];     // dãy ống liền cùng chữ ký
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
                List<int> hang = new List<int>(); List<string> hoa = new List<string>(); int[] layer = new int[doan.Count]; List<string> le = new List<string>();
                for (int i = 0; i < layer.Length; i++) layer[i] = doan[i].NguonDn == "layer" ? doan[i].Dn : 0;
                foreach (KeyValuePair<int, List<double[]>> kv in chu)
                {
                    DoanT s = doan[kv.Key]; int xa, gan; soXa.TryGetValue(day[kv.Key], out xa); soGan.TryGetValue(day[kv.Key], out gan);
                    double[] tot = null; int nTot = 0; bool bang = false;      // bang: chữ khác cỡ cũng đáng tin như chữ đang chọn
                    layerGoc[kv.Key] = new KeyValuePair<int, string>(s.Dn, s.NguonDn);
                    foreach (double[] c in kv.Value)
                    {
                        if (layer[kv.Key] > 0 && Lech(layer[kv.Key], (int)c[0]) >= 2 && (xa < 2 || xa <= gan)) { if (s.DnSua == 0) le.Add("chữ DN" + c[0] + " cạnh ống layer DN" + layer[kv.Key] + " (" + SoVn.VietGon(c[2], 1) + "; " + SoVn.VietGon(c[3], 1) + ")"); continue; }
                        int n = kv.Value.FindAll(q => q[0] == c[0]).Count;
                        int s1 = tot == null || n > nTot ? 1 : n < nTot ? -1 : Math.Abs(c[1] - tot[1]) > TriSoTl.HOA ? (c[1] < tot[1] ? 1 : -1) : 0;
                        if (s1 > 0) bang = false; else if (s1 == 0 && c[0] != tot[0]) bang = true;
                        if (s1 > 0 || (s1 == 0 && c[0] < tot[0])) { tot = c; nTot = n; }
                    }
                    if (tot == null) continue;
                    if (s.NguonDn == "xdata" && s.DnSua == 0) { s.DnSua = s.Dn; s.NguonSua = "xdata"; }      // XData chỉ đè đoạn này, chữ của nó vẫn lan
                    s.Dn = (int)tot[0]; s.NguonDn = "chu"; hang.Add(kv.Key); choChu[kv.Key] = tot; if (bang && s.DnSua == 0) hoa.Add(Cho(s));
                }
                // cỡ nhỏ kẹp giữa hai quãng lớn hơn ≥ 2 cấp của cùng đường ống: chữ của ống khác đặt sát hơn
                List<int> lac = new List<int>(); foreach (int i in hang) if (KepGiua(ke, i)) lac.Add(i);
                List<string> keLac = new List<string>();
                foreach (int i in lac) { if (doan[i].DnSua == 0) keLac.Add("DN" + doan[i].Dn + " (" + SoVn.VietGon(choChu[i][2], 2) + "; " + SoVn.VietGon(choChu[i][3], 2) + ")"); doan[i].Dn = layerGoc[i].Key; doan[i].NguonDn = layerGoc[i].Value; }
                if (keLac.Count > 0) Bao(keLac.Count + " chữ DN nhỏ nằm giữa hai quãng lớn hơn của cùng một ống: coi là chữ của ống khác, bỏ — " + Ke(keLac) + " — sai thì sửa ở thẻ Đoạn ống.");
                BaoCanhLa(ke, chu, canhLa);
                HashSet<int> daLan = new HashSet<int>(hang); daLan.ExceptWith(lac);
                // chữ gần đầu nút u nhất trong các chữ ghi đúng cỡ đã nhận
                Func<int, int, double> tuChu = delegate(int i, int u) { double d = double.MaxValue; foreach (double[] c in chu[i]) if (c[0] == doan[i].Dn) d = Math.Min(d, Kc(c[2], c[3], nut[u].X, nut[u].Y)); return d; };
                Dictionary<int, double> xa1 = new Dictionary<int, double>();
                foreach (bool cungNet in new bool[] { true, false }) LanXa(ke, daLan, xa1, tuChu, false, cungNet, hoa);      // cạnh cùng polyline trước, rồi mới sang ống khác
                BaoHoaLan(hoa);
                SortedDictionary<string, int> khac = new SortedDictionary<string, int>(StringComparer.Ordinal);
                for (int i = 0; i < layer.Length; i++)
                    if (doan[i].Song && doan[i].DnSua == 0 && layer[i] > 0 && layer[i] != doan[i].Dn) { string c = "layer DN" + layer[i] + " / chữ DN" + doan[i].Dn; int n; khac.TryGetValue(c, out n); khac[c] = n + 1; }
                if (khac.Count > 0)
                {
                    List<string> ds = new List<string>(); foreach (KeyValuePair<string, int> kv in khac) ds.Add(kv.Key + ": " + kv.Value + " đoạn");
                    Bao("Layer và chữ ghi cỡ khác nhau, lấy theo CHỮ — " + string.Join("; ", ds.ToArray()) + ". Kiểm ở thẻ Đoạn ống.");
                }
                if (le.Count > 0) Bao(le.Count + " chữ DN lẻ khác xa layer, giữ theo layer: " + Ke(le) + " — sai thì sửa ở thẻ Đoạn ống.");
            }

            // chữ đang dùng mà nét lạ sát hơn, lại khác cỡ mọi chữ còn lại của dãy ống (chữ không cạnh nét lạ làm chứng trước): có thể là chữ của ống hệ khác tên lạ
            void BaoCanhLa(List<int>[] ke, Dictionary<int, List<double[]>> chu, List<KeyValuePair<int, double[]>> canhLa)
            {
                if (canhLa.Count == 0) return;
                List<string> ds = new List<string>(); Dictionary<int, List<double[]>> sach = new Dictionary<int, List<double[]>>();
                foreach (KeyValuePair<int, List<double[]>> kv in chu) sach[kv.Key] = kv.Value.FindAll(c => !canhLa.Exists(l => l.Value == c));
                foreach (KeyValuePair<int, double[]> l in canhLa)
                {
                    DoanT s = doan[l.Key]; double v = l.Value[0]; if (s.NguonDn != "chu" || s.Dn != v || s.DnSua > 0) continue;
                    List<double> co = CoGhi(ke, l.Key, sach); if (co.Count == 0) { co = CoGhi(ke, l.Key, chu); co.Remove(v); }
                    if (co.Count > 0 && !co.Contains(v)) ds.Add("DN" + v + " " + Cho(s.Tang, l.Value[2], l.Value[3]));
                }
                if (ds.Count > 0) Bao(ds.Count + " chữ DN nằm sát một nét lạ hơn ống đang nhận nó, lại khác cỡ các chữ khác của ống đó, vẫn đang lấy cho ống, tại " + Ke(ds) + " — nếu là chữ của nét kia (ống hệ khác) thì nhập DN ở thẻ Đoạn ống.");
            }

            // các cỡ ghi bằng chữ trên dãy ống của đoạn i (không đi qua góc giữa ống chính và nhánh cuối)
            List<double> CoGhi(List<int>[] ke, int i, Dictionary<int, List<double[]>> chu)
            {
                List<double> co = new List<double>(); HashSet<int> da = new HashSet<int> { i }; Stack<int> st = new Stack<int>(); st.Push(i); DoanT h;
                while (st.Count > 0)
                {
                    int s = st.Pop(); List<double[]> ds; if (chu.TryGetValue(s, out ds)) foreach (double[] c in ds) co.Add(c[0]);
                    foreach (int[] t in TiepTheo(ke, s, true)) if (GocNhanh(ke, s, t[0], t[1], out h) == 0 && da.Add(t[0])) st.Push(t[0]);
                }
                return co;
            }

            // q đáng nhận chữ hơn g: điểm phạt, song song, gần, rồi đoạn dài (chữ ở đúng chỗ nối hai quãng của một ống), toạ độ nhỏ; không theo thứ tự vẽ
            bool HonChu(double[] q, double[] g)
            {
                if (Math.Abs(q[0] - g[0]) > TriSoTl.HOA) return q[0] < g[0];
                if (q[4] != g[4]) return q[4] > g[4];
                if (Math.Abs(q[1] - g[1]) > TriSoTl.HOA) return q[1] < g[1];
                if (Math.Abs(q[7] - g[7]) > TriSoTl.HOA) return q[7] > g[7];
                DoanT a = doan[(int)q[2]], b = doan[(int)g[2]];
                return GanHon(0, nut[a.A].X + nut[a.B].X, nut[a.A].Y + nut[a.B].Y, 0, nut[b.A].X + nut[b.B].X, nut[b.A].Y + nut[b.B].Y);
            }

            // hai đoạn quanh một chữ nằm trên một đường ống: song song, lệch ngang như nhau (dấu lấy theo chiều của g, ống vẽ chiều nào, nằm hướng nào cũng vậy), hoặc hai cạnh kề của cùng nét
            bool CungTruc(double[] q, double[] g)
            {
                if (Math.Abs(q[5] * g[6] - q[6] * g[5]) <= 0.17 && Math.Abs((q[5] * g[5] + q[6] * g[6] < 0 ? -q[3] : q[3]) - g[3]) <= 0.05) return true;
                DoanT a = doan[(int)q[2]], b = doan[(int)g[2]];
                return Net(a.Khoa) == Net(b.Khoa) && (a.A == b.A || a.A == b.B || a.B == b.A || a.B == b.B);
            }

            // Lan cỡ từ các đoạn trong da ra dãy ống nối tiếp, chỗ gần nguồn cỡ (m ống) trước. Tới cùng lúc với hai cỡ ⇒ cỡ nhỏ (tổn thất lớn hơn, thiên về an toàn) + hoa.
            // Các đoạn tới cùng cự ly đặt cỡ xong mới đi tiếp: kết quả không theo thứ tự vẽ. xa: đoạn đã lan ⇒ cự ly tới đầu gần; dau(i, u): cự ly từ nguồn cỡ của đoạn gốc i tới nút u.
            // thieu: chỉ điền đoạn chưa có DN, qua cả ống khác chữ ký nét
            void LanXa(List<int>[] ke, HashSet<int> da, Dictionary<int, double> xa, Func<int, int, double> dau, bool thieu, bool cungNet, List<string> hoa)
            {
                const double DOT = 1e-3;      // m
                List<double[]> cho = new List<double[]>();      // {cự ly, DN, đoạn, đoạn trước, nút chung}
                Action<int> mo = delegate(int i)
                {
                    foreach (int[] t in TiepTheo(ke, i, !thieu))
                    {
                        DoanT s = doan[t[0]];
                        if (da.Contains(t[0]) || (thieu ? s.Dn > 0 : CoDinh(s)) || (cungNet && Net(s.Khoa) != Net(doan[i].Khoa))) continue;
                        // nhánh rẽ lớn hơn cấp vào giữa dãy: bên kia có thể cỡ khác
                        bool lon = false; if (!thieu) foreach (int x in ke[t[1]]) if (x != i && x != t[0] && doan[x].Dn > doan[i].Dn) lon = true;
                        if (lon) continue;
                        double d; if (xa.TryGetValue(i, out d)) d += Dai(doan[i]); else d = dau(i, t[1]);
                        cho.Add(new double[] { d, doan[i].Dn, t[0], i, t[1] });
                    }
                };
                foreach (int i in new List<int>(da)) mo(i);
                while (cho.Count > 0)
                {
                    double gan = double.MaxValue; foreach (double[] c in cho) gan = Math.Min(gan, c[0]);
                    List<double[]> dot = cho.FindAll(c => c[0] <= gan + DOT); cho.RemoveAll(c => c[0] <= gan + DOT);
                    dot.RemoveAll(c => da.Contains((int)c[2]));
                    dot.Sort((p, q) => p[1].CompareTo(q[1])); List<int> moi = new List<int>(), bang = new List<int>();
                    foreach (double[] c in dot)
                    {
                        int j = (int)c[2]; DoanT s = doan[j];
                        if (!da.Add(j)) { if (s.Dn != (int)c[1] && !bang.Contains(j)) bang.Add(j); continue; }
                        xa[j] = c[0]; moi.Add(j);
                        if (s.Dn != (int)c[1]) { s.Dn = (int)c[1]; s.NguonDn = "lan"; GhiGoc(ke, (int)c[3], j, (int)c[4]); }
                    }
                    foreach (int j in bang) if (doan[j].DnSua == 0) hoa.Add(Cho(doan[j]));
                    foreach (int j in moi) mo(j);
                }
            }
            double Dai(DoanT s) { return double.IsNaN(s.LCung) ? Kc(nut[s.A].X, nut[s.A].Y, nut[s.B].X, nut[s.B].Y) : s.LCung; }
            void BaoHoaLan(List<string> hoa) { if (hoa.Count > 0) Bao(hoa.Count + " quãng ống cách đều hai chỗ ghi cỡ khác nhau: tạm lấy cỡ nhỏ, tại " + Ke(hoa) + " — kiểm ở thẻ Đoạn ống."); }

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
            List<int[]> TiepTheo(List<int>[] ke, int s, bool cungKy, bool quaGocLuon = false)
            {
                List<int[]> ds = new List<int[]>(); DoanT p = doan[s];
                foreach (int u in new int[] { p.A, p.B })
                    foreach (int j in ke[u])
                    {
                        DoanT q = doan[j];
                        if (j == s || q.OngDung || q.NhanhHong || (cungKy && q.Ky != p.Ky) || (!quaGocLuon && GocDoiCo(ke, s, j, u))) continue;
                        NutT o = nut[u], a = nut[p.A == u ? p.B : p.A], b = nut[q.A == u ? q.B : q.A];
                        double cos = ((a.X - o.X) * (b.X - o.X) + (a.Y - o.Y) * (b.Y - o.Y)) / Math.Max(1e-9, Kc(a.X, a.Y, o.X, o.Y) * Kc(b.X, b.Y, o.X, o.Y));
                        if (cos < -0.985 || ke[u].Count == 2 || (cungKy && Net(p.Khoa) == Net(q.Khoa))) ds.Add(new int[] { j, u });
                    }
                return ds;
            }

            // Nút u có hai ống khác nét, đổi hướng: đi từ s sang j là qua góc giữa ống chính và nhánh cuối (nhánh = chỉ mang đầu phun, không ống nào rẽ ra). 0 = không phải; 1 = j là nhánh; −1 = s là nhánh. h: hướng của j
            int GocNhanh(List<int>[] ke, int s, int j, int u, out DoanT h)
            {
                DoanT p = doan[s], q = doan[j]; h = q;
                if (ke[u].Count != 2 || p.OngDung || q.OngDung || p.NhanhHong || q.NhanhHong || Net(p.Khoa) == Net(q.Khoa)) return 0;
                bool a = LaNhanh(ke, s, u), b = LaNhanh(ke, j, u); if (a == b) return 0;
                h = Huong(ke, j, u, a);      // từ nhánh đi lên: mẩu vát rời còn là của nhánh, mẩu vát cùng nét với ống chính là của ống chính
                return Math.Abs(CosGiua(Huong(ke, s, u, false), h)) > 0.985 ? 0 : b ? 1 : -1;
            }
            const double GOC_NGAN = 1;       // m, quy ước plugin: mẩu vát ở góc dài tới đây không cho biết hướng của ống
            // hướng của đường ống từ nút u vào đoạn i: bỏ qua cung và mẩu vát ở góc, đi tiếp qua các nút 2 ống; không có đoạn thẳng nào đủ dài thì lấy đoạn thẳng dài nhất
            DoanT Huong(List<int>[] ke, int i, int u, bool cungNet)
            {
                DoanT tot = doan[i]; HashSet<int> da = new HashSet<int>();
                while (da.Add(i))
                {
                    DoanT s = doan[i]; bool thang = double.IsNaN(s.LCung);
                    if (thang && Dai(s) > GOC_NGAN + TriSoTl.HOA) return s;
                    if (thang && (!double.IsNaN(tot.LCung) || Dai(s) > Dai(tot) + TriSoTl.HOA)) tot = s;
                    u = s.A == u ? s.B : s.A; if (ke[u].Count != 2) break;
                    i = ke[u][0] == i ? ke[u][1] : ke[u][0]; if (doan[i].OngDung || (cungNet && Net(doan[i].Khoa) != Net(s.Khoa))) break;
                }
                return tot;
            }
            // x cùng tầng, cùng kiểu nét với j và song song h
            bool SongSong(DoanT x, DoanT j, DoanT h) { return x.Song && !x.OngDung && !x.NhanhHong && x.Tang == j.Tang && x.Ky == j.Ky && Math.Abs(CosGiua(x, h)) > 0.985; }
            double CosGiua(DoanT p, DoanT q)
            {
                NutT a = nut[p.A], b = nut[p.B], c = nut[q.A], d = nut[q.B];
                return ((b.X - a.X) * (d.X - c.X) + (b.Y - a.Y) * (d.Y - c.Y)) / Math.Max(1e-9, Kc(a.X, a.Y, b.X, b.Y) * Kc(c.X, c.Y, d.X, d.Y));
            }
            // từ nút u đi hết đoạn i và các nút 2 ống tiếp theo: có đầu phun, tới đầu cụt mà không gặp tê
            bool LaNhanh(List<int>[] ke, int i, int u)
            {
                bool dau = false; HashSet<int> da = new HashSet<int>();
                while (da.Add(i))
                {
                    u = doan[i].A == u ? doan[i].B : doan[i].A; if (nut[u].Loai == LoaiNut.DauPhun) dau = true;
                    if (ke[u].Count == 1) return dau;
                    if (ke[u].Count > 2) return false;
                    i = ke[u][0] == i ? ke[u][1] : ke[u][0];
                }
                return false;
            }
            // qua góc đó thì đổi cỡ: ống cùng kiểu nét, song song j đã ghi cỡ khác s dù chỉ một cấp, đúng chiều (nhánh nhỏ hơn ống chính). Không có góc nào như vậy thì ống chính gấp L vẫn lan qua
            bool GocDoiCo(List<int>[] ke, int s, int j, int u)
            {
                if (doan[s].Dn == 0) return false; if (Net(doan[s].Khoa) == Net(doan[j].Khoa)) return NguocGoc(ke, s, j, u) == 2; DoanT h; int g = GocNhanh(ke, s, j, u, out h); if (g == 0) return false;
                return doan.Exists(x => CoDinh(x) && Lech(x.Dn, doan[s].Dn) > 0 && (x.Dn < doan[s].Dn) == (g > 0) && SongSong(x, doan[j], h));
            }
            // s là nhánh cuối vẽ chung polyline với ống chính j có tê: đi từ s sang j là lan ngược (mẩu vát, cung ở góc tính là của nhánh). 0 = không phải; 1 = ống chính không ghi cỡ nào lớn hơn; 2 = ống chính có chỗ ghi cỡ lớn hơn ⇒ cỡ của nhánh dừng ở góc
            int NguocGoc(List<int>[] ke, int s, int j, int u)
            {
                if (doan[s].OngDung || doan[s].NhanhHong || Net(doan[s].Khoa) != Net(doan[j].Khoa) || !double.IsNaN(doan[j].LCung) || Dai(doan[j]) <= GOC_NGAN + TriSoTl.HOA || Math.Abs(CosGiua(Huong(ke, s, u, false), Huong(ke, j, u, false))) > 0.985) return 0;
                if (ThanNhanh(ke, s, u, true) == null || ThanNhanh(ke, j, u, false) != null) return 0;
                bool te = false; HashSet<int> da = new HashSet<int> { s, j }; Stack<int> st = new Stack<int>(); st.Push(j); int kq = 1;
                while (st.Count > 0)
                {
                    int i = st.Pop(); DoanT p = doan[i]; if (CoDinh(p) && p.Dn > doan[s].Dn) kq = 2;
                    foreach (int v in new int[] { p.A, p.B }) if (v != u && ke[v].Count > 2) te = true;
                    foreach (int[] t in TiepTheo(ke, i, true, true)) if (t[1] != u && da.Add(t[0])) st.Push(t[0]);
                }
                return te ? kq : 0;
            }
            // cỡ vừa lan từ ống chính s qua góc sang nhánh j mà không có nhánh nào ghi cỡ để so: vẫn là đoán, phải báo chỗ
            void GhiGoc(List<int>[] ke, int s, int j, int u)
            {
                DoanT h; List<int> than;
                if (GocNhanh(ke, s, j, u, out h) > 0 && !quaGoc.Contains(Cho(nut[u])) && ((than = ThanNhanh(ke, j, u, true)) == null || !than.TrueForAll(i => doan[i].DnSua > 0))) quaGoc.Add(Cho(nut[u]));      // cả nhánh đã nhập cỡ thì hết đoán
                if (doan[j].DnSua == 0 && NguocGoc(ke, s, j, u) > 0 && !nguocGoc.Contains(Cho(nut[u]))) nguocGoc.Add(Cho(nut[u]));
            }
            List<string> quaGoc = new List<string>(), nguocGoc = new List<string>();

            const double RE_NGAN = 2;        // m, quy ước plugin: ống rẽ tới một đầu phun dài tới đây là của nhánh, không phải một nhánh khác
            // 0 = không phải ống rẽ ngắn; 1 = mẩu cụt không đầu phun; 2 = tới một đầu phun. qua: các đoạn đã đi
            int ReNgan(List<int>[] ke, int i, int u, List<int> qua)
            {
                for (double l = 0; !doan[i].OngDung && !doan[i].NhanhHong && (l += Dai(doan[i])) <= RE_NGAN + TriSoTl.HOA; i = ke[u][0] == i ? ke[u][1] : ke[u][0])
                {
                    qua.Add(i); u = doan[i].A == u ? doan[i].B : doan[i].A;
                    if (ke[u].Count != 2) return ke[u].Count != 1 ? 0 : nut[u].Loai == LoaiNut.DauPhun ? 2 : 1;
                }
                return 0;
            }
            // như LaNhanh, cho phép ống rẽ ngắn tới đầu phun: các đoạn của thân nhánh từ nút u đi vào đoạn i; null = không phải nhánh.
            // cuoi: xét nhánh cuối, bỏ qua cả mẩu cụt rẽ ra giữa nhánh, và đường tới nguồn thì không phải nhánh
            List<int> ThanNhanh(List<int>[] ke, int i, int u, bool cuoi)
            {
                List<int> than = new List<int>(); bool dau = false;
                while (i >= 0)
                {
                    if (doan[i].OngDung || doan[i].NhanhHong || than.Contains(i)) return null;
                    than.Add(i); u = doan[i].A == u ? doan[i].B : doan[i].A; if (nut[u].Loai == LoaiNut.DauPhun) dau = true;
                    if (cuoi && (u == nguonSp || nguonHong.Contains(u))) return null;
                    int sau = -1;
                    foreach (int j in ke[u])
                    {
                        if (j == i) continue;
                        List<int> re = new List<int>(); int loai = ReNgan(ke, j, u, re);
                        if (loai == 2) { dau = true; continue; }
                        if (loai == 1 && cuoi && ke[u].Count > 2) { than.AddRange(re); continue; }
                        if (sau >= 0) return null;
                        sau = j;
                    }
                    i = sau;
                }
                return dau ? than : null;
            }
            // Cỡ ống chính đã lan qua góc vào nhánh cuối ở hai kiểu vẽ GocNhanh không nhận ra: nhánh chung polyline với ống chính; nhánh có ống rẽ ngắn tới đầu phun. Không đổi cỡ, chỉ báo chỗ
            // Gọi hai lần: trước khi chọn nguồn chỉ ghi coNgo; chọn xong mới báo, vì đoạn từ trục cấp nước tới ống chính có đầu phun trông cũng như nhánh cuối
            void BaoLanNhanh(bool bao)
            {
                List<int>[] ke = KeNut(); List<int[]> cho = new List<int[]>(); List<List<int>> than = new List<List<int>>();      // {nút góc, đoạn phía ống chính}
                for (int u = 0; u < ke.Length; u++)
                    foreach (int s in ke[u])
                        foreach (int j in ke[u])
                        {
                            DoanT p = doan[s], q = doan[j];
                            if (s == j || p.OngDung || p.NhanhHong || q.NguonDn != "lan" || (q.Dn != p.Dn && q.Dn != p.DnLan) || (ke[u].Count != 2 && Net(p.Khoa) != Net(q.Khoa))) continue;
                            if (Math.Abs(CosGiua(Huong(ke, s, u, false), Huong(ke, j, u, false))) > 0.985) continue;
                            List<int> t = ThanNhanh(ke, j, u, true);
                            if (t == null || ThanNhanh(ke, s, u, false) != null || t.Exists(i => doan[i].Dn == q.Dn && doan[i].NguonDn != "lan")) continue;      // chính nhánh ghi cỡ đó
                            cho.Add(new int[] { u, s }); than.Add(t); foreach (int i in t) if (doan[i].NguonDn == "lan") coNgo.Add(doan[i]);
                        }
                if (!bao) return;
                List<string> ds = new List<string>();
                foreach (int[] c in cho)      // góc sau mẩu vát, góc trong lòng nhánh: đã nêu ở góc đầu
                {
                    string x = Cho(nut[c[0]]); if (!than.Exists(t => t.Contains(c[1])) && !quaGoc.Contains(x) && !ds.Contains(x)) ds.Add(x);
                }
                if (ds.Count > 0) Bao("Cỡ ống chính lan sang nhánh cuối không ghi cỡ, tại " + string.Join(", ", ds.ToArray()) + " — nhánh vẽ chung polyline với ống chính, hoặc có ống rẽ ngắn tới đầu phun. DN lớn hơn thật làm tổn thất và áp bơm tính ra thấp hơn thật: ghi chữ DN cạnh nhánh hoặc nhập ở thẻ Đoạn ống.");
            }
            HashSet<DoanT> coNgo = new HashSet<DoanT>();     // cỡ còn là đoán: lan từ ống chính vào nhánh cuối, lấy theo đa số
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
                    if (s.Mau) continue;
                    Dictionary<int, int> p; if (!phieu.TryGetValue(s.Ky, out p)) phieu[s.Ky] = p = new Dictionary<int, int>();
                    int n; p.TryGetValue(s.Dn, out n); p[s.Dn] = n + 1;
                }
                if (thieu.Count == 0) return;
                int soKy = 0; List<int>[] ke = KeNut();
                // nhánh cuối vừa bị chặn cỡ ống chính ở góc: chỉ hỏi các ống song song nó, ống chính nhiều đoạn hơn thì đa số chung lại là cỡ ống chính
                Dictionary<int, Dictionary<int, int>> cuoi = new Dictionary<int, Dictionary<int, int>>();
                foreach (List<int> hai in ke)
                    for (int c = 0; c < 2 && hai.Count == 2; c++)
                    {
                        int s = hai[c], j = hai[1 - c], u = doan[s].A == doan[j].A || doan[s].A == doan[j].B ? doan[s].A : doan[s].B; DoanT h;
                        if (doan[j].Dn > 0 || !GocDoiCo(ke, s, j, u) || GocNhanh(ke, s, j, u, out h) <= 0) continue;
                        Dictionary<int, int> p = new Dictionary<int, int>();
                        foreach (DoanT x in doan) if (x.Dn > 0 && !x.Mau && SongSong(x, doan[j], h)) { int n; p.TryGetValue(x.Dn, out n); p[x.Dn] = n + 1; }
                        for (int i = j; !cuoi.ContainsKey(i) && doan[i].Dn == 0; ) { cuoi[i] = p; u = doan[i].A == u ? doan[i].B : doan[i].A; if (ke[u].Count == 2) i = ke[u][0] == i ? ke[u][1] : ke[u][0]; }
                    }
                foreach (int i in thieu)
                {
                    Dictionary<int, int> p; if (!doan[i].Ky.Contains("|") || (!cuoi.TryGetValue(i, out p) && !phieu.TryGetValue(doan[i].Ky, out p))) continue;     // chỉ có tên layer: chưa đủ để suy cỡ
                    int tong = 0; foreach (int n in p.Values) tong += n;
                    foreach (KeyValuePair<int, int> kv in p) if (2 * kv.Value > tong) { doan[i].Dn = kv.Key; doan[i].NguonDn = "lan"; coNgo.Add(doan[i]); if (doan[i].DnSua == 0) soKy++; }
                }
                if (soKy > 0) Bao(soKy + " đoạn ống không có chữ DN: lấy cỡ của đa số ống cùng kiểu nét (layer, màu, bề rộng) — kiểm ở thẻ Đoạn ống.");
                HashSet<int> da = new HashSet<int>(); List<string> hoa = new List<string>();
                foreach (int i in thieu) if (doan[i].Dn == 0) foreach (int[] t in TiepTheo(ke, i, false)) if (doan[t[0]].NguonDn == "chu" || doan[t[0]].NguonDn == "lan") da.Add(t[0]);
                LanXa(ke, da, new Dictionary<int, double>(), (i, u) => 0, true, false, hoa);
                BaoHoaLan(hoa);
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
                                if (!tham[s2] && !doan[s2].OngDung && !doan[s2].NhanhHong && !GocDoiCo(ke, s, s2, u) && !GocDoiCo(ke, s2, s, u)) { tham[s2] = true; st.Push(s2); }
                        }
                    }
                    int gt = 0; bool nhieu = false;
                    foreach (int s in chay) if (doan[s].Dn > 0) { if (gt == 0) gt = doan[s].Dn; else if (gt != doan[s].Dn) nhieu = true; }
                    if (gt == 0 || nhieu) continue;
                    List<int> thieu = chay.FindAll(s => doan[s].Dn == 0);
                    foreach (int s in thieu) { doan[s].Dn = gt; doan[s].NguonDn = "lan"; }
                    foreach (int j in thieu) foreach (int u in new int[] { doan[j].A, doan[j].B }) if (ke[u].Count == 2) GhiGoc(ke, ke[u][0] == j ? ke[u][1] : ke[u][0], j, u);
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

            // cỡ lớn nhất của các ống tại nút u theo BẢN VẼ: DN sửa tay chỉ đổi cỡ, không dời nguồn hay chỗ nối tầng
            int DnKeMax(List<int>[] ke, int u)
            {
                int g = NutGoc(u), dg = g >= 0 ? goc.DnKeMax(goc.keGoc, g) : 0; if (dg > 0) return dg;
                int d = 0; foreach (int s in ke[u]) d = Math.Max(d, doan[s].Dn); return d;
            }
            // ống tại đầu hở i mang cỡ đoán (coNgo) trên bản vẽ
            bool CoNgo(List<int>[] ke, int i) { int g = NutGoc(i); return g >= 0 ? goc.keGoc[g].Exists(s => goc.coNgo.Contains(goc.doan[s])) : ke[i].Exists(s => coNgo.Contains(doan[s])); }
            List<int>[] keGoc;     // ống tại từng nút, chỉ dùng ở bản dựng goc
            // nút cùng chỗ ở bản dựng chưa có số sửa tay; −1 = không có bản đó, hoặc nút chỉ có ở mạng đang dựng
            int NutGoc(int u)
            {
                if (goc == null) return -1;
                if (goc.keGoc == null) goc.keGoc = goc.KeNut();
                NutT n = nut[u]; List<int> ds; if (!goc.luoiNut.TryGetValue(Khoa(n.Tang, (long)Math.Floor(n.X), (long)Math.Floor(n.Y)), out ds)) return -1;
                foreach (int i in ds) if (goc.keGoc[i].Count > 0 && Kc(goc.nut[i].X, goc.nut[i].Y, n.X, n.Y) <= TriSoTl.HOA && Math.Abs(goc.nut[i].Z - n.Z) <= TriSoTl.HOA) return i;
                return -1;
            }

            // ---------- bước 9: nguồn ----------
            static int LaCtdc(double[] p) { return p.Length > 3 && p[3] == 1 ? 1 : 0; }
            const double CUM_VAN = 3;      // m: van báo động và công tắc dòng chảy liền nhau là MỘT cụm, không báo "2 cụm van như nhau"
            void ChonNguon()
            {
                int ng = -1;
                double r = 2 * dv.DsDau;
                bool coDau = nut.Exists(n => n.Loai == LoaiNut.DauPhun);
                List<double[]> them = new List<double[]>(dq.NguonThem);
                if (!coDau) { }                                  // chỉ có họng nước: nguồn (cả điểm bấm Nguồn…) dành cho mạch họng ở dưới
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
                        // đúng hai đầu như nhau, đều đi từ ký hiệu ống đứng chắc chắn hoặc song song sát nhau: hai trục cấp của một ống góp, không phải chọn một
                        if (soHoa == 1 && tp0[hoa[0]] == tp0[ng] && ((TuOngDung(ke0, ng) == 2 && TuOngDung(ke0, hoa[0]) == 2) || SongDoi(ke0, ng, hoa[0])))
                        {
                            NutT a = nut[ng], b = nut[hoa[0]]; soHoa = 0; them.Add(new double[] { b.X, b.Y, b.Tang });
                            Bao("Nguồn tự nhận: hai trục cấp như nhau tại " + Cho(a) + " và " + Cho(b) + ", coi là lấy nước từ một ống góp — chỉ có một trục cấp thì chọn lại bằng nút Nguồn….");
                        }
                        if (ng < 0) Bao("Không tìm được nguồn sprinkler: mạng kín, không có đầu ống hở nào và không có cụm van — bấm nút Nguồn… rồi chỉ chỗ nước vào mạng.");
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
                if (dq.NguonHong != null)
                {
                    double kc; int thu = GanVao((int)bam[2], bam[0], bam[1], r, true, out kc);
                    if (thu < 0) Bao("Điểm nguồn họng đã chọn " + Cho((int)bam[2], bam[0], bam[1]) + " không chạm mạng ống (cách > " + SoVn.VietGon(r, 2) + " m): chọn lại nguồn.");
                    else if (ng >= 0 && tp[thu] == tp[ng]) Bao("Điểm nguồn họng đã chọn " + Cho((int)bam[2], bam[0], bam[1]) + " nằm trên mạng đã có nguồn sprinkler nên không dùng: tủ của mạng đó lấy nước chung. Họng đi ống riêng thì kiểm chỗ ống họng chạm ống sprinkler" +
                        (bitTo.Count > 0 ? ", hoặc ống họng vẽ cách ống sprinkler ≤ " + SoVn.VietGon(LECH_TO, 2) + " m nên bị gộp như ống vẽ lại" : "") + ".");
                }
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
                    if (tu) tuLay.Add("(" + SoVn.VietGon(nut[nh].X, 2) + "; " + SoVn.VietGon(nut[nh].Y, 2) + ")" + (dq.Tang.Count > 1 ? " tầng " + dq.Tang[nut[nh].Tang].Ten : ""));
                    nut[nh].Loai = LoaiNut.Nguon;
                    nguonHong.Add(nh);
                }
                // một mạch, chưa bấm nguồn: tự lấy là bình thường. Còn lại thường do ống vẽ hở: bỏ sót tổn thất đoạn phía trước mà PB vẫn ra
                if (tuLay.Count > 0 && (bam != null || tpTu.Count > 1))
                    Bao(tuLay.Count + " mạch họng riêng " + (bam != null ? "không nối tới nguồn họng đã chọn" : "rời nhau") + ", tự lấy nguồn tại đầu ống hở " +
                        string.Join(", ", tuLay.GetRange(0, Math.Min(6, tuLay.Count)).ToArray()) + (tuLay.Count > 6 ? ", …" : "") + " (m): nối lại ống nếu vẽ hở, hoặc chọn lại nguồn.");
            }
            // đầu ống hở tốt nhất: diem lớn (< 0 = loại), đi từ ký hiệu ống đứng chắc chắn (chỗ nước lên tầng), DN lớn, từ ký hiệu ống đứng do máy đoán, Z thấp, tầng thấp, toạ độ nhỏ; hoa = các đầu khác như nhau
            // có chữ chỉ chỗ bơm cấp vào thì đầu gần chữ ấy trước; đầu của họng tiếp nước xe chữa cháy không phải nguồn
            int DauHoTot(List<int>[] ke, Func<int, int> diem, out List<int> hoa)
            {
                int ng = -1; List<int> ho = new List<int>();
                for (int i = 0; i < ke.Length; i++) if ((nut[i].Loai == LoaiNut.Thuong || nut[i].Loai == LoaiNut.OngDung) && ke[i].Count == 1 && diem(i) >= 0) ho.Add(i);
                List<int> tiep = DauTheoChu(ke, ho, "tiep_nuoc"), xa = DauTheoChu(ke, ho, "xa"); if (xa.Count < ho.Count) { ho.RemoveAll(i => xa.Contains(i)); tiep.RemoveAll(i => xa.Contains(i)); }
                if (tiep.Count > 0)
                {
                    bool het = tiep.Count == ho.Count; string cho = Ke(tiep.ConvertAll(i => Cho(nut[i])));
                    Bao(het ? "Chỉ có đầu ống hở của họng tiếp nước xe chữa cháy " + cho + ": tạm lấy làm nguồn — chỉ lại chỗ nước từ bơm vào mạng bằng nút Nguồn…." : "Đầu ống hở " + cho + " là họng tiếp nước xe chữa cháy: không lấy làm nguồn.");
                    if (!het) ho.RemoveAll(i => tiep.Contains(i));
                }
                // ký hiệu do máy đoán chỉ phân xử giữa các đầu cùng cỡ, và cỡ ở đó không phải cỡ đoán; đuôi ống vẽ dư thì xếp sau nó
                bool coDoan = ho.Exists(i => TuOngDung(ke, i) == 1); Func<int, int> bacDoan = i => TuOngDung(ke, i) == 2 ? 3 : (CoNgo(ke, i) ? 0 : 2) + TuOngDung(ke, i);
                Func<int, int, int> soBac = delegate(int i, int j)
                {
                    int s = diem(i).CompareTo(diem(j));
                    if (s == 0) s = (XaBom(i) <= GAN_BOM).CompareTo(XaBom(j) <= GAN_BOM);
                    if (s == 0) s = (TuOngDung(ke, i) == 2).CompareTo(TuOngDung(ke, j) == 2);
                    if (s == 0) s = DnKeMax(ke, i).CompareTo(DnKeMax(ke, j));
                    if (s == 0 && coDoan) s = DuoiThua(ke, j).CompareTo(DuoiThua(ke, i));
                    if (s == 0 && coDoan) s = bacDoan(i).CompareTo(bacDoan(j));
                    if (s == 0 && Math.Abs(nut[i].Z - nut[j].Z) > TriSoTl.HOA) s = nut[i].Z < nut[j].Z ? 1 : -1;
                    return s != 0 ? s : HangTang(nut[j].Tang).CompareTo(HangTang(nut[i].Tang));
                };
                foreach (int i in ho) if (ng < 0 || soBac(i, ng) > 0) ng = i;
                List<int> nhu = ng < 0 ? new List<int>() : ho.FindAll(i => soBac(i, ng) == 0), xaChu = new List<int>();     // xaChu: thua chỉ vì xa chữ chỉ chỗ bơm hơn
                if (nhu.Count > 1 && XaBom(ng) <= GAN_BOM)
                {
                    double min = double.MaxValue; foreach (int i in nhu) min = Math.Min(min, XaBom(i));
                    List<int> con = nhu.FindAll(i => XaBom(i) <= min + SAT_DOI), nhat = con.FindAll(i => LaNhatBom(ho, i));
                    if (nhat.Count > 0) con = nhat;     // đầu cạnh trục cấp thường là ống xả cặn
                    xaChu = nhu.FindAll(i => !con.Contains(i)); nhu = con; ng = con[0];
                }
                foreach (int i in nhu) if (GanHon(0, nut[i].X, nut[i].Y, 0, nut[ng].X, nut[ng].Y)) ng = i;
                hoa = nhu.FindAll(i => i != ng);
                if (xaChu.Count > 0) Bao("Đầu ống hở " + Ke(xaChu.ConvertAll(i => Cho(nut[i]))) + " như đầu ống hở " + Cho(nut[ng]) + " nhưng xa chữ chỉ chỗ bơm cấp vào hơn: không lấy làm nguồn, coi là ống xả cặn hoặc ống cụt — là trục cấp thứ hai thì bấm nút Nguồn… rồi chỉ cả hai chỗ.");
                if (ng >= 0 && TuOngDung(ke, ng) < 2)
                {
                    bool doan1 = TuOngDung(ke, ng) == 1; List<int> ngang = hoa; Predicate<int> cung = i => i != ng && !ngang.Contains(i) && !xaChu.Contains(i) && diem(i) == diem(ng) && XaBom(i) <= GAN_BOM == XaBom(ng) <= GAN_BOM && (!doan1 || nut[i].Tang == nut[ng].Tang);
                    List<int> thua = ho.FindAll(i => TuOngDung(ke, i) == 1 && cung(i)), duoi = !doan1 ? new List<int>() : ho.FindAll(i => cung(i) && DuoiThua(ke, i) && DnKeMax(ke, i) == DnKeMax(ke, ng) && bacDoan(i) >= bacDoan(ng));
                    if (thua.Count > 0) Bao("Đầu ống hở " + Ke(thua.ConvertAll(i => Cho(nut[i]))) + " có ký hiệu ống đứng do máy đoán: không lấy làm nguồn vì đầu ống hở " + Cho(nut[ng]) + " có cỡ lớn hơn hoặc rõ hơn — đúng là ống đứng cấp nước thì bấm nút Nguồn… rồi chỉ vào đó.");
                    if (duoi.Count > 0) Bao("Đầu ống hở " + Ke(duoi.ConvertAll(i => Cho(nut[i]))) + " cách tê hoặc đầu phun ≤ " + SoVn.VietGon(DUOI_THUA, 1) + " m: coi là đuôi ống vẽ dư, lấy nguồn tại ký hiệu ống đứng do máy đoán " + Cho(nut[ng]) + " — sai thì chọn lại bằng nút Nguồn….");
                }
                return ng;
            }
            // trong các đầu ống hở ho: đầu gần mỗi chữ loại "tiep_nuoc" (họng tiếp nước xe chữa cháy) hoặc "xa" (ống xả về hố ga) nhất
            List<int> DauTheoChu(List<int>[] ke, List<int> ho, string loai)
            {
                List<int> tiep = new List<int>();
                foreach (ChuTho c in dq.Chu)
                {
                    if (c.Loai != loai) continue;
                    int t = -1; double kt = 0;
                    foreach (int i in ho) { int dn = DnKeMax(ke, i); double d = Kc(c.X, c.Y, nut[i].X, nut[i].Y); if (nut[i].Tang == c.Tang && d <= GAN_TIEP && (t < 0 || GanHon(d, nut[i].X, nut[i].Y, kt, nut[t].X, nut[t].Y)) && (dn == 0 || dn >= 50)) { t = i; kt = d; } }
                    if (t >= 0 && !tiep.Contains(t)) tiep.Add(t);
                }
                return tiep;
            }
            // đầu hở i gần một chữ chỉ chỗ bơm nhất trong các đầu ho
            bool LaNhatBom(List<int> ho, int i)
            {
                return dq.Chu.Exists(c => { double d = Kc(c.X, c.Y, nut[i].X, nut[i].Y); return c.Loai == "bom" && c.Tang == nut[i].Tang && d <= GAN_BOM && !ho.Exists(j => nut[j].Tang == c.Tang && Kc(c.X, c.Y, nut[j].X, nut[j].Y) < d - TriSoTl.HOA); });
            }
            const double GAN_TIEP = 5, GAN_BOM = 10, SAT_DOI = 1;       // m trên mặt bằng, quy ước plugin
            const double DUOI_THUA = 0.5;                               // m ống, quy ước plugin
            // đầu hở i không có ký hiệu ống đứng, cách tê hoặc đầu phun gần nhất ≤ DUOI_THUA: đuôi ống vẽ dư
            bool DuoiThua(List<int>[] ke, int i)
            {
                if (TuOngDung(ke, i) > 0) return false;
                int u = i, s = ke[i][0];
                for (double l = 0; !doan[s].OngDung && (l += Dai(doan[s])) <= DUOI_THUA + TriSoTl.HOA; s = ke[u][0] == s ? ke[u][1] : ke[u][0])
                {
                    u = doan[s].A == u ? doan[s].B : doan[s].A;
                    if (ke[u].Count != 2 || nut[u].Loai == LoaiNut.DauPhun) return ke[u].Count > 1 || nut[u].Loai == LoaiNut.DauPhun;
                }
                return false;
            }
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
                    int u = -1, v = -1, dnU = 0; double kc = 0; List<double[]> boDoan = new List<double[]>();      // {đầu ống tầng này, ký hiệu đoán đã bỏ, cự ly}
                    Predicate<int> noiDuoc = j => tp[j] == tp[ng] && nut[j].Tang != t.Chi && (j == ng || nut[j].Loai == LoaiNut.OngDung || ke[j].Exists(e => doan[e].Khoa == MangOng.KHOA_NGUON_AO));
                    // trong tầm nối của i có chỗ khác trên ống to hơn chỗ j (ký hiệu do máy đoán)
                    Func<int, int, bool> coLon = delegate(int i, int j) { for (int k = 0; k < nut.Count; k++) if (noiDuoc(k) && DnKeMax(ke, k) > DnKeMax(ke, j) && Kc(nut[i].X, nut[i].Y, nut[k].X, nut[k].Y) <= GAN_TANG) return true; return false; };
                    for (int i = 0; i < nut.Count; i++)
                    {
                        if (nut[i].Tang != t.Chi || dau[tp[i]] == 0 || !(dungLe.Contains(i) || (nut[i].Loai == LoaiNut.Thuong && ke[i].Count == 1))) continue;
                        OngDungTho o = dungLe.Contains(i) ? dq.OngDung.Find(q => q.Tang == t.Chi && q.Handle == nut[i].Handle) : null;
                        int dn = o != null ? ChuanDn(o.DnGoc >= 0 ? o.DnGoc : o.Dn) : 0; if (dn == 0) dn = DnKeMax(ke, i);      // chọn chỗ nối theo cỡ của bản vẽ: DN sửa tay chỉ đổi cỡ, không đổi chỗ
                        if (dn < lon[tp[i]] && KhacXa(dn, lon[tp[i]])) continue;       // đầu bịt của ống nhánh
                        for (int j = 0; j < nut.Count; j++)
                        {
                            if (!noiDuoc(j)) continue;
                            double d = Kc(nut[i].X, nut[i].Y, nut[j].X, nut[j].Y); if (d > GAN_TANG) continue;
                            if (d > dv.DsDau && nut[j].Loai == LoaiNut.OngDung && nut[j].MayDoan && coLon(i, j)) { boDoan.Add(new double[] { i, j, d }); continue; }     // đúng ngay đầu ống thì là trục của nó
                            int s = u < 0 ? 1 : dau[tp[i]].CompareTo(dau[tp[u]]);
                            if (s == 0) s = dn.CompareTo(dnU);
                            if (s == 0 && Math.Abs(d - kc) > TriSoTl.HOA) s = d < kc ? 1 : -1;
                            if (s == 0) s = Math.Abs(nut[v].Z - nut[i].Z).CompareTo(Math.Abs(nut[j].Z - nut[i].Z));
                            if (s == 0) s = GanHon(0, nut[i].X, nut[i].Y, 0, nut[u].X, nut[u].Y) || (i == u && GanHon(0, nut[j].X, nut[j].Y, 0, nut[v].X, nut[v].Y)) ? 1 : -1;
                            if (s > 0) { u = i; v = j; dnU = dn; kc = d; }
                        }
                    }
                    if (u < 0) { tangRoi.Add(t.Chi); Bao(t.Ten + ": " + tong + " đầu phun chưa có đường cấp — vẽ ký hiệu ống đứng hoặc bấm Nguồn… thêm."); continue; }
                    if (dnU == 0) foreach (int e in ke[u]) dnU = Math.Max(dnU, doan[e].Dn);     // bản vẽ không ghi cỡ: theo số nhập tay
                    bool duoi = nut[v].Z <= nut[u].Z; DoanT x = new DoanT(); x.A = duoi ? v : u; x.B = duoi ? u : v; x.Tang = nut[x.A].Tang; x.OngDung = true; x.Dn = dnU; x.NguonDn = "lan";
                    string ten = "dung:tự nối " + t.Ten + (dq.Tang.Exists(q => q != t && q.Ten == t.Ten) ? " (" + (t.Chi + 1) + ")" : "");
                    x.Khoa = ten + "#" + x.Tang; x.LCo = Math.Abs(nut[u].Z - nut[v].Z) + kc; ThemDoan(x);
                    foreach (int i in new int[] { u, v }) if (nut[i].Loai == LoaiNut.Thuong) nut[i].Loai = LoaiNut.OngDung;
                    OngDungTho kh = dungLe.Contains(u) ? dq.OngDung.Find(o => o.Tang == t.Chi && o.Handle == nut[u].Handle) : null;
                    if (kh != null) { if (ChuanDn(kh.Dn) > 0) { x.Dn = ChuanDn(kh.Dn); x.NguonDn = kh.DnGoc >= 0 ? "nhap" : kh.DnXd ? "xdata" : "chu"; } }
                    else { ChuTho sua = dq.Chu.Find(c => c.Loai == CHU_TU_NOI && c.Tang == t.Chi); if (sua != null) { x.Dn = DocDn(sua.Chu); x.NguonDn = "nhap"; } }
                    List<string> gan = boDoan.FindAll(x1 => x1[0] == u && x1[2] < kc).ConvertAll(x1 => Cho(nut[(int)x1[1]]));
                    m.KyHieuDung[ten] = new List<string> { kh != null ? kh.Handle : KHOA_TU_NOI + t.Chi };
                    Bao(t.Ten + ": " + dau[tp[u]] + " đầu phun không có ống đứng tới mạng chính, đã tự nối ống đứng" + (x.Dn > 0 ? " DN" + x.Dn : "") + " từ " + Cho(nut[v]) + " tới " + Cho(nut[u]) + " (lệch " + SoVn.VietGon(kc, 2) + " m trên mặt bằng)" + (gan.Count > 0 ? ", bỏ ký hiệu ống đứng do máy đoán gần hơn trên ống nhỏ hơn tại " + Ke(gan) : "") + " — sai thì vẽ ký hiệu ống đứng cùng chỗ ở cả hai tầng hoặc bấm Nguồn… thêm.");
                }
            }
            HashSet<int> tangRoi = new HashSet<int>();
            const double GAN_TRUC = 5;       // m ống, quy ước plugin
            // đầu hở i cách ký hiệu ống đứng ≤ GAN_TRUC đường ống, không đi qua đầu phun / tủ (đoạn ngắn từ cụm bơm, van tới chân trục)
            // 2 = có ký hiệu chắc chắn, 1 = chỉ có ký hiệu do máy đoán, 0 = không có
            int TuOngDung(List<int>[] ke, int i)
            {
                int kq = 0;
                Dictionary<int, double> xa = new Dictionary<int, double>(); xa[i] = 0; Queue<int> hang = new Queue<int>(); hang.Enqueue(i);
                while (hang.Count > 0)
                {
                    int u = hang.Dequeue();
                    if (nut[u].Loai == LoaiNut.OngDung) { if (!nut[u].MayDoan) return 2; kq = 1; }
                    if (nut[u].Loai == LoaiNut.DauPhun || nut[u].Loai == LoaiNut.Hong) continue;
                    foreach (int s in ke[u])
                    {
                        int v = doan[s].A == u ? doan[s].B : doan[s].A; double cu, d = xa[u] + Kc(nut[u].X, nut[u].Y, nut[v].X, nut[v].Y);
                        if (d <= GAN_TRUC && (!xa.TryGetValue(v, out cu) || d < cu - 1e-9)) { xa[v] = d; hang.Enqueue(v); }
                    }
                }
                return kq;
            }
            void BaoHoa(string gi, string cho, int so, NutT n) { Bao(so + " " + cho + " như nhau để làm " + gi + ": tạm lấy " + cho + " tại (" + SoVn.VietGon(n.X, 2) + "; " + SoVn.VietGon(n.Y, 2) + " m) — chọn nguồn bằng nút Nguồn…."); }
            int nguonSp = -1; List<int> nguonHong = new List<int>();

            // ---------- bước 10: BFS, đánh Id, Ke ----------
            MangOng XuatMang()
            {
                if (chong.Count > 0) Bao(chong.Count + " ống vẽ chồng ống khác (trùng hai mút), mỗi chỗ giữ một ống với cỡ lớn nhất, đã bỏ: " + Ke(chong) + ".");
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
                if (tongRoi > 0) m.CanhBao.Add("Phần mạng không nối nguồn: " + tongRoi + " đầu phun trong " + cum.Count + " cụm không được tính, tại " + string.Join(", ", cum.GetRange(0, Math.Min(4, cum.Count)).ConvertAll(c => c.Count + " đầu " + Cho(nut[c[0]])).ToArray()) + (cum.Count > 4 ? ", …" : "") + " (nối ống hoặc chọn lại nguồn).");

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
                    n.Id = m.Nut.Count; n.Tang = t.Tang; n.X = t.X; n.Y = t.Y; n.Z = t.Z; n.Loai = t.Loai; n.K = t.K; n.NguonK = t.NguonK; n.ZDau = t.ZDau; n.ZDauRieng = t.ZDauRieng;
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
                    d.ZTu = double.IsNaN(s.ZA) ? a.Z : s.ZA; d.ZToi = double.IsNaN(s.ZB) ? b.Z : s.ZB; d.ZRieng = s.NguonZ != "";
                    d.L = !double.IsNaN(s.LCo) ? s.LCo : (!double.IsNaN(s.LCung) ? s.LCung : Math.Sqrt(Sq(a.X - b.X) + Sq(a.Y - b.Y) + Sq(a.Z - b.Z)));
                    m.Doan.Add(d);
                    m.Nut[d.Tu].Ke.Add(d.Id); m.Nut[d.Toi].Ke.Add(d.Id);
                }
                m.NutNguon = nguonSp >= 0 ? moi[nguonSp] : -1;
                foreach (int h in nguonHong) if (moi[h] >= 0) m.NutNguonHong.Add(moi[h]);
                // họng tiếp nước của mỗi mạch có nguồn, nguồn tự chọn hay chỉ tay; chữ gần chính đầu nguồn nhất thì không chuyển sang đầu khác
                Predicate<int> laAo = s => doan[s].Khoa == MangOng.KHOA_NGUON_AO; List<int> dsNguon = new List<int>(nguonHong); if (nguonSp >= 0) dsNguon.Add(nguonSp);
                List<int> hoDau = ttNut.FindAll(i => dsNguon.Exists(g => tp[i] == tp[g]) && (nut[i].Loai == LoaiNut.Thuong || nut[i].Loai == LoaiNut.OngDung || nut[i].Loai == LoaiNut.Nguon) && ke[i].FindAll(s => !laAo(s)).Count == 1);
                foreach (int i in DauTheoChu(ke, hoDau, "xa")) if (nut[i].Loai != LoaiNut.Nguon && !ke[i].Exists(laAo)) m.Xa.Add(moi[i]);
                foreach (int i in DauTheoChu(ke, hoDau, "tiep_nuoc")) if (nut[i].Loai != LoaiNut.Nguon && !ke[i].Exists(laAo) && !m.Xa.Contains(moi[i])) m.TiepNuoc.Add(moi[i]);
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
