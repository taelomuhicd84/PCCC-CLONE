// Thu14_TangAp.cs — phép tính 14 (tăng áp – bù khí): bốn đáp số của bảng tính mẫu, ví dụ tay mục 7 của 01_TRI_THUC_TINH/14_TANG_AP_BU_KHI.md, phép kiểm mục 5,
// ống và cột áp, bù khí, đọc ô, quét lại, lấy số từ phép tính 13, sơ đồ, dữ liệu JSON, mọi mã TA_* có dòng ở bảng mục 3 (đích nút ?).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.MoPhong;
using TKPCCC.TinhToan.TangAp;

public class Thu14_TangAp
{
    public static void Chay(ThuKiem k)
    {
        k.NguyenVan("TA-JSON", DocJson.Doc(TimDuLieu.FileDuLieu(PhienTangAp.DU_LIEU)), 60);
        foreach (LoaiHe l in Enum.GetValues(typeof(LoaiHe))) k.CoMien("TA-O " + l, ThamSoTa.Tao(l, "X"));
        Xoa();
        Mau(k); ThangN2(k); Gieng(k); Dem(k); HaiCanh(k); Bu(k); Nhiet(k); Ong(k); GoDe(k); Tang(k); ONhap(k); Soat(k); QuetLai(k); TuHutKhoi(k); SoDo(k); TriThuc(k); SoatHai(k); SoatBa(k); SoatTu(k);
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
    /// Như S, chọn tay cách A: các ca có đáp số tay viết theo cách A (mặc định là cách B từ 26/12/2026).
    static string[] SA(params string[] s) { return s.Concat(S("TA_CACH", ThamSoTa.CACH[0])).ToArray(); }
    static KqTa Tinh(ThuKiem k, string ca, HeTa h)
    {
        KqTa q = PhienTangAp.TinhHe(h);
        k.Dung(ca + " không lỗi", q.Loi.Count == 0, string.Join("; ", q.Loi.ToArray()));
        return q;
    }
    static PhepKiem Kiem(KqTa q, string ten) { return q.So.Kiem.Find(delegate(PhepKiem p) { return p.Ten == ten; }); }
    static string Muc(KqTa q, string ten) { PhepKiem p = Kiem(q, ten); return p == null ? "(không có)" : p.Muc.ToString(); }
    static BangKq Bang(KqTa q, string dau) { return q.So.Bang.Find(delegate(BangKq b) { return b.Ten.StartsWith(dau, StringComparison.Ordinal); }); }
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
        q = Tinh(k, "TA-MAU I.3", He(LoaiHe.KhoangDem, SA("TA_KHE_VAO", "0,02", "TA_KHE_RA", "0,01"), C("Cửa vào", CuaTa.VAO, "", "0,8", "2", "Vào", "2", ""), C("Cửa ra", CuaTa.VAO, "", "0,8", "2", "Ra", "2", "")));
        k.Chu("TA-MAU I.3 phòng đệm hầm = 0,272 m³/s", SoVn.Viet(q.QA, 3), "0,272");
        // 1,3·1,6 + 0,83·√20·(0,06 − 0,01) = 2,08 + 0,18559
        k.So("TA-MAU I.3 không đủ 1,3 m/s: Q dùng nâng lên", q.QChon, 2.2655936, 1e-6);
        k.Dung("TA-MAU I.3 có ghi chú nâng Q", string.Join("", q.So.GhiChu.ToArray()).Contains("Cách A chỉ ra 0,272 m³/s, chưa đủ 1,3 m/s"), string.Join("", q.So.GhiChu.ToArray()));
    }

    static CuaTa[] Cua14() { return new CuaTa[] { C("Cửa hành lang", CuaTa.VAO, "1-14", "0,9", "2,2", "Ra", "1", ""), C("Cửa ra ngoài", CuaTa.NGOAI, "1", "1,2", "2,2", "Ra", "1", "") }; }

