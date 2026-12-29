// Cụm vế thang có dấu (mốc gop30, 29/12/2026). Trường học có vế rộng 2,5–4 m; dãy nét cách đều cỡ đó cũng là ghế băng, kho kệ, gạch lát (bẫy 108), nên vế rộng chỉ là thang khi cụm vế kề
// nhau có ít nhất một dấu mà chỉ thang mới có: đầu mũi tên thật ở cuối đường đi bậc (CoMuiTen), hoặc ký hiệu cắt hai đường chéo gãy khúc (CoNetCat). Thiếu dấu thì GIỮ vùng, ghi dấu soát.
// Cụm có dấu: khoét trọn các vế lẫn giếng giữa hai vế (KhoetCum, gọi ở luật L7 trong Rai.cs), tay vịn và nét cắt của cụm thôi làm vách (NetCuaCum, gọi ở ThemTuong2Net trong KhoiCung.cs).
// Danh sách riêng, không bỏ vào ThangBo (bẫy 110). Cụm toàn vế hẹp, giếng tới 0,3 m vẫn đi đường cũ.
using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.Geometry;

namespace TKPCCC
{
    public partial class Lenh
    {
        const double VE_RONG_M = 2.5, VE_RONG_MAX_M = 4, GIENG_CU_M = 0.3, GIENG_MAX_M = 0.8;

        /// Vế thang đọc từ nét bậc (ThangRoi). U phương nét bậc, N hướng đi; U0..U1 bề ngang, N0..N1 từ bậc đầu tới bậc cuối (đơn vị bản vẽ); Vt vị trí từng bậc theo N (mét, còn nét trùng).
        class VeBac
        {
            public Point2d[] Hop;
            public Vector2d U, N;
            public double U0, U1, N0, N1;
            public List<double> Vt;
            public bool Rong, Dau, Vach; // Dau: chính vế này có mũi tên hay ký hiệu cắt; Vach: nét dọc trong khe với vế đứng trước còn chạy tiếp quá đầu vế (tường, không phải tay vịn)
            public double Buoc { get { List<double> b = BuocBac(Vt); return b.Count == 0 ? 0 : b.Average(); } }
        }

        /// Các vế kề nhau đã có dấu thang: xếp theo U, cùng hệ U, N.
        class CumBac { public List<VeBac> Ve; public bool Rong; }

        static double TrenTruc(Point2d p, Vector2d v) { return p.X * v.X + p.Y * v.Y; }

        static List<double> BuocBac(List<double> vt) { return Enumerable.Range(1, vt.Count - 1).Select(i => vt[i] - vt[i - 1]).Where(b => b >= 0.01).ToList(); }

        /// Dáng bậc của vế rộng: 6–18 bậc sâu 0,24–0,33 m, lệch nhau ≤ 10 mm (ghế băng, khán đài sâu từ 370), trong lòng không có mạch gạch: từ 2 nét vuông góc với bậc chạy suốt ≥ 80 %
        /// cách đều 0,2–1,3 m kể cả tới mép, hoặc nét ngắn nối đúng hai bậc kề ở từ 2 chỗ (gạch lát so le).
        static bool LaVeRong(List<Point2d[]> s, VeBac v, double k)
        {
            List<double> buoc = BuocBac(v.Vt);
            if (buoc.Count < 5 || buoc.Count > 17 || buoc.Min() < 0.24 || buoc.Max() > 0.33 || buoc.Max() - buoc.Min() > 0.01) return false;
            double u0 = v.U0 * k, u1 = v.U1 * k, n0 = v.N0 * k, n1 = v.N1 * k;
            List<double> suot = new List<double>(), ngan = new List<double>();
            foreach (Point2d[] q in s)
            {
                double u = TrenTruc(q[0], v.U) * k, a = TrenTruc(q[0], v.N) * k, b = TrenTruc(q[1], v.N) * k;
                if (u < u0 + 0.05 || u > u1 - 0.05 || Math.Abs((q[1] - q[0]).DotProduct(v.U)) > 0.02 * q[0].GetDistanceTo(q[1])) continue;
                if (Math.Min(n1, Math.Max(a, b)) - Math.Max(n0, Math.Min(a, b)) >= 0.8 * (n1 - n0)) suot.Add(u);
                else if (Math.Abs(Math.Abs(a - b) - buoc[0]) <= 0.03 && v.Vt.Any(t => Math.Abs(t - a) <= 0.015) && v.Vt.Any(t => Math.Abs(t - b) <= 0.015)) ngan.Add(u);
            }
            if (ngan.Count > 1 && ngan.Max() - ngan.Min() > 0.05) return false;
            suot.Sort();
            for (int i = suot.Count - 1; i > 0; i--) if (suot[i] - suot[i - 1] < 0.01) suot.RemoveAt(i);
            if (suot.Count < 2) return true;
            suot.Insert(0, u0); suot.Add(u1);
            for (int i = 2; i < suot.Count; i++) { double a = suot[i] - suot[i - 1], b = suot[i - 1] - suot[i - 2]; if (a >= 0.2 && a <= 1.3 && Math.Abs(a - b) <= 0.03) return false; }
            return true;
        }

