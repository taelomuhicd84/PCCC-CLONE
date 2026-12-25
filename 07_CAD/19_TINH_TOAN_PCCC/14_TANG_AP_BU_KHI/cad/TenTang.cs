// Phép tính 14 tăng áp – bù khí — đọc tầng trong tên mặt bằng: tách từ, bỏ phần chắc chắn không nói về tầng, đọc danh sách tầng, còn sót từ nào trông như tầng thì báo. File THUẦN. C# 5.
// Hai cách hiểu đều có lý thì giữ cách nhiều tầng hơn hoặc phần chắc chắn, và luôn bật sot.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.TangAp
{
    public static partial class TangTa
    {
        /// Tên mặt bằng ("MẶT BẰNG TẦNG 2 ĐẾN TẦNG 12A") ⇒ chữ của cột Tầng ("2-12, 12A"); "" = không có tầng nào.
        /// sot = true: còn phần trông như tầng mà chưa đọc chắc.
        public static string TrongTen(string ten, out bool sot) { return new TenTang(ten).Doc(out sot); }

        enum LoaiTu { Chu, So, Noi, Va, Mo, Dong, Ma, Tat, Dau }        // Ma: mã tờ, mã khối; Tat: "T5", "B1"; Dau: / : . = ±
        class Tu
        {
            public LoaiTu Loai; public string V = "", K = "", Duoi = ""; // V: chữ thường có dấu; K: không dấu; Duoi: chữ dính sau số
            public int So; public bool Cach, Dung, Bo;                  // Cach: trước nó có khoảng trắng; Dung: đã thành tầng; Bo: chắc chắn không nói về tầng
        }

        class TenTang
        {
            const int SO_TANG_MAX = 60;                                 // số lớn hơn đi kèm đơn vị, danh từ đếm thì không thể là tầng
            static readonly Regex TACH = new Regex(@"\G(?<cach>\s*)(?:(?<noi>[-=]+>+|>+|→|\.{2,}|…|[-–—−~÷]+)|(?<ma>\p{L}{1,5}(?:[-.]\p{L}{1,3})*[-.]?\d{1,4}\p{L}{0,3}(?:[-./]\p{L}{0,3}\d{1,4}[a-z]?)*(?![\p{L}\d]))"
                + @"|(?<chu>\p{L}{1,2}(?:[&./]\p{L}{1,2})+(?!\p{L})|\p{L}+)|(?<so>\d+)(?<duoi>[\p{L}²³]{1,2}[23]?(?![\p{L}\d]))?|(?<va>[,;&+])|(?<mo>[(\[{])|(?<dong>[)\]}])|(?<dau>\S))");
            static readonly Regex TAT = new Regex(@"^(?<c>[tlbh])[-.]?(?<s>\d{1,2})(?<d>[a-d]?)(?![\p{L}\d]|\.\d)");
            static readonly Regex DAY_TAT = new Regex(@"\G([tlbh])[-.]\d+\s*[-–—~÷]\s*\1[-.]?\d");
            static HashSet<string> Tap(string s) { return new HashSet<string>(s.Split(' ')); }
            static readonly HashSet<string> TU_RIENG = Tap("tang lau ham tret lung tum mai khoi khu phan doan thap toa nha truc zone block to va den toi tu mb cos cost cote cao can phong day hinh thang"), // gặp số ngay sau vẫn là một từ, không phải mã: "KHOI2"
                KEM_MA = Tap("khoi khu phan doan block thap toa nha truc zone nguyen an ve hinh to lan dot day canh lo mau so can phong vung cum nhom loai he thang xuong kho gian sanh cong tram be ngay rev ver qcvn tcvn novec muc tl dn phi loop kenh"),
                GIUA_MA = Tap("nha vuc so hieu bo may cuon ve an nguyen doan ho hoc"),
                MAI_PHU = Tap("che hiên sảnh đón kính tôn vòm"), MAI_PHU0 = Tap("che hien sanh don kinh ton vom"), DEM = Tap("căn phòng giường người chỗ xe làn hộ sao khách ghế ô đầu bình cái bộ họng can giuong nguoi lan ho"), DON_VI = Tap("m m2 m3 m² m³ mm cm ha pa"), DEM2 = Tap("lớp thang buồng cầu suất quạt cửa"),
                CAO = Tap("cot cos cost cote cao"), TRUOC_TANG = Tap("thong lien cung moi tung cao thap nhieu so"), TANG_KHAC = Tap("khac tren duoi con chan le"),
                SO_CHU = Tap("mot hai ba bon nam sau bay tam chin muoi"), KHONG = Tap("co gom bao ke tinh tang lau ap");
            /// Tên thiết bị, tên hệ mở đầu bằng chữ trong DEM: "ĐẦU BÁO CHÁY", "HỌNG NƯỚC".
            static readonly Regex TEN_HE = new Regex("^(dau (bao|phun|do|hut)|binh (chua|bot|khi)|hong (nuoc|chua|cho))$");

            readonly List<Tu> t = new List<Tu>(); readonly bool dau;    // dau: tên gõ có dấu, chữ không dấu trong đó không được đoán
            bool nghi, coDem;
            static readonly Tu HET = new Tu { Loai = LoaiTu.Dau, Bo = true };
            Tu At(int i) { return i >= 0 && i < t.Count ? t[i] : HET; }
            void BoTu(int a, int b) { for (int i = Math.Max(a, 0); i <= b && i < t.Count; i++) t[i].Bo = true; }

            public TenTang(string ten)
            {
                string s = Regex.Replace(Regex.Replace((ten ?? "").Normalize().ToLowerInvariant(), @"%%p|\+\s*/?\s*-", "±"), @"%%[uoc]|['""_]", " ");
                s = Regex.Replace(s, @"\d", delegate(Match c) { return ((int)char.GetNumericValue(c.Value[0])).ToString(); }); // chữ số toàn góc "２"
                dau = ChuVn.BoDau(s) != s;
                for (int p = 0; p < s.Length; )
                {
                    Match m = TACH.Match(s, p);
                    if (!m.Success) break;                              // hết chữ
                    Tu x = new Tu { Cach = m.Groups["cach"].Length > 0 }; string v = m.Value.Substring(m.Groups["cach"].Length); int dai = v.Length;
                    if (m.Groups["ma"].Success)
                    {
                        string chu = Regex.Match(v, @"^\p{L}+").Value; Match tat = TAT.Match(v); string kt = t.Count > 0 ? t[t.Count - 1].K : "";
                        if (tat.Success && (v[1] != '-' && v[1] != '.' || v[2] != '0' || kt == "ham" || kt == "tang" || DAY_TAT.IsMatch(s, p + m.Groups["cach"].Length) || t.Count > 1 && t[t.Count - 1].Loai == LoaiTu.Noi && t[t.Count - 2].Loai == LoaiTu.Tat)) { x.Loai = LoaiTu.Tat; x.So = int.Parse(tat.Groups["s"].Value); x.Duoi = tat.Groups["d"].Value; v = tat.Value; }   // "T.05" là mã tờ, "T.3", "HẦM B.02", "T.03-T.10" là tầng
                        else if (TU_RIENG.Contains(ChuVn.BoDau(chu)) || ChuVn.BoDau(chu) != chu) v = chu;
                        else x.Loai = LoaiTu.Ma;
                        dai = v.Length;
                    }
                    else if (m.Groups["so"].Success) { x.Loai = LoaiTu.So; x.Duoi = m.Groups["duoi"].Value; v = m.Groups["so"].Value; x.So = v.Length > 6 ? 999999 : int.Parse(v); }
                    else x.Loai = m.Groups["noi"].Success ? LoaiTu.Noi : m.Groups["va"].Success ? LoaiTu.Va : m.Groups["mo"].Success ? LoaiTu.Mo : m.Groups["dong"].Success ? LoaiTu.Dong : m.Groups["dau"].Success ? LoaiTu.Dau : LoaiTu.Chu;
                    x.V = v; x.K = ChuVn.BoDau(v);
                    if (x.Loai == LoaiTu.Chu && (x.V == "và" || x.K == "va" && !dau || x.V == "với" || x.V == "cùng")) x.Loai = LoaiTu.Va;
                    if (x.Loai == LoaiTu.Chu && (x.V == "đến" || x.V == "tới" || x.V == "to" || x.V == "den" || x.V == "toi")) x.Loai = LoaiTu.Noi;
                    t.Add(x); p += m.Groups["cach"].Length + dai;
                }
            }

            // ----- hỏi một từ -----
            bool Chu(int i, string k) { return At(i).Loai == LoaiTu.Chu && At(i).K == k; }
            bool LaDau(int i, string v) { return At(i).V == v && At(i).Loai != LoaiTu.Chu; }
            bool LaTang(int i)
            {
                if (Chu(i, "lau")) return !dau || At(i).V == "lầu";
                if (!Chu(i, "tang") || "tăng tặng tảng".Contains(At(i).V) && At(i).V != "tang") return false;
                return At(i).V != "tang" || !(Chu(i + 1, "ap") && !LaMai(i + 2) || Chu(i + 1, "cuong"));
            }
            bool LaHam(int i) { return Chu(i, "ham") && At(i).V != "hàm" && At(i).V != "hãm"; }
            bool LaMai(int i) { return Chu(i, "mai") && (dau ? At(i).V == "mái" : !Chu(i - 1, "thuong") && !Chu(i - 1, "hoang")); }
            bool LaThuong(int i) { return Chu(i, "thuong") && (dau ? At(i).V == "thượng" : !Chu(i + 1, "mai")); }
            bool LaSoCua(int i) { int j = i; while ((At(j - 1).Loai == LoaiTu.Noi || At(j - 1).Loai == LoaiTu.Va) && LaSo(j - 2) && Chu(j - 3, "so")) j -= 3; return Chu(i, "so") && (LaTang(j - 1) || LaHam(j - 1)); } // "HẦM SỐ 1 VÀ SỐ 2": số của tầng, không phải số bản vẽ
            bool KeLe(int i) { return (LaDau(i + 1, ".") || LaDau(i + 1, ",")) && !At(i + 1).Cach && At(i + 2).Loai == LoaiTu.So && !At(i + 2).Cach && At(i + 2).V.Length > 1; }
            bool DienHinh(int i) { return Chu(i, "dien") && Chu(i + 1, "hinh"); }
            bool LaSo(int i) { Tu x = At(i); return x.Loai == LoaiTu.So && !x.Bo && x.V.Length <= 3 && (x.Duoi == "" || x.Duoi.Length == 1 && x.Duoi[0] <= 'd'); }
            bool Tru(int i) { return At(i).Loai == LoaiTu.Noi && "-–—−".Contains(At(i).V); }
            bool DonVi(int i) { return DON_VI.Contains(At(i).Duoi) || At(i).Duoi == "" && !Chu(i + 1, "m&e") && DON_VI.Contains(At(i + 1).V) && !((LaDau(i + 2, "+") || LaDau(i + 2, "&")) && Chu(i + 3, "e")); }
            /// Số ở i nối vào một số tầng đứng trước: "TẦNG 2 - 20", "TẦNG 2, 3".
            bool Noi(int i) { return (At(i - 1).Loai == LoaiTu.Noi || At(i - 1).Loai == LoaiTu.Va) && !At(i - 1).Bo && (LaSo(i - 2) || At(i - 2).Loai == LoaiTu.Tat || LaHam(i - 2) || Chu(i - 2, "tret")); }
            /// Số ngay sau chữ tầng: luôn là tầng, dù sau nó là "CĂN HỘ", "PHÒNG HỌP".
            bool SauTang(int i) { int j = i - 1; while (At(j).K == "so" || At(j).V == "thứ" || !dau && Chu(j, "thu") || At(j).V == "từ" || LaDau(j, ":") || LaDau(j, ".") || Chu(j, "hinh") && Chu(j - 1, "dien") || Chu(j, "dien")) j--; return LaTang(j) || LaHam(j) || Tru(j) && (LaTang(j - 1) || LaHam(j - 1)); }

            // ----- bỏ phần chắc chắn không nói về tầng -----
            /// "5 TẦNG" là số đếm, không phải "KHỐI 5 TẦNG 2".
            bool DemTang(int i)
            {
                int j = i + 2;
                return LaSo(i) && LaTang(i + 1) && (LaTang(j) || !(LaSo(j) || At(j).Loai == LoaiTu.Tat || DienHinh(j) || At(j).K == "so" || LaDau(j, ":") || Tru(j) && LaSo(j + 1) && !At(j + 1).Cach || LaHam(j) || LaChuRieng(j)));
            }
            void BoPhu()
            {
                for (int i = 0; i < t.Count; i++)                       // "KHỐI NHÀ 5 TẦNG": số đếm tầng của nhà
                    if (DemTang(i) && !SauTang(i))
                    { coDem = true; if (Noi(i) || At(i - 1).Loai == LoaiTu.Mo && i > 1) demSau = Math.Max(demSau, t[i].So); BoTu(i, i + 1); }
                for (int i = 0; i < t.Count; i++)
                {
                    Tu x = t[i];
                    if (x.Bo) continue;
                    if (Chu(i, "mat") && Chu(i + 1, "bang") || Chu(i, "mb")) { int j = 0; while (j < i && !LaTang(j) && !LaHam(j) && !LaChuRieng(j) && (At(j).Loai != LoaiTu.Tat || !char.IsDigit(At(j).V[1]))) j++; if (j == i) BoTu(0, i - 1); } // số thứ tự, mã tờ trước chữ "MẶT BẰNG"
                    if (x.V == "trừ" || (x.V == "bỏ" || !dau && x.K == "tru") && (LaSo(i + 1) || LaTang(i + 1))) nghi = true;
                    if (Chu(i, "tro") && (Chu(i + 1, "len") || Chu(i + 1, "xuong") || Chu(i + 1, "di"))) nghi = true;                                      // "TẦNG 2 TRỞ LÊN"
                    if ((x.V == "không" || !dau && x.K == "khong") && KHONG.Contains(At(i + 1).K) && (LaTang(i + 1) || LaTang(i + 2) || LaTang(i + 3) || LaSo(i + 2) || LaSo(i + 3))) nghi = true;
                    if (x.V == "1" && x.Duoi == "" && (LaDau(i + 1, "/") || LaDau(i + 1, ":")) && At(i + 2).Loai == LoaiTu.So && At(i + 2).So >= 10) { if (LaTang(i - 1)) { nghi = true; BoTu(i + 1, i + 2); } else if (!SauTang(i) || At(i + 2).So >= 50) BoTu(i, i + 2); }
                    if (x.Loai == LoaiTu.So && x.V.Length == 4 && x.So >= 1900 && x.So < 2100) { int j = i; while ((LaDau(j - 1, "/") || LaDau(j - 1, ".")) && At(j - 2).Loai == LoaiTu.So && !SauTang(j - 2)) j -= 2;
                        if (j == i && Tru(i - 1) && !At(i - 1).Cach && !x.Cach && LaSo(i - 2) && At(i - 2).So <= 12 && !SauTang(i - 2)) { if (Noi(i - 2)) nghi = true; else j -= 2; }   // "TẦNG 2 - 12-2026"
                        BoTu(j, i); }
                    if (x.Loai == LoaiTu.Chu && KEM_MA.Contains(x.K) && x.V != "khói") BoMa(i);
                    if (LaHam(i) && (Chu(i + 1, "tu") && Chu(i + 2, "hoai") || At(i + 1).V == "phân" || !dau && Chu(i + 1, "phan") && !LaSo(i + 2) || Chu(i - 1, "xuong") || Chu(i - 1, "doc") || Chu(i - 1, "ram"))) x.Bo = true;
                    if (LaMai(i) && (MAI_PHU.Contains(At(i + 1).V) || !dau && MAI_PHU0.Contains(At(i + 1).K) && !Chu(i + 2, "trang") && !Chu(i + 2, "nguyen"))) BoTu(i, i + 1);
                    if (LaTang(i) && (TRUOC_TANG.Contains(At(i - 1).K) || LaDau(i - 1, "/")) && !LaSo(i + 1) && !LaHam(i + 1) && !LaChuRieng(i + 1) && !DienHinh(i + 1)) x.Bo = true; // "NHÀ CAO TẦNG", "650 M2/TẦNG"
                    if (LaTang(i) && Chu(i + 1, "thuong") && Chu(i + 2, "mai") && !LaThuong(i + 1)) x.Bo = true;
                }
                for (int i = 0; i < t.Count; i++) if (t[i].Loai == LoaiTu.So && !t[i].Bo && !BoCaoDo(i)) BoDem(i);
                foreach (Tu x in t)
                    if (x.Loai == LoaiTu.Ma) { if (Regex.IsMatch(x.V, @"^(?:x\d+|f\d{1,2}-f?\d{1,2})$") && !x.Bo) coLa = true; else x.Bo = true; }
            }
            int demSau; bool coLa;                                      // demSau: "(19 TẦNG)" sau tầng; coLa: "X19", "F3-F20"

            /// "KHỐI A, B", "TRỤC 1-10/A-F", "TỜ 3/12", "QCVN 06:2022": bỏ từ gọi tên cùng danh sách mã sau nó.
            void BoMa(int i)
            {
                string k = t[i].K; bool truc = k == "truc";
                if (k == "to" && (dau ? t[i].V != "tờ" && t[i].V != "tổ" : true) || k == "hinh" && Chu(i - 1, "dien") || LaSoCua(i)) return;
                int j = i + 1; while (GIUA_MA.Contains(At(j).K) && At(j).Loai == LoaiTu.Chu) j++;
                if (truc && At(j).Loai == LoaiTu.Mo) j++;
                int loai = LoaiMa(j), noi = 0;
                if (loai == 0) return;
                BoTu(i, j);
                for (bool va = false; ; )
                {
                    Tu n = At(j + 1); int m = j + 2, l = LoaiMa(m);
                    bool gach = n.V == "/" || (n.V == "." || n.V == ":") && !n.Cach && !At(m).Cach;
                    if (n.Bo || !(gach || n.Loai == LoaiTu.Noi || n.Loai == LoaiTu.Va || truc && Chu(j + 1, "x")) || l == 0 || !truc && l != loai) break;
                    if (t[m].Bo || n.Loai == LoaiTu.Noi && KeLe(m)) break;
                    int q = At(m + 1).Loai == LoaiTu.Noi && LaSo(m + 2) ? m + 3 : m + 1;
                    if (n.Loai == LoaiTu.Va && l == 1 && (Chu(q, k) || truc && LoaiMa(j) == 2 && Chu(q, "khoi"))) break;   // "TRỤC A-D, 3 TRỤC E-H": 3 là tầng
                    if (n.Loai == LoaiTu.Va) va = true; else if (n.Loai == LoaiTu.Noi && va && !truc && l == 1) noi++;
                    BoTu(j + 1, m); j = m;
                }
                if (noi > 0) nghi = true;                               // "KHỐI 1, 3-20": 3-20 có thể là tầng
            }
            int LoaiMa(int i)
            {
                Tu x = At(i);
                if (Chu(i, "ap") && LaMai(i + 1)) return 0;
                return x.Loai == LoaiTu.So ? 1 : x.Loai == LoaiTu.Chu && x.V == x.K && x.V.Length <= 3 && (x.V.Length <= 2 || x.V[1] == '&') && x.V != "tl" && x.V != "x" ? 2 : x.Loai == LoaiTu.Ma || x.Loai == LoaiTu.Tat ? 3 : 0;
            }

            /// Cao độ, chiều cao, diện tích bắt đầu ở số i. true: đã xét xong, là số lẻ hoặc cao độ.
            bool BoCaoDo(int i)
            {
                bool cham = LaDau(i + 1, "."), le = (cham || LaDau(i + 1, ",")) && !At(i + 1).Cach && At(i + 2).Loai == LoaiTu.So && !At(i + 2).Cach && t[i].Duoi == ""
                    && !((LaDau(i + 3, ",") || LaDau(i + 3, ".")) && !At(i + 3).Cach && At(i + 4).Loai == LoaiTu.So && !At(i + 4).Cach) && !((LaDau(i - 1, ",") || LaDau(i - 1, ".")) && !At(i - 1).Cach && !t[i].Cach && At(i - 2).Loai == LoaiTu.So);
                if (le && !cham && t[i].V.Length == 2 && At(i + 2).V.Length == 2 && t[i].V[0] == '0' && At(i + 2).V[0] == '0' && At(i + 2).So > t[i].So && (SauTang(i) || Noi(i))) return true;   // "TẦNG 02,03"
                int cuoi = le ? i + 2 : i, a = t[i].So, b = At(i + 2).So, d = i - 1;
                bool cong = LaDau(d, "+"), tru = Tru(d), am = LaDau(d, "±"), dauSo = cong || tru || am;
                if (DonVi(cuoi) && At(cuoi).Duoi == "") cuoi++;
                int w = dauSo ? d - 1 : d; bool bang = false; while (LaDau(w, ":") || LaDau(w, "=")) { bang |= At(w).V == "="; w--; }
                bool ten = At(w).Loai == LoaiTu.Chu && (bang || CAO.Contains(At(w).K) || At(w).K == "do" && Chu(w - 1, "cao") || At(w).K == "tich");
                bool chac = le && (At(i + 2).V.Length == 3 || a == 0 || At(i + 2).V[0] == '0' || DonVi(i + 2)), dai = !le && t[i].V.Length >= 4;
                if (chac && DonVi(i + 2) && At(i + 2).V.Length < 3 && b > a && !(cong && At(d).Cach) && (Noi(i) && a > At(i - 2).So || SauTang(i) && !tru)) nghi = true;   // "TẦNG 30 ĐẾN 33,35 M", "HẦM 1,2 M"
                if (ten || am || chac || dai && dauSo) { BoTu(dauSo ? d : i, cuoi); return true; }
                if (!le) return false;
                if (dauSo && At(d - 1).Loai == LoaiTu.Mo) { BoTu(d, cuoi); return true; }
                bool roi = At(d).Cach || d == 0 || At(d - 1).Loai == LoaiTu.Dau, tang = !cham && b > a;   // roi: dấu không dính số trước; tang: đọc được thành hai tầng a, b
                if (dauSo)
                {
                    int p = d - 1; bool ham = LaHam(p) || LaSo(p) && (LaHam(p - 1) || Tru(p - 1) && LaHam(p - 2)) || At(p).Loai == LoaiTu.Tat && "bh".Contains(At(p).V.Substring(0, 1));
                    if (cong)
                    {
                        if (roi && tang && LaSo(p) && a == t[p].So + 1 && b == a + 1) nghi = true;  // "TẦNG 2 +3,4"
                        if (roi && !t[i].Cach || !tang || t[i].Cach && b % 10 == 0) BoTu(d, cuoi); else if (roi) nghi = true;
                    }
                    else if (ham) { if (roi && tang && b < 10) nghi = true; if (roi || !tang || b >= 10) BoTu(d, cuoi); }
                    else if (roi)
                    {
                        if (LaSo(p) || Chu(p, "tret")) { if (!tang || LaSo(p) && a <= t[p].So) BoTu(d, cuoi); else nghi = true; }
                        else BoTu(d, cuoi);
                    }
                }
                else if (At(d).Loai == LoaiTu.Mo && d > 0 && !LaTang(d - 1) && !Chu(d - 1, "hinh")) { if (tang && TuongTu(i, Dong(i))) return true; nghi |= b > a; BoTu(i, cuoi); }
                return true;
            }

            /// Số có đơn vị hay danh từ đếm: "850 M2", "45 CĂN".
            void BoDem(int i)
            {
                Tu n = At(i + 1); bool dv = DonVi(i), danh = n.Loai == LoaiTu.Chu && DEM.Contains(n.V) && !(n.K == "khach" && Chu(i + 2, "san"));
                if (Tru(i - 1) && t[i].Cach && t[i - 1].Cach && Noi(i) && n.Loai == LoaiTu.Chu && DEM2.Contains(n.V)) nghi = true;   // "TẦNG 3 - 8 LỚP HỌC", "TẦNG 1 - 3 THANG BỘ"
                if (!dv && !danh) return;
                if ((t[i].Duoi == "pa" || n.V == "pa") && !LaSo(i + 2))  // áp suất: "TẦNG 5 (20-50 PA)"; "PA 1" là phương án
                {
                    int a = At(i - 1).Loai == LoaiTu.Noi && LaSo(i - 2) && !SauTang(i - 2) && !Noi(i - 2) ? i - 2 : i;
                    if (a < i || !Noi(i) && !SauTang(i)) { BoTu(a, t[i].Duoi != "" ? i : i + 1); return; }
                }
                bool ham = LaHam(i - 1) || Tru(i - 1) && LaHam(i - 2);  // "TẦNG HẦM - 3 LÀN XE", "TẦNG HẦM 120 Ô TÔ"
                if (ham && danh && (t[i].So > 9 || t[i].Cach && Tru(i - 1))) { if (t[i].So <= 9) nghi = true; BoTu(i, i + 1); return; }
                if (SauTang(i) && t[i].So <= SO_TANG_MAX) return;
                if (!Noi(i) || t[i].So > SO_TANG_MAX) { BoTu(i, i + (dv && t[i].Duoi != "" ? 0 : 1)); return; }
                bool chat = At(i - 1).Loai == LoaiTu.Noi && (!Tru(i - 1) && At(i - 1).Loai != LoaiTu.Chu || !t[i].Cach && !t[i - 1].Cach);          // "2-14", "2 ~ 14": chắc là dãy
                if (danh && (n.K == "phong" && Chu(i + 2, "chay") || chat || At(i - 1).Loai == LoaiTu.Va && t[i].So == At(i - 2).So + 1 && TEN_HE.IsMatch(n.K + " " + At(i + 2).K))) return;
                bool lien = At(i - 1).Loai == LoaiTu.Noi && (!t[i].Cach || !t[i - 1].Cach || At(i - 1).K == "den" || At(i - 1).K == "toi");
                if (dv || !lien || !((n.K == "can" || n.K == "phong") && At(i + 2).Loai == LoaiTu.Chu)) nghi = true;   // "TẦNG 5-20 CĂN HỘ" là dãy tầng
                if (danh && At(i - 1).Loai == LoaiTu.Noi && !lien) BoTu(i, i + 1);
            }

            // ----- đọc tầng -----
            bool LaChuRieng(int i) { int n; return Rieng(i, true, out n) != null; }
            /// Tầng không số ở i: khoá, n từ. coTang: ngay trước là chữ "tầng".
            string Rieng(int i, bool coTang, out int n)
            {
                n = 1;
                if (At(i).Loai != LoaiTu.Chu || At(i).Bo) return null;
                if (Chu(i, "tret")) return TRET;
                if (Chu(i, "tum")) return "TUM";
                if (Chu(i, "lung") && At(i).V != "lưng") return "LỬNG";
                if (coTang && LaThuong(i)) return "SÂN THƯỢNG";
                n = 2;
                if (Chu(i, "ap") && LaMai(i + 1) && (At(i - 1).K != "tang" || LaTang(i - 1))) return "ÁP MÁI";
                if (Chu(i, "san") && LaThuong(i + 1)) return "SÂN THƯỢNG";
                if ((Chu(i, "ban") || Chu(i, "nua")) && LaHam(i + 1)) return "BÁN HẦM";
                if (LaHam(i) && Chu(i + 1, "lung")) return "HẦM LỬNG";
                if (Chu(i, "ky") && Chu(i + 1, "thuat")) { if (LaMai(i + 2)) { n = 3; return "KỸ THUẬT MÁI"; } return coTang ? "KỸ THUẬT" : null; }
                n = 1;
                if (!LaMai(i)) return null;
                int j = i + 1; if (LaTang(j)) j++;
                if (j > i + 1 && LaSo(j) && t[j].Duoi == "") { n = 3; return "MÁI TẦNG " + t[j].So; }
                int m; string k = LaMai(j) || Chu(j, "tret") ? null : Rieng(j, true, out m);
                if (k == "TUM" || k == "LỬNG" || k == "KỸ THUẬT" || k == "SÂN THƯỢNG") { Rieng(j, true, out m); n = j - i + m; return "MÁI " + k; }
                return "MÁI";
            }

            bool ham, amB, ghiTang, ghiHam, hamTron; char chuTat;                 // hamTron: HẦM không số; chuTat: chữ của "T5", "B1"; trạng thái của danh sách đang đọc, của mục vừa đọc
            /// Một mục của danh sách ở i ⇒ khoá tầng, sau: từ kế tiếp; null = không phải tầng.
            string Muc(int i, bool choTat, out int sau)
            {
                int j = i, n; bool h = ham, dh = false; ghiTang = ghiHam = hamTron = false; chuTat = ' '; sau = i;
                while (LaTang(j) && !At(j).Bo)
                {
                    ghiTang = true; h = false; j++;
                    for (int p = j; ; p++)                              // "TẦNG ĐIỂN HÌNH (TỪ TẦNG 2...": bỏ qua chữ đệm khi sau nó là tầng
                    {
                        if (At(p).Bo || dh && At(p).Loai == LoaiTu.Dong) { if (dh && p < t.Count) continue; break; }
                        if (LaTang(p) || LaSo(p) || At(p).Loai == LoaiTu.Tat || p > j && LaHam(p)) { j = p; break; }
                        if (DienHinh(p)) { dh = true; p++; if (Tru(p + 1) && At(p + 1).Cach && At(p + 2).Cach) p++; continue; }
                        if ((Chu(p, "chan") || Chu(p, "le")) && LaSo(p + 1)) { nghi = true; continue; }
                        if (!(Chu(p, "so") || At(p).V == "thứ" || Chu(p, "thu") || At(p).V == "từ" || Chu(p, "tu") && !dau || Chu(p, "cac") || LaDau(p, ":") || LaDau(p, ".") || At(p).Loai == LoaiTu.Mo)) break;
                    }
                }
                if (Chu(j, "so") && LaSo(j + 1)) j++;
                Tu x = At(j);
                if (x.Bo) return null;
                string r = Rieng(j, ghiTang, out n);
                if (r != null)
                {
                    j += n; ham = false;
                    if (r != TRET && !r.StartsWith("MÁI TẦNG", StringComparison.Ordinal) && LaSo(j) && t[j].Duoi == "" && !((LaDau(j + 1, "/") || LaDau(j + 1, ",") || LaDau(j + 1, ".")) && At(j + 2).Loai == LoaiTu.So && !At(j + 2).Cach)) { if (t[j].So > 3) nghi = true; r += " " + t[j].So; j++; }
                    sau = j; return r;
                }
                if (LaHam(j))
                {
                    ghiHam = true; j++; if (Chu(j, "ky")) nghi = true;
                    while ((Chu(j, "so") || At(j).V == "thứ" || !dau && Chu(j, "thu") || LaDau(j, ":") || At(j).Loai == LoaiTu.Mo) && LaSo(j + 1)) { if (At(j).Loai == LoaiTu.Mo && t[j + 1].So > 4) nghi = true; j++; }   // "TẦNG HẦM (1, 2)"; "TẦNG HẦM (5-9)" thì chưa chắc
                    if (At(j).V == "thứ" || At(j + 1).Loai != LoaiTu.So && Regex.IsMatch(At(j).V, dau ? "^(một|hai|ba|bốn|năm|i{1,3}|iv|v)$" : "^(mot|hai|ba|bon|i{1,3}|iv|v)$")) nghi = true;                    // "HẦM HAI", "HẦM II"
                    amB = Tru(j) && LaSo(j + 1) && !t[j + 1].Cach; if (LaDau(j, ".") || Tru(j) && !At(j).Bo && LaSo(j + 1)) j++;
                    if (At(j).Loai == LoaiTu.Tat) chuTat = At(j).V[0];
                    if (LaSo(j) || At(j).Loai == LoaiTu.Tat && !At(j).Bo && "bh".Contains(At(j).V.Substring(0, 1))) { ham = true; if (t[j].So == 0 || t[j].So > 9) nghi = true; sau = j + 1; return "B" + t[j].So; }
                    ham = false; hamTron = true; sau = LaDau(j - 1, ".") ? j - 1 : j; return "B1";
                }
                if (x.Loai == LoaiTu.Tat && (choTat || ghiTang)) { chuTat = x.V[0]; bool b = "bh".Contains(x.V.Substring(0, 1)); ham = b && h; sau = j + 1; return (b ? "B" : "") + x.So + x.Duoi.ToUpperInvariant(); }
                if (Tru(j) && LaSo(j + 1) && (ghiTang || amB && !t[j + 1].Cach))
                {
                    ham = h; sau = j + 2; amB = !t[j + 1].Cach && (At(j).Cach || !ghiTang); if (!amB) nghi = true;      // "TẦNG - 2": tầng 2 hay hầm 2; "TẦNG-5": tầng 5
                    return (amB ? "B" : "") + t[j + 1].So;
                }
                if (!LaSo(j) || x.So == 0) return null;
                amB = false; ham = h; if (h && x.So > 9) nghi = true;
                sau = j + 1; return (h ? "B" : "") + x.So + x.Duoi.ToUpperInvariant();
            }
            static bool CoSo(string k) { return k == TRET || Regex.IsMatch(k, @"^B?\d"); }

            /// Danh sách tầng bắt đầu ở i: mục ((nối | và) mục)*. chiSo: mở đầu bằng số ("(4, 6)"). null = không có tầng.
            List<string[]> DocDay(int i, bool chiSo, bool choTat, out int sau)
            {
                ham = amB = false; string a = Muc(i, choTat, out sau);
                if (a == null || !chiSo && !ghiTang && !ghiHam && chuTat == ' ' && CoSo(a) && a != TRET) return null;
                List<string[]> d = new List<string[]> { new string[] { a, a } }; bool coB = a[0] == 'B' && CoSo(a), khong0 = At(sau - 1).V[0] != '0', deu = true, daVa = false, roHam = true, tron = hamTron; char dauTat = chuTat;
                for (;;)
                {
                    Tu c = At(sau); int s2; bool noi = c.Loai == LoaiTu.Noi, h0 = ham, am0 = amB, nghi0 = nghi;
                    if (c.Bo || !(noi || c.Loai == LoaiTu.Va || c.V == "/" || c.V == "." && !c.Cach && LaSo(sau - 1) && LaSo(sau + 1) && !At(sau + 1).Cach)) break;
                    string truoc = d[d.Count - 1][1], k = Muc(sau + 1, true, out s2);
                    double buoc = k == null ? 0 : ThuTu(k) - ThuTu(truoc);
                    bool ngung = k == null || noi && (!CoSo(k) || !CoSo(truoc)) || k[0] == 'B' && CoSo(k) && !coB && !ghiTang && !ghiHam                       // "TẦNG 5 - B2": tên khối nhà
                        || CoSo(k) && !ghiTang && !ghiHam && (k[0] != 'B' && buoc <= 0 && truoc != "LỬNG" || khong0 && At(s2 - 1).V[0] == '0');                                        // "TẦNG 5 - 01": số bản vẽ
                    if (ngung) { ham = h0; amB = am0; nghi = nghi0; break; }
                    if (chuTat != ' ' && chuTat != dauTat && !ghiTang && !ghiHam || c.V == "/" && truoc == "1" && buoc >= 9 || (c.V == "," || c.V == ".") && !At(sau + 1).Cach && buoc > 40) nghi = true;
                    if (noi && daVa && k[0] == 'B' && !ghiHam && !roHam && h0) nghi = true;                                                                          // "HẦM 1, 2-5"
                    if (noi && (truoc != k && Regex.IsMatch(truoc, @"\d[A-D]$") || Regex.IsMatch(k, @"\d[B-D]$"))) nghi = true;   // 12A thường thay tầng 13: "12A-20" có tầng 13 hay không
                    if (noi && ghiHam && truoc != k && (tron || hamTron)) nghi = true;                   // "TẦNG HẦM - HẦM 2"
                    if (ghiTang || ghiHam) khong0 = At(s2 - 1).V[0] != '0';
                    tron = hamTron;
                    if (noi && am0 && Tru(sau) && At(sau).Cach && !At(sau + 1).Cach) nghi = true;        // "TẦNG -2 -1"
                    if (noi)
                    {
                        string[] v = d[d.Count - 1];
                        if (v[0] != v[1] && !(deu && (buoc == 1 || ghiTang))) nghi = true;                                                                 // "2-5-8"; "5-6-7" thì rõ
                        deu = (v[0] == v[1] || deu) && buoc == 1; v[1] = k;
                    }
                    else { d.Add(new string[] { k, k }); deu = true; daVa = true; roHam = ghiHam; }
                    if (k[0] == 'B' && CoSo(k)) coB = true;
                    sau = s2;
                }
                if (BoLung(sau)) nghi = true;
                for (int j = i; j < sau; j++) t[j].Dung = true;
                return d;
            }
            /// "TẦNG 2, 3, ...": người vẽ bỏ lửng.
            bool BoLung(int i) { return (LaDau(i, "..") || LaDau(i, "...") || LaDau(i, "…")) && (i + 1 >= t.Count || At(i + 1).Loai == LoaiTu.Dong) || LaDau(i, ",") && BoLung(i + 1); }

            int Dong(int i) { while (i < t.Count && t[i].Loai != LoaiTu.Dong) i++; return i; }
            bool TuongTu(int a, int b) { for (int i = a; i < b; i++) if (Chu(i, "tuong") && Chu(i + 1, "tu") && At(i).V != "tường" && !Chu(i - 1, "khong")) return true; return false; }
            static List<string> Khoa(List<string[]> d, ref bool hong)
            {
                string loi; List<string> k = TangTa.Doc(string.Join(", ", d.ConvertAll<string>(delegate(string[] v) { return v[0] == v[1] ? v[0] : v[0] + "-" + v[1]; }).ToArray()), out loi);
                hong |= loi.Length > 0; return k;
            }

            public string Doc(out bool sot)
            {
                BoPhu();
                bool coTang = false; for (int i = 0; i < t.Count; i++) if (!t[i].Bo && (LaTang(i) || LaHam(i) || LaChuRieng(i))) coTang = true;
                List<string> kq = new List<string>(); int mo = -1;      // mo: ngoặc đang mở
                for (int i = 0; i < t.Count; )
                {
                    if (t[i].Loai == LoaiTu.Mo) mo = i; else if (t[i].Loai == LoaiTu.Dong) mo = -1;
                    if (t[i].Bo) { i++; continue; }
                    int sau; bool soNgoac = mo >= 0 && i == mo + 1 && LaSo(i) && kq.Count > 0, tat = t[i].Loai == LoaiTu.Tat;
                    if (!soNgoac && !LaTang(i) && !LaHam(i) && !(tat && (!coTang || (At(i + 1).V == "và" || At(i + 1).V == "&" || At(i + 1).Loai == LoaiTu.Noi && !Tru(i + 1)) && (LaTang(i + 2) || LaHam(i + 2)) || mo >= 0 && TuongTu(i, Dong(i)))) && !LaChuRiengThat(i)) { i++; continue; }
                    List<string[]> d = DocDay(i, soNgoac, tat, out sau);
                    if (d == null) { i++; continue; }
                    List<string> k = Khoa(d, ref nghi);
                    if (kq.Count > 0 && !k.TrueForAll(kq.Contains))
                    {
                        bool ngoac = mo >= 0 && mo < i, tt = ngoac && TuongTu(sau, Dong(sau)) && !TuongTu(mo, i);
                        int p = i - 1; while (p >= 0 && t[p].Bo) p--;
                        bool va = At(p).Loai == LoaiTu.Va && !ngoac && At(p + 1).Loai != LoaiTu.Dau;
                        int c = p - 1; while (At(c).Loai == LoaiTu.Mo || At(c).Loai == LoaiTu.Dong || c >= 0 && (t[c].Bo && (t[c].Loai != LoaiTu.Chu && t[c].Loai != LoaiTu.Ma && t[c].Loai != LoaiTu.Tat || DON_VI.Contains(t[c].V)) || CAO.Contains(t[c].K) || Chu(c, "do") && Chu(c - 1, "cao"))) c--;
                        bool lien = va && At(c).Dung;                    // "TẦNG 2 (+3.600) VÀ TẦNG 3 (+7.200)": giữa hai nhóm chỉ có cao độ
                        if (soNgoac && !tt)                              // "(4, 6)" là tầng nữa; "(5-9)", "(3,6)" thì chưa chắc; "(12)" không rõ là gì
                        {
                            if (d.Count == 1 && d[0][0] == d[0][1] || LaDau(i + 1, "/")) { nghi = true; i = sau; continue; }
                            if (d.Exists(delegate(string[] v) { return v[0] != v[1]; }) || At(sau).Loai != LoaiTu.Dong) nghi = true;
                        }
                        else if (At(i - 1).Loai == LoaiTu.Noi && At(i - 2).Dung) nghi = true; // "TẦNG 5 ĐẾN MÁI TƯƠNG TỰ"
                        else if (!tt && !lien) { nghi = true; if (!va) { i = sau; continue; } } // "TẦNG 2 (LẦU 1)", "TẦNG 5 TRỪ TẦNG 7": giữ phần chắc
                    }
                    foreach (string x in k) Them(kq, x);
                    i = sau;
                }
                SoatSot(kq);
                sot = nghi;
                return kq.Count == 0 ? "" : Gon(kq);
            }
            bool LaChuRiengThat(int i) { int n; return Rieng(i, false, out n) != null; }

            /// Số của phần tiếng Anh nhắc lại tầng đã đọc: "3RD FLOOR", "2F", "FLOOR 2", "BASEMENT 1".
            bool SongNgu(int i, List<string> kq)
            {
                string s = t[i].So.ToString(), d = t[i].Duoi;
                return Chu(i - 1, "basement") ? d == "" && kq.Contains("B" + s) : kq.Contains(s) && (d == "f" || d == "" && Chu(i - 1, "floor") || Regex.IsMatch(d, "^(st|nd|rd|th)$") && Chu(i + 1, "floor"));
            }
            /// Từ nào chưa dùng, chưa bỏ mà trông như tầng thì bật nghi.
            void SoatSot(List<string> kq)
            {
                bool nhieu = false; int mo = -1;
                for (int i = 0; i < t.Count; i++)
                {
                    Tu x = t[i];
                    if (x.Loai == LoaiTu.Mo) mo = i; else if (x.Loai == LoaiTu.Dong) mo = -1;
                    nhieu |= DienHinh(i) || TuongTu(i, i + 1);
                    if (x.Bo || x.Dung) continue;
                    bool noi = At(i - 1).Loai == LoaiTu.Va || At(i - 1).Loai == LoaiTu.Noi;
                    if (x.Loai == LoaiTu.So && SongNgu(i, kq)) continue;
                    if (x.Loai == LoaiTu.So || Chu(i, "floor") && kq.Count == 0 || Chu(i, "basement") && !kq.Exists(delegate(string y) { return y[0] == 'B' && CoSo(y); })) nghi = true;
                    else if (LaTang(i))
                    {
                        Tu n = At(i + 1);
                        if (!(DienHinh(i + 1) && kq.Count > 1 || (mo >= 0 || !noi) && kq.Count > 0 && n.Loai == LoaiTu.Chu && !TANG_KHAC.Contains(n.K) && !SO_CHU.Contains(n.K))) nghi = true;
                    }
                    else if ((x.V == "chẵn" || x.V == "lẻ" && !Chu(i - 1, "ban") || !dau && (x.K == "chan" || x.K == "le") && At(i - 1).Loai != LoaiTu.Chu && At(i + 1).Loai != LoaiTu.Chu) && kq.Count > 1 && Gon(kq).Contains("-")) nghi = true;
                    else if (x.Loai == LoaiTu.Tat)                      // "TẦNG 3 - T1": tên khối; "T3-T5", ", B2", "HẦM (B2)": có thể là tầng
                    {
                        bool b = "bh".Contains(x.V.Substring(0, 1)); string k = (b ? "B" : "") + x.So + x.Duoi.ToUpperInvariant();
                        if (!kq.Contains(k) && (At(i - 1).Loai == LoaiTu.Va || b && kq.Exists(delegate(string y) { return y[0] == 'B'; }) || At(i - 1).Loai == LoaiTu.Noi && At(i - 2).Loai == LoaiTu.Tat)
                            || b && !kq.Contains(k) && (At(i + 1).Loai == LoaiTu.Noi || At(i + 1).Loai == LoaiTu.Va) && LaTang(i + 2) || (At(i + 1).Loai == LoaiTu.Noi || At(i + 1).Loai == LoaiTu.Va) && (LaSo(i + 2) || At(i + 2).Loai == LoaiTu.Tat && !kq.Contains((b ? "B" : "") + At(i + 2).So))) nghi = true;
                    }
                    else if (noi && x.Loai == LoaiTu.Chu && (SO_CHU.Contains(x.K) && (!dau || x.V != x.K || x.V == "hai" || x.V == "ba") && At(i + 1).Loai != LoaiTu.Chu || Chu(i, "ky") && Chu(i + 1, "thuat") && At(i + 2).Loai != LoaiTu.Chu)) nghi = true;
                    else if (LaThuong(i) && dau) nghi = true;
                    else if (!dau && Chu(i, "to")) nghi = true;
                }
                if (nhieu && kq.Count < 2 || coLa && kq.Count < 2 || coLa && t.Exists(delegate(Tu x) { return x.Loai == LoaiTu.Ma && !x.Bo && x.V[0] == 'f'; }) || coDem && kq.Count == 0 || demSau > 0 && kq.Count < 2) nghi = true;
            }
        }
    }
}
