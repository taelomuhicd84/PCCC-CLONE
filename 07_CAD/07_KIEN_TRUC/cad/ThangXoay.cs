// Thang xoay (bậc xoè quanh tâm) và luật "buồng chỉ chứa thang xoay thì không vùng" (karaoke SV; người dùng 16/11: không đặt đầu báo trong buồng thang).
// Thang nằm trong phòng còn chỗ ở thì vùng giữ nguyên, không khoét. Rai.cs gọi ChiCoThangXoay trước luật L7.
using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.Geometry;
using RX = System.Text.RegularExpressions;

namespace TKPCCC
{
    public partial class Lenh
    {
        /// Dai = dải bậc (quạt + vế thẳng nối hai đầu), Vong = dải bậc + lòng quạt, CoSo = ≥ 3 số bậc nằm trên bậc, Chu = chữ LÊN / XUỐNG / UP / DN cách thang ≤ 1 m.
        class ThangTron { public List<Point2d> Dai, Vong, Chu; public bool CoSo; }

        static bool LaChuThang(string t) { return t.Length <= 12 && RX.Regex.IsMatch(t, @"^(\d{1,2}|UP|DN|DOWN|(LEN|XUONG)(TANG\w*)?)$"); }

        /// ≥ 8 nét bậc 0,6–2,5 m hướng tâm quay liên tục ≥ 120° quanh lòng ≤ 1 m, bước đều, mặt bậc ở giữa 0,15–0,45 m. Không số bậc, không chữ LÊN / XUỐNG thì không phải thang
        /// (đồ đạc, hoa văn sàn, quầy cong). k = mét / đơn vị bản vẽ.
        /// shortcut: bậc vẽ hình nêm kín (polyline kín, lượt chỉ-tường) chưa nhận; gặp thật thì gom cạnh nêm như GomBacKin.
        static List<ThangTron> ThangXoayTron(IEnumerable<Point2d[]> s0, List<KeyValuePair<Point2d, string>> chu, double k)
        {
            List<ThangTron> kq = new List<ThangTron>();
            if (chu.Count == 0) return kq;
            List<Point2d[]> s = s0.Where(q => q[0].GetDistanceTo(q[1]) * k >= 0.6).ToList(); // vế nối dừng ở nét dài (mép chiếu nghỉ) nên giữ cả nét > 2,5 m
            Func<int, double> dai = i => s[i][0].GetDistanceTo(s[i][1]) * k;
            Func<int, Point2d> giua = i => s[i][0] + (s[i][1] - s[i][0]) * 0.5;
            LuoiDoan l = new LuoiDoan(s, 1 / k);
            HashSet<Tuple<long, long, long, long>> daThu = new HashSet<Tuple<long, long, long, long>>(); // tâm (ô 0,1 m) + bán kính ngoài + góc giữa hai bậc (độ) đã thử
            bool[] da = new bool[s.Count];
            for (int i = 0; i < s.Count; i++)
            {
                if ((i & 255) == 0) KiemEsc();
                if (da[i] || dai(i) > 2.5) continue;
                Point2d mi = giua(i);
                Vector2d ui = (s[i][1] - s[i][0]).GetNormal();
                foreach (int j in l.Tim(mi.X - 0.5 / k, mi.Y - 0.5 / k, mi.X + 0.5 / k, mi.Y + 0.5 / k))
                {
                    if (j <= i || da[i] || da[j] || Math.Abs(dai(j) - dai(i)) > 0.15 * dai(i)) continue;
                    double g = giua(j).GetDistanceTo(mi) * k;
                    if (g < 0.15 || g > 0.5) continue;
                    Vector2d uj = (s[j][1] - s[j][0]).GetNormal(), w = s[j][0] - s[i][0];
                    double cheo = ui.X * uj.Y - ui.Y * uj.X;
                    if (Math.Abs(cheo) < 0.05 || Math.Abs(cheo) > 0.52) continue; // 3°–31°
                    Point2d c = s[i][0] + ui * ((w.X * uj.Y - w.Y * uj.X) / cheo);
                    if (c.GetDistanceTo(mi) * k > 4 || !daThu.Add(Tuple.Create((long)Math.Round(c.X * k * 10), (long)Math.Round(c.Y * k * 10),
                        (long)Math.Round(Math.Max(s[i][0].GetDistanceTo(c), s[i][1].GetDistanceTo(c)) * k * 10),
                        (long)Math.Round(Math.Asin(Math.Abs(cheo)) * 180 / Math.PI)))) continue;
                    List<int> bac = QuatBac(s, l, i, j, c, k);
                    if (bac == null) continue;
                    foreach (int t in bac) da[t] = true;
                    // dải bậc theo thứ tự đi: vế thẳng đầu, quạt, vế thẳng cuối; mỗi nét quay cùng chiều với nét trước
                    List<Point2d[]> d = VeNoi(s, l, bac[0], bac[1], k);
                    d.Reverse();
                    int q0 = d.Count, q1 = q0 + bac.Count - 1;
                    d.AddRange(bac.Select(t => s[t]));
                    d.AddRange(VeNoi(s, l, bac[bac.Count - 1], bac[bac.Count - 2], k));
                    for (int t = 1; t < d.Count; t++)
                        if ((d[t][1] - d[t][0]).DotProduct(d[t - 1][1] - d[t - 1][0]) < 0) d[t] = new[] { d[t][1], d[t][0] };
                    int ng = d[q0][0].GetDistanceTo(c) > d[q0][1].GetDistanceTo(c) ? 0 : 1; // đầu nét ở vành ngoài
                    Func<Func<int, bool>, List<Point2d>> vien = giu => d.Select(q => q[ng]).Concat(Enumerable.Range(0, d.Count).Reverse().Where(giu).Select(t => d[t][1 - ng])).ToList();
                    ThangTron moi = new ThangTron { Dai = vien(t => true), Vong = vien(t => t <= q0 || t >= q1) };
                    moi.CoSo = chu.Where(q => char.IsDigit(q.Value[0]) && TrongDaGiac(moi.Dai, q.Key)).Select(q => q.Value).Distinct().Count() >= 3;
                    moi.Chu = chu.Where(q => !char.IsDigit(q.Value[0]) && (TrongDaGiac(moi.Vong, q.Key) || CachVien(moi.Vong, q.Key) * k <= 1)).Select(q => q.Key).ToList();
                    if (moi.CoSo || moi.Chu.Count > 0) kq.Add(moi);
                }
            }
            return kq;
        }

