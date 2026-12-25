// KieuDien.cs — kiểu dữ liệu chung của phép tính 19 (sụt áp, thiết bị đóng cắt): một lộ điện và bảng cột của nó, kết quả của lộ, chữ và nét đọc từ bản vẽ,
// mô hình bảng nhiều tầng tiêu đề. File thuần: thử được ngoài AutoCAD.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.Dien
{
    /// Một cột của bảng lộ. Lưới giao diện, JSON, gộp lần quét lại, nút ? đều đi từ bảng CotLo.Ds.
    public class CotLo
    {
        public string Ma, Ten, DonVi, GoiY;         // GoiY: ô để trống nghĩa là gì
        public bool LaSo;                           // ô số: đọc bằng SoVn.DocO, miền [Min; Max]
        public double Min = double.NaN, Max = double.NaN;
        public string[] Chon;                       // khác null: hộp chọn
        public int Rong;                            // bề rộng cột trên lưới, điểm ảnh ở 96 dpi

        static CotLo Chu(string ma, string ten, int rong, string goiY, params string[] chon)
        {
            CotLo c = new CotLo(); c.Ma = ma; c.Ten = ten; c.DonVi = ""; c.Rong = rong; c.GoiY = goiY; c.Chon = chon.Length == 0 ? null : chon; return c;
        }
        static CotLo So(string ma, string ten, string donVi, int rong, double min, double max, string goiY)
        {
            CotLo c = Chu(ma, ten, rong, goiY); c.DonVi = donVi; c.LaSo = true; c.Min = min; c.Max = max; return c;
        }

        public static readonly CotLo[] Ds =
        {
            Chu("TU", "Từ", 110, "Tủ cấp điện cho lộ này. Lộ gõ tay để trống: nhận điện từ tủ nguồn (ô Tên tủ nguồn). Lộ quét về để trống: chưa rõ tủ cấp, gõ tên tủ."),
            Chu("DEN", "Đến", 110, "Tủ hoặc thiết bị nhận điện. Bắt buộc, mỗi lộ một tên."),
            Chu("TEN", "Tên phụ tải", 170, "Tên đầy đủ, in ra bảng và thuyết minh."),
            Chu("LOAI", "Loại tải", 90, "Trống: máy đoán theo tên. TU = cấp cho tủ phân phối.", "", "DEN", "DIEU_KHIEN", "DONG_CO", "TU"),
            Chu("PHA", "Pha", 45, "Trống: theo số cực, số lõi, lộ nhận điện; không có thì 1 pha.", "", "1", "3"),
            So("P", "P", "kW", 60, 0.001, 5000, "Công suất đặt. Trống: cộng các lộ nhận điện từ tủ này, trừ động cơ dự phòng; động cơ dự phòng lớn hơn tổng đó thì lấy nó."),
            So("KC", "Kc", "%", 50, 1, 100, "Hệ số nhu cầu. Trống: 100 %."),
            So("COS", "cosφ", "", 50, 0.1, 1, "Trống: theo ô cosφ mặc định; lộ cấp cho tủ: gộp từ các lộ nhận điện."),
            So("ETA", "η", "", 45, 0.1, 1, "Hiệu suất động cơ. Trống: 1."),
            So("IST", "Ikđ/Idm", "", 60, 1, 15, "Bội số dòng khởi động của động cơ. Trống: chưa kiểm lúc khởi động, có cảnh báo."),
            Chu("TB", "Thiết bị", 65, "Trống: máy chọn.", "", "MCB", "MCCB", "ACB"),
            So("CUC", "Pole", "P", 45, 1, 4, "Số cực. Trống: máy chọn."),
            So("AF", "AF", "A", 50, 1, 6300, "Cỡ khung. Trống: máy chọn, MCCB từ 100 A."),
            So("AT", "AT", "A", 50, 1, 6300, "Dòng định mức của thiết bị (In). Trống: máy chọn."),
            So("ICU", "Icu", "kA", 50, 0.5, 200, "Khả năng cắt. Trống: máy chọn khi biết máy biến áp."),
            Chu("VT", "Đặt ở", 60, "DAU = đầu đường dây, trong tủ cấp điện (trống cũng là DAU). CUOI = cuối đường dây, trong tủ nhận điện.", "", "DAU", "CUOI"),
            Chu("CAP", "Loại cáp", 130, "Trống: theo ô loại cáp mặc định. Tên cáp quyết định cách điện: XLPE, CXV là XLPE; PVC, CV, CVV, VV là PVC."),
            So("SOI", "Số cáp", "", 50, 1, 6, "Số cáp đi song song cho một lộ. Cáp một lõi: số sợi của MỖI pha. Trống: 1, máy tăng khi một cáp không đủ tải."),
            Chu("LOI", "Lõi", 45, "Trống: cách lắp B1, F 1C; cách khác: 1 pha 2C; 3 pha động cơ hoặc không có trung tính 3C; 3 pha khác 4C.", "", "1C", "2C", "3C", "4C"),
            So("S", "Dây pha", "mm²", 60, 0.5, 630, "Trống: máy chọn."),
            So("N", "Trung tính", "mm²", 65, 0, 630, "Tính cho mỗi cáp. 0 = không có dây trung tính. Trống: máy chọn bằng dây pha (động cơ 3 pha: 0)."),
            So("PE", "PE", "mm²", 50, 0, 630, "Tính cho mỗi cáp. 0 = bản vẽ không ghi dây PE. Trống: máy chọn, nhỏ nhất 2,5 mm², cáp đi hở (cách lắp C, E, F) 4 mm²."),
            Chu("CACH", "Cách lắp", 60, "Trống: theo ô cách lắp mặc định.", "", "B1", "B2", "C", "E", "F", "D"),
            So("L", "L", "m", 60, 0.1, 5000, "Chiều dài cáp một chiều. Đo trên mặt bằng bằng nút Đo chiều dài hoặc gõ tay."),
        };
        public static CotLo Tim(string ma) { foreach (CotLo c in Ds) if (c.Ma == ma) return c; return null; }
    }

    /// Một lộ điện = một thiết bị đóng cắt + một đoạn cáp, từ tủ TU tới DEN. Ô là chuỗi như người dùng gõ; ô trống = plugin chọn (KqLo.DeXuat).
    public class LoDien
    {
        readonly Dictionary<string, string> o = new Dictionary<string, string>();
        public string this[string ma]
        {
            get { string v; return o.TryGetValue(ma, out v) ? v : ""; }
            set { o[ma] = (value ?? "").Trim(); }
        }
        public HashSet<string> Tay = new HashSet<string>(); // ô người dùng đã sửa: quét lại không đè
        public bool ThemTay;                                // lộ người dùng thêm: quét lại không xoá
        public string KhoaQuet = "", DenQuet = "";          // tủ|tên gốc|thứ tự trong tủ, ô Đến như bản vẽ ghi: đổi tên bằng tay rồi quét lại vẫn khớp. Rỗng: không phải lộ quét về
        public string DenGoc = "";                          // tên trên bản vẽ khi bộ đọc sơ đồ đã thêm số vào ô Đến vì trùng tên; rỗng: ô Đến đúng như bản vẽ ghi
        public string DenCu = "";                           // tên ngay trước khi ô Đến bị xoá trắng: gõ tên mới thì lộ con còn theo
        public int SoCung;                                  // số lộ cùng tủ, cùng tên gốc ở lần quét gần nhất có tủ đó
        public bool KhongConBv;                             // không có trong vùng quét gần nhất, giữ lại vì có ô sửa tay
        public KqLo Kq;                                     // kết quả lần tính gần nhất, null = chưa tính
        /// Trị số dùng để tính: ô người dùng, trống thì số plugin chọn.
        public string Dung(string ma)
        {
            string v = this[ma], d;
            return v.Length > 0 ? v : (Kq != null && Kq.DeXuat.TryGetValue(ma, out d) ? d : "");
        }
    }

    /// Kết quả của một lộ. NaN = thiếu số liệu nên chưa tính được.
    public class KqLo
    {
        public readonly Dictionary<string, string> DeXuat = new Dictionary<string, string>(); // khoá cột → trị số plugin chọn cho ô trống
        public double U = double.NaN, Ptt = double.NaN, Cos = double.NaN, Sin = double.NaN, Eta = double.NaN, Idm = double.NaN, Itt = double.NaN; // V, kW, A
        public double Icp = double.NaN, K = double.NaN, IcpK = double.NaN;      // A; Icp của MỘT cáp; K = tích Ki; IcpK = số cáp·Icp·K
        public readonly double[] Ki = { double.NaN, 1, 1, 1, 1, 1, 1 };         // Ki[1..6] = K1..K6
        public string Nhom = "";                                                // cách xếp cáp đã dùng để tra K5: THANG, MANG, TUONG, BO, RIENG; rỗng với cách lắp D
        public double SoMach = double.NaN;                                      // số mạch đi chung đã dùng để tra K5 (cách lắp D: K4)
        public double R = double.NaN, X = double.NaN;                           // Ω/km ở nhiệt độ ruột dẫn làm việc, của cả lộ: đã chia số cáp song song
        public double DuV = double.NaN, DuPt = double.NaN, CongDon = double.NaN;// V, %, % từ nguồn tới cuối lộ
        public bool DuPhong, KhongCong;                                         // động cơ dự phòng; lộ không cộng vào công suất tủ cấp điện (TCVN 9206:2012 5.9)
        public bool MotPha;                                                     // tủ 3 pha chỉ cấp một tải 1 pha: dòng, sụt áp tính theo 1 pha
        public bool DuPhiaTren;                                                 // true: CongDon đã kể hết từ tủ nguồn
        public double IkDau = double.NaN, IkCuoi = double.NaN;                  // A, ngắn mạch LỚN nhất ở đầu lộ (tủ TU) và cuối lộ (DEN); NaN khi chưa biết máy biến áp
        public double IkMin = double.NaN, NguongTu = double.NaN;                // A, ngắn mạch NHỎ nhất cuối lộ, không quá TinhDien.IkTran; dòng chắc chắn cắt tức thời
        public double DuKd = double.NaN;                                        // %, cộng dồn lúc động cơ khởi động
        public readonly List<string> KhongDat = new List<string>(), CanhBao = new List<string>(), Thieu = new List<string>(); // câu ngắn, không kèm tên lộ
    }

    /// Kết quả cả bảng. Loi khác rỗng: ô nhập sai hoặc bảng vô lý, So = null.
    public class KqDien
    {
        public readonly List<string> Loi = new List<string>();
        public readonly List<string> Thieu = new List<string>(); // "TTBC: thiếu L"; khác rỗng ⇒ chưa cho vẽ bảng, ghi thuyết minh
        public List<LoDien> Lo = new List<LoDien>();             // đã xếp: tủ nguồn trước, lộ cấp tủ rồi tới các lộ của tủ đó
        public SoTinh So;
        public readonly List<string> GhiChuBang = new List<string>(); // câu của So.GhiChu phải in cả dưới bảng trên bản vẽ
        public string BanVe = "";
        public double SBa = double.NaN, Uk = double.NaN, IkNguon = double.NaN; // kVA, %, A
    }

    /// Chữ đọc từ bản vẽ: tâm khung chữ, cao chữ, góc (độ, ngược chiều kim đồng hồ), bề dài theo hướng chữ. Trục Y hướng lên.
    public class ChuBv { public string Chu = ""; public double X, Y, Cao, Goc, Dai; }
    /// Đoạn thẳng đọc từ bản vẽ (line, từng khúc polyline).
    public class NetBv { public double X1, Y1, X2, Y2; }
    /// Kết quả hiểu một sơ đồ một sợi.
    public class KqDocSoDo
    {
        public readonly List<LoDien> Lo = new List<LoDien>();
        public double SBa = double.NaN;                          // kVA
        public readonly List<string> LuuY = new List<string>();  // chỗ đọc không chắc, bỏ qua, phải người xem lại
    }

    /// Một ô của bảng nhiều tầng tiêu đề (gộp hàng, gộp cột).
    public class ODn { public int Hang, Cot, SoHang = 1, SoCot = 1; public string Chu = ""; public MucDat Muc = MucDat.ThongTin; public bool TieuDe, DeXuat, CanTrai; }
    public class BangDn
    {
        public string Ten = "";
        public double[] Rong;                                    // bề rộng cột, bội số của cao chữ
        public int SoHang, SoHangDau;                            // tổng số hàng (cả tiêu đề), số hàng tiêu đề
        public readonly List<ODn> O = new List<ODn>();
        public readonly List<string> GhiChu = new List<string>(); // in dưới bảng
    }
}