    static void ThangN2(ThuKiem k)
    {
        // khe: 0,02·6,2/5,6 ⇒ 0,022; 0,02·6,8/5,6 = 0,0243 ⇒ 0,024. √20 = 4,472136, √30 = 5,477226
        KqTa q = Tinh(k, "TA-N2", He(LoaiHe.BuongThang, SA(), Cua14()));
        // A: 1,3·(1,98 + 2,64) + 1,5·0,83·√30·13·0,022 = 6,006 + 1,950276
        k.So("TA-N2 cách A, máy mở tầng cháy + cửa ngoài", q.QA, 7.956276, 1e-6);
        // B1: 0,83·√20·(1,98 + 13·0,022 + 0,024) = 8,500189; B2: 0,83·√20·(2,64 + 14·0,022) = 10,942601
        k.Chu("TA-N2 cách B trường hợp 1", Buoc(q, "Cách B — trường hợp 1").KetQua, "8,5");
        k.So("TA-N2 cách B lấy trường hợp lớn hơn", q.QB, 10.942601, 1e-6);
        k.So("TA-N2 chọn tay cách A", q.QChon, q.QA, 1e-12);
        k.So("TA-N2 quạt = Q·1,15 làm tròn lên", q.QQuat, 32939, 1e-12);   // 7,956276·1,15·3600 = 32938,98
        // P = (7,95628/(0,83·2,948))² = 3,25160² = 10,57
        k.SoTuyetDoi("TA-N2 áp dư khi cửa mở", q.PMo, 10.5729, 1e-3);
        k.Chu("TA-N2 cách A không giữ 20 Pa: CẢNH BÁO", Muc(q, "Áp dư khi cửa mở"), "CanhBao"); k.Chua("  khuyên chọn cách B", Kiem(q, "Áp dư khi cửa mở").GhiChu, "chọn cách B: 10,943");
        k.Chu("  cách A dùng ô áp dư khi cửa đóng nên có kiểm", Muc(q, "Áp dư tính toán khi cửa đóng"), "Dat"); k.Chua("  có ghi cửa mở do máy chọn", string.Join(" ", q.So.GhiChu.ToArray()), "Cách A, cửa mở do máy chọn");
        // van: Q quạt 9,149722; rò 0,83·0,332·√50 = 1,948504; chia 0,83·√50 = 5,868986 ⇒ 1,22700
        k.SoTuyetDoi("TA-N2 van xả áp", q.AVan, 1.227, 0.0011);
        // lực: 50·1,98·0,9/(2·0,84) = 53,04 (cửa trong danh sách mở ra ⇒ không xét); thử riêng ở hàm
        k.SoTuyetDoi("TA lực mở cửa A.26", CongThucTa.LucMo(0, 50, 0.9, 2.2, 0.06), 53.035714, 1e-6);
        k.Chu("TA-N2 cửa mở ra: không xét lực", Muc(q, "Lực mở cửa"), "(không có)");
        q = Tinh(k, "TA-N2 B", He(LoaiHe.BuongThang, null, Cua14()));       // người dùng chốt 26/12/2026: mặc định là cách B
        k.So("TA-N2 mặc định dùng cách B", q.QChon, 10.942601, 1e-6);
        k.So("TA-N2 B quạt = Q·1,15 làm tròn lên", q.QQuat, 45303, 1e-12);  // 10,942601·1,15·3600 = 45302,37
        k.So("TA-N2 B van xả áp, làm tròn lên", q.AVan, 1.813, 1e-12);      // (12,584167 − 1,948504)/5,868986 = 1,8122
        k.Chua("  bước tính ghi công thức lấy ở đâu", Buoc(q, "Cách B — trường hợp 2").CanCu, "EN 12101-6");
        k.Dung("  không nhắc cửa mở của cách A", !string.Join(" ", q.So.GhiChu.ToArray()).Contains("cửa mở do máy chọn"));
        k.Chua("  van đề xuất: nhắc van phải tự khép", Kiem(q, "Van xả áp").GhiChu, "van tự khép khi áp tụt");
        k.Chua("  dòng Kết luận nói đang tính với van đề xuất", Bang(q, "KẾT QUẢ").Hang.Last()[3], "tính với van xả áp đề xuất");
        k.Dung("  chọn van rồi thì thôi", !Bang(Tinh(k, "TA-N2 B van 2", He(LoaiHe.BuongThang, S("TA_AVAN", "2"), Cua14())), "KẾT QUẢ").Hang.Last()[3].Contains("đề xuất"));
        k.Chu("TA-N2 cách B giữ 20 Pa", Muc(q, "Áp dư khi cửa mở"), "Dat");
        k.Dung("TA-N2 bảng kết quả có cả hai cách", q.So.Bang.Exists(delegate(BangKq b) { return b.Ten.StartsWith("KẾT QUẢ") && b.Hang[0][1] == "7,956" && b.Hang[1][1] == "10,943" && b.Hang[1][3].Contains("đang chọn") && !b.Hang[0][3].Contains("đang chọn"); }));
        // ô Áp dư khi cửa đóng: cách B của thang, giếng không dùng nên không được đổi kết luận
        foreach (string dp in S("15", "60"))
        {
            KqTa qd = Tinh(k, "TA-N2 B ΔP " + dp, He(LoaiHe.BuongThang, S("TA_DP", dp), Cua14()));
            k.Chu("TA-N2 B ΔP " + dp + ": quạt, kết luận như cũ", qd.QQuat + " " + TinhTa.KetLuan(qd) + " " + Muc(qd, "Áp dư tính toán khi cửa đóng"), "45303 Dat (không có)");
        }
        k.Chu("TA tên ô ΔP: thang, giếng ghi (cách A)", string.Join("; ", new LoaiHe[] { LoaiHe.BuongThang, LoaiHe.GiengThang, LoaiHe.KhoangDem }.Select(delegate(LoaiHe l) { return Hk.Tim(PhienTangAp.TaoHe(l, "X", "").Ts, "TA_DP").Ten; }).ToArray()), "Áp dư khi cửa đóng (cách A); Áp dư khi cửa đóng (cách A); Áp dư khi cửa đóng");
        // cách B: cột Số cửa mở không đổi lưu lượng đang dùng, không được kéo kết luận xuống; quạt gõ nhỏ thì không được khuyên "chọn cách B"
        CuaTa[] go = Cua14(); go[0].SlMo = "3"; go[1].SlMo = "0"; KqTa qg = Tinh(k, "TA-N2 B gõ số cửa mở", He(LoaiHe.BuongThang, null, go));
        k.So("TA-N2 B gõ số cửa mở: Q như cũ", qg.QChon, q.QChon, 1e-12); k.Chu("  không báo về cách A", Muc(qg, "Cửa mở ở cách A"), "(không có)");
        k.Chua("  có ghi chú cột đó chỉ dùng cho cách A", string.Join(" ", qg.So.GhiChu.ToArray()), "Cột Số cửa mở chỉ dùng cho cách A"); k.Dung("  không gõ thì không ghi", !string.Join(" ", q.So.GhiChu.ToArray()).Contains("chỉ dùng cho cách A"));
        Func<LoaiHe, string[], CuaTa[], bool> ghi = delegate(LoaiHe l, string[] o, CuaTa[] ds) { return string.Join(" ", Tinh(k, "TA ghi chú cột Số cửa mở", He(l, o, ds)).So.GhiChu.ToArray()).Contains("chỉ dùng cho cách A"); };
        CuaTa[] g1 = Cua14(), g2 = Cua14().Concat(new CuaTa[] { C("Cửa WC", CuaTa.PHU, "2", "0,8", "2", "Ra", "1", "0") }).ToArray(), g3 = Cua14(); g1[1].SlMo = "0"; g3[0].SlMo = "3";
        k.Chu("  ghi chú đó: B gõ 0 ở cửa ngoài, B gõ 0 ở cửa WC, A gõ 3, giếng B gõ 0", ghi(LoaiHe.BuongThang, null, g1) + " " + ghi(LoaiHe.BuongThang, null, g2) + " " + ghi(LoaiHe.BuongThang, SA(), g3) + " " + ghi(LoaiHe.GiengThang, null, new CuaTa[] { C("Cửa tầng", CuaTa.THANG_MAY, "1-9", "1", "2", "", "1", "0") }), "True False False True");
        PhepKiem pq = Kiem(Tinh(k, "TA-N2 B quạt gõ lớn", He(LoaiHe.BuongThang, S("TA_Q", "80000"), Cua14())), "Áp dư khi cửa mở, cận trên");
        k.Chu("TA-N2 B quạt gõ lớn: không bảo soát cột cách B không dùng", pq.Muc + ": " + pq.GhiChu, "CanhBao: Quạt lớn hơn mức cần khi cửa mở: soát ô Lưu lượng quạt gõ đè, ô Dự phòng, hoặc chọn van xả áp.");
        // cửa đôi tính một cánh 0,9 m nên lỗ bằng cửa đơn: tầng có cửa kín hơn mới bất lợi. 0,83·√20·(1,98 + 2·0,033 + 11·0,011) = 8,043628
        CuaTa doi = C("Cửa đôi", CuaTa.VAO, "1-2", "1,8", "2,2", "Ra", "1", ""); doi.Canh = "2";
        k.So("TA-N2 hai tầng bằng lỗ cửa: lấy tầng có cửa kín hơn", Tinh(k, "TA-N2 bằng lỗ", He(LoaiHe.BuongThang, S("TA_RONGTN", "0,9"), doi, C("Cửa đơn", CuaTa.VAO, "3-14", "0,9", "2,2", "Vào", "1", ""))).QB, 8.043628, 1e-6);
        pq = Kiem(Tinh(k, "TA-N2 B quạt gõ nhỏ", He(LoaiHe.BuongThang, S("TA_Q", "30000"), Cua14())), "Áp dư khi cửa mở");
        k.Chu("TA-N2 B quạt gõ nhỏ: câu nhắc nói đúng nguyên nhân", pq.Muc + ": " + pq.GhiChu, "CanhBao: Lưu lượng quạt gõ tay nhỏ hơn mức giữ 20 Pa: tới vùng cần 10,943 m³/s.");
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
        k.So("TA-GT cách B", q.QB, 13.214268, 1e-6); k.So("TA-GT mặc định dùng cách B", q.QChon, q.QB, 1e-12);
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
        k.Dung("TA-KD nhãn cách B dùng chung mọi hệ: không nói 20 Pa khi cửa mở, khoang đệm giữ áp khi cửa ĐÓNG", !ThamSoTa.CACH[1].Contains("20 Pa"), ThamSoTa.CACH[1]);
        k.Chu("  cột cửa mở của bảng CỬA không gắn cách A", Bang(q, "CỬA").Cot[7], "Đang mở (số gõ)"); k.Dung("  cách B không có câu nâng Q của cách A", !string.Join(" ", q.So.GhiChu.ToArray()).Contains("Cách A chỉ ra"));
        k.Chu("TA-KD vận tốc đạt", Muc(q, "Vận tốc qua cửa mở") + " " + Kiem(q, "Vận tốc qua cửa mở").GiaTri, "Dat 1,3 m/s");
        k.Dung("TA-KD bảng từng tầng", q.So.Bang.Exists(delegate(BangKq b) { return b.Ten.StartsWith("TỪNG TẦNG") && b.Hang.Count == 9 && b.Hang[0][0] == "TẦNG 10"; }));
        q = Tinh(k, "TA-KD 2 tầng", He(LoaiHe.KhoangDem, S("TA_NTC", "2"), CuaDem("2-10")));
        k.So("TA-KD cấp hai tầng cùng lúc", q.QChon, 2 * 2.534949, 1e-6);
        q = Tinh(k, "TA-KD thang máy chữa cháy", He(LoaiHe.KhoangDem, S("TA_KIEU", ThamSoTa.KIEU[2].Ten), CuaDem("2-10")));
        k.So("TA-KD D.10 b không đòi 1,3 m/s: cách B chỉ cửa đóng 0,83·0,032·√30", q.QB, 0.145475, 1e-6); k.So("  mặc định dùng cách B", q.QChon, q.QB, 1e-12);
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
        KqTa q = Tinh(k, "TA-T", He(LoaiHe.BuongThang, SA("TA_TNGOAI", "10", "TA_TTRONG", "25"), Cua14()));
        k.SoTuyetDoi("TA-T tầng dưới cùng", q.PMin, 15.5873, 1e-3);
        k.SoTuyetDoi("TA-T tầng trên cùng", q.PMax, 44.4127, 1e-3);
        k.Chu("TA-T dưới 20 Pa: CẢNH BÁO", Muc(q, "Áp dư các tầng khi xét nhiệt độ"), "CanhBao");
        BangKq b = q.So.Bang.Find(delegate(BangKq x) { return x.Ten.StartsWith("ÁP DƯ TỪNG TẦNG"); });
        k.Chu("TA-T trong ấm hơn ngoài: áp dư tăng theo cao độ", b.Hang[0][0] + " " + b.Hang[0][2], "TẦNG 14 44,4");
        const string MO = "Áp dư các tầng khi cửa mở, xét nhiệt độ";
        k.Chu("TA-T cách A cũng xét lúc cửa mở", Muc(q, MO), "CanhBao");
        // Σ 0,83·Aᵢ·√Pᵢ = Q. Hai tầng, mỗi tầng 1 m²: √16 + √25 = 9; tầng dưới áp âm: −√4 + √9 = 1
        k.So("TA cân bằng hai tầng", CongThucTa.CanBang(0.83 * 9, new double[] { 1, 1 }, 9), 16, 1e-9); k.So("TA cân bằng, tầng dưới hút ngược", CongThucTa.CanBang(0.83, new double[] { 1, 1 }, 13), -4, 1e-9);
        // đáp số giải riêng bằng Python. Đặt áp ở giữa trục thì ca dự phòng 21,85 % ra 20,4 Pa: ĐẠT sai
        foreach (string[] t in new string[][] {
            S("35", "26", "0", "", "CanhBao thấp nhất 5,1 Pa ở tầng 14, khi cửa ra ngoài trời mở"), S("35", "26", "21,85", "", "CanhBao thấp nhất 13,4 Pa ở tầng 14, khi cửa ra ngoài trời mở"),
            S("35", "26", "39,1", "", "Dat thấp nhất 21 Pa ở tầng 14, khi cửa ra ngoài trời mở"), S("20", "26", "0", "", "CanhBao thấp nhất 19,5 Pa ở tầng 1, khi cửa ra ngoài trời mở"),
            S("10", "20", "0", "", "CanhBao thấp nhất 15,3 Pa ở tầng 1, khi cửa tầng 14 mở"), S("10", "20", "0", "1", "CanhBao thấp nhất 19,1 Pa ở tầng 1, khi cửa ra ngoài trời mở") })
        {
            q = Tinh(k, "TA-T B", He(LoaiHe.BuongThang, S("TA_TNGOAI", t[0], "TA_TTRONG", t[1], "TA_DUPHONG", t[2], "TA_TCHAY", t[3], "TA_AVAN", "2,1"), Cua14())); PhepKiem p = Kiem(q, MO);
            k.Chu("TA-T cách B, cửa mở, " + t[0] + "/" + t[1] + " °C, dự phòng " + t[2] + " %, tầng cháy \"" + t[3] + "\"", p == null ? "(không có)" : p.Muc + " " + p.GiaTri, t[4]);
            // dự phòng 21,85 %: mọi cửa đóng, van 2,1 m² ⇒ (14,975/(0,83·2,432))² = 55 Pa, hệ đã KHÔNG ĐẠT vì lý do khác
            k.Chu("  kết luận cả hệ", TinhTa.KetLuan(q).ToString(), t[2] == "0" ? "CanhBao" : "KhongDat"); k.Chu("  không xét ô ΔP mà cách B không dùng", Muc(q, "Áp dư các tầng khi xét nhiệt độ"), "(không có)");
            string loi; b = Bang(q, "ÁP DƯ TỪNG TẦNG"); k.SoTuyetDoi("  cộng lại từ bảng ra đúng lưu lượng", b.Cot.Length < 4 ? 0 : b.Hang.Sum(delegate(string[] h) { return 0.83 * SoVn.DocO(h[2], "", out loi) * Math.Sqrt(SoVn.DocO(h[3], "", out loi)); }), q.QVung, 0.05);
        }
        PhepKiem pg = Kiem(Tinh(k, "TA-T giếng", He(LoaiHe.GiengThang, S("TA_TNGOAI", "35", "TA_TTRONG", "26"), C("Cửa tầng", CuaTa.THANG_MAY, "B1, 1-26", "1", "2", "", "1", ""))), MO);
        k.Chu("TA-T giếng 27 tầng: đỉnh giếng áp âm", pg == null ? "(không có)" : pg.Muc + " " + pg.GiaTri, "CanhBao thấp nhất -1,5 Pa ở tầng 26, khi cửa tầng 1 mở");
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
        q = Tinh(k, "TA-ONG thang", He(LoaiHe.BuongThang, SA(), Cua14()));
        k.Dung("TA-ONG buồng thang: 14 miệng, đoạn cuối Q/14", q.QTruc.Count == 14 && Math.Abs(q.QTruc[13] - 32939.0 / 14) < 1e-6 && Math.Abs(q.QTruc[0] - 32939) < 1e-6 && q.TangMieng[0] == "14");
        k.Dung("TA-ONG vận tốc trong miền", q.VTruc <= 12 && q.VMieng <= 6, q.VTruc + " " + q.VMieng);
        q = Tinh(k, "TA-ONG quạt dưới", He(LoaiHe.BuongThang, SA("TA_QUAT", "Dưới cùng"), Cua14()));
        k.Dung("TA-ONG quạt dưới cùng: miệng gần nhất ở tầng 1", q.TangMieng[0] == "1");
        // 14 tầng x 3.000 m³/h, trục 1000x1000, nhánh 300x250: nhánh cuối Qb/Qc = 1, Ab/Ac = 0,075 ⇒ ô mép 0,40 · áp động nhánh 74,32 Pa
        KqTa r = Tinh(k, "TA-RE", He(LoaiHe.BuongThang, S("TA_Q", "42000", "TA_CO", "1000x1000"), Cua14())), r2 = Tinh(k, "TA-RE gõ", He(LoaiHe.BuongThang, S("TA_Q", "42000", "TA_CO", "1000x1000", "TA_CRE", "1"), Cua14()));
        List<DongCotAp> re = r.Dong.FindAll(delegate(DongCotAp d) { return d.Ten == "Rẽ từ trục vào nhánh"; }), th = r.Dong.FindAll(delegate(DongCotAp d) { return d.Ten == "Trục đi thẳng qua chỗ rẽ"; });
        k.Dung("TA-RE SR5-13 theo áp động nhánh", re.Count == 1 && re[0].Co == 0.40 && re[0].Rong == 300 && Math.Abs(re[0].U - 0.4 * 0.602 * Math.Pow(3000 / 3600.0 / 0.075, 2)) < 1e-6, re.Count > 0 ? re[0].Co + " " + re[0].U : "");
        // Qs/Qc = 1/2, 2/3 ⇒ 0,40; 0,17 − 0,14·(0,0667/0,2) = 0,12; theo áp động sau chỗ rẽ
        k.Dung("TA-RE trục đi thẳng qua 13 chỗ rẽ, SR5-5", th.Count == 13 && th[0].Co == 0.40 && Math.Abs(th[0].Q - 3000) < 1e-6 && th[1].Co == 0.12 && Math.Abs(th[1].Q - 6000) < 1e-6, th.Count + "");
        k.Dung("TA-RE gõ đè: chỉ một dòng, áp động trục", !r2.Dong.Exists(delegate(DongCotAp d) { return d.Ten.StartsWith("Trục đi thẳng"); }) && r2.Dong.Find(delegate(DongCotAp d) { return d.Ten == "Rẽ từ trục vào nhánh"; }).Rong == 1000);
        Console.WriteLine("  [so] TA 14 tầng: H cần tra bảng " + r.HCan + ", gõ Co = 1 như trước " + r2.HCan);
        KqTa r3 = Tinh(k, "TA-PK", He(LoaiHe.BuongThang, S("TA_Q", "42000", "TA_CO", "1000x1000", "TA_PK", "CR9-6 x2"), Cua14()));
        k.SoTuyetDoi("TA-PK hai van lửa ở ống ngoài", r3.Tong - r.Tong, 1.1 * 2 * 0.19 * 0.602 * Math.Pow(42000 / 3600.0, 2), 1e-6);
        q = Tinh(k, "TA-ONG H gõ", He(LoaiHe.KhoangDem, S("TA_H", "100"), CuaDem("1-9")));
        k.Chu("TA-ONG H gõ 100 Pa: KHÔNG ĐẠT", Muc(q, "Cột áp quạt"), "KhongDat");
        k.Dung("TA-ONG số tạm tính được đánh dấu", q.Dong.Exists(delegate(DongCotAp d) { return d.Tam && d.Ten == "Louver lấy gió"; }));
    }