        /// Dãy bậc hướng tâm quanh c có góc đều như hai bậc i, j (thứ tự quay); null: không phải thang xoay (ThangXoayTron).
        static List<int> QuatBac(List<Point2d[]> s, LuoiDoan l, int i, int j, Point2d c, double k)
        {
            Func<int, Point2d> giua = t => s[t][0] + (s[t][1] - s[t][0]) * 0.5;
            List<int> ds = null;
            // lượt 1: tâm từ hai bậc kề còn lệch, nới 0,15 m rồi nắn tâm bình phương tối thiểu theo mọi bậc; lượt 2: xét chặt
            for (int luot = 0; luot < 2; luot++)
            {
                double sai = (luot == 0 ? 0.15 : 0.06) / k, saiR = (luot == 0 ? 0.25 : 0.15) / k;
                double r0 = Math.Min(s[i][0].GetDistanceTo(c), s[i][1].GetDistanceTo(c)), r1 = Math.Max(s[i][0].GetDistanceTo(c), s[i][1].GetDistanceTo(c));
                if (r0 * k > (luot == 0 ? 1.15 : 1)) return null;
                ds = l.Tim(c.X - r1 - saiR, c.Y - r1 - saiR, c.X + r1 + saiR, c.Y + r1 + saiR).Where(t =>
                {
                    Vector2d a = s[t][0] - c, b = s[t][1] - c, u = (s[t][1] - s[t][0]).GetNormal();
                    double ra = Math.Min(a.Length, b.Length), rb = Math.Max(a.Length, b.Length);
                    return a.DotProduct(u) * b.DotProduct(u) > 0 && ra * k >= 0.05 && Math.Abs(a.X * u.Y - a.Y * u.X) <= sai && Math.Abs(ra - r0) <= saiR && Math.Abs(rb - r1) <= saiR;
                }).ToList();
                if (ds.Count < 8 || !ds.Contains(i) || !ds.Contains(j)) return null;
                if (luot == 1) break;
                double xx = 0, xy = 0, yy = 0, bx = 0, by = 0;
                foreach (int t in ds)
                {
                    Vector2d n = (s[t][1] - s[t][0]).GetNormal().GetPerpendicularVector(), p = s[t][0] - c;
                    double np = n.DotProduct(p);
                    xx += n.X * n.X; xy += n.X * n.Y; yy += n.Y * n.Y; bx += n.X * np; by += n.Y * np;
                }
                double dt = xx * yy - xy * xy;
                if (dt < 1e-6) return null;
                c = new Point2d(c.X + (bx * yy - by * xy) / dt, c.Y + (by * xx - bx * xy) / dt);
            }
            Func<int, double> goc = t => { Vector2d v = giua(t) - c; return Math.Atan2(v.Y, v.X); };
            Func<double, double> quay = g => g < 0 ? g + 2 * Math.PI : g;
            double rg = giua(i).GetDistanceTo(c) * k, buoc = quay(goc(j) - goc(i));
            if (buoc > Math.PI) buoc = 2 * Math.PI - buoc;
            if (buoc > 0.542 || buoc * rg < 0.15 || buoc * rg > 0.45) return null;
            List<int> vong = new List<int>(); // nét trùng, mũi bậc hai nét (cách ≤ 60 mm) giữ một
            foreach (int t in ds.OrderBy(goc))
                if (vong.Count == 0 || (goc(t) - goc(vong[vong.Count - 1])) * rg > 0.06) vong.Add(t);
            int so = vong.Count;
            if (so < 8) return null;
            Func<int, bool> deu = t => Math.Abs(quay(goc(vong[(t + 1) % so]) - goc(vong[t % so])) - buoc) <= 0.2 * buoc;
            int dut = Enumerable.Range(0, so).Where(t => !deu(t)).DefaultIfEmpty(so - 1).First(); // kín vòng: cắt ở đâu cũng được
            List<int> day = new List<int>(), nhat = day;
            for (int t = dut + 1; t <= dut + so; t++)
            {
                day.Add(vong[t % so]);
                if (day.Count > nhat.Count) nhat = day;
                if (!deu(t)) day = new List<int>();
            }
            return nhat.Count >= 8 && (nhat.Count - 1) * buoc >= 2 * Math.PI / 3 - 1e-3 ? nhat : null;
        }

