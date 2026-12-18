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
