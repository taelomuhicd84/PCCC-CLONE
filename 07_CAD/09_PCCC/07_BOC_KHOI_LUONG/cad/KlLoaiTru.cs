// Nhận theo hình học, không theo tên: bảng ký hiệu, dải nét mẫu layer, nét ống vẽ lặp (không đếm); ký hiệu nằm trên ống (đầu phun). File thuần .NET, toạ độ mét.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using TKPCCC.TinhToan;

namespace TKPCCC.KhoiLuong
{
    /// Một nhóm nét của KlLoaiTru.OngTheoDau, tính bằng mét (riêng MotDau là các nét): CoDau = nét có đầu phun; Theo = nét không có đầu phun, nhận vì nối vào; MotDau = nét chạm ống nhưng giống tường nên không nhận; DaCoOng = nhóm không nhận vì các đầu phun trên nét đã nằm trên ống khác.
    public class TheoDauKl { public int SoDau; public double CoDau, Theo, DaCoOng; public List<NetKl> MotDau = new List<NetKl>(); }

    public static class KlLoaiTru
    {
        class Hang { public DiemKl K; public ChuKl C; public string Ma; public double Trai; }

        static double Trai(ChuKl c) { return c.X - c.W / 2; }
        // cao MỘT dòng: khung của chữ nhiều dòng cao gấp mấy lần, suy lại từ diện tích khung (mỗi chữ cái rộng khoảng 0,6 lần cao)
        internal static double Cao(ChuKl c) { return c.H <= 0 ? 0.25 : c.W <= 0 ? c.H : Math.Min(c.H, Math.Sqrt(c.W * c.H / (0.6 * c.Chu.Length))); }

        /// Bảng ký hiệu: từ ba ký hiệu thẳng cột, bên phải cùng hàng là tên thiết bị, các tên cũng thẳng mép trái. Trả Handle mọi ký hiệu trong khung bảng.
        /// Nhãn thiết bị trên mặt bằng không bị nhầm vì phải đủ ba câu khác nhau, hai loại thiết bị trở lên, và chữ có cỡ ống gió ("SEAG 400x400") không tính là tên trong bảng.
        public static HashSet<string> BangKyHieu(List<DiemKl> kyHieu, List<ChuKl> chu, NhanDangKl nd)
        {
            HashSet<string> kq = new HashSet<string>();
            List<ChuKl> theoY = chu.Where(c => c.Chu.Trim() != "").OrderBy(c => c.Y).ToList();
            double[] y = theoY.Select(c => c.Y).ToArray();
            double caoLon = theoY.Count > 0 ? theoY.Max(c => Cao(c)) : 0;
            Func<double, int> tu = v => { int i = Array.BinarySearch(y, v); if (i < 0) return ~i; while (i > 0 && y[i - 1] == y[i]) i--; return i; };
            // chữ trong lòng một ký hiệu ("CO2" trên bình, "PCCC" trên cánh tủ) là nhãn của ký hiệu đó, không phải tên hàng. Giữ ký hiệu nhỏ nhất chứa chữ
            Dictionary<ChuKl, DiemKl> nhanCua = new Dictionary<ChuKl, DiemKl>();
            foreach (DiemKl k in kyHieu.OrderByDescending(k => k.W * k.H)) for (int i = tu(k.Y - k.H / 2); i < y.Length && y[i] <= k.Y + k.H / 2; i++) if (Math.Abs(theoY[i].X - k.X) <= k.W / 2) nhanCua[theoY[i]] = k;
            List<Hang> hang = new List<Hang>();
            foreach (DiemKl k in kyHieu)
            {
                double r = Math.Max(1.5 * caoLon, k.H / 2); Hang tot = null; DiemKl ben;
                int i = tu(k.Y - r);
                for (; i < y.Length && y[i] <= k.Y + r; i++)
                {
                    ChuKl c = theoY[i]; double h = Cao(c), xa = Trai(c) - (k.X + k.W / 2);
                    if (xa < -h || xa > 25 * h || Math.Abs(c.Y - k.Y) > Math.Max(1.5 * h, k.H / 2)) continue;
                    // ký hiệu bên cạnh: đứng sát (≤ 1,5 lần cỡ ký hiệu này), không phải khung to trùm cả bảng
                    if (nhanCua.TryGetValue(c, out ben) && ben != k && Math.Max(ben.W, ben.H) <= 3 * Math.Max(k.W, k.H) && ben.X - ben.W / 2 - k.X - k.W / 2 <= 1.5 * Math.Max(k.W, k.H)) continue;
                    // tên dài xuống dòng thành hai chữ thẳng mép: lấy dòng gần tâm ký hiệu hơn
                    if (tot != null && (Trai(c) > tot.Trai + h || (Trai(c) > tot.Trai - h && Math.Abs(c.Y - k.Y) >= Math.Abs(tot.C.Y - k.Y)))) continue;
                    tot = new Hang { K = k, C = c, Trai = Trai(c) };
                }
                int w, g; string ei;
                if (tot == null || nd.CoGio(tot.C.Chu, out w, out g, out ei)) continue;
                tot.Ma = nd.LuatTen(tot.C.Chu);
                if (tot.Ma != "") hang.Add(tot);
            }

            HashSet<Hang> da = new HashSet<Hang>();
            foreach (Hang goc in hang.OrderBy(a => a.K.Y).ToList())
            {
                if (da.Contains(goc)) continue;
                double h = Cao(goc.C); List<Hang> cot = new List<Hang> { goc };
                foreach (Hang a in hang.Where(a => !da.Contains(a) && a.K.Y >= goc.K.Y && a != goc).OrderBy(a => a.K.Y))
                    if (Math.Abs(a.K.X - goc.K.X) <= Math.Max(h, Math.Max(a.K.W, goc.K.W) / 2) && Math.Abs(a.Trai - goc.Trai) <= h && a.K.Y - cot[cot.Count - 1].K.Y <= 30 * h) cot.Add(a);
                foreach (Hang a in cot) da.Add(a);
                if (cot.Count < 3 || cot.Select(a => a.C.Chu.Trim().ToUpperInvariant()).Distinct().Count() < 3 || cot.Select(a => a.Ma).Distinct().Count() < 2) continue;

                double x0 = cot.Min(a => a.K.X - a.K.W / 2), x1 = cot.Max(a => a.C.X + a.C.W / 2), y0 = cot[0].K.Y, y1 = cot[cot.Count - 1].K.Y;
                // hàng đầu, hàng cuối có tên máy không biết: đi tiếp theo các chữ thẳng mép trái
                List<ChuKl> thang = theoY.Where(c => Math.Abs(Trai(c) - goc.Trai) <= h).ToList();
                foreach (ChuKl c in thang) if (c.Y > y1 && c.Y - y1 <= 10 * h) y1 = c.Y;
                for (int i = thang.Count - 1; i >= 0; i--) if (thang[i].Y < y0 && y0 - thang[i].Y <= 10 * h) y0 = thang[i].Y;
                foreach (DiemKl k in kyHieu) if (k.X + k.W / 2 >= x0 - h && k.X <= x1 && k.Y >= y0 - 1.5 * h && k.Y <= y1 + 1.5 * h) kq.Add(k.Handle);
            }
            foreach (Hang a in hang) if (!kq.Contains(a.K.Handle) && DuoiTieuDe(a, theoY, nd)) kq.Add(a.K.Handle);
            return kq;
        }

