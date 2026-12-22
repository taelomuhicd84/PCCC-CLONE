using System;
using System.Collections.Generic;
using System.Globalization;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;
public class ThuRv2
{
    static string F(double x) { return double.IsNaN(x) ? "NaN" : x.ToString("R", CultureInfo.InvariantCulture); }
    public static int Main()
    {
        Bang7336.Nap(null);
        string[] s = { "SPRINKLER K-FACTOR 5.6", "SPRINKLER K FACTOR = 80", "HỆ SỐ K ĐẦU PHUN = 5,6", "ĐẦU PHUN K-80", "Sprinkler K=80 (l/min/bar^0.5)" };
        foreach (string x in s) { List<double> c = KGhiChu.DocChung(x); Console.WriteLine("CHUNG [" + x + "] n=" + c.Count + (c.Count > 0 ? " k=" + F(c[0]) : "") + " nhan=" + F(KGhiChu.DocNhan(x))); }
        // ghi chu chung bat dau bang K: QuetMangOng xep loai "k" (nhan) vi DocNhan khac NaN; dat xa dau => khong gan, dau lay TL_K
        DuLieuQuet g = new DuLieuQuet();
        DauTho a = new DauTho(); a.Handle = "A"; a.X = 0; a.Y = 0; g.Dau.Add(a);
        ChuTho ch = new ChuTho(); ch.Tang = 0; ch.X = 30; ch.Y = 20; ch.Chu = "K115 SPRINKLER"; ch.Loai = double.IsNaN(KGhiChu.DocNhan(ch.Chu)) ? "k_chung" : "k"; g.Chu.Add(ch);
        KGhiChu.Gan(g);
        Console.WriteLine("GHICHU-K loai=" + ch.Loai + " dau A: nguon='" + a.NguonK + "' K=" + F(a.K) + " canh_bao=" + g.CanhBao.Count);
        return 0;
    }
}
