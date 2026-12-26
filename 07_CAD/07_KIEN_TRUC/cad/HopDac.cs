// Hộp chữa cháy, hộp kỹ thuật (ô X), hộp gen nhỏ là TƯỜNG (người dùng 22/12: "tại vị trí đó bạn phải mặc định là như tường á, tường nối thẳng qua nhau
// luôn và bỏ trống vùng hộp chữa cháy đó"; luật 07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md). Nhận theo HÌNH, không theo chữ. Gọi trong DungNenKhoi.
using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.Geometry;

namespace TKPCCC
{
    public partial class Lenh
    {
        const double HOP_SAU_M = 0.65;    // lòng hẹp hơn 0,65 m: người không vào đứng được (hộp chữa cháy sâu 0,45–0,6 m; WC, buồng gen có người vào từ 0,8 m)
        const double HOP_RONG_M = 0.87;   // miệng hở (trừ cột), lòng kín dài nhất: hộp chữa cháy 0,5–0,8 m, hộp kỹ thuật 0,85 m; tủ âm, lối cửa thụt từ 0,9 m
        const double HOP_COT_M = 0.35;    // miệng hở được có thêm một cột đứng ở góc
        const double HOP_NHO_M = 0.35;    // lòng nông hơn: khe, khấc tường, hốc giữa hai trụ (hộp chữa cháy, hộp kỹ thuật từ 0,4 m)
        const double HOP_NGANG_M = 0.15;  // hộp, gờ nhô khỏi mặt tường rộng từ 0,15 m; mẩu 100 mm là đầu vách ngăn (ô WC trường học), vẫn bắc cầu (goTrong)
        const double HOP_THANH_M = 0.22;  // thành hộp dày nhất (tường đôi 220); bậc thang rộng từ 0,25 m