        /// Dãy ký hiệu mẫu không tiêu đề, không tên: từ bốn ký hiệu, mỗi mã đúng một cái trên cả bản vẽ, đứng sát nhau (2 m) thành hàng hoặc cột, quanh dãy không có ký hiệu nào khác trong 5 m.
        /// Phòng trực thật cũng có tủ, nút ấn, chuông, đèn cạnh nhau nhưng có tường, dây quanh nó: coVat({x0,y0,x1,y1}, handle của dãy) cho biết quanh dãy có nét nào khác không; có thì vẫn đếm.
        public static HashSet<string> HangMau(List<DiemKl> kh, Func<double[], HashSet<string>, bool> coVat)
        {
            List<DiemKl> le = kh.Where(k => k.Ma != "").GroupBy(k => k.Ma).Where(g => g.Count() == 1).Select(g => g.First()).ToList();
            foreach (List<DiemKl> cum in Cum(le, 2).Where(c => c.Count >= 4))
            {
                double[] h = Hop(cum); double w = cum.Max(k => k.X) - cum.Min(k => k.X), c0 = cum.Max(k => k.Y) - cum.Min(k => k.Y);
                if (Math.Min(w, c0) > 0.35 * Math.Max(w, c0) || kh.Any(k => !cum.Contains(k) && k.X >= h[0] - 5 && k.X <= h[2] + 5 && k.Y >= h[1] - 5 && k.Y <= h[3] + 5)) continue;
                HashSet<string> ma = new HashSet<string>(cum.Select(k => k.Handle));
                if (!coVat(new[] { h[0] - 3, h[1] - 3, h[2] + 3, h[3] + 3 }, ma)) return ma;
            }
            return new HashSet<string>();
        }

        static double[] Hop(List<DiemKl> ds) { return new[] { ds.Min(k => k.X - k.W / 2), ds.Min(k => k.Y - k.H / 2), ds.Max(k => k.X + k.W / 2), ds.Max(k => k.Y + k.H / 2) }; }
        /// Gom cụm: cái này cách cái kia (tâm tới tâm) không quá cach mét thì cùng cụm.
        internal static List<List<DiemKl>> Cum(List<DiemKl> kh, double cach)
        {
            List<DiemKl> ds = kh.OrderBy(k => k.X).ToList(); int[] cha = Enumerable.Range(0, ds.Count).ToArray();
            Func<int, int> goc = null; goc = i => cha[i] == i ? i : cha[i] = goc(cha[i]);
            for (int i = 0; i < ds.Count; i++)
                for (int j = i + 1; j < ds.Count && ds[j].X - ds[i].X <= cach; j++)
                    if (Math.Abs(ds[j].Y - ds[i].Y) <= cach && Math.Sqrt(Math.Pow(ds[j].X - ds[i].X, 2) + Math.Pow(ds[j].Y - ds[i].Y, 2)) <= cach) cha[goc(j)] = goc(i);
            return Enumerable.Range(0, ds.Count).GroupBy(goc).Select(g => g.Select(i => ds[i]).ToList()).ToList();
        }

        const double CUM_CACH = 15, TIEU_DE_XA = 15; // m, quy ước máy: thiết bị trong một mặt bằng cách nhau tới 15 m, tên mặt bằng nằm cách thiết bị tới 15 m
        /// Mặt bằng chép ra chỗ khác: hai cụm rời nhau, cùng mã, từ 5 cái, từ 70 % trùng nhau (sai 0,1 m) sau một phép dời. Hai cụm có tên khác tầng, khác nhà là tầng giống nhau thật.
        /// Chỉ để nhắc. daBo: ký hiệu đã bỏ vì nằm trên sơ đồ, chi tiết; hai cụm cùng đã bỏ thì thôi.
        public static List<LapKl> BanChep(List<DiemKl> kh, List<ChuKl> chu, HashSet<string> daBo)
        {
            List<ChuKl> ten = chu.Where(c => KlTo.LaMatBang(c.Chu)).ToList();
            var cum = Cum(kh.Where(k => k.Ma != "").ToList(), CUM_CACH).Where(c => c.Count >= 5).Select(c =>
            {
                double[] h = Hop(c); double x = (h[0] + h[2]) / 2;
                ChuKl t = ten.Where(a => a.X >= h[0] - TIEU_DE_XA && a.X <= h[2] + TIEU_DE_XA && a.Y >= h[1] - TIEU_DE_XA && a.Y <= h[3] + TIEU_DE_XA).OrderBy(a => Math.Abs(a.X - x) + Math.Abs(a.Y - h[1])).FirstOrDefault();
                return new { Ds = c.GroupBy(k => k.Ma).Where(g => g.Count() >= 5).ToDictionary(g => g.Key, g => g.ToList()), H = h, Ten = t == null ? "" : KlTo.Gon(t.Chu), Tang = t == null ? "" : KlTo.Tang(t.Chu), Bo = 2 * c.Count(k => daBo.Contains(k.Handle)) > c.Count };
            }).ToList();
            List<LapKl> kq = new List<LapKl>(); HashSet<string> da = new HashSet<string>();
            for (int i = 0; i < cum.Count; i++)
                foreach (string ma in cum[i].Ds.Keys)
                {
                    if (da.Contains(i + ma)) continue;
                    LapKl l = null;
                    for (int j = i + 1; j < cum.Count; j++)
                    {
                        List<DiemKl> b; int so; double tl;
                        if (cum[i].Bo && cum[j].Bo || !cum[j].Ds.TryGetValue(ma, out b) || cum[i].Tang != "" && cum[j].Tang != "" && cum[i].Tang != cum[j].Tang || (so = Trung(cum[i].Ds[ma], b, out tl)) == 0) continue;
                        if (l == null) { kq.Add(l = new LapKl { Ma = ma, So = so }); l.Cho.Add(Cho(cum[i].Ten, cum[i].H, cum[i].Bo)); }
                        l.So = Math.Min(l.So, so); l.Cho.Add(Cho(cum[j].Ten + (tl == 1 ? "" : (cum[j].Ten == "" ? "" : ", ") + "cỡ vẽ gấp " + tl.ToString("0.##", CultureInfo.GetCultureInfo("vi-VN")) + " lần chỗ đầu"), cum[j].H, cum[j].Bo)); da.Add(j + ma);
                    }
                }
            return kq;
        }
        static KeyValuePair<string, double[]> Cho(string ten, double[] h, bool bo) { return new KeyValuePair<string, double[]>(bo ? "sơ đồ, chi tiết đã bỏ" : ten, new[] { (h[0] + h[2]) / 2, (h[1] + h[3]) / 2 }); }