        /// Phần (0–1) của khoảng a..b được các khoảng ds phủ.
        static double PhuKhoang(IEnumerable<double[]> ds, double a, double b)
        {
            double phu = 0, toi = a;
            foreach (double[] x in ds.OrderBy(x => x[0]))
            {
                double x0 = Math.Max(toi, x[0]), x1 = Math.Min(b, x[1]);
                if (x1 > x0) { phu += x1 - x0; toi = x1; }
            }
            return phu / (b - a);
        }

        /// Đầu mũi tên thật: hai cạnh 0,1–0,7 m chung đỉnh (≤ 30 mm), xoè hai phía hướng đi 15–75°, gần đối xứng (góc lệch ≤ 12°, dài ≥ 0,8 lần), đỉnh chỉ ra đầu vế (cách bậc đầu hay
        /// cuối ≤ 0,6 m, cách hai mép ≥ 0,15 m), và có đường đi dọc vế qua đỉnh (≤ 30 mm), ghép từ nhiều khúc thẳng hàng, phủ ≥ 70 % vế. Nét dọc trơn không bao giờ là dấu: mạch gạch, ray kệ cũng vậy.
        static bool CoMuiTen(VeBac v, List<Point2d[]> net, double k)
        {
            foreach (int dau in new[] { 1, -1 }) // 1: mũi tên ở đầu N0, cạnh xoè về phía +N
            {
                List<Tuple<Point2d, bool, double, double>> canh = new List<Tuple<Point2d, bool, double, double>>(); // đỉnh, xoè về +U, góc với hướng đi, dài
                foreach (Point2d[] q in net)
                {
                    double L = q[0].GetDistanceTo(q[1]);
                    if (L * k < 0.1 || L * k > 0.7) continue;
                    for (int i = 0; i < 2; i++)
                    {
                        Vector2d d = q[1 - i] - q[i];
                        double dn = dau * d.DotProduct(v.N), du = d.DotProduct(v.U), tu = TrenTruc(q[i], v.U), goc = Math.Atan2(Math.Abs(du), dn) * 180 / Math.PI;
                        if (goc < 15 || goc > 75 || tu < v.U0 + 0.15 / k || tu > v.U1 - 0.15 / k || Math.Abs(TrenTruc(q[i], v.N) - (dau > 0 ? v.N0 : v.N1)) > 0.6 / k) continue;
                        canh.Add(Tuple.Create(q[i], du > 0, goc, L));
                    }
                }
                foreach (Tuple<Point2d, bool, double, double> a in canh.Where(c => c.Item2))
                    foreach (Tuple<Point2d, bool, double, double> b in canh.Where(c => !c.Item2 && c.Item1.GetDistanceTo(a.Item1) <= 0.03 / k))
                    {
                        if (Math.Abs(a.Item3 - b.Item3) > 12 || Math.Min(a.Item4, b.Item4) < 0.8 * Math.Max(a.Item4, b.Item4)) continue;
                        double u = (TrenTruc(a.Item1, v.U) + TrenTruc(b.Item1, v.U)) / 2;
                        if (PhuKhoang(net.Where(q => Math.Abs((q[1] - q[0]).DotProduct(v.U)) <= 0.02 * q[0].GetDistanceTo(q[1]) && q.All(p => Math.Abs(TrenTruc(p, v.U) - u) <= 0.03 / k))
                            .Select(q => new[] { Math.Min(TrenTruc(q[0], v.N), TrenTruc(q[1], v.N)), Math.Max(TrenTruc(q[0], v.N), TrenTruc(q[1], v.N)) }), v.N0, v.N1) >= 0.7) return true;
                    }
            }
            return false;
        }

