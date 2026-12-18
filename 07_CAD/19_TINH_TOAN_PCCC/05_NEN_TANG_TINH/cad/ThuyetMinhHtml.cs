// Khung tính toán PCCC — SoTinh → thuyết minh HTML MỘT file (ảnh PNG base64, CSS in A4). File THUẦN.
// Mỗi bước tính: công thức → ký hiệu + đơn vị → số thay vào → kết quả → căn cứ (luật 19_TINH_TOAN_PCCC/CLAUDE.md).
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace TKPCCC.TinhToan
{
    public static class ThuyetMinhHtml
    {
        /// mdCanCu = mục 9 "Căn cứ" của file tri thức (MdHtml.LayMuc(.., 9)); null ⇒ bỏ phụ lục.
        public static string Tao(SoTinh so, string mdCanCu)
        {
            if (so == null) so = new SoTinh();
            string tieuDe = string.IsNullOrEmpty(so.TieuDe) ? "Thuyết minh tính toán" : so.TieuDe;
            StringBuilder h = new StringBuilder();
            h.Append("<!DOCTYPE html>\n<html lang=\"vi\"><head><meta charset=\"utf-8\"><meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\"><title>")
             .Append(M(tieuDe)).Append("</title><style>").Append(MdHtml.Css()).Append("</style></head><body>\n");
            h.Append("<h1>").Append(M(tieuDe)).Append("</h1>\n<p class=\"nho\">");
            if (!string.IsNullOrEmpty(so.HangMuc)) h.Append("Hạng mục: ").Append(M(so.HangMuc)).Append("<br>");
            h.Append("Bản vẽ: ").Append(M(string.IsNullOrEmpty(so.BanVe) ? "(không có — tính không theo bản vẽ)" : so.BanVe)).Append("<br>")
             .Append("Ngày tính: ").Append(so.Luc.ToString("dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture)).Append("<br>")
             .Append("Chế độ: ").Append(M(string.IsNullOrEmpty(so.CheDo) ? "—" : so.CheDo)).Append("</p>\n");
            if (!string.IsNullOrEmpty(so.LuuYDau)) h.Append("<blockquote id=\"luu-y\" class=\"canh-bao\"><b>Lưu ý:</b> ").Append(Dong(so.LuuYDau)).Append("</blockquote>\n");

            // 1 Số liệu vào
            h.Append("<h2 id=\"so-lieu-vao\">1. Số liệu vào</h2>\n");
            if (so.DsThamSo.Count == 0) h.Append("<p>(không có tham số)</p>\n");
            else
            {
                h.Append("<table>\n<tr><th>Mã</th><th>Tên</th><th>Ký hiệu</th><th>Giá trị</th><th>Đơn vị</th><th>Nguồn</th><th>Căn cứ</th></tr>\n");
                string nhom = null;
                foreach (ThamSo t in so.DsThamSo)
                {
                    if (!string.IsNullOrEmpty(t.Nhom) && t.Nhom != nhom)
                    {
                        nhom = t.Nhom;
                        h.Append("<tr><th colspan=\"7\">").Append(M(nhom)).Append("</th></tr>\n");
                    }
                    h.Append("<tr id=\"").Append(M(t.Neo())).Append("\"").Append(t.Nguon == NguonSo.Thieu ? " class=\"canh-bao\"" : "").Append(">")
                     .Append(O(t.Ma)).Append(O(t.Ten)).Append(O(t.KyHieu)).Append(O(t.GiaTri)).Append(O(t.DonVi)).Append(O(ChuNguon(t.Nguon))).Append(O(t.CanCu))
                     .Append("</tr>\n");
                }
                h.Append("</table>\n");
            }

            // 2 Sơ đồ
            h.Append("<h2 id=\"so-do\">2. Sơ đồ</h2>\n");
            if (so.AnhPng != null && so.AnhPng.Length > 0)
                h.Append("<p><img alt=\"sơ đồ\" src=\"data:image/png;base64,").Append(Convert.ToBase64String(so.AnhPng)).Append("\"></p>\n");
            else h.Append("<p>(không có sơ đồ)</p>\n");
            if (!string.IsNullOrEmpty(so.ChuThichAnh)) h.Append("<p class=\"nho\">").Append(Dong(so.ChuThichAnh)).Append("</p>\n");

            // 3 Các bước tính (theo nhóm, giữ thứ tự xuất hiện)
            h.Append("<h2 id=\"cac-buoc-tinh\">3. Các bước tính</h2>\n");
            if (so.Buoc.Count == 0) h.Append("<p>(không có bước tính)</p>\n");
            List<string> thuTuNhom = new List<string>();
            foreach (BuocTinh b in so.Buoc) if (!thuTuNhom.Contains(b.Nhom ?? "")) thuTuNhom.Add(b.Nhom ?? "");
            int soNhom = 0;
            foreach (string nh in thuTuNhom)
            {
                soNhom++;
                h.Append("<h3>3.").Append(soNhom).Append(". ").Append(M(nh.Length == 0 ? "Tính toán" : nh)).Append("</h3>\n");
                h.Append("<table>\n<tr><th>TT</th><th>Nội dung</th><th>Công thức</th><th>Ký hiệu, đơn vị</th><th>Thay số</th><th>Kết quả</th><th>Căn cứ</th></tr>\n");
                int tt = 0;
                foreach (BuocTinh b in so.Buoc)
                {
                    if ((b.Nhom ?? "") != nh) continue;
                    tt++;
                    string kq = (b.KetQua ?? "") + (string.IsNullOrEmpty(b.DonVi) ? "" : " " + b.DonVi);
                    h.Append("<tr").Append(Lop(b.Muc)).Append(">").Append(O(tt.ToString())).Append(O(b.Ten)).Append(O(b.CongThuc)).Append(O(b.KyHieu))
                     .Append(O(b.ThaySo)).Append(O(kq)).Append(O(b.CanCu)).Append("</tr>\n");
                }
                h.Append("</table>\n");
            }

            // 4 Bảng kết quả
            h.Append("<h2 id=\"bang-ket-qua\">4. Bảng kết quả</h2>\n");
            if (so.Bang.Count == 0) h.Append("<p>(không có bảng)</p>\n");
            foreach (BangKq b in so.Bang)
            {
                if (!string.IsNullOrEmpty(b.Ten)) h.Append("<h3>").Append(M(b.Ten)).Append("</h3>\n");
                h.Append("<table>\n");
                if (b.Cot != null) { h.Append("<tr>"); foreach (string c in b.Cot) h.Append("<th>").Append(Dong(c)).Append("</th>"); h.Append("</tr>\n"); }
                for (int i = 0; i < b.Hang.Count; i++)
                {
                    MucDat muc = i < b.MucHang.Count ? b.MucHang[i] : MucDat.ThongTin;
                    h.Append("<tr").Append(Lop(muc)).Append(">");
                    if (b.Hang[i] != null) foreach (string c in b.Hang[i]) h.Append(O(c));
                    h.Append("</tr>\n");
                }
                h.Append("</table>\n");
            }

            // 5 Kiểm tra
            h.Append("<h2 id=\"kiem-tra\">5. Kiểm tra</h2>\n");
            if (so.Kiem.Count == 0) h.Append("<p>(không có phép kiểm)</p>\n");
            else
            {
                h.Append("<table>\n<tr><th>Kiểm</th><th>Điều kiện</th><th>Giá trị</th><th>Kết luận</th><th>Căn cứ</th><th>Ghi chú</th></tr>\n");
                foreach (PhepKiem k in so.Kiem)
                    h.Append("<tr").Append(Lop(k.Muc)).Append(">").Append(O(k.Ten)).Append(O(k.DieuKien)).Append(O(k.GiaTri)).Append(O(SoTinh.ChuMuc(k.Muc)))
                     .Append(O(k.CanCu)).Append(O(k.GhiChu)).Append("</tr>\n");
                h.Append("</table>\n");
            }

            // 6 Kết luận
            MucDat kl = so.KetLuan();
            h.Append("<h2 id=\"ket-luan\">6. Kết luận</h2>\n<p class=\"ket-luan ").Append(TenLop(kl)).Append("\">").Append(M(SoTinh.ChuMuc(kl))).Append("</p>\n");
            int nKd = 0, nCb = 0;
            foreach (PhepKiem k in so.Kiem) { if (k.Muc == MucDat.KhongDat) nKd++; else if (k.Muc == MucDat.CanhBao) nCb++; }
            h.Append("<p>").Append(so.Kiem.Count).Append(" phép kiểm: ").Append(nKd).Append(" không đạt, ").Append(nCb).Append(" cảnh báo.</p>\n");

            if (so.GhiChu.Count > 0)
            {
                h.Append("<h2 id=\"ghi-chu\">Ghi chú</h2>\n<ul>\n");
                foreach (string g in so.GhiChu) h.Append("<li>").Append(Dong(g)).Append("</li>\n");
                h.Append("</ul>\n");
            }
            if (!string.IsNullOrEmpty(mdCanCu))
                h.Append("<h2 id=\"phu-luc-can-cu\">Phụ lục — Căn cứ (trích nguyên văn)</h2>\n<div class=\"phu-luc\">").Append(MdHtml.DoiThan(mdCanCu)).Append("</div>\n");
            h.Append("<p class=\"nho\">Lập bằng TKPCCC — Tính toán PCCC. Kiểm tra lại số liệu vào trước khi dùng.</p>\n</body></html>");
            return h.ToString();
        }

        /// Ghi <thuMuc>\<tienTo>_yyyyMMdd_HHmm.html (UTF-8 có BOM), trả đường dẫn. thuMuc null/rỗng (hoặc không ghi được) ⇒ %TEMP%\TKPCCC_TinhToan.
        public static string Ghi(SoTinh so, string mdCanCu, string thuMuc, string tienTo)
        {
            string html = Tao(so, mdCanCu);
            string ten = (string.IsNullOrEmpty(tienTo) ? "THUYET_MINH" : tienTo) + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm", System.Globalization.CultureInfo.InvariantCulture) + ".html";
            string tam = Path.Combine(Path.GetTempPath(), "TKPCCC_TinhToan");
            if (!string.IsNullOrEmpty(thuMuc))
            {
                try
                {
                    Directory.CreateDirectory(thuMuc);
                    string f = KhongTrung(thuMuc, ten);
                    File.WriteAllText(f, html, new UTF8Encoding(true));
                    return f;
                }
                catch (UnauthorizedAccessException) { } // thư mục bản vẽ chỉ đọc: ghi sang %TEMP%
                catch (IOException) { }
            }
            Directory.CreateDirectory(tam);
            string ft = KhongTrung(tam, ten);
            File.WriteAllText(ft, html, new UTF8Encoding(true));
            return ft;
        }

        // hai lần tính trong cùng một phút: thêm _2, _3… thay vì ghi đè thuyết minh trước
        static string KhongTrung(string thuMuc, string ten)
        {
            string f = Path.Combine(thuMuc, ten);
            string goc = Path.GetFileNameWithoutExtension(ten), duoi = Path.GetExtension(ten);
            for (int i = 2; File.Exists(f); i++) f = Path.Combine(thuMuc, goc + "_" + i + duoi);
            return f;
        }

        public static string ChuNguon(NguonSo n)
        {
            switch (n)
            {
                case NguonSo.BanVe: return "Bản vẽ";
                case NguonSo.Nhap: return "Nhập";
                case NguonSo.MacDinh: return "Mặc định";
                case NguonSo.Tinh: return "Tính";
                default: return "Thiếu";
            }
        }

        static string TenLop(MucDat m)
        {
            switch (m)
            {
                case MucDat.Dat: return "dat";
                case MucDat.CanhBao: return "canh-bao";
                case MucDat.KhongDat: return "khong-dat";
                default: return "";
            }
        }
        static string Lop(MucDat m) { string t = TenLop(m); return t.Length == 0 ? "" : " class=\"" + t + "\""; }
        static string M(string s) { return MdHtml.MaHoa(s ?? ""); }
        static string Dong(string s) { return M(s).Replace("\r\n", "\n").Replace("\n", "<br>"); }
        static string O(string s) { return "<td>" + Dong(s) + "</td>"; }
    }
}
