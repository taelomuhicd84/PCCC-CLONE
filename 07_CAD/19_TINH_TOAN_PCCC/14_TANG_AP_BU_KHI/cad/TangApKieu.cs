// Phép tính 14 tăng áp – bù khí — lớp dữ liệu dùng chung của lõi tính, phần quét, phần vẽ, trang. File THUẦN. C# 5.
// Đơn vị: m, m², Pa, °C; lưu lượng m³/s (Q…S) hoặc m³/h (QQuat, ống); cỡ ống, cỡ miệng mm (rộng x cao).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using TKPCCC.TinhToan.HutKhoi;

namespace TKPCCC.TinhToan.TangAp
{
    public enum LoaiHe { BuongThang, GiengThang, KhoangDem, BuKhi }

    /// Một dòng bảng cửa của một hệ; giữ CHỮ như người dùng gõ, đọc số lúc tính.
    public class CuaTa
    {
        public const string VAO = "Cửa vào", NGOAI = "Cửa ra ngoài trời", THANG_MAY = "Cửa thang máy", PHU = "Cửa phòng phụ"; // PHU: WC, kho, phòng kỹ thuật: không nằm trên đường thoát nạn nên luôn coi là đóng
        public static readonly string[] LOAI = { VAO, NGOAI, THANG_MAY, PHU };
        public bool ThoatNan { get { return Loai != THANG_MAY && Loai != PHU; } }
        public static readonly string[] MO = { "Vào", "Ra" };           // cánh mở vào hay ra khỏi vùng tăng áp
        public string Ten = "", Loai = VAO, Tang = "";                  // Tang: "5", "2-14", "B1, 1", trống = một tầng không tên
        public string Rong = "", Cao = "", Canh = "1", RongCanh = "";   // m; RongCanh: cánh lớn của cửa hai cánh, trống = nửa
        public string Mo = "", Sl = "1";                                // Mo trống = lấy khe lớn hơn; Sl: số cửa ở MỖI tầng của dòng
        public string SlMo = "";                                        // tổng số cửa của dòng đang mở (khoang đệm: ở một tầng); trống cả bảng = máy chọn
        public string KheSau = "";                                      // m², đường rò nối tiếp phía sau cửa (cửa khoang đệm); trống = không có
        public string Khoa = "";                                        // phần quét đặt, không đổi giữa hai lần quét; "" = dòng gõ tay
        internal string[] Quet;                                         // ô theo lần quét gần nhất, để biết ô nào sửa tay

        /// Các ô theo đúng thứ tự cột của lưới (PhienTangAp.COT_CUA, PhienTangAp.MA_LUOI).
        public string[] O() { return new string[] { Ten, Loai, Tang, Rong, Cao, Canh, RongCanh, Mo, Sl, SlMo, KheSau }; }
        public void DatO(string[] o) { Ten = o[0]; Loai = o[1]; Tang = o[2]; Rong = o[3]; Cao = o[4]; Canh = o[5]; RongCanh = o[6]; Mo = o[7]; Sl = o[8]; SlMo = o[9]; KheSau = o[10]; }
        /// Dòng trống cuối lưới: chưa có tên và cỡ.
        public bool Trong() { return (Ten + Rong + Cao).Trim().Length == 0; }
    }

    /// Một hệ (một quạt). Tạo bằng PhienTangAp.TaoHe.
    public class HeTa
    {
        public LoaiHe Loai;
        public string Khoa = "";                                        // phần quét đặt, không đổi giữa hai lần quét; "" = hệ thêm tay
        public List<ThamSo> Ts = new List<ThamSo>();                    // ô TA_* của riêng hệ
        public List<CuaTa> Cua = new List<CuaTa>();                     // không dùng cho BuKhi
        internal List<string> KhoaCua = new List<string>();             // khoá các dòng cửa của lần quét gần nhất
        public string Ten() { return Hk.Chu(Ts, "TA_TEN"); }
    }

    /// Một dòng cửa đã đọc ra số.
    public class CuaSoTa
    {
        public CuaTa Cua; public string Ten = "";
        public List<string> Tang = new List<string>();                  // khoá tầng (TangTa.Doc)
        public double Rong, Cao, RongCanh, SMo, Khe, Ae;                // SMo: diện tích lỗ khi mở (D.12 b); Khe: khe một cửa; Ae: khe đã kể đường nối tiếp
        public int Canh, Sl, Mo;                                        // Mo: số cửa mở của cả dòng theo cách A (khoang đệm: ở một tầng)
        public string GhiKhe = "";
        public int Tong { get { return Sl * Tang.Count; } }
    }

    /// Số của một tầng khoang đệm (m³/s).
    public class TangDem { public string Khoa = ""; public double Ae, QA, QDong, Q13 = double.NaN, SMo, AeConLai; }

