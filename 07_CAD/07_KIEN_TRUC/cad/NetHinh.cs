// Phân loại nét theo HÌNH (luật 05/12, mốc VUNG_LOIVUNG bước S1; tri thức 07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md mục LUẬT 05/12).
// Tên layer chỉ còn là gợi ý phụ: bóng trục, thẻ ký hiệu, cao độ nhận theo hình (không làm tường dù nằm layer "tuong"); vòng textbox của hatch bỏ;
// nét dưới WIPEOUT bỏ; kính / cửa sổ (≥ 3 nét song song sát nhau) trên layer cửa vẫn là ranh phòng; vòng hatch dải tường
// trên layer thường làm lượt chỉ-tường bị bỏ (dựng bằng mọi nét); lan can = cặp nét 30–120 mm không hatch (đếm + lưu cho bước S3). Gọi từ ThuNet / MatChon (NhanVung.cs) trước CacMat.
using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;

namespace TKPCCC
{
    public partial class Lenh
    {
        /// Mây khoanh vùng sửa đổi (REVCLOUD) theo hình: từ 8 đoạn cung 110° cùng chiều (REVCLOUD luôn vẽ cung 110°, bulge tan 27,5° = 0,5206), chiếm từ 80 % số đoạn, quá nửa số đỉnh nối hai cung gãy tiếp tuyến ≥ 45° (mũi nhọn).
        /// Tường cong ghép nhiều cung tiếp tuyến liền, lan can vỏ sò, tường hốc vòm, tường cọc nhồi (cung khác 110°) nên không dính. Hoàng Anh 2 T1: mây layer "01 - TUONG" chắn hành lang 33 m², cắt chéo sảnh.
        /// shortcut: block tỉ lệ X khác Y bị Explode thành elip nên cách cũ không nhận ra mây bên trong; gặp bản vẽ thật thì đọc polyline từ BlockTableRecord.
        static bool MayKhoanh(Polyline pl)
        {
            int nv = pl.NumberOfVertices, so = pl.Closed ? nv : nv - 1;
            if (so < 8) return false;
            List<double[]> d = new List<double[]>(); // phương dây cung, nửa góc ở tâm (dấu theo bulge, 0 = đoạn thẳng)
            for (int i = 0; i < so; i++)
            {
                Vector2d v = pl.GetPoint2dAt((i + 1) % nv) - pl.GetPoint2dAt(i);
                if (v.Length > 1e-9) d.Add(new[] { v.Angle, 2 * Math.Atan(pl.GetBulgeAt(i)) }); // đỉnh trùng: không phải đoạn
            }
            int trai = d.Count(x => Math.Abs(Math.Tan(x[1] / 2) - 0.5206) < 0.005), phai = d.Count(x => Math.Abs(Math.Tan(x[1] / 2) + 0.5206) < 0.005);
            if (Math.Max(trai, phai) < 8 || Math.Max(trai, phai) < 0.8 * d.Count) return false;
            int noi = 0, gay = 0;
            for (int i = pl.Closed ? 0 : 1; i < d.Count; i++)
            {
                double[] a = d[(i + d.Count - 1) % d.Count], b = d[i];
                if (Math.Abs(a[1]) <= 1e-6 || Math.Abs(b[1]) <= 1e-6) continue;
                noi++;
                if (Math.Abs(Math.IEEERemainder(b[0] - b[1] - a[0] - a[1], 2 * Math.PI)) >= Math.PI / 4) gay++;
            }
            return 2 * gay > noi;
        }