        /// Số cái của a trùng chỗ với b sau phép dời hợp nhất; 0 = không phải bản chép (dưới 5 cái hoặc dưới 70 % của cụm đông hơn).
        /// tl: b vẽ to gấp mấy lần a. Bản dán ở tỉ lệ khác thì ký hiệu cũng to nhỏ theo, nên tỉ lệ lấy ở cỡ ký hiệu.
        static int Trung(List<DiemKl> a, List<DiemKl> b, out double tl)
        {
            int nhieu = Math.Max(a.Count, b.Count); double ca = CoGiua(a), cb = CoGiua(b);
            List<double> thu = new List<double> { 1 }; if (ca > 0 && cb > 0 && Math.Abs(cb / ca - 1) > 0.02) thu.Add(cb / ca);
            if (Math.Min(a.Count, b.Count) >= 0.7 * nhieu) foreach (double t in thu)
            {
                int n = TrungCho(a.Select(k => new[] { k.X * t, k.Y * t }).ToList(), b.Select(k => new[] { k.X, k.Y }).ToList()).Count;
                if (n >= 5 && n >= 0.7 * nhieu) { tl = t; return n; }
            }
            tl = 1; return 0;
        }
        static double CoGiua(List<DiemKl> ds) { return ds.Select(k => k.W + k.H).OrderBy(x => x).ElementAt(ds.Count / 2); }
        /// Số thứ tự các điểm của a trùng chỗ với điểm của b (sai 0,1 m) sau phép dời hợp nhất. Chừng 40 điểm rải đều của a ghép với mọi điểm của b để bầu phép dời theo ô 0,1 m, chỉ xét kỹ 10 phép dời nhiều phiếu nhất:
        /// thử mọi cặp thì cụm nghìn đầu phun chạy nhiều phút. Khoảng dời rơi đúng mép ô thì phiếu tách ra tới bốn ô: cộng phiếu các ô kề, và chỉ giữ ô nhiều phiếu nhất trong đám kề nhau.
        static List<int> TrungCho(List<double[]> a, List<double[]> b)
        {
            const double SAI = 0.1; int buoc = Math.Max(1, a.Count / 40);
            Func<double, double, int, long> o = (x, y, ke) => (((long)Math.Floor(x / SAI) + ke % 3 - 1) << 32) ^ (uint)((int)Math.Floor(y / SAI) + ke / 3 - 1); // ke 0–8: ô kề, 4 = chính ô đó
            ILookup<long, double[]> cho = b.ToLookup(q => o(q[0], q[1], 4));
            Func<double, double, bool> co = (x, y) => Enumerable.Range(0, 9).Any(i => cho[o(x, y, i)].Any(m => Math.Abs(m[0] - x) <= SAI && Math.Abs(m[1] - y) <= SAI));
            var phieu = a.Where((p, i) => i % buoc == 0).SelectMany(p => b.Select(q => new[] { q[0] - p[0], q[1] - p[1] })).GroupBy(d => o(d[0], d[1], 4)).Select((g, i) => new { D = g.First(), So = g.Count(), I = i }).ToList();
            var bau = phieu.ToDictionary(c => o(c.D[0], c.D[1], 4)); int lon = phieu.Max(c => c.So);
            return phieu.Where(c => 8 * c.So >= lon).Select(c => new { C = c, Ke = Enumerable.Range(0, 9).Select(i => o(c.D[0], c.D[1], i)).Where(bau.ContainsKey).Select(h => bau[h]).ToList() })
                .Where(x => !x.Ke.Any(c => c.So > x.C.So || c.So == x.C.So && c.I < x.C.I)).OrderByDescending(x => x.Ke.Sum(c => c.So)).Take(10).Select(x => x.C.D)
                .Select(d => Enumerable.Range(0, a.Count).Where(i => co(a[i][0] + d[0], a[i][1] + d[1])).ToList()).OrderByDescending(l => l.Count).First();
        }

        static readonly Regex RE_TIEU_DE = new Regex(@"^\W*(BANG\s+)?(K[YI]\s*HIEU|CHU\s*THICH|CHU\s*GIAI|GHI\s*CHU|LEGENDS?|SYMBOLS?)\b");
        static bool LaTieuDe(ChuKl c) { return RE_TIEU_DE.IsMatch(ChuVn.BoDau(c.Chu).ToUpperInvariant()); }
        /// Bảng ký hiệu mà phần lớn hàng vẽ bằng nét rời nên không đủ ba block: chữ bên phải ký hiệu nằm trong một cột thẳng mép có từ ba tên thiết bị khác nhau, và ngay trên cột là tiêu đề KÝ HIỆU, GHI CHÚ, CHÚ THÍCH.
        static bool DuoiTieuDe(Hang a, List<ChuKl> theoY, NhanDangKl nd)
        {
            double h = Cao(a.C); int i = theoY.IndexOf(a.C);
            List<ChuKl> cot = new List<ChuKl> { a.C };
            for (int j = i - 1; j >= 0 && cot[cot.Count - 1].Y - theoY[j].Y <= 10 * h; j--) if (Math.Abs(Trai(theoY[j]) - a.Trai) <= h) cot.Add(theoY[j]);
            double tren = a.C.Y; bool co = false;
            for (int j = i + 1; j < theoY.Count && theoY[j].Y - tren <= 10 * h && !co; j++)
            {
                if (Math.Abs(Trai(theoY[j]) - a.Trai) <= 30 * h && LaTieuDe(theoY[j])) co = true;
                else if (Math.Abs(Trai(theoY[j]) - a.Trai) <= h) { cot.Add(theoY[j]); tren = theoY[j].Y; }
            }
            if (!co) return false;
            List<string> ten = cot.Select(c => c.Chu.Trim().ToUpperInvariant()).Distinct().Where(s => nd.LuatTen(s) != "").ToList();
            return ten.Count >= 3 && ten.Select(s => nd.LuatTen(s)).Distinct().Count() >= 2;
        }

        /// Khung bảng kẻ (bảng tính, bảng thống kê) vẽ nhờ layer ống: hai cạnh đứng cùng tầm, từ ba nét ngang dài hết bảng, từ hai vách giữa nối hai nét ngang, trong ô có chữ không phải cỡ ống; hoặc mỗi hàng một hình chữ nhật (ChongHang).
        /// Mạng ống ô lưới cũng có dạng đó nhưng layer ghi cỡ ống, ô rộng hơn hẳn chữ trong ô, chữ quanh nó là cỡ ống, hoặc có ký hiệu nằm trên nét: không đụng tới.
        public static HashSet<string> KhungBang(List<NetKl> net, List<DiemKl> kyHieu, List<ChuKl> chu, NhanDangKl nd)
        {
            const double S = 0.01; // m
            HashSet<string> kq = new HashSet<string>();
            net = net.Where(n => !n.Ma.StartsWith("ONG_DN", StringComparison.Ordinal)).ToList();
            ChongHang(net, kyHieu, chu, nd, kq);
            foreach (IGrouping<string, NetKl> lop in net.Where(n => n.P.Length == 4).GroupBy(n => n.Lop))
            {
                List<NetKl> dung = lop.Where(n => Math.Abs(n.P[0] - n.P[2]) <= S && Math.Abs(n.P[1] - n.P[3]) > S).ToList();
                foreach (List<NetKl> ngang in lop.Where(n => Math.Abs(n.P[1] - n.P[3]) <= S).GroupBy(n => Math.Round(Math.Min(n.P[0], n.P[2]), 2) + "|" + Math.Round(Math.Max(n.P[0], n.P[2]), 2)).Where(g => g.Count() >= 3).Select(g => g.ToList()))
                {
                    double x0 = Math.Min(ngang[0].P[0], ngang[0].P[2]), x1 = Math.Max(ngang[0].P[0], ngang[0].P[2]);
                    foreach (NetKl t in dung.Where(n => Math.Abs(n.P[0] - x0) <= S))
                    {
                        double y0 = Math.Min(t.P[1], t.P[3]), y1 = Math.Max(t.P[1], t.P[3]);
                        List<NetKl> hang = ngang.Where(n => n.P[1] >= y0 - S && n.P[1] <= y1 + S).ToList();
                        List<NetKl> phai = dung.Where(n => Math.Abs(n.P[0] - x1) <= S && Math.Abs(Math.Min(n.P[1], n.P[3]) - y0) <= S && Math.Abs(Math.Max(n.P[1], n.P[3]) - y1) <= S).ToList();
                        List<NetKl> giua = dung.Where(n => n.P[0] > x0 + S && n.P[0] < x1 - S && new[] { n.P[1], n.P[3] }.All(y => hang.Any(m => Math.Abs(m.P[1] - y) <= S))).ToList();
                        if (hang.Count < 3 || phai.Count == 0 || giua.Count < 2) continue;
                        List<ChuKl> trong = chu.Where(c => c.X > x0 && c.X < x1 && c.Y > y0 && c.Y < y1).ToList();
                        int co = trong.Count(c => nd.Dn(c.Chu) > 0);
                        List<NetKl> khung = hang.Concat(phai).Concat(giua).Concat(new[] { t }).ToList();
                        if (trong.Count - co < giua.Count + 1 || co > trong.Count - co || !HangSat(hang.Select(n => n.P[1]), trong) || TrenOng(kyHieu, khung).Count > 0) continue;
                        foreach (NetKl n in khung) kq.Add(n.Handle);
                    }
                }
            }
            return kq;
        }

