// Phòng không vuông vức (người dùng 30/11, nha pho.dwg + TESTBCHAY lửng P.M01): phòng chữ L / T / U bị khe "≤ ho luôn nối" của CacMat chẻ ở miệng
// (hai góc lõm thẳng hàng cách ≤ 3 m) và hốc tường nhỏ bị khép miệng rồi bỏ. Bước (e) của GopMatNho gộp lại; luật ở
// 07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md mục "Phòng không vuông vức".
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.Geometry;

namespace TKPCCC
{
    public partial class Lenh
    {
        /// Đầu vào thêm và kết quả của bước (e) GopMatNho. Đặt null cho GopMatNho thì bỏ qua bước (e).
        class NhanMieng
        {
            public List<Point2d> Ten = new List<Point2d>();               // chữ tên phòng (TenPhong + TenChu): hai mặt cùng có tên = hai phòng
            public HashSet<Point2d> NhanCua = new HashSet<Point2d>();     // chữ trong Ten lấy từ block cửa: nhãn cửa (L6)
            public List<Point2d> ChuHanhLang = new List<Point2d>();       // chữ HÀNH LANG
            public List<List<Point2d>> OX = new List<List<Point2d>>();    // ô X cỡ giếng (không rải)
            public List<List<Point2d>> Ram = new List<List<Point2d>>();   // hình ram dốc
            public List<BacTam> Bac = new List<BacTam>();                 // đường đi bậc chấm + mũi tên (SanTamCap.cs): dải tam cấp không gộp làm hốc
            public List<double> TamCap = new List<double>();              // m² dải hốc không gộp vì là tam cấp ngoài nhà (in bo_tam_cap=)
            public List<List<Point2d>> BoSanhBo = new List<List<Point2d>>(); // L6: sảnh trước thang bộ sau cửa có cánh từ hành lang: không vùng (GopMatNho (a))
            public List<Point2d> HocKinh = new List<Point2d>();           // điểm trong hốc nông có kính đã gộp: làm gọn sẽ kéo cả mặt nhà ra mép kính, nên vùng đó chỉ kẻ thẳng gờ nông (BoGo)
            public int Mieng, Gop, Giu, Hoc, HanhLang;                    // cặp mặt có miệng phòng / đã gộp / giữ tách; hốc đã gộp; trong số gộp: hành lang + hành lang
            public List<string> Ghi = new List<string>();                 // m² trước -> sau, lý do giữ
            // hành lang vòng chữ O nối lỗ ra viền bằng khe (NoiLo) -> {vòng ngoài, lỗ}: Rai.cs làm gọn vòng ngoài rồi nối lại khe (LamGon khép khe 5 mm)
            public Dictionary<List<Point2d>, List<Point2d>[]> VongO = new Dictionary<List<Point2d>, List<Point2d>[]>();
        }

        /// Khung xoay: hình chữ nhật bao nhỏ nhất theo phương các cạnh của f: {rộng, dài} (đơn vị bản vẽ). Không phụ thuộc góc xoay bản vẽ
        /// (hộp trục toạ độ của phòng xoay 30° rộng hơn phòng thật).
        static double[] KhungXoay(List<Point2d> f)
        {
            double tot = double.MaxValue, r = 0, d = 0;
            for (int i = 0; i < f.Count; i++)
            {
                Vector2d u = f[(i + 1) % f.Count] - f[i];
                if (u.Length < 1e-9) continue;
                u = u / u.Length;
                Vector2d n = u.GetPerpendicularVector();
                double a = f.Max(q => u.DotProduct(q.GetAsVector())) - f.Min(q => u.DotProduct(q.GetAsVector()));
                double b = f.Max(q => n.DotProduct(q.GetAsVector())) - f.Min(q => n.DotProduct(q.GetAsVector()));
                if (a * b < tot) { tot = a * b; r = Math.Min(a, b); d = Math.Max(a, b); }
            }
            return new[] { r, d };
        }

        /// Đoạn chung (thẳng hàng, chồng nhau > tol) giữa cạnh của a và cạnh của b.
        static List<Point2d[]> CanhChungE(List<Point2d> a, List<Point2d> b, double tol)
        {
            List<Point2d[]> kq = new List<Point2d[]>();
            for (int i = 0; i < a.Count; i++)
            {
                Point2d p = a[i], q = a[(i + 1) % a.Count];
                Vector2d d = q - p;
                double L = d.Length;
                if (L <= tol) continue;
                d = d / L;
                for (int j = 0; j < b.Count; j++)
                {
                    Vector2d r = b[j] - p, s = b[(j + 1) % b.Count] - p;
                    if (Math.Abs(d.X * r.Y - d.Y * r.X) > tol || Math.Abs(d.X * s.Y - d.Y * s.X) > tol) continue;
                    double t0 = Math.Max(0, Math.Min(r.DotProduct(d), s.DotProduct(d))), t1 = Math.Min(L, Math.Max(r.DotProduct(d), s.DotProduct(d)));
                    if (t1 - t0 > tol) kq.Add(new[] { p + d * t0, p + d * t1 });
                }
            }
            return kq;
        }

