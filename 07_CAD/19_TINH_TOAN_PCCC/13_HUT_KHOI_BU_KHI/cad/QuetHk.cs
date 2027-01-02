// Phép tính 13 hút khói — đọc bản vẽ: vùng (bấm điểm, polyline kín), tên phòng, tim ống + miệng + quạt + nhãn sửa tay ⇒ ThoHk. C# 5.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;

namespace TKPCCC
{
    public partial class Lenh
    {
        const double TT_HK_MIENG_MAX = 2.0; // m, quy ước: polyline kín cạnh dài hơn thế không phải miệng hút
        const double TT_HK_KHOI_MAX = 5.0;  // m, quy ước: block to hơn thế (kể cả chữ kèm) là khung tên, Xref, cụm máy, không phải miệng hút

        /// Vùng đang chọn: đa giác WCS, đơn vị bản vẽ, ngược chiều kim đồng hồ. A: m², chưa trừ lỗ.
        class TT_VungHk
        {
            public List<Point2d> D; public double A;
            public bool Bam;                                            // nhận bằng cách bấm điểm, không phải polyline người dùng vẽ
            public List<TT_VungHk> Lo = new List<TT_VungHk>();
            public List<TT_VungHk> Manh = new List<TT_VungHk>();        // các đoạn đã gộp vào vùng này (TT_HkGop): bấm lại thì bỏ qua, không trừ
            public double Con() { double a = A; foreach (TT_VungHk l in Lo) a -= l.A; return a; }
        }

        // ---------- vùng ----------

        /// Polyline kín, vòng tròn ⇒ đa giác WCS; cung chia nhỏ. null = không kín.
        static List<Point2d> TT_HkDaGiac(Entity e)
        {
            Circle c = e as Circle;
            if (c != null) return DaGiacTron(c, 72);
            Polyline pl = e as Polyline;
            if (pl == null || !KinPl(pl)) return null;
            List<Point2d> d = new List<Point2d>();
            int n = pl.NumberOfVertices;
            for (int i = 0; i < n; i++)
            {
                Point3d p = pl.GetPoint3dAt(i); // không GetPoint2dAt: polyline vẽ lật có X đổi dấu
                d.Add(new Point2d(p.X, p.Y));
                if (pl.GetBulgeAt(i) == 0 || (i == n - 1 && !pl.Closed)) continue;
                for (int k = 1; k < 8; k++) { Point3d q = pl.GetPointAtParameter(i + k / 8.0); d.Add(new Point2d(q.X, q.Y)); }
            }
            if (d.Count > 3 && d[0].GetDistanceTo(d[d.Count - 1]) <= SaiSoKin(pl)) d.RemoveAt(d.Count - 1);
            return d;
        }

        /// 0 rời nhau (kể cả chung cạnh), 1 = a nằm trong b, 2 = b nằm trong a, 3 = chồng một phần.
        static int TT_HkQuanHe(TT_VungHk a, TT_VungHk b, double tol)
        {
            foreach (bool xuoi in new bool[] { true, false })
            {
                List<Point2d> x = xuoi ? a.D : b.D, y = xuoi ? b.D : a.D;
                bool trong = false, ngoai = false;
                for (int i = 0; i < x.Count; i++)
                {
                    Point2d p = x[i], q = x[(i + 1) % x.Count];
                    foreach (Point2d t in new Point2d[] { p, p + (q - p) * 0.5 })
                        if (CachVien(y, t) > tol) { if (TrongDaGiac(y, t)) trong = true; else ngoai = true; }
                    if (xuoi) for (int j = 0; j < y.Count; j++) if (TT_HkCat(p, q, y[j], y[(j + 1) % y.Count], tol)) return 3;
                }
                if (trong && ngoai) return 3;
            }
            if (a.A <= b.A && TrongDaGiac(b.D, DiemTrongMat(a.D))) return 1;
            return b.A < a.A && TrongDaGiac(a.D, DiemTrongMat(b.D)) ? 2 : 0;
        }

        /// Hai đoạn cắt nhau ở giữa thân cả hai (chạm đầu mút, trùng nhau thì không).
        static bool TT_HkCat(Point2d a, Point2d b, Point2d p, Point2d q, double tol)
        {
            Vector2d r = b - a, s = q - p, w = p - a;
            double cr = r.X * s.Y - r.Y * s.X, lr = r.Length, ls = s.Length;
            if (lr <= tol || ls <= tol || Math.Abs(cr) < 1e-9 * lr * ls) return false;
            double u = (w.X * s.Y - w.Y * s.X) / cr, z = (w.X * r.Y - w.Y * r.X) / cr;
            return u > tol / lr && u < 1 - tol / lr && z > tol / ls && z < 1 - tol / ls;
        }

