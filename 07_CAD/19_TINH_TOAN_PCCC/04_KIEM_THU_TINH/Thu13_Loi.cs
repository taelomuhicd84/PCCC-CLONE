// Thu13_Loi.cs — phép tính 13 (hút khói): lưu lượng, hệ số, cột áp.
using System;
using System.Collections.Generic;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;

public class Thu13_Loi
{
    public static void Chay(ThuKiem k)
    {
        k.NguyenVan("HK-JSON", DocJson.Doc(TimDuLieu.FileDuLieu(PhienHutKhoi.DU_LIEU)), 24);
        k.NguyenVan("HK-JSON H1", DocJson.Doc(TimDuLieu.FileDuLieu(PhienHutKhoi.HE_SO)), 2);
        BangTra(k);
        HeSo(k);
        LuuLuong(k);
        ChonCo(k);
        Mau(k);
        TangHam(k);
        CayMau(k);
        TinhChat(k);
        KiemVaLoi(k);
        XaDaiNhat(k);
        KiemHanhLang(k);
        DocCo(k);
        LamTron(k);
    }

    // ---- dựng số liệu ----
    static void Dat(List<ThamSo> ts, params string[] o)
    {
        for (int i = 0; i < o.Length; i += 2) { ThamSo t = Hk.Tim(ts, o[i]); t.GiaTri = o[i + 1]; t.Nguon = NguonSo.Nhap; }
    }
    static void Muc(List<ThamSo> ts, string ma, int chon) { ThamSo t = Hk.Tim(ts, ma); Dat(ts, ma, t.LuaChon[chon]); }
    static VungHk Vung(double a, int loai, params string[] o)
    {
        VungHk v = new VungHk();
        v.A = a; v.Ts = ThamSoHk.TaoVung("Vùng thử", a);
        Muc(v.Ts, "HK_VLOAI", loai);
        Dat(v.Ts, o);
        return v;
    }
    static KqHk Kq(params string[] o)
    {
        KqHk kq = new KqHk();
        kq.Ts = ThamSoHk.TaoMacDinh();
        Dat(kq.Ts, o);
        return kq;
    }
    static KqHk TinhQ(KqHk kq, params VungHk[] v) { kq.Vung.AddRange(v); LuuLuongHk.Tinh(kq); return kq; }

