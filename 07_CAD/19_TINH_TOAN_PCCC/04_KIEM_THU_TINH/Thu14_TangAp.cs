// Thu14_TangAp.cs — phép tính 14 (tăng áp – bù khí): bốn đáp số của bảng tính mẫu, ví dụ tay mục 7 của 01_TRI_THUC_TINH/14_TANG_AP_BU_KHI.md, phép kiểm mục 5,
// ống và cột áp, bù khí, đọc ô, quét lại, lấy số từ phép tính 13, sơ đồ, dữ liệu JSON, mọi mã TA_* có dòng ở bảng mục 3 (đích nút ?).
using System;
using System.Collections.Generic;
using System.IO;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.TangAp;

public class Thu14_TangAp
{
    public static void Chay(ThuKiem k)
    {
        k.NguyenVan("TA-JSON", DocJson.Doc(TimDuLieu.FileDuLieu(PhienTangAp.DU_LIEU)), 60);
        foreach (LoaiHe l in Enum.GetValues(typeof(LoaiHe))) k.CoMien("TA-O " + l, ThamSoTa.Tao(l, "X"));
        Xoa();
        Mau(k); ThangN2(k); Gieng(k); Dem(k); HaiCanh(k); Bu(k); Nhiet(k); Ong(k); GoDe(k); Tang(k); ONhap(k); Soat(k); QuetLai(k); TuHutKhoi(k); SoDo(k); TriThuc(k);
        Xoa();
    }

    static void Xoa() { PhienTangAp.He.Clear(); PhienTangAp.LuuY.Clear(); PhienTangAp.BanVe = ""; }
    static CuaTa C(string ten, string loai, string tang, string rong, string cao, string mo, string sl, string slMo)
    {
        CuaTa c = new CuaTa(); c.Ten = ten; c.Loai = loai; c.Tang = tang; c.Rong = rong; c.Cao = cao; c.Mo = mo; c.Sl = sl; c.SlMo = slMo; return c;
    }
    static HeTa He(LoaiHe loai, string[] o, params CuaTa[] cua)
    {
        HeTa h = PhienTangAp.TaoHe(loai, "HT", "");
        for (int i = 0; o != null && i + 1 < o.Length; i += 2) PhienTangAp.Dat(h, o[i], o[i + 1], NguonSo.Nhap);
        h.Cua.AddRange(cua);
        return h;
    }
    static string[] S(params string[] s) { return s; }
    static KqTa Tinh(ThuKiem k, string ca, HeTa h)
    {
        KqTa q = PhienTangAp.TinhHe(h);
        k.Dung(ca + " không lỗi", q.Loi.Count == 0, string.Join("; ", q.Loi.ToArray()));
        return q;
    }
    static PhepKiem Kiem(KqTa q, string ten) { return q.So.Kiem.Find(delegate(PhepKiem p) { return p.Ten == ten; }); }
    static string Muc(KqTa q, string ten) { PhepKiem p = Kiem(q, ten); return p == null ? "(không có)" : p.Muc.ToString(); }
    static BuocTinh Buoc(KqTa q, string dau) { return q.So.Buoc.Find(delegate(BuocTinh b) { return b.Ten.StartsWith(dau, StringComparison.Ordinal); }); }

    /// Bốn đáp số của bảng tính trong hồ sơ mẫu, đúng số vào của nó (khe cửa mở vào 0,02, mở ra 0,01: ngược EN).
    static void Mau(ThuKiem k)
    {
        // I.4: 2·1,3·0,9·2,2 + 12·1,5·0,022·0,83·√30 = 5,148 + 1,800; khe 0,02·6,2/5,6 = 0,0221 ⇒ 0,022
        KqTa q = Tinh(k, "TA-MAU I.4", He(LoaiHe.BuongThang, S("TA_KHE_VAO", "0,02", "TA_KHE_RA", "0,01"), C("Cửa thang", CuaTa.VAO, "1-14", "0,9", "2,2", "Vào", "1", "2")));
        k.Chu("TA-MAU I.4 buồng thang = 6,948 m³/s", SoVn.Viet(q.QA, 3), "6,948");
        k.Chu("TA-MAU I.4 khí qua cửa mở", Buoc(q, "Cách A — khí qua cửa mở").KetQua, "5,148");
        k.Chu("TA-MAU I.4 khí rò", Buoc(q, "Cách A — khí rò").KetQua, "1,8");
        // I.1: 1·2·2 + 26·1,5·0,06·0,83·√30 = 4 + 10,64
        q = Tinh(k, "TA-MAU I.1", He(LoaiHe.GiengThang, null, C("Cửa tầng", CuaTa.THANG_MAY, "1-27", "1", "2", "", "1", "")));
        k.Chu("TA-MAU I.1 giếng thang = 14,64 m³/s, máy tự mở cửa tầng 1", SoVn.Viet(q.QA, 2), "14,64");
        // I.2: 0,827·√30·(14·0,02 + 27·0,06) = 8,606
        q = Tinh(k, "TA-MAU I.2", He(LoaiHe.KhoangDem, S("TA_KHE_VAO", "0,02", "TA_KHE_RA", "0,01"), C("Cửa vào", CuaTa.VAO, "", "0,8", "2", "Vào", "14", ""), C("Thang máy", CuaTa.THANG_MAY, "", "1", "2", "", "27", "")));
        k.Chu("TA-MAU I.2 phòng đệm = 8,606 m³/s", SoVn.Viet(q.QA, 3), "8,606");
        // Cửa WC rộng hơn không được thay cửa lối vào thang (D.11): 1,3·0,85·2,1 = 2,3205; rò cửa WC 0,02·6,2/5,6 = 0,0221 ⇒ 0,022: 0,83·√20·0,022 = 0,08166
        q = Tinh(k, "TA cửa phòng phụ", He(LoaiHe.KhoangDem, S("TA_KIEU", ThamSoTa.KIEU[1].Ten), C("Cửa từ hành lang", CuaTa.VAO, "", "0,85", "2,1", "Vào", "1", ""), C("Cửa sang WC", CuaTa.PHU, "", "1", "2,1", "Ra", "1", "")));
        k.So("TA khoang đệm N2: vận tốc tính ở cửa hành lang, cửa WC chỉ rò", q.Q13, 2.3205 + 0.0816625, 1e-6);
        // I.3: 0,827·√30·(2·0,02 + 2·0,01) = 0,272
        q = Tinh(k, "TA-MAU I.3", He(LoaiHe.KhoangDem, S("TA_KHE_VAO", "0,02", "TA_KHE_RA", "0,01"), C("Cửa vào", CuaTa.VAO, "", "0,8", "2", "Vào", "2", ""), C("Cửa ra", CuaTa.VAO, "", "0,8", "2", "Ra", "2", "")));
        k.Chu("TA-MAU I.3 phòng đệm hầm = 0,272 m³/s", SoVn.Viet(q.QA, 3), "0,272");
        // 1,3·1,6 + 0,83·√20·(0,06 − 0,01) = 2,08 + 0,18559
        k.So("TA-MAU I.3 không đủ 1,3 m/s: Q dùng nâng lên", q.QChon, 2.2655936, 1e-6);
        k.Dung("TA-MAU I.3 có ghi chú nâng Q", string.Join("", q.So.GhiChu.ToArray()).Contains("Cách A chỉ ra 0,272 m³/s, chưa đủ 1,3 m/s"), string.Join("", q.So.GhiChu.ToArray()));
    }

