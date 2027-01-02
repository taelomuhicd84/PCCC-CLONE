// Plugin AutoCAD 2021 (.NET Framework 4.8) — thư viện block PCCC, vẽ thiết bị/ống, bóc khối lượng gửi runner,
// bảng thống kê, vùng bảo vệ.
// Biên dịch bằng csc.exe có sẵn trong Windows (C# 5): không dùng $"", ?., nameof, out var.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Web.Script.Serialization;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application; // Core: chạy được cả trong accoreconsole (không giao diện)

[assembly: CommandClass(typeof(TKPCCC.Lenh))]
[assembly: ExtensionApplication(typeof(TKPCCC.KhoiDong))]

namespace TKPCCC
{
    public class VatTu
    {
        public string ma { get; set; }
        public string ten { get; set; }
        public string dvt { get; set; }
        public string he { get; set; }
        public string linh_vuc { get; set; } // menu thư viện block: "Kiến trúc" | "Xây dựng" | "PCCC"; trống = PCCC (người dùng 26/11)
        public string loai { get; set; }
        public string ky_hieu { get; set; }
        public bool chu_thich { get; set; } // ký hiệu chú thích (mũi tên chiều nước, trục ống đứng): vẽ được, không đếm vào khối lượng
        // Chỉ cho mã dây vẽ trên sơ đồ nguyên lý (SoDo.cs): tên layer, loại đường, màu ACI khi phải tạo layer mới.
        public string layer_so_do { get; set; }
        public string net { get; set; }
        public int mau { get; set; }
    }

    public class FileDanhMuc
    {
        public Dictionary<string, string> he { get; set; }
        public List<VatTu> vat_tu { get; set; }
    }

    /// Báo đã nạp khi NETLOAD hoặc tự nạp từ bundle.
    public class KhoiDong : IExtensionApplication
    {
        public void Initialize()
        {
            BanQuyen.Chan(); // chỉ bản build phat_hanh chặn lệnh PCCC* khi chưa có bản quyền
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            // In đường dẫn DLL (review 15/11): biết AutoCAD đang chạy bản bundle hay bản thử; bộ test kiểm đúng bản vừa build.
            if (doc != null) doc.Editor.WriteMessage("\n[TKPCCC] Đã nạp plugin PCCC (" + Assembly.GetExecutingAssembly().Location + "). Gõ PCCC_HELP để xem lệnh.");
            // Cầu nối MCP chỉ bật trong AutoCAD có giao diện: accoreconsole không có vòng lặp thông điệp cho timer.
            try
            {
                if (System.Diagnostics.Process.GetCurrentProcess().ProcessName.ToLowerInvariant() == "acad")
                {
                    Cau.BatDau();
                    // Bảng block (TKPCCC.UI.dll, lệnh PCCC_BLOCK) cần acmgd nên chỉ nạp ở đây: người dùng NETLOAD một file TKPCCC.Cad.dll là đủ.
                    string ui = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "TKPCCC.UI.dll");
                    if (File.Exists(ui)) ExtensionLoader.Load(ui);
                }
            }
            catch (System.Exception ex) { if (doc != null) doc.Editor.WriteMessage("\n[TKPCCC] Không nạp được palette (TKPCCC.UI.dll): " + ex.Message); }
        }

