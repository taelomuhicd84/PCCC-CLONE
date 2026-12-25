// Thử xuất Excel: đọc lại zip bằng XML, tính lại từng công thức, đối chiếu số tính tay. Đặt TKPCCC_KL_XLSX=<file> thì ghi thêm file ra để mở bằng Excel.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using TKPCCC.KhoiLuong;

namespace TKPCCC.TinhToan
{
    public static class Thu07_Xlsx
    {
        static Dong D(string muc, string ma, string dvt, double t1, double t2, double them, double hh, CachKl cach)
        {
            Dong d = new Dong { Muc = muc, Ma = ma, Dvt = dvt, May = t1 + t2, Them = them, HaoHut = hh, Cach = cach };
            if (t1 != 0) d.TheoKhu["Tầng 1"] = t1;
            if (t2 != 0) d.TheoKhu["Tầng 2"] = t2;
            return d;
        }

        static PhienKl Mau()
        {
            PhienKl p = new PhienKl { BanVe = "thu <A&B>.dwg", Luc = "25/12/2026 10:00", DonVi = "mm" };
            p.Khu.Add(new KhuKl { Ten = "Tầng 1" }); p.Khu.Add(new KhuKl { Ten = "Tầng 2" });
            p.Dong.Add(D("BAO_CHAY", "BC_KHOI", "cái", 12, 8, 0, 0, CachKl.Dem));
            Dong nut = D("BAO_CHAY", "BC_NUT", "cái", 5, 5, 0, 0, CachKl.Dem); nut.Chot = 8; p.Dong.Add(nut);
            Dong fr = D("BAO_CHAY", "DAY_BC_10_FR", "m", 36, 24, 36.5, 1, CachKl.Do); fr.DienGiai.Add("mặt bằng 60,00 m"); fr.DienGiai.Add("xuống thiết bị 36,50 m"); p.Dong.Add(fr);
            p.Dong.Add(D("BAO_CHAY", "DAY_BC_10", "m", 40, 0, 0, 1, CachKl.Do));
            p.Dong.Add(D("SPRINKLER", "SPR_DAU_UP", "cái", 105, 50, 0, 1, CachKl.Dem));
            Dong ong = D("SPRINKLER", "ONG_DN25", "m", 10.25, 0, 0, 0.5, CachKl.Do); ong.Ngo = true; p.Dong.Add(ong);
            p.Dong.Add(new Dong { Muc = "VACH_TUONG", Ma = "HVT_VOI", Dvt = "cuộn", May = 4, Cach = CachKl.SuyRa });
            Dong gio = D("KHOI", "ONG_GIO_HK", "m", 3, 0, 0, 0, CachKl.OngGio); gio.QuyCach = "400x200 EI30"; gio.M2 = 3.6; p.Dong.Add(gio);
            p.Dong.Add(new Dong { Muc = "BAO_CHAY", Ma = "BC_NHIET", Dvt = "cái", May = 99, An = true });
            p.CanhBao.Add("thử \u0001 & <b>");
            p.Lop.Add(new LopLa { Lop = "TUYEN", SoNet = 3, Met = 1234.5 });
            p.Block.Add(new BlockLa { Ten = "BAN GHE", So = 40 });
            return p;
        }

