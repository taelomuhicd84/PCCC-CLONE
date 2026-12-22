// Thu review C4 (ngoai repo, chi doc ma). C# 5.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class ThuRvC4
{
    public static void Chay(ThuKiem k)
    {
        Bat(k, "N1 vong song song duoi E (4 va 5 khoi hai ung vien)", N1);
        Bat(k, "N2 luoi: diem vao lan 2", N2);
        Bat(k, "N3 tu hong duoi E", N3);
        Bat(k, "N4 cau hinh khac", N4);
        Bat(k, "N5 tu hong tren khoi truc / x khac E / mot so soat them", N5);
        Bat(k, "N6 vong co dau tren vong + tu; N5g DN32", N6);
        Bat(k, "N7 khoi chi mang nuoc hong; tu tren cung khoi truc", N7);
    }

    static void Bat(ThuKiem k, string ten, Action<ThuKiem> f)
    {
        Console.WriteLine("=== " + ten);
        try { f(k); } catch (Exception ex) { k.Loi(ten + " NEM", ex.ToString()); }
    }

    class B
    {
        public DuLieuQuet dq = new DuLieuQuet();
        int dem;
        public B() { Tang(0, "1", 0, 0); }
        public B Tang(int chi, string ten, double caoSan, double caoOng)
        {
            TangQuet t = new TangQuet(); t.Chi = chi; t.Ten = ten; t.CaoSan = caoSan; t.CaoOng = caoOng; dq.Tang.Add(t); return this;
        }
        public DoanTho Ong(int tang, double x1, double y1, double x2, double y2, int dn)
        {
            DoanTho d = new DoanTho(); d.Khoa = "H" + (++dem) + "#0"; d.Tang = tang; d.X1 = x1; d.Y1 = y1; d.X2 = x2; d.Y2 = y2; d.Dn = dn; d.NguonDn = dn > 0 ? "xdata" : "";
            dq.Doan.Add(d); return d;
        }
        public string Dau(int tang, double x, double y)
        {
            DauTho d = new DauTho(); d.Handle = "D" + (++dem); d.Tang = tang; d.X = x; d.Y = y; d.Huong = 0; dq.Dau.Add(d); return d.Handle;
        }
        public void Nguon(double x, double y, int tang) { dq.Nguon = new double[] { x, y, tang }; }
        public List<string> Chuoi(int tang, double x0, double y0, double ux, double uy, double[] L, int[] dn)
        {
            List<string> ds = new List<string>();
            double x = x0, y = y0;
            for (int i = 0; i < L.Length; i++)
            {
                double x2 = x + ux * L[i], y2 = y + uy * L[i];
                Ong(tang, x, y, x2, y2, dn[i]);
                ds.Add(Dau(tang, x2, y2));
                x = x2; y = y2;
            }
            return ds;
        }
        public void Tu(string h, int tang, double x, double y) { HongTho t = new HongTho(); t.Handle = h; t.Tang = tang; t.X = x; t.Y = y; dq.Hong.Add(t); }
        public void OngDung(string ten, int tang, double x, double y, int dn) { OngDungTho o = new OngDungTho(); o.Handle = ten + "_" + tang; o.Ten = ten; o.Tang = tang; o.X = x; o.Y = y; o.Dn = dn; dq.OngDung.Add(o); }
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
    static double Kt(int dn) { return KhiNuoc()[dn].Kt; }
    static DauVaoMang Dv()
    {
        DauVaoMang dv = new DauVaoMang();
        dv.Nhom = "1"; dv.I = 0.08; dv.Qmin = 1; dv.Smin = 6; dv.TPhut = 60; dv.LMax = 4; dv.KMacDinh = Kg(5.6); dv.HangOng = KhiNuoc();
        dv.CachVung = "DaGiac"; dv.OmegaMax = 12; dv.Q1 = 1.2;
        return dv;
    }
    static HongTl Hong() { HongTl h = new HongTl(); h.SoTia = 1; h.QTia = 2.6; h.PLang = 0.6; h.LVoiThuc = 20; h.Kp = 0.012; h.Dn = 50; return h; }
    static List<double[]> Hop(MangOng m, double x0, double y0, double x1, double y1)
    {
        return new List<double[]> { new double[] { x0, y0 }, new double[] { x1, y0 }, new double[] { x1, y1 }, new double[] { x0, y1 } };
    }
    static List<double[]> HopDau(MangOng m)
    {
        double x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9;
        foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun) { x0 = Math.Min(x0, n.X); y0 = Math.Min(y0, n.Y); x1 = Math.Max(x1, n.X); y1 = Math.Max(y1, n.Y); }
        return Hop(m, x0 - 0.5, y0 - 0.5, x1 + 0.5, y1 + 0.5);
    }
    static KetQuaMang Tinh(B b, DauVaoMang dv, out MangOng m)
    {
        m = DungDoThi.Dung(b.dq, dv);
        if (dv.CachVung == "DaGiac" && dv.DaGiac == null) dv.DaGiac = HopDau(m);
        return GiaiMang.Giai(m, dv);
    }
    static int NutTai(MangOng m, double x, double y, int tang)
    {
        foreach (NutMang n in m.Nut) if (n.Tang == tang && Math.Abs(n.X - x) < 1e-6 && Math.Abs(n.Y - y) < 1e-6) return n.Id;
        return -1;
    }
    static int NutH(MangOng m, string h) { foreach (NutMang n in m.Nut) if (n.Handle == h) return n.Id; return -1; }
    static double PN(KetQuaMang kq, int nut) { foreach (KqNut n in kq.Nut) if (n.Nut == nut) return n.P; return double.NaN; }
    static string Loi(KetQuaMang kq) { return kq.Loi.Count == 0 ? "" : string.Join(" | ", kq.Loi.ToArray()); }
    static string S(double x) { return x.ToString("R", CultureInfo.InvariantCulture); }
    static string TenNut(MangOng m, int v) { if (v < 0) return "-"; NutMang n = m.Nut[v]; return v + "(" + S(n.X) + ";" + S(n.Y) + ";t" + n.Tang + (n.Handle != "" ? ";" + n.Handle : "") + ")"; }

    static void InKq(string ten, KetQuaMang kq, MangOng m)
    {
        Console.WriteLine("   [" + ten + "] loi=" + Loi(kq) + " cach=" + kq.CachGiai + " PB=" + S(kq.PB) + " PNguon=" + S(kq.PNguon) + " Qct=" + S(kq.Qct) + " QNguon=" + S(kq.QNguon) + " E=" + TenNut(m, kq.NutE));
        foreach (int[] kv in kq.NutKhoi) Console.WriteLine("      khoi n=" + TenNut(m, kv[0]) + " x=" + TenNut(m, kv[1]) + " so doan=" + kv[2] + " loai=" + kv[3]);
        foreach (string s in kq.CanhBao) Console.WriteLine("      CB: " + s);
        foreach (string s in kq.PhuongAnDauChuDao) Console.WriteLine("      PA: " + s);
        if (kq.TuHong >= 0 || !double.IsNaN(kq.PHongNutRe)) Console.WriteLine("      hong: tu=" + TenNut(m, kq.TuHong) + " j=" + TenNut(m, kq.NutRe) + " Psp(j)=" + S(kq.PSpNutRe) + " Phong(j)=" + S(kq.PHongNutRe) + " HongThang=" + kq.HongThang + " ApHong=" + S(kq.ApHong));
    }

    // soát chung: nhãn, số hữu hạn, max hai nửa = P_x, thuyết minh không lỗi
    static void Soat(ThuKiem k, string ten, KetQuaMang kq, MangOng m, DauVaoMang dv)
    {
        if (!k.Dung(ten + ": khong loi", kq.Loi.Count == 0, Loi(kq))) return;
        int thieuNhan = 0, nanP = 0;
        Dictionary<int, int> demDoan = new Dictionary<int, int>();
        foreach (KqDoan d in kq.Doan)
        {
            if (string.IsNullOrEmpty(d.Nhan)) thieuNhan++;
            if (!d.VeBom && (double.IsNaN(d.PDau) || double.IsNaN(d.PCuoi))) nanP++;
        }
        k.Dung(ten + ": moi dong DOAN co nhan", thieuNhan == 0, thieuNhan + " dong thieu");
        k.Dung(ten + ": P dong DOAN huu han", nanP == 0, nanP + " dong NaN");
        k.Dung(ten + ": PB huu han", !double.IsNaN(kq.PB) && !double.IsInfinity(kq.PB), S(kq.PB));
        for (int i = 0; i < kq.NutKhoi.Count; i++)
        {
            int[] kv = kq.NutKhoi[i];
            if (kv[3] == 2) continue;
            int x = kv[1]; double mx = double.NegativeInfinity; int dem = 0;
            foreach (KqDoan d in kq.Doan)
            {
                if (d.KhoiVong != i + 1 || d.DuongVong < 1 || d.Doan < 0) continue;
                DoanMang dm = m.Doan[d.Doan];
                if (dm.Tu == x || dm.Toi == x) { mx = Math.Max(mx, d.PCuoi); dem++; }
            }
            double px = PN(kq, x);
            bool tai = x == kq.NutRe;
            k.Dung(ten + ": khoi " + (i + 1) + " hai dong toi x", dem == 2, dem.ToString());
            if (!tai) k.SoTuyetDoi(ten + ": khoi " + (i + 1) + " max(P_x,1;P_x,2) = P(x)", mx, px, 1e-9);
        }
        try
        {
            TrinhBayTl.DienSo(kq, m, dv, null);
            int buocKhoi = 0;
            foreach (BuocTinh bt in kq.So.Buoc) if (bt.Ten.StartsWith("Khối vòng")) buocKhoi++;
            k.Dung(ten + ": thuyet minh moi khoi mot buoc", buocKhoi == kq.NutKhoi.Count, buocKhoi + "/" + kq.NutKhoi.Count);
            foreach (BuocTinh bt in kq.So.Buoc) if (bt.Ten.StartsWith("Khối vòng") && bt.KetQua == "—" && !bt.Ten.Contains("giữa vùng")) k.Loi(ten + ": buoc '" + bt.Ten + "' thieu P_x", bt.ThaySo);
        }
        catch (Exception ex) { k.Loi(ten + ": DienSo nem", ex.Message); }
    }

    // ===== vét cạn tổ hợp ứng viên n bằng phản chiếu (Bo.Mang.GiaiCay) =====
    static List<double> VetCan(MangOng m, DauVaoMang dv, out int soHai, out double pbChon)
    {
        Type tBo = typeof(GiaiMang).GetNestedType("Bo", BindingFlags.NonPublic);
        object bo = Activator.CreateInstance(tBo, new object[] { m, dv });
        KetQuaMang kq0 = (KetQuaMang)tBo.GetMethod("Chay").Invoke(bo, null);
        pbChon = kq0.PB; soHai = -1;
        List<double> pb = new List<double>();
        if (kq0.Loi.Count > 0) return pb;
        Type tMang = tBo.GetNestedType("Mang", BindingFlags.NonPublic);
        object am = Activator.CreateInstance(tMang, new object[] { bo, new List<int>(kq0.DauHoatDong) });
        tMang.GetMethod("TiaVaKhoi").Invoke(am, null);
        tMang.GetMethod("PhanDang").Invoke(am, null);
        tMang.GetMethod("QuyKhoi").Invoke(am, null);
        int nq = (int)tMang.GetProperty("SoKhoiQuy").GetValue(am, null);
        List<int> hai = (List<int>)tMang.GetMethod("KhoiHaiUngVien").Invoke(am, null);
        soHai = hai.Count;
        MethodInfo sao = tBo.GetMethod("Sao", BindingFlags.NonPublic | BindingFlags.Static);
        MethodInfo gc = tMang.GetMethod("GiaiCay");
        for (int mask = 0; mask < (1 << hai.Count); mask++)
        {
            int[] chon = new int[nq];
            for (int i = 0; i < hai.Count; i++) chon[hai[i]] = (mask >> i) & 1;
            KetQuaMang c = (KetQuaMang)sao.Invoke(null, new object[] { kq0 });
            KetQuaMang r = (KetQuaMang)gc.Invoke(am, new object[] { c, kq0.DauChuDao, chon });
            pb.Add(r.Loi.Count == 0 ? r.PB : double.NaN);
        }
        return pb;
    }

    // ===================== N1 =====================
    static B NhieuVong(int soVong, bool lechDn)
    {
        B b = new B();
        b.Ong(0, -10, 0, 0, 0, 150);
        for (int i = 0; i < soVong; i++)
        {
            double x = 30 * i;
            if (i > 0) b.Ong(0, x - 30, 0, x, 0, 150);
            int dnR = lechDn && i % 2 == 1 ? 65 : 80;
            b.Ong(0, x, 0, x, -2, 100);
            b.Ong(0, x, -2, x - 6, -2, 80); b.Ong(0, x - 6, -2, x - 6, -10, 80);
            b.Ong(0, x - 6, -10, x + 6, -10, 80);
            b.Ong(0, x + 6, -10, x + 6, -2, dnR); b.Ong(0, x + 6, -2, x, -2, dnR);
            b.Chuoi(0, x - 3, -10, 0, -1, new double[] { 1.5, 3 }, new int[] { 32, 25 });
            b.Chuoi(0, x + 3, -10, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 });
        }
        b.Nguon(-10, 0, 0);
        return b;
    }

    static void N1(ThuKiem k)
    {
        foreach (int so in new int[] { 4, 5, 6 })
            foreach (bool lech in new bool[] { false, true })
            {
                string ten = "N1 " + so + " vong" + (lech ? " lech DN" : "");
                DauVaoMang dv = Dv();
                Stopwatch sw = Stopwatch.StartNew();
                MangOng m; KetQuaMang kq = Tinh(NhieuVong(so, lech), dv, out m);
                sw.Stop();
                InKq(ten + " " + sw.ElapsedMilliseconds + " ms", kq, m);
                Soat(k, ten, kq, m, dv);
                if (kq.Loi.Count > 0) continue;
                k.Dung(ten + ": " + so + " khoi vong don hai ung vien", kq.NutKhoi.Count == so, kq.NutKhoi.Count.ToString());
                k.Dung(ten + ": so dong PA", kq.PhuongAnDauChuDao.Count == (so <= 4 ? (1 << so) : so + 1), kq.PhuongAnDauChuDao.Count.ToString());
                int soHai; double pbChon;
                MangOng m2 = DungDoThi.Dung(NhieuVong(so, lech).dq, dv);
                List<double> pb = VetCan(m2, dv, out soHai, out pbChon);
                double mx = double.NegativeInfinity, mn = double.PositiveInfinity; int nan = 0;
                foreach (double p in pb) { if (double.IsNaN(p)) nan++; else { mx = Math.Max(mx, p); mn = Math.Min(mn, p); } }
                Console.WriteLine("      vet can: soHai=" + soHai + " to hop=" + pb.Count + " PB min=" + S(mn) + " max=" + S(mx) + " NaN=" + nan + " PB chon=" + S(pbChon));
                k.Dung(ten + ": vet can khong loi", nan == 0, nan + " to hop loi");
                k.SoTuyetDoi(ten + ": PB chon = max vet can", pbChon, mx, 1e-12);
            }
        // TuDong (vùng C07) trên 6 vòng: thời gian
        {
            DauVaoMang dv = Dv(); dv.CachVung = "TuDong"; dv.Q1 = double.NaN; dv.Smin = 60; dv.Qmin = 5;
            Stopwatch sw = Stopwatch.StartNew();
            MangOng m; KetQuaMang kq = Tinh(NhieuVong(6, true), dv, out m);
            sw.Stop();
            InKq("N1 TuDong 6 vong " + sw.ElapsedMilliseconds + " ms", kq, m);
            Soat(k, "N1 TuDong 6 vong", kq, m, dv);
            k.Dung("N1 TuDong 6 vong < 5 s", sw.ElapsedMilliseconds < 5000, sw.ElapsedMilliseconds + " ms");
        }
    }

    // ===================== N2: lưới (Hình B.1 C), vùng 1 đầu nằm trên khối ⇒ lần 1 không có điểm vào (đầu phun), lần 2 =====================
    static B HinhC()
    {
        B b = new B();
        b.Ong(0, 0, 0, 30, 0, 100); b.Ong(0, 30, 0, 30, 12, 100); b.Ong(0, 30, 12, 0, 12, 100); b.Ong(0, 0, 12, 0, 0, 100);
        foreach (double x in new double[] { 7.5, 15, 22.5 })
        {
            b.Chuoi(0, x, 0, 0, 1, new double[] { 2.4, 2.4, 2.4, 2.4 }, new int[] { 32, 32, 32, 32 });
            b.Ong(0, x, 9.6, x, 12, 32);
        }
        b.Nguon(0, 6, 0);
        return b;
    }

    // vét cạn cặp đường rời nút x → h, Σa nhỏ nhất (đường không qua h giữa chừng)
    static double[] CapRoi(MangOng m, DauVaoMang dv, int x, int h)
    {
        List<List<int>> ds = new List<List<int>>(); List<double> ga = new List<double>();
        List<int> cur = new List<int>(); cur.Add(x);
        bool[] tham = new bool[m.Nut.Count]; tham[x] = true;
        Duyet(m, h, cur, tham, 0, ds, ga);
        double tot = double.PositiveInfinity, a1 = 0, a2 = 0; int soTot = 0;
        for (int i = 0; i < ds.Count; i++)
            for (int j = i + 1; j < ds.Count; j++)
            {
                HashSet<int> t = new HashSet<int>(ds[i]); bool roi = true;
                for (int q = 1; q + 1 < ds[j].Count; q++) if (t.Contains(ds[j][q])) { roi = false; break; }
                if (!roi) continue;
                double s = ga[i] + ga[j];
                if (s < tot - 1e-15) { tot = s; a1 = ga[i]; a2 = ga[j]; soTot = 1; }
                else if (Math.Abs(s - tot) <= 1e-15) soTot++;
            }
        return new double[] { a1, a2, soTot, ds.Count };
    }
    static void Duyet(MangOng m, int h, List<int> cur, bool[] tham, double a, List<List<int>> ds, List<double> ga)
    {
        int u = cur[cur.Count - 1];
        if (u == h) { ds.Add(new List<int>(cur)); ga.Add(a); return; }
        foreach (int s in m.Nut[u].Ke)
        {
            DoanMang d = m.Doan[s]; int v = d.Khac(u);
            if (tham[v]) continue;
            tham[v] = true; cur.Add(v);
            Duyet(m, h, cur, tham, a + d.L / (100 * Kt(d.Dn)), ds, ga);
            cur.RemoveAt(cur.Count - 1); tham[v] = false;
        }
    }

    static void N2(ThuKiem k)
    {
        // (a) 1 đầu (15;4,8)
        DauVaoMang dv = Dv(); dv.DaGiac = Hop(null, 14.5, 4.3, 15.5, 5.3);
        MangOng m; KetQuaMang kq = Tinh(HinhC(), dv, out m);
        InKq("N2a 1 dau tren luoi", kq, m);
        Soat(k, "N2a", kq, m, dv);
        if (kq.Loi.Count == 0)
        {
            int h = NutTai(m, 15, 4.8, 0), x = NutTai(m, 0, 6, 0);
            k.Dung("N2a n = dau (diem vao lan 2), x = nguon", kq.NutKhoi.Count == 1 && kq.NutKhoi[0][0] == h && kq.NutKhoi[0][1] == x, kq.NutKhoi.Count > 0 ? kq.NutKhoi[0][0] + "/" + kq.NutKhoi[0][1] : "");
            double[] c = CapRoi(m, dv, x, h);
            double K = Kg(5.6), q1 = 1.2;
            double mong = Math.Pow(q1 / K, 2) + Math.Max(c[0], c[1]) * q1 * q1 / 4;
            Console.WriteLine("      vet can cap roi: A1=" + S(c[0]) + " A2=" + S(c[1]) + " so cap tot=" + c[2] + " so duong=" + c[3]);
            k.So("N2a P nguon = P_h + max(A1,A2).q1^2/4 (vet can cap roi nut)", kq.PNguon, mong, 1e-9);
            k.So("N2a Q_CT = q1", kq.Qct, q1, 1e-9);
        }
        // (b) 2 đầu kề (15;2,4) (15;4,8): S = đoạn giữa hai đầu
        DauVaoMang d2 = Dv(); d2.DaGiac = Hop(null, 14.5, 2.0, 15.5, 5.3);
        MangOng m2; KetQuaMang k2 = Tinh(HinhC(), d2, out m2);
        InKq("N2b 2 dau ke tren luoi", k2, m2);
        Soat(k, "N2b", k2, m2, d2);
        // (c) 3 đầu hai hàng (7,5;4,8) (15;4,8) (22,5;4,8) — S cây Steiner qua nút không phải đầu
        DauVaoMang d3 = Dv(); d3.DaGiac = Hop(null, 7, 4.3, 23, 5.3);
        MangOng m3; KetQuaMang k3 = Tinh(HinhC(), d3, out m3);
        InKq("N2c 3 dau ba hang", k3, m3);
        Soat(k, "N2c", k3, m3, d3);
        // (d) LuonGiaiMang trên (a): so sánh
        DauVaoMang d4 = Dv(); d4.DaGiac = Hop(null, 14.5, 4.3, 15.5, 5.3); d4.LuonGiaiMang = true;
        MangOng m4; KetQuaMang k4 = Tinh(HinhC(), d4, out m4);
        InKq("N2d 1 dau, giai mang", k4, m4);
        if (kq.Loi.Count == 0 && k4.Loi.Count == 0) k.Dung("N2 b212 >= giai mang (thien an toan)", kq.PNguon >= k4.PNguon - 1e-12, S(kq.PNguon) + " / " + S(k4.PNguon));
    }

    // ===================== N3: tủ họng với khối vòng nằm dưới E (G9g + tủ) =====================
    static B G9g(double xTu, double yTu)
    {
        B b = new B();
        b.Ong(0, 0, 5, 0, 0, 100);
        b.Ong(0, 0, 0, -8, 0, 50); b.Ong(0, -8, 0, -8, -6, 50); b.Ong(0, -8, -6, -1, -6, 50); b.Ong(0, -1, -6, 0, 0, 50);
        b.Ong(0, 0, 0, 12, 0, 40); b.Ong(0, 12, 0, 12, -4, 40); b.Ong(0, 12, -4, 1, -4, 40); b.Ong(0, 1, -4, 0, 0, 40);
        b.Chuoi(0, -8, -6, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        b.Chuoi(0, 12, -4, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 25, 25, 25 });
        b.Nguon(0, 5, 0);
        if (!double.IsNaN(xTu)) b.Tu("TU1", 0, xTu, yTu);
        return b;
    }

    static void N3(ThuKiem k)
    {
        // (a) tủ trên nửa trái khối A (nút giữa ống (−8;0)–(−8;−6))
        DauVaoMang dv = Dv(); dv.Hong = Hong();
        MangOng m; KetQuaMang kq = Tinh(G9g(-8.5, -3), dv, out m);
        InKq("N3a tu tren nua khoi A duoi E", kq, m);
        Soat(k, "N3a", kq, m, dv);
        DauVaoMang d0 = Dv(); d0.Hong = Hong(); d0.LuonGiaiMang = true;
        MangOng m0; KetQuaMang k0 = Tinh(G9g(-8.5, -3), d0, out m0);
        InKq("N3a' cung mang, giai mang", k0, m0);
        if (kq.Loi.Count == 0)
        {
            // tay theo cách của Di.HaiNua (4.7.1): j = w trên nửa trái; từ j tới x nửa đó mang Q_A/2 + QVT
            int v = NutTai(m, 0, 0, 0), w = NutTai(m, -8, -3, 0), eA = NutTai(m, -8, -6, 0);
            double QA = double.NaN;
            foreach (KqDoan d in kq.Doan) if (d.KhoiVong > 0 && d.Doan >= 0) { DoanMang dm = m.Doan[d.Doan]; if ((dm.Tu == eA || dm.Toi == eA)) { QA = 2 * d.Q; break; } }
            double pvt = 0.6 + 0.012 * 2.6 * 2.6 * 20 / 100, qvt = 2.6, a50 = 1 / (100 * 135.0);
            double pHongW = pvt + 1.7 * a50 * qvt * qvt + 1.2 / 100;
            double pEA = PN(kq, eA);
            double pWsp = pEA + 3 * a50 * QA * QA / 4;
            double pW = Math.Max(pWsp, pHongW);
            double pxTrai = pW + 11 * a50 * Math.Pow(QA / 2 + qvt, 2);
            double pxPhai = pEA + (7 + Math.Sqrt(37)) * a50 * QA * QA / 4;
            double pvGga = Math.Max(pEA + 14 * a50 * QA * QA / 4, pxPhai);
            double pvTay = Math.Max(pxTrai, pxPhai);
            double pHongV = pHongW + 11 * a50 * qvt * qvt;
            Console.WriteLine("      Q_A=" + S(QA) + " P_eA=" + S(pEA) + " P_v(GGA, khong ho) ~ " + S(pvGga) + " P_hong(v) ma = " + S(kq.PHongNutRe) + " (tay " + S(pHongV) + ")");
            Console.WriteLine("      P(v) ma = " + S(PN(kq, v)) + " | theo cach Di.HaiNua (j = w, sau j Q/2+QVT) = " + S(pvTay) + " | giai mang = " + S(PN(k0, NutTai(m0, 0, 0, 0))));
            k.Dung("N3a P(v) >= cach Di.HaiNua (j tren nua mang Q/2 + QVT)", PN(kq, v) >= pvTay - 1e-9, "ma " + S(PN(kq, v)) + " < " + S(pvTay));
            int dup = 0; Dictionary<int, int> c = new Dictionary<int, int>();
            foreach (KqDoan d in kq.Doan) if (d.Doan >= 0) { int n; c.TryGetValue(d.Doan, out n); c[d.Doan] = n + 1; if (n + 1 == 2) dup++; }
            Console.WriteLine("      so doan co >= 2 dong: " + dup);
        }
        // (b) tủ trên nhánh sprinkler dưới e_A (trong cây T, dưới đoạn tương đương của khối A)
        DauVaoMang d2 = Dv(); d2.Hong = Hong();
        MangOng m2; KetQuaMang k2 = Tinh(G9g(-8.5, -6.8), d2, out m2);
        InKq("N3b tu tren nhanh duoi e_A (duoi doan tuong duong)", k2, m2);
        Soat(k, "N3b", k2, m2, d2);
        // (c) tủ tại e_A
        DauVaoMang d3 = Dv(); d3.Hong = Hong();
        MangOng m3; KetQuaMang k3 = Tinh(G9g(-8.6, -6.0), d3, out m3);
        InKq("N3c tu tai e_A", k3, m3);
        Soat(k, "N3c", k3, m3, d3);
        // (d) đối chứng: vòng đơn trên trục (E dưới khối), tủ trên nhánh sprinkler dưới E
        B b4 = new B();
        b4.Ong(0, 0, 0, -7.5, 0, 100); b4.Ong(0, -7.5, 0, -7.5, 5, 100); b4.Ong(0, -7.5, 5, 0, 5, 100);
        b4.Ong(0, 0, 0, 15, 0, 100); b4.Ong(0, 15, 0, 15, 5, 100); b4.Ong(0, 15, 5, 0, 5, 100);
        b4.Chuoi(0, 0, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        b4.Ong(0, 0, 5, 0, 10, 100); b4.Nguon(0, 10, 0);
        b4.Tu("TU1", 0, -0.5, -0.8);
        DauVaoMang d4 = Dv(); d4.Hong = Hong();
        MangOng m4; KetQuaMang k4 = Tinh(b4, d4, out m4);
        InKq("N3d doi chung: vong tren truc, tu duoi E", k4, m4);
        Soat(k, "N3d", k4, m4, d4);
        // (e) tủ trên cung S của khối A khi khối A có hai điểm vùng (cung dài): G9g biến thể, nhánh thứ hai ở (−4;−6)
        B b5 = G9g(-4, -6.6);
        b5.Chuoi(0, -4, -6, 0, -1, new double[] { 1.5 }, new int[] { 25 });
        DauVaoMang d5 = Dv(); d5.Hong = Hong();
        MangOng m5; KetQuaMang k5 = Tinh(b5, d5, out m5);
        InKq("N3e tu tren nhanh treo o cung khoi A (duoi E)", k5, m5);
        Soat(k, "N3e", k5, m5, d5);
    }

    // ===================== N4 =====================
    static void N4(ThuKiem k)
    {
        // (a) theta (hai vòng chung cạnh), nguồn qua ống vào cạnh trái; hai nhánh
        {
            B b = new B();
            b.Ong(0, 0, 0, 20, 0, 80); b.Ong(0, 20, 0, 20, 10, 80); b.Ong(0, 20, 10, 0, 10, 80); b.Ong(0, 0, 10, 0, 0, 80); b.Ong(0, 10, 0, 10, 10, 65);
            b.Ong(0, -5, 5, 0, 5, 100); b.Nguon(-5, 5, 0);
            b.Chuoi(0, 15, 0, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 });
            b.Chuoi(0, 5, 10, 0, 1, new double[] { 1.5, 3 }, new int[] { 32, 25 });
            DauVaoMang dv = Dv(); MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
            InKq("N4a theta hai nhanh", kq, m); Soat(k, "N4a", kq, m, dv);
            int sh; double pc; List<double> pb = VetCan(DungDoThi.Dung(b.dq, dv), dv, out sh, out pc);
            Console.WriteLine("      vet can: soHai=" + sh + " PB=" + string.Join(", ", pb.ConvertAll(S).ToArray()));
            DauVaoMang dg = Dv(); dg.LuonGiaiMang = true; MangOng mg; KetQuaMang kg = Tinh(b, dg, out mg);
            InKq("N4a theta giai mang", kg, mg);
            if (kq.Loi.Count == 0 && kg.Loi.Count == 0) k.Dung("N4a b212 >= giai mang", kq.PNguon >= kg.PNguon - 1e-12, S(kq.PNguon) + " / " + S(kg.PNguon));
        }
        // (a2) theta một nhánh (Steiner suy biến 1 điểm)
        {
            B b = new B();
            b.Ong(0, 0, 0, 20, 0, 80); b.Ong(0, 20, 0, 20, 10, 80); b.Ong(0, 20, 10, 0, 10, 80); b.Ong(0, 0, 10, 0, 0, 80); b.Ong(0, 10, 0, 10, 10, 65);
            b.Ong(0, -5, 5, 0, 5, 100); b.Nguon(-5, 5, 0);
            b.Chuoi(0, 15, 0, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 });
            DauVaoMang dv = Dv(); MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
            InKq("N4a2 theta mot nhanh", kq, m); Soat(k, "N4a2", kq, m, dv);
        }
        // (a3) theta, nguồn vào giữa cạnh chung (x nằm trên cây Steiner ⇒ loại 2)
        {
            B b = new B();
            b.Ong(0, 0, 0, 20, 0, 80); b.Ong(0, 20, 0, 20, 10, 80); b.Ong(0, 20, 10, 0, 10, 80); b.Ong(0, 0, 10, 0, 0, 80); b.Ong(0, 10, 0, 10, 10, 65);
            b.Ong(0, 10, 5, 13, 5, 100); b.Nguon(13, 5, 0);
            b.Chuoi(0, 5, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 32, 25 });
            b.Chuoi(0, 15, 10, 0, 1, new double[] { 1.5, 3 }, new int[] { 32, 25 });
            DauVaoMang dv = Dv(); MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
            InKq("N4a3 theta nguon giua canh chung", kq, m); Soat(k, "N4a3", kq, m, dv);
        }
        // (b) vòng lồng: vòng lớn + vòng nhỏ chung một nút; nhánh trên vòng nhỏ
        {
            B b = new B();
            b.Ong(0, 0, 0, 30, 0, 100); b.Ong(0, 30, 0, 30, 20, 100); b.Ong(0, 30, 20, 0, 20, 100); b.Ong(0, 0, 20, 0, 0, 100);
            b.Ong(0, 30, 10, 36, 13, 65); b.Ong(0, 36, 13, 36, 7, 65); b.Ong(0, 36, 7, 30, 10, 65);
            b.Chuoi(0, 36, 10, 1, 0, new double[] { 1.5, 3 }, new int[] { 32, 25 });
            b.Ong(0, -5, 10, 0, 10, 100); b.Nguon(-5, 10, 0);
            DauVaoMang dv = Dv(); MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
            InKq("N4b vong long (khoi chung khop + khoi chuyen tiep)", kq, m); Soat(k, "N4b", kq, m, dv);
        }
        // (c) hai tầng, mỗi tầng một vòng + 2 ống đứng; vùng có đầu ở CẢ HAI tầng (S chứa ống đứng)
        {
            B b = new B();
            b.Tang(1, "2", 3.6, 0);
            for (int t = 0; t < 2; t++) { b.Ong(t, 0, 0, 20, 0, 100); b.Ong(t, 20, 0, 20, 10, 100); b.Ong(t, 20, 10, 0, 10, 100); b.Ong(t, 0, 10, 0, 0, 100); }
            b.Chuoi(1, 10, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 32, 25 });
            b.Chuoi(0, 20, 5, 1, 0, new double[] { 1.5, 3 }, new int[] { 32, 25 });
            b.OngDung("OD1", 0, 0, 0, 100); b.OngDung("OD1", 1, 0, 0, 100);
            b.OngDung("OD2", 0, 20, 10, 100); b.OngDung("OD2", 1, 20, 10, 100);
            b.Nguon(10, 10, 0);
            DauVaoMang dv = Dv(); MangOng m = DungDoThi.Dung(b.dq, dv);
            dv.DaGiac = Hop(m, -1, -10, 30, 11); dv.TangVung = -1;
            KetQuaMang kq = GiaiMang.Giai(m, dv);
            InKq("N4c hai tang vung hai tang", kq, m); Soat(k, "N4c", kq, m, dv);
            DauVaoMang dg = Dv(); MangOng mg = DungDoThi.Dung(b.dq, dg); dg.DaGiac = dv.DaGiac; dg.TangVung = -1; dg.LuonGiaiMang = true;
            KetQuaMang kg = GiaiMang.Giai(mg, dg);
            InKq("N4c giai mang", kg, mg);
        }
        // (d) vòng đơn, hai nửa khác DN (nửa ngắn DN65, nửa dài DN100): a_td theo A chứ không theo L
        {
            B b = new B();
            b.Ong(0, 0, 0, -7.5, 0, 65); b.Ong(0, -7.5, 0, -7.5, 5, 65); b.Ong(0, -7.5, 5, 0, 5, 65);
            b.Ong(0, 0, 0, 15, 0, 100); b.Ong(0, 15, 0, 15, 5, 100); b.Ong(0, 15, 5, 0, 5, 100);
            b.Chuoi(0, 0, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
            b.Ong(0, 0, 5, 0, 10, 100); b.Nguon(0, 10, 0);
            DauVaoMang dv = Dv(); MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
            InKq("N4d vong don A1 != A2", kq, m); Soat(k, "N4d", kq, m, dv);
            if (kq.Loi.Count == 0)
            {
                int nm = NutTai(m, 0, 0, 0), nx = NutTai(m, 0, 5, 0);
                double A1 = 20 / (100 * 517.0), A2 = 35 / (100 * 5205.0), Q = kq.Qct;
                k.So("N4d P_x = P_m + max(A1,A2).Q^2/4", PN(kq, nx), PN(kq, nm) + Math.Max(A1, A2) * Q * Q / 4, 1e-12);
            }
        }
        // (e) vòng có đầu nằm TRÊN vòng, vùng nằm trọn trên một nửa
        {
            B b = new B();
            b.Ong(0, 0, 0, 30, 0, 50); b.Ong(0, 30, 0, 30, 10, 50); b.Ong(0, 30, 10, 0, 10, 50); b.Ong(0, 0, 10, 0, 0, 50);
            foreach (double x in new double[] { 5, 8, 11, 14 }) b.Dau(0, x, 0);
            b.Ong(0, 20, 10, 20, 15, 80); b.Nguon(20, 15, 0);
            DauVaoMang dv = Dv(); MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
            InKq("N4e dau tren vong, mot nua", kq, m); Soat(k, "N4e", kq, m, dv);
        }
        // (f) mạng rời: thêm mảnh không nối nguồn có đầu trong đa giác
        {
            B b = new B();
            b.Ong(0, 0, 0, -7.5, 0, 100); b.Ong(0, -7.5, 0, -7.5, 5, 100); b.Ong(0, -7.5, 5, 0, 5, 100);
            b.Ong(0, 0, 0, 15, 0, 100); b.Ong(0, 15, 0, 15, 5, 100); b.Ong(0, 15, 5, 0, 5, 100);
            b.Chuoi(0, 0, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
            b.Ong(0, 0, 5, 0, 10, 100); b.Nguon(0, 10, 0);
            b.Ong(0, 3, -1, 3, -4, 25); b.Dau(0, 3, -4);
            DauVaoMang dv = Dv(); MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
            InKq("N4f mang roi", kq, m); Soat(k, "N4f", kq, m, dv);
        }
        // (g) đầu phun nằm đúng tại khớp x của vòng (x thuộc H)
        {
            B b = new B();
            b.Ong(0, 0, 0, -2, 0, 100); b.Ong(0, -2, 0, -2, -40, 100); b.Ong(0, -2, -40, 2, -40, 100); b.Ong(0, 2, -40, 2, 0, 100); b.Ong(0, 2, 0, 0, 0, 100);
            b.Ong(0, 0, 0, 0, 10, 100); b.Nguon(0, 10, 0);
            b.Dau(0, 0, 0);
            b.Chuoi(0, 2, -1, 1, 0, new double[] { 1.5, 3 }, new int[] { 25, 25 });
            DauVaoMang dv = Dv(); MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
            InKq("N4g dau tai khop x", kq, m); Soat(k, "N4g", kq, m, dv);
        }
    }
    // ===================== N5 =====================
    static B LuoiTruc(double xTu, double yTu)
    {
        B b = HinhC();
        b.Chuoi(0, 22.5, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
        if (!double.IsNaN(xTu)) b.Tu("TU1", 0, xTu, yTu);
        return b;
    }
    static void N5(ThuKiem k)
    {
        foreach (double[] tu in new double[][] { new double[] { 15.5, 6 }, new double[] { 30.5, 6 }, new double[] { 11, 12.5 } })
        {
            string ten = "N5 luoi la khoi truc, tu (" + S(tu[0]) + ";" + S(tu[1]) + ")";
            DauVaoMang dv = Dv(); dv.Hong = Hong(); dv.DaGiac = Hop(null, 22, -5, 23, -1);
            MangOng m; KetQuaMang kq = Tinh(LuoiTruc(tu[0], tu[1]), dv, out m);
            InKq(ten, kq, m); Soat(k, ten, kq, m, dv);
            DauVaoMang dg = Dv(); dg.Hong = Hong(); dg.DaGiac = dv.DaGiac; dg.LuonGiaiMang = true;
            MangOng mg; KetQuaMang kg = Tinh(LuoiTruc(tu[0], tu[1]), dg, out mg);
            InKq(ten + " giai mang", kg, mg);
            if (kq.Loi.Count == 0 && kg.Loi.Count == 0) k.Dung(ten + ": PB b212 >= giai mang", kq.PB >= kg.PB - 1e-12, S(kq.PB) + " / " + S(kg.PB));
        }
        // khối dưới E với x ≠ E, tủ trên một nửa: nhánh cây thêm ở (0;2,5) ⇒ E = (0;2,5)
        {
            B b = new B();
            b.Ong(0, 0, 5, 0, 0, 100);
            b.Ong(0, 0, 0, -8, 0, 50); b.Ong(0, -8, 0, -8, -6, 50); b.Ong(0, -8, -6, -1, -6, 50); b.Ong(0, -1, -6, 0, 0, 50);
            b.Chuoi(0, -8, -6, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
            b.Chuoi(0, 0, 2.5, 1, 0, new double[] { 1.5, 3 }, new int[] { 25, 25 });
            b.Nguon(0, 5, 0); b.Tu("TU1", 0, -8.5, -3);
            DauVaoMang dv = Dv(); dv.Hong = Hong();
            MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
            InKq("N5d khoi duoi E, x != E, tu tren nua", kq, m); Soat(k, "N5d", kq, m, dv);
            DauVaoMang dg = Dv(); dg.Hong = Hong(); dg.LuonGiaiMang = true;
            MangOng mg; KetQuaMang kg = Tinh(b, dg, out mg);
            InKq("N5d giai mang", kg, mg);
            if (kq.Loi.Count == 0 && kg.Loi.Count == 0) k.Dung("N5d: PB b212 >= giai mang", kq.PB >= kg.PB - 1e-12, S(kq.PB) + " / " + S(kg.PB));
        }
        // N4g đơn điệu: thêm đầu hoạt động tại khớp x có làm PB giảm?
        foreach (bool coDauX in new bool[] { true, false })
        {
            B b = new B();
            b.Ong(0, 0, 0, -2, 0, 100); b.Ong(0, -2, 0, -2, -40, 100); b.Ong(0, -2, -40, 2, -40, 100); b.Ong(0, 2, -40, 2, 0, 100); b.Ong(0, 2, 0, 0, 0, 100);
            b.Ong(0, 0, 0, 0, 10, 100); b.Nguon(0, 10, 0);
            if (coDauX) b.Dau(0, 0, 0);
            b.Chuoi(0, 2, -1, 1, 0, new double[] { 1.5, 3 }, new int[] { 25, 25 });
            DauVaoMang dv = Dv(); MangOng m = DungDoThi.Dung(b.dq, dv); dv.DaGiac = Hop(m, -1, -1.5, 5, 0.5);
            KetQuaMang kq = GiaiMang.Giai(m, dv);
            InKq("N5g " + (coDauX ? "CO" : "KHONG") + " dau tai x", kq, m);
            Console.WriteLine("      DauChuDao=" + TenNut(m, kq.DauChuDao) + " n_dau=" + kq.N);
        }
        // N4e: dòng "Thông tin: đầu bất lợi" của phương án n bị loại có lọt vào kết quả chọn?
        {
            B b = new B();
            b.Ong(0, 0, 0, 30, 0, 50); b.Ong(0, 30, 0, 30, 10, 50); b.Ong(0, 30, 10, 0, 10, 50); b.Ong(0, 0, 10, 0, 0, 50);
            foreach (double x in new double[] { 5, 8, 11, 14 }) b.Dau(0, x, 0);
            b.Ong(0, 20, 10, 20, 15, 80); b.Nguon(20, 15, 0);
            DauVaoMang dv = Dv(); MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
            int soTT = 0; foreach (string s in kq.CanhBao) if (s.StartsWith("Thông tin: đầu bất lợi")) soTT++;
            Console.WriteLine("   [N5e] DauChuDao=" + TenNut(m, kq.DauChuDao) + " so dong 'Thong tin: dau bat loi' = " + soTT);
            k.Dung("N5e: CanhBao chi mot dong 'dau bat loi' va dung dau chu dao cua phuong an chon", soTT <= 1 && (soTT == 0 || kq.CanhBao.Exists(s => s.StartsWith("Thông tin: đầu bất lợi") && s.Contains(m.Nut[kq.DauChuDao].Handle))), soTT + " dong");
        }
    }
    static void N6(ThuKiem k)
    {
        foreach (bool gm in new bool[] { false, true })
        {
            B b = new B();
            b.Ong(0, 0, 0, 30, 0, 50); b.Ong(0, 30, 0, 30, 10, 50); b.Ong(0, 30, 10, 0, 10, 50); b.Ong(0, 0, 10, 0, 0, 50);
            foreach (double x in new double[] { 5, 8, 11, 14 }) b.Dau(0, x, 0);
            b.Ong(0, 20, 10, 20, 15, 80); b.Nguon(20, 15, 0);
            b.Tu("TU1", 0, 9.5, -0.6);
            DauVaoMang dv = Dv(); dv.Hong = Hong(); dv.LuonGiaiMang = gm;
            MangOng m = DungDoThi.Dung(b.dq, dv); dv.DaGiac = Hop(m, 4.5, -0.5, 14.5, 0.5);
            KetQuaMang kq = GiaiMang.Giai(m, dv);
            InKq("N6 dau tren vong + tu tren vong giua cac dau" + (gm ? " (giai mang)" : ""), kq, m);
            if (!gm) k.Dung("N6 khong loi", kq.Loi.Count == 0, Loi(kq));
        }
        foreach (bool coDauX in new bool[] { true, false })
        {
            B b = new B();
            b.Ong(0, 0, 0, -2, 0, 32); b.Ong(0, -2, 0, -2, -40, 32); b.Ong(0, -2, -40, 2, -40, 32); b.Ong(0, 2, -40, 2, 0, 32); b.Ong(0, 2, 0, 0, 0, 32);
            b.Ong(0, 0, 0, 0, 10, 100); b.Nguon(0, 10, 0);
            if (coDauX) b.Dau(0, 0, 0);
            b.Chuoi(0, 2, -1, 1, 0, new double[] { 1.5, 3 }, new int[] { 25, 25 });
            DauVaoMang dv = Dv(); MangOng m = DungDoThi.Dung(b.dq, dv); dv.DaGiac = Hop(m, -1, -1.5, 5, 0.5);
            KetQuaMang kq = GiaiMang.Giai(m, dv);
            InKq("N6g vong DN32 " + (coDauX ? "CO" : "KHONG") + " dau tai x", kq, m);
            Console.WriteLine("      DauChuDao=" + TenNut(m, kq.DauChuDao) + " n_dau=" + kq.N + " P(x)=" + S(PN(kq, NutTai(m, 0, 0, 0))));
        }
    }
    static void N7(ThuKiem k)
    {
        // (a) vùng cây + vòng nhánh bên chỉ mang tủ (R_B rỗng), tủ trên vòng
        {
            B b = new B();
            b.Ong(0, 0, 10, 0, 0, 100);
            b.Chuoi(0, 0, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 });
            b.Ong(0, 0, 5, 6, 5, 65); b.Ong(0, 6, 5, 6, 8, 65); b.Ong(0, 6, 8, 10, 8, 65); b.Ong(0, 10, 8, 10, 2, 65); b.Ong(0, 10, 2, 6, 2, 65); b.Ong(0, 6, 2, 6, 5, 65);
            b.Tu("TU1", 0, 10.5, 5); b.Nguon(0, 10, 0);
            DauVaoMang dv = Dv(); dv.Hong = Hong(); MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
            InKq("N7a vong chi mang tu", kq, m); Soat(k, "N7a", kq, m, dv);
        }
        // (b) lược trên vòng (G9c), tủ trên cung giữa (15;0) và (25;0) (E = n, cung dưới E)
        {
            B b = new B();
            b.Ong(0, 0, 0, 30, 0, 100); b.Ong(0, 30, 0, 30, 10, 100); b.Ong(0, 30, 10, 0, 10, 100); b.Ong(0, 0, 10, 0, 0, 100);
            foreach (double x in new double[] { 5, 15, 25 }) b.Chuoi(0, x, 0, 0, -1, new double[] { 1.5, 3, 3, 3 }, new int[] { 32, 32, 25, 25 });
            b.Nguon(20, 10, 0); b.Tu("TU1", 0, 20, -0.5);
            DauVaoMang dv = Dv(); dv.Hong = Hong(); MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
            InKq("N7b luoc tren vong, tu tren cung", kq, m); Soat(k, "N7b", kq, m, dv);
        }
    }
}