        /// Các nét bậc của vế thẳng nối tiếp bậc cuoi (bậc trước nó: truoc) của thang xoay: từng nét gần song song kế tiếp cách 0,15–0,45 m, phủ bề ngang bậc. Nét dài hơn
        /// bậc (mép chiếu nghỉ, mặt tường) chỉ lấy khúc bằng bề ngang bậc rồi dừng.
        static List<Point2d[]> VeNoi(List<Point2d[]> s, LuoiDoan l, int cuoi, int truoc, double k)
        {
            List<Point2d[]> kq = new List<Point2d[]>();
            Point2d[] a = s[cuoi];
            Point2d lui = s[truoc][0] + (s[truoc][1] - s[truoc][0]) * 0.5;
            for (int lan = 0; lan < 30; lan++)
            {
                double L = a[0].GetDistanceTo(a[1]);
                Vector2d u = (a[1] - a[0]) / L, v = u.GetPerpendicularVector();
                Point2d m = a[0] + (a[1] - a[0]) * 0.5;
                if ((lui - m).DotProduct(v) > 0) v = -v;
                double gan = double.MaxValue, xa = 0; Point2d[] moi = null;
                foreach (int t in l.Tim(m.X - 0.5 / k, m.Y - 0.5 / k, m.X + 0.5 / k, m.Y + 0.5 / k))
                {
                    Vector2d ut = (s[t][1] - s[t][0]).GetNormal();
                    double cosT = ut.DotProduct(u);
                    if (Math.Abs(cosT) < (lan == 0 ? 0.857 : 0.998)) continue; // bậc quạt cuối còn lệch tới một bước góc
                    double d = (s[t][0] + ut * (m - s[t][0]).DotProduct(ut) - m).DotProduct(v) * k;
                    double t0 = (s[t][0] - m).DotProduct(u), t1 = (s[t][1] - m).DotProduct(u);
                    if (d < 0.15 || d > 0.45 || d >= gan || Math.Min(t0, t1) > -0.35 * L || Math.Max(t0, t1) < 0.35 * L) continue;
                    gan = d; moi = s[t]; xa = Math.Abs(t1 - t0);
                }
                if (moi == null) break;
                bool dung = xa > 1.3 * L;
                if (dung)
                {
                    Vector2d ut = (moi[1] - moi[0]).GetNormal();
                    Point2d[] g = moi;
                    moi = a.Select(p => g[0] + ut * (p - g[0]).DotProduct(ut)).ToArray();
                }
                kq.Add(moi);
                lui = m; a = moi;
                if (dung) break;
            }
            return kq;
        }