        public void Terminate() { }
    }

    public partial class Lenh // các file khác trong 07_CAD/src (Spec.cs...) là phần nối của lớp này
    {
        const string TAG_MA = "MA_VT";
        const string TIEN_TO_LAYER = "PCCC_";
        const string KIEU_CHU = "PCCC_ARIAL"; // chữ TrueType để hiện được tiếng Việt (txt.shx không có dấu)

        // vat_tu.json (build.bat chép vào) nằm cạnh DLL.
        static string ThuMuc { get { return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location); } }
        // Người dùng 26/11: PCCC_Blocks.dwg, block_alias.json (người dùng sửa) ở 07_CAD/15_THU_VIEN_BLOCK/01_PCCC của repo, suy từ
        // nguon_vat_tu.txt (build.bat ghi <repo>\07_CAD\..\03_DU_LIEU\vat_tu.json). Không có repo (bản phát hành): bản chép cạnh DLL.
        static string ThuMucBlockPccc
        {
            get
            {
                try
                {
                    string f = Path.Combine(ThuMuc, "nguon_vat_tu.txt");
                    if (File.Exists(f))
                    {
                        string d = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(File.ReadAllText(f).Trim())), "07_CAD", "15_THU_VIEN_BLOCK", "01_PCCC");
                        if (Directory.Exists(d)) return d;
                    }
                }
                catch (System.Exception) { } // đường dẫn hỏng: dùng bản cạnh DLL
                return ThuMuc;
            }
        }
        static string FileThuVien { get { return Path.Combine(ThuMucBlockPccc, "PCCC_Blocks.dwg"); } }

        // ---------- Lệnh: bọc bắt lỗi để không hiện hộp "Unhandled exception" của AutoCAD ----------

        [CommandMethod("PCCC_HELP")] public void LenhHelp() { Chay(TroGiup); }
        [CommandMethod("PCCC_LIB")] public void LenhLib() { Chay(NapThuVien); }
        [CommandMethod("PCCC_DAT")] public void LenhDat() { Chay(DatThietBi); }
        [CommandMethod("PCCC_ONG")] public void LenhOng() { Chay(VeOng); }
        [CommandMethod("PCCC_GAN")] public void LenhGan() { Chay(GanBlock); }
        [CommandMethod("PCCC_BOC")] public void LenhBoc() { Chay(BocKhoiLuong); }
        [CommandMethod("PCCC_BANG")] public void LenhBang() { Chay(ChenBang); }
        [CommandMethod("PCCC_VUNGBV")] public void LenhVungBV() { Chay(VungBaoVe); }
        [CommandMethod("PCCC_SPEC")] public void LenhSpec() { Chay(ChaySpec); } // 07_CAD/06_VE_TU_DONG_AI/cad/Spec.cs
        [CommandMethod("PCCC_RAI")] public void LenhRai() { Chay(RaiTay); }     // 07_CAD/09_PCCC/01_RAI_THIET_BI/cad/Rai.cs
        [CommandMethod("PCCC_TUYEN")] public void LenhTuyen() { Chay(TuyenTay); } // 07_CAD/09_PCCC/01_RAI_THIET_BI/cad/Rai.cs
        [CommandMethod("PCCC_DAY")] public void LenhDay() { Chay(DayTay); }       // 07_CAD/09_PCCC/01_RAI_THIET_BI/cad/Rai.cs
        [CommandMethod("PCCC_THEMBLOCK")] public void LenhThemBlock() { Chay(ThemBlock); } // 07_CAD/15_THU_VIEN_BLOCK/cad/Block.cs
        /// Esc giữa lệnh dài (review 15/11): ném lỗi để transaction đang mở không commit, bản vẽ không đổi. Gọi thưa (mỗi phòng, mỗi vài trăm vòng).
        static void KiemEsc()
        {
            if (HostApplicationServices.Current.UserBreak()) throw new System.Exception("đã dừng bằng Esc, bản vẽ không đổi");
            // Người dùng 26/11: bot chat gọi vung_tu_dong 25 phòng, AutoCAD treo > 5 phút. Gói spec quá hạn thì dừng (MCP chỉ chờ 90 s).
            if (hanChot != 0 && Environment.TickCount - hanChot > 0)
                throw new System.Exception("gói spec chạy quá " + HAN_SPEC_S + " giây nên đã dừng, bản vẽ không đổi: chia gói nhỏ hơn"
                    + " (vd vung_tu_dong 3–5 điểm một lần), giảm \"ho\", hoặc thu hẹp vùng");
        }

        const int HAN_SPEC_S = 75;
        static int hanChot; // Environment.TickCount lúc hết hạn gói spec đang chạy; 0 = không giới hạn (lệnh gõ tay)
        internal static bool DangSpec { get { return hanChot != 0; } } // Cau.cs: không chạy lồng gói nền vào giữa gói đang chạy

        static void Chay(Action viec)
        {
            try { viec(); }
            catch (System.Exception ex)
            {
                Document doc = AcApp.DocumentManager.MdiActiveDocument;
                if (doc != null) doc.Editor.WriteMessage("\n[TKPCCC] Lỗi: " + ex.Message);
            }
        }

        /// Mọi lệnh gõ tay: { tên, việc làm, cách dùng }. Thêm lệnh mới thì thêm một dòng ở đây (bảng PCCC_HELP đọc mảng này).
        public static readonly string[][] DS_LENH = {
            new[] { "PCCC", "Palette chính: quy trình vẽ 6 bước, thư viện, lệnh, bot chat, cài đặt", "Gõ lệnh; chọn phân hệ ở thanh dọc trái, ô tìm lọc thẻ theo tên hoặc lệnh" },
            new[] { "PCCC_HELP", "Bảng mọi lệnh PCCC, tìm lệnh, sửa phím tắt", "Gõ chữ vào ô tìm; sửa ô Phím tắt rồi Enter là lưu cho lần sau" },
            new[] { "PCCC_TRUC", "B1: vẽ lưới trục", "Nhập nhịp X (vd 6000,6000,4500), nhịp Y, bấm điểm gốc" },
            new[] { "PCCC_TUONG", "B2, B3: vẽ tường theo tim, vách ngăn", "Nhập dày, bấm chuỗi điểm như PLINE; Vach = vách ngăn, Dong = khép kín" },
            new[] { "PCCC_CUA", "B3: cửa đi trên tường đã vẽ", "Bấm tâm cửa trên tường, nhập rộng, bấm phía cánh mở vào" },
            new[] { "PCCC_ADIM", "Dim tự động cả lưới thiết bị", "Lọc Block/Line/Pline, quét cửa sổ, 2 mốc tường (Enter bỏ qua), bấm điểm đặt đường dim" },
            new[] { "PCCC_CDIM", "Dim tiếp tục chuỗi ADIM vừa tạo", "Bấm các điểm tiếp theo" },
            new[] { "PCCC_ADIMMOC", "Bấm trước mép tường / trục cho ADIM (trang ADIM bước 1, 2)", "Nhập 1 (đầu) hoặc 2 (cuối), bấm điểm; lần PCCC_ADIM kế tiếp dùng luôn, không hỏi" },
            new[] { "PCCC_BANQUYEN", "Bản quyền: email, mã máy, key", "Nhập email, Đăng ký hoặc dán key rồi Kích hoạt; Lấy key tự động sau 5–10 phút" },
            new[] { "PCCC_TIENICH", "Tiện ích: 27 thẻ chia 6 nhóm (khu vực, xử lý, hiệu chỉnh, layer ống, kiểm tra, cài đặt)", "Mở phân hệ Tiện ích của palette; nút lọc nhóm, ô tìm theo tên hoặc mã tắt (SZ, CKC...)" },
            new[] { "PCCC_BOTRI", "Bố trí báo cháy tự động: chọn thiết bị theo TCVN, trần, mức tối ưu k", "Mở phân hệ Báo cháy của palette; BỐ TRÍ gửi PCCC_RAI điền sẵn, chỉ còn quét chọn mặt bằng" },
            new[] { "PCCC_BLOCK", "Bảng block PCCC: ký hiệu, tên, số lượng trong bản vẽ", "Bấm đúp hoặc nút xanh để đặt, nút cam để rải; chỉ có trong AutoCAD có giao diện" },
            new[] { "PCCC_LIB", "Nạp, cập nhật block PCCC từ PCCC_Blocks.dwg", "Gõ lệnh; Taomoi = cất bản cũ, tạo lại thư viện mặc định" },
            new[] { "PCCC_DAT", "Đặt thiết bị theo mã vật tư", "Nhập mã (? = danh sách, gõ một phần tên hoặc mã để tìm), bấm điểm đặt" },
            new[] { "PCCC_ONG", "Vẽ ống, dây trên layer PCCC_<mã>", "Nhập mã ống, dây (vd ONG_DN50), bấm các điểm" },
            new[] { "PCCC_RAI", "Rải thiết bị theo lưới trong phòng", "Nhập mã (đầu báo: chiều cao trần; HeSo = mức tối ưu k 50–100 %, Dam = trần có dầm > 0,3 m, XemTruoc = chỉ đếm; sprinkler: Dam ở dấu nhắc S), quét chọn mặt bằng, bấm nét phân vùng mẫu (mỗi màu một lần, Enter = tự nhận từ tường), Enter = mọi vùng hoặc bấm điểm từng vùng. HAI BƯỚC: chưa có PCCC_VUNG thì chỉ vẽ vùng rồi dừng (kiểm, sửa tay, PCCC_TACHVUNG); chạy lại, chọn cả vùng: Rai (Enter) = rải theo vùng, NhanLai = xoá vùng, nhận lại, Them = giữ vùng, bấm thêm phòng thiếu; Doicach ở dấu nhắc bấm điểm = đổi cách nhận vùng; vòng tròn đánh số layer PCCC_SOAT = chỗ cần soát; BC_BEAM vẽ tia nối hai tường" },
            new[] { "PCCC_DAM", "Vẽ dầm có thông số b x h (rộng x cao) theo tim", "Nhập b x h (vd 400x600; dầm bẹt rộng > cao thì hỏi lại), bấm điểm đầu, cuối tim từng dầm; KichThuoc = đổi cỡ; PCCC_RAI LoaiTran KhongTran chia khoang theo dầm này" },
            new[] { "PCCC_GANDAM", "Gán thông số b x h cho dầm có sẵn (nét dầm bản kết cấu, dầm PCCC_DAM)", "Nhập b x h, quét chọn line / polyline dầm; cỡ lưu trong dầm, ghi nhãn D bxh; gán lại thì sửa nhãn" },
            new[] { "PCCC_TUYEN", "Ống nhánh sprinkler kiểu xương cá", "Mã ống, hoặc TuDong = DN theo số đầu phun phía sau (bảng ong_nhanh_dn.json); chọn đầu phun, ống chính, bấm vị trí ống góp" },
            new[] { "PCCC_TRUNG", "Kiểm tra thiết bị đặt trùng (CKC)", "Quét vùng (Enter = cả bản vẽ): cùng mã cách nhau ≤ 10 mm thì khoanh đỏ trên PCCC_KIEM" },
            new[] { "PCCC_LOPCHUAN", "Kiểm tra, áp layer chuẩn thiết bị (CKL, APL)", "Quét vùng (Enter = cả bản vẽ); Co = chuyển thiết bị sai về layer PCCC_<hệ>, Khong = khoanh đỏ" },
            new[] { "PCCC_DANHSO", "Đánh số thiết bị (AN)", "Chọn thiết bị, nhập tiền tố, số bắt đầu, thứ tự XY (theo hàng) hoặc YX (theo cột)" },
            new[] { "PCCC_XOAY", "Xoay từng block quanh điểm chèn (MR)", "Chọn block, nhập góc xoay thêm (độ)" },
            new[] { "PCCC_TYLE", "Tỉ lệ từng block quanh điểm chèn (SCB)", "Chọn block, nhập hệ số" },
            new[] { "PCCC_DOIBLOCK", "Đổi block, giữ điểm, góc, tỉ lệ (SB)", "Chọn block cần thay, nhập mã thiết bị mới" },
            new[] { "PCCC_CANDIM", "Dóng hàng đường kích thước (AD)", "Chọn các dim, bấm điểm đường dim đi qua" },
            new[] { "PCCC_DOIDN", "Đổi cỡ ống DN (DN)", "Chọn đoạn ống, nhập mã ống mới (vd ONG_DN65)" },
            new[] { "PCCC_TACHVUNG", "Tách khu vực (TZ)", "Chọn vùng PCCC_VUNG, bấm 2 điểm đường tách: ra 2 vùng trở lên" },
            new[] { "PCCC_KHUVUC", "Quản lý khu vực (MZ): đặt tên vùng, tổng m²", "Bấm điểm trong vùng PCCC_VUNG, gõ tên (ghi chữ tên + m²), Enter = xong" },
            new[] { "PCCC_DIENTICH", "Diện tích phòng (DT): ranh theo tường + cửa, vách lửng / khe hở không chia", "Bấm điểm trong từng phòng, Enter = xong: vẽ ranh layer PCCC_DIEN_TICH + chữ xx,xx m², in từng phòng và tổng" },
            new[] { "PCCC_KT","Kiểm tra vùng mù đầu báo (PCKT, CKO)", "Quét phòng PCCC_VUNG + thiết bị (Enter = cả bản vẽ): % mù từng phòng theo R, khoanh đỏ điểm mù trên PCCC_KIEM_MU" },
            new[] { "PCCC_DAY", "Dây báo cháy nối tiếp thiết bị (dây loop)", "Nhập mã dây (DAY_BC), chọn thiết bị, bấm điểm đầu (tủ), điểm cuối: Enter = dừng ở thiết bị cuối, Vong = về điểm đầu" },
            new[] { "PCCC_DAYBC", "Đi dây báo cháy tự động: hệ thường hoặc hệ địa chỉ", "Chọn Thuong / DiaChi, quét chọn thiết bị một zone (kể cả module ZM, CM, R2ML), bấm tủ TTBC; dây vuông góc, layer theo trang Báo cháy" },
            new[] { "PCCC_THEMBLOCK", "Thêm block của bạn (kể cả block động) vào thư viện", "Chọn block, nhập mã vật tư mới, tên, hệ, đơn vị tính" },
            new[] { "PCCC_NAPBLOCK", "Nạp hàng loạt block từ các bản vẽ mẫu vào thư viện sưu tầm PCCC_SUU_TAM.dwg", "Nhập đường dẫn file danh sách .json; mỗi block in một dòng, block lỗi không làm hỏng block khác" },
            new[] { "PCCC_GAN", "Gán block có sẵn trong bản vẽ vào mã vật tư", "Chọn block rồi nhập mã: bóc được bản vẽ không vẽ bằng plugin" },
            new[] { "PCCC_KHOILUONG", "Bóc khối lượng đủ hệ, mở bảng sửa được", "Cả bản vẽ, vùng chọn hoặc theo khu; đọc cả block, layer của bạn; ra Excel" },
            new[] { "PCCC_KL_EXCEL", "Xuất bảng khối lượng ra Excel", "Ghi cạnh bản vẽ, 4 trang; chưa bóc thì tự bóc cả bản vẽ" },
            new[] { "PCCC_KL_BANG", "Chèn bảng khối lượng vào bản vẽ", "Bấm góc trên trái, cao chữ; chạy lại thì thay bảng cũ" },
            new[] { "PCCC_KL_BLOCK", "Block mẫu: thay bằng block của bạn, gán mã", "Gan, Nhanhet, Thay, Doiten, Trave, Thaybanve; hỏi mã rồi chọn block" },
            new[] { "PCCC_KL_LAYER", "Layer mẫu: đổi tên, tạo, gán layer của bạn", "Gan, Nhanhet, Doiten, Tao, Boten (cả bộ tên $.), Trave" },
            new[] { "PCCC_BOC", "Bóc khối lượng, gửi lên web báo giá", "Chọn vùng (Enter = cả bản vẽ), tách theo tầng, khu nếu muốn" },
            new[] { "PCCC_BANG", "Chèn bảng thống kê vào bản vẽ", "Chạy PCCC_BOC trước (bảng lấy kết quả gần nhất), bấm điểm chèn" },
            new[] { "PCCC_KYHIEU", "Chèn bảng KÝ HIỆU cho mặt bằng (chỉ thiết bị có trên tờ)", "Chọn mặt bằng (Enter = cả bản vẽ), bấm góc trên trái, cao chữ" },
            new[] { "PCCC_QUYDINH", "Chèn bảng quy định lắp đặt đầu báo (TCVN 7568-14:2025)", "Bấm góc trên trái, cao chữ; trị số lấy từ khoang_cach_rai.json" },
            new[] { "PCCC_THOATNAN", "Hatch gạch chéo ĐƯỜNG THOÁT NẠN", "Chọn polyline kín các lối thoát nạn (layer PCCC_THOAT_NAN)" },
            new[] { "PCCC_THUYETMINH", "Chèn thuyết minh theo các hệ có trên bản vẽ (văn mẫu)", "Bấm góc trên trái, cao chữ; mỗi hệ một cột, đọc lại số liệu" },
            new[] { "PCCC_VUNGBV", "Vẽ vùng bảo vệ bán kính R quanh thiết bị", "Nhập mã, bán kính R; báo thiết bị đứng lẻ" },
            // 19_TINH_TOAN_PCCC (KE_HOACH_THUY_LUC 9.2): cửa sổ tính toán + 8 lệnh thủy lực / sơ đồ + 6 lệnh hút khói + 2 lệnh ắc quy + 2 lệnh thông gió tự nhiên + 3 lệnh điện.
            new[] { "PCCC_TINHTOAN", "Mở cửa sổ TÍNH TOÁN PCCC (thủy lực TCVN 7336, sơ đồ không gian 3D, hút khói, thông gió tự nhiên, ắc quy báo cháy, sụt áp điện, nút ? công thức + căn cứ)", "Chọn hạng mục, quét bản vẽ, sửa tham số, xem kết quả + thuyết minh" },
            new[] { "PCCC_TT_THUYLUC", "Quét mạng ống sprinkler / họng nước để tính thủy lực TCVN 7336", "Khung từng tầng (Enter = cả bản vẽ), cao độ, nguồn cấp, vùng tính (hỏi lại cả bảng tầng đã nhập ở cửa sổ); quét xong cửa sổ PCCC_TINHTOAN tự mở, bấm Tính" },
            new[] { "PCCC_TT_TANG", "Thêm một tầng (khung + điểm gốc) vào bảng tầng của cửa sổ tính toán", "Bấm 2 góc khung (Enter = cả bản vẽ), rồi điểm gốc = giao trục chung; cao sàn, cao tim ống nhập ở thẻ Tầng" },
            new[] { "PCCC_TT_GAN", "Gán dữ liệu thủy lực cho ống, đầu phun còn thiếu (cao độ, DN, K, ống đứng, bỏ đoạn)", "Chọn đối tượng, chọn Caodo/Dn/K/Ongdung/Bo/Xoa, nhập giá trị; K chỉ ghi cho đầu phun, bỏ qua tủ họng, ống đứng, thiết bị khác" },
            new[] { "PCCC_TT_GHIK", "Ghi hệ số K đã sửa trong cửa sổ tính toán vào bản vẽ", "Không hỏi gì: ghi K của thẻ Đầu phun (K) vào từng đầu phun" },
            new[] { "PCCC_TT_NGUON", "Đổi nguồn cấp nước của phiên thủy lực, không quét lại", "Bấm điểm nguồn sprinkler, nguồn thứ 2, 3… nếu có nhiều trục cấp (Enter = hết), nguồn họng (Enter = giữ nguồn đang dùng)" },
            new[] { "PCCC_TT_VUNG", "Đổi vùng tính toán của phiên thủy lực, không quét lại", "Tudong (vùng bất lợi nhất), Dagiac (bấm đỉnh) hoặc Chon (polyline kín)" },
            new[] { "PCCC_TT_SDNL", "Một lần ra đủ sơ đồ chữa cháy: quét mặt bằng ống, đặt mái, tính thủy lực, vẽ sơ đồ không gian + sơ đồ nguyên lý bơm", "Khung từng mặt bằng (Enter = cả bản vẽ), cao độ, ống theo mái Phang/Keo/Giatcap, nhóm nguy cơ cháy, chỗ đặt (Enter = tự chọn)" },
            new[] { "PCCC_TT_MAI", "Đặt đường nóc mái nhà xưởng (theo kèo / giật cấp) để ống tự có cao độ; hiện, ẩn chữ cao độ", "Chọn Tudong/Chon/Hien/An/Xoa, nhập cao tim ống ở nóc và mái hiên" },
            new[] { "PCCC_MAUSODO", "Thay block, layer mẫu của sơ đồ chữa cháy (file MAU_SO_DO.dwg)", "Chọn Block/Layer/Mo/Goc; Block: gõ tên ký hiệu, chọn block trong bản vẽ; Layer: gõ loại nét, chọn một đối tượng" },
            new[] { "PCCC_TT_SODOKG", "Vẽ sơ đồ không gian tính toán (trục đo 2D + 4 bảng hồ sơ) lên bản vẽ", "Bấm Tính trong cửa sổ trước (chưa tính thì chỉ vẽ mạng, không tên nút, không bảng), rồi bấm điểm đặt sơ đồ" },
            new[] { "PCCC_TT_SODOBOM", "Vẽ sơ đồ nguyên lý cụm bơm + bảng bơm chữa cháy lên bản vẽ", "Bấm Tính trong cửa sổ trước, rồi bấm góc trên trái chỗ đặt; vẽ lại thì thay bản cũ" },
            new[] { "PCCC_TT_HUTKHOI", "Quét mặt bằng để tính hút khói: lưu lượng Q, cột áp H, ống tham khảo (TCVN 5687:2024 phụ lục H, QCVN 06 phụ lục D)", "Bấm vào từng phòng (gõ Chon để chọn polyline kín), Enter, bấm điểm đặt quạt; cửa sổ PCCC_TINHTOAN tự mở" },
            new[] { "PCCC_TT_HK_DEXUAT", "Vẽ tuyến ống hút khói máy đề xuất (chỉ để tham khảo) theo các vùng đã quét", "Quét mặt bằng, xem lưu lượng trước; đã có tuyến thì hỏi trước khi thay" },
            new[] { "PCCC_TT_HK_TUYEN", "Quét lại tuyến ống hút khói sau khi kéo sửa, hoặc nhận tuyến tự vẽ", "Enter = tuyến đã có của hệ đang mở; tự vẽ thì chọn tim ống và miệng hút" },
            new[] { "PCCC_TT_HK_VE", "Vẽ nhãn cỡ ống, số nút, bảng cột áp quạt hút khói lên bản vẽ", "Bấm góc trên trái của bảng (Enter = chỗ cũ); vẽ lại thì thay bản cũ" },
            new[] { "PCCC_TT_HK_TUDONG", "Hút khói tự động: nhận vùng, chọn vùng phải hút theo QCVN 06, tách hệ, đặt quạt, đi ống, tính, vẽ (chỉ để tham khảo)", "Bấm hai góc cửa sổ quanh các mặt bằng (Enter = cửa sổ lần trước), không hỏi gì nữa" },
            new[] { "PCCC_TT_HK_THAYBLOCK", "Thay block phụ kiện ống gió hút khói bằng block của bạn, hoặc trả về block mẫu", "Nên bấm nút Thay block ở cửa sổ Hút khói. Gõ vai trò (HK_CO, HK_TE...), rồi chọn block trên bản vẽ" },
            new[] { "PCCC_TT_TANGAP", "Quét mặt bằng các tầng để tính tăng áp buồng thang, giếng thang máy, khoang đệm và bù khí (QCVN 06 phụ lục D)", "Bấm hai góc cửa sổ quanh các mặt bằng (Enter = cửa sổ lần trước); thiếu hệ thì bấm vào phòng rồi chọn Thang / Gieng / Dem, bấm vào hệ đã nhận để bỏ, Enter là xong" },
            new[] { "PCCC_TT_TANGAP_VE", "Vẽ sơ đồ nguyên lý tăng áp, bù khí và các bảng kết quả lên bản vẽ", "Bấm góc trên trái, Enter nhận cỡ chữ mặc định; vẽ lại thì thay bản cũ" },
            new[] { "PCCC_TT_ACQUY", "Tính ắc quy dự phòng của tủ trung tâm báo cháy (TCVN 7568-14:2025, 5.13 và Phụ lục C)", "Quét vùng thiết bị của MỘT tủ (Enter = cả model space); cửa sổ PCCC_TINHTOAN tự mở, nhập dòng điện theo catalogue" },
            new[] { "PCCC_TT_ACQUY_BANG", "Vẽ bảng tính ắc quy báo cháy lên bản vẽ", "Bấm góc trên trái, cao chữ; vẽ lại cùng tên tủ thì thay bảng cũ" },
            new[] { "PCCC_TT_THONGGIO", "Chọn khu vực để tính thông gió (thoát khói) tự nhiên bằng áp suất hoặc theo NFPA 204", "Bấm vào từng phòng (gõ Chon để chọn polyline kín), Enter; tên và diện tích vào thẻ đang mở của cửa sổ PCCC_TINHTOAN, cửa sổ tự mở" },
            new[] { "PCCC_TT_THONGGIO_BANG", "Vẽ bảng tính thông gió tự nhiên và hình mặt cắt lên bản vẽ", "Bấm góc trên trái, cao chữ; vẽ lại cùng cách tính, cùng vùng, cùng tên khu vực thì thay hình cũ" },
            new[] { "PCCC_TT_DOROI", "Tính độ rọi đèn sự cố, kiểm biển exit, đề xuất chỗ thêm đèn (TCVN 13456:2022)", "Gán mã đèn bằng PCCC_GAN trước. Bấm hai góc quanh các mặt bằng (Enter = cửa sổ lần trước); cửa sổ PCCC_TINHTOAN tự mở, chọn mẫu đèn hoặc nhập quang thông, góc chiếu theo catalogue" },
            new[] { "PCCC_TT_DOROI_VE", "Vẽ bản đồ độ rọi, đèn đề xuất và bảng kết quả lên bản vẽ", "Bấm góc trên trái của chú giải và bảng (Enter = bên phải mặt bằng); vẽ lại thì thay bản cũ" },
            new[] { "PCCC_TT_AMTHANH", "Tính mức âm của chuông, còi, loa báo cháy trong từng phòng, đề xuất chỗ thêm thiết bị", "Gán mã chuông, còi, loa bằng PCCC_GAN trước. Bấm hai góc quanh các mặt bằng (Enter = cửa sổ lần trước); cửa sổ PCCC_TINHTOAN tự mở" },
            new[] { "PCCC_TT_AMTHANH_VE", "Vẽ bản đồ mức âm, thiết bị đề xuất và bảng kết quả lên bản vẽ", "Bấm góc trên trái chỗ đặt bảng; vẽ lại thì thay bản cũ" },
            new[] { "PCCC_TT_DIEN", "Tính sụt áp, chọn aptomat và cáp cho điện PCCC (QCVN 12:2014/BXD): đọc sơ đồ một sợi ra bảng lộ", "Quét vùng sơ đồ (Enter = cả model space); cửa sổ PCCC_TINHTOAN tự mở, ô trống thì máy chọn" },
            new[] { "PCCC_TT_DIEN_L", "Đo chiều dài cáp của một lộ điện trên mặt bằng", "Mở bản vẽ mặt bằng, chọn lộ rồi bấm Đo chiều dài trong cửa sổ (hoặc gõ lệnh rồi gõ tên lộ), chọn line, polyline, arc, spline" },
            new[] { "PCCC_TT_DIEN_BANG", "Vẽ bảng tính cáp, sụt áp, thiết bị bảo vệ lên bản vẽ", "Bấm góc trên trái, cao chữ; vẽ lại thì thay bảng cũ" },
            new[] { "PCCC_SPEC", "Chạy một file spec JSON (các thao tác như cad_chay)", "Nhập đường dẫn file .json; kết quả ghi <tên>.kq.json cạnh file" } };

        /// TKPCCC.UI.dll gán khi nạp trong AutoCAD có giao diện: PCCC_HELP mở bảng lệnh thay cho in chữ.
        public static Action MoBangLenh;
        /// TKPCCC.UI.dll gán: hỏi mã mà gõ "?" (hoặc chữ khớp nhiều mã) thì mở bảng chọn (tiêu đề, danh sách, chữ lọc sẵn); trả null = đóng không chọn.
        public static Func<string, List<VatTu>, string, VatTu> ChonVatTu;

        static void TroGiup()
        {
            if (MoBangLenh != null) { MoBangLenh(); return; }
            Editor ed = AcApp.DocumentManager.MdiActiveDocument.Editor;
            ed.WriteMessage("\n[TKPCCC] Thư mục dữ liệu: " + ThuMuc);
            foreach (string[] l in DS_LENH) ed.WriteMessage("\n  " + l[0].PadRight(15) + l[1] + ": " + l[2]);
        }

        // ---------- Danh mục, tiện ích ----------

        static FileDanhMuc DocDanhMuc()
        {
            string f = Path.Combine(ThuMuc, "vat_tu.json");
            if (!File.Exists(f)) throw new FileNotFoundException("Thiếu " + f + " — chạy lại 07_CAD\\build.bat để chép danh mục vật tư.");
            return new JavaScriptSerializer().Deserialize<FileDanhMuc>(File.ReadAllText(f, Encoding.UTF8));
        }

        static VatTu TimMa(FileDanhMuc dm, string ma)
        {
            return dm.vat_tu.FirstOrDefault(v => string.Equals(v.ma, ma, StringComparison.OrdinalIgnoreCase));
        }

        /// Chữ thường không dấu để tìm "dau bao khoi" ra "Đầu báo khói".
        public static string BoDau(string s)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char ch in (s ?? "").Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(ch == 'đ' || ch == 'Đ' ? 'd' : ch);
            return sb.ToString().ToLowerInvariant();
        }

        // Màu layer theo hệ để phân biệt trên bản vẽ.
        static short MauHe(string he)
        {
            switch (he)
            {
                case "BC": return 1;    // đỏ
                case "SPR": return 5;   // xanh dương
                case "HVT": return 3;   // xanh lá
                case "NUOC": return 4;  // cyan
                case "BINH": return 6;  // tím
                case "DEN": return 2;   // vàng
                case "KHOI": return 140; // các hệ dưới: như lop_mau của khoi_luong.json
                case "KHI": return 200;
                case "DIEN": return 40;
                case "LOA": return 11;
                default: return 30;     // cam: ống, dây
            }
        }

        static ObjectId DamBaoLayer(Database db, Transaction tr, string ten, short mau)
        {
            LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
            if (lt.Has(ten)) return lt[ten];
            lt.UpgradeOpen();
            LayerTableRecord l = new LayerTableRecord();
            l.Name = ten;
            using (Color c = Color.FromColorIndex(ColorMethod.ByAci, mau)) l.Color = c;
            ObjectId id = lt.Add(l);
            tr.AddNewlyCreatedDBObject(l, true);
            return id;
        }

        static ObjectId DamBaoKieuChu(Database db, Transaction tr)
        {
            TextStyleTable tst = (TextStyleTable)tr.GetObject(db.TextStyleTableId, OpenMode.ForRead);
            if (tst.Has(KIEU_CHU)) return tst[KIEU_CHU];
            tst.UpgradeOpen();
            TextStyleTableRecord s = new TextStyleTableRecord();
            s.Name = KIEU_CHU;
            s.FileName = "arial.ttf";
            s.Font = new Autodesk.AutoCAD.GraphicsInterface.FontDescriptor("Arial", false, false, 0, 0);
            ObjectId id = tst.Add(s);
            tr.AddNewlyCreatedDBObject(s, true);
            return id;
        }

        /// Hộp bao để lọc theo khung quét. Block chỉ cần MỘT đối tượng con không có hộp (kích thước ẩn trong block cửa động, căn hộ 27/12) là GeometricExtents ném lỗi cho cả block: khi đó hợp hộp các con đọc được.
        /// null: không có hộp; block thì hỏi thêm KhongHop trước khi bỏ qua.
        static Extents3d? HopBao(Entity e)
        {
            try { return e.GeometricExtents; } catch (System.Exception) { }
            BlockReference br = e as BlockReference;
            if (br == null || br.Database == null) return null;
            using (Transaction tr = br.Database.TransactionManager.StartOpenCloseTransaction()) return HopCon(tr, br, 0);
        }

        static Extents3d? HopCon(Transaction tr, BlockReference br, int sau)
        {
            Extents3d? kq = null;
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead))
            {
                Entity c = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (c == null) continue;
                Extents3d? x = null;
                try { x = c.GeometricExtents; }
                catch (System.Exception) { if (c is BlockReference && sau < 8) x = HopCon(tr, (BlockReference)c, sau + 1); }
                if (!x.HasValue) continue;
                Extents3d w = x.Value;
                w.TransformBy(br.BlockTransform);
                if (kq.HasValue) w.AddExtents(kq.Value);
                kq = w;
            }
            return kq;
        }

        /// Block không lấy được hộp bao (HopBao = null) mà bên trong có đối tượng: đọc như nằm trong khung, ghi tên vào blockKhongHop để in ra. Block rỗng thì bỏ qua như trước.
        static bool KhongHop(Entity e)
        {
            BlockReference br = e as BlockReference;
            if (br == null || br.Database == null) return false;
            using (Transaction tr = br.Database.TransactionManager.StartOpenCloseTransaction())
            {
                BlockTableRecord b = (BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead);
                if (!b.Cast<ObjectId>().Any()) return false;
                if (blockKhongHop == null) blockKhongHop = new SortedSet<string>();
                blockKhongHop.Add(b.Name);
                return true;
            }
        }
        [ThreadStatic] static SortedSet<string> blockKhongHop;

        /// Hệ số đổi đơn vị bản vẽ ra mét theo INSUNITS.
        /// INSUNITS không phải đơn vị dài đã biết (Unitless...): đoán theo khổ bản vẽ (review 15/11: bản vẽ theo mét để Unitless từng bị coi là mm,
        /// mỗi phòng 1 đầu báo mà báo "phủ kín"). Khổ (cạnh lớn của EXTMIN–EXTMAX) dưới 2 000 đơn vị thì là m, còn lại mm.
        static double HeSoMet(Database db)
        {
            switch (db.Insunits)
            {
                case UnitsValue.Meters: return 1;
                case UnitsValue.Decimeters: return 0.1;
                case UnitsValue.Centimeters: return 0.01;
                case UnitsValue.Millimeters: return 0.001;
                case UnitsValue.Inches: return 0.0254;
                case UnitsValue.Feet: return 0.3048;
            }
            string vi;
            double k = HeSoUnitless(db, out vi); // DonVi.cs: cửa có cánh, không đủ thì luật khổ cũ
            if (canhBaoDonVi != db.UnmanagedObject)
            {
                canhBaoDonVi = db.UnmanagedObject;
                try
                {
                    AcApp.DocumentManager.MdiActiveDocument.Editor.WriteMessage("\n[TKPCCC] Chú ý: INSUNITS = " + db.Insunits + ", coi bản vẽ theo "
                        + DV_TEN[Array.IndexOf(DV_M, k)] + " (đoán theo " + vi + "). Đặt INSUNITS 4 (mm) hoặc 6 (m) cho chắc. don_vi=" + DV_TEN[Array.IndexOf(DV_M, k)]);
                }
                catch (System.Exception) { }
            }
            return k;
        }
        static IntPtr canhBaoDonVi;

        /// Người dùng 16/11 (ảnh "rải linh tinh"): bản vẽ để INSUNITS 1 (inch) mà vẽ theo mm, PCCC_RAI coi 1 m = 39 đơn vị: khe cửa không khép,
        /// lòng tường thành phòng, bước rải 0,4 m (thử lại: 8 837 đầu báo trong 684 "phòng"; đặt mm thì 112 đầu, 57 phòng).
        /// 30/11 (nhà phố 70 m lọt luật khổ): đoán theo CỬA CÓ CÁNH (DonVi.cs, luật `01_TRI_THUC_VE/nhan_dang/don_vi.md`); dưới 3 cửa thì luật khổ cũ:
        /// khổ bản vẽ (EXTMIN–EXTMAX) theo INSUNITS phi lý (trên 2 km, hoặc dưới 2 m) mà theo mm (hoặc m) ra 5 m – 2 km thì đổi INSUNITS, có báo.
        /// Chỉ xét INSUNITS là đơn vị dài đã biết (Unitless thì HeSoMet đã tự đoán). Gọi đầu lệnh gõ tay, trước mọi phép đổi m sang đơn vị bản vẽ.
        static void KiemDonVi(Document doc)
        {
            Database db = doc.Database;
            UnitsValue cu = db.Insunits;
            int i0 = Array.IndexOf(DV, cu);
            if (i0 < 0) return; // Unitless...: HeSoMet tự đoán (HeSoUnitless)
            UnitsValue[] xet;
            if (daXetDv.TryGetValue(db.UnmanagedObject, out xet) && (xet[0] == cu || xet[1] == cu)) return; // đã xét, hoặc người dùng gõ lại INSUNITS cũ
            double kho; int nCua;
            System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew();
            int[] dem = DemCua(db, out kho, out nCua);
            int u = DonViTheoCua(dem, kho, i0);
            string vi;
            if (u >= 0) vi = "cua co canh " + ChuoiDem(dem);
            else
            {
                // không đủ cửa: luật khổ cũ (16/11), giữ nguyên EXTMIN-EXTMAX như trước
                Point3d a = db.Extmin, b = db.Extmax;
                if (!(b.X > a.X && b.Y > a.Y)) return;
                kho = Math.Max(b.X - a.X, b.Y - a.Y);
                double met = kho * DV_M[i0];
                u = met > 2000 && kho * 0.001 >= 5 && kho * 0.001 <= 2000 ? 3 : met < 2 && kho >= 5 && kho <= 2000 ? 0 : i0;
                vi = "kho " + Math.Round(kho).ToString(CultureInfo.InvariantCulture);
            }
            UnitsValue moi = DV[u];
            daXetDv[db.UnmanagedObject] = new[] { moi, cu };
            if (moi == cu) return;
            db.Insunits = moi;
            doc.Editor.WriteMessage("\n[TKPCCC] Chú ý: INSUNITS = " + (int)cu + " (" + cu + ") không khớp hình (" + vi + ", " + w.ElapsedMilliseconds
                + " ms): đã đặt INSUNITS = " + (int)moi + " (" + DV_TEN[u] + "). Sai thì gõ INSUNITS " + (int)cu + " đặt lại. don_vi=" + DV_TEN[u]
                + " don_vi_doi=" + (int)cu + "->" + (int)moi);
        }
        /// Tên đơn vị bản vẽ cho kết quả spec ("don_vi"): đơn vị đoán thì thêm " (doan)".
        static string TenDonVi(Database db)
        {
            switch (db.Insunits)
            {
                case UnitsValue.Meters: return "m";
                case UnitsValue.Decimeters: return "dm";
                case UnitsValue.Centimeters: return "cm";
                case UnitsValue.Millimeters: return "mm";
                case UnitsValue.Inches: return "in";
                case UnitsValue.Feet: return "ft";
            }
            return DV_TEN[Array.IndexOf(DV_M, HeSoMet(db))] + " (doan)";
        }

        static void InDanhSach(Editor ed, IEnumerable<VatTu> ds)
        {
            foreach (VatTu v in ds) ed.WriteMessage("\n  " + v.ma.PadRight(16) + v.ten + " (" + v.dvt + ")");
        }

        /// Hỏi mã vật tư: đúng mã thì nhận; gõ 1 phần tên/mã (không cần dấu) mà chỉ khớp 1 mã thì nhận luôn.
        static VatTu HoiMa(Editor ed, FileDanhMuc dm, string loai, string loiNhac)
        {
            List<VatTu> cung = dm.vat_tu.Where(x => x.loai == loai).ToList();
            while (true)
            {
                PromptStringOptions o = new PromptStringOptions("\n" + loiNhac + " (? = danh sách, gõ 1 phần tên/mã để tìm, Enter = thoát): ");
                o.AllowSpaces = true;
                PromptResult r = ed.GetString(o);
                if (r.Status != PromptStatus.OK) return null;
                string s = r.StringResult.Trim();
                if (s == "") return null;
                if (s == "?") { VatTu c = XemDanhSach(ed, dm, cung, cung, loiNhac, ""); if (c != null) return c; continue; }
                VatTu v = cung.FirstOrDefault(x => string.Equals(x.ma, s, StringComparison.OrdinalIgnoreCase));
                if (v != null) return v;
                string k = BoDau(s);
                List<VatTu> tim = cung.Where(x => BoDau(x.ma).Contains(k) || BoDau(x.ten).Contains(k)).ToList();
                // Gõ đúng cả tên ("dau bao nhiet") thì nhận mã đó, dù tên khác chứa nó ("Đầu báo nhiệt địa chỉ").
                List<VatTu> dungTen = tim.Where(x => BoDau(x.ten) == k).ToList();
                if (dungTen.Count == 1) tim = dungTen;
                if (tim.Count == 1) { ed.WriteMessage("\n  -> " + tim[0].ma + "  " + tim[0].ten); return tim[0]; }
                if (tim.Count == 0) ed.WriteMessage("\nKhông có mã/tên nào chứa \"" + s + "\". Gõ ? để xem danh sách.");
                else
                {
                    ed.WriteMessage("\nCó " + tim.Count + " mã khớp" + (ChonVatTu == null ? ", gõ đúng mã:" : "."));
                    VatTu c = XemDanhSach(ed, dm, cung, tim, loiNhac, s);
                    if (c != null) return c;
                }
            }
        }

        /// Có TKPCCC.UI.dll: mở bảng chọn cả danh sách, lọc sẵn theo chữ đã gõ; accoreconsole: in các mã khớp ra dòng lệnh. Trả null = hỏi lại.
        static VatTu XemDanhSach(Editor ed, FileDanhMuc dm, List<VatTu> tatCa, List<VatTu> khop, string loiNhac, string loc)
        {
            if (ChonVatTu == null) { InDanhSach(ed, khop); return null; }
            if (tatCa.Any(x => x.loai == "block"))
                try { CapNhatAnhBlock(dm); } catch (System.Exception) { } // ảnh xem trước lỗi vẫn cho chọn, chỉ thiếu ký hiệu
            VatTu v = ChonVatTu(loiNhac, tatCa, loc);
            if (v != null) ed.WriteMessage("\n  -> " + v.ma + "  " + v.ten);
            return v;
        }

        // ---------- Thư viện block ----------

    }
}