        /// Hai đầu chỗ chung (cầu khép khe) giữa f và g trên đường thẳng của đoạn chung dài nhất; dai = tổng chiều dài phần chung trên đường đó.
        /// null = không chung cạnh.
        static Point2d[] DauCau(List<Point2d> f, List<Point2d> g, double tol, out double dai)
        {
            dai = 0;
            List<Point2d[]> cc = CanhChungE(f, g, tol * 2);
            if (cc.Count == 0) return null;
            Point2d[] c0 = cc.OrderByDescending(c => c[0].GetDistanceTo(c[1])).First();
            Point2d o = c0[0];
            Vector2d u = (c0[1] - o).GetNormal();
            Func<Point2d, bool> tren = p => Math.Abs(u.X * (p.Y - o.Y) - u.Y * (p.X - o.X)) <= tol * 5;
            List<Point2d[]> cung = cc.Where(c => tren(c[0]) && tren(c[1])).ToList();
            double t0 = cung.SelectMany(c => c).Min(p => u.DotProduct(p - o)), t1 = cung.SelectMany(c => c).Max(p => u.DotProduct(p - o));
            dai = cung.Sum(c => c[0].GetDistanceTo(c[1]));
            return new[] { o + u * t0, o + u * t1 };
        }

        /// Đầu cầu e là GÓC LÕM của mặt gộp v (ngược chiều kim đồng hồ): đỉnh của v (≤ 10 mm), rẽ phải; một cạnh đi theo phương cầu u (mặt tường thẳng
        /// hàng hoặc nắp), cạnh kia lệch ≥ 60° so với u và dài ≥ dMin = tường vuông góc chạy tiếp về MỘT phía. Chữ T xuyên (tường chạy tiếp cả hai phía) thì
        /// e không còn là đỉnh của mặt gộp; nắp đầu tường (≤ bề dày tường) không đủ dMin.
        /// dDoc > 0: mặt theo phương cầu cũng phải chạy tiếp ≥ dDoc (mặt tường hành lang, không phải nắp đầu tường / đầu vách lửng); đo qua các
        /// bậc lệch ≤ 5 tol (khung 7 T2: mặt hai mặt kề lệch 5 mm, cạnh 0,57 m + bậc 5 mm + cạnh 1,5 m).
        static bool GocLom(List<Point2d> v, Point2d e, Vector2d u, double dMin, double tol, double dDoc = 0)
        {
            int n = v.Count, k = -1;
            double gan = tol * 5;
            for (int i = 0; i < n; i++) { double d = v[i].GetDistanceTo(e); if (d <= gan) { gan = d; k = i; } }
            if (k < 0) return false;
            Vector2d d1 = v[k] - v[(k - 1 + n) % n], d2 = v[(k + 1) % n] - v[k];
            if (d1.Length <= tol || d2.Length <= tol || d1.X * d2.Y - d1.Y * d2.X >= 0) return false;
            double c1 = Math.Abs(u.DotProduct(d1)) / d1.Length, c2 = Math.Abs(u.DotProduct(d2)) / d2.Length;
            if (Math.Max(c1, c2) < 0.97 || Math.Min(c1, c2) > 0.5 || (c1 <= c2 ? d1 : d2).Length < dMin) return false;
            if (dDoc <= 0) return true;
            int buoc = c1 <= c2 ? 1 : -1; // mặt theo phương cầu: cạnh sau (d2) hoặc cạnh trước (d1)
            double dai = 0;
            for (int i = 0, a = k; i < n && dai < dDoc; i++)
            {
                int b = (a + buoc + n) % n;
                Vector2d c = v[b] - v[a];
                if (c.Length > tol * 5 && Math.Abs(u.DotProduct(c)) / c.Length < 0.97) break;
                if (c.Length > tol * 5) dai += c.Length;
                a = b;
            }
            return dai >= dDoc;
        }

        /// Đầu cầu e nằm GIỮA một cạnh của v (cách mọi đỉnh > 5 tol): mép vùng gộp chạy thẳng qua đầu cầu (góc ngoài chữ L / chữ thập: mặt tường
        /// ngoài của hai đoạn hành lang thẳng hàng, không có tường cắt ngang).
        static bool ThangQua(List<Point2d> v, Point2d e, double tol)
        {
            if (v.Any(p => p.GetDistanceTo(e) <= tol * 5)) return false;
            for (int i = 0; i < v.Count; i++) if (CachDoan(new[] { v[i], v[(i + 1) % v.Count] }, e) <= tol * 5) return true;
            return false;
        }

        /// Các thành phần cầu (đoạn chung thẳng hàng, liền nhau) giữa a và b.
        static List<Point2d[]> ThanhPhanCau(List<Point2d> a, List<Point2d> b, double tol)
        {
            List<Point2d[]> kq = CanhChungE(a, b, tol * 2);
            for (bool doi = true; doi; )
            {
                doi = false;
                for (int i = 0; i < kq.Count && !doi; i++)
                    for (int j = i + 1; j < kq.Count && !doi; j++)
                    {
                        Point2d o = kq[i][0];
                        Vector2d u = (kq[i][1] - o).GetNormal();
                        Func<Point2d, bool> tren = p => Math.Abs(u.X * (p.Y - o.Y) - u.Y * (p.X - o.X)) <= tol * 5;
                        if (!tren(kq[j][0]) || !tren(kq[j][1])) continue;
                        double[] t = { 0, u.DotProduct(kq[i][1] - o), u.DotProduct(kq[j][0] - o), u.DotProduct(kq[j][1] - o) };
                        if (Math.Min(t[2], t[3]) > t[1] + tol * 5 || Math.Max(t[2], t[3]) < -tol * 5) continue;
                        kq[i] = new[] { o + u * t.Min(), o + u * t.Max() };
                        kq.RemoveAt(j);
                        doi = true;
                    }
            }
            return kq;
        }