        /// Vùng z có thang xoay (≥ 80 % dải bậc nằm trong z) và ngoài bậc, lòng thang không còn ô vuông 1,5 x 1,5 m nào lọt: buồng thang.
        /// Có đỉnh nào của z cách thang quá 2,5 m thì không phải: hành lang hẹp nối thẳng vào chỗ thang cũng không lọt ô 1,5 m (soát 24/12).
        static bool ChiCoThangXoay(List<Point2d> z, List<ThangTron> thang, double m)
        {
            List<List<Point2d>> tru = thang.Where(t => (t.CoSo || t.Chu.Any(p => TrongDaGiac(z, p))) && DtChung(z, t.Dai) >= 0.8 * Math.Abs(DienTichDaGiac(t.Dai))).Select(t => t.Vong).ToList();
            return tru.Count > 0 && z.All(p => tru.Any(f => TrongDaGiac(f, p) || CachVien(f, p) * m <= 2.5)) && !LotOVuong(z, tru, 1.5 / m);
        }

        /// Có ô vuông cạnh a (hụt ≤ 1/30 a) nằm trọn trong z, ngoài các đa giác tru; ô xoay theo từng cạnh z ≥ 2/3 a và mỗi 15°.
        static bool LotOVuong(List<Point2d> z, List<List<Point2d>> tru, double a)
        {
            double buoc = a / 30, h = a / 2 - buoc / 2;
            Func<List<Point2d>, List<Point2d[]>> canh = f => f.Select((p, i) => new[] { p, f[(i + 1) % f.Count] }).ToList();
            List<Point2d[]> cz = canh(z);
            cz = cz.Where(s => !cz.Any(t => t[0].GetDistanceTo(s[1]) <= 0.01 * a && t[1].GetDistanceTo(s[0]) <= 0.01 * a)).ToList(); // khe nối lỗ vào viền không chắn ô
            cz.AddRange(tru.SelectMany(canh));
            IEnumerable<double> huong = canh(z).Where(s => s[0].GetDistanceTo(s[1]) >= a / 1.5).Select(s => Math.Round((Math.Atan2(s[1].Y - s[0].Y, s[1].X - s[0].X) * 180 / Math.PI + 360) % 90, 1) % 90)
                .Concat(Enumerable.Range(0, 6).Select(i => 15.0 * i)).Distinct();
            foreach (double g in huong)
            {
                Vector2d u = new Vector2d(Math.Cos(g * Math.PI / 180), Math.Sin(g * Math.PI / 180)), v = u.GetPerpendicularVector();
                Func<Point2d, Point2d> vao = p => new Point2d(u.DotProduct(p - z[0]), v.DotProduct(p - z[0]));
                List<Point2d> zg = z.Select(vao).ToList();
                List<List<Point2d>> tg = tru.Select(f => f.Select(vao).ToList()).ToList();
                List<Point2d[]> cg = cz.Select(s => s.Select(vao).ToArray()).ToList();
                double x1 = zg.Max(p => p.X) - h, y1 = zg.Max(p => p.Y) - h;
                for (double x = zg.Min(p => p.X) + h; x <= x1; x += buoc)
                    for (double y = zg.Min(p => p.Y) + h; y <= y1; y += buoc)
                    {
                        Point2d tam = new Point2d(x, y);
                        Point2d[] o = { new Point2d(x - h, y - h), new Point2d(x + h, y + h) };
                        if (TrongDaGiac(zg, tam) && !tg.Any(f => TrongDaGiac(f, tam)) && !cg.Any(s => CatHop(s[0], s[1], o, -0.001 * a))) return true;
                    }
            }
            return false;
        }
    }
}
