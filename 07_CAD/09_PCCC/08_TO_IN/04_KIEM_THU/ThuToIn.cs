// Ca thuần của ToInLoi.cs, không cần AutoCAD. ca_to_in.ps1 biên dịch kèm ToInLoi.cs, SoVn.cs rồi chạy.
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.ToIn;

static class ThuToIn
{
    static int loi;
    static void K(string ten, object co, object mong) { bool d = Equals(co, mong); if (!d) loi++; Console.WriteLine((d ? "DAT   " : "LOI   ") + "to_in loi: " + ten + (d ? "" : " = " + co + ", mong " + mong)); }
    static double[] H(double a, double b, double c, double d) { return new[] { a, b, c, d }; }
    static int Main()
    {
        Console.OutputEncoding = new System.Text.UTF8Encoding(false);
        K("ma -> he", string.Join(" ", new[] { "BC_KHOI", "DAY_BC_10", "BC_LOA_TRAN", "DAY_LOA_15", "SPR_DAU_UP", "ONG_DN50", "VAN_CONG", "VAN_MFD", "QUAT_TANG_AP", "DEN_EXIT", "DAY_DEN_15", "BINH_BOT", "DC_TU", "SET_KIM", "CAP_BOM", "DAY_CAP_NHIET", "KHI_DAN", "ONG_LUON_D20", "BC_NGUON_PHU" }.Select(m => LoiTo.CuaMa(m, null))),
            "BC BC AT AT CC CC CC HK HK EXEM EXEM BCC BCC CS CD BC KHI BC CD");
        K("ma la thi theo he cua danh muc", LoiTo.CuaMa("XYZ", "SPR") + "," + (LoiTo.CuaMa("XYZ", "ABC") ?? "null"), "CC,null");
        K("layer -> he", string.Join(" ", new[] { "A-WALL", "PCCC_TUONG", "PCCC_VUNG", "PCCC_VUNG_TEN", "PCCC_SODO_BC", "PCCC_BC", "PCCC_BC_TIA", "PCCC_NHAN", "PCCC_TT_HK_ONG", "PCCC_TT_ACQUY_BANG", "PCCC_VUNGBV_HVT_TU", "PCCC_VUNGBV_BC_KHOI", "PCCC_TO_TEN", "PCCC_THOAT_NAN", "PCCC_TT_TANGAP" }.Select(LoiTo.CuaLop)),
            "= = - - - BC BC CC HK - CC BC - EXEM HK");
        K("layer PCCC la: khong doan", LoiTo.CuaLop("PCCC_GIDO") ?? "null", "null");
        K("ten tang", string.Join("|", new[] { "MẶT BẰNG KIẾN TRÚC TẦNG 2-5 (TL 1/100)", "Mặt bằng tầng 1", "MẶT BẰNG MÁI - TỈ LỆ: 1/150", "MẶT BẰNG LẦU 1  1/100", "MẶT BẰNG KHO", "MẶT BẰNG TẦNG 1 NHÀ A" }.Select(LoiTo.TenTang)), "TẦNG 2-5|TẦNG 1|MÁI|LẦU 1|KHO|TẦNG 1 NHÀ A");
        K("dong ti le", LoiTo.LaTyLe("TỈ LỆ 1/100") + " " + LoiTo.LaTyLe("TL: 1/50") + " " + LoiTo.LaTyLe("1:100") + " " + LoiTo.LaTyLe("TLX KHO") + " " + LoiTo.LaTyLe("PHÒNG 1/2"), "True True True False False");
        K("ti le tron nho nhat", LoiTo.TyLe(34800, 10000, 348, 211) + " " + LoiTo.TyLe(34801, 10000, 348, 211) + " " + LoiTo.TyLe(10000, 42200, 348, 211) + " " + LoiTo.TyLe(9e9, 1, 348, 211), "100 125 200 0");
        K("so to, trung so", LoiTo.SoHieu("BC", 1) + " " + LoiTo.SoHieu("CC", 12) + " " + string.Join(",", LoiTo.Trung(new[] { "BC-01", "CC-01", "bc-01" })), "BC-01 CC-12 BC-01");
        System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        double hep; bool tran;
        List<string> d = LoiTo.Ngat("MẶT BẰNG HỆ THỐNG ÂM THANH TẦNG 1", 38, 1.8, 3, out hep, out tran);
        K("ngat ten dai: khong dong nao ra khoi o", d.Count <= 3 && !tran && hep == 1 && d.All(x => LoiTo.Rong(x) * 1.8 <= 38) && string.Join(" ", d) == "MẶT BẰNG HỆ THỐNG ÂM THANH TẦNG 1", true);
        d = LoiTo.Ngat(string.Concat(Enumerable.Repeat("CÔNG TRÌNH ", 30)).Trim(), 38, 1.8, 2, out hep, out tran);
        K("qua dai: bao tran, khong mat chu", tran + " " + d.Count + " " + string.Join(" ", d).Split(' ').Length, "True 2 60");
        d = LoiTo.Ngat("NHÀ XƯỞNG VĂN PHÒNG SỐ 11", 38, 1.8, 1, out hep, out tran); K("hoi dai: ep hep chu", !tran && hep < 1 && d.Count == 1, true);
        double[] o = H(0, 0, 100, 100);
        K("goc trong", string.Join(" ", LoiTo.GocTrong(o, 30, 20, 2, new List<double[]> { H(0, 40, 100, 100) })), "0 0 30 20");
        K("trai duoi vuong thi sang phai", string.Join(" ", LoiTo.GocTrong(o, 30, 20, 2, new List<double[]> { H(10, 21, 20, 30) })), "70 0 100 20");
        K("khong con goc", LoiTo.GocTrong(o, 30, 20, 2, new List<double[]> { H(20, 10, 80, 90) }) == null, true);
        double epT; bool trT; K("TANG 1 khong tach hai dong", string.Join("/", LoiTo.Ngat("MẶT BẰNG BÁO CHÁY TẦNG 1", 39, 1.9, 3, out epT, out trT)), "MẶT BẰNG BÁO CHÁY/TẦNG 1");
        K("gom hinh mot tang", string.Join(" ", LoiTo.Gom(new List<double[]> { H(0, 0, 10, 0), H(10.5, 0, 10.5, 8), H(30, 0, 40, 8), H(11, 8.5, 12, 9) }, H(3, 1, 4, 2), 1)), "0 0 12 9");
        List<double[]> ten = new List<double[]> { new double[] { 0, 0, 1, 5 }, new double[] { 100, 1, 2, 5 }, new double[] { 30, 20, 1, 2 }, new double[] { 10, 200, 3, 5 } };
        K("bo ten lap trong khung ten", string.Join(" ", LoiTo.TenChinh(ten, 60)), "0 1 3");
        ten.RemoveAt(2); K("o dat cua mot mat bang", string.Join(" ", LoiTo.ODat(ten, 0, 15)), "-1E+15 -15 50 185");
        K("phan trong hop", LoiTo.Trong(H(0, 0, 10, 0), H(5, -1, 20, 1)) + " " + LoiTo.Trong(H(0, 0, 1, 1), H(2, 2, 3, 3)) + " " + LoiTo.Trum(H(-1, -1, 11, 11), H(0, 0, 10, 10)), "0.5 0 True");
        List<List<double[]>> xep = LoiTo.Xep(new List<List<double[]>> { new List<double[]> { H(10, 7, 0, 0), H(10, 7, 0, 0) }, new List<double[]> { H(20, 14, 0, 0) } });
        K("xep hang", string.Join(" ", xep.SelectMany(h => h).Select(q => q[0] + ";" + q[1])), "0;0 10.8;0 0;-21");
        K("hang sau khong cham hang truoc", -21 + 14 < 0, true);
        return loi;
    }
}
