// Chuong trinh thu rieng cua review C3 (khong thuoc repo). Bien dich cung file thuan 05_NEN_TANG_TINH\cad + 10_THUY_LUC\cad.
using System;
using System.Collections.Generic;
using System.Globalization;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class ThuRv
{
    static string F(double x) { return double.IsNaN(x) ? "NaN" : x.ToString("R", CultureInfo.InvariantCulture); }

    public static int Main()
    {
        Bang7336.Nap(null);
        double g56 = Bang7336.DoiK(5.6, "gpm"), l80 = Bang7336.DoiK(80, "lpm_bar");
        Console.WriteLine("REF G(5.6)=" + F(g56) + " L(80)=" + F(l80) + " ratio gpm/lpm=" + F(Bang7336.DoiK(1, "gpm") / Bang7336.DoiK(1, "lpm_bar")));

        // ---- 1. Phan tich chuoi nhan ----
        string[] nhan = { "K80", "K 8.0", "K8.0 gpm", "K 8", "K80/K115", "K-80", "K=80 LPM", "K=80 lpm", "K 5.6 gpm", "K5,6", "K=5,6",
            "68°C", "K80 68°C", "DN25", "K 80", "K 115", "K11.2", "K 1.4", "K-68°C", "K80 K80", "K=80 l/(min.bar0.5)", "K = 5,6 (ĐẦU PHUN)",
            "K5.6 SPRINKLER", "UPRIGHT K80", "K10", "K 5.600", "K 11.200" };
        foreach (string s in nhan) Console.WriteLine("NHAN [" + s + "] => " + F(KGhiChu.DocNhan(s)) + "  chung=" + KGhiChu.DocChung(s).Count);

        // ---- 2. O sua K (DocNhap) ----
        string[] nhap = { "K80", "80", "80lpm", "80 l/(min·bar^0,5)", "80 L/(min.bar^0.5)", "80 lít/phút", "80 l/p", "5,6gpm", "5,6 gpm/psi^0,5", "K0,42" };
        foreach (string s in nhap) Console.WriteLine("NHAP gpm [" + s + "] => " + F(KGhiChu.DocNhap(s, "gpm")) + "   (DocNhan cung chu => " + F(KGhiChu.DocNhan(s)) + ")");

        // ---- 3. Di qua o K (EditOnEnter): mo phong NapK (hien) + SuaK (so sanh) cua TrangThuyLuc ----
        DuLieuQuet dq0 = new DuLieuQuet();
        List<ThamSo> ds = ThamSoTl.TaoMacDinh(dq0);
        string dvMa = ThamSoTl.DvKMa(ds);
        double mot = Bang7336.DoiK(1, dvMa);
        double kXd = double.Parse(SoVn.Inv(g56, 6), NumberStyles.Float, CultureInfo.InvariantCulture); // XData "k" do GHIK / GAN ghi (6 so le), quet doc lai
        double[] kk = { KGhiChu.DocNhan("K80"), KGhiChu.DocTen("SPRINKLER K115"), kXd, KGhiChu.DocNhan("K 5.6 gpm") };
        string[] ten = { "nhan K80 (chu)", "ten block SPRINKLER K115", "XData k=" + SoVn.Inv(g56, 6), "nhan K 5.6 gpm" };
        Console.WriteLine("TL_K_DV mac dinh = " + dvMa);
        for (int i = 0; i < kk.Length; i++)
        {
            string chuK = SoVn.VietGon(kk[i] / mot, 4);                   // NapK: o K hien
            double k = KGhiChu.DocNhap(chuK, dvMa);                       // SuaK: doc lai o khi roi o (khong go gi)
            bool giong = Math.Abs(kk[i] - k) <= 1e-9 * Math.Max(1, k);    // SuaK: dieu kien "di qua o / go lai dung K cu"
            Console.WriteLine("DIQUA " + ten[i] + ": K=" + F(kk[i]) + " o hien \"" + chuK + "\" doc lai " + F(k) + " giong=" + giong + (giong ? "" : "  => PhienThuyLuc.SuaK duoc goi"));
        }

        // ---- 3b. Hau qua SuaK khi di qua o: dau "chu" (doan) thanh "nhap", KNhap, bo ket qua ----
        DuLieuQuet dq = Dq("rv.dwg");
        foreach (DauTho d in dq.Dau) { d.K = KGhiChu.DocNhan("K80"); d.NguonK = "chu"; }
        PhienThuyLuc.DatMoi(dq);
        PhienThuyLuc.TangNhap.Clear();
        foreach (TangQuet t in PhienThuyLuc.DuLieu.Tang) { TangQuet c = new TangQuet(); c.Chi = t.Chi; c.Ten = t.Ten; c.GocX = t.GocX; c.GocY = t.GocY; c.CaoSan = t.CaoSan; c.CaoOng = t.CaoOng; c.Khung = (double[])t.Khung.Clone(); PhienThuyLuc.TangNhap.Add(c); }
        ThamSo tn = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_NHOM"); tn.GiaTri = "1"; tn.Nguon = NguonSo.Nhap; ThamSoTl.CapNhatTraBang(PhienThuyLuc.DsThamSo);
        KetQuaMang kq1 = PhienThuyLuc.Tinh();
        Console.WriteLine("SESS tinh loi=" + kq1.Loi.Count + " PB=" + F(kq1.PB));
        List<string> h = new List<string>(); foreach (DauTho d in PhienThuyLuc.DuLieu.Dau) h.Add(d.Handle);
        DauTho d0 = PhienThuyLuc.DuLieu.Dau[0];
        string o = SoVn.VietGon(d0.K / Bang7336.DoiK(1, ThamSoTl.DvKMa(PhienThuyLuc.DsThamSo)), 4);
        double kDoc = KGhiChu.DocNhap(o, ThamSoTl.DvKMa(PhienThuyLuc.DsThamSo));
        bool gi = true; foreach (DauTho d in PhienThuyLuc.DuLieu.Dau) if (!(Math.Abs(d.K - kDoc) <= 1e-9 * Math.Max(1, kDoc))) gi = false;
        if (!gi) PhienThuyLuc.SuaK(h, kDoc);
        Console.WriteLine("SESS sau di qua o: giong=" + gi + " nguon[0]=" + PhienThuyLuc.DuLieu.Dau[0].NguonK + " KNhap=" + PhienThuyLuc.KNhap.Count +
            " KetQua=" + (PhienThuyLuc.KetQua == null ? "null" : "con") + " dong=" + PhienThuyLuc.DemNguonK(PhienThuyLuc.DuLieu));

        // ---- 4. Ghep nhan - dau theo diem chen chu (nhan can phai dat ben trai dau A) ----
        DuLieuQuet g = new DuLieuQuet();
        DauTho a = new DauTho(); a.Handle = "A"; a.X = 0; a.Y = 0; g.Dau.Add(a);
        DauTho b = new DauTho(); b.Handle = "B"; b.X = -2.4; b.Y = 0; g.Dau.Add(b);
        ChuTho ch = new ChuTho(); ch.Tang = 0; ch.X = -1.8; ch.Y = 0.1; ch.Chu = "K115 68°C"; ch.Loai = "k"; g.Chu.Add(ch); // DBText.Position = dau trai chu
        KGhiChu.Gan(g);
        Console.WriteLine("GHEP A: " + a.NguonK + " " + F(a.K) + " | B: " + b.NguonK + " " + F(b.K));
        return 0;
    }

    // nhu Thu10_Phien.Dq: 2 tang, tang 2 hai nhanh x 3 dau
    static DuLieuQuet Dq(string banVe)
    {
        DuLieuQuet dq = new DuLieuQuet(); dq.BanVe = banVe;
        for (int i = 0; i < 2; i++)
        {
            TangQuet t = new TangQuet(); t.Chi = i; t.Ten = (i + 1).ToString(); t.CaoSan = 3.6 * i; t.CaoOng = 0; t.GocX = 0; t.GocY = 100 * i;
            t.Khung = new double[] { -10, 100 * i - 10, 20, 100 * i + 50 }; dq.Tang.Add(t);
        }
        int hh = 0;
        Func<int, double, double, double, double, int, DoanTho> ong = delegate(int tg, double x1, double y1, double x2, double y2, int dn)
        {
            DoanTho d = new DoanTho(); d.Khoa = "O" + (++hh) + "#0"; d.Tang = tg; d.X1 = x1; d.Y1 = y1; d.X2 = x2; d.Y2 = y2; d.Dn = dn; d.NguonDn = "xdata"; dq.Doan.Add(d); return d;
        };
        ong(0, -5, 0, 0, 0, 50);
        ong(1, 0, 0, 0, 2.7, 50); ong(1, 0, 0, 9, 0, 50); ong(1, 0, 2.7, 9, 2.7, 25);
        foreach (double y in new double[] { 0, 2.7 })
            foreach (double x in new double[] { 3, 6, 9 }) { DauTho d = new DauTho(); d.Handle = "D" + (++hh); d.Tang = 1; d.X = x; d.Y = y; dq.Dau.Add(d); }
        for (int t = 0; t < 2; t++) { OngDungTho od = new OngDungTho(); od.Handle = "OD" + t; od.Ten = "OD1"; od.Tang = t; od.Dn = 50; dq.OngDung.Add(od); }
        dq.Nguon = new double[] { -5, 0, 0 };
        return dq;
    }
}
