// Thu review C4 (khong thuoc repo). C# 5.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public static class ThuRv
{
    class B
    {
        public DuLieuQuet dq = new DuLieuQuet();
        int dem;
        public B() { Tang(0, "1", 0, 0); }
        public B Tang(int chi, string ten, double caoSan, double caoOng)
        { TangQuet t = new TangQuet(); t.Chi = chi; t.Ten = ten; t.CaoSan = caoSan; t.CaoOng = caoOng; dq.Tang.Add(t); return this; }
        public DoanTho Ong(int tang, double x1, double y1, double x2, double y2, int dn)
        {
            DoanTho d = new DoanTho(); d.Khoa = "H" + (++dem) + "#0"; d.Tang = tang; d.X1 = x1; d.Y1 = y1; d.X2 = x2; d.Y2 = y2; d.Dn = dn; d.NguonDn = dn > 0 ? "xdata" : "";
            dq.Doan.Add(d); return d;
        }
        public string Dau(int tang, double x, double y) { DauTho d = new DauTho(); d.Handle = "D" + (++dem); d.Tang = tang; d.X = x; d.Y = y; dq.Dau.Add(d); return d.Handle; }
        public void Nguon(double x, double y, int tang) { dq.Nguon = new double[] { x, y, tang }; }
        public List<string> Chuoi(int tang, double x0, double y0, double ux, double uy, double[] L, int[] dn)
        {
            List<string> ds = new List<string>(); double x = x0, y = y0;
            for (int i = 0; i < L.Length; i++) { double x2 = x + ux * L[i], y2 = y + uy * L[i]; Ong(tang, x, y, x2, y2, dn[i]); ds.Add(Dau(tang, x2, y2)); x = x2; y = y2; }
            return ds;
        }
        public void Tu(string h, double x, double y) { HongTho t = new HongTho(); t.Handle = h; t.X = x; t.Y = y; dq.Hong.Add(t); }
    }

    static double Kg(double gpm) { return gpm * 0.0630902 / Math.Sqrt(0.00689476); }
    static Dictionary<int, HangB2> KhiNuoc()
    {
        double[,] t = { { 15, 16.3, 0.18 }, { 20, 21.8, 0.926 }, { 25, 27.9, 3.65 }, { 32, 36.7, 16.5 }, { 40, 42, 34.5 }, { 50, 54, 135 }, { 65, 69.1, 517 },
                        { 80, 81.5, 1262 }, { 90, 94, 2725 }, { 100, 106, 5205 }, { 125, 132, 16940 }, { 150, 157, 43000 } };
        Dictionary<int, HangB2> d = new Dictionary<int, HangB2>();
        for (int i = 0; i < t.GetLength(0); i++) { HangB2 h = new HangB2(); h.Loai = "khi_nuoc"; h.Dn = (int)t[i, 0]; h.Od = t[i, 1]; h.Day = 0; h.Kt = t[i, 2]; h.MacDinh = true; d[h.Dn] = h; }
        return d;
    }
    static DauVaoMang Dv()
    {
        DauVaoMang dv = new DauVaoMang();
        dv.Nhom = "1"; dv.I = 0.08; dv.Qmin = 1; dv.Smin = 6; dv.TPhut = 60; dv.LMax = 4; dv.KMacDinh = Kg(5.6); dv.HangOng = KhiNuoc();
        dv.CachVung = "DaGiac"; dv.OmegaMax = 12; dv.Q1 = 1.2;
        return dv;
    }
    static HongTl Hong() { HongTl h = new HongTl(); h.SoTia = 1; h.QTia = 2.6; h.PLang = 0.6; h.LVoiThuc = 20; h.Kp = 0.012; h.Dn = 50; return h; }
    static List<double[]> Hop(MangOng m, int tang, double x0c, double y0c, double x1c, double y1c)
    {
        double x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9;
        foreach (NutMang n in m.Nut)
            if (n.Loai == LoaiNut.DauPhun && (tang < 0 || n.Tang == tang) && n.X >= x0c && n.X <= x1c && n.Y >= y0c && n.Y <= y1c)
            { x0 = Math.Min(x0, n.X); y0 = Math.Min(y0, n.Y); x1 = Math.Max(x1, n.X); y1 = Math.Max(y1, n.Y); }
        return new List<double[]> { new double[] { x0 - 0.3, y0 - 0.3 }, new double[] { x1 + 0.3, y0 - 0.3 }, new double[] { x1 + 0.3, y1 + 0.3 }, new double[] { x0 - 0.3, y1 + 0.3 } };
    }
    static KetQuaMang Tinh(B b, DauVaoMang dv, out MangOng m) { return Tinh(b, dv, out m, -1e9, -1e9, 1e9, 1e9); }
    static KetQuaMang Tinh(B b, DauVaoMang dv, out MangOng m, double x0, double y0, double x1, double y1)
    {
        m = DungDoThi.Dung(b.dq, dv);
        if (dv.CachVung == "DaGiac" && dv.DaGiac == null) dv.DaGiac = Hop(m, -1, x0, y0, x1, y1);
        return GiaiMang.Giai(m, dv);
    }
    static int NutTai(MangOng m, double x, double y, int tang)
    { foreach (NutMang n in m.Nut) if (n.Tang == tang && Math.Abs(n.X - x) < 1e-6 && Math.Abs(n.Y - y) < 1e-6) return n.Id; return -1; }
    static string Xy(MangOng m, int v) { if (v < 0 || v >= m.Nut.Count) return "-"; NutMang n = m.Nut[v]; return "(" + n.X.ToString("0.##", CultureInfo.InvariantCulture) + ";" + n.Y.ToString("0.##", CultureInfo.InvariantCulture) + (n.Tang != 0 ? ";t" + n.Tang : "") + ")"; }
    static string F(double x) { return x.ToString("0.000000", CultureInfo.InvariantCulture); }
    static double PN(KetQuaMang kq, int nut) { foreach (KqNut n in kq.Nut) if (n.Nut == nut) return n.P; return double.NaN; }

    static void In(string ten, KetQuaMang kq, MangOng m, long ms)
    {
        Console.WriteLine("=== " + ten + " (" + ms + " ms)");
        if (kq.Loi.Count > 0) { Console.WriteLine("  LOI: " + string.Join(" | ", kq.Loi.ToArray())); return; }
        Console.WriteLine("  cach=" + kq.CachGiai + " skv=" + kq.SoKhoiVong + " N=" + kq.N + " E=" + Xy(m, kq.NutE) + " n=" + Xy(m, kq.NutM) + " x=" + Xy(m, kq.NutS)
            + " h*=" + Xy(m, kq.DauChuDao));
#if MOI
        foreach (int[] k in kq.NutKhoi) Console.WriteLine("  khoi n=" + Xy(m, k[0]) + " x=" + Xy(m, k[1]) + " doan=" + k[2] + " loai=" + k[3]);
#endif
        Console.WriteLine("  Qct=" + F(kq.Qct) + " PNguon=" + F(kq.PNguon) + " QNguon=" + F(kq.QNguon) + " PB=" + F(kq.PB) + " hongThang=" + kq.HongThang
            + " tu=" + Xy(m, kq.TuHong) + " j=" + Xy(m, kq.NutRe) + " Psp(j)=" + F(kq.PSpNutRe) + " Phong(j)=" + F(kq.PHongNutRe) + " ApHong=" + F(kq.ApHong) + " kiemCheo=" + kq.SaiSoKiemCheo);
        foreach (string s in kq.PhuongAnDauChuDao) Console.WriteLine("  PA: " + s);
        foreach (string s in kq.CanhBao) Console.WriteLine("  CB: " + s);
#if MOI
        int rong = 0; foreach (KqDoan d in kq.Doan) if (string.IsNullOrEmpty(d.Nhan)) rong++;
        try
        {
            TrinhBayTl.DienSo(kq, m, DvCuoi, null);
            foreach (BuocTinh b in kq.So.Buoc) if (b.Nhom != null && b.Nhom.StartsWith("3.")) Console.WriteLine("  TM3: " + b.Ten + " | " + b.ThaySo + " | " + b.KetQua);
        }
        catch (Exception ex) { Console.WriteLine("  DienSo NEM: " + ex.GetType().Name + " " + ex.Message); }
        Console.WriteLine("  doan thieu nhan: " + rong);
#endif
    }
    static DauVaoMang DvCuoi;

    static KetQuaMang Chay(string ten, B b, DauVaoMang dv, out MangOng m, double x0, double y0, double x1, double y1)
    {
        Stopwatch sw = Stopwatch.StartNew();
        DvCuoi = dv;
        KetQuaMang kq = Tinh(b, dv, out m, x0, y0, x1, y1);
        sw.Stop();
        In(ten, kq, m, sw.ElapsedMilliseconds);
        return kq;
    }
    static KetQuaMang Chay(string ten, B b, DauVaoMang dv, out MangOng m) { return Chay(ten, b, dv, out m, -1e9, -1e9, 1e9, 1e9); }

    // ---- A: hai vong duoi khop v (E = v), vong A co 2 hang tren canh day; tu hong tuy chon
    static B HaiVong(double tuX, double tuY)
    {
        B b = new B();
        b.Ong(0, 0, 5, 0, 0, 100);
        b.Ong(0, 0, 0, -12, 0, 50); b.Ong(0, -12, 0, -12, -6, 50); b.Ong(0, -12, -6, -1, -6, 50); b.Ong(0, -1, -6, 0, 0, 50);
        b.Chuoi(0, -10, -6, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        b.Chuoi(0, -4, -6, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        b.Ong(0, 0, 0, 12, 0, 40); b.Ong(0, 12, 0, 12, -4, 40); b.Ong(0, 12, -4, 1, -4, 40); b.Ong(0, 1, -4, 0, 0, 40);
        b.Chuoi(0, 12, -4, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 25, 25, 25 });
        b.Nguon(0, 5, 0);
        if (!double.IsNaN(tuX)) b.Tu("TU1", tuX, tuY);
        return b;
    }

    // ---- A6: v -> nhanh cay trai (2 dau) + cau xuong w(0;-3) -> vong duoi w (x = w != E = v)
    static B VongSau(double tuX, double tuY)
    {
        B b = new B();
        b.Ong(0, 0, 5, 0, 0, 100);
        b.Chuoi(0, 0, 0, -1, 0, new double[] { 3, 3 }, new int[] { 32, 25 });
        b.Ong(0, 0, 0, 0, -3, 65);
        b.Ong(0, 0, -3, 8, -3, 50); b.Ong(0, 8, -3, 8, -9, 50); b.Ong(0, 8, -9, -4, -9, 50); b.Ong(0, -4, -9, -4, -3, 50); b.Ong(0, -4, -3, 0, -3, 50);
        b.Chuoi(0, 6, -9, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        b.Chuoi(0, 1, -9, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        b.Nguon(0, 5, 0);
        if (!double.IsNaN(tuX)) b.Tu("TU1", tuX, tuY);
        return b;
    }

    // ---- B: ong gop doc y = 0, 5 vong treo duoi, moi vong 2 hang (bat doi xung khac nhau)
    static B NamVong(int soVong)
    {
        B b = new B();
        b.Ong(0, 0, 5, 0, 0, 100);
        double[] lech = { 0, 2, 5, 1, 4, 3, 6 };
        int[] dnPhai = { 50, 40, 65, 50, 32, 40, 50 };
        b.Ong(0, 0, 0, 20 * (soVong - 1), 0, 100);
        for (int i = 0; i < soVong; i++)
        {
            double xi = 20 * i, xl = xi - 3, xr = xi + 3 + lech[i];
            b.Ong(0, xi, 0, xi, -2, 65);
            b.Ong(0, xi, -2, xl, -2, 50); b.Ong(0, xl, -2, xl, -8, 50); b.Ong(0, xl, -8, xr, -8, 50);
            b.Ong(0, xr, -8, xr, -2, dnPhai[i]); b.Ong(0, xr, -2, xi, -2, dnPhai[i]);
            b.Chuoi(0, xi - 2, -8, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
            b.Chuoi(0, xi + 2 + 0.5 * lech[i], -8, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 });
        }
        b.Nguon(0, 5, 0);
        return b;
    }

    // ---- C: luoi 2 vong, dau nam tren ong giua x = 10 (S chi gom dau ⇒ lan 2)
    static B LuoiGiua(bool srcGiua)
    {
        B b = new B();
        b.Ong(0, 0, 0, 0, 10, 100); b.Ong(0, 0, 0, 20, 0, 100); b.Ong(0, 0, 10, 20, 10, 100); b.Ong(0, 20, 0, 20, 10, 100);
        b.Ong(0, 10, 0, 10, 10, 32);
        foreach (double y in new double[] { 2, 4, 6, 8 }) b.Dau(0, 10, y);
        if (srcGiua) { b.Ong(0, 10, 10, 10, 13, 100); b.Nguon(10, 13, 0); } else b.Nguon(0, 5, 0);
        return b;
    }

    // ---- D: hai vong chung canh (theta), hang treo tu day
    static B Theta(double xSrc)
    {
        B b = new B();
        b.Ong(0, 0, 0, 20, 0, 80); b.Ong(0, 20, 0, 20, 10, 80); b.Ong(0, 20, 10, 0, 10, 80); b.Ong(0, 0, 10, 0, 0, 80);
        b.Ong(0, 10, 0, 10, 10, 50);
        b.Chuoi(0, 5, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        b.Chuoi(0, 15, 0, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 });
        b.Ong(0, xSrc, 10, xSrc, 14, 100); b.Nguon(xSrc, 14, 0);
        return b;
    }

    // ---- E: vong don, x nam giua hai R tren cung ngan (khe giua hai R lon hon khe qua x)
    static B VongXGiua()
    {
        B b = new B();
        b.Ong(0, 0, 0, 30, 0, 100); b.Ong(0, 30, 0, 30, 10, 100); b.Ong(0, 30, 10, 0, 10, 100); b.Ong(0, 0, 10, 0, 0, 100);
        b.Chuoi(0, 20, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        b.Chuoi(0, 20, 10, 0, 1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        b.Ong(0, 30, 5, 34, 5, 100); b.Nguon(34, 5, 0);
        return b;
    }

    // ---- H: hai tang, moi tang mot vong + 2 ong dung, vung o CA HAI tang (DaGiac TangVung -1)
    static B HaiTangHaiVung()
    {
        B b = new B();
        b.Tang(1, "2", 3.6, 0);
        for (int t = 0; t < 2; t++) { b.Ong(t, 0, 0, 20, 0, 100); b.Ong(t, 20, 0, 20, 10, 100); b.Ong(t, 20, 10, 0, 10, 100); b.Ong(t, 0, 10, 0, 0, 100); }
        b.Chuoi(1, 10, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 32, 25 });
        b.Chuoi(0, 10, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 32, 25 });
        string[,] od = { { "OD1", "0", "0" }, { "OD2", "20", "10" } };
        for (int i = 0; i < 2; i++) for (int t = 0; t < 2; t++)
            { OngDungTho o = new OngDungTho(); o.Handle = od[i, 0] + "_" + t; o.Ten = od[i, 0]; o.Tang = t; o.X = double.Parse(od[i, 1]); o.Y = double.Parse(od[i, 2]); o.Dn = 100; b.dq.OngDung.Add(o); }
        b.Ong(0, 10, 10, 10, 14, 100); b.Nguon(10, 14, 0);
        return b;
    }

    static B G9bTu(double x, double y, int tang)
    {
        B b = new B();
        b.Tang(1, "2", 3.6, 0);
        for (int t = 0; t < 2; t++) { b.Ong(t, 0, 0, 20, 0, 100); b.Ong(t, 20, 0, 20, 10, 100); b.Ong(t, 20, 10, 0, 10, 100); b.Ong(t, 0, 10, 0, 0, 100); }
        b.Chuoi(1, 10, 0, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 });
        string[,] od = { { "OD1", "0", "0" }, { "OD2", "20", "10" } };
        for (int i = 0; i < 2; i++) for (int t = 0; t < 2; t++)
            { OngDungTho o = new OngDungTho(); o.Handle = od[i, 0] + "_" + t; o.Ten = od[i, 0]; o.Tang = t; o.X = double.Parse(od[i, 1]); o.Y = double.Parse(od[i, 2]); o.Dn = 100; b.dq.OngDung.Add(o); }
        b.Nguon(10, 10, 0);
        HongTho h = new HongTho(); h.Handle = "TU1"; h.X = x; h.Y = y; h.Tang = tang; b.dq.Hong.Add(h);
        return b;
    }

    public static int Main2()
    {
        MangOng m; DauVaoMang dv; KetQuaMang kq;
        double[,] vt = { { 10, 10.5, 1 }, { 5, 10.5, 0 }, { 20.5, 5, 0 }, { 10, -0.5, 0 }, { 0.5, 5, 1 } };
        for (int i = 0; i < vt.GetLength(0); i++)
        {
            dv = Dv(); dv.Hong = Hong(); dv.Hong.PLang = 2.0; kq = Chay("H2." + i + " G9b + tu (" + vt[i, 0] + ";" + vt[i, 1] + ";t" + vt[i, 2] + ")", G9bTu(vt[i, 0], vt[i, 1], (int)vt[i, 2]), dv, out m);
            dv = Dv(); dv.Hong = Hong(); dv.Hong.PLang = 2.0; dv.LuonGiaiMang = true; kq = Chay("H2." + i + "g", G9bTu(vt[i, 0], vt[i, 1], (int)vt[i, 2]), dv, out m);
        }
        // Hinh C (G9e) + tu tren canh phai
        return 0;
    }

    public static int Main(string[] args)
    {
        if (Environment.GetEnvironmentVariable("RV_CASE") == "2") return Main2();
        if (Environment.GetEnvironmentVariable("RV_CASE") == "4")
        {
            MangOng m4; DauVaoMang d4;
            B c1 = LuoiGiua(false); c1.Tu("TU1", 10.5, 5);
            d4 = Dv(); d4.Hong = Hong(); Chay("C1+tu tren ong giua (S = cac dau, n la dau)", c1, d4, out m4);
            c1 = LuoiGiua(false); c1.Tu("TU1", 10.5, 5);
            d4 = Dv(); d4.Hong = Hong(); d4.LuonGiaiMang = true; Chay("C1+tu (LuonGiaiMang)", c1, d4, out m4);
            // vong don, dau nam TREN vong (canh duoi), tu re tren cung giua hai dau
            B r = new B();
            r.Ong(0, 0, 0, 30, 0, 50); r.Ong(0, 30, 0, 30, 10, 50); r.Ong(0, 30, 10, 0, 10, 50); r.Ong(0, 0, 10, 0, 0, 50);
            foreach (double xx in new double[] { 6, 9, 12, 15 }) r.Dau(0, xx, 0);
            r.Ong(0, 25, 10, 25, 13, 100); r.Nguon(25, 13, 0);
            d4 = Dv(); Chay("R0 vong don dau tren vong, khong tu", r, d4, out m4);
            r.Tu("TU1", 10.5, -0.5);
            d4 = Dv(); d4.Hong = Hong(); Chay("R1 vong don dau tren vong + tu tren cung", r, d4, out m4);
            d4 = Dv(); d4.Hong = Hong(); d4.LuonGiaiMang = true; Chay("R1g", r, d4, out m4);
            B r2 = new B();
            r2.Ong(0, 0, 0, 30, 0, 50); r2.Ong(0, 30, 0, 30, 10, 50); r2.Ong(0, 30, 10, 0, 10, 50); r2.Ong(0, 0, 10, 0, 0, 50);
            foreach (double xx in new double[] { 6, 9, 12, 15 }) r2.Dau(0, xx, 0);
            r2.Ong(0, 25, 10, 25, 13, 100); r2.Nguon(25, 13, 0);
            r2.Tu("TU1", 30.5, 5);
            d4 = Dv(); d4.Hong = Hong(); Chay("R2 vong don dau tren vong + tu tren nua phai (30.5;5)", r2, d4, out m4);
            d4 = Dv(); d4.Hong = Hong(); d4.LuonGiaiMang = true; Chay("R2g", r2, d4, out m4);
            return 0;
        }
        if (Environment.GetEnvironmentVariable("RV_CASE") == "3") { MangOng m3; DauVaoMang d3 = Dv(); d3.Hong = Hong(); Chay("A1 dbg", HaiVong(-7, -6.5), d3, out m3); d3 = Dv(); d3.Hong = Hong(); Chay("A7 dbg", VongSau(3.5, -9.5), d3, out m3); return 0; }
        try { Console.OutputEncoding = new System.Text.UTF8Encoding(false); } catch (Exception) { }
        MangOng m; DauVaoMang dv; KetQuaMang kq;
        // A
        dv = Dv(); dv.Hong = Hong(); kq = Chay("A1 tu tren S cua vong A (khoi duoi E)", HaiVong(-7, -6.5), dv, out m);
        dv = Dv(); dv.Hong = Hong(); dv.LuonGiaiMang = true; kq = Chay("A1g (LuonGiaiMang)", HaiVong(-7, -6.5), dv, out m);
        dv = Dv(); dv.Hong = Hong(); kq = Chay("A1h tu tren hang vong A (duoi n_A)", HaiVong(-10.5, -9), dv, out m);
        dv = Dv(); dv.Hong = Hong(); kq = Chay("A3 tu tren nua vong A (khong thuoc S)", HaiVong(-12.5, -3), dv, out m);
        dv = Dv(); dv.Hong = Hong(); dv.LuonGiaiMang = true; kq = Chay("A3g (LuonGiaiMang)", HaiVong(-12.5, -3), dv, out m);
        dv = Dv(); dv.Hong = Hong(); kq = Chay("A4 tu tren S, vung chi vong A (khoi tren truc)", HaiVong(-7, -6.5), dv, out m, -20, -20, -2, 0);
        dv = Dv(); kq = Chay("A5 khong tu", HaiVong(double.NaN, 0), dv, out m);
        dv = Dv(); dv.Hong = Hong(); dv.Hong.PLang = 2.0; kq = Chay("A3p tu tren nua, hong thang (PLang 2)", HaiVong(-12.5, -3), dv, out m);
        dv = Dv(); dv.Hong = Hong(); dv.Hong.PLang = 2.0; dv.LuonGiaiMang = true; kq = Chay("A3pg (LuonGiaiMang)", HaiVong(-12.5, -3), dv, out m);
        dv = Dv(); dv.Hong = Hong(); kq = Chay("A6 khoi sau duoi E (x=w), tu tren nua (8.5;-6)", VongSau(8.5, -6), dv, out m);
        dv = Dv(); dv.Hong = Hong(); dv.LuonGiaiMang = true; kq = Chay("A6g", VongSau(8.5, -6), dv, out m);
        dv = Dv(); dv.Hong = Hong(); kq = Chay("A7 khoi sau duoi E, tu tren S (3.5;-9.5)", VongSau(3.5, -9.5), dv, out m);
        dv = Dv(); dv.Hong = Hong(); dv.LuonGiaiMang = true; kq = Chay("A7g", VongSau(3.5, -9.5), dv, out m);
        // B
        foreach (int sv in new int[] { 4, 5, 7 })
        {
            dv = Dv(); kq = Chay("B" + sv + " " + sv + " vong duoi ong gop (DaGiac moi dau)", NamVong(sv), dv, out m);
            dv = Dv(); dv.LuonGiaiMang = true; kq = Chay("B" + sv + "g (LuonGiaiMang)", NamVong(sv), dv, out m);
        }
        dv = Dv(); dv.CachVung = "TuDong"; dv.Q1 = double.NaN; dv.Qmin = 30; dv.Smin = 400; kq = Chay("B7t 7 vong TuDong (Smin lon)", NamVong(7), dv, out m);
        // C
        dv = Dv(); kq = Chay("C1 luoi, dau tren ong giua (lan 2)", LuoiGiua(false), dv, out m);
        if (kq.Loi.Count == 0)
        {
            int nn = kq.NutM, xx = kq.NutS;
            Console.WriteLine("  P_n=" + F(PN(kq, nn)) + " P_x=" + F(PN(kq, xx)));
            foreach (KqDoan d in kq.Doan) Console.WriteLine("    doan " + d.Nhan + " Q=" + F(d.Q) + " vong=" + d.DuongVong + " PDau=" + F(d.PDau) + " PCuoi=" + F(d.PCuoi) + " L=" + d.L);
        }
        dv = Dv(); dv.LuonGiaiMang = true; kq = Chay("C1g (LuonGiaiMang)", LuoiGiua(false), dv, out m);
        dv = Dv(); kq = Chay("C2 luoi, nguon giua canh tren", LuoiGiua(true), dv, out m);
        // D
        dv = Dv(); kq = Chay("D1 theta, nguon (10;10) tren canh chung", Theta(10), dv, out m);
        dv = Dv(); dv.LuonGiaiMang = true; kq = Chay("D1g", Theta(10), dv, out m);
        dv = Dv(); kq = Chay("D2 theta, nguon (3;10)", Theta(3), dv, out m);
        dv = Dv(); dv.LuonGiaiMang = true; kq = Chay("D2g", Theta(3), dv, out m);
        // E
        dv = Dv(); kq = Chay("E1 vong don, x giua hai R tren cung ngan", VongXGiua(), dv, out m);
        dv = Dv(); dv.LuonGiaiMang = true; kq = Chay("E1g", VongXGiua(), dv, out m);
        // H
        dv = Dv(); kq = Chay("H1 hai tang, vung hai tang (S qua ong dung?)", HaiTangHaiVung(), dv, out m);
        dv = Dv(); dv.LuonGiaiMang = true; kq = Chay("H1g", HaiTangHaiVung(), dv, out m);
        return 0;
    }
}
