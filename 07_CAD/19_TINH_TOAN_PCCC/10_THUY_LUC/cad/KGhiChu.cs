// K đầu phun đọc từ CHỮ trên bản vẽ (KE_HOACH_THUY_LUC 9.3 #9, người dùng chốt 18/12: "K lấy theo block (thuộc tính) HOẶC ghi chú; không có thì
// mặc định K 5,6 + cảnh báo"). Mã THUẦN (thử ngoài CAD). Thứ tự nguồn K của một đầu: XData "k" > thuộc tính block > NHÃN chữ sát đầu ("K80",
// "K=5,6", "K 5.6 gpm") > TÊN BLOCK ("SPRINKLER-K80") > GHI CHÚ CHUNG có chữ sprinkler / đầu phun (một giá trị duy nhất) > TL_K (cảnh báo K11).
// Sửa tay ở thẻ Đầu phun (K) thắng tất cả (PhienThuyLuc.SuaK). Số trần đoán đơn vị như Bang7336.DocK(.., true): < 2 TCVN B.2.2, 2…< 30 gpm, ≥ 30 l/(min·bar^0,5).
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TKPCCC.TinhToan;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public static class KGhiChu
    {
        public const double R_NHAN = 1.0;  // m: nhãn K gán cho đầu GẦN NHẤT cùng tầng trong bán kính này (quy ước plugin)
        const double K_LOI_MAX = 100;      // miền K dạng lõi như TL_K (ThamSoTl K_MAX)

        // chữ đã bỏ dấu + viết hoa: "K", dấu nối tuỳ ý (-, =, :), số, đơn vị tuỳ ý
        const string MAU_K = @"K\s*[-=:]?\s*(\d+(?:[.,]\d+)?)\s*(GPM|LPM|L/MIN|L/PH)?";
        static readonly Regex R_NHAN_K = new Regex("^" + MAU_K + @"(?![0-9A-Z]).{0,15}$", RegexOptions.Singleline); // nhãn: cụm K đầu chữ + đuôi ngắn ("K80 68°C")
        static readonly Regex R_TRONG = new Regex(@"(?:^|[^A-Z0-9])" + MAU_K + @"(?![0-9A-Z])");
        static readonly Regex R_SPK = new Regex(@"SPRINKLER|(?:^|[^A-Z])SPK(?:$|[^A-Z])|DAU\s*PHUN");

        static string Chuan(string s) { return ChuVn.BoDau(s ?? "").ToUpperInvariant().Trim(); }

        // một cụm K ⇒ K dạng lõi; số NGUYÊN trần < 8 ("K1", "K2": tên phòng / mã khác; K catalogue nhỏ hơn 8 gpm đều có phần lẻ 2,8 · 4,2 · 5,6) ⇒ NaN
        static double Doi(Match m)
        {
            string so = m.Groups[1].Value, dv = m.Groups[2].Value;
            if (dv == "" && so.IndexOfAny(new char[] { '.', ',' }) < 0 && SoVn.DocSoNhap(so) < 8) return double.NaN;
            double k = Bang7336.DocK(so + dv.ToLowerInvariant(), true);
            return k > 0 && k <= K_LOI_MAX ? k : double.NaN;
        }

        /// Nhãn K: chữ BẮT ĐẦU bằng cụm K, đuôi ≤ 15 ký tự, chỉ một cụm K ("K80", "K=5,6", "k 5.6 gpm", "K80 68°C") ⇒ K dạng lõi; không ⇒ NaN.
        public static double DocNhan(string chu)
        {
            string s = Chuan(chu);
            Match m = R_NHAN_K.Match(s);
            return m.Success && R_TRONG.Matches(s).Count == 1 ? Doi(m) : double.NaN;
        }

        /// Tên block có cụm K đứng riêng ("SPRINKLER-K80-DOWN", "DAU PHUN K5.6") ⇒ K; không có hoặc nhiều giá trị khác nhau ⇒ NaN.
        public static double DocTen(string ten)
        {
            List<double> ds = CacK(Chuan(ten));
            return ds.Count == 1 ? ds[0] : double.NaN;
        }

        /// Ghi chú chung: chữ có "sprinkler" / "SPK" / "đầu phun" và ít nhất một cụm K ⇒ mọi K khác nhau trong chữ; không phải ⇒ rỗng.
        public static List<double> DocChung(string chu)
        {
            string s = Chuan(chu);
            return R_SPK.IsMatch(s) ? CacK(s) : new List<double>();
        }

        static List<double> CacK(string s)
        {
            List<double> ds = new List<double>();
            foreach (Match m in R_TRONG.Matches(s))
            {
                double k = Doi(m);
                if (!double.IsNaN(k)) ThemKhac(ds, k);
            }
            return ds;
        }

        static void ThemKhac(List<double> ds, double k)
        {
            foreach (double x in ds) if (Math.Abs(x - k) <= 1e-9 * Math.Max(1, k)) return;
            ds.Add(k);
        }

        /// Ô sửa K (thẻ Đầu phun (K)): có đơn vị (gpm / lpm / l/min / tcvn) thì theo đơn vị; số trần theo đơn vị dvMa của TL_K_DV
        /// ("gpm" | "lpm_bar" | "tcvn" | "loi"). Ngoài (0; 100] dạng lõi hoặc không đọc được ⇒ NaN.
        public static double DocNhap(string chu, string dvMa)
        {
            string s = (chu ?? "").Trim().ToLowerInvariant();
            if (s.StartsWith("k")) s = s.Substring(1).TrimStart(' ', '=', ':', '-');
            double k = Regex.IsMatch(s, "[a-z]") ? Bang7336.DocK(s, false) : Bang7336.DoiK(SoVn.DocSoNhap(s), dvMa);
            return k > 0 && k <= K_LOI_MAX ? k : double.NaN;
        }

        /// Sau quét: gán K cho đầu chưa có K từ chữ (dq.Chu loại "k" / "k_chung"), ghi cảnh báo vào dq.CanhBao. Đầu đã có XData / thuộc tính giữ nguyên;
        /// nhãn sát đầu thắng tên block. Mỗi nhãn chỉ gán cho MỘT đầu (gần nhất, ≤ R_NHAN, cùng tầng); một đầu nhiều nhãn ⇒ nhãn gần nhất.
        public static void Gan(DuLieuQuet dq)
        {
            if (dq == null || dq.Dau.Count == 0) return;
            double[] dTot = new double[dq.Dau.Count];
            for (int i = 0; i < dTot.Length; i++) dTot[i] = double.MaxValue;
            List<double> chung = new List<double>();
            foreach (ChuTho c in dq.Chu)
            {
                if (c.Loai == "k_chung") { foreach (double k in DocChung(c.Chu)) ThemKhac(chung, k); continue; }
                if (c.Loai != "k") continue;
                double kn = DocNhan(c.Chu);
                if (double.IsNaN(kn)) continue;
                int tot = -1; double dt = R_NHAN + 1e-9;
                for (int i = 0; i < dq.Dau.Count; i++)
                {
                    DauTho d = dq.Dau[i];
                    if (d.Tang != c.Tang) continue;
                    double kc = Math.Sqrt((d.X - c.X) * (d.X - c.X) + (d.Y - c.Y) * (d.Y - c.Y));
                    if (kc < dt) { dt = kc; tot = i; }
                }
                if (tot < 0) continue;
                DauTho dc = dq.Dau[tot];
                if (dc.NguonK != "" && dc.NguonK != "ten_block" && dc.NguonK != "chu") continue;
                if (dc.NguonK == "chu" && dt >= dTot[tot]) continue;
                dc.K = kn; dc.NguonK = "chu"; dTot[tot] = dt;
            }
            int soChu = 0, soChung = 0, soThieu = 0;
            foreach (DauTho d in dq.Dau)
            {
                if (d.NguonK == "chu") soChu++;
                if (d.NguonK != "") continue;
                if (chung.Count == 1) { d.K = chung[0]; d.NguonK = "ghi_chu"; soChung++; }
                else soThieu++;
            }
            if (soChu > 0) dq.CanhBao.Add(soChu + " đầu phun lấy K từ nhãn chữ sát đầu (≤ " + SoVn.VietGon(R_NHAN, 1) + " m): kiểm ở thẻ Đầu phun (K).");
            if (soChung > 0) dq.CanhBao.Add(soChung + " đầu phun không ghi K lấy K = " + SoVn.VietGon(chung[0], 4)
                + " l/(s·MPa^0,5) theo ghi chú chung trên bản vẽ: kiểm ở thẻ Đầu phun (K).");
            if (chung.Count > 1 && soThieu > 0)
            {
                List<string> g = new List<string>();
                foreach (double k in chung) g.Add(SoVn.VietGon(k, 4));
                dq.CanhBao.Add("Ghi chú chung ghi nhiều K khác nhau (" + string.Join("; ", g.ToArray()) + " l/(s·MPa^0,5)): " + soThieu
                    + " đầu không ghi K lấy TL_K — gán K theo nhóm block ở thẻ Đầu phun (K).");
            }
        }
    }
}
