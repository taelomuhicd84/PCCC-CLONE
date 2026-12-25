// Thẻ của các phân hệ dạng lưới (spec addin mẫu 14/11: Chữa cháy, Đường ống, Sơ đồ, Thống kê, Hồ sơ gộp thành 2 phân hệ Chữa cháy, Thống kê).
// Mỗi dòng { nhóm, mã tắt, tên, mô tả, lệnh }: lệnh PCCC_* có sẵn hoặc "#..." việc của giao diện (BangTienIch.Chay). Thêm thẻ = thêm 1 dòng.
namespace TKPCCC
{
    static class PhanHe
    {
        public static readonly string[][] CHUA_CHAY = {
            new[] { "1", "SPK", "Rải đầu phun", "Rải sprinkler theo phòng (nhập S, m² theo TCVN 7336)", "PCCC_RAI\n" },
            new[] { "1", "DAT", "Đặt đầu phun, thiết bị", "Đặt từng cái theo mã vật tư", "PCCC_DAT\n" },
            new[] { "1", "R", "Vùng bảo vệ R", "Vòng R quanh đầu phun, báo đứng lẻ", "PCCC_VUNGBV\n" },
            new[] { "2", "TUY", "Ống nhánh xương cá", "Chọn đầu phun, ống chính, bấm ống góp", "PCCC_TUYEN\n" },
            // Người dùng 16/11: DN theo số đầu phun phía sau (03_DU_LIEU/ong_nhanh_dn.json), hai mức áp suất đầu phun.
            new[] { "2", "DN≤", "Ống nhánh tự chọn DN", "Đầu phun đến 0,5 MPa: DN theo số đầu phía sau", "PCCC_TUYEN\nTuDong\nDen05\n" },
            new[] { "2", "DN>", "Ống nhánh tự chọn DN (≥ 0,5 MPa)", "Đầu phun 0,5 MPa trở lên: DN theo số đầu", "PCCC_TUYEN\nTuDong\nTren05\n" },
            new[] { "2", "PD", "Vẽ ống theo DN", "Chọn cỡ ống DN25–DN400, vẽ tuyến", "PCCC_ONG\n" },
            new[] { "2", "DN", "Cập nhật DN", "Đổi cỡ đoạn ống đã chọn", "PCCC_DOIDN\n" },
            new[] { "2", "ADIM", "Dim đầu phun, ống", "Trang 5 bước: chuỗi dim tự động", "#adim" },
            new[] { "3", "SD", "Sơ đồ nguyên lý", "Nhờ bot chat vẽ từ mặt bằng đang mở", "#bot" },
            new[] { "3", "CKC", "Kiểm tra trùng", "Đầu phun đặt trùng điểm", "PCCC_TRUNG\n" },
            new[] { "3", "CKL", "Kiểm tra Layer", "Thiết bị sai layer PCCC_<hệ>", "PCCC_LOPCHUAN\n" } };
        public static readonly string[] NHOM_CC = { "1. BỐ TRÍ ĐẦU PHUN", "2. ĐƯỜNG ỐNG", "3. SƠ ĐỒ, KIỂM TRA" };
        public static readonly string[] NUT_CC = { "Tất cả", "1. Bố trí", "2. Đường ống", "3. Sơ đồ, kiểm tra" };

        public static readonly string[][] THONG_KE = {
            new[] { "1", "KL", "Bóc khối lượng", "Đủ hệ PCCC: thiết bị, dây, ống, van, quạt, ống gió; ra Excel", "PCCC_KHOILUONG\n" },
            new[] { "1", "BOC", "Bóc nhanh, gửi web", "Theo tầng, khu; gửi web báo giá", "PCCC_BOC\n" },
            new[] { "1", "BANG", "Chèn bảng thống kê", "Bảng từ lần bóc gần nhất", "PCCC_BANG\n" },
            new[] { "1", "GAN", "Gán block có sẵn", "Block bản vẽ khác → mã vật tư", "PCCC_GAN\n" },
            new[] { "1", "THEM", "Thêm block vào thư viện", "Block của bạn thành mã vật tư mới", "PCCC_THEMBLOCK\n" },
            new[] { "2", "AN", "Đánh số thiết bị", "Tiền tố + số tăng dần", "PCCC_DANHSO\n" },
            new[] { "2", "CKO", "Kiểm tra vùng mù", "% mù từng phòng theo R", "PCCC_KT\n" },
            new[] { "2", "CKC", "Kiểm tra trùng", "Thiết bị đặt trùng điểm", "PCCC_TRUNG\n" },
            new[] { "2", "BC", "Bố trí báo cháy", "Mở phân hệ Báo cháy", "#botri" } };
        public static readonly string[] NHOM_TK = { "1. KHỐI LƯỢNG, BẢNG", "2. HỒ SƠ, KIỂM TRA" };
        public static readonly string[] NUT_TK = { "Tất cả", "1. Khối lượng", "2. Hồ sơ, kiểm tra" };