    static void GoDe(ThuKiem k)
    {
        KqTa q = Tinh(k, "TA-VAN", He(LoaiHe.BuongThang, SA("TA_AVAN", "1,3"), Cua14()));
        k.Chu("TA-VAN van 1,3 m² giữ dưới 50 Pa", Muc(q, "Áp dư khi mọi cửa đóng"), "Dat");
        q = Tinh(k, "TA-VAN nhỏ", He(LoaiHe.BuongThang, SA("TA_AVAN", "1"), Cua14()));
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
        KqTa q = Tinh(k, "TA-S van hụt", He(LoaiHe.BuongThang, SA("TA_AVAN", "1,2265"), Cua14()));
        k.Chu("TA-S 50,03 Pa không làm tròn thành 50 rồi ĐẠT", Muc(q, "Áp dư khi mọi cửa đóng") + " " + Kiem(q, "Áp dư khi mọi cửa đóng").GiaTri, "KhongDat 37,8 tới 50,1 Pa với van 1,2265 m²");
        // thay số trong thuyết minh phải bấm lại ra đúng kết quả: 7,95628·1,15·3.600 = 32.938,99; miệng 350x350 = 0,1225 m²
        q = Tinh(k, "TA-S thay số", He(LoaiHe.BuongThang, SA(), Cua14()));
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
        // tang_ap gọi cho cửa sổ nhỏ hơn: hệ ngoài cửa sổ có số gõ tay thì giữ, không có thì bỏ như cũ
        h = PhienTangAp.He[0]; string khoa = h.Khoa; PhienTangAp.DatQuet("a.dwg", new List<HeTa>(new HeTa[] { Quet("2", "3,6", Q1("0,9")) }), new string[] { khoa });
        k.Dung("TA-Q hệ ngoài cửa sổ có số gõ: giữ nguyên, có báo", PhienTangAp.He.Contains(h) && Hk.Chu(h.Ts, "TA_DP") == "40" && h.Cua[0].Rong == "1" && LuuY().Contains("ở ngoài cửa sổ"), LuuY());
        PhienTangAp.DatQuet("a.dwg", new List<HeTa>(new HeTa[] { Quet("1", "4", Q1("1,1"), Q2()) }), new string[] { PhienTangAp.He.Find(x => x.Khoa != khoa && x.Khoa != "").Khoa });
        k.Dung("  hệ ngoài cửa sổ không có số gõ: bỏ", PhienTangAp.He.Count == 2 && PhienTangAp.He.Exists(x => x.Khoa == khoa), LuuY());
        HeTa thieu = Quet("1", "4", Q2()); thieu.Cua[0].Khoa = "khác";
        k.Dung("TA-Q dòng cửa đã gõ nằm ngoài cửa sổ: nêu tên hệ để dừng", PhienTangAp.MatCua(new List<HeTa> { thieu }, (a, b) => true).Count == 1 && PhienTangAp.MatCua(new List<HeTa> { thieu }, (a, b) => false).Count == 0, "");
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
        foreach (string c in S("HẦM 1", "TẦNG 14", "MÁI", "LL: 45.303 M³/H", "VAN XẢ ÁP", "LẤY GIÓ", "LỖ BÙ TỰ NHIÊN")) k.Dung("TA-SD có chữ " + c, chu.Contains(c));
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

    static string Khoang(string s) { string l; List<string> d = TangTa.Doc(s, out l); return l.Length > 0 ? "LỖI" : string.Join(" ", d.ToArray()); }
    static string Day(string dau, int a, int b) { List<string> d = new List<string>(); if (dau.Length > 0) d.Add(dau); for (int i = a; i <= b; i++) d.Add(i.ToString()); return string.Join(" ", d.ToArray()); }

    /// Lượt soát 25/12: mỗi ca là một số sai mà trước đó vẫn in ĐẠT (hoặc in số không kèm lời nào).
    static void SoatHai(ThuKiem k)
    {
        // dãy tầng viết kiểu bản vẽ: đọc đủ hoặc báo lỗi, không lặng lẽ thành một tầng
        string[,] doc = {
            { "trệt-14", Day("TẦNG TRỆT", 1, 14) }, { "Tầng trệt - 14", Day("TẦNG TRỆT", 1, 14) }, { "B1-trệt", "B1 TẦNG TRỆT" }, { "lầu 1-14", Day("", 1, 14) }, { "Lầu 2 - Lầu 14", Day("", 2, 14) }, { "L1-L14", Day("", 1, 14) },
            { "2~14", Day("", 2, 14) }, { "2÷14", Day("", 2, 14) }, { "2..14", Day("", 2, 14) }, { "2-12A", Day("", 2, 12) + " 12A" }, { "từ 2 đến 14", Day("", 2, 14) }, { "2 và 3", "2 3" }, { "Tầng điển hình (2-14)", Day("", 2, 14) },
            { "2-14 (điển hình)", Day("", 2, 14) }, { "1—14", Day("", 1, 14) }, { "1−14", Day("", 1, 14) }, { "tầng 1→14", Day("", 1, 14) }, { "3A-5A", "3A 4 5 5A" }, { "hầm 2-4", "B4 B3 B2" }, { "hầm 1 - tầng 5", Day("B1", 1, 5) }, { "B2-2", "B2 B1 1 2" }, { "01-14", Day("", 1, 14) },
            { "1-mái", "LỖI" }, { "1-14 trừ 13", "LỖI" }, { "1-1000", "LỖI" }, { "1 tới tầng mái", "LỖI" }, { "2 14", "LỖI" } };
        for (int i = 0; i < doc.GetLength(0); i++) k.Chu("TA tầng \"" + doc[i, 0] + "\"", Khoang(doc[i, 0]), doc[i, 1]);
        k.Dung("TA 12A nằm giữa 12 và 13", TangTa.ThuTu("12A") > 12 && TangTa.ThuTu("12A") < 13);
        HeTa ht = He(LoaiHe.BuongThang, null, Cua14()); ht.Cua[0].Tang = "1-mái";
        k.Chua("TA tầng không đọc được: hệ báo lỗi, không ra số", string.Join("", PhienTangAp.TinhHe(ht).Loi.ToArray()), "Cửa hành lang: tầng \"1-mái\"");

        // số tầng gõ nhiều hơn bảng cửa: thiếu rò của các tầng không có cửa
        KqTa q = Tinh(k, "TA thiếu tầng", He(LoaiHe.GiengThang, S("TA_TANG", "27"), C("Cửa tầng", CuaTa.THANG_MAY, "1", "1", "2", "", "1", "")));
        k.Chu("TA giếng 27 tầng chỉ có cửa tầng 1: CẢNH BÁO", Muc(q, "Số tầng"), "CanhBao");
        k.Chua("  nêu tên tầng thiếu", Kiem(q, "Số tầng") == null ? "" : Kiem(q, "Số tầng").GhiChu, "2-27");
        k.Chu("  đủ cửa: không nhắc", Muc(Tinh(k, "TA đủ tầng", He(LoaiHe.BuongThang, S("TA_TANG", "14"), Cua14())), "Số tầng"), "(không có)");

        // van gõ tay: phải giữ 20 tới 50 Pa. Đệm N2 cần 0,46 m²; van 0,8 còn 18 Pa, van 3 còn 1,4 Pa
        const string DONG = "Áp dư khi mọi cửa đóng";
        foreach (string v in S("0,8", "3")) k.Chu("TA khoang đệm N2 van " + v + " m² quá lớn: áp dưới 20 Pa ⇒ CẢNH BÁO", Muc(Tinh(k, "TA van " + v, He(LoaiHe.KhoangDem, S("TA_KIEU", ThamSoTa.KIEU[1].Ten, "TA_AVAN", v), CuaDem("1"))), DONG), "CanhBao");
        k.Chu("TA thang N2 van 1,3 vẫn đạt", Muc(Tinh(k, "TA van 1,3", He(LoaiHe.BuongThang, SA("TA_AVAN", "1,3"), Cua14())), DONG), "Dat");
        // P mở = (Qvung/(0,83·Ae))²; gõ mở cả 14 cửa mà chỉ chạy cách A: áp lúc cửa mở vọt quá 50 Pa
        CuaTa[] c14 = Cua14(); c14[0].SlMo = "14";
        k.Chu("TA thang mở 14 cửa: áp khi cửa mở vượt 50 Pa ⇒ báo", Muc(Tinh(k, "TA mở 14", He(LoaiHe.BuongThang, SA(), c14)), "Áp dư khi cửa mở, cận trên"), "CanhBao");

        // số cửa mở: hàng gõ 0 không làm đóng các hàng trống
        double qa = Tinh(k, "TA mở máy", He(LoaiHe.BuongThang, null, Cua14())).QA;
        CuaTa wc = C("Cửa sang WC", CuaTa.PHU, "1-14", "0,8", "2,1", "Ra", "1", "0"), wcTrong = C("Cửa sang WC", CuaTa.PHU, "1-14", "0,8", "2,1", "Ra", "1", "");
        q = Tinh(k, "TA WC gõ 0", He(LoaiHe.BuongThang, null, Cua14()[0], Cua14()[1], wc));
        k.So("TA thang: WC gõ 0 y như để trống", q.QA, Tinh(k, "TA WC trống", He(LoaiHe.BuongThang, null, Cua14()[0], Cua14()[1], wcTrong)).QA, 1e-12);
        k.Dung("  không nhỏ hơn khi chưa có WC", q.QA >= qa - 1e-9);
        CuaTa ng = Cua14()[1]; ng.SlMo = "0";
        k.Chu("TA thang: cửa ra ngoài gõ 0 ⇒ CẢNH BÁO", Muc(Tinh(k, "TA cửa ngoài đóng", He(LoaiHe.BuongThang, SA(), Cua14()[0], ng)), "Cửa mở ở cách A"), "CanhBao");
        k.Chu("TA giếng gõ 0 ⇒ CẢNH BÁO", Muc(Tinh(k, "TA giếng đóng", He(LoaiHe.GiengThang, SA(), C("Cửa tầng", CuaTa.THANG_MAY, "1-27", "1", "2", "", "1", "0"))), "Cửa mở ở cách A"), "CanhBao");

        // giếng: cửa phòng phụ luôn đóng. 10 cửa 1x2,1: A = 1·2,1 + 1,5·0,83·√30·9·khe; thêm PHU chỉ cộng rò
        CuaTa gm = C("Cửa tầng", CuaTa.THANG_MAY, "1-10", "1", "2,1", "", "1", ""), gp = C("Cửa kỹ thuật", CuaTa.PHU, "1", "0,8", "2,1", "Ra", "1", "");
        KqTa g0 = Tinh(k, "TA giếng", He(LoaiHe.GiengThang, null, gm)), g1 = Tinh(k, "TA giếng + PHU", He(LoaiHe.GiengThang, null, gm, gp));
        double ro = g1.Cua[1].Khe;                                      // rò cửa phụ: 1,5·0,83·√30·khe (A), 0,83·√20·khe (B)
        k.So("TA giếng: cửa phòng phụ chỉ rò, cách A", g1.QA, g0.QA + 1.5 * 0.83 * Math.Sqrt(30) * ro, 1e-9);
        k.So("TA giếng: cửa phòng phụ chỉ rò, cách B", g1.QB, g0.QB + 0.83 * Math.Sqrt(20) * ro, 1e-9);
        k.Dung("TA giếng chỉ có cửa phòng phụ ⇒ lỗi", PhienTangAp.TinhHe(He(LoaiHe.GiengThang, null, gp)).Loi.Count > 0);
        CuaTa pm = C("Cửa sang WC", CuaTa.PHU, "", "0,8", "2,1", "Ra", "1", "1");
        k.Chua("TA cửa phòng phụ gõ số cửa mở ⇒ lỗi", string.Join("", PhienTangAp.TinhHe(He(LoaiHe.KhoangDem, null, CuaDem("")[0], pm)).Loi.ToArray()), "Cửa sang WC: số cửa mở");
        // giếng có tầng trệt: tầng dừng chính là trệt, không phải "1" (lầu 1)
        CuaTa tret = C("Cửa trệt", CuaTa.THANG_MAY, "trệt", "1,2", "2,1", "", "1", ""), lau = C("Cửa lầu", CuaTa.THANG_MAY, "1-9", "1", "2,1", "", "1", "");
        q = Tinh(k, "TA giếng trệt", He(LoaiHe.GiengThang, null, tret, lau));
        k.Dung("TA giếng nhà có trệt: cửa trệt mở", q.Cua[0].Mo == 1 && q.Cua[1].Mo == 0, q.Cua[0].Mo + " " + q.Cua[1].Mo);

        // nhiệt độ: van giữ 50 Pa ở giữa trục thì đầu trục vượt 50
        q = Tinh(k, "TA nhiệt đóng cửa", He(LoaiHe.BuongThang, S("TA_CACH", ThamSoTa.CACH[1], "TA_TNGOAI", "35", "TA_TTRONG", "25"), Cua14()));
        k.Chu("TA nhiệt độ: mọi cửa đóng 50 Pa giữa trục thì tầng chót vượt 50 ⇒ CẢNH BÁO", Muc(q, "Áp dư các tầng khi mọi cửa đóng, xét nhiệt độ"), "CanhBao");

        // khe nhỏ không tròn về 3 số lẻ: 0,0013·(2·(0,9 + 2,1))/5,6 = 0,001393
        CuaTa kin = C("Cửa kín", CuaTa.VAO, "1", "0,9", "2,1", "Ra", "1", "");
        k.So("TA khe 0,0013 giữ đủ số", Tinh(k, "TA cửa kín", He(LoaiHe.BuongThang, S("TA_KHE_RA", "0,0013"), kin)).Cua[0].Khe, 0.0013 * 6 / 5.6, 1e-9);

        // bù khí cưỡng bức chỉ có số máy tự chọn: không được kết luận ĐẠT
        k.Dung("TA bù khí chưa nhập vị trí miệng: không ghi ĐẠT", TinhTa.KetLuan(Tinh(k, "TA bù khí trơn", He(LoaiHe.BuKhi, S("TA_LH", "20000", "TA_TANG", "5")))) != MucDat.Dat);

        // trục: sảnh hầm B1-B2 cấp từ mái nhà 20 tầng, trục dài 22 tầng chứ không phải 2
        Xoa();
        PhienTangAp.He.Add(He(LoaiHe.KhoangDem, S("TA_TEN", "Sảnh hầm"), CuaDem("B1, B2"))); PhienTangAp.He.Add(He(LoaiHe.BuongThang, S("TA_TEN", "Thang"), C("Cửa", CuaTa.VAO, "1-20", "0,9", "2,1", "Ra", "1", ""), Cua14()[1]));
        KqPhienTa p = PhienTangAp.Tinh(); double hNha = p.He[0].HCan, daiTruc = 0;
        foreach (DongCotAp d in p.He[0].Dong) if (d.Ten.StartsWith("Trục đứng")) daiTruc += d.L;
        k.So("TA trục sảnh hầm cấp từ mái đi qua 22 tầng x 3,6 m", daiTruc, 22 * 3.6, 1e-9);
        k.Dung("  cột áp lớn hơn khi chỉ tính 2 tầng", hNha > PhienTangAp.TinhHe(PhienTangAp.He[0]).HCan + 1, hNha.ToString());
        PhienTangAp.He.RemoveAt(1);
        k.Chu("TA chỉ thấy tầng hầm, quạt trên mái ⇒ CẢNH BÁO", Muc(PhienTangAp.Tinh().He[0], "Số tầng trục đi qua"), "CanhBao");
        PhienTangAp.LuuY.Add("bỏ hệ thử"); k.Chua("TA lưu ý lúc quét có ở đầu thuyết minh", PhienTangAp.Tinh().So.LuuYDau ?? "", "bỏ hệ thử");
        Xoa(); HaiHe13(k); Xoa();
    }

    static VungHk V13(string ten, double x, double rong, double cao)
    {
        VungHk v = new VungHk(); v.A = rong * cao; v.Ts = ThamSoHk.TaoVung(ten, v.A);
        v.Bien.AddRange(new double[][] { new double[] { x, 0 }, new double[] { x + rong, 0 }, new double[] { x + rong, cao }, new double[] { x, cao } });
        return v;
    }
    static string Lh(HeTa h) { return Hk.Chu(h.Ts, "TA_LH"); }
    static HeTa QuetBu()
    {
        List<HeTa> q = new List<HeTa>(); PhienTangAp.ThemBuKhi("a.dwg", q); PhienTangAp.DatQuet("a.dwg", q);
        HeTa b = PhienTangAp.BuKhiDangMo(); PhienTangAp.LayTuHutKhoi(b); return b;
    }
    /// Phép tính 13 đổi sau khi 14 đã lấy số; 13 có hai hệ.
    static void HaiHe13(ThuKiem k)
    {
        Action tra = PhienHutKhoi.Chup(); List<ThamSo> tsCu = PhienHutKhoi.Ts; string bvCu = PhienHutKhoi.BanVe;
        try
        {
            PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh(); PhienHutKhoi.DatVung("a.dwg", new List<VungHk> { V13("KHO", 0, 20, 10) }, new double[] { 0, 0 }); PhienHutKhoi.LuuHe();
            HeTa b1 = QuetBu(); string l1 = Lh(b1);
            PhienHutKhoi.DatVung("a.dwg", new List<VungHk> { V13("KHO", 0, 40, 20) }, new double[] { 0, 0 }); PhienHutKhoi.LuuHe();
            PhienTangAp.Tinh(); string l2 = Lh(b1);
            k.Dung("TA-13 vùng ở phép tính 13 to ra: bù khí lấy số mới", l2 != l1 && l2 == SoVn.VietGon(PhienHutKhoi.Tinh().QQuat, 0), l1 + " → " + l2);
            PhienTangAp.Dat(b1, "TA_LX", "35", NguonSo.Nhap);
            Hk.Tim(PhienHutKhoi.Ts, "HK_TEN").GiaTri = "HK-02"; PhienHutKhoi.DatVung("a.dwg", new List<VungHk> { V13("KHO 2", 60, 15, 10) }, new double[] { 0, 0 }); PhienHutKhoi.LuuHe();
            k.Dung("TA-13 nhắc hệ hút khói chưa có bù khí", string.Join(",", PhienTangAp.ChuaBuKhi().ToArray()) == PhienHutKhoi.TenHe(), string.Join(",", PhienTangAp.ChuaBuKhi().ToArray()));
            HeTa b2 = QuetBu(); PhienTangAp.Tinh();
            k.Dung("TA-13 hai hệ hút khói ⇒ hai hệ bù khí, mỗi hệ đúng số của mình", PhienTangAp.He.Count == 2 && b2 != PhienTangAp.He.Find(delegate(HeTa h) { return Lh(h) == l2; }) && Lh(b2) != l2, string.Join(" / ", PhienTangAp.He.ConvertAll<string>(delegate(HeTa h) { return h.Ten() + " " + Lh(h); }).ToArray()));
            HeTa b1moi = PhienTangAp.He.Find(delegate(HeTa h) { return h != b2; });
            k.Dung("  số gõ tay ở lại hệ cũ", b1moi != null && Hk.Chu(b1moi.Ts, "TA_LX") == "35" && Hk.Tim(b2.Ts, "TA_LX").Nguon != NguonSo.Nhap);
            k.Chu("  phép tính 13 vẫn mở hệ đang mở", PhienHutKhoi.TenHe(), "HK-02");
            // hai vùng, HK_GOP = Lớn nhất: chỉ một vùng cháy ⇒ T suy từ vùng nhiều kg/h nhất, không trung bình
            VungHk a = V13("LỎNG", 0, 20, 10), b = V13("SỢI", 30, 30, 13); Hk.Tim(a.Ts, "HK_VLOAI").GiaTri = Hk.LOAI_VUNG[2]; Hk.Tim(b.Ts, "HK_VLOAI").GiaTri = Hk.LOAI_VUNG[1]; Hk.Tim(a.Ts, "HK_VLOAI").Nguon = Hk.Tim(b.Ts, "HK_VLOAI").Nguon = NguonSo.Nhap;
            Xoa(); PhienHutKhoi.DatVung("a.dwg", new List<VungHk> { a, b }, new double[] { 0, 0 }); ThamSo gop = Hk.Tim(PhienHutKhoi.Ts, "HK_GOP"); gop.GiaTri = gop.LuaChon[1];
            HeTa bg = QuetBu(); KqTa kg = PhienTangAp.TinhHe(bg); KqHk kh = PhienHutKhoi.Tinh(); double lon = 0;
            foreach (VungHk v in kh.Vung) lon = Math.Max(lon, v.Q * (v == a ? 4 : 6) / 9.81);  // γ 4 khói chất lỏng, 6 khói sợi (N/m³)
            k.Dung("TA-13 Lớn nhất: khối lượng khói ≥ vùng nặng nhất", kg.Loi.Count == 0 && kg.Gk >= lon * 0.995, kg.Gk + " / " + lon + string.Join(";", kg.Loi.ToArray()) + string.Join(";", kh.Loi.ToArray()));
        }
        finally { tra(); PhienHutKhoi.Ts = tsCu; PhienHutKhoi.BanVe = bvCu; }
    }
    static string DocT(string s) { string l; string r = string.Join(" ", TangTa.Doc(s, out l).ToArray()); return l.Length > 0 ? "LỖI" : r; }
    static VungHk VungKho(double x1)
    {
        VungHk v = new VungHk { A = x1 * 10, Ts = ThamSoHk.TaoVung("Kho", x1 * 10) };
        v.Bien.AddRange(new double[][] { new double[] { 0, 0 }, new double[] { x1, 0 }, new double[] { x1, 10 }, new double[] { 0, 10 } });
        return v;
    }
    static void Hut(string banVe, string ten, double x1)
    {
        PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh(); ThamSo t = Hk.Tim(PhienHutKhoi.Ts, "HK_TEN"); t.GiaTri = ten; t.Nguon = NguonSo.Nhap;
        PhienHutKhoi.DatVung(banVe, new List<VungHk>(new VungHk[] { VungKho(x1) }), new double[] { 0, 0 });
        t = Hk.Tim(PhienHutKhoi.Ts, "HK_TEN"); t.GiaTri = ten; t.Nguon = NguonSo.Nhap; PhienHutKhoi.HeVung = ten;
    }
    static void QuetBu(string banVe, params HeTa[] he)
    {
        List<HeTa> q = new List<HeTa>(he); PhienTangAp.ThemBuKhi(banVe, q); PhienTangAp.DatQuet(banVe, q);
        HeTa b = PhienTangAp.BuKhiDangMo(); if (b != null) PhienTangAp.LayTuHutKhoi(b);
    }

    /// Lượt soát cuối trước khi giao: mỗi ca một mã trong danh sách của người soát.
    static void SoatBa(ThuKiem k)
    {
        // 14T-2, 14C-13: ô Tầng gõ tay
        string[,] o = { { "14 tầng", "LỖI" }, { "các tầng", "LỖI" }, { "tất cả", "LỖI" }, { "điển hình", "LỖI" }, { "hầm 1, 2", "B1 B2" }, { "hầm 1, 4", "LỖI" }, { "B1, 1-3", "B1 1 2 3" }, { "hầm", "B1" }, { "lửng", "LỬNG" }, { "Tầng Lửng", "LỬNG" }, { "LUNG", "LỬNG" },
            { "tum", "TUM" }, { "tầng tum", "TUM" }, { "áp mái", "ÁP MÁI" }, { "tầng áp mái", "ÁP MÁI" }, { "kỹ thuật", "KỸ THUẬT" }, { "tầng ky thuat", "KỸ THUẬT" }, { "sân thượng", "SÂN THƯỢNG" }, { "bán hầm", "BÁN HẦM" }, { "mái", "MÁI" }, { "trệt", TangTa.TRET } };
        for (int i = 0; i < o.GetLength(0); i++) k.Chu("TA3 14T-2 ô Tầng \"" + o[i, 0] + "\"", DocT(o[i, 0]), o[i, 1]);
        KqTa q = PhienTangAp.TinhHe(He(LoaiHe.BuongThang, null, C("D1", CuaTa.VAO, "14 tầng", "0,9", "2,2", "Vào", "1", "")));
        k.Dung("TA3 14T-2 ô sai chặn tính, nêu cách gõ", q.Loi.Count == 1 && q.Loi[0].Contains("D1: tầng") && q.Loi[0].Contains("1-14"), string.Join("; ", q.Loi.ToArray()));

        // 14C-1, 14C-3, 14C-12, 14V-10: tên mặt bằng; dấu * = phải nhắc còn phần chưa đọc
        string[,] ten = { { "MẶT BẰNG TẦNG 2 (+3,600)", "2" }, { "MẶT BẰNG TẦNG 2 +3.600", "2" }, { "MẶT BẰNG TẦNG 1 (±0,000)", "1" }, { "MẶT BẰNG TẦNG 1 (%%p0.000)", "1" }, { "MẶT BẰNG TẦNG HẦM 1 (-3,300)", "B1" }, { "MẶT BẰNG TẦNG HẦM -3,30", "B1" }, { "MẶT BẰNG TẦNG 3 (CAO ĐỘ +10,80m)", "3" }, { "MẶT BẰNG TẦNG 2-10,12", "2-10, 12" },
            { "MẶT BẰNG TẦNG 5 - B2", "5" }, { "MẶT BẰNG TẦNG 3 - H1", "3" }, { "MẶT BẰNG TẦNG B1-5", "B1, 1-5" }, { "MẶT BẰNG TẦNG 2/3/4", "2-4" }, { "MẶT BẰNG TẦNG 5.6.7", "5-7" }, { "MẶT BẰNG TẦNG 1 VÀ TẦNG LỬNG", "1, LỬNG" }, { "MẶT BẰNG TẦNG LỬNG", "LỬNG" }, { "MẶT BẰNG TẦNG 2 TRƯNG BÀY", "2" }, { "MẶT BẰNG TẦNG TUM THANG", "TUM" }, { "MẶT BẰNG SÂN THƯỢNG KHU A", "SÂN THƯỢNG" }, { "MẶT BẰNG MÁI CHE", "" }, { "MẶT BẰNG TẦNG 2 - THƯƠNG MẠI", "2" }, { "MẶT BẰNG TẦNG 5 TRỪ TẦNG 7", "5*" } };
        for (int i = 0; i < ten.GetLength(0); i++) { bool sot; string t = TangTa.TrongTen(ten[i, 0], out sot); k.Chu("TA3 14C-1/3/12 tên \"" + ten[i, 0] + "\"", t + (sot ? "*" : ""), ten[i, 1]); }

        // 14T-4: gõ tầng cháy 5 mà chỉ mở cửa tầng khác
        q = Tinh(k, "TA3 14T-4", He(LoaiHe.BuongThang, SA("TA_TCHAY", "5"), C("D1", CuaTa.VAO, "1-4", "0,9", "2,2", "Vào", "1", "1"), C("D2", CuaTa.VAO, "5", "0,9", "2,2", "Vào", "1", "0")));
        k.Chu("TA3 14T-4 tầng cháy không có cửa mở, không có cửa ngoài trời ⇒ CẢNH BÁO", Muc(q, "Cửa mở ở cách A"), "CanhBao");
        q = Tinh(k, "TA3 14T-4 đủ", He(LoaiHe.BuongThang, SA("TA_TCHAY", "5"), C("D2", CuaTa.VAO, "1-5", "0,9", "2,2", "Vào", "1", "1"))); k.Chu("  mở cửa tầng cháy: không nhắc", Muc(q, "Cửa mở ở cách A"), "(không có)");

        // 14C-5, 14C-7, 14T-7: van xả áp từng tầng
        const string DONG = "Áp dư khi mọi cửa đóng"; string kieu = ThamSoTa.KIEU[1].Ten;
        CuaTa[] ba = { C("A", CuaTa.VAO, "1-3", "0,9", "2,2", "Vào", "1", ""), C("B", CuaTa.VAO, "3", "1,8", "2,2", "Ra", "3", "") };
        q = Tinh(k, "TA3 van trống", He(LoaiHe.KhoangDem, S("TA_KIEU", kieu), ba));
        BangKq th = q.So.Bang.Find(delegate(BangKq b) { return b.Ten.StartsWith("TỪNG TẦNG", StringComparison.Ordinal); });
        k.Dung("TA3 14C-5 bảng TỪNG TẦNG có cột van, hai cỡ", th != null && Array.Exists(th.Cot, delegate(string c) { return c.StartsWith("Van xả áp", StringComparison.Ordinal); }));
        k.Dung("TA3 14C-5 van trống: không phép kiểm van nào đỏ", Muc(q, DONG) == "(không có)" || Muc(q, DONG) == "Dat", Muc(q, DONG));
        PhepKiem v = Kiem(q, "Van xả áp"); string deXuat = v == null ? "" : v.DieuKien;
        k.Dung("TA3 14C-5 đề xuất nêu từng nhóm tầng", deXuat.Contains("tầng 1-2") && deXuat.Contains("tầng 3"), deXuat);
        q = Tinh(k, "TA3 một tầng", He(LoaiHe.KhoangDem, S("TA_KIEU", kieu), C("A", CuaTa.VAO, "1-3", "0,9", "2,2", "Vào", "1", "")));
        k.Chu("TA3 14T-7 gõ đúng số máy đề xuất ⇒ ĐẠT", Muc(Tinh(k, "TA3 gõ lại", He(LoaiHe.KhoangDem, S("TA_KIEU", kieu, "TA_AVAN", SoVn.VietGon(q.AVan, 3)), C("A", CuaTa.VAO, "1-3", "0,9", "2,2", "Vào", "1", ""))), DONG), "Dat");
        k.Chu("TA3 14C-7 van 0,7: ống rò còn 17,4 Pa ⇒ CẢNH BÁO", Muc(Tinh(k, "TA3 van 0,7", He(LoaiHe.KhoangDem, S("TA_KIEU", kieu, "TA_AVAN", "0,7"), CuaDem("1"))), DONG), "CanhBao");
        PhepKiem lon = Kiem(Tinh(k, "TA3 van 3", He(LoaiHe.KhoangDem, S("TA_KIEU", kieu, "TA_AVAN", "3"), CuaDem("1"))), DONG);
        k.Dung("TA3 14C-7 van lớn: nói tự khép, nêu cỡ", lon.GhiChu.Contains("tự khép") && lon.GhiChu.Contains("Van lớn quá"), lon.GhiChu);
        PhepKiem nho = Kiem(Tinh(k, "TA3 van 0,001", He(LoaiHe.KhoangDem, S("TA_KIEU", kieu, "TA_AVAN", "0,001"), ba)), DONG);
        k.Dung("TA3 14C-7 van nhỏ ⇒ KHÔNG ĐẠT, nêu tầng và cỡ, không nói van lớn quá", nho.Muc == MucDat.KhongDat && nho.GhiChu.Contains("tầng 1") && nho.GhiChu.Contains("cần van") && !nho.GhiChu.Contains("Van lớn quá"), nho.GiaTri + " | " + nho.GhiChu);

        // 14C-14: bù khí ở nhà có tầng hầm
        Xoa(); PhienTangAp.He.Add(He(LoaiHe.KhoangDem, S("TA_TEN", "Đệm"), CuaDem("B1, 1-5"))); PhienTangAp.He.Add(He(LoaiHe.BuKhi, S("TA_TEN", "BK", "TA_LH", "15000")));
        KqPhienTa p = PhienTangAp.Tinh(); k.Dung("TA3 14C-14 nhà có hầm: nhắc gõ ô Số tầng", p.He[1].So.GhiChu.Exists(delegate(string s) { return s.Contains("tầng hầm") && s.Contains("Số tầng"); }), string.Join(" / ", p.He[1].So.GhiChu.ToArray()));

        Action tra = PhienHutKhoi.Chup();
        // 14C-4: hệ hút khói đổi tên ở phép tính 13
        Xoa(); Hut("a.dwg", "HK-01", 10); QuetBu("a.dwg", Quet("1", "3,6", Q1("0,9"), Q2()));
        HeTa bk = PhienTangAp.BuKhiDangMo(); PhienTangAp.Dat(bk, "TA_TILE", "90", NguonSo.Nhap);
        Hk.Tim(PhienHutKhoi.Ts, "HK_TEN").GiaTri = "HK-HAM"; PhienHutKhoi.HeVung = "HK-HAM"; Action<string> datDs = delegate(string chi) { System.Reflection.FieldInfo f = typeof(PhienTangAp).GetField("DsHe13"); if (f != null) f.SetValue(null, chi == null ? (Func<List<string>>)PhienHutKhoi.DsHe : delegate { return new List<string>(new string[] { chi }); }); };
        datDs("HK-HAM"); QuetBu("a.dwg", Quet("1", "3,6", Q1("0,9"), Q2()));
        HeTa cu = PhienTangAp.He.Find(delegate(HeTa h) { return h.Ten() == "Bù khí HK-01"; });
        k.Dung("TA3 14C-4 quét lại sau khi 13 đổi tên hệ: hệ bù khí cũ và số gõ còn", cu != null && Hk.Chu(cu.Ts, "TA_TILE") == "90", LuuY());
        k.Dung("TA3 14C-4 câu nhắc nêu cả hai tên", PhienTangAp.LuuY.Exists(delegate(string s) { return s.Contains("Bù khí HK-01") && s.Contains("Bù khí HK-HAM"); }), LuuY());
        // 14C-10: hệ phép tính 13 đã bỏ
        PhienTangAp.DongBo13(); k.Chua("TA3 14C-10 hệ đã bỏ ở 13: hệ bù khí cũ bị cảnh báo", cu == null ? "" : cu.Lech13, "không còn hệ HK-01"); datDs(null);
        PhienTangAp.He.Remove(cu); k.Dung("TA3 14C-9 xoá hệ cũ rồi thì câu nhắc hai tên cũng hết", !PhienTangAp.LuuYCon().Exists(delegate(string s) { return s.Contains("vẫn giữ số cũ"); }), LuuY());

        // 14C-6: phép tính 13 sang bản vẽ khác, trùng tên hệ
        Xoa(); Hut("a.dwg", "HK-01", 10); HeTa tay = PhienTangAp.ThemHe(LoaiHe.BuKhi); PhienTangAp.LayTuHutKhoi(tay); string lh = Hk.Chu(tay.Ts, "TA_LH");
        Hut("b.dwg", "HK-01", 40); PhienTangAp.DongBo13();
        k.Dung("TA3 14C-6 13 mở bản vẽ khác: giữ số cũ, ghi lệch", Hk.Chu(tay.Ts, "TA_LH") == lh && tay.Lech13.Contains("bản vẽ khác"), lh + " / " + Hk.Chu(tay.Ts, "TA_LH") + " / " + tay.Lech13);
        // 14C-11: đã có hệ thêm tay lấy số từ chính hệ hút khói đó
        Xoa(); Hut("a.dwg", "HK-01", 10); tay = PhienTangAp.ThemHe(LoaiHe.BuKhi); PhienTangAp.LayTuHutKhoi(tay); QuetBu("a.dwg", Quet("1", "3,6", Q1("0,9"), Q2()));
        k.Chu("TA3 14C-11 không lập hệ bù khí thứ hai", PhienTangAp.He.FindAll(delegate(HeTa h) { return h.Loai == LoaiHe.BuKhi; }).Count.ToString(), "1");
        Xoa(); QuetBu("a.dwg", Quet("1", "3,6", Q1("0,9"), Q2())); PhienTangAp.He.RemoveAll(delegate(HeTa h) { return h.Loai == LoaiHe.BuKhi; }); QuetBu("a.dwg", Quet("1", "3,6", Q1("0,9"), Q2()));
        k.Dung("TA3 14C-11 câu hệ bù khí đã xoá không nói \"trên bản vẽ\"", LuuY().Contains("phép tính 13 vẫn còn hệ hút khói") && !LuuY().Contains("còn trên bản vẽ"), LuuY());

        // 14C-9: câu của lần quét hết đúng thì không vào thuyết minh
        Xoa(); PhienHutKhoi.Vung.Clear(); PhienHutKhoi.BanVe = "";
        PhienTangAp.DatQuet("a.dwg", new List<HeTa>(new HeTa[] { Quet("1", "3,6", Q1("0,9"), Q2()), Quet("2", "3,6", Q1("0,9")) }));
        PhienTangAp.LuuY.AddRange(S("Thang 1 (tầng 1-5): 2 dòng cửa.", "Thang 2 (tầng 1-5): 1 dòng cửa.", "Chưa lập hệ bù khí: chưa tính hút khói ở phép tính 13.", "Mặt bằng không ghi chiều cao cửa: máy đặt cửa cao 2,2 m."));
        PhienTangAp.He.RemoveAt(1); foreach (CuaTa c in PhienTangAp.He[0].Cua) c.Cao = "2,4"; PhienTangAp.Dat(PhienTangAp.ThemHe(LoaiHe.BuKhi), "TA_LH", "9000", NguonSo.Nhap);
        p = PhienTangAp.Tinh(); string dau = p.So == null ? string.Join("; ", p.Loi.ToArray()) : p.So.LuuYDau;
        k.Dung("TA3 14C-9 thuyết minh chỉ còn câu đúng", dau.Contains("Thang 1 (") && !dau.Contains("Thang 2") && !dau.Contains("Chưa lập") && !dau.Contains("chiều cao cửa"), dau);
        tra(); Xoa();
        TKPCCC.Lenh.ThuQuetTa3(k);
    }

    /// Lượt soát 25/12 tối (14D). Tên mặt bằng: đọc hết mới được im lặng; dấu * = phải nhắc.
    static void SoatTu(ThuKiem k)
    {
        string[,] ten = {
            { "TẦNG 2 (TẦNG 3-20 TƯƠNG TỰ)", "2-20" }, { "TẦNG 2 (TẦNG 3, 4, 5 TƯƠNG TỰ)", "2-5" }, { "TẦNG 2 (3-20 TƯƠNG TỰ)", "2-20" }, { "TẦNG 2 => 14", "2-14" }, { "TẦNG 2 -> 14", "2-14" },
            { "TẦNG 2 TO 14", "2-14" }, { "TẦNG 2 ~ 14", "2-14" }, { "TẦNG 2 ( 4 , 6 )", "2, 4, 6" }, { "TẦNG 20 VÀ TẦNG LÁNH NẠN 40", "20*" }, { "TẦNG 2 +3,6", "2" },
            { "TẦNG 2 +3,60", "2" }, { "TẦNG 2 +7.2", "2" }, { "TẦNG 1 ±0,0", "1" }, { "HẦM 1 -3,30", "B1" }, { "TẦNG HẦM 1 -3,3", "B1" },
            { "HẦM 1 -2,3", "B1*" }, { "TẦNG 1 -0,45", "1" }, { "TẦNG 2 + 3,4", "2-4*" }, { "TẦNG 2 -10,12", "2-10, 12*" }, { "TẦNG 2-10,12", "2-10, 12" },
            { "TẦNG 2-10, 12, 14", "2-10, 12, 14" }, { "HẦM -1", "B1" }, { "HẦM - 2", "B2" }, { "TẦNG HẦM -1", "B1" }, { "TẦNG HẦM -2, -1", "B2, B1" },
            { "TẦNG -1", "B1" }, { "TẦNG - 2", "2*" }, { "TẦNG THƯƠNG MẠI", "" }, { "TANG THUONG MAI", "" }, { "TẦNG 1 THƯƠNG MẠI", "1" },
            { "TẦNG 1 (THƯƠNG MẠI DỊCH VỤ)", "1" }, { "TẦNG THƯỢNG", "SÂN THƯỢNG" }, { "MÁI TẦNG THƯỢNG", "MÁI SÂN THƯỢNG" }, { "MÁI TUM", "MÁI TUM" }, { "MÁI TẦNG TUM", "MÁI TUM" },
            { "TẦNG KỸ THUẬT MÁI", "KỸ THUẬT MÁI" }, { "TẦNG KỸ THUẬT", "KỸ THUẬT" }, { "MÁI", "MÁI" }, { "MÁI TẦNG 3", "MÁI TẦNG 3" }, { "TẦNG ÁP MÁI", "ÁP MÁI" },
            { "TẦNG 5 VÀ MÁI", "5, MÁI" }, { "TẦNG 5 - MÁI", "5, MÁI*" }, { "TẦNG 2 (LẦU 1)", "2*" }, { "TẦNG 1 (TẦNG TRỆT)", "1*" }, { "TRỆT", "TẦNG TRỆT" },
            { "TẦNG TRỆT, LẦU 1-3", "TẦNG TRỆT, 1-3" }, { "TẦNG 5 (CÁC TẦNG KHÁC TƯƠNG TỰ)", "5*" }, { "TẦNG 3 TƯƠNG TỰ", "3*" }, { "TẦNG 3-5 TƯƠNG TỰ", "3-5" }, { "TẦNG 2 ĐIỂN HÌNH", "2*" },
            { "TẦNG ĐIỂN HÌNH 2-10", "2-10" }, { "TẦNG 3 TƯƠNG TỰ TẦNG 4-9", "3*" }, { "TẦNG 2 KHỐI A", "2" }, { "KHỐI B1 - TẦNG 3", "3" }, { "TẦNG 2 KHỐI A, B", "2" },
            { "TẦNG 2 KHỐI A, 3 KHỐI B", "2*" }, { "TẦNG 1 THÁP T2", "1" }, { "TẦNG 3 - T1", "3" }, { "TẦNG 4 TOÀ NHÀ S2", "4" }, { "TẦNG 1 - PHẦN 2", "1" },
            { "TẦNG 1 TRỤC 1-10/A-F", "1" }, { "TẦNG 1 KHU VỰC 3", "1" }, { "TẦNG 5 BLOCK C", "5" }, { "TẦNG 2 TA-01", "2" }, { "KT.05 TẦNG 2", "2" },
            { "PCCC-T2-05 TẦNG 2", "2" }, { "TẦNG 2 TL: 1/100", "2" }, { "TẦNG 2 TỈ LỆ 1:100", "2" }, { "TẦNG 2 (TL 1/150)", "2" }, { "TẦNG 2 TỜ 3", "2" },
            { "TẦNG 1 (S=850,5M2)", "1" }, { "TẦNG 1 CAO 4,5M", "1" }, { "TẦNG 1 KHU LƯU TRÚ", "1" }, { "TẦNG 2 - MÁI CHE", "2" }, { "TẦNG 1 VÀ TẦNG LỬNG", "1, LỬNG" },
            { "LỬNG TẦNG 1", "LỬNG*" }, { "TẦNG 1 LỬNG", "1*" }, { "TẦNG 5, B2", "5*" }, { "TẦNG 5 (12 PHÒNG)", "5" }, { "TẦNG 11/12", "11-12" },
            { "TẦNG 2/3/4/5", "2-5" }, { "TẦNG 5 - 01", "5*" }, { "TẦNG 12A, 14", "12A, 14" }, { "TẦNG 3 (CAO ĐỘ +10,80)", "3" }, { "TẦNG B1 ĐẾN TẦNG 3", "B1, 1-3" },
            { "TẦNG HẦM B3 - B1", "B3, B2, B1" }, { "BÁN HẦM", "BÁN HẦM" }, { "TẦNG 2, TẦNG 4 VÀ TẦNG 6", "2, 4, 6" }, { "TẦNG 3 - 450 M2", "3" }, { "TẦNG 2 + 10,12", "2, 10, 12*" }, { "TẦNG TRỆT - 10,12", "TẦNG TRỆT, 1-10, 12*" }, { "TẦNG HẦM 1 -3,35", "B1" }, { "TẦNG 2 + 3,60", "2" }, { "TẦNG 5 HOÀNG MAI", "5" }, { "TẦNG 2 - 3,60", "2-3, 60*" }, { "HẦM 2 - 6,60", "B2" }, { "T2-T5", "2-5" }, { "TẦNG 2 VÀ BA", "2*" }, { "TẦNG 4 (TẦNG 5)", "4*" }, { "TẦNG 2 (TƯƠNG TỰ TẦNG 3-20)", "2*" }, { "TẦNG 3 NHÀ LỚP HỌC", "3" } };
        for (int i = 0; i < ten.GetLength(0); i++) { bool sot; string t = TangTa.TrongTen("MẶT BẰNG " + ten[i, 0], out sot); k.Chu("TA4 tên \"" + ten[i, 0] + "\"", t + (sot ? "*" : ""), ten[i, 1]); }
        string l; foreach (string s in S("MÁI SÂN THƯỢNG", "MÁI TUM", "KỸ THUẬT MÁI", "MÁI LỬNG")) k.Chu("TA4 14D-4 khoá \"" + s + "\" đọc lại y nguyên", string.Join(" ", TangTa.Doc(s, out l).ToArray()) + l, s);
        k.Dung("TA4 14D-4 mái của tầng nằm trên tầng đó", TangTa.ThuTu("MÁI SÂN THƯỢNG") > TangTa.ThuTu("SÂN THƯỢNG") && TangTa.ThuTu("MÁI TUM") > TangTa.ThuTu("TUM"));

        // 14D-6: gõ theo câu khuyên phải ra đúng điều câu nói
        TangTa.Doc("hầm 1, 2-5", out l); k.Dung("TA4 14D-6 câu khuyên gõ hầm 2-5", l.Contains("hầm 2-5") && !l.Contains("B2-5"), l); k.Chu("  gõ theo thì ra hầm 1 tới 5", DocT("hầm 1, hầm 2-5"), "B1 B5 B4 B3 B2");

        // 14D-8: tầng 1 rò đủ, tầng 2-10 cần van
        KqTa q = Tinh(k, "TA4 14D-8", He(LoaiHe.KhoangDem, S("TA_KIEU", ThamSoTa.KIEU[1].Ten), C("A", CuaTa.VAO, "1-10", "0,9", "2,2", "Vào", "1", ""), C("B", CuaTa.PHU, "1", "1,8", "2,2", "Ra", "100", "")));
        string dk = Kiem(q, "Van xả áp") == null ? "" : Kiem(q, "Van xả áp").DieuKien;
        k.Dung("TA4 14D-8 tầng không cần van tách riêng", dk.Contains(" m² ở tầng 2-10; tầng 1 không cần") && !dk.Contains("≥ không cần"), dk + " | " + q.GhiVan());
        q = Tinh(k, "TA4 14D-8 nhiệt", He(LoaiHe.BuongThang, S("TA_AVAN", "3", "TA_TNGOAI", "35", "TA_TTRONG", "25"), Cua14()));
        k.Dung("TA4 14D-8 van quá lớn, áp dưới 20: không khuyên van lớn hơn", !Kiem(q, "Áp dư các tầng khi mọi cửa đóng, xét nhiệt độ").GhiChu.Contains("lớn hơn"), Kiem(q, "Áp dư các tầng khi mọi cửa đóng, xét nhiệt độ").GhiChu);

        Action tra = PhienHutKhoi.Chup(); List<ThamSo> tsCu = PhienHutKhoi.Ts; string bvCu = PhienHutKhoi.BanVe, dauCu = PhienHutKhoi.DauBanVe;
        try
        {
            // 14D-7: câu lưu lượng khói theo số, nguồn lúc hiện
            Func<string> cau = delegate { PhienTangAp.Tinh(); return string.Join(" / ", PhienTangAp.LuuYCon().FindAll(delegate(string s) { return s.Contains("lưu lượng khói hút"); }).ToArray()); };
            Xoa(); Hut("a.dwg", "HK-01", 10); QuetBu("a.dwg", Quet("1", "3,6", Q1("0,9"), Q2())); HeTa b = PhienTangAp.BuKhiDangMo();
            string c1 = cau(), l1 = Lh(b); k.Dung("TA4 14D-7 câu nêu số đang tính, nguồn phép tính 13", c1.Contains(l1 + " m³/h lấy từ phép tính 13"), c1);
            Hut("a.dwg", "HK-01", 40); string c2 = cau(); k.Dung("  13 đổi số: câu theo số mới", Lh(b) != l1 && c2.Contains(Lh(b) + " m³/h") && !c2.Contains(l1 + " m³/h"), c2);
            PhienTangAp.Dat(b, "TA_LH", "50000", NguonSo.Nhap); string c3 = cau(); k.Dung("  gõ tay: nói gõ tay, không nói lấy từ 13", c3.Contains("50000 m³/h gõ tay") && !c3.Contains("lấy từ phép tính 13"), c3);
            // 14D-9: hệ thêm tay chưa gắn, quét lập thêm hệ
            Xoa(); PhienHutKhoi.Vung.Clear(); PhienHutKhoi.BanVe = ""; HeTa tay = PhienTangAp.ThemHe(LoaiHe.BuKhi); PhienTangAp.Dat(tay, "TA_LH", "34649", NguonSo.Nhap);
            Hut("a.dwg", "HK-01", 10); QuetBu("a.dwg", Quet("1", "3,6", Q1("0,9"), Q2()));
            Predicate<string> hai = delegate(string s) { return s.Contains(tay.Ten()) && s.Contains("Bù khí HK-01") && s.Contains("xoá"); };
            k.Dung("TA4 14D-9 nhắc hai hệ bù khí có thể trùng, không tự xoá", PhienTangAp.LuuYCon().Exists(hai) && PhienTangAp.He.Contains(tay), LuuY());
            QuetBu("a.dwg", Quet("1", "3,6", Q1("0,9"), Q2())); k.Dung("TA5 14E-7 quét lại không đổi gì: vẫn còn nhắc", PhienTangAp.LuuYCon().Exists(hai), LuuY());
            PhienTangAp.LayTuHutKhoi(tay); k.Dung("TA5 14E-7 hai hệ cùng lấy số một hệ hút khói: vẫn nhắc", tay.He13 == "HK-01" && PhienTangAp.LuuYCon().Exists(hai), LuuY());
            PhienTangAp.He.Remove(tay); k.Dung("  xoá bớt rồi thì hết nhắc", !PhienTangAp.LuuYCon().Exists(hai), LuuY());
            // 14E-8: phép tính 13 đang lỗi lúc quét lại, câu ở dòng lệnh dựng ngay sau lần lấy hỏng
            Hk.Tim(PhienHutKhoi.Vung[0].Ts, "HK_VY").GiaTri = "x";
            QuetBu("a.dwg", Quet("1", "3,6", Q1("0,9"), Q2())); HeTa hong = PhienTangAp.BuKhiDangMo(); string ly8 = PhienTangAp.LayTuHutKhoi(hong); PhienTangAp.DongBo13(); string c8 = string.Join(" / ", PhienTangAp.LuuYCon().ToArray());
            k.Dung("TA5 14E-8 13 đang lỗi: câu không nói lấy từ phép tính 13, có lý do", ly8 != "" && !c8.Contains("lấy từ phép tính 13") && c8.Contains("giữ số cũ"), ly8 + " | " + c8);
            // 14D-10 S3: cùng tệp, dấu quét mới
            Xoa(); Hut("a.dwg", "HK-01", 10); PhienHutKhoi.DauBanVe = "d1"; tay = PhienTangAp.ThemHe(LoaiHe.BuKhi); PhienTangAp.LayTuHutKhoi(tay); l1 = Lh(tay);
            Hut("a.dwg", "HK-01", 40); PhienHutKhoi.DauBanVe = "d2"; PhienTangAp.DongBo13();
            k.Dung("TA4 14D-10 cùng tệp quét lại: không báo bản vẽ khác, số theo mới", tay.Lech13 == "" && Lh(tay) != l1, tay.Lech13 + " " + Lh(tay));
            // 14D-11
            Xoa(); Hut("a.dwg", "HK-01", 10); QuetBu("a.dwg", Quet("1", "3,6", Q1("0,9"), Q2())); PhienTangAp.DsHe13 = delegate { return new List<string>(S("HK-X")); }; Hut("a.dwg", "HK-X", 10); QuetBu("a.dwg", Quet("1", "3,6", Q1("0,9"), Q2()));
            k.Dung("TA4 14D-11 dặn gõ lại số trước khi xoá hệ cũ", PhienTangAp.LuuY.Exists(delegate(string s) { return s.Contains("vẫn giữ số cũ") && s.Contains("gõ lại"); }), LuuY());
        }
        finally { PhienTangAp.DsHe13 = PhienHutKhoi.DsHe; tra(); PhienHutKhoi.Ts = tsCu; PhienHutKhoi.BanVe = bvCu; PhienHutKhoi.DauBanVe = dauCu; Xoa(); }
        TKPCCC.Lenh.ThuQuetTa4(k);
    }
}
namespace TKPCCC
{
    public partial class Lenh
    {
        /// Quét, đặt vào phiên, tính bằng cách B; "DỪNG: ..." khi quét dừng.
        static KqPhienTa QNha(params string[] ten)
        {
            QXoa(); List<HeTa> he = QChay(ten.Select((t, i) => QTang("T" + (i + 1), "MẶT BẰNG " + t, 1, 40 * i, "SẢNH")).ToArray());
            PhienTangAp.DatQuet("n.dwg", he); foreach (HeTa h in PhienTangAp.He) PhienTangAp.Dat(h, "TA_CACH", ThamSoTa.CACH[1], NguonSo.Nhap);
            return PhienTangAp.Tinh();
        }
        static string[] S5(params string[] s) { return s; }
        static string QThu(params string[] ten) { try { QNha(ten); return ""; } catch (System.Exception ex) { return "DỪNG: " + ex.Message; } }
        static PhepKiem QSoTang(KqTa q) { return q.So.Kiem.Find(x => x.Ten == "Số tầng" && x.Muc == MucDat.CanhBao); }
        public static void ThuQuetTa4(ThuKiem k)
        {
            KqTa g = QNha("TẦNG 1", "TẦNG 2 (TẦNG 3-20 TƯƠNG TỰ)").He.Find(x => x.He.Loai == LoaiHe.GiengThang), g2 = QNha("TẦNG 1", "TẦNG 2-20").He.Find(x => x.He.Loai == LoaiHe.GiengThang);
            k.So("TA4 14D-5 giếng 20 tầng ghi TƯƠNG TỰ = ghi 2-20", g.QQuat, g2.QQuat, 0.5); k.Dung("  có số (" + g.QQuat + "), hơn nhà 2 tầng", g.QQuat > QNha("TẦNG 1", "TẦNG 2").He.Find(x => x.He.Loai == LoaiHe.GiengThang).QQuat + 1000); QNha("TẦNG 1", "TẦNG 2-20"); k.Dung("  tên đọc hết: không nhắc số tầng", QSoTang(g2) == null && qLuuY.Count == 0, string.Join(" / ", qLuuY));
            // tên đọc sót: cảnh báo ở hệ, hết khi sửa tay ô Tầng, còn hết sau lần quét lại
            string la = "TẦNG 20 VÀ TẦNG LÁNH NẠN 40"; KqPhienTa p = QNha("TẦNG 1", la); KqTa th = p.He.Find(x => x.He.Loai == LoaiHe.BuongThang); PhepKiem s = QSoTang(th);
            k.Dung("TA4 tên đọc sót: Số tầng CẢNH BÁO, nêu tên, tầng đã đọc, cột Tầng", s != null && (s.GiaTri + s.GhiChu).Contains(la) && (s.GiaTri + s.GhiChu).Contains("20") && s.GhiChu.Contains("cột Tầng"), s == null ? "không có" : s.GiaTri + " | " + s.GhiChu);
            k.Dung("  hệ không ĐẠT trơn", TinhTa.KetLuan(th) != MucDat.Dat, TinhTa.KetLuan(th).ToString());
            foreach (CuaTa c in th.He.Cua.Where(c => c.Tang.Contains("20"))) c.Tang = c.Tang.Replace("20", "20, 40");
            string sua = string.Join(";", th.He.Cua.Select(c => c.Tang)); k.Dung("  sửa tay ô Tầng: hết cảnh báo", QSoTang(PhienTangAp.Tinh().He.Find(x => x.He == th.He)) == null, sua);
            PhienTangAp.DatQuet("n.dwg", QChay(QTang("T1", "MẶT BẰNG TẦNG 1", 1, 0, "SẢNH"), QTang("T2", "MẶT BẰNG " + la, 1, 40, "SẢNH")));
            th = PhienTangAp.Tinh().He.Find(x => x.He.Loai == LoaiHe.BuongThang); k.Dung("  quét lại: số tầng gõ tay còn, vẫn không cảnh báo", string.Join(";", th.He.Cua.Select(c => c.Tang)) == sua && QSoTang(th) == null, string.Join(";", th.He.Cua.Select(c => c.Tang)));

            // 14D-1, 14D-4
            QXoa(); List<string> lu = new List<string>(); string t = TT_TaTenTang(new MatBangMp { Ten = "MAI", Chu = "MẶT BẰNG TẦNG THƯƠNG MẠI" }, lu), loi; TangTa.Doc(t, out loi);
            k.Dung("TA4 14D-1 TẦNG THƯƠNG MẠI: không ra mái, báo không đọc được, chặn tính", loi != "" && lu.Count == 1 && lu[0].Contains("không ghi tầng nào"), t + " | " + string.Join(" / ", lu));
            string[][] duoc = { new string[] { "TẦNG 1", "TẦNG 2-5", "TẦNG THƯỢNG", "MÁI TẦNG THƯỢNG" }, new string[] { "TẦNG 1", "TẦNG KỸ THUẬT MÁI", "MÁI" }, new string[] { "TẦNG 1", "TẦNG TUM", "MÁI TẦNG TUM" }, new string[] { "HẦM -2", "HẦM -1", "TẦNG 1" }, new string[] { "TẦNG HẦM 1 -3,30", "TẦNG 1 ±0,0", "TẦNG 2 +3,6", "TẦNG 3 +7,2" } };
            foreach (string[] n in duoc) { string kq = QThu(n); k.Dung("TA4 nhà " + string.Join(" | ", n) + ": quét được, không nhắc", kq == "" && qLuuY.Count == 0, kq + string.Join(" / ", qLuuY)); }

            // 14D-12
            string d = QThu("TẦNG 1 KHỐI A", "TẦNG 2-3 KHỐI A", "TẦNG 1 KHỐI B", "TẦNG 2-20 KHỐI B"); k.Dung("TA4 14D-12 hai khối khác số tầng: dừng, dặn quét từng khối", d.StartsWith("DỪNG") && d.Contains("KHỐI A") && d.Contains("KHỐI B") && d.Contains("từng khối"), d);
            d = QThu("TẦNG 1 THÁP A", "TẦNG 1 THÁP B", "TẦNG 2 THÁP B"); k.Dung("  hai tháp cũng vậy", d.StartsWith("DỪNG") && d.Contains("từng khối"), d);
            d = QThu("TẦNG 1-3 KHỐI A", "TẦNG 1 KHỐI B", "TẦNG 2-3 KHỐI B"); k.Dung("  hai khối cùng danh sách tầng: chỉ nhắc", d == "" && qLuuY.Exists(x => x.Contains("từng khối")), d + string.Join(" / ", qLuuY));
            foreach (string w in new string[] { "KHU A|KHU B", "TRỤC 1-5|TRỤC 5-9", "PHẦN 1|PHẦN 2", "(PHẦN 1/2)|(PHẦN 2/2)", "KHU 1/2|KHU 2/2", "TRỤC X1-X5|TRỤC X5-X9", "TRỤC 1-5/A-F|TRỤC 5-9/A-F", "TRỤC 1-9/A-D|TRỤC 1-9/D-G" })
            {
                string[] m = w.Split('|'); d = QThu("TẦNG 1 " + m[0], "TẦNG 1 " + m[1], "TẦNG 2 " + m[0], "TẦNG 2 " + m[1], "TẦNG 3 " + m[0], "TẦNG 3 " + m[1]);
                k.Dung("TA4 14D-12 " + w + ": chỉ nhắc, không kêu thiếu tầng", d == "" && qLuuY.Exists(x => x.Contains("hai mảnh")) && !qKe.Exists(x => x.Contains("không thấy ở tầng")), d + string.Join(" / ", qKe.Concat(qLuuY)));
            }
            QXoa(); MatBangMp giua = QMb("T2", "MẶT BẰNG TẦNG 2", 1, 40); QPh(giua, "PHÒNG HỌP", 8.6, 0, 14, 3, ""); QChay(QTang("T1", "MẶT BẰNG TẦNG 1", 1, 0, "SẢNH"), giua, QTang("T3", "MẶT BẰNG TẦNG 3", 1, 80, "SẢNH"));
            k.Dung("  thiếu thật ở tầng 2 thì vẫn kêu", qKe.Exists(x => x.Contains("không thấy ở tầng 2 ")), string.Join(" / ", qKe));
            // buồng có ở tầng 1, 3 mà không thấy ở tầng 2: khí rò tầng 2 chưa tính ⇒ hệ CẢNH BÁO; gõ thêm tầng 2 thì hết
            QXoa(); giua = QMb("T2", "MẶT BẰNG TẦNG 2", 1, 40); QPh(giua, "PHÒNG HỌP", 8.6, 0, 14, 3, ""); PhienTangAp.DatQuet("n.dwg", QChay(QTang("T1", "MẶT BẰNG TẦNG 1", 1, 0, "SẢNH"), giua, QTang("T3", "MẶT BẰNG TẦNG 3", 1, 80, "SẢNH")));
            foreach (HeTa h in PhienTangAp.He) PhienTangAp.Dat(h, "TA_CACH", ThamSoTa.CACH[1], NguonSo.Nhap);
            KqTa tg = PhienTangAp.Tinh().He.Find(x => x.He.Loai == LoaiHe.GiengThang); s = QSoTang(tg); k.Dung("TA7 giếng không thấy ở tầng giữa: CẢNH BÁO, nêu tầng 2", s != null && s.GiaTri.Contains("tầng 2"), s == null ? "không có" : s.GiaTri + " | " + s.GhiChu);
            tg.He.Cua[0].Tang = "1-3"; k.Dung("  gõ thêm tầng 2 thì hết", QSoTang(PhienTangAp.TinhHe(tg.He)) == null);
            // tầng máy không đọc được phòng: mọi hệ thiếu tầng đó
            QNha("TẦNG 1", "TẦNG 2-5"); PhienTangAp.LuuY.Add("T6: không nhận được phòng nào. Tầng này chưa tính."); KqPhienTa pc = PhienTangAp.Tinh(); s = QSoTang(pc.He.Find(x => x.He.Loai == LoaiHe.GiengThang));
            k.Dung("TA7 có tầng không đọc được phòng: hệ CẢNH BÁO, nêu tầng", s != null && s.GiaTri.Contains("T6"), s == null ? "không có" : s.GiaTri);
            // buồng thang máy chưa xét: hệ đã tính vẫn đúng, thuyết minh chung CẢNH BÁO; câu khác thì không
            foreach (string c in new string[] { "có vế thang nằm ngoài mọi vùng, máy chưa tính thang đó: 9 bậc ở 1,2. Vẽ polyline.", "ô 5,3 m² ở 1,2 có tường, cửa cả bốn phía, máy chưa rõ là gì nên chưa tính: giếng thang máy thì ghi chữ THANG MÁY vào ô.", "vùng có bậc thang mà không ghi tên, máy chưa chắc là buồng thang: 1,2.", "phòng có tên mà nằm ngoài mọi vùng, máy chưa tính: THANG MÁY PCCC. Cần tính thì vẽ polyline kín.", "phòng có tên mà nằm ngoài mọi vùng, máy chưa tính: HẦM XE. Cần tính thì vẽ polyline kín quanh buồng thang." })
            {
                QNha("TẦNG 1", "TẦNG 2-5"); PhienTangAp.LuuY.Add("T1: " + c); pc = PhienTangAp.Tinh(); bool co = pc.So.Kiem.Exists(x => x.Ten == PhienTangAp.KT_SOT && x.Muc == MucDat.CanhBao);
                k.Dung("TA7 thuyết minh, câu \"" + c.Substring(0, 40) + "...\": " + (c.Contains("HẦM XE") ? "không nhắc" : "CẢNH BÁO"), co != c.Contains("HẦM XE") && QSoTang(pc.He[0]) == null);
            }

            // 14E-5: mặt bằng ghi nhiều khối là mặt bằng chung
            string[][] chay = { S5("TẦNG HẦM KHỐI A, B", "TẦNG 1 KHỐI A", "TẦNG 2-5 KHỐI A"), S5("TẦNG 1-3 THÁP A VÀ B", "TẦNG 4-9 THÁP A"), S5("TẦNG 1 KHỐI A", "TẦNG 2-5 KHỐI A", "MÁI KHỐI A, B"), S5("TẦNG 1 KHỐI A - A01", "TẦNG 2-5 KHỐI A - A02"), S5("TẦNG HẦM KHỐI 1, 2", "TẦNG 1-5 KHỐI 1"), S5("TẦNG HẦM KHỐI 1 VÀ 2", "TẦNG 1-5 KHỐI 1", "TẦNG 1-5 KHỐI 2") };
            foreach (string[] n in chay) { d = QThu(n); k.Dung("TA5 14E-5 " + string.Join(" | ", n) + ": quét được", d == "", d); }
            d = QThu("TẦNG HẦM KHỐI 1, 2", "TẦNG 1-5 KHỐI 1", "TẦNG 1-9 KHỐI 2"); k.Dung("TA5 14E-5 hai khối số khác số tầng: dừng, hầm chung tính cho cả hai", d.StartsWith("DỪNG") && d.Contains("KHỐI 1 tầng B1, 1-5") && d.Contains("KHỐI 2 tầng B1, 1-9"), d);
            // 14F-10: quét riêng khối nào của mặt bằng chung cũng ra một giếng, không tách ở tầng chung
            string[][] mot = { S5("B1, 1-5", "TẦNG HẦM KHỐI A, B", "TẦNG 1-5 KHỐI B"), S5("B1, 1-5", "TẦNG HẦM KHỐI A, B", "TẦNG 1-5 KHỐI A"), S5("B1, 1-5", "TẦNG HẦM KHỐI 1, 2", "TẦNG 1-5 KHỐI 2"), S5("B1, 1-5", "TẦNG HẦM KHỐI 1 VÀ 2", "TẦNG 1-5 KHỐI 2"), S5("B1, 1-5", "TẦNG HẦM KHỐI 01, 02", "TẦNG 1-5 KHỐI 02"),
                S5("1-9", "TẦNG 1-3 THÁP A VÀ B", "TẦNG 4-9 THÁP B"), S5("1-5, MÁI", "TẦNG 1 KHỐI B", "TẦNG 2-5 KHỐI B", "MÁI KHỐI A, B"), S5("B1, 1-5", "TẦNG HẦM KHỐI A VÀ KHỐI B", "TẦNG 1-5 KHỐI A"), S5("B1, 1-5", "TẦNG HẦM KHỐI A VÀ KHỐI B", "TẦNG 1-5 KHỐI B"),
                S5("B1, 1-5", "TẦNG HẦM KHỐI 1-3", "TẦNG 1-5 KHỐI 2"), S5("B1, 1-5", "TẦNG HẦM KHỐI A ĐẾN D", "TẦNG 1-5 KHỐI C"), S5("B1, 1-5", "TẦNG HẦM KHU A, B", "TẦNG 1-5 KHU B"), S5("B2, B1, 1-5", "TẦNG HẦM SỐ 1, 2", "TẦNG 1-5"), S5("1-10", "TẦNG 1", "TẦNG ĐIỂN HÌNH (T2-T10)"),
                // 14G-1, 14G-2: "KIẾN TRÚC" không phải trục, "GIAI ĐOẠN" không phải đoạn, "HÚT KHÓI" không phải khối; hai khoảng trục chồng nhau không phải hai mảnh
                S5("B1, 1-5", "KIẾN TRÚC HẦM", "KIẾN TRÚC LẦU 1-5"), S5("1-5, MÁI", "KIẾN TRÚC LẦU 1-5", "KIẾN TRÚC MÁI"), S5("B1, TẦNG TRỆT, 1-5, TUM", "KIẾN TRÚC HẦM 1", "KIẾN TRÚC TRỆT", "KIẾN TRÚC LẦU 1-5", "KIẾN TRÚC TUM"),
                S5("B1, 1-5", "TẦNG HẦM TRỤC 1-9", "TẦNG 1-5 TRỤC 1-5"), S5("1-20", "TẦNG 1-3 TRỤC A-H", "TẦNG 4-20 TRỤC B-F"), S5("1-20", "TẦNG 1-3 TRỤC 1-12/A-H", "TẦNG 4-20 TRỤC 3-9/B-F"), S5("B1, 1-5", "GIAI ĐOẠN 1 - TẦNG HẦM", "GIAI ĐOẠN 2 - TẦNG 1-5"), S5("2-9", "TẦNG 2 HÚT KHÓI T2", "TẦNG 3-9 HÚT KHÓI T3") };
            foreach (string[] n in mot)
            {
                d = QThu(n.Skip(1).ToArray()); List<HeTa> g1 = PhienTangAp.He.FindAll(h => h.Loai == LoaiHe.GiengThang);
                k.Chu("TA6 14F-10 " + string.Join(" | ", n.Skip(1)) + ": một giếng, đủ tầng, không nhắc", d + string.Join(" + ", g1.Select(h => TangTa.Gon(h.Cua.SelectMany(c => { string l0; return TangTa.Doc(c.Tang, out l0); })))) + string.Join(" / ", qLuuY), n[0]);
            }
            // 14G-2: cùng chỗ, không chung tầng nào mà tên ghi hai phần khác nhau: vẫn một giếng, có kể ra
            foreach (string[] n in new string[][] { S5("TẦNG HẦM KHU A", "TẦNG 1-5 KHU B"), S5("TẦNG HẦM TRỤC 1-5", "TẦNG 1-5 TRỤC 6-9"), S5("TẦNG 1-5 PHẦN 2", "TẦNG HẦM PHẦN 1") })
            {
                d = QThu(n); List<HeTa> g2h = PhienTangAp.He.FindAll(h => h.Loai == LoaiHe.GiengThang);
                k.Dung("TA7 14G-2 " + string.Join(" | ", n) + ": một giếng B1, 1-5, kể tên hai mặt bằng", d == "" && g2h.Count == 1 && g2h[0].Cua.Exists(c => c.Tang.Contains("B1")) && g2h[0].Cua.Exists(c => c.Tang.Contains("5")) && qKe.Exists(x => n.All(x.Contains)), d + string.Join(" + ", g2h.Select(h => string.Join(";", h.Cua.Select(c => c.Tang)))) + " | " + string.Join(" / ", qKe));
            }
            // 14F-11: chữ, số sau mã khối không phải mã khối
            foreach (string w in new string[] { " - M&E", " - M/E", " - M.E.P", " - P.C.C.C", ", S=850M2", " - 1/100", " +3.600", " +3,6", " -3.300", " - 45 CĂN HỘ" })
                foreach (string[] m in new string[][] { new string[] { "KHỐI A", "KHỐI B" }, new string[] { "KHỐI 1", "KHỐI 2" } })
                { d = QThu("TẦNG 1-5 " + m[0] + w, "TẦNG 1-9 " + m[1] + w); k.Dung("TA6 14F-11 " + m[0] + w + ": hai khối khác số tầng vẫn dừng", d.StartsWith("DỪNG") && d.Contains("từng khối"), d); }
            // 14E-6: tầng có buồng mà không đọc được cửa
            Func<string, bool, KqTa> matCua = delegate(string t2, bool gieng)
            {
                QXoa(); MatBangMp a = QTang("T1", "MẶT BẰNG TẦNG 1", 1, 0, "SẢNH"), b = QTang("T2", "MẶT BẰNG " + t2, 1, 40, "SẢNH"); b.Cua.RemoveAll(c => c.A == 4 || c.B == 4);
                PhienTangAp.DatQuet("n.dwg", QChay(a, b)); foreach (HeTa h in PhienTangAp.He) PhienTangAp.Dat(h, "TA_CACH", ThamSoTa.CACH[1], NguonSo.Nhap);
                return PhienTangAp.Tinh().He.Find(x => x.He.Loai == (gieng ? LoaiHe.GiengThang : LoaiHe.BuongThang));
            };
            KqTa mc = matCua("TẦNG 2-20 (TRỪ TẦNG 13)", true); s = QSoTang(mc);
            k.Dung("TA5 14E-6 mặt bằng đọc sót, giếng không có dòng cửa ở đó: CẢNH BÁO, nêu tên mặt bằng", s != null && (s.GiaTri + s.GhiChu).Contains("TRỪ TẦNG 13"), s == null ? "không có" : s.GiaTri + " | " + s.GhiChu);
            mc.He.Cua[0].Tang = "1-12, 14-20"; k.Dung("  gõ đủ tầng vào cột Tầng thì hết", QSoTang(PhienTangAp.TinhHe(mc.He)) == null);
            mc = matCua("TẦNG 2-20", true); s = QSoTang(mc); k.Dung("TA5 14E-6 tầng có giếng mà không có dòng cửa: CẢNH BÁO, nêu tầng", s != null && (s.GiaTri + s.GhiChu).Contains("2-20"), s == null ? "không có" : s.GiaTri + " | " + s.GhiChu);
            mc.He.Cua[0].Tang = "1-20"; k.Dung("  gõ đủ tầng thì hết", QSoTang(PhienTangAp.TinhHe(mc.He)) == null); k.Dung("  buồng thang vẫn đủ cửa: không nhắc", QSoTang(matCua("TẦNG 2-20", false)) == null);

            // tên phòng do máy đặt không phải chữ trên bản vẽ
            QXoa(); MatBangMp may = QTang("T1", "MẶT BẰNG TẦNG 1", 1, 0, "SẢNH"); may.Phong[0].Ten = "Buồng thang"; may.Phong[0].TenMay = true; QChay(may);
            k.Dung("TA4 tên buồng do máy đặt: lý do không nói có chữ", qKe.Exists(x => x.Contains("có vế thang, bản vẽ không ghi tên")) && !qKe.Exists(x => x.Contains("chữ \"Buồng thang\"")), string.Join(" / ", qKe));
            QXoa();
        }

