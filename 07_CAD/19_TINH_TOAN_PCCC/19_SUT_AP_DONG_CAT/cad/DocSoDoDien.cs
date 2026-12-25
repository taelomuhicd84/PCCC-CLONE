// DocSoDoDien.cs — phép tính 19: hiểu một sơ đồ điện một sợi từ chữ và nét của bản vẽ ⇒ danh sách lộ (tủ cấp, tủ nhận, thiết bị, cáp, công suất). File thuần.
// Cách đọc: (1) mỗi chữ phân loại: thiết bị, cáp, công suất, chiều dài, máy biến áp, còn lại là tên; các dòng xếp chồng gom thành một vật theo hướng của chính chữ đó.
// (2) thử bốn hướng nhánh: nét dọc là dây, nét ngang dây chạm vào là thanh cái, tên ở đuôi dây là tải; vật gắn vào dây gần nhất. (3) lần ngược từ thanh cái lên tủ, lên máy biến áp.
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
        enum Loai { Ten, ThietBi, Cap, KW, Dai, Nguon }

        /// Một vật trên sơ đồ: một hay nhiều dòng chữ đã gom.
        class Vat
        {
            public Loai L;
            public readonly List<ChuBv> Chu = new List<ChuBv>();
            public readonly Dictionary<string, string> O = new Dictionary<string, string>(); // khoá cột CotLo ⇒ trị số; riêng "KVA"
            public bool TuKhoa;                                 // thiết bị: có chữ MCB, MCCB...
            public double X1, Y1, X2, Y2;                       // khung chữ trong khung nhìn đã quay
            public double Xm { get { return (X1 + X2) / 2; } }
            public double Ym { get { return (Y1 + Y2) / 2; } }
            public string Dong(string noi) { return string.Join(noi, Chu.Select(c => c.Chu).ToArray()); }
        }
        class Ngang { public double Y, X1, X2; public Vat Ten; public string TenTam; }
        class Day { public double X, Tren, Duoi; public readonly List<double[]> Ho = new List<double[]>(); public Vat Cuoi; public Ngang Dau; public List<Vat> Giua = new List<Vat>(), Mon = new List<Vat>(); }

        // ---------------------------------------------------------------- đọc từng chữ
        const string SO = @"(\d+(?:[.,]\d+)?)(?![.,]?\d)";
        static readonly string[] CO_DAY = { "0.5", "0.75", "1", "1.5", "2.5", "4", "6", "10", "16", "25", "35", "50", "70", "95", "120", "150", "185", "240", "300", "400", "500", "630" };
        static readonly Regex R_KHOA_TB = new Regex(@"(?<![A-Z])(MCCB|MCB|ACB|RCBO|RCCB|ELCB|VCB|APTOMAT|CB)(?![A-Z])");
        static readonly Regex R_CUC = new Regex(@"(?<![\d.,])([1-4])\s*P(\s*\+\s*N|N)?(?![A-Z])");
        static readonly Regex R_CAP_LOAI = new Regex(@"(?<![\p{L}])(?:(?:[A-Z0-9.]+[/\-])*(?:XLPE|PVC|CXV|CVV|CV|MICA|LSZH|LSHF|LSFH)(?:[/\-][A-Z]+)*|(?:CU|AL)(?:[/\-][A-Z]+)+)(?![\p{L}])", RegexOptions.IgnoreCase);
        static readonly Regex R_CAP_CHAC = new Regex(@"XLPE|CXV|CVV|MICA|(CU|AL)[/\-]", RegexOptions.IgnoreCase); // chỉ có loại, không có tiết diện: "PVC" một mình là ống luồn
        static readonly Regex R_PE = new Regex(@"(?:^|[+/,\s])\s*\(?\s*(?:(?:PE|E|G|TE|GND)\s*[-=:]?\s*\(?\s*(?:1\s*C?\s*X\s*)?" + SO + @"|(?:1\s*C?\s*X\s*)?" + SO + @"\s*\(?\s*(?:PE|E|G|TE|GND)(?![A-Z0-9]))\s*\)?");
        static readonly Regex R_N = new Regex(@"\+\s*\(?\s*(?:N\s*[-=]?\s*\(?\s*(?:1\s*C?\s*X\s*)?" + SO + @"|(?:1\s*C?\s*X\s*)?" + SO + @"\s*\(?\s*N(?![A-Z])|1\s*C?\s*X\s*" + SO + @")\s*\)?");
        static readonly Regex R_LOI3 = new Regex(@"(?<![\d.,])([1-6])\s*X?\s*[(\[]\s*([1-5])\s*(C?)\s*[X\-]\s*\(?\s*(1\s*C?\s*X\s*)?" + SO);     // 3(1CX50), 2X(4X95), 2X(3X(1CX240
        static readonly Regex R_LOI2 = new Regex(@"(?<![\d.,])([1-6])\s*X\s*([1-5])\s*(C?)\s*[X\-]\s*()" + SO);                                    // 2X1CX2.5, 2X4X95
        static readonly Regex R_LOI1 = new Regex(@"(?<![\d.,])([1-5])\s*(?:([CG])\s*[X\-]?|X)\s*\(?\s*" + SO);                                       // 2CX4, 4X16, 5G6, 2X(2.5
        static readonly Regex R_TU = new Regex(@"^\W*(TU (DIEN|PHAN PHOI|PP|BOM|CAP NGUON|UU TIEN|KHONG UU TIEN|TONG|NGUON|DONG LUC)|(TD|DB|MDB|SMDB|MSB|LVMDB|MCC|LP|PP)(?![A-Z]{5}))");
        static readonly Regex R_MA_TU = new Regex(@"(?<![\p{L}\d])(?:T[ĐD]|DB|MDB|SMDB|MSB|LVMDB|MCC|LP|PP)(?:[-._/][A-ZĐ0-9]+)+(?![\p{L}\d])|(?<![\p{L}\d])(?:MDB|SMDB|MSB|LVMDB)\d*(?![\p{L}\d])");
        const string MA = @"[A-ZĐ][A-ZĐ0-9]*(?:[-./_][A-ZĐ0-9]+)*(?: ?\d+)?";
        static readonly Regex R_MA = new Regex("^\\(?(" + MA + ")\\)?$"), R_MA_TEN = new Regex("^\\(?(" + MA + ")\\)?(?:\\s*:\\s*| [-–] )(\\S+ .+)$");

        static double So(string s) { return double.Parse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture); }
        /// Số viết vào ô của lộ: phẩy thập phân, không nhóm nghìn.
        static string Viet(double x) { return x.ToString("0.######", CultureInfo.InvariantCulture).Replace('.', ','); }
        static int SoTu(string s) { return Regex.Matches(s, @"\p{L}{2,}").Count; }
        static string Khoa(string s) { return Regex.Replace(ChuVn.BoDau(s).ToUpperInvariant(), "[^A-Z0-9]", ""); }
        static string Tim1(Regex r, ref string s) { Match m = r.Match(s); if (!m.Success) return null; s = s.Remove(m.Index, m.Length).Insert(m.Index, " "); return m.Groups[1].Value; }
        static string CoS(string s) { string v = So(s).ToString("0.##", CultureInfo.InvariantCulture); return Array.IndexOf(CO_DAY, v) < 0 ? null : Viet(So(s)); }

        /// Phần số liệu của thiết bị trong một dòng ("MCB 2P-10A-16KA", "10A", "100AF/75AT", "C16"). null = dòng không phải của thiết bị.
        static Vat DocThietBi(string k)
        {
            Vat v = new Vat(); v.L = Loai.ThietBi;
            string s = Regex.Replace(k, @"\d+\s*MA(?![A-Z])", " "), t;
            Match m = R_KHOA_TB.Match(s);
            if (m.Success) { v.TuKhoa = true; t = m.Value; s = s.Remove(m.Index, m.Length).Insert(m.Index, " "); if (t == "MCCB" || t == "MCB" || t == "ACB") v.O["TB"] = t; else if (t == "RCBO") v.O["TB"] = "MCB"; }
            s = Regex.Replace(s, @"\b(IN|IR|ICU|ICS|IU|ICN)\s*[=:]?\s*(?=\d)", " ");
            if ((t = Tim1(new Regex(@"(\d+(?:[.,]\d+)?)\s*KA(?:RMS)?(?![A-Z])"), ref s)) != null) v.O["ICU"] = Viet(So(t));
            m = R_CUC.Match(s);
            if (m.Success) { v.O["CUC"] = (int.Parse(m.Groups[1].Value) + (m.Groups[2].Success && m.Groups[1].Value != "4" ? 1 : 0)).ToString(); s = s.Remove(m.Index, m.Length).Insert(m.Index, " "); }
            if ((t = Tim1(new Regex(@"(\d+)\s*AF(?![A-Z])"), ref s)) != null) v.O["AF"] = t;
            if ((t = Tim1(new Regex(@"(\d+(?:[.,]\d+)?)\s*AT(?![A-Z])"), ref s)) != null) v.O["AT"] = Viet(So(t));
            m = Regex.Match(s, @"(\d+)\s*A?\s*/\s*(\d+)\s*A(?![A-Z])");
            if (m.Success && !v.O.ContainsKey("AT"))
            {
                double a = So(m.Groups[1].Value), b = So(m.Groups[2].Value);
                v.O["AF"] = Viet(Math.Max(a, b)); v.O["AT"] = Viet(Math.Min(a, b)); s = s.Remove(m.Index, m.Length);
            }
            if (!v.O.ContainsKey("AT") && ((t = Tim1(new Regex(@"(?<![\d.,])(\d+(?:[.,]\d+)?)\s*A(?![A-Z])"), ref s)) != null || (t = Tim1(new Regex(@"(?<![A-Z0-9])[BCD]\s?(\d{1,3})(?![\d.,])"), ref s)) != null)) v.O["AT"] = Viet(So(t));
            if (v.TuKhoa ? SoTu(s) > 3 : v.O.Count == 0 || Regex.IsMatch(s, @"[\p{L}\d]")) return null;
            return v;
        }

        /// Một dòng chữ cáp. raw và k (bỏ dấu, chữ hoa) dài bằng nhau. null = không phải chữ cáp.
        static Vat DocCap(string raw, string k)
        {
            Vat v = new Vat(); v.L = Loai.Cap;
            bool coMm = Regex.IsMatch(k, "MM2|MM²|SQMM|\\d\\s*MM(?![A-Z])");
            string s = Regex.Replace(k, "MM2|MM²|SQMM|MM(?![A-Z])", "").Replace('×', 'X').Replace('*', 'X');
            Match loai = R_CAP_LOAI.Match(raw);
            if (loai.Success) { v.O["CAP"] = loai.Value.Trim('-', '/', '.'); s = R_CAP_LOAI.Replace(s, " ", 1); }
            string pe = null, n = null, soi = null, loi = null, day = null; int ruot = 0;
            Match m = R_PE.Match(s);
            if (m.Success) { pe = CoS(m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value); if (pe != null) s = s.Remove(m.Index, m.Length).Insert(m.Index, " "); }
            Match mn = R_N.Match(s); bool chuN = false;
            if (mn.Success)
            {
                string g = mn.Groups[1].Success ? mn.Groups[1].Value : mn.Groups[2].Success ? mn.Groups[2].Value : mn.Groups[3].Value;
                n = CoS(g); chuN = !mn.Groups[3].Success; if (n != null) s = s.Remove(mn.Index, mn.Length).Insert(mn.Index, " ");
            }
            m = R_LOI3.Match(s); if (!m.Success) m = R_LOI2.Match(s);
            if (m.Success && CoS(m.Groups[5].Value) != null)
            {
                day = CoS(m.Groups[5].Value); int a = int.Parse(m.Groups[1].Value), b = int.Parse(m.Groups[2].Value);
                if (m.Groups[4].Length > 0) { soi = a.ToString(); ruot = b; loi = "1C"; }   // 2x(3x(1Cx240)): hai nhóm cáp một lõi
                else if (b == 1) { ruot = a; loi = "1C"; }                                    // 3x(1Cx50): một nhóm cáp một lõi
                else { if (a > 1) soi = a.ToString(); ruot = b; }
            }
            else if ((m = R_LOI1.Match(s)).Success && CoS(m.Groups[3].Value) != null)
            {
                day = CoS(m.Groups[3].Value); ruot = int.Parse(m.Groups[1].Value);
                if (m.Groups[2].Value == "G" && ruot > 2) { ruot--; pe = pe ?? day; }         // 3G2,5: đã kể dây PE
            }
            if (day == null) { if (pe == null && !(v.O.ContainsKey("CAP") && R_CAP_CHAC.IsMatch(v.O["CAP"]))) return null; }
            else
            {
                s = s.Remove(m.Index, m.Length);
                if (ruot == 5) { ruot = 4; pe = pe ?? day; }
                if (n != null && !chuN && ruot != 3) { pe = pe ?? n; n = null; }              // 4x35+1x16: dây lẻ là PE
                v.O["S"] = day; v.O["LOI"] = loi ?? ruot + "C"; if (soi != null) v.O["SOI"] = soi;
                if (n != null || ruot > 1) v.O["N"] = n ?? (ruot == 3 ? "0" : day);
                v.O["PE"] = pe ?? "0";
            }
            if (day == null && pe != null) v.O["PE"] = pe;
            s = Regex.Replace(s, @"(?<![A-Z])L\s*[=:]\s*[\d.,]+\s*M(?![A-Z])", " ");
            if (SoTu(s) > (coMm || loai.Success ? 4 : 0) || (!coMm && !loai.Success && Regex.IsMatch(s, @"[A-Z\d]"))) return null;
            return v;
        }

        /// Phân loại một chữ; một chữ có thể cho hai vật ("TTBC 0,093 kW" ⇒ tên + công suất).
        static void PhanLoai(ChuBv goc, List<Vat> ds, List<string> luuY)
        {
            string raw = Regex.Replace(Regex.Replace(goc.Chu ?? "", "%%[uUoO]", ""), @"\s+", " ").Trim().Normalize(System.Text.NormalizationForm.FormC);
            if (raw.Length == 0 || raw.Length > 120 || !(goc.Cao > 0)) return;
            string k = ChuVn.BoDau(raw).ToUpperInvariant();
            Vat v = DocCap(raw, k);
            if (v != null && Regex.IsMatch(k, "CHONG CHAY") && !Regex.IsMatch(v.O.ContainsKey("CAP") ? v.O["CAP"] : "", "FR|MICA", RegexOptions.IgnoreCase)) v.O["CHAY"] = "1";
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
                if (SoTu(k) > 5) return;
                v = new Vat(); v.L = Loai.Nguon; v.O["KVA"] = SoVn.DocSoNhap(m.Groups[1].Value).ToString("R", CultureInfo.InvariantCulture);
                if (Regex.IsMatch(k, @"MAY PHAT|MPD|GEN|UPS")) return;
                m = Regex.Match(k, @"(\d)\s*X\s*\d[\d.,]*\s*KVA"); if (m.Success) luuY.Add("\"" + raw + "\": có " + m.Groups[1].Value + " máy biến áp, máy chỉ lấy công suất một máy");
            }
            if (v == null && Regex.IsMatch(k, @"^(TBA|MBA|TRAM BIEN AP|MAY BIEN AP|TRANSFORMER)(?![A-Z])") && SoTu(k) <= 6) { v = new Vat(); v.L = Loai.Nguon; }
            if (v == null && (m = Regex.Match(k, @"(?:(?<![A-Z])P\s?[A-Z]{0,3}\s*[=:]\s*|CONG SUAT\s*[=:]?\s*)?(?:(?<![\d.,])(\d{1,2})\s*X\s*)?(?<![\d.,])(\d[\d.,]*)\s*(KW|W)(?![A-Z])")).Success)
            {
                string so = m.Groups[2].Value.TrimEnd('.', ',');
                // trên sơ đồ "1.125 kW" là 1,125 kW: một dấu chấm luôn là thập phân
                double p = Regex.IsMatch(so, @"^\d+\.\d+$") ? So(so) : SoVn.DocSoNhap(so);
                if (m.Groups[1].Success) p *= So(m.Groups[1].Value);
                if (m.Groups[3].Value == "W") p /= 1000;
                if (Regex.IsMatch(so, @"^[1-9]\d{0,2}\.\d{3}$")) luuY.Add("\"" + raw + "\": đọc là " + Viet(p) + " kW, xem lại nếu dấu chấm là phân cách nghìn");
                v = new Vat(); v.L = Loai.KW; if (p > 0) v.O["P"] = Viet(p);
                string con = (raw.Remove(m.Index, m.Length).Insert(m.Index, " ")).Trim(' ', '-', '(', ')', ':', ',', ';', '–');
                if (Regex.IsMatch(con, @"\p{L}{2}|\p{L}\d"))
                {
                    v.L = Loai.Ten; raw = Regex.Replace(con, @"\s+", " ");
                }
            }
            if (v == null) { if (!Regex.IsMatch(k, "[A-Z]") || raw.Length > 80 || Regex.IsMatch(k, @"^\W*(GHI CHU|NOTE|CHU THICH)")) return; v = new Vat(); }
            ChuBv c = new ChuBv(); c.Chu = raw; c.X = goc.X; c.Y = goc.Y; c.Cao = goc.Cao; c.Goc = goc.Goc; c.Dai = goc.Dai > 0 ? goc.Dai : raw.Length * goc.Cao * 0.7;
            v.Chu.Add(c); ds.Add(v);
        }

        /// Gom các dòng xếp chồng thành một vật, theo hướng của chính chữ (không phụ thuộc hướng sơ đồ): cặp gần nhất gom trước nên không phụ thuộc thứ tự chữ.
        static List<Vat> Gom(List<Vat> ds)
        {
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
                    bool chong = hoDoc > -0.5 * cao && hoDoc <= 1.6 * cao && hoNgang <= -0.4 * Math.Min(a.Dai, b.Dai);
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
                ds[a].TuKhoa |= ds[b].TuKhoa; ds[a].Chu.AddRange(ds[b].Chu);
                for (int i = 0; i < n; i++) if (nhom[i] == b) nhom[i] = a;
            }
            List<Vat> kq = new List<Vat>();
            for (int i = 0; i < n; i++)
            {
                if (nhom[i] != i) continue;
                Vat v = ds[i]; double a = v.Chu[0].Goc * Math.PI / 180;
                v.Chu.Sort((x, y) => (-y.X * Math.Sin(a) + y.Y * Math.Cos(a)).CompareTo(-x.X * Math.Sin(a) + x.Y * Math.Cos(a))); // dòng trên trước
                if (v.L != Loai.ThietBi || v.TuKhoa || (v.O.ContainsKey("AT") && (v.O.ContainsKey("CUC") || v.O.ContainsKey("AF") || v.O.ContainsKey("ICU")))) kq.Add(v);
            }
            return kq;
        }

        // ---------------------------------------------------------------- cả sơ đồ
        public static KqDocSoDo Doc(List<ChuBv> chu, List<NetBv> net)
        {
            List<Vat> tho = new List<Vat>(); List<string> luuY = new List<string>();
            foreach (ChuBv c in chu) PhanLoai(c, tho, luuY);
            List<double> cao = tho.Where(v => v.L == Loai.ThietBi || v.L == Loai.Cap || v.L == Loai.KW).Select(v => v.Chu[0].Cao).OrderBy(x => x).ToList();
            KqDocSoDo tot = new KqDocSoDo();
            if (cao.Count == 0) { tot.LuuY.Add("Không thấy chữ thiết bị, cáp hay công suất (MCB, 2Cx2,5mm2, 0,1 kW) trong vùng quét."); return tot; }
            double h = cao[cao.Count / 2];
            List<Vat> ds = new List<Vat>();
            foreach (Loai l in new Loai[] { Loai.ThietBi, Loai.Ten }) ds.AddRange(Gom(tho.Where(v => v.L == l).ToList()));
            ds.AddRange(tho.Where(v => v.L != Loai.ThietBi && v.L != Loai.Ten));
            // công suất kVA cạnh chữ máy phát không phải máy biến áp
            foreach (Vat v in ds.Where(x => x.L == Loai.Nguon).ToList())
                if (ds.Any(t => t.L == Loai.Ten && Regex.IsMatch(ChuVn.BoDau(t.Dong(" ")).ToUpperInvariant(), @"^(MAY PHAT|MPD|GEN|UPS)")
                    && Math.Abs(t.Chu[0].X - v.Chu[0].X) + Math.Abs(t.Chu[0].Y - v.Chu[0].Y) < (t.Chu[0].Dai + v.Chu[0].Dai) / 2 + 4 * h)) ds.Remove(v);
            List<NetBv> dai = net.Where(s => Math.Max(Math.Abs(s.X2 - s.X1), Math.Abs(s.Y2 - s.Y1)) > 0.1 * h).ToList();
            // nhánh chạy xuống, sang phải, sang trái, lên: hướng nào đọc được nhiều ô nhất thì lấy
            int diem = 0;
            foreach (bool coNet in new bool[] { true, false })
            {
                foreach (int quay in new int[] { 0, -90, 90, 180 })
                {
                    KqDocSoDo q = MotHuong(ds, coNet ? dai : new List<NetBv>(), h, quay, coNet);
                    int d = q.Lo.Sum(l => 1 + new string[] { "P", "TB", "AT", "S" }.Count(m => l[m].Length > 0));
                    if (d > diem) { diem = d; tot = q; }
                }
                if (diem > 0) break;
            }
            if (tot.Lo.Count == 0) tot.LuuY.Add("Không nhận ra lộ nào: mỗi lộ cần một nét dây có tên phụ tải ở đuôi và ít nhất một trong ba thứ công suất, thiết bị, cáp.");
            tot.LuuY.InsertRange(0, luuY);
            List<double> kva = ds.Where(v => v.O.ContainsKey("KVA")).Select(v => double.Parse(v.O["KVA"], CultureInfo.InvariantCulture)).Where(x => x >= 10).Distinct().ToList();
            if (kva.Count > 0) tot.SBa = kva.Max();
            if (kva.Count > 1) tot.LuuY.Add("Có " + kva.Count + " công suất máy biến áp trên bản vẽ (" + string.Join(", ", kva.Select(x => Viet(x)).ToArray()) + " kVA), lấy số lớn nhất.");
            return tot;
        }

        static double Ho(double a1, double a2, double x) { return Math.Max(0, Math.Max(a1 - x, x - a2)); }

        /// Đọc sơ đồ với giả thiết nhánh chạy xuống sau khi quay cả bản vẽ góc quay (độ).
        static KqDocSoDo MotHuong(List<Vat> ds, List<NetBv> net, double h, int quay, bool coNet)
        {
            KqDocSoDo kq = new KqDocSoDo();
            double cs = Math.Round(Math.Cos(quay * Math.PI / 180)), sn = Math.Round(Math.Sin(quay * Math.PI / 180));
            foreach (Vat v in ds)
            {
                v.X1 = v.Y1 = double.MaxValue; v.X2 = v.Y2 = double.MinValue;
                foreach (ChuBv c in v.Chu)
                {
                    double x = c.X * cs - c.Y * sn, y = c.X * sn + c.Y * cs, a = (c.Goc + quay) * Math.PI / 180;
                    double rx = (Math.Abs(c.Dai * Math.Cos(a)) + Math.Abs(c.Cao * Math.Sin(a))) / 2, ry = (Math.Abs(c.Dai * Math.Sin(a)) + Math.Abs(c.Cao * Math.Cos(a))) / 2;
                    v.X1 = Math.Min(v.X1, x - rx); v.X2 = Math.Max(v.X2, x + rx); v.Y1 = Math.Min(v.Y1, y - ry); v.Y2 = Math.Max(v.Y2, y + ry);
                }
            }
            List<Vat> ten = ds.Where(v => v.L == Loai.Ten).ToList(), kw = ds.Where(v => v.L == Loai.KW).ToList();
            List<Ngang> ngang; List<Day> day;
            if (coNet) { TachNet(net, h, cs, sn, out ngang, out day); GhepDuoi(day, ten, h); }
            else
            {
                ngang = new List<Ngang>(); day = new List<Day>();
                foreach (Vat t in ten) { Day d = new Day(); d.X = t.Xm; d.Duoi = t.Y2; d.Tren = t.Y2; d.Cuoi = t; day.Add(d); }
            }
            List<Day> tai = day.Where(d => d.Cuoi != null).ToList();
            foreach (Day d in tai) d.Dau = DauDay(d, ngang, h);

            // tên tủ nằm cạnh chỗ dây bị ngắt (ký hiệu tủ) giữa đường: dây đi tiếp xuống tải của tủ đó
            HashSet<Vat> daDung = new HashSet<Vat>(tai.Select(d => d.Cuoi));
            if (coNet)
                foreach (Vat t in ten.Where(t => !daDung.Contains(t) && LaTu(t)))
                {
                    Day d = tai.Where(x => Ho(t.X1, t.X2, x.X) <= 4 * h && t.Ym < x.Tren && t.Ym > x.Duoi && x.Ho.Any(g => g[1] <= t.Y2 + h && g[0] >= t.Y1 - h)).OrderBy(x => Ho(t.X1, t.X2, x.X)).FirstOrDefault();
                    if (d != null) { d.Giua.Add(t); daDung.Add(t); }
                }

            // công suất rời ⇒ tên gần nhất cùng cột; mỗi tên một công suất
            HashSet<Vat> kwXong = new HashSet<Vat>(); Dictionary<Vat, string> suat = new Dictionary<Vat, string>();
            foreach (Vat t in daDung) if (t.O.ContainsKey("P")) suat[t] = t.O["P"];
            List<KeyValuePair<double, Vat[]>> cap = new List<KeyValuePair<double, Vat[]>>();
            foreach (Vat p in kw)
                foreach (Vat t in daDung)
                {
                    double gx = Math.Max(0, Math.Max(t.X1 - p.X2, p.X1 - t.X2)), gy = Math.Max(0, Math.Max(t.Y1 - p.Y2, p.Y1 - t.Y2));
                    if (gx <= 3 * h && gy <= 15 * h) cap.Add(new KeyValuePair<double, Vat[]>(10 * gx + gy + 0.1 * Math.Abs(p.Xm - t.Xm), new Vat[] { p, t }));
                }
            foreach (KeyValuePair<double, Vat[]> c in cap.OrderBy(x => x.Key))
                if (!kwXong.Contains(c.Value[0]) && !suat.ContainsKey(c.Value[1]) && c.Value[0].O.ContainsKey("P")) { kwXong.Add(c.Value[0]); suat[c.Value[1]] = c.Value[0].O["P"]; }

            if (!coNet) tai = tai.Where(d => suat.ContainsKey(d.Cuoi)).ToList();

            // dây có nghĩa: dây tải xuất phát từ thanh cái, từ máy biến áp hoặc có công suất; và dây vào của các thanh cái đó
            List<Vat> nguon = ds.Where(v => v.L == Loai.Nguon).ToList();
            List<Day> chinh = tai.Where(d => d.Dau != null || suat.ContainsKey(d.Cuoi) || GanNguon(d, nguon, h)).ToList();
            Dictionary<Ngang, Day> vao = new Dictionary<Ngang, Day>();
            Stack<Ngang> cho = new Stack<Ngang>(chinh.Where(d => d.Dau != null).Select(d => d.Dau).Distinct());
            while (cho.Count > 0)
            {
                Ngang b = cho.Pop();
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
            List<Vat> mon = ds.Where(v => v.L == Loai.ThietBi || v.L == Loai.Cap || v.L == Loai.Dai || (v.L == Loai.KW && !kwXong.Contains(v))).ToList(), thua = new List<Vat>();
            foreach (Loai l in new Loai[] { Loai.ThietBi, Loai.Cap, Loai.Dai, Loai.KW }) Gan(mon.Where(v => v.L == l).ToList(), chinh.Union(dayVao).ToList(), h, coNet, thua);

            // bỏ dây chỉ có tên
            List<Day> lo = new List<Day>();
            foreach (Day d in chinh)
            {
                if (suat.ContainsKey(d.Cuoi) && (coNet || d.Mon.Count > 0) || d.Mon.Any(m => m.L == Loai.ThietBi || m.L == Loai.Cap && m.O.ContainsKey("S"))
                    && !Regex.IsMatch(ChuVn.BoDau(d.Cuoi.Dong(" ")).ToUpperInvariant(), @"DU PHONG|SPARE|DU TRU")) lo.Add(d);
                else if (d.Mon.Count > 0) kq.LuuY.Add("Bỏ qua lộ dự phòng \"" + d.Cuoi.Dong(" ") + "\".");
                else if (LaTu(d.Cuoi)) kq.LuuY.Add("\"" + d.Cuoi.Dong(" ") + "\": không có công suất, thiết bị, cáp trên sơ đồ, bỏ qua.");
            }
            if (lo.Count == 0) return kq;

            // tên thanh cái: tên tủ gần nhất; ưu tiên tên ở ngang hoặc phía trên thanh cái
            List<Ngang> cai = lo.Where(d => d.Dau != null).Select(d => d.Dau).Concat(vao.Keys).Distinct().ToList();
            List<KeyValuePair<double, object[]>> ung = new List<KeyValuePair<double, object[]>>();
            foreach (Ngang b in cai)
                foreach (Vat t in ten.Where(t => !daDung.Contains(t) && LaTu(t)))
                {
                    double gx = Math.Max(0, Math.Max(b.X1 - t.X2, t.X1 - b.X2)), gy = Ho(t.Y1, t.Y2, b.Y), g = Math.Sqrt(gx * gx + gy * gy) + (t.Ym < b.Y - 0.5 * h ? 10 * h : 0);
                    if (g <= 14 * h) ung.Add(new KeyValuePair<double, object[]>(g, new object[] { b, t }));
                }
            foreach (KeyValuePair<double, object[]> c in ung.OrderBy(x => x.Key))
            {
                Ngang b = (Ngang)c.Value[0]; Vat t = (Vat)c.Value[1];
                if (b.Ten == null && !daDung.Contains(t)) { b.Ten = t; daDung.Add(t); }
            }
            int stt = 0;
            foreach (Ngang b in cai.Where(b => b.Ten == null))
            {
                // thanh cái có thiết bị ở dây vào là một tủ thật; không thì chỉ là chỗ rẽ nhánh
                if (vao.ContainsKey(b) && vao[b] != null && vao[b].Mon.Any(m => m.L == Loai.ThietBi && m.Ym > b.Y && m.Ym - b.Y < 12 * h) && lo.Count(d => d.Dau == b) > 1)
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
                string tren; Ngang tu = CaiTren(d, vao, nguon, ten, daDung, h, out tren);
                List<Vat> m = d.Mon.Where(x => x.Ym > b.Y - h && (tu == null || x.Ym < tu.Y + h)).OrderByDescending(x => x.Ym).ToList();
                if (tren.Length == 0 && m.Count == 0) continue;
                Vat tb = m.FirstOrDefault(x => x.L == Loai.ThietBi);
                bool cuoi = tb != null && !(tu != null && TenCai(tu) != null && tu.Y - tb.Ym < tb.Ym - b.Y); // gần thanh cái của tủ cấp hơn ⇒ đặt ở đầu dây
                string[] tn = b.Ten == null ? new string[] { b.TenTam, "" } : TachTen(b.Ten);
                TaoLo(kq, tren, tn, m, null, cuoi);
                tuDaCo.Add(Khoa(tn[0]));
            }
            foreach (Day d in lo.OrderByDescending(d => d.Dau == null ? double.MinValue : d.Dau.Y).ThenBy(d => d.X))
            {
                string tu = tuChung;
                if (coNet) { CaiTren(d, vao, nguon, ten, daDung, h, out tu); if (tu.Length == 0) kq.LuuY.Add(TachTen(d.Cuoi)[0] + ": không thấy tủ cấp điện, ô Từ để trống."); }
                double tren = double.MaxValue;
                foreach (Vat nut in d.Giua.OrderByDescending(g => g.Ym).Concat(new Vat[] { d.Cuoi }))
                {
                    double duoi = nut == d.Cuoi ? double.MinValue : nut.Ym; string p;
                    string[] tn = TachTen(nut); suat.TryGetValue(nut, out p);
                    List<Vat> m = d.Mon.Where(x => x.Ym < tren && x.Ym >= duoi).OrderByDescending(x => x.Ym).ToList();
                    LoDien cu = tuDaCo.Contains(Khoa(tn[0])) ? kq.Lo.FirstOrDefault(l => Khoa(l["DEN"]) == Khoa(tn[0])) : null;
                    if (cu != null) NhapLoVao(kq, cu, tu, tn, m, p); else TaoLo(kq, tu, tn, m, p, false);
                    tu = tn[0]; tren = duoi;
                }
            }
            // hai lộ trùng tên: thêm số
            HashSet<string> co = new HashSet<string>();
            foreach (LoDien l in kq.Lo)
            {
                string goc = l["DEN"]; int i = 2;
                while (!co.Add(Khoa(l["DEN"]))) l["DEN"] = goc + " " + i++;
                if (l["DEN"] != goc) kq.LuuY.Add("Có nhiều lộ tên \"" + goc + "\": đổi một lộ thành \"" + l["DEN"] + "\".");
            }
            foreach (Vat v in thua.Where(v => v.L == Loai.ThietBi || v.L == Loai.KW || v.O.ContainsKey("S")).Take(12)) kq.LuuY.Add("\"" + v.Dong(" ") + "\": không gắn được vào lộ nào.");
            return kq;
        }

        /// Tách nét ngang, nét dọc (sau khi quay), nối các khúc dây bị ký hiệu thiết bị ngắt, bỏ khung chữ nhật.
        static void TachNet(List<NetBv> net, double h, double cs, double sn, out List<Ngang> ngang, out List<Day> day)
        {
            List<double[]> hz = new List<double[]>(), vt = new List<double[]>(); // {toạ độ chung, từ, đến}
            foreach (NetBv s in net)
            {
                double x1 = s.X1 * cs - s.Y1 * sn, y1 = s.X1 * sn + s.Y1 * cs, x2 = s.X2 * cs - s.Y2 * sn, y2 = s.X2 * sn + s.Y2 * cs, dx = Math.Abs(x1 - x2), dy = Math.Abs(y1 - y2);
                if (dy <= 0.02 * dx) hz.Add(new double[] { (y1 + y2) / 2, Math.Min(x1, x2), Math.Max(x1, x2) });
                else if (dx <= 0.02 * dy) vt.Add(new double[] { (x1 + x2) / 2, Math.Min(y1, y2), Math.Max(y1, y2) });
            }
            ngang = new List<Ngang>();
            foreach (List<double[]> n in Nhom(hz, 0.2 * h))
            {
                Ngang b = null;
                foreach (double[] s in n.OrderBy(s => s[1]))
                {
                    if (b != null && s[1] <= b.X2 + h) { b.X2 = Math.Max(b.X2, s[2]); continue; }
                    b = new Ngang(); b.Y = s[0]; b.X1 = s[1]; b.X2 = s[2]; ngang.Add(b);
                }
            }
            ngang = ngang.Where(b => b.X2 - b.X1 >= 3 * h).ToList();
            List<Ngang> ng = ngang;
            day = new List<Day>();
            foreach (List<double[]> n in Nhom(vt, 0.3 * h))
            {
                Day d = null;
                foreach (double[] s in n.OrderByDescending(s => s[2]))
                {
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
            Func<Day, double, bool> goc = (d, y) => ng.Any(b => Math.Abs(b.Y - y) <= 0.5 * h && (Math.Abs(b.X1 - d.X) <= 0.5 * h || Math.Abs(b.X2 - d.X) <= 0.5 * h));
            day = day.Where(d => d.Tren - d.Duoi >= 4 * h && !(d.Ho.Count == 0 && goc(d, d.Tren) && goc(d, d.Duoi))).ToList();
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
        static void GhepDuoi(List<Day> day, List<Vat> ten, double h)
        {
            List<KeyValuePair<double, object[]>> c = new List<KeyValuePair<double, object[]>>();
            foreach (Day d in day)
                foreach (Vat t in ten)
                {
                    double gx = Ho(t.X1, t.X2, d.X), gy = d.Duoi - t.Y2;
                    if (gx <= 3 * h && gy <= 6 * h && t.Ym < d.Duoi + h && t.Y1 > d.Duoi - 40 * h) c.Add(new KeyValuePair<double, object[]>(Math.Max(0, gy) + 3 * gx + 0.1 * Math.Abs(t.Xm - d.X), new object[] { d, t }));
                }
            HashSet<Vat> xong = new HashSet<Vat>();
            foreach (KeyValuePair<double, object[]> x in c.OrderBy(x => x.Key))
            {
                Day d = (Day)x.Value[0]; Vat t = (Vat)x.Value[1];
                if (d.Cuoi == null && xong.Add(t)) d.Cuoi = t;
            }
        }

        /// Thanh cái mà đầu trên của dây chạm vào, hoặc nằm ngay trên ký hiệu thiết bị ở đầu dây.
        static Ngang DauDay(Day d, List<Ngang> ngang, double h)
        {
            return ngang.Where(b => b.X1 <= d.X + 0.5 * h && b.X2 >= d.X - 0.5 * h && b.Y >= d.Tren - 0.5 * h && b.Y <= d.Tren + 6 * h).OrderBy(b => Math.Abs(b.Y - d.Tren)).FirstOrDefault();
        }

        static bool GanNguon(Day d, List<Vat> nguon, double h) { return nguon.Any(v => v.Ym > d.Duoi + (d.Tren - d.Duoi) / 2 && Ho(v.X1, v.X2, d.X) <= 8 * h && Ho(v.Y1, v.Y2, d.Tren) <= 12 * h); }
        static string TenCai(Ngang b) { return b.Ten != null ? TachTen(b.Ten)[0] : b.TenTam; }

        /// Lần từ đầu trên của dây lên tới tủ có tên hoặc máy biến áp. Trả thanh cái gần nhất phía trên có tên (null: không có), ten = tên tủ / "TBA" / "".
        static Ngang CaiTren(Day d, Dictionary<Ngang, Day> vao, List<Vat> nguon, List<Vat> chuTen, HashSet<Vat> daDung, double h, out string ten)
        {
            ten = "";
            for (int i = 0; i < 20 && d != null; i++)
            {
                if (d.Dau != null && TenCai(d.Dau) != null) { ten = TenCai(d.Dau); return d.Dau; }
                if (GanNguon(d, nguon, h)) { ten = "TBA"; return null; }
                Day cho = d;
                if (d.Dau == null)
                {
                    // chữ ở đầu dây: "TỪ TỦ ĐIỆN TỔNG", "TỦ ĐIỆN TỔNG"
                    Vat t = chuTen.Where(v => !daDung.Contains(v) && Ho(v.X1, v.X2, cho.X) <= 3 * h && Ho(v.Y1, v.Y2, cho.Tren) <= 4 * h && v.Ym > cho.Tren - 2 * h)
                        .OrderBy(v => Ho(v.X1, v.X2, cho.X) + Ho(v.Y1, v.Y2, cho.Tren)).FirstOrDefault(v => LaTu(v) || R_TUTU.IsMatch(v.Dong(" ")));
                    if (t != null) { string s = R_TUTU.Replace(t.Dong(" "), ""); Match m = R_MA_TU.Match(s); ten = m.Success ? m.Value : s; }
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
            for (int i = 0; i < dong.Count; i++)
            {
                Match m = R_MA.Match(dong[i]);
                if (!m.Success || (i > 0 && dong[i][0] != '(') || m.Groups[1].Length < 2) continue;
                dong.RemoveAt(i); return new string[] { m.Groups[1].Value, string.Join(" ", dong.ToArray()) };
            }
            Match n = R_MA_TEN.Match(du);
            if (n.Success && n.Groups[1].Length > 1) return new string[] { n.Groups[1].Value, n.Groups[2].Value };
            if (LaTu(v) && (n = R_MA_TU.Match(du)).Success) return new string[] { n.Value, du };
            return new string[] { du, du };
        }

        /// Gắn mỗi vật vào dây gần nhất. Người vẽ đặt chữ cùng một phía của dây: khi "gần nhất" dồn hai vật vào một dây thì thử chỉ bên trái, chỉ bên phải.
        static void Gan(List<Vat> mon, List<Day> day, double h, bool coNet, List<Vat> thua)
        {
            int itNhat = int.MaxValue; Day[] tot = null;
            for (int kieu = 0; kieu < 3; kieu++)
            {
                Day[] g = new Day[mon.Count]; int phat = 0;
                for (int i = 0; i < mon.Count; i++)
                {
                    Vat v = mon[i]; double xa = (v.L == Loai.Cap ? 12 : 8) * h, duoi = v.L == Loai.Dai || v.L == Loai.KW ? 15 * h : h, nho = double.MaxValue;
                    foreach (Day d in day)
                    {
                        if (kieu == 1 && v.Xm < d.X || kieu == 2 && v.Xm > d.X) continue;
                        double gx = Ho(v.X1, v.X2, d.X); if (gx <= 0) gx = 0.01 * Math.Abs(v.Xm - d.X);
                        // không có nét: dây tưởng tượng chạy lên vô hạn, vật thấp nhất trước
                        double gy = coNet ? Math.Max(0, v.Ym - d.Tren) : v.Ym > d.Duoi ? 0.05 * (v.Ym - d.Duoi) : 0;
                        if (gx > xa || v.Ym < d.Duoi - duoi || (coNet && gy > h)) continue;
                        if (gx + gy < nho) { nho = gx + gy; g[i] = d; }
                    }
                    if (g[i] == null) phat++;
                }
                if (mon.Count > 0 && mon[0].L == Loai.ThietBi) phat += g.Where(d => d != null).GroupBy(d => d).Sum(x => x.Count() - 1);
                else if (mon.Count > 0 && mon[0].L == Loai.Cap) phat += Enumerable.Range(0, g.Length).Where(i => g[i] != null && mon[i].O.ContainsKey("S")).GroupBy(i => g[i]).Sum(x => x.Count() - 1);
                if (phat < itNhat) { itNhat = phat; tot = g; }
            }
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
            bool coTb = false, chay = false;
            foreach (Vat v in mon)
            {
                if (v.L == Loai.ThietBi)
                {
                    if (coTb) { kq.LuuY.Add(l["DEN"] + ": có nhiều thiết bị trên một lộ, bỏ qua \"" + v.Dong(" ") + "\"."); continue; }
                    coTb = true;
                }
                chay |= v.O.ContainsKey("CHAY");
                if (v.O.ContainsKey("S") && l["S"].Length > 0 && (l["S"] != v.O["S"] || l["LOI"] != v.O["LOI"])) { kq.LuuY.Add(l["DEN"] + ": có hai cỡ cáp, bỏ qua \"" + v.Dong(" ") + "\"."); continue; }
                foreach (KeyValuePair<string, string> kv in v.O)
                    if (CotLo.Tim(kv.Key) != null && (l[kv.Key].Length == 0 || (kv.Key == "PE" && l["PE"] == "0"))) l[kv.Key] = kv.Value;
            }
            // thiết bị 1 pha với cáp 3 lõi: lõi thứ ba là dây PE
            if ((l["CUC"] == "2" || l["CUC"] == "1") && l["LOI"] == "3C" && l["PE"] == "0")
            {
                l["LOI"] = "2C"; l["N"] = l["S"]; l["PE"] = l["S"];
                kq.LuuY.Add(l["DEN"] + ": thiết bị " + l["CUC"] + " cực, cáp 3 lõi: hiểu là 2 lõi dẫn điện + 1 lõi PE.");
            }
            if (chay && !Regex.IsMatch(l["CAP"], "FR|MICA|chống cháy", RegexOptions.IgnoreCase)) l["CAP"] = (l["CAP"] + " chống cháy").Trim();
        }
    }
}