        /// Ký hiệu cắt thang: ĐÚNG hai đường chéo bậc 8–75°, song song, cách nhau 30–300 mm, mỗi đường phủ ≥ 70 % bề ngang vế, lố ra ≤ 0,5 m và gãy khúc: hai khúc thẳng hàng (≤ 3°, ≤ 40 mm)
        /// hở ≤ 0,5 m, đầu trong của cả hai khúc có nét gãy 0,03–0,6 m. Từ ba đường là hatch; giằng kệ, cánh cửa mở không gãy khúc.
        static bool CoNetCat(VeBac v, List<Point2d[]> net, double k)
        {
            double lo = 0.5 / k, cos3 = Math.Cos(3 * Math.PI / 180);
            Func<Point2d, double, bool> trong = (p, le) => { double a = TrenTruc(p, v.U), b = TrenTruc(p, v.N); return a >= v.U0 - le && a <= v.U1 + le && b >= v.N0 - le && b <= v.N1 + le; };
            List<Point2d[]> cheo = net.Where(q =>
            {
                double L = q[0].GetDistanceTo(q[1]), sn = Math.Abs((q[1] - q[0]).DotProduct(v.N)) / L;
                return L * k >= 0.3 && sn > 0.139 && sn < 0.966 && trong(q[0] + (q[1] - q[0]) * 0.5, 0) && q.All(p => trong(p, lo));
            }).OrderByDescending(q => q[0].GetDistanceTo(q[1])).ToList();
            List<KeyValuePair<Point2d[], bool>> duong = new List<KeyValuePair<Point2d[], bool>>(); // khúc dài nhất của đường đủ phủ -> có gãy khúc
            while (cheo.Count > 0)
            {
                Point2d g = cheo[0][0];
                Vector2d d = (cheo[0][1] - g).GetNormal(), nd = d.GetPerpendicularVector();
                List<Point2d[]> hang = cheo.Where(q => Math.Abs((q[1] - q[0]).GetNormal().DotProduct(d)) >= cos3 && q.All(p => Math.Abs((p - g).DotProduct(nd)) <= 0.04 / k)).ToList();
                cheo = cheo.Except(hang).ToList();
                if (PhuKhoang(hang.Select(q => new[] { Math.Min(TrenTruc(q[0], v.U), TrenTruc(q[1], v.U)), Math.Max(TrenTruc(q[0], v.U), TrenTruc(q[1], v.U)) }), v.U0, v.U1) < 0.7) continue;
                List<Point2d[]> xep = hang.Select(q => (q[1] - q[0]).DotProduct(d) > 0 ? q : new[] { q[1], q[0] }).OrderBy(q => (q[0] - g).DotProduct(d)).ToList();
                Func<Point2d, bool> gay = p => net.Any(q => q.Any(z => z.GetDistanceTo(p) <= 0.005 / k) && q[0].GetDistanceTo(q[1]) * k >= 0.03 && q[0].GetDistanceTo(q[1]) * k <= 0.6
                    && Math.Abs((q[1] - q[0]).GetNormal().DotProduct(d)) < 0.966);
                duong.Add(new KeyValuePair<Point2d[], bool>(hang[0], Enumerable.Range(1, xep.Count - 1).Any(i =>
                {
                    double ho = (xep[i][0] - xep[i - 1][1]).DotProduct(d) * k;
                    return ho >= -0.1 && ho <= 0.5 && gay(xep[i - 1][1]) && gay(xep[i][0]);
                })));
            }
            for (int i = 0; i < duong.Count; i++)
            {
                Point2d[] a = duong[i].Key;
                Vector2d d = (a[1] - a[0]).GetNormal();
                List<KeyValuePair<Point2d[], bool>> cung = duong.Where(x => Math.Abs((x.Key[1] - x.Key[0]).GetNormal().DotProduct(d)) >= cos3).ToList();
                if (cung.Count != 2 || cung.Any(x => !x.Value)) continue;
                Point2d[] b = cung[0].Key == a ? cung[1].Key : cung[0].Key;
                double cach = Math.Abs((b[0] + (b[1] - b[0]) * 0.5 - a[0]).DotProduct(d.GetPerpendicularVector())) * k;
                if (cach >= 0.03 && cach <= 0.3) return true;
            }
            return false;
        }