    static CuaTa[] Cua14() { return new CuaTa[] { C("Cửa hành lang", CuaTa.VAO, "1-14", "0,9", "2,2", "Ra", "1", ""), C("Cửa ra ngoài", CuaTa.NGOAI, "1", "1,2", "2,2", "Ra", "1", "") }; }

    static void ThangN2(ThuKiem k)
    {
        // khe: 0,02·6,2/5,6 ⇒ 0,022; 0,02·6,8/5,6 = 0,0243 ⇒ 0,024. √20 = 4,472136, √30 = 5,477226
        KqTa q = Tinh(k, "TA-N2", He(LoaiHe.BuongThang, null, Cua14()));
        // A: 1,3·(1,98 + 2,64) + 1,5·0,83·√30·13·0,022 = 6,006 + 1,950276
        k.So("TA-N2 cách A, máy mở tầng cháy + cửa ngoài", q.QA, 7.956276, 1e-6);
        // B1: 0,83·√20·(1,98 + 13·0,022 + 0,024) = 8,500189; B2: 0,83·√20·(2,64 + 14·0,022) = 10,942601
        k.Chu("TA-N2 cách B trường hợp 1", Buoc(q, "Cách B — trường hợp 1").KetQua, "8,5");
        k.So("TA-N2 cách B lấy trường hợp lớn hơn", q.QB, 10.942601, 1e-6);
        k.So("TA-N2 mặc định dùng cách A", q.QChon, q.QA, 1e-12);
        k.So("TA-N2 quạt = Q·1,15 làm tròn lên", q.QQuat, 32939, 1e-12);   // 7,956276·1,15·3600 = 32938,98
        // P = (7,95628/(0,83·2,948))² = 3,25160² = 10,57
        k.SoTuyetDoi("TA-N2 áp dư khi cửa mở", q.PMo, 10.5729, 1e-3);
        k.Chu("TA-N2 cách A không giữ 20 Pa: CẢNH BÁO", Muc(q, "Áp dư khi cửa mở"), "CanhBao");
        // van: Q quạt 9,149722; rò 0,83·0,332·√50 = 1,948504; chia 0,83·√50 = 5,868986 ⇒ 1,22700
        k.SoTuyetDoi("TA-N2 van xả áp", q.AVan, 1.227, 0.0011);
        // lực: 50·1,98·0,9/(2·0,84) = 53,04 (cửa trong danh sách mở ra ⇒ không xét); thử riêng ở hàm
        k.SoTuyetDoi("TA lực mở cửa A.26", CongThucTa.LucMo(0, 50, 0.9, 2.2, 0.06), 53.035714, 1e-6);
        k.Chu("TA-N2 cửa mở ra: không xét lực", Muc(q, "Lực mở cửa"), "(không có)");
        q = Tinh(k, "TA-N2 B", He(LoaiHe.BuongThang, S("TA_CACH", ThamSoTa.CACH[1]), Cua14()));
        k.So("TA-N2 chọn cách B", q.QChon, 10.942601, 1e-6);
        k.Chu("TA-N2 cách B giữ 20 Pa", Muc(q, "Áp dư khi cửa mở"), "Dat");
        k.Dung("TA-N2 bảng kết quả có cả hai cách", q.So.Bang.Exists(delegate(BangKq b) { return b.Ten.StartsWith("KẾT QUẢ") && b.Hang[0][1] == "7,956" && b.Hang[1][1] == "10,943"; }));
        q = Tinh(k, "TA-N2 tầng cháy gõ", He(LoaiHe.BuongThang, S("TA_TCHAY", "3"), C("Cửa đôi", CuaTa.VAO, "2", "1,6", "2,2", "Ra", "1", ""), C("Cửa đơn", CuaTa.VAO, "3-5", "0,9", "2,2", "Ra", "1", "")));
        k.Chua("TA-N2 tầng cháy theo ô gõ", Buoc(q, "Cách B — trường hợp 1").Ten, "tầng 3");
        k.Chu("TA-N2 thiếu cửa ra ngoài: CẢNH BÁO", Muc(q, "Cửa ra ngoài trời"), "CanhBao");
        q = PhienTangAp.TinhHe(He(LoaiHe.BuongThang, S("TA_TCHAY", "9"), Cua14()[1], C("Cửa", CuaTa.VAO, "2", "0,9", "2,2", "Ra", "1", "")));
        k.Dung("TA-N2 tầng cháy không có cửa ⇒ lỗi", q.Loi.Count == 1 && q.Loi[0].Contains("Tầng cháy \"9\""), string.Join("; ", q.Loi.ToArray()));
        k.Chua("TA-N2 tầng cháy gõ một khoảng ⇒ lỗi", string.Join("", PhienTangAp.TinhHe(He(LoaiHe.BuongThang, S("TA_TCHAY", "2-5"), Cua14())).Loi.ToArray()), "phải là một tầng");
        // nối tiếp: (1/0,022² + 1/0,022²)^(−1/2) = 0,022/√2 = 0,015556 ⇒ 0,0156
        CuaTa c = C("Cửa", CuaTa.VAO, "1", "0,9", "2,2", "Ra", "1", ""); c.KheSau = "0,022";
        k.So("TA khe nối tiếp", Tinh(k, "TA nối tiếp", He(LoaiHe.BuongThang, null, c)).Cua[0].Ae, 0.0156, 1e-12);
    }

