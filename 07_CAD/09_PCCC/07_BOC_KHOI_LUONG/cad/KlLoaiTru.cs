// Nhận đồ vẽ mẫu nằm trong model để không đếm: bảng ký hiệu và dải nét mẫu layer. File thuần .NET, toạ độ mét.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.KhoiLuong
{
    public static class KlLoaiTru
    {
        class Hang { public DiemKl K; public ChuKl C; public string Ma; public double Trai; }

        static double Trai(ChuKl c) { return c.X - c.W / 2; }
        // cao MỘT dòng: khung của chữ nhiều dòng cao gấp mấy lần, suy lại từ diện tích khung (mỗi chữ cái rộng khoảng 0,6 lần cao)
        static double Cao(ChuKl c) { return c.H <= 0 ? 0.25 : c.W <= 0 ? c.H : Math.Min(c.H, Math.Sqrt(c.W * c.H / (0.6 * c.Chu.Length))); }

        /// Bảng ký hiệu: từ ba ký hiệu thẳng cột, bên phải cùng hàng là tên thiết bị, các tên cũng thẳng mép trái. Trả Handle mọi ký hiệu trong khung bảng.
        /// Nhãn thiết bị trên mặt bằng không bị nhầm vì phải đủ ba câu khác nhau, hai loại thiết bị trở lên, và chữ có cỡ ống gió ("SEAG 400x400") không tính là tên trong bảng.
        public static HashSet<string> BangKyHieu(List<DiemKl> kyHieu, List<ChuKl> chu, NhanDangKl nd)
        {
            HashSet<string> kq = new HashSet<string>();
            List<ChuKl> theoY = chu.Where(c => c.Chu.Trim() != "").OrderBy(c => c.Y).ToList();
            double[] y = theoY.Select(c => c.Y).ToArray();
            double caoLon = theoY.Count > 0 ? theoY.Max(c => Cao(c)) : 0;
            List<Hang> hang = new List<Hang>();
            foreach (DiemKl k in kyHieu)
            {
                double r = Math.Max(1.5 * caoLon, k.H / 2); Hang tot = null;
                int i = Array.BinarySearch(y, k.Y - r); if (i < 0) i = ~i; else while (i > 0 && y[i - 1] == y[i]) i--;
                for (; i < y.Length && y[i] <= k.Y + r; i++)
                {
                    ChuKl c = theoY[i]; double h = Cao(c), xa = Trai(c) - (k.X + k.W / 2);
                    if (xa < -h || xa > 25 * h || Math.Abs(c.Y - k.Y) > Math.Max(1.5 * h, k.H / 2)) continue;
                    // tên dài xuống dòng thành hai chữ thẳng mép: lấy dòng gần tâm ký hiệu hơn
                    if (tot != null && (Trai(c) > tot.Trai + h || (Trai(c) > tot.Trai - h && Math.Abs(c.Y - k.Y) >= Math.Abs(tot.C.Y - k.Y)))) continue;
                    tot = new Hang { K = k, C = c, Trai = Trai(c) };
                }
                int w, g; string ei;
                if (tot == null || nd.CoGio(tot.C.Chu, out w, out g, out ei)) continue;
                tot.Ma = nd.LuatTen(tot.C.Chu);
                if (tot.Ma != "") hang.Add(tot);
            }

            HashSet<Hang> da = new HashSet<Hang>();
            foreach (Hang goc in hang.OrderBy(a => a.K.Y).ToList())
            {
                if (da.Contains(goc)) continue;
                double h = Cao(goc.C); List<Hang> cot = new List<Hang> { goc };
                foreach (Hang a in hang.Where(a => !da.Contains(a) && a.K.Y >= goc.K.Y && a != goc).OrderBy(a => a.K.Y))
                    if (Math.Abs(a.K.X - goc.K.X) <= Math.Max(h, Math.Max(a.K.W, goc.K.W) / 2) && Math.Abs(a.Trai - goc.Trai) <= h && a.K.Y - cot[cot.Count - 1].K.Y <= 30 * h) cot.Add(a);
                foreach (Hang a in cot) da.Add(a);
                if (cot.Count < 3 || cot.Select(a => a.C.Chu.Trim().ToUpperInvariant()).Distinct().Count() < 3 || cot.Select(a => a.Ma).Distinct().Count() < 2) continue;

                double x0 = cot.Min(a => a.K.X - a.K.W / 2), x1 = cot.Max(a => a.C.X + a.C.W / 2), y0 = cot[0].K.Y, y1 = cot[cot.Count - 1].K.Y;
                // hàng đầu, hàng cuối có tên máy không biết: đi tiếp theo các chữ thẳng mép trái
                List<ChuKl> thang = theoY.Where(c => Math.Abs(Trai(c) - goc.Trai) <= h).ToList();
                foreach (ChuKl c in thang) if (c.Y > y1 && c.Y - y1 <= 10 * h) y1 = c.Y;
                for (int i = thang.Count - 1; i >= 0; i--) if (thang[i].Y < y0 && y0 - thang[i].Y <= 10 * h) y0 = thang[i].Y;
                foreach (DiemKl k in kyHieu) if (k.X >= x0 && k.X <= x1 && k.Y >= y0 - 1.5 * h && k.Y <= y1 + 1.5 * h) kq.Add(k.Handle);
            }
            return kq;
        }

        class NetThang { public NetKl N; public double Dau, Cuoi, D, L; }

        /// Dải nét mẫu layer: từ năm nét thẳng song song, mỗi nét một layer. Hai kiểu: (a) ngắn dài gần bằng nhau, thẳng đầu, cách đều;
        /// (b) bộ layer mẫu người dùng dán trong model: nét dài 130–950 m xếp chồng, dài KHÔNG bằng nhau, cách KHÔNG đều nhưng nét ngắn nằm lọt trong tầm nét dài kề bên.
        public static HashSet<string> NetMauLayer(List<NetKl> net)
        {
            HashSet<string> kq = new HashSet<string>();
            foreach (IGrouping<int, NetThang> huong in net.Select(Thang).Where(t => t != null).GroupBy(t => Huong(t.N)))
            {
                List<NetThang> ds = huong.OrderBy(t => t.Dau).ToList();
                for (int i = 0; i < ds.Count; i++)
                {
                    List<NetThang> nhom = new List<NetThang>();
                    for (int j = i; j < ds.Count && ds[j].Dau - ds[i].Dau <= 0.02 * ds[i].L; j++) if (Math.Abs(ds[j].L - ds[i].L) <= 0.02 * ds[i].L) nhom.Add(ds[j]);
                    if (nhom.Count >= 5) CachDeu(nhom.OrderBy(t => t.D).ToList(), kq);
                }
                NetDai(ds.Where(t => t.L >= 50).OrderBy(t => t.D).ToList(), kq);
            }
            return kq;
        }

        static void CachDeu(List<NetThang> ds, HashSet<string> kq)
        {
            for (int i = 0; i + 4 < ds.Count; i++)
            {
                double b = ds[i + 1].D - ds[i].D; int j = i + 1;
                if (b < 1e-4) continue;
                HashSet<string> lop = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ds[i].N.Lop };
                while (j < ds.Count && Math.Abs(ds[j].D - ds[j - 1].D - b) <= 0.05 * b && lop.Add(ds[j].N.Lop)) j++;
                if (j - i >= 5) for (int k = i; k < j; k++) kq.Add(ds[k].N.Handle);
            }
        }

        static void NetDai(List<NetThang> ds, HashSet<string> kq)
        {
            HashSet<NetThang> da = new HashSet<NetThang>();
            foreach (NetThang goc in ds)
            {
                if (da.Contains(goc)) continue;
                List<NetThang> dai = new List<NetThang> { goc }; HashSet<string> lop = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { goc.N.Lop };
                foreach (NetThang t in ds)
                {
                    NetThang cuoi = dai[dai.Count - 1];
                    if (t.D > cuoi.D && t.D - cuoi.D <= 0.35 * Math.Max(t.L, cuoi.L) && Lot(t, cuoi) && lop.Add(t.N.Lop)) dai.Add(t);
                }
                // mạng thật cũng có thể có năm tuyến thẳng song song trong một nhà xưởng; dải mẫu thì dài tới vài trăm mét
                if (dai.Count < 5 || dai.OrderBy(t => t.L).ElementAt(dai.Count / 2).L < 200) continue;
                // nét ống gió của bộ mẫu nằm cách xa hơn; nét xa mà ngắn dưới 200 m thì có thể là ống thật, để lại
                double l = dai.Max(t => t.L);
                foreach (NetThang t in ds)
                    if (t.L >= 200 && !lop.Contains(t.N.Lop) && dai.Any(a => Lot(t, a)) && t.D >= dai[0].D - l && t.D <= dai[dai.Count - 1].D + l) dai.Add(t);
                foreach (NetThang t in dai) { da.Add(t); kq.Add(t.N.Handle); }
            }
        }

        // nét ngắn hơn nằm lọt ít nhất 80 % trong tầm của nét kia
        static bool Lot(NetThang a, NetThang b) { return Math.Min(a.Cuoi, b.Cuoi) - Math.Max(a.Dau, b.Dau) >= 0.8 * Math.Min(a.L, b.L); }

        static int Huong(NetKl n)
        {
            double g = Math.Atan2(n.P[n.P.Length - 1] - n.P[1], n.P[n.P.Length - 2] - n.P[0]) * 180 / Math.PI;
            return ((int)Math.Round(g) + 360) % 180;
        }

        static NetThang Thang(NetKl n)
        {
            if (n.P.Length < 4) return null;
            double dx = n.P[n.P.Length - 2] - n.P[0], dy = n.P[n.P.Length - 1] - n.P[1], l = Math.Sqrt(dx * dx + dy * dy);
            if (l < 1e-6 || Math.Max(n.Dai, l) > 1.001 * l) return null;
            double g = Huong(n) * Math.PI / 180, c = Math.Cos(g), s = Math.Sin(g), a = n.P[0] * c + n.P[1] * s, b = a + dx * c + dy * s;
            return new NetThang { N = n, L = l, Dau = Math.Min(a, b), Cuoi = Math.Max(a, b), D = (n.P[1] + dy / 2) * c - (n.P[0] + dx / 2) * s };
        }
    }
}