        /// Hàng của bảng cao không quá 8 lần chữ trong ô (bảng thật 3–5 lần), hàng gộp nhiều dòng chữ thì cao hơn (CotChu); mạch vòng quanh các nhà thì 30 lần. Từ nửa chiều cao bảng trở lên phải là hàng như vậy: mạch vòng có một hành lang hẹp thì không phải bảng.
        static bool HangSat(IEnumerable<double> y, List<ChuKl> trong)
        {
            List<double> t = y.OrderBy(v => v).ToList(); double cao = 8 * trong.Max(c => Cao(c));
            return Enumerable.Range(1, t.Count - 1).Where(i => t[i] - t[i - 1] <= cao || CotChu(trong, t[i - 1], t[i], cao)).Sum(i => t[i] - t[i - 1]) >= 0.5 * (t[t.Count - 1] - t[0]);
        }
        /// Giữa hai độ cao có một cột từ ba dòng chữ thẳng mép trái hoặc thẳng tâm, các dòng cách nhau, cách hai mép không quá cao. Trong ô mạch vòng chỉ có tên phòng.
        static bool CotChu(List<ChuKl> trong, double y0, double y1, double cao)
        {
            List<ChuKl> hang = trong.Where(c => c.Y > y0 && c.Y < y1).OrderBy(c => c.Y).ToList();
            return new Func<ChuKl, double>[] { Trai, c => c.X }.Any(mep => hang.Any(a =>
            {
                double so = 0, toi = y0;
                foreach (ChuKl c in hang.Where(c => Math.Abs(mep(c) - mep(a)) <= cao / 16)) { if (c.Y - c.H / 2 - toi > cao) return false; toi = Math.Max(toi, c.Y + c.H / 2); so += Math.Max(1, Math.Round(c.H / Cao(c))); }
                return so >= 3 && y1 - toi <= cao;
            }));
        }

        /// Bảng mà mỗi hàng là một hình chữ nhật kín: từ ba hình cùng hai mép trái phải xếp chồng khít, hàng nào cũng có chữ. Bỏ cả vách đứng, nét mẫu nằm lọt trong bảng.
        static void ChongHang(List<NetKl> net, List<DiemKl> kyHieu, List<ChuKl> chu, NhanDangKl nd, HashSet<string> kq)
        {
            const double S = 0.02; // m
            var hcn = net.Where(n => n.P.Length == 10 && Enumerable.Range(0, 4).All(i => Math.Min(Math.Abs(n.P[2 * i] - n.P[2 * i + 2]), Math.Abs(n.P[2 * i + 1] - n.P[2 * i + 3])) <= S) && Math.Abs(n.P[0] - n.P[8]) + Math.Abs(n.P[1] - n.P[9]) <= S)
                .Select(n => new { N = n, X0 = Math.Min(n.P[0], n.P[4]), X1 = Math.Max(n.P[0], n.P[4]), Y0 = Math.Min(n.P[1], n.P[5]), Y1 = Math.Max(n.P[1], n.P[5]) }).OrderBy(h => h.Y0).ToList();
            foreach (var g in hcn.GroupBy(h => Math.Round(h.X0, 1) + "|" + Math.Round(h.X1, 1)).Where(g => g.Count() >= 3))
            {
                var ds = g.ToList();
                for (int i = 0; i < ds.Count; )
                {
                    var hang = new[] { ds[i] }.ToList(); double tren = ds[i].Y1;
                    for (i++; i < ds.Count && ds[i].Y0 <= tren + S; i++) { hang.Add(ds[i]); tren = Math.Max(tren, ds[i].Y1); }
                    double x0 = hang[0].X0 - S, x1 = hang[0].X1 + S, y0 = hang[0].Y0 - S, y1 = tren + S;
                    List<ChuKl> trong = chu.Where(c => c.X > x0 && c.X < x1 && c.Y > y0 && c.Y < y1 && nd.Dn(c.Chu) == 0).ToList();
                    int coChu = hang.Count(h => h.Y1 - h.Y0 > S && trong.Any(c => c.Y > h.Y0 && c.Y < h.Y1));
                    if (coChu < 3 || !HangSat(hang.SelectMany(h => new[] { h.Y0, h.Y1 }), trong) || TrenOng(kyHieu, hang.Select(h => h.N).ToList()).Count > 0) continue;
                    foreach (NetKl n in net.Where(n => Enumerable.Range(0, n.P.Length / 2).All(j => n.P[2 * j] >= x0 && n.P[2 * j] <= x1 && n.P[2 * j + 1] >= y0 && n.P[2 * j + 1] <= y1))) kq.Add(n.Handle);
                }
            }
        }

        /// Handle các ký hiệu có tâm nằm trên nét ống (không quá nửa cỡ ký hiệu, tối đa 0,3 m; ký hiệu chỉ có chữ thì khung rỗng: 0,05 m như DauTrenNet).
        public static HashSet<string> TrenOng(List<DiemKl> kh, List<NetKl> ong)
        {
            List<double[]> doan = ong.SelectMany(n => Doan(n)).ToList();
            return new HashSet<string>(kh.Where(k => TrenDoan(k, doan)).Select(k => k.Handle));
        }
        static bool TrenDoan(DiemKl k, List<double[]> doan) { double r = Math.Min(0.3, Math.Max(0.1, Math.Max(k.W, k.H)) / 2); return doan.Any(d => Cach(k.X, k.Y, d) <= r); }

        /// Mã của ống có ký hiệu nằm trên (gần tâm nhất); "" = không nằm trên ống nào.
        public static string OngDuoi(DiemKl k, List<NetKl> ong)
        {
            NetKl n = ong.Where(a => TrenDoan(k, Doan(a).ToList())).OrderBy(a => Doan(a).Min(d => Cach(k.X, k.Y, d))).FirstOrDefault();
            return n == null ? "" : n.Ma;
        }

        /// Layer tên không nói gì mà nét của nó gánh các ống nhánh: từ tám đầu ống (ong: nét đã biết là ống) chạm vào nét của layer, và nét được chạm chiếm từ 70 % chiều dài layer. Tường, trục thì ống chỉ chạm vài nét lẻ trong cả layer.
        /// Trả tên layer → số đầu ống. net: nét của các layer chưa biết.
        public static Dictionary<string, int> OngChinh(List<NetKl> net, List<NetKl> ong)
        {
            const double CHAM = 0.02; // m
            List<double[]> dau = ong.Where(n => n.P.Length >= 4).SelectMany(n => new[] { new[] { n.P[0], n.P[1] }, new[] { n.P[n.P.Length - 2], n.P[n.P.Length - 1] } }).OrderBy(p => p[0]).ToList();
            double[] x = dau.Select(p => p[0]).ToArray();
            Dictionary<string, int> kq = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (IGrouping<string, NetKl> lop in net.GroupBy(n => n.Lop, StringComparer.OrdinalIgnoreCase))
            {
                HashSet<int> cham = new HashSet<int>(); double dai = 0;
                foreach (NetKl n in lop)
                {
                    bool co = false;
                    foreach (double[] d in Doan(n))
                    {
                        int i = Array.BinarySearch(x, Math.Min(d[0], d[2]) - CHAM); if (i < 0) i = ~i; else while (i > 0 && x[i - 1] == x[i]) i--;
                        for (; i < x.Length && x[i] <= Math.Max(d[0], d[2]) + CHAM; i++) if (Cach(x[i], dau[i][1], d) <= CHAM) { cham.Add(i); co = true; }
                    }
                    if (co) dai += n.Dai;
                }
                if (cham.Count >= 8 && dai >= 0.7 * lop.Sum(n => n.Dai)) kq[lop.Key] = cham.Count;
            }
            return kq;
        }

        /// Đầu phun không nằm trên ống nào (ong). Điểm nằm trên ống: như TrenDoan.
        public static List<DiemKl> NgoaiOng(List<DiemKl> dau, List<NetKl> ong)
        {
            LuoiKl luoi = new LuoiKl(ong.SelectMany(n => Doan(n)).ToList(), d => 0.3);
            return dau.Where(k => !TrenDoan(k, luoi.Tai(k.X, k.Y))).ToList();
        }

