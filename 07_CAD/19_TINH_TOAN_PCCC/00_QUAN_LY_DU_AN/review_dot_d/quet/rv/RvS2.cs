    // nha W x H, vong quanh nha + nn ong ngang o giua (khoi nhieu vong), nguon giua canh duoi (tren truc doi xung), nhanh doi xung ve VI TRI, so dau lech nhau (0..2), ca nha trong vung
    static B NhaNhieuVong(double W, double H, int nn, double[] xs, int[,] tai, int dnV, int tu)
    {
        B b = new B(); int hang = nn + 2; double b1 = H / (hang - 1); b.Ong(0, 0, 0, 0, H, dnV); b.Ong(0, W, 0, W, H, dnV); for (int j = 0; j < hang; j++) b.Ong(0, 0, j * b1, W, j * b1, dnV); b.Ong(0, W / 2, 0, W / 2, -5, 100); b.Nguon(W / 2, -5, 0);
        for (int j = 0; j < hang; j++) for (int i = 0; i < xs.Length; i++) { int n = tai[j, i]; if (n == 0) continue; double[] L = new double[n]; int[] dn = new int[n]; for (int t = 0; t < n; t++) { L[t] = t == 0 ? 1.0 : 2.5; dn[t] = n - t == 2 ? 32 : 25; } b.Chuoi(0, xs[i], j * b1, 0, j == hang - 1 ? -1 : 1, L, dn, null); }
        if (tu == 1) TuTen(b, 0, W, H, "T1"); return b;
    }
    public static void RvS2()
    {
        foreach (int tu in new int[] { 0, 1 }) foreach (int nn in new int[] { 1, 2, 3 }) foreach (int dnV in new int[] { 65, 80, 100 })
        {
            Random r = new Random(7); double[] xs = { 3, 9, 15, 21 }; double W = 24, H = 8.0 * (nn + 1); int n = 0; int[] doi = new int[4]; double xau = 0, thap = 9; string vd = "", vt = "";
            for (int c = 0; c < 150; c++)
            {
                int[,] t = new int[nn + 2, 4]; string s = ""; for (int j = 0; j < nn + 2; j++) { for (int i = 0; i < 4; i++) { t[j, i] = r.Next(5) == 0 ? r.Next(0, 2) : 2; s += t[j, i]; } s += "/"; }
                KetQuaMang[] k = new KetQuaMang[4]; for (int l = 0; l < 4; l++) { B b = NhaNhieuVong(W, H, nn, xs, t, dnV, tu); if (l == 1) Lat(b, 0); if (l == 2) CatKhuc(b, new Random(c)); if (l == 3) XoayB(b, 0.7, 50, 50); MangOng m; k[l] = Tinh(b, DvRv(tu == 0 ? null : HongRv(0.12), false), out m); }
                bool hong = false; foreach (KetQuaMang q in k) if (q.Loi.Count > 0) hong = true; if (hong) continue; n++; double mn = 9, mx = 0; for (int l = 0; l < 4; l++) { mn = Math.Min(mn, k[l].PB); mx = Math.Max(mx, k[l].PB); if (l > 0 && Math.Abs(k[l].PB / k[0].PB - 1) > 1e-9) doi[l]++; }
                if (mx / mn - 1 > xau) { xau = mx / mn - 1; vd = s + " goc " + F4(k[0].PB) + " lat " + F4(k[1].PB) + " cat " + F4(k[2].PB) + " xoay " + F4(k[3].PB) + " giai mang " + F4(k[0].PBMang); } if (mx / mn - 1 > 1e-9 && mn / k[0].PBMang < thap) { thap = mn / k[0].PBMang; vt = s + " " + F4(mn) + "/" + F4(mx) + "/" + F4(k[0].PBMang); }
            }
            Console.WriteLine("tu " + tu + " " + (nn + 1) + " vong DN" + dnV + ": " + n + " bo tai, doi lat/cat/xoay " + doi[1] + "/" + doi[2] + "/" + doi[3] + ", lon nhat " + (100 * xau).ToString("0.0") + " % (" + vd + "); thap nhat so giai mang " + thap.ToString("0.000") + " " + vt);
        }
    }
