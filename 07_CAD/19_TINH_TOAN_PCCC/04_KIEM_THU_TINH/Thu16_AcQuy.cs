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

    public static void Chay(ThuKiem k)
    {
        k.NguyenVan("AQ-JSON", DocJson.Doc(TimDuLieu.FileDuLieu(PhienAcQuy.DU_LIEU)), 8);
        ViDuTay(k);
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
        foreach (string[] h in q.So.Bang[1].Hang) if (h[0] == "Dung lượng ắc quy C20") k.Chu("AQ bảng KẾT QUẢ in số làm tròn lên, như phép kiểm", h[2], "8,21");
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
        k.Chua("AQ-K dòng nguồn cần ≥ 0,237 A", Kiem(q, "Dòng ra của bộ nguồn chính").GhiChu, "≥ 0,237 A");
        k.Chu("AQ-K I_nạp 0,13 < 0,1332 ⇒ KHÔNG ĐẠT", Muc(Tinh(Mau(), "AQ_I_NAP", "0,13"), "Dòng nạp của tủ"), "KhongDat");
        k.Chu("AQ-K I_nạp 0,2 ⇒ ĐẠT", Muc(Tinh(Mau(), "AQ_I_NAP", "0,2"), "Dòng nạp của tủ"), "Dat");
        k.Chu("AQ-K I_nguồn 0,2 < 0,2367 ⇒ KHÔNG ĐẠT", Muc(Tinh(Mau(), "AQ_I_NGUON", "0,2"), "Dòng ra của bộ nguồn chính"), "KhongDat");
        k.Chu("AQ-K TQ = 12 h ⇒ KHÔNG ĐẠT", Muc(Tinh(Mau(), "AQ_TQ", "12", "AQ_C_CHON", "100"), "Thời gian thường trực"), "KhongDat");
        k.Chu("AQ-K TA = 0,25 h ⇒ KHÔNG ĐẠT", Muc(Tinh(Mau(), "AQ_TA", "0,25", "AQ_C_CHON", "100"), "Thời gian báo cháy"), "KhongDat");
        k.Chu("AQ-K Fc = 1,5 ⇒ CẢNH BÁO", Muc(Tinh(Mau(), "AQ_FC", "1,5"), "Hệ số giảm dung lượng"), "CanhBao");
        k.Chu("AQ-K Fc = 2 không báo", Muc(q, "Hệ số giảm dung lượng"), "(không có)");
        k.Chu("AQ-K hai tủ trong vùng quét ⇒ CẢNH BÁO", Muc(PhienAcQuy.Tinh(Mau(), Ts(), 2, ""), "Số tủ trung tâm trong vùng quét"), "CanhBao");
        List<TbAcQuy> nham = Mau(); nham[0].Iq = "35000"; nham[0].Ia = "0,04"; // gõ đảo đơn vị
        k.Chu("AQ-K Ia < Iq ⇒ CẢNH BÁO đơn vị", Muc(Tinh(nham), "Đơn vị dòng điện"), "CanhBao");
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

        List<TbAcQuy> thieu = Mau(); thieu[1].Ia = "";
        KqAcQuy q = Tinh(thieu);
        k.Dung("AQ-L thiếu Ia ⇒ không ra số", q.Loi.Count == 1 && double.IsNaN(q.C20) && q.So == null, q.Loi.Count + " lỗi");
        k.Chua("AQ-L nêu đúng thiết bị thiếu", q.Loi[0], "Đầu báo khói: dòng báo cháy Ia thiếu");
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
        k.Dung("AQ-Q số lượng đổi ⇒ bỏ số báo động cũ", PhienAcQuy.Tb[0].SlBao == "" && PhienAcQuy.Tb[1].SlBao == "2");
        PhienAcQuy.Tim(PhienAcQuy.DamBaoThamSo(), "AQ_C_CHON").GiaTri = "9";
        k.Dung("AQ-Q cùng bản vẽ, khác hoa thường", !PhienAcQuy.KhacBanVe("A.DWG") && PhienAcQuy.KhacBanVe("b.dwg"));
        PhienAcQuy.DatQuet("b.dwg", new List<TbAcQuy>(new TbAcQuy[] { T("BC_KHOI", "Đầu báo khói", "3", "", "") }), 1);
        k.Dung("AQ-Q bản vẽ khác: bỏ dòng gõ tay, Iq Ia cũ, ắc quy đã chọn", PhienAcQuy.Tb.Count == 1 && PhienAcQuy.Tb[0].Iq == ""
            && PhienAcQuy.Tim(PhienAcQuy.DamBaoThamSo(), "AQ_C_CHON").GiaTri == "");
        // số lượng sửa tay, dòng xoá tay, dòng điện nhớ sẵn: không việc nào im lặng
        Quet("c.dwg", T("BC_NHIET", "Đầu báo nhiệt", "59", "", ""));
        k.Dung("AQ-Q quét đầu bản vẽ mới: không lưu ý gì", PhienAcQuy.LuuY.Count == 0, LuuY());
        PhienAcQuy.Tb[0].Sl = "65"; PhienAcQuy.Tb[0].SlBao = "10";
        Quet("c.dwg", T("BC_NHIET", "Đầu báo nhiệt", "59", "", ""));
        k.Dung("AQ-Q sửa tay 59 thành 65, quét lại vẫn đếm 59: giữ 65 và số báo động", PhienAcQuy.Tb[0].Sl == "65" && PhienAcQuy.Tb[0].SlBao == "10" && PhienAcQuy.LuuY.Count == 0, PhienAcQuy.Tb[0].Sl + LuuY());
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
        Quet("c.dwg", T("BC_KHOI", "Đầu báo khói", "24", "59", "40"));
        k.Dung("AQ-Q loại mới có dòng điện nhớ sẵn, loại cũ hết trong vùng quét: báo cả hai", PhienAcQuy.Tb.Count == 1 && PhienAcQuy.LuuY.Count == 2
            && LuuY().Contains("đã bỏ dòng: Đầu báo nhiệt") && LuuY().Contains("gõ lại: Đầu báo khói"), LuuY());
        Quet("c.dwg", T("BC_KHOI", "Đầu báo khói", "24", "59", "40"));
        k.Dung("AQ-Q quét lại y nguyên: hết lưu ý", PhienAcQuy.LuuY.Count == 0, LuuY());
        Quet("d.dwg", T("BC_KHOI", "Đầu báo khói", "5", "", ""));
        k.Dung("AQ-Q bản vẽ khác cũng có đầu báo khói: không báo nhầm là dòng đã xoá", PhienAcQuy.Tb.Count == 1 && PhienAcQuy.LuuY.Count == 0, LuuY());
        PhienAcQuy.Tb.Clear(); PhienAcQuy.Ts.Clear(); PhienAcQuy.BanVe = "";
    }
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