        /// Nét → các điểm (đầu phun) mà nét đi đúng tâm, sai không quá 0,05 m.
        public static Dictionary<NetKl, HashSet<DiemKl>> DauTrenNet(IEnumerable<NetKl> net, List<DiemKl> dau)
        {
            Dictionary<NetKl, HashSet<DiemKl>> kq = new Dictionary<NetKl, HashSet<DiemKl>>();
            ILookup<long, DiemKl> o = dau.ToLookup(k => O1(k.X, k.Y));
            foreach (NetKl n in net) foreach (double[] d in Doan(n)) foreach (DiemKl k in Quanh(o, d)) if (Cach(k.X, k.Y, d) <= 0.05) { HashSet<DiemKl> s; if (!kq.TryGetValue(n, out s)) kq[n] = s = new HashSet<DiemKl>(); s.Add(k); }
            return kq;
        }
        static long O1(double x, double y) { return ((long)Math.Floor(x) << 32) ^ (uint)(int)Math.Floor(y); }
        /// Vật trong các ô 1 m dọc đoạn d (có thể lặp).
        static IEnumerable<T> Quanh<T>(ILookup<long, T> o, double[] d)
        {
            int n = 1 + (int)Math.Max(Math.Abs(d[2] - d[0]), Math.Abs(d[3] - d[1]));
            for (int i = 0; i <= n; i++) for (int j = 0; j < 9; j++) foreach (T t in o[O1(d[0] + (d[2] - d[0]) * i / n + j % 3 - 1, d[1] + (d[3] - d[1]) * i / n + j / 3 - 1)]) yield return t;
        }

        /// Hai đầu của nét hở: {x, y, đỉnh kề x, y}.
        static List<double[]> Mut(NetKl n)
        {
            double[] p = n.P; int e = p.Length;
            if (e < 4 || Math.Abs(p[0] - p[e - 2]) + Math.Abs(p[1] - p[e - 1]) <= 0.02) return new List<double[]>();
            List<double[]> d = Doan(n).ToList(); double[] a = d[0], b = d[d.Count - 1];
            return new List<double[]> { new[] { a[0], a[1], a[2], a[3] }, new[] { b[2], b[3], b[0], b[1] } };
        }
        static bool MotCho(double x, double y, double x2, double y2) { return Math.Abs(x - x2) <= 0.05 && Math.Abs(y - y2) <= 0.05; }

        /// Ống vẽ lẫn trên layer kiến trúc, layer 0, layer kích thước: nhóm nét cùng layer, màu, kiểu nét có từ ba nét, mỗi nét đi đúng tâm từ hai đầu phun chưa nằm trên ống nào (dau). Ở bản vẽ thật nhóm ống có 12–460 nét như vậy, nhóm khác không có nét nào.
        /// Nhận các nét đó rồi lan sang nét hở cùng nhóm đấu đầu vào chúng, song song hoặc vuông góc (đường dẫn của chữ DN thì xiên): nét có đầu phun, nét nối hai ống đã nhận ở hai chỗ khác nhau thì nhận; phần còn lại xét từng chùm ở NhanChum.
        /// Nhóm nhiều đầu phun xét trước (bằng nhau thì nhóm ngắn hơn: trục nhà chạy hết nhà), đầu phun đã nằm trên ống nhận rồi không làm chứng cho nhóm sau, trừ khi nó ở đúng chỗ hai nét nối đuôi thẳng hàng: ống tô màu, tách layer theo cỡ đổi cỡ ở đầu phun.
        /// Trả nhóm → các nét là ống; chiTiet (nếu có): số mét từng phần, cả nhóm bị loại vì đầu phun đã có ống.
        public static Dictionary<string, List<NetKl>> OngTheoDau(Dictionary<string, List<NetKl>> nhom, List<DiemKl> dau, Dictionary<string, TheoDauKl> chiTiet = null)
        {
            Dictionary<string, List<NetKl>> kq = new Dictionary<string, List<NetKl>>();
            HashSet<DiemKl> daCo = new HashSet<DiemKl>(); // đầu phun đã nằm trên ống của nhóm nhận trước
            Dictionary<long, List<double[]>> dauOng = new Dictionary<long, List<double[]>>(); // đầu các ống đó, theo ô 1 m
            Func<NetKl, DiemKl, bool> noiDuoi = (n, k) => Mut(n).Any(a => MotCho(a[0], a[1], k.X, k.Y) && Enumerable.Range(0, 9).Any(i =>
            {
                List<double[]> o; if (!dauOng.TryGetValue(O1(a[0] + i % 3 - 1, a[1] + i / 3 - 1), out o)) return false;
                double ux = a[2] - a[0], uy = a[3] - a[1];
                return o.Any(b => { double vx = b[2] - b[0], vy = b[3] - b[1]; return MotCho(a[0], a[1], b[0], b[1]) && ux * vx + uy * vy < 0 && Math.Abs(ux * vy - uy * vx) <= 0.05 * Math.Sqrt((ux * ux + uy * uy) * (vx * vx + vy * vy)); });
            }));
            // hai đầu phun hướng lên, hướng xuống đặt trùng tâm là một chỗ
            Func<NetKl, HashSet<DiemKl>, bool> haiCho = (n, s) => { List<DiemKl> c = s.Where(k => !daCo.Contains(k) || noiDuoi(n, k)).ToList(); return c.Any(k => !MotCho(k.X, k.Y, c[0].X, c[0].Y)); };
            foreach (var g in nhom.Select(x => new { Ten = x.Key, Net = x.Value, Tren = DauTrenNet(x.Value, dau) }).Select(x => new { x.Ten, x.Net, x.Tren, Goc = x.Tren.Where(t => haiCho(t.Key, t.Value)).Select(t => t.Key).ToList() }).Where(x => x.Goc.Count >= 3)
                .Select(x => new { x.Ten, x.Net, x.Tren, x.Goc, So = x.Goc.SelectMany(n => x.Tren[n]).Distinct().Count(), Dai = x.Goc.Sum(n => n.Dai) }).OrderByDescending(x => x.So).ThenBy(x => x.Dai).ToList())
            {
                List<NetKl> ong = g.Goc.Where(n => haiCho(n, g.Tren[n])).ToList();
                if (ong.Count < 3) { if (chiTiet != null) chiTiet[g.Ten] = new TheoDauKl { SoDau = g.So, DaCoOng = g.Dai }; continue; }
                HashSet<NetKl> da = new HashSet<NetKl>(ong);
                Func<NetKl, bool> coDau = n => { HashSet<DiemKl> s; return g.Tren.TryGetValue(n, out s) && s.Any(k => !daCo.Contains(k) || noiDuoi(n, k)); };
                var mut = g.Net.SelectMany(n => Mut(n).Select(a => new { N = n, X = a[0], Y = a[1], D = a })).ToLookup(m => O1(m.X, m.Y));
                Dictionary<double[], NetKl> cua = new Dictionary<double[], NetKl>(); foreach (NetKl n in mut.SelectMany(m => m).Select(m => m.N).Distinct()) foreach (double[] d in Doan(n)) cua[d] = n;
                LuoiKl luoi = new LuoiKl(cua.Keys.ToList(), d => 0.02);
                // gọi lam(nét khác, x, y, lệch) ở mỗi chỗ đầu nét này chạm nét kia, song song hoặc vuông góc
                Action<NetKl, Action<NetKl, double, double, double>> quet = (n, lam) =>
                {
                    foreach (double[] d in Doan(n)) foreach (var m in Quanh(mut, d)) { double c = Cach(m.X, m.Y, d); if (c <= 0.02 && m.N != n && Thuoc(d, m.D)) lam(m.N, m.X, m.Y, c); }
                    foreach (double[] a in Mut(n)) foreach (double[] d in luoi.Tai(a[0], a[1])) { double c = Cach(a[0], a[1], d); if (c <= 0.02 && cua[d] != n && Thuoc(d, a)) lam(cua[d], a[0], a[1], c); }
                };
                Dictionary<NetKl, List<double[]>> cham = new Dictionary<NetKl, List<double[]>>(); // nét chưa nhận → {x, y, số thứ tự ống, lệch} các chỗ chạm ống đã nhận
                for (int i = 0; i < ong.Count; i++)
                    quet(ong[i], (n, x, y, lech) =>
                    {
                        if (da.Contains(n)) return;
                        List<double[]> l; if (!cham.TryGetValue(n, out l)) cham[n] = l = new List<double[]>();
                        if (coDau(n) || l.Any(c => c[2] != i && !MotCho(c[0], c[1], x, y))) { da.Add(n); ong.Add(n); } else l.Add(new[] { x, y, i, lech });
                    });
                List<NetKl> motDau = NhanChum(ong, da, cham, quet, ong.Where(coDau).Sum(n => n.Dai)), mang = ong.Where(coDau).ToList(); List<DiemKl> tren = mang.SelectMany(n => g.Tren[n]).Distinct().ToList();
                if (chiTiet != null) chiTiet[g.Ten] = new TheoDauKl { SoDau = tren.Count, CoDau = mang.Sum(n => n.Dai), Theo = ong.Sum(n => n.Dai) - mang.Sum(n => n.Dai), MotDau = motDau };
                daCo.UnionWith(tren);
                foreach (double[] a in ong.SelectMany(n => Mut(n))) { List<double[]> o; if (!dauOng.TryGetValue(O1(a[0], a[1]), out o)) dauOng[O1(a[0], a[1])] = o = new List<double[]>(); o.Add(a); }
                kq[g.Ten] = ong;
            }
            return kq;
        }

