// Rải thiết bị theo lưới trong vùng (thao tác "rai", lệnh PCCC_RAI) và đi tuyến ống/dây qua các điểm (thao tác "tuyen").
// Không chứa trị số quy chuẩn: bước rải do người gọi đưa vào, hoặc đọc theo mã thiết bị từ 03_DU_LIEU/khoang_cach_rai.json (07_CAD/02_LUAT_VE/LUAT.md chỉ nơi tra).
// Cách vẽ theo bản mẫu của người dùng: 07_CAD/01_TRI_THUC_VE/mau/mau-ban-ve-pccc.md.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using RX = System.Text.RegularExpressions;
using System.Text;
using System.Web.Script.Serialization;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string LAYER_KT_RAI = "PCCC_KT"; // chuỗi kích thước định vị thiết bị
        const string LAYER_NHAN = "PCCC_NHAN"; // chữ DN dọc ống: layer riêng để PCCC_BOC không đụng tới

        class LuoiRai
        {
            public List<Point3d> Diem = new List<Point3d>();
            public int Nx, Ny;
            public double Bx, By, Tx, Ty, Ho; // bước, cách tường, % vùng hở
            public double O;                  // diện tích bảo vệ của một thiết bị (đơn vị bản vẽ bình phương), xem ORai
            public List<List<Point2d>> Manh;  // vùng chữ L / T rải theo từng mảnh chữ nhật (TachChuNhat): dim theo mảnh; null = một lưới
        }

        /// Người dùng 25/11 (Karaoke 123 tầng 1 "dim nhảy tùm lum"): vùng chữ L (hành lang 19,8 x 1,8 m + cánh 2,7 x 5,4 m) rải MỘT lưới theo hộp bao
        /// 19,8 x 7,2 m thì điểm lưới rơi ra ngoài, bị đẩy lệch hàng, thêm điểm bù, chuỗi dim cắt ngang tường. Vùng đặc < 70 % hộp bao thì cắt thẳng (song
        /// song trục) qua đỉnh lõm thành các mảnh gần chữ nhật, mỗi mảnh rải + dim như một phòng; vùng PCCC_VUNG vẫn là một. Mỗi góc lõm một đường cắt
        /// để ô giao thuộc đoạn DÀI hơn chạy qua nó (CatNgang; luật 02/12, phong_vung.md L8 b), cắt trước đường chặt ngang đoạn ngắn nhất. Mảnh nhô khỏi đường
        /// cắt < 1,5 m mà mở hết bề rộng (hốc), mảnh < 1 m² (bậc 50–100 mm ở mép vùng máy) nhập lại mảnh bên kia. Hốc của hành lang
        /// (thân ≤ 3 m) chỉ nhập khi hàng giữa hành lang phủ tới đáy hốc (phuHoc: tầm phủ một thiết bị, xem PhuHoc). Đỉnh lõm có cạnh kề < 0,5 m (bậc mặt
        /// tường) không là chỗ cắt; không đặc hơn ít nhất 5 % thì không cắt; mảnh ≥ 90 % hộp hoặc < 8 m² thì thôi cắt tiếp.
        /// shortcut: chỉ cắt theo phương X / Y (lưới xoay "goc" không cắt); vùng chữ L xiên vẫn rải một lưới.
        const double DAC_TACH = 0.7;
        // Người dùng 30/11: phòng chứa thiết bị WC nhận theo hình là WC tới cỡ này (bằng trần chữ WC 23/11: WC học sinh 79–80 m²).
        const double WC_HINH_MAX_M2 = 150;
        // Phần hộp chữ tên phòng nằm trên một mặt để chữ đó là tên của mặt: tâm chữ rơi vào vách / cầu 0,1 m thì mỗi bên còn < 1/2; chữ tràn mép qua vách chỉ vài %.
        const double CHU_DE = 0.25;

        static double DoDac(List<Point2d> f)
        {
            double w = f.Max(p => p.X) - f.Min(p => p.X), h = f.Max(p => p.Y) - f.Min(p => p.Y);
            return w * h > 0 ? Math.Abs(DienTichDaGiac(f)) / (w * h) : 1;
        }

        static List<List<Point2d>> TachChuNhat(List<Point2d> d, double m, double phuHoc)
        {
            List<List<Point2d>> kq = new List<List<Point2d>>();
            if (d.Count < 5 || DoDac(d) >= DAC_TACH) { kq.Add(d); return kq; }
            double tol = 0.002 / m, e = 1 / m;
            Func<List<Point2d>, double> dt = f => Math.Abs(DienTichDaGiac(f));
            Func<double, double, double, double, List<Point2d>> hcn = (a0, b0, a1, b1) => new List<Point2d> { new Point2d(a0, b0), new Point2d(a1, b0), new Point2d(a1, b1), new Point2d(a0, b1) };
            // Vùng máy lệch 0,1–2 mm giữa hai cạnh thẳng hàng: phép cắt Region sinh cạnh ngắn hơn tol, MatRegion bỏ cả mảnh. Dồn toạ độ lệch ≤ tol về một trị số
            // (không hơn: Karaoke 123 tầng 1, hành lang vòng chữ O chỉ hở một khe 5 mm).
            Func<IEnumerable<double>, Dictionary<double, double>> don = v =>
            {
                Dictionary<double, double> r = new Dictionary<double, double>();
                double moc = double.MinValue;
                foreach (double x in v.Distinct().OrderBy(x => x)) { if (x - moc > tol) moc = x; r[x] = moc; }
                return r;
            };
            Dictionary<double, double> dx = don(d.Select(p => p.X)), dy = don(d.Select(p => p.Y));
            Queue<List<Point2d>> cho = new Queue<List<Point2d>>();
            cho.Enqueue(BoThangHang(d.Select(p => new Point2d(dx[p.X], dy[p.Y])).ToList(), tol));
            int vong = 0;
            while (cho.Count > 0)
            {
                List<Point2d> f = cho.Dequeue();
                if (DoDac(f) >= 0.9 || dt(f) * m * m < 8 || ++vong > 20) { kq.Add(f); continue; }
                List<Point2d> g = new List<Point2d>(f);
                if (DienTichDaGiac(g) < 0) g.Reverse();
                double x0 = g.Min(p => p.X) - e, y0 = g.Min(p => p.Y) - e, x1 = g.Max(p => p.X) + e, y1 = g.Max(p => p.Y) + e, a = dt(g);
                List<Point2d> gd = g.Select(p => new Point2d(p.Y, p.X)).ToList(); // đổi trục: KhoangNgang(gd, x) là khoảng dọc tại x
                List<double>[] daThu = { new List<double>(), new List<double>() }; // đường cắt đã thử: [0] x, [1] y
                List<List<Point2d>> tot = null;
                double can = DoDac(g) + 0.05, sTot = 0, chatTot = double.MaxValue;
                for (int i = 0; i < g.Count; i++)
                {
                    Point2d q0 = g[(i - 1 + g.Count) % g.Count], p = g[i], q1 = g[(i + 1) % g.Count];
                    Vector2d e0 = p - q0, e1 = q1 - p;
                    if (e0.X * e1.Y - e0.Y * e1.X >= 0 || e0.Length * m < 0.5 || e1.Length * m < 0.5) continue; // lồi, hoặc bậc nhỏ
                    bool doc = !CatNgang(g, gd, p, e0.GetNormal() - e1.GetNormal(), m);
                    // chỉ đỉnh có cạnh kề song song đường cắt (góc vuông theo trục)
                    if (!(Math.Abs(doc ? e0.X : e0.Y) <= tol || Math.Abs(doc ? e1.X : e1.Y) <= tol)) continue;
                    double c = doc ? p.X : p.Y;
                    if (daThu[doc ? 0 : 1].Any(t => Math.Abs(t - c) <= tol)) continue;
                    daThu[doc ? 0 : 1].Add(c);
                    List<Point2d> v = doc ? gd : g, vn = doc ? g : gd; // v: khoảng dọc theo đường cắt; vn: khoảng chạy ngang qua đường cắt
                    List<double[]> mieng = Mieng(v, c, 0.01 / m);
                    double chat = mieng.SelectMany(h => MocTrong(v, h[0], h[1])).Select(t => ChayQua(vn, t, c)).DefaultIfEmpty(0).Max();
                    HashSet<List<Point2d>> lo = new HashSet<List<Point2d>>();
                    List<List<Point2d>> pa = BoolVung(g, doc ? hcn(x0, y0, c, y1) : hcn(x0, y0, x1, c), BooleanOperationType.BoolIntersect, tol, lo);
                    List<List<Point2d>> pb = BoolVung(g, doc ? hcn(c, y0, x1, y1) : hcn(x0, c, x1, y1), BooleanOperationType.BoolIntersect, tol, lo);
                    if (pa == null || pb == null) continue;
                    ILookup<bool, List<Point2d>> mh = pa.Concat(pb).Where(x => dt(x) * m * m >= 0.01).ToLookup(x =>
                    {
                        double u0 = x.Min(t => doc ? t.Y : t.X), u1 = x.Max(t => doc ? t.Y : t.X), nho = x.Max(t => Math.Abs((doc ? t.X : t.Y) - c));
                        return dt(x) * m * m < 1 || (nho * m < 1.5 && ((chat - nho) * m > 3 || (chat + nho) / 2 <= phuHoc) && mieng.Any(h => Math.Min(h[1], u1) - Math.Max(h[0], u0) >= 0.9 * (u1 - u0)));
                    });
                    List<List<Point2d>> giu = mh[false].ToList();
                    foreach (List<Point2d> x in mh[true])
                        for (int k = 0; k < giu.Count; k++)
                        {
                            List<List<Point2d>> gop = BoolVung(giu[k], x, BooleanOperationType.BoolUnite, tol, lo);
                            if (gop != null && gop.Count == 1) { giu[k] = gop[0]; break; }
                        }
                    if (lo.Count > 0 || giu.Count < 2 || giu.Sum(dt) < a * 0.99) continue; // hốc không nhập được vào đâu: không cắt ở đây
                    double s = giu.Sum(x => dt(x) * DoDac(x)) / a;
                    if (s >= can && (chat < chatTot - 0.5 / m || (chat <= chatTot + 0.5 / m && s > sTot))) { tot = giu; sTot = s; chatTot = chat; }
                }
                if (tot == null) { kq.Add(f); continue; }
                foreach (List<Point2d> x in tot) cho.Enqueue(x);
            }
            return kq.Count < 2 ? new List<List<Point2d>> { d } : kq;
        }

        /// Tầm phủ để nhập hốc vào hành lang: chỉ khi LuoiVung được dời hàng về giữa ("tuDo"), rải theo "buoc", "dt", "le", "theo_hang" thì 0.
        static double PhuHoc(double sx, double sy, double bx, double by, double dt, double lex, double ley, bool theoHang, double tuongMax)
        {
            if (bx > 0 || by > 0 || dt > 0 || lex >= 0 || ley >= 0 || theoHang) return 0;
            double h = Math.Min(sx, sy) / 2;
            return tuongMax > 0 ? Math.Min(h, tuongMax) : h;
        }

        /// Miệng của đường cắt ngang y: các khoảng thông từ y - e sang y + e.
        static List<double[]> Mieng(List<Point2d> d, double y, double e)
        {
            return (from a in KhoangNgang(d, y - e) from b in KhoangNgang(d, y + e) select new[] { Math.Max(a[0], b[0]), Math.Min(a[1], b[1]) }).Where(h => h[1] - h[0] > e).ToList();
        }

        /// Giữa từng khoảng giữa hai đỉnh kề nhau của d theo X trong [a, b]: mỗi chỗ một đường thử là đủ.
        static List<double> MocTrong(List<Point2d> d, double a, double b)
        {
            List<double> x = d.Select(p => p.X).Where(t => t > a && t < b).Concat(new[] { a, b }).Distinct().OrderBy(t => t).ToList();
            return x.Skip(1).Select((t, i) => (t + x[i]) / 2).ToList();
        }

        /// Chiều dài đoạn thông trên đường ngang y chứa x; 0 = x nằm ngoài vùng.
        static double ChayQua(List<Point2d> d, double y, double x)
        {
            double[] h = KhoangNgang(d, y).FirstOrDefault(t => t[0] <= x && t[1] >= x);
            return h == null ? 0 : h[1] - h[0];
        }

        /// Tại góc lõm p (o: hướng vào ô giao), true = cắt theo đường ngang y = p.Y, tức ô giao thuộc đoạn chạy NGANG. Ô giao thuộc đoạn dài hơn (bằng nhau: đoạn
        /// hẹp hơn), trừ khi quá nửa đoạn đó nằm trong ô giao: nhánh ngắn hơn bề rộng phòng thì phòng giữ nguyên, cắt nhánh ở miệng (Hoàng Gia tầng 5: sảnh
        /// 6,45 x 5,6 m + ngách 5,05 x 1,75 m). Hai đoạn so le nối nhau qua cổ hẹp hơn 0,8 bề rộng cả hai bên thì cắt ngay ở cổ.
        static bool CatNgang(List<Point2d> g, List<Point2d> gd, Point2d p, Vector2d o, double m)
        {
            // đường thử lùi vào ô giao 0,25 m: qua khỏi bậc 50–100 mm ở mép vùng, vẫn trong hành lang 0,8 m
            Point2d t = new Point2d(p.X + Math.Sign(o.X) * 0.25 / m, p.Y + Math.Sign(o.Y) * 0.25 / m);
            double[] dai = { ChayQua(g, t.Y, t.X), ChayQua(gd, t.X, t.Y) }, trong = new double[2]; // [0] đoạn ngang, [1] đoạn dọc; trong: phần nằm trong ô giao
            for (int k = 0; k < 2; k++)
            {
                List<Point2d> v = k == 0 ? g : gd, vn = k == 0 ? gd : g;
                double u = k == 0 ? p.X : p.Y, w = k == 0 ? t.Y : t.X;
                double[] kh = KhoangNgang(v, w).FirstOrDefault(x => x[0] <= (k == 0 ? t.X : t.Y) && x[1] >= (k == 0 ? t.X : t.Y));
                if (kh == null) return true;
                bool xuoi = (k == 0 ? o.X : o.Y) > 0;
                List<double> moc = MocTrong(v, xuoi ? u : kh[0], xuoi ? kh[1] : u);
                if (!xuoi) moc.Reverse();
                double cuoi = u;
                foreach (double x in moc)
                {
                    double r = ChayQua(vn, x, w);
                    if (r > 1.5 * dai[1 - k] || r < dai[1 - k] / 1.5) break; // hết ô giao: đoạn kia rộng hẹp khác hẳn
                    cuoi = 2 * x - cuoi;
                }
                trong[k] = Math.Abs(cuoi - u);
                double[] a = KhoangNgang(vn, u - 0.01 / m).FirstOrDefault(x => x[0] <= w && x[1] >= w), b = KhoangNgang(vn, u + 0.01 / m).FirstOrDefault(x => x[0] <= w && x[1] >= w);
                if (a != null && b != null && Math.Min(a[1], b[1]) - Math.Max(a[0], b[0]) < 0.8 * Math.Min(a[1] - a[0], b[1] - b[0])) return k == 1;
            }
            int n = Math.Abs(dai[0] - dai[1]) * m <= 0.05 ? (trong[1] <= trong[0] ? 0 : 1) : dai[0] > dai[1] ? 0 : 1;
            return (n == 0) == (trong[n] <= dai[n] / 2);
        }

        /// Lưới của vùng d: vùng chữ L / T (TachChuNhat ra ≥ 2 mảnh) thì mỗi mảnh một lưới, gộp điểm, nhớ mảnh để dim theo mảnh.
        static LuoiRai LuoiTach(List<Point2d> d, double m, double phuHoc, Func<List<Point2d>, LuoiRai> luoi)
        {
            List<List<Point2d>> manh = TachChuNhat(d, m, phuHoc);
            if (manh.Count < 2) return luoi(d);
            // Một thiết bị thấy mọi góc và phủ kín cả vùng: không cắt. Phòng ngủ ôm WC 19,4 m² có ba hốc (đặc 69 % hộp bao) từng cắt ba mảnh, ba đầu báo;
            // bản đã duyệt một đầu (người dùng 28/12 "Một vùng thôi, rồi tự rải")
            Point2d tam = new Point2d((d.Min(q => q.X) + d.Max(q => q.X)) / 2, (d.Min(q => q.Y) + d.Max(q => q.Y)) / 2);
            if (Math.Abs(DienTichDaGiac(d)) * m * m <= 100 && TrongDaGiac(d, tam)) // giữa hộp bao nằm ngoài (chữ L hai cánh, hành lang gấp khúc): vẫn rải từng cánh (25/11)
            {
                LuoiRai mot = luoi(d);
                List<Point2d[]> canh = new List<Point2d[]>();
                ThemCanh(canh, d);
                LuoiDoan l = new LuoiDoan(canh, 1 / m);
                Func<Point2d, Point2d, bool> thay = (c, g) => c.GetDistanceTo(g) * m <= 0.02 || !Tia(canh, l, null, c, (g - c).GetNormal(), c.GetDistanceTo(g) - 0.01 / m, 0.0005 / m).HasValue;
                if (mot.Diem.Count == 1 && mot.Ho == 0 && d.All(g => thay(new Point2d(mot.Diem[0].X, mot.Diem[0].Y), g))) return mot;
            }
            List<LuoiRai> ds = manh.Select(luoi).ToList();
            LuoiRai r = new LuoiRai { Nx = ds.Sum(x => x.Nx), Ny = ds.Max(x => x.Ny), Bx = ds.Max(x => x.Bx), By = ds.Max(x => x.By), Tx = ds.Max(x => x.Tx),
                Ty = ds.Max(x => x.Ty), Ho = ds.Max(x => x.Ho), O = ds.Max(x => x.O), Manh = manh };
            foreach (LuoiRai x in ds) r.Diem.AddRange(x.Diem);
            return r;
        }

        /// Vùng để dim: một vùng d với mọi điểm, hoặc từng mảnh (LuoiRai.Manh) với điểm nằm trong / gần mảnh đó nhất.
        static List<KeyValuePair<List<Point2d>, List<Point3d>>> VungDim(List<Point2d> d, LuoiRai r, List<Point3d> diem)
        {
            List<KeyValuePair<List<Point2d>, List<Point3d>>> kq = new List<KeyValuePair<List<Point2d>, List<Point3d>>>();
            if (r.Manh == null) { kq.Add(new KeyValuePair<List<Point2d>, List<Point3d>>(d, diem)); return kq; }
            foreach (List<Point2d> p in r.Manh) kq.Add(new KeyValuePair<List<Point2d>, List<Point3d>>(p, new List<Point3d>()));
            foreach (Point3d q in diem)
            {
                Point2d c = new Point2d(q.X, q.Y);
                int i = r.Manh.FindIndex(p => TrongDaGiac(p, c));
                if (i < 0) i = Enumerable.Range(0, r.Manh.Count).OrderBy(j => CachVien(r.Manh[j], c)).First();
                kq[i].Value.Add(q);
            }
            return kq;
        }

        // ---------- Hình học ----------

        static bool TrongDaGiac(List<Point2d> d, Point2d p)
        {
            bool trong = false;
            for (int i = 0, j = d.Count - 1; i < d.Count; j = i++)
                if ((d[i].Y > p.Y) != (d[j].Y > p.Y) && p.X < (d[j].X - d[i].X) * (p.Y - d[i].Y) / (d[j].Y - d[i].Y) + d[i].X) trong = !trong;
            return trong;
        }

        /// Các khoảng [x đầu, x cuối] của đường ngang y nằm trong đa giác (cùng quy ước cắt cạnh với TrongDaGiac).
        static List<double[]> KhoangNgang(List<Point2d> d, double y)
        {
            List<double> xs = new List<double>();
            for (int i = 0, j = d.Count - 1; i < d.Count; j = i++)
                if ((d[i].Y > y) != (d[j].Y > y)) xs.Add(d[i].X + (y - d[i].Y) * (d[j].X - d[i].X) / (d[j].Y - d[i].Y));
            xs.Sort();
            List<double[]> kq = new List<double[]>();
            for (int i = 0; i + 1 < xs.Count; i += 2)
                if (xs[i + 1] - xs[i] > 1e-6) kq.Add(new[] { xs[i], xs[i + 1] });
            return kq;
        }

        /// Khoảng cách từ p tới viền đa giác q.
        static double CachVien(List<Point2d> q, Point2d p)
        {
            double kq = double.MaxValue;
            for (int i = 0; i < q.Count; i++) kq = Math.Min(kq, CachDoan(new[] { q[i], q[(i + 1) % q.Count] }, p));
            return kq;
        }

        /// L6 (review 20/11, CHẶN 2): dải hẹp là hiên khi mép trong (cạnh sát phòng thật ≤ 0,6 m; phong không gồm dải hẹp khác) là tường thật — có nét
        /// song song cách 0,08–0,45 m phủ ≥ 50 % chiều dài — còn mép ngoài không phải tường liền (nét song song phủ ≤ 80 %; Quyết Thắng: viền mái 2 nét
        /// phủ 37–76 %). Bản vẽ tường 1 nét (hành lang có cột trong tường ngoài), mép ngoài là tường liền: không phải hiên.
        /// shortcut: phân biệt tường / viền mái chỉ theo nét đôi; tường ngoài nhiều ô cửa sổ để trống (phủ < 80 %) vẫn có thể bị coi là hiên.
        static bool MepHien(List<Point2d> f, List<List<Point2d>> phong, List<Point2d[]> doan, double m)
        {
            double[] dai = new double[2], doi = new double[2]; // [0] mép trong, [1] mép ngoài
            for (int i = 0; i < f.Count; i++)
            {
                Point2d a = f[i], b = f[(i + 1) % f.Count];
                double L = a.GetDistanceTo(b);
                if (L * m < 0.5) continue;
                Vector2d u = (b - a) / L;
                Point2d g = a + u * (L / 2);
                int k = phong.Any(v => v != f && CachVien(v, g) <= 0.6 / m) ? 0 : 1;
                double phu = 0;
                foreach (Point2d[] s in doan)
                {
                    Vector2d w = s[1] - s[0];
                    if (Math.Abs(u.X * w.Y - u.Y * w.X) > 0.02 * w.Length) continue;
                    double lech = Math.Abs(u.X * (s[0].Y - a.Y) - u.Y * (s[0].X - a.X)) * m;
                    if (lech < 0.08 || lech > 0.45) continue;
                    double p0 = u.DotProduct(s[0] - a), p1 = u.DotProduct(s[1] - a);
                    double ov = Math.Max(0, Math.Min(L, Math.Max(p0, p1)) - Math.Max(0, Math.Min(p0, p1)));
                    phu += ov;
                }
                dai[k] += L;
                doi[k] += Math.Min(L, phu);
            }
            return dai[0] > 0 && doi[0] >= 0.5 * dai[0] && doi[1] <= 0.8 * dai[1];
        }

        /// Một dải ứng viên hành lang bên: phương dọc, đường mép ngoài, khoảng dọc, phủ lan can mép ngoài, số cửa.
        /// Dài / rộng của đa giác theo phương cạnh dài nhất.
        static double TiLeDai(List<Point2d> f)
        {
            int iDai = 0; double lDai = 0;
            for (int i = 0; i < f.Count; i++) { double L = f[i].GetDistanceTo(f[(i + 1) % f.Count]); if (L > lDai) { lDai = L; iDai = i; } }
            if (lDai <= 0) return 1;
            Vector2d u = (f[(iDai + 1) % f.Count] - f[iDai]).GetNormal(), n = u.GetPerpendicularVector();
            double du = f.Max(p => u.DotProduct(p.GetAsVector())) - f.Min(p => u.DotProduct(p.GetAsVector()));
            double dn = f.Max(p => n.DotProduct(p.GetAsVector())) - f.Min(p => n.DotProduct(p.GetAsVector()));
            return dn <= 0 ? double.MaxValue : du / dn;
        }
        class DaiBen { public List<Point2d> F; public Vector2d U; public double MepNgoai, U0, U1, LanCan; public int Cua; public bool Nhan; }

        /// Khung của dải f: U phương cạnh dài nhất, N vuông góc, khoảng [U0, U1] và [N0, N1] (hai mép dọc: 0 phía N0, 1 phía N1). DoMepDai đo trên mỗi mép: chiều dài không có phòng nào bên kia
        /// (nhìn ra ngoài), có phòng bên kia, nằm trên lan can. Hành lang bên (HanhLangBen) và phần nối của nó (NoHanhLangBen) dùng chung một phép đo.
        class MepDai
        {
            public Vector2d U, N;
            public double U0, U1, N0, N1;
            public double[] Ngoai = new double[2], Trong = new double[2], Lc = new double[2];
            public bool NhinRa(int s) { return Ngoai[s] >= 0.6 * (U1 - U0) && Trong[1 - s] >= 0.4 * (U1 - U0); } // mép s nhìn ra ngoài, mép kia giáp phòng
            public bool CoLanCan(int s) { return Lc[s] >= 0.5 * (U1 - U0); }
        }

        static MepDai KhungDai(List<Point2d> f)
        {
            int iDai = -1; double lDai = 0;
            for (int i = 0; i < f.Count; i++) { double L = f[i].GetDistanceTo(f[(i + 1) % f.Count]); if (L > lDai) { lDai = L; iDai = i; } }
            if (iDai < 0) return null;
            Vector2d u = (f[(iDai + 1) % f.Count] - f[iDai]).GetNormal();
            if (Math.Abs(u.X) >= Math.Abs(u.Y) ? u.X < 0 : u.Y < 0) u = -u; // chiều chuẩn (cạnh gần đứng lệch 1e-7 vẫn cùng chiều): cùng đường mép thì so được
            Vector2d n = u.GetPerpendicularVector();
            double u0 = f.Min(p => u.DotProduct(p.GetAsVector())), u1 = f.Max(p => u.DotProduct(p.GetAsVector()));
            double n0 = f.Min(p => n.DotProduct(p.GetAsVector())), n1 = f.Max(p => n.DotProduct(p.GetAsVector()));
            return new MepDai { U = u, N = n, U0 = u0, U1 = u1, N0 = n0, N1 = n1 };
        }

        static void DoMepDai(MepDai d, List<Point2d> f, List<List<Point2d>> phong, List<Point2d[]> lanCan, double m)
        {
            for (int i = 0; i < f.Count; i++)
            {
                Point2d a = f[i], b = f[(i + 1) % f.Count];
                double L = a.GetDistanceTo(b);
                if (L * m < 0.3) continue;
                Vector2d w = (b - a) / L;
                if (Math.Abs(w.X * d.U.Y - w.Y * d.U.X) > 0.05) continue;
                double t = d.N.DotProduct((a + (b - a) * 0.5).GetAsVector());
                int s = (t - d.N0) * m <= 0.5 ? 0 : (d.N1 - t) * m <= 0.5 ? 1 : -1;
                if (s < 0) continue;
                // Điểm thử dời ra phía ngoài mép 0,4 m: phòng bên kia (sau tường ≤ 0,65 m) chứa hoặc cách ≤ 0,25 m. Dời theo pháp tuyến để dải kề
                // nối đầu (ô dải 1,65 m chia theo dầm) không bị tính là phòng bên kia.
                Vector2d ra = (s == 0 ? -d.N : d.N) * (0.4 / m);
                int k = Math.Max(1, (int)Math.Round(L * m)), co = 0;
                for (int j = 0; j < k; j++)
                {
                    Point2d g = a + (b - a) * ((j + 0.5) / k) + ra;
                    if (phong.Any(v => v != f && (CachVien(v, g) <= 0.25 / m || TrongDaGiac(v, g)))) co++;
                }
                d.Trong[s] += L * co / k;
                d.Ngoai[s] += L * (k - co) / k;
                foreach (Point2d[] q in lanCan)
                {
                    Vector2d v = q[1] - q[0];
                    if (v.Length < 1e-9 || Math.Abs(w.X * v.Y - w.Y * v.X) > 0.02 * v.Length) continue;
                    if (Math.Abs(w.X * (q[0].Y - a.Y) - w.Y * (q[0].X - a.X)) * m > 0.6) continue;
                    double p0 = w.DotProduct(q[0] - a), p1 = w.DotProduct(q[1] - a);
                    d.Lc[s] += Math.Max(0, Math.Min(L, Math.Max(p0, p1)) - Math.Max(0, Math.Min(p0, p1)));
                }
            }
        }

        /// Người dùng 23/11 (trường học khung 6: "hành lang bên làm gì rải đầu báo"; QCVN 10:2025 1.5.11 miễn báo cháy cho hành lang bên), mọi loại trần.
        /// Ứng viên: dải rộng 0,8–3 m (theo phương cạnh dài nhất), MỘT mép dọc không có phòng nào cách ≤ 0,6 m (mở ra sân trong / ngoài nhà) trên ≥ 60 %
        /// chiều dài, mép dọc kia giáp phòng ≥ 40 %, không có chữ tên phòng. Nhận khi mép ngoài có lan can (LanCan phủ ≥ 50 %), hoặc thuộc chuỗi dải
        /// cùng đường mép ngoài (lệch ≤ 0,15 m, hở ≤ 6 m) có dải đã nhận, hoặc chuỗi ≥ 3 dải dài ≥ 12 m mà ≥ 2/3 dải không có cửa (dải 1,65 m ngoài
        /// cửa sổ dãy văn phòng, mép ngoài lan can mảnh không thành LanCan). Dải ứng viên lẻ không lan can (kho hẹp sát tường ngoài) vẫn rải.
        /// shortcut: "không có phòng bên kia" tính theo các mặt đã dựng; sân trong không có dấu X (thành một mặt kín) thì không nhận.
        static List<List<Point2d>> HanhLangBen(List<List<Point2d>> vung, List<List<Point2d>> phong, List<Point2d[]> lanCan, List<Point2d[]> cua,
            List<Point2d> tenPhong, double m)
        {
            List<DaiBen> ds = new List<DaiBen>();
            foreach (List<Point2d> f in vung)
            {
                if (Math.Abs(DienTichDaGiac(f)) * m * m > 250 || tenPhong.Any(p => TrongDaGiac(f, p))) continue;
                MepDai d = KhungDai(f);
                if (d == null) continue;
                double W = (d.N1 - d.N0) * m, Lu = d.U1 - d.U0;
                if (W < 0.8 || W > 3 || Lu * m < W) continue;
                DoMepDai(d, f, phong, lanCan, m);
                for (int s = 0; s < 2; s++)
                {
                    if (!d.NhinRa(s)) continue;
                    ds.Add(new DaiBen { F = f, U = d.U, MepNgoai = s == 0 ? d.N0 : d.N1, U0 = d.U0, U1 = d.U1, LanCan = Math.Min(1, d.Lc[s] / Lu),
                        Cua = cua.Count(h => { Point2d c = new Point2d((h[0].X + h[1].X) / 2, (h[0].Y + h[1].Y) / 2); return TrongDaGiac(f, c) || CachVien(f, c) <= 0.3 / m; }),
                        Nhan = d.CoLanCan(s) });
                    break;
                }
            }
            // Chuỗi: cùng phương, cùng đường mép ngoài (lệch ≤ 0,15 m), nối nhau theo phương dọc khi hở ≤ 6 m.
            List<DaiBen> conLai = new List<DaiBen>(ds);
            while (conLai.Count > 0)
            {
                List<DaiBen> chuoi = new List<DaiBen> { conLai[0] };
                conLai.RemoveAt(0);
                for (bool them = true; them; )
                {
                    them = false;
                    foreach (DaiBen d in conLai.ToList())
                        if (chuoi.Any(c => Math.Abs(c.U.X * d.U.Y - c.U.Y * d.U.X) <= 0.02 && Math.Abs(c.MepNgoai - d.MepNgoai) * m <= 0.15
                            && Math.Max(c.U0, d.U0) - Math.Min(c.U1, d.U1) <= 6 / m))
                        { chuoi.Add(d); conLai.Remove(d); them = true; }
                }
                double dai = chuoi.Sum(c => c.U1 - c.U0) * m;
                bool nhan = chuoi.Any(c => c.Nhan) || (chuoi.Count >= 3 && dai >= 12 && chuoi.Count(c => c.Cua == 0) * 3 >= chuoi.Count * 2);
                if (nhan) foreach (DaiBen c in chuoi) c.Nhan = true;
            }
            return ds.Where(d => d.Nhan).Select(d => d.F).Distinct().ToList();
        }

        static List<Point2d> DinhPl(Polyline pl)
        {
            List<Point2d> d = new List<Point2d>();
            for (int i = 0; i < pl.NumberOfVertices; i++) d.Add(pl.GetPoint2dAt(i)); // shortcut: cung (bulge) coi là đoạn thẳng, phòng tường cong thì thêm chia cung
            if (d.Count > 3 && d[0].GetDistanceTo(d[d.Count - 1]) <= SaiSoKin(pl)) d.RemoveAt(d.Count - 1); // đỉnh cuối trùng đỉnh đầu (KinPl)
            return d;
        }

        static double SaiSoKin(Polyline pl) { return Math.Max(1e-6, 1e-7 * pl.Length); }

        /// Polyline vùng kín: cờ Closed, hoặc điểm cuối trùng điểm đầu (người dùng 16/11: vùng xanh lá vẽ tay về đúng điểm đầu nhưng không gõ C,
        /// Closed = 0, plugin bỏ qua vùng đó rồi rải sang chỗ khác).
        static bool KinPl(Polyline pl)
        {
            if (pl == null || pl.NumberOfVertices < 3) return false;
            return pl.Closed || (pl.NumberOfVertices >= 4 && pl.GetPoint2dAt(0).GetDistanceTo(pl.GetPoint2dAt(pl.NumberOfVertices - 1)) <= SaiSoKin(pl));
        }

        static Point3d ChanVuongGoc(Point3d p, Point3d a, Point3d b)
        {
            Vector3d ab = b - a;
            double t = ab.LengthSqrd < 1e-12 ? 0 : Math.Max(0, Math.Min(1, (p - a).DotProduct(ab) / ab.LengthSqrd));
            return a + ab * t;
        }

        /// Đoạn của ống chính gần điểm p nhất (chỉ số đỉnh đầu đoạn).
        static int DoanGan(List<Point3d> truc, Point3d p)
        {
            int tot = 0;
            double dTot = double.MaxValue;
            for (int i = 0; i + 1 < truc.Count; i++)
            {
                double d = p.DistanceTo(ChanVuongGoc(p, truc[i], truc[i + 1]));
                if (d < dTot) { dTot = d; tot = i; }
            }
            return tot;
        }

        /// Điểm gần p nhất trên CẢ polyline ống chính (không chỉ một đoạn).
        static Point3d ChanTruc(List<Point3d> truc, Point3d p)
        {
            int i = DoanGan(truc, p);
            return ChanVuongGoc(p, truc[i], truc[i + 1]);
        }

        /// Gom điểm thành nhóm theo một toạ độ (chênh không quá sai số thì cùng nhóm); nhóm xếp tăng dần.
        static List<List<Point3d>> Gom(IEnumerable<Point3d> ps, Func<Point3d, double> f, double saiSo)
        {
            List<List<Point3d>> kq = new List<List<Point3d>>();
            double truoc = 0;
            foreach (Point3d p in ps.OrderBy(f))
            {
                double x = f(p);
                if (kq.Count == 0 || x - truoc > saiSo) kq.Add(new List<Point3d>());
                kq[kq.Count - 1].Add(p);
                truoc = x;
            }
            return kq;
        }

        // ---------- Rải ----------

        /// Chia một chiều dài W thành n điểm bước b, cách tường t (lưới luôn đặt giữa).
        /// dung > 0: bước ĐÚNG, n = số điểm nhiều nhất mà cách tường còn >= le (mặc định bước / 4).
        /// ngược lại toiDa là bước TỐI ĐA: n = ceil(W / toiDa) (không ít hơn nMin), bước chia đều rồi làm tròn xuống theo chan nếu cách tường không vượt toiDa / 2.
        /// Có le (>= 0) cùng bước tối đa: giữ n, dàn bước = min(toiDa, (W - 2 le) / (n - 1)) để cách tường gần le thay vì nửa bước;
        /// le lớn hơn toiDa / 2 thì lấy toiDa / 2 (cách tường vẫn không vượt toiDa / 2).
        static void ChiaBuoc(double W, double toiDa, double dung, double le, double chan, int nMin, out int n, out double b, out double t)
        {
            if (dung > 0)
            {
                n = Math.Max(1, (int)Math.Floor((W - 2 * (le >= 0 ? le : dung / 4)) / dung + 1e-9) + 1);
                b = dung;
            }
            else
            {
                n = Math.Max(Math.Max(1, nMin), (int)Math.Ceiling(W / toiDa - 1e-9));
                b = W / n;
                double bl = n > 1 && le >= 0 ? (W - 2 * Math.Min(le, toiDa / 2)) / (n - 1) : 0;
                if (bl > 0) b = Math.Min(toiDa, bl); // bl <= 0: vùng hẹp hơn 2 le, giữ chia đều
                if (chan > 0 && n > 1)
                {
                    double tron = Math.Floor(b / chan + 1e-9) * chan;
                    if (tron > 0 && (W - (n - 1) * tron) / 2 <= toiDa / 2 + 1e-9) b = tron;
                }
            }
            t = (W - (n - 1) * b) / 2;
        }

        /// Diện tích bảo vệ của một thiết bị = Sx × Sy; mỗi phương S là số lớn hơn giữa bước và 2 lần cách tường (chỉ một hàng thì S = cả bề rộng vùng).
        static double ORai(LuoiRai k)
        {
            return (k.Nx > 1 ? Math.Max(k.Bx, 2 * k.Tx) : 2 * k.Tx) * (k.Ny > 1 ? Math.Max(k.By, 2 * k.Ty) : 2 * k.Ty);
        }

        /// Khoảng cách từ p tới đường bao đa giác.
        static double KhoangBien(List<Point2d> d, Point2d p)
        {
            double kq = double.MaxValue;
            for (int i = 0, j = d.Count - 1; i < d.Count; j = i++)
            {
                Vector2d ab = d[i] - d[j];
                double t = ab.LengthSqrd < 1e-12 ? 0 : Math.Max(0, Math.Min(1, (p - d[j]).DotProduct(ab) / ab.LengthSqrd));
                kq = Math.Min(kq, p.GetDistanceTo(d[j] + ab * t));
            }
            return kq;
        }

        /// Cách tường tối thiểu khi mã thiết bị chưa có "tuong_min" trong 03_DU_LIEU/khoang_cach_rai.json (vd đầu phun): không phải trị số quy chuẩn,
        /// chỉ để thiết bị không nằm trên / sát nét vùng (người dùng 19/11). Có trị số quy chuẩn thì thêm "tuong_min" vào json.
        const double CACH_TUONG_MIN_M = 0.1;

        /// Cách tường tối thiểu (đơn vị bản vẽ) của dòng tiêu chuẩn tc: "tuong_min", không có thì CACH_TUONG_MIN_M.
        static double CachMinRai(Dictionary<string, object> tc, double m)
        {
            double c = tc == null ? 0 : LaySo(tc, "tuong_min", 0);
            return (c > 0 ? c : CACH_TUONG_MIN_M) / m;
        }

        /// p trong vùng q và cách mọi cạnh ít nhất c.
        static bool DatCach(List<Point2d> q, Point2d p, double c)
        {
            return TrongDaGiac(q, p) && KhoangBien(q, p) >= c * (1 - 1e-6);
        }

        /// Kẹp p vào dây cung ngang (doc = false) hoặc dọc (doc = true) của q đi qua p: cách hai cạnh ở hai đầu dây cung ít nhất c,
        /// cạnh xiên lùi c / sin góc giữa cạnh và dây cung. Dây cung hẹp hơn tổng hai khoảng lùi thì đặt giữa dây cung.
        static Point2d KepDay(List<Point2d> q, Point2d p, double c, bool doc)
        {
            Func<Point2d, double> u = v => doc ? v.Y : v.X, w = v => doc ? v.X : v.Y; // u dọc dây cung, w toạ độ của dây cung
            double wp = w(p), up = u(p);
            List<double[]> cat = new List<double[]>(); // [u giao, khoảng lùi]
            for (int i = 0, j = q.Count - 1; i < q.Count; j = i++)
                if ((w(q[i]) > wp) != (w(q[j]) > wp))
                {
                    double du = u(q[i]) - u(q[j]), dw = w(q[i]) - w(q[j]);
                    cat.Add(new[] { u(q[j]) + (wp - w(q[j])) * du / dw, c * (1 + 1e-6) * Math.Sqrt(du * du + dw * dw) / Math.Abs(dw) });
                }
            cat.Sort((x, y) => x[0].CompareTo(y[0]));
            int tot = -1;
            double lech = double.MaxValue;
            for (int i = 0; i + 1 < cat.Count; i += 2)
            {
                double l = up < cat[i][0] ? cat[i][0] - up : up > cat[i + 1][0] ? up - cat[i + 1][0] : 0;
                if (l < lech) { lech = l; tot = i; }
            }
            if (tot < 0) return p;
            double a = cat[tot][0] + cat[tot][1], b = cat[tot + 1][0] - cat[tot + 1][1];
            double kq = a > b ? (cat[tot][0] + cat[tot + 1][0]) / 2 : Math.Max(a, Math.Min(b, up));
            return doc ? new Point2d(wp, kq) : new Point2d(kq, wp);
        }

        /// Dời p vào trong vùng q, cách mọi cạnh ít nhất c (người dùng 19/11: đầu báo rải theo hàng cột đều lệch ra ngoài / nằm trên nét vùng
        /// ở cạnh xiên và hành lang hẹp; được lệch hàng, cột). Mỗi bước kẹp theo hàng hoặc theo cột, lấy bước dời ít hơn (hoà thì theo hàng,
        /// giữ thẳng hàng cho dim gom hàng); góc lõm (kẹp hai phương không đủ) thì đẩy ra xa điểm gần nhất của đường bao.
        /// Khe hẹp hơn 2c thì không có chỗ đạt: trả vị trí đã thử xa đường bao nhất (giữa khe).
        static Point2d DoiVao(List<Point2d> q, Point2d p, double c)
        {
            if (DatCach(q, p, c)) return p;
            Point2d r = p, tot = p;
            double cachTot = TrongDaGiac(q, p) ? KhoangBien(q, p) : -1, e = 1e-9 * c;
            Func<Point2d, bool> thu = v =>
            {
                if (!TrongDaGiac(q, v)) return false;
                double k = KhoangBien(q, v);
                if (k > cachTot) { cachTot = k; tot = v; }
                return k >= c * (1 - 1e-6);
            };
            for (int lan = 0; lan < 4; lan++)
            {
                Point2d h = KepDay(q, r, c, false), v = KepDay(q, r, c, true);
                double dh = h.GetDistanceTo(r), dv = v.GetDistanceTo(r);
                if (dh <= e && dv <= e) break;
                r = dh > e && (dv <= e || dh <= dv + e) ? h : v;
                if (thu(r)) return r;
            }
            for (int lan = 0; lan < 4; lan++)
            {
                // Điểm gần nhất trên đường bao, đẩy r ra xa nó đúng c (r nằm trên nét thì theo pháp tuyến cạnh, phía trong vùng).
                Point2d b = r;
                double gan = double.MaxValue;
                Vector2d phap = new Vector2d(0, 0);
                for (int i = 0, j = q.Count - 1; i < q.Count; j = i++)
                {
                    Vector2d ab = q[i] - q[j];
                    double t = ab.LengthSqrd < 1e-12 ? 0 : Math.Max(0, Math.Min(1, (r - q[j]).DotProduct(ab) / ab.LengthSqrd));
                    Point2d x = q[j] + ab * t;
                    if (r.GetDistanceTo(x) < gan) { gan = r.GetDistanceTo(x); b = x; phap = ab.Length < 1e-12 ? phap : new Vector2d(-ab.Y, ab.X) / ab.Length; }
                }
                Vector2d huong = gan > e ? (r - b) / gan : TrongDaGiac(q, b + phap * c) ? phap : -phap;
                Point2d moi = b + huong * (c * (1 + 1e-6));
                if (moi.GetDistanceTo(r) <= e) break;
                r = moi;
                if (thu(r)) return r;
            }
            return tot;
        }

        /// Dời mọi điểm của luoi vào trong vùng (DoiVao); trả số điểm đã dời.
        static int DoiVaoVung(List<Point2d> q, List<Point2d> luoi, double c)
        {
            int n = 0;
            for (int i = 0; i < luoi.Count; i++)
            {
                Point2d moi = DoiVao(q, luoi[i], c);
                if (moi.GetDistanceTo(luoi[i]) > 1e-9 * c) { luoi[i] = moi; n++; }
            }
            return n;
        }

        /// Phủ kín vùng q: điểm mẫu (lưới trong vùng + dọc từng cạnh, kể cả đỉnh) phải có một thiết bị cách nó không quá hx theo X và hy theo Y
        /// (đầu báo cách tường xiên 6771 mm theo phương đứng khi tối đa 5250 là lỗi người dùng gặp 13/11). Còn điểm hở thì thêm thiết bị:
        /// lấy điểm hở thấp nhất (rồi trái nhất), thử các vị trí quanh nó (cột / hàng lưới đang có trước, rồi lưới 9 x 9 trong ô phủ),
        /// chọn vị trí trong vùng, cách tường >= cachMin, phủ được nhiều điểm hở nhất. Điểm mẫu có thể lọt khe hẹp hơn bước mẫu nên sau mỗi lượt
        /// kiểm chính xác bằng DiemHo (đỉnh của mọi khe hở) và rải tiếp tới khi hết. Trả % điểm mẫu trong vùng còn hở (0 khi phủ kín).
        static double PhuKin(List<Point2d> q, List<Point2d> luoi, double hx, double hy, double cachMin)
        {
            double x0 = q.Min(p => p.X), x1 = q.Max(p => p.X), y0 = q.Min(p => p.Y), y1 = q.Max(p => p.Y);
            double buoc = Math.Max(Math.Min(hx, hy) / 25, Math.Sqrt((x1 - x0) * (y1 - y0) / 40000)), e = 1e-6 * (hx + hy);
            List<Point2d> mau = new List<Point2d>();
            for (double y = y0 + buoc / 2; y < y1; y += buoc)
                for (double x = x0 + buoc / 2; x < x1; x += buoc)
                    if (TrongDaGiac(q, new Point2d(x, y))) mau.Add(new Point2d(x, y));
            int nTrong = mau.Count;
            for (int i = 0, j = q.Count - 1; i < q.Count; j = i++)
            {
                int n = Math.Max(1, (int)Math.Ceiling(q[j].GetDistanceTo(q[i]) / buoc));
                for (int t = 0; t < n; t++) mau.Add(q[j] + (q[i] - q[j]) * ((double)t / n));
            }
            Func<Point2d, Point2d, bool> phu = (p, c) => Math.Abs(p.X - c.X) <= hx + e && Math.Abs(p.Y - c.Y) <= hy + e;
            // Review 15/11 (vẽ mượt): tra bằng lưới băm ô (hx + 2e) x (hy + 2e) (mọi điểm thiết bị phủ nằm trong 3 x 3 ô quanh nó) và mảng đếm
            // số thiết bị phủ mỗi mẫu (dem); kết quả và thứ tự xét giữ y như cách quét hết danh sách trước đây.
            double wx = hx + 2 * e, wy = hy + 2 * e;
            Dictionary<long, List<int>> oMau = new Dictionary<long, List<int>>();
            List<int> dem = new List<int>();
            Action<int> themMau = s =>
            {
                long k = KhoaO(mau[s], wx, wy);
                List<int> l;
                if (!oMau.TryGetValue(k, out l)) { l = new List<int>(); oMau[k] = l; }
                l.Add(s);
                dem.Add(0);
            };
            // Gọi f cho mọi mẫu c phủ được (mỗi mẫu đúng một lần: 9 ô quanh c có khoá khác nhau).
            Action<Point2d, Action<int>> moiMauPhu = (c, f) =>
            {
                long ix = (long)Math.Floor(c.X / wx), iy = (long)Math.Floor(c.Y / wy);
                for (long a = ix - 1; a <= ix + 1; a++)
                    for (long b = iy - 1; b <= iy + 1; b++)
                    {
                        List<int> l;
                        if (oMau.TryGetValue(a * 2654435761L + b, out l))
                            foreach (int s in l) if (phu(mau[s], c)) f(s);
                    }
            };
            for (int s = 0; s < mau.Count; s++) themMau(s);
            foreach (Point2d c in luoi) moiMauPhu(c, s => dem[s]++);
            // ho luôn là đúng các mẫu dem = 0 (dem chỉ tăng trong lúc thêm thiết bị).
            List<int> ho = Enumerable.Range(0, mau.Count).Where(i => dem[i] == 0)
                .OrderBy(i => Math.Round(mau[i].Y / e)).ThenBy(i => mau[i].X).ToList();
            int them = 0;
            for (int luot = 0; luot < 20; luot++)
            {
                if (ho.Count == 0)
                {
                    List<Point2d> sot = DiemHo(q, luoi, hx, hy, phu);
                    if (sot.Count == 0) break;
                    // Khe hẹp hơn bước mẫu: mẫu dày (bước / 4) quanh từng đỉnh khe để chấm điểm vị trí theo đúng cỡ khe.
                    ChiMucLuoi cl = new ChiMucLuoi(luoi, hx, hy);
                    foreach (Point2d s in sot.ToList())
                        for (int i = -4; i <= 4; i++)
                            for (int j = -4; j <= 4; j++)
                            {
                                Point2d m = new Point2d(s.X + buoc * i / 4, s.Y + buoc * j / 4);
                                if (TrongDaGiac(q, m) && !cl.CoPhu(m, phu)) sot.Add(m);
                            }
                    ho = Enumerable.Range(mau.Count, sot.Count).ToList();
                    mau.AddRange(sot);
                    for (int s = mau.Count - sot.Count; s < mau.Count; s++) themMau(s);
                }
                for (; ho.Count > 0 && them < 5000; them++)
                {
                    if (them % 20 == 0) KiemEsc();
                    Point2d P = mau[ho[0]];
                    List<Point2d> thu = new List<Point2d>();
                    foreach (double cy in luoi.Select(c => c.Y).Distinct().Where(v => Math.Abs(v - P.Y) <= hy))
                        foreach (double cx in luoi.Select(c => c.X).Distinct().Where(v => Math.Abs(v - P.X) <= hx)) thu.Add(new Point2d(cx, cy));
                    List<Point2d> luoiThu = new List<Point2d>();
                    for (int i = 0; i <= 8; i++)
                        for (int j = 0; j <= 8; j++) luoiThu.Add(new Point2d(P.X - hx + hx * i / 4, P.Y - hy + hy * j / 4));
                    thu.AddRange(luoiThu.OrderBy(c => c.GetDistanceTo(P))); // hoà điểm thì gần điểm hở hơn (ô phủ dư ra hai phía)
                    // Không vị trí nào trong vùng: đặt ở điểm hở dời vào trong (DoiVao), dời rồi không còn phủ điểm hở thì đặt ngay điểm hở (luôn thuộc vùng).
                    Point2d tot = cachMin > 0 ? DoiVao(q, P, cachMin) : P;
                    if (!phu(P, tot)) tot = P;
                    int diemTot = 0;
                    for (int lan = 0; lan < 2 && diemTot == 0; lan++) // lần 2 nhận cả vị trí dời rồi vẫn sát tường (khe hẹp hơn 2 lần cách tường tối thiểu)
                        foreach (Point2d c0 in thu)
                        {
                            if (!TrongDaGiac(q, c0)) continue;
                            // Người dùng 19/11: vị trí thử sát tường thì dời vào (DoiVao) chứ không bỏ, không thì khe hẹp chỉ còn vị trí trên nét vùng.
                            Point2d c = cachMin > 0 && KhoangBien(q, c0) < cachMin ? DoiVao(q, c0, cachMin) : c0;
                            if (lan == 0 && cachMin > 0 && !DatCach(q, c, cachMin)) continue;
                            int diem = 0; // vị trí lưới đứng trước nên hoà thì giữ thẳng hàng
                            moiMauPhu(c, s => { if (dem[s] == 0) diem++; });
                            if (diem > diemTot) { diemTot = diem; tot = c; }
                        }
                    luoi.Add(tot);
                    moiMauPhu(tot, s => dem[s]++);
                    ho.RemoveAll(i => phu(mau[i], tot));
                }
            }
            if (ho.Count == 0)
            {
                if (DiemHo(q, luoi, hx, hy, phu).Count > 0) return 0.1; // còn khe sau 20 lượt (không gặp khi thử): báo hở để người vẽ xem
                // Tham lam có thể thêm thừa (thiết bị thêm sau phủ hết phần của thiết bị thêm trước): bỏ thử từng cái, từ cái thêm sau cùng.
                // Bỏ c làm hở một mẫu khi và chỉ khi có mẫu c phủ mà dem = 1 (mọi mẫu đang được phủ).
                for (int i = luoi.Count - 1, dau = luoi.Count - them; i >= dau; i--)
                {
                    Point2d c = luoi[i];
                    luoi.RemoveAt(i);
                    bool hoMau = false;
                    moiMauPhu(c, s => { if (dem[s] == 1) hoMau = true; });
                    if (hoMau || DiemHo(q, luoi, hx, hy, phu).Count > 0) luoi.Insert(i, c);
                    else moiMauPhu(c, s => dem[s]--);
                }
            }
            return nTrong == 0 ? 0 : Math.Round(100.0 * ho.Count(i => i < nTrong) / nTrong, 1);
        }

        // shortcut: chỉ thử dời hàng / cột ở lưới tới 16 ô (mỗi lần thử một lượt PhuKin); vùng lớn hơn vẫn bù từng đầu như trước.
        const int DOI_HANG_TOI_DA = 16;

        /// Người dùng 22/12 (Hoàng Gia tầng 3, sảnh chữ L 86 m²): hàng dưới hụt 225 mm tới tường ngách nên PhuKin bù một đầu cách tường 0,3 m, lệch mọi hàng cột.
        /// Lưới đã phải bù thì thử dời TRỌN một hàng (cột) về giữa khoảng trống dọc của một cột (hàng) nó đi qua: phủ kín với ít đầu hơn thì nhận, dời ít nhất trước.
        static void DoiHang(List<Point2d> q, List<Point2d> luoi, LuoiRai k, double xd, double yd, double hx, double hy, double cachMin)
        {
            List<double>[] truc = { Enumerable.Range(0, k.Nx).Select(i => xd + i * k.Bx).ToList(), Enumerable.Range(0, k.Ny).Select(i => yd + i * k.By).ToList() };
            List<Point2d>[] vung = { q, q.Select(p => new Point2d(p.Y, p.X)).ToList() };
            for (bool doi = true; doi; )
            {
                doi = false;
                int soCu = luoi.Count, tr = 0, vt = 0, xaCu = KeXa(luoi, 2 * Math.Max(hx, hy));
                double lechTot = double.MaxValue, moi = 0;
                List<Point2d> tot = null;
                for (int c = 0; c < 2; c++) // 0: dời cột theo X, 1: dời hàng theo Y
                    for (int i = 0; i < truc[c].Count; i++)
                    {
                        double cu = truc[c][i];
                        foreach (double g in truc[1 - c].SelectMany(v => KhoangNgang(vung[c], v)).Select(d => (d[0] + d[1]) / 2).Distinct().ToList())
                        {
                            double lech = Math.Abs(g - cu);
                            if (lech < 1e-6 * hx || lech > (c == 0 ? hx : hy)) continue;
                            KiemEsc();
                            truc[c][i] = g;
                            List<Point2d> thu = truc[1].SelectMany(y => truc[0].Select(x => new Point2d(x, y))).Where(p => TrongDaGiac(q, p)).ToList();
                            truc[c][i] = cu;
                            if (cachMin > 0) DoiVaoVung(q, thu, cachMin);
                            if (thu.Count == 0 || PhuKin(q, thu, hx, hy, cachMin) > 0 || KeXa(thu, 2 * Math.Max(hx, hy)) > xaCu) continue;
                            if (thu.Count < (tot == null ? soCu : tot.Count) || (tot != null && thu.Count == tot.Count && lech < lechTot - 1e-6 * hx))
                            { tot = thu; lechTot = lech; tr = c; vt = i; moi = g; }
                        }
                    }
                if (tot == null) break;
                truc[tr][vt] = moi;
                luoi.Clear(); luoi.AddRange(tot);
                k.Ho = 0;
                doi = true;
            }
            // bước, cách tường báo ra theo hàng cột sau khi dời
            foreach (List<double> t in truc) t.Sort();
            k.Bx = truc[0].Skip(1).Select((v, i) => v - truc[0][i]).DefaultIfEmpty(k.Bx).Max();
            k.By = truc[1].Skip(1).Select((v, i) => v - truc[1][i]).DefaultIfEmpty(k.By).Max();
            k.Tx = Math.Max(truc[0][0] - q.Min(p => p.X), q.Max(p => p.X) - truc[0][k.Nx - 1]);
            k.Ty = Math.Max(truc[1][0] - q.Min(p => p.Y), q.Max(p => p.Y) - truc[1][k.Ny - 1]);
            k.O = ORai(k);
        }

        /// Số cặp đầu KỀ nhau (không đầu nào khác trong vòng tròn đường kính là cặp đó) xa hơn bước tối đa s: ô phủ chữ nhật kín vùng xiên vẫn có thể để hai đầu
        /// kề so le xa hơn s, nên dời hàng / đưa về giữa không được làm số này tăng.
        static int KeXa(List<Point2d> luoi, double s)
        {
            int n = 0;
            for (int i = 0; i < luoi.Count; i++)
                for (int j = 0; j < i; j++)
                {
                    double d = luoi[i].GetDistanceTo(luoi[j]);
                    if (d <= s * (1 + 1e-6)) continue;
                    Point2d g = luoi[i] + (luoi[j] - luoi[i]) / 2;
                    if (!luoi.Where((p, k) => k != i && k != j).Any(p => p.GetDistanceTo(g) <= d / 2 * (1 + 1e-6))) n++;
                }
            return n;
        }

        /// Đầu lẻ (không chung hàng, chung cột với đầu nào) đưa về GIỮA phần phòng nó đứng, như kỹ sư đặt ở Hoàng Gia (phòng khấc WC: giữa phần phòng, nhánh vào
        /// phòng 1,5 m: giữa nhánh) thay vì giữa hộp bao / cách tường 0,3 m. Dời một phương mỗi lần, chỉ khi xa hai tường của phương đó hơn, không gần tường nào hơn,
        /// và vùng vẫn phủ kín; tới giữa không phủ kín thì dừng ở chỗ xa nhất còn phủ, bội số chan. Đầu có hàng, cột chung thì giữ thẳng hàng.
        static void CanGiua(List<Point2d> q, List<Point2d> luoi, LuoiRai k0, double hx, double hy, double chan, double cachMin)
        {
            double e = 1e-6 * (hx + hy), sai = 1e-3 * hx;
            Func<Point2d, Point2d, bool> phu = (p, c) => Math.Abs(p.X - c.X) <= hx + e && Math.Abs(p.Y - c.Y) <= hy + e;
            if (luoi.Count == 0 || luoi.Count > DOI_HANG_TOI_DA || DiemHo(q, luoi, hx, hy, phu).Count > 0) return;
            List<Point2d> doiTruc = q.Select(p => new Point2d(p.Y, p.X)).ToList();
            double buoc = 2 * Math.Max(hx, hy);
            int xaCu = KeXa(luoi, buoc);
            // Cả vùng một hàng (hành lang): dời trọn hàng về giữa bề rộng của SỐ ĐẦU NHIỀU NHẤT (hoà: chỗ mọi đầu xa tường hơn), vẫn thẳng hàng. Hành lang dọc
            // Hoàng Gia rộng 1,5 m, khúc dưới 1,2 m: hàng giữa hộp bao cách tường 450 | 750 ở khúc dưới, giữa khúc hẹp 600 | 600 như kỹ sư đặt.
            foreach (bool doc in new[] { false, true })
            {
                Func<Point2d, double> tr = p => doc ? p.Y : p.X;
                double lech = luoi.Max(tr) - luoi.Min(tr);
                // lưới một hàng mà có đầu bị DoiVao đẩy lệch (hành lang có hốc: hàng giữa hộp bao rơi sát tường) vẫn là một hàng
                if (luoi.Count < 2 || (lech > sai && ((doc ? k0.Ny : k0.Nx) > 1 || luoi.Count > k0.Nx * k0.Ny))) continue;
                List<double[]> kh = luoi.Select(p => KhoangNgang(doc ? doiTruc : q, doc ? p.X : p.Y).FirstOrDefault(x => x[0] <= tr(p) && x[1] >= tr(p))).ToList();
                if (kh.Contains(null)) continue;
                List<double> giua = kh.Select(x => (x[0] + x[1]) / 2).ToList();
                double g = giua.OrderByDescending(x => giua.Count(y => Math.Abs(x - y) <= sai)).ThenByDescending(x => Math.Round(kh.Min(k => Math.Min(x - k[0], k[1] - x)) / sai)).First();
                if (lech > Math.Max(sai, cachMin) && giua.Count(x => Math.Abs(x - g) <= sai) * 2 <= luoi.Count) continue; // vùng xiên, phòng chữ L: không có bề rộng chung để theo
                List<Point2d> moi = luoi.Select(p => doc ? new Point2d(p.X, g) : new Point2d(g, p.Y)).ToList();
                if (luoi.Any(p => Math.Abs(g - tr(p)) > sai) && moi.All(p => TrongDaGiac(q, p)) && moi.Min(p => KhoangBien(q, p)) >= luoi.Min(p => KhoangBien(q, p)) && DiemHo(q, moi, hx, hy, phu).Count == 0 && KeXa(moi, buoc) <= xaCu)
                { luoi.Clear(); luoi.AddRange(moi); }
            }
            for (int lan = 0; lan < 4; lan++)
            {
                bool doi = false;
                for (int i = 0; i < luoi.Count; i++)
                {
                    KiemEsc();
                    Point2d c = luoi[i], tot = c;
                    if (luoi.Where((p, j) => j != i).Any(p => Math.Abs(p.X - c.X) <= sai || Math.Abs(p.Y - c.Y) <= sai)) continue;
                    double loi = sai, bien = KhoangBien(q, c) - sai;
                    foreach (bool doc in new[] { false, true })
                    {
                        List<Point2d> v = doc ? doiTruc : q; // u dọc phương dời, w phương kia
                        double u = doc ? c.Y : c.X, w = doc ? c.X : c.Y, u0, u1;
                        double[] kh = KhoangNgang(v, w).FirstOrDefault(x => x[0] <= u && x[1] >= u);
                        if (kh == null) continue;
                        PhanPhong(v, doc ? q : doiTruc, u, w, kh, out u0, out u1);
                        double d = (u0 + u1) / 2 - u;
                        Func<double, Point2d> toi = t => doc ? new Point2d(c.X, c.Y + t) : new Point2d(c.X + t, c.Y);
                        Func<double, bool> kin = t => { luoi[i] = toi(t); bool ok = DiemHo(q, luoi, hx, hy, phu).Count == 0 && KeXa(luoi, buoc) <= xaCu; luoi[i] = c; return ok; };
                        if (!kin(d))
                        {
                            double a = 0, b = d; // ô phủ lồi nên các chỗ còn phủ kín là một đoạn liền từ 0
                            for (int n = 0; n < 16; n++) { double g = (a + b) / 2; if (kin(g)) a = g; else b = g; }
                            d = chan > 0 ? Math.Sign(a) * Math.Floor(Math.Abs(a) / chan + 1e-3) * chan : a;
                            if (!kin(d)) continue;
                        }
                        double xa = Math.Min(u + d - kh[0], kh[1] - u - d) - Math.Min(u - kh[0], kh[1] - u); // xa hai tường của phương này thêm bao nhiêu
                        if (xa > loi && KhoangBien(q, toi(d)) >= bien) { loi = xa; tot = toi(d); }
                    }
                    if (tot != c) { luoi[i] = tot; doi = true; }
                }
                if (!doi) break;
            }
        }

        /// Phần phòng chứa (u, w) dọc phương u: đi từ u ra hai phía, dừng ở đỉnh vùng mà khoảng trống phương kia rộng hơn 1,5 lần chỗ đang đứng (miệng nhánh:
        /// nhánh 1,4 m vào phòng 4,7 m là 3,4 lần; gờ tường, hộp, khấc WC sâu tới 1/3 phòng thì dưới 1,5 lần, vẫn một phần phòng). kh = khoảng trống tường – tường.
        static void PhanPhong(List<Point2d> v, List<Point2d> vNgang, double u, double w, double[] kh, out double u0, out double u1)
        {
            List<double> moc = v.Select(p => p.X).Where(x => x > kh[0] && x < kh[1]).Concat(kh).Distinct().OrderBy(x => x).ToList();
            Func<int, double> rong = i => { double[] k = KhoangNgang(vNgang, (moc[i] + moc[i + 1]) / 2).FirstOrDefault(x => x[0] <= w && x[1] >= w); return k == null ? 0 : k[1] - k[0]; };
            int o = Math.Max(0, Math.Min(moc.Count - 2, moc.FindLastIndex(x => x <= u))), a = o, b = o;
            double goc = 1.5 * rong(o);
            while (a > 0 && rong(a - 1) <= goc) a--;
            while (b < moc.Count - 2 && rong(b + 1) <= goc) b++;
            u0 = moc[a]; u1 = moc[b + 1];
        }

        /// Khoá ô lưới băm: hai ô trong cùng vùng 5 x 5 ô không bao giờ trùng khoá.
        static long KhoaO(Point2d p, double wx, double wy)
        {
            return (long)Math.Floor(p.X / wx) * 2654435761L + (long)Math.Floor(p.Y / wy);
        }

        /// Chỉ mục thiết bị theo ô 2hx x 2hy (review 15/11, vẽ mượt): thiết bị phủ p (lệch ≤ hx + e) hay cách thiết bị khác ≤ 2hx, 2hy
        /// đều nằm trong 3 x 3 ô quanh nó. Chỉ số thiết bị trong mỗi ô tăng dần.
        class ChiMucLuoi
        {
            readonly List<Point2d> luoi;
            readonly double wx, wy;
            readonly Dictionary<long, List<int>> o = new Dictionary<long, List<int>>();
            public ChiMucLuoi(List<Point2d> luoi, double hx, double hy)
            {
                this.luoi = luoi; wx = 2 * hx; wy = 2 * hy;
                for (int i = 0; i < luoi.Count; i++)
                {
                    long k = KhoaO(luoi[i], wx, wy);
                    List<int> l;
                    if (!o.TryGetValue(k, out l)) { l = new List<int>(); o[k] = l; }
                    l.Add(i);
                }
            }
            /// Chỉ số các thiết bị trong 3 x 3 ô quanh p, tăng dần.
            public List<int> Gan(Point2d p)
            {
                List<int> kq = new List<int>();
                long ix = (long)Math.Floor(p.X / wx), iy = (long)Math.Floor(p.Y / wy);
                for (long a = ix - 1; a <= ix + 1; a++)
                    for (long b = iy - 1; b <= iy + 1; b++)
                    {
                        List<int> l;
                        if (o.TryGetValue(a * 2654435761L + b, out l)) kq.AddRange(l);
                    }
                kq.Sort();
                return kq;
            }
            public bool CoPhu(Point2d p, Func<Point2d, Point2d, bool> phu)
            {
                foreach (int i in Gan(p)) if (phu(p, luoi[i])) return true;
                return false;
            }
        }

        /// Điểm trong vùng chưa được ô phủ nào chứa, tìm CHÍNH XÁC: mỗi khe hở (vùng trừ hợp các ô chữ nhật) có một đỉnh là đỉnh vùng,
        /// giao cạnh vùng với cạnh ô, hoặc giao cạnh hai ô; thử 4 điểm lệch chéo rất nhỏ quanh từng đỉnh đó.
        static List<Point2d> DiemHo(List<Point2d> q, List<Point2d> luoi, double hx, double hy, Func<Point2d, Point2d, bool> phu)
        {
            double eps = 1e-4 * (hx + hy);
            ChiMucLuoi cl = new ChiMucLuoi(luoi, hx, hy);
            List<Point2d> dinh = new List<Point2d>(q);
            for (int i = 0, j = q.Count - 1; i < q.Count; j = i++)
            {
                Point2d a = q[j];
                Vector2d ab = q[i] - a;
                foreach (Point2d c in luoi)
                {
                    foreach (double x in new[] { c.X - hx, c.X + hx })
                        if (Math.Abs(ab.X) > 1e-12)
                        {
                            double t = (x - a.X) / ab.X, y = a.Y + t * ab.Y;
                            if (t >= 0 && t <= 1 && Math.Abs(y - c.Y) <= hy) dinh.Add(new Point2d(x, y));
                        }
                    foreach (double y in new[] { c.Y - hy, c.Y + hy })
                        if (Math.Abs(ab.Y) > 1e-12)
                        {
                            double t = (y - a.Y) / ab.Y, x = a.X + t * ab.X;
                            if (t >= 0 && t <= 1 && Math.Abs(x - c.X) <= hx) dinh.Add(new Point2d(x, y));
                        }
                }
            }
            foreach (Point2d c in luoi)
                foreach (int k in cl.Gan(c)) // cùng thứ tự với quét hết danh sách: chỉ số tăng dần
                {
                    Point2d d = luoi[k];
                    if (Math.Abs(c.X - d.X) <= 2 * hx && Math.Abs(c.Y - d.Y) <= 2 * hy)
                        foreach (double x in new[] { c.X - hx, c.X + hx })
                            foreach (double y in new[] { d.Y - hy, d.Y + hy })
                                if (Math.Abs(x - d.X) <= hx && Math.Abs(y - c.Y) <= hy) dinh.Add(new Point2d(x, y));
                }
            List<Point2d> kq = new List<Point2d>();
            foreach (Point2d p in dinh)
                foreach (Vector2d v in new[] { new Vector2d(eps, eps), new Vector2d(-eps, eps), new Vector2d(eps, -eps), new Vector2d(-eps, -eps) })
                {
                    Point2d m = p + v;
                    if (TrongDaGiac(q, m) && !cl.CoPhu(m, phu)) kq.Add(m);
                }
            return kq;
        }

        /// Góc lồi của vùng và thiết bị gần nó nhất: kích thước chéo góc như bản mẫu (TCVN 7568-14 Hình 2: 7,2 m), không vẽ vòng tròn.
        /// shortcut: không xét đường chéo có cắt tường không (vùng lõm sâu), cần thì lọc thiết bị nhìn thấy góc.
        static List<Point2d[]> CheoGoc(List<Point2d> vung, List<Point3d> diem)
        {
            List<Point2d[]> kq = new List<Point2d[]>();
            if (diem.Count == 0) return kq;
            double s = 0;
            for (int i = 0, j = vung.Count - 1; i < vung.Count; j = i++) s += vung[j].X * vung[i].Y - vung[i].X * vung[j].Y;
            for (int i = 0; i < vung.Count; i++)
            {
                Point2d a = vung[(i + vung.Count - 1) % vung.Count], b = vung[i], c = vung[(i + 1) % vung.Count];
                Vector2d u = b - a, v = c - b;
                double x = u.X * v.Y - u.Y * v.X;
                if (x * s <= 1e-9 * u.Length * v.Length * Math.Abs(s)) continue; // góc lõm hoặc thẳng hàng
                Point3d gan = diem.OrderBy(p => (p.X - b.X) * (p.X - b.X) + (p.Y - b.Y) * (p.Y - b.Y)).First();
                kq.Add(new[] { b, new Point2d(gan.X, gan.Y) });
            }
            return kq;
        }

        /// Lưới thiết bị trong một vùng (đa giác). Lưới tính theo hộp bao (xoay gocDo nếu phòng nghiêng), bỏ điểm ngoài đa giác,
        /// rồi tự kiểm vùng hở: điểm nào trong vùng xa mọi thiết bị hơn nửa đường chéo ô lưới cho phép thì tính là hở.
        /// dt > 0 (đơn vị bản vẽ bình phương) = diện tích bảo vệ tối đa của một thiết bị. Rải theo bước tối đa thì lấy số cột × số hàng ÍT thiết bị nhất
        /// mà ô lưới không vượt dt (hoà thì lấy ô vuông hơn): 16 × 12 m, s 4 m, dt 12 m2 ra 4 × 4 (bước 4000 × 3000), không phải 4 × 3 (16 m2) hay 5 × 4.
        /// lex, ley: cách tường (xem ChiaBuoc), số âm = mặc định. theoHang: mỗi hàng chia lại theo bề rộng trống thật của hàng đó
        /// (giao đường ngang của hàng với đa giác, phòng chữ L có WC): số thiết bị như lưới chung (hàng rộng bằng vùng ra đúng lưới chung),
        /// thêm thiết bị khi ô của hàng vượt dt; với "buoc" ô của hàng có thể vượt dt: k.O = ô lớn nhất của các hàng để nơi gọi báo lỗi.
        /// Sau lưới, PhuKin thêm thiết bị cho tới khi MỌI điểm của vùng (góc nhọn, cạnh xiên, phần lõm) nằm trong ô phủ của một thiết bị.
        /// tuongMax > 0: cách tường tối đa theo tiêu chuẩn; cachMin > 0: mọi thiết bị trong vùng, cách mọi cạnh ít nhất bấy nhiêu (đơn vị bản vẽ;
        /// DoiVao, trừ khe hẹp hơn 2 cachMin: đặt giữa khe).
        static LuoiRai LuoiVung(List<Point2d> vung, double sx, double sy, double bx, double by, double lex, double ley, double chan, double dt, double gocDo, bool theoHang,
            double tuongMax, double cachMin)
        {
            double a = gocDo * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            List<Point2d> q = vung.Select(p => new Point2d(p.X * c + p.Y * s, -p.X * s + p.Y * c)).ToList();
            double x0 = q.Min(p => p.X), x1 = q.Max(p => p.X), y0 = q.Min(p => p.Y), y1 = q.Max(p => p.Y);
            if (x1 - x0 < 1e-6 || y1 - y0 < 1e-6) throw new System.Exception("vùng suy biến (rộng hoặc cao bằng 0)");
            double W = x1 - x0, H = y1 - y0;
            int nx0 = 0, ny0 = 0;
            if (dt > 0 && bx <= 0)
            {
                int ax = Math.Max(1, (int)Math.Ceiling(W / sx - 1e-9)), ay = Math.Max(1, (int)Math.Ceiling(H / sy - 1e-9));
                for (int nx = ax; nx <= ax + 5000; nx++) // quá 5000 thiết bị thì phép chặn bên dưới báo lỗi
                {
                    int ny = Math.Max(ay, (int)Math.Ceiling(W / nx * H / dt - 1e-9));
                    if (nx0 == 0 || (long)nx * ny < (long)nx0 * ny0
                        || ((long)nx * ny == (long)nx0 * ny0 && Math.Abs(W / nx - H / ny) < Math.Abs(W / nx0 - H / ny0) - 1e-9)) { nx0 = nx; ny0 = ny; }
                    if (ny == ay) break; // thêm cột nữa chỉ thêm thiết bị
                }
            }
            LuoiRai k = new LuoiRai();
            double ch = chan, lex0 = lex;
            // Vượt dt (chỉ khi rải theo bước tối đa): lần 2 bỏ làm tròn theo "chan" (dư dồn ra tường làm ô sát tường lớn),
            // lần 3 bỏ cả "le" (chia đều, luôn đạt dt nhờ số cột × số hàng đã chọn ở trên).
            for (int lan = 0; lan < 3; lan++)
            {
                if (lan > 0) ch = 0;
                if (lan == 2) { lex = -1; ley = -1; }
                ChiaBuoc(W, sx, bx, lex, ch, nx0, out k.Nx, out k.Bx, out k.Tx);
                ChiaBuoc(H, sy, by, ley, ch, ny0, out k.Ny, out k.By, out k.Ty);
                if (!(dt > 0 && bx <= 0 && ORai(k) > dt * (1 + 1e-9))) break;
            }
            k.O = ORai(k);
            double oHang = 0, sy0 = k.Ny > 1 ? Math.Max(k.By, 2 * k.Ty) : 2 * k.Ty; // Sy của mọi hàng
            Func<int, double, double, double> oCuaHang = (n, b, t) => (n > 1 ? Math.Max(b, 2 * t) : 2 * t) * sy0;
            // Chặn bước gõ nhầm đơn vị (vd 4 thay vì 4000 trong bản vẽ mm): không để AutoCAD treo vì chèn hàng triệu block.
            if ((long)k.Nx * k.Ny > 5000) throw new System.Exception("bước quá nhỏ so với vùng (" + k.Nx + " x " + k.Ny + " thiết bị): kiểm đơn vị của bước và của bản vẽ");
            List<Point2d> luoi = new List<Point2d>();
            for (int j = 0; j < k.Ny; j++)
            {
                double y = y0 + k.Ty + j * k.By;
                if (theoHang)
                    foreach (double[] kh in KhoangNgang(q, y))
                    {
                        int n; double b, t, w = kh[1] - kh[0];
                        if (bx > 0) ChiaBuoc(w, 0, bx, lex, 0, 0, out n, out b, out t);
                        else if (w >= W - 1e-6) { n = k.Nx; b = k.Bx; t = k.Tx; } // hàng rộng bằng vùng: đúng lưới chung (cả vị trí)
                        else
                            // Hàng hẹp: từ 1 thiết bị (ChiaBuoc tự đủ bước ≤ s), ba lần thử như vòng "lan" ở trên, vượt dt thì thêm một thiết bị.
                            for (int nMin = 1; ; nMin = n + 1)
                            {
                                ChiaBuoc(w, sx, 0, lex0, chan, nMin, out n, out b, out t);
                                if (dt <= 0 || oCuaHang(n, b, t) <= dt * (1 + 1e-9)) break;
                                ChiaBuoc(w, sx, 0, lex0, 0, nMin, out n, out b, out t);
                                if (oCuaHang(n, b, t) <= dt * (1 + 1e-9)) break;
                                ChiaBuoc(w, sx, 0, -1, 0, nMin, out n, out b, out t);
                                if (oCuaHang(n, b, t) <= dt * (1 + 1e-9) || n > 5000) break;
                            }
                        oHang = Math.Max(oHang, oCuaHang(n, b, t));
                        for (int i = 0; i < n; i++) luoi.Add(new Point2d(kh[0] + t + i * b, y));
                    }
                else
                    for (int i = 0; i < k.Nx; i++)
                    {
                        Point2d p = new Point2d(x0 + k.Tx + i * k.Bx, y);
                        if (TrongDaGiac(q, p)) luoi.Add(p);
                    }
            }

            // Ô phủ của một thiết bị: ±hx, ±hy quanh nó (cách tường tối đa theo từng phương). Theo "s": s / 2; theo "buoc": như lưới chữ nhật
            // (nửa bước hoặc cách tường của lưới, lấy số lớn); có "tuongMax" (trị số tiêu chuẩn) thì không vượt số đó.
            double hx = sx > 0 && bx <= 0 ? sx / 2 : Math.Max(k.Bx / 2, k.Tx), hy = sy > 0 && by <= 0 ? sy / 2 : Math.Max(k.By / 2, k.Ty);
            if (tuongMax > 0) { hx = Math.Min(hx, tuongMax); hy = Math.Min(hy, tuongMax); }
            if (oHang > 0) k.O = oHang;
            // Người dùng 19/11: lưới chia theo hộp bao (hoặc theo hàng) có thể nằm sát / ngoài cạnh xiên, khe hẹp: dời vào trong vùng
            // cách mọi cạnh >= cachMin (lệch hàng, cột cũng được) rồi mới phủ kín, chỗ hở do dời thì PhuKin thêm thiết bị.
            // Bước tối đa thuần tiêu chuẩn (không "buoc", "dt", "le", "theo_hang" của người gọi): dời hàng / cột thay cho đầu bù, rồi đưa đầu lẻ về giữa phòng.
            bool tuDo = bx <= 0 && by <= 0 && dt <= 0 && lex < 0 && ley < 0 && !theoHang;
            if (cachMin > 0) DoiVaoVung(q, luoi, cachMin);
            int nLuoi = luoi.Count;
            k.Ho = PhuKin(q, luoi, hx, hy, cachMin);
            if (tuDo && luoi.Count > nLuoi && k.Nx * k.Ny <= DOI_HANG_TOI_DA) DoiHang(q, luoi, k, x0 + k.Tx, y0 + k.Ty, hx, hy, cachMin);
            if (tuDo && k.Ho == 0) CanGiua(q, luoi, k, hx, hy, chan, cachMin);
            foreach (Point2d p in luoi) k.Diem.Add(new Point3d(p.X * c - p.Y * s, p.X * s + p.Y * c, 0));
            return k;
        }

        /// Đoạn từ điểm bắt buộc ra tường mút dài Lw: thêm k điểm ít nhất để bước ≤ s và cách tường ≤ s / 2. Cách tường bằng nửa bước;
        /// có le (>= 0) thì dàn bước tới s cho cách tường gần le. Trả khoảng cách từng điểm thêm tới điểm bắt buộc.
        static List<double> DauMut(double Lw, double s, double le, out double b, out double t)
        {
            int k = Math.Max(0, (int)Math.Ceiling(Lw / s - 0.5 - 1e-9));
            b = k == 0 ? 0 : le >= 0 ? Math.Min(s, (Lw - Math.Min(le, s / 2)) / k) : Lw / (k + 0.5);
            t = Lw - k * b;
            List<double> kq = new List<double>();
            for (int i = 1; i <= k; i++) kq.Add(i * b);
            return kq;
        }

        /// Rải dọc đường tim hành lang. Đỉnh giữa của tim là điểm đặt bắt buộc (góc, chỗ giao hành lang; đỉnh thẳng hàng cũng được);
        /// tim khép kín (đỉnh cuối trùng đỉnh đầu) thì mọi đỉnh bắt buộc. Giữa hai điểm bắt buộc chia đều theo chiều dài dọc tim, bước ≤ s.
        /// Hai đầu tim hở là tường mút (DauMut). Không có điểm bắt buộc thì chia như rai theo s. tuong: cách hai tường mút (tim kín thì rỗng).
        static List<Point3d> RaiTim(List<Point3d> tim, double s, double le, out double bMax, out double[] tuong)
        {
            List<double> mot = new List<double> { 0 }; // chiều dài dọc tim tới từng đỉnh
            for (int i = 0; i + 1 < tim.Count; i++) mot.Add(mot[i] + tim[i].DistanceTo(tim[i + 1]));
            double L = mot[mot.Count - 1];
            if (L < 1e-6) throw new System.Exception("\"tim\" dài bằng 0");
            bool kin = tim.Count > 3 && tim[0].DistanceTo(tim[tim.Count - 1]) < 1e-6;
            List<double> bb = mot.Skip(kin ? 0 : 1).Take(mot.Count - (kin ? 1 : 2)).ToList();
            List<double> vt = new List<double>();
            bMax = 0;
            tuong = new double[0];
            if (bb.Count == 0)
            {
                int n; double b, t;
                ChiaBuoc(L, s, 0, le, 0, 0, out n, out b, out t);
                for (int i = 0; i < n; i++) vt.Add(t + i * b);
                bMax = n > 1 ? b : 0;
                tuong = new[] { t, t };
            }
            else
            {
                if (kin) bb.Add(bb[0] + L); // đi hết vòng về điểm đầu
                for (int i = 0; i + 1 < bb.Count; i++)
                {
                    double d = bb[i + 1] - bb[i];
                    if (d < 1e-6) continue; // đỉnh trùng nhau
                    int n = (int)Math.Ceiling(d / s - 1e-9);
                    for (int j = 0; j < n; j++) vt.Add(bb[i] + j * d / n);
                    bMax = Math.Max(bMax, d / n);
                }
                if (!kin)
                {
                    double dau = bb[0], cuoi = bb[bb.Count - 1], b0, b1, t0, t1;
                    vt.Add(cuoi);
                    vt.AddRange(DauMut(dau, s, le, out b0, out t0).Select(x => dau - x));
                    vt.AddRange(DauMut(L - cuoi, s, le, out b1, out t1).Select(x => cuoi + x));
                    bMax = Math.Max(bMax, Math.Max(b0, b1));
                    tuong = new[] { t0, t1 };
                }
            }
            List<Point3d> kq = new List<Point3d>();
            foreach (double x0 in vt.OrderBy(x => x))
            {
                double x = x0 >= L ? x0 - L : x0;
                int i = 0;
                while (i + 2 < mot.Count && x > mot[i + 1]) i++;
                double d = mot[i + 1] - mot[i];
                kq.Add(d < 1e-9 ? tim[i] : tim[i] + (tim[i + 1] - tim[i]) * ((x - mot[i]) / d));
            }
            return kq;
        }

        /// Đọc "s" hoặc "buoc": một số (dùng cho cả hai phương) hoặc [x, y]. Không có thì trả 0.
        static void HaiSo(Dictionary<string, object> o, string k, out double x, out double y)
        {
            object v = Lay(o, k);
            IList l = v as IList;
            x = 0; y = 0;
            if (v == null) return;
            if (l != null)
            {
                if (l.Count < 2) throw new System.Exception("\"" + k + "\" phải là một số hoặc [x,y]");
                x = D(l[0]); y = D(l[1]);
            }
            else { x = D(v); y = x; }
            if (x <= 0 || y <= 0) throw new System.Exception("\"" + k + "\" phải > 0");
        }

        /// Các vùng của thao tác: "vung" (một đa giác), "hop" (chữ nhật), hoặc mọi polyline kín trên layer "l"
        /// (mặc định PCCC_VUNG; có "hop" thì chỉ lấy polyline nằm trọn trong hộp).
        static List<List<Point2d>> VungOp(GoiSpec g, Dictionary<string, object> o)
        {
            List<List<Point2d>> kq = new List<List<Point2d>>();
            if (Lay(o, "vung") != null)
            {
                List<Point2d> d = DsP(g, Lay(o, "vung"), "vung").Select(p => new Point2d(p.X, p.Y)).ToList();
                if (d.Count < 3) throw new System.Exception("\"vung\" cần ít nhất 3 đỉnh");
                kq.Add(d);
                return kq;
            }
            double[] h = HopOp(g, o);
            if (h != null && Lay(o, "l") == null)
            {
                kq.Add(new List<Point2d> { new Point2d(h[0], h[1]), new Point2d(h[2], h[1]), new Point2d(h[2], h[3]), new Point2d(h[0], h[3]) });
                return kq;
            }
            foreach (Entity e in Loc(g, LayChu(o, "l", "PCCC_VUNG"), h))
            {
                Polyline pl = e as Polyline;
                if (KinPl(pl)) kq.Add(DinhPl(pl));
            }
            if (kq.Count == 0)
                throw new System.Exception("không có vùng để rải: đưa \"vung\" [[x,y],...] hoặc \"hop\" [x1,y1,x2,y2], hoặc vẽ polyline kín trên layer \"l\" (mặc định PCCC_VUNG)");
            return kq;
        }

        /// Trị số rải theo tiêu chuẩn của mã thiết bị (03_DU_LIEU/khoang_cach_rai.json ở gốc repo, build.bat chép cạnh DLL; đơn vị m):
        /// s, tuong, tuong_min, r, h_max, can_cu. Không có dòng cho mã thì trả null. h > 0 (chiều cao trần, m) vượt h_max của mọi dòng thì báo lỗi.
        static Dictionary<string, object> TieuChuanRai(string ma, double h)
        {
            string f = Path.Combine(ThuMuc, "khoang_cach_rai.json");
            if (!File.Exists(f)) return null;
            Dictionary<string, object> d;
            try { d = new JavaScriptSerializer().DeserializeObject(File.ReadAllText(f, Encoding.UTF8)) as Dictionary<string, object>; }
            catch (System.Exception ex) { throw new System.Exception("khoang_cach_rai.json sai cú pháp: " + ex.Message); }
            IList ds = d == null ? null : Lay(d, "thiet_bi") as IList;
            if (ds == null) return null;
            List<Dictionary<string, object>> cuaMa = ds.OfType<Dictionary<string, object>>()
                .Where(x => Lay(x, "ma") is IList && ((IList)Lay(x, "ma")).Cast<object>().Any(y => string.Equals(y as string, ma, StringComparison.OrdinalIgnoreCase))).ToList();
            if (cuaMa.Count == 0) return null;
            Dictionary<string, object> kq = cuaMa.FirstOrDefault(x => h <= 0 || Lay(x, "h_max") == null || h <= D(Lay(x, "h_max")) + 1e-9);
            if (kq == null)
                throw new System.Exception(string.Format(CultureInfo.InvariantCulture, "trần cao {0} m vượt chiều cao tối đa của {1} theo {2}: chọn loại thiết bị khác",
                    h, ma, LayChu(cuaMa[0], "can_cu", "khoang_cach_rai.json")));
            return kq;
        }

        static void OpRai(GoiSpec g, Dictionary<string, object> o)
        {
            string ma = LayChu(o, "ma", "");
            VatTu v = TimMa(g.Dm, ma);
            if (v == null || v.loai != "block") throw new System.Exception("mã thiết bị không có trong danh mục: " + ma);
            double sx, sy, bx, by;
            HaiSo(o, "s", out sx, out sy);
            HaiSo(o, "buoc", out bx, out by);
            double m = HeSoMet(g.Db), k = 0.001 / m, goc = LaySo(o, "goc", 0), dt = LaySo(o, "dt", 0) / (m * m);
            // Không có "s", "buoc": lấy bước tối đa theo tiêu chuẩn của mã thiết bị (và chiều cao trần "h"); "s" người gọi đưa vào thì dùng số đó.
            Dictionary<string, object> tc = TieuChuanRai(ma, LaySo(o, "h", 0));
            double tuongMax = 0, cachMin = CachMinRai(tc, m);
            // shortcut: thao tác spec chỉ rải điểm; tia chiếu (vẽ tia nối hai tường) mới có ở lệnh PCCC_RAI, khi AI cần thì chuyển TiaVung sang đây.
            if (sx <= 0 && bx <= 0 && tc != null && LayChu(tc, "kieu", "") == "tia")
                throw new System.Exception("mã " + ma + " là đầu báo tia chiếu: rải bằng lệnh PCCC_RAI (vẽ tia nối hai tường); thao tác rai chỉ rải điểm");
            if (sx <= 0 && bx <= 0 && tc != null) { sx = sy = D(Lay(tc, "s")) / m; tuongMax = LaySo(tc, "tuong", 0) / m; }
            if (sx <= 0 && bx <= 0)
                throw new System.Exception("rai cần \"s\" (bước tối đa) hoặc \"buoc\" (bước đúng) lấy theo quy chuẩn áp dụng: mã " + ma + " chưa có trị số trong 03_DU_LIEU/khoang_cach_rai.json");
            bool ktCheo = "cheo".Equals(Lay(o, "kt") as string); // kt:"cheo" = chuỗi + dim chéo góc lồi; kt:true = theo trang Cài đặt
            bool kt = (ktCheo || (!(Lay(o, "kt") is string) && LayCo(o, "kt", false))) && goc == 0;
            // "le": một số hoặc [x, y], cách tường theo từng phương; không có = mặc định (-1).
            double lex = -1, ley = -1;
            if (Lay(o, "le") != null)
            {
                IList ll = Lay(o, "le") as IList;
                lex = D(ll != null ? ll[0] : Lay(o, "le"));
                ley = ll != null && ll.Count > 1 ? D(ll[1]) : lex;
                if (lex < 0 || ley < 0) throw new System.Exception("\"le\" phải >= 0");
            }
            g.DiemRai = new List<List<Point3d>>();
            g.VungRai = new List<List<Point2d>>();
            if (Lay(o, "tim") != null)
            {
                // Hành lang: rải dọc đường tim, đỉnh giữa là điểm bắt buộc (RaiTim). Không xét dt (plugin không biết bề rộng hành lang).
                if (sx <= 0) throw new System.Exception("rai theo \"tim\" cần \"s\" (bước tối đa)");
                List<Point3d> tim = DsP(g, Lay(o, "tim"), "tim");
                if (tim.Count < 2) throw new System.Exception("\"tim\" cần ít nhất 2 điểm");
                double bMax;
                double[] tuong;
                List<Point3d> ps = RaiTim(tim, sx, lex, out bMax, out tuong);
                if (ps.Count > 5000) throw new System.Exception("bước quá nhỏ so với chiều dài tim (" + ps.Count + " thiết bị): kiểm đơn vị");
                foreach (Point3d p in ps)
                {
                    ChenThietBi(g.Db, g.Tr, v, p, k, 0);
                    g.Ve++;
                    MoHop(g, new Extents3d(p, p));
                }
                g.DiemRai.Add(ps);
                g.VungRai.Add(null); // không có đa giác: "qua" của tuyen sau nhận mọi điểm
                if (g.KqRai.Count < DOC_TOI_DA)
                    g.KqRai.Add(new Dictionary<string, object> { { "n", ps.Count }, { "bx", Lt(bMax) }, { "tuong", tuong.Select(x => Lt(x)).ToArray() } });
                return;
            }
            // Tính lưới MỌI vùng trước, đạt hết mới chèn: vùng sau lỗi thì không để lại thiết bị của vùng trước (gửi lại thao tác không rải trùng).
            List<List<Point2d>> vung = VungOp(g, o);
            List<LuoiRai> luoi = new List<LuoiRai>();
            foreach (List<Point2d> d in vung)
            {
                Func<List<Point2d>, LuoiRai> luoiMot = x => LuoiVung(x, sx, sy, bx, by, lex, ley, LaySo(o, "chan", 0.05 / m), dt, goc, LayCo(o, "theo_hang", false), tuongMax, cachMin);
                LuoiRai r = goc == 0 ? LuoiTach(d, m, PhuHoc(sx, sy, bx, by, dt, lex, ley, LayCo(o, "theo_hang", false), tuongMax), luoiMot) : luoiMot(d); // vùng chữ L / T: từng mảnh chữ nhật (người dùng 25/11)
                // Chỉ xảy ra khi rải theo "buoc": bước đúng là của người gọi, plugin không tự sửa.
                if (dt > 0 && r.O > dt * (1 + 1e-9))
                    throw new System.Exception(string.Format(CultureInfo.InvariantCulture,
                        "vùng {4}: \"buoc\" {0} x {1} cho diện tích bảo vệ một thiết bị {2} m2, vượt \"dt\" {3} m2: giảm \"buoc\", hoặc dùng \"s\" để plugin tự chia; chưa rải vùng nào",
                        Lt(r.Bx), Lt(r.By), Math.Round(r.O * m * m, 2), LaySo(o, "dt", 0), luoi.Count + 1));
                luoi.Add(r);
            }
            for (int j = 0; j < vung.Count; j++)
            {
                List<Point2d> d = vung[j];
                LuoiRai r = luoi[j];
                foreach (Point3d p in r.Diem)
                {
                    ChenThietBi(g.Db, g.Tr, v, p, k, 0);
                    g.Ve++;
                    MoHop(g, new Extents3d(p, p));
                }
                g.DiemRai.Add(r.Diem);
                g.VungRai.Add(d);
                if (kt && r.Diem.Count > 0) KtRai(g, d, r, ktCheo);
                if (g.KqRai.Count < DOC_TOI_DA)
                    g.KqRai.Add(new Dictionary<string, object> { { "n", r.Diem.Count }, { "nx", r.Nx }, { "ny", r.Ny }, { "bx", Lt(r.Bx) }, { "by", Lt(r.By) },
                        { "tuong", new double[] { Lt(r.Tx), Lt(r.Ty) } }, { "m2", Math.Round(r.O * m * m, 2) }, { "ho", r.Ho },
                        { "cheo", Lt(CheoGoc(d, r.Diem).Select(c => c[0].GetDistanceTo(c[1])).DefaultIfEmpty(0).Max()) } });
                if (r.Manh != null && g.KqRai.Count > 0 && g.KqRai.Count <= DOC_TOI_DA) ((Dictionary<string, object>)g.KqRai[g.KqRai.Count - 1])["manh"] = r.Manh.Count;
            }
        }

        /// Thao tác spec "rai_phong" = lệnh PCCC_RAI chạy không hỏi (máy chủ MCP, Bot chat): cùng lõi RaiLoi nên vùng dựng ra y như "Enter mọi phòng"
        /// (GopMatNho, bỏ WC, sảnh thang, buồng thang, ngoài trục...). Quét chọn = mọi đối tượng GIAO "hop" (hoặc handle "chon"); có polyline kín
        /// PCCC_VUNG trong vùng chọn thì rải theo vùng đó (vùng đã duyệt). "p": bấm điểm từng phòng thay cho mọi phòng. "chi_vung": chỉ dựng vùng, chưa rải.
        /// Trần: "h" (m), "k" 50–100 %, "loai_tran" CoTran | KhongTran | MaiKeo (KhongTran chia khoang theo dầm có thông số: op dam / PCCC_GANDAM).
        static void OpRaiPhong(GoiSpec g, Dictionary<string, object> o)
        {
            string ma = LayChu(o, "ma", "");
            blockKhongHop = null;
            VatTu v = TimMa(g.Dm, ma);
            if (v == null || v.loai != "block") throw new System.Exception("mã thiết bị không có trong danh mục: " + ma);
            Func<object, double[]> motHop = x => { double[] h0 = HopOp(g, new Dictionary<string, object> { { "hop", x } }); if (h0 == null) throw new System.Exception("\"hop\", \"hop_tren\": mỗi khung phải là [x1,y1,x2,y2]"); return h0; };
            IList dsHop = Lay(o, "hop") as IList;
            List<double[]> khung = dsHop != null && dsHop.Count > 0 && dsHop[0] is IList ? dsHop.Cast<object>().Select(motHop).ToList() : null;
            bool tatTren = Lay(o, "hop_tren") is bool; // "hop_tren": false = không tự tìm tầng trên
            double[] hopTren = Lay(o, "hop_tren") != null && !tatTren ? motHop(Lay(o, "hop_tren")) : null;
            Func<List<double[]>, double[]> trum = l => new[] { l.Min(h0 => h0[0]), l.Min(h0 => h0[1]), l.Max(h0 => h0[2]), l.Max(h0 => h0[3]) };
            double[] hop = khung != null ? trum(khung) : HopOp(g, o);
            if (hopTren != null && hop == null) throw new System.Exception("\"hop_tren\" phải đi với \"hop\" (khung mặt bằng cần rải)");
            if (khung == null && hop != null) khung = new List<double[]> { hop };
            if (hopTren != null && khung.Any(h0 => Math.Min(h0[2], hopTren[2]) > Math.Max(h0[0], hopTren[0]) && Math.Min(h0[3], hopTren[3]) > Math.Max(h0[1], hopTren[1])))
                throw new System.Exception("\"hop_tren\" chồng lên \"hop\": hai khung phải là hai mặt bằng tầng khác nhau, không giao nhau");
            HashSet<string> chon = null;
            if (Lay(o, "chon") != null)
                chon = new HashSet<string>(DS(Lay(o, "chon"), "chon").Cast<object>().Select(x => Convert.ToString(x, CultureInfo.InvariantCulture).Trim().ToUpperInvariant()));
            if (hop == null && chon == null) throw new System.Exception("rai_phong cần \"hop\" [x1,y1,x2,y2] (vùng quét chọn mặt bằng) hoặc \"chon\" [handle,...]");
            ObjectId[] ids = (khung ?? new List<double[]> { null }).SelectMany(h0 => Loc(g, null, h0, chon, true)).Select(e => e.ObjectId).Distinct().ToArray();
            ids = BoDauSoat(g.Db, ids);
            if (ids.Length == 0) throw new System.Exception("vùng chọn không có đối tượng nào");
            if (Lay(o, "net_mau") != null || Lay(o, "net_dam") != null || Lay(o, "bxh") != null)
                throw new System.Exception("rai_phong chưa nhận nét phân vùng mẫu / nét dầm mẫu / cỡ dầm chung: gán cỡ dầm bằng op dam (h:[handle], bxh) rồi loai_tran KhongTran");

            TuyChonRai t = new TuyChonRai();
            t.Cach = CachOp(o);
            double m = HeSoMet(g.Db), h = LaySo(o, "h", 0);
            t.Db = g.Db; t.V = v; t.M = m; t.K = 0.001 / m; t.CachMin = CachMinRai(null, m);
            int heSo = (int)Math.Round(LaySo(o, "k", 100));
            if (heSo < 50 || heSo > 100) throw new System.Exception("\"k\" (mức tối ưu, %) phải trong 50–100");
            t.LoaiTran = Array.IndexOf(LOAI_TRAN, LayChu(o, "loai_tran", "CoTran"));
            if (t.LoaiTran < 0 || t.LoaiTran == 2)
                throw new System.Exception("\"loai_tran\" phải là CoTran, KhongTran hoặc MaiKeo (HonHop: vẽ vùng PCCC_VUNG rồi rải bằng lệnh PCCC_RAI)");
            double daySan = LaySo(o, "day_san", 0) / 1000;
            t.Tc = TieuChuanRai(ma, h);
            if (t.Tc != null)
            {
                t.S = D(Lay(t.Tc, "s")) * heSo / 100.0 / m;
                t.TuongMax = LaySo(t.Tc, "tuong", 0) * heSo / 100.0 / m;
                t.CachMin = CachMinRai(t.Tc, m);
                t.Tia = LayChu(t.Tc, "kieu", "") == "tia";
                if (t.LoaiTran > 0)
                {
                    Dictionary<string, object> dam = Lay(t.Tc, "dam") as Dictionary<string, object>;
                    if (dam != null) t.S *= LaySo(dam, "he_so", 1);
                    else { t.KhoangDam = true; t.HTran = h; }
                }
            }
            else
            {
                // Mã chưa có trị số tiêu chuẩn (sprinkler...): người gọi đưa "s" (m), "dt" (m2), "le" (m) theo TCVN đang áp dụng, như lệnh gõ tay.
                double sm = LaySo(o, "s", 0);
                if (sm <= 0) throw new System.Exception("mã " + ma + " chưa có trị số trong 03_DU_LIEU/khoang_cach_rai.json: đưa \"s\" (bước tối đa, m) theo quy chuẩn áp dụng");
                t.S = sm / m;
                t.Dt = LaySo(o, "dt", 0) / (m * m);
                t.Le = Lay(o, "le") != null ? LaySo(o, "le", 0) / m : -1;
                t.KhoangDam = t.LoaiTran > 0;
            }
            t.Xem = LayCo(o, "xem", false);
            t.TheoHang = LayCo(o, "theo_hang", false);
            // Người dùng chốt 30/11 20:50 (4/) + review 01/12: Bot chat / MCP cũng rải HAI bước như PCCC_RAI gõ tay — vùng chọn chưa có PCCC_VUNG thì chỉ
            // nhận + vẽ vùng (bước 1, trả "buoc":1) dù AI quên "chi_vung"; có PCCC_VUNG (đã duyệt / sửa tay) mới rải (bước 2).
            bool coVung = VungTrongChon(g.Db, ids).Count > 0;
            t.ChiVung = LayCo(o, "chi_vung", false) || (!RaiMotBuoc() && !coVung);
            // Tầng trên chỉ cần lúc dựng vùng (bước 1); vùng PCCC_VUNG đã có ở tầng trên không phải vùng của lượt này.
            if (coVung) hopTren = null;
            if (hopTren != null)
            {
                ObjectId[] tren = Loc(g, null, hopTren, null, true).Select(e => e.ObjectId).ToArray();
                ids = ids.Concat(BoDauSoat(g.Db, tren).Except(VungTrongChon(g.Db, tren))).Distinct().ToArray();
            }
            t.HopTren = hopTren;
            t.TimTren = !tatTren || LayCo(o, "hop_tren", true);
            List<double[]> moiKhung = khung == null ? null : hopTren == null ? khung : khung.Concat(new[] { hopTren }).ToList();
            if (moiKhung != null && moiKhung.Count > 1) t.Khung = khung;
            t.HopChon = moiKhung == null ? null : trum(moiKhung);
            t.Ids = ids;
            List<string> dong = new List<string>();
            t.Ed = new GhiDong(x => { foreach (string d in x.Split('\n')) if (d.Trim() != "") dong.Add(d.Trim()); });
            // Dầm có thông số (op dam, PCCC_GANDAM) trong vùng chọn: không dựng làm tường; KhongTran thì chia khoang theo cỡ đã gán.
            int[] demSo;
            List<string> lechDam = new List<string>();
            List<Point2d[]> damSo = DamThongSo(g.Db, ids, daySan, t.TimTay, t.IdDam, out demSo, t.KhoangDam && t.LoaiTran < 3 ? lechDam : null);
            bool coSo = demSo[0] > 0 && t.KhoangDam && t.LoaiTran < 3;
            if (t.KhoangDam)
            {
                t.DamMau = new HashSet<string>();
                if (t.LoaiTran == 1 && !coSo)
                    throw new System.Exception("loai_tran KhongTran cần dầm có thông số trong vùng chọn: gán cỡ bằng op dam (h:[handle nét dầm], bxh) trước");
                if (coSo)
                {
                    t.DamThem = damSo;
                    t.Ed.WriteMessage("\n[TKPCCC] dam_thong_so=" + demSo[0] + " sau=" + demSo[1] + " nong=" + demSo[2]);
                    foreach (string l in lechDam) t.Ed.WriteMessage("\n[TKPCCC] lech_dam: " + l);
                }
                t.GiuDam = GiuDam(t.LoaiTran >= 2 ? new List<KeyValuePair<Point2d, Vector2d>>() : NhanDam(ids), new List<KeyValuePair<Point2d[], double>>(), -1, daySan, m);
            }
            // "p": bấm điểm từng phòng (bấm = cho phép, không qua bộ lọc WC / ngoài trục); không có = mọi phòng.
            List<Point3d> ps = Lay(o, "p") != null ? DsP(g, Lay(o, "p"), "p") : null;
            int iDiem = 0;
            t.HoiDiem = (bool dau, out Point2d diem) =>
            {
                diem = Point2d.Origin;
                if (ps == null) return dau ? TAT_CA : XONG;
                if (iDiem >= ps.Count) return XONG;
                diem = new Point2d(ps[iDiem].X, ps[iDiem].Y);
                iDiem++;
                return DIEM;
            };
            bool raiMatBao = LayCo(o, "mat_bao", false);
            t.HoiMatBao = cau => raiMatBao ? DIEM : XONG;
            khungRai = t.Khung == null ? null : moiKhung;
            try { t = RaiTheoCach(t); }
            finally { khungRai = null; }
            g.Ve += t.Tong + t.SoVung;
            if (hop != null) MoHop(g, new Extents3d(new Point3d(hop[0], hop[1], 0), new Point3d(hop[2], hop[3], 0)));
            Dictionary<string, object> kq = new Dictionary<string, object> {
                { "n", t.Tong }, { "vung", t.SoVung }, { "phong", t.SoPhong }, { "ho", t.SoHo }, { "bo", t.SoBo }, { "buoc", t.ChiVung ? 1 : 2 }, { "ket_qua", KetQuaRaiCuoi }, { "dau_soat", t.DauSoat }, { "vung_bo", t.SoVungBo } };
            // Dòng báo của plugin (bo_khu_khong_bao=, gop_sanh=, Vùng tự dựng m2=...): gộp dòng "Vùng tự dựng" thành danh sách m2 cho gọn.
            List<string> m2 = dong.Where(d => d.StartsWith("[TKPCCC] Vùng tự dựng m2=")).Select(d => d.Substring(25).Split(' ')[0]).ToList();
            if (m2.Count > 0) kq["m2"] = m2;
            if (t.TenKhongVung != null) kq["ten_khong_vung"] = t.TenKhongVung;
            if (!coVung) kq["cach"] = t.KhoiCung ? "khoi" : "cu";
            if (t.CachVi != null) kq["cach_vi"] = t.CachVi;
            if (t.CanSoat != null) kq["can_soat"] = t.CanSoat.Take(30).ToList();
            if (t.CumGhep != null) kq["ghep_cum"] = t.CumGhep;
            if (t.CachTang != null) kq["cach_tang"] = t.CachTang;
            kq["dong"] = dong.Where(d => !d.StartsWith("[TKPCCC] Vùng tự dựng m2=") && (!d.StartsWith("[TKPCCC] PCCC_RAI ") || d.Contains(" HO="))).Take(60).ToList();
            g.KqRai.Add(kq);
        }

        // ---------- Đi tuyến ----------

        /// PCCC_RAI: hỏi mã thiết bị (và trị số khi mã chưa có tiêu chuẩn), quét chọn mặt bằng, Enter = mọi phòng hoặc bấm điểm từng phòng; vẽ vùng rồi rải.
        /// Tóm tắt lượt PCCC_RAI gõ tay gần nhất (phân hệ Bố trí BC của palette hiện sau khi lệnh xong); "" = lượt đó không rải.
        public static string KetQuaRaiCuoi = "";

        /// Polyline kín / vòng tròn layer PCCC_VUNG trong các đối tượng chọn (như MatChon đọc làm vùng có sẵn).
        static List<ObjectId> VungTrongChon(Database db, ObjectId[] ids)
        {
            List<ObjectId> kq = new List<ObjectId>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in ids)
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (e != null && string.Equals(e.Layer, LAYER_VUNG, StringComparison.OrdinalIgnoreCase) && (KinPl(e as Polyline) || e is Circle)) kq.Add(id);
                }
                tr.Commit();
            }
            return kq;
        }

        /// shortcut: TKPCCC_RAI_MOT_BUOC=1 chỉ để bộ test hồi quy cũ (chay_thu.ps1) rải một lượt như trước 30/11; người dùng không đặt biến này, PCCC_RAI luôn hai bước.
        static bool RaiMotBuoc() { return Environment.GetEnvironmentVariable("TKPCCC_RAI_MOT_BUOC") == "1"; }

        static void RaiTay()
        {
            KetQuaRaiCuoi = "";
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            KiemDonVi(doc); // trước mọi phép đổi m -> đơn vị bản vẽ
            FileDanhMuc dm = DocDanhMuc();
            VatTu v = HoiMa(ed, dm, "block", "Mã thiết bị cần rải");
            if (v == null) return;
            double m = HeSoMet(db), s, k = 0.001 / m, dt = 0, le = -1, tuongMax = 0, cachMin = CachMinRai(null, m);
            bool xem = false, tia = false, khoangDam = false;
            // Người dùng chốt tối 16/11: độ sâu dầm d = h dầm TRỪ chiều dày sàn (phần nhô dưới sàn). Từ khoá DaySan ở dấu nhắc trần / bước S.
            double daySan = 0;
            Func<bool> hoiSan = () =>
            {
                PromptDoubleOptions o = new PromptDoubleOptions("\nChiều dày sàn (mm), độ sâu dầm d = h dầm - dày sàn: ");
                o.AllowNegative = false; o.AllowZero = true;
                PromptDoubleResult rs = ed.GetDouble(o);
                if (rs.Status != PromptStatus.OK) return false;
                daySan = rs.Value / 1000;
                return true;
            };
            double hTran = 0;
            int loaiTran = 0; // LOAI_TRAN: 0 có trần (trần phẳng), 1 không trần (mặt bằng dầm, chia khoang), 2 vừa có vừa không (vùng + dầm vẽ tay), 3 mái kèo (khoang theo hàng cột)
            Dictionary<string, object> tc = TieuChuanRai(v.ma, 0);
            if (tc != null)
            {
                // Mã có trị số tiêu chuẩn (03_DU_LIEU/khoang_cach_rai.json): không hỏi khoảng cách hay m2, chỉ hỏi chiều cao trần để chọn dòng.
                // Ý lấy từ addin mẫu (14/11), từ khoá ở cùng dấu nhắc: HeSo = mức tối ưu k 50–100 % (bước và cách tường tối đa nhân k, k < 100 % là rải dày hơn);
                // Dam = trần có dầm sâu > 0,3 m (dòng có "dam" thì bước nhân he_so); XemTruoc = chỉ đếm, không vẽ.
                int heSo = 100;
                PromptDoubleResult hcr;
                while (true)
                {
                    string them = (heSo < 100 ? ", k = " + heSo + " %" : "") + (loaiTran == 1 ? ", không trần" : loaiTran == 2 ? ", vừa có vừa không trần" : loaiTran == 3 ? ", mái kèo" : "")
                        + (daySan > 0 ? ", sàn " + Math.Round(daySan * 1000) + " mm" : "") + (xem ? ", xem trước" : "");
                    PromptDoubleOptions hc = new PromptDoubleOptions("\nChiều cao trần (m), Enter = không xét" + (them != "" ? " (" + them.Substring(2) + ")" : ""));
                    hc.Keywords.Add("HeSo"); // AutoCAD tự nối " [HeSo/LoaiTran/DaySan/XemTruoc]: "
                    hc.Keywords.Add("LoaiTran");
                    hc.Keywords.Add("DaySan");
                    hc.Keywords.Add("XemTruoc");
                    hc.Keywords.Add("Dam", "Dam", "Dam", false, true); // từ khoá cũ (palette, kịch bản cũ) = LoaiTran KhongTran, không hiện
                    hc.AllowNegative = false; hc.AllowZero = false; hc.AllowNone = true;
                    hcr = ed.GetDouble(hc);
                    if (hcr.Status != PromptStatus.Keyword) break;
                    if (hcr.StringResult == "Dam") { loaiTran = 1; continue; }
                    if (hcr.StringResult == "LoaiTran")
                    {
                        // Người dùng 17/11: chọn 1 trong 3 trường hợp trần trước khi rải.
                        PromptKeywordOptions lt = new PromptKeywordOptions("\nLoại trần: CoTran = rải như trần phẳng; KhongTran = đọc mặt bằng dầm, chia khoang (5.9.1.1.6);"
                            + " HonHop = vừa có vừa không trần (vùng PCCC_VUNG và line dầm vẽ tay); MaiKeo = xưởng mái kèo, khoang giữa hai hàng vì kèo (tim hàng cột)");
                        lt.Keywords.Add("CoTran"); lt.Keywords.Add("KhongTran"); lt.Keywords.Add("HonHop"); lt.Keywords.Add("MaiKeo");
                        lt.Keywords.Default = LOAI_TRAN[loaiTran];
                        lt.AllowNone = true;
                        PromptResult lr = ed.GetKeywords(lt);
                        if (lr.Status == PromptStatus.Cancel) return;
                        if (Array.IndexOf(LOAI_TRAN, lr.StringResult) >= 0) loaiTran = Array.IndexOf(LOAI_TRAN, lr.StringResult);
                        continue;
                    }
                    if (hcr.StringResult == "XemTruoc") { xem = true; continue; }
                    if (hcr.StringResult == "DaySan") { if (!hoiSan()) return; continue; }
                    PromptIntegerOptions ko = new PromptIntegerOptions("\nMức tối ưu k (%) so với khoảng cách tối đa của tiêu chuẩn, 50–100: ");
                    ko.LowerLimit = 50; ko.UpperLimit = 100; ko.DefaultValue = heSo; ko.UseDefaultValue = true;
                    PromptIntegerResult kr = ed.GetInteger(ko);
                    if (kr.Status != PromptStatus.OK) return;
                    heSo = kr.Value;
                }
                if (hcr.Status != PromptStatus.OK && hcr.Status != PromptStatus.None) return;
                if (hcr.Status == PromptStatus.OK) tc = TieuChuanRai(v.ma, hcr.Value);
                s = D(Lay(tc, "s")) * heSo / 100.0 / m;
                tuongMax = LaySo(tc, "tuong", 0) * heSo / 100.0 / m;
                cachMin = CachMinRai(tc, m);
                tia = LayChu(tc, "kieu", "") == "tia";
                ed.WriteMessage("\n[TKPCCC] " + v.ma + " theo " + LayChu(tc, "can_cu", "") + ": " + (tia ? "khoảng cách giữa các tia " : "bước tối đa ")
                    + Lt(s * m).ToString(CultureInfo.InvariantCulture) + " m, cách tường tối đa " + Lt(tuongMax * m).ToString(CultureInfo.InvariantCulture) + " m"
                    + (heSo < 100 ? " (k = " + heSo + " %)" : "") + ".");
                if (loaiTran > 0)
                {
                    Dictionary<string, object> dam = Lay(tc, "dam") as Dictionary<string, object>;
                    if (dam != null)
                    {
                        s *= LaySo(dam, "he_so", 1);
                        ed.WriteMessage("\n[TKPCCC] Trần có dầm sâu > 0,3 m, theo " + LayChu(dam, "can_cu", "") + ": bước tối đa còn "
                            + Lt(s * m).ToString(CultureInfo.InvariantCulture) + " m.");
                    }
                    else if (loaiTran == 3)
                    {
                        // L2 (người dùng duyệt 20/11, xưởng Quyết Thắng): mái kèo, xà gồ không chia khoang; khoang = giữa hai hàng vì kèo (DuongViKeo).
                        ed.WriteMessage("\n[TKPCCC] Mái kèo: khoang = giữa hai hàng vì kèo (tim hàng cột nhận theo hình), chạy hết bề rộng xưởng tới tường; không chia theo xà gồ."
                            + " Chỉ chia phòng ≥ " + VI_KEO_M2_MIN.ToString(CultureInfo.InvariantCulture) + " m²; phòng nhỏ, văn phòng giữ nguyên.");
                        khoangDam = true;
                        hTran = hcr.Status == PromptStatus.OK ? hcr.Value : 0;
                    }
                    else
                    {
                        ed.WriteMessage("\n[TKPCCC] " + v.ma + ": tiêu chuẩn không giảm bước khi có dầm. Đầu báo khói kiểu điểm xét từng ô giữa dầm theo TCVN 7568-14:2025 5.9.1.1.6"
                            + " (02_DIEU_KHOAN/07_BAO_CHAY/MOD_dau_bao_khoi_khoang_dam.md): bấm nét dầm ở bước nét DẦM mẫu; độ sâu dầm lấy từ ký hiệu b x h (hỏi nếu không có), dầm ≤ 0,3 m bỏ;"
                            + " khoang ≥ ngưỡng (9 m² trần ≥ 4 m, 4 m² trần 2–4 m) rải từng khoang, khoang nhỏ hơn rải chung như trần phẳng (lắp ở mặt dưới dầm).");
                        khoangDam = true;
                        hTran = hcr.Status == PromptStatus.OK ? hcr.Value : 0;
                    }
                }
            }
            else
            {
                // Mã chưa có trị số tiêu chuẩn (sprinkler...): người thiết kế nhập theo TCVN đang áp dụng.
                // Dam (KOCHAM 16/11: trần hở, dầm > 300 mm thì đầu phun bố trí trong từng khoang dầm): chia vùng theo dầm sâu như đầu báo, rải từng khoang.
                PromptDoubleOptions so = new PromptDoubleOptions("\nBước tối đa S giữa hai thiết bị (m) theo tiêu chuẩn áp dụng" + (khoangDam ? " (có dầm)" : ""));
                so.Keywords.Add("Dam"); // AutoCAD tự nối " [Dam/DaySan]: "
                so.Keywords.Add("DaySan");
                so.AllowNegative = false; so.AllowZero = false;
                PromptDoubleResult sr;
                while (true)
                {
                    sr = ed.GetDouble(so);
                    if (sr.Status != PromptStatus.Keyword) break;
                    if (sr.StringResult == "DaySan") { if (!hoiSan()) return; continue; }
                    khoangDam = true;
                    so.Message = "\nBước tối đa S giữa hai thiết bị (m) theo tiêu chuẩn áp dụng (có dầm)";
                }
                if (sr.Status != PromptStatus.OK) return;
                s = sr.Value / m;
                PromptDoubleOptions dtHoi = new PromptDoubleOptions("\nDiện tích bảo vệ tối đa của một thiết bị (m2) theo tiêu chuẩn áp dụng, Enter = không xét: ");
                dtHoi.AllowNegative = false; dtHoi.AllowZero = false; dtHoi.AllowNone = true;
                PromptDoubleResult dr = ed.GetDouble(dtHoi);
                if (dr.Status != PromptStatus.OK && dr.Status != PromptStatus.None) return;
                dt = dr.Status == PromptStatus.OK ? dr.Value / (m * m) : 0;
                // Cùng nghĩa "le", "theo_hang" của thao tác spec rai (xem ChiaBuoc, LuoiVung).
                PromptDoubleOptions leHoi = new PromptDoubleOptions("\nKhoảng cách từ thiết bị tới tường (m), Enter = mặc định (chia đều, tối đa S/2): ");
                leHoi.AllowNegative = false; leHoi.AllowNone = true;
                PromptDoubleResult lr = ed.GetDouble(leHoi);
                if (lr.Status != PromptStatus.OK && lr.Status != PromptStatus.None) return;
                le = lr.Status == PromptStatus.OK ? lr.Value / m : -1;
            }
            PromptKeywordOptions hHoi = new PromptKeywordOptions("\nMỗi hàng chia lại theo bề rộng trống thật của hàng (phòng không chữ nhật)?");
            hHoi.Keywords.Add("Co"); hHoi.Keywords.Add("Khong");
            hHoi.Keywords.Default = "Khong";
            hHoi.AllowNone = true;
            PromptResult hr = ed.GetKeywords(hHoi);
            if (hr.Status == PromptStatus.Cancel) return;
            bool theoHang = hr.StringResult == "Co";

            bool coBlock;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                coBlock = ((BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead)).Has(v.ma);
                tr.Commit();
            }
            if (!coBlock) NapVaoBanVe(doc, dm);

            // Quét chọn mặt bằng (người dùng dặn 14/11): bấm điểm từng dò cả bản vẽ rồi TraceBoundary làm treo AutoCAD;
            // nay chỉ dựng phòng từ các đối tượng đã chọn, một lần (NhanVung.cs MatChon), vẽ vùng lên PCCC_VUNG rồi rải.
            PromptSelectionOptions qc = new PromptSelectionOptions();
            qc.MessageForAdding = "\nQuét chọn mặt bằng cần rải (tường các phòng; polyline kín layer " + LAYER_VUNG + " có sẵn thì dùng luôn): ";
            PromptSelectionResult qr = ed.GetSelection(qc);
            if (qr.Status != PromptStatus.OK) return;
            // Người dùng 30/11 ("rải xong vùng chờ tôi xác nhận hoặc chỉnh sửa tay thì mới rải báo cháy"): RẢI HAI BƯỚC, không bao giờ rải ngay sau khi tự nhận vùng.
            // Bước 1: vùng chọn chưa có PCCC_VUNG -> chỉ nhận + vẽ vùng rồi dừng. Bước 2: đã có PCCC_VUNG (kể cả vùng sửa / vẽ tay) -> hỏi xác nhận rồi rải theo đó.
            // Câu xác nhận thay chỗ câu nét phân vùng mẫu (có vùng thì không dựng mặt, nét mẫu vô nghĩa): kịch bản cũ trả Enter ở đó vẫn khớp.
            ObjectId[] idsChon = BoDauSoat(db, qr.Value.GetObjectIds());
            // Mốc A 18/12 (review: chặn ngay sau khi chọn, trước khi quét vùng / dầm trên cả vùng chọn). Đếm đối tượng cấp ngoài: một block cả bộ hồ sơ vẫn lọt, hạn giờ + Esc giữ.
            if (idsChon.Length > RAI_TAY_MAX_DOI_TUONG)
            {
                ed.WriteMessage("\n[TKPCCC] Vùng chọn quá lớn (> " + RAI_TAY_MAX_DOI_TUONG
                    + " đối tượng): quét từng tầng (khung W quanh một mặt bằng) rồi chạy lại. Bản vẽ không đổi.");
                return;
            }
            List<ObjectId> vungCo = VungTrongChon(db, idsChon);
            bool chiVung = vungCo.Count == 0 && !RaiMotBuoc(), themVung = false;
            List<List<Point2d>> daCoVung = null; // Them: bấm vào các vùng này thì bỏ qua
            if (vungCo.Count > 0)
            {
                PromptKeywordOptions xn = new PromptKeywordOptions("\nCó " + vungCo.Count + " vùng " + LAYER_VUNG + " trong vùng chọn. Rai = rải theo các vùng này, NhanLai = xoá hết các vùng này, kể cả vùng vẽ / sửa tay, rồi nhận lại vùng" + (loaiTran == 2 ? "" : ", Them = giữ các vùng này, bấm thêm phòng thiếu"));
                xn.Keywords.Add("Rai"); xn.Keywords.Add("NhanLai");
                if (loaiTran != 2) xn.Keywords.Add("Them"); // HonHop không bấm điểm được
                xn.Keywords.Default = "Rai";
                xn.AllowNone = true;
                PromptResult xr = ed.GetKeywords(xn);
                if (xr.Status == PromptStatus.Cancel || xr.Status == PromptStatus.Error) return;
                if (xr.StringResult == "NhanLai")
                {
                    using (Transaction tr = db.TransactionManager.StartTransaction())
                    {
                        foreach (ObjectId id in vungCo) tr.GetObject(id, OpenMode.ForWrite, false, true).Erase(); // true: cả khi layer bị khoá (LAYISO)
                        tr.Commit();
                    }
                    idsChon = idsChon.Where(id => !vungCo.Contains(id)).ToArray();
                    ed.WriteMessage("\n[TKPCCC] Đã xoá " + vungCo.Count + " vùng " + LAYER_VUNG + " cũ, nhận lại vùng.");
                    vungCo.Clear();
                    chiVung = !RaiMotBuoc();
                }
                else if (xr.StringResult == "Them")
                {
                    themVung = chiVung = true;
                    idsChon = idsChon.Where(id => !vungCo.Contains(id)).ToArray();
                    daCoVung = VungCoSan(db);
                }
            }
            // Nét phân vùng mẫu (người dùng 14/11: cả tờ là một block, vùng kẻ bằng nét xanh lá, đỏ): bấm được nét nằm trong block.
            HashSet<string> mau = new HashSet<string>();
            while (vungCo.Count == 0)
            {
                PromptNestedEntityOptions no = new PromptNestedEntityOptions(mau.Count == 0
                    ? "\nBấm một nét phân vùng mẫu (mỗi màu một lần), Enter = tự nhận từ tường: " : "\nBấm nét phân vùng mẫu màu khác, Enter = xong: ");
                no.AllowNone = true;
                PromptNestedEntityResult nr = ed.GetNestedEntity(no);
                if (nr.Status == PromptStatus.None) break;
                if (nr.Status != PromptStatus.OK) return;
                string kh = KhoaNetMau(db, nr);
                if (mau.Add(kh)) ed.WriteMessage("\n[TKPCCC] Nét phân vùng mẫu: layer " + kh.Replace("|", ", màu ") + ".");
            }
            // Dầm (người dùng bổ sung 15/11: tiêu chuẩn xét độ sâu dầm d cùng chiều cao trần h, 5.9.1.1.6): d lấy từ ký hiệu "b x h" trên mặt bằng dầm
            // (vd B1 (400x600)), không có thì hỏi một cỡ cho cả mặt bằng hoặc TungDam (chọn line dọc dầm, nhập cỡ từng nhóm). d ≤ 0,3 m: bỏ nét dầm (trần phẳng, khoản a).
            HashSet<string> damMau = null;
            Func<Point2d[], bool> giuDam = null;
            List<Point2d[]> damThem = null;
            HashSet<ObjectId> idDam = new HashSet<ObjectId>();
            List<KeyValuePair<Point2d[], double>> suaDam = new List<KeyValuePair<Point2d[], double>>(); // đoạn dầm -> d (m) người dùng nhập, thắng nhãn
            List<Point2d[]> timTay = new List<Point2d[]>(); // tim dầm vẽ tay (TungDam) không dời được ra mép (thiếu b)
            ObjectId khoiDam = ObjectId.Null; // block ngoài cùng chứa nét dầm mẫu đầu tiên (mặt bằng dầm chép đè)
            // Người dùng 27/11: dầm có thông số (PCCC_DAM, PCCC_GANDAM, 09_PCCC/06_DAM/cad/Dam.cs) trong vùng chọn: không bao giờ dựng làm tường;
            // trần có dầm (KhongTran, HonHop) thì chia khoang theo cỡ đã gán, không hỏi nét dầm mẫu / TungDam.
            int[] demSo;
            List<string> lechDam = new List<string>();
            List<Point2d[]> damSo = DamThongSo(db, idsChon, daySan, timTay, idDam, out demSo, khoangDam && loaiTran < 3 ? lechDam : null);
            bool coSo = demSo[0] > 0 && khoangDam && loaiTran < 3;
            if (demSo[0] > 0 && !coSo)
                ed.WriteMessage("\n[TKPCCC] dam_thong_so=" + demSo[0] + " (bỏ qua: " + (loaiTran == 3 ? "mái kèo" : "loại trần CoTran, rải như trần phẳng / dưới trần giả")
                    + "; muốn chia khoang theo dầm thì chọn LoaiTran KhongTran).");
            if (khoangDam)
            {
                damMau = new HashSet<string>();
                // HonHop (người dùng 17/11): vùng có trần / không trần và dầm đều vẽ tay; không đọc mặt bằng dầm, chọn thẳng line dầm (TungDam).
                // MaiKeo (20/11): không hỏi dầm, khoang theo hàng vì kèo.
                while (loaiTran < 2 && !coSo)
                {
                    PromptNestedEntityOptions no = new PromptNestedEntityOptions(damMau.Count == 0
                        ? "\nBấm một nét DẦM mẫu (layer + màu của dầm), Enter = không có: " : "\nBấm nét dầm màu khác, Enter = xong; nhãn dầm ghi sai cỡ thì SuaDam");
                    no.AllowNone = true;
                    if (damMau.Count > 0) no.Keywords.Add("SuaDam"); // AutoCAD tự nối " [SuaDam]: "
                    PromptNestedEntityResult nr = ed.GetNestedEntity(no);
                    if (nr.Status == PromptStatus.None) break;
                    if (nr.Status == PromptStatus.Keyword)
                    {
                        // Người dùng 17/11: KOCHAM ghi "DS 1400X250" mà dầm thật rộng 1400 cao 700. Bấm từng nét dầm, nhập cỡ thật b x h; cỡ này thắng nhãn.
                        while (true)
                        {
                            PromptNestedEntityOptions so = new PromptNestedEntityOptions("\nBấm nét dầm cần sửa cỡ, Enter = xong: ");
                            so.AllowNone = true;
                            PromptNestedEntityResult sr = ed.GetNestedEntity(so);
                            if (sr.Status == PromptStatus.None) break;
                            if (sr.Status != PromptStatus.OK) return;
                            List<Point2d[]> doan = DoanNet(sr.ObjectId.Database, sr.ObjectId);
                            if (doan.Count == 0) { ed.WriteMessage("\nKhông phải line / polyline: bấm lại nét dầm."); continue; }
                            PromptResult cr = ed.GetString("\nKích thước THẬT b x h (rộng x cao, mm) của dầm này, vd 1400x700: ");
                            if (cr.Status != PromptStatus.OK) return;
                            double d = DocBxh(cr.StringResult, true);
                            if (d <= 0) { ed.WriteMessage("\nKhông đọc được b x h \"" + cr.StringResult + "\": bấm lại."); continue; }
                            foreach (Point2d[] dn in doan)
                            {
                                Point3d a = new Point3d(dn[0].X, dn[0].Y, 0).TransformBy(sr.Transform), b = new Point3d(dn[1].X, dn[1].Y, 0).TransformBy(sr.Transform);
                                suaDam.Add(new KeyValuePair<Point2d[], double>(new[] { new Point2d(a.X, a.Y), new Point2d(b.X, b.Y) }, d));
                            }
                            ed.WriteMessage("\n[TKPCCC] sua_dam d=" + d.ToString(CultureInfo.InvariantCulture) + " m doan=" + doan.Count
                                + (d - daySan > 0.3 + 1e-9 ? " (sâu)" : " (≤ 0,3 m: trần phẳng)"));
                        }
                        continue;
                    }
                    if (nr.Status != PromptStatus.OK) return;
                    string kh = KhoaNetMau(db, nr);
                    ObjectId[] chua = nr.GetContainers();
                    if (khoiDam.IsNull && chua.Length > 0) khoiDam = chua[chua.Length - 1];
                    mau.Remove(kh); // nét dầm không dựng làm tường
                    if (damMau.Add(kh)) ed.WriteMessage("\n[TKPCCC] Nét dầm mẫu: layer " + kh.Replace("|", ", màu ") + ".");
                }
                List<KeyValuePair<Point2d, Vector2d>> nhan = loaiTran >= 2 ? new List<KeyValuePair<Point2d, Vector2d>>() : NhanDam(idsChon);
                double sauChung = -1;
                if (coSo)
                {
                    damThem = damThem ?? new List<Point2d[]>();
                    damThem.AddRange(damSo);
                    ed.WriteMessage("\n[TKPCCC] dam_thong_so=" + demSo[0] + " sau=" + demSo[1] + " nong=" + demSo[2] + " (dầm có cỡ gán: chia khoang theo mép dầm sâu, dầm ≤ 0,3 m coi như trần phẳng).");
                    foreach (string l in lechDam) ed.WriteMessage("\n[TKPCCC] lech_dam: " + l + ". Cỡ đã gán được dùng; sai thì PCCC_GANDAM gán lại.");
                }
                else if (damMau.Count == 0 || nhan.Count == 0)
                {
                    string tl = loaiTran == 3 ? "" : "TungDam";
                    if (loaiTran < 2)
                    {
                        PromptStringOptions so = new PromptStringOptions(damMau.Count > 0
                            ? "\nKhông thấy ký hiệu dầm b x h (vd B1 (400x600)) trên mặt bằng. Nhập b x h (mm) cho cả mặt bằng, hoặc TungDam = chọn line dọc dầm rồi nhập từng cỡ: "
                            : "\nChưa có nét dầm mẫu. TungDam = chọn line dọc dầm bạn vẽ rồi nhập b x h; Enter = bỏ qua dầm (rải như trần phẳng): ");
                        so.AllowSpaces = false;
                        PromptResult sr = ed.GetString(so);
                        if (sr.Status != PromptStatus.OK) return;
                        tl = sr.StringResult.Trim();
                    }
                    if (tl.Equals("TungDam", StringComparison.OrdinalIgnoreCase) || tl.Equals("T", StringComparison.OrdinalIgnoreCase))
                    {
                        damThem = new List<Point2d[]>();
                        while (true)
                        {
                            PromptSelectionOptions lo = new PromptSelectionOptions();
                            lo.MessageForAdding = "\nChọn line / polyline dọc dầm cùng một cỡ (tim dầm, hoặc hai mép), Enter = xong: ";
                            PromptSelectionResult lr = ed.GetSelection(lo, new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "LINE,LWPOLYLINE") }));
                            if (lr.Status != PromptStatus.OK) break;
                            PromptResult cr = ed.GetString("\nKích thước dầm b x h (mm) của các line này, vd 400x600: ");
                            if (cr.Status != PromptStatus.OK) return;
                            double d = DocBxh(cr.StringResult, true), rong = DocRong(cr.StringResult);
                            if (d <= 0) { ed.WriteMessage("\nKhông đọc được b x h \"" + cr.StringResult + "\": chọn lại."); continue; }
                            int truoc = damThem.Count;
                            List<Point2d[]> nhom = new List<Point2d[]>();
                            foreach (ObjectId id in lr.Value.GetObjectIds())
                            {
                                idDam.Add(id);
                                nhom.AddRange(DoanNet(db, id));
                            }
                            // Người dùng 17/11: mép dầm là tường của khoang. Line vẽ ở tim dầm thì dời ra hai mép (± b/2); hai line mép cách nhau ≈ b thì giữ.
                            if (d - daySan > 0.3 + 1e-9) damThem.AddRange(MepDam(nhom, rong / m, timTay));
                            ed.WriteMessage("\n[TKPCCC] tung_dam d=" + d.ToString(CultureInfo.InvariantCulture) + " m: " + lr.Value.Count + " nét"
                                + (d - daySan > 0.3 + 1e-9 ? " (sâu, chia khoang " + (damThem.Count - truoc) + " đoạn)" : " (≤ 0,3 m: bỏ, trần phẳng)"));
                        }
                    }
                    else if (tl != "")
                    {
                        sauChung = DocBxh(tl, true);
                        if (sauChung <= 0) { ed.WriteMessage("\nKhông đọc được b x h \"" + tl + "\"."); return; }
                    }
                }
                giuDam = GiuDam(nhan, suaDam, sauChung, daySan, m);
                ed.WriteMessage("\n[TKPCCC] dam ky_hieu=" + nhan.Count + (daySan > 0 ? " day_san=" + Math.Round(daySan * 1000) : "") + (sauChung > 0 ? " d_chung=" + sauChung.ToString(CultureInfo.InvariantCulture) : "")
                    + (damThem != null ? " tung_dam=" + damThem.Count : "") + (suaDam.Count > 0 ? " sua_dam=" + suaDam.Count : ""));
            }
            // Khung quét chọn (W, C, WP, CP): chỉ dựng phòng trong khung. Có đối tượng chọn kiểu khác (bấm, L, !ss) thì không giới hạn.
            double[] hopChon = null;
            foreach (SelectedObject so in qr.Value)
            {
                CrossingOrWindowSelectedObject cw = so as CrossingOrWindowSelectedObject;
                if (cw == null) { hopChon = null; break; }
                foreach (PickPointDescriptor pd in cw.GetPickPoints())
                {
                    Point3d p = pd.PointOnLine;
                    if (hopChon == null) hopChon = new[] { p.X, p.Y, p.X, p.Y };
                    else hopChon = new[] { Math.Min(hopChon[0], p.X), Math.Min(hopChon[1], p.Y), Math.Max(hopChon[2], p.X), Math.Max(hopChon[3], p.Y) };
                }
            }
            // Mốc A 18/12: lệnh gõ tay trước đây không hạn giờ (chọn cả bộ hồ sơ là treo máy). Báo cỡ trước khi dựng; quá cỡ thì dừng, bản vẽ không đổi.
            double[] khungTay = hopChon;
            blockKhongHop = null;
            if (khungTay == null)
                using (Transaction trK = db.TransactionManager.StartOpenCloseTransaction())
                    foreach (ObjectId id in idsChon)
                    {
                        Entity eK = trK.GetObject(id, OpenMode.ForRead) as Entity;
                        Extents3d? hK = HopBao(eK);
                        if (!hK.HasValue) continue;
                        Extents3d xK = hK.Value;
                        khungTay = khungTay == null ? new[] { xK.MinPoint.X, xK.MinPoint.Y, xK.MaxPoint.X, xK.MaxPoint.Y }
                            : new[] { Math.Min(khungTay[0], xK.MinPoint.X), Math.Min(khungTay[1], xK.MinPoint.Y), Math.Max(khungTay[2], xK.MaxPoint.X), Math.Max(khungTay[3], xK.MaxPoint.Y) };
                    }
            double wTay = khungTay == null ? 0 : (khungTay[2] - khungTay[0]) * m, hTay = khungTay == null ? 0 : (khungTay[3] - khungTay[1]) * m;
            ed.WriteMessage("\n[TKPCCC] " + idsChon.Length + " đối tượng, khung " + Math.Round(wTay) + " × " + Math.Round(hTay) + " m, Esc = dừng");
            // Không chặn theo cạnh khung: nhà xưởng (kb5, 2 block, khung 298 × 1172 m) rải xong ≈ 10 s; thời gian đã có hạn giờ + Esc giữ.
            // Hạn giờ như gói spec (hanChot); TKPCCC_HAN_RAI_GIAY chỉ cho kiểm thử (âm = hết hạn ngay). Mỗi lần người dùng trả lời dấu nhắc thì tính lại từ đầu (giờ nghĩ không tính).
            double hanS;
            if (!double.TryParse(Environment.GetEnvironmentVariable("TKPCCC_HAN_RAI_GIAY") ?? "", NumberStyles.Float, CultureInfo.InvariantCulture, out hanS) || hanS == 0) hanS = HAN_SPEC_S;
            Action giaHan = () => { hanChot = (Environment.TickCount + (int)(hanS * 1000)) | 1; }; // | 1: hanChot 0 = không hạn
            TuyChonRai t = new TuyChonRai
            {
                Db = db, Ed = new GhiDong(ed.WriteMessage), V = v, M = m, S = s, K = k, Dt = dt, Le = le, TuongMax = tuongMax, CachMin = cachMin,
                Xem = xem && !themVung, Them = themVung, Tia = tia, KhoangDam = khoangDam, HTran = hTran, LoaiTran = loaiTran, Tc = tc, TheoHang = theoHang,
                Ids = idsChon, ChiVung = chiVung, HopChon = hopChon, Mau = mau, DamMau = damMau, GiuDam = giuDam, DamThem = damThem, IdDam = idDam,
                TimTay = timTay, KhoiDam = khoiDam, Cach = CachVung(),
                HoiMatBao = cau =>
                {
                    PromptKeywordOptions bo = new PromptKeywordOptions(cau);
                    bo.Keywords.Add("Co"); bo.Keywords.Add("Khong");
                    bo.Keywords.Default = "Khong";
                    bo.AllowNone = true;
                    PromptResult br = ed.GetKeywords(bo);
                    giaHan();
                    return br.Status == PromptStatus.Cancel ? HUY : br.StringResult == "Co" ? DIEM : XONG;
                }
            };
            // Doicach (23/12): tự chọn -> khối cứng -> cách cũ -> tự chọn, riêng lượt này. Trả lời xong mà cách đã đổi: trả HUY để RaiTheoCach dựng lại, câu trả lời (lai) dùng cho lượt dựng lại.
            string[] dsCach = { "tu", "khoi", "cu" }, tenCach = { "tự chọn", "khối cứng", "cách cũ" };
            int lai = -1;
            Point2d diemLai = Point2d.Origin;
            t.HoiDiem = (bool dau, out Point2d diem) =>
            {
                diem = diemLai;
                if (lai >= 0) { int r0 = lai; lai = -1; return r0; }
                diem = Point2d.Origin;
                string cach = t.Cach;
                PromptPointResult pr;
                while (true)
                {
                    PromptPointOptions po = new PromptPointOptions(themVung ? "\nBấm điểm trong phòng thiếu vùng, Enter = xong" : dau ? "\nBấm điểm trong phòng cần rải, Enter = mọi phòng" : "\nBấm điểm trong phòng tiếp theo, Enter = xong");
                    if (dau && !themVung) { po.Keywords.Add("TatCa"); po.Keywords.Add("Doicach"); } // AutoCAD tự nối " [TatCa/Doicach]: "
                    po.AllowNone = true;
                    pr = ed.GetPoint(po);
                    giaHan();
                    if (themVung && pr.Status == PromptStatus.OK)
                    {
                        Point3d q0 = pr.Value.TransformBy(ed.CurrentUserCoordinateSystem);
                        if (daCoVung.Any(z => TrongDaGiac(z, new Point2d(q0.X, q0.Y)))) { ed.WriteMessage("\n[TKPCCC] phòng này đã có vùng " + LAYER_VUNG + ": bỏ qua."); continue; }
                    }
                    if (pr.Status != PromptStatus.Keyword || pr.StringResult != "Doicach") break;
                    int iCach = (Array.IndexOf(dsCach, cach) + 1) % 3;
                    cach = dsCach[iCach];
                    ed.WriteMessage("\n[TKPCCC] cách nhận vùng của lượt này: " + tenCach[iCach] + " (cach_vung=" + cach + ").");
                }
                int r = XONG;
                if (pr.Status == PromptStatus.Cancel) return HUY;
                if (pr.Status == PromptStatus.Keyword || (pr.Status == PromptStatus.None && dau && !themVung)) r = TAT_CA;
                else if (pr.Status == PromptStatus.OK)
                {
                    Point3d q = pr.Value.TransformBy(ed.CurrentUserCoordinateSystem);
                    diem = new Point2d(q.X, q.Y);
                    r = DIEM;
                }
                if (cach == t.Cach) return r;
                t.Cach = cach; lai = r; diemLai = diem;
                return HUY;
            };
            giaHan();
            try { RaiTheoCach(t); }
            catch (System.Exception ex)
            {
                // Chỉ lỗi hạn giờ của KiemEsc đổi thành câu "quá giờ"; Esc, lỗi thật ném ra sau hạn giữ nguyên (review mốc A).
                if (ex.Message.StartsWith("gói spec chạy quá", StringComparison.Ordinal))
                    throw new System.Exception("quá giờ: PCCC_RAI chạy quá " + hanS.ToString(CultureInfo.InvariantCulture) + " giây nên đã dừng, bản vẽ không đổi: quét từng tầng (khung nhỏ hơn)");
                throw;
            }
            finally { hanChot = 0; }
        }

        // Ngưỡng PCCC_RAI gõ tay (mốc A 18/12): 8 bản train lớn nhất trường học 7712 đối tượng (đo 16/12); lề ≥ 3 lần.
        const int RAI_TAY_MAX_DOI_TUONG = 25000;

        // ---------- Lõi PCCC_RAI dùng chung: lệnh gõ tay (RaiTay) và thao tác spec "rai_phong" (OpRaiPhong, máy chủ MCP) ----------

        /// Dòng lệnh của lõi: lệnh gõ tay in ra Editor, spec gom vào kết quả trả AI (cùng nội dung, AI đọc được bo_khu_khong_bao=, gop_sanh=...).
        class GhiDong
        {
            readonly Action<string> f;
            public GhiDong(Action<string> f) { this.f = f; }
            public void WriteMessage(string s) { f(s); }
        }

        const int DIEM = 0, TAT_CA = 1, XONG = 2, HUY = 3;
        /// dau = lần hỏi đầu (chưa có phòng nào). Trả DIEM (kèm điểm WCS), TAT_CA (= Enter mọi phòng), XONG, HUY.
        delegate int HoiDiemRai(bool dau, out Point2d diem);

        /// Mọi tham số lệnh PCCC_RAI đã hỏi xong (hoặc lấy từ spec): lõi RaiLoi không hỏi gì thêm ngoài HoiDiem, HoiMatBao.
        class TuyChonRai
        {
            public Database Db;
            public GhiDong Ed;
            public VatTu V;
            public double M, S, K, Dt, Le = -1, TuongMax, CachMin, HTran;
            public bool Xem, Tia, KhoangDam, TheoHang;
            public bool ChiVung;                 // chỉ dựng + vẽ vùng PCCC_VUNG, không rải (bước duyệt vùng của quy trình)
            public bool Them;                    // từ khoá Them ở bước 2: thêm vùng của phòng bấm điểm, giữ mọi vùng có sẵn (đi cùng ChiVung)
            public string Cach = "khoi";         // "tu" | "khoi" | "cu" (CachVung, spec "cach"): RaiTheoCach đổi thành KhoiCung cho từng lượt RaiLoi
            public bool KhoiCung;                // dựng phòng theo khối cứng (luật 12/12, KhoiCung.cs); false = dựng từ nét như trước
            public Func<List<List<Point2d>>, List<string>, bool> Chot; // chỉ khi tự chọn, mọi phòng: (vùng, tên phòng không vùng) ngay trước khi vẽ; false = cách này thua, dừng, chưa vẽ gì
            public int LoaiTran;
            public Dictionary<string, object> Tc;
            public ObjectId[] Ids;               // đối tượng quét chọn
            public double[] HopChon;             // khung quét chọn (chỉ dựng phòng có tâm trong khung); null = không giới hạn
            public List<double[]> Khung;         // rai_phong nhiều khung: từng mặt bằng trong "hop" (HopChon = hộp trùm mọi khung); null = một khung
            public double[] HopTren;             // rai_phong "hop_tren": khung tầng ngay trên, chỉ đọc dấu X, không vẽ vùng
            public bool TimTren = true;          // không có HopTren thì tự tìm mặt bằng tầng ngay trên theo tên (TangTren.cs); spec "hop_tren": false = tắt
            public double SoTren = double.NaN;   // số tầng của HopTren khi máy tự tìm: ghép phòng không đạt thì RaiLoi ném KhongGhepTren
            public List<TenMatBang> TenMb;       // mọi tên mặt bằng có số tầng của bản vẽ (kể cả ngoài khung quét); null = không xét
            public HashSet<string> Mau = new HashSet<string>(), DamMau;
            public Func<Point2d[], bool> GiuDam;
            public List<Point2d[]> DamThem, TimTay = new List<Point2d[]>();
            public HashSet<ObjectId> IdDam = new HashSet<ObjectId>();
            public ObjectId KhoiDam = ObjectId.Null;
            public HoiDiemRai HoiDiem;
            public Func<string, int> HoiMatBao;  // câu hỏi -> DIEM (Có), XONG (Không), HUY
            // Kết quả
            public int Tong, SoVung, SoPhong, SoHo, SoBo, DauSoat, SoVungBo, SoCanSoat; // DauSoat: số dấu PCCC_SOAT vừa vẽ (bước 1); SoVungBo: số phòng vừa vẽ lên PCCC_VUNG_BO; SoCanSoat: số chỗ trước khi cắt 30
            public List<string> TenKhongVung;    // bước 1, mọi phòng: "chữ tên@x,y" không nằm trong vùng nào
            public string CachVi;                // tự chọn: vì sao lấy cách này
            public bool ChuaSo;                  // tự chọn: một cách quá hạn nên chưa so được hai cách
            public List<string> CanSoat;         // chữ "S = .. m²" lệch vùng (SoChuS), rồi tự chọn: "m²@x,y vì" chỗ hai cách khác nhau (đưa ra tối đa 30)
            public List<string> CumGhep;         // tự chọn: "m² thắng => m² thua@x,y vì" từng cụm đã lấy theo cách thua (GhepCum)
            public List<List<Point2d>> VungGhep; // tự chọn: danh sách phòng sau khi ghép, RaiLoi của cách thắng dùng thay vùng của nó; null = không ghép
            // RaiLoi ghi ngay trước Chot: mọi tên phòng, sảnh phải có vùng (chữ@x,y, vùng này có chứa nó không) và các phòng đang chia khoang
            public List<KeyValuePair<string, Func<List<Point2d>, bool>>> TenXet;
            public List<List<Point2d>> Mat;      // mọi mặt kín của cách này, chưa lọc: nối khúc cuối hành lang (ThemHanhLangNho)
            public NenKhoi Nen;                  // nền khối cứng: dải kính, nét lẻ (gopKinh), khoang thang đã bỏ (boDung); null = cách cũ
            public List<Point2d> ChuTen = new List<Point2d>(); // chữ là tên phòng dù không có chữ PHÒNG (CỬA HÀNG, BẾP), đã trừ ghi chú (gopKinh)
            public List<Point2d> ChuSan = new List<Point2d>(); // chữ sân: vùng chỉ có chữ này không tính vào tổng m² khi so hai cách
            public List<Point2d> TenKhoang = new List<Point2d>(); // chữ là tên phòng khi nằm trong khoang thang 8(i), kể cả tên tắt, tên có số thứ tự (LaTenKhoang); chỉ boDung dùng
            public List<List<Point2d>> Gieng = new List<List<Point2d>>(); // giếng thang máy trong các phòng bỏ vì chữ thang (LaChoBoDung)
            public List<List<Point2d>> BuongChu = new List<List<Point2d>>(); // và buồng thang bộ theo chữ
            public HashSet<List<Point2d>> ChaKhoang;
            public List<List<Point2d>> OXBo = new List<List<Point2d>>(), OXGiu = new List<List<Point2d>>(); // ô dấu X lớn đã xét: bỏ vì không có thang; giữ (có thang, có tên phòng, tầng trên có sàn)
            public List<KeyValuePair<List<Point2d>, string>> XetMai = new List<KeyValuePair<List<Point2d>, string>>(); // ô dấu X lớn -> lý do chưa chắc có mái, "" = có mái (ChuaRoMai); cách cũ dùng lại của khối cứng để hai cách cùng quyết định
            public List<List<Point2d>> HLBo = new List<List<Point2d>>(), SanBo = new List<List<Point2d>>(); // hành lang bên đã bỏ; sân trong, thang hở đã bỏ (mọi dải đều có dòng in)
            public List<KeyValuePair<List<Point2d>, string>> VungBo;     // phòng đã bỏ + lý do ngắn (GhiBo), tạo mới mỗi lượt RaiLoi: k, c của RaiTuChon không chung danh sách
            public List<KeyValuePair<Point2d, double>> ChuS; // và chữ "S = .. m²" (ChuDienTich)
            public HashSet<Point2d> ChuSTen;     // các chỗ trong ChuS mà số m² ghi kèm tên phòng
            public List<Point2d[]> CanhTruot = new List<Point2d[]>(); // hộp cánh cửa lùa dày ≤ 0,1 m (GhepCum)
            public List<Point2d> DauWc = new List<Point2d>(); // chữ WC, thiết bị vệ sinh trừ lavabo (GhepCum)
            public List<Point2d> DauNho = new List<Point2d>(); // hình kín hay cung cỡ bồn cầu, trừ lavabo; thẻ cửa, cột cũng khớp (GhepCum)
            public List<Point2d[]> LanCan = new List<Point2d[]>(); // và lan can theo hình (LaBanCong)
            public List<Point2d> Sanh = new List<Point2d>(), ChuHanhLang = new List<Point2d>(); // và chữ SẢNH, chữ HÀNH LANG (RanhSanhMat)
            public List<KeyValuePair<Point2d, double>> TenTang; // và tên mặt bằng có số tầng (HopTang)
            public List<string> SoatBo;          // và dòng soát của vùng bỏ theo hình; Chot sửa ngay trên danh sách này
            public Dictionary<List<Point2d>, List<Point2d>> KhoangChia; // và khoang dầm -> phòng; Chot thêm khoang của tầng lấy theo cách kia
            public List<List<Point2d>> DuoiLo = new List<List<Point2d>>(); // chỗ dưới ô X tầng trên đã trừ khỏi vùng
            public List<List<Point2d>> CumKhoet = new List<List<Point2d>>(); // cụm thang có dấu đã khoét và chiếu nghỉ của nó (CumThang.cs): nhận đúng rồi bỏ, cách kia không có vùng ở đó thì không tính là "ít m² hơn", như WC
            public List<List<Point2d>> ThangKhoet = new List<List<Point2d>>(); // và hộp thang đã khoét khỏi vùng, tạo mới mỗi lượt như VungBo
            public List<string> CachTang;        // tự chọn, quét nhiều tầng: "tầng 1: cách cũ (số của hai cách; vì ...)", chỉ khi chọn riêng từng tầng khác chọn chung
            public TuyChonRai Ban() { return (TuyChonRai)MemberwiseClone(); }
        }

        /// Đoạn dầm có sâu (> 0,3 m dưới sàn) không: cỡ nhập tay (SuaDam) thắng, rồi ký hiệu b x h gần nhất (ưu tiên chữ song song nét), rồi cỡ chung.
        static Func<Point2d[], bool> GiuDam(List<KeyValuePair<Point2d, Vector2d>> nhan, List<KeyValuePair<Point2d[], double>> suaDam, double sauChung, double daySan, double m)
        {
            return dn =>
            {
                double gan = double.MaxValue, d = -1;
                // KOCHAM 16/11: nhãn gần nhất hay là nhãn dầm cắt ngang (dầm sâu bị coi nông, 2 cặp khoang gộp): ưu tiên nhãn chữ song song nét dầm.
                Vector2d u = (dn[1] - dn[0]).GetNormal();
                Point2d g = dn[0] + (dn[1] - dn[0]) * 0.5;
                foreach (KeyValuePair<Point2d[], double> kv in suaDam) // cỡ nhập tay (SuaDam): đoạn song song, trung điểm nằm trên nét đã bấm
                {
                    Vector2d w = kv.Key[1] - kv.Key[0];
                    if (w.Length > 1e-9 && Math.Abs(u.X * w.Y - u.Y * w.X) <= 0.02 * w.Length && CachDoan(kv.Key, g) <= 0.05 / m)
                        return kv.Value - daySan > 0.3 + 1e-9;
                }
                foreach (bool songSong in new[] { true, false })
                {
                    foreach (KeyValuePair<Point2d, Vector2d> kv in nhan)
                    {
                        if (songSong && Math.Abs(u.X * kv.Value.Y - u.Y * kv.Value.X) > 0.26 * kv.Value.Length) continue;
                        double c = CachDoan(dn, kv.Key);
                        if (c < gan) { gan = c; d = kv.Value.Length; }
                    }
                    if (gan <= 10 / m) break;
                }
                if (gan <= 10 / m) return d - daySan > 0.3 + 1e-9;               // ký hiệu gần nhất trong 10 m
                return sauChung > 0 ? sauChung - daySan > 0.3 + 1e-9 : true;     // không ký hiệu gần, không cỡ chung: coi là dầm sâu (chia khoang, rải dày hơn)
            };
        }

        /// Buồng thang hai vế cạnh nhau mà hộp bậc chưa tới 1/2 vùng (24/12, nhà phố lửng: 4,28 / 8,82 m²): cùng luật buong_2_ve bên dưới nhưng đọc từ nét bậc, vì vế có nét cắt bị chia nên ThangBo chỉ có một vế.
        /// b: đầu các nét bậc trong f, từng cặp. Hai vế: mỗi nửa bề ngang hộp bậc có ≥ 3 nét dài ≤ 0,6 bề ngang (nét bậc cuối có thể vẽ chung); ≥ 90 % vùng nằm trong bề ngang đó kéo dài theo hướng đi; mỗi đầu còn lại ≤ 1 lần bề ngang (chiếu nghỉ; dài hơn là sảnh, phòng thông với thang).
        static bool BuongHaiVe(List<Point2d> f, List<Point2d> b, double m)
        {
            Vector2d u = b[1] - b[0];
            if (u.Length <= 0) return false;
            u = u.GetNormal();
            Vector2d v = new Vector2d(-u.Y, u.X);
            Point2d o = b[0];
            Func<List<Point2d>, Vector2d, double[]> tam = (ds, w) => new[] { ds.Min(p => (p - o).DotProduct(w)), ds.Max(p => (p - o).DotProduct(w)) };
            double[] bu = tam(b, u), bv = tam(b, v), fv = tam(f, v);
            double ngang = bu[1] - bu[0], e = 0.05 / m;
            double[] giua = Enumerable.Range(0, b.Count / 2).Where(i => b[2 * i].GetDistanceTo(b[2 * i + 1]) <= 0.6 * ngang).Select(i => (b[2 * i] + (b[2 * i + 1] - b[2 * i]) * 0.5 - o).DotProduct(u) - (bu[0] + bu[1]) / 2).ToArray();
            if (giua.Count(x => x < 0) < 3 || giua.Count(x => x > 0) < 3 || bv[0] - fv[0] > ngang || fv[1] - bv[1] > ngang) return false;
            List<Point2d> dai = new[] { new[] { bu[0] - e, fv[0] - e }, new[] { bu[1] + e, fv[0] - e }, new[] { bu[1] + e, fv[1] + e }, new[] { bu[0] - e, fv[1] + e } }.Select(z => o + u * z[0] + v * z[1]).ToList();
            return DtChung(f, dai) >= 0.9 * Math.Abs(DienTichDaGiac(f));
        }

        /// Vùng f là buồng thang: hộp bao nét bậc (bac) trong f ≥ 1/2 f, hoặc BuongHaiVe. coTen: f chứa tên phòng thì không xét BuongHaiVe (phòng khách thông với thang hai vế).
        static bool LaBuongThang(List<Point2d> f, List<Point2d[]> bac, double m, bool coTen)
        {
            List<Point2d> b = bac.Where(s => TrongDaGiac(f, s[0] + (s[1] - s[0]) * 0.5)).SelectMany(s => s).ToList();
            return b.Count > 0 && ((b.Max(q => q.X) - b.Min(q => q.X)) * (b.Max(q => q.Y) - b.Min(q => q.Y)) >= 0.5 * Math.Abs(DienTichDaGiac(f)) || !coTen && BuongHaiVe(f, b, m));
        }

        static List<Point2d> GocHop(Point2d[] h) { return new List<Point2d> { h[0], new Point2d(h[1].X, h[0].Y), h[1], new Point2d(h[0].X, h[1].Y) }; }

        /// Vùng f (khối cứng) trừ hộp thang o khi KhoetHop không ra một vòng: phòng đi vòng quanh vách lửng cạnh thang, dải ô mở giữa đầu vách và tường không nhập được vào vùng (NhapDaiMo: vách thành lỗ)
        /// nên trừ thang là đứt đôi. Nối lại các mảnh qua chính ô mở đó. Null: còn mảnh không nối được (chiếu nghỉ, thang chắn ngang phòng) hoặc thang giữa phòng.
        static List<Point2d> TruThangVach(NenKhoi n, List<Point2d> f, List<Point2d> o)
        {
            HashSet<List<Point2d>> lo = new HashSet<List<Point2d>>();
            List<List<Point2d>> manh = TruVung(f, o, 0.002 / n.M, lo);
            if (manh == null || manh.Count == 0 || lo.Count > 0) return null;
            manh = manh.OrderByDescending(g => Math.Abs(DienTichDaGiac(g))).ToList();
            while (manh.Count > 1)
            {
                var noi = manh.Skip(1).Select(g => new { G = g, Hop = NoiQuaCau(n, g, manh[0]) ?? NoiQuaCau(n, manh[0], g) }).FirstOrDefault(x => x.Hop != null); // nhà xoay 45°: Region hợp theo thứ tự này ra rỗng, đổi thứ tự thì ra
                if (noi == null) return Math.Abs(DienTichDaGiac(manh[1])) * n.M * n.M < 0.3 ? manh[0] : null; // mẩu ô mở ở đầu vách mà vùng đã nhập (0,1 x 1 m): không phải sàn, bỏ
                manh.Remove(noi.G);
                manh[0] = noi.Hop;
            }
            return manh[0];
        }

        /// Hộp cụm vế thang cạnh nhau (hở ≤ 0,6 m, chồng ≥ 1/2 theo phương kia) ôm hộp h.
        static Point2d[] CumVe(Point2d[] h, List<Point2d[]> ve, double m)
        {
            Point2d[] c = { h[0], h[1] };
            for (bool them = true; them;)
            {
                them = false;
                foreach (Point2d[] v in ve)
                {
                    double gx = Math.Max(c[0].X, v[0].X) - Math.Min(c[1].X, v[1].X), gy = Math.Max(c[0].Y, v[0].Y) - Math.Min(c[1].Y, v[1].Y);
                    if (v[0].X >= c[0].X && v[0].Y >= c[0].Y && v[1].X <= c[1].X && v[1].Y <= c[1].Y || !(gx <= 0.6 / m && -gy >= 0.5 * (v[1].Y - v[0].Y) || gy <= 0.6 / m && -gx >= 0.5 * (v[1].X - v[0].X))) continue;
                    c = new[] { new Point2d(Math.Min(c[0].X, v[0].X), Math.Min(c[0].Y, v[0].Y)), new Point2d(Math.Max(c[1].X, v[1].X), Math.Max(c[1].Y, v[1].Y)) };
                    them = true;
                }
            }
            return c;
        }

        /// Trừ thang o khỏi vùng f mà đứt thành nhiều mảnh (27/12, tầng hầm chung cư: sảnh và lối đi hai bên thang dính làm một; khách sạn: chiếu nghỉ sau thang còn vùng). Mảnh là chiếu nghỉ thì bỏ theo thang, thêm vào chieu:
        /// không phải phòng (phong), giáp đầu vế (cạnh hộp thang song song nét bậc, huong) ≥ 80 % bề ngang của nó, sâu trung bình không quá sau (1,3 lần bề rộng một vế). Giáp bên hông vế là phần nhà sau thang. Mảnh khác là phòng riêng, trả về lớn nhất đứng đầu.
        /// Null: không đứt, có mảnh quá nhỏ để là phòng (dưới 4 m², rộng trung bình dưới 0,7 m), hoặc thang nằm giữa phòng.
        static List<List<Point2d>> TachBoiThang(List<Point2d> f, List<Point2d> o, Vector2d huong, double sau, double m, Func<List<Point2d>, bool> phong, List<List<Point2d>> chieu)
        {
            double e = 0.005 / m;
            HashSet<List<Point2d>> lo = new HashSet<List<Point2d>>();
            Func<List<Point2d>, double> dt = g => Math.Abs(DienTichDaGiac(g)) * m * m;
            List<List<Point2d>> manh = TruVung(f, o, 0.002 / m, lo), kq = new List<List<Point2d>>();
            if (manh == null || manh.Count < 2 || lo.Count > 0) return null;
            foreach (List<Point2d> g in manh.Where(g => dt(g) >= 0.3).OrderByDescending(dt)) // dưới 0,3 m²: vụn sát mép thang, không phải sàn
            {
                bool la = false;
                for (int i = 0; i < 4 && kq.Count > 0 && !la; i++)
                {
                    Point2d a = o[i];
                    double dai = a.GetDistanceTo(o[(i + 1) % 4]), chung = 0;
                    Vector2d u = (o[(i + 1) % 4] - a).GetNormal(), v = new Vector2d(-u.Y, u.X);
                    Func<List<Point2d>, double> be = ds => ds.Max(p => (p - a).DotProduct(u)) - ds.Min(p => (p - a).DotProduct(u));
                    for (int j = 0; j < g.Count; j++)
                    {
                        Vector2d p = g[j] - a, q = g[(j + 1) % g.Count] - a;
                        if (Math.Abs(p.DotProduct(v)) <= e && Math.Abs(q.DotProduct(v)) <= e)
                            chung += Math.Max(0, Math.Min(dai, Math.Max(p.DotProduct(u), q.DotProduct(u))) - Math.Max(0, Math.Min(p.DotProduct(u), q.DotProduct(u))));
                    }
                    la = Math.Abs(u.DotProduct(huong)) > 0.99 && chung >= 0.8 * be(g) && Math.Abs(DienTichDaGiac(g)) <= be(g) * sau;
                }
                if (la && !phong(g)) chieu.Add(g);
                else if (kq.Count > 0 && (dt(g) < 4 || 2 * dt(g) / (ChuVi(g) * m) < 0.7)) return null;
                else kq.Add(g);
            }
            return kq;
        }

        /// " @x,y" cho từng mặt bị bỏ (điểm trong mặt, toạ độ bản vẽ): người dùng / AI soi lại được, bấm điểm đó để rải.
        static string TaiMat(IEnumerable<List<Point2d>> ds) { return string.Concat(ds.Select(f => " @" + ToaDoGon(DiemTrongMat(f)))); }
        static string ToaDoGon(Point2d p) { return Lt(p.X).ToString(CultureInfo.InvariantCulture) + "," + Lt(p.Y).ToString(CultureInfo.InvariantCulture); }

        /// Chạy RaiLoi theo t.Cach; người dùng chọn Doicach (HoiDiem đổi t.Cach rồi trả HUY) thì dựng lại. Trả bộ tham số của cách đã dùng (mang kết quả).
        static TuyChonRai RaiTheoCach(TuyChonRai t)
        {
            TuyChonRai coTren = RaiCoTangTren(t);
            if (coTren != null) return coTren;
            while (true)
            {
                string cach = t.Cach;
                TuyChonRai kq = t;
                // vùng chọn đã có PCCC_VUNG (bước 2): không dựng phòng nên không có gì để chọn
                if (cach == "tu" && t.LoaiTran != 2 && VungTrongChon(t.Db, t.Ids).Count == 0) kq = RaiTuChon(t);
                else { t.KhoiCung = cach != "cu"; RaiLoi(t); }
                if (t.Cach == cach) return kq;
            }
        }

        /// "hop_tren": người gọi đã nói tầng nào nằm trên nên tên mặt bằng của khung đó không cần có (hay nằm ngoài khung). Một khung "hop": lấy số tầng đọc được
        /// duy nhất, không có thì 1; tầng trên = số lớn nhất + 1. Nhiều khung "hop" vẫn cần tên mặt bằng của từng khung. soTren: số tầng thật khi máy tự tìm (NaN = không biết).
        static void TenTangTren(NhanThem them, List<double[]> khung, double[] tren, double soTren)
        {
            Func<double[], Point2d, double> cach = (h, p) => Math.Max(0, Math.Max(h[0] - p.X, p.X - h[2])) + Math.Max(0, Math.Max(h[1] - p.Y, p.Y - h[3]));
            Func<double[], Point2d> giua = h => new Point2d((h[0] + h[2]) / 2, (h[1] + h[3]) / 2);
            List<KeyValuePair<Point2d, double>> ten = them.TenTang.Where(t => khung.Min(h => cach(h, t.Key)) <= cach(tren, t.Key)).ToList();
            double[] so = ten.Select(t => t.Value).Distinct().ToArray();
            if (khung.Count == 1 && (double.IsNaN(soTren) || so.Length < 2)) // tự tìm: một khung quét nhiều tầng thì giữ tên từng tầng
            {
                ten = new List<KeyValuePair<Point2d, double>> { new KeyValuePair<Point2d, double>(giua(khung[0]), so.Length == 1 ? so[0] : 1) };
            }
            if (ten.Count > 0) ten.Add(new KeyValuePair<Point2d, double>(giua(tren), double.IsNaN(soTren) ? ten.Max(t => t.Value) + 1 : soTren));
            them.TenTang = ten;
        }

        const int HAN_KHOI_S = 30; // khối cứng của tự chọn chạy quá thế này thì nhường cách cũ
        const int CHUA_VE_S = 10;  // cách cũ chạy sau khối cứng phải dừng trước hạn gói chừng này, để còn giờ chọn và vẽ khối cứng

        /// Tự chọn cách nhận vùng cho từng bản vẽ (người dùng 23/12): "mọi phòng" thì dựng cả khối cứng lẫn cách cũ trên cùng tập đối tượng, so ở Chot (RaiLoi chưa ghi gì
        /// vào bản vẽ trước chỗ đó), chỉ cách thắng vẽ và in nhật ký; quét nhiều tầng thì chọn riêng từng tầng. Khối cứng không dựng được phòng nào: cách cũ chạy trọn. Bấm điểm: khối cứng (RaiLoi lấy cách cũ cho điểm trượt).
        static TuyChonRai RaiTuChon(TuyChonRai t)
        {
            TuyChonRai k = t.Ban(), c = t.Ban();
            bool daHoi = false, cuThang = false;
            HoiDiemRai tatCa = (bool dau, out Point2d diem) => { diem = Point2d.Origin; return TAT_CA; };
            List<string> ghiK = new List<string>(), ghiC = new List<string>(); // nhật ký giữ lại tới khi biết cách thắng; null = in thẳng
            Func<List<string>, int> demU = u => u.Count(x => !x.StartsWith("SẢNH@", StringComparison.Ordinal)); // sảnh hở, sảnh thang không vùng là đúng luật (khung 6 rải sprinkler)
            Action<List<string>> inRa = l => { foreach (string x in l) t.Ed.WriteMessage(x); };
            bool tron = false; // vùng lấy từ cả hai cách (từng tầng một cách): in cả nhật ký của cách kia
            Func<List<List<Point2d>>, List<string>, List<List<Point2d>>, List<string>, bool> khoiThang = (vC, uC, vK, uK) =>
            {
                Func<List<List<Point2d>>, double> tong = v => v.Sum(f => Math.Abs(DienTichDaGiac(f))) * t.M * t.M;
                Func<List<List<Point2d>>, int, string> so = (v, u) => v.Count + "/" + u + "/" + Math.Round(tong(v), 1).ToString(CultureInfo.InvariantCulture);
                // vùng thò ra ngoài khung quét là mặt bao ngoài nhà (Hoàng Gia T5 cách cũ: 1560 m² trong khung 573 m²): không tính vào T, S; khung cắt ngang mọi vùng thì tính hết
                double[] hc = t.HopChon;
                double e = 0.001 / t.M;
                Func<List<List<Point2d>>, List<List<Point2d>>> trong = v => v.Where(f => (t.Khung ?? new List<double[]> { hc }).Any(h => f.All(p => p.X >= h[0] - e && p.X <= h[2] + e && p.Y >= h[1] - e && p.Y <= h[3] + e))).ToList();
                List<string> soatC = new List<string>(), soatK = new List<string>();
                int coC = vC.Count, coK = vK.Count;
                vC = BoOXChung(vC, c.OXGiu, k.OXBo, "khối cứng", t.M, soatC, c.SoatBo);
                vK = BoOXChung(vK, k.OXGiu, c.OXBo, "cách cũ", t.M, soatK, k.SoatBo);
                List<List<Point2d>> tC = vC, tK = vK;
                bool catHet = false;
                if (hc != null) { tC = trong(vC); tK = trong(vK); if (tC.Count + tK.Count == 0) { tC = vC; tK = vK; catHet = true; } }
                // Ban công (có chữ), buồng thang mà một cách đã nhận ra và bỏ: cách kia phủ lên đó là nuốt chỗ không vùng, không phải tìm thêm phòng. Không trừ thì cách nuốt ban công thắng nhờ
                // m² lớn hơn, chiếu nghỉ thang ngoài nhà thành "phòng bỏ trống" (khách sạn T2). Hộp thang một cách đã khoét cũng vậy (cách kia không trừ được bậc, 27/12). Khoang thang luật 8(i) mà khối cứng bỏ (MatKhoang) cũng vậy, trừ khi trong đó có chữ tên phòng (bếp cạnh thang nhà phố, LaTenKhoang): đó là phòng thật
                Func<TuyChonRai, List<List<Point2d>>> boDung = x => x.VungBo.Where(b => LaChoBoDung(b, x, k.Nen, x == k ? vC : vK, t.M)).Select(b => b.Key).Concat(x.Nen != null ? x.Nen.MatKhoang.Where(f => !c.TenKhoang.Any(p => TrongDaGiac(f, p))) : new List<List<Point2d>>()).Concat(x.ThangKhoet).ToList();
                List<List<Point2d>> boC = boDung(c), boK = boDung(k);
                // m² phòng một cách đã nhận là WC rồi bỏ, trừ phần cách kia có vùng (phòng thật bị bỏ nhầm vì nuốt chữ WC thì không được tính) và phần cách kia cũng bỏ là WC (hai bên bằng nhau, không giải thích được vì sao ít m² hơn): cũng là phòng dựng được. Không cộng lại thì cách nhận thêm được
                // WC lại thua vì "ít m² hơn" (trường học 27/12: bỏ đúng ba WC làm cách cũ thắng, mà cách cũ có mảng 347 m² tràn ra sân)
                Func<TuyChonRai, IEnumerable<List<Point2d>>> boWc = x => x.VungBo.Where(b => b.Value == "WC" || b.Value == "khu WC").Select(b => b.Key);
                Func<TuyChonRai, TuyChonRai, List<List<Point2d>>, Func<Point2d, bool>, double> wcBo = (x, y, vungY, thuoc) => boWc(x).Concat(x.CumKhoet).Where(b => thuoc(DiemTrongMat(b)))
                    .Sum(b => Math.Max(0, Math.Abs(DienTichDaGiac(b)) - vungY.Concat(boWc(y)).Concat(y.CumKhoet).Sum(f => DtChung(f, b)))) * t.M * t.M;
                // Chấm một nhóm vùng (cả lượt, hoặc riêng một tầng; thuoc = điểm thuộc nhóm): khối cứng thắng không, vì sao, điều a / b quyết định
                Func<List<List<Point2d>>, int, List<List<Point2d>>, int, Func<Point2d, bool>, Tuple<bool, string, bool>> cham = (aC, nC, aK, nK, thuoc) =>
                {
                    double[] phuC, phuK;
                    int[] chuaC, chuaK;
                    SoHaiCach(aC, aK, out phuC, out chuaC, out phuK, out chuaK);
                    List<List<Point2d>> chiK = DeTrong(aK, phuK, t.M), chiC = DeTrong(aC, phuC, t.M);
                    Func<List<Point2d>, bool> laPhong = f => !LaBanCong(f, c.LanCan, aC.Concat(aK), t.M); // ban công để trống là đúng luật
                    bool haiCach = aC.Count > 0 && aK.Count > 0; // một cách không ra vùng nào thì luật a đã quyết, khỏi dò lan can
                    Func<List<Point2d>, TuyChonRai, bool> oThang = (f, y) => y.ThangKhoet.Any(b => PhanTrong(f, b) >= 0.6); // chiếu nghỉ cách kia đã bỏ theo thang không phải phòng để trống (27/12)
                    int trongC = haiCach ? chiK.Count(f => laPhong(f) && !oThang(f, c)) : 0, trongK = haiCach ? chiC.Count(f => laPhong(f) && !oThang(f, k)) : 0;
                    int ranhC = RanhSanhMat(aC, aK, c.Sanh, c.ChuHanhLang), ranhK = RanhSanhMat(aK, aC, c.Sanh, c.ChuHanhLang);
                    // Vùng khối cứng tựa dải kính mà chứa từ hai vùng của cách cũ, mỗi vùng có tên phòng riêng, giữa hai vùng có vách mỏng vẽ ra (NganMong): mặt tiền kính đã là ranh, vách kính trong nhà
                    // thì khối cứng chưa nhận nên gộp (ba cửa hàng thành một). Vách lửng, bậc, chữ tên không phải ranh: không tính. N vùng có tên nối liền nhau qua vách (kể cả qua một vùng không tên: ba phòng ngủ cùng mở ra ban công) là mất N − 1 ranh.
                    int gopKinh = k.Nen == null ? 0 : aK.Where(f => k.Nen.Kinh.Any(q => TuaKinh(f, q, t.M))).Sum(f =>
                    {
                        List<List<Point2d>> g = aC.Where(x => PhanTrong(x, f) >= 0.6).ToList();
                        if (g.Count < 2) return 0;
                        int[] cum = Enumerable.Range(0, g.Count).ToArray();
                        for (int i = 0; i < g.Count; i++)
                            for (int j = i + 1; j < g.Count; j++)
                            {
                                if (cum[i] == cum[j] || !NganMong(g[i], g[j], f, k.Nen)) continue;
                                int bo = cum[j];
                                for (int x = 0; x < cum.Length; x++) if (cum[x] == bo) cum[x] = cum[i];
                            }
                        return Enumerable.Range(0, g.Count).Where(i => c.ChuTen.Any(p => TrongDaGiac(g[i], p)) || c.TenXet.Any(z => z.Value(g[i]) && !g.Any(y => y != g[i] && z.Value(y))))
                            .GroupBy(i => cum[i]).Sum(q => q.Count() - 1);
                    });
                    bool khac = chiK.Count + chiC.Count > 0 || chuaC.Concat(chuaK).Any(n => n >= 2);
                    // số mảng của phòng khác mà một cách bỏ trống, trừ ban công; phủ tính cả vùng thò ra ngoài khung như CanSoat (24/12)
                    Func<List<List<Point2d>>, List<List<Point2d>>, List<List<Point2d>>, int> mang = (kia, trongHan, co) => kia.Except(trongHan).SelectMany(f => MangBoTrong(f, co, t.M)).Count(g => g.Value == null || laPhong(g.Value) && !(co == vC ? boC : boK).Any(b => PhanTrong(g.Value, b) >= 0.6));
                    // m² ban công, buồng thang mà vùng nuốt; vùng gần trọn là chỗ đó thì có khi cách kia nhận nhầm phòng thật (kệ, sàn gỗ thành bậc thang): không trừ,
                    // riêng thang đã khoét, chiếu nghỉ đã bỏ (khoet) thì luôn trừ: hai cách dò chung một bộ thang, vùng nằm trên đó không phải là tìm được thêm phòng (27/12: cách cũ coi chiếu nghỉ là phòng nên nhiều m² hơn, máy chọn nhầm cách)
                    Func<List<List<Point2d>>, List<List<Point2d>>, List<List<Point2d>>, double> nuot = (v, bo, khoet) => v.Sum(f => { double d = bo.Sum(b => DtChung(f, b)); return d < 0.5 * Math.Abs(DienTichDaGiac(f)) ? d : khoet.Sum(b => DtChung(f, b)); }) * t.M * t.M;
                    // sân rộng còn giữ vùng (quá ngưỡng L5) không phải phòng: cách nào có nó cũng không phải là tìm được nhiều phòng hơn (nhà xưởng 27/12: sân 264 m² làm showroom bị xé)
                    Func<List<List<Point2d>>, List<List<Point2d>>> boSan = v => v.Where(f => !c.ChuSan.Any(p => TrongDaGiac(f, p)) || c.ChuTen.Any(p => TrongDaGiac(f, p)) || c.TenXet.Any(x => x.Value(f))).ToList();
                    List<List<Point2d>> sC = boSan(aC), sK = boSan(aK);
                    // Chỗ dưới ô X tầng trên một cách đã trừ (ChieuThongTang): cách kia không thấy dấu X đó thì không được thắng nhờ m² của nó (căn hộ 27/12)
                    Func<List<List<Point2d>>, List<List<Point2d>>, double> duoiLo = (v, lo) => v.Sum(f => lo.Sum(b => DtChung(f, b))) * t.M * t.M;
                    double nuotC = nuot(sC, boK, k.ThangKhoet) + duoiLo(sC, k.DuoiLo), nuotK = nuot(sK, boC, c.ThangKhoet) + duoiLo(sK, c.DuoiLo);
                    string vi;
                    double dtC = tong(sC) - nuotC, dtK = tong(sK) - nuotK, wcC = wcBo(c, k, aK, thuoc), wcK = wcBo(k, c, aC, thuoc);
                    bool vunHoacRong, r = ChonKhoi(aC.Count, nC, dtC, wcC, trongC, ranhC, () => mang(aK, chiK, vC), aK.Count, nK, dtK, wcK, trongK, ranhK, gopKinh, () => mang(aC, chiC, vK), khac || nuotC + nuotK >= 0.05, out vi, out vunHoacRong);
                    if (nuotC + nuotK >= 0.05) vi += string.Format(CultureInfo.InvariantCulture, " (tổng m² đã trừ ban công, sân, buồng thang, chỗ dưới ô X mà cách kia bỏ: cách cũ {0:0.#}, khối cứng {1:0.#})", nuotC, nuotK);
                    return Tuple.Create(r, vi, vunHoacRong);
                };
                Tuple<bool, string, bool> ca = cham(tC, demU(uC), tK, demU(uK), p => true);
                bool kh = ca.Item1;
                string viSao = ca.Item2;
                // Quét nhiều tầng (24/12, Hoàng Anh 2 T1 + T2: tầng 1 cách cũ, tầng 2 khối cứng): quét chung phải ra như quét riêng, nên chấm lại từng tầng. Mọi tầng cùng cách với cả lượt thì thôi.
                // Vùng, tên phòng thuộc tầng có hộp gần nhất, ≤ 15 m; không thuộc tầng nào: theo cách chính. Vùng thò ra ngoài khung: theo cách của tầng đó.
                List<KeyValuePair<string, double[]>> tang = catHet ? new List<KeyValuePair<string, double[]>>() : HopTang(t, tC.Concat(tK).ToList(), c.TenTang ?? k.TenTang);
                Func<Point2d, int> tangCua = p => Enumerable.Range(0, tang.Count).Where(i => CachKhung(tang[i].Value, p) <= TEN_XA_M / t.M).OrderBy(i => CachKhung(tang[i].Value, p)).DefaultIfEmpty(-1).First();
                Func<List<List<Point2d>>, int, List<List<Point2d>>> cuaTang = (v, i) => v.Where(f => tangCua(DiemTrongMat(f)) == i).ToList();
                Func<List<string>, int, int> demTang = (u, i) => demU(u.Where(x => tangCua(TaiDong(x)) == i).ToList());
                Tuple<bool, string, bool>[] chon = Enumerable.Range(0, tang.Count).Select(i =>
                {
                    List<List<Point2d>> aC = cuaTang(tC, i), aK = cuaTang(tK, i);
                    return aC.Count + aK.Count == 0 ? null : cham(aC, demTang(uC, i), aK, demTang(uK, i), p => tangCua(p) == i); // null: tầng không có vùng nào
                }).ToArray();
                bool rieng = chon.Any(x => x != null && x.Item1 != kh);
                if (rieng) // cách chính (vẽ, in nhật ký) = cách phủ nhiều m² hơn trong các tầng nó thắng
                {
                    Func<bool, double> m2 = x => Enumerable.Range(0, tang.Count).Where(i => chon[i] != null && chon[i].Item1 == x).Sum(i => tong(cuaTang(x ? tK : tC, i)));
                    kh = m2(true) >= m2(false);
                    viSao = "chọn riêng từng tầng (cach_tang)";
                }
                Func<int, bool> layKia = i => i >= 0 && chon[i] != null && chon[i].Item1 != kh;
                tron = Enumerable.Range(0, tang.Count).Any(layKia);
                TuyChonRai thang = kh ? k : c, thua = kh ? c : k;
                thang.CachVi = "cách cũ " + so(tC, demU(uC)) + "; khối cứng " + so(tK, demU(uK)) + "; vì " + viSao;
                List<string> ghi = new List<string>(), chan = new List<string>(), cs = new List<string>();
                List<List<Point2d>> tT = kh ? tK : tC, ngoai = (kh ? vK : vC).Where(f => !tT.Contains(f)).ToList();
                bool coHop = false; // có hành lang vừa hợp (HopHanhLang), vừa thêm (ThemHanhLangNho)
                // Một nhóm vùng đã chọn cách (khi): ghép cụm rồi ghi chỗ soát; thuoc = điểm thuộc nhóm. Trả vùng của cách thắng sau khi ghép.
                Func<bool, List<List<Point2d>>, List<List<Point2d>>, bool, Func<Point2d, bool>, List<List<Point2d>>> gop = (khi, aC, aK, vun, thuoc) =>
                {
                    TuyChonRai a = khi ? k : c, b = khi ? c : k;
                    string tenA = khi ? "khối cứng" : "cách cũ", tenB = khi ? "cách cũ" : "khối cứng";
                    List<List<Point2d>> vA = khi ? aK : aC, vB = khi ? aC : aK, daBao = new List<List<Point2d>>();
                    chan.AddRange((khi ? soatK : soatC).Where(x => thuoc(TaiDong(x))));
                    // Khu không vùng của cách thắng: dấu hiệu trong mảng (khung kín của thiết bị là khối, khoét khỏi mảng thêm: xét cả thiết bị nằm trong khối chạm mảng), nét bậc, chỗ đã bỏ.
                    // coNhan: số m² hay tên phòng đã nói cách thua đúng, nên không tính dấu hiệu chỉ đoán theo cỡ, bề rộng: hình kín cỡ bồn cầu (vòng tròn thẻ cửa, cột góc phòng), chỗ bỏ vì hẹp, hành lang bên, chữ GEN, HỘP / TRỤC KỸ THUẬT ghi cạnh hộp nhỏ (26/12, trường học, Hoàng Anh 2); THÔNG TẦNG, GIẾNG TRỜI vẫn tính. Nét bậc nằm trên mép mảng là thang đã khoét.
                    List<KeyValuePair<List<Point2d>, string>> daBo = a.VungBo;
                    Func<List<Point2d>, bool, bool> khuBo = (f, coNhan) => k.DauWc.Concat(coNhan ? new List<Point2d>() : k.DauNho).Any(p => TrongDaGiac(f, p) || TbTrenKhoi(k.Nen, f, p))
                        || k.Nen.Chu.Any(z => TrongDaGiac(f, z.Key) && (LaTenKhongVung(z.Value) || RX.Regex.IsMatch(ChuanTen(z.Value), coNhan ? "THONGTANG|GIENGTROI" : CHU_KHONG_SAN)))
                        || k.Nen.Bac.Any(z => TrongDaGiac(f, z[0] + (z[1] - z[0]) * 0.5) && CachVong(f, z[0] + (z[1] - z[0]) * 0.5) > 0.05 / t.M)
                        || daBo.Where(x => (!coNhan || x.Value != "hành lang bên" && x.Value != "ô hẹp, buồng đệm") && !(x.Value == "khu WC" && k.Nen.LoiVao.Any(z => PhanTrong(x.Key, z) >= 0.6))).Select(x => x.Key).Concat(coNhan ? new List<List<Point2d>>() : a.HLBo).Concat(a.SanBo).Concat(a.OXBo).Any(z => DtChung(f, z) * t.M * t.M > 0.1);
                    if (!vun && !catHet) vA = GhepCum(vA, vB, ngoai, a.ChuS, a.ChuSTen, a.TenXet.Where(x => !vA.Concat(ngoai).Any(x.Value)).ToList(), f => a.TenXet.Any(x => x.Value(f)),
                        f => a.ChaKhoang.Contains(f) || b.ChaKhoang.Contains(f), k.Nen, !khi, khuBo, t.M, ghi, chan, daBao, k.CanhTruot);
                    // Cách cũ bỏ vì cạnh WC mà khối cứng, đã xét đường cửa (phongRieng), vẫn có vùng ở đó: lấy vùng khối cứng, kèm dấu soát (chung cư 28/12: phòng ngủ cách cũ chia hai mặt cạnh WC, mất cả hai).
                    if (!khi && !vun && !catHet)
                    {
                        List<List<Point2d>> canhWc = a.VungBo.Where(x => x.Value == "khu WC").Select(x => x.Key).ToList(),
                            phongWc = vB.Where(f => canhWc.Sum(z => DtChung(f, z)) >= 0.6 * Math.Abs(DienTichDaGiac(f)) && !vA.Concat(ngoai).Any(z => DtChung(f, z) * t.M * t.M > 0.1) && !k.DauWc.Any(p => TrongDaGiac(f, p) || TbTrenKhoi(k.Nen, f, p)) && !ThongRong(k.Nen, f)).ToList();
                        if (phongWc.Count > 0)
                        {
                            coHop = true;
                            daBo = a.VungBo.Where(x => x.Value != "khu WC").ToList();
                            phongWc = phongWc.Select(f => NoiPhanThieu(k.Nen, f, canhWc, p => khuBo(p, false) || vA.Concat(ngoai).Concat(vB).Any(g => DtChung(g, p) * t.M * t.M > 0.1))).ToList();
                            vA = vA.Concat(phongWc).ToList();
                            cs.AddRange(phongWc.Select(f => ChoSoat(f, t.M) + SOAT_CANH_WC));
                            a.VungBo.RemoveAll(x => x.Value == "khu WC" && phongWc.Any(f => TrongDaGiac(f, DiemTrongMat(x.Key))));
                        }
                    }
                    if (khi) // vùng GhepCum lấy từ cách cũ, phòng đang chia khoang dầm: không hợp
                    {
                        List<List<Point2d>> hop = HopHanhLang(k.Nen, vA, f => !aK.Contains(f) || a.ChaKhoang.Contains(f), k.Ed);
                        coHop |= hop != vA;
                        vA = hop;
                    }
                    if (!catHet && k.Nen != null) // cả khi cách kia rỗng hay xé vụn: chỉ dựa vào vùng của cách thắng
                    {
                        daBo = a.VungBo.Where(x => x.Value != "khu WC").ToList(); // hành lang nhỏ sát WC cũng bị bo_mat_con_wc ghi là khu WC; khu rửa tay thật có thiết bị, hoặc không đủ cửa của hai phòng
                        List<List<Point2d>> moi = new List<List<Point2d>>(), them = ThemHanhLangNho(k.Nen, vA.Concat(ngoai).ToList(), f => !thuoc(DiemTrongMat(f)) || hc != null && trong(new List<List<Point2d>> { f }).Count == 0 || khuBo(f, true)
                            || k.Nen.Chu.Any(z => TrongDaGiac(f, z.Key) && (RX.Regex.IsMatch(ChuanTen(z.Value), "THANGMAY|LIFT|ELEVATOR") || LoaiKhuTen(ChuanTen(z.Value)) != null || RX.Regex.IsMatch(z.Value.Normalize(), @"^\s*sân(?!\p{L})", RX.RegexOptions.IgnoreCase))) || a.HLBo.Concat(b.HLBo).Any(z => DtChung(f, z) * t.M * t.M > 0.1),
                            f => ngoai.Contains(f) || a.ChaKhoang.Contains(f) || b.ChaKhoang.Contains(f), moi, cs, f => a.VungBo.Any(x => x.Value == "khu WC" && TrongDaGiac(x.Key, DiemTrongMat(f))), null, khi ? null : vB, khi ? null : a.Mat);
                        if (moi.Count > 0)
                        {
                            coHop = true;
                            vA = them.Except(ngoai).ToList();
                            a.Ed.WriteMessage("\n[TKPCCC] hanh_lang_nho=" + moi.Count + " m2=" + string.Join(",", moi.Select(f => Math.Round(Math.Abs(DienTichDaGiac(f)) * t.M * t.M, 1).ToString(CultureInfo.InvariantCulture)))
                                + TaiMat(moi) + " (khúc hẹp trước thang, thang máy có cửa vào từ hai phòng, hoặc nối hai khúc hành lang: vùng rải).");
                            a.VungBo.RemoveAll(x => (x.Value == "ô hẹp, buồng đệm" || x.Value == "khu WC") && moi.Any(f => TrongDaGiac(f, DiemTrongMat(x.Key))));
                        }
                        if (!vun) cs.AddRange(SoatPhongHo(k.Nen, vA.Concat(ngoai).ToList(), p => thuoc(p) && (hc == null || (t.Khung ?? new List<double[]> { hc }).Any(h => p.X >= h[0] && p.X <= h[2] && p.Y >= h[1] && p.Y <= h[3]))));
                    }
                    double[] phuA, phuB;
                    int[] chuaA, chuaB;
                    SoHaiCach(vA, vB, out phuA, out chuaA, out phuB, out chuaB);
                    // sân, hành lang bên cách thua đã bỏ không còn là vùng của nó: vẫn đếm vào "gộp N vùng" để vùng thắng trùm sân lẫn hành lang trong nhà không im lặng; chỉ cho lời báo
                    if (!vun) for (int i = 0; i < chuaA.Length; i++) chuaA[i] += b.HLBo.Concat(b.SanBo).Count(f => PhanTrong(f, vA[i]) >= 0.6);
                    cs.AddRange(CanSoat(vA, vB, tenA, tenB, phuB, chuaA, chuaB, ngoai.Concat(daBao).Concat(a.ThangKhoet), t.M));
                    // Khoảng lõm ngoài trời giữa hai phòng, sân, giếng: cách cũ không có vùng, trong vùng không tên phòng, trên biên không cửa (27/12)
                    // Lấy cách cũ thì cũng vậy (trường học: bồn cây 184 m² trước nhà); khối cứng có khi không dựng được phòng nên phải không có cả ký hiệu cửa nào chạm vùng.
                    if (!vun) cs.AddRange(DeTrong(vA, phuA, t.M).Where(f => !a.ChuTen.Any(p => TrongDaGiac(f, p)) && !a.TenXet.Any(x => x.Value(f)) && !k.Nen.Cau.Any(q => CauCoCua(k.Nen, q) && TuaKinh(f, q, t.M))
                            && (khi || !k.Nen.HopCua.Any(h => CuaCham(f, new[] { new Point2d(h[0], h[1]), new Point2d(h[2], h[3]) }, 0.3 / t.M))))
                        .Select(f => ChoSoat(f, t.M) + " không tên, không cửa, " + tenB + " không có vùng: ngoài nhà thì xoá"));
                    // ô không tên thông với sân đã bỏ qua chỗ không tường, không cửa: thường là một phần của sân, nhưng cũng có khi là hiên có mái (27/12)
                    if (!vun) cs.AddRange(vA.Where(f => !a.ChuTen.Any(p => TrongDaGiac(f, p)) && !a.TenXet.Any(x => x.Value(f)) && k.Nen.Cau.Any(q => TuaKinh(f, q, t.M) && !CauCoCua(k.Nen, q)
                        && a.VungBo.Concat(b.VungBo).Any(z => z.Value.Contains("sân") && TuaKinh(z.Key, q, t.M)))).Select(f => ChoSoat(f, t.M) + " thông với sân, không tường, không cửa: là sân thì xoá vùng"));
                    // Hành lang bên chỉ cách thua nhận ra và bỏ: cách thắng không có vùng, không in dòng bỏ (cách cũ không dựng được hành lang vòng kín quanh giếng trời) thì phải báo, không để mất lặng.
                    // Cách thua xé vụn thì không: dải của nó là mảnh nét (trường Nguyễn Huệ T2: cách cũ 609 vùng, thêm 47 dòng soát sai).
                    List<List<Point2d>> daXet = vA.Concat(ngoai).Concat(daBao).Concat(a.HLBo).Concat(a.SanBo).ToList();
                    if (!vun || vB.Count == 0) cs.AddRange(b.HLBo.Where(f => thuoc(DiemTrongMat(f)) && daXet.Sum(x => DtChung(f, x)) < 0.5 * Math.Abs(DienTichDaGiac(f)))
                        .Select(f => ChoSoat(f, t.M) + " " + tenB + " coi là hành lang bên nên bỏ, " + tenA + " không có vùng"));
                    // Khu thang, sảnh thang máy cách thua bỏ mà cách thắng rải: có khi đúng (sảnh mở thẳng ra hành lang, thang hở), có khi không, phải có dấu để người xem
                    if (!vun || vB.Count == 0) cs.AddRange(b.VungBo.Where(x => x.Value == "thang máy, buồng thang").Select(x => x.Key)
                        .Where(f => thuoc(DiemTrongMat(f)) && vA.Concat(ngoai).Sum(x => DtChung(f, x)) >= 0.6 * Math.Abs(DienTichDaGiac(f)))
                        .Select(f => ChoSoat(f, t.M) + " " + tenB + " coi là thang máy, buồng thang nên bỏ, " + tenA + " có vùng phủ lên"));
                    // Cả hai cách đều có vùng thì dòng trên không xét (29/12, trường học: mái đón, bồn cây 35–81 m² ngoài nhà, khép kín bốn phía). Không ô mở nào ngoài cửa sổ. Quá nửa số vùng phải có lối vào: bản vẽ không vẽ cửa, hay máy không đọc được cửa, thì thiếu lối vào không nói lên gì.
                    Func<List<Point2d>, bool> coLoi = f => k.Nen.Cau.Any(q => TuaKinh(f, q, t.M) && !LaCuaSo(k.Nen, q)) || k.Nen.HopCua.Any(h => CuaCham(f, new[] { new Point2d(h[0], h[1]), new Point2d(h[2], h[3]) }, 0.3 / t.M));
                    if (!vun && 2 * vA.Count(coLoi) > vA.Count) cs.AddRange(vA.Except(DeTrong(vA, phuA, t.M)).Where(f => !a.ChuTen.Any(p => TrongDaGiac(f, p)) && !a.TenXet.Any(x => x.Value(f)) && !coLoi(f)).Select(f => ChoSoat(f, t.M) + " không tên, không cửa, không ô mở: ngoài nhà thì xoá vùng"));
                    return vA;
                };
                if (!rieng) tT = gop(kh, tC, tK, ca.Item3, p => true);
                else
                {
                    // tầng lấy cách kia: vùng thò ra ngoài khung cũng của cách đó
                    ngoai = ngoai.Where(f => !layKia(tangCua(DiemTrongMat(f)))).Concat((kh ? vC.Except(tC) : vK.Except(tK)).Where(f => layKia(tangCua(DiemTrongMat(f))))).ToList();
                    List<List<Point2d>> kia = (kh ? tC : tK).Where(f => layKia(tangCua(DiemTrongMat(f)))).ToList(), de = ngoai.Where(f => kia.Any(g => PhanTrong(f, g) >= 0.1 || PhanTrong(g, f) >= 0.1)).ToList();
                    ngoai = ngoai.Except(de).ToList();
                    chan.AddRange(de.Select(f => ChoSoat(f, t.M) + " thò ra ngoài khung quét, đè lên vùng của tầng lấy theo cách kia: đã bỏ"));
                    tT = Enumerable.Range(-1, tang.Count + 1).SelectMany(i => gop(layKia(i) ? !kh : kh, cuaTang(tC, i), cuaTang(tK, i), i >= 0 && chon[i] != null && chon[i].Item3, p => tangCua(p) == i)).ToList();
                    // phòng đã bỏ, dòng soát của vùng bỏ, khoang dầm: tầng nào lấy của cách tầng đó
                    Func<List<Point2d>, bool> oKia = f => layKia(tangCua(DiemTrongMat(f)));
                    thang.VungBo = thang.VungBo.Where(x => !oKia(x.Key)).Concat(thua.VungBo.Where(x => oKia(x.Key))).ToList();
                    thang.SoatBo.RemoveAll(x => layKia(tangCua(TaiDong(x))));
                    thang.SoatBo.AddRange(thua.SoatBo.Where(x => layKia(tangCua(TaiDong(x)))));
                    foreach (KeyValuePair<List<Point2d>, List<Point2d>> x in thua.KhoangChia.Where(x => oKia(x.Value))) thang.KhoangChia[x.Key] = x.Value;
                    thang.CachTang = Enumerable.Range(0, tang.Count).Where(i => chon[i] != null).Select(i => tang[i].Key + ": " + (chon[i].Item1 ? "khối cứng" : "cách cũ") + " (cách cũ " + so(cuaTang(tC, i), demTang(uC, i))
                        + "; khối cứng " + so(cuaTang(tK, i), demTang(uK, i)) + "; vì " + chon[i].Item2 + ")").ToList();
                }
                if (ghi.Count > 0) thang.CumGhep = ghi;
                if (rieng || coHop || ghi.Count > 0 || (kh ? vK.Count < coK : vC.Count < coC)) thang.VungGhep = tT.Concat(ngoai).ToList();
                thang.SoCanSoat = chan.Count + cs.Count;
                cs.InsertRange(0, chan);
                thang.CanSoat = cs; // RaiLoi in sau khi so với chữ S
                t.Ed.WriteMessage("\n[TKPCCC] cach_vung=" + (kh ? "khoi" : "cu") + " (tự chọn, số vùng / tên phòng không vùng / tổng m²: " + thang.CachVi + ").");
                if (rieng) t.Ed.WriteMessage("\n[TKPCCC] cach_tang=" + string.Join("; ", thang.CachTang));
                if (thang.CumGhep != null) t.Ed.WriteMessage("\n[TKPCCC] ghep_cum=" + thang.CumGhep.Count + ": " + string.Join("; ", thang.CumGhep));
                return kh;
            };
            Action<List<string>> inKia = l =>
            {
                if (!tron || l == null) return;
                t.Ed.WriteMessage("\n[TKPCCC] nhat_ky_cach_kia: các dòng dưới là của cách không phải cách chính, chỉ dùng cho tầng lấy theo cách đó (cach_tang).");
                inRa(l);
            };
            List<List<Point2d>> khong = new List<List<Point2d>>();
            // Hạn riêng của khối cứng đặt tạm vào hanChot (KiemEsc ném khi quá): hanGoi = hạn của cả gói / lệnh, trả lại sau; hanMinh = hạn riêng đang đặt (0 = không);
            // con = phần còn lại, giữ qua các lần hỏi điểm. Hạn gói tới sớm hơn thì để nguyên hạn gói.
            int hanGoi = hanChot, hanMinh = 0, con = HAN_KHOI_S * 1000;
            Action datHan = () => { int h = (Environment.TickCount + con) | 1; if (hanGoi == 0 || h - hanGoi < 0) hanChot = hanMinh = h; };
            Action traHan = () => { if (hanMinh == 0) return; con = hanMinh - Environment.TickCount; hanMinh = 0; hanChot = hanGoi; };
            k.KhoiCung = true;
            k.Ed = new GhiDong(x => { if (ghiK != null) ghiK.Add(x); else t.Ed.WriteMessage(x); });
            k.HoiDiem = (bool dau, out Point2d diem) =>
            {
                traHan(); // giờ người dùng nghĩ không tính
                int r = t.HoiDiem(dau, out diem);
                hanGoi = hanChot; // PCCC_RAI gõ tay gia hạn sau mỗi câu trả lời
                daHoi = true;
                if (r == TAT_CA) // có thể sau vài điểm bấm trượt: ghiK đã in và bỏ
                {
                    datHan();
                    ghiK = ghiK ?? new List<string>();
                }
                if ((r == DIEM || r == XONG) && ghiK != null) // XONG ngay lần hỏi đầu: chỉ có ở Them
                {
                    t.Ed.WriteMessage("\n[TKPCCC] cach_vung=khoi (tự chọn, bấm điểm: khối cứng trước, điểm khối cứng không ra vùng thì lấy cách cũ).");
                    inRa(ghiK);
                    ghiK = null;
                }
                return r;
            };
            c.KhoiCung = false;
            c.Ed = new GhiDong(x => { if (ghiC != null) ghiC.Add(x); else t.Ed.WriteMessage(x); });
            k.Chot = (vK, uK) =>
            {
                traHan();
                bool kh = true, coC = false;
                // hanSom: hạn sớm của cách cũ. Lượt có tầng trên tự tìm (SoTren) giữ hạn riêng của nó: quá giờ thì RaiCoTangTren làm lại không tầng trên.
                int hanCu = hanChot, hanSom = hanCu == 0 || !double.IsNaN(t.SoTren) ? hanCu : (hanCu - CHUA_VE_S * 1000) | 1;
                c.HoiDiem = tatCa;
                c.XetMai = k.XetMai;
                c.Chot = (vC, uC) =>
                {
                    coC = true;
                    if (hanChot == hanSom) hanChot = hanCu;
                    kh = khoiThang(vC, uC, vK, uK);
                    if (kh) return false;
                    cuThang = true;
                    inRa(ghiC);
                    inKia(ghiK);
                    ghiC = null;
                    return true;
                };
                hanChot = hanSom;
                try { RaiLoi(c); }
                catch (System.Exception ex)
                {
                    // hanChot khác hanSom: cách cũ đã tới bước chọn, hoặc người dùng vừa trả lời dấu nhắc nên hạn tính lại
                    if (vK.Count == 0 || hanSom == hanCu || hanChot != hanSom || Environment.TickCount - hanSom <= 0 || !ex.Message.StartsWith("gói spec chạy quá", StringComparison.Ordinal)) throw;
                    k.ChuaSo = true;
                    k.CachVi = "cách cũ chạy quá giờ nên đã dừng, chưa so được hai cách";
                    t.Ed.WriteMessage("\n[TKPCCC] cach_vung=khoi (tự chọn: " + k.CachVi + ").");
                    inRa(ghiK);
                    ghiK = null;
                    return true;
                }
                finally { if (hanChot == hanSom) hanChot = hanCu; }
                if (!coC) kh = khoiThang(khong, new List<string>(), vK, uK); // cách cũ không dựng được phòng kín nào
                if (kh) { inRa(ghiK); inKia(ghiC); ghiK = null; }
                return kh;
            };
            datHan();
            try { RaiLoi(k); }
            catch (System.Exception ex)
            {
                if (hanMinh == 0 || hanChot != hanMinh || Environment.TickCount - hanMinh <= 0 || !ex.Message.StartsWith("gói spec chạy quá", StringComparison.Ordinal))
                {
                    if (ghiK != null && !cuThang) inRa(ghiK); // Esc, hết hạn gói, lỗi mã: nhật ký đã gom vẫn phải thấy
                    throw;
                }
                // khung 6 hoc_bao_chay (23/12): khối cứng 46 s + cách cũ 18 s, sát hạn 75 s của gói spec
                traHan();
                ghiC = null;
                c.ChuaSo = true;
                c.CachVi = "khối cứng chạy quá " + HAN_KHOI_S + " giây nên đã dừng, chưa so được hai cách";
                t.Ed.WriteMessage("\n[TKPCCC] cach_vung=cu (tự chọn: " + c.CachVi + ").");
                if (daHoi) c.HoiDiem = tatCa;
                RaiLoi(c);
                return c;
            }
            finally { traHan(); }
            if (cuThang) return c;
            if (daHoi) return k;
            // khối cứng không dựng được mặt nào nên chưa hỏi gì (tường vẽ tay, không hatch): cách cũ hỏi và chạy trọn
            ghiC = null;
            t.Ed.WriteMessage("\n[TKPCCC] khối cứng không dựng được phòng kín nào từ các đối tượng đã chọn: dùng cách cũ.");
            c.CachVi = "khối cứng không dựng được phòng kín nào";
            c.Chot = (vC, uC) => { if (vC.Count > 0) khoiThang(vC, uC, khong, new List<string>()); return true; };
            RaiLoi(c);
            return c;
        }

        /// Luật chọn (đo 23/12 trên 23 khung thật); c = cách cũ, k = khối cứng. Chỉ tính vùng nằm trọn trong khung quét: T số vùng, S tổng m² đã trừ phần nuốt ban công, buồng thang mà cách kia bỏ (26/12), trong số phòng để trống
        /// (DeTrong, trừ ban công); U số tên phòng không nằm trong vùng nào; khac = hai cách có chỗ khác nhau. Gặp điều nào quyết được thì dừng:
        /// a) một cách không ra vùng nào: cách kia; b) số vùng gấp hơn 3 lần VÀ m² trung bình một vùng nhỏ hơn 1/3 = xé vụn: cách kia; c) U ít hơn; d) S lớn hơn trên 10 %, cộng wc (m² WC cách đó nhận ra rồi bỏ, 27/12) vẫn vậy;
        /// e1) cùng số vùng, cùng số ranh, không cách nào để trống hẳn phòng: khối cứng (biên sát tường hơn, kể cả khi hai cách chia / gộp khác nhau: Hoàng Anh 2 T2); mảng bỏ trống không xét;
        /// e2) còn lại: T + 2 x (trong + mang + ranh) ít hơn; bằng điểm thì ít vùng hơn, vẫn bằng thì cách cũ (24/12: trước đó cùng số vùng mà có phòng để trống là giữ cách cũ, và không đếm mảng: nhà phố T1, karaoke T2 chọn sai).
        /// ranh = số ranh sảnh – hành lang bị gộp mất (RanhSanhMat). mang = số mảng của phòng khác bị bỏ trống một phần (MangBoTrong, trừ ban công), chỉ tính khi tới e2 vì phải cắt Region từng vùng.
        /// gopKinh = số ranh giữa các phòng có tên riêng mà khối cứng gộp mất sau mặt kính (26/12): đếm vào ranhK ở e2, và trừ khỏi số vùng của cách cũ khi xét xé vụn (b): năm phòng sau vách kính không phải mảnh vụn, 35 ô kẻ bằng một nét thì vẫn là.
        static bool ChonKhoi(int tC, int uC, double sC, double wcC, int trongC, int ranhC, Func<int> mangC, int tK, int uK, double sK, double wcK, int trongK, int ranhK, int gopKinh, Func<int> mangK, bool khac, out string vi, out bool vunHoacRong)
        {
            vunHoacRong = true; // điều a, b
            if (tC == 0 || tK == 0) { vi = tC == tK ? "cả hai cách không ra vùng nào" : (tK == 0 ? "khối cứng" : "cách cũ") + " không ra vùng nào"; return tK > 0 || tC == 0; }
            Func<double, string> so = x => Math.Round(x, 1).ToString(CultureInfo.InvariantCulture);
            double tbC = sC / tC, tbK = sK / tK;
            if (tC - gopKinh > 3 * tK && 3 * tbC < tbK || tK > 3 * tC && 3 * tbK < tbC)
            {
                vi = (tC > tK ? "cách cũ" : "khối cứng") + " xé vụn (số vùng gấp hơn 3 lần, trung bình một vùng nhỏ hơn 1/3: cách cũ " + so(tbC) + " m², khối cứng " + so(tbK) + " m²)";
                return tC > tK;
            }
            vunHoacRong = false;
            ranhK += gopKinh;
            if (uC != uK) { vi = "ít tên phòng nằm ngoài vùng hơn"; return uK < uC; }
            // WC nhận ra rồi bỏ chỉ gỡ trận thua vì ít m², không tự tạo trận thắng (soát 27/12: WC 20 m² chỉ khối cứng dựng được làm mất phòng 7 m² chỉ cách cũ có)
            int hon = LechM2(sC, sK), lech = LechM2(sC + wcC, sK + wcK) == hon ? hon : 0;
            if (lech != 0) { vi = "tổng m² lớn hơn trên 10 %"; return lech > 0; }
            string wc = hon == 0 ? "" : " (so tổng m² đã cộng WC, cụm thang nhận đúng rồi bỏ: cách cũ " + so(wcC) + ", khối cứng " + so(wcK) + ")";
            if (hon >= 0 && tC == tK && ranhC == ranhK && trongC + trongK == 0) // hon < 0: khối cứng thiếu m² (WC bù vào mới hoà), có thể thiếu một mảng phòng: để bước điểm so
            {
                vi = "số vùng bằng nhau (" + tC + "), " + (khac ? "không cách nào để trống phòng: khối cứng" : "không khác chỗ nào: khối cứng") + wc;
                return true;
            }
            int mC = mangC(), mK = mangK(), dC = tC + 2 * (trongC + mC + ranhC), dK = tK + 2 * (trongK + mK + ranhK);
            bool coMang = mC + mK > 0, coRanh = ranhC + ranhK > 0;
            Func<int, int, int, int, int, string> diem = (t, trong, mang, ranh, d) => t + " + 2 x " + trong + (coMang ? " + 2 x " + mang : "") + (coRanh ? " + 2 x " + ranh : "") + " = " + d;
            vi = (dC != dK ? "ít điểm hơn" : tC == tK ? "bằng điểm, giữ cách cũ" : "ít vùng hơn, bằng điểm") + " (số vùng + 2 x số phòng để trống" + (coMang ? " + 2 x số mảng bỏ trống của phòng khác" : "")
                + (coRanh ? " + 2 x số ranh " + (gopKinh > 0 ? "phòng có tên riêng, " : "") + "sảnh – hành lang bị gộp mất" : "") + ": cách cũ " + diem(tC, trongC, mC, ranhC, dC) + ", khối cứng " + diem(tK, trongK, mK, ranhK, dK) + ")" + wc;
            return dC == dK ? tK < tC : dK < dC;
        }

        /// Cách nào có tổng m² lớn hơn trên 10 %: 1 khối cứng, -1 cách cũ, 0 không cách nào.
        static int LechM2(double c, double k) { return Math.Max(c, k) > 1.1 * Math.Min(c, k) ? (k > c ? 1 : -1) : 0; }

        /// Cắt vùng o (ngược chiều kim đồng hồ) theo hộp bao các mặt ms: đầu dấu X hay vẽ lố vào tường 0,1 m. Mất quá 1/10 diện tích thì giữ o.
        static List<Point2d> CatTheoMat(List<Point2d> o, List<List<Point2d>> ms, double m)
        {
            if (ms.Count == 0) return o;
            List<Point2d> ds = ms.SelectMany(f => f).ToList();
            Point2d g0 = new Point2d(ds.Min(p => p.X), ds.Min(p => p.Y)), g2 = new Point2d(ds.Max(p => p.X), ds.Max(p => p.Y)), g1 = new Point2d(g2.X, g0.Y), g3 = new Point2d(g0.X, g2.Y);
            List<Point2d> cat = CatNua(CatNua(CatNua(CatNua(o, g0, g1), g1, g2), g2, g3), g3, g0);
            return cat.Count >= 3 && Math.Abs(DienTichDaGiac(cat)) >= 0.9 * Math.Abs(DienTichDaGiac(o)) ? BoThangHang(cat, 0.002 / m) : o;
        }

        /// Các mặt bằng trong một lượt quét: tên để in, hộp; rỗng = chỉ một tầng. Nhiều khung: mỗi khung một tầng. Một khung (hay chọn đối tượng): cụm vùng mang tên tầng khác nhau (TangCum), hộp trùm các cụm cùng số tầng.
        /// shortcut: nhiều khung mà một khung lại chứa hai tầng thì hai tầng đó vẫn chung một cách, gặp thật thì tách tiếp khung đó theo cụm.
        static List<KeyValuePair<string, double[]>> HopTang(TuyChonRai t, List<List<Point2d>> vung, List<KeyValuePair<Point2d, double>> ten)
        {
            Func<double, string> so = x => "tầng " + x.ToString(CultureInfo.InvariantCulture);
            if (t.Khung != null && t.Khung.Count >= 2) return t.Khung.Select((h, i) =>
            {
                double[] n = ten.Where(x => CachKhung(h, x.Key) == 0).Select(x => x.Value).Distinct().ToArray();
                return new KeyValuePair<string, double[]>(n.Length == 1 ? so(n[0]) : "khung " + (i + 1), h);
            }).ToList();
            int[] cum = CumPhong(vung, 2 / t.M);
            double[] tang = TangCum(vung, cum, ten.Where(x => t.HopTren == null || CachKhung(t.HopTren, x.Key) > 0).ToList(), t.M); // khung tầng trên chỉ đọc, không có vùng
            List<KeyValuePair<string, double[]>> kq = Enumerable.Range(0, vung.Count).Where(i => !double.IsNaN(tang[cum[i]])).GroupBy(i => tang[cum[i]]).OrderBy(g => g.Key)
                .Select(g => new KeyValuePair<string, double[]>(so(g.Key), new[] { g.Min(i => vung[i].Min(p => p.X)), g.Min(i => vung[i].Min(p => p.Y)), g.Max(i => vung[i].Max(p => p.X)), g.Max(i => vung[i].Max(p => p.Y)) })).ToList();
            return kq.Count >= 2 ? kq : new List<KeyValuePair<string, double[]>>();
        }

        /// So từng vùng của hai cách: phuA[i] = phần diện tích vùng i của a nằm trong các vùng của b; chuaA[i] = số vùng của b nằm (≥ 60 % diện tích) trong vùng i của a; phuB, chuaB ngược lại.
        static void SoHaiCach(List<List<Point2d>> a, List<List<Point2d>> b, out double[] phuA, out int[] chuaA, out double[] phuB, out int[] chuaB)
        {
            Func<List<Point2d>, double[]> hop = f => new[] { f.Min(p => p.X), f.Min(p => p.Y), f.Max(p => p.X), f.Max(p => p.Y) };
            double[][] hA = a.Select(hop).ToArray(), hB = b.Select(hop).ToArray();
            phuA = new double[a.Count]; phuB = new double[b.Count];
            chuaA = new int[a.Count]; chuaB = new int[b.Count];
            for (int i = 0; i < a.Count; i++)
            {
                KiemEsc();
                for (int j = 0; j < b.Count; j++)
                {
                    if (hA[i][0] >= hB[j][2] || hB[j][0] >= hA[i][2] || hA[i][1] >= hB[j][3] || hB[j][1] >= hA[i][3]) continue;
                    double bTrongA = PhanTrong(b[j], a[i]), aTrongB = PhanTrong(a[i], b[j]);
                    phuB[j] += bTrongA;
                    phuA[i] += aTrongB;
                    if (bTrongA >= 0.6) chuaA[i]++;
                    if (aTrongB >= 0.6) chuaB[j]++;
                }
            }
        }

        /// Hai điểm dò hai bên dải kính q: 50 mm ngoài mặt kính, giữa dải.
        static Point2d[] HaiBenKinh(List<Point2d> q, double m)
        {
            Point2d g = q[0] + (q[2] - q[0]) * 0.5;
            Vector2d ra = (q[1] - q[0]) * 0.5;
            ra += ra.GetNormal() * (0.05 / m);
            return new[] { g + ra, g - ra };
        }

        /// Vùng f nằm sát một bên dải kính q.
        static bool TuaKinh(List<Point2d> f, List<Point2d> q, double m) { return HaiBenKinh(q, m).Any(p => TrongDaGiac(f, p)); }

        /// Phòng bo (của cách x) bỏ là đúng luật, nên phần cách kia (kia: các vùng của nó) phủ lên không được tính là phủ thêm (boDung). Sảnh thang máy mở thẳng ra hành lang thì không:
        /// cách kia nối nó với hành lang là đúng luật. n: nền khối cứng.
        static bool LaChoBoDung(KeyValuePair<List<Point2d>, string> bo, TuyChonRai x, NenKhoi n, List<List<Point2d>> kia, double m)
        {
            List<Point2d> f = bo.Key;
            if (bo.Value == "ban công, lô gia" || bo.Value == "buồng thang" || bo.Value == "sân") return true;
            if (bo.Value != "thang máy, buồng thang") return false;
            if (x.Gieng.Contains(f)) return true;
            if (n == null) return false;
            if (LaBuongThang(f, n.Bac, m, false)) return true;
            // bậc vẽ ô kín, thang xoay, không vẽ bậc: chỉ còn chữ THANG BỘ để tin. Có nét bậc rời mà chưa đủ nửa buồng là thang hở, chỉ trừ phần bậc (05/12), cách kia đã khoét
            if (x.BuongChu.Contains(f) && !n.Bac.Any(s => TrongDaGiac(f, s[0] + (s[1] - s[0]) * 0.5))) return true;
            // vách kính, cửa lùa ngăn mặt này với phần còn lại của một vùng cách kia: cách kia không thấy kính nên gộp qua. Đòi đủ hai bên để mặt kính ngoài nhà, cửa sổ không tính.
            // Xét mọi cầu, không chỉ n.Kinh: miệng đã có cầu thì RanhKinh không thêm dải kính
            Func<List<Point2d>, bool> ngan = q => { Point2d[] p = HaiBenKinh(q, m); return TrongDaGiac(f, p[0]) != TrongDaGiac(f, p[1]) && kia.Any(g => p.All(y => TrongDaGiac(g, y))); };
            return n.Cau.Any(q => ngan(q) && LaCuaSo(n, q));
        }

        /// Giữa hai vùng a, b của cách cũ có vách mỏng vẽ ra mà khối cứng chưa nhận: phần ranh chung nằm TRONG vùng khối cứng f (chỗ khối cứng để trống) quá nửa chiều dài có hai nét song song cách nhau 2–80 mm
        /// (vách kính khung 50, kính hai nét 12 mm; từ 80 mm thì khối cứng đã nhận là tường). Một nét (gạch, bậc, mép dầm), hai mép dầm cách xa: không phải vách.
        /// Vách lửng: có một khúc liền không vách từ 1,2 m trở lên thì cả ranh không tính, hai lỗ rời nhau không cộng dồn. Khúc trong ô cửa có cánh (HopCua, đường cửa đóng không vuông góc với ranh như CoCuaO) là có vách.
        static bool NganMong(List<Point2d> a, List<Point2d> b, List<Point2d> f, NenKhoi n)
        {
            double m = n.M, nh = 0.45 / m, x0 = b.Min(p => p.X) - nh, y0 = b.Min(p => p.Y) - nh, x1 = b.Max(p => p.X) + nh, y1 = b.Max(p => p.Y) + nh;
            if (a.Max(p => p.X) < x0 || a.Min(p => p.X) > x1 || a.Max(p => p.Y) < y0 || a.Min(p => p.Y) > y1) return false;
            List<Point2d[]> net = DoanQuanh(a, DoanQuanh(b, n.Net, nh), nh);
            int[] cua = Enumerable.Range(0, n.HopCua.Count).Where(j => n.HopCua[j][0] <= x1 && n.HopCua[j][2] >= x0 && n.HopCua[j][1] <= y1 && n.HopCua[j][3] >= y0).ToArray();
            double chung = 0, vach = 0, sai = 0.1 / m;
            List<double> ho = new List<double>(); // theo viền a: độ dài mẫu không vách, 0 = đứt khúc
            MauVien(a, 0.1, m, (q, ra, l) =>
            {
                ho.Add(0);
                if (q.X < x0 || q.X > x1 || q.Y < y0 || q.Y > y1) return;
                double sau = Enumerable.Range(1, 9).Select(i => 0.05 * i / m).FirstOrDefault(d => TrongDaGiac(b, q + ra * d)); // tới mặt b, ≤ 0,45 m như LopNet
                if (sau == 0 || !TrongDaGiac(f, q + ra * (sau / 2))) return;
                chung += l;
                Point2d x = q - ra * (0.05 / m), y = q + ra * (sau + 0.05 / m);
                List<double> d0 = net.Where(s => CatNhau(x, y, s) && Math.Abs((s[1] - s[0]).DotProduct(ra)) <= 0.035 * s[0].GetDistanceTo(s[1])).Select(s => (s[0] - q).DotProduct(ra) * m).OrderBy(d => d).ToList();
                if (d0.Where((d, i) => i > 0 && d - d0[i - 1] > 0.002 && d - d0[i - 1] < KC_DAY_MIN_M - 0.001).Any()
                    || cua.Any(j => { Vector2d hc; double[] h = n.HopCua[j]; Point2d g = q + ra * (sau / 2); return g.X >= h[0] - sai && g.X <= h[2] + sai && g.Y >= h[1] - sai && g.Y <= h[3] + sai && (!n.HuongCua.TryGetValue(j, out hc) || Math.Abs(hc.DotProduct(ra)) <= 0.34); })) vach += l;
                else ho[ho.Count - 1] = l;
            });
            double lien = 0, dai = 0;
            foreach (double l in ho.Concat(ho)) { lien = l > 0 ? lien + l : 0; dai = Math.Max(dai, lien); } // hai vòng: khúc hở có thể vắt qua đỉnh đầu của viền
            return chung > 0 && vach > 0.5 * chung && dai * m < 1.15; // 1,2 m trừ nửa bước mẫu
        }

        /// Số ranh sảnh – hành lang cách a làm mất: vùng của a chứa (≥ 60 % diện tích) một vùng của b mang chữ SẢNH và vùng khác của b mang chữ HÀNH LANG thì mất (số vùng mang chữ − 1) ranh.
        /// Luật người dùng: hành lang mở ra sảnh là hai vùng, hành lang dừng ở miệng.
        static int RanhSanhMat(List<List<Point2d>> a, List<List<Point2d>> b, List<Point2d> sanh, List<Point2d> hanhLang)
        {
            Func<List<Point2d>, List<Point2d>, bool> mang = (f, chu) => chu.Any(p => TrongDaGiac(f, p));
            List<List<Point2d>> s = b.Where(f => mang(f, sanh)).ToList(), h = b.Where(f => mang(f, hanhLang)).ToList(), coChu = s.Union(h).ToList();
            if (s.Count == 0 || h.Count == 0 || coChu.Count < 2) return 0;
            return a.Sum(f =>
            {
                List<List<Point2d>> gop = coChu.Where(g => PhanTrong(g, f) >= 0.6).ToList();
                return gop.Count >= 2 && gop.Any(s.Contains) && gop.Any(h.Contains) ? gop.Count - 1 : 0;
            });
        }

        /// Chữ ghi diện tích phòng "S = 20,18 m²": tâm ô chữ, số m² đúng như ghi; hien = bỏ chữ trên layer tắt / đóng băng. Nguồn: tên phòng plugin đã đọc (cả trong block) và chữ rời ngoài model.
        /// Đọc cả số m² ghi kèm tên phòng không có "S =" (26/12, trường học: "P. Hội đồng" / "139m2 - 93 Người"): số nằm cùng dòng tên, hoặc mở đầu dòng ngay dưới tên (cùng chữ hay chữ rời kê sát dưới).
        /// Số m² đứng một mình, trong bảng thống kê, "m²/người" thì không đọc.
        /// coTen: nhận chỗ của các số m² ghi kèm tên phòng kiểu này; null = chỉ đọc "S = ..": số kèm tên có khi là của cả căn, chỉ dùng để chọn cách (GhepCum), không để so vùng và gỡ dấu soát (SoChuS).
        /// shortcut: chữ "S = .." đứng riêng (không kèm tên phòng) nằm trong block thì chưa đọc, gặp bản vẽ như vậy thì gom ở NhanVung (GomKhu).
        static List<KeyValuePair<Point2d, string>> ChuDienTich(Database db, ObjectId[] ids, NhanThem them, bool hien, HashSet<Point2d> coTen = null)
        {
            const string MAU = @"\bS\s*[=:]\s*(\d+(?:[.,]\d+)?)\s*M\s*\^?(?:2|²)";
            const string SO = @"(\d+(?:[.,]\d+)?)\s*M\s*\^?(?:2|²)(?!\s*/)";
            List<KeyValuePair<List<Point2d>, string>> chu = them.TenHop.ToList(), ten = them.TenHop.ToList(), duoi = new List<KeyValuePair<List<Point2d>, string>>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in ids)
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    string s = e is DBText ? ((DBText)e).TextString.Replace("%%178", "²") : e is MText ? ((MText)e).Text : "";
                    bool coS = RX.Regex.IsMatch(s, MAU, RX.RegexOptions.IgnoreCase), laTen = RX.Regex.IsMatch(s, @"^\s*P\s*\.\s*\p{L}", RX.RegexOptions.IgnoreCase); // "P. Sinh hoạt đoàn" dài hơn 12 chữ không vào TenHop
                    if (!coS && !laTen && !RX.Regex.IsMatch(s, @"^\s*" + SO, RX.RegexOptions.IgnoreCase)) continue;
                    LayerTableRecord l = (LayerTableRecord)tr.GetObject(e.LayerId, OpenMode.ForRead);
                    if (!hien || !l.IsOff && !l.IsFrozen)
                    {
                        List<Point2d> h = HopChu(e);
                        // hộp của DBText luôn theo trục bản vẽ: đổi đỉnh đầu để h[0] -> h[1] là chiều đọc chữ (chữ đứng)
                        if (!coS && !laTen && e is DBText) { int i = ((int)Math.Round(((DBText)e).Rotation / (Math.PI / 2)) % 4 + 4) % 4; h = h.Skip(i).Concat(h.Take(i)).ToList(); }
                        (coS ? chu : laTen ? ten : duoi).Add(new KeyValuePair<List<Point2d>, string>(h, s));
                    }
                }
                tr.Commit();
            }
            // chữ d kê ngay dưới chữ t: cỡ chữ gần nhau, khe không quá một chiều cao chữ, chồng nhau theo chiều đọc của d
            Func<List<Point2d>, List<Point2d>, bool> sat = (t, d) =>
            {
                Vector2d u = d[1] - d[0], v = d[3] - d[0];
                double w = u.Length, h = v.Length;
                if (w <= 0 || h <= 0) return false;
                List<double> x = t.Select(p => (p - d[0]).DotProduct(u) / w).ToList(), y = t.Select(p => (p - d[3]).DotProduct(v) / h).ToList();
                return Math.Abs(y.Min()) <= h && y.Max() - y.Min() <= 2 * h && x.Min() < w && x.Max() > 0;
            };
            IEnumerable<KeyValuePair<Point2d, string>> kem = ten.Where(t => coTen != null && !RX.Regex.IsMatch(t.Value, MAU, RX.RegexOptions.IgnoreCase)).SelectMany(t =>
            {
                string[] dong = t.Value.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Where(x => x.Trim().Length > 0).ToArray();
                RX.Match k = RX.Regex.Match(dong.FirstOrDefault() ?? "", SO, RX.RegexOptions.IgnoreCase);
                if (!k.Success && dong.Length > 1) k = RX.Regex.Match(dong[1], @"^\s*" + SO, RX.RegexOptions.IgnoreCase);
                return k.Success ? new[] { k } : duoi.Where(d => sat(t.Key, d.Key)).Take(1).Select(d => RX.Regex.Match(d.Value, SO, RX.RegexOptions.IgnoreCase));
            }, (t, x) => new KeyValuePair<Point2d, string>(them.ChuO(t.Key), x.Groups[1].Value.Replace(',', '.')));
            if (coTen != null) coTen.UnionWith(kem.Select(x => x.Key));
            return chu.SelectMany(c => RX.Regex.Matches(c.Value, MAU, RX.RegexOptions.IgnoreCase).Cast<RX.Match>()
                    .Select(x => new KeyValuePair<Point2d, string>(them.ChuO(c.Key), x.Groups[1].Value.Replace(',', '.')))).Concat(kem).Distinct().ToList();
        }

        /// Các cách đọc số m² của chữ S (1,5–5000): "2.500" có thể là 2,5 hay 2500 (viết kiểu Việt Nam).
        static double[] DocS(string s)
        {
            double v = double.Parse(s, CultureInfo.InvariantCulture);
            return (RX.Regex.IsMatch(s, @"^[1-9]\d{0,2}\.\d{3}$") ? new[] { v, v * 1000 } : new[] { v }).Where(x => x >= 1.5 && (x <= 5000 || x != v)).ToArray();
        }

        /// So m² từng phòng đã chốt với chữ "S = .. m²" nằm trong nó, chỉ để báo soát, không đổi vùng. Trả danh sách soát mới: chỗ lệch chữ S, rồi nghi (chỗ hai cách khác nhau).
        /// Khớp = một chữ S khớp (nhãn ghi hai lần, S của một góc). Nhiều chữ S mà TỔNG khớp: gian mở (khách + bếp) hoặc hai phòng bị gộp, đếm riêng ở gop. boDung = chỗ không vùng là đúng luật.
        /// Chữ ngoài mọi vùng, cách vùng gần nhất quá 3 m và quá căn S (phòng to: chữ ở giữa) là chữ tầng khác, bảng thống kê: bo_qua. Các số đếm theo CHỮ, cộng lại bằng chu_s.
        /// Dòng nghi (gộp, chia, chỉ một cách có vùng) chỉ vào vùng có đúng một chữ S lệch ≤ 5 %: vùng đã đúng, gỡ (Hoàng Yến T1: VIP 06, VIP 15), đếm ở go_nghi. Dòng ô dấu X, dòng cụm chưa đổi (" vì ") giữ.
        /// shortcut: ngưỡng 15 % vì phòng khách sạn ghi S gồm cả WC (Hoàng Anh 2: 36,75 / vùng 32,0 lệch 13 %) là đúng, mất dải trước cửa (20,18 / 16,4) lệch 19 %; WC to hơn 15 % phòng vẫn bị báo, muốn hết thì cộng ô WC bên cạnh vào vùng rồi mới so.
        static List<string> SoChuS(List<List<Point2d>> phong, List<KeyValuePair<Point2d, double[]>> chuS, Func<Point2d, bool> boDung, double m, List<string> nghi, out string tong)
        {
            Func<double, string> so = x => Math.Round(x, 2).ToString(CultureInfo.InvariantCulture);
            Func<double, double, bool> hop = (v, t) => Math.Abs(v - t) <= Math.Max(0.15 * t, 1.5);
            int khop = 0, lech = 0, gop = 0;
            List<string> kq = new List<string>();
            List<Point2d> gopTai = new List<Point2d>();
            List<List<Point2d>> dung = new List<List<Point2d>>();
            foreach (IGrouping<List<Point2d>, KeyValuePair<Point2d, double[]>> g in chuS.Where(s => phong.Count(f => TrongDaGiac(f, s.Key)) == 1).GroupBy(s => phong.First(f => TrongDaGiac(f, s.Key))))
            {
                double v = Math.Abs(DienTichDaGiac(g.Key)) * m * m;
                double[] ds = g.Select(s => s.Value.OrderBy(x => Math.Abs(x - v)).First()).ToArray();
                double t = ds.Sum(), d = v - t;
                if (ds.Length > 1 && hop(v, t)) { gop += ds.Length; gopTai.Add(g.First().Key); continue; }
                if (ds.Any(x => hop(v, x)))
                {
                    khop += ds.Length;
                    if (ds.Length == 1 && Math.Abs(d) <= 0.05 * t) dung.Add(g.Key);
                    continue;
                }
                lech += ds.Length;
                kq.Add(so(v) + "@" + ToaDoGon(g.First().Key) + " chữ S = " + string.Join(" + ", ds.Select(so)) + " m², vùng " + (d < 0 ? "thiếu " : "thừa ") + so(Math.Abs(d)));
            }
            List<string> ngoai = chuS.Where(s => phong.Count > 0 && !phong.Any(f => TrongDaGiac(f, s.Key)) && phong.Min(f => CachVien(f, s.Key)) <= Math.Max(3, Math.Sqrt(s.Value[0])) / m && !boDung(s.Key))
                .Select(s => "S = " + string.Join(" hoặc ", s.Value.Select(so)) + " m² @" + ToaDoGon(s.Key) + " không có vùng").ToList();
            List<string> con = nghi.Where(l =>
            {
                RX.Match k = RX.Regex.Match(l, @"@(-?[\d.]+),(-?[\d.]+) ");
                if (!k.Success || l.Contains(" vì ") || l.Contains("ô dấu X")) return true;
                Point2d p = new Point2d(double.Parse(k.Groups[1].Value, CultureInfo.InvariantCulture), double.Parse(k.Groups[2].Value, CultureInfo.InvariantCulture));
                return !dung.Any(f => TrongDaGiac(f, p));
            }).ToList();
            tong = "chu_s=" + chuS.Count + " khop=" + khop + " lech=" + lech + " ngoai=" + ngoai.Count + " gop=" + gop + " bo_qua=" + (chuS.Count - khop - lech - ngoai.Count - gop) + " go_nghi=" + (nghi.Count - con.Count)
                + (gopTai.Count > 0 ? " gop_tai=" + string.Join(" ", gopTai.Select(p => "@" + ToaDoGon(p))) : "");
            return kq.Concat(ngoai).Concat(con).ToList();
        }

        /// Hai cách dùng chung ô dấu X lớn đã bỏ (23/12, TESTVUNGBCHAY lửng: khối cứng không nhận ra ô 17 m², còn vùng 12,5 trong ô nên thắng về tổng m²): vùng của một cách nằm ≥ 80 % trong ô
        /// cách kia (tenKia) đã bỏ mà cách này không xét (không trùng ô nào trong giu) thì loại; chồng ít hơn thì giữ, phần chồng từ 1/4 ô thì ghi vào soat.
        static List<List<Point2d>> BoOXChung(List<List<Point2d>> vung, List<List<Point2d>> giu, List<List<Point2d>> boKia, string tenKia, double m, List<string> soat, List<string> soatCu)
        {
            List<List<Point2d>> o = boKia.Where(x => !giu.Any(g => PhanTrong(x, g) >= 0.5 || PhanTrong(g, x) >= 0.5)).ToList();
            Func<double, string> so = s => Math.Round(s * m * m, 1).ToString(CultureInfo.InvariantCulture);
            return o.Count == 0 ? vung : vung.Where(f =>
            {
                double a = Math.Abs(DienTichDaGiac(f));
                List<double> chung = o.Select(x => DtChung(f, x)).ToList();
                string cho = so(a) + "@" + ToaDoGon(DiemTrongMat(f)), vi = " ô dấu X lớn không thang, chỉ " + tenKia + " nhận ra";
                if (chung.Any(s => s >= 0.8 * a)) { soat.Add(cho + vi + ": đã bỏ"); soatCu.RemoveAll(x => x == cho + SOAT_X_CUA); return false; } // dấu bảo người dùng tự xoá thì thôi
                int i = o.FindIndex(x => DtChung(f, x) >= 0.25 * Math.Abs(DienTichDaGiac(x)));
                if (i >= 0) soat.Add(cho + " có " + so(chung[i]) + " m² nằm trong" + vi + ": chưa trừ");
                return true;
            }).ToList();
        }

        const string SOAT_X_CUA = " có hai nét chéo và cửa: là lỗ thông tầng thì xoá vùng", SOAT_CANH_WC = " phòng cạnh WC: là khu rửa tay, sân, lô gia thì xoá vùng";

        /// Ghép theo cụm (23/12): cách thắng của cả khung vẫn có chỗ sai mà cách thua đúng. Cụm = các vùng của hai cách chồng nhau ≥ 10 % vùng nhỏ hơn, nối chuyền. Cụm lấy theo
        /// cách thua khi chữ "S = .. m²" trong phòng khớp cách thua nhiều hơn, hoặc khi vùng cách thua có tên phòng mà cách thắng để ngoài và không chữ S nào khớp cách thắng,
        /// hoặc khi vùng cách thắng chỉ là một phần của cùng căn phòng (PhanCungPhong, chỉ khi cuThang: khối cứng thắng thì chỗ nó bỏ, như khoảng thang, cách cũ hay phủ nhầm lên). n: nền khối cứng; khuBo(mảng, coNhan): mảng là khu không vùng.
        /// Không đổi (ghi vào chan): phần thêm là khu không vùng hay sau cửa (ThemKhongVung), có phòng đang chia khoang, vùng đưa vào gộp từ hai vùng cách thắng (trừ khi khopGop), tổng m² còn dưới 85 %, vùng đưa vào đè vùng giữ lại quá 0,1 m².
        /// Đổi xong mà vùng cũ còn mảng không vùng nào phủ (PhanMat) thì cũng ghi vào chan, mảng đó thêm vào daBao. ngoai = vùng cách thắng thò ra ngoài khung quét;
        /// ten = tên phòng cách thắng để ngoài. Trả danh sách mới của thang; ghi = từng cụm đã đổi.
        static List<List<Point2d>> GhepCum(List<List<Point2d>> thang, List<List<Point2d>> thua, List<List<Point2d>> ngoai, List<KeyValuePair<Point2d, double>> chuS, HashSet<Point2d> chuSTen,
            List<KeyValuePair<string, Func<List<Point2d>, bool>>> ten, Func<List<Point2d>, bool> coTenPhong, Func<List<Point2d>, bool> chia, NenKhoi n, bool cuThang, Func<List<Point2d>, bool, bool> khuBo, double m, List<string> ghi, List<string> chan, List<List<Point2d>> daBao, List<Point2d[]> canhTruot)
        {
            Func<List<Point2d>, double> dt = f => Math.Abs(DienTichDaGiac(f)) * m * m;
            Func<List<List<Point2d>>, string> cac = v => v.Count == 0 ? "0" : string.Join("+", v.Select(f => Math.Round(dt(f), 1).ToString(CultureInfo.InvariantCulture)));
            Dictionary<List<Point2d>, double[]> hop = thang.Concat(thua).Concat(ngoai).ToDictionary(f => f, f => new[] { f.Min(p => p.X), f.Min(p => p.Y), f.Max(p => p.X), f.Max(p => p.Y) });
            Func<List<Point2d>, List<Point2d>, bool> gan = (f, g) => hop[f][0] < hop[g][2] && hop[g][0] < hop[f][2] && hop[f][1] < hop[g][3] && hop[g][1] < hop[f][3];
            Func<List<List<Point2d>>, List<Point2d>, List<List<Point2d>>> rut = (con, f) =>
            {
                List<List<Point2d>> r = con.Where(g => gan(f, g) && (PhanTrong(f, g) >= 0.1 || PhanTrong(g, f) >= 0.1)).ToList();
                con.RemoveAll(r.Contains);
                return r;
            };
            List<List<Point2d>> conThang = thang.ToList(), conThua = thua.ToList();
            List<Tuple<List<List<Point2d>>, List<List<Point2d>>, string>> doi = new List<Tuple<List<List<Point2d>>, List<List<Point2d>>, string>>(); // vùng bỏ, vùng đưa vào, "m² => m²@x,y vì"
            Dictionary<List<Point2d>, List<Point2d>> cap = new Dictionary<List<Point2d>, List<Point2d>>(); // cụm một đối một, chưa có gì nói cách thắng đúng: vùng cách thắng -> vùng cách thua
            List<List<Point2d>> chiThua = new List<List<Point2d>>(); // vùng chỉ cách thua có, không tên
            while (conThua.Count > 0)
            {
                KiemEsc();
                List<List<Point2d>> bo = new List<List<Point2d>>(), vao = new List<List<Point2d>> { conThua[0] };
                conThua.RemoveAt(0);
                for (int i = 0, j = 0; i < vao.Count || j < bo.Count; )
                    if (i < vao.Count) bo.AddRange(rut(conThang, vao[i++])); else vao.AddRange(rut(conThua, bo[j++]));
                int phieuThua = 0, phieuThang = 0;
                List<string> vi = new List<string>();
                bool khopGop = false; // m² ghi kèm tên phòng khớp ≤ 5 % (như SoChuS) đúng vùng gộp mà các mảnh còn lại không mang chữ S, tên phòng nào (HỌP, BẾP, PN1 cũng là tên), không có cửa trên ranh phía trong vùng gộp: mảnh của cùng phòng (chữ S đứng riêng có khi là của cả khu)
                foreach (KeyValuePair<Point2d, double> s in chuS)
                {
                    List<List<Point2d>> a = bo.Where(f => TrongDaGiac(f, s.Key)).ToList(), b = vao.Where(f => TrongDaGiac(f, s.Key)).ToList();
                    if (a.Count != 1 || b.Count != 1) continue;
                    double eA = Math.Abs(dt(a[0]) / s.Value - 1), eB = Math.Abs(dt(b[0]) / s.Value - 1);
                    if (vao.Count == 1 && eB <= 0.05 && chuSTen.Contains(s.Key) && !bo.Any(f => f != a[0] && (coTenPhong(f) || chuS.Any(z => TrongDaGiac(f, z.Key)) || n.Chu.Any(z => TrongDaGiac(f, z.Key) && LaTenKhoang(z.Value))))
                        && !bo.Any(f => { double mo, tuong; return DoRanh(f, vao[0], n, out mo, out tuong, canhTruot); })) khopGop = true;
                    if (eB <= 0.25 && eB < eA - 0.05) { phieuThua++; vi.Add("S=" + s.Value.ToString(CultureInfo.InvariantCulture)); }
                    else if (eA <= 0.25 && eA < eB - 0.05) phieuThang++;
                }
                List<string> coTen = ten.Where(x => vao.Any(x.Value)).Select(x => "tên " + x.Key).Distinct().ToList();
                if (phieuThua <= phieuThang && (coTen.Count == 0 || phieuThang > 0))
                {
                    if (phieuThang == 0 && cuThang && bo.Count == 1 && vao.Count == 1 && !bo.Concat(vao).Any(chia)) cap[bo[0]] = vao[0];
                    else if (cuThang && bo.Count == 0) chiThua.AddRange(vao);
                    continue;
                }
                string khong = null, g0 = cac(bo) + " => " + cac(vao) + "@" + ToaDoGon(DiemTrongMat(vao[0])) + " vì " + string.Join(" | ", vi.Concat(coTen));
                if (bo.Concat(vao).Any(chia)) chan.Add(g0 + ": chưa đổi, phòng đang chia khoang");
                else if (!khopGop && vao.Any(f => bo.Count(g => PhanTrong(g, f) >= 0.6) >= 2)) chan.Add(g0 + ": chưa đổi, gộp nhiều vùng làm một");
                else if (vao.Sum(dt) < 0.85 * bo.Sum(dt)) chan.Add(g0 + ": chưa đổi, tổng m² còn dưới 85 %");
                else if (bo.Count > 0 && (khong = ThemKhongVung(bo, vao, khuBo, true, n, coTenPhong)) != null) chan.Add(g0 + ": chưa đổi, " + khong);
                else doi.Add(Tuple.Create(bo, vao, g0));
            }
            // không đổi được thì im: can_soat đã có dòng "bỏ trống một phần"
            foreach (KeyValuePair<List<Point2d>, List<Point2d>> x in cap)
            {
                double them = PhanCungPhong(x.Key, x.Value, khuBo, n);
                if (them == 0) continue;
                // phòng kề của cách thắng lấn qua tường vào phần thêm (vách gãy khúc mà cách cũ kéo thẳng): đổi luôn phòng kề nếu vùng cách thua của nó vẫn đủ phòng
                Func<List<Point2d>, List<Point2d>, bool> de = (f, g) => gan(f, g) && DtChung(f, g) * m * m > 0.1;
                List<List<Point2d>> bo = new List<List<Point2d>> { x.Key }.Concat(thang.Where(g => g != x.Key && de(x.Value, g))).ToList();
                bool hong;
                if (bo.Skip(1).Any(g => !cap.ContainsKey(g) || PhanMat(g, new List<List<Point2d>> { cap[g] }, m, out hong, 1).Count > 0)) continue;
                List<List<Point2d>> vao = bo.Select(g => cap[g]).ToList();
                if (vao.Any(f => thang.Except(bo).Concat(ngoai).Any(g => de(f, g))) || bo.Count > 1 && ThemKhongVung(bo, vao, khuBo, false, n, null) != null) continue;
                // ô nhỏ sau cửa có cánh mở vào phần thêm (kho cuối ngách): cách thắng bỏ ngách nên không xét được ô, theo luật 26/11 là vùng riêng (0,8–6 m², hẹp nhất 0,9 m như GopMatNho)
                double e = 0.005 / m;
                vao.AddRange(chiThua.Where(g => dt(g) >= 0.8 && dt(g) <= 6 && RongHepNhat(g) * m >= 0.9 && !ngoai.Concat(vao).Any(z => de(g, z)) && !khuBo(g, false) && n.Cau.Any(q =>
                {
                    Point2d g1 = q[1] + (q[2] - q[1]) * 0.5, g2 = q[3] + (q[0] - q[3]) * 0.5; // như OMoGiua
                    return (CachVong(g, g1) <= e && CachVong(x.Value, g2) <= e || CachVong(g, g2) <= e && CachVong(x.Value, g1) <= e) && CoCuaO(n, q);
                })).ToList());
                doi.Add(Tuple.Create(bo, vao, cac(bo) + " => " + cac(vao) + "@" + ToaDoGon(DiemTrongMat(x.Value)) + " vì thiếu " + Math.Round(them, 1).ToString(CultureInfo.InvariantCulture) + " m² cùng phòng"));
            }
            while (true) // cụm bị chặn thì vùng cũ của nó ở lại: xét lại các cụm khác
            {
                List<List<Point2d>> giu = thang.Where(f => !doi.Any(d => d.Item1.Contains(f))).ToList(), cung = giu.Concat(ngoai).ToList();
                int de = doi.FindIndex(d => d.Item2.Any(f => cung.Any(g => gan(f, g) && Math.Abs(DtChung(f, g)) * m * m > 0.1)));
                if (de < 0)
                {
                    ghi.AddRange(doi.Select(d => d.Item3));
                    chan.AddRange(doi.Where(d => d.Item2.Any(f => d.Item1.Count(g => PhanTrong(g, f) >= 0.6) >= 2)).Select(d => d.Item3 + ": đã gộp theo số m² ghi ở tên phòng, ô có vách và cửa riêng thì tách vùng")); // khopGop: cánh lùa trên layer lạ, ô không vẽ cửa thì máy không thấy
                    bool hong;
                    List<List<Point2d>> moi = giu.Concat(doi.SelectMany(d => d.Item2).Distinct()).ToList(), phu = moi.Concat(ngoai).ToList();
                    foreach (Tuple<List<List<Point2d>>, List<List<Point2d>>, string> d in doi)
                        foreach (List<Point2d> f in d.Item1.SelectMany(g => PhanMat(g, phu, m, out hong)))
                        {
                            chan.Add(cac(new List<List<Point2d>> { f }) + "@" + ToaDoGon(DiemTrongMat(f)) + " hết vùng vì đổi cụm " + d.Item3);
                            daBao.Add(f);
                        }
                    return moi;
                }
                chan.Add(doi[de].Item3 + ": chưa đổi, đè lên vùng bên cạnh");
                doi.RemoveAt(de);
            }
        }

        /// Vùng a chỉ là một phần của căn phòng b (lối vào, ngách trước cửa phòng ngủ: cách cũ khép ô mở rồi PhongThat bỏ mặt hẹp, 26/12 nhà ở xã hội T2): b phủ trọn a, và từng mảng thêm
        /// (từ 1 m² như PhongThat) nối thẳng với a qua chỗ mở ≥ 0,6 m mà chỗ mở không có cửa, không có tường hay nét vẽ dọc ranh (trừ mặt hai đầu tường ở hai mép miệng). Trả tổng m² các mảng thêm, 0 = không phải.
        /// Mảng là khu không vùng (khuBo): không phải.
        static double PhanCungPhong(List<Point2d> a, List<Point2d> b, Func<List<Point2d>, bool, bool> khuBo, NenKhoi n)
        {
            double m = n.M, tong = 0;
            bool hong;
            if (DtChung(b, a) * m * m > (Math.Abs(DienTichDaGiac(b))) * m * m - 1) return 0;
            if (PhanMat(a, new List<List<Point2d>> { b }, m, out hong).Count > 0 || hong) return 0;
            List<List<Point2d>> them = PhanMat(b, new List<List<Point2d>> { a }, m, out hong, 1);
            if (hong) return 0;
            foreach (List<Point2d> x in them)
            {
                double mo, tuong;
                if (khuBo(x, false) || DoRanh(a, x, n, out mo, out tuong) || tuong > 2 * KC_DAY_MAX_M || mo < 0.6) return 0;
                tong += Math.Abs(DienTichDaGiac(x)) * m * m;
            }
            return tong;
        }

        /// Phần các vùng vao phủ thêm ngoài các vùng bo có mảng từ 1 m² là khu không vùng, hoặc chỉ nối với bo qua cửa: nhãn m² khi đó là của cả WC, thang, ban công (26/12, "P.201" / "28.8m2"). Trả lý do, null = không có. coTen: mảng mang tên phòng là phòng thật, không hỏi cửa.
        /// Hỏi cửa thì chỉ xét mảng rộng TB ≥ 0,6 m: viền lớp trát quanh phòng chạy ngang ô cửa không phải phòng sau cửa.
        static string ThemKhongVung(List<List<Point2d>> bo, List<List<Point2d>> vao, Func<List<Point2d>, bool, bool> khuBo, bool coNhan, NenKhoi n, Func<List<Point2d>, bool> coTen)
        {
            bool hong;
            foreach (List<Point2d> x in vao.SelectMany(f => PhanMat(f, bo, n.M, out hong, 1)))
            {
                if (khuBo(x, coNhan)) return "phần thêm là thang, WC hoặc ban công";
                if (coTen != null && coTen(x) || PhongThat(new List<List<Point2d>> { x }, n.M, 1, 0.6).Count == 0) continue;
                double mo = 0;
                bool cua = false;
                foreach (List<Point2d> a in bo) { double mo1, tuong; cua |= DoRanh(a, x, n, out mo1, out tuong); mo += mo1; }
                if (cua && mo < 0.6) return "phần thêm chỉ vào được qua cửa: là phòng thì bấm vùng";
            }
            return null;
        }

        /// Dò phần biên vùng a giáp phía trong mảng x: có ký hiệu cửa (block cửa, cuaThem = hộp cánh lùa) không; mo, tuong = số m chỗ trống, số m có tường hay nét vẽ dọc ranh (không kể chỗ cửa).
        static bool DoRanh(List<Point2d> a, List<Point2d> x, NenKhoi n, out double mo, out double tuong, List<Point2d[]> cuaThem = null)
        {
            double m = n.M, sat = 0.15 / m, mo1 = 0, tuong1 = 0;
            bool cua = false;
            List<Point2d[]> net = DoanQuanh(a, n.Net, sat);
            MauVien(a, 0.1, m, (q, ra, l) =>
            {
                Point2d ngoai = q + ra * (0.05 / m);
                if (!TrongDaGiac(x, ngoai)) return;
                if (cuaThem != null && cuaThem.Any(h => q.X >= h[0].X - sat && q.X <= h[1].X + sat && q.Y >= h[0].Y - sat && q.Y <= h[1].Y + sat)) cua = true;
                if (Enumerable.Range(0, n.HopCua.Count).Any(j => { Vector2d hc; double[] h = n.HopCua[j]; return q.X >= h[0] - sat && q.X <= h[2] + sat && q.Y >= h[1] - sat && q.Y <= h[3] + sat && (!n.HuongCua.TryGetValue(j, out hc) || Math.Abs(hc.DotProduct(ra)) <= 0.34); })) cua = true;
                else if (net.Any(s => Math.Abs((s[1] - s[0]).DotProduct(ra)) <= 0.035 * s[0].GetDistanceTo(s[1]) && CatNhau(q - ra * sat, q + ra * sat, s)) || n.KhoiO(ngoai).Any(k => k.Chua(ngoai))) tuong1 += l * m;
                else mo1 += l * m;
            });
            mo = mo1; tuong = tuong1;
            return cua;
        }

        /// Phần của vùng g không vùng nào trong phu phủ, chỉ lấy mảng thật: ≥ aMin m², rộng TB ≥ 0,6 m hay có chỗ lọt vòng tròn đường kính 0,6 m (bỏ dải lệch bề dày tường).
        /// hong = Region không cắt được với một vùng nào đó (vùng tự chạm / tự cắt mép): phần trả về có thể lớn hơn phần mất thật.
        static List<List<Point2d>> PhanMat(List<Point2d> g, List<List<Point2d>> phu, double m, out bool hong, double aMin = 2)
        {
            bool loi = false;
            Func<List<Point2d>, double> dt = f => Math.Abs(DienTichDaGiac(f)) * m * m;
            // vùng cũ tự cắt nhau (Hoàng Anh 2) thì Region hỏng: phần còn lại tính theo diện tích, dưới 2 m² coi như hết
            Func<List<Point2d>, List<Point2d>, List<List<Point2d>>> tru = (q, x) =>
            {
                List<List<Point2d>> r = TruVung(q, x, 0.002 / m, new HashSet<List<Point2d>>());
                if (r != null) return r;
                if (dt(q) - DtChung(q, x) * m * m < aMin) return new List<List<Point2d>>();
                loi = true;
                return new List<List<Point2d>> { q };
            };
            // lọt vòng tròn bán kính 0,3 m: dò tâm cách từng cạnh 0,3 m, mỗi 0,1 m
            Func<List<Point2d>, bool> lotTron = f => Enumerable.Range(0, f.Count).Any(i =>
            {
                Vector2d c = f[(i + 1) % f.Count] - f[i];
                int n = (int)Math.Ceiling(c.Length * m / 0.1);
                return Enumerable.Range(0, n + 1).Any(j => { if (n == 0) return false; Point2d p = f[i] + c * ((double)j / n) + new Vector2d(-c.Y, c.X) * (0.3 / m / c.Length); return TrongDaGiac(f, p) && CachVien(f, p) >= 0.299 / m; });
            });
            Func<List<List<Point2d>>, List<List<Point2d>>> dang = l => PhongThat(l, m, aMin, 0.6).Union(l.Where(f => dt(f) >= aMin && lotTron(f))).ToList();
            double x0 = g.Min(p => p.X), y0 = g.Min(p => p.Y), x1 = g.Max(p => p.X), y1 = g.Max(p => p.Y);
            List<List<Point2d>> ke = phu.Where(x => x.Min(p => p.X) < x1 && x.Max(p => p.X) > x0 && x.Min(p => p.Y) < y1 && x.Max(p => p.Y) > y0).ToList();
            List<List<Point2d>> con = dang(ke.Aggregate(new List<List<Point2d>> { g }, (l, x) => l.SelectMany(q => tru(q, x)).ToList()));
            hong = loi;
            if (con.Count == 0) return con;
            // phòng mất vùng dính dải hẹp dọc tường: báo riêng phần phòng
            List<List<Point2d>> dai = ke.SelectMany(x => DaiKhe(x, g, 0.599 / m, 0.002 / m)).ToList();
            return con.SelectMany(f =>
            {
                List<List<Point2d>> h = dang(TruDai(new List<List<Point2d>> { f }, dai, 0.002 / m, new HashSet<List<Point2d>>()));
                return h.Count > 0 ? h : new List<List<Point2d>> { f };
            }).ToList();
        }

        /// Vùng ≥ 2 m² mà cách kia gần như để trống (phủ < 20 %).
        static List<List<Point2d>> DeTrong(List<List<Point2d>> vung, double[] phu, double m) { return vung.Where((f, j) => phu[j] < 0.2 && Math.Abs(DienTichDaGiac(f)) * m * m >= 2).ToList(); }

        /// Ban công (luật 05/12 điều 5: không vùng; Karaoke L1 23/12, 11 m² ngoài cửa D2): dải dài ≥ 2 lần sâu, một cạnh dài nằm trọn trên lan can (LanCanHinh), cạnh dài kia
        /// là mặt nhà, và phía ngoài lan can, trong bề dài cạnh, không còn vùng nào của khac. f là vòng ngược chiều kim đồng hồ hay thuận đều được.
        /// shortcut: hành lang sát mặt đứng kính vẽ hai nét cách 30–120 mm, tường 110 vẽ hai nét không hatch cũng khớp; chỉ dùng để tính điểm chọn cách, chỗ đó vẫn in ở can_soat. Dùng để bỏ vùng thì phải xét thêm cửa.
        static bool LaBanCong(List<Point2d> f, List<Point2d[]> lanCan, IEnumerable<List<Point2d>> khac, double m)
        {
            List<Point2d[]> canh = Enumerable.Range(0, f.Count).Select(i => new[] { f[i], f[(i + 1) % f.Count] }).OrderByDescending(x => x[0].GetDistanceTo(x[1])).Take(2).ToList();
            Func<int, bool> laDai = i => 2 * Math.Abs(DienTichDaGiac(f)) <= canh[i][0].GetDistanceTo(canh[i][1]) * canh[i][0].GetDistanceTo(canh[i][1]);
            if (!laDai(0)) return false; // cạnh dài nhất còn không đạt: khỏi dò lan can
            double[] phu = canh.Select(x => Enumerable.Range(0, 20).Count(j => lanCan.Any(s => CachDoan(s, x[0] + (x[1] - x[0]) * ((j + 0.5) / 20)) <= 0.15 / m)) / 20.0).ToArray();
            int k = phu[0] >= phu[1] ? 0 : 1;
            if (phu[k] < 0.9 || phu[1 - k] >= 0.5 || !laDai(k)) return false;
            Point2d a = canh[k][0];
            double dai = a.GetDistanceTo(canh[k][1]), dt = DienTichDaGiac(f), e = 0.3 / m;
            Vector2d u = (canh[k][1] - a) / dai, n = new Vector2d(u.Y, -u.X) * Math.Sign(dt); // n: ra ngoài
            return !khac.Any(g => g != f && g.Any(p => (p - a).DotProduct(n) > e) && g.Max(p => (p - a).DotProduct(u)) > e && g.Min(p => (p - a).DotProduct(u)) < dai - e);
        }

        static string ChoSoat(List<Point2d> f, double m) { return Math.Round(Math.Abs(DienTichDaGiac(f)) * m * m, 1).ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(DiemTrongMat(f)); }

        /// Ô kín thật (ngăn bể): không ký hiệu cửa chạm biên; không ô mở nào (khối cứng nk: cầu khép; cách cũ không giữ ô mở: đoạn biên thiếu tường từ 0,5 m, nhỏ hơn mọi ô cửa);
        /// không có từ hai nét layer cửa dài từ 0,6 m chạy dọc biên (cửa cuốn vẽ hai nét rời, máy thấy như tường mỏng).
        static bool LaOKin(List<Point2d> f, NhanThem them, NenKhoi nk, double m)
        {
            return !them.Cua.Any(h => CuaCham(f, h, 0.3 / m)) && (nk != null ? !nk.Cau.Any(q => TuaKinh(f, q, m)) : CanhAo(f, them, m, (q, ra) => true) < 0.5)
                && DoanQuanh(f, them.NetLopBo, 0.3 / m).Count(s => s[0].GetDistanceTo(s[1]) * m >= 0.6 && new[] { s[0], s[0] + (s[1] - s[0]) * 0.5, s[1] }.All(p => CachVien(f, p) <= 0.3 / m)) < 2;
        }

        /// Toạ độ của dòng "...@x,y ..." (ToaDoGon).
        static Point2d TaiDong(string s)
        {
            RX.Match k = RX.Regex.Match(s, @"@(-?[\d.]+),(-?[\d.]+)(?: |$)");
            return new Point2d(double.Parse(k.Groups[1].Value, CultureInfo.InvariantCulture), double.Parse(k.Groups[2].Value, CultureInfo.InvariantCulture));
        }

        /// Các mảng ≥ 2 m² của vùng f mà phu bỏ trống (PhanMat): "m²@x,y" -> mảng (null = Region không cắt được, chỉ biết một điểm).
        static List<KeyValuePair<string, List<Point2d>>> MangBoTrong(List<Point2d> f, List<List<Point2d>> phu, double m)
        {
            KiemEsc();
            bool hong;
            List<List<Point2d>> mat = PhanMat(f, phu, m, out hong);
            List<KeyValuePair<string, List<Point2d>>> kq = mat.Select(g => new KeyValuePair<string, List<Point2d>>(ChoSoat(g, m), g)).ToList();
            if (!hong || mat.Count == 0) return kq;
            kq.Clear();
            // Region không cắt được (hoc_bao_chay lửng, khối cứng 119,7 m² tự chạm mép): m² theo DtChung, điểm = chỗ trống xa mép nhất trên lưới, dưới 0,3 m là lệch bề dày tường
            double x0 = f.Min(p => p.X), y0 = f.Min(p => p.Y), dx = f.Max(p => p.X) - x0, dy = f.Max(p => p.Y) - y0, b = Math.Max(0.25 / m, Math.Max(dx, dy) / 100), con = (Math.Abs(DienTichDaGiac(f)) - phu.Sum(x => DtChung(f, x))) * m * m;
            if (con < 2) return kq;
            List<KeyValuePair<double, Point2d>> diem = Enumerable.Range(0, (int)(dx / b)).SelectMany(i => Enumerable.Range(0, (int)(dy / b)).Select(j => new Point2d(x0 + (i + 0.5) * b, y0 + (j + 0.5) * b)))
                .Where(p => TrongDaGiac(f, p) && !phu.Any(x => TrongDaGiac(x, p))).Select(p => new KeyValuePair<double, Point2d>(Math.Min(CachVien(f, p), phu.Min(x => CachVien(x, p))), p)).OrderByDescending(x => x.Key).Take(1).ToList();
            if (diem.Count > 0 && diem[0].Key >= 0.3 / m) kq.Add(new KeyValuePair<string, List<Point2d>>(Math.Round(con, 1).ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(diem[0].Value), null));
            return kq;
        }

        /// Chỗ hai cách khác nhau, để người dùng / AI chỉ soát mấy chỗ đó: vùng của cách thua mà cách thắng để trống (DeTrong) hay bỏ trống một mảng (MangBoTrong);
        /// vùng của cách này chứa từ hai vùng của cách kia. them = vùng cách thắng thò ra ngoài khung quét và mảng GhepCum đã báo: cũng tính là phủ.
        static List<string> CanSoat(List<List<Point2d>> thang, List<List<Point2d>> thua, string tenThang, string tenThua, double[] phuThua, int[] aChua, int[] bChua, IEnumerable<List<Point2d>> them, double m)
        {
            Func<List<Point2d>, string> cho = f => ChoSoat(f, m);
            List<List<Point2d>> trong = DeTrong(thua, phuThua, m), phu = thang.Concat(them).ToList();
            List<string> kq = trong.Select(f => cho(f) + " chỉ " + tenThua + " có vùng").ToList();
            foreach (List<Point2d> f in thua.Except(trong))
            {
                string vi = " " + tenThang + " bỏ trống một phần (" + tenThua + " có vùng " + cho(f).Split('@')[0] + ")";
                kq.AddRange(MangBoTrong(f, phu, m).Select(g => g.Key + vi));
            }
            kq.AddRange(Enumerable.Range(0, thang.Count).Where(i => aChua[i] >= 2).Select(i => cho(thang[i]) + " " + tenThang + " gộp " + aChua[i] + " vùng của " + tenThua));
            kq.AddRange(Enumerable.Range(0, thua.Count).Where(j => bChua[j] >= 2).Select(j => cho(thua[j]) + " " + tenThang + " chia " + bChua[j] + " vùng, " + tenThua + " một vùng"));
            return kq;
        }

        static void RaiLoi(TuyChonRai tuy)
        {
            Database db = tuy.Db;
            GhiDong ed = tuy.Ed;
            tuy.VungBo = new List<KeyValuePair<List<Point2d>, string>>();
            tuy.ThangKhoet = new List<List<Point2d>>();
            tuy.CumKhoet = new List<List<Point2d>>();
            VatTu v = tuy.V;
            double m = tuy.M, s = tuy.S, k = tuy.K, dt = tuy.Dt, le = tuy.Le, tuongMax = tuy.TuongMax, cachMin = tuy.CachMin, hTran = tuy.HTran;
            bool xem = tuy.Xem, tia = tuy.Tia, khoangDam = tuy.KhoangDam, theoHang = tuy.TheoHang;
            int loaiTran = tuy.LoaiTran;
            Dictionary<string, object> tc = tuy.Tc;
            HashSet<string> mau = tuy.Mau, damMau = tuy.DamMau;
            Func<Point2d[], bool> giuDam = tuy.GiuDam;
            List<Point2d[]> damThem = tuy.DamThem, timTay = tuy.TimTay;
            HashSet<ObjectId> idDam = tuy.IdDam;
            ObjectId khoiDam = tuy.KhoiDam;
            List<List<Point2d>> vung, mat, oX, gach;
            ObjectId[] conLai;
            List<List<Point2d>> loaiTru = TachLoaiTru(db, tuy.Ids, out conLai);
            if (loaiTru.Count > 0) ed.WriteMessage("\n[TKPCCC] " + loaiTru.Count + " vùng loại trừ (polyline kín layer " + LAYER_LOAI_TRU + "): không rải trong đó.");
            List<List<Point2d>> ongGio = TachOngGio(db, conLai, out conLai);
            if (ongGio.Count > 0) ed.WriteMessage("\n[TKPCCC] " + ongGio.Count + " ống gió (polyline kín layer có ONG_GIO / DUCT): đầu rơi vào ống thì dịch ra ngoài biên.");
            if (idDam.Count > 0) conLai = conLai.Where(id => !idDam.Contains(id)).ToArray(); // line dầm chọn tay không làm tường
            int[] demDam;
            System.Diagnostics.Stopwatch dongHo = System.Diagnostics.Stopwatch.StartNew(); // người dùng 16/11: rải lâu, đứng máy: in thời gian từng pha
            Dictionary<List<Point2d>, List<Point2d>> khoangChia; // khoang -> vùng vẽ sẵn chứa nó
            List<Point2d> khuKhong;
            List<Point2d[]> damSau;
            double[] hopChon = tuy.HopChon;
            if (hopChon != null && (hopChon[2] - hopChon[0] < 1e-9 || hopChon[3] - hopChon[1] < 1e-9)) hopChon = null;
            double[] khungTruc;
            int boTruc;
            NhanThem nhanThem; // cột, chữ khu không rải, chữ tên phòng (người dùng 20/11: phân vùng như AI)
            matKhoiCung = tuy.KhoiCung;
            nenKhoiRai = null;
            msThuNet = msNenKhoi = 0;
            try { MatChon(db, conLai, mau.Count > 0 ? mau : null, damMau, giuDam, damThem, hopChon, khoiDam, out vung, out mat, out oX, out gach, out demDam, out khoangChia, out khuKhong, out damSau, out khungTruc, out boTruc, out nhanThem); }
            finally { matKhoiCung = false; }
            if (tuy.KhoiCung && tuy.Chot == null) ed.WriteMessage("\n[TKPCCC] cach_vung=khoi (gian phòng = khối cứng, luật 12/12).");
            if (tuy.KhoiCung && nenKhoiRai != null && nenKhoiRai.BoKhoang.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_khoang_thang=" + nenKhoiRai.BoKhoang.Count + " m2="
                + string.Join(";", nenKhoiRai.BoKhoang) + " (luật 8(i): khu thang dưới khoảng thông tầng / tầng lửng, phòng mở thẳng ra: ranh ở nét bậc đầu mũi tên, khu thang không vùng ở tầng này).");
            if (blockKhongHop != null) ed.WriteMessage("\n[TKPCCC] khong_hop_bao=" + blockKhongHop.Count + " " + string.Join("; ", blockKhongHop) + " (block không đọc được hộp bao: đọc như nằm trong khung quét).");
            if (nhanThem.NetHinh.Length > 0) ed.WriteMessage("\n[TKPCCC] net_hinh " + nhanThem.NetHinh + " (luật 05/12: phân loại nét theo hình).");
            if (nhanThem.Cot.Count > 0) ed.WriteMessage("\n[TKPCCC] cot=" + nhanThem.Cot.Count + " (polyline kín nhỏ cùng cỡ lặp thẳng hàng = cột: không khép khe tường từ nét cột).");
            string tenNgoaiKhung = tuy.TenMb == null || hopChon == null ? "" : TenNgoaiKhung(nhanThem, tuy, m);
            if (tenNgoaiKhung != "") ed.WriteMessage("\n[TKPCCC] ten_ngoai_khung=" + tenNgoaiKhung + " (tên mặt bằng nằm ngoài khung quét, lấy cái gần khung nhất).");
            if (tuy.HopTren != null) TenTangTren(nhanThem, tuy.Khung, tuy.HopTren, tuy.SoTren);
            if (khungTruc != null) ed.WriteMessage("\n[TKPCCC] khung_truc x=" + string.Join("..", new[] { khungTruc[0], khungTruc[2] }.Select(t => double.IsNaN(t) ? "?" : Math.Round(t).ToString(CultureInfo.InvariantCulture)))
                + " y=" + string.Join("..", new[] { khungTruc[1], khungTruc[3] }.Select(t => double.IsNaN(t) ? "?" : Math.Round(t).ToString(CultureInfo.InvariantCulture))));
            if (boTruc > 0) ed.WriteMessage("\n[TKPCCC] bo_net_truc=" + boTruc + " (nét liền trùng đường trục: không coi là tường).");
            List<double> soTang = nhanThem.TenTang.Select(t0 => t0.Value).Distinct().OrderBy(t0 => t0).ToList();
            if (soTang.Count >= 2) ed.WriteMessage("\n[TKPCCC] mat_bang_tang=" + string.Join(",", soTang.Select(t0 => t0.ToString(CultureInfo.InvariantCulture)))
                + " (quét nhiều tầng: tầng nhận theo tên mặt bằng; khung trục chỉ áp cho mặt bằng có trục; phần tầng ngay dưới ô X thông tầng tách khỏi phòng, không vùng: người dùng chốt 30/11).");
            if (loaiTran == 2 && vung.Count == 0)
            {
                ed.WriteMessage("\nVừa có vừa không trần: vẽ polyline kín layer " + LAYER_VUNG + " quanh từng vùng (vùng có trần không vẽ dầm) rồi chọn cả vùng lẫn line dầm.");
                return;
            }
            // Tim dầm (người dùng 17/11: đầu báo lắp ở mặt dưới dầm thì đặt đúng giữa bề rộng dầm): ghép từng cặp mép dầm, thêm tim vẽ tay.
            List<Point2d[]> timDam = khoangDam ? TimDam(damSau, m) : new List<Point2d[]>();
            timDam.AddRange(timTay);
            if (timDam.Count > 0) ed.WriteMessage("\n[TKPCCC] tim_dam=" + timDam.Count);
            if (khoangChia.Count > 0) ed.WriteMessage("\n[TKPCCC] chia_khoang=" + khoangChia.Count + " (vùng " + LAYER_VUNG + " vẽ sẵn chia theo dầm sâu; nét khoang vẽ trên layer " + LAYER_KHOANG + ")");
            ed.WriteMessage("\n[TKPCCC] thoi_gian dung_phong=" + dongHo.ElapsedMilliseconds + "ms doi_tuong=" + conLai.Length + " mat=" + mat.Count
                + " thu_net=" + msThuNet + "ms nen_khoi=" + msNenKhoi + "ms");
            if (khoangDam && demDam[0] + demDam[1] > 0)
                ed.WriteMessage("\n[TKPCCC] dam_sau=" + demDam[0] + " dam_nong=" + demDam[1] + " (dầm nông d ≤ 0,3 m bỏ, rải như trần phẳng: 5.9.1.1.6 a)");
            // Người dùng 27/12 "Có rải": ô dấu X lớn mà phía trên là mái là gian phòng, vùng là mặt theo tường. Chuyển sang ThongTang để PhanTangX xét tầng như mọi ô thông tầng (tầng dưới của cột lỗ không vùng).
            // Ô có thang giữ luật L5 (b); dải dài hẹp là khe giữa hai khối nhà.
            Func<List<Point2d>, bool> oLon = o => Math.Abs(DienTichDaGiac(o)) * m * m >= O_X_LON_M2;
            Func<List<Point2d>, bool> laKhe = o => o.Count == 4 && Enumerable.Range(0, 4).Max(i => o[i].GetDistanceTo(o[(i + 1) % 4])) >= 4 * Enumerable.Range(0, 4).Min(i => o[i].GetDistanceTo(o[(i + 1) % 4]));
            HashSet<List<Point2d>> coMai = new HashSet<List<Point2d>>();
            List<List<Point2d>> maiGiu = new List<List<Point2d>>(); // ô có mái được giữ vùng: chỉ báo khi cuối cùng vùng còn
            Dictionary<List<Point2d>, double> tangX = new Dictionary<List<Point2d>, double>();
            Dictionary<List<Point2d>, string> chuaRo = new Dictionary<List<Point2d>, string>();
            if (mat.Count > 0)
            {
                List<List<Point2d>> xs = oX.Concat(nhanThem.OXNho).Concat(nhanThem.ThongTang).ToList();
                List<KeyValuePair<List<Point2d>, string>> xetKia = tuy.XetMai;
                tuy.XetMai = new List<KeyValuePair<List<Point2d>, string>>();
                foreach (List<Point2d> o in xs.Where(o => !OXCoGieng(o, m) && !laKhe(o)))
                {
                    List<Point2d> f = VienOX(o, xs, mat, m);
                    if (!oLon(f) || coMai.Contains(o) || OXCoThang(o, nhanThem, m)) continue;
                    string vi = xetKia.Where(x => TrongDaGiac(x.Key, TamO(o)) && TrongDaGiac(f, TamO(x.Key))).Select(x => x.Value).FirstOrDefault() ?? ChuaRoMai(f, mat, nhanThem, nenKhoiRai, m);
                    tuy.XetMai.Add(new KeyValuePair<List<Point2d>, string>(f, vi));
                    chuaRo[vi == "" ? f : o] = vi;
                    if (vi != "") continue;
                    oX.Remove(o); nhanThem.OXNho.Remove(o); nhanThem.ThongTang.Remove(o);
                    nhanThem.OXNho.AddRange(nhanThem.GiengX.Where(g => TrongDaGiac(o, TamO(g))).Except(nhanThem.OXNho).ToList()); // giếng thang máy, hộp gen trong gian: vẫn không vùng
                    if (!coMai.Add(f)) continue; // hai dấu X trong một gian: một vùng
                    nhanThem.ThongTang.Add(f);
                    if (!mat.Any(g => TrongDaGiac(g, TamO(f)))) mat.Add(f);
                    if (nhanThem.XLon.Remove(o)) nhanThem.XLon.Add(f);
                }
            }
            if (oX.Count > 0)
            {
                ed.WriteMessage("\n[TKPCCC] o_x=" + oX.Count + " (ô có dấu X cỡ giếng thang máy hoặc dải khe dài hẹp, block thang máy: không rải).");
                loaiTru.AddRange(oX.Where(o => !oLon(o) || !vung.Any(f => NuaTrong(f, o)))); // vùng người dùng vẽ, duyệt trong ô lớn: rải
            }
            Func<string, string> gonTen = t0 => { t0 = RX.Regex.Replace(t0, @"\s+", " ").Trim(); return t0.Length > 40 ? t0.Substring(0, 40) : t0; };
            Func<double[], Point2d, bool> trongHop = (h, p) => p.X >= h[0] && p.X <= h[2] && p.Y >= h[1] && p.Y <= h[3];
            Func<Point2d, bool> trongChon = p => hopChon == null || (tuy.Khung == null ? trongHop(hopChon, p) : tuy.Khung.Any(h => trongHop(h, p)) && (tuy.HopTren == null || !trongHop(tuy.HopTren, p)));
            Func<List<Point2d>, string> ghiO = o => Math.Round(Math.Abs(DienTichDaGiac(o)) * m * m, 1).ToString(CultureInfo.InvariantCulture)
                    + "(" + Math.Round((o.Max(q => q.X) - o.Min(q => q.X)) * m, 1).ToString(CultureInfo.InvariantCulture) + "x" + Math.Round((o.Max(q => q.Y) - o.Min(q => q.Y)) * m, 1).ToString(CultureInfo.InvariantCulture) + ")@" + Math.Round(TamO(o).X).ToString(CultureInfo.InvariantCulture)
                    + "," + Math.Round(TamO(o).Y).ToString(CultureInfo.InvariantCulture);
            if (nhanThem.ThongTang.Count > 0)
                ed.WriteMessage("\n[TKPCCC] thong_tang=" + nhanThem.ThongTang.Count + " m2=" + string.Join(",", nhanThem.ThongTang.Select(ghiO)) + " (ô dấu X lớn = sảnh / lỗ thông tầng. Ô không có thang, không rõ có mái (xem o_x_co_mai) mà chỉ quét một tầng, hoặc ở tầng cao nhất đã quét: KHÔNG vùng, xem bo_o_x_lon."
                    + " Còn lại là VÙNG RẢI RIÊNG (quét nhiều tầng: xem o_x_nhieu_tang, ô dưới ram / dưới cột lỗ không vùng), đầu báo, đầu phun"
                    + " của vùng này lắp ở ĐỈNH sảnh thông tầng; hành lang, ô giáp sảnh là vùng riêng, lắp ở trần tầng đó).");
            if (gach.Count > 0) ed.WriteMessage("\n[TKPCCC] gach_cheo=" + gach.Count + " (hatch gạch chéo = công trình hiện hữu: Enter mọi phòng thì bỏ qua).");
            bool veVung = vung.Count == 0;
            HashSet<List<Point2d>> daCo = new HashSet<List<Point2d>>(); // vùng PCCC_VUNG vẽ sẵn dùng thay phòng tự dựng: không vẽ lại
            HashSet<List<Point2d>> daVe = new HashSet<List<Point2d>>(); // phòng đã vẽ (nhiều khoang dầm chung một phòng)
            HashSet<List<Point2d>> coLo = new HashSet<List<Point2d>>(); // vùng có lỗ nối ra viền bằng khe (ChieuThongTang): không làm gọn
            Dictionary<List<Point2d>, List<Point2d>[]> vongO = new Dictionary<List<Point2d>, List<Point2d>[]>(); // hành lang vòng chữ O (MiengPhong NoiLo): {vòng ngoài, lỗ}
            bool tatCa = false; // Enter = mọi phòng (không bấm điểm từng phòng)
            bool motTang = false; // PhanTangX không ghép tầng: chỉ quét một tầng
            HashSet<List<Point2d>> xDinh = new HashSet<List<Point2d>>(); // quét nhiều tầng: ô X lớn ở tầng cao nhất đã quét, xét như quét một tầng
            List<List<Point2d>> matCu = null; // tự chọn, bấm điểm: mặt dựng theo cách cũ, chỉ dựng khi có điểm khối cứng không ra vùng
            HashSet<List<Point2d>> layCu = new HashSet<List<Point2d>>();
            List<List<Point2d>> xKhong = new List<List<Point2d>>(), xVung = new List<List<Point2d>>(), xMoThem = new List<List<Point2d>>(); // ô X không rải / là vùng riêng / lỗ nhỏ mới (PhanTangX)
            Dictionary<string, Vector2d> doiTang = new Dictionary<string, Vector2d>(); // dời giữa các tầng (PhanTangX tính trên phòng chưa khoét, ChieuThongTang dùng lại)
            List<Point2d> hocKinh = new List<Point2d>(); // hốc nông có kính đã gộp vào phòng (GopMieng)
            List<List<Point2d>> boSanhBo = new List<List<Point2d>>(), sanhMay = new List<List<Point2d>>(); // sảnh trước thang bộ sau cửa (L6): không vùng; sảnh trước thang máy có cửa sang phòng: vùng
            List<List<Point2d>> xThang = new List<List<Point2d>>(); // ô X có thang bên trong (L5 (b)): vùng trọn ô, không khoét thang
            Dictionary<List<Point2d>, List<Vector2d>> xTren = new Dictionary<List<Point2d>, List<Vector2d>>(); // ô X là vùng riêng: dời lên các tầng phía trên (PhanTangX)
            HashSet<List<Point2d>> xLen = new HashSet<List<Point2d>>(); // ô X mà tầng ngay trên vẽ thang ở chỗ khoang: thang đi tiếp lên, vùng khoang trừ thang
            HashSet<Point2d[]> thangSan = new HashSet<Point2d[]>(); // hộp thang ở tầng có sàn che khoang thông tầng: không khoét
            List<List<Point2d>> matHep = new List<List<Point2d>>(); // khối cứng: mặt hẹp PhongThat bỏ mà DaiHep không nhận, in cuối lượt
            NenKhoi nkSoat = nenKhoiRai; // giữ để xét lan can kính (nenKhoiRai bị bỏ sau bước nhập dải)
            tuy.Nen = nkSoat;
            tuy.Mat = mat.ToList();
            const string SOAT_SO_WC = " có chữ WC và số phòng: là WC thì xoá vùng", SOAT_LAN_CAN = " nghi là ban công, hành lang bên sau lan can kính: đúng thì xoá vùng", SOAT_PHU_BAC = " vùng phủ bậc thang, chưa trừ ra được: sửa tay ranh vùng", SOAT_CHIEU_NGHI = " chiếu nghỉ sát vế thang, không vùng: là phòng thì bấm vùng", SOAT_THANG_KHUAT = " thang vẽ nét khuất, không vùng: là phòng thì bấm vùng",
                SOAT_THANG_RONG = " vế thang rộng, không vùng: là phòng thì bấm vùng", SOAT_RONG_NGHI = " dãy nét như vế thang rộng, còn vùng: là thang thì sửa ranh";
            List<string> soatBo = new List<string>(); // dòng can_soat của vùng bị bỏ theo hình (mái che, sân tầng khác)
            List<List<Point2d>> boKhuTen = new List<List<Point2d>>(); // vùng bỏ theo chữ khu (L5): sân, mái che, hiện hữu, nhà bơm
            // chữ là tên phòng, tên chỗ: trừ tên không vùng, chữ bể, chữ sân, ghi chú, chữ khu WC, thang
            List<Point2d> tenKhac = nhanThem.ChuTho.Where(c => !LaTenKhongVung(c.Value) && !LaTenBe(c.Value) && LoaiKhuTen(ChuanTen(c.Value)) != "sân" && !RX.Regex.IsMatch(ChuanTen(c.Value), "GIAT|MAYSAY") && !RX.Regex.IsMatch(BoDau(BoVni(c.Value)), CHU_GHI_CHU) && !nhanThem.ChuLaKhu.Contains(c.Key)).Select(c => c.Key).ToList();
            Func<List<Point2d>, bool> coTenKhac = f0 => tenKhac.Any(p => TrongDaGiac(f0, p)) || nhanThem.TenHop.Any(h => !LaTenKhongVung(h.Value) && TrongDaGiac(f0, nhanThem.ChuO(h.Key)));
            List<List<Point2d>> giuThang = new List<List<Point2d>>(); // mặt có khu thang giữ lại vì là hành lang (26/12): luôn có dòng can_soat
            HashSet<List<Point2d>> sanhThang = new HashSet<List<Point2d>>(); // sảnh trước thang bộ đầu hành lang (GopMatNho): vùng riêng, không bỏ như sảnh thang máy
            if (veVung)
            {
                if (mat.Count == 0)
                {
                    ed.WriteMessage("\nKhông dựng được phòng kín nào từ các " + (mau.Count > 0 ? "nét cùng layer, màu với nét mẫu" : "đối tượng đã chọn") + " (chưa chọn đủ, hoặc vùng hở khe rộng hơn "
                        + HO_CUA_M.ToString(CultureInfo.InvariantCulture) + " m: vẽ polyline kín layer " + LAYER_VUNG + " rồi chọn lại).");
                    if (nhanThem.LopTatIn.Length > 0) ed.WriteMessage(nhanThem.LopTatIn);
                    return;
                }
                while (true)
                {
                    Point2d diemBam;
                    int traLoi = tuy.HoiDiem(vung.Count == 0, out diemBam);
                    if (traLoi == HUY) return;
                    if (traLoi == TAT_CA)
                    {
                        List<List<Point2d>> pt = PhongThat(mat, m);
                        // Người dùng 28/11 (TESTVUNGBCHAY tầng 1 "P.giặt" 1,4 x 2,4 m, đáy có 2 bậc): mặt kín nhỏ nhất chứa tên phòng là phòng dù PhongThat bỏ (hẹp).
                        // 22/12 (Hoàng Gia T3): chữ tên thuộc mặt nó đè >= CHU_DE (tính theo hộp chữ nhìn thấy). Tâm chữ rơi vào vách thì tên của ô nhỏ chưa là phòng,
                        // chưa có chữ nào khác mà chữ đè nhiều nhất.
                        Func<List<Point2d>, List<Point2d>, bool> chuDe = (h, f0) => PhanTrong(h, f0) >= CHU_DE;
                        Func<Point2d, List<Point2d>> matNho = p => mat.Where(f0 => TrongDaGiac(f0, p)).OrderBy(f0 => Math.Abs(DienTichDaGiac(f0))).FirstOrDefault();
                        List<List<Point2d>> phongTen = nhanThem.TenPhong.Select(matNho)
                            .Concat(nhanThem.TenHop.Select(h => h.Key).Select(h => matNho(nhanThem.ChuO(h)) ?? mat.Where(f0 => !pt.Contains(f0) && chuDe(h, f0) && !nhanThem.TenChu.Any(p => TrongDaGiac(f0, p)))
                                .OrderByDescending(f0 => PhanTrong(h, f0)).FirstOrDefault()))
                            .Where(f0 => f0 != null && !pt.Contains(f0) && Math.Abs(DienTichDaGiac(f0)) * m * m >= 1 && !pt.Any(g => TrongDaGiac(f0, DiemTrongMat(g)))).Distinct().ToList();
                        if (phongTen.Count > 0)
                        {
                            pt.AddRange(phongTen);
                            ed.WriteMessage("\n[TKPCCC] phong_ten=" + phongTen.Count + " m2=" + string.Join(",", phongTen.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                                + " (mặt nhỏ / hẹp có chữ tên phòng: vẫn là phòng, có vùng).");
                        }
                        // Review 28/11: mặt chỉ là phòng nhờ chữ tên (tự nó hẹp / nhỏ, vd ô khung tên "P. GIÁM ĐỐC" 2 x 0,8 m) không hưởng L8 (ngoài trục, cụm nhỏ).
                        // Xét theo hình (GopMatNho dựng lại danh sách mặt, không so theo tham chiếu).
                        Func<List<Point2d>, bool> coTenL8 = f0 => nhanThem.TenPhong.Any(p => TrongDaGiac(f0, p)) && PhongThat(new List<List<Point2d>> { f0 }, m).Count > 0;
                        int gopSanh, gopNho, oCua;
                        // Người dùng 30/11 (phòng chữ L / T / U, hốc tường): bước (e) miệng phòng + hốc (MiengPhong.cs).
                        NhanMieng mieng = new NhanMieng { Ten = nhanThem.TenPhong.Concat(nhanThem.TenChu).ToList(), NhanCua = nhanThem.NhanCua, ChuHanhLang = nhanThem.ChuHanhLang,
                            OX = oX.Concat(nhanThem.OXNho).ToList(), Ram = nhanThem.RamDoc, Bac = nhanThem.Bac };
                        pt = GopMatNho(mat, pt, nhanThem.Doan, khuKhong, nhanThem.VatDung, m, out gopSanh, out gopNho, out oCua, nhanThem.Cua, nhanThem.LanCan, nhanThem.ThongTang, nhanThem.ThangBo, sanhThang, nhanThem.HinhWc.Select(p => p.Key).ToList(), mieng);
                        foreach (KeyValuePair<List<Point2d>, List<Point2d>[]> kv0 in mieng.VongO) { coLo.Add(kv0.Key); vongO[kv0.Key] = kv0.Value; }
                        if (mieng.Mieng + mieng.Hoc > 0) ed.WriteMessage("\n[TKPCCC] mieng_phong=" + mieng.Mieng + " gop=" + mieng.Gop + " giu=" + mieng.Giu + " hoc=" + mieng.Hoc + (mieng.HanhLang > 0 ? " hanh_lang=" + mieng.HanhLang : "") + " m2=" + string.Join(";", mieng.Ghi)
                            + " (phòng chữ L / T / U chỉ ngăn bằng khe giữa hai góc lõm, hốc tường: một vùng; hành lang, sảnh thang, WC, ô X giữ tách).");
                        if (sanhThang.Count > 0) ed.WriteMessage("\n[TKPCCC] sanh_thang_bo=" + sanhThang.Count + " m2=" + string.Join(",", sanhThang.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                            + " (sảnh trước thang bộ ở đầu hành lang: vùng riêng, chung cạnh với hành lang tại mép buồng thang).");
                        boSanhBo = mieng.BoSanhBo;
                        hocKinh = mieng.HocKinh;
                        if (boSanhBo.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_sanh_thang_bo=" + boSanhBo.Count + " m2=" + string.Join(",", boSanhBo.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                            + TaiMat(boSanhBo) + " (sảnh trước thang bộ, hành lang vào qua cửa có cánh, ≤ 6 m² = buồng đệm L6: không vùng; cần rải thì bấm điểm trong sảnh).");
                        GhiBo(tuy, boSanhBo, "sảnh trước thang bộ");
                        if (tuy.KhoiCung && nenKhoiRai != null)
                        {
                            // trước SanhThangMay: sảnh thang máy lửng nhìn qua cửa vào đúng dải hẹp này của P.M01
                            nenKhoiRai.NetLanCan = nhanThem.LanCan.Concat(nhanThem.LanCanHinh).ToList();
                            List<string> gopHep = new List<string>();
                            List<List<Point2d>> daiRieng = new List<List<Point2d>>();
                            Func<List<Point2d>, double, bool> satHop = (f0, g0) => nhanThem.ThangBo.Any(h => h[0].X <= f0.Max(q => q.X) + g0 && h[1].X >= f0.Min(q => q.X) - g0 && h[0].Y <= f0.Max(q => q.Y) + g0 && h[1].Y >= f0.Min(q => q.Y) - g0);
                            pt = DaiHep(nenKhoiRai, mat, pt, f0 => boSanhBo.Any(z => TrongDaGiac(z, DiemTrongMat(f0))) || khuKhong.Concat(nhanThem.HinhWc.Select(p => p.Key)).Any(p => TrongDaGiac(f0, p))
                                || oX.Concat(nhanThem.OXNho).Concat(nhanThem.ThongTang).Any(o => TrongDaGiac(o, DiemTrongMat(f0))) || nhanThem.ThangBo.Any(h => TrongDaGiac(f0, h[0] + (h[1] - h[0]) * 0.5)),
                                f0 => satHop(f0, 0.6 / m) || oX.Any(o => o.Any(p => CachVien(f0, p) <= 0.6 / m)), coLo, sanhThang, gopHep, daiRieng, soatBo, matHep);
                            if (gopHep.Count > 0) ed.WriteMessage("\n[TKPCCC] gop_dai_hep=" + gopHep.Count + " m2=" + string.Join(";", gopHep) + " (khối cứng: dải hẹp mở thẳng sang phòng, không cửa: một vùng).");
                            if (daiRieng.Count > 0) ed.WriteMessage("\n[TKPCCC] loi_di_hep=" + daiRieng.Count + " m2=" + string.Join(",", daiRieng.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                                + TaiMat(daiRieng) + " (khối cứng: dải hẹp ≥ 0,9 m, ≥ 3 m² giữa hai phòng, có cửa hoặc ô mở, hoặc gian phụ có cửa có cánh từ hành lang: vùng riêng).");
                        }
                        sanhMay = SanhThangMay(mat, pt.Concat(boSanhBo).ToList(), oX, nhanThem.Doan, nhanThem.Cua, nhanThem.ThangBo, khuKhong.Concat(nhanThem.HinhWc.Select(p => p.Key)).ToList(), m);
                        pt.AddRange(sanhMay);
                        if (sanhMay.Count > 0) ed.WriteMessage("\n[TKPCCC] sanh_thang_may=" + sanhMay.Count + " m2=" + string.Join(",", sanhMay.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                            + TaiMat(sanhMay) + " (sảnh nhỏ trước cửa thang máy có cửa sang phòng: vùng riêng; giếng không vùng).");
                        if (oCua > 0) ed.WriteMessage("\n[TKPCCC] o_nho_qua_cua=" + oCua + " (ô nhỏ chỉ thông với phòng qua ô cửa có cánh: vùng riêng, không gộp).");
                        if (gopSanh + gopNho > 0) ed.WriteMessage("\n[TKPCCC] gop_sanh=" + gopSanh + " gop_o_nho=" + gopNho
                            + " (sảnh nhỏ trước WC, ô giao, đoạn hành lang chỉ ngăn bằng khe hở: gộp vào phòng / hành lang kề).");
                        // Người dùng 28/11: quét nhiều tầng thì ô X xét theo cột lỗ (tầng cao nhất có X mới có vùng; ô cỡ giếng trên phòng có cửa = lỗ thông tầng).
                        List<string> ghiX = new List<string>();
                        Dictionary<string, int> soGhep = new Dictionary<string, int>();
                        PhanTangX(pt, mat, nhanThem, oX, m, xKhong, xVung, xMoThem, ghiX, v.he == "BC" ? nhanThem.RamDoc : new List<List<Point2d>>(), doiTang, xDinh, soGhep, xTren, tangX);
                        KiemGhepTren(tuy, soGhep);
                        motTang = ghiX.Count == 0;
                        foreach (string d0 in ghiX) ed.WriteMessage("\n[TKPCCC] " + d0 + " (quét nhiều tầng: tầng cao nhất có X của cột lỗ là vùng riêng (không quét tầng trên nó mà không có thang thì không vùng, xem bo_o_x_lon), tầng dưới không vùng; X ở mọi tầng = giếng).");
                        if (nhanThem.OXNho.Count > 0) ed.WriteMessage("\n[TKPCCC] o_x_net_khuat=" + nhanThem.OXNho.Count + " (ô dấu X nét khuất, hoặc X layer thường đúng 4 góc một mặt kín, cỡ giếng: hộp kỹ thuật, lỗ nhỏ: không rải, khoét khỏi phòng kề).");
                        loaiTru.AddRange(xKhong.Where(o => !oX.Contains(o)));
                        // phòng dính ô X (rộng hơn 1,3 lần ô, vd P.101 + ô thông tầng qua vách 1 nét) giữ lại, khoét ô sau LamGon (KhoetOX)
                        vung = pt.Where(f0 => !MatKhongRai(f0, xKhong.Where(o => Math.Abs(DienTichDaGiac(f0)) <= 1.3 * Math.Abs(DienTichDaGiac(o))).ToList(), gach)).ToList();
                        if (pt.Count > vung.Count) ed.WriteMessage("\n[TKPCCC] bo_phong=" + (pt.Count - vung.Count) + TaiMat(pt.Where(f0 => !vung.Contains(f0))) + " (ô X, gạch chéo).");
                        foreach (List<Point2d> f0 in pt.Where(f0 => !vung.Contains(f0))) GhiBo(tuy, new[] { f0 }, xKhong.Any(o => TrongDaGiac(o, DiemTrongMat(f0))) ? "ô dấu X" : "gạch chéo");
                        // Người dùng 17/11: ngoài đường trục ngoài cùng thì không phân vùng khi chưa được cho phép (bấm điểm trong phòng = cho phép).
                        // Khối cứng: không áp (phong_vung.md khối cứng 8e: karaoke HA1 T1 khung trục nhận sai y 26951..35796, mất hành lang trên + phòng góc).
                        if (khungTruc != null && !tuy.KhoiCung)
                        {
                            double nt = 0.3 / m;
                            Func<Point2d, bool> trongTruc = c => (double.IsNaN(khungTruc[0]) || (c.X >= khungTruc[0] - nt && c.X <= khungTruc[2] + nt))
                                && (double.IsNaN(khungTruc[1]) || (c.Y >= khungTruc[1] - nt && c.Y <= khungTruc[3] + nt));
                            List<List<Point2d>> truoc = vung;
                            // Người dùng 25/11 (Karaoke 123 tầng 1 + 2 quét một lần: khung trục chỉ nhận ở tầng 1, 16 phòng tầng 2 bị bỏ như ngoài trục): có ≥ 2 tên
                            // mặt bằng khác số tầng thì cụm phòng (hộp bao cách ≤ 2 m) không có phòng nào trong khung trục là mặt bằng tầng khác: không xét ngoài trục
                            // (cụm nhỏ = hình chi tiết vẫn qua CumChinh bên dưới).
                            HashSet<int> cumTruc = null;
                            int[] cumP = null;
                            if (nhanThem.TenTang.Select(t0 => t0.Value).Distinct().Count() >= 2)
                            {
                                cumP = CumPhong(vung, 2 / m);
                                cumTruc = new HashSet<int>(Enumerable.Range(0, vung.Count).Where(i => trongTruc(DiemTrongMat(vung[i]))).Select(i => cumP[i]));
                            }
                            // L8 (người dùng duyệt 20/11): phòng có chữ tên phòng ("VĂN PHÒNG"...) nằm ngoài trục vẫn giữ (2 văn phòng ở góc ngoài khối xưởng bị bỏ sót).
                            vung = vung.Where((f0, i) => trongTruc(DiemTrongMat(f0)) || coTenL8(f0) || (cumTruc != null && !cumTruc.Contains(cumP[i]))).ToList();
                            if (vung.Count < truoc.Count) ed.WriteMessage("\n[TKPCCC] bo_ngoai_truc=" + (truoc.Count - vung.Count) + TaiMat(truoc.Where(f0 => !vung.Contains(f0))) + " (phòng ngoài đường trục ngoài cùng: không phân vùng; cần rải thì bấm điểm trong phòng đó).");
                            GhiBo(tuy, truoc.Where(f0 => !vung.Contains(f0)), "ngoài đường trục");
                        }
                        // Mọi phòng thật (kể cả WC, thang sắp bỏ) để xét "bên kia mép có phòng không" (hành lang bên); mặt ngoài trục (lam, mái đua) không tính.
                        List<List<Point2d>> phongDu = vung.ToList();
                        // Người dùng dặn 16/11: đầu báo không đặt trong lõi thang máy, buồng thang, WC (phòng ≤ 60 m² chứa dấu hiệu GomKhu).
                        // shortcut: nhận theo tên block, layer, chữ phòng; bản vẽ không có các dấu hiệu đó thì vẫn rải: bấm điểm từng phòng.
                        // Review 01/12 + phiên chính quyết 01/12 02:45: lọc WC áp cho BÁO CHÁY và SPRINKLER (chốt B 22:05 "WC không vùng, không đầu báo / đầu phun";
                        // sprinkler chỉ xét dấu hiệu WC, lõi thang máy / buồng thang giữ như cũ); tam cấp ngoài nhà + sân lộ thiên bỏ cho MỌI hệ (ngoài trời, không trần);
                        // sảnh thang, chữ khu L5, hiên, hành lang bên, thang hở chỉ khi rải báo cháy (sprinkler: chờ người dùng chốt, QCVN 10:2025 1.5.11).
                        bool heBc = v.he == "BC", locWc = heBc || v.he == "SPR";
                        List<Point2d> khuXet = heBc ? khuKhong : nhanThem.KhuWc;
                        {
                            // Người dùng 23/11 (trường học khung 6, WC học sinh 79–80 m²): phòng có CHỮ WC / VỆ SINH / TOILET bỏ tới 150 m² (chữ thắng ngưỡng 60 m²).
                            List<List<Point2d>> boKhu = !locWc ? new List<List<Point2d>>() : vung.Where(f0 => (DienTichDaGiac(f0) * m * m <= 60 && khuXet.Any(p => TrongDaGiac(f0, p)))
                                || (DienTichDaGiac(f0) * m * m <= 150 && nhanThem.KhuChu.Any(p => TrongDaGiac(f0, p)))).ToList();
                            // 30/11 (khung 7 tầng 1: vách WC / phòng ngủ trên layer nét thấy không thành tường, cả căn 25–63 m² một mặt chứa chữ WC + "CĂN TM-xx"):
                            // mặt > 15 m² còn chữ tên phòng / tên căn (tâm hộp chữ, không phải chữ khu) là phòng nuốt WC: không bỏ cả mặt. Dựng lại mặt đó bằng
                            // tường + vách hai nét layer thường (TachVachHai, chỉ trong mặt này); tách được thì mặt con có dấu hiệu WC bỏ, còn lại là vùng.
                            Func<List<Point2d>, bool> laKhu = f0 => (DienTichDaGiac(f0) * m * m <= 60 && khuXet.Any(p => TrongDaGiac(f0, p)))
                                || (DienTichDaGiac(f0) * m * m <= 150 && nhanThem.KhuChu.Any(p => TrongDaGiac(f0, p)));
                            // Số phòng chỉ tính là tên khi mặt không có dấu hiệu WC nào ngoài chữ P.WC, F.WC: nhà đánh số phòng ghi cả "107 / WC NAM" (27/12).
                            Func<List<Point2d>, bool> wcCu = w0 => nhanThem.KhuWc.Any(p => TrongDaGiac(w0, p) && !nhanThem.KhuWcMoi.Contains(p));
                            Func<List<Point2d>, bool> nuotWc = f0 => Math.Abs(DienTichDaGiac(f0)) * m * m > 15
                                && (nhanThem.TenPhong.Concat(nhanThem.TenCan).Any(p => TrongDaGiac(f0, p) && !nhanThem.ChuLaKhu.Contains(p)) || nhanThem.SoPhong.Any(p => TrongDaGiac(f0, p)) && !wcCu(f0));
                            List<List<Point2d>> giuWc = new List<List<Point2d>>();
                            int tachVach = 0, tachKhongTen = 0, gopGian = 0;
                            HashSet<List<Point2d>> conTach = new HashSet<List<Point2d>>(); // phòng con của căn hộ vừa tách: không bỏ như mặt con khối WC
                            // NGƯỜI DÙNG 30/11 22:05 (câu B, khung 7 tầng 1 TM-04): nửa căn 31,1 m² gồm phòng ngủ + khách + sảnh + WC vách hai nét, KHÔNG có chữ tên
                            // căn trong mặt (chữ "CĂN TM-04" ở nửa kia) nên trước bỏ cả mặt như WC. Mặt 15–60 m² có dấu hiệu WC mà không tên cũng thử dựng lại;
                            // chỉ nhận khi phần WC (mặt con có dấu hiệu WC) ≤ 30 % mặt (khối WC nhiều buồng xí giữ bỏ như cũ).
                            Func<List<Point2d>, double> dtM = f0 => Math.Abs(DienTichDaGiac(f0)) * m * m;
                            Func<List<Point2d>, bool> dauWcCon = g0 => laKhu(g0) || nhanThem.HinhWc.Any(p => TrongDaGiac(g0, p.Key));
                            // Cả mặt > 15 m² chứa thiết bị WC nhận theo hình (không chữ WC, không nằm trong boKhu) cũng thử dựng lại; không tách được thì như cũ
                            // (bo_wc_hinh / wc_hinh_phong_lon bên dưới).
                            // Mặt 60–150 m² chỉ có chữ P.WC, F.WC mà thấy thiết bị: trước 27/12 (chưa nhận chữ đó) vẫn thử tách, giữ như vậy.
                            List<List<Point2d>> thuTach = boKhu.Where(f0 => nuotWc(f0) || (dtM(f0) > 15 && (dtM(f0) <= 60 || !wcCu(f0) && nhanThem.HinhWc.Any(p => TrongDaGiac(f0, p.Key))))).ToList();
                            HashSet<List<Point2d>> laBoKhu = new HashSet<List<Point2d>>(thuTach);
                            if (locWc) thuTach.AddRange(vung.Where(f0 => !boKhu.Contains(f0) && dtM(f0) > 15 && dtM(f0) <= 150 && nhanThem.HinhWc.Any(p => TrongDaGiac(f0, p.Key))));
                            // Sửa vòng 1 (soát 01/12 S4, khung 7 T1 căn TM-10 27,93 m²): căn hộ (chữ "CĂN ...") có WC vách hai nét + cửa nhưng WC KHÔNG chữ, không thiết bị
                            // thì trước không dựng lại, WC nằm trong vùng căn. NGUYÊN TẮC GIAN PHÒNG: vách + cửa là ranh phòng ⇒ mặt căn hộ cũng dựng lại bằng vách hai nét.
                            if (locWc) thuTach.AddRange(vung.Where(f0 => !thuTach.Contains(f0) && !boKhu.Contains(f0) && dtM(f0) > 15 && dtM(f0) <= 150
                                && nhanThem.TenCan.Any(p => TrongDaGiac(f0, p) && !nhanThem.ChuLaKhu.Contains(p))));
                            // 24/12 (Hoàng Yến tầng 1, hành lang + sảnh 311,7 m²): tường dựng từ hatch, vách WC 50 mm hai nét nằm trên layer "YQ_DIM" (tên có DIM) nên mặt lớn nuốt hai WC có chữ. Mặt > 150 m²
                            // chỉ tách phòng WC: phần còn lại phải vẫn là một mặt, đủ diện tích (không xé hành lang, xưởng theo vách hai nét khác).
                            Func<List<Point2d>, List<List<Point2d>>, bool> chiTachWc = (f0, con) => con.Count(g0 => !dauWcCon(g0)) == 1 && con.Sum(dtM) >= 0.9 * dtM(f0);
                            if (locWc) thuTach.AddRange(vung.Where(f0 => dtM(f0) > 150 && nhanThem.KhuChu.Any(p => TrongDaGiac(f0, p))));
                            foreach (List<Point2d> f0 in thuTach)
                            {
                                bool coTen = nuotWc(f0), tuKhu = laBoKhu.Contains(f0);
                                int gop;
                                List<List<Point2d>> con = TachVachHai(f0, nhanThem, m, out gop, dtM(f0) > 150);
                                if (dtM(f0) > 150 && !chiTachWc(f0, con)) continue;
                                if ((!coTen || !tuKhu) && (con.Count == 0 || con.Where(dauWcCon).Sum(dtM) > 0.3 * dtM(f0) || con.All(dauWcCon))) continue;
                                boKhu.Remove(f0);
                                if (con.Count == 0) { giuWc.Add(f0); continue; }
                                tachVach++;
                                if (!coTen) tachKhongTen++;
                                gopGian += gop;
                                int i0 = vung.IndexOf(f0);
                                vung.RemoveAt(i0);
                                vung.InsertRange(i0, con);
                                conTach.UnionWith(con);
                                foreach (List<Point2d> g0 in con.Where(laKhu)) (nuotWc(g0) ? giuWc : boKhu).Add(g0);
                            }
                            if (giuWc.Count > 0) ed.WriteMessage("\n[TKPCCC] giu_mat_nuot_wc=" + giuWc.Count + " m2=" + string.Join(",", giuWc.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                                + " (mặt có chữ WC còn chữ tên phòng / căn khác: vách WC không dựng được, giữ vùng cả mặt; xem lại vách WC).");
                            // giữ chỉ nhờ chữ số: cũng có khi là WC công cộng đánh số (107 / F.WC)
                            Func<List<Point2d>, bool> tenThat = f0 => nhanThem.TenPhong.Concat(nhanThem.TenCan).Any(p => TrongDaGiac(f0, p) && !nhanThem.ChuLaKhu.Contains(p) && !nhanThem.SoPhong.Contains(p));
                            soatBo.AddRange(giuWc.Where(f0 => !tenThat(f0)).Select(f0 => ChoSoat(f0, m) + SOAT_SO_WC));
                            if (tachVach > 0) ed.WriteMessage("\n[TKPCCC] tach_vach_hai_net=" + tachVach + (tachKhongTen > 0 ? " khong_ten=" + tachKhongTen : "") + (gopGian > 0 ? " gop_gian_phong=" + gopGian : "")
                                + " (mặt nuốt WC dựng lại bằng vách hai nét layer thường: WC bỏ, phòng còn lại là vùng; chỗ không tường / vách / cửa không tách vùng).");
                            Func<List<Point2d>, List<Point2d>, bool> keNhau = (a, b) => a.Any(p => CachVien(b, p) <= 0.6 / m) || b.Any(p => CachVien(a, p) <= 0.6 / m);
                            Func<List<Point2d>, List<Point2d[]>> cuaCua = f0 => nhanThem.Cua.Where(h => { Point2d c = h[0] + (h[1] - h[0]) * 0.5; return TrongDaGiac(f0, c) || CachVien(f0, c) <= 1 / m; }).ToList(); // ký hiệu cửa của mặt f0
                            // số cửa: block cửa vào danh sách hai lần (hộp block, hộp cung), cửa hai cánh có hai cung: tâm cách nhau dưới 1,2 m là một
                            Func<List<Point2d>, int> soCua = f0 => cuaCua(f0).Select(h => h[0] + (h[1] - h[0]) * 0.5).Aggregate(new List<Point2d>(), (l, c) => { if (l.All(p => p.GetDistanceTo(c) > 1.2 / m)) l.Add(c); return l; }).Count;
                            Func<List<Point2d>, string, bool> coChu = (f0, mauChu) => nhanThem.ChuTho.Any(c => TrongDaGiac(f0, c.Key) && RX.Regex.IsMatch(ChuanTen(c.Value), mauChu));
                            // Giếng nhận theo chữ. Sảnh chỉ ghi "THANG MÁY" thì kề ô X của giếng mà trong mặt không có X (26/12).
                            List<List<Point2d>> oGieng = oX.Concat(nhanThem.OXNho).ToList(); // dấu X của giếng vẽ trên layer thường vào OXNho
                            Func<List<Point2d>, bool> laGieng = f0 => coChu(f0, "THANGMAY|LIFT|ELEVATOR") && !coChu(f0, "SANH|HANHLANG") && (oGieng.Any(x => TrongDaGiac(f0, TamO(x))) || !oGieng.Any(x => keNhau(f0, x)));
                            // 26/12, theo luật người dùng 05/12 "Thang hở giữa sảnh ⇒ trừ phần bậc" và 21/11 "hành lang nhiều cửa phòng: rải": mặt chỉ có dấu hiệu thang mà là hành lang (chữ HÀNH LANG, hoặc trên 30 m² hay có nét bậc mà có cửa mở vào từ 3 phòng khác nhau)
                            // thì giữ, phần bậc khoét sau như mặt trên 60 m². Không có chữ HÀNH LANG, ghi THANG BỘ mà không thấy nét bậc để khoét: chỉ còn chữ để tin, bỏ như cũ.
                            Func<List<Point2d>, bool> thayBac = f0 => nhanThem.ThangBo.Any(h => new[] { 0.25, 0.5, 0.75 }.Any(ti => TrongDaGiac(f0, h[0] + (h[1] - h[0]) * ti)));
                            List<List<Point2d>> gieng = oGieng.Concat(boKhu.Where(laGieng)).ToList();
                            // số phòng khác nhau bên kia cửa của chính mặt: tâm ký hiệu chiếu vào giữa một cạnh biên, chỗ đó không có nét tường (ô cửa), dò ra ngoài qua bề dày tường.
                            // Ngoài nhà, giếng, ô dưới ngưỡng PhongThat mà không phải WC (hộp kỹ thuật, chiếu nghỉ bị cắt rời) không là phòng; cửa sổ nhìn ra ngoài nhà, ký hiệu tên cửa không thêm phòng nào. WC có đếm: WC dưới ngưỡng PhongThat đã rời vung từ trước thì lấy lại từ mat. Hộp kỹ thuật nông, lưng sát phòng khác thì điểm dò xuyên qua, đếm nhầm phòng sau.
                            Func<List<Point2d>, bool> laWc = f0 => nhanThem.KhuWc.Concat(nhanThem.HinhWc.Select(p => p.Key)).Any(p => TrongDaGiac(f0, p));
                            List<List<Point2d>> xetPhong = vung.Concat(mat.Where(g => laWc(g) && !vung.Any(x => TrongDaGiac(x, DiemTrongMat(g)) || TrongDaGiac(g, DiemTrongMat(x))))).ToList(); // mặt chứa một vùng là mặt bao nhà, sân trong tường rào, không phải WC
                            Func<List<Point2d>, Point2d[], IEnumerable<Point2d[]>> oCuaO = (f0, h) => f0.Select((a, ti) => // { chân cửa trên biên, điểm ngoài biên 1 m }
                            {
                                Point2d c = h[0] + (h[1] - h[0]) * 0.5;
                                Vector2d vc = f0[(ti + 1) % f0.Count] - a;
                                double t = (c - a).DotProduct(vc) / vc.LengthSqrd;
                                Point2d q = a + vc * t;
                                if (!(t > 0 && t < 1) || q.GetDistanceTo(c) > 0.75 / m || nhanThem.Doan.Any(nt => CachDoan(nt, q) <= 0.03 / m)) return null;
                                return new[] { q, q + new Vector2d(vc.Y, -vc.X).GetNormal() / m }; // mặt ngược chiều kim đồng hồ: phía ngoài ở bên phải cạnh
                            }).Where(q => q != null);
                            Func<List<Point2d>, List<List<Point2d>>> phongKe = f0 => cuaCua(f0).SelectMany(h => oCuaO(f0, h).Select(q =>
                                new[] { 0.05, 0.15, 0.25, 0.35, 0.5 }.Select(d => q[0] + (q[1] - q[0]) * d).Where(p => !gieng.Any(o => TrongDaGiac(o, p))).Select(p => MatNhoNhat(xetPhong, p)).FirstOrDefault(g => g != null && g != f0)
                            )).Where(g => g != null && (dauWcCon(g) || PhongThat(new List<List<Point2d>> { g }, m).Count > 0)).Distinct().ToList();
                            // Cửa sang hành lang (có chữ) và chưa tới ba phòng khác thì mặt này là buồng thang cạnh hành lang: bỏ cả buồng (05/12), nhưng hai bằng chứng trái nhau nên phải có dấu soát. Có chữ SẢNH, TIẾP TÂN thì giữ dù mấy phòng (21/11).
                            Func<List<Point2d>, bool> chuHl = f0 => nhanThem.ChuHanhLang.Any(p => TrongDaGiac(f0, p));
                            giuThang = boKhu.Where(f0 =>
                            {
                                if (laWc(f0) || laGieng(f0) || nenKhoiRai != null && LaBuongThang(f0, nenKhoiRai.Bac, m, false)) return false;
                                if (chuHl(f0)) return true;
                                if (!thayBac(f0) && (dtM(f0) <= 30 || coChu(f0, "THANGBO|STAIR"))) return false;
                                if (nhanThem.Sanh.Any(p => TrongDaGiac(f0, p))) return true;
                                List<List<Point2d>> ke = phongKe(f0);
                                if (ke.Count < 3) return false;
                                if (ke.Any(chuHl) && ke.Count(g => !chuHl(g)) < 3) { soatBo.Add(ChoSoat(f0, m) + " khu thang bỏ vì cạnh hành lang: là hành lang thì bấm vùng"); return false; }
                                return true;
                            }).ToList();
                            boKhu = boKhu.Except(giuThang).ToList();
                            List<List<Point2d>> sanhBo = boKhu.Where(f0 => coChu(f0, "THANGMAY|LIFT|ELEVATOR") && !coChu(f0, "THANGBO|STAIR") && !laGieng(f0) && !laWc(f0)).ToList(); // sảnh thang máy đã bỏ, xét nhập vào hành lang ở cuối
                            List<List<Point2d>> wc = boKhu.Where(f0 => nhanThem.KhuWc.Any(p => TrongDaGiac(f0, p))).ToList();
                            vung = vung.Where(f0 => !boKhu.Contains(f0)).ToList();
                            if (boKhu.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_khu_khong_bao=" + boKhu.Count + " m2="
                                + string.Join(",", boKhu.Select(f0 => Math.Round(DienTichDaGiac(f0) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                                + TaiMat(boKhu) + " (lõi thang máy, buồng thang, WC: không đặt đầu báo; cần rải thì bấm điểm trong phòng đó).");
                            GhiBo(tuy, wc, "WC");
                            // mặt chỉ mang chữ P.WC, F.WC, TẮM (trước 27/12 vẫn là vùng): phòng trọ có vách WC không khép được thì cả phòng bỏ theo, không được im lặng. WC nam, nữ (F, NAM, NU) tới 30 m² mà một cửa thì là WC thật; M.WC có khi là WC của phòng ngủ chính
                            soatBo.AddRange(wc.Where(w0 => dtM(w0) > 8 && (soCua(w0) >= 2 || dtM(w0) > 30 || coChu(w0, "^([MPT]WC|(P|PHONG|NHA|KHU)?TAM)")) && !wcCu(w0) && (dtM(w0) > 60 || !nhanThem.HinhWc.Any(p => TrongDaGiac(w0, p.Key)))).Select(w0 => ChoSoat(w0, m) + " bỏ vì chữ WC: gồm cả phòng thì bấm vùng"));
                            GhiBo(tuy, boKhu.Except(wc), "thang máy, buồng thang");
                            // shortcut: giếng, buồng thang bộ nhận theo chữ mà không có chữ SẢNH, HÀNH LANG
                            tuy.Gieng = boKhu.Except(wc).Where(laGieng).ToList();
                            tuy.BuongChu = boKhu.Except(wc).Where(f0 => coChu(f0, "THANGBO|STAIR") && !coChu(f0, "SANH|HANHLANG")).ToList();
                            // NGƯỜI DÙNG 30/11 (ảnh mẫu 3 thiết bị, "phán đoán NGAY và LUÔN là WC"): phòng chứa lavabo / tiểu nam / bồn cầu nhận theo HÌNH
                            // (ThietBiWc.cs, block hay nét nổ rời, layer bất kỳ) là WC: không vùng, mọi cỡ phòng, cả phòng có chữ tên ("P.xxx").
                            // shortcut: trần WC_HINH_MAX_M2 như chữ WC (phòng lớn hơn chứa thiết bị là dựng sai, thiếu vách WC): giữ vùng, in wc_hinh_phong_lon=.
                            // Soát bằng mắt: biến môi trường TKPCCC_GO_WC (bất kỳ) in vị trí từng thiết bị nhận được (dòng GO_WC loại@x,y).
                            if (Environment.GetEnvironmentVariable("TKPCCC_GO_WC") != null) ed.WriteMessage("\n[TKPCCC] GO_WC " + string.Join(" ", nhanThem.HinhWc.Select(p => p.Value + "@" + Math.Round(p.Key.X) + "," + Math.Round(p.Key.Y))));
                            List<List<Point2d>> wcHinh = !locWc ? new List<List<Point2d>>() : vung.Where(f0 => nhanThem.HinhWc.Any(p => TrongDaGiac(f0, p.Key)) && !giuWc.Contains(f0)).ToList();
                            List<List<Point2d>> wcLon = wcHinh.Where(f0 => Math.Abs(DienTichDaGiac(f0)) * m * m > WC_HINH_MAX_M2).ToList();
                            // Review 01/12: phòng có chữ BẾP / PANTRY / KITCHEN mà chỉ có "lavabo" (không bồn cầu, tiểu) là CHẬU BẾP (bo góc lớn / tròn có lỗ thoát
                            // giống lavabo): giữ vùng (bếp cần đầu báo nhiệt), in wc_hinh_nghi= (phong_vung.md: chậu bếp không phải thiết bị WC).
                            List<List<Point2d>> wcBep = wcHinh.Where(f0 => nhanThem.ChuBep.Any(p => TrongDaGiac(f0, p))
                                && nhanThem.HinhWc.Where(p => TrongDaGiac(f0, p.Key)).All(p => p.Value == "lavabo")).ToList();
                            if (wcBep.Count > 0) ed.WriteMessage("\n[TKPCCC] wc_hinh_nghi=" + wcBep.Count + " m2=" + string.Join(",", wcBep.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                                + " (phòng có chữ BẾP chỉ có chậu giống lavabo = chậu bếp: giữ vùng; đúng là WC thì xoá vùng đó).");
                            wcHinh = wcHinh.Where(f0 => !wcLon.Contains(f0) && !wcBep.Contains(f0)).ToList();
                            if (wcHinh.Count > 0)
                            {
                                vung = vung.Where(f0 => !wcHinh.Contains(f0)).ToList();
                                ed.WriteMessage("\n[TKPCCC] bo_wc_hinh=" + wcHinh.Count + " m2=" + string.Join(",", wcHinh.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                                    + " tb=" + string.Join(",", nhanThem.HinhWc.Where(p => wcHinh.Any(f0 => TrongDaGiac(f0, p.Key))).GroupBy(p => p.Value).OrderBy(g => g.Key).Select(g => g.Key + ":" + g.Count()))
                                    + TaiMat(wcHinh) + " (phòng có lavabo / tiểu nam / bồn cầu nhận theo hình = WC: không đặt đầu báo; cần rải thì bấm điểm trong phòng đó).");
                                GhiBo(tuy, wcHinh, "WC");
                                // Ghế ô tô, ghế hội trường cùng dáng bồn cầu thì cả gara, hội trường mất vùng (soát 27/12): không có chữ, block WC mà phòng có tên riêng, trên 18 m², hoặc trên 5 m² mỗi thiết bị thì không được im lặng
                                soatBo.AddRange(wcHinh.Where(f0 => dtM(f0) > 8 && !nhanThem.KhuWc.Any(p => TrongDaGiac(f0, p)) && (tenThat(f0) || dtM(f0) > 18 || dtM(f0) > 5 * nhanThem.HinhWc.Count(p => TrongDaGiac(f0, p.Key))))
                                    .Select(f0 => ChoSoat(f0, m) + " bỏ vì hình giống thiết bị WC: không phải WC thì bấm vùng"));
                            }
                            if (wcLon.Count > 0) ed.WriteMessage("\n[TKPCCC] wc_hinh_phong_lon=" + wcLon.Count + " m2=" + string.Join(",", wcLon.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                                + " (phòng > " + WC_HINH_MAX_M2.ToString(CultureInfo.InvariantCulture) + " m2 chứa thiết bị WC: giữ vùng, xem có thiếu vách WC không).");
                            // Giếng thang máy vẽ cabin bằng nét, không dấu X, không chữ (chung cư 27/12, mỗi tầng một vùng 4 m² trong giếng; người dùng 16/11: giếng không vùng). Không vào oX: oX làm mất sảnh, hành lang nhỏ kề giếng.
                            // Phòng có tên, hoặc có cửa có cánh của chính nó (hộp ký hiệu ≥ 0,4 m cả hai chiều; cửa thang máy là cửa lùa) thì giữ: hình trần giật cấp, bệ máy cũng là hai vòng lồng nhau.
                            // Trước lưới bo_wc_thiet_bi để giếng không bị ghi là WC (kéo phòng cạnh nó đi theo).
                            Dictionary<List<Point2d>, int> giengCabin = !heBc ? new Dictionary<List<Point2d>, int>() : vung.Where(f0 => !nhanThem.TenPhong.Concat(nhanThem.TenCan).Concat(nhanThem.Sanh).Concat(nhanThem.ChuBep).Concat(nhanThem.ChuHanhLang).Any(p => TrongDaGiac(f0, p))
                                && !nhanThem.TenHop.Any(h => chuDe(h.Key, f0))).ToDictionary(f0 => f0, f0 => DauCabin(f0, nhanThem.NetCabin, nhanThem.Doan, m)).Where(x => x.Value > 0
                                && !cuaCua(x.Key).Any(h => Math.Min(h[1].X - h[0].X, h[1].Y - h[0].Y) >= 0.4 / m && oCuaO(x.Key, h).Any())).ToDictionary(x => x.Key, x => x.Value);
                            // Đủ ba dấu hiệu (vách hai nét, đối trọng, ray) mới bỏ. Một, hai dấu: giữ vùng, chỉ nhắc soát, vì bỏ nhầm phòng thật nặng hơn thừa một vùng trong giếng.
                            soatBo.AddRange(giengCabin.Where(x => x.Value < 3).Select(x => ChoSoat(x.Key, m) + " có nét giống cabin thang máy: là giếng thì xoá vùng"));
                            giengCabin = giengCabin.Where(x => x.Value >= 3).ToDictionary(x => x.Key, x => x.Value);
                            if (giengCabin.Count > 0)
                            {
                                vung = vung.Where(f0 => !giengCabin.ContainsKey(f0)).ToList();
                                ed.WriteMessage("\n[TKPCCC] bo_gieng_cabin=" + giengCabin.Count + " m2=" + string.Join(",", giengCabin.Keys.Select(f0 => Math.Round(dtM(f0), 1).ToString(CultureInfo.InvariantCulture))) 
                                    + TaiMat(giengCabin.Keys) + " (cabin thang máy vẽ bằng nét choán hết phòng = giếng thang máy: không đặt đầu báo; cần rải thì bấm điểm trong phòng đó).");
                                GhiBo(tuy, giengCabin.Keys, "thang máy, buồng thang");
                                tuy.Gieng.AddRange(giengCabin.Keys);
                                boSanhBo.AddRange(giengCabin.Keys); // không in lại ở sanh_thang_bo_vun: giếng sát thang bộ không phải sảnh bị cắt vụn
                            }
                            // Người dùng 26/11 bỏ ô nhỏ ≤ 5 m² không chữ, cửa chỉ mở vào phòng khác như WC riêng (`bo_wc_trong_phong`). NGƯỜI DÙNG CHỐT 30/11 (THAY):
                            // phòng trống nhỏ có cửa mở vào phòng khác VẪN KHOANH; chỉ bỏ ô có chữ WC / VỆ SINH / TOILET (bo_khu_khong_bao) hoặc thiết bị WC
                            // (block: bo_khu_khong_bao; nét rời: bo_wc_thiet_bi dưới). Bỏ luật ô trống.
                            // Người dùng 26/11 chiều ("phòng rất nhỏ, hoặc ghi chữ WC, hoặc có thiết bị WC trong đó thì coi là WC"): chữ / block thiết bị đã bỏ ở
                            // bo_khu_khong_bao (rất nhỏ không chữ: không còn bỏ, người dùng chốt 30/11); còn thiết bị WC vẽ nét nổ rời (bồn cầu, lavabo, tiểu: hình kín 0,25–0,9 m, GomVatDung)
                            // trong phòng ≤ 8 m², không chữ tên phòng: bỏ. shortcut: phòng nhỏ có đồ vật kín cỡ đó (ghế, tủ nhỏ) cũng bị bỏ: bấm điểm để rải.
                            // Hốc mở rộng từ 1,2 m, không cửa, thẳng ra hành lang (sảnh thang máy, hốc ghế chờ) không phải WC: đồ kín trong đó là thùng rác, ghế, chậu cây (29/12). Khối cứng mới biết ô mở có cửa hay không.
                            Func<List<Point2d>, bool> hocMo = f0 => nenKhoiRai != null && vung.Any(g => g != f0 && (LaHanhLangKhoi(nenKhoiRai, g) || HinhHanhLang(g, m)) && OMoGiua(nenKhoiRai, f0, g).Any(q => q[1].GetDistanceTo(q[2]) * m >= 1.2));
                            List<List<Point2d>> wcTb = !locWc ? new List<List<Point2d>>() : vung.Where(f0 => Math.Abs(DienTichDaGiac(f0)) * m * m <= 8 && !nhanThem.TenPhong.Any(p => TrongDaGiac(f0, p)) && !nhanThem.TenHop.Any(h => chuDe(h.Key, f0))
                                && nhanThem.VatDung.Any(p => TrongDaGiac(f0, p)) && !hocMo(f0)).ToList();
                            if (wcTb.Count > 0)
                            {
                                vung = vung.Where(f0 => !wcTb.Contains(f0)).ToList();
                                ed.WriteMessage("\n[TKPCCC] bo_wc_thiet_bi=" + wcTb.Count + " m2=" + string.Join(",", wcTb.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                                    + TaiMat(wcTb) + " (phòng nhỏ có thiết bị vệ sinh vẽ nét rời = WC: không đặt đầu báo; cần rải thì bấm điểm trong phòng đó).");
                                GhiBo(tuy, wcTb, "WC");
                            }
                            // Người dùng 16/11 + 17/11 (vẽ lại vùng tầng 8 KOCHAM): sảnh thang máy không đặt đầu báo. Bản vẽ không ghi chữ "SẢNH": nhận là phòng
                            // ≤ 30 m² sát giếng thang (ô có dấu X, cách ≤ 0,6 m = bề dày vách). shortcut: ô X cũng là lỗ thông tầng, phòng nhỏ sát lỗ thông tầng bị bỏ theo.
                            // Người dùng 21/11 (căn hộ 441: mẫu CÓ đầu báo ở sảnh trước thang máy): chỉ bỏ sảnh thang trong BUỒNG ĐỆM (≤ 2 ký hiệu cửa có tâm
                            // trong phòng hoặc cách biên ≤ 1 m) hoặc trong BUỒNG THANG (phòng chứa tâm hộp thang bộ). Sảnh tiếp tân, hành lang nhiều cửa phòng: rải.
                            // Người dùng 21/11 (nhắc lại): phòng có chữ SẢNH (không kèm THANG), TIẾP TÂN, LỄ TÂN là sảnh chung: luôn rải.
                            Func<List<Point2d>, bool> buongThang = f0 => nhanThem.ThangBo.Any(h => TrongDaGiac(f0, new Point2d((h[0].X + h[1].X) / 2, (h[0].Y + h[1].Y) / 2)));
                            List<List<Point2d>> sanh = !heBc ? new List<List<Point2d>>() : vung.Where(f0 => !sanhThang.Contains(f0) && !sanhMay.Contains(f0) && DienTichDaGiac(f0) * m * m <= 30 && oX.Any(x => keNhau(f0, x))
                                && !nhanThem.Sanh.Any(p => TrongDaGiac(f0, p))
                                && (cuaCua(f0).Count <= 2 || buongThang(f0))).ToList();
                            vung = vung.Where(f0 => !sanh.Contains(f0)).ToList();
                            sanhBo.AddRange(sanh);
                            List<List<Point2d>> truocLoc = vung;
                            if (sanh.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_sanh_thang=" + sanh.Count + " m2="
                                + string.Join(",", sanh.Select(f0 => Math.Round(DienTichDaGiac(f0) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                                + TaiMat(sanh) + " (phòng nhỏ sát giếng thang máy = sảnh thang: không đặt đầu báo; cần rải thì bấm điểm trong phòng đó).");
                            GhiBo(tuy, sanh, "sảnh thang máy");
                            // L5 (người dùng duyệt 19/11, xưởng Quyết Thắng): khu có chữ MÁI CHE, KHÔNG CÓ CÔNG NĂNG, SÂN, HIỆN HỮU, PHÒNG BƠM không đặt đầu báo.
                            // shortcut: chỉ bỏ phòng ≤ 500 m² chứa tâm chữ; phòng lớn hơn (chữ rơi vào xưởng vì mái che không có tường ngăn) chỉ báo, người dùng vẽ PCCC_VUNG tách ra.
                            List<string> ghiKhuTen = new List<string>();
                            foreach (List<Point2d> fk in heBc ? vung : new List<List<Point2d>>())
                            {
                                string[] loaiKhu = nhanThem.KhuTen.Where(kv => TrongDaGiac(fk, kv.Key)).Select(kv => kv.Value).Distinct().ToArray();
                                if (loaiKhu.Length == 0) continue;
                                double dtKhu = DienTichDaGiac(fk) * m * m, cvKhu = 0;
                                // Review 21/11: luật L5 chỉ nói phòng bơm PCCC ĐỨNG RIÊNG. Phòng bơm thuộc cụm mặt bằng chính (CumChinh, nằm trong nhà, tầng hầm) xét theo
                                // hạng mục: vẫn rải, chỉ báo. Nhà bơm tách rời (Quyết Thắng: nhà bơm 11,4 m² sát bể nước, cụm nhỏ) vẫn bỏ. Cụm tính không kể phòng có chữ khu
                                // khác: mái che 187 m² chưa bỏ nối nhà bơm Quyết Thắng vào xưởng.
                                if (loaiKhu.All(l => l.EndsWith("bơm")))
                                {
                                    int b0, b1;
                                    List<List<Point2d>> xetBom = vung.Where(g0 => g0 == fk || !nhanThem.KhuTen.Any(kv => TrongDaGiac(g0, kv.Key))).ToList();
                                    if (CumChinh(xetBom, 2 / m, out b0, out b1).Contains(fk))
                                    {
                                        ed.WriteMessage("\n[TKPCCC] phong_bom_trong_nha m2=" + Math.Round(dtKhu, 1).ToString(CultureInfo.InvariantCulture)
                                            + " (thuộc khối nhà chính: vẫn rải; phòng bơm đứng riêng không thuộc hạng mục thì xoá đầu báo trong phòng đó).");
                                        continue;
                                    }
                                }
                                for (int i = 0; i < fk.Count; i++) cvKhu += fk[i].GetDistanceTo(fk[(i + 1) % fk.Count]) * m;
                                // Review 20/11 (CHẶN 3): phòng 100–500 m² chỉ bỏ khi là dải (rộng TB 2A/P ≤ 6 m); xưởng nhỏ 15 x 30 m có góc mái che ghi chữ thì vẫn rải.
                                // 27/12: bếp mở suốt ra sân sau, gara mở ra sân trước là một mặt với sân: còn chữ tên khác thì giữ, dấu soát ghi ở bước bỏ theo tên bên dưới
                                if ((dtKhu <= 100 || (dtKhu <= 500 && cvKhu > 0 && 2 * dtKhu / cvKhu <= 6)) && !(loaiKhu.All(l => l == "sân") && coTenKhac(fk)))
                                {
                                    boKhuTen.Add(fk);
                                    // phòng trước, hành lang mở suốt ra sân là một mặt với sân mà không có chữ tên: mất theo sân, không được im lặng
                                    if (loaiKhu.All(l => l == "sân") && (dtKhu > 30 || soCua(fk) >= 2)) soatBo.Add(ChoSoat(fk, m) + " bỏ vì chữ sân: gồm cả phòng, hành lang thì bấm vùng");
                                    GhiBo(tuy, new[] { fk }, string.Join(", ", loaiKhu));
                                    ghiKhuTen.Add(string.Join("+", loaiKhu) + " " + Math.Round(dtKhu, 1).ToString(CultureInfo.InvariantCulture) + " m2");
                                }
                                else ed.WriteMessage("\n[TKPCCC] chu_khu_trong_phong_lon m2=" + Math.Round(dtKhu, 1).ToString(CultureInfo.InvariantCulture) + " (" + string.Join(", ", loaiKhu)
                                    + "): vẫn rải phòng này; khu đó không rải thì vẽ polyline kín " + LAYER_VUNG + " tách ra rồi chọn lại.");
                            }
                            vung = vung.Where(f0 => !boKhuTen.Contains(f0)).ToList();
                            if (boKhuTen.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_khu_ten=" + boKhuTen.Count + TaiMat(boKhuTen) + " (" + string.Join("; ", ghiKhuTen)
                                + ": mái che, sân, hiện hữu, phòng bơm không đặt đầu báo; cần rải thì bấm điểm trong phòng đó).");
                            // L6 (người dùng duyệt 19/11, xưởng Quyết Thắng): hiên = dải hẹp (rộng TB 2A/P ≤ 3 m, ≤ 200 m²) có ≥ 2 cột nằm trong hoặc cách viền ≤ 0,6 m
                            // mà cột đó không thuộc phòng khác (cột trong tường xưởng sát dải xiên có vách thì không tính) -> không đặt đầu báo.
                            // shortcut: chỉ nhận hiên có vẽ cột; hiên chỉ có nét viền mái thì người dùng vẽ PCCC_VUNG tách ra. Chỉ chạy với LoaiTran MaiKeo:
                            // "phòng khác" chỉ là phòng còn lại sau các lượt bỏ, nhà máy nhiều cột (test báo cháy.dwg) có phòng hẹp sát cột mà phòng kề đã bị bỏ.
                            double ganCot = 0.6 / m;
                            Func<List<Point2d>, bool> hep = f0 =>
                            {
                                double a0 = Math.Abs(DienTichDaGiac(f0)) * m * m, p0 = 0;
                                for (int i = 0; i < f0.Count; i++) p0 += f0[i].GetDistanceTo(f0[(i + 1) % f0.Count]) * m;
                                return a0 <= 200 && p0 > 0 && 2 * a0 / p0 <= 3;
                            };
                            List<List<Point2d>> hepDs = loaiTran == 3 && heBc ? vung.Where(hep).ToList() : new List<List<Point2d>>();
                            List<List<Point2d>> phongKhac = vung.Where(f0 => !hepDs.Contains(f0)).ToList();
                            Func<List<Point2d>, Point2d, bool> sat = (f0, c0) => TrongDaGiac(f0, c0) || CachVien(f0, c0) <= ganCot;
                            List<List<Point2d>> hien = hepDs.Where(f0 => nhanThem.Cot.Count(c0 => sat(f0, c0) && !phongKhac.Any(g0 => sat(g0, c0))) >= 2).ToList();
                            // Review 20/11 (CHẶN 2): luật L6 "mép ngoài chỉ có cột, không tường": mép ngoài cũng là tường thì không bỏ, chỉ báo.
                            List<List<Point2d>> hienNghi = hien.Where(f0 => !MepHien(f0, phongKhac, nhanThem.Doan, m)).ToList();
                            if (hienNghi.Count > 0)
                            {
                                hien = hien.Where(f0 => !hienNghi.Contains(f0)).ToList();
                                ed.WriteMessage("\n[TKPCCC] hien_nghi=" + hienNghi.Count + " m2=" + string.Join(",", hienNghi.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                                    + " (dải hẹp có cột nhưng mép ngoài cũng là tường / tường 1 nét: vẫn rải; đúng là hiên thì xoá đầu báo trong dải đó).");
                            }
                            if (hien.Count > 0)
                            {
                                vung = vung.Where(f0 => !hien.Contains(f0)).ToList();
                                ed.WriteMessage("\n[TKPCCC] bo_hien=" + hien.Count + " m2=" + string.Join(",", hien.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                                    + TaiMat(hien) + " (dải hẹp mép ngoài chỉ có cột = hiên: không đặt đầu báo; cần rải thì bấm điểm trong dải đó).");
                                GhiBo(tuy, hien, "hiên");
                            }
                            // Người dùng chốt 30/11 22:05 (tam cấp): mặt mà dải bậc của đường đi bậc ngoài nhà (chấm + mũi tên, chấm ngoài mọi phòng khác) chiếm
                            // ≥ 1/2 = tam cấp: không vùng. Dải hốc không gộp vì là tam cấp (MiengPhong.cs) in chung dòng.
                            List<string> ghiTamCap = mieng.TamCap.Select(a0 => a0.ToString(CultureInfo.InvariantCulture)).ToList();
                            List<List<Point2d>> tamCapV = vung.Where(f0 =>
                            {
                                double a0 = Math.Abs(DienTichDaGiac(f0));
                                if (a0 * m * m > 30) return false;
                                List<List<Point2d>> khac = phongDu.Where(g0 => g0 != f0).ToList();
                                if (TamCapNgoai(nhanThem.Bac, khac).Sum(b0 => PhanTrongBac(f0, b0, m)) < 0.5 * a0) return false;
                                // Review 01/12: "ngoài nhà" = mặt HỞ ra ngoài một đoạn ≥ 0,9 m không tường, không cửa, phía ngoài không phải phòng nào
                                // (tiền sảnh kín 3 tường + cửa ngoài có bậc + chấm vẫn là phòng).
                                return CanhAo(f0, nhanThem, m, (q0, o0) => !khac.Any(g0 => TrongDaGiac(g0, o0))) >= 0.9;
                            }).ToList();
                            if (tamCapV.Count > 0) vung = vung.Where(f0 => !tamCapV.Contains(f0)).ToList();
                            ghiTamCap.AddRange(tamCapV.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 2).ToString(CultureInfo.InvariantCulture)));
                            if (ghiTamCap.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_tam_cap=" + ghiTamCap.Count + " m2=" + string.Join(",", ghiTamCap)
                                + TaiMat(tamCapV) + " (dải bậc có chấm tròn + mũi tên nằm ngoài nhà = tam cấp: không vùng, không gộp vào sảnh / phòng kề; cần rải thì bấm điểm trong dải đó).");
                            GhiBo(tuy, tamCapV, "tam cấp ngoài nhà");
                            // Người dùng chốt 30/11 22:05 (câu A): sân trong giữa mặt bằng (không chữ, bao quanh là hành lang, không cửa) không vùng; xét TRƯỚC hành
                            // lang bên để các dải quanh sân thấy "bên kia không có phòng" (SanTamCap.cs SanTrong).
                            List<string> ghiSan = new List<string>();
                            bool goSan = Environment.GetEnvironmentVariable("TKPCCC_GO_SAN") != null;
                            List<Point2d[]> lanCanSan = new List<Point2d[]>(); // lan can quanh sân (không chạm tường nên LanCan bỏ sót): hành lang bên nhận theo
                            List<List<Point2d>> sauLanCan = new List<List<Point2d>>();
                            List<List<Point2d>> sanTrong = SanTrong(vung, phongDu, nhanThem, m, ghiSan, lanCanSan, goSan, sauLanCan, soatBo, trongChon, coMai);
                            if (goSan) foreach (string g0 in ghiSan.Where(g0 => g0.StartsWith("GO_SAN"))) ed.WriteMessage("\n[TKPCCC] " + g0);
                            // Review 01/12 (mục 12): in hộp từng mặt sân để người dùng duyệt ở bước 1 (lỗ thông tầng CÓ MÁI quên dấu X trông y như sân: luật 23/11 là vùng riêng).
                            if (sanTrong.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_san_trong=" + ghiSan.Count(g0 => !g0.StartsWith("GO_SAN")) + " m2=" + string.Join(",", ghiSan.Where(g0 => !g0.StartsWith("GO_SAN")))
                                + " hop=" + string.Join(";", sanTrong.Select(f0 => string.Join(",", new[] { f0.Min(p => p.X), f0.Min(p => p.Y), f0.Max(p => p.X), f0.Max(p => p.Y) }.Select(x0 => Math.Round(x0).ToString(CultureInfo.InvariantCulture)))))
                                + TaiMat(sanTrong) + " (mặt lớn không chữ giữa mặt bằng, bao quanh là hành lang, không cửa = sân trong lộ thiên: không vùng; là lỗ thông tầng có mái thì vẽ polyline kín " + LAYER_VUNG + " ở đó).");
                            GhiBo(tuy, sanTrong, "sân trong");
                            lanCanSan.AddRange(nhanThem.LanCan);
                            List<List<Point2d>> hlBen = HanhLangBen(vung, phongDu, lanCanSan, nhanThem.Cua, nhanThem.TenPhong, m);
                            hlBen.AddRange(sauLanCan.Where(f0 => vung.Contains(f0) && !hlBen.Contains(f0))); // mảnh không cửa phía nhà lan can sân (SanTrong)
                            // Rải sprinkler: hành lang bên + thang hở giữ vùng (chờ người dùng chốt); khúc hành lang bên sát WC cũng không bỏ như mặt con khối WC
                            // (khung 6: 6,6 / 6,3 m² trước WC từng bị bo_mat_con_wc khi lọc WC mở cho sprinkler).
                            if (!heBc) { conTach.UnionWith(hlBen); hlBen = new List<List<Point2d>>(); }
                            tuy.HLBo = new List<List<Point2d>>(hlBen); tuy.SanBo = new List<List<Point2d>>(sanTrong);
                            if (hlBen.Count > 0)
                            {
                                vung = vung.Where(f0 => !hlBen.Contains(f0)).ToList();
                                ed.WriteMessage("\n[TKPCCC] bo_hanh_lang_ben=" + hlBen.Count + " m2=" + string.Join(",", hlBen.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                                    + TaiMat(hlBen) + " (dải hẹp một mép mở ra sân / ngoài nhà, có lan can, cùng chuỗi hoặc mở ra sân trong vừa bỏ = hành lang bên, QCVN 10 1.5.11: không đặt đầu báo; cần rải thì bấm điểm trong dải đó).");
                                GhiBo(tuy, hlBen, "hành lang bên");
                            }
                            // Người dùng 23/11 + chốt 30/11 22:05: thang hở của hành lang bên (thang + chiếu nghỉ + đoạn hành lang) bỏ; phòng gầm thang có chữ tên
                            // (KHO, P. THIẾT BỊ) là vùng riêng (SanTamCap.cs ThangHo).
                            if (hlBen.Count > 0 && nhanThem.ThangBo.Count > 0)
                            {
                                List<string> boTh = new List<string>(), giuTh = new List<string>();
                                List<List<Point2d>> gamThang = new List<List<Point2d>>();
                                List<List<Point2d>> truocTh = vung;
                                vung = ThangHo(vung, hlBen, nhanThem, m, boTh, giuTh, gamThang);
                                tuy.SanBo.AddRange(truocTh.Where(f0 => !vung.Contains(f0)));
                                conTach.UnionWith(gamThang); // kho gầm thang sát WC giáo viên (khung 6): có tên, không bỏ như mặt con khối WC
                                if (boTh.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_thang_ho=" + boTh.Count + " m2=" + string.Join(",", boTh) + (giuTh.Count > 0 ? " giu_phong_gam_thang=" + giuTh.Count + " m2=" + string.Join(",", giuTh) : "")
                                    + TaiMat(truocTh.Where(f0 => !vung.Contains(f0))) + " (thang hở dính hành lang bên: thang + chiếu nghỉ + hành lang không vùng; phòng dưới gầm thang có chữ tên + tường / cửa riêng là vùng riêng).");
                                GhiBo(tuy, truocTh.Where(f0 => !vung.Contains(f0)), "thang hở");
                            }
                            // Sửa vòng 1 (soát 01/12 S8–S10): ô góc, phần nở, đoạn nối của hành lang bên (thông qua cạnh không tường / cửa) bỏ theo (SanTamCap.cs NoHanhLangBen).
                            List<List<Point2d>> noHl = hlBen.Count > 0 ? NoHanhLangBen(vung, hlBen, phongDu.Except(boKhuTen.Concat(hien).Concat(tamCapV)).ToList(), lanCanSan, nhanThem, m, soatBo) : new List<List<Point2d>>();
                            if (noHl.Count > 0)
                            {
                                vung = vung.Where(f0 => !noHl.Contains(f0)).ToList();
                                tuy.HLBo.AddRange(noHl);
                                ed.WriteMessage("\n[TKPCCC] bo_no_hanh_lang_ben=" + noHl.Count + " m2=" + string.Join(",", noHl.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 2).ToString(CultureInfo.InvariantCulture)))
                                    + TaiMat(noHl) + " (ô góc, phần nở, đoạn nối thông với hành lang bên không qua tường / vách / cửa = cùng khoảng hành lang bên: không đặt đầu báo; cần rải thì bấm điểm trong ô đó).");
                                GhiBo(tuy, noHl, "hành lang bên");
                            }
                            // Người dùng 23/11 (trường học khung 6): mặt con của khối WC (khu rửa tay, khu tiểu, sảnh 7–17 m² tách bởi vách buồng xí) không có chữ,
                            // kề phòng WC vừa bỏ: bỏ theo. Chỉ mặt ≤ 20 m², không chữ tên nào (PHÒNG DỤNG CỤ cạnh WC giữ), không phải dải dài (dài ≤ 3 lần rộng:
                            // hành lang trong nhà sát WC vẫn rải), kề WC (≥ 2 đỉnh cách viền ≤ 0,3 m). Xét sau hành lang bên (dải ngoài cạnh WC đã bỏ ở đó).
                            Func<List<Point2d>, List<Point2d>, bool> keWc = (a0, b0) => a0.Count(p => CachVien(b0, p) <= 0.3 / m) + b0.Count(p => CachVien(a0, p) <= 0.3 / m) >= 2;
                            List<List<Point2d>> conWc = !locWc ? new List<List<Point2d>>() : vung.Where(f0 => DienTichDaGiac(f0) * m * m <= 20 && TiLeDai(f0) <= 3 && !conTach.Contains(f0)
                                && !nhanThem.TenChu.Any(p => TrongDaGiac(f0, p)) && !nhanThem.TenPhong.Any(p => TrongDaGiac(f0, p))
                                && !nhanThem.TenHop.Any(h => chuDe(h.Key, f0)) // mảnh của phòng ngủ có tên bị cắt đôi (Hoàng Gia T3 16,5; 22,6): chữ tên đè cả hai mảnh
                                && wc.Any(w0 => keWc(f0, w0))).ToList();
                            // Lối vào phòng khách sạn cạnh WC là phần của phòng, không phải khu rửa tay (27/12). Chỉ khối cứng: cách cũ không giữ ô mở, GhepCum lấy lại theo khối cứng. Buồng thang không nhận: rộng ra thì hết là buồng thang (như DaiHep).
                            Func<List<Point2d>, bool> coTbWc = f1 => laWc(f1) || wcTb.Contains(f1) || nhanThem.KhuWc.Concat(nhanThem.HinhWc.Select(p => p.Key)).Any(p => TbTrenKhoi(nenKhoiRai, f1, p));
                            foreach (List<Point2d> f0 in nenKhoiRai == null ? new List<List<Point2d>>() : conWc.ToList())
                            {
                                if (coTbWc(f0) || LaBuongThang(f0, nenKhoiRai.Bac, m, false) || nenKhoiRai.ChuThuoc.Any(c => TrongDaGiac(f0, c.Key) && RX.Regex.IsMatch(c.Value, @"^(san|gieng\s*troi)(?!\p{L})", RX.RegexOptions.IgnoreCase))) continue; // có lavabo là khu rửa tay; buồng thang, sân sau cạnh WC
                                List<Point2d> g, hop = NhapLoiVao(nenKhoiRai, f0, vung.Where(f1 => !conWc.Contains(f1) && !coLo.Contains(f1) && !sanhThang.Contains(f1) && !LaBuongThang(f1, nenKhoiRai.Bac, m, false)).ToList(), coTbWc, out g);
                                if (hop == null) continue;
                                vung[vung.IndexOf(g)] = hop;
                                vung.Remove(f0);
                                conWc.Remove(f0);
                                nenKhoiRai.LoiVao.Add(f0);
                            }
                            // Phòng ngủ cạnh WC (27/12, căn hộ chung cư): kín, chỉ thông với gian khác bằng cửa có cánh, hoặc bằng đúng một ô cửa 0,6–1,2 m sang gian không phải hành lang (cung cửa vẽ chung một block với đồ đạc thì không thấy cánh); không cửa,
                            // không ô mở sang WC. Là phòng, không phải khu rửa tay. Xét sau lối vào phòng khách sạn. Chỉ khối cứng: cách cũ không giữ ô mở, đường cửa.
                            Func<List<Point2d>, bool> phongRieng = f0 =>
                            {
                                if (nenKhoiRai == null || DienTichDaGiac(f0) * m * m < 6) return false;
                                // xét mọi mặt kề, không chỉ vùng và phòng WC đủ cỡ: buồng xí nhỏ vẫn là WC, hành lang nhỏ chưa thành vùng vẫn là gian ngoài cửa; mặt bao cả vùng khác thì không phải WC
                                List<List<Point2d>> ke = nenKhoiRai.Mat.Where(g => g != f0 && (g.Any(p => CachVong(f0, p) * m <= 0.6) || f0.Any(p => CachVong(g, p) * m <= 0.6))).ToList(),
                                    keWcNho = ke.Where(g => coTbWc(g) && !vung.Any(x => x != g && TrongDaGiac(g, DiemTrongMat(x)))).Concat(wc).ToList(),
                                    keGian = ke.Where(g => DienTichDaGiac(g) * m * m >= 1 && !keWcNho.Contains(g) && !LaBuongThang(g, nenKhoiRai.Bac, m, false)).ToList();
                                // phòng trọ, khách sạn, buồng bệnh chỉ ghi số: cửa cánh sang đúng MỘT buồng WC và còn cửa sang gian khác; khu rửa tay thì mở vào từ hai buồng trở lên, hoặc nhỏ
                                int soWc = QuaCuaCanh(nenKhoiRai, f0, keWcNho).Distinct().Count();
                                bool wcRieng = soWc == 1 && DienTichDaGiac(f0) * m * m >= 10;
                                if (soWc > 0 && !wcRieng) return false;
                                if (nenKhoiRai.Bac.Count(z => TrongDaGiac(f0, z[0] + (z[1] - z[0]) * 0.5)) >= 3) return false; // buồng thang một vế: bậc phủ chưa tới nửa buồng nên LaBuongThang không nhận
                                bool canh = QuaCuaCanh(nenKhoiRai, f0, keGian).Any();
                                int mo = 0;
                                foreach (List<Point2d> q in nenKhoiRai.Cau)
                                {
                                    double rong = q[1].GetDistanceTo(q[2]) * m;
                                    Point2d[] p = HaiBenKinh(q, m);
                                    int i = TrongDaGiac(f0, p[0]) ? 0 : 1;
                                    if (rong < 0.6 || !TrongDaGiac(f0, p[i])) continue;
                                    if (keWcNho.Any(w0 => TrongDaGiac(w0, p[1 - i]))) { if (wcRieng && CauCoCua(nenKhoiRai, q)) continue; return false; } // kể cả qua cửa lùa (LaCuaSo)
                                    if (LaCuaSo(nenKhoiRai, q.ToList(), true)) continue;
                                    List<Point2d> g = MatNhoNhat(vung, p[1 - i]);
                                    if (g == f0) continue;
                                    if (CauCoCua(nenKhoiRai, q)) { canh |= wcRieng || g != null || keGian.Any(x => TrongDaGiac(x, p[1 - i])); continue; } // phòng trọ: cửa ra thẳng ngoài trời cũng là cửa
                                    if (g == null) continue;
                                    if (++mo > 1 || rong > 1.2 || LaHanhLangKhoi(nenKhoiRai, g) || LaHanhLangNhieuCua(nenKhoiRai, g, f0, mat)) return false;
                                }
                                return canh != (mo == 1);
                            };
                            // Chữ số phòng là tên phòng. Cạnh WC chỉ nhận được bằng chữ P.WC, F.WC, NAM WC thì trước 27/12 vẫn là vùng, hay gặp nhất là phòng trọ, khách sạn, phòng ngủ: giữ, thêm dấu soát. Mặt bị bỏ từ 6 m² cũng phải có dấu.
                            Func<List<Point2d>, bool> coSo = f0 => dtM(f0) >= 6 && nhanThem.SoPhong.Any(p => TrongDaGiac(f0, p)), canhWcMoi = f0 => !wc.Any(w0 => wcCu(w0) && keWc(f0, w0));
                            foreach (List<Point2d> f0 in conWc.Where(f0 => coSo(f0) || canhWcMoi(f0) || phongRieng(f0)).ToList()) { conWc.Remove(f0); if (!coSo(f0)) soatBo.Add(ChoSoat(f0, m) + SOAT_CANH_WC); }
                            soatBo.AddRange(conWc.Where(f0 => dtM(f0) >= 6 && (nenKhoiRai == null || !coTbWc(f0) && nenKhoiRai.Bac.Count(z => TrongDaGiac(f0, z[0] + (z[1] - z[0]) * 0.5)) < 3)).Select(f0 => ChoSoat(f0, m) + " bỏ vì cạnh WC: là phòng thì bấm vùng"));
                            if (nenKhoiRai != null && nenKhoiRai.LoiVao.Count > 0) ed.WriteMessage("\n[TKPCCC] nhap_loi_vao=" + nenKhoiRai.LoiVao.Count + " m2=" + string.Join(",", nenKhoiRai.LoiVao.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                                + TaiMat(nenKhoiRai.LoiVao) + " (khối cứng: lối vào cạnh WC mở thẳng vào một phòng: nhập vào phòng đó).");
                            if (conWc.Count > 0)
                            {
                                vung = vung.Where(f0 => !conWc.Contains(f0)).ToList();
                                ed.WriteMessage("\n[TKPCCC] bo_mat_con_wc=" + conWc.Count + " m2=" + string.Join(",", conWc.Select(f0 => Math.Round(DienTichDaGiac(f0) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                                    + TaiMat(conWc) + " (mặt nhỏ không chữ kề phòng WC = khu rửa tay, khu tiểu của khối WC: không đặt đầu báo; cần rải thì bấm điểm trong phòng đó).");
                                GhiBo(tuy, conWc, "khu WC");
                            }
                            // Sảnh thang máy đã bỏ mà thông ra hành lang qua ô mở không cửa, không kính thì thuộc hành lang (21/11): nhập vào đó. Làm sau mọi phép lọc ở trên để hành lang được xét
                            // bằng mặt của chính nó; hành lang đã bỏ (hành lang bên) thì không nhận sảnh. Chỉ khối cứng: cách cũ không giữ ô mở để biết miệng có cửa, có kính không. Sảnh có thang bộ hở thì để như cũ.
                            List<List<Point2d>> hlBo = truocLoc.Except(vung).ToList(), sanhNhap = new List<List<Point2d>>();
                            HashSet<List<Point2d>> daNhap = new HashSet<List<Point2d>>(); // mặt đã ghép vẫn là hành lang dù hộp bao đã rộng ra
                            // hành lang nối hành lang (22/12): nhớ miệng trước khi nhập sảnh thang máy (nhập rồi thì trong hành lang có chữ SẢNH); hợp vùng ở bước cuối (HopHanhLang)
                            if (nenKhoiRai != null) MiengHanhLang(nenKhoiRai, vung, f0 => coLo.Contains(f0) || conTach.Contains(f0) || sanhThang.Contains(f0), soatBo);
                            foreach (List<Point2d> f0 in nenKhoiRai == null ? new List<List<Point2d>>() : sanhBo.Where(f0 => !thayBac(f0)).ToList())
                            {
                                List<KeyValuePair<List<Point2d>, List<List<Point2d>>>> hlMo = vung.Concat(hlBo).Where(g => daNhap.Contains(g) || LaHanhLangKhoi(nenKhoiRai, g))
                                    .Select(g => new KeyValuePair<List<Point2d>, List<List<Point2d>>>(g, OMoGiua(nenKhoiRai, f0, g))).Where(hm => hm.Value.Count > 0).ToList();
                                if (hlMo.Count == 0) continue;
                                // không chữ SẢNH, không còn ô nào khác (cửa tầng): có thể là giếng quên dấu X, mở thẳng ra hành lang
                                if (!coChu(f0, "SANH|LOBBY") && !nenKhoiRai.Cau.Any(q => !hlMo.Any(hm => hm.Value.Contains(q)) && new[] { q[1] + (q[2] - q[1]) * 0.5, q[3] + (q[0] - q[3]) * 0.5 }.Any(p => CachVong(f0, p) <= 0.005 / m)))
                                {
                                    soatBo.Add(ChoSoat(f0, m) + " ô cạnh thang máy mở ra hành lang: là sảnh thì bấm vùng");
                                    continue;
                                }
                                // hành lang vòng nối lỗ bằng khe (coLo): ghép thêm thì mất vòng ngoài và lỗ đã nhớ (vongO), để người xem tự thêm; sảnh mang chữ khu (HIỆN HỮU…) thì không vùng (19/11)
                                var ghep = nhanThem.KhuTen.Any(kv => TrongDaGiac(f0, kv.Key)) ? null : hlMo.Where(hm => vung.Contains(hm.Key) && !coLo.Contains(hm.Key)).Select(hm => new { G = hm.Key, Hop = NoiQuaCau(nenKhoiRai, f0, hm.Key) }).FirstOrDefault(hm => hm.Hop != null);
                                soatBo.Add(ChoSoat(f0, m) + (ghep != null ? " sảnh thang máy tính vào hành lang: có cửa ngăn thì trừ ra" : " sảnh thang máy mở ra hành lang: chưa có vùng"));
                                if (ghep == null) continue;
                                vung[vung.IndexOf(ghep.G)] = ghep.Hop;
                                daNhap.Add(ghep.Hop);
                                if (sanhThang.Remove(ghep.G)) sanhThang.Add(ghep.Hop);
                                sanhNhap.Add(f0);
                            }
                            // Không chữ THANG, không hộp thang bộ thì có thể là phòng thật sát hộp gen (người dùng 28/11: không bỏ): báo, chỗ vòng trên đã ghi dấu thì thôi.
                            // shortcut: chưa phân biệt được dấu X của hộp gen với của giếng thang; lọc theo cỡ (từ 1,5 m²) thì tiệc cưới tầng 1, 2 và khách sạn tầng 1 thành vùng thừa (27/12).
                            soatBo.AddRange(sanh.Where(f0 => !coChu(f0, "THANG|LIFT|ELEVATOR") && !buongThang(f0)).Select(f0 => ChoSoat(f0, m) + " ").Where(cho => !soatBo.Any(x => x.StartsWith(cho, StringComparison.Ordinal))).ToList()
                                .Select(cho => cho + "bỏ như sảnh thang máy: là phòng thì bấm vùng"));
                            tuy.VungBo.RemoveAll(x => sanhNhap.Contains(x.Key));
                            if (sanhNhap.Count > 0) ed.WriteMessage("\n[TKPCCC] nhap_sanh_thang_may=" + sanhNhap.Count + " m2=" + string.Join(",", sanhNhap.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                                + TaiMat(sanhNhap) + " (sảnh thang máy ghi bỏ ở trên thông ra hành lang qua ô mở không cửa, không kính: nhập vào hành lang).");
                        }
                        int boPhong, boCum;
                        // Trường học khung 6 (21/11): 2 tầng trong một lần chọn, nhà thi đấu tầng 1 cách dãy học một sân > 2 m thành cụm < 20 % cả tầng 2,
                        // bị bỏ như hình chi tiết (mẫu có 15 đầu báo). Có lưới trục: phòng có tâm trong khung trục là mặt bằng thật, không xét cụm
                        // (hình chi tiết ngoài trục đã lọc ở bo_ngoai_truc).
                        List<List<Point2d>> trongKhung = khungTruc == null ? new List<List<Point2d>>() : vung.Where(f0 =>
                        {
                            Point2d c = DiemTrongMat(f0);
                            return (double.IsNaN(khungTruc[0]) || (c.X >= khungTruc[0] && c.X <= khungTruc[2])) && (double.IsNaN(khungTruc[1]) || (c.Y >= khungTruc[1] && c.Y <= khungTruc[3]));
                        }).ToList();
                        List<List<Point2d>> truocCum = vung;
                        vung = CumChinh(vung, 2 / m, out boPhong, out boCum, coTenL8, TEN_PHONG_GAN_M / m, boKhuTen.Where(f0 => nhanThem.KhuTen.Any(kv => kv.Value == "sân" && TrongDaGiac(f0, kv.Key))).ToList());
                        List<List<Point2d>> lai = trongKhung.Where(f0 => !vung.Contains(f0)).ToList();
                        if (lai.Count > 0) { vung.AddRange(lai); boPhong -= lai.Count; boCum = Math.Min(boCum, boPhong); }
                        if (boPhong > 0) ed.WriteMessage("\n[TKPCCC] bo_cum=" + boCum + " phong=" + boPhong + TaiMat(truocCum.Where(f0 => !vung.Contains(f0))) + " (cụm phòng nhỏ tách xa mặt bằng chính: hình chi tiết, mặt cắt; cần rải thì bấm điểm trong phòng).");
                        GhiBo(tuy, truocCum.Where(f0 => !vung.Contains(f0)), "cụm nhỏ tách xa nhà");
                        tatCa = true;
                        break;
                    }
                    if (traLoi != DIEM) break;
                    List<Point2d> f = mat.Where(x => TrongDaGiac(x, diemBam)).OrderBy(x => DienTichDaGiac(x)).FirstOrDefault();
                    if (f == null && tuy.KhoiCung && tuy.Chot != null)
                    {
                        if (matCu == null)
                        {
                            List<List<Point2d>> v1, x1, g1; int[] d1; Dictionary<List<Point2d>, List<Point2d>> k1; List<Point2d> kh1; List<Point2d[]> s1; double[] t1; int b1; NhanThem n1;
                            MatChon(db, conLai, mau.Count > 0 ? mau : null, damMau, giuDam, damThem, hopChon, khoiDam, out v1, out matCu, out x1, out g1, out d1, out k1, out kh1, out s1, out t1, out b1, out n1);
                        }
                        f = matCu.Where(x => TrongDaGiac(x, diemBam)).OrderBy(x => DienTichDaGiac(x)).FirstOrDefault();
                        if (f != null)
                        {
                            layCu.Add(f);
                            tuy.CachVi = "cách cũ cho " + layCu.Count + " điểm khối cứng không ra vùng";
                            ed.WriteMessage("\n[TKPCCC] diem_cach_cu @" + ToaDoGon(diemBam) + ": khối cứng không ra vùng ở điểm này, lấy cách cũ.");
                        }
                    }
                    if (f == null) ed.WriteMessage("\nĐiểm không nằm trong phòng kín nào của vùng đã chọn.");
                    else if (MatKhongRai(f, oX.Where(o => !oLon(o)).ToList(), new List<List<Point2d>>())) ed.WriteMessage("\nÔ có dấu X (giếng thang máy, khe giữa hai khối): không rải.");
                    else
                    {
                        // Người dùng 16/11: phòng quanh điểm bấm hở thì mặt nhỏ nhất chứa điểm là mặt bao nhiều phòng (763 079 m², rải treo máy): hỏi trước.
                        double sf = DienTichDaGiac(f);
                        int bao = mat.Count(x => x != f && DienTichDaGiac(x) * m * m >= 4 && DienTichDaGiac(x) < sf && TrongDaGiac(f, DiemTrongMat(x)));
                        if (bao >= 3)
                        {
                            int br = tuy.HoiMatBao("\nĐiểm bấm rơi vào mặt " + Math.Round(sf * m * m).ToString(CultureInfo.InvariantCulture)
                                + " m² bao " + bao + " phòng khác: phòng quanh điểm này chưa kín (khe tường > 3 m không có ký hiệu cửa?). Vẫn rải cả mặt này?");
                            if (br == HUY) return;
                            if (br != DIEM) { ed.WriteMessage("\n[TKPCCC] bo_mat_bao m2=" + Math.Round(sf * m * m).ToString(CultureInfo.InvariantCulture) + " phong_trong=" + bao + ": vẽ polyline kín layer " + LAYER_VUNG + " quanh phòng rồi chọn lại."); continue; }
                        }
                        if (!vung.Contains(f)) vung.Add(f);
                        loaiTru.RemoveAll(o => oX.Contains(o) && oLon(o) && NuaTrong(f, o)); // ô dấu X lớn: người dùng bấm vào là có mái (27/12)
                    }
                }
                // Người dùng 16/11: vùng vẽ ra là đa giác gọn (bỏ khấc cột, cung cửa, gờ < 1 m), không bám từng nét tường.
                // sảnh giữ theo điểm trong (chỉ số lệch sau GopKhuX8d / bỏ vùng nhập trọn / bỏ buồng thang: review 14/12 NÊN SỬA 4); tìm lại trước NoiSanhThang
                List<Point2d> pSanh = vung.Where(f => sanhThang.Contains(f)).Select(f => DiemTrongVong(f, 0.001 / m)).ToList();
                // 30/11 (khung 7 tầng 2, WC căn hộ 12 bản block lồng): làm gọn (khấc nông < 1 m gộp về đường NGOÀI) không được lấn sang phòng / WC kề: điểm
                // dấu hiệu (khu không báo, WC, tên phòng, thiết bị WC) hoặc điểm trong của phòng thật khác nằm trong bản gọn mà không trong bản gốc: giữ bản gốc.
                List<Point2d> moc = null;
                int giuGoc = 0;
                // 01/12 (E2, khung 7 tầng 1 căn góc phải: sảnh + phòng ngủ hai bên vách hai nét bẻ khấc 0,3 m): cả hai bản gọn lấn qua vách vào nhau (chồng
                // dải 0,2 x 3,4 m). Đỉnh của VÙNG khác (trước làm gọn) nằm hẳn trong bản gọn mà không trong bản gốc: giữ bản gốc.
                List<List<Point2d>> vungGoc = tuy.Them ? vung.Concat(VungCoSan(db)).ToList() : vung.ToList();
                double tolV = 0.01 / m;
                bool[] laCu = vung.Select(d => layCu.Contains(d)).ToArray();
                vung = vung.Select(d =>
                {
                    List<Point2d>[] vo;
                    // hành lang vòng chữ O: làm gọn vòng ngoài (LamGon khép mất khe nối lỗ 5 mm) rồi nối lỗ lại; không nối được thì giữ nguyên
                    // khối cứng (8g 15/12): làm gọn không lấp tường / cầu ô mở, không bỏ phần sàn của mặt gốc
                    Func<List<Point2d>, List<Point2d>> gon = z => tuy.KhoiCung && nenKhoiRai != null && !layCu.Contains(d) ? LamGonKhoi(nenKhoiRai, z) : LamGon(z, LAM_GON_M / m, 0.002 / m);
                    List<Point2d> g = vongO.TryGetValue(d, out vo) ? (NoiLo(gon(vo[0]), vo[1], 0.005 / m, 0.002 / m) ?? d) : gon(d);
                    if (hocKinh.Any(p => TrongDaGiac(d, p))) return BoGo(BoThangHang(new List<Point2d>(d), 0.002 / m), 0.15 / m, 1.2 / m, 0.005 / m);
                    if (Math.Abs(DienTichDaGiac(g)) <= Math.Abs(DienTichDaGiac(d)) + 0.01 / (m * m)) return g; // không nở: không lấn được
                    if (moc == null) moc = khuKhong.Concat(nhanThem.KhuWc).Concat(nhanThem.TenPhong).Concat(nhanThem.HinhWc.Select(p => p.Key))
                        .Concat(PhongThat(mat, m).Select(f0 => DiemTrongMat(f0))).ToList();
                    double gx0 = g.Min(p => p.X), gy0 = g.Min(p => p.Y), gx1 = g.Max(p => p.X), gy1 = g.Max(p => p.Y);
                    bool lan = vungGoc.Any(d2 => d2 != d && d2.Any(p => p.X > gx0 && p.X < gx1 && p.Y > gy0 && p.Y < gy1
                        && TrongDaGiac(g, p) && !TrongDaGiac(d, p) && CachVien(g, p) > tolV && CachVien(d, p) > tolV));
                    if (!lan && !moc.Any(p => TrongDaGiac(g, p) && !TrongDaGiac(d, p))) return g;
                    giuGoc++;
                    return BoGo(BoThangHang(new List<Point2d>(d), 0.002 / m), 0.15 / m, 1.2 / m, 0.005 / m);
                }).ToList();
                if (giuGoc > 0) ed.WriteMessage("\n[TKPCCC] lam_gon_giu_goc=" + giuGoc + " (làm gọn sẽ lấn sang phòng / WC kề: giữ đường bao theo tường).");
                // Khối cứng (luật 12/12 số 5, 6): sau làm gọn mới nhập dải ô mở hai bên cùng gian vào vùng lớn, mảnh < 2,5 m² không tên vào phòng kề (như vung_tu_dong).
                List<List<Point2d>> xGom = new List<List<Point2d>>(); // ô X đã thành vùng khu (luật 8d): KhoetOX không khoét / thêm lại
                List<List<Point2d>> boO = new List<List<Point2d>>(); // ô X lớn không có thang vừa bỏ: KhoetOX trừ khỏi mọi vùng, ChieuThongTang vẫn chiếu xuống tầng dưới
                List<Point2d[]> bacKc = null; // nét bậc thang của khối cứng (BacThang): nhận buồng thang
                List<Point2d[]> thangCat = null; // hộp vế thang có mặt cắt (luật 8(h), ThangMatCat): L7 không khoét, không bỏ buồng
                if (tuy.KhoiCung && nenKhoiRai != null)
                {
                    bacKc = nenKhoiRai.Bac;
                    thangCat = nenKhoiRai.ThangCat;
                    List<string> ghi8d = new List<string>();
                    if (tatCa) vung = GopKhuX8d(nenKhoiRai, vung, xVung, nhanThem.TenPhong, xGom, ghi8d);
                    if (ghi8d.Count > 0) ed.WriteMessage("\n[TKPCCC] khu_x_8d=" + string.Join("; ", ghi8d) + " (tầng trên cùng: ô X thông tầng + thang + chiếu nghỉ kề qua cầu / lan can là MỘT vùng, luật 8d).");
                    int nhapKc = 0;
                    // phòng đã bỏ không vào hành lang (thang, ô X, gạch chéo, hành lang bên, hiên, sân, khu mang chữ không báo); WC tính theo chữ và thiết bị vệ sinh, không theo lý do "WC", "khu WC", "sảnh thang máy" (đoán: ô nhỏ có hình kín như ghế chờ, chậu cây; ô kề WC, kề thang máy): có miệng không cửa ra hành lang thì là hốc của hành lang (luật 14/12, 21/11)
                    nenKhoiRai.GiengX = oX.Concat(nhanThem.OXNho).ToList();
                    nenKhoiRai.KhongRai = khuKhong.Concat(nhanThem.KhuWc).Concat(nhanThem.HinhWc.Select(p => p.Key)).Concat(tuy.VungBo.Where(b => b.Value != "WC" && b.Value != "khu WC" && b.Value != "sảnh thang máy").Select(b => DiemTrongMat(b.Key))).ToList();
                    List<List<Point2d>> vungTruoc = vung.ToList(); // luật 8a: dải giữa 2 vùng xét theo vùng trước khi nhập
                    vung = vung.Select((d, i) => { if (!tatCa && laCu[i]) return d; int kn; List<Point2d> h = NhapDaiMo(nenKhoiRai, d, out kn, vungTruoc); nhapKc += kn; return kn > 0 ? BoThangHang(h, 0.002 / m) : d; }).ToList();
                    // vùng bị vùng khác nhập trọn ở bước này (hốc luật 8b, mảnh luật 6 đã là vùng riêng): bỏ, không để hai vùng chồng
                    List<List<Point2d>> vungSau = vung;
                    // (chỉ khi vùng kia lớn thêm ≥ 90 % diện tích vùng này: điểm trong sát biên có thể rơi vào dải cầu vừa nhập, karaoke HA1 mất 47,52)
                    vung = vungSau.Where((d, i) =>
                    {
                        Point2d p = DiemTrongVong(vungTruoc[i], 0.001 / m);
                        double a = Math.Abs(DienTichDaGiac(vungTruoc[i]));
                        return !vungSau.Where((d2, j) => j != i && !TrongDaGiac(vungTruoc[j], p) && Math.Abs(DienTichDaGiac(d2)) - Math.Abs(DienTichDaGiac(vungTruoc[j])) >= 0.9 * a).Any(d2 => TrongDaGiac(d2, p));
                    }).ToList();
                    if (nhapKc > 0) ed.WriteMessage("\n[TKPCCC] nhap_dai=" + nhapKc + " (khối cứng: dải ô mở hai bên cùng gian nhập vùng lớn, mảnh < 2,5 m² không tên nhập phòng kề).");
                    nenKhoiRai = null;
                }
                Func<List<Point2d>, bool> coTenPhong = f0 => nhanThem.TenHop.Where(h => !ChuanTen(h.Value).Contains("THANG")).Select(h => nhanThem.ChuO(h.Key)).Concat(nhanThem.Sanh).Concat(nhanThem.ChuBep).Concat(nhanThem.ChuHanhLang).Any(p => TrongDaGiac(f0, p)); // phòng có tên thông với thang hai vế không phải buồng thang
                // Khối cứng: nét bậc không còn làm tường (bẫy 31) nên buồng thang thành một vùng: hộp bao nét bậc trong vùng ≥ 1/2 vùng = buồng thang, bỏ
                // (người dùng 16/11: không đầu báo trong buồng thang; karaoke HA1 T1 thang CT1 3 vế; khu ô X tầng trên cùng luật 8d giữ).
                if (bacKc != null && bacKc.Count > 0 && v.he == "BC")
                {
                    List<string> ghiB = new List<string>();
                    List<List<Point2d>> truocB = vung;
                    vung = vung.Where(f0 =>
                    {
                        if (xGom.Any(o => TrongDaGiac(f0, TamO(o)))) return true;
                        // cụm thang có vế rộng: để L7 khoét theo cụm, sảnh sâu tới bằng bề ngang ba vế cũng lọt điều kiện "còn lại là chiếu nghỉ" (29/12)
                        if (nhanThem.CumThang.Select(c => CumTrongVung(c, v0 => TrongDaGiac(f0, v0.Hop[0] + (v0.Hop[1] - v0.Hop[0]) * 0.5), m)).Any(c => c != null && c.Rong) || !LaBuongThang(f0, bacKc, m, coTenPhong(f0))) return true;
                        ghiB.Add(Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture));
                        return false;
                    }).ToList();
                    if (ghiB.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_buong_thang_bac=" + ghiB.Count + " m2=" + string.Join(",", ghiB) + TaiMat(truocB.Where(f0 => !vung.Contains(f0))) + " (khối cứng: nét bậc thang phủ ≥ 1/2 vùng, hoặc hai vế cạnh nhau phủ trọn bề ngang, còn lại là chiếu nghỉ = buồng thang: không đặt đầu báo).");
                    GhiBo(tuy, truocB.Except(vung), "buồng thang");
                    List<List<Point2d>> chieuNghi = vung.Where(f0 => !coTenPhong(f0) && !xGom.Any(o => TrongDaGiac(f0, TamO(o))) && LaChieuNghi(nkSoat, f0, vung)).ToList();
                    if (chieuNghi.Count > 0)
                    {
                        vung = vung.Except(chieuNghi).ToList();
                        boSanhBo.AddRange(chieuNghi); // không in lại ở sanh_thang_bo_vun
                        ed.WriteMessage("\n[TKPCCC] bo_chieu_nghi=" + chieuNghi.Count + " m2=" + string.Join(",", chieuNghi.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture))) + TaiMat(chieuNghi)
                            + " (khối cứng: ô không chữ sát dãy bậc, miệng không cửa đều mở sang vế thang = chiếu nghỉ: không đặt đầu báo).");
                        soatBo.AddRange(chieuNghi.Select(f0 => ChoSoat(f0, m) + SOAT_CHIEU_NGHI));
                    }
                    GhiBo(tuy, chieuNghi, "buồng thang");
                }
                List<int> iSanh = pSanh.Select(p => vung.FindIndex(f => TrongDaGiac(f, p))).Where(i => i >= 0).Distinct().ToList();
                if (iSanh.Count > 0) vung = NoiSanhThang(vung, iSanh, m); // sảnh thang bộ chung cạnh hành lang (LamGon bỏ khấc đầu hành lang)
                // Người dùng 28/11: ô X không bao giờ gộp với phòng kề (khoét hộp ô X khỏi phòng; ô là vùng riêng thì thêm vùng ô); ram dốc không vùng, không
                // gộp vào vùng kề (chữ RAM / DỐC, hoặc hộp chevron chiếm ≥ 1/2 vùng: bỏ cả vùng; ít hơn: khoét). Sau LamGon: làm gọn không lấp lại hộp đã khoét.
                if (tatCa)
                {
                    // Người dùng 23/12 "Không rải" (L5 (a), phong_vung.md): quét một tầng, hoặc ô ở tầng cao nhất đã quét, ô X lớn không có thang = không có sàn: không vùng, coi như ô X không rải (KhoetOX
                    // khoét khỏi phòng bọc quanh). Trùm một phòng có tên thì dấu X có thể chỉ là nét chéo khác: giữ như cũ.
                    // Đường chéo ô song song trục X hoặc Y = hai nét chia giữa phòng (dấu cộng), không phải dấu X: giữ như cũ.
                    List<string> ghiLon = new List<string>(), ghiHong = new List<string>();
                    // Mặt bằng thấp nhất (tầng 1 không có trệt, hầm): dấu X là lỗ của sàn phía trên hoặc sân; mặt bằng mái, tum (1000): phía trên là trời (như PhanTangX)
                    // SÂN THƯỢNG, TẦNG THƯỢNG cũng vậy: SoTang không đọc hai tên này (ghép tầng, tìm tầng trên dựa vào nó), nên xét tên mặt bằng gần ô nhất
                    List<Point2d> tenThuong = nhanThem.ChuTho.Where(c => RX.Regex.IsMatch(BoDau(BoVni(c.Value)), @"(?<!\p{L})(mat\s+bang|mb)(?!\p{L}).*(san|tang)\s+thuong(?!\p{L})", RX.RegexOptions.IgnoreCase | RX.RegexOptions.Singleline)).Select(c => c.Key).ToList();
                    Func<List<Point2d>, bool> khongMai = o =>
                    {
                        if (tenThuong.Any(p => !nhanThem.TenTang.Any(t => t.Key.GetDistanceTo(TamO(o)) < p.GetDistanceTo(TamO(o))))) return true;
                        double so;
                        if (!tangX.TryGetValue(o, out so)) { if (soTang.Count != 1) return false; so = soTang[0]; }
                        return so < 0 || so >= 1000 || so <= 1 && !soTang.Concat((tuy.TenMb ?? new List<TenMatBang>()).Select(z => z.So)).Any(z => z >= 0 && z < so);
                    };
                    Action<List<Point2d>> soatMai = o => // ô lớn bị bỏ: luôn có dấu; hai dấu X vẽ trùng thì một dấu
                    {
                        if (!oLon(o) || !trongChon(TamO(o)) || nhanThem.XLon.Contains(o)) return;
                        string vi;
                        soatBo.Add(ChoSoat(o, m) + " ô dấu X lớn không vùng" + (chuaRo.TryGetValue(o, out vi) && vi != "" ? ", " + vi : "") + ": trên là mái thì bấm vùng");
                    };
                    foreach (List<Point2d> x0 in xKhong.Where(o => motTang || xDinh.Contains(o)).ToList()) soatMai(x0);
                    foreach (List<Point2d> x0 in xVung.Where(o => (motTang || xDinh.Contains(o)) && !xGom.Contains(o) && !(o.Count == 4 && (Math.Abs(o[0].X - o[2].X) < 0.05 / m || Math.Abs(o[0].Y - o[2].Y) < 0.05 / m)) && !(xMoThem.Contains(o) ? ThangTrongOX(o, nhanThem, m).Count > 0 : OXCoThang(o, nhanThem, m))).ToList())
                    {
                        // tên phòng phải nằm trong cả vùng lẫn ô: PHÒNG KHÁCH ngoài ô, mở ra ô qua lan can một nét, không giữ ô
                        if (vung.Any(f0 => NuaTrong(f0, x0) && nhanThem.TenHop.Any(h => TrongDaGiac(f0, nhanThem.ChuO(h.Key)) && TrongDaGiac(x0, nhanThem.ChuO(h.Key)) && !LaTenBanCong(h.Value) && !RX.Regex.IsMatch(ChuanTen(h.Value), "^SAN|THONGTANG|GIENGTROI")))) continue;
                        if (coMai.Contains(x0) && !khongMai(x0))
                        {
                            if (!trongChon(TamO(x0))) continue;
                            maiGiu.Add(x0);
                            continue;
                        }
                        bool trung = boO.Any(o => TamO(o).GetDistanceTo(TamO(x0)) <= 0.05 / m); // dấu X vẽ hai lần: chỉ in một lần
                        xVung.Remove(x0); xKhong.Add(x0); loaiTru.Add(x0); boO.Add(x0);
                        if (trung || !trongChon(TamO(x0))) continue;
                        GhiBo(tuy, new[] { x0 }, "ô dấu X không có thang");
                        if (!nhanThem.XLon.Contains(x0) && (nkSoat != null ? CuaCanhTren(nkSoat, x0) : nhanThem.Cua.Any(h => CuaCham(x0, h, 0.3 / m)))) soatBo.Add(ChoSoat(x0, m) + " có hai nét chéo, đã bỏ: là phòng thì bấm vùng"); // có cửa đi vào thì chưa chắc là lỗ (XLon ghi dấu ở dưới)
                        else soatMai(x0);
                        List<string> chuO = nhanThem.ChuTho.Where(c => TrongDaGiac(x0, c.Key)).Select(c => gonTen(c.Value)).Distinct().Take(3).ToList();
                        ghiLon.Add(ghiO(x0) + (chuO.Count > 0 ? " [" + string.Join(" | ", chuO) + "]" : ""));
                    }
                    tuy.OXBo = boO.Union(nhanThem.XLon.Where(xKhong.Contains)).ToList(); tuy.OXGiu = xVung.ToList(); // XLon: ô X nhận theo mặt bỏ vì tầng trên, cách kia có khi không thấy (29/12, căn hộ tầng 5)
                    List<string> ghiKx = new List<string>(), ghiRam = new List<string>();
                    List<List<Point2d>> truocRam = vung;
                    vung = KhoetOX(vung, xKhong.Concat(xVung).Where(o => !xGom.Contains(o)).ToList(), xVung.Where(o => !xGom.Contains(o)).ToList(), xMoThem, v.he == "BC" ? nhanThem.RamDoc : new List<List<Point2d>>(), mat, m, coLo, ghiKx, ghiRam, boO, ghiHong);
                    // 24/12 L5 (b): ô X có thang bên trong ở tầng cao nhất là MỘT vùng trọn ô, mặt dựng theo mép thang, chiếu nghỉ (khuyết) thay bằng chính ô, cắt theo hộp bao của mặt đó
                    // (đầu dấu X hay vẽ lố vào tường 0,1 m). Mặt rộng ra ngoài ô thì giữ.
                    // Người dùng 24/12 (sảnh thông tầng Hoàng Anh 2): nhìn TRẦN. Tầng cao nhất của khoang có trần phủ cả khoang (ô X + vế thang sát mép + chiếu nghỉ, KhoangOX): một vùng trọn khoang, không khoét thang.
                    // Tầng ngay trên vẽ thang ở đúng chỗ khoang (thang đi tiếp lên): vùng khoang trừ thang; tầng cao nhất vẽ thang đó có sàn phủ khoang: không khoét.
                    HashSet<List<Point2d>> xKhoang = new HashSet<List<Point2d>>();
                    List<string> ghiKh = new List<string>();
                    foreach (List<Point2d> o in xVung) // cả ô của tầng trên chỉ đọc (HopTren): ChieuThongTang chiếu xuống theo khoang; vùng của nó bị lọc ngay sau đó
                    {
                        List<Point2d> kh = KhoangOX(o, vung, nhanThem, m, coTenPhong), f1 = vung.FirstOrDefault(f0 => TrongDaGiac(f0, TamO(o)));
                        if (kh == null || f1 == null && khuKhong.Any(p => TrongDaGiac(o, p))) continue; // mặt chứa ô đã bỏ vì chữ thang, WC trong ô: khoang không dựng lại vùng đó
                        kh = CatTheoMat(kh, mat.Where(f0 => NuaTrong(f0, kh)).ToList(), m);
                        double aK = Math.Abs(DienTichDaGiac(kh)), c1 = f1 == null ? 0 : DtChung(f1, kh);
                        if (!xGom.Contains(o) || c1 < 0.98 * aK) // khu 8d đã ôm đủ khoang: giữ nguyên
                        {
                            if (f1 != null && Math.Abs(DienTichDaGiac(f1)) - c1 > 0.05 * aK) continue; // vùng rộng ra ngoài khoang: như cũ
                            vung = vung.Where(f0 => f0 != f1).SelectMany(f0 =>
                            {
                                if (DtChung(f0, kh) * m * m < 0.01) return new List<List<Point2d>> { f0 };
                                List<List<Point2d>> du = TruVung(f0, kh, 0.002 / m, coLo) ?? (NuaTrong(f0, kh) ? new List<List<Point2d>>() : new List<List<Point2d>> { f0 }), giu = PhongThat(du, m); // lối đi sau thang vẫn là vùng
                                GhiBo(tuy, du.Except(giu), "dải hẹp cạnh khoang thông tầng");
                                return giu;
                            }).Concat(new[] { kh }).ToList();
                        }
                        xKhoang.Add(o);
                        List<Vector2d> len = xTren.ContainsKey(o) ? xTren[o] : new List<Vector2d>();
                        List<Point2d[]>[] thangO = len.Select(d => nhanThem.ThangBo.Where(h => TrongDaGiac(kh, h[0] + (h[1] - h[0]) * 0.5 - d)).ToList()).TakeWhile(z => z.Count > 0).ToArray();
                        if (thangO.Length > 0) { xLen.Add(o); thangSan.UnionWith(thangO.Last()); }
                        string gK = ghiO(kh) + (thangO.Length > 0 && v.he == "BC" ? " trừ thang" : ""); // chỉ báo cháy mới khoét thang (L7)
                        if (trongChon(TamO(o)) && !ghiKh.Contains(gK)) ghiKh.Add(gK); // dấu X vẽ hai lần: in một lần
                    }
                    if (ghiKh.Count > 0) ed.WriteMessage("\n[TKPCCC] khoang_thong_tang=" + ghiKh.Count + " m2=" + string.Join(";", ghiKh) + " (sảnh thông tầng có thang sát mép ô dấu X, tầng cao nhất của khoang: một vùng trọn khoang gồm ô X, vế thang, chiếu nghỉ, không khoét thang; \"trừ thang\" = tầng trên vẽ thang ở đúng chỗ đó).");
                    xThang = xVung.Where(o => !xGom.Contains(o) && !xLen.Contains(o) && trongChon(TamO(o)) && (xKhoang.Contains(o) || ThangTrongOX(o, nhanThem, m).Count > 0)).ToList();
                    List<List<Point2d>> xTrong = xThang.Where(o => !xKhoang.Contains(o)).ToList(); // thang chỉ nằm trong ô
                    foreach (List<Point2d> o in xTrong)
                    {
                        double aO = Math.Abs(DienTichDaGiac(o));
                        List<Point2d> bac = ThangTrongOX(o, nhanThem, m).Select(q => q[0] + (q[1] - q[0]) * 0.5).ToList();
                        Func<List<Point2d>, bool> tron = f0 => bac.All(p => TrongDaGiac(f0, p)) && DtChung(f0, o) >= 0.98 * aO;
                        List<List<Point2d>> manh = vung.Where(f0 => NuaTrong(f0, o)).ToList();
                        if (manh.Any(f0 => tron(f0) || Math.Abs(DienTichDaGiac(f0)) - DtChung(f0, o) > 0.05 * aO)) continue;
                        List<Point2d> moi = DienTichDaGiac(o) < 0 ? Enumerable.Reverse(o).ToList() : o.ToList(), bao = mat.Where(f0 => TrongDaGiac(f0, TamO(o))).OrderBy(f0 => Math.Abs(DienTichDaGiac(f0))).FirstOrDefault();
                        if (bao != null)
                        {
                            List<Point2d> cat = CatTheoMat(moi, new List<List<Point2d>> { bao }, m);
                            if (bac.All(p => TrongDaGiac(cat, p))) moi = cat;
                        }
                        vung = vung.Where(f0 => !manh.Contains(f0)).Concat(new[] { moi }).ToList();
                    }
                    if (xTrong.Count > 0) ed.WriteMessage("\n[TKPCCC] o_x_co_thang=" + xTrong.Count + " m2=" + string.Join(";", xTrong.Select(ghiO)) + " (ô dấu X có thang bên trong, tầng cao nhất có dấu X: một vùng trọn ô, không khoét thang).");
                    if (ghiLon.Count + ghiHong.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_o_x_lon=" + ghiLon.Count + " m2=" + string.Join(";", ghiLon) + (ghiHong.Count > 0 ? " chưa trừ được khỏi vùng " + string.Join(";", ghiHong) + ": xem lại" : "")
                        + " (ô dấu X không có thang: không vùng. Quét một tầng, hoặc ô ở tầng cao nhất đã quét, mà không đủ dấu hiệu có mái (xem o_x_co_mai) thì không vùng; trên có trần, có mái, hoặc chữ trong [ ] là tên phòng, thì bấm một điểm trong ô, hoặc quét cả tầng trên (tên mặt bằng phải ghi số tầng)).");
                    if (v.he == "BC")
                    {
                        List<List<Point2d>> ramChu = vung.Where(f0 => Math.Abs(DienTichDaGiac(f0)) * m * m <= 150 && nhanThem.RamChu.Any(p => TrongDaGiac(f0, p))).ToList();
                        vung = vung.Where(f0 => !ramChu.Contains(f0)).ToList();
                        ghiRam.AddRange(ramChu.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(DiemTrongMat(f0))));
                    }
                    // hai hatch chữ V soi gương: ram dốc hay sàn lát không phân biệt chắc được bằng hình
                    if (v.he == "BC") soatBo.AddRange(nhanThem.RamHatch.Where(h => truocRam.Any(f0 => { double c0 = DtChung(f0, h); return c0 >= 0.5 * Math.Abs(DienTichDaGiac(h)) || c0 >= 0.5 * Math.Abs(DienTichDaGiac(f0)); }))
                        .Select(h => ChoSoat(h, m) + " coi là ram dốc (hatch chữ V): là sàn lát thì bấm vùng"));
                    if (ghiKx.Count > 0) ed.WriteMessage("\n[TKPCCC] tach_o_x=" + ghiKx.Count + " m2=" + string.Join(";", ghiKx) + " (ô X không gộp với phòng kề: khoét hộp ô X khỏi phòng; ô X là vùng riêng thì thêm vùng ô).");
                    if (ghiRam.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_ram_doc=" + ghiRam.Count + " m2=" + string.Join(";", ghiRam) + " (ram dốc: chevron nét xiên lặp đều hoặc chữ RAM / DỐC: không vùng, không đầu báo, không gộp vào vùng kề).");
                    GhiBo(tuy, truocRam.Where(f0 => ghiRam.Any(z => z.EndsWith("@" + ToaDoGon(DiemTrongMat(f0)), StringComparison.Ordinal))), "ram dốc");
                }
                // Người dùng 25/11: quét nhiều tầng (Enter mọi phòng), tầng trên có ô X thông tầng mà tầng ngay dưới không có: phần tầng dưới ở đó tách khỏi
                // phòng (người dùng chốt 30/11: không vùng, xem ChieuThongTang). Sau LamGon: phòng chưa làm gọn có thể tự chạm (khe cửa 100 mm của kho gầm thang Karaoke 123 tầng 1), Region không dựng được.
                if (tatCa)
                {
                    List<string> chieu = new List<string>();
                    vung = ChieuThongTang(vung, mat, nhanThem, xVung.Concat(boO).ToList(), xKhong.Concat(xVung).ToList(), m, coLo, chieu, doiTang);
                    if (chieu.Count > 0) ed.WriteMessage("\n[TKPCCC] chieu_thong_tang=" + chieu.Count + " " + string.Join("; ", chieu)
                        + " (tầng dưới sảnh thông tầng không có dấu X: phần dưới ô X tầng trên tách khỏi phòng, không vùng (đầu báo / đầu phun lắp ở tầng cao nhất"
                        + " có X; người dùng chốt 30/11); phần còn lại của phòng là vùng riêng, lắp ở trần tầng đó; vế thang cạnh sảnh bỏ; mai_rieng = phòng có tên nằm dưới dấu X trùm cả mặt khác: có mái riêng, giữ vùng).");
                    tuy.DuoiLo = nhanThem.DuoiLo.Distinct().ToList();
                    // ô X nhận theo mặt là suy đoán: tầng dưới mất phòng vì nó cũng không được im lặng
                    soatBo.AddRange(Enumerable.Range(0, nhanThem.DuoiLo.Count).Where(i => nhanThem.XLon.Contains(nhanThem.DuoiO[i])).Select(i => ChoSoat(nhanThem.DuoiLo[i], m) + " tầng trên có hai nét chéo ở đây: là phòng thì bấm vùng").Distinct());
                    if (tuy.HopTren != null) // tầng trên chỉ để đọc dấu X: không vùng, không dấu soát (vẽ sang đó không ai dọn)
                    {
                        vung = vung.Where(f0 => trongChon(DiemTrongMat(f0))).ToList();
                        soatBo.RemoveAll(x => !trongChon(TaiDong(x)));
                    }
                }
                if (tatCa) vung = BoNgoaiNha(vung, mat, nhanThem, boO, m, tuy, soatBo); // hiên trước tam cấp, mái che ngoài tường (SanTamCap.cs)
                // Buồng thang chỉ chứa thang xoay (karaoke SV; người dùng 16/11: không đặt đầu báo trong buồng thang). Còn chỗ đủ làm phòng thì giữ nguyên vùng, không khoét.
                if (v.he == "BC" && nhanThem.ThangTron.Count > 0)
                {
                    List<List<Point2d>> boXoay = vung.Where(z => !xGom.Any(o => TrongDaGiac(z, TamO(o))) && ChiCoThangXoay(z, nhanThem.ThangTron, m)).ToList();
                    vung = vung.Where(z => !boXoay.Contains(z)).ToList();
                    if (boXoay.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_buong_thang_xoay=" + boXoay.Count + " m2=" + string.Join(",", boXoay.Select(z => Math.Round(Math.Abs(DienTichDaGiac(z)) * m * m, 1).ToString(CultureInfo.InvariantCulture))) + TaiMat(boXoay)
                        + " (buồng chỉ chứa thang xoay, ngoài bậc không còn ô 1,5 x 1,5 m: không đặt đầu báo; cần rải thì vẽ polyline kín " + LAYER_VUNG + " quanh phòng rồi chọn lại).");
                    GhiBo(tuy, boXoay, "buồng thang");
                }
                // L7 (người dùng duyệt 19/11, nhà văn phòng 2 Quyết Thắng): thang bộ trong phòng khoét ra như lỗ thông tầng, cạnh vuông theo hộp ký hiệu thang,
                // cạnh hộp cách tường ≤ 0,3 m nắn ra sát tường. Thang chiếm ≥ 50 % phòng = buồng thang (người dùng 16/11: không đặt đầu báo): bỏ cả phòng.
                List<Point2d[]> thangBo = nhanThem.ThangBo.Concat(nhanThem.ThangKhuat).ToList();
                if (v.he == "BC" && thangBo.Count + nhanThem.CumThang.Count + nhanThem.RongNghi.Count > 0)
                {
                    List<string> khoet = new List<string>(), buong = new List<string>();
                    List<List<Point2d>> conT = new List<List<Point2d>>(), boT = new List<List<Point2d>>();
                    int haiVe = 0; // buồng thang chỉ đủ 50 % khi cộng hai vế (in thang_2_ve=)
                    int buongHaiN = 0; // buồng thang 2 vế phủ trọn bề ngang, chiếu nghỉ hai đầu (in buong_2_ve=)
                    // 30/11 (hình phòng, buồng thang 2 vế nét rời): hai vế song song cách ≤ 0,3 m, cùng chiều dài bậc (bề hộp theo phương kề nhau lệch ≤ 5 cm),
                    // chồng ≥ 80 % theo phương kia = một thang: luật 50 % xét trên TỔNG hai vế (trước: từng vế 4,3 m² < 50 % buồng 14,2 m², buồng còn vùng 9,9 m²).
                    Func<Point2d[], Point2d[], bool> doiVe = (p, q) =>
                    {
                        double kh = 0.3 / m, e5 = 0.05 / m;
                        double px = p[1].X - p[0].X, py = p[1].Y - p[0].Y, qx = q[1].X - q[0].X, qy = q[1].Y - q[0].Y;
                        double gx = Math.Max(p[0].X, q[0].X) - Math.Min(p[1].X, q[1].X), gy = Math.Max(p[0].Y, q[0].Y) - Math.Min(p[1].Y, q[1].Y);
                        return (gx >= -e5 && gx <= kh && -gy >= 0.8 * Math.Min(py, qy) && Math.Abs(px - qx) <= e5)
                            || (gy >= -e5 && gy <= kh && -gx >= 0.8 * Math.Min(px, qx) && Math.Abs(py - qy) <= e5);
                    };
                    // Vế thang xiên (ThangXoay): khoét / tính diện tích theo 4 góc thật, làm trong hệ trục của vế (u dọc bậc) rồi xoay về.
                    Func<Point2d[], double> dtVe = h => { Point2d[] g4; return nhanThem.ThangXoay.TryGetValue(h, out g4) ? Math.Abs(DienTichDaGiac(g4.ToList())) * m * m
                        : (h[1].X - h[0].X) * (h[1].Y - h[0].Y) * m * m; };
                    Queue<List<Point2d>> cho = new Queue<List<Point2d>>(vung);
                    HashSet<List<Point2d>> daTach = new HashSet<List<Point2d>>(); // vùng đã tách bởi thang: các mảnh thay nó
                    List<VeBac> rongNghi = new List<VeBac>(nhanThem.RongNghi); // dãy rộng như vế thang mà không có dấu thang, kể cả dãy chỉ có dấu ở vế nằm vùng khác
                    // luật 8(h): vế thang có mặt cắt nằm trong phòng
                    Func<Point2d[], bool> laCat = h => thangCat != null && thangCat.Any(c => Math.Min(c[1].X, h[1].X) > Math.Max(c[0].X, h[0].X) && Math.Min(c[1].Y, h[1].Y) > Math.Max(c[0].Y, h[0].Y)
                        && (Math.Min(c[1].X, h[1].X) - Math.Max(c[0].X, h[0].X)) * (Math.Min(c[1].Y, h[1].Y) - Math.Max(c[0].Y, h[0].Y)) >= 0.5 * (h[1].X - h[0].X) * (h[1].Y - h[0].Y));
                    while (cho.Count > 0)
                    {
                        List<Point2d> z = cho.Dequeue(), kq = z;
                        bool bo = false;
                        List<string> phuBac = new List<string>();
                        if (xGom.Any(o => !xLen.Contains(o) && TrongDaGiac(z, TamO(o)))) { conT.Add(z); continue; } // vùng khu ô X tầng trên cùng (8d) ôm cả thang: không khoét, không bỏ
                        Func<Point2d[], bool> trongZ = h =>
                        {
                            // thang 2 vế: tâm hộp rơi vào tường giữa hai vế (vùng buồng thang ôm tường giữa thành chữ U, TESTVUNGBCHAY tầng 1 trục 1–2):
                            // xét cả tâm hai nửa hộp theo cạnh ngắn
                            bool ngH = h[1].X - h[0].X <= h[1].Y - h[0].Y;
                            double xc = (h[0].X + h[1].X) / 2, yc = (h[0].Y + h[1].Y) / 2, dx4 = ngH ? (h[1].X - h[0].X) / 4 : 0, dy4 = ngH ? 0 : (h[1].Y - h[0].Y) / 4;
                            return new[] { new Point2d(xc, yc), new Point2d(xc - dx4, yc - dy4), new Point2d(xc + dx4, yc + dy4) }.Any(q => TrongDaGiac(kq, q));
                        };
                        // Vế thang vẽ nét khuất (phần trên mặt cắt, 27/12): phòng có tên thì gầm thang là phòng (luật 8(h)), không khoét, không bỏ; vùng khác thì hộp vế khuất thay khúc nét liền nằm trong nó.
                        bool tenZ = coTenPhong(z);
                        List<Point2d[]> thangZ = tenZ ? nhanThem.ThangBo : thangBo.Where(h => !nhanThem.ThangKhuat.Any(o => o != h && o[0].X <= h[0].X && o[0].Y <= h[0].Y && o[1].X >= h[1].X && o[1].Y >= h[1].Y)).ToList();
                        Func<List<List<Point2d>>> dsKhac = () => vung.Concat(cho).Concat(conT).Where(z2 => z2 != z && !boT.Contains(z2) && !daTach.Contains(z2)
                            && !thangBo.Any(h2 => TrongDaGiac(z2, h2[0] + (h2[1] - h2[0]) * 0.5) && dtVe(h2) >= 0.5 * Math.Abs(DienTichDaGiac(z2)) * m * m)).ToList();
                        Func<Func<List<Point2d>, bool>> dungLaPhong = () =>
                        {
                            List<List<Point2d>> khac = nkSoat == null ? null : dsKhac();
                            return g => coTenPhong(g) || nhanThem.TenChu.Any(p => TrongDaGiac(g, p)) || (nkSoat != null
                                ? nkSoat.Cau.Any(q => TuaKinh(g, q, m) && (CauCoCua(nkSoat, q) && !LaCuaSo(nkSoat, q) || q[1].GetDistanceTo(q[2]) * m >= 0.6 && khac.Any(z2 => TuaKinh(z2, q, m))))
                                : nhanThem.Cua.Any(c => c[0].X <= g.Max(p => p.X) + 0.25 / m && c[1].X >= g.Min(p => p.X) - 0.25 / m && c[0].Y <= g.Max(p => p.Y) + 0.25 / m && c[1].Y >= g.Min(p => p.Y) - 0.25 / m));
                        };
                        // hạng của mảnh còn lại quanh thang (KhoetCum): 3 có tên, 2 có cửa hay miệng sang vùng khác, 1 có cửa mà bên kia không có vùng, 0 không có gì
                        Func<Func<List<Point2d>, int>> dungHang = () =>
                        {
                            List<List<Point2d>> khac = dsKhac();
                            Func<List<Point2d>, bool> laPhong = dungLaPhong();
                            Func<List<Point2d>, Point2d[], bool> satCua = (f, h) => new[] { new Point2d((h[0].X + h[1].X) / 2, h[0].Y), new Point2d((h[0].X + h[1].X) / 2, h[1].Y), new Point2d(h[0].X, (h[0].Y + h[1].Y) / 2),
                                new Point2d(h[1].X, (h[0].Y + h[1].Y) / 2) }.Any(p => TrongDaGiac(f, p) || CachVien(f, p) <= 0.25 / m);
                            return g => coTenPhong(g) || nhanThem.TenChu.Any(p => TrongDaGiac(g, p)) ? 3
                                : (nkSoat != null ? nkSoat.Cau.Any(q => TuaKinh(g, q, m) && (CauCoCua(nkSoat, q) && !LaCuaSo(nkSoat, q) || q[1].GetDistanceTo(q[2]) * m >= 0.6) && khac.Any(z2 => TuaKinh(z2, q, m)))
                                    : nhanThem.Cua.Any(h => satCua(g, h) && khac.Any(z2 => satCua(z2, h)))) ? 2 : laPhong(g) ? 1 : 0;
                        };
                        // Cụm thang có dấu (29/12, CumThang.cs): khoét trọn các vế và giếng một lần, cụm từ 1/2 vùng là buồng thang (vùng có tên mà thang là vế rộng thì chỉ khoét). Vế của cụm không xét lại bên dưới.
                        List<List<Point2d>> daCum = new List<List<Point2d>>();
                        foreach (CumBac c0 in nhanThem.CumThang)
                        {
                            CumBac c = CumTrongVung(c0, v0 => trongZ(v0.Hop), m);
                            if (c == null) { rongNghi.AddRange(c0.Ve.Where(v0 => v0.Rong && !rongNghi.Contains(v0) && trongZ(v0.Hop)).ToList()); continue; }
                            if (c.Ve.Any(v0 => laCat(v0.Hop)) || xThang.Any(o => TrongDaGiac(z, TamO(o)) && NuaTrong(z, o))) continue;
                            List<Point2d> vien;
                            List<List<Point2d>> chieu = new List<List<Point2d>>(), con = KhoetCum(kq, c, m, dungHang(), chieu, out vien);
                            if (thangSan.Any(h => TrongDaGiac(vien, h[0] + (h[1] - h[0]) * 0.5))) continue;
                            Func<List<Point2d>, double> dtM = g => Math.Abs(DienTichDaGiac(g)) * m * m;
                            string taiCum = "@" + ToaDoGon(DiemTrongMat(vien));
                            if (con == null) { if (c.Rong) phuBac.Add(Math.Round(dtM(vien), 1).ToString(CultureInfo.InvariantCulture) + taiCum + SOAT_PHU_BAC); continue; }
                            double dtTruoc = dtM(kq), dtCum = dtTruoc - con.Concat(chieu).Sum(dtM);
                            daCum.Add(vien);
                            tuy.CumKhoet.Add(vien); tuy.CumKhoet.AddRange(chieu);
                            double conVe = dtTruoc; // cụm toàn vế hẹp: luật 1/2 vùng xét từng vế như đường cũ, không tính giếng, kẻo sảnh tầng trước thang mất cả vùng
                            // block thang choán từ 1/2 vùng vẫn là buồng thang như ở dưới (trường học khung 6, block 22,2 trong 35,3 m²); vế rộng thì chỉ khoét, hộp block hay thò ra sảnh
                            bool buongKhoi = !c.Rong && thangZ.Any(h => !nhanThem.ThangHuong.ContainsKey(h) && trongZ(h) && TrongDaGiac(vien, h[0] + (h[1] - h[0]) * 0.5) && dtVe(h) >= 0.5 * dtTruoc);
                            bo = con.Count == 0 || buongKhoi || (c.Rong ? !tenZ && dtCum >= 0.5 * dtTruoc : c.Ve.Any(v0 => { double a = (v0.U1 - v0.U0) * (v0.N1 - v0.N0) * m * m; conVe -= a; return a >= 0.5 * (conVe + a); }));
                            double mat0 = bo ? dtTruoc : dtTruoc - con.Sum(dtM);
                            if (c.Rong && mat0 >= 1) soatBo.Add(Math.Round(mat0, 1).ToString(CultureInfo.InvariantCulture) + taiCum + SOAT_THANG_RONG);
                            if (bo) { buong.Add(Math.Round(dtTruoc, 1).ToString(CultureInfo.InvariantCulture)); break; }
                            khoet.Add(Math.Round(dtCum, 1).ToString(CultureInfo.InvariantCulture));
                            tuy.ThangKhoet.Add(vien);
                            foreach (List<Point2d> g in chieu) { boT.Add(g); tuy.ThangKhoet.Add(g); buong.Add(Math.Round(dtM(g), 1).ToString(CultureInfo.InvariantCulture)); if (dtM(g) >= 1 && !c.Rong) soatBo.Add(ChoSoat(g, m) + SOAT_CHIEU_NGHI); }
                            if (con.Count + chieu.Count > 1) daTach.Add(z);
                            foreach (List<Point2d> g in con.Skip(1)) cho.Enqueue(g);
                            kq = con[0];
                        }
                        foreach (Point2d[] h in thangZ)
                        {
                            if (bo) break;
                            if (!trongZ(h) || daCum.Any(o => TrongDaGiac(o, h[0] + (h[1] - h[0]) * 0.5))) continue;
                            if (xThang.Any(o => TrongDaGiac(z, TamO(o)) && NuaTrong(z, o))) continue; // 24/12 L5 (b); thang từ 1/2 ô đã loại ở ThangTrongOX
                            List<Point2d[]> ve2 = thangZ.Where(h2 => h2 != h && doiVe(h, h2) && trongZ(h2)).ToList();
                            double dtZ = Math.Abs(DienTichDaGiac(kq)) * m * m, dtH = dtVe(h) + ve2.Sum(h2 => dtVe(h2));
                            // Sửa vòng 1 (review 01/12 mục 8, soát S6; khung 7 tầng 2 buồng 2,7 x 6 m, hai vế 2,7 + 2,4 m² = 31 %, chiếu nghỉ 1,5 / 2,1 m còn vùng
                            // 11,16 / 10,35): thang 2 vế phủ trọn bề ngang phòng (hộp hai vế ≥ 90 % bề ngang, đo vuông góc vế) và phần dọc vế còn lại
                            // mỗi đầu ≤ 1 lần bề ngang (chiếu nghỉ) = BUỒNG THANG: bỏ cả phòng như luật 50 %. Vùng có tên phòng (24/12, như LaBuongThang), hoặc một đầu dài hơn, thì không áp mà khoét một lần
                            // cả hai vế lẫn chiếu nghỉ (đầu ngắn hơn, không có tên, ≤ 1 lần bề ngang; phòng có tên ≤ 0,65 lần = 1,3 lần bề rộng một vế, dài hơn là phần nhà sau thang): khoét từng vế thì phòng đứt đôi, KhoetHop trả null, vế sau còn trong vùng.
                            bool buongHai = false;
                            Point2d[] hK = h; // hộp khoét
                            if (dtH < 0.5 * dtZ && ve2.Count > 0 && !nhanThem.ThangXoay.ContainsKey(h))
                            {
                                Point2d[][] ves = new[] { h }.Concat(ve2).ToArray();
                                double ux0 = ves.Min(q => q[0].X), uy0 = ves.Min(q => q[0].Y), ux1 = ves.Max(q => q[1].X), uy1 = ves.Max(q => q[1].Y);
                                double zx0 = kq.Min(q => q.X), zy0 = kq.Min(q => q.Y), zx1 = kq.Max(q => q.X), zy1 = kq.Max(q => q.Y);
                                bool keX = Math.Max(h[0].X, ve2[0][0].X) - Math.Min(h[1].X, ve2[0][1].X) >= -0.05 / m; // hai vế cạnh nhau theo x: vế chạy dọc y
                                double rong = keX ? zx1 - zx0 : zy1 - zy0, phu = keX ? ux1 - ux0 : uy1 - uy0, d0 = keX ? uy0 - zy0 : ux0 - zx0, d1 = keX ? zy1 - uy1 : zx1 - ux1;
                                if (phu >= 0.9 * rong && !coTenPhong(z)) buongHai = Math.Max(d0, d1) <= rong;
                                if (phu >= 0.9 * rong && !buongHai)
                                    hK = new[] { new { D = d0, H = new[] { new Point2d(keX ? ux0 : zx0, keX ? zy0 : uy0), new Point2d(ux1, uy1) } }, new { D = d1, H = new[] { new Point2d(ux0, uy0), new Point2d(keX ? ux1 : zx1, keX ? zy1 : uy1) } } }
                                        .Where(q => q.D <= (coTenPhong(z) ? 0.65 : 1) * rong && !coTenPhong(new List<Point2d> { q.H[0], new Point2d(q.H[1].X, q.H[0].Y), q.H[1], new Point2d(q.H[0].X, q.H[1].Y) })).OrderBy(q => q.D).Select(q => q.H).FirstOrDefault() ?? h;
                            }
                            if (dtH >= 0.5 * dtZ || buongHai)
                            {
                                bo = true; buong.Add(Math.Round(dtZ, 1).ToString(CultureInfo.InvariantCulture));
                                if (ve2.Count > 0 && dtVe(h) < 0.5 * dtZ) haiVe++;
                                if (buongHai) buongHaiN++;
                                if (dtZ >= 1 && ve2.Concat(new[] { h }).Any(nhanThem.ThangKhuat.Contains)) soatBo.Add(ChoSoat(kq, m) + SOAT_THANG_KHUAT);
                                break;
                            }
                            // luật 8(h): vế thang có mặt cắt nằm trong phòng (gầm thang là phòng): không khoét (buồng thang ≥ 50 % ở trên vẫn bỏ)
                            if (laCat(h)) continue;
                            if (thangSan.Contains(h)) continue; // tầng này có sàn che khoang thông tầng bên dưới (24/12)
                            Point2d[] g4;
                            List<Point2d> t, goc; // goc: 4 góc hộp khoét
                            if (nhanThem.ThangXoay.TryGetValue(h, out g4))
                            {
                                Vector2d u = (g4[1] - g4[0]).GetNormal();
                                Func<Point2d, Point2d> vao = p => new Point2d(u.X * p.X + u.Y * p.Y, -u.Y * p.X + u.X * p.Y), ra = p => new Point2d(u.X * p.X - u.Y * p.Y, u.Y * p.X + u.X * p.Y);
                                List<Point2d> zl = kq.Select(vao).ToList();
                                Point2d[] hl = { new Point2d(g4.Min(p => vao(p).X), g4.Min(p => vao(p).Y)), new Point2d(g4.Max(p => vao(p).X), g4.Max(p => vao(p).Y)) };
                                hl = NanHop(zl, hl, 0.3 / m, 0.01 / m);
                                goc = GocHop(hl).Select(ra).ToList();
                                t = KhoetHop(zl, hl, 0.002 / m);
                                if (t != null) t = t.Select(ra).ToList();
                            }
                            else
                            {
                                hK = NanHop(kq, hK, 0.3 / m, 0.01 / m);
                                goc = GocHop(hK);
                                t = KhoetHop(kq, hK, 0.002 / m);
                            }
                            if (t == null && nkSoat != null) t = TruThangVach(nkSoat, kq, goc);
                            // Thang chắn hết bề ngang vùng (27/12): phần sau thang là chiếu nghỉ thì bỏ theo thang, còn lại mỗi phần một vùng.
                            // Chỉ vế đọc từ nét bậc (ThangRoi, cả nét trong block): hộp bao của block rộng hơn thang khi có nét chỉ dẫn thò ra hay nhà xoay, chắn hết phòng dù cạnh thang còn lối đi.
                            Vector2d huong;
                            if (t == null && !nhanThem.ThangXoay.ContainsKey(h) && nhanThem.ThangHuong.TryGetValue(h, out huong))
                            {
                                List<Point2d[]> veRoi = thangZ.Where(nhanThem.ThangHuong.ContainsKey).ToList();
                                Point2d[] cum = CumVe(hK, veRoi, m);
                                double sauCn = 1.3 * veRoi.Where(q => q[0].X >= cum[0].X && q[0].Y >= cum[0].Y && q[1].X <= cum[1].X && q[1].Y <= cum[1].Y).Concat(new[] { h })
                                    .Max(q => Math.Abs(nhanThem.ThangHuong[q].X) * (q[1].X - q[0].X) + Math.Abs(nhanThem.ThangHuong[q].Y) * (q[1].Y - q[0].Y));
                                Func<List<Point2d>, bool> laPhong = dungLaPhong();
                                List<List<Point2d>> chieu = new List<List<Point2d>>(), manh = TachBoiThang(kq, goc, huong, sauCn, m, laPhong, chieu);
                                if (manh != null)
                                {
                                    t = manh[0]; daTach.Add(z);
                                    foreach (List<Point2d> g in manh.Skip(1)) { cho.Enqueue(g); dtZ -= Math.Abs(DienTichDaGiac(g)) * m * m; }
                                    foreach (List<Point2d> g in chieu) { boT.Add(g); tuy.ThangKhoet.Add(g); double a = Math.Abs(DienTichDaGiac(g)) * m * m; dtZ -= a; buong.Add(Math.Round(a, 1).ToString(CultureInfo.InvariantCulture)); if (a >= 1) soatBo.Add(ChoSoat(g, m) + SOAT_CHIEU_NGHI); }
                                }
                            }
                            if (t == null)
                            {
                                if (dtVe(h) >= 1) phuBac.Add(Math.Round(dtVe(h), 1).ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(goc[0] + (goc[2] - goc[0]) * 0.5) + SOAT_PHU_BAC);
                                continue;
                            }
                            double dtK = Math.Round(dtZ - Math.Abs(DienTichDaGiac(t)) * m * m, 1);
                            khoet.Add(dtK.ToString(CultureInfo.InvariantCulture));
                            if (dtK >= 1 && nhanThem.ThangKhuat.Contains(h)) soatBo.Add(dtK.ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(goc[0] + (goc[2] - goc[0]) * 0.5) + SOAT_THANG_KHUAT);
                            kq = t;
                            tuy.ThangKhoet.Add(goc);
                        }
                        if (!bo) soatBo.AddRange(phuBac.Distinct()); // hai vế khoét chung một hộp: một dòng
                        (bo ? boT : conT).Add(kq);
                    }
                    vung = conT;
                    // dãy rộng như vế thang mà không có dấu thang (ghế băng, kệ, gạch lát, hoặc thang vẽ thiếu mũi tên): giữ vùng, để người soát
                    soatBo.AddRange(rongNghi.Where(r => vung.Any(z => TrongDaGiac(z, r.Hop[0] + (r.Hop[1] - r.Hop[0]) * 0.5))).Select(r => Math.Round((r.U1 - r.U0) * (r.N1 - r.N0) * m * m, 1).ToString(CultureInfo.InvariantCulture)
                        + "@" + ToaDoGon(r.Hop[0] + (r.Hop[1] - r.Hop[0]) * 0.5) + SOAT_RONG_NGHI));
                    if (khoet.Count > 0) ed.WriteMessage("\n[TKPCCC] khoet_thang=" + khoet.Count + " m2=" + string.Join(",", khoet) + " (thang bộ trong phòng khoét ra như lỗ thông tầng: không đặt đầu báo trên thang).");
                    if (buong.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_buong_thang=" + buong.Count + " m2=" + string.Join(",", buong) + TaiMat(boT) + " (thang bộ chiếm ≥ 50 % phòng = buồng thang: không đặt đầu báo; cần rải thì vẽ polyline kín " + LAYER_VUNG + " quanh phòng rồi chọn lại)."
                        + (haiVe > 0 ? " thang_2_ve=" + haiVe + " (thang hai vế song song: xét 50 % trên tổng hai vế)." : "")
                        + (buongHaiN > 0 ? " buong_2_ve=" + buongHaiN + " (hai vế phủ trọn bề ngang phòng, phần còn lại là chiếu nghỉ hai đầu: buồng thang)." : ""));
                    GhiBo(tuy, boT, "buồng thang");
                }
                // Người dùng 28/11 (TESTVUNGBCHAY tầng 1 trục 4–5/B–C): sảnh trước thang bộ giữa hai cửa đối nhau bị khe khép ngang sảnh (má cửa ngắn thẳng hàng,
                // tường giữa hai vế thang thẳng hàng tường dưới) cắt vụn, không mảnh nào thành vùng. Chưa tự dựng (thử nhận má cửa làm sảnh lửng nuốt chiếu
                // nghỉ): chỉ báo cụm mặt nhỏ (≥ 0,3 m², rộng TB ≥ 0,25 m) sát hộp thang bộ (≤ 0,6 m, không chồng hộp), ngoài mọi vùng, tổng ≥ 1,5 m².
                if (tatCa && v.he == "BC" && nhanThem.ThangBo.Count > 0)
                {
                    double ganT = 0.6 / m, ganC = 0.5 / m;
                    List<List<Point2d>> vun = mat.Where(f0 =>
                    {
                        double a0 = Math.Abs(DienTichDaGiac(f0)) * m * m, p0 = 0;
                        for (int i = 0; i < f0.Count; i++) p0 += f0[i].GetDistanceTo(f0[(i + 1) % f0.Count]) * m;
                        if (a0 < 0.3 || a0 > 6 || 2 * a0 / p0 < 0.25) return false;
                        Point2d c0 = DiemTrongMat(f0);
                        double x0 = f0.Min(q => q.X), y0 = f0.Min(q => q.Y), x1 = f0.Max(q => q.X), y1 = f0.Max(q => q.Y);
                        return !vung.Concat(boSanhBo).Any(z => TrongDaGiac(z, c0)) && !khuKhong.Any(q => TrongDaGiac(f0, q)) && !nhanThem.VatDung.Any(q => TrongDaGiac(f0, q))
                            && !xKhong.Concat(xVung).Any(o => TrongDaGiac(o, c0))
                            && nhanThem.ThangBo.Any(h => h[0].X <= x1 + ganT && h[1].X >= x0 - ganT && h[0].Y <= y1 + ganT && h[1].Y >= y0 - ganT)
                            && !nhanThem.ThangBo.Any(h => h[0].X < x1 && h[1].X > x0 && h[0].Y < y1 && h[1].Y > y0);
                    }).ToList();
                    int[] cumV = CumPhong(vun, ganC);
                    List<string> ghiV = new List<string>();
                    foreach (IGrouping<int, int> g in Enumerable.Range(0, vun.Count).GroupBy(i => cumV[i]))
                    {
                        double aC = g.Sum(i => Math.Abs(DienTichDaGiac(vun[i]))) * m * m;
                        if (aC < 1.5) continue;
                        double cx = g.Average(i => DiemTrongMat(vun[i]).X), cy = g.Average(i => DiemTrongMat(vun[i]).Y);
                        matHep.RemoveAll(f0 => g.Any(i => TrongDaGiac(vun[i], DiemTrongMat(f0)))); // đã in ở đây: không in lại ở bo_mat_hep
                        ghiV.Add(Math.Round(aC, 1).ToString(CultureInfo.InvariantCulture) + "@" + Math.Round(cx).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(cy).ToString(CultureInfo.InvariantCulture));
                    }
                    if (ghiV.Count > 0) ed.WriteMessage("\n[TKPCCC] sanh_thang_bo_vun=" + ghiV.Count + " m2=" + string.Join(";", ghiV)
                        + " (sảnh trước thang bộ bị khe khép ngang cắt vụn, chưa thành vùng: kiểm lại; cần rải thì bấm điểm trong sảnh hoặc vẽ polyline kín " + LAYER_VUNG + ").");
                }
                // 24/12 (người dùng "ê, phòng giặt không lấy vùng nha"): phòng giặt như WC, không đầu báo, không đầu phun. Bỏ sau mọi bước gộp, làm gọn: phòng kề giữ nguyên đỉnh.
                // Chữ chỉ nằm trong mặt nhỏ hơn 1/2 vùng (không có ranh tách hẳn), vùng còn tên khác (cả BẾP, GARA, SẢNH, HÀNH LANG không có chữ PHÒNG) hay > 150 m² (như chữ WC): giữ, đưa vào can_soat.
                // MÁY GIẶT, MÁY SẤY, GIẬT CẤP, ghi chú xét ĐẦU chữ (cao độ, vật liệu, diện tích, mã cửa, LAN CAN, VÁCH KÍNH: COS -0.05, GẠCH, TRẦN, DT: 4,5 m2, SÀN -50, CỬA D3, DW1a; đọc trọn từ: TRANG ĐIỂM, SẢNH, SẢN XUẤT, CỬA HÀNG vẫn là tên) không phải tên phòng; chữ khu bỏ (VỆ SINH) thì hai khu cùng không vùng.
                // Chữ BAN CÔNG, LÔ GIA (LaTenBanCong, 24/12): cùng luật.
                tuy.TenKhoang = nhanThem.TenKhoang.Where(p => !nhanThem.ChuLaKhu.Contains(p)).ToList(); // mọi hệ, kể cả đèn: boDung cần
                if (tatCa && (v.he == "BC" || v.he == "SPR"))
                {
                    List<List<Point2d>> boGiat = new List<List<Point2d>>(), boBanCong = new List<List<Point2d>>(), boBe = new List<List<Point2d>>();
                    foreach (List<Point2d> f0 in vung)
                    {
                        List<KeyValuePair<List<Point2d>, string>> cg = nhanThem.TenHop.Where(h => LaTenKhongVung(h.Value) && TrongDaGiac(f0, nhanThem.ChuO(h.Key))).ToList();
                        if (cg.Count == 0)
                        {
                            // Chữ bể, hố ga: ô kín thật (không cửa, không ô mở nào) thì bỏ; bể thường nằm DƯỚI sàn gara, kho, hầm xe nên còn lại giữ vùng. Chữ NGẦM, TỰ HOẠI, PHỐT nói rõ là dưới sàn; HỐ GA, HỐ THU chỉ vài m².
                            List<string> cb = nhanThem.ChuTho.Where(c => LaTenBe(c.Value) && TrongDaGiac(f0, c.Key)).Select(c => BoDau(BoVni(c.Value))).ToList();
                            if (cb.Count == 0) continue;
                            double aB = Math.Abs(DienTichDaGiac(f0)) * m * m;
                            if (aB <= 150 && !coTenKhac(f0) && !cb.Any(c => RX.Regex.IsMatch(c, @"(?<!\p{L})(ngam|tu\s+hoai|phot)(?!\p{L})") || aB > 10 && RX.Regex.IsMatch(c, @"^\W*ho\s")) && LaOKin(f0, nhanThem, nkSoat, m)) boBe.Add(f0);
                            else soatBo.Add(ChoSoat(f0, m) + " có chữ bể, hố ga: dưới sàn thì giữ, là ngăn bể thì xoá vùng");
                            continue;
                        }
                        bool giat = LaPhongGiat(cg[0].Value);
                        string ten = giat ? "phòng giặt" : "ban công, lô gia";
                        Point2d pG = nhanThem.ChuO(cg[0].Key);
                        double a0 = Math.Abs(DienTichDaGiac(f0));
                        string dt0 = Math.Round(a0 * m * m, 1).ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(pG) + " ";
                        List<Point2d> oG = mat.Where(x => Math.Abs(DienTichDaGiac(x)) * m * m >= 1 && TrongDaGiac(x, pG)).OrderBy(x => Math.Abs(DienTichDaGiac(x))).FirstOrDefault();
                        if (a0 * m * m <= 150 && !coTenKhac(f0) && (oG == null || DtChung(f0, oG) >= 0.5 * a0))
                        {
                            (giat ? boGiat : boBanCong).Add(f0);
                            // VÁCH KÍNH trong ô vừa bỏ: có khi là ranh máy không nhận ra, phòng chỉ ghi số (không phải tên) gộp với ban công nên bị bỏ theo
                            if (nhanThem.ChuTho.Any(c => TrongDaGiac(f0, c.Key) && RX.Regex.IsMatch(BoDau(BoVni(c.Value)), @"^\W*vach(?!\p{L})")))
                                soatBo.Add(dt0 + "đã bỏ vì chữ " + ten + ", trong ô có chữ VÁCH: nếu gộp cả phòng thì tách ra rồi rải phần phòng");
                            // lô gia sâu 0,7 m mà vách ngăn chỉ có cửa đi, cửa sổ thì cách cũ gộp với phòng ngủ rồi bỏ cả hai (29/12); phòng trọ ghi số, góc phơi ghi GIẶT PHƠI cũng vậy
                            else if ((!giat || nhanThem.SoPhong.Any(p => TrongDaGiac(f0, p))) && LotOVuong(f0, new List<List<Point2d>>(), 2.4 / m)) soatBo.Add(dt0 + "đã bỏ vì chữ " + ten + " mà rộng như phòng: gộp cả phòng thì bấm vùng");
                        }
                        else soatBo.Add(dt0 + ten + " chung vùng với chữ tên khác: là phòng khác thì tách ra rồi xoá phần " + ten + ", chỉ là ghi chú thì xoá vùng");
                    }
                    vung = vung.Where(f0 => !boGiat.Contains(f0) && !boBanCong.Contains(f0) && !boBe.Contains(f0)).ToList();
                    // Còn vùng mà có chữ sân: phòng mở suốt ra sân, sân rộng quá ngưỡng L5; SÂN THƯỢNG, SÂN PHƠI, SÂN CHƠI có khi có mái che (22/12: không quyết bằng chữ): giữ vùng, nhắc người xem
                    foreach (List<Point2d> f0 in vung)
                    {
                        bool san = nhanThem.KhuTen.Any(kv => kv.Value == "sân" && TrongDaGiac(f0, kv.Key));
                        if (san && coTenKhac(f0)) soatBo.Add(ChoSoat(f0, m) + " phòng thông với sân: tách phần sân ra rồi xoá");
                        else if (san || nhanThem.ChuTho.Any(c => RX.Regex.IsMatch(ChuanTen(c.Value), "^SAN(THUONG|PHOI|CHOI)") && TrongDaGiac(f0, c.Key))) soatBo.Add(ChoSoat(f0, m) + " sân, sân thượng: hở trời thì xoá vùng");
                    }
                    tuy.ChuSan = nhanThem.KhuTen.Where(kv => kv.Value == "sân").Select(kv => kv.Key).ToList();
                    // LY_DO_SOAT dò cụm từ: câu này không được có "chỉ ", "đã bỏ"
                    soatBo.AddRange(giuThang.Select(g => vung.FirstOrDefault(z => PhanTrong(z, g) >= 0.5 || PhanTrong(g, z) >= 0.5)).Where(z => z != null).Select(z => ChoSoat(z, m) + " hành lang có khu thang: là buồng thang thì xoá vùng"));
                    // vùng hẹp không tên mà mép ngoài là dải kính, bên kia không còn mặt nào: lan can kính vẽ như vách kính, ban công / hành lang bên khép thành vùng
                    // chữ như tenKhac trừ HÀNH LANG, DỐC 1% (ghi chú không tính); bề rộng quy về chữ nhật cùng diện tích, chu vi như SanTamCap: ban công chữ L cũng báo
                    List<Point2d> chuTen = tenKhac.Except(nhanThem.ChuTho.Where(c => ChuanTen(c.Value).Contains("HANHLANG") || RX.Regex.IsMatch(BoDau(BoVni(c.Value)), @"^\W*doc(?=\W*(\d|i\s*=|$))")).Select(c => c.Key)).ToList();
                    tuy.ChuTen = chuTen;
                    Func<List<Point2d>, double> rongQuy = f0 => { double nua = ChuVi(f0) / 2; return (nua - Math.Sqrt(Math.Max(0, nua * nua - 4 * Math.Abs(DienTichDaGiac(f0))))) / 2; };
                    // buồng đệm, khu rửa tay không tên mà thiết bị nằm ngoài mép vùng, ở quầy hoặc trong các buồng xí mở ra đó (nhà hát, trường học, 29/12): không thấy thiết bị trong vùng nên còn vùng; giữ, nhắc xem.
                    // Từ ba thiết bị trong 1,2 m: phòng ngủ kề nhiều nhất hai WC. Phòng chỉ ghi số, hành lang có chữ thì không phải khu rửa tay
                    soatBo.AddRange(vung.Where(z => Math.Abs(DienTichDaGiac(z)) * m * m <= 20 && !chuTen.Concat(nhanThem.SoPhong).Concat(nhanThem.ChuHanhLang).Any(p => TrongDaGiac(z, p)) && nhanThem.HinhWc.Count(p => CachVong(z, p.Key) * m <= 1.2) >= 3
                        && !soatBo.Any(x => x.EndsWith(SOAT_CANH_WC) && TrongDaGiac(z, TaiDong(x)))).Select(z => ChoSoat(z, m) + SOAT_CANH_WC).ToList());
                    soatBo.AddRange(vung.Where(z => nhanThem.SoatX.Any(x => TrongDaGiac(x, DiemTrongMat(z)) || TrongDaGiac(z, DiemTrongMat(x)))).Select(z => ChoSoat(z, m) + SOAT_X_CUA));
                    // Ô X nhận theo mặt là suy đoán (nét chéo trong phòng cửa lùa, thang ở tầng giữa cũng ra như vậy): không bao giờ bỏ hay gộp im lặng
                    foreach (List<Point2d> x in nhanThem.XLon.Where(x => trongChon(TamO(x))))
                    {
                        List<Point2d> z = vung.FirstOrDefault(f0 => TrongDaGiac(f0, TamO(x)));
                        if (z == null) soatBo.Add(ChoSoat(x, m) + " có hai nét chéo, đã bỏ: là phòng thì bấm vùng");
                        else if (boO.Contains(x)) soatBo.Add(ChoSoat(z, m) + " có hai nét chéo, chưa trừ được: là lỗ thông tầng thì xoá vùng");
                        else if (motTang && (xGom.Contains(x) || xThang.Contains(x))) soatBo.Add(ChoSoat(z, m) + " gồm ô X và thang: không phải tầng trên cùng thì xoá vùng");
                    }
                    if (nkSoat != null) soatBo.AddRange(vung.Where(f0 => rongQuy(f0) * m <= 3 && !chuTen.Any(p => TrongDaGiac(f0, p))
                        && !nhanThem.TenHop.Any(h => nhanThem.TenThuoc(h.Key, f0)) && nkSoat.Kinh.Any(q =>
                    {
                        Point2d g = q[0] + (q[2] - q[0]) * 0.5;
                        Vector2d ra = (q[1] - q[0]) * 0.5; ra += ra.GetNormal() * (0.05 / m);
                        return new[] { ra, -ra }.Any(d => TrongDaGiac(f0, g + d) && !nkSoat.MatGoc.Any(x => TrongDaGiac(x, g - d)));
                    })).Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(DiemTrongMat(f0)) + SOAT_LAN_CAN));
                    if (boGiat.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_phong_giat=" + boGiat.Count + " m2=" + string.Join(",", boGiat.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                        + TaiMat(boGiat) + " (phòng có chữ tên phòng giặt: không vùng, không đầu báo, đầu phun, như WC; cần rải thì bấm điểm trong phòng đó).");
                    GhiBo(tuy, boGiat, "phòng giặt");
                    if (boBe.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_be=" + boBe.Count + " m2=" + string.Join(",", boBe.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                        + TaiMat(boBe) + " (ô kín không cửa có chữ BỂ NƯỚC, BỂ PCCC, HẦM PHÂN, HỐ GA: ngăn chứa, không vùng, không đầu báo, đầu phun; cần rải thì bấm điểm trong ô đó).");
                    GhiBo(tuy, boBe, "bể nước, hầm phân");
                    if (boBanCong.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_ban_cong=" + boBanCong.Count + " m2=" + string.Join(",", boBanCong.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                        + TaiMat(boBanCong) + " (ô có chữ BAN CÔNG, LÔ GIA: ngoài nhà, không vùng, không đầu báo, đầu phun; cần rải thì bấm điểm trong ô đó).");
                    GhiBo(tuy, boBanCong, "ban công, lô gia");
                }
                if (nkSoat != null) foreach (var g in nkSoat.MiengThe.GroupBy(x => x.Value).Where(x => x.All(y => vung.Any(f0 => HaiBenKinh(y.Key, m).All(p => TrongDaGiac(f0, p)))))) soatBo.Remove(g.Key); // nhánh ngắn đã nhập vào hành lang: không còn gì để soát
                soatBo.RemoveAll(x => (x.EndsWith(SOAT_PHU) || x.EndsWith(SOAT_DAI_HEP) || x.EndsWith(SOAT_HL_BEN) || x.EndsWith(SOAT_CANH_WC) || x.EndsWith(SOAT_SO_WC) || x.Contains(SOAT_THE)) && !vung.Any(f0 => TrongDaGiac(f0, TaiDong(x)))); // bước sau đã bỏ vùng đó (hành lang bên, lô gia): không còn gì để xoá
                matHep = matHep.Where(f0 => { Point2d c0 = DiemTrongMat(f0); return !vung.Concat(xKhong).Concat(xVung).Any(z => TrongDaGiac(z, c0)); }).ToList();
                if (matHep.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_mat_hep=" + matHep.Count + " m2=" + string.Join(",", matHep.Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture))) + TaiMat(matHep)
                    + " (khối cứng: mặt hẹp, buồng đệm hoặc mặt bao phòng khác, không vùng; cần rải thì bấm điểm trong ô đó).");
                GhiBo(tuy, matHep, "ô hẹp, buồng đệm");
                List<List<Point2d>> coSan = VungCoSan(db);
                if (coSan.Count > 0)
                {
                    // Hành lang lượt trước đã hợp, hoặc người dùng gộp, tách, kéo đỉnh: TheoVungCoSan so từng khúc nên khúc còn lại, có khi cả hành lang, bị vẽ chồng. Khúc đã có vùng vẽ sẵn phủ quá nửa thì lấy vùng đó;
                    // khúc chưa có thì vẫn vẽ (thà chồng một phần còn hơn mất vùng). Khung bao cả tầng (rộng quá 1,3 lần mọi khúc hành lang) không tính.
                    Func<List<Point2d>, bool> laKhuc = f0 => tuy.Nen != null && tuy.Nen.MiengHL.Any(q => TuaKinh(f0, q, m));
                    double dtKhuc = vung.Where(laKhuc).Sum(f0 => Math.Abs(DienTichDaGiac(f0)));
                    vung = TheoVungCoSan(vung, coSan, daCo);
                    foreach (List<Point2d> khuc in vung.Where(f0 => !daCo.Contains(f0) && laKhuc(f0)).ToList())
                    {
                        List<List<Point2d>> phu = coSan.Where(z => Math.Abs(DienTichDaGiac(z)) <= 1.3 * dtKhuc && Math.Abs(DtChung(khuc, z)) * m * m > 0.1).ToList();
                        if (phu.Sum(z => Math.Abs(DtChung(khuc, z))) <= 0.5 * Math.Abs(DienTichDaGiac(khuc))) continue;
                        vung.Remove(khuc);
                        vung.AddRange(phu.Where(daCo.Add));
                    }
                    if (tuy.Nen != null) tuy.Nen.MiengHL.RemoveAll(q => HaiBenKinh(q, m).Any(p => daCo.Any(z => TrongDaGiac(z, p)))); // vùng vẽ sẵn: không hợp với hành lang
                    if (daCo.Count > 0 && tuy.Them) ed.WriteMessage("\n[TKPCCC] them_da_co=" + daCo.Count + TaiMat(daCo) + " (phòng vừa bấm đã có vùng ở một phần: không thêm; kéo đỉnh vùng có sẵn hoặc vẽ tay polyline kín " + LAYER_VUNG + ").");
                    else if (daCo.Count > 0) ed.WriteMessage("\n[TKPCCC] theo_vung_co_san=" + daCo.Count + " (vùng " + LAYER_VUNG + " vẽ sẵn trong phòng: rải theo vùng đó, không vẽ chồng).");
                    if (tuy.Them)
                    {
                        List<List<Point2d>> chong = vung.Where(f0 => !daCo.Contains(f0) && coSan.Any(z => Math.Abs(DtChung(f0, z)) * m * m > 0.1)).ToList(); // 0,1 m²: như GhepCum
                        vung = vung.Where(f0 => !chong.Contains(f0)).ToList();
                        if (chong.Count > 0) ed.WriteMessage("\n[TKPCCC] them_chong=" + chong.Count + TaiMat(chong) + " (phòng vừa bấm đè lên vùng có sẵn: không thêm; kéo đỉnh vùng có sẵn hoặc vẽ tay polyline kín " + LAYER_VUNG + ").");
                    }
                }
                // Vùng = phòng (vẽ lên PCCC_VUNG); dầm sâu chia khoang bên trong (nét khoang layer PCCC_KHOANG_M2), như vùng vẽ sẵn.
                if (damSau.Count > 0)
                {
                    List<List<Point2d>> moi = new List<List<Point2d>>();
                    foreach (List<Point2d> z in vung)
                    {
                        List<List<Point2d>> kc = ChiaKhoang(z, damSau, 0.002 / m, m);
                        moi.AddRange(kc);
                        if (kc.Count > 1) foreach (List<Point2d> x in kc) khoangChia[x] = z;
                    }
                    vung = moi;
                    if (khoangChia.Count > 0) ed.WriteMessage("\n[TKPCCC] chia_khoang=" + khoangChia.Count + " (phòng tự dựng chia theo dầm sâu; nét khoang vẽ trên layer " + LAYER_KHOANG + ")");
                }
            }
            // L2 (người dùng duyệt 20/11, xưởng mái kèo): phòng lớn chia khoang giữa hai hàng vì kèo (tim hàng cột), như vùng AI đã vẽ; cả vùng tự dựng lẫn vùng vẽ sẵn.
            if (loaiTran == 3)
            {
                int soPhongMk = 0, soKhoangMk = 0;
                List<List<Point2d>> moiMk = new List<List<Point2d>>();
                List<List<Point2d>> maiCheMk = new List<List<Point2d>>(); // khoang bỏ vì chữ mái che / không có công năng: L5b lan sang phòng nhỏ sát nó
                foreach (List<Point2d> zMk in vung)
                {
                    // Review 21/11: phòng có tên phòng (văn phòng, phòng họp) giữ nguyên, không chia theo hàng cột mượn của xưởng bên (L3).
                    List<Point2d[]> vk = nhanThem.TenPhong.Any(p => TrongDaGiac(zMk, p)) ? new List<Point2d[]>() : DuongViKeo(zMk, nhanThem.Cot, m);
                    List<List<Point2d>> kcMk = vk.Count == 0 ? new List<List<Point2d>> { zMk } : ChiaKhoang(zMk, vk, 0.002 / m, m);
                    if (kcMk.Count >= 2)
                    {
                        // Thử 20/11: dải "KHU VỰC MÁI CHE" không có tường ngăn nằm trong phòng xưởng; sau khi chia, khoang ≤ 500 m² chứa tâm chữ khu (L5) thì bỏ.
                        // Review 20/11 (CHẶN 3): chỉ bỏ khoang ĐẦU / CUỐI theo phương chia, nhỏ hơn 0,9 x diện tích khoang trung vị (dải mái che đầu hồi như Quyết Thắng:
                        // 75,9 m² hình chữ L dài 10,3 m theo phương chia, khoang thường 120 m²);
                        // mái che dọc cạnh dài không tường ngăn thì chữ rơi vào khoang giữa chạy hết bề rộng xưởng: giữ, chỉ báo.
                        Vector2d nMk = (vk[0][1] - vk[0][0]).GetNormal().GetPerpendicularVector();
                        Func<List<Point2d>, double[]> chieu = x => new[] { x.Min(p => nMk.DotProduct(p.GetAsVector())), x.Max(p => nMk.DotProduct(p.GetAsVector())) };
                        double[] cPh = chieu(zMk);
                        List<double> dtMk = kcMk.Select(x => Math.Abs(DienTichDaGiac(x))).OrderBy(bMk => bMk).ToList();
                        double trungVi = dtMk[dtMk.Count / 2], biMk = 0.3 / m;
                        Func<List<Point2d>, bool> dauHep = x =>
                        {
                            double[] cx = chieu(x);
                            return (cx[0] <= cPh[0] + biMk || cx[1] >= cPh[1] - biMk) && Math.Abs(DienTichDaGiac(x)) < 0.9 * trungVi;
                        };
                        List<List<Point2d>> chuMk = kcMk.Where(x => DienTichDaGiac(x) * m * m <= 500 && nhanThem.KhuTen.Any(kv => TrongDaGiac(x, kv.Key))).ToList();
                        List<List<Point2d>> boMk = chuMk.Where(dauHep).ToList();
                        if (chuMk.Count > boMk.Count)
                            ed.WriteMessage("\n[TKPCCC] mai_keo chu_khu_khoang_giua=" + (chuMk.Count - boMk.Count) + " (chữ mái che / không công năng nằm ở khoang giữa xưởng: vẫn rải;"
                                + " khu đó không rải thì vẽ polyline kín " + LAYER_VUNG + " tách ra rồi chọn lại).");
                        if (boMk.Count > 0)
                        {
                            kcMk = kcMk.Where(x => !boMk.Contains(x)).ToList();
                            maiCheMk.AddRange(boMk.Where(x => nhanThem.KhuTen.Any(kv => TrongDaGiac(x, kv.Key) && (kv.Value == "mái che" || kv.Value == "không có công năng"))));
                            ed.WriteMessage("\n[TKPCCC] mai_keo bo_khoang_khu_ten=" + boMk.Count + " m2="
                                + string.Join(",", boMk.Select(x => Math.Round(DienTichDaGiac(x) * m * m, 1).ToString(CultureInfo.InvariantCulture))) + TaiMat(boMk));
                            GhiBo(tuy, boMk, "khu mái che");
                        }
                    }
                    moiMk.AddRange(kcMk);
                    if (kcMk.Count < 2) continue;
                    List<Point2d> chaMk;
                    if (khoangChia.TryGetValue(zMk, out chaMk)) khoangChia.Remove(zMk); else chaMk = zMk; // khoang dầm chia tiếp: không vẽ nét khoang cũ
                    foreach (List<Point2d> xMk in kcMk) khoangChia[xMk] = chaMk;
                    soPhongMk++;
                    soKhoangMk += kcMk.Count;
                }
                // L5b (người dùng 20/11 "Không rải", xưởng Quyết Thắng): "KHU VỰC MÁI CHE" phía nam bị nét chia thành nhiều mặt, chữ chỉ nằm trong một khoang.
                // Phòng ≤ 100 m² không có chữ tên nào (review 21/11: trước chỉ chữ "PHÒNG" giữ được, KHO 1 / KHO 2 bị bỏ), không phải khoang xưởng,
                // cách khoang mái che đã bỏ (hoặc phòng vừa bỏ theo luật này) ≤ 0,3 m thì bỏ theo.
                // shortcut: lan theo khoảng cách đỉnh – cạnh; kho nhỏ có tường dưới mái che mà không ghi chữ nào cũng bị bỏ (dòng lệnh báo m², bấm điểm để rải lại).
                double keMc = 0.3 / m;
                Func<List<Point2d>, List<Point2d>, bool> keNhau = (a0, b0) => a0.Any(p0 => CachVien(b0, p0) <= keMc) || b0.Any(p0 => CachVien(a0, p0) <= keMc);
                List<List<Point2d>> boKe = new List<List<Point2d>>();
                for (List<List<Point2d>> nguon = maiCheMk; nguon.Count > 0; )
                {
                    nguon = moiMk.Where(x => !boKe.Contains(x) && !khoangChia.ContainsKey(x) && Math.Abs(DienTichDaGiac(x)) * m * m <= 100
                        && !nhanThem.TenChu.Any(t0 => TrongDaGiac(x, t0)) && nguon.Any(y0 => keNhau(x, y0))).ToList();
                    boKe.AddRange(nguon);
                }
                if (boKe.Count > 0)
                {
                    moiMk = moiMk.Where(x => !boKe.Contains(x)).ToList();
                    ed.WriteMessage("\n[TKPCCC] mai_keo bo_ke_mai_che=" + boKe.Count + " m2=" + string.Join(",", boKe.Select(x => Math.Round(Math.Abs(DienTichDaGiac(x)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                        + TaiMat(boKe) + " (phòng nhỏ sát khu mái che không công năng: không đặt đầu báo; cần rải thì bấm điểm trong phòng đó).");
                    GhiBo(tuy, boKe, "sát khu mái che");
                }
                vung = moiMk;
                ed.WriteMessage("\n[TKPCCC] mai_keo cot=" + nhanThem.Cot.Count + " phong_chia=" + soPhongMk + " khoang=" + soKhoangMk
                    + (nhanThem.Cot.Count < 2 ? " (không nhận được cột: chọn cả cột khi quét, hoặc vẽ polyline kín " + LAYER_VUNG + " từng khoang)" : " (nét khoang vẽ trên layer " + LAYER_KHOANG + ")"));
            }

            if (tuy.KhoiCung && tuy.Chot == null) vung = HopHanhLang(tuy.Nen, vung, khoangChia.ContainsKey, ed); // ép "cach":"khoi"
            // Bước 1: tên phòng / KHO không nằm trong vùng nào, để soát phòng bị thiếu (WC, thang đã trừ ở GomKhu; ô X trừ ở đây)
            if (tatCa && (tuy.ChiVung || tuy.Chot != null))
            {
                Func<Point2d, bool> trongX = p => oX.Concat(xKhong).Concat(nhanThem.OXNho).Any(o => TrongDaGiac(o, p));
                tuy.TenXet = nhanThem.TenHop.Where(h => !LaTenKhongVung(h.Value) && trongChon(TamO(h.Key)) && !trongX(TamO(h.Key))).Select(h => new KeyValuePair<string, Func<List<Point2d>, bool>>(gonTen(h.Value) + "@" + ToaDoGon(TamO(h.Key)), f0 => nhanThem.TenThuoc(h.Key, f0)))
                    .Concat(nhanThem.Sanh.Where(p => trongChon(p) && !trongX(p) && !nhanThem.TenHop.Any(h => TamO(h.Key) == p))
                        .Select(p => new KeyValuePair<string, Func<List<Point2d>, bool>>("SẢNH@" + ToaDoGon(p), f0 => TrongDaGiac(f0, p)))).ToList();
                Func<List<string>> tenNgoai = () => tuy.TenXet.Where(x => !vung.Any(x.Value)).Select(x => x.Key).Distinct().ToList();
                // khoang chia theo dầm / vì kèo: đếm phòng chứa nó
                List<Point2d> cha0;
                Func<List<Point2d>, List<Point2d>> phongCua = d => khoangChia.TryGetValue(d, out cha0) ? cha0 : d;
                tuy.ChaKhoang = new HashSet<List<Point2d>>(khoangChia.Values);
                if (tuy.Chot != null)
                {
                    tuy.ChuSTen = new HashSet<Point2d>();
                    tuy.ChuS = ChuDienTich(db, conLai, nhanThem, false, tuy.ChuSTen).Select(x => new KeyValuePair<Point2d, double>(x.Key, double.Parse(x.Value, CultureInfo.InvariantCulture))).Where(x => x.Value >= 1.5 && x.Value <= 5000).Distinct().ToList();
                    tuy.LanCan = nhanThem.LanCanHinh;
                    // block gọi tên thiết bị vệ sinh, hình kín cỡ bồn cầu (GomVatDung), cung cùng cỡ nhỏ hơn cánh cửa (0,4 m như ThemCung) mà ThietBiWc nhận ra là lavabo (tâm lệch không quá nửa cỡ nét lớn nhất của NetNho, 0,9 m): chỗ rửa, không phải WC
                    Func<Point2d, bool> ruaTay = p => nhanThem.HinhWc.Any(q => q.Value == "lavabo" && q.Key.GetDistanceTo(p) <= 0.45 / m);
                    tuy.DauWc = nhanThem.KhuChu.Concat(nhanThem.HinhWc.Where(p => p.Value != "lavabo").Select(p => p.Key)).Concat(nhanThem.KhuWc.Where(p => !ruaTay(p))).ToList();
                    tuy.DauNho = nhanThem.VatDung.Concat(tuy.Nen == null ? new List<Point2d>() : tuy.Nen.Cung.Where(c => c.R * m >= 0.125 && c.R * m < 0.4).Select(c => c.C)).Where(p => !ruaTay(p)).ToList();
                    tuy.Sanh = nhanThem.Sanh;
                    tuy.CanhTruot = nhanThem.Cua.Where(h => Math.Min(h[1].X - h[0].X, h[1].Y - h[0].Y) * m <= 0.1).ToList();
                    tuy.ChuHanhLang = nhanThem.ChuHanhLang;
                    tuy.TenTang = nhanThem.TenTang;
                    tuy.SoatBo = soatBo;
                    tuy.KhoangChia = khoangChia;
                }
                if (tuy.Chot != null && !tuy.Chot(vung.Select(phongCua).Distinct().ToList(), tenNgoai())) return;
                if (tuy.VungGhep != null) foreach (List<Point2d> d in khoangChia.Keys.Where(d => !tuy.VungGhep.Contains(phongCua(d))).ToList()) { vung = vung.Where(f0 => f0 != d).ToList(); khoangChia.Remove(d); }
                if (tuy.VungGhep != null) vung = vung.Where(d => tuy.VungGhep.Contains(phongCua(d))).Concat(tuy.VungGhep.Where(f0 => !vung.Any(d => phongCua(d) == f0)).SelectMany(f0 => khoangChia.Keys.Where(d => khoangChia[d] == f0).DefaultIfEmpty(f0))).ToList();
                if (tuy.KhoiCung && tuy.ChuaSo) vung = HopHanhLang(tuy.Nen, vung, khoangChia.ContainsKey, ed); // cách cũ quá giờ: chưa qua bước gop của RaiTuChon
                if (tuy.ChiVung) tuy.TenKhongVung = tenNgoai();
                if (tuy.ChiVung && tuy.TenKhongVung.Count > 0) ed.WriteMessage("\n[TKPCCC] ten_khong_vung=" + tuy.TenKhongVung.Count + ": " + string.Join("; ", tuy.TenKhongVung));
                // Người dùng 18/12: tự động ~90 %, người chỉ soát một ít. Chữ S của khu bỏ đúng luật (WC, thang, mái che...): trong ô X, hoặc tên gần nó nhất là tên khu, cách ≤ 1,5 m hay cùng ô.
                // Cùng ô mà gần chữ S hơn còn có chữ tên thường (LỚP HỌC 100 m² có chữ WC ở góc bị bỏ nhầm) thì vẫn báo.
                List<KeyValuePair<Point2d, double[]>> chuS = ChuDienTich(db, conLai, nhanThem, true).Select(x => new KeyValuePair<Point2d, double[]>(x.Key, DocS(x.Value))).Where(x => x.Value.Length > 0 && trongChon(x.Key)).ToList();
                if (chuS.Count > 0)
                {
                    List<Point2d> khuBo = khuKhong.Concat(nhanThem.KhuWc).Concat(nhanThem.KhuTen.Select(kv => kv.Key)).Concat(nhanThem.TenHop.Where(h => LaTenKhongVung(h.Value)).Select(h => nhanThem.ChuO(h.Key))).ToList(), tenGiu = nhanThem.TenHop.Where(h => !LaTenKhongVung(h.Value)).Select(h => nhanThem.ChuO(h.Key)).Concat(nhanThem.Sanh).Concat(nhanThem.TenCan).ToList();
                    Func<Point2d, bool> boDung = p =>
                    {
                        if (trongX(p)) return true;
                        if (khuBo.Count == 0) return false;
                        Point2d gan = khuBo.OrderBy(q => q.GetDistanceTo(p)).First();
                        double d = gan.GetDistanceTo(p);
                        if (tenGiu.Any(q => q.GetDistanceTo(p) < d)) return false;
                        if (d <= 1.5 / m) return true;
                        List<Point2d> o = MatNhoNhat(mat, p);
                        return o != null && TrongDaGiac(o, gan) && !nhanThem.TenChu.Any(q => q.GetDistanceTo(p) < d && TrongDaGiac(o, q) && !nhanThem.ChuLaKhu.Contains(q));
                    };
                    string tongS;
                    tuy.CanSoat = SoChuS(vung.Select(phongCua).Distinct().ToList(), chuS, boDung, m, tuy.CanSoat ?? new List<string>(), out tongS);
                    ed.WriteMessage("\n[TKPCCC] " + tongS);
                }
                if (vung.Count == 0 && nhanThem.LopTatIn.Length > 0) ed.WriteMessage(nhanThem.LopTatIn);
                List<string> gachDo = gach.Count == 0 ? new List<string>() : vung.Where(f0 => PhuGach(f0, gach) >= 0.5)
                    .Select(f0 => Math.Round(Math.Abs(DienTichDaGiac(f0)) * m * m, 1).ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(DiemTrongMat(f0)) + " gạch chéo phủ quá nửa phòng: hiện hữu hay hàng hoá").ToList();
                if (maiGiu.Count > 0)
                {
                    List<List<Point2d>> conMai = maiGiu.Where(o => vung.Any(f0 => NuaTrong(f0, o) || TrongDaGiac(f0, TamO(o)))).ToList(); // bước sau (cụm nhỏ xa nhà...) có thể đã bỏ vùng
                    if (conMai.Count > 0) ed.WriteMessage("\n[TKPCCC] o_x_co_mai=" + conMai.Count + " m2=" + string.Join(";", conMai.Select(ghiO)) + " (ô dấu X từ " + O_X_LON_M2.ToString(CultureInfo.InvariantCulture) + " m², tường kín bốn phía, có tường ngoài nhà, phòng quanh không lấy sáng từ ô: gian cao dưới mái, có vùng, đầu báo lắp dưới mái; hở trời thì xoá vùng).");
                    soatBo.InsertRange(0, maiGiu.Select(o => ChoSoat(o, m) + (conMai.Contains(o) ? " ô dấu X coi là có mái: hở trời, hoặc tầng trên còn dấu X thì xoá vùng" : " ô dấu X lớn không vùng: trên là mái thì bấm vùng")));
                }
                soatBo.RemoveAll(x => x.Contains(" bỏ vì cạnh WC") && vung.Any(f0 => TrongDaGiac(f0, TaiDong(x)))); // ThemHanhLangNho đã nối chỗ đó vào hành lang
                if (gachDo.Count + soatBo.Count > 0) tuy.CanSoat = soatBo.Where(x => !x.EndsWith(SOAT_LAN_CAN) && !x.EndsWith(SOAT_PHU_BAC) && !x.EndsWith(SOAT_RONG_NGHI) && !x.EndsWith(SOAT_CANH_WC) && !x.EndsWith(SOAT_SO_WC)).Concat(tuy.CanSoat ?? new List<string>()).Concat(soatBo.Where(x => x.EndsWith(SOAT_PHU_BAC) || x.EndsWith(SOAT_RONG_NGHI))).Concat(gachDo).Concat(soatBo.Where(x => x.EndsWith(SOAT_CANH_WC) || x.EndsWith(SOAT_SO_WC))).Concat(soatBo.Where(x => x.EndsWith(SOAT_LAN_CAN))).ToList(); // chỉ 30 dòng đầu được in và vẽ dấu: vùng bị bỏ, chỗ hai cách khác nhau đứng trước, vùng phủ bậc thang đứng sau, phòng cạnh WC (khách sạn có cả dãy) và lan can kính đứng cuối
                if (tuy.ChuaSo && vung.Count > 0)
                {
                    // một dấu cho cả mặt bằng, đứng đầu danh sách, ở đỉnh vùng gần góc trên trái nhất, trong khung đang quét để quét lại thì xoá được (không tô màu nghi phòng ở góc đó): trước đó chỉ nhật ký nói, vùng thiếu không ai biết
                    List<Point2d> dinh = vung.SelectMany(f0 => f0).ToList();
                    Point2d goc = dinh.Where(trongChon).DefaultIfEmpty(DiemTrongMat(vung[0])).OrderBy(p => p.X - p.Y).First();
                    tuy.CanSoat = new[] { Math.Round(vung.Sum(f0 => Math.Abs(DienTichDaGiac(f0))) * m * m, 1).ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(goc) + " chưa so được hai cách, quét từng tầng" }.Concat(tuy.CanSoat ?? new List<string>()).ToList();
                }
                if (tuy.CanSoat != null && tuy.CanSoat.Count > 0) ed.WriteMessage("\n[TKPCCC] can_soat=" + tuy.CanSoat.Count + ": " + string.Join("; ", tuy.CanSoat.Take(30)));
            }

            // Khoang dầm (TCVN 7568-14:2025 5.9.1.1.6 c–f; bộ bản vẽ mẫu ghi "khoang < 9 m² => không bố trí theo khoang dầm"): khoang nhỏ hơn ngưỡng
            // gom chung, rải MỘT lưới như trần phẳng trên hộp bao các khoang nhỏ, giữ điểm nằm trong khoang nhỏ hoặc trên dầm sát khoang (≤ 0,6 m).
            List<List<Point2d>> nho = new List<List<Point2d>>();
            // Hộp bao của từng cụm khoang nhỏ -> các khoang của cụm (review 15/11: trước gom khoang nhỏ của MỌI phòng vào một hộp, khoang có thể không có đầu báo).
            Dictionary<List<Point2d>, List<List<Point2d>>> nhoCuaHop = new Dictionary<List<Point2d>, List<List<Point2d>>>();
            List<List<Point2d>> vungRai = vung;
            if (khoangDam && !tia)
            {
                // Không nhập trần: ngưỡng 4 m² của trần 2–4 m (an toàn hơn 9 m²: khoang 4–9 m² vẫn có đầu báo riêng, 5.9.1.1.6 d).
                double nguong = hTran > 0 && hTran < 2 ? double.MaxValue : hTran >= 4 ? 9 : 4;
                // Review 20/11 (CHẶN 4): mái kèo không có dầm, chỉ khoang vì kèo (khoangChia) mới gom; phòng nhỏ sát nhau rải riêng như CoTran.
                nho = vung.Where(d => DienTichDaGiac(d) * m * m < nguong && (loaiTran != 3 || khoangChia.ContainsKey(d))).ToList();
                vungRai = vung.Where(d => !nho.Contains(d)).ToList();
                // Cụm = khoang nhỏ kề nhau (hộp bao cách nhau ≤ 0,6 m, tức qua một dầm); mỗi cụm một lưới như trần phẳng.
                double ke = 0.6 / m;
                double[][] hb = nho.Select(d => new[] { d.Min(p => p.X), d.Min(p => p.Y), d.Max(p => p.X), d.Max(p => p.Y) }).ToArray();
                int[] cha = Enumerable.Range(0, nho.Count).ToArray();
                Func<int, int> goc = null;
                goc = i => cha[i] == i ? i : (cha[i] = goc(cha[i]));
                for (int i = 0; i < nho.Count; i++)
                    for (int j = i + 1; j < nho.Count; j++)
                        if (hb[i][0] <= hb[j][2] + ke && hb[j][0] <= hb[i][2] + ke && hb[i][1] <= hb[j][3] + ke && hb[j][1] <= hb[i][3] + ke) cha[goc(i)] = goc(j);
                foreach (IGrouping<int, int> cum in Enumerable.Range(0, nho.Count).GroupBy(i => goc(i)))
                {
                    double x0 = cum.Min(i => hb[i][0]), y0 = cum.Min(i => hb[i][1]), x1 = cum.Max(i => hb[i][2]), y1 = cum.Max(i => hb[i][3]);
                    List<Point2d> hop = new List<Point2d> { new Point2d(x0, y0), new Point2d(x1, y0), new Point2d(x1, y1), new Point2d(x0, y1) };
                    nhoCuaHop[hop] = cum.Select(i => nho[i]).ToList();
                    vungRai.Add(hop);
                }
                ed.WriteMessage("\n[TKPCCC] khoang_dam nguong=" + (nguong == double.MaxValue ? "phang" : nguong.ToString(CultureInfo.InvariantCulture))
                    + " lon=" + (vung.Count - nho.Count) + " nho=" + nho.Count + " cum=" + nhoCuaHop.Count
                    + (hTran <= 0 ? " (không nhập trần: lấy ngưỡng 4 m² của trần 2–4 m, an toàn)" : ""));
            }

            int tong = 0, soHo = 0, soBo = 0;
            int[] ghi = { 0, 0, 0 };
            dongHo.Restart();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                ObjectId lop = veVung && !xem ? DamBaoLayer(db, tr, LAYER_VUNG, MAU_VUNG) : ObjectId.Null;
                ObjectId lopTia = tia && !xem ? DamBaoLayer(db, tr, LAYER_TIA, MauHe(v.he)) : ObjectId.Null;
                string duoi = xem ? " (xem trước, chưa vẽ)" : "";
                // Xem trước (spec addin mẫu): vẽ tạm điểm + vòng R hiệu dụng trên layer không in; lượt rải thật hay xem lại thì xoá bản tạm cũ.
                int xoaTam = XoaXemTruoc(db, tr, ms);
                if (xoaTam > 0 && !xem) ed.WriteMessage("\n[TKPCCC] xoa_xem_truoc=" + xoaTam);
                ObjectId lopTam = xem ? LopXemTruoc(db, tr) : ObjectId.Null;
                double rTam = tc == null ? 0 : LaySo(tc, "r", 0) * s / D(Lay(tc, "s")); // R tiêu chuẩn (m) nhân cùng tỉ lệ với bước (k, dầm, đổi đơn vị)
                int soTam = 0;
                Dictionary<List<Point2d>, List<Point3d>> diemCha = new Dictionary<List<Point2d>, List<Point3d>>();
                if (!xem && khoangChia.Count > 0)
                {
                    ObjectId lopK = DamBaoLayer(db, tr, LAYER_KHOANG, 6);
                    foreach (List<Point2d> kc in khoangChia.Keys) { Polyline pk = PlVung(kc, lopK); ms.AppendEntity(pk); tr.AddNewlyCreatedDBObject(pk, true); }
                }
                // Thanh tiến độ + Esc mỗi phòng (review 15/11: lệnh dài không dừng được, AutoCAD "Not Responding"). Esc: ném lỗi, transaction không commit.
                Autodesk.AutoCAD.Runtime.ProgressMeter tienDo = new Autodesk.AutoCAD.Runtime.ProgressMeter();
                tienDo.SetLimit(vungRai.Count);
                tienDo.Start("TKPCCC: rải " + vungRai.Count + " vùng (Esc = dừng)");
                // PositiveInfinity: không gộp hai chỗ cách dưới 1 m như dấu soát, vùng nào có dòng chỉ vào cũng tô
                List<Point2d> nghi = GomDauSoat(tuy.ChuaSo && tuy.CanSoat != null ? tuy.CanSoat.Skip(1).ToList() : tuy.CanSoat, tuy.TenKhongVung, double.PositiveInfinity).Select(x => x.Key).ToList();
                // Vẽ vùng tự dựng của d (hộp khoang nhỏ: từng khoang; khoang dầm: phòng chứa nó, một lần) lên PCCC_VUNG.
                Action<List<Point2d>, List<List<Point2d>>> veVungD = (d0, nho0) =>
                {
                    if (!veVung || xem) return;
                    foreach (List<Point2d> kv in nho0 ?? new List<List<Point2d>> { d0 })
                    {
                        List<Point2d> dv;
                        if (!khoangChia.TryGetValue(kv, out dv)) dv = kv;
                        if (daCo.Contains(dv) || !daVe.Add(dv)) continue;
                        Polyline pl = PlVung(dv, lop);
                        pl.ColorIndex = nghi.Any(p => TrongDaGiac(dv, p)) ? MAU_SOAT : 256; // 256 = ByLayer
                        ms.AppendEntity(pl);
                        tr.AddNewlyCreatedDBObject(pl, true);
                        VungLenTren(tr, ms, pl);
                        ed.WriteMessage("\n[TKPCCC] Vùng tự dựng m2=" + Math.Round(DienTichDaGiac(dv) * m * m, 2).ToString(CultureInfo.InvariantCulture)
                            + " (" + dv.Count + " đỉnh) trên layer " + LAYER_VUNG + ".");
                    }
                };
                try {
                foreach (List<Point2d> d in vungRai)
                {
                    tienDo.MeterProgress();
                    KiemEsc();
                    List<List<Point2d>> nhoD;
                    bool laHopNho = nhoCuaHop.TryGetValue(d, out nhoD);
                    // Bước duyệt vùng (người dùng 16/11, 19/11): chỉ vẽ vùng, chưa rải.
                    if (tuy.ChiVung) { veVungD(d, laHopNho ? nhoD : null); continue; }
                    if (tia)
                    {
                        double bt, tt;
                        List<Point2d[]> ts = TiaVung(d, s, 0.2 / m, out bt, out tt);
                        int soKt = 0;
                        if (!xem)
                        {
                            foreach (Point2d[] a in ts) VeTia(db, tr, ms, v, a, k, lopTia, 0.3 / m);
                            soKt = KtTia(db, tr, ms, d, ts, DamBaoLayer(db, tr, LAYER_TIA_KT, MauHe(v.he)));
                        }
                        else foreach (Point2d[] a in ts) soTam += VeTam(tr, ms, new Line(new Point3d(a[0].X, a[0].Y, 0), new Point3d(a[1].X, a[1].Y, 0)), lopTam);
                        tong += ts.Count;
                        ed.WriteMessage("\n[TKPCCC] PCCC_RAI " + v.ma + " tia=" + ts.Count + " buoc=" + Lt(bt).ToString(CultureInfo.InvariantCulture)
                            + " tuong=" + Lt(tt).ToString(CultureInfo.InvariantCulture) + (xem ? "" : " kt=" + soKt) + duoi);
                        continue;
                    }
                    LuoiRai r;
                    // Người dùng 16/11: vùng nhận sai (mặt bao cả mặt bằng, 763 079 m²) cho lưới hàng nghìn thiết bị: bỏ riêng vùng đó, không vẽ vùng, rải tiếp vùng khác.
                    Func<List<Point2d>, LuoiRai> luoiMot = x => LuoiVung(x, s, s, 0, 0, le, le, 0.05 / m, dt, 0, theoHang, tuongMax, cachMin);
                    // vùng chữ L / T (người dùng 25/11): từng mảnh chữ nhật; khoang dầm, hộp khoang nhỏ giữ một lưới
                    try { r = laHopNho || khoangChia.ContainsKey(d) ? luoiMot(d) : LuoiTach(d, m, PhuHoc(s, s, 0, 0, dt, le, le, theoHang, tuongMax), luoiMot); }
                    catch (System.Exception ex)
                    {
                        soBo++;
                        ed.WriteMessage("\n[TKPCCC] bo_vung m2=" + Math.Round(DienTichDaGiac(d) * m * m, 2).ToString(CultureInfo.InvariantCulture) + ": " + ex.Message);
                        continue;
                    }
                    veVungD(d, laHopNho ? nhoD : null);
                    if (laHopNho)
                    {
                        int ngoai = r.Diem.RemoveAll(p => !nhoD.Any(q => TrongDaGiac(q, new Point2d(p.X, p.Y)) || CachVien(q, new Point2d(p.X, p.Y)) <= 0.6 / m));
                        // Lưới tính trên hộp bao, đã lọc: kiểm phủ lại trên chính các khoang, chỗ hở thì thêm đầu báo.
                        double h0 = tuongMax > 0 ? Math.Min(s / 2, tuongMax) : s / 2;
                        int bu, len = 0;
                        // 5.9.1.1.6 c, e: khoang nhỏ hơn ngưỡng thì đầu báo lắp ở mặt dưới dầm; người dùng 17/11: đặt đúng tim bề rộng dầm.
                        // Trần < 2 m (khoản b) là trần phẳng, đặt đâu cũng được. Đầu phun không đặt lên dầm.
                        if (v.he == "BC" && !(hTran > 0 && hTran < 2) && timDam.Count > 0)
                        {
                            len = DatLenDam(nhoD, r.Diem, timDam, KE_DAM_M / m);
                            bu = PhuBuDam(nhoD, r.Diem, h0, h0, timDam, KE_DAM_M / m);
                        }
                        else bu = PhuBu(nhoD, r.Diem, h0, h0);
                        r.Ho = 0;
                        ed.WriteMessage("\n[TKPCCC] khoang_nho_chung n=" + r.Diem.Count + (ngoai > 0 ? " bo_ngoai=" + ngoai : "") + (bu > 0 ? " bu=" + bu : "")
                            + (len > 0 ? " len_dam=" + len + " (mặt dưới dầm, tim bề rộng dầm: 5.9.1.1.6 c, e)" : ""));
                    }
                    // shortcut: điểm trong vùng loại trừ chỉ bị bỏ, không dời ra mép lỗ; mép lỗ xa thiết bị thì PCCC_KT báo vùng mù, rải bù bằng PCCC_DAT.
                    int bo = r.Diem.RemoveAll(p => loaiTru.Any(q => TrongDaGiac(q, new Point2d(p.X, p.Y))));
                    if (bo > 0) ed.WriteMessage("\n[TKPCCC] bo_loai_tru=" + bo);
                    int dich = 0, ket = 0;
                    for (int i = 0; i < r.Diem.Count; i++)
                    {
                        List<Point2d> og = ongGio.FirstOrDefault(q => TrongDaGiac(q, new Point2d(r.Diem[i].X, r.Diem[i].Y)));
                        if (og == null) continue;
                        Point2d? ra = DichRaNgoai(og, new Point2d(r.Diem[i].X, r.Diem[i].Y), 0.1 / m);
                        if (ra.HasValue && TrongDaGiac(d, ra.Value) && !ongGio.Any(q => TrongDaGiac(q, ra.Value))) { r.Diem[i] = new Point3d(ra.Value.X, ra.Value.Y, 0); dich++; }
                        else ket++;
                    }
                    if (dich + ket > 0) ed.WriteMessage("\n[TKPCCC] dich_ong_gio=" + dich + (ket > 0 ? " ket=" + ket + " (không dịch ra được: kiểm lại tay)" : ""));
                    int soKtRai = 0;
                    if (!xem)
                    {
                        foreach (Point3d p in r.Diem) ChenThietBi(db, tr, v, p, k, 0);
                        // Người dùng 16/11: tự dim khoảng cách giữa các đầu (một chuỗi X, một chuỗi Y), kiểu dim theo trang Cài đặt.
                        // Lỗi 6 KOCHAM 16/11 (20 khoang, mỗi khoang 4 dim): khoang chia từ một vùng vẽ sẵn dim chung trên vùng đó, sau vòng rải.
                        List<Point2d> cha;
                        if (khoangChia.TryGetValue(d, out cha))
                        {
                            List<Point3d> l;
                            if (!diemCha.TryGetValue(cha, out l)) { l = new List<Point3d>(); diemCha[cha] = l; }
                            l.AddRange(r.Diem);
                        }
                        else foreach (KeyValuePair<List<Point2d>, List<Point3d>> kv in VungDim(d, r, r.Diem)) soKtRai += KtSauRai(db, tr, ms, kv.Key, kv.Value, null, nhanThem.Cot);
                    }
                    else foreach (Point3d p in r.Diem)
                    {
                        soTam += VeTam(tr, ms, new Circle(p, Vector3d.ZAxis, 0.15 / m), lopTam);
                        if (rTam > 0) soTam += VeTam(tr, ms, new Circle(p, Vector3d.ZAxis, rTam), lopTam);
                    }
                    tong += r.Diem.Count;
                    if (r.Ho > 0) soHo++;
                    ed.WriteMessage("\n[TKPCCC] PCCC_RAI " + v.ma + " n=" + r.Diem.Count + (r.Manh != null ? " manh=" + r.Manh.Count : "") + " luoi=" + r.Nx + "x" + r.Ny
                        + " buoc=" + Lt(r.Bx).ToString(CultureInfo.InvariantCulture) + "x" + Lt(r.By).ToString(CultureInfo.InvariantCulture)
                        + " m2=" + Math.Round(r.O * m * m, 2).ToString(CultureInfo.InvariantCulture)
                        + (r.Ho > 0 ? " HO=" + r.Ho.ToString(CultureInfo.InvariantCulture) + "% (vùng chưa phủ hết, kiểm lại)" : "")
                        + (soKtRai > 0 ? " kt=" + soKtRai : "") + duoi);
                }
                } finally { tienDo.Stop(); tienDo.Dispose(); }
                // Người dùng 17/11: đầu báo trong khoang (≥ 4 / 9 m²) thì mép dầm là tường, dim từ mép dầm ra (chuỗi chung vẫn một chuỗi X, một chuỗi Y).
                foreach (KeyValuePair<List<Point2d>, List<Point3d>> kv in diemCha)
                    ed.WriteMessage("\n[TKPCCC] kt_gom n=" + kv.Value.Count + " kt=" + KtSauRai(db, tr, ms, kv.Key, kv.Value, v.he == "BC" ? damSau : null)
                        + " (dim chung các khoang của một vùng" + (v.he == "BC" ? ", mốc mép dầm" : "") + ")");
                ed.WriteMessage("\n[TKPCCC] thoi_gian rai=" + dongHo.ElapsedMilliseconds + "ms vung=" + vungRai.Count);
                if (xem) ed.WriteMessage("\n[TKPCCC] xem_truoc=" + soTam + " (vẽ tạm trên layer " + LAYER_XEM_TRUOC + ", không in, tự xoá khi rải thật)");
                // Ý từ video VPTTOOL 16/11: ghi m² từng khoang cho người thẩm duyệt kiểm; tắt ở tab Khoang dầm (cai_dat.json "kd_ghi_m2").
                if (khoangDam && !tia && !xem && CaiDat.Doc("kd_ghi_m2", "Co") != "Khong")
                {
                    ghi = GhiKhoang(db, tr, ms, vung, hTran > 0 && hTran < 2 ? new List<List<Point2d>>() : nho, m); // trần < 2 m (khoản b) là trần phẳng: không đánh X
                    ed.WriteMessage("\n[TKPCCC] ghi_khoang=" + ghi[0] + " dau_x=" + ghi[1] + " bo_nho_1m2=" + ghi[2]
                        + " (chữ m² giữa khoang, dấu X = khoang dưới ngưỡng: đầu báo lắp ở mặt dưới dầm; layer " + LAYER_KHOANG + ")");
                }
                // Dấu soát: xoá dấu cũ trong phạm vi lượt này rồi vẽ dấu mới (bước 1). Chỉ vẽ vùng mà vùng đã có sẵn: không làm gì nên dấu để nguyên.
                if (!tuy.ChiVung || veVung)
                {
                    List<KeyValuePair<Point2d, string>> dau = tuy.ChiVung && !xem ? GomDauSoat((tuy.CanSoat ?? new List<string>()).Take(30).ToList(), tuy.TenKhongVung, m) : new List<KeyValuePair<Point2d, string>>();
                    Func<Point2d, bool> cu = trongChon;
                    if (tuy.Them) cu = p => daVe.Any(f0 => TrongDaGiac(f0, p)); // chỉ dấu của phòng vừa thêm
                    else if (hopChon == null)
                    {
                        List<Extents3d> hb = new List<Extents3d>();
                        foreach (ObjectId id in tuy.Ids) try { hb.Add(((Entity)tr.GetObject(id, OpenMode.ForRead)).GeometricExtents); } catch (System.Exception) { }
                        cu = p => hb.Count > 0 && p.X >= hb.Min(x => x.MinPoint.X) && p.X <= hb.Max(x => x.MaxPoint.X) && p.Y >= hb.Min(x => x.MinPoint.Y) && p.Y <= hb.Max(x => x.MaxPoint.Y);
                    }
                    XoaDauSoat(db, tr, ms, p => cu(p) || dau.Any(d0 => d0.Key.GetDistanceTo(p) < 1 / m), m);
                    VeDauSoat(db, tr, ms, dau, m);
                    tuy.DauSoat = dau.Count;
                    List<KeyValuePair<List<Point2d>, string>> bo = tatCa && tuy.ChiVung && !xem ? LocVungBo(tuy.VungBo, VungCoSan(db), trongChon, m) : new List<KeyValuePair<List<Point2d>, string>>();
                    VeVungBo(db, tr, ms, bo, m);
                    tuy.SoVungBo = bo.Count;
                }
                tr.Commit();
            }
            tuy.Tong = tong; tuy.SoVung = daVe.Count; tuy.SoPhong = vung.Count; tuy.SoHo = soHo; tuy.SoBo = soBo;
            if (tuy.Them)
            {
                ed.WriteMessage("\nĐã vẽ thêm " + daVe.Count + " vùng " + LAYER_VUNG + ", giữ nguyên các vùng có sẵn, CHƯA RẢI. Chạy lại PCCC_RAI, quét chọn cả các vùng đó để rải.");
                KetQuaRaiCuoi = "Bước 1: đã thêm " + daVe.Count + " vùng, giữ nguyên các vùng có sẵn, chưa rải. Bấm BỐ TRÍ lần nữa để rải";
                return;
            }
            if (tuy.ChiVung)
            {
                ed.WriteMessage("\nĐã vẽ " + daVe.Count + " vùng " + LAYER_VUNG + " (" + vung.Count + " phòng), CHƯA RẢI. Kiểm tra, sửa tay (kéo đỉnh, PCCC_TACHVUNG, vẽ thêm polyline kín layer "
                    + LAYER_VUNG + ") rồi chạy lại PCCC_RAI, quét chọn cả các vùng đó để rải.");
                KetQuaRaiCuoi = "Bước 1: đã vẽ " + daVe.Count + " vùng, chưa rải. Kiểm tra / sửa vùng rồi bấm BỐ TRÍ lần nữa để rải";
                if (tuy.SoVungBo > 0) ed.WriteMessage("\n[TKPCCC] vung_bo=" + tuy.SoVungBo + " (phòng máy bỏ, không vùng: ranh xám kèm lý do trên layer " + LAYER_VUNG_BO + ", không in, rải xong tự xoá; cần rải thì chạy lại PCCC_RAI, Them, bấm vào phòng đó).");
                if (tuy.DauSoat > 0)
                {
                    int con = Math.Max(0, Math.Max(tuy.SoCanSoat, tuy.CanSoat == null ? 0 : tuy.CanSoat.Count) - 30), tongSoat = tuy.DauSoat + con;
                    ed.WriteMessage("\n[TKPCCC] dau_soat=" + tuy.DauSoat + ": có " + tongSoat + " chỗ cần soát" + (con > 0 ? ", vẽ dấu " + tuy.DauSoat + " chỗ đầu, " + con + " chỗ chưa có dấu" : "") + ", xem vòng tròn đánh số trên bản vẽ (layer " + LAYER_SOAT + ", không in, rải xong tự xoá).");
                    KetQuaRaiCuoi += " · " + tongSoat + " chỗ cần soát (vòng tròn đánh số" + (con > 0 ? " " + tuy.DauSoat + " chỗ đầu" : "") + ")";
                }
                return;
            }
            ed.WriteMessage("\n" + (xem ? "Xem trước: sẽ rải " : "Đã rải tổng ") + tong + " " + v.ten + (tia ? " (tia)" : "") + " trong " + vung.Count + " phòng.");
            KetQuaRaiCuoi = (xem ? "Xem trước (chưa vẽ): " : "Lượt cuối: ") + tong + " " + v.ma + (tia ? " (tia)" : "") + " trong " + vung.Count + (khoangDam && !tia ? " khoang" : " phòng")
                + (ghi[0] > 0 ? " (" + ghi[1] + " khoang nhỏ đánh X" + (ghi[2] > 0 ? ", " + ghi[2] + " khoang < 1 m² không ghi" : "") + ")" : "")
                + (soBo > 0 ? " · BỎ " + soBo + " vùng lưới quá lớn (vùng nhận sai, xem dòng lệnh)" : "")
                + (soHo > 0 ? " · " + soHo + " phòng chưa phủ hết (HO, xem dòng lệnh)" : tia ? "" : soBo > 0 ? "" : " · phủ kín");
        }

        static readonly string[] LOAI_TRAN = { "CoTran", "KhongTran", "HonHop", "MaiKeo" };
    }
}
