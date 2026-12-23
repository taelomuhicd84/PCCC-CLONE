    // luoi nx x ny o, moi canh o Lx x Ly, nguon tren TRUC DOI XUNG (giua canh duoi) hoac giua luoi, tai lech; so sanh ve lien / lat / cat / xao / xoay
    static B LuoiDx(int nx, int ny, double Lx, double Ly, Random rt, int dnV, int kieuNguon, bool canhLien, int tuKieu)
    {
        B b = new B(); double W = nx * Lx, H = ny * Ly;
        if (canhLien) { for (int j = 0; j <= ny; j++) b.Ong(0, 0, j * Ly, W, j * Ly, dnV); for (int i = 0; i <= nx; i++) b.Ong(0, i * Lx, 0, i * Lx, H, dnV); }
        else { for (int j = 0; j <= ny; j++) for (int i = 0; i < nx; i++) b.Ong(0, i * Lx, j * Ly, (i + 1) * Lx, j * Ly, dnV); for (int i = 0; i <= nx; i++) for (int j = 0; j < ny; j++) b.Ong(0, i * Lx, j * Ly, i * Lx, (j + 1) * Ly, dnV); }
        double xn = W / 2; if (kieuNguon == 1) xn = 0; b.Ong(0, xn, 0, xn, -4, 100); b.Nguon(xn, -4, 0);
        // nhanh dau: giua canh ngang cua moi hang, moi o 1 nhanh cheo 1 dau hoac 2 dau
        for (int j = 0; j <= ny; j++) for (int i = 0; i < nx; i++) { int n = rt.Next(0, 4); if (n == 0) continue; n = Math.Min(n, 2); double x = (i + 0.25) * Lx; double[] L = n == 1 ? new double[] { 1.0 } : new double[] { 0.6, 0.8 }; int[] dn = n == 1 ? new int[] { 25 } : new int[] { 32, 25 }; b.Chuoi(0, x, j * Ly, 0, 1, L, dn, null); }
        if (tuKieu > 0) TuTen(b, 0, tuKieu == 1 ? W : W * 0.75, H, "T1");
        return b;
    }
    // doi xung truc x = W/2: diem dat nhanh (i + 0,25)·Lx khong tu doi xung, nen MANG goc va mang LAT la hai ban ve cua cung mot he thong
    public static void RvS(int tu, int den)
    {
        string[] t0 = { "", "lat", "cat", "xao", "cat+xoay" }; int n = 0, loi = 0; int[] doi = new int[5]; double[] xau = new double[5]; string[] vd = new string[5]; Dictionary<string, int> cach = new Dictionary<string, int>();
        for (int hat = tu; hat < den; hat++)
        {
            Random r = new Random(hat * 13 + 5); int nx = r.Next(1, 4) * (r.Next(2) == 0 ? 1 : 2), ny = r.Next(1, 4); if (nx > 4) nx = 4; double Lx = 3 * r.Next(1, 4), Ly = 3 * r.Next(1, 4); int dnV = new int[] { 50, 65, 80, 100 }[r.Next(4)], kn = r.Next(4) == 0 ? 1 : 0, tk = r.Next(3); bool lien = r.Next(2) == 0; int st = r.Next();
            KetQuaMang g = null; for (int l = 0; l < 5; l++)
            {
                B b = LuoiDx(nx, ny, Lx, Ly, new Random(st), dnV, kn, lien, tk); if (l == 1) Lat(b, 0); if (l == 2) CatKhuc(b, new Random(hat)); if (l == 3) VeKhac(b, new Random(hat), true, true); if (l == 4) { CatKhuc(b, new Random(hat)); XoayB(b, 0.7 + hat % 5, 30, 20); }
                DauVaoMang dv = DvRv(tk == 0 ? null : HongRv(0.12), false); MangOng m; KetQuaMang k = Tinh(b, dv, out m); if (k.Loi.Count > 0) { loi++; if (loi < 4) Console.WriteLine("LOI hat " + hat + " " + Loi(k)); break; } if (l == 0) { g = k; n++; int c; cach.TryGetValue(k.CachGiai, out c); cach[k.CachGiai] = c + 1; continue; }
                double d = Math.Abs(k.PB / g.PB - 1); if (d > 1e-9) { doi[l]++; Console.WriteLine(t0[l] + " hat " + hat + " " + nx + "x" + ny + " o " + Lx + "x" + Ly + " DN" + dnV + " nguon " + kn + " tu " + tk + ": " + F4(g.PB) + " / " + F4(k.PB) + " (" + (100 * d).ToString("0.00") + " %, giai mang " + F4(g.PBMang) + ") N " + g.N + " khoi " + g.SoKhoiVong); if (d > xau[l]) { xau[l] = d; vd[l] = "hat " + hat + " luoi " + nx + "x" + ny + " o " + Lx + "x" + Ly + " DN" + dnV + " nguon " + kn + " tu " + tk + " lien " + lien + ": " + F4(g.PB) + " / " + F4(k.PB) + " (giai mang " + F4(g.PBMang) + ", " + g.N + " dau, khoi vong " + g.SoKhoiVong + ")"; } }
            }
        }
        Console.WriteLine("RvS " + n + " luoi, loi " + loi + " | " + string.Join(", ", new List<string>(cach.Keys).ConvertAll(delegate(string s) { return s + " " + cach[s]; }).ToArray())); string[] t = { "", "lat", "cat", "xao", "cat+xoay" }; for (int l = 1; l < 5; l++) Console.WriteLine("  " + t[l] + ": doi " + doi[l] + ", lon nhat " + (100 * xau[l]).ToString("0.0") + " % " + vd[l]);
    }
