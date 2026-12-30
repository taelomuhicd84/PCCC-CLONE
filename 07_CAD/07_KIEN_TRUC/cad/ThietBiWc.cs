// Nhận thiết bị vệ sinh (lavabo, tiểu nam, bồn cầu) theo HÌNH (người dùng 30/11, ảnh mẫu 3 thiết bị: "phán đoán NGAY và LUÔN là WC").
// Không dựa vào tên block / layer: gom mọi nét nhỏ (≤ 0,9 m) khi đọc mặt bằng (ThuNet, kể cả nét trong block), nối nét chung đầu mút thành chuỗi,
// rồi nhận "lòng chậu" (chuỗi cong 0,28–0,85 m) có lòng con / lỗ thoát tròn nhỏ / két nước đầu bệ; khung tiểu chữ nhật có lỗ thoát và nét chữ V.
// Ngưỡng hình học ghi ở 07_CAD/01_TRI_THUC_VE/nhan_dang/phong_vung.md mục (6) "NGƯỜI DÙNG 30/11". Rai.cs dùng kết quả (bo_wc_hinh).
using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;

namespace TKPCCC
{
    public partial class Lenh
    {
        /// Một nét nhỏ (line, cung, tròn, elip, polyline, spline ≤ 0,9 m) đọc được khi dựng phòng: hộp bao, hai đầu mút, độ dài phần cong.
        class NetNho
        {
            public Point2d A, B;            // hai đầu mút (nét kín: không dùng)
            public double X0, Y0, X1, Y1;   // hộp bao, đơn vị bản vẽ
            public double Dai, DaiCong, DaiCongTo; // dài cả nét; dài phần cong; dài phần cong bán kính ≥ 0,07 m (góc bo lớn của chậu, không phải góc bo nhỏ của chậu bếp)
            public bool Kin, Xien;          // nét kín; đoạn thẳng xiên (chữ V của tiểu nam)
            public bool LoNho;              // vòng / cung tròn nhỏ (lỗ thoát, dấu vòi): tròn Ø 0,015–0,12 m, cung bán kính 0,008–0,06 m quét ≥ 150°
            public Point2d Tam;             // tâm vòng / cung nhỏ
            public Point2d? TamCung;        // tâm cung tròn hở (ARC, polyline một khúc cung)
            public List<Point2d[]> Cheo;    // đoạn thẳng ≥ 0,2 m lệch trục X / Y 3–15° (cạnh bệ bồn cầu thuôn); null: không có
        }

        // Layer không bao giờ chứa thiết bị vệ sinh: cửa, cột, trục, kích thước (xét phần tên sau "$n$" / "|" của xref).
        static readonly string[] LOP_KHONG_TB = { "CUA", "DOOR", "WINDOW", "COT", "COLUMN", "TRUC", "AXIS", "GRID", "DIM" };

