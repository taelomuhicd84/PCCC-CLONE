// Ống gió vẽ hai nét: ghép hai mép song song cùng layer thành đoạn ống, nối cút, côn, tê để mét tính theo tim. File thuần .NET, toạ độ mét.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TKPCCC.KhoiLuong
{
    /// Chữ cỡ ống gió "SEAD 800x350": tâm và khung chữ (m), cỡ (mm), hệ theo tiền tố (NhanDangKl.HeGio), "" = không ghi.
    public class ChuCoGio
    {
        public double X, Y, W, H; public int R, C; public string Ei = "", He = "";
        /// Khoảng cách từ khung chữ tới tim ống: chữ dài thì tâm chữ ở xa dù đầu chữ sát ống.
        public double Cach(double[] tim) { return new[] { new[] { X, Y }, new[] { X - W / 2, Y }, new[] { X + W / 2, Y }, new[] { X, Y - H / 2 }, new[] { X, Y + H / 2 } }.Min(p => KlLoaiTru.Cach(p[0], p[1], tim)); }
    }

    public class OngNet
    {
        public string Lop = ""; public List<string> Handle = new List<string>();
        public double[] Tim;          // hai đầu tim của phần thấy đủ hai mép, m
        public double RongVe;         // m, đo trên bản vẽ
        public double Dai;            // m, theo tim, đã kéo tới giao tim ở cút, tê, côn
        public ChuCoGio Co;           // chữ khớp bề rộng; null = không có
        public bool ChuMay;           // trong lòng có chữ lưu lượng, cột áp, công suất: có thể là khung thông số quạt nên chưa đếm
        internal double Tru;          // m, phần đã đếm bằng block ống cùng tim
        internal int Diem; internal double[] A, B; internal bool[] Noi = new bool[2];
        double l0; internal double L0 { get { return l0 > 0 ? l0 : l0 = Math.Sqrt(Math.Pow(Tim[2] - Tim[0], 2) + Math.Pow(Tim[3] - Tim[1], 2)); } }
    }

    public class KqOngNet
    {
        public List<OngNet> Ong = new List<OngNet>();
        public List<OngNet> KhongRo = new List<OngNet>();                                  // đủ hai mép nhưng không khớp chữ cỡ nào, không tròn 50 mm, hoặc cả layer không có chữ cỡ
        public Dictionary<string, double> MotMep = new Dictionary<string, double>();       // layer → mét chỉ thấy một mép
        public HashSet<string> Dung = new HashSet<string>();                               // Handle nét đã nằm trong ống: mép, bích, cút, côn, vỏ bọc
        public double KyHieu;                                                              // m, ống mẫu giữa hai dấu ngắt: bảng ký hiệu
    }

    /// Bản vẽ nói gì về thông gió: Hut = hồ sơ có hút khói; Bu = có cấp bù khói; Hoi = có ống gió hồi, tức có điều hoà; ThaiEi = nhãn EAD ghi EI, tức EAD ở đây là ống hút khói.
    public class HoSoGio { public bool Hut, Bu, Hoi, ThaiEi; }

    public static class KlOngGioNet
    {
        // Quy ước máy (m), không phải quy chuẩn
        const double RONG_MIN = 0.095, RONG_MAX = 3, DAI_MIN = 0.2, VO_BOC = 0.125, LECH_CHU = 0.05, TRON = 0.05, TRON_SAI = 0.0015, CHAM = 0.06, NGAT_MAX = 3;

        /// net: nét trên layer ống gió (nét kín thì điểm cuối lặp điểm đầu). chuCach: chữ cỡ ghi cách tim tới đâu. ngat: chỗ đặt ký hiệu ngắt ống {x, y}.
        /// boChu: tâm chữ của bảng thông số quạt, khung quanh chữ đó không phải ống. daCo: tim {x0, y0, x1, y1, rộng} của ống đã đếm bằng block.
        public static KqOngNet Ghep(List<NetKl> net, List<ChuCoGio> chu, double chuCach, List<double[]> ngat, List<double[]> boChu, List<double[]> daCo, ICollection<string> lopTin = null)
        {
            KqOngNet kq = new KqOngNet();
            List<double[]> canh = new List<double[]>(); List<OngNet> ung = new List<OngNet>();
            foreach (IGrouping<string, NetKl> lop in net.GroupBy(n => n.Lop)) { List<double[]> c = new List<double[]>(); UngVien(lop.Key, lop.ToList(), chu, chuCach, c, ung); canh.AddRange(c); }
            Chon(net, canh, ung, ngat, boChu, daCo, lopTin, kq);
            return kq;
        }

        // ----- hệ của ống -----

        static readonly Regex RE_HUT = new Regex(@"HUT KHOI|SMOKE|\bSEA[DGF]?\b|\bSE[DF]\b"), RE_BU = new Regex(@"\bBU (KHI|GIO|HUT KHOI|KHOI)|(KHI|GIO|CAP) BU\b"), RE_HOI = new Regex(@"\bHOI\b|RETURN|\bRAD\b"),
            RE_TANG_AP = new Regex(@"TANG AP(?![ .\-]*MAI)|TAO AP|\bPRES|\bPAD\b"), RE_CAP = new Regex(@"SUPPLY|\bCAP\b|\bSAD\b|\bS-DUCT|\bM-SA\b"), RE_TUOI = new Regex(@"TUOI|FRESH|\b[OF]AD\b|\bO-DUCT|\bM-[OF]A\b"), RE_THAI = new Regex(@"THAI|EXH|\bEAD\b|\bM-EA\b|\bE-DUCT"), RE_WC = new Regex(@"\bWC\b|TOILET|VE SINH|KITCHEN|\bBEP\b");

        /// lop, chu: chữ hoa không dấu, "_" đã đổi thành dấu cách.
        public static HoSoGio HoSo(IEnumerable<string> chu, IEnumerable<string> lop, IEnumerable<ChuCoGio> co)
        {
            HoSoGio h = new HoSoGio { Hoi = lop.Any(RE_HOI.IsMatch), ThaiEi = co.Any(c => c.He == "thai" && c.Ei != "") };
            foreach (string s in chu) { h.Hut |= RE_HUT.IsMatch(s); h.Bu |= RE_BU.IsMatch(s); }
            return h;
        }
        /// "hut", "bu", "tang_ap" = hệ PCCC; "thai", "tuoi", "dieu_hoa" = không phải PCCC; "" = không đoán được. Chữ cạnh ống nói rõ hơn tên layer.
        public static string He(string lop, ChuCoGio c, HoSoGio h)
        {
            string t = c == null ? "" : c.He;
            if (t == "hut_khoi") return "hut";
            if (t == "tang_ap") return t;
            if (t == "thai") return c.Ei != "" || h.ThaiEi ? "hut" : "thai";
            if (t == "cap_bu") return c.Ei != "" || h.Bu && !h.Hoi ? "bu" : "tuoi";
            if (RE_WC.IsMatch(lop)) return "thai";
            if (RE_TANG_AP.IsMatch(lop)) return "tang_ap";
            if (RE_HUT.IsMatch(lop)) return "hut";
            if (RE_BU.IsMatch(lop)) return "bu";
            if (RE_HOI.IsMatch(lop)) return "dieu_hoa";
            if (RE_TUOI.IsMatch(lop)) return h.Bu && !h.Hoi ? "bu" : "tuoi";
            if (RE_CAP.IsMatch(lop)) return h.Hoi ? "dieu_hoa" : h.Bu ? "bu" : "tuoi";
            if (RE_THAI.IsMatch(lop)) return h.Hut ? "hut" : "thai";
            return h.Hut && !h.Hoi ? "hut" : "";
        }
        public static bool LaPccc(string he) { return he == "hut" || he == "bu" || he == "tang_ap" || he == ""; }

        /// Hai block ống cùng tim kéo chồng đầu nhau dưới tê: mét chồng, tối đa 1,5 m (quy ước). Chồng dài hơn hoặc nằm trọn trong nhau thì trả 0: có thể là hai ống khác cao độ.
        public static double ChongDau(double[] a, double[] b)
        {
            double la = Dai(a), lb = Dai(b); if (la < DAI_MIN || lb < DAI_MIN) return 0;
            double ux = (a[2] - a[0]) / la, uy = (a[3] - a[1]) / la;
            if (new[] { 0, 2 }.Any(i => Math.Abs(ux * (b[i + 1] - a[1]) - uy * (b[i] - a[0])) > 0.02)) return 0;
            double p = (b[0] - a[0]) * ux + (b[1] - a[1]) * uy, q = (b[2] - a[0]) * ux + (b[3] - a[1]) * uy, l = Math.Min(la, Math.Max(p, q)) - Math.Max(0, Math.Min(p, q));
            return l <= 0.02 || l > 1.5 || l > Math.Min(la, lb) - 0.02 ? 0 : l;
        }

        // ----- ghép mép -----

        /// Mọi cặp mép có thể là ống của một layer.
        static void UngVien(string lop, List<NetKl> net, List<ChuCoGio> chu, double chuCach, List<double[]> canh, List<OngNet> ung)
        {
            // cạnh: x0, y0, x1, y1, chỉ số nét; chiều đưa về nửa phải để hai mép cùng chiều
            for (int i = 0; i < net.Count; i++)
                for (int k = 0; k + 3 < net[i].P.Length; k += 2)
                {
                    double[] p = net[i].P; double dx = p[k + 2] - p[k], dy = p[k + 3] - p[k + 1], l = Math.Sqrt(dx * dx + dy * dy);
                    if (l < 0.02) continue;
                    canh.Add(dx > 1e-3 * l || Math.Abs(dx) <= 1e-3 * l && dy > 0 ? new[] { p[k], p[k + 1], p[k + 2], p[k + 3], i } : new[] { p[k + 2], p[k + 3], p[k], p[k + 1], i });
                }

            foreach (double[] a in canh)
            {
                double la = Dai(a); if (la < DAI_MIN) continue;
                double ux = (a[2] - a[0]) / la, uy = (a[3] - a[1]) / la;
                // nét song song nằm bên trái, gần trước: nét gần che nét xa
                List<double[]> ben = new List<double[]>(); // cách, từ, tới, chỉ số cạnh
                for (int j = 0; j < canh.Count; j++)
                {
                    double[] b = canh[j]; double c = ux * ((b[1] + b[3]) / 2 - a[1]) - uy * ((b[0] + b[2]) / 2 - a[0]);
                    if (c < 0.005 || c > RONG_MAX) continue;
                    double lb = Dai(b);
                    if (lb < 0.05 || Math.Abs(ux * (b[3] - b[1]) - uy * (b[2] - b[0])) > 0.01 * lb) continue;
                    double t0 = (b[0] - a[0]) * ux + (b[1] - a[1]) * uy, t1 = (b[2] - a[0]) * ux + (b[3] - a[1]) * uy;
                    double tu = Math.Max(0, Math.Min(t0, t1)), toi = Math.Min(la, Math.Max(t0, t1));
                    if (toi - tu > 0.02) ben.Add(new[] { c, tu, toi, j });
                }
                List<double[]> ho = new List<double[]> { new[] { 0, la, -1 } }; // phần chưa bị che: từ, tới, bề rộng tới nét tim đã gặp (-1 = chưa)
                foreach (double[] b in ben.OrderBy(x => x[0]))
                {
                    List<double[]> moi = new List<double[]>();
                    foreach (double[] h in ho)
                    {
                        double tu = Math.Max(h[0], b[1]), toi = Math.Min(h[1], b[2]);
                        if (toi - tu <= 0.02) { moi.Add(h); continue; }
                        bool quaTim = h[2] > 0;
                        if (b[0] >= RONG_MIN && toi - tu >= DAI_MIN && (!quaTim || Math.Abs(b[0] - 2 * h[2]) <= 0.02 * b[0])) // qua một nét tim thì nét đó phải ở đúng giữa
                            ung.Add(TaoOng(lop, a, canh[(int)b[3]], net, ux, uy, tu, toi, b[0], quaTim, chu, chuCach));
                        if (h[0] < tu - 0.02) moi.Add(new[] { h[0], tu, h[2] });
                        if (toi + 0.02 < h[1]) moi.Add(new[] { toi, h[1], h[2] });
                        if (!quaTim && b[0] >= RONG_MIN / 2) moi.Add(new[] { tu, toi, b[0] });
                    }
                    ho = moi; if (ho.Count == 0) break;
                }
            }

        }

        static void Chon(List<NetKl> net, List<double[]> canh, List<OngNet> ung, List<double[]> ngat, List<double[]> boChu, List<double[]> daCo, ICollection<string> lopTin, KqOngNet kq)
        {
            List<OngNet> nhan = new List<OngNet>(), roi = new List<OngNet>();
            Func<OngNet, bool> trung = o => nhan.Any(n => Gan(n, o, 0.3) && (De(n, o) || MatDau(n, o) || Canh(n, o)));
            List<double[]> hop = HopCheo(canh); List<OngNet> bangQuat = new List<OngNet>();
            HashSet<string> coChu = new HashSet<string>(ung.Where(o => o.Co != null).Select(o => o.Lop)); // layer không có chữ cỡ nào thì hai nét song song có thể là tường, băng tải: chỉ báo
            // chữ lưu lượng, công suất trong lòng: có chữ cỡ cũng trong lòng, hoặc ống dài có chữ cỡ ở cạnh, hoặc layer người dùng đã gán thì là ống; còn lại có thể là khung thông số quạt
            foreach (OngNet o in ung)
            {
                o.Tru = Phu(daCo, o);
                o.ChuMay = !(o.Co != null && (o.L0 >= 5 * o.RongVe || o.Co.Cach(o.Tim) <= o.RongVe / 2) || lopTin != null && lopTin.Contains(o.Lop) && o.L0 >= 3 * o.RongVe) && boChu.Any(c => KlLoaiTru.Cach(c[0], c[1], o.Tim) <= o.RongVe / 2);
                if (o.ChuMay && (o.Tru == 0 || o.L0 - o.Tru >= DAI_MIN)) bangQuat.Add(o);
            }
            // vỏ bọc vẽ thêm một vòng ngoài, có khi ở layer khác: cùng dài thì lấy vòng trong
            foreach (OngNet o in ung.OrderByDescending(x => x.Diem).ThenByDescending(x => Math.Round(x.L0, 1)).ThenBy(x => x.RongVe))
            {
                if (o.Tru > 0 && o.L0 - o.Tru < DAI_MIN) { kq.Dung.UnionWith(o.Handle); continue; }
                if (o.ChuMay) continue;
                if (hop.Any(h => TrongHop(h, o))) continue;
                if (Mau(o, ngat)) { if (!kq.Dung.Contains(o.Handle[0])) kq.KyHieu += o.L0; kq.Dung.UnionWith(o.Handle); continue; }
                if (trung(o)) continue;
                if (o.Diem % 10 >= 2 || (lopTin == null || lopTin.Contains(o.Lop) || coChu.Contains(o.Lop)) && Tron(o) && o.L0 >= 0.5 && o.L0 >= 1.5 * o.RongVe
                    && (o.Tru == 0 || daCo.Any(d => Math.Abs(d[4] - o.RongVe) <= VO_BOC)) && !bangQuat.Any(n => Math.Abs(Cheo(n, o)) < 0.02 && Gan(n, o, 0.3) && (De(n, o) || Canh(n, o)))) nhan.Add(o); else roi.Add(o); // khe hở sát ống chưa đếm không được thành ống; hai vạch bích liền nhau (vuông góc) thì không chặn
            }
            double w; double[] st;
            for (bool doi = true; doi; ) // đoạn ngắn không có chữ: nhận khi nối với ống đã nhận cùng bề rộng
            {
                doi = false;
                foreach (OngNet o in roi.ToList())
                {
                    if (trung(o)) { roi.Remove(o); continue; }
                    OngNet ke = nhan.Where(n => Math.Abs(n.RongVe - o.RongVe) <= VO_BOC).OrderBy(n => Math.Abs(n.RongVe - o.RongVe)).FirstOrDefault(n => new[] { 0, 1 }.Any(i => new[] { 0, 1 }.Any(j => LoaiNoi(n, i, o, j, canh, out w, out st) > 0 && !CoMay(canh, Dau(n, i), Doc(Dau(n, i), Dau(o, 1 - j))))));
                    if (ke == null || !Bang(ke, o) && o.RongVe < ke.RongVe) continue;
                    o.RongVe = ke.RongVe; // đoạn chỉ vẽ vỏ bọc, không vẽ ống bên trong
                    nhan.Add(o); roi.Remove(o); doi = true;
                }
            }
            nhan.RemoveAll(o => nhan.Any(n => n != o && Gan(n, o, 2.3) && Ngang(n, o)));
            foreach (OngNet o in bangQuat.Where(o => o.Co != null || o.L0 >= 3 * o.RongVe).Concat(roi).Where(o => o.ChuMay && o.Co != null && o.L0 >= 0.5 || o.L0 >= 1 && o.L0 >= 1.5 * o.RongVe).OrderByDescending(o => o.L0))
                if (!trung(o) && !kq.KhongRo.Any(n => Gan(n, o, 0.3) && (De(n, o) || MatDau(n, o) || Canh(n, o)))) { o.Dai = o.L0 - o.Tru; kq.KhongRo.Add(o); }

            List<double[]> tim = Noi(nhan, canh);
            foreach (OngNet o in nhan) o.Dai -= o.Tru;
            kq.Ong.AddRange(nhan);
            KlLoaiTru.LuoiKl luoi = new KlLoaiTru.LuoiKl(tim, t => t[4] / 2 + 0.15);
            // nét nằm gọn trong thân ống hoặc chỗ nối là bích, cút, côn, vỏ bọc của ống
            foreach (OngNet o in nhan) kq.Dung.UnionWith(o.Handle);
            foreach (NetKl n in net)
                if (Enumerable.Range(0, n.P.Length / 2).All(k => luoi.Tai(n.P[2 * k], n.P[2 * k + 1]).Any(t => KlLoaiTru.Cach(n.P[2 * k], n.P[2 * k + 1], t) <= t[4] / 2 + 0.15))) kq.Dung.Add(n.Handle);
            // mép dài hơn phần đã ghép: mét chỉ thấy một mép
            foreach (var m in nhan.SelectMany(o => new[] { new { o.Lop, C = o.A }, new { o.Lop, C = o.B } }).GroupBy(m => m.C).Select(g => g.First()))
            {
                double[] c = m.C;
                double l = Dai(c), ho = 0; int n = Math.Max(1, (int)(l / 0.05));
                for (int k = 0; k < n; k++) { double s = (k + 0.5) / n, x = c[0] + s * (c[2] - c[0]), y = c[1] + s * (c[3] - c[1]); if (!luoi.Tai(x, y).Any(t => KlLoaiTru.Cach(x, y, t) <= t[4] / 2 + 0.05)) ho += l / n; }
                double cu; kq.MotMep.TryGetValue(m.Lop, out cu); if (ho >= 0.5) kq.MotMep[m.Lop] = cu + ho;
            }
        }

        /// Mét của o nằm trùng các ống đã đếm bằng block cùng tim; block chồng nhau tính một lần.
        static double Phu(List<double[]> daCo, OngNet o)
        {
            double ux = (o.Tim[2] - o.Tim[0]) / o.L0, uy = (o.Tim[3] - o.Tim[1]) / o.L0, toi = 0, phu = 0;
            foreach (double[] k in daCo.Where(d => Math.Abs(ux * ((d[1] + d[3]) / 2 - o.Tim[1]) - uy * ((d[0] + d[2]) / 2 - o.Tim[0])) <= Math.Max(d[4], o.RongVe) / 2 && KlLoaiTru.SongSong(d, o.Tim))
                .Select(d => new[] { (d[0] - o.Tim[0]) * ux + (d[1] - o.Tim[1]) * uy, (d[2] - o.Tim[0]) * ux + (d[3] - o.Tim[1]) * uy }).OrderBy(k => k.Min()))
            {
                double a = Math.Max(toi, k.Min()), b = Math.Min(o.L0, k.Max());
                if (b > a) { phu += b - a; toi = b; }
            }
            return phu;
        }

        static OngNet TaoOng(string lop, double[] a, double[] b, List<NetKl> net, double ux, double uy, double tu, double toi, double w, bool tim, List<ChuCoGio> chu, double chuCach)
        {
            double x = a[0] - uy * w / 2, y = a[1] + ux * w / 2;
            OngNet o = new OngNet { Lop = lop, RongVe = w, A = a, B = b, Tim = new[] { x + ux * tu, y + uy * tu, x + ux * toi, y + uy * toi } };
            o.Handle.Add(net[(int)a[4]].Handle); if (b[4] != a[4]) o.Handle.Add(net[(int)b[4]].Handle);
            o.Co = TimChu(chu, o.Tim, w, chuCach);
            o.Diem = (o.Co == null ? 0 : Khop(o.Co.R, w) ? 3 : 2);
            if (tim) o.Diem = o.Diem > 0 ? o.Diem + 10 : o.L0 >= 1.5 * w ? 1 : 0; // nửa ống tới nét tim không được thắng cả ống
            return o;
        }
        public static bool Khop(int mm, double w) { return Math.Abs(mm / 1000.0 - w) <= LECH_CHU * w; }
        /// Chữ gần nhất có cạnh ghi trước khớp bề rộng, không có thì cạnh ghi sau ("300x600" vẽ rộng 600).
        public static ChuCoGio TimChu(List<ChuCoGio> chu, double[] tim, double w, double cach)
        {
            double x = (tim[0] + tim[2]) / 2, y = (tim[1] + tim[3]) / 2, xa = Dai(tim) / 2 + cach + w / 2; // chữ ở quá xa thì khỏi đo từng góc
            return chu.Where(c => Math.Max(Math.Abs(c.X - x) - c.W / 2, Math.Abs(c.Y - y) - c.H / 2) <= xa && (Khop(c.R, w) || Khop(c.C, w))).Select(c => new { C = c, L = c.Cach(tim) }).Where(c => c.L <= cach + w / 2)
                .OrderBy(c => Khop(c.C.R, w) ? 0 : 1).ThenBy(c => c.L).Select(c => c.C).FirstOrDefault();
        }

        static double Dai(double[] a) { return Math.Sqrt((a[2] - a[0]) * (a[2] - a[0]) + (a[3] - a[1]) * (a[3] - a[1])); }
        static double Cheo(OngNet a, OngNet b) { return ((a.Tim[2] - a.Tim[0]) * (b.Tim[3] - b.Tim[1]) - (a.Tim[3] - a.Tim[1]) * (b.Tim[2] - b.Tim[0])) / (a.L0 * b.L0); }

        /// Hai ống đủ gần để đáng xét kỹ: tâm cách nhau không quá nửa tổng dài + hai bề rộng + them.
        static bool Gan(OngNet a, OngNet b, double them)
        {
            double dx = (a.Tim[0] + a.Tim[2] - b.Tim[0] - b.Tim[2]) / 2, dy = (a.Tim[1] + a.Tim[3] - b.Tim[1] - b.Tim[3]) / 2, xa = (a.L0 + b.L0) / 2 + a.RongVe + b.RongVe + them;
            return dx * dx + dy * dy <= xa * xa;
        }

        /// Hai đoạn đè nhau trên một phần năm diện tích của đoạn nhỏ: cùng một ống ghép hai cách. Hai ống bắt chéo khác cao độ thì phần đè nhỏ.
        static bool De(OngNet a, OngNet b)
        {
            OngNet n = a.L0 * a.RongVe <= b.L0 * b.RongVe ? a : b, l = n == a ? b : a;
            if (KlLoaiTru.Cach((n.Tim[0] + n.Tim[2]) / 2, (n.Tim[1] + n.Tim[3]) / 2, l.Tim) > (n.L0 + n.RongVe + l.RongVe) / 2) return false;
            double ux = (n.Tim[2] - n.Tim[0]) / n.L0, uy = (n.Tim[3] - n.Tim[1]) / n.L0, lx = (l.Tim[2] - l.Tim[0]) / l.L0, ly = (l.Tim[3] - l.Tim[1]) / l.L0; int trong = 0;
            for (int i = 0; i < 20; i++)
                for (int j = 0; j < 5; j++)
                {
                    double s = (i + 0.5) / 20 * n.L0, t = ((j + 0.5) / 5 - 0.5) * n.RongVe, x = n.Tim[0] + ux * s - uy * t - l.Tim[0], y = n.Tim[1] + uy * s + ux * t - l.Tim[1], d = x * lx + y * ly;
                    if (d > 0 && d < l.L0 && Math.Abs(lx * y - ly * x) < l.RongVe / 2) trong++;
                }
            return trong > 20 && !(Math.Abs(ux * ly - uy * lx) > 0.98 && Vuot(n, l) && Vuot(l, n));
        }
        /// Hai đầu của a đều nhô ra khỏi thân b: hai ống bắt chéo.
        static bool Vuot(OngNet a, OngNet b)
        {
            double ux = (b.Tim[2] - b.Tim[0]) / b.L0, uy = (b.Tim[3] - b.Tim[1]) / b.L0, p = ux * (a.Tim[1] - b.Tim[1]) - uy * (a.Tim[0] - b.Tim[0]), q = ux * (a.Tim[3] - b.Tim[1]) - uy * (a.Tim[2] - b.Tim[0]);
            return Math.Min(p, q) < -b.RongVe / 2 - 0.1 && Math.Max(p, q) > b.RongVe / 2 + 0.1;
        }
        /// Một mép của o là mặt đầu của ống n: o là thân côn, tê, khoảng giữa hai bích.
        static bool MatDau(OngNet n, OngNet o)
        {
            if (Math.Abs(Cheo(n, o)) < 0.98) return false;
            return new[] { o.A, o.B }.Any(c => Dai(c) <= 1.5 * n.RongVe && new[] { 0, 2 }.Any(k => KlLoaiTru.Cach(n.Tim[k], n.Tim[k + 1], c) <= CHAM));
        }
        /// Hai nét chéo bằng nhau cắt nhau ở giữa: hộp đứng, trục đứng xuyên sàn, không phải đoạn ống nằm. Trả tâm x, y, hai nửa đường chéo ux, uy, vx, vy.
        static List<double[]> HopCheo(List<double[]> canh)
        {
            List<double[]> kq = new List<double[]>();
            foreach (IGrouping<string, double[]> g in canh.Where(c => Dai(c) >= 0.2).GroupBy(c => Math.Round((c[0] + c[2]) / 2 / 0.03) + "|" + Math.Round((c[1] + c[3]) / 2 / 0.03)).Where(g => g.Count() > 1))
            {
                List<double[]> d = g.ToList();
                for (int i = 0; i < d.Count; i++)
                    for (int j = i + 1; j < d.Count; j++)
                    {
                        double a = Dai(d[i]), ux = d[i][2] - d[i][0], uy = d[i][3] - d[i][1], vx = d[j][2] - d[j][0], vy = d[j][3] - d[j][1], ngan = Math.Min(Dai(new[] { ux, uy, vx, vy }), Dai(new[] { -ux, -uy, vx, vy })) / 2;
                        if (Math.Abs(a - Dai(d[j])) <= 0.02 * a && ngan > 0.05) kq.Add(new[] { (d[i][0] + d[i][2]) / 2, (d[i][1] + d[i][3]) / 2, ux / 2, uy / 2, vx / 2, vy / 2 });
                    }
            }
            return kq;
        }
        static bool TrongHop(double[] h, OngNet o)
        {
            double x = (o.Tim[0] + o.Tim[2]) / 2 - h[0], y = (o.Tim[1] + o.Tim[3]) / 2 - h[1], cheo = h[2] * h[5] - h[3] * h[4], toi = 2 * Math.Sqrt(h[2] * h[2] + h[3] * h[3]) + 0.2;
            return Math.Abs(x * h[5] - y * h[4]) + Math.Abs(h[2] * y - h[3] * x) <= 1.05 * Math.Abs(cheo) && o.L0 <= toi && o.RongVe <= toi;
        }
        /// o nằm sát bên hông n: khoảng hở giữa hai ống, miệng gió gắn hông.
        static bool Canh(OngNet n, OngNet o)
        {
            if (Math.Abs(Cheo(n, o)) > 0.02) return false;
            double ux = (n.Tim[2] - n.Tim[0]) / n.L0, uy = (n.Tim[3] - n.Tim[1]) / n.L0, p = (o.Tim[0] - n.Tim[0]) * ux + (o.Tim[1] - n.Tim[1]) * uy, q = (o.Tim[2] - n.Tim[0]) * ux + (o.Tim[3] - n.Tim[1]) * uy;
            double xa = Math.Abs(ux * ((o.Tim[1] + o.Tim[3]) / 2 - n.Tim[1]) - uy * ((o.Tim[0] + o.Tim[2]) / 2 - n.Tim[0])) - (n.RongVe + o.RongVe) / 2;
            return xa > -CHAM && xa < 2 * CHAM && Math.Min(n.L0, Math.Max(p, q)) - Math.Max(0, Math.Min(p, q)) > 0.2 * o.L0;
        }
        /// Đoạn ngắn o nằm ngang trước đầu ống n: khoảng đặt quạt, hộp đứng.
        static bool Ngang(OngNet n, OngNet o)
        {
            if (Math.Abs(Cheo(n, o)) < 0.98 || o.L0 > 1.3 * n.RongVe) return false;
            double ux = (n.Tim[2] - n.Tim[0]) / n.L0, uy = (n.Tim[3] - n.Tim[1]) / n.L0, dx = (o.Tim[0] + o.Tim[2]) / 2 - n.Tim[0], dy = (o.Tim[1] + o.Tim[3]) / 2 - n.Tim[1], d = dx * ux + dy * uy;
            return Math.Abs(ux * dy - uy * dx) <= 0.1 && (d < 0 && d > -2 || d > n.L0 && d < n.L0 + 2);
        }
        static bool Tron(OngNet o) { return Math.Abs(o.RongVe - TRON * Math.Round(o.RongVe / TRON)) <= TRON_SAI; }
        static bool Bang(OngNet a, OngNet b) { return Math.Abs(a.RongVe - b.RongVe) <= 0.02 * a.RongVe; }
        static bool Mau(OngNet o, List<double[]> ngat)
        {
            double x = (o.Tim[0] + o.Tim[2]) / 2, y = (o.Tim[1] + o.Tim[3]) / 2;
            if (o.L0 > NGAT_MAX) return false;
            List<double[]> gan = ngat.Where(p => Math.Abs(p[0] - x) <= NGAT_MAX && Math.Abs(p[1] - y) <= NGAT_MAX).ToList();
            return gan.Any(p => gan.Any(q => p != q && Dai(new[] { p[0], p[1], q[0], q[1] }) <= NGAT_MAX && KlLoaiTru.Cach(x, y, new[] { p[0], p[1], q[0], q[1] }) <= o.RongVe));
        }

        /// Kéo dài từng ống qua cút, côn, tê theo tim. Trả mọi đoạn tim kể cả chỗ nối: x0, y0, x1, y1, rộng.
        static List<double[]> Noi(List<OngNet> ong, List<double[]> canh)
        {
            foreach (OngNet o in ong) o.Dai = o.L0;
            List<double[]> tim = ong.Select(o => new[] { o.Tim[0], o.Tim[1], o.Tim[2], o.Tim[3], o.RongVe }).ToList();
            var cap = ong.SelectMany((a, i) => ong.Skip(i + 1).Where(b => Gan(a, b, 4 * Math.Max(a.RongVe, b.RongVe) + 1) && KlLoaiTru.Cach((b.Tim[0] + b.Tim[2]) / 2, (b.Tim[1] + b.Tim[3]) / 2, a.Tim) <= b.L0 / 2 + 4 * Math.Max(a.RongVe, b.RongVe) + 1).SelectMany(b => new[] { 0, 1, 2, 3 }.Select(k =>
            {
                double l; double[] st; int loai = LoaiNoi(a, k / 2, b, k % 2, canh, out l, out st);
                return new { A = a, Ka = k / 2, B = b, Kb = k % 2, Loai = loai, St = st, L = l };
            }))).Where(c => c.Loai > 0).OrderBy(c => c.Loai).ThenBy(c => c.L).ToList();
            List<OngNet[]> ke = new List<OngNet[]>();
            foreach (var c in cap)
            {
                if (c.A.Noi[c.Ka] || c.B.Noi[c.Kb]) continue;
                // giữa hai ống lệch tim còn một đoạn ống chéo: để hai cút nối, khỏi tính đoạn chéo hai lần
                if (c.Loai == 1 && c.L > CHAM && ong.Any(o => o != c.A && o != c.B && KlLoaiTru.Cach((o.Tim[0] + o.Tim[2]) / 2, (o.Tim[1] + o.Tim[3]) / 2, Dau(c.A, c.Ka).Take(2).Concat(Dau(c.B, c.Kb).Take(2)).ToArray()) <= o.RongVe / 2)) continue;
                c.A.Noi[c.Ka] = c.B.Noi[c.Kb] = true; ke.Add(new[] { c.A, c.B });
                double w = Math.Max(c.A.RongVe, c.B.RongVe); double[] a = Dau(c.A, c.Ka), b = Dau(c.B, c.Kb);
                if (c.Loai == 1) { (c.A.RongVe >= c.B.RongVe ? c.A : c.B).Dai += c.L; tim.Add(new[] { a[0], a[1], b[0], b[1], w }); continue; }
                double px = a[0] + c.St[0] * a[2], py = a[1] + c.St[0] * a[3];
                c.A.Dai += c.St[0]; c.B.Dai += c.St[1];
                tim.Add(new[] { a[0], a[1], px, py, w }); tim.Add(new[] { b[0], b[1], px, py, w });
            }
            // ống không có chữ gần: theo ống nối tiếp, hoặc ống thẳng hàng qua van, quạt, tiêu âm, khi cùng bề rộng
            ke.AddRange(ong.SelectMany((a, i) => ong.Skip(i + 1).Where(b => Gan(a, b, 4.1) && Math.Abs(Cheo(a, b)) < 0.02 && ThangHang(a, b)).Select(b => new[] { a, b })).ToList());
            for (bool doi = true; doi; )
            {
                doi = false;
                foreach (OngNet[] k in ke.Where(k => (k[0].Co == null) != (k[1].Co == null) && Bang(k[0], k[1]))) { k[0].Co = k[1].Co = k[0].Co ?? k[1].Co; doi = true; }
            }
            int goc = tim.Count;
            foreach (var d in ong.SelectMany(o => new[] { 0, 1 }.Where(k => !o.Noi[k]).Select(k => { double[] x = Dau(o, k); return new { O = o, X = x[0], Y = x[1], Ux = x[2], Uy = x[3] }; })).ToList())
            {
                // tê: nhánh kéo tới tim ống chính
                double tot = double.MaxValue;
                for (int i = 0; i < goc; i++)
                {
                    double[] t = tim[i]; double vx = t[2] - t[0], vy = t[3] - t[1], l = Dai(t), cheo = d.Ux * vy - d.Uy * vx;
                    if (l < 1e-6 || Math.Abs(cheo) < 0.17 * l || i < ong.Count && ong[i] == d.O) continue;
                    double s = ((t[0] - d.X) * vy - (t[1] - d.Y) * vx) / cheo, r = ((t[0] - d.X) * d.Uy - (t[1] - d.Y) * d.Ux) / cheo;
                    if (s > -t[4] / 2 && s <= t[4] / 2 + 0.6 && r >= -0.02 && r <= 1.02) tot = Math.Min(tot, Math.Max(0, s));
                }
                if (tot == double.MaxValue)
                {
                    // đầu tự do: côn thu vào quạt, miệng; phải có nét kéo ra từ cả hai góc
                    double[] xa = new double[2];
                    foreach (double[] c in canh.Where(c => Math.Min(Math.Abs(c[0] - d.X) + Math.Abs(c[1] - d.Y), Math.Abs(c[2] - d.X) + Math.Abs(c[3] - d.Y)) <= d.O.RongVe + 0.3))
                        foreach (int k in new[] { 0, 2 })
                        {
                            double ex = c[k] - d.X, ey = c[k + 1] - d.Y, bx = c[2 - k] - d.X, by = c[3 - k] - d.Y, n = d.Ux * ey - d.Uy * ex, doc = bx * d.Ux + by * d.Uy;
                            if (Math.Abs(ex * d.Ux + ey * d.Uy) > CHAM || Math.Abs(Math.Abs(n) - d.O.RongVe / 2) > CHAM || Math.Abs(d.Ux * by - d.Uy * bx) > d.O.RongVe) continue;
                            xa[n > 0 ? 1 : 0] = Math.Max(xa[n > 0 ? 1 : 0], doc);
                        }
                    tot = Math.Min(xa[0], xa[1]); if (tot > 1 || tot < CHAM) continue;
                }
                d.O.Dai += tot; tim.Add(new[] { d.X, d.Y, d.X + tot * d.Ux, d.Y + tot * d.Uy, d.O.RongVe });
            }
            return tim;
        }

        /// Đầu k của ống: x, y, hướng ra ngoài.
        static double[] Dau(OngNet o, int k) { double[] t = o.Tim; return new[] { t[2 * k], t[2 * k + 1], (t[2 * k] - t[2 - 2 * k]) / o.L0, (t[2 * k + 1] - t[3 - 2 * k]) / o.L0 }; }

        static bool ThangHang(OngNet a, OngNet b)
        {
            double x = (b.Tim[0] + b.Tim[2]) / 2 - a.Tim[0], y = (b.Tim[1] + b.Tim[3]) / 2 - a.Tim[1], ux = (a.Tim[2] - a.Tim[0]) / a.L0, uy = (a.Tim[3] - a.Tim[1]) / a.L0;
            return Math.Abs(ux * y - uy * x) <= CHAM && Math.Abs(x * ux + y * uy - a.L0 / 2) - (a.L0 + b.L0) / 2 <= 4;
        }

        /// Hai đầu ống nối nhau: 0 = không, 1 = thẳng (côn, thân tê, lệch tim), dài l; 2 = cút, st = từ mỗi đầu tới giao tim.
        static int LoaiNoi(OngNet oa, int ka, OngNet ob, int kb, List<double[]> canh, out double l, out double[] st)
        {
            double[] a = Dau(oa, ka), b = Dau(ob, kb);
            double dx = b[0] - a[0], dy = b[1] - a[1], w = Math.Max(oa.RongVe, ob.RongVe), cheo = a[2] * b[3] - a[3] * b[2], doc = dx * a[2] + dy * a[3], ngang = Math.Abs(a[2] * dy - a[3] * dx);
            l = Math.Sqrt(dx * dx + dy * dy); st = null;
            if (l > 4 * w + 1) return 0;
            if (Math.Abs(cheo) < 0.02)
                return a[2] * b[2] + a[3] * b[3] < 0 && doc > -CHAM && ngang <= 1.5 * w && (doc <= CHAM ? ngang <= CHAM : CoCanh(canh, a[0], a[1], a[2], a[3], doc, w) && !CoMay(canh, a, doc)) ? 1 : 0;
            if (Math.Abs(cheo) < 0.17) return 0;
            double s = (dx * b[3] - dy * b[2]) / cheo, t = (dx * a[3] - dy * a[2]) / cheo;
            if (s < -CHAM || t < -CHAM || s > 1.5 * w + 0.3 || t > 1.5 * w + 0.3) return 0;
            st = new[] { Math.Max(0, s), Math.Max(0, t) };
            return 2;
        }

        /// Khoảng hở dài l phía trước (x, y) có nét của ống chạy dọc theo, không hở quá 0,1 m: có côn, thân tê; hở là quạt, van, tiêu âm.
        static double Doc(double[] a, double[] b) { return (b[0] - a[0]) * a[2] + (b[1] - a[1]) * a[3]; }
        /// Giữa hai đầu ống có từ 3 nét cắt ngang tim: đầu côn, hai mặt quạt hoặc hộp tiêu âm, đầu côn. Côn trơn, kể cả có vỏ bọc, không tới 3.
        static bool CoMay(List<double[]> canh, double[] a, double doc)
        {
            return canh.Where(c => Math.Abs((c[2] - c[0]) * a[2] + (c[3] - c[1]) * a[3]) <= 0.02 * Dai(c))
                .Where(c => ((c[0] - a[0]) * a[3] - (c[1] - a[1]) * a[2]) * ((c[2] - a[0]) * a[3] - (c[3] - a[1]) * a[2]) < 0)
                .Select(c => (c[0] - a[0]) * a[2] + (c[1] - a[1]) * a[3]).Where(p => p > 0.02 && p < doc - 0.02).Select(p => Math.Round(p, 2)).Distinct().Count() >= 3;
        }
        static bool CoCanh(List<double[]> canh, double x, double y, double ux, double uy, double l, double w)
        {
            double toi = 0;
            foreach (double[] k in canh.Where(c => new[] { 0, 2 }.All(i => Math.Abs(ux * (c[i + 1] - y) - uy * (c[i] - x)) <= 1.5 * w + CHAM))
                .Select(c => { double p = (c[0] - x) * ux + (c[1] - y) * uy, q = (c[2] - x) * ux + (c[3] - y) * uy; return new[] { Math.Min(p, q), Math.Max(p, q) }; }).OrderBy(k => k[0]))
            {
                if (k[0] > toi + 0.1) break;
                toi = Math.Max(toi, k[1]);
            }
            return toi >= l - 0.1;
        }
    }
}
