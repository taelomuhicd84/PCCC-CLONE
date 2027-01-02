// Phép tính 14 tăng áp – bù khí — chọn chỗ trên mặt bằng: miệng, trục đứng, nhánh, van xả áp, lam bù khí, nhãn. File THUẦN. C# 5.
// Mét, hệ cục bộ của MatBangMp. Mọi kích thước ở đây là quy ước plugin (đề xuất), trừ khoảng cách D.13 do nơi gọi đưa vào.
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC.TinhToan.TangAp
{
    /// Một chỗ trên mảng tường đặc của buồng: X, Y giữa chỗ đó ở mặt trong; (Nx, Ny) hướng ra khỏi buồng; Day: bề dày tường.
    public class KheTa
    {
        public double X, Y, Nx, Ny, Day, Bien;                          // Bien: tới đầu gần hơn của cạnh tường
        public double[] Ra(double doc, double ngang) { return new double[] { X + Nx * doc - Ny * ngang, Y + Ny * doc + Nx * ngang }; }
    }

    /// Miệng + trục đứng của một buồng. Xa: từ mặt trong tường tới mặt gần của trục; A: cạnh trục dọc tường, B: cạnh vuông góc tường.
    public class ChoTa
    {
        public KheTa Khe; public double Xa, A, B, Gia; public int Ben = -1;  // Ben: phòng chứa trục; -1 = ngoài mọi phòng
        public string Kieu = "";                                        // "hop": hộp kỹ thuật; "ngoai": sát tường phía ngoài nhà; "phong": trong phòng bên
        public double Ngang;                                            // trục lệch so với miệng, dọc tường
        public double[] Tam() { return Khe.Ra(Xa + B / 2, Ngang); }
        public List<double[]> Goc() { return new List<double[]> { Khe.Ra(Xa, Ngang - A / 2), Khe.Ra(Xa, Ngang + A / 2), Khe.Ra(Xa + B, Ngang + A / 2), Khe.Ra(Xa + B, Ngang - A / 2) }; }
    }

    public static class TimChoTa
    {
        public const double BUOC = 0.1, DAY_MAX = 0.45, HO_TUONG = 0.15, XA_HUT = 3; // bước dò dọc tường; tường dày hơn là cột, hai lớp; ranh phòng cách mặt tường tới HO_TUONG vẫn là tựa tường; lam gần miệng hút hơn XA_HUT thì khí bù bị hút thẳng ra (đề xuất)
        const double HO_VAN = 0.35, SAT = 0.05, XA_HOP = 6, MEP = 0.1;   // trục lùi khỏi tường để đủ chỗ vẽ MFD; trục không van thì sát tường; hộp kỹ thuật xa hơn thì thôi; miệng cách đầu tường

        /// Các chỗ rộng "rong" trên tường đặc quanh buồng: cả hai đầu và giữa đều có tường phía sau, không chạm cửa.
        public static List<KheTa> Khe(MatBangMp mb, List<double[]> bien, double rong)
        {
            List<KheTa> kq = new List<KheTa>();
            double chieu = PhongMp.DienTich(bien) < 0 ? -1 : 1;
            for (int i = 0; i < bien.Count; i++)
            {
                double[] a = bien[i], b = bien[(i + 1) % bien.Count];
                double dx = b[0] - a[0], dy = b[1] - a[1], dai = Math.Sqrt(dx * dx + dy * dy);
                if (dai < rong + 2 * MEP) continue;
                double ux = dx / dai, uy = dy / dai;
                int n = Math.Max(1, (int)Math.Floor((dai - rong - 2 * MEP) / BUOC) + 1);
                for (int k = 0; k < n; k++)
                {
                    double t = n == 1 ? dai / 2 : rong / 2 + MEP + k * (dai - rong - 2 * MEP) / (n - 1);
                    KheTa s = new KheTa { X = a[0] + ux * t, Y = a[1] + uy * t, Nx = uy * chieu, Ny = -ux * chieu, Bien = Math.Min(t, dai - t) };
                    bool dac = true;
                    foreach (double ng in new double[] { 0, -rong / 2, rong / 2, -rong / 4, rong / 4 })
                    {
                        double d = Day(mb, s, ng);
                        if (d <= 0) { dac = false; break; }
                        s.Day = Math.Max(s.Day, d);
                    }
                    if (!dac || s.Day > DAY_MAX) continue;
                    if (mb.Cua.Exists(delegate(CuaMp c)
                    {
                        if (Math.Abs(c.Ux * s.Nx + c.Uy * s.Ny) > 0.5) return false; // cửa của tường vuông góc
                        double doc = (c.X - s.X) * s.Nx + (c.Y - s.Y) * s.Ny, ngang = Math.Abs((c.X - s.X) * ux + (c.Y - s.Y) * uy);
                        return doc > -0.3 && doc < s.Day + 0.3 && ngang < (c.Rong + rong) / 2;
                    })) continue;
                    kq.Add(s);
                }
            }
            return kq;
        }

        /// Mặt xa của tường ngay sau ranh, m; 0 = không có tường.
        static double Day(MatBangMp mb, KheTa s, double ngang)
        {
            double day = 0;
            for (double d = 0.01; d <= DAY_MAX + 0.1 && (day > 0 ? d - day <= 0.06 : d <= HO_TUONG); d += 0.02)
            {
                double[] p = s.Ra(d, ngang);
                if (mb.Vach.TrongTuong(p[0], p[1], LoaiVach.Tuong)) day = d;
            }
            return day > 0 ? day + 0.01 : 0;
        }

        /// Chỗ rẻ nhất cho miệng rộng "mieng" và trục a x b (b vuông góc tường, có thử xoay). null = không có chỗ nào chắc.
        /// hop: hộp kỹ thuật {x0, y0, x1, y1}; coDinh: trục của tầng dưới, chỉ được dùng đúng chỗ đó; ngoai: chỗ này của tường giáp ngoài nhà; ben(phòng): giá đặt trục trong phòng đó, âm = cấm; ban: hình đã vẽ {x0, y0, x1, y1}; them: giá riêng của chỗ miệng (xa miệng hút...).
        public static ChoTa Truc(MatBangMp mb, List<double[]> bien, double mieng, double a, double b, double nhanh, bool van, List<double[]> hop, double[] coDinh,
            Predicate<KheTa> ngoai, Func<int, double> ben, double giaNgoai, List<double[]> ban, Func<KheTa, double> them)
        {
            ChoTa tot = null;
            foreach (KheTa s in Khe(mb, bien, Math.Max(mieng, nhanh)))
            {
                double gia0 = them(s) + 0.1 * Math.Min(s.Bien, 3);      // gần góc phòng cho gọn
                foreach (double[] h in coDinh != null ? new List<double[]> { coDinh } : hop)
                {
                    double d0 = double.MaxValue, d1 = double.MinValue, n0 = double.MaxValue, n1 = double.MinValue;
                    foreach (double[] p in new double[][] { new double[] { h[0], h[1] }, new double[] { h[2], h[1] }, new double[] { h[2], h[3] }, new double[] { h[0], h[3] } })
                    {
                        double d = (p[0] - s.X) * s.Nx + (p[1] - s.Y) * s.Ny, ng = -(p[0] - s.X) * s.Ny + (p[1] - s.Y) * s.Nx;
                        d0 = Math.Min(d0, d); d1 = Math.Max(d1, d); n0 = Math.Min(n0, ng); n1 = Math.Max(n1, ng);
                    }
                    double nua = coDinh != null ? Math.Min(nhanh, n1 - n0) / 2 : nhanh / 2; // trục hẹp hơn nhánh: nhánh loe ra, tim trục vẫn trùng tim miệng
                    if (d0 < -SAT || d0 > XA_HOP || n0 > -nua + SAT || n1 < nua - SAT) continue;
                    for (int x = 0; x < 2; x++)
                    {
                        ChoTa c = new ChoTa { Khe = s, A = x == 0 ? a : b, B = x == 0 ? b : a, Kieu = "hop" };
                        if (coDinh != null) { c.A = n1 - n0; c.B = d1 - d0; c.Ngang = (n0 + n1) / 2; c.Xa = d0; }
                        else
                        {
                            double du = (n1 - n0 - c.A) / 2, sau = d1 - d0 - c.B;
                            if (du < -SAT || sau < -SAT) continue;
                            c.Ngang = Math.Max((n0 + n1) / 2 - Math.Max(0, du), Math.Min((n0 + n1) / 2 + Math.Max(0, du), 0));
                            c.Xa = Math.Max(s.Day + SAT, d0 + Math.Min(Math.Max(0, sau), van ? HO_VAN : SAT));
                            if (c.Xa + c.B > d1 + SAT) c.Xa = d1 - c.B;
                        }
                        if (c.Xa < s.Day - 0.02 || Math.Abs(c.Ngang) > Math.Max(0, c.A - nhanh) / 2 + SAT || !Thong(mb, c, bien, ben) || coDinh == null && Vuong(c, ban)) continue;
                        c.Gia = gia0 + c.Xa; Chon(ref tot, c);
                    }
                }
                if (coDinh != null) continue;
                for (int x = 0; x < 2; x++)
                {
                    ChoTa c = new ChoTa { Khe = s, A = x == 0 ? a : b, B = x == 0 ? b : a, Xa = s.Day + (van ? HO_VAN : SAT) };
                    double[] q = c.Tam(); c.Ben = mb.PhongTai(q[0], q[1]);
                    double gia = c.Ben >= 0 ? ben(c.Ben) : ngoai(s) ? giaNgoai : -1;
                    if (gia < 0 || Vuong(c, ban)) continue;
                    if (!Trong(mb, c)) continue;
                    c.Kieu = c.Ben < 0 ? "ngoai" : "phong"; c.Gia = gia0 + gia + 0.5 * c.B; Chon(ref tot, c);
                }
            }
            return tot;
        }
        static void Chon(ref ChoTa tot, ChoTa c) { if (tot == null || c.Gia < tot.Gia - 1e-9) tot = c; }

        /// Nhánh từ tường tới trục không chạy qua chính buồng đó, buồng cấm, tường thứ ba trở đi.
        static bool Thong(MatBangMp mb, ChoTa c, List<double[]> bien, Func<int, double> ben)
        {
            int tuong = 0; bool truoc = true;
            for (double d = c.Khe.Day + 0.05; d < c.Xa; d += 0.05)
            {
                double[] p = c.Khe.Ra(d, 0); bool t = mb.Vach.TrongTuong(p[0], p[1], LoaiVach.Tuong);
                if (t && !truoc && ++tuong > 1) return false;
                truoc = t;
                int i = mb.PhongTai(p[0], p[1]);
                if (i >= 0 && (ben(i) < 0 && !mb.Phong[i].HanhLang || PhongMp.TrongDaGiac(bien, p[0], p[1]))) return false;
            }
            return true;
        }

        /// Trục đứng trọn trong phòng bên (hoặc ngoài nhà), không đè tường, cột, không chắn cửa.
        static bool Trong(MatBangMp mb, ChoTa c)
        {
            for (int i = 0; i <= 4; i++)
                for (int j = 0; j <= 4; j++)
                {
                    double[] p = c.Khe.Ra(c.Xa + c.B * (0.02 + 0.24 * i), c.A * (-0.48 + 0.24 * j));
                    if (mb.PhongTai(p[0], p[1]) != c.Ben || mb.Vach.TrongTuong(p[0], p[1], LoaiVach.TatCa)) return false;
                }
            double[] h = Hop(c.Goc());
            return !mb.Cua.Exists(x => x.Loai != LoaiVach.Kinh && Cach(h, x.X, x.Y) < Math.Max(0.9, x.Rong / 2 + 0.3)); // chừa chỗ cánh mở, lối đi
        }
        static bool Vuong(ChoTa c, List<double[]> ban) { double[] h = Hop(c.Goc()); return ban.Exists(x => De(h, x, 0.05)); }

        /// Chỗ van xả áp: tường buồng đệm sang ngoài nhà trước, rồi phòng bên rẻ nhất, xa miệng cấp. null = không có.
        public static KheTa XaAp(MatBangMp mb, List<double[]> bien, double rong, Predicate<KheTa> ngoai, Func<int, double> ben, List<double[]> ban, double[] mieng, out int phong)
        {
            KheTa tot = null; double g = double.MaxValue; phong = -1;
            foreach (KheTa s in Khe(mb, bien, rong))
            {
                double[] q = s.Ra(s.Day + 0.3, 0); int i = mb.PhongTai(q[0], q[1]);
                double gia = i >= 0 ? ben(i) : ngoai(s) ? 0 : -1;
                if (gia < 0 || ban.Exists(x => De(Hop(new List<double[]> { s.Ra(-0.3, -rong / 2), s.Ra(s.Day + 0.6, rong / 2), s.Ra(-0.3, rong / 2), s.Ra(s.Day + 0.6, -rong / 2) }), x, 0))) continue;
                gia += 3 - Math.Min(3, Math.Sqrt((s.X - mieng[0]) * (s.X - mieng[0]) + (s.Y - mieng[1]) * (s.Y - mieng[1])));
                if (gia < g - 1e-9) { g = gia; tot = s; phong = i; }
            }
            return tot;
        }

        /// Lam bù khí: n lam rộng "rong" trên tường ngoài, lam đầu xa miệng hút gần nhất nhất có thể, cách cửa xả khói từ cachXa, cách miệng hút từ XA_HUT. Trả null khi không đủ chỗ cho n lam.
        public static List<KheTa> Lam(MatBangMp mb, List<double[]> bien, double rong, int n, Predicate<KheTa> ngoai, List<double[]> hut, List<double[]> xa, double cachXa, List<double[]> ban)
        {
            List<KheTa> kq = new List<KheTa>(), co = Khe(mb, bien, rong).FindAll(s => ngoai(s) && !ban.Exists(x => De(Hop(new List<double[]> { s.Ra(-0.1, -rong / 2), s.Ra(s.Day + 0.8, rong / 2), s.Ra(-0.1, rong / 2), s.Ra(s.Day + 0.8, -rong / 2) }), x, 0)));
            co.RemoveAll(s => Gan(s, xa) < cachXa || Gan(s, hut) < XA_HUT);
            foreach (KheTa s in co.OrderByDescending(x => Math.Round(Gan(x, hut), 2)).ThenByDescending(x => Math.Round(x.Bien, 1)))
            {
                if (kq.Exists(x => Math.Sqrt((x.X - s.X) * (x.X - s.X) + (x.Y - s.Y) * (x.Y - s.Y)) < rong + 0.3)) continue;
                kq.Add(s);
                if (kq.Count == n) return kq;
            }
            return null;
        }
        /// Khoảng cách trên mặt bằng tới điểm gần nhất; không có điểm nào thì 1.000 m.
        public static double Gan(KheTa s, List<double[]> ds) { return ds.Select(p => Math.Sqrt((p[0] - s.X) * (p[0] - s.X) + (p[1] - s.Y) * (p[1] - s.Y))).DefaultIfEmpty(1000).Min(); }

        public static double[] Hop(List<double[]> p) { return new double[] { p.Min(x => x[0]), p.Min(x => x[1]), p.Max(x => x[0]), p.Max(x => x[1]) }; }
        public static bool De(double[] a, double[] b, double ho) { return a[0] < b[2] + ho && b[0] < a[2] + ho && a[1] < b[3] + ho && b[1] < a[3] + ho; }
        static double Cach(double[] h, double x, double y) { double dx = Math.Max(0, Math.Max(h[0] - x, x - h[2])), dy = Math.Max(0, Math.Max(h[1] - y, y - h[3])); return Math.Sqrt(dx * dx + dy * dy); }

        /// Giữa khối chữ w x h đặt quanh hình {x0, y0, x1, y1}, đè ít nhất. can: {x0, y0, x1, y1, giá}. trongHinh: đặt ngay trong hình.
        public static double[] Nhan(double[] hinh, double w, double h, double cao, bool trongHinh, List<double[]> can)
        {
            double cx = (hinh[0] + hinh[2]) / 2, cy = (hinh[1] + hinh[3]) / 2, hx = (hinh[2] - hinh[0]) / 2, hy = (hinh[3] - hinh[1]) / 2, it = double.MaxValue;
            List<double[]> cho = new List<double[]>();
            if (trongHinh)
                foreach (double v in new double[] { 0, 0.3, -0.3, 0.6, -0.6, 0.85, -0.85 }) foreach (double u in new double[] { 0, 0.4, -0.4, 0.8, -0.8 }) cho.Add(new double[] { cx + u * Math.Max(0, hx - w / 2), cy + v * Math.Max(0, hy - h / 2) });
            else
                for (int i = 0; i < 16; i++)
                {
                    double r = (1.2 + 1.5 * i) * cao;
                    foreach (double j in new double[] { 0.9, -0.9, 0, 0.45, -0.45 }) foreach (int p in new int[] { 1, -1 }) cho.Add(new double[] { cx + j * (hx + w / 2 + r / 2), cy + p * (hy + r + h / 2) });
                    foreach (int p in new int[] { 1, -1 }) foreach (double j in new double[] { 0, 0.7, -0.7 }) cho.Add(new double[] { cx + p * (hx + r + w / 2), cy + j * (hy + h / 2) });
                }
            double[] tot = cho[0];
            for (int k = 0; k < cho.Count; k++)
            {
                double[] o = { cho[k][0] - w / 2, cho[k][1] - h / 2, cho[k][0] + w / 2, cho[k][1] + h / 2 };
                double gia = k * 0.01;
                foreach (double[] c in can) if (De(o, c, 0.03)) gia += c[4];
                if (gia < it - 1e-9) { it = gia; tot = cho[k]; }
            }
            return tot;
        }
    }
}
