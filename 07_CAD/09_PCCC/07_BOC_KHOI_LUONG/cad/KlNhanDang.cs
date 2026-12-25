// Gợi ý mã vật tư theo tên layer, kiểu nét, tên block, chữ; đọc DN và cỡ ống gió. Luật là dữ liệu: khoá nhan_dang của khoi_luong.json, từ điển tên block
// riêng của máy (BoDuLieu.TuDienBlock). File thuần .NET, thử bằng 04_KIEM_THU/Thu07_NhanDang.cs.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using TKPCCC.TinhToan;

namespace TKPCCC.KhoiLuong
{
    public class NhanDangKl
    {
        class LuatLop { public string Loai, Ma, GhiChu, ViSao; public bool Tam; public Regex Re, Tru; } // Tam: tên chỉ nói hệ, mã là tạm lấy. Tru: tên khớp luật nhưng là thứ khác, ViSao nói là gì
        class TuBlock { public string[] Ma; public string GhiChu; public bool Chac; public int So; public HashSet<string> Chu; }

        readonly BoDuLieu d;
        readonly List<LuatLop> lop = new List<LuatLop>();
        readonly List<KeyValuePair<string, string>> kieuNet = new List<KeyValuePair<string, string>>();
        readonly List<KeyValuePair<string, Regex>> tenTb = new List<KeyValuePair<string, Regex>>(), tenNgan = new List<KeyValuePair<string, Regex>>();
        readonly Dictionary<string, string> chuTrong = new Dictionary<string, string>();
        readonly HashSet<string> tinhTrang = new HashSet<string>();
        readonly Dictionary<string, TuBlock> tuDien = new Dictionary<string, TuBlock>(StringComparer.OrdinalIgnoreCase);
        readonly Dictionary<string, string> nho = new Dictionary<string, string>();   // chữ → mã thô: bản vẽ lặp lại cùng một nhãn hàng nghìn lần
        readonly Regex reDn, reGio, reKhongGio;
        readonly Dictionary<int, int> ngoaiSangDn = new Dictionary<int, int>();
        readonly List<string[]> tienToGio = new List<string[]>();

        public NhanDangKl(BoDuLieu dl)
        {
            d = dl;
            Dictionary<string, object> n = dl.NhanDang;
            foreach (Dictionary<string, object> o in Ds(n, "lop").OfType<Dictionary<string, object>>())
            {
                Dictionary<string, object> t = Tu(Tu(n, "tru"), Chu(o, "tru"));
                lop.Add(new LuatLop { Loai = Chu(o, "loai"), Ma = Chu(o, "ma"), GhiChu = Chu(o, "ghi_chu"), Tam = Chu(o, "tam") == "True", Re = Re(Chu(o, "re")), Tru = t.Count == 0 ? null : Re(Chu(t, "re")), ViSao = Chu(t, "vi_sao") });
            }
            foreach (Dictionary<string, object> o in Ds(n, "kieu_net").OfType<Dictionary<string, object>>())
                kieuNet.Add(new KeyValuePair<string, string>(Tron(Chu(o, "net")), Chu(o, "ma")));
            foreach (string[] c in Ds(n, "ten_thiet_bi").Select(Mang)) tenTb.Add(new KeyValuePair<string, Regex>(c[0], Re(c[1])));
            foreach (string[] c in Ds(n, "ten_ngan").Select(Mang)) tenNgan.Add(new KeyValuePair<string, Regex>(c[0], Re(c[1])));
            // khoá có chú thích "(cạnh ống)" cần biết ký hiệu nằm đâu, khoá "ABC + CO2" xử lý riêng ở Block
            foreach (KeyValuePair<string, object> p in Tu(n, "chu_trong"))
                if (p.Key.IndexOf(' ') < 0) chuTrong[p.Key] = p.Value.ToString().Split(' ')[0];
            foreach (string k in Tu(n, "trang_thai").Keys) tinhTrang.Add(Tron(k));
            reDn = Re(Chu(Tu(n, "chu_dn"), "re"));
            foreach (KeyValuePair<string, object> p in Tu(Tu(n, "chu_dn"), "duong_kinh_ngoai_sang_DN")) ngoaiSangDn[int.Parse(p.Key, CultureInfo.InvariantCulture)] = Convert.ToInt32(p.Value, CultureInfo.InvariantCulture);
            reGio = Re(Chu(Tu(n, "chu_gio"), "re")); reKhongGio = Re(Chu(Tu(n, "chu_gio"), "khong_phai_ong_gio"));
            tienToGio.AddRange(Ds(Tu(n, "chu_gio"), "tien_to").Select(Mang));
            foreach (KeyValuePair<string, object> p in dl.TuDienBlock)
            {
                Dictionary<string, object> o = p.Value as Dictionary<string, object>; object x;
                if (o == null || Chu(o, "ma") == "") continue;
                tuDien[p.Key.Normalize(NormalizationForm.FormC)] = new TuBlock { Ma = Chu(o, "ma").Split('|'), GhiChu = Chu(o, "ghi_chu"), Chac = o.TryGetValue("chac", out x) && x is bool && (bool)x,
                    So = o.TryGetValue("so", out x) ? Convert.ToInt32(x, CultureInfo.InvariantCulture) : 0, Chu = new HashSet<string>(Ds(o, "chu").Select(c => Tron(Convert.ToString(c)))) };
            }
        }

