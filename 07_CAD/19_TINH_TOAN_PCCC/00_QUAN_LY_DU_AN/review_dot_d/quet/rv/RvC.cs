    // vòng W × H DN dnV; nhánh cách nhau 3 m ở cạnh dưới (vào trong) và ra ngoài lệch nhau lech m, mỗi nhánh nDau đầu; nguồn: 0 góc, 1 giữa cạnh ngắn, 2 giữa cạnh dài dưới
    static B VongLon(double W, double H, int dnV, double lech, int nDau, int ng, int dnNg, int hai)
    {
        B b = new B(); double xn = ng == 2 ? W / 2 + 0.7 : 0, yn = ng == 1 ? H / 2 : 0;
        b.Ong(0, 0, 0, W, 0, dnV); b.Ong(0, W, 0, W, H, dnV); b.Ong(0, W, H, 0, H, dnV); b.Ong(0, 0, H, 0, 0, dnV);
        if (ng == 2) { b.Ong(0, xn, 0, xn, -6, dnNg); b.Nguon(xn, -6, 0); } else { b.Ong(0, 0, yn, -6, yn, dnNg); b.Nguon(-6, yn, 0); }
        double[] L = new double[nDau]; int[] dn = new int[nDau]; for (int i = 0; i < nDau; i++) { L[i] = i == 0 ? 1.5 : 3; dn[i] = nDau - i >= 3 ? 40 : nDau - i == 2 ? 32 : 25; }
        for (double x = 1.5; x < W - 0.5; x += 3)
        {
            b.Chuoi(0, x, 0, 0, 1, L, dn, null); if (lech > 0) b.Chuoi(0, x + lech, 0, 0, -1, L, dn, null);
            if (hai > 0) { b.Chuoi(0, x, H, 0, -1, L, dn, null); if (lech > 0) b.Chuoi(0, x + lech, H, 0, 1, L, dn, null); }
        }
        return b;
    }
    static List<double[]> Hcn(double x0, double y0, double x1, double y1) { return new List<double[]> { new double[] { x0, y0 }, new double[] { x1, y0 }, new double[] { x1, y1 }, new double[] { x0, y1 } }; }
    public static void RvC()
    {
        int n = 0, loiGm = 0, loiK19 = 0; Dictionary<string, int> dem = new Dictionary<string, int>(); int inRa = 0;
        foreach (int dnV in new int[] { 100, 150, 200, 250, 300 }) foreach (double lech in new double[] { 0.06, 0.1, 0.15, 0.3, 0.5 }) foreach (int nd in new int[] { 1, 2, 3 }) foreach (int ng in new int[] { 0, 1, 2 }) foreach (double[] wh in new double[][] { new double[] { 24, 12 }, new double[] { 48, 24 } })
        {
            for (int v = 0; v < 4; v++)
            {
                double x0 = v * wh[0] / 4 + 0.2, x1 = x0 + 6; List<double[]> dg = Hcn(x0, -9, x1, 9);
                for (int cach = 0; cach < 2; cach++)
                {
                    DauVaoMang dv = DvRv(null, cach == 1); dv.DaGiac = dg; MangOng m; KetQuaMang k = Tinh(VongLon(wh[0], wh[1], dnV, lech, nd, ng, dnV, 0), dv, out m); n++;
                    string l = cach == 1 ? Loi(k) : k.Loi.Count > 0 ? "½Q: " + Loi(k) : k.LoiMang; if (l == "") continue; if (cach == 1) loiGm++; else loiK19++;
                    string kh = "DN" + dnV + " | " + (cach == 1 ? "giai mang" : "K19") + " | " + (l.Length > 45 ? l.Substring(0, 45) : l); int c; dem.TryGetValue(kh, out c); dem[kh] = c + 1;
                    if (inRa++ < 6) Console.WriteLine("vong " + wh[0] + "x" + wh[1] + " DN" + dnV + " lech " + lech + " nhanh " + nd + " dau nguon " + ng + " vung x " + x0 + ": " + (cach == 1 ? "GIAI MANG " : "K19 ") + l);
                }
            }
        }
        Console.WriteLine("RvC: " + n + " luot, giai mang loi " + loiGm + ", K19 loi " + loiK19); foreach (KeyValuePair<string, int> p in dem) Console.WriteLine("   " + p.Value + " x " + p.Key);
    }
