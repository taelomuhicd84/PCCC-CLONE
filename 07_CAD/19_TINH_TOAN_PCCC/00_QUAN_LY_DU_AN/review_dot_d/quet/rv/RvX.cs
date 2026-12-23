    // xuat mang + ket qua cho chuong trinh Python doc lap
    static string G17(double v) { return v.ToString("R", CultureInfo.InvariantCulture); }
    static B RiengV(int hat)
    {
        Random r = new Random(hat * 31 + 7); B b = r.Next(3) == 0 ? VongTai(4, 1, new int[] { 0, 1, 0, 2, 0, 1 }, 0, 65) : MangHaiTu(-1);
        b.Tang(1, "2", 4.2, 3.6); b.Tang(2, "3", 8.1, 3.4); b.dq.Tang[0].CaoOng = 3.2; int[] dns = { 40, 50, 65, 80, 100 }; int nm = r.Next(1, 4);
        for (int i = 0; i < nm; i++)
        {
            int t = r.Next(0, 3); double y0 = 500 + 200 * i; int kieu = r.Next(0, 5); double W = 10 + 5 * r.Next(0, 9), H = 6 + 4 * r.Next(0, 6); bool deu = r.Next(2) == 0; int d0 = dns[r.Next(1, 5)]; Func<int> dn = delegate { return deu ? d0 : dns[r.Next(1, 5)]; };
            List<double[]> ong = new List<double[]>(); // x1,y1,x2,y2,dn
            Action<double, double, double, double> o = delegate(double x1, double y1, double x2, double y2) { int d = dn(); ong.Add(new double[] { x1, y1, x2, y2, d }); b.Ong(t, x1, y1, x2, y2, d); };
            // vong 1
            o(0, y0, W, y0); o(W, y0, W, y0 + H); o(W, y0 + H, 0, y0 + H); o(0, y0 + H, 0, y0);
            if (kieu == 1 || kieu == 3) { int nn = r.Next(1, 4); for (int j = 0; j < nn; j++) { double x = Math.Round(W * (j + 1) / (nn + 1.0), 1) + 0.1 * r.Next(0, 5); o(x, y0, x, y0 + H); } }
            if (kieu == 2 || kieu == 3) { double c = r.Next(2) == 0 ? 0 : 3 + r.Next(0, 5), X = W + c, W2 = 8 + 4 * r.Next(0, 6), H2 = 6 + 4 * r.Next(0, 5); if (c > 0) o(W, y0, X, y0); o(X, y0, X + W2, y0); o(X + W2, y0, X + W2, y0 - H2); o(X + W2, y0 - H2, X, y0 - H2); o(X, y0 - H2, X, y0); }
            // nguon
            double nx, ny; int ng = r.Next(3); if (ng == 2 && nm > 1) ng = 1; if (ng == 0) { nx = 0; ny = y0; } else if (ng == 1) { nx = -4 - r.Next(0, 8); ny = y0; o(nx, ny, 0, y0); } else { nx = Math.Round(0.37 * W, 1); ny = y0; }
            if (i == 0) b.dq.NguonHong = new double[] { nx, ny, t };
            int nt = r.Next(1, 5); int soOng = ong.Count;
            for (int j = 0; j < nt; j++)
            {
                double[] q = ong[r.Next(soOng)]; double f = r.Next(4) == 0 ? 0 : 0.1 + 0.8 * r.NextDouble(), x = Math.Round(q[0] + f * (q[2] - q[0]), 2), y = Math.Round(q[1] + f * (q[3] - q[1]), 2); string ten = "M" + i + "T" + j;
                if (r.Next(2) == 0) TuTen(b, t, x, y, ten);
                else { double l = 1.5 + r.Next(0, 6), ux = q[1] == q[3] ? 0 : 1, uy = q[1] == q[3] ? 1 : 0; if (r.Next(2) == 0) { ux = -ux; uy = -uy; } b.Ong(t, x, y, x + ux * l, y + uy * l, dns[r.Next(0, 3)]); TuTen(b, t, x + ux * l, y + uy * l, ten); }
            }
        }
        return b;
    }
    static DauVaoMang DvX(int hat, bool rieng, int luon)
    {
        Random r = new Random(hat * 17 + 3); HongTl h = HongRv(0.1 + 0.05 * r.Next(0, 8)); h.Rieng = rieng; h.SoTia = r.Next(1, 3); h.QTia = 2.5 + 0.3 * r.Next(0, 4); h.QThem = r.Next(4) == 0 ? 5 : 0; DauVaoMang dv = DvRv(h, luon == 1);
        dv.CucBoChiTiet = r.Next(3) == 0; dv.PCB1 = 0.01 * r.Next(0, 5); dv.PCB2 = 0.01 * r.Next(0, 3); dv.ZBom = -1 + 0.5 * r.Next(0, 5); dv.ZNuoc = dv.ZBom + r.Next(-3, 5); dv.SoTruc = r.Next(1, 3); dv.QNgoai = r.Next(2) == 0 ? 0 : 5 * r.Next(2, 6); dv.TNgoaiH = r.Next(1, 4); dv.TPhut = 30 * r.Next(1, 3);
        int nv = r.Next(0, 4); for (int i = 0; i < nv; i++) dv.VeBom.Add(new DoanVeBom { Dn = new int[] { 80, 100, 125, 150 }[r.Next(4)], L = 5 + r.Next(0, 40), CaQ = r.Next(2) == 0, Hut = i == nv - 1 && r.Next(2) == 0 });
        return dv;
    }
    static void XuatX(System.IO.TextWriter w, string ten, MangOng m, DauVaoMang dv, KetQuaMang k)
    {
        w.WriteLine("NET " + ten); foreach (NutMang n in m.Nut) w.WriteLine("N " + n.Id + " " + G17(n.X) + " " + G17(n.Y) + " " + G17(n.Z) + " " + G17(n.ZDau) + " " + n.Loai + " " + G17(n.K));
        foreach (DoanMang d in m.Doan) { HangB2 hb; double kt; if (dv.HangOng.TryGetValue(d.Dn, out hb)) kt = hb.Kt; else { string cb; HangB2 h2 = Bang7336.OngTheoDn(dv.LoaiOng, d.Dn, out cb); kt = h2 == null ? double.NaN : h2.Kt; } if (!double.IsNaN(d.KtGhiDe)) kt = d.KtGhiDe; w.WriteLine("E " + d.Id + " " + d.Tu + " " + d.Toi + " " + G17(d.L) + " " + d.Dn + " " + G17(kt)); }
        w.WriteLine("S " + m.NutNguon + " " + string.Join(" ", Array.ConvertAll(m.NutNguonHong.ToArray(), delegate(int x) { return x.ToString(); })));
        HongTl g = dv.Hong; w.WriteLine("P " + (g == null ? "khong 0 0 0 0 0" : (g.Rieng ? "rieng" : "chung") + " " + g.SoTia + " " + G17(g.QTia) + " " + G17(HongBom.PvtTaiTu(g)) + " " + G17(g.QMin1Tia) + " " + G17(g.QThem)) + " " + (dv.CucBoChiTiet ? 1 : 0) + " " + G17(dv.PCB1) + " " + G17(dv.PCB2) + " " + G17(dv.ZBom) + " " + G17(dv.ZNuoc) + " " + dv.SoTruc + " " + G17(dv.QNgoai) + " " + G17(dv.TNgoaiH) + " " + G17(dv.TPhut) + " " + (dv.LuonGiaiMang ? 1 : 0) + " " + G17(k.Q1) + " " + G17(k.Qyc) + " " + G17(dv.KMacDinh));
        foreach (DoanVeBom v in dv.VeBom) { double kt = dv.HangOng[v.Dn].Kt, d = dv.HangOng[v.Dn].DTrong(); w.WriteLine("V " + v.Dn + " " + G17(v.L) + " " + (v.CaQ ? 1 : 0) + " " + (v.Hut ? 1 : 0) + " " + G17(kt) + " " + G17(d)); }
        w.WriteLine("H " + string.Join(" ", Array.ConvertAll(k.DauHoatDong.ToArray(), delegate(int x) { return x.ToString(); })));
        w.WriteLine("R " + (k.Loi.Count > 0 ? "LOI" : "ok") + " " + (k.CachGiai == "" ? "-" : k.CachGiai) + " " + k.TuHong + " " + G17(k.Rc) + " " + G17(k.PBVt) + " " + G17(k.PBSp) + " " + G17(k.PBHong) + " " + G17(k.PB) + " " + G17(k.Qct) + " " + G17(k.QNguon) + " " + G17(k.Qbom) + " " + G17(k.WBe) + " " + G17(k.PBMang) + " " + G17(k.QctMang) + " " + G17(k.ApHong) + " " + G17(k.ApBoDieuKhien) + " " + G17(k.PNguon) + " " + G17(k.PJ) + " " + G17(k.VMax));
        if (k.Loi.Count > 0) w.WriteLine("L " + k.Loi[0].Replace("\n", " ")); foreach (KqDoan d in k.Doan) if (d.VeBom) w.WriteLine("B " + G17(d.Q) + " " + G17(d.V) + " " + G17(d.DeltaP) + " " + G17(d.PDau) + " " + G17(d.PCuoi)); w.WriteLine("LM " + k.LoiMang); w.WriteLine("END");
    }
    public static void RvX(int tu, int den, string tep)
    {
        int n = 0, loi = 0; Dictionary<string, int> dl = new Dictionary<string, int>();
        using (System.IO.StreamWriter w = new System.IO.StreamWriter(tep, false, new System.Text.UTF8Encoding(false)))
            for (int hat = tu; hat < den; hat++) for (int luon = 0; luon < 2; luon++)
            {
                DauVaoMang dv = DvX(hat, true, luon); MangOng m; KetQuaMang k = Tinh(RiengV(hat), dv, out m); n++; if (k.Loi.Count > 0) { loi++; int c; string kh = k.Loi[0].Length > 60 ? k.Loi[0].Substring(0, 60) : k.Loi[0]; dl.TryGetValue(kh, out c); dl[kh] = c + 1; }
                XuatX(w, hat + "/" + luon, m, dv, k);
            }
        Console.WriteLine("RvX " + n + " luot, loi " + loi); foreach (KeyValuePair<string, int> p in dl) Console.WriteLine("   " + p.Value + " x " + p.Key);
    }
