    // nha 24 x 12 (vong), nguon giua canh dai duoi, nhanh moi 4 m tren hai canh dai, so dau tung nhanh khac nhau chut it (thieu dau cho thang / ho ky thuat)
    static B NhaThat(double W, double H, double[] xs, int[] duoi, int[] tren, int dnV)
    {
        B b = new B(); b.Ong(0, 0, 0, W, 0, dnV); b.Ong(0, W, 0, W, H, dnV); b.Ong(0, W, H, 0, H, dnV); b.Ong(0, 0, H, 0, 0, dnV); b.Ong(0, W / 2, 0, W / 2, -5, 100); b.Nguon(W / 2, -5, 0);
        for (int t = 0; t < 2; t++) for (int i = 0; i < xs.Length; i++) { int n = t == 0 ? duoi[i] : tren[i]; if (n == 0) continue; double[] L = new double[n]; int[] dn = new int[n]; for (int j = 0; j < n; j++) { L[j] = j == 0 ? 1.5 : 3; dn[j] = n - j >= 3 ? 40 : n - j == 2 ? 32 : 25; } b.Chuoi(0, xs[i], t == 0 ? 0 : H, 0, t == 0 ? 1 : -1, L, dn, null); }
        return b;
    }
    public static void RvR()
    {
        double[] xs = { 2, 6, 10, 14, 18, 22 };
        foreach (int dnV in new int[] { 50, 65, 80, 100 })
        {
            Random r = new Random(3); int n = 0, doi = 0, thap = 0; double xau = 0, tl = 9; string vd = "", vt = "";
            for (int c = 0; c < 400; c++)
            {
                int[] a = new int[6], t = new int[6]; for (int i = 0; i < 6; i++) { a[i] = r.Next(5) == 0 ? r.Next(0, 2) : 2; t[i] = r.Next(5) == 0 ? r.Next(0, 2) : 2; } KetQuaMang[] k = new KetQuaMang[4]; string tai = string.Join("", Array.ConvertAll(a, delegate(int x) { return x.ToString(); })) + "/" + string.Join("", Array.ConvertAll(t, delegate(int x) { return x.ToString(); }));
                for (int l = 0; l < 4; l++) { B b = NhaThat(24, 12, xs, a, t, dnV); if (l == 1) Lat(b, 0); if (l == 2) CatKhuc(b, new Random(c)); if (l == 3) XoayB(b, 0.7, 50, 50); MangOng m; k[l] = Tinh(b, DvRv(null, false), out m); }
                if (k[0].Loi.Count + k[1].Loi.Count + k[2].Loi.Count + k[3].Loi.Count > 0) { Console.WriteLine(Loi(k[0]) + Loi(k[1])); continue; } n++; double mn = 9, mx = 0; for (int l = 0; l < 4; l++) { mn = Math.Min(mn, k[l].PB); mx = Math.Max(mx, k[l].PB); }
                if (mx / mn - 1 < 1e-9) continue; doi++; if (mx / mn - 1 > xau) { xau = mx / mn - 1; vd = "tai duoi/tren " + tai + " " + k[0].N + " dau: goc " + F4(k[0].PB) + ", lat " + F4(k[1].PB) + ", cat khuc " + F4(k[2].PB) + ", xoay " + F4(k[3].PB) + "; giai mang " + F4(k[0].PBMang); }
                if (mn < 0.99 * k[0].PBMang) thap++; if (mn / k[0].PBMang < tl) { tl = mn / k[0].PBMang; vt = tai + ": thap " + F4(mn) + " cao " + F4(mx) + " giai mang " + F4(k[0].PBMang); }
            }
            Console.WriteLine("nha 24x12 vong DN" + dnV + ": " + n + " bo tai, doi PB " + doi + ", lon nhat " + (100 * xau).ToString("0.0") + " % (" + vd + "); ban thap thieu > 1 % so giai mang " + thap + ", nang nhat " + tl.ToString("0.000") + " (" + vt + ")");
        }
    }
