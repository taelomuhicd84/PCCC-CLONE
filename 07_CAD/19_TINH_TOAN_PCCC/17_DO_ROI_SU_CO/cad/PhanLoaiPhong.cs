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

        // Xét từ trên xuống, trúng dòng đầu tiên thì dừng
        static readonly Luat[] LUAT = {
            new Luat(LoaiPhong.KhoangTrong, "5.1.1 g", "bien ap", "may phat", "ky thuat thang may", "phong may thang", "lanh nan"),
            new Luat(LoaiPhong.KhoangTrong, "5.1.1 h", "truc dieu khien", "dieu khien chong chay", "truc chong chay", "truc chua chay", "truc pccc", "truc chay", "bom chua chay", "bom pccc", "phong bom", "tram bom", "nha bom"),
            new Luat(LoaiPhong.DuongThoatNan, "5.1.1 b", "hanh lang", "loi thoat", "duong thoat", "loi di"),
            new Luat(LoaiPhong.KhoangTrong, "5.1.1 b", "sanh"),
            new Luat(LoaiPhong.KhoangTrong, "5.1.1 e", "gara", "ga ra", "de xe", "do xe", "dau xe", "bai xe", "nha xe"),
            new Luat(LoaiPhong.KhongCan, "", "wc", "ve sinh", "toilet", "gieng", "ky thuat dien nuoc", "hop ky thuat", "hop gen", "thong tang", "ban cong", "lo gia", "thang may"),
            new Luat(LoaiPhong.KhoangTrong, "5.1.1 a", "thang bo", "cau thang", "buong thang", "thang thoat") };

        /// Đặt LoaiMay, Dieu, LyDo, ChuaRo, XaNhat của phòng theo số liệu quét.
        public static void Xet(PhongDr p)
        {
            string t = " " + Regex.Replace(ChuVn.BoDau(p.Ten).ToLowerInvariant(), "[^a-z0-9]+", " ").Trim() + " ";
            p.ChuaRo = false; p.XaNhat = double.NaN;
            foreach (Luat l in LUAT)
            {
                string tu = l.Tu.FirstOrDefault(x => t.Contains(" " + x + " "));
                if (tu == null) continue;
                Dat(p, l.Loai, l.Dieu, "theo tên phòng"); return;
            }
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
