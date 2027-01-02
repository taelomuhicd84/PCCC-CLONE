// Quét ModelSpace ⇒ DuLieuQuet (mục 4.1 KE_HOACH_THUY_LUC): gom nét, block, vòng tròn, chữ trong khung các tầng, NhanDang quyết cái nào là ống, đầu phun,
// tủ họng, ống đứng, rồi đổ ra ống, đầu phun, tủ họng, ống đứng, cụm van, chữ DN,
// chữ K (nhãn sát đầu / ghi chú chung, 9.3 #9 — gán bằng KGhiChu.Gan cuối lần quét).
// Đọc theo khung từng tầng (không dùng selection của Editor ⇒ chạy được trong accoreconsole). Không duyệt block lồng, không đọc Xref.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_LAYER_ONGDUNG = "PCCC_TT_ONGDUNG";
        static readonly int[] TT_DN_HOP_LE = NhanDang.DN_HOP_LE;

        static DuLieuQuet TT_QuetMangOng(Database db, Transaction tr, List<TangQuet> tang, double heSo, Dictionary<string, string> nhan)
        {
            DuLieuQuet dq = new DuLieuQuet();
            dq.HeSoMet = heSo;
            foreach (TangQuet t in tang)
            {
                TangQuet c = new TangQuet();
                c.Chi = dq.Tang.Count; c.Ten = t.Ten; c.GocX = t.GocX; c.GocY = t.GocY; c.CaoSan = t.CaoSan; c.CaoOng = t.CaoOng;
                c.Khung = t.Khung == null ? null : (double[])t.Khung.Clone();
                dq.Tang.Add(c);
            }
            BoiCanh bc = new BoiCanh { Tr = tr, Dm = DocDanhMuc(), Alias = DocAlias(), HeSo = heSo };
            TT_QuyUoc qu = TT_DocQuyUoc();

            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);
            Dictionary<ObjectId, int> bang = new Dictionary<ObjectId, int>(); // layer ⇒ màu, −1 = đóng băng
            TT_GomQuet g = new TT_GomQuet(); g.Dq = dq; g.Tr = tr; g.Bc = bc; g.Qu = qu; g.Nd = new NhanDang(qu); g.Nd.NguoiDung = nhan;
            HashSet<string> daBao = new HashSet<string>(StringComparer.Ordinal);
            int dem = 0, soSpline = 0, soPl2d = 0;
            foreach (ObjectId id in ms)
            {
                if (++dem % 500 == 0) KiemEsc();
                Entity e = tr.GetObject(id, OpenMode.ForRead, false) as Entity;
                if (e == null) continue;
                if (string.Equals(e.Layer, TT_LAYER_NOC, StringComparison.OrdinalIgnoreCase)) { TT_ThemNoc(dq, e); continue; } // trước khi xét đóng băng: người dùng đóng băng layer này cho gọn mắt
                int mauLayer;
                if (!bang.TryGetValue(e.LayerId, out mauLayer))
                {
                    LayerTableRecord l = (LayerTableRecord)tr.GetObject(e.LayerId, OpenMode.ForRead);
                    bang[e.LayerId] = mauLayer = l.IsFrozen ? -1 : TT_Mau(l.Color, 7);
                }
                if (mauLayer < 0) continue;
                string layer = e.Layer ?? "";
                if (layer.StartsWith("PCCC_TT_SD", StringComparison.OrdinalIgnoreCase) || layer.StartsWith("PCCC_SODO", StringComparison.OrdinalIgnoreCase) || string.Equals(layer, TT_LAYER_CAODO, StringComparison.OrdinalIgnoreCase)) continue;
                Dictionary<string, string> xd = TT_DocXData(e);
                if (xd.ContainsKey("sodo")) continue;

                if (e is Polyline2d) { if (xd.Count > 0 || NhanDang.LaLayerOng(layer, qu)) soPl2d++; continue; }
                if (e is Spline) { if (xd.Count > 0 || NhanDang.LaLayerOng(layer, qu)) soSpline++; continue; }
                if (e is Line || e is Polyline || e is Polyline3d || e is Arc)
                {
                    TT_GomDuong(g, e, xd, layer, TT_Mau(e.Color, mauLayer));
                    continue;
                }
                if (e is Table) continue; // Table kế thừa BlockReference
                BlockReference br = e as BlockReference;
                if (br != null) { TT_GomKhoi(g, br, xd, layer); continue; }
                if (e is Circle || e is DBPoint)
                {
                    Point3d c = e is Circle ? ((Circle)e).Center : ((DBPoint)e).Position;
                    double r = e is Circle ? ((Circle)e).Radius * heSo : 0;
                    bool dung = string.Equals(layer, TT_LAYER_ONGDUNG, StringComparison.OrdinalIgnoreCase) || xd.ContainsKey("dung");
                    int t = dung || (r > 0 && r <= NhanDang.R_TRON_MAX) ? TT_TimTang(dq, c) : -1;
                    if (t < 0) continue;
                    if (!dung) { TronNd tn = new TronNd(); tn.Tang = t; tn.R = r; TT_HeChung(dq, t, c, out tn.X, out tn.Y); g.Nd.Tron.Add(tn); g.Tron.Add(e); continue; }
                    OngDungTho o = new OngDungTho();
                    o.Handle = e.Handle.ToString(); o.Tang = t; o.R = r; TT_HeChung(dq, t, c, out o.X, out o.Y);
                    string v; o.Ten = xd.TryGetValue("dung", out v) ? v.Trim() : "";
                    o.Dn = TT_DnXd(xd); o.DnXd = o.Dn > 0;
                    dq.OngDung.Add(o);
                    continue;
                }
                if (e is Leader || e is MLeader) { g.Mui.Add(e); continue; }
                if (e is DBText || e is MText)
                {
                    string chu; Point3d p;
                    if (e is DBText) { chu = ((DBText)e).TextString; p = ((DBText)e).Position; }
                    else { chu = ((MText)e).Text; p = ((MText)e).Location; }
                    TT_ChuCad cad = new TT_ChuCad { E = e, P = p, Chu = chu ?? "" }; g.ChuTat.Add(cad); int soChu = dq.Chu.Count;
                    bool laDn = NhanDang.DnTruc(chu) == 0 && TT_GomChuDn(g, e, chu ?? "", p); // "Trục đứng" xuống dòng "DN125": cỡ của ống đứng, không phải của ống nằm ngang
                    if (laDn) { cad.Dn = dq.Chu.GetRange(soChu, dq.Chu.Count - soChu); if (cad.Dn.Count == 1) TT_GhepMui(g, cad.Dn[0], g.Nd.Chu[g.Nd.Chu.Count - 1], cad.Mui); continue; } // chữ hai cỡ: không biết mũi chỉ cỡ nào
                    bool laDung = string.Equals(layer, TT_LAYER_ONGDUNG, StringComparison.OrdinalIgnoreCase);
                    bool laK = !laDung && !double.IsNaN(KGhiChu.DocNhan(chu));
                    bool laKChung = !laDung && KGhiChu.DocChung(chu).Count > 0; // "K115 SPRINKLER": vừa nhãn vừa ghi chú chung
                    if (NhanDang.NhanChuThich(chu) != "") TT_ThemChuThich(g.ChuCt, chu, e, TT_TimTang(dq, p) >= 0);
                    if (!laDung && !laK && !laKChung) continue;
                    int t = TT_TimTang(dq, p);
                    if (t < 0 && !laKChung) continue; // ghi chú chung (chú thích, ghi chú chung) thường nằm ngoài khung tầng
                    ChuTho ch = new ChuTho();
                    ch.Tang = t; if (t >= 0) TT_HeChung(dq, t, p, out ch.X, out ch.Y); ch.Chu = (chu ?? "").Trim();
                    ch.Loai = laDung ? "ongdung" : laK ? "k" : "k_chung";
                    if (laK && t >= 0) ch.Hop = TT_HopChu(dq, t, e);
                    dq.Chu.Add(ch);
                }
            }
            // chữ khác quanh dòng chú thích nằm trong khung (dòng van, bình): làm chứng đó là bảng chú thích, không phải nhãn lẻ
            List<ChuCt> trong = g.ChuCt.FindAll(delegate(ChuCt k) { return k.TrongKhung; });
            foreach (TT_ChuCad c in g.ChuTat)
                if (trong.Exists(delegate(ChuCt k) { return Math.Abs(k.Y - c.P.Y) <= 40 * k.Cao && Math.Abs(k.X - c.P.X) <= 40 * k.Cao; }) && NhanDang.NhanChuThich(c.Chu) == "") TT_ThemChuThich(g.ChuCt, c.Chu, c.E, true);
            g.Nd.DocChuThich(g.MauCt, g.ChuCt);
            List<MuiNd> truc = TT_DocMui(g); // trước Chay: bước nhận ống đứng đọc cỡ ống ở đầu mũi
            g.Nd.Chay();
            for (int i = 0; i < g.Net.Count; i++) if (g.Nd.Net[i].Ong) TT_DoDuong(g, g.Net[i], g.Nd.Net[i]);
            for (int i = 0; i < g.Khoi.Count; i++) TT_DoKhoi(g, g.Khoi[i], g.Nd.Khoi[i], daBao);
            for (int i = 0; i < g.Tron.Count; i++) if (g.Nd.Tron[i].Dung) { TronNd c = g.Nd.Tron[i]; NhanDang.ThemDung(dq, g.Tron[i].Handle.ToString(), c.Tang, c.X, c.Y, c.R, true); }
            NhanDang.GhepChuTruc(dq, g.ChuMui, truc, g.TrucRoi);
            dq.DoanNgoai = g.Nd.NetNgoai(); dq.DoanLa = g.Nd.NetLa();
            if (!dq.Chu.Exists(delegate(ChuTho c) { return c.Loai == "k_chung"; })) dq.Chu.AddRange(g.KTrongKhoi);
            dq.UngVien = g.Nd.UngVien; dq.CanhBao.AddRange(g.Nd.CanhBao);
            dq.SoBoQua += g.Nd.SoHinhBo;
            if (g.Ngoai.Count > 0) dq.CanhBao.Add("Cỡ ống ghi theo đường kính ngoài, đổi sang DN theo Bảng B.2 TCVN 7336: " + string.Join(", ", new List<string>(g.Ngoai).ToArray()) + ".");
            if (soPl2d > 0) dq.CanhBao.Add(soPl2d + " polyline kiểu cũ (Polyline2d) trên layer ống bị bỏ qua: dùng lệnh CONVERT rồi quét lại.");
            if (soSpline > 0) { dq.SoBoQua += soSpline; dq.CanhBao.Add(soSpline + " spline trên layer ống bị bỏ qua: vẽ lại bằng Line / Polyline."); }
            if (dq.SoCung > 0) dq.CanhBao.Add(dq.SoCung + " cạnh cong (Arc / bulge) tính là một đoạn mút–mút, chiều dài = độ dài cung.");
            if (dq.SoXref > 0) dq.CanhBao.Add(dq.SoXref + " Xref không đọc (chỉ đếm): ống / đầu phun trong Xref phải BIND hoặc vẽ lại.");
            if (dq.SoMInsert > 0) dq.CanhBao.Add(dq.SoMInsert + " MINSERT bị bỏ qua: EXPLODE rồi quét lại.");
            if (dq.SoOngKhac > 0) dq.CanhBao.Add(dq.SoOngKhac + " nét trên layer PCCC_ONG_<khác DN> không coi là ống nước (chỉ nhận PCCC_ONG hoặc PCCC_ONG_DN..): đổi layer hoặc gán XData dn rồi quét lại.");
            if (dq.SoOngTrongBlock > 0) dq.CanhBao.Add(dq.SoOngTrongBlock + " block nằm trên layer ống (nét bên trong không đọc): EXPLODE nếu là ống.");
            if (dq.SoKSai > 0) dq.CanhBao.Add(dq.SoKSai + " đầu phun có K trong XData / thuộc tính block không đọc được hoặc ngoài miền " + KGhiChu.MIEN
                + ": bỏ số đó, K lấy theo nguồn kế tiếp — kiểm ở thẻ Đầu phun (K).");
            KGhiChu.Gan(dq);
            return dq;
        }

        class TT_QuyUoc : QuyUocNd { }
        static TT_QuyUoc TT_DocQuyUoc() { return new TT_QuyUoc(); }

        /// Số liệu gom ở lượt đi ModelSpace; Net, Khoi, Tron song song với danh sách cùng tên của Nd.
        class TT_GomQuet
        {
            public DuLieuQuet Dq; public Transaction Tr; public BoiCanh Bc; public TT_QuyUoc Qu; public NhanDang Nd;
            public List<TT_NetCad> Net = new List<TT_NetCad>(); public List<TT_KhoiCad> Khoi = new List<TT_KhoiCad>(); public List<Entity> Tron = new List<Entity>();
            public List<MauCt> MauCt = new List<MauCt>(); public List<ChuCt> ChuCt = new List<ChuCt>(); public List<ChuTho> KTrongKhoi = new List<ChuTho>();
            public Dictionary<string, TT_HinhKhoi> Hinh = new Dictionary<string, TT_HinhKhoi>(); public SortedDictionary<string, bool> Ngoai0 = new SortedDictionary<string, bool>(StringComparer.Ordinal);
            public Dictionary<string, int> Layer = new Dictionary<string, int>(); // 1 = ống theo tên, 2 = PCCC_ONG_<khác DN>, 0 = còn lại
            public List<Entity> Mui = new List<Entity>(); public List<TT_ChuCad> ChuTat = new List<TT_ChuCad>();
            public List<KeyValuePair<ChuTho, List<MuiNd>>> ChuMui = new List<KeyValuePair<ChuTho, List<MuiNd>>>(); // chữ một cỡ ống + các đầu mũi chỉ của nó
            public List<ChuTho> TrucRoi = new List<ChuTho>(); // câu "Trục đứng DN…" không có mũi chỉ
            public ICollection<string> Ngoai { get { return Ngoai0.Keys; } }
        }
        class TT_ChuCad { public Entity E; public Point3d P; public string Chu; public List<ChuTho> Dn = new List<ChuTho>(); public List<MuiNd> Mui = new List<MuiNd>(); /* đầu các mũi chỉ của chữ cỡ ống */ }
        class TT_NetCad { public Entity E; public Dictionary<string, string> Xd; public Point3d[] P; public double[] Cung; /* độ dài cung từng cạnh, đơn vị bản vẽ; NaN = thẳng */ }
        class TT_KhoiCad { public BlockReference Br; public Dictionary<string, string> Xd; public TT_HinhKhoi Hinh; }

        /// Màu thật: số ACI; màu RGB ⇒ 1000 + RGB; ByLayer / ByBlock ⇒ macDinh.
        static int TT_Mau(Autodesk.AutoCAD.Colors.Color c, int macDinh)
        {
            if (c.IsByLayer || c.IsByBlock) return macDinh;
            return c.IsByAci ? c.ColorIndex : 1000 + (c.Red << 16 | c.Green << 8 | c.Blue);
        }

        static void TT_GomDuong(TT_GomQuet g, Entity e, Dictionary<string, string> xd, string layer, int mau)
        {
            int loai;
            if (!g.Layer.TryGetValue(layer, out loai)) g.Layer[layer] = loai = NhanDang.LaLayerOng(layer, g.Qu) ? 1 : NhanDang.LaLayerOngKhac(layer, g.Qu) ? 2 : 0;
            bool coXd = xd.ContainsKey("dn") || xd.ContainsKey("z") || xd.ContainsKey("kt");
            bool khac = !coXd && loai == 2 && !g.Nd.NguoiDung.ContainsKey("L:" + layer) && !g.Nd.NguoiDung.ContainsKey("M:" + layer + "|" + mau), bo = !khac && xd.ContainsKey("bo");
            if (khac) g.Dq.SoOngKhac++; else if (bo && (coXd || loai == 1)) g.Dq.SoBoQua++;
            TT_NetCad c = new TT_NetCad(); c.E = e; c.Xd = xd;
            NetNd n = new NetNd(); n.Layer = layer; n.Mau = mau; n.Xd = coXd; n.Dn = TT_DnXd(xd);
            if (e is Line) { Line l = (Line)e; c.P = new Point3d[] { l.StartPoint, l.EndPoint }; c.Cung = new double[] { double.NaN }; }
            else if (e is Arc) { Arc a = (Arc)e; c.P = new Point3d[] { a.StartPoint, a.EndPoint }; c.Cung = new double[] { a.Length }; }
            else if (e is Polyline)
            {
                Polyline pl = (Polyline)e;
                int m = pl.NumberOfVertices;
                n.Kin = pl.Closed; c.P = new Point3d[m]; c.Cung = new double[Math.Max(0, pl.Closed ? m : m - 1)];
                if (m > 0) n.Rong = pl.GetStartWidthAt(0) * g.Dq.HeSoMet;
                for (int i = 0; i < m; i++) c.P[i] = pl.GetPoint3dAt(i);
                for (int i = 0; i < c.Cung.Length; i++) { double bu = pl.GetBulgeAt(i); c.Cung[i] = Math.Abs(bu) > 1e-12 ? TT_DaiCung(c.P[i].DistanceTo(c.P[(i + 1) % m]), bu) : double.NaN; }
            }
            else
            {
                Polyline3d p3 = (Polyline3d)e;
                List<Point3d> dinh = new List<Point3d>();
                foreach (ObjectId vid in p3)
                {
                    PolylineVertex3d v = g.Tr.GetObject(vid, OpenMode.ForRead) as PolylineVertex3d;
                    if (v != null && v.VertexType != Vertex3dType.ControlVertex) dinh.Add(v.Position);
                }
                n.Kin = p3.Closed; c.P = dinh.ToArray(); c.Cung = new double[Math.Max(0, p3.Closed ? dinh.Count : dinh.Count - 1)];
                for (int i = 0; i < c.Cung.Length; i++) c.Cung[i] = double.NaN;
            }
            if (c.P.Length < 2) return;
            n.Tang = TT_TimTang(g.Dq, new Point3d((c.P[0].X + c.P[1].X) / 2, (c.P[0].Y + c.P[1].Y) / 2, 0));
            if (n.Tang < 0) return;
            n.X = new double[c.P.Length]; n.Y = new double[c.P.Length];
            for (int i = 0; i < c.P.Length; i++) TT_HeChung(g.Dq, n.Tang, c.P[i], out n.X[i], out n.Y[i]);
            int cong = 0; foreach (double x in c.Cung) if (!double.IsNaN(x)) cong++;
            n.Cong = (double)cong / c.Cung.Length;
            if (khac || bo) { g.Nd.NetBo.Add(n); return; }
            g.Net.Add(c); g.Nd.Net.Add(n);
        }

        static void TT_DoDuong(TT_GomQuet g, TT_NetCad c, NetNd n)
        {
            DuLieuQuet dq = g.Dq;
            double zXd = TT_SoXd(c.Xd, "z"), kt = TT_SoXd(c.Xd, "kt");
            int dn = TT_DnXd(c.Xd); string nguonDn = dn > 0 ? "xdata" : "";
            if (dn == 0)
            {
                bool chuDn, ngoai;
                dn = NhanDang.DnTuLayer(n.Layer, out chuDn, out ngoai); if (dn > 0) nguonDn = "layer";
                if (ngoai) g.Ngoai0["layer \"" + n.Layer + "\" ⇒ DN" + dn] = true;
            }
            string h = c.E.Handle.ToString();
            for (int i = 0; i < c.Cung.Length; i++)
            {
                Point3d p1 = c.P[i], p2 = c.P[(i + 1) % c.P.Length];
                DoanTho d = new DoanTho();
                d.Khoa = h + "#" + i; d.Tang = n.Tang; d.Layer = n.Layer; d.Ky = n.Ky;
                TT_HeChung(dq, n.Tang, p1, out d.X1, out d.Y1); TT_HeChung(dq, n.Tang, p2, out d.X2, out d.Y2);
                if (!double.IsNaN(zXd)) { d.Z1 = zXd; d.Z2 = zXd; d.NguonZ = "xdata"; }
                else if (Math.Abs(p1.Z) > 1e-9 || Math.Abs(p2.Z) > 1e-9) { d.Z1 = p1.Z * dq.HeSoMet; d.Z2 = p2.Z * dq.HeSoMet; d.NguonZ = "z"; }
                d.Dn = dn; d.NguonDn = nguonDn; d.KtGhiDe = kt;
                if (!double.IsNaN(c.Cung[i])) { d.LCung = c.Cung[i] * dq.HeSoMet; dq.SoCung++; }
                dq.Doan.Add(d);
            }
        }

        // cung từ dây c và bulge b = tan(θ/4): θ = 4·atan|b|, r = c / (2·sin(θ/2)), L = r·θ
        static double TT_DaiCung(double c, double bulge)
        {
            double th = 4 * Math.Atan(Math.Abs(bulge));
            double s = Math.Sin(th / 2);
            return s < 1e-12 ? c : c / (2 * s) * th;
        }

        // ===== hình trong định nghĩa block =====
        const int TT_HINH_MAX = 3000; // hơn chừng này đối tượng: mặt bằng, khung tên — không phải thiết bị, khỏi đọc hết

        /// Hình của một định nghĩa block, toạ độ và đơn vị của định nghĩa.
        class TT_HinhKhoi
        {
            public bool Co, TamPhu, CoTu; public Extents3d Hop; public double R; public int So;
            public List<ChuTho> Dn = new List<ChuTho>(); // chữ cỡ ống trong block: X, Y, Goc theo định nghĩa
            public bool Lon { get { return So > TT_HINH_MAX; } }
            public Point3d Tam { get { return new Point3d((Hop.MinPoint.X + Hop.MaxPoint.X) / 2, (Hop.MinPoint.Y + Hop.MaxPoint.Y) / 2, 0); } }
            public double Canh { get { return Co ? Math.Max(Hop.MaxPoint.X - Hop.MinPoint.X, Hop.MaxPoint.Y - Hop.MinPoint.Y) : 0; } }
            public bool Chua(Point3d p) { double r = 0.02 * Canh; return p.X >= Hop.MinPoint.X - r && p.X <= Hop.MaxPoint.X + r && p.Y >= Hop.MinPoint.Y - r && p.Y <= Hop.MaxPoint.Y + r; }
            public void Them(Extents3d h) { if (Co) Hop.AddExtents(h); else { Hop = h; Co = true; } }
        }

        /// Block của người dùng thường có điểm chèn cách hình hàng km ⇒ tâm = tâm hộp hình, bỏ chữ, kích thước, vòng tròn tầm phủ (R > 5 m theo tỉ lệ chèn sc), vòng bảo vệ quanh đầu phun (NhanDang.LaVongBao).
        static TT_HinhKhoi TT_DocHinh(TT_GomQuet g, ObjectId btr, double sc)
        {
            string khoa = btr.Handle + "|" + sc.ToString("0.###", CultureInfo.InvariantCulture); TT_HinhKhoi h;
            if (g.Hinh.TryGetValue(khoa, out h)) return h;
            g.Hinh[khoa] = h = new TT_HinhKhoi();
            List<MauCt> mau = new List<MauCt>(); List<ChuCt> chu = new List<ChuCt>(); List<double[]> tron = new List<double[]>();
            TT_DuyetHinh(g, h, h, btr, Matrix3d.Identity, sc, 0, mau, chu, tron);
            foreach (double[] c in tron) // vòng tròn bao trọn hình = ký hiệu ống đứng
                if (!h.Lon && Math.Abs(c[0] - h.Tam.X) <= 0.05 * c[2] && Math.Abs(c[1] - h.Tam.Y) <= 0.05 * c[2] && 2 * c[2] >= 0.95 * h.Canh) h.R = Math.Max(h.R, c[2]);
            g.Nd.DocChuThich(mau, chu);
            foreach (ChuCt c in chu)
                if (NhanDang.NhanChuThich(c.Chu).StartsWith("dau", StringComparison.Ordinal) && KGhiChu.DocChung(c.Chu).Count > 0)
                { ChuTho k = new ChuTho(); k.Tang = -1; k.Chu = c.Chu.Trim(); k.Loai = "k_chung"; g.KTrongKhoi.Add(k); }
            return h;
        }

        // goc: định nghĩa đang đọc (đếm chung, chữ DN); h: hộp của block con đang đi
        static void TT_DuyetHinh(TT_GomQuet g, TT_HinhKhoi goc, TT_HinhKhoi h, ObjectId btr, Matrix3d m, double sc, int sau, List<MauCt> mau, List<ChuCt> chu, List<double[]> tron)
        {
            List<double[]> vong = new List<double[]>(); double he = sc * g.Dq.HeSoMet; // vòng tròn to: biết hết hình còn lại mới xét được có phải vòng bảo vệ
            foreach (ObjectId id in (BlockTableRecord)g.Tr.GetObject(btr, OpenMode.ForRead))
            {
                if (++goc.So > TT_HINH_MAX) return;
                Entity e = g.Tr.GetObject(id, OpenMode.ForRead, false) as Entity;
                if (e == null || !e.Visible || e is AttributeDefinition || e is Dimension || e is Leader || e is MLeader || e is Wipeout || e is Table) continue;
                if (e is DBText || e is MText)
                {
                    string s = e is DBText ? ((DBText)e).TextString : ((MText)e).Text; Point3d p = (e is DBText ? ((DBText)e).Position : ((MText)e).Location).TransformBy(m);
                    bool ngoai; int dn = NhanDang.DnTuChu(s, out ngoai);
                    if (dn > 0)
                    {
                        double a = e is DBText ? ((DBText)e).Rotation : TT_GocMText((MText)e); Vector3d v = new Vector3d(Math.Cos(a), Math.Sin(a), 0).TransformBy(m);
                        ChuTho c = new ChuTho(); c.X = p.X; c.Y = p.Y; c.Goc = Math.Atan2(v.Y, v.X); c.Chu = "DN" + dn; c.Loai = "dn"; goc.Dn.Add(c);
                    }
                    else if (NhanDang.NhanChuThich(s) != "")
                    {
                        ChuCt c = new ChuCt(); c.Chu = s; c.Cao = (e is DBText ? ((DBText)e).Height : ((MText)e).TextHeight) * m.GetScale(); c.X = p.X; c.Y = p.Y;
                        TT_NeoTrai(e, m, c); chu.Add(c);
                    }
                    continue;
                }
                BlockReference br = e as BlockReference;
                if (br != null)
                {
                    if (sau >= 5) continue;
                    string ten = TenBlock(br, g.Tr); TT_HinhKhoi con = new TT_HinhKhoi(); Matrix3d mc = m * br.BlockTransform;
                    TT_DuyetHinh(g, goc, con, br.BlockTableRecord, mc, sc, sau + 1, mau, chu, tron);
                    if (con.Co) { h.Them(con.Hop); MauCt k = new MauCt(); k.Ten = ten; k.X = con.Tam.X; k.Y = con.Tam.Y; k.Co = con.Canh; mau.Add(k); }
                    if (NhanDang.TenKhop(ten, g.Qu.KhoiTu)) goc.CoTu = true;
                    if (con.TamPhu) goc.TamPhu = true;
                    continue;
                }
                Circle o = e as Circle;
                if (o != null)
                {
                    double r = o.Radius * m.GetScale(); Point3d c = o.Center.TransformBy(m);
                    if (r * he > 5) { h.TamPhu = true; goc.TamPhu = true; continue; }
                    tron.Add(new double[] { c.X, c.Y, r });
                    if (r * he >= NhanDang.R_VONG_BAO) { vong.Add(new double[] { c.X, c.Y, r }); continue; }
                }
                try { Extents3d x = e.GeometricExtents; x.TransformBy(m); h.Them(x); }
                catch (Autodesk.AutoCAD.Runtime.Exception) { } // đối tượng rỗng, không có hộp
            }
            if (vong.Count == 0) return;
            bool coHinh = h.Co; double canh = h.Canh; Point3d tam = coHinh ? h.Tam : Point3d.Origin;
            foreach (double[] v in vong)
                if (!coHinh || !NhanDang.LaVongBao(v[2] * he, tam.DistanceTo(new Point3d(v[0], v[1], 0)) * he, canh * he)) h.Them(new Extents3d(new Point3d(v[0] - v[2], v[1] - v[2], 0), new Point3d(v[0] + v[2], v[1] + v[2], 0)));
        }

        static double TT_GocMText(MText t) { Vector3d v = t.Direction; return Math.Atan2(v.Y, v.X); }

        // mép trái, giữa chữ (chữ căn giữa / phải: điểm chèn không nằm ở mép trái)
        static void TT_NeoTrai(Entity e, Matrix3d m, ChuCt c)
        {
            try
            {
                Extents3d x = e.GeometricExtents; x.TransformBy(m); c.X = x.MinPoint.X;
                c.Y = e is MText ? x.MaxPoint.Y - c.Cao / 2 : (x.MinPoint.Y + x.MaxPoint.Y) / 2;
            }
            catch (Autodesk.AutoCAD.Runtime.Exception) { }
        }

        static void TT_ThemChuThich(List<ChuCt> ds, string chu, Entity e, bool trongKhung)
        {
            ChuCt c = new ChuCt(); c.Chu = chu; c.TrongKhung = trongKhung; c.Cao = e is DBText ? ((DBText)e).Height : ((MText)e).TextHeight;
            Point3d p = e is DBText ? ((DBText)e).Position : ((MText)e).Location; c.X = p.X; c.Y = p.Y;
            TT_NeoTrai(e, Matrix3d.Identity, c); ds.Add(c);
        }

        /// Chữ chỉ ghi cỡ ống ⇒ ChuTho "dn" đặt ở TÂM chữ, hướng thật; MText nhiều dòng: mỗi dòng có cỡ một ChuTho. false = không phải chữ cỡ ống.
        static bool TT_GomChuDn(TT_GomQuet g, Entity e, string chu, Point3d p)
        {
            bool ngoai, co = false;
            foreach (string s in chu.Split('\n')) if (NhanDang.DnTuChu(s, out ngoai) > 0) co = true;
            if (!co) return false;
            int t = TT_TimTang(g.Dq, p);
            if (t < 0) return true;
            DBText dt = e as DBText;
            if (dt != null) { double[] k = TT_HopChu(g.Dq, t, e); TT_ThemChuDn(g, t, chu, p, k, dt.Rotation); return true; }
            int so = 0;
            using (DBObjectCollection manh = new DBObjectCollection()) try
            {
                e.Explode(manh);
                foreach (DBObject o in manh)
                {
                    DBText d = o as DBText;
                    if (d != null && NhanDang.DnTuChu(d.TextString, out ngoai) > 0) { TT_ThemChuDn(g, t, d.TextString, d.Position, TT_HopChu(g.Dq, t, d), d.Rotation); so++; }
                }
            }
            catch (Autodesk.AutoCAD.Runtime.Exception) { }
            finally { foreach (DBObject o in manh) o.Dispose(); }
            if (so == 0) // một dòng bị tách theo định dạng ("DN" + "25")
                foreach (string s in chu.Split('\n')) if (NhanDang.DnTuChu(s, out ngoai) > 0) { TT_ThemChuDn(g, t, s, p, TT_HopChu(g.Dq, t, e), TT_GocMText((MText)e)); break; }
            return true;
        }

        static void TT_ThemChuDn(TT_GomQuet g, int t, string chu, Point3d p, double[] hop, double goc)
        {
            bool ngoai; int dn = NhanDang.DnTuChu(chu, out ngoai);
            ChuTho c = new ChuTho(); c.Tang = t; c.Loai = "dn"; c.Goc = goc; c.Chu = ngoai ? "DN" + dn : chu.Trim();
            if (ngoai) g.Ngoai0["chữ \"" + chu.Trim() + "\" ⇒ DN" + dn] = true;
            if (hop != null) { c.X = (hop[0] + hop[2]) / 2; c.Y = (hop[1] + hop[3]) / 2; } else TT_HeChung(g.Dq, t, p, out c.X, out c.Y);
            g.Dq.Chu.Add(c);
            ChuNd n = new ChuNd(); n.Tang = t; n.X = c.X; n.Y = c.Y; n.Goc = goc; n.Dn = dn; g.Nd.Chu.Add(n);
        }

        const double TT_DUOI_CHU = 2; // m, đuôi mũi chỉ cách chữ của nó

        // chữ của lúc dựng đồ thị (c) và của lúc nhận dạng (n) dùng chung một danh sách đầu mũi
        static void TT_GhepMui(TT_GomQuet g, ChuTho c, ChuNd n, List<MuiNd> mui) { n.Mui = mui; g.ChuMui.Add(new KeyValuePair<ChuTho, List<MuiNd>>(c, mui)); }

        /// Chữ cỡ ống có mũi chỉ ⇒ ghi các đầu mũi, nhận ống xong mới dời chữ về đó; câu "Trục đứng DN…" có mũi chỉ ⇒ trả về cỡ ống đứng; câu chỉ cụm bơm, họng tiếp nước ⇒ ChuTho "bom" / "tiep_nuoc" / "xa" tại từng đầu mũi, không có mũi thì tại tâm chữ.
        static List<MuiNd> TT_DocMui(TT_GomQuet g)
        {
            DuLieuQuet dq = g.Dq; List<MuiNd> truc = new List<MuiNd>(); HashSet<TT_ChuCad> coMui = new HashSet<TT_ChuCad>();
            foreach (Entity e in g.Mui)
            {
                Leader ld = e as Leader; MLeader ml = e as MLeader;
                if (ld != null)
                {
                    if (ld.NumVertices < 2) continue;
                    bool sat = false; int t = TT_TimTang(dq, ld.VertexAt(0)); TT_ChuCad c = t < 0 ? null : TT_ChuCuaMui(g, ld, t, out sat);
                    if (c == null) continue;
                    if (sat) c.Mui.Add(TT_DauMui(dq, t, ld.VertexAt(0), e)); // đuôi xa chữ: có thể là mũi của việc khác, đừng kéo chữ đang nằm đúng cạnh ống
                    coMui.Add(c); TT_ThemMui(g, truc, t, ld.VertexAt(0), c.Chu, e);
                }
                else if (ml.ContentType == ContentType.MTextContent)
                {
                    string chu = ml.MText.Text; bool co = false;
                    if (NhanDang.DnTruc(chu) == 0 && NhanDang.LoaiNuoc(chu) == "") { TT_NhanMLeader(g, ml, chu); continue; }
                    foreach (int i in ml.GetLeaderIndexes()) foreach (int j in ml.GetLeaderLineIndexes(i))
                    { Point3d p = ml.GetFirstVertex(j); int t = TT_TimTang(dq, p); if (t >= 0) { co = true; TT_ThemMui(g, truc, t, p, chu, e); } }
                    if (!co) { int t = TT_TimTang(dq, ml.MText.Location); if (t >= 0) { TT_ThemNuoc(g, t, ml.MText.Location, chu); TT_ThemTrucRoi(g, t, ml.MText, ml.MText.Location, chu); } }
                }
            }
            foreach (TT_ChuCad c in g.ChuTat)
            {
                if (!coMui.Contains(c)) TT_ThemTrucRoi(g, TT_TimTang(dq, c.P), c.E, c.P, c.Chu);
                int t = NhanDang.LoaiNuoc(c.Chu) == "" || coMui.Contains(c) ? -1 : TT_TimTang(dq, c.P, TT_CHU_NGOAI);
                if (t < 0) continue;
                double[] k = TT_HopChu(dq, t, c.E); TangQuet q = dq.Tang[t];
                TT_ThemNuoc(g, t, k == null ? c.P : new Point3d((k[0] + k[2]) / 2 / dq.HeSoMet + q.GocX, (k[1] + k[3]) / 2 / dq.HeSoMet + q.GocY, 0), c.Chu);
            }
            return truc;
        }

        /// MLeader chỉ ghi cỡ ống: chữ cỡ ống đặt ở các đầu mũi.
        static void TT_NhanMLeader(TT_GomQuet g, MLeader ml, string chu)
        {
            DuLieuQuet dq = g.Dq; MText mt = ml.MText; int t = TT_TimTang(dq, mt.Location), so = dq.Chu.Count, soNd = g.Nd.Chu.Count; bool ngoai; List<MuiNd> mui = new List<MuiNd>();
            foreach (int i in ml.GetLeaderIndexes()) foreach (int j in ml.GetLeaderLineIndexes(i)) { Point3d p = ml.GetFirstVertex(j); int tm = TT_TimTang(dq, p); if (tm >= 0) mui.Add(TT_DauMui(dq, tm, p, ml)); }
            if (t < 0 && mui.Count > 0) t = mui[0].Tang; // chữ viết ngoài khung, mũi chỉ vào trong
            if (t < 0) return;
            foreach (string s in chu.Split('\n')) if (NhanDang.DnTuChu(s, out ngoai) > 0) TT_ThemChuDn(g, t, s, mt.Location, TT_HopChu(dq, t, mt), TT_GocMText(mt));
            g.Nd.ChuMl.AddRange(g.Nd.Chu.GetRange(soNd, g.Nd.Chu.Count - soNd)); g.Nd.Chu.RemoveRange(soNd, g.Nd.Chu.Count - soNd);
            if (dq.Chu.Count == so + 1) TT_GhepMui(g, dq.Chu[so], g.Nd.ChuMl[g.Nd.ChuMl.Count - 1], mui);
        }

        static MuiNd TT_DauMui(DuLieuQuet dq, int t, Point3d p, Entity e) { MuiNd m = new MuiNd(); m.Tang = t; m.Handle = e.Handle.ToString(); TT_HeChung(dq, t, p, out m.X, out m.Y); return m; }

        static void TT_ThemMui(TT_GomQuet g, List<MuiNd> truc, int t, Point3d p, string chu, Entity e)
        {
            MuiNd m = TT_DauMui(g.Dq, t, p, e); m.Dn = NhanDang.DnTruc(chu); m.Chinh = NhanDang.LaTrucChinh(chu);
            if (m.Dn > 0) truc.Add(m);
            TT_ThemNuoc(g, t, p, chu);
        }

        static void TT_ThemTrucRoi(TT_GomQuet g, int t, Entity e, Point3d p, string chu)
        {
            if (t < 0 || NhanDang.DnTruc(chu) == 0) return;
            ChuTho c = new ChuTho(); c.Tang = t; c.Chu = chu; c.Loai = "truc"; c.Hop = TT_HopChu(g.Dq, t, e); c.Goc = e is MText ? TT_GocMText((MText)e) : ((DBText)e).Rotation;
            if (c.Hop != null) { c.X = (c.Hop[0] + c.Hop[2]) / 2; c.Y = (c.Hop[1] + c.Hop[3]) / 2; } else TT_HeChung(g.Dq, t, p, out c.X, out c.Y);
            g.TrucRoi.Add(c);
        }

        static void TT_ThemNuoc(TT_GomQuet g, int t, Point3d p, string chu)
        {
            ChuTho c = new ChuTho(); c.Loai = NhanDang.LoaiNuoc(chu); c.Tang = t; c.Chu = chu.Trim(); TT_HeChung(g.Dq, t, p, out c.X, out c.Y);
            if (c.Loai != "") g.Dq.Chu.Add(c);
        }

        /// Chữ của mũi chỉ kiểu Leader: Annotation nếu còn, không thì chữ gần đuôi nhất (bản vẽ thật thường đã mất liên kết). sat = còn liên kết, hoặc đuôi cách chữ không quá một chiều cao chữ.
        static TT_ChuCad TT_ChuCuaMui(TT_GomQuet g, Leader ld, int t, out bool sat)
        {
            sat = true;
            TT_ChuCad tot = null; double dTot = TT_DUOI_CHU, x, y, he = g.Dq.HeSoMet; Point3d q = ld.VertexAt(ld.NumVertices - 1); ObjectId an = ld.Annotation;
            if (!an.IsNull) { tot = g.ChuTat.Find(delegate(TT_ChuCad c) { return c.E.ObjectId == an; }); if (tot != null) return tot; }
            TT_HeChung(g.Dq, t, q, out x, out y); sat = false;
            foreach (TT_ChuCad c in g.ChuTat)
            {
                MText m = c.E as MText; DBText d = c.E as DBText; double cao = m != null ? m.TextHeight : d.Height;
                // lọc thô, khỏi đo hình mọi chữ trong bản vẽ
                double tam = TT_DUOI_CHU / he + (m != null ? Math.Max(m.Width, m.ActualWidth) + m.ActualHeight : 2 * cao * (d.TextString.Length + 1));
                if (Math.Abs(c.P.X - q.X) > tam || Math.Abs(c.P.Y - q.Y) > tam) continue;
                double[] k = TT_HopChu(g.Dq, t, c.E); if (k == null) continue;
                double kc = NhanDang.KcDuoi(x, y, k, cao * he, m != null ? TT_GocMText(m) : d.Rotation);
                if (kc < dTot) { dTot = kc; tot = c; sat = kc <= cao * he; }
            }
            return tot;
        }

        static void TT_GomKhoi(TT_GomQuet g, BlockReference br, Dictionary<string, string> xd, string layer)
        {
            DuLieuQuet dq = g.Dq;
            BlockTableRecord btr = (BlockTableRecord)g.Tr.GetObject(br.BlockTableRecord, OpenMode.ForRead);
            if (btr.IsFromExternalReference || btr.IsDependent) { dq.SoXref++; return; }
            if (br is MInsertBlock) { dq.SoMInsert++; return; }
            string ma = TT_MaKhoi(br, g.Bc), ten = TenBlock(br, g.Tr);
            double sc = Math.Abs(br.ScaleFactors.X);
            TT_KhoiCad c = new TT_KhoiCad(); c.Br = br; c.Xd = xd; c.Hinh = TT_DocHinh(g, br.BlockTableRecord, sc);
            // block của chính plugin (tên có trong danh mục): điểm chèn là tâm. Block người dùng gán mã thì điểm chèn vẫn có thể ở xa hình
            bool theoHinh = c.Hinh.Co && !c.Hinh.Lon && (ma == null || TimMa(g.Bc.Dm, ten) == null);
            Point3d p = theoHinh ? c.Hinh.Tam.TransformBy(br.BlockTransform) : br.Position;
            KhoiNd k = new KhoiNd(); k.Ten = ten ?? ""; k.Layer = layer; k.Ma = ma; k.Co = c.Hinh.Lon ? NhanDang.CO_LON : c.Hinh.Canh * sc * dq.HeSoMet; k.R = c.Hinh.R * sc * dq.HeSoMet;
            k.TamPhu = c.Hinh.TamPhu; k.CoTu = c.Hinh.CoTu;
            MauCt mau = new MauCt(); mau.Ten = k.Ten; mau.X = p.X; mau.Y = p.Y; mau.Co = c.Hinh.Canh * sc; g.MauCt.Add(mau);
            k.Tang = TT_TimTang(dq, p);
            if (k.Tang < 0) return;
            TT_HeChung(dq, k.Tang, p, out k.X, out k.Y);
            if (theoHinh && c.Hinh.Chua(btr.Origin)) TT_HeChung(dq, k.Tang, br.Position, out k.XChen, out k.YChen);
            int loaiVan = ma == null ? -1 : ma.StartsWith("SPR_VAN_OSY", StringComparison.Ordinal) ? 0 : ma == "SPR_VAN_XK" ? 1 : ma == "DH_AP" ? 2 : -1; if (loaiVan >= 0) dq.VanMb.Add(new double[] { k.X, k.Y, k.Tang, loaiVan });
            if (ma == "SPR_VAN_BD" || ma == "SPR_CTDC") { dq.UngVienNguon.Add(new double[] { k.X, k.Y, k.Tang, ma == "SPR_CTDC" ? 1 : 0 }); return; }
            k.XdDau = xd.ContainsKey("k") && TT_NhanK(br, xd, g.Bc, g.Qu) == 0;
            k.XdDung = string.Equals(layer, TT_LAYER_ONGDUNG, StringComparison.OrdinalIgnoreCase) || xd.ContainsKey("dung");
            g.Khoi.Add(c); g.Nd.Khoi.Add(k);
        }

        static void TT_DoKhoi(TT_GomQuet g, TT_KhoiCad c, KhoiNd b, HashSet<string> daBao)
        {
            DuLieuQuet dq = g.Dq; BlockReference br = c.Br; Dictionary<string, string> xd = c.Xd; Transaction tr = g.Tr;
            string ma = b.Ma, tenGoc = b.Ten;
            if (b.Nhan.StartsWith("dau", StringComparison.Ordinal))
            {
                DauTho d = new DauTho();
                d.Handle = br.Handle.ToString(); d.Tang = b.Tang; d.X = b.X; d.Y = b.Y; d.Ma = ma ?? ""; d.Ten = tenGoc;
                Point3d p = br.Position;
                double z = TT_SoXd(xd, "z");
                if (!double.IsNaN(z)) { d.Z = z; d.NguonZ = "xdata"; }
                else if (Math.Abs(p.Z) > 1e-9) { d.Z = p.Z * dq.HeSoMet; d.NguonZ = "z"; }
                d.Huong = b.Nhan == "dau_len" ? 1 : b.Nhan == "dau_ngang" ? 2 : 0;
                double k = KGhiChu.TrongMien(TT_SoXd(xd, "k"));
                bool saiK = xd.ContainsKey("k") && double.IsNaN(k); // bản trước 23/12 có thể đã ghi "80 lpm" thành 80 dạng lõi
                if (!double.IsNaN(k)) { d.K = k; d.NguonK = "xdata"; }
                else
                {
                    double kNhan = double.NaN; // thuộc tính tag khác mà giá trị là nhãn K ("K80"): dùng khi không có tag K
                    foreach (ObjectId aid in br.AttributeCollection)
                    {
                        AttributeReference ar = tr.GetObject(aid, OpenMode.ForRead) as AttributeReference;
                        if (ar == null) continue;
                        string tag = ar.Tag.ToUpperInvariant();
                        if (tag != "K" && tag != "K_FACTOR" && tag != "HE_SO_K" && tag != "K_GPM")
                        {
                            if (double.IsNaN(kNhan)) kNhan = KGhiChu.DocNhan(ar.TextString);
                            continue;
                        }
                        double kk = KGhiChu.DocThuocTinh(tag, ar.TextString);
                        if (!double.IsNaN(kk)) { d.K = kk; d.NguonK = "thuoc_tinh"; break; }
                        if (ar.TextString.Trim() != "") saiK = true;
                    }
                    if (d.NguonK == "" && !double.IsNaN(kNhan)) { d.K = kNhan; d.NguonK = "thuoc_tinh"; }
                    if (d.NguonK == "") { double kt = KGhiChu.DocTen(tenGoc); if (!double.IsNaN(kt)) { d.K = kt; d.NguonK = "ten_block"; } }
                }
                if (saiK) dq.SoKSai++;
                dq.Dau.Add(d);
                return;
            }
            if (b.Nhan == "tu")
            {
                HongTho h = new HongTho();
                h.Handle = br.Handle.ToString(); h.Tang = b.Tang; h.X = b.X; h.Y = b.Y; h.Dn = TT_DnXd(xd);
                dq.Hong.Add(h);
                return;
            }
            if (b.Nhan == "dung")
            {
                double r = b.R > 0 ? b.R : b.Co <= 2 * NhanDang.R_DUNG_MAX ? b.Co / 2 : 0;
                if (!b.XdDung) { NhanDang.ThemDung(dq, br.Handle.ToString(), b.Tang, b.X, b.Y, r, b.MayDoan); return; }
                OngDungTho o = new OngDungTho();
                o.Handle = br.Handle.ToString(); o.Tang = b.Tang; o.X = b.X; o.Y = b.Y; o.R = r;
                string v; o.Ten = xd.TryGetValue("dung", out v) ? v.Trim() : "";
                o.Dn = TT_DnXd(xd); o.DnXd = o.Dn > 0;
                dq.OngDung.Add(o);
                return;
            }
            if (b.Nhan == "khong" && ma == null) return; // người dùng bỏ
            if (!c.Hinh.Lon)
                foreach (ChuTho n in c.Hinh.Dn) // chữ cỡ ống nằm trong block
                {
                    Vector3d v = new Vector3d(Math.Cos(n.Goc), Math.Sin(n.Goc), 0).TransformBy(br.BlockTransform);
                    ChuTho m = new ChuTho(); m.Tang = b.Tang; m.Chu = n.Chu; m.Loai = "dn"; m.Goc = Math.Atan2(v.Y, v.X);
                    TT_HeChung(dq, b.Tang, new Point3d(n.X, n.Y, 0).TransformBy(br.BlockTransform), out m.X, out m.Y); dq.Chu.Add(m);
                }
            if (NhanDang.LaLayerOng(b.Layer, g.Qu)) { dq.SoOngTrongBlock++; return; }
            if (ma == null && CoThietBi(br.BlockTableRecord, g.Bc))
            {
                dq.SoDauTrongBlock++;
                if (daBao.Add(tenGoc)) dq.CanhBao.Add("Block \"" + tenGoc + "\" chứa thiết bị (có thể đầu phun) — không đọc bên trong: EXPLODE rồi quét lại.");
            }
        }

        static string TT_MaKhoi(BlockReference br, BoiCanh bc) { try { return MaThietBi(br, bc); } catch (System.Exception) { return null; } }

        static bool TT_LaDau(string ma, string ten, TT_QuyUoc qu)
        {
            return ma != null ? ma.StartsWith("SPR_DAU_", StringComparison.OrdinalIgnoreCase) : NhanDang.TenKhop(ten, qu.KhoiDau);
        }

        static bool TT_LaTu(string ma, string ten, TT_QuyUoc qu) { return ma != null ? ma == "HVT_TU" : NhanDang.TenKhop(ten, qu.KhoiTu); }

        static bool TT_LaDung(string layer, Dictionary<string, string> xd, string ten, TT_QuyUoc qu)
        {
            return string.Equals(layer, TT_LAYER_ONGDUNG, StringComparison.OrdinalIgnoreCase) || xd.ContainsKey("dung") || ten == "NUOC_TRUC_DUNG" || NhanDang.TenKhop(ten, qu.KhoiDung);
        }

        /// Đối tượng nhận K (PCCC_TT_GAN, lúc quét): 1 = đầu phun; 0 = block lạ, có XData k thì quét là đầu phun; -1 = không nhận: không phải block, Xref,
        /// MINSERT, tủ họng, ống đứng, thiết bị khác, block chứa thiết bị.
        static int TT_NhanK(Entity e, Dictionary<string, string> xd, BoiCanh bc, TT_QuyUoc qu)
        {
            BlockReference br = e as BlockReference;
            if (br == null || br is Table || br is MInsertBlock || ((BlockTableRecord)bc.Tr.GetObject(br.BlockTableRecord, OpenMode.ForRead)).IsFromExternalReference) return -1;
            string ma = TT_MaKhoi(br, bc), ten = TenBlock(br, bc.Tr);
            if (TT_LaDau(ma, ten, qu)) return 1;
            return ma != null || TT_LaTu(ma, ten, qu) || TT_LaDung(br.Layer ?? "", xd, ten, qu) || CoThietBi(br.BlockTableRecord, bc) ? -1 : 0;
        }

        const double TT_CHU_NGOAI = 5; // m: họng tiếp nước, ống xả ở mép nhà, chữ của nó hay nằm ngoài khung tầng; bộ dựng đồ thị chỉ lấy đầu ống cách chữ không quá chừng ấy

        /// Tầng đầu tiên có khung chứa điểm (khung null = cả bản vẽ); không có ⇒ tầng đầu tiên có khung cách điểm không quá ngoai (m); vẫn không ⇒ −1.
        static int TT_TimTang(DuLieuQuet dq, Point3d p, double ngoai = 0)
        {
            for (int i = 0; i < dq.Tang.Count; i++)
            {
                double[] k = dq.Tang[i].Khung;
                if (k == null || (p.X >= k[0] && p.X <= k[2] && p.Y >= k[1] && p.Y <= k[3])) return i;
            }
            double r = ngoai / dq.HeSoMet;
            return ngoai <= 0 ? -1 : dq.Tang.FindIndex(t => p.X >= t.Khung[0] - r && p.X <= t.Khung[2] + r && p.Y >= t.Khung[1] - r && p.Y <= t.Khung[3] + r);
        }

        /// WCS (đơn vị bản vẽ) ⇒ hệ chung (m) của tầng t.
        static void TT_HeChung(DuLieuQuet dq, int t, Point3d p, out double x, out double y)
        {
            TangQuet tq = dq.Tang[t];
            x = (p.X - tq.GocX) * dq.HeSoMet; y = (p.Y - tq.GocY) * dq.HeSoMet;
        }

        /// Hình bao chữ, song song trục, hệ chung (m); AutoCAD không tính được (chữ rỗng, thiếu font) ⇒ null.
        /// MText: GeometricExtents là KHUNG kéo lúc vẽ, thường rộng hơn chữ ⇒ tách tạm thành từng dòng chữ (Explode, không ghi bản vẽ) rồi lấy bao chung.
        static double[] TT_HopChu(DuLieuQuet dq, int t, Entity e)
        {
            using (DBObjectCollection dong = new DBObjectCollection()) try
            {
                Extents3d h = new Extents3d();
                if (e is MText) { e.Explode(dong); foreach (DBObject o in dong) h.AddExtents(((Entity)o).GeometricExtents); }
                else h = e.GeometricExtents;
                double[] k = new double[4];
                TT_HeChung(dq, t, h.MinPoint, out k[0], out k[1]); TT_HeChung(dq, t, h.MaxPoint, out k[2], out k[3]);
                return k;
            }
            catch (Autodesk.AutoCAD.Runtime.Exception) { return null; }
            finally { foreach (DBObject o in dong) o.Dispose(); }
        }

        static double TT_SoXd(Dictionary<string, string> xd, string khoa)
        {
            string v; double x;
            if (!xd.TryGetValue(khoa, out v)) return double.NaN;
            return double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out x) ? x : double.NaN;
        }

        static int TT_DnXd(Dictionary<string, string> xd)
        {
            double x = TT_SoXd(xd, "dn");
            return double.IsNaN(x) || x <= 0 ? 0 : (int)Math.Round(x);
        }
    }
}
