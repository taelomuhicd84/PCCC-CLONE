// Thu16_AcQuy.cs — phép tính 16 (ắc quy tủ trung tâm báo cháy): ví dụ tay mục 7 của 01_TRI_THUC_TINH/16_AC_QUY_BAO_CHAY.md, phép kiểm mục 5, đọc ô nhập,
// quét lại, dữ liệu JSON có nguyên văn, mọi mã AQ_* có dòng trong bảng mục 3 (đích nút ?).
using System;
using System.Collections.Generic;
using System.IO;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.AcQuy;

public class Thu16_AcQuy
{
    const double TOL = 1e-9;
    const string NGUON = "Dòng ra của bộ nguồn chính (tĩnh + nạp ắc quy)", NGUON_CHAY = "Dòng ra của bộ nguồn chính (khi báo cháy)";

    public static void Chay(ThuKiem k)
    {
        k.NguyenVan("AQ-JSON", DocJson.Doc(TimDuLieu.FileDuLieu(PhienAcQuy.DU_LIEU)), 8);
        k.CoMien("AQ-O", PhienAcQuy.TaoMacDinh());
        ViDuTay(k);
        InDu(k);
        PhepKiem(k);
        ONhap(k);
        MotPhanBaoDong(k);
        QuetLai(k);
        TriThuc(k);
    }

    static TbAcQuy T(string ma, string ten, string sl, string iq, string ia)
    {
        TbAcQuy t = new TbAcQuy(); t.Ma = ma; t.Ten = ten; t.Sl = sl; t.Iq = iq; t.Ia = ia; return t;
    }

    /// Bảng nguồn của 07_CAD/01_TRI_THUC_VE/vi_du/so_do_bc.json.
    static List<TbAcQuy> Mau()
    {
        List<TbAcQuy> d = new List<TbAcQuy>();
        d.Add(T("BC_NHIET", "Đầu báo nhiệt", "59", "35", "40"));
        d.Add(T("BC_KHOI", "Đầu báo khói", "24", "59", "40"));
        d.Add(T("BC_COI_DEN", "Còi đèn", "28", "0", "14,5"));
        d.Add(T("BC_NUTAN", "Nút ấn", "3", "0", "30"));
        d.Add(T("BC_CHI_THI", "Đèn báo", "11", "0", "15"));
        return d;
    }

    static List<ThamSo> Ts(params string[] maGiaTri)
    {
        List<ThamSo> ts = PhienAcQuy.TaoMacDinh();
        Dat(ts, "AQ_IQ_TU", "100"); Dat(ts, "AQ_IA_TU", "100");
        for (int i = 0; i + 1 < maGiaTri.Length; i += 2) Dat(ts, maGiaTri[i], maGiaTri[i + 1]);
        return ts;
    }
    static void Dat(List<ThamSo> ts, string ma, string v) { ThamSo t = PhienAcQuy.Tim(ts, ma); t.GiaTri = v; t.Nguon = NguonSo.Nhap; }

    static KqAcQuy Tinh(List<TbAcQuy> tb, params string[] maGiaTri) { return PhienAcQuy.Tinh(tb, Ts(maGiaTri), 1, "thu.dwg"); }

    static PhepKiem Kiem(KqAcQuy q, string ten)
    {
        if (q.So != null) foreach (PhepKiem p in q.So.Kiem) if (p.Ten == ten) return p;
        return null;
    }
    static string Muc(KqAcQuy q, string ten) { PhepKiem p = Kiem(q, ten); return p == null ? "(không có)" : p.Muc.ToString(); }

    static void ViDuTay(ThuKiem k)
    {
        KqAcQuy q = Tinh(Mau(), "AQ_C_CHON", "9");
        k.Dung("AQ ví dụ tay không lỗi", q.Loi.Count == 0, string.Join("; ", q.Loi.ToArray()));
        k.So("AQ IQ = 0,103481 A", q.Iq, 0.103481, TOL);
        k.So("AQ IA = 4,081 A", q.Ia, 4.081, TOL);
        k.So("AQ C20 = 8,20568 Ah", q.C20, 8.20568, TOL);
        k.SoTuyetDoi("AQ IC = 0,133224 A", q.Ic, 1.25 * (0.103481 * 5 + 4.081 * 0.5) / 24, 1e-12);
        k.SoTuyetDoi("AQ IPSE = IQ + IC", q.Ipse, 0.103481 + 1.25 * 2.557905 / 24, 1e-12);
        k.Chu("AQ 9 Ah ≥ 8,21 Ah: ĐẠT", q.So.KetLuan().ToString(), "Dat");
        k.So("AQ làm tròn LÊN 8,20568 ⇒ 8,21", TinhAcQuy.LamTronLen(8.20568, 2), 8.21, TOL);
        k.So("AQ làm tròn lên số tròn giữ nguyên 7,2 ⇒ 7,2", TinhAcQuy.LamTronLen(7.2, 2), 7.2, TOL);
        k.So("AQ làm tròn lên tổng số thực 0,1 + 0,2 ⇒ 0,3", TinhAcQuy.LamTronLen(0.1 + 0.2, 2), 0.3, TOL);
        foreach (string[] h in q.So.Bang[1].Hang) if (h[0] == "Dung lượng ắc quy C20") k.Chu("AQ bảng KẾT QUẢ in số làm tròn lên, như phép kiểm", h[1], "8,21");
        string html = ThuyetMinhHtml.Tao(q.So, null);
        k.Chua("AQ thuyết minh có số C20", html, "8,20568");
        k.Chua("AQ thuyết minh nói rõ phụ lục tham khảo", html, "phụ lục tham khảo");
        KqAcQuy phu = Tinh(Mau(), "AQ_IQ_PHU", "50", "AQ_IA_PHU", "200");
        k.So("AQ phụ tải phụ trợ vào IQ (C.4)", phu.Iq, 0.153481, TOL);
        k.So("AQ phụ tải phụ trợ vào IA", phu.Ia, 4.281, TOL);
        KqAcQuy khong = Tinh(new List<TbAcQuy>());
        k.So("AQ không có thiết bị: chỉ dòng tủ", khong.C20, 1.25 * (0.1 * 24 + 2 * 0.1 * 0.5), TOL);
        k.Chu("AQ không có thiết bị ⇒ CẢNH BÁO", Muc(khong, "Thiết bị nối vào tủ"), "CanhBao");
        k.Chu("AQ có thiết bị thì không báo", Muc(q, "Thiết bị nối vào tủ"), "(không có)");
    }

