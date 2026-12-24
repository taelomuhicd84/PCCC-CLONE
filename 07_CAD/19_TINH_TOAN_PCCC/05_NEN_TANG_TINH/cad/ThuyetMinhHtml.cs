// Khung tính toán PCCC — SoTinh → thuyết minh HTML MỘT file (ảnh PNG base64, CSS in A4). File THUẦN.
// Mỗi bước tính: công thức → ký hiệu + đơn vị → số thay vào → kết quả → căn cứ (luật 19_TINH_TOAN_PCCC/CLAUDE.md).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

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
            List<BangKq> hs = so.Bang.FindAll(delegate(BangKq b) { return b.HoSo; }), khac = so.Bang.FindAll(delegate(BangKq b) { return !b.HoSo; });
            h.Append("<!DOCTYPE html>\n<html lang=\"vi\"><head><meta charset=\"utf-8\"><meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\"><title>")
             .Append(M(tieuDe)).Append("</title><style>").Append(MdHtml.Css()).Append(hs.Count > 0 ? CSS_HO_SO : "").Append("</style></head><body>\n");
            if (hs.Count > 0) foreach (string d in new string[] { "Công trình", "Hạng mục", "Địa điểm", "Chủ đầu tư", "Đơn vị thiết kế" }) h.Append("<p class=\"dien\">" + d + ": <span contenteditable=\"true\"></span></p>\n");
            h.Append("<h1>").Append(M(tieuDe)).Append("</h1>\n<p class=\"nho\">");
            if (!string.IsNullOrEmpty(so.HangMuc) && hs.Count == 0) h.Append("Hạng mục: ").Append(M(so.HangMuc)).Append("<br>");
            h.Append("Bản vẽ: ").Append(M(string.IsNullOrEmpty(so.BanVe) ? "(không có — tính không theo bản vẽ)" : hs.Count > 0 ? so.BanVe.Substring(so.BanVe.LastIndexOf('\\') + 1) : so.BanVe)).Append("<br>")
             .Append("Ngày tính: ").Append(so.Luc.ToString("dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture));
            if (hs.Count == 0) h.Append("<br>").Append("Chế độ: ").Append(M(string.IsNullOrEmpty(so.CheDo) ? "—" : so.CheDo));
            h.Append("</p>\n");
            if (!string.IsNullOrEmpty(so.LuuYDau)) h.Append("<blockquote id=\"luu-y\" class=\"canh-bao\"><b>Lưu ý:</b> ").Append(Dong_(BoMa(so.LuuYDau))).Append("</blockquote>\n");

            if (hs.Count > 0)
            {
                // thứ tự hồ sơ nộp: bảng thông số → sơ đồ → các bảng còn lại → kiểm tra → căn cứ; số liệu vào, bước tính, bảng chi tiết để người soát tra ở phụ lục
                int n = 0;
                for (int i = 0; i < hs.Count; i++) { h.Append("<h2>").Append(++n).Append(". ").Append(M(hs[i].Ten)).Append("</h2>\n"); VietBang(h, hs[i]); if (i == 0) VietSoDo(h, so, ++n + ". ", true); }
                VietKiem(h, so, ++n + ". ", true); VietKetLuan(h, so, ++n + ". ", true); VietGhiChu(h, so);
                StringBuilder pl = new StringBuilder();
                VietSoLieu(pl, so, "Phụ lục A. ", true); VietBuoc(pl, so, "Phụ lục B. ", true); VietBangKhac(pl, khac, "Phụ lục C. ");
                VietCanCu(h, mdCanCu, ++n + ". CĂN CỨ (TRÍCH NGUYÊN VĂN)", h.ToString() + pl);
                h.Append(pl);
            }
            else
            {
                VietSoLieu(h, so, "1. ", false); VietSoDo(h, so, "2. ", false); VietBuoc(h, so, "3. ", false); VietBangKhac(h, khac, "4. ");
                VietKiem(h, so, "5. ", false); VietKetLuan(h, so, "6. ", false); VietGhiChu(h, so);
                VietCanCu(h, mdCanCu, "7. Căn cứ (trích nguyên văn)", null);
            }
            if (hs.Count == 0) h.Append("<p class=\"nho\">Lập bằng TKPCCC — Tính toán PCCC. Kiểm tra lại số liệu vào trước khi dùng.</p>\n");
            h.Append("</body></html>");
            return R_MA.Replace(h.ToString(), delegate(Match m) { ThamSo t = so.DsThamSo.Find(delegate(ThamSo x) { return x.Ma == m.Value; }); return t == null ? "" : M(t.Ten); });
        }

        // chữ nội bộ, mã máy không vào bản nộp (cửa sổ plugin vẫn hiện đủ); thứ tự có nghĩa: câu dài trước, từ lẻ sau
        const RegexOptions IC = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
        static readonly Regex R_MA = new Regex(@"\b(TL|TS|AQ)_[A-Z][A-Z0-9_]*");
        static readonly KeyValuePair<Regex, string>[] BO = {
            Bo(@" *\[KBT:[^\]]*\]", ""), Bo(@" *[—,;-]? *CHƯA CÓ NGUYÊN VĂN[^;)|\n]*", ""), Bo(@" *—? *`?\b\d\d_[A-Z_]+/[^\s;)`]+\.(md|json)(:[\d,–-]+)?`?", ""),
            Bo(@" *\bKE_HOACH\w*(\.md)?( mục [\d.]+)?", ""), Bo(@" *\b\w+\.(md|json)\b", ""), Bo(@" *\(#\d+\)", ""), Bo(@" *\(handle [^()]*\)", ""), Bo(@" *\bhandle [0-9A-F]+", ""),
            Bo(@" *\((TL|TS|AQ)_[A-Z0-9_]+( *[,/] *(TL|TS|AQ)_[A-Z0-9_]+)*\)", ""), Bo(@"\b(TL|TS)_K_DV\b", "đơn vị K"), Bo(@" *\(giới hạn \d+ vùng[^)]*\)", ""),
            Bo(@"[,;]? *chờ người dùng chốt", ""), Bo(@"\b(quy tắc|quy ước|thói quen)( của)? người dùng( đã)?( chốt)?( \d+/\d+)?", "quy ước tính"),
            Bo(@"\bquy ước plugin( theo hồ sơ mẫu của người dùng)?", "quy ước tính"), Bo(@" *\(C07\)", " (tập huấn C07)"), Bo(@"\bngười dùng( đã)? chốt( \d+/\d+)?", ""),
            Bo(@" *(của |do )?(người dùng|plugin)\b", ""), Bo(@"^mục \d\.\d+$", ""), Bo(@"\d[.,]\d+E-\d+|0[.,]0+E\+0+", "≈ 0") };
        static readonly Regex R_NGHI = new Regex(@"KBT:|CHƯA CÓ NGUYÊN|người dùng|plugin|handle |\.md|\.json|KE_HOACH|\(#|C07|\dE[-+]\d|^mục \d\.|giới hạn \d+ vùng|(TL|TS|AQ|PCCC)_|\bthẻ |\bbấm|\bnút (Nguồn|Vùng)|khoanh vùng|tính lại|quét lại|chọn lại|nhập tay|rồi nhập|\bweb\b", IC);
        static readonly Regex R_THAO_TAC = new Regex(@"\b(ở|mở) thẻ |(?<!tự )\bbấm\b(?! *điểm)|\bnút (Nguồn|Vùng)|\bkhoanh vùng|\btính lại\b|\bquét lại\b|\bchọn lại\b|\bnhập tay\b|\brồi nhập\b|\bweb\b|PCCC_[A-Z]", IC);
        static readonly KeyValuePair<Regex, string>[] DON = { Bo(@"\( *[,;—]? *\)", ""), Bo(@"\( *[,;—] *", "("), Bo(@" *[,;—]+ *\)", ")"), Bo(@"([,;])( *[,;])+", "$1"), Bo(@" *—(?=[,;:])", ""), Bo(@" *[,;:—]+ *(?=\n|$)", ""), Bo(@"(?<=\n|^) *[,;:—] *", ""), Bo(@" +(?=[ .,;)])", "") };
        static KeyValuePair<Regex, string> Bo(string mau, string thay) { return new KeyValuePair<Regex, string>(new Regex(mau, IC), thay); }
        static string Thay(string s, KeyValuePair<Regex, string>[] ds) { foreach (KeyValuePair<Regex, string> b in ds) s = b.Key.Replace(s, b.Value); return s; }

        /// Bỏ mã máy, dấu vết nội bộ; giữ đủ các câu.
        static string BoMa(string s) { return R_NGHI.IsMatch(s ?? "") ? Thay(Thay(s, BO), DON) : s; }

        /// Chữ in ra hồ sơ: BoMa + bỏ vế hướng dẫn thao tác trong cửa sổ ("nhập K ở thẻ …"). Vế = giữa hai dấu "; ", ". ", ": ", " — ".
        public static string Loc(string s)
        {
            if (!R_NGHI.IsMatch(s ?? "")) return s;
            s = Regex.Replace(s.Replace("\r\n", "\n"), @" *\([^()]*\)", delegate(Match m) { return R_THAO_TAC.IsMatch(m.Value) ? "" : m.Value; });
            string[] ve = Regex.Split(s, @"((?: — |[;.:] +|\n))");
            StringBuilder h = new StringBuilder();
            for (int i = 0; i < ve.Length; i += 2)
            {
                string dau = i == 0 ? "" : ve[i - 1];
                if (!R_THAO_TAC.IsMatch(ve[i])) { h.Append(dau).Append(ve[i]); continue; }
                int lech = ve[i].Split(')').Length - ve[i].Split('(').Length;
                if (dau == "\n") h.Append(dau);
                h.Append(lech > 0 ? ")" : lech < 0 ? " (" : "");
            }
            return Thay(Thay(h.ToString(), BO), DON).Trim();
        }

        const string CSS_HO_SO = ".dien span{display:inline-block;min-width:75%;border-bottom:1px dotted #555}table.ho-so{width:100%}.ho-so th,.ho-so td{text-align:center;vertical-align:middle}.ho-so td.trai{text-align:left}.ky,.ky td{border:none;text-align:center;page-break-inside:avoid}.ky{width:100%;margin-top:12px}.ky td{width:33%;height:32mm;vertical-align:top}tr.dat td{background:none;color:#111}"
            + "#so-lieu-vao+table td:nth-child(5){white-space:nowrap}@page a3{size:A3 landscape;margin:10mm}@media print{.a3{page:a3}.a3 img{display:block;margin:0 auto;width:auto;max-width:100%;max-height:245mm}}"; // chữ DN trên sơ đồ in khổ A4 đứng không đọc được

        static void VietSoLieu(StringBuilder h, SoTinh so, string so_, bool hoSo)
        {
            h.Append("<h2 id=\"so-lieu-vao\">" + so_ + "Số liệu vào</h2>\n");
            if (so.DsThamSo.Count == 0) h.Append("<p>(không có tham số)</p>\n");
            else
            {
                h.Append("<table>\n<thead><tr><th>Tên</th><th>Ký hiệu</th><th>Giá trị</th><th>Đơn vị</th><th>Nguồn</th><th>Căn cứ</th></tr></thead>\n");
                string nhom = null;
                bool coHong = !so.DsThamSo.Exists(delegate(ThamSo t) { return t.Ma == "TL_HONG_CO" && t.GiaTri != "Có"; });
                foreach (ThamSo t in so.DsThamSo)
                {
                    if (hoSo && (t.Nhom == "Quét" || t.Nhom == "Sơ đồ" || t.Nhom == "Họng" && !coHong)) continue; // cách đọc, cách vẽ: không phải số liệu tính
                    if (!string.IsNullOrEmpty(t.Nhom) && t.Nhom != nhom)
                    {
                        nhom = t.Nhom;
                        h.Append("<tr><th colspan=\"6\">").Append(M(nhom)).Append("</th></tr>\n");
                    }
                    h.Append("<tr id=\"").Append(M(t.Neo())).Append("\"").Append(t.Nguon == NguonSo.Thieu ? " class=\"canh-bao\"" : "").Append(">")
                     .Append(O(t.Ten)).Append(O(t.KyHieu)).Append(O(t.GiaTri)).Append(O(t.DonVi)).Append(O(ChuNguon(t.Nguon))).Append(O(t.CanCu))
                     .Append("</tr>\n");
                }
                h.Append("</table>\n");
            }
        }

        static void VietSoDo(StringBuilder h, SoTinh so, string so_, bool hoSo)
        {
            h.Append(hoSo ? "<div class=\"a3\">" : "").Append("<h2 id=\"so-do\">" + so_ + (hoSo ? "SƠ ĐỒ KHÔNG GIAN" : "Sơ đồ") + "</h2>\n");
            if (so.AnhPng != null && so.AnhPng.Length > 0)
                h.Append("<p><img alt=\"sơ đồ\" src=\"data:image/png;base64,").Append(Convert.ToBase64String(so.AnhPng)).Append("\"></p>\n");
            else h.Append("<p>(không có sơ đồ)</p>\n");
            if (!string.IsNullOrEmpty(so.ChuThichAnh)) h.Append("<p class=\"nho\">").Append(Dong(so.ChuThichAnh)).Append("</p>\n");
            if (hoSo) h.Append("</div>\n");
            if (hoSo && so.AnhPhong != null) h.Append("<div class=\"a3\"><h2>SƠ ĐỒ KHÔNG GIAN: PHÓNG TO KHU VỰC TÍNH TOÁN</h2>\n<p><img alt=\"khu vực tính toán phóng to\" src=\"data:image/png;base64,").Append(Convert.ToBase64String(so.AnhPhong)).Append("\"></p>\n</div>\n");
        }

        static void VietBuoc(StringBuilder h, SoTinh so, string so_, bool hoSo)
        {
            h.Append("<h2 id=\"cac-buoc-tinh\">" + so_ + "Các bước tính</h2>\n");
            if (so.Buoc.Count == 0) h.Append("<p>(không có bước tính)</p>\n");
            List<string> thuTuNhom = new List<string>();
            foreach (BuocTinh b in so.Buoc) if (!thuTuNhom.Contains(b.Nhom ?? "")) thuTuNhom.Add(b.Nhom ?? "");
            int soNhom = 0;
            foreach (string nh in thuTuNhom)
            {
                soNhom++;
                h.Append("<h3>").Append(hoSo ? "" : "3.").Append(Regex.IsMatch(nh, @"^\d+\. ") ? "" : soNhom + ". ").Append(M(nh.Length == 0 ? "Tính toán" : nh)).Append("</h3>\n"); // tên nhóm mang sẵn số: lời văn dẫn "mục 6" theo số ấy
                h.Append("<table>\n<thead><tr><th>TT</th><th>Nội dung</th><th>Công thức</th><th>Ký hiệu, đơn vị</th><th>Thay số</th><th>Kết quả</th><th>Căn cứ</th></tr></thead>\n");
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
        }

        static void VietBangKhac(StringBuilder h, List<BangKq> ds, string so_)
        {
            h.Append("<h2 id=\"bang-ket-qua\">" + so_ + "Bảng kết quả</h2>\n");
            if (ds.Count == 0) h.Append("<p>(không có bảng)</p>\n");
            foreach (BangKq b in ds)
            {
                if (!string.IsNullOrEmpty(b.Ten)) h.Append("<h3>").Append(M(b.Ten)).Append("</h3>\n");
                VietBang(h, b);
            }
        }

        static void VietBang(StringBuilder h, BangKq b)
        {
            h.Append(b.HoSo ? "<table class=\"ho-so\">\n" : "<table>\n");
            if (b.Cot != null) { h.Append("<thead><tr>"); foreach (string c in b.Cot) h.Append("<th>").Append(Dong(c)).Append("</th>"); h.Append("</tr></thead>\n"); }
            for (int i = 0; i < b.Hang.Count; i++)
            {
                h.Append("<tr").Append(Lop(i < b.MucHang.Count ? b.MucHang[i] : MucDat.ThongTin)).Append(">");
                string[] o = b.Hang[i] ?? new string[0];
                for (int c = 0; c < o.Length; c++)
                {
                    if (b.HoSo && c == 0 && i > 0 && o[0] == "") continue;      // nằm trong ô gộp của hàng trên
                    int dong = 1; if (b.HoSo && c == 0) while (i + dong < b.Hang.Count && b.Hang[i + dong][0] == "") dong++;
                    int trai = b.Cot != null && c == o.Length - 1 ? Math.Max(1, b.Cot.Length - c) : 1;
                    h.Append("<td").Append(dong > 1 ? " rowspan=\"" + dong + "\"" : "").Append(trai > 1 ? " colspan=\"" + trai + "\"" : "")
                     .Append(b.HoSo && (trai > 1 || !b.CanGiua(c, o.Length, (o[c] ?? "").Split('\n').Max(x => x.Length))) ? " class=\"trai\"" : "").Append(">").Append(Dong(o[c])).Append("</td>");
                }
                h.Append("</tr>\n");
            }
            h.Append("</table>\n");
        }

        static void VietKiem(StringBuilder h, SoTinh so, string so_, bool hoSo)
        {
            h.Append("<h2 id=\"kiem-tra\">" + so_ + (hoSo ? "KIỂM TRA" : "Kiểm tra") + "</h2>\n");
            if (so.Kiem.Count == 0) h.Append("<p>(không có phép kiểm)</p>\n");
            else
            {
                h.Append("<table>\n<thead><tr><th>Kiểm</th><th>Điều kiện</th><th>Giá trị</th><th>Kết luận</th><th>Căn cứ</th><th>Ghi chú</th></tr></thead>\n");
                foreach (PhepKiem k in so.Kiem)
                    h.Append("<tr").Append(Lop(k.Muc)).Append(">").Append(O(k.Ten)).Append(O(k.DieuKien)).Append(O(k.GiaTri)).Append(O(SoTinh.ChuMuc(k.Muc)))
                     .Append(O(k.CanCu)).Append(O(k.GhiChu)).Append("</tr>\n");
                h.Append("</table>\n");
            }
        }

        static void VietKetLuan(StringBuilder h, SoTinh so, string so_, bool hoSo)
        {
            MucDat kl = so.KetLuan();
            h.Append("<h2 id=\"ket-luan\">" + so_ + (hoSo ? "KẾT LUẬN" : "Kết luận") + "</h2>\n<p class=\"ket-luan ").Append(TenLop(kl)).Append("\">").Append(M(SoTinh.ChuMuc(kl))).Append("</p>\n");
            List<PhepKiem> kd = so.Kiem.FindAll(delegate(PhepKiem k) { return k.Muc == MucDat.KhongDat; }), cb = so.Kiem.FindAll(delegate(PhepKiem k) { return k.Muc == MucDat.CanhBao; });
            h.Append("<p>").Append(so.Kiem.FindAll(delegate(PhepKiem k) { return k.Muc != MucDat.ThongTin; }).Count).Append(" phép kiểm: ").Append(kd.Count).Append(" không đạt, ").Append(cb.Count).Append(" cảnh báo.</p>\n");
            kd.AddRange(cb);
            if (kd.Count > 0) h.Append("<ul>\n");
            foreach (PhepKiem k in kd)
                h.Append("<li").Append(Lop(k.Muc)).Append("><b>").Append(SoTinh.ChuMuc(k.Muc)).Append("</b> — ").Append(Dong(k.Ten)).Append(": ").Append(Dong(k.GiaTri))
                 .Append(string.IsNullOrEmpty(k.DieuKien) ? "" : " (yêu cầu: " + Dong(k.DieuKien) + ")").Append("</li>\n");
            if (kd.Count > 0) h.Append("</ul>\n");
            if (!hoSo) return;
            // câu chốt: các hàng "Chọn …" của bảng hồ sơ, bỏ ô căn cứ ở cuối; ô chỉ có số lấy đơn vị ở đầu cột
            List<string> chon = new List<string>();
            foreach (BangKq b in so.Bang)
                foreach (string[] o in b.Hang)
                {
                    if (!b.HoSo || o.Length < 3 || !(o[0] ?? "").StartsWith("Chọn ")) continue;
                    List<string> v = new List<string>();
                    for (int c = 1; c < o.Length - 1; c++)
                        if (!string.IsNullOrEmpty(o[c])) v.Add(o[c] + (Regex.IsMatch(o[c], @"^[\d.,]+$") && b.Cot != null && c < b.Cot.Length ? " " + Regex.Match(b.Cot[c], @"\(([^()]+)\)$").Groups[1].Value : ""));
                    if (v.Count > 0) chon.Add("<li>" + Dong(o[0].Substring(5) + ": " + string.Join(", ", v)) + "</li>\n");
                }
            if (chon.Count > 0) h.Append("<p>Thiết bị chọn:</p>\n<ul>\n").Append(string.Concat(chon)).Append("</ul>\n");
            h.Append("<table class=\"ky\"><tr><td><b>Người tính</b><br>(ký, ghi rõ họ tên)</td><td><b>Người kiểm tra</b><br>(ký, ghi rõ họ tên)</td><td><b>Chủ trì thiết kế</b><br>(ký, ghi rõ họ tên)</td></tr></table>\n");
        }

        static void VietGhiChu(StringBuilder h, SoTinh so)
        {
            if (so.GhiChu.Count > 0)
            {
                h.Append("<h2 id=\"ghi-chu\">Ghi chú</h2>\n<ul>\n");
                foreach (string g in so.GhiChu) if (!string.IsNullOrEmpty(Loc(g))) h.Append("<li>").Append(Dong(g)).Append("</li>\n");
                h.Append("</ul>\n");
            }
        }

        /// than = chữ của phần còn lại: chỉ in điều được dẫn trong đó (null ⇒ in mọi điều).
        static void VietCanCu(StringBuilder h, string mdCanCu, string tieuDe, string than)
        {
            mdCanCu = LocCanCu(mdCanCu, than);
            if (mdCanCu.Length > 0)
                h.Append("<h2 id=\"phu-luc-can-cu\">" + tieuDe + "</h2>\n<div class=\"phu-luc\">").Append(MdHtml.DoiThan(mdCanCu)).Append("</div>\n");
        }

        // nguyên văn giữ từng chữ; bỏ: tiêu đề mục, dòng khai đường dẫn, đuôi nguồn, quy ước nội bộ [Kn], điều không được dẫn. Dòng không nêu số điều thì giữ.
        static string LocCanCu(string md, string than)
        {
            StringBuilder h = new StringBuilder();
            foreach (string d0 in (md ?? "").Replace("\r\n", "\n").Split('\n'))
            {
                string d = Regex.Replace(d0, @" — (nguồn: )?`?(\d\d_[A-Z_]+/|\[\d+:\d).*$", "");
                Match m = Regex.Match(d, @"^- `?\[([A-Z])(\w+)\]`? *(.*?)( — |$)");
                if (m.Success ? m.Groups[1].Value == "K" || than != null && !DuocDan(m.Groups[1].Value + m.Groups[2].Value, m.Groups[3].Value, than) : d.StartsWith("## ") || Regex.IsMatch(d0, @"\b\d\d_[A-Z_]+/")) continue;
                h.Append(d).Append('\n');
            }
            return h.ToString().Trim();
        }

        static bool DuocDan(string ma, string dieu, string than)
        {
            if (than.Contains("[" + ma + "]")) return true;
            MatchCollection so = Regex.Matches(dieu, @"\b[A-Z](\.\d+)+|(?<![\w:])\d+(\.\d+)+|Bảng \d+|Phụ lục [A-Z]\b");
            Match ct = Regex.Match(dieu, @"(?<!\+ )CHÚ THÍCH (\d)(, (\d))?");
            string chuThich = "(CHÚ THÍCH|CT) ?[" + ct.Groups[1].Value + ct.Groups[3].Value + "]";
            foreach (Match s in so)
            {
                string x = @"(?<![\w.])" + Regex.Escape(s.Value) + @"(?![\w]|\.\d)";
                if (Regex.IsMatch(than, ct.Success ? x + "[^<]{0,25}" + chuThich + "|" + chuThich + "[^<]{0,12}" + x : x)) return true;
            }
            return so.Count == 0;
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
        static string Dong(string s) { return Dong_(Loc(s)); }
        static string Dong_(string s) { return M(s).Replace("\r\n", "\n").Replace("\n", "<br>"); }
        static string O(string s) { return "<td>" + Dong(s) + "</td>"; }
    }
}