        public static void Chay(ThuKiem k)
        {
            BoDuLieu d = Thu07_DuLieu.Mau("");
            PhienKl p = Mau();
            byte[] b = KlXlsx.Tao(p, d);
            string ra = Environment.GetEnvironmentVariable("TKPCCC_KL_XLSX");
            if (!string.IsNullOrEmpty(ra)) File.WriteAllBytes(ra, b);
            List<string> loi = new List<string>(), gop;
            Dictionary<string, object> o = Doc(b, loi, out gop);
            Func<string, object> x = a => { object v; return o.TryGetValue(a, out v) ? v : null; };

            // THONG_KE: A HẠNG MỤC, B STT, C TÊN, D Tầng 1, E Tầng 2, F CÔNG TRÌNH, G TỔNG; dòng 3 trở đi.
            k.Chu("XLSX THONG_KE dòng đề", string.Join("|", "ABCDEFG".Select(c => (string)x("THONG_KE!" + c + "2")).ToArray()), "HẠNG MỤC|STT|TÊN THIẾT BỊ|Tầng 1|Tầng 2|CÔNG TRÌNH|TỔNG");
            k.Dung("XLSX THONG_KE đếm cái theo khu, 12 + 8 = 20", (string)x("THONG_KE!A3") == "BÁO CHÁY" && So(x("THONG_KE!D3")) == 12 && So(x("THONG_KE!E3")) == 8 && So(x("THONG_KE!G3")) == 20);
            k.Dung("XLSX THONG_KE gõ đè 8 (máy 5 + 5): về cột CÔNG TRÌNH để cộng khu vẫn ra 8", x("THONG_KE!D4") == null && x("THONG_KE!E4") == null && So(x("THONG_KE!F4")) == 8 && So(x("THONG_KE!G4")) == 8);
            // CHỮA CHÁY theo thứ tự mục: VACH_TUONG (vòi 4, không khu) rồi SPRINKLER (105 + 50 = 155); dây, ống, ống gió không vào; dòng ẩn không vào.
            k.Dung("XLSX THONG_KE nhóm CHỮA CHÁY, không có dây, ống", (string)x("THONG_KE!A5") == "CHỮA CHÁY" && So(x("THONG_KE!B5")) == 1 && So(x("THONG_KE!F5")) == 4 && So(x("THONG_KE!B6")) == 2 && So(x("THONG_KE!G6")) == 155 && x("THONG_KE!C7") == null);
            k.Dung("XLSX THONG_KE gộp ô HẠNG MỤC", gop.Contains("THONG_KE!A3:A4") && gop.Contains("THONG_KE!A5:A6"));

            // KHOI_LUONG: D, E khu, F CÔNG TRÌNH, G cộng thêm, H khối lượng, I hao hụt, J đặt hàng; dòng 5 = tên mục I, dòng 6..9 báo cháy.
            k.Dung("XLSX KHOI_LUONG tên cột", (string)x("KHOI_LUONG!G4") == "Cộng thêm" && (string)x("KHOI_LUONG!H4") == "Khối lượng" && (string)x("KHOI_LUONG!J4") == "Đặt hàng" && (string)x("KHOI_LUONG!A5") == "I");
            k.Dung("XLSX in bộ hao hụt đang dùng", ((string)x("KHOI_LUONG!A3")).Contains("Bộ hao hụt: Theo bảng của bạn (dây 10 %, cáp nguồn 5 %, ống thép 20 %, "), (string)x("KHOI_LUONG!A3"));
            k.Dung("XLSX gõ đè: khối lượng 8, khu vẫn là số máy 5 và 5", So(x("KHOI_LUONG!H7")) == 8 && So(x("KHOI_LUONG!D7")) == 5 && So(x("KHOI_LUONG!E7")) == 5);
            k.Gan("XLSX dây chống cháy 36 + 24 + 36,5 = 96,5", So(x("KHOI_LUONG!H8")), 96.5, 1e-12);
            k.Gan("XLSX đặt hàng dây 96,5 × 1,01 = 97,465", So(x("KHOI_LUONG!J8")), 97.465, 1e-12);
            string ten = (string)x("KHOI_LUONG!B8"), ten2 = (string)x("KHOI_LUONG!B9");
            k.Dung("XLSX tên dây nói rõ chống cháy: " + ten + " / " + ten2, ten.EndsWith("(CHỐNG CHÁY)") && ten2.EndsWith("(KHÔNG chống cháy)"));
            // Thứ tự mục của khoi_luong.json: VACH_TUONG (10 tên mục, 11 vòi), SPRINKLER (12, 13 đầu phun, 14 ống), KHOI (15, 16 ống gió).
            k.Gan("XLSX đầu phun 155 × 1,01 = 156,55 làm tròn lên 157", So(x("KHOI_LUONG!J13")), 157, 1e-12);
            k.Gan("XLSX ống 10,25 × 1,005 = 10,30125", So(x("KHOI_LUONG!J14")), 10.30125, 1e-12);
            k.Dung("XLSX ống gió ghép quy cách, ghi m²", ((string)x("KHOI_LUONG!B16")).EndsWith(" 400x200 EI30") && (string)x("KHOI_LUONG!L16") == "diện tích vỏ 3,6 m²");

            // DIEN_GIAI: dòng 3 khói, 4 nút, 5–6 hai câu của dây chống cháy.
            k.Dung("XLSX DIEN_GIAI hai câu của dây, số nối sang KHOI_LUONG", So(x("DIEN_GIAI!D5")) == 96.5 && (string)x("DIEN_GIAI!E5") == "mặt bằng 60,00 m" && (string)x("DIEN_GIAI!E6") == "xuống thiết bị 36,50 m" && (string)x("DIEN_GIAI!E4") == "gõ đè 8 thay cho số máy 10");
            k.Dung("XLSX CANH_BAO: thoát ký tự, layer chưa gán có, bàn ghế không", (string)x("CANH_BAO!C3") == "thử  & <b>" && ((string)x("CANH_BAO!C4")).Contains("TUYEN: 3 nét, 1.234,5 m") && x("CANH_BAO!C5") == null);
            k.Dung("XLSX cấu trúc file, công thức tính lại khớp", loi.Count == 0, loi.Count + " lỗi: " + string.Join("; ", loi.Take(6).ToArray()));

            PhienKl r = new PhienKl(); List<string> loi2 = new List<string>();
            r.Dong.Add(new Dong { Muc = "BAO_CHAY", Ma = "BC_KHOI", Dvt = "cái", May = 7, TheoKhu = new Dictionary<string, double> { { "", 7 } } });
            o = Doc(KlXlsx.Tao(r, d), loi2, out gop);
            k.Dung("XLSX không chia khu: một cột CÔNG TRÌNH", (string)x("THONG_KE!D2") == "CÔNG TRÌNH" && So(x("THONG_KE!D3")) == 7 && (string)x("THONG_KE!E2") == "TỔNG" && (string)x("CANH_BAO!C3") == "Không có cảnh báo." && loi2.Count == 0);
            o = Doc(KlXlsx.Tao(new PhienKl(), d), loi2, out gop);
            k.Dung("XLSX phiên rỗng vẫn ra file hợp lệ", loi2.Count == 0 && (string)x("KHOI_LUONG!B4") == "Tên hàng hóa");
        }

