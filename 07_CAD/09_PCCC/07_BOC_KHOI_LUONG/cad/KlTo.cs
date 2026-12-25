// Tờ nào, hình nào trên bản vẽ không phải mặt bằng (sơ đồ nguyên lý, sơ đồ không gian, chi tiết, mặt cắt, ký hiệu, ghi chú): ký hiệu, ống trên đó không phải khối lượng.
// Đếm dư sửa được bằng mắt, mất thiết bị thật thì không ai thấy: không có khung, không có tiêu đề hoặc còn nghi thì vẫn đếm. File thuần .NET, toạ độ mét.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TKPCCC.KhoiLuong
{
    public static class KlTo
    {
        const int MAT_BANG = 1, SO_DO = 2, HINH = 3, PHU = 4;
        class TieuDe { public ChuKl C; public int K; public double Cao; }

        static readonly Regex RE_MAT_BANG = new Regex(@"\bMAT BANG\b|^\W*MB\b|\b(FLOOR|CEILING|ROOF|SITE|GROUND|BASEMENT|KEY)\b.*\bPLAN\b|\bLAYOUT\b");
        const string DAU = @"^\W*(HINH \d+\W*|\d+\W+)?(BAN VE )?";
        static readonly Regex RE_SO_DO = new Regex(DAU + @"(SO DO (?!CHI DAN|THOAT|VI TRI)|NGUYEN L[YI] (?!HOAT DONG)|.*\b(ISOMETRIC|SCHEMATIC|RISER DIAGRAM|SINGLE LINE)\b)"),
            RE_HINH = new Regex(DAU + @"(CAC )?(CHI TIET|MAT CAT|MAT DUNG|HINH CAT|(TYPICAL |CROSS )?(DETAILS?|SECTIONS?))\b"),
            RE_PHU = new Regex(DAU + @"(BANG )?(K[YI] ?HIEU|GHI CHU|CHU THICH|CHU GIAI|THUYET MINH|DANH MUC|LEGENDS?|SYMBOLS?|GENERAL NOTES?)\b"),
            RE_HE = new Regex(@"^\W*(HE THONG|BO TRI|BAO CHAY|CHUA CHAY|HUT KHOI|TANG AP|CHIEU SANG)\b"),
            RE_TANG = new Regex(@"\b(TANG|LAU) (\d+|HAM ?\d*|TRET|LUNG|MAI|KY THUAT|AP MAI|TUM|DIEN HINH)\b|\bSAN THUONG\b|\bTRET\b|\b(\d+(ST|ND|RD|TH)|GROUND|BASEMENT|ROOF) FLOOR\b"),
            RE_NHA = new Regex(@"\b(KHO|NHA|KHOI|KHOOI|BLOCK|KHU|THAP|TOA|XUONG) ([A-Z]?\d+|[A-Z])\b");

        static string[] Doc(string chu) { return NhanDangKl.DocHai(Regex.Replace(chu ?? "", "%%[UOKuok]", "")); }
        /// Chữ dài là câu ghi chú, không phải tiêu đề.
        static int Kieu(string chu)
        {
            if (chu.Length > 100) return 0;
            string[] s = Doc(chu);
            return s.Any(RE_MAT_BANG.IsMatch) ? MAT_BANG : s.Any(RE_SO_DO.IsMatch) ? SO_DO : s.Any(RE_HINH.IsMatch) ? HINH : s.Any(RE_PHU.IsMatch) ? PHU : 0;
        }
        public static bool LaMatBang(string chu) { return Kieu(chu) == MAT_BANG; }
        /// Tầng, nhà ghi trong tên mặt bằng: "MẶT BẰNG BÁO CHÁY KHO K1 TẦNG 2" ⇒ "TANG 2 KHO K1". "" = không ghi.
        public static string Tang(string ten) { string s = Doc(ten)[0].Replace("LAU ", "TANG "); return string.Join(" ", RE_TANG.Matches(s).Cast<Match>().Concat(RE_NHA.Matches(s).Cast<Match>()).Select(m => m.Value).ToArray()); }
        internal static string Gon(string ten) { return Regex.Replace(Regex.Replace(ten, "%%[UOKuok]", ""), @"\s+", " ").Trim(); }

        static bool Trong(double[] k, double x, double y) { return x >= k[0] && x <= k[2] && y >= k[1] && y <= k[3]; }
        static bool Trong(double[] k, ChuKl c) { return Trong(k, c.X, c.Y); }
        static bool Chua(double[] to, double[] nho) { return Trong(to, nho[0], nho[1]) && Trong(to, nho[2], nho[3]); }
        static double Dt(double[] k) { return (k[2] - k[0]) * (k[3] - k[1]); }
        static ToKl To(double[] k, LoaiTo loai, ChuKl ten) { return new ToKl { X0 = k[0], Y0 = k[1], X1 = k[2], Y1 = k[3], Loai = loai, Ten = ten == null ? "" : Gon(ten.Chu) }; }
        static double[] Khung(ToKl t) { return new[] { t.X0, t.Y0, t.X1, t.Y1 }; }
        static List<TieuDe> DocTieuDe(IEnumerable<ChuKl> chu) { return chu.Select(c => new TieuDe { C = c, K = Kieu(c.Chu), Cao = KlLoaiTru.Cao(c) }).Where(t => t.K > 0).ToList(); }

        /// Các tờ có tiêu đề. khung: mọi hình chữ nhật kín {x0,y0,x1,y1}, kể cả trong block khung tên. Khung tờ có tỉ lệ khổ giấy A (√2), cạnh ngắn từ 10 m.
        public static List<ToKl> Tim(List<double[]> khung, List<ChuKl> chu) { return Tim(khung, chu, DocTieuDe(chu)); }
        static List<ToKl> Tim(List<double[]> khung, List<ChuKl> chu, List<TieuDe> td)
        {
            List<double[]> a = new List<double[]>();
            foreach (double[] k in khung.OrderByDescending(Dt))
            {
                double w = k[2] - k[0], h = k[3] - k[1], tl = Math.Max(w, h) / Math.Min(w, h);
                if (Math.Min(w, h) >= 10 && tl >= 1.34 && tl <= 1.49 && td.Any(t => Trong(k, t.C)) && !a.Any(b => Enumerable.Range(0, 4).All(i => Math.Abs(b[i] - k[i]) <= 0.02 * w))) a.Add(k);
            }
            List<double[]> to = new List<double[]>();
            foreach (double[] k in a)
            {
                if (to.Any(b => Chua(b, k))) continue; // đường viền trong của khung, hình trong tờ
                List<double[]> con = a.Where(b => b != k && Chua(k, b)).ToList();
                if (con.Any(b => con.Any(c => (c[0] > b[2] || c[1] > b[3]) && Dt(b) <= 1.6 * Dt(c) && Dt(c) <= 1.6 * Dt(b)))) continue; // khung gom nhiều tờ
                to.Add(k);
            }
            return to.Select(k => XetTo(k, chu, td.Where(t => Trong(k, t.C)).OrderByDescending(t => t.Cao).ToList())).ToList();
        }

        static ToKl XetTo(double[] k, List<ChuKl> chu, List<TieuDe> td)
        {
            TieuDe ten = td.FirstOrDefault(t => t.K == MAT_BANG);
            if (ten != null) return To(k, LoaiTo.MatBang, ten.C);
            // chi tiết, ghi chú có cả trên mặt bằng nên phải là tên tờ: ở dải dưới hoặc cột phải của khung
            Func<ChuKl, bool> choTen = c => c.Y <= k[1] + 0.25 * (k[3] - k[1]) || c.X >= k[0] + 0.7 * (k[2] - k[0]);
            ten = td.FirstOrDefault(t => t.K == SO_DO && choTen(t.C)) ?? td.FirstOrDefault(t => choTen(t.C));
            if (ten == null) return To(k, LoaiTo.KhongRo, null);
            // một, hai tên tầng chữ to bằng tên tờ: có thể là mặt bằng ghi tên lạ ("TẦNG 2 - BÁO CHÁY"); sơ đồ, mặt cắt thì ghi tên nhiều tầng
            List<ChuKl> to = chu.Where(c => c.Chu.Length <= 60 && Trong(k, c) && KlLoaiTru.Cao(c) >= ten.Cao && Kieu(c.Chu) == 0).ToList();
            if (to.Any(c => choTen(c) && RE_HE.IsMatch(Doc(c.Chu)[0]) && Math.Abs(c.Y - ten.C.Y) > 3 * ten.Cao)) return To(k, LoaiTo.KhongRo, null); // "HỆ THỐNG BÁO CHÁY NHÀ XƯỞNG" ở chỗ tên tờ
            int tang = to.SelectMany(c => RE_TANG.Matches(Doc(c.Chu)[0]).Cast<Match>().Select(m => m.Value)).Distinct().Count();
            return To(k, tang == 1 || tang == 2 ? LoaiTo.KhongRo : LoaiTo.KhongDem, ten.C);
        }

        /// Handle của món (mon: ký hiệu có khung W, H; nét thì W = 0) → tờ hoặc hình không đếm chứa nó.
        public static Dictionary<string, ToKl> Loc(List<double[]> khung, List<ChuKl> chu, List<DiemKl> mon)
        {
            Dictionary<string, ToKl> kq = new Dictionary<string, ToKl>();
            List<TieuDe> td = DocTieuDe(chu);
            if (td.All(t => t.K == MAT_BANG)) return kq;
            List<ToKl> to = Tim(khung, chu, td), hinh = to.Where(t => t.Loai == LoaiTo.KhongDem).Concat(Hop(khung, to, td)).ToList();
            foreach (DiemKl m in mon) { ToKl t = hinh.FirstOrDefault(h => Trong(Khung(h), m.X, m.Y)); if (t != null) kq[m.Handle] = t; }

            // hình dán thành một block: tên hình nằm trong block, rộng từ 35 % cả hình và ở dưới (sơ đồ thì ở đâu cũng được). Cả tầng dán thành block thì tên chi tiết chỉ rộng một góc
            foreach (IGrouping<string, DiemKl> g in mon.Where(m => m.Handle.IndexOf('#') > 0 && !kq.ContainsKey(m.Handle)).GroupBy(m => m.Handle.Split('#')[0]).ToList())
            {
                List<TieuDe> ts = td.Where(t => t.C.Khoi == g.Key).ToList();
                TieuDe t0 = ts.Where(t => t.K == SO_DO || t.K == HINH).OrderByDescending(t => t.Cao).FirstOrDefault();
                if (t0 == null || ts.Any(t => t.K == MAT_BANG)) continue;
                double x0 = Math.Min(t0.C.X - t0.C.W / 2, g.Min(m => m.X)), x1 = Math.Max(t0.C.X + t0.C.W / 2, g.Max(m => m.X)), y0 = g.Min(m => m.Y), y1 = g.Max(m => m.Y);
                if (t0.C.W < 0.35 * (x1 - x0) || t0.K == HINH && t0.C.Y > y0 + 0.25 * (y1 - y0)) continue;
                ToKl h = To(new[] { x0, y0, x1, y1 }, LoaiTo.KhongDem, t0.C);
                foreach (DiemKl m in g) kq[m.Handle] = h;
            }

            // tờ có cả mặt bằng lẫn hình khác vẽ rời: cụm từ ba ký hiệu nằm trọn ngay trên một tên hình, không có tên mặt bằng xen giữa
            foreach (ToKl a in to.Where(t => t.Loai == LoaiTo.MatBang))
            {
                double[] k = Khung(a); List<TieuDe> trong = td.Where(t => t.C.Khoi == "" && Trong(k, t.C) && t.K != PHU).ToList();
                if (trong.All(t => t.K == MAT_BANG)) continue;
                foreach (List<DiemKl> cum in KlLoaiTru.Cum(mon.Where(m => m.W > 0 && !kq.ContainsKey(m.Handle) && Trong(k, m.X, m.Y)).ToList(), 5).Where(c => c.Count >= 3))
                {
                    double y0 = cum.Min(m => m.Y), y1 = cum.Max(m => m.Y);
                    TieuDe t = trong.Where(x => x.K != MAT_BANG && x.C.Y < y0 && cum.All(m => Math.Abs(m.X - x.C.X) <= 0.75 * x.C.W)).OrderByDescending(x => x.C.Y).FirstOrDefault();
                    if (t == null || y1 - t.C.Y > t.C.W || trong.Any(x => x.K == MAT_BANG && x.C.Y > t.C.Y + t.Cao && x.C.Y < y0)) continue;
                    ToKl h = To(new[] { cum.Min(m => m.X), y0, cum.Max(m => m.X), y1 }, LoaiTo.KhongDem, t.C);
                    foreach (DiemKl m in cum) kq[m.Handle] = h;
                }
            }
            return kq;
        }

        /// Ô chữ nhật vẽ quanh một hình, tên hình ngay dưới ô hoặc trong ô; bảng ký hiệu, ghi chú thì tên ở trên. Tên phải rộng từ 25 % ô: khung bao cả nhà có chữ "MẶT CẮT A-A" thì không phải.
        static IEnumerable<ToKl> Hop(List<double[]> khung, List<ToKl> to, List<TieuDe> td)
        {
            foreach (TieuDe t in td.Where(t => t.K != MAT_BANG))
            {
                ChuKl c = t.C; double x0 = c.X - c.W / 2, x1 = c.X + c.W / 2;
                double[] o = khung.Where(k =>
                {
                    double w = k[2] - k[0], h = k[3] - k[1];
                    if (Math.Min(w, h) < 1.5 || c.W < 0.25 * w || Math.Min(x1, k[2]) - Math.Max(x0, k[0]) < 0.8 * c.W) return false;
                    bool trong = Trong(k, c), duoi = !trong && c.Y < k[1] && k[1] - c.Y <= c.H / 2 + 3 * t.Cao, tren = !trong && c.Y > k[3] && c.Y - k[3] <= c.H / 2 + 3 * t.Cao;
                    return t.K == PHU ? tren || trong && c.Y >= k[3] - 0.25 * h - c.H / 2 : trong || duoi;
                }).OrderBy(Dt).FirstOrDefault();
                if (o == null || td.Any(x => x.K == MAT_BANG && Trong(o, x.C)) || to.Any(a => Chua(o, Khung(a)) || Chua(Khung(a), o) && Dt(o) > 0.25 * Dt(Khung(a)))) continue;
                yield return To(o, LoaiTo.KhongDem, c);
            }
        }
    }
}
