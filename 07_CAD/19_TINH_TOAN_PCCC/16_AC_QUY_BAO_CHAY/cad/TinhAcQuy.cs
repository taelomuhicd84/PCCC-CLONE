// Phép tính 16 — công thức nguồn điện trung tâm báo cháy, TCVN 7568-14:2025 Phụ lục C (01_TRI_THUC_TINH/16_AC_QUY_BAO_CHAY.md mục 4). File THUẦN.
// Dùng chung: cửa sổ Tính toán PCCC (PhienAcQuy.cs) và bảng nguồn của sơ đồ nguyên lý (09_PCCC/04_SO_DO_NGUYEN_LY/cad/SoDo.cs).
using System;

namespace TKPCCC.TinhToan.AcQuy
{
    public static class TinhAcQuy
    {
        /// (C.1) dung lượng ắc quy (Ah) = hs·[(IQ·TQ) + Fc·(IA·TA)]. Dòng: A; thời gian: h.
        public static double C20(double iq, double ia, double tq, double ta, double fc, double hs)
        {
            return hs * (iq * tq + fc * (ia * ta));
        }

        /// (C.2) dòng nạp nhỏ nhất (A) = hs·[(IQ·tq) + (IA·ta)] / tNap. KHÔNG có Fc: "Trong đó" của C.2.3 có liệt kê Fc nhưng công thức thì không.
        public static double DongNap(double iq, double ia, double tq, double ta, double tNap, double hs)
        {
            return hs * (iq * tq + ia * ta) / tNap;
        }

        /// Làm tròn LÊN tới soLe số lẻ: trị số "cần ≥ …" in ra cũng là trị số đem so (8,20568 ⇒ 8,21).
        public static double LamTronLen(double x, int soLe) { double m = Math.Pow(10, soLe); return Math.Ceiling(x * m - 1e-9) / m; }
    }
}
