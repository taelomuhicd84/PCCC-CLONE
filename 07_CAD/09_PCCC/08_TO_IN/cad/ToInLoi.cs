// Lõi thuần của thao tác "to_in" (ToIn.cs): xếp hệ, tên tầng, mẫu số tỉ lệ, ngắt chữ vừa ô, số tờ, chỗ trống cho bảng, gom hình của một tầng. Không đụng AutoCAD.
// Nguồn số đo, thứ tự tờ: 07_CAD/01_TRI_THUC_VE/ve/to-in.md. Mọi trị số ở đây là cách trình bày đo trên bản mẫu, không phải quy chuẩn.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TKPCCC.TinhToan;

namespace TKPCCC.ToIn
{
    /// Một hệ của hồ sơ: mã cũng là đầu số tờ (BC-01). Ten: ô HẠNG MỤC, bìa hệ. Mb: phần sau chữ MẶT BẰNG.
    public class HeTo { public string Ma, Ten, Mb; }

    public static class LoiTo
    {
        /// Nét để lại trên bản gốc (vùng, sơ đồ, bảng) và nét nền kiến trúc, chép cho mọi hệ.
        public const string BO = "-", NEN = "=";

        /// Thứ tự hệ của mẫu 02_004: báo cháy, chữa cháy, đèn, bình, âm thanh, chống sét, hút khói, cấp điện.
        public static readonly HeTo[] HE = {
            new HeTo { Ma = "BC", Ten = "BÁO CHÁY", Mb = "BÁO CHÁY" }, new HeTo { Ma = "CC", Ten = "CHỮA CHÁY", Mb = "CHỮA CHÁY" },
            new HeTo { Ma = "KHI", Ten = "CHỮA CHÁY KHÍ", Mb = "CHỮA CHÁY KHÍ" }, new HeTo { Ma = "EXEM", Ten = "EXIT - EM", Mb = "EXIT - EM" },
            new HeTo { Ma = "BCC", Ten = "BÌNH CHỮA CHÁY", Mb = "BÌNH CHỮA CHÁY" }, new HeTo { Ma = "AT", Ten = "HỆ THỐNG ÂM THANH", Mb = "HỆ THỐNG ÂM THANH" },
            new HeTo { Ma = "CS", Ten = "CHỐNG SÉT", Mb = "HỆ THỐNG CHỐNG SÉT" }, new HeTo { Ma = "HK", Ten = "THÔNG GIÓ - HÚT KHÓI", Mb = "THÔNG GIÓ - HÚT KHÓI" },
            new HeTo { Ma = "NC", Ten = "NGĂN CHÁY", Mb = "NGĂN CHÁY" }, new HeTo { Ma = "CD", Ten = "CẤP ĐIỆN", Mb = "CẤP ĐIỆN PCCC" } };
        public static HeTo He(string ma) { return HE.FirstOrDefault(h => h.Ma.Equals((ma ?? "").Trim(), StringComparison.OrdinalIgnoreCase)); }

        static readonly string[,] THEO_MA = {
            { "^(BC_)?LOA|^DAY_LOA", "AT" }, { "^(BC_NGUON_PHU|DIEN|CAP_(?!NHIET)|DAY_TIEP_DIA)", "CD" }, { "^(DEN|DAY_DEN)", "EXEM" }, { "^(BINH|DC_)", "BCC" }, { "^SET", "CS" },
            { "^(KHOI|QUAT|TU_QUAT|MIENG|LOUVER|VAN_(MFD|FD|OBD|VCD|GIO|XA_AP)|CB_CHENH|TIEU_AM|CUA_TROI|NUT_KHOI|GIO|ONG_GIO)", "HK" }, { "^KHI", "KHI" }, { "^(NGAN|MAN_|CUA_CC)", "NC" },
            { "^(SPR|HVT|NUOC|PK|FOAM|VAN_|ONG_(DN|HDPE)|Y_LOC|KHOP_MEM|RO_HUT|DH_|CT_AP|KINH_QUAN)", "CC" }, { "^(BC|DAY_|ONG_LUON|MANG_CAP|HOP_|DIEN_TU_UT)", "BC" } };