        /// Các nét chạm ống đã nhận (cham) mà chưa đủ chứng cứ: ống chính cụt, ống cấp, cũng có thể là tường. Xét từng chùm nét nối nhau. Chùm không khép kín mà chạm đúng tim ống ở hai chỗ, hoặc cả thảy không dài hơn phần có đầu phun (metDau): là ống.
        /// Chùm khác (tường thì khép kín thành ô): chỉ nhận đường đơn đi từ chỗ chạm đúng tim tới ngã ba đầu tiên, tức ống cấp dừng ở mép tường. Thêm vào ong, da; trả các nét còn lại của các chùm đó.
        static List<NetKl> NhanChum(List<NetKl> ong, HashSet<NetKl> da, Dictionary<NetKl, List<double[]>> cham, Action<NetKl, Action<NetKl, double, double, double>> quet, double metDau)
        {
            const double DUNG = 0.005; // m: ống bắt điểm thì đúng tim; đầu tường dừng gần ống thì lệch
            List<NetKl> con = new List<NetKl>(); HashSet<NetKl> xet = new HashSet<NetKl>();
            foreach (NetKl goc in cham.Keys.Where(n => !da.Contains(n)).ToList())
            {
                if (!xet.Add(goc)) continue;
                List<NetKl> chum = new List<NetKl> { goc }; int soCho = 0;
                Dictionary<long, List<double[]>> cho = new Dictionary<long, List<double[]>>(); HashSet<string> canh = new HashSet<string>(), cap = new HashSet<string>(); // cho: các chỗ nối trong chùm {x, y, số}; canh: nét – chỗ nối
                for (int i = 0; i < chum.Count; i++)
                {
                    NetKl a = chum[i];
                    quet(a, (b, x, y, lech) =>
                    {
                        if (da.Contains(b)) return;
                        if (xet.Add(b)) chum.Add(b);
                        if (!cap.Add(string.CompareOrdinal(a.Handle, b.Handle) < 0 ? a.Handle + "|" + b.Handle : b.Handle + "|" + a.Handle)) return; // hai nét đè lên nhau chạm ở hai đầu: một chỗ
                        double[] c = Enumerable.Range(0, 9).SelectMany(j => { List<double[]> o; return cho.TryGetValue(O1(x + j % 3 - 1, y + j / 3 - 1), out o) ? o : new List<double[]>(); }).FirstOrDefault(p => MotCho(p[0], p[1], x, y));
                        if (c == null) { c = new[] { x, y, soCho++ }; List<double[]> o; if (!cho.TryGetValue(O1(x, y), out o)) cho[O1(x, y)] = o = new List<double[]>(); o.Add(c); }
                        canh.Add(a.Handle + "|" + c[2]); canh.Add(b.Handle + "|" + c[2]);
                    });
                }
                var dung = chum.Where(cham.ContainsKey).SelectMany(n => cham[n].Where(c => c[3] <= DUNG).Select(c => new { N = n, X = c[0], Y = c[1] })).ToList();
                double dai = chum.Sum(n => n.Dai); bool haiDau = dung.Any(c => !MotCho(c.X, c.Y, dung[0].X, dung[0].Y));
                if (canh.Count <= Math.Max(0, chum.Count + soCho - 1) && (haiDau || dai <= metDau + 0.01))
                {
                    if (!haiDau) metDau -= dai;
                    da.UnionWith(chum); ong.AddRange(chum); continue;
                }
                foreach (var c in dung)
                {
                    NetKl n = c.N; double x = c.X, y = c.Y;
                    for (bool dau = true; !da.Contains(n); dau = false)
                    {
                        List<double[]> m = Mut(n); int e = m.FindIndex(a => MotCho(a[0], a[1], x, y)); if (e < 0) break; // ống đã nhận chạm giữa thân nét này
                        double[] kia = m[1 - e]; List<NetKl> ke = new List<NetKl>(), taiGoc = new List<NetKl>();
                        quet(n, (b, u, v, lech) => { if (MotCho(u, v, kia[0], kia[1]) && !ke.Contains(b)) ke.Add(b); if (MotCho(u, v, x, y) && !da.Contains(b)) taiGoc.Add(b); });
                        if (dau && taiGoc.Count > 0) break; // góc tường nằm trên ống
                        da.Add(n); ong.Add(n);
                        if (ke.Count != 1 || !Mut(ke[0]).Any(a => MotCho(a[0], a[1], kia[0], kia[1]))) break;
                        n = ke[0]; x = kia[0]; y = kia[1];
                    }
                }
                con.AddRange(chum.Where(n => !da.Contains(n)));
            }
            return con;
        }

