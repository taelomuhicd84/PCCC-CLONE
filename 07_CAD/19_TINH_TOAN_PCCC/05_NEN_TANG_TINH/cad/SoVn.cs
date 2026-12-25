// Khung tính toán PCCC (19_TINH_TOAN_PCCC) — đọc / viết số kiểu Việt Nam, bỏ dấu, slug. File THUẦN: chỉ System (biên dịch được vào exe thử).
// C# 5: không $"", ?., nameof, out var, thành viên =>.
using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan
{
    public static class SoVn
    {
        static readonly Regex R_NHAP = new Regex(@"-?\d[\d.,\s]*");
        static readonly Regex R_COTE = new Regex(@"[+\-]?\d+(?:[.,]\d+)?");
        // cả ô là một số: nhóm nghìn cách trống / chấm / phẩy (kèm phần lẻ), ",5", "3,5", "3.5", "35", "35."; phần còn lại phải là đơn vị
        static readonly Regex R_O = new Regex(@"^([+\-\u2212]?)(\d{1,3}(?:[ \u00A0\u202F]\d{3})+(?:,\d+)?|\d{1,3}(?:\.\d{3})+(?:,\d+)?|\d{1,3}(?:,\d{3})+\.\d+|\d{1,3}(?:,\d{3}){2,}|\d*[.,]\d+|\d+[.,]?)(?![\d.,])(.*)$");
        static readonly NumberFormatInfo VN = TaoVn();

        static NumberFormatInfo TaoVn()
        {
            NumberFormatInfo f = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
            f.NumberDecimalSeparator = ",";
            f.NumberGroupSeparator = ".";
            f.NegativeSign = "-";
            return f;
        }

        /// Chép nguyên docSoVN (04_BACKEND/shared/src/bao_gia.ts): "1.200"=1200, "3,5"=3,5, "1.234,5"=1234,5, "0.5"=0,5, "12,375"=12,375,
        /// "1 200"=1200, "5,6gpm"=5,6. Một dấu chấm theo sau đúng 3 chữ số (không bắt đầu "0.") là phân cách nghìn; phẩy đơn luôn thập phân. Không có số ⇒ NaN.
        public static double DocSoNhap(string s)
        {
            if (s == null) return double.NaN;
            Match m = R_NHAP.Match(s);
            if (!m.Success) return double.NaN;
            string t = Regex.Replace(m.Value, @"\s", "");
            t = Regex.Replace(t, @"[.,]+$", "");
            int cham = t.Split('.').Length - 1, phay = t.Split(',').Length - 1;
            if (cham > 0 && phay > 0)
            {
                bool thapPhanCham = t.LastIndexOf('.') > t.LastIndexOf(',');
                t = thapPhanCham ? t.Replace(",", "") : t.Replace(".", "");
                t = t.Replace(",", ".");
            }
            else if (cham + phay > 0)
            {
                char d = cham > 0 ? '.' : ',';
                bool nghin = cham + phay > 1 || (cham == 1 && Regex.IsMatch(t, @"\.\d{3}$") && !Regex.IsMatch(t, @"^-?0\."));
                t = nghin ? t.Replace(d.ToString(), "") : t.Replace(d, '.');
            }
            double x;
            if (!double.TryParse(t, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out x)) return double.NaN;
            return (double.IsNaN(x) || double.IsInfinity(x)) ? double.NaN : x;
        }

        /// Ô người dùng gõ: CẢ ô phải là MỘT số (đọc như DocSoNhap), kèm hoặc không kèm đúng đơn vị của ô; ô theo mm nhận cả "DN65". Ô trống ⇒ NaN, loi "".
        /// DocSoNhap lấy số ĐẦU rồi bỏ phần sau ("12V 7Ah" = 12, "500 mA" ở ô theo A = 500, "5x20" = 5, ",5" = 5): chỉ dùng cho chữ trên bản vẽ, trong file.
        public static double DocO(string s, string donVi, out string loi)
        {
            loi = "";
            string t = (s ?? "").Trim(), dv = donVi ?? "";
            if (t.Length == 0) return double.NaN;
            Match m = R_O.Match(dv == "mm" && t.StartsWith("DN", StringComparison.OrdinalIgnoreCase) ? t.Substring(2).TrimStart() : t);
            string so = m.Groups[2].Value, sau = ChuanDv(m.Groups[3].Value);
            double x = m.Success && (sau.Length == 0 || sau == ChuanDv(dv)) ? DocSoNhap((so[0] == '.' || so[0] == ',' ? "0" : "") + so) : double.NaN;
            if (double.IsNaN(x)) loi = "\"" + t + "\" không đọc được, ô này chỉ nhận một số" + (dv.Length == 0 || dv == "—" ? "" : " theo " + dv);
            return m.Groups[1].Value == "-" || m.Groups[1].Value == "\u2212" ? -x : x;
        }

        // đơn vị viết kiểu nào cũng về một dạng: "L/s.m2" = "l/(s·m²)", "µA" = "uA"
        static string ChuanDv(string s)
        {
            return Regex.Replace(s.ToLowerInvariant().Replace('\u00B5', 'u').Replace('\u03BC', 'u').Replace('²', '2').Replace('³', '3'), @"[\s().·*]", "");
        }

        /// Chữ cote trên bản vẽ: "+3.500"=3,5, "-1,20"=-1,2, "±0.000"/"%%p0.000"=0, "BOP:+3.50"=3,5, "EL 12.40"=12,4, "1.200"=1,2.
        /// MỘT dấu . hoặc , luôn là thập phân (cote không có phân cách nghìn). Không có số ⇒ NaN.
        public static double DocSoCote(string s)
        {
            if (s == null) return double.NaN;
            Match m = R_COTE.Match(s);
            if (!m.Success) return double.NaN;
            double x;
            if (!double.TryParse(m.Value.Replace(',', '.'), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out x)) return double.NaN;
            return x;
        }

        /// "1.234,57"; NaN / vô cực ⇒ "—".
        public static string Viet(double x, int soLe)
        {
            if (double.IsNaN(x) || double.IsInfinity(x)) return "—";
            if (soLe < 0) soLe = 0;
            string t = x.ToString("N" + soLe, VN);
            return BoAmKhong(t);
        }

        /// Như Viet rồi bỏ 0 thừa sau dấu phẩy: 3,500 ⇒ "3,5"; 2,000 ⇒ "2".
        public static string VietGon(double x, int soLe)
        {
            string t = Viet(x, soLe);
            if (t == "—" || t.IndexOf(',') < 0) return t;
            t = t.TrimEnd('0').TrimEnd(',');
            return BoAmKhong(t);
        }

        /// "1234.57" (InvariantCulture, không phân cách nghìn) cho JSON / dòng in [TKPCCC_TT]; NaN / vô cực ⇒ "null" (JSON hợp lệ).
        public static string Inv(double x, int soLe)
        {
            if (double.IsNaN(x) || double.IsInfinity(x)) return "null";
            if (soLe < 0) soLe = 0;
            return BoAmKhong(x.ToString("F" + soLe, CultureInfo.InvariantCulture));
        }

        // -0,00 sau làm tròn ⇒ 0,00
        static string BoAmKhong(string t)
        {
            if (t.Length > 1 && t[0] == '-' && t.Trim('-', '0', ',', '.').Length == 0) return t.Substring(1);
            return t;
        }
    }

    public static class ChuVn
    {
        /// "Ống Đứng" ⇒ "Ong Dung" (giữ hoa thường, khác Lenh.BoDau là chữ thường).
        public static string BoDau(string s)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char ch in (s ?? "").Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark) continue;
                sb.Append(ch == 'đ' ? 'd' : ch == 'Đ' ? 'D' : ch);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        // TCVN3 (.VnTime, .VnArial...): mỗi chữ một mã Latin-1. Hai chuỗi cùng thứ tự.
        const string TCVN3_MA = "\u00B5\u00B6\u00B7\u00B8\u00B9\u00A8\u00BB\u00BC\u00BD\u00BE\u00C6\u00A9\u00C7\u00C8\u00C9\u00CA\u00CB\u00AE\u00CC\u00CE\u00CF\u00D0\u00D1\u00AA\u00D2\u00D3\u00D4\u00D5\u00D6\u00D7\u00D8\u00DC\u00DD\u00DE"
            + "\u00DF\u00E1\u00E2\u00E3\u00E4\u00AB\u00E5\u00E6\u00E7\u00E8\u00E9\u00AC\u00EA\u00EB\u00EC\u00ED\u00EE\u00EF\u00F1\u00F2\u00F3\u00F4\u00AD\u00F5\u00F6\u00F7\u00F8\u00F9\u00FA\u00FB\u00FC\u00FD\u00FE\u00A1\u00A2\u00A3\u00A4\u00A5\u00A6\u00A7";
        const string TCVN3_CHU = "àảãáạăằẳẵắặâầẩẫấậđèẻẽéẹêềểễếệìỉĩíị" + "òỏõóọôồổỗốộơờởỡớợùủũúụưừửữứựỳỷỹýỵĂÂÊÔƠƯĐ";
        // VNI: chữ gốc + ký tự dấu đứng sau; hàng i, y nặng, đ, ơ, ư là một ký tự
        static readonly string[] VNI = { "aø à aû ả aõ ã aù á aï ạ aê ă aè ằ aú ẳ aü ẵ aé ắ aë ặ aâ â aà ầ aå ẩ aã ẫ aá ấ aä ậ", "eø è eû ẻ eõ ẽ eù é eï ẹ eâ ê eà ề eå ể eã ễ eá ế eä ệ",
            "oø ò oû ỏ oõ õ où ó oï ọ oâ ô oà ồ oå ổ oã ỗ oá ố oä ộ ôø ờ ôû ở ôõ ỡ ôù ớ ôï ợ", "uø ù uû ủ uõ ũ uù ú uï ụ öø ừ öû ử öõ ữ öù ứ öï ự yø ỳ yû ỷ yõ ỹ yù ý", "ì ì æ ỉ ó ĩ í í ò ị ô ơ ö ư î ỵ ñ đ" };
        static readonly System.Collections.Generic.Dictionary<string, string> BANG_VNI = TaoVni();
        static System.Collections.Generic.Dictionary<string, string> TaoVni()
        {
            System.Collections.Generic.Dictionary<string, string> d = new System.Collections.Generic.Dictionary<string, string>();
            string[] a = string.Join(" ", VNI).Split(' ');
            for (int i = 0; i + 1 < a.Length; i += 2) d[a[i]] = a[i + 1];
            return d;
        }

        // vần không có trong tiếng Việt: đổi mã mà ra vần này thì chữ vốn đã là Unicode ("PHÒNG" ⇒ "PHỀNG", "không" ⇒ "khơng", "VÒI" ⇒ "VỊI")
        static readonly Regex R_SAI_VAN = new Regex("[êềểễếệ](?:[iyoa]|ng(?!h)|c(?!h))|[èẻẽéẹ](?:[iyua]|nh|ch)|[âầẩẫấậ](?:[iao]|nh|ch)|[ìỉĩíị](?:[ioơy]|ng(?!h)|c(?!h))|(?<!ư)[ơờởỡớợ](?:[aoyu]|ng|nh|c)", RegexOptions.IgnoreCase);

        /// Chữ gõ bằng font mã cũ ⇒ Unicode dựng sẵn. tenFont: tên font hoặc tên file font. ".Vn*" = TCVN3 (đuôi H: font chỉ có chữ hoa ⇒ trả chữ hoa), "VNI*" = VNI, font khác giữ nguyên.
        /// Xét từng từ vì một dòng có thể trộn chữ Unicode với mã cũ. Từ chỉ có ký tự chung của hai bảng mã thì theo font; cả dòng không có ký tự nào làm chứng thì thêm từ đó vào moHo.
        public static string VeUnicode(string chu, string tenFont, System.Collections.Generic.List<string> moHo = null)
        {
            string s = (chu ?? "").Normalize(NormalizationForm.FormC), f = Regex.Replace((tenFont ?? "").Trim(), @"\.(ttf|ttc|otf|shx)$", "", RegexOptions.IgnoreCase);
            bool vni = Regex.IsMatch(f, @"^\.?vni", RegexOptions.IgnoreCase), tcvn = !vni && Regex.IsMatch(f, @"^\.?vn|^vh(arial|time|avan)", RegexOptions.IgnoreCase), hoa = tcvn && Regex.IsMatch(f, "^vh|h$", RegexOptions.IgnoreCase);
            if (!vni && !tcvn) return s;
            // dấu nhân, dấu đường kính cạnh chữ số không phải chữ có dấu: cất đi, đổi xong trả lại
            s = Regex.Replace(s, @"(?<=\d\s?)×|×(?=\d)|(?<!\p{L})Ø(?=\s?\d)", delegate(Match m) { return m.Value == "×" ? "\uE000" : "\uE001"; });
            string[] tu = Regex.Split(s, @"(\s+)"), moi = new string[tu.Length];
            bool[] uni = new bool[tu.Length], cu = new bool[tu.Length];
            for (int i = 0; i < tu.Length; i++)
            {
                uni[i] = vni ? LaUniTrongVni(tu[i]) : Regex.IsMatch(tu[i], "[\u0100-\u1EFFÀÁÂÃÍÙÚà]");
                // ký tự không bao giờ có trong chữ Việt Unicode ⇒ chắc chắn là mã cũ
                cu[i] = !uni[i] && Regex.IsMatch(tu[i], vni ? "[\u00C4-\u00C6\u00CB\u00CE\u00CF\u00D1\u00D6\u00D8\u00DB\u00DC\u00E4-\u00E6\u00EB\u00EE\u00EF\u00F1\u00F6\u00F8\u00FB\u00FC]|[AE][ÂÁÀÃ]|[AEUOY][ÙÕ]|[ae][âáàã]|[aeuoy][ùõ]"
                    : "[\u00A1-\u00AF\u00B5-\u00B9\u00BB-\u00BE\u00C6\u00C7\u00CB\u00CE\u00CF\u00D1\u00D6-\u00D8\u00DC\u00DE\u00DF\u00E4-\u00E7\u00EB\u00EE\u00EF\u00F1\u00F6-\u00F8\u00FB\u00FC\u00FE]");
                moi[i] = uni[i] ? tu[i] : vni ? DoiVni(tu[i]) : DoiTcvn3(tu[i]);
            }
            bool coCu = Array.IndexOf(cu, true) >= 0;
            if (!coCu)
                for (int i = 0; i < tu.Length; i++) // từ viết HOA đổi ra lẫn chữ thường (font không có đuôi H), hoặc ra vần sai
                    uni[i] |= moi[i] != tu[i] && (tcvn && !hoa && tu[i].Length > 1 && tu[i] == tu[i].ToUpperInvariant() && moi[i] != moi[i].ToUpperInvariant() || R_SAI_VAN.IsMatch(moi[i]));
            if (coCu || Array.IndexOf(uni, true) < 0)
                for (int i = 0; i < tu.Length; i++)
                {
                    if (uni[i] || moi[i] == tu[i]) continue;
                    // "cÊp": hoa lẫn thường thì chỉ có thể là mã cũ
                    if (!coCu && moHo != null && (tu[i] == tu[i].ToUpperInvariant() || tu[i].Substring(1) == tu[i].Substring(1).ToLowerInvariant())) moHo.Add(tu[i]);
                    tu[i] = moi[i];
                }
            s = string.Concat(tu).Replace('\uE000', '×').Replace('\uE001', 'Ø');
            return hoa ? s.ToUpperInvariant() : s;
        }

        static string DoiTcvn3(string s)
        {
            StringBuilder b = new StringBuilder();
            foreach (char c in s) { int i = TCVN3_MA.IndexOf(c); b.Append(i < 0 ? c : TCVN3_CHU[i]); }
            return b.ToString();
        }

        static string DoiVni(string s)
        {
            StringBuilder b = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                string r; int n = 2;
                if (i + 1 >= s.Length || !BANG_VNI.TryGetValue(s.Substring(i, 2).ToLowerInvariant(), out r)) { n = 1; if (!BANG_VNI.TryGetValue(s.Substring(i, 1).ToLowerInvariant(), out r)) r = null; }
                b.Append(r == null ? s.Substring(i, 1) : char.IsUpper(s[i]) ? r.ToUpperInvariant() : r);
                i += n - 1;
            }
            return b.ToString();
        }

        // từ có chữ ngoài Latin-1, hoặc đổi theo VNI mà còn thừa ký tự dấu ("TÂM": Â không đứng sau A, E, O) ⇒ vốn đã là Unicode
        static bool LaUniTrongVni(string s)
        {
            if (Regex.IsMatch(s, "[\u0100-\u1EFF]")) return true;
            for (int i = 0; i < s.Length; i++)
            {
                if (i + 1 < s.Length && BANG_VNI.ContainsKey(s.Substring(i, 2).ToLowerInvariant())) { i++; continue; }
                if ("àáâãèéêõùúý".IndexOf(char.ToLowerInvariant(s[i])) >= 0) return true;
            }
            return false;
        }

        /// BoDau, chữ thường, ký tự ngoài [a-z0-9] ⇒ "-", gộp "-", bỏ "-" hai đầu: "TL_NHOM" ⇒ "tl-nhom".
        public static string Slug(string s)
        {
            string t = BoDau(s).ToLowerInvariant();
            StringBuilder sb = new StringBuilder();
            foreach (char ch in t)
            {
                bool ok = (ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9');
                if (ok) sb.Append(ch);
                else if (sb.Length > 0 && sb[sb.Length - 1] != '-') sb.Append('-');
            }
            return sb.ToString().TrimEnd('-');
        }
    }
}