        /// Block chú thích theo hình (D10): 1 = bóng trục (vòng 0,2–1 m, không hatch, mọi nét khác trong 2,2 r quanh tâm, có chữ hoặc vạch thò ra ngoài vòng);
        /// 2 = thẻ / ký hiệu (có WIPEOUT, cỡ ≤ 3 m; hoặc có chữ, cỡ ≤ 2 m, không cung cánh cửa, không ô cột 4 cạnh 0,15–1 m); 0 = không phải.
        /// Cỡ = hộp bao các đối tượng thấy được trừ LEADER.
        static int KhoiChuThich(NenVung n, BlockReference br, DBObjectCollection con)
        {
            double k = 0.002 / n.Tol; // đơn vị bản vẽ -> m (n.Tol = 2 mm)
            List<Entity> ds = con.Cast<DBObject>().OfType<Entity>().Where(e => e.Visible).ToList();
            if (ds.Count == 0) return 0;
            bool coWo = ds.Any(e => e is Wipeout), coChu = ds.Any(e => e is DBText || e is MText);
            if (!coChu && br.Database != null) try { coChu = br.AttributeCollection.Count > 0; } catch (System.Exception) { }
            Circle[] tron = ds.OfType<Circle>().Where(c => c.Radius * k >= 0.2 && c.Radius * k <= 1).ToArray();
            if (!coWo && !coChu && tron.Length == 0) return 0; // đa số block (cột, cửa, thiết bị): thoát sớm, không tính hộp bao
            // cỡ block không tính LEADER (đường dẫn thẻ kéo xa); block cả tầng có WIPEOUT (xưởng Quyết Thắng) không phải thẻ. Quá 3 m thì dừng.
            double co = 0;
            Extents3d? xs = null;
            foreach (Entity e in ds)
            {
                if (e is Leader) continue;
                try { Extents3d x = e.GeometricExtents; if (xs.HasValue) { Extents3d t = xs.Value; t.AddExtents(x); xs = t; } else xs = x; }
                catch (System.Exception) { continue; } // không hộp bao: bỏ qua
                co = Math.Max(xs.Value.MaxPoint.X - xs.Value.MinPoint.X, xs.Value.MaxPoint.Y - xs.Value.MinPoint.Y) * k;
                if (co > 3) break;
            }
            if (coWo && co <= 3) return 2;
            if (ds.Any(e => CungCua(n, e) != null)) return 0;
            if (tron.Length > 0 && !ds.Any(e => e is Hatch))
            {
                Circle c0 = tron.OrderByDescending(c => c.Radius).First();
                double r = c0.Radius, xa = 0;
                bool gon = true;
                foreach (Entity e in ds)
                {
                    if (e is DBText || e is MText) continue;
                    try
                    {
                        Extents3d x = e.GeometricExtents;
                        double d = new[] { x.MinPoint, x.MaxPoint, new Point3d(x.MinPoint.X, x.MaxPoint.Y, 0), new Point3d(x.MaxPoint.X, x.MinPoint.Y, 0) }
                            .Max(p => new Point2d(p.X, p.Y).GetDistanceTo(new Point2d(c0.Center.X, c0.Center.Y)));
                        // góc hộp bao: vòng bán kính r có góc hộp cách tâm r√2
                        xa = Math.Max(xa, e is Circle ? ((Circle)e).Radius : d);
                        if (d > 2.2 * r * Math.Sqrt(2)) { gon = false; break; }
                    }
                    catch (System.Exception) { } // không hộp bao: bỏ qua đối tượng đó
                }
                if (gon && (coChu || xa > 1.05 * r)) return 1;
            }
            if (!coChu || !xs.HasValue || co > 2) return 0;
            foreach (Entity e in ds)
            {
                Polyline pl = e as Polyline;
                Hatch h = e as Hatch;
                List<List<Point2d>> vong = pl != null && KinPl(pl) ? new List<List<Point2d>> { DinhPl(pl) } : h != null ? VongHatch(h) : null;
                if (vong != null && vong.Any(v => v.Count == 4 && OCot(v, k))) return 0; // ô cột có nhãn: vẫn là cột
            }
            return 2;
        }