        /// Trong phần của nhóm mà OngTheoDau chưa nhận (con): nét có chữ cỡ ống (chuCo) đặt dọc thân và từ hai đầu ống đã biết (ong) đấu vào là ống chính, các nhánh vẽ ở layer khác. Mỗi chữ là của nét song song gần nó nhất, kể cả ống đã biết, cách tâm chữ tối đa hai lần cao chữ.
        /// Đường dẫn, gạch chân của chữ ngắn dưới ba lần bề dài chữ; đường kẻ của bảng chú giải cỡ ống thì không có đầu ống nào đấu vào. Nét khép kín rộng từ 1 m thì phải có từ bốn đầu ống: vòng ống chính quanh dãy kệ có mười mấy nhánh, tường phòng chỉ vài ống dừng ở đó.
        public static List<NetKl> CoChuCo(List<NetKl> con, List<NetKl> ong, List<ChuKl> chuCo)
        {
            HashSet<NetKl> kq = new HashSet<NetKl>(), la = new HashSet<NetKl>(con);
            if (con.Count == 0 || chuCo.Count == 0) return kq.ToList();
            Dictionary<double[], NetKl> cua = new Dictionary<double[], NetKl>(); foreach (NetKl n in con.Concat(ong)) foreach (double[] d in Doan(n)) cua[d] = n;
            ILookup<long, double[]> dau = ong.SelectMany(n => Mut(n)).ToLookup(m => O1(m[0], m[1]));
            Func<NetKl, int> soDau = n => { List<double[]> c = new List<double[]>(); foreach (double[] d in Doan(n)) foreach (double[] m in Quanh(dau, d)) if (Cach(m[0], m[1], d) <= 0.02 && Thuoc(d, m) && !c.Any(k => MotCho(m[0], m[1], k[0], k[1]))) c.Add(m); return c.Count; };
            Func<NetKl, bool> vong = n => { double[] x = n.P.Where((v, i) => i % 2 == 0).ToArray(), y = n.P.Where((v, i) => i % 2 == 1).ToArray(); return Math.Min(x.Max() - x.Min(), y.Max() - y.Min()) >= 1 && soDau(n) >= 4; };
            double xa = 2 * chuCo.Max(c => Cao(c)); LuoiKl luoi = new LuoiKl(cua.Keys.ToList(), d => xa);
            foreach (ChuKl c in chuCo)
            {
                int t = c.W >= c.H ? 0 : 1; double tam = t == 0 ? c.X : c.Y; // chữ nằm ngang xét nét ngang, chữ dựng đứng xét nét đứng
                double[] gan = luoi.Tai(c.X, c.Y).Where(d => Math.Abs(d[3 - t] - d[1 - t]) <= 0.05 * Math.Abs(d[2 + t] - d[t]) && tam >= Math.Min(d[t], d[2 + t]) && tam <= Math.Max(d[t], d[2 + t]) && Cach(c.X, c.Y, d) <= 2 * Cao(c)).OrderBy(d => Cach(c.X, c.Y, d)).FirstOrDefault();
                if (gan == null || !la.Contains(cua[gan]) || Math.Abs(gan[2 + t] - gan[t]) < 3 * Math.Max(c.W, c.H)) continue;
                if (Mut(cua[gan]).Count > 0 ? soDau(cua[gan]) >= 2 : vong(cua[gan])) kq.Add(cua[gan]);
            }
            return kq.ToList();
        }
        /// Hai đoạn song song hoặc vuông góc, sai không quá 3°.
        static bool Thuoc(double[] a, double[] b)
        {
            double ax = a[2] - a[0], ay = a[3] - a[1], bx = b[2] - b[0], by = b[3] - b[1], l = Math.Sqrt((ax * ax + ay * ay) * (bx * bx + by * by));
            return l > 1e-9 && Math.Min(Math.Abs(ax * bx + ay * by), Math.Abs(ax * by - ay * bx)) <= 0.05 * l;
        }

        class NetThang { public NetKl N; public double Dau, Cuoi, D, L; }

        /// Dải nét mẫu layer: từ năm nét thẳng song song, mỗi nét một layer. Hai kiểu: (a) ngắn dài gần bằng nhau, thẳng đầu, cách đều;
        /// (b) bộ layer mẫu người dùng dán trong model: nét dài 130–950 m xếp chồng, dài KHÔNG bằng nhau, cách KHÔNG đều nhưng nét ngắn nằm lọt trong tầm nét dài kề bên.
        public static HashSet<string> NetMauLayer(List<NetKl> net)
        {
            HashSet<string> kq = new HashSet<string>();
            foreach (IGrouping<int, NetThang> huong in net.Select(Thang).Where(t => t != null).GroupBy(t => Huong(t.N)))
            {
                List<NetThang> ds = huong.OrderBy(t => t.Dau).ToList();
                for (int i = 0; i < ds.Count; i++)
                {
                    List<NetThang> nhom = new List<NetThang>();
                    for (int j = i; j < ds.Count && ds[j].Dau - ds[i].Dau <= 0.02 * ds[i].L; j++) if (Math.Abs(ds[j].L - ds[i].L) <= 0.02 * ds[i].L) nhom.Add(ds[j]);
                    if (nhom.Count >= 5) CachDeu(nhom.OrderBy(t => t.D).ToList(), kq);
                }
                NetDai(ds.Where(t => t.L >= 50).OrderBy(t => t.D).ToList(), kq);
            }
            return kq;
        }

        static void CachDeu(List<NetThang> ds, HashSet<string> kq)
        {
            for (int i = 0; i + 4 < ds.Count; i++)
            {
                double b = ds[i + 1].D - ds[i].D; int j = i + 1;
                if (b < 1e-4) continue;
                HashSet<string> lop = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ds[i].N.Lop };
                while (j < ds.Count && Math.Abs(ds[j].D - ds[j - 1].D - b) <= 0.05 * b && lop.Add(ds[j].N.Lop)) j++;
                if (j - i >= 5) for (int k = i; k < j; k++) kq.Add(ds[k].N.Handle);
            }
        }

        static void NetDai(List<NetThang> ds, HashSet<string> kq)
        {
            HashSet<NetThang> da = new HashSet<NetThang>();
            foreach (NetThang goc in ds)
            {
                if (da.Contains(goc)) continue;
                List<NetThang> dai = new List<NetThang> { goc }; HashSet<string> lop = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { goc.N.Lop };
                foreach (NetThang t in ds)
                {
                    NetThang cuoi = dai[dai.Count - 1];
                    if (t.D > cuoi.D && t.D - cuoi.D <= 0.35 * Math.Max(t.L, cuoi.L) && Lot(t, cuoi) && lop.Add(t.N.Lop)) dai.Add(t);
                }
                // mạng thật cũng có thể có năm tuyến thẳng song song trong một nhà xưởng; dải mẫu thì dài tới vài trăm mét
                if (dai.Count < 5 || dai.OrderBy(t => t.L).ElementAt(dai.Count / 2).L < 200) continue;
                // nét ống gió của bộ mẫu nằm cách xa hơn; nét xa mà ngắn dưới 200 m thì có thể là ống thật, để lại
                double l = dai.Max(t => t.L);
                foreach (NetThang t in ds)
                    if (t.L >= 200 && !lop.Contains(t.N.Lop) && dai.Any(a => Lot(t, a)) && t.D >= dai[0].D - l && t.D <= dai[dai.Count - 1].D + l) dai.Add(t);
                foreach (NetThang t in dai) { da.Add(t); kq.Add(t.N.Handle); }
            }
        }

        // nét ngắn hơn nằm lọt ít nhất 80 % trong tầm của nét kia
        static bool Lot(NetThang a, NetThang b) { return Math.Min(a.Cuoi, b.Cuoi) - Math.Max(a.Dau, b.Dau) >= 0.8 * Math.Min(a.L, b.L); }

        /// Nét ống đếm thừa. trung: trùng khít một nét cùng mã (chưa rõ mã thì cùng layer). roi: mảnh chép ra chỗ khác, từ tám mảnh cùng một khoảng dời: bản gốc nối với ống khác còn bản chép thì hai đầu hở cả
        /// (một bản vẽ thật có bản nháp như vậy cạnh mặt bằng, đếm gấp đôi). Tầng điển hình chép đủ cả mạng thì các nét vẫn nối nhau nên không đụng tới.
        public static void NetLap(List<NetKl> ong, HashSet<string> trung, HashSet<string> roi)
        {
            HashSet<string> da = new HashSet<string>(); List<NetKl> ds = new List<NetKl>();
            foreach (NetKl n in ong.Where(n => n.P.Length >= 4))
            {
                string[] p = Enumerable.Range(0, n.P.Length / 2).Select(i => Math.Round(n.P[2 * i], 3) + ";" + Math.Round(n.P[2 * i + 1], 3)).ToArray();
                if (string.CompareOrdinal(p[0], p[p.Length - 1]) > 0) Array.Reverse(p);
                if (da.Add((n.Ma == "" ? n.Lop : n.Ma) + "|" + Math.Round(n.Dai, 3) + "|" + string.Join(" ", p))) ds.Add(n); else trung.Add(n.Handle);
            }
            const double CHAM = 0.05; // m, hai đầu ống cách nhau chừng này coi là nối
            List<double[]> doan = ds.SelectMany((n, i) => Doan(n).Select(d => new[] { d[0], d[1], d[2], d[3], i })).ToList();
            LuoiKl luoi = new LuoiKl(doan, d => CHAM);
            Func<NetKl, int, bool> noi = (n, i) => new[] { 0, n.P.Length - 2 }.Any(k => luoi.Tai(n.P[k], n.P[k + 1]).Any(d => (int)d[4] != i && Cach(n.P[k], n.P[k + 1], d) <= CHAM));
            foreach (var nhom in ds.Select((n, i) => new { N = n, I = i }).GroupBy(x => x.N.Lop + "|" + x.N.P.Length + "|" + string.Join(" ", x.N.P.Select((v, k) => Math.Round(v - x.N.P[k % 2], 2) + 0.0))).Where(g => g.Count() >= 16))
            {
                List<NetKl> ho = new List<NetKl>(), dinh = new List<NetKl>();
                foreach (var x in nhom) (noi(x.N, x.I) ? dinh : ho).Add(x.N);
                if (ho.Count < 8 || dinh.Count < 8) continue;
                List<int> tot = TrungCho(ho.Select(n => new[] { n.P[0], n.P[1] }).ToList(), dinh.Select(n => new[] { n.P[0], n.P[1] }).ToList());
                if (tot.Count >= 8 && tot.Count >= 0.8 * ho.Count) foreach (int i in tot) roi.Add(ho[i].Handle);
            }
        }

