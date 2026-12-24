// Lệnh CAD phép tính 13: PCCC_TT_HUTKHOI (quét mặt bằng), PCCC_TT_HK_DEXUAT (vẽ tuyến máy đề xuất), PCCC_TT_HK_TUYEN (quét lại tuyến), PCCC_TT_HK_VE (nhãn + bảng). C# 5.
using System;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;

namespace TKPCCC
{
    public partial class Lenh
    {
        [CommandMethod("PCCC_TT_HUTKHOI")]
        public void TT_LenhHutKhoi() { Chay(TT_HutKhoi); }
        [CommandMethod("PCCC_TT_HK_DEXUAT")]
        public void TT_LenhHkDeXuat() { Chay(TT_HkDeXuat); }
        [CommandMethod("PCCC_TT_HK_TUYEN")]
        public void TT_LenhHkTuyen() { Chay(TT_HkTuyen); }
        [CommandMethod("PCCC_TT_HK_VE")]
        public void TT_LenhHkVe() { Chay(TT_HkVe); }

        static void TT_HutKhoi() { throw new NotImplementedException(); }
        static void TT_HkDeXuat() { throw new NotImplementedException(); }
        static void TT_HkTuyen() { throw new NotImplementedException(); }
        static void TT_HkVe() { throw new NotImplementedException(); }

        /// Số liệu hút khói đang giữ dùng được cho doc (y nghĩa TT_AcQuyCungBanVe).
        public static bool TT_HkCungBanVe(Document doc) { throw new NotImplementedException(); }
    }
}
