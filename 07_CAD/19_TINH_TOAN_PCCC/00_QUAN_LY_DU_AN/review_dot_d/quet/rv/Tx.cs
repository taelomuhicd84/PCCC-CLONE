    // soi mot nha cua TdLat: moi huong in vung (toa do goc), PB, Ghi chu
    static string ToaTd(B b, NutMang n, int l) { double x = n.X, y = n.Y; return SoVn.Viet(x, 2) + ";" + SoVn.Viet(y, 2) + ";t" + n.Tang; }
    public static void TxSoi(int hat, int kieu)
    {
        double S = new double[] { 30, 45, 60, 90, 120, 180, 240 }[hat % 7], qmin = hat % 5 == 0 ? 12 : 1;
        for (int l = 0; l < 8; l++)
        {
            B b = NhaTd(new Random(hat * 6 + kieu), kieu); if ((l & 1) != 0) Lat(b, 0); if ((l & 2) != 0) Lat(b, 1); if ((l & 4) != 0) Lat(b, 2); if (l > 0) XaoVe(b, new Random(l));
            MangOng m; KetQuaMang k = Tinh(b, DvTd(b.dq.Hong.Count > 0 ? HongRv(0.12) : null, S, qmin), out m);
            Console.WriteLine("== huong " + l + " PB " + F4(k.PB) + " Qct " + F4(k.Qct) + " Qbom " + F4(k.Qbom) + " n " + k.N + " dang " + k.CachGiai + " h* " + ToaTd(b, m.Nut[k.DauChuDao], l) + " K " + F4(m.Nut[k.DauChuDao].K));
            foreach (string s in k.PhuongAnDauChuDao) Console.WriteLine("   GC " + s);
            string t = ""; List<string> ds = new List<string>(); foreach (int h in k.DauHoatDong) ds.Add(ToaTd(b, m.Nut[h], l) + ";K" + SoVn.Viet(m.Nut[h].K, 2)); Console.WriteLine("   vung " + string.Join(" | ", ds.ToArray()) + t);
            if (l == 0) { foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun) Console.WriteLine("   dau " + n.Id + " " + ToaTd(b, n, 0) + " K " + SoVn.Viet(n.K, 3)); foreach (DoanMang d in m.Doan) Console.WriteLine("   ong " + ToaTd(b, m.Nut[d.Tu], 0) + " -> " + ToaTd(b, m.Nut[d.Toi], 0) + " DN" + d.Dn + " L" + SoVn.Viet(d.L, 2)); }
        }
    }
