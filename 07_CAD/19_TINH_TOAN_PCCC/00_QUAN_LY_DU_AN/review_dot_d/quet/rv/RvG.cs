    // nguon hong bam giua ong + 2 mach hong rieng
    public static void RvG()
    {
        foreach (double xn in new double[] { 0, 5, 10, 20 }) foreach (int soMach in new int[] { 1, 2 }) foreach (bool dao in new bool[] { false, true })
        {
            B b = MangHaiTu(-1); b.Tang(1, "2", 4.2, 3.6);
            Action m1 = delegate { b.Ong(0, 0, 300, 20, 300, 65); TuTen(b, 0, 20, 300, "T1"); }, m2 = delegate { b.Ong(1, 0, 300, 20, 300, 65); TuTen(b, 1, 20, 300, "T2"); };
            if (soMach == 1) m1(); else if (dao) { m2(); m1(); } else { m1(); m2(); } b.dq.NguonHong = new double[] { xn, 300, 0 };
            MangOng m; KetQuaMang k = Tinh(b, DvRv(HongRieng(0.35), false), out m);
            Console.WriteLine("nguon hong bam tai x = " + xn + " tren ong 0..20 m, " + soMach + " mach" + (dao ? " (ve tang 2 truoc)" : "") + ": " + (k.Loi.Count > 0 ? "LOI " + k.Loi[0] : "PB_VT " + F4(k.PBVt) + " tu " + (k.TuHong >= 0 ? m.Nut[k.TuHong].Handle : "ao")) + (m.CanhBao.Count > 0 ? " | canh bao: " + m.CanhBao[0] : ""));
        }
    }
