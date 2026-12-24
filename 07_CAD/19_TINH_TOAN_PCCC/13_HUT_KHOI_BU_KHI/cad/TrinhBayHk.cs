// Phép tính 13 hút khói — bảng, ghi chú, hình mặt bằng tuyến cho trang, bản vẽ, thuyết minh. File THUẦN. C# 5.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class TrinhBayHk
    {
        /// du = true: bảng cột áp đủ cột như Excel (trang); false: bảng gọn (bản vẽ, thuyết minh).
        public static List<BangKq> Bang(KqHk kq, bool du) { throw new NotImplementedException(); }
        /// Điền So.TieuDe, HangMuc, LuuYDau, Bang (gọn), GhiChu.
        public static void Dien(KqHk kq) { throw new NotImplementedException(); }
        /// Mét, hệ cục bộ; dùng cho PNG và cho bản vẽ. Chu[i − 1] là nhãn cỡ của Nut[i].
        public static HinhPhang Hinh(KqHk kq, double caoChu) { throw new NotImplementedException(); }
        public static byte[] Anh(KqHk kq) { throw new NotImplementedException(); }
    }
}
