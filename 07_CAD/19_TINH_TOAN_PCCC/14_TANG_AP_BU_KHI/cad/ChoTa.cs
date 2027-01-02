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
        public KheTa Khe; public double Xa, A, B, Gia; public bool Dam; public int Ben = -1;  // Ben: phòng chứa trục; -1 = ngoài mọi phòng; Dam: trục đã chốt mà ở tầng này đè tường, cột, cửa hoặc lấn lối đi
        public string Kieu = "";                                        // "hop": hộp kỹ thuật; "trong": góc của chính buồng; "chot": đúng chỗ đã chốt; "ngoai": sát tường phía ngoài nhà; "phong": trong phòng bên
        public double Ngang;                                            // trục lệch so với miệng, dọc tường
        public double[] Tam() { return Khe.Ra(Xa + B / 2, Ngang); }
        public List<double[]> Goc() { return new List<double[]> { Khe.Ra(Xa, Ngang - A / 2), Khe.Ra(Xa, Ngang + A / 2), Khe.Ra(Xa + B, Ngang + A / 2), Khe.Ra(Xa + B, Ngang - A / 2) }; }
    }

    public static class TimChoTa
    {
        public const double BUOC = 0.1, DAY_MAX = 0.45, HO_TUONG = 0.15, XA_HUT = 3, LOI_DI = 1.2; // bước dò dọc tường; tường dày hơn là cột, hai lớp; ranh phòng cách mặt tường tới HO_TUONG vẫn là tựa tường; lam gần miệng hút hơn XA_HUT thì khí bù bị hút thẳng ra (đề xuất)
        public const int CAO_MIENG = 1200; public const double DAN_MAX = 3;  // mm; nét dẫn nhãn dài nhất, m
        const double GIA_TRONG = 2, HO_VAN = 0.35, SAT = 0.05, XA_HOP = 6, MEP = 0.05;   // trục lùi khỏi tường để đủ chỗ vẽ MFD; trục không van thì sát tường; hộp kỹ thuật xa hơn thì thôi; miệng cách đầu tường

        /// Các chỗ rộng "rong" trên tường đặc quanh buồng: cả hai đầu và giữa đều có tường phía sau, không chạm cửa.
        public static List<KheTa> Khe(MatBangMp mb, List<double[]> bien, double rong)
        {
            List<KheTa> kq = new List<KheTa>();
            double chieu = PhongMp.DienTich(bien) < 0 ? -1 : 1;
            Func<int, bool> lom = i =>                                  // góc lõm vào như góc phòng; góc tường nhô ra thì trục chắn lối rẽ
            {
                double[] p = bien[(i + bien.Count - 1) % bien.Count], q = bien[i % bien.Count], r = bien[(i + 1) % bien.Count]; double ax = q[0] - p[0], ay = q[1] - p[1], bx = r[0] - q[0], by = r[1] - q[1];
                return chieu * (ax * by - ay * bx) > 0.5 * Math.Sqrt((ax * ax + ay * ay) * (bx * bx + by * by));
            };
            for (int i = 0; i < bien.Count; i++)
            {
                double[] a = bien[i], b = bien[(i + 1) % bien.Count];
                double dx = b[0] - a[0], dy = b[1] - a[1], dai = Math.Sqrt(dx * dx + dy * dy);
                if (dai < rong + 2 * MEP - 0.01) continue;
                double ux = dx / dai, uy = dy / dai;
                int n = Math.Max(1, (int)Math.Floor((dai - rong - 2 * MEP) / (dai < 3 ? BUOC / 2 : BUOC)) + 1);
                for (int k = 0; k < n; k++)
                {
                    double t = n == 1 ? dai / 2 : rong / 2 + MEP + k * (dai - rong - 2 * MEP) / (n - 1);
                    KheTa s = new KheTa { X = a[0] + ux * t, Y = a[1] + uy * t, Nx = uy * chieu, Ny = -ux * chieu, Bien = Math.Min(lom(i) ? t : 99, lom(i + 1) ? dai - t : 99) };
                    bool dac = true;
                    for (int l = 0; l < DAY_MAX / 0.02 && mb.Vach.TrongTuong(s.X - 0.02 * s.Nx, s.Y - 0.02 * s.Ny, LoaiVach.Tuong); l++) { s.X -= 0.02 * s.Nx; s.Y -= 0.02 * s.Ny; } // ranh vùng vẽ theo mặt ngoài tường: lùi về mặt trong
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
        /// hop: hộp kỹ thuật {x0, y0, x1, y1}; coDinh: trục đã chốt {tim x, tim y, phương cạnh thứ nhất x, y, dài cạnh thứ nhất, cạnh thứ hai}, hai cạnh bằng 0 là chỉ biết tim; ngoai: chỗ này của tường giáp ngoài nhà;
        /// ben(phòng): giá đặt trục trong phòng đó, âm = cấm; ban: hình đã vẽ {x0, y0, x1, y1}; them: giá riêng của chỗ miệng, NaN = cấm; trong: phòng của chính buồng khi được đặt trục vào góc buồng, -1 = không; loiDi: phòng phải giữ lối đi LOI_DI.
        public static ChoTa Truc(MatBangMp mb, List<double[]> bien, double mieng, double a, double b, double nhanh, bool van, List<double[]> hop, double[] coDinh,
            Predicate<KheTa> ngoai, Func<int, double> ben, double giaNgoai, List<double[]> ban, Func<KheTa, double> them, int trong, Predicate<int> loiDi)
        {
            ChoTa tot = null; double rong = Math.Max(mieng, nhanh);
            if (coDinh == null && trong >= 0)                           // góc của chính buồng: lưng trục tựa tường đặc
                for (int x = 0; x < 2; x++)
                    foreach (KheTa s in Khe(mb, bien, x == 0 ? a : b))
                    {
                        ChoTa c = TuaTuong(s, 0.02, 0, x == 0 ? a : b, x == 0 ? b : a, van);
                        if (c.A < nhanh - 1e-6) continue;
                        c.Gia = them(c.Khe) + GIA_TRONG + 0.5 * Math.Min(s.Bien - c.A / 2, 3);
                        if (double.IsNaN(c.Gia) || tot != null && c.Gia >= tot.Gia - 1e-9 || VuongTrong(c, rong, ban) || !Thoat(mb, bien, c.Khe, mieng) || !LoiDi(mb, trong, c.Khe, -0.1, c.Xa + c.B, 0, Math.Max(c.A, rong))) continue;
                        tot = c;
                    }
            foreach (KheTa s in Khe(mb, bien, coDinh != null ? Math.Min(rong, Math.Max(coDinh[4], 0.3)) : rong))
            {
                if (!Thoat(mb, bien, s, mieng)) continue;
                double gia0 = them(s) + 0.1 * Math.Min(s.Bien, 3);      // gần góc phòng cho gọn
                if (coDinh != null)
                {
                    double d = (coDinh[0] - s.X) * s.Nx + (coDinh[1] - s.Y) * s.Ny, ng = -(coDinh[0] - s.X) * s.Ny + (coDinh[1] - s.Y) * s.Nx; bool biet = coDinh[4] > 0, doc = Math.Abs(-coDinh[2] * s.Ny + coDinh[3] * s.Nx) > 0.7;
                    for (int x = 0; x < (biet ? 1 : 2); x++)
                    {
                        double ca = !biet ? x == 0 ? a : b : doc ? coDinh[4] : coDinh[5], cb = !biet ? x == 0 ? b : a : doc ? coDinh[5] : coDinh[4];
                        if (ca < nhanh - 1e-6) continue;        // nhánh không rộng hơn mặt trục
                        ChoTa c = new ChoTa { Khe = s, A = ca, B = cb, Xa = d - cb / 2, Ngang = ng, Kieu = "chot" }; c.Gia = gia0 + Math.Abs(d);
                        if (d < 0)                                      // trục nằm trong chính buồng
                        {
                            double lui = -d - cb / 2;
                            if (trong < 0 || lui < -SAT || lui > 0.35 || double.IsNaN(gia0)) continue;
                            c = TuaTuong(s, lui, ng, ca, cb, van); c.Gia = gia0 + Math.Abs(ng);
                            if (tot != null && c.Gia >= tot.Gia || !LoiDi(mb, trong, c.Khe, -0.1, c.Xa + c.B, 0, Math.Max(c.A, rong))) continue;
                        }
                        else if (double.IsNaN(gia0) || c.Xa < s.Day - 0.02 || c.Xa > XA_HOP || Math.Abs(ng) > Math.Max(0, ca - nhanh) / 2 + SAT || rong > nhanh + 1e-9 && !DuTuong(mb, s, rong) || !Thong(mb, c, bien, ben)) continue;
                        else
                        {
                            double[] q = c.Tam(); c.Ben = mb.PhongTai(q[0], q[1]);
                            c.Dam = !hop.Exists(h => q[0] > h[0] && q[0] < h[2] && q[1] > h[1] && q[1] < h[3]) && (Vuong(c, ban) || !Trong(mb, c) || c.Ben >= 0 && loiDi(c.Ben) && !LoiDi(mb, c.Ben, s, c.Xa, c.Xa + c.B, c.Ngang, c.A));
                        }
                        Chon(ref tot, c);
                    }
                    continue;
                }
                if (double.IsNaN(gia0)) continue;
                foreach (double[] h in hop)
                {
                    double d0 = double.MaxValue, d1 = double.MinValue, n0 = double.MaxValue, n1 = double.MinValue;
                    foreach (double[] p in new double[][] { new double[] { h[0], h[1] }, new double[] { h[2], h[1] }, new double[] { h[2], h[3] }, new double[] { h[0], h[3] } })
                    {
                        double d = (p[0] - s.X) * s.Nx + (p[1] - s.Y) * s.Ny, ng = -(p[0] - s.X) * s.Ny + (p[1] - s.Y) * s.Nx;
                        d0 = Math.Min(d0, d); d1 = Math.Max(d1, d); n0 = Math.Min(n0, ng); n1 = Math.Max(n1, ng);
                    }
                    if (d0 < -SAT || d0 > XA_HOP || n0 > -nhanh / 2 + SAT || n1 < nhanh / 2 - SAT) continue;
                    for (int x = 0; x < 2; x++)
                    {
                        ChoTa c = new ChoTa { Khe = s, A = x == 0 ? a : b, B = x == 0 ? b : a, Kieu = "hop" };
                        double du = (n1 - n0 - c.A) / 2, sau = d1 - d0 - c.B;
                        if (c.A < nhanh - 1e-6 || du < -SAT || sau < -SAT) continue;
                        c.Ngang = Math.Max((n0 + n1) / 2 - Math.Max(0, du), Math.Min((n0 + n1) / 2 + Math.Max(0, du), 0));
                        c.Xa = Math.Max(s.Day + SAT, d0 + Math.Min(Math.Max(0, sau), van ? HO_VAN : SAT));
                        if (c.Xa + c.B > d1 + SAT) c.Xa = d1 - c.B;
                        if (c.Xa < s.Day - 0.02 || Math.Abs(c.Ngang) > Math.Max(0, c.A - nhanh) / 2 + SAT || !Thong(mb, c, bien, ben) || Vuong(c, ban)) continue;
                        c.Gia = gia0 + 0.2 * c.Xa; Chon(ref tot, c);
                    }
                }
                for (int x = 0; x < 2; x++)
                {
                    ChoTa c = new ChoTa { Khe = s, A = x == 0 ? a : b, B = x == 0 ? b : a, Xa = s.Day + (van ? HO_VAN : SAT) };
                    if (c.A < nhanh - 1e-6) continue;
                    double[] q = c.Tam(); c.Ben = mb.PhongTai(q[0], q[1]);
                    double gia = c.Ben >= 0 ? ben(c.Ben) : ngoai(s) ? giaNgoai : -1;
                    c.Gia = gia0 + gia + 0.5 * c.B;
                    if (gia < 0 || tot != null && c.Gia >= tot.Gia - 1e-9 || Vuong(c, ban) || !Trong(mb, c)) continue;
                    if (c.Ben >= 0 && loiDi(c.Ben) && !LoiDi(mb, c.Ben, s, c.Xa, c.Xa + c.B, 0, c.A)) continue;
                    c.Kieu = c.Ben < 0 ? "ngoai" : "phong"; tot = c;
                }
            }
            return tot;
        }

        /// Trục đứng trong chính buồng, lưng cách tường "lui"; miệng ở mặt trục nhìn vào buồng nên Khe là mặt miệng, không phải mặt tường.
        static ChoTa TuaTuong(KheTa s, double lui, double ngang, double a, double b, bool van)
        {
            double l = van ? HO_VAN : SAT; double[] p = s.Ra(-lui - b - l, ngang);
            return new ChoTa { Khe = new KheTa { X = p[0], Y = p[1], Nx = s.Nx, Ny = s.Ny, Bien = s.Bien }, Xa = l, A = a, B = b, Kieu = "trong" };
        }
        static bool VuongTrong(ChoTa c, double rong, List<double[]> ban)
        {
            double n = Math.Max(c.A, rong) / 2; double[] h = Hop(new List<double[]> { c.Khe.Ra(-0.1, -n), c.Khe.Ra(-0.1, n), c.Khe.Ra(c.Xa + c.B, n), c.Khe.Ra(c.Xa + c.B, -n) });
            return ban.Exists(x => De(h, x, 0.05));
        }
        /// Gió ra khỏi miệng trong 0,7 m đầu vẫn ở trong buồng, không đập vào tường, cột.
        static bool Thoat(MatBangMp mb, List<double[]> bien, KheTa s, double mieng)
        {
            foreach (double d in new double[] { -0.25, -0.45, -0.7 }) foreach (double n in new double[] { -0.5, 0, 0.5 }) { double[] p = s.Ra(d, n * mieng); if (mb.Vach.TrongTuong(p[0], p[1], LoaiVach.TatCa) || n == 0 && !PhongMp.TrongDaGiac(bien, p[0], p[1])) return false; }
            return true;
        }
        static bool DuTuong(MatBangMp mb, KheTa s, double rong) { return Day(mb, s, -rong / 2) > 0 && Day(mb, s, rong / 2) > 0; }

        /// Khối d0..d1 (theo hướng của s), rộng "rong" quanh ng, đặt vào phòng i: nằm trọn trong phòng, không chắn cửa, và mọi cửa, mọi đầu phòng vẫn tới được nhau bằng lối thông thuỷ LOI_DI.
        static bool LoiDi(MatBangMp mb, int i, KheTa s, double d0, double d1, double ng, double rong)
        {
            PhongMp p = mb.Phong[i]; const int N = 40; const double NUA = LOI_DI / 2 - 0.03;
            Func<double, double, double> toi = (x, y) =>
            {
                double d = (x - s.X) * s.Nx + (y - s.Y) * s.Ny, n = -(x - s.X) * s.Ny + (y - s.Y) * s.Nx, u = Math.Max(0, Math.Max(d0 - d, d - d1)), w = Math.Max(0, Math.Abs(n - ng) - rong / 2);
                return Math.Sqrt(u * u + w * w);
            };
            for (int a = 0; a <= 4; a++)
                for (int b = 0; b <= 4; b++) { double[] q = s.Ra(d0 + (d1 - d0) * (0.02 + 0.24 * a), ng + rong * (-0.48 + 0.24 * b)); if (!p.Trong(q[0], q[1]) || mb.Vach.TrongTuong(q[0], q[1], LoaiVach.TatCa)) return false; }
            if (nhoPhong != p) { nhoPhong = p; nhoTho.Clear(); }
            double[] tam = s.Ra((d0 + d1) / 2, ng); int gx = (int)Math.Round(tam[0] / BUOC), gy = (int)Math.Round(tam[1] / BUOC), M = 2 * N + 1;
            bool[,] tho = new bool[M, M], mo = new bool[M, M];
            for (int a = 0; a < M; a++)
                for (int b = 0; b < M; b++)
                {
                    int ix = gx + a - N, iy = gy + b - N; long k = (long)ix * 1000003 + iy; bool t; double x = ix * BUOC, y = iy * BUOC;
                    if (!nhoTho.TryGetValue(k, out t)) nhoTho[k] = t = p.Trong(x, y) && p.ToiRanh(x, y) >= NUA;
                    tho[a, b] = t; mo[a, b] = t && toi(x, y) >= NUA;
                }
            List<int[]> dau = new List<int[]>();
            foreach (CuaMp c in mb.Cua.Where(z => (z.A == i || z.B == i) && z.Loai != LoaiVach.Kinh))
            {
                int huong = p.Trong(c.X - c.Uy * 0.5, c.Y + c.Ux * 0.5) ? 1 : -1; double nx = -c.Uy * huong, ny = c.Ux * huong;
                for (double d = 0; d <= Math.Max(0.9, c.Rong); d += 0.1) for (int t = -5; t <= 5; t++) if (toi(c.X + nx * d + c.Ux * c.Rong * t / 10, c.Y + ny * d + c.Uy * c.Rong * t / 10) < 0.05) return false; // chắn ô cửa, cánh mở
                double qx = (c.X + nx * LOI_DI * 0.6) / BUOC - gx + N, qy = (c.Y + ny * LOI_DI * 0.6) / BUOC - gy + N; int[] gan = null; double g = 5.5;
                if (qx < 0 || qy < 0 || qx > M - 1 || qy > M - 1) continue; // cửa ngoài tầm: đã có các đầu phòng ở mép ô xét
                for (int a = 0; a < M; a++) for (int b = 0; b < M; b++) { double r = Math.Sqrt((a - qx) * (a - qx) + (b - qy) * (b - qy)); if (mo[a, b] && r < g) { g = r; gan = new int[] { a, b }; } }
                if (gan == null) return false;
                dau.Add(gan);
            }
            List<int[]> mep = new List<int[]>();
            for (int a = 0; a < M; a++) foreach (int[] q in new int[][] { new int[] { a, 0 }, new int[] { a, M - 1 }, new int[] { 0, a }, new int[] { M - 1, a } }) if (mo[q[0], q[1]]) mep.Add(q);
            if (dau.Count + mep.Count == 0) return true;
            int[] goc = dau.Concat(mep).First(); bool[,] truoc = Loang(tho, goc, M), sau = Loang(mo, goc, M);
            return dau.TrueForAll(q => sau[q[0], q[1]]) && mep.TrueForAll(q => sau[q[0], q[1]] || !truoc[q[0], q[1]]);
        }
        static PhongMp nhoPhong; static readonly Dictionary<long, bool> nhoTho = new Dictionary<long, bool>(); // ô cách ranh phòng đủ nửa lối đi, nhớ theo phòng đang xét
        static bool[,] Loang(bool[,] mo, int[] goc, int M)
        {
            bool[,] kq = new bool[M, M]; Queue<int[]> q = new Queue<int[]>(); q.Enqueue(goc); kq[goc[0], goc[1]] = true;
            while (q.Count > 0)
            {
                int[] c = q.Dequeue();
                foreach (int[] d in new int[][] { new int[] { 1, 0 }, new int[] { -1, 0 }, new int[] { 0, 1 }, new int[] { 0, -1 } })
                {
                    int a = c[0] + d[0], b = c[1] + d[1];
                    if (a < 0 || b < 0 || a >= M || b >= M || !mo[a, b] || kq[a, b]) continue;
                    kq[a, b] = true; q.Enqueue(new int[] { a, b });
                }
            }
            return kq;
        }

        /// Miệng co theo mảng tường: hẹp dần tới 300 mm, cao tới CAO_MIENG, diện tích không dưới dtM, dtN (mm², miệng và nhánh). Nhánh không rộng hơn miệng, không rộng hơn mặt trục (canh: hai cạnh trục, mm); hẹp đi thì cao lên, tới OngTa.CAO_NHANH hoặc cao miệng.
        /// co: {rộng miệng, cao miệng, rộng nhánh, cao nhánh} của chỗ rẻ nhất. Chưa có cỡ miệng (hệ không quạt) thì null.
        public static ChoTa CoMieng(int rm, int cm, int rn, int cn, double dtM, double dtN, int[] canh, Func<double, double, ChoTa> tim, out int[] co)
        {
            ChoTa tot = null; co = null; Func<double, int> tron = x => (int)(Math.Ceiling(x / 50 - 1e-9) * 50);
            if (rm <= 0 || rn <= 0) return null;
            for (int w = rm, i = 0; w >= Math.Min(rm, 300); w = w > 300 ? Math.Max(300, w - 50) : 0, i++)
            {
                int c = i == 0 ? cm : tron(dtM / w);
                if (i > 0 && c > CAO_MIENG) break;
                foreach (int n in canh.Select(x => Math.Min(rn, Math.Min(w, x))).Distinct())
                {
                    int e = n == rn ? cn : tron(dtN / n);
                    if (n < rn && e > Math.Max(OngTa.CAO_NHANH, c)) continue;
                    ChoTa t = tim(w / 1000.0, n / 1000.0);
                    if (t == null) continue;
                    t.Gia += 0.15 * i;
                    if (tot == null || t.Gia < tot.Gia - 1e-9) { tot = t; co = new int[] { w, c, n, e }; }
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
                    double[] p = c.Khe.Ra(c.Xa + c.B * (0.02 + 0.24 * i), c.Ngang + c.A * (-0.48 + 0.24 * j));
                    int o = mb.PhongTai(p[0], p[1]);
                    if (o != c.Ben && !(o < 0 && mb.Phong[c.Ben].ToiRanh(p[0], p[1]) <= 0.25) || mb.Vach.TrongTuong(p[0], p[1], LoaiVach.TatCa)) return false;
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
            co.RemoveAll(s => GanMep(s.X, s.Y, xa, rong / 2) < cachXa || Gan(s, hut) < XA_HUT);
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

        /// Mép tới mép: ds {x, y, nửa bề rộng cửa}; nua: nửa bề rộng cửa đang xét. Không có cửa nào thì 1.000 m.
        public static double GanMep(double x, double y, List<double[]> ds, double nua) { return ds.Select(p => Math.Sqrt((p[0] - x) * (p[0] - x) + (p[1] - y) * (p[1] - y)) - (p.Length > 2 ? p[2] : 0) - nua).DefaultIfEmpty(1000).Min(); }

        public static double[] Hop(List<double[]> p) { return new double[] { p.Min(x => x[0]), p.Min(x => x[1]), p.Max(x => x[0]), p.Max(x => x[1]) }; }
        public static bool De(double[] a, double[] b, double ho) { return a[0] < b[2] + ho && b[0] < a[2] + ho && a[1] < b[3] + ho && b[1] < a[3] + ho; }
        static double Cach(double[] h, double x, double y) { double dx = Math.Max(0, Math.Max(h[0] - x, x - h[2])), dy = Math.Max(0, Math.Max(h[1] - y, y - h[3])); return Math.Sqrt(dx * dx + dy * dy); }

        /// Các cỡ trục thử lần lượt: đúng cỡ đã tính (dẹt quá 2,5:1 thì bắt đầu từ gần vuông), rồi dẹt dần tới 2,5:1, cạnh ngắn từ 300 mm, không giảm tiết diện.
        public static List<int[]> Det(int rong, int cao)
        {
            List<int[]> kq = new List<int[]>(); bool det = Math.Max(rong, cao) > 2.5 * Math.Min(rong, cao);
            if (!det) kq.Add(new int[] { rong, cao });
            for (int n = det ? (int)(Math.Sqrt((double)rong * cao) / 50) * 50 : (Math.Min(rong, cao) - 1) / 50 * 50; n >= 300; n -= 50)
            {
                int d = (int)(Math.Ceiling((double)rong * cao / n / 50 - 1e-9) * 50);
                if (d > 2.5 * n) break;
                kq.Add(new int[] { d, n });
            }
            if (kq.Count == 0) kq.Add(new int[] { rong, cao });
            return kq;
        }

        static bool Cat(double[] d, double[] h)                         // đoạn thẳng {x0, y0, x1, y1} chạm hộp
        {
            double t0 = 0, t1 = 1;
            for (int i = 0; i < 2; i++)
            {
                double a = d[i], v = d[i + 2] - a;
                if (Math.Abs(v) < 1e-9) { if (a < h[i] || a > h[i + 2]) return false; continue; }
                double u = (h[i] - a) / v, w = (h[i + 2] - a) / v; t0 = Math.Max(t0, Math.Min(u, w)); t1 = Math.Min(t1, Math.Max(u, w));
            }
            return t0 <= t1;
        }

        /// Giữa khối chữ w x h đặt quanh hình {x0, y0, x1, y1}, đè ít nhất; phần tử thứ ba: nét dẫn vào mép phải (1) hay mép trái (-1). can: {x0, y0, x1, y1, giá}; giá từ 20 là chữ, kích thước: nét dẫn cũng né.
        /// net: nét của bản vẽ {x0, y0, x1, y1, giá}; cho: giá riêng của chỗ đặt (trong nhà, ngoài nhà); trongHinh: đặt ngay trong hình.
        public static double[] Nhan(double[] hinh, double w, double h, double cao, bool trongHinh, List<double[]> can, List<double[]> net, Func<double, double, double> cho)
        {
            double cx = (hinh[0] + hinh[2]) / 2, cy = (hinh[1] + hinh[3]) / 2, hx = (hinh[2] - hinh[0]) / 2, hy = (hinh[3] - hinh[1]) / 2, it = double.MaxValue;
            List<double[]> ds = new List<double[]>();
            if (trongHinh)
                foreach (double v in new double[] { 0, 0.3, -0.3, 0.6, -0.6, 0.85, -0.85 }) foreach (double u in new double[] { 0, 0.4, -0.4, 0.8, -0.8 }) ds.Add(new double[] { cx + u * Math.Max(0, hx - w / 2), cy + v * Math.Max(0, hy - h / 2), 1 });
            else
            {
                double rx = Math.Max(hx, DAN_MAX) + w / 2, ry = Math.Max(hy, DAN_MAX) + h;
                for (double y = -ry; y <= ry; y += cao) for (double x = -rx; x <= rx; x += cao) ds.Add(new double[] { cx + x, cy + y, 1 });
            }
            double[] tot = ds[0], vung = { cx - DAN_MAX - hx - w, cy - DAN_MAX - hy - h, cx + DAN_MAX + hx + w, cy + DAN_MAX + hy + h };
            can = can.FindAll(c => De(c, vung, 0)); net = net.FindAll(c => Cat(c, vung)); List<double[]> neDan = can.FindAll(c => c[4] >= 20 && !(cx > c[0] && cx < c[2] && cy > c[1] && cy < c[3]));
            foreach (double[] k in ds)
            {
                double[] o = { k[0] - w / 2, k[1] - h / 2, k[0] + w / 2, k[1] + h / 2 }; double gia = 0, dai = 0;
                if (!trongHinh)
                {
                    if (De(o, hinh, 0.3 * cao)) continue;
                    double re = double.MaxValue;
                    foreach (int dau in new int[] { -1, 1 })
                    {
                        double x1 = k[0] + dau * w / 2; double[] d = { cx, cy, x1, o[1] }; dai = Math.Sqrt((x1 - cx) * (x1 - cx) + (o[1] - cy) * (o[1] - cy));
                        double g = dai + (dai > DAN_MAX ? 40 : 0) + (Cat(d, new double[] { o[0] + 0.1, o[1] + 0.1, o[2] - 0.1, o[3] - 0.1 }) ? 10 : 0);
                        foreach (double[] c in neDan) if (Cat(d, c)) g += 6;
                        if (g < re) { re = g; k[2] = dau; }
                    }
                    gia = re;
                }
                else gia = 0.5 * (Math.Abs(k[0] - cx) + Math.Abs(k[1] - cy));
                foreach (double[] c in can) if (De(o, c, 0.03)) gia += c[4];
                if (gia >= it) continue;
                gia += Math.Min(40, net.Sum(c => Cat(c, o) ? c[4] : 0)) + cho(k[0], k[1]);
                if (gia < it - 1e-9) { it = gia; tot = k; }
            }
            return tot;
        }
    }
}
