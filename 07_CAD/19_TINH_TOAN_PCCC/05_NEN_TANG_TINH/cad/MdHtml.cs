// Khung tính toán PCCC — markdown → HTML cho nút ? (WebBrowser) và thuyết minh. File THUẦN.
// Hỗ trợ: # .. ####, đoạn, danh sách - / * / 1., trích dẫn >, bảng |..|, khối ```, `mã`, **đậm**, *nghiêng*, liên kết [x](y) giữ chữ, đường kẻ ---.
// id tiêu đề = ChuVn.Slug(chữ tiêu đề); hàng THÂN bảng: id = "r-" + Slug(ô đầu bỏ dấu `) khi ô đầu khác rỗng ⇒ neo nút ? (ThamSo.Neo).
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan
{
    public static class MdHtml
    {
        static readonly Regex R_TIEU_DE = new Regex(@"^(#{1,6})\s+(.*?)\s*#*\s*$");
        static readonly Regex R_DS_SO = new Regex(@"^\s*\d+[.)]\s+(.*)$");
        static readonly Regex R_DS = new Regex(@"^\s*[-*+]\s+(.*)$");
        static readonly Regex R_KE = new Regex(@"^\s*(-{3,}|\*{3,}|_{3,})\s*$");
        static readonly Regex R_TACH_BANG = new Regex(@"^\s*\|?\s*:?-{2,}:?\s*(\|\s*:?-{2,}:?\s*)*\|?\s*$");

        /// Trang HTML đủ (charset utf-8, X-UA-Compatible IE=edge cho WebBrowser, CSS chung).
        public static string Doi(string md, string tieuDe)
        {
            return "<!DOCTYPE html>\n<html lang=\"vi\"><head><meta charset=\"utf-8\"><meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\">"
                + "<title>" + MaHoa(tieuDe ?? "") + "</title><style>" + Css() + "</style></head><body>\n" + DoiThan(md) + "\n</body></html>";
        }

        public static string Css()
        {
            return "body{font-family:'Segoe UI',Arial,sans-serif;font-size:13px;line-height:1.45;margin:16px;color:#111;background:#fff}"
                + "h1{font-size:20px;margin:14px 0 8px}h2{font-size:17px;margin:14px 0 6px;border-bottom:1px solid #ccc}"
                + "h3{font-size:15px;margin:12px 0 4px}h4{font-size:13px;margin:10px 0 4px}"
                + "table{border-collapse:collapse;margin:6px 0 10px;max-width:100%}th,td{border:1px solid #999;padding:3px 6px;vertical-align:top}"
                + "th{background:#e8eef6;text-align:left}tr.dat td{background:#dff3df}tr.canh-bao td{background:#fff4cc}tr.khong-dat td{background:#f9d6d5}"
                + "tr:target td,tr.chon td{outline:2px solid #d33;background:#fff7b3}"
                + "code{font-family:Consolas,monospace;background:#f2f2f2;padding:0 2px}pre{background:#f2f2f2;padding:6px;overflow:auto}"
                + "blockquote{margin:6px 0;padding:2px 10px;border-left:3px solid #aaa;color:#444}"
                + ".nho{color:#555;font-size:11px}.ket-luan{font-size:16px;font-weight:bold;padding:6px;display:inline-block}"
                + ".dat{color:#1a7f1a}.canh-bao{color:#b07800}.khong-dat{color:#c0201a}img{max-width:100%}"
                + "@page{size:A4;margin:15mm 12mm}@media print{body{margin:0;font-size:11px}h2,h3{page-break-after:avoid}"
                + "tr,img{page-break-inside:avoid}table{font-size:10px}}";
        }

        public static string MaHoa(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
        }

        /// Khối từ dòng "## <soMuc>" / "## <soMuc>." / "## <soMuc> " tới trước "## " kế (bỏ qua dòng trong khối ```); không có ⇒ null.
        public static string LayMuc(string md, int soMuc)
        {
            if (md == null) return null;
            string[] dong = md.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            string dau = "## " + soMuc;
            StringBuilder sb = null;
            bool trongMa = false;
            foreach (string d in dong)
            {
                if (d.TrimStart().StartsWith("```")) trongMa = !trongMa;
                bool laH2 = !trongMa && d.StartsWith("## ");
                if (sb != null)
                {
                    if (laH2) break;
                    sb.Append('\n').Append(d);
                    continue;
                }
                if (laH2 && d.StartsWith(dau))
                {
                    string con = d.Substring(dau.Length);
                    if (con.Length == 0 || con[0] == '.' || con[0] == ' ') sb = new StringBuilder(d);
                }
            }
            return sb == null ? null : sb.ToString().TrimEnd();
        }

        /// Chỉ phần thân (nhúng vào thuyết minh / trang trợ giúp).
        public static string DoiThan(string md)
        {
            if (string.IsNullOrEmpty(md)) return "";
            string[] dong = md.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            StringBuilder h = new StringBuilder();
            List<string> doan = new List<string>();
            string ds = null; // "ul" | "ol" đang mở
            HashSet<string> daDung = new HashSet<string>();
            int i = 0;
            while (i < dong.Length)
            {
                string d = dong[i];
                string t = d.Trim();
                if (t.StartsWith("```"))
                {
                    XongDoan(h, doan); ds = DongDs(h, ds);
                    StringBuilder ma = new StringBuilder();
                    i++;
                    while (i < dong.Length && !dong[i].Trim().StartsWith("```")) { ma.Append(MaHoa(dong[i])).Append('\n'); i++; }
                    h.Append("<pre><code>").Append(ma.ToString()).Append("</code></pre>\n");
                    i++;
                    continue;
                }
                if (t.Length == 0) { XongDoan(h, doan); ds = DongDs(h, ds); i++; continue; }
                Match m = R_TIEU_DE.Match(t);
                if (m.Success)
                {
                    XongDoan(h, doan); ds = DongDs(h, ds);
                    int cap = m.Groups[1].Value.Length;
                    string chu = m.Groups[2].Value;
                    string id = Duy(daDung, ChuVn.Slug(chu.Replace("`", "")));
                    h.Append("<h").Append(cap).Append(" id=\"").Append(id).Append("\">").Append(NoiDong(chu)).Append("</h").Append(cap).Append(">\n");
                    i++;
                    continue;
                }
                if (R_KE.IsMatch(t)) { XongDoan(h, doan); ds = DongDs(h, ds); h.Append("<hr>\n"); i++; continue; }
                if (t.StartsWith("|") && i + 1 < dong.Length && R_TACH_BANG.IsMatch(dong[i + 1].Trim()))
                {
                    XongDoan(h, doan); ds = DongDs(h, ds);
                    h.Append("<table>\n<tr>");
                    foreach (string o in TachO(t)) h.Append("<th>").Append(NoiDong(o)).Append("</th>");
                    h.Append("</tr>\n");
                    i += 2;
                    while (i < dong.Length && dong[i].Trim().StartsWith("|"))
                    {
                        List<string> o = TachO(dong[i].Trim());
                        string dau = o.Count > 0 ? o[0].Replace("`", "").Trim() : "";
                        h.Append("<tr");
                        if (dau.Length > 0)
                        {
                            string slug = ChuVn.Slug(dau);
                            if (slug.Length > 0) h.Append(" id=\"").Append(Duy(daDung, "r-" + slug)).Append("\"");
                        }
                        h.Append(">");
                        foreach (string c in o) h.Append("<td>").Append(NoiDong(c)).Append("</td>");
                        h.Append("</tr>\n");
                        i++;
                    }
                    h.Append("</table>\n");
                    continue;
                }
                Match ms = R_DS_SO.Match(d), mg = R_DS.Match(d);
                if (ms.Success || mg.Success)
                {
                    XongDoan(h, doan);
                    string loai = ms.Success ? "ol" : "ul";
                    if (ds != loai) { ds = DongDs(h, ds); h.Append("<").Append(loai).Append(">\n"); ds = loai; }
                    h.Append("<li>").Append(NoiDong((ms.Success ? ms : mg).Groups[1].Value)).Append("</li>\n");
                    i++;
                    continue;
                }
                if (t.StartsWith(">"))
                {
                    XongDoan(h, doan); ds = DongDs(h, ds);
                    h.Append("<blockquote>").Append(NoiDong(t.TrimStart('>').Trim())).Append("</blockquote>\n");
                    i++;
                    continue;
                }
                if (ds != null && (d.StartsWith("  ") || d.StartsWith("\t")))
                {   // dòng nối của mục danh sách: gắn vào <li> cuối
                    string cu = h.ToString();
                    int k = cu.LastIndexOf("</li>", StringComparison.Ordinal);
                    if (k >= 0) { h.Length = k; h.Append(" ").Append(NoiDong(t)).Append("</li>\n"); i++; continue; }
                }
                ds = DongDs(h, ds);
                doan.Add(t);
                i++;
            }
            XongDoan(h, doan);
            DongDs(h, ds);
            return h.ToString();
        }

        static string Duy(HashSet<string> daDung, string id)
        {
            if (id.Length == 0) id = "muc";
            string g = id;
            int k = 2;
            while (!daDung.Add(id)) id = g + "-" + (k++);
            return id;
        }

        static void XongDoan(StringBuilder h, List<string> doan)
        {
            if (doan.Count == 0) return;
            h.Append("<p>");
            for (int i = 0; i < doan.Count; i++) { if (i > 0) h.Append("<br>\n"); h.Append(NoiDong(doan[i])); }
            h.Append("</p>\n");
            doan.Clear();
        }

        static string DongDs(StringBuilder h, string ds)
        {
            if (ds != null) h.Append("</").Append(ds).Append(">\n");
            return null;
        }

        static List<string> TachO(string t)
        {
            string s = t.Trim();
            if (s.StartsWith("|")) s = s.Substring(1);
            if (s.EndsWith("|") && !s.EndsWith("\\|")) s = s.Substring(0, s.Length - 1);
            List<string> o = new List<string>();
            StringBuilder c = new StringBuilder();
            bool trongMa = false;
            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                if (ch == '\\' && i + 1 < s.Length && s[i + 1] == '|') { c.Append('|'); i++; continue; }
                if (ch == '`') trongMa = !trongMa;
                if (ch == '|' && !trongMa) { o.Add(c.ToString().Trim()); c.Length = 0; continue; }
                c.Append(ch);
            }
            o.Add(c.ToString().Trim());
            return o;
        }

        /// Định dạng trong dòng: `mã` (giữ nguyên), **đậm**, *nghiêng*, [chữ](link) ⇒ chữ.
        static string NoiDong(string s)
        {
            StringBuilder h = new StringBuilder();
            string[] phan = s.Split('`');
            for (int i = 0; i < phan.Length; i++)
            {
                bool laMa = i % 2 == 1 && i < phan.Length - 1; // dấu ` lẻ cuối dòng: coi là chữ thường
                if (laMa) { h.Append("<code>").Append(MaHoa(phan[i])).Append("</code>"); continue; }
                string t = MaHoa(i % 2 == 1 ? "`" + phan[i] : phan[i]);
                t = Regex.Replace(t, @"\[([^\]]*)\]\(([^)]*)\)", "$1");
                t = Regex.Replace(t, @"\*\*(.+?)\*\*", "<b>$1</b>");
                t = Regex.Replace(t, @"(?<![\w*])\*(?!\s)(.+?)(?<!\s)\*(?![\w*])", "<i>$1</i>");
                h.Append(t);
            }
            return h.ToString();
        }
    }
}