        // ===== chuẩn hoá =====
        static readonly Regex RE_XREF = new Regex(@"^.*(?:\||\$\d+\$)"), RE_TRANG = new Regex(@"[_\s]+");

        /// "X-01$0$$.2.7DN40", "X|$.2.7DN40" ⇒ "$.2.7DN40"
        static string BoTienTo(string ten) { return RE_XREF.Replace((ten ?? "").Normalize(NormalizationForm.FormC), ""); }

        // TCVN3 (font .VnTime): chữ cái của mã A1..FE, "." = mã không dùng
        const string TCVN3 = "AAEOOUDAAEOOUD......AAAAA.AAAA.......AAAAAAE.EEEEEEEEEII...IIIO.OOOOOOOOOOOOOOU.UUUUUUUUUYYYYY";
        // ký tự chỉ TCVN3 mới dùng cạnh chữ cái, hoặc hai ký tự như vậy liền nhau ("đư" của ĐƯỜNG), hoặc "èng" (ỐNG)
        static readonly Regex RE_TCVN3 = new Regex("[\u00A1-\u00AE]{2}|(?i:[a-z])[\u00A1-\u00AE\u00B5-\u00B9\u00BB-\u00BE\u00C6\u00C7\u00F7\u00FE]|[\u00A1-\u00AE\u00B5-\u00B9\u00BB-\u00BE\u00C6\u00C7\u00F7\u00FE](?i:[a-z])|\\b\u00E8ng\\b");
        // số lưu lượng, vận tốc, tổn thất, cao độ, chiều dài ghi kèm cỡ ống: "12000 m3/h", "8 m/s", "i=1Pa/m", "CỐT ĐÁY +2.800", "H+2800", "L=1200"; số có "x" theo sau là cỡ thép hình
        internal static readonly Regex RE_THONG_SO = new Regex(@"\b(?:COT|COTE|COS|CD|CAO DO|TAM|TIM)(?: (?:DAY|TIM|TAM|DINH))?(?: ONG)?\s*[:=]?\s*[+\-]\s*[\d.,]+|[\d.,]*\s*(?:M[3³]\s*/\s*(?:H|S|GIO)|[LM]\s*/\s*S)\b|(?:\bI\s*=\s*)?[\d.,]+\s*PA(?:\s*/\s*M)?\b|\b[HLQV]\s*(?:[=:]\s*[+\-]?|[+\-])\s*(?![\d.,]*\s*[X×*])[\d.,]+"), RE_MAY = new Regex(@"KW\b|\b(QUAT|FAN)\b");