    static void Gieng(ThuKiem k)
    {
        CuaTa c = C("Cửa tầng", CuaTa.THANG_MAY, "B1, 1-26", "1", "2", "", "1", "");
        KqTa q = Tinh(k, "TA-GT", He(LoaiHe.GiengThang, null, c));
        // 0,83·√20·(2 + 26·0,06) = 3,711873·3,56
        k.So("TA-GT cách B", q.QB, 13.214268, 1e-6);
        k.Dung("TA-GT một chỗ cấp ở đầu giếng", q.TangMieng.Count == 1 && q.TangMieng[0] == "26");
        q = Tinh(k, "TA-GT không có tầng 1", He(LoaiHe.GiengThang, null, C("Cửa tầng", CuaTa.THANG_MAY, "3-9", "1", "2", "", "1", "")));
        k.Chua("TA-GT máy lấy tầng thấp nhất, có báo", string.Join("", q.So.GhiChu.ToArray()), "máy lấy tầng 3 làm tầng dừng chính");
    }

    static CuaTa[] CuaDem(string tang) { return new CuaTa[] { C("Cửa hành lang", CuaTa.VAO, tang, "0,9", "2,1", "Vào", "1", ""), C("Cửa thang", CuaTa.VAO, tang, "0,9", "2,1", "Ra", "1", "") }; }

    static void Dem(ThuKiem k)
    {
        // khe: 0,01·6/5,6 = 0,0107 ⇒ 0,011; 0,02·6/5,6 = 0,0214 ⇒ 0,021
        KqTa q = Tinh(k, "TA-KD", He(LoaiHe.KhoangDem, null, CuaDem("2-10")));
        k.So("TA-KD cách A = 0,827·0,032·√30", q.QA, 0.144949, 1e-6);
        // 1,3·1,89 + 0,83·0,021·√20 = 2,457 + 0,077949
        k.So("TA-KD theo 1,3 m/s", q.Q13, 2.534949, 1e-6);
        k.So("TA-KD cách B = lớn hơn của cửa đóng, 1,3 m/s", q.QB, 2.534949, 1e-6);
        k.So("TA-KD chỉ cấp một tầng cháy", q.QChon, 2.534949, 1e-6);
        k.Chu("TA-KD vận tốc đạt", Muc(q, "Vận tốc qua cửa mở") + " " + Kiem(q, "Vận tốc qua cửa mở").GiaTri, "Dat 1,3 m/s");
        k.Dung("TA-KD bảng từng tầng", q.So.Bang.Exists(delegate(BangKq b) { return b.Ten.StartsWith("TỪNG TẦNG") && b.Hang.Count == 9 && b.Hang[0][0] == "TẦNG 10"; }));
        q = Tinh(k, "TA-KD 2 tầng", He(LoaiHe.KhoangDem, S("TA_NTC", "2"), CuaDem("2-10")));
        k.So("TA-KD cấp hai tầng cùng lúc", q.QChon, 2 * 2.534949, 1e-6);
        q = Tinh(k, "TA-KD thang máy chữa cháy", He(LoaiHe.KhoangDem, S("TA_KIEU", ThamSoTa.KIEU[2].Ten), CuaDem("2-10")));
        k.So("TA-KD D.10 b không đòi 1,3 m/s: cách B chỉ cửa đóng 0,83·0,032·√30", q.QB, 0.145475, 1e-6);
        k.Chu("  và không kiểm vận tốc", Muc(q, "Vận tốc qua cửa mở"), "(không có)");
        k.Chua("  van EI 120", Kiem(q, "Van ngăn cháy thường đóng trên nhánh").DieuKien, "EI 120");
        q = Tinh(k, "TA-KD gõ quạt nhỏ", He(LoaiHe.KhoangDem, S("TA_Q", "9000"), CuaDem("2-10")));
        // (9000/3600/1,15 − 0,077949)/1,89 = 1,11
        k.SoTuyetDoi("TA-KD vận tốc khi quạt gõ đè 9.000", q.VMo, 1.10898, 1e-4);
        k.Dung("  KHÔNG ĐẠT vận tốc và lưu lượng", Muc(q, "Vận tốc qua cửa mở") == "KhongDat" && Muc(q, "Lưu lượng quạt") == "KhongDat");
        k.Chu("TA-KD ΔP 60 Pa ngoài 20 – 50", Muc(Tinh(k, "TA-KD 60", He(LoaiHe.KhoangDem, S("TA_DP", "60"), CuaDem("2"))), "Áp dư tính toán khi cửa đóng"), "KhongDat");
        q = Tinh(k, "TA-KD lực", He(LoaiHe.KhoangDem, S("TA_FDC", "60"), CuaDem("2")));
        // 60 + 50·1,89·0,9/(2·0,84) = 60 + 50,625
        k.Chu("TA-KD lực mở cửa 110,7 N > 100: CẢNH BÁO", Muc(q, "Lực mở cửa") + " " + Kiem(q, "Lực mở cửa").GiaTri, "CanhBao 110,7 N");
    }

    static void HaiCanh(ThuKiem k)
    {
        foreach (string[] t in new string[][] { S("", "3,36"), S("0,9", "2,1"), S("1,2", "3,36") })
        {
            CuaTa c = C("Cửa đôi", CuaTa.VAO, "1", "1,6", "2,1", "Ra", "1", ""); c.Canh = "2"; c.RongCanh = "1";
            KqTa q = Tinh(k, "TA-2C cần " + t[0], He(LoaiHe.BuongThang, S("TA_RONGTN", t[0]), c));
            k.Chu("TA-2C D.12 b, lối thoát cần \"" + t[0] + "\"", SoVn.VietGon(q.Cua[0].SMo, 3), t[1]);
            // khe hai cánh: 0,03·(2·3,7 + 2,1)/9,2 = 0,03098
            k.So("  khe hai cánh", q.Cua[0].Ae, 0.031, 1e-12);
        }
    }