        /// Đa giác 4 đỉnh vuông góc, hai cạnh 0,15–1 m (cột, D2). k: đơn vị -> m.
        static bool OCot(List<Point2d> v, double k)
        {
            double a = v[0].GetDistanceTo(v[1]) * k, b = v[1].GetDistanceTo(v[2]) * k;
            return a >= 0.15 && a <= 1 && b >= 0.15 && b <= 1 && Math.Abs((v[1] - v[0]).DotProduct(v[2] - v[1])) <= 0.02 * a * b / (k * k);
        }

        /// Vòng hatch là dải tường (bề dày quy đổi t = 2A/P trong 0,08–0,3 m, dài ≥ 3t; D1). Ô cột không tính: hàng cột hatch ngoài nhà không phải tường. k: đơn vị -> m.
        static bool VongDaiTuong(List<Point2d> v, double k)
        {
            if (v.Count < 3) return false;
            double a = Math.Abs(DienTichDaGiac(v)) * k * k, p = 0;
            for (int i = 0; i < v.Count; i++) p += v[i].GetDistanceTo(v[(i + 1) % v.Count]) * k;
            if (p < 1e-9) return false;
            double t = 2 * a / p;
            return t >= 0.08 && t <= 0.3 && p / 2 >= 3 * t;
        }

        /// Số dải hatch tường MỚI: có cạnh ≥ 0,3 m không nằm trên nét đã dựng (≤ 5 mm). Dải chỉ tô tường layer tường (layer hatch riêng) không tính;
        /// dải không có nét tường bao (vách layer 0 chỉ có hatch) mới cho thấy tên layer không đủ tin (D1b). m: m / đơn vị.
        static int DaiMoi(List<List<Point2d>> dai, List<Point2d[]> doan, double m)
        {
            if (dai.Count == 0) return 0;
            if (doan.Count == 0) return dai.Count;
            LuoiDoan l = new LuoiDoan(doan, 1 / m);
            double e = 0.005 / m;
            Func<Point2d, bool> tren = q => l.Tim(q.X - e, q.Y - e, q.X + e, q.Y + e).Any(j => CachDoan(doan[j], q) <= e);
            return dai.Count(v => Enumerable.Range(0, v.Count).Any(i =>
            {
                Point2d a = v[i], b = v[(i + 1) % v.Count];
                return a.GetDistanceTo(b) * m >= 0.3 && !tren(new Point2d((a.X + b.X) / 2, (a.Y + b.Y) / 2));
            }));
        }

        /// Vòng textbox / đảo chữ của hatch (cờ HatchLoopTypes): khung quanh chữ, không phải tường (E11).
        static bool VongChu(HatchLoop lp)
        {
            return (lp.LoopType & (HatchLoopTypes.Textbox | HatchLoopTypes.TextIsland)) != 0;
        }

        /// Đoạn song song với ds[i] (lệch ≤ 1°), chồng theo phương ds[i] ≥ phu, cách vuông góc ≤ xa (đơn vị bản vẽ). Trả (chỉ số, khoảng cách có dấu).
        static List<KeyValuePair<int, double>> SongSong(List<Point2d[]> ds, LuoiDoan l, int i, double xa, double phu)
        {
            List<KeyValuePair<int, double>> kq = new List<KeyValuePair<int, double>>();
            Point2d a = ds[i][0], b = ds[i][1];
            double L = a.GetDistanceTo(b);
            if (L < 1e-9) return kq;
            Vector2d u = (b - a) / L, pt = new Vector2d(-u.Y, u.X);
            foreach (int j in l.Tim(Math.Min(a.X, b.X) - xa, Math.Min(a.Y, b.Y) - xa, Math.Max(a.X, b.X) + xa, Math.Max(a.Y, b.Y) + xa))
            {
                if (j == i) continue;
                Vector2d v = ds[j][1] - ds[j][0];
                double lv = v.Length;
                if (lv < 1e-9 || Math.Abs(u.X * v.Y - u.Y * v.X) / lv > 0.0175) continue;
                double d0 = (ds[j][0] - a).DotProduct(pt), d1 = (ds[j][1] - a).DotProduct(pt), d = (d0 + d1) / 2;
                if (Math.Abs(d) > xa) continue;
                double t0 = (ds[j][0] - a).DotProduct(u), t1 = (ds[j][1] - a).DotProduct(u);
                if (Math.Min(L, Math.Max(t0, t1)) - Math.Max(0, Math.Min(t0, t1)) < phu) continue;
                kq.Add(new KeyValuePair<int, double>(j, d));
            }
            return kq;
        }

