// Phép tính 17 — phòng nào phải có đèn sự cố, theo loại nào: tên phòng + khoảng cách tới lối ra ⇒ loại, điều của TCVN 13456, lý do. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.DoRoi
{
    public enum LoaiPhong { KhongCan, DuongThoatNan, KhoangTrong, PhuongTien }

    public static class PhanLoaiPhong
    {
        /// Tên hiện ở ô chọn, theo thứ tự của LoaiPhong.
        public static readonly string[] TEN = { "Không cần", "Đường thoát nạn", "Khoảng trống", "Chỗ đặt phương tiện PCCC" };

        class Luat { public LoaiPhong Loai; public string Dieu; public string[] Tu; public Luat(LoaiPhong l, string d, params string[] t) { Loai = l; Dieu = d; Tu = t; } }

        // Xét từ trên xuống, trúng dòng đầu tiên thì dừng. Mẫu là biểu thức chính quy trên chữ thường không dấu, khớp trọn từ
        static readonly Luat[] LUAT = {
            new Luat(LoaiPhong.KhoangTrong, "5.1.1 g", "bien ap", "bien the", "[tm]ba", "tram dien", "may phat(?! thanh)", "(ky thuat|kt|(?<!thang )may) thang( may)?", "lanh nan"),
            new Luat(LoaiPhong.KhoangTrong, "5.1.1 h", "(truc|dieu khien|dk|trung tam|tt|chi huy|kiem soat|p|phong) ([a-z0-9]+ )*(pccc|chong chay|chua chay|bao chay)", "truc dieu khien", "dieu khien trung tam", "truc chay", "fcc", "bom"),
            new Luat(LoaiPhong.DuongThoatNan, "5.1.1 b", "hanh lang", "h lang", "hl ?[0-9]*", "duong thoat", "loi (thoat|di|ra|vao)"),
            new Luat(LoaiPhong.KhoangTrong, "5.1.1 b", "sanh", "(khoang|buong|phong|p|khong gian) dem", "(?<=^ )dem(?= $)", "tien phong"),
            new Luat(LoaiPhong.KhoangTrong, "5.1.1 e", "garage", "gara", "ga ra", "(de|do|dau|bai|nha|ham|gui|giu|khu) (xe|o to|oto)"),
            new Luat(LoaiPhong.KhoangTrong, DOC, "(ram|duong|loi) doc", "ramp", "doc (xe|ham|xuong|len)", "(?<=^ )doc(?= $)"),
            new Luat(LoaiPhong.KhoangTrong, "5.1.1 a", "(?<!(gieng|ho) )thang(?! (may|cuon|hang|nang|tai) )", "t bo", "ct ?[0-9]+"),
            new Luat(LoaiPhong.KhongCan, "", "wc", "ve sinh", "toilet", "gieng", "ky thuat dien nuoc", "hop ky thuat", "hop gen", "thong tang", "ban cong", "lo gia", "thang may") };
        public const string CHUA_RO = "Chưa rõ"; // chữ ở cột Loại khi phòng còn chờ người dùng chọn
        const string DOC = "5.1.1 c"; // đường dốc: không biết có nằm trên đường thoát nạn không, nên chỉ cảnh báo

        static Luat Khop(string s)
        {
            s = Regex.Replace(s.Normalize(), "trục", "ống", RegexOptions.IgnoreCase); // bỏ dấu thì "trục" kỹ thuật lẫn với "trực" ban
            string t = " " + Regex.Replace(ChuVn.BoDau(s).ToLowerInvariant(), "[^a-z0-9]+", " ").Trim() + " ";
            t = Regex.Replace(t, " (gam|duoi) (cau |buong )?thang ", " "); // kho, WC dưới gầm thang không phải buồng thang
            return LUAT.FirstOrDefault(l => l.Tu.Any(x => Regex.IsMatch(t, " (" + x + ") ")));
        }

        /// Đặt LoaiMay, Dieu, LyDo, ChuaRo, XaNhat của phòng theo số liệu quét.
        public static void Xet(PhongDr p)
        {
            p.ChuaRo = p.LyDoGhep = false; p.XaNhat = double.NaN;
            // Phòng không tên thì nền chung lấy lý do bỏ làm tên. Lý do ghép ("thang máy, buồng thang") chưa nói chắc là chỗ nào: tên phòng nói rõ thì theo tên, không thì chỉ cảnh báo
            bool ghep = p.LyDoBo.Contains(",");
            Luat ten = string.Equals(p.Ten, p.LyDoBo, StringComparison.OrdinalIgnoreCase) ? null : Khop(p.Ten), bo = Khop(p.LyDoBo);
            if (bo != null && bo.Loai != LoaiPhong.KhongCan && (ten == null || ten.Loai == LoaiPhong.KhongCan && !ghep)) { Dat(p, bo.Loai, bo.Dieu, "bộ nhận vùng ghi: " + p.LyDoBo); p.LyDoGhep = ghep; p.ChuaRo = ghep || ten != null || bo.Dieu == DOC; return; }
            if (ten != null) { Dat(p, ten.Loai, ten.Dieu, "theo tên phòng"); p.ChuaRo = ten.Dieu == DOC; return; }
            if (p.HanhLang) { Dat(p, LoaiPhong.DuongThoatNan, "5.1.1 b", "hình dạng hành lang"); return; }
            if (p.LyDoBo.Length > 0) { Dat(p, LoaiPhong.KhongCan, "", p.LyDoBo); return; }
            double ng = HangSo.So(PhienDoRoi.DU_LIEU, "xa_loi_ra"); string m = SoVn.VietGon(ng, 2) + " m";
            if (p.CuaRa.Count > 0)
            {
                p.XaNhat = XaLoiRa(p); bool xa = p.XaNhat > ng + 1e-9;
                Dat(p, xa ? LoaiPhong.KhoangTrong : LoaiPhong.KhongCan, "5.1.1 f", "điểm xa nhất cách lối ra " + SoVn.VietGon(p.XaNhat, 2) + " m (theo lối đi ngắn nhất), " + (xa ? "lớn hơn " : "không quá ") + m);
                return;
            }
            double cheo = p.Bien.Count < 3 ? double.MaxValue : p.Bien.Max(a => p.Bien.Max(b => TinhDoRoi.Cach(a, b))); // hai điểm xa nhau nhất của phòng
            if (cheo <= ng) cheo = TinhDoRoi.Len(p.Bien.Max(a => p.Bien.Max(TimDuong.QuangDuong(p.Bien, p.Lo, new List<double[]> { a }))), 2);
            if (cheo <= ng + 1e-9) { Dat(p, LoaiPhong.KhongCan, "5.1.1 f", "hai điểm xa nhất trong phòng cách nhau " + SoVn.VietGon(cheo, 2) + " m, không quá " + m); return; }
            Dat(p, LoaiPhong.KhoangTrong, "5.1.1 f", "không đọc được lối ra của phòng, đang coi là phải có đèn"); p.ChuaRo = true;
        }

        /// Đường thoát nạn không nằm ngang (thang bộ, đường dốc): Bảng 1 của 5.1.5 áp cho mọi góc chiếu.
        public static bool Doc(PhongDr p) { return p.Dieu == "5.1.1 a" || p.Dieu == DOC || Regex.IsMatch(ChuVn.BoDau(p.Ten).ToLowerInvariant(), @"\b(duong|ram|loi) doc\b|\bdoc xe\b"); }

        static void Dat(PhongDr p, LoaiPhong l, string dieu, string lyDo)
        {
            if (l == LoaiPhong.KhongCan && p.PhuongTien.Count > 0) { l = LoaiPhong.PhuongTien; dieu = "5.1.1 h, 5.1.6"; lyDo = "có phương tiện PCCC trong phòng"; }
            p.LoaiMay = l; p.Dieu = dieu; p.LyDo = lyDo;
        }

        /// Lối đi ngắn nhất trong phòng từ điểm xa nhất của phòng tới lối ra gần nhất (m, làm tròn lên). 5.1.1 f không nói đo thẳng hay đo theo lối đi: lấy số lớn hơn.
        static double XaLoiRa(PhongDr p)
        {
            Func<double[], double> toi = TimDuong.QuangDuong(p.Bien, p.Lo, p.CuaRa); double xa = 0;
            foreach (double[] d in p.Luoi) xa = Math.Max(xa, toi(d));
            for (int i = 0, j = p.Bien.Count - 1; i < p.Bien.Count; j = i++) // chỗ xa nhất thường nằm trên ranh, lưới không tới
            {
                int n = Math.Max(1, (int)Math.Ceiling(TinhDoRoi.Cach(p.Bien[i], p.Bien[j]) / 0.25));
                for (int k = 0; k < n; k++) xa = Math.Max(xa, toi(new double[] { p.Bien[j][0] + (p.Bien[i][0] - p.Bien[j][0]) * k / n, p.Bien[j][1] + (p.Bien[i][1] - p.Bien[j][1]) * k / n }));
            }
            return TinhDoRoi.Len(xa, 2);
        }
    }
}
