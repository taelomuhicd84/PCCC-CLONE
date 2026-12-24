// Phép tính 13 hút khói — tách các vùng phải hút thành hệ, mỗi hệ một quạt. File THUẦN. C# 5.
// QCVN 06 D.5: hành lang riêng, phòng riêng. D.1.6: khác nhóm công năng thì riêng ⇒ gara, kho xưởng tách khỏi phòng còn lại. Mỗi tầng một hệ là quy ước plugin.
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
                foreach (IGrouping<int, VungTd> g in tang.GroupBy(v => Duoi(v)).OrderBy(g => g.Key))
                    kq.Add(new HeTd { Ten = "HK-" + ky + "-" + DUOI[g.Key], Tang = tang.Key, HanhLang = g.Key == 0,
                        Vung = g.OrderBy(v => Math.Round(v.V.Bien.Min(p => p[0]), 2)).ThenBy(v => Math.Round(v.V.Bien.Min(p => p[1]), 2)).ToList() });
            }
            return kq;
        }
    }
}