        static bool TT_HkTrung(TT_VungHk a, TT_VungHk b)
        {
            return Math.Abs(a.A - b.A) <= 0.01 * Math.Max(a.A, b.A) && TrongDaGiac(a.D, DiemTrongMat(b.D)) && TrongDaGiac(b.D, DiemTrongMat(a.D));
        }

        /// Thêm một đa giác vào danh sách: vùng mới, lỗ của vùng đã có, hoặc bị từ chối; in ngay kết quả.
        static void TT_HkThemVung(Editor ed, List<TT_VungHk> ds, List<Point2d> d, double a, double m)
        {
            double tol = 0.005 / m;
            Action<string> noi = delegate(string s) { ed.WriteMessage("\n[TKPCCC] " + s); };
            if (d.Count < 3 || a <= 0) { noi("Bỏ một hình không có diện tích."); return; }
            if (TuCat(d, tol)) { noi("Không nhận: đường bao tự cắt nhau, vẽ lại đường bao rồi chọn."); return; }
            if (DienTichDaGiac(d) < 0) d.Reverse();
            TT_VungHk v = new TT_VungHk(); v.D = d; v.A = a;
            TT_VungHk cha = null;
            List<TT_VungHk> con = new List<TT_VungHk>();
            for (int i = 0; i < ds.Count; i++)
            {
                TT_VungHk c = ds[i];
                if (TT_HkTrung(v, c) || c.Manh.Exists(x => TT_HkTrung(v, x))) { noi("Vùng " + (i + 1) + " đã chọn rồi, bỏ qua."); return; }
                int qh = TT_HkQuanHe(v, c, tol);
                if (qh == 3) { noi("Không nhận: hình này chồng một phần lên Vùng " + (i + 1) + "."); return; }
                if (qh == 2) con.Add(c);
                if (qh != 1) continue;
                bool trongLo = false;
                foreach (TT_VungHk l in c.Lo)
                {
                    if (TT_HkTrung(v, l)) { noi("Đã trừ hình này khỏi Vùng " + (i + 1) + " rồi, bỏ qua."); return; }
                    int ql = TT_HkQuanHe(v, l, tol);
                    if (ql == 3) { noi("Không nhận: hình này chồng một phần lên chỗ đã trừ của Vùng " + (i + 1) + "."); return; }
                    if (ql == 1) trongLo = true;
                }
                if (!trongLo) cha = c; // nằm trong lỗ của vùng khác: là vùng riêng
            }
            if (cha != null)
            {
                cha.Lo.RemoveAll(delegate(TT_VungHk l) { return TT_HkQuanHe(v, l, tol) == 2; });
                cha.Lo.Add(v);
                noi("Trừ " + SoVn.Viet(a, 2) + " m² khỏi Vùng " + (ds.IndexOf(cha) + 1) + ", còn " + SoVn.Viet(cha.Con(), 2) + " m².");
                return;
            }
            foreach (TT_VungHk c in con) { ds.Remove(c); c.Lo.Clear(); v.Lo.Add(c); }
            ds.Add(v);
            noi("Vùng " + ds.Count + ": " + SoVn.Viet(v.Con(), 2) + " m²" + (con.Count > 0 ? ", đã trừ " + con.Count + " vùng chọn trước nằm trong nó" : "") + ".");
        }

        const double TT_HK_LIEN_M = 0.6;                                // chỗ giáp nhau ngắn nhất được coi là thông, m