        /// Kính / cửa sổ (D4): nét layer bỏ (cửa, cửa sổ) có ≥ 3 vị trí song song (gồm chính nó) cách nhau ≤ 80 mm, bề dày nhóm 40–300 mm, chồng ≥ 0,3 m;
        /// nhóm nối nhau (song song hoặc nối đầu) có HAI đầu chạm (≤ 150 mm) nét đã dựng (tường, cột) => ranh phòng (luật 05/12 số 2). m: m / đơn vị.
        static List<Point2d[]> Kinh(List<Point2d[]> lopBo, List<Point2d[]> doan, double m, double tol)
        {
            List<Point2d[]> ds = lopBo.Where(s => s[0].GetDistanceTo(s[1]) * m >= 0.3).ToList();
            List<Point2d[]> kq = new List<Point2d[]>();
            if (ds.Count < 3 || doan.Count == 0) return kq;
            LuoiDoan l = new LuoiDoan(ds, 1 / m);
            int[] cha = Enumerable.Range(0, ds.Count).ToArray();
            Func<int, int> goc = null;
            goc = x => cha[x] == x ? x : (cha[x] = goc(cha[x]));
            bool[] la = new bool[ds.Count];
            for (int i = 0; i < ds.Count; i++)
            {
                List<KeyValuePair<int, double>> ss = SongSong(ds, l, i, 0.3 / m, 0.3 / m);
                List<double> vt = ss.Select(p => p.Value).Concat(new[] { 0.0 }).OrderBy(d => d).ToList();
                List<double> khac = new List<double>();
                foreach (double d in vt) if (khac.Count == 0 || d - khac[khac.Count - 1] > tol) khac.Add(d);
                // chuỗi vị trí liền nhau (cách ≤ 80 mm) chứa vị trí 0 của chính đoạn này
                int k0 = khac.FindIndex(d => Math.Abs(d) <= tol), lo = k0, hi = k0;
                while (lo > 0 && (khac[lo] - khac[lo - 1]) * m <= 0.08) lo--;
                while (hi < khac.Count - 1 && (khac[hi + 1] - khac[hi]) * m <= 0.08) hi++;
                double rong = (khac[hi] - khac[lo]) * m;
                if (hi - lo + 1 < 3 || rong < 0.04 || rong > 0.3) continue;
                la[i] = true;
                foreach (KeyValuePair<int, double> p in ss)
                    if (p.Value >= khac[lo] - tol && p.Value <= khac[hi] + tol) cha[goc(p.Key)] = goc(i);
            }
            // nối đầu: đoạn kính thẳng hàng nối tiếp (khung chia ô) cùng nhóm
            for (int i = 0; i < ds.Count; i++)
                if (la[i])
                    foreach (int j in l.Tim(Math.Min(ds[i][0].X, ds[i][1].X) - 0.15 / m, Math.Min(ds[i][0].Y, ds[i][1].Y) - 0.15 / m, Math.Max(ds[i][0].X, ds[i][1].X) + 0.15 / m, Math.Max(ds[i][0].Y, ds[i][1].Y) + 0.15 / m))
                        if (la[j] && j != i && new[] { ds[i][0], ds[i][1] }.Any(p => p.GetDistanceTo(ds[j][0]) * m <= 0.15 || p.GetDistanceTo(ds[j][1]) * m <= 0.15))
                            cha[goc(j)] = goc(i);
            if (!la.Any(b => b)) return kq;
            LuoiDoan lt = new LuoiDoan(doan, 1 / m);
            Func<Point2d, bool> cham = p => lt.Tim(p.X - 0.15 / m, p.Y - 0.15 / m, p.X + 0.15 / m, p.Y + 0.15 / m).Any(j => CachDoan(doan[j], p) * m <= 0.15);
            foreach (IGrouping<int, int> g in Enumerable.Range(0, ds.Count).Where(i => la[i]).GroupBy(i => goc(i)))
            {
                List<int> nh = g.ToList();
                Vector2d u = (ds[nh[0]][1] - ds[nh[0]][0]).GetNormal();
                List<Point2d> dau = nh.SelectMany(i => ds[i]).ToList();
                Point2d d0 = dau.OrderBy(p => p.GetAsVector().DotProduct(u)).First(), d1 = dau.OrderBy(p => p.GetAsVector().DotProduct(u)).Last();
                if (cham(d0) && cham(d1)) kq.AddRange(nh.Select(i => ds[i]));
            }
            return kq;
        }

