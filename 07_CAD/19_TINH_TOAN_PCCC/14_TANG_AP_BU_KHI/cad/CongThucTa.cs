// Phép tính 14 tăng áp – bù khí — công thức (01_TRI_THUC_TINH/14_TANG_AP_BU_KHI.md mục 4). File THUẦN, không giữ trạng thái. C# 5.
using System;

namespace TKPCCC.TinhToan.TangAp
{
    public static class CongThucTa
    {
        public const double G = 9.81;                                   // m/s²
        public const double C_DEM = 0.827;                              // hệ số của bảng tính mẫu cho phòng đệm (I.2, I.3)
        public const double CHU_VI_DON = 5.6, CHU_VI_DOI = 9.2;         // m, chiều dài khe của cửa chuẩn 2 x 0,8 và 2 x 1,6 ứng với khe đã cho (bảng tính mẫu, theo EN Bảng A.3)

        static double H(string khoa) { return HangSo.So(PhienTangAp.DU_LIEU, khoa); }
        public static double C { get { return H("c_khe"); } }

        /// Q = C·Ae·√ΔP (m³/s; m²; Pa).
        public static double Khe(double c, double ae, double dp) { return c * ae * Math.Sqrt(dp); }
        /// ΔP giữ được khi Q thoát qua diện tích a (Pa).
        public static double ApDu(double q, double a) { double x = q / (C * a); return x * x; }
        /// Ae = (1/A1² + 1/A2²)^(−1/2): hai khe nối tiếp.
        public static double NoiTiep(double a1, double a2) { return 1 / Math.Sqrt(1 / (a1 * a1) + 1 / (a2 * a2)); }
        /// Chiều dài khe quanh cửa (m): chu vi, cửa hai cánh thêm khe giữa.
        public static double ChuVi(double rong, double cao, int canh) { return 2 * (rong + cao) + (canh == 2 ? cao : 0); }
        /// ρ = 353/(273 + t), kg/m³.
        public static double Ro(double t) { return 353 / (273 + t); }
        /// Van xả áp giữ dp khi quạt cấp q mà các cửa đóng rò qua ae: A = (q − C·ae·√dp)/(C·√dp); không cần van ⇒ 0.
        public static double VanXa(double q, double ae, double dp) { return Math.Max(0, (q - Khe(C, ae, dp)) / (C * Math.Sqrt(dp))); }
        /// Áp dư (Pa) ở tầng dưới cùng khi q thoát qua lỗ a[i] của từng tầng, mỗi tầng lên trên áp tăng thêm buoc: C·Σ a[i]·√P[i] = q; tầng áp âm thì khí chảy ngược vào.
        public static double CanBang(double q, double[] a, double buoc)
        {
            double tong = 0, bien = Math.Abs(buoc) * a.Length;
            foreach (double x in a) tong += x;
            double duoi = -bien, tren = ApDu(q, tong) + bien;           // duoi: mọi tầng áp âm; tren: mọi tầng thừa áp
            for (int lan = 0; lan < 100; lan++)
            {
                double p = (duoi + tren) / 2, ra = 0;
                for (int i = 0; i < a.Length; i++) { double y = p + buoc * i; ra += Math.Sign(y) * Khe(C, a[i], Math.Abs(y)); }
                if (ra < q) duoi = p; else tren = p;
            }
            return (duoi + tren) / 2;
        }
        /// Lực mở cửa F = Fdc + ΔP·D·W/(2·(W − d)), N — suy từ công thức A.26 EN 12101-6. D: diện tích cánh.
        public static double LucMo(double fdc, double dp, double rong, double cao, double tay) { return fdc + dp * rong * cao * rong / (2 * (rong - tay)); }

        /// Làm tròn 3 số lẻ kiểu Excel (khe hở, như bảng tính mẫu).
        public static double Tron3(double x) { return Math.Round(Math.Round(x * 1000, 6), MidpointRounding.AwayFromZero) / 1000; }
        public static double LenTren(double x, int soLe) { double m = Math.Pow(10, soLe); return Math.Ceiling(x * m - 1e-6) / m; }
        /// Số để in của một phép kiểm: làm tròn soLe số lẻ, nhưng số không đạt không được tròn thành đạt (1,29995 với ngưỡng ít nhất 1,3 ⇒ 1,29; 6,0003 với ngưỡng nhiều nhất 6 ⇒ 6,01).
        public static double Hien(double x, double nguong, bool itNhat, int soLe)
        {
            double m = Math.Pow(10, soLe), r = Math.Round(x, soLe);
            return itNhat && x < nguong - 1e-9 && r >= nguong ? Math.Floor(x * m) / m : !itNhat && x > nguong + 1e-9 && r <= nguong ? Math.Ceiling(x * m) / m : r;
        }
    }
}