        /// Hệ của một mã vật tư (ma) hay mã hệ trong danh mục (he: "BC", "SPR", ...). null = không biết.
        public static string CuaMa(string ma, string he)
        {
            foreach (string s in new[] { ma, he })
                for (int i = 0; s != null && i < THEO_MA.GetLength(0); i++) if (Regex.IsMatch(s.ToUpperInvariant(), THEO_MA[i, 0])) return THEO_MA[i, 1];
            return null;
        }

        /// Hệ của nét không có mã (chữ, nhãn, kích thước) theo layer PCCC_...; layer khác: nền kiến trúc. null = layer PCCC_ chưa biết của hệ nào.
        public static string CuaLop(string lop)
        {
            string s = (lop ?? "").ToUpperInvariant();
            if (!s.StartsWith("PCCC_")) return NEN;
            s = s.Substring(5);
            if (s.StartsWith("VUNGBV_")) return s == "VUNGBV_VOI" ? "CC" : CuaMa(s.Substring(7), null);
            if (Regex.IsMatch(s, "^(SODO|MAUSODO|BANG|KL_|VUNG|LOAITRU|XEM|SOAT|KIEM|ZONE|RAI|TO$|TO_|TT_(BANG|SD|VUNG|SODO|MP|TANG$|CAODO|NOC|.*_BANG))")) return BO;
            if (Regex.IsMatch(s, "^(TUONG|CUA$|TRUC|DAM|KHOANG_M2|DIEN_TICH|KT$)")) return NEN;
            if (Regex.IsMatch(s, "^TT_(HK|TA_|TANGAP|TG|THONGGIO)")) return "HK";
            if (Regex.IsMatch(s, "^TT_(DR|DOROI)|^THOAT_NAN")) return "EXEM";
            if (Regex.IsMatch(s, "^TT_(AT|AMTHANH)")) return "AT";
            if (s == "NHAN" || s.StartsWith("TT_ONG")) return "CC";
            return CuaMa(s, null);
        }

        // ---------- tên ----------
        static string Goc(string s) { return ChuVn.BoDau((s ?? "").Normalize(System.Text.NormalizationForm.FormC)).ToUpperInvariant(); }

        /// "MẶT BẰNG KIẾN TRÚC TẦNG 2-5 (TL 1/100)" => "TẦNG 2-5"; không thấy chữ chỉ tầng thì mọi chữ sau MẶT BẰNG.
        public static string TenTang(string chu)
        {
            string s = Regex.Replace((chu ?? "").Normalize(System.Text.NormalizationForm.FormC), @"\s+", " ").Trim().ToUpperInvariant(), t = Goc(s);
            if (t.Length != s.Length) return s;
            Match cuoi = Regex.Match(t, @"\W*\(?\b(T[IY] ?LE|TL|SCALE)\b.*$|\W*\b1 ?[/:] ?\d+\W*$");
            if (cuoi.Success) { t = t.Substring(0, cuoi.Index); s = s.Substring(0, cuoi.Index); }
            Match m = Regex.Match(t, @"\b(TANG|LAU|HAM|TRET|LUNG|MAI|TUM)\b(?! CHE)");
            if (m.Success) return s.Substring(m.Index).Trim();
            m = Regex.Match(t, @"\b(MAT BANG|MB)\b\W*");
            return m.Success && m.Index + m.Length < s.Length ? s.Substring(m.Index + m.Length).Trim() : s.Trim();
        }

        /// Dòng ghi tỉ lệ cạnh tên hình cũ: sai sau khi sang tờ nên không chép.
        public static bool LaTyLe(string chu) { return Regex.IsMatch(Goc(chu).Trim(), @"^\W*(T[IY] ?LE|TL|SCALE)\b|^\W*1 ?[/:] ?\d{2,4}\W*$"); }

        public static string SoHieu(string dau, int thu) { return dau + "-" + thu.ToString("00"); }
        public static List<string> Trung(IEnumerable<string> ds) { return ds.GroupBy(x => x, StringComparer.OrdinalIgnoreCase).Where(k => k.Count() > 1).Select(k => k.Key).ToList(); }

