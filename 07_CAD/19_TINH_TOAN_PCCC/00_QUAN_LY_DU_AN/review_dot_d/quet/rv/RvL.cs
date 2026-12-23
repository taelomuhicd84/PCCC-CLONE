    // vong DN dnV: nhanh cach nhau bx m, hai phia lech nhau lech m, nguon o goc / giua canh ngan / giua canh dai; dem loi khi giai mang
    public static void RvL(int tu, int den, int dn0)
    {
        Dictionary<string, int[]> bang = new Dictionary<string, int[]>(); int inRa = 0; double lmax = 0;
        for (int hat = tu; hat < den; hat++)
        {
            Random r = new Random(hat * 13 + 1); int dnV = dn0 > 0 ? dn0 : new int[] { 150, 200, 250, 300 }[r.Next(4)]; double lech = Math.Round(0.051 + 0.25 * r.NextDouble() * r.NextDouble(), 3), W = 24 + 12 * r.Next(0, 9), H = 12 + 12 * r.Next(0, 5); int nd = r.Next(1, 6), ng = r.Next(3); double x0 = 0.2 + 3 * r.Next(0, (int)(W / 3) - 3), dai = 3 * r.Next(2, 7);
            DauVaoMang dv = DvRv(null, true); if (r.Next(2) == 0) { dv.KMacDinh = Kg(r.Next(2) == 0 ? 8.0 : 11.2); dv.Q1 = r.Next(2) == 0 ? 1.9 : 2.6; } dv.HangOng = new Dictionary<int, HangB2>(); if (r.Next(2) == 0) dv.LoaiOng = "han_dien"; dv.DaGiac = Hcn(x0, -20, x0 + dai, r.Next(2) == 0 ? 20 : 100);
            MangOng m; KetQuaMang k = Tinh(VongLon(W, H, dnV, lech, nd, ng, dnV, r.Next(2)), dv, out m); string kh = "DN" + dnV + (lech < 0.1 ? " lech < 0,10" : lech < 0.15 ? " lech 0,10-0,15" : " lech >= 0,15"); int[] c; if (!bang.TryGetValue(kh, out c)) { c = new int[4]; bang[kh] = c; }
            c[0]++; string l = Loi(k); if (l.Contains("đồng nhất thức")) { c[1]++; if (inRa++ < 4 || dnV <= 200 && c[1] < 4) Console.WriteLine("  hat " + hat + ": vong " + W + "x" + H + " DN" + dnV + " lech " + lech + " " + nd + " dau/nhanh nguon " + ng + " vung x " + x0 + ".." + (x0 + dai) + " Q1 " + dv.Q1 + ": " + l); } else if (l != "") { c[2]++; if (c[2] < 3) Console.WriteLine("  hat " + hat + ": " + l); }
        }
        foreach (KeyValuePair<string, int[]> p in bang) Console.WriteLine("   " + p.Key + ": " + p.Value[0] + " luot, dong nhat thuc " + p.Value[1] + ", loi khac " + p.Value[2]);
    }
