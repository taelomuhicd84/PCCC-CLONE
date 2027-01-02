// Nhận ống, đầu phun, tủ họng, ống đứng trên bản vẽ bất kỳ. Mã THUẦN (thử ngoài CAD): QuetMangOng gom nét, block, vòng tròn, chữ DN trong khung các tầng rồi gọi Chay().
// Luật trên thắng dưới: người dùng "Nhận là" (PhienThuyLuc.Nhan) > XData / mã thiết bị của plugin > tên layer, tên block > cỡ DN trong tên layer > quan hệ hình học
// (đầu phun nằm trên ống, ống đi qua đầu phun, ống nối tiếp cùng màu). Luật quan hệ luôn cần đầu phun hoặc chữ DN làm chứng: bản vẽ kiến trúc, báo cháy phải ra 0.
// Các ngưỡng là quy ước plugin, đo trên 14 bản vẽ thật.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using TKPCCC.TinhToan;

namespace TKPCCC.TinhToan.ThuyLuc
{
    /// Một Line / Polyline / Arc trong khung tầng; toạ độ m, hệ chung.
    public class NetNd
    {
        public int Tang, Mau; public string Layer = ""; public double Rong; public double[] X, Y; public bool Kin;
        public double Cong;      // tỉ lệ cạnh cong
        public bool Xd;          // có XData ống (dn, z, kt)
        public int Dn;           // DN trong XData, 0 = không ghi
        public bool Ong, Bo;     // kết quả; Bo = hình không phải ống dù đúng layer (đám mây, ký hiệu ngắt ống)
        internal double Dai; internal string Kieu; internal bool May; // May = đám mây khoanh vùng
        public string Ky { get { return Layer + "|" + Mau + "|" + Rong.ToString("0.###", CultureInfo.InvariantCulture); } }
    }

    /// Một block trong khung tầng; X, Y = tâm hình, Co = cạnh lớn của hộp hình (bỏ chữ, vòng tròn R > 5 m).
    public class KhoiNd
    {
        public int Tang; public string Ten = "", Layer = "", Ma; /* mã thiết bị của plugin, null = block lạ */ public double X, Y, Co;
        public double R;         // m, vòng tròn bao trọn hình (ký hiệu ống đứng); 0 = hình không phải vòng tròn
        public double XChen = double.NaN, YChen = double.NaN; // điểm chèn khi nó nằm trong hộp hình, NaN = không dùng được
        public bool TamPhu;      // có vòng tròn tầm phủ (R > 5 m)
        public bool CoTu;        // chứa block con mang tên tủ
        public bool XdDau, XdDung;
        public bool MayDoan;     // kết quả: ống đứng chỉ đoán theo vòng tròn nhỏ ở đầu ống
        public string Nhan = ""; // kết quả, như UngVien.Nhan
    }

    public class TronNd { public int Tang; public double X, Y, R; public bool Dung; }
    public class ChuNd { public int Tang, Dn; public double X, Y, Goc = double.NaN; public List<MuiNd> Mui = new List<MuiNd>(); /* đầu các mũi chỉ của chữ */ }

    /// Mẫu block / dòng chữ của bảng chú thích, cùng một hệ toạ độ (ModelSpace hoặc một định nghĩa block).
    public class MauCt { public string Ten = ""; public double X, Y, Co; }
    public class ChuCt { public string Chu = ""; public double X, Y, Cao; /* X: mép trái, Y: giữa chữ */ public bool TrongKhung; /* nằm trên mặt bằng một tầng: có thể chỉ là nhãn của thiết bị */ }

    /// Chinh: câu "Trục chính DN…", mũi vào giữa ống nằm ngang thì là cỡ của ống ấy, không phải ống đứng.
    public class MuiNd { public int Tang; public double X, Y; /* đầu mũi */ public int Dn; public string Handle = ""; public bool Chinh; }

    public class NhanDang
    {
        public const double R_TREN_ONG = 0.05, CO_DAU_MAX = 1.5, R_DUNG_MAX = 0.2, R_TRON_MAX = 0.35, R_NOI = 0.5, R_CHAM = 0.06, R_MUI_DUNG = 0.5, R_MUI_ONG = 0.3, R_CHU = 0.6, R_CHU_TRUC = 1,
            R_VONG_BAO = 1, CO_LON = 1000; // CO_LON: Co của block quá nhiều hình (mặt bằng, khung tên), không đọc hết
        public const int SO_KHOI_MIN = 10, SO_UNG_VIEN = 30, DN_DUNG_MIN = 50;
        static readonly int[] MAU_NEN = { 0, 7, 8, 9 }; // trắng, xám: màu mặc định của nền kiến trúc, "cùng màu ống" không nói lên gì

