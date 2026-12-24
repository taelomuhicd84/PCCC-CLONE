// Thu13_Loi.cs — phép tính 13 (hút khói): lưu lượng, hệ số, cột áp.
using System;
using System.Collections.Generic;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;

public class Thu13_Loi
{
    public static void Chay(ThuKiem k)
    {
        k.NguyenVan("HK-JSON", DocJson.Doc(TimDuLieu.FileDuLieu(PhienHutKhoi.DU_LIEU)), 24);
        k.NguyenVan("HK-JSON H1", DocJson.Doc(TimDuLieu.FileDuLieu(PhienHutKhoi.HE_SO)), 2);
    }
}