        /// Lan can (D9): cặp nét song song cách 30–120 mm, chồng ≥ 1 m và ≥ 70 % nét dài hơn, không nét song song thứ ba trong 150 mm, giữa cặp không có hatch
        /// (tường lửng có hatch là tường), một đầu chạm vòng hatch tường / cột hoặc nối tiếp cặp lan can đã nhận (cabin thang máy, giếng thang không tính). Trả các đoạn lan can (bước S3 dùng nhận ban công). m: m / đơn vị.
        static List<Point2d[]> LanCanHinh(List<Point2d[]> doan, List<List<Point2d>> hatch, double m)
        {
            List<Point2d[]> kq = new List<Point2d[]>();
            LuoiDoan l = new LuoiDoan(doan, 1 / m);
            List<double[]> hop = hatch.Select(v => new[] { v.Min(p => p.X), v.Min(p => p.Y), v.Max(p => p.X), v.Max(p => p.Y) }).ToList();
            HashSet<Point2d[]> da = new HashSet<Point2d[]>();
            List<Point2d[][]> cap = new List<Point2d[][]>();
            for (int i = 0; i < doan.Count; i++)
            {
                if (da.Contains(doan[i]) || doan[i][0].GetDistanceTo(doan[i][1]) * m < 1) continue;
                List<KeyValuePair<int, double>> ss = SongSong(doan, l, i, 0.15 / m, 1 / m).Where(p => Math.Abs(p.Value) * m > 0.005).ToList();
                if (ss.Select(p => Math.Round(p.Value * m, 3)).Distinct().Count() != 1) continue;
                double d = Math.Abs(ss[0].Value) * m;
                if (d < 0.03 || d > 0.12) continue;
                int j = ss[0].Key;
                if (SongSong(doan, l, j, 0.15 / m, 1 / m).Where(p => Math.Abs(p.Value) * m > 0.005).Select(p => Math.Round(p.Value * m, 3)).Distinct().Count() != 1) continue;
                Point2d giua = new Point2d((doan[i][0].X + doan[i][1].X + doan[j][0].X + doan[j][1].X) / 4, (doan[i][0].Y + doan[i][1].Y + doan[j][0].Y + doan[j][1].Y) / 4);
                bool coHatch = false;
                for (int h = 0; h < hatch.Count && !coHatch; h++)
                    coHatch = giua.X >= hop[h][0] && giua.X <= hop[h][2] && giua.Y >= hop[h][1] && giua.Y <= hop[h][3] && TrongDaGiac(hatch[h], giua);
                if (coHatch) continue;
                // hai nét gần cùng dài (chồng ≥ 70 % nét dài hơn): mặt tường dài + mép hộp thang máy ngắn không phải lan can
                double li = doan[i][0].GetDistanceTo(doan[i][1]), lj = doan[j][0].GetDistanceTo(doan[j][1]);
                Vector2d u = (doan[i][1] - doan[i][0]) / li;
                double t0 = (doan[j][0] - doan[i][0]).DotProduct(u), t1 = (doan[j][1] - doan[i][0]).DotProduct(u);
                if (Math.Min(li, Math.Max(t0, t1)) - Math.Max(0, Math.Min(t0, t1)) < 0.7 * Math.Max(li, lj)) continue;
                da.Add(doan[i]); da.Add(doan[j]);
                cap.Add(new[] { doan[i], doan[j] });
            }
            // đầu nối mặt nhà / cột (vòng hatch dải tường, cột ≤ 50 mm), hoặc nối tiếp cặp lan can đã nhận (lan can chữ U)
            double gan = 0.05 / m;
            Func<Point2d, bool> chamHatch = q => Enumerable.Range(0, hatch.Count).Any(h => q.X >= hop[h][0] - gan && q.X <= hop[h][2] + gan && q.Y >= hop[h][1] - gan && q.Y <= hop[h][3] + gan
                && Enumerable.Range(0, hatch[h].Count).Any(k => CachDoan(new[] { hatch[h][k], hatch[h][(k + 1) % hatch[h].Count] }, q) <= gan));
            List<Point2d> dauNhan = new List<Point2d>();
            bool them = true;
            while (them)
            {
                them = false;
                foreach (Point2d[][] c in cap.ToList())
                {
                    Point2d[] dau = { c[0][0], c[0][1], c[1][0], c[1][1] };
                    if (!dau.Any(q => chamHatch(q) || dauNhan.Any(p => p.GetDistanceTo(q) <= gan))) continue;
                    cap.Remove(c);
                    kq.Add(c[0]); kq.Add(c[1]);
                    dauNhan.AddRange(dau);
                    them = true;
                }
            }
            return kq;
        }