        public readonly List<NetNd> Net = new List<NetNd>();
        public readonly List<NetNd> NetBo = new List<NetNd>(); // nét đã loại từ lúc gom (XData "bo", layer PCCC_ONG_<khác DN>): không nhận dạng, chỉ để NetNgoai trả ra
        public readonly List<KhoiNd> Khoi = new List<KhoiNd>();
        public readonly List<TronNd> Tron = new List<TronNd>();
        public readonly List<ChuNd> Chu = new List<ChuNd>();
        public readonly List<ChuNd> ChuMl = new List<ChuNd>(); // chữ cỡ ống của MLeader: chỉ dùng để biết cỡ ống khi nhận ống đứng
        public readonly Dictionary<string, string> ChuThich = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); // tên block ⇒ nhãn theo bảng chú thích
        public readonly HashSet<string> HuongChuThich = new HashSet<string>(); // "dau_len" | "dau_ngang" | "dau" mọi dòng "ĐẦU PHUN … HƯỚNG …" của bản vẽ
        public Dictionary<string, string> NguoiDung = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public List<UngVien> UngVien = new List<UngVien>();
        public List<string> CanhBao = new List<string>();
        public int SoHinhBo;     // đám mây, ký hiệu ngắt ống cùng kiểu nét với ống đã bỏ
        readonly QuyUocNd qu;
        readonly Dictionary<string, string> lyDo = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); // khoá UngVien ⇒ dấu hiệu
        readonly HashSet<string> dauDoan = new HashSet<string>(StringComparer.OrdinalIgnoreCase), ctTrung = new HashSet<string>(StringComparer.OrdinalIgnoreCase); // tên block: đoán là đầu phun; chú thích gán hai nghĩa
        readonly SortedDictionary<string, string> ctNgo = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase); // tên block ⇒ nghĩa theo chữ lẻ trên mặt bằng, không dùng
        const string NGO_TU = "tủ chữa cháy";
        readonly HashSet<string> ctChac = new HashSet<string>(StringComparer.OrdinalIgnoreCase), tronBo = new HashSet<string>(StringComparer.OrdinalIgnoreCase); // tên block: có chú thích ngoài khung tầng; hình tròn ở đầu ống mà không nhận là ống đứng
        readonly SortedDictionary<string, int> tuXuyen = new SortedDictionary<string, int>(StringComparer.OrdinalIgnoreCase); // tủ theo chú thích ⇒ số cái có ống đi xuyên tâm
        readonly HashSet<string> neu = new HashSet<string>(StringComparer.OrdinalIgnoreCase); // khoá UngVien mà câu báo bảo chọn "Nhận là": phải có dòng trong bảng
        Dictionary<long, List<int>> luoi; List<double[]> canh; // cạnh {x1, y1, x2, y2, chỉ số nét}, lưới ô 1 m

        public NhanDang(QuyUocNd q) { qu = q; }

        // ===== luật tên =====
        static readonly Regex RE_PCCC = new Regex(@"^PCCC_ONG_DN(\d+)", RegexOptions.IgnoreCase);
        static readonly Regex RE_CO = new Regex(@"(?:(?<dn>(?<![A-Z])DN)|(?<![A-Z0-9])(?:D|Ø|Φ|PHI))[\s_.-]*(\d{2,3})(?![0-9])");
        static readonly Regex RE_CHU = new Regex(@"^\s*(?:ONG\s+(?:CHINH\s+|NHANH\s+)?(?:MACH\s+VONG\s+)?)?(?<dn>DN|D|Ø|Φ|PHI|%%C)\s*(\d{2,3})\s*(?:MM)?\s*$");
        public static readonly int[] DN_HOP_LE = { 15, 20, 25, 32, 40, 50, 65, 70, 80, 90, 100, 125, 150, 200, 250, 300 };

        static string Hoa(string s) { return ChuVn.BoDau(s ?? "").ToUpperInvariant(); }

        /// Số ghi sau DN / D / Ø ⇒ DN (0 = không phải cỡ ống). laDn = chữ "DN": số là DN. "D" / "Ø" với 27, 34, 42, 49, 60, 76, 90, 114, 141, 168 là đường kính NGOÀI:
        /// đổi theo cột đường kính ngoài của Bảng B.2 (lệch ≤ 3,5 mm: ống 168,3 so với 165 của bảng).
        public static int DoiCo(int so, bool laDn, out bool ngoai)
        {
            ngoai = false;
            if (Array.IndexOf(DN_HOP_LE, so) >= 0 && (laDn || so != 90)) return so == 70 ? 65 : so;
            int tot = 0; double lech = 3.5;
            foreach (int dn in Bang7336.DsDnKhiNuoc())
            {
                double x = Math.Abs(Bang7336.OngMacDinh("khi_nuoc", dn).Od - so);
                if (x <= lech) { lech = x; tot = dn; }
            }
            ngoai = tot > 0;
            return tot;
        }

        /// Cỡ DN trong tên layer ("PCCC_ONG_DN50", "$.2.9DN25", "dn 32", "ONG D100"); 0 = không có. chuDn: viết rõ "DN".
        public static int DnTuLayer(string layer, out bool chuDn, out bool ngoai)
        {
            Match m = RE_PCCC.Match(layer ?? ""); chuDn = true;
            if (!m.Success) { m = RE_CO.Match(Hoa(layer)); chuDn = m.Groups["dn"].Success; }
            ngoai = false;
            return m.Success ? DoiCo(int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), chuDn, out ngoai) : 0;
        }

        /// Một dòng chữ chỉ ghi cỡ ống ("DN25", "Ø 50", "D27", "ỐNG CHÍNH DN125") ⇒ DN; không ⇒ 0.
        public static int DnTuChu(string dong, out bool ngoai)
        {
            ngoai = false;
            Match m = RE_CHU.Match(Hoa(dong));
            return m.Success ? DoiCo(int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), m.Groups["dn"].Value == "DN", out ngoai) : 0;
        }

        // ===== câu chữ có mũi chỉ =====
        internal static readonly Regex RE_VNI = new Regex("(?<=[AEIOUYÔÖ])[ÙØÛÕÏÁÀÅÃÄÉÈÚÜËÂÊ]");
        /// Hoa + bản đọc theo mã VNI ("TRAÏM BÔM" ⇒ "TRAM BOM"), mỗi bản một dòng.
        // "<" ngăn hai bản: RE_TRUC được đi qua dấu xuống dòng, không ngăn thì chạy từ "trục đứng" cuối bản đầu sang cỡ ở đầu bản sau
        static string HoaVni(string s) { return Hoa(s) + "\n<" + Hoa(RE_VNI.Replace((s ?? "").ToUpperInvariant(), "").Replace('Ñ', 'D').Replace('Ö', 'U')); }
        // giữa "trục đứng" và cỡ có XẢ, SINH HOẠT, ỐNG NHÁNH, ỐNG NGANG, VAN, hoặc HỌNG đứng sát cỡ thì cỡ là của thứ ấy
        static readonly Regex RE_TRUC = new Regex(@"\b(?:TRUC\s+(?:DUNG|CAP|(?<chinh>CHINH))|ONG\s+DUNG)\b(?:(?!\b(?:XA|SINH\s+HOAT|ONG\s+NHANH|ONG\s+NGANG|VAN|HONG(?=\s*(?:DN|D|Ø|Φ|PHI)\s*\d))\b)[^0-9<>≤≥]){0,45}?\b(?<dn>DN|D|Ø|Φ|PHI)\s*(\d{2,3})(?![0-9])"),
            RE_TRUC_BO = new Regex(@"\bTHOAT\b|\bDUOI\s+TRAN\b|\bKET\s+NOI\s+(?:VOI\s+)?DAU\s+PHUN\b"),
            RE_TIEP = new Regex(@"\b(?:HONG|TRU|HOP)\b.{0,20}\b(?:TIEP|LAY)\s+NUOC\b"), RE_BOM = new Regex(@"\b(?:PHONG|TRAM|CUM|NHA)\s+BOM\b"),
            RE_NUOC_BO = new Regex(@"\b(?:CHI\s+TIET|MAT\s+BANG|MAT\s+CAT|SO\s+DO|NGUYEN\s+L|GHI\s+CHU|DIEU\s+KHIEN|DIEU\s+CHINH|TIN\s+HIEU|DEN\s+CHI)"), RE_CO_NUOC = new Regex(@"\b(?:TIEP|LAY)\s+NUOC\b"), RE_XA = new Regex(@"\bXA\b.{0,15}\bHO\s+GA\b");

        /// "Trục cấp DN100 …", "2 Trục đứng DN100 cấp nước …", "TRỤC ĐỨNG DN125" ⇒ DN của ống đứng; 0 = không phải câu ấy (trục thoát, ống thả xuống đầu phun dưới trần).
        public static int DnTruc(string chu)
        {
            string s = HoaVni(chu); Match m = RE_TRUC.Match(s); bool ngoai;
            return m.Success && (chu ?? "").Length <= 120 && !RE_TRUC_BO.IsMatch(s) ? DoiCo(int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), m.Groups["dn"].Value == "DN", out ngoai) : 0;
        }

        /// Câu DnTruc nói "trục chính" mà không có chữ ĐỨNG: người vẽ dùng cho cả ống chính nằm ngang.
        public static bool LaTrucChinh(string chu) { string s = HoaVni(chu); return DnTruc(chu) > 0 && RE_TRUC.Match(s).Groups["chinh"].Success && !Regex.IsMatch(s, @"\bDUNG\b"); }

        /// "bom" = câu chỉ chỗ nước từ bơm vào mạng; "tiep_nuoc" = họng tiếp / lấy nước của xe chữa cháy; "xa" = ống xả của mạng về hố ga; "" = khác (tên bản vẽ chi tiết, ghi chú, đường điều khiển).
        public static string LoaiNuoc(string chu)
        {
            string s = HoaVni((chu ?? "").Trim().Replace('\n', ' ').Replace('\r', ' '));
            if ((chu ?? "").Trim().Length > 80 || RE_NUOC_BO.IsMatch(s)) return "";
            return RE_TIEP.IsMatch(s) ? "tiep_nuoc" : RE_BOM.IsMatch(s) && !RE_CO_NUOC.IsMatch(s) ? "bom" : RE_XA.IsMatch(s) ? "xa" : "";
        }

        /// Khoảng cách từ đuôi mũi chỉ tới chữ. Chữ viết TRÊN đoạn gác nên đo từ điểm cao hơn đuôi nửa chiều cao chữ: hai câu chồng nhau, đuôi nằm giữa ⇒ câu trên.
        public static double KcDuoi(double x, double y, double[] hop, double cao, double goc)
        {
            x -= Math.Sin(goc) * cao / 2; y += Math.Cos(goc) * cao / 2;
            double dx = Math.Max(Math.Max(hop[0] - x, x - hop[2]), 0), dy = Math.Max(Math.Max(hop[1] - y, y - hop[3]), 0);
            return Math.Sqrt(dx * dx + dy * dy);
        }

        /// Cỡ ống đứng theo mũi chỉ: mũi và ký hiệu gần nhau nhất ghép trước, mỗi ký hiệu một mũi; mũi không có ký hiệu mà chạm ống ⇒ ký hiệu mới tại điểm trên ống
        /// ("trục chính" chỉ vào giữa ống nằm ngang ⇒ chữ cỡ của ống ấy).
        public static void GanTruc(DuLieuQuet dq, List<MuiNd> mui)
        {
            List<double[]> cap = new List<double[]>(); HashSet<int> daMui = new HashSet<int>(), daDung = new HashSet<int>();
            for (int i = 0; i < mui.Count; i++)
                for (int j = 0; j < dq.OngDung.Count; j++)
                {
                    double d = Kc(mui[i].X, mui[i].Y, dq.OngDung[j].X, dq.OngDung[j].Y);
                    if (dq.OngDung[j].Tang == mui[i].Tang && d <= R_MUI_DUNG && !DauOngKhac(dq, mui[i], dq.OngDung[j], d)) { cap.Add(new double[] { d, i, j }); daMui.Add(i); }
                }
            cap.Sort(delegate(double[] a, double[] b) { int c = a[0].CompareTo(b[0]); return c != 0 ? c : a[1] != b[1] ? a[1].CompareTo(b[1]) : a[2].CompareTo(b[2]); });
            HashSet<int> xong = new HashSet<int>();
            foreach (double[] c in cap)
            {
                if (xong.Contains((int)c[1]) || !daDung.Add((int)c[2])) continue;
                xong.Add((int)c[1]); OngDungTho o = dq.OngDung[(int)c[2]]; o.MayDoan = false; if (o.Dn <= 0) o.Dn = mui[(int)c[1]].Dn;
            }
            for (int i = 0; i < mui.Count; i++)
            {
                MuiNd m = mui[i]; double tot = R_MUI_ONG, x = 0, y = 0; bool co = false;
                if (daMui.Contains(i)) continue;
                foreach (DoanTho s in dq.Doan)
                    if (s.Tang == m.Tang)
                        foreach (double[] p in new double[][] { new double[] { s.X1, s.Y1 }, new double[] { s.X2, s.Y2 } })
                        { double d = Kc(m.X, m.Y, p[0], p[1]); if (d <= tot) { tot = d; x = p[0]; y = p[1]; co = true; } }
                if (!co)
                    foreach (DoanTho s in dq.Doan)
                    {
                        double dx = s.X2 - s.X1, dy = s.Y2 - s.Y1, l2 = dx * dx + dy * dy, t = l2 > 0 ? Math.Max(0, Math.Min(1, ((m.X - s.X1) * dx + (m.Y - s.Y1) * dy) / l2)) : 0, d = Kc(m.X, m.Y, s.X1 + t * dx, s.Y1 + t * dy);
                        if (s.Tang == m.Tang && d <= tot) { tot = d; x = s.X1 + t * dx; y = s.Y1 + t * dy; co = true; }
                    }
                if (co && m.Chinh && GiuaOngTho(dq, m.Tang, x, y)) { ThemChuDn(dq, m, "DN" + m.Dn); continue; }
                if (!co || dq.OngDung.Exists(delegate(OngDungTho z) { return z.Tang == m.Tang && Kc(z.X, z.Y, x, y) <= R_MUI_ONG; })) continue;
                string h = m.Handle; for (int so = 2; dq.OngDung.Exists(delegate(OngDungTho z) { return z.Handle == h; }); so++) h = m.Handle + "/" + so; // một MLeader nhiều mũi: DN sửa tay giữ theo handle, mỗi trục phải một khoá
                OngDungTho o = new OngDungTho(); o.Handle = h; o.Tang = m.Tang; o.X = x; o.Y = y; o.Dn = m.Dn; dq.OngDung.Add(o);
            }
        }
        static double KcDoan(double x, double y, DoanTho s) { return KcCanh(x, y, new double[] { s.X1, s.Y1, s.X2, s.Y2 }); }

        // mũi vào đúng đầu một ống khác, gần hơn ký hiệu, mà ống ấy không nối vào ký hiệu: trục riêng đứng sát (trục họng cạnh trục sprinkler)
        static bool DauOngKhac(DuLieuQuet dq, MuiNd m, OngDungTho o, double d)
        {
            bool dau = false;
            foreach (DoanTho s in dq.Doan)
            {
                if (s.Tang != m.Tang || KcDoan(m.X, m.Y, s) > R_CHAM) continue;
                if (KcDoan(o.X, o.Y, s) <= Math.Max(o.R, R_MUI_ONG)) return false;
                double k = Math.Min(Kc(m.X, m.Y, s.X1, s.Y1), Kc(m.X, m.Y, s.X2, s.Y2)); if (k <= R_CHAM && k < d) dau = true;
            }
            return dau;
        }

        // điểm nằm giữa một đoạn ống, hoặc ở chỗ nối hai đoạn thẳng hàng
        static bool GiuaOngTho(DuLieuQuet dq, int tang, double x, double y)
        {
            List<double> h = new List<double>();
            foreach (DoanTho s in dq.Doan)
            {
                if (s.Tang != tang || KcDoan(x, y, s) > R_CHAM) continue;
                double g = Math.Atan2(s.Y2 - s.Y1, s.X2 - s.X1); bool a = Kc(x, y, s.X1, s.Y1) <= R_CHAM, b = Kc(x, y, s.X2, s.Y2) <= R_CHAM;
                if (!a && !b) return true;
                h.Add(a ? g : g + Math.PI);
            }
            return h.Exists(delegate(double p) { return h.Exists(delegate(double q) { return Math.Cos(p - q) < -0.98; }); });
        }

        static void ThemChuDn(DuLieuQuet dq, MuiNd m, string chu) { ChuTho c = new ChuTho(); c.Tang = m.Tang; c.X = m.X; c.Y = m.Y; c.Chu = chu; c.Loai = "dn"; dq.Chu.Add(c); }

        /// Sau khi đổ ống và ký hiệu: câu "Trục đứng DN…" trước (nói rõ là của trục), rồi chữ cỡ ống; chữ có mũi vào ký hiệu xét sau cùng, lúc chữ khác đã về chỗ ống của nó.
        public static void GhepChuTruc(DuLieuQuet dq, List<KeyValuePair<ChuTho, List<MuiNd>>> chuMui, List<MuiNd> truc, List<ChuTho> trucRoi)
        {
            GanTruc(dq, truc); GanTrucRoi(dq, trucRoi);
            foreach (bool dung in new bool[] { false, true })
                foreach (KeyValuePair<ChuTho, List<MuiNd>> c in chuMui) if (c.Value.Exists(delegate(MuiNd m) { return DungTaiMui(dq, m) != null; }) == dung) DatChuDn(dq, c.Key, c.Value);
        }

        /// Câu "Trục đứng DN…" không có mũi chỉ: cỡ của ký hiệu gần chữ nhất trong R_CHU_TRUC; không gán được thì báo. "Trục chính" viết dọc sát ống nằm ngang ⇒ chữ cỡ ống.
        static void GanTrucRoi(DuLieuQuet dq, List<ChuTho> chu)
        {
            List<string> xa = new List<string>(), khac = new List<string>(); List<KeyValuePair<double, ChuTho>> ds = new List<KeyValuePair<double, ChuTho>>(); Dictionary<ChuTho, OngDungTho> cua = new Dictionary<ChuTho, OngDungTho>();
            foreach (ChuTho c in chu)
            {
                if (LaTrucChinh(c.Chu) && dq.Doan.Exists(delegate(DoanTho s) { return s.Tang == c.Tang && Doc(s, c.Goc) && KcDoan(c.X, c.Y, s) <= R_CHU; }))
                { c.Chu = "DN" + DnTruc(c.Chu); c.Loai = "dn"; dq.Chu.Add(c); continue; }
                double tot = R_CHU_TRUC; double[] h = c.Hop ?? new double[] { c.X, c.Y, c.X, c.Y };
                foreach (OngDungTho o in dq.OngDung)
                {
                    double d = o.Tang == c.Tang ? Kc(o.X, o.Y, Math.Max(h[0], Math.Min(h[2], o.X)), Math.Max(h[1], Math.Min(h[3], o.Y))) : double.MaxValue;
                    if (d <= tot) { tot = d; cua[c] = o; }
                }
                if (cua.ContainsKey(c)) ds.Add(new KeyValuePair<double, ChuTho>(tot, c)); else xa.Add("DN" + DnTruc(c.Chu) + " " + Diem(c.Tang, c.X, c.Y));
            }
            ds.Sort(delegate(KeyValuePair<double, ChuTho> a, KeyValuePair<double, ChuTho> b) { return a.Key.CompareTo(b.Key); });
            foreach (KeyValuePair<double, ChuTho> k in ds)
            {
                OngDungTho o = cua[k.Value]; int dn = DnTruc(k.Value.Chu);
                if (o.Dn <= 0) o.Dn = dn; else if (o.Dn != dn && !o.DnXd) khac.Add("DN" + dn + " cạnh ký hiệu DN" + o.Dn + " " + Diem(o.Tang, o.X, o.Y));
            }
            if (xa.Count > 0) dq.CanhBao.Add(xa.Count + " câu ghi cỡ ống đứng không có mũi chỉ, không có ký hiệu ống đứng trong " + SoVn.VietGon(R_CHU_TRUC, 1) + " m: chưa dùng, tại " + KeCho(xa) + " — đặt chữ cạnh ký hiệu hoặc vẽ mũi chỉ rồi quét lại.");
            if (khac.Count > 0) dq.CanhBao.Add(khac.Count + " câu ghi cỡ ống đứng khác cỡ đã ghi của ký hiệu gần nhất, không dùng: " + KeCho(khac) + " — kiểm DN ống đứng ở thẻ Đoạn ống.");
        }

        // chữ hướng goc chạy dọc đoạn s
        static bool Doc(DoanTho s, double goc) { return double.IsNaN(goc) || Math.Abs(Math.Sin(Math.Atan2(s.Y2 - s.Y1, s.X2 - s.X1) - goc)) < 0.17; }

        // ký hiệu ống đứng gần nhất mà đầu mũi nằm trong nó
        static OngDungTho DungTaiMui(DuLieuQuet dq, MuiNd m)
        {
            OngDungTho kq = null;
            foreach (OngDungTho o in dq.OngDung)
                if (o.Tang == m.Tang && Kc(m.X, m.Y, o.X, o.Y) <= Math.Max(o.R, 0.1) + R_TREN_ONG && (kq == null || Kc(m.X, m.Y, o.X, o.Y) < Kc(m.X, m.Y, kq.X, kq.Y))) kq = o;
            return kq;
        }

        // ống s đã ghi cỡ ở chỗ khác chữ chu: XData, layer, hoặc một chữ cỡ ống chạy dọc sát đường thẳng của nó
        static bool CoCo(DuLieuQuet dq, DoanTho s, ChuTho chu)
        {
            double dx = s.X2 - s.X1, dy = s.Y2 - s.Y1, l = Math.Sqrt(dx * dx + dy * dy); bool ngoai;
            return s.Dn > 0 || dq.Chu.Exists(delegate(ChuTho c) { return c != chu && c.Loai == "dn" && c.Tang == s.Tang && Doc(s, c.Goc) && Math.Abs((c.X - s.X1) * dy - (c.Y - s.Y1) * dx) <= R_CHU * l && DnTuChu(c.Chu, out ngoai) > 0; });
        }

        /// Chữ cỡ ống có mũi chỉ: mỗi đầu mũi chạm ống một chữ, thay cho chữ ở chỗ viết; không mũi nào chạm ống thì giữ chỗ viết. Mũi vào ký hiệu ống đứng ⇒ cỡ của trục;
        /// ống nằm ngang ở đó chỉ lấy theo khi nó không ghi cỡ nào khác, hoặc khi trục đã có cỡ khác, và phải báo.
        public static void DatChuDn(DuLieuQuet dq, ChuTho chu, List<MuiNd> mui)
        {
            bool co = false, ngoai; int dn = DnTuChu(chu.Chu, out ngoai);
            foreach (MuiNd m in mui)
            {
                List<DoanTho> cham = dq.Doan.FindAll(delegate(DoanTho s) { return s.Tang == m.Tang && KcDoan(m.X, m.Y, s) <= R_MUI_ONG; });
                OngDungTho o = dn > 0 ? DungTaiMui(dq, m) : null;
                if (o != null)
                {
                    int cu = o.Dn; if (cu <= 0) o.Dn = dn;
                    if (o.Dn == dn && (cham.Count == 0 || cham.Exists(delegate(DoanTho s) { return CoCo(dq, s, chu); }))) { co = true; continue; }
                    if (cham.Count > 0) dq.CanhBao.Add("Chữ DN" + dn + " có mũi chỉ vào ký hiệu ống đứng tại " + Diem(o.Tang, o.X, o.Y) + " (m): " + (o.Dn == dn ? "ống nằm ngang ở đó không ghi cỡ nào khác nên cũng tạm lấy DN" + dn : "trục đã ghi DN" + o.Dn + " nên coi là cỡ ống nằm ngang ở đó") + " — kiểm ở thẻ Đoạn ống.");
                }
                if (cham.Count == 0) continue;
                ThemChuDn(dq, m, chu.Chu); co = true;
            }
            if (co) dq.Chu.Remove(chu);
        }

        /// Vòng tròn đồng tâm to hơn hẳn phần hình còn lại (m) là vòng bảo vệ của đầu phun, không phải thân thiết bị.
        public static bool LaVongBao(double r, double lech, double canh) { return r >= R_VONG_BAO && r >= 3 * canh && lech <= canh / 2; }

        /// Thêm ký hiệu ống đứng; ký hiệu vẽ bằng nhiều vòng tròn đồng tâm, hoặc block + vòng tròn: chỉ giữ một.
        public static void ThemDung(DuLieuQuet dq, string handle, int tang, double x, double y, double r, bool mayDoan)
        {
            foreach (OngDungTho o in dq.OngDung)
                if (o.Tang == tang && Math.Abs(o.X - x) < 0.05 && Math.Abs(o.Y - y) < 0.05) { o.R = Math.Max(o.R, r); o.MayDoan &= mayDoan; return; }
            OngDungTho m = new OngDungTho(); m.Handle = handle; m.Tang = tang; m.X = x; m.Y = y; m.R = r; m.MayDoan = mayDoan; dq.OngDung.Add(m);
        }

        static string Diem(int tang, double x, double y) { return "(" + SoVn.VietGon(x, 2) + "; " + SoVn.VietGon(y, 2) + ")" + (tang > 0 ? " tầng thứ " + (tang + 1) : ""); }
        static string KeCho(List<string> cho) { return string.Join(", ", cho.GetRange(0, Math.Min(5, cho.Count)).ToArray()) + (cho.Count > 5 ? ", …" : "") + " (m)"; }

        static bool CoToken(string layer, HashSet<string> ds)
        {
            foreach (string tk in Regex.Split(Hoa(layer), "[^A-Z0-9]+")) if (tk.Length > 0 && ds.Contains(tk)) return true;
            return false;
        }

        // "CAP" trong "CẤP NƯỚC" không phải cáp điện
        static readonly Regex RE_CAP_NUOC = new Regex("(?<![A-Z0-9])CAP(?=[^A-Z0-9]+NUOC)"), RE_SINH_HOAT = new Regex("SINH[^A-Z0-9]*HOAT"), RE_CHUA_CHAY = new Regex("CHUA[^A-Z0-9]*CHAY|PCCC");
        static string BoChuCap(string layer) { string l = Hoa(layer); return RE_SINH_HOAT.IsMatch(l) ? l : RE_CAP_NUOC.Replace(l, ""); }
        static bool TuBo(string layer, QuyUocNd qu) { return CoToken(RE_CHUA_CHAY.IsMatch(Hoa(layer)) ? BoChuCap(layer) : layer, qu.OngBo); }

        /// Layer ống theo tên: không token nào thuộc layer_ong_bo (so token, không so chuỗi con), rồi: đúng "PCCC_ONG" hoặc tiền tố "PCCC_ONG_DN";
        /// layer plugin "PCCC_ONG_<mã khác>" (PCCC_ + mã vat_tu.json, vd ONG_LUON ống luồn dây) KHÔNG là ống nước; còn lại theo token layer_ong_co.
        public static bool LaLayerOng(string layer, QuyUocNd qu)
        {
            if (TuBo(layer, qu)) return false;
            string l = Hoa(layer);
            if (l == "PCCC_ONG" || l.StartsWith("PCCC_ONG_DN", StringComparison.Ordinal)) return true;
            return !l.StartsWith("PCCC_ONG", StringComparison.Ordinal) && CoToken(layer, qu.OngCo);
        }

        /// "PCCC_ONG_<khác DN>" không có token bỏ xét (vd PCCC_ONG_SPK của bản vẽ cũ): LaLayerOng loại ⇒ đếm để cảnh báo, không bỏ im lặng.
        public static bool LaLayerOngKhac(string layer, QuyUocNd qu)
        {
            string l = Hoa(layer);
            return l.StartsWith("PCCC_ONG_", StringComparison.Ordinal) && !l.StartsWith("PCCC_ONG_DN", StringComparison.Ordinal) && !TuBo(layer, qu);
        }

        // layer chữ, kích thước, trục, hoặc hệ khác (gió, thoát nước, điện): không bao giờ nhận là ống bằng luật đoán
        bool LayerLoai(string layer)
        {
            bool co;
            if (!layerLoai.TryGetValue(layer, out co)) layerLoai[layer] = co = TuBo(layer, qu) || CoToken(layer, qu.NetBo) || Hoa(layer).StartsWith("PCCC_", StringComparison.Ordinal);
            return co;
        }
        readonly Dictionary<string, bool> layerLoai = new Dictionary<string, bool>();
        // "ỐNG CẤP NƯỚC" không nói chữa cháy hay sinh hoạt: không tự nhận, nhưng phải nêu tên cho người dùng chọn
        bool NghiCapNuoc(string layer) { return TuBo(layer, qu) && CoToken(layer, qu.OngCo) && !CoToken(BoChuCap(layer), qu.OngBo); }

        // ống gió, ống luồn dây, xà gồ có token của layer_ong_bo nhưng không bao giờ mang chữ DN: kể vào thì chữ của ống chữa cháy nằm sát chúng bị mất
        static readonly Regex RE_ONG_NUOC = new Regex(@"(?<![A-Z0-9])(?:ONG|PIPE|NUOC|THOAT|THAI|SINH[^A-Z0-9]*HOAT)(?![A-Z0-9])");
        static readonly Regex RE_KHONG_DN = new Regex(@"(?<![A-Z0-9])(?:GIO|DUCT|DIEN|LUON|XA[^A-Z0-9]*GO|TIN[^A-Z0-9]*HIEU)(?![A-Z0-9])");
        static readonly Regex RE_HE_NUOC = new Regex(@"(?<![A-Z0-9])(?:NUOC|CTN|DRAIN)(?![A-Z0-9])"), RE_NUOC_KHONG_ONG = new Regex(@"(?<![A-Z0-9])(?:CC|BE|TUONG|WALL|DAM)(?![A-Z0-9])");
        const double DAI_LA = 2; // m, quy ước plugin: nét lạ ngắn hơn là gạch chân chữ, đuôi mũi chỉ, ký hiệu
        readonly Dictionary<string, bool> heNuoc = new Dictionary<string, bool>();
        // tên layer nói là ống của hệ nước khác; "NUOC", "CTN", "DRAIN" trần chỉ tính khi layer ấy không có ống nào của mạng
        bool HeNuocKhac(string layer)
        {
            bool co; if (heNuoc.TryGetValue(layer, out co)) return co;
            string l = Hoa(layer);
            return heNuoc[layer] = !RE_KHONG_DN.IsMatch(l) && (((TuBo(layer, qu) || RE_SINH_HOAT.IsMatch(l)) && RE_ONG_NUOC.IsMatch(l))
                || (RE_HE_NUOC.IsMatch(l) && !RE_CHUA_CHAY.IsMatch(l) && !RE_NUOC_KHONG_ONG.IsMatch(l) && !Net.Exists(delegate(NetNd n) { return n.Ong && n.Layer == layer; })));
        }
        /// Gọi sau Chay: nét của hệ nước khác (tên layer) và nét người dùng bỏ, mỗi cạnh một đoạn; chữ DN đứng sát chúng là của chúng.
        public List<DoanTho> NetNgoai()
        {
            List<NetNd> ds = new List<NetNd>();
            foreach (NetNd n in Net)
            {
                string ng = NguoiGan("M:" + n.Kieu) ?? NguoiGan("L:" + n.Layer);
                if (!n.Ong && !n.May && (ng == "khong" || (ng == null && HeNuocKhac(n.Layer)))) ds.Add(n);
            }
            ds.AddRange(NetBo); return Canh(ds);
        }

        /// Gọi sau Chay: cạnh dài của nét hở mà tên layer không nói là gì (không phải ống, hệ nước khác, tường, trục, điện, gió…). Có thể là ống hệ khác: chỉ để báo.
        public List<DoanTho> NetLa()
        {
            List<DoanTho> kq = Canh(Net.FindAll(delegate(NetNd n) { return !n.Ong && !n.Bo && !n.May && !n.Kin && !LayerLoai(n.Layer) && !HeNuocKhac(n.Layer) && !RE_KHONG_DN.IsMatch(Hoa(n.Layer)); }));
            kq.RemoveAll(delegate(DoanTho d) { return Kc(d.X1, d.Y1, d.X2, d.Y2) < DAI_LA; }); return kq;
        }

        static List<DoanTho> Canh(List<NetNd> ds)
        {
            List<DoanTho> kq = new List<DoanTho>();
            foreach (NetNd n in ds)
                for (int i = 0, m = n.X.Length; i + 1 < m + (n.Kin ? 1 : 0); i++)
                { DoanTho d = new DoanTho(); d.Tang = n.Tang; d.Layer = n.Layer; d.Ky = n.Ky; d.X1 = n.X[i]; d.Y1 = n.Y[i]; d.X2 = n.X[(i + 1) % m]; d.Y2 = n.Y[(i + 1) % m]; kq.Add(d); }
            return kq;
        }

        // tên layer nói là ống: "tên layer ống", "tên layer có DN25"; "" = không nói
        string LyDoTen(string layer)
        {
            string ld; bool chuDn, ngoai;
            if (tenOng.TryGetValue(layer, out ld)) return ld;
            int dn = DnTuLayer(layer, out chuDn, out ngoai);
            return tenOng[layer] = LaLayerOng(layer, qu) ? "tên layer ống" : dn > 0 && chuDn && !LayerLoai(layer) ? "tên layer có DN" + dn : "";
        }
        readonly Dictionary<string, string> tenOng = new Dictionary<string, string>();

        /// ten chứa một cụm của mẫu (QuyUocNd.Mau) như từ nguyên.
        public static bool TenKhop(string ten, Regex mau) { return mau.IsMatch(Hoa(ten)); }

        // ===== bảng chú thích =====
        static readonly Regex RE_CT_DAU = new Regex(@"^\W*(?:DAU\s+(?:PHUN|SPR?INKLER)|SPR?INKLER)\b.*(?:HUONG|QUAY|LOAI|K\s*=)");
        static readonly Regex RE_CT_TU = new Regex(@"^\W*(?:TU\s+CHUA\s+CHAY|HONG\s+NUOC\s+CHUA\s+CHAY|HONG\s+CHUA\s+CHAY)");

        /// Dòng chú thích ⇒ nhãn ("dau" "dau_len" "dau_ngang" "tu"), "" = không phải.
        public static string NhanChuThich(string chu)
        {
            string s = Hoa(chu);
            if (s.Length > 120) return "";
            if (RE_CT_TU.IsMatch(s)) return "tu";
            return RE_CT_DAU.IsMatch(s) ? HuongTuChu(s) : "";
        }
        static readonly Regex RE_LEN = new Regex(@"(?:HUONG|QUAY)\s+LEN|UPRIGHT"), RE_NGANG = new Regex(@"(?:HUONG|QUAY)\s+NGANG|SIDE\s*WALL"), RE_XUONG = new Regex(@"(?:HUONG|QUAY)\s+XUONG|PEND[AE]NT|DOWN");
        /// Hướng lắp ghi trong chữ / tên block; không ghi ⇒ "dau" (hướng xuống, mặc định).
        public static string HuongTuChu(string chu) { string s = Hoa(chu); return RE_LEN.IsMatch(s) ? "dau_len" : RE_NGANG.IsMatch(s) ? "dau_ngang" : "dau"; }

        // block mẫu cùng hàng, ngay bên trái chữ
        static MauCt MauCua(ChuCt c, List<MauCt> mau)
        {
            MauCt tot = null;
            foreach (MauCt m in mau)
            {
                double dx = c.X - m.X;
                if (dx <= 0 || dx > 12 * c.Cao + m.Co / 2 || Math.Abs(m.Y - c.Y) > Math.Max(1.5 * c.Cao, m.Co / 2) || m.Co > 8 * c.Cao) continue;
                if (tot == null || dx < c.X - tot.X) tot = m;
            }
            return tot;
        }

        // bảng chú thích trong khung tầng có từ hai dòng khác nhau: thẳng cột (dòng van, bình cũng tính, miễn là block mẫu của nó khác tên và cũng thẳng cột) hoặc cùng hàng ở hai cột;
        // một dòng lẻ, một nhãn lặp lại là nhãn thiết bị trên mặt bằng
        static bool TrongBang(ChuCt c, MauCt cuaC, List<ChuCt> chu, List<MauCt> mau)
        {
            return chu.Exists(delegate(ChuCt k)
            {
                bool ct = NhanChuThich(k.Chu) != "", ngoai, cot = Math.Abs(k.X - c.X) <= c.Cao && Math.Abs(k.Y - c.Y) <= 30 * c.Cao, hang = Math.Abs(k.Y - c.Y) <= c.Cao && Math.Abs(k.X - c.X) <= 80 * c.Cao;
                if (!(cot || (hang && ct)) || Hoa(k.Chu).Trim() == Hoa(c.Chu).Trim() || DnTuChu(k.Chu, out ngoai) > 0) return false;
                if (cot && ct) return true;
                MauCt m = MauCua(k, mau);
                return m != null && !string.Equals(m.Ten, cuaC.Ten, StringComparison.OrdinalIgnoreCase) && (hang || Math.Abs(m.X - cuaC.X) <= Math.Max(c.Cao, cuaC.Co / 2));
            });
        }

        /// Ghép block mẫu với dòng chữ. chu có cả dòng không phải đầu phun, tủ: chỉ để biết chữ nằm trong bảng chú thích hay là nhãn lẻ.
        public void DocChuThich(List<MauCt> mau, List<ChuCt> chu)
        {
            foreach (ChuCt c in chu)
            {
                string nhan = NhanChuThich(c.Chu);
                if (nhan == "") continue;
                if (nhan != "tu" && Regex.IsMatch(Hoa(c.Chu), "HUONG|QUAY")) HuongChuThich.Add(nhan);
                MauCt tot = MauCua(c, mau);
                if (tot == null || ctTrung.Contains(tot.Ten)) continue;
                if (c.TrongKhung && !TrongBang(c, tot, chu, mau)) { ctNgo[tot.Ten] = nhan == "tu" ? NGO_TU : "đầu phun"; continue; }
                if (!c.TrongKhung) ctChac.Add(tot.Ten);
                string cu;
                if (ChuThich.TryGetValue(tot.Ten, out cu) && (cu == "tu") != (nhan == "tu")) { ChuThich.Remove(tot.Ten); ctTrung.Add(tot.Ten); }
                else ChuThich[tot.Ten] = nhan;
            }
        }

        // ===== lưới cạnh =====
        static long O(int t, int x, int y) { return ((long)t << 56) ^ ((long)(x & 0xFFFFFFF) << 28) ^ (long)(y & 0xFFFFFFF); }

        void DungLuoi()
        {
            luoi = new Dictionary<long, List<int>>(); canh = new List<double[]>();
            for (int i = 0; i < Net.Count; i++)
            {
                NetNd n = Net[i];
                int m = n.X.Length;
                for (int k = 0; k + 1 < m + (n.Kin ? 1 : 0); k++)
                {
                    double x1 = n.X[k], y1 = n.Y[k], x2 = n.X[(k + 1) % m], y2 = n.Y[(k + 1) % m], l = Kc(x1, y1, x2, y2);
                    n.Dai += l;
                    if (n.Bo || l > 5000) continue;
                    int s = (int)(l / 0.5) + 1; long truoc = -1;
                    for (int j = 0; j <= s; j++)
                    {
                        long o = O(n.Tang, (int)Math.Floor(x1 + (x2 - x1) * j / s), (int)Math.Floor(y1 + (y2 - y1) * j / s));
                        if (o == truoc) continue;
                        truoc = o;
                        List<int> ds;
                        if (!luoi.TryGetValue(o, out ds)) luoi[o] = ds = new List<int>();
                        ds.Add(canh.Count);
                    }
                    canh.Add(new double[] { x1, y1, x2, y2, i });
                }
            }
        }

        static double Kc(double x1, double y1, double x2, double y2) { return Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1)); }

        static double KcCanh(double x, double y, double[] s)
        {
            double dx = s[2] - s[0], dy = s[3] - s[1], l2 = dx * dx + dy * dy, t = l2 > 0 ? Math.Max(0, Math.Min(1, ((x - s[0]) * dx + (y - s[1]) * dy) / l2)) : 0;
            return Kc(x, y, s[0] + t * dx, s[1] + t * dy);
        }

        /// Các nét (chỉ số) đi qua trong bán kính r ≤ 1 m quanh điểm.
        HashSet<int> Gan(int tang, double x, double y, double r)
        {
            HashSet<int> kq = new HashSet<int>();
            for (int gx = (int)Math.Floor(x) - 1; gx <= (int)Math.Floor(x) + 1; gx++)
                for (int gy = (int)Math.Floor(y) - 1; gy <= (int)Math.Floor(y) + 1; gy++)
                {
                    List<int> ds;
                    if (luoi.TryGetValue(O(tang, gx, gy), out ds)) foreach (int c in ds) if (KcCanh(x, y, canh[c]) <= r) kq.Add((int)canh[c][4]);
                }
            return kq;
        }

        // ống chạm thân tủ: người dùng vẽ ống tới mép tủ, hoặc tủ áp sát ống
        static double RTu(KhoiNd b) { return Math.Min(1, b.Co / 2 + 0.05); }

        bool TrenOng(int tang, double x, double y, double r) { foreach (int i in Gan(tang, x, y, r)) if (Net[i].Ong) return true; return false; }

        /// Lan từ các nét đang là ống (và các nét goc) sang nét thoả dk khi một đầu mút nét này nằm trên nét kia (≤ r); trả các nét lan tới + goc (chưa đặt Ong).
        HashSet<int> Lan(Predicate<NetNd> dk, double r, HashSet<int> ongCham, IEnumerable<int> goc)
        {
            Dictionary<int, List<int>> ke = new Dictionary<int, List<int>>();
            for (int i = 0; i < Net.Count; i++)
            {
                NetNd n = Net[i];
                if (n.Bo || !(n.Ong || dk(n))) continue;
                for (int d = 0; d < n.X.Length; d += Math.Max(1, n.X.Length - 1))
                    foreach (int j in Gan(n.Tang, n.X[d], n.Y[d], r))
                    {
                        if (j == i || Net[j].Bo || !(Net[j].Ong || dk(Net[j])) || (n.Ong && Net[j].Ong)) continue;
                        Them(ke, i, j); Them(ke, j, i);
                    }
            }
            HashSet<int> toi = new HashSet<int>(goc); Queue<int> q = new Queue<int>();
            foreach (int i in ke.Keys) if (Net[i].Ong || toi.Contains(i)) q.Enqueue(i);
            while (q.Count > 0)
            {
                int i = q.Dequeue();
                foreach (int j in ke[i])
                {
                    if (Net[j].Ong) { if (ongCham != null) ongCham.Add(j); continue; }
                    if (ongCham != null && Net[i].Ong) ongCham.Add(i);
                    if (toi.Add(j)) q.Enqueue(j);
                }
            }
            return toi;
        }
        static void Them(Dictionary<int, List<int>> d, int a, int b) { List<int> ds; if (!d.TryGetValue(a, out ds)) d[a] = ds = new List<int>(); ds.Add(b); }

        /// Các nét chạm nét i: đầu mút nét này nằm trên nét kia (≤ 0,06 m) hoặc cắt ngang.
        HashSet<int> Cham(int i)
        {
            NetNd n = Net[i]; HashSet<int> kq = new HashSet<int>(), xet = new HashSet<int>(); int m = n.X.Length;
            for (int k = 0; k + 1 < m + (n.Kin ? 1 : 0); k++)
            {
                double[] a = new double[] { n.X[k], n.Y[k], n.X[(k + 1) % m], n.Y[(k + 1) % m] }; double l = Kc(a[0], a[1], a[2], a[3]);
                if (l > 5000) continue;
                int s = (int)(l / 0.5) + 1; List<int> ds; xet.Clear();
                for (int j = 0; j <= s; j++)
                {
                    int gx = (int)Math.Floor(a[0] + (a[2] - a[0]) * j / s), gy = (int)Math.Floor(a[1] + (a[3] - a[1]) * j / s);
                    for (int u = 0; u < 9; u++) if (luoi.TryGetValue(O(n.Tang, gx - 1 + u / 3, gy - 1 + u % 3), out ds)) xet.UnionWith(ds);
                }
                foreach (int c in xet)
                {
                    double[] b = canh[c]; int j = (int)b[4];
                    if (j == i || kq.Contains(j)) continue;
                    if (Math.Min(Math.Min(KcCanh(a[0], a[1], b), KcCanh(a[2], a[3], b)), Math.Min(KcCanh(b[0], b[1], a), KcCanh(b[2], b[3], a))) <= R_CHAM || (KhacPhia(a, b) && KhacPhia(b, a))) kq.Add(j);
                }
            }
            return kq;
        }
        static bool KhacPhia(double[] a, double[] b) // hai đầu đoạn b nằm hai bên đường thẳng a
        {
            double dx = a[2] - a[0], dy = a[3] - a[1];
            return (dx * (b[1] - a[1]) - dy * (b[0] - a[0])) * (dx * (b[3] - a[1]) - dy * (b[2] - a[0])) < 0;
        }

        // ===== nhận dạng =====
        string NguoiGan(string khoa) { string v; return NguoiDung.TryGetValue(khoa, out v) ? v : null; }
        static bool LaDau(string nhan) { return nhan.StartsWith("dau", StringComparison.Ordinal); }

        public void Chay()
        {
            foreach (NetNd n in Net)
            {
                n.Kieu = n.Layer + "|" + n.Mau;
                int m = n.X.Length;
                bool kin = n.Kin || (m > 2 && Kc(n.X[0], n.Y[0], n.X[m - 1], n.Y[m - 1]) < 0.001);
                // đám mây khoanh vùng vẽ cùng layer, cùng màu với ống
                n.Bo = n.May = !n.Xd && kin && m >= 8 && n.Cong >= 0.8;
            }
            DungLuoi();
            BoKyHieuNgat();
            NhanTheoTen();
            bool coOng = false, coDau = false;
            for (int vong = 0; vong < 4; vong++)
            {
                DungDiemChen();
                bool doi = BoTuGhepNham() | KhoiTheoOng() | OngTheoDau() | OngCungMau();
                coOng = Net.Exists(delegate(NetNd n) { return n.Ong; }); coDau = Khoi.Exists(delegate(KhoiNd b) { return LaDau(b.Nhan); });
                if (!doi && !(vong == 0 && !coOng && OngTheoChu())) break;
            }
            TuVaOngDung();
            // mọi dòng chú thích của bản vẽ cùng ghi một hướng lắp ⇒ áp cho đầu phun không tự nói hướng
            if (HuongChuThich.Count == 1)
                foreach (string h in HuongChuThich)
                    foreach (KhoiNd b in Khoi)
                        if (b.Nhan == "dau" && b.Ma == null && NguoiGan("K:" + b.Ten) == null && !ChuThich.ContainsKey(b.Ten) && !RE_XUONG.IsMatch(Hoa(b.Ten))) b.Nhan = h;
            BaoSot();
            LapUngVien();
        }

        /// Không tự nhận nhưng phải nói ra: block lạ nằm trên ống (có thể là đầu phun), nét layer lạ nối các cụm ống đang rời (có thể là ống chính).
        void BaoSot()
        {
            const string CACH = "; đúng vậy thì mở thẻ Số quét được, chọn \"Nhận là\" rồi quét lại.", CACH_BO = ": mở thẻ Số quét được, chọn \"Nhận là\" = bỏ rồi quét lại.";
            SortedDictionary<string, int[]> kh = new SortedDictionary<string, int[]>(StringComparer.OrdinalIgnoreCase); List<string> ds = new List<string>();
            foreach (KhoiNd b in Khoi)
            {
                if (b.Nhan != "" || b.TamPhu || b.Co < 0.05 || b.Co >= CO_LON || TenKhop(b.Ten, qu.KhoiBo)) continue;
                int[] c; if (!kh.TryGetValue(b.Ten, out c)) kh[b.Ten] = c = new int[2];
                c[0]++; if (TrenOng(b.Tang, b.X, b.Y, R_TREN_ONG)) c[1]++;
            }
            foreach (KeyValuePair<string, int[]> kv in kh)
            {
                string ngo; if (ctNgo.TryGetValue(kv.Key, out ngo) && ngo == NGO_TU) continue; // nêu ở câu chú thích bên dưới
                if ((kv.Value[1] >= 3 && kv.Value[1] >= 0.5 * kv.Value[0]) || tronBo.Contains(kv.Key)) { ds.Add(kv.Key + " (" + kv.Value[1] + ")"); neu.Add("K:" + kv.Key); }
            }
            if (ds.Count > 0) CanhBao.Add("Block nằm trên ống mà chưa nhận là gì, không tính: " + string.Join(", ", ds.ToArray()) + " — có thể là đầu phun" + (tronBo.Count > 0 ? " hoặc ống đứng" : "") + CACH);
            ds.Clear(); foreach (KeyValuePair<string, int> kv in tuXuyen) ds.Add(kv.Key + " (" + kv.Value + ")");
            if (ds.Count > 0) CanhBao.Add("Block nhận là tủ theo bảng chú thích nhưng ống vẽ đi xuyên qua tâm: " + string.Join(", ", ds.ToArray()) + " — kiểm lại; là đầu phun thì mở thẻ Số quét được, chọn \"Nhận là\" rồi quét lại.");
            SortedDictionary<string, int> doan = new SortedDictionary<string, int>(StringComparer.OrdinalIgnoreCase); ds.Clear();
            foreach (KhoiNd b in Khoi) if (LaDau(b.Nhan) && dauDoan.Contains(b.Ten)) { int c; doan.TryGetValue(b.Ten, out c); doan[b.Ten] = c + 1; }
            foreach (KeyValuePair<string, int> kv in doan) ds.Add(kv.Key + " (" + kv.Value + ")");
            if (ds.Count > 0) CanhBao.Add("Đầu phun do máy đoán vì tâm block nằm trên ống: " + string.Join(", ", ds.ToArray()) + " — không phải đầu phun thì số đầu, cột áp bơm đều sai" + CACH_BO);
            ds.Clear(); foreach (KeyValuePair<string, string> kv in ctNgo) if (Khoi.Exists(delegate(KhoiNd b) { return b.Nhan == "" && !TenKhop(b.Ten, qu.KhoiBo) && string.Equals(b.Ten, kv.Key, StringComparison.OrdinalIgnoreCase); })) { ds.Add(kv.Key + " (" + kv.Value + ")"); neu.Add("K:" + kv.Key); }
            if (ds.Count > 0) CanhBao.Add("Block có dòng chữ kiểu chú thích đặt cạnh trên mặt bằng, chưa chắc là bảng chú thích nên không tính: " + string.Join(", ", ds.ToArray()) + CACH);
            if (ctTrung.Count > 0) { ds = new List<string>(ctTrung); ds.Sort(StringComparer.Ordinal); foreach (string x in ds) neu.Add("K:" + x); CanhBao.Add("Bảng chú thích gán hai nghĩa đầu phun và tủ cho cùng một block, không lấy nghĩa nào: " + string.Join(", ", ds.ToArray()) + "; mở thẻ Số quét được, chọn \"Nhận là\" rồi quét lại."); }
            ds.Clear(); foreach (NetNd n in Net) if (n.Bo && lyDo.ContainsKey("M:" + n.Kieu)) ds.Add(Diem(n.Tang, n.X[0], n.Y[0]));
            SoHinhBo = ds.Count;
            if (SoHinhBo > 0) CanhBao.Add(SoHinhBo + " đám mây khoanh vùng / ký hiệu ngắt ống vẽ cùng kiểu nét với ống: bỏ qua, tại " + KeCho(ds) + ".");

            SortedDictionary<double, List<TronNd>> tron = new SortedDictionary<double, List<TronNd>>(); List<TronNd> daNeu = new List<TronNd>(); ds.Clear();
            foreach (TronNd t in Tron)
            {
                if (t.Dung || t.R <= 0.02 || !TrenOng(t.Tang, t.X, t.Y, R_TREN_ONG) || Khoi.Exists(delegate(KhoiNd b) { return b.Nhan != "" && b.Tang == t.Tang && Kc(b.X, b.Y, t.X, t.Y) <= R_TREN_ONG; })) continue;
                List<TronNd> c; double r = Math.Round(t.R, 3); if (!tron.TryGetValue(r, out c)) tron[r] = c = new List<TronNd>(); c.Add(t);
            }
            foreach (List<TronNd> c in tron.Values)
                if (c.Count >= 3) foreach (TronNd t in c) if (!daNeu.Exists(delegate(TronNd u) { return u.Tang == t.Tang && Kc(u.X, u.Y, t.X, t.Y) <= R_TREN_ONG; })) { daNeu.Add(t); ds.Add(Diem(t.Tang, t.X, t.Y)); } // vòng đồng tâm: một ký hiệu
            if (ds.Count > 0) CanhBao.Add(ds.Count + " vòng tròn rời nằm trên ống, không tính: có thể là đầu phun đã EXPLODE, thiếu đầu phun thì cột áp bơm thấp hơn thật, tại " + KeCho(ds) + " — đúng vậy thì gom lại thành block rồi quét lại.");

            int[] cum; double[] daiCum; double tong = 0; Dictionary<int, HashSet<int>> ke = new Dictionary<int, HashSet<int>>(), noi = new Dictionary<int, HashSet<int>>(); CumOng(ke, out cum, out daiCum);
            foreach (double l in daiCum) tong += l;
            foreach (KeyValuePair<int, HashSet<int>> kv in ke) foreach (int j in kv.Value) { HashSet<int> c; if (!noi.TryGetValue(j, out c)) noi[j] = c = new HashSet<int>(); c.Add(cum[kv.Key]); }
            SortedDictionary<string, HashSet<int>> kieu = new SortedDictionary<string, HashSet<int>>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<int, HashSet<int>> kv in noi)
            {
                NetNd n = Net[kv.Key]; HashSet<int> c;
                if (n.Ong || n.Bo || n.Kin || kv.Value.Count < 2 || (LayerLoai(n.Layer) && !NghiCapNuoc(n.Layer)) || !Sat(kv.Key)) continue;
                if (!kieu.TryGetValue(n.Kieu, out c)) kieu[n.Kieu] = c = new HashSet<int>(); c.UnionWith(kv.Value);
            }
            foreach (KeyValuePair<string, HashSet<int>> kv in kieu)
            {
                double dai = 0, lon = 0; foreach (int c in kv.Value) { dai += daiCum[c]; lon = Math.Max(lon, daiCum[c]); }
                if (kv.Value.Count < 3 || dai - lon < 0.2 * tong) continue;
                int g = kv.Key.LastIndexOf('|'); neu.Add("M:" + kv.Key);
                CanhBao.Add("Nét layer " + kv.Key.Substring(0, g) + " (màu " + kv.Key.Substring(g + 1) + ") nối " + kv.Value.Count + " cụm ống đang rời nhau — có thể là ống chính" + CACH);
            }
        }

        // cung ngắn vẽ ở đầu ống cắt: hai đầu không nối tiếp nét nào khác (cung bo góc của ống thì nối cả hai đầu, có khi sang ống layer khác vì đổi cỡ)
        void BoKyHieuNgat()
        {
            foreach (NetNd n in Net)
            {
                if (n.Bo || n.Xd || n.Cong < 1 || n.Dai >= 2 || Hoa(n.Layer).StartsWith("PCCC_ONG", StringComparison.Ordinal)) continue;
                int m = n.X.Length - 1, noi = 0;
                for (int d = 0; d <= m; d += Math.Max(1, m))
                    foreach (int j in Gan(n.Tang, n.X[d], n.Y[d], 0.01)) if (Net[j] != n && !Net[j].Bo && (Net[j].Kieu == n.Kieu || LyDoTen(Net[j].Layer) != "") && Net[j].Cong < 1) { noi++; break; }
                n.Bo = noi < 2;
            }
        }

        void NhanTheoTen()
        {
            foreach (KhoiNd b in Khoi)
            {
                string k = "K:" + b.Ten, ng = NguoiGan(k), ct;
                if (ng != null) { b.Nhan = ng; lyDo[k] = "người dùng nhận"; }
                else if (b.XdDau) { b.Nhan = "dau"; lyDo[k] = "có XData K"; }
                else if (b.Ma != null)
                {
                    b.Nhan = b.Ma.StartsWith("SPR_DAU_", StringComparison.OrdinalIgnoreCase) ? b.Ma.EndsWith("_UP", StringComparison.OrdinalIgnoreCase) ? "dau_len" : b.Ma.EndsWith("_SIDE", StringComparison.OrdinalIgnoreCase) ? "dau_ngang" : "dau"
                        : b.Ma == "HVT_TU" ? "tu" : b.XdDung || b.Ma == "NUOC_TRUC_DUNG" ? "dung" : "khong";
                    if (b.Nhan != "khong") lyDo[k] = "mã thiết bị của plugin " + b.Ma;
                }
                else if (TenKhop(b.Ten, qu.KhoiDau)) { b.Nhan = HuongTuChu(b.Ten); lyDo[k] = "tên đầu phun"; }
                else if (TenKhop(b.Ten, qu.KhoiTu) || (b.CoTu && b.Co <= 3)) { b.Nhan = "tu"; lyDo[k] = "tên tủ chữa cháy"; }
                else if (b.XdDung || (TenKhop(b.Ten, qu.KhoiDung) && b.Co <= 1)) { b.Nhan = "dung"; lyDo[k] = "tên / XData ống đứng"; }
                else if (ChuThich.TryGetValue(b.Ten, out ct) && b.Co <= 3) { b.Nhan = ct; lyDo[k] = THEO_CT; }
            }
            // layer có "DN25" chưa đủ là ống: bản vẽ báo cháy, kiến trúc chép layer mẫu cũng có ⇒ cần thêm đầu phun, tủ, ống đứng, nhãn đầu phun / họng nước hoặc chữ DN trong khung
            bool chung = Chu.Count > 0 || ctNgo.Count > 0 || Khoi.Exists(delegate(KhoiNd b) { return b.Nhan != "" && b.Nhan != "khong"; });
            foreach (NetNd n in Net)
            {
                string ng = NguoiGan("M:" + n.Kieu) ?? NguoiGan("L:" + n.Layer), ld;
                if (ng != null) { n.Bo = ng != "ong" || n.May; n.Ong = !n.Bo; if (n.Ong) lyDo["M:" + n.Kieu] = "người dùng nhận"; continue; }
                if (n.Bo) continue;
                if (n.Xd) { n.Ong = true; continue; }
                ld = LyDoTen(n.Layer);
                if (ld != "" && (chung || LaLayerOng(n.Layer, qu))) { n.Ong = true; lyDo["M:" + n.Kieu] = ld; }
            }
        }

        // ký hiệu lệch một phía (đầu phun ngang có quạt phun, ống đứng kèm mũi tên): tâm hình rời khỏi ống mà điểm chèn nằm trên ống. Block chưa biết là gì thì không xét, phụ kiện cũng chèn trên ống
        void DungDiemChen()
        {
            foreach (KhoiNd b in Khoi)
                if ((LaDau(b.Nhan) || b.Nhan == "dung") && !double.IsNaN(b.XChen) && !TrenOng(b.Tang, b.X, b.Y, R_TREN_ONG) && TrenOng(b.Tang, b.XChen, b.YChen, R_TREN_ONG)) { b.X = b.XChen; b.Y = b.YChen; }
        }

        const string THEO_CT = "theo bảng chú thích";
        // chú thích ghi tủ mà ống đi xuyên tâm quá nửa số cái (từ 3): chữ nằm trong khung tầng ⇒ nhãn ghép nhầm block, bỏ; bảng ngoài khung ⇒ tin chữ, chỉ báo. Ống dừng ở tâm thì vẫn là tủ
        bool BoTuGhepNham()
        {
            Dictionary<string, int[]> dem = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase); List<double[]> mut = null; bool doi = false; string ld;
            foreach (KhoiNd b in Khoi)
            {
                if (b.Nhan != "tu" || !lyDo.TryGetValue("K:" + b.Ten, out ld) || ld != THEO_CT) continue;
                int[] c; if (!dem.TryGetValue(b.Ten, out c)) dem[b.Ten] = c = new int[2];
                if (mut == null) mut = DauMut();
                c[0]++; if (TrenOng(b.Tang, b.X, b.Y, R_TREN_ONG) && (!mut.Exists(delegate(double[] m) { return Tai(m, b.Tang, b.X, b.Y, R_TREN_ONG); }) || GiuaOng(mut, b.Tang, b.X, b.Y, R_TREN_ONG))) c[1]++;
            }
            tuXuyen.Clear();
            foreach (KhoiNd b in Khoi)
            {
                int[] c; if (b.Nhan != "tu" || !dem.TryGetValue(b.Ten, out c) || c[1] < 3 || c[1] < 0.5 * c[0]) continue;
                if (ctChac.Contains(b.Ten)) { tuXuyen[b.Ten] = c[1]; continue; }
                b.Nhan = ""; ChuThich.Remove(b.Ten); lyDo.Remove("K:" + b.Ten); doi = true;
            }
            return doi;
        }

        // block lạ cùng cỡ với đầu phun đã nhận (một ký hiệu lưu thành hai tên block)
        bool GiongDau(KhoiNd b)
        {
            return b.Nhan == "" && !b.TamPhu && b.Co >= 0.05 && !TenKhop(b.Ten, qu.KhoiBo) && Khoi.Exists(delegate(KhoiNd d) { return LaDau(d.Nhan) && d.Ma == null && Math.Abs(d.Co - b.Co) <= 0.005 * b.Co; });
        }

        // block lạ lặp nhiều lần (cùng cỡ với đầu phun đã nhận thì từ 3 cái) mà tâm hình nằm trên ống ⇒ đầu phun
        bool KhoiTheoOng()
        {
            Dictionary<string, int[]> dem = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);
            foreach (KhoiNd b in Khoi)
            {
                if (b.Nhan != "" || TenKhop(b.Ten, qu.KhoiBo)) continue;
                int[] c; if (!dem.TryGetValue(b.Ten, out c)) dem[b.Ten] = c = new int[3];
                c[0]++; if (b.Co > CO_DAU_MAX || b.Co < 0.05 || b.TamPhu) c[2]++; else if (TrenOng(b.Tang, b.X, b.Y, R_TREN_ONG)) c[1]++;
            }
            bool doi = false; HashSet<string> giong = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (KhoiNd b in Khoi) { int[] c; if (b.Nhan == "" && dem.TryGetValue(b.Ten, out c) && c[0] >= 3 && c[0] < SO_KHOI_MIN && c[1] >= 0.8 * c[0] && !giong.Contains(b.Ten) && GiongDau(b)) giong.Add(b.Ten); }
            foreach (KhoiNd b in Khoi)
            {
                int[] c;
                if (b.Nhan != "" || !dem.TryGetValue(b.Ten, out c) || c[2] > 0 || (c[0] < SO_KHOI_MIN && !giong.Contains(b.Ten)) || c[1] < 0.8 * c[0]) continue;
                b.Nhan = HuongTuChu(b.Ten); doi = true; dauDoan.Add(b.Ten); lyDo["K:" + b.Ten] = c[1] + "/" + c[0] + " cái có tâm nằm trên ống";
            }
            return doi;
        }

        // nét đi qua đầu phun: qua tâm hình; quanh tâm không có nét nào (ký hiệu lệch một phía) thì qua điểm chèn
        HashSet<int> NetQua(KhoiNd b)
        {
            HashSet<int> g = Gan(b.Tang, b.X, b.Y, R_TREN_ONG);
            return g.Count == 0 && LaDau(b.Nhan) && !double.IsNaN(b.XChen) ? Gan(b.Tang, b.XChen, b.YChen, R_TREN_ONG) : g;
        }

        // kiểu nét đi qua tâm của quá nửa số đầu phun chưa có ống ⇒ ống
        bool OngTheoDau()
        {
            int dau = 0; List<HashSet<int>> le = new List<HashSet<int>>();
            foreach (KhoiNd b in Khoi)
            {
                if (!LaDau(b.Nhan)) continue;
                dau++;
                HashSet<int> g = NetQua(b); bool co = false;
                foreach (int i in g) if (Net[i].Ong) co = true;
                if (!co) le.Add(g);
            }
            if (le.Count < 3 || le.Count < 0.1 * dau) return false; // vài đầu lẻ là lỗi người vẽ, không phải kiểu ống khác
            Dictionary<string, int> dem = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase); string tot = null;
            foreach (HashSet<int> g in le)
            {
                HashSet<string> da = new HashSet<string>();
                foreach (int i in g)
                {
                    string k = Net[i].Kieu;
                    if (Net[i].Bo || LayerLoai(Net[i].Layer) || !da.Add(k)) continue;
                    int c; dem.TryGetValue(k, out c); dem[k] = c + 1;
                    if (tot == null || c + 1 > dem[tot]) tot = k;
                }
            }
            if (tot == null || dem[tot] < 3 || dem[tot] < 0.5 * le.Count) return false;
            LayKieu(tot);
            lyDo["M:" + tot] = "đi qua tâm " + dem[tot] + "/" + le.Count + " đầu phun";
            return true;
        }

        // chỉ lấy phần dính đầu phun, tủ rồi lan theo chỗ nối (hở ≤ R_NOI: ký hiệu van): layer "0" màu 1 còn chứa ghi chú, chi tiết
        void LayKieu(string kieu)
        {
            foreach (KhoiNd b in Khoi)
                if (LaDau(b.Nhan) || b.Nhan == "tu" || GiongDau(b)) foreach (int i in b.Nhan == "tu" ? Gan(b.Tang, b.X, b.Y, RTu(b)) : NetQua(b)) if (!Net[i].Bo && Net[i].Kieu == kieu) Net[i].Ong = true;
            foreach (int i in Lan(delegate(NetNd n) { return n.Kieu == kieu; }, R_NOI, null, new int[0])) Net[i].Ong = true;
        }

        // ống chính nằm layer khác, cùng màu, nối tiếp vào ống đã nhận (ống chính layer "0" màu 240, nhánh trên layer DN màu 240)
        bool OngCungMau()
        {
            double tong = 0; Dictionary<int, double> mau = new Dictionary<int, double>();
            foreach (NetNd n in Net) if (n.Ong) { double l; mau.TryGetValue(n.Mau, out l); mau[n.Mau] = l + n.Dai; tong += n.Dai; }
            if (tong <= 0) return false;
            Dictionary<string, double> kieu = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            foreach (NetNd n in Net)
            {
                double l;
                if (n.Ong || n.Bo || Array.IndexOf(MAU_NEN, n.Mau) >= 0 || !mau.TryGetValue(n.Mau, out l) || l < 0.2 * tong || LayerLoai(n.Layer)) continue;
                kieu.TryGetValue(n.Kieu, out l); kieu[n.Kieu] = l + n.Dai;
            }
            bool doi = false; int[] cum = null; Dictionary<int, HashSet<int>> ke = new Dictionary<int, HashSet<int>>(); double[] daiCum = null;
            foreach (KeyValuePair<string, double> kv in kieu)
            {
                if (kv.Value < 0.1 * tong) continue; // vài nét ngắn cùng màu: ký hiệu cắt ống, van
                if (cum == null || doi) CumOng(ke, out cum, out daiCum);
                HashSet<int> cham = new HashSet<int>(); double dai = 0, daiCham = 0, daiNoi = 0;
                Predicate<NetNd> cung = delegate(NetNd n) { return n.Kieu == kv.Key; };
                HashSet<int> toi = Lan(cung, R_CHAM, cham, new int[0]), co = new HashSet<int>();
                foreach (int i in cham) daiCham += Net[i].Dai;
                toi = Lan(cung, R_CHAM, null, CatNgang(kv.Key, toi, ke, cum)); // ống chính nhận nhờ cắt ngang kéo theo mạch vòng nối vào nó
                foreach (int i in toi) { dai += Net[i].Dai; foreach (int j in ChamNho(ke, i)) if (cum[j] >= 0) co.Add(cum[j]); }
                double lonNhat = 0; foreach (int c in co) { daiNoi += daiCum[c]; lonNhat = Math.Max(lonNhat, daiCum[c]); }
                // nối các cụm ống đang rời nhau; mạng đã liền thì nét cùng màu cắt qua là trục, tường, đường chỉ
                if (dai < 0.5 * kv.Value || Math.Max(daiCham, daiNoi - lonNhat) < 0.2 * tong) continue;
                foreach (int i in toi) Net[i].Ong = true;
                lyDo["M:" + kv.Key] = "cùng màu, nối tiếp vào ống"; doi = true;
            }
            return doi;
        }

        /// Cụm ống nối liền (chạm hoặc cắt ngang): cum[i] = cụm của nét i, −1 = không phải ống; dai[c] = tổng chiều dài. ke nhớ kết quả Cham.
        void CumOng(Dictionary<int, HashSet<int>> ke, out int[] cum, out double[] dai)
        {
            cum = new int[Net.Count]; dai = new double[Net.Count];
            for (int i = 0; i < Net.Count; i++) cum[i] = -1;
            for (int i = 0; i < Net.Count; i++)
            {
                if (!Net[i].Ong || cum[i] >= 0) continue;
                Queue<int> q = new Queue<int>(); q.Enqueue(i); cum[i] = i;
                while (q.Count > 0)
                {
                    int a = q.Dequeue(); dai[i] += Net[a].Dai;
                    foreach (int j in ChamNho(ke, a)) if (Net[j].Ong && cum[j] < 0) { cum[j] = i; q.Enqueue(j); }
                }
            }
        }
        HashSet<int> ChamNho(Dictionary<int, HashSet<int>> ke, int i) { HashSet<int> v; if (!ke.TryGetValue(i, out v)) ke[i] = v = Cham(i); return v; }

        /// Có đầu mút sát ống / nét cùng kiểu; trục, đường chỉ kéo dài qua mạng thì không.
        bool Sat(int i)
        {
            NetNd n = Net[i];
            for (int d = 0; d < n.X.Length; d += n.X.Length - 1)
                foreach (int j in Gan(n.Tang, n.X[d], n.Y[d], R_NOI)) if (j != i && (Net[j].Ong || Net[j].Kieu == n.Kieu)) return true;
            return false;
        }

        /// toi + các nét cùng kiểu chỉ cắt ngang mạng: phải nối được từ 2 cụm ống chưa có đường nối và có đầu mút sát ống / nét cùng kiểu (trục kéo dài qua thì không).
        HashSet<int> CatNgang(string kieu, HashSet<int> toi, Dictionary<int, HashSet<int>> ke, int[] cum)
        {
            HashSet<int> kq = new HashSet<int>(toi), co = new HashSet<int>();
            foreach (int i in toi) foreach (int j in ChamNho(ke, i)) co.Add(cum[j]);
            for (int i = 0; i < Net.Count; i++)
            {
                NetNd n = Net[i];
                if (n.Ong || n.Bo || n.Kin || n.Kieu != kieu || toi.Contains(i)) continue;
                HashSet<int> moi = new HashSet<int>();
                foreach (int j in ChamNho(ke, i)) if (cum[j] >= 0 && !co.Contains(cum[j])) moi.Add(cum[j]);
                if (moi.Count < 2 || !Sat(i)) continue;
                kq.Add(i); co.UnionWith(moi);
            }
            return kq;
        }

        // tên layer, tên block đều vô nghĩa: kiểu nét có chữ DN chạy dọc sát bên; chỉ nhận khi đã có đầu phun nằm trên nó
        bool OngTheoChu()
        {
            Dictionary<string, int> dem = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase); int tong = 0;
            foreach (ChuNd c in Chu)
            {
                HashSet<string> da = new HashSet<string>();
                foreach (int i in Gan(c.Tang, c.X, c.Y, 0.6))
                    if (!Net[i].Bo && !LayerLoai(Net[i].Layer) && KcSong(Net[i], c) <= R_CHU && da.Add(Net[i].Kieu)) { int x; dem.TryGetValue(Net[i].Kieu, out x); dem[Net[i].Kieu] = x + 1; }
                if (da.Count > 0) tong++;
            }
            List<string> ds = new List<string>(dem.Keys); ds.Sort(delegate(string a, string b) { return dem[b] != dem[a] ? dem[b].CompareTo(dem[a]) : string.CompareOrdinal(a, b); });
            foreach (string k in ds)
            {
                if (dem[k] < 5 || dem[k] < 0.25 * tong) break;
                List<NetNd> thu = Net.FindAll(delegate(NetNd n) { return !n.Bo && n.Kieu == k; });
                foreach (NetNd n in thu) n.Ong = true;
                int dau = 0, tu = 0, soTu = 0;
                foreach (KhoiNd b in Khoi)
                    if (LaDau(b.Nhan)) { if (TrenOng(b.Tang, b.X, b.Y, R_TREN_ONG)) dau++; }
                    else if (b.Nhan == "tu") { soTu++; if (TrenOng(b.Tang, b.X, b.Y, RTu(b))) tu++; }
                bool nhan = dau >= 3 || (tu > 0 && tu >= 0.5 * soTu) || KhoiTheoOng();
                foreach (NetNd n in thu) n.Ong = false;
                if (nhan) { LayKieu(k); lyDo["M:" + k] = dem[k] + " chữ DN chạy dọc sát bên"; return true; }
            }
            return false;
        }

        // từ chữ tới cạnh gần nhất chạy song song với chữ; không có ⇒ double.MaxValue
        static double KcSong(NetNd n, ChuNd c)
        {
            double tot = double.MaxValue;
            for (int k = 0; k + 1 < n.X.Length; k++)
                if (double.IsNaN(c.Goc) || Math.Abs(Math.Sin(Math.Atan2(n.Y[k + 1] - n.Y[k], n.X[k + 1] - n.X[k]) - c.Goc)) < 0.17) tot = Math.Min(tot, KcCanh(c.X, c.Y, new double[] { n.X[k], n.Y[k], n.X[k + 1], n.Y[k + 1] }));
            return tot;
        }

        /// Cỡ ghi bằng chữ chạy dọc ống s, lấy chữ gần (x; y) nhất; chữ gần một ống song song khác hơn là của ống ấy. 0 = không có.
        static int DnTheoChu(NetNd s, double x, double y, List<NetNd> net, List<ChuNd> chu)
        {
            int dn = 0; double tot = double.MaxValue;
            foreach (ChuNd c in chu)
            {
                double k = Kc(c.X, c.Y, x, y), d;
                if (c.Dn <= 0 || c.Tang != s.Tang || k >= tot || (d = KcSong(s, c)) > R_CHU || net.Exists(delegate(NetNd n) { return n.Ong && n.Tang == s.Tang && KcSong(n, c) < d - 1e-6; })) continue;
                tot = k; dn = c.Dn;
            }
            return dn;
        }

        /// Cỡ ống tại đầu mút m; đoạn không ghi cỡ thì theo đoạn nối thẳng hàng với nó (nhánh vẽ cắt ở từng đầu phun). 0 = chưa rõ.
        int DnDau(List<double[]> mut, double[] m)
        {
            for (int i = 0; m != null && i < 30; i++)
            {
                int dn = m[3] > 0 ? (int)m[3] : DnTheoChu(Net[(int)m[5]], m[0], m[1], Net, chuMui);
                if (dn > 0) return dn;
                double[] a = m, cuoi = mut.Find(delegate(double[] z) { return z != a && z[5] == a[5]; });
                m = mut.Find(delegate(double[] z) { return z[5] != a[5] && Tai(z, (int)cuoi[2], cuoi[0], cuoi[1], 0.02) && Math.Cos(z[4] - cuoi[4]) < -0.98; });
            }
            return 0;
        }

        // đầu mút ống đã nhận: {x, y, tầng, DN theo XData, tên layer (0 = không ghi), hướng đi vào ống, chỉ số nét}
        List<double[]> DauMut()
        {
            List<double[]> mut = new List<double[]>();
            for (int i = 0; i < Net.Count; i++)
            {
                NetNd n = Net[i]; if (!n.Ong || n.Kin) continue;
                bool chuDn, ngoai; int m = n.X.Length - 1, dn = n.Dn > 0 ? n.Dn : DnTuLayer(n.Layer, out chuDn, out ngoai);
                mut.Add(new double[] { n.X[0], n.Y[0], n.Tang, dn, Math.Atan2(n.Y[1] - n.Y[0], n.X[1] - n.X[0]), i }); mut.Add(new double[] { n.X[m], n.Y[m], n.Tang, dn, Math.Atan2(n.Y[m - 1] - n.Y[m], n.X[m - 1] - n.X[m]), i });
            }
            return mut;
        }
        static bool Tai(double[] m, int tang, double x, double y, double r) { return m[2] == tang && Kc(m[0], m[1], x, y) <= r; }
        // điểm nằm giữa hai đoạn ống thẳng hàng
        static bool GiuaOng(List<double[]> mut, int tang, double x, double y, double r)
        {
            List<double[]> g = mut.FindAll(delegate(double[] m) { return Tai(m, tang, x, y, r); });
            return g.Exists(delegate(double[] a) { return g.Exists(delegate(double[] b) { return Math.Cos(a[4] - b[4]) < -0.98; }); });
        }

        /// Chữ cỡ ống đặt ở chỗ nó chỉ, như DatChuDn: mỗi đầu mũi chạm ống một chữ; không mũi nào chạm ống thì ở nơi viết.
        List<ChuNd> ChuTheoMui()
        {
            List<ChuNd> tat = new List<ChuNd>(Chu), kq = new List<ChuNd>(); tat.AddRange(ChuMl);
            foreach (ChuNd c in tat)
            {
                int so = kq.Count;
                foreach (MuiNd m in c.Mui) if (TrenOng(m.Tang, m.X, m.Y, R_MUI_ONG)) { ChuNd n = new ChuNd(); n.Tang = m.Tang; n.X = m.X; n.Y = m.Y; n.Dn = c.Dn; kq.Add(n); }
                if (kq.Count == so) kq.Add(c);
            }
            return kq;
        }
        List<ChuNd> chuMui; // của DnDau

        void TuVaOngDung()
        {
            chuMui = ChuTheoMui();
            List<double[]> mut = DauMut();
            // tủ tên vô nghĩa: thân nhỏ kèm vòng tròn tầm phủ, ống chạm thân (bình chữa cháy cũng có vòng tầm phủ nhưng không có ống)
            Dictionary<string, int[]> tu = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);
            foreach (KhoiNd b in Khoi)
            {
                if (b.Nhan != "" || !b.TamPhu || b.Co > 3) continue;
                int[] c; if (!tu.TryGetValue(b.Ten, out c)) tu[b.Ten] = c = new int[2];
                c[0]++; if (TrenOng(b.Tang, b.X, b.Y, RTu(b))) c[1]++;
            }
            HashSet<string> giua = new HashSet<string>(StringComparer.OrdinalIgnoreCase); List<string> doan = new List<string>();
            foreach (KhoiNd b in Khoi) if (b.Nhan == "" && b.R > 0.02 && b.R <= R_DUNG_MAX && GiuaOng(mut, b.Tang, b.X, b.Y, 0.02) && !mut.Exists(delegate(double[] m) { return Tai(m, b.Tang, b.X, b.Y, 0.02) && DnDau(mut, m) >= DN_DUNG_MIN; })) giua.Add(b.Ten); // trục đứng đặt giữa ống chính vẽ cắt đoạn thì giữ
            foreach (KhoiNd b in Khoi)
            {
                int[] c;
                if (b.Nhan == "" && b.TamPhu && tu.TryGetValue(b.Ten, out c) && c[1] >= 0.5 * c[0] && c[1] > 0) { b.Nhan = "tu"; lyDo["K:" + b.Ten] = "có vòng tầm phủ, ống chạm " + c[1] + "/" + c[0] + " cái"; }
                // ký hiệu trục đứng: vòng tròn nhỏ tâm ở đầu ống (block tròn to hơn, hoặc nằm giữa ống thẳng, có thể là đầu phun ít bản; vòng tròn rời thì không)
                else if (b.Nhan == "" && b.R > 0.02 && b.R <= R_DUNG_MAX && !TenKhop(b.Ten, qu.KhoiBo) && mut.Exists(delegate(double[] m) { return Tai(m, b.Tang, b.X, b.Y, 0.02); }))
                {
                    if (giua.Contains(b.Ten) || !CoMut(mut, b.Tang, b.X, b.Y, 0.02)) { tronBo.Add(b.Ten); continue; }
                    b.Nhan = "dung"; b.MayDoan = true; doan.Add(Diem(b.Tang, b.X, b.Y)); lyDo["K:" + b.Ten] = "vòng tròn nhỏ, tâm ở đầu ống";
                }
            }
            foreach (TronNd t in Tron) { t.Dung = t.R > 0.02 && t.R <= R_TRON_MAX && CoMut(mut, t.Tang, t.X, t.Y, 0.02); if (t.Dung) doan.Add(Diem(t.Tang, t.X, t.Y)); }
            doan = new List<string>(new HashSet<string>(doan)); // vòng tròn đồng tâm
            if (doan.Count > 0) CanhBao.Add("Ống đứng do máy đoán theo vòng tròn nhỏ ở đầu ống, tại " + KeCho(doan) + ": nguồn nước có thể lấy theo ký hiệu này. Không phải ống đứng thì chọn \"Nhận là\" = bỏ (block), hoặc xoá, đóng băng layer (vòng tròn rời), rồi quét lại.");
        }
        // cuối nhánh nhỏ hơn DN_DUNG_MIN: vòng tròn là van xả, đầu thử, đầu phun, không phải trục đứng
        bool CoMut(List<double[]> mut, int tang, double x, double y, double r)
        {
            return mut.Exists(delegate(double[] m) { int dn; return Tai(m, tang, x, y, r) && ((dn = DnDau(mut, m)) == 0 || dn >= DN_DUNG_MIN); });
        }

        // ===== danh sách cho người dùng =====
        void LapUngVien()
        {
            Dictionary<string, UngVien> ds = new Dictionary<string, UngVien>(StringComparer.OrdinalIgnoreCase); Dictionary<UngVien, double> diem = new Dictionary<UngVien, double>();
            Dictionary<string, int> chuGan = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (ChuNd c in Chu)
            {
                HashSet<string> da = new HashSet<string>();
                foreach (int i in Gan(c.Tang, c.X, c.Y, 0.6)) if (da.Add(Net[i].Kieu)) { int x; chuGan.TryGetValue(Net[i].Kieu, out x); chuGan[Net[i].Kieu] = x + 1; }
            }
            int soNet = 0, soOng = 0, soDau = 0, soTu = 0; Dictionary<string, int> layer = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (NetNd n in Net)
            {
                soNet++; if (n.Ong) soOng++;
                int sl; layer.TryGetValue(n.Layer, out sl); layer[n.Layer] = sl + 1;
                string khoa = "M:" + n.Kieu; UngVien u;
                if (!ds.TryGetValue(khoa, out u))
                {
                    ds[khoa] = u = new UngVien(); u.Khoa = khoa; u.Ten = n.Layer + " · " + (n.Mau >= 1000 ? "màu RGB" : "màu " + n.Mau);
                    string ng = NguoiGan(khoa) ?? NguoiGan("L:" + n.Layer), ld; int cg;
                    u.NguoiDung = ng != null; if (ng != null) u.Nhan = ng;
                    chuGan.TryGetValue(n.Kieu, out cg);
                    bool cd, ngoai; int dn = DnTuLayer(n.Layer, out cd, out ngoai);
                    u.LyDo = lyDo.TryGetValue(khoa, out ld) ? ld : ng != null ? "người dùng nhận" : dn > 0 ? "tên layer có cỡ " + dn : cg > 0 ? cg + " chữ DN nằm sát" : "";
                    diem[u] = (ng != null ? 1e6 : 0) + (dn > 0 ? 50 : 0) + cg * 10 + (neu.Contains(khoa) || NghiCapNuoc(n.Layer) ? 1e3 : LayerLoai(n.Layer) ? -40 : 0);
                }
                u.So++;
                if (n.Ong && !u.DaDung) { u.DaDung = true; u.Nhan = "ong"; diem[u] += 1e5; if (u.LyDo == "") u.LyDo = "có XData ống"; }
            }
            foreach (KhoiNd b in Khoi)
            {
                if (LaDau(b.Nhan)) soDau++; else if (b.Nhan == "tu") soTu++;
                if (b.Ma != null && b.Nhan == "khong") continue; // thiết bị khác của plugin: đã biết chắc
                string khoa = "K:" + b.Ten; UngVien u;
                if (!ds.TryGetValue(khoa, out u))
                {
                    ds[khoa] = u = new UngVien(); u.Khoa = khoa; u.Ten = b.Ten; u.NguoiDung = NguoiGan(khoa) != null;
                    string ld; u.LyDo = lyDo.TryGetValue(khoa, out ld) ? ld : ""; diem[u] = u.NguoiDung ? 1e6 : neu.Contains(khoa) ? 1e3 : b.Co > CO_DAU_MAX || b.Co < 0.05 || TenKhop(b.Ten, qu.KhoiBo) ? -1e4 : 0;
                }
                u.So++; diem[u]++;
                if (b.Nhan != "") { u.Nhan = b.Nhan; if (b.Nhan != "khong" && !u.DaDung) { u.DaDung = true; diem[u] += 1e5; } }
                else if (TrenOng(b.Tang, b.X, b.Y, R_TREN_ONG)) { diem[u] += 10; if (u.LyDo == "") u.LyDo = "có cái nằm trên ống"; }
            }
            foreach (UngVien u in ds.Values) if (u.DaDung || u.NguoiDung || diem[u] > 2) UngVien.Add(u);
            UngVien.Sort(delegate(UngVien a, UngVien b) { int c = diem[b].CompareTo(diem[a]); return c != 0 ? c : string.CompareOrdinal(a.Khoa, b.Khoa); });
            int giu = 0; UngVien.RemoveAll(delegate(UngVien u) { return ++giu > SO_UNG_VIEN && !u.DaDung && !u.NguoiDung; });

            const string CACH = "; mở thẻ Số quét được, chọn \"Nhận là\" rồi quét lại.";
            if (soOng == 0)
            {
                List<string> l = new List<string>(layer.Keys); l.Sort(delegate(string a, string b) { return layer[b] != layer[a] ? layer[b].CompareTo(layer[a]) : string.CompareOrdinal(a, b); });
                bool con = l.Count > 6; if (con) l.RemoveRange(6, l.Count - 6);
                CanhBao.Add(soNet == 0 ? "Không nhận ra ống: trong khung không có nét Line / Polyline nào (kiểm lại khung tầng; ống nằm trong block hoặc Xref thì EXPLODE / BIND)."
                    : "Không nhận ra ống: trong khung có " + soNet + " nét trên các layer " + string.Join(", ", l.ToArray()) + (con ? "…" : "") + CACH);
            }
            if (soDau == 0 && soTu == 0)
            {
                List<string> goi = new List<string>(); foreach (UngVien u in UngVien) if (u.Khoa[0] == 'K' && goi.Count < 5) goi.Add(u.Ten + " (" + u.So + ")");
                CanhBao.Add("Không nhận ra đầu phun, tủ họng: trong khung có " + Khoi.Count + " block" + (goi.Count > 0 ? ", nhiều nhất " + string.Join(", ", goi.ToArray()) : "") + CACH);
            }
        }
    }

    /// Quy ước tên đọc từ mục "quet" của thuy_luc_7336.json.
    public class QuyUocNd
    {
        public readonly HashSet<string> OngCo = Tap("layer_ong_co"), OngBo = Tap("layer_ong_bo"), NetBo = Tap("layer_net_bo");
        public readonly Regex KhoiDau = Mau("khoi_dau_phun"), KhoiTu = Mau("khoi_tu_hong"), KhoiDung = Mau("khoi_ong_dung"),
            KhoiBo = Mau("khoi_khong_phai_dau", "TE", "CON", "REDUCER", "HANGER", "TY TREO", "MUI TEN", "FLANGE", "MANG SONG", "COUPLING");
        // mỗi cụm là từ nguyên (biên là ký tự ngoài [A-Z0-9] hoặc đầu / cuối); cụm "=100" = tên đúng bằng "100"
        static Regex Mau(string khoa, params string[] them)
        {
            List<string> ds = new List<string>(), cum = new List<string>(Bang7336.QuyUocQuet(khoa)); ds.Add("(?!)"); cum.AddRange(them);
            foreach (string c in cum)
                if (!string.IsNullOrEmpty(c)) ds.Add(c[0] == '=' ? "^" + Regex.Escape(c.Substring(1)) + "$" : "(?<![A-Z0-9])" + Regex.Escape(c.ToUpperInvariant()) + "(?![A-Z0-9])");
            return new Regex(string.Join("|", ds.ToArray()));
        }
        static HashSet<string> Tap(string khoa) { return new HashSet<string>(Bang7336.QuyUocQuet(khoa), StringComparer.Ordinal); }
    }
}