        /// Vòng ngoài + MỘT vòng lỗ (hành lang vòng chữ O) -> một đa giác đơn: nối lỗ ra viền ở cặp đỉnh gần nhất bằng khe rộng eps (đường về trượt eps
        /// dọc cạnh kế), để Region (ChieuThongTang, KhoetOX) dựng được; mất ≈ eps x dài khe. null: khe tự cắt.
        static List<Point2d> NoiLo(List<Point2d> ngoai, List<Point2d> lo, double eps, double tol)
        {
            int n = ngoai.Count, h = lo.Count;
            double aDung = Math.Abs(DienTichDaGiac(ngoai)) - Math.Abs(DienTichDaGiac(lo));
            // vòng vào đã tự chạm (mặt sảnh Karaoke T1 có gai không bề rộng dọc nét thang xoắn): không đòi kết quả sạch hơn đầu vào, chỉ kiểm diện tích
            bool tcVao = TuCat(ngoai, tol) || TuCat(lo, tol);
            // cặp đỉnh gần nhất chưa chắc "nhìn thấy" nhau (khe cắt qua lỗ / viền ở hình lõm: Karaoke T1 quét 2 tầng): thử các cặp theo khoảng cách tăng dần
            var cap = (from i in Enumerable.Range(0, n) from j in Enumerable.Range(0, h) select new { i, j, d = ngoai[i].GetDistanceTo(lo[j]) }).OrderBy(c => c.d).Take(40);
            foreach (var c in cap)
            {
                int bi = c.i, bj = c.j;
                // khe rộng eps: trượt cặp đầu đường về (lỗ lùi về đỉnh trước, viền tiến tới đỉnh sau) hoặc cặp đầu đường đi; lấy cách không tự cắt
                for (int cach = 0; cach < 2; cach++)
                {
                    Point2d o1 = ngoai[bi], l1 = lo[bj], l2 = lo[bj], o2 = ngoai[bi];
                    if (cach == 0) { l2 = lo[bj] + (lo[(bj - 1 + h) % h] - lo[bj]).GetNormal() * eps; o2 = ngoai[bi] + (ngoai[(bi + 1) % n] - ngoai[bi]).GetNormal() * eps; }
                    else { o1 = ngoai[bi] + (ngoai[(bi - 1 + n) % n] - ngoai[bi]).GetNormal() * eps; l1 = lo[bj] + (lo[(bj + 1) % h] - lo[bj]).GetNormal() * eps; }
                    List<Point2d> kq = new List<Point2d>();
                    for (int i = 0; i < bi; i++) kq.Add(ngoai[i]);
                    kq.Add(o1);
                    kq.Add(l1);
                    for (int j = 1; j < h; j++) kq.Add(lo[(bj + j) % h]);
                    kq.Add(l2);
                    kq.Add(o2);
                    for (int i = bi + 1; i < n; i++) kq.Add(ngoai[i]);
                    double a = DienTichDaGiac(kq);
                    if (a > 0 && Math.Abs(a - aDung) <= eps * c.d * 2 + tol * tol && (tcVao || !TuCat(kq, tol))) return kq;
                }
            }
            return null;
        }

        /// Hành lang theo hình, mọi hình (chữ L, U dựng liền một mặt): bề rộng trung bình 2A/P ≤ 2,5 m và nửa chu vi ≥ 6 lần bề rộng đó.
        static bool HinhHanhLang(List<Point2d> f, double m)
        {
            double p = ChuVi(f) * m, w = p > 0 ? 2 * Math.Abs(DienTichDaGiac(f)) * m * m / p : 0;
            return w > 0 && w <= 2.5 && p / 2 >= 6 * w;
        }

