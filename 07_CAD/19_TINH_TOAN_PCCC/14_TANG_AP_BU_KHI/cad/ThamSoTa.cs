// Phép tính 14 tăng áp – bù khí — ô nhập của một hệ: tên, đơn vị, mặc định, miền, căn cứ. File THUẦN. C# 5.
// Trị số QCVN 06, EN lấy ở 03_DU_LIEU_TINH/tang_ap.json; "quy ước" là của plugin, chưa có nguyên văn.
using System;
using System.Collections.Generic;
using TKPCCC.TinhToan.HutKhoi;

namespace TKPCCC.TinhToan.TangAp
{
    /// Một loại khoang đệm trong D.10. V13: D.11 đòi 1,3 m/s qua cửa mở. EiVan, EiOng: khoá trong tang_ap.json.
    public class KieuDem
    {
        public string Ten, Diem, EiVan, EiOng; public bool V13;
        public KieuDem(string diem, string ten, bool v13, string eiVan, string eiOng) { Diem = diem; Ten = ten + " (D.10 " + diem + ")"; V13 = v13; EiVan = eiVan; EiOng = eiOng; }
    }

    public static class ThamSoTa
    {
        const string D = "QCVN 06 phụ lục D, ", QU = "quy ước plugin", MAU = "bảng tính mẫu", EN = "tham khảo EN 12101-6", CAT = "catalogue";
        const string CHO = "Số tạm tính: thay bằng số thật";
        public static readonly string[] TEN_LOAI = { "Buồng thang N2", "Giếng thang máy", "Khoang đệm", "Bù khí" };
        public static readonly string[] CACH = { "Cách A: vận tốc + khe hở (bảng tính mẫu)", "Cách B: theo chữ D.11" };
        public static readonly string[] BU = { "Cưỡng bức (quạt)", "Tự nhiên (lỗ mở)" };

        /// Theo thứ tự mục của ô TA_KIEU. D.11 nêu 1,3 m/s cho lối vào thang N2, N3, thang bộ loại 2, sảnh thông tầng từ hầm, trước sảnh thang máy gara ngầm.
        public static readonly KieuDem[] KIEU =
        {
            new KieuDem("d", "Khoang đệm buồng thang N3", true, "ei_van_n", "ei_ong_n"),
            new KieuDem("h", "Khoang đệm buồng thang N2", true, "ei_van_n", "ei_ong_n"),
            new KieuDem("b", "Khoang đệm thang máy chữa cháy", false, "ei_van_ccc", "ei_ong_ccc"),
            new KieuDem("m", "Sảnh thang máy tầng hầm", true, "ei_van_khac", "ei_ong_trong"),
            new KieuDem("e", "Khoang đệm thang máy vào gara ngầm", true, "ei_van_n", "ei_ong_n"),
            new KieuDem("f", "Khoang đệm cầu thang từ hầm lên tầng 1", true, "ei_van_khac", "ei_ong_trong"),
            new KieuDem("g", "Khoang đệm vào sảnh thông tầng, khu bán hàng từ hầm", true, "ei_van_khac", "ei_ong_trong"),
            new KieuDem("j", "Khoang đệm ngăn gara với phòng khác", false, "ei_van_n", "ei_ong_n"),
            new KieuDem("k", "Khoang đệm gara với đường dốc kín", false, "ei_van_n", "ei_ong_n"),
            new KieuDem("l", "Khoang đệm tiền sảnh từ buồng thang N2", true, "ei_van_n", "ei_ong_n"),
            new KieuDem("b, h", "Khoang đệm chung thang máy chữa cháy và buồng thang N2, N3", true, "ei_van_ccc", "ei_ong_ccc") // D.11 đoạn sau điểm c đòi 1,3 m/s trên lối vào thang; van, ống theo loại cao hơn (D.13 b, d)
        };

        static string V(double x) { return SoVn.VietGon(x, 3); }
        static double H(string khoa) { return HangSo.So(PhienTangAp.DU_LIEU, khoa); }

