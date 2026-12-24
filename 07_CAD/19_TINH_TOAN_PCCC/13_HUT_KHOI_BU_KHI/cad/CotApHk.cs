// Phép tính 13 hút khói — lưu lượng, cỡ từng đoạn ống, tuyến bất lợi nhất, bảng cột áp, H, công suất. File THUẦN. C# 5.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class CotApHk
    {
        /// Cần kq.Tuyen không có Loi và kq.QQuat > 0. Ghi Nut.Q/Rong/Cao/So/BatLoi, Tuyen.SoXa, kq.Dong, AnToan, Tong, HCan, HChon, XaMax, Kw, bước tính, phép kiểm K7 tới K13, kq.Loi.
        public static void Tinh(KqHk kq) { throw new NotImplementedException(); }
        /// Cột tính của từng dòng, an toàn, tổng (y công thức Excel mẫu).
        public static void Cong(List<DongCotAp> ds, out double anToan, out double tong) { throw new NotImplementedException(); }
        public static void ChonCo(double q, double vMax, int caoMax, int rongMin, int caoMin, out int rong, out int cao) { throw new NotImplementedException(); }
    }
}