        /// GopMatNho bước (hốc) + (e), người dùng 30/11 ("phòng không phải vuông vức, chữ L hoặc đa giác: cần cách nhận diện"):
        /// HỐC: mặt bị bỏ (chưa thuộc vùng nào), chỉ chung cầu với MỘT phòng, cầu ≥ 0,9 bề ngang mặt, sâu 0,6–1,5 m, không thiết bị / dấu hiệu WC,
        /// không ô X / thang / ram, không ký hiệu cửa ở cầu -> gộp vào phòng đó.
        /// (e) MIỆNG PHÒNG: hai phòng chỉ chung cầu (không nét thật, không ký hiệu cửa), hai đầu cầu là góc lõm (GocLom) -> một vùng chữ L / T / U.
        /// Giữ tách khi một mặt là hành lang (khung xoay rộng ≤ 2,5 m và dài ≥ 2,5 lần rộng, hoặc chữ HÀNH LANG),
        /// sảnh thang bộ, WC (dấu hiệu / thiết bị), ô X / lỗ thông tầng, thang bộ / ram, hoặc CẢ HAI mặt có chữ tên phòng.
        /// Dải mỏng ≤ 0,35 m giữa hai cầu song đôi (tường vẽ khúc rời, TESTBCHAY lửng P.M01) gộp kèm.
        static void GopMieng(List<List<Point2d>> mat, HashSet<List<Point2d>> giu, List<List<Point2d>> kq, List<Point2d[]> doan, List<Point2d> khuKhong,
            List<Point2d> vatDung, List<Point2d> hinhWc, List<Point2d[]> cua, List<List<Point2d>> thongTang, List<Point2d[]> thang, HashSet<List<Point2d>> sanhThang,
            NhanMieng mi, double m, double tol, Func<List<Point2d>, List<Point2d>, bool> cauCua)
        {
            Func<List<Point2d>, List<Point2d>> ccw = f => { List<Point2d> g = new List<Point2d>(f); if (DienTichDaGiac(g) < 0) g.Reverse(); return g; };
            Func<List<Point2d>, double> dt = f => Math.Abs(DienTichDaGiac(f)) * m * m;
            Func<List<Point2d>, string> so = f => Math.Round(dt(f), 2).ToString(CultureInfo.InvariantCulture);
            Func<Point2d[], Point2d> tamH = h => new Point2d((h[0].X + h[1].X) / 2, (h[0].Y + h[1].Y) / 2);
            Func<List<Point2d>, bool> coWc = f => khuKhong.Any(p => TrongDaGiac(f, p)) || hinhWc.Any(p => TrongDaGiac(f, p));
            Func<List<Point2d>, bool> coVat = f => vatDung.Any(p => TrongDaGiac(f, p)); // vatDung đã gồm hinhWc
            Func<List<Point2d>, List<Point2d>, bool> chungX = (f, o) => TrongDaGiac(f, TamO(o)) || TrongDaGiac(o, DiemTrongMat(f));
            Func<List<Point2d>, bool> laX = f => (thongTang != null && thongTang.Any(o => chungX(f, o))) || mi.OX.Any(o => chungX(f, o));
            Func<List<Point2d>, bool> coThang = f => (thang != null && thang.Any(h => TrongDaGiac(f, tamH(h)))) || mi.Ram.Any(h => TrongDaGiac(f, TamO(h)));
            Dictionary<List<Point2d>, double[]> khungF = new Dictionary<List<Point2d>, double[]>(); // KhungXoay từng mặt: vòng (e) hỏi lại cùng một mặt cho mọi cặp, mỗi lần đổi vùng lại hỏi từ đầu
            HashSet<List<Point2d>> hlGop = new HashSet<List<Point2d>>(); // hành lang chữ T / L đã gộp ở (e): khung xoay không còn hẹp dài nhưng vẫn là hành lang
            Func<List<Point2d>, bool> laHl = f =>
            {
                if (hlGop.Contains(f)) return true;
                double[] k;
                if (!khungF.TryGetValue(f, out k)) khungF[f] = k = KhungXoay(f);
                double r = k[0] * m, d = k[1] * m;
                // Không xét "≥ 2 cửa": tiền phòng 3,2 x 1,7 m của P.M01 (TESTBCHAY lửng, cửa WC + cửa sang P.M02) là phần của phòng (phong_vung.md 7b (d)).
                return (r <= 2.5 && d >= 2.5 * r) || mi.ChuHanhLang.Any(p => TrongDaGiac(f, p));
            };
            Func<List<Point2d>, bool> coTen = f => mi.Ten.Any(p => TrongDaGiac(f, p));
            // dải hẹp mở quá nửa chiều dài sang một phòng là một phần của phòng đó, không phải hành lang (01/12 "không có gì cả. Gộp lại vùng", 28/12 phòng ngủ ôm WC)
            Func<List<Point2d>, double, bool> daiMo = (f, mo) => mo * m > KHE_VACH_M && mo > 0.5 * KhungXoay(f)[1] && !mi.ChuHanhLang.Any(p => TrongDaGiac(f, p));
            double gn = 0.4 / m;
            Func<List<Point2d>, List<Point2d>, bool> hopGan = (a, b) => a.Max(q => q.X) >= b.Min(q => q.X) - gn && b.Max(q => q.X) >= a.Min(q => q.X) - gn
                && a.Max(q => q.Y) >= b.Min(q => q.Y) - gn && b.Max(q => q.Y) >= a.Min(q => q.Y) - gn;
            Func<List<Point2d>, bool> daDung = f => { Point2d c = DiemTrongMat(f); return kq.Any(z => TrongDaGiac(z, c)); };
            // Khối cứng (KhoiCung.cs CatVongHanhLang, 12/12): đoạn cắt vòng hành lang quanh khối phòng là ranh vùng (vung_diem_nut.md VONG, phong_vung.md
            // hành lang gấp khúc tách đoạn thẳng): không gộp hai mặt chung đoạn cắt.
            Func<List<Point2d>, List<Point2d>, bool> quaCat = (a, b) => nenKhoiRai != null && nenKhoiRai.DsCat.Any(c =>
                { Point2d gc = c[0] + (c[1] - c[0]) * 0.5; return CachVong(a, gc) <= 0.01 / m && CachVong(b, gc) <= 0.01 / m; });
            // Người dùng 30/11 20:50 (1/) + NGUYÊN TẮC GIAN PHÒNG 01/12: hành lang mọi hình (L, U, O, chữ thập) là MỘT vùng, chỉ chia ở tường / vách / cửa.
            // Cầu hành lang hợp lệ (trên các vòng của phần gộp): dài ≥ 0,6 m, mỗi đầu là GÓC LÕM có mặt tường chạy tiếp ≥ 0,6 m theo CẢ hai phương
            // (chữ T, góc trong chữ L) hoặc mép thẳng chạy qua (ThangQua: góc ngoài chữ L, hai đoạn chung mặt tường ngoài), và ít nhất một đầu là góc lõm.
            // Nắp đầu tường / đầu vách lửng (mặt theo phương cầu chỉ dày bằng tường) không đủ 0,6 m: khe vách lửng vẫn chia (20:50 (2/)).
            double d6 = 0.6 / m;
            Func<List<List<Point2d>>, Point2d[], bool> cauHl = (vong, c) =>
            {
                if (c[0].GetDistanceTo(c[1]) < d6) return false;
                Vector2d u = (c[1] - c[0]).GetNormal();
                Func<Point2d, int> loai = e =>
                {
                    foreach (List<Point2d> l in vong) if (GocLom(l, e, u, d6, tol, d6)) return 2;
                    foreach (List<Point2d> l in vong) if (ThangQua(l, e, tol)) return 1;
                    // nắp đầu tường (góc lõm, cạnh vuông góc chỉ dày bằng tường): chỉ nhận khi cầu rộng hơn ô cửa đi (KHE_VACH_M; TESTBCHAY T1 khe
                    // 2,5 m giữa góc phòng và đầu tường khối thang, luật "AI vẽ vùng" 2: thuộc hành lang); khe ≤ 1,5 m = ô cửa: vẫn chia (20:50 (2/)).
                    if (c[0].GetDistanceTo(c[1]) * m > KHE_VACH_M) foreach (List<Point2d> l in vong) if (GocLom(l, e, u, tol, tol)) return 1;
                    return 0;
                };
                int a = loai(c[0]), b = loai(c[1]);
                return a > 0 && b > 0 && a + b >= 3;
            };
            // Gộp hành lang g với mặt f qua MỌI cầu chung (không nét thật: GopHaiVong; không ký hiệu cửa: cauCua; mọi cầu hợp lệ cauHl).
            // Hai cầu rời = hành lang vòng chữ O quanh khối phòng: nối lỗ ra viền bằng khe 5 mm (NoiLo; mất ≈ 0,01 m²) để vẫn là MỘT polyline.
            // Item2 = số cầu. null: không gộp được.
            Func<List<Point2d>, List<Point2d>, Tuple<List<Point2d>, int>> gopHl = (g, f) =>
            {
                if (!hopGan(f, g) || cauCua(f, g) || quaCat(f, g)) return null;
                List<List<Point2d>> vong = GopHaiVong(g, f, doan, tol);
                if (vong == null || vong.Count > 2) return null;
                List<Point2d[]> tp = ThanhPhanCau(f, g, tol);
                if (tp.Count == 0 || !tp.All(c => cauHl(vong, c))) return null;
                if (vong.Count == 1) return Tuple.Create(ccw(vong[0]), tp.Count);
                List<List<Point2d>> ds = vong.OrderByDescending(l => Math.Abs(DienTichDaGiac(l))).ToList();
                if (DienTichDaGiac(ds[0]) <= 0 || DienTichDaGiac(ds[1]) >= 0) return null;
                List<Point2d> k = NoiLo(ds[0], ds[1], 0.005 / m, tol);
                if (k == null) return null;
                mi.VongO[k] = new[] { ds[0], ds[1] };
                return Tuple.Create(k, tp.Count);
            };
            // Hành lang không chữ nhật (chữ L, U dựng liền một mặt; khung 7 T2 hành lang chữ L 187,35 m²): khung xoay không hẹp nên laHl không nhận.
            // Bề rộng trung bình 2A/P ≤ 2,5 m và nửa chu vi ≥ 6 lần bề rộng đó (phòng chữ L 6 x 6 khuyết 3 x 3: 2,25 m nhưng chỉ 5,3 lần). Chỉ dùng cho
            // gộp hành lang mới (gopHl, ô giao): không đổi phân loại hành lang của bước (e) cũ và hốc.
            Func<List<Point2d>, bool> laHl2 = f => laHl(f) || HinhHanhLang(f, m);
            // Ô kề lỗ thông tầng (chung cạnh ≥ 1 m): luật 27/11 mục 6 "khoảng trống giữa phòng và lỗ thông tầng có vùng riêng" (TESTBCHAY T2
            // ô 14,58; mâu thuẫn GIAN PHÒNG đang chờ người dùng chốt, C1 soát 01/12): không làm ô giao hành lang.
            List<List<Point2d>> oXKe = thongTang ?? new List<List<Point2d>>(); // chỉ lỗ thông tầng / sảnh X lớn: ô X hộp kỹ thuật, giếng thang máy không tính
            Func<List<Point2d>, bool> keX = f => oXKe.Any(o =>
            {
                if (!hopGan(f, o) || chungX(f, o)) return false;
                double ox = Math.Min(f.Max(q => q.X), o.Max(q => q.X)) - Math.Max(f.Min(q => q.X), o.Min(q => q.X));
                double oy = Math.Min(f.Max(q => q.Y), o.Max(q => q.Y)) - Math.Max(f.Min(q => q.Y), o.Min(q => q.Y));
                return Math.Max(ox, oy) * m >= 1;
            });

            // Người dùng 30/11 22:05 (khung 6 hoc_bao_chay, dải 0,6 x 3,8 m giữa hàng cột và mặt ngoài: "có chấm tròn và mũi tên, tức là nó là tam cấp"):
            // dải có đường đi bậc mà chấm (đầu thấp) nằm ngoài mọi phòng = tam cấp ngoài nhà: không vùng, không gộp làm hốc vào sảnh / phòng.
            List<BacTam> tamCap = TamCapNgoai(mi.Bac, kq);
            double nhB = 0.3 / m;
            Func<List<Point2d>, bool> laTamCap = f => { Point2d c = DiemTrongMat(f); return tamCap.Any(b => b.Hop.Min(p => p.X) - nhB <= c.X && c.X <= b.Hop.Max(p => p.X) + nhB
                && b.Hop.Min(p => p.Y) - nhB <= c.Y && c.Y <= b.Hop.Max(p => p.Y) + nhB); };

            // HỐC. Lần sau (lai), khi (e) đã gộp xong phòng: hốc nằm sau dải mỏng của bề dày tường, và hốc nông có kính phía ngoài (cửa sổ lồi) cũng thuộc phòng (người dùng 28/12)
            List<List<Point2d>> manh = mat.Where(f0 => !giu.Contains(f0) && dt(f0) <= 0.5 && RongHepNhat(f0) * m <= 0.35 && !daDung(f0)).Select(ccw).ToList();
            HashSet<List<Point2d>> ghiTam = new HashSet<List<Point2d>>(); // bước hốc chạy hai lần: mỗi dải tam cấp in một lần
            Action<bool> gopHoc = lai =>
            {
            foreach (List<Point2d> f0 in mat)
            {
                if (giu.Contains(f0)) continue;
                double a0 = dt(f0);
                if (a0 < 0.2 || a0 > 6 || daDung(f0) || coVat(f0) || coWc(f0) || laX(f0) || coThang(f0)) continue;
                List<Point2d> f = ccw(f0);
                int chon = -1, soKe = 0;
                List<Point2d> moi = null;
                for (int i = 0; i < kq.Count && soKe < 2; i++)
                {
                    if (!hopGan(f, kq[i])) continue;
                    List<Point2d> g = GopHai(kq[i], f, doan, tol);
                    if (g == null) continue;
                    soKe++; chon = i; moi = g;
                }
                // Hốc chỉ gộp vào PHÒNG, không vào dải hành lang (30/11, khung 6 hoc_bao_chay: ô 2,24 m² giữa hai cột mép hành lang bên gộp vào
                // hành lang làm dải đổi hình, bo_hanh_lang_ben không nhận nữa: 4 hành lang bên 116 / 113 / 49 / 18 m² thành vùng; luật 27/11 (1):
                // hành lang mỗi đoạn thẳng một vùng chữ nhật).
                if (lai && soKe == 0)
                {
                    List<Point2d> qua = null;
                    foreach (List<Point2d> s in manh)
                    {
                        List<Point2d> fs = !hopGan(s, f) || daDung(s) ? null : GopHai(f, s, doan, tol);
                        if (fs == null) continue;
                        if (cauCua(f, s)) { soKe = 2; break; } // miệng có cánh cửa: ô sau cửa (xưởng 28/12, buồng đệm trước thang), không phải hốc của phòng
                        for (int i = 0; i < kq.Count && soKe < 2; i++)
                        {
                            List<Point2d> g = !hopGan(fs, kq[i]) ? null : GopHai(kq[i], fs, doan, tol);
                            if (g != null) { soKe++; chon = i; moi = g; qua = fs; }
                        }
                    }
                    if (soKe == 1) f = qua;
                }
                if (soKe != 1 || cauCua(f, kq[chon]) || laHl(kq[chon])) continue;
                double lc;
                Point2d[] dc = DauCau(f, kq[chon], tol, out lc);
                if (dc == null || dc[0].GetDistanceTo(dc[1]) <= tol) continue;
                Vector2d u = (dc[1] - dc[0]).GetNormal(), nn = u.GetPerpendicularVector();
                double ngang = f.Max(q => u.DotProduct(q.GetAsVector())) - f.Min(q => u.DotProduct(q.GetAsVector()));
                double sau = (f.Max(q => nn.DotProduct(q.GetAsVector())) - f.Min(q => nn.DotProduct(q.GetAsVector()))) * m;
                // sâu < 0,6 m: dải trong bề dày tường (ngưỡng cửa, ô cửa sổ: bước (c)), bậc tường (LamGon kẻ thẳng), dải hộp kỹ thuật (TESTVUNGBCHAY tầng 1:
                // dải 3 x 0,4 m dưới hộp kỹ thuật lửng, mốc đã duyệt không vùng) - không phải hốc
                if (lc < 0.9 * ngang || sau > 1.5 || sau < 0.6 - 0.01 && !(lai && sau > KC_DAY_MAX_M && CoKinh(f, doan, dc, m, tol))) continue;
                if (laTamCap(f)) { if (ghiTam.Add(f0)) mi.TamCap.Add(Math.Round(a0, 2)); continue; }
                mi.Ghi.Add("hoc " + so(f) + "+" + so(kq[chon]) + "->" + so(moi));
                if (sanhThang != null && sanhThang.Remove(kq[chon])) sanhThang.Add(moi);
                kq[chon] = moi;
                mi.Hoc++;
                if (sau < 0.6 - 0.01) mi.HocKinh.Add(DiemTrongMat(f));
            }
            };
            gopHoc(false);

            // (e) MIỆNG PHÒNG
            HashSet<string> daGiu = new HashSet<string>();
            Func<List<Point2d>, string> khoa = f => { Point2d c = DiemTrongMat(f); return Math.Round(c.X * m, 1).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(c.Y * m, 1).ToString(CultureInfo.InvariantCulture); };
            // lượt sau mới nhận chỗ hở một bên góc phòng, một bên mặt tường thẳng: ô giao hành lang (f) phải ghép xong trước, kẻo dính vào sảnh rồi các nhánh hành lang bị tách (nhà ở xã hội 28/12)
            foreach (bool motGoc in new[] { false, true })
            {
            for (bool doi = true; doi; )
            {
                doi = false;
                foreach (int i in Enumerable.Range(0, kq.Count).OrderBy(x => dt(kq[x])).ToList())
                {
                    List<Point2d> f = kq[i];
                    int chon = -1;
                    List<Point2d> moi = null, sChon = null;
                    bool hlChon = false;
                    for (int j = 0; j < kq.Count; j++)
                    {
                        List<Point2d> g = kq[j];
                        if (j == i || dt(g) < dt(f) || (dt(g) == dt(f) && j < i) || !hopGan(f, g) || quaCat(f, g)) continue;
                        // Người dùng 30/11 ("1 vùng. Nếu có vách hay tường hoặc cửa trượt hoặc cửa tại hành lang thì mới phân vùng"): HAI mặt đều là hành lang,
                        // chỉ chung cầu không cửa, hai đầu cầu là góc lõm (chữ T, khe thẳng hàng) -> MỘT vùng (thay luật 27/11 "mỗi đoạn thẳng một vùng").
                        // Một mặt hành lang, mặt kia là phòng / sảnh: vẫn tách. Chữ tên trên hai đoạn hành lang không giữ tách.
                        // Sửa vòng 1 (soát 01/12 S1, S2): hai đoạn hành lang gặp nhau ở GÓC chữ L (đầu ngoài của cầu là mép thẳng, không phải góc lõm) hoặc
                        // khép vòng chữ O (hai cầu rời) trước bị giữ tách: nay xét thêm gopHl.
                        bool hlF = laHl(f), hlG = laHl(g), haiHl = hlF && hlG, haiHl2 = laHl2(f) && laHl2(g);
                        List<Point2d> f2 = f, s0 = null;
                        List<Point2d> gh = GopHai(g, f, doan, tol), v = null;
                        double mo = 0; // bề rộng chỗ hở giữa hai phòng
                        if (gh == null)
                            foreach (List<Point2d> s in manh)
                            {
                                if (!hopGan(s, f) || !hopGan(s, g)) continue;
                                List<Point2d> fs = GopHai(f, s, doan, tol);
                                if (fs == null) continue;
                                gh = GopHai(g, fs, doan, tol);
                                if (gh != null) { f2 = fs; s0 = s; break; }
                            }
                        if (gh != null && !cauCua(f2, g))
                        {
                            double lc;
                            Point2d[] dc = DauCau(f2, g, tol, out lc);
                            if (dc != null && lc * m >= 0.6)
                            {
                                Vector2d u = (dc[1] - dc[0]).GetNormal();
                                v = ccw(gh);
                                bool l0 = GocLom(v, dc[0], u, 0.6 / m, tol), l1 = GocLom(v, dc[1], u, 0.6 / m, tol);
                                // người dùng 28/12 (phòng ngủ ôm WC) "Một vùng thôi": chỗ hở quá 1,5 m, một bên là góc phòng, bên kia mặt tường chạy thẳng qua: cũng là phòng chữ L
                                if (!(l0 && l1) && !(motGoc && lc * m > KHE_VACH_M && (l0 && ThangQua(v, dc[1], tol) || l1 && ThangQua(v, dc[0], tol)))) v = null;
                                else mo = lc;
                            }
                        }
                        if (v == null && haiHl2)
                        {
                            Tuple<List<Point2d>, int> r = gopHl(g, f);
                            if (r != null) { v = r.Item1; f2 = f; s0 = null; hlF = hlG = haiHl = true; }
                        }
                        if (v == null) continue;
                        string ly = hlF != hlG && !daiMo(hlF ? f : g, mo) ? "hanh_lang" : sanhThang != null && (sanhThang.Contains(f) || sanhThang.Contains(g)) ? "sanh_thang"
                            : coWc(f) || coWc(g) || coVat(f) ? "wc" : laX(f) || laX(g) ? "o_x" : coThang(f) || coThang(g) ? "thang" : !haiHl && coTen(f) && coTen(g) ? "hai_ten" : null;
                        if (ly != null)
                        {
                            string k2 = khoa(f) + "|" + khoa(g);
                            if (daGiu.Add(k2)) { mi.Mieng++; mi.Giu++; mi.Ghi.Add("giu " + so(f) + "|" + so(g) + " " + ly); }
                            continue;
                        }
                        if (chon < 0 || dt(g) > dt(kq[chon])) { chon = j; moi = v; sChon = s0; hlChon = haiHl; }
                    }
                    if (chon < 0) continue;
                    mi.Mieng++; mi.Gop++;
                    mi.Ghi.Add(so(f) + "+" + so(kq[chon]) + "->" + so(moi) + (hlChon ? " hanh_lang" : ""));
                    if (hlChon) { hlGop.Add(moi); mi.HanhLang++; }
                    kq[chon] = moi;
                    kq.RemoveAt(i);
                    if (sChon != null) manh.Remove(sChon);
                    doi = true;
                    break;
                }
            }

            // (f) Ô GIAO HÀNH LANG (sửa vòng 1, soát 01/12 S1, S2): mặt không hẹp dài (ô giữa chữ thập 3,9 x 3 m khung 7; khối hành lang + sảnh 122 m²
            // TESTBCHAY T1) nối với hành lang qua ≥ 2 cầu hợp lệ (nhiều nhánh, hoặc hai đầu của cùng một hành lang = vòng chữ O) là chỗ giao của hành lang:
            // gộp làm một vùng hành lang. Mặt có chữ tên phòng, WC / thiết bị, ô X, thang, tam cấp, sảnh thang bộ, ô kề lỗ thông tầng (keX) không phải ô
            // giao. Sảnh chỉ chung MỘT cầu với hành lang vẫn tách (luật 26/11 (1), chờ người dùng chốt C2).
            for (bool doi = true; doi; )
            {
                doi = false;
                for (int i = 0; i < kq.Count && !doi; i++)
                {
                    List<Point2d> f = kq[i];
                    if (laHl2(f)) continue;
                    if (coTen(f) || coWc(f) || coVat(f) || laX(f) || coThang(f) || keX(f) || laTamCap(f) || (sanhThang != null && sanhThang.Contains(f))) continue;
                    List<int> ke = new List<int>();
                    int soCau = 0;
                    for (int j = 0; j < kq.Count; j++)
                    {
                        if (j == i || !laHl2(kq[j]) || (sanhThang != null && sanhThang.Contains(kq[j]))) continue;
                        Tuple<List<Point2d>, int> r = gopHl(kq[j], f);
                        if (r == null) continue;
                        ke.Add(j);
                        soCau += r.Item2;
                    }
                    if (soCau < 2) continue;
                    List<Point2d> moi = f;
                    foreach (int j in ke)
                    {
                        Tuple<List<Point2d>, int> r = gopHl(kq[j], moi);
                        if (r == null) { moi = null; break; }
                        moi = r.Item1;
                    }
                    string ten = so(f) + "+" + string.Join("+", ke.Select(j => so(kq[j])));
                    if (moi == null)
                    {
                        if (daGiu.Add("giao|" + khoa(f))) { mi.Giu++; mi.Ghi.Add("giu_giao " + ten); }
                        continue;
                    }
                    mi.Mieng++; mi.Gop++; mi.HanhLang++;
                    mi.Ghi.Add("giao " + ten + "->" + so(moi) + (soCau > ke.Count ? " vong" : ""));
                    HashSet<List<Point2d>> bo = new HashSet<List<Point2d>>(ke.Select(j => kq[j])) { f };
                    kq.RemoveAll(bo.Contains);
                    kq.Add(moi);
                    hlGop.Add(moi);
                    doi = true;
                }
            }
            }
            gopHoc(true);
        }