        /// Các cách đọc, chữ hoa không dấu: Unicode, rồi mã VNI, rồi TCVN3 (chỉ khi tên có ký tự riêng của nó). Giống NhanDang.HoaVni nhưng tách rời để "^" và "$" trong luật đúng cho từng cách.
        /// KHỐI (khối nhà, khối lượng) bỏ dấu ra trùng KHÓI, TĂNG ÁP MÁI ra trùng TẦNG ÁP MÁI nên đổi trước.
        static readonly Regex RE_TA_MAI = new Regex(@"TĂNG ÁP(?=[ .\-]*MÁI)");
        internal static string[] DocHai(string s)
        {
            string goc = (s ?? "").Normalize(NormalizationForm.FormC), t = RE_TRANG.Replace(goc.ToUpperInvariant(), " ").Trim().Replace("KHỐI", "KHOOI").Replace("KHOÁI", "KHOOI"); t = RE_TA_MAI.Replace(t, "TĂNG ÁP TRÊN");
            string a = ChuVn.BoDau(t), b = ChuVn.BoDau(TKPCCC.TinhToan.ThuyLuc.NhanDang.RE_VNI.Replace(t, "").Replace('Ñ', 'D').Replace('Ö', 'U'));
            if (RE_TCVN3.IsMatch(goc) && goc.All(c => c <= '\u00FF'))
            {
                char[] g = goc.Replace("kh\u00E8i", "KHOOI").ToCharArray();
                for (int i = 0; i < g.Length; i++) if (g[i] >= '\u00A1' && g[i] <= '\u00FE' && TCVN3[g[i] - '\u00A1'] != '.') g[i] = TCVN3[g[i] - '\u00A1'];
                return new[] { a, b, ChuVn.BoDau(RE_TRANG.Replace(new string(g).ToUpperInvariant(), " ").Trim()) };
            }
            return a == b ? new[] { a } : new[] { a, b };
        }
        static string Tron(string s) { return DocHai(s)[0]; }

        // ===== layer =====
        static readonly Regex RE_LOP_PLUGIN = new Regex("^PCCC_(TT|SD|SODO|MAUSODO|VUNG|ZONE|NHAN|KHU|KYHIEU|TUONG|TRUC|CUA|KT|DAM|BANG|RAI|XEM)", RegexOptions.IgnoreCase);

        /// Loai "bo", "linh_tinh", "thiet_bi": không gợi ý theo tên, nơi gọi vẫn được xét nét bằng cách khác. Loai có mà Ma rỗng: biết là ống / dây / ống gió nhưng chưa rõ cỡ, loại.
        /// Màu không dùng: nét trong hồ sơ thật hay bị gán màu tay.
        public GoiY Lop(string tenLop, int mau, string net)
        {
            string ten = BoTienTo(tenLop), tron = Tron(ten), maNet = "", tenNet = Tron(BoTienTo(net));
            foreach (KeyValuePair<string, string> p in kieuNet) if (p.Key == tenNet) maNet = p.Value;
            bool boMau = ten.StartsWith("$.", StringComparison.Ordinal);   // bộ layer mẫu của người dùng
            GoiY g = null;
            LopMauKl m = d.LopMau.FirstOrDefault(l => Tron(l.Ten) == tron || l.BoTen.Values.Any(t => Tron(t.Split('|')[0]) == tron));
            if (m != null && !m.Ma.StartsWith("he:", StringComparison.Ordinal)) g = Goi(m.Ma, 1, LoaiTuyen(m.Ma), "layer mẫu " + ten);
            else if (m != null && !boMau) return Goi("", 1, "thiet_bi", "layer mẫu cho ký hiệu thiết bị");
            else if (RE_LOP_PLUGIN.IsMatch(ten)) return Goi("", 1, "bo", "layer do plugin vẽ phụ");
            if (g == null) g = LopTheoLuat(ten, boMau);
            if (maNet == "") return g;

            string noiNet = "kiểu nét " + net + " là " + TenMa(maNet);
            if (g.Ma == maNet || g.Loai == "ong" || g.Loai == "ong_gio") return g;
            bool ghiRo = Regex.IsMatch(tenNet, "TIN HIEU|NGUON");
            if (g.Loai == "day" && g.Chac == GoiY.NGUONG && !ghiRo) // "CAP FR": kiểu nét chỉ nói chống cháy, dây gì thì tên layer nói
                return d.Tim(g.Ma + "_FR") != null ? Goi(g.Ma + "_FR", GoiY.NGUONG, "day", g.LyDo + "; kiểu nét " + net + " nên lấy loại chống cháy") : g;
            if (g.Loai == "day" && g.Ma != "" && g.Chac != GoiY.NGUONG) // đúng bằng ngưỡng là mã tạm (LuatLop.Tam): kiểu nét nói rõ hơn
            {
                if (g.Chac >= 1) { g.LyDo += "; " + noiNet + ", nên xem lại"; return g; }
                return Goi(maNet, 0.7, "day", noiNet + ", tên layer lại là " + TenMa(g.Ma));
            }
            // tên kiểu nét chỉ ghi chung "FR" thì có thể là cáp nguồn, cáp điều khiển: chỉ gợi ý
            return Goi(maNet, g.Loai != "thiet_bi" && ghiRo ? 0.9 : 0.7, "day", noiNet);
        }

