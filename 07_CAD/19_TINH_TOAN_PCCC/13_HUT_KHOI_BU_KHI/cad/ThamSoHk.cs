// Phép tính 13 hút khói — ô nhập: tên, đơn vị, mặc định, miền, căn cứ. Mã HK_V* của riêng từng vùng; ô công trình chung mọi hệ của lệnh tự động; còn lại dùng chung cho cả hệ. File THUẦN. C# 5.
// Trị số quy chuẩn lấy ở 03_DU_LIEU_TINH/hut_khoi.json; mặc định ghi "quy ước" là của plugin, chưa có nguyên văn.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class ThamSoHk
    {
        const string H = "TCVN 5687:2024 phụ lục H, ", D = "QCVN 06 phụ lục D, ", QU = "quy ước plugin", MAU = "bảng mẫu cột áp quạt", CAT = "catalogue";
        const string CHO = "Số tạm tính: thay bằng số thật rồi dấu * mới hết. Xác nhận đúng số mặc định thì gõ lại, vd 5,0";

        static ThamSo O(List<ThamSo> ds, string ma, string nhom, string ten, string ky, string dv, string gt, double min, double max, string canCu, string ghiChu)
        {
            ThamSo t = new ThamSo();
            t.Ma = ma; t.Nhom = nhom; t.Ten = ten; t.KyHieu = ky; t.DonVi = dv; t.GiaTri = gt; t.GiaTriMacDinh = gt; t.Nguon = t.NguonTrong = NguonSo.MacDinh;
            t.Min = min; t.Max = max; t.CanCu = canCu; t.GhiChu = ghiChu;
            ds.Add(t);
            return t;
        }
        static ThamSo Hop(List<ThamSo> ds, string ma, string nhom, string ten, string[] muc, int chon, string canCu, string ghiChu)
        {
            ThamSo t = O(ds, ma, nhom, ten, "", "", muc[chon], double.NaN, double.NaN, canCu, ghiChu);
            t.LuaChon = muc;
            return t;
        }
        static string V(double x) { return SoVn.VietGon(x, 3); }

        /// Ô chung của cả hệ.
        public static List<ThamSo> TaoMacDinh()
        {
            List<ThamSo> d = new List<ThamSo>();
            const string Q = "Quạt", X = "Ống xả, trục đứng", M = "Miệng, van", G = "Ống", I = "Ít khi sửa";
            O(d, "HK_TEN", Q, "Tên hệ", "", "", "HK-01", double.NaN, double.NaN, "", "Đổi tên = sang hệ khác; tuyến đã vẽ vẫn mang tên cũ");
            Hop(d, "HK_GOP", Q, "Nhiều vùng chung quạt", new string[] { "Cộng: các vùng bật cùng lúc", "Lớn nhất: có van hoặc màn ngăn, chỉ bật vùng cháy" }, 0, "cách hiểu " + D + "D.7", "");
            O(d, "HK_Q", Q, "Lưu lượng quạt gõ đè", "Q", "m³/h", "", 100, 500000, "người dùng nhập", "Trống = dùng Q tính. Gõ số thì thuyết minh in cả hai");
            O(d, "HK_QRO", Q, "Khí rò qua van khói đóng", "Qr", "m³/h", "0", 0, 500000, "người dùng nhập", "Cộng vào Q tính. Công thức rò CHƯA CÓ NGUYÊN VĂN: tự tính rồi gõ");
            O(d, "HK_H", Q, "Cột áp quạt chọn", "H", "Pa", "", 10, 5000, "người dùng nhập", "Trống = gợi ý làm tròn lên bội 50 Pa");
            O(d, "HK_LX", X, "Chiều dài không có trên mặt bằng", "L", "m", "5", 0, 500, MAU, "Gồm trục đứng trước và sau quạt. " + CHO);
            O(d, "HK_NCX", X, "Số co 90° ở phần đó", "", "cái", "1", 0, 50, MAU, CHO);
            BanKinh(O(d, "HK_RX", X, "Co ở phần đó: bán kính tim / cao ống", "r/W", "", "0", double.NaN, double.NaN, "ASHRAE CR3-6; " + MAU, "0 = co vát như bảng mẫu; co cong thì gõ 1 (CR3-1), tổn thất nhỏ hơn nhiều"));
            O(d, "HK_CX", X, "Hệ số đầu xả", "Co", "", "1,0", 0, 20, "ASHRAE 2-1", "Miệng bằng mặt tường 0,88 (ASHRAE 2-2). " + CHO);
            O(d, "HK_DPL", X, "Tổn thất louver, tiêu âm", "ΔP", "Pa", "0", 0, 2000, CAT, "0 = không có");
            O(d, "HK_DPM", M, "Tổn thất miệng hút + OBD", "ΔP", "Pa", "30", 0, 2000, MAU, CHO);
            O(d, "HK_NVAN", M, "Số van chặn lửa trên tuyến", "", "cái", "1", 0, 20, MAU, "");
            O(d, "HK_DPV", M, "Tổn thất một van", "ΔP", "Pa", "30", 0, 2000, MAU, CHO);
            Co(O(d, "HK_MIENG", M, "Cỡ miệng hút", "", "mm", "", double.NaN, double.NaN, "", "Dạng 400x200; trống = máy chọn theo vận tốc qua miệng"));
            Co(O(d, "HK_CO", G, "Một cỡ cho cả tuyến", "", "mm", "", double.NaN, double.NaN, "", "Dạng 400x200; trống = máy chọn từng đoạn. Nhãn sửa tay trên bản vẽ vẫn hơn ô này"));
            O(d, "HK_V", G, "Vận tốc lớn nhất trong ống", "V", "m/s", "12", 1, 40, QU, "Chưa có nguyên văn quy chuẩn");
            O(d, "HK_CAO", G, "Cao ống lớn nhất", "", "mm", "500", 200, 3000, QU, "Theo khoảng trống trên trần");
            Hop(d, "HK_EI", G, "Giới hạn chịu lửa của ống", new string[] { "EI 30", "EI 45", "EI 60", "EI 120" }, 0, D + "D.9 b", "Gara kín EI 60; ống nằm ngoài khoang cháy phục vụ EI 120. Ống xả đứng máy ghi từ EI 45, nằm trong giếng ngăn cháy tương đương thì không yêu cầu. Chỉ in ra nhãn, bảng");
            O(d, "HK_D", I, "Đường kính cổ quạt", "D", "mm", "", 100, 3000, CAT, "Trống = cùng tiết diện ống, tạm tính");
            BanKinh(O(d, "HK_R", I, "Co mặt bằng: bán kính tim / bề rộng", "r/W", "", "1", double.NaN, double.NaN, "ASHRAE CR3-1; " + MAU, "0 = co vát (CR3-6)"));
            Hop(d, "HK_CANH", I, "Cánh hướng trong co vuông 90°", new string[] { "Không", "Một lớp, kiểu 1 (Co 0,11)", "Một lớp, kiểu 4 (Co 0,33)", "Hai lớp, kiểu 2 (Co 0,25)" }, 0, "ASHRAE CR3-9, CR3-12, CR3-15", "Chỉ dùng cho co vát: ô r/W bằng 0");
            Hop(d, "HK_CHAC", I, "Hai nhánh đối đầu nhập một ống", new string[] { "Tê vát 45°", "Chạc đuôi én, r/W = 1,5" }, 0, "ASHRAE ER5-3, ER5-4", "Đuôi én chỉ tính khi hai nhánh cùng cỡ, mỗi bên nửa lưu lượng");
            PhuKienThem(O(d, "HK_PK", I, "Phụ kiện thêm ở ống sát quạt", "", "", "", double.NaN, double.NaN, "ASHRAE 2001, chương 34", GHI_PK));
            O(d, "HK_VM", I, "Vận tốc lớn nhất qua miệng", "V", "m/s", "8", 0.5, 40, QU, "Chưa có nguyên văn quy chuẩn");
            O(d, "HK_NHAM", I, "Độ nhám thành ống", "ε", "mm", "0,09", 0.01, 5, "ASHRAE, tôn mạ kẽm; " + MAU, "");
            O(d, "HK_ETA", I, "Hiệu suất chung của quạt", "η", "", "0,5", 0.1, 1, QU, "Đã gồm dự phòng động cơ; công suất chỉ để tham khảo");
            O(d, "HK_TL", I, "Tỉ lệ in 1/", "", "", "100", 1, 2000, QU, "Chữ cao 2,5 mm trên giấy");
            return d;
        }

        /// Ô cấp công trình, lệnh tự động dùng để xét D.2, D.3 và ước phần ống ngoài mặt bằng.
        public static List<ThamSo> TaoCongTrinh()
        {
            List<ThamSo> d = new List<ThamSo>();
            const string N = "Công trình";
            string[] co = { "Không", "Có" };
            Hop(d, "HK_NHA", N, "Loại nhà", new string[] { "Công cộng", "Nhà ở", "Trường học, văn phòng (F4)", "Hỗn hợp", "Sản xuất, kho hạng A, B, C", "Sản xuất, kho hạng D, E" }, 0, D + "D.2 a, c", "Nhà ở tính hành lang theo công thức H.1, còn lại H.2");
            O(d, "HK_TANG", N, "Số tầng", "", "tầng", "2", 1, 150, D + "D.2 c; mặc định " + QU, "Kể cả tầng nửa hầm. Quét được nhiều mặt bằng hơn thì máy lấy số mặt bằng");
            O(d, "HK_NT_CAO", N, "Cao một tầng", "", "m", "3,6", 2, 20, QU, "Để ước chiều dài ống từ tầng lên mái; gõ thì máy ước cả chiều cao nhà theo số này");
            O(d, "HK_HPCCC", N, "Chiều cao PCCC", "", "m", "", 1, 500, D + "D.2 a", "Trống = máy ước theo số tầng: 8, 9 tầng coi là trên 28 m và nhắc xem lại");
            Hop(d, "HK_HAM", N, "Mặt bằng là hầm, nửa hầm", new string[] { "Theo tên mặt bằng", "Có", "Không" }, 0, D + "D.2 b", "Không đọc được tên mặt bằng thì máy coi là tầng nổi");
            Hop(d, "HK_THANGN", N, "Có buồng thang không nhiễm khói", new string[] { "Theo chiều cao: trên 28 m là có", "Có", "Không" }, 0, D + "D.2 d; QCVN 06, 3.4.13", "Buồng thang N1, N2, N3. Nhà thấp hơn vẫn có thể có, ví dụ từ hai tầng hầm. Nhà sản xuất, kho hạng A, B từ hai tầng thì máy coi là có");
            Hop(d, "HK_CCTD", N, "Chữa cháy tự động", new string[] { "Theo đầu phun trên bản vẽ", "Nước, bọt", "Không" }, 0, D + "D.3 a", "Theo bản vẽ: chỉ vùng có đầu phun nằm trong mới tính là có. Chọn Nước, bọt thì áp cho mọi vùng. Có thì phòng tới 200 m² được miễn (trừ hạng A, B), nhưng phòng phải hút lại tính theo chu vi đám cháy 12 m");
            Hop(d, "HK_TGTN", N, "Hành lang có thông gió tự nhiên khi cháy", co, 0, D + "D.2 c, chú thích 1, 2, 4", "Chọn Có khi cửa sổ mở được đủ theo chú thích");
            Hop(d, "HK_BCK", N, "Tầng có đầu báo cháy khói", new string[] { "Theo đầu báo trên bản vẽ", "Có", "Không" }, 0, D + "D.2 c, chú thích", "Chỉ dùng cho nhà F4 tới 6 tầng");
            Hop(d, "HK_HANG", N, "Hạng của kho, xưởng", new string[] { "A, B", "C1 tới C3", "C4 trong nhà bậc chịu lửa IV", "Hạng khác" }, 1, D + "D.2 f; mặc định " + QU, "Dùng cho kho, xưởng, phòng chưa rõ công năng. Hạng A, B không được miễn theo D.3 a");
            return d;
        }

        internal const string CAU_UOC = "Ống ngoài mặt bằng máy ước ";  // PhienHutKhoi.Tinh bỏ câu này khi người dùng đã gõ HK_LX
        internal const string CAU_LOUVER = "Chưa có tổn thất của louver, lưới côn trùng ở cửa xả: lấy theo catalogue rồi gõ ô Tổn thất louver, tiêu âm."; // bỏ khi người dùng đã gõ HK_DPL
        /// Ước phần ống ngoài mặt bằng của hệ ở một tầng: từ sàn tầng đó lên mái + 2 m, 2 co cong; tuong (quạt gắn tường ngoài, xả qua louver): không ống đứng, không co, không van như hình vẽ. Ô đã gõ thì giữ. Trả câu để in, "" khi người dùng đã gõ chiều dài.
        public static string UocNgoai(List<ThamSo> ts, List<ThamSo> congTrinh, int tang, int soTang, bool tuong = false)
        {
            const double RA_MAI = 2;                                    // m, quy ước plugin
            const string MAY = "Máy ước theo số tầng, không có trên mặt bằng. ";
            double cao = Hk.So(congTrinh, "HK_NT_CAO");
            int so = Math.Max(1, tang > 0 ? soTang - tang + 1 : soTang - tang);    // hầm: tang âm
            string dai = tuong ? "0" : V(so * cao + RA_MAI);
            foreach (string[] o in new string[][] { new string[] { "HK_LX", dai }, new string[] { "HK_NCX", tuong ? "0" : "2" }, new string[] { "HK_RX", "1" } })
            {
                ThamSo t = Hk.Tim(ts, o[0]);
                t.GiaTriMacDinh = o[1]; t.CanCu = QU; t.GhiChu = (tuong ? "Quạt gắn tường ngoài, xả thẳng qua louver. " : MAY) + CHO;
                if (t.Nguon != NguonSo.Nhap) t.GiaTri = o[1];
            }
            ThamSo van = Hk.Tim(ts, "HK_NVAN");
            van.GiaTriMacDinh = tuong ? "0" : "1"; if (van.Nguon != NguonSo.Nhap) van.GiaTri = van.GiaTriMacDinh;
            if (Hk.Tim(ts, "HK_LX").Nguon == NguonSo.Nhap) return "";
            if (tuong) return CAU_UOC + "0 m: quạt gắn tường ngoài, xả thẳng qua louver như hình vẽ nên cột áp không tính ống đứng, co, van chặn lửa. Đưa ống lên mái thì gõ ba ô Chiều dài không có trên mặt bằng, Số co 90° ở phần đó, Số van chặn lửa.";
            return CAU_UOC + dai + " m (" + so + " tầng x " + V(cao) + " m + " + V(RA_MAI) + " m): gõ đè theo mặt cắt, soát cả ô Số co 90° ở phần đó. " + PhienHutKhoi.CAU_EI_XA;
        }

        static void BanKinh(ThamSo r)
        {
            r.Kiem = delegate { string loi; double x = SoVn.DocO(r.GiaTri, "", out loi); return loi.Length > 0 ? r.Ten + ": " + loi : x == 0 || (x >= 0.5 && x <= 2) ? "" : r.Ten + " = " + r.GiaTri + ": chỉ nhận 0 (co vát) hoặc từ 0,5 tới 2"; };
        }
        internal const string GHI_PK = "Chỉ gõ thứ có thật, chưa kể ở ô khác. Dạng: mã, số tra, số lượng; cách nhau dấu chấm phẩy. Vd CR9-6 x2; CR6-1 1 0,7; CR9-4 0,5 10; CR3-17 2";
        internal static void PhuKienThem(ThamSo t)
        {
            t.Kiem = delegate { string loi; BangCoHk.PhuKienThem(t.GiaTri, 1, 1e6, out loi); return loi.Length > 0 ? t.Ten + ": " + loi : ""; };
        }
        static void Co(ThamSo t)
        {
            t.Kiem = delegate { int r, c; return Hk.DocCo(t.GiaTri, out r, out c) ? "" : t.Ten + ": không đọc được \"" + t.GiaTri.Trim() + "\", gõ dạng 400x200 (rộng x cao, mm)"; };
        }

        /// Ô của một vùng. Loại vùng chọn sẵn theo tên; congTrinh (lệnh tự động) thêm: hành lang nhà ở, có sprinkler.
        public static List<ThamSo> TaoVung(string ten, double a, List<ThamSo> congTrinh = null)
        {
            List<ThamSo> d = new List<ThamSo>();
            ThamSo t = O(d, "HK_VTEN", ten, "Tên vùng", "", "", ten, double.NaN, double.NaN, "bản vẽ", "Chữ đọc được trong phòng; sửa được");
            t.Nguon = NguonSo.BanVe;
            t = O(d, "HK_VA", ten, "Diện tích", "A", "m²", SoVn.Viet(a, 2), double.NaN, double.NaN, "bản vẽ", "Đo trên bản vẽ, đã trừ lõi thang và phòng kín nằm trong vùng");
            t.Nguon = NguonSo.BanVe; t.ChiDoc = true;
            Hop(d, "HK_VLOAI", ten, "Loại vùng, vật cháy", Hk.LOAI_VUNG, 0, H + "H.1, H.2, H.3", "γ là trọng lượng riêng của khói, N/m³");
            O(d, "HK_VY", ten, "Cao từ sàn tới mép dưới lớp khói", "Y", "m", V(HangSo.So(PhienHutKhoi.DU_LIEU, "y_mac_dinh")), 0.5, 20, H + "H.2", "Có màn ngăn khói thì lấy cao tới mép dưới của màn");
            Hop(d, "HK_VSPK", ten, "Có sprinkler", new string[] { "Không", "Có" }, 0, H + "H.2", "Có thì chu vi đám cháy lấy 12 m: phòng nhỏ tăng tới 3 lần, không phải lỗi");
            t = O(d, "HK_VB", ten, "Rộng cánh cửa lớn nhất", "B", "m", "", 0.3, 6, H + "H.1", "Cửa từ hành lang ra cầu thang hoặc ra ngoài");
            t.Nguon = t.NguonTrong = NguonSo.Thieu;
            O(d, "HK_VH", ten, "Cao cửa", "H", "m", "2,1", 1, 6, H + "H.1; mặc định " + QU, "Dưới 2 m lấy 2 m; trên 2,5 m lấy 2,5 m");
            Hop(d, "HK_VKD", ten, "Người thoát qua một cửa", new string[] { "Từ 25 người (Kd = 1)", "Dưới 25 người (Kd = 0,8)" }, 0, H + "H.1", "");
            O(d, "HK_VN", ten, "Số miệng hút", "", "cái", "", 1, 100, D + "D.6, D.7; 5.000 m³/h một miệng là " + QU, "Trống = máy chọn. Dùng khi bấm Đề xuất tuyến");
            O(d, "HK_VAM", ten, "Diện tích nhắm cho một miệng hút", "", "m²", "", 50, HangSo.So(PhienHutKhoi.DU_LIEU, "mieng_dien_tich_max"), D + "D.7; 600 m² là đề xuất từ bản vẽ mẫu", "Kho, xưởng máy điền 600; trống = chia theo 5.000 m³/h một miệng");
            Hop(d, "HK_VHUT", ten, "Hút khói vùng này", new string[] { "Theo luật", "Có", "Không" }, 0, D + "D.2, D.3", "Chỉ lệnh tự động dùng; chọn Có, Không thì thắng máy");
            PhanLoaiHk.DatO(d, PhanLoaiHk.LoaiTheoTen(ten, congTrinh), congTrinh);
            return d;
        }
    }
}