        const int TU_SO_DAU = 8; const double TY_LE_TREN_ONG = 0.7, CO_DAU_MIN = 0.15, CO_DAU_MAX = 1.5, CACH_DAU_MAX = 5; // cỡ, khoảng cách bằng mét: quy ước nhận dạng của máy, không phải trị số quy chuẩn. Chấm tròn 70–94 mm trên ống ở một bản vẽ thật là chỗ ống lên xuống
        /// Đầu phun nhận theo chỗ nằm. kh: ký hiệu tròn, không chữ, chưa biết mã (người gọi lọc); Ten = tên nhóm. Nhóm từ tám cái, từ 70 % có tâm nằm trên nét ống (không quá nửa cỡ ký hiệu, tối đa 0,3 m)
        /// và cái này cách cái kia không quá 5 m: van, đồng hồ, trục đứng cũng nằm trên ống nhưng mỗi tầng một cái, ở xa nhau. Số thứ tự: vòng tròn có chữ ở giữa thì bỏ cả nhóm.
        /// Trả Handle mọi cái của nhóm được nhận; hai cái trùng tâm (vòng tròn đồng tâm, bản copy đè) chỉ trả một.
        public static HashSet<string> DauTrenOng(List<DiemKl> kh, List<NetKl> ong, List<ChuKl> chu)
        {
            HashSet<string> kq = new HashSet<string>(), daCo = new HashSet<string>();
            List<double[]> doan = ong.SelectMany(n => Doan(n)).ToList();
            if (doan.Count == 0) return kq;
            foreach (IGrouping<string, DiemKl> g in kh.GroupBy(k => k.Ten, StringComparer.OrdinalIgnoreCase))
            {
                List<DiemKl> ds = g.GroupBy(Tam).Select(x => x.First()).ToList();
                if (ds.Count < TU_SO_DAU) continue;
                double co = Giua(ds.Select(k => Math.Max(k.W, k.H)));
                if (co < CO_DAU_MIN || co > CO_DAU_MAX) continue;
                if (ds.Count(k => TrenDoan(k, doan)) < TY_LE_TREN_ONG * ds.Count) continue;
                if (Giua(ds.Take(300).Select(k => ds.Min(a => a == k ? double.MaxValue : Math.Sqrt((a.X - k.X) * (a.X - k.X) + (a.Y - k.Y) * (a.Y - k.Y))))) > CACH_DAU_MAX) continue;
                if (ds.Count(k => chu.Any(c => Math.Abs(c.X - k.X) <= k.W / 2 && Math.Abs(c.Y - k.Y) <= k.H / 2)) > 0.3 * ds.Count) continue;
                foreach (DiemKl k in ds) if (daCo.Add(Tam(k))) kq.Add(k.Handle);
            }
            return kq;
        }
        static string Tam(DiemKl k) { return Math.Round(k.X, 2) + "|" + Math.Round(k.Y, 2); }
        static double Giua(IEnumerable<double> x) { List<double> t = x.OrderBy(v => v).ToList(); return t[t.Count / 2]; }

        /// Hai đoạn song song, sai không quá 6°.
        internal static bool SongSong(double[] a, double[] b)
        {
            double ax = a[2] - a[0], ay = a[3] - a[1], bx = b[2] - b[0], by = b[3] - b[1];
            return Math.Abs(ax * by - ay * bx) <= 0.1 * Math.Sqrt((ax * ax + ay * ay) * (bx * bx + by * by));
        }

        static IEnumerable<double[]> Doan(NetKl n) { for (int i = 0; i + 3 < n.P.Length; i += 2) yield return new[] { n.P[i], n.P[i + 1], n.P[i + 2], n.P[i + 3] }; }
        internal static double Cach(double x, double y, double[] t)
        {
            double dx = t[2] - t[0], dy = t[3] - t[1], l = dx * dx + dy * dy, s = l < 1e-12 ? 0 : Math.Max(0, Math.Min(1, ((x - t[0]) * dx + (y - t[1]) * dy) / l));
            return Math.Sqrt(Math.Pow(x - t[0] - s * dx, 2) + Math.Pow(y - t[1] - s * dy, 2));
        }

        /// Lưới ô 1 m để hỏi đoạn nào ở gần một điểm mà không quét cả danh sách. tam: mỗi đoạn nới ra bấy nhiêu mét.
        internal class LuoiKl
        {
            readonly Dictionary<long, List<double[]>> o = new Dictionary<long, List<double[]>>(); static readonly List<double[]> RONG = new List<double[]>();
            static long Khoa(double x, double y) { return ((long)x << 32) ^ (uint)(int)y; }
            public LuoiKl(List<double[]> doan, Func<double[], double> tam)
            {
                foreach (double[] d in doan)
                {
                    double r = tam(d), dx = d[2] - d[0], dy = d[3] - d[1]; int n = 1 + (int)Math.Max(Math.Abs(dx), Math.Abs(dy)); // chia đoạn theo ô: đoạn chéo dài không chiếm cả hình vuông
                    for (int k = 0; k < n; k++)
                    {
                        double x0 = d[0] + dx * k / n, x1 = d[0] + dx * (k + 1) / n, y0 = d[1] + dy * k / n, y1 = d[1] + dy * (k + 1) / n;
                        for (double x = Math.Floor(Math.Min(x0, x1) - r); x <= Math.Max(x0, x1) + r; x++)
                            for (double y = Math.Floor(Math.Min(y0, y1) - r); y <= Math.Max(y0, y1) + r; y++)
                            {
                                List<double[]> l; long h = Khoa(x, y); if (!o.TryGetValue(h, out l)) o[h] = l = new List<double[]>();
                                if (l.Count == 0 || l[l.Count - 1] != d) l.Add(d);
                            }
                    }
                }
            }
            public List<double[]> Tai(double x, double y) { List<double[]> l; return o.TryGetValue(Khoa(Math.Floor(x), Math.Floor(y)), out l) ? l : RONG; }
        }

        static int Huong(NetKl n)
        {
            double g = Math.Atan2(n.P[n.P.Length - 1] - n.P[1], n.P[n.P.Length - 2] - n.P[0]) * 180 / Math.PI;
            return ((int)Math.Round(g) + 360) % 180;
        }

        static NetThang Thang(NetKl n)
        {
            if (n.P.Length < 4) return null;
            double dx = n.P[n.P.Length - 2] - n.P[0], dy = n.P[n.P.Length - 1] - n.P[1], l = Math.Sqrt(dx * dx + dy * dy);
            if (l < 1e-6 || Math.Max(n.Dai, l) > 1.001 * l) return null;
            double g = Huong(n) * Math.PI / 180, c = Math.Cos(g), s = Math.Sin(g), a = n.P[0] * c + n.P[1] * s, b = a + dx * c + dy * s;
            return new NetThang { N = n, L = l, Dau = Math.Min(a, b), Cuoi = Math.Max(a, b), D = (n.P[1] + dy / 2) * c - (n.P[0] + dx / 2) * s };
        }
    }
}