        GoiY LopTheoLuat(string ten, bool boMau)
        {
            string[] doc = DocHai(ten); string moiCach = string.Join("|", doc), viSao = "";
            foreach (LuatLop l in lop)
                foreach (string s in doc)
                {
                    Match m = l.Re.Match(s);
                    if (!m.Success) continue;
                    if (l.Tru != null && l.Tru.IsMatch(moiCach)) { if (viSao == "") viSao = l.ViSao; break; } // xét trên mọi cách đọc: tên gõ VNI, TCVN3 chỉ lộ chữ loại trừ ở một cách
                    string noi = "tên layer: " + l.GhiChu;
                    if (l.Tam) return Goi(l.Ma, GoiY.NGUONG, l.Loai, l.GhiChu);
                    if (l.Ma == "") return Goi("", boMau ? 1 : 0.9, l.Loai, noi);
                    if (l.Ma.EndsWith("{n}", StringComparison.Ordinal))
                    {
                        // số sau "DN" là DN, sau D / PHI có thể là đường kính ngoài
                        int so = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), dn = Regex.IsMatch(s.Substring(0, m.Groups[1].Index), @"DN[ .\-]?$") ? DnTrucTiep(so) : DnNgoai(so);
                        string ma = l.Ma.Replace("{n}", dn.ToString(CultureInfo.InvariantCulture));
                        return d.Tim(ma) != null ? Goi(ma, boMau ? 1 : 0.9, l.Loai, "tên layer ghi " + m.Value.Trim()) : Goi("", 0.5, l.Loai, "tên layer ghi " + m.Value.Trim() + ", danh mục không có cỡ này");
                    }
                    if (l.Ma.StartsWith("ONG_GIO", StringComparison.Ordinal)) return Goi(HeOngGio(s), 0.6, l.Loai, noi);
                    if (l.Ma.IndexOf('?') >= 0) return Goi("", 0.5, l.Loai, noi);
                    // còn chữ khác sau tên mẫu ("FA-SMOKE DETECTOR - AD") thì có thể là layer ký hiệu
                    return Goi(l.Ma, boMau ? 1 : m.Index + m.Length == s.Length ? 0.85 : 0.7, l.Loai, noi);
                }
            return Goi("", 0, "", viSao);
        }

        static string HeOngGio(string s)
        {
            return Regex.IsMatch(s, @"TANG AP(?![ .\-]*MAI)|TAO AP|\bPAD\b") ? "ONG_GIO_TA" : Regex.IsMatch(s, @"EXH|THAI|HUT|\bS?EAD?\b|\bM-EA\b") ? "ONG_GIO_HK"
                : Regex.IsMatch(s, @"SUPPLY|TUOI|FRESH|GIO CAP|\b(SA|OA|PA|SAD|OAD|FAD)\b") ? "ONG_GIO_BK" : "";
        }

        string LoaiTuyen(string ma)
        {
            VatTuKl v = d.Tim(ma); string nhom = v != null ? v.Nhom : "";
            return nhom == "ong_gio" ? "ong_gio" : nhom.StartsWith("ong_", StringComparison.Ordinal) || ma == "KHI_DAN" ? "ong" : "day";
        }

        // ===== block =====
        static readonly Regex RE_CUM = new Regex(@"\b(CTLD|CHI TIET|CT LAP|LAP DAT|CUA SO|TRUC|MAT BANG|MAT CAT|NGUYEN LY|KY HIEU|GHI CHU|KHUNG TEN)\b");
        static readonly Regex RE_DAU_BAO = new Regex(@"KHOI|NHIET|SMOKE|HEAT|DAU (BAO|DO)|DETECT|BAO CHAY");

        const string DAU_PHUN = "SPR_DAU_?";   // đầu phun chưa rõ hướng: trả nguyên mã này, nơi gọi giải theo chữ trong bản vẽ
        const int HINH_DAN = 1000;             // ký hiệu nhiều nét nhất đo ở hồ sơ thật là 990 đối tượng, mặt bằng dán thành block từ 1.200