        /// Thêm mỗi hộp thành MỘT khối đặc phủ cả lòng lẫn thành. Hộp = hình chữ nhật lòng ≤ 0,65 x 0,87 m, thành nào cũng có bề dày (khối, hoặc hai nét cách
        /// 40–220 mm), ít nhất một thành là khối, và: (a) kín bốn phía (hộp kỹ thuật, gen); hoặc (b) hở một phía, hai mép miệng cùng dừng ở một mặt tường,
        /// mặt đó chạy tiếp ≥ 0,3 m ngoài thành ở ít nhất một bên, đáy không có cửa, lòng còn chỗ trống 0,35 x 0,35 m. Lớp ốp quanh cột, hốc cạnh cột, giữa hai cột, ghế bành, tủ lạnh kê giữa bàn bếp thiếu một dấu hiệu.
        /// shortcut: tủ âm trong phòng rộng ≤ 0,87 m, sâu ≤ 0,65 m có cùng hình nên cũng điền (mất ≤ 0,6 m²); chỉ phân biệt được khi biết miệng quay ra hành lang.
        static void HopDac(NenKhoi n)
        {
            double m = n.M, e = 0.005 / m;
            List<Point2d[]> ds = new List<Point2d[]>(), cot = new List<Point2d[]>(); // ds: cạnh tường, nét lẻ, nét viền của khối cột, cạnh cột
            foreach (KhoiRan k in n.Khoi) if (k.Loai == 1) foreach (List<Point2d> v in k.Vong) ThemCanh(ds, v);
            int nt = ds.Count;
            foreach (KhoiRan k in n.Khoi) if (k.Loai != 1) foreach (List<Point2d> v in k.Vong) ThemCanh(cot, v);
            if (nt + cot.Count == 0) return;
            // thành là cột thì chỉ tìm thành kia trong cạnh tường và nét lẻ: hốc giữa hai khối cột (hai tủ kề nhau, gạch lát, ghế vẽ ô kín cũng thành cột) không phải hộp
            Func<Point2d[], Tuple<long, long, long>> khoa = s => Tuple.Create((long)Math.Round((s[0].X + s[1].X) * m * 500), (long)Math.Round((s[0].Y + s[1].Y) * m * 500), (long)Math.Round(s[0].GetDistanceTo(s[1]) * m * 1000));
            HashSet<Tuple<long, long, long>> vien = new HashSet<Tuple<long, long, long>>(cot.Select(khoa));
            ds.AddRange(n.Net.Where(s => !vien.Contains(khoa(s))));
            int nl = ds.Count;
            ds.AddRange(n.Net.Where(s => vien.Contains(khoa(s))));
            int nc = ds.Count;
            ds.AddRange(cot);
            LuoiDoan l = new LuoiDoan(ds, 1 / m), lt = new LuoiDoan(ds.GetRange(0, nl), 1 / m);
            List<KhoiRan> hop = new List<KhoiRan>();
            List<Point2d[]> dau = new List<Point2d[]>();
            HashSet<string> daXet = new HashSet<string>(); // tính bằng 2 mm
            for (int i = 0; i < ds.Count; i++)
            {
                if ((i & 63) == 0) KiemEsc();
                if (i >= nt && i < nc) continue;
                Point2d O = ds[i][0];
                Vector2d u = ds[i][1] - O;
                double L = u.Length;
                if (L * m < 0.15) continue;
                u = u / L;
                double rx = 0.03 / m, ax = Math.Min(O.X, ds[i][1].X) - rx, ay = Math.Min(O.Y, ds[i][1].Y) - rx, bx = Math.Max(O.X, ds[i][1].X) + rx, by = Math.Max(O.Y, ds[i][1].Y) + rx;
                List<KeyValuePair<int, double>> ss = SongSong(ds, i < nt ? l : lt, i, (HOP_RONG_M + HOP_COT_M) / m, 0.15 / m);
                if (ss.Count == 0) continue;
                List<KhoiRan> gan = n.KhoiO(ax, ay, bx, by).Where(k => k.X1 >= ax && k.X0 <= bx && k.Y1 >= ay && k.Y0 <= by).ToList();
                foreach (KeyValuePair<int, double> kv in ss)
                {
                    double w = Math.Abs(kv.Value);
                    if (w * m < HOP_NHO_M) continue;
                    Vector2d v = new Vector2d(-u.Y, u.X) * Math.Sign(kv.Value);
                    double ta = (ds[kv.Key][0] - O).DotProduct(u), tb = (ds[kv.Key][1] - O).DotProduct(u);
                    double t0 = Math.Max(0, Math.Min(ta, tb)), t1 = Math.Min(L, Math.Max(ta, tb));
                    if ((t1 - t0) * m > HOP_RONG_M + 2 * HOP_THANH_M) continue;
                    Point2d sau = O + u * ((t0 + t1) / 2) - v * (0.025 / m); // sau thành thứ nhất phải là khối
                    if (!gan.Any(k => k.Chua(sau))) continue;
                    // trước thành thứ nhất đặc cả ba chỗ đo (gạch lát, tủ, cột kê sát phủ hết): mặt thật là cạnh kia của khối đó
                    if (new[] { 1.0, 3, 5 }.All(z => gan.Any(k => k.Chua(O + u * (t0 + (t1 - t0) * z / 6) + v * (0.025 / m))))) continue;
                    // hatch, viền, nét tường vẽ chồng cho cùng một hình nhiều lần: xét một lần
                    Point2d g = O + u * ((t0 + t1) / 2) + v * (w / 2);
                    if (daXet.Add(string.Format("{0:0} {1:0} {2:0} {3:0} {4:0.00} {5:0.00}", g.X * m * 500, g.Y * m * 500, w * m * 500, (t1 - t0) * m * 500, u.X * u.X, u.X * u.Y))) HopGiua(n, ds, l, O, u, v, w, t0, t1, hop, dau);
                }
            }
            // hộp lồng nhau (nét viền, cột ở góc cho nhiều cỡ): giữ hộp lớn; xếp theo số đo nên không tuỳ thứ tự vẽ
            Func<KhoiRan, double> dt = k => Math.Round(Math.Abs(DienTichDaGiac(k.Vong[0])) * m * m, 3);
            List<KhoiRan> giu = new List<KhoiRan>();
            foreach (KhoiRan k in hop.OrderByDescending(dt).ThenBy(k => Math.Round(k.X0 * m, 2)).ThenBy(k => Math.Round(k.Y0 * m, 2)))
                if (!giu.Any(z => z.Chua(k.Vong[0][0] + (k.Vong[0][2] - k.Vong[0][0]) * 0.5))) giu.Add(k);
            hop = giu;
            foreach (Point2d[] q in dau)
            {
                KhoiRan k = DauQuaHop(n, hop, q);
                if (k != null) hop.Add(k);
            }
            n.Khoi.AddRange(hop);
            n.Khoi.AddRange(GocCot(n));
        }

