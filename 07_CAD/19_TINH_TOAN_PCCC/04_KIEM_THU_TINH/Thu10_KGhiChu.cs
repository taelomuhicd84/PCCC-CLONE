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
        Gan(k);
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

        k.So("KC ô sửa \"5,6\" theo gpm", KGhiChu.DocNhap("5,6", "gpm"), G(5.6), TOL);
        k.So("KC ô sửa \"80lpm\" (đơn vị thắng TL_K_DV)", KGhiChu.DocNhap("80lpm", "gpm"), L(80), TOL);
        k.So("KC ô sửa \"K=8\" theo gpm", KGhiChu.DocNhap("K=8", "gpm"), G(8), TOL);
        k.So("KC ô sửa \"4,25\" dạng lõi", KGhiChu.DocNhap("4,25", "loi"), 4.25, TOL);
        k.Dung("KC ô sửa \"abc\" ⇒ NaN", double.IsNaN(KGhiChu.DocNhap("abc", "gpm")));
        k.Dung("KC ô sửa trống ⇒ NaN", double.IsNaN(KGhiChu.DocNhap("", "gpm")));
        k.Dung("KC ô sửa 200 dạng lõi ngoài miền ⇒ NaN", double.IsNaN(KGhiChu.DocNhap("200", "loi")));
    }

    static DauTho Dau(DuLieuQuet dq, string h, int tang, double x, double y, double kk, string nguon)
    {
        DauTho d = new DauTho(); d.Handle = h; d.Tang = tang; d.X = x; d.Y = y; d.K = kk; d.NguonK = nguon; dq.Dau.Add(d); return d;
    }
    static void Chu(DuLieuQuet dq, int tang, double x, double y, string chu, string loai)
    {
        ChuTho c = new ChuTho(); c.Tang = tang; c.X = x; c.Y = y; c.Chu = chu; c.Loai = loai; dq.Chu.Add(c);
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
        k.Dung("KG cảnh báo nhãn + ghi chú chung", dq.CanhBao.Count == 2 && dq.CanhBao[0].Contains("nhãn") && dq.CanhBao[1].Contains("ghi chú chung"), string.Join(" | ", dq.CanhBao.ToArray()));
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
