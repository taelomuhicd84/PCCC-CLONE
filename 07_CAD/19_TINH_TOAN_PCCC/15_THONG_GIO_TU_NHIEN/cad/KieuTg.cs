// Phép tính 15 — thông gió (thoát khói) tự nhiên: kiểu dùng chung của lưới, bảng trên bản vẽ, thuyết minh và hình mặt cắt. File THUẦN. C# 5.
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThongGio
{
    /// Một dòng của tờ tính. MỘT danh sách này dùng cho cả ba nơi: lưới trên trang, bảng trên bản vẽ, thuyết minh.
    public class DongTg
    {
        public string Tt = "";                    // "1".."23"; "I", "II": dòng nhóm; "": dòng con, dòng kết luận
        public bool Nhom, Con, KetLuan;
        public string Ten = "", GiaTri = "", DonVi = "";
        public string GhiChu = "";                // công thức + căn cứ ngắn, chữ thường
        public string Cau = "";                   // câu kiểm, chữ đậm, màu theo Muc: "Đảm bảo ...", "KHÔNG ĐẠT ...", "CẢNH BÁO ..."; "" = không kiểm
        public MucDat Muc = MucDat.ThongTin;
        public ThamSo O;                          // khác null = ô nhập (nền vàng nhạt); sửa bằng PhienThongGio.Sua
        public string Loi = "";                   // ô nhập sai ⇒ nền đỏ, đây là lý do
        public string CongThuc = "", KyHieu = "", ThaySo = "", CanCu = ""; // bước tính của thuyết minh; lưới hiện khi rê chuột
    }

    /// Kết quả một cách tính.
    public class KqTg
    {
        public int Cach;                                 // PhienThongGio.AP_SUAT | PhienThongGio.NFPA
        public string Ten = "";                          // tên khu vực, dòng "Cụ thể: ..."
        public List<DongTg> Dong = new List<DongTg>();   // LUÔN đủ dòng, kể cả khi có ô sai (ô tính khi đó in "–")
        public List<string> Loi = new List<string>();    // ô sai, thiếu: khác rỗng ⇒ A, B, So, Hinh đều null
        public MucDat KetLuan = MucDat.ThongTin;
        public ApSuatKq A;                               // chỉ một trong hai khác null
        public NfpaKq B;
        public SoTinh So;
        public HinhPhang Hinh;
    }

    /// Bằng áp suất. Độ dài m, diện tích m², áp suất Pa, vận tốc m/s, lưu lượng m³/s, M kg/s, nhiệt độ K. NaN = không có số.
    public class ApSuatKq
    {
        public double T0, T1, Rho0, Rho1, A1, A2, H, H1, H2, Z0, Z1, Z2, P1, P2, V1, V2, M, M2, Q1, Q2; // M tính ở cửa bù khí, M2 ở cửa thoát khói: phải bằng nhau
        public double Q1yc = double.NaN, Q2yc = double.NaN, A2Can = double.NaN;
        public double Y = double.NaN, A1k = double.NaN, Q2k = double.NaN; // lúc đáy lớp khói ở cao độ Y: phần A1 nằm dưới Y, lưu lượng khói ra. A2Can tính cho lúc này; NaN khi tăng cửa thoát khói cũng không đủ
        public int N1 = 1, N2 = 1;                        // số cửa
        public double Rong1, Cao1, Rong2, Cao2;           // một cửa bù khí, một cửa thoát khói
    }

    /// NFPA 204. Q, Qc kW; Mp kg/s; Av m². M, AvCan = NaN khi cửa bù khí quá nhỏ (X từ 1 trở lên).
    public class NfpaKq
    {
        public double T0, Rho0, Q, D, Qc, Zs, H, Dk, L, Zv, Mp, T, DeltaT, Ava, X, M = double.NaN, AvCan = double.NaN, AvCo, Ai, V; // Dk: độ dày lớp khói d, tới tâm cửa thoát; H: tới nóc
        public int N1 = 1, N2 = 1;
        public double Rong1, Cao1, Rong2, Dai2;           // một cửa bù khí (rộng × cao từ sàn), một cửa thoát khói trên mái (rộng × dài)
        public double Ws = double.NaN, Kdh = 1;           // cạnh dài nhất của đám cháy dài, hẹp (NaN: đám cháy gọn); hệ số nhân khói do cạnh đó
        public double HvNho, Hv, S, R;                    // tâm cửa thoát tới nóc; sàn tới tâm cửa thoát; khoảng cách tâm hai cửa; điểm tường xa nhất tới tâm cửa gần nhất
    }
}
