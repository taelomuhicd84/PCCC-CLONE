// DocSoDoDien.cs — phép tính 19: hiểu một sơ đồ điện một sợi từ chữ và nét của bản vẽ ⇒ danh sách lộ (tủ cấp, tủ nhận, thiết bị, cáp, công suất). File thuần.
// Cách đọc: (1) mỗi chữ phân loại: thiết bị, cáp, công suất, chiều dài, máy biến áp, còn lại là tên; các dòng xếp chồng gom thành một vật theo hướng của chính chữ đó.
// (2) thử bốn hướng nhánh: nét dọc là dây, nét ngang dây chạm vào là thanh cái, tên ở đuôi dây là tải; vật gắn vào dây gần nhất. (3) lần ngược từ thanh cái lên tủ, lên máy biến áp.
// Cáp ghi trên đường gióng ngang có gạch chéo: của các dây bị gạch. Bảng phụ tải dưới sơ đồ: ô thẳng cột với dây. Dây chỉ có công suất hoặc chỉ có cáp mà không dính tới
// thiết bị, máy biến áp nào thì không phải lộ điện (bảng ký hiệu đèn, trục báo cháy, ống nước).
// Mọi khoảng cách tính theo h = cao chữ trung vị của chữ kỹ thuật. Chỗ không chắc ghi LuuY.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.Dien
{
    public static class DocSoDoDien
    {
        enum Loai { Ten, ThietBi, Cap, KW, Dai, Nguon, HangTen, La } // La: giống thiết bị nhưng không đủ chắc để dùng, chỉ báo

        /// Một vật trên sơ đồ: một hay nhiều dòng chữ đã gom.
        class Vat
        {
            public Loai L;
            public readonly List<ChuBv> Chu = new List<ChuBv>();
            public readonly Dictionary<string, string> O = new Dictionary<string, string>(); // khoá cột CotLo ⇒ trị số; riêng "KVA", "RUOT" (số ruột của nhóm cáp một lõi)
            public bool TuKhoa;                                 // thiết bị: có chữ MCB, MCCB...; nguồn: có chữ máy biến áp (không có thì phải có "KVA" mới có thể là nguồn)
            public readonly List<string> Ghi = new List<string>(); // lưu ý, chỉ báo khi vật này được dùng
            public readonly List<Vat> Con = new List<Vat>();    // các dòng trước khi gom, để tách lại khi mỗi dòng là tên của một dây
            public double X1, Y1, X2, Y2;                       // khung chữ trong khung nhìn đã quay
            public double Xm { get { return (X1 + X2) / 2; } }
            public double Ym { get { return (Y1 + Y2) / 2; } }
            public string Dong(string noi) { return string.Join(noi, Chu.Select(c => c.Chu).ToArray()); }
        }
        class Ngang { public double Y, X1, X2; public Vat Ten; public string TenTam; public Ngang Tren; }
        class Day { public double X, Tren, Duoi; public readonly List<double[]> Ho = new List<double[]>(); public Vat Cuoi; public Ngang Dau; public List<Vat> Giua = new List<Vat>(), Mon = new List<Vat>(); }

        // ---------------------------------------------------------------- đọc từng chữ
        const string SO = @"(\d+(?:[.,]\d+)?)(?![.,]?\d)";
        static readonly string[] CO_DAY = { "0.5", "0.75", "1", "1.5", "2.5", "4", "6", "10", "16", "25", "35", "50", "70", "95", "120", "150", "185", "240", "300", "400", "500", "630" };
        static readonly Regex R_KHOA_TB = new Regex(@"(?<![A-Z])(MCCB|MCB|ACB|RCBO|RCCB|ELCB|VCB|APTOMAT|ATM|CB)(?![A-Z])");
        static readonly Regex R_CUC = new Regex(@"(?<![\d.,])([1-4])\s*P(\s*\+\s*N|N)?(?![A-Z])");
        // chỉ nhận chữ cái: "2x2.5mm2/PVC", "1kV-CU/PVC", "CU/PVC-E16" thì cỡ dây, cấp điện áp, dây PE không thuộc loại cáp
        const string DUOI_LOAI = @"(?:[/\-](?!(?:PE|E|G|TE|GND|N)\s*[-=:]?\s*\d+(?:[.,]\d+)?(?!\s*[CXG.,\d]))[A-Z]+)";
        static readonly Regex R_CAP_LOAI = new Regex(@"(?<![\p{L}])(?:(?:(?!MM|KV)[A-Z]+[/\-])*(?:XLPE|PVC|CXV|CVV|CV|AXLPE|AXV|AVV|AV|ABC|ALU(?:MINI?UM)?|NHÔM|NHOM(?!\s*[ABC](?!\p{L}))|MICA|LSZH|LSHF|LSFH)" + DUOI_LOAI + "*|(?:CU|AL)" + DUOI_LOAI + @"+)(?![\p{L}])", RegexOptions.IgnoreCase);
        static readonly Regex R_CAP_CHAC = new Regex(@"XLPE|CXV|CVV|MICA|(CU|AL)[/\-]", RegexOptions.IgnoreCase); // chỉ có loại, không có tiết diện: "PVC" một mình là ống luồn
        const string MOT_LOI = @"(?:1\s*X\s*\(?\s*|(?<=\+\s*\(?\s*)(?<h>[2-6])\s*X\s*\(?\s*(?=1\s*C))?(?:1\s*(?:C\s*[X\-]?|X)\s*)?"; // "1x1Cx50", "1x(1Cx50)", "1Cx50", "1C-50", "1x50"; h: "+2x(1Cx95)"
        static readonly Regex R_PE = new Regex(@"(?:^|[+/\s\-]|(?<!\d),)\s*\(?\s*(?:(?:PE|E|G|TE|GND)\s*[-=:]?\s*\(?\s*" + MOT_LOI + SO + "|" + MOT_LOI + SO + @"\s*\)?\s*\(?\s*(?:PE|E|G|TE|GND)(?![A-Z0-9]|\s*[-=:]?\s*\(?\s*\d))\s*\)?");
        static readonly Regex R_N = new Regex(@"\+[\s\-]*\(?\s*(?:N\s*[-=]?\s*\(?\s*" + MOT_LOI + SO + "|" + MOT_LOI + SO + @"\s*\)?\s*\(?\s*N(?![A-Z])|(?:1\s*X\s*\(?\s*)?1\s*C?\s*X\s*" + SO + "|" + SO + @"(?!\s*[CXG(]))\s*\)?");
        // năm nhóm như nhau: số cáp, số ruột, "C", "1Cx" của nhóm cáp một lõi, cỡ dây
        static readonly Regex R_NHOM = new Regex(@"(?<![\d.,])(\d{1,2})\s*(?:X\s*[(\[]?|[(\[])\s*([1-5])\s*()X\s*[(\[]?\s*(1\s*C?\s*X\s*)" + SO);        // 2X(3X(1CX240)), 2X4X(1CX95)
        static readonly Regex R_LOI3 = new Regex(@"(?<![\d.,])(\d{1,2})\s*X?\s*[(\[]\s*([1-5])\s*(C?)\s*[X\-]\s*\(?\s*()" + SO);                       // 3(1CX50), 2X(4X95)
        static readonly Regex R_LOI2 = new Regex(@"(?<![\d.,])(\d{1,2})\s*X\s*([1-5])\s*(C?)\s*(?:[X\-]|(?<=C\s*)/?)\s*()" + SO);                    // 2X1CX2.5, 2X4X95, 2X1C/1.5
        static readonly Regex R_LOI1 = new Regex(@"(?<![\d.,])([1-5])\s*(?:([CG])\s*[X\-]?|X)\s*\(?\s*" + SO + @"(?!\s?C(?![A-Z]))");                   // 2CX4, 4X16, 5G6, 2X(2.5; "2X1C" là số ruột, chưa có cỡ
        static readonly Regex R_CON = new Regex(@"\+\s*\(?\s*\d|(?<![\d.,])[1-5]\s*(?:[CG]\s*X?|X)\s*\(?\s*\d");                                       // phần lõi còn lại chưa đọc
        const string TU_AN = "[EFLPM]?DB|SMDB|[EF]?MSB|LVMDB"; // mã tủ kiểu Anh
        static readonly Regex R_TU = new Regex(@"^\W*(TU (DIEN|PHAN PHOI|PP|BOM|CAP NGUON|UU TIEN|KHONG UU TIEN|TONG|NGUON|DONG LUC|PCCC|HA THE|TANG|ATS)|(TU )?(TD|" + TU_AN + "|MCC(?!B)|LP|T?PP)(?![A-Z]{5}))");
        static readonly Regex R_MA_TU = new Regex(@"(?<![\p{L}\d])(?:T[ĐD]|" + TU_AN + @"|MCC|LP|T?PP)(?:[-._/][A-ZĐ0-9]+| ?- ?\d+| ?/ ?[A-Z0-9]{1,4})+(?![\p{L}\d]|[.,]\d)|(?<![\p{L}\d])(?:S?MDB|[EF]?MSB|LVMDB)\d*(?![\p{L}\d])");
        const string MA = @"[A-ZĐ][A-ZĐ0-9]*(?:[-./_][A-ZĐ0-9]+)*(?: ?\d+)?";
        static readonly Regex R_MA = new Regex("^\\(?(" + MA + ")\\)?$"), R_MA_TEN = new Regex("^\\(?(" + MA + ")\\)?(?:\\s*:\\s*| [-–] )(\\S+ .+)$");

        const string TIEU_DE_TEN = "(TEN )?(PHU )?TAI|TEN THIET BI|LOAD|MO TA|DIEN GIAI";
        static readonly Regex R_HANG_TEN = new Regex(@"^\W*(" + TIEU_DE_TEN + @")\W*$"), R_HANG_KW = new Regex(@"^\W*(CONG SUAT|POWER|P)(?![A-Z]{3})\D*[(\[/, ]\s*(KW|W|HP)\s*[)\]]?\W*$"), R_SO = new Regex(@"^\d+([.,]\d+)?$");
        static readonly Regex R_DU_PHONG = new Regex(@"^\W*((?=\S*\d)[A-Z0-9./-]+\W+)?((LO|MACH|NHANH) )?(DU PHONG|SPARE|DU TRU)(\W+[A-Z]?\d+)?\W*$"); // cả tên chỉ là "dự phòng"; "BƠM DỰ PHÒNG" là lộ thật

        static readonly Regex R_MBA = new Regex(@"(?<![A-Z])(TBA|MBA|BIEN AP|BIEN THE|TRANSFORMER)(?![A-Z])"), R_GIONG = new Regex(@"\d\s*K?A(?![A-Z\d])|\d\s*C?\s*X\s*\(?\d|(?<![A-Z\d.\-])[1-5]\s*(C|(LOI|RUOT)\s*X?)\s*\(?\d|(?<![A-Z\d])[1-4]P(?![A-Z])"); // R_GIONG: chữ giống thiết bị, cáp
        static string Hoa(string s) { return ChuVn.BoDau(s).ToUpperInvariant(); }

        static double So(string s) { return double.Parse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture); }
        /// Số viết vào ô của lộ: phẩy thập phân, không nhóm nghìn.
        static string Viet(double x) { return x.ToString("0.######", CultureInfo.InvariantCulture).Replace('.', ','); }
        static int SoTu(string s) { return Regex.Matches(s, @"\p{L}{2,}").Count; }
        static string Tim1(Regex r, ref string s) { Match m = r.Match(s); if (!m.Success) return null; s = s.Remove(m.Index, m.Length).Insert(m.Index, " "); return m.Groups[1].Value; }
        static bool CoChuan(string s) { return Array.IndexOf(CO_DAY, So(s).ToString("0.##", CultureInfo.InvariantCulture)) >= 0; }
        /// Cỡ dây; cỡ lạ (8 mm²) chỉ nhận khi dòng chữ có ghi mm².
        static string CoS(string s, bool coMm) { return CoChuan(s) || (coMm && So(s) > 0 && So(s) <= 1000) ? Viet(So(s)) : null; }

        /// Phần số liệu của thiết bị trong một dòng ("MCB 2P-10A-16KA", "10A", "100AF/75AT", "C16"). null = dòng không phải của thiết bị.
        static Vat DocThietBi(string k)
        {
            Vat v = new Vat(); v.L = Loai.ThietBi;
            string s = Regex.Replace(k, @"\d+\s*MA(?![A-Z])", " "), t = ""; bool dau = false, atm = false;
            s = Regex.Replace(s, @"(?<=[A-Z]),|(?<=(?<![A-Z0-9])[BCD]\s?(?:6|10|13|16|20|25|32|40|50|63|80|100|125)),", " "); // "2P,C16,6KA": phẩy ngăn cách; "C1,6A", "C 4,5KA": số thập phân
            s = Regex.Replace(s, @"(?<![\d.,])([1-9]\d?)[.,](\d{3})(?=\s*A[FT]?(?![A-Z])|\s*/\s*\d)", "$1$2");           // "1.600A": dấu chấm nghìn
            Match m = R_KHOA_TB.Match(s);
            if (m.Success) { v.TuKhoa = true; t = m.Value; dau = SoTu(s.Substring(0, m.Index)) == 0; atm = t == "ATM"; s = s.Remove(m.Index, m.Length).Insert(m.Index, " "); if (t == "MCCB" || t == "MCB" || t == "ACB") v.O["TB"] = t; else if (t == "RCBO") v.O["TB"] = "MCB"; }
            s = Regex.Replace(s, @"\b(IN|IR|ICU|ICS|IU|ICN)\s*[=:]?\s*(?=\d)", " ");
            if ((t = Tim1(new Regex(@"(\d+(?:[.,]\d+)?)\s*KA(?:RMS)?(?![A-Z])"), ref s)) != null) v.O["ICU"] = Viet(So(t));
            m = R_CUC.Match(s);
            if (m.Success) { v.O["CUC"] = (int.Parse(m.Groups[1].Value) + (m.Groups[2].Success && m.Groups[1].Value != "4" ? 1 : 0)).ToString(); s = s.Remove(m.Index, m.Length).Insert(m.Index, " "); }
            // "AF/AT 250/200A": tiêu đề chung cho hai số, số lớn là cỡ khung
            m = Regex.Match(s, @"(?<![A-Z\d])(?<!\d\s)A[FT]\s*/\s*A[FT](?![A-Z])\s*[=:]?");
            if (m.Success)
            {
                s = s.Remove(m.Index, m.Length).Insert(m.Index, " "); m = Regex.Match(s, @"(?<![\d.,])(\d+(?:[.,]\d+)?)\s*A?\s*/\s*" + SO + @"(?!\s*K?V)\s*(?:A(?![A-Z]))?");
                if (m.Success)
                {
                    double[] ab = new int[] { 1, 2 }.Select(i => So(Regex.Replace(m.Groups[i].Value, @"^([1-9]\d?)[.,](\d{3})$", "$1$2"))).ToArray();
                    v.O["AF"] = Viet(ab.Max()); v.O["AT"] = Viet(ab.Min()); s = s.Remove(m.Index, m.Length).Insert(m.Index, " ");
                }
            }
            // "AF250 AT200": chữ đứng trước số; "100AF 75AT": đứng sau
            if ((t = Tim1(new Regex(@"(?<![A-Z\d])(?<!\d\s)AF\s*[=:]?\s*(\d+)(?:\s*A(?![A-Z]))?"), ref s)) != null || (t = Tim1(new Regex(@"(\d+)\s*AF(?![A-Z])"), ref s)) != null) v.O["AF"] = t;
            if ((t = Tim1(new Regex(@"(?<![A-Z\d])(?<!\d\s)AT\s*[=:]?\s*(\d+(?:[.,]\d+)?)(?:\s*A(?![A-Z]))?"), ref s)) != null || (t = Tim1(new Regex(@"(\d+(?:[.,]\d+)?)\s*AT(?![A-Z])"), ref s)) != null) v.O["AT"] = Viet(So(t));
            m = Regex.Match(s, @"(\d+)\s*A?\s*/\s*(\d+)\s*A(?![A-Z])");
            if (m.Success && !v.O.ContainsKey("AT"))
            {
                double a = So(m.Groups[1].Value), b = So(m.Groups[2].Value);
                v.O["AF"] = Viet(Math.Max(a, b)); v.O["AT"] = Viet(Math.Min(a, b)); v.O["CHEO"] = "1"; s = s.Remove(m.Index, m.Length);
            }
            if (!v.O.ContainsKey("AT") && ((t = Tim1(new Regex(@"(?<![\d.,])(\d+(?:[.,]\d+)?)\s*A(?![A-Z])"), ref s)) != null || (t = Tim1(new Regex(@"(?<![A-Z0-9])[BCD]\s?(\d{1,3})(?![\d.,])"), ref s)) != null)) v.O["AT"] = Viet(So(t));
            if (atm && !v.O.ContainsKey("AT")) return null; // "MÁY ATM" là phụ tải
            // dòng bắt đầu bằng thiết bị và đã đọc được dòng định mức thì phần chữ sau là ghi chú ("CÓ CUỘN CẮT TỪ XA")
            if (v.TuKhoa ? SoTu(s) > 3 && !(dau && v.O.ContainsKey("AT")) : v.O.Count == 0 || Regex.IsMatch(s, @"[\p{L}\d]")) return null;
            return v;
        }

        /// Một dòng chữ cáp. raw và k (bỏ dấu, chữ hoa) dài bằng nhau. null = không phải chữ cáp.
        static Vat DocCap(string raw, string k)
        {
            Vat v = new Vat(); v.L = Loai.Cap;
            bool coMm = Regex.IsMatch(k, "MM2|MM²|SQMM|\\d\\s*MM(?![A-Z])");
            string s = Regex.Replace(k, "MM2|MM²|SQMM|MM(?![A-Z])", "").Replace('×', 'X').Replace('*', 'X');
            string pe = null, n = null, soi = null, loi = null, day = null; int ruot = 0, nhieu = 0;
            Match m = Regex.Match(s, @"^\W*(\d{1,2})\s*X\s*(?=[A-Z]{2})");                     // "2xCu/XLPE/PVC 4x95": số cáp đứng trước loại cáp
            if (m.Success) { soi = m.Groups[1].Value; nhieu = int.Parse(soi); s = s.Substring(m.Length); }
            Match loai = R_CAP_LOAI.Match(m.Success ? Regex.Replace(raw, @"^\W*\d{1,2}\s*[xX×*]", " ") : raw);
            if (loai.Success) { v.O["CAP"] = loai.Value.Trim('-', '/', '.'); s = R_CAP_LOAI.Replace(s, " "); }
            m = Regex.Match(s, @"^\W*(\d{1,2})\s*(?:SOI|CAP|TUYEN)(?![A-Z])");
            if (m.Success) { soi = m.Groups[1].Value; nhieu = int.Parse(soi); s = s.Remove(m.Index, m.Length); }
            m = R_PE.Match(s); string hs = "", hsN = "";                                          // "+2x(1Cx95)E": đúng cỡ của mỗi cáp khi có 2 cáp song song
            if (m.Success) { hs = m.Groups["h"].Value; pe = CoS(m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value, coMm); if (pe != null) s = s.Remove(m.Index, m.Length).Insert(m.Index, " "); }
            Match mn = R_N.Match(s); bool chuN = false;
            if (mn.Success)
            {
                string g = mn.Groups[1].Success ? mn.Groups[1].Value : mn.Groups[2].Success ? mn.Groups[2].Value : mn.Groups[3].Success ? mn.Groups[3].Value : mn.Groups[4].Value;
                hsN = mn.Groups["h"].Value; n = CoS(g, coMm); chuN = mn.Groups[1].Success || mn.Groups[2].Success; if (n != null) s = s.Remove(mn.Index, mn.Length).Insert(mn.Index, " ");
            }
            m = R_NHOM.Match(s); if (!m.Success) m = R_LOI3.Match(s); if (!m.Success) m = R_LOI2.Match(s);
            if (m.Success)
            {
                if (CoS(m.Groups[5].Value, coMm) == null) return null;
                day = CoS(m.Groups[5].Value, coMm); int a = int.Parse(m.Groups[1].Value), b = int.Parse(m.Groups[2].Value);
                if (m.Groups[4].Length > 0) { soi = a.ToString(); ruot = b; loi = "1C"; }   // 2x(3x(1Cx240)): hai nhóm cáp một lõi
                else if (b == 1) { ruot = a; loi = "1C"; }                                    // 3x(1Cx50): một nhóm cáp một lõi
                else { if (a > 1) soi = a.ToString(); ruot = b; }
                nhieu = b == 1 && ruot > 5 ? 7 : soi == null ? 0 : int.Parse(soi);
            }
            else if ((m = R_LOI1.Match(s)).Success && CoS(m.Groups[3].Value, coMm) != null)
            {
                day = CoS(m.Groups[3].Value, coMm); ruot = int.Parse(m.Groups[1].Value);
                if (m.Groups[2].Value == "G" && ruot > 2) { ruot--; pe = pe ?? day; }         // 3G2,5: đã kể dây PE
            }
            if (soi != null && ruot == 1) { ruot = int.Parse(soi); loi = "1C"; soi = null; nhieu = ruot > 5 ? 7 : 0; } // "2xCu/PVC 1x2.5": hai dây một lõi L, N, không phải hai cáp song song
            if (loai.Success && BangDien.CapNhom(v.O["CAP"])) v.Ghi.Add("\"" + raw + "\": cáp ruột nhôm, bảng dòng cho phép chỉ có ruột đồng");
            if (nhieu > 6) { v.Ghi.Add("\"" + raw + "\": nhiều hơn 6 cáp, máy không nhận, gõ lại ô Số cáp"); soi = null; }
            bool sot;
            if (day == null) { if (pe == null && !(v.O.ContainsKey("CAP") && R_CAP_CHAC.IsMatch(v.O["CAP"]))) return null; sot = Regex.IsMatch(Regex.Replace(s, @"[\d.,/]+\s*KV|L\s*[=:]\s*[\d.,]+\s*M|(?<![A-Z])D\s*\d+", " "), @"\d"); }
            else
            {
                s = s.Remove(m.Index, m.Length); sot = R_CON.IsMatch(s);
                if (ruot == 5) { ruot = 4; pe = pe ?? day; }
                if (n != null && !chuN && ruot != 3) { pe = pe ?? n; n = null; }              // 4x35+1x16: dây lẻ là PE
                v.O["S"] = day; v.O["LOI"] = loi ?? ruot + "C"; v.O["RUOT"] = ruot.ToString(); if (soi != null) v.O["SOI"] = soi;
                if (n != null || ruot > 1) v.O["N"] = n ?? (ruot == 3 ? "0" : day);
                v.O["PE"] = pe ?? "0";
            }
            if (day == null && pe != null) v.O["PE"] = pe;
            if (sot || hs.Length > 0 && hs != soi || hsN.Length > 0 && hsN != soi) v.Ghi.Add("\"" + raw + "\": chữ cáp còn số chưa đọc được, xem lại ô S, N, PE");
            s = Regex.Replace(s, @"(?<![A-Z])L\s*[=:]\s*[\d.,]+\s*M(?![A-Z])", " ");
            if (!coMm && !loai.Success) s = Regex.Replace(s, @"(?<![A-Z])(CAP|DAY)( DIEN| DAN)?(?![A-Z])", " ");
            if (SoTu(s) > (coMm || loai.Success ? 4 : 0) || (!coMm && !loai.Success && Regex.IsMatch(s, @"[A-Z\d]"))) return null;
            return v;
        }

        /// Phân loại một chữ; một chữ có thể cho hai vật ("TTBC 0,093 kW" ⇒ tên + công suất).
        static void PhanLoai(ChuBv goc, List<Vat> ds, List<string> luuY)
        {
            string raw = Regex.Replace(Regex.Replace(goc.Chu ?? "", "%%[uUoO]", ""), @"\s+", " ").Trim().Normalize(System.Text.NormalizationForm.FormC);
            if (raw.Length == 0 || raw.Length > 120 || !(goc.Cao > 0)) return;
            raw = Regex.Replace(raw, @"^(\W*(?:P\p{L}{0,3}\s*[=:]\s*)?[1-9]\d{0,2}) (\d{3})(?=\s*k?W(?!\p{L}))", "$1$2", RegexOptions.IgnoreCase); // "1 500W"
            string k = Hoa(raw);
            Vat v = DocCap(raw, k);
            if (v != null && Regex.IsMatch(k, "CHONG CHAY") && !BangDien.CapChongChay(v.O.ContainsKey("CAP") ? v.O["CAP"] : "")) v.O["CHAY"] = "1";
            if (v == null && Regex.IsMatch(k, @"^\W*(LOAI )?(DAY |CAP )+(DIEN )?CHONG CHAY\W*$")) { v = new Vat(); v.L = Loai.Cap; v.O["CHAY"] = "1"; }
            Match m = Regex.Match(k, @"(?<![A-Z])L\s*[=:]\s*(\d[\d.,]*)\s*M(?![A-Z\d])");
            if (m.Success)
            {
                double l = SoVn.DocSoNhap(m.Groups[1].Value);
                if (v == null) { v = new Vat(); v.L = Loai.Dai; }
                if (!double.IsNaN(l)) v.O["L"] = Viet(l);
            }
            if (v == null) v = DocThietBi(k);
            if (v == null && (m = Regex.Match(k, @"(\d[\d.,]*)\s*KVA(?![A-Z])")).Success)
            {
                // chắc là máy biến áp khi có chữ nói vậy; không thì để MotHuong xét chỗ đứng: ở đầu dây nguồn mới phải
                bool ba = R_MBA.IsMatch(k), tai = Regex.IsMatch(k.Substring(0, m.Index), @"(?<![A-Z])S\s?(TT|D|YC)\s*[=:]\s*\(?$"); if (ba && SoTu(k) > 5) return; // Stt, Sđ, Syc là công suất của tải
                string ghi = "\"" + raw + "\": ghi kVA mà không phải máy biến áp, chưa đọc; tải thì gõ ô P (kW)", con = Regex.Replace(raw.Remove(m.Index, m.Length).Insert(m.Index, " "), @"(?<!\p{L})[SP]\p{L}{0,3}\s*[=:]\s*", " ").Trim(' ', '/', '~', '-', '(', ')', ':', ',', ';', '–', '=');
                if (!Regex.IsMatch(k, @"MAY PHAT|MPD|GEN|UPS"))
                {
                    Vat n = new Vat(); n.L = Loai.Nguon; n.TuKhoa = ba; if (!tai) n.O["KVA"] = SoVn.DocSoNhap(m.Groups[1].Value).ToString("R", CultureInfo.InvariantCulture); n.Chu.Add(Chep(goc, raw)); if (!ba) n.Ghi.Add(ghi); else if (tai) luuY.Add(ghi + "."); ds.Add(n);
                    m = Regex.Match(k, @"(\d)\s*X\s*\d[\d.,]*\s*KVA"); if (ba && m.Success) luuY.Add("\"" + raw + "\": có " + m.Groups[1].Value + " máy biến áp, máy chỉ lấy công suất một máy");
                }
                if (ba || raw.Length > 80 || !Regex.IsMatch(con, @"\p{L}{2}|\p{L}\d")) return;
                v = new Vat(); v.Ghi.Add(ghi); raw = Regex.Replace(con, @"\s+", " ");
            }
            if (v == null && Regex.IsMatch(k, @"^(TBA|MBA|TRAM BIEN AP|MAY BIEN AP|TRANSFORMER)(?![A-Z])") && SoTu(k) <= 6) { v = new Vat(); v.L = Loai.Nguon; v.TuKhoa = true; }
            if (v == null && (m = Regex.Match(k, @"(?:(?<![A-Z])P\s?[A-Z]{0,3}\s*[=:]\s*|CONG SUAT\s*[=:]?\s*)?\(?(?:(?<![\d.,])(\d{1,3})\s*[X×*]\s*)?(?<![\d.,])(\d[\d.,]*)\s*\)?\s*(KW|W|HP)(?![A-Z])(?:\s*[X×*]\s*(\d{1,3})(?![\d.,]|\s*(?:K?V|HZ|P|MM|M)))?")).Success)
            {
                string so = m.Groups[2].Value.TrimEnd('.', ','); List<string> ghi = new List<string>();
                // trên sơ đồ "1.125 kW" là 1,125 kW: một dấu chấm luôn là thập phân
                bool nghin = m.Groups[3].Value == "W" && Regex.IsMatch(so, @"^[1-9]\d{0,2}[.,]\d{3}$"); // "1,200W": không ai ghi 1,2 W tới ba số lẻ
                double p = nghin ? So(so.Remove(so.Length - 4, 1)) : Regex.IsMatch(so, @"^\d+\.\d+$") ? So(so) : SoVn.DocSoNhap(so);
                if (m.Groups[1].Success) p *= So(m.Groups[1].Value);
                if (m.Groups[4].Success) p *= So(m.Groups[4].Value);
                if (Regex.IsMatch(k.Substring(0, m.Index), @"(?<![A-Z\d.,\-])\d[\d.,]*\s*[X×*+/]?\s*\(?$|[X×*+]\s*\(?$") || Regex.IsMatch(k.Substring(m.Index + m.Length), @"^\s*\)?\s*[X×*+]\s*\(?\d+(?!\d|\s*(?:K?V|HZ|P))"))
                    ghi.Add("\"" + raw + "\": đọc là " + Viet(m.Groups[3].Value == "W" ? p / 1000 : p) + " " + (m.Groups[3].Value == "HP" ? "HP" : "kW") + ", còn số chưa dùng, xem lại");
                if (m.Groups[3].Value == "W") p /= 1000;
                if (m.Groups[3].Value == "HP") { p = Math.Round(p * 0.746, 3); ghi.Add("\"" + raw + "\": đổi ra " + Viet(p) + " kW (1 HP = 0,746 kW)"); }
                if (nghin) ghi.Add("\"" + raw + "\": hiểu dấu trong \"" + so + "\" là phân cách nghìn, đọc là " + Viet(p) + " kW, xem lại");
                else if (Regex.IsMatch(so, @"^[1-9]\d{0,2}\.\d{3}$")) ghi.Add("\"" + raw + "\": đọc là " + Viet(p) + " kW, xem lại nếu dấu chấm là phân cách nghìn");
                v = new Vat(); v.Ghi.AddRange(ghi); v.L = Loai.KW; if (p > 0) v.O["P"] = Viet(p);
                string con = Regex.Replace(raw.Remove(m.Index, m.Length).Insert(m.Index, " "), @"\d[\d.,]*\s*(kW|HP|VAC|V|Hz|PHA|PH|φ|Φ)(?![\p{L}\d])", " ", RegexOptions.IgnoreCase).Trim(' ', '/', '~', '-', '(', ')', ':', ',', ';', '–');
                if (Regex.IsMatch(con, @"\p{L}{2}|\p{L}\d"))
                {
                    v.L = Loai.Ten; raw = Regex.Replace(con, @"\s+", " ");
                }
            }
            if (v == null)
            {
                // chữ pha, thiết bị phụ trên thanh cái, tiêu đề hàng của bảng phụ tải không phải tên phụ tải
                if (!Regex.IsMatch(k, "[A-Z]") || raw.Length > 80 || Regex.IsMatch(k, @"^\W*(GHI CHU|NOTE|CHU THICH|SO DO |(ATS|SPD|CHONG SET|DEN BAO PHA|DONG HO|TU BU)(?![A-Z])|([A-Z]|RYB|RST|STT|KY HIEU|DIEN AP|(LOAI )?CAP( DIEN)?|THIET BI( BAO VE)?|CONG SUAT.*|" + TIEU_DE_TEN + @"|(TEN|MA|SO) (LO|MACH))\W*$)")
                    && !R_HANG_TEN.IsMatch(k)) return;
                v = new Vat(); if (R_HANG_TEN.IsMatch(k)) v.L = Loai.HangTen;
            }
            v.Chu.Add(Chep(goc, raw)); ds.Add(v);
        }
        static ChuBv Chep(ChuBv goc, string chu)
        {
            ChuBv c = new ChuBv(); c.Chu = chu; c.X = goc.X; c.Y = goc.Y; c.Cao = goc.Cao; c.Goc = goc.Goc; c.Dai = goc.Dai > 0 ? goc.Dai : chu.Length * goc.Cao * 0.7;
            return c;
        }

        static double KvaCua(Vat v) { return v.O.ContainsKey("KVA") ? double.Parse(v.O["KVA"], CultureInfo.InvariantCulture) : double.NaN; }

        /// Bảng phụ tải kèm sơ đồ: hàng (hoặc cột) "CÔNG SUẤT (kW)" chỉ ghi số ⇒ thêm đơn vị vào từng số để đọc như chữ công suất rời.
        static List<ChuBv> HangCongSuat(List<ChuBv> chu)
        {
            List<ChuBv> so = chu.Where(c => R_SO.IsMatch((c.Chu ?? "").Trim())).ToList(); Dictionary<ChuBv, string> dv = new Dictionary<ChuBv, string>();
            List<KeyValuePair<ChuBv, string>> td = new List<KeyValuePair<ChuBv, string>>();
            foreach (ChuBv c in chu) { string k = ChuVn.BoDau(c.Chu ?? "").ToUpperInvariant(); Match m = R_HANG_KW.Match(k); if (m.Success) td.Add(new KeyValuePair<ChuBv, string>(c, (Regex.IsMatch(k, "TINH TOAN|TT") ? "1" : "0") + m.Groups[2].Value)); }
            foreach (KeyValuePair<ChuBv, string> t in td.OrderBy(x => x.Value[0]))
            {
                // có hàng công suất đặt thì không lấy hàng công suất tính toán
                if (t.Value[0] == '1' && dv.Count > 0) break;
                ChuBv d = t.Key; double a = d.Goc * Math.PI / 180, cs = Math.Cos(a), sn = Math.Sin(a);
                Func<ChuBv, double> u = c => (c.X - d.X) * cs + (c.Y - d.Y) * sn, w = c => -(c.X - d.X) * sn + (c.Y - d.Y) * cs;
                List<ChuBv> gan = so.Where(c => !dv.ContainsKey(c) && Math.Max(c.Cao, d.Cao) <= 1.6 * Math.Min(c.Cao, d.Cao)).ToList();
                List<ChuBv> hang = gan.Where(c => u(c) > d.Dai / 2 && Math.Abs(w(c)) <= 0.8 * d.Cao).ToList(), cot = gan.Where(c => w(c) < 0 && Math.Abs(u(c)) <= d.Dai / 2).ToList();
                foreach (ChuBv c in hang.Count >= cot.Count ? hang : cot) dv[c] = t.Value.Substring(1);
            }
            return chu.Select(c => { if (!dv.ContainsKey(c)) return c; ChuBv m = new ChuBv(); m.Chu = c.Chu + " " + dv[c]; m.X = c.X; m.Y = c.Y; m.Cao = c.Cao; m.Goc = c.Goc; m.Dai = c.Dai; return m; }).ToList();
        }

        /// Gom các dòng xếp chồng thành một vật, theo hướng của chính chữ (không phụ thuộc hướng sơ đồ): cặp gần nhất gom trước nên không phụ thuộc thứ tự chữ.
        static List<Vat> Gom(List<Vat> ds)
        {
            foreach (Vat v in ds) { Vat c = new Vat(); c.L = v.L; c.Chu.AddRange(v.Chu); foreach (KeyValuePair<string, string> kv in v.O) c.O[kv.Key] = kv.Value; v.Con.Add(c); }
            int n = ds.Count; double[] u = new double[n], w = new double[n], g = new double[n];
            for (int i = 0; i < n; i++)
            {
                ChuBv c = ds[i].Chu[0]; double a = c.Goc * Math.PI / 180;
                g[i] = ((Math.Round(c.Goc) % 360) + 360) % 360; u[i] = c.X * Math.Cos(a) + c.Y * Math.Sin(a); w[i] = -c.X * Math.Sin(a) + c.Y * Math.Cos(a);
            }
            int[] tt = Enumerable.Range(0, n).OrderBy(i => g[i]).ThenBy(i => w[i]).ToArray();
            List<double[]> cap = new List<double[]>();
            double caoMax = ds.Count == 0 ? 0 : ds.Max(v => v.Chu[0].Cao);
            for (int p = 0; p < n; p++)
                for (int q = p + 1; q < n && g[tt[q]] == g[tt[p]] && w[tt[q]] - w[tt[p]] <= 2.7 * caoMax; q++)
                {
                    int i = tt[p], j = tt[q]; ChuBv a = ds[i].Chu[0], b = ds[j].Chu[0]; double cao = Math.Min(a.Cao, b.Cao);
                    if (Math.Max(a.Cao, b.Cao) > 1.6 * cao) continue;
                    double hoDoc = w[j] - w[i] - (a.Cao + b.Cao) / 2, hoNgang = Math.Abs(u[i] - u[j]) - (a.Dai + b.Dai) / 2;
                    bool chong = hoDoc > -0.5 * cao && hoDoc <= 1.6 * cao && hoNgang <= -0.4 * Math.Min(a.Dai, b.Dai)
                        // cùng tâm, hoặc thẳng mép: tên của hai dây kế nhau đặt so le thì không phải một vật
                        && (Math.Abs(u[i] - u[j]) <= Math.Max(3 * cao, 0.3 * Math.Min(a.Dai, b.Dai)) || Math.Abs((u[i] - a.Dai / 2) - (u[j] - b.Dai / 2)) <= 1.5 * cao || Math.Abs((u[i] + a.Dai / 2) - (u[j] + b.Dai / 2)) <= 1.5 * cao);
                    bool canhNhau = ds[i].L == Loai.ThietBi && Math.Abs(w[i] - w[j]) < 0.5 * cao && hoNgang <= 1.2 * cao;
                    if (chong || canhNhau) cap.Add(new double[] { chong ? Math.Max(0, hoDoc) : Math.Max(0, hoNgang), i, j });
                }
            int[] nhom = Enumerable.Range(0, n).ToArray();
            foreach (double[] c in cap.OrderBy(x => x[0]))
            {
                int a = nhom[(int)c[1]], b = nhom[(int)c[2]];
                if (a == b) continue;
                if (ds[a].L == Loai.ThietBi && ((ds[a].TuKhoa && ds[b].TuKhoa) || ds[a].O.Keys.Any(k => ds[b].O.ContainsKey(k)))) continue;
                if (ds[a].O.ContainsKey("P") && ds[b].O.ContainsKey("P")) continue;
                foreach (KeyValuePair<string, string> kv in ds[b].O) ds[a].O[kv.Key] = kv.Value;
                ds[a].TuKhoa |= ds[b].TuKhoa; ds[a].Chu.AddRange(ds[b].Chu); ds[a].Con.AddRange(ds[b].Con); ds[a].Ghi.AddRange(ds[b].Ghi);
                for (int i = 0; i < n; i++) if (nhom[i] == b) nhom[i] = a;
            }
            List<Vat> kq = new List<Vat>();
            for (int i = 0; i < n; i++)
            {
                if (nhom[i] != i) continue;
                Vat v = ds[i]; // "200/100A" một mình: côn thu ống nước theo cỡ A của Nhật, không phải AF/AT
                double a = v.Chu[0].Goc * Math.PI / 180;
                v.Chu.Sort((x, y) => (-y.X * Math.Sin(a) + y.Y * Math.Cos(a)).CompareTo(-x.X * Math.Sin(a) + x.Y * Math.Cos(a))); // dòng trên trước
                if (v.L != Loai.ThietBi || v.TuKhoa || (v.O.ContainsKey("AT") && (v.O.ContainsKey("CUC") || v.O.ContainsKey("ICU") || v.O.ContainsKey("AF") && !v.O.ContainsKey("CHEO")))) { kq.Add(v); continue; }
                v.L = Loai.La; kq.Add(v);
            }
            return kq;
        }

        // ---------------------------------------------------------------- cả sơ đồ
        static Action dung; // gọi trong các vòng lặp dài (thời gian tăng gần theo bình phương số nét) để nơi gọi kiểm phím Esc
        public static KqDocSoDo Doc(List<ChuBv> chu, List<NetBv> net, Action kiemDung = null)
        {
            dung = kiemDung ?? delegate { };
            List<Vat> tho = new List<Vat>(); List<string> luuY = new List<string>();
            foreach (ChuBv c in HangCongSuat(chu)) PhanLoai(c, tho, luuY);
            List<double> cao = tho.Where(v => v.L == Loai.ThietBi || v.L == Loai.Cap || v.L == Loai.KW).Select(v => v.Chu[0].Cao).OrderBy(x => x).ToList();
            KqDocSoDo tot = new KqDocSoDo();
            if (cao.Count == 0) { tot.LuuY.Add("Không thấy chữ thiết bị, cáp hay công suất (MCB, 2Cx2,5mm2, 0,1 kW) trong vùng quét."); return tot; }
            double h = cao[cao.Count / 2];
            List<Vat> ds = new List<Vat>();
            foreach (Loai l in new Loai[] { Loai.ThietBi, Loai.Ten }) ds.AddRange(Gom(tho.Where(v => v.L == l).ToList()));
            ds.AddRange(tho.Where(v => v.L != Loai.ThietBi && v.L != Loai.Ten));
            // công suất kVA cạnh chữ máy phát không phải máy biến áp
            foreach (Vat v in ds.Where(x => x.L == Loai.Nguon).ToList())
            {
                List<Vat> canh = ds.Where(t => t != v && Math.Abs(t.Chu[0].X - v.Chu[0].X) + Math.Abs(t.Chu[0].Y - v.Chu[0].Y) < (t.Chu[0].Dai + v.Chu[0].Dai) / 2 + 4 * h).ToList();
                if (canh.Any(t => t.L == Loai.Ten && Regex.IsMatch(Hoa(t.Dong(" ")), @"^(MAY PHAT|MPD|GEN|UPS)"))) ds.Remove(v);
                else if (v.O.ContainsKey("KVA") && canh.Any(t => (t.L == Loai.Ten || t.L == Loai.Nguon) && R_MBA.IsMatch(Hoa(t.Dong(" "))))) v.TuKhoa = true;
            }
            List<NetBv> dai = net.Where(s => Math.Max(Math.Abs(s.X2 - s.X1), Math.Abs(s.Y2 - s.Y1)) > 0.1 * h).ToList();
            // nhánh chạy xuống, sang phải, sang trái, lên: hướng nào đọc được nhiều ô nhất thì lấy
            int diem = 0;
            foreach (int quay in new int[] { 0, -90, 90, 180 })
            {
                // vùng quét không có nét nào mới ghép theo cột chữ; có nét mà không ra lộ thì là bảng tính, mặt bằng
                KqDocSoDo q = MotHuong(ds, dai, h, quay, dai.Count > 0);
                int d = q.Lo.Sum(l => 1 + new string[] { "P", "TB", "AT", "S" }.Count(m => l[m].Length > 0));
                if (d > diem) { diem = d; tot = q; }
            }
            if (tot.Lo.Count == 0) tot.LuuY.Add("Không nhận ra lộ nào: mỗi lộ cần một nét dây có tên phụ tải ở đuôi và ít nhất một trong ba thứ công suất, thiết bị, cáp.");
            if (tot.Lo.Count > 0) tot.LuuY.InsertRange(0, luuY);
            List<string> gon = tot.LuuY.Distinct().ToList(); tot.LuuY.Clear(); tot.LuuY.AddRange(gon);
            return tot;
        }

        static double Ho(double a1, double a2, double x) { return Math.Max(0, Math.Max(a1 - x, x - a2)); }

        /// Khung chữ sau khi quay bản vẽ.
        static void Khung(Vat v, double cs, double sn, int quay)
        {
            v.X1 = v.Y1 = double.MaxValue; v.X2 = v.Y2 = double.MinValue;
            foreach (ChuBv c in v.Chu)
            {
                double x = c.X * cs - c.Y * sn, y = c.X * sn + c.Y * cs, a = (c.Goc + quay) * Math.PI / 180;
                double rx = (Math.Abs(c.Dai * Math.Cos(a)) + Math.Abs(c.Cao * Math.Sin(a))) / 2, ry = (Math.Abs(c.Dai * Math.Sin(a)) + Math.Abs(c.Cao * Math.Cos(a))) / 2;
                v.X1 = Math.Min(v.X1, x - rx); v.X2 = Math.Max(v.X2, x + rx); v.Y1 = Math.Min(v.Y1, y - ry); v.Y2 = Math.Max(v.Y2, y + ry);
            }
        }

        /// Đọc sơ đồ với giả thiết nhánh chạy xuống sau khi quay cả bản vẽ góc quay (độ).
        static KqDocSoDo MotHuong(List<Vat> ds, List<NetBv> net, double h, int quay, bool coNet)
        {
            KqDocSoDo kq = new KqDocSoDo();
            double cs = Math.Round(Math.Cos(quay * Math.PI / 180)), sn = Math.Round(Math.Sin(quay * Math.PI / 180));
            foreach (Vat v in ds) { Khung(v, cs, sn, quay); foreach (Vat c in v.Con) Khung(c, cs, sn, quay); }
            List<Vat> ten = ds.Where(v => v.L == Loai.Ten).ToList(), kw = ds.Where(v => v.L == Loai.KW).ToList();
            List<Ngang> ngang; List<Day> day; List<double[]> gach; Dictionary<Vat, List<Day>> giong = new Dictionary<Vat, List<Day>>();
            if (coNet)
            {
                TachNet(net, h, cs, sn, out ngang, out day, out gach);
                CapGiong(ds.Where(v => v.L == Loai.Cap).ToList(), ngang, day, gach, h, giong, kq.LuuY);
                ten = TachDongTen(ten, day, h); GhepDuoi(day, ten, h);
            }
            else
            {
                ngang = new List<Ngang>(); day = new List<Day>();
                foreach (Vat t in ten) { Day d = new Day(); d.X = t.Xm; d.Duoi = t.Y2; d.Tren = t.Y2; d.Cuoi = t; day.Add(d); }
            }
            List<Day> tai = day.Where(d => d.Cuoi != null).ToList();
            foreach (Day d in tai) { dung(); d.Dau = DauDay(d, ngang, h); }

            // khoảng cách tên tủ tới thanh cái: tên ở ngang hoặc phía trên thì hơn tên ở dưới; dưới quá 6 h, trên quá 14 h thì không phải tên của nó
            Func<Ngang, Vat, double> xaCai = (b, t) =>
            {
                double gx = Math.Max(0, Math.Max(b.X1 - t.X2, t.X1 - b.X2)), gy = Ho(t.Y1, t.Y2, b.Y), g = Math.Sqrt(gx * gx + gy * gy); bool duoi = t.Ym < b.Y - 0.5 * h;
                return g > (duoi ? 6 : 14) * h ? double.MaxValue : g + (duoi ? 10 * h : 0);
            };

            // tên tủ nằm cạnh chỗ dây bị ngắt (ký hiệu tủ) giữa đường: dây đi tiếp xuống tải của tủ đó. Tên gần nhất của một thanh cái là của thanh cái (chỗ ngắt là thiết bị)
            HashSet<Vat> daDung = new HashSet<Vat>(tai.Select(d => d.Cuoi));
            if (coNet)
            {
                List<Vat> tu = ten.Where(t => !daDung.Contains(t) && LaTu(t)).ToList();
                HashSet<Vat> cuaCai = new HashSet<Vat>(tai.Where(d => d.Dau != null).Select(d => d.Dau).Distinct().Select(b => tu.Where(t => xaCai(b, t) < double.MaxValue).OrderBy(t => xaCai(b, t)).FirstOrDefault()).Where(t => t != null));
                foreach (Vat t in tu.Where(t => !cuaCai.Contains(t)))
                {
                    Day d = tai.Where(x => Ho(t.X1, t.X2, x.X) <= 4 * h && t.Ym < x.Tren && t.Ym > x.Duoi && x.Ho.Any(g => g[1] <= t.Y2 + h && g[0] >= t.Y1 - h)).OrderBy(x => Ho(t.X1, t.X2, x.X)).FirstOrDefault();
                    if (d != null) { d.Giua.Add(t); daDung.Add(t); }
                }
            }

            // công suất rời ⇒ tên gần nhất cùng cột; mỗi tên một công suất
            HashSet<Vat> kwXong = new HashSet<Vat>(); Dictionary<Vat, string> suat = new Dictionary<Vat, string>(); Dictionary<Vat, Vat> suatTu = new Dictionary<Vat, Vat>();
            foreach (Vat t in daDung) if (t.O.ContainsKey("P")) suat[t] = t.O["P"];
            List<KeyValuePair<double, Vat[]>> cap = new List<KeyValuePair<double, Vat[]>>();
            foreach (Vat p in kw)
                foreach (Vat t in daDung)
                {
                    double gx = Math.Max(0, Math.Max(t.X1 - p.X2, p.X1 - t.X2)), gy = Math.Max(0, Math.Max(t.Y1 - p.Y2, p.Y1 - t.Y2));
                    if (gx <= 3 * h && gy <= 15 * h) cap.Add(new KeyValuePair<double, Vat[]>(10 * gx + gy + 0.1 * Math.Abs(p.Xm - t.Xm), new Vat[] { p, t }));
                }
            foreach (KeyValuePair<double, Vat[]> c in cap.OrderBy(x => x.Key))
                if (!kwXong.Contains(c.Value[0]) && !suat.ContainsKey(c.Value[1]) && c.Value[0].O.ContainsKey("P")) { kwXong.Add(c.Value[0]); suat[c.Value[1]] = c.Value[0].O["P"]; suatTu[c.Value[1]] = c.Value[0]; }

            if (!coNet) tai = tai.Where(d => suat.ContainsKey(d.Cuoi)).ToList();

            // dây có nghĩa: dây tải xuất phát từ thanh cái, từ máy biến áp hoặc có công suất; và dây vào của các thanh cái đó
            List<Vat> nguon = ds.Where(v => v.L == Loai.Nguon && (v.TuKhoa || v.O.ContainsKey("KVA") && day.Any(d => (d.Cuoi == null || d.Dau == null) && v.Ym > d.Duoi + (d.Tren - d.Duoi) / 2 && Ho(v.X1, v.X2, d.X) <= 4 * h && Ho(v.Y1, v.Y2, d.Tren) <= 6 * h && DauDay(d, ngang, h) == null))).ToList();
            List<double> kva = nguon.Select(KvaCua).Where(x => x >= 10).Distinct().ToList();
            if (kva.Count > 0) kq.SBa = kva.Max();
            if (kva.Count > 1) kq.LuuY.Add("Có " + kva.Count + " công suất máy biến áp trên bản vẽ (" + string.Join(", ", kva.Select(x => Viet(x)).ToArray()) + " kVA), lấy số lớn nhất.");
            if (kva.Count > 0 && !nguon.Any(v => v.TuKhoa && KvaCua(v) == kq.SBa)) kq.LuuY.Add("\"" + nguon.First(v => KvaCua(v) == kq.SBa).Dong(" ") + "\": không có chữ máy biến áp, đang lấy " + Viet(kq.SBa) + " kVA làm công suất máy biến áp; nếu là công suất tải thì xoá ô Công suất máy biến áp.");
            foreach (Vat v in ds.Where(x => x.L == Loai.Nguon && !nguon.Contains(x))) kq.LuuY.AddRange(v.Ghi.Select(g => g + "."));
            List<Day> chinh = tai.Where(d => d.Dau != null || suat.ContainsKey(d.Cuoi) || GanNguon(d, nguon, h) || giong.Values.Any(g => g.Contains(d))).ToList();
            Dictionary<Ngang, Day> vao = new Dictionary<Ngang, Day>();
            Stack<Ngang> cho = new Stack<Ngang>(chinh.Where(d => d.Dau != null).Select(d => d.Dau).Distinct());
            while (cho.Count > 0)
            {
                Ngang b = cho.Pop(); dung();
                if (vao.ContainsKey(b)) continue;
                Day d = day.Where(x => x.Cuoi == null && x.Tren > b.Y + h && x.Duoi <= b.Y + 0.6 * h && x.Duoi >= b.Y - 60 * h && x.X >= b.X1 - 0.5 * h && x.X <= b.X2 + 0.5 * h)
                    .OrderBy(x => GanNguon(x, nguon, h) ? 0 : 1).ThenByDescending(x => x.Tren - b.Y).FirstOrDefault();
                vao[b] = d;
                if (d == null) continue;
                if (d.Dau == null) d.Dau = DauDay(d, ngang, h);
                if (d.Dau != null) cho.Push(d.Dau);
            }
            List<Day> dayVao = vao.Values.Where(d => d != null).Distinct().ToList();

            // gắn thiết bị, cáp, chiều dài vào dây
            List<Vat> mon = ds.Where(v => v.L == Loai.ThietBi || (v.L == Loai.Cap && !giong.ContainsKey(v)) || v.L == Loai.Dai || (v.L == Loai.KW && !kwXong.Contains(v))).ToList(), thua = new List<Vat>();
            // dây không tên nối vào cùng thanh cái: chữ cạnh nó là của nó, không gán cho lộ kế bên
            List<Day> khac = day.Where(x => x.Cuoi == null && !dayVao.Contains(x) && vao.Keys.Any(b => x.X >= b.X1 - 0.5 * h && x.X <= b.X2 + 0.5 * h && (Math.Abs(x.Duoi - b.Y) <= 0.6 * h || Math.Abs(x.Tren - b.Y) <= 0.6 * h))).ToList();
            foreach (Loai l in new Loai[] { Loai.ThietBi, Loai.Cap, Loai.Dai, Loai.KW }) Gan(mon.Where(v => v.L == l).ToList(), chinh.Union(dayVao).Union(khac).ToList(), h, coNet, thua, kq.LuuY);
            foreach (Day d in khac) thua.AddRange(d.Mon);
            foreach (KeyValuePair<Vat, List<Day>> g in giong) foreach (Day d in g.Value) d.Mon.Add(g.Key);

            // lộ điện: dây có thiết bị đủ dòng định mức, có cả cáp lẫn công suất, cáp từ máy biến áp, hoặc chung thanh cái với dây như vậy.
            // Chỉ có công suất (đèn trong bảng ký hiệu) hay chỉ có cáp (trục báo cháy) thì không phải.
            Func<Day, bool> coTb = d => d.Mon.Any(m => m.L == Loai.ThietBi && m.O.ContainsKey("AT")), coCap = d => d.Mon.Any(m => m.L == Loai.Cap && m.O.ContainsKey("S")), coP = d => d.Cuoi != null && (suat.ContainsKey(d.Cuoi) || d.Giua.Any(g => suat.ContainsKey(g)));
            Func<Day, bool> manh = d => coTb(d) || coCap(d) && (coP(d) || GanNguon(d, nguon, h));
            HashSet<Ngang> caiDien = new HashSet<Ngang>(chinh.Where(d => d.Dau != null && manh(d)).Select(d => d.Dau).Concat(vao.Where(x => x.Value != null && manh(x.Value)).Select(x => x.Key)));
            List<Day> lo = new List<Day>(); List<string> duPhong = new List<string>(), trong = new List<string>();
            foreach (Day d in chinh)
            {
                string t = d.Cuoi.Dong(" ");
                bool nhan = manh(d) || d.Dau != null && caiDien.Contains(d.Dau) && (coCap(d) || coP(d));
                if (R_DU_PHONG.IsMatch(ChuVn.BoDau(t).ToUpperInvariant())) { if (nhan) duPhong.Add(t); }
                else if (nhan) lo.Add(d);
                else if (LaTu(d.Cuoi) || d.Dau != null && caiDien.Contains(d.Dau)) trong.Add(t);
            }
            if (duPhong.Count > 0) kq.LuuY.Add("Bỏ qua " + duPhong.Count + " lộ dự phòng: " + Ke(duPhong) + ".");
            if (trong.Count > 0) kq.LuuY.Add(Ke(trong) + ": không đọc được công suất, dòng của thiết bị, cỡ cáp nào trên sơ đồ, bỏ qua; là lộ thật thì gõ tay.");
            if (lo.Count == 0) return kq;
            List<string> la = ds.Where(v => v.L == Loai.La).Concat(ten.Where(v => !daDung.Contains(v)))
                .Where(v => v.Chu.Any(c => R_GIONG.IsMatch(Hoa(c.Chu))) && chinh.Any(d => Ho(v.X1, v.X2, d.X) <= 8 * h && v.Ym < d.Tren + h && v.Ym > d.Duoi - h)).Select(v => v.Dong(" ")).ToList();
            if (la.Count > 0) kq.LuuY.Add(Ke(la) + ": giống chữ thiết bị, cáp mà không đọc được, xem lại lộ cạnh đó.");

            // tên thanh cái: tên tủ gần nhất; ưu tiên tên ở ngang hoặc phía trên thanh cái
            List<Ngang> cai = lo.Where(d => d.Dau != null).Select(d => d.Dau).Distinct().ToList();
            for (int i = 0; i < cai.Count; i++) { Day d; if (vao.TryGetValue(cai[i], out d) && d != null && d.Dau != null && !cai.Contains(d.Dau)) cai.Add(d.Dau); }
            List<KeyValuePair<double, object[]>> ung = new List<KeyValuePair<double, object[]>>();
            foreach (Ngang b in cai)
                foreach (Vat t in ten.Where(t => !daDung.Contains(t) && LaTu(t)))
                {
                    double g = xaCai(b, t);
                    if (g < double.MaxValue) ung.Add(new KeyValuePair<double, object[]>(g, new object[] { b, t }));
                }
            foreach (KeyValuePair<double, object[]> c in ung.OrderBy(x => x.Key))
            {
                Ngang b = (Ngang)c.Value[0]; Vat t = (Vat)c.Value[1];
                if (b.Ten == null && !daDung.Contains(t)) { b.Ten = t; daDung.Add(t); }
            }
            // hai sơ đồ cùng ghi một tên tủ: thêm số để lộ con không lẫn sang tủ kia
            HashSet<string> tenCai = new HashSet<string>();
            foreach (Ngang b in cai.Where(b => b.Ten != null).OrderByDescending(b => b.Y).ThenBy(b => b.X1))
            {
                string goc = TenCai(b), t = goc; int i = 2;
                while (!tenCai.Add(BangDien.KhoaTen(t))) t = goc + " " + i++;
                if (t != goc) { b.TenTam = t; kq.LuuY.Add("Có nhiều tủ tên \"" + goc + "\": đổi một tủ thành \"" + t + "\"."); }
            }
            int stt = 0;
            foreach (Ngang b in cai.Where(b => b.Ten == null))
            {
                // thanh cái có thiết bị hoặc cáp ở dây vào và cấp từ hai lộ là một tủ thật; không thì chỉ là chỗ rẽ nhánh
                List<Vat> tren = vao.ContainsKey(b) && vao[b] != null ? vao[b].Mon.Where(m => (m.L == Loai.ThietBi || m.O.ContainsKey("S")) && m.Ym > b.Y - h).ToList() : new List<Vat>();
                if (lo.Count(d => d.Dau == b) < 2) thua.AddRange(tren);
                else if (tren.Count > 0)
                {
                    b.TenTam = "TỦ ĐIỆN " + ++stt;
                    kq.LuuY.Add("Không thấy tên tủ cạnh thanh cái của " + string.Join(", ", lo.Where(d => d.Dau == b).Select(d => TachTen(d.Cuoi)[0]).ToArray()) + ": đặt tạm là " + b.TenTam + ".");
                }
            }

            // xuất lộ: lộ vào của từng tủ rồi tới các lộ của tủ đó, từ trái sang
            HashSet<string> tuDaCo = new HashSet<string>();
            string tuChung = "";
            if (!coNet)
            {
                List<Vat> t = ten.Where(v => LaTu(v) && !tai.Any(d => d.Cuoi == v)).ToList();
                if (t.Count == 1) tuChung = TachTen(t[0])[0];
                kq.LuuY.Add("Không thấy nét dây nối tới tên phụ tải: ghép theo cột chữ, xem lại ô Từ" + (t.Count == 1 ? "." : " (đang để trống)."));
            }
            foreach (Ngang b in cai.Where(b => TenCai(b) != null).OrderByDescending(b => b.Y).ThenBy(b => b.X1))
            {
                Day d = vao.ContainsKey(b) ? vao[b] : null;
                if (d == null) continue;
                thua.AddRange(d.Mon.Where(x => x.Ym <= b.Y - h)); // chữ dưới thanh cái không phải của dây vào
                string tren; List<Day> qua = new List<Day>(); Ngang tu = CaiTren(d, vao, nguon, ten, daDung, h, out tren, qua, kq.LuuY);
                List<Vat> m = qua.SelectMany(x => x.Mon).Distinct().Where(x => x.Ym > b.Y - h && (tu == null || x.Ym < tu.Y + h)).OrderByDescending(x => x.Ym).ToList();
                if (tren.Length == 0 && m.Count == 0) continue;
                Vat tb = m.FirstOrDefault(x => x.L == Loai.ThietBi);
                double dau = tu != null ? tu.Y : qua[qua.Count - 1].Tren;
                bool cuoi = tb != null && !(dau - tb.Ym < (tb.Ym - b.Y) * (tu != null ? 1 : 0.5)); // gần tủ cấp, gần đầu dây hơn ⇒ đặt ở đầu dây
                string[] tn = b.Ten == null ? new string[] { b.TenTam, "" } : TachTen(b.Ten); tn[0] = TenCai(b);
                TaoLo(kq, tren, tn, m, null, cuoi);
                if (b.Ten != null && b.TenTam != null) kq.Lo[kq.Lo.Count - 1].DenGoc = TachTen(b.Ten)[0];
                tuDaCo.Add(BangDien.KhoaTen(tn[0]));
            }
            foreach (Day d in lo.OrderByDescending(d => d.Dau == null ? double.MinValue : d.Dau.Y).ThenBy(d => d.X))
            {
                string tu = tuChung;
                if (coNet) { CaiTren(d, vao, nguon, ten, daDung, h, out tu, new List<Day>(), kq.LuuY); if (tu.Length == 0) kq.LuuY.Add(TachTen(d.Cuoi)[0] + ": không thấy tủ cấp điện, ô Từ để trống."); }
                double tren = double.MaxValue;
                foreach (Vat nut in d.Giua.OrderByDescending(g => g.Ym).Concat(new Vat[] { d.Cuoi }))
                {
                    double duoi = nut == d.Cuoi ? double.MinValue : nut.Ym; string p;
                    string[] tn = TachTen(nut); suat.TryGetValue(nut, out p);
                    kq.LuuY.AddRange(nut.Ghi); if (suatTu.ContainsKey(nut)) kq.LuuY.AddRange(suatTu[nut].Ghi);
                    if (nut == d.Cuoi && tn[1].Length == 0) tn[1] = TenTrongBang(d, ds, ten, daDung, h);
                    List<Vat> m = d.Mon.Where(x => x.Ym < tren && x.Ym >= duoi).OrderByDescending(x => x.Ym).ToList();
                    LoDien cu = tuDaCo.Contains(BangDien.KhoaTen(tn[0])) ? kq.Lo.FirstOrDefault(l => BangDien.KhoaTen(l["DEN"]) == BangDien.KhoaTen(tn[0])) : null;
                    if (cu != null) NhapLoVao(kq, cu, tu, tn, m, p); else TaoLo(kq, tu, tn, m, p, false);
                    tu = tn[0]; tren = duoi;
                }
            }
            // hai lộ trùng tên: thêm số, ghi lại tên gốc cho lần quét sau
            HashSet<string> co = new HashSet<string>(); List<string> doi = new List<string>();
            foreach (LoDien l in kq.Lo)
            {
                string goc = l["DEN"]; int i = 2;
                while (!co.Add(BangDien.KhoaTen(l["DEN"]))) l["DEN"] = goc + " " + i++;
                if (l["DEN"] != goc) { doi.Add(l["DEN"]); if (l.DenGoc.Length == 0) l.DenGoc = goc; }
            }
            if (doi.Count > 0) kq.LuuY.Add("Có lộ trùng tên, đã thêm số: " + Ke(doi) + ".");
            List<string> roi = thua.Where(v => v.L == Loai.ThietBi || v.L == Loai.KW || v.O.ContainsKey("S")).Select(v => v.Dong(" ")).ToList();
            if (roi.Count > 0) kq.LuuY.Add(Ke(roi) + ": không gắn được vào lộ nào.");
            return kq;
        }

        /// "a", "b", "c" và 5 chữ khác.
        static string Ke(List<string> ds)
        {
            string[] d = ds.Distinct().ToArray();
            return string.Join(", ", d.Take(12).Select(x => "\"" + x + "\"").ToArray()) + (d.Length > 12 ? " và " + (d.Length - 12) + " chữ khác" : "");
        }

        /// Cáp ghi trên một đường gióng ngang cắt qua nhiều dây, gạch chéo ở dây nào là cáp của dây đó. Đường gióng bị lấy ra khỏi danh sách thanh cái.
        static void CapGiong(List<Vat> cap, List<Ngang> ngang, List<Day> day, List<double[]> gach, double h, Dictionary<Vat, List<Day>> giong, List<string> luuY)
        {
            Dictionary<Ngang, List<Day>> cat = new Dictionary<Ngang, List<Day>>(), coGach = new Dictionary<Ngang, List<Day>>(); HashSet<Ngang> boDi = new HashSet<Ngang>(); List<string> moHo = new List<string>();
            foreach (Vat v in cap)
            {
                if (v.X2 - v.X1 <= v.Y2 - v.Y1) continue; // chữ chạy dọc theo dây: của chính dây đó
                Ngang chon = null; double nho = double.MaxValue; bool chonGach = false; dung();
                foreach (Ngang b in ngang)
                {
                    bool tren = v.Xm >= b.X1 && v.Xm <= b.X2, canh = Ho(v.X1, v.X2, b.X1) + Ho(v.Y1, v.Y2, b.Y) < 1.5 * h && b.X2 > v.X2 || Ho(v.X1, v.X2, b.X2) + Ho(v.Y1, v.Y2, b.Y) < 1.5 * h && b.X1 < v.X1;
                    double g = Ho(v.Y1, v.Y2, b.Y);
                    if (!(tren || canh) || g > 2 * h) continue;
                    if (!cat.ContainsKey(b))
                    {
                        cat[b] = day.Where(d => d.X >= b.X1 - 0.6 * h && d.X <= b.X2 + 0.6 * h && b.Y < d.Tren + 0.6 * h && b.Y > d.Duoi + 0.5 * h).ToList();
                        coGach[b] = cat[b].Where(d => gach.Any(t => Math.Abs(t[0] - d.X) <= 0.6 * h && Math.Abs(t[1] - b.Y) <= 0.6 * h)).ToList();
                    }
                    bool ng = coGach[b].Count > 0;
                    // không gạch chéo: phải là nét kẻ riêng cho dòng chữ (bắt đầu từ chữ), không phải khung tủ hay thanh cái đi ngang qua
                    if (!ng && (cat[b].Count == 0 || g > 1.2 * h || !(Math.Abs(b.X1 - v.X1) <= 3 * h || Math.Abs(b.X2 - v.X2) <= 3 * h || canh) || cat[b].Any(d => Math.Abs(d.Tren - b.Y) <= 0.6 * h))) continue;
                    if (chon != null && (chonGach && !ng || chonGach == ng && g >= nho)) continue;
                    chon = b; nho = g; chonGach = ng;
                }
                if (chon == null) continue;
                boDi.Add(chon); giong[v] = chonGach ? coGach[chon] : cat[chon].Count == 1 ? cat[chon] : new List<Day>();
                if (giong[v].Count == 0) moHo.Add(v.Dong(" "));
            }
            ngang.RemoveAll(b => boDi.Contains(b));
            if (moHo.Count > 0) luuY.Add(Ke(moHo) + ": đường gióng cáp cắt nhiều dây mà không có gạch chéo, không biết của lộ nào, bỏ qua.");
        }

        /// Hàng tên trong bảng phụ tải: chữ cùng cột với dây ở hàng "TÊN PHỤ TẢI".
        static string TenTrongBang(Day d, List<Vat> ds, List<Vat> ten, HashSet<Vat> daDung, double h)
        {
            foreach (Vat hang in ds.Where(v => v.L == Loai.HangTen && v.Ym < d.Duoi && v.Ym > d.Duoi - 40 * h && v.X2 < d.X))
            {
                Vat t = ten.FirstOrDefault(v => !daDung.Contains(v) && v.X1 <= d.X && v.X2 >= d.X && Ho(v.Y1, v.Y2, hang.Ym) <= h);
                if (t != null) return t.Dong(" ");
            }
            return "";
        }

        /// Các dòng tên sát nhau của những dây khác nhau (sơ đồ ngang, hàng dày) đã bị gom làm một: trả mỗi dây một tên.
        static List<Vat> TachDongTen(List<Vat> ten, List<Day> day, double h)
        {
            List<Vat> kq = new List<Vat>();
            foreach (Vat v in ten)
            {
                double rong = v.X2 - v.X1, cao = v.Chu[0].Cao;
                List<Vat> dau = new List<Vat>(); Func<Vat, Day, bool> dungDuoi = (c, d) => Math.Abs(d.X - c.Xm) <= 0.8 * c.Chu[0].Cao && d.Duoi - c.Y2 <= 6 * h && c.Ym < d.Duoi + h; // dòng đứng ngay cuối dây
                if (v.Con.Count > 1 && Math.Abs(rong - cao) > 0.1 * cao)
                {
                    // vị trí dòng theo chiều ngang của khung nhìn: chỉ khác nhau khi chữ chạy dọc theo dây
                    if (v.Con.All(c => Math.Abs(c.X2 - c.X1 - c.Chu[0].Cao) < 0.1 * c.Chu[0].Cao))
                        dau = v.Con.Where(c => day.Any(d => dungDuoi(c, d))).ToList();
                }
                // các dòng của cùng một dây (mã trên dây, tên dưới dây) là một tên
                List<IGrouping<Day, Vat>> theo = dau.GroupBy(c => day.Where(d => dungDuoi(c, d)).OrderBy(d => Math.Abs(d.X - c.Xm)).First()).ToList();
                if (theo.Count < 2) { kq.Add(v); continue; }
                foreach (IGrouping<Day, Vat> n in theo)
                {
                    Vat m = new Vat(); m.X1 = n.Min(c => c.X1); m.X2 = n.Max(c => c.X2); m.Y1 = n.Min(c => c.Y1); m.Y2 = n.Max(c => c.Y2); m.Ghi.AddRange(v.Ghi); kq.Add(m);
                    foreach (Vat c in n) { m.Chu.AddRange(c.Chu); foreach (KeyValuePair<string, string> kv in c.O) m.O[kv.Key] = kv.Value; }
                }
                foreach (Vat c in v.Con.Where(c => !dau.Contains(c)))
                {
                    Vat m = kq.Skip(kq.Count - theo.Count).OrderBy(x => Math.Abs(x.Xm - c.Xm)).First();
                    m.Chu.AddRange(c.Chu); m.X1 = Math.Min(m.X1, c.X1); m.X2 = Math.Max(m.X2, c.X2); m.Y1 = Math.Min(m.Y1, c.Y1); m.Y2 = Math.Max(m.Y2, c.Y2);
                    foreach (KeyValuePair<string, string> kv in c.O) if (!m.O.ContainsKey(kv.Key)) m.O[kv.Key] = kv.Value;
                }
                foreach (Vat m in kq.Skip(kq.Count - theo.Count)) m.Chu.Sort((x, y) => v.Chu.IndexOf(x).CompareTo(v.Chu.IndexOf(y)));
            }
            return kq;
        }

        /// Tách nét ngang, nét dọc (sau khi quay), nối các khúc dây bị ký hiệu thiết bị ngắt, bỏ khung chữ nhật.
        static void TachNet(List<NetBv> net, double h, double cs, double sn, out List<Ngang> ngang, out List<Day> day, out List<double[]> gach)
        {
            List<double[]> hz = new List<double[]>(), vt = new List<double[]>(); // {toạ độ chung, từ, đến}
            gach = new List<double[]>(); // tâm các gạch chéo ngắn
            foreach (NetBv s in net)
            {
                double x1 = s.X1 * cs - s.Y1 * sn, y1 = s.X1 * sn + s.Y1 * cs, x2 = s.X2 * cs - s.Y2 * sn, y2 = s.X2 * sn + s.Y2 * cs, dx = Math.Abs(x1 - x2), dy = Math.Abs(y1 - y2);
                if (dy <= 0.02 * dx) hz.Add(new double[] { (y1 + y2) / 2, Math.Min(x1, x2), Math.Max(x1, x2) });
                else if (dx <= 0.02 * dy) vt.Add(new double[] { (x1 + x2) / 2, Math.Min(y1, y2), Math.Max(y1, y2) });
                else if (Math.Max(dx, dy) <= 4 * h && Math.Min(dx, dy) >= 0.25 * Math.Max(dx, dy)) gach.Add(new double[] { (x1 + x2) / 2, (y1 + y2) / 2 });
            }
            ngang = new List<Ngang>();
            foreach (List<double[]> n in Nhom(hz, 0.2 * h))
            {
                Ngang b = null; dung();
                foreach (double[] s in n.OrderBy(s => s[1]))
                {
                    if (b != null && s[1] <= b.X2 + h) { b.X2 = Math.Max(b.X2, s[2]); continue; }
                    b = new Ngang(); b.Y = s[0]; b.X1 = s[1]; b.X2 = s[2]; ngang.Add(b);
                }
            }
            ngang = ngang.Where(b => b.X2 - b.X1 >= 3 * h).OrderBy(b => b.Y).ToList();
            // hộp ATS, thanh cái vẽ hai nét: hai cạnh ngang cùng bề rộng là một, dây vào nằm ở cạnh trên
            foreach (Ngang b in ngang) { dung(); b.Tren = ngang.FirstOrDefault(c => c.Y > b.Y && c.Y - b.Y <= 8 * h && Math.Abs(c.X1 - b.X1) <= 0.3 * h && Math.Abs(c.X2 - b.X2) <= 0.3 * h); }
            List<Ngang> ng = ngang;
            day = new List<Day>();
            foreach (List<double[]> n in Nhom(vt, 0.3 * h))
            {
                Day d = null;
                foreach (double[] s in n.OrderByDescending(s => s[2]))
                {
                    dung();
                    if (d != null && s[2] >= d.Duoi - 6 * h)
                    {
                        // có thanh cái giữa hai khúc: hai dây khác nhau
                        double duoi = d.Duoi, tren = s[2];
                        if (tren > duoi + 0.3 * h || !ng.Any(b => b.X2 - b.X1 >= 4 * h && b.X1 < s[0] - h && b.X2 > s[0] + h && b.Y <= duoi + 0.3 * h && b.Y >= tren - 0.3 * h))
                        {
                            if (duoi - tren >= 0.5 * h) d.Ho.Add(new double[] { duoi, tren });
                            d.Duoi = Math.Min(duoi, s[1]); continue;
                        }
                    }
                    d = new Day(); d.X = s[0]; d.Tren = s[2]; d.Duoi = s[1]; day.Add(d);
                }
            }
            // cạnh khung chữ nhật: hai đầu đều ở đầu mút một nét ngang
            Func<Day, double, bool> goc = (d, y) => { dung(); return ng.Any(b => Math.Abs(b.Y - y) <= 0.5 * h && (Math.Abs(b.X1 - d.X) <= 0.5 * h || Math.Abs(b.X2 - d.X) <= 0.5 * h)); };
            day = day.Where(d => d.Tren - d.Duoi >= 4 * h && !(d.Ho.Count == 0 && goc(d, d.Tren) && goc(d, d.Duoi))).ToList();
            // bảng kẻ ô: từ ba nét ngang cùng bề rộng, nét dọc có hai đầu nằm trên các nét đó là vạch cột, không phải dây
            Func<Ngang, Ngang, bool> cung = (a, b) => Math.Abs(a.X1 - b.X1) <= 0.5 * h && Math.Abs(a.X2 - b.X2) <= 0.5 * h;
            List<Ngang> hang = ng.Where(b => { dung(); return ng.Count(c => cung(b, c)) >= 3; }).ToList();
            day = day.Where(d => { dung(); return !(d.Ho.Count == 0 && hang.Any(b => Math.Abs(b.Y - d.Tren) <= 0.3 * h && b.X1 <= d.X + 0.5 * h && b.X2 >= d.X - 0.5 * h && hang.Any(c => c != b && cung(b, c) && Math.Abs(c.Y - d.Duoi) <= 0.3 * h))); }).ToList();
        }

        static List<List<double[]>> Nhom(List<double[]> ds, double tol)
        {
            List<List<double[]>> kq = new List<List<double[]>>();
            foreach (double[] s in ds.OrderBy(s => s[0]))
            {
                if (kq.Count == 0 || s[0] - kq[kq.Count - 1][0][0] > tol) kq.Add(new List<double[]>());
                kq[kq.Count - 1].Add(s);
            }
            return kq;
        }

        /// Tên phụ tải ở đuôi dây: ngay dưới đầu dây hoặc cạnh ký hiệu ở đầu dây. Cặp gần nhất trước, một dây một tên.
        /// Tên dài phủ qua dây kế bên nên phải so theo điểm neo; người vẽ neo tên cùng một kiểu (giữa, mép trái, mép phải): thử cả ba, lấy kiểu khớp nhất.
        static void GhepDuoi(List<Day> day, List<Vat> ten, double h)
        {
            Dictionary<Day, Vat> tot = null; double diem = double.MaxValue;
            foreach (Func<Vat, double> neo in new Func<Vat, double>[] { t => t.Xm, t => t.X1, t => t.X2 })
            {
                List<KeyValuePair<double, object[]>> c = new List<KeyValuePair<double, object[]>>();
                foreach (Day d in day)
                {
                    dung();
                    foreach (Vat t in ten)
                    {
                        double gx = Ho(t.X1, t.X2, d.X), gy = d.Duoi - t.Y2;
                        if (gx <= 3 * h && gy <= 6 * h && t.Ym < d.Duoi + h && t.Y1 > d.Duoi - 40 * h) c.Add(new KeyValuePair<double, object[]>(Math.Max(0, gy) + 3 * gx + Math.Abs(neo(t) - d.X), new object[] { d, t }));
                    }
                }
                Dictionary<Day, Vat> g = new Dictionary<Day, Vat>(); HashSet<Vat> xong = new HashSet<Vat>(); double tong = 0;
                foreach (KeyValuePair<double, object[]> x in c.OrderBy(x => x.Key))
                {
                    Day d = (Day)x.Value[0]; Vat t = (Vat)x.Value[1];
                    if (!g.ContainsKey(d) && xong.Add(t)) { g[d] = t; tong += x.Key; }
                }
                tong -= g.Count * 40 * h;
                if (tong < diem) { diem = tong; tot = g; }
            }
            foreach (KeyValuePair<Day, Vat> x in tot) x.Key.Cuoi = x.Value;
        }

        /// Thanh cái mà đầu trên của dây chạm vào, hoặc nằm ngay trên ký hiệu thiết bị ở đầu dây.
        static Ngang DauDay(Day d, List<Ngang> ngang, double h)
        {
            Ngang n = ngang.Where(b => b.X1 <= d.X + 0.5 * h && b.X2 >= d.X - 0.5 * h && b.Y >= d.Tren - 0.5 * h && b.Y <= d.Tren + 6 * h).OrderBy(b => Math.Abs(b.Y - d.Tren)).FirstOrDefault();
            return n != null && n.Tren != null ? n.Tren : n;
        }

        static bool GanNguon(Day d, List<Vat> nguon, double h) { return nguon.Any(v => v.Ym > d.Duoi + (d.Tren - d.Duoi) / 2 && Ho(v.X1, v.X2, d.X) <= 8 * h && Ho(v.Y1, v.Y2, d.Tren) <= 12 * h); }
        static string TenCai(Ngang b) { return b.TenTam ?? (b.Ten != null ? TachTen(b.Ten)[0] : null); }

        /// Lần từ đầu trên của dây lên tới tủ có tên hoặc máy biến áp. Trả thanh cái gần nhất phía trên có tên (null: không có), ten = tên tủ / "TBA" / "".
        static Ngang CaiTren(Day d, Dictionary<Ngang, Day> vao, List<Vat> nguon, List<Vat> chuTen, HashSet<Vat> daDung, double h, out string ten, List<Day> qua, List<string> luuY)
        {
            ten = "";
            for (int i = 0; i < 20 && d != null; i++)
            {
                qua.Add(d);
                if (d.Dau != null && TenCai(d.Dau) != null) { ten = TenCai(d.Dau); return d.Dau; }
                if (GanNguon(d, nguon, h)) { ten = "TBA"; return null; }
                Day cho = d;
                if (d.Dau == null)
                {
                    // chữ ở đầu dây: "TỪ TỦ ĐIỆN TỔNG", "TỦ ĐIỆN TỔNG"
                    Vat t = chuTen.Where(v => !daDung.Contains(v) && Ho(v.X1, v.X2, cho.X) <= 3 * h && Ho(v.Y1, v.Y2, cho.Tren) <= 4 * h && v.Ym > cho.Tren - 2 * h)
                        .OrderBy(v => Ho(v.X1, v.X2, cho.X) + Ho(v.Y1, v.Y2, cho.Tren)).FirstOrDefault(v => LaTu(v) || R_TUTU.IsMatch(v.Dong(" ")));
                    if (t != null) { string s = R_TUTU.Replace(t.Dong(" "), ""); Match m = R_MA_TU.Match(s); ten = m.Success ? m.Value.Replace(" ", "") : s;
                        if (!m.Success && Regex.IsMatch(s, @"\.{2,}|…|_{2,}")) { ten = ""; luuY.Add("\"" + t.Dong(" ") + "\": bản vẽ để trống tên tủ cấp điện."); } }
                    return null;
                }
                Day len; d = vao.TryGetValue(d.Dau, out len) && len != d ? len : null;
            }
            return null;
        }
        static readonly Regex R_TUTU = new Regex(@"^\W*(nguồn\s+)?(điện\s+)?(cáp\s+)?(cấp\s+)?(lấy\s+|đến\s+)?(từ|from)\s+", RegexOptions.IgnoreCase);

        static bool LaTu(Vat v)
        {
            return v.Chu.Any(c => R_TU.IsMatch(ChuVn.BoDau(c.Chu).ToUpperInvariant()) && !Regex.IsMatch(c.Chu, @"^\W*từ\s", RegexOptions.IgnoreCase));
        }

        /// {DEN, TEN}: mã ở dòng đầu (hoặc trong ngoặc, hoặc mã tủ trong tên) ⇒ DEN, phần còn lại ⇒ TEN; không có mã ⇒ cả hai là tên.
        static string[] TachTen(Vat v)
        {
            List<string> dong = v.Chu.Select(c => c.Chu.Trim()).ToList(); string du = string.Join(" ", dong.ToArray());
            // cả một dòng là mã tủ, mã lộ của tủ ("DB-FA", "MSB-2 /EX") thì chắc hơn chữ hoa bất kỳ
            int ma = dong.FindIndex(x => { Match q = R_MA_TU.Match(x); return q.Success && q.Length == x.Trim('(', ')', ' ', ':').Length; });
            if (ma >= 0) { string m = R_MA_TU.Match(dong[ma]).Value.Replace(" ", ""); dong.RemoveAt(ma); return new string[] { m, string.Join(" ", dong.ToArray()) }; }
            for (int i = 0; i < dong.Count; i++)
            {
                Match m = R_MA.Match(dong[i]);
                if (!m.Success || (i > 0 && dong[i][0] != '(') || m.Groups[1].Length < 2) continue;
                dong.RemoveAt(i); return new string[] { m.Groups[1].Value, string.Join(" ", dong.ToArray()) };
            }
            Match n = R_MA_TEN.Match(du);
            if (n.Success && n.Groups[1].Length > 1) return new string[] { n.Groups[1].Value, n.Groups[2].Value };
            if (LaTu(v) && (n = R_MA_TU.Match(du)).Success) return new string[] { n.Value.Replace(" ", ""), du };
            return new string[] { du, du };
        }

        /// Gắn mỗi vật vào dây gần nhất. Người vẽ đặt chữ cùng một phía của dây: khi "gần nhất" dồn hai vật vào một dây thì thử chỉ bên trái, chỉ bên phải.
        /// Số chữ dồn bằng nhau thì lấy cách mà chữ cách dây đều nhất; vẫn không phân biệt được thì theo dây gần nhất và báo.
        static void Gan(List<Vat> mon, List<Day> day, double h, bool coNet, List<Vat> thua, List<string> luuY)
        {
            int[] phatK = new int[3]; double[] lech = new double[3]; Day[][] ganK = new Day[3][]; double[][] xaK = new double[3][];
            for (int kieu = 0; kieu < 3; kieu++)
            {
                Day[] g = ganK[kieu] = new Day[mon.Count]; double[] kc = xaK[kieu] = new double[mon.Count]; int phat = 0;
                for (int i = 0; i < mon.Count; i++)
                {
                    Vat v = mon[i]; double xa = (v.L == Loai.Cap ? 12 : 8) * h, duoi = v.L == Loai.Dai || v.L == Loai.KW ? 15 * h : h, nho = double.MaxValue; dung();
                    foreach (Day d in day)
                    {
                        if (kieu == 1 && v.Xm < d.X - 0.5 * h || kieu == 2 && v.Xm > d.X + 0.5 * h) continue;
                        double gx = Ho(v.X1, v.X2, d.X); if (gx <= 0) gx = 0.01 * Math.Abs(v.Xm - d.X);
                        // không có nét: dây tưởng tượng chạy lên vô hạn, vật thấp nhất trước
                        double gy = coNet ? Math.Max(0, v.Ym - d.Tren) : v.Ym > d.Duoi ? 0.05 * (v.Ym - d.Duoi) : 0;
                        // bảng phụ tải dưới sơ đồ: ô thiết bị, cáp thẳng cột với dây
                        bool trongBang = coNet && d.Cuoi != null && v.Ym < d.Duoi - duoi && v.Ym > d.Duoi - 25 * h && v.X1 <= d.X && v.X2 >= d.X;
                        if (trongBang) gy = 0.5 * (d.Duoi - v.Ym);
                        else if (gx > xa || v.Ym < d.Duoi - duoi || (coNet && gy > h)) continue;
                        if (gx + gy < nho) { nho = gx + gy; g[i] = d; kc[i] = Ho(v.X1, v.X2, d.X); }
                    }
                    if (g[i] == null) phat++;
                }
                if (mon.Count > 0 && mon[0].L == Loai.ThietBi) phat += g.Where(d => d != null).GroupBy(d => d).Sum(x => x.Count() - 1);
                else if (mon.Count > 0 && mon[0].L == Loai.Cap) phat += Enumerable.Range(0, g.Length).Where(i => g[i] != null && mon[i].O.ContainsKey("S")).GroupBy(i => g[i]).Sum(x => x.Count() - 1);
                double[] co = Enumerable.Range(0, g.Length).Where(i => g[i] != null && ganK[0][i] != null && ganK[0][i].Cuoi != null).Select(i => kc[i]).ToArray(); // thiết bị ở dây vào hay đặt kiểu khác các lộ
                phatK[kieu] = phat; lech[kieu] = co.Length == 0 ? 0 : co.Max() - co.Min();
            }
            int chon = 0;
            for (int kieu = 1; kieu < 3; kieu++) if (phatK[kieu] < phatK[chon] || phatK[kieu] == phatK[chon] && lech[kieu] < lech[chon] - 0.3 * h) chon = kieu;
            Day[] tot = ganK[chon], gan = ganK[0]; HashSet<string> ngo = new HashSet<string>();
            for (int kieu = 0; kieu < 3; kieu++)
                if (kieu != chon && phatK[kieu] == phatK[chon] && lech[kieu] <= lech[chon] + 0.3 * h)
                    for (int i = 0; i < mon.Count; i++) if (tot[i] != null && ganK[kieu][i] != null && ganK[kieu][i] != tot[i] && xaK[kieu][i] < 2 * xaK[chon][i] + h) ngo.Add(mon[i].Dong(" "));
            if (ngo.Count > 0) luuY.Add(Ke(ngo.ToList()) + ": nằm giữa hai dây, đã gán cho dây gần hơn, xem lại.");
            // chữ nằm khác phía với số đông (thường là thiết bị đầu vào): lấy dây gần nhất nếu dây đó còn trống
            for (int i = 0; i < mon.Count; i++) if (tot[i] == null && gan[i] != null && !tot.Contains(gan[i])) tot[i] = gan[i];
            for (int i = 0; i < mon.Count; i++) if (tot[i] == null) thua.Add(mon[i]); else tot[i].Mon.Add(mon[i]);
        }

        static void TaoLo(KqDocSoDo kq, string tu, string[] ten, List<Vat> mon, string p, bool cuoi)
        {
            LoDien l = new LoDien(); l["TU"] = tu; l["DEN"] = ten[0]; l["TEN"] = ten[1]; l["P"] = p;
            Dien(kq, l, mon);
            if (cuoi && l["TB"].Length + l["AT"].Length > 0) l["VT"] = "CUOI";
            kq.Lo.Add(l);
        }

        /// Tủ vừa là tải của tủ trên vừa có sơ đồ riêng: một lộ. Thiết bị ở tủ cấp là của lộ, thiết bị đầu vào trong tủ nhận chỉ dùng khi tủ cấp không có.
        static void NhapLoVao(KqDocSoDo kq, LoDien l, string tu, string[] ten, List<Vat> mon, string p)
        {
            if (tu.Length > 0) l["TU"] = tu;
            if (l["TEN"].Length <= ten[0].Length) l["TEN"] = ten[1];
            if (p != null) l["P"] = p;
            if (mon.Any(m => m.L == Loai.ThietBi))
            {
                if (l["AT"].Length > 0) kq.LuuY.Add(l["DEN"] + ": đã có thiết bị ở tủ cấp điện, bỏ qua thiết bị đầu vào " + l["TB"] + " " + l["AT"] + " A trong tủ.");
                foreach (string m in new string[] { "TB", "CUC", "AF", "AT", "ICU", "VT" }) l[m] = "";
            }
            Dien(kq, l, mon);
        }

        /// Điền ô của lộ từ các vật, vật ở trên trước.
        static void Dien(KqDocSoDo kq, LoDien l, List<Vat> mon)
        {
            bool coTb = false, chay = false; string ruot = "";
            foreach (Vat v in mon)
            {
                if (v.L == Loai.ThietBi)
                {
                    if (coTb) { kq.LuuY.Add(l["DEN"] + ": có nhiều thiết bị trên một lộ, bỏ qua \"" + v.Dong(" ") + "\"."); continue; }
                    coTb = true;
                }
                chay |= v.O.ContainsKey("CHAY"); if (v.O.ContainsKey("RUOT")) ruot = v.O["RUOT"];
                if (v.O.ContainsKey("S") && l["S"].Length > 0 && (l["S"] != v.O["S"] || l["LOI"] != v.O["LOI"])) { kq.LuuY.Add(l["DEN"] + ": có hai cỡ cáp, bỏ qua \"" + v.Dong(" ") + "\"."); continue; }
                foreach (KeyValuePair<string, string> kv in v.O)
                    if (CotLo.Tim(kv.Key) != null && (l[kv.Key].Length == 0 || (kv.Key == "PE" && l["PE"] == "0"))) l[kv.Key] = kv.Value;
                if (v.L == Loai.Cap) kq.LuuY.AddRange(v.Ghi.Select(g => l["DEN"] + ": " + g + "."));
            }
            // thiết bị 1 pha với cáp 3 lõi (hoặc ba cáp một lõi): lõi thứ ba là dây PE
            if ((l["CUC"] == "2" || l["CUC"] == "1") && ruot == "3" && l["N"] == "0" && l["PE"] == "0")
            {
                if (l["LOI"] == "3C") l["LOI"] = "2C"; l["N"] = l["S"]; l["PE"] = l["S"];
                kq.LuuY.Add(l["DEN"] + ": thiết bị " + l["CUC"] + " cực, cáp 3 lõi (ba cáp một lõi): hiểu là 2 lõi dẫn điện + 1 lõi PE.");
            }
            if (l["S"].Length > 0 && !CoChuan(l["S"])) kq.LuuY.Add(l["DEN"] + ": cỡ dây " + l["S"] + " mm² không có trong dãy cỡ tiêu chuẩn, xem lại.");
            if (chay && !BangDien.CapChongChay(l["CAP"])) l["CAP"] = (l["CAP"] + " chống cháy").Trim();
        }
    }
}