    static string Dong(string[] h) { return string.Join("|", h); }

    /// Mọi số in ra (thuyết minh, hai bảng trên bản vẽ) của một ca đủ mặt: 20 / 59 đầu nhiệt báo động, phụ trợ 50 / 200 mA. Số tính tay, cộng nhân lại được từ chính số in.
    static void InDu(ThuKiem k)
    {
        List<TbAcQuy> d = Mau(); d[0].SlBao = "20";
        KqAcQuy q = Tinh(d, "AQ_IQ_PHU", "50", "AQ_IA_PHU", "200", "AQ_C_CHON", "9", "AQ_I_NAP", "0,2", "AQ_I_NGUON", "5");
        string[] tb = { "Đầu báo nhiệt|59|20|35|40|2,065|801,365", "Đầu báo khói|24|24|59|40|1,416|960", "Còi đèn|28|28|0|14,5|0|406", "Nút ấn|3|3|0|30|0|90", "Đèn báo|11|11|0|15|0|165",
            "Tủ trung tâm|||||100|100", "Phụ tải phụ trợ|||||50|200", "TỔNG (IQ, IA)|||||153,481|2.722,365" };
        string[] kq = { "Dung lượng ắc quy C20|8,01|Ah|C20 = 1,25[(IQ·TQ) + Fc(IA·TA)], TQ = 24 h, TA = 0,5 h, Fc = 2", "Dòng điện nạp IC|0,111|A|IC = 1,25[(IQ·5) + (IA·0,5)]/24",
            "Dòng nguồn chính IPSE|0,265|A|IPSE = IQ + IC", "Ắc quy chọn|9|Ah|C_chọn ≥ C20", "Kết luận|CẢNH BÁO||Phụ tải toàn tải" };
        string[] buoc = { "(59·35 + 24·59 + 28·0 + 3·0 + 11·0)/1000|3,481|mA", "(100 + 3,481) + 50 = 153,481 mA|0,153481|A",
            "100 + 200 + [20·40 + 39·35/1000] + 24·40 + 28·14,5 + 3·30 + 11·15 = 2.722,365 mA|2,722365|A", "1,25·[(0,153481·24) + 2·(2,722365·0,5)]|8,00739|Ah",
            "1,25·[(0,153481·5) + (2,722365·0,5)]/24|0,110864|A", "0,153481 + 0,110864|0,264345|A" };
        for (int b = 0; b < 2; b++)
        {
            string[] mong = b == 0 ? tb : kq;
            k.Dung("AQ-IN bảng " + q.So.Bang[b].Ten + ": " + mong.Length + " dòng", q.So.Bang[b].Hang.Count == mong.Length, q.So.Bang[b].Hang.Count.ToString());
            for (int i = 0; i < mong.Length && i < q.So.Bang[b].Hang.Count; i++) k.Chu("AQ-IN " + mong[i].Split('|')[0], Dong(q.So.Bang[b].Hang[i]), mong[i]);
        }
        k.Dung("AQ-IN sáu bước", q.So.Buoc.Count == buoc.Length, q.So.Buoc.Count.ToString());
        for (int i = 0; i < buoc.Length && i < q.So.Buoc.Count; i++) k.Chu("AQ-IN bước " + q.So.Buoc[i].Ten, q.So.Buoc[i].ThaySo + "|" + q.So.Buoc[i].KetQua + "|" + q.So.Buoc[i].DonVi, buoc[i]);
        string j = PhienAcQuy.KqJson(q);
        k.Dung("AQ-IN dòng JSON đúng khoá", j.Contains("\"iq_a\":0.153481") && j.Contains("\"ia_a\":2.722365") && j.Contains("\"c20_ah\":8.007386") && j.Contains("\"ic_a\":0.110864") && j.Contains("\"ipse_a\":0.264345") && j.Contains("\"ket_luan\":\"CanhBao\""), j);
        // số gõ theo µA có phần lẻ: cột in ra cộng lại vẫn đúng bằng dòng TỔNG
        d = Mau(); d[0].Iq = "35,125"; d[1].Iq = "58,999"; d[1].SlBao = "7";
        List<string[]> h = Tinh(d).So.Bang[0].Hang;
        for (int c = 5; c <= 6; c++)
        {
            double tong = 0; for (int i = 0; i + 1 < h.Count; i++) tong += SoVn.DocSoNhap(h[i][c]);
            k.SoTuyetDoi("AQ-IN cột " + (c - 4) + " cộng tay = TỔNG in", tong, SoVn.DocSoNhap(h[h.Count - 1][c]), 1e-9);
        }
    }

