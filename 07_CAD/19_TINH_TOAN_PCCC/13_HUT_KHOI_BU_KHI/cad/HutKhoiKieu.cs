// Phép tính 13 hút khói — lớp dữ liệu dùng chung của lõi tính, hình học, bản vẽ, trang và phần xuất. File THUẦN. C# 5.
// Đơn vị: mét, m³/h, Pa; cỡ ống, cỡ miệng mm (rộng x cao). Điểm = {x, y}: toạ độ WCS đổi ra mét rồi trừ gốc cục bộ của phiên.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.HutKhoi
{
    /// Một vùng hút khói (phòng, hành lang).
    public class VungHk
    {
        public List<double[]> Bien = new List<double[]>();              // đa giác, không lặp đỉnh đầu
        public List<List<double[]>> Lo = new List<List<double[]>>();    // lõi thang, phòng kín nằm trong vùng
        public double A;                                                // m², đã trừ lỗ
        public List<ThamSo> Ts = new List<ThamSo>();                    // ô HK_V* của riêng vùng
        public double Q = double.NaN;                                   // LuuLuongHk ghi: m³/h, đã làm tròn 1 m³/h, đã nhân số bể
        public int SoBe = 1, SoMieng = 1;                               // LuuLuongHk ghi: số bể khói, số miệng cần (chưa xét chiều dài hành lang)

        public string Ten() { return Hk.Chu(Ts, "HK_VTEN"); }
        public bool HanhLang() { return Hk.Chon(Ts, "HK_VLOAI") >= Hk.LOAI_HANH_LANG; }
    }

    public class MiengHk { public double X, Y; public int Rong, Cao; /* 0 = không rõ cỡ */ public int Vung = -1; }

    /// Nhãn cỡ ống người dùng đã sửa trên bản vẽ. Goc: rad.
    public class NhanHk { public double X, Y, Goc; public int Rong, Cao; }

    /// Lỗi của tuyến, có chỗ để khoanh đỏ trên bản vẽ.
    public class LoiHk
    {
        public double X, Y; public string Chu;
        public LoiHk(double x, double y, string chu) { X = x; Y = y; Chu = chu; }
    }

    /// Chỗ quạt, van đã vẽ trên mặt bằng, để đặt nhãn. Dài theo m cục bộ.
    public class HinhHk
    {
        public bool Truc;                                               // ống vào trục đứng; quạt không ở mặt bằng này
        public double[] Quat;                                           // {x, y, góc, nửa dài, nửa rộng} khung bao quạt nằm dọc ống; null = không vẽ
        public double[] Van;                                            // {x, y, góc, nửa dài, nửa rộng, rộng mm, cao mm}; null = không vẽ
    }

    /// Hình thô: đọc từ bản vẽ, hoặc máy đề xuất. Cung đã thay bằng hai tiếp tuyến.
    public class ThoHk
    {
        public List<List<double[]>> Ong = new List<List<double[]>>();   // mỗi polyline tim ống một danh sách đỉnh
        public List<MiengHk> Mieng = new List<MiengHk>();
        public List<NhanHk> Nhan = new List<NhanHk>();
        public double[] Quat;                                           // null = chưa có
        public List<double[]> Sot = new List<double[]>();               // {vùng, m², x, y}: phần vùng không trục ống đề xuất nào phủ tới
        public bool Truc;                                               // Quat là trục đứng, không phải quạt ở tường ngoài
        public string He = "";                                          // tên hệ lúc đọc bản vẽ; "" = tuyến máy đang thử, chưa vẽ
        public bool OngDung;                                            // lần vẽ gần nhất ống ở quạt phải quay đứng; VeKhoiHk ghi
        public HinhHk Ve;                                               // chỗ quạt, van ở lần vẽ gần nhất; VeKhoiHk ghi
        public string CoVe = "";                                        // cỡ ống ở quạt lần vẽ đó; "" = phiên này chưa vẽ
    }

    /// Nút của cây ống, kèm đoạn ống từ nút này về nút cha (phía quạt). Nút 0 = quạt, đoạn của nó = ống xả.
    public class NutHk
    {
        public double X, Y;
        public int Cha = -1;                                            // luôn nhỏ hơn chỉ số của chính nút
        public List<int> Mieng = new List<int>();                       // chỉ số trong TuyenHk.Mieng
        public double L;                                                // m, đã làm tròn 0,01
        public int Rong, Cao;                                           // cỡ đoạn; DungTuyenHk ghi khi CoTay, còn lại CotApHk ghi
        public bool CoTay;                                              // cỡ do người dùng sửa ở nhãn
        public double Q;                                                // lớn nhất qua các kịch bản; CotApHk ghi
        public int So;                                                  // số in ra; CotApHk ghi
        public bool BatLoi;                                             // đoạn thuộc tuyến bất lợi nhất; CotApHk ghi
    }

    public class TuyenHk
    {
        public List<NutHk> Nut = new List<NutHk>();
        public List<MiengHk> Mieng = new List<MiengHk>();
        public bool Truc;                                               // như ThoHk.Truc: nút 0 là trục đứng, cỡ chọn gần vuông
        public List<LoiHk> Loi = new List<LoiHk>();                     // khác rỗng ⇒ không tính cột áp
        public List<string> LuuY = new List<string>();
        public int SoXa;                                                // số in ở cuối ống xả; CotApHk ghi

        /// Góc đổi hướng (độ) tại nút cha của nút con; nút cha là quạt ⇒ 0.
        public double GocRe(int con)
        {
            int j = Nut[con].Cha;
            if (j <= 0) return 0;
            NutHk a = Nut[con], b = Nut[j], c = Nut[b.Cha];
            double ux = b.X - a.X, uy = b.Y - a.Y, vx = c.X - b.X, vy = c.Y - b.Y;
            return Math.Abs(Math.Atan2(ux * vy - uy * vx, ux * vx + uy * vy)) * 180 / Math.PI;
        }

        /// Các nút con của một nút, chỉ số tăng dần.
        public List<int> Con(int nut)
        {
            List<int> d = new List<int>();
            for (int i = nut + 1; i < Nut.Count; i++) if (Nut[i].Cha == nut) d.Add(i);
            return d;
        }

        /// Tên đoạn theo số in ra: "5-6"; nút 0 ⇒ ống xả "6-7".
        public string Doan(int i) { return Nut[i].So + "-" + (i == 0 ? SoXa : Nut[Nut[i].Cha].So); }
    }

    public enum LoaiDong { Mieng, Van, Ong, PhuKien }                   // Van: mọi dòng chỉ có số Pa trên thiết bị (van chặn lửa, louver)

    /// Một dòng bảng cột áp: cùng một số cho trang, bảng trên bản vẽ, thuyết minh, Excel.
    public class DongCotAp
    {
        public LoaiDong Loai;
        public string Ten = "", GhiChu = "";
        public int Rong, Cao, SoLuong = 1;
        public double L = double.NaN, Q = double.NaN, Nham = double.NaN; // Ong
        public double Co = double.NaN;                                   // PhuKien, đã làm tròn 2 số lẻ
        public double T = double.NaN;                                    // Pa một cái: Mieng, Van là số nhập; PhuKien do CotApHk.Cong ghi
        public int Theo = -1;                                            // PhuKien: chỉ số trong danh sách của dòng ống lấy cỡ, Q
        public bool Tam;                                                 // TẠM TÍNH: ô vàng là L (Ong), T (Mieng, Van), Co (PhuKien)
        public double V = double.NaN, Dh = double.NaN, Re = double.NaN, F1 = double.NaN, F = double.NaN, Pv = double.NaN, PaM = double.NaN, U; // CotApHk.Cong ghi

        public double A { get { return (double)Rong * Cao; } }           // mm²
        public double P { get { return 2.0 * (Rong + Cao); } }           // mm
    }

    /// Kết quả một lần tính; các lõi nhận và điền dần vào đây.
    public class KqHk
    {
        public List<VungHk> Vung = new List<VungHk>();
        public List<ThamSo> Ts = new List<ThamSo>();                    // ô chung
        public List<string> Loi = new List<string>();                   // khác rỗng ⇒ số phía sau chưa có
        public List<string> LuuY = new List<string>();                  // lưu ý của máy lúc đi ống, vẽ; PhienHutKhoi điền khi ghi file
        public bool OngDung;                                            // như ThoHk.OngDung
        public HinhHk Ve;                                               // như ThoHk.Ve; null = chưa vẽ
        public SoTinh So = new SoTinh();
        public double QTinh = double.NaN, QQuat = double.NaN;           // Q tính, đã gồm QRo; Q đang dùng (gõ đè hoặc bằng QTinh)
        public double QRo;                                              // khí rò qua van khói đóng, người dùng nhập
        public double QKhoi() { return QTinh - QRo; }
        public TuyenHk Tuyen;                                           // null = chưa có tuyến
        public List<DongCotAp> Dong;                                    // null = chưa có bảng cột áp
        public double AnToan, Tong, HCan = double.NaN, HChon = double.NaN, XaMax = double.NaN, Kw = double.NaN;
        /// Ống xả dài nhất để in, làm tròn xuống 0,1 m: gõ lại đúng số này vẫn đủ cột áp.
        public double XaIn() { return Math.Floor(XaMax * 10 + 1e-9) / 10; }
        public int SoTam() { return Dong == null ? 0 : Dong.FindAll(delegate(DongCotAp d) { return d.Tam; }).Count; }
    }

    /// Một khối phải vẽ (ống, phụ kiện, miệng, van, quạt). VaiTro = tên block mẫu trong ONG_GIO.dwg; rỗng ⇒ vẽ Net bằng nét thường; có cả VaiTro và Net ⇒ khối dựng từ Net (louver, hộp nối, phụ kiện vát lớn), tên định nghĩa = Ten.
    public class KhoiHk
    {
        public string VaiTro = "", Ten = "";
        public double Vat;                                              // tê, chữ thập, chạc: cạnh vát ở cổ nhánh, mm; 0 = vát của block mẫu
        public double X, Y, Goc;                                        // gốc block (nút của tim ống), m cục bộ; Goc rad, +X của block theo chiều khí
        public bool Lat;                                                // lật qua trục X của block (rẽ phải)
        public int Nut = -1;                                            // đoạn hoặc nút sinh ra khối, chỉ số trong TuyenHk.Nut
        public double Giua;                                             // HK_ONG: từ gốc block tới giữa ĐOẠN tim, dọc +X, m; ống lùi quá miệng nên giữa block có thể nằm ở đoạn kề
        public Dictionary<string, double> So = new Dictionary<string, double>();        // tham số của block, mm; khối dựng từ Net có thêm MatBang (mm²), Vach (mm dài vách, trừ miệng nối) để bóc m² tôn
        public Dictionary<string, string> Chon = new Dictionary<string, string>();      // trạng thái nhìn thấy
        public string Lop = Hk.LOP_ONG;                                 // layer của Net
        public List<List<double[]>> Net = new List<List<double[]>>();   // {x, y, bulge}, m cục bộ
    }

    /// Khung nhìn thấy {x0, y0, x1, y1} (mm, theo trục của block) khi đặt tham số; null ⇒ dùng chân của block mẫu.
    public delegate double[] DoKhoiHk(string vaiTro, Dictionary<string, double> so, Dictionary<string, string> chon);

    /// Một vùng trong lượt tự động.
    public class VungTd
    {
        public VungHk V; public string Ten = "";
        public double Dai, Rong, Cua = double.NaN;                      // m; Cua: cánh lớn của cửa ra thang hoặc ra ngoài (H.1), NaN = không đọc được
        public bool GiapNgoai, Bat;                                     // Bat: có đưa vào tính (người dùng bật tắt được)
        public int Tang, Loai, Hut = KHONG;                             // Loai: chỉ số trong Hk.LOAI_VUNG; Hut: máy đề xuất
        public string Ngan = "";                                        // lý do không phải hút, gọn để ghi trong phòng
        public string LyDo = "", Dieu = "", XemLai = "";                // XemLai: số liệu còn thiếu, rỗng = chắc
        public List<double[]> ChoNgoai = new List<double[]>();          // {x, y, dài}: giữa từng khúc ranh giáp mặt ngoài, m cục bộ; GiapNgoai mà rỗng thì lấy giữa mọi cạnh
        public List<double[]> TuongNgoai = new List<double[]>();        // {x, y, khoảng dời được, âm là mảng hẹp hơn 1 m, xa, ya, xb, yb}: giữa và hai đầu từng mảng tường đặc trong các khúc đó, không có ô cửa, cửa sổ, cột, thang áp ngoài
        public List<string> TenKhac = new List<string>();               // chữ tên phòng khác nằm trong vùng; PhanLoaiHk.Xet chọn chữ nặng nhất làm Ten
        public bool Phun, BaoKhoi;                                      // có đầu phun, đầu báo khói nằm trong vùng
        public int TangCuoi;                                            // mặt bằng dùng cho nhiều tầng: tầng cao nhất; 0 = một tầng
        public int Khoi;                                                // số vùng khói K1, K2... khi phòng quá 3.000 m² bị chia (D.7); 0 = cả phòng
        public List<double[]> DuongCat = new List<double[]>();          // {x1, y1, x2, y2}: ranh vùng khói phải vẽ
        public const int KHONG = 0, CO = 1;
    }

    /// Một hệ (một quạt) do máy tách.
    public class HeTd
    {
        public string Ten = "", CachChonQuat = "", LuuY = "";
        public int Tang; public bool HanhLang, Lem;                     // Lem: hệ cũ trên bản vẽ còn miệng ở ngoài cửa sổ quét
        public List<VungTd> Vung = new List<VungTd>();
        public double[] Quat;                                           // m cục bộ
    }

    /// Một dòng của bảng tổng hợp các hệ.
    public class TomTatHe
    {
        public string Ten = "", Co = "", Html = "", Xlsx = "", KetLuan = "";
        public int SoVung, SoMieng;
        public double Q = double.NaN, H = double.NaN, Kw = double.NaN;
        public List<string> CanhBao = new List<string>();
    }

    /// Hằng và hàm nhỏ dùng chung.
    public static class Hk
    {
        public const string MA = "13", TEN = "Hút khói";
        /// Mục của ô HK_VLOAI, theo đúng thứ tự này; từ LOAI_HANH_LANG trở đi là hành lang, sảnh.
        public static readonly string[] LOAI_VUNG = { "Phòng, vật cháy rắn (γ = 5)", "Phòng, vật cháy dạng sợi (γ = 6)", "Phòng, chất lỏng hoặc khí (γ = 4)", "Hành lang, sảnh nhà ở (γ = 6)", "Hành lang, sảnh nhà công cộng (γ = 6)" };
        public const int LOAI_HANH_LANG = 3, LOAI_CONG_CONG = 4;
        public const double AN_TOAN = 0.10, RO_KHI = 1.204;
        public const string LOP_TUYEN = "PCCC_TT_HK_TUYEN", LOP_MIENG = "PCCC_TT_HK_MIENG", LOP_NHAN = "PCCC_TT_HK_NHAN", LOP_VUNG = "PCCC_TT_HK_VUNG", LOP_ONG = "PCCC_TT_HK_ONG", LOP_VAN = "PCCC_TT_HK_VAN",
            LOP_SOAT = "PCCC_TT_HK_SOAT", LOP_RANH = "PCCC_TT_HK_RANH"; // RANH: ranh vùng khói, in được. SOAT: không in, như LOP_TUYEN, LOP_VUNG: số nút, m³/h, tên vùng chỉ để soát
        public const string THAM_KHAO = "Tuyến máy đề xuất chỉ để tham khảo: kỹ sư kéo sửa trên bản vẽ rồi bấm Quét lại tuyến.";

        public static ThamSo Tim(List<ThamSo> ds, string ma) { return ds.Find(delegate(ThamSo t) { return t.Ma == ma; }); }
        public static double So(List<ThamSo> ds, string ma) { ThamSo t = Tim(ds, ma); return t == null ? double.NaN : t.So(); }
        public static string Chu(List<ThamSo> ds, string ma) { ThamSo t = Tim(ds, ma); return t == null || t.GiaTri == null ? "" : t.GiaTri.Trim(); }
        /// Chỉ số mục đang chọn của hộp chọn; không có ⇒ -1.
        public static int Chon(List<ThamSo> ds, string ma) { ThamSo t = Tim(ds, ma); return t == null || t.LuaChon == null ? -1 : Array.IndexOf(t.LuaChon, t.GiaTri); }
        /// Số đang là mặc định của máy (chưa gõ) ⇒ dòng bảng ghi TẠM TÍNH.
        public static bool Tam(List<ThamSo> ds, string ma) { ThamSo t = Tim(ds, ma); return t != null && t.Nguon != NguonSo.Nhap; }

        static readonly Regex CO = new Regex(@"(?<!\d)(\d{3,4})\s*[xX×*]\s*(\d{3,4})(?!\d)");
        static readonly Regex NGHIN = new Regex(@"(?<=(?<!\d)\d)[.,](?=\d{3}(?!\d))");    // dấu nghìn: "1.200x500"
        /// "400x200 EI45" ⇒ 400, 200 (rộng trước, cao sau; mỗi cạnh 100 tới 5000 mm). Không phải cỡ ⇒ false.
        public static bool DocCo(string s, out int rong, out int cao)
        {
            rong = cao = 0;
            Match m = CO.Match(NGHIN.Replace(s ?? "", ""));
            if (!m.Success) return false;
            int r = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), c = int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
            if (r < 100 || c < 100 || r > 5000 || c > 5000) return false;
            rong = r; cao = c;
            return true;
        }
        public static string VietCo(int rong, int cao) { return rong.ToString(CultureInfo.InvariantCulture) + "x" + cao.ToString(CultureInfo.InvariantCulture); }

        /// Làm tròn trước khi nhân: L 0,01 m; Co 2 số lẻ. Bỏ sai số nhị phân trước (0,285 lưu thành 0,28499…).
        public static double Tron2(double x) { return Math.Round(Math.Round(x * 100, 6), MidpointRounding.AwayFromZero) / 100; }
    }
}
