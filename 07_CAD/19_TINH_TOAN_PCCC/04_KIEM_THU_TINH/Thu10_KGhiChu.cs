// Thu10_KGhiChu.cs — K đầu phun đọc từ CHỮ (KGhiChu, 9.3 #9): nhãn sát đầu, tên block, ghi chú chung, ô sửa K; thứ tự nguồn khi gán sau quét.
// Đáp số = Bang7336.DoiK theo đơn vị đoán (quy tắc 10_THUY_LUC.md "Quy ước bản vẽ"), không viết cứng trị số quy chuẩn.
using System;
using System.Collections.Generic;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class Thu10_KGhiChu
{
    const double TOL = 1e-12;

    public static void Chay(ThuKiem k)
    {
        Bang7336.Nap(null);
        Doc(k);
        OSua(k);
        Gan(k);
        GanMepChu(k);
        GanNhanVaGhiChu(k);
        GanNhieuChung(k);
        KhungDonVi(k);
        CanhBaoO(k);
    }

    // Ô gõ tay trái với bảng, ô còn thiếu, ô số nguyên: câu báo nêu đúng số, đúng ô
    static void CanhBaoO(ThuKiem k)
    {
        List<ThamSo> ds = ThamSoTl.TaoMacDinh(null);
        Action<string, string> dat = delegate(string ma, string gt) { ThamSo t = ThamSoTl.Tim(ds, ma); t.GiaTri = gt; t.Nguon = NguonSo.Nhap; };
        Func<string> doc = delegate
        {
            List<string> loi = new List<string>();
            DauVaoMang dv = ThamSoTl.DocVao(ds, null, new List<DoanVeBom>(), new Dictionary<int, HangB2>(), loi);
            return string.Join(" | ", dv.CanhBaoVao.ToArray()) + " || " + string.Join(" | ", loi.ToArray());
        };
        dat("TL_NHOM", "4.1");
        k.Dung("CB i, Q, S, t tra bảng ⇒ không báo thấp hơn", doc().IndexOf("thấp hơn trị số") < 0, doc());
        ThongSoBang ts = Bang7336.TraNhom("4.1", double.NaN, double.NaN);
        string[] ma4 = { "TL_I", "TL_QMIN", "TL_SMIN", "TL_T" }; double[] x4 = { ts.I, ts.Q, ts.S, ts.TPhut };
        for (int i = 0; i < 4; i++)
        {
            ThamSo t = ThamSoTl.Tim(ds, ma4[i]); string tra = t.GiaTri; dat(ma4[i], SoVn.VietGon(x4[i] / 2, 6));
            k.Chua("CB " + ma4[i] + " gõ nửa trị số bảng ⇒ báo cả hai số", doc(), "nhập " + SoVn.VietGon(x4[i] / 2, 6) + " " + t.DonVi + ", thấp hơn trị số của nhóm 4.1 là " + SoVn.VietGon(x4[i], 6));
            dat(ma4[i], tra);
        }
        dat("TL_Z_BOM", "0");
        k.Dung("CB đã nhập trục bơm ⇒ chỉ nhắc mực nước", doc().Contains("mực nước thấp nhất") && !doc().Contains("Chưa nhập cao độ trục bơm"), doc());
        dat("TL_Z_NUOC", "-1,5");
        k.Dung("CB nhập đủ hai cao độ ⇒ không nhắc", !doc().Contains("Chưa nhập"), doc());
        dat("TL_SD_TI_LE", "1"); k.Dung("CB tỉ lệ 1:1 ⇒ ô đỏ", ThamSoTl.Tim(ds, "TL_SD_TI_LE").NgoaiMien() != "");
        dat("TL_SD_TI_LE", "20"); k.Chu("CB tỉ lệ 1:20 nhận", ThamSoTl.Tim(ds, "TL_SD_TI_LE").NgoaiMien(), "");
        List<ThamSo> ts2 = ThamSoTs.TaoMacDinh();
        foreach (ThamSo t in new ThamSo[] { ThamSoTl.Tim(ds, "TL_HONG_SO_TIA"), ThamSoTl.Tim(ts2, "TS_HONG_SO_TIA") })
            foreach (string[] c in new string[][] { new string[] { "2", "" }, new string[] { "", "" }, new string[] { "1,5", "số nguyên" }, new string[] { "11", "số nguyên" }, new string[] { "hai", "Số tia" } })
            { t.GiaTri = c[0]; k.Dung("CB " + t.Ma + " = \"" + c[0] + "\"", c[1] == "" ? t.NgoaiMien() == "" : t.NgoaiMien().Contains(c[1]), t.NgoaiMien()); }
        // tính nhanh
        ts2 = ThamSoTs.TaoMacDinh();
        k.Chu("CB K mặc định hai chế độ như nhau", ThamSoTl.Tim(ts2, "TS_K").GiaTri + ThamSoTl.Tim(ts2, "TS_MB_K").GiaTri, "5,65,6");
        Func<List<string>, TsSoLieu> nhanh = delegate(List<string> loi) { return ThamSoTs.DocVao(ts2, new List<TsDoan>(), null, new List<TsDoan>(), null, loi); };
        k.Dung("CB tính nhanh K mặc định ⇒ nhắc catalogue", nhanh(new List<string>()).CanhBaoVao.Exists(s => s.Contains("số mặc định 5,6 gpm")));
        ThamSoTl.Tim(ts2, "TS_K").Nguon = NguonSo.Nhap;
        k.Dung("CB tính nhanh K đã nhập ⇒ không nhắc", !nhanh(new List<string>()).CanhBaoVao.Exists(s => s.Contains("số mặc định")));
        ThamSoTl.Tim(ts2, "TS_Z").GiaTri = "15"; List<string> l2 = new List<string>(); nhanh(l2);
        k.Dung("CB Z gõ theo mét ⇒ câu báo nêu MPa", l2.Exists(s => s.Contains("15 m = 0,15 MPa")), string.Join(" | ", l2.ToArray()));
        k.Chu("CB số kiểu Việt Nam, giữ số điều và nhóm", ThamSoTs.SoKieuVn("PB 2.033 MPa > 1 MPa (B.3.14, 5.1.4), 9.99 < Qmin 10.5. nhóm 4.1"), "PB 2,033 MPa > 1 MPa (B.3.14, 5.1.4), 9,99 < Qmin 10,5. nhóm 4.1");
    }

    // Đơn vị bản vẽ sai mà nền không đoán ra: khung tầng dài vô lý thì dừng, nói đặt INSUNITS nào
    static void KhungDonVi(ThuKiem k)
    {
        Func<double, double, string> thu = delegate(double kho, double heSo)
        {
            TangQuet t = new TangQuet(); t.Ten = "Tầng 1"; t.Khung = new double[] { 0, 0, kho, kho / 2 };
            return ThamSoTl.KhungVoLy(new List<TangQuet> { t }, heSo);
        };
        k.Chua("DV khung 100 000 theo inch (2 540 m) ⇒ INSUNITS 4", thu(100000, 0.0254), "INSUNITS 4");
        k.Chua("DV khung 60 theo mm (0,06 m) ⇒ INSUNITS 6", thu(60, 0.001), "INSUNITS 6");
        k.Chua("DV khung 2 theo mm ⇒ chọn lại khung", thu(2, 0.001), "chọn lại khung");
        k.Dung("DV khung hợp lý: mm 60 000, m 60, inch 4 000, mm 1 200 000 ⇒ quét", thu(60000, 0.001) + thu(60, 1) + thu(4000, 0.0254) + thu(1200000, 0.001) == "");
        Func<double, string> dau = delegate(double x) { TangQuet t = new TangQuet(); t.Khung = new double[] { x, 0, x + 60000, 30000 }; return ThamSoTl.DauKhung(new List<TangQuet> { t }); };
        k.Dung("DV dấu khung: bấm lại lệch 900 ⇒ cùng khu; khu bên cạnh, cả bản vẽ ⇒ khác", ThamSoTl.CungKhungSoDo(dau(0), dau(900)) && ThamSoTl.CungKhungSoDo("ca", "ca")
            && !ThamSoTl.CungKhungSoDo(dau(0), dau(70000)) && !ThamSoTl.CungKhungSoDo(dau(0), "ca"), dau(900));
        TangQuet ca = new TangQuet(); ca.Ten = "Tầng 1";
        k.Chu("DV cả bản vẽ (không khung) ⇒ không xét", ThamSoTl.KhungVoLy(new List<TangQuet> { ca }, 0.0254), "");
    }

    static double G(double x) { return Bang7336.DoiK(x, "gpm"); }
    static double L(double x) { return Bang7336.DoiK(x, "lpm_bar"); }

    static void Doc(ThuKiem k)
    {
        k.So("KC nhãn \"K80\" ⇒ 80 l/(min·bar^0,5)", KGhiChu.DocNhan("K80"), L(80), TOL);
        k.So("KC nhãn \"K=5,6\" ⇒ 5,6 gpm", KGhiChu.DocNhan("K=5,6"), G(5.6), TOL);
        k.So("KC nhãn \"k 5.6 gpm\"", KGhiChu.DocNhan("k 5.6 gpm"), G(5.6), TOL);
        k.So("KC nhãn \"K-115 lpm\"", KGhiChu.DocNhan("K-115 lpm"), L(115), TOL);
        k.So("KC nhãn có đuôi \"K80 68°C\"", KGhiChu.DocNhan("K80 68°C"), L(80), TOL);
        k.So("KC nhãn \"K8\" ⇒ 8 gpm", KGhiChu.DocNhan("K8"), G(8), TOL);
        k.So("KC nhãn \"K0,42\" ⇒ dạng TCVN B.2.2", KGhiChu.DocNhan("K0,42"), Bang7336.DoiK(0.42, "tcvn"), TOL);
        k.So("KC nhãn MText 2 dòng \"K80\\r\\n68°C\"", KGhiChu.DocNhan("K80\r\n68°C"), L(80), TOL);
        k.Dung("KC \"K2\" (số nguyên < 8) không là K", double.IsNaN(KGhiChu.DocNhan("K2")));
        k.Dung("KC \"K1\" không là K", double.IsNaN(KGhiChu.DocNhan("K1")));
        k.Dung("KC \"KHO 2\" không là K", double.IsNaN(KGhiChu.DocNhan("KHO 2")));
        k.Dung("KC \"K80 K115\" (2 cụm) không là nhãn", double.IsNaN(KGhiChu.DocNhan("K80 K115")));
        k.Dung("KC \"DN50\" không là K", double.IsNaN(KGhiChu.DocNhan("DN50")));
        k.Dung("KC \"Đầu phun sprinkler K=5,6\" không là NHÃN (là ghi chú chung)", double.IsNaN(KGhiChu.DocNhan("Đầu phun sprinkler K=5,6")));
        k.Dung("KC \"K2000\" ngoài miền", double.IsNaN(KGhiChu.DocNhan("K2000")));
        k.So("KC nhãn đủ đơn vị \"K80 l/(min·bar^0,5)\"", KGhiChu.DocNhan("K80 l/(min·bar^0,5)"), L(80), TOL);
        k.So("KC nhãn \"K=20 lít/phút\": đơn vị ghi rõ thắng đoán theo độ lớn", KGhiChu.DocNhan("K=20 lít/phút"), L(20), TOL);
        k.So("KC nhãn \"K=4,2 l/(s·MPa^0,5)\"", KGhiChu.DocNhan("K=4,2 l/(s·MPa^0,5)"), 4.2, TOL);
        k.So("KC nhãn \"K=0,42 l/(s·MPa^0,5)\" ⇒ K của B.2.2 (×10)", KGhiChu.DocNhan("K=0,42 l/(s·MPa^0,5)"), 4.2, TOL);
        k.So("KC nhãn \"K-FACTOR 80\"", KGhiChu.DocNhan("K-FACTOR 80"), L(80), TOL);
        k.So("KC nhãn \"K=5.6 TCVN 6305\": TCVN là tên tiêu chuẩn, không phải đơn vị", KGhiChu.DocNhan("K=5.6 TCVN 6305"), G(5.6), TOL);
        k.So("KC thuộc tính K = \"5.6 TCVN 6305\"", Bang7336.DocK("5.6 TCVN 6305", true), G(5.6), TOL);

        k.So("KC tên block \"SPRINKLER-K80-DOWN\"", KGhiChu.DocTen("SPRINKLER-K80-DOWN"), L(80), TOL);
        k.So("KC tên block \"DAU PHUN K5.6\"", KGhiChu.DocTen("DAU PHUN K5.6"), G(5.6), TOL);
        k.Dung("KC tên block \"SPRINKLER\" không K", double.IsNaN(KGhiChu.DocTen("SPRINKLER")));
        k.Dung("KC tên block \"SPK-K2\" không K", double.IsNaN(KGhiChu.DocTen("SPK-K2")));

        List<double> c = KGhiChu.DocChung("Ghi chú: Đầu phun sprinkler K=5,6 nhiệt độ 68°C");
        k.Dung("KC ghi chú chung một K", c.Count == 1 && Math.Abs(c[0] - G(5.6)) < 1e-12, c.Count + " giá trị");
        c = KGhiChu.DocChung("ĐẦU PHUN HƯỚNG XUỐNG K=5,6; HƯỚNG LÊN K=8; DỰ PHÒNG K = 5.6");
        k.Dung("KC ghi chú chung 2 K khác nhau (trùng gộp)", c.Count == 2, c.Count + " giá trị");
        k.Dung("KC chữ có K nhưng không nói đầu phun ⇒ không là ghi chú chung", KGhiChu.DocChung("Hệ số K=80").Count == 0);
        c = KGhiChu.DocChung("SPK K80");
        k.Dung("KC \"SPK K80\"", c.Count == 1 && Math.Abs(c[0] - L(80)) < 1e-12);
        foreach (string s in new string[] { "SPRINKLER K-FACTOR 5.6", "SPRINKLER K FACTOR = 5,6", "Sprinkler K_factor: 5.6 gpm", "HỆ SỐ K ĐẦU PHUN = 5,6", "K = 5,6 (ĐẦU PHUN)" })
        {
            c = KGhiChu.DocChung(s);
            k.Dung("KC ghi chú chung \"" + s + "\"", c.Count == 1 && Math.Abs(c[0] - G(5.6)) < 1e-12, c.Count + " giá trị");
        }
        k.Dung("KC \"KHU K ĐẦU PHUN 120 CÁI\" không là K", KGhiChu.DocChung("KHU K ĐẦU PHUN 120 CÁI").Count == 0);

        k.So("KC ô sửa \"5,6\" theo gpm", KGhiChu.DocNhap("5,6", "gpm"), G(5.6), TOL);
        k.So("KC ô sửa \"80lpm\" (đơn vị thắng TL_K_DV)", KGhiChu.DocNhap("80lpm", "gpm"), L(80), TOL);
        k.So("KC ô sửa \"K=8\" theo gpm", KGhiChu.DocNhap("K=8", "gpm"), G(8), TOL);
        k.So("KC ô sửa \"4,25\" dạng lõi", KGhiChu.DocNhap("4,25", "loi"), 4.25, TOL);
        k.Dung("KC ô sửa \"abc\" ⇒ NaN", double.IsNaN(KGhiChu.DocNhap("abc", "gpm")));
        k.Dung("KC ô sửa trống ⇒ NaN", double.IsNaN(KGhiChu.DocNhap("", "gpm")));
        k.Dung("KC ô sửa 200 dạng lõi ngoài miền ⇒ NaN", double.IsNaN(KGhiChu.DocNhap("200", "loi")));

        // C3-2, C3-3: cùng một chữ thì ô sửa, PCCC_TT_GAN và nhãn trên bản vẽ đọc ra một K; đơn vị lạ thì từ chối, không coi là dạng lõi
        foreach (string s in new string[] { "K80", "K = 80", "Hệ số K: 80", "k-factor 80", "80 l/(min·bar^0,5)", "80 L/(min.bar^0.5)", "80 (l/min)", "80 lít/phút", "80 lit/ph", "80 l/p", "80 l/p·bar^0,5" })
        {
            k.So("KC ô sửa \"" + s + "\" ⇒ 80 l/(min·bar^0,5) dù đang chọn gpm", KGhiChu.DocNhap(s, "gpm"), L(80), TOL);
            k.So("KC PCCC_TT_GAN \"" + s + "\"", Bang7336.DocK(s, false), L(80), TOL);
        }
        k.So("KC ô sửa \"K0,42\" ⇒ dạng TCVN B.2.2", KGhiChu.DocNhap("K0,42", "gpm"), 4.2, TOL);
        k.So("KC ô sửa số trần \"25,2\" vẫn theo TL_K_DV", KGhiChu.DocNhap("25,2", "gpm"), G(25.2), TOL);
        k.Dung("KC ô sửa số trần \"80\" khi đang chọn gpm = 60,8 dạng lõi: ngoài miền, câu báo nêu đơn vị đang chọn",
            double.IsNaN(KGhiChu.DocNhap("80", "gpm")) && KGhiChu.LoiNhap("80", "gpm", "gpm/psi^0,5").Contains("\"80\" gpm/psi^0,5") && KGhiChu.LoiNhap("80", "lpm_bar", "x") == "");
        string[] maDv = { "gpm", "lpm_bar", "tcvn", "loi" }; double[] soDv = { 5.5, 80, 0.55, 5.5 };
        for (int i = 0; i < maDv.Length; i++)
            k.So("KC số + nhãn đơn vị của TL_K_DV \"" + ThamSoTl.K_DV[i] + "\"", KGhiChu.DocNhap(SoVn.VietGon(soDv[i], 2) + " " + ThamSoTl.K_DV[i], maDv[(i + 1) % 4]), Bang7336.DoiK(soDv[i], maDv[i]), TOL);
        foreach (string s in new string[] { "80xyz", "80 psi", "80 l/s", "80 l/phi", "-5", "DN80", "T80", "80 68°C", "K80 psi" })
            k.Dung("KC chữ lạ \"" + s + "\" ⇒ NaN (ô sửa, PCCC_TT_GAN)", double.IsNaN(KGhiChu.DocNhap(s, "gpm")) && double.IsNaN(Bang7336.DocK(s, false)));
        k.So("KC thuộc tính K = \"5.6 US\": đơn vị lạ ⇒ đoán theo độ lớn", Bang7336.DocK("5.6 US", true), G(5.6), TOL);
        k.So("KC thuộc tính K = \"80 l/(min·bar^0,5)\"", Bang7336.DocK("80 l/(min·bar^0,5)", true), L(80), TOL);
        k.So("KC thuộc tính K = \"4,2 l/(s·MPa^0,5)\"", Bang7336.DocK("4,2 l/(s·MPa^0,5)", true), 4.2, TOL);

        // B-8: một chuỗi, mọi đường đọc (nhãn, thuộc tính, ô sửa ở 4 đơn vị, PCCC_TT_GAN) ra MỘT số
        foreach (KeyValuePair<string, double> c2 in new Dictionary<string, double> {
            { "K=0,42 l/(s·MPa^0,5)", 4.2 }, { "0,42 l/(s·MPa^0,5)", 4.2 }, { "K=5.6 TCVN 6305", double.NaN }, { "K=8 (gpm)", G(8) }, { "K 20 (l/min)", L(20) },
            { "K=160 (lpm)", L(160) }, { "K = 25,2 gpm", G(25.2) }, { "K=0,35 TCVN", Bang7336.DoiK(0.35, "tcvn") }, { "K80", L(80) } })
        {
            bool co = !double.IsNaN(c2.Value); // "TCVN 6305" là tên tiêu chuẩn: ô nhập (không đoán đơn vị) từ chối, nhãn / thuộc tính đoán 5,6 gpm
            List<double> doc = new List<double> { KGhiChu.DocNhap(c2.Key, "gpm"), KGhiChu.DocNhap(c2.Key, "lpm_bar"), KGhiChu.DocNhap(c2.Key, "tcvn"), KGhiChu.DocNhap(c2.Key, "loi") };
            if (co) { doc.Add(KGhiChu.DocThuocTinh("K", c2.Key)); if (c2.Key.StartsWith("K")) doc.Add(KGhiChu.DocNhan(c2.Key)); }
            string ra = ""; bool dung = true;
            foreach (double x in doc) { ra += x.ToString("R") + " "; if (co ? !(Math.Abs(x - c2.Value) <= TOL) : !double.IsNaN(x)) dung = false; }
            k.Dung("KC \"" + c2.Key + "\": mọi đường đọc cùng một số", dung, ra + "mong " + c2.Value);
        }
        // B-3: đơn vị trong ngoặc thắng đoán theo độ lớn, ở cả tên block và ghi chú chung
        k.So("KC tên block \"SPRINKLER K20 (LPM)\"", KGhiChu.DocTen("SPRINKLER K20 (LPM)"), L(20), TOL);
        k.So("KC ghi chú chung \"Đầu phun K=20 (l/min.bar0,5)\"", KGhiChu.DocChung("Đầu phun K=20 (l/min.bar0,5)")[0], L(20), TOL);
        // B-17: một K ghi ở hai hệ đơn vị là MỘT K, lấy số nhỏ hơn dù ghi trước hay sau; hai K thật khác nhau vẫn là hai
        foreach (string[] c3 in new string[][] { new string[] { "K=8.0 (K115)", "K115 (K=8.0)" }, new string[] { "K5.6 (K80)", "K80 (K5.6)" }, new string[] { "K=11.2 / K160", "K160 / K=11.2" } })
        {
            double a = KGhiChu.DocNhan(c3[0]), b = KGhiChu.DocNhan(c3[1]);
            string so = c3[0].Substring(1).TrimStart('=').Split(' ')[0]; double gpm = G(SoVn.DocSoNhap(so.Replace('.', ','))), lpm = L(c3[0].Contains("115") ? 115 : c3[0].Contains("160") ? 160 : 80);
            k.Dung("KC \"" + c3[0] + "\" = \"" + c3[1] + "\" = số nhỏ hơn của hai hệ", Math.Abs(a - Math.Min(gpm, lpm)) <= TOL && a == b, a + " | " + b + " mong " + Math.Min(gpm, lpm));
        }
        k.Dung("KC ghi chú chung \"sprinkler K=8.0 (K115)\" ⇒ một giá trị", KGhiChu.DocChung("sprinkler K=8.0 (K115)").Count == 1);
        k.Dung("KC \"K80 K1\" (kèm mã khác) không là nhãn", double.IsNaN(KGhiChu.DocNhan("K80 K1")));
        // ranh giới của luật đoán: 7 không là K, 8 là gpm; dưới 2 là TCVN; 29,9 là gpm, 30 là l/(min·bar^0,5); đuôi nhãn 20 ký tự
        k.Dung("KC ranh giới \"K7\" không là K, \"K7,9\" là 7,9 gpm", double.IsNaN(KGhiChu.DocNhan("K7")) && Math.Abs(KGhiChu.DocNhan("K7,9") - G(7.9)) < TOL);
        k.So("KC ranh giới \"K1,9\" ⇒ TCVN B.2.2", KGhiChu.DocNhan("K1,9"), 19, TOL);
        k.So("KC ranh giới \"K2,0\" ⇒ 2 gpm", KGhiChu.DocNhan("K2,0"), G(2), TOL);
        k.So("KC ranh giới \"K29,9\" ⇒ gpm", KGhiChu.DocNhan("K29,9"), G(29.9), TOL);
        k.So("KC ranh giới \"K30\" ⇒ l/(min·bar^0,5)", KGhiChu.DocNhan("K30"), L(30), TOL);
        k.So("KC đuôi nhãn đúng 20 ký tự vẫn là nhãn", KGhiChu.DocNhan("K80 " + new string('A', 19)), L(80), TOL);
        k.Dung("KC đuôi nhãn 21 ký tự không là nhãn", double.IsNaN(KGhiChu.DocNhan("K80 " + new string('A', 20))));
        foreach (string s in new string[] { "K80 141°C hướng lên", "K80 68°C hướng xuống", "K80\r\n68°C\r\nHƯỚNG XUỐNG" }) k.So("KC nhãn có nhiệt độ, hướng lắp: \"" + s + "\"", KGhiChu.DocNhan(s), L(80), TOL);
        k.So("KC nhãn \"K= 5.6 theo TCVN 7336:2021\"", KGhiChu.DocNhan("K= 5.6 theo TCVN 7336:2021"), G(5.6), TOL);
        foreach (string s in new string[] { "K80A", "K80A K115", "BLOCK80", "K100x50" }) k.Dung("KC \"" + s + "\": không là nhãn", double.IsNaN(KGhiChu.DocNhan(s)), "" + KGhiChu.DocNhan(s));
        foreach (string s in new string[] { "BLOCK80", "SPK80", "K80A" }) k.Dung("KC tên block \"" + s + "\": cụm K không đứng riêng ⇒ không K", double.IsNaN(KGhiChu.DocTen(s)), "" + KGhiChu.DocTen(s));
        k.Dung("KC tên block hai K khác nhau \"SPK-K80-K115\" ⇒ không K", double.IsNaN(KGhiChu.DocTen("SPK-K80-K115")));
        // B-4, B-5: thuộc tính block
        foreach (string s in new string[] { "5.600", "1.120", "DN80", "T80", "SP5.6", "", "abc", "0", "600", "0,05", "K80 / K115" })
            k.Dung("KC thuộc tính K = \"" + s + "\" ⇒ không dùng", double.IsNaN(KGhiChu.DocThuocTinh("K", s)), KGhiChu.DocThuocTinh("K", s).ToString());
        k.So("KC thuộc tính K = \"Ø15 K80\" ⇒ cụm K", KGhiChu.DocThuocTinh("K", "Ø15 K80"), L(80), TOL);
        k.So("KC thuộc tính K = '1/2\" K80' ⇒ cụm K, không phải số đầu", KGhiChu.DocThuocTinh("K", "1/2\" K80"), L(80), TOL);
        k.So("KC thuộc tính K_GPM = \"1.4\" ⇒ gpm dù < 2", KGhiChu.DocThuocTinh("K_GPM", "1.4"), G(1.4), TOL);
        k.So("KC thuộc tính K_GPM = \"33,6\" ⇒ gpm dù ≥ 30", KGhiChu.DocThuocTinh("K_GPM", "33,6"), G(33.6), TOL);
        k.So("KC thuộc tính K = \"33,6\" ⇒ đoán theo độ lớn", KGhiChu.DocThuocTinh("K", "33,6"), L(33.6), TOL);
        k.So("KC thuộc tính K_GPM = \"80\" (ghi nhầm) ⇒ l/(min·bar^0,5)", KGhiChu.DocThuocTinh("K_GPM", "80"), L(80), TOL);
        // miền [1; 30] dạng lõi, cả hai đầu
        k.Dung("KC miền K: 1 và 30 trong, 0,999 và 30,001 ngoài", KGhiChu.TrongMien(1) == 1 && KGhiChu.TrongMien(30) == 30 && double.IsNaN(KGhiChu.TrongMien(0.999)) && double.IsNaN(KGhiChu.TrongMien(30.001)));
        ThamSoTlVaTs(k);
    }

    // B-1, B-2: ô TL_K, TS_K, TS_MB_K đọc như ô sửa K (kèm đơn vị thì theo đơn vị), miền tính trên K dạng lõi
    static void ThamSoTlVaTs(ThuKiem k)
    {
        foreach (string[] c in new string[][] { new string[] { "115", "1" }, new string[] { "161", "1" }, new string[] { "80lpm", "0" }, new string[] { "K80", "0" }, new string[] { "5,6 gpm", "1" }, new string[] { "4,25", "3" } })
        {
            List<ThamSo> ds = ThamSoTl.TaoMacDinh(null); int dv = int.Parse(c[1]);
            ThamSoTl.Tim(ds, "TL_K_DV").GiaTri = ThamSoTl.K_DV[dv];
            ThamSo t = ThamSoTl.Tim(ds, "TL_K"); t.GiaTri = c[0]; t.Nguon = NguonSo.Nhap;
            double mong = KGhiChu.DocNhap(c[0], ThamSoTl.DvKMa(ds));
            DauVaoMang dv7 = ThamSoTl.DocVao(ds, null, new List<DoanVeBom>(), new Dictionary<int, HangB2>(), new List<string>());
            k.Dung("KC TL_K = \"" + c[0] + "\" (" + ThamSoTl.K_DV[dv] + "): không đỏ, K mặc định = ô sửa K", t.NgoaiMien() == "" && !double.IsNaN(mong) && dv7.KMacDinh == mong, t.NgoaiMien() + " " + dv7.KMacDinh + " mong " + mong);
        }
        foreach (string[] c in new string[][] { new string[] { "80", "0" }, new string[] { "0,42", "1" }, new string[] { "80xyz", "0" }, new string[] { "50", "3" } })
        {
            List<ThamSo> ds = ThamSoTl.TaoMacDinh(null); int dv = int.Parse(c[1]);
            ThamSoTl.Tim(ds, "TL_K_DV").GiaTri = ThamSoTl.K_DV[dv];
            ThamSo t = ThamSoTl.Tim(ds, "TL_K"); t.GiaTri = c[0]; t.Nguon = NguonSo.Nhap;
            List<string> loi = new List<string>();
            ThamSoTl.DocVao(ds, null, new List<DoanVeBom>(), new Dictionary<int, HangB2>(), loi);
            k.Dung("KC TL_K = \"" + c[0] + "\" (" + ThamSoTl.K_DV[dv] + "): ô đỏ + lỗi chặn", t.NgoaiMien() != "" && loi.Exists(l => l.Contains(c[0])), t.NgoaiMien() + " | " + string.Join(" | ", loi.ToArray()));
        }
        foreach (string ma in new string[] { "TS_K", "TS_MB_K" })
        {
            List<ThamSo> ds = ThamSoTs.TaoMacDinh();
            ThamSo t = ThamSoTl.Tim(ds, ma); string goc = t.GiaTri;
            t.GiaTri = "80 lpm"; k.Dung("KC " + ma + " = \"80 lpm\" không đỏ", t.NgoaiMien() == "", t.NgoaiMien());
            t.GiaTri = "80xyz"; k.Dung("KC " + ma + " = \"80xyz\" đỏ", t.NgoaiMien() != "");
            t.GiaTri = goc; k.Dung("KC " + ma + " mặc định không đỏ", t.NgoaiMien() == "", t.NgoaiMien());
            // gõ kèm đơn vị khác đơn vị đang chọn (gpm): số vào phép tính theo đơn vị đã gõ
            t.GiaTri = "80 lpm"; double v;
            if (ma == "TS_K") { TsSoLieu s = ThamSoTs.DocVao(ds, new List<TsDoan>(), new List<TsDoan>(), new List<TsDoan>(), new List<TsDoan>(), new List<string>()); v = double.IsNaN(s.KGpm) ? s.K : G(s.KGpm); }
            else v = G(ThamSoTs.DocMatBang(ds, new List<string>()).KGpm);
            k.So("KC " + ma + " = \"80 lpm\": K vào phép tính", v, L(80), 1e-12);
        }
    }

    // C3-1: ô K bật soạn thảo ngay khi con trỏ vào ô (EditOnEnter) ⇒ SuaK chạy cả khi chỉ đi qua; ô chỉ có 4 số lẻ nên so số là hụt
    static void OSua(ThuKiem k)
    {
        k.Chu("KO nhãn K80 hiện theo gpm", KGhiChu.HienK(L(80), "gpm"), "5,5493");
        k.Chu("KO chưa có K ⇒ ô trống", KGhiChu.HienK(double.NaN, "gpm"), "");
        double[] ds = { L(80), L(115), G(5.6), 4.254910, 6.061032 };
        foreach (string dv in new string[] { "gpm", "lpm_bar", "tcvn", "loi" })
            foreach (double x in ds)
                foreach (string nguon in new string[] { "chu", "ten_block", "ghi_chu", "xdata", "nhap" })
                {
                    DauTho d = new DauTho(); d.K = x; d.NguonK = nguon;
                    string o = KGhiChu.HienK(x, dv);
                    if (!KGhiChu.GiuK(d, o, KGhiChu.DocNhap(o, dv), dv)) k.Dung("KO đi qua ô \"" + o + "\" " + dv + " nguồn " + nguon + " ⇒ giữ nguyên", false);
                }
        DauTho a = new DauTho(); a.K = L(80); a.NguonK = "chu";
        k.Dung("KO đi qua ô ở 4 đơn vị × 5 K × 5 nguồn: không đầu nào thành sửa tay", KGhiChu.GiuK(a, "5,5493", KGhiChu.DocNhap("5,5493", "gpm"), "gpm"));
        k.Dung("KO gõ K khác ⇒ đổi", !KGhiChu.GiuK(a, "5,6", G(5.6), "gpm"));
        k.Dung("KO K đoán, gõ lại đúng K kèm đơn vị ⇒ xác nhận (đổi nguồn)", !KGhiChu.GiuK(a, "80lpm", KGhiChu.DocNhap("80lpm", "gpm"), "gpm"));
        a.NguonK = "xdata";
        k.Dung("KO K của bản vẽ, gõ lại đúng K kèm đơn vị ⇒ giữ nguyên", KGhiChu.GiuK(a, "80lpm", KGhiChu.DocNhap("80lpm", "gpm"), "gpm"));
        k.Dung("KO chỉ nhãn / tên block / ghi chú chung là K đoán", KGhiChu.LaDoan("chu") && KGhiChu.LaDoan("ten_block") && KGhiChu.LaDoan("ghi_chu")
            && !KGhiChu.LaDoan("xdata") && !KGhiChu.LaDoan("thuoc_tinh") && !KGhiChu.LaDoan("nhap") && !KGhiChu.LaDoan(""));
    }

    static DauTho Dau(DuLieuQuet dq, string h, int tang, double x, double y, double kk, string nguon)
    {
        DauTho d = new DauTho(); d.Handle = h; d.Tang = tang; d.X = x; d.Y = y; d.K = kk; d.NguonK = nguon; dq.Dau.Add(d); return d;
    }
    static void Chu(DuLieuQuet dq, int tang, double x, double y, string chu, string loai)
    {
        ChuTho c = new ChuTho(); c.Tang = tang; c.X = x; c.Y = y; c.Chu = chu; c.Loai = loai; dq.Chu.Add(c);
    }
    // nhãn có hình bao: góc dưới trái (x, y) = điểm chèn, dài l, cao 0,2 m
    static void Nhan(DuLieuQuet dq, double x, double y, double l, string chu)
    {
        Chu(dq, 0, x, y, chu, "k"); dq.Chu[dq.Chu.Count - 1].Hop = new double[] { x, y, x + l, y + 0.2 };
    }
    static string Nguon(DauTho d) { return d.NguonK + " " + d.K.ToString("F4"); }

    // C3-5: đo từ mép chữ, không từ điểm chèn
    static void GanMepChu(ThuKiem k)
    {
        DuLieuQuet dq = new DuLieuQuet();
        DauTho a = Dau(dq, "A", 0, 0, 0, double.NaN, ""), b = Dau(dq, "B", 0, -2.4, 0, double.NaN, "");
        Nhan(dq, -1.8, 0.1, 1.6, "K115 68°C");
        KGhiChu.Gan(dq);
        k.Dung("KM nhãn viết bên trái đầu A (điểm chèn gần đầu B hơn) ⇒ của A", a.NguonK == "chu" && Math.Abs(a.K - L(115)) < 1e-12 && b.NguonK == "", Nguon(a) + " | " + Nguon(b));
        // hàng ba đầu cách 2,4 m, nhãn viết bên phải đầu, dài tới sát đầu kế (0,1 m): vẫn của đầu bên trái nó
        dq = new DuLieuQuet();
        DauTho[] h = { Dau(dq, "0", 0, 0, 0, double.NaN, ""), Dau(dq, "1", 0, 2.4, 0, double.NaN, ""), Dau(dq, "2", 0, 4.8, 0, double.NaN, "") };
        Nhan(dq, 0.2, 0.2, 2.1, "K115 68°C"); Nhan(dq, 2.6, 0.2, 2.1, "K80 68°C"); Nhan(dq, 5.0, 0.2, 2.1, "K5,6 68°C");
        KGhiChu.Gan(dq);
        k.Dung("KM nhãn dài bên phải đầu, đuôi sát đầu kế ⇒ không lệch một đầu", Math.Abs(h[0].K - L(115)) < 1e-12 && Math.Abs(h[1].K - L(80)) < 1e-12 && Math.Abs(h[2].K - G(5.6)) < 1e-12,
            Nguon(h[0]) + " | " + Nguon(h[1]) + " | " + Nguon(h[2]));
        // ngưỡng 1 m tính tới mép chữ, theo cả hai phương
        foreach (double[] t in new double[][] { new double[] { 0.99, 0, 1 }, new double[] { 1.01, 0, 0 }, new double[] { -2.59, 0, 1 }, new double[] { -2.61, 0, 0 },
                                                new double[] { -0.5, 0.99, 1 }, new double[] { -0.5, 1.01, 0 }, new double[] { -0.5, -1.19, 1 }, new double[] { -0.5, -1.21, 0 }, new double[] { 0.8, 0.8, 0 } })
        {
            dq = new DuLieuQuet(); a = Dau(dq, "A", 0, 0, 0, double.NaN, "");
            Nhan(dq, t[0], t[1], 1.6, "K80");
            KGhiChu.Gan(dq);
            k.Dung("KM nhãn dài 1,6 m chèn ở (" + t[0] + "; " + t[1] + ") ⇒ " + (t[2] > 0 ? "gán" : "không gán"), (a.NguonK == "chu") == (t[2] > 0), Nguon(a));
        }
    }

    // C3-6: "K115 SPRINKLER" vừa là nhãn vừa là ghi chú chung; nhãn không gán được đầu nào thì báo
    static void GanNhanVaGhiChu(ThuKiem k)
    {
        DuLieuQuet dq = new DuLieuQuet();
        DauTho a = Dau(dq, "A", 0, 0, 0, double.NaN, ""), b = Dau(dq, "B", 0, 3, 0, double.NaN, "");
        Chu(dq, -1, 0, 0, "K115 SPRINKLER", "k");
        KGhiChu.Gan(dq);
        k.Dung("KN \"K115 SPRINKLER\" ở ô ghi chú ngoài khung ⇒ ghi chú chung", a.NguonK == "ghi_chu" && Math.Abs(a.K - L(115)) < 1e-12 && b.NguonK == "ghi_chu", Nguon(a) + " | " + Nguon(b));
        k.Dung("KN ghi chú chung không tính là nhãn lẻ", dq.CanhBao.Count == 1 && dq.CanhBao[0].Contains("ghi chú chung"), string.Join(" | ", dq.CanhBao.ToArray()));
        dq = new DuLieuQuet();
        a = Dau(dq, "A", 0, 0, 0, double.NaN, ""); b = Dau(dq, "B", 0, 3, 0, double.NaN, "");
        Chu(dq, 0, 0.3, 0, "K80", "k"); Chu(dq, 0, 20, 0, "K115", "k"); Chu(dq, 0, 30, 0, "K115", "k");
        KGhiChu.Gan(dq);
        k.Dung("KN 2 nhãn xa mọi đầu, còn 1 đầu không K ⇒ cảnh báo có số nhãn, số đầu", b.NguonK == "" && dq.CanhBao.Exists(c => c.StartsWith("2 nhãn K") && c.Contains(" 1 đầu không ghi K")), string.Join(" | ", dq.CanhBao.ToArray()));
        dq = new DuLieuQuet();
        a = Dau(dq, "A", 0, 0, 0, 4.0, "xdata");
        Chu(dq, 0, 20, 0, "K115", "k");
        KGhiChu.Gan(dq);
        k.Dung("KN mọi đầu đã có K ⇒ không báo nhãn lẻ", dq.CanhBao.Count == 0, string.Join(" | ", dq.CanhBao.ToArray()));
    }

    static void Gan(ThuKiem k)
    {
        DuLieuQuet dq = new DuLieuQuet();
        DauTho d0 = Dau(dq, "H0", 0, 0, 0, 4.0, "xdata");
        DauTho d1 = Dau(dq, "H1", 0, 3, 0, double.NaN, "");
        DauTho d2 = Dau(dq, "H2", 0, 6, 0, L(80), "ten_block");
        DauTho d3 = Dau(dq, "H3", 0, 9, 0, double.NaN, "");
        DauTho d4 = Dau(dq, "H4", 1, 0, 0, double.NaN, "");
        DauTho d5 = Dau(dq, "H5", 0, 12, 0, double.NaN, "");
        Chu(dq, 0, 0.4, 0, "K115", "k");        // gần H0 (XData) nhất ⇒ bỏ, không chuyển sang đầu khác
        Chu(dq, 0, 2.2, 0, "K115", "k");        // H1 cách 0,8 m
        Chu(dq, 0, 3.5, 0, "K80", "k");         // H1 cách 0,5 m ⇒ nhãn gần hơn thắng
        Chu(dq, 0, 2.3, 0, "K115", "k");        // H1 cách 0,7 m, vẽ sau ⇒ vẫn thua nhãn gần hơn
        Chu(dq, 0, 6.3, 0.2, "K=5,6", "k");     // nhãn thắng tên block
        Chu(dq, 0, 13.5, 0, "K80", "k");        // cách H5 1,5 m > R_NHAN ⇒ bỏ
        Chu(dq, -1, 0, 0, "Ghi chú: đầu phun sprinkler K = 8", "k_chung");
        KGhiChu.Gan(dq);
        k.Dung("KG XData giữ nguyên dù có nhãn sát", d0.K == 4.0 && d0.NguonK == "xdata", d0.NguonK + " " + d0.K);
        k.Dung("KG nhãn gần nhất thắng (K80 cách 0,5 m, không phải K115 cách 0,8 m)", d1.NguonK == "chu" && Math.Abs(d1.K - L(80)) < 1e-12, d1.NguonK + " " + d1.K);
        k.Dung("KG nhãn sát đầu thắng tên block", d2.NguonK == "chu" && Math.Abs(d2.K - G(5.6)) < 1e-12, d2.NguonK + " " + d2.K);
        k.Dung("KG đầu không nhãn ⇒ ghi chú chung", d3.NguonK == "ghi_chu" && Math.Abs(d3.K - G(8)) < 1e-12, d3.NguonK + " " + d3.K);
        k.Dung("KG tầng khác: nhãn tầng 0 không gán, lấy ghi chú chung", d4.NguonK == "ghi_chu", d4.NguonK);
        // đầu tầng 1 đứng TRƯỚC trong danh sách và gần nhãn hơn: nhãn tầng 0 vẫn phải về đầu tầng 0
        DuLieuQuet d2t = new DuLieuQuet();
        DauTho t1 = Dau(d2t, "T1", 1, 0.1, 0, double.NaN, ""), t0 = Dau(d2t, "T0", 0, 0, 0, double.NaN, "");
        Chu(d2t, 0, 0.1, 0, "K80", "k");
        KGhiChu.Gan(d2t);
        k.Dung("KG hai tầng chồng nhau: nhãn tầng 0 về đầu tầng 0", t0.NguonK == "chu" && t1.NguonK == "", Nguon(t0) + " | " + Nguon(t1));
        // người dùng chốt 18/12: thuộc tính block thắng nhãn
        DuLieuQuet dtt = new DuLieuQuet();
        DauTho tt = Dau(dtt, "TT", 0, 0, 0, L(80), "thuoc_tinh");
        Chu(dtt, 0, 0.1, 0, "K115", "k");
        KGhiChu.Gan(dtt);
        k.Dung("KG thuộc tính block thắng nhãn sát đầu", tt.NguonK == "thuoc_tinh" && tt.K == L(80), Nguon(tt));
        // ghi chú chung chỉ cho đầu chưa có K nào
        DuLieuQuet dtb = new DuLieuQuet();
        DauTho tb = Dau(dtb, "TB", 0, 0, 0, L(115), "ten_block");
        Chu(dtb, -1, 0, 0, "Đầu phun sprinkler K = 8", "k_chung");
        KGhiChu.Gan(dtb);
        k.Dung("KG tên block thắng ghi chú chung", tb.NguonK == "ten_block" && tb.K == L(115), Nguon(tb));
        k.Dung("KG nhãn xa > 1 m không gán (lấy ghi chú chung)", d5.NguonK == "ghi_chu", d5.NguonK);
        k.Dung("KG cảnh báo nhãn + ghi chú chung + nhãn lẻ", dq.CanhBao.Count == 3 && dq.CanhBao[0].Contains("nhãn") && dq.CanhBao[1].Contains("ghi chú chung") && dq.CanhBao[2].StartsWith("1 nhãn K"), string.Join(" | ", dq.CanhBao.ToArray()));
        k.Dung("KG đếm nguồn K (DemNguonK)", PhienThuyLuc.DemNguonK(dq) == "k_xdata=1 k_thuoc_tinh=0 k_chu=2 k_ten_block=0 k_ghi_chu=3 k_nhap=0 k_mac_dinh=0", PhienThuyLuc.DemNguonK(dq));
    }

    static void GanNhieuChung(ThuKiem k)
    {
        DuLieuQuet dq = new DuLieuQuet();
        DauTho d0 = Dau(dq, "H0", 0, 0, 0, double.NaN, "");
        Chu(dq, -1, 0, 0, "Đầu phun hướng xuống K=5,6", "k_chung");
        Chu(dq, -1, 0, 0, "Đầu phun hướng lên K=8", "k_chung");
        KGhiChu.Gan(dq);
        k.Dung("KG ghi chú chung 2 K khác nhau ⇒ không gán, cảnh báo", d0.NguonK == "" && double.IsNaN(d0.K) && dq.CanhBao.Count == 1 && dq.CanhBao[0].Contains("nhiều K"),
            d0.NguonK + " | " + string.Join(" | ", dq.CanhBao.ToArray()));
    }
}
