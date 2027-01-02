// Phép tính 13 hút khói — tách các vùng phải hút thành hệ, mỗi hệ một quạt. File THUẦN. C# 5.
// QCVN 06 D.5: hành lang riêng, phòng riêng. D.1.6: khác nhóm công năng thì riêng ⇒ gara, kho xưởng tách khỏi phòng còn lại, phòng còn lại tách theo PhanLoaiHk.CongNang. Mỗi tầng một hệ là quy ước plugin.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class TachHeHk
    {
        static readonly string[] DUOI = { "HL", "P", "G", "K" };        // cũng là thứ tự hệ trong một tầng

        static int Duoi(VungTd v)
        {
            if (v.Loai >= Hk.LOAI_HANH_LANG) return 0;
            NhomHk n = PhanLoaiHk.Nhom(v.Ten);
            return n == NhomHk.Gara ? 2 : n == NhomHk.Kho ? 3 : 1;
        }

        static readonly Regex DAY = new Regex(@"\b(?:TANG|LAU)(?: DIEN HINH)?[\s(:]*(\d{1,3})((?:\s*(?:[-–—~÷→>,;&+]+|DEN|TOI|VA)\s*(?:(?:TANG|LAU)\s*)?\d{1,3}\b(?!\s*[/:.]))*)");
        /// Dãy tầng trong tên mặt bằng: "TẦNG 3-15", "TẦNG 3 ĐẾN 15" ⇒ 3, 15, trả 13 (số tầng); "TẦNG 2, 4" ⇒ 2, 4, trả 2; không có số tầng ⇒ 0. Số nhỏ hơn số trước (số bản vẽ) thì dừng.
        public static int DayTang(string chu, out int dau, out int cuoi)
        {
            dau = cuoi = 0;
            Match m = DAY.Match(ChuVn.BoDau(chu).ToUpperInvariant());
            if (!m.Success) return 0;
            dau = cuoi = int.Parse(m.Groups[1].Value);
            int dem = 1;
            foreach (Match s in Regex.Matches(m.Groups[2].Value, @"(\D+)(\d+)"))
            {
                int x = int.Parse(s.Groups[2].Value);
                if (x <= cuoi) break;
                dem += Regex.IsMatch(s.Groups[1].Value, "[,;&+]|VA") ? 1 : x - cuoi;
                cuoi = x;
            }
            return dem;
        }

        /// Hệ phòng có phòng chưa rõ công năng đứng cùng phòng rõ, hoặc nhiều phòng chưa rõ khác tên ⇒ câu nhắc D.1.6.
        static string NhacCongNang(List<VungTd> vung)
        {
            List<string> chuaRo = vung.Select(v => v.Ten).Where(t => PhanLoaiHk.CongNang(t).Length == 0).ToList();
            Func<string, string> goc = delegate(string t) { t = PhanLoaiHk.Chuan(t); return t.StartsWith("VUNG", StringComparison.Ordinal) ? t : Regex.Replace(t, @"\d+", "").Trim(); };
            if (chuaRo.Count == 0 || chuaRo.Count == vung.Count && chuaRo.Select(goc).Distinct().Count() < 2) return "";
            return "D.1.6 không cho phòng khác nhóm nguy hiểm cháy theo công năng dùng chung hệ: máy không biết chắc công năng của " + string.Join(", ", chuaRo.Distinct()) + ". Khác nhóm với phòng còn lại thì phải tách hệ riêng.";
        }

        /// "TẦNG 1" ⇒ "T1", "TẦNG HẦM 1" ⇒ "HAM-1"; tầng không có tên ⇒ "T1", hầm "H1".
        static string KyHieu(int tang, Dictionary<int, string> tenTang)
        {
            string s;
            if (tenTang == null || !tenTang.TryGetValue(tang, out s)) s = "";
            s = Regex.Replace(ChuVn.Slug(s).ToUpperInvariant(), "^(MAT-BANG|MB)-", "");
            s = Regex.Replace(Regex.Replace(s, @"TANG-(?=\d)", "T"), "TANG-", "");
            return s.Length > 0 ? s : tang < 0 ? "H" + -tang : "T" + tang;
        }

        /// Chỉ lấy vùng đang bật. Tầng thấp trước; vùng trong hệ xếp trái sang phải rồi dưới lên để kết quả không theo thứ tự vẽ.
        public static List<HeTd> Tach(List<VungTd> vung, Dictionary<int, string> tenTang)
        {
            List<HeTd> kq = new List<HeTd>(); HashSet<string> daDung = new HashSet<string>();
            foreach (IGrouping<int, VungTd> tang in vung.Where(v => v.Bat).GroupBy(v => v.Tang).OrderBy(g => g.Key))
            {
                string goc = KyHieu(tang.Key, tenTang), ky = goc;
                for (int i = 2; !daDung.Add(ky); i++) ky = goc + "." + i;   // hai mặt bằng trùng tên
                bool tach = tang.Where(v => Duoi(v) == 1).Select(v => PhanLoaiHk.CongNang(v.Ten)).Where(s => s.Length > 0).Distinct().Count() > 1; // một công năng thì vẫn là -P
                foreach (IGrouping<string, VungTd> g in tang.GroupBy(v => Duoi(v) + (tach && Duoi(v) == 1 ? PhanLoaiHk.CongNang(v.Ten) : "") + " " + v.Khoi.ToString("000")).OrderBy(g => g.Key, StringComparer.Ordinal))
                {
                    int d = g.Key[0] - '0', k = g.First().Khoi;         // mỗi vùng khói của phòng quá 3.000 m² một hệ
                    string cn = g.Key.Substring(1, g.Key.IndexOf(' ') - 1);
                    HeTd h = new HeTd { Ten = "HK-" + ky + "-" + (cn.Length > 0 ? cn : DUOI[d]) + (k > 0 ? "-K" + k : ""), Tang = tang.Key, HanhLang = d == 0,
                        Vung = g.OrderBy(v => Math.Round(v.V.Bien.Min(p => p[0]), 2)).ThenBy(v => Math.Round(v.V.Bien.Min(p => p[1]), 2)).ToList() };
                    if (d == 1) h.LuuY = NhacCongNang(h.Vung);
                    kq.Add(h);
                }
            }
            return kq;
        }
    }
}
