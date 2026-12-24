    // Vùng tự động trên nhà đối xứng: 8 hướng xoay / lật + xáo thứ tự vẽ phải ra cùng PB, Qbom. kieu 0 vòng / khối (tối đa 2 đầu mỗi nhánh), 1 vòng 3 đầu mỗi nhánh, 2 cây chữ T hai phía, 3 vòng có nhánh cả hai phía ống
    static B NhaTd(Random r, int kieu)
    {
        if (kieu >= 4) { B g = kieu == 4 ? NhaTd(r, r.Next(4)) : LuoiDx(r.Next(1, 3) * 2, r.Next(1, 4), 3 * r.Next(1, 4), 3 * r.Next(1, 4), new Random(r.Next()), new int[] { 50, 65, 80, 100 }[r.Next(4)], 0, r.Next(2) == 0, r.Next(3)); foreach (DauTho d in g.dq.Dau) if (kieu == 4 && r.Next(3) == 0) d.K = Kg(8); return g; }
        int n = r.Next(3, 7); double W = 3.2 * n; int dnV = new int[] { 50, 65, 80, 100 }[r.Next(4)]; bool tu = r.Next(3) == 0; B b = new B();
        Func<int, int> so = delegate(int max) { int k = r.Next(8); return k == 0 ? 0 : k == 1 ? Math.Max(1, max - 1) : max; };
        Func<int, int[]> dnN = delegate(int k) { int[] d = new int[k]; for (int i = 0; i < k; i++) d[i] = k - i >= 3 ? 40 : k - i == 2 ? 32 : 25; return d; };
        Func<int, double[]> dai = delegate(int k) { double[] d = new double[k]; for (int i = 0; i < k; i++) d[i] = i == 0 ? 1.5 : 3; return d; };
        if (kieu == 0)
        {
            string[] tai = new string[r.Next(2, 5)]; for (int j = 0; j < tai.Length; j++) { tai[j] = ""; for (int i = 0; i < n; i++) tai[j] += so(2); }
            return NhaVong(W, 6 * (tai.Length - 1) * r.Next(1, 3), dnV, tu, tai);
        }
        if (kieu == 2)
        {
            double y = 0; b.Nguon(0, -4, 0); b.Ong(0, 0, -4, 0, 3.0 * n, dnV); for (int i = 0; i < n; i++) { y = 1.5 + 3 * i; foreach (int p in new int[] { -1, 1 }) { int k = so(4); if (k > 0) b.Chuoi(0, 0, y, p, 0, dai(k), dnN(k), null); } }
            if (tu) TuTen(b, 0, 0, 3.0 * n, "T1"); return b;
        }
        double H = kieu == 1 ? 20 : 8; b.Ong(0, 0, 0, W, 0, dnV); b.Ong(0, W, 0, W, H, dnV); b.Ong(0, W, H, 0, H, dnV); b.Ong(0, 0, H, 0, 0, dnV); b.Ong(0, W / 2, 0, W / 2, -5, 100); b.Nguon(W / 2, -5, 0); if (tu) TuTen(b, 0, W, H, "T1");
        for (int i = 0; i < n; i++) foreach (double y in new double[] { 0, H })
            foreach (int p in kieu == 1 ? new int[] { y == 0 ? 1 : -1 } : new int[] { 1, -1 }) { int k = so(kieu == 1 ? 3 : 1); if (k > 0) b.Chuoi(0, (i + 0.5) * W / n, y, 0, p, dai(k), dnN(k), null); }
        return b;
    }
    static void XaoVe(B b, Random r) { for (int i = b.dq.Doan.Count - 1; i > 0; i--) { int j = r.Next(i + 1); DoanTho t = b.dq.Doan[i]; b.dq.Doan[i] = b.dq.Doan[j]; b.dq.Doan[j] = t; } }
    public static void TdLat(int tu, int den)
    {
        int[] n = new int[6], doi = new int[6], doiQ = new int[6], loi = new int[6], bao = new int[6]; double[] xau = new double[6]; string[] vd = new string[6];
        for (int hat = tu; hat < den; hat++) for (int kieu = 0; kieu < 6; kieu++)
        {
            double[] pb = new double[8], qb = new double[8]; string ds = ""; bool hong = false; double S = new double[] { 30, 45, 60, 90, 120, 180, 240 }[hat % 7], qmin = hat % 5 == 0 ? 12 : 1;
            for (int l = 0; l < 8 && !hong; l++)
            {
                B b = NhaTd(new Random(hat * 6 + kieu), kieu); if (b.dq.Dau.Count < 2) { hong = true; break; } if ((l & 1) != 0) Lat(b, 0); if ((l & 2) != 0) Lat(b, 1); if ((l & 4) != 0) Lat(b, 2); if (l > 0) XaoVe(b, new Random(l));
                MangOng m; KetQuaMang k = Tinh(b, DvTd(b.dq.Hong.Count > 0 ? HongRv(0.12) : null, S, qmin), out m); if (k.Loi.Count > 0) { if (loi[kieu]++ < 2) Console.WriteLine("LOI kieu " + kieu + " hat " + hat + " huong " + l + ": " + k.Loi[0]); hong = true; break; }
                pb[l] = k.PB; qb[l] = k.Qbom; ds += " " + F4(k.PB); if (l == 0) foreach (string s in k.PhuongAnDauChuDao) if (s.StartsWith("Hàng cuối")) { bao[kieu]++; break; }
            }
            if (hong) continue; n[kieu]++; double a = 1e9, z = 0, qa = 1e9, qz = 0; for (int l = 0; l < 8; l++) { a = Math.Min(a, pb[l]); z = Math.Max(z, pb[l]); qa = Math.Min(qa, qb[l]); qz = Math.Max(qz, qb[l]); }
            if (qz / qa - 1 > 1e-8) doiQ[kieu]++; if (z / a - 1 > 1e-8) { doi[kieu]++; if (z / a > xau[kieu]) { xau[kieu] = z / a; vd[kieu] = "hat " + hat + " S " + S + ":" + ds; } }
        }
        for (int k = 0; k < 6; k++) Console.WriteLine("kieu " + k + ": " + n[k] + " nha, doi PB " + doi[k] + ", doi Qbom " + doiQ[k] + ", nang nhat " + F4(xau[k]) + " " + vd[k] + "; co dong 'Hang cuoi' " + bao[k] + ", loi " + loi[k]);
    }
