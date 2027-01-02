// Lõi thuần của thao tác spec "binh" (số bình, số kệ) và "duong_thoat" (nắn tuyến, chỗ đặt mũi tên): 07_CAD/09_PCCC/09_BINH_THOAT_NAN/cad/. Không có trị số quy chuẩn nào ở đây, mọi trị số do người gọi đưa vào. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.TinhToan.Binh
{
    /// Một gian phòng hay hành lang: DinhMuc = m² nhiều nhất cho một bình theo mức nguy hiểm của nó; Cum = số của khu thông nhau (khu bị ngăn không có lối qua lại thì số khác).
    public class KhuBinh { public string Ten = ""; public double M2, DinhMuc; public int Cum; }
    /// Một khu thông nhau: Tinh = số bình theo diện tích chưa làm tròn, So = đã làm tròn lên và đủ số ít nhất của tầng, Ke = số chỗ đặt.
    public class CumBinh { public int Cum, So, DuTru, Ke; public double M2, Tinh; }

    public static class TinhBinh
    {
        const double XE = 1e-6;

        /// it bình mỗi tầng, tầng dưới nho m² thì itNho; duTru %, làm tròn lên, dồn vào khu lớn nhất; moiKe bình một chỗ.
        public static List<CumBinh> Dem(List<KhuBinh> khu, double duTru, int moiKe, int it, int itNho, double nho)
        {
            if (moiKe < 1 || duTru < 0 || khu.Count == 0 || khu.Exists(k => !(k.DinhMuc > 0))) throw new ArgumentException("số bình: cần ít nhất một khu có định mức, số bình mỗi kệ từ 1, dự trữ từ 0 %");
            List<CumBinh> ds = khu.GroupBy(k => k.Cum).OrderBy(x => x.Key).Select(x => new CumBinh { Cum = x.Key, M2 = x.Sum(k => k.M2), Tinh = x.Sum(k => k.M2 / k.DinhMuc) }).ToList();
            foreach (CumBinh c in ds) c.So = Math.Max(1, (int)Math.Ceiling(c.Tinh - XE));
            CumBinh lon = ds.OrderByDescending(c => c.M2).First();
            lon.So += Math.Max(0, (ds.Sum(c => c.M2) < nho ? itNho : it) - ds.Sum(c => c.So));
            lon.DuTru = (int)Math.Ceiling(ds.Sum(c => c.So) * duTru / 100 - XE);
            foreach (CumBinh c in ds) c.Ke = (c.So + c.DuTru + moiKe - 1) / moiKe;
            return ds;
        }

        static double Cach(double[] a, double[] b) { return Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1])); }
        public static double Dai(List<double[]> p) { return Enumerable.Range(0, Math.Max(0, p.Count - 1)).Sum(i => Cach(p[i], p[i + 1])); }

        /// Giao của hai đường thẳng a-b, c-d; null = gần song song (dưới 30 độ).
        static double[] Giao(double[] a, double[] b, double[] c, double[] d)
        {
            double ux = b[0] - a[0], uy = b[1] - a[1], vx = d[0] - c[0], vy = d[1] - c[1], m = ux * vy - uy * vx;
            if (Math.Abs(m) < 0.5 * Cach(a, b) * Cach(c, d) + 1e-9) return null;
            double t = ((c[0] - a[0]) * vy - (c[1] - a[1]) * vx) / m; return new double[] { a[0] + ux * t, a[1] + uy * t };
        }

        /// Nắn tuyến cho giống nét kỹ sư vẽ: hai đoạn dài nối nhau bằng đoạn chéo ngắn thì kéo thành một góc; đầu tuyến (cửa, chỗ xa nhất) đi vuông góc vào đoạn kế;
        /// đoạn lệch phương ngang, đứng dưới 5 độ thì đặt cho thẳng. Chỗ nào nắn xong mà không đi thẳng được (thang = false) thì để nguyên. Hai đầu không đổi.
        public static List<double[]> Nan(List<double[]> tuyen, Func<double[], double[], bool> thang)
        {
            const double CHEO = 2, DAU = 2.5; List<double[]> p = tuyen.Select(q => new double[] { q[0], q[1] }).ToList();
            for (int i = 1; i + 2 < p.Count; i++)
            {
                if (Cach(p[i], p[i + 1]) > CHEO) continue;
                double[] x = Giao(p[i - 1], p[i], p[i + 1], p[i + 2]);
                if (x == null || Cach(x, p[i]) > CHEO || Cach(x, p[i + 1]) > CHEO || !thang(p[i - 1], x) || !thang(x, p[i + 2])) continue;
                p[i] = x; p.RemoveAt(i + 1);
            }
            for (int lan = 0; lan < 2; lan++, p.Reverse())
            {
                if (p.Count < 3) continue;
                double[] a = p[0], b = p[1], c = p[2]; double l = Cach(b, c), ux = (c[0] - b[0]) / l, uy = (c[1] - b[1]) / l, s = (a[0] - b[0]) * ux + (a[1] - b[1]) * uy;
                double[] chan = { b[0] + ux * s, b[1] + uy * s }; double cao = Cach(a, chan);
                if (Math.Abs(s) > 0.05 && Math.Abs(s) < DAU && s < l - 0.3 && cao > 0.2 && cao <= DAU && thang(a, chan) && thang(chan, c)) p[1] = chan;
            }
            for (int i = 0; i + 1 < p.Count; i++)
                foreach (int k in new int[] { 0, 1 })
                {
                    double lech = Math.Abs(p[i][k] - p[i + 1][k]); if (lech < 1e-9 || lech > 0.087 * Cach(p[i], p[i + 1])) continue;
                    int doi = i + 1 < p.Count - 1 ? i + 1 : i > 0 ? i : -1; if (doi < 0) continue;
                    double[] cu = p[doi], moi = { cu[0], cu[1] }; moi[k] = p[doi == i ? i + 1 : i][k];
                    if (thang(p[doi - 1], moi) && thang(moi, p[doi + 1])) p[doi] = moi;
                }
            for (int i = p.Count - 2; i > 0; i--)
                if (Cach(p[i - 1], p[i]) < 0.02 || Cach(p[i], p[i + 1]) < 0.02 || Math.Abs((p[i][0] - p[i - 1][0]) * (p[i + 1][1] - p[i][1]) - (p[i][1] - p[i - 1][1]) * (p[i + 1][0] - p[i][0])) < 0.01 * Cach(p[i - 1], p[i]) * Cach(p[i], p[i + 1])) p.RemoveAt(i);
            return p;
        }

        /// Đặt các đoạn chạy dọc hành lang vào đúng giữa hành lang (tuyến dò theo ô nên lệch tới nửa ô, hành lang xiên thì lệch phương). ho(x, y, dx, dy): m trống từ điểm theo hướng đó.
        /// Chỉ xét đoạn dài từ 2 m, không chạm hai đầu tuyến, ở chỗ rộng không quá rong m. Hai đầu không đổi; nắn xong mà có đoạn không đi thẳng được thì trả tuyến cũ.
        public static List<double[]> CanGiua(List<double[]> p, double rong, Func<double, double, double, double, double> ho, Func<double[], double[], bool> thang)
        {
            List<double[][]> d = new List<double[][]>(); bool[] moi = new bool[Math.Max(0, p.Count - 1)];
            for (int i = 0; i + 1 < p.Count; i++)
            {
                double l = Cach(p[i], p[i + 1]), ux = (p[i + 1][0] - p[i][0]) / l, uy = (p[i + 1][1] - p[i][1]) / l; d.Add(new double[][] { p[i], p[i + 1] }); if (i == 0 || i == p.Count - 2 || l < 2) continue;
                List<double[]> giua = new List<double[]>();
                foreach (double s in new double[] { 0.15, 0.85 })
                {
                    double x = p[i][0] + ux * l * s, y = p[i][1] + uy * l * s, trai = ho(x, y, -uy, ux), phai = ho(x, y, uy, -ux), e = (trai - phai) / 2; if (trai + phai > rong || Math.Abs(e) > 0.6) break; giua.Add(new double[] { x - uy * e, y + ux * e });
                }
                if (giua.Count == 2) { d[i] = giua.ToArray(); moi[i] = true; }
            }
            if (!moi.Any(x => x)) return p;
            List<double[]> kq = new List<double[]> { p[0] };
            for (int i = 1; i + 1 < p.Count; i++)
            {
                double[] q = p[i]; if (moi[i - 1] || moi[i]) { q = Giao(d[i - 1][0], d[i - 1][1], d[i][0], d[i][1]); if (q == null) { double[][] c = d[moi[i] ? i : i - 1]; double l = Cach(c[0], c[1]), ux = (c[1][0] - c[0][0]) / l, uy = (c[1][1] - c[0][1]) / l, s = (p[i][0] - c[0][0]) * ux + (p[i][1] - c[0][1]) * uy; q = new double[] { c[0][0] + ux * s, c[0][1] + uy * s }; } }
                if (Cach(q, p[i]) > 1) return p; kq.Add(q);
            }
            kq.Add(p[p.Count - 1]); return Enumerable.Range(0, kq.Count - 1).All(i => Cach(kq[i], kq[i + 1]) > 0.02 && thang(kq[i], kq[i + 1])) ? kq : p;
        }

        /// Chỗ gần q nhất trên nét gãy p: {x, y, m}.
        public static double[] GanNhat(List<double[]> p, double[] q)
        {
            double[] kq = null;
            for (int i = 0; i + 1 < p.Count; i++)
            {
                double dx = p[i + 1][0] - p[i][0], dy = p[i + 1][1] - p[i][1], t = Math.Max(0, Math.Min(1, ((q[0] - p[i][0]) * dx + (q[1] - p[i][1]) * dy) / Math.Max(1e-12, dx * dx + dy * dy))); double[] x = { p[i][0] + dx * t, p[i][1] + dy * t, 0 }; x[2] = Cach(x, q);
                if (kq == null || x[2] < kq[2]) kq = x;
            }
            return kq;
        }

        /// Chỗ đặt mũi tên dọc tuyến: {x, y, ux, uy} giữa mũi tên và hướng đi, không mũi tên nào vắt qua chỗ gãy. Đoạn nào đủ dài cũng có mũi tên; tuyến ngắn thì một mũi tên ở đoạn dài nhất.
        public static List<double[]> MuiTen(List<double[]> p, double dai, double cach)
        {
            List<double[]> kq = new List<double[]>();
            for (int vong = 0; vong < 2 && kq.Count == 0; vong++)
                for (int i = 0; i + 1 < p.Count; i++)
                {
                    double l = Cach(p[i], p[i + 1]); if (vong == 0 ? l < dai + 0.1 : l < 0.5 * dai || Enumerable.Range(0, p.Count - 1).Any(j => Cach(p[j], p[j + 1]) > l + 1e-9)) continue;
                    int n = Math.Max(1, (int)Math.Round(l / cach)); double ux = (p[i + 1][0] - p[i][0]) / l, uy = (p[i + 1][1] - p[i][1]) / l;
                    for (int k = 0; k < n; k++) { double s = l * (k + 0.5) / n; kq.Add(new double[] { p[i][0] + ux * s, p[i][1] + uy * s, ux, uy }); }
                }
            return kq;
        }
    }
}