        /// Tường ở mặt miệng hộp chỉ có một bên (tựa vào hộp): coi như chạy xuyên hộp, đầu tường dời sang bên kia hộp khi trước nó (≤ 15 m) là một đầu tường hay
        /// cột chứ không phải mặt tường chạy ngang (hành lang rẽ: để trống). q: { góc miệng bên trống, điểm theo hướng ra, góc miệng bên có tường, bề dày tường }.
        static KhoiRan DauQuaHop(NenKhoi n, List<KhoiRan> hop, Point2d[] q)
        {
            double m = n.M;
            Vector2d s = (q[1] - q[0]).GetNormal(), day = q[3] - q[0], g = day * 0.5;
            Point2d O = q[0] + g;
            Func<Point2d, int, bool> dac = (p, loai) => n.Khoi.Any(k => k.Loai <= loai && k.Chua(p));
            Point2d t = q[2] + g - s * (0.15 / m);
            if (!dac(t, 1) || hop.Any(k => k.Chua(t)) || dac(O + s * (0.025 / m), 2) || hop.Any(k => k.Chua(O + s * (0.025 / m)))) return null;
            for (double x = 0.05 / m; x <= KC_CAU_MAX_M / m; x += 0.05 / m)
            {
                Point2d p = O + s * x;
                if (!new[] { 0.0, 1, -1 }.Any(z => dac(p + day * z, 2) || hop.Any(k => k.Chua(p + day * z)))) continue;
                Vector2d ben = day * 1.5 + day.GetNormal() * (0.35 / m);
                p += s * (0.025 / m);
                if (dac(p + ben, 2) && dac(p - ben, 2)) return null;
                return new KhoiRan(new List<List<Point2d>> { new List<Point2d> { q[0] - s * (0.3 / m), q[0] + s * (0.005 / m), q[3] + s * (0.005 / m), q[3] - s * (0.3 / m) } }, 1, "2net");
            }
            return null;
        }