        /// v viết lại trong hệ u, n (cùng phương, có thể ngược chiều).
        static VeBac DoiHe(VeBac v, Vector2d u, Vector2d n)
        {
            Point2d[] g = new[] { v.U0, v.U1 }.SelectMany(a => new[] { v.N0, v.N1 }.Select(b => Point2d.Origin + v.U * a + v.N * b)).ToArray();
            return new VeBac { Hop = v.Hop, U = u, N = n, Vt = v.Vt, Rong = v.Rong, U0 = g.Min(p => TrenTruc(p, u)), U1 = g.Max(p => TrenTruc(p, u)), N0 = g.Min(p => TrenTruc(p, n)), N1 = g.Max(p => TrenTruc(p, n)) };
        }

        /// Hai vế của một thang: song song (≤ 1°), khe -0,05..0,8 m, chồng ≥ 80 % vế ngắn, bước bậc bằng nhau (± 10 mm).
        static bool KeVe(VeBac a, VeBac b0, double k)
        {
            if (Math.Abs(a.U.DotProduct(b0.N)) > 0.0175 || Math.Abs(a.Buoc - b0.Buoc) > 0.01) return false;
            VeBac b = DoiHe(b0, a.U, a.N);
            double khe = (Math.Max(a.U0, b.U0) - Math.Min(a.U1, b.U1)) * k;
            return khe >= -0.05 && khe <= GIENG_MAX_M && Math.Min(a.N1, b.N1) - Math.Max(a.N0, b.N0) >= 0.8 * Math.Min(a.N1 - a.N0, b.N1 - b.N0);
        }

        /// Nét dọc trong khe giữa hai vế kề a, b (a bên trái) còn chạy tiếp quá đầu vế: các nét thẳng hàng (≤ 30 mm) phủ ≥ 50 % chiều dài vế và ≥ 0,3 m trong khoảng 0,3–1,5 m ngoài đầu đó.
        /// Tay vịn, mép giếng dừng ngay đầu vế. Trả {đầu N0, đầu N1}: có ở cả hai đầu là tường ngăn hai phòng, hai vế thuộc hai thang khác nhau (nhà liền kề, dãy kệ phòng bên).
        static bool[] NetQuaKhe(VeBac a, VeBac b, List<Point2d[]> net, double k)
        {
            double lo = 0.02 / k, u0 = Math.Min(a.U1, b.U0) - lo, u1 = Math.Max(a.U1, b.U0) + lo, n0 = Math.Min(a.N0, b.N0), n1 = Math.Max(a.N1, b.N1);
            List<double[]> doc = net.Where(q => Math.Abs((q[1] - q[0]).DotProduct(a.U)) <= 0.02 * q[0].GetDistanceTo(q[1])).Select(q => new[] { (TrenTruc(q[0], a.U) + TrenTruc(q[1], a.U)) / 2,
                Math.Min(TrenTruc(q[0], a.N), TrenTruc(q[1], a.N)), Math.Max(TrenTruc(q[0], a.N), TrenTruc(q[1], a.N)) }).Where(x => x[0] >= u0 && x[0] <= u1).ToList();
            bool[] kq = new bool[2];
            foreach (double[] x in doc.Where(x => x[1] < n1 && x[2] > n0))
            {
                List<double[]> hang = doc.Where(y => Math.Abs(y[0] - x[0]) <= 0.03 / k).Select(y => new[] { y[1], y[2] }).ToList();
                if (PhuKhoang(hang, n0, n1) < 0.5) continue;
                kq[0] |= PhuKhoang(hang, n0 - 1.5 / k, n0 - 0.3 / k) >= 0.25;
                kq[1] |= PhuKhoang(hang, n1 + 0.3 / k, n1 + 1.5 / k) >= 0.25;
            }
            return kq;
        }

