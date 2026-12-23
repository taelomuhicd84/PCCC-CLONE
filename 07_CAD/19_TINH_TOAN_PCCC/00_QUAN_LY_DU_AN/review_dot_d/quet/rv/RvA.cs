    // ===== RV-A: phần thử của người soát (ghép vào cuối lớp Thu10_MangOng) =====
    static string F(double v) { return v.ToString("R", CultureInfo.InvariantCulture); }
    static string F4(double v) { return v.ToString("0.00000", CultureInfo.InvariantCulture); }
    // vòng đơn: nút q[v] cách đều 4 m (nx × ny ô), tải[v] = số đầu trên nhánh rẽ tại nút v, nguồn tại nút ng
    static B VongTai(int nx, int ny, int[] tai, int ng, int dnV)
    {
        B b = new B(); List<double[]> q = new List<double[]>();
        for (int i = 0; i < nx; i++) q.Add(new double[] { 4 * i, 0 });
        for (int j = 0; j < ny; j++) q.Add(new double[] { 4 * nx, 4 * j });
        for (int i = nx; i > 0; i--) q.Add(new double[] { 4 * i, 4 * ny });
        for (int j = ny; j > 0; j--) q.Add(new double[] { 0, 4 * j });
        for (int v = 0; v < q.Count; v++)
        {
            double[] a = q[v], c = q[(v + 1) % q.Count]; b.Ong(0, a[0], a[1], c[0], c[1], dnV);
            int n = v < tai.Length ? tai[v] : 0; if (n == 0) continue;
            double[] L = new double[n]; int[] dn = new int[n]; for (int i = 0; i < n; i++) { L[i] = i == 0 ? 1.0 : 2.5; dn[i] = n - i >= 3 ? 40 : n - i == 2 ? 32 : 25; }
            // hướng ra ngoài vòng: y = 0 ⇒ xuống, y = 4ny ⇒ lên, x = 4nx ⇒ phải, x = 0 ⇒ trái
            double ux = 0, uy = 0; if (a[1] == 0) uy = -1; else if (a[1] == 4 * ny) uy = 1; else if (a[0] == 0) ux = -1; else ux = 1;
            b.Chuoi(0, a[0], a[1], ux, uy, L, dn, null);
        }
        double xn = q[ng][0], yn = q[ng][1]; double vx = 0, vy = 0; if (yn == 0) vy = -1; else if (yn == 4 * ny) vy = 1; else if (xn == 0) vx = -1; else vx = 1;
        b.Ong(0, xn, yn, xn + 3 * vx, yn + 3 * vy, 100); b.Nguon(xn + 3 * vx, yn + 3 * vy, 0);
        return b;
    }
    static string TomA(KetQuaMang k) { return k.Loi.Count > 0 ? "LOI " + k.Loi[0] : "PB " + F4(k.PB) + " Qct " + F4(k.Qct) + " " + k.CachGiai + (k.CachGiai == "b212" ? " | giai mang PB " + F4(k.PBMang) + " Qct " + F4(k.QctMang) : ""); }
    public static void RvB()
    {
        // vòng 40 m (4 × 1 ô), nguồn ở nút 0 (góc); đối xứng qua nguồn: nút v ↔ 10 − v
        int n = 0, doi = 0, in_ = 0; double xau = 0; string vd = "";
        for (int t1 = 0; t1 <= 3; t1++) for (int t5 = 0; t5 <= 3; t5++) for (int t9 = 0; t9 <= 3; t9++)
        {
            if (t1 + t5 + t9 == 0) continue;
            int[] tai = new int[10]; tai[1] = t1; tai[5] = t5; tai[9] = t9;
            MangOng m; KetQuaMang k = Tinh(VongTai(4, 1, tai, 0, 65), DvRv(null, false), out m); if (k.Loi.Count > 0 || k.CachGiai != "b212") { Console.WriteLine(t1 + "," + t5 + "," + t9 + ": " + TomA(k)); continue; }
            string s = t1 + "," + t5 + "," + t9 + ": goc " + TomA(k); bool kh = false;
            for (int l = 0; l < 3; l++)
            {
                B b2 = VongTai(4, 1, tai, 0, 65); Lat(b2, l); MangOng m2; KetQuaMang k2 = Tinh(b2, DvRv(null, false), out m2); n++;
                double e = Math.Max(Math.Abs(k.PB / k2.PB - 1), Math.Abs(k.Qct / k2.Qct - 1)); if (e > 1e-9) { doi++; kh = true; s += "\n      lat " + l + ": " + TomA(k2); if (e > xau) { xau = e; vd = t1 + "," + t5 + "," + t9; } }
            }
            if (kh && in_++ < 12) Console.WriteLine(s);
        }
        Console.WriteLine("RvB vong 40 m DN65, dau o 4, 20, 36 m: " + n + " luot lat, doi " + doi + ", lon nhat " + (100 * xau).ToString("0.0") + " % (tai " + vd + ")");
    }