        static ThamSo O(List<ThamSo> ds, string ma, string nhom, string ten, string ky, string dv, string gt, double min, double max, string canCu, string ghiChu)
        {
            ThamSo t = new ThamSo();
            t.Ma = ma; t.Nhom = nhom; t.Ten = ten; t.KyHieu = ky; t.DonVi = dv; t.GiaTri = gt; t.GiaTriMacDinh = gt; t.Nguon = t.NguonTrong = NguonSo.MacDinh;
            t.Min = min; t.Max = max; t.CanCu = canCu; t.GhiChu = ghiChu;
            ds.Add(t);
            return t;
        }
        static void Hop(List<ThamSo> ds, string ma, string nhom, string ten, string[] muc, int chon, string canCu, string ghiChu)
        {
            O(ds, ma, nhom, ten, "", "", muc[chon], double.NaN, double.NaN, canCu, ghiChu).LuaChon = muc;
        }
        static void Co(ThamSo t)
        {
            t.Kiem = delegate { int r, c; return Hk.DocCo(t.GiaTri, out r, out c) ? "" : t.Ten + ": không đọc được \"" + t.GiaTri.Trim() + "\", gõ dạng 600x300 (rộng x cao, mm)"; };
        }
        static void MotTang(ThamSo t)
        {
            t.Kiem = delegate { string loi; List<string> d = TangTa.Doc(t.GiaTri, out loi); return loi.Length == 0 && d.Count == 1 ? "" : t.Ten + ": \"" + t.GiaTri.Trim() + "\" phải là một tầng, dạng 5 hoặc B1"; };
        }
        static void Nguyen(ThamSo t)
        {
            t.Kiem = delegate
            {
                string loi; double x = SoVn.DocO(t.GiaTri, t.DonVi, out loi);
                return loi.Length > 0 ? t.Ten + ": " + loi : x == Math.Floor(x) && x >= t.Min && x <= t.Max ? "" : t.Ten + " = " + t.GiaTri + ": chỉ nhận số nguyên từ " + V(t.Min) + " tới " + V(t.Max);
            };
        }