    /// Hai dòng cuối bảng KẾT QUẢ là thứ nằm lại trên bản vẽ: màu và lý do phải của đúng kết luận chung, không phải của riêng phép kiểm dung lượng.
    static void KetLuan(ThuKiem k, string ca, KqAcQuy q, string acQuy, string ketLuan, MucDat muc)
    {
        BangKq b = q.So.Bang[1]; int n = b.Hang.Count;
        k.Dung("AQ-KL " + ca, Dong(b.Hang[n - 2]) == acQuy && Dong(b.Hang[n - 1]) == ketLuan && b.MucHang[n - 1] == muc && q.So.KetLuan() == muc && b.MucHang[n - 2] == Kiem(q, "Dung lượng ắc quy").Muc,
            Dong(b.Hang[n - 2]) + " / " + Dong(b.Hang[n - 1]) + " / " + b.MucHang[n - 1]);
    }

    static void PhepKiem(ThuKiem k)
    {
        k.Chu("AQ-K C_chọn = 8,206: so với số in ra 8,21 ⇒ KHÔNG ĐẠT", Muc(Tinh(Mau(), "AQ_C_CHON", "8,206"), "Dung lượng ắc quy"), "KhongDat");
        k.Chu("AQ-K C_chọn = 8,21 ⇒ ĐẠT", Muc(Tinh(Mau(), "AQ_C_CHON", "8,21"), "Dung lượng ắc quy"), "Dat");
        k.Chu("AQ-K C_chọn = 8,2 < 8,20568 ⇒ KHÔNG ĐẠT", Muc(Tinh(Mau(), "AQ_C_CHON", "8,2"), "Dung lượng ắc quy"), "KhongDat");
        KqAcQuy q = Tinh(Mau());
        k.Chu("AQ-K chưa nhập ắc quy ⇒ CẢNH BÁO", Muc(q, "Dung lượng ắc quy"), "CanhBao");
        k.Chua("AQ-K chưa nhập ắc quy: ghi trị số cần", Kiem(q, "Dung lượng ắc quy").GhiChu, "≥ 8,21 Ah");
        k.Chu("AQ-K chưa nhập dòng nạp ⇒ thông tin", Muc(q, "Dòng nạp của tủ"), "ThongTin");
        k.Chua("AQ-K dòng nạp cần ≥ 0,134 A", Kiem(q, "Dòng nạp của tủ").GhiChu, "≥ 0,134 A");
        k.Chua("AQ-K dòng nguồn cần ≥ 0,237 A, nói thêm dòng lúc báo cháy", Kiem(q, NGUON).GhiChu, "≥ 0,237 A; lúc báo cháy hệ thống cần IA = 4,081 A");
        k.Chu("AQ-K I_nạp 0,13 < 0,1332 ⇒ KHÔNG ĐẠT", Muc(Tinh(Mau(), "AQ_I_NAP", "0,13"), "Dòng nạp của tủ"), "KhongDat");
        k.Chu("AQ-K I_nạp 0,2 ⇒ ĐẠT", Muc(Tinh(Mau(), "AQ_I_NAP", "0,2"), "Dòng nạp của tủ"), "Dat");
        k.Chu("AQ-K I_nguồn 0,2 < 0,2367 ⇒ KHÔNG ĐẠT", Muc(Tinh(Mau(), "AQ_I_NGUON", "0,2"), NGUON), "KhongDat");
        KqAcQuy n1 = Tinh(Mau(), "AQ_C_CHON", "9", "AQ_I_NGUON", "1");
        k.Dung("AQ-K I_nguồn 1 A: đủ lúc tĩnh, thiếu lúc báo cháy (IA = 4,081) ⇒ CẢNH BÁO chung", Muc(n1, NGUON) == "Dat" && Muc(n1, NGUON_CHAY) == "CanhBao" && n1.So.KetLuan() == MucDat.CanhBao, Muc(n1, NGUON) + Muc(n1, NGUON_CHAY) + n1.So.KetLuan());
        n1 = Tinh(Mau(), "AQ_C_CHON", "9", "AQ_I_NGUON", "4,081");
        k.Dung("AQ-K I_nguồn = IA ⇒ ĐẠT, không cảnh báo", Muc(n1, NGUON_CHAY) == "(không có)" && n1.So.KetLuan() == MucDat.Dat, Muc(n1, NGUON_CHAY) + n1.So.KetLuan());
        k.Chu("AQ-K I_nguồn chưa nhập ⇒ không có phép kiểm lúc báo cháy", Muc(q, NGUON_CHAY), "(không có)");
        KetLuan(k, "đủ mọi số", Tinh(Mau(), "AQ_C_CHON", "9", "AQ_I_NAP", "0,2", "AQ_I_NGUON", "5"), "Ắc quy chọn|9|Ah|C_chọn ≥ C20", "Kết luận|ĐẠT||các phép kiểm đã nhập số đều đạt", MucDat.Dat);
        KetLuan(k, "chưa chọn ắc quy", q, "Ắc quy chọn|chưa chọn||C_chọn ≥ C20", "Kết luận|CẢNH BÁO||Dung lượng ắc quy", MucDat.CanhBao);
        KetLuan(k, "ắc quy đủ mà TQ 12 h, dòng nạp thiếu", Tinh(Mau(), "AQ_TQ", "12", "AQ_C_CHON", "100", "AQ_I_NAP", "0,1"), "Ắc quy chọn|100|Ah|C_chọn ≥ C20", "Kết luận|KHÔNG ĐẠT||Thời gian thường trực; Dòng nạp của tủ", MucDat.KhongDat);
        k.Chu("AQ-K C20 = 6,653465 (TQ = 12 h): cần ghi 6,66, không làm tròn gần nhất", Kiem(Tinh(Mau(), "AQ_TQ", "12"), "Dung lượng ắc quy").DieuKien, "C_chọn ≥ C20 = 6,66 Ah");
        k.Chu("AQ-K TQ = 12 h ⇒ KHÔNG ĐẠT", Muc(Tinh(Mau(), "AQ_TQ", "12", "AQ_C_CHON", "100"), "Thời gian thường trực"), "KhongDat");
        k.Chu("AQ-K TA = 0,25 h ⇒ KHÔNG ĐẠT", Muc(Tinh(Mau(), "AQ_TA", "0,25", "AQ_C_CHON", "100"), "Thời gian báo cháy"), "KhongDat");
        k.Chu("AQ-K Fc = 1,5 ⇒ CẢNH BÁO", Muc(Tinh(Mau(), "AQ_FC", "1,5"), "Hệ số giảm dung lượng"), "CanhBao");
        k.Chu("AQ-K Fc = 2 không báo", Muc(q, "Hệ số giảm dung lượng"), "(không có)");
        k.Chu("AQ-K hai tủ trong vùng quét ⇒ CẢNH BÁO", Muc(PhienAcQuy.Tinh(Mau(), Ts(), 2, ""), "Số tủ trung tâm trong vùng quét"), "CanhBao");
        List<TbAcQuy> nham = Mau(); nham[0].Iq = "35000"; nham[0].Ia = "0,04"; // gõ đảo đơn vị
        k.Chu("AQ-K Ia < Iq ⇒ CẢNH BÁO đơn vị", Muc(Tinh(nham), "Đơn vị dòng điện"), "CanhBao");
        k.Chu("AQ-K bảng mẫu: không báo đơn vị", Muc(q, "Đơn vị dòng điện"), "(không có)");
        foreach (string[] c in new string[][] { new string[] { "0,035", "40", "CanhBao" }, new string[] { "35", "0,04", "CanhBao" }, new string[] { "0", "0,0145", "CanhBao" }, new string[] { "0", "0", "(không có)" },
            new string[] { "0", "0,5", "CanhBao" }, new string[] { "0", "1", "(không có)" }, new string[] { "5000", "4", "CanhBao" }, new string[] { "5000", "5", "(không có)" }, new string[] { "50", "0,1", "(không có)" }, new string[] { "50", "0,05", "(không có)" }, new string[] { "50", "0,06", "CanhBao" } })
        {
            nham = Mau(); nham[0].Iq = c[0]; nham[0].Ia = c[1];
            KqAcQuy r = Tinh(nham); PhepKiem dv = Kiem(r, "Đơn vị dòng điện");
            k.Dung("AQ-K Iq " + c[0] + " µA, Ia " + c[1] + " mA: đơn vị " + c[2], Muc(r, "Đơn vị dòng điện") == c[2] && (dv == null || dv.GiaTri == "Đầu báo nhiệt"), Muc(r, "Đơn vị dòng điện") + (dv == null ? "" : dv.GiaTri));
        }
        foreach (string[] c in new string[][] { new string[] { "0", "0" }, new string[] { "0,1", "0,5" }, new string[] { "100", "0,5" } })
        {
            KqAcQuy r = Tinh(new List<TbAcQuy>(), "AQ_IQ_TU", c[0], "AQ_IA_TU", c[1], "AQ_C_CHON", "7"); PhepKiem dv = Kiem(r, "Đơn vị dòng điện");
            k.Dung("AQ-K dòng tủ " + c[0] + " / " + c[1] + " mA ⇒ CẢNH BÁO, nêu tủ", dv != null && dv.Muc == MucDat.CanhBao && dv.GiaTri == "Tủ trung tâm", dv == null ? "(không có)" : dv.GiaTri);
        }
        KqAcQuy ta1 = Tinh(Mau(), "AQ_TA", "1");
        k.So("AQ TA = 1 h vào C20", ta1.C20, 1.25 * (0.103481 * 24 + 2 * 4.081 * 1), TOL);
        k.So("AQ TA = 1 h KHÔNG đổi IC (C.2 cố định 0,5 h)", ta1.Ic, 1.25 * (0.103481 * 5 + 4.081 * 0.5) / 24, TOL);
    }