    static void Bu(ThuKiem k)
    {
        // ρk = 353/573, ρa = 353/293 ⇒ La = 20000·293/573 = 10226,88; A = 10226,88/21600 = 0,47347 ⇒ 0,474
        KqTa q = Tinh(k, "TA-BK", He(LoaiHe.BuKhi, S("TA_LH", "20000")));
        k.So("TA-BK Gk", q.Gk, 12321.1169, 1e-7);
        k.So("TA-BK La", q.La, 10226.8761, 1e-7);
        k.So("TA-BK lỗ tự nhiên làm tròn lên", q.ALo, 0.474, 1e-9);
        k.So("TA-BK quạt = La·1,15", q.QQuat, 11761, 1e-9);     // 11760,91
        k.Dung("TA-BK cột áp không cộng áp dư 50 Pa", Math.Abs(q.HCan - q.Tong) <= 0.1);
        q = Tinh(k, "TA-BK 85 %", He(LoaiHe.BuKhi, S("TA_LH", "20000", "TA_TILE", "85", "TA_BUKIEU", ThamSoTa.BU[1], "TA_ALO", "0,35", "TA_YK", "2,5", "TA_YLO", "1", "TA_YHUT", "2,4")));
        k.So("TA-BK tỉ lệ 85 %", q.La, 8692.8447, 1e-7);
        k.Dung("TA-BK bù tự nhiên: không quạt", !q.CoQuat && double.IsNaN(q.QQuat) && q.Dong == null);
        k.Chu("TA-BK 6,9 m/s > 6: KHÔNG ĐẠT", Muc(q, "Vận tốc qua lỗ bù"), "KhongDat");
        k.Chu("TA-BK lỗ dưới lớp khói", Muc(q, "Mép trên lỗ, miệng bù nằm dưới lớp khói"), "Dat");
        k.Chu("TA-BK cách miệng hút 1,4 m < 1,5", Muc(q, "Miệng bù cách miệng hút khói theo phương đứng"), "KhongDat");
        q = Tinh(k, "TA-BK không người", He(LoaiHe.BuKhi, S("TA_LH", "20000", "TA_BUKIEU", ThamSoTa.BU[1], "TA_ALO", "0,3", "TA_NGUOI", "Không")));
        k.Chu("TA-BK người không thoát qua: không áp dụng 6 m/s", Muc(q, "Vận tốc qua lỗ bù"), "ThongTin");
        q = PhienTangAp.TinhHe(He(LoaiHe.BuKhi, null));
        k.Dung("TA-BK thiếu lưu lượng hút ⇒ lỗi (D.1.6)", q.Loi.Count == 1 && q.Loi[0].Contains("Lưu lượng khói hút"), string.Join("; ", q.Loi.ToArray()));
    }

    static void Nhiet(ThuKiem k)
    {
        // (353/283 − 353/298)·9,81 = 0,615927 Pa/m; 14 tầng 3,6 m: ±13·3,6/2 = ±23,4 m ⇒ 30 ± 14,41
        KqTa q = Tinh(k, "TA-T", He(LoaiHe.BuongThang, S("TA_TNGOAI", "10", "TA_TTRONG", "25"), Cua14()));
        k.SoTuyetDoi("TA-T tầng dưới cùng", q.PMin, 15.5873, 1e-3);
        k.SoTuyetDoi("TA-T tầng trên cùng", q.PMax, 44.4127, 1e-3);
        k.Chu("TA-T dưới 20 Pa: CẢNH BÁO", Muc(q, "Áp dư các tầng khi xét nhiệt độ"), "CanhBao");
        BangKq b = q.So.Bang.Find(delegate(BangKq x) { return x.Ten.StartsWith("ÁP DƯ TỪNG TẦNG"); });
        k.Chu("TA-T trong ấm hơn ngoài: áp dư tăng theo cao độ", b.Hang[0][0] + " " + b.Hang[0][2], "TẦNG 14 44,4");
        q = Tinh(k, "TA-T trống", He(LoaiHe.BuongThang, S("TA_TNGOAI", "10"), Cua14()));
        k.Dung("TA-T thiếu một nhiệt độ: không xét, có ghi rõ", double.IsNaN(q.PMin) && string.Join("", q.So.GhiChu.ToArray()).Contains("Không xét chênh áp theo tầng do nhiệt độ"));
    }

    static void Ong(ThuKiem k)
    {
        KqTa q = Tinh(k, "TA-ONG", He(LoaiHe.KhoangDem, S("TA_CO", "600x600", "TA_CRE", "0"), CuaDem("1-9")));
        // Q quạt = 2,534949·1,15·3600 = 10494,7 ⇒ 10495; V = 8,098 m/s trong 600x600
        k.So("TA-ONG Q", q.QQuat, 10495, 1e-12);
        k.So("TA-ONG vận tốc trục", q.VTruc, 8.1, 1e-9);
        // khoang đệm: chỉ miệng xa nhất mở nên cả trục mang đủ Q, dài 9·3,6 m
        List<DongCotAp> truc = q.Dong.FindAll(delegate(DongCotAp d) { return d.Ten.StartsWith("Trục đứng"); });
        k.Dung("TA-ONG khoang đệm: trục một đoạn 32,4 m", truc.Count == 1 && Math.Abs(truc[0].L - 32.4) < 1e-9);
        // Darcy tính lại: Dh 600; Re = 66,4·600·8,0980; f' = 0,11(0,09/600 + 68/Re)^0,25; R = 1000 f/Dh·1,204V²/2
        double v = 10495.0 / 3600 / 0.36, f = 0.11 * Math.Pow(0.09 / 600 + 68 / (66.4 * 600 * v), 0.25); if (f < 0.018) f = 0.85 * f + 0.0028;
        k.So("TA-ONG ma sát trục = Darcy tính tay", truc[0].U, 1000 * f / 600 * 1.204 * v * v / 2 * 32.4, 1e-9);
        double tong = 0; foreach (DongCotAp d in q.Dong) tong += d.U;
        k.SoTuyetDoi("TA-ONG H = 1,1·ΣΔP + 50", q.HCan, 1.1 * tong + 50, 0.1);
        k.Dung("TA-ONG H chọn bội 50 Pa, không nhỏ hơn H cần", q.HChon % 50 == 0 && q.HChon >= q.HCan && q.HChon < q.HCan + 50);
        // buồng thang: chia đều cho 14 miệng, đoạn cuối trục còn Q/14
        q = Tinh(k, "TA-ONG thang", He(LoaiHe.BuongThang, null, Cua14()));
        k.Dung("TA-ONG buồng thang: 14 miệng, đoạn cuối Q/14", q.QTruc.Count == 14 && Math.Abs(q.QTruc[13] - 32939.0 / 14) < 1e-6 && Math.Abs(q.QTruc[0] - 32939) < 1e-6 && q.TangMieng[0] == "14");
        k.Dung("TA-ONG vận tốc trong miền", q.VTruc <= 12 && q.VMieng <= 6, q.VTruc + " " + q.VMieng);
        q = Tinh(k, "TA-ONG quạt dưới", He(LoaiHe.BuongThang, S("TA_QUAT", "Dưới cùng"), Cua14()));
        k.Dung("TA-ONG quạt dưới cùng: miệng gần nhất ở tầng 1", q.TangMieng[0] == "1");
        q = Tinh(k, "TA-ONG H gõ", He(LoaiHe.KhoangDem, S("TA_H", "100"), CuaDem("1-9")));
        k.Chu("TA-ONG H gõ 100 Pa: KHÔNG ĐẠT", Muc(q, "Cột áp quạt"), "KhongDat");
        k.Dung("TA-ONG số tạm tính được đánh dấu", q.Dong.Exists(delegate(DongCotAp d) { return d.Tam && d.Ten == "Louver lấy gió"; }));
    }

