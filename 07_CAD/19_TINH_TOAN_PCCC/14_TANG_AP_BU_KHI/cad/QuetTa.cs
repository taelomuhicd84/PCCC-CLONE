// Phép tính 14 tăng áp – bù khí — từ mặt bằng (QuetPhongTinh.cs) ra các hệ: nhận buồng thang, giếng thang máy, khoang đệm; đọc cửa; nối cùng một buồng qua các tầng. C# 5.
// Nhận buồng theo chữ trong phòng, bậc thang, lý do bộ nhận vùng bỏ. Ngưỡng hình học ở đây là quy ước plugin.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.MoPhong;
using TKPCCC.TinhToan.TangAp;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_TA_CAO_CUA = "2,1";                             // m, quy ước: mặt bằng không ghi chiều cao cửa
        const double TT_TA_KHOP = 0.5, TT_TA_BUONG = 1.5;               // m: hai cửa, hai buồng ở hai tầng cách nhau chừng này là một
        const double TT_TA_GIENG_MAX = 25;                              // m², quy ước: ô lớn hơn không phải một giếng thang máy
        const double TT_TA_DEM_MAX = 60;                                // m², quy ước: vùng lớn hơn mà có nhãn áp dư là vùng đã gộp cả khoang đệm
        const int TT_TA_BAC = 4;                                        // số nét bậc trong phòng để coi là có vế thang

        static readonly Regex TT_TA_PA = new Regex(@"(?<!\d)(\d+)\s*(?:PA)?\s*[~÷–-]\s*(\d+)\s*PA\b"),
            TT_TA_DEM = new Regex(@"\b((KHOANG|BUONG|PHONG|GIAN) DEM|DEM (THANG|TANG AP|NGAN CHAY))\b"), TT_TA_SANH = new Regex(@"\bSANH (CHO )?(THANG|TM)\b"),
            TT_TA_GIENG = new Regex(@"\b(THANG MAY|LIFT|ELEVATOR|GIENG THANG)\b"), TT_TA_THANG = new Regex(@"\b((BUONG|CAU) THANG|THANG (BO|THOAT|N[123]|L[12])|BTB\d*)\b"),
            TT_TA_KT = new Regex(@"^(Vùng|Hành lang) (\S+-)?\d+$"), // tên máy đặt cho phòng KHÔNG TÊN
            TT_TA_PHU = new Regex(@"\b(KHO|KY THUAT|KT|(PHONG|P)\.? ?DIEN|RAC|BOM|MAY PHAT)\b"), // phòng kỹ thuật, kho
            TT_TA_CUA = new Regex(@"(^|[^A-Z])(CUA(?![ _-]*(SO|CUON|GIO|KINH))|DOOR)([^A-Z]|$)"),
            TT_TA_CCC = new Regex(@"\b(PCCC|CHUA CHAY)\b"), TT_TA_MAY = new Regex(@"\b(KY THUAT|KT|PHONG MAY|BUONG MAY)\b"); // buồng máy trên đầu giếng

        /// Một phòng của một mặt bằng, đã xếp loại cho phép tính 14.
        class TT_PhTa
        {
            public MatBangMp Mb; public int T, I, Bac;                  // T: thứ tự mặt bằng từ dưới lên; I: chỉ số trong Mb.Phong
            public LoaiHe? Loai; public bool Pa, Ccc, Sanh, Ho, To;     // To: ô có chữ thang máy mà rộng quá một giếng; Pa: có nhãn áp dư trong phòng; Sanh: sảnh thang; Ho: thang hở
            public string Ten = "", Vi = "";                            // Ten: chữ gọi tên buồng trên bản vẽ; Vi: vì sao nhận
            public double X, Y, A, W, H;                                // giữa hộp bao (m cục bộ), diện tích, cạnh hộp
            public HashSet<int> Gop = new HashSet<int>();               // các phòng làm thành buồng này (khoang đệm bị cắt khúc)
            public List<TT_CuaTa> Cua = new List<TT_CuaTa>(); public List<string> Nhac = new List<string>();
            public PhongMp P { get { return Mb.Phong[I]; } }
        }
        class TT_CuaTa { public CuaTa O; public double X, Y; public int Ben; }        // O: ô bảng cửa, chưa có Tang; Ben: phòng bên kia
        class TT_TangTa { public MatBangMp Mb; public string Ten, Sot = ""; public List<TT_PhTa> Ph = new List<TT_PhTa>(); public double Dx, Dy; public bool Khop = true; public List<Point2d[]> CanhCua = new List<Point2d[]>(); } // Dx, Dy: cộng vào m cục bộ ra toạ độ chung của mọi tầng
        class TT_BamTa { public double X, Y; public LoaiHe? Loai; }     // WCS, m; Loai null: người dùng bỏ buồng ở đây
        class TT_NhoTa { public string Khoa, Cha; public double X, Y; } // chỗ của hệ, cửa ở lần quét trước (WCS, m): quét lại vẫn đúng khoá đó

        static List<TT_BamTa> ttTaBam = new List<TT_BamTa>();
        static List<TT_NhoTa> ttTaNho = new List<TT_NhoTa>();
        static bool ttTaCung = true;                                    // false: phiên còn giữ hệ của bản vẽ khác, không lấy tên từ đó

        // ---------- xếp loại phòng ----------

        static List<TT_TangTa> TT_TaDoc(Database db, List<MatBangMp> ds, List<string> luuY)
        {
            foreach (MatBangMp x in ds) if (x.Ten == "" && x.Chu == "") x.Chu = TT_TaTimTen(db, x); // tên tờ viết font cũ, hay nằm dưới cửa sổ
            List<TT_TangTa> kq = ds.ConvertAll(mb => { int n = luuY.Count; TT_TangTa t = new TT_TangTa { Mb = mb, Ten = TT_TaTenTang(mb, luuY) }; if (luuY.Count > n) t.Sot = mb.Chu == "" ? "mặt bằng không có tên" : "\"" + mb.Chu + "\""; return t; });
            TT_TaLau(kq, luuY);
            TT_TaKhoiNha(kq);
            kq = kq.OrderBy(t => TangTa.ThuTu(TT_TaKhoaTang(t)[0])).ToList();
            for (int i = 0; i < kq.Count; i++)                          // hai khối nhà, hay một tầng vẽ hai lần: nối chung là mất một khối
                for (int j = 0; j < i; j++)
                {
                    List<string> trung = TT_TaKhoaTang(kq[i]).Intersect(TT_TaKhoaTang(kq[j])).ToList();
                    if (trung.Count > 0 && TT_TaKhacManh(kq[i], kq[j])) { luuY.Add("\"" + kq[j].Mb.Chu + "\" và \"" + kq[i].Mb.Chu + "\" cùng tầng " + TangTa.Gon(trung) + ": máy coi là hai mảnh của một tầng. Buồng nào vẽ ở cả hai mảnh thì xoá bớt một hệ. Hai khối nhà riêng thì quét từng khối một."); continue; }
                    if (trung.Count > 0) throw new System.Exception("cửa sổ có hai mặt bằng cùng tầng " + TangTa.Gon(trung) + ": \"" + kq[j].Mb.Chu + "\" và \"" + kq[i].Mb.Chu + "\". Hai khối nhà thì quét từng khối một, xuất xong khối này mới quét khối kia; một tầng vẽ hai lần thì bấm cửa sổ chỉ quanh một bản; tên tầng ghi sai thì sửa tên mặt bằng");
                }
            foreach (TT_TangTa t in kq)
            {
                TT_TaXepLoai(db, t, kq.IndexOf(t), luuY);
                foreach (TT_PhTa p in t.Ph.Where(x => x.Loai == LoaiHe.KhoangDem)) TT_TaGop(t, p);
                // Phòng nhỏ kín chỉ mở ra khoang đệm mà bộ nhận vùng bỏ, không phải WC: đoán là giếng thang máy
                foreach (TT_PhTa p in t.Ph.Where(x => x.Loai == null && x.P.LyDoBo != "" && !x.P.LyDoBo.Contains("WC") && x.Bac < TT_TA_BAC && x.A > 1.5 && x.A < 9))
                {
                    List<CuaMp> c = t.Mb.Cua.FindAll(x => x.Loai == LoaiVach.Cua && (x.A == p.I || x.B == p.I));
                    if (c.Count == 1 && t.Ph.Exists(d => d.Loai == LoaiHe.KhoangDem && d.Gop.Contains(c[0].A == p.I ? c[0].B : c[0].A))) { p.Loai = LoaiHe.GiengThang; p.Vi = "đoán: ô kín nhỏ chỉ mở ra khoang đệm"; }
                }
                foreach (TT_PhTa p in t.Ph.Where(x => x.Loai != null)) TT_TaCua(t, p);
            }
            for (int i = 1; i < kq.Count; i++) if (!TT_TaCan(kq, i)) luuY.Add(TangTa.Ten(kq[i].Ten).ToLower() + ": không khớp được vị trí với mặt bằng tầng khác, đang canh theo góc nhà. Soát xem các buồng có nối đúng tầng không.");
            return kq;
        }

        // Các mã trong một danh sách cùng dạng: "KHỐI A, B", "KHỐI 1 VÀ 2", "KHỐI A VÀ KHỐI B", "THÁP T1, T2". Không phải mã khối: "KHỐI A - A01" (mã tờ), "- M&E", "- P.C.C.C", ", S=850M2", "- 1/100", "+3.600"
        // "KIẾN TRÚC" không phải trục, "GIAI ĐOẠN" không phải đoạn, "HÚT KHÓI" không phải khối.
        static readonly Regex TT_TA_TRUC = new Regex(@"(?<!\b(?:KIEN|CAU)\s+)\bTRUC\s*((?:[A-Z]{0,2}\d{1,3}|[A-Z]{1,2})(?:\s*[-–/]\s*(?:[A-Z]{0,2}\d{1,3}|[A-Z]{1,2}))*)\b"),
            TT_TA_KHOI = new Regex(@"(?<!\b(?:GIAI|CONG|HUT|BAO|CHONG|THOAT|XA|NGAN|CHAN|DAU|DO)\s+)\b(PHAN|KHU|KHOI|DOAN|BLOCK|THAP|TOA)(?:\s+(?:NHA|VUC))?\s*(?:(?<m>\d{1,3})\b(?:NOI(?<m>(?:(?<=[-–])0|(?<=(?:[,;&+/]|\bVA|\bDEN)\s*)0)?[1-9]\d?)\b(?!\s*TANG\b(?!\s*\d)|\.\d|,\d{2}|\s*[/:]\s*\d{2}|\s*(?:M|CAN|PHONG|GIUONG|NGUOI|CHO|XE|LAN)\b))*|(?<m>[A-Z]\d{1,3})\b(?:NOI(?<m>[A-Z][1-9]\d?)\b)*|(?<m>[A-Z])\b(?:NOI(?!M\s*[&/]\s*E\b)(?<m>[A-Z])\b(?!\s*=|\s*:\s*\d|\.\s?[A-Z\d]))*)".Replace("NOI", @"(?<n>\s*(?:[,;&/~÷–-]|(?<!\s)\+|\+(?!\d)|\b(?:VA|DEN|TOI)\b)\s*)(?:\1\s+)?"));
        /// Mã khối, khu, phần... ghi trong tên mặt bằng: "KHỐI A, B" ⇒ "KHOI A", "KHOI B"; "KHỐI 1-3" ⇒ cả ba.
        static List<string> TT_TaMa(TT_TangTa t)
        {
            List<string> kq = new List<string>(); string chu = ChuVn.BoDau(t.Mb.Chu).ToUpperInvariant();
            foreach (Match x in TT_TA_KHOI.Matches(chu))
            {
                CaptureCollection ma = x.Groups["m"].Captures, noi = x.Groups["n"].Captures;
                for (int i = 0; i < ma.Count; i++)
                {
                    if (i > 0 && noi[i - 1].Value.Contains("/") && Regex.IsMatch(x.Groups[1].Value, "PHAN|KHU|DOAN") && char.IsDigit(ma[i].Value[0])) break; // "PHẦN 1/2": tờ 1 trên 2
                    Func<string, string> dau = s => Regex.Replace(s, @"\d+$|(?<=^)[A-Z]$", ""); Func<string, int> so = s => char.IsDigit(s[s.Length - 1]) ? int.Parse(Regex.Match(s, @"\d+$").Value) : s[0];
                    Func<int, string> ghi = v => x.Groups[1].Value + " " + dau(ma[i].Value) + (char.IsDigit(ma[i].Value[ma[i].Length - 1]) ? v.ToString() : ((char)v).ToString());
                    int b = so(ma[i].Value), a = i > 0 && Regex.IsMatch(noi[i - 1].Value, "[~÷–-]|DEN|TOI") && dau(ma[i].Value) == dau(ma[i - 1].Value) ? so(ma[i - 1].Value) + 1 : b;
                    for (int v = Math.Min(a, b); v <= b; v++) kq.Add(ghi(v));
                }
            }
            foreach (Match x in TT_TA_TRUC.Matches(chu))                // "TRỤC 1-5" ⇒ bốn nhịp 1, 2, 3, 4: chung một trục biên ("5-9") vẫn là hai mảnh, chồng nhau ("3-9") thì không; trục số và trục chữ so riêng
                foreach (string p in x.Groups[1].Value.Split('/'))
                {
                    Match a = Regex.Match(p, @"^\s*([A-Z]*?)(\d+|[A-Z])\s*(?:[-–]\s*\1(\d+|[A-Z])\s*)?$"); string d = a.Groups[2].Value, c = a.Groups[3].Success ? a.Groups[3].Value : d;
                    if (!a.Success || char.IsDigit(d[0]) != char.IsDigit(c[0])) { kq.Add("TRUC " + p.Trim()); continue; }
                    bool so = char.IsDigit(d[0]); int u = so ? int.Parse(d) : d[0], v = so ? int.Parse(c) : c[0];
                    for (int i = Math.Min(u, v); i < Math.Max(u, v) || i == u && u == v; i++) kq.Add("TRUC" + a.Groups[1].Value + (so ? "1 " : "A ") + i);
                }
            return kq.Distinct().ToList();
        }
        /// Hai khối nhà (khối, block, tháp, toà) có danh sách tầng khác nhau trong một cửa sổ: nối chung thì khối thấp tính theo số tầng khối cao, nên dừng.
        /// Mặt bằng ghi nhiều khối là mặt bằng chung: tính cho từng khối nó ghi, nhưng khối chỉ có mặt bằng chung thì không đem ra so.
        static void TT_TaKhoiNha(List<TT_TangTa> ds)
        {
            Dictionary<string, List<string>> tang = new Dictionary<string, List<string>>(); HashSet<string> rieng = new HashSet<string>();
            foreach (TT_TangTa t in ds)
            {
                List<string> khoi = TT_TaMa(t).FindAll(x => Regex.IsMatch(x, "^(KHOI|BLOCK|THAP|TOA) "));
                if (khoi.Count == 1) rieng.Add(khoi[0]);
                foreach (string k in khoi)
                {
                    if (!tang.ContainsKey(k)) tang[k] = new List<string>();
                    tang[k].AddRange(TT_TaKhoaTang(t));
                }
            }
            foreach (var g in tang.Where(x => rieng.Contains(x.Key)).GroupBy(x => x.Key.Split(' ')[0]))
                if (g.Select(x => TangTa.Gon(x.Value)).Distinct().Count() > 1)
                    throw new System.Exception("cửa sổ có nhiều khối nhà, danh sách tầng khác nhau: " + string.Join("; ", g.Select(x => x.Key.Replace("KHOI", "KHỐI").Replace("THAP", "THÁP").Replace("TOA", "TOÀ") + " " + TangTa.Goi(TangTa.Gon(x.Value)))) + ". Quét từng khối một, xuất xong khối này mới quét khối kia; tên tầng ghi sai thì sửa tên mặt bằng");
        }

        /// Tên hai mặt bằng ghi hai phần, khu, khối, đoạn, block, tháp, toà, trục khác nhau. Có mã chung ("KHỐI A, B" và "KHỐI B") thì không phải hai mảnh.
        static bool TT_TaKhacManh(TT_TangTa a, TT_TangTa b)
        {
            ILookup<string, string> ma = TT_TaMa(a).ToLookup(x => x.Split(' ')[0]), mb = TT_TaMa(b).ToLookup(x => x.Split(' ')[0]);
            return ma.Any(g => mb.Contains(g.Key) && !g.Intersect(mb[g.Key]).Any());
        }

        /// Hai buồng ở hai tầng cách nhau dưới mức này (m) là một buồng.
        static double TT_TaGanNhau(TT_PhTa p, TT_PhTa q) { return Math.Max(TT_TA_BUONG, Math.Min(Math.Min(p.W, p.H), Math.Min(q.W, q.H)) / 2); }

        /// Cửa sổ có cả TẦNG 1 và LẦU 1, không có trệt: lầu n là tầng n+1.
        static void TT_TaLau(List<TT_TangTa> ds, List<string> luuY)
        {
            List<TT_TangTa> lau = ds.FindAll(t => Regex.IsMatch(ChuVn.BoDau(t.Mb.Chu).ToUpperInvariant(), @"\bLAU\b(?!.*\bTANG\b)"));
            if (!lau.Exists(t => TT_TaKhoaTang(t).Contains("1")) || !ds.Exists(t => !lau.Contains(t) && TT_TaKhoaTang(t).Contains("1")) || ds.Exists(t => TT_TaKhoaTang(t).Contains(TangTa.TRET))) return;
            foreach (TT_TangTa t in lau) t.Ten = TangTa.Gon(TT_TaKhoaTang(t).Select(k => Regex.Replace(k, @"^\d+", m => (int.Parse(m.Value) + 1).ToString())));
            luuY.Add("Bản vẽ có cả tầng 1 và lầu 1: máy tính lầu 1 là tầng 2, lầu 2 là tầng 3, cứ thế lên. Khác thì sửa ở cột Tầng của bảng cửa.");
        }

        static string TT_TaTenTang(MatBangMp mb, List<string> luuY)
        {
            string t = mb.Ten;
            if (t == "" && mb.Chu == "") { luuY.Add("Không đọc được tên mặt bằng: đây là tầng mấy, tầng hầm hay tầng nổi? Ghi tên dưới hình (vd MẶT BẰNG TẦNG HẦM) rồi chạy lại. Đang tính tạm như tầng 1, sửa ở cột Tầng của bảng cửa."); return "1"; }
            bool sot; string day = TangTa.TrongTen(mb.Chu, out sot);
            if (day != "")
            {
                if (sot) luuY.Add("\"" + mb.Chu + "\": máy chỉ đọc được " + TangTa.Goi(day) + ", phần còn lại chưa tính. Sửa ở cột Tầng của bảng cửa.");
                return day;
            }
            bool thuongMai = t == "MAI" && Regex.IsMatch(ChuVn.BoDau(mb.Chu), @"\bTHUONG\s+MAI\b", RegexOptions.IgnoreCase); // bỏ dấu thì "MẠI" trùng "MÁI"
            if (t == "LUNG" || t == "MAI" && !thuongMai) return t == "LUNG" ? "LỬNG" : "MÁI";
            Match m = Regex.Match(t, @"^(HAM|T|L)(\d+)$");
            if (m.Success)
            {
                string so = (m.Groups[1].Value == "HAM" ? "B" : "") + m.Groups[2].Value;
                luuY.Add("\"" + mb.Chu + "\": máy đoán là tầng " + so + ". Khác thì sửa ở cột Tầng của bảng cửa.");
                return so;
            }
            luuY.Add("\"" + mb.Chu + "\" không ghi tầng nào máy đọc được. Gõ tầng vào cột Tầng của bảng cửa, chưa gõ thì chưa tính được.");
            return thuongMai ? "THƯƠNG MẠI" : t.Replace('-', ' ');
        }

        static void TT_TaXepLoai(Database db, TT_TangTa t, int thu, List<string> luuY)
        {
            MatBangMp mb = t.Mb;
            List<int> bac = new List<int>(); Dictionary<int, List<string>> chu = new Dictionary<int, List<string>>(); List<KeyValuePair<Point2d, string>> nhanPa = new List<KeyValuePair<Point2d, string>>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                NenKhoi nk = DungNenKhoi(db, tr, false, mb.H);
                foreach (Point2d[] s in nk.Bac) bac.Add(mb.PhongTai((s[0].X + s[1].X) / 2 * mb.M - mb.GocX, (s[0].Y + s[1].Y) / 2 * mb.M - mb.GocY));
                foreach (KeyValuePair<Point2d, string> c in nk.Chu)
                {
                    int i = mb.PhongTai(c.Key.X * mb.M - mb.GocX, c.Key.Y * mb.M - mb.GocY);
                    if (i < 0) continue;
                    if (TT_TaLaPa(c.Value))
                    {
                        nhanPa.Add(c);                                  // khoang đệm vẽ thêm chờm lên vùng lớn: nhãn là của vùng nhỏ nhất
                        i = Enumerable.Range(0, mb.Phong.Count).Where(j => mb.Phong[j].Trong(c.Key.X * mb.M - mb.GocX, c.Key.Y * mb.M - mb.GocY)).OrderBy(j => mb.Phong[j].A()).DefaultIfEmpty(i).First();
                    }
                    if (!chu.ContainsKey(i)) chu[i] = new List<string>();
                    chu[i].Add(Regex.Replace(c.Value, @"\s+", " ").Trim());
                }
                t.CanhCua = nk.DuongCua.ConvertAll(s => new Point2d[] { TT_TaCb(mb, s[0]), TT_TaCb(mb, s[1]) });
                TT_TaCuaSot(t, nk);
                tr.Commit();
            }
            for (int i = 0; i < mb.Phong.Count; i++)
            {
                PhongMp p = mb.Phong[i]; int i0 = i;
                List<string> c = chu.ContainsKey(i) ? chu[i] : new List<string>();
                double x0 = p.Bien.Min(q => q[0]), x1 = p.Bien.Max(q => q[0]), y0 = p.Bien.Min(q => q[1]), y1 = p.Bien.Max(q => q[1]);
                TT_PhTa h = new TT_PhTa { Mb = mb, T = thu, I = i, Bac = bac.Count(b => b == i), X = (x0 + x1) / 2, Y = (y0 + y1) / 2, A = p.A(), W = x1 - x0, H = y1 - y0 };
                h.Gop.Add(i);
                Func<Regex, string> co = r => c.Concat(new string[] { p.Ten }).FirstOrDefault(s => s.Length <= 60 && r.IsMatch(PhanLoaiHk.Chuan(s)));
                string pa = c.Concat(new string[] { p.Ten }).FirstOrDefault(s => s.Length <= 60 && TT_TaLaPa(s)), dem = co(TT_TA_DEM), sanh = co(TT_TA_SANH), gieng = co(TT_TA_GIENG), thang = co(TT_TA_THANG);
                if (gieng != null && TT_TA_MAY.IsMatch(PhanLoaiHk.Chuan(gieng))) gieng = null;
                h.Pa = pa != null; h.To = gieng != null && h.A >= TT_TA_GIENG_MAX && dem == null && sanh == null && thang == null; h.Ccc = co(TT_TA_CCC) != null; h.Ho = p.LyDoBo.Contains("thang hở");
                bool wc = p.LyDoBo.Contains("WC"), khongTen = TT_TA_KT.IsMatch(p.Ten) || p.LyDoBo != "" || h.Pa;
                if (dem != null || sanh != null) { h.Loai = LoaiHe.KhoangDem; h.Ten = dem ?? sanh; h.Sanh = dem == null; }
                else if (thang != null && !(gieng != null && h.Bac < TT_TA_BAC)) { h.Loai = LoaiHe.BuongThang; h.Ten = thang; }
                else if (gieng != null && h.Bac < TT_TA_BAC && h.A < TT_TA_GIENG_MAX) { h.Loai = LoaiHe.GiengThang; h.Ten = gieng; }
                else if (!wc && (p.LyDoBo.Contains("buồng thang") && (h.Bac >= TT_TA_BAC || !p.LyDoBo.Contains("thang máy")) || h.Bac >= TT_TA_BAC && khongTen && h.A < 40)) { h.Loai = LoaiHe.BuongThang; h.Vi = h.Bac >= TT_TA_BAC ? "có " + h.Bac + " nét bậc thang" : "hình buồng thang"; }
                else if (p.LyDoBo.Contains("thang máy") && h.A < 12) { h.Loai = LoaiHe.GiengThang; h.Vi = "hình giếng thang máy"; }
                else if (h.Pa && h.A < TT_TA_DEM_MAX && PhanLoaiHk.Nhom(p.Ten) != NhomHk.Gara) h.Loai = LoaiHe.KhoangDem;
                else if (h.Pa)
                {
                    KeyValuePair<Point2d, string> nh = nhanPa.FirstOrDefault(k => mb.PhongTai(k.Key.X * mb.M - mb.GocX, k.Key.Y * mb.M - mb.GocY) == i0);
                    luuY.Add("Nhãn áp dư \"" + pa + "\" ở " + ToaDoGon(nh.Key) + " nằm trong vùng " + p.Ten + " " + SoVn.VietGon(h.A, 0) + " m²: vùng này gộp cả khoang đệm nên chưa tính tăng áp. Vẽ polyline kín quanh khoang đệm trên layer " + LAYER_VUNG + " rồi chạy lại.");
                }
                if (h.Ten != "") h.Vi = p.TenMay && h.Ten == p.Ten && !c.Contains(p.Ten) ? "có vế thang, bản vẽ không ghi tên" : "chữ \"" + h.Ten + "\"";
                if (h.Pa) h.Vi = (h.Vi == "" ? "" : h.Vi + ", ") + "nhãn áp dư \"" + pa + "\"";
                t.Ph.Add(h);
            }
        }
        /// Nhãn áp dư vùng tăng áp, vd "20-50PA"; "400-500PA" là cột áp quạt.
        static bool TT_TaLaPa(string s)
        {
            Match m = TT_TA_PA.Match(PhanLoaiHk.Chuan(s));
            return m.Success && double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) >= HangSo.So(PhienTangAp.DU_LIEU, "dp_min") && double.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) <= HangSo.So(PhienTangAp.DU_LIEU, "dp_max");
        }
        static Point2d TT_TaCb(MatBangMp mb, Point2d p) { return new Point2d(p.X * mb.M - mb.GocX, p.Y * mb.M - mb.GocY); }

        /// Ký hiệu cửa có trên bản vẽ mà nền chung không ghép được ô (tường nghiêng, cửa lồng sâu): cạnh hộp ký hiệu nằm dọc ranh giữa hai phòng thì là cửa của hai phòng đó.
        static void TT_TaCuaSot(TT_TangTa t, NenKhoi nk)
        {
            MatBangMp mb = t.Mb;
            List<double[]> hop = new List<double[]>(nk.HopCua);
            TT_TaHopCua((BlockTableRecord)nk.Tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(nk.Db), OpenMode.ForRead), nk.Tr, Matrix3d.Identity, 0, mb.H, hop);
            foreach (double[] h in hop)
            {
                Point2d a = TT_TaCb(mb, new Point2d(h[0], h[1])), b = TT_TaCb(mb, new Point2d(h[2], h[3]));
                double w = b.X - a.X, c = b.Y - a.Y, r = Math.Min(w, c);
                bool doi = Math.Max(w, c) > 1.7 * r;                    // hai cánh: hộp dài gấp đôi, ô nằm dọc cạnh dài
                if (r < 0.55 || r > 1.4 || Math.Max(w, c) > (doi ? 2.3 : 1.35) * r) continue;
                Point2d[] g = { a, new Point2d(b.X, a.Y), b, new Point2d(a.X, b.Y) };
                if (mb.Cua.Exists(k => k.X > a.X - 0.35 && k.X < b.X + 0.35 && k.Y > a.Y - 0.35 && k.Y < b.Y + 0.35)) continue; // ô đã đọc
                if (h.Length > 4 && !doi) r /= h[4];
                CuaMp tot = null;
                for (int i = 0; i < 4; i++)
                {
                    Point2d p = g[i], q = g[(i + 1) % 4], m = p + (q - p) * 0.5;
                    if (doi && p.GetDistanceTo(q) < 1.5 * r) continue;
                    Vector2d u = (q - p).GetNormal(), n = new Vector2d(-u.Y, u.X); // n: vào trong hộp
                    int trong = mb.PhongTai(m.X + n.X * 0.4, m.Y + n.Y * 0.4), ngoai = -1;
                    foreach (double x in new double[] { 0.15, 0.3, 0.45 }) if (ngoai < 0) ngoai = mb.PhongTai(m.X - n.X * x, m.Y - n.Y * x);
                    if (trong < 0 || ngoai < 0 || trong == ngoai) continue;
                    Func<Point2d, bool> sat = z => mb.Phong[trong].ToiRanh(z.X, z.Y) < 0.25 && mb.Phong[ngoai].ToiRanh(z.X, z.Y) < 0.4;
                    if (!sat(p + (q - p) * 0.1) || !sat(q + (p - q) * 0.1)) continue;
                    if (tot != null) { tot = null; break; }                // hai cạnh cùng dọc ranh: không biết ô ở cạnh nào
                    tot = new CuaMp { Loai = LoaiVach.Cua, X = m.X, Y = m.Y, Rong = doi ? Math.Max(w, c) : r, Canh = r, Ux = u.X, Uy = u.Y, A = trong, B = ngoai, MoVe = trong };
                }
                if (tot != null) mb.Cua.Add(tot);
            }
        }

        /// Hộp bao (WCS, đơn vị bản vẽ) của block cửa theo tên block hoặc layer: cửa vẽ cung bằng polyline thì bộ nhận vùng không thấy là cửa.
        static void TT_TaHopCua(BlockTableRecord b, Transaction tr, Matrix3d tf, int sau, double[] khung, List<double[]> hop)
        {
            foreach (ObjectId id in b)
            {
                BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                if (br == null || !br.Visible || br is Table) continue;
                double[] h;
                try { h = HopWcs(br.GeometricExtents, tf); } catch (System.Exception) { continue; } // block rỗng
                if (h[2] < khung[0] || h[0] > khung[2] || h[3] < khung[1] || h[1] > khung[3]) continue;
                BlockTableRecord con = (BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead);
                string ten = br.IsDynamicBlock ? ((BlockTableRecord)tr.GetObject(br.DynamicBlockTableRecord, OpenMode.ForRead)).Name : con.Name;
                if (TT_TA_CUA.IsMatch(ChuVn.BoDau(ten + " " + br.Layer).ToUpperInvariant()))
                {
                    Vector3d u = Vector3d.XAxis.TransformBy(tf * br.BlockTransform).GetNormal();
                    hop.Add(new double[] { h[0], h[1], h[2], h[3], Math.Abs(u.X) + Math.Abs(u.Y) }); // số cuối: hộp vuông xoay nghiêng phình ra chừng ấy lần
                }
                else if (sau < SAU_TOI_DA) TT_TaHopCua(con, tr, tf * br.BlockTransform, sau + 1, khung, hop);
            }
        }

        /// Khoang đệm bị bộ nhận vùng cắt khúc: gộp phòng nối qua ô trống không cửa, không có tên, chỉ còn mở vào buồng này, ra chỗ chưa có vùng hoặc vào giếng, thang.
        static void TT_TaGop(TT_TangTa t, TT_PhTa p)
        {
            MatBangMp mb = t.Mb;
            for (bool them = true; them; )
            {
                them = false;
                foreach (CuaMp c in mb.Cua.Where(x => x.Loai == LoaiVach.LoMo && p.Gop.Contains(x.A) != p.Gop.Contains(x.B)).ToList())
                {
                    int j = p.Gop.Contains(c.A) ? c.B : c.A;
                    if (j < 0 || t.Ph[j].Loai != null || !TT_TA_KT.IsMatch(mb.Phong[j].Ten) || t.Ph[j].A > p.A) continue;
                    if (mb.Cua.Exists(x => (x.A == j || x.B == j) && x.Loai != LoaiVach.Kinh && !TT_TaVeDem(t, p, x.A == j ? x.B : x.A))) continue;
                    p.Gop.Add(j); them = true;
                }
            }
        }
        static bool TT_TaVeDem(TT_TangTa t, TT_PhTa p, int k)
        {
            return k < 0 || p.Gop.Contains(k) || t.Ph[k].Loai == LoaiHe.BuongThang || t.Ph[k].Loai == LoaiHe.GiengThang || t.Mb.Phong[k].LyDoBo != "" && !t.Mb.Phong[k].LyDoBo.Contains("WC");
        }

        // ---------- cửa ----------

        static void TT_TaCua(TT_TangTa t, TT_PhTa p)
        {
            MatBangMp mb = t.Mb;
            p.Cua.Clear(); p.Nhac.Clear();
            List<string> tang = TT_TaKhoaTang(t);
            bool tret = tang.Contains("1") || tang.Contains(TangTa.TRET);
            foreach (CuaMp c in mb.Cua.Where(x => p.Gop.Contains(x.A) != p.Gop.Contains(x.B) && x.Loai != LoaiVach.Kinh))
            {
                int ben = p.Gop.Contains(c.A) ? c.B : c.A;
                TT_PhTa b = ben < 0 ? null : t.Ph[ben];
                bool tm = p.Loai == LoaiHe.GiengThang || b != null && b.Loai == LoaiHe.GiengThang, khongCanh = double.IsNaN(c.Canh);
                string ten = b == null ? "chỗ chưa có vùng" : b.Loai == LoaiHe.BuongThang ? "buồng thang" : b.Loai == LoaiHe.GiengThang ? "thang máy" : b.Loai == LoaiHe.KhoangDem ? b.Sanh ? "sảnh thang" : "khoang đệm" : b.P.HanhLang ? "hành lang"
                    : b.P.LyDoBo.Contains("WC") ? "WC" : TT_TA_KT.IsMatch(b.P.Ten) || b.P.LyDoBo != "" || PhanLoaiHk.Nhom(b.P.Ten) == NhomHk.ChuaRo ? "phòng bên" : b.P.Ten.ToLower();
                string cho = SoVn.VietGon(c.Rong, 2) + " m";
                if (!tm && c.Loai == LoaiVach.LoMo) { p.Nhac.Add("có ô trống " + cho + " sang " + ten + " mà không có cửa: vùng tăng áp phải kín, chưa tính ô này"); continue; }
                if (!tm && khongCanh && !c.Chac) { if (c.Rong > 0.6) p.Nhac.Add("có ô " + cho + " sang " + ten + " không thấy cánh cửa: chưa tính, là cửa thì thêm dòng ở bảng cửa"); continue; }
                double rong = c.Rong, lon = double.NaN; int canh = 1;
                if (tm) { if (khongCanh && rong > 1.5) { rong = 1; p.Nhac.Add("cửa thang máy không đọc được cỡ (ô " + cho + "): máy đặt rộng 1 m"); } }
                else
                {
                    List<double> d = TT_TaCanh(t, c);
                    double tong = d.Sum();
                    if (d.Count == 0) { canh = khongCanh ? rong > 1.2 ? 2 : 1 : c.Canh < 0.65 * rong && Math.Abs(2 * c.Canh - rong) < 0.2 ? 2 : 1; tong = khongCanh ? rong : canh * c.Canh; }
                    else { canh = d.Count; if (canh == 2 && d.Max() > 1.1 * tong / 2) lon = d.Max(); }
                    if (rong - tong > 0.15 || tong - rong > 0.05)      // ô tường rộng hơn cửa (khung, vách bù) hoặc bị khung đè hẹp lại: theo cánh, khung 0,1 m là quy ước
                    {
                        rong = Math.Round(tong + (rong > tong ? 0.1 : 0), 2);
                        p.Nhac.Add("cửa sang " + ten + ": ô tường đọc " + cho + ", lấy theo cánh cửa " + SoVn.VietGon(rong, 2) + " m");
                    }
                }
                CuaTa o = new CuaTa { Loai = tm ? CuaTa.THANG_MAY : CuaTa.VAO, Rong = SoVn.VietGon(rong, 2), Cao = TT_TA_CAO_CUA, Canh = canh.ToString(CultureInfo.InvariantCulture), Sl = "1" };
                if (!double.IsNaN(lon)) o.RongCanh = SoVn.VietGon(Math.Min(lon, rong), 2);
                if (!tm) o.Mo = c.MoVe == -2 ? "" : CuaTa.MO[p.Gop.Contains(c.MoVe) ? 0 : 1];
                if (p.Loai == LoaiHe.BuongThang && tret && b == null && TT_TaNgoaiTroi(mb, c)) { o.Loai = CuaTa.NGOAI; ten = "ngoài trời"; }
                o.Ten = tm ? p.Loai == LoaiHe.GiengThang ? "Cửa tầng" : "Cửa thang máy" : (ten == "buồng thang" || ten == "WC" || b == null ? "Cửa sang " : "Cửa từ ") + ten;
                if (!tm && (ten == "WC" || b != null && b.Loai == null && b.A < 30 && TT_TA_PHU.IsMatch(PhanLoaiHk.Chuan(b.P.Ten)))) o.Loai = CuaTa.PHU; // D.11 xét lối vào thang, không phải cửa WC, phòng kỹ thuật; kho từ 30 m² (quy ước) và phòng không tên vẫn là cửa vào
                p.Cua.Add(new TT_CuaTa { O = o, X = c.X, Y = c.Y, Ben = ben });
            }
        }

        /// Bề rộng từng cánh trong ô c, m. Đường ngưỡng và cánh vẽ chồng nhau tính một.
        static List<double> TT_TaCanh(TT_TangTa t, CuaMp c)
        {
            List<double[]> d = new List<double[]>();
            foreach (Point2d[] s in t.CanhCua)
            {
                double a = (s[0].X - c.X) * c.Ux + (s[0].Y - c.Y) * c.Uy, b = (s[1].X - c.X) * c.Ux + (s[1].Y - c.Y) * c.Uy, dai = s[0].GetDistanceTo(s[1]);
                double lech = Math.Abs(((s[0].X + s[1].X) / 2 - c.X) * c.Uy - ((s[0].Y + s[1].Y) / 2 - c.Y) * c.Ux);
                if (dai < 0.25 || Math.Abs(b - a) < 0.94 * dai || lech > 0.4 || Math.Abs(a + b) / 2 > c.Rong / 2) continue;
                double x0 = Math.Min(a, b), x1 = Math.Max(a, b);
                double[] cu = d.Find(x => Math.Min(x[1], x1) - Math.Max(x[0], x0) > 0.5 * Math.Min(x1 - x0, x[1] - x[0]));
                if (cu == null) d.Add(new double[] { x0, x1 }); else if (x1 - x0 > cu[1] - cu[0]) { cu[0] = x0; cu[1] = x1; }
            }
            return d.Count > 2 ? new List<double> { c.Rong / 2, c.Rong / 2 } : d.ConvertAll(x => x[1] - x[0]);
        }

        /// Từ ô cửa nhìn thẳng ra phía không có phòng, 30 m không gặp tường, cửa nào.
        static bool TT_TaNgoaiTroi(MatBangMp mb, CuaMp c)
        {
            double s = c.B < 0 ? -1 : 1, x = -c.Uy * s, y = c.Ux * s;   // phía A là +(-Uy, Ux), như TT_MpCua
            return !mb.Vach.BiChan(c.X + x * 0.6, c.Y + y * 0.6, c.X + x * 30, c.Y + y * 30, LoaiVach.TatCa);
        }

        // ---------- nối các tầng ----------

        /// Độ dời đưa mặt bằng k về toạ độ chung: thử mọi cặp phòng cùng cỡ với ba tầng dưới, lấy độ dời có nhiều phòng trùng nhất; hoà thì gần độ lệch của góc nhà. false: không trùng phòng nào.
        static bool TT_TaCan(List<TT_TangTa> ds, int k)
        {
            TT_TangTa t = ds[k]; double nhat = 0;
            double gx = t.Ph.Min(p => p.X - p.W / 2), gy = t.Ph.Min(p => p.Y - p.H / 2);
            for (int q = k - 1; q >= Math.Max(0, k - 3); q--)
            {
                TT_TangTa d = ds[q];
                double lx = d.Ph.Min(p => p.X - p.W / 2) - gx, ly = d.Ph.Min(p => p.Y - p.H / 2) - gy;
                if (nhat == 0) { t.Dx = d.Dx + lx; t.Dy = d.Dy + ly; }
                foreach (TT_PhTa a in t.Ph)
                    foreach (TT_PhTa b in d.Ph)
                    {
                        if (Math.Abs(a.W - b.W) > 0.25 || Math.Abs(a.H - b.H) > 0.25 || Math.Abs(a.A - b.A) > 0.05 * b.A) continue;
                        KiemEsc();
                        double dx = b.X - a.X, dy = b.Y - a.Y, diem = -1e-3 * Math.Min(500, Math.Abs(dx - lx) + Math.Abs(dy - ly));
                        foreach (TT_PhTa x in t.Ph)
                        {
                            TT_PhTa y = d.Ph.Find(z => Math.Abs(x.X + dx - z.X) < 0.3 && Math.Abs(x.Y + dy - z.Y) < 0.3 && Math.Abs(x.A - z.A) < 0.1 * z.A);
                            if (y != null) diem += x.Loai != null && x.Loai == y.Loai ? 3 : 1;
                        }
                        if (diem > nhat) { nhat = diem; t.Dx = d.Dx + dx; t.Dy = d.Dy + dy; }
                    }
            }
            return t.Khop = nhat > 0;
        }

        /// Buồng ở điểm (X, Y) chung của tầng t.
        static TT_PhTa TT_TaTai(TT_TangTa t, double x, double y) { int i = t.Mb.PhongTai(x - t.Dx, y - t.Dy); return i < 0 ? null : t.Ph[i]; }

        /// Buồng tại điểm bấm (WCS, m); null: không có phòng nào đọc được ở đó.
        static TT_PhTa TT_TaTaiWcs(List<TT_TangTa> ds, double x, double y, out TT_TangTa tang)
        {
            tang = ds.Find(t => TT_HkTrong(t.Mb.H, new Point2d(x / t.Mb.M, y / t.Mb.M)));
            if (tang == null) return null;
            int i = tang.Mb.PhongTai(x - tang.Mb.GocX, y - tang.Mb.GocY);
            return i < 0 ? null : tang.Ph[i];
        }

        /// Các hệ của công trình từ phòng đã xếp loại và các lần bấm của người dùng. ke: câu kể máy đã nhận gì.
        static List<HeTa> TT_TaLap(List<TT_TangTa> ds, List<string> ke)
        {
            HashSet<TT_PhTa> chon = new HashSet<TT_PhTa>(), khong = new HashSet<TT_PhTa>();
            bool coPa = ds.Exists(t => t.Ph.Exists(p => p.Pa));
            Action<TT_TangTa, TT_PhTa, LoaiHe?, bool> khap = delegate(TT_TangTa t0, TT_PhTa p0, LoaiHe? loai, bool tay) // cùng chỗ ở mọi tầng
            {
                foreach (TT_TangTa t in ds)
                {
                    TT_PhTa p = t == t0 ? p0 : TT_TaTai(t, p0.X + t0.Dx, p0.Y + t0.Dy);
                    if (p == null || t != t0 && p.Loai != p0.Loai && (p.Loai != null || p.P.LyDoBo == "" && !p.To && !TT_TA_KT.IsMatch(p.P.Ten))) continue; // tầng kia là phòng khác
                    if (t != t0 && TT_TaSanhHam(ds, p, chon) != TT_TaSanhHam(ds, p0, chon)) continue;
                    if (loai == null) { khong.Add(p); chon.Remove(p); continue; }
                    if (t != t0 && !tay && p.Loai != loai) continue;
                    khong.Remove(p); chon.Add(p);
                    if (p.Loai != loai) { p.Vi = "người dùng bấm chọn"; }
                }
            };
            foreach (TT_TangTa t in ds)
                foreach (TT_PhTa p in t.Ph)
                    if (p.Loai != null && (coPa ? p.Pa : !p.Ho && !p.Vi.StartsWith("đoán", StringComparison.Ordinal) && (!p.Sanh || p.Ccc || t.Ten.StartsWith("B", StringComparison.Ordinal)))) khap(t, p, p.Loai, false);
            foreach (TT_BamTa b in ttTaBam)
            {
                TT_TangTa t; TT_PhTa p = TT_TaTaiWcs(ds, b.X, b.Y, out t);
                if (p == null) continue;
                List<TT_PhTa> truoc = chon.ToList();
                khap(t, p, b.Loai, true);
                if (b.Loai != null) foreach (TT_PhTa x in chon.Where(x => x == p || !truoc.Contains(x) && x.Loai != b.Loai).ToList()) { x.Loai = b.Loai; TT_TangTa tx = ds[x.T]; if (b.Loai == LoaiHe.KhoangDem) TT_TaGop(tx, x); }
            }
            foreach (TT_TangTa t in ds) foreach (TT_PhTa p in t.Ph.Where(x => x.Loai != null)) TT_TaCua(t, p); // loại của phòng bên có thể vừa đổi

            // Gom: cùng loại, trùng chỗ; không thì cùng một tên riêng
            List<List<TT_PhTa>> he = new List<List<TT_PhTa>>();
            Func<TT_PhTa, double> cx = p => p.X + ds[p.T].Dx, cy = p => p.Y + ds[p.T].Dy;
            Func<TT_PhTa, TT_PhTa, double> xa = (p, q) => Math.Sqrt((cx(p) - cx(q)) * (cx(p) - cx(q)) + (cy(p) - cy(q)) * (cy(p) - cy(q)));
            foreach (TT_PhTa p in chon.OrderBy(x => x.T).ThenBy(x => Math.Round(x.X)).ThenBy(x => x.Y))
            {
                List<List<TT_PhTa>> co = he.FindAll(h => h[0].Loai == p.Loai && h.TrueForAll(q => q.T != p.T && !TT_TaKhacManh(ds[q.T], ds[p.T])) && TT_TaSanhHam(ds, h[0], chon) == TT_TaSanhHam(ds, p, chon));
                List<TT_PhTa> v = co.Where(h => h.Exists(q => xa(p, q) < TT_TaGanNhau(p, q))).OrderBy(h => h.Min(q => xa(p, q))).FirstOrDefault()
                    ?? co.Find(h => p.Ten != "" && Regex.IsMatch(p.Ten, @"\d") && h[0].Ten == p.Ten);
                if (v == null) he.Add(new List<TT_PhTa> { p }); else v.Add(p);
            }
            // Cùng chỗ, không chung tầng nào, chỉ khác phần ghi trong tên ("TẦNG HẦM KHU A", "TẦNG 1-5 KHU B"): tách ra là thiếu tầng, nên nối và kể ra
            for (int i = 0; i < he.Count; i++)
                for (int j = he.Count - 1; j > i; j--)
                {
                    List<TT_PhTa> a = he[i], b = he[j]; Func<List<TT_PhTa>, IEnumerable<string>> tang = h => h.SelectMany(p => TT_TaKhoaTang(ds[p.T])), ten = h => h.Select(p => "\"" + ds[p.T].Mb.Chu + "\"").Distinct();
                    if (a[0].Loai != b[0].Loai || tang(a).Intersect(tang(b)).Any() || TT_TaSanhHam(ds, a[0], chon) != TT_TaSanhHam(ds, b[0], chon) || !a.Exists(p => b.Exists(q => TT_TaKhacManh(ds[p.T], ds[q.T]) && xa(p, q) < TT_TaGanNhau(p, q)))) continue;
                    ke.Add((a[0].Loai == LoaiHe.BuongThang ? "Buồng thang" : a[0].Loai == LoaiHe.GiengThang ? "Giếng thang máy" : "Khoang đệm") + " ở " + string.Join(", ", ten(a)) + " và ở " + string.Join(", ", ten(b)) + " cùng chỗ: tên ghi hai phần khác nhau nhưng không trùng tầng nào, máy nối làm một hệ. Là hai buồng riêng thì quét từng phần một.");
                    he[i] = a.Concat(b).OrderBy(p => p.T).ToList(); he.RemoveAt(j);
                }
            he.RemoveAll(h =>                                           // D.10 a: giếng có khoang đệm tăng áp ở MỌI cửa ra thì không cấp vào giếng
            {
                if (h[0].Loai != LoaiHe.GiengThang || coPa || h.Exists(p => ttTaBam.Exists(b => b.Loai == LoaiHe.GiengThang && p.P.Trong(b.X - p.Mb.GocX, b.Y - p.Mb.GocY)))) return false;
                Func<TT_PhTa, TT_CuaTa, bool> quaDem = (p, c) => ds[p.T].Ph.Exists(d => d.Loai == LoaiHe.KhoangDem && chon.Contains(d) && d.Gop.Contains(c.Ben));
                List<TT_PhTa> ho = h.FindAll(p => p.Cua.Exists(c => !quaDem(p, c)));
                if (!h.Exists(p => p.Cua.Exists(c => quaDem(p, c)))) return false;
                if (ho.Count > 0) { ke.Add("Giếng thang máy" + TT_TaTang(ds, h) + ": vẫn lập hệ vì tầng " + TangTa.Gon(ho.SelectMany(p => TT_TaKhoaTang(ds[p.T]))) + " cửa giếng không mở ra khoang đệm tăng áp (D.10 a)."); return false; }
                ke.Add("Giếng thang máy" + TT_TaTang(ds, h) + ": có khoang đệm tăng áp ở cửa ra nên không lập hệ riêng (D.10 a).");
                return true;
            });

            List<HeTa> kq = new List<HeTa>(); List<TT_NhoTa> nho = new List<TT_NhoTa>(); int[] dem = new int[4];
            foreach (List<TT_PhTa> h in he.OrderBy(x => x[0].Loai))
            {
                LoaiHe loai = h[0].Loai.Value;
                string khoa = TT_TaKhoa(nho, "", loai.ToString(), h.ConvertAll(p => new double[] { p.X + p.Mb.GocX, p.Y + p.Mb.GocY }), TT_TA_BUONG);
                string goi = loai == LoaiHe.BuongThang ? "Buồng thang " : loai == LoaiHe.GiengThang ? "Giếng thang máy " : "Khoang đệm ", ten;
                string rieng = h.Select(p => p.Ten).FirstOrDefault(s => s != "" && s.Length <= 24);
                HeTa cu = PhienTangAp.He.Find(x => x.Khoa == khoa);     // quét lại cùng bản vẽ: hệ cũ giữ tên cũ, hệ mới lấy số chưa dùng
                do ten = goi + ++dem[(int)loai]; while (kq.Exists(x => x.Ten() == ten) || ttTaCung && ttTaNho.Count > 0 && PhienTangAp.He.Exists(x => x.Ten() == ten));
                if (cu != null && ttTaCung && ttTaNho.Count > 0 && !kq.Exists(x => x.Ten() == cu.Ten())) ten = cu.Ten();
                else if (rieng != null && !kq.Exists(x => x.Ten() == rieng) && he.Count(x => x.Exists(p => p.Ten == rieng)) == 1) ten = rieng;
                HeTa n = PhienTangAp.TaoHe(loai, ten, khoa);
                TT_TaBangCua(ds, h, n, nho);
                foreach (int j in h.Select(p => p.T).Distinct()) if (!h.Exists(p => p.T == j && p.Cua.Count > 0)) n.BuongKhongCua.Add(new KeyValuePair<string, List<string>>(ds[j].Sot == "" ? "" : TT_TaSot(ds[j]), TT_TaKhoaTang(ds[j])));
                string vi = string.Join("; ", h.Select(p => p.Vi).Where(s => s != "").Distinct().Take(3)), kieu = "";
                if (loai == LoaiHe.KhoangDem) { int k = TT_TaKieu(ds, h, chon); PhienTangAp.Dat(n, "TA_KIEU", ThamSoTa.KIEU[k].Ten, NguonSo.BanVe); kieu = " Loại máy chọn: " + ThamSoTa.KIEU[k].Ten + "."; }
                ke.Add(ten + TT_TaTang(ds, h) + ": " + (vi == "" ? "" : vi + "; ") + (n.Cua.Count == 0 ? "không đọc được cửa nào, thêm ở bảng cửa" : n.Cua.Count + " dòng cửa: " + string.Join(", ", n.Cua.Select(c => c.Ten + " " + c.Rong + " m, tầng " + c.Tang))) + "." + kieu);
                foreach (var g in h.SelectMany(p => p.Nhac.Select(s => new { s, p.T })).GroupBy(x => x.s)) ke.Add(ten + ", tầng " + TangTa.Gon(g.SelectMany(x => TT_TaKhoaTang(ds[x.T]))) + ": " + g.Key + ".");
                List<string> co = h.SelectMany(p => TT_TaKhoaTang(ds[p.T])).ToList(), thieu = ds.SelectMany(t => TT_TaKhoaTang(t)).Where(t => !co.Contains(t) && TangTa.ThuTu(t) > co.Min(x => TangTa.ThuTu(x)) && TangTa.ThuTu(t) < co.Max(x => TangTa.ThuTu(x))).ToList();
                if (thieu.Count > 0) { ke.Add(ten + ": không thấy ở " + TangTa.Goi(TangTa.Gon(thieu)) + " dù có ở tầng trên và dưới."); n.BuongKhongCua.Add(new KeyValuePair<string, List<string>>("", thieu)); }
                kq.Add(n);
            }
            ttTaNho = nho;
            foreach (var g in ds.SelectMany(t => t.Ph.Where(p => !chon.Contains(p) && (p.Loai != null || p.To || p.Bac >= TT_TA_BAC)).Select(p => new { p, L = p.Loai == LoaiHe.BuongThang ? "buồng thang" : p.Loai == LoaiHe.GiengThang ? "giếng thang máy" : p.Loai == LoaiHe.KhoangDem ? p.Sanh ? "sảnh thang" : "khoang đệm" : p.To ? "ô thang máy từ " + TT_TA_GIENG_MAX + " m² trở lên, có thể là cụm nhiều giếng" : "phòng có bậc thang", V = khong.Contains(p) ? "người dùng bỏ" : p.Ho ? "thang hở" : coPa ? "không có nhãn áp dư" : p.Sanh ? "sảnh thang ở tầng nổi" : "chưa chắc" })).GroupBy(x => x.L + "|" + x.V))
                ke.Add("Không tính tăng áp: " + g.Count() + " " + g.First().L + " (" + g.First().V + "), tầng " + TangTa.Gon(g.SelectMany(x => TT_TaKhoaTang(ds[x.p.T]))) + ". Cần tính thì bấm vào trong buồng.");
            if (!coPa && kq.Exists(h => h.Loai == LoaiHe.BuongThang)) ke.Add(PhienTangAp.LUU_THANG + ": máy coi là N2. Thang N1, L1 không tăng áp thì bỏ hệ đó.");
            if (kq.Count > 0) { ke.Add(PhienTangAp.LUU_CUA + ": máy đặt cửa cao " + TT_TA_CAO_CUA + " m. Khác thì sửa cột Cao."); ke.Add(PhienTangAp.LUU_CAO + ": máy đặt tầng cao " + Hk.Chu(kq[0].Ts, "TA_HT") + " m. Khác thì sửa ô Cao một tầng."); }
            return kq;
        }

        static string TT_TaSot(TT_TangTa t) { return t.Sot + ": máy đọc được " + TangTa.Goi(t.Ten); }
        static List<string> TT_TaKhoaTang(TT_TangTa t) { string loi; return TangTa.Doc(t.Ten, out loi); }
        static string TT_TaTang(List<TT_TangTa> ds, List<TT_PhTa> h) { return " (tầng " + TangTa.Gon(h.SelectMany(p => TT_TaKhoaTang(ds[p.T]))) + ")"; }

        /// Khoang đệm, sảnh thang máy tầng hầm thuộc D.10 e, m: đòi 1,3 m/s nên là hệ riêng, không nối với khoang đệm tầng nổi cùng chỗ.
        static bool TT_TaSanhHam(List<TT_TangTa> ds, TT_PhTa p, HashSet<TT_PhTa> chon)
        {
            if (p.Loai != LoaiHe.KhoangDem) return false;
            string diem = ThamSoTa.KIEU[TT_TaKieu(ds, new List<TT_PhTa> { p }, chon)].Diem;
            return diem == "e" || diem == "m";
        }

        /// Loại khoang đệm theo buồng bên cạnh: chỉ số trong ThamSoTa.KIEU.
        static int TT_TaKieu(List<TT_TangTa> ds, List<TT_PhTa> h, HashSet<TT_PhTa> chon)
        {
            List<TT_PhTa> ben = h.SelectMany(p => p.Cua.Where(c => c.Ben >= 0).Select(c => ds[p.T].Ph[c.Ben])).ToList();
            bool gieng = h[0].Sanh || ben.Exists(b => b.Loai == LoaiHe.GiengThang), ham = h.TrueForAll(p => TangTa.ThuTu(TT_TaKhoaTang(ds[p.T])[0]) < 0);
            string diem = gieng && ham && !h.Exists(p => p.Ccc) && !ben.Exists(b => b.Ccc) ? ben.Exists(b => PhanLoaiHk.Nhom(b.P.Ten) == NhomHk.Gara) ? "e" : "m"
                : gieng || h.Exists(p => p.Ccc) ? "b" : ben.Exists(b => b.Loai == LoaiHe.BuongThang && chon.Contains(b)) ? "h" : "d";
            if (diem == "b" && ben.Exists(b => b.Loai == LoaiHe.BuongThang && !b.Ho)) diem = "b, h";
            return Array.FindIndex(ThamSoTa.KIEU, k => k.Diem == diem);
        }

        /// Cửa cùng chỗ, cùng cỡ ở nhiều tầng là một dòng.
        static void TT_TaBangCua(List<TT_TangTa> ds, List<TT_PhTa> h, HeTa n, List<TT_NhoTa> nho)
        {
            List<List<TT_CuaTa>> dong = new List<List<TT_CuaTa>>(); List<List<int>> tang = new List<List<int>>();
            foreach (TT_PhTa p in h)
                foreach (TT_CuaTa c in p.Cua.OrderBy(x => Math.Round(x.X, 1)).ThenBy(x => x.Y))
                {
                    double x = c.X + ds[p.T].Dx, y = c.Y + ds[p.T].Dy; string o = c.O.Loai + c.O.Rong + "|" + c.O.Canh + c.O.RongCanh + c.O.Mo;
                    int i = dong.FindIndex(d => d[0].O.Loai + d[0].O.Rong + "|" + d[0].O.Canh + d[0].O.RongCanh + d[0].O.Mo == o && Math.Abs(d[0].X + ds[tang[dong.IndexOf(d)][0]].Dx - x) < TT_TA_KHOP && Math.Abs(d[0].Y + ds[tang[dong.IndexOf(d)][0]].Dy - y) < TT_TA_KHOP && !tang[dong.IndexOf(d)].Contains(p.T));
                    if (i < 0) { dong.Add(new List<TT_CuaTa>()); tang.Add(new List<int>()); i = dong.Count - 1; }
                    dong[i].Add(c); tang[i].Add(p.T);
                }
            for (int i = 0; i < dong.Count; i++)
            {
                CuaTa c = dong[i][0].O; int k = i;
                List<double[]> cho = dong[i].Select((d, j) => new double[] { d.X + ds[tang[k][j]].Mb.GocX, d.Y + ds[tang[k][j]].Mb.GocY }).ToList();
                c.Tang = TangTa.Gon(tang[i].SelectMany(j => TT_TaKhoaTang(ds[j])));
                c.Sot = string.Join("; ", tang[i].Where(j => ds[j].Sot != "").Select(j => TT_TaSot(ds[j])).Distinct());
                c.Khoa = TT_TaKhoa(nho, n.Khoa, "cua", cho, TT_TA_KHOP);
                string ten = c.Ten;
                for (int s = 2; n.Cua.Exists(x => x.Ten == c.Ten); s++) c.Ten = ten + " " + s;
                n.Cua.Add(c);
            }
        }

        /// Khoá ổn định: gần chỗ của lần quét trước thì dùng lại khoá đó, không thì đặt theo toạ độ.
        static string TT_TaKhoa(List<TT_NhoTa> nho, string cha, string loai, List<double[]> cho, double gan)
        {
            TT_NhoTa cu = ttTaNho.Where(x => x.Cha == cha && x.Khoa.StartsWith(loai + "|", StringComparison.Ordinal) && !nho.Exists(y => y.Cha == cha && y.Khoa == x.Khoa))
                .Select(x => new { x, d = cho.Min(c => Math.Abs(c[0] - x.X) + Math.Abs(c[1] - x.Y)) }).Where(x => x.d < gan).OrderBy(x => x.d).Select(x => x.x).FirstOrDefault();
            string khoa = cu != null ? cu.Khoa : loai + "|" + SoVn.Inv(cho[0][0], 1) + "," + SoVn.Inv(cho[0][1], 1), goc = khoa;
            for (int i = 2; cu == null && (nho.Exists(x => x.Cha == cha && x.Khoa == khoa) || ttTaNho.Exists(x => x.Cha == cha && x.Khoa == khoa)); i++) khoa = goc + "#" + i;
            foreach (double[] c in cho) nho.Add(new TT_NhoTa { Khoa = khoa, Cha = cha, X = c[0], Y = c[1] });
            return khoa;
        }
    }
}
