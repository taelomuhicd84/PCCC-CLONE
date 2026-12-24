// Thu13_Phien.cs — phép tính 13 (hút khói): ô nhập, quét lại, tính trọn.
using System;
using System.Collections.Generic;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;

public class Thu13_Phien
{
    public static void Chay(ThuKiem k)
    {
        k.CoMien("HK-O", ThamSoHk.TaoMacDinh());
        k.CoMien("HK-O vùng", ThamSoHk.TaoVung("HÀNH LANG", 60));
    }
}