        // ---------- tỉ lệ ----------
        public static readonly int[] TY_LE = { 10, 20, 25, 50, 75, 100, 125, 150, 175, 200, 250, 300, 350, 400, 500, 600, 750, 1000, 1250, 1500, 2000, 2500, 5000 };
        /// Mẫu số tròn nhỏ nhất để hình rong x cao (mm thật) lọt ô w x h (mm giấy); 0 = không tỉ lệ nào lọt.
        public static int TyLe(double rong, double cao, double w, double h) { return TY_LE.FirstOrDefault(t => rong / t <= w + 1e-6 && cao / t <= h + 1e-6); }

        // ---------- chữ vừa ô ----------
        const string HEP = "I.,:;'!()[]|/- ", RONG_HOA = "MWGOQ%@&";
        /// Bề rộng ước của chuỗi chữ Arial cao 1 (cao chữ hoa).
        public static double Rong(string s)
        {
            double r = 0;
            foreach (char c in Goc(s)) r += HEP.IndexOf(c) >= 0 ? 0.42 : RONG_HOA.IndexOf(c) >= 0 ? 1.15 : char.IsDigit(c) ? 0.78 : 0.95;
            return r;
        }
        static readonly Regex LIEN = new Regex(@"(?<=(^|\s)(TẦNG|LẦU|HẦM|KHỐI|NHÀ|TRỤC)) (?=\S+)"); // "TẦNG 1" không tách đôi
        /// Ngắt s thành tối đa soDong dòng rộng w, chữ cao h. Không vừa thì ép hẹp chữ tới 0,7; vẫn không vừa: tran = true.
        public static List<string> Ngat(string s, double w, double h, int soDong, out double hep, out bool tran)
        {
            tran = false; List<string> ds = new List<string>();
            for (hep = 1; ; hep = Math.Round(hep - 0.1, 2))
            {
                double k = h * hep;
                ds.Clear();
                foreach (string doan in LIEN.Replace((s ?? "").Replace("\r", ""), "\u00A0").Split('\n'))
                {
                    string d = "";
                    foreach (string tu in doan.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                        if (d != "" && Rong(d + " " + tu) * k > w) { ds.Add(d); d = tu; } else d = d == "" ? tu : d + " " + tu;
                    if (d != "") ds.Add(d);
                }
                ds = ds.Select(x => x.Replace('\u00A0', ' ')).ToList();
                if (ds.Count <= soDong && ds.All(x => Rong(x) * k <= w)) return ds;
                if (hep <= 0.7) break;
            }
            tran = true;
            if (ds.Count > soDong) { ds[soDong - 1] = string.Join(" ", ds.Skip(soDong - 1)); ds.RemoveRange(soDong, ds.Count - soDong); }
            return ds;
        }

        // ---------- chỗ trống ----------
        public static bool Cham(double[] a, double[] b) { return a[0] < b[2] && b[0] < a[2] && a[1] < b[3] && b[1] < a[3]; }
        /// Góc trống của ô tờ cho bảng w x h, cách mọi hình từ ho: trái dưới, phải dưới, trái trên, phải trên (số lần gặp trên mẫu). null = không còn góc.
        public static double[] GocTrong(double[] o, double w, double h, double ho, List<double[]> can)
        {
            if (w > o[2] - o[0] || h > o[3] - o[1]) return null;
            foreach (double[] q in new[] { new[] { o[0], o[1] }, new[] { o[2] - w, o[1] }, new[] { o[0], o[3] - h }, new[] { o[2] - w, o[3] - h } })
            {
                double[] b = { q[0] - ho, q[1] - ho, q[0] + w + ho, q[1] + h + ho };
                if (!can.Exists(c => Cham(b, c))) return new[] { q[0], q[1], q[0] + w, q[1] + h };
            }
            return null;
        }

        // ---------- hình của một tầng ----------
        /// Phần của e nằm trong hop, theo phương hẹp nhất: 1 = trọn, 0 = ngoài.
        public static double Trong(double[] e, double[] hop)
        {
            double k = 1;
            for (int i = 0; i < 2; i++)
            {
                double a = Math.Max(e[i], hop[i]), b = Math.Min(e[i + 2], hop[i + 2]), dai = e[i + 2] - e[i];
                if (b < a) return 0;
                if (dai > 0) k = Math.Min(k, (b - a) / dai);
            }
            return k;
        }
        /// Nét trùm cả hộp: khung tờ cũ, đường bao khu đất.
        public static bool Trum(double[] e, double[] hop) { return e[0] <= hop[0] && e[1] <= hop[1] && e[2] >= hop[2] && e[3] >= hop[3]; }
        /// Bỏ tên lặp lại trong khung tên: cùng tầng, cách dưới xa, chữ thấp hơn tên kia 1,6 lần. ten: {x, y, số tầng, cao chữ}; trả chỉ số tên giữ lại.
        public static List<int> TenChinh(List<double[]> ten, double xa)
        {
            return Enumerable.Range(0, ten.Count).Where(i => !ten.Exists(k => k[2] == ten[i][2] && k[3] > 1.6 * ten[i][3] && Math.Abs(k[0] - ten[i][0]) + Math.Abs(k[1] - ten[i][1]) < xa)).ToList();
        }
        /// Ô đất của mặt bằng tên thứ i (tên nằm dưới hình): giữa chừng tới tên bên cạnh cùng hàng, lên tới tên của hàng trên. hang: hai tên lệch cao dưới mức này là cùng hàng.
        public static double[] ODat(List<double[]> ten, int i, double hang)
        {
            double[] t = ten[i]; double x0 = -1e15, x1 = 1e15, y1 = 1e15;
            foreach (double[] k in ten) if (k != t && Math.Abs(k[1] - t[1]) <= hang) { if (k[0] < t[0]) x0 = Math.Max(x0, (k[0] + t[0]) / 2); else if (k[0] > t[0]) x1 = Math.Min(x1, (k[0] + t[0]) / 2); }
            foreach (double[] k in ten) if (k[1] > t[1] + hang && k[0] > x0 && k[0] < x1) y1 = Math.Min(y1, k[1] - 3 * k[3]);
            return new[] { x0, t[1] - hang, x1, y1 };
        }
        /// Nới hộp mam ra mọi hình cách nó dưới ho, tới khi không còn hình nào gần.
        public static double[] Gom(List<double[]> hinh, double[] mam, double ho)
        {
            double[] r = (double[])mam.Clone(); bool them = true; bool[] da = new bool[hinh.Count];
            while (them)
            {
                them = false;
                for (int i = 0; i < hinh.Count; i++)
                {
                    double[] e = hinh[i];
                    if (da[i] || e[0] > r[2] + ho || e[2] < r[0] - ho || e[1] > r[3] + ho || e[3] < r[1] - ho) continue;
                    da[i] = true;
                    if (e[0] < r[0] || e[1] < r[1] || e[2] > r[2] || e[3] > r[3]) { r = Hop(r, e); them = true; }
                }
            }
            return r;
        }
        public static double[] Hop(double[] a, double[] b) { return new[] { Math.Min(a[0], b[0]), Math.Min(a[1], b[1]), Math.Max(a[2], b[2]), Math.Max(a[3], b[3]) }; }

        /// Xếp tờ thành hàng, mỗi hàng một hệ, hàng sau ở dưới: hở ngang 0,08 bề rộng tờ, hở dọc 0,5 chiều cao (mục 1 của bài học). co: cỡ từng tờ; trả góc dưới trái, tính từ góc dưới trái tờ đầu.
        public static List<List<double[]>> Xep(List<List<double[]>> co)
        {
            List<List<double[]>> kq = new List<List<double[]>>(); double y = 0;
            for (int i = 0; i < co.Count; i++)
            {
                double cao = co[i].Max(c => c[1]), x = 0;
                if (i > 0) y -= 1.5 * cao;
                List<double[]> hang = new List<double[]>();
                foreach (double[] c in co[i]) { hang.Add(new[] { x, y }); x += 1.08 * c[0]; }
                kq.Add(hang);
            }
            return kq;
        }
    }
}