    static void ONhap(ThuKiem k)
    {
        double x;
        k.Dung("AQ-O \"35 µA\" (dấu micro)", PhienAcQuy.DocIq("35 \u00B5A", out x) == "" && x == 35);
        k.Dung("AQ-O \"35 μA\" (chữ mu Hy Lạp)", PhienAcQuy.DocIq("35 \u03BCA", out x) == "" && x == 35);
        k.Dung("AQ-O \"35uA\"", PhienAcQuy.DocIq("35uA", out x) == "" && x == 35);
        k.Dung("AQ-O \"1.200\" = 1200", PhienAcQuy.DocIq("1.200", out x) == "" && x == 1200);
        k.Dung("AQ-O Iq ghi mA ⇒ từ chối", PhienAcQuy.DocIq("0,035 mA", out x) != "" && double.IsNaN(x));
        k.Dung("AQ-O Ia ghi µA ⇒ từ chối", PhienAcQuy.DocIa("40 \u00B5A", out x) != "" && double.IsNaN(x));
        k.Dung("AQ-O Ia \"14,5mA\"", PhienAcQuy.DocIa("14,5mA", out x) == "" && x == 14.5);
        k.Dung("AQ-O trống ⇒ thiếu, không coi là 0", PhienAcQuy.DocIa("", out x) != "" && double.IsNaN(x));
        k.Dung("AQ-O \"-5\" ⇒ từ chối", PhienAcQuy.DocIa("-5", out x) != "");
        k.Dung("AQ-O \"0\" đọc được", PhienAcQuy.DocIq("0", out x) == "" && x == 0);
        k.Dung("AQ-O số lượng \"2,5\" ⇒ từ chối", PhienAcQuy.DocSl("2,5", out x) != "" && double.IsNaN(x));
        foreach (string s in new string[] { "5x20", "24 + 12", "1e3", "\u22125", "-5", "1.000.001", "abc", "" }) k.Dung("AQ-O số lượng \"" + s + "\" ⇒ từ chối, có lý do", PhienAcQuy.DocSl(s, out x) != "" && double.IsNaN(x), x.ToString());
        k.Dung("AQ-O số lượng \"1.200\", \"59 cái\"", PhienAcQuy.DocSl("1.200", out x) == "" && x == 1200 && PhienAcQuy.DocSl("59 cái", out x) == "" && x == 59);
        k.Chua("AQ-O Iq \"-5\": nói số âm", PhienAcQuy.DocIq("-5", out x), "là số âm");
        k.Dung("AQ-O trần gõ nhầm đơn vị: Iq 1 A, Ia 100 A", PhienAcQuy.DocIq("1.000.000", out x) == "" && PhienAcQuy.DocIq("1.000.001", out x).Contains("quá lớn") && PhienAcQuy.DocIa("100.000", out x) == "" && PhienAcQuy.DocIa("100.001", out x).Contains("quá lớn") && double.IsNaN(x));
        foreach (string[] c in new string[][] { new string[] { "AQ_C_CHON", "12V 7Ah" }, new string[] { "AQ_C_CHON", "7200" }, new string[] { "AQ_I_NAP", "500 mA" }, new string[] { "AQ_I_NAP", "500" }, new string[] { "AQ_I_NGUON", "24V 0,2A" },
            new string[] { "AQ_IQ_TU", "0,1 A" }, new string[] { "AQ_IA_TU", "0,5 A" }, new string[] { "AQ_TA", "30 phút" }, new string[] { "AQ_TA", "30" }, new string[] { "AQ_TQ", "" }, new string[] { "AQ_IQ_PHU", "" } })
        {
            KqAcQuy r = Tinh(Mau(), c[0], c[1]);
            k.Dung("AQ-O " + c[0] + " = \"" + c[1] + "\" ⇒ chặn, nêu tên ô", r.So == null && r.Loi.Count == 1 && r.Loi[0].Contains(c[0]), string.Join("; ", r.Loi.ToArray()));
        }

        List<TbAcQuy> thieu = Mau(); thieu[1].Ia = "";
        KqAcQuy q = Tinh(thieu);
        k.Dung("AQ-L thiếu Ia ⇒ không ra số", q.Loi.Count == 1 && double.IsNaN(q.C20) && q.So == null, q.Loi.Count + " lỗi");
        k.Chu("AQ-L nêu đúng thiết bị thiếu", q.Loi[0], "Đầu báo khói: thiếu dòng báo cháy Ia.");
        thieu[1].Iq = "";
        k.Chu("AQ-L thiếu cả hai dòng: một câu", Tinh(thieu).Loi[0], "Đầu báo khói: thiếu dòng tĩnh Iq, dòng báo cháy Ia.");
        thieu = Mau(); thieu.Add(T("", "", "", "10000", "500"));
        q = Tinh(thieu);
        k.Dung("AQ-L dòng tay chỉ gõ dòng điện, quên tên và số lượng ⇒ chặn, không bỏ qua im lặng", q.So == null && q.Loi.Count == 1 && q.Loi[0].StartsWith("(chưa đặt tên): số lượng thiếu"), string.Join("; ", q.Loi.ToArray()));
        q = PhienAcQuy.Tinh(Mau(), PhienAcQuy.TaoMacDinh(), 1, "");
        k.Dung("AQ-L chưa nhập dòng tủ ⇒ chặn, nêu cả hai", q.Loi.Count == 2 && q.Loi[0].Contains("AQ_IQ_TU") && q.Loi[1].Contains("AQ_IA_TU"), string.Join("; ", q.Loi.ToArray()));
        k.Dung("AQ-L Fc = 0,5 ngoài miền ⇒ chặn", Tinh(Mau(), "AQ_FC", "0,5").Loi.Count == 1);
        List<TbAcQuy> hu = Mau(); hu[2].Sl = "abc";
        k.Dung("AQ-L số lượng hỏng ⇒ chặn", Tinh(hu).Loi.Count == 1);
        List<TbAcQuy> khong = Mau(); khong.Add(T("", "", "", "", "")); khong.Add(T("BC_LUA", "Đầu báo lửa", "0", "", ""));
        k.So("AQ-L dòng trống và số lượng 0 không chặn, không đổi số", Tinh(khong).C20, 8.20568, TOL);
    }

