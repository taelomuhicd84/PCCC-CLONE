// Xuất phiên bóc khối lượng ra .xlsx: THONG_KE (form 13_HSNT đọc thẳng), KHOI_LUONG, DIEN_GIAI, CANH_BAO. Công thức sống kèm kết quả tính sẵn.
// File thuần .NET, ghi zip + XML, không cần Excel, không file mẫu. Thử: 04_KIEM_THU/Thu07_Xlsx.cs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace TKPCCC.KhoiLuong
{
    public static class KlXlsx
    {
        const string CHUNG = "CÔNG TRÌNH";          // cột cho phần không thuộc khu nào; 13_HSNT cũng gọi vị trí này là "Công trình"
        const double EPS = 1e-6;
        // chỉ số ô trong styles.xml, xem Kieu()
        const int TIEU_DE = 1, NHO = 2, DE = 3, NHOM = 4, HANG_MUC = 5, DL = 6;     // ô dữ liệu = DL + màu × 4 + kiểu
        const int TRAI = 0, GIUA = 1, NGUYEN = 2, LE = 3;
        static readonly NumberFormatInfo VN = new NumberFormatInfo { NumberDecimalSeparator = ",", NumberGroupSeparator = "." };
        static readonly string[] LA_MA = "I II III IV V VI VII VIII IX X XI XII XIII XIV XV XVI XVII XVIII XIX XX".Split(' ');

        public static byte[] Tao(PhienKl p, BoDuLieu d)
        {
            List<Dong> ds = p.Dong.Where(x => !x.An).ToList();
            List<string> muc = d.Muc.Select(m => m.Ma).Concat(ds.Select(x => x.Muc)).Distinct().ToList();
            Dictionary<Dong, int> dong = new Dictionary<Dong, int>();
            string oKl;
            List<Trang> t = new List<Trang>();
            t.Add(ThongKe(p, d, ds));
            t.Add(KhoiLuong(p, d, ds, muc, dong, out oKl));
            t.Add(DienGiai(d, ds, muc, dong, oKl));
            t.Add(CanhBao(p, d));
            return Goi(t);
        }

        /// Tên in ra của một dòng: tên + quy cách, dây và cáp luôn nói rõ chống cháy hay không. Bảng trên bản vẽ, cửa sổ dùng chung được.
        public static string TenHang(Dong x, BoDuLieu d)
        {
            VatTuKl v = d.Tim(x.Ma);
            string s = x.Ten != "" ? x.Ten : v != null ? v.Ten : x.Ma;
            if (x.QuyCach != "" && s.IndexOf(x.QuyCach, StringComparison.OrdinalIgnoreCase) < 0) s += " " + x.QuyCach;
            if (v == null || !v.ChongChay.HasValue) return s;
            if (!v.ChongChay.Value) return s + " (KHÔNG chống cháy)";
            return s.IndexOf("chống cháy", StringComparison.OrdinalIgnoreCase) >= 0 ? s : s + " (CHỐNG CHÁY)";
        }

        // ---------- 4 trang ----------

        /// Đúng form KHOI_LUONG_MAU.xlsx. Máy đọc 13_HSNT lấy sheet đầu tiên, coi MỌI cột giữa TÊN THIẾT BỊ và TỔNG là khu, và cộng các khu chứ không lấy TỔNG.
        static Trang ThongKe(PhienKl p, BoDuLieu d, List<Dong> ds)
        {
            Dictionary<string, string> hsnt = d.Muc.ToDictionary(m => m.Ma, m => m.Hsnt);
            Func<Dong, string> hm = x => { string h; return hsnt.TryGetValue(x.Muc, out h) ? h : ""; };
            // "lô", "m3" không phải thiết bị đếm cái nên không vào hồ sơ nghiệm thu
            List<Dong> tb = ds.Where(x => hm(x) != "" && x.DemCai && x.Dvt != "lô" && x.Dvt != "m3" && x.Dung > EPS).ToList();
            List<Dictionary<string, double>> chia = tb.Select(x => Chia(x, true)).ToList();
            List<string> cot = Cot(p, chia);
            int tong = 4 + cot.Count;
            Trang t = new Trang("THONG_KE", 2, new double[] { 21, 6, 50 }.Concat(cot.Select(c => 15.0)).Concat(new[] { 12.0 }));
            t.GopHang(TIEU_DE, "THỐNG KÊ THIẾT BỊ PCCC", 24);
            t.Mo(32); foreach (string s in new[] { "HẠNG MỤC", "STT", "TÊN THIẾT BỊ" }.Concat(cot).Concat(new[] { "TỔNG" })) t.O(DE, s); t.Dong();
            foreach (string h in d.Muc.Select(m => m.Hsnt).Where(h => h != "").Distinct())
            {
                int dau = t.R + 1, stt = 0;
                foreach (string ma in d.Muc.Where(m => m.Hsnt == h).Select(m => m.Ma))
                    for (int i = 0; i < tb.Count; i++)
                    {
                        if (tb[i].Muc != ma) continue;
                        int mau = Mau(tb[i]), so = mau + (Nguyen(tb[i]) ? NGUYEN : LE);
                        t.Mo(0); t.O(HANG_MUC, stt == 0 ? h : null); t.O(mau + GIUA, ++stt); t.O(mau + TRAI, TenHang(tb[i], d));
                        foreach (string c in cot) t.O(so, Lay(chia[i], c));
                        t.O(so, tb[i].Dung, "SUM(D" + t.R + ":" + Chu(tong - 1) + t.R + ")"); t.Dong();
                    }
                if (stt > 1) t.Gop.Add("A" + dau + ":A" + t.R);
            }
            return t;
        }

        static Trang KhoiLuong(PhienKl p, BoDuLieu d, List<Dong> ds, List<string> muc, Dictionary<Dong, int> dong, out string oKl)
        {
            Dictionary<Dong, Dictionary<string, double>> chia = ds.ToDictionary(x => x, x => Chia(x, false));
            List<string> cot = Cot(p, chia.Values);
            string them = Chu(4 + cot.Count), kl = Chu(5 + cot.Count), hh = Chu(6 + cot.Count);
            oKl = "KHOI_LUONG!" + kl;
            Trang t = new Trang("KHOI_LUONG", 4, new double[] { 6, 48, 8 }.Concat(cot.Select(c => 12.0)).Concat(new double[] { 11, 13, 10, 13, 26, 34 }));
            t.GopHang(TIEU_DE, "BẢNG KHỐI LƯỢNG HỆ THỐNG PCCC", 24);
            t.GopHang(NHO, string.Join("    ", new[] { p.DuAn, p.BanVe == "" ? "" : "Bản vẽ: " + p.BanVe, p.Luc == "" ? "" : "Bóc lúc: " + p.Luc, p.DonVi == "" ? "" : "Đơn vị bản vẽ: " + p.DonVi }.Where(s => s != "").ToArray()), 16);
            t.GopHang(NHO, "Nền vàng: số gõ đè hoặc gõ tay. Nền cam: máy tự đoán mã, cần xem lại. Đặt hàng = Khối lượng × (1 + Hao hụt); hàng đếm cái làm tròn lên. Hao hụt sửa thẳng được. " + BoHaoHut(d), 45);
            t.Mo(32); foreach (string s in new[] { "STT", "Tên hàng hóa", "ĐVT" }.Concat(cot).Concat(new[] { "Cộng thêm", "Khối lượng", "Hao hụt (%)", "Đặt hàng", "Cách lấy", "Ghi chú" })) t.O(DE, s); t.Dong();
            int nhom = 0;
            foreach (string ma in muc)
            {
                List<Dong> n = ds.Where(x => x.Muc == ma).ToList();
                if (n.Count == 0) continue;
                t.Mo(0); t.O(NHOM, nhom < LA_MA.Length ? LA_MA[nhom] : (nhom + 1).ToString(CultureInfo.InvariantCulture)); nhom++;
                t.O(NHOM, d.TenMuc(ma).ToUpper()); for (int i = 0; i < cot.Count + 7; i++) t.O(NHOM, null); t.Dong();
                int stt = 0;
                foreach (Dong x in n)
                {
                    int mau = Mau(x), so = mau + (Nguyen(x) ? NGUYEN : LE);
                    bool chot = !double.IsNaN(x.Chot);
                    t.Mo(0); dong[x] = t.R;
                    t.O(mau + GIUA, ++stt); t.O(mau + TRAI, TenHang(x, d)); t.O(mau + GIUA, x.Dvt);
                    foreach (string c in cot) t.O(so, Lay(chia[x], c));
                    t.O(so, x.Them == 0 ? null : (object)x.Them);
                    t.O(so, x.Dung, chot ? null : "SUM(D" + t.R + ":" + them + t.R + ")");
                    t.O(mau + GIUA, x.HaoHut);
                    string dat = kl + t.R + "*(1+" + hh + t.R + "/100)";
                    t.O(x.DemCai ? mau + NGUYEN : so, x.DatHang, x.DemCai ? "CEILING(" + dat + "-0.000001,1)" : dat);
                    t.O(mau + TRAI, CachLay(x));
                    string m2 = x.M2 > 0 && x.Dvt != "m2" ? "diện tích vỏ " + So(x.M2) + " m²" : "";
                    t.O(mau + TRAI, string.Join("; ", new[] { x.GhiChu, m2 }.Where(s => s != "").ToArray()));
                    t.Dong();
                }
            }
            return t;
        }

        /// "Bộ hao hụt: Theo bảng của bạn (dây 10 %, …)."
        static string BoHaoHut(BoDuLieu d)
        {
            return "Bộ hao hụt: " + BoDuLieu.TenBoHaoHut(d.BoHaoHut) + " (" + string.Join(", ", d.QuyUoc.Where(q => !double.IsNaN(q.DinhMuc)).Select(q => q.Ten.Replace("Hao hụt ", "").Replace(" khi đặt hàng", "") + " " + So(q.Tri) + " %").ToArray()) + ").";
        }

        static Trang DienGiai(BoDuLieu d, List<Dong> ds, List<string> muc, Dictionary<Dong, int> dong, string oKl)
        {
            Trang t = new Trang("DIEN_GIAI", 2, new double[] { 30, 48, 8, 13, 80 });
            t.GopHang(TIEU_DE, "DIỄN GIẢI KHỐI LƯỢNG", 24);
            t.Mo(20); foreach (string s in new[] { "Mục", "Tên hàng hóa", "ĐVT", "Khối lượng", "Diễn giải" }) t.O(DE, s); t.Dong();
            foreach (Dong x in muc.SelectMany(m => ds.Where(y => y.Muc == m)))
            {
                int mau = Mau(x);
                List<string> c = x.DienGiai.Where(s => !string.IsNullOrEmpty(s)).ToList();
                if (!double.IsNaN(x.Chot)) c.Add("gõ đè " + So(x.Chot) + " thay cho số máy " + So(x.May + x.Them));
                if (c.Count == 0) c.Add(CachLay(x));
                for (int i = 0; i < c.Count; i++)
                {
                    bool dau = i == 0;
                    t.Mo(0); t.O(mau + TRAI, dau ? d.TenMuc(x.Muc) : null); t.O(mau + TRAI, dau ? TenHang(x, d) : null); t.O(mau + GIUA, dau ? x.Dvt : null);
                    t.O(mau + (Nguyen(x) ? NGUYEN : LE), dau ? (object)x.Dung : null, dau ? oKl + dong[x] : null); t.O(mau + TRAI, c[i]); t.Dong();
                }
            }
            return t;
        }

        static Trang CanhBao(PhienKl p, BoDuLieu d)
        {
            Trang t = new Trang("CANH_BAO", 2, new double[] { 6, 24, 120 });
            t.GopHang(TIEU_DE, "CẢNH BÁO, PHẦN CHƯA TÍNH", 24);
            t.Mo(20); foreach (string s in new[] { "STT", "Loại", "Nội dung" }) t.O(DE, s); t.Dong();
            int stt = 0;
            Action<int, string, string> ghi = (mau, loai, s) => { t.Mo(0); t.O(DL + mau * 4 + GIUA, ++stt); t.O(DL + mau * 4 + TRAI, loai); t.O(DL + mau * 4 + TRAI, s); t.Dong(); };
            foreach (string s in p.CanhBao) ghi(0, "Cảnh báo", s);
            foreach (LopLa l in p.Lop.Where(x => !x.DaGan))
            {
                string s = "layer " + l.Lop + ": " + l.SoNet + " nét, " + So(l.Met) + " m";
                if (Co(l.Ma)) ghi(2, "Máy đoán layer", s + ", tính là " + Ten(d, l.Ma) + LyDo(l.GoiY)); else ghi(0, "Layer chưa tính", s + GoiYMa(d, l.GoiY));
            }
            // block chưa gán mà máy không thấy giống thiết bị (đồ đạc, khung tên) thì không kê, kẻo lấp mất dòng cần xem
            foreach (BlockLa b in p.Block.Where(x => !x.DaGan && (Co(x.Ma) || x.GoiY.Ma != "" || x.GoiY.Loai == "thiet_bi")))
            {
                string s = "block " + b.Ten + (b.TrangThai == "" ? "" : " [" + b.TrangThai + "]") + ": " + b.So + " cái";
                if (Co(b.Ma)) ghi(2, "Máy đoán block", s + ", tính là " + Ten(d, b.Ma) + LyDo(b.GoiY)); else ghi(0, "Block chưa tính", s + GoiYMa(d, b.GoiY));
            }
            if (stt == 0) ghi(0, "", "Không có cảnh báo.");
            return t;
        }

        static bool Co(string ma) { return ma != "" && ma != BoDuLieu.BO_QUA; }
        static string Ten(BoDuLieu d, string ma) { VatTuKl v = d.Tim(ma); return v == null ? ma : v.Ten + " (" + ma + ")"; }
        static string LyDo(GoiY g) { return g.LyDo == "" ? "" : " vì " + g.LyDo; }
        static string GoiYMa(BoDuLieu d, GoiY g) { return g.Ma == "" ? ", chưa gán mã" : ", chưa gán mã; gợi ý " + Ten(d, g.Ma) + LyDo(g); }

        // ---------- số của một dòng ----------

        /// Số từng khu, cộng lại đúng bằng số máy; phần không thuộc khu nào vào cột CÔNG TRÌNH.
        /// dung = true (THONG_KE, không có cột Cộng thêm): cộng lại bằng khối lượng dùng. Số gõ đè không biết của khu nào nên chỉ giữ khu khi dòng có đúng một khu.
        static Dictionary<string, double> Chia(Dong x, bool dung)
        {
            Dictionary<string, double> r = x.TheoKhu.Where(k => k.Key != "" && k.Value != 0).ToDictionary(k => k.Key, k => k.Value);
            double du = x.May - r.Values.Sum(), cu;
            if (Math.Abs(du) > EPS) r[CHUNG] = du + (r.TryGetValue(CHUNG, out cu) ? cu : 0);
            if (dung && Math.Abs(x.Dung - x.May) > EPS)
            {
                string k = r.Count == 1 ? r.Keys.First() : CHUNG;
                r.Clear(); r[k] = x.Dung;
            }
            return r;
        }
        static List<string> Cot(PhienKl p, IEnumerable<Dictionary<string, double>> chia)
        {
            List<string> c = p.CotKhu().Where(k => k != "").Distinct().ToList();
            if (!c.Contains(CHUNG) && (c.Count == 0 || chia.Any(x => x.ContainsKey(CHUNG)))) c.Add(CHUNG);
            return c;
        }
        static object Lay(Dictionary<string, double> r, string k) { double x; return r.TryGetValue(k, out x) ? (object)x : null; }
        static int Mau(Dong x) { return DL + 4 * (!double.IsNaN(x.Chot) || x.Cach == CachKl.Tay ? 1 : x.Ngo ? 2 : 0); }
        static bool Nguyen(Dong x) { return x.DemCai && x.Dung == Math.Floor(x.Dung); }
        static string So(double x) { return x.ToString("#,##0.##", VN); }
        static string CachLay(Dong x)
        {
            string s = x.Cach == CachKl.Dem ? "đếm ký hiệu" : x.Cach == CachKl.Do ? "đo chiều dài nét" : x.Cach == CachKl.OngGio ? "đo ống gió" : x.Cach == CachKl.SuyRa ? "suy ra" : "gõ tay";
            if (!double.IsNaN(x.Chot) && x.Cach != CachKl.Tay) s = "gõ đè, máy: " + So(x.May + x.Them) + " (" + s + ")";
            return x.Ngo ? s + ", máy đoán mã" : s;
        }

        // ---------- ghi .xlsx ----------

        sealed class Trang
        {
            public readonly string Ten; public readonly int De; public readonly double[] Rong;   // De: dòng tiêu đề, đóng băng và lặp lại khi in
            public readonly List<string> Gop = new List<string>();
            public readonly StringBuilder B = new StringBuilder();
            public int R; int c;
            public Trang(string ten, int de, IEnumerable<double> rong) { Ten = ten; De = de; Rong = rong.ToArray(); }
            /// cao = 0: Excel tự chỉnh theo chữ.
            public void Mo(double cao) { R++; c = 0; B.Append("<row r=\"" + R + "\"" + (cao > 0 ? " ht=\"" + So64(cao) + "\" customHeight=\"1\"" : "") + ">"); }
            public void Dong() { B.Append("</row>"); }
            public void GopHang(int s, string chu, double cao) { Mo(cao); O(s, chu); Dong(); Gop.Add("A" + R + ":" + Chu(Rong.Length) + R); }
            public void O(int s, object v) { O(s, v, null); }
            /// v: chữ hoặc số, null = ô trống có viền; f: công thức, khi đó v là kết quả đã tính.
            public void O(int s, object v, string f)
            {
                string chu = v as string, o = "<c r=\"" + Chu(++c) + R + "\" s=\"" + s + "\"";
                if (v == null || chu == "") { B.Append(o + "/>"); return; }
                if (chu != null) { B.Append(o + " t=\"inlineStr\"><is><t xml:space=\"preserve\">" + M(chu) + "</t></is></c>"); return; }
                double x = Convert.ToDouble(v, CultureInfo.InvariantCulture);
                if (double.IsNaN(x) || double.IsInfinity(x)) throw new InvalidOperationException("Ô " + Chu(c) + R + " trang " + Ten + " chưa có số, chưa xuất Excel được.");
                B.Append(o + ">" + (f == null ? "" : "<f>" + M(f) + "</f>") + "<v>" + So64(x) + "</v></c>");
            }
        }

        static string So64(double x) { return x.ToString("R", CultureInfo.InvariantCulture); }
        /// Số cột → chữ cột: 1 = A, 27 = AA.
        static string Chu(int c) { string s = ""; for (; c > 0; c = (c - 1) / 26) s = (char)('A' + (c - 1) % 26) + s; return s; }
        static string M(string s)
        {
            s = Regex.Replace(s, "[\x00-\x08\x0B\x0C\x0E-\x1F\uFFFE\uFFFF]", "");
            if (s.Length > 32000) s = s.Substring(0, 32000) + "…";    // Excel nhận tối đa 32767 ký tự một ô
            return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
        }

        const string DAU = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\n", MAIN = "http://schemas.openxmlformats.org/spreadsheetml/2006/main",
            QH = "http://schemas.openxmlformats.org/officeDocument/2006/relationships", GOI = "http://schemas.openxmlformats.org/package/2006/";

        static byte[] Goi(List<Trang> ds)
        {
            StringBuilder loai = new StringBuilder(), so = new StringBuilder(), ten = new StringBuilder(), rel = new StringBuilder();
            using (MemoryStream ms = new MemoryStream())
            {
                using (ZipArchive z = new ZipArchive(ms, ZipArchiveMode.Create, true))
                {
                    for (int i = 0; i < ds.Count; i++)
                    {
                        int n = i + 1;
                        loai.Append("<Override PartName=\"/xl/worksheets/sheet" + n + ".xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>");
                        so.Append("<sheet name=\"" + ds[i].Ten + "\" sheetId=\"" + n + "\" r:id=\"rId" + n + "\"/>");
                        ten.Append("<definedName name=\"_xlnm.Print_Titles\" localSheetId=\"" + i + "\">" + ds[i].Ten + "!$1:$" + ds[i].De + "</definedName>");
                        rel.Append("<Relationship Id=\"rId" + n + "\" Type=\"" + QH + "/worksheet\" Target=\"worksheets/sheet" + n + ".xml\"/>");
                        Ghi(z, "xl/worksheets/sheet" + n + ".xml", TrangXml(ds[i], i == 0));
                    }
                    Ghi(z, "[Content_Types].xml", "<Types xmlns=\"" + GOI + "content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/>"
                        + "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>"
                        + "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>" + loai + "</Types>");
                    Ghi(z, "_rels/.rels", "<Relationships xmlns=\"" + GOI + "relationships\"><Relationship Id=\"rId1\" Type=\"" + QH + "/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");
                    Ghi(z, "xl/workbook.xml", "<workbook xmlns=\"" + MAIN + "\" xmlns:r=\"" + QH + "\"><sheets>" + so + "</sheets><definedNames>" + ten + "</definedNames><calcPr calcId=\"162913\" fullCalcOnLoad=\"1\"/></workbook>");
                    Ghi(z, "xl/_rels/workbook.xml.rels", "<Relationships xmlns=\"" + GOI + "relationships\">" + rel + "<Relationship Id=\"rId" + (ds.Count + 1) + "\" Type=\"" + QH + "/styles\" Target=\"styles.xml\"/></Relationships>");
                    Ghi(z, "xl/styles.xml", Kieu());
                }
                return ms.ToArray();
            }
        }

        static void Ghi(ZipArchive z, string ten, string s)
        {
            byte[] b = Encoding.UTF8.GetBytes(DAU + s);
            using (Stream o = z.CreateEntry(ten, CompressionLevel.Optimal).Open()) o.Write(b, 0, b.Length);
        }

        /// Thứ tự thẻ theo lược đồ của Excel: đảo là Excel báo file hỏng.
        static string TrangXml(Trang t, bool chon)
        {
            StringBuilder b = new StringBuilder("<worksheet xmlns=\"" + MAIN + "\"><sheetPr><pageSetUpPr fitToPage=\"1\"/></sheetPr><dimension ref=\"A1:" + Chu(t.Rong.Length) + t.R + "\"/>");
            b.Append("<sheetViews><sheetView" + (chon ? " tabSelected=\"1\"" : "") + " workbookViewId=\"0\"><pane ySplit=\"" + t.De + "\" topLeftCell=\"A" + (t.De + 1) + "\" activePane=\"bottomLeft\" state=\"frozen\"/><selection pane=\"bottomLeft\"/></sheetView></sheetViews>");
            b.Append("<sheetFormatPr defaultRowHeight=\"15\"/><cols>");
            for (int i = 1; i <= t.Rong.Length; i++) b.Append("<col min=\"" + i + "\" max=\"" + i + "\" width=\"" + So64(t.Rong[i - 1]) + "\" customWidth=\"1\"/>");
            b.Append("</cols><sheetData>").Append(t.B).Append("</sheetData><mergeCells count=\"" + t.Gop.Count + "\">");
            foreach (string g in t.Gop) b.Append("<mergeCell ref=\"" + g + "\"/>");
            b.Append("</mergeCells><printOptions horizontalCentered=\"1\"/><pageMargins left=\"0.4\" right=\"0.4\" top=\"0.5\" bottom=\"0.6\" header=\"0.3\" footer=\"0.3\"/>");
            b.Append("<pageSetup paperSize=\"9\" orientation=\"landscape\" fitToWidth=\"1\" fitToHeight=\"0\"/><headerFooter><oddFooter>&amp;R&amp;P/&amp;N</oddFooter></headerFooter></worksheet>");
            return b.ToString();
        }

        static string Kieu()
        {
            Func<string, string, string> chu = (dam, co) => "<font>" + dam + "<sz val=\"" + co + "\"/><name val=\"Times New Roman\"/><family val=\"1\"/></font>";
            Func<string, string> nen = mau => "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF" + mau + "\"/><bgColor indexed=\"64\"/></patternFill></fill>";
            Func<int, int, int, int, string, string> xf = (so, font, fill, vien, can) => "<xf numFmtId=\"" + so + "\" fontId=\"" + font + "\" fillId=\"" + fill + "\" borderId=\"" + vien
                + "\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment " + can + " vertical=\"center\" wrapText=\"1\"/></xf>";
            const string T = "horizontal=\"left\"", G = "horizontal=\"center\"", P = "horizontal=\"right\"";
            List<string> x = new List<string> { "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>", xf(0, 2, 0, 0, G), xf(0, 3, 0, 0, T), xf(0, 1, 4, 1, G), xf(0, 1, 5, 1, T), xf(0, 1, 0, 1, G) };
            foreach (int n in new[] { 0, 2, 3 }) { x.Add(xf(0, 0, n, 1, T)); x.Add(xf(0, 0, n, 1, G)); x.Add(xf(3, 0, n, 1, P)); x.Add(xf(4, 0, n, 1, P)); }
            string canh = string.Concat(new[] { "left", "right", "top", "bottom" }.Select(c => "<" + c + " style=\"thin\"><color auto=\"1\"/></" + c + ">").ToArray());
            return "<styleSheet xmlns=\"" + MAIN + "\"><fonts count=\"4\">" + chu("", "11") + chu("<b/>", "11") + chu("<b/>", "14") + chu("<i/>", "10") + "</fonts>"
                + "<fills count=\"6\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill>" + nen("FFFF99") + nen("F8CBAD") + nen("D9E1F2") + nen("EDEDED") + "</fills>"
                + "<borders count=\"2\"><border><left/><right/><top/><bottom/><diagonal/></border><border>" + canh + "<diagonal/></border></borders>"
                + "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs><cellXfs count=\"" + x.Count + "\">" + string.Concat(x.ToArray()) + "</cellXfs>"
                + "<cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles></styleSheet>";
        }
    }
}