    static void GoDe(ThuKiem k)
    {
        KqTa q = Tinh(k, "TA-VAN", He(LoaiHe.BuongThang, S("TA_AVAN", "1,3"), Cua14()));
        k.Chu("TA-VAN van 1,3 m² giữ dưới 50 Pa", Muc(q, "Áp dư khi mọi cửa đóng"), "Dat");
        q = Tinh(k, "TA-VAN nhỏ", He(LoaiHe.BuongThang, S("TA_AVAN", "1"), Cua14()));
        // [9,149722/(0,83·1,332)]² = 68,5
        k.Chua("TA-VAN van 1 m²: 68,5 Pa", Kiem(q, "Áp dư khi mọi cửa đóng").GiaTri, "68,5 Pa");
        k.Chu("  KHÔNG ĐẠT", Muc(q, "Áp dư khi mọi cửa đóng"), "KhongDat");
        k.Chu("TA lấy gió cách xả khói 4 m < 5", Muc(Tinh(k, "TA-LG", He(LoaiHe.BuongThang, S("TA_KCLAY", "4"), Cua14())), "Cửa lấy gió cách cửa xả khói"), "KhongDat");
    }

    static void Tang(ThuKiem k)
    {
        foreach (string[] t in new string[][] { S("1-3", "1 2 3"), S("tầng 4,5,6", "4 5 6"), S("B2-2", "B2 B1 1 2"), S("hầm 1; T3", "B1 3"), S("Tầng trệt", "TẦNG TRỆT"), S("", ""), S("5, 5", "5"), S("B1-B3", "B3 B2 B1") })
        {
            string loi;
            k.Chu("TA-TANG \"" + t[0] + "\"", string.Join(" ", TangTa.Doc(t[0], out loi).ToArray()) + loi, t[1]);
        }
        string l; TangTa.Doc("1-900", out l);
        k.Dung("TA-TANG 1-900 bị báo", l.Length > 0);
        List<string> d = new List<string>(S("MÁI", "2", "B1", "TẦNG TRỆT", "10", "B2")); TangTa.Xep(d);
        k.Chu("TA-TANG xếp dưới lên", string.Join(" ", d.ToArray()), "B2 B1 TẦNG TRỆT 2 10 MÁI");
    }

    static void ONhap(ThuKiem k)
    {
        KqTa q = PhienTangAp.TinhHe(He(LoaiHe.BuongThang, S("TA_DP", "30 kg", "TA_CO", "sáu trăm"), C("Cửa A", CuaTa.VAO, "1", "900", "2,2", "Vào", "1", ""), C("Cửa B", "lạ", "1", "", "2,2", "Lên", "1,5", "")));
        string s = string.Join("\n", q.Loi.ToArray());
        foreach (string c in S("Áp dư khi cửa đóng", "Cỡ trục đứng", "Cửa A: rộng \"900\" ngoài miền", "Cửa B: thiếu rộng", "loại cửa \"lạ\"", "chiều mở \"Lên\"", "số cửa mỗi tầng \"1,5\" không phải số nguyên")) k.Chua("TA-LOI " + c, s, c);
        k.Dung("TA-LOI có lỗi thì không ra số", double.IsNaN(q.QA) && double.IsNaN(q.QQuat));
        k.Dung("TA-LOI hệ không có cửa", PhienTangAp.TinhHe(He(LoaiHe.BuongThang, null)).Loi.Count == 1);
        k.Chua("TA-LOI mở nhiều hơn có", string.Join("", PhienTangAp.TinhHe(He(LoaiHe.BuongThang, null, C("Cửa", CuaTa.VAO, "1-2", "0,9", "2,2", "Vào", "1", "3"))).Loi.ToArray()), "số cửa mở 3 lớn hơn số cửa 2");
        k.Chua("TA-LOI xoá trống ô có mặc định", string.Join("", PhienTangAp.TinhHe(He(LoaiHe.BuongThang, S("TA_DP", ""), Cua14())).Loi.ToArray()), "Thiếu Áp dư khi cửa đóng");
        q = Tinh(k, "TA-O chiều mở trống", He(LoaiHe.BuongThang, null, C("Cửa", CuaTa.VAO, "1", "0,8", "2", "", "1", "")));
        k.Dung("TA-O chiều mở trống: khe lớn hơn, có báo", Math.Abs(q.Cua[0].Ae - 0.02) < 1e-12 && string.Join("", q.So.GhiChu.ToArray()).Contains("Không rõ chiều mở"));
    }