        /// Hốc f (miệng dc) có kính ở phía ngoài: một cạnh dài từ 0,4 m của hốc, cách miệng, mà trong 0,35 m ra ngoài có nét song song phủ quá nửa cạnh, giữa hai nét còn nét
        /// kính phủ quá nửa cạnh (cửa sổ, vách kính lồi). Tường trơn hai nét, hộp kỹ thuật không có nét giữa.
        static bool CoKinh(List<Point2d> f, List<Point2d[]> doan, Point2d[] dc, double m, double tol)
        {
            List<Point2d> g = new List<Point2d>(f);
            if (DienTichDaGiac(g) < 0) g.Reverse();
            for (int i = 0; i < g.Count; i++)
            {
                Point2d a = g[i], b = g[(i + 1) % g.Count];
                double L = a.GetDistanceTo(b);
                if (L * m < 0.4 || CachDoan(dc, a + (b - a) * 0.5) <= tol * 5) continue;
                Vector2d u = (b - a) / L, ra = new Vector2d(u.Y, -u.X); // f ngược chiều kim đồng hồ: ra ngoài là bên phải
                List<double[]> net = new List<double[]>(); // cách cạnh, từ, đến
                foreach (Point2d[] s in doan)
                {
                    Vector2d d = s[1] - s[0];
                    if (d.Length <= tol || Math.Abs(ra.DotProduct(d)) > 0.02 * d.Length) continue;
                    double x = ra.DotProduct(s[0] - a), t0 = u.DotProduct(s[0] - a), t1 = u.DotProduct(s[1] - a);
                    if (x > tol * 5 && x * m <= KC_DAY_MAX_M) net.Add(new[] { x, Math.Max(0, Math.Min(t0, t1)), Math.Min(L, Math.Max(t0, t1)) });
                }
                Func<IEnumerable<double[]>, double> phu = ds => { double s = 0, den = 0; foreach (double[] z in ds.Where(z => z[2] > z[1]).OrderBy(z => z[1])) { s += Math.Max(0, z[2] - Math.Max(den, z[1])); den = Math.Max(den, z[2]); } return s; };
                foreach (double x in net.Select(z => z[0]).Distinct())
                    if (phu(net.Where(z => Math.Abs(z[0] - x) <= tol * 5)) > 0.5 * L && phu(net.Where(z => z[0] < x - tol * 5)) > 0.5 * L) return true;
            }
            return false;
        }
    }
}
