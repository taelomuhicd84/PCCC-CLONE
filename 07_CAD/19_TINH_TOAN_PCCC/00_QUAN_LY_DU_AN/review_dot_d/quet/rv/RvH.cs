    public static void RvH()
    {
        DauVaoMang dv = DvRv(HongRieng(0.35), false); MangOng m; KetQuaMang k = Tinh(VongRieng(50, 2.0, 500.0, "GAN", 40.0, 520.0, "XA"), dv, out m); TrinhBayTl.DienSo(k, m, dv, null);
        foreach (string t in new string[] { "Áp cần tại nguồn họng", "Áp bơm — mạch họng riêng" }) { BuocTinh b = Buoc(k, t); Console.WriteLine(b.Ten + "\n   CT: " + b.CongThuc + "\n   " + b.ThaySo + "\n   = " + b.KetQua + "  [" + b.CanCu + "]"); }
        foreach (string s in k.So.GhiChu) Console.WriteLine("  ghi chu: " + s); foreach (string s in k.CanhBao) Console.WriteLine("  canh bao: " + s); foreach (string s in k.PhuongAnDauChuDao) Console.WriteLine("  pa: " + s);
        k = Tinh(VongRieng(50, 2.0, 500.0, "GAN"), dv, out m); TrinhBayTl.DienSo(k, m, dv, null); { BuocTinh b = Buoc(k, "Áp cần tại nguồn họng"); Console.WriteLine("CHI GAN: " + b.ThaySo + " = " + b.KetQua + "; PB_VT " + F4(k.PBVt)); }
        // K19 voi hong rieng: so "giai mang" in ra
        foreach (int c in new int[] { 0, 1 })
        {
            Func<B> dung = delegate { B b = VongRieng(50, 2.0, 500.0, "GAN"); if (c == 1) { b.dq.Doan.RemoveAll(delegate(DoanTho d) { return d.Y1 < 100; }); b.dq.Dau.Clear(); B v = VongTai(4, 1, new int[] { 0, 1, 0, 2, 0, 1 }, 0, 65); foreach (DoanTho d in v.dq.Doan) { d.Khoa = "V" + d.Khoa; b.dq.Doan.Add(d); } b.dq.Dau.AddRange(v.dq.Dau); b.dq.Nguon = v.dq.Nguon; } return b; };
            KetQuaMang a = Tinh(dung(), DvRv(HongRieng(0.35), false), out m), g = Tinh(dung(), DvRv(HongRieng(0.35), true), out m); Console.WriteLine((c == 0 ? "sprinkler CAY" : "sprinkler VONG") + ": 1/2Q " + a.CachGiai + " PB " + F4(a.PB) + " PBsp " + F4(a.PBSp) + " PBvt " + F4(a.PBVt) + " | K19 'giai mang' PB " + F4(a.PBMang) + " | chon Giai mang that: PB " + F4(g.PB) + " PBsp " + F4(g.PBSp) + " PBvt " + F4(g.PBVt));
        }
    }
