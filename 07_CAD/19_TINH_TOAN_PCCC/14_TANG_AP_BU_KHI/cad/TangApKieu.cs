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
        public string SlMo = "";                                        // tổng số cửa của dòng đang mở (khoang đệm: ở một tầng); trống = máy chọn
        public string KheSau = "";                                      // m², đường rò nối tiếp phía sau cửa (cửa khoang đệm); trống = không có
        public string Khoa = "";                                        // phần quét đặt, không đổi giữa hai lần quét; "" = dòng gõ tay
        internal string[] Quet;                                         // ô theo lần quét gần nhất, để biết ô nào sửa tay

        /// Các ô theo đúng thứ tự cột của lưới (PhienTangAp.COT_CUA, PhienTangAp.MA_LUOI).
        public string[] O() { return new string[] { Ten, Loai, Tang, Rong, Cao, Canh, RongCanh, Mo, Sl, SlMo, KheSau }; }
        public void DatO(string[] o) { Ten = o[0]; Loai = o[1]; Tang = o[2]; Rong = o[3]; Cao = o[4]; Canh = o[5]; RongCanh = o[6]; Mo = o[7]; Sl = o[8]; SlMo = o[9]; KheSau = o[10]; }
        internal string Sot = "";                                       // mặt bằng của dòng có tên đọc chưa hết: nguyên văn, tầng đã đọc
        const int CO_TANG = 2;                                          // cột Tầng trong O()
        /// Tên mặt bằng đọc chưa hết mà ô Tầng còn y như máy quét: "" = không, hoặc kỹ sư đã sửa.
        public string ConSot() { return Quet == null || Quet[CO_TANG] == Tang ? Sot : ""; }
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
        internal string He13 = "", Lech13 = "";                         // hệ bù khí: hệ hút khói đã lấy số ở phép tính 13; vì sao không còn đối chiếu được với hệ đó
        internal string BanVe13 = "", Dau13 = "";                       // bản vẽ, dấu bản vẽ của phép tính 13 lúc lấy số
        internal List<KeyValuePair<string, List<string>>> BuongKhongCua = new List<KeyValuePair<string, List<string>>>(); // mặt bằng có buồng của hệ mà quét không ra cửa nào, tầng ở giữa mà không thấy buồng: tên đọc sót ("" = đọc hết), các tầng
        internal List<string> KhoaCua = new List<string>();             // khoá các dòng cửa của lần quét gần nhất
        public string Ten() { return Hk.Chu(Ts, "TA_TEN"); }
    }

    /// Một dòng cửa đã đọc ra số.
    public class CuaSoTa
    {
        public CuaTa Cua; public string Ten = "";
        public List<string> Tang = new List<string>();                  // khoá tầng (TangTa.Doc)
        public double Rong, Cao, RongCanh, SMo, Khe, Ae;                // SMo: diện tích lỗ khi mở (D.12 b); Khe: khe một cửa; Ae: khe đã kể đường nối tiếp
        public int Canh, Sl, Mo;                                        // Mo: số cửa mở của cả dòng theo cách A (khoang đệm: ở một tầng); -1 = ô trống
        public string GhiKhe = "";
        public int Tong { get { return Sl * Tang.Count; } }
    }

    /// Số của một tầng khoang đệm (m³/s).
    public class TangDem { public string Khoa = ""; public double Ae, QA, QDong, Q13 = double.NaN, SMo, AeConLai, AVan; }

    /// Kết quả một hệ.
    public class KqTa
    {
        public HeTa He;
        public List<string> Loi = new List<string>();                   // khác rỗng ⇒ không có số
        public SoTinh So = new SoTinh();
        public List<CuaSoTa> Cua = new List<CuaSoTa>();
        public List<string> Tang = new List<string>();                  // khoá tầng, dưới lên trên
        public List<string> Nha;                                        // tầng của cả nhà (mọi hệ của phiên), dưới lên: trục đứng đi qua; null = chỉ biết tầng của hệ
        public List<TangDem> Dem = new List<TangDem>();                 // chỉ khoang đệm
        public double QA = double.NaN, QB = double.NaN, Q13 = double.NaN; // m³/s: cách A, cách B, theo 1,3 m/s (chỗ D.11 đòi)
        public double QChon = double.NaN;                               // m³/s: cách đang chọn, đã nâng lên Q13 khi phải theo
        public double QTinh = double.NaN;                               // m³/s: QChon đã cộng dự phòng, rò ống
        public double QQuat = double.NaN;                               // m³/h, số nguyên: gõ đè hoặc làm tròn lên từ QTinh
        public double QVung = double.NaN;                               // m³/s tới vùng tăng áp = QQuat bỏ phần rò ống
        public double AVan = double.NaN, PMo = double.NaN, PDong = double.NaN, PDongThap = double.NaN, VMo = double.NaN; // van xả áp cần (m²); áp dư khi cửa mở, khi mọi cửa đóng (Pa; Thap: ống rò đúng mức dự tính); vận tốc qua cửa mở khoang đệm (m/s); các số sau chưa làm tròn
        public double Gk = double.NaN, La = double.NaN, ALo = double.NaN;    // bù khí: kg/h khói; m³/h không khí; m² lỗ cần
        public double PMin = double.NaN, PMax = double.NaN;             // Pa, áp dư tầng nhỏ nhất, lớn nhất khi xét nhiệt độ, cách A lúc cửa đóng; chưa làm tròn
        public readonly List<KeyValuePair<string, double[]>> MoCua = new List<KeyValuePair<string, double[]>>(); // thang, giếng: các trường hợp mở cửa của D.11; lỗ mở và khe từng tầng (m²), cùng thứ tự Tang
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
        /// Van xả áp cần, m²: "0,064"; các tầng khác nhau thì "0,178 m² ở tầng 1; 1,338 m² ở tầng 2-9; tầng 10 không cần".
        public string GhiVan() { return double.IsNaN(AVan) ? "—" : Dem.Count > 0 ? GhiVan(Dem) : GhiVan(new List<TangDem> { new TangDem { AVan = AVan } }); }
        /// Thêm đơn vị cho chữ của GhiVan khi chưa có.
        public static string VanM2(string v) { return v.Contains("m²") || v == "không cần" ? v : v + " m²"; }
        internal static string GhiVan(List<TangDem> ds)
        {
            List<string> kq = new List<string>(), da = new List<string>(); string khong = null;
            foreach (TangDem x in ds)
            {
                string v = x.AVan > 0 ? SoVn.VietGon(x.AVan, 3) : "không cần";
                if (da.Contains(v)) continue;
                da.Add(v);
                string o = TangTa.Goi(TangTa.Gon(ds.FindAll(delegate(TangDem d) { return d.AVan == x.AVan; }).ConvertAll<string>(delegate(TangDem d) { return d.Khoa; })));
                if (x.AVan > 0) kq.Add(v + " m² ở " + o); else khong = o + " không cần";
            }
            if (khong != null) kq.Add(khong);
            return da.Count == 1 ? da[0] : string.Join("; ", kq.ToArray());
        }
    }

    /// Kết quả cả phiên.
    public class KqPhienTa
    {
        public List<KqTa> He = new List<KqTa>();
        public List<string> Loi = new List<string>();                   // lỗi của mọi hệ, có tên hệ
        public SoTinh So;                                               // gộp mọi hệ: dùng cho lưới kết quả và thuyết minh; null khi có Loi
        public HinhPhang Hinh;                                          // sơ đồ nguyên lý; null khi có Loi
    }

    /// Tầng viết trong ô Tầng: "5", "T5", "tầng 2-14", "lầu 2 đến lầu 12A", "B1", "hầm 2", "4, 5, 6", "trệt-14", "mái".
    public static partial class TangTa
    {
        const int DAI_MAX = 200;
        public const string TRET = "TẦNG TRỆT";
        const string NOI = @"\s*(?:[-=]+>|[-–—−~÷→]+|\.{2,}|\b(?:den|toi|to)\b)\s*", VA = @"\s*(?:[,;&+]|\bva\b)\s*";
        static readonly Regex R = new Regex("^" + Mot(1) + "(?:-" + Mot(2) + ")?$");
        /// Một tầng: "5", "T5", "lầu 12A", "hầm 2", "B2", "trệt". p: chữ tầng, h: chữ hầm, s: số, c: chữ theo sau số.
        static string Mot(int i) { return string.Format(@"(?<p{0}>(?:(?:tang|lau|t|l)\s*\.?\s*)*)(?:(?:(?<h{0}>ham\s*\.?\s*[bh]?|b|h)\s*\.?\s*)?(?<s{0}>\d{{1,3}})(?<c{0}>[a-d])?(?![a-z\d])|(?<t{0}>tret))\s*", i); }

        // Tầng không số: chữ không dấu ⇒ khoá. Chữ dài đứng trước chữ ngắn nằm trong nó. CUA_MAI: "mái tầng thượng", "mái tum" là mái của tầng đó, khoá "MÁI " + khoá tầng.
        const string CHU_RIENG = "ap mai|mai|tum|lung|ky thuat mai|ky thuat|san thuong|thuong|ban ham|nua ham|ham lung", CUA_MAI = @"(?:mai\s+(?:tang\s+)?(?=(?:tum|lung|ky thuat|san thuong|thuong)\b))?", MAI_TANG = @"mai\s+(?:tang|lau)\s*(?<m>\d{1,2})\b";
        static readonly string[] KHOA_RIENG = { "ÁP MÁI", "MÁI", "TUM", "LỬNG", "KỸ THUẬT MÁI", "KỸ THUẬT", "SÂN THƯỢNG", "SÂN THƯỢNG", "BÁN HẦM", "BÁN HẦM", "HẦM LỬNG" };
        static readonly Regex R_RIENG = new Regex(@"^(?:tang\s+)?(?:" + MAI_TANG + "|(?<cm>" + CUA_MAI + ")(?<r>" + CHU_RIENG + @")(?:\s*(?<s>\d{1,2}))?|(?<h>ham))$");
        /// q: không dấu, chữ thường. "tầng tum" ⇒ "TUM", "kỹ thuật 2" ⇒ "KỸ THUẬT 2", "mái tầng 3" ⇒ "MÁI TẦNG 3", "hầm" ⇒ "B1"; "" = không phải tên tầng đã biết.
        static string Rieng(string q)
        {
            Match m = R_RIENG.Match(q);
            if (!m.Success) return "";
            if (m.Groups["h"].Success) return "B1";
            if (m.Groups["m"].Success) return "MÁI TẦNG " + int.Parse(m.Groups["m"].Value, CultureInfo.InvariantCulture);
            return (m.Groups["cm"].Length > 0 ? "MÁI " : "") + KHOA_RIENG[Array.IndexOf(CHU_RIENG.Split('|'), m.Groups["r"].Value)] + (m.Groups["s"].Success ? " " + int.Parse(m.Groups["s"].Value, CultureInfo.InvariantCulture) : "");
        }

        /// Khoá từng tầng ("B1", "5", "12A", "TẦNG TRỆT", "TUM"), không lặp, không bao giờ rỗng. Ô trống ⇒ một khoá "". loi khác rỗng khi có đoạn không đọc được thành tầng, hoặc quá dài.
        public static List<string> Doc(string s, out string loi)
        {
            List<string> d = new List<string>();
            loi = "";
            int ham = 0;                                                // số hầm vừa đọc sau chữ "hầm": "hầm 1, 2" là hai tầng hầm, như tên mặt bằng
            foreach (string p0 in Regex.Split(s ?? "", @"[,;&+]|\bvà\b|\bva\b", RegexOptions.IgnoreCase))
            {
                string p = p0.Trim(), q = ChuVn.BoDau(p).ToLowerInvariant();
                if (p.Length == 0) continue;
                if (Regex.IsMatch(q, @"\d")) q = Regex.Replace(q, @"\bdien hinh\b|\btu\b|[():]", " ").Trim();
                q = Regex.Replace(Regex.Replace(q, NOI, "-"), @"\s+", " ");
                Match m = R.Match(q);
                if (m.Success)
                {
                    bool hai = m.Groups["s2"].Success || m.Groups["t2"].Success;
                    string a = Khoa(m, 1, false), b = hai ? Khoa(m, 2, m.Groups["h1"].Value.StartsWith("ham", StringComparison.Ordinal) && m.Groups["p2"].Length == 0) : a; // "hầm 2-4" là hầm 2 tới hầm 4
                    bool chuHam = m.Groups["h1"].Value.StartsWith("ham", StringComparison.Ordinal);
                    int so = ham == 0 || m.Groups["p1"].Length > 0 || m.Groups["h1"].Success || m.Groups["t1"].Success ? 0 : int.Parse(m.Groups["s1"].Value, CultureInfo.InvariantCulture);
                    if (so > 0 && (hai ? so > ham : Math.Abs(so - ham) > 1))
                    {
                        if (loi.Length == 0) loi = "\"" + s.Trim() + "\" chưa rõ " + p + " là hầm hay tầng nổi. Gõ hầm " + p + " hoặc tầng " + p;
                        Them(d, p); continue;
                    }
                    if (so > 0 && !hai && so != ham) { a = b = "B" + so; chuHam = true; }
                    ham = chuHam && b[0] == 'B' ? int.Parse(Regex.Match(b, @"\d+").Value, CultureInfo.InvariantCulture) : 0;
                    if (ThuTu(a) > ThuTu(b)) { string t = a; a = b; b = t; }
                    if (ThuTu(b) - ThuTu(a) > DAI_MAX) { loi = "\"" + p + "\" quá " + DAI_MAX + " tầng"; Them(d, p); return d; }
                    Them(d, a);
                    for (int i = (int)Math.Floor(ThuTu(a)) + 1; i < ThuTu(b); i++) if (i != 0) Them(d, i < 0 ? "B" + (-i) : i.ToString(CultureInfo.InvariantCulture));
                    Them(d, b);
                    continue;
                }
                ham = 0;
                string r = Rieng(q);
                if (r.Length == 0 && loi.Length == 0) loi = "\"" + p + "\" không đọc được. Gõ số tầng, vd 5; 1-14; B1; hoặc trệt, lửng, kỹ thuật, tum, mái";
                Them(d, r.Length > 0 ? r : p.ToUpper(CultureInfo.InvariantCulture));
            }
            if (d.Count == 0) d.Add("");
            return d;
        }
        static string Khoa(Match m, int i, bool ham)
        {
            if (m.Groups["t" + i].Success) return TRET;
            return (ham || m.Groups["h" + i].Success ? "B" : "") + int.Parse(m.Groups["s" + i].Value, CultureInfo.InvariantCulture) + m.Groups["c" + i].Value.ToUpperInvariant();
        }
        static void Them(List<string> d, string k) { if (!d.Contains(k)) d.Add(k); }

        /// {"4", "5", "6", "8"} ⇒ "4-6, 8".
        public static string Gon(IEnumerable<string> khoa)
        {
            List<string> d = new List<string>(), kq = new List<string>();
            foreach (string k in khoa) Them(d, k);
            Xep(d);
            for (int i = 0; i < d.Count; )
            {
                int a, j = i;
                if (int.TryParse(d[i], NumberStyles.None, CultureInfo.InvariantCulture, out a)) while (j + 1 < d.Count && d[j + 1] == (a + j + 1 - i).ToString(CultureInfo.InvariantCulture)) j++;
                kq.Add(j == i ? d[i] : d[i] + "-" + d[j]);
                i = j + 1;
            }
            return string.Join(", ", kq.ToArray());
        }

        /// Để xếp tầng từ dưới lên.
        public static double ThuTu(string khoa)
        {
            Match m = Regex.Match(khoa, "^(B)?([0-9]{1,3})([A-D])?$");
            if (m.Success) return (m.Groups[1].Success ? -1 : 1) * (int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) + (m.Groups[3].Success ? 0.5 + (m.Groups[3].Value[0] - 'A') / 10.0 : 0)); // 12A nằm giữa 12 và 13
            string t = ChuVn.BoDau(khoa).ToLowerInvariant();
            m = Regex.Match(t, @"^mai tang (\d+)$");
            if (m.Success) return int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) + 0.9;
            if (t.StartsWith("mai ", StringComparison.Ordinal) && t != "mai tum") return ThuTu(t.Substring(4)) + 0.4;
            return t.Contains("mai tum") ? 1001 : t.Contains("ap mai") ? 997 : t.Contains("san thuong") ? 998 : t.Contains("mai") ? 1000 : t.Contains("tum") ? 999 : t.Contains("ham") ? -0.5 : t.Contains("tret") ? 0.2 : t.Contains("lung") ? 1.5 : 500;
        }
        public static void Xep(List<string> d)
        {
            d.Sort(delegate(string a, string b) { int c = ThuTu(a).CompareTo(ThuTu(b)); return c != 0 ? c : string.CompareOrdinal(a, b); });
        }

        /// Gon ⇒ chữ trong câu: "tầng 2-5"; "TẦNG TRỆT" đã có chữ tầng.
        public static string Goi(string gon) { return gon.StartsWith("TẦNG", StringComparison.Ordinal) ? gon : "tầng " + gon; }

        /// Chữ in ra: "TẦNG 5", "HẦM 1"; tên riêng giữ nguyên.
        public static string Ten(string khoa)
        {
            double n = ThuTu(khoa);
            if (khoa.Length == 0) return "TẦNG CHÁY";
            return char.IsDigit(khoa[0]) ? "TẦNG " + khoa : n < 0 && n == Math.Floor(n) ? "HẦM " + khoa.Substring(1) : khoa;
        }
    }
}
