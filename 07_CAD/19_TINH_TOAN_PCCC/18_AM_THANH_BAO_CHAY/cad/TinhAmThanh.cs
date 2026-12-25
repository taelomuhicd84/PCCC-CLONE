// Phép tính 18 — công thức mức âm còi, chuông báo cháy và loa; hai bộ luật riêng (TCVN 7568-14 5.11.2.1; QCVN 10 H.4) và Bảng G.1.
// Công thức, căn cứ: 01_TRI_THUC_TINH/18_AM_THANH_BAO_CHAY.md; trị số quy chuẩn: 03_DU_LIEU_TINH/am_thanh.json. File THUẦN. C# 5.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.AmThanh
{
    public enum HeAm { Coi, Loa }

    /// Yêu cầu của một hệ trong một loại phòng, dBA. Min = NaN: không có mức tối thiểu ở mọi điểm (loa ở phòng thường: mức 75 xét ở cách loa 3 m).
    public class LuatAm
    {
        public double Min, Vuot, Tran;
        public bool Tong;               // Min, Tran là mức TỔNG kể cả ồn nền (loa, H.4); false: mức của thiết bị (còi, 5.11.2.1)
        public string CanCu;
    }

    public static class TinhAmThanh
    {
        public const string DU_LIEU = "am_thanh.json";
        public const double SAI = 1e-6;         // dB, sai số cộng trừ số thực khi làm tròn
        static double H(string khoa) { return HangSo.So(DU_LIEU, khoa); }

        public static LuatAm Luat(HeAm he, bool ngu)
        {
            LuatAm l = new LuatAm();
            if (he == HeAm.Coi)
            {
                l.Min = H(ngu ? "coi_ngu_min" : "coi_min"); l.Vuot = H(ngu ? "coi_ngu_vuot" : "coi_vuot"); l.Tran = H("coi_max");
                l.CanCu = "TCVN 7568-14:2025 5.11.2.1";
            }
            else
            {
                l.Tong = true; l.Min = ngu ? H("loa_ngu_min") : double.NaN; l.Vuot = H(ngu ? "loa_ngu_vuot" : "loa_vuot"); l.Tran = H("loa_max");
                l.CanCu = "QCVN 10:2025/BCA H.4";
            }
            return l;
        }

        /// Mức âm loa ở 1 m, dB: độ nhạy (1 W, 1 m) + 10·lg(P / 1 W).
        public static double MucLoa(double doNhay, double p)
        {
            if (!(p > 0)) throw new ArgumentOutOfRangeException("p", "công suất loa phải lớn hơn 0");
            return doNhay + 10 * Math.Log10(p);
        }

        /// Khoảng cách 3D từ nguồn tới điểm đo, m.
        public static double KhoangCach(double dx, double dy, double dz) { return Math.Sqrt(dx * dx + dy * dy + dz * dz); }

        /// Mức âm ở cách nguồn r: Lref − 20·lg(r / rref) − ΣΔL. ΣΔL = +∞ (vách chặn hẳn) ⇒ −∞.
        public static double MucTai(double lref, double rref, double r, double dl)
        {
            if (!(rref > 0) || !(r > 0) || !(dl >= 0)) throw new ArgumentOutOfRangeException("r", "khoảng cách phải lớn hơn 0, suy giảm không được âm");
            return double.IsPositiveInfinity(dl) ? double.NegativeInfinity : lref - 20 * Math.Log10(r / rref) - dl;
        }

        /// Cộng năng lượng: 10·lg Σ 10^(Li/10). Không có nguồn nào ⇒ −∞.
        public static double Cong(params double[] l)
        {
            double e = 0;
            foreach (double x in l) e += NangLuong(x);
            return MucCua(e);
        }
        public static double NangLuong(double l) { return Math.Pow(10, l / 10); }
        public static double MucCua(double e) { return 10 * Math.Log10(e); }

        /// Mức tín hiệu nhỏ nhất phải có ở mọi điểm để đạt cả hai yêu cầu (mức tối thiểu, vượt ồn nền), dBA.
        public static double Can(LuatAm l, double on)
        {
            double m = double.IsNaN(l.Min) ? double.NegativeInfinity : l.Tong ? TruOn(l.Min, on) : l.Min;
            return Math.Max(m, on + l.Vuot);
        }

        /// Mức tín hiệu lớn nhất được phép, dBA; −∞ = riêng ồn nền đã quá trần.
        public static double TranTinHieu(LuatAm l, double on) { return l.Tong ? TruOn(l.Tran, on) : l.Tran; }

        // tín hiệu bao nhiêu thì cộng với ồn nền ra đúng mức tổng
        static double TruOn(double tong, double on) { return on >= tong ? double.NegativeInfinity : MucCua(NangLuong(tong) - NangLuong(on)); }

        /// Làm tròn về phía bất lợi tới 0,1 dBA: mức nhỏ nhất làm tròn xuống, mức lớn nhất làm tròn lên. Số in ra và số đem so là một.
        public static double Xuong(double l) { return double.IsInfinity(l) ? l : Math.Floor((l + SAI) * 10) / 10; }
        public static double Len(double l) { return double.IsInfinity(l) ? l : Math.Ceiling((l - SAI) * 10) / 10; }

        /// ΣΔL của các vách tia đi qua, dB. dl* = NaN (ô để trống) ⇒ vách loại đó chặn hẳn. Có đường khác thì tia khác, hàm này chỉ cộng một tia.
        public static double DeltaL(int soTuong, int soCua, int soKinh, double dlTuong, double dlCua, double dlKinh)
        {
            double s = 0;
            foreach (double[] v in new double[][] { new double[] { soTuong, dlTuong }, new double[] { soCua, dlCua }, new double[] { soKinh, dlKinh } })
                if (v[0] > 0) s += double.IsNaN(v[1]) ? double.PositiveInfinity : v[0] * v[1];
            return s;
        }
    }
}
