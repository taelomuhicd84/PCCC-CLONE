// Phép tính 13 hút khói — chia gian phòng lớn hơn 3.000 m² thành các vùng khói theo QCVN 06 D.7, D.4 b. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class VungKhoiHk
    {
        const int COT_MIN = 3;                                          // quy ước: từng ấy cột thẳng hàng mới là một trục cột
        const double COT_LECH = 0.3;                                    // m

        /// Phòng không quá ngưỡng ⇒ trả chính nó. cot: tâm cột, m cục bộ. Đường cắt đi vuông góc nhà, mỗi lần chia đôi số vùng, dời về trục cột gần nhất khi hai bên vẫn đủ nhỏ; trong các cách chia lấy cách có vùng dài nhất ít dẹt nhất.
        public static List<VungTd> Chia(VungTd v, List<double[]> cot, ref int so, out bool theoCot)
        {
            double max = HangSo.So(PhienHutKhoi.DU_LIEU, "vung_khoi_max");
            int n = (int)Math.Ceiling(v.V.A / max - 1e-9);
            theoCot = false;
            if (n < 2 || v.V.HanhLang()) return new List<VungTd> { v };
            double g = Phuong(v.V.Bien);
            List<double[]> trong = cot.FindAll(p => DungTuyenHk.TrongDaGiac(v.V.Bien, p[0], p[1])).ConvertAll(p => Quay(p, -g));
            Mieng goc = new Mieng { V = new List<List<double[]>> { v.V.Bien }.Concat(v.V.Lo).Select(b => b.ConvertAll(p => Quay(p, -g))).ToList() };
            double[][] truc = { TrucCot(trong, 0), TrucCot(trong, 1) };
            List<Mieng> manh = Cat(goc, n, max, truc);
            theoCot = manh.TrueForAll(m => m.TheoCot);
            List<VungTd> kq = new List<VungTd>();
            foreach (Mieng m in manh.OrderBy(m => Math.Round(m.Hop()[0], 1)).ThenBy(m => Math.Round(m.Hop()[1], 1)))
            {
                string ten = v.Ten + " K" + (++so);
                VungHk h = new VungHk { Bien = m.V[0].ConvertAll(p => Quay(p, g)), Lo = m.V.Skip(1).Select(b => b.ConvertAll(p => Quay(p, g))).ToList(), A = m.A() };
                h.Ts = PhienHutKhoi.ChepO(v.V.Ts, ThamSoHk.TaoVung(ten, h.A));
                ThamSo a = Hk.Tim(h.Ts, "HK_VA"), t = Hk.Tim(h.Ts, "HK_VTEN"), sm = Hk.Tim(h.Ts, "HK_VN");
                a.GiaTri = a.GiaTriMacDinh = SoVn.Viet(h.A, 2); t.GiaTri = t.GiaTriMacDinh = ten; t.Nguon = NguonSo.BanVe;
                if (sm.Nguon == NguonSo.Nhap) sm.GiaTri = Math.Ceiling(sm.So() / manh.Count).ToString("F0", System.Globalization.CultureInfo.InvariantCulture); // số miệng gõ cho cả phòng
                Predicate<double[]> giap = p => PhanLoaiHk.ToiRanh(h, p) <= 0.01;
                VungTd k = new VungTd { V = h, Ten = ten, Dai = v.Dai, Rong = v.Rong, Bat = v.Bat, Tang = v.Tang, TangCuoi = v.TangCuoi, Loai = v.Loai, Hut = v.Hut, LyDo = v.LyDo, Dieu = v.Dieu, XemLai = v.XemLai, Phun = v.Phun, BaoKhoi = v.BaoKhoi,
                    ChoNgoai = v.ChoNgoai.FindAll(giap), TuongNgoai = v.TuongNgoai.FindAll(giap), Khoi = so };
                k.GiapNgoai = v.GiapNgoai && (v.ChoNgoai.Count == 0 || k.ChoNgoai.Count > 0);
                foreach (double[] c in m.Duong) { double[] p = Quay(c, g), q = Quay(new double[] { c[2], c[3] }, g); k.DuongCat.Add(new double[] { p[0], p[1], q[0], q[1] }); }
                kq.Add(k);
            }
            return kq;
        }

        /// Phương nhà (rad, từ -45° tới 45°): theo cạnh dài nhất.
        internal static double Phuong(List<double[]> bien)
        {
            double g = 0, dai = 0;
            for (int i = 0, j = bien.Count - 1; i < bien.Count; j = i++)
            {
                double l = DungTuyenHk.Cach(bien[i][0], bien[i][1], bien[j][0], bien[j][1]);
                if (l > dai + 1e-6) { dai = l; g = Math.IEEERemainder(Math.Atan2(bien[i][1] - bien[j][1], bien[i][0] - bien[j][0]), Math.PI / 2); }
            }
            return g;
        }

        /// Một mảnh trong hệ trục của nhà: V[0] đường bao, còn lại là lỗ. Duong: {x1, y1, x2, y2} các đường cắt mà mảnh này đứng phía nhỏ.
        class Mieng
        {
            public List<List<double[]>> V; public List<double[]> Duong = new List<double[]>(); public bool TheoCot = true;
            public double A() { return DienTich(V[0]) - V.Skip(1).Sum(l => DienTich(l)); }
            public double[] Hop() { return new double[] { V[0].Min(p => p[0]), V[0].Min(p => p[1]), V[0].Max(p => p[0]), V[0].Max(p => p[1]) }; }
            public double Det() { double[] h = Hop(); double a = h[2] - h[0], b = h[3] - h[1]; return Math.Max(a, b) / Math.Max(1e-6, Math.Min(a, b)); }
            /// Phần có toạ độ trục d nhỏ hơn (lớn hơn) x.
            public Mieng Nua(int d, double x, bool nho)
            {
                List<List<double[]>> v = V.Select(b => Xen(b, d, x, nho)).ToList();
                return new Mieng { V = v.Where((b, i) => i == 0 || b.Count > 2 && DienTich(b) > 1e-6).ToList() };
            }
        }

        static List<Mieng> Cat(Mieng m, int n, double max, double[][] truc)
        {
            if (n < 2) return new List<Mieng> { m };
            List<Mieng> tot = null; double a = m.A(), diem = double.MaxValue; int k = n / 2;
            for (int d = 0; d < 2; d++)
            {
                double lo = m.Hop()[d], hi = m.Hop()[d + 2], x0 = lo, x1 = hi;
                for (int i = 0; i < 50; i++) { double x = (x0 + x1) / 2; if (m.Nua(d, x, true).A() < a * k / n) x0 = x; else x1 = x; }
                Predicate<double> du = x => x > lo + 1 && x < hi - 1 && m.Nua(d, x, true).A() <= k * max + 1e-6 && m.Nua(d, x, false).A() <= (n - k) * max + 1e-6;
                double[] gan = truc[d].Where(x => du(x)).OrderBy(x => Math.Abs(x - x0)).Take(1).ToArray();
                double cat = gan.Length > 0 ? gan[0] : x0;
                Mieng nho = m.Nua(d, cat, true), lon = m.Nua(d, cat, false);
                if (nho.V[0].Count < 3 || lon.V[0].Count < 3) continue;
                List<Mieng> ds = Cat(nho, k, max, truc).Concat(Cat(lon, n - k, max, truc)).ToList();
                if (gan.Length == 0) ds.ForEach(x => x.TheoCot = false);
                double det = ds.Max(x => x.Det());
                if (det >= diem - 1e-6) continue;
                diem = det; tot = ds;
                for (int i = 0, j = nho.V[0].Count - 1; i < nho.V[0].Count; j = i++)
                {
                    double[] p = nho.V[0][j], q = nho.V[0][i];
                    if (Math.Abs(p[d] - cat) < 1e-6 && Math.Abs(q[d] - cat) < 1e-6 && Math.Abs(p[1 - d] - q[1 - d]) > 0.01) ds[0].Duong.Add(new double[] { p[0], p[1], q[0], q[1] });
                }
            }
            return tot ?? new List<Mieng> { m };
        }

        /// Cắt đa giác bằng đường toạ độ d = x. shortcut: phòng lõm cắt ngang hai cánh thì hai phần dính nhau bằng cạnh trùng, diện tích vẫn đúng; cần tách rời thì thay phép cắt đa giác.
        static List<double[]> Xen(List<double[]> b, int d, double x, bool nho)
        {
            List<double[]> kq = new List<double[]>();
            for (int i = 0, j = b.Count - 1; i < b.Count; j = i++)
            {
                double[] p = b[j], q = b[i];
                bool tp = nho ? p[d] <= x : p[d] >= x, tq = nho ? q[d] <= x : q[d] >= x;
                if (tp != tq) { double[] c = new double[2]; c[d] = x; c[1 - d] = p[1 - d] + (x - p[d]) * (q[1 - d] - p[1 - d]) / (q[d] - p[d]); kq.Add(c); }
                if (tq) kq.Add(q);
            }
            return kq.Where((p, i) => DungTuyenHk.Cach(p[0], p[1], kq[(i + 1) % kq.Count][0], kq[(i + 1) % kq.Count][1]) > 1e-6).ToList();
        }

        /// Toạ độ d của các hàng có từ COT_MIN cột.
        internal static double[] TrucCot(List<double[]> cot, int d)
        {
            List<double> x = cot.Select(p => p[d]).OrderBy(y => y).ToList(), kq = new List<double>();
            for (int i = 0, j; i < x.Count; i = j)
            {
                for (j = i + 1; j < x.Count && x[j] - x[j - 1] <= COT_LECH; j++) { }
                if (j - i >= COT_MIN) kq.Add((x[i] + x[j - 1]) / 2);
            }
            return kq.ToArray();
        }

        static double DienTich(List<double[]> d) { double s = 0; for (int i = 0, j = d.Count - 1; i < d.Count; j = i++) s += (d[j][0] - d[0][0]) * (d[i][1] - d[0][1]) - (d[i][0] - d[0][0]) * (d[j][1] - d[0][1]); return Math.Abs(s) / 2; }
        internal static double[] Quay(double[] p, double g) { double c = Math.Cos(g), s = Math.Sin(g); return new double[] { p[0] * c - p[1] * s, p[0] * s + p[1] * c }; }
    }
}