    static void MotPhanBaoDong(ThuKiem k)
    {
        List<TbAcQuy> d = Mau(); d[0].SlBao = "20";
        KqAcQuy q = Tinh(d);
        // 39 đầu nhiệt không báo động vẫn ăn dòng tĩnh 35 µA
        k.So("AQ n_b = 20 / 59: IA", q.Ia, (4081 - 39 * 40.0 + 39 * 35 / 1000.0) / 1000, TOL);
        k.So("AQ n_b không đổi IQ", q.Iq, 0.103481, TOL);
        k.Chu("AQ n_b < n ⇒ CẢNH BÁO toàn tải", Muc(q, "Phụ tải toàn tải"), "CanhBao");
        d[0].SlBao = "60";
        k.Dung("AQ n_b > n ⇒ chặn", Tinh(d).Loi.Count == 1);
        d[0].SlBao = "vài cái";
        k.Dung("AQ n_b không đọc được ⇒ chặn, nêu ô", Tinh(d).Loi.Count == 1 && Tinh(d).Loi[0].StartsWith("Đầu báo nhiệt: số báo động"), string.Join("; ", Tinh(d).Loi.ToArray()));
        d[0].SlBao = "59";
        k.Chu("AQ n_b = n không báo", Muc(Tinh(d), "Phụ tải toàn tải"), "(không có)");
        d[0].SlBao = "0";
        k.So("AQ n_b = 0: cả loại chỉ ăn dòng tĩnh", Tinh(d).Ia, (4081 - 59 * 40.0 + 59 * 35 / 1000.0) / 1000, TOL);
    }

