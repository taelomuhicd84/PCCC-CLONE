// Nền chung của phép tính 14, 17, 18 — dọn bản vẽ trước khi nhận vùng: tạm ẩn nét, chữ không phải công trình, đưa tên phòng trong block kiến trúc ra ngoài; xong trả lại như cũ. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.AmThanh;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC
{
    public partial class Lenh
    {
        // Quy ước nhận nền kiến trúc trong block: chứa ít nhất nửa số nét, trùm ít nhất PHU số nét rời; block rời từ KHOI m là khối công trình (lõi thang...), nhỏ hơn là ký hiệu; tường hai nét cách nhau DAY_MIN..DAY_MAX m
        const double TT_MP_PHU = 0.8, TT_MP_KHOI = 2, TT_MP_DAY_MIN = 0.05, TT_MP_DAY_MAX = 0.45;
        static readonly Regex TT_MP_LOP = new Regex(@"TUONG|WALL|(?<![A-Z])(COT|COLUMN|VACH|CUA|DOOR)(?![A-Z])"); // layer công trình theo tên, đã bỏ dấu
        static readonly Regex TT_MP_CHU_DAY = new Regex(@"\b(ZONE|LOOP) ?\d*\b|\dC? ?[xX] ?\d|MM2|mm2|mm²|^\s*L ?\d|\d ?P[aA]\b"); // ghi dây, zone, áp suất: không phải tên phòng
        static readonly Regex TT_MP_TEN_KT = new Regex(@"^P\s?\.\s?[A-Z]|\b(THANG|DEM|WC|VE SINH)\b");

        /// TT_MpMatBang trên bản vẽ đã dọn. Lỗi giữa chừng thì cả giao dịch bỏ, bản vẽ như trước.
        static MatBangMp TT_MpTang(Document doc, TT_TangHk t, double m, List<string> luuY)
        {
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                int bo;
                Action tra = TT_MpDon(doc.Database, tr, t.H, m, out bo);
                MatBangMp mb = TT_MpMatBang(doc, t, m, luuY);
                tra();
                tr.Commit();
                if (bo > 0)
                {
                    string s = (t.Ten == "" ? "" : t.Ten + ": ") + "kiến trúc nằm trong block nên " + bo + " nét, ký hiệu, chữ vẽ rời đè lên (tuyến thoát nạn, dây, ống, thiết bị) không tính là tường. Tường vẽ thêm bên ngoài block thì vẽ hai nét trên layer có chữ TUONG rồi quét lại.";
                    mb.LuuY.Add(s); luuY.Add(s);
                }
                return mb;
            }
        }

        static bool TT_MpLaTen(string s)
        {
            string kd = ChuVn.BoDau(s).ToUpperInvariant();
            if (s.Length > 60 || TT_MP_CHU_DAY.IsMatch(s) || TT_HK_CHU_THICH.IsMatch(kd)) return false;
            return PhanLoaiHk.Nhom(s) != NhomHk.ChuaRo || PhienAmThanh.LoaiTheoTen(s).Ma != "KHAC" || TT_HK_TEN_UU_TIEN.IsMatch(kd) || TT_MP_TEN_KT.IsMatch(kd);
        }

        /// Ẩn thứ không phải công trình trong khung h (WCS), chép tên phòng nằm trong block ra model space vì TT_HkTenPhong chỉ đọc chữ rời. Trả hàm trả lại bản vẽ như cũ; bo = số đối tượng rời đã ẩn vì kiến trúc nằm trong block.
        static Action TT_MpDon(Database db, Transaction tr, double[] h, double m, out int bo)
        {
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForWrite);
            List<Entity> tat = new List<Entity>(), roi = new List<Entity>(); List<DBText> tam = new List<DBText>();
            Dictionary<Entity, double[]> hop = new Dictionary<Entity, double[]>(); Dictionary<ObjectId, int> dem = new Dictionary<ObjectId, int>();
            Action<Entity> an = e => { tr.GetObject(e.ObjectId, OpenMode.ForWrite, false, true); e.Visible = false; tat.Add(e); };
            foreach (ObjectId id in ms)
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null || !e.Visible || e is Dimension || e is Leader || e is Table || e.Layer.StartsWith("PCCC_", StringComparison.OrdinalIgnoreCase) || !GiaoHop(e, h)) continue;
                hop[e] = HopWcs(e.GeometricExtents, Matrix3d.Identity); roi.Add(e);
            }
            Func<Entity, string> chu = e => { DBText t = e as DBText; MText mt = e as MText; return t != null ? t.TextString : mt != null ? mt.Text : null; };
            Func<double[], double> dt = x => (x[2] - x[0]) * (x[3] - x[1]) * m * m;
            Func<Entity, int> net = e => { BlockReference b = e as BlockReference; return b != null ? TT_MpDemNet(tr, b.BlockTableRecord, dem, 0) : e is Curve ? 1 : 0; };
            BlockReference nen = roi.OfType<BlockReference>().OrderByDescending(b => net(b)).FirstOrDefault();
            bo = 0;
            if (nen != null)
            {
                double[] x = hop[nen]; double noi = 1 / m; x = new double[] { x[0] - noi, x[1] - noi, x[2] + noi, x[3] + noi };
                List<Entity> khac = roi.FindAll(e => e != nen && !(e is BlockReference && dt(hop[e]) >= 0.25 * dt(hop[nen]))); // xref kết cấu, xref kiến trúc chồng nhau: đều là nền
                Predicate<Entity> trong = e => TT_HkTrong(x, new Point2d((hop[e][0] + hop[e][2]) / 2, (hop[e][1] + hop[e][3]) / 2));
                List<Entity> cong = khac.FindAll(e => e is Curve);
                if (dt(hop[nen]) >= 30 && 2 * net(nen) >= khac.Sum(net) && cong.Count(e => trong(e)) >= TT_MP_PHU * cong.Count)
                {
                    HashSet<Entity> tuong = TT_MpTuongRoi(tr, khac, hop, m, nen);
                    foreach (Entity e in khac)
                    {
                        string s = chu(e);
                        if (!trong(e) || tuong.Contains(e) || s != null && (TT_MpLaTen(s.Split('\r', '\n')[0].Trim()) || !double.IsNaN(SoTang(s)))) continue;
                        an(e); bo++;
                    }
                }
            }
            foreach (Entity e in roi) if (chu(e) != null && e.Visible && TT_MP_CHU_DAY.IsMatch(chu(e))) an(e);
            NenKhoi n = new NenKhoi { Db = db, Tr = tr, M = m, Khung = h };
            foreach (BlockReference b in roi.OfType<BlockReference>().Where(b => b.Visible && Math.Max(hop[b][2] - hop[b][0], hop[b][3] - hop[b][1]) * m > 3.5))
                DocKhoi(n, (BlockTableRecord)tr.GetObject(b.BlockTableRecord, OpenMode.ForRead), b.BlockTransform, b.Layer, 1);
            foreach (KeyValuePair<Point2d, string> c in n.Chu)
            {
                string s = c.Value.Split('\r', '\n')[0].Trim();
                if (!TT_MpLaTen(s)) continue;
                DBText t = new DBText { TextString = s, Height = 0.3 / m, Justify = AttachmentPoint.MiddleCenter, AlignmentPoint = new Point3d(c.Key.X, c.Key.Y, 0) };
                t.SetDatabaseDefaults(db); t.Layer = "0"; ms.AppendEntity(t); tr.AddNewlyCreatedDBObject(t, true); t.AdjustAlignment(db); tam.Add(t);
            }
            return delegate { foreach (DBText t in tam) t.Erase(); foreach (Entity e in tat) e.Visible = true; };
        }

        /// Số đoạn thẳng, cung trong block, kể cả block con.
        static int TT_MpDemNet(Transaction tr, ObjectId id, Dictionary<ObjectId, int> nho, int sau)
        {
            int n; if (sau > SAU_TOI_DA || nho.TryGetValue(id, out n)) return sau > SAU_TOI_DA ? 0 : nho[id];
            n = 0;
            foreach (ObjectId i in (BlockTableRecord)tr.GetObject(id, OpenMode.ForRead))
            {
                if ((++demKiem & 511) == 0) KiemEsc();
                DBObject o = tr.GetObject(i, OpenMode.ForRead); BlockReference b = o as BlockReference; Polyline p = o as Polyline;
                n += b != null ? TT_MpDemNet(tr, b.BlockTableRecord, nho, sau + 1) : p != null ? p.NumberOfVertices - 1 : o is Curve ? 1 : 0;
            }
            return nho[id] = n;
        }

        /// Trong các đối tượng vẽ rời, cái nào là công trình: khối từ 2 m có nét trên layer công trình, block cửa; trên layer công trình thì hình kín, hatch, nét có nét song song (vẽ rời hay trong block nền) cách đúng bề dày tường.
        /// Tên layer một mình không đủ: người vẽ hay đặt tuyến thoát nạn, mũi tên lên chính layer tường.
        static HashSet<Entity> TT_MpTuongRoi(Transaction tr, List<Entity> ds, Dictionary<Entity, double[]> hop, double m, BlockReference nen)
        {
            HashSet<Entity> kq = new HashSet<Entity>(); List<Point2d[]> doan = new List<Point2d[]>(); List<Entity> cua = new List<Entity>();
            NenKhoi n = new NenKhoi { Db = ds.Count == 0 ? null : ds[0].Database, Tr = tr, M = m };
            Predicate<string> lop = s => TT_MP_LOP.IsMatch(ChuVn.BoDau(s).ToUpperInvariant());
            foreach (Entity e in ds)
            {
                BlockReference b = e as BlockReference; Polyline p = e as Polyline;
                if (b != null)
                {
                    double[] x = hop[e]; List<Entity> ruot = ((BlockTableRecord)tr.GetObject(b.BlockTableRecord, OpenMode.ForRead)).Cast<ObjectId>().Select(i => tr.GetObject(i, OpenMode.ForRead) as Entity).Where(c => c != null).ToList();
                    if (LoaiBlockKhoi(n, b) == 1 || Math.Min(x[2] - x[0], x[3] - x[1]) * m >= TT_MP_KHOI && ruot.Exists(c => lop(c.Layer))
                        || lop(b.Layer) && ruot.Exists(c => c is Hatch || c is Polyline && KinPl((Polyline)c))) kq.Add(e);
                }
                else if (!lop(e.Layer)) continue;
                else if (e is Hatch || e is Arc || p != null && KinPl(p)) kq.Add(e);
                else if (p != null) for (int i = 1; i < p.NumberOfVertices; i++) { doan.Add(new Point2d[] { p.GetPoint2dAt(i - 1), p.GetPoint2dAt(i) }); cua.Add(e); }
                else if (e is Line) { Line l = (Line)e; doan.Add(new Point2d[] { P2K(l.StartPoint, Matrix3d.Identity), P2K(l.EndPoint, Matrix3d.Identity) }); cua.Add(e); }
            }
            if (doan.Count == 0) return kq;
            DocKhoi(n, (BlockTableRecord)tr.GetObject(nen.BlockTableRecord, OpenMode.ForRead), nen.BlockTransform, nen.Layer, 1);
            doan.AddRange(n.Net); foreach (KhoiRan k in n.Khoi) foreach (List<Point2d> v in k.Vong) ThemCanh(doan, v); // nét kia của tường có thể nằm trong block
            LuoiDoan luoi = new LuoiDoan(doan, 1 / m);
            for (int i = 0; i < cua.Count; i++)
                if (doan[i][0].GetDistanceTo(doan[i][1]) > 0 && SongSong(doan, luoi, i, TT_MP_DAY_MAX / m, 0.3 / m).Exists(k => Math.Abs(k.Value) * m >= TT_MP_DAY_MIN)) kq.Add(cua[i]);
            return kq;
        }

        // ---------- soát vùng máy vừa nhận theo mặt sàn dựng từ tường, cửa ----------

        const double TT_MP_SAN_MIN = 1, TT_MP_SAN_RONG = 0.6, TT_MP_THANG_MAX = 40, TT_MP_WC_MAX = 8; // m², m, m², quy ước: mảnh sàn nhỏ hơn, hẹp hơn thì bỏ qua; mặt có bậc lớn hơn THANG_MAX không phải buồng thang; phòng không chữ lớn hơn WC_MAX không coi là buồng vệ sinh
        static readonly Regex TT_MP_KHU = new Regex(@"\b(THANG|WC|VE SINH|TOILET|GIENG|GEN|HOP|TRUC (KY THUAT|KT)|KY THUAT|THONG TANG)\b");

        class TT_VgMp { public List<Point2d> D; public double A; public string Ly; public List<ObjectId> Id = new List<ObjectId>(); } // Ly: lý do bộ nhận vùng bỏ, null = vùng được tính

        /// Bộ nhận vùng làm cho việc rải đầu báo nên có khi gộp hai phòng qua tường, khoét buồng thang, bỏ hẳn khúc hành lang. Ở đây dựng mặt sàn từ khối cứng + ô cửa rồi so:
        /// vùng đi xuyên tường hay cửa thì tách; mặt chỉ có một vùng nằm trong mà vùng thiếu một phần thì lấy cả mặt; mặt có vế thang là một buồng thang; sàn chưa thuộc vùng nào thì thành vùng mới.
        /// Ghi lại lên layer PCCC_VUNG, PCCC_VUNG_BO để người dùng sửa được và lần quét sau ra y như vậy.
        static void TT_MpTheoMat(Database db, double[] h, double m, string o, List<string> luuY)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                NenKhoi nk = DungNenKhoi(db, tr, false, h);
                double tol = 0.002 / m, gan = 0.02 / m;
                List<TT_VgMp> vung = TT_MpDocVung(db, tr, h, m);
                HashSet<KhoiRan> bac = TT_MpBac(nk);
                List<Point2d[]> netBac = new List<Point2d[]>(nk.Bac);
                foreach (KhoiRan k in bac) ThemCanh(netBac, k.Vong[0]);
                List<List<Point2d>> cau = nk.Cau.FindAll(c => !bac.Any(k => CachVong(k.Vong[0], c[0]) <= gan && CachVong(k.Vong[0], c[1]) <= gan || CachVong(k.Vong[0], c[2]) <= gan && CachVong(k.Vong[0], c[3]) <= gan)); // má cửa là bậc thang: cầu giả
                List<Point2d[]> doan = new List<Point2d[]>();
                foreach (KhoiRan k in nk.Khoi) if (!bac.Contains(k)) foreach (List<Point2d> v in k.Vong) ThemCanh(doan, v);
                foreach (List<Point2d> c in cau) ThemCanh(doan, c);
                doan.AddRange(nk.DsCua);
                doan.AddRange(TT_MpKheHo(nk, bac, tol));
                if (doan.Count < 3) return;
                // như MatTrongKhoi, trừ bậc thang và cầu giả tựa vào bậc
                Predicate<List<Point2d>> dac = v => new double[] { 0.001, 0.005 }.Select(d => DiemTrongVong(v, d / m)).All(g => nk.Khoi.Exists(k => !bac.Contains(k) && k.Chua(g)) || cau.Exists(c => TrongDaGiac(c, g)));
                List<TT_VgMp> mat = CacMat(doan, tol, 0, chiDung: true).Select(v => BoThangHang(v, tol)).Where(v => v.Count > 2).Select(v => TT_MpVg(v, m, null))
                    .Where(f => f.A >= TT_MP_SAN_MIN && RongHepNhat(f.D) * m >= TT_MP_SAN_RONG && !dac(f.D)).ToList();
                mat = mat.SelectMany(f => TT_MpCatThang(nk, f, netBac, m, tol)).ToList();
                List<List<Point2d>> mo = cau.FindAll(c => TT_HkCuaO(nk, c) != 1); // ô không chắc có cửa: coi là thông, không tách vùng ở đó
                Func<TT_VgMp, List<Point2d>, bool> ke = (f, c) => CachVong(f.D, c[1] + (c[2] - c[1]) * 0.5) <= gan || CachVong(f.D, c[3] + (c[0] - c[3]) * 0.5) <= gan;
                Func<TT_VgMp, TT_VgMp, double> chung = (a, b) => TT_MpRoi(a.D, b.D) ? 0 : DtChung(a.D, b.D) * m * m;
                Predicate<TT_VgMp> thang = f => f.A <= TT_MP_THANG_MAX && TT_MpThang(nk, f, netBac, m);
                Func<TT_VgMp, List<string>> ten = f => nk.Chu.Where(c => TT_MpLaTen(c.Value) && TrongDaGiac(f.D, c.Key)).Select(c => ChuVn.BoDau(c.Value).ToUpperInvariant()).Distinct().ToList();
                HashSet<ObjectId> xoa = new HashSet<ObjectId>(); List<TT_VgMp> moi = new List<TT_VgMp>(); List<string> tach = new List<string>(), them = new List<string>();
                Action<TT_VgMp> bo = v => { vung.Remove(v); if (!moi.Remove(v)) xoa.UnionWith(v.Id); };
                Action<TT_VgMp> nap = v => { vung.Add(v); moi.Add(v); };

                Func<TT_VgMp, TT_VgMp, string> ly = (f, v) => thang(f) ? "buồng thang" : v.Ly == "buồng thang" ? null : v.Ly;
                foreach (TT_VgMp v in vung.ToList())
                {
                    KiemEsc();
                    List<TT_VgMp> trong = mat.FindAll(f => chung(f, v) >= 0.5 * f.A);
                    if (trong.Count == 0) continue;
                    int[] nhom = Enumerable.Range(0, trong.Count).ToArray();
                    foreach (List<Point2d> c in mo)
                    {
                        List<int> n = Enumerable.Range(0, trong.Count).Where(i => ke(trong[i], c) && !thang(trong[i])).ToList();
                        foreach (int i in n) { int a = nhom[i], b = nhom[n[0]]; for (int k = 0; k < nhom.Length; k++) if (nhom[k] == a) nhom[k] = b; }
                    }
                    bool lan = mat.Exists(f => !trong.Contains(f) && chung(f, v) >= 1.5 && !mo.Exists(c => ke(f, c) && trong.Exists(t => ke(t, c)))); // lấn sang mặt khác, giữa hai mặt là tường hoặc cửa
                    if (nhom.Distinct().Count() < 2 && !lan) continue;
                    bo(v); tach.Add(ToaDoGon(DiemTrongMat(v.D)));
                    foreach (IGrouping<int, TT_VgMp> g in trong.GroupBy(f => nhom[trong.IndexOf(f)]))
                    {
                        List<TT_VgMp> gf = g.ToList(); List<Point2d> d = gf[0].D; bool gon = true;
                        foreach (List<Point2d> p in gf.Skip(1).Select(f => f.D).Concat(mo.FindAll(c => gf.Count(f => ke(f, c)) > 1)).OrderBy(p => p.Count == 4 ? 0 : 1).ToList())
                        {
                            List<List<Point2d>> hop = BoolVung(d, p, BooleanOperationType.BoolUnite, tol, new HashSet<List<Point2d>>());
                            if (hop != null && hop.Count > 0) d = BoThangHang(hop.OrderByDescending(x => Math.Abs(DienTichDaGiac(x))).First(), tol); else gon = false;
                        }
                        if (gon && gf.TrueForAll(f => DtChung(f.D, d) * m * m >= 0.98 * f.A)) nap(TT_MpVg(d, m, ly(gf[0], v))); else gf.ForEach(f => nap(TT_MpVg(f.D, m, ly(f, v)))); // phép hợp hỏng: để từng mặt một vùng
                    }
                }
                int trut = 0; Func<List<Point2d>, List<List<Point2d>>> hong = c => { trut++; return new List<List<Point2d>>(); }; // phép trừ hỏng: phải nói ra, không bỏ lặng
                foreach (TT_VgMp f in mat)
                {
                    KiemEsc();
                    bool th = thang(f);
                    List<TT_VgMp> trong = vung.FindAll(v => v.A <= 1.05 * f.A && chung(v, f) >= 0.5 * v.A), cham = vung.FindAll(v => chung(v, f) > Math.Min(0.3, 0.02 * f.A));
                    double phu = cham.Sum(v => chung(v, f));
                    if (trong.Count > 0 && cham.Count == trong.Count && (th || trong.Count == 1 && f.A <= 2.5 * trong[0].A || trong.Count > 1 && phu >= 0.6 * f.A && f.A <= TT_MP_THANG_MAX && ten(f).Count < 2)) // giữa các mảnh không có tường, cửa: một phòng
                    {
                        if (trong.Count == 1 && phu >= 0.97 * f.A && (!th || trong[0].Ly != null)) continue;
                        string vi = th ? "buồng thang" : trong.Exists(v => v.Ly == null) ? null : trong[0].Ly;
                        trong.ForEach(v => bo(v)); nap(TT_MpVg(f.D, m, vi));
                        continue;
                    }
                    if (f.A - phu < TT_MP_SAN_MIN) continue;
                    List<List<Point2d>> con = new List<List<Point2d>> { f.D }; HashSet<List<Point2d>> lo = new HashSet<List<Point2d>>();
                    foreach (TT_VgMp v in cham)
                        con = con.SelectMany(c => TT_MpRoi(c, v.D) ? new List<List<Point2d>> { c } : TruVung(c, v.D, tol, lo) ?? hong(c)).Where(c => !lo.Contains(c)).ToList();
                    foreach (List<Point2d> c in con)
                    {
                        TT_VgMp v = TT_MpVg(c, m, null); if (th || thang(v)) v.Ly = "buồng thang";
                        if (v.A < TT_MP_SAN_MIN || RongHepNhat(c) * m < TT_MP_SAN_RONG || 2 * v.A / (ChuVi(c) * m) < TT_MP_SAN_RONG / 2) continue;
                        if (v.Ly == null && f.A <= 6 && !cau.Exists(q => ke(f, q)) && !nk.DsCua.Exists(s => CachVong(f.D, s[0] + (s[1] - s[0]) * 0.5) <= gan)) v.Ly = "hộp kỹ thuật: không thấy cửa vào";
                        nap(v); them.Add(SoVn.VietGon(v.A, 1) + " m² ở " + ToaDoGon(DiemTrongMat(c)));
                    }
                }

                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForWrite);
                // Lý do bỏ của bộ rải đầu báo không đúng cho ba phép tính: có tên phòng khác, là sảnh, hoặc "WC" đoán theo hình mà không có chữ và lớn hơn một buồng vệ sinh thì vẫn tính
                foreach (TT_VgMp v in vung.Where(x => x.Ly != null && x.Ly != "buồng thang").ToList())
                {
                    List<string> t = ten(v);
                    if (!t.Exists(x => !TT_MP_KHU.IsMatch(x)) && !v.Ly.StartsWith("sảnh") && !(v.Ly.Contains("WC") && t.Count == 0 && v.A > TT_MP_WC_MAX)) continue;
                    bo(v); nap(TT_MpVg(v.D, m, null));
                }
                foreach (ObjectId id in xoa) tr.GetObject(id, OpenMode.ForWrite, false, true).Erase();
                ObjectId lop = DamBaoLayer(db, tr, LAYER_VUNG, MAU_VUNG);
                foreach (TT_VgMp v in moi.FindAll(x => x.Ly == null)) { Polyline pl = PlVung(v.D, lop); ms.AppendEntity(pl); tr.AddNewlyCreatedDBObject(pl, true); VungLenTren(tr, ms, pl); }
                VeVungBo(db, tr, ms, moi.FindAll(x => x.Ly != null).ConvertAll(v => new KeyValuePair<List<Point2d>, string>(v.D, v.Ly)), m);
                tr.Commit();
                Func<List<string>, string> ke6 = l => string.Join("; ", l.Take(6)) + (l.Count > 6 ? "..." : "");
                if (tach.Count > 0) luuY.Add(o + "tách " + tach.Count + " vùng bộ nhận vùng đã gộp qua tường hoặc cửa, ở " + ke6(tach) + ".");
                if (trut > 0) luuY.Add(o + trut + " chỗ sàn chưa thuộc vùng nào mà máy không cắt được ranh: xem chỗ còn trắng trên bản đồ, vẽ polyline kín trên layer " + LAYER_VUNG + ".");
                if (them.Count > 0) luuY.Add(o + "dựng thêm " + them.Count + " vùng ở chỗ sàn bộ nhận vùng bỏ sót: " + ke6(them) + ". Không phải chỗ có người đi thì bỏ ở bảng phòng.");
            }
        }

        static TT_VgMp TT_MpVg(List<Point2d> d, double m, string ly) { return new TT_VgMp { D = d, A = Math.Abs(DienTichDaGiac(d)) * m * m, Ly = ly }; }

        /// Hộp bao hai đa giác không chạm nhau.
        static bool TT_MpRoi(List<Point2d> a, List<Point2d> b)
        {
            return a.Max(q => q.X) <= b.Min(q => q.X) || b.Max(q => q.X) <= a.Min(q => q.X) || a.Max(q => q.Y) <= b.Min(q => q.Y) || b.Max(q => q.Y) <= a.Min(q => q.Y);
        }

        /// Vùng trên PCCC_VUNG và PCCC_VUNG_BO trong khung h, kèm đối tượng vẽ ra nó. Chữ lý do đặt ngay trên điểm trong của ranh, như TT_HkVungBo.
        static List<TT_VgMp> TT_MpDocVung(Database db, Transaction tr, double[] h, double m)
        {
            List<TT_VgMp> kq = new List<TT_VgMp>(); List<MText> chu = new List<MText>();
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead))
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity; if (e == null) continue;
                bool boDi = string.Equals(e.Layer, LAYER_VUNG_BO, StringComparison.OrdinalIgnoreCase); Polyline pl = e as Polyline;
                if (boDi && e is MText) chu.Add((MText)e);
                if (pl == null || !KinPl(pl) || pl.NumberOfVertices < 3 || !boDi && !string.Equals(e.Layer, LAYER_VUNG, StringComparison.OrdinalIgnoreCase)) continue;
                List<Point2d> d = DinhPl(pl);
                if (!TT_HkTrong(h, DiemTrongMat(d))) continue;
                TT_VgMp v = TT_MpVg(d, m, boDi ? "" : null); v.Id.Add(id); kq.Add(v);
            }
            foreach (TT_VgMp v in kq.Where(x => x.Ly != null))
            {
                Point2d p = DiemTrongMat(v.D);
                MText t = chu.Find(c => new Point2d(c.Location.X, c.Location.Y - c.TextHeight).GetDistanceTo(p) * m <= 0.1);
                if (t != null) { v.Ly = t.Text.Trim(); v.Id.Add(t.ObjectId); }
            }
            return kq;
        }

        /// Khe hở vẽ hụt giữa hai khối tường, tới 5 cm: nối đỉnh khối này với khối kia, không thì hai phòng dính nhau qua khe.
        static List<Point2d[]> TT_MpKheHo(NenKhoi nk, HashSet<KhoiRan> bac, double tol)
        {
            double r = 0.05 / nk.M; List<Point2d[]> kq = new List<Point2d[]>();
            foreach (KhoiRan a in nk.Khoi) foreach (KhoiRan b in nk.Khoi)
            {
                if (a == b || bac.Contains(a) || bac.Contains(b) || a.X0 > b.X1 + r || b.X0 > a.X1 + r || a.Y0 > b.Y1 + r || b.Y0 > a.Y1 + r) continue;
                foreach (Point2d p in a.Vong[0]) for (int i = 0, n = b.Vong[0].Count; i < n; i++)
                {
                    Point2d q = b.Vong[0][i]; Vector2d u = b.Vong[0][(i + 1) % n] - q; if (u.Length <= tol) continue;
                    q += u * Math.Max(0, Math.Min(1, (p - q).DotProduct(u) / u.LengthSqrd));
                    double d = p.GetDistanceTo(q); if (d > tol && d <= r) kq.Add(new Point2d[] { p, q });
                }
            }
            return kq;
        }

        /// Bậc thang mà bộ dựng khối cứng đọc thành khối tường: dãy ô chữ nhật bằng nhau (OBac), khối nhỏ nằm trên vế thang.
        static HashSet<KhoiRan> TT_MpBac(NenKhoi nk)
        {
            HashSet<KhoiRan> kq = OBac(nk); double e = 0.4 / nk.M;
            foreach (KhoiRan k in nk.Khoi)
            {
                double x = (k.X0 + k.X1) / 2, y = (k.Y0 + k.Y1) / 2;
                if (Math.Max(k.X1 - k.X0, k.Y1 - k.Y0) * nk.M > 3 || k.Loai == 2) continue;
                if (nk.Ve.Exists(v => { double a = x * v[0] + y * v[1], t = y * v[0] - x * v[1]; return a >= v[2] && a <= v[3] && t >= v[4] - e && t <= v[5] + e; })) kq.Add(k);
            }
            double gan = 0.02 / nk.M;                                       // bậc cuối vẽ cụt: ô rộng như bậc, kề ngay bậc đã nhận
            for (bool doi = kq.Count > 0; doi;)
            {
                doi = false;
                foreach (KhoiRan k in nk.Khoi)
                {
                    double r = Math.Min(k.X1 - k.X0, k.Y1 - k.Y0) * nk.M, d = Math.Max(k.X1 - k.X0, k.Y1 - k.Y0) * nk.M;
                    if (kq.Contains(k) || r < 0.199 || r > 0.351 || d < 0.3 || d > 3 || !kq.Any(b => k.Vong[0].Count(q => CachVong(b.Vong[0], q) <= gan) >= 2)) continue;
                    kq.Add(k); doi = true; break;
                }
            }
            return kq;
        }

        /// Mặt có vế thang mà không phải buồng thang (vế thang thông thẳng ra hành lang): cắt theo bậc ngoài cùng nếu phía bên kia bậc là buồng thang.
        static List<TT_VgMp> TT_MpCatThang(NenKhoi nk, TT_VgMp f, List<Point2d[]> bac, double m, double tol)
        {
            List<TT_VgMp> nguyen = new List<TT_VgMp> { f };
            List<Point2d[]> b = bac.FindAll(s => s[0].GetDistanceTo(s[1]) * m >= 0.6 && TrongDaGiac(f.D, s[0] + (s[1] - s[0]) * 0.5));
            if (b.Count < 4 || f.A <= TT_MP_THANG_MAX && TT_MpThang(nk, f, bac, m)) return nguyen;
            double e = 0.1 / m, xa = 1000 / m;
            foreach (Point2d[] s in b)
            {
                Vector2d u = (s[1] - s[0]).GetNormal(), w = new Vector2d(-u.Y, u.X);
                foreach (int phia in new int[] { 1, -1 })
                {
                    if (b.Exists(x => (x[0] + (x[1] - x[0]) * 0.5 - s[0]).DotProduct(w) * phia > e)) continue;
                    Point2d p = s[0] - u * xa, q = s[0] + u * xa;
                    List<Point2d> nua = new List<Point2d> { p, q, q + w * (phia * xa), p + w * (phia * xa) };
                    List<List<Point2d>> ngoai = BoolVung(f.D, nua, BooleanOperationType.BoolIntersect, tol, new HashSet<List<Point2d>>()), trong = BoolVung(f.D, nua, BooleanOperationType.BoolSubtract, tol, new HashSet<List<Point2d>>());
                    if (ngoai == null || trong == null) continue;
                    List<TT_VgMp> manh = ngoai.Concat(trong).Select(d => TT_MpVg(d, m, null)).Where(x => x.A >= TT_MP_SAN_MIN).ToList();
                    if (manh.Count > 1 && Math.Abs(manh.Sum(x => x.A) - f.A) < 1 && manh.Exists(x => x.A <= f.A / 2 && x.A <= TT_MP_THANG_MAX && TT_MpThang(nk, x, bac, m))) return manh; // phần không bậc nhỏ hơn: chiếu nghỉ của chính buồng thang
                }
            }
            return nguyen;
        }

        /// Mặt f là buồng thang: LaBuongThang, hoặc có từ 8 nét bậc choán ít nhất 1/5 mặt (vế vẽ tới đường cắt). Mặt có tên phòng khác thì không.
        static bool TT_MpThang(NenKhoi nk, TT_VgMp f, List<Point2d[]> bac, double m)
        {
            List<Point2d> b = bac.Where(s => TrongDaGiac(f.D, s[0] + (s[1] - s[0]) * 0.5)).SelectMany(s => s).ToList();
            if (b.Count < 8) return false;
            if (nk.Chu.Exists(c => TT_MpLaTen(c.Value) && !Regex.IsMatch(ChuVn.BoDau(c.Value).ToUpperInvariant(), @"\b(THANG|WC)\b") && TrongDaGiac(f.D, c.Key))) return false;
            return LaBuongThang(f.D, bac, m, false) || b.Count >= 16 && (b.Max(q => q.X) - b.Min(q => q.X)) * (b.Max(q => q.Y) - b.Min(q => q.Y)) * m * m >= 0.2 * f.A;
        }

        /// Hành lang theo hình, kể cả chữ L, U: chỗ rộng nhất không quá 3 m, dài từ ba lần bề rộng. LaHanhLangKhoi (KhoiCung.cs) đo hộp bao nên chỉ nhận hành lang thẳng.
        static bool TT_MpDangHanhLang(PhongMp p)
        {
            double a = p.A(), cv = 0, rong = 0, x0 = p.Bien.Min(q => q[0]), x1 = p.Bien.Max(q => q[0]), y0 = p.Bien.Min(q => q[1]), y1 = p.Bien.Max(q => q[1]);
            for (int i = 0, j = p.Bien.Count - 1; i < p.Bien.Count; j = i++) cv += Math.Sqrt(Math.Pow(p.Bien[i][0] - p.Bien[j][0], 2) + Math.Pow(p.Bien[i][1] - p.Bien[j][1], 2));
            if (a < 6 || cv * cv < 4 * a * 16 / 3) return false;            // chữ nhật dài gấp ba: chu vi² / (4 × diện tích) = 16/3
            for (double x = x0 + 0.1; x < x1; x += 0.2) for (double y = y0 + 0.1; y < y1; y += 0.2) if (p.Trong(x, y)) rong = Math.Max(rong, 2 * p.ToiRanh(x, y));
            return rong <= 3;
        }
    }
}
