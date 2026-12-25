// Phép tính 17 — tim đường thoát nạn từ đa giác phòng: cắt phòng bằng các lát vuông góc với từng hướng tường, nối điểm giữa lát thành nhánh thẳng, kéo tới chỗ giao. File THUẦN. C# 5.
// shortcut: nhánh chỉ theo tối đa ba hướng tường chính của phòng; hành lang cong ra rỗng ⇒ người gọi báo và tính theo lưới điểm.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.TinhToan.DoRoi
{
    /// Một nhánh thẳng của tim đường thoát nạn, m.
    public class NhanhTim
    {
        public double X0, Y0, X1, Y1, Rong;      // Rong: bề rộng giữa hai tường (trung vị các lát)
        public double Dai { get { return Math.Sqrt((X1 - X0) * (X1 - X0) + (Y1 - Y0) * (Y1 - Y0)); } }
    }

    public static class TimDuong
    {
        const double LAT = 0.1, LECH = 0.3;      // m: bước lát; điểm giữa lệch dưới thế (hốc cửa, cột) vẫn là một nhánh
        const double NOI = 4;                    // m: hai nhánh thẳng hàng hở nhau dưới thế (chỗ có nhánh rẽ) là một

        class Nhanh { public double S0, S1, V, W; public double[] U; public double Dai { get { return S1 - S0; } } }

        /// Bien, lo: đỉnh {x, y} theo m, không lặp đỉnh đầu. Trả các nhánh xếp theo toạ độ; không dựng được ⇒ danh sách rỗng.
        public static List<NhanhTim> Tim(List<double[]> bien, List<List<double[]>> lo)
        {
            List<List<double[]>> vong = Vong(bien, lo);
            List<Nhanh> ds = new List<Nhanh>();
            foreach (double a in Huong(vong))
                foreach (double g in new double[] { a, a + 90 })
                {
                    double r = g * Math.PI / 180;
                    ds.AddRange(Noi(Cat(vong, new double[] { Math.Cos(r), Math.Sin(r) }), vong));
                }
            // Kéo hai đầu mỗi nhánh tới tim nhánh cắt ngang (góc chữ L, chữ T): lát ở chỗ giao dài bất thường nên bị bỏ ở trên
            List<double[]> moi = new List<double[]>();
            foreach (Nhanh n in ds)
            {
                double keo0 = 0, keo1 = 0;
                foreach (Nhanh m in ds)
                {
                    double sin = n.U[0] * m.U[1] - n.U[1] * m.U[0];
                    if (Math.Abs(sin) < 0.2) continue;
                    // Điểm chung X = s·Un + Vn·Nn = t·Um + Vm·Nm, với N = (−Uy; Ux)
                    double cos = n.U[0] * m.U[0] + n.U[1] * m.U[1], s = (n.V * cos - m.V) / sin, t = (n.V - m.V * cos) / sin;
                    if (t < m.S0 - n.W / 2 / Math.Abs(sin) - 0.5 || t > m.S1 + n.W / 2 / Math.Abs(sin) + 0.5 || !Trong(vong, Diem(n, s))) continue;
                    double xa = m.W / 2 / Math.Abs(sin) + 0.5;
                    if (s > n.S1 && s - n.S1 <= xa) keo1 = Math.Max(keo1, s - n.S1);
                    if (s < n.S0 && n.S0 - s <= xa) keo0 = Math.Max(keo0, n.S0 - s);
                }
                moi.Add(new double[] { n.S0 - keo0, n.S1 + keo1 });
            }
            List<NhanhTim> kq = new List<NhanhTim>();
            for (int i = 0; i < ds.Count; i++)
            {
                double[] a = Diem(ds[i], moi[i][0]), b = Diem(ds[i], moi[i][1]);
                if (TinhDoRoi.SoDiem(a, b) > 0) { double[] z = a; a = b; b = z; }
                kq.Add(new NhanhTim { X0 = a[0], Y0 = a[1], X1 = b[0], Y1 = b[1], Rong = ds[i].W });
            }
            return kq.OrderBy(n => n.X0).ThenBy(n => n.Y0).ThenBy(n => n.X1).ThenBy(n => n.Y1).ToList();
        }

        static List<List<double[]>> Vong(List<double[]> bien, List<List<double[]>> lo) { return (lo ?? new List<List<double[]>>()).Concat(new List<double[]>[] { bien }).Where(d => d.Count > 2).ToList(); }

        /// Khoảng cách từ p tới ranh gần nhất, m; gan: điểm trên ranh.
        static double ToiRanh(List<List<double[]>> vong, double[] p, out double[] gan)
        {
            double m = double.MaxValue; gan = p;
            foreach (List<double[]> d in vong)
                for (int i = 0, j = d.Count - 1; i < d.Count; j = i++)
                {
                    double dx = d[i][0] - d[j][0], dy = d[i][1] - d[j][1], l2 = dx * dx + dy * dy, t = l2 > 0 ? Math.Max(0, Math.Min(1, ((p[0] - d[j][0]) * dx + (p[1] - d[j][1]) * dy) / l2)) : 0;
                    double[] q = { d[j][0] + t * dx, d[j][1] + t * dy }; double c = TinhDoRoi.Cach(p, q);
                    if (c < m) { m = c; gan = q; }
                }
            return m;
        }

        /// Đoạn ab không ra khỏi phòng (được chạm, được chạy dọc ranh).
        static bool Thong(List<List<double[]>> vong, double[] a, double[] b)
        {
            double rx = b[0] - a[0], ry = b[1] - a[1], dai = Math.Sqrt(rx * rx + ry * ry); const double E = 1e-9;
            if (dai < 1e-7) return true;
            List<double> cat = new List<double> { 0, 1 };
            foreach (List<double[]> d in vong)
                for (int i = 0, j = d.Count - 1; i < d.Count; j = i++)
                {
                    double sx = d[i][0] - d[j][0], sy = d[i][1] - d[j][1], px = d[j][0] - a[0], py = d[j][1] - a[1], mau = rx * sy - ry * sx;
                    cat.Add((px * rx + py * ry) / (dai * dai)); // đỉnh nằm trên đoạn (cạnh song song); đỉnh ngoài đoạn chỉ thêm một chỗ thử
                    if (Math.Abs(mau) < 1e-12) continue;
                    double t = (px * sy - py * sx) / mau, u = (px * ry - py * rx) / mau;
                    if (t > E && t < 1 - E && u > E && u < 1 - E) return false;
                    if (u >= -E && u <= 1 + E) cat.Add(t);
                }
            cat = cat.Where(t => t >= 0 && t <= 1).OrderBy(t => t).ToList(); double[] gan;
            for (int i = 0; i + 1 < cat.Count; i++)
            {
                if ((cat[i + 1] - cat[i]) * dai < 1e-6) continue;
                double t = (cat[i] + cat[i + 1]) / 2; double[] g = { a[0] + t * rx, a[1] + t * ry };
                if (!Trong(vong, g) && ToiRanh(vong, g, out gan) > 1e-6) return false;
            }
            return true;
        }

        /// Đỉnh mà lối đi ngắn nhất có thể vòng qua: góc lõm của ranh ngoài, góc lồi của lỗ.
        static IEnumerable<double[]> GocVong(List<double[]> d, bool lo)
        {
            double s = 0; int n = d.Count;
            for (int i = 0; i < n; i++) s += d[i][0] * d[(i + 1) % n][1] - d[(i + 1) % n][0] * d[i][1];
            for (int i = 0; i < n; i++)
            {
                double[] a = d[(i + n - 1) % n], b = d[i], c = d[(i + 1) % n];
                double re = ((b[0] - a[0]) * (c[1] - b[1]) - (b[1] - a[1]) * (c[0] - b[0])) * Math.Sign(s);
                if (lo ? re > 1e-9 : re < -1e-9) yield return b;
            }
        }

        /// Hàm đo lối đi ngắn nhất trong phòng (m) từ nguồn gần nhất tới một điểm. Nguồn ngoài ranh (cửa vẽ ở tim tường) thì vào phòng ở chỗ ranh gần nhất. Không tới được ⇒ đo thẳng.
        public static Func<double[], double> QuangDuong(List<double[]> bien, List<List<double[]>> lo, List<double[]> nguon)
        {
            Func<double[], double> thang = d => nguon.Min(c => TinhDoRoi.Cach(c, d));
            List<List<double[]>> vong = Vong(bien, lo);
            List<double[]> nut = vong.SelectMany(v => GocVong(v, v != bien)).ToList(); int n = nut.Count;
            if (n == 0) return thang; // phòng lồi
            List<double> xa = Enumerable.Repeat(double.MaxValue, n).ToList();
            foreach (double[] c in nguon)
            {
                double[] g; double ho = ToiRanh(vong, c, out g); bool trong = ho < 1e-6 || Trong(vong, c);
                nut.Add(trong ? c : g); xa.Add(trong ? 0 : ho);
            }
            bool[] xong = new bool[nut.Count];
            while (true)
            {
                int k = -1; for (int i = 0; i < nut.Count; i++) if (!xong[i] && xa[i] < double.MaxValue && (k < 0 || xa[i] < xa[k])) k = i;
                if (k < 0) break;
                xong[k] = true;
                for (int i = 0; i < n; i++) if (!xong[i]) { double d = xa[k] + TinhDoRoi.Cach(nut[k], nut[i]); if (d < xa[i] && Thong(vong, nut[k], nut[i])) xa[i] = d; }
            }
            return delegate(double[] p)
            {
                double m = double.MaxValue;
                for (int i = 0; i < nut.Count; i++) { double d = xa[i] == double.MaxValue ? m : xa[i] + TinhDoRoi.Cach(nut[i], p); if (d < m && Thong(vong, nut[i], p)) m = d; }
                return m == double.MaxValue ? thang(p) : m;
            };
        }

        /// Điểm trên đường viền lõi (cách ranh đúng v): dọc từng cạnh, bước không quá buoc, và ở từng góc. Độ rọi nhỏ nhất của vùng lõi thường nằm ở đây, giữa các điểm lưới.
        public static List<double[]> VienLoi(List<double[]> bien, List<List<double[]>> lo, double v, double buoc)
        {
            List<List<double[]>> vong = Vong(bien, lo); List<double[]> kq = new List<double[]>(); double[] gan;
            foreach (List<double[]> d in vong)
                for (int i = 0; i < d.Count; i++)
                {
                    double[] a = d[i], b = d[(i + 1) % d.Count], t = d[(i + d.Count - 1) % d.Count];
                    double l = TinhDoRoi.Cach(a, b), l2 = TinhDoRoi.Cach(a, t); if (l < 1e-6 || l2 < 1e-6) continue;
                    double ux = (b[0] - a[0]) / l, uy = (b[1] - a[1]) / l, wx = (t[0] - a[0]) / l2, wy = (t[1] - a[1]) / l2, sin = Math.Abs(ux * wy - uy * wx);
                    if (sin > 1e-3) kq.Add(new double[] { a[0] + v * (ux + wx) / sin, a[1] + v * (uy + wy) / sin });
                    int n = Math.Max(1, (int)Math.Ceiling(l / buoc - 1e-6));
                    for (int k = 0; k <= n; k++) foreach (int dau in new int[] { -1, 1 }) kq.Add(new double[] { a[0] + l * k / n * ux - dau * v * uy, a[1] + l * k / n * uy + dau * v * ux });
                }
            return kq.Where(p => Trong(vong, p) && ToiRanh(vong, p, out gan) >= v - 1e-6).ToList();
        }

        /// Điểm p thuộc dải của một nhánh. Ô vuông ở góc chữ L nằm ngoài cả hai nhánh nhưng trong phần kéo dài của cả hai cũng là thuộc; riêng đường rộng phải chia dải (chiaDai) thì không, vì ô đó quá rộng mà không dải nào có điểm tính.
        public static bool TrongNhanh(List<NhanhTim> tim, double[] p, Func<NhanhTim, bool> chiaDai)
        {
            int keo = 0;
            foreach (NhanhTim t in tim)
            {
                double ux = (t.X1 - t.X0) / t.Dai, uy = (t.Y1 - t.Y0) / t.Dai, l = (p[0] - t.X0) * ux + (p[1] - t.Y0) * uy, ra = Math.Max(-l, l - t.Dai), nua = t.Rong / 2 + 0.01;
                if (Math.Abs((p[1] - t.Y0) * ux - (p[0] - t.X0) * uy) > nua || ra > nua) continue;
                if (ra <= 0.01 || !chiaDai(t) && ++keo > 1) return true;
            }
            return false;
        }

        static double[] Diem(Nhanh n, double s) { return new double[] { s * n.U[0] - n.V * n.U[1], s * n.U[1] + n.V * n.U[0] }; }

        public static bool Trong(List<List<double[]>> vong, double[] p)
        {
            bool k = false;
            foreach (List<double[]> d in vong)
                for (int i = 0, j = d.Count - 1; i < d.Count; j = i++)
                    if ((d[i][1] > p[1]) != (d[j][1] > p[1]) && p[0] < d[i][0] + (p[1] - d[i][1]) * (d[j][0] - d[i][0]) / (d[j][1] - d[i][1])) k = !k;
            return k;
        }

        /// Các hướng tường chính, độ, gộp theo vuông góc: hướng nào có tổng chiều dài từ một phần mười chu vi, cách nhau từ 15°.
        static List<double> Huong(List<List<double[]>> vong)
        {
            List<double[]> canh = new List<double[]>(); // {góc 0..90, dài}
            foreach (List<double[]> d in vong)
                for (int i = 0, j = d.Count - 1; i < d.Count; j = i++)
                {
                    double dai = TinhDoRoi.Cach(d[i], d[j]), g = Math.Atan2(d[i][1] - d[j][1], d[i][0] - d[j][0]) * 180 / Math.PI;
                    if (dai > 1e-6) canh.Add(new double[] { ((Math.Round(g, 6) % 90) + 90) % 90, dai });
                }
            double chuVi = canh.Sum(c => c[1]);
            List<double[]> nhom = new List<double[]>();
            foreach (double[] c in canh.OrderByDescending(c => Math.Round(c[1], 4)).ThenBy(c => c[0]))
            {
                double[] n = nhom.Find(x => { double l = Math.Abs(x[0] - c[0]); return Math.Min(l, 90 - l) < 15; });
                if (n == null) nhom.Add(new double[] { c[0], c[1] }); else n[1] += c[1];
            }
            return nhom.Where(n => n[1] >= 0.1 * chuVi).OrderByDescending(n => Math.Round(n[1], 4)).ThenBy(n => n[0]).Take(3).Select(n => n[0]).ToList();
        }

        /// Các đoạn nằm trong phòng của đường thẳng vuông góc với u tại toạ độ s dọc u: {v0, v1}, v đo theo phương (−uy; ux).
        static List<double[]> Lat(List<List<double[]>> vong, double[] u, double s)
        {
            List<double> v = new List<double>();
            foreach (List<double[]> d in vong)
                for (int i = 0, j = d.Count - 1; i < d.Count; j = i++)
                {
                    double a = d[j][0] * u[0] + d[j][1] * u[1] - s, b = d[i][0] * u[0] + d[i][1] * u[1] - s;
                    if ((a > 0) == (b > 0)) continue;
                    double t = a / (a - b), x = d[j][0] + t * (d[i][0] - d[j][0]), y = d[j][1] + t * (d[i][1] - d[j][1]);
                    v.Add(-x * u[1] + y * u[0]);
                }
            v.Sort();
            List<double[]> kq = new List<double[]>();
            for (int i = 0; i + 1 < v.Count; i += 2) if (v[i + 1] - v[i] > 0.05) kq.Add(new double[] { v[i], v[i + 1] });
            return kq;
        }

        static List<Nhanh> Cat(List<List<double[]>> vong, double[] u)
        {
            double s0 = vong.Min(d => d.Min(p => p[0] * u[0] + p[1] * u[1])), s1 = vong.Max(d => d.Max(p => p[0] * u[0] + p[1] * u[1]));
            int n = Math.Max(1, (int)Math.Round((s1 - s0) / LAT)); double b = (s1 - s0) / n;
            double[] w = { -u[1], u[0] };
            List<List<double[]>> mo = new List<List<double[]>>(), xong = new List<List<double[]>>(); // lát {s, v giữa, rộng}
            for (int i = 0; i < n; i++)
            {
                double s = s0 + (i + 0.5) * b;
                List<List<double[]>> tiep = new List<List<double[]>>();
                foreach (double[] l in Lat(vong, u, s))
                {
                    double v = (l[0] + l[1]) / 2, rong = l[1] - l[0];
                    // Bề rộng là chiều ngắn: đoạn trong phòng đi dọc u qua điểm giữa phải dài hơn lát (lát theo w tại v cho toạ độ −s)
                    double[] doc = Lat(vong, w, v).Find(q => -q[1] <= s && s <= -q[0]);
                    if (doc == null || doc[1] - doc[0] < rong - 1e-6) continue;
                    List<double[]> cu = mo.Find(m => Math.Abs(m[0][1] - v) <= LECH);
                    if (cu == null) cu = new List<double[]>(); else mo.Remove(cu);
                    cu.Add(new double[] { s, v, rong }); tiep.Add(cu);
                }
                xong.AddRange(mo); mo = tiep;
            }
            xong.AddRange(mo);
            return xong.Select(m => new Nhanh { U = u, S0 = m[0][0] - b / 2, S1 = m[m.Count - 1][0] + b / 2, V = Giua(m, 1), W = Giua(m, 2) }).ToList();
        }

        static double Giua(List<double[]> m, int c) { return m.Select(l => l[c]).OrderBy(x => x).ElementAt(m.Count / 2); }

        /// Gộp nhánh thẳng hàng bị chỗ rẽ cắt đôi, rồi bỏ mảnh ngắn hơn bề rộng (hốc cửa, góc phòng).
        static List<Nhanh> Noi(List<Nhanh> ds, List<List<double[]>> vong)
        {
            ds = ds.OrderBy(n => n.S0).ThenBy(n => n.V).ToList();
            for (int i = 0; i < ds.Count; i++)
                for (int j = i + 1; j < ds.Count; j++)
                {
                    Nhanh a = ds[i], b = ds[j];
                    double ho = b.S0 - a.S1;
                    if (Math.Abs(a.V - b.V) > LECH || ho < -1e-6 || ho > NOI || !Trong(vong, Diem(a, a.S1 + ho / 2))) continue;
                    if (Math.Max(a.W, b.W) > 1.5 * Math.Min(a.W, b.W)) continue; // hành lang nối vào sảnh: để hai nhánh
                    bool dai = a.Dai >= b.Dai;
                    a.V = dai ? a.V : b.V; a.W = dai ? a.W : b.W; a.S1 = b.S1;
                    ds.RemoveAt(j); j = i;
                }
            return ds.Where(n => n.Dai >= Math.Max(1, n.W) - 1e-6).ToList();
        }
    }
}