        /// 14C-1, 14C-2: tên mặt bằng thật ⇒ quét được, hay dừng.
        public static void ThuQuetTa3(ThuKiem k)
        {
            string[][] duoc = {
                new string[] { "T1", "MẶT BẰNG TẦNG 1 (±0,000)", "T2", "MẶT BẰNG TẦNG 2 (+3,600)", "T3", "MẶT BẰNG TẦNG 3 (+7,200)" },
                new string[] { "T1", "MẶT BẰNG TẦNG 1", "MAI", "MẶT BẰNG TẦNG ÁP MÁI", "MAI", "MẶT BẰNG MÁI", "TUM", "MẶT BẰNG TẦNG TUM", "SAN-THUONG", "MẶT BẰNG SÂN THƯỢNG" },
                new string[] { "HAM1", "MẶT BẰNG TẦNG HẦM", "HAM", "MẶT BẰNG TẦNG BÁN HẦM", "T1", "MẶT BẰNG TẦNG 1", "LUNG", "MẶT BẰNG TẦNG LỬNG", "KY-THUAT", "MẶT BẰNG TẦNG KỸ THUẬT" },
                new string[] { "T1", "MẶT BẰNG TẦNG 1", "L1", "MẶT BẰNG LẦU 1", "L2", "MẶT BẰNG LẦU 2" },
                new string[] { "T1", "MẶT BẰNG TẦNG 1 - PHẦN 1", "T1", "MẶT BẰNG TẦNG 1 - PHẦN 2" } };
            string[] tang = { "1|2|3", "1|ÁP MÁI|SÂN THƯỢNG|TUM|MÁI", "B1|BÁN HẦM|1|LỬNG|KỸ THUẬT", "1|2|3", "1|1" };
            for (int i = 0; i < duoc.Length; i++)
            {
                string kq; List<string> lu = new List<string>();
                try
                {
                    List<MatBangMp> mb = new List<MatBangMp>();
                    for (int j = 0; j < duoc[i].Length; j += 2) mb.Add(QTang(duoc[i][j], duoc[i][j + 1], 1, 40 * j, "SẢNH"));
                    QXoa(); kq = string.Join("|", TT_TaDoc(new Autodesk.AutoCAD.DatabaseServices.Database(), mb, lu).ConvertAll(t => t.Ten));
                }
                catch (System.Exception ex) { kq = "DỪNG: " + ex.Message; }
                k.Chu("TA3 14C-2 nhà " + duoc[i][1], kq, tang[i]);
                if (i >= 3) k.Chu("  có đúng một câu nhắc", lu.Count.ToString(), "1");
                if (i == 0) k.Chu("  không nhắc oan vì cao độ", string.Join(" / ", lu), "");
            }
            string bao = "";
            try { QXoa(); QChay(QTang("T1", "MẶT BẰNG TẦNG 1", 1, 0, "SẢNH"), QTang("T1", "MẶT BẰNG TẦNG 1 (+0,000)", 1, 40, "SẢNH")); } catch (System.Exception ex) { bao = ex.Message; }
            k.Dung("TA3 14C-2 một tầng vẽ hai lần vẫn dừng", bao.Contains("cùng tầng 1"), bao);
            QXoa(); List<HeTa> he = QChay(QTang("T1", "MẶT BẰNG TẦNG 1 - KHỐI A", 1, 0, "SẢNH"), QTang("T1", "MẶT BẰNG TẦNG 1 - KHỐI B", 1, 40, "SẢNH"));
            k.Dung("TA3 14C-2 hai khối cùng tầng: hai buồng thang riêng, có nhắc", he.Count(h => h.Loai == LoaiHe.BuongThang) == 2 && qLuuY.Exists(s => s.Contains("hai mảnh")), QMoTa(he)); QXoa();
        }
    }
}
