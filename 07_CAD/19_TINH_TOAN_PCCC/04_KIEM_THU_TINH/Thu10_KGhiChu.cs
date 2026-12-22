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
        k.So("KC ô sửa số trần \"80\" vẫn theo TL_K_DV", KGhiChu.DocNhap("80", "gpm"), G(80), TOL);
        string[] maDv = { "gpm", "lpm_bar", "tcvn", "loi" };
        for (int i = 0; i < maDv.Length; i++)
            k.So("KC số + nhãn đơn vị của TL_K_DV \"" + ThamSoTl.K_DV[i] + "\"", KGhiChu.DocNhap("5,5 " + ThamSoTl.K_DV[i], maDv[(i + 1) % 4]), Bang7336.DoiK(5.5, maDv[i]), TOL);
        foreach (string s in new string[] { "80xyz", "80 psi", "80 l/s", "80 l/phi", "-5", "DN80", "T80", "80 68°C", "K80 psi" })
            k.Dung("KC chữ lạ \"" + s + "\" ⇒ NaN (ô sửa, PCCC_TT_GAN)", double.IsNaN(KGhiChu.DocNhap(s, "gpm")) && double.IsNaN(Bang7336.DocK(s, false)));
        k.So("KC thuộc tính K = \"5.6 US\": đơn vị lạ ⇒ đoán theo độ lớn", Bang7336.DocK("5.6 US", true), G(5.6), TOL);
        k.So("KC thuộc tính K = \"80 l/(min·bar^0,5)\"", Bang7336.DocK("80 l/(min·bar^0,5)", true), L(80), TOL);
        k.So("KC thuộc tính K = \"4,2 l/(s·MPa^0,5)\"", Bang7336.DocK("4,2 l/(s·MPa^0,5)", true), 4.2, TOL);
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