        /// Ô của một hệ, đúng loại hệ đó; đọc JSON nên có thể ném lỗi thiếu file.
        public static List<ThamSo> Tao(LoaiHe loai, string ten)
        {
            List<ThamSo> d = new List<ThamSo>();
            const string N1 = "Hệ", N2 = "Lưu lượng", N3 = "Khe cửa đóng (một cửa chuẩn)", N4 = "Van xả áp, lực mở cửa", N5 = "Ống, miệng, quạt", N6 = "Ít khi sửa";
            bool thang = loai == LoaiHe.BuongThang, gieng = loai == LoaiHe.GiengThang, dem = loai == LoaiHe.KhoangDem, bu = loai == LoaiHe.BuKhi;

            O(d, "TA_TEN", N1, "Tên hệ", "", "", ten, double.NaN, double.NaN, "", "In ở bảng và sơ đồ; mỗi hệ một tên");
            if (dem) Hop(d, "TA_KIEU", N1, "Loại khoang đệm", Array.ConvertAll(KIEU, delegate(KieuDem k) { return k.Ten; }), 0, D + "D.10, D.11, D.13 d", "Quyết định có đòi 1,3 m/s qua cửa mở hay không và cấp EI của van, ống");
            Nguyen(O(d, "TA_TANG", N1, "Số tầng trục phục vụ", "n", "tầng", "", 1, 200, "", bu ? "Trống = 1 tầng" : "Trống = đếm theo cột Tầng của bảng cửa"));
            O(d, "TA_HT", N1, "Cao một tầng", "h", "m", "3,6", 2, 20, QU, "Để tính dài trục đứng và chênh áp do nhiệt độ");
            if (thang) MotTang(O(d, "TA_TCHAY", N1, "Tầng cháy", "", "", "", double.NaN, double.NaN, D + "D.11 b", "Dạng 5 hoặc B1. Trống = máy lấy tầng có diện tích cửa vào lớn nhất"));
            if (gieng) MotTang(O(d, "TA_TCHINH", N1, "Tầng dừng chính", "", "", "1", double.NaN, double.NaN, D + "D.11 a, D.12 c; mặc định " + QU, "Cửa thang máy ở tầng này mở, mọi tầng khác đóng"));
            if (dem || bu) Nguyen(O(d, "TA_NTC", N1, "Số tầng cấp cùng lúc", "", "tầng", "1", 1, 200, bu ? QU : D + "D.10 d, h, D.11 c", "Chỉ mở van ở tầng cháy là 1"));
            if (!bu) O(d, "TA_RONGTN", N1, "Rộng lối thoát cần qua một cửa", "", "m", "", 0.3, 10, D + "D.12 b", "Chỉ dùng cho cửa hai cánh: cánh lớn đủ rộng thì tính một cánh. Trống = tính cả hai cánh");

            if (bu)
            {
                ThamSo q = O(d, "TA_LH", N2, "Lưu lượng khói hút", "Lk", "m³/h", "", 100, 1000000, D + "D.1.6, D.14.5", "Lấy từ phép tính 13 hoặc gõ. Không có hút khói thì không được đặt hệ bù khí");
                q.Nguon = q.NguonTrong = NguonSo.Thieu;
                O(d, "TA_TK", N2, "Nhiệt độ khói", "tk", "°C", "300", 20, 1000, "TCVN 5687:2024 phụ lục H, H.3 (hành lang 300 °C)", "Để đổi lưu lượng khói ra khối lượng");
                O(d, "TA_TKK", N2, "Nhiệt độ không khí ngoài", "ta", "°C", "20", -20, 50, QU, "Không khí nóng hơn thì cần nhiều m³/h hơn");
                O(d, "TA_TILE", N2, "Tỉ lệ bù theo khối lượng", "", "%", "100", 30, 130, "mặc định " + QU, "TCVN 5687 G.7.1 khuyến nghị 85 tới 95 % cho không gian thể tích lớn; D.1.6 chỉ nói bù lại khối tích khói đã hút");
                Hop(d, "TA_BUKIEU", N2, "Cách bù", BU, 0, D + "D.14.5", "");
            }
            else
            {
                Hop(d, "TA_CACH", N2, "Cách tính", CACH, 1, thang ? D + "D.11 b; bảng tính mẫu I.4" : gieng ? D + "D.11 a; bảng tính mẫu I.1" : D + "D.11; bảng tính mẫu I.2, I.3", (thang || gieng ? "Cách B giữ " + V(H("dp_min")) + " Pa khi cửa mở" : "Cách B giữ ô Áp dư khi cửa đóng, chỗ D.11 đòi thì thêm " + V(H("v_dem")) + " m/s qua cửa mở") + ". Bảng kết quả luôn in cả hai cách");
                O(d, "TA_DP", N2, "Áp dư khi cửa đóng" + (thang || gieng ? " (cách A)" : ""), "ΔP", "Pa", "30", 1, 500, MAU + "; miền " + D + "D.12 a", "Từ " + V(H("dp_min")) + " tới " + V(H("dp_max")) + " Pa");
                if (thang || gieng) O(d, "TA_V", N2, "Vận tốc qua cửa mở (cách A)", "v", "m/s", thang ? "1,3" : "2", 0.1, 10, MAU + (thang ? " I.4" : " I.1"), "");
            }
            O(d, "TA_DUPHONG", N2, "Dự phòng", "", "%", "0", 0, 100, QU, "Cộng cùng phần rò ống");
            O(d, "TA_RO", N2, "Rò qua thành ống", "", "%", V(H("ro_ong")), 0, 100, EN + ", 15.2.12", "Quạt phải cấp thêm phần này");
            O(d, "TA_Q", N2, "Lưu lượng quạt gõ đè", "Q", "m³/h", "", 100, 1000000, "người dùng nhập", "Trống = làm tròn lên từ số tính. Gõ số thì thuyết minh in cả hai");

            if (!bu)
            {
                O(d, "TA_KHE_VAO", N3, "Một cánh, mở vào vùng tăng áp", "Ae0", "m²", V(H("khe_vao")), 0.0005, 1, EN + ", Bảng A.3", "Cửa 2 x 0,8 m; cỡ khác nhân theo chu vi. Bảng tính mẫu gán 0,02 cho cửa mở vào, ngược với EN");
                O(d, "TA_KHE_RA", N3, "Một cánh, mở ra", "Ae0", "m²", V(H("khe_ra")), 0.0005, 1, EN + ", Bảng A.3", "Cửa 2 x 0,8 m; cỡ khác nhân theo chu vi. Bảng tính mẫu gán 0,01 cho cửa mở ra, ngược với EN");
                O(d, "TA_KHE_DOI", N3, "Hai cánh", "Ae0", "m²", V(H("khe_doi")), 0.0005, 1, EN + ", Bảng A.3", "Cửa 2 x 1,6 m; cỡ khác nhân theo chu vi và khe giữa");
                O(d, "TA_KHE_TM", N3, "Cửa thang máy", "Ae0", "m²", V(H("khe_tm")), 0.0005, 1, EN + ", Bảng A.3", "Không đổi theo cỡ cửa; có catalogue thì gõ lại");

                O(d, "TA_AVAN", N4, "Diện tích thông thoáng van xả áp chọn", "Av", "m²", "", 0.001, 50, CAT, "Một cỡ cho mọi tầng. Trống = máy đề xuất cỡ cho từng tầng");
                O(d, "TA_FDC", N4, "Lực tay co thuỷ lực", "Fdc", "N", "", 0, 500, CAT, "Trống = chỉ in lực do áp dư");
                O(d, "TA_DTAY", N4, "Tay nắm cách mép cánh", "d", "m", "0,06", 0, 0.25, QU, "");
            }
            if (thang || gieng)
            {
                O(d, "TA_TNGOAI", N4, "Nhiệt độ ngoài", "tn", "°C", "", -30, 60, "vật lý: Δρ·g·h", "Trống = không xét chênh áp theo tầng do nhiệt độ");
                O(d, "TA_TTRONG", N4, "Nhiệt độ trong trục thang", "tt", "°C", "", -30, 60, "vật lý: Δρ·g·h", "Gõ cả hai nhiệt độ mới tính");
            }
            if (bu)
            {
                const string VT = "Vị trí lỗ, miệng bù";
                O(d, "TA_ALO", VT, "Diện tích thông khí lỗ chọn", "A", "m²", "", 0.01, 1000, D + "D.14.5 a", "Bù tự nhiên; chỉ kể phần lỗ nằm dưới lớp khói. Trống = chỉ in diện tích cần");
                Hop(d, "TA_NGUOI", VT, "Người thoát nạn qua lỗ bù", new string[] { "Có", "Không" }, 0, D + "D.14.5 a", "Lỗ người không thoát qua thì không giới hạn 6 m/s");
                O(d, "TA_YK", VT, "Cao mép dưới lớp khói", "Y", "m", "", 0.5, 50, D + "D.10 i, D.14.5 a", "Từ sàn");
                O(d, "TA_YLO", VT, "Cao mép trên lỗ, miệng bù", "", "m", "", 0.05, 50, D + "D.10 i, D.14.5 a", "Từ sàn; phải nằm dưới lớp khói");
                O(d, "TA_YHUT", VT, "Cao mép dưới miệng hút khói", "", "m", "", 0.5, 50, D + "D.13 f", "Từ sàn; cách miệng bù ít nhất " + V(H("cach_dung")) + " m theo phương đứng");
            }

            Hop(d, "TA_QUAT", N5, "Vị trí quạt", new string[] { "Trên mái", "Dưới cùng" }, 0, D + "D.13 a", "");
            O(d, "TA_VO", N5, "Vận tốc lớn nhất trong ống", "V", "m/s", "12", 1, 40, MAU, "Chưa có nguyên văn quy chuẩn");
            O(d, "TA_CAO", N5, "Cạnh ngắn lớn nhất của trục", "", "mm", "600", 200, 3000, QU, "Theo hộp kỹ thuật");
            Co(O(d, "TA_CO", N5, "Cỡ trục đứng", "", "mm", "", double.NaN, double.NaN, "", "Dạng 600x600; trống = máy chọn, một cỡ cho cả trục"));
            O(d, "TA_CAONH", N5, "Cao ống nhánh lớn nhất", "", "mm", gieng ? "600" : "300", 200, 2000, QU, "");
            Nguyen(O(d, "TA_NMT", N5, gieng ? "Số miệng cấp vào giếng" : "Số miệng mỗi tầng", "", "cái", "1", 1, 50, QU, ""));
            O(d, "TA_VM", N5, "Vận tốc lớn nhất qua miệng", "V", "m/s", "6", 0.5, 40, MAU, "Tính trên cả diện tích miệng");
            Co(O(d, "TA_MIENG", N5, "Cỡ miệng cấp", "", "mm", "", double.NaN, double.NaN, "", "Dạng 1000x500; trống = máy chọn"));
            O(d, "TA_LNH", N5, "Dài ống nhánh", "L", "m", "1", 0, 200, QU, CHO);
            O(d, "TA_LX", N5, "Dài ống ngoài trục đứng", "L", "m", "5", 0, 500, QU, "Từ cửa lấy gió qua quạt tới đầu trục. " + CHO);
            Nguyen(O(d, "TA_NCO", N5, "Số co 90° ở phần đó", "", "cái", "2", 0, 50, QU, CHO));
            O(d, "TA_DPM", N5, "Tổn thất miệng cấp + OBD", "ΔP", "Pa", "30", 0, 2000, "như phép tính 13", CHO);
            Nguyen(O(d, "TA_NVAN", N5, "Số van ngăn cháy trên tuyến", "", "cái", dem || bu ? "1" : "0", 0, 20, D + "D.13 d, e", ""));
            O(d, "TA_DPV", N5, "Tổn thất một van", "ΔP", "Pa", "30", 0, 2000, "như phép tính 13", CHO);
            O(d, "TA_DPL", N5, "Tổn thất louver lấy gió", "ΔP", "Pa", "30", 0, 2000, QU, CHO);
            O(d, "TA_H", N5, "Cột áp quạt chọn", "H", "Pa", "", 10, 5000, "người dùng nhập", "Trống = gợi ý làm tròn lên bội 50 Pa");
            O(d, "TA_KCLAY", N5, "Cửa lấy gió cách cửa xả khói", "", "m", "", 0, 1000, D + "D.13 c", "Ít nhất " + V(H("cach_xa")) + " m. Trống = chỉ nhắc");

            Hop(d, "TA_KRE", N6, "Kiểu rẽ nhánh từ trục", new string[] { "Tê vát 45°", "Chạc cong 90°, r/W = 1" }, 0, "ASHRAE SR5-13, SR5-5; SR5-1", "Máy tra theo tỉ số lưu lượng, tiết diện từng tầng");
            O(d, "TA_CRE", N6, "Hệ số rẽ nhánh gõ đè", "Co", "", "", 0, 20, "người dùng nhập", "Trống = tra bảng ASHRAE. Gõ số thì nhân áp động đoạn trục cuối, bỏ tổn thất đi thẳng qua các tầng");
            ThamSoHk.PhuKienThem(O(d, "TA_PK", N6, "Phụ kiện thêm ở ống ngoài trục", "", "", "", double.NaN, double.NaN, "ASHRAE 2001, chương 34", ThamSoHk.GHI_PK));
            O(d, "TA_NHAM", N6, "Độ nhám thành ống", "ε", "mm", "0,09", 0.01, 10, "tôn mạ kẽm, như phép tính 13", "Giếng xây trát thì gõ lớn hơn");
            O(d, "TA_ETA", N6, "Hiệu suất chung của quạt", "η", "", "0,5", 0.1, 1, QU, "Công suất chỉ để tham khảo");
            return d;
        }
    }
}