    static string TinhKl(HeTa h) { BangKq b = PhienTangAp.TinhHe(h).So.Bang.Find(delegate(BangKq x) { return x.Ten.StartsWith("KẾT QUẢ"); }); return b.Hang[b.Hang.Count - 1][1]; }
    // lỗi bắt được khi soát lại lõi cùng bộ đối chứng
    static void Soat(ThuKiem k)
    {
        // số in ra không được nhảy qua ngưỡng: van 1,2265 m² ⇒ [9,149722/(0,83·1,5585)]² = 50,03 Pa
        KqTa q = Tinh(k, "TA-S van hụt", He(LoaiHe.BuongThang, S("TA_AVAN", "1,2265"), Cua14()));
        k.Chu("TA-S 50,03 Pa không làm tròn thành 50 rồi ĐẠT", Muc(q, "Áp dư khi mọi cửa đóng") + " " + Kiem(q, "Áp dư khi mọi cửa đóng").GiaTri, "KhongDat 50,1 Pa với van 1,2265 m²");
        // thay số trong thuyết minh phải bấm lại ra đúng kết quả: 7,95628·1,15·3.600 = 32.938,99; miệng 350x350 = 0,1225 m²
        q = Tinh(k, "TA-S thay số", He(LoaiHe.BuongThang, null, Cua14()));
        k.Chua("TA-S thay số lưu lượng quạt", Buoc(q, "Lưu lượng quạt").ThaySo, "7,95628·(1 + 0 + 0,15)·3.600");
        k.Chua("TA-S thay số diện tích miệng", Buoc(q, "Vận tốc qua miệng cấp 350x350").ThaySo, "3.600·0,1225");
        // hệ chưa có số nào để kiểm thì không được ghi ĐẠT
        k.Chu("TA-S bù tự nhiên chưa chọn lỗ: kết luận", TinhKl(He(LoaiHe.BuKhi, S("TA_LH", "20000", "TA_BUKIEU", ThamSoTa.BU[1]))), "Thông tin");
        // khoang đệm: cột Số cửa mở là của MỘT tầng
        CuaTa[] d = CuaDem("2-4"); d[0].SlMo = "3";
        k.Chua("TA-S khoang đệm gõ 3 cửa mở, mỗi tầng 1 cửa ⇒ lỗi", string.Join("", PhienTangAp.TinhHe(He(LoaiHe.KhoangDem, null, d)).Loi.ToArray()), "số cửa mở 3 lớn hơn số cửa 1");
        d = CuaDem("2-4"); d[0].SlMo = "0";
        k.Chua("TA-S khoang đệm gõ 0 cửa mở: nói đúng lý do", Kiem(Tinh(k, "TA-S mở 0", He(LoaiHe.KhoangDem, null, d)), "Vận tốc qua cửa mở").GiaTri, "cột Số cửa mở đều là 0");
        // hai tầng cấp cùng lúc, cửa khác cỡ: trục chia đều nên phải lấy 2 x tầng lớn nhất. Cửa 1,2 x 2,1: khe 0,01·6,6/5,6 = 0,0118 ⇒ 0,012;
        // 1,3·2,52 + 0,83·√20·0,021 = 3,276 + 0,077949 = 3,353949
        q = Tinh(k, "TA-S 2 tầng khác cửa", He(LoaiHe.KhoangDem, S("TA_NTC", "2"), C("Cửa rộng", CuaTa.VAO, "1", "1,2", "2,1", "Vào", "1", ""), C("Cửa hẹp", CuaTa.VAO, "2-9", "0,9", "2,1", "Vào", "1", ""), C("Cửa thang", CuaTa.VAO, "1-9", "0,9", "2,1", "Ra", "1", "")));
        k.So("TA-S Q = 2 x tầng lớn nhất", q.QChon, 2 * 3.353949, 1e-6);
        k.Chu("  tầng cửa rộng đủ 1,3 m/s", Muc(q, "Vận tốc qua cửa mở"), "Dat");
        // bảng cửa chỉ khai một tầng điển hình, số tầng gõ ở ô TA_TANG
        q = Tinh(k, "TA-S tầng điển hình", He(LoaiHe.KhoangDem, S("TA_NTC", "2", "TA_TANG", "10"), CuaDem("")));
        k.So("TA-S tầng điển hình, cấp 2 tầng: Q = 2 x một tầng", q.QChon, 2 * 2.534949, 1e-6);
        k.So("  mỗi miệng nhận đủ phần của một tầng", q.QMieng, q.QQuat / 2, 1e-12);
        k.Chu("TA-S cấp 2 tầng mà hệ chỉ có 1 tầng: CẢNH BÁO", Muc(Tinh(k, "TA-S thiếu số tầng", He(LoaiHe.KhoangDem, S("TA_NTC", "2"), CuaDem(""))), "Số tầng cấp cùng lúc"), "CanhBao");
        // chia cho 0: cánh 0,25 m, tay nắm cách mép 0,25 m
        CuaTa c = C("Cửa hẹp", CuaTa.VAO, "1", "0,5", "2", "Vào", "1", ""); c.Canh = "2";
        k.Chua("TA-S tay nắm không nằm trong cánh ⇒ lỗi", string.Join("", PhienTangAp.TinhHe(He(LoaiHe.BuongThang, S("TA_DTAY", "0,25"), c)).Loi.ToArray()), "Tay nắm cách mép 0,25 m phải nhỏ hơn bề rộng cánh 0,25 m");
        // khe nhỏ không được làm tròn thành 0: 0,0005·5/5,6 = 0,000446
        q = Tinh(k, "TA-S khe nhỏ", He(LoaiHe.KhoangDem, S("TA_KHE_VAO", "0,0005"), C("Cửa kín khói", CuaTa.VAO, "", "0,5", "2", "Vào", "1", "")));
        k.So("TA-S khe nhỏ giữ nguyên", q.Cua[0].Ae, 0.0005 * 5 / 5.6, 1e-12);
        q = Tinh(k, "TA-S giếng không ghi tầng", He(LoaiHe.GiengThang, null, C("Cửa tầng", CuaTa.THANG_MAY, "", "1", "2", "", "1", "")));
        k.Chua("TA-S giếng không ghi tầng: báo coi mọi cửa ở tầng dừng chính", string.Join("", q.So.GhiChu.ToArray()), "Bảng cửa không ghi tầng: máy coi mọi cửa đều ở tầng dừng chính và đang mở");
    }