        /// Gom nét nhỏ cho ThietBiWc (gọi trong ThuNet, cả nét trong block; cả layer tường: thiết bị layer 0 trong block mặt bằng đặt trên layer tường kế thừa layer đó).
        /// Bỏ layer của plugin, layer cửa / cột / trục / kích thước, nét trong block cửa, cung cánh cửa.
        static void GomNetNho(NenVung n, Entity e, ObjectId lop, int loai)
        {
            if (n.NetNho == null || loai < 0 || n.TrongCua) return;
            Curve cv = e as Curve;
            if (cv == null || e is Xline || e is Ray) return;
            try
            {
                bool bo;
                if (!n.LopKhongTb.TryGetValue(lop, out bo))
                {
                    LayerTableRecord l = n.Tr.GetObject(lop, OpenMode.ForRead) as LayerTableRecord;
                    string ten = l == null ? "" : l.Name;
                    int cat = Math.Max(ten.LastIndexOf('|'), ten.LastIndexOf('$'));
                    string t = BoKienTruc(ChuanTen(cat >= 0 ? ten.Substring(cat + 1) : ten));
                    bo = LOP_KHONG_TB.Any(z => t.Contains(z));
                    n.LopKhongTb[lop] = bo;
                }
                if (bo) return;
                double k = 0.002 / n.Tol; // mét trên một đơn vị bản vẽ
                Extents3d x = e.GeometricExtents;
                double w = (x.MaxPoint.X - x.MinPoint.X) * k, h = (x.MaxPoint.Y - x.MinPoint.Y) * k;
                if (Math.Max(w, h) > 0.9 || Math.Max(w, h) < 0.01) return;
                if (CungCua(n, e) != null) return; // cánh cửa
                NetNho q = new NetNho { X0 = x.MinPoint.X, Y0 = x.MinPoint.Y, X1 = x.MaxPoint.X, Y1 = x.MaxPoint.Y };
                q.A = new Point2d(cv.StartPoint.X, cv.StartPoint.Y);
                q.B = new Point2d(cv.EndPoint.X, cv.EndPoint.Y);
                q.Kin = cv.Closed || e is Circle || q.A.GetDistanceTo(q.B) <= n.Tol;
                q.Dai = cv.GetDistanceAtParameter(cv.EndParam) - cv.GetDistanceAtParameter(cv.StartParam);
                double r07 = 0.07 / k;
                Arc a = e as Arc;
                Polyline pl = e as Polyline;
                Action<Point2d, Point2d> themCheo = (p, r) =>
                {
                    double dx = Math.Abs(p.X - r.X), dy = Math.Abs(p.Y - r.Y), lech = Math.Min(dx, dy) / Math.Max(dx, dy);
                    if (p.GetDistanceTo(r) * k < 0.2 || lech < 0.052 || lech > 0.268) return; // tan 3°, tan 15°
                    if (q.Cheo == null) q.Cheo = new List<Point2d[]>();
                    q.Cheo.Add(new[] { p, r });
                };
                if (e is Line)
                {
                    themCheo(q.A, q.B);
                    Vector2d v = q.B - q.A;
                    q.Xien = Math.Abs(v.X) > 0.2 * v.Length && Math.Abs(v.Y) > 0.2 * v.Length;
                }
                else if (a != null)
                {
                    q.DaiCong = q.Dai; if (a.Radius >= r07) q.DaiCongTo = q.Dai;
                    q.TamCung = new Point2d(a.Center.X, a.Center.Y);
                    if (a.Radius * k >= 0.008 && a.Radius * k <= 0.06 && a.TotalAngle >= 150 * Math.PI / 180) { q.LoNho = true; q.Tam = new Point2d(a.Center.X, a.Center.Y); }
                }
                else if (e is Circle)
                {
                    Circle ci = (Circle)e;
                    q.DaiCong = q.Dai; if (ci.Radius >= r07) q.DaiCongTo = q.Dai;
                    if (ci.Radius * k >= 0.0075 && ci.Radius * k <= 0.06) { q.LoNho = true; q.Tam = new Point2d(ci.Center.X, ci.Center.Y); }
                }
                else if (e is Ellipse) { q.DaiCong = q.Dai; if (((Ellipse)e).MinorRadius >= r07) q.DaiCongTo = q.Dai; }
                else if (e is Spline) { q.DaiCong = q.Dai; if (Math.Max(w, h) >= 0.1) q.DaiCongTo = q.Dai; }
                else if (pl != null)
                {
                    int so = pl.Closed ? pl.NumberOfVertices : pl.NumberOfVertices - 1;
                    for (int i = 0; i < so; i++)
                    {
                        if (pl.GetSegmentType(i) == SegmentType.Line)
                        {
                            Point3d p0 = pl.GetPoint3dAt(i), p1 = pl.GetPoint3dAt((i + 1) % pl.NumberOfVertices);
                            themCheo(new Point2d(p0.X, p0.Y), new Point2d(p1.X, p1.Y));
                        }
                        if (pl.GetSegmentType(i) != SegmentType.Arc) continue;
                        CircularArc2d c = pl.GetArcSegment2dAt(i);
                        double L = c.Radius * Math.Abs(c.EndAngle - c.StartAngle);
                        q.DaiCong += L;
                        if (c.Radius >= r07) q.DaiCongTo += L;
                        if (so == 1) q.TamCung = c.Center;
                    }
                    if (q.Kin && q.DaiCong >= 0.6 * q.Dai && Math.Max(w, h) <= 0.12 && Math.Max(w, h) >= 0.015) { q.LoNho = true; q.Tam = new Point2d((q.X0 + q.X1) / 2, (q.Y0 + q.Y1) / 2); }
                    if (pl.NumberOfVertices == 2 && q.DaiCong == 0)
                    {
                        Vector2d v = q.B - q.A;
                        q.Xien = Math.Abs(v.X) > 0.2 * v.Length && Math.Abs(v.Y) > 0.2 * v.Length;
                    }
                }
                n.NetNho.Add(q);
            }
            catch (System.Exception) { } // nét hỏng hình học: bỏ
        }

