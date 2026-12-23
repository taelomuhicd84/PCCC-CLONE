    static KetQuaMang TuRieng(int dnV, bool luon, double pl, params object[] tu) { MangOng m; KetQuaMang k = Tinh(VongRieng(dnV, tu), DvRv(HongRieng(pl), luon), out m); if (k.Loi.Count == 0 && k.TuHong >= 0) k.Nhom = m.Nut[k.TuHong].Handle; return k; }
    public static void RvE()
    {
        foreach (int dnV in new int[] { 50, 65, 80 }) foreach (double pl in new double[] { 0.15, 0.35 }) foreach (bool luon in new bool[] { false, true })
        {
            KetQuaMang g = TuRieng(dnV, luon, pl, 2.0, 500.0, "GAN"), x = TuRieng(dnV, luon, pl, 40.0, 520.0, "XA"), h = TuRieng(dnV, luon, pl, 2.0, 500.0, "GAN", 40.0, 520.0, "XA");
            Console.WriteLine("vong rieng 40x20 DN" + dnV + " P lang " + pl + (luon ? " GIAI MANG" : " 1/2 QVT") + ": chi GAN PB_VT " + F4(g.PBVt) + "; chi XA " + F4(x.PBVt) + "; ca hai " + F4(h.PBVt) + " (chon " + h.Nhom + ")" + "; PB in ra: chi GAN " + F4(g.PB) + ", ca hai " + F4(h.PB) + (h.PBVt < g.PBVt - 1e-9 ? "  <-- them tu XA thi PB_VT GIAM " + (100 * (1 - h.PBVt / g.PBVt)).ToString("0.0") + " %" : ""));
        }
        // quét: mạch riêng ngẫu nhiên, nhiều tủ: PB_VT in ra so với lớn nhất của từng tủ một (cùng cách ½ QVT)
        int n = 0, thap = 0; double xau = 0; string vd = "";
        for (int hat = 0; hat < 1500; hat++)
        {
            MangOng m; DauVaoMang d0 = DvRv(HongRieng(0.35), false); KetQuaMang nua = Tinh(RiengNgau(hat, 3), d0, out m); if (nua.Loi.Count > 0 || nua.TuHong < 0 || !nua.ThayRc.Contains("½ QVT")) continue;
            List<int> tu = new List<int>(); foreach (NutMang x in m.Nut) if (x.Loai == LoaiNut.Hong) tu.Add(x.Id); double mx = 0; string ten = "";
            foreach (int c in tu) { foreach (int v in tu) m.Nut[v].Loai = v == c ? LoaiNut.Hong : LoaiNut.Thuong; KetQuaMang kq = GiaiMang.Giai(m, d0); if (kq.Loi.Count == 0 && kq.TuHong == c && kq.PBVt > mx) { mx = kq.PBVt; ten = m.Nut[c].Handle; } }
            n++; if (nua.PBVt < mx - 1e-9) { thap++; double e = 1 - nua.PBVt / mx; if (e > xau) { xau = e; vd = "hat " + hat + ": in ra " + F4(nua.PBVt) + " (tu " + m.Nut[nua.TuHong].Handle + "), chi tu " + ten + " " + F4(mx); } }
        }
        Console.WriteLine("RvE mach rieng ngau nhien 3 tu: " + n + " mach co vong, PB_VT in ra THAP hon mot tu tinh rieng: " + thap + ", nang nhat " + (100 * xau).ToString("0.0") + " % (" + vd + ")");
    }