        /// Giếng giữa hai vế rộng hơn đường cũ (L7) nhận được. ve xếp theo U0.
        static bool CoGiengRong(List<VeBac> ve, double k) { return Enumerable.Range(1, ve.Count - 1).Any(i => (ve[i].U0 - ve.Take(i).Max(v => v.U1)) * k > GIENG_CU_M); }

        /// Phần của cụm nằm trong một vùng (trong): vế sau tường thuộc vùng khác, không được tính bề rộng, giếng, dấu của nó cho vùng này (hai nhà liền kề: cộng thang nhà bên thì sảnh nhà này
        /// mất vùng). Null: phần đó không đủ điều kiện, xét theo đường cũ.
        static CumBac CumTrongVung(CumBac c, Func<VeBac, bool> trong, double k)
        {
            List<VeBac> ve = c.Ve.Where(trong).ToList();
            bool rong = ve.Any(v => v.Rong);
            return ve.Any(v => v.Dau) && (rong || CoGiengRong(ve, k)) ? new CumBac { Ve = ve, Rong = rong } : null;
        }

        /// Các cụm vế thang có dấu thật mà đường cũ (L7) không khoét đúng: có vế rộng trên 2,5 m, hoặc giếng giữa hai vế rộng trên 0,3 m. bac: nét tìm bậc; dau: mọi nét để tìm dấu (mũi tên,
        /// nét cắt hay nằm trên layer khác, vẽ nét khuất, polyline kín). nghi: dãy rộng không có dấu. k = mét / đơn vị bản vẽ.
        static List<CumBac> CumCoDau(List<Point2d[]> bac, List<Point2d[]> dau, double k, List<VeBac> nghi)
        {
            List<CumBac> kq = new List<CumBac>();
            List<VeBac> ve = new List<VeBac>();
            ThangRoi(bac, k, null, 6, null, null, null, VE_RONG_MAX_M, ve);
            ve.RemoveAll(v => v.Rong && !LaVeRong(bac, v, k));
            while (ve.Count > 0)
            {
                List<VeBac> c = new List<VeBac> { ve[0] };
                ve.RemoveAt(0);
                for (int i = 0; i < c.Count; i++)
                {
                    List<VeBac> ke = ve.Where(v => KeVe(c[i], v, k)).ToList();
                    ve.RemoveAll(ke.Contains);
                    c.AddRange(ke.Select(v => DoiHe(v, c[0].U, c[0].N)));
                }
                c = c.OrderBy(v => v.U0).ToList();
                double x0 = c.Min(v => v.Hop[0].X) - 1.6 / k, y0 = c.Min(v => v.Hop[0].Y) - 1.6 / k, x1 = c.Max(v => v.Hop[1].X) + 1.6 / k, y1 = c.Max(v => v.Hop[1].Y) + 1.6 / k;
                List<Point2d[]> gan = dau.Where(q => Math.Max(q[0].X, q[1].X) >= x0 && Math.Min(q[0].X, q[1].X) <= x1 && Math.Max(q[0].Y, q[1].Y) >= y0 && Math.Min(q[0].Y, q[1].Y) <= y1).ToList();
                List<List<VeBac>> tach = new List<List<VeBac>> { new List<VeBac> { c[0] } }; // tường ngăn hai phòng chạy giữa hai vế: tách cụm ở đó
                for (int i = 1; i < c.Count; i++)
                {
                    bool[] qua = NetQuaKhe(c[i - 1], c[i], gan, k);
                    c[i].Vach = qua[0] || qua[1];
                    if (qua[0] && qua[1]) tach.Add(new List<VeBac>());
                    tach[tach.Count - 1].Add(c[i]);
                }
                foreach (List<VeBac> t in tach.Where(t => t.Any(v => v.Rong) || CoGiengRong(t, k)))
                {
                    foreach (VeBac v in t) v.Dau = CoMuiTen(v, gan, k) || CoNetCat(v, gan, k);
                    if (t.Any(v => v.Dau)) kq.Add(new CumBac { Ve = t, Rong = t.Any(v => v.Rong) }); else nghi.AddRange(t.Where(v => v.Rong));
                }
            }
            return kq;
        }