    /// nut: x, y, cha, số miệng tại nút (thứ tự miệng = thứ tự nút). Nút 0 = quạt.
    static KqHk Cay(KqHk kq, double q, double[][] nut)
    {
        TuyenHk t = kq.Tuyen = new TuyenHk();
        foreach (double[] d in nut)
        {
            NutHk n = new NutHk();
            n.X = d[0]; n.Y = d[1]; n.Cha = (int)d[2];
            if (n.Cha >= 0) n.L = Hk.Tron2(Math.Sqrt(Math.Pow(n.X - t.Nut[n.Cha].X, 2) + Math.Pow(n.Y - t.Nut[n.Cha].Y, 2)));
            for (int i = 0; i < (int)d[3]; i++)
            {
                MiengHk m = new MiengHk(); m.X = n.X; m.Y = n.Y;
                n.Mieng.Add(t.Mieng.Count); t.Mieng.Add(m);
            }
            t.Nut.Add(n);
        }
        kq.QQuat = q;
        return kq;
    }
    static double[] N(double x, double y, int cha, int mieng) { return new double[] { x, y, cha, mieng }; }
    static KqHk Te() { return Cay(Kq(), 9000, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 0), N(20, 0, 1, 1), N(10, 5, 1, 1), N(10, 12, 3, 1) }); }
    /// Ghim cỡ từng đoạn (nút 1, 2, ...) bằng nhãn sửa tay: số đối chiếu tính tay theo đúng các cỡ này, không theo cỡ máy chọn.
    static KqHk Ep(KqHk kq, params string[] co)
    {
        for (int i = 0; i < co.Length; i++) { NutHk n = kq.Tuyen.Nut[i + 1]; n.CoTay = Hk.DocCo(co[i], out n.Rong, out n.Cao); }
        return kq;
    }
    static KqHk TeEp() { return Ep(Te(), "500x450", "300x250", "400x350", "300x250"); }
    static KqHk Ham(double q, params string[] o)
    {
        KqHk kq = Kq("HK_Q", "2000", "HK_CO", "400x200", "HK_R", "0,9", "HK_D", "290", "HK_H", "250");
        Dat(kq.Ts, o);
        Cay(kq, q, new double[][] { N(10.475, 2.682, -1, 0), N(8.015, 2.682, 0, 1), N(3.011, 2.682, 1, 1), N(1.398, 2.682, 2, 0), N(1.398, 0, 3, 0), N(0, 0, 4, 1) });
        foreach (MiengHk m in kq.Tuyen.Mieng) { m.Rong = 400; m.Cao = 200; }
        return kq;
    }
    static void Tong(ThuKiem k, string ca, KqHk kq, params double[] mong)
    {
        List<CotApHk.UngVien> ds = CotApHk.XetTuyen(kq);
        if (!k.Dung(ca + " số tuyến xét", ds.Count == mong.Length, ds.Count + "")) return;
        for (int i = 0; i < mong.Length; i++) k.SoTuyetDoi(ca + " tuyến " + (i + 1), ds[i].Tong, mong[i], 0.0006);
    }
    static DongCotAp Dong(KqHk kq, string dau) { return kq.Dong.Find(delegate(DongCotAp d) { return d.Ten.StartsWith(dau, StringComparison.Ordinal); }); }
    static double Co(KqHk kq, string dau) { DongCotAp d = Dong(kq, dau); return d == null ? double.NaN : d.Co; }
    static PhepKiem Phep(KqHk kq, string dau) { return kq.So.Kiem.Find(delegate(PhepKiem p) { return p.Ten.StartsWith(dau, StringComparison.Ordinal); }); }
    static void MucLa(ThuKiem k, string ca, KqHk kq, string dau, MucDat mong) { PhepKiem p = Phep(kq, dau); k.Dung(ca, p != null && p.Muc == mong, p == null ? "không có phép kiểm" : p.Muc + ": " + p.GiaTri); }

    // ---- ca thử ----
    static void BangTra(ThuKiem k)
    {
        object[][] o = {
            new object[] { "CR3-1", 0.5, 0.25, 1.53 }, new object[] { "CR3-1", 2.0, 8.0, 0.15 }, new object[] { "CR3-1-K", 0.0, 45.0, 0.6 }, new object[] { "CR3-1-K", 0.0, 180.0, 1.4 },
            new object[] { "CR3-6", 20.0, 1.0, 0.07 }, new object[] { "CR3-6", 90.0, 8.0, 0.83 }, new object[] { "5-3-MAIN", 0.0, 0.8, 0.6 }, new object[] { "5-3-MAIN", 0.0, 1.0, 0.55 },
            new object[] { "5-3-BRANCH", 0.2, 1.0, -0.24 }, new object[] { "5-3-BRANCH", 0.5, 0.4, 1.1 }, new object[] { "4-4", 0.5, 30.0, 0.21 }, new object[] { "4-4", 2.0, 45.0, 0.22 },
            new object[] { "4-5", 2.0, 45.0, 0.33 }, new object[] { "4-5", 10.0, 180.0, 0.88 }, new object[] { "4-6-LON", 1e5, 2.0, 0.28 }, new object[] { "4-6-LON", 5e5, 50.0, 2.5 },
            new object[] { "4-6-NHO", 1e5, 1.0, 0.11 }, new object[] { "4-6-NHO", 1e4, 50.0, 0.37 }, new object[] { "H1", 0.0, 0.9, 0.82 }, new object[] { "H1", 1.0, 2.4, 0.5 } };
        bool n;
        foreach (object[] a in o)
        {
            double x = BangCoHk.Tra((string)a[0], (double)a[1], (double)a[2], out n);
            k.Dung("HK-BANG " + a[0] + " (" + a[1] + "; " + a[2] + ")", !n && Math.Abs(x - (double)a[3]) <= 1e-9, x + "");
        }
        double mep = BangCoHk.Tra("H1", 0, 3, out n);
        k.Dung("HK-BANG ngoài miền lấy mép, có cờ", n && Math.Abs(mep - 0.41) <= 1e-9, mep + "");
        k.Nem("HK-BANG thiếu bảng thì ném lỗi", delegate { bool m; BangCoHk.Tra("khong co", 0, 0, out m); });
    }

    static void HeSo(ThuKiem k)
    {
        string g;
        k.SoTuyetDoi("HK-CO co cong 0,9; 0,5; 90", BangCoHk.CoCong(0.9, 0.5, 90, out g), 0.36, 1e-9);
        k.SoTuyetDoi("HK-CO co cong 1; 0,5; 90", BangCoHk.CoCong(1, 0.5, 90, out g), 0.25, 1e-9);
        k.SoTuyetDoi("HK-CO co cong 1; 1; 45", BangCoHk.CoCong(1, 1, 45, out g), 0.13, 1e-9);
        k.SoTuyetDoi("HK-CO co vát 90; 2", BangCoHk.CoVat(90, 2, out g), 1.07, 1e-9);
        k.Chu("HK-CO ghi chú co vát", g, "CR3-6, H/W = 2");
        k.SoTuyetDoi("HK-CO co vát 90; 0,5", BangCoHk.CoVat(90, 0.5, out g), 1.27, 1e-9);
        k.SoTuyetDoi("HK-CO co vát 50; 1", BangCoHk.CoVat(50, 1, out g), 0.41, 1e-9);
        k.SoTuyetDoi("HK-CO hợp lưu thẳng 1/2", BangCoHk.HopLuuThang(0.5, out g), 0.53, 1e-9);
        k.Chu("HK-CO ghi chú hợp lưu", g, "ASHRAE 5-3, dòng nhập góp 50 %");
        k.SoTuyetDoi("HK-CO hợp lưu thẳng 1/3", BangCoHk.HopLuuThang(1.0 / 3, out g), 0.41, 1e-9);
        double[][] re = { new double[] { 1, 1, 1.10 }, new double[] { 1, 0.5, 3.05 }, new double[] { 0.5, 0.5, 0.88 }, new double[] { 0.25, 0.35, 0.40 }, new double[] { 0.2, 1, 0 } };
        foreach (double[] r in re) k.SoTuyetDoi("HK-CO nhánh rẽ " + r[0] + "; " + r[1], BangCoHk.HopLuuRe(r[0], r[1], out g), r[2], 1e-9);
        k.Chua("HK-CO bảng âm lấy 0, có ghi", g, "bảng cho −0,24, lấy 0");
        k.SoTuyetDoi("HK-CO đổi cỡ 1:2", BangCoHk.DoiCo(1, 2, out g), 0.21, 1e-9);
        k.SoTuyetDoi("HK-CO đổi cỡ 1:1,25", BangCoHk.DoiCo(1, 1.25, out g), 0.08, 1e-9);
        k.SoTuyetDoi("HK-CO côn vào cổ 290", BangCoHk.ConVao(400, 200, 2000, 290, out g), 0.16, 1e-9);
        k.Chu("HK-CO ghi chú côn vào", g, "ASHRAE 4-6, cổ Ø290");
        k.SoTuyetDoi("HK-CO côn ra cổ 290", BangCoHk.ConRa(400, 200, 290, out g), 0.48, 1e-9);
        k.Chu("HK-CO ghi chú côn ra", g, "ASHRAE 4-5, cổ Ø290");
        k.SoTuyetDoi("HK-CO côn vào cổ 400", BangCoHk.ConVao(400, 200, 2000, 400, out g), 0.17, 1e-9);
        k.SoTuyetDoi("HK-CO côn ra cổ 400", BangCoHk.ConRa(400, 200, 400, out g), 0.05, 1e-9);
        // ---- ASHRAE 2001, ống chữ nhật: số mong tính tay từ ô bảng ----
        object[][] a = {
            new object[] { "ER5-3-S", 0.0, 0.2, 11.91 }, new object[] { "ER5-3-B", 0.0, 0.7, 0.93 }, new object[] { "SR5-13-B", 0.5, 0.4, 1.12 }, new object[] { "SR5-13-S", 0.9, 0.1, 51.37 },
            new object[] { "SR5-1-B-0.75", 0.5, 0.3, 0.89 }, new object[] { "SR5-1-S-0.75", 1.0, 0.5, -0.02 }, new object[] { "SR5-14", 0.0, 1.0, 1.0 }, new object[] { "ER4-1", 0.5, 30.0, 0.24 }, new object[] { "SR4-1", 4.0, 30.0, 6.72 },
            new object[] { "ER4-3", 2.0, 15.0, 0.28 }, new object[] { "SR4-3", 4.0, 180.0, 10.24 }, new object[] { "CR3-17", 1.0, 2.0, 4.18 }, new object[] { "CR6-1", 1.2, 0.65, 0.52 }, new object[] { "CR9-1", 2.0, 65.0, 155.0 },
            new object[] { "CR9-3", 1.0, 80.0, 361.0 }, new object[] { "CR9-4", 0.5, 50.0, 33.99 }, new object[] { "ER7-1", 1.0, 2.0, 0.67 } };
        foreach (object[] r in a) { bool n; k.SoTuyetDoi("HK-BANG " + r[0] + " (" + r[1] + "; " + r[2] + ")", BangCoHk.Tra((string)r[0], (double)r[1], (double)r[2], out n), (double)r[3], 1e-9); }
        k.SoTuyetDoi("HK-ER53 thẳng 1/2: 2,23·0,5²", BangCoHk.NhapThang(0.5, out g), 0.56, 1e-9);
        k.SoTuyetDoi("HK-ER53 thẳng 1/3: 5,607/9", BangCoHk.NhapThang(1.0 / 3, out g), 0.62, 1e-9);
        k.SoTuyetDoi("HK-ER53 thẳng 0,1: giữ ô 0,2, không dùng ô nghi lỗi in", BangCoHk.NhapThang(0.1, out g), 0.48, 1e-9);
        k.SoTuyetDoi("HK-ER53 nhánh đúng tỉ lệ 0,5", BangCoHk.NhapRe(0.5, 0.5, out g), 0.76, 1e-9);
        k.SoTuyetDoi("HK-ER53 nhánh to bằng ống: 5-3 lớn hơn, 0,42·(1/0,5)²", BangCoHk.NhapRe(0.5, 1, out g), 1.68, 1e-9);
        k.Chua("  có ghi", g, "lấy theo 5-3 vì lớn hơn");
        k.SoTuyetDoi("HK-ER53 nhánh góp cả dòng, to bằng ống", BangCoHk.NhapRe(1, 1, out g), 1.10, 1e-9);
        k.SoTuyetDoi("HK-ER53 nhánh bị hút theo: âm lấy 0", BangCoHk.NhapRe(0.2, 0.5, out g), 0, 1e-9);
        k.SoTuyetDoi("HK-ER54 đuôi én", BangCoHk.NhapDuoiEn(0.5, out g), 0.23, 1e-9);
        k.SoTuyetDoi("HK-SR513 nhánh chia", BangCoHk.ChiaRe(false, 0.5, 0.5, out g), 0.73, 1e-9);
        k.SoTuyetDoi("HK-SR51 nhánh chia", BangCoHk.ChiaRe(true, 0.5, 0.5, out g), 0.48, 1e-9);
        k.SoTuyetDoi("HK-SR55 trục đi thẳng 0,7", BangCoHk.ChiaThang(false, 0.7, 0.5, out g), 0.10, 1e-9);
        k.SoTuyetDoi("HK-SR51 trục đi thẳng 0,7: âm lấy 0", BangCoHk.ChiaThang(true, 0.7, 0.5, out g), 0, 1e-9);
        k.SoTuyetDoi("HK-ER41 đổi một cạnh 1:2", BangCoHk.DoiCo(1, 2, out g, true), 0.24, 1e-9);
        k.SoTuyetDoi("HK-CO co vuông cánh hướng", BangCoHk.CoVuong(2, 1, out g), 0.33, 1e-9);
        string loi;
        List<DongCotAp> pk = BangCoHk.PhuKienThem("cr9-6 x2; CR6-1 1 0,7;CR9-4 0,5 10 ; CR3-17 2", 1, 60000, out loi);
        k.Dung("HK-PKT đọc bốn mục, Z nhân Kr 1,09", loi == "" && pk.Count == 4 && pk[0].Co == 0.19 && pk[0].SoLuong == 2 && pk[1].Co == 0.58 && pk[2].Co == 0.93 && pk[3].Co == 4.56, loi);
        foreach (string s in new string[] { "CR9-7", "CR9-6 3", "CR9-4 0,5", "CR9-1 90", "CR6-1 1 abc", "CR9-6 x0" }) { pk = BangCoHk.PhuKienThem(s, 1, 1e6, out loi); k.Dung("HK-PKT chặn \"" + s + "\"", loi.Length > 0 && pk.Count == 0, loi); }
        // hai nhánh 4.000 m³/h đối đầu, 350x300 vào 450x450: áp động nhánh 0,602·(4000/3600/0,105)² = 67,41 Pa; tê 0,76, đuôi én 0,23 + 0,05·(0,5185 − 0,5)/0,5 = 0,23
        KqHk te = Cay(Kq(), 8000, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 0), N(10, 8, 1, 1), N(10, -6, 1, 1) }), en = Cay(Kq(), 8000, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 0), N(10, 8, 1, 1), N(10, -6, 1, 1) });
        foreach (KqHk x in new KqHk[] { te, en }) Ep(x, "450x450", "350x300", "350x300");
        Muc(en.Ts, "HK_CHAC", 1); CotApHk.Tinh(te); CotApHk.Tinh(en);
        k.SoTuyetDoi("HK-TE nhánh đối đầu theo áp động nhánh", Dong(te, "Nhánh rẽ").U, 0.76 * 67.41, 0.02);
        k.SoTuyetDoi("HK-TE đuôi én giảm H", te.HCan - en.HCan, 1.1 * 0.53 * 67.41, 0.02);
        KqHk t0 = Ham(2000), t1 = Ham(2000, "HK_PK", "CR9-6 x2"); CotApHk.Tinh(t0); CotApHk.Tinh(t1);
        k.SoTuyetDoi("HK-PKT hai van lửa: 1,1·2·0,19·Pv ống sát quạt", t1.HCan - t0.HCan, 1.1 * 2 * 0.19 * 0.602 * Math.Pow(2000 / 3600.0 / 0.08, 2), 1e-6);
        BangCoHk.CoCong(1, 10, 90, out g);
        k.Chua("HK-CO ngoài miền có ghi", g, "ngoài miền bảng, lấy mép");
    }

    static void MotQ(ThuKiem k, string ca, VungHk v, double g, double q, int be)
    {
        KqHk kq = TinhQ(Kq(), v);
        BuocTinh b = kq.So.Buoc.Find(delegate(BuocTinh x) { return x.CongThuc.StartsWith("G = ", StringComparison.Ordinal); });
        k.Dung("HK-Q " + ca, v.Q == q && kq.QQuat == q && v.SoBe == be, "Q = " + v.Q + ", bể " + v.SoBe);
        k.Chu("HK-Q " + ca + ", G", b == null ? "" : b.KetQua, SoVn.VietGon(g, 1));
    }
    static void LuuLuong(ThuKiem k)
    {
        MotQ(k, "134,42 m², γ 6", Vung(134.42, 1), 11821.4, 19328, 1);
        MotQ(k, "134,42 m², γ 5", Vung(134.42, 0), 11821.4, 23194, 1);
        MotQ(k, "100 m²", Vung(100, 0), 10732.8, 21058, 1);
        MotQ(k, "1.000 m²", Vung(1000, 0), 32198.3, 63173, 1);
        MotQ(k, "1.600 m²", Vung(1600, 0), 32198.3, 63173, 1);
        MotQ(k, "1.601 m² chia 2 bể", Vung(1601, 0), 28848.0, 113200, 2);
        VungHk s = Vung(134.42, 0); Muc(s.Ts, "HK_VSPK", 1);
        MotQ(k, "134,42 m² có sprinkler", s, 32198.3, 63173, 1);
        MotQ(k, "hành lang công cộng H 2,0 B 0,9", Vung(50, 4, "HK_VB", "0,9", "HK_VH", "2,0"), 9960.9, 16286, 1);
        MotQ(k, "hành lang nhà ở H 2,0 B 0,9", Vung(50, 3, "HK_VB", "0,9", "HK_VH", "2,0"), 7138.8, 11672, 1);
        VungHk h = Vung(50, 4, "HK_VB", "1,0", "HK_VH", "2,2"); Muc(h.Ts, "HK_VKD", 1);
        MotQ(k, "hành lang Kd 0,8", h, 9803.3, 16028, 1);
        MotQ(k, "hành lang H kẹp 2,5", Vung(50, 4, "HK_VB", "0,9", "HK_VH", "2,8"), 13920.7, 22760, 1);

        VungHk a = Vung(134.42, 1), b = Vung(100, 0, "HK_VN", "7");
        KqHk kq = TinhQ(Kq(), a, b);
        k.Dung("HK-Q cộng hai vùng, số miệng", kq.QTinh == 19328 + 21058 && a.SoMieng == 4 && b.SoMieng == 7, kq.QTinh + "; " + a.SoMieng + "; " + b.SoMieng);
        kq = Kq(); Muc(kq.Ts, "HK_GOP", 1); TinhQ(kq, a, b);
        k.Dung("HK-Q lớn nhất hai vùng", kq.QQuat == 21058, kq.QQuat + "");
        kq = TinhQ(Kq("HK_QRO", "537"), a);
        k.Dung("HK-Q cộng khí rò qua van đóng", kq.QQuat == 19865 && kq.QKhoi() == 19328 && TrinhBayHk.CauLuuLuong(kq).EndsWith("gồm 537 m³/h khí rò qua van đóng") && kq.So.Buoc.Exists(delegate(BuocTinh x) { return x.CongThuc == "Q = L của vùng + Qr"; }), TrinhBayHk.CauLuuLuong(kq));
        k.Dung("HK-Q bảng cột áp có câu khí rò dù không gõ đè Q", CauBang(1, "") && CauBang(0, "") && CauBang(0, "9000"));
        kq = TinhQ(Kq("HK_Q", "2000"), a);
        k.Dung("HK-Q gõ đè", kq.QQuat == 2000 && kq.QTinh == 19328, kq.QQuat + "");
        MucLa(k, "K3 gõ đè nhỏ hơn Q tính", kq, "Lưu lượng quạt", MucDat.CanhBao);
        k.Dung("HK-Q bước Pf có câu không nhân A/1.600", kq.So.Buoc.Exists(delegate(BuocTinh x) { return x.CanCu.Contains("Công thức đã kể diện tích trong Pf: không nhân thêm A/1.600. 1.600 m² là ngưỡng chia bể khói."); }));
        kq = TinhQ(Kq("HK_Q", "2000"));
        k.Dung("HK-Q không vùng, có Q gõ", kq.Loi.Count == 0 && kq.QQuat == 2000 && double.IsNaN(kq.QTinh) && kq.So.Kiem.Count == 0);
        kq = TinhQ(Kq());
        k.Dung("HK-Q không vùng, không Q", kq.Loi.Count == 1 && kq.Loi[0].StartsWith("Chưa có vùng hút khói", StringComparison.Ordinal));
        kq = TinhQ(Kq(), Vung(50, 4));
        k.Dung("HK-Q hành lang thiếu rộng cửa", kq.Loi.Count == 1 && kq.Loi[0].Contains("Rộng cánh cửa lớn nhất") && !kq.Loi[0].Contains("HK_"));

        MucLa(k, "K1 Y dưới 2 m", TinhQ(Kq(), Vung(100, 0, "HK_VY", "1,9")), "Mép dưới lớp khói", MucDat.KhongDat);
        kq = TinhQ(Kq(), Vung(100, 0, "HK_VY", "4,1"));
        MucLa(k, "K2 Y trên 4 m", kq, "Phạm vi công thức", MucDat.KhongDat);
        k.Dung("K2 vẫn ra Q, có ghi chú", kq.QQuat > 0 && Phep(kq, "Phạm vi công thức").GhiChu.Contains("H.3"));
        MucLa(k, "K2 có gõ Q", TinhQ(Kq("HK_Q", "50000"), Vung(100, 0, "HK_VY", "4,1")), "Phạm vi công thức", MucDat.CanhBao);
        MucLa(k, "K4 vùng trên 3.000 m²", TinhQ(Kq(), Vung(3001, 0)), "Diện tích vùng khói", MucDat.CanhBao);
        kq = TinhQ(Kq(), Vung(100, 0), Vung(50, 4, "HK_VB", "0,5"));
        MucLa(k, "K5 lẫn phòng và hành lang", kq, "Hành lang tách riêng", MucDat.CanhBao);
        MucLa(k, "K6 cửa hẹp hơn bảng", kq, "Rộng cánh cửa", MucDat.CanhBao);
        kq = TinhQ(Kq(), Vung(100, 0));
        k.Dung("HK-Q một phòng: không có K3, K5, K6, đều đạt", kq.So.Kiem.Count == 3 && kq.So.KetLuan() == MucDat.Dat, kq.So.Kiem.Count + "");
    }

    static void ChonCo(ThuKiem k)
    {
        double[][] o = { new double[] { 667, 12, 200, 200 }, new double[] { 2000, 12, 250, 200 }, new double[] { 3000, 12, 300, 250 }, new double[] { 6000, 12, 400, 350 }, new double[] { 9000, 12, 500, 450 },
            new double[] { 19328, 12, 900, 500 }, new double[] { 23194, 12, 1100, 500 }, new double[] { 63173, 12, 2950, 500 }, new double[] { 4639, 8, 450, 400 } };
        int r, c;
        foreach (double[] a in o) { CotApHk.ChonCo(a[0], a[1], 500, 0, 0, out r, out c); k.Dung("HK-CHONCO " + a[0] + ", V " + a[1], r == a[2] && c == a[3], Hk.VietCo(r, c)); }
        CotApHk.ChonCo(3000, 12, 500, 600, 250, out r, out c);
        k.Dung("HK-CHONCO không nhỏ hơn đoạn đổ vào", r == 600 && c == 500, Hk.VietCo(r, c));
        // ống hút khói dẹt: cao chung theo đoạn lớn nhất, 20.000 m³/h / 12 m/s = 0,463 m² ⇒ 1200x400 (350 thì 1350/350 > 3); các nấc trước giữ cao 400, chỉ hẹp lại, không dưới 2:1
        // Dãy 5 miệng, mỗi miệng 10.000 m³/h, cao 500: cứ hai miệng một nấc ⇒ 20.000, 20.000, 40.000, 40.000, 50.000 m³/h; 12 m/s ⇒ 950→1000 (2:1), 1900, 2350 rộng
        KqHk day = Cay(Kq("HK_CAO", "500"), 50000, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 1), N(20, 0, 1, 1), N(30, 0, 2, 1), N(40, 0, 3, 1), N(50, 0, 4, 1) });
        CotApHk.XetTuyen(day);
        k.Chu("HK-NAC hai miệng mới đổi một nấc, lấy lưu lượng lớn nhất trong nấc", string.Join(" ", day.Tuyen.Nut.GetRange(1, 5).ConvertAll(x => Hk.VietCo(x.Rong, x.Cao)).ToArray()), "2350x500 1900x500 1900x500 1000x500 1000x500");
        // Trục đứng 58.571 m³/h, 12 m/s: 1,356 m² ⇒ cao 1.150, rộng 1.200; ống ngang 5,5:1 ở cao 500 ⇒ máy nâng lên 600 ⇒ 2.300; ô đã gõ thì giữ 500
        Func<bool, string[], KqHk> truc = delegate(bool laTruc, string[] oGo) { KqHk q = Cay(Kq(oGo), 58571, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 1) }); q.Tuyen.Truc = laTruc; CotApHk.XetTuyen(q); return q; };
        KqHk tr = truc(true, new string[0]);
        k.Chu("HK-TRUC trục gần vuông, ống ngang nâng cao 600", Hk.VietCo(tr.Tuyen.Nut[0].Rong, tr.Tuyen.Nut[0].Cao) + " " + Hk.VietCo(tr.Tuyen.Nut[1].Rong, tr.Tuyen.Nut[1].Cao), "1200x1150 2300x600");
        k.Dung("  có câu nhắc soát chiều cao trần", tr.Tuyen.LuuY.Exists(s => s.Contains("nâng cao ống lên 600 mm")), string.Join("; ", tr.Tuyen.LuuY.ToArray()));
        // Xưởng, 126.346 m³/h, 12 m/s: 2,925 m² ⇒ 4200x700 vẫn 6:1; kho, xưởng được nâng tiếp tới 1.000 ⇒ 2.950 (2,95:1)
        VungHk xuong = new VungHk { Q = 126346 }; xuong.Ts = ThamSoHk.TaoVung("KHO THÀNH PHẨM", 2592);
        k.Dung("HK-KHO vùng thử đúng là kho, xưởng", Hk.So(xuong.Ts, "HK_VAM") == 600, Hk.Chu(xuong.Ts, "HK_VAM"));
        KqHk kho = Kq(); kho.Vung.Add(xuong); kho.QTinh = xuong.Q; kho = Cay(kho, 126346, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 1) }); kho.Tuyen.Mieng[0].Vung = 0; CotApHk.XetTuyen(kho);
        k.Dung("  tính được cỡ", kho.Loi.Count == 0, string.Join("; ", kho.Loi.ToArray()));
        k.Chu("HK-KHO kho, xưởng nâng cao ống quá 700", Hk.VietCo(kho.Tuyen.Nut[1].Rong, kho.Tuyen.Nut[1].Cao), "2950x1000");
        kho = Cay(Kq(), 126346, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 1) }); CotApHk.XetTuyen(kho);
        k.Chu("  nơi khác dừng ở 700", Hk.VietCo(kho.Tuyen.Nut[1].Rong, kho.Tuyen.Nut[1].Cao), "4200x700");
        tr = truc(false, new string[] { "HK_CAO", "500" });
        k.Chu("HK-TRUC quạt ở tường: ống xả theo ống vào; HK_CAO đã gõ thì không nâng", Hk.VietCo(tr.Tuyen.Nut[0].Rong, tr.Tuyen.Nut[0].Cao) + " " + Hk.VietCo(tr.Tuyen.Nut[1].Rong, tr.Tuyen.Nut[1].Cao) + " " + tr.Tuyen.LuuY.Count, "2750x500 2750x500 0");
        int cao = CotApHk.CaoDet(20000, 12, 500);
        List<string> nac = new List<string>();
        r = c = 0;
        foreach (double q in new double[] { 5000, 15000, 20000 }) { CotApHk.ChonDet(q, 12, cao, r, c, out r, out c); nac.Add(Hk.VietCo(r, c)); }
        k.Chu("HK-DET giữ cao, tăng rộng về phía quạt", string.Join(" ", nac.ToArray()), "800x400 900x400 1200x400");
        k.Dung("HK-DET không cao quá ô Cao ống lớn nhất, không thấp hơn 200", CotApHk.CaoDet(60000, 12, 300) == 300 && CotApHk.CaoDet(500, 12, 500) == 200);
    }

    static DongCotAp Moi(LoaiDong loai) { DongCotAp d = new DongCotAp(); d.Loai = loai; return d; }
    static void Mau(ThuKiem k)
    {
        List<DongCotAp> ds = new List<DongCotAp>();
        for (int i = 0; i < 2; i++) { DongCotAp d = Moi(i == 0 ? LoaiDong.Mieng : LoaiDong.Van); d.T = 30; ds.Add(d); }
        double[] l = { 27, 11, 3.5, 3.5, 3.5, 3.5, 3.5, 3.5, 3.5, 3.5, 4.1 };
        for (int i = 0; i < l.Length; i++) { DongCotAp d = Moi(LoaiDong.Ong); d.Rong = d.Cao = 600; d.Nham = 0.09; d.L = l[i]; d.Q = 31000 - 3100 * Math.Max(0, i - 1); ds.Add(d); }
        double at, t;
        CotApHk.Cong(ds, out at, out t);
        k.SoTuyetDoi("HK-MAU ống thẳng", t, 499.3036, 0.0001);
        k.SoTuyetDoi("HK-MAU an toàn 10 %", at, t / 11, 1e-9);
        DongCotAp p = Moi(LoaiDong.PhuKien); p.Co = 0.21; p.SoLuong = 2; p.Theo = 2; ds.Add(p);
        CotApHk.Cong(ds, out at, out t);
        k.SoTuyetDoi("HK-MAU thêm Co 0,21 × 2", t, 658.4336, 0.0001);
        p = Moi(LoaiDong.PhuKien); p.Co = 1.18; p.Theo = 2; ds.Add(p);
        CotApHk.Cong(ds, out at, out t);
        k.SoTuyetDoi("HK-MAU thêm Co 1,18", t, 1105.5129, 0.0001);
        DongCotAp o = Moi(LoaiDong.Ong); o.Rong = 400; o.Cao = 200; o.Nham = 0.09; o.Q = 2000; o.L = 0;
        CotApHk.Cong(new List<DongCotAp> { o }, out at, out t);
        k.Dung("HK-MAU ống dài 0: không tổn thất, vẫn có Pa/m", t == 0 && Math.Abs(o.PaM - 10.3437 / 5) <= 0.0001, o.PaM + "");
    }

    static void TangHam(ThuKiem k)
    {
        KqHk kq = Ham(2000);
        Tong(k, "HK-HAM", kq, 171.116, 193.984, 203.764);
        CotApHk.Tinh(kq);
        string[] ten = { "Miệng hút + OBD (nút 1)", "Van chặn lửa MFD", "Ống xả, đoạn 6-7", "Ống thẳng, đoạn 5-6", "Ống thẳng, đoạn 4-5", "Ống thẳng, đoạn 3-4", "Ống thẳng, đoạn 2-3", "Ống thẳng, đoạn 1-2",
            "Khí rẽ vào đầu ống (nút 1)", "Co cong 90° (nút 2 và 3)", "Hợp lưu tại miệng hút (nút 4)", "Hợp lưu tại miệng hút (nút 5)", "Côn vào quạt (nút 6)", "Côn ra quạt (nút 6)", "Co vát 90° đứng trên ống xả", "Xả ra trời (nút 7)" };
        double[] pa = { 30, 30, 10.344, 5.089, 4.919, 0.453, 0.754, 0.394, 3.548, 2.323, 6.839, 11.903, 4.645, 13.935, 31.064, 29.032 };
        if (!k.Dung("HK-HAM đủ 16 dòng", kq.Dong.Count == 16, kq.Dong.Count + "")) return;
        for (int i = 0; i < 16; i++)
            k.Dung("HK-HAM dòng " + (i + 1) + " " + ten[i], kq.Dong[i].Ten == ten[i] && Math.Abs(kq.Dong[i].U - pa[i]) <= 0.0006, kq.Dong[i].Ten + " = " + kq.Dong[i].U);
        k.SoTuyetDoi("HK-HAM H cần", kq.HCan, 203.76403959, 1e-6);
        k.SoTuyetDoi("HK-HAM an toàn", kq.AnToan, 18.524, 0.0006);
        k.SoTuyetDoi("HK-HAM ống xả dài nhất", kq.XaMax, 25.318, 0.0006);
        k.SoTuyetDoi("HK-HAM công suất", kq.Kw, 0.277778, 1e-6);
        k.Dung("HK-HAM 5 số tạm, đạt", kq.SoTam() == 5 && kq.So.KetLuan() == MucDat.Dat && kq.HChon == 250, kq.SoTam() + "");
        k.Dung("HK-HAM hai co gộp một dòng", kq.Dong[9].SoLuong == 2 && kq.Dong[9].Co == 0.36);
        k.Dung("HK-HAM côn không còn tạm", !kq.Dong[12].Tam && kq.Dong[14].Tam && kq.Dong[15].GhiChu == "TẠM TÍNH, chưa kể louver" && kq.Dong[2].GhiChu == "TẠM 5 m, chờ số thật");
        string so = "";
        foreach (NutHk n in kq.Tuyen.Nut) so += n.So + (n.BatLoi ? "x " : " ");
        k.Chu("HK-HAM số nút", so + kq.Tuyen.SoXa, "6x 5x 4x 3x 2x 1x 7");
        KqHk kc = Ham(2000); foreach (NutHk n in kc.Tuyen.Nut) n.CoTay = false; Dat(kc.Ts, "HK_CO", ""); CotApHk.Tinh(kc);
        BuocTinh bc = kc.So.Buoc.Find(delegate(BuocTinh b) { return b.Ten.StartsWith("Cỡ ống, đoạn", StringComparison.Ordinal); });
        k.Dung("HK13 bước Cỡ ống nêu đủ luật: lưu lượng của nấc, rộng không nhỏ hơn 2 lần cao", bc != null && bc.CongThuc.Contains("Q nấc") && bc.CongThuc.Contains("2·cao") && bc.KyHieu.Contains("chung một cỡ") && bc.ThaySo.Contains("; 2·"), bc == null ? "null" : bc.ThaySo + " | " + bc.KetQua);
        k.Dung("HK-HAM có đủ bước tính, không lộ mã ô", kq.So.Buoc.Count >= 10 && kq.So.Buoc.TrueForAll(delegate(BuocTinh b) { return !(b.Ten + b.CongThuc + b.KyHieu + b.ThaySo + b.CanCu).Contains("HK_"); }));
    }

    static void CayMau(ThuKiem k)
    {
        KqHk kq = Te(); CotApHk.Tinh(kq);
        k.Dung("HK-DET cả tuyến một cao, rộng từ 2 tới 3 lần cao", kq.Tuyen.Nut.TrueForAll(n => n.Cao == kq.Tuyen.Nut[1].Cao && n.Rong >= 2 * n.Cao && n.Rong <= 3 * n.Cao), string.Join(" ", kq.Tuyen.Nut.ConvertAll(n => Hk.VietCo(n.Rong, n.Cao)).ToArray()));
        kq = TeEp();
        Tong(k, "HK-TE", kq, 534.209, 463.271, 617.289);
        CotApHk.Tinh(kq);
        k.Dung("HK-TE miệng thắng, gợi ý 650 Pa", kq.Tuyen.Nut[4].So == 1 && kq.HChon == 650, kq.HChon + "");
        k.SoTuyetDoi("HK-TE xả dài nhất", kq.XaMax, 16.925, 0.0006);
        k.Dung("HK-TE đổi cỡ, hợp lưu, nhánh rẽ", Co(kq, "Đổi cỡ 300x250 → 400x350 (nút 2)") == 0.20 && Co(kq, "Hợp lưu tại miệng hút (nút 2)") == 0.53 && Co(kq, "Nhánh rẽ nhập ống chính (nút 3)") == 0.94 && Dong(kq, "Co cong") == null);
        k.Dung("HK-TE nút ngoài tuyến đánh số tiếp", kq.Tuyen.SoXa == 5 && kq.Tuyen.Nut[2].So == 6 && !kq.Tuyen.Nut[2].BatLoi);
        MucLa(k, "K13 chưa chọn quạt", kq, "Cột áp quạt", MucDat.ThongTin);

        kq = Cay(Kq(), 8000, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 0), N(10, 8, 1, 1), N(10, -6, 1, 1) });
        Ep(kq, "450x450", "350x300", "350x300");
        Tong(k, "HK-DOIDAU", kq, 481.794, 473.854);
        CotApHk.Tinh(kq);
        k.Dung("HK-DOIDAU nhánh rẽ 0,76, không co", Co(kq, "Nhánh rẽ") == 0.76 && Dong(kq, "Co cong") == null);

        kq = Cay(Kq(), 8000, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 1), N(10, 8, 1, 1) });
        Ep(kq, "450x450", "350x300");
        Tong(k, "HK-CO2", kq, 345.602, 498.848);
        CotApHk.Tinh(kq);
        int co = kq.Dong.IndexOf(Dong(kq, "Co cong 90° (nút 2)"));
        k.Dung("HK-CO2 co, đổi cỡ, hợp lưu đúng thứ tự", co > 0 && kq.Dong[co].Co == 0.22 && kq.Dong[co + 1].Ten.StartsWith("Đổi cỡ") && kq.Dong[co + 1].Co == 0.20 && kq.Dong[co + 2].Ten.StartsWith("Hợp lưu") && kq.Dong[co + 2].Co == 0.53);

        kq = Ep(Te(), "400x400", "300x250", "400x350", "300x250");
        Muc(kq.Ts, "HK_GOP", 1);
        kq.Vung.Add(Vung(100, 0)); kq.Vung.Add(Vung(100, 0));
        kq.Vung[0].Q = 3000; kq.Vung[1].Q = 6000; kq.QTinh = kq.QQuat = 6000;
        kq.Tuyen.Mieng[0].Vung = 0; kq.Tuyen.Mieng[1].Vung = kq.Tuyen.Mieng[2].Vung = 1;
        Tong(k, "HK-LONNHAT", kq, 287.438, 447.045, 601.063);
        CotApHk.Tinh(kq);
        k.Dung("HK-LONNHAT ống về quạt 400x400, nhánh rẽ 0,99", kq.Tuyen.Nut[1].Rong == 400 && kq.Tuyen.Nut[1].Cao == 400 && Co(kq, "Nhánh rẽ") == 0.99);
        kq.Tuyen.Mieng[0].Vung = 1; kq.Loi.Clear();
        CotApHk.Tinh(kq);
        k.Dung("HK-LONNHAT vùng chưa có miệng", kq.Loi.Count == 1 && kq.Loi[0].Contains("chưa có miệng hút"));
    }

    /// Khí rò đi vào ống như khí hút: ống về quạt phải mang đủ Q quạt ở cả ba cách tính, và bảng cột áp phải nói tới phần rò.
    static bool CauBang(int gop, string goDe)
    {
        KqHk kq = Te();
        Dat(kq.Ts, "HK_QRO", "537", "HK_Q", goDe); Muc(kq.Ts, "HK_GOP", gop);
        TinhQ(kq, Vung(134.42, 1), Vung(100, 0));
        kq.Tuyen.Mieng[0].Vung = 0; kq.Tuyen.Mieng[1].Vung = kq.Tuyen.Mieng[2].Vung = 1;
        CotApHk.Tinh(kq);
        BangKq b = TrinhBayHk.Bang(kq, false).Find(delegate(BangKq x) { return x.Hang.Exists(delegate(string[] h) { return h[1] == "Tổng tổn thất"; }); });
        return kq.Loi.Count == 0 && kq.QTinh == kq.QKhoi() + 537 && Math.Abs(kq.Tuyen.Nut[0].Q - kq.QQuat) < 1e-6 && b.Hang.Exists(delegate(string[] h) { return h[1] == "Lưu lượng quạt" && h[2].Contains("537 m³/h khí rò"); });
    }

    static void TinhChat(ThuKiem k)
    {
        KqHk a = Cay(Kq(), 9000, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 0), N(20, 0, 1, 1), N(10, 5, 1, 1), N(10, -7, 1, 1), N(20, 9, 2, 1) });
        KqHk b = Cay(Kq(), 9000, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 0), N(10, -7, 1, 1), N(10, 5, 1, 1), N(20, 0, 1, 1), N(20, 9, 4, 1) });
        CotApHk.Tinh(a); CotApHk.Tinh(b);
        k.SoTuyetDoi("HK-TC đổi thứ tự nút con, tổng không đổi", b.Tong, a.Tong, 1e-9);

        double truoc = 0; bool tang = true;
        foreach (double q in new double[] { 1000, 1500, 2000, 3000, 6000 }) { KqHk h = Ham(q); CotApHk.Tinh(h); tang &= h.HCan > truoc; truoc = h.HCan; }
        k.Dung("HK-TC cỡ cố định, Q tăng thì H tăng", tang);

        // hai nhánh đối xứng, kể cả chữ Y 30°: tổng bằng nhau, chọn miệng ở nút đứng trước
        foreach (double x in new double[] { 10, 10 + 5 * Math.Sqrt(3) })
        {
            KqHk c = Cay(Kq(), 6000, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 0), N(x, 5, 1, 1), N(x, -5, 1, 1) });
            KqHk d = Cay(Kq(), 6000, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 0), N(x, -5, 1, 1), N(x, 5, 1, 1) });
            CotApHk.Tinh(c); CotApHk.Tinh(d);
            k.Dung("HK-TC đối xứng chọn ổn định, x = " + SoVn.Viet(x, 1), c.Tuyen.Nut[2].So == 1 && d.Tuyen.Nut[2].So == 1 && Math.Abs(c.Tong - d.Tong) <= 1e-9, c.Tong + "; " + d.Tong);
        }
        KqHk g = Cay(Kq(), 3000, new double[][] { N(0, 0, -1, 1) });
        CotApHk.Tinh(g);
        k.Dung("HK-TC miệng gắn ngay quạt: chỉ có ống xả", g.Loi.Count == 0 && Dong(g, "Khí rẽ") == null && Dong(g, "Ống thẳng") == null && Dong(g, "Ống xả, đoạn 1-2") != null);
    }

    static void KiemVaLoi(ThuKiem k)
    {
        KqHk kq = Ham(2000, "HK_H", "200"); CotApHk.Tinh(kq);
        MucLa(k, "K13 H chọn thiếu", kq, "Cột áp quạt", MucDat.KhongDat);
        k.Dung("K13 thiếu cột áp: ống xả dài nhất không âm", kq.XaMax >= 0);
        kq = Ham(4000, "HK_VM", "4", "HK_CO", "900x200", "HK_V", "5"); CotApHk.Tinh(kq);
        MucLa(k, "K8 V ống", kq, "Vận tốc trong ống", MucDat.CanhBao);
        MucLa(k, "K9 V miệng", kq, "Vận tốc qua miệng", MucDat.CanhBao);
        MucLa(k, "K10 ống dẹt", kq, "Tỉ lệ cạnh ống", MucDat.CanhBao);

        kq = Ham(2000);
        kq.Vung.Add(Vung(3001, 0)); kq.Vung[0].Q = kq.QTinh = 2000;
        foreach (MiengHk m in kq.Tuyen.Mieng) m.Vung = 0;
        CotApHk.Tinh(kq);
        MucLa(k, "K7 một miệng trên 1.000 m²", kq, "Diện tích một miệng", MucDat.CanhBao);
        k.SoTuyetDoi("HK-HAM có vùng, cùng Q", kq.HCan, 203.764, 0.0006);

        kq = Te();
        kq.Tuyen.Nut[3].CoTay = true; kq.Tuyen.Nut[3].Rong = kq.Tuyen.Nut[3].Cao = 200;
        CotApHk.Tinh(kq);
        k.Dung("K11 cỡ sửa tay được giữ, có ghi", kq.Tuyen.Nut[3].Rong == 200 && kq.Dong.Exists(delegate(DongCotAp d) { return d.GhiChu == "Theo CT 19, cỡ sửa tay"; }));
        MucLa(k, "K11 cỡ nhỏ lại về phía quạt", kq, "Cỡ ống về phía quạt", MucDat.CanhBao);
        kq = Te(); Dat(kq.Ts, "HK_CO", "800x200");
        kq.Tuyen.Nut[1].CoTay = true; kq.Tuyen.Nut[1].Rong = 800; kq.Tuyen.Nut[1].Cao = 400;
        CotApHk.Tinh(kq);
        k.Dung("HK-CO ống xả theo cỡ sửa tay của ống vào quạt", kq.Tuyen.Nut[0].Rong == 800 && kq.Tuyen.Nut[0].Cao == 400 && kq.Tuyen.Nut[2].Cao == 200, kq.Tuyen.Nut[0].Rong + "x" + kq.Tuyen.Nut[0].Cao);

        kq = Cay(Kq(), 4000, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 1), N(-10, 0, 0, 1) }); CotApHk.Tinh(kq);
        MucLa(k, "K12 hai ống vào quạt", kq, "Ống vào quạt", MucDat.CanhBao);
        kq = Cay(Kq(), 4000, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 0) }); CotApHk.Tinh(kq);
        k.Dung("HK-LOI tuyến không miệng: ghi lỗi, không ném", kq.Loi.Count == 1 && kq.Dong == null);

        kq = Ham(2000, "HK_R", "0", "HK_NVAN", "0", "HK_NCX", "0", "HK_DPL", "50"); CotApHk.Tinh(kq);
        KqHk xa = Ham(2000, "HK_NCX", "2", "HK_RX", "1"); CotApHk.Tinh(xa);
        DongCotAp coXa = Dong(xa, "Co cong 90° đứng trên ống xả");
        k.Dung("HK-RX co cong ở phần ngoài mặt bằng", coXa != null && coXa.SoLuong == 2 && coXa.Co == 0.18 && Dong(xa, "Co vát 90° đứng") == null, coXa == null ? "không có dòng" : coXa.Co + "; " + coXa.GhiChu);
        k.Dung("HK-DONG bỏ dòng 0 cái, co vát khi r/W = 0, louver cuối", Dong(kq, "Van chặn lửa") == null && Dong(kq, "Co vát 90° đứng") == null && Dong(kq, "Co vát 90° (nút 2 và 3)") != null
            && kq.Dong[kq.Dong.Count - 1].Ten == "Louver, tiêu âm" && kq.Dong[kq.Dong.Count - 1].U == 50);
    }

    // gõ lại đúng số ống xả dài nhất đã in thì vẫn đủ cột áp, dài thêm 0,2 m thì thiếu
    static void GoLaiXa(ThuKiem k, string ca, Func<KqHk> tao, string h)
    {
        KqHk kq = tao(); Dat(kq.Ts, "HK_H", h); CotApHk.Tinh(kq);
        string dai = kq.So.Buoc.Find(delegate(BuocTinh b) { return b.Ten.StartsWith("Ống xả dài nhất", StringComparison.Ordinal); }).KetQua;
        kq = tao(); Dat(kq.Ts, "HK_H", h, "HK_LX", dai); CotApHk.Tinh(kq);
        MucLa(k, ca + ": gõ lại " + dai + " m vẫn đạt, H cần " + SoVn.Viet(kq.HCan, 3), kq, "Cột áp quạt", MucDat.Dat);
        kq = tao(); Dat(kq.Ts, "HK_H", h, "HK_LX", SoVn.Viet(SoVn.DocSoNhap(dai) + 0.2, 1)); CotApHk.Tinh(kq);
        MucLa(k, ca + ": dài thêm 0,2 m thì thiếu", kq, "Cột áp quạt", MucDat.KhongDat);
    }
    // vùng 0 ở xa, 3.000 m³/h, thắng lúc đầu; vùng 1 sát quạt, 6.000 m³/h: ống xả dài thêm thì vượt lên
    static KqHk HaiKichBan()
    {
        KqHk kq = Cay(Kq(), 6000, new double[][] { N(0, 0, -1, 0), N(10, 0, 0, 0), N(12, 0, 1, 1), N(10, 60, 1, 1) });
        Muc(kq.Ts, "HK_GOP", 1);
        kq.Vung.Add(Vung(100, 0)); kq.Vung.Add(Vung(100, 0));
        kq.Vung[0].Q = 3000; kq.Vung[1].Q = 6000; kq.QTinh = 6000;
        kq.Tuyen.Mieng[0].Vung = 1; kq.Tuyen.Mieng[1].Vung = 0;
        return Ep(kq, "400x400", "400x350", "300x250");
    }
    static void XaDaiNhat(ThuKiem k)
    {
        KqHk kq = HaiKichBan(); CotApHk.Tinh(kq);
        k.Dung("HK-XA hai kịch bản: vùng xa thắng lúc đầu", kq.Dong.Find(delegate(DongCotAp d) { return d.Loai == LoaiDong.Ong; }).Q == 3000, kq.HCan + "");
        GoLaiXa(k, "HK-XA lớn nhất hai vùng", HaiKichBan, SoVn.Viet(Math.Ceiling(kq.HCan / 50) * 50 + 300, 0));
        foreach (string h in new string[] { "650", "700", "710", "900" }) GoLaiXa(k, "HK-XA cây tê, H " + h, Te, h);
    }

    static List<double[]> Diem(params double[] xy) { List<double[]> d = new List<double[]>(); for (int i = 0; i < xy.Length; i += 2) d.Add(new double[] { xy[i], xy[i + 1] }); return d; }
    static void HanhLang(ThuKiem k, string ca, double a, List<double[]> bien, List<double[]> lo, int soMieng, string giaTri, string dieuKien, MucDat mieng, MucDat doan)
    {
        VungHk v = Vung(a, 4); v.Bien = bien; if (lo != null) v.Lo.Add(lo);
        double[][] nut = new double[soMieng + 1][];
        for (int i = 0; i <= soMieng; i++) nut[i] = N(5 * i, 0, i - 1, i == 0 ? 0 : 1);
        KqHk kq = Cay(Kq("HK_H", "9000"), 2000, nut);
        kq.Vung.Add(v); v.Q = kq.QTinh = 2000;
        foreach (MiengHk m in kq.Tuyen.Mieng) m.Vung = 0;
        CotApHk.Tinh(kq);
        MucLa(k, "K7 " + ca + ": chiều dài một miệng", kq, "Chiều dài hành lang một miệng hút", mieng);
        MucLa(k, "K7 " + ca + ": đoạn 60 m", kq, "Chiều dài đoạn hành lang", doan);
        PhepKiem p = Phep(kq, "Chiều dài hành lang một miệng hút");
        k.Dung("K7 " + ca + ": số in, căn cứ, không còn D.7", p != null && p.GiaTri == giaTri && p.DieuKien.Contains(dieuKien) && p.CanCu.EndsWith("D.6", StringComparison.Ordinal) && Phep(kq, "Diện tích một miệng") == null, p == null ? "" : p.GiaTri + " / " + p.DieuKien);
    }
    static void KiemHanhLang(ThuKiem k)
    {
        List<double[]> t100 = Diem(0, 0, 100, 0, 100, 1.5, 0, 1.5);
        HanhLang(k, "thẳng 100 m, 1 miệng", 150, t100, null, 1, "100 m", "45 m", MucDat.CanhBao, MucDat.CanhBao);
        HanhLang(k, "thẳng 100 m, 3 miệng", 150, t100, null, 3, "33,3 m", "45 m", MucDat.Dat, MucDat.CanhBao);
        HanhLang(k, "thẳng 40 m, tường có đỉnh thừa và hốc cửa 0,2 m", 60.2, Diem(0, 0, 20, 0, 20, -0.2, 21, -0.2, 21, 0, 40, 0, 40, 1.5, 13, 1.5, 0, 1.5), null, 1, "40,2 m", "45 m", MucDat.Dat, MucDat.Dat);
        List<double[]> l48 = Diem(0, 0, 30, 0, 30, 2, 2, 2, 2, 20, 0, 20);
        HanhLang(k, "chữ L 48 m, 1 miệng", 96, l48, null, 1, "48 m", "30 m", MucDat.CanhBao, MucDat.Dat);
        HanhLang(k, "chữ L 48 m, 2 miệng", 96, l48, null, 2, "24 m", "30 m", MucDat.Dat, MucDat.Dat);
        HanhLang(k, "vòng kín 56 m, 2 miệng", 112, Diem(0, 0, 20, 0, 20, 12, 0, 12), Diem(2, 2, 18, 2, 18, 10, 2, 10), 2, "28 m", "20 m", MucDat.CanhBao, MucDat.Dat);
    }

    static void LamTron(ThuKiem k)
    {
        foreach (double[] a in new double[][] { new double[] { 1.025, 1.03 }, new double[] { 0.285, 0.29 }, new double[] { 1.005, 1.01 }, new double[] { 0.2849, 0.28 }, new double[] { -0.285, -0.29 } })
            k.Dung("HK-TRON " + a[0], Hk.Tron2(a[0]) == a[1], Hk.Tron2(a[0]) + "");
        KqHk mot = Ham(2000, "HK_NCX", "1"), nua = Ham(2000, "HK_NCX", "0,5"); CotApHk.Tinh(mot); CotApHk.Tinh(nua);
        k.Dung("HK-TRON gõ 0,5 co thì tính 1 co", nua.HCan == mot.HCan && Dong(nua, "Co vát 90° đứng") != null, nua.HCan + " / " + mot.HCan);
    }

    static void DocCo(ThuKiem k)
    {
        object[][] o = { new object[] { "1.200x500", 1200, 500 }, new object[] { "1,200x500 EI30", 1200, 500 }, new object[] { "500x1.000", 500, 1000 }, new object[] { "400x200 EI45", 400, 200 },
            new object[] { "EI 30 600x300", 600, 300 }, new object[] { "EI30,600x300", 600, 300 }, new object[] { "2 600x300", 600, 300 } };
        foreach (object[] a in o) { int r, c; k.Dung("HK-DOCCO " + a[0], Hk.DocCo((string)a[0], out r, out c) && r == (int)a[1] && c == (int)a[2], Hk.VietCo(r, c)); }
    }
}
