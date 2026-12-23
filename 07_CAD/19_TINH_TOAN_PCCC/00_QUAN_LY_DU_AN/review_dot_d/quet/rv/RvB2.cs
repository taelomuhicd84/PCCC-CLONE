    static void XoayB(B b, double goc, double gx, double gy)
    {
        double c = Math.Cos(goc), s = Math.Sin(goc); Func<double, double, double[]> q = delegate(double x, double y) { return new double[] { gx + x * c - y * s, gy + x * s + y * c }; }; double[] p;
        foreach (DoanTho d in b.dq.Doan) { p = q(d.X1, d.Y1); d.X1 = p[0]; d.Y1 = p[1]; p = q(d.X2, d.Y2); d.X2 = p[0]; d.Y2 = p[1]; } foreach (DauTho d in b.dq.Dau) { p = q(d.X, d.Y); d.X = p[0]; d.Y = p[1]; } foreach (HongTho d in b.dq.Hong) { p = q(d.X, d.Y); d.X = p[0]; d.Y = p[1]; }
        p = q(b.dq.Nguon[0], b.dq.Nguon[1]); b.dq.Nguon[0] = p[0]; b.dq.Nguon[1] = p[1]; if (b.dq.NguonHong != null) { p = q(b.dq.NguonHong[0], b.dq.NguonHong[1]); b.dq.NguonHong[0] = p[0]; b.dq.NguonHong[1] = p[1]; }
    }
    // cắt ống thứ i tại tỉ lệ t
    static void CatOng(B b, int i, double t) { DoanTho d = b.dq.Doan[i]; double x = d.X1 + t * (d.X2 - d.X1), y = d.Y1 + t * (d.Y2 - d.Y1), x2 = d.X2, y2 = d.Y2; d.X2 = x; d.Y2 = y; b.Ong(d.Tang, x, y, x2, y2, d.Dn); }
    static int OngGan(B b, double x, double y, double xm, double ym) { int tot = -1; double dm = 1e9; for (int i = 0; i < b.dq.Doan.Count; i++) { DoanTho d = b.dq.Doan[i]; double e = Math.Abs((d.X1 + d.X2) / 2 - xm) + Math.Abs((d.Y1 + d.Y2) / 2 - ym); if (e < dm) { dm = e; tot = i; } } return tot; }
    public static void RvB2()
    {
        // vòng 40 m: nguồn ở góc (0;0) (nút 0), xoay 40°, chỉ cắt hai ống kề nguồn ở chỗ khác nhau
        double xau = 0; string vd = ""; int n = 0, doi = 0;
        foreach (int dnV in new int[] { 40, 50, 65, 80 }) foreach (double goc in new double[] { 0, 40, 130, 220, 310 }) for (int t1 = 0; t1 <= 4; t1++) for (int t5 = 0; t5 <= 3; t5++) for (int t9 = 0; t9 <= 4; t9++)
        {
            if (t1 + t5 + t9 == 0) continue; int[] tai = new int[10]; tai[1] = t1; tai[5] = t5; tai[9] = t9;
            KetQuaMang[] k = new KetQuaMang[2];
            for (int l = 0; l < 2; l++)
            {
                B b = VongTai(4, 1, tai, 0, dnV); if (l == 1) { CatOng(b, OngGan(b, 0, 0, 2, 0), 0.2); CatOng(b, OngGan(b, 0, 0, 0, 2), 0.5); } XoayB(b, goc * Math.PI / 180, 100, 100); MangOng m; k[l] = Tinh(b, DvRv(null, false), out m);
            }
            if (k[0].Loi.Count + k[1].Loi.Count > 0 || k[0].CachGiai != "b212") continue; n++; double e = Math.Max(Math.Abs(k[0].PB / k[1].PB - 1), Math.Abs(k[0].Qct / k[1].Qct - 1)); if (e <= 1e-9) continue; doi++;
            if (e > xau) { xau = e; vd = "DN" + dnV + " goc " + goc + " tai " + t1 + "," + t5 + "," + t9 + ": lien " + TomA(k[0]) + " / cat " + TomA(k[1]); }
        }
        Console.WriteLine("RvB2 cat hai ong ke nguon (nha xoay): " + n + " luot, doi " + doi + ", lon nhat " + (100 * xau).ToString("0.0") + " %: " + vd);
        // lật gương: tìm mức đổi lớn nhất với cỡ ống vòng khác nhau, nhánh tới 4 đầu
        xau = 0; n = 0; doi = 0; double thap = 9; string vt = "";
        foreach (int dnV in new int[] { 40, 50, 65, 80 }) foreach (int[] vong in new int[][] { new int[] { 4, 1 }, new int[] { 4, 2 }, new int[] { 6, 2 } }) for (int t1 = 0; t1 <= 4; t1++) for (int t5 = 0; t5 <= 4; t5++) for (int t9 = 0; t9 <= 4; t9++)
        {
            int N = 2 * (vong[0] + vong[1]); int[] tai = new int[N]; tai[1] = t1; tai[N / 2] = t5; tai[N - 1] = t9; if (t1 + t5 + t9 == 0) continue; KetQuaMang[] k = new KetQuaMang[2];
            for (int l = 0; l < 2; l++) { B b = VongTai(vong[0], vong[1], tai, 0, dnV); if (l == 1) Lat(b, 2); MangOng m; k[l] = Tinh(b, DvRv(null, false), out m); }
            if (k[0].Loi.Count + k[1].Loi.Count > 0 || k[0].CachGiai != "b212") continue; n++; double e = Math.Max(Math.Abs(k[0].PB / k[1].PB - 1), Math.Abs(k[0].Qct / k[1].Qct - 1)); if (e <= 1e-9) continue; doi++;
            string s = "DN" + dnV + " " + vong[0] + "x" + vong[1] + " tai " + t1 + "," + t5 + "," + t9 + ": goc " + TomA(k[0]) + " / lat " + TomA(k[1]);
            if (e > xau) { xau = e; vd = s; } double th = Math.Min(k[0].PB, k[1].PB) / k[0].PBMang; if (th < thap) { thap = th; vt = s; }
        }
        Console.WriteLine("RvB2 lat guong qua duong cheo: " + n + " luot, doi " + doi + ", lon nhat " + (100 * xau).ToString("0.0") + " %: " + vd); Console.WriteLine("   ban thap so voi giai mang nhat: " + thap.ToString("0.000") + " " + vt);
    }
