// Phép tính 13 hút khói — xuất bảng tính cột áp đúng mẫu, công thức sống. File THUẦN. C# 5.
// Giữ nguyên dòng 1–28 của mẫu, sinh lại từ dòng 30: chèn dòng vào mẫu phải dời công thức, ô gộp, vùng in, dễ sai hơn.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class ExcelHk
    {
        const string MAU = "MAU_COT_AP_QUAT.xlsx", S1 = "xl/worksheets/sheet1.xml", S2 = "xl/worksheets/sheet2.xml", SO = "xl/workbook.xml", HINH = "xl/drawings/drawing2.xml";
        const string TRANG1 = "'Tính cột áp Quạt hút khói'!";
        const int R0 = 30;                                              // dòng 30 + i của trang tính = Dong[i]
        // chỉ số style của mẫu, cột A tới V
        static readonly int[] ST_TB = { 37, 89, 41, 41, 41, 41, 38, 38, 41, 41, 39, 41, 41, 41, 41, 41, 93, 90, 39, 91, 40, 92 };
        static readonly int[] ST_ONG = { 37, 89, 41, 41, 94, 41, 38, 38, 38, 41, 39, 41, 41, 39, 39, 39, 94, 90, 39, 91, 40, 92 };
        static readonly int[] ST_PK = { 37, 89, 41, 41, 142, 41, 143, 143, 143, 41, 39, 41, 41, 39, 39, 39, 142, 90, 39, 91, 40, 92 };
        const int VANG_T = 144, VANG_E = 145, VANG_R = 146;             // ô vàng: số tạm tính

        /// Trả đường dẫn file .xlsx; đã có file cùng tên ⇒ tên thêm _2 (không đè bản người dùng có thể đã sửa tay).
        public static string Ghi(KqHk kq, byte[] png, string thuMuc)
        {
            if (kq.Dong == null || kq.Dong.Count == 0) throw new InvalidOperationException("Chưa có bảng cột áp để xuất Excel: cần tuyến ống không lỗi và lưu lượng quạt.");
            string he = TrinhBayHk.TenHe(kq);
            List<string> thuTu = new List<string>();
            Dictionary<string, byte[]> f = DocMau(thuTu);
            int cuoi, cuoi2;
            f[S1] = Utf(Trang1(Chu(f[S1]), kq, he, out cuoi));
            long cx = 9080500, cy = 3691528;                            // cỡ ảnh trong mẫu, EMU
            if (png != null)
            {
                f["xl/media/so_do.png"] = png;
                double w = cx, h = w * So32(png, 20) / So32(png, 16);
                if (h > 7200000) { w *= 7200000 / h; h = 7200000; }     // cao tối đa 20 cm cho bảng tóm nằm cùng trang
                f[HINH] = Utf(Chu(f[HINH]).Replace("cx=\"" + cx + "\" cy=\"" + cy + "\"", "cx=\"" + (long)w + "\" cy=\"" + (long)h + "\""));
                cy = (long)h;
            }
            f[S2] = Utf(Trang2(Chu(f[S2]), kq, he, cuoi, Math.Max(23, 4 + (int)Math.Ceiling(cy / 12700.0 / 15)), out cuoi2));
            f[SO] = Utf(Chu(f[SO]).Replace("$V$49", "$V$" + cuoi).Replace("$C$43", "$C$" + cuoi2));

            byte[] ra;
            using (MemoryStream ms = new MemoryStream())
            {
                using (ZipArchive z = new ZipArchive(ms, ZipArchiveMode.Create, true))
                    foreach (string ten in thuTu)
                        using (Stream s = z.CreateEntry(ten, CompressionLevel.Optimal).Open()) s.Write(f[ten], 0, f[ten].Length);
                ra = ms.ToArray();
            }
            string tenFile = "COT_AP_QUAT_" + ChuVn.Slug(he) + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm", CultureInfo.InvariantCulture);
            if (!string.IsNullOrEmpty(thuMuc))
            {
                try { return GhiFile(thuMuc, tenFile, ra); }
                catch (UnauthorizedAccessException) { }                 // thư mục bản vẽ chỉ đọc: ghi sang %TEMP% như thuyết minh
                catch (IOException) { }
            }
            return GhiFile(Path.Combine(Path.GetTempPath(), "TKPCCC_TinhToan"), tenFile, ra);
        }

        static string GhiFile(string thuMuc, string ten, byte[] b)
        {
            Directory.CreateDirectory(thuMuc);
            string f = Path.Combine(thuMuc, ten + ".xlsx");
            for (int i = 2; File.Exists(f); i++) f = Path.Combine(thuMuc, ten + "_" + i + ".xlsx");
            File.WriteAllBytes(f, b);
            return f;
        }

        static Dictionary<string, byte[]> DocMau(List<string> thuTu)
        {
            string mau = TimDuLieu.FileDuLieu(MAU);
            if (mau == null) throw new FileNotFoundException("Thiếu file mẫu " + MAU + " của plugin.");
            Dictionary<string, byte[]> f = new Dictionary<string, byte[]>();
            using (FileStream fs = new FileStream(mau, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (ZipArchive z = new ZipArchive(fs, ZipArchiveMode.Read))
                foreach (ZipArchiveEntry e in z.Entries)
                    using (Stream s = e.Open())
                    using (MemoryStream ms = new MemoryStream()) { s.CopyTo(ms); f[e.FullName] = ms.ToArray(); thuTu.Add(e.FullName); }
            return f;
        }

        static string Trang1(string s, KqHk kq, string he, out int cuoi)
        {
            StringBuilder b = new StringBuilder(s.Substring(0, s.IndexOf("<sheetData>", StringComparison.Ordinal) + 11));
            for (int r = 1; r <= 28; r++) b.Append(HangMau(s, r));
            b.Append(DoiHang(s, 29, 29, "B", O("B29", 85, "Hệ thống HÚT KHÓI " + he, null)));
            List<DongCotAp> ds = kq.Dong;
            int dau = ds.FindIndex(delegate(DongCotAp x) { return x.Loai == LoaiDong.Ong; }), truoc = -1;
            double qMax = 0;
            for (int i = 0; i < ds.Count; i++)
            {
                DongCotAp d = ds[i];
                int r = R0 + i;
                object[] v = new object[22]; string[] ct = new string[22];
                Action<char, object, string> D = delegate(char c, object x, string cthuc) { v[c - 'A'] = x; ct[c - 'A'] = cthuc == null ? null : cthuc.Replace("#", r.ToString(CultureInfo.InvariantCulture)); };
                int[] st = (int[])(d.Loai == LoaiDong.Ong ? ST_ONG : d.Loai == LoaiDong.PhuKien ? ST_PK : ST_TB).Clone();
                D('A', i + 1, null); D('B', d.Ten, null); D('F', d.SoLuong, null); D('V', d.GhiChu, null);
                if (d.Loai == LoaiDong.Mieng || d.Loai == LoaiDong.Van)
                {
                    if (d.Rong > 0) { D('C', d.Rong, null); D('D', d.Cao, null); }
                    D('T', d.T, null); D('U', d.U, "T#*F#");
                    if (d.Tam) st['T' - 'A'] = VANG_T;
                }
                else
                {
                    if (d.Loai == LoaiDong.Ong)
                    {
                        D('C', d.Rong, null); D('D', d.Cao, null); D('E', d.L, null);
                        D('G', d.Q, i == dau ? null : CtLuuLuong(d.Q, ds[truoc].Q, ds[dau].Q, R0 + truoc, R0 + dau));
                        truoc = i;
                        D('J', d.P, "(C#+D#)*2"); D('L', d.Dh, "4*I#/J#"); D('M', d.Re, "66.4*L#*K#"); D('N', d.Nham, null);
                        D('O', d.F1, "0.11*(N#/L#+68/M#)^0.25"); D('P', d.F, "IF(O#>=0.018,O#,0.85*O#+0.0028)");
                        D('S', d.PaM, d.L * d.SoLuong > 0 ? "U#/(E#*F#)" : null);        // L = 0: ghi số, tránh chia 0
                        D('U', d.U, "1000*P#*E#*1.204*K#^2/(L#*2)*F#");
                        if (d.Tam) st['E' - 'A'] = VANG_E;
                    }
                    else
                    {
                        int p = R0 + d.Theo;
                        D('C', d.Rong, "C" + p); D('D', d.Cao, "D" + p); D('G', d.Q, "G" + p); D('R', d.Co, null);
                        D('T', d.T, "IF(AND(F#>0,R#=\"\"),NA(),R#*Q#)"); D('U', d.U, "T#*F#");
                        if (d.Tam) st['R' - 'A'] = VANG_R;
                    }
                    D('H', d.Q / 3.6, "G#/3.6"); D('I', d.A, "C#*D#"); D('K', d.V, "H#*3.6/(I#*10^(-6))/3600"); D('Q', d.Pv, "1.204*K#^2/2");
                    qMax = Math.Max(qMax, d.Q);
                }
                int dong = Math.Max(DongChu(d.Ten, 30), DongChu(d.GhiChu, 18));          // cột B khoảng 30 chữ, cột V khoảng 18 chữ một dòng
                b.Append("<row r=\"" + r + "\" spans=\"1:22\" s=\"2\" customFormat=\"1\" ht=\"" + So(Math.Max(33.95, 15 * dong)) + "\" customHeight=\"1\">");
                for (int c = 0; c < 22; c++) b.Append(O((char)('A' + c) + r.ToString(CultureInfo.InvariantCulture), st[c], v[c], ct[c]));
                b.Append("</row>");
            }
            int a = R0 + ds.Count, t = a + 1, q = a + 2;
            cuoi = a + 3;
            b.Append(DoiHang(s, 46, a, "A", O("A" + a, 37, ds.Count + 1, null), "Q", O("Q" + a, 41, null, null), "U", O("U" + a, 40, kq.AnToan, "SUM(U30:OFFSET(U" + a + ",-1,0))*" + So(Hk.AN_TOAN))));
            b.Append(DoiHang(s, 47, t, "U", O("U" + t, 99, kq.Tong, "SUM(U30:U" + a + ")")));
            b.Append(DoiHang(s, 48, q, "A", O("A" + q, 110, "Lưu lượng hút " + SoVn.Viet(kq.QQuat, 0) + " m3/h", "\"Lưu lượng hút \"&FIXED(MAX(G30:G" + (a - 1) + ")" + TiLe(kq, qMax) + ",0)&\" m3/h\"")));
            b.Append(DoiHang(s, 49, cuoi, "U", O("U" + cuoi, 43, kq.HChon, null),
                "V", O("V" + cuoi, 101, kq.HChon >= kq.Tong ? "pa" : "pa - KHÔNG ĐỦ", "IF(N(U" + cuoi + ")>=U" + t + ",\"pa\",\"pa - KHÔNG ĐỦ\")")));
            b.Append(s.Substring(s.IndexOf("</sheetData>", StringComparison.Ordinal)).Replace("\"A47:B47\"", "\"A" + t + ":B" + t + "\"").Replace("\"A48:V48\"", "\"A" + q + ":V" + q + "\""));
            return b.ToString().Replace("ref=\"A1:V49\"", "ref=\"A1:V" + cuoi + "\"");
        }

        /// Lưu lượng đoạn sau viết theo đoạn đầu: đổi ô G đầu là cả tuyến đổi đúng tỉ lệ.
        static string CtLuuLuong(double q, double qTruoc, double qDau, int rTruoc, int rDau)
        {
            if (Math.Abs(q - qTruoc) <= 1e-9 * qDau) return "G" + rTruoc;
            for (int n = 1; n <= 60; n++)
            {
                double k = q / qDau * n;
                if (Math.Abs(k - Math.Round(k)) <= 1e-9) return "G$" + rDau + "*" + So(Math.Round(k)) + "/" + n;
            }
            return "G$" + rDau + "*" + So(q / qDau);
        }

        /// "Lớn nhất": cột G là Q của vùng bất lợi, có thể nhỏ hơn Q quạt. "" = bằng nhau.
        static string TiLe(KqHk kq, double q) { return Math.Abs(kq.QQuat - q) <= 1e-6 * q ? "" : "*" + So(kq.QQuat / q); }

        static string Trang2(string s, KqHk kq, string he, int cuoi, int r, out int het)
        {
            StringBuilder b = new StringBuilder("<sheetData><row r=\"1\" ht=\"18.75\" customHeight=\"1\">" + O("A1", 147, he + ": SƠ ĐỒ TÍNH VÀ GHI CHÚ", null) + "</row>");
            int c = cuoi, t = cuoi - 2, xa = R0 + kq.Dong.FindIndex(delegate(DongCotAp x) { return x.Loai == LoaiDong.Ong; });
            double eta = Hk.So(kq.Ts, "HK_ETA");
            bool nhieu = kq.Vung.Count > 1 && Hk.Chon(kq.Ts, "HK_GOP") == 1;    // "Lớn nhất": ống xả dài thêm thì vùng khác có thể hết cột áp trước, công thức của bảng chỉ biết một vùng
            Action<string, double, string> Tom = delegate(string ten, double v, string ct)
            {
                b.Append("<row r=\"" + r + "\">" + O("B" + r, 148, ten, null) + O("C" + r, 149, v, ct) + "</row>"); r++;
            };
            Tom("Tổng tổn thất, đã cộng an toàn (Pa)", kq.Tong, TRANG1 + "U" + t);
            Tom(Hk.Chu(kq.Ts, "HK_H").Length > 0 ? "Cột áp quạt chọn (Pa)" : "Cột áp quạt gợi ý, chưa chọn quạt (Pa)", kq.HChon, TRANG1 + "U" + c);
            Tom("Ống xả dài nhất mà quạt còn đủ cột áp (m)" + (nhieu ? ", tính trong plugin" : ""), kq.XaIn(),
                nhieu ? null : string.Format(CultureInfo.InvariantCulture, "ROUNDDOWN(MAX(0,{0}E{1}+({0}U{2}-{0}U{3})/({0}S{1}*{4})),1)", TRANG1, xa, c, t, So(1 + Hk.AN_TOAN)));
            Tom("Công suất động cơ tham khảo, hiệu suất " + SoVn.VietGon(eta, 2) + " (W)", kq.Kw * 1000, TRANG1 + "G" + xa + TiLe(kq, kq.Dong[xa - R0].Q) + "*" + TRANG1 + "U" + c + "/(3600*" + So(eta) + ")");
            r++;
            foreach (KeyValuePair<string, List<string>> m in GhiChu(kq))
            {
                b.Append("<row r=\"" + r + "\">" + O("A" + r, 8, m.Key, null) + "</row>"); r++;
                foreach (string cau in m.Value)
                {
                    b.Append("<row r=\"" + r + "\" ht=\"" + 15 * DongChu(cau, 120) + "\" customHeight=\"1\">" + O("A" + r, 150, "-", null) + O("B" + r, 151, cau, null) + "</row>"); r++;
                }
            }
            het = r - 1;
            return s.Replace("<sheetData/>", b + "</sheetData>").Replace("ref=\"A1:C43\"", "ref=\"A1:C" + het + "\"");
        }

        static List<KeyValuePair<string, List<string>>> GhiChu(KqHk kq)
        {
            List<string> ve = new List<string>(), tam = new List<string>(), he = new List<string>(), q = new List<string>();
            ve.Add("Chiều dài đoạn ống, vị trí miệng hút, góc rẽ đo trên bản vẽ. Số nút đánh từ miệng hút bất lợi nhất về quạt.");
            ve.Add(Hk.THAM_KHAO);
            foreach (DongCotAp d in kq.Dong)
            {
                if (d.Tam) tam.Add(d.Ten + ": " + d.GhiChu);
                if (d.Loai == LoaiDong.PhuKien) he.Add(d.Ten + ": Co = " + SoVn.Viet(d.Co, 2) + ", " + d.GhiChu);
            }
            tam.Add(tam.Count == 0 ? "Không còn số tạm tính." : "Có số thật thì sửa thẳng ô vàng ở bảng, tổng và cột áp tự tính lại.");
            he.Add("Đổi cỡ ống thì Co không tự đổi: tính lại trong plugin rồi xuất lại.");
            foreach (VungHk v in kq.Vung) q.Add(v.Ten() + ": " + SoVn.Viet(v.A, 2) + " m², " + Hk.Chu(v.Ts, "HK_VLOAI") + ", Q = " + SoVn.Viet(v.Q, 0) + " m³/h");
            q.Add(TrinhBayHk.CauLuuLuong(kq));
            string kichBan = TrinhBayHk.CauKichBan(kq);
            if (kichBan.Length > 0) q.Add(kichBan);
            q.Add("Cột áp tính theo khí tiêu chuẩn " + SoVn.Viet(Hk.RO_KHI, 3) + " kg/m³ như bảng mẫu; lưu lượng là thể tích khói.");
            List<KeyValuePair<string, List<string>>> d2 = new List<KeyValuePair<string, List<string>>>();
            d2.Add(new KeyValuePair<string, List<string>>("1. Lấy theo bản vẽ", ve));
            d2.Add(new KeyValuePair<string, List<string>>("2. Số tạm tính (ô tô vàng ở bảng)", tam));
            d2.Add(new KeyValuePair<string, List<string>>("3. Nguồn hệ số tổn thất", he));
            d2.Add(new KeyValuePair<string, List<string>>("4. Lưu lượng", q));
            if (kq.LuuY.Count > 0) d2.Add(new KeyValuePair<string, List<string>>("5. Lưu ý của máy, phải soát lại", kq.LuuY));
            return d2;
        }

        static string HangMau(string s, int r) { return Regex.Match(s, "<row r=\"" + r + "\".*?</row>", RegexOptions.Singleline).Value; }

        /// Chép dòng r của mẫu sang dòng moi, thay các ô (tên cột, ô mới) đi từng cặp.
        static string DoiHang(string s, int r, int moi, params string[] o)
        {
            string x = Regex.Replace(HangMau(s, r), "(<(?:row|c) r=\"[A-Z]*)" + r + "\"", "${1}" + moi + "\"");
            for (int i = 0; i < o.Length; i += 2)
            {
                string oMoi = o[i + 1];
                x = Regex.Replace(x, "<c r=\"" + o[i] + moi + "\"[^>]*?(?:/>|(?<!/)>.*?</c>)", delegate(Match m) { return oMoi; }, RegexOptions.Singleline);
            }
            return x;
        }

        /// Một ô: v là số hoặc chữ, null = ô trống có viền; f = công thức, v khi đó là kết quả đã tính sẵn.
        static string O(string o, int s, object v, string f)
        {
            string c = "<c r=\"" + o + "\" s=\"" + s + "\"", chu = v as string, ct = f == null ? "" : "<f>" + M(f) + "</f>";
            if (v == null) return c + "/>";
            if (chu == null) return c + ">" + ct + "<v>" + So(Convert.ToDouble(v, CultureInfo.InvariantCulture)) + "</v></c>";
            return f == null ? c + " t=\"inlineStr\"><is><t xml:space=\"preserve\">" + M(chu) + "</t></is></c>" : c + " t=\"str\">" + ct + "<v>" + M(chu) + "</v></c>";
        }

        static string So(double x)
        {
            if (double.IsNaN(x) || double.IsInfinity(x)) throw new InvalidOperationException("Bảng cột áp còn ô chưa có số, chưa xuất Excel được.");
            return x.ToString("R", CultureInfo.InvariantCulture);
        }
        static int DongChu(string s, int motDong) { return Math.Max(1, (s.Length + motDong - 1) / motDong); }
        static string M(string s) { return Regex.Replace(s, "[\x00-\x08\x0B\x0C\x0E-\x1F\uFFFE\uFFFF]", "").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;"); }
        static string Chu(byte[] b) { return Encoding.UTF8.GetString(b); }
        static byte[] Utf(string s) { return Encoding.UTF8.GetBytes(s); }
        static int So32(byte[] b, int i) { return b[i] << 24 | b[i + 1] << 16 | b[i + 2] << 8 | b[i + 3]; }
    }
}