        /// Góc tường, ngã ba tường có cột: nắp của tường A sát một cột, và (1) bên kia cột tường B chạy tiếp phẳng với nắp, hoặc (2) mép kia của nắp giáp tường C
        /// chạy ngang, mặt C thấp hơn nắp không quá 0,1 m => A không phải đầu tường cụt (khối vẽ liền A + cột + B hay C không có nắp ở đó). Trả mẩu "goc" phủ
        /// đầu A để DungCau bỏ nắp đó. Cột chỉ có tường A chạy vào (má cửa) vẫn là đầu tường.
        static List<KhoiRan> GocCot(NenKhoi n)
        {
            double m = n.M, e = 0.005 / m, dai = 0.3 / m;
            List<KhoiRan> kq = new List<KhoiRan>(), tuong = n.Khoi.Where(k => k.Loai == 1).ToList();
            foreach (KhoiRan a in tuong)
                foreach (List<Point2d> v in a.Vong)
                    foreach (KeyValuePair<int[], Vector2d> t in TimNap(a, v, m))
                    {
                        if ((++demKiem & 63) == 0) KiemEsc();
                        Vector2d u = t.Value;
                        foreach (Point2d[] q in new[] { new[] { v[t.Key[0]], v[t.Key[1]] }, new[] { v[t.Key[1]], v[t.Key[0]] } })
                        {
                            Vector2d h = q[1] - q[0];
                            if (Math.Abs(h.DotProduct(u)) > 0.02 * h.Length) continue;
                            h = h.GetNormal();
                            KhoiRan c = n.KhoiO(q[1] + h * e - u * e).FirstOrDefault(k => k.Loai == 2 && k.Chua(q[1] + h * e - u * e));
                            if (c == null) continue;
                            // tường chạy từ p theo s ≥ 0,3 m, mặt trên ngay dưới mức nắp (sâu từ duoi)
                            Func<Point2d, Vector2d, double, bool> ngang = (p, s, duoi) => !n.KhoiO(p + u * (2 * e)).Any(k => k.Loai == 1 && k.Chua(p + u * (2 * e))) && new[] { 2 * e, duoi / 2, duoi }.Any(z => z >= 2 * e && n.KhoiO(p - u * z).Any(k => k.Loai == 1 && k != a && k.Chua(p - u * z) && k.Chua(p - u * z + s * dai)));
                            if (!ngang(q[1] + h * (c.Vong[0].Max(z => (z - q[1]).DotProduct(h)) + 2 * e), h, 2 * e) && !ngang(q[0] - h * e, -h, 0.102 / m)) continue;
                            kq.Add(new KhoiRan(new List<List<Point2d>> { new List<Point2d> { q[0], q[1], q[1] - u * (0.05 / m), q[0] - u * (0.05 / m) } }, 1, "goc"));
                            break;
                        }
                    }
            return kq;
        }