    static HeTa Quet(string khoa, string cao, params CuaTa[] cua)
    {
        HeTa h = PhienTangAp.TaoHe(LoaiHe.BuongThang, "Thang " + khoa, khoa);
        PhienTangAp.Dat(h, "TA_HT", cao, NguonSo.BanVe);
        foreach (CuaTa c in cua) { c.Khoa = c.Ten; h.Cua.Add(c); }
        return h;
    }
    static string LuuY() { return string.Join(" / ", PhienTangAp.LuuY.ToArray()); }
    static CuaTa Q1(string rong) { return C("D1", CuaTa.VAO, "1-5", rong, "2,2", "Vào", "1", ""); }
    static CuaTa Q2() { return C("D2", CuaTa.NGOAI, "1", "1,2", "2,2", "Ra", "1", ""); }

    static void QuetLai(ThuKiem k)
    {
        Xoa();
        PhienTangAp.ThemHe(LoaiHe.BuKhi);
        PhienTangAp.DatQuet("a.dwg", new List<HeTa>(new HeTa[] { Quet("1", "3,6", Q1("0,9"), Q2()), Quet("2", "3,6", Q1("0,9")) }));
        k.Dung("TA-Q hệ thêm tay trước khi quét còn nguyên, không lưu ý", PhienTangAp.He.Count == 3 && PhienTangAp.He[2].Ten() == "BK-01" && PhienTangAp.LuuY.Count == 0, LuuY());
        HeTa h = PhienTangAp.He[0];
        h.Cua[0].Rong = "1"; h.Cua[0].SlMo = "2"; PhienTangAp.Dat(h, "TA_HT", "4", NguonSo.Nhap); PhienTangAp.Dat(h, "TA_DP", "40", NguonSo.Nhap);
        h.Cua.Add(C("Cửa gõ tay", CuaTa.VAO, "1", "0,8", "2", "Vào", "1", ""));
        PhienTangAp.DatQuet("a.dwg", new List<HeTa>(new HeTa[] { Quet("1", "3,6", Q1("0,9"), Q2()), Quet("2", "3,6", Q1("0,9")) }));
        h = PhienTangAp.He[0];
        k.Dung("TA-Q quét lại: ô, cột cửa, cửa gõ tay còn", h.Cua[0].Rong == "1" && h.Cua[0].SlMo == "2" && Hk.Chu(h.Ts, "TA_HT") == "4" && Hk.Chu(h.Ts, "TA_DP") == "40" && h.Cua.Count == 3);
        k.Dung("TA-Q ô gõ khác bản vẽ thì báo", LuuY().Contains("giữ Cao một tầng gõ tay 4, bản vẽ cho 3,6"), LuuY());
        PhienTangAp.DatQuet("A.DWG", new List<HeTa>(new HeTa[] { Quet("1", "4", Q1("1,1"), Q2()), Quet("2", "3,6", Q1("1,2")) }));
        k.Dung("TA-Q bản vẽ đổi rộng cửa: giữ số gõ, báo đủ ba số", PhienTangAp.He[0].Cua[0].Rong == "1" && LuuY().Contains("giữ Rộng (m) gõ tay \"1\", bản vẽ đổi từ \"0,9\" thành \"1,1\""), LuuY());
        k.Chu("TA-Q cửa không sửa tay: theo bản vẽ", PhienTangAp.He[1].Cua[0].Rong, "1,2");
        PhienTangAp.He[0].Cua.RemoveAt(1);
        PhienTangAp.DatQuet("a.dwg", new List<HeTa>(new HeTa[] { Quet("1", "4", Q1("1,1"), Q2()) }));
        k.Dung("TA-Q dòng đã xoá được thêm lại, hệ hết trên bản vẽ bị bỏ, đều báo", PhienTangAp.He.Count == 2 && PhienTangAp.He[0].Cua.Count == 3 && LuuY().Contains("D2: dòng đã xoá được thêm lại") && LuuY().Contains("đã bỏ hệ Thang 2"), LuuY());
        PhienTangAp.DatQuet("b.dwg", new List<HeTa>(new HeTa[] { Quet("1", "3,6", Q1("0,9")) }));
        k.Dung("TA-Q bản vẽ khác: bỏ hết số cũ, có báo", PhienTangAp.He.Count == 1 && PhienTangAp.He[0].Cua[0].Rong == "0,9" && Hk.Chu(PhienTangAp.He[0].Ts, "TA_DP") == "30" && LuuY().Contains("Đã bỏ số liệu gõ tay của a.dwg"), LuuY());
        Xoa();
    }

    static void TuHutKhoi(ThuKiem k)
    {
        Action tra = PhienHutKhoi.Chup();
        PhienHutKhoi.Vung.Clear(); PhienHutKhoi.Ts = new List<ThamSo>(); PhienHutKhoi.BanVe = ""; PhienHutKhoi.HeVung = "";
        HeTa h = He(LoaiHe.BuKhi, null);
        k.Dung("TA-13 chưa có vùng hút khói ⇒ nói lý do", PhienTangAp.LayTuHutKhoi(h).Contains("chưa có vùng"));
        VungHk v = new VungHk { A = 100, Ts = ThamSoHk.TaoVung("Kho", 100) };
        v.Bien.AddRange(new double[][] { new double[] { 0, 0 }, new double[] { 10, 0 }, new double[] { 10, 10 }, new double[] { 0, 10 } });
        PhienHutKhoi.Vung.Add(v);
        k.Chu("TA-13 lấy được", PhienTangAp.LayTuHutKhoi(h), "");
        KqHk q = PhienHutKhoi.Tinh();
        KqTa t = Tinh(k, "TA-13", h);
        // γ = 5 N/m³ (vật cháy rắn) ⇒ ρ = 5/9,81
        k.So("TA-13 khối lượng khói = Q·γ/9,81", t.Gk, q.QQuat * 5 / 9.81, 1e-3);
        PhienTangAp.Dat(h, "TA_LH", "12345", NguonSo.Nhap);
        PhienTangAp.LayTuHutKhoi(h);
        k.Chu("TA-13 số đã gõ thì giữ", Hk.Chu(h.Ts, "TA_LH"), "12345");
        tra();
    }

