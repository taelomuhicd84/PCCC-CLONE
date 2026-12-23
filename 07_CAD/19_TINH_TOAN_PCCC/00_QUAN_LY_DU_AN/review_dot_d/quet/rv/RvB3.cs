    public static void RvB3()
    {
        double xau = 0; string vd = ""; int n = 0, doi = 0, in_ = 0;
        foreach (int dnV in new int[] { 40, 50, 65, 80 }) foreach (double goc in new double[] { 0, 30, 45, 60, 300, 310, 315, 320, 330, 340 }) for (int t1 = 0; t1 <= 4; t1++) for (int t5 = 0; t5 <= 3; t5++) for (int t9 = 0; t9 <= 4; t9++)
        {
            if (t1 + t5 + t9 == 0) continue; int[] tai = new int[10]; tai[1] = t1; tai[5] = t5; tai[9] = t9;
            KetQuaMang[] k = new KetQuaMang[3];
            for (int l = 0; l < 3; l++)
            {
                B b = VongTai(4, 1, tai, 0, dnV); if (l > 0) { CatOng(b, OngGan(b, 0, 0, 2, 0), l == 1 ? 0.2 : 0.6); CatOng(b, OngGan(b, 0, 0, 0, 2), l == 1 ? 0.6 : 0.2); } XoayB(b, goc * Math.PI / 180, 100, 100); MangOng m; k[l] = Tinh(b, DvRv(null, false), out m);
            }
            if (k[0].Loi.Count + k[1].Loi.Count + k[2].Loi.Count > 0 || k[0].CachGiai != "b212") continue; n++; double e = 0; for (int l = 1; l < 3; l++) e = Math.Max(e, Math.Max(Math.Abs(k[0].PB / k[l].PB - 1), Math.Abs(k[0].Qct / k[l].Qct - 1))); if (e <= 1e-9) continue; doi++;
            string s = "DN" + dnV + " goc " + goc + " tai " + t1 + "," + t5 + "," + t9 + ": lien " + TomA(k[0]) + " / cat 0,2-0,6 " + TomA(k[1]) + " / cat 0,6-0,2 " + TomA(k[2]);
            if (dnV == 65 && t1 == 1 && t5 == 2 && t9 == 3) Console.WriteLine(s);
            if (e > xau) { xau = e; vd = s; }
        }
        Console.WriteLine("RvB3 cat hai ong ke nguon (nha xoay): " + n + " luot, doi " + doi + ", lon nhat " + (100 * xau).ToString("0.0") + " %: " + vd);
    }