    /// Kết quả một hệ.
    public class KqTa
    {
        public HeTa He;
        public List<string> Loi = new List<string>();                   // khác rỗng ⇒ không có số
        public SoTinh So = new SoTinh();
        public List<CuaSoTa> Cua = new List<CuaSoTa>();
        public List<string> Tang = new List<string>();                  // khoá tầng, dưới lên trên
        public List<TangDem> Dem = new List<TangDem>();                 // chỉ khoang đệm
        public double QA = double.NaN, QB = double.NaN, Q13 = double.NaN; // m³/s: cách A, cách B, theo 1,3 m/s (chỗ D.11 đòi)
        public double QChon = double.NaN;                               // m³/s: cách đang chọn, đã nâng lên Q13 khi phải theo
        public double QTinh = double.NaN;                               // m³/s: QChon đã cộng dự phòng, rò ống
        public double QQuat = double.NaN;                               // m³/h, số nguyên: gõ đè hoặc làm tròn lên từ QTinh
        public double QVung = double.NaN;                               // m³/s tới vùng tăng áp = QQuat bỏ phần rò ống
        public double AVan = double.NaN, PMo = double.NaN, VMo = double.NaN; // van xả áp cần (m²); áp dư khi cửa mở (Pa); vận tốc qua cửa mở khoang đệm (m/s); hai số sau chưa làm tròn
        public double Gk = double.NaN, La = double.NaN, ALo = double.NaN;    // bù khí: kg/h khói; m³/h không khí; m² lỗ cần
        public double PMin = double.NaN, PMax = double.NaN;             // Pa, áp dư tầng nhỏ nhất, lớn nhất khi xét nhiệt độ; chưa làm tròn
        public bool CoQuat = true;                                      // false: bù tự nhiên, không có quạt, ống
        // ống
        public int Rong, Cao, RongNhanh, CaoNhanh, RongMieng, CaoMieng, MiengTang = 1;
        public List<string> TangMieng = new List<string>();             // tầng có miệng, xếp từ phía quạt đi ra
        public List<bool> Mo = new List<bool>();                        // cùng thứ tự: miệng có mở trong trường hợp tính không
        public List<double> QTruc = new List<double>();                 // m³/h qua đoạn trục ngay TRƯỚC miệng i
        public double QMieng = double.NaN, VTruc = double.NaN, VMieng = double.NaN; // m³/h một miệng; m/s
        public List<DongCotAp> Dong;                                    // bảng cột áp; null = chưa tính
        public double AnToan, Tong, HCan = double.NaN, HChon = double.NaN, Kw = double.NaN;
        public string Ten() { return He.Ten(); }
    }

    /// Kết quả cả phiên.
    public class KqPhienTa
    {
        public List<KqTa> He = new List<KqTa>();
        public List<string> Loi = new List<string>();                   // lỗi của mọi hệ, có tên hệ
        public SoTinh So;                                               // gộp mọi hệ: dùng cho lưới kết quả và thuyết minh; null khi có Loi
        public HinhPhang Hinh;                                          // sơ đồ nguyên lý; null khi có Loi
    }

    /// Tầng viết trong ô Tầng: "5", "T5", "tầng 2-14", "B1", "hầm 2", "4, 5, 6", "tầng trệt", "mái".
    public static class TangTa
    {
        const int DAI_MAX = 200;
        static readonly Regex R = new Regex(@"^(?:tang\s*|t\s*\.?\s*)?(?:(ham|b|h)\s*\.?\s*)?(\d{1,3})(?:\s*(?:-|–|den|toi)\s*(?:tang\s*|t\s*\.?\s*)?(?:(ham|b|h)\s*\.?\s*)?(\d{1,3}))?$");

        /// Khoá từng tầng ("B1", "5", "TẦNG TRỆT"), không lặp. Ô trống ⇒ một khoá "". loi khác rỗng khi khoảng quá dài.
        public static List<string> Doc(string s, out string loi)
        {
            List<string> d = new List<string>();
            loi = "";
            foreach (string p0 in (s ?? "").Split(',', ';'))
            {
                string p = p0.Trim();
                if (p.Length == 0) continue;
                Match m = R.Match(ChuVn.BoDau(p).ToLowerInvariant());
                if (!m.Success) { Them(d, p.ToUpper(CultureInfo.InvariantCulture)); continue; }
                int a = So(m.Groups[1], m.Groups[2]), b = m.Groups[4].Success ? So(m.Groups[3], m.Groups[4]) : a;
                if (Math.Abs(b - a) > DAI_MAX) { loi = "\"" + p + "\" quá " + DAI_MAX + " tầng"; return d; }
                for (int i = Math.Min(a, b); i <= Math.Max(a, b); i++) if (i != 0 || a == 0 || b == 0) Them(d, i < 0 ? "B" + (-i) : i.ToString(CultureInfo.InvariantCulture));
            }
            if (d.Count == 0) d.Add("");
            return d;
        }
        static int So(Group ham, Group so) { int n = int.Parse(so.Value, CultureInfo.InvariantCulture); return ham.Success ? -n : n; }
        static void Them(List<string> d, string k) { if (!d.Contains(k)) d.Add(k); }

        /// Để xếp tầng từ dưới lên.
        public static double ThuTu(string khoa)
        {
            int n;
            if (int.TryParse(khoa, NumberStyles.None, CultureInfo.InvariantCulture, out n)) return n;
            if (khoa.Length > 1 && khoa[0] == 'B' && int.TryParse(khoa.Substring(1), NumberStyles.None, CultureInfo.InvariantCulture, out n)) return -n;
            string t = ChuVn.BoDau(khoa).ToLowerInvariant();
            return t.Contains("mai") ? 1000 : t.Contains("tum") ? 999 : t.Contains("ham") ? -0.5 : t.Contains("tret") ? 0.2 : t.Contains("lung") ? 1.5 : 500;
        }
        public static void Xep(List<string> d)
        {
            d.Sort(delegate(string a, string b) { int c = ThuTu(a).CompareTo(ThuTu(b)); return c != 0 ? c : string.CompareOrdinal(a, b); });
        }

        /// Chữ in ra: "TẦNG 5", "HẦM 1"; tên riêng giữ nguyên.
        public static string Ten(string khoa)
        {
            double n = ThuTu(khoa);
            if (khoa.Length == 0) return "TẦNG CHÁY";
            return char.IsDigit(khoa[0]) ? "TẦNG " + khoa : n < 0 && n == Math.Floor(n) ? "HẦM " + khoa.Substring(1) : khoa;
        }
    }
}
