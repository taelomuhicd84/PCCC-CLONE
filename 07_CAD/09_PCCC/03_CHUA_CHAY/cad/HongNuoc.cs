// Thao tác spec "hong_nuoc" (tủ họng nước vách tường, nhánh DN50, đường vòi) và "duong_voi" (đường trải vòi vẽ theo điểm). Hai bước như chuong_nut_den, nền chung BoTriTuong.cs.
// Trị số: 03_DU_LIEU/bo_tri_chuong_exit.json (hn_*). Hàm gom ống HnGom, vẽ ống, chữ, tìm chỗ trống dùng chung với CumVan.cs. C# 5.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.DoRoi;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string HN_TU = "HVT_TU", HN_DAU = "hong_nuoc", HN_VOI = "voi", HN_NEO = "neo", HN_LOP_VOI = "PCCC_VUNGBV_VOI"; // HN_DAU, HN_VOI, HN_NEO: khoá XData của nét do máy vẽ
        const double HN_CHAM = 0.05;    // m: hai ống coi là chạm nhau
        const double HN_CHU_ONG = 1;    // m: quá tầm này bộ tính thủy lực không gán chữ cỡ cho ống khác cỡ (CHU_XA 0,95 ở DungDoThi.cs)

        // ---------- ống, thiết bị, chữ trên một mặt bằng (toạ độ mét cục bộ) ----------
        class HnOng { public double X1, Y1, X2, Y2; public int Dn; public string Net; public bool D1, D2; /* điểm 1, 2 là đầu nét */ public double L { get { return Math.Sqrt((X2 - X1) * (X2 - X1) + (Y2 - Y1) * (Y2 - Y1)); } } }
        class HnTb { public string Ma; public double X, Y, Goc; public BtKhoi K; }
        class HnMb
        {
            public GoiSpec G; public CoVach Vach; /* null = không có tường để tránh */ public double[] H; public double M, Gx, Gy, Cao; // H: WCS, đơn vị bản vẽ; M: m trên một đơn vị; Gx, Gy: gốc cục bộ, m; Cao: cỡ chữ, m
            public List<HnOng> Ong = new List<HnOng>(); public List<HnTb> Tb = new List<HnTb>(); public List<BtKhoi> Chu = new List<BtKhoi>(), Cot = new List<BtKhoi>(); public HashSet<HnTb> CoChu = new HashSet<HnTb>(); // Cot: cột nhà; CoChu: đã có tên đi kèm
            public Point3d W(double x, double y) { return new Point3d((x + Gx) / M, (y + Gy) / M, 0); }
            public double[] Ra(double x, double y) { Point3d p = W(x, y); int le = Math.Max(0, (int)Math.Ceiling(Math.Log10(M / 0.001) - 1e-6)); return new double[] { Math.Round(p.X - G.Gx, le), Math.Round(p.Y - G.Gy, le) }; }
            public string O(double x, double y) { double[] r = Ra(x, y); return "[" + r[0].ToString(CultureInfo.InvariantCulture) + "," + r[1].ToString(CultureInfo.InvariantCulture) + "]"; }
        }

        static void HnPhaiModel(GoiSpec g) { if (g.Ms.ObjectId != SymbolUtilityServices.GetBlockModelSpaceId(g.Db)) throw new System.Exception("chỉ chạy ở Model: chuyển về thẻ Model rồi gọi lại"); }

        static BtKhoi HnKhoi(Extents3d x, double m, double gx, double gy) { return new BtKhoi { X = (x.MinPoint.X + x.MaxPoint.X) / 2 * m - gx, Y = (x.MinPoint.Y + x.MaxPoint.Y) / 2 * m - gy, Ux = 1, A = (x.MaxPoint.X - x.MinPoint.X) / 2 * m, B = (x.MaxPoint.Y - x.MinPoint.Y) / 2 * m }; }
        static BtKhoi HnKhoi(HnOng o) { double l = Math.Max(o.L, 1e-9); return new BtKhoi { X = (o.X1 + o.X2) / 2, Y = (o.Y1 + o.Y2) / 2, Ux = (o.X2 - o.X1) / l, Uy = (o.Y2 - o.Y1) / l, A = l / 2, B = 0.01, T = "ống DN" + o.Dn }; }

        static BtKhoi HnDiem(double x, double y) { return new BtKhoi { X = x, Y = y, Ux = 1 }; }

        /// Gom ống nước, thiết bị, chữ giao khung h. Bỏ qua nét mang dấu khoa (máy vẽ lần trước, sắp xoá). Ống: mã theo MaTuyen nên hiểu cả layer người dùng gán. shortcut: không đọc ống, thiết bị trong block lồng.
        static HnMb HnGom(GoiSpec g, double[] h, double gx, double gy, string khoa)
        {
            HnMb k = new HnMb { G = g, H = h, M = HeSoMet(g.Db), Gx = gx, Gy = gy, Cao = LaySo(NhomKyHieu("chu"), "cao", 250) * 0.001 }; BoiCanh bc = new BoiCanh { Tr = g.Tr, Dm = g.Dm, Alias = DocAlias() };
            foreach (Entity e in Loc(g, null, h, null, true))
            {
                Dictionary<string, string> xd = TT_DocXData(e); if (xd.ContainsKey(khoa) || xd.ContainsKey("bo") || e.Layer.StartsWith(LAYER_SO_DO, StringComparison.OrdinalIgnoreCase)) continue;
                BlockReference br = e as BlockReference; Extents3d? x = e is MText ? GomKl.KL_HopChu(e) : HopBao(e);
                if (br != null && !(br is Table))
                {
                    string ma = MaThietBi(br, bc); if (ma == null || !x.HasValue) continue;
                    HnTb t = new HnTb { Ma = ma, X = br.Position.X * k.M - gx, Y = br.Position.Y * k.M - gy, Goc = br.Rotation, K = HnKhoi(x.Value, k.M, gx, gy) }; t.K.T = ma; k.Tb.Add(t); continue;
                }
                if (e is Dimension) x = HnChuKt((Dimension)e);
                if (e is DBText || e is MText || e is Dimension) { if (x.HasValue && !e.Layer.StartsWith(LAYER_VUNG, StringComparison.OrdinalIgnoreCase)) k.Chu.Add(HnKhoi(x.Value, k.M, gx, gy)); continue; }
                Line l = e as Line; Polyline p = e as Polyline; if (l == null && p == null) continue;
                NguonMa ng; string m = MaTuyen(e, bc, out ng); int dn; if (m == null || !m.StartsWith("ONG_DN", StringComparison.OrdinalIgnoreCase) || !int.TryParse(m.Substring(6), out dn)) continue;
                if (TT_DnXd(xd) > 0) dn = TT_DnXd(xd);
                List<Point3d> d = l != null ? new List<Point3d> { l.StartPoint, l.EndPoint } : Enumerable.Range(0, p.NumberOfVertices).Select(i => p.GetPoint3dAt(i)).ToList(); if (p != null && p.Closed) d.Add(d[0]);
                for (int i = 0; i + 1 < d.Count; i++)
                    if (d[i].DistanceTo(d[i + 1]) * k.M > 0.01)
                        k.Ong.Add(new HnOng { X1 = d[i].X * k.M - gx, Y1 = d[i].Y * k.M - gy, X2 = d[i + 1].X * k.M - gx, Y2 = d[i + 1].Y * k.M - gy, Dn = dn, Net = e.Handle.ToString(), D1 = i == 0 && (p == null || !p.Closed), D2 = i == d.Count - 2 && (p == null || !p.Closed) });
            }
            k.Cot = HnCot(g, h, k.M, gx, gy); return k;
        }

        /// Cột nhà trong khung h, kể cả cột nằm trong khối lồng: hatch hoặc polyline kín có hai cạnh 0,2 tới 1,2 m. Chỉ dùng để tránh, nhầm món đồ cỡ cột thì ống, chữ chỉ né thêm một chỗ.
        static List<BtKhoi> HnCot(GoiSpec g, double[] h, double m, double gx, double gy)
        {
            List<BtKhoi> ra = new List<BtKhoi>(); HashSet<string> co = new HashSet<string>(); BoiCanh bc = new BoiCanh { Tr = g.Tr, Dm = g.Dm, Alias = DocAlias() };
            Action<ObjectId, Matrix3d, int> doc = null; doc = (id, x, sau) =>
            {
                Entity e = g.Tr.GetObject(id, OpenMode.ForRead) as Entity; BlockReference br = e as BlockReference; Polyline p = e as Polyline; if (e == null || e.Layer.StartsWith("PCCC_", StringComparison.OrdinalIgnoreCase)) return;
                if (br != null && !(br is Table))
                {
                    if (sau > 5 || MaThietBi(br, bc) != null) return; BlockTableRecord b = (BlockTableRecord)g.Tr.GetObject(br.BlockTableRecord, OpenMode.ForRead); if (b.IsFromExternalReference && !b.IsResolved) return;
                    Matrix3d y = x * br.BlockTransform; foreach (ObjectId con in b) doc(con, y, sau + 1); return;
                }
                if (!(e is Hatch) && (p == null || !p.Closed)) return;
                Extents3d? k = HopBao(e); if (!k.HasValue) return; Extents3d w = k.Value; w.TransformBy(x); double a = (w.MaxPoint.X - w.MinPoint.X) * m, c = (w.MaxPoint.Y - w.MinPoint.Y) * m; if (Math.Min(a, c) < 0.2 || Math.Max(a, c) > 1.2) return;
                BtKhoi q = HnKhoi(w, m, gx, gy); if (h != null && !TT_HkTrong(h, new Point2d((q.X + gx) / m, (q.Y + gy) / m)) || !co.Add(Math.Round(q.X, 1) + "|" + Math.Round(q.Y, 1))) return; ra.Add(q);
            };
            foreach (ObjectId id in g.Ms) doc(id, Matrix3d.Identity, 0);
            return ra;
        }

        /// Ô chữ của đường kích thước (hộp của cả đường kích thước trùm lên cả nhịp); không biết hướng chữ nên lấy ô vuông.
        static Extents3d HnChuKt(Dimension d) { double r = 1.5 * d.Dimtxt * (d.Dimscale > 0 ? d.Dimscale : 1); Vector3d v = new Vector3d(r, r, 0); return new Extents3d(d.TextPosition - v, d.TextPosition + v); }

        /// Xoá nét mang dấu khoa có điểm neo (không ghi neo thì tâm) trong khung h, kể cả trên layer khoá. Trả số đã xoá.
        static int HnXoa(GoiSpec g, double[] h, string khoa, Func<string, bool> laTri = null)
        {
            List<ObjectId> xoa = new List<ObjectId>();
            foreach (ObjectId id in g.Ms)
            {
                Entity e = g.Tr.GetObject(id, OpenMode.ForRead) as Entity; string v, t; Dictionary<string, string> xd = e == null ? null : TT_DocXData(e); if (e == null || !xd.TryGetValue(khoa, out v) || laTri != null && !laTri(khoa == HN_VOI ? HnDoi(v, HnNeo(e), 1, "0.###") : v)) continue;
                Extents3d? x = HopBao(e); double[] n = xd.TryGetValue(HN_NEO, out t) ? HnDoi(t, HnNeo(e), 1, "R").Split(',').Select(q => double.Parse(q, CultureInfo.InvariantCulture)).ToArray() : null;
                if (h == null || !x.HasValue || TT_HkTrong(h, n != null ? new Point2d(n[0], n[1]) : HnTam(x.Value))) xoa.Add(id);
            }
            TT_XoaMoKhoa(g.Tr, xoa); g.Xoa += xoa.Count; return xoa.Count;
        }

        static Point2d HnTam(Extents3d x) { return new Point2d((x.MinPoint.X + x.MaxPoint.X) / 2, (x.MinPoint.Y + x.MaxPoint.Y) / 2); }
        /// Nét có tâm rơi ra ngoài khung H (chữ hay bị đẩy ra ngoài): ghi điểm neo kéo vào trong khung để gọi lại còn tìm ra mà thay.
        static void HnGhiNeo(HnMb k, Entity e, Dictionary<string, string> kv)
        {
            Extents3d? x = HopBao(e); double[] h = k.H; if (h == null || !x.HasValue) return; Point2d c = HnTam(x.Value); if (TT_HkTrong(h, c)) return;
            double rx = 0.05 * (h[2] - h[0]), ry = 0.05 * (h[3] - h[1]); Func<double, string> so = z => z.ToString("R", CultureInfo.InvariantCulture);
            kv[HN_NEO] = HnDoi(so(Math.Max(h[0] + rx, Math.Min(h[2] - rx, c.X))) + "," + so(Math.Max(h[1] + ry, Math.Min(h[3] - ry, c.Y))), HnNeo(e), -1, "R");
        }

        static void HnThem(HnMb k, Entity e, params string[] dau) { GoiSpec g = k.G; Them(g, e); Dictionary<string, string> kv = new Dictionary<string, string>(); for (int i = 0; i + 1 < dau.Length; i += 2) kv[dau[i]] = dau[i] == HN_VOI ? HnDoi(dau[i + 1], HnNeo(e), -1, "R") : dau[i + 1]; HnGhiNeo(k, e, kv); TT_GhiXData(g.Db, g.Tr, e, kv); }

        /// Toạ độ trong dấu ghi theo điểm neo của chính nét đó: tầng chép, dời sang chỗ khác thì dấu đi theo nét (như OngSpr.cs).
        static Point3d HnNeo(Entity e) { Line l = e as Line; Arc a = e as Arc; Circle c = e as Circle; Polyline p = e as Polyline; MText t = e as MText; BlockReference b = e as BlockReference; return b != null ? b.Position : l != null ? l.StartPoint : a != null ? a.Center : c != null ? c.Center : p != null ? p.StartPoint : t != null ? t.Location : Point3d.Origin; }
        static string HnDoi(string v, Point3d neo, int dau, string kieu) { return string.Join("|", v.Split('|').Select(d => { string[] q = d.Split(','); return (double.Parse(q[0], CultureInfo.InvariantCulture) + dau * neo.X).ToString(kieu, CultureInfo.InvariantCulture) + "," + (double.Parse(q[1], CultureInfo.InvariantCulture) + dau * neo.Y).ToString(kieu, CultureInfo.InvariantCulture); })); }

        /// Chữ thẳng hàng đoạn a-b, nằm sát đoạn ở chỗ ít đè thứ khác nhất; đoạn ngắn hơn chữ thì bỏ (false). de: vẫn ghi dù đoạn ngắn.
        static bool HnChuDoan(HnMb k, double[] a, double[] b, string t, ObjectId lop, bool de, params string[] dau)
        {
            double l = TinhDoRoi.Cach(a, b), g = Math.Atan2(b[1] - a[1], b[0] - a[0]), rong = HnRong(k, t); if (!de && l < rong + 0.1) return false;
            g = GocDoc(g); double u = Math.Cos(g), v = Math.Sin(g); HnOng nen = new HnOng { X1 = a[0], Y1 = a[1], X2 = b[0], Y2 = b[1] }; List<BtKhoi> can = k.Chu.Concat(k.Tb.Select(t1 => t1.K)).Concat(k.Ong.Select(HnKhoi)).Concat(k.Cot).ToList();
            BtKhoi c = (l > rong + 1 ? new double[] { 0.5, 0.35, 0.65, 0.2, 0.8 } : new double[] { 0.5 }).Where(s => s * l > rong / 2 && (1 - s) * l > rong / 2 || s == 0.5).SelectMany(s => new double[] { 0.9, -0.9 }.Select(d => new BtKhoi { X = a[0] + (b[0] - a[0]) * s - v * k.Cao * d, Y = a[1] + (b[1] - a[1]) * s + u * k.Cao * d, Ux = u, Uy = v, A = rong / 2, B = k.Cao / 2 }))
                .OrderBy(q => can.Count(z => BtCham(q, z, 0)) + (k.Vach == null ? 0 : new double[] { -0.5, 0.5 }.Sum(d => k.Vach.Cat(q.X - u * q.A - v * d * k.Cao, q.Y - v * q.A + u * d * k.Cao, q.X + u * q.A - v * d * k.Cao, q.Y + v * q.A + u * d * k.Cao, LoaiVach.TatCa).Count))).First();
            double x = c.X, y = c.Y; k.Chu.Add(c);
            HnThem(k, TaoChu(k.G, k.W(x, y), t, k.Cao / k.M, g * 180 / Math.PI, true, lop), dau); return true;
        }
        static double HnRong(HnMb k, string t) { return 0.9 * k.Cao * t.Length; } // m: bề rộng dòng chữ Arial viết hoa, số

        /// Chữ nằm ngang (theo khung nhìn đang xoay) cạnh khối q: thử trên, dưới, phải, trái (theo khung nhìn); chỗ nào ít đè chữ, ống, thiết bị nhất thì lấy.
        static void HnChuCanh(HnMb k, BtKhoi q, string t, ObjectId lop, params string[] dau)
        {
            double f = GocNgang(), u = Math.Cos(f), v = Math.Sin(f), a = HnRong(k, t) / 2, b = k.Cao / 2, cu = Math.Abs(q.Ux * u + q.Uy * v), cv = Math.Abs(q.Uy * u - q.Ux * v), hx = q.A * cu + q.B * cv, hy = q.A * cv + q.B * cu, ho = 0.5 * k.Cao; // hx, hy: nửa khối q theo phương dòng chữ và phương vuông góc
            List<BtKhoi> can = k.Chu.Concat(k.Tb.Select(x => x.K)).Concat(k.Ong.Select(HnKhoi)).Concat(k.Cot).ToList();
            BtKhoi c = new double[][] { new double[] { 0, 1 }, new double[] { 0, -1 }, new double[] { 1, 0 }, new double[] { -1, 0 }, new double[] { 0, 2.5 }, new double[] { 0, -2.5 }, new double[] { 0, 4 }, new double[] { 0, -4 } }
                .Select(d => new double[] { d[0] * (hx + a + ho), d[1] * (b + ho) + Math.Sign(d[1]) * hy }).Select(d => new BtKhoi { X = q.X + u * d[0] - v * d[1], Y = q.Y + v * d[0] + u * d[1], Ux = u, Uy = v, A = a, B = b }).OrderBy(x => can.Count(z => BtCham(x, z, 0.02))).First();
            k.Chu.Add(c); HnThem(k, TaoChu(k.G, k.W(c.X, c.Y), t, k.Cao / k.M, f * 180 / Math.PI, true, lop), dau);
        }

        /// Như HnChuCanh nhưng được ra xa: thử các ô quanh khối q tới 6 m, chữ không nằm sát thì kéo đường dẫn, đường dẫn cũng tránh chữ, ký hiệu. Chỉ cho chữ không phải để máy nhận lại theo khoảng cách.
        /// dn > 0: chữ là cỡ của đoạn ống q. Bộ tính thủy lực gán chữ cỡ cho ống song song gần nhất (DungDoThi.cs GanChuDn), nên chữ xoay theo ống và không nằm gần ống khác cỡ nào cùng phương. Trả false: không có chỗ, không ghi.
        static bool HnChuXa(HnMb k, BtKhoi q, string t, ObjectId lop, int dn, params string[] dau)
        {
            double a = HnRong(k, t) / 2, b = k.Cao / 2, diem = double.MaxValue, cao = 1.4 * b, goc = 0; BtKhoi c = null; HnOng dan = null; // cao: dấu chữ Việt nhô ra khỏi cao chữ; dan: đường dẫn, null = chữ nằm sát
            List<BtKhoi> hinh = k.Chu.Concat(k.Tb.Select(x => x.K)).Concat(k.Cot).Where(x => x != q).ToList(), can = hinh.Concat(k.Ong.Select(HnKhoi)).ToList();
            foreach (double f in dn > 0 ? new double[] { GocDoc(Math.Atan2(q.Uy, q.Ux)), GocDoc(Math.Atan2(q.Ux, -q.Uy)) } : new double[] { GocNgang() })
            {
                double u = Math.Cos(f), v = Math.Sin(f), cu = Math.Abs(q.Ux * u + q.Uy * v), cv = Math.Abs(q.Uy * u - q.Ux * v), hx = q.A * cu + q.B * cv, hy = q.A * cv + q.B * cu;
                List<HnOng> nham = k.Ong.FindAll(o => dn > 0 && o.Dn != dn && Math.Abs((o.X2 - o.X1) * v - (o.Y2 - o.Y1) * u) < 0.2 * o.L);
                for (double dy = 0; dy <= 6; dy += b) for (double dx = 0; dx <= a + hx + 4; dx += 0.5) foreach (int sy in new int[] { 1, -1 }) foreach (int sx in new int[] { 1, -1 })
                            {
                                if (dy < hy + 2 * b && dx < hx + a + b) continue;
                                double tx = dx * sx, ty = dy * sy, xa = Math.Max(Math.Max(0, dy - hy - b), Math.Max(0, dx - hx - a)), d = 0.1 * (dx + dy) + 0.2 * xa; if (d >= diem) continue;
                                BtKhoi x = new BtKhoi { X = q.X + u * tx - v * ty, Y = q.Y + v * tx + u * ty, Ux = u, Uy = v, A = a, B = cao };
                                if (dn > 0 && (BtToiDoan(q.X, q.Y, q.Ux, q.Uy, q.A, x.X, x.Y) > HN_CHU_ONG || nham.Exists(o => BtToiDoan((o.X1 + o.X2) / 2, (o.Y1 + o.Y2) / 2, (o.X2 - o.X1) / o.L, (o.Y2 - o.Y1) / o.L, o.L / 2, x.X, x.Y) < HN_CHU_ONG))) continue;
                                d += 2 * can.Count(z => BtCham(x, z, 0.05)); x.B = b; if (d >= diem) continue;
                                HnOng l = null;
                                if (xa > (dn > 0 ? 2 : 1) * k.Cao) // chữ cỡ gần ống thì khỏi dẫn: đường dẫn nối thẳng hàng với nhánh nhìn như ống chạy tiếp
                                {
                                    double ex = Math.Max(-hx, Math.Min(hx, tx)), ey = Math.Max(-hy, Math.Min(hy, ty)), gx = Math.Max(tx - a, Math.Min(tx + a, ex)), gy = ty + Math.Max(-cao, Math.Min(cao, ey - ty));
                                    l = new HnOng { X1 = q.X + u * ex - v * ey, Y1 = q.Y + v * ex + u * ey, X2 = q.X + u * gx - v * gy, Y2 = q.Y + v * gx + u * gy }; double r = Math.Min(0.5, 0.08 / l.L); // bỏ 8 cm đầu: chỗ đó chạm nét của chính khối q
                                    BtKhoi n = HnKhoi(new HnOng { X1 = l.X1 + (l.X2 - l.X1) * r, Y1 = l.Y1 + (l.Y2 - l.Y1) * r, X2 = l.X2, Y2 = l.Y2 }); d += 3 * hinh.Count(z => BtCham(n, z, 0.03));
                                }
                                if (d < diem) { diem = d; c = x; dan = l; goc = f; }
                            }
            }
            if (c == null) return false;
            k.Chu.Add(c); HnThem(k, TaoChu(k.G, k.W(c.X, c.Y), t, k.Cao / k.M, goc * 180 / Math.PI, true, lop), dau);
            if (dan != null) { HnThem(k, TaoPline(new List<Point3d> { k.W(dan.X1, dan.Y1), k.W(dan.X2, dan.Y2) }, false, lop), dau); k.Chu.Add(HnKhoi(dan)); } // chữ ghi sau cũng tránh đường dẫn
            return true;
        }

        /// Ống máy vẽ nối thêm (nhánh tủ, nhánh tiếp nước): polyline trên layer của mã ống, kèm chữ DN ở đoạn dài nhất. Trả false: không có chỗ ghi chữ DN.
        static bool HnVeOng(HnMb k, List<double[]> p, int dn, string khoa)
        {
            HnThem(k, TaoPline(p.Select(q => k.W(q[0], q[1])).ToList(), false, DamBaoLopDay(k.G.Db, k.G.Tr, CaiDat.TenLop("ONG_DN" + dn))), khoa, "1");
            int j = Enumerable.Range(0, p.Count - 1).OrderByDescending(i => Math.Round(TinhDoRoi.Cach(p[i], p[i + 1]), 2)).First();
            for (int i = 0; i + 1 < p.Count; i++) k.Ong.Add(new HnOng { X1 = p[i][0], Y1 = p[i][1], X2 = p[i + 1][0], Y2 = p[i + 1][1], Dn = dn, Net = "moi" + k.Ong.Count, D1 = i == 0, D2 = i == p.Count - 2 });
            ObjectId lop = DamBaoLayer(k.G.Db, k.G.Tr, LAYER_NHAN, 7);
            return HnChuDoan(k, p[j], p[j + 1], "DN" + dn, lop, false, khoa, "1") || HnChuXa(k, HnKhoi(new HnOng { X1 = p[j][0], Y1 = p[j][1], X2 = p[j + 1][0], Y2 = p[j + 1][1] }), "DN" + dn, lop, dn, khoa, "1"); // nhánh ngắn hơn chữ: ghi bên cạnh
        }

        /// Chỗ cắt hoặc chạm giữa đoạn a-b và ống o: tham số m dọc a-b; NaN = không gặp. Chạy chồng lên nhau thì trả chỗ gặp đầu tiên.
        static double HnGap(double[] a, double[] b, HnOng o)
        {
            double l = TinhDoRoi.Cach(a, b); if (l < 1e-6) return double.NaN; double ux = (b[0] - a[0]) / l, uy = (b[1] - a[1]) / l;
            Func<double, double, double> doc = (x, y) => (x - a[0]) * ux + (y - a[1]) * uy, ngang = (x, y) => (y - a[1]) * ux - (x - a[0]) * uy;
            double s1 = doc(o.X1, o.Y1), n1 = ngang(o.X1, o.Y1), s2 = doc(o.X2, o.Y2), n2 = ngang(o.X2, o.Y2), kq = double.NaN;
            Action<double> lay = s => { if (s >= -HN_CHAM && s <= l + HN_CHAM && !(kq <= s)) kq = s; };
            if (Math.Abs(n1) <= HN_CHAM) lay(s1); if (Math.Abs(n2) <= HN_CHAM) lay(s2);
            if (n1 * n2 < 0 && Math.Abs(n1 - n2) > 1e-9) lay(s1 + (s2 - s1) * n1 / (n1 - n2));
            foreach (double s in new double[] { 0, l }) if (BtToiDoan((o.X1 + o.X2) / 2, (o.Y1 + o.Y2) / 2, (o.X2 - o.X1) / o.L, (o.Y2 - o.Y1) / o.L, o.L / 2, a[0] + ux * s, a[1] + uy * s) <= HN_CHAM) lay(s);
            return kq;
        }

        // ---------- hong_nuoc ----------
        /// hop, loi_ra, la_phong như chuong_nut_den; so_tia (1, 2...: số tia tính toán), cuon (1 | 2 cuộn vòi mỗi tủ), voi (vẽ đường trải vòi). Không có loi_ra: chỉ trả lối ra, không vẽ.
        static void OpHongNuoc(GoiSpec g, Dictionary<string, object> o)
        {
            HnPhaiModel(g); double tiaSo = LaySo(o, "so_tia", 0); int cuon = HnCuon(o, 1); bool voi = LayCo(o, "voi", false);
            if (Lay(o, "loi_ra") != null && !(tiaSo >= 1 && tiaSo == Math.Floor(tiaSo))) throw new System.Exception("hong_nuoc cần \"so_tia\": số tia nước tính toán cho một điểm, lấy ở Bảng H.5 (nhà ở, nhà công cộng), Bảng H.6 (nhà sản xuất, nhà kho) QCVN 10:2025/BCA");
            List<BtNen> ds = BtQuet(g, o); Dictionary<string, object> kq; List<string> apBao = new List<string>(); if (g.TuDat.Count > 0 && Lay(o, "loi_ra") != null && HnApTuong(g, ds, HopOp(g, o), apBao)) ds = BtQuet(g, o);
            if (Lay(o, "loi_ra") == null) { kq = BtBuoc1(ds); kq["op"] = "hong_nuoc"; ((List<string>)kq["canh_bao"]).Add("gọi lại thì kèm \"so_tia\" (QCVN 10:2025/BCA Bảng H.5, H.6)"); g.KqDoc.Add(kq); return; }
            BtNhanLoiRa(g, ds, Lay(o, "loi_ra"));
            double dai = cuon * BtSo("hn_cuon_dai"), tia = BtSo("hn_tia_dac") * BtSo("hn_tia_ngang"); BtCo co = BtLayCo(g, HN_TU); int soTia = Math.Min(2, (int)tiaSo); // H.2.4: từ 2 tia trở lên đều bố trí 2 tia một điểm
            List<object> chua = new List<object>(), ong = new List<object>(), dv = new List<object>(); List<BtNen> ve = ds.FindAll(n => n.Ra.Count > 0); double[] hop = HopOp(g, o);
            Dictionary<BtNen, HnMb> mb = new Dictionary<BtNen, HnMb>(); Dictionary<BtNen, List<double[]>> can = new Dictionary<BtNen, List<double[]>>(); // tính xong hết rồi mới xoá nét cũ: lỗi giữa chừng thì bản vẽ còn nguyên
            foreach (BtNen n in ve)
            {
                HnMb k = mb[n] = HnGom(g, ds.Count == 1 ? hop : n.Mb.H, n.Mb.GocX, n.Mb.GocY, HN_DAU); k.Vach = n.Mb.Vach; n.Chu.AddRange(k.Ong.Select(HnKhoi)); // tránh ống như tránh chữ
                can[n] = HnChon(n, k, co, soTia, cuon, dai, tia, chua);
            }
            foreach (BtNen n in ve) { if (Lay(o, "voi") == null) voi |= Loc(g, HN_LOP_VOI, mb[n].H).Exists(e => TT_DocXData(e).ContainsKey(HN_DAU)); HnXoa(g, mb[n].H, HN_DAU); } // không ghi voi: lần trước có vẽ đường vòi thì vẽ lại
            kq = BtVe(g, ds);
            foreach (BtNen n in ve) { HnNhanh(n, mb[n], co, ong); if (voi) HnDuongVoi(n, mb[n], co, can[n], dai, tia, dv); }
            List<string> bao = ds.SelectMany(n => n.Bao).Select(s => s.Replace("đè lên chữ \"ống DN", "đè lên \"ống DN")).Distinct().ToList(); bao.InsertRange(0, apBao);
            bao.Add("máy không tự tính: khu cao hơn " + SoVn.VietGon(BtSo("hn_tia_dac"), 0) + " m thì tia nước đặc phải bằng chiều cao khu, nhà trên 50 m là 8 m hoặc 16 m (QCVN 10:2025/BCA H.2.7); buồng thang không nhiễm khói thì không đặt tủ ở đó (H.2.14)");
            if (cuon == 2) bao.Add("tủ 2 cuộn vòi: tổng vòi đến " + SoVn.VietGon(BtSo("hn_voi_max"), 0) + " m chỉ được khi các vòi nối sẵn với họng và lăng (" + BtCanCu("hn_voi_max") + "); khi bóc khối lượng sửa SO_HONG_TU thành 2");
            kq["canh_bao"] = bao; kq["op"] = "hong_nuoc"; kq["tam_m"] = Math.Round(dai + tia, 1); kq["chua_phu"] = chua; kq["ong"] = ong; if (voi) kq["duong_voi"] = dv; g.KqDoc.Add(kq);
        }

        /// Tủ do "dat" của cùng gói spec mà đè lên ống chính, hoặc đứng sát tường nhưng không áp lưng vào tường: dời, xoay về chỗ trống gần nhất trên tường, cột. Tủ có từ trước thì không động. Trả true khi có dời.
        static bool HnApTuong(GoiSpec g, List<BtNen> ds, double[] hop, List<string> bao)
        {
            BtCo co = BtLayCo(g, HN_TU); double tim = BtSo("tim_cho_trong"); List<string> doi = new List<string>(), ket = new List<string>();
            foreach (BtNen n in ds)
            {
                HnMb k = HnGom(g, ds.Count == 1 ? hop : n.Mb.H, n.Mb.GocX, n.Mb.GocY, HN_DAU); List<HnOng> lon = k.Ong.FindAll(x => x.Dn >= BtSo("hn_ong_min")); n.Chu.AddRange(k.Ong.Select(HnKhoi));
                foreach (ObjectId id in g.TuDat)
                {
                    BlockReference br = id.IsErased ? null : g.Tr.GetObject(id, OpenMode.ForWrite) as BlockReference; if (br == null) continue;
                    double x = br.Position.X * k.M - k.Gx, y = br.Position.Y * k.M - k.Gy; HnTb t = k.Tb.Find(z => z.Ma == HN_TU && Math.Abs(z.X - x) + Math.Abs(z.Y - y) < 0.01); int i = n.Mb.PhongTai(x, y); if (t == null || i < 0) continue;
                    double[] q; double xa = n.Mb.Phong[i].ToiRanh(x, y, out q), c = Math.Cos(br.Rotation), s = Math.Sin(br.Rotation); bool de = lon.Exists(z => BtCham(t.K, HnKhoi(z), 0.03));
                    bool ap = xa <= co.B + 0.1 && Math.Abs(c * q[2] + s * q[3]) > 0.98 && -s * (x - q[0]) + c * (y - q[1]) > -1e-6;
                    // Cạnh cột thì áp vào mặt cột trước: nét dầm chạy qua cột hay bị nhận là tường
                    Func<BtDo, double> toi = z => TinhDoRoi.Cach(new double[] { z.X, z.Y }, new double[] { x, y });
                    BtDo cot = ap && !de ? null : k.Cot.SelectMany(z => new double[][] { new double[] { z.Ux, z.Uy, z.A }, new double[] { -z.Ux, -z.Uy, z.A }, new double[] { -z.Uy, z.Ux, z.B }, new double[] { z.Uy, -z.Ux, z.B } }.Select(f => BtGan(i, z.X + f[0] * f[2], z.Y + f[1] * f[2], f[0], f[1], co)))
                        .Where(z => toi(z) < 0.6 && n.Mb.PhongTai(z.X, z.Y) == i && !n.Chan.Exists(b => Math.Abs(b.X - x) + Math.Abs(b.Y - y) > 0.01 && BtCham(z.K, b, 0.02))).OrderBy(toi).FirstOrDefault();
                    if (cot != null && !de && Math.Cos(cot.Goc - br.Rotation) > 0.98 && Math.Abs((y - cot.Y) * Math.Cos(cot.Goc) - (x - cot.X) * Math.Sin(cot.Goc)) < 0.1) continue; // đã áp mặt cột
                    if (!de && cot == null && (ap || xa > 0.6)) continue;
                    n.Chan.RemoveAll(z => Math.Abs(z.X - x) + Math.Abs(z.Y - y) < 0.01);
                    BtDo d = cot ?? (BtCanh(n, i, q[0], q[1], q[2], q[3], 0, 0, 0, 0, tim, tim, BtSo("nut_trong_truoc"), co) ?? new List<BtDo> { null })[0];
                    if (d == null)
                    {
                        double nx = -q[3], ny = q[2]; if (nx * (x - q[0]) + ny * (y - q[1]) < 0) { nx = -nx; ny = -ny; }
                        d = BtGan(i, q[0], q[1], nx, ny, co); if (xa > 1 || n.Chan.Exists(z => BtCham(d.K, z, 0.02))) d = null; // máy không nhận ra tường đặc (vách tôn, kính): áp vào mép gian phòng ngay cạnh
                    }
                    if (d == null) { if (de) ket.Add(n.O(x, y)); n.Chan.Add(t.K); continue; }
                    if (lon.Exists(z => BtCham(d.K, HnKhoi(z), 0.03))) ket.Add(n.O(d.X, d.Y));
                    n.Chan.Add(d.K); if (Math.Abs(d.X - x) + Math.Abs(d.Y - y) < 0.01 && Math.Cos(d.Goc - br.Rotation) > 0.999) continue;
                    doi.Add(n.O(x, y) + " tới " + n.O(d.X, d.Y)); br.TransformBy(Matrix3d.Displacement(k.W(d.X, d.Y) - k.W(x, y)) * Matrix3d.Rotation(d.Goc - br.Rotation, Vector3d.ZAxis, br.Position));
                }
            }
            if (doi.Count > 0) bao.Add("tủ đặt bằng dat đè ống chính hoặc chưa áp lưng vào tường, máy đã dời, xoay: " + BtGon(doi));
            if (ket.Count > 0) bao.Add("tủ " + BtGon(ket) + " đè lên ống chính mà quanh đó không có chỗ tường trống: dời tủ hoặc dời ống");
            return doi.Count > 0;
        }

        static int HnCuon(Dictionary<string, object> o, int macDinh) { double c = LaySo(o, "cuon", macDinh); if (c != 1 && c != 2) throw new System.Exception("\"cuon\" là số cuộn vòi trong một tủ: 1 hoặc 2"); return (int)c; }

        /// Điểm đứng trước mặt tủ để đo vòi. Tủ có sẵn đặt như máy đặt thì ra đúng điểm lúc mới đặt (gọi lại không lệch); đặt kiểu khác thì đo từ chỗ tủ đứng.
        static double[] HnTruoc(BtNen n, HnMb k, BtDo d, BtCo co)
        {
            if (!d.CoSan) return BtDiem(d);
            HnTb t = k.Tb.Find(x => x.Ma == HN_TU && TinhDoRoi.Cach(new double[] { x.X, x.Y }, new double[] { d.X, d.Y }) < 0.02); double a = t == null ? 0 : t.Goc, r = 0.3 - co.B, x1 = d.X - Math.Sin(a) * r, y1 = d.Y + Math.Cos(a) * r;
            return t != null && n.Mb.Phong[d.Phong].Trong(x1, y1) && !n.Mb.Vach.TrongTuong(x1, y1, LoaiVach.TatCa) ? new double[] { x1, y1, d.Phong } : new double[] { d.Fx, d.Fy, d.Phong };
        }

        /// Chọn chỗ các tủ của một tầng, ghi vào n.Dat. Trả các điểm phải phủ.
        static List<double[]> HnChon(BtNen n, HnMb k, BtCo co, int soTia, int cuon, double dai, double tia, List<object> chua)
        {
            double tim = BtSo("tim_cho_trong"), trong = BtSo("nut_trong_truoc"), gan = BtSo("hn_gan_nhat"), lon = BtSo("phong_lon_m2"), max = dai + tia; MatBangMp mb = n.Mb; Func<double[], Func<double[], double>> toi = s => n.Duong.TuVoi(s, dai, tia);
            Func<string, bool> laNut = ma => CnLaNut(ma) || CnLaChuong(ma);
            List<Func<double[], double>> tuRa = n.Ra.Select(r => n.Duong.Tu(r.P)).ToList(); List<double[]> tat = Enumerable.Range(0, mb.Phong.Count).Where(i => BtDiDuoc(mb.Phong[i])).SelectMany(i => BtMau(n, i)).ToList();
            List<double[]> can = tat.Where(p => tuRa.Exists(f => f(p) < double.MaxValue)).ToList();
            List<string> kin = tat.Except(can).GroupBy(p => (int)p[2]).Where(x => x.Count() >= 0.02 * tat.Count(p => p[2] == x.Key)).Select(x => mb.Phong[x.Key].Ten + " " + n.O(x.First()[0], x.First()[1])).ToList();
            if (kin.Count > 0) n.Bao.Add("không đọc được đường đi từ lối ra nào tới: " + BtGon(kin) + ". Chưa xét tầm với tới đó, soát cửa trên bản vẽ");
            // Tủ đã có: đo từ chỗ tủ đứng
            List<double[]> tu = new List<double[]>(); foreach (TbMp t in mb.Tb.Where(t => t.Ma == HN_TU && t.Phong >= 0)) { n.Them(BtGhi(BtTuTb(t), "có sẵn", "")); tu.Add(HnTruoc(n, k, n.Dat[n.Dat.Count - 1], co)); }
            string lyDo = "mỗi điểm trong tầm " + soTia + " tủ (vòi " + SoVn.VietGon(dai, 0) + " m + tia " + SoVn.VietGon(tia, 1) + " m)";
            Func<BtDo, double, double, BtDo> kem = (b, nua, xa) => { double[] q; mb.Phong[b.Phong].ToiRanh(b.X, b.Y, out q); return (BtCanh(n, b.Phong, q[0], q[1], q[2], q[3], nua, 0, 0, co.A + BT_HO, BtSo("sat_cua"), xa, trong, co) ?? new List<BtDo> { null })[0]; };
            Func<BtLoiRa, BtDo> taiRa = r =>
            {
                CuaMp c = BtCuaRa(r); BtDo nut = BtCoSan(n, r.Trong, c.X, c.Y, c.Rong / 2 + tim + 0.5, laNut), d = nut == null ? null : kem(nut, BT_NUA, BtSo("sat_cua")); if (d != null) return BtGhi(d, r.Noi + ", cạnh nút ấn", BtCanCu("hn_cho"));
                List<BtDo> l = BtCanhCua(n, r.Trong, c, BtSo("hn_cach_cua"), trong, co); return l == null ? null : BtGhi(l[0], r.Noi, BtCanCu("hn_cho"));
            };
            Func<double[], BtDo> dat = p =>
            {
                int i = (int)p[2]; if (p.Length > 3) { BtDo c = BtThu(n, i, p[0], p[1], p[3], p[4], co, 0.9, trong, true, true); return c == null ? null : BtGhi(c, "ở cột, " + lyDo, BtCanCu("hn_cho")); }
                double[] q; mb.Phong[i].ToiRanh(p[0], p[1], out q); BtDo nut = BtCoSan(n, i, q[0], q[1], tim, laNut), d = nut == null ? null : kem(nut, BT_NUA, BtSo("sat_cua"));
                if (d == null) { List<BtDo> l = BtCanh(n, i, q[0], q[1], q[2], q[3], 0, 0, 0, 0, tim, tim, trong, co); d = l == null ? null : l[0]; }
                return d == null ? null : BtGhi(d, lyDo, BtCanCu("hn_cho"));
            };
            // Lối ra trước: mỗi vòng lấy lối ra thêm được nhiều nhất, tới khi thêm dưới 2 %
            List<Func<double[], double>> do1 = tu.Select(toi).ToList(); int[] dem = can.Select(p => do1.Count(f => f(p) <= max + 1e-6)).ToArray(); List<BtLoiRa> con1 = n.Ra.Where(r => BtDiDuoc(mb.Phong[r.Trong])).ToList();
            while (con1.Count > 0)
            {
                var c = con1.Select(r => new { R = r, D = taiRa(r) }).Where(x => x.D != null && !tu.Exists(t => t[2] == x.D.Phong && TinhDoRoi.Cach(t, BtDiem(x.D)) < gan)).Select(x => { Func<double[], double> f = toi(BtDiem(x.D)); bool[] t = can.Select(p => f(p) <= max + 1e-6).ToArray(); return new { x.R, x.D, T = t, Them = Enumerable.Range(0, t.Length).Count(i => t[i] && dem[i] < soTia) }; })
                    .OrderByDescending(x => x.Them).FirstOrDefault();
                if (c == null || c.Them < 0.02 * can.Count * soTia) break;
                n.Them(c.D); tu.Add(BtDiem(c.D)); con1.Remove(c.R); for (int i = 0; i < dem.Length; i++) if (c.T[i]) dem[i]++;
            }
            // Còn lại: tường hành lang, phòng lớn, phòng có lối ra; mặt cột trong phòng lớn
            HashSet<int> phong = new HashSet<int>(Enumerable.Range(0, mb.Phong.Count).Where(i => BtLoiDi(mb.Phong[i]) || mb.Phong[i].LyDoBo == "" && BtDiDuoc(mb.Phong[i]) && (mb.Phong[i].A() >= lon || n.Ra.Exists(r => r.Trong == i))));
            List<double[]> cho = can.Where(p => phong.Contains((int)p[2])).Select(p => BtDiemTuong(n, (int)p[2], p[0], p[1])).GroupBy(p => new { X = Math.Round(p[0]), Y = Math.Round(p[1]), I = p[2] }).Select(x => x.First()).ToList();
            cho.AddRange(HnMatCot(n, phong.Where(j => mb.Phong[j].A() >= lon)));
            Dictionary<int, double> ng = can.GroupBy(p => (int)p[2]).ToDictionary(x => x.Key, x => x.All(p => cho.Exists(c => TinhDoRoi.Cach(c, p) <= 0.92 * max)) ? 0 : 0.02);
            BtPhu(n, tu, can, max, gan, dat, soTia, toi, cho.FindAll(c => BtLoiDi(mb.Phong[(int)c[2]])), i => ng[(int)i], false); // tường hành lang trước, còn thiếu mới vào phòng
            List<double[]> con = BtPhu(n, tu, can, max, gan, dat, soTia, toi, cho, i => ng[(int)i], false);
            if (soTia > 1 && con.Count > 0)
            {
                // Hành lang ngắn: tủ thứ hai không cách nổi hn_gan_nhat thì đặt cạnh tủ thứ nhất
                List<double[]> cap = con.Where(p => tu.Exists(t => toi(t)(p) <= max + 1e-6) && cho.Where(c => TinhDoRoi.Cach(c, p) <= 0.92 * max).All(c => tu.Exists(t => t[2] == c[2] && TinhDoRoi.Cach(t, c) < gan || toi(t)(p) <= max + 1e-6 && n.Duong.Tu(t)(c) - n.Duong.Tu(t)(p) > 0.92 * max))).ToList();
                Func<double[], BtDo> datCap = p => { double[] q = tu.Where(t => t[2] == p[2]).OrderBy(t => TinhDoRoi.Cach(t, p)).FirstOrDefault(); BtDo d = q == null ? null : kem(new BtDo { X = q[0], Y = q[1], Phong = (int)q[2] }, co.A, 1); return d == null ? dat(p) : BtGhi(d, "tủ cặp, " + lyDo, BtCanCu("hn_hai_tu")); };
                if (cap.Count > 0) con = con.Except(cap).Concat(BtPhu(n, tu, cap, max, 2 * co.A, datCap, soTia, toi, cho, i => 0, false)).ToList();
            }
            List<BtDo> dt = n.Dat.FindAll(d => d.Ma == HN_TU); List<string> doi = dt.Where((d, i) => dt.Take(i).Any(e => e.Phong == d.Phong && TinhDoRoi.Cach(new double[] { d.X, d.Y }, new double[] { e.X, e.Y }) < gan)).Select(d => n.O(d.X, d.Y)).ToList();
            if (doi.Count > 0 && soTia > 1) n.Bao.Add("tủ cặp ở " + BtGon(doi) + ": hai tủ phải lấy nước từ hai ống đứng khác nhau, trừ nhà ở có hành lang đến 10 m (" + BtCanCu("hn_hai_tu") + ")");
            if (con.Count > 0)
            {
                List<Func<double[], double>> f = tu.Select(n.Duong.Tu).ToList();
                foreach (var x in con.GroupBy(p => (int)p[2]))
                {
                    var xa = x.Select(p => new { P = p, D = f.Select(h => h(p)).Concat(Enumerable.Repeat(double.MaxValue, soTia)).OrderBy(d => d).ElementAt(soTia - 1) }).OrderByDescending(y => y.D).First();
                    chua.Add(new Dictionary<string, object> { { "ten", mb.Phong[x.Key].Ten }, { "p", n.Ra2(xa.P[0], xa.P[1]) }, { "phan_tram", Math.Round(100.0 * x.Count() / can.Count(p => p[2] == x.Key), 1) }, { "cach", xa.D < double.MaxValue ? (object)Math.Round(xa.D, 1) : null } });
                }
                n.Bao.Add("còn chỗ chưa đủ " + soTia + " tủ trong tầm " + SoVn.VietGon(max, 1) + " m (xem chua_phu): tự đặt thêm HVT_TU bằng thao tác dat rồi gọi lại, tủ có sẵn được tính"
                    + (cuon == 1 ? "; hoặc \"cuon\":2, vòi nối sẵn dài tới " + SoVn.VietGon(BtSo("hn_voi_max"), 0) + " m (" + BtCanCu("hn_voi_max") + ")" : ""));
            }
            return can;
        }
        /// Chỗ gắn thiết bị ở mặt các cột đứng giữa những phòng đã cho: {x, y, phòng, nx, ny}, điểm cách mặt cột 0,3 m, n hướng ra ngoài cột.
        static List<double[]> HnMatCot(BtNen n, IEnumerable<int> phong)
        {
            MatBangMp mb = n.Mb; List<double[]> cho = new List<double[]>();
            foreach (Vach v in mb.Vach.Ds.Where(v => v.Kin && v.Loai == LoaiVach.Tuong))
            {
                List<double[]> d = v.Vong[0]; double x0 = d.Min(q => q[0]), x1 = d.Max(q => q[0]), y0 = d.Min(q => q[1]), y1 = d.Max(q => q[1]); if (x1 - x0 > 1.5 || y1 - y0 > 1.5) continue;
                int i = phong.Where(j => TrongBien(mb.Phong[j], (x0 + x1) / 2, (y0 + y1) / 2) > 1).DefaultIfEmpty(-1).First(); if (i < 0) continue;
                for (int a = 0; a < d.Count; a++)
                {
                    double[] p = d[a], q = d[(a + 1) % d.Count]; double l = TinhDoRoi.Cach(p, q); if (l < 0.15) continue;
                    double mx = (p[0] + q[0]) / 2, my = (p[1] + q[1]) / 2, nx = -(q[1] - p[1]) / l, ny = (q[0] - p[0]) / l; if (nx * (mx - (x0 + x1) / 2) + ny * (my - (y0 + y1) / 2) < 0) { nx = -nx; ny = -ny; }
                    cho.Add(new double[] { mx + nx * 0.3, my + ny * 0.3, i, nx, ny });
                }
            }
            return cho;
        }
        static double TrongBien(PhongMp p, double x, double y) { return PhongMp.TrongDaGiac(p.Bien, x, y) ? Enumerable.Range(0, p.Bien.Count).Min(i => { double[] a = p.Bien[i], b = p.Bien[(i + 1) % p.Bien.Count]; double l = Math.Max(1e-9, TinhDoRoi.Cach(a, b)); return BtToiDoan((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, (b[0] - a[0]) / l, (b[1] - a[1]) / l, l / 2, x, y); }) : -1; } // m từ điểm trong phòng tới biên ngoài, không kể lỗ

        /// Đường nối từ khối h tới một trong các ống lon: thẳng góc vào ống, vướng thì dời chân dọc ống (gãy một góc vuông). Ưu tiên không cắt ống khác, ít xuyên tường, không đè thiết bị; nét bắt đầu ở mép khối.
        /// de: số thứ khác bị khối nét đè. cam: đoạn không được đi (null = không có). dai: nhịp dài nhất phải đạt chừng ấy. cat: số lần cắt ống khác. null = không có đường.
        static List<double[]> HnNoi(HnMb k, CoVach vach, BtKhoi h, List<HnOng> lon, Func<BtKhoi, int> de, Func<double[], double[], bool> cam, double dai, out int cat)
        {
            double[] c = { h.X, h.Y }; List<double[]> tot = null; double diem = double.MaxValue; cat = 0;
            foreach (HnOng o in lon)
            {
                double ux = (o.X2 - o.X1) / o.L, uy = (o.Y2 - o.Y1) / o.L, s0 = (c[0] - o.X1) * ux + (c[1] - o.Y1) * uy, ng = (c[1] - o.Y1) * ux - (c[0] - o.X1) * uy;
                foreach (double doi in new double[] { 0, 0.5, -0.5, 1, -1, 1.5, -1.5, 2, -2, 3, -3, double.NaN })
                {
                    double s = double.IsNaN(doi) ? Math.Max(0, Math.Min(o.L, s0)) : s0 + doi; if (s < 0 || s > o.L || Math.Abs(ng) < 0.05) continue;
                    double[] e = { o.X1 + ux * s, o.Y1 + uy * s }, g = { e[0] - uy * ng, e[1] + ux * ng }; bool thang = Math.Abs(s - s0) < 1e-6; List<double[]> p = thang ? new List<double[]> { c, e } : new List<double[]> { c, g, e };
                    double l0 = TinhDoRoi.Cach(c, p[1]), v = double.MaxValue; // v: từ tâm ra mép khối
                    foreach (double[] a in new double[][] { new double[] { h.Ux, h.Uy, h.A }, new double[] { -h.Uy, h.Ux, h.B } }) { double w = Math.Abs(((p[1][0] - c[0]) * a[0] + (p[1][1] - c[1]) * a[1]) / l0); if (w > 1e-6) v = Math.Min(v, a[2] / w); }
                    if (v >= l0 - (thang ? 0.02 : 0.15)) continue; p[0] = new double[] { c[0] + (p[1][0] - c[0]) * v / l0, c[1] + (p[1][1] - c[1]) * v / l0 };
                    if (Enumerable.Range(0, p.Count - 1).Max(i => TinhDoRoi.Cach(p[i], p[i + 1])) < dai) continue;
                    int sc = 0; double dm = thang ? 0 : 0.5;
                    for (int i = 0; i + 1 < p.Count; i++)
                    {
                        double[] a = p[i], b = p[i + 1]; double l = TinhDoRoi.Cach(a, b); dm += l;
                        sc += k.Ong.Count(q => { double z = HnGap(a, b, q); return !double.IsNaN(z) && !(i == p.Count - 2 && z >= l - HN_CHAM - 1e-6); });
                        if (vach != null) dm += 3 * vach.Cat(a[0], a[1], b[0], b[1], LoaiVach.Tuong).Count; // đắt hơn chạm chữ, rẻ hơn xuyên cột
                        BtKhoi q1 = HnKhoi(new HnOng { X1 = a[0], Y1 = a[1], X2 = b[0], Y2 = b[1] }); dm += k.Tb.Count(x => !BtCham(h, x.K, -0.05) && BtCham(q1, x.K, 0)) + 2 * k.Chu.Count(x => BtCham(q1, x, 0)) + de(q1) + 5 * k.Cot.Count(x => BtCham(q1, x, 0.02)); // ống đi sát mặt cột, không xuyên cột
                    }
                    if (dm + 50 * sc < diem - 1e-6 && (cam == null || !Enumerable.Range(0, p.Count - 1).Any(i => cam(p[i], p[i + 1])))) { diem = dm + 50 * sc; tot = p; cat = sc; }
                }
            }
            return tot;
        }

        /// Nhánh từ mỗi tủ tới ống đủ cỡ gần nhất.
        static void HnNhanh(BtNen n, HnMb k, BtCo co, List<object> kq)
        {
            int min = (int)BtSo("hn_ong_min"), dn = (int)BtSo("hn_nhanh"); List<HnOng> lon = k.Ong.FindAll(o => o.Dn >= min); List<BtDo> tu = n.Dat.FindAll(d => d.Ma == HN_TU); if (tu.Count == 0) return;
            if (lon.Count == 0) { n.Bao.Add("trong \"hop\" chưa có ống DN" + min + " trở lên nên chưa vẽ nhánh vào tủ: vẽ ống xong gọi lại thao tác này"); return; }
            List<string> cat = new List<string>(), de = new List<string>(), thieu = new List<string>(); List<BtKhoi> het = new List<BtKhoi>();
            foreach (BtDo d in tu)
            {
                HnTb t = k.Tb.Find(x => x.Ma == HN_TU && TinhDoRoi.Cach(new double[] { x.X, x.Y }, new double[] { d.X, d.Y }) < 0.02); double goc = t != null ? t.Goc : d.Goc, cx = (co.X0 + co.X1) / 2, cy = (co.Y0 + co.Y1) / 2, u1 = Math.Cos(goc), u2 = Math.Sin(goc);
                BtKhoi h = new BtKhoi { X = d.X + cx * u1 - cy * u2, Y = d.Y + cx * u2 + cy * u1, Ux = u1, Uy = u2, A = co.A, B = co.B, T = HN_TU };
                BtKhoi[] khung = { h, t != null ? t.K : h }; het.Add(khung[1]); // tủ của kỹ sư khác cỡ block thư viện: xét cả khung thật
                List<HnOng> cham = k.Ong.FindAll(o => o.Dn >= dn && khung.Any(q => BtCham(q, HnKhoi(o), 0.03))); // nhánh đầu phun đi ngang qua tủ thì không tính
                if (cham.Exists(o => khung.Any(q => o.D1 && BtCham(q, HnDiem(o.X1, o.Y1), 0.03) || o.D2 && BtCham(q, HnDiem(o.X2, o.Y2), 0.03)))) continue; // người dùng đã nối ống vào tủ
                if (cham.Exists(o => o.Dn >= min)) de.Add(n.O(d.X, d.Y)); // ống chính đi ngang qua tủ không phải là đã nối
                bool trong = d.Phong >= 0 && !BtDiDuoc(n.Mb.Phong[d.Phong]); // tủ nằm ngay trong buồng thang, giếng
                Func<double[], double[], bool> cam = (a, b) => !trong && n.Mb.Bac.BiChan(a[0], a[1], b[0], b[1]) || Enumerable.Range(0, 2 + (int)(TinhDoRoi.Cach(a, b) / 0.1)).Any(i => { double s = Math.Min(1, 0.1 * i / TinhDoRoi.Cach(a, b)); int j = n.Mb.PhongTai(a[0] + (b[0] - a[0]) * s, a[1] + (b[1] - a[1]) * s); return j >= 0 && j != d.Phong && !BtDiDuoc(n.Mb.Phong[j]); });
                // xuyên qua tủ khác, kể cả tủ có sẵn, là lối cuối cùng: nhánh đi qua thì tủ đó bị coi là đã nối
                int soCat; List<double[]> tot = HnNoi(k, n.Mb.Vach, h, lon, q => 20 * (tu.Count(x => x != d && !x.CoSan && BtCham(q, x.K, 0)) + k.Tb.Count(x => x.Ma == HN_TU && !BtCham(h, x.K, -0.05) && BtCham(q, x.K, 0))), cam, 0, out soCat);
                if (tot == null) { n.Bao.Add("tủ " + n.O(d.X, d.Y) + ": không tìm được đường nối tới ống DN" + min + " trở lên mà không qua buồng thang, giếng, hộp kỹ thuật: chưa vẽ nhánh, dời tủ hoặc tự vẽ"); continue; }
                if (soCat > 0) cat.Add(n.O(d.X, d.Y));
                if (!HnVeOng(k, tot, dn, HN_DAU)) thieu.Add(n.O(d.X, d.Y)); double[] cuoi = tot[tot.Count - 1]; kq.Add(new Dictionary<string, object> { { "tu", n.Ra2(d.X, d.Y) }, { "noi", n.Ra2(cuoi[0], cuoi[1]) }, { "dn", dn } });
            }
            int mat = HnMotDoan(k, het, dn); if (mat > BtSo("hn_mot_doan")) n.Bao.Add("khoá một đoạn ống thì " + mat + " tủ mất nước: đặt thêm van khoá trên ống chính (dat SPR_VAN_OSY_DN...) để mỗi đoạn khoá nhiều nhất " + BtSo("hn_mot_doan") + " họng trên một tầng (" + BtCanCu("hn_mot_doan") + ")");
            if (kq.Count > 0) n.Bao.Add("nhánh vào tủ vẽ DN" + dn + ": " + LayChu((Dictionary<string, object>)btDl["hn_nhanh"], "ghi_chu", "") + " (" + BtCanCu("hn_nhanh") + ")");
            if (thieu.Count > 0) n.Bao.Add("nhánh của tủ " + BtGon(thieu) + " ngắn, không có chỗ ghi cỡ mà không lẫn với ống bên cạnh: tự ghi DN" + dn);
            if (de.Count > 0) n.Bao.Add("tủ " + BtGon(de) + " nằm đè lên ống chính đi ngang: dời tủ ra khỏi ống");
            if (cat.Count > 0) n.Bao.Add("nhánh của tủ " + BtGon(cat) + " cắt ngang ống khác vì không còn đường nào: bộ tính thủy lực coi chỗ cắt là chỗ nối, sửa tay");
        }

        static readonly string[] HN_VAN_KHOA = { "SPR_VAN_OSY", "SPR_VAN_BUOM", "HVT_VAN_CHAN", "VAN_CONG", "VAN_BUOM", "VAN_BI" };
        /// Số tủ nhiều nhất trên một đoạn ống: ống nối liền nhau mà giữa không có van khoá là một đoạn.
        static int HnMotDoan(HnMb k, List<BtKhoi> tu, int dn)
        {
            List<HnOng> o = k.Ong.FindAll(x => x.Dn >= dn); Func<HnOng, double, double, double> toi = (x, a, b) => BtToiDoan((x.X1 + x.X2) / 2, (x.Y1 + x.Y2) / 2, (x.X2 - x.X1) / x.L, (x.Y2 - x.Y1) / x.L, x.L / 2, a, b);
            foreach (HnTb v in k.Tb.Where(x => HN_VAN_KHOA.Any(m => x.Ma.StartsWith(m, StringComparison.Ordinal))))
                foreach (HnOng x in o.FindAll(y => toi(y, v.X, v.Y) < 0.05))
                {
                    double u = (x.X2 - x.X1) / x.L, w = (x.Y2 - x.Y1) / x.L, s = (v.X - x.X1) * u + (v.Y - x.Y1) * w; o.Remove(x);
                    foreach (double[] d in new double[][] { new double[] { 0, s - 0.1 }, new double[] { s + 0.1, x.L } }) if (d[1] - d[0] > 0.01) o.Add(new HnOng { X1 = x.X1 + u * d[0], Y1 = x.Y1 + w * d[0], X2 = x.X1 + u * d[1], Y2 = x.Y1 + w * d[1], Dn = x.Dn });
                }
            int[] cha = Enumerable.Range(0, o.Count).ToArray(); Func<int, int> goc = i => { while (cha[i] != i) i = cha[i]; return i; };
            for (int i = 0; i < o.Count; i++) for (int j = i + 1; j < o.Count; j++) if (toi(o[i], o[j].X1, o[j].Y1) < 0.03 || toi(o[i], o[j].X2, o[j].Y2) < 0.03 || toi(o[j], o[i].X1, o[i].Y1) < 0.03 || toi(o[j], o[i].X2, o[i].Y2) < 0.03) cha[goc(i)] = goc(j);
            return tu.Select(t => o.FindIndex(x => BtCham(t, HnKhoi(x), 0.03))).Where(i => i >= 0).GroupBy(goc).Select(x => x.Count()).DefaultIfEmpty(0).Max();
        }

        /// Đường trải vòi từ mỗi tủ tới chỗ xa nhất mà tủ đó là tủ gần nhất.
        static void HnDuongVoi(BtNen n, HnMb k, BtCo co, List<double[]> can, double dai, double tia, List<object> kq)
        {
            List<double[]> tu = n.Dat.Where(d => d.Ma == HN_TU).Select(d => HnTruoc(n, k, d, co)).ToList(); List<Func<double[], double>> f = tu.Select(t => n.Duong.TuVoi(t, dai, tia)).ToList();
            double[][] xa = new double[tu.Count][]; double[] m = new double[tu.Count];
            foreach (double[] p in can)
            {
                int j = -1; double gan = double.MaxValue; for (int i = 0; i < f.Count; i++) { double d = f[i](p); if (d < gan) { gan = d; j = i; } }
                if (j >= 0 && gan <= dai + tia + 1e-6 && gan > m[j]) { m[j] = gan; xa[j] = p; }
            }
            for (int i = 0; i < tu.Count; i++) { List<double[]> p = xa[i] == null ? null : n.Duong.Net(tu[i], xa[i]); if (p != null) kq.Add(HnVeVoi(k, p, dai, true)); }
        }

        // ---------- đường vòi ----------
        /// p: [[x,y],...] từ trụ nước ngoài nhà tới chỗ xa nhất. Vẽ đường trải vòi, ghi dài từng đoạn, tự cộng.
        static void OpDuongVoi(GoiSpec g, Dictionary<string, object> o)
        {
            HnPhaiModel(g); List<Point3d> p = DsP(g, Lay(o, "p"), "p"); double m = HeSoMet(g.Db); if (p.Count < 2) throw new System.Exception("duong_voi cần \"p\" ít nhất 2 điểm: trụ nước, các chỗ gãy, chỗ xa nhất");
            HnMb k = HnGom(g, new double[] { p.Min(q => q.X), p.Min(q => q.Y), p.Max(q => q.X), p.Max(q => q.Y) }, p[0].X * m, p[0].Y * m, HN_VOI);
            string a = HnDauVoi(p[0], p[p.Count - 1]), b = HnDauVoi(p[p.Count - 1], p[0]); HnXoa(g, null, HN_VOI, v => v == a || v == b);
            Dictionary<string, object> kq = HnVeVoi(k, p.Select(q => new double[] { q.X * m - k.Gx, q.Y * m - k.Gy }).ToList(), double.MaxValue, false); kq["op"] = "duong_voi"; g.KqDoc.Add(kq);
        }
        static string HnDauVoi(Point3d a, Point3d b) { return string.Format(CultureInfo.InvariantCulture, "{0:0.###},{1:0.###}|{2:0.###},{3:0.###}", a.X, a.Y, b.X, b.Y); }

        /// Vẽ một đường vòi; phần quá dai m là tia nước, nét đứt. Số ghi trên từng đoạn tròn 0,1 m, tổng là tổng các số ĐÃ GHI. tuMay: do hong_nuoc vẽ, gọi lại hong_nuoc thì thay.
        static Dictionary<string, object> HnVeVoi(HnMb k, List<double[]> p, double dai, bool tuMay)
        {
            GoiSpec g = k.G; ObjectId lop = DamBaoLayer(g.Db, g.Tr, HN_LOP_VOI, 5); LayerTableRecord lr = (LayerTableRecord)g.Tr.GetObject(lop, OpenMode.ForWrite); lr.IsPlottable = true;
            string dau = HnDauVoi(k.W(p[0][0], p[0][1]), k.W(p[p.Count - 1][0], p[p.Count - 1][1])); string[] kv = tuMay ? new string[] { HN_VOI, dau, HN_DAU, "1" } : new string[] { HN_VOI, dau };
            int cat = -1; double s = 0; p = new List<double[]>(p); // cat: chỉ số đỉnh hết vòi, bắt đầu tia nước
            for (int i = 0; i + 1 < p.Count; i++)
            {
                double l = TinhDoRoi.Cach(p[i], p[i + 1]); if (s + l > dai + 0.05) { double t = (dai - s) / l; if (t > 0.01) p.Insert(i + 1, new double[] { p[i][0] + (p[i + 1][0] - p[i][0]) * t, p[i][1] + (p[i + 1][1] - p[i][1]) * t }); cat = t > 0.01 ? i + 1 : i; break; }
                s += l;
            }
            Action<List<double[]>, bool> ve = (q, dut) => { if (q.Count < 2) return; Polyline pl = TaoPline(q.Select(x => k.W(x[0], x[1])).ToList(), false, lop); if (dut) { pl.LinetypeId = DamBaoNet(g, "DASHED"); } HnThem(k, pl, kv); };
            ve(cat < 0 ? p : p.Take(cat + 1).ToList(), false); if (cat >= 0) ve(p.Skip(cat).ToList(), true);
            double[] c = p[p.Count - 1]; Circle o = new Circle(k.W(c[0], c[1]), Vector3d.ZAxis, 0.15 / k.M); o.LayerId = lop; HnThem(k, o, kv);
            List<double> doan = new List<double>(); Func<double, string> so = x => x.ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ',');
            for (int i = 0; i + 1 < p.Count; i++)
            {
                double l = Math.Round(TinhDoRoi.Cach(p[i], p[i + 1]), 1, MidpointRounding.AwayFromZero); if (l < 0.05) continue; doan.Add(l);
                if (!HnChuDoan(k, p[i], p[i + 1], so(l) + (cat >= 0 && i >= cat ? " TIA NƯỚC ĐẶC" : ""), lop, false, kv)) HnChuDoan(k, p[i], p[i + 1], so(l), lop, false, kv);
            }
            double tong = Math.Round(doan.Sum(), 1); HnChuCanh(k, new BtKhoi { X = c[0], Y = c[1], Ux = 1, A = 0.15, B = 0.15 }, "L = " + (doan.Count > 1 ? string.Join(" + ", doan.Select(so)) + " = " : "") + so(tong) + " m", lop, kv);
            return new Dictionary<string, object> { { "tu", k.Ra(p[0][0], p[0][1]) }, { "den", k.Ra(c[0], c[1]) }, { "doan", doan }, { "tong", tong } };
        }
    }
}
