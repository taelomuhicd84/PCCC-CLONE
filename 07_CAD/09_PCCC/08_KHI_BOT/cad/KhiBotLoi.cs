// Lõi thuần (không AutoCAD) của thao tác spec "khi_bot": xếp đầu báo thành cặp nhiệt + khói thuộc hai nhóm, thứ tự đi dây lồng nhau, kiểm mỗi điểm đủ hai đầu, tìm lối dây.
// Mọi toạ độ là mét. Ca thử: 07_CAD/04_KIEM_THU/ca_khi_bot.ps1 (biên dịch riêng tệp này). C# 5.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.KhiBot
{
    public static class KhiBotLoi
    {
        public static double Cach(double[] a, double[] b) { return Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1])); }

        /// Từ lưới đầu nhiệt ra cặp {xNhiệt, yNhiệt, xKhói, yKhói} theo thứ tự đi dây: hàng chạy theo phương goc (rad), đi rắn, bắt đầu ở góc gần vao nhất.
        /// Đầu khói cách đầu nhiệt lech về phía vuông góc hàng, đổi phía sau mỗi hàng: hai dây đi rắn lồng vào nhau, không cắt nhau, và hai hàng ngoài cùng quay khói vào giữa phòng khi số hàng chẵn.
        /// Một hàng thì hai đầu dịch đều hai bên tim. dat(x, y, khoi) = chỗ đó đặt được; khói không đặt được thì thử phía kia rồi dọc hàng; hết chỗ thì bỏ trống (NaN).
        public static List<double[]> XepCap(List<double[]> luoi, double goc, double lech, double[] vao, Func<double, double, bool, bool> dat)
        {
            double c = Math.Cos(goc), s = Math.Sin(goc);
            Func<double[], double[]> doi = p => new double[] { p[0] * c + p[1] * s, -p[0] * s + p[1] * c }, ve = p => new double[] { p[0] * c - p[1] * s, p[0] * s + p[1] * c };
            List<List<double[]>> hang = new List<List<double[]>>();
            foreach (double[] p in luoi.Select(doi).OrderBy(p => p[1])) { List<double[]> h = hang.LastOrDefault(); if (h != null && p[1] - h[0][1] < 0.6) h.Add(p); else hang.Add(new List<double[]> { p }); }
            if (hang.Count == 0) return new List<double[]>();
            hang = hang.Select(h => h.OrderBy(p => p[0]).ToList()).ToList();
            double[] v = doi(vao); Func<double[], double> xa = p => Cach(p, v);
            if (Math.Min(xa(hang[hang.Count - 1][0]), xa(hang[hang.Count - 1].Last())) < Math.Min(xa(hang[0][0]), xa(hang[0].Last()))) hang.Reverse();
            bool nguoc = xa(hang[0].Last()) < xa(hang[0][0]); int len = hang.Count > 1 && hang[1][0][1] < hang[0][0][1] ? -1 : 1;
            List<double[]> kq = new List<double[]>();
            for (int j = 0; j < hang.Count; j++, nguoc = !nguoc)
            {
                if (nguoc) hang[j].Reverse();
                double phia = (j % 2 == 0 ? len : -len) * lech;
                foreach (double[] p in hang[j])
                {
                    double[] n = p, k = null;
                    if (hang.Count == 1) // phòng hẹp: cả cặp quanh tim phòng
                    {
                        double[] a = { p[0], p[1] - lech / 2 }, b = { p[0], p[1] + lech / 2 }, wa = ve(a), wb = ve(b);
                        if (dat(wa[0], wa[1], false) && dat(wb[0], wb[1], true)) { n = a; k = b; }
                    }
                    if (k == null)
                        k = new double[][] { new double[] { p[0], p[1] + phia }, new double[] { p[0], p[1] - phia }, new double[] { p[0] + lech, p[1] }, new double[] { p[0] - lech, p[1] } }
                            .FirstOrDefault(q => { double[] w = ve(q); return dat(w[0], w[1], true); });
                    double[] wn = ve(n), wk = k == null ? new double[] { double.NaN, double.NaN } : ve(k);
                    kq.Add(new double[] { wn[0], wn[1], wk[0], wk[1] });
                }
            }
            return kq;
        }

        /// Dời đầu p ra khỏi cột, chữ: chỗ gần nhất trong xa m mà dat = true và không cách đầu kề nào (ke: đầu trước đây trong bước s) quá s. null = hết chỗ.
        public static double[] Doi(double[] p, List<double[]> khac, double s, double xa, Func<double, double, bool> dat)
        {
            if (dat(p[0], p[1])) return p;
            List<double[]> ke = khac.Where(q => Cach(p, q) > 1e-6 && Cach(p, q) <= s + 0.01).ToList();
            for (double r = 0.1; r <= xa + 1e-9; r += 0.1)
                for (int k = 0; k < 16; k++)
                {
                    double[] q = { p[0] + r * Math.Cos(k * Math.PI / 8), p[1] + r * Math.Sin(k * Math.PI / 8) };
                    if (dat(q[0], q[1]) && ke.All(t => Cach(q, t) <= s + 0.01)) return q;
                }
            return null;
        }

        /// Điểm của mau không đủ HAI đầu thuộc hai nhóm: xa mọi đầu nhiệt quá rNhiet hoặc xa mọi đầu khói quá rKhoi.
        public static List<double[]> ThieuHaiDau(IEnumerable<double[]> mau, List<double[]> nhiet, double rNhiet, List<double[]> khoi, double rKhoi)
        {
            return mau.Where(p => !nhiet.Exists(q => Cach(p, q) <= rNhiet + 1e-6) || !khoi.Exists(q => Cach(p, q) <= rKhoi + 1e-6)).ToList();
        }

        /// Lối dây vuông góc từ a tới b trong hệ trục xoay goc: thẳng, chữ L, chữ Z, chữ U (vòng ra ngoài tới 1 m). phat(p, q) = điểm phạt của một đoạn; cộng chiều dài và 0,5 m mỗi chỗ gãy.
        public static List<double[]> Di(double[] a, double[] b, double goc, Func<double[], double[], double> phat, out double diem)
        {
            double c = Math.Cos(goc), s = Math.Sin(goc);
            Func<double[], double[]> doi = p => new double[] { p[0] * c + p[1] * s, -p[0] * s + p[1] * c }, ve = p => new double[] { p[0] * c - p[1] * s, p[0] * s + p[1] * c };
            double[] u = doi(a), v = doi(b); List<List<double[]>> thu = new List<List<double[]>>();
            Func<double, double, List<double>> giua = (p, q) =>
            {
                List<double> d = Enumerable.Range(1, 9).Select(i => p + (q - p) * i / 10).ToList();
                foreach (double r in new double[] { 0.3, 0.45, 0.7, 1 }) { d.Add(Math.Min(p, q) - r); d.Add(Math.Max(p, q) + r); }
                return d;
            };
            if (Math.Abs(u[0] - v[0]) < 0.02 || Math.Abs(u[1] - v[1]) < 0.02) thu.Add(new List<double[]> { u, v });
            else { thu.Add(new List<double[]> { u, new double[] { v[0], u[1] }, v }); thu.Add(new List<double[]> { u, new double[] { u[0], v[1] }, v }); }
            foreach (double x in giua(u[0], v[0])) if (Math.Abs(u[1] - v[1]) > 0.02) thu.Add(new List<double[]> { u, new double[] { x, u[1] }, new double[] { x, v[1] }, v });
            foreach (double y in giua(u[1], v[1])) if (Math.Abs(u[0] - v[0]) > 0.02) thu.Add(new List<double[]> { u, new double[] { u[0], y }, new double[] { v[0], y }, v });
            List<double[]> tot = null; diem = double.MaxValue;
            foreach (List<double[]> l in thu)
            {
                List<double[]> w = l.Select(ve).ToList(); double d = 0.5 * (w.Count - 2);
                for (int i = 0; i + 1 < w.Count && d < diem; i++) d += Cach(w[i], w[i + 1]) + phat(w[i], w[i + 1]);
                if (d < diem - 1e-9) { diem = d; tot = w; }
            }
            return tot;
        }

        /// Hai đoạn cắt nhau ở giữa (chạm đầu không tính).
        public static bool Cat(double[] a, double[] b, double[] c, double[] d)
        {
            Func<double[], double[], double[], double> f = (p, q, r) => (q[0] - p[0]) * (r[1] - p[1]) - (q[1] - p[1]) * (r[0] - p[0]);
            return f(a, b, c) * f(a, b, d) < -1e-9 && f(c, d, a) * f(c, d, b) < -1e-9;
        }

        /// Góc (rad, trong (-45°; 45°]) của cạnh dài nhất: trục chính của phòng.
        public static double GocChinh(List<double[]> bien)
        {
            double dai = 0, goc = 0;
            for (int i = 0; i < bien.Count; i++) { double[] a = bien[i], b = bien[(i + 1) % bien.Count]; double l = Cach(a, b); if (l > dai + 1e-6) { dai = l; goc = Math.Atan2(b[1] - a[1], b[0] - a[0]); } }
            while (goc > Math.PI / 4 + 1e-9) goc -= Math.PI / 2; while (goc <= -Math.PI / 4 + 1e-9) goc += Math.PI / 2;
            return Math.Abs(goc) < 0.0175 ? 0 : goc;
        }
    }
}
