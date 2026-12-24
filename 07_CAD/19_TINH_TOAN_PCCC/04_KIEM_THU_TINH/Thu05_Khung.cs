// Ca thử khung tính toán (KE_HOACH_THUY_LUC.md mục 7.1). Số mong đợi tính tay / lấy từ docSoVN, không lấy từ chính mã đang thử.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan
{
    public static class Thu05_Khung
    {
        public static void Chay(ThuKiem k)
        {
            SoNhap(k); OChat(k); SoCote(k); VietSo(k); Md(k); KetLuan(k); Mien(k); Html(k); Loc(k); HoSo(k); Tim(k); Chieu(k); ChonGan(k); Png(k);
        }

        static void SoNhap(ThuKiem k)
        {
            string[] vao = { "1.200", "3,5", "1.234,5", "12,375", "0.5", "-2,5", "1 200", "5,6gpm", "350.000đ", "1.200.000", "0.500" };
            double[] mong = { 1200, 3.5, 1234.5, 12.375, 0.5, -2.5, 1200, 5.6, 350000, 1200000, 0.5 };
            for (int i = 0; i < vao.Length; i++) k.So("K-SO1 DocSoNhap(\"" + vao[i] + "\")", SoVn.DocSoNhap(vao[i]), mong[i], 1e-12);
            k.Dung("K-SO1 DocSoNhap(\"abc\") = NaN", double.IsNaN(SoVn.DocSoNhap("abc")));
            k.Dung("K-SO1 DocSoNhap(\"\") = NaN", double.IsNaN(SoVn.DocSoNhap("")));
            k.Dung("K-SO1 DocSoNhap(null) = NaN", double.IsNaN(SoVn.DocSoNhap(null)));
        }

        /// Ô nhập (SoVn.DocO): cả ô là MỘT số kiểu VN, kèm hoặc không kèm đúng đơn vị của ô. Trước 23/12 ô lấy số đầu tiên: "12V 7Ah" thành 12 Ah, "500 mA" thành 500 A.
        static void OChat(ThuKiem k)
        {
            string[][] dung = {
                new string[] { "3,5", "", "3.5" }, new string[] { ",5", "A", "0.5" }, new string[] { ".5", "A", "0.5" }, new string[] { "0.500", "", "0.5" }, new string[] { "12,375", "", "12.375" },
                new string[] { "1.200", "", "1200" }, new string[] { "1 200,5", "", "1200.5" }, new string[] { "1.234.567,5", "", "1234567.5" }, new string[] { "1,200.5", "", "1200.5" },
                new string[] { "-5", "", "-5" }, new string[] { "\u22125", "", "-5" }, new string[] { "+3,5", "m", "3.5" }, new string[] { "35.", "", "35" }, new string[] { "  3,2  ", "m", "3.2" },
                new string[] { "0,5 A", "A", "0.5" }, new string[] { "0,5a", "A", "0.5" }, new string[] { "7 Ah", "Ah", "7" }, new string[] { "59 cái", "cái", "59" },
                new string[] { "0,12 l/s.m2", "l/(s·m²)", "0.12" }, new string[] { "0,12 L/(s.m²)", "l/(s·m²)", "0.12" },
                new string[] { "35 \u00B5A", "\u00B5A", "35" }, new string[] { "35 \u03BCA", "\u00B5A", "35" }, new string[] { "35uA", "\u00B5A", "35" },
                new string[] { "DN65", "mm", "65" }, new string[] { "dn 65", "mm", "65" }, new string[] { "65mm", "mm", "65" } };
            string loi;
            foreach (string[] d in dung)
            {
                double x = SoVn.DocO(d[0], d[1], out loi);
                k.Dung("K-O \"" + d[0] + "\" ở ô " + d[1] + " = " + d[2], loi == "" && x == double.Parse(d[2], System.Globalization.CultureInfo.InvariantCulture), x + " " + loi);
            }
            string[][] sai = {
                new string[] { "12V 7Ah", "Ah" }, new string[] { "7200 mAh", "Ah" }, new string[] { "500 mA", "A" }, new string[] { "0,15 A", "mA" }, new string[] { "24VDC 2A", "A" }, new string[] { "30 phút", "h" },
                new string[] { "0:30", "h" }, new string[] { "5x20", "cái" }, new string[] { "24 + 12", "cái" }, new string[] { "24/25", "cái" }, new string[] { "1e3", "cái" }, new string[] { "59\t24", "cái" }, new string[] { "35 40", "\u00B5A" },
                new string[] { "1.2.3", "" }, new string[] { "1,5,3", "" }, new string[] { "--5", "" }, new string[] { "3-5", "" }, new string[] { "abc", "" }, new string[] { "DN65", "m" }, new string[] { "3,2 cm", "m" } };
            foreach (string[] d in sai)
            {
                double x = SoVn.DocO(d[0], d[1], out loi);
                k.Dung("K-O \"" + d[0] + "\" ở ô " + d[1] + ": từ chối", double.IsNaN(x) && loi.Contains("\"" + d[0] + "\" không đọc được") && (d[1] == "" || loi.EndsWith("theo " + d[1])), x + " " + loi);
            }
            k.Dung("K-O ô trống: NaN, không lỗi", double.IsNaN(SoVn.DocO("  ", "A", out loi)) && loi == "" && double.IsNaN(SoVn.DocO(null, null, out loi)) && loi == "");
            ThamSo t = new ThamSo(); t.Ten = "Dòng nạp"; t.DonVi = "A"; t.Min = 0; t.Max = 100; t.GiaTri = "500 mA";
            k.Dung("K-O tham số \"500 mA\" ở ô A: không ra số, nêu lý do", double.IsNaN(t.So()) && t.NgoaiMien() == "Dòng nạp: \"500 mA\" không đọc được, ô này chỉ nhận một số theo A", t.So() + " " + t.NgoaiMien());
            ThamSo c = new ThamSo(); c.GiaTri = "3 họng 2,5 l/s"; c.LuaChon = new string[] { c.GiaTri };
            k.So("K-O hộp chọn vẫn lấy số đầu", c.So(), 3, 0);
        }

        static void SoCote(ThuKiem k)
        {
            string[] vao = { "+3.500", "-1,20", "±0.000", "%%p0.000", "BOP:+3.50", "EL 12.40", "1.200" };
            double[] mong = { 3.5, -1.2, 0, 0, 3.5, 12.4, 1.2 };
            for (int i = 0; i < vao.Length; i++) k.So("K-SO2 DocSoCote(\"" + vao[i] + "\")", SoVn.DocSoCote(vao[i]), mong[i], 1e-12);
            k.Dung("K-SO2 DocSoCote(\"BOP\") = NaN", double.IsNaN(SoVn.DocSoCote("BOP")));
        }

        static void VietSo(ThuKiem k)
        {
            k.Chu("K-SO3 Viet(1234.567, 2)", SoVn.Viet(1234.567, 2), "1.234,57");
            k.Chu("K-SO3 Viet(0.5, 3)", SoVn.Viet(0.5, 3), "0,500");
            k.Chu("K-SO3 Viet(-1234567.891, 1)", SoVn.Viet(-1234567.891, 1), "-1.234.567,9");
            k.Chu("K-SO3 VietGon(3.5, 3)", SoVn.VietGon(3.5, 3), "3,5");
            k.Chu("K-SO3 VietGon(2, 3)", SoVn.VietGon(2, 3), "2");
            k.Chu("K-SO3 VietGon(1200, 2)", SoVn.VietGon(1200, 2), "1.200");
            k.Chu("K-SO3 Viet(NaN, 2)", SoVn.Viet(double.NaN, 2), "—");
            k.Chu("K-SO3 Viet(-0.0001, 2)", SoVn.Viet(-0.0001, 2), "0,00");
            k.Chu("K-SO3 Inv(1234.5, 1)", SoVn.Inv(1234.5, 1), "1234.5");
            k.Chu("K-SO3 Inv(NaN, 1)", SoVn.Inv(double.NaN, 1), "null");
            k.Chu("K-SO3 Slug(TL_NHOM)", ChuVn.Slug("TL_NHOM"), "tl-nhom");
            k.Chu("K-SO3 Slug(Tiêu đề 9.)", ChuVn.Slug("Tiêu đề 9."), "tieu-de-9");
            k.Chu("K-SO3 BoDau(Ống Đứng)", ChuVn.BoDau("Ống Đứng"), "Ong Dung");
            ThamSo t = new ThamSo(); t.Ma = "TL_NHOM";
            k.Chu("K-SO3 ThamSo.Neo", t.Neo(), "r-tl-nhom");
        }

        static void Md(ThuKiem k)
        {
            string md = "# Tiêu đề\n\n| Mã | Tên |\n|---|---|\n| `TL_NHOM` | Nhóm a\\|b |\n\nChữ a < b **đậm** `mã` *nghiêng* [liên kết](http://x)\n\n- mục 1\n- mục 2\n\n1. một\n\n```\nx<y\n## 9 không phải mục\n```\n";
            string h = MdHtml.Doi(md, "Thử");
            k.Chua("K-MD id tiêu đề", h, "<h1 id=\"tieu-de\">Tiêu đề</h1>");
            k.Chua("K-MD id hàng bảng", h, "<tr id=\"r-tl-nhom\">");
            k.Chua("K-MD ô mã trong bảng", h, "<td><code>TL_NHOM</code></td>"); k.Chua("K-MD \\| trong ô", h, "<td>Nhóm a|b</td>");
            k.Chua("K-MD đầu bảng", h, "<th>Mã</th>");
            k.Chua("K-MD mã hoá <", h, "a &lt; b");
            k.Chua("K-MD đậm", h, "<b>đậm</b>");
            k.Chua("K-MD nghiêng", h, "<i>nghiêng</i>");
            k.Chua("K-MD mã", h, "<code>mã</code>");
            k.Chua("K-MD liên kết giữ chữ", h, " liên kết</p>");
            k.Chua("K-MD danh sách", h, "<ul>\n<li>mục 1</li>\n<li>mục 2</li>\n</ul>");
            k.Chua("K-MD danh sách số", h, "<ol>\n<li>một</li>\n</ol>");
            k.Chua("K-MD khối mã", h, "<pre><code>x&lt;y\n");
            k.Chua("K-MD charset", h, "<meta charset=\"utf-8\">");
            k.Chua("K-MD IE=edge", h, "IE=edge");
            k.Dung("K-MD không còn < thô", h.IndexOf("x<y", StringComparison.Ordinal) < 0 && h.IndexOf("a < b", StringComparison.Ordinal) < 0);

            string tt = "# 10 — Thủy lực\n## 1. Dùng khi nào\nA\n## 8. Giới hạn\nB\n## 9. Căn cứ\n- [C1] x\n### 9.1 con\n```\n## 2 trong khối mã\n```\nC\n## 10. Đối chiếu\nD\n## 90 khác\n";
            k.Chu("K-MD LayMuc 9", MdHtml.LayMuc(tt, 9), "## 9. Căn cứ\n- [C1] x\n### 9.1 con\n```\n## 2 trong khối mã\n```\nC");
            k.Chu("K-MD LayMuc 10", MdHtml.LayMuc(tt, 10), "## 10. Đối chiếu\nD");
            k.Chu("K-MD LayMuc 1 (không nhầm ## 10)", MdHtml.LayMuc(tt, 1), "## 1. Dùng khi nào\nA");
            k.Dung("K-MD LayMuc 7 = null", MdHtml.LayMuc(tt, 7) == null);
            k.Dung("K-MD LayMuc 9 không nhầm ## 90", MdHtml.LayMuc("## 90 x\ny", 9) == null);
            k.Dung("K-MD LayMuc(null) = null", MdHtml.LayMuc(null, 9) == null);
            k.Chu("K-MD LayMuc \"## 9 \"", MdHtml.LayMuc("## 9 Căn cứ\nz", 9), "## 9 Căn cứ\nz");
        }

        static void KetLuan(ThuKiem k)
        {
            SoTinh s = new SoTinh();
            s.ThemKiem("a", "", "", true, false, "");
            k.Dung("K-SO chỉ Dat ⇒ Dat", s.KetLuan() == MucDat.Dat);
            s.ThemKiem("b", "", "", false, true, "");
            k.Dung("K-SO thêm CanhBao ⇒ CanhBao", s.KetLuan() == MucDat.CanhBao && s.Kiem[1].Muc == MucDat.CanhBao);
            s.ThemKiem("c", "", "", false, false, "");
            k.Dung("K-SO thêm KhongDat ⇒ KhongDat", s.KetLuan() == MucDat.KhongDat && s.Kiem[2].Muc == MucDat.KhongDat);
            BuocTinh b = s.ThemBuoc("N", "T", "q = K·√P", "K", "4,2·√0,1", "1,328", "l/s", "TCVN");
            k.Dung("K-SO ThemBuoc ghi đủ", s.Buoc.Count == 1 && b.ThaySo == "4,2·√0,1" && b.Muc == MucDat.ThongTin);
            k.Dung("K-SO sổ rỗng ⇒ Dat", new SoTinh().KetLuan() == MucDat.Dat);
        }

        static void Mien(ThuKiem k)
        {
            ThamSo t = new ThamSo(); t.Ma = "TL_Z"; t.Ten = "Cao độ"; t.Min = -50; t.Max = 300; t.GiaTri = "3.200";
            string nm = t.NgoaiMien();
            k.Chua("K-MIEN \"3.200\" gợi ý 3,2", nm, "có phải 3,2?");
            k.Chua("K-MIEN nêu miền", nm, "[-50; 300]");
            t.GiaTri = "3,2"; k.Chu("K-MIEN \"3,2\" trong miền", t.NgoaiMien(), "");
            t.GiaTri = ""; k.Chu("K-MIEN ô trống", t.NgoaiMien(), "");
            t.GiaTri = "abc"; k.Dung("K-MIEN chữ không phải số", t.NgoaiMien().Length > 0);
            t.GiaTri = "-60"; k.Dung("K-MIEN -60 ngoài, không gợi ý", t.NgoaiMien().Length > 0 && t.NgoaiMien().IndexOf("có phải", StringComparison.Ordinal) < 0);
            ThamSo u = new ThamSo(); u.GiaTri = "3.200";
            k.Chu("K-MIEN Min NaN ⇒ \"\"", u.NgoaiMien(), "");
            ThamSo c = new ThamSo(); c.GiaTri = "9999"; c.Min = 0; c.Max = 1; c.LuaChon = new string[] { "9999" };
            k.Chu("K-MIEN hộp chọn ⇒ \"\"", c.NgoaiMien(), "");
        }

        static SoTinh SoMau()
        {
            SoTinh s = new SoTinh();
            s.TieuDe = "Thuyết minh thử <khung>"; s.HangMuc = "10 Thủy lực"; s.BanVe = "a.dwg"; s.CheDo = "Theo bản vẽ";
            ThamSo a = new ThamSo(); a.Ma = "TL_NHOM"; a.Nhom = "Chung"; a.Ten = "Nhóm cơ sở"; a.GiaTri = "3"; a.Nguon = NguonSo.Nhap;
            ThamSo b = new ThamSo(); b.Ma = "TL_Q1"; b.Nhom = "Chung"; b.Ten = "Lưu lượng đầu phun"; b.GiaTri = "2,88"; b.DonVi = "l/s"; b.Nguon = NguonSo.MacDinh;
            s.DsThamSo.Add(a); s.DsThamSo.Add(b);
            s.ThemBuoc("Đầu chủ đạo", "Lưu lượng", "q = K·√P", "q l/s; K; P MPa", "4,2·√0,1", "1,328", "l/s", "TCVN 7336:2021 B.2.2");
            BangKq bk = new BangKq(); bk.Ten = "NÚT"; bk.Cot = new string[] { "Nút", "P" }; bk.Them(MucDat.Dat, "1", "0,1");
            s.Bang.Add(bk);
            s.ThemKiem("Vận tốc", "v ≤ 10 m/s", "12 m/s", false, false, "B.1.9");
            s.GhiChu.Add("ghi chú thử");
            s.AnhPng = VeGdi.Png(MoHinhMau(), PhepChieu.TrucDoXien(45, 0.5), 200, 150);
            return s;
        }

        static void Html(ThuKiem k)
        {
            SoTinh s = SoMau();
            string h = ThuyetMinhHtml.Tao(s, "## 9. Căn cứ\n- [C1] nguyên văn");
            k.Chua("K-HTML tiêu đề (mã hoá)", h, "Thuyết minh thử &lt;khung&gt;");
            foreach (ThamSo t in s.DsThamSo) k.Chua("K-HTML có tham số " + t.Ma, h, t.Ten);
            k.Chua("K-HTML ảnh base64", h, "data:image/png;base64,");
            k.Chua("K-HTML @page", h, "@page");
            k.Chua("K-HTML kết luận", h, "<p class=\"ket-luan khong-dat\">KHÔNG ĐẠT</p>");
            k.Chua("K-HTML bước có thay số", h, "<td>4,2·√0,1</td>");
            k.Chua("K-HTML nguồn Mặc định", h, "<td>Mặc định</td>");
            k.Chua("K-HTML phụ lục căn cứ", h, "[C1] nguyên văn");
            k.Dung("K-HTML không phụ lục khi null", ThuyetMinhHtml.Tao(s, null).IndexOf("phu-luc-can-cu", StringComparison.Ordinal) < 0);
            k.Dung("K-HTML LuuYDau rỗng ⇒ không có khối lưu ý", h.IndexOf("id=\"luu-y\"", StringComparison.Ordinal) < 0);
            s.LuuYDau = "Tính nhanh <khác> bản vẽ\ndòng 2";
            string hl = ThuyetMinhHtml.Tao(s, null);
            int iCd = hl.IndexOf("Chế độ: Theo bản vẽ", StringComparison.Ordinal), iLy = hl.IndexOf("id=\"luu-y\"", StringComparison.Ordinal),
                iSl = hl.IndexOf("1. Số liệu vào", StringComparison.Ordinal);
            k.Dung("K-HTML LuuYDau in sau dòng Chế độ, trước 1. Số liệu vào", iCd >= 0 && iLy > iCd && iLy < iSl, iCd + " / " + iLy + " / " + iSl);
            k.Chua("K-HTML LuuYDau mã hoá + xuống dòng", hl, "Tính nhanh &lt;khác&gt; bản vẽ<br>dòng 2");
            k.Dung("K-HTML LuuYDau không lặp ở Ghi chú cuối", hl.IndexOf("Tính nhanh &lt;khác&gt;", iSl, StringComparison.Ordinal) < 0);
            s.LuuYDau = "";

            string td = Path.Combine(Path.GetTempPath(), "tt_thu05_" + Guid.NewGuid().ToString("N").Substring(0, 8));
            string f = ThuyetMinhHtml.Ghi(s, null, td, "THU");
            k.Dung("K-HTML Ghi vào thư mục cho trước", Path.GetDirectoryName(f) == td && File.Exists(f), f);
            k.Dung("K-HTML tên THU_yyyyMMdd_HHmm.html", Regex.IsMatch(Path.GetFileName(f), @"^THU_\d{8}_\d{4}\.html$"), Path.GetFileName(f));
            byte[] b = File.ReadAllBytes(f);
            k.Dung("K-HTML UTF-8 có BOM", b.Length > 3 && b[0] == 0xEF && b[1] == 0xBB && b[2] == 0xBF);
            string fb = ThuyetMinhHtml.Ghi(s, null, td, "THU");
            k.Dung("K-HTML hai lần cùng phút không ghi đè (_2)", fb != f && File.Exists(f) && File.Exists(fb)
                && (Path.GetFileName(fb) == Path.GetFileNameWithoutExtension(f) + "_2.html" || Regex.IsMatch(Path.GetFileName(fb), @"^THU_\d{8}_\d{4}\.html$")), fb);
            try { Directory.Delete(td, true); } catch (Exception) { }
            string f2 = ThuyetMinhHtml.Ghi(s, null, null, "THU");
            string tam = Path.Combine(Path.GetTempPath(), "TKPCCC_TinhToan");
            k.Dung("K-HTML Ghi(null) ⇒ %TEMP%\\TKPCCC_TinhToan", string.Equals(Path.GetDirectoryName(f2), tam.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase) && File.Exists(f2), f2);
            try { File.Delete(f2); } catch (Exception) { }
        }

        // chữ nội bộ, mã máy không vào bản nộp; số liệu và điều khoản giữ nguyên
        static void Loc(ThuKiem k)
        {
            string[][] ca = {
                new string[] { "TCVN 7336:2021 B.3.8; [KBT:15, 25]; QCVN 10:2025/BCA H.2.3", "TCVN 7336:2021 B.3.8; QCVN 10:2025/BCA H.2.3" },
                new string[] { "[KBT:13]", "" }, new string[] { "— MPa", "— MPa" }, new string[] { "—", "—" },
                new string[] { "quy tắc người dùng 05/11 (C07) — CHƯA CÓ NGUYÊN VĂN TCVN", "quy ước tính (tập huấn C07)" },
                new string[] { "catalogue / tập huấn C07 — CHƯA CÓ NGUYÊN VĂN", "catalogue / tập huấn C07" },
                new string[] { "½ Q: quy ước người dùng chốt 18/12 [KBT:22]; ngưỡng: quy ước plugin", "½ Q: quy ước tính; ngưỡng: quy ước tính" },
                new string[] { "trục đo đều 30°/30° (quy ước chọn được, CHƯA CÓ NGUYÊN VĂN về kiểu hình chiếu); tên nút trùng bảng.", "trục đo đều 30°/30° (quy ước chọn được); tên nút trùng bảng." },
                new string[] { "QCVN 10:2025 Bảng H.7 (01_TRI_THUC/08_CHUA_CHAY_NUOC/qcvn10-2025-phu-luc-h.md:192)", "QCVN 10:2025 Bảng H.7" },
                new string[] { "(a) đầu xa nhất (handle 2423BC): PB = 0,3192 MPa", "(a) đầu xa nhất: PB = 0,3192 MPa" },
                new string[] { "i, Q × 1,2 (phần lẻ 2 m làm tròn LÊN, chờ người dùng chốt)", "i, Q × 1,2 (phần lẻ 2 m làm tròn LÊN)" },
                new string[] { "Chưa nhập cao độ trục bơm (TL_Z_BOM, TL_Z_NUOC): tạm z_B = 0 m", "Chưa nhập cao độ trục bơm: tạm z_B = 0 m" },
                new string[] { "14 đầu lấy K đoán từ chữ (nhãn sát đầu, tên block): kiểm catalogue rồi nhập K ở thẻ Đầu phun (K)", "14 đầu lấy K đoán từ chữ (nhãn sát đầu, tên block)" },
                new string[] { "chưa có cao độ tim ống — tạm lấy 0 m (nhập ở thẻ Tầng).", "chưa có cao độ tim ống — tạm lấy 0 m." },
                new string[] { "1 MPa = 100 m ở cả hai chế độ (người dùng chốt 18/12); lõi web dùng 101,972 ⇒ số mét lệch web ≈ 2 %.", "1 MPa = 100 m ở cả hai chế độ" },
                new string[] { "chỉ giải đủ 120 vùng trong 269 đầu (giới hạn 120 vùng, 3 giây) — nghi vùng khác bất lợi hơn thì khoanh vùng tính bằng đa giác.", "chỉ giải đủ 120 vùng trong 269 đầu" },
                new string[] { "sai số 1.03E-015", "sai số ≈ 0" }, new string[] { "sai số 0.00E+000", "sai số ≈ 0" }, new string[] { "mục 4.8", "" }, new string[] { "TCVN 4513:1988 mục 6.19", "TCVN 4513:1988 mục 6.19" }, new string[] { "Đa giác tự bấm", "Đa giác tự bấm" } };
            foreach (string[] c in ca) k.Chu("K-LOC " + c[0], ThuyetMinhHtml.Loc(c[0]), c[1]);
        }

        static void HoSo(ThuKiem k)
        {
            SoTinh s = SoMau(); s.Bang[0].HoSo = true; s.CheDo = "Theo bản vẽ";
            foreach (string[] t in new string[][] { new string[] { "TL_DS_NUT", "Quét", "Dung sai gộp nút" }, new string[] { "TL_SD_GOC", "Sơ đồ", "Góc trục y" }, new string[] { "TL_HONG_CO", "Họng", "Có họng nước" }, new string[] { "TL_K", "Đầu phun", "K đầu phun" } })
            { ThamSo a = new ThamSo(); a.Ma = t[0]; a.Nhom = t[1]; a.Ten = t[2]; a.GiaTri = "Không"; s.DsThamSo.Add(a); }
            s.GhiChu.Add("K lấy theo TL_K"); s.GhiChu.Add("bấm Tính lại");
            string h = ThuyetMinhHtml.Tao(s, null);
            k.Dung("K-HS bỏ nhóm Quét, Sơ đồ, Họng khi không có họng", !h.Contains("Dung sai gộp nút") && !h.Contains("Góc trục y") && !h.Contains("Có họng nước"));
            k.Dung("K-HS không còn mã máy, thay bằng tên tham số", !Regex.IsMatch(h, @"\bTL_") && h.Contains("<li>K lấy theo K đầu phun</li>") && !h.Contains("<li></li>") && !h.Contains("Tính lại"));
            s.DsThamSo.Find(delegate(ThamSo x) { return x.Ma == "TL_HONG_CO"; }).GiaTri = "Có";
            k.Chua("K-HS có họng thì in nhóm Họng", ThuyetMinhHtml.Tao(s, null), "Có họng nước");

            BangKq be = new BangKq(); be.HoSo = true; be.Ten = "BỂ"; be.Cot = new string[] { "Nội dung", "Q (l/s)", "V = 3,6·Q·t (m³)", "Căn cứ" }; be.Them(MucDat.ThongTin, "Chọn bể nước chữa cháy", "", "140", "căn cứ bể"); s.Bang.Add(be);
            s.ThemKiem("Áp", "P ≥ 0,05", "0,04 < 0,05", false, true, ""); s.ThemKiem("Tham khảo", "", "", true, false, "").Muc = MucDat.ThongTin;
            s.Buoc[0].Nhom = "6. Bơm"; s.Buoc[0].CanCu = "TCVN 7336:2021 B.2.2, Bảng 1; CT3 Bảng 2";
            h = ThuyetMinhHtml.Tao(s, "## 9. Căn cứ\nVăn bản — `01_TRI_THUC/08_X/a.md`\n- `[C1]` TCVN 7336:2021 B.2.2 — \"có dẫn\" — `01_TRI_THUC/08_X/a.md:5`\n- `[C2]` TCVN 7336:2021 B.2.21 — \"số điều dài hơn\"\n- `[C3]` TCVN 7336:2021 Bảng 1 CHÚ THÍCH 4 — \"chú thích không dẫn\"\n- `[C4]` TCVN 7336:2021 Bảng 2 CHÚ THÍCH 3 — \"chú thích có dẫn\"\n- `[K1]` Quy tắc — \"nội bộ\"");
            k.Chua("K-HS kết luận nêu phép không đạt + trị số", h, "<li class=\"khong-dat\"><b>KHÔNG ĐẠT</b> — Vận tốc: 12 m/s (yêu cầu: v ≤ 10 m/s)</li>\n<li class=\"canh-bao\"><b>CẢNH BÁO</b> — Áp: 0,04 &lt; 0,05");
            k.Chua("K-HS không đếm phép Thông tin", h, "2 phép kiểm: 1 không đạt, 1 cảnh báo.");
            k.Chua("K-HS câu chốt bể kèm đơn vị, không kèm căn cứ", h, "<li>bể nước chữa cháy: 140 m³</li>");
            k.Dung("K-HS khung thông tin, ba ô ký, không có Chế độ", h.Contains("Chủ đầu tư: ") && h.Contains("Đơn vị thiết kế: ") && h.Contains("Người kiểm tra") && h.Contains("Chủ trì thiết kế") && !h.Contains("Chế độ:") && !h.Contains("TKPCCC"));
            k.Dung("K-HS sơ đồ nằm trang A3 ngang riêng", h.Contains("@page a3{size:A3 landscape") && h.Contains("<div class=\"a3\"><h2 id=\"so-do\">"));
            k.Dung("K-HS không có hình phóng to thì không có trang phóng to", !h.Contains("PHÓNG TO"));
            s.AnhPhong = s.AnhPng; k.Dung("K-HS hình phóng to: thêm một trang A3 ngay sau sơ đồ", ThuyetMinhHtml.Tao(s, "").Split(new string[] { "<div class=\"a3\">" }, StringSplitOptions.None).Length == 3); s.AnhPhong = null;
            k.Dung("K-HS nhóm bước đánh số một lần", h.Contains("<h3>6. Bơm</h3>"));
            k.Dung("K-HS căn cứ: chỉ điều được dẫn, không đường dẫn, không quy ước nội bộ", h.Contains("có dẫn") && h.Contains("chú thích có dẫn") && !h.Contains("số điều dài hơn") && !h.Contains("chú thích không dẫn") && !h.Contains("nội bộ") && !h.Contains("01_TRI") && !h.Contains("9. Căn cứ"));
        }

        static void Tim(ThuKiem k)
        {
            string g19 = Environment.GetEnvironmentVariable(TimDuLieu.BIEN_GOC);
            k.Dung("K-TIM env TKPCCC_TT_DIR đã đặt (thu_tinh_toan.ps1)", !string.IsNullOrEmpty(g19));
            if (string.IsNullOrEmpty(g19)) return;
            string exeDir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
            k.Chu("K-TIM ThuMucGoc(env, dll tạm) = 19/", TimDuLieu.ThuMucGoc(g19, exeDir), Path.GetFullPath(g19).TrimEnd('\\'));
            k.Dung("K-TIM exe ở %TEMP%", exeDir.StartsWith(Path.GetTempPath().TrimEnd('\\'), StringComparison.OrdinalIgnoreCase), exeDir);
            k.Dung("K-TIM ThuMucGoc(\"\", dll tạm) = null", TimDuLieu.ThuMucGoc("", exeDir) == null);
            k.Dung("K-TIM env sai ⇒ null", TimDuLieu.ThuMucGoc(Path.Combine(exeDir, "khong_co"), exeDir) == null);
            // <dll>\tinh_toan
            string dll = Path.Combine(Path.GetTempPath(), "tt_thu05_dll_" + Guid.NewGuid().ToString("N").Substring(0, 8));
            Directory.CreateDirectory(Path.Combine(dll, "tinh_toan", "03_DU_LIEU_TINH"));
            k.Chu("K-TIM <dll>\\tinh_toan", TimDuLieu.ThuMucGoc(null, dll), Path.Combine(dll, "tinh_toan"));
            // nguon_vat_tu.txt ⇒ <repo>\07_CAD\19_TINH_TOAN_PCCC (repo giả trong %TEMP%)
            string dll2 = Path.Combine(dll, "b"), repo = Path.Combine(dll, "repo");
            Directory.CreateDirectory(dll2);
            Directory.CreateDirectory(Path.Combine(repo, "07_CAD", "19_TINH_TOAN_PCCC", "01_TRI_THUC_TINH"));
            File.WriteAllText(Path.Combine(dll2, "nguon_vat_tu.txt"), Path.Combine(repo, "07_CAD") + "\\..\\03_DU_LIEU\\vat_tu.json\r\n");
            k.Chu("K-TIM nguon_vat_tu.txt", TimDuLieu.ThuMucGoc("", dll2), Path.Combine(repo, "07_CAD", "19_TINH_TOAN_PCCC"));
            // đi ngược từ thư mục DLL
            string dll3 = Path.Combine(repo, "07_CAD", "TKPCCC.bundle", "Contents");
            Directory.CreateDirectory(dll3);
            k.Chu("K-TIM đi ngược thư mục DLL", TimDuLieu.ThuMucGoc("", dll3), Path.Combine(repo, "07_CAD", "19_TINH_TOAN_PCCC"));
            try { Directory.Delete(dll, true); } catch (Exception) { }

            TimDuLieu.XoaNho();
            k.Dung("K-TIM XoaNho rồi FileTriThuc(00_MAU_TRI_THUC.md) khác null", TimDuLieu.FileTriThuc("00_MAU_TRI_THUC.md") != null);
            k.Dung("K-TIM FileTriThuc(không có) = null", TimDuLieu.FileTriThuc("khong_co_file.md") == null);
            k.Dung("K-TIM DocChu(null) = null", TimDuLieu.DocChu(null) == null);
            k.Chua("K-TIM DocChu đọc UTF-8", TimDuLieu.DocChu(TimDuLieu.FileTriThuc("00_MAU_TRI_THUC.md")) ?? "", "Mẫu file tri thức");

            object o = DocJson.DocChuoi("{\"a\":1.5,\"n\":2,\"b\":[1,2,{\"c\":\"3,5\"}],\"d\":{\"e\":\"x\"},\"z\":null}");
            Dictionary<string, object> d = DocJson.Obj(o);
            k.Dung("K-TIM DocJson object", d != null);
            if (d == null) return;
            k.So("K-TIM DocJson số thực", DocJson.So(DocJson.Lay(d, "a")), 1.5, 1e-12);
            k.So("K-TIM DocJson số nguyên", DocJson.So(DocJson.Lay(d, "n")), 2, 1e-12);
            object[] m = DocJson.Mang(DocJson.Lay(d, "b"));
            k.Dung("K-TIM DocJson mảng 3 phần tử", m != null && m.Length == 3);
            if (m != null && m.Length == 3) k.So("K-TIM DocJson chuỗi số VN lồng", DocJson.So(DocJson.Lay(DocJson.Obj(m[2]), "c")), 3.5, 1e-12);
            k.Chu("K-TIM DocJson object lồng", DocJson.Chu(DocJson.Lay(DocJson.Obj(DocJson.Lay(d, "d")), "e")), "x");
            k.Dung("K-TIM DocJson null ⇒ NaN, \"\"", double.IsNaN(DocJson.So(DocJson.Lay(d, "z"))) && DocJson.Chu(DocJson.Lay(d, "khong")) == "");
            k.Dung("K-TIM Obj/Mang sai kiểu ⇒ null", DocJson.Obj(m) == null && DocJson.Mang(d) == null);
            k.Nem("K-TIM Doc(file thiếu) báo lỗi", delegate { DocJson.Doc(Path.Combine(Path.GetTempPath(), "khong_co_" + Guid.NewGuid().ToString("N") + ".json")); });
        }

        // KhungXem3D nhấp chọn (mục 5.5): đoạn trả Net3.Ma (nhãn bảng ĐOẠN), không trả Nhan "DN.."; Ma rỗng không chọn được; bằng nhau ưu tiên nút
        static void ChonGan(ThuKiem k)
        {
            MoHinh3D mh = new MoHinh3D();
            Net3 a = new Net3(); a.X2 = 2; a.Nhan = "DN50"; a.Ma = "1-2"; mh.Net.Add(a);              // trung điểm (1,0,0)
            Net3 b = new Net3(); b.Y1 = 5; b.X2 = 2; b.Y2 = 5; b.Nhan = "DN25"; mh.Net.Add(b);         // trung điểm (1,5,0), Ma rỗng
            Nhan3 t = new Nhan3(); t.Chu = "1"; t.KhungTron = true; mh.Nhan.Add(t);                     // (0,0,0)
            Nhan3 c = new Nhan3(); c.X = 1; c.Chu = "chữ thường"; mh.Nhan.Add(c);                       // không KhungTron
            PhepChieu p = PhepChieu.TrucDoXien(90, 1); p.TiLe = 10;                                     // u = 10x; v = 10(y + z)
            // màn hình (u, 100 − v): nút "1" (0; 100), đoạn a (10; 100), đoạn b (10; 50)
            k.Chu("K-CHON trung điểm đoạn ⇒ Ma", VeGdi.TimGan(mh, p, 100, 11, 101, 6), "1-2");
            k.Dung("K-CHON đoạn Ma rỗng ⇒ null", VeGdi.TimGan(mh, p, 100, 10, 50, 6) == null);
            k.Chu("K-CHON gần nút ⇒ số nút", VeGdi.TimGan(mh, p, 100, 1, 100, 6), "1");
            k.Chu("K-CHON cách đều nút và đoạn ⇒ nút", VeGdi.TimGan(mh, p, 100, 5, 100, 6), "1");
            k.Dung("K-CHON ngoài bán kính ⇒ null", VeGdi.TimGan(mh, p, 100, 30, 70, 6) == null);
            k.Dung("K-CHON mô hình null ⇒ null", VeGdi.TimGan(null, p, 100, 0, 100, 6) == null);
        }

        static void Chieu(ThuKiem k)
        {
            PhepChieu p = PhepChieu.TrucDoXien(45, 0.5);
            double u, v, c = 0.5 * Math.Sqrt(0.5); // 0,5·cos 45° = 0,353553…
            p.Chieu(1, 0, 0, out u, out v); k.Dung("K-CHIEU xiên (1,0,0)→(1,0)", Math.Abs(u - 1) < 1e-9 && Math.Abs(v) < 1e-9);
            p.Chieu(0, 1, 0, out u, out v); k.Dung("K-CHIEU xiên (0,1,0)→(0,353553; 0,353553)", Math.Abs(u - c) < 1e-9 && Math.Abs(v - c) < 1e-9 && Math.Abs(c - 0.353553) < 1e-6);
            p.Chieu(0, 0, 1, out u, out v); k.Dung("K-CHIEU xiên (0,0,1)→(0,1)", Math.Abs(u) < 1e-9 && Math.Abs(v - 1) < 1e-9);
            k.So("K-CHIEU xiên độ sâu = y", p.DoSau(3, 7, 5), 7, 1e-12);
            PhepChieu x0 = PhepChieu.Xoay(0, 0);
            x0.Chieu(0, 0, 1, out u, out v); k.Dung("K-CHIEU Xoay(0,0) (0,0,1)→(0,1)", Math.Abs(u) < 1e-9 && Math.Abs(v - 1) < 1e-9);
            PhepChieu x90 = PhepChieu.Xoay(0, 90);
            x90.Chieu(0, 1, 0, out u, out v); k.Dung("K-CHIEU Xoay(0,90) (0,1,0)→(0,1)", Math.Abs(u) < 1e-9 && Math.Abs(v - 1) < 1e-9);
            k.Dung("K-CHIEU Xoay(0,90) nhìn từ trên: cao hơn ⇒ gần hơn", x90.DoSau(0, 0, 5) < x90.DoSau(0, 0, 0));
            PhepChieu x45 = PhepChieu.Xoay(90, 0);
            x45.Chieu(1, 0, 0, out u, out v); k.Dung("K-CHIEU Xoay(90,0) (1,0,0)→(0,0)", Math.Abs(u) < 1e-9 && Math.Abs(v) < 1e-9);
            p.TiLe = 2; p.DichU = 10; p.DichV = -3;
            p.Chieu(1, 0, 1, out u, out v); k.Dung("K-CHIEU TiLe + Dich", Math.Abs(u - 12) < 1e-9 && Math.Abs(v - (-1)) < 1e-9);

            MoHinh3D mh = MoHinhMau();
            Rectangle khung = new Rectangle(30, 40, 400, 300);
            PhepChieu q = PhepChieu.TrucDoXien(45, 0.5);
            VeGdi.VuaKhung(mh, q, khung, 10);
            bool trong = true;
            double umin = double.MaxValue, umax = double.MinValue;
            foreach (Net3 n in mh.Net)
                foreach (double[] d in new double[][] { new double[] { n.X1, n.Y1, n.Z1 }, new double[] { n.X2, n.Y2, n.Z2 } })
                {
                    q.Chieu(d[0], d[1], d[2], out u, out v);
                    double y = khung.Bottom - v;
                    if (u < khung.Left + 10 - 1e-6 || u > khung.Right - 10 + 1e-6 || y < khung.Top + 10 - 1e-6 || y > khung.Bottom - 10 + 1e-6) trong = false;
                    umin = Math.Min(umin, u); umax = Math.Max(umax, u);
                }
            k.Dung("K-CHIEU VuaKhung: mọi điểm trong khung (lề 10)", trong);
            k.Dung("K-CHIEU VuaKhung: lấp đầy một chiều", umax - umin > 300);
            double[] hb = mh.HopBao();
            k.Dung("K-CHIEU HopBao", hb[0] == 0 && hb[1] == 0 && hb[2] == 0 && hb[3] == 10 && hb[4] == 5 && hb[5] == 3);
            double[] rong = new MoHinh3D().HopBao();
            k.Dung("K-CHIEU HopBao rỗng = 0", rong.Length == 6 && rong[0] == 0 && rong[5] == 0);
        }

        static MoHinh3D MoHinhMau()
        {
            MoHinh3D mh = new MoHinh3D();
            Net3 a = new Net3(); a.X2 = 10; a.Mau = 3; a.Dam = true; a.Nhan = "DN50";
            Net3 b = new Net3(); b.X1 = 10; b.X2 = 10; b.Y2 = 5; b.Mau = 1; b.Dam = true;
            Net3 c = new Net3(); c.X1 = 10; c.Y1 = 5; c.X2 = 10; c.Y2 = 5; c.Z2 = 3; c.Mau = 5;
            mh.Net.Add(a); mh.Net.Add(b); mh.Net.Add(c);
            KyHieu3 kh = new KyHieu3(); kh.X = 10; kh.Y = 5; kh.Loai = "DAU_XUONG"; kh.Mau = 1;
            mh.KyHieu.Add(kh);
            Nhan3 n = new Nhan3(); n.Chu = "1"; n.X = 10; n.Y = 5; n.KhungTron = true;
            mh.Nhan.Add(n);
            return mh;
        }

        static void Png(ThuKiem k)
        {
            byte[] png = VeGdi.Png(MoHinhMau(), PhepChieu.TrucDoXien(45, 0.5), 400, 300);
            k.Dung("K-PNG có byte", png != null && png.Length > 100);
            try
            {
                using (MemoryStream ms = new MemoryStream(png))
                using (Bitmap bm = new Bitmap(ms))
                {
                    k.Dung("K-PNG giải mã, rộng 400 cao 300", bm.Width == 400 && bm.Height == 300);
                    HashSet<int> mau = new HashSet<int>();
                    bool coDo = false;
                    for (int y = 0; y < bm.Height; y += 2)
                        for (int x = 0; x < bm.Width; x += 2)
                        {
                            Color c = bm.GetPixel(x, y);
                            mau.Add(c.ToArgb());
                            if (c.R > 200 && c.G < 80 && c.B < 80) coDo = true;
                        }
                    k.Dung("K-PNG >= 2 màu điểm ảnh", mau.Count >= 2, "so mau=" + mau.Count);
                    k.Dung("K-PNG có nét đỏ (ống / ký hiệu Mau 1)", coDo);
                }
            }
            catch (Exception ex) { k.Loi("K-PNG giải mã", ex.Message); }
            k.Dung("K-PNG NetKyHieu DAU_XUONG = 5 nét", MoHinh3D.NetKyHieu("DAU_XUONG", 0, 0, 1).Count == 5);
            List<double[]> len = MoHinh3D.NetKyHieu("DAU_LEN", 0, 0, 1);
            k.Dung("K-PNG DAU_LEN lật v (thanh tấm ở +0,9)", len.Count == 5 && Math.Abs(len[4][1] - 0.9) < 1e-12);
            List<double[]> ngang = MoHinh3D.NetKyHieu("DAU_NGANG", 0, 0, 1);
            k.Dung("K-PNG DAU_NGANG quay 90° (chân nằm ngang)", ngang.Count == 5 && Math.Abs(ngang[0][3]) < 1e-12 && Math.Abs(ngang[0][2] - 0.36) < 1e-12);
            k.Dung("K-PNG NGUON 3 / HONG 6 / ONGDUNG 4 nét", MoHinh3D.NetKyHieu("NGUON", 0, 0, 1).Count == 3
                && MoHinh3D.NetKyHieu("HONG", 0, 0, 1).Count == 6 && MoHinh3D.NetKyHieu("ONGDUNG", 0, 0, 1).Count == 4);
            k.Dung("K-PNG MauAci(7) trắng, lạ ⇒ xám", VeGdi.MauAci(7).ToArgb() == Color.White.ToArgb() && VeGdi.MauAci(77).R == VeGdi.MauAci(77).G);
            byte[] r = VeGdi.Png(new MoHinh3D(), PhepChieu.Xoay(-45, 30), 50, 40);
            k.Dung("K-PNG mô hình rỗng không lỗi", r != null && r.Length > 0);

            // nhãn chữ thường trùng điểm số nút (đầu chủ đạo) KHÔNG bị bỏ: thêm nhãn ⇒ ảnh khác
            MoHinh3D cd = MoHinhMau();
            Nhan3 t = new Nhan3(); t.Chu = "Đầu chủ đạo (1): q1 = 2,16 l/s"; t.X = 10; t.Y = 5; t.Mau = 7;
            cd.Nhan.Add(t);
            byte[] a1 = VeGdi.Png(MoHinhMau(), PhepChieu.TrucDoXien(45, 0.5), 400, 300), a2 = VeGdi.Png(cd, PhepChieu.TrucDoXien(45, 0.5), 400, 300);
            bool khac = a1.Length != a2.Length;
            for (int i = 0; !khac && i < a1.Length; i++) if (a1[i] != a2[i]) khac = true;
            k.Dung("K-PNG nhãn đầu chủ đạo trùng điểm số nút vẫn vẽ", khac);
            MoHinh3D de = MoHinhMau();
            Nhan3 t2 = new Nhan3(); t2.Chu = "2"; t2.KhungTron = true; t2.X = 9.95; t2.Y = 4.95; t2.Mau = 7; de.Nhan.Add(t2);
            k.Dung("K-PNG số nút đè số nút đã vẽ thì bỏ", Convert.ToBase64String(VeGdi.Png(de, PhepChieu.TrucDoXien(45, 0.5), 400, 300)) == Convert.ToBase64String(a1));

            // zoom quá lớn (toạ độ ~1e10 px): Ve không ném OverflowException, không treo; TrongGioi báo vượt
            MoHinh3D vz = MoHinhMau();
            VungDaGiac3 vg = new VungDaGiac3(); vg.Mau = 1;
            vg.Dinh.Add(new double[] { 0, 0, 0 }); vg.Dinh.Add(new double[] { 10, 0, 0 }); vg.Dinh.Add(new double[] { 10, 5, 0 });
            vz.Vung.Add(vg);
            PhepChieu pz = PhepChieu.TrucDoXien(45, 0.5);
            Rectangle kz = new Rectangle(0, 0, 200, 150);
            VeGdi.VuaKhung(vz, pz, kz, 10);
            k.Dung("K-PNG TrongGioi sau VuaKhung", VeGdi.TrongGioi(vz, pz, VeGdi.GIOI_PX / 2));
            pz.TiLe *= 1e9; pz.DichU = -pz.TiLe * 5; pz.DichV = -pz.TiLe * 2;
            k.Dung("K-PNG TrongGioi zoom 1e9 ⇒ vượt", !VeGdi.TrongGioi(vz, pz, VeGdi.GIOI_PX / 2));
            DateTime t0 = DateTime.Now;
            try
            {
                using (Bitmap bz = new Bitmap(200, 150))
                using (Graphics gz = Graphics.FromImage(bz))
                {
                    gz.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    VeGdi.Ve(gz, vz, pz, kz, false, null);
                }
                k.Dung("K-PNG zoom 1e9: Ve không lỗi, < 2 s", (DateTime.Now - t0).TotalSeconds < 2, (DateTime.Now - t0).TotalSeconds + " s");
            }
            catch (Exception ex) { k.Loi("K-PNG zoom 1e9: Ve ném lỗi", ex.GetType().Name + ": " + ex.Message); }
        }
    }
}