        /// Nét thuộc cụm thang có dấu mà không phải vách: nét chéo trong vế (ký hiệu cắt), nét nằm trọn trong giếng giữa hai vế (tay vịn, lan can quanh giếng). Chỉ bỏ cặp mà CẢ HAI nét đều vậy:
        /// tường thật cạnh thang có mặt kia nằm ngoài cụm.
        static bool NetCuaCum(CumBac c, Point2d[] s, double k)
        {
            Vector2d u = c.Ve[0].U, n = c.Ve[0].N;
            double sn = Math.Abs((s[1] - s[0]).GetNormal().DotProduct(n)), ua = TrenTruc(s[0], u), ub = TrenTruc(s[1], u), na = TrenTruc(s[0], n), nb = TrenTruc(s[1], n);
            double u0 = Math.Min(ua, ub), u1 = Math.Max(ua, ub), n0 = Math.Min(na, nb), n1 = Math.Max(na, nb), lo = 0.5 / k, e = 0.02 / k, doc = 0.3 / k;
            for (int i = 0; i < c.Ve.Count; i++)
            {
                VeBac v = c.Ve[i];
                double ug = (ua + ub) / 2, ng = (na + nb) / 2;
                if (sn > 0.139 && sn < 0.99 && ug >= v.U0 && ug <= v.U1 && ng >= v.N0 && ng <= v.N1 && u0 >= v.U0 - lo && u1 <= v.U1 + lo && n0 >= v.N0 - lo && n1 <= v.N1 + lo) return true;
                if (i > 0 && !v.Vach && u0 >= c.Ve[i - 1].U1 - e && u1 <= v.U0 + e && n0 >= Math.Min(c.Ve[i - 1].N0, v.N0) - doc && n1 <= Math.Max(c.Ve[i - 1].N1, v.N1) + doc) return true;
            }
            return false;
        }

