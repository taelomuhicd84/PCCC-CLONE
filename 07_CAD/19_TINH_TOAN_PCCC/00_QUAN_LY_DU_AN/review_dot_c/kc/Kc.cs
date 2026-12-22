// Kiem chung doi khang (khong thuoc repo). C# 5.
using System;
using System.Collections.Generic;
using System.Globalization;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public static class Kc
{
    class B
    {
        public DuLieuQuet dq = new DuLieuQuet(); int dem;
        public B() { TangQuet t = new TangQuet(); t.Chi = 0; t.Ten = "1"; dq.Tang.Add(t); }
        public void Ong(double x1, double y1, double x2, double y2, int dn)
        { DoanTho d = new DoanTho(); d.Khoa = "O" + (++dem) + "#0"; d.X1 = x1; d.Y1 = y1; d.X2 = x2; d.Y2 = y2; d.Dn = dn; d.NguonDn = "xdata"; dq.Doan.Add(d); }
        public void Dau(double x, double y) { DauTho d = new DauTho(); d.Handle = "D" + (++dem); d.X = x; d.Y = y; dq.Dau.Add(d); }
        // nhanh: ong tu (x0,y0) theo huong, dau o mut moi doan
        public void Hang(double x0, double y0, double ux, double uy, double[] L, int[] dn)
        { double x = x0, y = y0; for (int i = 0; i < L.Length; i++) { double x2 = x + ux * L[i], y2 = y + uy * L[i]; Ong(x, y, x2, y2, dn[i]); Dau(x2, y2); x = x2; y = y2; } }
        public void Nguon(double x, double y) { dq.Nguon = new double[] { x, y, 0 }; }
        public void Tu(double x, double y) { HongTho h = new HongTho(); h.Handle = "TU1"; h.X = x; h.Y = y; dq.Hong.Add(h); }
    }
    static double Kg(double gpm) { return gpm * 0.0630902 / Math.Sqrt(0.00689476); }
    static Dictionary<int, HangB2> KhiNuoc()
    {
        double[,] t = { { 15, 16.3, 0.18 }, { 20, 21.8, 0.926 }, { 25, 27.9, 3.65 }, { 32, 36.7, 16.5 }, { 40, 42, 34.5 }, { 50, 54, 135 }, { 65, 69.1, 517 },
                        { 80, 81.5, 1262 }, { 90, 94, 2725 }, { 100, 106, 5205 }, { 125, 132, 16940 }, { 150, 157, 43000 } };
        Dictionary<int, HangB2> d = new Dictionary<int, HangB2>();
        for (int i = 0; i < t.GetLength(0); i++) { HangB2 h = new HangB2(); h.Loai = "khi_nuoc"; h.Dn = (int)t[i, 0]; h.Od = t[i, 1]; h.Kt = t[i, 2]; h.MacDinh = true; d[h.Dn] = h; }
        return d;
    }
    static DauVaoMang Dv(bool luon, double pLang)
    {
        DauVaoMang dv = new DauVaoMang();
        dv.Nhom = "1"; dv.I = 0.08; dv.Qmin = 1; dv.Smin = 6; dv.TPhut = 60; dv.LMax = 4; dv.KMacDinh = Kg(5.6); dv.HangOng = KhiNuoc();
        dv.CachVung = "DaGiac"; dv.OmegaMax = 12; dv.Q1 = 1.2; dv.LuonGiaiMang = luon;
        HongTl h = new HongTl(); h.SoTia = 1; h.QTia = 2.6; h.PLang = pLang; h.LVoiThuc = 20; h.Kp = 0.012; h.Dn = 50; dv.Hong = h;
        return dv;
    }
    static string F(double x) { return x.ToString("0.000000", CultureInfo.InvariantCulture); }
    static string Xy(MangOng m, int v) { if (v < 0) return "-"; NutMang n = m.Nut[v]; return "(" + n.X.ToString("0.##", CultureInfo.InvariantCulture) + ";" + n.Y.ToString("0.##", CultureInfo.InvariantCulture) + ")"; }

    static void Chay(string ten, B b, bool luon, double pLang)
    {
        DauVaoMang dv = Dv(luon, pLang);
        MangOng m = DungDoThi.Dung(b.dq, dv);
        double x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9;
        foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun) { x0 = Math.Min(x0, n.X); y0 = Math.Min(y0, n.Y); x1 = Math.Max(x1, n.X); y1 = Math.Max(y1, n.Y); }
        dv.DaGiac = new List<double[]> { new double[] { x0 - .3, y0 - .3 }, new double[] { x1 + .3, y0 - .3 }, new double[] { x1 + .3, y1 + .3 }, new double[] { x0 - .3, y1 + .3 } };
        KetQuaMang kq = GiaiMang.Giai(m, dv);
        Console.Write(ten + (luon ? " [LuonGiaiMang]" : " [mac dinh]") + ": ");
        if (kq.Loi.Count > 0) { Console.WriteLine("LOI " + string.Join(" | ", kq.Loi.ToArray())); return; }
        bool soE = false; foreach (string s in kq.CanhBao) if (s.Contains("so áp họng tại E")) soE = true;
        Console.WriteLine("cach=" + kq.CachGiai + " PB=" + F(kq.PB) + " hongThang=" + kq.HongThang + " E=" + Xy(m, kq.NutE) + " tu=" + Xy(m, kq.TuHong) + " j=" + Xy(m, kq.NutRe)
            + " Psp(j)=" + F(kq.PSpNutRe) + " Phong(j)=" + F(kq.PHongNutRe) + " CB_soE=" + soE);
    }

    // R: vong don DN50, 4 dau tren canh duoi, nguon vao canh tren qua DN100
    static B R(double tx, double ty)
    {
        B b = new B();
        b.Ong(0, 0, 30, 0, 50); b.Ong(30, 0, 30, 10, 50); b.Ong(30, 10, 0, 10, 50); b.Ong(0, 10, 0, 0, 50);
        foreach (double x in new double[] { 6, 9, 12, 15 }) b.Dau(x, 0);
        b.Ong(25, 10, 25, 13, 100); b.Nguon(25, 13);
        if (!double.IsNaN(tx)) b.Tu(tx, ty);
        return b;
    }
    // A: hai vong duoi khop v(0;0); vong A DN50 co 2 hang tren canh day; vong B DN40 1 hang 3 dau
    static B A(double tx, double ty)
    {
        B b = new B();
        b.Ong(0, 5, 0, 0, 100);
        b.Ong(0, 0, -12, 0, 50); b.Ong(-12, 0, -12, -6, 50); b.Ong(-12, -6, -1, -6, 50); b.Ong(-1, -6, 0, 0, 50);
        b.Hang(-10, -6, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        b.Hang(-4, -6, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        b.Ong(0, 0, 12, 0, 40); b.Ong(12, 0, 12, -4, 40); b.Ong(12, -4, 1, -4, 40); b.Ong(1, -4, 0, 0, 40);
        b.Hang(12, -4, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 25, 25, 25 });
        b.Nguon(0, 5);
        if (!double.IsNaN(tx)) b.Tu(tx, ty);
        return b;
    }
    // A6: v -> nhanh cay trai 2 dau + cau DN65 xuong w(0;-3) -> vong DN50 duoi w, 2 hang tai (6;-9), (1;-9)
    static B A6(double tx, double ty)
    {
        B b = new B();
        b.Ong(0, 5, 0, 0, 100);
        b.Hang(0, 0, -1, 0, new double[] { 3, 3 }, new int[] { 32, 25 });
        b.Ong(0, 0, 0, -3, 65);
        b.Ong(0, -3, 8, -3, 50); b.Ong(8, -3, 8, -9, 50); b.Ong(8, -9, -4, -9, 50); b.Ong(-4, -9, -4, -3, 50); b.Ong(-4, -3, 0, -3, 50);
        b.Hang(6, -9, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        b.Hang(1, -9, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        b.Nguon(0, 5);
        if (!double.IsNaN(tx)) b.Tu(tx, ty);
        return b;
    }

    public static void Main(string[] a)
    {
        double N = double.NaN;
        foreach (bool luon in new bool[] { false, true })
        {
            Chay("R0 (khong tu)", R(N, N), luon, 0.6);
            Chay("R1 tu (10,5;-0,5) tren S", R(10.5, -0.5), luon, 0.6);
            Chay("R2 tu (30,5;5) tren nua", R(30.5, 5), luon, 0.6);
            Chay("A5 (khong tu)", A(N, N), luon, 0.6);
            Chay("A1 tu (-7;-6,5) tren S vong A", A(-7, -6.5), luon, 0.6);
            Chay("A1h tu (-10,5;-9) tren hang vong A", A(-10.5, -9), luon, 0.6);
            Chay("A3p tu (-12,5;-3) nua vong A, PLang 2", A(-12.5, -3), luon, 2.0);
            Chay("A6 tu (8,5;-6)", A6(8.5, -6), luon, 0.6);
        }
    }
}
