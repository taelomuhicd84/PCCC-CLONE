// TinhDien.cs — phép tính 19: công thức dòng điện, sụt áp, ngắn mạch. Đơn vị ghi trong tên tham số. Căn cứ từng công thức: 01_TRI_THUC_TINH/19_SUT_AP_DONG_CAT.md mục 4.
// File THUẦN. C# 5.
using System;

namespace TKPCCC.TinhToan.Dien
{
    public static class TinhDien
    {
        static readonly double CAN3 = Math.Sqrt(3);

        /// Dòng định mức, A. eta: hiệu suất động cơ (tải khác: 1).
        public static double Idm(double pttKw, double uV, double cos, double eta, bool baPha) { return pttKw * 1000 / (uV * cos * eta * (baPha ? CAN3 : 1)); }

        public static double Sin(double cos) { return Math.Sqrt(Math.Max(0, 1 - cos * cos)); }

        /// Điện trở ở nhiệt độ làm việc của ruột dẫn, cùng đơn vị với r20.
        public static double RNong(double r20, double thetaC) { return r20 * (1 + BangDien.H("alpha") * (thetaC - 20)); }

        /// Điện kháng cáp hạ áp, Ω/km.
        public static double XCap(double s) { return BangDien.H(s <= BangDien.H("x_moc") ? "x_nho" : "x_lon"); }

        /// Sụt áp, V: 1 pha tính cả dây đi và dây về (hệ số 2), 3 pha là sụt áp dây (√3). r, x: Ω/km.
        public static double SutAp(double iA, double lM, double r, double x, double cos, bool baPha)
        {
            return (baPha ? CAN3 : 2) * iA * lM / 1000 * (r * cos + x * Sin(cos));
        }

        /// Điện kháng máy biến áp quy về hạ áp, Ω (bỏ qua điện trở: dòng ngắn mạch ra lớn hơn, an toàn cho khả năng cắt).
        public static double XBienAp(double sKva, double ukPt, double u20V) { return ukPt / 100 * u20V * u20V / (sKva * 1000); }

        /// Ngắn mạch lớn nhất, A. r, x: tổng điện trở (20 °C), điện kháng của vòng ngắn mạch, Ω: 3 pha kể dây pha; 1 pha kể dây pha và trung tính.
        public static double IkMax(double u20V, double r, double x) { return u20V / CAN3 / Math.Sqrt(r * r + x * x); }

        /// Ngắn mạch nhỏ nhất ở cuối dây, A. uV, tongLS (m/mm²): có trung tính là điện áp pha, Σ(L/S + L/N); không có trung tính là điện áp dây, 2·Σ L/S.
        public static double IkMin(double uV, double tongLS) { return BangDien.H("ikmin_u") * uV / (BangDien.H("ikmin_r") * BangDien.H("rho") * tongLS); }

        /// Chặn trên của ngắn mạch nhỏ nhất, A: ngắn mạch lớn nhất ở cùng điểm; không có trung tính thì là ngắn mạch hai pha, √3/2 lần ngắn mạch ba pha.
        public static double IkTran(double ikCuoiA, bool coTrungTinh) { return coTrungTinh ? ikCuoiA : CAN3 / 2 * ikCuoiA; }

        /// Số sợi có tác dụng khi ngắn mạch xảy ra trên một trong n cáp song song (kpar).
        public static double KPar(double n) { return n < 2 ? 1 : 4 * (n - 1) / n; }

        /// Dòng từ đó thiết bị chắc chắn cắt tức thời, A.
        public static double NguongTu(string tb, string dacTinh, double at)
        {
            if (tb == "MCB") return at * BangDien.H("tu_" + dacTinh.ToLowerInvariant() + "_tren");
            double ngoai = BangDien.H("dung_sai_tu"), tu = BangDien.H("tu_mccb") * at;
            return ngoai * (tb == "MCCB" ? Math.Max(tu, BangDien.H("tu_mccb_nho")) : tu); // MCCB cỡ nhỏ đặt từ cố định, không theo In
        }

        /// Dòng lớn nhất thiết bị chắc chắn CHƯA cắt tức thời, A (MCCB, ACB: trừ dung sai 20 %).
        public static double NguongTuDuoi(string tb, string dacTinh, double at)
        {
            return at * (tb == "MCB" ? BangDien.H("tu_" + dacTinh.ToLowerInvariant() + "_duoi") : (2 - BangDien.H("dung_sai_tu")) * BangDien.H("tu_mccb"));
        }
    }
}
