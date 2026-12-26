// Phép tính 15 — công thức thông gió (thoát khói) tự nhiên: 01_TRI_THUC_TINH/15_THONG_GIO_TU_NHIEN.md mục 4. File THUẦN. C# 5.
// Hệ số lấy ở 03_DU_LIEU_TINH/thong_gio.json. Độ dài m, diện tích m², nhiệt độ K, áp suất Pa, lưu lượng khối lượng kg/s.
using System;

namespace TKPCCC.TinhToan.ThongGio
{
    public static class TinhThongGio
    {
        static double So(string khoa) { return HangSo.So(PhienThongGio.DU_LIEU, khoa); }

        /// Khối lượng riêng của khí ở áp suất khí quyển, kg/m³.
        public static double Rho(double t) { return So("p") / (So("r") * t); }

        /// Mặt phẳng cân bằng áp suất theo cân bằng KHỐI LƯỢNG: không khí vào a1 = khói ra a2 (diện tích hữu hiệu). h: tâm cửa bù khí tới tâm cửa thoát khói.
        public static ApSuatKq ApSuat(double a1, double a2, double h, double z1, double t1, double t0, double cd)
        {
            ApSuatKq k = new ApSuatKq();
            double g = So("g");
            k.A1 = a1; k.A2 = a2; k.H = h; k.Z1 = z1; k.T1 = t1; k.T0 = t0;
            k.Rho0 = Rho(t0); k.Rho1 = Rho(t1);
            k.H1 = h / (1 + k.Rho0 / k.Rho1 * (a1 / a2) * (a1 / a2)); k.H2 = h - k.H1;
            k.Z0 = z1 + k.H1; k.Z2 = z1 + h;
            k.P1 = (k.Rho0 - k.Rho1) * g * k.H1; k.P2 = -(k.Rho0 - k.Rho1) * g * k.H2;
            k.V1 = Math.Sqrt(2 * k.P1 / k.Rho0); k.V2 = Math.Sqrt(2 * -k.P2 / k.Rho1);
            k.M = cd * a1 * k.Rho0 * k.V1; k.M2 = cd * a2 * k.Rho1 * k.V2;
            k.Q1 = cd * a1 * k.V1; k.Q2 = cd * a2 * k.V2;
            return k;
        }

        /// Diện tích hữu hiệu cửa thoát khói cần để khói ra m (kg/s) khi giữ nguyên cửa bù khí a1 và h. NaN: tăng cửa thoát khói bao nhiêu cũng không đủ.
        public static double A2Can(double a1, double h, double t1, double t0, double cd, double m)
        {
            double r0 = Rho(t0), r1 = Rho(t1), k = 2 * r0 * r1 * (r0 - r1) * So("g") * h, mau = cd * cd * a1 * a1 * k - m * m * r1;
            return mau > 0 ? m * a1 * Math.Sqrt(r0 / mau) : double.NaN;
        }

        /// NFPA 204: af m², q kW/m², h sàn tới tâm cửa thoát khói (Hình 5.4.2(b); bảng Excel lấy tới nóc), zs sàn tới đáy lớp khói, ai diện tích cửa bù khí. X từ 1 trở lên ⇒ M, AvCan = NaN.
        /// ws: cạnh dài nhất của đám cháy dài, hẹp; NaN = đám cháy gọn, không nhân khói (mục 9.2.3.4, 9.2.3.5).
        public static NfpaKq Nfpa204(double af, double q, double h, double zs, double t0, double cdv, double cdi, double ai, double ws = double.NaN)
        {
            NfpaKq k = new NfpaKq();
            k.H = h; k.Zs = zs; k.T0 = t0; k.Ai = ai; k.Rho0 = Rho(t0);
            k.Q = af * q; k.D = Math.Sqrt(4 * af / Math.PI); k.Qc = So("nf_xc") * k.Q; k.Dk = h - zs;
            double q25 = Math.Pow(k.Q, 0.4);
            k.L = So("nf_l_q") * q25 - So("nf_l_d") * k.D; k.Zv = So("nf_zv_q") * q25 - So("nf_zv_d") * k.D;
            double z = zs - k.Zv, w4 = So("nf_ws") * ws;
            k.Ws = ws; k.Kdh = w4 > zs ? Math.Pow(w4 / zs, 2.0 / 3) : 1;
            k.Mp = k.Kdh * (k.L >= zs ? So("nf_mp_lua") * k.Qc * zs / k.L
                : So("nf_mp_1") * Math.Pow(k.Qc, 1.0 / 3) * Math.Pow(z, 5.0 / 3) * (1 + So("nf_mp_2") * Math.Pow(k.Qc, 2.0 / 3) * Math.Pow(z, -5.0 / 3)));
            k.DeltaT = So("nf_k") * k.Qc / (So("nf_cp") * k.Mp); k.T = t0 + k.DeltaT;
            k.Ava = k.Mp / Math.Sqrt(2 * k.Rho0 * k.Rho0 * So("g") * k.Dk * t0 * k.DeltaT / (k.T * k.T));
            k.X = Math.Pow(k.Ava / (cdi * ai), 2) * t0 / k.T;
            if (k.X < 1) { k.M = 1 / Math.Sqrt(1 - k.X); k.AvCan = k.M * k.Ava / cdv; }
            k.V = k.Mp / (k.Rho0 * ai);
            return k;
        }
    }
}