        /// Chỗ hai vùng bấm điểm (a, b ngược chiều kim đồng hồ) giáp nhau trên đường cắt hành lang vòng do bộ nhận vùng tự kẻ (DsCat): ở đó không có tường,
        /// không có cửa. Trả dải nối, ăn vào mỗi bên 10 mm (phải dài hơn dung sai nối cạnh 2 mm của MatRegion).
        static List<List<Point2d>> TT_HkChoThong(NenKhoi n, List<Point2d> a, List<Point2d> b)
        {
            double le = 0.01 / n.M;
            List<List<Point2d>> kq = new List<List<Point2d>>();
            for (int i = 0; i < a.Count; i++)
            {
                Point2d o = a[i];
                Vector2d u = a[(i + 1) % a.Count] - o;
                double dai = u.Length;
                if (dai * n.M < TT_HK_LIEN_M) continue;
                u = u / dai;
                Vector2d v = new Vector2d(u.Y, -u.X) * le;
                for (int j = 0; j < b.Count; j++)
                {
                    Vector2d p = b[j] - o, q = b[(j + 1) % b.Count] - o;
                    double t1 = Math.Max(0, q.DotProduct(u)), t2 = Math.Min(dai, p.DotProduct(u));
                    if ((t2 - t1) * n.M < TT_HK_LIEN_M || Math.Abs(p.DotProduct(v)) > le * le || Math.Abs(q.DotProduct(v)) > le * le) continue;
                    Point2d g = o + u * ((t1 + t2) / 2);
                    if (!n.DsCat.Any(c => CachDoan(c, g) <= le)) continue;
                    // Đường cắt xiên: góc dải lòi khỏi tường tạo cạnh ngắn hơn sai số ghép, phép hợp hỏng ⇒ lùi góc đó dọc cạnh cho tới khi nằm trong mảnh của nó
                    Func<List<Point2d>, double, int, Vector2d, Point2d> goc = delegate(List<Point2d> manh, double t, int huong, Vector2d ra)
                    {
                        for (int k = 0; k <= 20; k++)
                        {
                            Point2d c = o + u * (t + huong * k * le / 2) + ra;
                            if (TrongDaGiac(manh, c) || CachVien(manh, c) <= le / 1000) return c;
                        }
                        return o + u * t + ra;
                    };
                    kq.Add(new List<Point2d> { goc(a, t1, 1, -v), goc(b, t1, 1, v), goc(b, t2, -1, v), goc(a, t2, -1, -v) });
                }
            }
            return kq;
        }

        /// MatRegion nối lỗ vào viền bằng một khe đi về: trả các lỗ, v còn lại viền ngoài.
        static List<List<Point2d>> TT_HkTachLo(List<Point2d> v)
        {
            List<List<Point2d>> kq = new List<List<Point2d>>();
            for (int bo = 5; bo < v.Count; bo++)                        // khe ngắn trước: lỗ sau có thể nối vào lỗ trước
                for (int i = 0; i + bo < v.Count; i++)
                    if (v[i].IsEqualTo(v[i + bo]) && v[i + 1].IsEqualTo(v[i + bo - 1]))
                    {
                        kq.Add(v.GetRange(i + 1, bo - 2));
                        v.RemoveRange(i + 1, bo);
                        bo = 4; break;
                    }
            return kq;
        }

        /// Mảnh v nằm trong một lỗ của c và thông với c ở cạnh lỗ (nhánh vào giữa hành lang vòng) ⇒ các lỗ còn lại sau khi nhập v; không phải ⇒ null.
        static List<TT_VungHk> TT_HkLapLo(NenKhoi n, TT_VungHk c, TT_VungHk v, double tol)
        {
            foreach (TT_VungHk l in c.Lo)
            {
                List<Point2d> nguoc = new List<Point2d>(l.D); nguoc.Reverse(); // ruột hành lang ở ngoài lỗ
                List<List<Point2d>> bot = TT_HkChoThong(n, nguoc, v.D), con = new List<List<Point2d>> { l.D };
                if (bot.Count == 0) continue;
                bot.Add(v.D);
                foreach (List<Point2d> x in bot)
                {
                    List<List<Point2d>> moi = new List<List<Point2d>>();
                    foreach (List<Point2d> d in con)
                    {
                        List<List<Point2d>> h = BoolVung(d, x, BooleanOperationType.BoolSubtract, tol, new HashSet<List<Point2d>>());
                        if (h == null) return null;
                        moi.AddRange(h);
                    }
                    con = moi;
                }
                List<TT_VungHk> kq = c.Lo.FindAll(delegate(TT_VungHk x) { return x != l; });
                kq.AddRange(v.Lo);
                foreach (List<Point2d> d in con)
                {
                    TT_VungHk x = TT_HkVungMoi(BoThangHang(d, tol), n.M);
                    if (x.A > 0.05) kq.Add(x);                          // m²: nhỏ hơn là vụn do hai cạnh lệch vài mm
                }
                return kq;
            }
            return null;
        }