        /// Chuỗi nét nối nhau ở đầu mút (một hình vẽ: chậu, bệ, két, khung).
        class ChuoiNet
        {
            public double X0 = double.MaxValue, Y0 = double.MaxValue, X1 = double.MinValue, Y1 = double.MinValue;
            public double Dai, DaiCong, DaiCongTo, W, H; // W, H: cạnh hộp bao theo mét
            public int SoXien, SoNet;
            public bool Kin;
            public Point2d? TamCung;  // mọi nét là cung tròn CÙNG TÂM; khác thì null
            public List<Point2d[]> Cheo = new List<Point2d[]>();
            public double Dl { get { return Math.Max(W, H); } }
            public double Dn { get { return Math.Min(W, H); } }
            public Point2d Tam { get { return new Point2d((X0 + X1) / 2, (Y0 + Y1) / 2); } }
        }

        /// Vòng thuôn: hai đoạn chéo của một chuỗi xiên đối xứng nhau (lệch ≤ 4°), chồng nhau ≥ 70 % chiều dài, đầu rộng 0,3–0,55 m, đầu hẹp ≥ 0,15 m.
        /// Trả { 1 trục dọc Y / 0 trục X, 1 đầu rộng ở phía toạ độ lớn / 0 phía nhỏ, toạ độ đầu rộng trên trục, bề rộng đầu rộng (mét) } của cặp rộng nhất; không có: null.
        static double[] VongThuon(ChuoiNet c, double k)
        {
            double[] kq = null;
            for (int i = 0; i < c.Cheo.Count; i++)
                for (int j = i + 1; j < c.Cheo.Count; j++)
                {
                    bool doc = Math.Abs(c.Cheo[i][0].Y - c.Cheo[i][1].Y) > Math.Abs(c.Cheo[i][0].X - c.Cheo[i][1].X);
                    if (doc != Math.Abs(c.Cheo[j][0].Y - c.Cheo[j][1].Y) > Math.Abs(c.Cheo[j][0].X - c.Cheo[j][1].X)) continue;
                    // mỗi đoạn: (dọc trục, ngang trục), đầu có toạ độ dọc trục nhỏ đứng trước
                    Point2d[] s = c.Cheo[i].Select(p => doc ? new Point2d(p.Y, p.X) : p).OrderBy(p => p.X).ToArray(), t = c.Cheo[j].Select(p => doc ? new Point2d(p.Y, p.X) : p).OrderBy(p => p.X).ToArray();
                    double a0 = Math.Max(s[0].X, t[0].X), a1 = Math.Min(s[1].X, t[1].X);
                    if (a1 - a0 < 0.7 * Math.Max(s[1].X - s[0].X, t[1].X - t[0].X)) continue;
                    double ds = (s[1].Y - s[0].Y) / (s[1].X - s[0].X), dt = (t[1].Y - t[0].Y) / (t[1].X - t[0].X);
                    if (ds * dt >= 0 || Math.Abs(ds + dt) > 0.07) continue;
                    double r0 = (s[0].Y + ds * (a0 - s[0].X) - t[0].Y - dt * (a0 - t[0].X)) * k, r1 = (s[0].Y + ds * (a1 - s[0].X) - t[0].Y - dt * (a1 - t[0].X)) * k;
                    double rong = Math.Max(Math.Abs(r0), Math.Abs(r1));
                    if (r0 * r1 <= 0 || rong < 0.3 || rong > 0.55 || Math.Min(Math.Abs(r0), Math.Abs(r1)) < 0.15 || (kq != null && rong <= kq[3])) continue;
                    bool lon = Math.Abs(r1) > Math.Abs(r0);
                    kq = new[] { doc ? 1 : 0, lon ? 1 : 0, lon ? a1 : a0, rong };
                }
            return kq;
        }