    static void SoDo(ThuKiem k)
    {
        Xoa();
        PhienTangAp.He.AddRange(new HeTa[] { He(LoaiHe.BuongThang, S("TA_TEN", "Thang bộ N2-1"), Cua14()), He(LoaiHe.KhoangDem, S("TA_TEN", "Đệm thang N3"), CuaDem("B1, 1-14")),
            He(LoaiHe.GiengThang, S("TA_TEN", "Giếng thang máy PCCC"), C("Cửa tầng", CuaTa.THANG_MAY, "1-14", "1", "2", "", "1", "")), He(LoaiHe.BuKhi, S("TA_TEN", "BK-01", "TA_LH", "15000", "TA_TANG", "5", "TA_QUAT", "Dưới cùng", "TA_NMT", "2")),
            He(LoaiHe.BuKhi, S("TA_TEN", "BK-02", "TA_LH", "15000", "TA_BUKIEU", ThamSoTa.BU[1])) });
        KqPhienTa p = PhienTangAp.Tinh();
        k.Dung("TA-SD cả phiên không lỗi", p.Loi.Count == 0, string.Join("; ", p.Loi.ToArray()));
        List<string> chu = p.Hinh.Chu.ConvertAll<string>(delegate(ChuPhang c) { return c.Chu; });
        foreach (string c in S("HẦM 1", "TẦNG 14", "MÁI", "LL: 32.939 M³/H", "VAN XẢ ÁP", "LẤY GIÓ", "LỖ BÙ TỰ NHIÊN")) k.Dung("TA-SD có chữ " + c, chu.Contains(c));
        k.Dung("TA-SD mỗi lớp dùng đều khai", p.Hinh.Net.TrueForAll(delegate(NetPhang n) { return p.Hinh.Lop.ContainsKey(n.Lop); }) && p.Hinh.Chu.TrueForAll(delegate(ChuPhang c) { return p.Hinh.Lop.ContainsKey(c.Lop); }));
        // chữ ngang không đè chữ ngang
        List<string> de = new List<string>();
        List<ChuPhang> ng = p.Hinh.Chu.FindAll(delegate(ChuPhang c) { return c.Goc == 0; });
        for (int i = 0; i < ng.Count; i++) for (int j = 0; j < i; j++)
        {
            double wa = HinhPhang.RongChu(ng[i].Chu, ng[i].Cao), wb = HinhPhang.RongChu(ng[j].Chu, ng[j].Cao), xa = ng[i].U - (ng[i].Can + 1) * wa / 2, xb = ng[j].U - (ng[j].Can + 1) * wb / 2;
            if (Math.Min(xa + wa, xb + wb) - Math.Max(xa, xb) > 0.1 && Math.Abs(ng[i].V - ng[j].V) < (ng[i].Cao + ng[j].Cao) / 2) de.Add(ng[i].Chu + " đè " + ng[j].Chu);
        }
        k.Dung("TA-SD chữ không đè nhau", de.Count == 0, de.Count + ": " + string.Join("; ", de.GetRange(0, Math.Min(4, de.Count)).ToArray()));
        byte[] png = PhienTangAp.Anh(p);
        k.Dung("TA-SD ra PNG", png.Length > 5000 && png[1] == 'P');
        string thu = Environment.GetEnvironmentVariable("THU_ANH");
        PhienTangAp.ThuMucKq = string.IsNullOrEmpty(thu) ? Path.Combine(Path.GetTempPath(), "thu14_" + Guid.NewGuid().ToString("N").Substring(0, 8)) : thu;
        string f = PhienTangAp.GhiThuyetMinh(p), html = File.ReadAllText(f);
        foreach (string c in S("TỔNG HỢP CÁC HỆ", "7,956", "10,943", "data:image/png", "D.14.5", "EN 12101-6")) k.Chua("TA-HTML có " + c, html, c);
        if (string.IsNullOrEmpty(thu)) Directory.Delete(PhienTangAp.ThuMucKq, true); else File.WriteAllBytes(Path.Combine(thu, "so_do_14.png"), png);
        PhienTangAp.ThuMucKq = null;
        string js = PhienTangAp.KqJson(p);
        k.Dung("TA-JSON-KQ đọc lại được", DocJson.Mang(DocJson.Lay(DocJson.Obj(DocJson.DocChuoi(js)), "he")).Length == 5 && js.Contains("\"qb_m3s\":10.942601"), js);
        PhienTangAp.Dat(PhienTangAp.He[1], "TA_TEN", "BK-01", NguonSo.Nhap);
        k.Dung("TA hai hệ cùng tên ⇒ lỗi", PhienTangAp.Tinh().Loi.Exists(delegate(string s) { return s.Contains("Hai hệ cùng tên"); }));
        Xoa();
        k.Dung("TA phiên trống ⇒ lỗi, không ném", PhienTangAp.Tinh().Loi.Count == 1);
    }

    static void TriThuc(ThuKiem k)
    {
        string f = TimDuLieu.FileTriThuc(PhienTangAp.TRI_THUC);
        if (!k.Dung("TA-MD có " + PhienTangAp.TRI_THUC, f != null)) return;
        string md = File.ReadAllText(f, System.Text.Encoding.UTF8), html = MdHtml.DoiThan(md);
        List<string> thieu = new List<string>(PhienTangAp.MA_LUOI), lech = new List<string>();
        foreach (LoaiHe l in Enum.GetValues(typeof(LoaiHe)))
            foreach (ThamSo t in ThamSoTa.Tao(l, "X"))
            {
                if (!thieu.Contains(t.Ma)) thieu.Add(t.Ma);
                int i = md.IndexOf("| `" + t.Ma + "` |", StringComparison.Ordinal);
                if (i < 0 || t.GiaTriMacDinh.Length == 0 || t.Ma == "TA_TEN" || t.LuaChon != null) continue;
                string o = md.Substring(i, md.IndexOf('\n', i) - i).Split('|')[6];
                if (!(" " + o.Replace(";", " ") + " ").Contains(" " + t.GiaTriMacDinh + " ")) lech.Add(t.Ma + ": \"" + o.Trim() + "\" thiếu " + t.GiaTriMacDinh);
            }
        thieu.RemoveAll(delegate(string m) { return html.Contains("id=\"r-" + ChuVn.Slug(m) + "\""); });
        k.Dung("TA-MD mọi mã có dòng trong bảng mục 3 (nút ?)", thieu.Count == 0, string.Join(", ", thieu.ToArray()));
        k.Dung("TA-MD mặc định trong trợ giúp = trong mã", lech.Count == 0, string.Join("; ", lech.ToArray()));
        k.Dung("TA-MD có mục 9 Căn cứ", (MdHtml.LayMuc(md, 9) ?? "").Contains("D.11"));
    }
}