        /// Vùng vừa bấm (cuối ds) là mảnh khác của cùng một hành lang vòng ⇒ nhập vào vùng bấm trước. Bộ nhận vùng cắt hành lang vòng thành nhiều mảnh để rải
        /// đầu báo; để riêng thì mỗi mảnh ra một Q, cộng lại gấp mấy lần. ed null: lượt tự động, không ai bấm chỗ nào.
        static void TT_HkGop(Editor ed, List<TT_VungHk> ds, NenKhoi n)
        {
            double tol = 0.002 / n.M;
            TT_VungHk v = ds[ds.Count - 1];
            v.Bam = true;
            for (int i = ds.Count - 2; i >= 0; i--)
            {
                TT_VungHk c = ds[i];
                List<List<Point2d>> thong = c.Bam ? TT_HkChoThong(n, c.D, v.D) : new List<List<Point2d>>();
                TT_VungHk g = new TT_VungHk(); g.Bam = true;
                g.Manh.AddRange(c.Manh); g.Manh.AddRange(v.Manh); g.Manh.Add(c); g.Manh.Add(v);
                if (thong.Count == 0)
                {
                    TT_VungHk vo = c; List<TT_VungHk> lo = c.Bam ? TT_HkLapLo(n, c, v, tol) : null;
                    if (lo == null && c.Bam) { vo = v; lo = TT_HkLapLo(n, v, c, tol); }
                    if (lo == null) continue;
                    g.D = vo.D; g.A = vo.A; g.Lo = lo;
                }
                else
                {
                    thong.Add(v.D);
                    List<Point2d> vien = c.D;
                    foreach (List<Point2d> x in thong)
                    {
                        List<List<Point2d>> h = BoolVung(vien, x, BooleanOperationType.BoolUnite, tol, new HashSet<List<Point2d>>());
                        vien = h == null || h.Count != 1 ? null : h[0];
                        if (vien == null) break;
                    }
                    if (vien == null) continue;
                    g.Lo.AddRange(c.Lo); g.Lo.AddRange(v.Lo);
                    foreach (List<Point2d> x in TT_HkTachLo(vien))
                    {
                        TT_VungHk l = new TT_VungHk();
                        l.D = BoThangHang(x, tol);
                        if (DienTichDaGiac(l.D) < 0) l.D.Reverse();
                        l.A = DienTichDaGiac(l.D) * n.M * n.M;
                        g.Lo.Add(l);
                    }
                    g.D = BoThangHang(vien, tol); g.A = DienTichDaGiac(g.D) * n.M * n.M;
                }
                ds[i] = g; ds.Remove(v); v = g;
                if (ed != null) ed.WriteMessage("\n[TKPCCC] Hai chỗ bấm là hai đoạn của một hành lang: gộp thành Vùng " + (i + 1) + ", " + SoVn.Viet(g.Con(), 2) + " m². Có màn ngăn khói ở giữa thì vẽ polyline kín cho từng phần rồi gõ C để chọn.");
            }
        }

        // ---------- tên phòng ----------

        /// Chú thích trên mặt bằng, không phải tên phòng.
        static readonly Regex TT_HK_CHU_THICH = new Regex(@"^(TI LE|CUA(?! HANG)|TUONG|VACH|MAN NGAN|TRAN|LAN CAN|CHI TIET|MAT (CAT|BANG|DUNG)|GHI CHU|XEM|DOC(?! SACH|.*\bHAM\b)|HUONG|VI TRI(?! (DE|DO|DAU|GIU) (XE|O[ -]?TO))|ONG)\b");
        static readonly Regex TT_HK_TEN_UU_TIEN = new Regex(@"\b(PHONG(?! CHAY)|HAM|GARA|KHO|HANH LANG|SANH)\b");

        static readonly Regex TT_HK_TCVN3 = PhanLoaiHk.TCVN3;

