// Phép tính 17 — quang học đèn sự cố và biển báo: I(θ) theo ba cách, độ rọi trên sàn, bề cao biển, khoảng cách biển. File THUẦN. C# 5.
// Công thức, căn cứ: 01_TRI_THUC_TINH/17_DO_ROI_SU_CO.md mục 4. Toạ độ, chiều dài: m; góc θ: độ, đo từ phương thẳng đứng xuống dưới đèn.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.DoRoi
{
    /// Cường độ sáng của một loại đèn ở chế độ sự cố, coi như đối xứng quanh trục đứng.
    public class QuangDen
    {
        public enum CachI { Bang, CuongDo, QuangThong }
        public CachI Cach;
        public double I0, M = double.NaN;        // cd ngay dưới đèn; số mũ của cos (cách Bang: NaN)
        double[] goc, cd;                        // cách Bang

        /// Số mũ m để I(β/2) = I0/2.
        public static double SoMu(double beta) { return -Math.Log(2) / Math.Log(Math.Cos(beta / 2 * Math.PI / 180)); }

        /// Có I0 (cd) và góc chùm β (độ).
        public static QuangDen TuCuongDo(double i0, double beta) { return new QuangDen { Cach = CachI.CuongDo, I0 = i0, M = SoMu(beta) }; }

        /// Có quang thông Φ (lm) và góc chùm β (độ): Φ = ∫ I0·cos^m θ dΩ trên nửa cầu dưới = 2π·I0/(m + 1).
        public static QuangDen TuQuangThong(double phi, double beta)
        {
            double m = SoMu(beta);
            return new QuangDen { Cach = CachI.QuangThong, I0 = (m + 1) * phi / (2 * Math.PI), M = m };
        }

        /// Bảng của hãng "0:120; 30:100; 60:40" (góc độ : cường độ cd), nội suy thẳng, quá góc cuối coi như không có sáng. Sai ⇒ null + lý do.
        public static QuangDen TuBang(string s, out string loi)
        {
            List<double> g = new List<double>(), c = new List<double>();
            foreach (string cap in (s ?? "").Split(';'))
            {
                if (cap.Trim().Length == 0) continue;
                string[] o = cap.Split(':'); string l1 = "", l2 = "";
                double a = o.Length == 2 ? SoVn.DocO(o[0], "°", out l1) : double.NaN, i = o.Length == 2 ? SoVn.DocO(o[1], "cd", out l2) : double.NaN;
                if (!(a >= 0 && a <= 90) || !(i >= 0) || l1.Length + l2.Length > 0) { loi = "\"" + cap.Trim() + "\" không phải \"góc 0 – 90 : cường độ cd\""; return null; }
                if (g.Count > 0 && a <= g[g.Count - 1]) { loi = "các góc phải tăng dần, sai ở \"" + cap.Trim() + "\""; return null; }
                g.Add(a); c.Add(i);
            }
            loi = g.Count < 2 ? "cần từ hai cặp \"góc:cường độ\" trở lên, cách nhau bằng dấu ;" : g[0] != 0 ? "phải bắt đầu từ góc 0 (ngay dưới đèn)" : c.TrueForAll(x => x == 0) ? "mọi cường độ đều bằng 0" : "";
            return loi.Length > 0 ? null : new QuangDen { Cach = CachI.Bang, I0 = c[0], goc = g.ToArray(), cd = c.ToArray() };
        }

        /// Bảng chưa tới 90° mà cường độ ở góc cuối còn khác 0: phần ngoài bảng đang coi là 0, chưa phải số của hãng.
        public bool ThieuGoc { get { return Cach == CachI.Bang && GocCuoi < 90 && cd[cd.Length - 1] > 0; } }
        public double GocCuoi { get { return Cach == CachI.Bang ? goc[goc.Length - 1] : 90; } }

        /// I (cd) ở hướng có cos θ = c.
        public double I(double c)
        {
            if (Cach != CachI.Bang) return c <= 0 ? 0 : I0 * Math.Pow(c, M);
            double t = Math.Acos(Math.Max(-1, Math.Min(1, c))) * 180 / Math.PI;
            if (t > goc[goc.Length - 1] + 1e-9) return 0;
            int k = 1; while (k < goc.Length - 1 && t > goc[k]) k++;
            return cd[k - 1] + (cd[k] - cd[k - 1]) * Math.Min(1, (t - goc[k - 1]) / (goc[k] - goc[k - 1]));
        }

        /// I lớn nhất trong khoảng góc θ từ a tới b (độ).
        public double IMax(double a, double b)
        {
            double m = Math.Max(I(Math.Cos(a * Math.PI / 180)), I(Math.Cos(b * Math.PI / 180)));
            if (Cach == CachI.Bang) for (int k = 0; k < goc.Length; k++) if (goc[k] >= a && goc[k] <= b) m = Math.Max(m, cd[k]);
            return m;
        }
    }

    /// Một đèn đem tính: vị trí (m), cao so với sàn (m), quang học.
    public class DenTinh { public double X, Y, H; public QuangDen Q; }

    public static class TinhDoRoi
    {
        /// Tổng độ rọi (lux) tại (x, y) của mọi đèn không bị chắn. thay(i, x, y): đèn thứ i có thấy điểm đó không; null = không có vách.
        public static double Tong(IList<DenTinh> den, double mf, Func<int, double, double, bool> thay, double x, double y)
        {
            double e = 0;
            for (int i = 0; i < den.Count; i++) if (thay == null || thay(i, x, y)) e += E(den[i].Q, den[i].H, x - den[i].X, y - den[i].Y, mf);
            return e;
        }

        /// E (lux) trên mặt sàn ngang do một đèn cao h, cách theo phương ngang (dx, dy): I(θ)·cosθ·MF/D².
        public static double E(QuangDen q, double h, double dx, double dy, double mf)
        {
            double d2 = h * h + dx * dx + dy * dy, c = h / Math.Sqrt(d2);
            return q.I(c) * c * mf / d2;
        }

        /// Bề cao nhỏ nhất của biển (m), 5.2.7: h = L/Z.
        public static double CaoBien(double l, double z) { return l / z; }

        /// Khoảng hở lớn nhất phải vượt khi đi qua hết các biển (cạnh dài nhất của cây nối ngắn nhất). Dưới hai biển ⇒ 0. doan: {i, j} của khoảng đó.
        /// tu(a): hàm đo từ a tới một điểm (vd TimDuong.QuangDuong); null = đo thẳng.
        public static double KhoangCachBien(List<double[]> b, out int[] doan, Func<double[], Func<double[], double>> tu = null)
        {
            doan = null; double lon = 0; int n = b.Count;
            double[] gan = new double[n]; int[] truoc = new int[n]; bool[] xong = new bool[n];
            for (int i = 0; i < n; i++) gan[i] = i == 0 ? 0 : double.MaxValue;
            for (int l = 0; l < n; l++)
            {
                int c = -1; for (int i = 0; i < n; i++) if (!xong[i] && (c < 0 || gan[i] < gan[c])) c = i;
                xong[c] = true;
                if (l > 0 && gan[c] > lon) { lon = gan[c]; doan = new int[] { truoc[c], c }; }
                Func<double[], double> do_ = tu == null ? x => Cach(x, b[c]) : tu(b[c]);
                for (int i = 0; i < n; i++) if (!xong[i]) { double d = do_(b[i]); if (d < gan[i]) { gan[i] = d; truoc[i] = c; } }
            }
            return lon;
        }

        public static double Cach(double[] a, double[] b) { return Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1])); }

        /// Làm tròn về phía bất lợi: số in ra cũng là số đem so với ngưỡng ("phải ≥" thì xuống, "phải ≤" thì lên).
        public static double Xuong(double x, int le) { double m = Math.Pow(10, le); return Math.Floor(x * m + 1e-7) / m; }
        public static double Len(double x, int le) { double m = Math.Pow(10, le); return Math.Ceiling(x * m - 1e-7) / m; }

        /// So toạ độ, để kết quả không phụ thuộc thứ tự phần tử được đưa vào.
        public static int SoDiem(double[] a, double[] b) { int s = a[0].CompareTo(b[0]); return s != 0 ? s : a[1].CompareTo(b[1]); }
    }
}
