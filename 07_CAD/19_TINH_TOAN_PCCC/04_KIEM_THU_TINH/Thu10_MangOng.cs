// Thu10_MangOng.cs — ca G0–G18 (KE_HOACH_THUY_LUC mục 7.3): đồ thị, giải 3 dạng (cây / B.2.12 / giải mạng GGA), vùng, họng, bơm, trình bày, mô hình 3D.
// Test dựng DauVaoMang TRỰC TIẾP (không qua ThamSoTl). Số mong lấy từ ca vàng TS (khảo sát F mục 2), ca tay TT1 (KE_HOACH 6.2), hoặc tính tay trong test.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class Thu10_MangOng
{
    public static void Chay(ThuKiem k)
    {
        G0(k); G1(k); G2(k); G3(k); G4(k); G5(k); G6(k); G7(k); G8(k); G9(k); G9b(k); G9c(k); G9d(k); G9e(k); G9f(k); G9g(k); G9h(k); G9i(k); G9k(k); G9l(k); G9m(k); G9n(k); G9o(k); G9p(k); G9q(k); G9r(k); G9s(k); G9t(k);
        G10(k); G11(k); G12(k); G13(k); G14(k); G15(k); G16(k); G17(k); G18(k); G19(k); G20(k); G21(k); G22(k);
    }

    // ===================== bộ dựng bản vẽ thử =====================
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
        public DoanTho OngZ(int tang, double x1, double y1, double z1, double x2, double y2, double z2, int dn)
        {
            DoanTho d = Ong(tang, x1, y1, x2, y2, dn); d.Z1 = z1; d.Z2 = z2; d.NguonZ = "xdata"; return d;
        }
        public string Dau(int tang, double x, double y, int huong)
        {
            DauTho d = new DauTho(); d.Handle = "D" + (++dem); d.Tang = tang; d.X = x; d.Y = y; d.Huong = huong; dq.Dau.Add(d); return d.Handle;
        }
        public string Dau(int tang, double x, double y) { return Dau(tang, x, y, 0); }
        public void Nguon(double x, double y, int tang) { dq.Nguon = new double[] { x, y, tang }; }
        // chuỗi đầu: từ (x0,y0) theo (ux,uy), đoạn i dài L[i] DN dn[i], đầu ở mút xa mỗi đoạn; trả handle gần → xa
        public List<string> Chuoi(int tang, double x0, double y0, double ux, double uy, double[] L, int[] dn, double[] kt)
        {
            List<string> ds = new List<string>();
            double x = x0, y = y0;
            for (int i = 0; i < L.Length; i++)
            {
                double x2 = x + ux * L[i], y2 = y + uy * L[i];
                DoanTho d = Ong(tang, x, y, x2, y2, dn[i]);
                if (kt != null && !double.IsNaN(kt[i])) d.KtGhiDe = kt[i];
                ds.Add(Dau(tang, x2, y2));
                x = x2; y = y2;
            }
            return ds;
        }
    }

    static double Kg(double gpm) { return gpm * 0.0630902 / Math.Sqrt(0.00689476); }

    // Bảng B.2 khí–nước như lõi TS (F mục 1.3): DN → {d trong, K_T}; Od = d, Day = 0 ⇒ DTrong = d
    static Dictionary<int, HangB2> KhiNuoc()
    {
        double[,] t = { { 15, 16.3, 0.18 }, { 20, 21.8, 0.926 }, { 25, 27.9, 3.65 }, { 32, 36.7, 16.5 }, { 40, 42, 34.5 }, { 50, 54, 135 }, { 65, 69.1, 517 },
                        { 80, 81.5, 1262 }, { 90, 94, 2725 }, { 100, 106, 5205 }, { 125, 132, 16940 }, { 150, 157, 43000 } };
        Dictionary<int, HangB2> d = new Dictionary<int, HangB2>();
        for (int i = 0; i < t.GetLength(0); i++)
        {
            HangB2 h = new HangB2(); h.Loai = "khi_nuoc"; h.Dn = (int)t[i, 0]; h.Od = t[i, 1]; h.Day = 0; h.Kt = t[i, 2]; h.MacDinh = true; d[h.Dn] = h;
        }
        return d;
    }
    static double KtKN(int dn) { return KhiNuoc()[dn].Kt; }

    static DauVaoMang Dv(string nhom, double i, double qmin, double s, double k)
    {
        DauVaoMang dv = new DauVaoMang();
        dv.Nhom = nhom; dv.I = i; dv.Qmin = qmin; dv.Smin = s; dv.TPhut = 60; dv.LMax = 4; dv.KMacDinh = k; dv.HangOng = KhiNuoc();
        dv.CachVung = "DaGiac"; dv.OmegaMax = 12;
        return dv;
    }

    static List<double[]> Hop(MangOng m, int tang)
    {
        double x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9;
        foreach (NutMang n in m.Nut)
            if (n.Loai == LoaiNut.DauPhun && (tang < 0 || n.Tang == tang)) { x0 = Math.Min(x0, n.X); y0 = Math.Min(y0, n.Y); x1 = Math.Max(x1, n.X); y1 = Math.Max(y1, n.Y); }
        return new List<double[]> { new double[] { x0 - 0.5, y0 - 0.5 }, new double[] { x1 + 0.5, y0 - 0.5 }, new double[] { x1 + 0.5, y1 + 0.5 }, new double[] { x0 - 0.5, y1 + 0.5 } };
    }

    static KetQuaMang Tinh(B b, DauVaoMang dv, out MangOng m)
    {
        m = DungDoThi.Dung(b.dq, dv);
        if (dv.CachVung == "DaGiac" && dv.DaGiac == null) dv.DaGiac = Hop(m, -1);
        return GiaiMang.Giai(m, dv);
    }

    static int NutH(MangOng m, string h) { foreach (NutMang n in m.Nut) if (n.Handle == h) return n.Id; return -1; }
    static int NutTai(MangOng m, double x, double y, int tang)
    {
        foreach (NutMang n in m.Nut) if (n.Tang == tang && Math.Abs(n.X - x) < 1e-6 && Math.Abs(n.Y - y) < 1e-6) return n.Id;
        return -1;
    }
    static KqNut KN(KetQuaMang kq, int nut) { foreach (KqNut n in kq.Nut) if (n.Nut == nut) return n; return null; }
    static double PN(KetQuaMang kq, int nut) { KqNut n = KN(kq, nut); return n == null ? double.NaN : n.P; }
    static string Loi(KetQuaMang kq) { return kq.Loi.Count == 0 ? "" : kq.Loi[0]; }
    static bool CoChu(List<string> ds, string con) { foreach (string s in ds) if (s.Contains(con)) return true; return false; }
    static PhepKiem Kiem(KetQuaMang kq, string ma)
    {
        foreach (PhepKiem p in kq.So.Kiem) if (p.Ten.StartsWith(ma + " ")) return p;
        return null;
    }

    // nhánh cụt tính ngược từ đầu xa (như F8 lõi TS): segs {L, K_T} xa → gần; trả {P nút, Q nhánh}
    static double[] Nhanh(double K, double p1, double[,] segs)
    {
        double P = p1, Q = 0;
        for (int i = 0; i < segs.GetLength(0); i++) { Q += K * Math.Sqrt(P); P += Q * Q * segs[i, 0] / (100 * segs[i, 1]); }
        return new double[] { P, Q };
    }

    // TsSoLieu → bản vẽ thử: ống chính dọc x, hàng = chữ T, nhánh trái −y, nhánh phải +y; nguồn tại T hàng cuối (hoặc qua ống lNguon)
    static B TuTs(TsSoLieu sl, int dnNguon, double lNguon, DauVaoMang dv, List<string> dauTraiHangI)
    {
        B b = new B();
        double K = !double.IsNaN(sl.K) ? sl.K : Kg(sl.KGpm);
        int soHang = sl.OngChinh.Count + 1;
        double x = 0;
        for (int h = 0; h < soHang; h++)
        {
            if (h > 0) { TsDoan oc = sl.OngChinh[h - 1]; DoanTho d = b.Ong(0, x, 0, x + oc.L, 0, oc.Dn); if (!double.IsNaN(oc.Kt)) d.KtGhiDe = oc.Kt; x += oc.L; }
            List<string> tr = ThemNhanh(b, x, -1, sl.NhanhTrai);
            if (h == 0 && dauTraiHangI != null) dauTraiHangI.AddRange(tr);
            List<TsDoan> ph = sl.NhanhPhai ?? (sl.MotPhia ? null : sl.NhanhTrai);
            if (ph != null) ThemNhanh(b, x, 1, ph);
        }
        if (lNguon > 0) { b.Ong(0, x, 0, x + lNguon, 0, dnNguon); b.Nguon(x + lNguon, 0, 0); } else b.Nguon(x, 0, 0);
        dv.KMacDinh = K; dv.Q1 = sl.Q1;
        if (sl.Vong != null)
        {
            dv.SoTruc = sl.Mang == "cut" ? 1 : 2;
            foreach (TsDoan d in sl.Vong) { DoanVeBom v = new DoanVeBom(); v.Dn = d.Dn; v.L = d.L; v.CaQ = d.Ca || sl.Mang == "cut"; v.KtGhiDe = d.Kt; dv.VeBom.Add(v); }
        }
        return b;
    }

    static List<string> ThemNhanh(B b, double x, int huongY, List<TsDoan> ds)
    {
        int n = ds.Count;
        double[] L = new double[n]; int[] dn = new int[n]; double[] kt = new double[n];
        for (int i = 0; i < n; i++) { TsDoan d = ds[n - 1 - i]; L[i] = d.L; dn[i] = d.Dn; kt[i] = d.Kt; }
        return b.Chuoi(0, x, 0, 0, huongY, L, dn, kt);
    }

    static HongTl HongTs(TsHong h)
    {
        HongTl g = new HongTl(); g.SoTia = (int)h.SoTia; g.QTia = h.QTia; g.PLang = h.PLang; g.LVoiThuc = h.LVoi; g.LVoiH7 = 20; g.Kp = h.Kp; g.Dn = 50; g.LNhanh = 0; g.DzNguon = 0;
        return g;
    }

    // TT1 (KE_HOACH 6.2): hàng I đối xứng, mỗi nhánh 2 đầu: đầu1 —DN25 3 m— đầu2 —DN25 1,5 m— a; a —DN50 10 m— nguồn; K 5,6 gpm; q1 1,2
    static B TT1(DauVaoMang dv, out string dau1, out string dau2)
    {
        B b = new B();
        List<string> tr = b.Chuoi(0, 0, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Chuoi(0, 0, 0, 0, 1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Ong(0, 0, 0, 10, 0, 50); b.Nguon(10, 0, 0);
        dau1 = tr[1]; dau2 = tr[0];
        dv.KMacDinh = Kg(5.6); dv.Q1 = 1.2;
        return b;
    }

    // ===================== G0: trị số giới hạn khớp dòng nguyên văn =====================
    static void G0(ThuKiem k)
    {
        string goc = Environment.GetEnvironmentVariable("TKPCCC_TT_DIR");
        string d = goc == null ? null : Path.GetFullPath(Path.Combine(goc, "..", "..", "01_TRI_THUC", "08_CHUA_CHAY_NUOC"));
        if (d == null || !Directory.Exists(d)) { k.Loi("G0 nguyen van", "khong tim thay 01_TRI_THUC/08_CHUA_CHAY_NUOC tu TKPCCC_TT_DIR"); return; }
        string[] t = File.ReadAllLines(Path.Combine(d, "tcvn-7336-2021-thuy-luc.md"));
        string[] h = File.ReadAllLines(Path.Combine(d, "qcvn10-2025-phu-luc-h.md"));
        k.Chua("G0 :543 v 10 m/s", t[542], "10 m/s"); k.Chua("G0 :543 hut 2,8", t[542], "2,8 m/s");
        k.Chua("G0 :244 1 MPa", t[243], "1 MPa"); k.Chua("G0 :874 1 MPa", t[873], "1 MPa"); k.Chua("G0 :360 0,4", t[359], "0,4 MPa");
        k.Chua("G0 :358 1,5 m", t[357], "1,5 m"); k.Chua("G0 :872 20%", t[871], "20%"); k.Chua("G0 :834 H/100", t[833], "Z = H/100");
        k.Chua("G0 PLH:213 0,45", h[212], "0,45 MPa"); k.Chua("G0 PLH:229 2 tia", h[228], "lớn hơn 2"); k.Chua("G0 PLH:234 DN 65", h[233], "DN 65");
        k.Chua("G0 PLH:220 4 L/s", h[219], "4 L/s");
    }

    // ===================== G1 MAU (+ vòng, họng) =====================
    static void G1(ThuKiem k)
    {
        TsSoLieu sl = CaMau.Mau();
        DauVaoMang dv = Dv("3", 0.24, 60, 120, 0);
        List<string> tr = new List<string>();
        sl.Vong = null;
        B b = TuTs(sl, 0, 0, dv, tr);
        MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
        k.Dung("G1 MAU khong loi", kq.Loi.Count == 0, Loi(kq));
        if (kq.Loi.Count > 0) return;
        k.So("G1 MAU Q_CT", kq.Qct, 155.522396, 1e-6);
        k.So("G1 MAU P_E = Pvung", PN(kq, kq.NutE), 0.444462, 1e-6);
        k.Dung("G1 MAU dau chu dao = dau xa nhanh trai hang I", m.Nut[kq.DauChuDao].Handle == tr[tr.Count - 1]);
        k.Chu("G1 MAU cach giai", kq.CachGiai, "cay");
        try
        {
            TsKetQua ts = LoiTs.TinhThuyLuc(CaMau.Mau());
            k.So("G1 MAU Q_CT = LoiTs.Qsp", kq.Qct, ts.Qsp, 1e-9);
        }
        catch (Exception ex) { Console.WriteLine("      (G1: LoiTs chua dung duoc: " + ex.GetType().Name + ")"); }

        // G1b: + vòng TS ⇒ VeBom (2 trục), họng chung không tủ (tủ ảo tại nguồn)
        TsSoLieu s2 = CaMau.Mau();
        DauVaoMang d2 = Dv("3", 0.24, 60, 120, 0);
        B b2 = TuTs(s2, 0, 0, d2, null);
        d2.Hong = HongTs(s2.Hong);
        KetQuaMang k2 = Tinh(b2, d2, out m);
        k.Dung("G1b khong loi", k2.Loi.Count == 0, Loi(k2));
        if (k2.Loi.Count == 0)
        {
            k.So("G1b QNguon = Q_CT + QVT", k2.QNguon, k2.Qct + 5.2, 1e-12);
            k.So("G1b PJ", k2.PJ, 1.127995, 1e-6);
            k.So("G1b Qbom", k2.Qbom, 160.722396, 1e-6);
            k.Chu("G1b nhanh Qbom", k2.NhanhQbom, "Q_CT + QVT");
            k.Dung("G1b hong khong thang", !k2.HongThang);
            k.Dung("G1b tủ ảo: sprinkler quyết định ⇒ P_sprinkler(j) = P nguồn ≥ P_họng(j)", Math.Abs(k2.PSpNutRe - k2.PNguon) <= 1e-12 && k2.PSpNutRe >= k2.PHongNutRe,
                ThuKiem.In(k2.PSpNutRe) + "/" + ThuKiem.In(k2.PHongNutRe));
        }
        // G1c: P lăng 0,9 ⇒ họng thắng tại nguồn
        TsSoLieu s3 = CaMau.Mau(); s3.Hong.PLang = 0.9;
        DauVaoMang d3 = Dv("3", 0.24, 60, 120, 0);
        B b3 = TuTs(s3, 0, 0, d3, null);
        d3.Hong = HongTs(s3.Hong);
        KetQuaMang k3 = Tinh(b3, d3, out m);
        k.Dung("G1c khong loi", k3.Loi.Count == 0, Loi(k3));
        if (k3.Loi.Count == 0)
        {
            double pvt = 0.9 + 0.012 * 2.6 * 2.6 * 40 / 100;
            k.So("G1c P nguon = PVT", k3.PNguon, pvt, 1e-12);
            k.So("G1c PVT = 0,932448", pvt, 0.932448, 1e-9);
            k.Dung("G1c HongThang", k3.HongThang);
            double q = k3.Qct + 5.2, pj = pvt;
            double[] L = { 85, 44.3, 34, 4 };
            for (int i = 0; i < 4; i++) { double qd = i == 3 ? q : q / 2; pj += qd * qd * L[i] / (100 * 16940); }
            k.So("G1c PJ tinh tay", k3.PJ, pj, 1e-9);
            // tủ ảo tại nguồn: so áp tại nguồn (j = nguồn), nhánh ảo L = 0, Δz = 0 ⇒ P_họng(j) = PVT
            TrinhBayTl.DienSo(k3, m, d3, null);
            BuocTinh sr = Buoc(k3, "So áp tại nút rẽ");
            k.Chua("G1c thuyết minh: P_họng(j) = PVT (tủ ảo)", sr == null ? "" : sr.ThaySo, "P_họng(j) = P_VT + Σ ΔP(c*→j) ± Δz = " + SoVn.Viet(pvt, 5));
            k.So("G1c tủ ảo: P_họng(j) = PVT", k3.PHongNutRe, pvt, 1e-12);
            k.So("G1c tủ ảo: max(…) = P nguồn", Math.Max(k3.PSpNutRe, k3.PHongNutRe), k3.PNguon, 1e-12);
            try
            {
                TsKetQua ts = LoiTs.TinhThuyLuc(s3);
                Console.WriteLine("      G1c: PJ plugin - PJ LoiTs = " + ThuKiem.In(k3.PJ - ts.PJ) + " MPa (lech CO CHU Y, muc 4.7.1)");
            }
            catch (Exception ex) { Console.WriteLine("      (G1c: LoiTs chua dung duoc: " + ex.GetType().Name + ")"); }
        }
    }

    // ===================== G2 GOC =====================
    static void G2(ThuKiem k)
    {
        TsSoLieu sl = CaMau.Goc(); sl.Vong = null;
        DauVaoMang dv = Dv("5", 0.16, 30, 90, 0);
        MangOng m; KetQuaMang kq = Tinh(TuTs(sl, 0, 0, dv, null), dv, out m);
        k.Dung("G2 GOC khong loi", kq.Loi.Count == 0, Loi(kq));
        if (kq.Loi.Count == 0) k.So("G2 GOC Q_CT 2 hang", kq.Qct, 23.802080, 1e-6);
        // hàng II chỉ nhanh_trai[2..] + nhanh_phai[1..]
        TsSoLieu s2 = CaMau.Goc(); s2.Vong = null;
        DauVaoMang d2 = Dv("5", 0.16, 30, 90, 0);
        d2.DaGiac = new List<double[]> { new double[] { -0.5, -11.93 }, new double[] { 0.5, -11.93 }, new double[] { 0.5, -5.93 }, new double[] { 3.5, -5.93 },
                                          new double[] { 3.5, 1.07 }, new double[] { 0.5, 1.07 }, new double[] { 0.5, 4.07 }, new double[] { -0.5, 4.07 } };
        KetQuaMang k2 = Tinh(TuTs(s2, 0, 0, d2, null), d2, out m);
        k.Dung("G2 hang cuoi thieu dau khong loi", k2.Loi.Count == 0, Loi(k2));
        if (k2.Loi.Count == 0) { k.So("G2 hang cuoi thieu dau Q_CT", k2.Qct, 19.581899, 1e-6); k.Dung("G2 n = 9", k2.N == 9, "n=" + k2.N); }
        TsSoLieu s3 = CaMau.Goc(); s3.Vong = null; s3.OngChinh = new List<TsDoan>();
        DauVaoMang d3 = Dv("5", 0.16, 30, 90, 0);
        KetQuaMang k3 = Tinh(TuTs(s3, 0, 0, d3, null), d3, out m);
        if (k3.Loi.Count == 0) k.So("G2 mot hang Q_CT", k3.Qct, 11.897481, 1e-6); else k.Loi("G2 mot hang", Loi(k3));
    }

    // ===================== G3 bất đối xứng một hàng =====================
    static void G3(ThuKiem k)
    {
        TsSoLieu sl = new TsSoLieu();
        sl.KGpm = 8; sl.Q1 = 1.3; sl.QMin = 10; sl.Z = 0; sl.DoiXung = false;
        sl.NhanhTrai = new List<TsDoan> { MoiDoan(25, 3), MoiDoan(25, 1.5) };
        sl.NhanhPhai = new List<TsDoan> { MoiDoan(25, 2) };
        sl.OngChinh = new List<TsDoan>();
        DauVaoMang dv = Dv("1", 0.08, 10, 60, 0);
        MangOng m; KetQuaMang kq = Tinh(TuTs(sl, 0, 0, dv, null), dv, out m);
        k.Dung("G3 khong loi", kq.Loi.Count == 0, Loi(kq));
        if (kq.Loi.Count > 0) return;
        double K = Kg(8), p1 = Math.Pow(1.3 / K, 2);
        double[] t = Nhanh(K, p1, new double[,] { { 3, 3.65 }, { 1.5, 3.65 } });
        double[] ph = Nhanh(K, p1, new double[,] { { 2, 3.65 } });
        double pa = Math.Max(t[0], ph[0]);
        double qi = t[1] * Math.Sqrt(pa / t[0]) + ph[1] * Math.Sqrt(pa / ph[0]);
        k.So("G3 QI = B.2.11.3 tinh tay", kq.Qct, qi, 1e-9);
        try
        {
            TsKetQua ts = LoiTs.TinhThuyLuc(sl);
            k.So("G3 QI = LoiTs", kq.Qct, ts.QI, 1e-9);
        }
        catch (Exception ex) { Console.WriteLine("      (G3: LoiTs chua dung duoc: " + ex.GetType().Name + ")"); }
    }
    static TsDoan MoiDoan(int dn, double l) { TsDoan d = new TsDoan(); d.Dn = dn; d.L = l; return d; }

    // ===================== G4 TT1 =====================
    static void G4(ThuKiem k)
    {
        DauVaoMang dv = Dv("1", 0.08, 10, 60, 0);
        string d1, d2;
        MangOng m; KetQuaMang kq = Tinh(TT1(dv, out d1, out d2), dv, out m);
        k.Dung("G4 TT1 khong loi", kq.Loi.Count == 0, Loi(kq));
        if (kq.Loi.Count > 0) return;
        k.So("G4 TT1 K", kq.K1, 4.254910, 1e-5);
        k.So("G4 TT1 P1", kq.P1, 0.079539, 1e-5);
        k.So("G4 TT1 P2", PN(kq, NutH(m, d2)), 0.091375, 1e-5);
        k.So("G4 TT1 q2", KN(kq, NutH(m, d2)).QDau, 1.286186, 1e-5);
        k.So("G4 TT1 Pa", PN(kq, NutTai(m, 0, 0, 0)), 0.116777, 1e-5);
        k.So("G4 TT1 QI", kq.Qct, 4.972372, 1e-5);
        k.So("G4 TT1 P nguon", kq.PNguon, 0.135091, 1e-5);
    }

    // ===================== G5 TT2: nguồn thấp hơn 3 m qua ống đứng DN50 =====================
    static void G5(ThuKiem k)
    {
        DauVaoMang dv1 = Dv("1", 0.08, 10, 60, 0); string a, c;
        MangOng m1; KetQuaMang k1 = Tinh(TT1(dv1, out a, out c), dv1, out m1);
        DauVaoMang dv = Dv("1", 0.08, 10, 60, 0);
        B b = TT2(dv);
        MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
        k.Dung("G5 TT2 khong loi", kq.Loi.Count == 0 && k1.Loi.Count == 0, Loi(kq) + Loi(k1));
        if (kq.Loi.Count > 0 || k1.Loi.Count > 0) return;
        DoanMang dung = null;
        foreach (DoanMang d in m.Doan) if (d.OngDung) dung = d;
        k.Dung("G5 co ong dung, Khoa dung:OD1#0", dung != null && dung.Khoa == "dung:OD1#0", dung == null ? "khong" : dung.Khoa);
        if (dung == null) return;
        k.So("G5 L ong dung = 3", dung.L, 3, 1e-12);
        double dp = kq.Qct * kq.Qct * 3 / (100 * 135);
        k.So("G5 P nguon TT2 - TT1 = 0,03 + dP dung", kq.PNguon - k1.PNguon, 0.03 + dp, 1e-9);
        k.So("G5 Z = 0,03", kq.Z, 0.03, 1e-12);
        k.So("G5 PDD2 = dP dung", kq.PDD2, dp, 1e-9);
    }

    static B TT2(DauVaoMang dv)
    {
        B b = new B();
        b.dq.Tang[0].CaoSan = 0;
        b.Tang(1, "2", 3, 0);
        b.Chuoi(1, 0, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Chuoi(1, 0, 0, 0, 1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Ong(1, 0, 0, 10, 0, 50);
        foreach (int t in new int[] { 0, 1 }) { OngDungTho o = new OngDungTho(); o.Handle = "OD" + t; o.Tang = t; o.X = 10; o.Y = 0; o.Ten = "OD1"; o.Dn = 50; b.dq.OngDung.Add(o); }
        b.Nguon(10, 0, 0);
        dv.KMacDinh = Kg(5.6); dv.Q1 = 1.2;
        return b;
    }

    // ===================== G6 hướng đầu (ChenhDau) =====================
    static void G6(ThuKiem k)
    {
        foreach (int huong in new int[] { 0, 1, 2 })
        {
            DauVaoMang dv = Dv("1", 0.08, 10, 60, 0); dv.ChenhDau = 0.2;
            string d1, d2; B b = TT1(dv, out d1, out d2);
            foreach (DauTho d in b.dq.Dau) d.Huong = huong;
            MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
            if (kq.Loi.Count > 0) { k.Loi("G6 huong " + huong, Loi(kq)); continue; }
            double mong = kq.P1 + (huong == 0 ? -0.002 : huong == 1 ? 0.002 : 0);
            k.So("G6 huong " + huong + ": P nut dau chu dao", PN(kq, kq.DauChuDao), mong, 1e-12);
            k.Dung("G6 huong " + huong + ": kiem cheo duoc (cung P0)", !double.IsNaN(kq.SaiSoKiemCheo) && kq.SaiSoKiemCheo <= 1e-9);
        }
        DauVaoMang dv2 = Dv("1", 0.08, 10, 60, 0); dv2.ChenhDau = 0.2; dv2.ZBom = -2; dv2.ZNuoc = -3;
        string e1, e2; B b2 = TT1(dv2, out e1, out e2);
        b2.dq.Dau[0].Huong = 1;      // một nhánh có cả đầu lên và xuống
        MangOng m2; KetQuaMang k2 = Tinh(b2, dv2, out m2);
        k.Dung("G6 tron len/xuong khong loi", k2.Loi.Count == 0, Loi(k2));
        if (k2.Loi.Count > 0) return;
        k.Dung("G6 tron: khong kiem cheo (SaiSoKiemCheo NaN)", double.IsNaN(k2.SaiSoKiemCheo));
        double mn = double.MaxValue; foreach (int h in k2.DauHoatDong) mn = Math.Min(mn, KN(k2, h).QDau / k2.Q1);
        k.So("G6 tron: min q/q1 = 1", mn, 1, 1e-9);
        double dd = k2.PB - (k2.PJ + k2.PCB + (m2.Nut[m2.NutNguon].Z - dv2.ZBom) / 100 - k2.PH);
        k.SoTuyetDoi("G6 tron: dong nhat thuc PB", dd, 0, 1e-9);
    }

    // ===================== G7 kiểm chéo + nhiều cao độ =====================
    static void G7(ThuKiem k)
    {
        // (i) cùng P0: GGA ≡ đặc tính đóng
        TsSoLieu s = CaMau.Mau(); s.Vong = null; DauVaoMang dv = Dv("3", 0.24, 60, 120, 0);
        MangOng m; KetQuaMang kq = Tinh(TuTs(s, 0, 0, dv, null), dv, out m);
        k.Dung("G7 MAU kiem cheo <= 1e-9", kq.Loi.Count == 0 && kq.SaiSoKiemCheo <= 1e-9, "sai so " + ThuKiem.In(kq.SaiSoKiemCheo) + " " + Loi(kq));
        TsSoLieu g = CaMau.Goc(); g.Vong = null; DauVaoMang dg = Dv("5", 0.16, 30, 90, 0);
        kq = Tinh(TuTs(g, 0, 0, dg, null), dg, out m);
        k.Dung("G7 GOC kiem cheo <= 1e-9", kq.Loi.Count == 0 && kq.SaiSoKiemCheo <= 1e-9, "sai so " + ThuKiem.In(kq.SaiSoKiemCheo));
        DauVaoMang dt = Dv("1", 0.08, 10, 60, 0); string a1, a2;
        kq = Tinh(TT1(dt, out a1, out a2), dt, out m);
        k.Dung("G7 TT1 kiem cheo <= 1e-9", kq.Loi.Count == 0 && kq.SaiSoKiemCheo <= 1e-9, "sai so " + ThuKiem.In(kq.SaiSoKiemCheo));

        // (ii) hàng I: nhánh trái cao +1 m (ống dốc từ a) ⇒ GGA; so lời giải chuẩn chia đôi lồng
        B b = new B();
        b.OngZ(0, 0, 0, 0, 0, -1.5, 1, 25); string h2 = b.Dau(0, 0, -1.5); b.OngZ(0, 0, -1.5, 1, 0, -4.5, 1, 25); string h1 = b.Dau(0, 0, -4.5);
        b.Chuoi(0, 0, 0, 0, 1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Nguon(0, 0, 0);
        DauVaoMang d2 = Dv("1", 0.08, 10, 60, Kg(5.6)); d2.Q1 = 1.2;
        MangOng m2; KetQuaMang k2 = Tinh(b, d2, out m2);
        k.Dung("G7 (ii) khong loi", k2.Loi.Count == 0, Loi(k2));
        if (k2.Loi.Count > 0) return;
        k.Dung("G7 (ii) khong kiem cheo duoc (P0 khac)", double.IsNaN(k2.SaiSoKiemCheo));
        foreach (KqDoan d in k2.Doan)
        {
            if (d.VeBom) continue;
            if (Math.Abs(d.PCuoi - (d.PDau + d.DeltaP + d.DeltaZ)) > 1e-12 || Math.Abs(d.DeltaP - d.Q * d.Q * d.L / (100 * d.Kt)) > 1e-12)
            { k.Loi("G7 (ii) doan " + d.Nhan + " P_gan = P_xa + dP + dz", "lech"); return; }
        }
        k.Dat("G7 (ii) moi doan P_gan = P_xa + Q2.L/(100KT) + dz (1e-12)");
        // lời giải chuẩn: chia đôi lồng (P nguồn ↔ áp đầu xa mỗi nhánh)
        double K = Kg(5.6), q1 = 1.2;
        double l1 = Math.Sqrt(1.5 * 1.5 + 1);
        Func<double, double, double[]> nhanhTrai = delegate(double pXa, double dummy)
        {   // đầu xa h1 (z=1) → h2 (z=1) → a (z=0)
            double q = K * Math.Sqrt(pXa), Q = q, P = pXa + Q * Q * 3 / (100 * 3.65);
            double qb = K * Math.Sqrt(P); Q += qb; P = P + Q * Q * l1 / (100 * 3.65) + 1.0 / 100;
            return new double[] { P, Q, q, qb };
        };
        Func<double, double, double[]> nhanhPhai = delegate(double pXa, double dummy)
        {
            double q = K * Math.Sqrt(pXa), Q = q, P = pXa + Q * Q * 3 / (100 * 3.65);
            double qb = K * Math.Sqrt(P); Q += qb; P += Q * Q * 1.5 / (100 * 3.65);
            return new double[] { P, Q, q, qb };
        };
        Func<Func<double, double, double[]>, double, double[]> theoPa = delegate(Func<double, double, double[]> f, double pa)
        {
            double lo = 0, hi = pa;
            for (int i = 0; i < 200; i++) { double mid = 0.5 * (lo + hi); if (f(mid, 0)[0] > pa) hi = mid; else lo = mid; }
            return f(0.5 * (lo + hi), 0);
        };
        double plo = 0, phi = 2;
        for (int i = 0; i < 200; i++)
        {
            double pm = 0.5 * (plo + phi);
            double[] t = theoPa(nhanhTrai, pm), p = theoPa(nhanhPhai, pm);
            double mn = Math.Min(Math.Min(t[2], t[3]), Math.Min(p[2], p[3])) / q1;
            if (mn > 1) phi = pm; else plo = pm;
        }
        double pa0 = 0.5 * (plo + phi);
        double qref = theoPa(nhanhTrai, pa0)[1] + theoPa(nhanhPhai, pa0)[1];
        k.So("G7 (ii) Q_CT = chia doi long", k2.Qct, qref, 1e-9);
        k.So("G7 (ii) P nguon = chia doi long", k2.PNguon, pa0, 1e-9);
        k.Dung("G7 (ii) dau chu dao = dau xa nhanh cao", m2.Nut[k2.DauChuDao].Handle == h1, m2.Nut[k2.DauChuDao].Handle);
        // cân bằng nút trên lưới con dựng thẳng từ m
        KqLuoi kl; LuoiCon lc = LuoiTuMang(m2, Kg(5.6), out kl, 1.2);
        k.Dung("G7 (ii) can bang nut <= 1e-10", kl.Loi == "" && kl.SaiSo <= 1e-10, kl.Loi + " " + ThuKiem.In(kl.SaiSo));
        double mx = 0;
        for (int i = 0; i < lc.Doan.Count; i++)
        {
            int u = lc.Doan[i][0], v = lc.Doan[i][1];
            double hu = kl.P[u] + lc.Z[u] / 100, hv = kl.P[v] + lc.Z[v] / 100;
            mx = Math.Max(mx, Math.Abs(hu - hv - lc.A[i] * kl.Q[i] * Math.Abs(kl.Q[i])));
        }
        k.SoTuyetDoi("G7 (ii) H_u - H_v = a.Q.|Q| (1e-12)", mx, 0, 1e-12);

        // G7b: nhánh 8 đầu (+0,1 m/đầu) trên ống chính 6 hàng (lệch 0,1 m/hàng)
        B b7 = new B();
        for (int h = 0; h < 6; h++)
        {
            double x = 3 * h, zh = 0.1 * h;
            if (h > 0) b7.OngZ(0, x - 3, 0, zh - 0.1, x, 0, zh, 80);
            for (int j = 0; j < 8; j++)
            {
                b7.OngZ(0, x, -3 * j, zh + 0.1 * j, x, -3 * (j + 1), zh + 0.1 * (j + 1), j < 4 ? 32 : 25);
                b7.Dau(0, x, -3 * (j + 1));
            }
        }
        b7.Nguon(15, 0, 0);
        DauVaoMang d7 = Dv("3", 0.24, 60, 120, Kg(5.6)); d7.Q1 = 1.2;
        Stopwatch sw = Stopwatch.StartNew();
        MangOng m7; KetQuaMang k7 = Tinh(b7, d7, out m7);
        sw.Stop();
        k.Dung("G7b khong loi + < 2 s", k7.Loi.Count == 0 && sw.ElapsedMilliseconds < 2000, Loi(k7) + " " + sw.ElapsedMilliseconds + " ms");
        KqLuoi kl7; LuoiTuMang(m7, Kg(5.6), out kl7, 1.2);
        k.Dung("G7b can bang <= 1e-10, SoVong <= 30", kl7.Loi == "" && kl7.SaiSo <= 1e-10 && kl7.SoVong <= 30, kl7.Loi + " sai so " + ThuKiem.In(kl7.SaiSo) + " vong " + kl7.SoVong);
        // G7c (quét mạng ngẫu nhiên 22/12): đầu đóng mở lại từ q ≈ 0 làm Newton dao động; nhánh cụt Q = 0 giữ ΔQ ở nền nhiễu số thực. Cột áp H = P + z/100, K = 4 ⇒ 1/K² = 0,0625
        double p0; KqLuoi kc = GiaiLuoi.GiaiTheoQ1(LuoiNho(new double[] { 0, 2, -3, 1 }, new int[] { 1, 2, 3 }, new double[] { 0.1, 0.001, 0.001 }), 1.2, out p0);
        double q2 = Math.Sqrt((0.11 + 0.03) / 0.0635), q3 = Math.Sqrt((0.11 - 0.01) / 0.0635), qt = 1.2 + q2 + q3;   // đầu 1 (z = 2) chủ đạo: H_1 = 0,09 + 0,02
        k.Dung("G7c dau dong mo: hoi tu", kc.Loi == "", kc.Loi);
        if (kc.Loi == "") { k.So("G7c dau dong mo: p nguon", p0, 0.11 + 0.1 * qt * qt, 1e-9); k.So("G7c dau dong mo: q2", kc.QDau[2], q2, 1e-9); }
        kc = GiaiLuoi.GiaiTheoQ1(LuoiNho(new double[] { 0, -1, 2, 0 }, new int[] { 1, 2 }, new double[] { 0.1, 0.1, 0.01 }), 1.2, out p0);
        qt = 1.2 + Math.Sqrt((0.254 + 0.01) / 0.0625);                                                                // đầu 2 (z = 2) chủ đạo: H_1 = 0,11 + 0,1·1,2² = 0,254
        k.Dung("G7c nhanh cut: hoi tu", kc.Loi == "", kc.Loi);
        if (kc.Loi == "") k.So("G7c nhanh cut: p nguon", p0, 0.254 + 0.1 * qt * qt, 1e-9);
    }

    // 4 nút: nguồn 0 – nút 1 – hai nhánh tới nút 2 và 3
    static LuoiCon LuoiNho(double[] z, int[] dau, double[] a)
    {
        LuoiCon l = new LuoiCon(); l.SoNut = 4; l.Nguon = 0; l.Z = z; l.NutGoc = new int[] { 0, 1, 2, 3 }; l.K = new double[4]; l.ZDau = new double[4];
        foreach (int h in dau) { l.K[h] = 4; l.ZDau[h] = z[h]; }
        for (int i = 0; i < 3; i++) { l.Doan.Add(new int[] { i == 0 ? 0 : 1, i + 1 }); l.A.Add(a[i]); l.DoanGoc.Add(i); }
        return l;
    }

    // lưới con = toàn bộ m (mọi đầu mở), giải theo q1
    static LuoiCon LuoiTuMang(MangOng m, double K, out KqLuoi kl, double q1)
    {
        LuoiCon lc = new LuoiCon();
        lc.SoNut = m.Nut.Count; lc.Z = new double[lc.SoNut]; lc.K = new double[lc.SoNut]; lc.ZDau = new double[lc.SoNut]; lc.QCoDinh = new double[lc.SoNut];
        lc.NutGoc = new int[lc.SoNut]; lc.Nguon = m.NutNguon;
        foreach (NutMang n in m.Nut)
        {
            lc.NutGoc[n.Id] = n.Id; lc.Z[n.Id] = n.Z;
            if (n.Loai == LoaiNut.DauPhun) { lc.K[n.Id] = K; lc.ZDau[n.Id] = n.ZDau; } else lc.ZDau[n.Id] = double.NaN;
        }
        Dictionary<int, HangB2> kn = KhiNuoc();
        foreach (DoanMang d in m.Doan) { lc.Doan.Add(new int[] { d.Tu, d.Toi }); lc.A.Add(d.L / (100 * kn[d.Dn].Kt)); lc.DoanGoc.Add(d.Id); }
        double p;
        kl = GiaiLuoi.GiaiTheoQ1(lc, q1, out p);
        return lc;
    }

    // ===================== G8 chọn đầu chủ đạo =====================
    static void G8(ThuKiem k)
    {
        B b = new B();
        b.Ong(0, 0, 0, 3, 0, 50);
        b.OngZ(0, 3, 0, 0, 3, 3, 2, 25); string gan = b.Dau(0, 3, 3);
        b.Ong(0, 3, 0, 3, -10, 50); string xa = b.Dau(0, 3, -10);
        b.Nguon(0, 0, 0);
        DauVaoMang dv = Dv("1", 0.08, 1, 6, Kg(5.6)); dv.Q1 = 1.2;
        MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
        k.Dung("G8 khong loi", kq.Loi.Count == 0, Loi(kq));
        if (kq.Loi.Count > 0) return;
        k.Dung("G8 h* = dau cao (gan hon)", m.Nut[kq.DauChuDao].Handle == gan, m.Nut[kq.DauChuDao].Handle);
        k.Dung("G8 thong tin khac dau xa nhat", CoChu(kq.CanhBao, "khác đầu xa nhất"));
        double mn = double.MaxValue; foreach (int h in kq.DauHoatDong) mn = Math.Min(mn, KN(kq, h).QDau / kq.Q1);
        k.So("G8 min q/q1 = 1", mn, 1, 1e-9);
        k.Dung("G8 dau xa la " + xa, NutH(m, xa) >= 0);
    }

    // ===================== G9 vòng nối 1 điểm (B.2.12) =====================
    static B VongMot(bool vongChet)
    {
        B b = new B();
        // vòng: m(0,0) — nửa 20 m qua (−7,5;0),(−7,5;5) — x(0,5); nửa 35 m qua (15;0),(15;5); DN100
        b.Ong(0, 0, 0, -7.5, 0, 100); b.Ong(0, -7.5, 0, -7.5, 5, 100); b.Ong(0, -7.5, 5, 0, 5, 100);
        b.Ong(0, 0, 0, 15, 0, 100); b.Ong(0, 15, 0, 15, 5, 100); b.Ong(0, 15, 5, 0, 5, 100);
        b.Chuoi(0, 0, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Ong(0, 0, 5, 0, 10, 100); b.Nguon(0, 10, 0);
        if (vongChet) { b.Ong(0, 0, 8, -2, 8, 50); b.Ong(0, -2, 8, -2, 7, 50); b.Ong(0, -2, 7, -4, 7, 50); b.Ong(0, -4, 7, -4, 9, 50); b.Ong(0, -4, 9, -2, 9, 50); b.Ong(0, -2, 9, -2, 8, 50); }
        return b;
    }

    static void G9(ThuKiem k)
    {
        DauVaoMang dv = Dv("1", 0.08, 1, 6, Kg(5.6)); dv.Q1 = 1.2;
        MangOng m; KetQuaMang kq = Tinh(VongMot(false), dv, out m);
        k.Dung("G9 khong loi", kq.Loi.Count == 0, Loi(kq));
        if (kq.Loi.Count > 0) return;
        k.Chu("G9 cach giai", kq.CachGiai, "b212");
        int nm = NutTai(m, 0, 0, 0), nx = NutTai(m, 0, 5, 0);
        double a35 = 35 / (100 * 5205.0), a5 = 5 / (100 * 5205.0), Q = kq.Qct;
        k.So("G9 P_x = P_m + a35.(Q/2)^2", PN(kq, nx), PN(kq, nm) + a35 * Q * Q / 4, 1e-12);
        k.So("G9 P nguon = P_x + a5.Q^2", kq.PNguon, PN(kq, nx) + a5 * Q * Q, 1e-12);
        double pxB212 = PN(kq, nx);
        // vòng chết ⇒ bỏ, cây
        DauVaoMang d2 = Dv("1", 0.08, 1, 6, Kg(5.6)); d2.Q1 = 1.2;
        B bc = new B();
        bc.Chuoi(0, 0, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        bc.Ong(0, 0, 0, 0, 10, 50); bc.Nguon(0, 10, 0);
        bc.Ong(0, 0, 5, -2, 5, 50); bc.Ong(0, -2, 5, -2, 4, 50); bc.Ong(0, -2, 4, -4, 4, 50); bc.Ong(0, -4, 4, -4, 6, 50); bc.Ong(0, -4, 6, -2, 6, 50); bc.Ong(0, -2, 6, -2, 5, 50);
        MangOng mc; KetQuaMang kc = Tinh(bc, d2, out mc);
        k.Dung("G9 vong chet: KhoiBo 1, cay", kc.Loi.Count == 0 && kc.KhoiBo.Count == 1 && kc.CachGiai == "cay", Loi(kc) + " khoibo=" + kc.KhoiBo.Count + " " + kc.CachGiai);
        if (kc.KhoiBo.Count == 1) k.Chua("G9 vong chet: ghi toạ độ nút, không số nội bộ", kc.KhoiBo[0], "(nút tại -2; 5 m)");
        // cùng mạng, giải mạng mọi trường hợp
        DauVaoMang d3 = Dv("1", 0.08, 1, 6, Kg(5.6)); d3.Q1 = 1.2; d3.LuonGiaiMang = true;
        MangOng m3; KetQuaMang k3 = Tinh(VongMot(false), d3, out m3);
        k.Dung("G9 LuonGiaiMang khong loi, giai_mang", k3.Loi.Count == 0 && k3.CachGiai == "giai_mang", Loi(k3) + " " + k3.CachGiai);
        if (k3.Loi.Count > 0) return;
        k.Dung("G9 P_x(giai mang) <= P_x(B212)", PN(k3, nx) <= pxB212 + 1e-12, ThuKiem.In(PN(k3, nx)) + " / " + ThuKiem.In(pxB212));
        double q20 = double.NaN, q35 = double.NaN;
        int c20 = NutTai(m3, -7.5, 0, 0), c35 = NutTai(m3, 15, 0, 0);
        foreach (KqDoan d in k3.Doan)
        {
            if (d.Doan < 0) continue;
            DoanMang dm = m3.Doan[d.Doan];
            if ((dm.Tu == nm && dm.Toi == c20) || (dm.Toi == nm && dm.Tu == c20)) q20 = d.Q;
            if ((dm.Tu == nm && dm.Toi == c35) || (dm.Toi == nm && dm.Tu == c35)) q35 = d.Q;
        }
        k.So("G9 Q20/Q35 = sqrt(a35/a20)", q20 / q35, Math.Sqrt(35.0 / 20.0), 1e-8);
    }

    // ===================== G9b nhiều tầng: mỗi tầng một vòng + 2 ống đứng =====================
    static B HaiTangVong(bool tang3)
    {
        B b = new B();
        b.Tang(1, "2", 3.6, 0);
        if (tang3) b.Tang(2, "3", 7.2, 0);
        int soTang = tang3 ? 3 : 2;
        for (int t = 0; t < soTang; t++) { b.Ong(t, 0, 0, 20, 0, 100); b.Ong(t, 20, 0, 20, 10, 100); b.Ong(t, 20, 10, 0, 10, 100); b.Ong(t, 0, 10, 0, 0, 100); }
        b.Chuoi(1, 10, 0, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 }, null);
        string[,] od = { { "OD1", "0", "0" }, { "OD2", "20", "10" } };
        for (int i = 0; i < 2; i++) for (int t = 0; t < 2; t++)
            { OngDungTho o = new OngDungTho(); o.Handle = od[i, 0] + "_" + t; o.Ten = od[i, 0]; o.Tang = t; o.X = double.Parse(od[i, 1]); o.Y = double.Parse(od[i, 2]); o.Dn = 100; b.dq.OngDung.Add(o); }
        if (tang3) for (int t = 1; t < 3; t++) { OngDungTho o = new OngDungTho(); o.Handle = "OD3_" + t; o.Ten = "OD3"; o.Tang = t; o.X = 0; o.Y = 10; o.Dn = 80; b.dq.OngDung.Add(o); }
        b.Nguon(10, 10, 0);
        return b;
    }

    static void G9b(ThuKiem k)
    {
        DauVaoMang dv = Dv("1", 0.08, 1, 6, Kg(5.6)); dv.Q1 = 1.2;
        MangOng m; KetQuaMang kq = Tinh(HaiTangVong(false), dv, out m);
        k.Dung("G9b khong loi", kq.Loi.Count == 0, Loi(kq));
        if (kq.Loi.Count > 0) return;
        k.Dung("G9b b212 (mục 4.3b), SoKhoiVong 1", kq.CachGiai == "b212" && kq.SoKhoiVong == 1, kq.CachGiai + " " + kq.SoKhoiVong);
        double qd = 0; foreach (KqDoan d in kq.Doan) if (d.Dung) qd += d.Q;
        k.So("G9b tong Q hai ong dung = Q_CT", qd, kq.Qct, 1e-9);
        // tay: chuỗi 3 đầu từ n = (10;0) tầng 2; hai nửa ít sức cản = qua OD1 và qua OD2, mỗi nửa 10 + 10 + 3,6 + 10 = 33,6 m DN100;
        // x = nguồn (10;10) tầng 1: P_x = P_n + max(A_1, A_2)·Q²/4 + (z_n − z_x)/100, z_n − z_x = 3,6 m
        double[] r = Nhanh(Kg(5.6), Math.Pow(1.2 / Kg(5.6), 2), new double[,] { { 3, 3.65 }, { 3, 3.65 }, { 1.5, 16.5 } });
        double A = 33.6 / (100 * 5205.0);
        k.So("G9b Q_CT tay", kq.Qct, r[1], 1e-9);
        k.So("G9b P_x = P_n + max(A1,A2).Q^2/4 + dz (tay)", kq.PNguon, r[0] + A * r[1] * r[1] / 4 + 3.6 / 100, 1e-9);
        int nd = 0, nv1 = 0, nv2 = 0;
        foreach (KqDoan d in kq.Doan)
        {
            if (!d.Dung) continue;
            nd++; if (d.DuongVong == 1) nv1++; if (d.DuongVong == 2) nv2++;
            k.So("G9b ong dung Q = Q_CT/2", d.Q, r[1] / 2, 1e-9);
        }
        k.Dung("G9b hai ong dung, moi nua mot ong (KhoiVong 1)", nd == 2 && nv1 == 1 && nv2 == 1 && kq.NutKhoi.Count == 1 && kq.NutKhoi[0][3] == 1, nd + " " + nv1 + " " + nv2);
        DauVaoMang dg = Dv("1", 0.08, 1, 6, Kg(5.6)); dg.Q1 = 1.2; dg.LuonGiaiMang = true;
        MangOng mg; KetQuaMang kg = Tinh(HaiTangVong(false), dg, out mg);
        k.Dung("G9b LuonGiaiMang: giai_mang khong loi", kg.Loi.Count == 0 && kg.CachGiai == "giai_mang", Loi(kg) + " " + kg.CachGiai);
        DauVaoMang d3 = Dv("1", 0.08, 1, 6, Kg(5.6)); d3.Q1 = 1.2;
        MangOng m3; KetQuaMang k3 = Tinh(HaiTangVong(true), d3, out m3);
        k.Dung("G9b + vong tang 3 (1 ong dung): KhoiBo 1", k3.Loi.Count == 0 && k3.KhoiBo.Count == 1, Loi(k3) + " khoibo=" + k3.KhoiBo.Count);
    }

    // ===================== G9c lược trên vòng (cung) =====================
    // vòng DN100 30 × 10 (chu vi 80 m); 3 hàng 4 đầu rẽ tại (5;0), (15;0), (25;0) đi −y; nguồn trên vòng tại (20;10)
    static B Luoc(bool tu, double xTu, double yTu)
    {
        B b = new B();
        b.Ong(0, 0, 0, 30, 0, 100); b.Ong(0, 30, 0, 30, 10, 100); b.Ong(0, 30, 10, 0, 10, 100); b.Ong(0, 0, 10, 0, 0, 100);
        foreach (double x in new double[] { 5, 15, 25 }) b.Chuoi(0, x, 0, 0, -1, new double[] { 1.5, 3, 3, 3 }, new int[] { 32, 32, 25, 25 }, null);
        b.Nguon(20, 10, 0);
        if (tu) { HongTho h = new HongTho(); h.Handle = "TU1"; h.X = xTu; h.Y = yTu; b.dq.Hong.Add(h); }
        return b;
    }

    // tay: cung cụt từ đầu xa tới n (3 hàng giống nhau), trả {P_n, Q}
    static double[] CungTay(double K, double q1)
    {
        double p1 = Math.Pow(q1 / K, 2);
        double[] r = Nhanh(K, p1, new double[,] { { 3, 3.65 }, { 3, 3.65 }, { 3, 16.5 }, { 1.5, 16.5 } });
        double B = r[1] * r[1] / r[0], a10 = 10 / (100 * 5205.0);
        double P = r[0], Q = r[1];
        for (int i = 0; i < 2; i++) { P += a10 * Q * Q; Q += Math.Sqrt(B * P); }
        return new double[] { P, Q };
    }

    static void G9c(ThuKiem k)
    {
        DauVaoMang dv = Dv("1", 0.08, 1, 6, Kg(5.6)); dv.Q1 = 1.2;
        MangOng m; KetQuaMang kq = Tinh(Luoc(false, 0, 0), dv, out m);
        k.Dung("G9c khong loi", kq.Loi.Count == 0, Loi(kq));
        if (kq.Loi.Count > 0) return;
        k.Chu("G9c cach giai", kq.CachGiai, "b212");
        double[] c = CungTay(Kg(5.6), 1.2);
        k.So("G9c Q_CT tinh tay (cong don tren cung)", kq.Qct, c[1], 1e-9);
        int nb = NutTai(m, 25, 0, 0);
        k.Dung("G9c n = (25;0) (PB lon hon)", kq.NutM == nb, "NutM " + kq.NutM);
        double a55 = 55 / (100 * 5205.0);
        k.So("G9c P nguon = P_n + a55.(Q/2)^2", kq.PNguon, c[0] + a55 * c[1] * c[1] / 4, 1e-9);
        bool co2 = false; foreach (KqDoan d in kq.Doan) if (d.Nhan != null && d.Nhan.EndsWith("/2")) co2 = true;
        k.Dung("G9c co dong cung '/2' (nua 2 di nguoc qua cung)", co2);
    }

    // ===================== G9d tủ trên vòng =====================
    static void G9d(ThuKiem k)
    {
        DauVaoMang dv = Dv("1", 0.08, 1, 6, Kg(5.6)); dv.Q1 = 1.2;
        HongTl h = new HongTl(); h.SoTia = 1; h.QTia = 2.6; h.PLang = 0.6; h.LVoiThuc = 20; h.Kp = 0.012; h.Dn = 50; dv.Hong = h;
        MangOng m; KetQuaMang kq = Tinh(Luoc(true, 30.5, 5), dv, out m);
        k.Dung("G9d khong loi", kq.Loi.Count == 0, Loi(kq));
        if (kq.Loi.Count > 0) return;
        k.Chu("G9d cach giai", kq.CachGiai, "b212");
        double[] c = CungTay(Kg(5.6), 1.2);
        double Q = c[1], qvt = 2.6, kt = 5205.0;
        double pvt = 0.6 + 0.012 * 2.6 * 2.6 * 20 / 100;
        double ph = pvt + 1.7 / (100 * 135) * qvt * qvt + 1.2 / 100;     // nhánh 0,5 m + 1,2 m đứng, van cao 1,2 m
        int nb = NutTai(m, 25, 0, 0), na = NutTai(m, 5, 0, 0);
        double mong;
        if (kq.NutM == nb)
        {   // nửa 1: b → (30;0) → j(30;5) [10 m] → (30;10) → x [15 m]; nửa 2: 55 m
            double pj = Math.Max(c[0] + 10 / (100 * kt) * Q * Q / 4, ph);
            double p1 = pj + 15 / (100 * kt) * Math.Pow(Q / 2 + qvt, 2), p2 = c[0] + 55 / (100 * kt) * Q * Q / 4;
            mong = Math.Max(p1, p2);
        }
        else
        {   // n = a: nửa 1 35 m; nửa 2: a → … → j [30 m] → x [15 m]
            double pj = Math.Max(c[0] + 30 / (100 * kt) * Q * Q / 4, ph);
            double p2 = pj + 15 / (100 * kt) * Math.Pow(Q / 2 + qvt, 2), p1 = c[0] + 35 / (100 * kt) * Q * Q / 4;
            mong = Math.Max(p1, p2);
        }
        k.Dung("G9d n la a hoac b", kq.NutM == na || kq.NutM == nb);
        k.So("G9d P nguon (max tai j tren nua chua j, sau j Q/2 + QVT)", kq.PNguon, mong, 1e-9);
        k.So("G9d QNguon = Q_CT + QVT", kq.QNguon, Q + qvt, 1e-9);
        // so áp tại nút rẽ j: P_sprinkler(j) (nửa chứa j, ½ Q) và P_họng(j) tính tay, thuyết minh in cả hai số + max (REVIEW 2a việc 4)
        double pjSp = c[0] + (kq.NutM == nb ? 10 : 30) / (100 * kt) * Q * Q / 4;
        TrinhBayTl.DienSo(kq, m, dv, null);
        BuocTinh sr = Buoc(kq, "So áp tại nút rẽ");
        k.Chua("G9d thuyết minh: P_sprinkler(j) số tay", sr == null ? "" : sr.ThaySo, "P_sprinkler(j) = " + SoVn.Viet(pjSp, 5));
        k.Chua("G9d thuyết minh: P_họng(j) = P_VT + … = số tay", sr == null ? "" : sr.ThaySo, "P_họng(j) = P_VT + Σ ΔP(c*→j) ± Δz = " + SoVn.Viet(pvt, 5));
        k.Chua("G9d thuyết minh: P_họng(j) kết quả", sr == null ? "" : sr.ThaySo, " = " + SoVn.Viet(ph, 5));
        k.Chua("G9d thuyết minh: P(j) = max(…; …) = …", sr == null ? "" : sr.KetQua, "P(j) = max(" + SoVn.Viet(pjSp, 5) + "; " + SoVn.Viet(ph, 5) + ") = " + SoVn.Viet(Math.Max(pjSp, ph), 5));
        k.So("G9d P_sprinkler(j) = số tay", kq.PSpNutRe, pjSp, 1e-9);
        k.So("G9d P_họng(j) = số tay", kq.PHongNutRe, ph, 1e-9);
        k.So("G9d max(…) = P(j) trong giải", Math.Max(kq.PSpNutRe, kq.PHongNutRe), PN(kq, kq.NutRe), 1e-9);
        // giải mạng: PVT thắng ⇒ mọi áp nút dời đều, q_i giữ
        DauVaoMang d2 = Dv("1", 0.08, 1, 6, Kg(5.6)); d2.Q1 = 1.2; d2.LuonGiaiMang = true;
        HongTl h2 = new HongTl(); h2.SoTia = 1; h2.QTia = 2.6; h2.PLang = 0.6; h2.LVoiThuc = 20; h2.Kp = 0.012; h2.Dn = 50; d2.Hong = h2;
        MangOng m2; KetQuaMang k2 = Tinh(Luoc(true, 30.5, 5), d2, out m2);
        k.Dung("G9d giai mang khong loi, hong thang", k2.Loi.Count == 0 && k2.HongThang, Loi(k2));
        if (k2.Loi.Count > 0) return;
        double lech = double.NaN, mx = 0;
        foreach (int d in k2.DauHoatDong)
        {
            KqNut kn = KN(k2, d);
            double v = kn.P - Math.Pow(kn.QDau / Kg(5.6), 2);
            if (double.IsNaN(lech)) lech = v; else mx = Math.Max(mx, Math.Abs(v - lech));
        }
        k.Dung("G9d giai mang: moi dau doi cung mot luong > 0", lech > 0 && mx <= 1e-12, "lech " + ThuKiem.In(lech) + " sai " + ThuKiem.In(mx));
        k.So("G9d giai mang: P tai van = PVT", PN(k2, k2.TuHong), pvt, 1e-9);
        TrinhBayTl.DienSo(k2, m2, d2, null);
        BuocTinh s2 = Buoc(k2, "So áp tại nút rẽ");
        k.Chua("G9d giai mang: thuyết minh P_họng(j) = PVT", s2 == null ? "" : s2.ThaySo, "P_họng(j) = P_VT + Σ ΔP(c*→j) ± Δz = " + SoVn.Viet(pvt, 5));
        k.So("G9d giai mang: P_họng(j) = PVT (j = c*)", k2.PHongNutRe, pvt, 1e-12);
        k.Dung("G9d giai mang: họng thắng ⇒ P_họng(j) > P_sprinkler(j)", k2.PHongNutRe > k2.PSpNutRe, ThuKiem.In(k2.PSpNutRe));
        k.So("G9d giai mang: max(…) = P(j) trong giải", Math.Max(k2.PSpNutRe, k2.PHongNutRe), PN(k2, k2.NutRe), 1e-9);
    }

    // ===================== G9e Hình B.1 C (hàng nối cả hai nhánh vòng) =====================
    static B HinhC(bool cat)
    {
        B b = new B();
        b.Ong(0, 0, 0, 30, 0, 100); b.Ong(0, 30, 0, 30, 12, 100); b.Ong(0, 30, 12, 0, 12, 100); b.Ong(0, 0, 12, 0, 0, 100);
        foreach (double x in new double[] { 7.5, 15, 22.5 })
        {
            b.Chuoi(0, x, 0, 0, 1, new double[] { 2.4, 2.4, 2.4, 2.4 }, new int[] { 32, 32, 32, 32 }, null);
            if (!cat) b.Ong(0, x, 9.6, x, 12, 32);
        }
        b.Nguon(0, 6, 0);
        return b;
    }

    static void G9e(ThuKiem k)
    {
        DauVaoMang dv = Dv("1", 0.08, 1, 6, Kg(5.6)); dv.Q1 = 1.2;
        MangOng m; KetQuaMang kq = Tinh(HinhC(false), dv, out m);
        k.Dung("G9e Hinh B.1 C khong loi, b212 (mục 4.3b)", kq.Loi.Count == 0 && kq.CachGiai == "b212", Loi(kq) + " " + kq.CachGiai);
        if (kq.Loi.Count == 0)
        {
            k.Dung("G9e mot khoi nhieu vong, hang tinh cut (kiem cheo dac tinh dong <= 1e-9)", kq.NutKhoi.Count == 1 && kq.NutKhoi[0][3] == 1 && kq.SaiSoKiemCheo <= 1e-9,
                kq.NutKhoi.Count + " " + ThuKiem.In(kq.SaiSoKiemCheo));
            int nua = 0; foreach (KqDoan d in kq.Doan) if (d.DuongVong > 0) nua++;
            k.Dung("G9e co dong hai nua", nua >= 2, nua.ToString());
        }
        DauVaoMang d2 = Dv("1", 0.08, 1, 6, Kg(5.6)); d2.Q1 = 1.2;
        MangOng m2; KetQuaMang k2 = Tinh(HinhC(true), d2, out m2);
        k.Dung("G9e cat moi hang: khong loi", k2.Loi.Count == 0, Loi(k2));
        if (kq.Loi.Count == 0 && k2.Loi.Count == 0)
            k.Dung("G9e P nguon(C) <= P nguon(cat, thien an toan)", kq.PNguon <= k2.PNguon + 1e-12, ThuKiem.In(kq.PNguon) + " / " + ThuKiem.In(k2.PNguon));
        // vùng hai phía điểm cấp vòng
        B b3 = new B();
        b3.Ong(0, 0, 0, 30, 0, 100); b3.Ong(0, 30, 0, 30, 10, 100); b3.Ong(0, 30, 10, 0, 10, 100); b3.Ong(0, 0, 10, 0, 0, 100);
        b3.Chuoi(0, 7.5, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b3.Chuoi(0, 22.5, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b3.Nguon(15, 0, 0);
        DauVaoMang d3 = Dv("1", 0.08, 1, 6, Kg(5.6)); d3.Q1 = 1.2;
        MangOng m3; KetQuaMang k3 = Tinh(b3, d3, out m3);
        k.Dung("G9e vung hai phia diem cap: b212, khong loi", k3.Loi.Count == 0 && k3.CachGiai == "b212", Loi(k3) + " " + k3.CachGiai);
        if (k3.Loi.Count > 0) return;
        int nx3 = NutTai(m3, 15, 0, 0);
        k.Dung("G9e hai phia: n = x = nguon, khong hai nua", k3.NutM == nx3 && k3.NutS == nx3 && k3.NutKhoi.Count == 1 && k3.NutKhoi[0][3] == 2, "n=" + k3.NutM + " x=" + k3.NutS);
        // tay: cụt hai phía từ x, mỗi phía 7,5 m DN100 + chuỗi 2 đầu (3 + 1,5 m DN25), đối xứng ⇒ đầu xa mỗi phía q1
        double[] r3 = Nhanh(Kg(5.6), Math.Pow(1.2 / Kg(5.6), 2), new double[,] { { 3, 3.65 }, { 1.5, 3.65 } });
        k.So("G9e hai phia: Q_CT = 2.Q nhanh (tay)", k3.Qct, 2 * r3[1], 1e-9);
        k.So("G9e hai phia: P nguon = P_r + a7,5.Q_nhanh^2 (tay)", k3.PNguon, r3[0] + 7.5 / (100 * 5205.0) * r3[1] * r3[1], 1e-9);
    }

    // ===================== G9f vòng vẽ ≡ vong TS =====================
    static void G9f(ThuKiem k)
    {
        TsSoLieu s = CaMau.Mau(); s.Vong = null; s.Hong = null;
        DauVaoMang dv = Dv("3", 0.24, 60, 120, 0);
        B b = TuTs(s, 0, 0, dv, null);
        double xn = b.dq.Nguon[0];
        // n = (xn;0), x = (xn+100;0); nửa 1: 85 + 44,3 + 34 qua p1, p2 (dưới), nửa 2: 100 m thẳng; x → nguồn mới 4 m
        double a = 9171.49 / 111.4, hh = Math.Sqrt(85 * 85 - a * a);
        b.Ong(0, xn, 0, xn + a, -hh - 30, 125).Y2 = -hh - 30;
        b.dq.Doan.RemoveAt(b.dq.Doan.Count - 1);
        double yb = -hh;   // p1 = (xn + a; −h), p2 = (xn + a + 44,3; −h)
        b.Ong(0, xn, 0, xn + a, yb, 125); b.Ong(0, xn + a, yb, xn + a + 44.3, yb, 125); b.Ong(0, xn + a + 44.3, yb, xn + 100, 0, 125);
        b.Ong(0, xn, 0, xn + 100, 0, 125); b.Ong(0, xn + 100, 0, xn + 104, 0, 125);
        b.Nguon(xn + 104, 0, 0);
        dv.DaGiac = null;
        MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
        k.Dung("G9f khong loi, b212", kq.Loi.Count == 0 && kq.CachGiai == "b212", Loi(kq) + " " + kq.CachGiai);
        if (kq.Loi.Count > 0) return;
        double Q = kq.Qct;
        double mong = 0.444462;  // Pvung (G1) — tính lại theo số GGA:
        mong = PN(kq, kq.NutM) + 163.3 / (100 * 16940.0) * Q * Q / 4 + 4 / (100 * 16940.0) * Q * Q;
        k.So("G9f P nguon = Pvung + a163,3.(Q/2)^2 + a4.Q^2", kq.PNguon, mong, 1e-9);
        try
        {
            TsSoLieu t = CaMau.Mau(); t.Hong = null;
            TsKetQua ts = LoiTs.TinhThuyLuc(t);
            k.So("G9f P nguon = PJ LoiTs (MAU khong hong)", kq.PNguon, ts.PJ, 1e-6);
        }
        catch (Exception ex) { Console.WriteLine("      (G9f: LoiTs chua dung duoc: " + ex.GetType().Name + ")"); }
    }

    // ===================== G9g vùng tách ở khớp v trên hai vòng đơn (đoạn tương đương nằm dưới E) =====================
    // nguồn (0;5) —5 m DN100— v(0;0). Vòng A DN50: v → (−8;0) → (−8;−6) → (−1;−6) → v, e_A = (−8;−6), chuỗi 2 đầu đi −y.
    // Vòng B DN40: v → (12;0) → (12;−4) → (1;−4) → v, e_B = (12;−4), chuỗi 3 đầu đi −y. E = v.
    static void G9g(ThuKiem k)
    {
        B b = new B();
        b.Ong(0, 0, 5, 0, 0, 100);
        b.Ong(0, 0, 0, -8, 0, 50); b.Ong(0, -8, 0, -8, -6, 50); b.Ong(0, -8, -6, -1, -6, 50); b.Ong(0, -1, -6, 0, 0, 50);
        b.Ong(0, 0, 0, 12, 0, 40); b.Ong(0, 12, 0, 12, -4, 40); b.Ong(0, 12, -4, 1, -4, 40); b.Ong(0, 1, -4, 0, 0, 40);
        b.Chuoi(0, -8, -6, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Chuoi(0, 12, -4, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 25, 25, 25 }, null);
        b.Nguon(0, 5, 0);
        DauVaoMang dv = Dv("1", 0.08, 1, 6, Kg(5.6)); dv.Q1 = 1.2;
        MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
        k.Dung("G9g khong loi, b212", kq.Loi.Count == 0 && kq.CachGiai == "b212", Loi(kq) + " " + kq.CachGiai);
        if (kq.Loi.Count > 0) return;
        int v = NutTai(m, 0, 0, 0);
        k.Dung("G9g E = v, 2 khoi vong don", kq.NutE == v && kq.NutKhoi.Count == 2 && kq.NutKhoi[0][3] == 0 && kq.NutKhoi[1][3] == 0, "E=" + kq.NutE + " khoi=" + kq.NutKhoi.Count);
        // tay: mỗi vòng ⇒ đoạn tương đương a_tđ = max(A_1, A_2)/4; A = Σ L/(100·K_T) nửa dài hơn (cùng DN)
        double K = Kg(5.6), p1 = Math.Pow(1.2 / K, 2);
        double aA = Math.Max(8 + 6, 7 + Math.Sqrt(37)) / (100 * 135.0) / 4, aB = Math.Max(12 + 4, 11 + Math.Sqrt(17)) / (100 * 34.5) / 4;
        double[,] cA = { { 3, 3.65 }, { 1.5, 3.65 } }, cB = { { 3, 3.65 }, { 3, 3.65 }, { 1.5, 3.65 } };
        Func<double, double[,], double, double[]> nhanh = delegate(double p, double[,] c, double a)
        {
            double[] r = Nhanh(K, p, c); return new double[] { r[0] + a * r[1] * r[1], r[1] };
        };
        double[] fa = nhanh(p1, cA, aA), fb = nhanh(p1, cB, aB);
        double pv = Math.Max(fa[0], fb[0]);
        // nhánh không quyết định: chia đôi áp đầu xa tới khi P_v nhánh = P_v
        double[,] cK = fa[0] < fb[0] ? cA : cB; double aK = fa[0] < fb[0] ? aA : aB;
        double lo = p1, hi = 4 * pv;
        for (int i = 0; i < 300; i++) { double mid = (lo + hi) / 2; if (nhanh(mid, cK, aK)[0] < pv) lo = mid; else hi = mid; }
        double qk = nhanh((lo + hi) / 2, cK, aK)[1];
        double qA = fa[0] < fb[0] ? qk : fa[1], qB = fa[0] < fb[0] ? fb[1] : qk, qct = qA + qB;
        k.So("G9g Q_CT (tay)", kq.Qct, qct, 1e-9);
        k.So("G9g P_v = P_E (tay)", PN(kq, v), pv, 1e-9);
        k.So("G9g P nguon = P_v + a5.Q^2 (tay)", kq.PNguon, pv + 5 / (100 * 5205.0) * qct * qct, 1e-9);
        // mỗi khối: hai nửa Q_tđ/2; P cuối nửa tại v; max(P_x,1; P_x,2) = P_x GGA; tổng Q vào v từ hai khối = Q_CT
        double qVao = 0;
        for (int i = 0; i < 2; i++)
        {
            double qkhoi = kq.NutKhoi[i][0] == NutTai(m, -8, -6, 0) ? qA : qB;
            double pmax = double.NegativeInfinity; int cuoi = 0; bool qDung = true;
            foreach (KqDoan d in kq.Doan)
            {
                if (d.KhoiVong != i + 1) continue;
                if (Math.Abs(d.Q - qkhoi / 2) > 1e-9) qDung = false;
                DoanMang dm = m.Doan[d.Doan];
                if (dm.Tu == v || dm.Toi == v) { pmax = Math.Max(pmax, d.PCuoi); cuoi++; qVao += d.Q; }
            }
            k.Dung("G9g khoi " + (i + 1) + ": moi nua Q_td/2, 2 dong toi v", qDung && cuoi == 2, cuoi.ToString());
            k.SoTuyetDoi("G9g khoi " + (i + 1) + ": max(P_x,1; P_x,2) = P_x GGA", pmax, PN(kq, v), 1e-9);
        }
        k.So("G9g can bang nut v: Q hai khoi = Q_CT", qVao, kq.Qct, 1e-9);
        k.Dung("G9g kiem cheo dac tinh dong <= 1e-9", kq.SaiSoKiemCheo <= 1e-9, ThuKiem.In(kq.SaiSoKiemCheo));
        bool duNhan = true; foreach (KqDoan d in kq.Doan) if (string.IsNullOrEmpty(d.Nhan)) duNhan = false;
        k.Dung("G9g moi dong DOAN co nhan", duNhan);
        TrinhBayTl.DienSo(kq, m, dv, null);
        k.Dung("G9g thuyet minh moi khoi mot dong", Buoc(kq, "Khối vòng 1") != null && Buoc(kq, "Khối vòng 2") != null);
    }

    // ===================== G9h: review cuối đợt C (C4-1 … C4-7) — tủ họng với khối vòng dưới E, nhánh > 16 tổ hợp, lần 2, PA, cảnh báo, ApHong, KQ.json =====================
    static HongTl HongRv(double pLang) { HongTl h = new HongTl(); h.SoTia = 1; h.QTia = 2.6; h.PLang = pLang; h.LVoiThuc = 20; h.Kp = 0.012; h.Dn = 50; return h; }
    static void TuRv(B b, double x, double y) { HongTho t = new HongTho(); t.Handle = "TU1"; t.X = x; t.Y = y; b.dq.Hong.Add(t); }
    static DauVaoMang DvRv(HongTl h, bool luonGiaiMang) { DauVaoMang dv = Dv("1", 0.08, 1, 6, Kg(5.6)); dv.Q1 = 1.2; dv.Hong = h; dv.LuonGiaiMang = luonGiaiMang; return dv; }
    // hai vòng dưới khớp v(0;0): vòng A DN50 (hai hàng tại (−10;−6), (−4;−6)), vòng B DN40 như G9g; nguồn (0;5) DN100
    static B HaiVongRv(double xTu, double yTu)
    {
        B b = new B();
        b.Ong(0, 0, 5, 0, 0, 100);
        b.Ong(0, 0, 0, -12, 0, 50); b.Ong(0, -12, 0, -12, -6, 50); b.Ong(0, -12, -6, -1, -6, 50); b.Ong(0, -1, -6, 0, 0, 50);
        b.Chuoi(0, -10, -6, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Chuoi(0, -4, -6, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Ong(0, 0, 0, 12, 0, 40); b.Ong(0, 12, 0, 12, -4, 40); b.Ong(0, 12, -4, 1, -4, 40); b.Ong(0, 1, -4, 0, 0, 40);
        b.Chuoi(0, 12, -4, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 25, 25, 25 }, null);
        b.Nguon(0, 5, 0);
        if (!double.IsNaN(xTu)) TuRv(b, xTu, yTu);
        return b;
    }
    // v(0;0) → nhánh cây 2 đầu + cầu DN65 xuống w(0;−3) → vòng DN50 dưới w (x = w ≠ E = v)
    static B VongSauRv(double xTu, double yTu)
    {
        B b = new B();
        b.Ong(0, 0, 5, 0, 0, 100);
        b.Chuoi(0, 0, 0, -1, 0, new double[] { 3, 3 }, new int[] { 32, 25 }, null);
        b.Ong(0, 0, 0, 0, -3, 65);
        b.Ong(0, 0, -3, 8, -3, 50); b.Ong(0, 8, -3, 8, -9, 50); b.Ong(0, 8, -9, -4, -9, 50); b.Ong(0, -4, -9, -4, -3, 50); b.Ong(0, -4, -3, 0, -3, 50);
        b.Chuoi(0, 6, -9, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Chuoi(0, 1, -9, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Nguon(0, 5, 0);
        TuRv(b, xTu, yTu);
        return b;
    }
    // vòng đơn DN50 30 × 10, 4 đầu NẰM TRÊN cạnh dưới (x = 6, 9, 12, 15), nguồn (25;13) qua DN100 3 m
    static B VongDauRv(double xTu, double yTu)
    {
        B b = new B();
        b.Ong(0, 0, 0, 30, 0, 50); b.Ong(0, 30, 0, 30, 10, 50); b.Ong(0, 30, 10, 0, 10, 50); b.Ong(0, 0, 10, 0, 0, 50);
        foreach (double x in new double[] { 6, 9, 12, 15 }) b.Dau(0, x, 0);
        b.Ong(0, 25, 10, 25, 13, 100); b.Nguon(25, 13, 0);
        TuRv(b, xTu, yTu);
        return b;
    }
    // ống góp y = 0 DN100, soVong vòng treo dưới, mỗi vòng 2 hàng bất đối xứng
    static B NhieuVongRv(int soVong)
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
            b.Chuoi(0, xi - 2, -8, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
            b.Chuoi(0, xi + 2 + 0.5 * lech[i], -8, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 }, null);
        }
        b.Nguon(0, 5, 0);
        return b;
    }
    // lưới 2 vòng DN100 20 × 10, ống giữa x = 10 DN32 có 4 đầu NẰM TRÊN ống (y = 2, 4, 6, 8), nguồn (0;5) trên cạnh trái
    static B LuoiGiuaRv()
    {
        B b = new B();
        b.Ong(0, 0, 0, 0, 10, 100); b.Ong(0, 0, 0, 20, 0, 100); b.Ong(0, 0, 10, 20, 10, 100); b.Ong(0, 20, 0, 20, 10, 100);
        b.Ong(0, 10, 0, 10, 10, 32);
        foreach (double y in new double[] { 2, 4, 6, 8 }) b.Dau(0, 10, y);
        b.Nguon(0, 5, 0);
        return b;
    }
    static List<double[]> HopLoc(MangOng m, double x0c, double x1c)
    {
        double x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9;
        foreach (NutMang n in m.Nut)
            if (n.Loai == LoaiNut.DauPhun && n.X >= x0c && n.X <= x1c) { x0 = Math.Min(x0, n.X); y0 = Math.Min(y0, n.Y); x1 = Math.Max(x1, n.X); y1 = Math.Max(y1, n.Y); }
        return new List<double[]> { new double[] { x0 - 0.5, y0 - 0.5 }, new double[] { x1 + 0.5, y0 - 0.5 }, new double[] { x1 + 0.5, y1 + 0.5 }, new double[] { x0 - 0.5, y1 + 0.5 } };
    }
    // Q dòng "½ Q, nửa vòng" của đoạn (x1;y1)–(x2;y2) = Q_tđ/2
    static double QNua(KetQuaMang kq, MangOng m, double x1, double y1, double x2, double y2)
    {
        int u = NutTai(m, x1, y1, 0), v = NutTai(m, x2, y2, 0);
        foreach (KqDoan d in kq.Doan)
            if (d.DuongVong > 0 && d.Doan >= 0 && ((m.Doan[d.Doan].Tu == u && m.Doan[d.Doan].Toi == v) || (m.Doan[d.Doan].Tu == v && m.Doan[d.Doan].Toi == u))) return d.Q;
        return double.NaN;
    }
    // đoạn tủ → ống: a·QVT² + (z_tủ − z_nút ống)/100 (van tủ cao hơn tim ống)
    static double DpTu(MangOng m, string h, double qvt)
    {
        int c = NutH(m, h);
        foreach (DoanMang d in m.Doan) if (d.Tu == c || d.Toi == c) return d.L / (100 * KtKN(d.Dn)) * qvt * qvt + (m.Nut[c].Z - m.Nut[d.Khac(c)].Z) / 100;
        return double.NaN;
    }
    // Bo.Mang (đã tỉa, tìm khối) của vùng kq0.DauHoatDong bằng phản chiếu
    const BindingFlags PC = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
    static object MangPc(MangOng m, DauVaoMang dv, out KetQuaMang kq0)
    {
        Type tBo = typeof(GiaiMang).GetNestedType("Bo", BindingFlags.NonPublic);
        object bo = Activator.CreateInstance(tBo, new object[] { m, dv });
        kq0 = (KetQuaMang)tBo.GetMethod("Chay", PC).Invoke(bo, null);
        if (kq0.Loi.Count > 0) return null;
        object am = Activator.CreateInstance(tBo.GetNestedType("Mang", BindingFlags.NonPublic), new object[] { bo, new List<int>(kq0.DauHoatDong) });
        am.GetType().GetMethod("TiaVaKhoi", PC).Invoke(am, null);
        return am;
    }
    static KetQuaMang SaoPc(KetQuaMang kq) { return (KetQuaMang)typeof(GiaiMang).GetNestedType("Bo", BindingFlags.NonPublic).GetMethod("Sao", PC).Invoke(null, new object[] { kq }); }
    // vét cạn mọi tổ hợp ứng viên n (Bo.Mang.GiaiCay), trả PB lớn nhất, Qbom lớn nhất
    static double VetCanPB(MangOng m, DauVaoMang dv, out int soToHop, out double qMax)
    {
        soToHop = 0; qMax = 0;
        KetQuaMang kq0; object am = MangPc(m, dv, out kq0);
        if (am == null) return double.NaN;
        Type t = am.GetType();
        t.GetMethod("PhanDang", PC).Invoke(am, null); t.GetMethod("QuyKhoi", PC).Invoke(am, null);
        int[] so = (int[])t.GetMethod("SoUngVien", PC).Invoke(am, null); int tong = 1; foreach (int s in so) tong *= s;
        double mx = double.NegativeInfinity;
        for (int stt = 0; stt < tong; stt++)
        {
            int[] chon = new int[so.Length];
            for (int i = 0, d = stt; i < so.Length; d /= so[i], i++) chon[i] = d % so[i];
            KetQuaMang r = (KetQuaMang)t.GetMethod("GiaiCay", PC).Invoke(am, new object[] { SaoPc(kq0), kq0.DauChuDao, chon });
            if (r.Loi.Count > 0) return double.NaN;
            mx = Math.Max(mx, r.PB); qMax = Math.Max(qMax, r.Qbom); soToHop++;
        }
        return mx;
    }
    // giải mạng cùng vùng, kể cả khi mạng là cây thuần (LuonGiaiMang không đổi dạng "cay")
    static KetQuaMang ToanMang(MangOng m, DauVaoMang dv)
    {
        KetQuaMang kq0; object am = MangPc(m, dv, out kq0);
        return am == null ? kq0 : (KetQuaMang)am.GetType().GetMethod("GiaiToanMang", PC).Invoke(am, new object[] { SaoPc(kq0), kq0.DauChuDao });
    }

    static void G9h(ThuKiem k)
    {
        // --- C4-1, C4-2, C4-6: tủ rẽ dưới E tính tay. Ống từ nút rẽ về nguồn mang Q_sp + QVT, qua vòng chia đôi, nửa chứa nút rẽ từ đó về x mang Q/2 + QVT;
        // họng quyết định (PLang 0,6) ⇒ mọi áp dời đều, q_i giữ; không quyết định (PLang 0,05) ⇒ P_x theo sprinkler có QVT
        double K = Kg(5.6), p1 = Math.Pow(1.2 / K, 2), qvt = 2.6, a50 = 1 / (100 * 135.0), a100 = 1 / (100 * 5205.0), a25 = 1 / (100 * 3.65);
        foreach (double pLang in new double[] { 0.6, 0.05 })
        {
            string pl = ", PLang " + SoVn.VietGon(pLang, 2);
            double pvt = pLang + 0.012 * 2.6 * 2.6 * 20 / 100;
            // R1: bốn đầu trên cạnh vòng DN50 (x = 6, 9, 12, 15), tủ rẽ cung tại (10,5;0), nguồn qua x = (25;10). n = (15;0): nửa trái 50 m; n = (6;0): nửa trái 41 m
            MangOng m; KetQuaMang kq = Tinh(VongDauRv(10.5, -0.5), DvRv(HongRv(pLang), false), out m);
            k.Dung("G9h R1" + pl + ": khong loi, b212, nut re that tren cung", kq.Loi.Count == 0 && kq.CachGiai == "b212" && kq.NutRe == NutTai(m, 10.5, 0, 0), Loi(kq));
            if (kq.Loi.Count == 0)
            {
                double p = p1, q = 1.2;
                p += 3 * a50 * q * q; q += K * Math.Sqrt(p);
                p += 1.5 * a50 * q * q; double pj = p; q += qvt;                 // (10,5;0): từ đây ống mang thêm QVT
                p += 1.5 * a50 * q * q; q += K * Math.Sqrt(p);
                p += 3 * a50 * q * q; q += K * Math.Sqrt(p);
                double ph = pvt + DpTu(m, "TU1", qvt), px = p + 50 * a50 * q * q / 4;
                k.So("G9h R1" + pl + ": P nguon tay", kq.PNguon, px + Math.Max(0, ph - pj) + 3 * a100 * q * q, 1e-9);
                k.So("G9h R1" + pl + ": Q nguon = Q_CT + QVT tay", kq.QNguon, q, 1e-9);
                k.So("G9h R1" + pl + ": P_sprinkler(j) tay", kq.PSpNutRe, pj, 1e-9);
                k.So("G9h R1" + pl + ": P_họng(j) tay", kq.PHongNutRe, ph, 1e-9);
                k.SoTuyetDoi("G9h R1" + pl + ": áp dời đều", kq.DoiAp, Math.Max(0, ph - pj), 1e-9);
                k.SoTuyetDoi("G9h R1" + pl + ": ApHong tay (C4-6)", kq.ApHong, pvt + Math.Max(0, pj - ph), 1e-9);
            }
            // tủ trên nửa vòng: R2 (30;5), cách x 10 m; R3 (28;10), cách x 3 m (n = (15;0): nửa kia 50 m nặng hơn)
            foreach (double[] t in new double[][] { new double[] { 30.5, 5, 30, 5, 10 }, new double[] { 28, 10.5, 28, 10, 3 } })
            {
                string ten = "G9h tu tren nua vong (" + SoVn.VietGon(t[2], 1) + ";" + SoVn.VietGon(t[3], 1) + ")" + pl;
                kq = Tinh(VongDauRv(t[0], t[1]), DvRv(HongRv(pLang), false), out m);
                k.Dung(ten + ": khong loi, b212, nut re that", kq.Loi.Count == 0 && kq.CachGiai == "b212" && kq.NutRe == NutTai(m, t[2], t[3], 0), Loi(kq));
                if (kq.Loi.Count > 0) continue;
                double p = p1, q = 1.2;
                for (int i = 0; i < 3; i++) { p += 3 * a50 * q * q; q += K * Math.Sqrt(p); }
                double sau = t[4] * a50 * Math.Pow(q / 2 + qvt, 2), q2 = q * q / 4;
                double px = Math.Max(p + Math.Max(50 * a50 * q2, (30 - t[4]) * a50 * q2 + sau), p + Math.Max(41 * a50 * q2, (39 - t[4]) * a50 * q2 + sau));
                px = Math.Max(px, pvt + DpTu(m, "TU1", qvt) + sau);
                k.So(ten + ": P nguon tay", kq.PNguon, px + 3 * a100 * Math.Pow(q + qvt, 2), 1e-9);
                k.So(ten + ": Q nguon tay", kq.QNguon, q + qvt, 1e-9);
                string saiNua = ""; int soThem = 0;
                foreach (KqDoan d in kq.Doan)
                    if (d.DuongVong > 0) { bool them = Math.Abs(d.Q - q / 2 - qvt) < 1e-9; if (them) soThem++; if (d.GhiChu.StartsWith("½ Q + QVT, nửa vòng " + d.DuongVong) != them || (!them && !d.GhiChu.StartsWith("½ Q, nửa vòng " + d.DuongVong))) saiNua = d.Nhan + ": " + d.GhiChu; }
                k.Dung(ten + ": ghi chú đoạn nửa vòng sau nút rẽ = ½ Q + QVT", saiNua == "" && soThem > 0, saiNua + " " + soThem);
                TrinhBayTl.DienSo(kq, m, DvRv(HongRv(pLang), false), null);
                BuocTinh sn = Buoc(kq, "So áp tại nút rẽ"), kv1 = Buoc(kq, "Khối vòng 1");
                k.Dung(ten + ": thuyết minh nửa chứa nút rẽ", sn != null && sn.ThaySo.Contains("½ Q_sprinkler + QVT") && !sn.ThaySo.Contains("chia đôi") && kv1 != null && kv1.CongThuc.Contains("+ QVT"), (sn == null ? "" : sn.ThaySo) + " | " + (kv1 == null ? "" : kv1.CongThuc));
                int nk = kq.NutKhoi[0][0];                                      // n được chọn: (15;0) hoặc (6;0)
                k.So(ten + ": P_sprinkler(j) tay (chưa cộng áp dời)", kq.PSpNutRe, PN(kq, nk) - kq.DoiAp + ((m.Nut[nk].X > 10 ? 30 : 39) - t[4]) * a50 * q2, 1e-9);
            }
            // M7a: cây, tủ giữa hàng DN25 trái (−10;−3); hai hàng 3 đầu, ống chính DN50 10 m mỗi bên, trục 5 m DN100
            DauVaoMang dv = DvRv(HongRv(pLang), false);
            kq = Tinh(CayTuRv(-10.5, -3), dv, out m);
            k.Dung("G9h M7a" + pl + ": khong loi, cay, nut re that", kq.Loi.Count == 0 && kq.CachGiai == "cay" && kq.NutRe == NutTai(m, -10, -3, 0), Loi(kq));
            if (kq.Loi.Count == 0)
            {
                double p = p1, q = 1.2;
                p += 3 * a25 * q * q; q += K * Math.Sqrt(p);
                p += 1.5 * a25 * q * q; double pj = p; q += qvt;
                p += 1.5 * a25 * q * q; q += K * Math.Sqrt(p);
                p += 1.5 * a25 * q * q + 10 * a50 * q * q;
                double[] r = Nhanh(K, p1, new double[,] { { 3, 3.65 }, { 3, 3.65 }, { 1.5, 3.65 } });
                double lo = p1, hi = 4 * p;      // hàng phải: chia đôi áp đầu xa tới khi P tại (0;0) bằng hàng trái
                for (int i = 0; i < 300; i++)
                {
                    double mid = (lo + hi) / 2; r = Nhanh(K, mid, new double[,] { { 3, 3.65 }, { 3, 3.65 }, { 1.5, 3.65 } });
                    if (r[0] + 10 * a50 * r[1] * r[1] < p) lo = mid; else hi = mid;
                }
                q += r[1];
                k.So("G9h M7a" + pl + ": P nguon tay", kq.PNguon, p + Math.Max(0, pvt + DpTu(m, "TU1", qvt) - pj) + 5 * a100 * q * q, 1e-9);
                k.So("G9h M7a" + pl + ": Q nguon tay", kq.QNguon, q, 1e-9);
                TrinhBayTl.DienSo(kq, m, dv, null);
                BuocTinh sr = Buoc(kq, "So áp tại nút rẽ");
                k.Chua("G9h M7a" + pl + ": thuyết minh ống mang thêm QVT", sr == null ? "" : sr.ThaySo, "từ nút rẽ về nguồn ống mang thêm QVT");
                k.Dung("G9h M7a" + pl + ": thuyết minh dời áp khi và chỉ khi họng quyết định", sr != null && sr.KetQua.Contains("dời đều") == (pLang > 0.5) && (Buoc(kq, "Dời áp") != null) == (pLang > 0.5));
                if (pLang > 0.5) k.Chu("G9h M7a" + pl + ": số ở bước dời áp", Buoc(kq, "Dời áp").KetQua, SoVn.Viet(pvt + DpTu(m, "TU1", qvt) - pj, 5));
                k.Dung("G9h M7a" + pl + ": thuyết minh nhánh bên bằng cân bằng nút", Buoc(kq, "Nhánh bên: cân bằng nút") != null);
                PhepKiem k14 = Kiem(kq, "K14");
                k.Dung("G9h M7a" + pl + ": K14 theo ống tại nút rẽ thật (DN25)", k14 != null && k14.Muc == MucDat.CanhBao && k14.GiaTri == "TU1: DN25", k14 == null ? "" : k14.GiaTri);
            }
        }
        // K6 (5.1.4) xét áp đầu ĐÃ dời khi họng quyết định: tủ gần đầu xa ⇒ áp đầu sau dời > 1 MPa
        {
            MangOng m; DauVaoMang dv = DvRv(HongRv(0.6), false); KetQuaMang kq = Tinh(CayTuRv(-10.5, -7), dv, out m);
            double pMax = 0; foreach (int h in kq.DauHoatDong) pMax = Math.Max(pMax, PN(kq, h) - (m.Nut[h].ZDau - m.Nut[h].Z) / 100);
            if (kq.Loi.Count == 0) TrinhBayTl.DienSo(kq, m, dv, null);
            PhepKiem k6 = kq.Loi.Count == 0 ? Kiem(kq, "K6") : null;
            k.Dung("G9h K6 áp đầu sau khi dời > 1 MPa: KHÔNG ĐẠT", pMax > 1 && kq.DoiAp > 0 && k6 != null && k6.Muc == MucDat.KhongDat && k6.GiaTri.Contains(SoVn.VietGon(pMax, 3) + " MPa"), Loi(kq) + ThuKiem.In(pMax) + " " + (k6 == null ? "" : k6.GiaTri));
        }
        // K14 chỉ xét ống từ nút rẽ về phía nguồn (DN65): hàng sprinkler DN25 quá nút rẽ và ống nhánh tủ DN50 không tính
        {
            B b = new B(); b.Ong(0, 0, 5, 0, 0, 100); b.Ong(0, 0, 0, -10, 0, 65); b.Ong(0, 0, 0, 10, 0, 50); b.Ong(0, -10, 0, -12, 0, 50);
            b.Chuoi(0, -10, 0, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 25, 25, 25 }, null); b.Chuoi(0, 10, 0, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 25, 25, 25 }, null);
            b.Nguon(0, 5, 0); TuRv(b, -12, 0.3);
            MangOng m; DauVaoMang dv = DvRv(HongRv(0.6), false); KetQuaMang kq = Tinh(b, dv, out m);
            k.Chu("G9h K14 ống về phía nguồn: giải", SoatTu(kq, m, dv), "");
            if (kq.Loi.Count == 0)
            {
                TrinhBayTl.DienSo(kq, m, dv, null); PhepKiem k14 = Kiem(kq, "K14");
                k.Dung("G9h K14 ống về phía nguồn DN65: đạt", kq.NutRe == NutTai(m, -10, 0, 0) && k14 != null && k14.Muc == MucDat.Dat && k14.GiaTri == "DN65", k14 == null ? "" : k14.GiaTri);
            }
        }
        // K14 cùng kết luận ở hai cách giải: vòng DN100; tủ nối đúng nút (6;0) có hàng DN25 rẽ ra; tủ cuối nhánh DN50 vẽ tay rẽ từ (30;5)
        foreach (bool gm in new bool[] { false, true })
            foreach (double[] t in new double[][] { new double[] { 6, 0.4 }, new double[] { 33.3, 5 } })
            {
                B b = new B(); b.Ong(0, 0, 0, 30, 0, 100); b.Ong(0, 30, 0, 30, 10, 100); b.Ong(0, 30, 10, 0, 10, 100); b.Ong(0, 0, 10, 0, 0, 100);
                b.Chuoi(0, 6, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null); b.Chuoi(0, 15, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
                b.Ong(0, 25, 10, 25, 13, 100); b.Nguon(25, 13, 0); b.Ong(0, 30, 5, 33, 5, 50); TuRv(b, t[0], t[1]);
                MangOng m; DauVaoMang dv = DvRv(HongRv(0.6), gm); KetQuaMang kq = Tinh(b, dv, out m);
                if (kq.Loi.Count == 0) TrinhBayTl.DienSo(kq, m, dv, null);
                PhepKiem k14 = kq.Loi.Count == 0 ? Kiem(kq, "K14") : null;
                k.Dung("G9h K14 tủ (" + SoVn.VietGon(t[0], 1) + ";" + SoVn.VietGon(t[1], 1) + ") trên vòng DN100, " + (gm ? "giải mạng" : "b212"), kq.CachGiai == (gm ? "giai_mang" : "b212") && k14 != null && k14.Muc == MucDat.Dat && k14.GiaTri == "DN100",
                    Loi(kq) + (k14 == null ? "" : k14.GiaTri));
            }
        // hai nửa vòng dài bằng nhau, DN40 / DN100, tủ rẽ đúng giữa: K14 lấy DN nhỏ hơn, không theo thứ tự vẽ ống
        foreach (bool nguoc in new bool[] { false, true })
        {
            B b = new B(); b.Ong(0, 15, 0, 0, 0, 40); b.Ong(0, 0, 0, 0, 10, 40); b.Ong(0, 0, 10, 15, 10, 40); b.Ong(0, 15, 0, 30, 0, 100); b.Ong(0, 30, 0, 30, 10, 100); b.Ong(0, 30, 10, 15, 10, 100);
            b.Ong(0, 15, 10, 15, 13, 100); b.Nguon(15, 13, 0); b.Chuoi(0, 15, 0, 0, 1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null); TuRv(b, 15, -0.4);
            if (nguoc) b.dq.Doan.Reverse();
            MangOng m; DauVaoMang dv = DvRv(HongRv(0.6), false); KetQuaMang kq = Tinh(b, dv, out m);
            if (kq.Loi.Count == 0) TrinhBayTl.DienSo(kq, m, dv, null);
            PhepKiem k14 = kq.Loi.Count == 0 ? Kiem(kq, "K14") : null;
            k.Dung("G9h K14 hai nửa vòng bằng nhau" + (nguoc ? ", vẽ ngược" : "") + ": DN nhỏ hơn", k14 != null && k14.Muc == MucDat.CanhBao && k14.GiaTri == "TU1: DN40", Loi(kq) + (k14 == null ? "" : k14.GiaTri));
        }
        // K14 xét MỌI tủ: tủ A (bất lợi) rẽ từ DN65, tủ B trên hàng DN25
        {
            B b = CayTuRv(10.5, -0.7); b.dq.Doan[1].Dn = 65; b.dq.Hong[0].Handle = "TUB"; b.Ong(0, -10, 0, -80, 0, 40); TuRv(b, -80, 0.3); b.dq.Hong[1].Handle = "TUA";
            MangOng m; DauVaoMang dv = DvRv(HongRv(0.6), false); KetQuaMang kq = Tinh(b, dv, out m);
            if (kq.Loi.Count == 0) TrinhBayTl.DienSo(kq, m, dv, null);
            PhepKiem k14 = kq.Loi.Count == 0 ? Kiem(kq, "K14") : null;
            k.Dung("G9h K14 hai tủ: tủ không bất lợi trên DN25 vẫn cảnh báo", kq.TuHong >= 0 && m.Nut[kq.TuHong].Handle == "TUA" && k14 != null && k14.Muc == MucDat.CanhBao && k14.GiaTri == "TUB: DN25", Loi(kq) + (k14 == null ? "" : k14.GiaTri));
        }
        // hai tầng, TuDong: phương án (b) tầng trên được chọn, tủ rẽ từ hàng DN25 tầng dưới ⇒ cảnh báo của (a) không lẫn vào (SoatTu); K14 vẫn thấy hàng DN25 không có nước tính toán
        {
            B b = CayTuRv(-10.5, -3); b.Tang(1, "2", 3.6, 0);
            for (int i = 0; i < 2; i++) { OngDungTho o = new OngDungTho(); o.Handle = "R" + i; o.Ten = "OD1"; o.Tang = i; o.X = 0; o.Y = 5; o.Dn = 80; b.dq.OngDung.Add(o); }
            b.Chuoi(1, 0, 5, 1, 0, new double[] { 3, 3, 3, 3, 3 }, new int[] { 25, 25, 25, 25, 25 }, null);
            MangOng m; DauVaoMang dv = DvRv(HongRv(0.05), false); dv.CachVung = "TuDong"; dv.Qmin = 6; KetQuaMang kq = Tinh(b, dv, out m);
            k.Dung("G9h hai tầng: chọn phương án (b) tầng 2", kq.Loi.Count == 0 && m.Nut[kq.DauChuDao].Tang == 1 && CoChu(kq.PhuongAnDauChuDao, "(b) đầu cao nhất"), Loi(kq));
            k.Chu("G9h hai tầng: cảnh báo chỉ của phương án được chọn", SoatTu(kq, m, dv), "");
            if (kq.Loi.Count == 0) TrinhBayTl.DienSo(kq, m, dv, null);
            PhepKiem k14 = kq.Loi.Count == 0 ? Kiem(kq, "K14") : null;
            k.Dung("G9h K14 tủ trên hàng DN25 ngoài vùng tính: cảnh báo", k14 != null && k14.Muc == MucDat.CanhBao && k14.GiaTri == "TU1: DN25", k14 == null ? "" : k14.GiaTri);
        }
        // tủ ẢO + giải mạng: bài giải chỉ có Q_sprinkler, QVT lấy tại nguồn ⇒ bước dời áp không được ghi "+ QVT"
        {
            B b = VongDauRv(0, 0); b.dq.Hong.Clear();
            MangOng m; DauVaoMang dv = DvRv(HongRv(0.6), true); KetQuaMang kq = Tinh(b, dv, out m);
            if (kq.Loi.Count == 0) TrinhBayTl.DienSo(kq, m, dv, null);
            BuocTinh da = kq.Loi.Count == 0 ? Buoc(kq, "Dời áp") : null;
            k.Dung("G9h tủ ảo, giải mạng: bước dời áp ghi giải với Q_sprinkler, QVT tại nguồn", kq.TuHong < 0 && kq.DoiAp > 0 && da != null && da.ThaySo.Contains("tủ ảo") && !da.ThaySo.Contains("Q_sprinkler + QVT"), Loi(kq) + (da == null ? "" : da.ThaySo));
        }
        // --- C4-3: nhánh > 16 tổ hợp (B5, B7 tuần tự từng khối) = vét cạn; B4 ≤ 16 giải hết
        foreach (int so in new int[] { 5, 7 })
        {
            string ten = "G9h B" + so + " " + so + " vong duoi ong gop";
            MangOng m; DauVaoMang dv = Dv("1", 0.08, 1, 6, Kg(5.6)); dv.Q1 = 1.2;
            KetQuaMang kq = Tinh(NhieuVongRv(so), dv, out m);
            k.Dung(ten + ": khong loi, b212, " + so + " khoi", kq.Loi.Count == 0 && kq.CachGiai == "b212" && kq.NutKhoi.Count == so, Loi(kq));
            if (kq.Loi.Count > 0) continue;
            k.SoTuyetDoi(ten + ": PB tuan tu", kq.PB, so == 5 ? 0.426131 : 0.637949, 5e-7);
            int soTh; double qx, vc = VetCanPB(DungDoThi.Dung(NhieuVongRv(so).dq, dv), dv, out soTh, out qx);
            k.Dung(ten + ": vet can " + (1 << so) + " to hop", soTh == (1 << so), soTh.ToString());
            k.SoTuyetDoi(ten + ": PB tuan tu = vet can", kq.PB, vc, 1e-12);
        }
        // --- hai ứng viên n hoà PB (tủ rẽ tại nguồn quyết định, hai đầu cung chênh nhau một đầu phun): bơm lấy Qbom lớn nhất của các ứng viên [KBT:58]
        {
            B b = new B(); b.Ong(0, 0, 5, 0, 0, 100); b.Ong(0, 0, 0, -6, -8, 50); b.Ong(0, -6, -8, 9, -8, 50); b.Ong(0, 9, -8, 0, 0, 50);
            for (int i = 0; i < 2; i++) b.Chuoi(0, -6, -8, -i, i - 1, new double[] { 1.5, 3 }, new int[] { 32, 25 }, null);
            b.Chuoi(0, 9, -8, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 25, 25, 25 }, null); b.Chuoi(0, 9, -8, 1, 0, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
            b.Nguon(0, 5, 0); TuRv(b, 0.6, 5);
            MangOng m; DauVaoMang dv = DvRv(HongRv(0.6), false); KetQuaMang kq = Tinh(b, dv, out m);
            int soTh; double qx, vc = VetCanPB(m, dv, out soTh, out qx); double chenh = kq.Loi.Count == 0 ? qx - kq.Qct - kq.QVT : 0;
            k.Dung("G9h hoà PB giữa hai n: họng tại nguồn quyết định, ca phân biệt được", kq.Loi.Count == 0 && soTh == 2 && kq.HongThang && kq.NutRe == m.NutNguon && Math.Abs(vc - kq.PB) <= 1e-12, Loi(kq) + " " + soTh + " " + ThuKiem.In(chenh));
            k.So("G9h hoà PB giữa hai n: Qbom = lớn nhất của các ứng viên", kq.Qbom, qx, 1e-12);
            k.Dung("G9h hoà PB giữa hai n: dòng phương án in Qbom", CoChu(kq.PhuongAnDauChuDao, "Qbom = " + SoVn.Viet(qx, 3) + " l/s"), string.Join(" | ", kq.PhuongAnDauChuDao.ToArray()));
        }
        // --- C4-4: B4 16 tổ hợp — đuôi "lấy PB lớn hơn" chỉ ở dòng được chọn; n in theo nhãn bảng NÚT
        {
            MangOng m; DauVaoMang dv = Dv("1", 0.08, 1, 6, Kg(5.6)); dv.Q1 = 1.2;
            KetQuaMang kq = Tinh(NhieuVongRv(4), dv, out m);
            k.Dung("G9h B4 khong loi, 16 dong PA", kq.Loi.Count == 0 && kq.PhuongAnDauChuDao.Count == 16, Loi(kq) + " " + kq.PhuongAnDauChuDao.Count);
            if (kq.Loi.Count == 0)
            {
                List<string> chon = new List<string>(); bool coId = false;
                foreach (string s in kq.PhuongAnDauChuDao) { if (s.Contains("lấy PB lớn hơn")) chon.Add(s); if (s.Contains("(nút ") || s.Contains("(handle ")) coId = true; }
                k.Dung("G9h B4 dung 1 dong 'lay PB lon hon', PB = PB chon", chon.Count == 1 && chon[0].Contains("PB = " + SoVn.Viet(kq.PB, 4) + " MPa"), string.Join(" | ", chon.ToArray()));
                k.Dung("G9h B4 ten n theo nhan, khong id noi bo", !coId);
                if (chon.Count == 1)
                {
                    string ds = chon[0].Substring("Nút n = ".Length, chon[0].IndexOf(':') - "Nút n = ".Length);
                    List<string> thuc = new List<string>(ds.Split(new string[] { ", " }, StringSplitOptions.None)), mong = new List<string>();
                    foreach (int[] kv in kq.NutKhoi) mong.Add("nút " + KN(kq, kv[0]).Nhan);
                    thuc.Sort(); mong.Sort();
                    k.Chu("G9h B4 dong chon = n cua cac khoi (nhan bang NUT)", string.Join(", ", thuc.ToArray()), string.Join(", ", mong.ToArray()));
                }
            }
        }
        // --- C4-3 / C4-5: C1 lưới, đầu nằm trên ống giữa ⇒ điểm vào lần 2 (n là đầu phun); P_x = P_n + max(A_1, A_2)·Q²/4 (cùng z);
        // cảnh báo "đầu bất lợi khác đầu xa nhất" chỉ của phương án được chọn
        {
            MangOng m; DauVaoMang dv = Dv("1", 0.08, 1, 6, Kg(5.6)); dv.Q1 = 1.2;
            KetQuaMang kq = Tinh(LuoiGiuaRv(), dv, out m);
            k.Dung("G9h C1 khong loi, b212, 1 khoi loai 1, n la dau phun (lan 2)", kq.Loi.Count == 0 && kq.CachGiai == "b212" && kq.NutKhoi.Count == 1 && kq.NutKhoi[0][3] == 1
                && m.Nut[kq.NutKhoi[0][0]].Loai == LoaiNut.DauPhun, Loi(kq));
            if (kq.Loi.Count == 0)
            {
                // nửa ngắn: 2 m DN32 + 15 m DN100; nửa dài (qua cung n1 → n2): 8 m DN32 + 15 m DN100 (đối xứng cho cả hai ứng viên n)
                double a1 = 2 / (100 * 16.5) + 15 / (100 * 5205.0), a2 = 8 / (100 * 16.5) + 15 / (100 * 5205.0);
                double pn = PN(kq, kq.NutKhoi[0][0]), px = PN(kq, kq.NutKhoi[0][1]);
                k.SoTuyetDoi("G9h C1 P_x = P_n + max(A1,A2).Q^2/4", px, pn + Math.Max(a1, a2) * kq.Qct * kq.Qct / 4, 1e-9);
                k.SoTuyetDoi("G9h C1 PxKhoi: max(P_x,1; P_x,2) = P_x", Math.Max(kq.PxKhoi[0][0], kq.PxKhoi[0][1]), px, 1e-9);
                string nx = KN(kq, kq.NutKhoi[0][1]).Nhan; double[] pxDong = { double.NaN, double.NaN };
                foreach (KqDoan d in kq.Doan) if (d.DuongVong > 0 && d.Nhan.Replace("/2", "").EndsWith("-" + nx)) pxDong[d.DuongVong - 1] = d.PCuoi;
                k.Dung("G9h C1 PxKhoi đúng nửa 1, nửa 2 của bảng ĐOẠN (hai nửa khác nhau)", Math.Abs(pxDong[0] - kq.PxKhoi[0][0]) <= 1e-12 && Math.Abs(pxDong[1] - kq.PxKhoi[0][1]) <= 1e-12 && Math.Abs(pxDong[0] - pxDong[1]) > 1e-4,
                    ThuKiem.In(pxDong[0]) + "/" + ThuKiem.In(kq.PxKhoi[0][0]) + " · " + ThuKiem.In(pxDong[1]) + "/" + ThuKiem.In(kq.PxKhoi[0][1]));
                int soBao = 0; foreach (string s in kq.CanhBao) if (s.Contains("khác đầu xa nhất")) soBao++;
                string hSao = m.Nut[kq.DauChuDao].Handle;
                k.Dung("G9h C1 canh bao dau bat loi chi cua phuong an chon", soBao == 1 && CoChu(kq.CanhBao, "(handle " + hSao + ") khác đầu xa nhất"), string.Join(" | ", kq.CanhBao.ToArray()));
            }
        }
        // --- C4-7: KQ.json có "khoi":[{n, x, loai, so_doan, px1, px2}]
        {
            MangOng m; DauVaoMang dv = Dv("1", 0.08, 1, 6, Kg(5.6)); dv.Q1 = 1.2;
            KetQuaMang kq = Tinh(LuoiGiuaRv(), dv, out m);
            if (kq.Loi.Count == 0) foreach (KqNut kn in kq.Nut) m.Nut[kn.Nut].Nhan = kn.Nhan;   // Giai đã ghi nhãn lên m; ghi lại cho chắc
            MangOng m0 = PhienThuyLuc.Mang; KetQuaMang k0 = PhienThuyLuc.KetQua;
            try
            {
                PhienThuyLuc.Mang = m; PhienThuyLuc.KetQua = kq;
                string js = PhienThuyLuc.KqJson();
                Dictionary<string, object> o = (Dictionary<string, object>)new System.Web.Script.Serialization.JavaScriptSerializer().DeserializeObject(js);
                object[] kh = o.ContainsKey("khoi") ? (object[])o["khoi"] : new object[0];
                Dictionary<string, object> k1 = kh.Length == 1 ? (Dictionary<string, object>)kh[0] : null;
                k.Dung("G9h KqJson khoi: 1 khoi loai 1, n/x theo nhan, so_doan", k1 != null && Convert.ToInt32(k1["loai"]) == 1 && (string)k1["n"] == KN(kq, kq.NutKhoi[0][0]).Nhan
                    && (string)k1["x"] == KN(kq, kq.NutKhoi[0][1]).Nhan && Convert.ToInt32(k1["so_doan"]) == kq.NutKhoi[0][2], js);
                if (k1 != null) k.Dung("G9h KqJson khoi: px1, px2 = PxKhoi", Math.Abs(Convert.ToDouble(k1["px1"]) - kq.PxKhoi[0][0]) <= 1e-12 && Math.Abs(Convert.ToDouble(k1["px2"]) - kq.PxKhoi[0][1]) <= 1e-12, js);
            }
            finally { PhienThuyLuc.Mang = m0; PhienThuyLuc.KetQua = k0; }
        }
    }

    // ===================== G9i: kiểm chứng đối kháng D1 (KC2 … KC5) =====================
    // hai vòng lồng dưới E: v(0;0) có nhánh cây 2 đầu, cầu DN65 xuống w(0;−3); vòng 1 không đầu (trái DN65 2 đoạn, phải DN32 3 đoạn, x1 = (2;−9));
    // ống DN50 (2;−9) → (2;−12); vòng 2 DN50 có 2 hàng ở (6;−18), (1;−18)
    static B LongNhauRv(double xTu, double yTu)
    {
        B b = new B();
        b.Ong(0, 0, 5, 0, 0, 100);
        b.Chuoi(0, 0, 0, -1, 0, new double[] { 3, 3 }, new int[] { 32, 25 }, null);
        b.Ong(0, 0, 0, 0, -3, 65);
        b.Ong(0, 0, -3, 8, -3, 32); b.Ong(0, 8, -3, 8, -9, 32); b.Ong(0, 8, -9, 2, -9, 32);
        b.Ong(0, 2, -9, -4, -9, 65); b.Ong(0, -4, -9, 0, -3, 65);
        b.Ong(0, 2, -9, 2, -12, 50);
        b.Ong(0, 2, -12, 8, -12, 50); b.Ong(0, 8, -12, 8, -18, 50); b.Ong(0, 8, -18, -4, -18, 50); b.Ong(0, -4, -18, -4, -12, 50); b.Ong(0, -4, -12, 2, -12, 50);
        b.Chuoi(0, 6, -18, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Chuoi(0, 1, -18, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Nguon(0, 5, 0);
        TuRv(b, xTu, yTu);
        return b;
    }
    // vòng đơn DN50 30 × 10 dưới E, x giữa hai hàng; nguồn (40;5) DN100, nhánh cây 2 đầu tại (36;5), cầu DN65 (36;5) → (30;5)
    static B VongXGiuaRv(double xTu, double yTu)
    {
        B b = new B();
        b.Ong(0, 40, 5, 36, 5, 100); b.Nguon(40, 5, 0);
        b.Chuoi(0, 36, 5, 0, 1, new double[] { 3, 3 }, new int[] { 32, 25 }, null);
        b.Ong(0, 36, 5, 30, 5, 65);
        b.Ong(0, 0, 0, 30, 0, 50); b.Ong(0, 30, 0, 30, 10, 50); b.Ong(0, 30, 10, 0, 10, 50); b.Ong(0, 0, 10, 0, 0, 50);
        b.Chuoi(0, 20, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Chuoi(0, 20, 10, 0, 1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        TuRv(b, xTu, yTu);
        return b;
    }
    // cây thuần, tủ trên hàng DN25 dưới E
    static B CayTuRv(double xTu, double yTu)
    {
        B b = new B();
        b.Ong(0, 0, 5, 0, 0, 100);
        b.Ong(0, 0, 0, -10, 0, 50); b.Ong(0, 0, 0, 10, 0, 50);
        b.Chuoi(0, -10, 0, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 25, 25, 25 }, null);
        b.Chuoi(0, 10, 0, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 25, 25, 25 }, null);
        b.Nguon(0, 5, 0);
        TuRv(b, xTu, yTu);
        return b;
    }

    // Bất biến của kết quả có tủ: mỗi dòng ĐOẠN P_cuối − P_đầu = ΔP + Δz, V theo Q của dòng, áp dòng = áp nút (trừ hai nửa vòng, nút so với họng); mỗi nút ΣQ vào = ΣQ ra + q đầu + QVT tại tủ (kể cả hai nửa vòng); áp van tủ ≥ PVT, = PVT khi họng quyết định;
    // q_i = K·√(P_i − áp dời − chênh cao đầu/100) ≥ q1; không hai dòng cho một đoạn trên cùng một đường. Trả "" khi đạt.
    static string SoatTu(KetQuaMang kq, MangOng m, DauVaoMang dv)
    {
        if (kq.Loi.Count > 0) return Loi(kq);
        Dictionary<string, KqNut> nut = new Dictionary<string, KqNut>(); Dictionary<string, double> can = new Dictionary<string, double>(); HashSet<string> dong = new HashSet<string>();
        int nutSo = kq.NutRe >= 0 ? kq.NutRe : m.NutNguon;      // nơi so áp với họng: dòng vào nút này ghi áp TRƯỚC khi lấy max
        foreach (KqNut n in kq.Nut) { nut[n.Nhan] = n; can[n.Nhan] = -n.QDau - (n.Nut == (kq.TuHong >= 0 ? kq.TuHong : m.NutNguon) ? kq.QVT : 0) + (n.Nut == m.NutNguon ? kq.QNguon : 0); }
        foreach (KqDoan d in kq.Doan)
        {
            if (d.VeBom) continue;
            if (!(Math.Abs(d.PCuoi - d.PDau - d.DeltaP - d.DeltaZ) <= 1e-9)) return "áp dòng " + d.Nhan;
            if (!(Math.Abs(d.V - 4000 * d.Q / (Math.PI * d.D * d.D)) <= 1e-9)) return "vận tốc dòng " + d.Nhan;
            if (!dong.Add(d.Doan + "|" + d.DuongVong)) return "trùng dòng " + d.Nhan;
            string[] ab = (d.Nhan.EndsWith("/2") ? d.Nhan.Substring(0, d.Nhan.Length - 2) : d.Nhan).Split('-');
            if (ab.Length != 2 || !can.ContainsKey(ab[0]) || !can.ContainsKey(ab[1])) return "nhãn " + d.Nhan;
            can[ab[0]] += d.Q; can[ab[1]] -= d.Q;
            if (d.DuongVong == 0 && (Math.Abs(d.PDau - nut[ab[0]].P) > 1e-9 || (Math.Abs(d.PCuoi - nut[ab[1]].P) > 1e-9 && nut[ab[1]].Nut != nutSo))) return "áp dòng khác áp nút " + d.Nhan;
        }
        foreach (KeyValuePair<string, double> c in can) if (Math.Abs(c.Value) > 1e-8) return "mất cân bằng nút " + c.Key + ": " + ThuKiem.In(c.Value);
        if (!(kq.ApHong >= kq.PVT - 1e-9) || (kq.PHongNutRe >= kq.PSpNutRe && Math.Abs(kq.ApHong - kq.PVT) > 1e-9)) return "ApHong " + ThuKiem.In(kq.ApHong) + " PVT " + ThuKiem.In(kq.PVT);
        if (kq.CachGiai == "cay" && kq.TuHong >= 0)
        {
            double[] pd = new double[2];
            for (int r = 0; r < 2; r++)
            {
                double ma = 0; int v = r == 0 ? kq.DauChuDao : kq.TuHong; double z = r == 0 ? m.Nut[v].ZDau : m.Nut[v].Z;
                for (int dem = 0; v != m.NutNguon && dem < 999; dem++) { KqDoan d = kq.Doan.Find(delegate(KqDoan x) { return x.Nhan.StartsWith(KN(kq, v).Nhan + "-"); }); if (d == null) return "đứt đường về nguồn tại nút " + KN(kq, v).Nhan; ma += d.DeltaP; v = nut[d.Nhan.Substring(d.Nhan.IndexOf('-') + 1)].Nut; }
                pd[r] = (r == 0 ? kq.P1 : kq.PVT) + 1.2 * ma + (z - dv.ZBom) / 100 - kq.PH;
            }
            if (Math.Abs(kq.PB - Math.Max(pd[0], pd[1])) > 1e-9 || kq.HongThang != (pd[1] > pd[0])) return "PB " + ThuKiem.In(kq.PB) + (kq.HongThang ? " (họng)" : " (đầu phun)") + ", hai đường tay " + ThuKiem.In(pd[0]) + " / " + ThuKiem.In(pd[1]);
        }
        if (kq.TuHong >= 0 && kq.NutE >= 0)                      // không phải giải mạng toàn cục (NutE = −1)
        {
            if (KN(kq, kq.NutRe).QBen != kq.QVT) return "Q bên tại nút rẽ " + ThuKiem.In(KN(kq, kq.NutRe).QBen);
            if (CoChu(kq.CanhBao, "rẽ trong vùng sprinkler") == double.IsNaN(kq.DoiAp)) return "dòng thông tin tủ rẽ trong vùng";
        }
        double doi = double.IsNaN(kq.DoiAp) ? 0 : kq.DoiAp;
        foreach (int h in kq.DauHoatDong)
        {
            KqNut n = KN(kq, h); double p0 = (m.Nut[h].ZDau - m.Nut[h].Z) / 100;   // đầu cao hơn tim ống
            if (!(Math.Abs(n.QDau - dv.KMacDinh * Math.Sqrt(n.P - doi - p0)) <= 1e-8) || n.QDau < kq.Q1 - 1e-9) return "đầu " + n.Nhan + " q = " + ThuKiem.In(n.QDau);
        }
        return "";
    }

    // Quét tủ tại giữa MỌI ống của từng cấu hình, họng quyết định / không: bất biến SoatTu; so với giải mạng (đường tính khác): cây ⇒ PB bằng nhau;
    // có vòng ⇒ ½ Q mỗi nửa là QUY ƯỚC, không phải cận trên chặt (tủ rẽ ở nửa ít cản thì mạng thật dồn quá nửa Q vào nửa kia): cho thấp hơn giải mạng tới 1 %
    static void G9i(ThuKiem k)
    {
        object[][] ch = {
            new object[] { "cay", (Func<double, double, B>)CayTuRv }, new object[] { "hai vong", (Func<double, double, B>)HaiVongRv }, new object[] { "vong sau", (Func<double, double, B>)VongSauRv },
            new object[] { "vong dau", (Func<double, double, B>)VongDauRv }, new object[] { "vong long nhau", (Func<double, double, B>)LongNhauRv },
            new object[] { "x giua vung", (Func<double, double, B>)VongXGiuaRv }, new object[] { "luoi", (Func<double, double, B>)delegate(double x, double y) { B b = LuoiGiuaRv(); TuRv(b, x, y); return b; } },
        };
        foreach (object[] c in ch)
        {
            Func<double, double, B> dung = (Func<double, double, B>)c[1];
            int so = 0, trong = 0, thang = 0; double min = double.PositiveInfinity, max = double.NegativeInfinity; string loi = "", vdMin = "";
            foreach (DoanTho o in dung(1000, 1000).dq.Doan)
                foreach (double pLang in new double[] { 0.6, 0.05 })
                {
                    double l = Math.Sqrt((o.X2 - o.X1) * (o.X2 - o.X1) + (o.Y2 - o.Y1) * (o.Y2 - o.Y1)), x = (o.X1 + o.X2) / 2 - 0.4 * (o.Y2 - o.Y1) / l, y = (o.Y1 + o.Y2) / 2 + 0.4 * (o.X2 - o.X1) / l;
                    MangOng m; DauVaoMang dv = DvRv(HongRv(pLang), false); KetQuaMang kq = Tinh(dung(x, y), dv, out m);
                    string s = SoatTu(kq, m, dv), vt = " (tủ " + SoVn.VietGon(x, 2) + ";" + SoVn.VietGon(y, 2) + ", PLang " + SoVn.VietGon(pLang, 2) + ")";
                    if (s != "") { if (loi == "") loi = s + vt; continue; }
                    KetQuaMang kg = ToanMang(m, dv);
                    s = SoatTu(kg, m, dv);
                    if (s != "") { if (loi == "") loi = "giải mạng: " + s + vt; continue; }
                    double lech = kq.PB / kg.PB - 1;
                    so++; if (!double.IsNaN(kq.DoiAp)) trong++; if (kq.HongThang) thang++;
                    if (lech < min) { min = lech; vdMin = vt; }
                    max = Math.Max(max, lech);
                }
            string kqq = so + " vi tri, " + trong + " re trong vung, " + thang + " hong quyet dinh; PB / PB giai mang − 1: " + ThuKiem.In(min) + vdMin + " … " + ThuKiem.In(max);
            k.Dung("G9i quet tu, " + (string)c[0] + ": bat bien (ap tung dong, can bang nut, ap van tu, q dau)", loi == "" && trong > 0 && thang > 0 && thang < so, loi + " | " + kqq);
            k.Dung("G9i quet tu, " + (string)c[0] + ((string)c[0] == "cay" ? ": PB = giai mang" : ": PB >= giai mang − 1 %") + " — " + kqq, (string)c[0] == "cay" ? min >= -1e-9 && max <= 1e-9 : min >= -0.01);
        }
    }

    // ===================== G9k: lưới ống ngẫu nhiên =====================
    // lưới 2 × 2 … 4 × 4 nút thiếu ống, DN lẫn lộn, hạt lẻ có chênh cao ±0,75 m; đầu trên ống và trên nhánh cụt ở nút; 1–2 tủ
    static B MangNgau(int hat)
    {
        Random r = new Random(hat); B b = new B(); int[] dn = { 25, 32, 40, 50, 65, 80, 100 };
        int nx = r.Next(2, 5), ny = r.Next(2, 5);
        double[] xs = new double[nx], ys = new double[ny]; double[,] z = new double[nx, ny];
        for (int i = 1; i < nx; i++) xs[i] = xs[i - 1] + 4 + r.Next(0, 5);
        for (int i = 1; i < ny; i++) ys[i] = ys[i - 1] + 4 + r.Next(0, 5);
        if (hat % 2 == 1) for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++) z[i, j] = r.Next(-3, 4) * 0.25;
        double co = 0.45 + 0.5 * r.NextDouble();
        List<double[]> ong = new List<double[]>();
        for (int i = 0; i < nx; i++)
            for (int j = 0; j < ny; j++)
            {
                if (i + 1 < nx && r.NextDouble() < co) ong.Add(new double[] { xs[i], ys[j], z[i, j], xs[i + 1], ys[j], z[i + 1, j] });
                if (j + 1 < ny && r.NextDouble() < co) ong.Add(new double[] { xs[i], ys[j], z[i, j], xs[i], ys[j + 1], z[i, j + 1] });
            }
        foreach (double[] o in ong) { int d = dn[r.Next(2, 7)]; if (hat % 2 == 1) b.OngZ(0, o[0], o[1], o[2], o[3], o[4], o[5], d); else b.Ong(0, o[0], o[1], o[3], o[4], d); }
        foreach (double[] o in ong) if (r.NextDouble() < 0.18) { double t = 0.2 + 0.6 * r.NextDouble(); b.Dau(0, o[0] + t * (o[3] - o[0]), o[1] + t * (o[4] - o[1])); }
        for (int i = 0; i < nx; i++)
            for (int j = 0; j < ny; j++)
            {
                if (r.NextDouble() >= 0.4) continue;
                double l = 0.7 + r.NextDouble(), ux = (i + 1 < nx ? 0.6 : -0.6) * l, uy = (j + 1 < ny ? 0.8 : -0.8) * l; int d = dn[r.Next(0, 3)];
                if (hat % 2 == 1) b.OngZ(0, xs[i], ys[j], z[i, j], xs[i] + ux, ys[j] + uy, z[i, j], d); else b.Ong(0, xs[i], ys[j], xs[i] + ux, ys[j] + uy, d);
                b.Dau(0, xs[i] + ux, ys[j] + uy);
            }
        b.Nguon(xs[r.Next(0, nx)], ys[r.Next(0, ny)], 0);
        for (int t = r.Next(1, 3); t > 0 && ong.Count > 0; t--)
        {
            double[] o = ong[r.Next(ong.Count)]; double f = 0.15 + 0.7 * r.NextDouble(), l = Math.Sqrt((o[3] - o[0]) * (o[3] - o[0]) + (o[4] - o[1]) * (o[4] - o[1]));
            TuRv(b, o[0] + f * (o[3] - o[0]) - 0.35 * (o[4] - o[1]) / l, o[1] + f * (o[4] - o[1]) + 0.35 * (o[3] - o[0]) / l);
        }
        return b;
    }

    // Hạt giống cố định (kết quả lặp lại được): không lỗi nội bộ, bất biến SoatTu ở mọi mạng giải được; mạng cây ⇒ PB = giải mạng; hai tủ ⇒ PB, Qbom = lớn nhất khi chỉ còn một tủ
    static void G9k(ThuKiem k)
    {
        int so = 0, cay = 0, trong = 0, thang = 0, haiTu = 0; string noiBo = "", batBien = "", lech = "", chonTu = "";
        for (int hat = 0; hat < 500; hat++)
            foreach (double pLang in new double[] { 0.6, 0.05 })
            {
                B b = MangNgau(hat); if (b.dq.Dau.Count == 0) continue;
                MangOng m; DauVaoMang dv = DvRv(HongRv(pLang), false); KetQuaMang kq = Tinh(b, dv, out m);
                string vt = "hạt " + hat + ", PLang " + SoVn.VietGon(pLang, 2) + ": ";
                if (Loi(kq).Contains("nội bộ") && noiBo == "") noiBo = vt + Loi(kq);
                if (kq.Loi.Count > 0) continue;                    // mạng rời (nguồn / đầu không nối nhau): báo lỗi đúng
                so++; if (!double.IsNaN(kq.DoiAp)) trong++; if (kq.HongThang) thang++;
                string s = SoatTu(kq, m, dv); if (s != "" && batBien == "") batBien = vt + s;
                double[] tung = TungTu(m, dv);
                if (tung != null) { haiTu++; if ((Math.Abs(kq.PB - tung[0]) > 1e-9 || Math.Abs(kq.Qbom - tung[1]) > 1e-9) && chonTu == "") chonTu = vt + "PB " + ThuKiem.In(kq.PB) + " / " + ThuKiem.In(tung[0]) + ", Qbom " + ThuKiem.In(kq.Qbom) + " / " + ThuKiem.In(tung[1]); }
                if (kq.CachGiai != "cay") continue;
                cay++; KetQuaMang kg = ToanMang(m, dv);
                if (!(kg.Loi.Count == 0 && Math.Abs(kq.PB - kg.PB) <= 1e-9 && Math.Abs(kq.Qct - kg.Qct) <= 1e-8) && lech == "") lech = vt + "PB " + ThuKiem.In(kq.PB) + " / " + ThuKiem.In(kg.PB) + " " + Loi(kg);
            }
        string dem = so + " mang giai duoc, " + cay + " cay, " + trong + " re trong vung, " + thang + " hong quyet dinh";
        k.Dung("G9k luoi ngau nhien: khong loi noi bo — " + dem, noiBo == "" && so > 700 && cay > 200 && trong > 300 && thang > 200, noiBo + " " + dem);
        k.Dung("G9k luoi ngau nhien: bat bien moi mang", batBien == "", batBien);
        k.Dung("G9k luoi ngau nhien: cay => PB, Q_CT = giai mang", lech == "", lech);
        k.Dung("G9k luoi ngau nhien: " + haiTu + " mang hai tu => PB, Q bom = lon nhat khi thu tung tu", chonTu == "" && haiTu > 200, chonTu);
    }

    // {PB lớn nhất, Qbom lớn nhất} khi trên mạng m chỉ còn MỘT tủ (các tủ kia thành nút thường); null: chưa tới hai tủ nối nguồn
    static double[] TungTu(MangOng m, DauVaoMang dv)
    {
        List<int> tu = new List<int>(); foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.Hong) tu.Add(n.Id);
        double[] r = new double[2]; int noi = 0;
        if (tu.Count > 1)
            foreach (int c in tu)
            {
                foreach (int v in tu) m.Nut[v].Loai = v == c ? LoaiNut.Hong : LoaiNut.Thuong;
                KetQuaMang k1 = GiaiMang.Giai(m, dv);
                if (k1.Loi.Count == 0 && k1.TuHong == c) { noi++; r[0] = Math.Max(r[0], k1.PB); r[1] = Math.Max(r[1], k1.Qbom); }
            }
        foreach (int v in tu) m.Nut[v].Loai = LoaiNut.Hong;
        return noi > 1 ? r : null;
    }

    // ===================== G9l: hai tủ, tủ bất lợi là tủ cho PB lớn nhất (không phải R_c lớn nhất) =====================
    // 3 nhánh × 4 đầu trên ống chính DN65 bước 3,5 m, DN100 40 m về nguồn; tủ A nối cuối ống chính (trong vùng), tủ B trên DN100 cách nguồn 5 m, nhánh riêng 30 m DN50.
    // R_c (chỉ QVT): B > A vì nhánh DN50 dài; nhưng QVT của A chảy cùng Q_sprinkler qua ống chính DN65 + 40 m DN100 ⇒ PB(A) lớn hơn
    // c = 0 chỉ tủ A, 1 chỉ tủ B, 2 cả hai, −1 không tủ
    static B MangHaiTu(int c)
    {
        B b = new B();
        b.Ong(0, 0, 0, 40, 0, 100); b.Ong(0, 40, 0, 40, 3.5, 65); b.Ong(0, 40, 3.5, 40, 7, 65); b.Ong(0, 40, 7, 40, 11, 65);
        foreach (double y in new double[] { 0, 3.5, 7 }) b.Chuoi(0, 40, y, 1, 0, new double[] { 1.5, 3, 3, 3 }, new int[] { 40, 32, 32, 25 }, null);
        b.Nguon(0, 0, 0);
        if (c == 0 || c == 2) { TuRv(b, 40, 11); b.dq.Hong[b.dq.Hong.Count - 1].Handle = "TUA"; }
        if (c > 0) { b.Ong(0, 5, 0, 5, -30, 50); TuRv(b, 5, -30); b.dq.Hong[b.dq.Hong.Count - 1].Handle = "TUB"; }
        return b;
    }
    static void G9l(ThuKiem k)
    {
        foreach (double pLang in new double[] { 0.15, 0.05 })
        {
            double[] pb = new double[3], qb = new double[3]; string tu = "", dong = "";
            for (int c = 0; c < 3; c++)
            {
                MangOng m; KetQuaMang kq = Tinh(MangHaiTu(c), DvRv(HongRv(pLang), false), out m);
                if (kq.Loi.Count > 0) { k.Loi("G9l", Loi(kq)); return; }
                pb[c] = kq.PB; qb[c] = kq.Qbom; if (c < 2) continue;
                tu = m.Nut[kq.TuHong].Handle; dong = string.Join(" | ", kq.PhuongAnDauChuDao.ToArray());
            }
            string t = "G9l hai tu, PLang " + SoVn.VietGon(pLang, 2) + ": ";
            k.Dung(t + "ca phan biet duoc (PB chi tu A > PB chi tu B 5 %)", pb[0] > 1.05 * pb[1], ThuKiem.In(pb[0]) + " / " + ThuKiem.In(pb[1]));
            k.So(t + "PB = tu nang nhat", pb[2], pb[0], 1e-12);
            k.So(t + "Qbom = lon nhat", qb[2], Math.Max(qb[0], qb[1]), 1e-12);
            k.Chu(t + "tu bat loi", tu, "TUA");
            k.Chua(t + "thuyet minh ghi PB tung tu", dong, "(handle TUB) PB = " + SoVn.Viet(pb[1], 4));
        }
        // giải mạng, hai tủ trên vòng riêng DN50 100 m cùng nối ống chính tại (5;0): A trên vòng (đường ngắn 45 m), B cuối nhánh 10 m rẽ cách 18 m ⇒ R_c(A) > R_c(B);
        // nước họng thật chia hai phía vòng: s·(100 − s)/(√s + √(100 − s))² m tương đương = 12,4 (A), 8,3 + 10 (B) ⇒ B nặng hơn dù cùng nút nối
        {
            double[] pb = new double[3]; string tu = ""; double tay = double.NaN;
            for (int c = 0; c < 3; c++)
            {
                B b = new B(); b.Ong(0, 0, 0, 10, 0, 100); b.Chuoi(0, 10, 0, 1, 0, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 }, null); b.Nguon(0, 0, 0);
                b.Ong(0, 5, 0, 5, -2, 50); b.Ong(0, 5, -2, 5, -22, 50); b.Ong(0, 5, -22, -25, -22, 50); b.Ong(0, -25, -22, -25, -2, 50); b.Ong(0, -25, -2, 5, -2, 50); b.Ong(0, 5, -20, 15, -20, 50);
                if (c != 1) { TuRv(b, -20, -22.4); b.dq.Hong[b.dq.Hong.Count - 1].Handle = "TUA"; }
                if (c != 0) { TuRv(b, 15.4, -20); b.dq.Hong[b.dq.Hong.Count - 1].Handle = "TUB"; }
                MangOng m; KetQuaMang kq = Tinh(b, DvRv(HongRv(0.6), true), out m);
                if (kq.Loi.Count > 0) { k.Loi("G9l vong rieng", Loi(kq)); return; }
                pb[c] = kq.PB; if (c < 2) continue;
                tu = m.Nut[kq.TuHong].Handle;
                double a50 = 1 / (100 * 135.0), q2 = 2.6 * 2.6; tay = kq.PVT + DpTu(m, "TUB", 2.6) + a50 * q2 * (10 + 18 * 82 / Math.Pow(Math.Sqrt(18) + Math.Sqrt(82), 2) + 2) + 5 / (100 * 5205.0) * Math.Pow(kq.Qct + 2.6, 2) - kq.PNguon;
            }
            k.Dung("G9l hai tu tren vong rieng: PB = tu nang nhat (B)", tu == "TUB" && pb[1] > pb[0] + 1e-4 && Math.Abs(pb[2] - pb[1]) <= 1e-12, tu + " " + ThuKiem.In(pb[0]) + " / " + ThuKiem.In(pb[1]) + " / " + ThuKiem.In(pb[2]));
            k.SoTuyetDoi("G9l hai tu tren vong rieng: P nguon tay", tay, 0, 1e-9);
        }
        // vùng tự động: tủ B ngoài vùng ⇒ Q_CT nhỏ hơn tủ A cùng số đầu ⇒ số đầu của mỗi tủ khác nhau. Mỗi tủ một trường hợp: PB, Qbom = lớn nhất của từng tủ, ghi chú nêu số đầu từng vùng
        const double QYC = 10.82;                                  // giữa Q_CT của 8 đầu khi lấy nước ở tủ B (10,798) và ở tủ A (10,842)
        KetQuaMang[] kt = new KetQuaMang[3]; string loi = "";
        for (int c = 0; c < 3; c++)
        {
            DauVaoMang dv = DvRv(HongRv(0.05), false); dv.CachVung = "TuDong"; dv.Qmin = QYC;
            MangOng m; kt[c] = Tinh(MangHaiTu(c), dv, out m); loi += Loi(kt[c]);
        }
        string vung = string.Join(" | ", kt[2].PhuongAnDauChuDao.ToArray());
        k.Dung("G9l TuDong hai tu: moi tu mot vung, PB va Qbom = lon nhat", loi == "" && kt[0].N < kt[1].N && kt[2].Qct >= QYC && Math.Abs(kt[2].PB - Math.Max(kt[0].PB, kt[1].PB)) <= 1e-12 && Math.Abs(kt[2].Qbom - Math.Max(kt[0].Qbom, kt[1].Qbom)) <= 1e-12
            && vung.Contains("TUA), vùng " + kt[0].N + " đầu") && vung.Contains("TUB), vùng " + kt[1].N + " đầu"),
            loi + " n = " + kt[0].N + "/" + kt[1].N + "/" + kt[2].N + ", PB = " + ThuKiem.In(kt[0].PB) + "/" + ThuKiem.In(kt[1].PB) + "/" + ThuKiem.In(kt[2].PB) + " " + vung);
    }

    // ===================== G9m kết quả không theo thứ tự vẽ / hướng nhà =====================
    // hai ô 6 × 6 m chung cạnh: nút v = 2·cột + hàng (0..5), đầu treo ở các nút có bit trong dau, nguồn cấp vào nút ng; sx, sy = ±1 lật gương
    static B HaiOVuong(int dau, int ng, double sx, double sy)
    {
        B b = new B(); int[][] o = { new int[] { 0, 1 }, new int[] { 2, 3 }, new int[] { 4, 5 }, new int[] { 0, 2 }, new int[] { 2, 4 }, new int[] { 1, 3 }, new int[] { 3, 5 } };
        foreach (int[] e in o) b.Ong(0, sx * 6 * (e[0] / 2), sy * 6 * (e[0] % 2), sx * 6 * (e[1] / 2), sy * 6 * (e[1] % 2), 80);
        for (int v = 0; v < 6; v++) if ((dau >> v & 1) == 1) b.Chuoi(0, sx * 6 * (v / 2), sy * 6 * (v % 2), 0.6 * sx, 0.8 * sy, new double[] { 1.5 }, new int[] { 25 }, null);
        double x = sx * 6 * (ng / 2), y = sy * 6 * (ng % 2); b.Ong(0, x, y, x - 2.4 * sx, y - 3.2 * sy, 100); b.Nguon(x - 2.4 * sx, y - 3.2 * sy, 0); return b;
    }
    static void VeNguoc(B b) { b.dq.Doan.Reverse(); b.dq.Dau.Reverse(); b.dq.Hong.Reverse(); }

    static void G9m(ThuKiem k)
    {
        // có cây S đi qua điểm cấp x và cây không qua x, dài bằng nhau ⇒ luôn lấy cây không qua x (loại 1), như vòng đơn
        string sai = "", guong = "";
        foreach (int[] c in new int[][] { new int[] { 6, 0 }, new int[] { 6, 3 }, new int[] { 7, 0 }, new int[] { 14, 3 }, new int[] { 18, 0 }, new int[] { 18, 3 }, new int[] { 19, 0 }, new int[] { 22, 0 }, new int[] { 22, 3 }, new int[] { 24, 2 }, new int[] { 26, 2 } })
        {
            double lon = 0, nho = double.PositiveInfinity;
            foreach (double sx in new double[] { 1, -1 })
                foreach (double sy in new double[] { 1, -1 })
                    foreach (bool nguoc in new bool[] { false, true })
                    {
                        B b = HaiOVuong(c[0], c[1], sx, sy); if (nguoc) VeNguoc(b);
                        MangOng m; KetQuaMang kq = Tinh(b, DvRv(null, false), out m); lon = Math.Max(lon, kq.PB); nho = Math.Min(nho, kq.PB);
                        if ((kq.Loi.Count > 0 || kq.NutKhoi.Count != 1 || kq.NutKhoi[0][3] != 1) && sai == "") sai = "đầu " + c[0] + " nguồn " + c[1] + " gương " + sx + "/" + sy + (nguoc ? " vẽ ngược" : "") + " " + Loi(kq);
                    }
            if (!(lon - nho <= 1e-12) && c[0] == 6) guong += c[1] + ": " + ThuKiem.In(nho) + " … " + ThuKiem.In(lon) + " ";
        }
        k.Dung("G9m hai cay S dai bang nhau: lay cay khong qua diem cap (nhu vong don)", sai == "", sai);
        k.Dung("G9m lat guong, ve nguoc: PB khong doi", guong == "", guong);
        int so = 0, khacNguon = 0; string khac = "";
        for (int hat = 0; hat < 700; hat++)
        {
            B b = MangNgau(hat), b2 = MangNgau(hat); if (b.dq.Dau.Count == 0) continue; VeNguoc(b2); double pLang = hat % 3 == 0 ? double.NaN : hat % 3 == 1 ? 0.6 : 0.05;
            MangOng m, m2; KetQuaMang k1 = Tinh(b, DvRv(double.IsNaN(pLang) ? null : HongRv(pLang), false), out m), k2 = Tinh(b2, DvRv(double.IsNaN(pLang) ? null : HongRv(pLang), false), out m2);
            if (m.NutNguon < 0 || m2.NutNguon < 0) continue;
            NutMang a = m.Nut[m.NutNguon], c = m2.Nut[m2.NutNguon]; if (Math.Abs(a.X - c.X) + Math.Abs(a.Y - c.Y) > 1e-6) { khacNguon++; continue; }     // nguồn đặt cách đều hai nút: không xác định
            if (k1.Loi.Count > 0 && k2.Loi.Count > 0) continue;
            so++; if ((k1.Loi.Count + k2.Loi.Count > 0 || Math.Abs(k1.PB / k2.PB - 1) > 1e-6 || Math.Abs(k1.Qbom / k2.Qbom - 1) > 1e-6) && khac == "") khac = "hạt " + hat + ": PB " + ThuKiem.In(k1.PB) + " / " + ThuKiem.In(k2.PB) + ", Qbom " + ThuKiem.In(k1.Qbom) + " / " + ThuKiem.In(k2.Qbom) + " " + Loi(k1) + Loi(k2);
        }
        k.Dung("G9m luoi ngau nhien: ve nguoc thu tu => PB, Q bom khong doi", khac == "" && so > 350 && khacNguon < 30, khac + " (" + so + " mang, nguon khac " + khacNguon + ")");
    }

    // ===================== G9n hai đường tới bơm, họng riêng nhiều mạch, từng tủ một trường hợp, cảnh báo, hoà khoảng cách (soát vòng 2, 22/12) =====================
    static void TuTen(B b, int tang, double x, double y, string ten) { HongTho t = new HongTho(); t.Handle = ten; t.Tang = tang; t.X = x; t.Y = y; b.dq.Hong.Add(t); }
    // tầng 1: ống chính dnChinh 40 m tới 3 nhánh × 4 đầu; tầng 2 (sàn +4 m, sát ống đứng): một nhánh 3 đầu
    static B HaiTangOd(int dnChinh, int dnTren)
    {
        B b = new B(); b.dq.Tang.Clear(); b.Tang(0, "1", 0, 3); b.Tang(1, "2", 4, 3);
        b.Ong(0, -5, 0, 0, 0, 100); b.Ong(0, 0, 0, 40, 0, dnChinh); b.Ong(0, 40, 0, 40, 6, dnChinh); b.Nguon(-5, 0, 0);
        foreach (double y in new double[] { 0, 3, 6 }) b.Chuoi(0, 40, y, 1, 0, new double[] { 1.5, 3, 3, 3 }, new int[] { 32, 32, 25, 25 }, null);
        b.Ong(1, 0, 0, 2, 0, dnTren); b.Chuoi(1, 2, 0, 1, 0, new double[] { 1.5, 3, 3 }, new int[] { 40, 32, 25 }, null);
        for (int t = 0; t < 2; t++) { OngDungTho o = new OngDungTho(); o.Handle = "OD_" + t; o.Tang = t; o.Ten = "OD1"; o.Dn = 100; b.dq.OngDung.Add(o); }
        return b;
    }
    static DauVaoMang DvTd(HongTl h, double smin, double qmin) { DauVaoMang dv = DvRv(h, false); dv.CachVung = "TuDong"; dv.Smin = smin; dv.Qmin = qmin; return dv; }

    // vòng 18 × 9 m, 5 nhánh × 3 đầu ở cạnh trên: cung vùng tính chạm vòng ở hai nút ⇒ hai vị trí nút n, Q_CT lệch nhau 1–3 %
    static B VongHaiN(int dnV)
    {
        B b = new B(); b.Ong(0, -5, 0, 0, 0, 80); b.Nguon(-5, 0, 0);
        b.Ong(0, 0, 0, 18, 0, dnV); b.Ong(0, 18, 0, 18, 9, dnV); b.Ong(0, 18, 9, 0, 9, dnV); b.Ong(0, 0, 9, 0, 0, dnV);
        for (int i = 0; i < 5; i++) b.Chuoi(0, 3 + 3 * i, 9, 0, 1, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 }, null);
        return b;
    }

    static void G9n(ThuKiem k)
    {
        MangOng m; KetQuaMang kq;
        // --- PB = max(đường đầu phun; đường họng), MỖI đường cộng 20 % tổn thất của chính nó ([KBT:41], B.3.13). Tủ ảo tại nguồn: đường họng không có tổn thất
        {
            KetQuaMang k0 = Tinh(MangHaiTu(-1), DvRv(HongRv(0.05), false), out m), k1 = Tinh(MangHaiTu(-1), DvRv(HongRv(0.16), false), out m), k2 = Tinh(MangHaiTu(-1), DvRv(HongRv(0.2), false), out m);
            k.Dung("G9n tu ao: tai nguon hong lon hon, ke 20 % thi duong dau phun lon hon", k1.Loi.Count == 0 && k1.PVT > k0.PNguon && !k1.HongThang, Loi(k1) + ThuKiem.In(k1.PVT) + " / " + ThuKiem.In(k0.PNguon));
            k.So("G9n tu ao: PB = duong dau phun", k1.PB, k0.PNguon + 0.2 * (k0.PNguon - k0.P1), 1e-9);
            k.So("G9n tu ao: P lang 0,2 => PB = P_VT", k2.PB, k2.PVT, 1e-9);
            DauVaoMang dv = DvRv(HongRv(0.16), false); kq = Tinh(MangHaiTu(-1), dv, out m); TrinhBayTl.DienSo(kq, m, dv, null); BuocTinh h = Buoc(kq, "So cột áp hai đường"), tt = Buoc(kq, "Tổn thất dọc đường");
            k.Dung("G9n thuyet minh so cot ap hai duong", h != null && h.ThaySo.Contains(SoVn.Viet(k0.PB, 4)) && h.ThaySo.Contains(SoVn.Viet(kq.PVT, 4)) && h.KetQua.Contains("đầu phun"), h == null ? "" : h.ThaySo + " => " + h.KetQua);
            k.Dung("G9n thuyet minh: so thay vao ton that doc duong khop", tt != null && tt.ThaySo.Contains(SoVn.Viet(kq.PJ, 5)) && Math.Abs(kq.PJ - kq.P1 - kq.PDD1 - kq.PDD2) <= 1e-9, tt == null ? "" : tt.ThaySo);
        }
        // cùng mạng, P lăng tăng dần: PB không giảm và không tăng nhanh hơn P lăng (so ở nút mà bỏ 20 % của đường kia ⇒ nhảy bậc tới 9 %)
        {
            string sai = ""; int so = 0, thang = 0; double[] pl = { 0.02, 0.05, 0.1, 0.15, 0.2, 0.3, 0.6 };
            for (int hat = 0; hat < 400; hat++)
            {
                B b = MangNgau(hat); if (b.dq.Dau.Count == 0) continue; double truoc = double.NaN;
                for (int i = 0; i < pl.Length; i++)
                {
                    kq = Tinh(MangNgau(hat), DvRv(HongRv(pl[i]), hat % 4 == 3), out m); if (kq.Loi.Count > 0) break; so++; if (kq.HongThang) thang++;
                    if (i > 0 && !(kq.PB >= truoc - 1e-9 && kq.PB - truoc <= pl[i] - pl[i - 1] + 1e-9) && sai == "") sai = "hạt " + hat + " P lăng " + pl[i - 1] + " → " + pl[i] + ": PB " + ThuKiem.In(truoc) + " → " + ThuKiem.In(kq.PB);
                    truoc = kq.PB;
                }
            }
            k.Dung("G9n P lang tang dan: PB lien tuc, khong giam (" + so + " luot, " + thang + " hong quyet dinh)", sai == "" && so > 1500 && thang > 500, sai);
        }
        // K6: tủ rẽ trên trục (ngoài vùng) quyết định cột áp ⇒ áp đầu cũng tăng, hai cách giải cùng kết luận
        foreach (bool gm in new bool[] { false, true })
        {
            DauVaoMang dv = DvRv(HongRv(1.1), false); B b = MangHaiTu(-1); TuTen(b, 0, 5, 0.3, "TU1"); kq = Tinh(b, dv, out m); if (gm) kq = ToanMang(m, dv); if (kq.Loi.Count == 0) TrinhBayTl.DienSo(kq, m, dv, null);
            PhepKiem k6 = kq.Loi.Count == 0 ? Kiem(kq, "K6") : null;
            k.Dung("G9n K6 ho tren truc quyet dinh, " + (gm ? "giai mang" : "cay"), k6 != null && kq.HongThang && k6.Muc == MucDat.KhongDat, Loi(kq) + (k6 == null ? "" : k6.GiaTri));
        }

        // --- họng RIÊNG, mỗi tầng một mạch: tủ bất lợi theo PB_VT (kể cao độ nguồn mạch và 20 %), không theo R_c
        {
            double[] pb = new double[3]; string tu = "";
            for (int c = 0; c < 3; c++)
            {
                B b = new B(); b.dq.Tang.Clear(); b.Tang(0, "1", 0, 3); b.Tang(1, "2", 20, 3);
                b.Ong(0, 0, 0, 10, 0, 100); b.Chuoi(0, 10, 0, 1, 0, new double[] { 1.5, 3, 3 }, new int[] { 40, 32, 25 }, null); b.Nguon(0, 0, 0);
                if (c != 1) { b.Ong(0, 0, 20, 32, 20, 50); TuTen(b, 0, 32, 20, "TU_T1"); }
                if (c != 0) { b.Ong(1, 0, 20, 30, 20, 50); TuTen(b, 1, 30, 20, "TU_T2"); }
                HongTl h = HongRv(0.2); h.Rieng = true; kq = Tinh(b, DvRv(h, false), out m); if (kq.Loi.Count > 0) { k.Loi("G9n hong rieng", Loi(kq)); return; }
                pb[c] = kq.PB; if (c == 2) tu = m.Nut[kq.TuHong].Handle;
            }
            double ma = 30 / (100 * 135.0) * 2.6 * 2.6;            // 30 m DN50; van thấp hơn tim ống 1,8 m
            k.So("G9n hong rieng: chi tu tang 2, tay", pb[1], 0.2 + 0.012 * 2.6 * 2.6 * 20 / 100 + 1.2 * ma + (20 + 1.2) / 100, 2e-3);
            k.Dung("G9n hong rieng nhieu mach: PB = mach nang nhat", tu == "TU_T2" && Math.Abs(pb[2] - Math.Max(pb[0], pb[1])) <= 1e-12, tu + " " + ThuKiem.In(pb[0]) + " / " + ThuKiem.In(pb[1]) + " / " + ThuKiem.In(pb[2]));
        }

        // --- cảnh báo Bảng B.2 của ống (DN200 chỉ có ở loại hàn điện) còn nguyên dù ống được tra lần đầu trong phương án đã bỏ
        {
            B b = new B(); b.Ong(0, 0, 0, 40, 0, 200); b.Ong(0, 40, 0, 40, 6, 65); b.Nguon(0, 0, 0);
            foreach (double y in new double[] { 0, 3, 6 }) b.Chuoi(0, 40, y, 1, 0, new double[] { 1.5, 3, 3, 3 }, new int[] { 40, 32, 32, 25 }, null);
            kq = Tinh(b, DvTd(null, 50, 9), out m); k.Dung("G9n canh bao ong DN200, vung tu dong phai them dau", kq.Loi.Count == 0 && kq.N > 6 && CoChu(kq.CanhBao, "DN200"), Loi(kq) + kq.N + " " + string.Join(" | ", kq.CanhBao.ToArray()));
            b = MangHaiTu(2); foreach (DoanTho d in b.dq.Doan) if (Math.Abs(d.Y1 - 3.5) + Math.Abs(d.Y2 - 3.5) + Math.Abs(d.X1 - 40) < 1e-9) d.Dn = 200;
            kq = Tinh(b, DvRv(HongRv(0.05), false), out m); k.Dung("G9n canh bao ong DN200, hai tu", kq.Loi.Count == 0 && CoChu(kq.CanhBao, "DN200"), Loi(kq) + string.Join(" | ", kq.CanhBao.ToArray()));
        }
        // --- vùng (a) đo được bước nhánh, (b) không: chọn (a) thì không kèm cảnh báo "tạm 3 m" của (b); chọn (b) thì có. (b) PB lớn hơn mà (a) cần Q lớn hơn ⇒ bơm, bể theo (a)
        {
            DauVaoMang dv = DvTd(null, 60, 5); dv.Q1 = double.NaN; kq = Tinh(HaiTangOd(65, 50), dv, out m);
            k.Dung("G9n chon (a): khong lan canh bao cua (b)", kq.Loi.Count == 0 && m.Nut[kq.DauChuDao].Tang == 0 && !CoChu(kq.CanhBao, "tạm 3 m"), Loi(kq) + string.Join(" | ", kq.CanhBao.ToArray()));
            dv = DvTd(null, 60, 5); dv.Q1 = double.NaN; kq = Tinh(HaiTangOd(100, 25), dv, out m); double qa = 0; foreach (string s in kq.PhuongAnDauChuDao) if (s.StartsWith("(a)") || s.StartsWith("(c)")) qa = Math.Max(qa, SoVn.DocSoNhap(s.Substring(s.IndexOf("Qbom = ") + 7).Replace(" l/s", "")));
            k.Dung("G9n chon (b): con canh bao cua (b), Qbom va be theo phuong an Q lon nhat", kq.Loi.Count == 0 && m.Nut[kq.DauChuDao].Tang == 1 && CoChu(kq.CanhBao, "tạm 3 m") && kq.Qbom > 1.5 * kq.Qct && Math.Abs(kq.Qbom - qa) <= 6e-4 && Math.Abs(kq.WBe - 3.6 * kq.Qbom) <= 1e-9,
                Loi(kq) + ThuKiem.In(kq.Qbom) + " / " + ThuKiem.In(qa) + " W " + ThuKiem.In(kq.WBe) + " " + string.Join(" | ", kq.CanhBao.ToArray()));
            if (kq.Loi.Count == 0) TrinhBayTl.DienSo(kq, m, dv, null); BuocTinh qb = kq.Loi.Count == 0 ? Buoc(kq, "Lưu lượng bơm") : null;
            k.Dung("G9n chon (b): thuyet minh noi Qbom lay cua phuong an khac", qb != null && qb.ThaySo.Contains("phương án khác") && qb.KetQua == SoVn.Viet(kq.Qbom, 3), qb == null ? "" : qb.ThaySo);
            B b = HaiTangOd(100, 25); foreach (DoanTho d in b.dq.Doan) if (d.Tang == 1 && d.X2 > 9) d.Dn = 0;      // đoạn giữa hai đầu cuối: không suy được từ ống kề
            kq = Tinh(b, DvTd(null, 60, 5), out m); k.Dung("G9n (b) thieu DN: bao loi, khong lang le lay (a)", kq.Loi.Count == 1 && Loi(kq).Contains("thiếu DN") && Loi(kq).Contains("(b)"), Loi(kq) + ThuKiem.In(kq.PB));
        }

        // --- mỗi tủ là một trường hợp tính đủ (vùng tự động: vùng riêng) ⇒ PB, Qbom = lớn nhất khi chỉ vẽ từng tủ; hết đầu mà chưa đủ Q_yc cũng vậy
        {
            string sai = ""; int so = 0;
            for (int hat = 0; hat < 900; hat++)
            {
                B b = MangNgau(hat); if (b.dq.Dau.Count < 3 || b.dq.Hong.Count < 2) continue; DauVaoMang dv = DvTd(HongRv(hat % 2 == 0 ? 0.6 : 0.05), 6 + 6 * (hat % 3), hat % 7 == 0 ? 99 : 2.5 + 1.3 * (hat % 5)); if (hat % 4 != 0) dv.Q1 = double.NaN;
                kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) continue; double[] tung = TungTu(m, dv); if (tung == null) continue; so++;
                if ((Math.Abs(kq.PB - tung[0]) > 1e-9 || Math.Abs(kq.Qbom - tung[1]) > 1e-9) && sai == "") sai = "hạt " + hat + ": PB " + ThuKiem.In(kq.PB) + " / " + ThuKiem.In(tung[0]) + ", Qbom " + ThuKiem.In(kq.Qbom) + " / " + ThuKiem.In(tung[1]);
            }
            k.Dung("G9n vung tu dong, " + so + " mang hai tu: PB, Qbom = lon nhat cua tung tu", sai == "" && so > 150, sai);
            foreach (bool td in new bool[] { false, true })
            {
                double[] pb = new double[3]; string dong = ""; for (int c = 0; c < 3; c++) { DauVaoMang dv = DvTd(HongRv(0.15), 6, 999); if (!td) dv.CachVung = "DaGiac"; kq = Tinh(MangHaiTu(c), dv, out m); pb[c] = kq.PB; dong = string.Join(" | ", kq.PhuongAnDauChuDao.ToArray()); }
                k.Dung("G9n het dau ma Q_CT < Q_yc, hai tu, " + (td ? "tu dong" : "da giac"), kq.N == 12 && kq.Qct < kq.Qyc && Math.Abs(pb[2] - Math.Max(pb[0], pb[1])) <= 1e-12 && dong.Contains("Tủ họng bất lợi"), Loi(kq) + kq.N + " " + ThuKiem.In(pb[2]) + " " + dong);
            }
        }
        // --- hai vị trí nút n (B.2.12): vùng tự động chỉ nhận số đầu mà CẢ HAI vị trí đủ Q_yc ⇒ số đầu không theo P lăng, PB không giảm khi P lăng tăng
        {
            string sai = ""; double[] pl = { 0.02, 0.1, 0.15, 0.2, 0.3, 0.6 };
            foreach (double[] c in new double[][] { new double[] { 50, 12.7 }, new double[] { 65, 12.4 }, new double[] { 40, 7.4 } })
            {
                int n0 = 0; double truoc = double.NaN;
                for (int i = 0; i < pl.Length; i++)
                {
                    B b = VongHaiN((int)c[0]); TuTen(b, 0, 10, 9.3, "TU1"); kq = Tinh(b, DvTd(HongRv(pl[i]), 12, c[1]), out m);
                    if (sai == "" && (kq.Loi.Count > 0 || kq.CachGiai != "b212" || (i > 0 && (kq.N != n0 || !(kq.PB >= truoc - 1e-9 && kq.PB - truoc <= pl[i] - pl[i - 1] + 1e-9))))) sai = "DN" + c[0] + " P lăng " + pl[i] + ": " + n0 + " → " + kq.N + " đầu, PB " + ThuKiem.In(truoc) + " → " + ThuKiem.In(kq.PB) + Loi(kq);
                    n0 = kq.N; truoc = kq.PB;
                }
            }
            k.Dung("G9n hai vi tri nut n, vung tu dong: so dau khong doi theo P lang", sai == "", sai);
            // họng RIÊNG quyết định PB ⇒ vùng, Q_CT, PB_sp vẫn là của mạng không họng (người dùng tách bơm sẽ lấy PB_sp)
            sai = "";
            foreach (double[] c in new double[][] { new double[] { 40, 5.8 }, new double[] { 40, 7.4 }, new double[] { 50, 10 }, new double[] { 65, 11.4 } })
                foreach (bool td in new bool[] { false, true })
                {
                    HongTl h = HongRv(1); h.Rieng = true; DauVaoMang d0 = DvTd(null, 12, c[1]), d1 = DvTd(h, 12, c[1]); if (!td) { d0.CachVung = d1.CachVung = "DaGiac"; d0.DaGiac = d1.DaGiac = new List<double[]> { new double[] { 2, 8 }, new double[] { 10, 8 }, new double[] { 10, 20 }, new double[] { 2, 20 } }; }
                    B b = VongHaiN((int)c[0]); b.Ong(0, 40, 20, 60, 20, 50); TuTen(b, 0, 60, 20, "TR"); KetQuaMang k0 = Tinh(VongHaiN((int)c[0]), d0, out m); kq = Tinh(b, d1, out m);
                    if (sai == "" && (k0.Loi.Count + kq.Loi.Count > 0 || kq.PB <= kq.PBSp || kq.N != k0.N || kq.PBSp != k0.PB || kq.Qct != k0.Qct)) sai = "DN" + c[0] + (td ? " tự động " : " đa giác ") + kq.N + " / " + k0.N + " đầu, PB_sp " + ThuKiem.In(kq.PBSp) + " / " + ThuKiem.In(k0.PB) + Loi(kq) + Loi(k0);
                }
            k.Dung("G9n hong rieng quyet dinh: PB_sp, vung nhu mang khong hong", sai == "", sai);
        }
        // nhiều hơn 6 tủ: ghi chú xếp PB giảm dần, tủ được chọn đứng đầu, luôn có tủ cho Qbom lớn nhất
        {
            B b = MangHaiTu(0); for (int i = 0; i < 7; i++) { b.Ong(0, 5 + 4 * i, 0, 5 + 4 * i, -90 - 2 * i, 50); TuTen(b, 0, 5 + 4 * i, -90 - 2 * i, "TUB" + i); }
            kq = Tinh(b, DvRv(HongRv(0.6), false), out m); string g = kq.PhuongAnDauChuDao.Find(delegate(string s) { return s.StartsWith("Tủ họng bất lợi"); }) ?? ""; List<double> ds = new List<double>();
            for (int i = g.IndexOf("PB = "); i >= 0; i = g.IndexOf("PB = ", i + 1)) ds.Add(SoVn.DocSoNhap(g.Substring(i + 5, g.IndexOf(" MPa", i) - i - 5)));
            bool giam = ds.Count == 7; for (int i = 1; i < ds.Count; i++) if (ds[i] > ds[i - 1]) giam = false;
            k.Dung("G9n 8 tu: ghi chu xep PB giam dan, du tu Qbom lon nhat", kq.Loi.Count == 0 && giam && Math.Abs(ds[0] - kq.PB) <= 6e-5 && g.IndexOf(m.Nut[kq.TuHong].Handle) < g.IndexOf("PB = ") && g.Contains(SoVn.Viet(kq.Qbom, 3)) && g.Contains("TUA") && g.Contains("1 tủ còn lại"), Loi(kq) + g);
        }

        // --- hai quãng ống dài bằng nhau nhưng khác nhau ở 1e-13 m do số thực: chọn theo toạ độ, không theo chiều vẽ. Ba hàng × 6 đầu, nhánh một nét, nhánh dưới DN25
        {
            int khac = 0; string vd = "";
            foreach (double goc in new double[] { 0, 30 })
                for (int g = 0; g < 200; g++)
                {
                    double[] pb = new double[4];
                    for (int l = 0; l < 4; l++)
                    {
                        double c = Math.Cos(goc * Math.PI / 180), s = Math.Sin(goc * Math.PI / 180), gx = 137.0 * g, gy = 91.0 * g; B b = new B();
                        Func<double, double, double[]> q = delegate(double x, double y) { return new double[] { (gx + (x * c - y * s) * 1000) * 0.001, (gy + (x * s + y * c) * 1000) * 0.001 }; };
                        Action<double, double, double, double, int, bool> ong = delegate(double x1, double y1, double x2, double y2, int dn, bool dao) { double[] a = q(x1, y1), d = q(x2, y2); if (dao) b.Ong(0, d[0], d[1], a[0], a[1], dn); else b.Ong(0, a[0], a[1], d[0], d[1], dn); };
                        for (int i = 0; i < 3; i++)
                        {
                            ong(3.2 * i, 0, 3.2 * i, 7.6, 32, (l & 1) == 1); ong(3.2 * i, 0, 3.2 * i, -7.6, 25, (l & 2) == 2);
                            foreach (double y in new double[] { 1.5, 4.5, 7.5, -1.5, -4.5, -7.5 }) { double[] p = q(3.2 * i, y); b.Dau(0, p[0], p[1]); }
                        }
                        ong(0, 0, 20, 0, 65, false); double[] ng = q(20, 0); b.Nguon(ng[0], ng[1], 0); kq = Tinh(b, DvTd(null, 60, 1), out m); pb[l] = kq.PB;
                        if (kq.Loi.Count > 0) { k.Loi("G9n hoa khoang cach", Loi(kq)); return; }
                        if (l > 0 && Math.Abs(pb[l] / pb[0] - 1) > 1e-7) { khac++; if (vd == "") vd = "xoay " + goc + " vị trí " + g + ": " + ThuKiem.In(pb[0]) + " / " + ThuKiem.In(pb[l]); }
                    }
                }
            k.Dung("G9n nhanh ve nguoc chieu, nha xoay 30 do: PB khong doi", khac == 0, khac + " lần đổi; " + vd);
        }
        // Stt đúng bằng S (10 ô 3 × 4 = 120 m²), nhà xoay 30° ở toạ độ VN2000: nhiễu 1e-9 m² không làm thêm đầu, K3 đạt
        {
            string sai = ""; double c = Math.Cos(Math.PI / 6), s = Math.Sin(Math.PI / 6);
            for (int g = 0; g < 60; g++)
            {
                B b = new B(); Func<double, double, double[]> q = delegate(double x, double y) { return new double[] { (1200345678 + 137.0 * g + (x * c - y * s) * 1000) * 0.001, (589123456 + 91.0 * g + (x * s + y * c) * 1000) * 0.001 }; };
                Action<double, double, double, double, int> ong = delegate(double x1, double y1, double x2, double y2, int dn) { double[] a = q(x1, y1), d = q(x2, y2); b.Ong(0, a[0], a[1], d[0], d[1], dn); };
                ong(0, 0, 24, 0, 80); double[] ng = q(24, 0); b.Nguon(ng[0], ng[1], 0);
                for (int i = 0; i < 4; i++) foreach (double h in new double[] { 1, -1 }) { ong(4 * i, 0, 4 * i, 4.5 * h, 32); foreach (double y in new double[] { 1.5, 4.5 }) { double[] p = q(4 * i, y * h); b.Dau(0, p[0], p[1]); } }
                DauVaoMang dv = DvTd(null, 120, 1); kq = Tinh(b, dv, out m); if (kq.Loi.Count == 0) TrinhBayTl.DienSo(kq, m, dv, null);
                if ((kq.Loi.Count > 0 || kq.N != 10 || Kiem(kq, "K3").Muc != MucDat.Dat) && sai == "") sai = "g = " + g + ": n = " + kq.N + " Stt = " + kq.Stt.ToString("R", CultureInfo.InvariantCulture) + " " + Loi(kq);
            }
            k.Dung("G9n Stt = S o toa do lon: n = 10, K3 dat", sai == "", sai);
        }
        // tủ cách đều hai ống ở góc; hai đầu ống hở như nhau để làm nguồn; hai nửa vòng DN40 / DN100 dài bằng nhau: vẽ ngược thứ tự, lật gương cùng kết quả
        {
            double[] g1 = new double[2], g2 = new double[2]; string cb = ""; List<string> k14 = new List<string>();
            for (int l = 0; l < 2; l++)
            {
                B b = new B(); b.Ong(0, 0, 0, 20, 0, 50); b.Ong(0, 0, 0, 0, 20, 100); b.Chuoi(0, 20, 0, 1, 0, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 }, null); b.Nguon(0, 20, 0); TuTen(b, 0, 0.5, 0.5, "TU1");
                if (l == 1) VeNguoc(b); g1[l] = Tinh(b, DvRv(HongRv(0.2), false), out m).PB;
                b = new B(); b.Ong(0, 0, 0, 10, 0, 80); b.Ong(0, 10, 0, 50, 0, 80); b.Chuoi(0, 10, 0, 0, 1, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 }, null);
                if (l == 1) VeNguoc(b); kq = Tinh(b, DvRv(null, false), out m); g2[l] = kq.PB; cb = string.Join(" | ", m.CanhBao.ToArray());
            }
            k.Dung("G9n tu cach deu hai ong: ve nguoc PB khong doi", g1[0] > 0 && Math.Abs(g1[0] - g1[1]) <= 1e-12, ThuKiem.In(g1[0]) + " / " + ThuKiem.In(g1[1]));
            k.Dung("G9n nguon tu chon, hai dau ho nhu nhau: ve nguoc PB khong doi, co canh bao", g2[0] > 0 && Math.Abs(g2[0] - g2[1]) <= 1e-12 && cb.Contains("đầu ống hở"), ThuKiem.In(g2[0]) + " / " + ThuKiem.In(g2[1]) + " " + cb);
            foreach (double sx in new double[] { 1, -1 })
            {
                B b = new B(); b.Ong(0, 0, 0, -10 * sx, 0, 40); b.Ong(0, -10 * sx, 0, -10 * sx, 10, 40); b.Ong(0, 0, 0, 10 * sx, 0, 100); b.Ong(0, 10 * sx, 0, 10 * sx, 10, 100); b.Ong(0, -10 * sx, 10, 0, 10, 40); b.Ong(0, 0, 10, 10 * sx, 10, 100);
                b.Ong(0, 0, 10, 0, 15, 100); b.Nguon(0, 15, 0); b.Chuoi(0, 5 * sx, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null); TuTen(b, 0, 0, -0.3, "TU1");
                DauVaoMang dv = DvRv(HongRv(0.6), false); kq = Tinh(b, dv, out m); if (kq.Loi.Count == 0) TrinhBayTl.DienSo(kq, m, dv, null); PhepKiem p = kq.Loi.Count == 0 ? Kiem(kq, "K14") : null; k14.Add(p == null ? Loi(kq) : p.GiaTri);
            }
            k.Dung("G9n K14 hai phia dai bang nhau, lat guong: DN40", k14[0] == "TU1: DN40" && k14[1] == "TU1: DN40", string.Join(" / ", k14.ToArray()));
        }
        // K14: tủ rẽ ngay tại nguồn ⇒ không xét; nhánh tủ dài 0 (tim ống đúng cao độ van) không phải ống sprinkler
        {
            B b = MangHaiTu(-1); b.Ong(0, 0, 0, 0, -5, 50); TuTen(b, 0, 0, -5, "TU1"); DauVaoMang dv = DvRv(HongRv(0.6), false); kq = Tinh(b, dv, out m); if (kq.Loi.Count == 0) TrinhBayTl.DienSo(kq, m, dv, null);
            k.Dung("G9n K14 tu re ngay tai nguon: khong xet", kq.Loi.Count == 0 && kq.DnTu.Count == 0 && Kiem(kq, "K14") == null, Loi(kq));
            b = MangHaiTu(-1); b.dq.Tang.Clear(); b.Tang(0, "1", 0, 1.2); TuTen(b, 0, 20, 0, "TU1"); dv = DvRv(HongRv(0.6), false); kq = Tinh(b, dv, out m); if (kq.Loi.Count == 0) TrinhBayTl.DienSo(kq, m, dv, null);
            PhepKiem p = kq.Loi.Count == 0 ? Kiem(kq, "K14") : null; k.Dung("G9n K14 nhanh tu dai 0: DN100 cua ong chinh", p != null && p.GiaTri == "DN100", Loi(kq) + (p == null ? "" : p.GiaTri));
        }
    }

    // ===================== G9o > 4 khối hai vị trí nút n, xoay / dời bản vẽ, K6 họng riêng, cụm van, cao độ gốc lớn (soát vòng 3, 22/12) =====================
    // 6 vòng 6 × 6 m nối tiếp: {DN nửa dưới, cạnh phải trên, nóc phải, nóc trái, cạnh trái trên, ống nối vòng sau; nhánh đầu rẽ cách cạnh trái (m); DN từng đoạn nhánh}
    static B ChuoiVong6()
    {
        return ChuoiVong(21, 6.3, new int[] { 50, 50, 50, 50, 50, 65, 6, 25, 32, 25 }, new int[] { 50, 50, 65, 40, 65, 65, 3, 25, 32 }, new int[] { 50, 40, 32, 40, 32, 50, 3, 25 },
            new int[] { 50, 32, 40, 32, 40, 65, 3, 25, 32 }, new int[] { 65, 32, 32, 32, 32, 50, 6, 32, 32, 32 }, new int[] { 50, 50, 40, 40, 40, 0, 6, 25 });
    }
    static B ChuoiVong(double xTu, double yTu, params int[][] v)
    {
        B b = new B(); b.Ong(0, -3, 3, 0, 3, 65); b.Nguon(-3, 3, 0); TuTen(b, 0, xTu, yTu, "TU1");
        for (int i = 0; i < v.Length; i++)
        {
            double x = 9 * i; int[] d = v[i];
            b.Ong(0, x, 3, x, 0, d[0]); b.Ong(0, x, 0, x + 6, 0, d[0]); b.Ong(0, x + 6, 0, x + 6, 3, d[0]); b.Ong(0, x + 6, 3, x + 6, 6, d[1]);
            b.Ong(0, x + 6, 6, x + 3, 6, d[2]); b.Ong(0, x + 3, 6, x, 6, d[3]); b.Ong(0, x, 6, x, 3, d[4]);
            if (d[5] > 0) b.Ong(0, x + 6, 3, x + 9, 3, d[5]);
            double[] l = new double[d.Length - 7]; int[] dn = new int[l.Length]; for (int t = 0; t < l.Length; t++) { l[t] = t == 0 ? 1.5 : 3; dn[t] = d[7 + t]; }
            b.Chuoi(0, x + d[6], 6, 0, 1, l, dn, null);
        }
        return b;
    }

    static void G9o(ThuKiem k)
    {
        MangOng m; KetQuaMang kq;
        // --- hơn 4 khối có hai vị trí nút n ⇒ thử lần lượt: leo theo PB chung thì tổ hợp đã thử, số đầu của vùng đổi theo P lăng (10 đầu ở 0,02; 11 đầu ở 0,8)
        {
            int[] n = new int[2]; string[] th = new string[2];
            for (int i = 0; i < 2; i++)
            {
                kq = Tinh(ChuoiVong6(), DvTd(HongRv(i == 0 ? 0.02 : 0.8), 6, 20.6965), out m); if (kq.Loi.Count > 0) { k.Loi("G9o chuoi 6 vong", Loi(kq)); return; }
                List<string> ds = new List<string>(); foreach (string s in kq.PhuongAnDauChuDao) if (s.StartsWith("Nút n")) ds.Add(s.Substring(s.IndexOf("Qbom")).Split(' ')[2]);
                ds.Sort(string.CompareOrdinal); n[i] = kq.N; th[i] = string.Join(" ", ds.ToArray());
            }
            k.Dung("G9o chuoi 6 vong: to hop da thu, so dau cua vung khong theo P lang, bang khi thu het 32 to hop (12 dau)", n[0] == 12 && n[1] == 12 && th[0] == th[1] && th[0].Split(' ').Length >= 6, n[0] + " / " + n[1] + " | " + th[0] + " | " + th[1]);
            DauVaoMang dv = DvTd(HongRv(0.02), 9999, 0.01); dv.ApDungCt5 = false;       // tủ ở ống vào: chỉ lượt leo theo đường họng mới gặp tổ hợp có Qbom lớn nhất
            kq = Tinh(ChuoiVong(-1, 3.3, new int[] { 65, 40, 32, 40, 32, 50, 3, 32 }, new int[] { 65, 65, 65, 65, 65, 65, 6, 25, 25, 25 }, new int[] { 40, 65, 32, 50, 32, 50, 3, 32, 32 },
                new int[] { 32, 50, 50, 50, 50, 65, 6, 32 }, new int[] { 32, 40, 40, 40, 40, 65, 6, 32 }, new int[] { 32, 40, 50, 50, 50, 0, 6, 32 }), dv, out m);
            k.So("G9o chuoi 6 vong: Q bom lon nhat = khi thu het 32 to hop", kq.Qbom, 17.19907881, 1e-6);
        }
        // --- xoay, dời, lật bản vẽ (toạ độ cỡ VN2000) không đổi kết quả: khối nhiều vòng có hai cung dài bằng nhau, một bên DN50, một bên DN100 (lệch 9 %); đầu cách đều 8450/8 mm (mép làm tròn 0,1 mm)
        {
            Dictionary<string, int> cung = new Dictionary<string, int>(), c07 = new Dictionary<string, int>();
            for (int g = 0; g < 60; g++)
            {
                double c = Math.Cos(Math.PI * g / 180), s = Math.Sin(Math.PI * g / 180); int lat = g % 2 == 0 ? 1 : -1; B b = new B();
                Func<double, double, double[]> q = delegate(double x, double y) { x *= lat; return new double[] { (1200345678 + 137.0 * g + (x * c - y * s) * 1000) * 0.001, (589123456 + 91.0 * g + (x * s + y * c) * 1000) * 0.001 }; };
                Action<double, double, double, double, int> ong = delegate(double x1, double y1, double x2, double y2, int dn) { double[] a = q(x1, y1), d = q(x2, y2); b.Ong(0, a[0], a[1], d[0], d[1], dn); };
                Action<double, double> dau = delegate(double x, double y) { double[] a = q(x, y); b.Dau(0, a[0], a[1]); };
                foreach (int h in new int[] { -1, 1 }) { int dn = h < 0 ? 50 : 100; ong(0, 0, 6 * h, 0, dn); ong(6 * h, 0, 6 * h, 6, dn); ong(6 * h, 6, 6 * h, 12, dn); ong(6 * h, 12, 0, 12, dn); ong(6 * h, 6, 0, 6, dn); }
                ong(0, 0, 0, -5, 100); double[] ng = q(0, -5); b.Nguon(ng[0], ng[1], 0);
                ong(0, 6, 0, 8, 32); dau(0, 8); ong(0, 12, 0, 13.5, 32); dau(0, 13.5); ong(0, 13.5, 0, 16.5, 25); dau(0, 16.5);
                kq = Tinh(b, DvRv(null, false), out m); cung[Loi(kq) + kq.PB.ToString("0.00000")] = 1;

                c = Math.Cos(Math.PI / 6); s = Math.Sin(Math.PI / 6); lat = 1;      // hai bên chỉ khác DN: hoà ⇒ theo toạ độ, nên ca này chỉ dời, không xoay
                b = new B(); ng = q(0, 0); b.Nguon(ng[0], ng[1], 0); ong(0, 0, 17, 0, 80); ong(17, 0, 20, 0, 50);
                for (int i = 0; i < 3; i++) { ong(20, i == 0 ? 0 : 3 * i - 1.5, 20, 1.5 + 3 * i, 32); dau(20, 1.5 + 3 * i); }
                foreach (int h in new int[] { -1, 1 }) { ong(17, 0, 17, h * 1.05625, h > 0 ? 20 : 40); dau(17, h * 1.05625); ong(17, h * 1.05625, 17, h * 4.05625, h > 0 ? 20 : 40); dau(17, h * 4.05625); }
                kq = Tinh(b, DvTd(null, 34, 1), out m); c07[Loi(kq) + kq.N + " " + kq.PB.ToString("0.00000")] = 1;
            }
            k.Dung("G9o xoay, lat ban ve: khoi nhieu vong chon cung nhu nhau", cung.Count == 1, string.Join(" | ", new List<string>(cung.Keys).ToArray()));
            k.Dung("G9o doi ban ve: dau cach deu 8450/8 mm khong lat thu tu C07", c07.Count == 1, string.Join(" | ", new List<string>(c07.Keys).ToArray()));
        }
        // --- họng RIÊNG cùng bơm quyết định cột áp ⇒ đầu phun cũng chịu áp đó (K6)
        {
            B b = MangHaiTu(-1); b.Ong(0, 100, 0, 110, 0, 50); TuTen(b, 0, 110, 0, "TR"); HongTl h = HongRv(1.1); h.Rieng = true; DauVaoMang dv = DvRv(h, false);
            kq = Tinh(b, dv, out m); if (kq.Loi.Count == 0) TrinhBayTl.DienSo(kq, m, dv, null); PhepKiem k6 = kq.Loi.Count == 0 ? Kiem(kq, "K6") : null;
            k.Dung("G9o K6 hong rieng cung bom quyet dinh", k6 != null && kq.PB > kq.PBSp && k6.Muc == MucDat.KhongDat, Loi(kq) + (k6 == null ? "" : k6.GiaTri));
        }
        // --- van báo động + công tắc dòng chảy liền nhau là một cụm: không cảnh báo; hai cụm cách xa thì có
        foreach (double x in new double[] { 0, 0.6, 12 })
        {
            B b = MangHaiTu(-1); b.dq.Nguon = null; b.dq.UngVienNguon.Clear(); b.dq.UngVienNguon.Add(new double[] { 0, 0, 0 }); b.dq.UngVienNguon.Add(new double[] { x, 0, 0 });
            kq = Tinh(b, DvRv(null, false), out m); k.Dung("G9o hai block cum van cach " + x + " m", kq.Loi.Count == 0 && CoChu(m.CanhBao, "cụm van như nhau") == (x > 3), Loi(kq) + string.Join(" | ", m.CanhBao.ToArray()));
        }
        // --- khai họng RIÊNG mà tủ vẽ trên ống sprinkler (PB thấp hơn thật) ⇒ cảnh báo; tủ có ống riêng tách từ nguồn thì không. Tủ rời nguồn không bị bỏ im lặng
        {
            HongTl h = HongRv(0.2); h.Rieng = true; kq = Tinh(MangHaiTu(2), DvRv(h, false), out m); string cb = kq.CanhBao.Find(delegate(string s) { return s.StartsWith("Khai mạch họng RIÊNG"); }) ?? "";
            k.Dung("G9o khai rieng, tu tren ong sprinkler: canh bao ca hai tu", cb.Contains("2 tủ") && cb.Contains("TUA") && cb.Contains("TUB"), Loi(kq) + string.Join(" | ", kq.CanhBao.ToArray()));
            B b = MangHaiTu(-1); b.Ong(0, 0, 0, 0, -30, 50); TuTen(b, 0, 0, -30, "TR"); kq = Tinh(b, DvRv(h, false), out m);
            k.Dung("G9o khai rieng, ong hong tach tu nguon: khong canh bao", kq.Loi.Count == 0 && m.Nut[kq.TuHong].Handle == "TR" && !CoChu(kq.CanhBao, "Khai mạch họng RIÊNG"), Loi(kq) + string.Join(" | ", kq.CanhBao.ToArray()));
            foreach (bool roi in new bool[] { false, true })
            {
                b = MangHaiTu(0); if (roi) { b.Ong(0, 100, 50, 110, 50, 50); TuTen(b, 0, 110, 50, "TROI"); } kq = Tinh(b, DvRv(HongRv(0.2), false), out m); cb = kq.CanhBao.Find(delegate(string s) { return s.Contains("KHÔNG được tính"); }) ?? "";
                k.Dung("G9o tu roi nguon: " + (roi ? "canh bao" : "khong co thi khong bao"), kq.Loi.Count == 0 && (roi ? cb.StartsWith("1 tủ họng") && cb.Contains("TROI") : cb == ""), Loi(kq) + string.Join(" | ", kq.CanhBao.ToArray()));
            }
        }
        // --- cao độ gốc lớn (Đà Lạt 1500 m), giải mạng có đoạn Q ≈ 0: từng báo "lỗi nội bộ: cân bằng khối lượng lệch 1E-9"; kết quả như đặt gốc 0
        {
            string sai = ""; double lech = 0; int so = 0;
            for (int hat = 0; hat < 300; hat++)
            {
                double[] pb = new double[2];
                for (int i = 0; i < 2; i++)
                {
                    B b = MangNgau(hat); foreach (TangQuet t in b.dq.Tang) t.CaoSan += i * 1500; DauVaoMang dv = DvRv(null, true); dv.ZBom += i * 1500; dv.ZNuoc += i * 1500;
                    kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) { if (i == 1 || Loi(kq).Contains("lỗi nội bộ")) { if (sai == "") sai = "hạt " + hat + " " + Loi(kq); } break; }
                    pb[i] = kq.PB; if (i == 1) { so++; lech = Math.Max(lech, Math.Abs(pb[1] - pb[0])); }
                }
            }
            k.Dung("G9o cao do goc 1500 m, giai mang " + so + " mang", sai == "" && so > 200 && lech <= 1e-7, sai + " lech " + lech.ToString("E1"));
        }
    }

    // ===== G9p: soát đột biến 22/12 — mỗi ca giữ một dòng mã mà bộ thử trước đó không thấy khi hỏng =====
    // toạ độ cỡ VN2000, xoay 30°, mỗi g dời một ít ⇒ nhiễu số thực khác nhau
    static Func<double, double, double[]> Xoay30(int g)
    {
        double c = Math.Cos(Math.PI / 6), s = Math.Sin(Math.PI / 6);
        return delegate(double x, double y) { return new double[] { (1200345678 + 137.0 * g + (x * c - y * s) * 1000) * 0.001, (589123456 + 91.0 * g + (x * s + y * c) * 1000) * 0.001 }; };
    }
    static void OngX(B b, Func<double, double, double[]> q, double x1, double y1, double x2, double y2, int dn) { double[] a = q(x1, y1), d = q(x2, y2); b.Ong(0, a[0], a[1], d[0], d[1], dn); }
    static void DauX(B b, Func<double, double, double[]> q, double x, double y) { double[] p = q(x, y); b.Dau(0, p[0], p[1]); }
    static void NguonX(B b, Func<double, double, double[]> q, double x, double y) { double[] p = q(x, y); b.Nguon(p[0], p[1], 0); }
    static HongTl HongRieng(double pLang) { HongTl h = HongRv(pLang); h.Rieng = true; return h; }
    static double PvtRv(double pLang) { return pLang + 0.012 * 2.6 * 2.6 * 20 / 100; }      // áp tại van của HongRv, HongRieng (0,012·q²·20 m, đổi 100 m = 1 MPa)
    static string CanhBaoM(MangOng m, string con) { return CoChu(m.CanhBao, con) ? string.Join(" | ", m.CanhBao.ToArray()) : ""; }

    static void G9p(ThuKiem k)
    {
        Action<string, Func<string>> ca = delegate(string ten, Func<string> f) { string s; try { s = f(); } catch (Exception e) { s = "ngoại lệ " + e.Message; } k.Dung("G9p " + ten, s == "", s); };

        // ----- chọn tủ, chọn phương án (GiaiMang) -----
        ca("hong rieng khac tang: tu chon theo PB_VT gom ca cuc bo", delegate
        {
            for (double L = 30; L <= 90; L += 2)
            {
                double[] pb = new double[3];
                for (int c = 0; c < 3; c++)
                {
                    B b = MangHaiTu(-1); b.Tang(1, "2", 3.5, 0); MangOng m;
                    if (c != 1) { b.Ong(1, 0, 100, 10, 100, 50); TuTen(b, 1, 10, 100, "A"); }
                    if (c != 0) { b.Ong(0, 0, 200, L, 200, 50); TuTen(b, 0, L, 200, "B"); }
                    KetQuaMang kq = Tinh(b, DvRv(HongRieng(0.6), false), out m); if (kq.Loi.Count > 0) return Loi(kq); pb[c] = kq.PB;
                }
                if (Math.Abs(pb[2] - Math.Max(pb[0], pb[1])) > 1e-9) return "L " + L + ": " + pb[0] + " " + pb[1] + " hai tủ " + pb[2];
            }
            return "";
        });
        ca("hong rieng quyet dinh bom, > 4 khoi: PB_sp van nhu mang khong hong", delegate
        {
            MangOng m; B a = ChuoiVong6(), b = ChuoiVong6(); a.dq.Hong.Clear(); b.dq.Hong.Clear(); b.Ong(0, 0, 300, 10, 300, 50); TuTen(b, 0, 10, 300, "TR");
            KetQuaMang k0 = Tinh(a, DvRv(null, false), out m), k1 = Tinh(b, DvRv(HongRieng(100), false), out m);
            return Loi(k0) + Loi(k1) != "" ? Loi(k0) + Loi(k1) : Math.Abs(k1.PBSp - k0.PB) > 1e-9 ? k1.PBSp + " / " + k0.PB : "";
        });
        ca("tu tren mot nua vong co ca hai vi tri n: khong mat duong hong, trai phai nhu nhau", delegate
        {
            double[] pb = new double[2];
            for (int i = 0; i < 2; i++)
            {
                B b = new B(); b.Ong(0, 0, -5, 0, 0, 80); b.Nguon(0, -5, 0); MangOng m;
                foreach (int s in new int[] { -1, 1 }) { b.Ong(0, 0, 0, 6 * s, 0, 50); b.Ong(0, 6 * s, 0, 6 * s, 12, 50); b.Ong(0, 6 * s, 12, 0, 12, 50); }
                b.Chuoi(0, 0, 12, 0, 1, new double[] { 1.5, 3, 3 }, new int[] { 40, 32, 25 }, null); TuTen(b, 0, i == 0 ? -6 : 6, 6, "TU1");
                KetQuaMang kq = Tinh(b, DvRv(HongRv(0.6), false), out m); if (kq.Loi.Count > 0) return Loi(kq); if (double.IsNaN(kq.PBHong)) return "mất đường họng"; pb[i] = kq.PB;
            }
            return Math.Abs(pb[0] - pb[1]) > 1e-9 ? pb[0] + " / " + pb[1] : "";
        });
        ca("tu ao: PB hong = P_VT + nhanh + cao do (tinh tay), ca hai cach giai", delegate
        {
            foreach (bool gm in new bool[] { false, true })
            {
                HongTl h = HongRv(0.6); h.LNhanh = 10; h.DzNguon = 1.2; MangOng m; KetQuaMang kq = Tinh(gm ? VongHaiN(50) : MangHaiTu(-1), DvRv(h, gm), out m); if (kq.Loi.Count > 0) return Loi(kq);
                double tay = kq.PVT + 1.2 * 2.6 * 2.6 * 10 / (100 * KtKN(50)) + 0.012 - kq.PH; if (Math.Abs(kq.PBHong - tay) > 1e-9) return (gm ? "giải mạng " : "cây ") + kq.PBHong + " tay " + tay;
            }
            return "";
        });
        ca("giai mang, duong hong thua: khong ha ap dau phun", delegate
        {
            B b = VongHaiN(50); TuTen(b, 0, 10, 9.3, "TU1"); MangOng m; KetQuaMang kq = Tinh(b, DvRv(HongRv(0.02), true), out m);
            return kq.Loi.Count > 0 ? Loi(kq) : kq.DoiAp == 0 && Math.Abs(PN(kq, kq.DauChuDao) - kq.P1) < 1e-6 ? "" : "DoiAp " + kq.DoiAp + " P " + PN(kq, kq.DauChuDao) + " P1 " + kq.P1;
        });
        ca("duong dau phun quyet dinh, cac tu cho cung PB: neu tu co ton that hong lon nhat", delegate
        {
            B b = MangHaiTu(-1); b.Ong(0, 5, 0, 5, -5, 50); TuTen(b, 0, 5, -5, "GAN"); b.Ong(0, 5, 0, 5, 20, 50); TuTen(b, 0, 5, 20, "XA"); MangOng m; KetQuaMang kq = Tinh(b, DvRv(HongRv(0.02), false), out m);
            return kq.Loi.Count > 0 ? Loi(kq) : m.Nut[kq.TuHong].Handle == "XA" ? "" : m.Nut[kq.TuHong].Handle;
        });
        ca("loi khi lay nuoc o MOT tu la loi chan, neu ten tu", delegate
        {
            B b = MangHaiTu(-1); b.Ong(0, 5, 0, 5, -30, 50); TuTen(b, 0, 5, -30, "TUB"); b.Ong(0, 10, 0, 10, -5, 50); b.Ong(0, 10, -5, 14, -5, 50); b.Ong(0, 14, -5, 14, -9, 0); b.Ong(0, 14, -9, 10, -9, 40);
            b.Ong(0, 10, -9, 10, -5, 50); TuTen(b, 0, 10, -9, "TUA"); MangOng m; KetQuaMang kq = Tinh(b, DvRv(HongRv(0.6), true), out m);
            return Loi(kq).Contains("khi lấy nước ở tủ (handle TUA)") ? "" : "'" + Loi(kq) + "'";
        });
        ca("canh bao cua vung chua du Q_yc khong lan vao ket qua", delegate
        {
            B b = new B(); b.Ong(0, 0, 0, 15, 0, 80); b.Ong(0, 15, 0, 30, 0, 65); b.Nguon(0, 0, 0); b.Chuoi(0, 30, 0, 1, 0, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 }, null);
            b.Ong(0, 15, 0, 15, 3, 50); b.Ong(0, 15, 3, 12, 3, 50); b.Ong(0, 12, 3, 12, 6, 50); b.Ong(0, 12, 6, 18, 6, 50); b.Ong(0, 18, 6, 18, 3, 50); b.Ong(0, 18, 3, 15, 3, 50);
            b.Chuoi(0, 15, 6, 0, 1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null); MangOng m; KetQuaMang kq = Tinh(b, DvTd(null, 6, 5), out m);      // 3 đầu đầu tiên chưa đủ: vòng chưa mang nước
            return kq.Loi.Count > 0 ? Loi(kq) : kq.N > 3 && kq.KhoiBo.Count == 0 && !CoChu(kq.CanhBao, "không mang nước") ? "" : "n = " + kq.N + ": " + string.Join(" | ", kq.CanhBao.ToArray());
        });
        ca("DN tra o hang cua loai ong khac: bao o noi dung ong (nhanh tu ao, ong ve bom)", delegate
        {
            for (int i = 0; i < 2; i++)
            {
                HongTl h = HongRv(0.6); if (i == 0) { h.LNhanh = 10; h.Dn = 200; } DauVaoMang dv = DvRv(h, false); if (i == 1) dv.VeBom.Add(new DoanVeBom { Dn = 200, L = 5 });
                MangOng m; KetQuaMang kq = Tinh(MangHaiTu(-1), dv, out m); if (kq.Loi.Count > 0) return Loi(kq); if (!CoChu(kq.CanhBao, "DN200")) return i == 0 ? "nhánh tủ ảo không báo" : "ống về bơm không báo";
            }
            return "";
        });
        ca("mang phang: ton that dung P_DD2 = 0", delegate
        {
            DauVaoMang dv = DvRv(null, false); DoanVeBom v = new DoanVeBom(); v.Dn = 100; v.L = 20; dv.VeBom.Add(v); MangOng m; KetQuaMang kq = Tinh(MangHaiTu(-1), dv, out m);
            return kq.Loi.Count > 0 ? Loi(kq) : kq.PDD2 == 0 && kq.PDD1 > 0 ? "" : "P_DĐ2 = " + kq.PDD2;
        });

        // tủ ở đoạn vòng KHÔNG có nước sprinkler: cả QVT đi đường ít sức cản nhất, không theo số đoạn vẽ (từng đi đường 47 m thay vì 13 m khi ống cắt khúc)
        ca("tu tren vong khong co nuoc sprinkler: ong ve lien, cat khuc, cat vong o dau xa (chi con duong ngan), dau xa thieu DN hay DN la nhu nhau", delegate
        {
            foreach (bool giua in new bool[] { false, true })       // vùng ngoài vòng | điểm cấp nằm giữa vùng, tủ trên khe đã bỏ
            {
                double[] p = new double[5], pb = new double[5]; int[] xa = { 65, 65, -1, 0, 200 };
                for (int i = 0; i < 5; i++)
                {
                    B b = new B(); b.Ong(0, -6, 5, 0, 5, 100); b.Nguon(-6, 5, 0); if (i != 2) b.Ong(0, 20, 0, 20, 10, xa[i]); b.Ong(0, 20, 10, 4, 10, i == 3 ? 100 : 65); b.Ong(0, 4, 10, 0, 10, 65); b.Ong(0, 0, 10, 0, 0, 65); double[] x = i == 0 ? new double[] { 0, 20 } : new double[] { 0, 2, 4, 5, 6, 7, 20 };
                    for (int t = 0; t + 1 < x.Length; t++) b.Ong(0, x[t], 0, x[t + 1], 0, 65);
                    if (!giua) b.Chuoi(0, -3, 5, 0, 1, new double[] { 1.5, 3, 3 }, new int[] { 40, 32, 25 }, null); else foreach (int h in new int[] { -1, 1 }) b.Chuoi(0, 4, h < 0 ? 0 : 10, 0, h, new double[] { 1.5, 3, 3 }, new int[] { 40, 32, 25 }, null);
                    TuTen(b, 0, 14, 0, "TUA"); MangOng m; KetQuaMang kq = Tinh(b, DvRv(HongRv(0.6), false), out m); if (kq.Loi.Count > 0) return i + ": " + Loi(kq); p[i] = kq.PHongNutRe - kq.PVT; pb[i] = kq.PB; if (CoChu(kq.CanhBao, "DN200")) return "cảnh báo về ống không dùng";
                }
                for (int i = 0; i < 5; i++) if (Math.Abs(p[i] - p[2]) > 1e-9 || Math.Abs(pb[i] - pb[2]) > 1e-9) return (giua ? "khe " : "ngoài vùng ") + i + ": " + p[i] + ", cắt vòng " + p[2] + "; PB " + pb[i] + " / " + pb[2];
            }
            return "";
        });
        // họng riêng cùng bơm: ống góp sát bơm ("cả Q") và ống hút mang Q_CT + QVT ở cả hai cột áp; ống không đánh dấu tính cho từng mạch, có câu nhắc
        ca("hong rieng cung bom: ong gop, ong hut mang ca hai mach (tinh tay)", delegate
        {
            foreach (int truc in new int[] { 1, 2 }) foreach (int kieu in new int[] { 0, 1, 2 })       // ống về bơm: 0 không đánh dấu, 1 cả Q, 2 hút
            {
                double[] sp = new double[2], vt = new double[2]; double q = 0; MangOng m; KetQuaMang kq = null;
                for (int i = 0; i < 2; i++)
                {
                    B b = MangHaiTu(-1); b.Ong(0, 0, 300, 10, 300, 50); TuTen(b, 0, 10, 300, "TR"); DauVaoMang dv = DvRv(HongRieng(0.6), false); dv.SoTruc = truc;
                    if (i == 1) dv.VeBom.Add(new DoanVeBom { Dn = 100, L = 25, CaQ = kieu == 1, Hut = kieu == 2 }); kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) return Loi(kq); sp[i] = kq.PBSp; vt[i] = kq.PBVt; q = kq.Qct;
                }
                double a = 1.2 * 25 / (100 * KtKN(100)), qs = kieu > 0 ? q + 2.6 : q / truc, qv = kieu > 0 ? q + 2.6 : 2.6 / truc;
                if (Math.Abs(sp[1] - sp[0] - a * qs * qs) > 1e-9 || Math.Abs(vt[1] - vt[0] - a * qv * qv) > 1e-9) return "trục " + truc + " kiểu " + kieu + ": " + (sp[1] - sp[0]) + " tay " + a * qs * qs + "; " + (vt[1] - vt[0]) + " tay " + a * qv * qv;
                if (CoChu(kq.CanhBao, "phải đánh dấu") != (kieu == 0)) return "trục " + truc + " kiểu " + kieu + ": câu nhắc ống chung";
            }
            return "";
        });

        // ----- hoà nhau có dung sai: nhà xoay ở toạ độ lớn cho cùng kết quả -----
        ca("vung tu dong, hai nhanh xa nhu nhau, mot nhanh DN25", delegate
        {
            double p0 = double.NaN;
            foreach (int dau in new int[] { -1, 1 })
            {
                for (int g = 0; g < 60; g++)
                {
                    B b = new B(); Func<double, double, double[]> q = Xoay30(g); OngX(b, q, 0, 0, 20, 0, 80); OngX(b, q, 20, 0, 20, 3, 65); OngX(b, q, 20, 0, 20, -3, 65); NguonX(b, q, 0, 0);
                    foreach (int h in new int[] { -1, 1 }) for (int i = 0; i < 4; i++) { OngX(b, q, i == 0 ? 20 : 18.5 + 3 * i, 3 * h, 21.5 + 3 * i, 3 * h, h == dau ? 25 : 32); DauX(b, q, 21.5 + 3 * i, 3 * h); }
                    MangOng m; KetQuaMang kq = Tinh(b, DvTd(null, 30, 1), out m); if (kq.Loi.Count > 0) return Loi(kq);
                    if (double.IsNaN(p0)) p0 = kq.PB; else if (Math.Abs(kq.PB - p0) > 1e-6) return "DN25 phía " + dau + " g " + g + ": " + kq.PB + " / " + p0;
                }
            }
            return "";
        });
        ca("vung tu dong, dau xa nhat giua canh doi dien cua vong: hai duong ve nguon bang nhau, nhanh hai phia khac nhau, ke ca nha lat guong", delegate
        {
            double p0 = double.NaN;
            foreach (int sx in new int[] { 1, -1 }) for (int g = 0; g < 40; g++)
            {
                B b = new B(); Func<double, double, double[]> q0 = Xoay30(g), q = delegate(double x, double y) { return q0(x * sx, y); }; OngX(b, q, 0, -5, 0, 0, 80); NguonX(b, q, 0, -5);
                foreach (int h in new int[] { -1, 1 }) { OngX(b, q, 0, 0, 6 * h, 0, 50); OngX(b, q, 6 * h, 0, 6 * h, 6, 50); OngX(b, q, 6 * h, 6, 6 * h, 12, 50); OngX(b, q, 6 * h, 12, 0, 12, 50); for (int i = 0; i < 2; i++) { OngX(b, q, h * (i == 0 ? 6 : 7.5), 6, h * (7.5 + 3 * i), 6, h < 0 ? 25 : 20); DauX(b, q, h * (7.5 + 3 * i), 6); } }
                for (int i = 0; i < 2; i++) { OngX(b, q, 0, 12 + 1.5 * i, 0, 13.5 + 3 * i, 32); DauX(b, q, 0, 13.5 + 3 * i); }
                MangOng m; KetQuaMang kq = Tinh(b, DvTd(null, 40, 1), out m); if (kq.Loi.Count > 0) return Loi(kq); if (double.IsNaN(p0)) p0 = kq.PB; else if (Math.Abs(kq.PB - p0) > 1e-6) return "lật " + sx + " g " + g + ": " + kq.PB + " / " + p0;
            }
            return "";
        });
        ca("hai dau xa nhu nhau, K hai canh khac nhau: tinh ca hai, lay PB lon nhat", delegate
        {
            foreach (int to in new int[] { -1, 1 })
            {
                double[] pb = new double[3], qb = new double[3]; MangOng m; KetQuaMang kq = null;
                for (int i = 0; i < 3; i++)         // 0: vùng tự động; 1, 2: đa giác từng cánh
                {
                    B b = new B(); b.Ong(0, 0, -5, 0, 0, 80); b.Nguon(0, -5, 0); foreach (int h in new int[] { -1, 1 }) { b.Ong(0, 0, 0, 10 * h, 0, 50); b.Chuoi(0, 10 * h, 0, 0, 1, new double[] { 1.5, 3, 3 }, new int[] { 40, 32, 25 }, null); }
                    foreach (DauTho d in b.dq.Dau) d.K = d.X * to > 0 ? Kg(8) : Kg(5.6); DauVaoMang dv = DvTd(null, 25, 3); dv.Q1 = 1.3; if (i > 0) { double x = i == 1 ? -10 : 10; dv.CachVung = "DaGiac"; dv.TangVung = 0; dv.DaGiac = new List<double[]> { new double[] { x - 1, 0 }, new double[] { x + 1, 0 }, new double[] { x + 1, 9 }, new double[] { x - 1, 9 } }; }
                    KetQuaMang r = Tinh(b, dv, out m); if (r.Loi.Count > 0) return Loi(r); if (r.N != 3) return "n = " + r.N; pb[i] = r.PB; qb[i] = r.Qbom; if (i == 0) kq = r;
                }
                if (Math.Abs(pb[1] - pb[2]) < 1e-3 || Math.Abs(pb[0] - Math.Max(pb[1], pb[2])) > 1e-9) return "K lớn phía " + to + ": " + pb[0] + ", từng cánh " + pb[1] + " " + pb[2]; if (Math.Abs(qb[1] - qb[2]) < 1e-3 || Math.Abs(qb[0] - Math.Max(qb[1], qb[2])) > 1e-9) return "Qbom " + qb[0] + ", từng cánh " + qb[1] + " " + qb[2]; if (!CoChu(kq.PhuongAnDauChuDao, "2 đầu xa như nhau")) return "không nêu hai đầu";
            }
            return "";
        });
        ca("tu dung giua canh vong khong co nuoc sprinkler, ke ca nha lat guong: re vao phia ong nho", delegate
        {
            double p0 = double.NaN;
            foreach (int sx in new int[] { 1, -1 }) for (int g = 0; g < 40; g++)
            {
                B b = new B(); Func<double, double, double[]> q0 = Xoay30(g), q = delegate(double x, double y) { return q0(x * sx, y); }; OngX(b, q, 0, -5, 0, 0, 80); NguonX(b, q, 0, -5); double[] p = q(0, 12.4);
                foreach (int h in new int[] { -1, 1 }) { OngX(b, q, 0, 0, 3 * h, 0, h < 0 ? 40 : 65); OngX(b, q, 3 * h, 0, 6 * h, 0, 50); OngX(b, q, 6 * h, 0, 6 * h, 12, 50); OngX(b, q, 6 * h, 12, 0, 12, 50); for (int i = 0; i < 2; i++) { OngX(b, q, 3 * h, i == 0 ? 0 : -1.5, 3 * h, -1.5 - 3 * i, 32); DauX(b, q, 3 * h, -1.5 - 3 * i); } }
                TuTen(b, 0, p[0], p[1], "TU1"); MangOng m; KetQuaMang kq = Tinh(b, DvRv(HongRv(0.6), false), out m); if (kq.Loi.Count > 0) return Loi(kq); if (double.IsNaN(p0)) p0 = kq.PBHong; else if (Math.Abs(kq.PBHong - p0) > 1e-6) return "lật " + sx + " g " + g + ": " + kq.PBHong + " / " + p0;
            }
            return "";
        });
        ca("nha chu L, nhanh ngang bang nhanh doc: buoc dau, dien tich vung theo nhanh cua dau chu dao, khong theo nhieu so thuc", delegate
        {
            string t0 = null;
            foreach (int quay in new int[] { 1, -1 }) for (int g = 0; g < 60; g++)
            {
                B b = new B(); Func<double, double, double[]> q0 = Xoay30(g), q = delegate(double x, double y) { return q0(x * quay, y * quay); }; OngX(b, q, -2, -10, -2, 0, 80); OngX(b, q, -2, 0, -2, 4, 65); OngX(b, q, -2, -10, 10, -10, 80); OngX(b, q, 10, -10, 14, -10, 65); NguonX(b, q, -2, -10);
                for (int n = 0; n < 2; n++) for (int i = 0; i < 3; i++) { OngX(b, q, i == 0 ? -2 : 3 * i - 3, 4 * n, 3 * i, 4 * n, 32); DauX(b, q, 3 * i, 4 * n); OngX(b, q, 10 + 4 * n, i == 0 ? -10 : -9 - 3 * i, 10 + 4 * n, -12 - 3 * i, 32); DauX(b, q, 10 + 4 * n, -12 - 3 * i); }
                MangOng m; KetQuaMang kq = Tinh(b, DvTd(null, 60, 1), out m); if (kq.Loi.Count > 0) return Loi(kq); string t = "n " + kq.N + ", bước " + kq.BuocN.ToString("0.0000") + " x " + kq.BuocD.ToString("0.0000") + ", S " + kq.Stt.ToString("0.000"); if (t0 == null) t0 = t; else if (t != t0) return "quay " + quay + " g " + g + ": " + t + " / " + t0;
            }
            return "";
        });
        ca("da giac bat diem dung dau phun: dau tren ca bon canh deu thuoc vung", delegate
        {
            DauVaoMang dv = DvRv(null, false); dv.TangVung = 0; double x0 = 1e9, x1 = -1e9, y0 = 1e9, y1 = -1e9; B b = MangHaiTu(-1); foreach (DauTho d in b.dq.Dau) { x0 = Math.Min(x0, d.X); x1 = Math.Max(x1, d.X); y0 = Math.Min(y0, d.Y); y1 = Math.Max(y1, d.Y); }
            dv.DaGiac = new List<double[]> { new double[] { x0, y0 }, new double[] { x1, y0 }, new double[] { x1, y1 }, new double[] { x0, y1 } }; MangOng m; KetQuaMang kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) return Loi(kq); if (kq.N != b.dq.Dau.Count) return kq.N + "/" + b.dq.Dau.Count;
            dv.DaGiac = new List<double[]> { new double[] { 41.5, 0 }, new double[] { 47.5, 0 }, new double[] { 47.5, 3.5 }, new double[] { 41.5, 3.5 } }; kq = Tinh(b, dv, out m); return kq.N == 6 ? "" : "vùng con " + kq.N + "/6";      // đầu trên đường kéo dài của cạnh ở ngoài vùng
        });
        ca("K14: tu cach deu hai duong ve nguon, ke ca nha lat guong: xet phia ong nho", delegate
        {
            foreach (bool nho in new bool[] { false, true }) foreach (int sx in new int[] { 1, -1 }) for (int g = 0; g < 40; g++)       // nho: phía ống kế DN50 có tổng sức cản lớn hơn phía ống kế DN40
            {
                B b = new B(); Func<double, double, double[]> q0 = Xoay30(g), q = delegate(double x, double y) { return q0(x * sx, y); };
                foreach (int h in new int[] { -1, 1 }) { int dn = h > 0 ? (nho ? 40 : 100) : nho ? 25 : 40; OngX(b, q, 0, 0, 10 * h, 0, nho && h < 0 ? 50 : dn); OngX(b, q, 10 * h, 0, 10 * h, 10, dn); OngX(b, q, 10 * h, 10, 0, 10, dn); }
                OngX(b, q, 0, 10, 0, 15, 100); NguonX(b, q, 0, 15); OngX(b, q, 5, 0, 5, -1.5, 25); DauX(b, q, 5, -1.5); double[] p = q(0, -0.3); TuTen(b, 0, p[0], p[1], "TU1");
                MangOng m; DauVaoMang dv = DvRv(HongRv(0.6), false); KetQuaMang kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) return Loi(kq); TrinhBayTl.DienSo(kq, m, dv, null); PhepKiem k14 = Kiem(kq, "K14"); if (k14 == null || k14.GiaTri != "TU1: DN40") return "g " + g + ": " + (k14 == null ? "không có K14" : k14.GiaTri); if (CoChu(kq.CanhBao, "mạch họng RIÊNG")) return "họng chung mà cảnh báo họng riêng";
            }
            return "";
        });
        ca("tu cach deu hai ong", delegate
        {
            double p0 = double.NaN; double[] a = { 20, 21.5, 24.5, 27.5 };
            for (int g = 0; g < 60; g++)
            {
                B b = new B(); Func<double, double, double[]> q = Xoay30(g); OngX(b, q, 0, 0, 20, 0, 50); OngX(b, q, 0, 0, 0, 20, 100); for (int i = 0; i < 3; i++) { OngX(b, q, a[i], 0, a[i + 1], 0, i == 0 ? 32 : 25); DauX(b, q, a[i + 1], 0); }
                NguonX(b, q, 0, 20); double[] p = q(0.5, 0.5); TuTen(b, 0, p[0], p[1], "TU1"); MangOng m; KetQuaMang kq = Tinh(b, DvRv(HongRv(0.2), false), out m); if (kq.Loi.Count > 0) return Loi(kq);
                if (g == 0) p0 = kq.PB; else if (Math.Abs(kq.PB - p0) > 1e-6) return "g " + g + ": " + kq.PB + " / " + p0;
            }
            return "";
        });
        foreach (bool khe in new bool[] { false, true })
            ca("buoc dau dung bang toi da: khong bao vuot" + (khe ? " (giua hai nhanh)" : ""), delegate
            {
                for (int g = 0; g < 30; g++)
                {
                    B b = new B(); Func<double, double, double[]> q = Xoay30(g); OngX(b, q, 0, 0, 12, 0, 65); NguonX(b, q, 0, 0);
                    for (int i = 0; i < 4; i++) for (int j = 0; j < 3; j++) { OngX(b, q, 3 * i, j == 0 ? 0 : 3 * j - 1.5, 3 * i, 1.5 + 3 * j, 25); DauX(b, q, 3 * i, 1.5 + 3 * j); }
                    MangOng m; Tinh(b, DvRv(null, false), out m); foreach (string s in VungTinh.KiemKhoangCach(m, TatCaDau(m), 3)) if (s.Contains("giữa hai nhánh") == khe) return "g " + g + ": " + s;
                }
                return "";
            });
        foreach (bool bang in new bool[] { false, true })
            ca("Omega dung bang toi da: khong canh bao" + (bang ? " (bang TONG)" : " (K4)"), delegate
            {
                for (int g = 0; g < 30; g++)
                {
                    B b = new B(); Func<double, double, double[]> q = Xoay30(g); OngX(b, q, 0, 0, 24, 0, 80); NguonX(b, q, 24, 0);
                    for (int i = 0; i < 4; i++) foreach (int h in new int[] { 1, -1 }) { OngX(b, q, 4 * i, 0, 4 * i, 4.5 * h, 32); foreach (double y in new double[] { 1.5, 4.5 }) DauX(b, q, 4 * i, y * h); }
                    DauVaoMang dv = DvTd(null, 120, 1); dv.OmegaMax = 12; MangOng m; KetQuaMang kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) return Loi(kq); TrinhBayTl.DienSo(kq, m, dv, null);
                    if (!bang) { if (Kiem(kq, "K4").Muc != MucDat.Dat) return "g " + g + ": Ω = " + kq.Omega.ToString("R"); continue; }
                    MucDat? muc = null; foreach (BangKq t in kq.So.Bang) for (int i = 0; i < t.Hang.Count; i++) if (t.Hang[i][0] == "Diện tích một đầu") muc = t.MucHang[i];
                    if (muc != MucDat.Dat) return "g " + g + ": " + (muc == null ? "không thấy hàng" : muc.ToString());
                }
                return "";
            });

        // ----- hai đường / hai khe / hai tầng dài bằng nhau, cao bằng nhau: chọn theo sức cản, không theo toạ độ hay nhiễu số thực -----
        ca("hong rieng co vong: moi nua 1/2 QVT, lay nua DN nho (tinh tay), trai phai nhu nhau", delegate
        {
            for (int a = 40; a <= 65; a += 25)         // DN nửa trái; nửa phải DN còn lại
            {
                B b = MangHaiTu(-1); b.Ong(0, -5, 300, 0, 300, 65); b.Ong(0, 0, 300, 0, 310, a); b.Ong(0, 0, 310, 10, 310, a); b.Ong(0, 0, 300, 10, 300, 105 - a); b.Ong(0, 10, 300, 10, 310, 105 - a);
                b.Ong(0, 10, 310, 12, 310, 50); TuTen(b, 0, 12, 310, "TR"); MangOng m; KetQuaMang kq = Tinh(b, DvRv(HongRieng(0.6), false), out m); if (kq.Loi.Count > 0) return Loi(kq);
                double tay = PvtRv(0.6) + 0.012 + 1.2 * 2.6 * 2.6 / 100 * (5 / KtKN(65) + (2 + 1.2) / KtKN(50) + 20 / KtKN(40) / 4);      // van cao hơn ống 1,2 m, đoạn đứng DN50
                if (Math.Abs(kq.PBVt - tay) > 1e-9) return "DN trái " + a + ": " + kq.PBVt + ", tay " + tay;
            }
            return "";
        });
        ca("hai dau xa nhu nhau, thieu DN: loi chan co ten doan", delegate
        {
            B b = new B(); b.Ong(0, 0, -5, 0, 0, 80); b.Nguon(0, -5, 0); foreach (int h in new int[] { -1, 1 }) { b.Ong(0, 0, 0, 10 * h, 0, 50); b.Chuoi(0, 10 * h, 0, 0, 1, new double[] { 1.5, 3, 3 }, new int[] { 32, 0, 25 }, null); }
            MangOng m; string s = Loi(Tinh(b, DvTd(null, 25, 1), out m)); return s.StartsWith("Đoạn thiếu DN") ? "" : "'" + s + "'";
        });
        ca("hai duong ve nguon dai bang nhau khac DN: thu tu lay dau nhu khi phia ong lon dai hon 2 cm", delegate
        {
            double[] pb = new double[2]; int[] n = new int[2];
            for (int i = 0; i < 2; i++)
            {
                B b = new B(); b.Ong(0, 0, -5, 0, 0, 80); b.Nguon(0, -5, 0); b.Chuoi(0, 0, 12, 0, 1, new double[] { 1.5, 3 }, new int[] { 32, 25 }, null);
                foreach (int h in new int[] { -1, 1 }) { int d = h < 0 ? 50 : 65; double x = h < 0 ? -6 : 6 + 0.01 * i; b.Ong(0, 0, 0, x, 0, d); b.Ong(0, x, 0, x, 6, d); b.Ong(0, x, 6, x, 12, d); b.Ong(0, x, 12, 0, 12, d); b.Chuoi(0, x, 6, h, 0, new double[] { 1.5, 3, 3 }, new int[] { 32, 32, 25 }, null); }
                MangOng m; KetQuaMang kq = Tinh(b, DvTd(null, 90, 1), out m); if (kq.Loi.Count > 0) return Loi(kq); pb[i] = kq.PB; n[i] = kq.N;
            }
            return n[0] == n[1] && n[0] > 3 && Math.Abs(pb[0] / pb[1] - 1) < 1e-3 ? "" : n[0] + " đầu " + pb[0] + " / " + n[1] + " đầu " + pb[1];
        });
        ca("dau ngoai duong chinh co hai duong ve nguon: xep theo cho re gan dau chu dao, ke ca nha lat guong", delegate
        {
            // ba nhánh 1 đầu khác phương: không có hai nhánh nào cạnh nhau ⇒ a_d tạm 3 m, mỗi ô 9 m²: S = 15 lấy đúng 2 đầu
            foreach (int h in new int[] { 1, -1 })
            {
                B b = new B(); b.Nguon(-2 * h, 0, 0); double[] x = { -2, 2, 3.5, 5, 14 }; for (int t = 0; t + 1 < x.Length; t++) b.Ong(0, x[t] * h, 0, x[t + 1] * h, 0, 65); b.Ong(0, 2 * h, 0, 2 * h, 5, 50); b.Ong(0, 2 * h, 5, 5 * h, 5, 50); b.Ong(0, 5 * h, 5, 5 * h, 0, 50);
                b.Chuoi(0, 14 * h, 0, h, 0, new double[] { 1.5 }, new int[] { 32 }, null); b.Chuoi(0, 5 * h, 5, 0, 1, new double[] { 1.5 }, new int[] { 25 }, null); b.Chuoi(0, 3.5 * h, 0, 0, -1, new double[] { 1.5 }, new int[] { 25 }, null);
                MangOng m; KetQuaMang kq = Tinh(b, DvTd(null, 15, 1), out m); if (kq.Loi.Count > 0) return Loi(kq); if (kq.N != 2 || !kq.DauHoatDong.Contains(NutTai(m, 5 * h, 6.5, 0))) return "lật " + h + ": " + kq.N + " đầu, không có đầu rẽ tại x = 5";
            }
            return "";
        });
        foreach (bool quaX in new bool[] { false, true })
            ca("vong don, hai khe dai bang nhau" + (quaX ? ", mot khe qua diem cap: bo khe qua diem cap" : ": bo khe it ton that, nuoc di phia ong nho") + ", ke ca nha lat guong", delegate
            {
                double p0 = double.NaN;
                foreach (int sx in new int[] { 1, -1 }) for (int g = 0; g < 40; g++)
                {
                    B b = new B(); Func<double, double, double[]> q0 = Xoay30(g), q = delegate(double x, double y) { return q0(x * sx, y); }; OngX(b, q, 0, -5, 0, 0, 80); NguonX(b, q, 0, -5); double[] c = quaX ? new double[] { 6, 6, 1, 0 } : new double[] { 3, 0, 0, -1 };
                    foreach (int h in new int[] { -1, 1 })
                    {
                        int d = h < 0 ? 65 : 50; OngX(b, q, 0, 0, 3 * h, 0, d); OngX(b, q, 3 * h, 0, 6 * h, 0, d); OngX(b, q, 6 * h, 0, 6 * h, 6, d); OngX(b, q, 6 * h, 6, 6 * h, 12, d); OngX(b, q, 6 * h, 12, 0, 12, d);
                        OngX(b, q, c[0] * h, c[1], (c[0] + 1.5 * c[2]) * h, c[1] + 1.5 * c[3], 32); DauX(b, q, (c[0] + 1.5 * c[2]) * h, c[1] + 1.5 * c[3]);
                    }
                    if (!quaX) { OngX(b, q, 0, 12, 0, 13.5, 32); DauX(b, q, 0, 13.5); }
                    MangOng m; KetQuaMang kq = Tinh(b, DvRv(null, false), out m); if (kq.Loi.Count > 0) return Loi(kq); if (double.IsNaN(p0)) p0 = kq.PB; else if (Math.Abs(kq.PB - p0) > 1e-6) return "lật " + sx + " g " + g + ": " + kq.PB + " / " + p0;
                }
                return "";
            });
        ca("dau cao nhat: hai tang cung cao do tuyet doi, tong so thuc lech 1e-16, khong thanh phuong an khac", delegate
        {
            double p0 = double.NaN;
            foreach (double[] z in new double[][] { new double[] { 1, 2.3 }, new double[] { 1.1, 2.2 }, new double[] { 2.2, 1.1 }, new double[] { 0.7, 2.6 }, new double[] { 2.1, 1.2 }, new double[] { 2.9, 0.4 } })
            {
                B b = HaiTangOd(65, 20); b.dq.Tang[0].CaoOng = 3.3; b.dq.Tang[1].CaoSan = z[0]; b.dq.Tang[1].CaoOng = z[1]; MangOng m; KetQuaMang kq = Tinh(b, DvTd(null, 6, 1), out m);
                if (kq.Loi.Count > 0) return Loi(kq); if (double.IsNaN(p0)) p0 = kq.PB; else if (Math.Abs(kq.PB - p0) > 1e-9) return "sàn " + z[0] + ": " + kq.PB + " / " + p0;
            }
            return "";
        });

        // ----- chọn nguồn, chỗ tủ bám (DungDoThi): không theo thứ tự vẽ, chỗ tốt hơn xoá cảnh báo "như nhau" -----
        ca("hai dau ong ho cung x: ve nguoc khong doi", delegate
        {
            double[] p = new double[2];
            for (int l = 0; l < 2; l++)
            {
                B b = new B(); b.Ong(0, 0, 0, 0, 10, 80); b.Ong(0, 0, 10, 0, 50, 80); b.Chuoi(0, 0, 10, 1, 0, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 }, null); if (l == 1) VeNguoc(b);
                MangOng m; KetQuaMang kq = Tinh(b, DvRv(null, false), out m); if (kq.Loi.Count > 0) return Loi(kq); p[l] = kq.PB;
            }
            return Math.Abs(p[0] - p[1]) > 1e-12 ? p[0] + " / " + p[1] : "";
        });
        ca("hai cum van o mang rong, cum thu ba cap dau phun: khong canh bao", delegate
        {
            B b = MangHaiTu(-1); b.Ong(0, 0, 300, 5, 300, 50); b.dq.Nguon = null; foreach (double[] u in new double[][] { new double[] { 0, 300, 0 }, new double[] { 5, 300, 0 }, new double[] { 0, 0, 0 } }) b.dq.UngVienNguon.Add(u);
            MangOng m; Tinh(b, DvRv(null, false), out m); return CanhBaoM(m, "như nhau để làm nguồn sprinkler");
        });
        ca("cum van o mang nhieu dau phun hon duoc chon", delegate
        {
            B b = MangHaiTu(-1); b.dq.Nguon = null; b.Ong(0, -50, 300, -40, 300, 50); b.Dau(0, -40, 300); b.dq.UngVienNguon.Add(new double[] { -50, 300, 0 }); b.dq.UngVienNguon.Add(new double[] { 0, 0, 0 });
            MangOng m; DauVaoMang dv = DvTd(null, 6, 1); KetQuaMang k1 = Tinh(b, dv, out m), k0 = Tinh(MangHaiTu(-1), dv, out m); return Math.Abs(k1.PB - k0.PB) < 1e-9 ? "" : k0.PB + " / " + k1.PB + " " + Loi(k1);
        });
        ca("van bao dong thang cong tac dong chay (ke ca nha lat guong): khong canh bao", delegate
        {
            double p0 = double.NaN;
            for (int i = 0; i < 4; i++)
            {
                B b = MangHaiTu(-1); b.dq.Nguon = null; double[] van = { i < 2 ? 0 : 20, 0, 0, 0 }, ct = { i < 2 ? 20 : 0, 0, 0, 1 }; b.dq.UngVienNguon.Add(i % 2 == 0 ? van : ct); b.dq.UngVienNguon.Add(i % 2 == 0 ? ct : van);
                MangOng m; KetQuaMang kq = Tinh(b, DvRv(null, false), out m); if (kq.Loi.Count > 0) return Loi(kq); string cb = CanhBaoM(m, "như nhau để làm nguồn"); if (cb != "") return cb; if (Math.Abs(m.Nut[m.NutNguon].X - van[0]) > 1e-9) return "nguồn x = " + m.Nut[m.NutNguon].X;
                if (i == 0) p0 = kq.PB; else if (i == 1 && kq.PB != p0) return p0 + " / " + kq.PB;
            }
            return "";
        });
        ca("hai dau ho DN50 roi dau ho DN100: khong canh bao", delegate
        {
            B b = new B(), c = MangHaiTu(-1); b.Ong(0, 10, 5, 10, 0, 50); b.Ong(0, 20, 5, 20, 0, 50); b.dq.Doan.AddRange(c.dq.Doan); b.dq.Dau.AddRange(c.dq.Dau);
            MangOng m; KetQuaMang kq = Tinh(b, DvRv(null, false), out m); return kq.Loi.Count > 0 ? Loi(kq) : CanhBaoM(m, "như nhau để làm nguồn sprinkler");
        });
        ca("mach hong rieng: hai dau ho DN32 roi DN50: khong canh bao", delegate
        {
            B b = MangHaiTu(-1); b.Ong(0, 10, 305, 10, 300, 32); b.Ong(0, 20, 305, 20, 300, 32); b.Ong(0, 0, 300, 30, 300, 50); TuTen(b, 0, 30, 300, "TR");
            MangOng m; KetQuaMang kq = Tinh(b, DvRv(HongRieng(0.6), false), out m); return kq.Loi.Count > 0 ? Loi(kq) : CanhBaoM(m, "nguồn mạch họng riêng");
        });
        ca("hai cum van nhu nhau: dao thu tu khong doi", delegate
        {
            double[] p = new double[2];
            for (int l = 0; l < 2; l++)
            {
                B b = MangHaiTu(-1); b.dq.Nguon = null; b.dq.UngVienNguon.Add(new double[] { l == 0 ? 0 : 20, 0, 0 }); b.dq.UngVienNguon.Add(new double[] { l == 0 ? 20 : 0, 0, 0 });
                MangOng m; KetQuaMang kq = Tinh(b, DvRv(null, false), out m); if (kq.Loi.Count > 0) return Loi(kq); p[l] = kq.PB;
            }
            return Math.Abs(p[0] - p[1]) > 1e-12 ? p[0] + " / " + p[1] : "";
        });
        ca("mach hong rieng hai dau ho nhu nhau: ve nguoc khong doi, co canh bao", delegate
        {
            double[] p = new double[2];
            for (int l = 0; l < 2; l++)
            {
                B b = MangHaiTu(-1); b.Ong(0, 0, 300, 10, 300, 50); b.Ong(0, 10, 300, 30, 300, 50); b.Ong(0, 10, 300, 10, 302, 50); TuTen(b, 0, 10, 302, "TR"); if (l == 1) VeNguoc(b);
                MangOng m; KetQuaMang kq = Tinh(b, DvRv(HongRieng(0.6), false), out m); if (kq.Loi.Count > 0) return Loi(kq); if (CanhBaoM(m, "nguồn mạch họng riêng") == "") return "không có cảnh báo"; p[l] = kq.PB;
            }
            return Math.Abs(p[0] - p[1]) > 1e-12 ? p[0] + " / " + p[1] : "";
        });
        ca("nguon tu chon o tang thap (cum van hai tang, dau ho hai tang)", delegate
        {
            double[] p = new double[5];
            for (int i = 0; i < 5; i++)         // 0: đặt nguồn tầng 1; 1, 2: cụm van hai tầng, hai thứ tự; 3: đặt nguồn, tầng 2 có đầu hở; 4: như 3, tự chọn
            {
                B b = HaiTangOd(65, 50); double[] t1 = { -5, 0, 0 }, t2 = { 2, 0, 1 }; if (i != 0 && i != 3) b.dq.Nguon = null; if (i >= 3) b.Ong(1, 0, 0, -5, 0, 100);
                if (i == 1 || i == 2) { b.dq.UngVienNguon.Add(i == 1 ? t1 : t2); b.dq.UngVienNguon.Add(i == 1 ? t2 : t1); }
                MangOng m; KetQuaMang kq = Tinh(b, DvRv(null, false), out m); if (kq.Loi.Count > 0) return i + ": " + Loi(kq); p[i] = kq.PB;
            }
            return Math.Abs(p[1] - p[0]) < 1e-9 && Math.Abs(p[2] - p[0]) < 1e-9 && Math.Abs(p[4] - p[3]) < 1e-9 ? "" : p[0] + ": " + p[1] + " " + p[2] + "; " + p[3] + ": " + p[4];
        });

        ca("hai dau ho cung cao do, khac tang: nguon o tang thap", delegate
        {
            B b = HaiTangOd(65, 50); b.dq.Tang[1].CaoOng = -1; b.Ong(1, 0, 0, -8, 0, 100); b.dq.Nguon = null; MangOng m; KetQuaMang kq = Tinh(b, DvRv(null, false), out m);      // sàn 4 m, ống −1 m: cùng 3 m như tầng dưới
            return kq.Loi.Count > 0 ? Loi(kq) : m.Nut[m.NutNguon].Tang == 0 ? "" : "nguồn ở tầng chỉ số " + m.Nut[m.NutNguon].Tang + ", x = " + m.Nut[m.NutNguon].X;
        });

        // ----- thuyết minh (TrinhBayTl) -----
        ca("duong hong quyet dinh: buoc 'Ap cuoi duong ong' thay so theo duong do, noi ro", delegate
        {
            DauVaoMang dv = DvRv(HongRv(0.16), false); MangOng m; KetQuaMang kq = Tinh(MangHaiTu(-1), dv, out m); TrinhBayTl.DienSo(kq, m, dv, null); string s = Buoc(kq, "Áp cuối đường ống").ThaySo;
            return s.StartsWith(SoVn.Viet(kq.PJ, 5)) && s.Contains("P_nguồn của đường đầu phun") ? "" : "P_J " + SoVn.Viet(kq.PJ, 5) + ": " + s;
        });
        ca("mang cut: buoc 'So ap tai nut re' khong nhac qua vong", delegate
        {
            DauVaoMang dv = DvRv(HongRv(0.6), false); MangOng m; KetQuaMang kq = Tinh(MangHaiTu(0), dv, out m); TrinhBayTl.DienSo(kq, m, dv, null); string s = Buoc(kq, "So áp tại nút rẽ").ThaySo; return s.Contains("qua vòng") ? s : "";
        });
        ca("bom cao hon nguon: so am trong bieu thuc PB nam trong ngoac", delegate
        {
            DauVaoMang dv = DvRv(HongRv(0.16), false); dv.ZBom = 5; dv.ZNuoc = 3; MangOng m; KetQuaMang kq = Tinh(MangHaiTu(-1), dv, out m); TrinhBayTl.DienSo(kq, m, dv, null); string s = Buoc(kq, "So cột áp hai đường").ThaySo;
            return s.Contains("+ (-0,05000) − (-0,02000)") && !s.Contains("+ -") ? "" : s;
        });
        ca("K6 khong 'dat' khi bang NUT co dau phun tren 1 MPa; ap ghi dau phay", delegate
        {
            int soVuot = 0;
            foreach (double q1 in new double[] { 3, 3.6 }) for (double pl = 0.6; pl < 1.1; pl += 0.004)
            {
                B b = MangHaiTu(0); foreach (DoanTho d in b.dq.Doan) d.Dn = Math.Max(d.Dn, 50); DauVaoMang dv = DvRv(HongRv(pl), false); dv.Q1 = q1; MangOng m; KetQuaMang kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) return Loi(kq); TrinhBayTl.DienSo(kq, m, dv, null);
                double mx = 0; foreach (int h in kq.DauHoatDong) mx = Math.Max(mx, PN(kq, h)); if (mx > 1 + 1e-9) soVuot++;
                if (mx > 1 + 1e-9 && Kiem(kq, "K6").GiaTri == "đạt") return "q1 " + q1 + " P lăng " + pl + ": đầu " + mx + " MPa";
                foreach (string s in kq.DsDauVuot) if (!s.Contains(": 1,")) return s;
            }
            return soVuot > 0 ? "" : "không ca nào có đầu trên 1 MPa";
        });
        ca("K14: tu khong co handle ghi theo so nut", delegate
        {
            B b = MangHaiTu(-1); foreach (DoanTho d in b.dq.Doan) if (d.Dn == 100) d.Dn = 50; TuTen(b, 0, 20, 0.2, ""); DauVaoMang dv = DvRv(HongRv(0.6), false); MangOng m; KetQuaMang kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) return Loi(kq);
            TrinhBayTl.DienSo(kq, m, dv, null); PhepKiem p = Kiem(kq, "K14"); return p != null && p.GiaTri.StartsWith("nút ") ? "" : p == null ? "không có K14" : p.GiaTri;
        });
    }

    // ===================== G9q cắt khúc ống, lật gương nhà không đổi kết quả (22/12) =====================
    // lưới ô 4 × 4 m cùng DN80, nút v = ny·cột + hàng, đầu treo ở các nút có bit trong dau, nguồn cấp vào nút ng; tu: 0 không có, 1..3 tủ cạnh một ống
    static B LuoiDeu(int nx, int ny, int dau, int ng, int tu)
    {
        B b = new B();
        for (int v = 0; v < nx * ny; v++)
        {
            double x = 4 * (v / ny), y = 4 * (v % ny);
            if (v / ny + 1 < nx) b.Ong(0, x, y, x + 4, y, 80);
            if (v % ny + 1 < ny) b.Ong(0, x, y, x, y + 4, 80);
            if ((dau >> v & 1) == 1) b.Chuoi(0, x, y, 0.6, 0.8, new double[] { 1.5 }, new int[] { 25 }, null);
        }
        double xn = 4 * (ng / ny), yn = 4 * (ng % ny); b.Ong(0, xn, yn, xn - 1.2, yn - 1.6, 100); b.Nguon(xn - 1.2, yn - 1.6, 0);
        if (tu > 0) TuTen(b, 0, new double[] { 1.6, 4.2, 6.4 }[tu - 1], new double[] { 0.2, 1.6, 4.2 }[tu - 1], "TU");
        return b;
    }
    // vòng đơn nx × ny ô 4 m cùng DN80, nút đánh số dọc vòng từ góc (0; 0); tu: 0 không có, 1..2 tủ giữa một cạnh
    static B VongDeu(int nx, int ny, int dau, int ng, int tu)
    {
        B b = new B(); List<double[]> q = new List<double[]>();
        for (int i = 0; i < nx; i++) q.Add(new double[] { 4 * i, 0 });
        for (int j = 0; j < ny; j++) q.Add(new double[] { 4 * nx, 4 * j });
        for (int i = nx; i > 0; i--) q.Add(new double[] { 4 * i, 4 * ny });
        for (int j = ny; j > 0; j--) q.Add(new double[] { 0, 4 * j });
        for (int v = 0; v < q.Count; v++)
        {
            double[] a = q[v], c = q[(v + 1) % q.Count]; b.Ong(0, a[0], a[1], c[0], c[1], 80);
            if ((dau >> v & 1) == 1) b.Chuoi(0, a[0], a[1], 0.6, 0.8, new double[] { 1.5 }, new int[] { 25 }, null);
        }
        double xn = q[ng][0], yn = q[ng][1]; b.Ong(0, xn, yn, xn - 1.2, yn - 1.6, 100); b.Nguon(xn - 1.2, yn - 1.6, 0);
        if (tu > 0) { double[] a = q[2 * tu - 1], c = q[2 * tu % q.Count]; TuTen(b, 0, a[0] + 0.4 * (c[0] - a[0]) + 0.05 * (c[1] - a[1]), a[1] + 0.4 * (c[1] - a[1]) - 0.05 * (c[0] - a[0]), "TU"); }
        return b;
    }
    // mỗi ống của lưới, vòng vẽ thành hai khúc 1,2 + 2,8 m
    static void CatDoi(B b)
    {
        foreach (DoanTho d in b.dq.Doan.ToArray())
        {
            if (Math.Abs(d.X2 - d.X1) + Math.Abs(d.Y2 - d.Y1) < 3.9) continue;
            double x = d.X1 + 0.3 * (d.X2 - d.X1), y = d.Y1 + 0.3 * (d.Y2 - d.Y1), x2 = d.X2, y2 = d.Y2;
            d.X2 = x; d.Y2 = y; b.Ong(d.Tang, x, y, x2, y2, d.Dn);
        }
    }
    // lật gương cả bản vẽ: 0 trái phải, 1 trên dưới, 2 qua đường chéo
    static void Lat(B b, int kieu)
    {
        Func<double, double, double[]> q = delegate(double x, double y) { return kieu == 0 ? new double[] { -x, y } : kieu == 1 ? new double[] { x, -y } : new double[] { y, x }; };
        foreach (DoanTho d in b.dq.Doan) { double[] u = q(d.X1, d.Y1), v = q(d.X2, d.Y2); d.X1 = u[0]; d.Y1 = u[1]; d.X2 = v[0]; d.Y2 = v[1]; }
        foreach (DauTho d in b.dq.Dau) { double[] u = q(d.X, d.Y); d.X = u[0]; d.Y = u[1]; }
        foreach (HongTho d in b.dq.Hong) { double[] u = q(d.X, d.Y); d.X = u[0]; d.Y = u[1]; }
        foreach (OngDungTho d in b.dq.OngDung) { double[] u = q(d.X, d.Y); d.X = u[0]; d.Y = u[1]; }
        foreach (ChuTho d in b.dq.Chu) { double[] u = q(d.X, d.Y); d.X = u[0]; d.Y = u[1]; }
        foreach (double[] g in new double[][] { b.dq.Nguon, b.dq.NguonHong }) if (g != null) { double[] u = q(g[0], g[1]); g[0] = u[0]; g[1] = u[1]; }
        foreach (double[] g in b.dq.UngVienNguon) { double[] u = q(g[0], g[1]); g[0] = u[0]; g[1] = u[1]; }
        if (b.dq.DaGiac != null) foreach (double[] g in b.dq.DaGiac) { double[] u = q(g[0], g[1]); g[0] = u[0]; g[1] = u[1]; }
    }
    static void G9q(ThuKiem k)
    {
        // ống đều thì nhiều cách đi bằng nhau; để nhiễu số thực chọn thì cắt khúc ống cho PB khác (13 % số lưới 3 × 3, 1 % số vòng đơn), chọn theo trục X, Y của bản vẽ thì nhà lật gương cho PB khác.
        // Mỗi ca lộ một chỗ chọn: khe bỏ của vòng đơn, hai nửa vòng, cung, chỗ nhánh tủ nối vào. {nx, ny, đầu, nguồn, tủ, 0 cắt khúc | 1 lật gương}; nx âm = vòng đơn
        foreach (int[] c in new int[][] {
            new int[] { -4, 1, 157, 1, 0, 0 }, new int[] { -3, 1, 201, 7, 1, 0 }, new int[] { 3, 2, 39, 3, 2, 0 }, new int[] { 3, 2, 56, 0, 0, 0 }, new int[] { 3, 2, 38, 0, 2, 0 }, new int[] { 3, 2, 54, 4, 3, 0 },
            new int[] { 3, 3, 366, 4, 1, 0 }, new int[] { 3, 3, 171, 8, 0, 0 }, new int[] { 3, 3, 484, 8, 1, 0 },
            new int[] { 4, 2, 6, 5, 0, 1 }, new int[] { 3, 3, 15, 7, 0, 1 }, new int[] { 3, 3, 29, 3, 0, 1 }, new int[] { 3, 3, 29, 6, 0, 1 }, new int[] { 3, 3, 229, 4, 0, 1 }, new int[] { 3, 3, 1, 8, 2, 1 }, new int[] { 3, 3, 8, 5, 3, 1 },
            new int[] { 3, 3, 229, 4, 2, 1 }, new int[] { -4, 1, 81, 5, 1, 1 }, new int[] { 4, 3, 916, 10, 1, 1 } })      // ba lưới này: nhánh tủ nối vào hai nút xa như nhau
        {
            Func<B> dung = delegate { return c[0] < 0 ? VongDeu(-c[0], c[1], c[2], c[3], c[4]) : LuoiDeu(c[0], c[1], c[2], c[3], c[4]); }; Func<B, KetQuaMang> giai = delegate(B b) { MangOng m; return Tinh(b, DvRv(c[4] > 0 ? HongRv(0.35) : null, false), out m); };
            KetQuaMang k1 = giai(dung()); string lech = k1.Loi.Count > 0 || k1.CachGiai != "b212" ? k1.CachGiai + " " + Loi(k1) : "";
            for (int l = 0; l < (c[5] == 0 ? 1 : 3); l++)
            {
                B b2 = dung(); if (c[5] == 0) CatDoi(b2); else Lat(b2, l); KetQuaMang k2 = giai(b2);
                if (k2.Loi.Count > 0 || Math.Abs(k1.PB / k2.PB - 1) > 1e-9 || Math.Abs(k1.Qbom / k2.Qbom - 1) > 1e-9) lech += l + ": PB " + ThuKiem.In(k1.PB) + " / " + ThuKiem.In(k2.PB) + ", Qbom " + ThuKiem.In(k1.Qbom) + " / " + ThuKiem.In(k2.Qbom) + " " + Loi(k2) + " ";
            }
            k.Dung("G9q " + (c[0] < 0 ? "vong " : "luoi ") + Math.Abs(c[0]) + "x" + c[1] + " dau " + c[2] + " nguon " + c[3] + " tu " + c[4] + (c[5] == 0 ? ": ong ve lien = ong cat khuc" : ": nha lat guong cung ket qua"), lech == "", lech);
        }
        // vòng 40 m, đầu rẽ ở 4, 16, 20, 32, 36 m tính từ nguồn: hai khe 12 m bằng nhau ⇒ bỏ khe 4–16, còn nhánh cụt 24 m mang 4 trong 5 đầu (bỏ khe 20–32 thì nhánh dài nhất 20 m, 3 đầu);
        // đánh số dọc vòng theo chiều ngược lại cũng vậy
        double[] pb = new double[2]; string sai = "";
        for (int i = 0; i < 2; i++)
        {
            MangOng m; KetQuaMang kq = Tinh(VongDeu(4, 1, i == 0 ? 601 : 211, 5, 0), DvRv(null, false), out m); pb[i] = kq.PB; double dai = 0, lon = 0;
            foreach (KqDoan d in kq.Doan) if (!d.VeBom && d.Dn == 80) { dai += d.L; lon = Math.Max(lon, d.Q); }
            if (kq.Loi.Count > 0 || Math.Abs(dai - 28) > 1e-9 || !(lon > 0.7 * kq.Qct)) sai += i + ": " + dai + " m, Q " + lon + "/" + kq.Qct + " " + Loi(kq) + " ";
        }
        k.Dung("G9q vong don hai khe bang nhau: bo khe de lai nhanh cut dai hon, khong theo chieu danh so", sai == "" && Math.Abs(pb[0] / pb[1] - 1) <= 1e-12, sai + ThuKiem.In(pb[0]) + " / " + ThuKiem.In(pb[1]));
    }

    // ===================== G9r (D3, 22/12): nước ngoài nhà K18, đối chiếu giải mạng K19, mạch họng riêng có vòng, hội tụ GGA =====================
    // lưới nhỏ ngẫu nhiên cho riêng GiaiLuoi: cây + ống thêm, sức cản rải đều theo log trong [10^lg1; 10^lg2], cao độ nút ±0,75 m
    static LuoiCon LuoiNgau(int hat, int N, int M, int soDau, double lg1, double lg2)
    {
        Random r = new Random(hat); LuoiCon l = new LuoiCon(); l.SoNut = N; l.Nguon = 0; l.Z = new double[N]; l.NutGoc = new int[N]; l.K = new double[N]; l.ZDau = new double[N]; l.QCoDinh = new double[N];
        for (int i = 0; i < N; i++) { l.NutGoc[i] = i; l.ZDau[i] = double.NaN; if (i > 0) l.Z[i] = r.Next(-3, 4) * 0.25; }
        for (int i = 0; i < M; i++)
        {
            int u, v; if (i < N - 1) { v = i + 1; u = r.Next(0, v); } else { u = r.Next(0, N); do v = r.Next(0, N); while (v == u); }
            l.Doan.Add(new int[] { u, v }); l.A.Add(Math.Pow(10, lg1 + (lg2 - lg1) * r.NextDouble())); l.DoanGoc.Add(i);
        }
        for (int t = 0; t < soDau; t++) { int h; do h = r.Next(1, N); while (l.K[h] > 0); l.K[h] = Kg(5.6); l.ZDau[h] = l.Z[h]; }
        return l;
    }
    // mạch họng riêng = ống của MangNgau(hat) dời ra xa mạch sprinkler nhỏ, soTu tủ trên ống bất kỳ
    static B RiengNgau(int hat, int soTu)
    {
        B b = MangHaiTu(-1), r = MangNgau(hat); Random g = new Random(hat + 999);
        foreach (DoanTho d in r.dq.Doan) { d.Khoa = "R" + d.Khoa; d.Y1 += 500; d.Y2 += 500; b.dq.Doan.Add(d); }
        b.dq.NguonHong = new double[] { r.dq.Nguon[0], r.dq.Nguon[1] + 500, 0 };
        for (int t = 0; t < soTu && r.dq.Doan.Count > 0; t++)
        {
            DoanTho d = r.dq.Doan[g.Next(r.dq.Doan.Count)]; double f = 0.15 + 0.7 * g.NextDouble(), l = Math.Sqrt((d.X2 - d.X1) * (d.X2 - d.X1) + (d.Y2 - d.Y1) * (d.Y2 - d.Y1));
            TuTen(b, 0, d.X1 + f * (d.X2 - d.X1) - 0.35 * (d.Y2 - d.Y1) / l, d.Y1 + f * (d.Y2 - d.Y1) + 0.35 * (d.X2 - d.X1) / l, "T" + t);
        }
        return b;
    }
    // vòng họng riêng 40 × 20 m DN dnV, nguồn sát góc (0; 500), tủ (x; y; tên) nối vào vòng bằng ống DN50 dài 2 m theo y
    static B VongRieng(int dnV, params object[] tu) { return ThemVongRieng(MangHaiTu(-1), dnV, tu); }
    static B ThemVongRieng(B b, int dnV, params object[] tu)
    {
        b.Ong(0, -5, 500, 0, 500, 65); b.dq.NguonHong = new double[] { -5, 500, 0 };
        b.Ong(0, 0, 500, 40, 500, dnV); b.Ong(0, 40, 500, 40, 520, dnV); b.Ong(0, 40, 520, 0, 520, dnV); b.Ong(0, 0, 520, 0, 500, dnV);
        for (int i = 0; i < tu.Length; i += 3) { double x = Convert.ToDouble(tu[i]), y = Convert.ToDouble(tu[i + 1]), y2 = y > 510 ? y + 2 : y - 2; b.Ong(0, x, y, x, y2, 50); TuTen(b, 0, x, y2, (string)tu[i + 2]); }
        return b;
    }

    static void G9r(ThuKiem k)
    {
        Action<string, Func<string>> ca = delegate(string ten, Func<string> f) { string s; try { s = f(); } catch (Exception e) { s = "ngoại lệ " + e.Message; } k.Dung("G9r " + ten, s == "", s); };
        double q2 = 2.6 * 2.6 / 100;

        // ----- nước ngoài nhà -----
        ca("cau nhac Q ngoai nha: moi truong hop va moi bien", delegate
        {
            Func<bool, double, double, string> n = delegate(bool dien, double q, double t) { return HongBom.NhacNgoai(dien, q, t, "MA_DIEN", "MA_T"); };
            string cho1h = "H.1.3.3 cho lấy 1 h khi Q theo Bảng H.2–H.4 đến 15 l/s (nhà F1–F4) hoặc đến 20 l/s (nhà F5)", ngoaiLe = "Dưới 3 h chỉ khi thuộc ngoại lệ H.1.3.3", duoi1 = "H.1.3.3 không có mức nào dưới 1 h";
            if (n(false, 0, 3) != "") return "không thuộc diện, Q 0: " + n(false, 0, 3);
            if (!n(false, 20, 3).Contains("Q ngoài nhà 20 l/s KHÔNG cộng vào Q bơm: MA_DIEN = Không")) return n(false, 20, 3);
            if (!n(true, 0, 3).Contains("Q ngoài = 0") || !n(true, 0, 3).Contains("(2.3.2)")) return n(true, 0, 3);
            object[,] c = { { 10.0, 3.0, cho1h }, { 20.0, 3.0, cho1h }, { 20.1, 3.0, "" }, { 60.0, 5.0, "" }, { 15.0, 1.0, "" }, { 15.1, 1.0, ngoaiLe }, { 20.0, 2.0, ngoaiLe }, { 30.0, 2.99, ngoaiLe }, { 10.0, 2.0, "" }, { 10.0, 0.5, duoi1 }, { 30.0, 0.0, duoi1 } };
            for (int i = 0; i < c.GetLength(0); i++)
            {
                double q = (double)c[i, 0], t = (double)c[i, 1]; string s = n(true, q, t), dau = "Q ngoài nhà " + SoVn.VietGon(q, 3) + " l/s tính vào Q bơm, bể trữ " + SoVn.VietGon(t, 2) + " h (MA_T); cột áp tuyến ngoài nhà CHƯA tính, kiểm riêng";
                string mong = dau + ((string)c[i, 2] == "" ? "" : ". " + c[i, 2]); if (s != mong) return "Q " + q + " t " + t + ": " + s;
            }
            return "";
        });
        ca("K18, dong nuoc ngoai nha trong bang TONG: chi hien khi co gi phai xem, khong lap o ghi chu", delegate
        {
            double[] qb = new double[3], w = new double[3];
            for (int i = 0; i < 3; i++)        // 0: không nhập; 1: nhập 20 l/s nhưng không thuộc diện; 2: thuộc diện
            {
                DauVaoMang dv = Dv("1", 0.08, 1, 6, 0); string a, c; B b = TT1(dv, out a, out c); double q = i == 0 ? 0 : 20; dv.QNgoai = i == 2 ? q : 0; dv.TNgoaiH = 3;
                dv.NhacNgoai = HongBom.NhacNgoai(i == 2, q, 3, "TL_NGOAI_DIEN", "TL_T_NGOAI"); if (dv.NhacNgoai != "") dv.CanhBaoVao.Add(dv.NhacNgoai);
                MangOng m; KetQuaMang kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) return Loi(kq); TrinhBayTl.DienSo(kq, m, dv, null); qb[i] = kq.Qbom; w[i] = kq.WBe;
                PhepKiem p = Kiem(kq, "K18"); if ((p != null) != (i > 0)) return i + ": K18 " + (p == null ? "không có" : p.GiaTri);
                if (p != null && (p.Muc != MucDat.CanhBao || p.GiaTri != dv.NhacNgoai)) return i + ": " + p.Muc + " " + p.GiaTri;
                int lap = 0; foreach (string s in kq.So.GhiChu) if (s.Contains("Q ngoài nhà")) lap++; if (lap > 0) return i + ": ghi chú lặp câu K18";
                string dong = null; foreach (BangKq t in kq.So.Bang) foreach (string[] h in t.Hang) if (h[0].Contains("nước ngoài nhà")) dong = h[2] + "|" + h[3];
                if (dong != (i == 0 ? null : i == 1 ? "0,000|l/s" : "20,000|l/s")) return i + ": bảng TỔNG '" + dong + "'";
            }
            return qb[1] == qb[0] && w[1] == w[0] && Math.Abs(qb[2] - qb[0] - 20) < 1e-12 && Math.Abs(w[2] - w[0] - 3.6 * 3 * 20) < 1e-9 ? "" : qb[0] + " " + qb[1] + " " + qb[2] + "; " + w[0] + " " + w[1] + " " + w[2];
        });
        ca("ong gop, ong hut sat bom mang them Q ngoai o moi mach; ong khong danh dau thi khong, co cau nhac", delegate
        {
            foreach (int mach in new int[] { 0, 1, 2 }) foreach (int truc in new int[] { 1, 2 }) foreach (int kieu in new int[] { 0, 1, 2 }) foreach (double qn in new double[] { 0, 20 })
            {   // mạch: 0 không họng, 1 họng chung mạch, 2 họng riêng; ống về bơm: 0 không đánh dấu, 1 cả Q, 2 hút
                string vt = "mạch " + mach + " trục " + truc + " kiểu " + kieu + " Q ngoài " + qn + ": "; double[] sp = new double[2], rg = new double[2]; KetQuaMang kq = null; MangOng m;
                for (int i = 0; i < 2; i++)
                {
                    B b = MangHaiTu(mach == 1 ? 0 : -1); if (mach == 2) { b.Ong(0, 0, 300, 10, 300, 50); TuTen(b, 0, 10, 300, "TR"); }
                    DauVaoMang dv = DvRv(mach == 0 ? null : mach == 1 ? HongRv(0.6) : HongRieng(0.6), false); dv.SoTruc = truc; dv.QNgoai = qn; if (i == 1) dv.VeBom.Add(new DoanVeBom { Dn = 100, L = 25, CaQ = kieu == 1, Hut = kieu == 2 });
                    kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) return vt + Loi(kq); sp[i] = mach == 2 ? kq.PBSp : kq.PB; rg[i] = mach == 2 ? kq.PBVt : 0;
                }
                double a = 1.2 * 25 / (100 * KtKN(100)), chung = kq.QNguon + (mach == 2 ? 2.6 : 0) + qn, qs = kieu > 0 ? chung : kq.QNguon / truc, qv = mach != 2 ? 0 : kieu > 0 ? chung : 2.6 / truc;
                if (Math.Abs(sp[1] - sp[0] - a * qs * qs) > 1e-9 || Math.Abs(rg[1] - rg[0] - a * qv * qv) > 1e-9) return vt + (sp[1] - sp[0]) + " tay " + a * qs * qs + "; " + (rg[1] - rg[0]) + " tay " + a * qv * qv;
                KqDoan d = kq.Doan.Find(delegate(KqDoan x) { return x.VeBom; }); if (Math.Abs(d.Q - qs) > 1e-9 || Math.Abs(d.V - 4e-3 * qs / (Math.PI * 0.106 * 0.106)) > 1e-6) return vt + "dòng B1 Q " + d.Q + " v " + d.V;
                if (d.GhiChu.Contains("Q ngoài nhà") != (kieu > 0 && qn > 0)) return vt + "ghi chú dòng B1: " + d.GhiChu;
                if (CoChu(kq.CanhBao, "không mang Q ngoài") != (kieu == 0 && qn > 0)) return vt + "câu nhắc đánh dấu";
            }
            return "";
        });

        // ----- K19: ½ Q mỗi nửa vòng đối chiếu giải mạng -----
        ca("K19: so doi chieu = PB, Q_CT cua chinh phuong an do khi chon giai mang", delegate
        {
            int n = 0;
            for (int hat = 0; hat < 300; hat++) foreach (double pl in new double[] { 0, 0.6 })
            {
                B b = MangNgau(hat); if (b.dq.Dau.Count == 0) continue; HongTl h = pl > 0 ? HongRv(pl) : null; MangOng m; KetQuaMang kq = Tinh(b, DvRv(h, false), out m); if (kq.Loi.Count > 0) continue;
                if (kq.CachGiai != "b212") { if (!double.IsNaN(kq.PBMang)) return "hạt " + hat + ": " + kq.CachGiai + " mà có PBMang"; continue; }
                if (kq.LoiMang != "") return "hạt " + hat + ": " + kq.LoiMang; KetQuaMang g = Tinh(MangNgau(hat), DvRv(h, true), out m); if (g.Loi.Count > 0) return "hạt " + hat + ": " + Loi(g); 
                n++; if (!(Math.Abs(kq.PBMang - g.PB) <= 1e-9 && (g.TuHong != kq.TuHong || Math.Abs(kq.QctMang - g.Qct) <= 1e-8)) || (kq.TuMang != "" && !kq.TuMang.Contains(m.Nut[g.TuHong].Handle))) return "hạt " + hat + " P lăng " + pl + ": " + kq.PBMang + " / " + g.PB + "; " + kq.QctMang + " / " + g.Qct;
            }
            return n > 250 ? "" : n + " mạng";
        });
        ca("K19: vung tu dong, hai phuong an, hai tu: doi chieu dung vung cua phuong an duoc chon, PB lon nhat qua moi tu", delegate
        {
            int n = 0, tuKhac = 0;
            for (int hat = 1; hat < 1200; hat += 2)
            {
                B b = MangNgau(hat); if (b.dq.Dau.Count == 0 || b.dq.Hong.Count < 2) continue; MangOng m; DauVaoMang dv = DvTd(HongRv(0.6), 20, 1); KetQuaMang kq = Tinh(b, dv, out m);
                if (kq.Loi.Count > 0 || kq.CachGiai != "b212" || kq.LoiMang != "" || kq.PhuongAnDauChuDao.Count == 0 || kq.TuHong < 0) continue;
                foreach (NutMang x in m.Nut) if (x.Loai == LoaiNut.DauPhun && !kq.DauHoatDong.Contains(x.Id)) x.Loai = LoaiNut.Thuong;      // chỉ còn đầu của phương án chọn; mọi tủ
                DauVaoMang d = DvRv(HongRv(0.6), true); d.DaGiac = Hop(m, -1); KetQuaMang g = GiaiMang.Giai(m, d); if (g.Loi.Count > 0) return "hạt " + hat + ": " + Loi(g);
                n++; if (g.TuHong != kq.TuHong) tuKhac++; if (!(Math.Abs(kq.PBMang - g.PB) <= 1e-9 && (g.TuHong != kq.TuHong || Math.Abs(kq.QctMang - g.Qct) <= 1e-8))) return "hạt " + hat + ": " + kq.PBMang + " / " + g.PB + "; " + kq.QctMang + " / " + g.Qct;
            }
            return n > 60 && tuKhac > 0 ? "" : n + " mạng, tủ khác " + tuKhac;
        });
        ca("K19: thap hon qua 1 % (PB hoac Q_CT), cao hon qua 1,5 lan => canh bao + goi y; trong nguong => dat; muc nuoc be khong doi ket luan", delegate
        {
            // hạt: tỉ số (PB + P_H), Q_CT với giải mạng; kết luận mong
            object[,] c = { { 651, 0.9694, 0.9791, "THẤP" }, { 2973, 1.0447, 0.9582, "THẤP" }, { 2836, 0.9924, 0.9918, "" }, { 1880, 1.4997, 1.0058, "" }, { 55, 1.5019, 1.0824, "cao hơn nhiều" } };
            for (int i = 0; i < c.GetLength(0); i++) foreach (double zn in new double[] { 0, 5, -3 })
            {
                DauVaoMang dv = DvRv(null, false); dv.ZNuoc = zn; MangOng m; KetQuaMang kq = Tinh(MangNgau((int)c[i, 0]), dv, out m); if (kq.Loi.Count > 0) return Loi(kq); TrinhBayTl.DienSo(kq, m, dv, null);
                string vt = "hạt " + c[i, 0] + " mực nước " + zn + ": ", mong = (string)c[i, 3]; double p = (kq.PB + zn / 100) / (kq.PBMang + zn / 100), q = kq.Qct / kq.QctMang; if (Math.Abs(p - (double)c[i, 1]) > 6e-5 || Math.Abs(q - (double)c[i, 2]) > 6e-5) return vt + "tỉ số " + p + " " + q;
                PhepKiem k19 = Kiem(kq, "K19"); if (k19 == null) return vt + "không có K19"; if (k19.Muc != (mong == "" ? MucDat.Dat : MucDat.CanhBao)) return vt + k19.Muc + " " + k19.GiaTri;
                if (mong != "" && !k19.GiaTri.Contains(mong) || k19.GiaTri.Contains(ThamSoTl.PP_VONG[1]) != (mong != "")) return vt + k19.GiaTri; if (!k19.GiaTri.Contains("PB " + SoVn.Viet(kq.PB, 4) + " / giải mạng " + SoVn.Viet(kq.PBMang, 4))) return vt + k19.GiaTri;
            }
            return "";
        });
        ca("K19: PB thap hon ma Q_CT bang nhau (hong quyet dinh); giai mang khong ra => thong tin; mang cut, giai mang => khong co dong K19", delegate
        {
            MangOng m; DauVaoMang dv = DvRv(HongRv(0.6), false); int hatThap = -1;
            for (int hat = 0; hat < 3000 && hatThap < 0; hat++) { B b = MangNgau(hat); if (b.dq.Dau.Count == 0) continue; KetQuaMang x = Tinh(b, DvRv(HongRv(0.6), false), out m); if (x.Loi.Count == 0 && x.CachGiai == "b212" && x.PB < 0.985 * x.PBMang && x.Qct > 0.992 * x.QctMang) hatThap = hat; }
            if (hatThap < 0) return "không có mạng nào"; KetQuaMang kq = Tinh(MangNgau(hatThap), dv, out m); TrinhBayTl.DienSo(kq, m, dv, null); if (Kiem(kq, "K19").Muc != MucDat.CanhBao) return "hạt " + hatThap + ": " + Kiem(kq, "K19").GiaTri;
            kq = Tinh(MangNgau(hatThap), dv, out m); kq.LoiMang = "thử"; kq.PBMang = kq.QctMang = double.NaN; TrinhBayTl.DienSo(kq, m, dv, null); PhepKiem p = Kiem(kq, "K19"); if (p.Muc != MucDat.ThongTin || p.GiaTri != "không đối chiếu được: thử") return p.Muc + " " + p.GiaTri;
            DauVaoMang d1 = DvRv(null, false), d2 = DvRv(null, true); KetQuaMang cay = Tinh(MangHaiTu(-1), d1, out m); TrinhBayTl.DienSo(cay, m, d1, null); KetQuaMang gm = Tinh(MangNgau(651), d2, out m); TrinhBayTl.DienSo(gm, m, d2, null);
            return cay.CachGiai == "cay" && gm.CachGiai == "giai_mang" && Kiem(cay, "K19") == null && Kiem(gm, "K19") == null ? "" : cay.CachGiai + " " + gm.CachGiai;
        });

        // ----- mạch họng riêng có vòng -----
        ca("vong rieng: hai nua bang nhau => 1/2 QVT = giai mang (tinh tay); lech => 1/2 QVT cao hon, giai mang dung nghiem hai duong song song", delegate
        {
            foreach (bool luon in new bool[] { false, true }) foreach (double x in new double[] { 40, 0 })       // tủ ở góc đối diện (60 | 60 m) hoặc góc (0; 520) (20 | 100 m)
            {
                MangOng m; DauVaoMang dv = DvRv(HongRieng(0.6), luon); KetQuaMang kq = Tinh(VongRieng(65, x, 520.0, "T"), dv, out m); if (kq.Loi.Count > 0) return Loi(kq); double ngan = x == 40 ? 60 : 20, dai = 120 - ngan;
                double vong = luon ? 1 / Math.Pow(1 / Math.Sqrt(ngan) + 1 / Math.Sqrt(dai), 2) : dai / 4, fr = q2 * (5 / KtKN(65) + (2 + 1.2) / KtKN(50) + vong / KtKN(65)), tay = PvtRv(0.6) + 0.012 + 1.2 * fr;      // van cao hơn ống 1,2 m, đoạn đứng DN50
                if (!(Math.Abs(kq.PBVt - tay) <= 1e-9 && Math.Abs(kq.Rc - PvtRv(0.6) - 0.012 - fr) <= 1e-9)) return "giải mạng " + luon + " x " + x + ": PB_VT " + kq.PBVt + " tay " + tay + ", R_c " + kq.Rc;
                TrinhBayTl.DienSo(kq, m, dv, null); BuocTinh bt = Buoc(kq, "Áp cần tại nguồn họng"); if (bt == null || !bt.Ten.EndsWith(" T") || bt.KetQua != SoVn.Viet(kq.Rc, 5) || bt.ThaySo.Contains("½ QVT") == luon) return bt == null ? "không có bước" : bt.Ten + ": " + bt.ThaySo + " = " + bt.KetQua;
            }
            return "";
        });
        ca("vong rieng: tu bat loi chon theo giai mang (tu xa), khong phai tu sat cho cap co mot nua dai gan tron vong", delegate
        {
            MangOng m, m1; KetQuaMang kq = Tinh(VongRieng(65, 2.0, 500.0, "GAN", 40.0, 520.0, "XA"), DvRv(HongRieng(0.6), false), out m), gan = Tinh(VongRieng(65, 2.0, 500.0, "GAN"), DvRv(HongRieng(0.6), false), out m1); if (kq.Loi.Count + gan.Loi.Count > 0) return Loi(kq) + Loi(gan);
            if (m.Nut[kq.TuHong].Handle != "XA" || !(gan.Rc > kq.Rc + 1e-3)) return m.Nut[kq.TuHong].Handle + " " + kq.Rc + " / " + gan.Rc; string noi = "; theo ½ QVT thì tủ (handle GAN) cần " + SoVn.Viet(gan.Rc, 5) + ",";
            return kq.ThayRc.Contains("tủ bất lợi chọn theo giải mạng") && kq.ThayRc.Contains(noi) && !gan.ThayRc.Contains("theo ½ QVT thì") ? "" : kq.ThayRc + " | " + gan.ThayRc;      // kiểm tay theo ½ QVT ra tủ khác: thuyết minh phải nói trước
        });
        ca("vong rieng thieu DN: bao loi ro, ca hai cach giai", delegate
        {
            foreach (bool luon in new bool[] { false, true }) { MangOng m; string s = Loi(Tinh(VongRieng(0, 40.0, 520.0, "T"), DvRv(HongRieng(0.6), luon), out m)); if (!s.StartsWith("Đoạn thiếu DN")) return "'" + s + "'"; }
            return "";
        });
        ca("mach hong rieng ngau nhien: PB_VT theo 1/2 QVT khong thap hon giai mang cua tu nao; giai mang = tu bat loi nhat", delegate
        {
            int n = 0, vong = 0, coCau = 0;
            for (int hat = 0; hat < 250; hat++)
            {
                MangOng m; DauVaoMang d0 = DvRv(HongRieng(0.6), false), d1 = DvRv(HongRieng(0.6), true); KetQuaMang nua = Tinh(RiengNgau(hat, 3), d0, out m); d1.DaGiac = d0.DaGiac; KetQuaMang gm = GiaiMang.Giai(m, d1);
                string l = Loi(nua) + Loi(gm); if (l.Contains("nội bộ") || l.Contains("không ra")) return "hạt " + hat + ": " + l; if (l != "" || nua.TuHong < 0) continue;        // TuHong < 0: không tủ nào nối nguồn họng
                List<int> tu = new List<int>(); foreach (NutMang x in m.Nut) if (x.Loai == LoaiNut.Hong) tu.Add(x.Id); double mx = 0, mxN = 0, rcN = 0; int cN = -1;
                foreach (int c in tu)      // từng tủ một, cùng mạng
                {
                    foreach (int v in tu) m.Nut[v].Loai = v == c ? LoaiNut.Hong : LoaiNut.Thuong; KetQuaMang kq = GiaiMang.Giai(m, d1); if (kq.Loi.Count == 0 && kq.TuHong == c) mx = Math.Max(mx, kq.PBVt);
                    kq = GiaiMang.Giai(m, d0); if (kq.Loi.Count == 0 && kq.TuHong == c && kq.PBVt > mxN) { mxN = kq.PBVt; rcN = kq.Rc; cN = c; }
                }
                // tủ khác nặng hơn theo ½ QVT thì thuyết minh nêu đúng tủ đó và R_c của nó
                bool cau = nua.ThayRc.Contains("; theo ½ QVT thì tủ "), canCau = nua.ThayRc.Contains("½ QVT)") && mxN > nua.PBVt + 1e-6; if (cau) coCau++;
                if (cau != canCau || (cau && !nua.ThayRc.Contains((m.Nut[cN].Handle != "" ? "(handle " + m.Nut[cN].Handle + ")" : "") + " cần " + SoVn.Viet(rcN, 5) + ","))) return "hạt " + hat + ": " + nua.ThayRc + " | nặng nhất theo ½ QVT " + m.Nut[cN].Handle + " " + rcN + " PB_VT " + mxN + " / " + nua.PBVt;
                n++; if (nua.ThayRc.Contains("½ QVT")) vong++; if (!(nua.PBVt >= mx - 1e-9 && Math.Abs(gm.PBVt - mx) <= 1e-9)) return "hạt " + hat + ": ½ QVT " + nua.PBVt + ", giải mạng " + gm.PBVt + ", từng tủ " + mx;
            }
            return n > 150 && vong > 80 && coCau > 20 ? "" : n + " mạng, " + vong + " có vòng, " + coCau + " có tủ khác nặng hơn theo ½ QVT";
        });

        // ----- GGA: đoạn ngắn cỡ lớn, lưu lượng nhỏ (A-4) -----
        ca("GGA: luoi nho suc can rat nho van ra, dung phuong trinh", delegate
        {
            foreach (double[] lg in new double[][] { new double[] { -8.57, -5.23 }, new double[] { -10, -4 }, new double[] { -9, -8 }, new double[] { -7, -3 } }) foreach (int soDau in new int[] { 2, 5 }) for (int hat = 0; hat < 400; hat++)
            {
                LuoiCon l = LuoiNgau(hat, 8, 11, soDau, lg[0], lg[1]); double p, mn = double.PositiveInfinity; KqLuoi kl = GiaiLuoi.GiaiTheoQ1(l, 1.2, out p); string vt = "lg a " + lg[0] + " đầu " + soDau + " hạt " + hat + ": ";
                if (kl.Loi != "" || kl.SaiSo > GiaiLuoi.SAI_SO_MAX) return vt + kl.Loi + " " + kl.SaiSo;
                for (int i = 0; i < l.Doan.Count; i++) { int u = l.Doan[i][0], v = l.Doan[i][1]; double q = kl.Q[i], e = kl.P[u] - kl.P[v] + (l.Z[u] - l.Z[v]) / 100 - l.A[i] * q * Math.Abs(q); if (Math.Abs(e) > 0.5e-8 * Math.Abs(q) + 1e-12) return vt + "đoạn " + i + " lệch " + e + " MPa, Q " + q; }
                for (int i = 1; i < l.SoNut; i++) if (l.K[i] > 0) { mn = Math.Min(mn, kl.QDau[i]); if (Math.Abs(kl.QDau[i] - l.K[i] * Math.Sqrt(Math.Max(0, kl.P[i]))) > 1e-9) return vt + "đầu " + i; }
                if (Math.Abs(mn - 1.2) > 1e-7) return vt + "q nhỏ nhất " + mn;
            }
            return "";
        });
    }

    // ===================== G9s (review cuối đợt D, 23/12): nhà đối xứng hẳn mà tải hai bên khác nhau, vòng DN lớn, nguồn họng bấm giữa ống =====================
    // nhà W × H có vòng quanh + ống ngang cách đều (mỗi chuỗi của tai một hàng, từ hàng có nguồn), nguồn giữa cạnh dưới = trên trục đối xứng; mỗi chữ số = số đầu (0..2) của nhánh tại x = (i + 0,5)·W/n; tủ ở góc xa
    static B NhaVong(double W, double H, int dnV, bool coTu, params string[] tai)
    {
        B b = new B(); double h = H / (tai.Length - 1);
        b.Ong(0, 0, 0, 0, H, dnV); b.Ong(0, W, 0, W, H, dnV); b.Ong(0, W / 2, 0, W / 2, -5, 100); b.Nguon(W / 2, -5, 0); if (coTu) TuTen(b, 0, W, H, "T1");
        for (int j = 0; j < tai.Length; j++)
        {
            b.Ong(0, 0, j * h, W, j * h, dnV);
            for (int i = 0; i < tai[j].Length; i++)
            {
                int n = tai[j][i] - '0'; if (n == 0) continue;
                b.Chuoi(0, (i + 0.5) * W / tai[j].Length, j * h, 0, j == tai.Length - 1 ? -1 : 1, n == 1 ? new double[] { 1 } : new double[] { 1, 2.5 }, n == 1 ? new int[] { 25 } : new int[] { 32, 25 }, null);
            }
        }
        return b;
    }
    static void G9s(ThuKiem k)
    {
        Action<string, Func<string>> ca = delegate(string ten, Func<string> f) { string s; try { s = f(); } catch (Exception e) { s = "ngoại lệ " + e.Message; } k.Dung("G9s " + ten, s == "", s); };
        // khe bỏ của vòng (hay hai cách đi trong khối) bằng nhau hẳn ⇒ tính cả hai, lấy PB lớn: trước đây lấy một phía theo chiều vẽ, nhà vẽ lật gương ra PB khác tới 34 % (vòng đơn), 80 % (khối nhiều vòng)
        Func<Func<B>, bool, int, string> guong = delegate(Func<B> dung, bool tu, int itNhat)
        {
            double[] pb = new double[4]; int toHop = 0;
            for (int l = 0; l < 4; l++)
            {
                B b = dung(); if (l == 1 || l == 2) Lat(b, l - 1); if (l == 3) CatDoi(b); MangOng m; DauVaoMang dv = DvRv(tu ? HongRv(0.12) : null, false); KetQuaMang kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) return l + ": " + Loi(kq);
                pb[l] = kq.PB; double qm, vc = VetCanPB(m, dv, out toHop, out qm); if (!(Math.Abs(vc - kq.PB) <= 1e-12)) return l + ": PB " + kq.PB + ", vét cạn " + toHop + " tổ hợp " + vc; if (!(kq.PB >= kq.PBMang)) return l + ": PB " + kq.PB + " < giải mạng " + kq.PBMang;
                if (!(Math.Abs(pb[l] / pb[0] - 1) <= 1e-9)) return "bản " + l + ": PB " + pb[l] + " / " + pb[0];
            }
            return toHop < itNhat ? "chỉ " + toHop + " tổ hợp" : "";
        };
        foreach (string[] t in new string[][] { new string[] { "102222", "222022" }, new string[] { "222111", "122222" }, new string[] { "121221", "122002" }, new string[] { "202222", "012220" } }) foreach (int dn in new int[] { 50, 80 })
        {
            string[] tai = t; int d = dn; ca("vong don 24 x 12 m doi xung DN" + dn + ", tai " + tai[0] + "/" + tai[1] + ": lat guong, cat khuc cung PB = vet can", delegate { return guong(delegate { return NhaVong(24, 12, d, false, tai); }, false, 2); });
        }
        ca("khoi 4 vong 24 x 32 m doi xung, tu o goc: lat guong, cat khuc cung PB = vet can", delegate { return guong(delegate { return NhaVong(24, 32, 65, true, "2202", "0222", "2212", "2202", "2202"); }, true, 2); });
        ca("khoi 3 vong 24 x 24 m doi xung, khong tu: lat guong, cat khuc cung PB = vet can", delegate { return guong(delegate { return NhaVong(24, 24, 80, false, "0222", "2122", "2222", "2220"); }, false, 2); });

        // hai chữ T lệch nhau vài cm trên ống DN300: tổn thất đoạn đó ≈ 1e-9 MPa, GGA tính tuyến tính ⇒ tổng tổn thất dọc đường khác hiệu áp nút một chút, không phải lỗi
        ca("vong DN300 108 x 24 m, nhanh hai phia lech 55 mm: giai mang moi truong hop ra ket qua, PB nhu khi lech 60 mm", delegate
        {
            double[] pb = new double[2];
            for (int i = 0; i < 2; i++)
            {
                B b = new B(); double lech = i == 0 ? 0.055 : 0.06; b.Ong(0, 0, 0, 108, 0, 300); b.Ong(0, 108, 0, 108, 24, 300); b.Ong(0, 108, 24, 0, 24, 300); b.Ong(0, 0, 24, 0, 0, 300); b.Ong(0, 54.7, 0, 54.7, -6, 300); b.Nguon(54.7, -6, 0);
                for (double x = 1.5; x < 107.5; x += 3) { b.Chuoi(0, x, 0, 0, 1, new double[] { 1.5 }, new int[] { 25 }, null); b.Chuoi(0, x + lech, 0, 0, -1, new double[] { 1.5 }, new int[] { 25 }, null); }
                DauVaoMang dv = DvRv(null, true); dv.HangOng = new Dictionary<int, HangB2>(); dv.DaGiac = new List<double[]> { new double[] { 54.2, -20 }, new double[] { 60.2, -20 }, new double[] { 60.2, 20 }, new double[] { 54.2, 20 } };
                MangOng m; KetQuaMang kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) return "lệch " + lech + ": " + Loi(kq); pb[i] = kq.PB;
            }
            return Math.Abs(pb[0] - pb[1]) <= 1e-7 ? "" : pb[0] + " / " + pb[1];
        });

        // nguồn họng bấm giữa ống (chưa tách nút) khi có hai mạch họng riêng
        ca("nguon hong bam giua ong, hai mach hong rieng: thu tu ve khong doi PB_VT", delegate
        {
            double[] pb = new double[2];
            for (int i = 0; i < 2; i++)
            {
                B b = MangHaiTu(-1); b.Tang(1, "2", 4.2, 3.6); b.dq.NguonHong = new double[] { 5, 300, 0 };
                foreach (int t in i == 0 ? new int[] { 0, 1 } : new int[] { 1, 0 }) { b.Ong(t, 0, 300, 20, 300, 65); TuTen(b, t, 20, 300, "T" + (t + 1)); }
                MangOng m; KetQuaMang kq = Tinh(b, DvRv(HongRieng(0.35), false), out m); if (kq.Loi.Count > 0) return i + ": " + Loi(kq) + (m.CanhBao.Count > 0 ? " | " + m.CanhBao[0] : ""); if (m.Nut[kq.TuHong].Handle != "T2") return i + ": " + m.Nut[kq.TuHong].Handle; pb[i] = kq.PBVt;
            }
            return pb[0] == pb[1] ? "" : pb[0] + " / " + pb[1];
        });

        // ----- K19 khi mạch họng riêng có vòng: PB_VT cũng tính theo ½ QVT nên phải đối chiếu bằng số giải mạng của CHÍNH mạch đó -----
        Func<KetQuaMang, string, string, string> o = delegate(KetQuaMang kq, string kyHieu, string cot)      // ô của dòng có ký hiệu này ở bảng TỔNG; null: không có dòng
        {
            BangKq t = kq.So.Bang.Find(delegate(BangKq x) { return x.Ten == "TỔNG"; }); int c = Array.IndexOf(t.Cot, cot);
            foreach (string[] h in t.Hang) if (h[1] == kyHieu) return h[c]; return null;
        };
        // ống họng riêng vẽ hở, hay bấm trượt nguồn họng: phần rời tự lấy nguồn ở đầu hở, bỏ sót tổn thất phía trước ⇒ phải báo (kiểm chứng cuối đợt D: PB thấp hơn 30 %)
        ca("mach hong rieng ho ong, bam truot nguon hong: bao noi tu lay nguon", delegate
        {
            // {hở (m), x nguồn họng bấm (NaN = chưa bấm), 1 = phải báo}
            foreach (double[] c in new double[][] { new double[] { 0, -5, 0 }, new double[] { 0.7, -5, 1 }, new double[] { 0.7, double.NaN, 1 }, new double[] { 0, 90, 1 }, new double[] { 0, double.NaN, 0 } })
            {
                B b = MangHaiTu(-1); b.Ong(0, -5, 300, 150, 300, 50); b.Ong(0, 150 + c[0], 300, 154, 300, 50); b.Ong(0, 5, 300, 5, 298, 50); TuTen(b, 0, 5, 298, "GAN"); TuTen(b, 0, 154, 300, "XA");
                if (!double.IsNaN(c[1])) b.dq.NguonHong = new double[] { c[1], c[1] > 0 ? 100 : 300, 0 };
                MangOng m; KetQuaMang kq = Tinh(b, DvRv(HongRieng(0.15), false), out m); if (kq.Loi.Count > 0) return Loi(kq); string s = c[0] + "/" + c[1] + ": ";
                string bao = m.CanhBao.Find(delegate(string t) { return t.Contains("tự lấy nguồn tại đầu ống hở"); }) ?? "", hong = kq.CanhBao.Find(delegate(string t) { return t.StartsWith("Mạch họng riêng: PB_VT"); }) ?? "";
                if ((bao != "") != (c[2] == 1)) return s + "báo '" + bao + "'"; if (c[0] > 0 && !bao.Contains("(150,7; 300)")) return s + bao;
                if (!hong.Contains("nguồn họng (nút tại " + (m.Nut[kq.TuHong].Handle == "XA" && c[0] > 0 ? "150,7" : "-5") + "; 300 m)")) return s + hong;
            }
            return "";
        });
        ca("K19 hong rieng co vong, sprinkler cay hoac vong: so doi chieu = PB khi chon giai mang", delegate
        {
            int n = 0, vt = 0;
            foreach (bool vong in new bool[] { false, true }) foreach (int dn in new int[] { 50, 65 }) foreach (double pl in new double[] { 0.05, 0.6 }) foreach (object[] tu in new object[][] {
                new object[] { 2.0, 500.0, "GAN" }, new object[] { 40.0, 520.0, "XA" }, new object[] { 2.0, 500.0, "GAN", 30.0, 520.0, "XA" } })
            {
                string tt = (vong ? "vòng" : "cây") + " DN" + dn + " P lăng " + pl + " " + tu.Length / 3 + " tủ: "; Func<bool, KetQuaMang> giai = delegate(bool luon)
                {
                    MangOng m; DauVaoMang dv = DvRv(HongRieng(pl), luon); dv.ZNuoc = 3; KetQuaMang kq = Tinh(ThemVongRieng(vong ? NhaVong(24, 12, 65, false, "0212", "2202") : MangHaiTu(-1), dn, tu), dv, out m); if (kq.Loi.Count == 0) TrinhBayTl.DienSo(kq, m, dv, null); return kq;
                };
                KetQuaMang nua = giai(false), gm = giai(true); if (nua.Loi.Count + gm.Loi.Count > 0) return tt + Loi(nua) + Loi(gm);
                if (nua.LoiMang != "" || !(Math.Abs(nua.PBMang - gm.PB) <= 1e-9 && Math.Abs(nua.QctMang - gm.Qct) <= 1e-8)) return tt + nua.LoiMang + nua.PBMang + " / " + gm.PB;
                PhepKiem p = Kiem(nua, "K19"); if (p == null || !p.GiaTri.Contains("áp sau bơm gấp " + SoVn.VietGon((nua.PB + nua.PH) / (gm.PB + gm.PH), 3) + " lần")) return tt + (p == null ? "không có K19" : p.GiaTri); if (Kiem(gm, "K19") != null || !double.IsNaN(gm.PBMang)) return tt + "giải mạng mà có K19";
                BuocTinh b1 = Buoc(nua, "Áp cần tại nguồn họng"), b2 = Buoc(gm, "Áp cần tại nguồn họng"); int i = b1.ThaySo.IndexOf("cả đường mất "); if (i < 0 || !b2.ThaySo.Contains(b1.ThaySo.Substring(i + 13).Split(';')[0] + " (giải mạng)")) return tt + b1.ThaySo + " | " + b2.ThaySo;
                if (!b1.CanCu.Contains("B.2.12 [KBT:22]") || b1.CanCu.Contains("TL_PP_VONG") || !b2.CanCu.Contains("TL_PP_VONG")) return tt + b1.CanCu + " | " + b2.CanCu;
                n++; if (nua.PBVt > nua.PBSp && nua.PBVt > gm.PBVt * 1.005) vt++;
            }
            return n == 24 && vt > 3 ? "" : n + " lượt, họng quyết định " + vt;
        });
        ca("hong rieng khong vong, tu ao: khong co K19, khong trich B.2.12", delegate
        {
            foreach (bool ao in new bool[] { false, true })
            {
                B b = MangHaiTu(-1); if (!ao) { b.Ong(0, 0, 300, 10, 300, 50); b.dq.NguonHong = new double[] { 0, 300, 0 }; TuTen(b, 0, 10, 300, "TR"); } MangOng m; DauVaoMang dv = DvRv(HongRieng(0.6), false); KetQuaMang kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) return Loi(kq);
                TrinhBayTl.DienSo(kq, m, dv, null); BuocTinh bt = Buoc(kq, "Áp cần tại nguồn họng"); if (Kiem(kq, "K19") != null || kq.TuHong >= 0 == ao || bt.CanCu != "TCVN 7336:2021 B.2.5, B.3.9" || bt.ThaySo.Contains("giải mạng")) return "tủ ảo " + ao + ": " + bt.CanCu + " " + bt.ThaySo;
            }
            return "";
        });
        ca("bang TONG: hong rieng co dong PB_sp / PB_VT, PB = so lon hon; hong chung, khong hong thi khong", delegate
        {
            foreach (int kieu in new int[] { 0, 1, 2 })
            {
                B b = MangHaiTu(kieu == 1 ? 0 : -1); if (kieu == 2) { b.Ong(0, 0, 300, 10, 300, 50); b.dq.NguonHong = new double[] { 0, 300, 0 }; TuTen(b, 0, 10, 300, "TR"); }
                MangOng m; DauVaoMang dv = DvRv(kieu == 0 ? null : kieu == 1 ? HongRv(0.6) : HongRieng(0.6), false); KetQuaMang kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) return Loi(kq); TrinhBayTl.DienSo(kq, m, dv, null);
                string mong = kieu < 2 ? null : SoVn.Viet(kq.PBSp, 4) + " / " + SoVn.Viet(kq.PBVt, 4); if (o(kq, "PB_sp / PB_VT", "Giá trị") != mong) return kieu + ": " + o(kq, "PB_sp / PB_VT", "Giá trị"); if (kieu == 2 && !(kq.PB == Math.Max(kq.PBSp, kq.PBVt) && kq.PBVt > kq.PBSp)) return "PB " + kq.PB;
            }
            return "";
        });
        ca("ong hut qua 2,8 m/s ma duoi 10 m/s: K5, dong v_max cung do", delegate
        {
            foreach (bool hut in new bool[] { false, true })
            {
                MangOng m; DauVaoMang dv = DvRv(null, false); dv.VeBom.Add(new DoanVeBom { Dn = 50, L = 4, CaQ = !hut, Hut = hut }); KetQuaMang kq = Tinh(MangHaiTu(-1), dv, out m); if (kq.Loi.Count > 0) return Loi(kq); TrinhBayTl.DienSo(kq, m, dv, null);
                double v = kq.Doan.Find(delegate(KqDoan d) { return d.VeBom; }).V; if (!(v > 2.8 && kq.VMax < 10)) return "v " + v + " v_max " + kq.VMax; BangKq t = kq.So.Bang.Find(delegate(BangKq x) { return x.Ten == "TỔNG"; });
                MucDat mu = t.MucHang[t.Hang.FindIndex(delegate(string[] h) { return h[1] == "v_max"; })]; if (Kiem(kq, "K5").Muc != (hut ? MucDat.KhongDat : MucDat.Dat) || mu != Kiem(kq, "K5").Muc) return "hút " + hut + ": K5 " + Kiem(kq, "K5").Muc + ", bảng TỔNG " + mu;
            }
            return "";
        });
        ca("tu khong noi nguon: khong tinh vao ap lon nhat, K10, K17", delegate
        {
            foreach (bool hong in new bool[] { true, false })      // họng chung mạch, không tính họng (họng riêng: mạch rời nào có tủ cũng tự có nguồn)
            {
                double[] ap = new double[2]; int[] so = new int[2];
                for (int i = 0; i < 2; i++)
                {
                    B b = MangHaiTu(0); b.Tang(1, "hầm", -30, 3); if (i == 1) { b.Ong(1, 500, 500, 510, 500, 50); TuTen(b, 1, 510, 500, "ROI"); }
                    MangOng m; DauVaoMang dv = DvRv(hong ? HongRv(0.35) : null, false); KetQuaMang kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) return hong + ": " + Loi(kq); ap[i] = kq.ApTuMax; so[i] = kq.DsTuVuot.Count;
                    if (i == 1 && kq.DsTuVuot.Exists(delegate(string s) { return s.Contains("ROI"); })) return hong + ": " + string.Join("; ", kq.DsTuVuot.ToArray()); if (i == 1 && !m.Nut.Exists(delegate(NutMang x) { return x.Handle == "ROI" && x.Z < -25; })) return "không có tủ rời ở tầng hầm";
                }
                if (!(ap[0] == ap[1]) || so[0] != so[1]) return hong + ": " + ap[0] + " / " + ap[1] + ", " + so[0] + " / " + so[1];
            }
            return "";
        });
        ca("can cu: giai mang ghi ro thay 50 % cua B.2.12; Q ngoai ghi ro la suy ra; W co nuoc ngoai nha thi trich H.1.3.3", delegate
        {
            MangOng m; DauVaoMang dv = DvRv(null, true); dv.QNgoai = 20; dv.TNgoaiH = 3; dv.NhacNgoai = "x"; KetQuaMang kq = Tinh(VongDeu(4, 1, 601, 5, 0), dv, out m); if (kq.Loi.Count > 0) return Loi(kq); TrinhBayTl.DienSo(kq, m, dv, null);
            foreach (string ten in new string[] { "Phương pháp", "Mạng vòng / lưới" }) { BuocTinh bt = Buoc(kq, ten); if (bt == null || !bt.CanCu.Contains("thay cho 50 %") || bt.CanCu.Contains("Hình B.1")) return ten + ": " + (bt == null ? "không có" : bt.CanCu); }
            if (!Buoc(kq, "Lưu lượng bơm").CanCu.Contains("suy ra từ B.3.8 và H.1.5.3") || !o(kq, "Q_ngoài", "Căn cứ").Contains("suy ra từ")) return Buoc(kq, "Lưu lượng bơm").CanCu;
            string w1 = o(kq, "W", "Căn cứ"); dv.QNgoai = 0; TrinhBayTl.DienSo(kq, m, dv, null); return w1.Contains("H.1.3.3") && !o(kq, "W", "Căn cứ").Contains("H.1.3.3") ? "" : w1;
        });
    }

    // ===================== G9t (review cuối đợt D, 23/12): đầu ngang nhau ở hàng cuối, K19 nhiều tủ, và số tính tay ở chỗ ca cũ chỉ so các bản vẽ với nhau =====================
    // vòng W × H (nửa trái DN dnT, nửa phải DN dnP), nguồn giữa cạnh dưới; nhánh tại xs ở hai cạnh ngang, chữ số = số đầu (0..3), đầu thứ nhất cách vòng 1,5 m rồi mỗi 3 m; haiPhia: nhánh cả trong lẫn ngoài vòng (duoi, tren dài gấp đôi)
    static B NhaBaDau(double W, double H, double[] xs, string duoi, string tren, int dnT, int dnP, bool haiPhia)
    {
        B b = new B(); double g = W / 2; int nx = xs.Length;
        b.Ong(0, 0, 0, g, 0, dnT); b.Ong(0, g, 0, W, 0, dnP); b.Ong(0, W, 0, W, H, dnP); b.Ong(0, W, H, g, H, dnP); b.Ong(0, g, H, 0, H, dnT); b.Ong(0, 0, H, 0, 0, dnT); b.Ong(0, g, 0, g, -5, 100); b.Nguon(g, -5, 0);
        for (int i = 0; i < 2 * nx * (haiPhia ? 2 : 1); i++)
        {
            bool d = i % 2 == 0; int c = i / 2, n = (d ? duoi : tren)[c] - '0'; if (n == 0) continue; double[] L = new double[n]; int[] dn = new int[n];
            for (int j = 0; j < n; j++) { L[j] = j == 0 ? 1.5 : 3; dn[j] = n - j >= 3 ? 40 : n - j == 2 ? 32 : 25; }
            b.Chuoi(0, xs[c % nx], d ? 0 : H, 0, d == c < nx ? 1 : -1, L, dn, null);
        }
        return b;
    }
    // đoạn có nước nằm trong hộp (theo hai mút)
    static List<KqDoan> DoanTrong(KetQuaMang kq, MangOng m, double x0, double y0, double x1, double y1)
    {
        return kq.Doan.FindAll(delegate(KqDoan d)
        {
            if (d.Doan < 0 || Math.Abs(d.Q) < 1e-12) return false; NutMang p = m.Nut[m.Doan[d.Doan].Tu], q = m.Nut[m.Doan[d.Doan].Toi];
            return Math.Min(p.X, q.X) >= x0 - 1e-6 && Math.Max(p.X, q.X) <= x1 + 1e-6 && Math.Min(p.Y, q.Y) >= y0 - 1e-6 && Math.Max(p.Y, q.Y) <= y1 + 1e-6;
        });
    }
    static void G9t(ThuKiem k)
    {
        Action<string, Func<string>> ca = delegate(string ten, Func<string> f) { string s; try { s = f(); } catch (Exception e) { s = "ngoại lệ " + e.Message; } k.Dung("G9t " + ten, s == "", s); };

        // ----- hàng cuối chỉ lấy một phần các đầu ngang nhau: kết quả = PB lớn nhất qua MỌI cách lấy (vét cạn: xoá bớt đầu trên bản vẽ rồi tính cả nhà), không đổi khi xoay, lật nhà -----
        // ngang(x, y): toạ độ các đầu ngang nhau với đầu tại (x; y). ra = {PB nhỏ nhất, PB lớn nhất của các cách lấy, số đầu ngang nhau}; 0 đầu: không nhóm nào bị lấy một phần
        Func<Func<B>, double, Func<double, double, double[][]>, double[], string> hangCuoi = delegate(Func<B> nha, double S, Func<double, double, double[][]> ngang, double[] ra)
        {
            double pb0 = 0; ra[2] = 0;
            for (int l = 0; l < 8; l++)
            {
                B b = nha(); if ((l & 1) != 0) Lat(b, 0); if ((l & 2) != 0) Lat(b, 1); if ((l & 4) != 0) Lat(b, 2); MangOng m; KetQuaMang kq = Tinh(b, DvTd(null, S, 1), out m); if (kq.Loi.Count > 0) return "hướng " + l + ": " + Loi(kq);
                if (l > 0) { if (!(Math.Abs(kq.PB / pb0 - 1) <= 1e-9)) return "hướng " + l + ": PB " + kq.PB + " / " + pb0; continue; }
                pb0 = kq.PB; HashSet<string> vung = new HashSet<string>(); foreach (int h in kq.DauHoatDong) vung.Add(m.Nut[h].Handle); List<string> nhom = null; bool noi = kq.PhuongAnDauChuDao.Exists(delegate(string s) { return s.StartsWith("Hàng cuối"); });
                foreach (DauTho d in b.dq.Dau)
                {
                    List<string> t = new List<string>(); foreach (double[] p in ngang(d.X, d.Y)) foreach (DauTho e in b.dq.Dau) if (Math.Abs(e.X - p[0]) + Math.Abs(e.Y - p[1]) < 1e-6 && !t.Contains(e.Handle)) t.Add(e.Handle);
                    if (vung.Contains(d.Handle) && !t.TrueForAll(vung.Contains)) { nhom = t; break; }
                }
                if (nhom == null) { if (noi) return "có dòng 'Hàng cuối' mà mọi nhóm đều lấy đủ"; continue; }
                int lay = nhom.FindAll(vung.Contains).Count; double qLon = 0; ra[0] = 1e9; ra[1] = 0; ra[2] = nhom.Count;
                for (int c = 0; c < 1 << nhom.Count; c++)
                {
                    int dem = 0; for (int i = 0; i < nhom.Count; i++) dem += c >> i & 1; if (dem != lay) continue;
                    B a = nha(); a.dq.Dau.RemoveAll(delegate(DauTho d) { int i = nhom.IndexOf(d.Handle); return i < 0 ? !vung.Contains(d.Handle) : (c >> i & 1) == 0; }); MangOng ma; KetQuaMang ka = Tinh(a, DvRv(null, false), out ma); if (ka.Loi.Count > 0) return Loi(ka);
                    ra[0] = Math.Min(ra[0], ka.PB); ra[1] = Math.Max(ra[1], ka.PB); qLon = Math.Max(qLon, ka.Qbom);
                }
                if (!(Math.Abs(kq.PB - ra[1]) <= 1e-9)) return "PB " + kq.PB + ", vét cạn lấy " + lay + "/" + nhom.Count + " đầu: " + ra[0] + " … " + ra[1]; if (!(Math.Abs(kq.Qbom - qLon) <= 1e-9)) return "Qbom " + kq.Qbom + ", vét cạn " + qLon;
                if (ra[1] - ra[0] > 1e-9 && !noi) return "không có dòng 'Hàng cuối': " + ra[0] + " … " + ra[1];
            }
            return "";
        };
        double[] xs5 = { 1.6, 4.8, 8, 11.2, 14.4 }, xs6 = { 2, 6, 10, 14, 18, 22 };
        ca("vung tu dong 16 x 20 m, dau thu 19 co hai dau ngang nhau: PB lon cua hai cach lay, 8 huong nhu nhau", delegate
        {
            double[] ra = new double[3]; string s = hangCuoi(delegate { return NhaBaDau(16, 20, xs5, "03333", "33333", 80, 80, false); }, 180, delegate(double x, double y) { return new double[][] { new double[] { x, y }, new double[] { 16 - x, y } }; }, ra);
            return s != "" ? s : ra[2] == 2 && Math.Abs(ra[0] - 0.25838) < 1e-5 && Math.Abs(ra[1] - 0.35547) < 1e-5 ? "" : ra[0] + " … " + ra[1];
        });
        ca("vung tu dong, nhanh ca hai phia vong (toi 4 dau ngang nhau): PB lon nhat cua moi cach lay, 8 huong nhu nhau", delegate
        {
            GiaiMang.VungMax = 0; try {      // vét cạn chỉ cho vùng lấy từ đầu xa nhất: tắt vùng (c)
            int[] lech = new int[5];
            for (int hat = 0; hat < 80; hat++)
            {
                Random r = new Random(hat); string[] t = { "", "" }; for (int i = 0; i < 20; i++) t[i % 2] += r.Next(5) == 0 || i == 14 ? "0" : "1"; double[] ra = new double[3];      // i = 14: nhánh ngoài tại x = 8 trùng ống nguồn
                string s = hangCuoi(delegate { return NhaBaDau(16, 8, xs5, t[0], t[1], 50, 50, true); }, 9.6 * r.Next(3, 14) - 1, delegate(double x, double y) { double g = y < 4 ? 0 : 16; return new double[][] { new double[] { x, y }, new double[] { 16 - x, y }, new double[] { x, g - y }, new double[] { 16 - x, g - y } }; }, ra);
                if (s != "") return "hạt " + hat + ": " + s; if (ra[2] > 0 && ra[1] - ra[0] > 1e-6) lech[(int)ra[2]]++;
            }
            return lech[2] > 0 && lech[3] > 0 && lech[4] > 0 ? "" : "số ca có nhóm 2, 3, 4 đầu mà PB các cách lấy khác nhau: " + lech[2] + " " + lech[3] + " " + lech[4];
            } finally { GiaiMang.VungMax = 120; }
        });
        ca("noi vung vi thieu Q, dau ngang nhau: PB, Qbom lon nhat qua MOI chuoi lay (vet can: xoa bot dau roi tinh ca nha), 8 huong nhu nhau", delegate
        {
            GiaiMang.VungMax = 0; try {      // vét cạn chỉ cho vùng lấy từ đầu xa nhất: tắt vùng (c)
            int noi = 0, ba = 0;
            for (int hat = 0; hat < 60; hat++)
            {
                Random r = new Random(hat); string[] t = { "", "" }; for (int i = 0; i < 20; i++) t[i % 2] += r.Next(8) == 0 || i == 14 ? "0" : "1";
                int mam = r.Next(), it = r.Next(4, 12); double qm = 1.2 * it * (1.1 + 0.4 * r.NextDouble());
                Func<B> nha = delegate { B x = NhaBaDau(16, 8, xs5, t[0], t[1], 50, 50, true); Random rk = new Random(mam); foreach (DauTho d in x.dq.Dau) if (rk.Next(3) == 0) d.K = Kg(8); return x; };
                MangOng m0 = null; KetQuaMang k0 = null;
                for (int l = 0; l < 8; l++)
                {
                    B b = nha(); if ((l & 1) != 0) Lat(b, 0); if ((l & 2) != 0) Lat(b, 1); if ((l & 4) != 0) Lat(b, 2); MangOng m; KetQuaMang kq = Tinh(b, DvTd(null, 9.6 * it - 1, qm), out m); if (kq.Loi.Count > 0) return "hạt " + hat + ": " + Loi(kq);
                    if (l == 0) { m0 = m; k0 = kq; } else if (!(Math.Abs(kq.PB / k0.PB - 1) <= 1e-9) || !(Math.Abs(kq.Qbom / k0.Qbom - 1) <= 1e-9)) return "hạt " + hat + " hướng " + l + ": PB " + kq.PB + " / " + k0.PB + ", Qbom " + kq.Qbom + " / " + k0.Qbom;
                }
                // mỗi tập đầu: {PB, Qbom, Q nhỏ nhất của các vị trí nút n}. Mỗi đầu chiếm 3,2 x 3 = 9,6 m² ⇒ đủ S khi có it đầu
                Dictionary<string, double[]> giai = new Dictionary<string, double[]>(); string loi = ""; double pb = 0, qb = 0; int dauXet = 0;
                Action<List<int>, List<int>, List<int>> lay = null;
                lay = delegate(List<int> O, List<int> nhom, List<int> tap)
                {
                    if (loi != "") return;
                    if (tap.Count >= it || tap.Count == O.Count)
                    {
                        List<string> ten = tap.ConvertAll(delegate(int i) { return m0.Nut[O[i]].Handle; }); ten.Sort(string.CompareOrdinal); string khoa = string.Join(" ", ten); double[] v;
                        if (!giai.TryGetValue(khoa, out v))
                        {
                            B a = nha(); a.dq.Dau.RemoveAll(delegate(DauTho d) { return !ten.Contains(d.Handle); }); MangOng ma; KetQuaMang ka = Tinh(a, DvRv(null, false), out ma); if (ka.Loi.Count > 0) { loi = Loi(ka); return; }
                            v = new double[] { ka.PB, ka.Qbom, ka.Qct };
                            foreach (string s in ka.PhuongAnDauChuDao) if (s.StartsWith("Nút n = ")) { string q = s.Substring(s.IndexOf("Qbom = ") + 7); v[2] = Math.Min(v[2], double.Parse(q.Substring(0, q.IndexOf(' ')).Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture)); }
                            giai[khoa] = v;
                        }
                        if (v[2] >= qm || tap.Count == O.Count) { pb = Math.Max(pb, v[0]); qb = Math.Max(qb, v[1]); return; }
                        dauXet++;
                    }
                    int n = tap.Count; for (int i = nhom[n]; i < O.Count && nhom[i] == nhom[n]; i++) if (!tap.Contains(i)) lay(O, nhom, new List<int>(tap) { i });
                };
                double[] dist, can; int[] cha; VungTinh.Dijkstra(m0, m0.NutNguon, out dist, out cha, out can); int xa = k0.DauHoatDong[0];
                foreach (int h in TatCaDau(m0)) if (VungTinh.SoXa(dist, can, h, xa) == 0) { List<int> nhom = new List<int>(), O = VungTinh.ThuTuC07(m0, h, TatCaDau(m0), m0.NutNguon, nhom); lay(O, nhom, new List<int>()); for (int i = 2; i < it + 2 && i < O.Count; i++) if (nhom[i] == i - 2) { ba++; break; } }
                if (loi != "") return "hạt " + hat + ": " + loi; if (dauXet > 0) noi++;
                if (!(Math.Abs(k0.PB / pb - 1) <= 1e-9) || !(Math.Abs(k0.Qbom / qb - 1) <= 1e-9)) return "hạt " + hat + ": PB " + k0.PB + ", vét cạn " + pb + "; Qbom " + k0.Qbom + ", vét cạn " + qb;
            }
            return noi > 20 && ba > 20 ? "" : "số nhà phải nới vùng " + noi + ", có nhóm từ 3 đầu " + ba;
            } finally { GiaiMang.VungMax = 120; }
        });
        ca("VungQ, VungGon tren nha co vong: 8 huong nhu nhau; cung tap dau ma Qbom lay cua nut n khac thi VungQ null", delegate
        {
            int cungTap = 0, coGon = 0;
            for (int hat = 0; hat < 24; hat++)
            {
                Random r = new Random(hat); string[] t = { "", "" }; for (int i = 0; i < 20; i++) t[i % 2] += r.Next(5) == 0 || i == 14 ? "0" : "1"; int mam = r.Next(); double S = 9.6 * r.Next(3, 10) - 1; double[] moc = null;
                for (int l = 0; l < 8; l++)
                {
                    B b = NhaBaDau(16, 8, xs5, t[0], t[1], 50, 50, true); Random rk = new Random(mam); foreach (DauTho d in b.dq.Dau) if (rk.Next(3) == 0) d.K = Kg(8); if ((l & 1) != 0) Lat(b, 0); if ((l & 2) != 0) Lat(b, 1); if ((l & 4) != 0) Lat(b, 2); MangOng m;
                    if (l == 0) { KetQuaMang caNha = Tinh(b, DvRv(null, false), out m); if (caNha.Loi.Count > 0) return Loi(caNha); if (caNha.VungQ != null) return "hạt " + hat + ": cả nhà một tập đầu mà có VungQ"; if (caNha.Qbom > caNha.Qct + 1e-6) cungTap++; }
                    KetQuaMang kq = Tinh(b, DvTd(null, S, 1), out m), q = kq.VungQ, v = kq.VungGon; if (kq.Loi.Count > 0) return Loi(kq); if (l == 0 && v != null) coGon++;
                    double[] so = { kq.PB, kq.Qbom, q == null ? 0 : q.PB, q == null ? 0 : q.Qbom, v == null ? 0 : v.PB, v == null ? 0 : v.Qbom }; moc = moc ?? so;
                    for (int i = 0; i < so.Length; i++) if (!(Math.Abs(so[i] - moc[i]) <= 1e-8)) return "hạt " + hat + " hướng " + l + " số thứ " + i + ": " + so[i] + " / " + moc[i];
                }
            }
            return cungTap > 0 && coGon > 0 ? "" : "Qbom của nút n khác: " + cungTap + ", có vùng gọn: " + coGon;
        });
        ca("moi nhanh mot dau (khong cap dau nao ke doc nhanh): khoang hai nhanh do vuong goc voi ong noi vao dau, khong theo truc X ban ve", delegate
        {
            for (int l = 0; l < 2; l++)
            {
                B b = NhaBaDau(16, 8, xs5, "1111111111", "1111111111", 50, 50, true); if (l == 1) Lat(b, 2); MangOng m = DungDoThi.Dung(b.dq, DvRv(null, false)); string cb; double[] bd = VungTinh.BuocDau(m, TatCaDau(m), out cb);
                if (!(Math.Abs(bd[1] - 3.2) <= 1e-9) || !cb.Contains("a_n")) return l + ": " + bd[0] + " x " + bd[1] + " góc " + bd[2] + " " + cb;
            }
            return "";
        });

        // ----- K19: tủ bất lợi theo giải mạng là tủ khác -----
        ca("K19 hai tu chung mach: tu T1 bat loi theo 1/2 Q, T2 theo giai mang => so voi PB cua T2, canh bao", delegate
        {
            KetQuaMang[] q = new KetQuaMang[2]; PhepKiem p = null;
            for (int g = 0; g < 2; g++)
            {
                B b = NhaBaDau(24, 12, xs6, "211201", "212210", 65, 65, false); b.Ong(0, 20, 0, 20, 2, 50); TuTen(b, 0, 20, 2, "T1"); b.Ong(0, 24, 6, 22, 6, 50); TuTen(b, 0, 22, 6, "T2");
                MangOng m; DauVaoMang dv = DvRv(HongRv(0.15), g == 1); q[g] = Tinh(b, dv, out m); if (q[g].Loi.Count > 0) return Loi(q[g]); if (m.Nut[q[g].TuHong].Handle != "T" + (g + 1)) return g + ": tủ " + m.Nut[q[g].TuHong].Handle;
                if (g == 0) { TrinhBayTl.DienSo(q[0], m, dv, null); p = Kiem(q[0], "K19"); }
            }
            if (!(Math.Abs(q[0].PB - 0.20437) < 1e-5 && Math.Abs(q[1].PB - 0.21349) < 1e-5 && Math.Abs(q[0].PBMang - q[1].PB) <= 1e-9)) return q[0].PB + " " + q[1].PB + " " + q[0].PBMang;
            return p.Muc == MucDat.CanhBao && p.GiaTri.Contains("giải mạng 0,2135 MPa ở tủ (handle T2)") && p.GiaTri.Contains("THẤP") ? "" : p.Muc + " " + p.GiaTri;
        });

        // ----- số tính tay: P = Q²·L/(100·K_T); đầu tại nhánh cụt: Q = √(P/(1/K² + a)) -----
        Func<int, double, double> a_ = delegate(int dn, double L) { return L / (100 * KhiNuoc()[dn].Kt); }; double kd = Kg(5.6);
        ca("vong nua DN40 nua DN65, hai khe dai bang nhau: bo khe phia ong lon, dau xa nhan nuoc qua 30 m DN40 (Q_CT tinh tay)", delegate
        {
            MangOng m; KetQuaMang kq = Tinh(NhaBaDau(24, 12, new double[] { 6, 12, 18 }, "101", "010", 40, 65, false), DvRv(null, false), out m); if (kq.Loi.Count > 0) return Loi(kq);
            double q1 = 1.2, cut = 1 / (kd * kd) + a_(25, 1.5), pA = q1 * q1 * (cut + a_(40, 30)), qA = Math.Sqrt(pA / cut), pX = pA + a_(40, 6) * (q1 + qA) * (q1 + qA), qB = Math.Sqrt(pX / (cut + a_(65, 6)));
            return Math.Abs(kq.Qct - (q1 + qA + qB)) <= 1e-9 && DoanTrong(kq, m, 0, 12, 12, 12).Count > 0 && DoanTrong(kq, m, 12, 12, 24, 12).Count == 0 ? "" : "Q_CT " + kq.Qct + " / " + (q1 + qA + qB);
        });
        ca("khoi hai vong, hai cung dai bang nhau: cung noi hai diem re di phia ong nho", delegate
        {
            B b = new B(); b.Nguon(-5, 4, 0); b.Ong(0, -5, 4, 0, 4, 100); b.Ong(0, 0, 4, 0, 8, 65); b.Ong(0, 0, 8, 12, 8, 65); b.Ong(0, 12, 8, 24, 8, 40); b.Ong(0, 24, 8, 24, 4, 40); b.Ong(0, 24, 4, 24, 0, 65); b.Ong(0, 24, 0, 12, 0, 65); b.Ong(0, 12, 0, 0, 0, 65); b.Ong(0, 0, 0, 0, 4, 65);
            b.Ong(0, 12, 0, 12, 4, 50); b.Ong(0, 12, 4, 12, 8, 50); foreach (double x in new double[] { 12, 24 }) b.Chuoi(0, x, 4, 1, 0, new double[] { 1.5 }, new int[] { 25 }, null);
            for (int l = 0; l < 2; l++)
            {
                if (l == 1) Lat(b, 1); double y40 = l == 0 ? 8 : -8, y65 = 0; MangOng m; KetQuaMang kq = Tinh(b, DvRv(null, false), out m); if (kq.Loi.Count > 0) return Loi(kq);
                if (DoanTrong(kq, m, 12, y40, 24, y40).Count == 0 || DoanTrong(kq, m, 12, y65, 24, y65).Count > 0) return l + ": nước đi phía ống DN65";
            }
            return "";
        });
        ca("khoi nhieu vong, dau phun nam ngay tren ong: diem vao cung la cho re, khong phai dau phun, du duong toi dau phun it ton that hon", delegate
        {
            B b = new B(); b.Nguon(12, -5, 0); b.Ong(0, 12, -5, 12, 0, 100); b.Ong(0, 0, 0, 24, 0, 100); b.Ong(0, 0, 0, 0, 8, 100); b.Ong(0, 24, 0, 24, 8, 100); b.Ong(0, 0, 8, 24, 8, 65); b.Ong(0, 8, 0, 8, 8, 40); b.Ong(0, 16, 0, 16, 8, 40); b.Dau(0, 4, 8); b.Dau(0, 20, 8);
            MangOng m; KetQuaMang kq = Tinh(b, DvRv(null, false), out m); if (kq.Loi.Count > 0) return Loi(kq); if (kq.NutKhoi.Count != 1) return kq.NutKhoi.Count + " khối";
            NutMang n = m.Nut[kq.NutKhoi[0][0]]; return n.Loai == LoaiNut.Thuong && Math.Abs(Math.Abs(n.X - 12) - 4) < 1e-6 && Math.Abs(n.Y - 8) < 1e-6 && DoanTrong(kq, m, 0, 0, 0, 8).Count == 0 ? "" : n.Loai + " (" + n.X + "; " + n.Y + ")";
        });
        ca("tu ao, giai mang moi truong hop: ong ve bom mang Q_CT + QVT, PB tang dung 1,2.a.Q^2", delegate
        {
            double[] pb = new double[2]; double q = 0;
            for (int i = 0; i < 2; i++)
            {
                DauVaoMang dv = DvRv(HongRv(0.15), true); if (i == 1) dv.VeBom.Add(new DoanVeBom { Dn = 80, L = 30 }); MangOng m; KetQuaMang kq = Tinh(NhaBaDau(24, 12, xs6, "202222", "222211", 65, 65, false), dv, out m); if (kq.Loi.Count > 0) return Loi(kq); pb[i] = kq.PB; q = kq.Qct + 2.6;
                if (i == 1 && !kq.Doan.Exists(delegate(KqDoan d) { return d.VeBom && Math.Abs(d.Q - q) <= 1e-9; })) return "ống về bơm không mang " + q;
            }
            return Math.Abs(pb[1] - pb[0] - 1.2 * a_(80, 30) * q * q) <= 1e-9 ? "" : pb[0] + " " + pb[1] + " " + q;
        });
        ca("mach hong rieng, sprinkler quyet dinh cot ap: ap tai tu = PVT + phan PB vuot PB_VT", delegate
        {
            DauVaoMang dv = DvRv(HongRieng(0.15), false); dv.Q1 = 2.4; MangOng m; KetQuaMang kq = Tinh(VongRieng(50, 2.0, 500.0, "T1"), dv, out m); if (kq.Loi.Count > 0) return Loi(kq);
            return kq.PB > kq.PBVt + 0.05 && Math.Abs(kq.ApHong - (kq.PVT + kq.PB - kq.PBVt)) <= 1e-9 ? "" : "PB " + kq.PB + " PB_VT " + kq.PBVt + " áp tủ " + kq.ApHong + " PVT " + kq.PVT;
        });
    }

    // ===================== G10 TuDong C07 =====================
    static void G10(ThuKiem k)
    {
        B b = new B();
        for (int h = 1; h <= 3; h++)
        {
            b.Ong(0, 3 * (h - 1), 0, 3 * h, 0, 65);
            b.Chuoi(0, 3 * h, 0, 0, 1, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 }, null);
            b.Chuoi(0, 3 * h, 0, 0, -1, new double[] { 1.5, 3, 3 }, new int[] { 32, 25, 25 }, null);
        }
        b.Nguon(0, 0, 0);
        DauVaoMang dv = Dv("2", 0.12, 10, 60, Kg(5.6)); dv.CachVung = "TuDong"; dv.Q1 = double.NaN;
        MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
        k.Dung("G10 khong loi", kq.Loi.Count == 0, Loi(kq));
        if (kq.Loi.Count > 0) return;
        bool hangI = true;
        for (int i = 0; i < 6; i++) if (Math.Abs(m.Nut[kq.DauHoatDong[i]].X - 9) > 1e-9) hangI = false;
        k.Dung("G10 6 dau dau = hang I (x = 9)", hangI);
        NutMang d7 = m.Nut[kq.DauHoatDong[6]];
        k.Dung("G10 dau thu 7 = dau gan nut hang II", Math.Abs(d7.X - 6) < 1e-9 && Math.Abs(Math.Abs(d7.Y) - 1.5) < 1e-9, d7.X + ";" + d7.Y);
        // hàng II lấy đầu GẦN NÚT cả hai phía xen kẽ (|y| không giảm), không lấy trọn một phía trước [KBT:23, 60]
        string sai = "";
        double yTruoc = 0;
        for (int i = 6; i < kq.N; i++)
        {
            NutMang d = m.Nut[kq.DauHoatDong[i]];
            if (Math.Abs(d.X - 6) > 1e-9 || Math.Abs(d.Y) < yTruoc - 1e-9) sai += d.X + ";" + d.Y + " ";
            yTruoc = Math.Abs(d.Y);
        }
        k.Dung("G10 hang II: gan nut truoc, hai phia xen ke (n = " + kq.N + ")", sai == "", sai);
        List<int> O = VungTinh.ThuTuC07(m, kq.DauHoatDong[0], TatCaDau(m), m.NutNguon);
        bool d78 = O.Count >= 8 && Math.Abs(m.Nut[O[6]].X - 6) < 1e-9 && Math.Abs(m.Nut[O[7]].X - 6) < 1e-9
            && Math.Abs(m.Nut[O[6]].Y + m.Nut[O[7]].Y) < 1e-9 && Math.Abs(Math.Abs(m.Nut[O[6]].Y) - 1.5) < 1e-9;
        k.Dung("G10 ThuTuC07: dau 7, 8 = (6; +-1,5)", d78, O.Count >= 8 ? m.Nut[O[6]].Y + " " + m.Nut[O[7]].Y : "O.Count=" + O.Count);
        bool d910 = O.Count >= 10 && Math.Abs(Math.Abs(m.Nut[O[8]].Y) - 4.5) < 1e-9 && Math.Abs(m.Nut[O[8]].Y + m.Nut[O[9]].Y) < 1e-9;
        k.Dung("G10 ThuTuC07: dau 9, 10 = (6; +-4,5)", d910);
        k.Dung("G10 Q_CT >= Q_yc", kq.Qct >= kq.Qyc - 1e-12);
        k.So("G10 Omega = Stt/n", kq.Omega, kq.Stt / kq.N, 1e-12);
        k.So("G10 q1 = Omega.i", kq.Q1, kq.Omega * 0.12, 1e-12);
        // n − 1 chưa đạt
        DauVaoMang d2 = Dv("2", 0.12, 10, 60, Kg(5.6)); d2.CachVung = "DaGiac";
        List<int> h1 = kq.DauHoatDong.GetRange(0, kq.N - 1);
        d2.Q1 = kq.Q1;
        MangOng m2 = DungDoThi.Dung(b.dq, d2);
        d2.DaGiac = DaGiacCot(m2, h1);
        KetQuaMang k2 = GiaiMang.Giai(m2, d2);
        k.Dung("G10 n-1 dau chua dat Q_yc", k2.Loi.Count == 0 && k2.N == kq.N - 1 && k2.Qct < kq.Qyc, Loi(k2) + " n=" + k2.N);
    }

    static List<int> TatCaDau(MangOng m)
    {
        List<int> ds = new List<int>();
        foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun) ds.Add(n.Id);
        return ds;
    }

    // đa giác ôm ĐÚNG các đầu h (hàng I ở x = 9 + các đầu hàng II ở x = 6, gần nút trước nên |y| liền một khoảng quanh 0): bao lồi ô sẽ ôm thêm đầu khác
    static List<double[]> DaGiacCot(MangOng m, List<int> h)
    {
        double y0 = double.PositiveInfinity, y1 = double.NegativeInfinity;
        foreach (int i in h) if (Math.Abs(m.Nut[i].X - 6) < 1e-9) { y0 = Math.Min(y0, m.Nut[i].Y); y1 = Math.Max(y1, m.Nut[i].Y); }
        List<double[]> p = new List<double[]>();
        p.Add(new double[] { 8.5, -8 }); p.Add(new double[] { 9.5, -8 }); p.Add(new double[] { 9.5, 8 }); p.Add(new double[] { 8.5, 8 });
        if (double.IsInfinity(y0)) return p;
        p.Add(new double[] { 8.5, y1 + 0.5 }); p.Add(new double[] { 5.5, y1 + 0.5 }); p.Add(new double[] { 5.5, y0 - 0.5 }); p.Add(new double[] { 8.5, y0 - 0.5 });
        return p;
    }

    // ===================== G11 CT5 + G11b Stt hợp ô =====================
    static void G11(ThuKiem k)
    {
        DauVaoMang dv = Dv("1", 0.08, 10, 120, 0); string a, c;
        MangOng m; KetQuaMang kq = Tinh(TT1(dv, out a, out c), dv, out m);
        k.Dung("G11 khong loi", kq.Loi.Count == 0, Loi(kq));
        if (kq.Loi.Count == 0)
        {
            k.So("G11 HeSoCt5 = Stt/S", kq.HeSoCt5, kq.Stt / 120, 1e-12);
            k.So("G11 Q_yc = Q_H.Stt/S", kq.Qyc, 10 * kq.Stt / 120, 1e-12);
        }
        DauVaoMang d2 = Dv("1", 0.08, 10, 120, 0); d2.ApDungCt5 = false;
        KetQuaMang k2 = Tinh(TT1(d2, out a, out c), d2, out m);
        k.Dung("G11 ApDungCt5 = false => HeSo 1", k2.Loi.Count == 0 && k2.HeSoCt5 == 1 && k2.Qyc == 10);

        B b = new B();
        b.Ong(0, 0, -2, 0, 0, 50); b.Ong(0, 0, 0, 0, 3.4, 50);
        b.Chuoi(0, 0, 0, 1, 0, new double[] { 1.5, 3, 3, 3, 3, 3 }, new int[] { 32, 32, 25, 25, 25, 25 }, null);
        b.Chuoi(0, 0, 3.4, 1, 0, new double[] { 1.5, 3, 3, 3, 3, 3 }, new int[] { 32, 32, 25, 25, 25, 25 }, null);
        b.Nguon(0, -2, 0);
        DauVaoMang d3 = Dv("1", 0.08, 10, 60, Kg(5.6));
        MangOng m3 = DungDoThi.Dung(b.dq, d3);
        List<int> H = new List<int>();
        foreach (NutMang n in m3.Nut) if (n.Loai == LoaiNut.DauPhun && (Math.Abs(n.Y) < 1e-9 || n.X < 5)) H.Add(n.Id);
        double[] bd = VungTinh.BuocDau(m3, H);
        k.Dung("G11b 8 dau chu L", H.Count == 8);
        k.So("G11b a_n = 3", bd[0], 3, 1e-12); k.So("G11b a_d = 3,4", bd[1], 3.4, 1e-12);
        double stt = VungTinh.DienTichO(m3, H, bd[0], bd[1], bd[2]);
        k.So("G11b Stt = 8.3.3,4 = 81,6", stt, 81.6, 1e-9);
        double lo = VungTinh.DienTich(VungTinh.BaoLoiO(m3, H, bd[0], bd[1], bd[2]));
        k.Dung("G11b Stt khac dien tich bao loi", lo > stt + 1, ThuKiem.In(lo));

        // G11c (ca P11): lưới 4 nhánh × 4 đầu bước 3,5 × 3,5 m, mỗi đầu nối nhánh bằng ống ngắn 0,4 m DN25 (arm-over)
        // ⇒ a_n ghép cặp qua nút rẽ = 3,5 (không rơi về 3 m), Stt 16 đầu = 196 m²; cùng lưới đầu nằm trên ống cũng 196
        foreach (bool tay in new bool[] { true, false })
        {
            B bc = new B();
            bc.Ong(0, 0, -2, 0, 0, 65);
            for (int r = 0; r < 4; r++)
            {
                double y = 3.5 * r;
                if (r < 3) bc.Ong(0, 0, y, 0, y + 3.5, 65);
                for (int j = 0; j < 4; j++)
                {
                    double x0 = j == 0 ? 0 : 1.75 + 3.5 * (j - 1), x1 = 1.75 + 3.5 * j;
                    bc.Ong(0, x0, y, x1, y, 32);
                    if (tay) { bc.Ong(0, x1, y, x1, y + 0.4, 25); bc.Dau(0, x1, y + 0.4); }
                    else bc.Dau(0, x1, y);
                }
            }
            bc.Nguon(0, -2, 0);
            DauVaoMang dc = Dv("1", 0.08, 10, 60, Kg(5.6));
            MangOng mc = DungDoThi.Dung(bc.dq, dc);
            List<int> Hc = TatCaDau(mc);
            string cbc; double[] bdc = VungTinh.BuocDau(mc, Hc, out cbc);
            string ten = tay ? "G11c arm-over 0,4 m" : "G11c dau tren ong";
            k.Dung(ten + ": 16 dau", Hc.Count == 16, "n=" + Hc.Count);
            k.So(ten + ": a_n = 3,5", bdc[0], 3.5, 1e-9); k.So(ten + ": a_d = 3,5", bdc[1], 3.5, 1e-9);
            k.So(ten + ": Stt = 196", VungTinh.DienTichO(mc, Hc, bdc[0], bdc[1], bdc[2]), 196, 1e-6);
            k.Dung(ten + ": khong canh bao tam 3 m", cbc == "", cbc);
        }
        // một đầu lẻ mỗi nhánh (không có cặp kề) ⇒ tạm 3 m + cảnh báo
        B bl = new B();
        bl.Ong(0, 0, 0, 0, 3.5, 65);
        bl.Chuoi(0, 0, 0, 1, 0, new double[] { 2 }, new int[] { 25 }, null);
        bl.Chuoi(0, 0, 3.5, 1, 0, new double[] { 2 }, new int[] { 25 }, null);
        bl.Nguon(0, 0, 0);
        DauVaoMang dl = Dv("1", 0.08, 10, 60, Kg(5.6));
        MangOng ml = DungDoThi.Dung(bl.dq, dl);
        string cbl; double[] bdl = VungTinh.BuocDau(ml, TatCaDau(ml), out cbl);
        k.Dung("G11c khong cap ke => a_n tam 3 + canh bao", bdl[0] == 3 && cbl.StartsWith("Không đo được a_n"), cbl);
        // vùng TuDong dùng 3 m tạm cho Stt, Ω ⇒ cảnh báo phải tới kq.CanhBao (thuyết minh, dòng KQ), không chỉ thẻ Quét (review v2)
        dl.CachVung = "TuDong";
        KetQuaMang kl = GiaiMang.Giai(ml, dl);
        bool cbKq = false;
        foreach (string x in kl.CanhBao) if (x.StartsWith("Không đo được a_n")) cbKq = true;
        k.Dung("G11c TuDong: canh bao tam 3 m vao kq.CanhBao", cbKq, string.Join(" | ", kl.CanhBao.ToArray()) + " | loi: " + string.Join(" | ", kl.Loi.ToArray()));
    }

    // ===================== G12 họng =====================
    static B HaiTu()
    {
        B b = new B();
        b.Tang(1, "2", 35, 0);
        b.Ong(0, 0, 0, 10, 0, 100);
        OngDungTho o0 = new OngDungTho(); o0.Handle = "R0"; o0.Ten = "OD1"; o0.Tang = 0; o0.X = 10; o0.Y = 0; o0.Dn = 100; b.dq.OngDung.Add(o0);
        OngDungTho o1 = new OngDungTho(); o1.Handle = "R1"; o1.Ten = "OD1"; o1.Tang = 1; o1.X = 10; o1.Y = 0; o1.Dn = 100; b.dq.OngDung.Add(o1);
        b.Ong(1, 10, 0, 20, 0, 50);
        b.Chuoi(1, 20, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Chuoi(1, 20, 0, 0, 1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        HongTho t1 = new HongTho(); t1.Handle = "T1"; t1.Tang = 0; t1.X = 2; t1.Y = 0.5; b.dq.Hong.Add(t1);
        HongTho t2 = new HongTho(); t2.Handle = "T2"; t2.Tang = 1; t2.X = 15; t2.Y = 0.5; b.dq.Hong.Add(t2);
        b.Nguon(0, 0, 0);
        return b;
    }

    static HongTl HongMau(int soTia)
    {
        HongTl h = new HongTl(); h.SoTia = soTia; h.QTia = 2.6; h.PLang = 0.1; h.LVoiThuc = 20; h.Kp = 0.012; h.Dn = 50; h.CaoTia = 6; h.CaoTiaMin = 6; return h;
    }

    static void G12(ThuKiem k)
    {
        DauVaoMang dv = Dv("1", 0.08, 1, 6, Kg(5.6)); dv.Q1 = 1.2; dv.Hong = HongMau(3);
        MangOng m; KetQuaMang kq = Tinh(HaiTu(), dv, out m);
        k.Dung("G12 khong loi", kq.Loi.Count == 0, Loi(kq));
        if (kq.Loi.Count > 0) return;
        k.Dung("G12 tu bat loi = T2 (xa, cao)", kq.TuHong >= 0 && m.Nut[kq.TuHong].Handle == "T2", kq.TuHong >= 0 ? m.Nut[kq.TuHong].Handle : "-");
        k.So("G12 tu nut re Q += QVT", kq.QNguon, kq.Qct + 3 * 2.6, 1e-12);
        TrinhBayTl.DienSo(kq, m, dv, null);
        k.Dung("G12 K10 liet ke dung T1", kq.DsTuVuot.Count == 1 && kq.DsTuVuot[0].StartsWith("T1"), string.Join("|", kq.DsTuVuot.ToArray()));
        PhepKiem k10 = Kiem(kq, "K10"), k17 = Kiem(kq, "K17"), k14 = Kiem(kq, "K14"), k16 = Kiem(kq, "K16");
        k.Dung("G12 K10 canh bao", k10 != null && k10.Muc == MucDat.CanhBao);
        k.Dung("G12 K17 canh bao (T1 > 0,45)", k17 != null && k17.Muc == MucDat.CanhBao, k17 == null ? "" : k17.GiaTri);
        k.Dung("G12 K14 nut re tren DN50", k14 != null && k14.Muc == MucDat.CanhBao, k14 == null ? "" : k14.GiaTri);
        k.Dung("G12 K16 SoTia 3", k16 != null && k16.Muc == MucDat.CanhBao);
        BuocTinh sr = Buoc(kq, "So áp tại nút rẽ");
        k.Dung("G12 cây: P_sprinkler(j), P_họng(j) hữu hạn", !double.IsNaN(kq.PSpNutRe) && !double.IsNaN(kq.PHongNutRe));
        k.So("G12 cây: max(P_sprinkler(j); P_họng(j)) = P(j) trong giải", Math.Max(kq.PSpNutRe, kq.PHongNutRe), PN(kq, kq.NutRe), 1e-9);
        k.Chua("G12 cây: thuyết minh in P_sprinkler(j)", sr == null ? "" : sr.ThaySo, "P_sprinkler(j) = " + SoVn.Viet(kq.PSpNutRe, 5));
        k.Chua("G12 cây: thuyết minh in P_họng(j)", sr == null ? "" : sr.ThaySo, " = " + SoVn.Viet(kq.PHongNutRe, 5));
        // họng quyết định trên cây (P lăng 0,9): P_họng(j) tính tay = PVT + a·QVT² + Δz nhánh 0,5 m ngang + 1,2 m đứng DN50
        DauVaoMang d4 = Dv("1", 0.08, 1, 6, Kg(5.6)); d4.Q1 = 1.2; d4.Hong = HongMau(3); d4.Hong.PLang = 0.9;
        MangOng m4; KetQuaMang k4 = Tinh(HaiTu(), d4, out m4);
        k.Dung("G12 P lăng 0,9: không lỗi, họng thắng", k4.Loi.Count == 0 && k4.HongThang, Loi(k4));
        if (k4.Loi.Count == 0)
        {
            double ph4 = 0.9 + 0.012 * 2.6 * 2.6 * 20 / 100 + 1.7 / (100 * 135) * Math.Pow(3 * 2.6, 2) + 1.2 / 100;
            TrinhBayTl.DienSo(k4, m4, d4, null);
            BuocTinh s4 = Buoc(k4, "So áp tại nút rẽ");
            k.Chua("G12 P lăng 0,9: thuyết minh P_họng(j) số tay", s4 == null ? "" : s4.ThaySo, "P_họng(j) = P_VT + Σ ΔP(c*→j) ± Δz = " + SoVn.Viet(0.9 + 0.012 * 2.6 * 2.6 * 20 / 100, 5));
            k.Chua("G12 P lăng 0,9: thuyết minh P(j) = max(…) = P_họng(j)", s4 == null ? "" : s4.KetQua, "; " + SoVn.Viet(ph4, 5) + ") = " + SoVn.Viet(ph4, 5));
            k.So("G12 P lăng 0,9: P(j) trong giải = P_họng(j) tính tay", PN(k4, k4.NutRe), ph4, 1e-9);
            k.So("G12 P lăng 0,9: P_họng(j) = tính tay", k4.PHongNutRe, ph4, 1e-9);
            k.Dung("G12 P lăng 0,9: họng quyết định ⇒ P_họng(j) > P_sprinkler(j)", k4.PHongNutRe > k4.PSpNutRe, ThuKiem.In(k4.PSpNutRe));
        }
        // mạch riêng: thành phần riêng + nguồn họng
        B b = new B();
        b.Chuoi(0, 0, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Chuoi(0, 0, 0, 0, 1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b.Ong(0, 0, 0, 10, 0, 50); b.Nguon(10, 0, 0);
        b.Ong(0, 10, 5, 20, 5, 65);
        HongTho t = new HongTho(); t.Handle = "TR"; t.X = 20.5; t.Y = 5; b.dq.Hong.Add(t);
        b.dq.NguonHong = new double[] { 10, 5, 0 };
        DauVaoMang d2 = Dv("1", 0.08, 1, 6, Kg(5.6)); d2.Q1 = 1.2; d2.Hong = HongMau(2); d2.Hong.Rieng = true; d2.Hong.PLang = 0.5;
        MangOng m2; KetQuaMang k2 = Tinh(b, d2, out m2);
        k.Dung("G12 rieng khong loi", k2.Loi.Count == 0, Loi(k2));
        if (k2.Loi.Count > 0) return;
        k.Dung("G12 rieng: NutNguonHong 1", m2.NutNguonHong.Count == 1);
        k.So("G12 rieng: truc khong cong QVT", k2.QNguon, k2.Qct, 1e-12);
        k.Dung("G12 rieng: canh bao mach hong rieng", CoChu(k2.CanhBao, "Mạch họng riêng"));
        DauVaoMang d3 = Dv("1", 0.08, 1, 6, Kg(5.6)); d3.Q1 = 1.2;
        MangOng m3; KetQuaMang k3 = Tinh(b, d3, out m3);
        k.Dung("G12 rieng: PB = max(PB_sp, PB_VT) >= PB_sp", k3.Loi.Count == 0 && k2.PB >= k3.PB - 1e-12 && k2.PB > k3.PB, ThuKiem.In(k2.PB) + " / " + ThuKiem.In(k3.PB));
        // thuyết minh: PB_VT thắng ⇒ bước "Áp bơm" ra PB_sp (= PB của ca không họng k3, số độc lập) + bước PB = max(PB_sp; PB_VT) (review v2)
        TrinhBayTl.DienSo(k2, m2, d2, null);
        BuocTinh bp = Buoc(k2, "Áp bơm"), bv = Buoc(k2, "Áp bơm — mạch họng riêng");
        k.Dung("G12 rieng: PB_VT luu trong kq", !double.IsNaN(k2.PBVt) && Math.Abs(k2.PBVt - k2.PB) < 1e-12, ThuKiem.In(k2.PBVt));
        k.Dung("G12 rieng: buoc Ap bom = PB_sp cua ca khong hong", bp != null && bp.KetQua == SoVn.Viet(k3.PB, 4), bp == null ? "null" : bp.KetQua);
        k.Chua("G12 rieng: buoc PB = max(PB_sp; PB_VT)", bv == null ? "" : bv.ThaySo, "PB = max(" + SoVn.Viet(k3.PB, 4) + "; " + SoVn.Viet(k2.PB, 4) + ")");
        k.Dung("G12 họng riêng / không họng: P_sprinkler(j), P_họng(j) = NaN", double.IsNaN(k2.PSpNutRe) && double.IsNaN(k2.PHongNutRe) && double.IsNaN(k3.PSpNutRe) && double.IsNaN(k3.PHongNutRe),
            ThuKiem.In(k2.PSpNutRe) + "/" + ThuKiem.In(k2.PHongNutRe) + " · " + ThuKiem.In(k3.PSpNutRe) + "/" + ThuKiem.In(k3.PHongNutRe));
    }

    // ===================== G13 bơm, bể =====================
    static void G13(ThuKiem k)
    {
        DauVaoMang dv = Dv("1", 0.08, 10, 60, 0); string a, c;
        B b = TT1(dv, out a, out c);
        dv.ZBom = -3; dv.ZNuoc = -5; dv.SoTruc = 1; dv.QNgoai = 10; dv.TNgoaiH = 3;
        DoanVeBom v1 = new DoanVeBom(); v1.Dn = 100; v1.L = 20; dv.VeBom.Add(v1);
        DoanVeBom v2 = new DoanVeBom(); v2.Dn = 100; v2.L = 5; v2.CaQ = true; dv.VeBom.Add(v2);
        dv.Hong = HongMau(2); dv.Hong.PLang = 0.01; dv.Hong.LVoiThuc = 0;
        dv.ApDungCt5 = false;   // Q_yc = Q_H = 10 (không giảm CT5) ⇒ Q_CT + QVT ≈ 10,2 < Q_yc + QHmin = 15
        MangOng m; KetQuaMang kq = Tinh(b, dv, out m);
        k.Dung("G13 khong loi", kq.Loi.Count == 0, Loi(kq));
        if (kq.Loi.Count > 0) return;
        k.So("G13 PCB = 0,2.(PDD1 + PDD2)", kq.PCB, 0.2 * (kq.PDD1 + kq.PDD2), 1e-12);
        k.So("G13 Z = (ZDau - ZBom)/100", kq.Z, (m.Nut[kq.DauChuDao].ZDau + 3) / 100, 1e-12);
        k.So("G13 PH = (ZNuoc - ZBom)/100", kq.PH, -0.02, 1e-12);
        k.So("G13 PB = P1 + PDD1 + PDD2 + PCB + Z - PH", kq.PB, kq.P1 + kq.PDD1 + kq.PDD2 + kq.PCB + kq.Z - kq.PH, 1e-12);
        k.Chu("G13 nhanh Qbom", kq.NhanhQbom, "Q_yc + QHmin");
        k.So("G13 Qbom = Q_yc + QHmin + QNgoai", kq.Qbom, 10 + 2 * 2.5 + 10, 1e-12);
        k.So("G13 W be", kq.WBe, 3.6 * (60 / 60.0) * (kq.Qbom - 10) + 3.6 * 3 * 10, 1e-9);
        foreach (double gio in new double[] { 1, 2 }) { dv.TNgoaiH = gio; MangOng mg; KetQuaMang kg = Tinh(b, dv, out mg); k.So("G13 W be, nuoc ngoai nha " + gio + " h", kg.WBe, 3.6 * (60 / 60.0) * (kq.Qbom - 10) + 3.6 * gio * 10, 1e-9); }
        k.So("G13 HTinhMax = H bom chon, PB lam tron len boi 5 m", kq.HTinhMax, Math.Ceiling(20 * kq.PB - 1e-6) / 20, 1e-12);
        k.So("G13 ApBoDieuKhien = HTinhMax + PH", kq.ApBoDieuKhien, kq.HTinhMax + kq.PH, 1e-12);
        List<double> qVb = new List<double>(); foreach (KqDoan d in kq.Doan) if (d.VeBom) qVb.Add(d.Q - kq.QNguon);
        k.Dung("G13 SoTruc 1: dong ve bom khong danh dau mang Q nguon, dong 'ca Q' mang them Q ngoai", qVb.Count == 2 && Math.Abs(qVb[0]) < 1e-12 && Math.Abs(qVb[1] - 10) < 1e-12, string.Join(" ", qVb.ConvertAll(ThuKiem.In).ToArray()));
        k.Dung("G13 canh bao Q ngoai nha", CoChu(kq.CanhBao, "ngoài nhà"));
        DauVaoMang d2 = Dv("1", 0.08, 10, 60, 0); B b2 = TT1(d2, out a, out c);
        d2.CucBoChiTiet = true; d2.PCB1 = 0.01; d2.PCB2 = 0.02;
        KetQuaMang k2 = Tinh(b2, d2, out m);
        k.So("G13 chi tiet: PCB = PCB1 + PCB2", k2.PCB, 0.03, 1e-12);
    }

    // ===================== G14 kiểm =====================
    static void G14(ThuKiem k)
    {
        string a, c;
        DauVaoMang d1 = Dv("1", 0.08, 1, 6, 0); B b1 = TT1(d1, out a, out c);
        b1.dq.Doan[b1.dq.Doan.Count - 1].Dn = 15;
        MangOng m; KetQuaMang k1 = Tinh(b1, d1, out m); TrinhBayTl.DienSo(k1, m, d1, null);
        PhepKiem p = k1.Loi.Count == 0 ? Kiem(k1, "K5") : null;
        k.Dung("G14 v > 10 => K5 KHONG DAT", p != null && p.Muc == MucDat.KhongDat, Loi(k1));
        p = k1.Loi.Count == 0 ? Kiem(k1, "K11") : null;
        k.Dung("G14 K mac dinh => K11 canh bao", p != null && p.Muc == MucDat.CanhBao);
        DauVaoMang d2 = Dv("1", 0.08, 1, 6, 0); B b2 = TT1(d2, out a, out c); d2.Q1 = 5;
        KetQuaMang k2 = Tinh(b2, d2, out m); TrinhBayTl.DienSo(k2, m, d2, null);
        p = k2.Loi.Count == 0 ? Kiem(k2, "K6") : null;
        k.Dung("G14 P dau > 1 => K6", p != null && p.Muc == MucDat.KhongDat, Loi(k2));
        // đầu ngoài vùng ở tầng thấp hơn 100 m ⇒ K6b
        B b3 = new B(); b3.Tang(1, "2", 100, 0);
        b3.Chuoi(1, 0, 0, 0, -1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b3.Chuoi(1, 0, 0, 0, 1, new double[] { 1.5, 3 }, new int[] { 25, 25 }, null);
        b3.Ong(1, 0, 0, 10, 0, 50); b3.Ong(0, 10, 0, 20, 0, 50); b3.Dau(0, 20, 0); b3.Ong(0, 10, 0, 10, -3, 50);
        foreach (int t in new int[] { 0, 1 }) { OngDungTho o = new OngDungTho(); o.Handle = "R" + t; o.Ten = "OD1"; o.Tang = t; o.X = 10; o.Y = 0; o.Dn = 50; b3.dq.OngDung.Add(o); }
        b3.Nguon(10, -3, 0);
        DauVaoMang d3 = Dv("1", 0.08, 1, 6, Kg(5.6)); d3.Q1 = 1.2; d3.TangVung = 1;
        MangOng m3 = DungDoThi.Dung(b3.dq, d3); d3.DaGiac = Hop(m3, 1);
        KetQuaMang k3 = GiaiMang.Giai(m3, d3); TrinhBayTl.DienSo(k3, m3, d3, null);
        p = k3.Loi.Count == 0 ? Kiem(k3, "K6b") : null;
        k.Dung("G14 dau ngoai vung tang thap P_max > 1 => K6b", p != null && p.Muc == MucDat.CanhBao && k3.DsDauVuot.Count == 1, Loi(k3) + " " + string.Join("|", k3.DsDauVuot.ToArray()));
        // bước đầu 4,5 m nhóm 1 (L_max 4) ⇒ K13; 1,2 m ⇒ K13
        foreach (double buoc in new double[] { 4.5, 1.2 })
        {
            B b4 = new B();
            b4.Chuoi(0, 0, 0, 0, -1, new double[] { 1.5, buoc, buoc }, new int[] { 32, 25, 25 }, null);
            b4.Ong(0, 0, 0, 5, 0, 50); b4.Nguon(5, 0, 0);
            DauVaoMang d4 = Dv("1", 0.08, 1, 6, Kg(5.6)); d4.Q1 = 1.2;
            KetQuaMang k4 = Tinh(b4, d4, out m); TrinhBayTl.DienSo(k4, m, d4, null);
            p = k4.Loi.Count == 0 ? Kiem(k4, "K13") : null;
            k.Dung("G14 buoc " + buoc + " m => K13 KHONG DAT", p != null && p.Muc == MucDat.KhongDat, Loi(k4));
        }
        // đoạn thiếu DN: trong phần tính ⇒ Loi; ngoài phần tính ⇒ không
        DauVaoMang d5 = Dv("1", 0.08, 1, 6, 0); B b5 = TT1(d5, out a, out c);
        b5.Ong(0, 10, 0, 10, 4, 0);
        KetQuaMang k5 = Tinh(b5, d5, out m);
        k.Dung("G14 doan thieu DN ngoai phan tinh: khong loi", k5.Loi.Count == 0, Loi(k5));
        DauVaoMang d6 = Dv("1", 0.08, 1, 6, 0); B b6 = TT1(d6, out a, out c);
        b6.dq.Doan[b6.dq.Doan.Count - 1].Dn = 0;
        KetQuaMang k6 = Tinh(b6, d6, out m);
        k.Dung("G14 doan thieu DN trong phan tinh: Loi", k6.Loi.Count > 0 && k6.Loi[0].Contains("thiếu DN"), Loi(k6));
        // đoạn thiếu DN trên đường tủ xa → nguồn: chọn c* (4.7.2) không xác định ⇒ Loi chặn (4.9), không lặng lẽ lấy tủ gần
        foreach (int dnXa in new int[] { 0, 50 })
        {
            DauVaoMang d9 = Dv("1", 0.08, 1, 6, 0); B b9 = TT1(d9, out a, out c);
            HongTl h9 = new HongTl(); h9.SoTia = 1; h9.QTia = 2.6; h9.PLang = 0.1; h9.LVoiThuc = 20; h9.LVoiH7 = 20; h9.Kp = 0.012; h9.Dn = 50; d9.Hong = h9;
            HongTho ta = new HongTho(); ta.Handle = "TA"; ta.X = 8; ta.Y = 0.5; b9.dq.Hong.Add(ta);
            b9.Ong(0, 5, 0, 5, -30, dnXa);
            HongTho tb = new HongTho(); tb.Handle = "TB"; tb.X = 5.5; tb.Y = -30; b9.dq.Hong.Add(tb);
            KetQuaMang k9 = Tinh(b9, d9, out m);
            if (dnXa == 0)
                k.Dung("G14 tu xa thieu DN tren duong ve nguon: Loi chan ghi ten tu", k9.Loi.Count > 0 && k9.Loi[0].Contains("thiếu DN") && k9.Loi[0].Contains("TB"), Loi(k9));
            else
                k.Dung("G14 tu xa du DN: khong loi, c* = TB", k9.Loi.Count == 0 && k9.TuHong >= 0 && m.Nut[k9.TuHong].Handle == "TB", Loi(k9));
        }
        // DN200 khí–nước ⇒ hàng hàn điện + cảnh báo (Bang7336)
        DauVaoMang d7 = Dv("1", 0.08, 1, 6, 0); B b7 = TT1(d7, out a, out c);
        b7.dq.Doan[b7.dq.Doan.Count - 1].Dn = 200;
        KetQuaMang k7 = Tinh(b7, d7, out m);
        k.Dung("G14 DN200 khi-nuoc: khong loi + canh bao DN200", k7.Loi.Count == 0 && CoChu(k7.CanhBao, "DN200"), Loi(k7) + " | " + string.Join("|", k7.CanhBao.ToArray()));
        // B.1 nhám nhỏ nhất DN100 ⇒ Loi ô "-"
        DauVaoMang d8 = Dv("1", 0.08, 1, 6, 0); B b8 = TT1(d8, out a, out c);
        b8.dq.Doan[b8.dq.Doan.Count - 1].Dn = 100; d8.DungA = true; d8.CotNham = 2;
        KetQuaMang k8 = Tinh(b8, d8, out m);
        k.Dung("G14 B.1 nham nho nhat DN100: Loi o '-'", k8.Loi.Count > 0 && k8.Loi[0].Contains("Bảng B.1"), Loi(k8));
    }

    // ===================== G15 dựng đồ thị =====================
    static void G15(ThuKiem k)
    {
        DauVaoMang dv = DauVaoMang.MacDinhQuet();
        B b = new B();
        b.Ong(0, 0, 0, 5, 0, 50); b.Ong(0, 5.03, 0, 10, 0, 50);                   // khe 0,03 m ⇒ gộp
        MangOng m = DungDoThi.Dung(b.dq, dv);
        k.Dung("G15 gop khe 0,03 m", m.Nut.Count == 3 && m.Doan.Count == 2, m.Nut.Count + " nut");
        b = new B(); b.Ong(0, 0, 0, 10, 0, 50); b.Ong(0, 4, 0, 4, 5, 50);           // mút chạm giữa đoạn ⇒ tách T
        m = DungDoThi.Dung(b.dq, dv);
        k.Dung("G15 tach chu T", m.Doan.Count == 3 && NutTai(m, 4, 0, 0) >= 0 && m.Nut[NutTai(m, 4, 0, 0)].Ke.Count == 3);
        b = new B(); b.Ong(0, 0, 0, 10, 0, 50); b.Ong(0, 5, -5, 5, 5, 50);           // cắt nhau cùng cao độ ⇒ nối
        m = DungDoThi.Dung(b.dq, dv);
        k.Dung("G15 cat nhau cung cao do => noi", m.Doan.Count == 4 && NutTai(m, 5, 0, 0) >= 0 && m.Nut[NutTai(m, 5, 0, 0)].Ke.Count == 4);
        DauVaoMang dk = DauVaoMang.MacDinhQuet(); dk.NoiGiao = false;
        m = DungDoThi.Dung(b.dq, dk);
        k.Dung("G15 NoiGiao Khong => khong noi", m.Doan.Count == 2);
        b = new B(); b.OngZ(0, 0, 0, 0, 10, 0, 0, 50); b.OngZ(0, 5, -5, 0.5, 5, 5, 0.5, 50);
        m = DungDoThi.Dung(b.dq, dv);
        k.Dung("G15 khac cao do 0,5 m => khong noi", m.Doan.Count == 2);
        b = new B(); DoanTho cung = b.Ong(0, 0, 0, 4, 0, 50); cung.LCung = 2 * Math.PI;
        m = DungDoThi.Dung(b.dq, dv);
        k.So("G15 cung: mot doan, L = do dai cung", m.Doan.Count == 1 ? m.Doan[0].L : double.NaN, 2 * Math.PI, 1e-12);
        b = new B(); b.Ong(0, 0, 0, 10, 0, 50); b.Dau(0, 3, 0.1); string le = b.Dau(0, 6, 0.5);
        m = DungDoThi.Dung(b.dq, dv);
        k.Dung("G15 dau giua doan => tach", m.Doan.Count == 2 && NutTai(m, 3, 0, 0) >= 0 && m.Nut[NutTai(m, 3, 0, 0)].Loai == LoaiNut.DauPhun);
        k.Dung("G15 dau cach 0,5 m => DauLe", m.DauLe.Contains(le));
        // chữ DN50 ⇒ đoạn gần, lan qua co và qua đầu phun (dãy ống thẳng)
        b = new B(); b.Ong(0, 0, 0, 5, 0, 0); b.Ong(0, 5, 0, 5, 5, 0); b.Dau(0, 5, 5); b.Ong(0, 5, 5, 5, 8, 0);
        ChuTho ch = new ChuTho(); ch.Loai = "dn"; ch.Chu = "DN50"; ch.X = 2; ch.Y = 0.3; b.dq.Chu.Add(ch);
        m = DungDoThi.Dung(b.dq, dv);
        int dn1 = 0, dn2 = 0, dn3 = -1; string ng1 = "";
        foreach (DoanMang d in m.Doan)
        {
            NutMang u = m.Nut[d.Tu], v = m.Nut[d.Toi];
            if (Math.Abs(u.Y) < 1e-9 && Math.Abs(v.Y) < 1e-9) { dn1 = d.Dn; ng1 = d.NguonDn; }
            else if (Math.Max(u.Y, v.Y) <= 5 + 1e-9) dn2 = d.Dn;
            else dn3 = d.Dn;
        }
        k.Dung("G15 chu DN50 => doan gan (chu), lan qua co, qua dau phun (lan)", dn1 == 50 && ng1 == "chu" && dn2 == 50 && dn3 == 50, dn1 + "/" + ng1 + "/" + dn2 + "/" + dn3);
        // ống đứng 2 tầng: theo tên và theo vị trí
        b = new B(); b.Tang(1, "2", 3.6, 0);
        b.Ong(0, 0, 0, 5, 0, 50); b.Ong(1, 0, 0, 5, 0, 50); b.Ong(0, 0, 3, 5, 3, 50); b.Ong(1, 0.2, 3, 5, 3, 50);
        foreach (int t in new int[] { 0, 1 }) { OngDungTho o = new OngDungTho(); o.Handle = "A" + t; o.Ten = "OD1"; o.Tang = t; o.X = 5; o.Y = 0; b.dq.OngDung.Add(o); }
        OngDungTho p0 = new OngDungTho(); p0.Handle = "P0"; p0.Tang = 0; p0.X = 5; p0.Y = 3; b.dq.OngDung.Add(p0);
        OngDungTho p1 = new OngDungTho(); p1.Handle = "P1"; p1.Tang = 1; p1.X = 5.2; p1.Y = 3; b.dq.OngDung.Add(p1);
        m = DungDoThi.Dung(b.dq, dv);
        int soDung = 0; bool khoa = false;
        foreach (DoanMang d in m.Doan) if (d.OngDung) { soDung++; if (d.Khoa == "dung:OD1#0") khoa = true; }
        k.Dung("G15 ong dung 2 tang: theo ten + theo vi tri, Khoa dung:OD1#0", soDung == 2 && khoa, soDung + " ong dung");
        // nhánh họng Khoa "hong:…"; nguồn tự chọn = cụm van; không có ⇒ mút DN lớn nhất
        b = new B(); b.Ong(0, 0, 0, 10, 0, 100); b.Ong(0, 10, 0, 10, 5, 25); b.Dau(0, 10, 5);
        HongTho h = new HongTho(); h.Handle = "TU"; h.X = 5; h.Y = 0.5; b.dq.Hong.Add(h);
        m = DungDoThi.Dung(b.dq, dv);
        bool hk = false; foreach (DoanMang d in m.Doan) if (d.NhanhHong && d.Khoa == "hong:TU") hk = true;
        k.Dung("G15 nhanh hong Khoa hong:TU", hk);
        k.Dung("G15 nguon tu chon = mut DN lon nhat", m.NutNguon >= 0 && Math.Abs(m.Nut[m.NutNguon].X) < 1e-9, m.NutNguon >= 0 ? m.Nut[m.NutNguon].X.ToString() : "-");
        b.dq.UngVienNguon.Add(new double[] { 10.1, 0, 0 });   // tâm cụm van cách chữ T 0,1 m (điểm gần nhất trên mạng = nút T)
        m = DungDoThi.Dung(b.dq, dv);
        k.Dung("G15 nguon tu chon = cum van (UngVienNguon)", m.NutNguon >= 0 && Math.Abs(m.Nut[m.NutNguon].X - 10) < 1e-9 && Math.Abs(m.Nut[m.NutNguon].Y) < 1e-9);
        // thành phần rời; thành phần chỉ có tủ ⇒ NutNguonHong
        b = new B(); b.Ong(0, 0, 0, 10, 0, 100); b.Dau(0, 10, 0);
        b.Ong(0, 0, 10, 5, 10, 50); b.Dau(0, 5, 10);
        b.Ong(0, 0, 20, 5, 20, 65); HongTho h2 = new HongTho(); h2.Handle = "TR"; h2.X = 5.5; h2.Y = 20; b.dq.Hong.Add(h2);
        b.Nguon(0, 0, 0);
        m = DungDoThi.Dung(b.dq, dv);
        k.Dung("G15 thanh phan roi = 1, nguon hong rieng = 1", m.SoThanhPhanRoi == 1 && m.NutNguonHong.Count == 1, m.SoThanhPhanRoi + "/" + m.NutNguonHong.Count);
        // Z thật 3,6 trên tầng sàn 3,6
        b = new B(); b.dq.Tang[0].CaoSan = 3.6;
        DoanTho z = b.Ong(0, 0, 0, 5, 0, 50); z.Z1 = 3.6; z.Z2 = 3.6; z.NguonZ = "z";
        m = DungDoThi.Dung(b.dq, dv);
        k.Dung("G15 Z that 3,6 => canh bao tuyet doi", CoChu(m.CanhBao, "TUYỆT ĐỐI"));
        DauVaoMang dz = DauVaoMang.MacDinhQuet(); dz.ZThatTuyetDoi = true;
        m = DungDoThi.Dung(b.dq, dz);
        k.So("G15 ZThatTuyetDoi => z = 3,6", m.Nut[0].Z, 3.6, 1e-12);
    }

    // ===================== G16 đánh số + mô hình =====================
    static void G16(ThuKiem k)
    {
        DauVaoMang dv = Dv("1", 0.08, 10, 60, 0);
        MangOng m; KetQuaMang kq = Tinh(TT2(dv), dv, out m);
        if (kq.Loi.Count > 0) { k.Loi("G16", Loi(kq)); return; }
        k.Dung("G16 nhan 1 = dau chu dao", kq.Nut.Count > 0 && kq.Nut[0].Nhan == "1" && kq.Nut[0].Nut == kq.DauChuDao);
        HashSet<string> nh = new HashSet<string>(); bool trung = false;
        foreach (KqNut n in kq.Nut) if (!nh.Add(n.Nhan)) trung = true;
        k.Dung("G16 nhan nut duy nhat", !trung);
        bool dang = true;
        foreach (KqDoan d in kq.Doan) { if (d.VeBom) continue; string[] p = d.Nhan.Split('-'); int x; if (p.Length != 2 || !int.TryParse(p[0], out x) || !int.TryParse(p[1].Replace("/2", ""), out x)) dang = false; }
        k.Dung("G16 nhan doan 'xa-gan'", dang);
        MoHinh3D mh = MoHinhThuyLuc.Tao(m, kq, 0);
        k.Dung("G16 so Net3 = so doan", mh.Net.Count == m.Doan.Count);
        int soNut = 0; foreach (Nhan3 n in mh.Nhan) if (n.Lop == "PCCC_TT_SD_NUT") soNut++;
        k.Dung("G16 Nhan3 NUT = so KqNut", soNut == kq.Nut.Count, soNut + " / " + kq.Nut.Count);
        k.Dung("G16 co 1 VungDaGiac3", mh.Vung.Count == 1);
        bool lop = true;
        foreach (Net3 n in mh.Net) if (!n.Lop.StartsWith("PCCC_TT_SD_")) lop = false;
        foreach (KyHieu3 n in mh.KyHieu) if (!n.Lop.StartsWith("PCCC_TT_SD_")) lop = false;
        foreach (Nhan3 n in mh.Nhan) if (!n.Lop.StartsWith("PCCC_TT_SD_")) lop = false;
        foreach (VungDaGiac3 n in mh.Vung) if (!n.Lop.StartsWith("PCCC_TT_SD_")) lop = false;
        k.Dung("G16 moi Lop bat dau PCCC_TT_SD_", lop);
        MoHinh3D m5 = MoHinhThuyLuc.Tao(m, kq, 5);
        bool nang = true;
        for (int i = 0; i < m.Doan.Count; i++)
        {
            int t = m.Nut[m.Doan[i].Tu].Tang;
            double mong = mh.Net[i].Z1 + (t == 1 ? 5 : 0);
            if (Math.Abs(m5.Net[i].Z1 - mong) > 1e-12) nang = false;
        }
        k.Dung("G16 dzTang 5 => tang 2 nang 5", nang);
        k.Dung("G16 MauDn(50) = 3, (125) = 210", MoHinhThuyLuc.MauDn(50) == 3 && MoHinhThuyLuc.MauDn(125) == 210);
        TrinhBayTl.DienSo(kq, m, dv, null);
        k.Dung("G16 SoTinh: 4 bang ho so + NUT/DOAN/TONG + buoc", kq.So != null && kq.So.Bang.Count == 7 && kq.So.Buoc.Count >= 10, kq.So == null ? "null" : kq.So.Bang.Count + " bang " + kq.So.Buoc.Count + " buoc");
    }

    // ===================== G17 hiệu năng =====================
    static B Luoi40(bool cao, bool hai, int seed)
    {
        B b = new B();
        Random r = new Random(seed);
        for (int h = 0; h < 40; h++)
        {
            double x = 3 * h, zh = cao ? 0.1 * h : 0;
            if (h > 0) b.OngZ(0, x - 3, 0, zh - (cao ? 0.1 : 0), x, 0, zh, 150);
            for (int s = -1; s <= 1; s += 2)
                for (int j = 0; j < 20; j++)
                {
                    double y1 = s * (j == 0 ? 0 : 1.5 + 3 * (j - 1)), y2 = s * (1.5 + 3 * j);
                    b.OngZ(0, x, y1, zh, x, y2, zh, j < 10 ? 50 : 32);
                    DauTho d = new DauTho(); d.Handle = "D" + h + "_" + s + "_" + j; d.X = x; d.Y = y2; d.Huong = 0;
                    if (cao) d.Z = zh + (r.NextDouble() - 0.5) * 0.6;
                    b.dq.Dau.Add(d);
                }
            if (hai) { b.OngZ(0, x, 58.5, zh, x, 60, zh, 32); b.OngZ(0, x, -58.5, zh, x, -60, zh, 32); }
        }
        if (hai) for (int h = 1; h < 40; h++) { double zh = cao ? 0.1 * h : 0; b.OngZ(0, 3 * (h - 1), 60, zh - (cao ? 0.1 : 0), 3 * h, 60, zh, 100); b.OngZ(0, 3 * (h - 1), -60, zh - (cao ? 0.1 : 0), 3 * h, -60, zh, 100); }
        b.Ong(0, -5, 0, 0, 0, 150); b.Nguon(-5, 0, 0);
        return b;
    }

    static void G17(ThuKiem k)
    {
        foreach (int ca in new int[] { 0, 1, 2, 3, 4 })
        {
            B b = Luoi40(ca == 1 || ca == 2 || ca == 3, ca >= 2, 7);
            DauVaoMang dv = Dv("3", 0.24, 60, 120, Kg(5.6)); dv.CachVung = "TuDong"; dv.Q1 = double.NaN; dv.LuonGiaiMang = ca == 2;
            // giờ CPU của chính tiến trình thử, không phải giờ đồng hồ: máy bận thì giờ đồng hồ tăng, giờ CPU gần như không. Ngưỡng ≈ 3 lần số đo 24/12/2026 (lưới giải mạng 9 s, các ca khác 3–5,5 s):
            // đủ chỗ cho máy chậm hơn; thử nhiều vùng như trước khi có giới hạn (50 s) hoặc bộ giải chậm đi vài lần thì vượt
            TimeSpan cpu = Process.GetCurrentProcess().TotalProcessorTime; MangOng m; KetQuaMang kq;
            GiaiMang.VungMs = 600000; try { kq = Tinh(b, dv, out m); } finally { GiaiMang.VungMs = 10000; }      // bỏ chốt đồng hồ: số vùng phải tự dừng ở giới hạn tất định
            double giay = (Process.GetCurrentProcess().TotalProcessorTime - cpu).TotalSeconds;
            string ten = ca == 0 ? "G17 luoi 40x40 TuDong" : ca == 1 ? "G17b nhieu cao do" : ca == 2 ? "G17b luoi that (ong gop 2 dau, LuonGiaiMang)"
                : ca == 3 ? "G17c luoi that nhieu cao do, B.2.12 mo rong" : "G17c luoi that phang, B.2.12 mo rong";
            int han = ca == 2 ? 30 : 15; k.Dung(ten + " < " + han + " s CPU, khong loi", kq.Loi.Count == 0 && giay < han, Loi(kq) + " " + giay + " s CPU, n=" + kq.N + ", " + kq.CachGiai);
            if (ca == 1 && kq.Loi.Count == 0) k.Dung("G17b cay nhieu cao do: khong kiem cheo (P0 khac)", double.IsNaN(kq.SaiSoKiemCheo));
            if (ca == 2 && kq.Loi.Count == 0)
            {
                k.Chu("G17b luoi that: giai_mang", kq.CachGiai, "giai_mang");
                // 1600 đầu đều nằm trên vòng, trừ hai đầu xa như nhau của (a) và đầu cao nhất của (b); giới hạn = MANG_DOAN 30000 / 1797 đoạn trên vòng = 16 vùng, thêm 4 rồi 5 vùng dò giữa nhánh nặng nhất
                k.Dung("G17b luoi that: so vung thu theo co mang, khong theo dong ho", m.Doan.Count == 1798 && kq.VungChuaThu == 1600 - 3 - 25 && CoChu(kq.CanhBao, "giới hạn 25 vùng"), m.Doan.Count + " đoạn, chưa thử " + kq.VungChuaThu);
            }
            if (ca >= 3 && kq.Loi.Count == 0) k.Chu("G17c luoi that: b212", kq.CachGiai, "b212");
        }
    }

    // ===================== G22 bộ giải trên bản vẽ dựng qua DungDoThi =====================
    static void G22(ThuKiem k)
    {
        // 72 đầu: phía phải 14 nhánh DN50 xa nguồn, phía trái 4 nhánh DN25 trên ống chính DN50 (vùng bất lợi thật). Cuối nhánh trái: 0 dừng đúng đầu cuối · 1 vẽ dư 0,3 m · 2 nối vào ống góp thứ hai (mạng thang)
        double pb = 0;
        for (int ca = 0; ca < 3; ca++)
        {
            B b = new B(); b.Nguon(0, 0, 0); b.Ong(0, 0, 0, 55, 0, 100); b.Ong(0, 0, 0, -19, 0, 50); double[] buoc = { 1.5, 3, 3, 3 };
            for (int i = 0; i < 14; i++) b.Chuoi(0, 16 + 3 * i, 0, 0, 1, buoc, new int[] { 50, 50, 50, 50 }, null);
            for (int i = 0; i < 4; i++) { b.Chuoi(0, -10 - 3 * i, 0, 0, 1, buoc, new int[] { 25, 25, 25, 25 }, null); if (ca > 0) b.Ong(0, -10 - 3 * i, 10.5, -10 - 3 * i, ca == 1 ? 10.8 : 12, 25); }
            if (ca == 2) b.Ong(0, -10, 12, -19, 12, 25);
            MangOng m; KetQuaMang kq = Tinh(b, Dv22(0.12, 60, 5), out m); string g = ca == 0 ? "nhanh dung dung dau cuoi" : ca == 1 ? "nhanh ve du 0,3 m qua dau cuoi" : "nhanh noi hai ong chinh";
            k.Dung("G22 " + g + ": vung bat loi o phia ong nho", kq.Loi.Count == 0 && SoDau22(m) == 72 && m.Nut[kq.DauChuDao].X < 0, Loi(kq) + " x = " + (kq.DauChuDao < 0 ? "?" : m.Nut[kq.DauChuDao].X + "") + ", PB " + kq.PB);
            if (ca == 0) pb = kq.PB; else if (ca == 1) k.So("G22 " + g + ": PB nhu khong ve du", kq.PB, pb, 1e-9);
        }

        // hai trục DN50 cấp ống chính 6 nhánh; tủ rẽ ngay chân trục thứ hai ⇒ nối thẳng nguồn, không có ống sprinkler nào để kiểm K14
        foreach (bool rieng in new bool[] { false, true })
        {
            B b = new B(); b.Nguon(0, 0, 0); b.Ong(0, 0, 0, 20, 0, 50); b.Ong(0, 0, 15, 20, 15, 50); b.Ong(0, 20, 0, 20, 15, 50); b.dq.NguonThem.Add(new double[] { 0, 15, 0 });
            for (int i = 0; i < 6; i++) b.Chuoi(0, 20, 3 * i, 1, 0, new double[] { 1.5, 3, 3, 3 }, new int[] { 32, 32, 32, 32 }, null);
            b.Ong(0, 0, 15, -1, 15, 50); TuTen(b, 0, -1, 15, "T1");
            DauVaoMang dv = Dv22(0.12, 60, 5); dv.Hong = rieng ? HongRieng(0.21) : HongRv(0.21); MangOng m; KetQuaMang kq = Tinh(b, dv, out m); string g = rieng ? " (khai mach rieng)" : "";
            k.Dung("G22 tu re tai nguon thu hai: khong ghi DnTu" + g, kq.Loi.Count == 0 && m.Doan.Exists(delegate(DoanMang d) { return d.Khoa == MangOng.KHOA_NGUON_AO; }) && kq.DnTu.Count == 0, Loi(kq) + " " + string.Join(",", kq.DnTu.ConvertAll(delegate(int[] t) { return m.Nut[t[0]].Handle + ":" + t[1]; }).ToArray()));
            TrinhBayTl.DienSo(kq, m, dv, null); k.Dung("G22 tu re tai nguon thu hai: khong co dong K14" + g, Kiem(kq, "K14") == null, Kiem(kq, "K14") == null ? "" : Kiem(kq, "K14").GiaTri);
            k.Dung("G22 tu re tai nguon thu hai: khong bao tu re tu ong dang cap dau phun" + g, !CoChu(kq.CanhBao, "tủ rẽ từ ống đang cấp đầu phun"));
        }
    }
    static int SoDau22(MangOng m) { return m.Nut.FindAll(delegate(NutMang n) { return n.Loai == LoaiNut.DauPhun; }).Count; }
    static DauVaoMang Dv22(double i, double s, double qmin) { DauVaoMang dv = Dv("2", i, qmin, s, 6); dv.CachVung = "TuDong"; return dv; }

    // ===================== G18 không sửa mạng =====================
    static void G18(ThuKiem k)
    {
        TsSoLieu s = CaMau.Goc(); s.Vong = null;
        DauVaoMang dv = Dv("5", 0.16, 30, 90, 0);
        MangOng m; KetQuaMang k1 = Tinh(TuTs(s, 0, 0, dv, null), dv, out m);
        int sn = m.Nut.Count, sd = m.Doan.Count;
        dv.DaGiac = new List<double[]> { new double[] { -0.5, -12 }, new double[] { 0.5, -12 }, new double[] { 0.5, 4 }, new double[] { -0.5, 4 } };
        KetQuaMang k2 = GiaiMang.Giai(m, dv);
        int coNhan = 0; foreach (NutMang n in m.Nut) if (n.Nhan != "") coNhan++;
        k.Dung("G18 Nut/Doan khong doi sau 2 lan giai", m.Nut.Count == sn && m.Doan.Count == sd && k1.Loi.Count == 0 && k2.Loi.Count == 0, Loi(k1) + Loi(k2));
        k.Dung("G18 so nut co nhan = so KqNut lan sau", coNhan == k2.Nut.Count, coNhan + " / " + k2.Nut.Count);
    }

    // ===================== G19 trình bày (sửa review vòng 1): K3 vùng gồm mọi đầu, số thay vào, Stt đa giác =====================
    static B SauDau(double xNguon)
    {
        B b = new B();
        b.Ong(0, xNguon, 0, 0, 0, 50); b.Ong(0, 0, 0, 9, 0, 50); b.Ong(0, 0, 0, 0, 2.7, 50); b.Ong(0, 0, 2.7, 9, 2.7, 25);
        foreach (double y in new double[] { 0, 2.7 }) foreach (double x in new double[] { 3, 6, 9 }) b.Dau(0, x, y);
        b.Nguon(xNguon, 0, 0);
        return b;
    }
    static BuocTinh Buoc(KetQuaMang kq, string ten) { foreach (BuocTinh b in kq.So.Buoc) if (b.Ten.StartsWith(ten)) return b; return null; }
    static bool CoSo(string s) { foreach (char c in s ?? "") if (char.IsDigit(c)) return true; return false; }

    static void G19(ThuKiem k)
    {
        foreach (bool ct5 in new bool[] { false, true })
        {
            DauVaoMang dv = Dv("1", 0.08, 10, 60, Kg(5.6)); dv.CachVung = "TuDong"; dv.Q1 = double.NaN; dv.ApDungCt5 = ct5;
            dv.VeBom.Add(new DoanVeBom { Dn = 50, L = 10, CaQ = true });
            MangOng m; KetQuaMang kq = Tinh(SauDau(-3), dv, out m);
            if (kq.Loi.Count > 0) { k.Loi("G19", Loi(kq)); return; }
            TrinhBayTl.DienSo(kq, m, dv, null);
            string t = "G19 CT5 " + (ct5 ? "Có" : "Không");
            k.Dung(t + ": 6 đầu, Stt < S", kq.N == 6 && kq.Stt < 60, kq.N + " đầu, Stt " + kq.Stt);
            PhepKiem k3 = Kiem(kq, "K3");
            k.Dung(t + ": K3 đạt (vùng gồm mọi đầu)", k3 != null && k3.Muc == MucDat.Dat, k3 == null ? "null" : k3.GiaTri);
            if (!ct5) k.Chua(t + ": K3 ghi CT5 tắt ⇒ Q_yc = Q_H", k3.GiaTri, "CT5 tắt");
            if (!ct5) k.So(t + ": Q_yc = Q_H", kq.Qyc, 10, 1e-12);
            if (!ct5) continue;
            // mọi bước 5–8 + Q_CT có ký hiệu và có số thay vào
            List<string> thieu = new List<string>();
            foreach (BuocTinh b in kq.So.Buoc)
                if ((b.Nhom.StartsWith("5.") || b.Nhom.StartsWith("6.") || b.Nhom.StartsWith("7.") || b.Nhom.StartsWith("8.") || b.Ten.StartsWith("Tổng lưu lượng")) && (b.KyHieu == "" || !CoSo(b.ThaySo)))
                    thieu.Add(b.Ten);
            k.Dung("G19 bước 5–8, Q_CT: có ký hiệu + số thay vào", thieu.Count == 0, string.Join("; ", thieu.ToArray()));
            k.Chua("G19 Lưu lượng bơm thay max(Q_CT + QVT; …)", Buoc(kq, "Lưu lượng bơm").ThaySo, "max(" + SoVn.Viet(kq.Qct, 3) + " + ");
            k.Chua("G19 Thể tích bể thay Qbom", Buoc(kq, "Thể tích").ThaySo, SoVn.Viet(kq.Qbom, 3));
            k.Chua("G19 Chênh cao có z_ĐP", Buoc(kq, "Chênh cao").ThaySo, "z_ĐP = ");
            k.Chua("G19 Áp cuối đường ống thay P_nguồn", Buoc(kq, "Áp cuối đường ống").ThaySo, SoVn.Viet(kq.PNguon, 5));
            double zDp = dv.ZBom + kq.Z * 100, zNg = m.Nut[m.NutNguon].Z;
            k.So("G19 P_DĐ1 + P_DĐ2 = P_J − P1 − (z_ĐP − z_nguồn)/100", kq.PDD1 + kq.PDD2, kq.PJ - kq.P1 - (zDp - zNg) / 100, 1e-9);
            k.Chua("G19 Cận trên đầu thay PB + P_H − (z_e − z_B)/100", Buoc(kq, "Cận trên").ThaySo, "đầu: D");
            // Stt đa giác: in đúng công thức đa giác
            DauVaoMang dg = Dv("1", 0.08, 10, 60, Kg(5.6)); dg.Q1 = double.NaN;
            MangOng m2; KetQuaMang k2 = Tinh(SauDau(-3), dg, out m2);
            if (k2.Loi.Count > 0) { k.Loi("G19 DaGiac", Loi(k2)); return; }
            TrinhBayTl.DienSo(k2, m2, dg, null);
            BuocTinh s = Buoc(k2, "Diện tích vùng tính");
            k.Dung("G19 DaGiac: bước Stt là công thức đa giác", s != null && s.Ten.Contains("đa giác") && s.CongThuc.Contains("½") && s.ThaySo.StartsWith("4 đỉnh"), s == null ? "null" : s.Ten + " | " + s.ThaySo);
        }
    }

    // ===================== G20 dựng đồ thị (sửa review vòng 1) =====================
    static int SoDungTrucDung(MangOng m) { int n = 0; foreach (DoanMang d in m.Doan) if (d.OngDung && Math.Abs(m.Nut[d.Tu].X - m.Nut[d.Toi].X) < 1e-9 && Math.Abs(m.Nut[d.Tu].Y - m.Nut[d.Toi].Y) < 1e-9) n++; return n; }

    static void G20(ThuKiem k)
    {
        // P2: nguồn tự chọn bỏ ống lẻ DN lớn không đầu phun
        B b = new B();
        b.Ong(0, 0, 0, 3, 0, 50); b.Ong(0, 3, 0, 6, 0, 25); b.Ong(0, 6, 0, 9, 0, 25); b.Dau(0, 6, 0); b.Dau(0, 9, 0);
        b.Ong(0, 30, 0, 40, 0, 100);
        MangOng m = DungDoThi.Dung(b.dq, DauVaoMang.MacDinhQuet());
        k.Dung("G20 P2 nguồn = (0,0), không rời", m.NutNguon >= 0 && Math.Abs(m.Nut[m.NutNguon].X) < 1e-9 && m.SoThanhPhanRoi == 0,
            m.NutNguon < 0 ? "không nguồn" : m.Nut[m.NutNguon].X + ", rời " + m.SoThanhPhanRoi);

        // chân ống đứng làm nguồn: tầng 1 chỉ có ký hiệu ống đứng, tầng 2 có mạng
        b = new B(); b.Tang(1, "2", 3.6, 0);
        b.Ong(1, 0, 0, 6, 0, 50); b.Dau(1, 3, 0); b.Dau(1, 6, 0);
        foreach (int t in new int[] { 0, 1 }) { OngDungTho o = new OngDungTho(); o.Handle = "OD" + t; o.Tang = t; o.Dn = 65; b.dq.OngDung.Add(o); }
        m = DungDoThi.Dung(b.dq, DauVaoMang.MacDinhQuet());
        k.Dung("G20 chân ống đứng tầng 1 là nguồn", m.NutNguon >= 0 && m.Nut[m.NutNguon].Tang == 0 && m.SoThanhPhanRoi == 0, m.NutNguon < 0 ? "không nguồn" : "tầng " + m.Nut[m.NutNguon].Tang);

        // P1: Z rác 0,5 mm ở nhánh, ống chính Z NaN, cao tim ống 3 m ⇒ vẫn nối
        b = new B(); b.dq.Tang[0].CaoOng = 3;
        b.Ong(0, 0, 0, 10, 0, 50); b.Nguon(0, 0, 0);
        DoanTho r = b.Ong(0, 5, 0, 5, 6, 25); r.Z1 = r.Z2 = 0.0005; r.NguonZ = "z";
        b.Dau(0, 5, 3); b.Dau(0, 5, 6);
        m = DungDoThi.Dung(b.dq, DauVaoMang.MacDinhQuet());
        k.Dung("G20 P1 Z rác ⇒ nối, có cảnh báo", m.SoThanhPhanRoi == 0 && CoChu(m.CanhBao, "≈ 0"), "rời " + m.SoThanhPhanRoi);
        r.Z1 = r.Z2 = 2;
        m = DungDoThi.Dung(b.dq, DauVaoMang.MacDinhQuet());
        k.Dung("G20 P1 Z 2 m ≠ tim ống 3 m ⇒ cảnh báo riêng", CoChu(m.CanhBao, "khác cao độ tim ống"), string.Join(" | ", m.CanhBao.ToArray()));

        // P10: hai trục không tên sát nhau (0,4 m) ⇒ hai đoạn đứng thẳng, không nối chéo, không mất trục
        b = new B(); b.Tang(1, "2", 3.6, 0);
        b.Ong(0, 0, 0, 10, 0, 100); b.Nguon(0, 0, 0); b.Ong(0, 10, 0.4, 10, 5, 65);
        b.Ong(1, 10, 0, 10, -6, 50); b.Dau(1, 10, -3); b.Dau(1, 10, -6); b.Ong(1, 10, 0.4, 10, 5, 65);
        double[,] kh = { { 10, 0.4, 0 }, { 10, 0, 0 }, { 10, 0, 1 }, { 10, 0.4, 1 } };   // B0, A0, A1, B1 (thứ tự cũ gây nối chéo)
        for (int i = 0; i < 4; i++) { OngDungTho o = new OngDungTho(); o.Handle = "T" + i; o.X = kh[i, 0]; o.Y = kh[i, 1]; o.Tang = (int)kh[i, 2]; o.Dn = 65; b.dq.OngDung.Add(o); }
        m = DungDoThi.Dung(b.dq, DauVaoMang.MacDinhQuet());
        int soDung = 0; foreach (DoanMang d in m.Doan) if (d.OngDung) soDung++;
        k.Dung("G20 P10 hai trục: 2 đoạn đứng thẳng, đầu nối nguồn", soDung == 2 && SoDungTrucDung(m) == 2 && m.SoThanhPhanRoi == 0 && CoChu(m.CanhBao, "nên đặt tên trục"),
            "dung " + soDung + ", thang " + SoDungTrucDung(m) + ", roi " + m.SoThanhPhanRoi);

        // P9: ống chéo dài — lưới theo ô cắt qua (O(L)); giao chéo + chữ T trên ống chéo vẫn nhận
        b = new B();
        b.Ong(0, 0, 0, 5000, 5000, 100);
        Stopwatch sw = Stopwatch.StartNew();
        m = DungDoThi.Dung(b.dq, DauVaoMang.MacDinhQuet());
        sw.Stop();
        k.Dung("G20 P9 ống chéo 5000 × 5000 m < 3 s", sw.ElapsedMilliseconds < 3000 && m.Doan.Count == 1, sw.ElapsedMilliseconds + " ms");
        b = new B();
        b.Ong(0, 0, 0, 100, 37, 50); b.Ong(0, 0, 37, 100, 0, 50); b.Ong(0, 40, 14.8, 40, 5, 25);
        m = DungDoThi.Dung(b.dq, DauVaoMang.MacDinhQuet());
        int bac4 = 0, bac3 = 0; foreach (NutMang n in m.Nut) { if (n.Ke.Count == 4) bac4++; if (n.Ke.Count == 3) bac3++; }
        k.Dung("G20 P9 giao chéo (bậc 4) + chữ T trên ống chéo (bậc 3)", bac4 == 1 && bac3 == 1, "bac4 " + bac4 + ", bac3 " + bac3);
        b = new B();
        b.Ong(0, 0, 0, 1500000, 1500000, 100);
        m = DungDoThi.Dung(b.dq, DauVaoMang.MacDinhQuet());
        k.Dung("G20 P9 ống 1,5e6 m (sai đơn vị) ⇒ dừng, báo INSUNITS", CoChu(m.CanhBao, "INSUNITS"), string.Join(" | ", m.CanhBao.ToArray()));
    }

    // ===================== G21 cao độ tấm phun theo nguồn Z của đầu (KE_HOACH 4.2 bước 1 + 4; REVIEW 2a việc 3) =====================
    static double ZDauCua(MangOng m, string h) { int i = NutH(m, h); return i < 0 ? double.NaN : m.Nut[i].ZDau; }
    static DauTho DauCuoi(B b) { return b.dq.Dau[b.dq.Dau.Count - 1]; }

    static void G21(ThuKiem k)
    {
        // tầng 2 sàn 3,6 m; ống chưa có Z (tim ống 0,3 m); đầu XData z 0,3 (so với SÀN) và đầu Z thật 3,9 (Position.Z)
        B b = new B(); b.Tang(1, "2", 3.6, 0.3);
        b.Ong(1, 0, 0, 10, 0, 50);
        string hx = b.Dau(1, 5, 0); DauTho dx = DauCuoi(b); dx.Z = 0.3; dx.NguonZ = "xdata";
        string hz = b.Dau(1, 10, 0); DauTho dz = DauCuoi(b); dz.Z = 3.9; dz.NguonZ = "z";
        DauVaoMang tuyet = DauVaoMang.MacDinhQuet(); tuyet.ZThatTuyetDoi = true;
        MangOng m = DungDoThi.Dung(b.dq, tuyet);
        k.So("G21 TL_Z_THAT tuyệt đối: đầu XData z 0,3 ⇒ ZDau = 3,6 + 0,3 (XData luôn so với sàn)", ZDauCua(m, hx), 3.9, 1e-12);
        k.So("G21 TL_Z_THAT tuyệt đối: đầu Z thật 3,9 ⇒ ZDau 3,9", ZDauCua(m, hz), 3.9, 1e-12);
        m = DungDoThi.Dung(b.dq, DauVaoMang.MacDinhQuet());
        k.So("G21 so với sàn: đầu XData z 0,3 ⇒ 3,9", ZDauCua(m, hx), 3.9, 1e-12);
        k.So("G21 so với sàn: đầu Z thật 3,9 ⇒ 3,6 + 3,9", ZDauCua(m, hz), 7.5, 1e-12);
        k.Dung("G21 so với sàn: đầu Z thật 3,9 ≥ ½ cao tầng ⇒ cảnh báo TUYỆT ĐỐI", CoChu(m.CanhBao, "TUYỆT ĐỐI"), string.Join(" | ", m.CanhBao.ToArray()));
        dz.Z = double.NaN; dx.Z = 3.0;
        m = DungDoThi.Dung(b.dq, DauVaoMang.MacDinhQuet());
        k.Dung("G21 đầu XData z 3,0: không cảnh báo TUYỆT ĐỐI (chỉ Z thật)", !CoChu(m.CanhBao, "TUYỆT ĐỐI"), string.Join(" | ", m.CanhBao.ToArray()));
        // Z thật 1 mm so với sàn (block chèn lệch Z): coi như chưa có Z ⇒ ZDau = cao tim ống ± chênh đầu = như đầu Z NaN (review v2), có cảnh báo
        double zNaN = ZDauCua(m, hz);
        dz.Z = 0.001; dz.NguonZ = "z";
        m = DungDoThi.Dung(b.dq, DauVaoMang.MacDinhQuet());
        k.So("G21 đầu Z thật 0,001 ⇒ như chưa có Z", ZDauCua(m, hz), zNaN, 1e-12);
        k.Dung("G21 đầu Z thật 0,001: ZDau không sát sàn", Math.Abs(ZDauCua(m, hz) - 3.601) > 0.1, ThuKiem.In(ZDauCua(m, hz)));
        k.Dung("G21 đầu Z thật 0,001: cảnh báo ≈ 0", CoChu(m.CanhBao, "Z thật ≈ 0"), string.Join(" | ", m.CanhBao.ToArray()));
    }
}
