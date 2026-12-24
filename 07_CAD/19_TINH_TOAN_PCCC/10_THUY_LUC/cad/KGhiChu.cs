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
        public const double R_NHAN = 1.0;  // m: nhãn K gán cho đầu GẦN NHẤT cùng tầng, MÉP CHỮ cách tâm đầu trong bán kính này (quy ước plugin)
        // miền K dạng lõi (quy ước plugin, rộng hơn dải đầu phun bán trên thị trường 20 … 480 l/(min·bar^0,5)): chặn nhầm đơn vị — 80 hiểu là gpm = 60,8;
        // 5,6 hiểu là l/(min·bar^0,5) = 0,3; 0,42 hiểu là dạng lõi
        const double K_LOI_MIN = 1, K_LOI_MAX = 30;
        /// chữ của miền trên, cho câu báo
        public static readonly string MIEN = "[" + K_LOI_MIN + "; " + K_LOI_MAX + "] l/(s·MPa^0,5)";
        const double CUNG_K = 0.015;       // một K ghi hai hệ đơn vị, mỗi số đã làm tròn: "K=8.0 (K115)" lệch 0,3 %, "K5.6 (K80)" 0,9 %

        // chữ đã bỏ dấu + viết hoa: "K" / "K-FACTOR" + dấu nối tuỳ ý (-, =, :), hoặc "K ĐẦU PHUN =" (buộc có = hay :), số, đơn vị tuỳ ý (Bang7336.DocK đọc)
        const string MAU_K = @"K(?:(?:\s*[-_]?\s*FACTOR)?\s*[-=:]?|\s*DAU\s*PHUN\s*[=:])\s*(\d+(?:[.,]\d+)?)(?:\s*\(?\s*(GPM|LPM|L(?:IT)?/\(?(?:MIN|PHUT|PH|P|S[^A-Z0-9]*MPA)))?";
        static readonly Regex R_NHAN_K = new Regex("^" + MAU_K + @"(?![0-9A-Z]).{0,20}$", RegexOptions.Singleline); // nhãn: cụm K đầu chữ + đuôi đủ cho nhiệt độ, hướng lắp ("K80 68°C HƯỚNG XUỐNG")
        static readonly Regex R_TRONG = new Regex(@"(?:^|[^A-Z0-9])" + MAU_K + @"(?![0-9A-Z])");
        static readonly Regex R_SPK = new Regex(@"SPRINKLER|(?:^|[^A-Z])SPK(?:$|[^A-Z])|DAU\s*PHUN");

        static string Chuan(string s) { return ChuVn.BoDau(s ?? "").ToUpperInvariant().Trim(); }

        // một cụm K ⇒ K dạng lõi; số NGUYÊN trần < 8 ("K1", "K2": tên phòng / mã khác; K catalogue nhỏ hơn 8 gpm đều có phần lẻ 2,8 · 4,2 · 5,6) ⇒ NaN
        static double Doi(Match m)
        {
            string so = m.Groups[1].Value, dv = m.Groups[2].Value;
            if (dv == "" && so.IndexOfAny(new char[] { '.', ',' }) < 0 && SoVn.DocSoNhap(so) < 8) return double.NaN;
            return TrongMien(Bang7336.DocK(so + dv.ToLowerInvariant(), true));
        }

        /// k dạng lõi trong miền hợp lệ ⇒ k; ngoài miền ⇒ NaN.
        public static double TrongMien(double k) { return k >= K_LOI_MIN && k <= K_LOI_MAX ? k : double.NaN; }

        public static bool LaSoTran(string chu) { return Regex.IsMatch(chu ?? "", @"^[\s\d.,]*$"); }

        /// Nhãn K: chữ BẮT ĐẦU bằng cụm K, đuôi ≤ 20 ký tự, mọi cụm K là một K ("K80", "K=5,6", "k 5.6 gpm", "K80 68°C", "K=8.0 (K115)") ⇒ K dạng lõi; không ⇒ NaN.
        public static double DocNhan(string chu)
        {
            string s = Chuan(chu);
            if (!R_NHAN_K.IsMatch(s)) return double.NaN;
            foreach (Match m in R_TRONG.Matches(s)) if (double.IsNaN(Doi(m))) return double.NaN; // "K80 K1": còn mã khác
            return DocTen(s);
        }

        /// Tên block có cụm K đứng riêng ("SPRINKLER-K80-DOWN", "DAU PHUN K5.6") ⇒ K; không có hoặc nhiều giá trị khác nhau ⇒ NaN.
        public static double DocTen(string ten)
        {
            List<double> ds = CacK(Chuan(ten));
            return ds.Count == 1 ? ds[0] : double.NaN;
        }

        /// Thuộc tính block mang tag K (K, K_FACTOR, HE_SO_K, K_GPM): có cụm K ("Ø15 K80", "1/2\" K80") thì đọc như tên block; không thì số trần đoán đơn vị
        /// theo độ lớn, riêng K_GPM là gpm (< 40: "80" ghi nhầm ở tag này là l/(min·bar^0,5)). Không đọc được hoặc ngoài miền ⇒ NaN (đầu lấy K từ nguồn sau).
        public static double DocThuocTinh(string tag, string chu)
        {
            if (CacK(Chuan(chu)).Count > 0) return DocTen(chu);
            double x = SoVn.DocSoNhap(chu);
            return TrongMien(tag == "K_GPM" && LaSoTran(chu) && x < 40 ? Bang7336.DoiK(x, "gpm") : Bang7336.DocK(chu, true));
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

        // cùng một K (lệch ≤ CUNG_K) thì giữ số nhỏ hơn: áp cần cao hơn, không theo thứ tự chữ
        static void ThemKhac(List<double> ds, double k)
        {
            for (int i = 0; i < ds.Count; i++)
                if (Math.Abs(ds[i] - k) <= CUNG_K * Math.Max(ds[i], k)) { ds[i] = Math.Min(ds[i], k); return; }
            ds.Add(k);
        }

        /// Ô nhập K (thẻ Đầu phun (K), TL_K, TS_K, TS_MB_K, PCCC_TT_GAN): số trần theo đơn vị dvMa đang chọn ("gpm" | "lpm_bar" | "tcvn" | "loi"); kèm đơn vị
        /// thì theo đơn vị; "K80" không đơn vị đọc như nhãn "K80" trên bản vẽ. Không đọc được hoặc ngoài miền ⇒ NaN (LoiNhap nêu lý do).
        public static double DocNhap(string chu, string dvMa)
        {
            return TrongMien(LaSoTran(chu) ? Bang7336.DoiK(SoVn.DocSoNhap(chu), dvMa) : Bang7336.DocK(chu, false));
        }

        /// "" = DocNhap đọc được; không ⇒ câu lỗi (dvChu: nhãn đơn vị đang chọn).
        public static string LoiNhap(string chu, string dvMa, string dvChu)
        {
            if (!double.IsNaN(DocNhap(chu, dvMa))) return "";
            return "K \"" + chu + "\"" + (LaSoTran(chu) ? " " + dvChu : "") + " không đọc được hoặc ngoài miền " + MIEN + ": kiểm đơn vị, hoặc gõ kèm đơn vị, vd 5,6gpm · 80lpm";
        }

        /// Chữ hiện ở ô K: theo đơn vị đang chọn, 4 số lẻ.
        public static string HienK(double k, string dvMa) { return double.IsNaN(k) ? "" : SoVn.VietGon(k / Bang7336.DoiK(1, dvMa), 4); }

        /// Ô K không đổi gì ở đầu d: chữ ô đúng là chữ đang hiện (chỉ đi qua ô; so số thì hụt vì ô chỉ có 4 số lẻ), hoặc gõ ra đúng K của đầu.
        /// Riêng K đoán, gõ lại đúng số bằng chữ khác ("80lpm" khi ô hiện 5,5493) là người dùng xác nhận ⇒ có đổi (nguồn thành sửa tay).
        public static bool GiuK(DauTho d, string chu, double k, string dvMa)
        {
            return chu == HienK(d.K, dvMa) || (!LaDoan(d.NguonK) && Math.Abs(d.K - k) <= 1e-9 * Math.Max(1, k));
        }

        /// K lấy từ chữ trên bản vẽ (nhãn, tên block, ghi chú chung): đoán, chưa phải catalogue.
        public static bool LaDoan(string nguonK) { return nguonK == "chu" || nguonK == "ten_block" || nguonK == "ghi_chu"; }

        public static string TenNguon(string nguonK)
        {
            switch (nguonK ?? "")
            {
                case "xdata": return "K đã gán trong bản vẽ";
                case "thuoc_tinh": return "thuộc tính block";
                case "chu": return "nhãn chữ sát đầu (đoán)";
                case "ten_block": return "tên block (đoán)";
                case "ghi_chu": return "ghi chú chung (đoán)";
                case "nhap": return "nhập tay ở thẻ Đầu phun (K)";
                default: return "K mặc định ở thẻ Tham số";
            }
        }

        // Điểm ghép nhãn – đầu (nhỏ = gần): từ tâm đầu tới mép chữ (không có hình bao ⇒ tới điểm chèn) + 10 % khoảng cách tới điểm chèn, để chữ dài
        // viết bên phải đầu này mà đuôi chạm đầu kế vẫn thuộc đầu này. Mép chữ xa hơn R_NHAN ⇒ ∞.
        static double DiemGhep(DauTho d, ChuTho c)
        {
            double cx = d.X - c.X, cy = d.Y - c.Y, dx = Math.Abs(cx), dy = Math.Abs(cy);
            if (c.Hop != null) { dx = Math.Max(0, Math.Max(c.Hop[0] - d.X, d.X - c.Hop[2])); dy = Math.Max(0, Math.Max(c.Hop[1] - d.Y, d.Y - c.Hop[3])); }
            double kc = Math.Sqrt(dx * dx + dy * dy);
            return kc > R_NHAN + 1e-9 ? double.PositiveInfinity : kc + 0.1 * Math.Sqrt(cx * cx + cy * cy);
        }

        /// Sau quét: gán K cho đầu chưa có K từ chữ (dq.Chu loại "k" / "k_chung"), ghi cảnh báo vào dq.CanhBao. Đầu đã có XData / thuộc tính giữ nguyên;
        /// nhãn sát đầu thắng tên block. Mỗi nhãn chỉ gán cho MỘT đầu (gần nhất, ≤ R_NHAN, cùng tầng); một đầu nhiều nhãn ⇒ nhãn gần nhất.
        /// Nhãn có chữ "sprinkler" / "đầu phun" ("K115 SPRINKLER") vừa là nhãn vừa là ghi chú chung.
        public static void Gan(DuLieuQuet dq)
        {
            if (dq == null || dq.Dau.Count == 0) return;
            double[] dTot = new double[dq.Dau.Count];
            List<double> chung = new List<double>();
            int soLe = 0; // nhãn không có đầu nào trong R_NHAN
            foreach (ChuTho c in dq.Chu)
            {
                if (c.Loai != "k" && c.Loai != "k_chung") continue;
                List<double> gc = DocChung(c.Chu);
                foreach (double k in gc) ThemKhac(chung, k);
                if (c.Loai != "k") continue;
                double kn = DocNhan(c.Chu);
                if (double.IsNaN(kn)) continue;
                int tot = -1; double dt = double.PositiveInfinity;
                for (int i = 0; i < dq.Dau.Count; i++)
                {
                    if (dq.Dau[i].Tang != c.Tang) continue;
                    double kc = DiemGhep(dq.Dau[i], c);
                    if (kc < dt) { dt = kc; tot = i; }
                }
                if (tot < 0) { if (gc.Count == 0) soLe++; continue; }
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
            if (soLe > 0 && soChung + soThieu > 0)
                dq.CanhBao.Add(soLe + " nhãn K trên bản vẽ cách mọi đầu phun hơn " + SoVn.VietGon(R_NHAN, 1) + " m nên không gán, trong khi " + (soChung + soThieu)
                    + " đầu không ghi K: dời nhãn lại sát đầu rồi quét lại, hoặc nhập K ở thẻ Đầu phun (K).");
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