        /// chu = chữ nằm trong block, soDoiTuong = số đối tượng trong định nghĩa. Thứ tự: chữ trong ký hiệu và trạng thái > từ điển > luật tên.
        /// Từ điển: "A|B" = một trong hai, "A+B" = ký hiệu gồm cả hai, "-" = không đếm (Loai "bo"; ghi_chu nói vì sao). Cùng tên mà ruột khác hẳn thì thêm khoá "tên|số đối tượng".
        public GoiY Block(string tenBlock, string trangThai, IList<string> chu, int soDoiTuong)
        {
            string ten = BoTienTo(tenBlock), tt = Tron(trangThai);
            if (soDoiTuong == 0) return Goi("", 1, "bo", "block rỗng");
            TuBlock td; if (!tuDien.TryGetValue(ten + "|" + soDoiTuong, out td)) tuDien.TryGetValue(ten, out td);
            List<string> ch = (chu ?? new string[0]).Select(Tron).Where(c => c.Any(char.IsLetter) && !tinhTrang.Contains(c)).Distinct().ToList();

            if (td != null && td.Ma[0] == BoDuLieu.BO_QUA)
            {
                if (Math.Abs(soDoiTuong - td.So) <= 1 && ch.All(td.Chu.Contains)) return Goi("", 1, "bo", "từ điển block: " + (td.GhiChu != "" ? td.GhiChu : "không phải thiết bị PCCC"));
                td = null; // trùng tên nhưng là block khác
            }
            string rieng = "", noi = "", m;
            GoiY theoTen = TenThietBi(ten);
            if (theoTen.Loai == "") theoTen = TuMaTho(KhopTen(tenNgan, DocHai(ten)), ten);
            if (td == null && theoTen.Loai == "" && soDoiTuong > HINH_DAN) return Goi("", 0.9, "bo", "block có " + soDoiTuong + " đối tượng: mặt bằng hoặc hình dán, không phải ký hiệu");
            if (tt != "" && !tinhTrang.Contains(tt))
            {
                GoiY g = TenThietBi(ten + " " + tt);
                if (chuTrong.TryGetValue(tt, out m)) rieng = m;
                else if (g.Ma != "" && g.Ma != theoTen.Ma) rieng = g.Ma;
                else if (td != null && td.Ma.Length > 1) { g = TenThietBi("DAU BAO " + tt); if (td.Ma.Contains(g.Ma)) rieng = g.Ma; }
                noi = "trạng thái " + trangThai;
            }
            bool tuTrangThai = rieng != "", kep = false;
            if (!tuTrangThai)
            {
                List<string> trung = ch.Where(chuTrong.ContainsKey).ToList(), ma = trung.Select(c => chuTrong[c]).Distinct().ToList();
                kep = ma.Contains("BINH_BOT") && ma.Contains("BINH_CO2");
                if (ma.Count == 1 || kep) { rieng = kep ? "BINH_BOT" : ma[0]; noi = "chữ " + string.Join(" + ", trung.ToArray()) + " trong ký hiệu"; }
            }
            if (kep) return BinhDoi(noi, ch.All(chuTrong.ContainsKey) ? 0.9 : 0.7); // còn chữ khác thì có thể là cả bảng ký hiệu gom thành block

            if (td != null)
            {
                string tuDienGhi = "từ điển block: " + string.Join(" / ", td.Ma.Select(TenMa).ToArray());
                if (rieng != "" && td.Ma[0].IndexOf('+') < 0)
                {
                    if (td.Ma.Contains(rieng)) return Goi(rieng, 0.95, "thiet_bi", noi + ", hợp với từ điển block");
                    bool deuDauBao = (rieng == "BC_KHOI" || rieng == "BC_NHIET") && td.Ma.All(x => x == "BC_KHOI" || x == "BC_NHIET");
                    if (!td.Ma[0].StartsWith(rieng + "_", StringComparison.Ordinal)) return Goi(rieng, deuDauBao ? 0.9 : 0.7, "thiet_bi", noi + ", " + tuDienGhi);
                }
                if (td.Ma.Length > 1) return Goi(td.Ma[0], 0.5, "thiet_bi", tuDienGhi + ", không đọc được chữ trong ký hiệu để chọn");
                string[] doi = td.Ma[0].Split('+');
                if (doi[0] != DAU_PHUN && d.Tim(doi[0]) == null) return Goi("", 0.5, "thiet_bi", tuDienGhi + ", danh mục chưa có mã này");
                if (Math.Abs(soDoiTuong - td.So) > 1 && td.Chac && theoTen.Ma == doi[0]) return Goi(doi[0], 0.85, "thiet_bi", tuDienGhi + ", hợp với tên block");
                if (Math.Abs(soDoiTuong - td.So) > 1) return Goi(doi[0], 0.6, "thiet_bi", tuDienGhi + ", nhưng block này có " + soDoiTuong + " đối tượng, từ điển " + td.So);
                string la = ch.FirstOrDefault(c => !td.Chu.Contains(c));
                if (la != null) return Goi(doi[0], 0.6, "thiet_bi", tuDienGhi + ", nhưng trong ký hiệu có chữ lạ " + la);
                GoiY kq = Goi(doi[0], !td.Chac ? 0.6 : doi[0] == DAU_PHUN ? 0.7 : 0.9, "thiet_bi", tuDienGhi);
                if (doi.Length > 1) kq.Kem = doi[1];
                return kq;
            }
            if (rieng != "")
            {
                if (theoTen.Ma == rieng || theoTen.Ma.StartsWith(rieng + "_", StringComparison.Ordinal)) return Goi(theoTen.Ma, 0.95, "thiet_bi", noi + ", hợp với tên block");
                // "SMOKE" có chữ H: block đầu báo khói sửa chữ thành đầu nhiệt
                if ((rieng == "BC_KHOI" || rieng == "BC_NHIET") && (theoTen.Ma == "BC_KHOI" || theoTen.Ma == "BC_NHIET")) return Goi(rieng, 0.9, "thiet_bi", noi);
                if (theoTen.Ma != "" && !tuTrangThai) return Goi(rieng, 0.7, "thiet_bi", noi + ", tên block lại là " + TenMa(theoTen.Ma));
                // chữ S, H, CM… đứng một mình cũng là tên trục, ghi chú: tên block phải nói tới đầu báo, còn không thì chỉ gợi ý
                bool chac = tuTrangThai || rieng == "DEN_EXIT" || rieng == "BC_TT" || rieng == "SPR_VAN_XK" || ((rieng == "BC_KHOI" || rieng == "BC_NHIET") && DocHai(ten).Any(RE_DAU_BAO.IsMatch));
                return Goi(rieng, chac ? 0.9 : 0.7, "thiet_bi", noi);
            }
            if (theoTen.Ma != "" && DocHai(ten).Any(RE_CUM.IsMatch)) { theoTen.Chac = 0.5; theoTen.LyDo += ", nhưng tên là cụm lắp đặt hoặc hình chi tiết"; }
            return theoTen;
        }

