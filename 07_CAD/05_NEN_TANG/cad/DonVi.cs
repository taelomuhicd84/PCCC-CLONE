// Đoán đơn vị bản vẽ theo HÌNH (30/11, nhà phố INSUNITS inch vẽ mm): cửa có cánh. Luật: 07_CAD/01_TRI_THUC_VE/nhan_dang/don_vi.md.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;

namespace TKPCCC
{
    public partial class Lenh
    {
        static readonly UnitsValue[] DV = { UnitsValue.Meters, UnitsValue.Decimeters, UnitsValue.Centimeters, UnitsValue.Millimeters, UnitsValue.Inches, UnitsValue.Feet };
        static readonly double[] DV_M = { 1, 0.1, 0.01, 0.001, 0.0254, 0.3048 };
        static readonly string[] DV_TEN = { "m", "dm", "cm", "mm", "in", "ft" };
        const double CUA_MIN_M = 0.55, CUA_MAX_M = 1.3;   // bán kính cung cửa (rộng cánh) hợp lý
        const int CUA_DU = 3;                              // dưới 3 cửa có cánh: không đủ hình, giữ luật khổ cũ
        const double KHO_MIN_M = 2, KHO_MAX_M = 50000;     // khổ (phân vị 1–99 % các điểm) theo đơn vị đoán phải hợp lý

        class HinhDv { public List<double[]> Cung = new List<double[]>(), Doan = new List<double[]>(); public List<double> R = new List<double>(), X = new List<double>(), Y = new List<double>(); }

        /// Đếm cửa có cánh theo từng đơn vị DV: cung 80–100° mà có một đoạn thẳng (cánh) mọc ở tâm cung, đầu kia chạm một đầu cung
        /// (không phụ thuộc đơn vị). Cửa trong block nhân |tỉ lệ X| của block. kho = cạnh lớn khung phân vị 1–99 % (không dùng EXTMIN, accoreconsole không cập nhật).
        static int[] DemCua(Database db, out double kho, out int nCua)
        {
            HinhDv h = new HinhDv();
            Dictionary<ObjectId, List<double>> daBlock = new Dictionary<ObjectId, List<double>>();
            using (Transaction tr = db.TransactionManager.StartOpenCloseTransaction())
            {
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead);
                DocHinhDv(tr, ms, h, daBlock, 0, true);
                tr.Commit();
            }
            kho = Math.Max(PhanVi(h.X, 0.99) - PhanVi(h.X, 0.01), PhanVi(h.Y, 0.99) - PhanVi(h.Y, 0.01));
            nCua = h.R.Count;
            int[] dem = new int[DV.Length];
            for (int u = 0; u < DV.Length; u++) dem[u] = h.R.Count(r => r * DV_M[u] >= CUA_MIN_M && r * DV_M[u] <= CUA_MAX_M);
            return dem;
        }

        static void DocHinhDv(Transaction tr, BlockTableRecord btr, HinhDv h, Dictionary<ObjectId, List<double>> daBlock, int sau, bool diem)
        {
            foreach (ObjectId id in btr)
            {
                string dxf = id.ObjectClass.DxfName;
                if (dxf == "ARC")
                {
                    Arc c = (Arc)tr.GetObject(id, OpenMode.ForRead);
                    CungDv(h, new Point2d(c.Center.X, c.Center.Y), new Point2d(c.StartPoint.X, c.StartPoint.Y), new Point2d(c.EndPoint.X, c.EndPoint.Y), c.Radius, c.TotalAngle);
                    if (diem) { h.X.Add(c.Center.X); h.Y.Add(c.Center.Y); }
                }
                else if (dxf == "LINE")
                {
                    Line l = (Line)tr.GetObject(id, OpenMode.ForRead);
                    DoanDv(h, new Point2d(l.StartPoint.X, l.StartPoint.Y), new Point2d(l.EndPoint.X, l.EndPoint.Y));
                    if (diem) { h.X.Add(l.StartPoint.X); h.Y.Add(l.StartPoint.Y); h.X.Add(l.EndPoint.X); h.Y.Add(l.EndPoint.Y); }
                }
                else if (dxf == "LWPOLYLINE")
                {
                    Polyline p = (Polyline)tr.GetObject(id, OpenMode.ForRead);
                    int n = p.NumberOfVertices;
                    for (int i = 0; i < n; i++)
                    {
                        Point2d a = p.GetPoint2dAt(i);
                        if (diem) { h.X.Add(a.X); h.Y.Add(a.Y); }
                        if (i == n - 1 && !p.Closed) break;
                        Point2d b = p.GetPoint2dAt((i + 1) % n);
                        double bu = p.GetBulgeAt(i);
                        if (Math.Abs(bu) > 1e-9) { CircularArc2d g = p.GetArcSegment2dAt(i); CungDv(h, g.Center, a, b, g.Radius, 4 * Math.Atan(Math.Abs(bu))); }
                        else DoanDv(h, a, b);
                    }
                }
                else if (dxf == "INSERT")
                {
                    BlockReference br = (BlockReference)tr.GetObject(id, OpenMode.ForRead);
                    double s = Math.Abs(br.ScaleFactors.X);
                    foreach (double r in CuaTrongBlock(tr, br.BlockTableRecord, daBlock, sau + 1)) h.R.Add(r * s);
                    if (diem) { h.X.Add(br.Position.X); h.Y.Add(br.Position.Y); }
                }
            }
            LocCuaCoCanh(h);
        }