        static double So(object v) { return v is double ? (double)v : double.NaN; }

        /// "SHEET!Ô" → chữ hoặc số. Ghi lỗi khi sai thứ tự ô, chỉ số kiểu, thiếu phần, hoặc công thức tính lại khác số đã ghi.
        static Dictionary<string, object> Doc(byte[] b, List<string> loi, out List<string> gop)
        {
            Dictionary<string, XmlDocument> x = new Dictionary<string, XmlDocument>();
            using (ZipArchive z = new ZipArchive(new MemoryStream(b), ZipArchiveMode.Read))
                foreach (ZipArchiveEntry e in z.Entries) { XmlDocument t = new XmlDocument(); using (Stream s = e.Open()) t.Load(s); x[e.FullName] = t; }
            foreach (XmlElement e in x["[Content_Types].xml"].GetElementsByTagName("Override")) if (!x.ContainsKey(e.GetAttribute("PartName").Substring(1))) loi.Add("thiếu " + e.GetAttribute("PartName"));
            foreach (XmlElement e in x["xl/_rels/workbook.xml.rels"].GetElementsByTagName("Relationship")) if (!x.ContainsKey("xl/" + e.GetAttribute("Target"))) loi.Add("thiếu " + e.GetAttribute("Target"));
            int kieu = ((XmlElement)x["xl/styles.xml"].GetElementsByTagName("cellXfs")[0]).ChildNodes.Count;
            Dictionary<string, object> o = new Dictionary<string, object>(); Dictionary<string, string> f = new Dictionary<string, string>();
            gop = new List<string>();
            XmlNodeList sh = x["xl/workbook.xml"].GetElementsByTagName("sheet");
            for (int i = 0; i < sh.Count; i++)
            {
                string ten = ((XmlElement)sh[i]).GetAttribute("name") + "!"; XmlDocument t = x["xl/worksheets/sheet" + (i + 1) + ".xml"]; int truoc = 0;
                foreach (XmlElement h in t.GetElementsByTagName("row"))
                {
                    int r = int.Parse(h.GetAttribute("r")), cot = 0; if (r != ++truoc) loi.Add(ten + "dòng " + r);
                    foreach (XmlElement c in h.ChildNodes)
                    {
                        string a = c.GetAttribute("r");
                        if (Cot(a) != ++cot || !a.EndsWith(r.ToString())) loi.Add(ten + a + " sai chỗ");
                        if (int.Parse(c.GetAttribute("s")) >= kieu) loi.Add(ten + a + " kiểu");
                        if (c["is"] != null) o[ten + a] = c["is"].InnerText;
                        else if (c["v"] != null) o[ten + a] = double.Parse(c["v"].InnerText, CultureInfo.InvariantCulture);
                        if (c["f"] != null) f[ten + a] = c["f"].InnerText;
                    }
                }
                foreach (XmlElement g in t.GetElementsByTagName("mergeCell")) gop.Add(ten + g.GetAttribute("ref"));
            }
            foreach (KeyValuePair<string, string> c in f)
            {
                double v = Tinh(c.Value, c.Key.Substring(0, c.Key.IndexOf('!') + 1), o), ghi = So(o[c.Key]);
                if (!(Math.Abs(v - ghi) < 1e-9)) loi.Add(c.Key + " = " + c.Value + " ra " + v + ", ghi " + ghi);
            }
            return o;
        }
        static int Cot(string a) { int c = 0; foreach (char ch in a) if (ch >= 'A') c = c * 26 + ch - 'A' + 1; return c; }

