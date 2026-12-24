    // Thời gian tính: vòng lớn nx × ny ô, nhánh 4 đầu hai phía, nhiều tủ họng chung mạch, vùng tự động
    static B NhaLon(int nx, int ny, int soTu)
    {
        B b = new B(); double A = 12, C = 13;
        for (int j = 0; j <= ny; j++) for (int i = 0; i < nx; i++) b.Ong(0, i * A, j * C, (i + 1) * A, j * C, 100);
        for (int i = 0; i <= nx; i++) for (int j = 0; j < ny; j++) b.Ong(0, i * A, j * C, i * A, (j + 1) * C, 100);
        b.Ong(0, nx * A / 2, 0, nx * A / 2, -6, 150); b.Nguon(nx * A / 2, -6, 0);
        for (int j = 0; j <= ny; j++) for (int i = 0; i < nx * 4; i++) foreach (int p in new int[] { -1, 1 }) { if (j == 0 && p < 0 && Math.Abs(i * 3 + 1.5 - nx * A / 2) < 0.1) continue; b.Chuoi(0, i * 3 + 1.5, j * C, 0, p, new double[] { 1.5, 3 }, new int[] { 32, 25 }, null); }
        for (int t = 0; t < soTu; t++) { double x = (t * 7.3) % (nx * A), y = (t % (ny + 1)) * C; b.Ong(0, x, y, x, y + 0.9, 50); TuTen(b, 0, x, y + 0.9, "T" + t); }
        return b;
    }
    public static void Tg()
    {
        foreach (int[] c in new int[][] { new int[] { 3, 2, 1 }, new int[] { 4, 3, 8 }, new int[] { 4, 3, 40 }, new int[] { 6, 4, 40 }, new int[] { 6, 4, 120 } })
            foreach (double s in new double[] { 120, 360 })
            {
                B b = NhaLon(c[0], c[1], c[2]); MangOng m; DateTime t0 = DateTime.Now; KetQuaMang kq = Tinh(b, DvTd(HongRv(0.35), s, 10), out m);
                Console.WriteLine(c[0] + "x" + c[1] + " o, " + b.dq.Dau.Count + " dau, " + c[2] + " tu, S " + s + ": " + (DateTime.Now - t0).TotalSeconds.ToString("0.00") + " s  PB " + kq.PB.ToString("0.0000") + " N " + kq.N + " K19 " + kq.PBMang.ToString("0.0000") + " " + Loi(kq) + " dong " + kq.PhuongAnDauChuDao.Count);
            }
    }