        // ===== tên thiết bị =====
        /// Mã thô của luật khớp đầu tiên ("SPR_VAN_OSY_DN?", "FOAM_DAU"): có thể không có trong danh mục. "" = không phải tên thiết bị.
        internal string LuatTen(string chu)
        {
            string ma; chu = chu ?? "";
            if (nho.TryGetValue(chu, out ma)) return ma;
            nho[chu] = ma = KhopTen(tenTb, DocHai(chu));
            return ma;
        }
        /// Mã thô còn thiếu cỡ, loại của block ("SPR_VAN_OSY_DN?", "NUOC_BOM_?", "QUAT_?"); "" = không phải.
        internal string ThoCuaBlock(string tenBlock, int soDoiTuong)
        {
            string ten = BoTienTo(tenBlock), ma; TuBlock td;
            if (!tuDien.TryGetValue(ten + "|" + soDoiTuong, out td)) tuDien.TryGetValue(ten, out td);
            ma = td != null && td.Ma.Length == 1 ? td.Ma[0] : LuatTen(ten);
            if (ma == "") ma = KhopTen(tenNgan, DocHai(ten));
            return ma != DAU_PHUN && ma.EndsWith("?", StringComparison.Ordinal) ? ma : "";
        }

        static readonly string[][] LOAI_CANH = {
            new[] { "NUOC_BOM_?", "NUOC_BOM_BU", @"\bJP\b|JOCKEY|\bBU AP\b|\bBOM BU\b" }, new[] { "NUOC_BOM_?", "NUOC_BOM_DIESEL", @"\bDP\b|DIE[SZ]EL|\b(BOM|DONG CO)\b.*\bDAU\b" }, new[] { "NUOC_BOM_?", "NUOC_BOM_DIEN", @"\bEP\b|\b(BOM|DONG CO)\b.*\bDIEN\b|ELECTRIC" },
            new[] { "QUAT_?", "QUAT_TANG_AP", @"\b(PAF|SPF)\b|TANG AP(?![ .\-]*MAI)|TAO AP" }, new[] { "QUAT_?", "QUAT_HUT_KHOI", @"\b(SEF|CEF)\b|HUT KHOI|SMOKE" }, new[] { "QUAT_?", "QUAT_BU_KHI", @"\b(FAF|OAF)\b|(CAP|BU) (KHI|GIO)" } };
        const double CHU_CANH = 2; // m, quy ước máy: chữ cách mép ký hiệu tới đây là ghi cho ký hiệu đó
        /// Loại bơm, quạt theo chữ gần ký hiệu nhất: "EP-01" ⇒ NUOC_BOM_DIEN, "SEF" ⇒ QUAT_HUT_KHOI. "" = không thấy chữ nào nói loại, hoặc chữ gần nhất nói hai loại.
        public string LoaiTheoChu(string tho, DiemKl k, List<ChuKl> chu)
        {
            List<string[]> luat = LOAI_CANH.Where(l => l[0] == tho).ToList(); string kq = ""; double gan = CHU_CANH;
            foreach (ChuKl c in chu.Where(c => c.Chu.Length <= 60))
            {
                double x = Math.Max(0, Math.Abs(c.X - k.X) - (c.W + k.W) / 2), y = Math.Max(0, Math.Abs(c.Y - k.Y) - (c.H + k.H) / 2), l = Math.Sqrt(x * x + y * y);
                if (l >= gan) continue;
                List<string> ma = luat.Where(a => DocHai(c.Chu).Any(s => Regex.IsMatch(s, a[2]))).Select(a => a[1]).ToList();
                if (ma.Count > 0) { gan = l; kq = ma.Count == 1 ? ma[0] : ""; }
            }
            return kq;
        }
        static string KhopTen(List<KeyValuePair<string, Regex>> luat, string[] doc) { return luat.Where(p => doc.Any(p.Value.IsMatch)).Select(p => p.Key).FirstOrDefault() ?? ""; }

