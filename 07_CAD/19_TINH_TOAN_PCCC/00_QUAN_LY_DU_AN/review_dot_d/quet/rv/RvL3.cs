    // che do mac dinh (1/2 Q) va mang cay: ong lon, te lech ngan ⇒ co loi chan khong
    public static void RvL3(int tu, int den)
    {
        int n = 0, loi = 0, lm = 0, cay = 0; string vd = ""; 
        for (int hat = tu; hat < den; hat++)
        {
            Random r = new Random(hat * 13 + 1); int dnV = new int[] { 200, 250, 300 }[r.Next(3)]; double lech = Math.Round(0.051 + 0.25 * r.NextDouble() * r.NextDouble(), 3), W = 24 + 12 * r.Next(0, 9), H = 12 + 12 * r.Next(0, 5); int nd = r.Next(1, 6), ng = r.Next(3); double x0 = 0.2 + 3 * r.Next(0, (int)(W / 3) - 3), dai = 3 * r.Next(2, 7); bool laCay = r.Next(2) == 0;
            DauVaoMang dv = DvRv(r.Next(2) == 0 ? HongRv(0.3) : null, laCay && r.Next(2) == 0); dv.HangOng = new Dictionary<int, HangB2>(); if (r.Next(2) == 0) dv.LoaiOng = "han_dien"; dv.DaGiac = Hcn(x0, -20, x0 + dai, r.Next(2) == 0 ? 20 : 100);
            B b = VongLon(W, H, dnV, lech, nd, ng, dnV, r.Next(2)); if (laCay) b.dq.Doan.RemoveAll(delegate(DoanTho d) { return d.X1 == W && d.X2 == W && Math.Abs(d.Y2 - d.Y1) == H; }); if (dv.Hong != null) TuTen(b, 0, W * 0.7, 0.3, "TU");
            MangOng m; KetQuaMang k = Tinh(b, dv, out m); if (k.Loi.Count > 0 && k.Loi[0].Contains("không có đầu phun")) continue; n++; if (laCay) cay++; if (k.Loi.Count > 0) { if (loi++ < 5) vd += "\n   hat " + hat + " DN" + dnV + " lech " + lech + (laCay ? " cay " : " vong ") + k.CachGiai + ": " + k.Loi[0]; } else if (k.LoiMang != "") lm++;
        }
        Console.WriteLine("RvL3 " + n + " luot (cay " + cay + "), loi chan " + loi + ", K19 khong ra " + lm + vd);
    }