    static void QuetLai(ThuKiem k)
    {
        PhienAcQuy.Tb.Clear(); PhienAcQuy.BanVe = "";
        PhienAcQuy.Tb.Add(T("", "gõ trước khi quét", "1", "0", "0"));
        PhienAcQuy.DatQuet("a.dwg", new List<TbAcQuy>(), 0);
        k.Dung("AQ-Q quét lần đầu giữ dòng gõ trước đó", PhienAcQuy.Tb.Count == 1);
        PhienAcQuy.Tb.Clear();
        PhienAcQuy.DatQuet("a.dwg", new List<TbAcQuy>(new TbAcQuy[] { T("BC_KHOI", "Đầu báo khói", "10", "", ""), T("BC_NHIET", "Đầu báo nhiệt", "5", "", "") }), 1);
        PhienAcQuy.Tb[0].Iq = "59"; PhienAcQuy.Tb[0].Ia = "40"; PhienAcQuy.Tb[0].SlBao = "4"; PhienAcQuy.Tb[1].SlBao = "2";
        PhienAcQuy.Tb.Add(T("", "Bộ quay số", "1", "10", "100"));
        PhienAcQuy.DatQuet("a.dwg", new List<TbAcQuy>(new TbAcQuy[] { T("BC_KHOI", "Đầu báo khói", "12", "", ""), T("BC_NHIET", "Đầu báo nhiệt", "5", "", "") }), 1);
        k.Dung("AQ-Q quét lại: đủ 3 dòng, giữ dòng gõ tay", PhienAcQuy.Tb.Count == 3 && PhienAcQuy.Tb[2].Ten == "Bộ quay số");
        k.Dung("AQ-Q số lượng mới, giữ Iq Ia", PhienAcQuy.Tb[0].Sl == "12" && PhienAcQuy.Tb[0].Iq == "59" && PhienAcQuy.Tb[0].Ia == "40");
        k.Dung("AQ-Q số lượng đổi ⇒ bỏ số báo động cũ, có báo", PhienAcQuy.Tb[0].SlBao == "" && PhienAcQuy.Tb[1].SlBao == "2" && LuuY().Contains("Đầu báo khói: bỏ số báo động 4 vì số lượng đổi từ 10 thành 12"), LuuY());
        k.Dung("AQ-Q số đếm đổi mà còn dòng gõ tay ⇒ nhắc vùng của tủ khác", LuuY().Contains("Giữ từ lần quét trước: tên tủ \"Tủ trung tâm báo cháy\", dòng của tủ, phụ trợ, ắc quy đã chọn, 1 dòng thêm tay"), LuuY());
        PhienAcQuy.Tb.Add(T("", "", " ", "", ""));
        PhienAcQuy.DatQuet("a.dwg", new List<TbAcQuy>(new TbAcQuy[] { T("BC_KHOI", "Đầu báo khói", "12", "", ""), T("BC_NHIET", "Đầu báo nhiệt", "5", "", "") }), 1);
        k.Dung("AQ-Q quét lại không đổi: bỏ dòng trống, không lưu ý", PhienAcQuy.Tb.Count == 3 && PhienAcQuy.LuuY.Count == 0, PhienAcQuy.Tb.Count + LuuY());
        Dat(PhienAcQuy.DamBaoThamSo(), "AQ_C_CHON", "9"); Dat(PhienAcQuy.Ts, "AQ_TEN", "Tủ tầng 1");
        PhienAcQuy.DatQuet("a.dwg", new List<TbAcQuy>(new TbAcQuy[] { T("BC_KHOI", "Đầu báo khói", "12", "", "") }), 1);
        k.Dung("AQ-Q quét vùng tủ thứ hai cùng bản vẽ: nêu tên tủ, số còn giữ", LuuY().Contains("tên tủ \"Tủ tầng 1\"") && LuuY().Contains("Vùng của tủ khác thì sửa lại"), LuuY());
        k.Dung("AQ-Q cùng bản vẽ, khác hoa thường", !PhienAcQuy.KhacBanVe("A.DWG") && PhienAcQuy.KhacBanVe("b.dwg"));
        PhienAcQuy.DatQuet("b.dwg", new List<TbAcQuy>(new TbAcQuy[] { T("BC_KHOI", "Đầu báo khói", "3", "", "") }), 1);
        k.Dung("AQ-Q bản vẽ khác: bỏ dòng gõ tay, Iq Ia cũ, ắc quy đã chọn", PhienAcQuy.Tb.Count == 1 && PhienAcQuy.Tb[0].Iq == ""
            && PhienAcQuy.Tim(PhienAcQuy.DamBaoThamSo(), "AQ_C_CHON").GiaTri == "");
        k.Dung("  và nói đã bỏ số của bản vẽ nào", PhienAcQuy.LuuY.Count == 1 && LuuY().Contains("Đã bỏ số liệu gõ tay của a.dwg"), LuuY());
        // số lượng sửa tay, dòng xoá tay, dòng điện nhớ sẵn: không việc nào im lặng
        Quet("c.dwg", T("BC_NHIET", "Đầu báo nhiệt", "59", "", ""));
        k.Dung("AQ-Q quét đầu bản vẽ mới: không lưu ý gì", PhienAcQuy.LuuY.Count == 0, LuuY());
        PhienAcQuy.Tb[0].Sl = "65"; PhienAcQuy.Tb[0].SlBao = "10"; PhienAcQuy.Tb[0].Ten = "Đầu báo nhiệt hãng A";
        Quet("c.dwg", T("BC_NHIET", "Đầu báo nhiệt", "59", "", ""));
        k.Dung("AQ-Q sửa tay 59 thành 65, quét lại vẫn đếm 59: giữ 65, số báo động, tên sửa tay", PhienAcQuy.Tb[0].Sl == "65" && PhienAcQuy.Tb[0].SlBao == "10" && PhienAcQuy.Tb[0].Ten == "Đầu báo nhiệt hãng A" && PhienAcQuy.LuuY.Count == 0, PhienAcQuy.Tb[0].Sl + LuuY());
        Quet("c.dwg", T("BC_NHIET", "Đầu báo nhiệt", "60", "", ""));
        k.Dung("AQ-Q đếm ra 60: thay 65 bằng 60, bỏ số báo động, báo đủ ba số", PhienAcQuy.Tb[0].Sl == "60" && PhienAcQuy.Tb[0].SlBao == "" && LuuY().Contains("sửa tay 65 thay bằng số đếm 60 (lần quét trước đếm 59)"), PhienAcQuy.Tb[0].Sl + LuuY());
        Quet("c.dwg", T("BC_NHIET", "Đầu báo nhiệt", "61", "", ""));
        k.Dung("AQ-Q không sửa tay: theo bản vẽ, không báo", PhienAcQuy.Tb[0].Sl == "61" && PhienAcQuy.LuuY.Count == 0, PhienAcQuy.Tb[0].Sl + LuuY());
        PhienAcQuy.Tb[0].Sl = "abc";
        Quet("c.dwg", T("BC_NHIET", "Đầu báo nhiệt", "61", "", ""));
        k.Dung("AQ-Q số lượng gõ hỏng: quét lại lấy số đếm", PhienAcQuy.Tb[0].Sl == "61" && PhienAcQuy.LuuY.Count == 0, PhienAcQuy.Tb[0].Sl + LuuY());
        PhienAcQuy.Tb.Clear();
        Quet("c.dwg", T("BC_NHIET", "Đầu báo nhiệt", "61", "", ""));
        k.Dung("AQ-Q dòng đã xoá: thêm lại và báo", PhienAcQuy.Tb.Count == 1 && LuuY().Contains("Đầu báo nhiệt: dòng đã xoá được thêm lại"), LuuY());
        PhienAcQuy.Tb[0].SlBao = "7";
        Quet("c.dwg", T("BC_KHOI", "Đầu báo khói", "24", "59", "40"));
        k.Dung("AQ-Q loại mới có dòng điện nhớ sẵn, loại cũ hết trong vùng quét: báo cả hai", PhienAcQuy.Tb.Count == 1 && PhienAcQuy.LuuY.Count == 2
            && LuuY().Contains("đã bỏ dòng: Đầu báo nhiệt (61, báo động 7).") && LuuY().Contains("gõ lại: Đầu báo khói"), LuuY());
        Quet("c.dwg", T("BC_KHOI", "Đầu báo khói", "24", "59", "40"));
        k.Dung("AQ-Q quét lại y nguyên: hết lưu ý", PhienAcQuy.LuuY.Count == 0, LuuY());
        Quet("d.dwg", T("BC_KHOI", "Đầu báo khói", "5", "", ""));
        k.Dung("AQ-Q bản vẽ khác cũng có đầu báo khói: không báo nhầm là dòng đã xoá", PhienAcQuy.Tb.Count == 1 && PhienAcQuy.LuuY.Count == 0, LuuY());
        // hồ sơ "Theo bản vẽ" nói rõ chỗ khác bản vẽ
        Quet("e.dwg", T("BC_NHIET", "Đầu báo nhiệt", "59", "35", "40"), T("BC_KHOI", "Đầu báo khói", "24", "59", "40"));
        Dat(PhienAcQuy.DamBaoThamSo(), "AQ_IQ_TU", "100"); Dat(PhienAcQuy.Ts, "AQ_IA_TU", "100");
        k.Dung("AQ-Q số theo đúng bản vẽ: thuyết minh không thêm ghi chú", GhiChu() == GhiChu(PhienAcQuy.Tinh(PhienAcQuy.Tb, PhienAcQuy.Ts, 1, "e.dwg")) && PhienAcQuy.Tinh().So.CheDo == "Theo bản vẽ", GhiChu());
        PhienAcQuy.Tb[0].Sl = "65"; PhienAcQuy.Tb.RemoveAt(1); PhienAcQuy.Tb.Add(T("", "Bộ quay số", "1", "10000", "100")); PhienAcQuy.Tb.Add(T("", "", "", "", ""));
        k.Dung("AQ-Q sửa số lượng, xoá dòng, thêm dòng: thuyết minh kể đủ", GhiChu().Contains("Số lượng sửa tay khác bản vẽ: Đầu báo nhiệt 65 (bản vẽ đếm 59); BC_KHOI đã xoá dòng (bản vẽ đếm 24).")
            && GhiChu().Contains("Dòng thêm tay, không có trên bản vẽ: Bộ quay số (1)."), GhiChu());
        PhienAcQuy.Tb.Clear(); PhienAcQuy.Ts.Clear(); PhienAcQuy.BanVe = "";
    }
    static string GhiChu() { return GhiChu(PhienAcQuy.Tinh()); }
    static string GhiChu(KqAcQuy q) { return q.So == null ? string.Join("; ", q.Loi.ToArray()) : string.Join(" | ", q.So.GhiChu.ToArray()); }
    static void Quet(string banVe, params TbAcQuy[] d) { PhienAcQuy.DatQuet(banVe, new List<TbAcQuy>(d), 1); }
    static string LuuY() { return " | " + string.Join(" | ", PhienAcQuy.LuuY.ToArray()); }