        /// Bỏ đoạn nằm trọn trong hộp WIPEOUT (thẻ ký hiệu che nét bên dưới, không thấy khi in). Trả số đoạn bỏ.
        static int BoDuoiChe(List<Point2d[]> doan, List<Extents3d> che)
        {
            if (che.Count == 0 || doan.Count == 0) return 0;
            Func<Point2d, Extents3d, bool> trong = (p, x) => p.X >= x.MinPoint.X && p.X <= x.MaxPoint.X && p.Y >= x.MinPoint.Y && p.Y <= x.MaxPoint.Y;
            // ô lưới ≥ cỡ WIPEOUT lớn nhất và ≥ 1/200 bề rộng tập nét (WIPEOUT nhỏ không làm lưới quá mịn)
            double rong = Math.Max(doan.Max(s => Math.Max(s[0].X, s[1].X)) - doan.Min(s => Math.Min(s[0].X, s[1].X)), doan.Max(s => Math.Max(s[0].Y, s[1].Y)) - doan.Min(s => Math.Min(s[0].Y, s[1].Y)));
            double canh = Math.Max(Math.Max(che.Max(x => Math.Max(x.MaxPoint.X - x.MinPoint.X, x.MaxPoint.Y - x.MinPoint.Y)), rong / 200), 1e-6);
            LuoiDoan l = new LuoiDoan(doan, canh);
            HashSet<Point2d[]> bo = new HashSet<Point2d[]>();
            foreach (Extents3d x in che)
                foreach (int i in l.Tim(x.MinPoint.X, x.MinPoint.Y, x.MaxPoint.X, x.MaxPoint.Y))
                    if (trong(doan[i][0], x) && trong(doan[i][1], x)) bo.Add(doan[i]);
            return bo.Count == 0 ? 0 : doan.RemoveAll(s => bo.Contains(s));
        }
    }
}