        /// Tên từng vùng theo chữ (cả thuộc tính block) nằm trong vùng: ưu tiên chữ có PHÒNG, HẦM, GARA..., rồi chữ cao nhất; không có ⇒ "Vùng 1". khac: nhận thêm mọi chữ trong từng vùng có thể dẫn tới yêu cầu hút khói.
        static string[] TT_HkTenPhong(Database db, Transaction tr, List<TT_VungHk> ds, double m, List<string>[] khac = null)
        {
            string[] ten = new string[ds.Count];
            double[] diem = new double[ds.Count];
            List<ObjectId> ids = new List<ObjectId>();
            int dem = 0;
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                if (++dem % 500 == 0) KiemEsc();
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                BlockReference br = e as BlockReference;
                if (e is DBText || e is MText) ids.Add(id);
                else if (br != null && !(br is Table)) foreach (ObjectId a in br.AttributeCollection) ids.Add(a);
            }
            foreach (ObjectId id in ids)
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                DBText t = e as DBText; MText mt = e as MText;
                if (e == null || (t == null && mt == null) || !e.Visible || CaiDat.LopPlugin(e.Layer)) continue;
                AttributeReference ar = e as AttributeReference;
                if (ar != null && ar.Invisible) continue;
                string chu = Regex.Replace(t != null ? t.TextString : mt.Text, "%%[uUoO]", "").Trim().Split('\r', '\n')[0];
                chu = Regex.Replace(chu, @"\s*\(?\s*\bS\s*[=:].*$", "").Trim(); // "KHO (S = 3 m²)" ⇒ "KHO"
                if (!TT_HK_TCVN3.IsMatch(chu)) chu = BoVni(chu);
                string kd = ChuVn.BoDau(chu).ToUpperInvariant();
                int r, c;
                if (Regex.Matches(kd, "[A-Z]").Count < 3 || Hk.DocCo(chu, out r, out c) || Regex.IsMatch(kd, @"M3/H|\bPA\b") || TT_HK_CHU_THICH.IsMatch(kd)) continue;
                LayerTableRecord lop = (LayerTableRecord)tr.GetObject(e.LayerId, OpenMode.ForRead);
                if (lop.IsOff || lop.IsFrozen) continue;
                Point3d p = t != null ? t.Position : mt.Location;
                double h = (t != null ? t.Height : mt.TextHeight) + (TT_HK_TEN_UU_TIEN.IsMatch(kd) ? 1e9 : 0);
                bool xet = khac != null && PhanLoaiHk.DangXet(chu);
                Point2d? tam = null; // dàn chữ chậm: chỉ khi điểm chèn gần vùng
                for (int i = 0; i < ds.Count; i++)
                {
                    if (h <= diem[i] && !xet || !TT_HkGan(ds[i].D, p, 5 / m)) continue;
                    if (tam == null) try { tam = TamO(HopChu(e)); } catch (System.Exception) { tam = new Point2d(p.X, p.Y); }
                    if (!TrongDaGiac(ds[i].D, tam.Value) || ds[i].Lo.Exists(delegate(TT_VungHk l) { return TrongDaGiac(l.D, tam.Value); })) continue;
                    if (xet && !khac[i].Contains(chu)) khac[i].Add(chu);
                    if (h > diem[i]) { diem[i] = h; ten[i] = chu; }
                }
            }
            for (int i = 0; i < ten.Length; i++) if (ten[i] == null) ten[i] = "Vùng " + (i + 1);
            return ten;
        }

        /// p nằm trong hộp bao của đa giác nới thêm noi.
        static bool TT_HkGan(List<Point2d> d, Point3d p, double noi)
        {
            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            foreach (Point2d q in d) { x0 = Math.Min(x0, q.X); y0 = Math.Min(y0, q.Y); x1 = Math.Max(x1, q.X); y1 = Math.Max(y1, q.Y); }
            return p.X >= x0 - noi && p.X <= x1 + noi && p.Y >= y0 - noi && p.Y <= y1 + noi;
        }

        // ---------- tuyến ----------

        static string TT_HkXd(Dictionary<string, string> xd, string khoa) { string v; return xd.TryGetValue(khoa, out v) ? v : ""; }

        /// Block là thiết bị của plugin (đầu báo, đầu phun...): layer PCCC_ không phải của phép tính này, hoặc có mã vật tư.
        static bool TT_HkThietBi(Transaction tr, BlockReference br)
        {
            if (CaiDat.LopPlugin(br.Layer) && !br.Layer.StartsWith("PCCC_TT_HK_", StringComparison.OrdinalIgnoreCase)) return true;
            foreach (ObjectId id in br.AttributeCollection)
            {
                AttributeReference a = tr.GetObject(id, OpenMode.ForRead) as AttributeReference;
                if (a != null && a.Tag.ToUpperInvariant() == TAG_MA && a.TextString.Trim() != "") return true;
            }
            return false;
        }

        /// Loại đối tượng người dùng quét chọn: "tuyen" (nét hở), "mieng" (khung kín nhỏ, block), "" = không nhận.
        static string TT_HkLoai(Transaction tr, Entity e, Dictionary<string, string> xd, double m)
        {
            if (xd.ContainsKey("hkphu") || (xd.ContainsKey("sodo") && TT_HkXd(xd, "sodo") != "hutkhoi")) return "";
            string hk = TT_HkXd(xd, "hk");
            if (hk == "quat") return "";
            if (hk == "mieng" && xd.ContainsKey("khoi")) return hk;     // miệng của plugin, kể cả đang mang block người dùng thay
            if (e is Line || e is Arc) return "tuyen";
            Polyline pl = e as Polyline;
            if (pl != null)
            {
                if (!KinPl(pl)) return "tuyen";
                double dai = 0;
                for (int i = 0; i < pl.NumberOfVertices; i++) dai = Math.Max(dai, pl.GetPoint3dAt(i).DistanceTo(pl.GetPoint3dAt((i + 1) % pl.NumberOfVertices)));
                return hk != "" ? hk : dai * m <= TT_HK_MIENG_MAX + 1e-6 ? "mieng" : "";
            }
            BlockReference br = e as BlockReference;
            if (br == null || br is Table || TT_HkThietBi(tr, br)) return "";
            string tenBlock = TenBlock(br, tr);
            if (tenBlock != "HK_MIENG" && Array.IndexOf(TT_HK_VAI_TRO, tenBlock) >= 0) return ""; // ống, phụ kiện người dùng tự chèn
            foreach (KeyValuePair<string, string> a in TT_HkAnhXa()) if (a.Key != "HK_MIENG" && a.Value == tenBlock) return "";
            if (Regex.IsMatch(ChuVn.BoDau(tenBlock), "QUAT|FAN|VAN|MFD|OBD|DAMPER", RegexOptions.IgnoreCase)) return "";
            try { Extents3d x = br.GeometricExtents; return Math.Max(x.MaxPoint.X - x.MinPoint.X, x.MaxPoint.Y - x.MinPoint.Y) * m <= TT_HK_KHOI_MAX ? "mieng" : ""; }
            catch (System.Exception) { return ""; } // block rỗng
        }

        /// Đỉnh tim ống {x, y, bulge}, m WCS; kiểu đối tượng khác ⇒ null.
        static List<double[]> TT_HkDinh(Entity e, double m)
        {
            List<double[]> d = new List<double[]>();
            Line l = e as Line; Arc a = e as Arc; Polyline pl = e as Polyline;
            if (l != null || a != null)
            {
                Point3d p = l != null ? l.StartPoint : a.StartPoint, q = l != null ? l.EndPoint : a.EndPoint;
                d.Add(new double[] { p.X * m, p.Y * m, l != null ? 0 : Math.Tan(a.TotalAngle / 4) * (a.Normal.Z < 0 ? -1 : 1) });
                d.Add(new double[] { q.X * m, q.Y * m, 0 });
                return d;
            }
            if (pl == null) return null;
            for (int i = 0; i < pl.NumberOfVertices; i++)
            {
                Point3d p = pl.GetPoint3dAt(i);
                d.Add(new double[] { p.X * m, p.Y * m, pl.GetBulgeAt(i) * (pl.Normal.Z < 0 ? -1 : 1) });
            }
            if (pl.Closed) d.Add(new double[] { d[0][0], d[0][1], 0 });
            return d;
        }

        /// Tâm hộp theo cạnh dài nhất và hai cạnh hộp (m, WCS) của khung miệng hút.
        static void TT_HkHop(Polyline pl, double m, out double x, out double y, out double rong, out double cao)
        {
            int n = pl.NumberOfVertices;
            Vector3d u = Vector3d.XAxis; double dai = 0;
            for (int i = 0; i < n; i++)
            {
                Vector3d v = pl.GetPoint3dAt((i + 1) % n) - pl.GetPoint3dAt(i);
                if (v.Length > dai + 1e-9) { dai = v.Length; u = v / v.Length; }
            }
            double a0 = double.MaxValue, a1 = double.MinValue, b0 = double.MaxValue, b1 = double.MinValue;
            for (int i = 0; i < n; i++)
            {
                Point3d p = pl.GetPoint3dAt(i);
                double a = p.X * u.X + p.Y * u.Y, b = p.Y * u.X - p.X * u.Y;
                a0 = Math.Min(a0, a); a1 = Math.Max(a1, a); b0 = Math.Min(b0, b); b1 = Math.Max(b1, b);
            }
            double ta = (a0 + a1) / 2, tb = (b0 + b1) / 2;
            x = (ta * u.X - tb * u.Y) * m; y = (ta * u.Y + tb * u.X) * m; rong = (a1 - a0) * m; cao = (b1 - b0) * m;
        }

        static double[] TT_HkTam(Entity e, double m)
        {
            Circle c = e as Circle;
            if (c != null) return new double[] { c.Center.X * m, c.Center.Y * m };
            try { Extents3d x = e.GeometricExtents; return new double[] { (x.MinPoint.X + x.MaxPoint.X) / 2 * m, (x.MinPoint.Y + x.MaxPoint.Y) / 2 * m }; }
            catch (System.Exception) { return null; } // block rỗng: không có hộp bao
        }

        /// Nhãn cỡ ống của máy mà người dùng đã sửa chữ, hoặc lần trước đã nhận là sửa tay. docDuoc = false: chữ mới không phải cỡ ống.
        static bool TT_HkNhanTay(Entity e, Dictionary<string, string> xd, out int rong, out int cao, out bool docDuoc)
        {
            rong = cao = 0; docDuoc = true;
            DBText t = e as DBText; MText mt = e as MText;
            if (!xd.ContainsKey("co") || (t == null && mt == null)) return false;
            docDuoc = Hk.DocCo(t != null ? t.TextString : mt.Text, out rong, out cao);
            return docDuoc && (TT_HkXd(xd, "tay") == "1" || Hk.VietCo(rong, cao) != TT_HkXd(xd, "co"));
        }

        /// Chỗ DUY NHẤT đổi đối tượng bản vẽ thành hình thô: chỉ đọc đối tượng mang dấu của hệ đang mở. Chưa có gốc cục bộ thì đặt luôn. Lưu ý ghi vào phiên.
        static ThoHk TT_HkDoc(Database db, Transaction tr)
        {
            double m = HeSoMet(db);
            string ten = PhienHutKhoi.TenHe();
            int rM, cM; Hk.DocCo(Hk.Chu(PhienHutKhoi.DamBaoThamSo(), "HK_MIENG"), out rM, out cM);
            ThoHk tho = new ThoHk { He = ten };
            int dem = 0, soQuat = 0, khac = 0;
            Dictionary<string, List<NhanHk>> nhanGiu = new Dictionary<string, List<NhanHk>>(); HashSet<string> nhanMoi = new HashSet<string>(); Dictionary<string, NhanHk> khucMoi = new Dictionary<string, NhanHk>(); List<KeyValuePair<string, NhanHk>> khuc = new List<KeyValuePair<string, NhanHk>>(); Dictionary<string, NhanHk> ongTay = new Dictionary<string, NhanHk>(); // theo đoạn: các nhãn tay=1 chữ không đổi; đoạn có nhãn vừa sửa; khúc có nhãn in vừa sửa; "khúc|đoạn" và tim của mọi nhãn; HK_ONG vừa kéo
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                if (++dem % 500 == 0) KiemEsc();
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null) continue;
                Dictionary<string, string> xd = TT_DocXData(e);
                if (TT_HkXd(xd, "hkphu") == ten)
                {
                    int r, c; bool docDuoc;
                    bool tay = TT_HkNhanTay(e, xd, out r, out c, out docDuoc);
                    DBText t = e as DBText; MText mt = e as MText;
                    if (tay || xd.ContainsKey("khuc") && (t != null || mt != null))
                    {
                        double[] p = TT_HkTam(e, m);
                        if (p == null) continue;
                        NhanHk n = new NhanHk(); n.X = p[0]; n.Y = p[1]; n.Goc = t != null ? t.Rotation : mt.Rotation; n.Rong = r; n.Cao = c;
                        string[] tim = TT_HkXd(xd, "tim").Split(';'); double doc, ngang; // nhãn cũ không có khoá này
                        if (tim.Length == 2 && double.TryParse(tim[0], NumberStyles.Float, CultureInfo.InvariantCulture, out doc) && double.TryParse(tim[1], NumberStyles.Float, CultureInfo.InvariantCulture, out ngang))
                        {
                            n.X += doc * Math.Cos(n.Goc) - ngang * Math.Sin(n.Goc);
                            n.Y += doc * Math.Sin(n.Goc) + ngang * Math.Cos(n.Goc);
                        }
                        double lech; if (double.TryParse(TT_HkXd(xd, "lech"), NumberStyles.Float, CultureInfo.InvariantCulture, out lech)) n.Goc += lech;
                        string doan = TT_HkXd(xd, "nut"), kh = TT_HkXd(xd, "khuc");
                        if (kh != "") khuc.Add(new KeyValuePair<string, NhanHk>(kh + "|" + doan, n));
                        if (tay) tho.Nhan.Add(n);
                        if (tay && Hk.VietCo(r, c) != TT_HkXd(xd, "co")) { nhanMoi.Add(doan); if (kh != "" && e.Layer.Equals(Hk.LOP_NHAN, StringComparison.OrdinalIgnoreCase)) khucMoi[kh] = n; }
                        else if (!tay) { }
                        else if (nhanGiu.ContainsKey(doan)) nhanGiu[doan].Add(n); else nhanGiu[doan] = new List<NhanHk> { n };
                    }
                    if (!docDuoc) PhienHutKhoi.LuuY.Add("Nhãn \"" + (e is DBText ? ((DBText)e).TextString : ((MText)e).Text) + "\" không đọc được cỡ ống (gõ dạng 400x200): máy chọn lại cỡ đoạn đó.");
                    NhanHk o = TT_HkOngTay(e, xd, m);
                    if (o != null && (o.Rong < 100 || o.Rong > 5000)) PhienHutKhoi.LuuY.Add("Ống kéo rộng " + o.Rong + " mm: ngoài khoảng 100 tới 5000 mm, máy giữ cỡ cũ.");
                    else if (o != null) ongTay[TT_HkXd(xd, "nut")] = o;
                    continue;
                }
                string hk = TT_HkXd(xd, "hk");
                if (hk == "" || TT_HkXd(xd, "hkten") != ten) continue;
                if (hk == "tuyen")
                {
                    List<double[]> d = TT_HkDinh(e, m);
                    if (d == null) khac++; else tho.Ong.Add(DungTuyenHk.DuoiCung(d));
                }
                else if (hk == "quat") { double[] q = TT_HkTamKhoi(tr, e, xd, m); if (q != null) { soQuat++; if (tho.Quat == null) { tho.Quat = q; tho.Truc = e is BlockReference && TT_HkThamSo((BlockReference)e, "Kieu", "", p => Convert.ToString(p.Value)) == "Truc dung"; } } }
                else if (hk == "mieng")
                {
                    MiengHk g = new MiengHk();
                    Polyline pl = e as Polyline;
                    if (pl != null)
                    {
                        double rong, cao;
                        TT_HkHop(pl, m, out g.X, out g.Y, out rong, out cao);
                        g.Rong = (int)Math.Round(rong * 100) * 10; g.Cao = (int)Math.Round(cao * 100) * 10;
                    }
                    else
                    {
                        double[] q = TT_HkTamKhoi(tr, e, xd, m);
                        if (q == null) { khac++; continue; }
                        g.X = q[0]; g.Y = q[1]; g.Rong = rM; g.Cao = cM;
                        BlockReference br = e as BlockReference; int r, c;
                        if (br != null && (xd.ContainsKey("khoi") || TenBlock(br, tr) == "HK_MIENG") && TT_HkCoKhoi(br, xd, m, out r, out c)) { g.Rong = r; g.Cao = c; }
                    }
                    tho.Mieng.Add(g);
                }
            }
            foreach (KeyValuePair<string, NhanHk> o in khuc)            // sửa nhãn in là đổi cả khúc thẳng cùng cỡ; muốn đổi một đoạn thì sửa nhãn ở layer không in hoặc kéo ống
            {
                string[] k = o.Key.Split('|'); NhanHk n;
                if (!khucMoi.TryGetValue(k[0], out n) || nhanMoi.Contains(k[1]) || ongTay.ContainsKey(k[1])) continue;
                nhanMoi.Add(k[1]);
                tho.Nhan.Add(new NhanHk { X = o.Value.X, Y = o.Value.Y, Goc = o.Value.Goc, Rong = n.Rong, Cao = n.Cao });
            }
            foreach (KeyValuePair<string, List<NhanHk>> o in nhanGiu)
                if (ongTay.ContainsKey(o.Key) || nhanMoi.Contains(o.Key)) tho.Nhan.RemoveAll(o.Value.Contains); // lần sửa sau thắng cỡ sửa tay lần trước; đoạn dài có nhiều nhãn, sửa một là đủ
            tho.Nhan.AddRange(ongTay.Values);
            if (soQuat > 1) PhienHutKhoi.LuuY.Add("Bản vẽ có " + soQuat + " quạt của " + ten + ": đang dùng một, xoá bớt cái thừa rồi quét lại.");
            if (khac > 0) PhienHutKhoi.LuuY.Add(khac + " đối tượng của tuyến không đọc được hình: vẽ lại bằng Line hoặc Polyline.");
            if (PhienHutKhoi.Goc == null)
            {
                double[] g = tho.Quat != null ? tho.Quat : tho.Ong.Count > 0 && tho.Ong[0].Count > 0 ? tho.Ong[0][0] : tho.Mieng.Count > 0 ? new double[] { tho.Mieng[0].X, tho.Mieng[0].Y } : null;
                if (g == null) return tho; // không có gì để đọc
                PhienHutKhoi.Goc = new double[] { g[0], g[1] };
            }
            double gx = PhienHutKhoi.Goc[0], gy = PhienHutKhoi.Goc[1];
            foreach (List<double[]> o in tho.Ong) for (int i = 0; i < o.Count; i++) o[i] = new double[] { o[i][0] - gx, o[i][1] - gy };
            foreach (MiengHk g in tho.Mieng) { g.X -= gx; g.Y -= gy; }
            foreach (NhanHk n in tho.Nhan) { n.X -= gx; n.Y -= gy; }
            if (tho.Quat != null) tho.Quat = new double[] { tho.Quat[0] - gx, tho.Quat[1] - gy };
            return tho;
        }
    }
}