        /// Thiết bị vệ sinh nhận theo hình (người dùng 30/11). Trả (tâm, loại: "lavabo" | "bon_cau" | "tieu_nam").
        /// k: mét trên một đơn vị bản vẽ. Ngưỡng (mét):
        /// - Chuỗi = các nét nối nhau ở đầu mút (≤ 3 mm). "Cong" khi phần cong ≥ 35 % chiều dài, hoặc phần cong bán kính ≥ 0,07 m ≥ 12 %
        ///   (chậu bo góc lớn; chậu bếp chữ nhật bo góc nhỏ không cong). "Lỗ thoát" = chuỗi kín cong ≤ 0,12 m.
        /// - LÒNG CHẬU: chuỗi cong, cạnh ngắn ≥ 0,2, cạnh dài 0,28–0,85. Là thiết bị khi có MỘT trong: (a) lòng con cong (≥ 0,12 m) nằm trong hộp lòng chậu;
        ///   (b) lỗ thoát tròn nhỏ trong hộp lòng chậu; (c) két nước: hình cạnh dài 0,3–0,65, cạnh ngắn 0,08–0,32, đặt ngang ở một đầu trục dài của lòng chậu thuôn
        ///   (dài / rộng ≥ 1,15), cách ≤ 0,12. Lòng chậu tròn đều (dài / rộng ≤ 1,08) phải có lỗ thoát (chậu cây vẽ hai vòng tròn lồng nhau không tính).
        ///   Lòng con chỉ là cung tròn hở trong một cung tròn hở khác (hai cung đồng dạng = lưng ghế cong cạnh bàn, Hoàng Gia T3 block bàn + ghế r 200 / 180, 22/12)
        ///   không phải chậu: phải có lỗ thoát hoặc két.
        ///   Loại (chỉ để báo): có két, hoặc thuôn ≥ 1,35 và dài ≥ 0,55 = bồn cầu; còn lại lavabo (tiểu treo có phễu cong cũng ra lavabo).
        /// - TIỂU NAM: khung (chuỗi gần thẳng, phần cong ≤ 30 %) hai cạnh 0,28–0,6, dài / rộng ≤ 1,8, chứa lỗ thoát tròn nhỏ VÀ (≥ 2 nét xiên hoặc một chuỗi cong ≥ 0,15).
        /// - BỒN CẦU BỆ THUÔN góc bo nhỏ (27/12, chuỗi không "cong"): hai vòng thuôn (VongThuon) lồng nhau cùng chiều, két liền ở ĐẦU RỘNG: chính chuỗi bệ kéo dài thêm 0,12–0,32,
        ///   ngang lệch đầu rộng ≤ 15 %. Vòng trong phải lùi vào ở đầu rộng (chỗ bản lề) từ 0,015 và gấp đôi đầu hẹp: đường may đệm ghế (ô tô, hội trường, bàn ăn; lưng tựa ở đầu nào cũng vậy) lùi đều bốn phía.
        ///   Bo góc ở đầu rộng của bệ làm số lùi đo được nhỏ đi: chỉ có thể bỏ lỡ, không nhận thêm. Kể cả két phải dài từ 1,35 lần bề rộng đầu rộng (bồn thật 1,47; ghế đúc liền lưng ngắn hơn). Loa chỉ một vòng.
        ///   shortcut: két vẽ thành hình rời, vòng trong lùi chưa gấp đôi (bồn KSNB) thì chưa nhận: màn hình kèm bàn phím, ghế ô tô tựa rời cũng ra đúng hình đó. Thêm khi gặp bản vẽ thật có bồn vẽ như vậy.
        /// - Thiết bị cách nhau ≤ 0,25 m gộp một.
        static List<KeyValuePair<Point2d, string>> ThietBiWc(List<NetNho> ds, double k, double tol)
        {
            List<KeyValuePair<Point2d, string>> kq = new List<KeyValuePair<Point2d, string>>();
            if (ds == null || ds.Count == 0) return kq;
            // 1. Nối nét chung đầu mút (lưới ô 3 mm, xét 9 ô quanh).
            int[] cha = Enumerable.Range(0, ds.Count).ToArray();
            Func<int, int> goc = null;
            goc = i => { while (cha[i] != i) { cha[i] = cha[cha[i]]; i = cha[i]; } return i; };
            double o = Math.Max(0.003 / k, tol);
            Dictionary<long, List<int>> luoi = new Dictionary<long, List<int>>();
            Func<Point2d, long> khoa = p => ((long)Math.Floor(p.X / o) << 32) ^ (long)(uint)(int)Math.Floor(p.Y / o);
            for (int i = 0; i < ds.Count; i++)
            {
                if (ds[i].Kin) continue;
                foreach (Point2d p in new[] { ds[i].A, ds[i].B })
                {
                    long cx = (long)Math.Floor(p.X / o), cy = (long)Math.Floor(p.Y / o);
                    for (long dx = -1; dx <= 1; dx++)
                        for (long dy = -1; dy <= 1; dy++)
                        {
                            List<int> l;
                            if (!luoi.TryGetValue(((cx + dx) << 32) ^ (long)(uint)(int)(cy + dy), out l)) continue;
                            foreach (int j in l)
                                if (ds[j].A.GetDistanceTo(p) <= o || ds[j].B.GetDistanceTo(p) <= o) { int a = goc(i), b = goc(j); if (a != b) cha[a] = b; }
                        }
                }
                foreach (Point2d p in new[] { ds[i].A, ds[i].B })
                {
                    long kk = khoa(p);
                    List<int> l;
                    if (!luoi.TryGetValue(kk, out l)) luoi[kk] = l = new List<int>();
                    l.Add(i);
                }
            }
            Dictionary<int, ChuoiNet> nhom = new Dictionary<int, ChuoiNet>();
            Dictionary<int, Dictionary<long, int>> dauMut = new Dictionary<int, Dictionary<long, int>>();
            for (int i = 0; i < ds.Count; i++)
            {
                int g = goc(i);
                ChuoiNet c;
                NetNho q = ds[i];
                if (!nhom.TryGetValue(g, out c)) nhom[g] = c = new ChuoiNet { TamCung = q.TamCung };
                if (c.TamCung != null && (q.TamCung == null || c.TamCung.Value.GetDistanceTo(q.TamCung.Value) > o)) c.TamCung = null;
                c.X0 = Math.Min(c.X0, q.X0); c.Y0 = Math.Min(c.Y0, q.Y0); c.X1 = Math.Max(c.X1, q.X1); c.Y1 = Math.Max(c.Y1, q.Y1);
                c.Dai += q.Dai; c.DaiCong += q.DaiCong; c.DaiCongTo += q.DaiCongTo; c.SoNet++;
                if (q.Xien) c.SoXien++;
                if (q.Cheo != null) c.Cheo.AddRange(q.Cheo);
                if (q.Kin) continue;
                Dictionary<long, int> dm;
                if (!dauMut.TryGetValue(g, out dm)) dauMut[g] = dm = new Dictionary<long, int>();
                foreach (Point2d p in new[] { q.A, q.B }) { long kk = khoa(p); int s; dm.TryGetValue(kk, out s); dm[kk] = s + 1; }
            }
            List<ChuoiNet> ch = new List<ChuoiNet>();
            List<Point2d> loTam = ds.Where(q => q.LoNho).Select(q => q.Tam).ToList(); // lỗ thoát / dấu vòi vẽ rời (cung nhỏ dính ống vòi vẫn nhận)
            foreach (KeyValuePair<int, ChuoiNet> p in nhom)
            {
                ChuoiNet c = p.Value;
                c.W = (c.X1 - c.X0) * k; c.H = (c.Y1 - c.Y0) * k;
                if (c.Dl > 1.0) continue; // nối vào nét khác (bàn, quầy): không phải một thiết bị
                Dictionary<long, int> dm;
                c.Kin = !dauMut.TryGetValue(p.Key, out dm) || dm.Values.All(s => s >= 2);
                ch.Add(c);
            }
            Func<ChuoiNet, bool> cong = c => c.Dai > 0 && (c.DaiCong >= 0.35 * c.Dai || c.DaiCongTo >= 0.12 * c.Dai);
            // lỗ thoát: vòng kín nhỏ cong, hoặc đa giác kín ≥ 4 cạnh gần vuông (lỗ thoát vẽ bát giác / hình thoi bằng line: lavabo khung 7 hoc_bao_chay)
            Func<ChuoiNet, bool> lo = c => c.Kin && c.Dai > 0 && c.Dl <= 0.12 && c.Dl >= 0.015 && (c.DaiCong >= 0.6 * c.Dai || (c.SoNet >= 4 && c.Dl <= 1.5 * c.Dn));
            loTam.AddRange(ch.Where(lo).Select(c => c.Tam));
            Func<double, double, double, double, bool> coLo = (x0, y0, x1, y1) => loTam.Any(p => p.X >= x0 && p.X <= x1 && p.Y >= y0 && p.Y <= y1);
            // lưới 1 m để tìm chuỗi gần
            double o1 = 1.0 / k;
            Dictionary<long, List<ChuoiNet>> luoi1 = new Dictionary<long, List<ChuoiNet>>();
            foreach (ChuoiNet c in ch)
                for (long cx = (long)Math.Floor(c.X0 / o1); cx <= (long)Math.Floor(c.X1 / o1); cx++)
                    for (long cy = (long)Math.Floor(c.Y0 / o1); cy <= (long)Math.Floor(c.Y1 / o1); cy++)
                    {
                        long kk = (cx << 32) ^ (long)(uint)(int)cy;
                        List<ChuoiNet> l;
                        if (!luoi1.TryGetValue(kk, out l)) luoi1[kk] = l = new List<ChuoiNet>();
                        l.Add(c);
                    }
            Func<double, double, double, double, List<ChuoiNet>> gan = (x0, y0, x1, y1) =>
            {
                HashSet<ChuoiNet> s = new HashSet<ChuoiNet>();
                for (long cx = (long)Math.Floor(x0 / o1); cx <= (long)Math.Floor(x1 / o1); cx++)
                    for (long cy = (long)Math.Floor(y0 / o1); cy <= (long)Math.Floor(y1 / o1); cy++)
                    {
                        List<ChuoiNet> l;
                        if (luoi1.TryGetValue((cx << 32) ^ (long)(uint)(int)cy, out l)) foreach (ChuoiNet c in l) s.Add(c);
                    }
                return s.Where(c => c.X1 >= x0 && c.X0 <= x1 && c.Y1 >= y0 && c.Y0 <= y1).ToList();
            };
            Action<Point2d, string> them = (p, loai) =>
            {
                for (int i = 0; i < kq.Count; i++)
                    if (kq[i].Key.GetDistanceTo(p) * k <= 0.25) { if (loai == "bon_cau" && kq[i].Value != "bon_cau") kq[i] = new KeyValuePair<Point2d, string>(kq[i].Key, loai); return; }
                kq.Add(new KeyValuePair<Point2d, string>(p, loai));
            };
            double m3 = 0.03 / k, m5 = 0.05 / k, m12 = 0.12 / k, m35 = 0.35 / k;
            // 2. Lòng chậu (lavabo, bồn cầu)
            foreach (ChuoiNet b in ch)
            {
                if (!cong(b) || lo(b) || b.Dn < 0.2 || b.Dl < 0.28 || b.Dl > 0.85) continue;
                List<ChuoiNet> quanh = gan(b.X0 - m35, b.Y0 - m35, b.X1 + m35, b.Y1 + m35);
                // 30/11 (TESTBCHAY T1, trụ tay vịn thang xoắn: chuỗi cong 0,6 x 0,52 chứa vòng tròn kín Ø 0,22): vòng tròn đều kín nhỏ hơn 1/2 lòng chậu
                // không phải lòng con (lòng lavabo / bồn cầu cùng dáng, ≥ 0,6 lòng ngoài; dấu vòi tròn nhỏ đã là lỗ thoát).
                bool conLong = quanh.Any(c => c != b && cong(c) && !lo(c) && !(b.TamCung != null && !b.Kin && c.TamCung != null && !c.Kin) && c.Dl >= 0.12 && c.Dl <= b.Dl - 0.02 && !(c.Kin && c.Dl <= 1.08 * c.Dn && c.Dl < 0.5 * b.Dl)
                    && c.X0 >= b.X0 - m3 && c.X1 <= b.X1 + m3 && c.Y0 >= b.Y0 - m3 && c.Y1 <= b.Y1 + m3);
                bool loThoat = coLo(b.X0 - m5, b.Y0 - m5, b.X1 + m5, b.Y1 + m5);
                // Đệm ghế: gần vuông, bo góc (không tròn), vòng trong lùi đều cả bốn phía (lệch ≤ 15 mm), không lỗ thoát. Lòng bồn cầu thuôn dài, lùi xa hơn hẳn ở đầu bản lề (29/12: ghế ô tô bo góc 90 làm cả gara mất vùng).
                if (!loThoat && b.Dl < 1.15 * b.Dn && b.DaiCong < 0.6 * b.Dai && quanh.Any(c =>
                {
                    double[] lui = { c.X0 - b.X0, b.X1 - c.X1, c.Y0 - b.Y0, b.Y1 - c.Y1 };
                    return c != b && lui.Min() * k >= 0.01 && lui.Max() * k <= 0.12 && (lui.Max() - lui.Min()) * k <= 0.015;
                })) continue;
                bool doc = b.H >= b.W; // trục dài của lòng chậu theo phương Y
                bool thuon = b.Dl >= 1.15 * b.Dn;
                bool ket = thuon && quanh.Any(c =>
                {
                    if (c == b) return false;
                    double ngang = doc ? c.W : c.H, sau = doc ? c.H : c.W; // két đặt ngang trục dài lòng chậu
                    if (ngang < 0.3 || ngang > 0.65 || sau < 0.08 || sau > 0.32) return false;
                    double a0 = doc ? b.Y0 : b.X0, a1 = doc ? b.Y1 : b.X1, c0 = doc ? c.Y0 : c.X0, c1 = doc ? c.Y1 : c.X1;
                    double t0 = doc ? b.X0 : b.Y0, t1 = doc ? b.X1 : b.Y1, u0 = doc ? c.X0 : c.Y0, u1 = doc ? c.X1 : c.Y1;
                    bool dau = (c0 >= a1 - (a1 - a0) * 0.25 && c0 <= a1 + m12) || (c1 <= a0 + (a1 - a0) * 0.25 && c1 >= a0 - m12);
                    return dau && (Math.Min(t1, u1) - Math.Max(t0, u0)) * k >= 0.5 * Math.Min(ngang, b.Dn);
                });
                bool tronDeu = b.Dl <= 1.08 * b.Dn && b.DaiCong >= 0.9 * b.Dai;
                if (tronDeu ? !loThoat : !(conLong || loThoat || ket)) continue;
                them(b.Tam, ket || (b.Dl >= 1.35 * b.Dn && b.Dl >= 0.55) ? "bon_cau" : "lavabo");
            }
            // 3. Tiểu nam: khung chữ nhật có lỗ thoát + chữ V / phễu cong
            foreach (ChuoiNet f in ch)
            {
                if (f.Dn < 0.28 || f.Dl > 0.6 || f.Dl > 1.8 * f.Dn || f.Dai <= 0 || f.DaiCong > 0.3 * f.Dai) continue;
                List<ChuoiNet> trong = gan(f.X0, f.Y0, f.X1, f.Y1).Where(c => c != f && c.X0 >= f.X0 - m3 && c.X1 <= f.X1 + m3 && c.Y0 >= f.Y0 - m3 && c.Y1 <= f.Y1 + m3).ToList();
                if (!coLo(f.X0, f.Y0, f.X1, f.Y1)) continue;
                if (trong.Sum(c => c.SoXien) + f.SoXien >= 2 || trong.Any(c => !lo(c) && cong(c) && c.Dl >= 0.15)) them(f.Tam, "tieu_nam");
            }
            // 4. Bồn cầu bệ thuôn góc bo nhỏ
            Dictionary<ChuoiNet, double[]> thuonCua = ch.Where(c => c.Cheo.Count >= 2 && !cong(c)).ToDictionary(c => c, c => VongThuon(c, k));
            foreach (ChuoiNet b in thuonCua.Keys)
            {
                double[] v = thuonCua[b];
                if (v == null) continue;
                bool doc = v[0] == 1, lon = v[1] == 1;
                Func<ChuoiNet, bool, double> mepDoc = (c, tren) => tren ? (doc ? c.Y1 : c.X1) : (doc ? c.Y0 : c.X0);
                Func<ChuoiNet, bool> chuaBanLe = c =>
                {
                    double lui = (lon ? 1 : -1) * (v[2] - mepDoc(c, lon));
                    return lui * k >= 0.015 && lui >= 2 * Math.Abs(mepDoc(c, !lon) - mepDoc(b, !lon));
                };
                double[] w;
                if (!gan(b.X0, b.Y0, b.X1, b.Y1).Any(c => c != b && thuonCua.TryGetValue(c, out w) && w != null && w[0] == v[0] && w[1] == v[1] && c.X0 >= b.X0 && c.X1 <= b.X1 && c.Y0 >= b.Y0 && c.Y1 <= b.Y1 && chuaBanLe(c))) continue;
                double mep = mepDoc(b, lon), ket = Math.Abs(mep - v[2]) * k; // két = phần chuỗi bệ kéo dài quá đầu rộng
                if (ket >= 0.12 && ket <= 0.32 && Math.Abs((doc ? b.W : b.H) - v[3]) <= 0.15 * v[3] && Math.Abs(mep - mepDoc(b, !lon)) * k >= 1.35 * v[3]) them(b.Tam, "bon_cau");
            }
            return kq;
        }
    }
}
