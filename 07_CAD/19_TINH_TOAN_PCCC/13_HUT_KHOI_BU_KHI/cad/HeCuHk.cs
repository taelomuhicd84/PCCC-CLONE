// Phép tính 13 hút khói — lượt tự động nhận lại hệ cũ trên bản vẽ theo CHỖ, không theo tên: copy mặt bằng thì hai hệ trùng tên, quét một phần thì số tầng máy đánh đổi. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.HutKhoi
{
    /// Quạt, miệng hoặc tim ống mang dấu của một hệ. Cho = Tang của mặt bằng chứa nó; Xa: m, từ cửa sổ quét tới nó khi nằm ngoài.
    public class DauHk { public string Ten = ""; public bool Quat, Mieng; public int Cho = HeCuHk.NGOAI; public double Xa; public double[] P; }
    /// Phần của hệ Cu nằm ở mặt bằng Cho phải mang tên Moi.
    public class DoiTenHk { public string Cu, Moi; public int Cho; }

    public static class HeCuHk
    {
        public const int NGOAI = int.MinValue;                          // không thuộc mặt bằng nào của lượt này
        const double GAN = 15;                                          // m, quy ước: quạt ngoài cửa sổ xa hơn thế là của bản khác
        static readonly Regex TU_DONG = new Regex(@"^HK-.+-(HL|P|G|K|KG|TM|AN|HOC|TL)(-K\d+)?(-\d+)?$"); // -K1: vùng khói của phòng quá 3.000 m². tên của TachHeHk; tên khác là hệ người dùng bấm tay

        static readonly Regex KHOI = new Regex(@"-K(\d+)(?=(-\d+)?$)");
        static string Duoi(string ten) { return TU_DONG.Match(ten).Groups[1].Value; }
        /// Tên do lượt tự động đặt; tên khác là hệ người dùng bấm tay.
        public static bool LaMay(string ten) { return TU_DONG.IsMatch(ten); }

        class Ban
        {
            public string Ten; public int Cho; public List<DauHk> Dau; public HeTd He;
            public bool Lem;                                            // còn nét ở ngoài mà không phải bản sao: cửa sổ cắt ngang mặt bằng của nó, có thể là mặt bằng bên
            static bool Nam(HeTd t, DauHk d) { return t.Vung.Exists(v => DungTuyenHk.TrongVung(v.V, d.P[0], d.P[1])); }
            public int Trong(HeTd t) { return Dau.Count(d => !d.Quat && Nam(t, d)); }
            public bool CoMieng(HeTd t) { return Dau.Exists(d => d.Mieng && Nam(t, d)); }
        }

        /// Đặt lại HeTd.Ten: mặt bằng đã có hệ cùng loại thì dùng đúng tên đó, còn lại lấy tên trống. Trả các phần phải đổi tên trước khi làm. thua: hệ cũ ở các mặt bằng này mà lượt này không còn (tên sau khi đổi).
        public static List<DoiTenHk> Gan(List<HeTd> ds, List<DauHk> dau, out List<string> thua)
        {
            List<Ban> ban = new List<Ban>(); HashSet<string> coNgoai = new HashSet<string>();
            foreach (IGrouping<string, DauHk> g in dau.Where(d => TU_DONG.IsMatch(d.Ten)).GroupBy(d => d.Ten).OrderBy(g => g.Key, StringComparer.Ordinal))
            {
                bool coMieng = g.Any(d => d.Mieng);                     // chỗ của hệ là chỗ có miệng: quạt kéo đi xa thì cả ống ra quạt cũng nằm ngoài cửa sổ hoặc ở mặt bằng bên
                HashSet<int> net = new HashSet<int>(g.Where(d => coMieng ? d.Mieng : !d.Quat).Select(d => d.Cho)), quat = new HashSet<int>(g.Where(d => d.Quat).Select(d => d.Cho));
                bool quatLe = net.Any(c => !quat.Contains(c));          // còn chỗ có miệng mà thiếu quạt: quạt đứng một mình ở mặt bằng bên là của chỗ đó
                List<int> nha = net.Union(quatLe ? new int[0] : quat.AsEnumerable()).OrderBy(c => c).ToList();
                if (nha.Remove(NGOAI) && quat.Contains(NGOAI) && (quat.Count > 1 || g.Where(d => d.Quat).Min(d => d.Xa) > GAN)) coNgoai.Add(g.Key);
                foreach (int c in nha) ban.Add(new Ban { Ten = g.Key, Cho = c, Dau = g.Where(d => d.Cho == c).ToList(), Lem = net.Contains(NGOAI) && !coNgoai.Contains(g.Key) });
            }
            // Lần lượt: cùng loại và nằm trong vùng; phòng đổi loại (đổi tên phòng, tách hay nhập nhóm công năng) mà miệng cũ nằm trong vùng thì giữ hệ cũ, kể cả tên; cùng loại mà vùng đã đổi chỗ
            foreach (Func<Ban, HeTd, bool> hop in new Func<Ban, HeTd, bool>[] {
                (x, t) => Duoi(x.Ten) == Duoi(t.Ten) && x.Trong(t) > 0,
                (x, t) => Duoi(x.Ten) != "HL" && Duoi(t.Ten) != "HL" && x.CoMieng(t),
                (x, t) => Duoi(x.Ten) == Duoi(t.Ten) && !x.Lem })
                foreach (HeTd t in ds.Where(x => !ban.Exists(b => b.He == x)))
                {
                    Ban b = ban.Where(x => x.He == null && x.Cho == t.Tang && hop(x, t)).OrderByDescending(x => x.Trong(t)).ThenBy(x => x.Ten == t.Ten ? 0 : 1).FirstOrDefault();
                    if (b != null) { b.He = t; t.Lem = b.Lem; }
                }
            ban.RemoveAll(b => b.Lem && b.He == null);

            HashSet<string> daCo = new HashSet<string>(dau.Select(d => d.Ten));
            Func<string, string> trong = delegate(string ten)
            {
                string s = ten;
                for (int i = 2; !daCo.Add(s); i++) s = ten + "-" + i;
                return s;
            };
            List<Ban> giu = ban.Where(b => !coNgoai.Contains(b.Ten)).GroupBy(b => b.Ten).Select(g => g.OrderBy(b => b.He == null ? 2 : b.He.Ten == b.Ten ? 0 : 1).First()).ToList();
            List<DoiTenHk> doi = new List<DoiTenHk>(); thua = new List<string>();
            foreach (Ban b in giu) if (b.He != null) b.He.Ten = b.Ten;
            Func<HeTd, int> khoi = t => t.Vung.Count > 0 && t.Vung[0].Khoi > 0 && KHOI.IsMatch(t.Ten) ? int.Parse(KHOI.Match(t.Ten).Groups[1].Value) : 0; // số vùng khói trong tên hệ
            HashSet<string> daKhoi = new HashSet<string>(giu.Where(b => b.He != null).Select(b => b.He.Tang + "|" + khoi(b.He)));
            foreach (HeTd t in ds.Where(x => !giu.Exists(b => b.He == x)))
            {
                int kh = khoi(t);                                       // vùng khói mới mà số đó hệ cũ cùng tầng đang giữ: lấy số kế
                while (kh > 0 && !daKhoi.Add(t.Tang + "|" + kh)) kh++;
                if (kh > 0) t.Ten = KHOI.Replace(t.Ten, "-K" + kh);
                t.Ten = trong(t.Ten);
                Ban b = ban.Find(x => x.He == t);
                if (b != null) doi.Add(new DoiTenHk { Cu = b.Ten, Cho = b.Cho, Moi = t.Ten });
            }
            foreach (Ban b in ban.Where(x => x.He == null))
            {
                string ten = b.Ten;
                if (!giu.Contains(b)) doi.Add(new DoiTenHk { Cu = b.Ten, Cho = b.Cho, Moi = ten = trong(ten) });
                thua.Add(ten);
            }
            foreach (HeTd t in ds)                                      // "VÙNG KHÓI K3" trên mặt bằng phải khớp "-K3" của hệ
            {
                int kh = khoi(t);
                if (kh == 0 || kh == t.Vung[0].Khoi) continue;
                VungTd v = t.Vung[0]; ThamSo o = Hk.Tim(v.V.Ts, "HK_VTEN");
                v.Ten = Regex.Replace(v.Ten, @" K\d+$", "") + " K" + kh; v.Khoi = kh;
                o.GiaTriMacDinh = v.Ten; if (o.Nguon != NguonSo.Nhap) o.GiaTri = v.Ten;
            }
            return doi;
        }
    }
}