        /// Khoét cụm thang khỏi vùng z: trọn các vế, giếng giữa hai vế đi theo vế ngắn hơn (để hở giếng thì hành lang dính với phòng qua đó, bẫy 109); mép ngoài và hai đầu vế nắn ra cạnh vùng cách
        /// dưới 0,6 m: khe hẹp hơn thế người không đi lọt mà vẫn nối hai bên thang thành một vùng (trường học: khe 0,3 m giữa đầu vế và tường, 132,9 m²). Trả các phòng còn lại, xếp theo hang rồi diện tích, mảnh đầu luôn giữ. hang: 3 có tên, 2 có cửa hay miệng sang vùng khác, 1 có cửa mà bên kia không có vùng (WC, ngoài nhà), 0 không có gì.
        /// chieu: mảnh bỏ theo thang, không phải phòng (hang 0; cụm có vế rộng thì cả hang 1 khi mảnh đầu hơn hang và không nhỏ hơn nửa nó: chiếu nghỉ trường học có cửa WC hai bên) và là chiếu nghỉ (giáp đầu vế ≥ 80 % bề ngang của nó, sâu không quá 1,3 lần
        /// bề rộng MỘT vế) hoặc mẩu quá nhỏ để là phòng (dưới 4 m², rộng trung bình dưới 0,7 m). khoet: đường bao đã khoét. Null: thang nằm giữa phòng (thành lỗ) hoặc không trừ được.
        static List<List<Point2d>> KhoetCum(List<Point2d> z, CumBac c, double m, Func<List<Point2d>, int> hang, List<List<Point2d>> chieu, out List<Point2d> khoet)
        {
            Vector2d u = c.Ve[0].U, n = c.Ve[0].N;
            Func<List<Point2d>, List<Point2d>> vao = f => f.Select(p => new Point2d(TrenTruc(p, u), TrenTruc(p, n))).ToList();
            List<Point2d> zl = vao(z), bien = new List<Point2d>();
            List<double[]> o = c.Ve.Select(v => new[] { v.U0, v.U1, v.N0, v.N1 }).ToList();
            for (int i = 1; i < o.Count; i++)
                if (o[i][0] > o[i - 1][1] && o[i - 1][3] - o[i - 1][2] <= o[i][3] - o[i][2]) o[i - 1][1] = o[i][0]; else o[i][0] = o[i - 1][1];
            for (int i = 0; i < o.Count; i++)
            {
                Point2d[] h = NanHop(zl, new[] { new Point2d(o[i][0], o[i][2]), new Point2d(o[i][1], o[i][3]) }, 0.6 / m, 0.01 / m);
                o[i] = new[] { i == 0 ? h[0].X : o[i][0], i == o.Count - 1 ? h[1].X : o[i][1], h[0].Y, h[1].Y };
            }
            foreach (double[] x in o) { bien.Add(new Point2d(x[0], x[2])); bien.Add(new Point2d(x[1], x[2])); }
            foreach (double[] x in Enumerable.Reverse(o)) { bien.Add(new Point2d(x[1], x[3])); bien.Add(new Point2d(x[0], x[3])); }
            for (int i = bien.Count - 1; i > 0; i--) if (bien[i].GetDistanceTo(bien[i - 1]) <= 0.002 / m) bien.RemoveAt(i);
            khoet = BoThangHang(bien.Select(p => Point2d.Origin + u * p.X + n * p.Y).ToList(), 0.002 / m);
            HashSet<List<Point2d>> lo = new HashSet<List<Point2d>>();
            List<List<Point2d>> manh = TruVung(z, khoet, 0.002 / m, lo), kq = new List<List<Point2d>>();
            if (manh == null || lo.Count > 0) return null;
            double e = 0.005 / m, sau = 1.3 * c.Ve.Max(v => v.U1 - v.U0);
            Func<List<Point2d>, double> dt = g => Math.Abs(DienTichDaGiac(g)) * m * m;
            foreach (var x0 in manh.Where(g => dt(g) >= 0.3).Select(g => new { G = g, H = hang(g) }).OrderByDescending(x => x.H).ThenByDescending(x => dt(x.G)).ToList()) // dưới 0,3 m²: vụn sát mép thang
            {
                bool bo = false;
                List<Point2d> g = x0.G;
                if (kq.Count > 0 && x0.H < 3)
                {
                    List<Point2d> gl = vao(g);
                    double be = gl.Max(p => p.X) - gl.Min(p => p.X);
                    double giap = new[] { 2, 3 }.Max(dau => Enumerable.Range(0, gl.Count).Sum(j =>
                    {
                        Point2d p = gl[j], q = gl[(j + 1) % gl.Count];
                        return o.Where(x => Math.Abs(p.Y - x[dau]) <= e && Math.Abs(q.Y - x[dau]) <= e).Sum(x => Math.Max(0, Math.Min(x[1], Math.Max(p.X, q.X)) - Math.Max(x[0], Math.Min(p.X, q.X))));
                    }));
                    bool nghi = giap >= 0.8 * be && Math.Abs(DienTichDaGiac(g)) <= be * sau;
                    bo = nghi && c.Rong && x0.H == 1 && hang(kq[0]) > 1 && dt(g) < 2 * dt(kq[0]) || (nghi || dt(g) < 4 || 2 * dt(g) / (ChuVi(g) * m) < 0.7) && x0.H == 0;
                }
                (bo ? chieu : kq).Add(g);
            }
            return kq;
        }
    }
}
