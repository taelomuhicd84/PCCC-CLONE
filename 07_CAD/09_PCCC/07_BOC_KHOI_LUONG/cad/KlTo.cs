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
        const int MAT_BANG = 1, SO_DO = 2, HINH = 3, PHU = 4, CAU = 5, SO_DO_LA = 6; // SO_DO_LA: tên có chữ SƠ ĐỒ nhưng có thể vẽ trên mặt bằng: luôn đếm, luôn nhắc
        class TieuDe { public ChuKl C; public int K; public double Cao; }
        class ToCua : ToKl { public ChuKl C; } // C: chính dòng chữ làm tên

        static readonly Regex RE_MAT_BANG = new Regex(@"\bMAT BANG\b|^\W*MB\b|\b(FLOOR|CEILING|ROOF|SITE|GROUND|BASEMENT|KEY)\b.*\bPLAN\b|\bLAYOUT\b");
        const string DAU = @"^\W*(HINH \d+\W*|\d+\W+)?(BAN VE )?((DIEU CHINH|CAI TAO|BO SUNG|LAP MOI|HOAN CONG) )*";
        // "SƠ ĐỒ" trơn chưa đủ: sơ đồ bố trí, đi dây, tuyến ống, phân vùng, tổng thể vẽ trên mặt bằng
        static readonly Regex RE_SO_DO = new Regex(DAU + @"(SO DO (NGUYEN L|KHONG GIAN|DON TUYEN|TRUC\b|(ONG |THANG )?DUNG\b|KHO?OI\b(?=\W*$|\W+(CUA |CHO |TONG THE )?(HE THONG|HT|BAO|CHUA|TU|TRUNG TAM|DIEU KHIEN|CAP|NGUON|BOM|TRAM|THIET BI|LOA|AM THANH|MANG|KET NOI)\b)|CONG NGHE|CAP (DIEN|NUOC|NGUON)|DAU (NOI|DAY|TU)\b|LIEN DONG|DIEU KHIEN|MACH\b|NUT\b|QUY TRINH|THUY LUC|(HE THONG|KET NOI|LAP DAT TU (TRUNG TAM|BAO CHAY|DIEN|DIEU KHIEN|BOM)\b)(?!.*\b(TANG|LAU)\b)|(BAO|CHUA) CHAY\b(?!.*\b(TANG|LAU|HAM|TRET|MAI|SAN|NHA|KHO|KHOOI|BLOCK|THAP|TOA|KHU|XUONG|PHONG|TONG THE)\b))|NGUYEN L[YI] (?!HOAT DONG)|.*\b(ISOMETRIC|SCHEMATIC|RISER DIAGRAM|SINGLE LINE)\b)"),
            RE_HINH = new Regex(DAU + @"(CAC )?(CHI TIET|MAT CAT|MAT DUNG|HINH CAT|(TYPICAL |CROSS )?(DETAILS?|SECTIONS?))\b"),
            // "KÍ HIỆU.BV" là ô số hiệu của khung tên, không phải tên tờ
            RE_PHU = new Regex(DAU + @"((BANG )?(K[YI] ?HIEU(?!\W*(BV|BAN VE)\b)|GHI CHU|CHU THICH|CHU GIAI|THUYET MINH|DANH MUC|LEGENDS?|SYMBOLS?|GENERAL NOTES?)\b|(BANG )?TINH TOAN (THUY LUC|NGUON DIEN|AC ?QUY))"),
            RE_CAU = new Regex(@"^[^:=]*[:=]\W*\w"), // "GHI CHÚ: TRẦN GIẢ" là một câu, đặt tên cho bảng thì được, cho cả tờ thì không
            RE_BANG = new Regex(@"\bBANG (K|TINH)"),
            RE_SO_DO_LA = new Regex(@"\bSO DO\b(?! (CHI DAN|THOAT|VI TRI)\b)"), // ba loại này là biển treo tường, hình chỉ vị trí ở khung tên
            RE_TEN_TANG = new Regex(@"^\W*((COT |COS |CAO DO )?(SAN )?(TANG|LAU) (?<ten>\d+|HAM ?\d*|TRET|LUNG|MAI|KY THUAT|AP MAI|TUM|DIEN HINH|THUONG)|(?<ten>MAI|TRET|HAM \d+|SAN THUONG))\b"),
            RE_HE = new Regex(@"^\W*(HE THONG|BO TRI|BAO CHAY|CHUA CHAY|HUT KHOI|TANG AP|CHIEU SANG)\b"), RE_CO_HE = new Regex(@"\b(BAO CHAY|CHUA CHAY|HUT KHOI|TANG AP)\b"),
            // nhãn máy, nhãn ống trên sơ đồ ("QUẠT HÚT KHÓI (TẦNG HẦM)", "BƠM CHỮA CHÁY ĐẶT TẠI TẦNG HẦM"), tên công ty, dấu cơ quan, hình độ rọi ở phương tiện chữa cháy: không bao giờ là tên mặt bằng
            RE_NHAN = new Regex(@"^\W*(\d+ )?(CUM )?(BOM|MAY|QUAT|TU|BE|BON|VAN|ONG(?! GIO)|TRUC|HONG|HOP|DAY|LEN|XUONG|DI|TOI|NGUON|MODULE|PHONG CHAY|CHIEU SANG PHUONG TIEN)\b|\b(CONG TY|CTY|TNHH|CO PHAN|CANH SAT|THAM DUYET)\b"),
            RE_TANG = new Regex(@"\b(TANG|LAU) (\d+|HAM ?\d*|TRET|LUNG|MAI|KY THUAT|AP MAI|TUM|DIEN HINH)\b|\bSAN THUONG\b|\bTRET\b|\b(\d+(ST|ND|RD|TH)|GROUND|BASEMENT|ROOF) FLOOR\b"),
            RE_NHA = new Regex(@"\b(KHO|NHA|KHOI|KHOOI|BLOCK|KHU|THAP|TOA|XUONG) ([A-Z]?\d+|[A-Z])\b");

        static string[] Doc(string chu) { return NhanDangKl.DocHai(Regex.Replace(chu ?? "", "%%[UOKuok]", "")); }
        /// Chữ dài là câu ghi chú, không phải tiêu đề.
        static int Kieu(string chu)
        {
            if (chu.Length > 100) return 0;
            string[] s = Doc(chu);
            return s.Any(RE_MAT_BANG.IsMatch) ? MAT_BANG : s.Any(RE_SO_DO.IsMatch) ? SO_DO : s.Any(RE_HINH.IsMatch) ? HINH : s.Any(RE_PHU.IsMatch) ? s.Any(RE_CAU.IsMatch) ? CAU : PHU : s.Any(RE_SO_DO_LA.IsMatch) ? SO_DO_LA : 0;
        }
        public static bool LaMatBang(string chu) { return Kieu(chu) == MAT_BANG; }
        /// Tầng, nhà ghi trong tên mặt bằng: "MẶT BẰNG BÁO CHÁY KHO K1 TẦNG 2" ⇒ "TANG 2 KHO K1". "" = không ghi.
        public static string Tang(string ten) { string s = Doc(ten)[0].Replace("LAU ", "TANG "); return string.Join(" ", RE_TANG.Matches(s).Cast<Match>().Concat(RE_NHA.Matches(s).Cast<Match>()).Select(m => m.Value).ToArray()); }
        internal static string Gon(string ten) { return Regex.Replace(Regex.Replace(ten, "%%[UOKuok]", ""), @"\s+", " ").Trim(); }

        static bool Trong(double[] k, double x, double y) { return x >= k[0] && x <= k[2] && y >= k[1] && y <= k[3]; }
        static bool Trong(double[] k, ChuKl c) { return Trong(k, c.X, c.Y); }
        static bool Chua(double[] to, double[] nho) { return Trong(to, nho[0], nho[1]) && Trong(to, nho[2], nho[3]); }
        static double Dt(double[] k) { return (k[2] - k[0]) * (k[3] - k[1]); }
        static ToKl To(double[] k, LoaiTo loai, ChuKl ten) { return new ToCua { C = ten, X0 = k[0], Y0 = k[1], X1 = k[2], Y1 = k[3], Loai = loai, Ten = ten == null ? "" : Gon(ten.Chu) }; }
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
            List<ToKl> kq = to.Select(k => XetTo(k, chu, td.Where(t => Trong(k, t.C)).OrderByDescending(t => t.Cao).ToList())).ToList();
            // nét bao nhà cũng có khi đúng tỉ lệ khổ giấy: tên MẶT BẰNG ghi ngay trên, dưới nét đó và không nằm trong khung khác (tờ khổ kéo dài bên cạnh cũng là khung)
            foreach (ToKl t in kq.Where(t => t.Loai == LoaiTo.KhongDem && td.Any(x => x.K == MAT_BANG && x.C.X >= t.X0 && x.C.X <= t.X1 && Math.Max(t.Y0 - x.C.Y, x.C.Y - t.Y1) <= 15 && !khung.Any(k => Math.Min(k[2] - k[0], k[3] - k[1]) >= 10 && Trong(k, x.C) && !Chua(k, Khung(t)))))) t.Loai = LoaiTo.KhongRo;
            return kq;
        }

        static ToKl XetTo(double[] k, List<ChuKl> chu, List<TieuDe> td)
        {
            TieuDe ten = td.FirstOrDefault(t => t.K == MAT_BANG);
            if (ten != null) return To(k, LoaiTo.MatBang, ten.C);
            // chi tiết, ghi chú có cả trên mặt bằng nên phải là tên tờ: ở dải dưới hoặc cột phải của khung
            Func<ChuKl, bool> choTen = c => c.Y <= k[1] + 0.25 * (k[3] - k[1]) || c.X >= k[0] + 0.7 * (k[2] - k[0]);
            ten = td.FirstOrDefault(t => t.K == SO_DO && choTen(t.C)) ?? td.FirstOrDefault(t => t.K < CAU && choTen(t.C));
            if (ten == null) return To(k, LoaiTo.KhongRo, td.Where(t => t.K == SO_DO || t.K == SO_DO_LA).Select(t => t.C).FirstOrDefault());
            TieuDe la = ten.K == SO_DO ? null : td.FirstOrDefault(t => t.K == SO_DO_LA && choTen(t.C) && t.Cao >= (ten.K == PHU ? 1 : 1.2) * ten.Cao); // to hơn hẳn tên chi tiết thì đó mới là tên tờ
            if (la != null) return To(k, LoaiTo.KhongRo, la.C);
            // chữ to bằng tên tờ ở chỗ tên tờ. Một, hai tên tầng: có thể là mặt bằng ghi tên lạ ("TẦNG 2 - BÁO CHÁY"); sơ đồ, mặt cắt thì ghi tên nhiều tầng. Nhãn thiết bị giữa hình ("QUẠT TẦNG HẦM"), tên tầng của sơ đồ trục đứng không tính
            HashSet<ChuKl> truc = ten.K == SO_DO ? TrucDung(chu.Where(c => c.Chu.Length <= 60 && Trong(k, c))) : new HashSet<ChuKl>();
            List<ChuKl> to = chu.Where(c => c.Chu.Length <= 60 && Trong(k, c) && choTen(c) && KlLoaiTru.Cao(c) >= ten.Cao && !truc.Contains(c) && new[] { 0, SO_DO_LA }.Contains(Kieu(c.Chu))).ToList();
            if (ten.K == PHU && to.Any(c => c.Chu.Count(char.IsLetter) >= 8)) return To(k, LoaiTo.KhongRo, ten.C); // tờ nào cũng có ghi chú, ký hiệu: còn tên khác to hơn thì đó mới là tên tờ
            to.RemoveAll(c => RE_NHAN.IsMatch(Doc(c.Chu)[0]));
            // "HỆ THỐNG BÁO CHÁY NHÀ XƯỞNG"; "PHƯƠNG ÁN BÁO CHÁY KHO A" to gấp đôi tên sơ đồ: sơ đồ chỉ là hình nhỏ trên tờ đó
            if (to.Any(c => RE_HE.IsMatch(Doc(c.Chu)[0]) && Math.Abs(c.Y - ten.C.Y) > 3 * ten.Cao || KlLoaiTru.Cao(c) >= 2 * ten.Cao && RE_CO_HE.IsMatch(Doc(c.Chu)[0]))) return To(k, LoaiTo.KhongRo, ten.C);
            int tang = to.SelectMany(c => RE_TANG.Matches(Doc(c.Chu)[0]).Cast<Match>().Select(m => m.Value)).Distinct().Count();
            return To(k, tang == 1 || tang == 2 ? LoaiTo.KhongRo : LoaiTo.KhongDem, ten.C);
        }

        /// Tên tầng của sơ đồ trục đứng: từ ba tên khác nhau thẳng một cột, ở ba độ cao khác nhau. Tên các mặt bằng nhỏ xếp ngang hoặc xếp ô trên một tờ thì không thẳng cột đủ ba tên.
        static HashSet<ChuKl> TrucDung(IEnumerable<ChuKl> chu)
        {
            var tang = chu.Select(c => new { C = c, Ten = Doc(c.Chu).Select(s => RE_TEN_TANG.Match(s)).Where(m => m.Success).Select(m => m.Groups["ten"].Value.Trim()).FirstOrDefault() }).Where(t => t.Ten != null).OrderBy(t => t.C.Y).ToList();
            HashSet<ChuKl> kq = new HashSet<ChuKl>();
            foreach (var a in tang)
            {
                double lech = 2 * KlLoaiTru.Cao(a.C); // chữ thẳng mép trái, thẳng tâm hoặc thẳng mép phải
                foreach (double mep in new[] { -0.5, 0, 0.5 })
                {
                    var cot = tang.Where(t => Math.Abs(t.C.X + mep * t.C.W - a.C.X - mep * a.C.W) <= lech).ToList();
                    if (cot.Select(t => t.Ten).Distinct().Count() >= 3 && cot.Where((t, i) => i == 0 || t.C.Y - cot[i - 1].C.Y > 1).Count() >= 3) kq.UnionWith(cot.Select(t => t.C));
                }
            }
            return kq;
        }

        /// Handle của món (mon: ký hiệu có khung W, H; nét thì W = 0) → tờ hoặc hình không đếm chứa nó.
        /// nghi (nếu có): nhận thêm các tờ, hình có tên sơ đồ, chi tiết, mặt cắt, ghi chú mà còn nghi nên vẫn đếm.
        public static Dictionary<string, ToKl> Loc(List<double[]> khung, List<ChuKl> chu, List<DiemKl> mon, List<ToKl> nghi = null)
        {
            Dictionary<string, ToKl> kq = new Dictionary<string, ToKl>();
            List<TieuDe> td = DocTieuDe(chu);
            if (td.All(t => t.K == MAT_BANG)) return kq;
            List<ToKl> to = Tim(khung, chu, td), hop = Hop(khung, to, td, chu, mon).ToList(), hinh = to.Concat(hop).Where(t => t.Loai == LoaiTo.KhongDem).ToList();
            if (nghi != null) nghi.AddRange(to.Where(t => t.Loai == LoaiTo.KhongRo && t.Ten != "" && Kieu(t.Ten) != PHU).Concat(hop.Where(t => t.Loai == LoaiTo.KhongRo)));
            // mặt bằng dán thành block, có tên riêng và không nằm trong tờ nào: đè lên tờ chi tiết của người khác thì vẫn là mặt bằng, chỉ bỏ theo tờ, hình nằm ngay trong block đó
            HashSet<string> roi = new HashSet<string>(td.Where(t => t.K == MAT_BANG && t.C.Khoi != "" && !to.Any(k => Trong(Khung(k), t.C))).Select(t => t.C.Khoi));
            // mọi ký hiệu nằm gọn trong tờ chi tiết thì đó là đoạn mặt bằng trích đặt vào tờ, không phải mặt bằng đè lên
            ILookup<string, DiemKl> theoKhoi = mon.Where(m => m.W > 0).ToLookup(m => m.Handle.Split('#')[0]);
            roi.RemoveWhere(b => theoKhoi.Contains(b) && theoKhoi[b].All(m => hinh.Any(h => Trong(Khung(h), m.X, m.Y))));
            foreach (DiemKl m in mon)
            {
                string b = m.Handle.Split('#')[0];
                ToKl t = hinh.FirstOrDefault(h => Trong(Khung(h), m.X, m.Y) && (!roi.Contains(b) || ((ToCua)h).C.Khoi == b));
                if (t != null) kq[m.Handle] = t;
            }

            // hình dán thành một block: tên hình nằm trong block, rộng từ 35 % cả hình và ở dưới (sơ đồ thì ở đâu cũng được). Cả tầng dán thành block thì tên chi tiết chỉ rộng một góc.
            // Block có mấy hình xếp cạnh nhau thì cộng bề rộng các tên, và ký hiệu nào cũng phải ở quanh một tên
            foreach (IGrouping<string, DiemKl> g in mon.Where(m => m.Handle.IndexOf('#') > 0 && !kq.ContainsKey(m.Handle)).GroupBy(m => m.Handle.Split('#')[0]).ToList())
            {
                double y0 = g.Min(m => m.Y), y1 = g.Max(m => m.Y); List<TieuDe> ts = td.Where(t => t.C.Khoi == g.Key).ToList();
                List<TieuDe> ten = ts.Where(t => t.K == SO_DO || t.K == HINH && t.C.Y <= y0 + 0.25 * (y1 - y0)).OrderByDescending(t => t.Cao).ToList();
                if (ten.Count == 0 || ts.Any(t => t.K == MAT_BANG)) continue;
                double x0 = Math.Min(ten.Min(t => t.C.X - t.C.W / 2), g.Min(m => m.X)), x1 = Math.Max(ten.Max(t => t.C.X + t.C.W / 2), g.Max(m => m.X));
                if (ten[0].C.W < 0.35 * (x1 - x0) && (ten.Sum(t => t.C.W) < 0.35 * (x1 - x0) || g.Any(m => ten.All(t => Math.Abs(m.X - t.C.X) > 1.5 * t.C.W)))) continue;
                ToKl h = To(new[] { x0, y0, x1, y1 }, LoaiTo.KhongDem, ten[0].C);
                foreach (DiemKl m in g) kq[m.Handle] = h;
            }

            // tờ có cả mặt bằng lẫn hình khác vẽ rời: các cụm từ ba ký hiệu nằm trọn ngay trên một tên hình, không có tên mặt bằng xen giữa; gộp lại rộng từ 0,4 lần tên đó và đứng ngoài phạm vi các ký hiệu còn lại của tờ
            foreach (ToKl a in to.Where(t => t.Loai == LoaiTo.MatBang))
            {
                double[] k = Khung(a); List<TieuDe> trong = td.Where(t => t.C.Khoi == "" && Trong(k, t.C) && t.K < PHU).ToList();
                if (trong.All(t => t.K == MAT_BANG)) continue;
                List<DiemKl> tb = mon.Where(m => m.W > 0 && !kq.ContainsKey(m.Handle) && Trong(k, m.X, m.Y)).ToList(); Dictionary<TieuDe, List<DiemKl>> theoTen = new Dictionary<TieuDe, List<DiemKl>>();
                foreach (List<DiemKl> cum in KlLoaiTru.Cum(tb, 5).Where(c => c.Count >= 3))
                {
                    double y0 = cum.Min(m => m.Y), y1 = cum.Max(m => m.Y);
                    TieuDe t = trong.Where(x => x.K != MAT_BANG && x.C.Y < y0 && cum.All(m => Math.Abs(m.X - x.C.X) <= 0.75 * x.C.W)).OrderByDescending(x => x.C.Y).FirstOrDefault();
                    if (t == null || y1 - t.C.Y > t.C.W || trong.Any(x => x.K == MAT_BANG && x.C.Y > t.C.Y + t.Cao && x.C.Y < y0)) continue;
                    if (!theoTen.ContainsKey(t)) theoTen[t] = new List<DiemKl>(); theoTen[t].AddRange(cum);
                }
                HashSet<DiemKl> daCo = new HashSet<DiemKl>(theoTen.Where(h => Rong(h) >= 0.4 * h.Key.C.W).SelectMany(h => h.Value));
                foreach (KeyValuePair<TieuDe, List<DiemKl>> h in theoTen.Where(h => daCo.Contains(h.Value[0])))
                {
                    ToKl o = To(new[] { h.Value.Min(m => m.X), h.Value.Min(m => m.Y), h.Value.Max(m => m.X), h.Value.Max(m => m.Y) }, LoaiTo.KhongDem, h.Key.C);
                    List<DiemKl> le = tb.Where(m => !daCo.Contains(m) && Trong(Khung(o), m.X, m.Y)).ToList(), con = tb.Where(m => !daCo.Contains(m) && !le.Contains(m)).ToList(); // le: van, đồng hồ lẻ nằm giữa các cụm
                    if (con.Count == 0 && !mon.Any(m => m.W == 0 && !kq.ContainsKey(m.Handle) && Trong(k, m.X, m.Y) && !Trong(Khung(o), m.X, m.Y))) { if (nghi != null) { o.Loai = LoaiTo.KhongRo; nghi.Add(o); } continue; } // bỏ nữa thì tờ mặt bằng không còn ký hiệu, nét ống nào
                    if (con.Count > 0 && con.Min(m => m.X) <= o.X1 && con.Max(m => m.X) >= o.X0 && con.Min(m => m.Y) <= o.Y1 && con.Max(m => m.Y) >= o.Y0) continue;
                    foreach (DiemKl m in h.Value.Concat(le)) kq[m.Handle] = o;
                }
            }
            return kq;
        }

        static double Rong(KeyValuePair<TieuDe, List<DiemKl>> h) { return h.Value.Max(m => m.X) - h.Value.Min(m => m.X); }

        /// Tên bảng trơn ("GHI CHÚ", "BẢNG KÝ HIỆU"): từ hai dòng chữ. "GHI CHÚ: TRẦN GIẢ", "KÝ HIỆU PHÒNG P.101" hay ghi trong phòng, cùng tên phòng và diện tích: phải có ba dòng thẳng mép trái, không kể nhãn địa chỉ, cỡ ống (dưới sáu chữ cái).
        static bool LaBang(TieuDe t, List<ChuKl> dong)
        {
            if (t.K == PHU && Doc(t.C.Chu).Any(s => RE_BANG.IsMatch(s) || RE_PHU.IsMatch(s) && !RE_PHU.Replace(s, "").Any(char.IsLetterOrDigit))) return dong.Count >= 2;
            List<double> trai = dong.Where(x => x.Chu.Count(char.IsLetter) >= 6).Select(x => x.X - x.W / 2).OrderBy(x => x).ToList();
            return trai.Where((x, i) => i >= 2 && x - trai[i - 2] <= 0.3 * t.Cao).Any();
        }

        /// Ô chữ nhật vẽ quanh một hình, tên hình ngay dưới ô hoặc trong ô; bảng ký hiệu, ghi chú thì tên ở trên và trong ô phải có các dòng của bảng (LaBang) hoặc từ hai hình chi tiết, không thì có thể là căn phòng: trả về KhongRo, vẫn đếm. Tên phải rộng từ 25 % ô: khung bao cả nhà có chữ "MẶT CẮT A-A" thì không phải.
        static IEnumerable<ToKl> Hop(List<double[]> khung, List<ToKl> to, List<TieuDe> td, List<ChuKl> chu, List<DiemKl> mon)
        {
            foreach (TieuDe t in td.Where(t => t.K != MAT_BANG && t.K != SO_DO_LA))
            {
                ChuKl c = t.C; double x0 = c.X - c.W / 2, x1 = c.X + c.W / 2;
                double[] o = khung.Where(k =>
                {
                    double w = k[2] - k[0], h = k[3] - k[1];
                    if (Math.Min(w, h) < 1.5 || c.W < 0.25 * w || Math.Min(x1, k[2]) - Math.Max(x0, k[0]) < 0.8 * c.W) return false;
                    bool trong = Trong(k, c), duoi = !trong && c.Y < k[1] && k[1] - c.Y <= c.H / 2 + 3 * t.Cao, tren = !trong && c.Y > k[3] && c.Y - k[3] <= c.H / 2 + 3 * t.Cao;
                    return t.K >= PHU ? tren || trong && c.Y >= k[3] - 0.25 * h - c.H / 2 : trong || duoi;
                }).OrderBy(Dt).FirstOrDefault();
                if (o == null || td.Any(x => x.K == MAT_BANG && Trong(o, x.C)) || to.Any(a => Chua(o, Khung(a)) || Chua(Khung(a), o) && Dt(o) > 0.25 * Dt(Khung(a)))) continue;
                List<ChuKl> dong = t.K < PHU ? null : chu.Where(x => x != c && Trong(o, x)).ToList();
                if (dong != null && dong.Count < 2) continue;
                // chữ S, H của ký hiệu đầu báo không phải dòng chữ của bảng
                bool bang = dong == null || td.Count(x => x.K == HINH && Trong(o, x.C)) >= 2 || LaBang(t, dong.Where(x => !mon.Any(m => m.W > 0 && (m.Handle == x.Khoi || Math.Abs(x.X - m.X) <= m.W / 2 && Math.Abs(x.Y - m.Y) <= m.H / 2))).ToList());
                if (bang || !to.Any(a => a.Loai == LoaiTo.KhongDem && Chua(Khung(a), o))) yield return To(o, bang ? LoaiTo.KhongDem : LoaiTo.KhongRo, c);
            }
        }
    }
}
