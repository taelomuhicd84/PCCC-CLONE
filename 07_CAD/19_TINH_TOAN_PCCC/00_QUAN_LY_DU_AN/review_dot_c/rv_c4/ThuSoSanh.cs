// So sanh truoc / sau C4 (khong dung truong moi cua C4). C# 5.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class ThuSoSanh
{
    public static void Chay(ThuKiem k)
    {
        N6(); N7b(); N5dTruc(); N3Lon();
        foreach (double[] tu in new double[][] { new double[] { -8.5, -3 }, new double[] { -8.5, -6.8 }, new double[] { -8.6, -6.0 }, new double[] { double.NaN, 0 } })
        {
            string ten = double.IsNaN(tu[0]) ? "G9g khong tu" : "G9g tu (" + S(tu[0]) + ";" + S(tu[1]) + ")";
            foreach (bool gm in new bool[] { false, true })
            {
                DauVaoMang dv = Dv(); if (!double.IsNaN(tu[0])) dv.Hong = Hong(); dv.LuonGiaiMang = gm;
                MangOng m = DungDoThi.Dung(G9g(tu[0], tu[1]).dq, dv);
                dv.DaGiac = HopDau(m);
                KetQuaMang kq = GiaiMang.Giai(m, dv);
                Console.WriteLine("   [" + ten + (gm ? " LuonGiaiMang" : "") + "] loi=" + (kq.Loi.Count == 0 ? "" : kq.Loi[0]) + " cach=" + kq.CachGiai + " PB=" + S(kq.PB) + " PNguon=" + S(kq.PNguon) + " ApHong=" + S(kq.ApHong));
                if (kq.Loi.Count > 0 && kq.Loi[0].StartsWith("lỗi nội bộ"))
                {
                    Type tBo = typeof(GiaiMang).GetNestedType("Bo", BindingFlags.NonPublic);
                    object bo = Activator.CreateInstance(tBo, new object[] { m, dv });
                    try { tBo.GetMethod("Chay").Invoke(bo, null); }
                    catch (TargetInvocationException ex) { Console.WriteLine("      STACK: " + ex.InnerException.GetType().Name + ": " + ex.InnerException.Message + "\n" + ex.InnerException.StackTrace); }
                }
            }
        }
    }

    public static void N6()
    {
        foreach (bool gm in new bool[] { false, true })
        {
            B b = new B();
            b.Ong(0, 0, 0, 30, 0, 50); b.Ong(0, 30, 0, 30, 10, 50); b.Ong(0, 30, 10, 0, 10, 50); b.Ong(0, 0, 10, 0, 0, 50);
            foreach (double x in new double[] { 5, 8, 11, 14 }) { DauTho d = new DauTho(); d.Handle = "V" + x; d.X = x; d.Y = 0; b.dq.Dau.Add(d); }
            b.Ong(0, 20, 10, 20, 15, 80); b.dq.Nguon = new double[] { 20, 15, 0 };
            HongTho t = new HongTho(); t.Handle = "TU1"; t.X = 9.5; t.Y = -0.6; b.dq.Hong.Add(t);
            DauVaoMang dv = Dv(); dv.Hong = Hong(); dv.LuonGiaiMang = gm;
            MangOng m = DungDoThi.Dung(b.dq, dv);
            dv.DaGiac = new List<double[]> { new double[] { 4.5, -0.5 }, new double[] { 14.5, -0.5 }, new double[] { 14.5, 0.5 }, new double[] { 4.5, 0.5 } };
            KetQuaMang kq = GiaiMang.Giai(m, dv);
            Console.WriteLine("   [N6 vong co dau tren vong + tu" + (gm ? " LuonGiaiMang" : "") + "] loi=" + (kq.Loi.Count == 0 ? "" : kq.Loi[0]) + " cach=" + kq.CachGiai + " PB=" + S(kq.PB));
        }
    }

    public static void N7b()
    {
        B b = new B();
        b.Ong(0, 0, 0, 30, 0, 100); b.Ong(0, 30, 0, 30, 10, 100); b.Ong(0, 30, 10, 0, 10, 100); b.Ong(0, 0, 10, 0, 0, 100);
        foreach (double x in new double[] { 5, 15, 25 }) b.Chuoi(x, 0, -1, new double[] { 1.5, 3, 3, 3 }, new int[] { 32, 32, 25, 25 });
        b.dq.Nguon = new double[] { 20, 10, 0 };
        HongTho t = new HongTho(); t.Handle = "TU1"; t.X = 20; t.Y = -0.5; b.dq.Hong.Add(t);
        DauVaoMang dv = Dv(); dv.Hong = Hong();
        MangOng m = DungDoThi.Dung(b.dq, dv); dv.DaGiac = HopDau(m);
        KetQuaMang kq = GiaiMang.Giai(m, dv);
        Console.WriteLine("   [N7b tu tren cung duoi E] loi=" + (kq.Loi.Count == 0 ? "" : kq.Loi[0]) + " cach=" + kq.CachGiai + " PB=" + S(kq.PB) + " PVT=" + S(kq.PVT) + " ApHong=" + S(kq.ApHong) + " HongThang=" + kq.HongThang + " NutRe=" + kq.NutRe + " TuHong=" + kq.TuHong + " NutE=" + kq.NutE);
    }

    public static void N5dTruc()
    {
        B b = new B();
        b.Ong(0, 0, 5, 0, 0, 100);
        b.Ong(0, 0, 0, -8, 0, 50); b.Ong(0, -8, 0, -8, -6, 50); b.Ong(0, -8, -6, -1, -6, 50); b.Ong(0, -1, -6, 0, 0, 50);
        b.Chuoi(-8, -6, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        // nhánh cây ở (0;2,5) đi +x
        b.Ong(0, 0, 2.5, 1.5, 2.5, 25); DauTho d1 = new DauTho(); d1.Handle = "X1"; d1.X = 1.5; d1.Y = 2.5; b.dq.Dau.Add(d1);
        b.Ong(0, 1.5, 2.5, 4.5, 2.5, 25); DauTho d2 = new DauTho(); d2.Handle = "X2"; d2.X = 4.5; d2.Y = 2.5; b.dq.Dau.Add(d2);
        b.dq.Nguon = new double[] { 0, 5, 0 };
        HongTho t = new HongTho(); t.Handle = "TU1"; t.X = 0.5; t.Y = 1.2; b.dq.Hong.Add(t);
        foreach (bool gm in new bool[] { false, true })
        {
            DauVaoMang dv = Dv(); dv.Hong = Hong(); dv.LuonGiaiMang = gm;
            MangOng m = DungDoThi.Dung(b.dq, dv); dv.DaGiac = HopDau(m);
            KetQuaMang kq = GiaiMang.Giai(m, dv);
            Console.WriteLine("   [N5dTruc tu giua E va x" + (gm ? " LuonGiaiMang" : "") + "] loi=" + (kq.Loi.Count == 0 ? "" : kq.Loi[0]) + " cach=" + kq.CachGiai + " PB=" + S(kq.PB) + " PVT=" + S(kq.PVT) + " ApHong=" + S(kq.ApHong) + " HongThang=" + kq.HongThang);
        }
    }

    public static void N3Lon()
    {
        foreach (double yTu in new double[] { -5.5, -3, -0.5 })
        {
            B b = new B();
            b.Ong(0, 0, 5, 0, 0, 100);
            b.Ong(0, 0, 0, -8, 0, 50); b.Ong(0, -8, 0, -8, -6, 50); b.Ong(0, -8, -6, -1, -6, 50); b.Ong(0, -1, -6, 0, 0, 50);
            b.Ong(0, 0, 0, 12, 0, 40); b.Ong(0, 12, 0, 12, -4, 40); b.Ong(0, 12, -4, 1, -4, 40); b.Ong(0, 1, -4, 0, 0, 40);
            b.Chuoi(-8, -6, -1, new double[] { 1.5, 3, 3, 3, 3, 3 }, new int[] { 40, 32, 32, 25, 25, 25 });
            b.Chuoi(12, -4, -1, new double[] { 1.5, 3, 3 }, new int[] { 25, 25, 25 });
            b.dq.Nguon = new double[] { 0, 5, 0 };
            HongTho t = new HongTho(); t.Handle = "TU1"; t.X = -8.5; t.Y = yTu; b.dq.Hong.Add(t);
            foreach (bool gm in new bool[] { false, true })
            {
                DauVaoMang dv = Dv(); dv.Hong = Hong(); dv.Hong.PLang = 0.2; dv.LuonGiaiMang = gm;
                MangOng m = DungDoThi.Dung(b.dq, dv); dv.DaGiac = HopDau(m);
                KetQuaMang kq = GiaiMang.Giai(m, dv);
                Console.WriteLine("   [N3Lon tu (-8.5;" + S(yTu) + ")" + (gm ? " LuonGiaiMang" : "") + "] loi=" + (kq.Loi.Count == 0 ? "" : kq.Loi[0]) + " cach=" + kq.CachGiai + " PB=" + S(kq.PB) + " Qct=" + S(kq.Qct) + " HongThang=" + kq.HongThang + " CB=" + kq.CanhBao.Count);
            }
        }
    }

    static string S(double x) { return x.ToString("R", CultureInfo.InvariantCulture); }

    class B
    {
        public DuLieuQuet dq = new DuLieuQuet();
        int dem;
        public B() { TangQuet t = new TangQuet(); t.Chi = 0; t.Ten = "1"; dq.Tang.Add(t); }
        public void Ong(int tang, double x1, double y1, double x2, double y2, int dn)
        {
            DoanTho d = new DoanTho(); d.Khoa = "H" + (++dem) + "#0"; d.Tang = tang; d.X1 = x1; d.Y1 = y1; d.X2 = x2; d.Y2 = y2; d.Dn = dn; d.NguonDn = "xdata"; dq.Doan.Add(d);
        }
        public void Chuoi(double x0, double y0, double uy, double[] L, int[] dn)
        {
            double y = y0;
            for (int i = 0; i < L.Length; i++) { Ong(0, x0, y, x0, y + uy * L[i], dn[i]); y += uy * L[i]; DauTho d = new DauTho(); d.Handle = "D" + (++dem); d.X = x0; d.Y = y; dq.Dau.Add(d); }
        }
    }
    static B G9g(double xTu, double yTu)
    {
        B b = new B();
        b.Ong(0, 0, 5, 0, 0, 100);
        b.Ong(0, 0, 0, -8, 0, 50); b.Ong(0, -8, 0, -8, -6, 50); b.Ong(0, -8, -6, -1, -6, 50); b.Ong(0, -1, -6, 0, 0, 50);
        b.Ong(0, 0, 0, 12, 0, 40); b.Ong(0, 12, 0, 12, -4, 40); b.Ong(0, 12, -4, 1, -4, 40); b.Ong(0, 1, -4, 0, 0, 40);
        b.Chuoi(-8, -6, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        b.Chuoi(12, -4, -1, new double[] { 1.5, 3, 3 }, new int[] { 25, 25, 25 });
        b.dq.Nguon = new double[] { 0, 5, 0 };
        if (!double.IsNaN(xTu)) { HongTho t = new HongTho(); t.Handle = "TU1"; t.X = xTu; t.Y = yTu; b.dq.Hong.Add(t); }
        return b;
    }
    static double Kg(double gpm) { return gpm * 0.0630902 / Math.Sqrt(0.00689476); }
    static DauVaoMang Dv()
    {
        DauVaoMang dv = new DauVaoMang();
        dv.Nhom = "1"; dv.I = 0.08; dv.Qmin = 1; dv.Smin = 6; dv.TPhut = 60; dv.LMax = 4; dv.KMacDinh = Kg(5.6); dv.CachVung = "DaGiac"; dv.OmegaMax = 12; dv.Q1 = 1.2;
        double[,] t = { { 25, 27.9, 3.65 }, { 32, 36.7, 16.5 }, { 40, 42, 34.5 }, { 50, 54, 135 }, { 65, 69.1, 517 }, { 80, 81.5, 1262 }, { 100, 106, 5205 }, { 150, 157, 43000 } };
        for (int i = 0; i < t.GetLength(0); i++) { HangB2 h = new HangB2(); h.Loai = "khi_nuoc"; h.Dn = (int)t[i, 0]; h.Od = t[i, 1]; h.Kt = t[i, 2]; h.MacDinh = true; dv.HangOng[h.Dn] = h; }
        return dv;
    }
    static HongTl Hong() { HongTl h = new HongTl(); h.SoTia = 1; h.QTia = 2.6; h.PLang = 0.6; h.LVoiThuc = 20; h.Kp = 0.012; h.Dn = 50; return h; }
    static List<double[]> HopDau(MangOng m)
    {
        double x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9;
        foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun) { x0 = Math.Min(x0, n.X); y0 = Math.Min(y0, n.Y); x1 = Math.Max(x1, n.X); y1 = Math.Max(y1, n.Y); }
        return new List<double[]> { new double[] { x0 - 0.5, y0 - 0.5 }, new double[] { x1 + 0.5, y0 - 0.5 }, new double[] { x1 + 0.5, y1 + 0.5 }, new double[] { x0 - 0.5, y1 + 0.5 } };
    }
}