        // Phân hệ "Tính PCCC" = dự án con 19_TINH_TOAN_PCCC (người dùng chốt 18/12, KE_HOACH_THUY_LUC 9.3 #13: 20_Tinh_PCCC bỏ khỏi build).
        public static readonly string[][] TINH_PCCC = {
            new[] { "1", "TT", "Cửa sổ tính toán PCCC", "Thủy lực, khói, tăng áp, thông gió, đèn, âm thanh, ắc quy, điện; nút ? căn cứ", "PCCC_TINHTOAN\n" },
            new[] { "1", "TL", "Quét thủy lực", "Hỏi lại bảng tầng; xong cửa sổ tự mở, bấm Tính", "PCCC_TT_THUYLUC\n" },
            new[] { "1", "SD", "Sơ đồ không gian", "Bấm Tính trước; vẽ trục đo 2D + 4 bảng hồ sơ lên bản vẽ", "PCCC_TT_SODOKG\n" },
            new[] { "1", "SD", "Sơ đồ chữa cháy (một lần)", "Quét, đặt mái kèo / giật cấp, tính, vẽ sơ đồ không gian + sơ đồ bơm", "PCCC_TT_SDNL\n" },
            new[] { "1", "MA", "Mái nhà xưởng (cao độ ống)", "Đường nóc theo kèo hoặc giật cấp; hiện, ẩn chữ cao độ, không in", "PCCC_TT_MAI\n" },
            new[] { "1", "MD", "Block, layer mẫu của sơ đồ", "Thay ký hiệu, layer bằng block, layer của mình; mở file mẫu", "PCCC_MAUSODO\n" },
            new[] { "1", "SB", "Sơ đồ nguyên lý bơm", "Bấm Tính trước; cụm bơm, bể, bảng bơm chữa cháy", "PCCC_TT_SODOBOM\n" },
            new[] { "1", "HK", "Hút khói", "Quét mặt bằng: Q, H, ống tham khảo, bảng cột áp quạt", "PCCC_TT_HUTKHOI\n" },
            new[] { "1", "HT", "Hút khói tự động", "Bấm hai góc quanh các mặt bằng: tự nhận vùng, tách hệ, đi ống", "PCCC_TT_HK_TUDONG\n" },
            new[] { "1", "TA", "Tăng áp – bù khí", "Quét mặt bằng: buồng thang, giếng thang, khoang đệm, Q, H, sơ đồ", "PCCC_TT_TANGAP\n" },
            new[] { "1", "TG", "Thông gió tự nhiên", "Chọn khu vực: cửa bù khí, cửa thoát khói, mặt phẳng cân bằng", "PCCC_TT_THONGGIO\n" },
            new[] { "1", "DR", "Độ rọi exit – đèn sự cố", "Quét mặt bằng: bản đồ độ rọi, biển exit, đề xuất thêm đèn", "PCCC_TT_DOROI\n" },
            new[] { "1", "AT", "Âm thanh chuông, còi, loa", "Quét mặt bằng: bản đồ mức âm từng phòng, đề xuất thêm loa", "PCCC_TT_AMTHANH\n" },
            new[] { "1", "AQ", "Ắc quy báo cháy", "Quét thiết bị của một tủ: dung lượng, dòng nạp, thuyết minh", "PCCC_TT_ACQUY\n" },
            new[] { "1", "DN", "Sụt áp, đóng cắt điện", "Quét sơ đồ một sợi: aptomat, cáp, sụt áp từng lộ; đo dài, vẽ bảng", "PCCC_TT_DIEN\n" },
            new[] { "2", "TANG", "Thêm tầng", "Khung + gốc, vào bảng tầng của cửa sổ", "PCCC_TT_TANG\n" },
            new[] { "2", "GAN", "Gán dữ liệu thủy lực", "Cao độ, DN, K, ống đứng, bỏ đoạn", "PCCC_TT_GAN\n" },
            new[] { "2", "K", "Ghi K vào bản vẽ", "Ghi K đã sửa ở thẻ Đầu phun (K)", "PCCC_TT_GHIK\n" },
            new[] { "2", "NG", "Đổi nguồn cấp", "Không quét lại", "PCCC_TT_NGUON\n" },
            new[] { "2", "VT", "Đổi vùng tính", "Không quét lại", "PCCC_TT_VUNG\n" } };
        public static readonly string[] NHOM_TT = { "1. TÍNH TOÁN", "2. SỬA SỐ LIỆU QUÉT" };
        public static readonly string[] NUT_TT = { "Tất cả", "1. Tính toán", "2. Sửa số liệu" };
    }
}