    static void TriThuc(ThuKiem k)
    {
        string f = TimDuLieu.FileTriThuc(PhienAcQuy.TRI_THUC);
        if (!k.Dung("AQ-MD có " + PhienAcQuy.TRI_THUC, f != null)) return;
        string html = MdHtml.DoiThan(File.ReadAllText(f, System.Text.Encoding.UTF8));
        List<string> thieu = new List<string>(PhienAcQuy.MA_LUOI);
        foreach (ThamSo t in PhienAcQuy.TaoMacDinh()) thieu.Add(t.Ma);
        thieu.RemoveAll(delegate(string m) { return html.Contains("id=\"r-" + ChuVn.Slug(m) + "\""); });
        k.Dung("AQ-MD mọi mã có dòng trong bảng mục 3 (nút ?)", thieu.Count == 0, string.Join(", ", thieu.ToArray()));
        foreach (ThamSo t in PhienAcQuy.TaoMacDinh())
        {
            if (t.GiaTriMacDinh.Length == 0 || t.Ma == "AQ_TEN") continue;
            string md = File.ReadAllText(f, System.Text.Encoding.UTF8);
            int i = md.IndexOf("| `" + t.Ma + "` |", StringComparison.Ordinal);
            string[] o = md.Substring(i, md.IndexOf('\n', i) - i).Split('|');
            k.Chu("AQ-MD mặc định " + t.Ma + " trong trợ giúp = trong mã", o[6].Trim(), t.GiaTriMacDinh);
        }
    }
}