        static List<double> CuaTrongBlock(Transaction tr, ObjectId id, Dictionary<ObjectId, List<double>> daBlock, int sau)
        {
            List<double> kq;
            if (daBlock.TryGetValue(id, out kq)) return kq;
            kq = new List<double>();
            daBlock[id] = kq;
            if (sau > 3) return kq;
            BlockTableRecord btr = (BlockTableRecord)tr.GetObject(id, OpenMode.ForRead);
            if (btr.IsFromExternalReference || btr.IsLayout) return kq;
            HinhDv h = new HinhDv();
            DocHinhDv(tr, btr, h, daBlock, sau, false);
            kq.AddRange(h.R);
            return kq;
        }

        static void CungDv(HinhDv h, Point2d c, Point2d s, Point2d e, double r, double quet)
        {
            if (r > 0 && Math.Abs(quet - Math.PI / 2) < Math.PI / 18) h.Cung.Add(new[] { c.X, c.Y, s.X, s.Y, e.X, e.Y, r });
        }

        static void DoanDv(HinhDv h, Point2d a, Point2d b)
        {
            if (a.IsEqualTo(b)) return;
            h.Doan.Add(new[] { a.X, a.Y, b.X, b.Y });
            h.Doan.Add(new[] { b.X, b.Y, a.X, a.Y });
        }

        /// Cánh cửa: đầu đoạn cách tâm cung dưới 0,08 r, đầu kia cách một đầu cung dưới 0,15 r (cánh vẽ chữ nhật mỏng vẫn khớp).
        static void LocCuaCoCanh(HinhDv h)
        {
            if (h.Cung.Count > 0)
            {
                h.Doan.Sort((u, v) => u[0].CompareTo(v[0]));
                double[] xs = h.Doan.Select(g => g[0]).ToArray();
                foreach (double[] c in h.Cung)
                {
                    double r = c[6], tl = 0.08 * r, tq = 0.15 * r;
                    int i = Array.BinarySearch(xs, c[0] - tl);
                    if (i < 0) i = ~i;
                    for (; i < xs.Length && xs[i] <= c[0] + tl; i++)
                    {
                        double[] g = h.Doan[i];
                        if (Math.Abs(g[1] - c[1]) > tl) continue;
                        if (Math.Abs(g[2] - c[2]) + Math.Abs(g[3] - c[3]) < tq || Math.Abs(g[2] - c[4]) + Math.Abs(g[3] - c[5]) < tq) { h.R.Add(r); break; }
                    }
                }
            }
            h.Cung.Clear();
            h.Doan.Clear();
        }

        static double PhanVi(List<double> v, double q)
        {
            if (v.Count == 0) return 0;
            double[] s = v.ToArray();
            Array.Sort(s);
            return s[(int)Math.Min(s.Length - 1, Math.Floor(q * s.Length))];
        }

        /// Đơn vị theo cửa: chỉ số trong DV, -1 = không đủ hình. Đơn vị INSUNITS (i0) đạt ≥ 50 % số cửa của đơn vị tốt nhất thì giữ.
        static int DonViTheoCua(int[] dem, double kho, int i0)
        {
            int tot = -1;
            for (int u = 0; u < DV.Length; u++)
                if (kho * DV_M[u] >= KHO_MIN_M && kho * DV_M[u] <= KHO_MAX_M && (tot < 0 || dem[u] > dem[tot])) tot = u;
            if (tot < 0 || dem[tot] < CUA_DU) return -1;
            return i0 >= 0 && dem[i0] >= 0.5 * dem[tot] ? i0 : tot;
        }

        static string ChuoiDem(int[] dem)
        {
            return string.Join(",", Enumerable.Range(0, DV.Length).Where(u => dem[u] > 0).Select(u => DV_TEN[u] + ":" + dem[u]).ToArray());
        }

        // db đã xét: INSUNITS để lại sau lần xét (không quét lại) và INSUNITS cũ trước khi plugin đổi (người dùng gõ lại giá trị này thì tôn trọng).
        static Dictionary<IntPtr, UnitsValue[]> daXetDv = new Dictionary<IntPtr, UnitsValue[]>();
        // Unitless: hệ số đoán theo hình, tính một lần mỗi bản vẽ (HeSoMet gọi trong vòng lặp).
        static Dictionary<IntPtr, double> doanUnitless = new Dictionary<IntPtr, double>();

        /// Unitless: cửa đủ thì theo cửa; không thì luật khổ cũ (< 2 000 đơn vị là m, còn lại mm).
        static double HeSoUnitless(Database db, out string vi)
        {
            double k;
            if (doanUnitless.TryGetValue(db.UnmanagedObject, out k)) { vi = null; return k; }
            double kho; int n;
            int[] dem = DemCua(db, out kho, out n);
            int u = DonViTheoCua(dem, kho, -1);
            if (u < 0) { Point3d a = db.Extmin, b = db.Extmax; kho = b.X >= a.X && b.Y >= a.Y ? Math.Max(b.X - a.X, b.Y - a.Y) : 0; } // luật khổ cũ: EXTMIN-EXTMAX
            k = u >= 0 ? DV_M[u] : kho > 0 && kho < 2000 ? 1 : 0.001;
            vi = u >= 0 ? "cua " + ChuoiDem(dem) : "kho " + Math.Round(kho).ToString(CultureInfo.InvariantCulture);
            doanUnitless[db.UnmanagedObject] = k;
            return k;
        }
    }
}
