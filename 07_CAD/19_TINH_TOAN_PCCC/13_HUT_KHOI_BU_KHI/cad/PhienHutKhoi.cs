// Phép tính 13 hút khói — phiên làm việc: vùng, ô nhập, tuyến của lần đọc bản vẽ gần nhất; tính, ghi thuyết minh và Excel. File THUẦN. C# 5.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class PhienHutKhoi
    {
        public const string DU_LIEU = "hut_khoi.json", HE_SO = "hut_khoi_he_so.json", TRI_THUC = "13_HUT_KHOI.md";
        public static List<ThamSo> Ts = new List<ThamSo>();             // ô chung của hệ
        public static readonly List<VungHk> Vung = new List<VungHk>();
        public static ThoHk Tho;                                        // lần đọc bản vẽ gần nhất; null = chưa có tuyến
        public static double[] Goc;                                     // gốc cục bộ, m WCS; null = chưa đặt
        public static string BanVe = "", DauBanVe = "", ThuMucKq;
        public static readonly List<string> LuuY = new List<string>();

        public static List<ThamSo> DamBaoThamSo() { throw new NotImplementedException(); }
        /// Ô từng vùng rồi ô chung, bỏ ô không dùng.
        public static List<ThamSo> DsHien() { throw new NotImplementedException(); }
        /// Ô Tên hệ; trống ⇒ "HK-01".
        public static string TenHe() { throw new NotImplementedException(); }
        public static bool KhacBanVe(string banVe) { throw new NotImplementedException(); }
        /// moi có Bien, Lo, A, Ts; vùng trùng chỗ vùng cũ giữ số đã gõ. goc null = giữ gốc cũ.
        public static void DatVung(string banVe, List<VungHk> moi, double[] goc) { throw new NotImplementedException(); }
        /// Tính Q, gọi DeXuatHk.Tao, đặt cỡ miệng, ghi vào Tho; null khi có loi.
        public static ThoHk DeXuat(List<string> loi) { throw new NotImplementedException(); }
        public static KqHk Tinh() { throw new NotImplementedException(); }
        public static string KqJson(KqHk kq) { throw new NotImplementedException(); }
        /// Trả đường dẫn file đã ghi.
        public static string GhiThuyetMinh(KqHk kq) { throw new NotImplementedException(); }
        public static string GhiExcel(KqHk kq) { throw new NotImplementedException(); }
    }
}
