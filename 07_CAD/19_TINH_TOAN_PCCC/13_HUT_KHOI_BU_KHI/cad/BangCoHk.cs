// Phép tính 13 hút khói — hệ số tổn thất cục bộ ASHRAE (03_DU_LIEU_TINH/hut_khoi_he_so.json), nội suy hai chiều, ngoài miền lấy mép. File THUẦN. C# 5.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.HutKhoi
{
    /// Co trả về đã làm tròn 2 số lẻ; ghi = câu cho cột Ghi chú (tên bảng, số tra, "ngoài miền bảng, lấy mép").
    public static class BangCoHk
    {
        public static double CoCong(double rW, double hW, double goc, out string ghi) { throw new NotImplementedException(); }
        public static double CoVat(double goc, double hW, out string ghi) { throw new NotImplementedException(); }
        /// qb = dòng nhập / dòng sau hợp lưu.
        public static double HopLuuThang(double qb, out string ghi) { throw new NotImplementedException(); }
        /// ab = diện tích nhánh / diện tích sau hợp lưu; bảng cho số âm thì trả 0.
        public static double HopLuuRe(double qb, double ab, out string ghi) { throw new NotImplementedException(); }
        /// Fitting 4-4, góc 30°, theo áp động đoạn VÀO.
        public static double DoiCo(double aVao, double aRa, out string ghi) { throw new NotImplementedException(); }
        /// dCo NaN = cổ quạt cùng tiết diện ống; Co đã quy về áp động ống.
        public static double ConVao(int rong, int cao, double q, double dCo, out string ghi) { throw new NotImplementedException(); }
        public static double ConRa(int rong, int cao, double dCo, out string ghi) { throw new NotImplementedException(); }
        public static double Tra(string bang, double hang, double cot, out bool ngoaiMien) { throw new NotImplementedException(); }
    }
}