        /// Tên thiết bị viết bằng chữ (bảng ký hiệu, tên block, nhãn) ⇒ mã. Loai = "thiet_bi" mà Ma rỗng: nhận ra thiết bị nhưng thiếu cỡ, loại, hoặc danh mục chưa có mã.
        public GoiY TenThietBi(string chu) { return TuMaTho(LuatTen(chu), chu); }

        GoiY TuMaTho(string tho, string chu)
        {
            string ma = tho;
            if (tho == "") return Goi("", 0, "", "");
            if (tho == BoDuLieu.BO_QUA) return Goi("", 0.9, "bo", "tên \"" + chu + "\": ký hiệu ngắt ống, mũi tên luồng gió hoặc thiết bị ngoài PCCC (quạt WC, bếp)");
            if (tho == "BINH_BOT+BINH_CO2") return BinhDoi("tên \"" + chu + "\"", 0.7);
            if (tho == DAU_PHUN) return Goi(tho, 0.7, "thiet_bi", "chữ \"" + chu + "\": " + TenMa(tho));
            if (tho.EndsWith("_DN?", StringComparison.Ordinal)) ma = tho.Replace("?", Dn(chu).ToString(CultureInfo.InvariantCulture));
            else if (tho.EndsWith("?", StringComparison.Ordinal))
            {
                // "BC_LOA_?" + "LOA ÂM TRẦN" ⇒ BC_LOA_TRAN: đuôi của mã có mặt trong chữ
                string dau = tho.TrimEnd('?'); string[] doc = DocHai(chu);
                ma = d.VatTu.Keys.FirstOrDefault(k => k.StartsWith(dau, StringComparison.Ordinal) && doc.Any(s => Regex.IsMatch(s, @"\b" + k.Substring(dau.Length).Replace('_', ' ') + @"\b"))) ?? "";
            }
            if (d.Tim(ma) != null) return Goi(ma, 0.85, "thiet_bi", "chữ \"" + chu + "\"");
            return Goi("", 0.5, "thiet_bi", tho.IndexOf('?') >= 0 ? "chữ \"" + chu + "\": chưa rõ cỡ hoặc loại (" + tho + ")" : "chữ \"" + chu + "\": danh mục chưa có mã " + tho);
        }