        /// Tính lại đúng bốn dạng công thức KlXlsx dùng; dạng lạ thì NaN (thành lỗi).
        static double Tinh(string f, string sheet, Dictionary<string, object> o)
        {
            Func<string, double> g = a => { object v; return o.TryGetValue(a.Contains("!") ? a : sheet + a, out v) ? So(v) : 0; };
            Match m = Regex.Match(f, @"^SUM\(([A-Z]+)(\d+):([A-Z]+)\2\)$");
            if (m.Success) return o.Where(k => Regex.IsMatch(k.Key, "^" + sheet + "[A-Z]+" + m.Groups[2].Value + "$")).Where(k => { int c = Cot(k.Key.Substring(sheet.Length)); return c >= Cot(m.Groups[1].Value) && c <= Cot(m.Groups[3].Value); }).Sum(k => So(k.Value));
            m = Regex.Match(f, @"^(CEILING\()?([A-Z]+\d+)\*\(1\+([A-Z]+\d+)/100\)(-0\.000001,1\))?$");
            if (m.Success) { double v = g(m.Groups[2].Value) * (1 + g(m.Groups[3].Value) / 100); return m.Groups[1].Success ? Math.Ceiling(v - 0.000001) : v; }
            return Regex.IsMatch(f, @"^KHOI_LUONG![A-Z]+\d+$") ? g(f) : double.NaN;
        }
    }
}
