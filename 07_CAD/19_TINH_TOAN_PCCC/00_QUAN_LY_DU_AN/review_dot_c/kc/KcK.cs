// Kiem chung C3 (khong thuoc repo). C# 5.
using System;
using System.Collections.Generic;
using System.Globalization;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public static class KcK
{
    static string F(double x) { return x.ToString("0.0000000", CultureInfo.InvariantCulture); }
    // chep dung phep hien cua NapK (TrangThuyLuc.cs:892) va phep so cua SuaK (TrangThuyLuc.cs:913, 921)
    static void DiQua(string ten, double kGoc, string dvMa)
    {
        double mot = Bang7336.DoiK(1, dvMa);
        string o = SoVn.VietGon(kGoc / mot, 4);
        double k = KGhiChu.DocNhap(o, dvMa);
        bool giong = Math.Abs(kGoc - k) <= 1e-9 * Math.Max(1, k);
        Console.WriteLine("C3-1 " + ten + " dv=" + dvMa + ": K=" + F(kGoc) + " o=\"" + o + "\" doc lai=" + F(k) + " giong=" + giong);
    }
    public static void Main()
    {
        double k80 = KGhiChu.DocNhan("K80"), k115 = KGhiChu.DocTen("SPRINKLER K115"), k56 = KGhiChu.DocNhan("K 5.6 gpm");
        double kx = double.Parse(SoVn.Inv(k56, 6), CultureInfo.InvariantCulture); // XData do GHIK ghi (SoVn.Inv 6 so le)
        foreach (string dv in new string[] { "gpm", "lpm_bar" })
        {
            DiQua("nhan K80", k80, dv); DiQua("ten block K115", k115, dv); DiQua("nhan K 5.6 gpm", k56, dv); DiQua("XData " + SoVn.Inv(k56, 6), kx, dv);
        }
        foreach (string s in new string[] { "K80", "80", "K0,42", "K=8", "80 l/(min·bar^0,5)", "80 L/(min.bar^0.5)", "80 lít/phút", "80 l/p", "80lpm", "80 l/min", "5,6gpm" })
            Console.WriteLine("NHAP gpm [" + s + "] => " + F(KGhiChu.DocNhap(s, "gpm")) + "   DocNhan => " + F(KGhiChu.DocNhan(s)));
        Console.WriteLine("mot gpm=" + F(Bang7336.DoiK(1, "gpm")) + " mot lpm=" + F(Bang7336.DoiK(1, "lpm_bar")));
    }
}
