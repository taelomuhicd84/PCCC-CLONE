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
            public List<Point2d> ChuHanhLang = new List<Point2d>();       // chữ HÀNH LANG
            public List<List<Point2d>> OX = new List<List<Point2d>>();    // ô X cỡ giếng (không rải)
            public List<Point2d[]> Ram = new List<Point2d[]>();           // hộp ram dốc
            public List<BacTam> Bac = new List<BacTam>();                 // đường đi bậc chấm + mũi tên (SanTamCap.cs): dải tam cấp không gộp làm hốc
            public List<double> TamCap = new List<double>();              // m² dải hốc không gộp vì là tam cấp ngoài nhà (in bo_tam_cap=)
            public int Mieng, Gop, Giu, Hoc, HanhLang;                    // cặp mặt có miệng phòng / đã gộp / giữ tách; hốc đã gộp; trong số gộp: hành lang + hành lang
            public List<string> Ghi = new List<string>();                 // m² trước -> sau, lý do giữ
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
        static bool GocLom(List<Point2d> v, Point2d e, Vector2d u, double dMin, double tol)
        {
            int n = v.Count, k = -1;
            double gan = tol * 5;
            for (int i = 0; i < n; i++) { double d = v[i].GetDistanceTo(e); if (d <= gan) { gan = d; k = i; } }
            if (k < 0) return false;
            Vector2d d1 = v[k] - v[(k - 1 + n) % n], d2 = v[(k + 1) % n] - v[k];
            if (d1.Length <= tol || d2.Length <= tol || d1.X * d2.Y - d1.Y * d2.X >= 0) return false;
            double c1 = Math.Abs(u.DotProduct(d1)) / d1.Length, c2 = Math.Abs(u.DotProduct(d2)) / d2.Length;
            return Math.Max(c1, c2) >= 0.97 && Math.Min(c1, c2) <= 0.5 && (c1 <= c2 ? d1 : d2).Length >= dMin;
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
            Func<List<Point2d>, bool> coThang = f => (thang != null && thang.Any(h => TrongDaGiac(f, tamH(h)))) || mi.Ram.Any(h => TrongDaGiac(f, tamH(h)));
            HashSet<List<Point2d>> hlGop = new HashSet<List<Point2d>>(); // hành lang chữ T / L đã gộp ở (e): khung xoay không còn hẹp dài nhưng vẫn là hành lang
            Func<List<Point2d>, bool> laHl = f =>
            {
                if (hlGop.Contains(f)) return true;
                double[] k = KhungXoay(f);
                double r = k[0] * m, d = k[1] * m;
                // Không xét "≥ 2 cửa": tiền phòng 3,2 x 1,7 m của P.M01 (TESTBCHAY lửng, cửa WC + cửa sang P.M02) là phần của phòng (phong_vung.md 7b (d)).
                return (r <= 2.5 && d >= 2.5 * r) || mi.ChuHanhLang.Any(p => TrongDaGiac(f, p));
            };
            Func<List<Point2d>, bool> coTen = f => mi.Ten.Any(p => TrongDaGiac(f, p));
            double gn = 0.4 / m;
            Func<List<Point2d>, List<Point2d>, bool> hopGan = (a, b) => a.Max(q => q.X) >= b.Min(q => q.X) - gn && b.Max(q => q.X) >= a.Min(q => q.X) - gn
                && a.Max(q => q.Y) >= b.Min(q => q.Y) - gn && b.Max(q => q.Y) >= a.Min(q => q.Y) - gn;
            Func<List<Point2d>, bool> daDung = f => { Point2d c = DiemTrongMat(f); return kq.Any(z => TrongDaGiac(z, c)); };

            // Người dùng 30/11 22:05 (khung 6 hoc_bao_chay, dải 0,6 x 3,8 m giữa hàng cột và mặt ngoài: "có chấm tròn và mũi tên, tức là nó là tam cấp"):
            // dải có đường đi bậc mà chấm (đầu thấp) nằm ngoài mọi phòng = tam cấp ngoài nhà: không vùng, không gộp làm hốc vào sảnh / phòng.
            List<BacTam> tamCap = TamCapNgoai(mi.Bac, kq);
            double nhB = 0.3 / m;
            Func<List<Point2d>, bool> laTamCap = f => { Point2d c = DiemTrongMat(f); return tamCap.Any(b => b.Hop.Min(p => p.X) - nhB <= c.X && c.X <= b.Hop.Max(p => p.X) + nhB
                && b.Hop.Min(p => p.Y) - nhB <= c.Y && c.Y <= b.Hop.Max(p => p.Y) + nhB); };

            // HỐC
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
                if (soKe != 1 || cauCua(f, kq[chon]) || laHl(kq[chon])) continue;
                double lc;
                Point2d[] dc = DauCau(f, kq[chon], tol, out lc);
                if (dc == null || dc[0].GetDistanceTo(dc[1]) <= tol) continue;
                Vector2d u = (dc[1] - dc[0]).GetNormal(), nn = u.GetPerpendicularVector();
                double ngang = f.Max(q => u.DotProduct(q.GetAsVector())) - f.Min(q => u.DotProduct(q.GetAsVector()));
                double sau = (f.Max(q => nn.DotProduct(q.GetAsVector())) - f.Min(q => nn.DotProduct(q.GetAsVector()))) * m;
                // sâu < 0,6 m: dải trong bề dày tường (ngưỡng cửa, ô cửa sổ: bước (c)), bậc tường (LamGon kẻ thẳng), dải hộp kỹ thuật (TESTVUNGBCHAY tầng 1:
                // dải 3 x 0,4 m dưới hộp kỹ thuật lửng, mốc đã duyệt không vùng) - không phải hốc
                if (lc < 0.9 * ngang || sau > 1.5 || sau < 0.6 - 0.01) continue;
                if (laTamCap(f)) { mi.TamCap.Add(Math.Round(a0, 2)); continue; }
                mi.Ghi.Add("hoc " + so(f) + "+" + so(kq[chon]) + "->" + so(moi));
                if (sanhThang != null && sanhThang.Remove(kq[chon])) sanhThang.Add(moi);
                kq[chon] = moi;
                mi.Hoc++;
            }

            // (e) MIỆNG PHÒNG
            List<List<Point2d>> manh = mat.Where(f0 => !giu.Contains(f0) && dt(f0) <= 0.5 && RongHepNhat(f0) * m <= 0.35 && !daDung(f0)).Select(ccw).ToList();
            HashSet<string> daGiu = new HashSet<string>();
            Func<List<Point2d>, string> khoa = f => { Point2d c = DiemTrongMat(f); return Math.Round(c.X * m, 1).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(c.Y * m, 1).ToString(CultureInfo.InvariantCulture); };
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
                        if (j == i || dt(g) < dt(f) || (dt(g) == dt(f) && j < i) || !hopGan(f, g)) continue;
                        List<Point2d> f2 = f, s0 = null;
                        List<Point2d> gh = GopHai(g, f, doan, tol);
                        if (gh == null)
                            foreach (List<Point2d> s in manh)
                            {
                                if (!hopGan(s, f) || !hopGan(s, g)) continue;
                                List<Point2d> fs = GopHai(f, s, doan, tol);
                                if (fs == null) continue;
                                gh = GopHai(g, fs, doan, tol);
                                if (gh != null) { f2 = fs; s0 = s; break; }
                            }
                        if (gh == null || cauCua(f2, g)) continue;
                        double lc;
                        Point2d[] dc = DauCau(f2, g, tol, out lc);
                        if (dc == null || lc * m < 0.6) continue;
                        Vector2d u = (dc[1] - dc[0]).GetNormal();
                        List<Point2d> v = ccw(gh);
                        if (!GocLom(v, dc[0], u, 0.6 / m, tol) || !GocLom(v, dc[1], u, 0.6 / m, tol)) continue;
                        // Người dùng 30/11 ("1 vùng. Nếu có vách hay tường hoặc cửa trượt hoặc cửa tại hành lang thì mới phân vùng"): HAI mặt đều là hành lang,
                        // chỉ chung cầu không cửa, hai đầu cầu là góc lõm (chữ T, khe thẳng hàng) -> MỘT vùng (thay luật 27/11 "mỗi đoạn thẳng một vùng").
                        // Một mặt hành lang, mặt kia là phòng / sảnh: vẫn tách. Chữ tên trên hai đoạn hành lang không giữ tách.
                        bool hlF = laHl(f), hlG = laHl(g), haiHl = hlF && hlG;
                        string ly = hlF != hlG ? "hanh_lang" : sanhThang != null && (sanhThang.Contains(f) || sanhThang.Contains(g)) ? "sanh_thang"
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
        }
    }
}
