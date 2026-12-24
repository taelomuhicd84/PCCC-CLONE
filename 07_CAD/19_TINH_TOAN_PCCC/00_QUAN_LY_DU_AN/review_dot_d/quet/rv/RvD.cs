    // lưới nx × ny nút, ô a × c m, DN dnV; tai[v] đầu trên nhánh xiên tại nút v (v = ny·cột + hàng); nguồn nối nút ng, hoặc giữa ống (ng < 0: giữa ống dưới cùng cột −ng−1 và −ng)
    static B LuoiTai(int nx, int ny, double a, double c, int[] tai, int ng, int dnV)
    {
        B b = new B();
        for (int v = 0; v < nx * ny; v++)
        {
            double x = a * (v / ny), y = c * (v % ny); if (v / ny + 1 < nx) b.Ong(0, x, y, x + a, y, dnV); if (v % ny + 1 < ny) b.Ong(0, x, y, x, y + c, dnV);
            int n = tai[v]; if (n == 0) continue; double[] L = new double[n]; int[] dn = new int[n]; for (int i = 0; i < n; i++) { L[i] = i == 0 ? 0.5 : 0.45; dn[i] = n - i >= 3 ? 40 : n - i == 2 ? 32 : 25; } b.Chuoi(0, x, y, 0.6, 0.8, L, dn, null);
        }
        double xn = ng >= 0 ? a * (ng / ny) : a * (-ng - 1) + a / 2, yn = ng >= 0 ? c * (ng % ny) : 0; b.Ong(0, xn, yn, xn - 0.6, yn - 0.8, 100); b.Nguon(xn - 0.6, yn - 0.8, 0); return b;
    }
    // ngẫu nhiên: tải khác nhau từng nút, lật gương 3 kiểu / cắt khúc / xoay + cắt
    public static void RvD(int tu, int den, int giuaOng)
    {
        int[] so = new int[4], doi = new int[4]; double[] xau = new double[4]; string[] vd = { "", "", "", "" }; double thap = 9; string vt = ""; string[] ten = { "lat guong", "cat khuc", "xao thu tu + dao chieu", "xoay + cat khuc" }; int inRa = 0;
        for (int hat = tu; hat < den; hat++)
        {
            Random r = new Random(hat); int nx = r.Next(2, 5), ny = r.Next(2, 4); if (nx * ny == 4) nx = 3; int[] tai = new int[nx * ny]; int tong = 0; for (int i = 0; i < tai.Length; i++) { tai[i] = r.Next(3) == 0 ? r.Next(1, 4) : 0; tong += tai[i]; } if (tong == 0) continue;
            double a = r.Next(2) == 0 ? 4 : 3, c = r.Next(2) == 0 ? a : 4; int ng = giuaOng == 1 ? -r.Next(1, nx) : r.Next(nx * ny); int dnV = new int[] { 50, 65, 80 }[r.Next(3)]; Func<B> dung = delegate { return LuoiTai(nx, ny, a, c, tai, ng, dnV); };
            MangOng m; KetQuaMang k = Tinh(dung(), DvRv(null, false), out m); if (k.Loi.Count > 0 || k.CachGiai != "b212") continue;
            for (int kieu = 0; kieu < 4; kieu++) for (int l = 0; l < 3; l++)
            {
                B b2 = dung(); if (kieu == 0) Lat(b2, l); else if (kieu == 1) CatKhuc(b2, new Random(hat * 7 + l)); else if (kieu == 2) VeKhac(b2, new Random(hat * 11 + l), true, true); else { XoayB(b2, (l + 1) * 0.37 + hat, 500, 300); CatKhuc(b2, new Random(hat * 5 + l)); }
                MangOng m2; KetQuaMang k2 = Tinh(b2, DvRv(null, false), out m2); so[kieu]++; double e = k2.Loi.Count > 0 ? 9 : Math.Max(Math.Abs(k.PB / k2.PB - 1), Math.Abs(k.Qct / k2.Qct - 1)); if (e <= 1e-7) continue; doi[kieu]++;
                string s = "hat " + hat + " luoi " + nx + "x" + ny + " o " + a + "x" + c + " DN" + dnV + " nguon " + ng + " tai " + string.Join(",", Array.ConvertAll(tai, delegate(int x) { return x.ToString(); })) + " (" + l + "): " + TomA(k) + " / " + TomA(k2);
                if (e > xau[kieu]) { xau[kieu] = e; vd[kieu] = s; } if (k2.Loi.Count == 0) { double th = Math.Min(k.PB, k2.PB) / k.PBMang; if (th < thap) { thap = th; vt = s; } }
            }
        }
        Console.WriteLine("RvD " + tu + "-" + den + (giuaOng == 1 ? " (nguon cap giua ong)" : " (nguon cap tai nut)")); for (int i = 0; i < 4; i++) Console.WriteLine("  " + ten[i] + ": doi " + doi[i] + "/" + so[i] + ", lon nhat " + (100 * xau[i]).ToString("0.0") + " %: " + vd[i]); Console.WriteLine("  ban thap nhat so voi giai mang " + thap.ToString("0.000") + ": " + vt);
    }