        // ===== cỡ =====
        /// "DN 125" ⇒ 125, "STKD114", "Þ114" ⇒ 100 (đường kính ngoài); 0 = không phải cỡ ống (thép Þ16, lỗ D20).
        public int Dn(string chu)
        {
            foreach (string s in DocHai(chu))
            {
                Match m = reDn.Match(s);
                if (!m.Success) continue;
                int so = int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture), dn = m.Groups[1].Success ? DnTrucTiep(so) : DnNgoai(so);
                if (dn > 0) return dn;
            }
            return 0;
        }
        static int DnTrucTiep(int so) { return Array.IndexOf(TKPCCC.TinhToan.ThuyLuc.NhanDang.DN_HOP_LE, so) < 0 ? 0 : so == 70 ? 65 : so; }
        // D / Ø không có trong bảng đường kính ngoài: từ 50 trở lên vẫn hay viết thay cho DN ("ỐNG D100"), nhỏ hơn thì là thép, lỗ khoan
        int DnNgoai(int so) { int dn; return ngoaiSangDn.TryGetValue(so, out dn) ? dn : so >= 50 ? DnTrucTiep(so) : 0; }

        /// Cỡ rộng x cao (mm) của ống gió, miệng gió, van gió; ei = "EI30" hoặc "". Cột, kèo, cửa, tấm thép ⇒ false. Muốn biết ống hay miệng: HeGio.
        public bool CoGio(string chu, out int rong, out int cao, out string ei)
        {
            rong = cao = 0; ei = "";
            string[] doc = DocHai(chu);
            Match m = reGio.Match(doc[0]);
            if (!m.Success || doc.Any(s => reKhongGio.IsMatch(RE_MAY.IsMatch(s) ? s : RE_THONG_SO.Replace(s, " ")))) return false; // nhãn quạt ghi cỡ kèm lưu lượng thì không phải ống
            rong = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture); cao = int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
            Match e = Regex.Match(doc[0], @"\bEI[ \-]?(\d{2,3})\b");
            if (e.Success) ei = "EI" + e.Groups[1].Value;
            return true;
        }

        /// Tiền tố trước cỡ: "SEAD 700x200" ⇒ hệ "hut_khoi", loai "ong"; "PAG 1200x600" ⇒ "tang_ap", "mieng". Hệ: hut_khoi, thai, tang_ap, cap_bu, "". Không có tiền tố ⇒ loai "ong".
        public string HeGio(string chu, out string loai)
        {
            string s = Tron(chu);
            foreach (string[] t in tienToGio) if (Regex.IsMatch(s, @"\b" + t[0] + @"\b")) { loai = t[2]; return t[1]; }
            loai = "ong";
            return "";
        }

        // ===== phụ =====
        string TenMa(string ma) { VatTuKl v = d.Tim(ma); return v != null ? v.Ten : ma == DAU_PHUN ? "Đầu phun sprinkler, chưa rõ hướng" : ma.IndexOf('+') > 0 ? string.Join(" + ", ma.Split('+').Select(TenMa).ToArray()) : ma; }
        static GoiY Goi(string ma, double chac, string loai, string lyDo) { return new GoiY { Ma = ma, Chac = chac, Loai = loai, LyDo = lyDo }; }
        static GoiY BinhDoi(string noi, double chac) { GoiY g = Goi("BINH_BOT", chac, "thiet_bi", noi + ": một ký hiệu gồm 1 bình bột và 1 bình CO2, nhận thì đếm cả BINH_CO2"); g.Kem = "BINH_CO2"; return g; }
        static Regex Re(string s) { return new Regex(s, RegexOptions.CultureInvariant); }
        static Dictionary<string, object> Tu(Dictionary<string, object> o, string k) { object x; return o.TryGetValue(k, out x) && x is Dictionary<string, object> ? (Dictionary<string, object>)x : new Dictionary<string, object>(); }
        static IEnumerable<object> Ds(Dictionary<string, object> o, string k) { object x; return o.TryGetValue(k, out x) && x is IEnumerable && !(x is string) ? ((IEnumerable)x).Cast<object>() : Enumerable.Empty<object>(); }
        static string[] Mang(object o) { return ((IEnumerable)o).Cast<object>().Select(x => Convert.ToString(x, CultureInfo.InvariantCulture)).ToArray(); }
        static string Chu(Dictionary<string, object> o, string k) { object x; return o.TryGetValue(k, out x) && x != null ? x.ToString() : ""; }
    }
}