        /// Hộp có hai thành là x = 0 và x = w (hệ O, v, u), hai cạnh đó cùng có nét trong khoảng [t0, t1] theo u. Thêm vào hop.
        static void HopGiua(NenKhoi n, List<Point2d[]> ds, LuoiDoan l, Point2d O, Vector2d u, Vector2d v, double w, double t0, double t1, List<KhoiRan> hop, List<Point2d[]> dau)
        {
            double m = n.M, e = 0.005 / m, buoc = 0.025 / m, xa = (HOP_RONG_M + HOP_COT_M) / m, le = HOP_THANH_M / m, ria = le + 0.35 / m;
            // phương theo nét DÀI nhất quanh hộp: cạnh thành ngắn vẽ lệch 0,5 mm làm hộp nghiêng, góc hộp trật khỏi mặt tường
            double daiNhat = 0;
            Vector2d u0 = u, v0 = v;
            Point2d g0 = O + u * t0, g1 = O + u * t1 + v * w;
            foreach (int j in l.Tim(Math.Min(g0.X, g1.X), Math.Min(g0.Y, g1.Y), Math.Max(g0.X, g1.X), Math.Max(g0.Y, g1.Y)))
            {
                Vector2d z = ds[j][1] - ds[j][0];
                double cu = Math.Abs(z.DotProduct(u0)), cv = Math.Abs(z.DotProduct(v0));
                if (z.Length <= daiNhat || Math.Min(cu, cv) > 0.0175 * z.Length) continue;
                daiNhat = z.Length;
                z = z / daiNhat;
                if (cu < cv) z = new Vector2d(z.Y, -z.X);
                u = z.DotProduct(u0) > 0 ? z : -z;
                v = new Vector2d(-u.Y, u.X); if (v.DotProduct(v0) < 0) v = -v;
            }
            Func<double, double, Point2d> F = (x, y) => O + v * x + u * y;
            Point2d[] g = { F(-ria, t0 - xa), F(w + ria, t0 - xa), F(w + ria, t1 + xa), F(-ria, t1 + xa) };
            double x0 = g.Min(q => q.X), y0 = g.Min(q => q.Y), x1 = g.Max(q => q.X), y1 = g.Max(q => q.Y);
            List<KhoiRan> kh = n.KhoiO(x0, y0, x1, y1).Where(k => k.X1 >= x0 && k.X0 <= x1 && k.Y1 >= y0 && k.Y0 <= y1).ToList();
            // nét trong hệ (v, u): doc: x không đổi, ngang: y không đổi; { vị trí, từ, tới }
            List<double[]> doc = new List<double[]>(), ngang = new List<double[]>();
            foreach (int j in l.Tim(x0, y0, x1, y1))
            {
                Vector2d a = ds[j][0] - O, b = ds[j][1] - O;
                double ax = a.DotProduct(v), ay = a.DotProduct(u), bx = b.DotProduct(v), by = b.DotProduct(u), dai = (b - a).Length;
                if (dai <= e) continue;
                if (Math.Abs(ax - bx) <= 0.02 * dai) doc.Add(new[] { (ax + bx) / 2, Math.Min(ay, by), Math.Max(ay, by) });
                else if (Math.Abs(ay - by) <= 0.02 * dai) ngang.Add(new[] { (ay + by) / 2, Math.Min(ax, bx), Math.Max(ax, bx) });
            }
            Func<double, double, int, bool> dac = (x, y, loai) => { Point2d p = F(x, y); foreach (KhoiRan k in kh) if (k.Loai <= loai && k.Chua(p)) return true; return false; };
            // phần của đoạn (vị trí c, từ a tới b, cạnh dọc hay ngang) có nét hoặc nằm trong khối
            Func<bool, double, double, double, bool, double> phu = (d, c, a, b, khoi) =>
            {
                int sm = Math.Max(3, (int)Math.Ceiling((b - a) / buoc)), co = 0;
                List<double[]> net = (d ? doc : ngang).Where(q => Math.Abs(q[0] - c) <= e && q[2] >= a - e && q[1] <= b + e).ToList();
                for (int i = 0; i < sm; i++)
                {
                    double t = a + (b - a) * (i + 0.5) / sm;
                    if (net.Any(q => t >= q[1] - e && t <= q[2] + e) || (khoi && (d ? dac(c, t, 2) : dac(t, c, 2)))) co++;
                    else if (i + 1 - co > 0.2 * sm) return 0; // mọi ngưỡng đều từ 0,8
                }
                return (double)co / sm;
            };
            // bề dày thành sau cạnh, phía dấu s: nét song song gần nhất; 0: đặc sâu hơn thành hộp; -1: không có thành
            Func<bool, double, double, double, int, double> day = (d, c, a, b, s) =>
            {
                foreach (double z in (d ? doc : ngang).Select(q => (q[0] - c) * s).Where(z => z * m >= 0.04 && z * m <= HOP_THANH_M + 0.005).OrderBy(z => z).ToList())
                    if (phu(d, c + z * s, a, b, false) >= 0.8) return z;
                double t = c + s * 0.025 / m;
                return Enumerable.Range(0, 5).Count(i => { double y = a + (b - a) * (i + 0.5) / 5; return d ? dac(t, y, 2) : dac(y, t, 2); }) >= 4 ? 0 : -1;
            };
            List<double> muc = new List<double>();
            foreach (double y in ngang.Where(q => q[1] <= w && q[2] >= 0).Select(q => q[0]).Concat(doc.Where(q => Math.Abs(q[0]) <= e || Math.Abs(q[0] - w) <= e).SelectMany(q => new[] { q[1], q[2] })).OrderBy(y => y))
                if (muc.Count == 0 || y - muc[muc.Count - 1] > e) muc.Add(y);
            bool?[] daNgang = new bool?[muc.Count];
            Func<int, bool> ngangKin = i => (daNgang[i] ?? (daNgang[i] = phu(false, muc[i], 0, w, true) >= 0.95)).Value; // chỉ đo mức nào tới lượt xét
            // phủ dồn của hai thành theo bước dò (đo một lần cho mọi cặp mức)
            int N = (int)Math.Ceiling((t1 - t0 + 2 * xa) / buoc);
            Func<double, int[]> don = c =>
            {
                List<double[]> net = doc.Where(q => Math.Abs(q[0] - c) <= e).ToList();
                int[] z = new int[N + 1];
                for (int i = 0; i < N; i++) { double t = t0 - xa + (i + 0.5) * buoc; z[i + 1] = z[i] + (net.Any(q => t >= q[1] - e && t <= q[2] + e) || dac(c, t, 2) ? 1 : 0); }
                return z;
            };
            int[] d0 = null, dw = null;
            Func<int[], double, double, bool> kin = (z, a, b) =>
            {
                int i0 = Math.Max(0, (int)Math.Ceiling((a - t0 + xa) / buoc - 0.5)), i1 = Math.Min(N, (int)Math.Floor((b - t0 + xa) / buoc + 0.5));
                return i1 > i0 && z[i1] - z[i0] >= 0.95 * (i1 - i0);
            };
            // ốp quanh cột: cột đứng rời giữa hai thành (theo phương s, lòng từ p0 tới p1), choán quá nửa lòng; cột ở góc hộp chạm hay vượt thành nên không tính
            Func<KhoiRan, Vector2d, double, double, Vector2d, double, double, bool> opCot = (k, s, p0, p1, r, q0, q1) =>
            {
                double c0 = k.Vong[0].Min(z => (z - O).DotProduct(s)), c1 = k.Vong[0].Max(z => (z - O).DotProduct(s));
                return c0 > p0 + e && c1 < p1 - e && c1 - c0 > (p1 - p0) / 2 && k.Vong[0].Min(z => (z - O).DotProduct(r)) < q1 - e && k.Vong[0].Max(z => (z - O).DotProduct(r)) > q0 + e;
            };
            // lòng từ mức a, dài d, còn một ô trống HOP_NHO_M x HOP_NHO_M (trừ cột, tường nằm trong)
            Func<double, double, bool> oTrong = (a, d) =>
            {
                int cx = (int)Math.Ceiling(w * m / 0.05), cy = (int)Math.Ceiling(d * m / 0.05), kx = (int)Math.Ceiling(HOP_NHO_M / m / w * cx - 0.1), ky = (int)Math.Ceiling(HOP_NHO_M / m / d * cy - 0.1);
                int[,] co = new int[cx + 1, cy + 1]; // số ô đặc dồn từ góc
                for (int x = 0; x < cx; x++)
                    for (int y = 0; y < cy; y++)
                    {
                        co[x + 1, y + 1] = co[x, y + 1] + co[x + 1, y] - co[x, y] + (dac(w * (x + 0.5) / cx, a + d * (y + 0.5) / cy, 2) ? 1 : 0);
                        if (x + 1 >= kx && y + 1 >= ky && co[x + 1, y + 1] - co[x + 1 - kx, y + 1] - co[x + 1, y + 1 - ky] + co[x + 1 - kx, y + 1 - ky] == 0) return true;
                    }
                return false;
            };
            for (int i = 0; i < muc.Count; i++)
                for (int j = i + 1; j < muc.Count; j++)
                {
                    double a = muc[i], b = muc[j], d = b - a;
                    if (d * m < HOP_NHO_M || Math.Min(w, d) * m > HOP_SAU_M + 0.005 || a > t0 + le || b < t1 - le || !(ngangKin(i) || ngangKin(j))) continue;
                    if (!kin(d0 ?? (d0 = don(0)), a, b) || !kin(dw ?? (dw = don(w)), a, b)) continue;
                    // đã đặc (cột, tường), hoặc có tường chẻ hết bề ngang: thành thật nằm gần hơn
                    Func<int, bool[]> o25 = loai => Enumerable.Range(0, 25).Select(z => dac(w * (z % 5 + 0.5) / 5, a + d * (z / 5 + 0.5) / 5, loai)).ToArray();
                    if (o25(2).Count(z => z) > 18) continue;
                    bool[] lap = o25(1);
                    if (Enumerable.Range(0, 5).Any(r => Enumerable.Range(0, 5).All(z => lap[r * 5 + z]) || Enumerable.Range(0, 5).All(z => lap[z * 5 + r]))) continue;
                    if (kh.Any(k => k.Loai == 2 && (opCot(k, v, 0, w, u, a, b) || opCot(k, u, a, b, v, 0, w)))) continue;
                    double tl = day(true, 0, a, b, -1), tr = tl < 0 ? -1 : day(true, w, a, b, 1);
                    if (tl < 0 || tr < 0) continue;
                    double da = ngangKin(i) ? day(false, a, 0, w, -1) : -1, db = ngangKin(j) ? day(false, b, 0, w, 1) : -1;
                    if (da < 0 && db < 0) continue;
                    if (da >= 0 && db >= 0 && Math.Max(w, d) * m > HOP_RONG_M) continue;
                    if (da < 0 || db < 0)
                    {
                        // (b) hở một phía: miệng ở mức c, hướng ra h
                        double c = da < 0 ? a : b, day0 = da < 0 ? b : a;
                        int h = da < 0 ? -1 : 1;
                        if (d * m > HOP_SAU_M + 0.005 || !oTrong(a, d)) continue; // hốc nông, ốp quanh cột: không có chỗ đặt tủ
                        double ra = c + h * 0.015 / m;
                        if (new[] { 0, w }.Any(x => doc.Any(q => Math.Abs(q[0] - x) <= e && ra >= q[1] && ra <= q[2] && (h > 0 ? q[2] - c : c - q[1]) >= 0.1 / m - e) || dac(x, ra, 2))) continue; // thành còn chạy tiếp (mẩu khung cửa < 0,1 m không kể): không phải miệng
                        if (Enumerable.Range(0, 9).Any(z => dac(w * (z % 3 + 0.5) / 3, c + h * (0.05 + 0.1 * (z / 3)) / m, 2))) continue;
                        Func<double, double, bool> mat = (p, q) => phu(false, c, p, q, false) >= 0.95 && (day(false, c, p, q, -h) > 0 || Enumerable.Range(0, 5).All(z => dac(p + (q - p) * (z + 0.5) / 5, c - h * 0.025 / m, 1)));
                        double tuong = 0.3 / m;
                        bool mt = mat(-tl - tuong, 0), mp = mat(w, w + tr + tuong);
                        if (!mt && !mp) continue;
                        if (Enumerable.Range(0, 48).Count(z => { Point2d p = F(w * (z + 0.5) / 48, c - h * 0.025 / m); return !kh.Any(k => k.Loai == 2 && k.Chua(p)); }) * w * m / 48 > HOP_RONG_M + 0.01) continue;
                        if (mt != mp) dau.Add(new[] { F(mt ? w + tr : -tl, c), F(mt ? w + tr + tuong : -tl - tuong, c), F(mt ? -tl : w + tr, c), F(mt ? w + tr : -tl, c - h * Math.Max(0.05 / m, mt ? day(false, c, -tl - tuong, -tl, -h) : day(false, c, w + tr, w + tr + tuong, -h))) });
                        if (n.HopCua.Any(q => Enumerable.Range(0, 5).Count(z => { Point2d p = F(w * (z + 0.5) / 5, day0 + h * 0.05 / m); return p.X >= q[0] && p.X <= q[2] && p.Y >= q[1] && p.Y <= q[3]; }) >= 3)) continue; // cửa ở đáy: lối cửa thụt
                    }
                    a -= Math.Max(0, da); b += Math.Max(0, db);
                    hop.Add(new KhoiRan(new List<List<Point2d>> { new List<Point2d> { F(-tl, a), F(w + tr, a), F(w + tr, b), F(-tl, b) } }, 1, "hop"));
                }
        }
    }
}
