// PCCC_TT_SODOKG: sơ đồ không gian = TRỤC ĐO XIÊN 2D vẽ thẳng entity lên ModelSpace tại điểm người dùng chọn + bảng NÚT / ĐOẠN / TỔNG (+ PHƯƠNG ÁN)
// (mục 5.4 KE_HOACH_THUY_LUC). Không vẽ 3D thật, không đổi view, không chèn block thư viện (ký hiệu bằng Line ⇒ không bị thống kê là thiết bị).
using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        [CommandMethod("PCCC_TT_SODOKG")]
        public void TT_LenhSoDo() { Chay(TT_SoDo); }

        static void TT_SoDo()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            if (!TT_KiemPhien(doc)) return;
            Editor ed = doc.Editor; Database db = doc.Database;
            if (PhienThuyLuc.Mang == null || PhienThuyLuc.Mang.Doan.Count == 0) { ed.WriteMessage("\n[TKPCCC] Lỗi: mạng ống trống — không có gì để vẽ (kiểm layer ống / khung tầng rồi quét lại)."); return; }
            KetQuaMang kq = PhienThuyLuc.KetQua;
            bool coKq = kq != null && kq.Loi.Count == 0;
            if (!coKq) ed.WriteMessage("\n[TKPCCC] Cảnh báo: chưa có kết quả tính hợp lệ — vẽ CHỈ MẠNG (màu theo DN, không số nút, không bảng).");
            PhepChieu pc = PhienThuyLuc.PhepChieuSoDo();
            double dz = PhienThuyLuc.DzTang(pc);
            MoHinh3D mh = MoHinhThuyLuc.Tao(PhienThuyLuc.Mang, coKq ? kq : null, dz);
            string pa = coKq && !string.IsNullOrEmpty(kq.Ten) ? kq.Ten : "chinh";
            Dictionary<string, string> dau = new Dictionary<string, string>();
            dau["sodo"] = "thuyluc"; dau["pa"] = pa;
            bool enter;
            Point3d goc = TT_HoiDiem(ed, "Điểm đặt sơ đồ (góc dưới trái): ", false, out enter);
            KiemDonVi(doc); // trước mọi phép đổi m -> đơn vị bản vẽ (Lenh.cs)
            double heSo = HeSoMet(db);
            // cao chữ = cao in × mẫu số tỉ lệ (đơn vị bản vẽ)
            double caoChu = PhienThuyLuc.SoThamSo("TL_SD_CAO_CHU", 2.5) / 1000.0 * PhienThuyLuc.SoThamSo("TL_SD_TI_LE", 100) / heSo;
            if (!(caoChu > 0)) caoChu = 2.5 / 1000.0 * 100 / heSo;

            int ve, xoa, soBang = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                TT_DamBaoApp(db, tr);
                xoa = TT_XoaTheoDau(db, tr, "pa", pa);
                Extents3d hop;
                ve = TT_VeMoHinh(db, tr, mh, pc, goc, caoChu, dau, coKq, out hop);
                if (coKq && kq.So != null)
                {
                    BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                    BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                    ObjectId lopBang = TT_DamBaoLayerSoDo(db, tr, "PCCC_TT_SD_BANG", 7, LineWeight.ByLineWeightDefault, "Continuous");
                    double x = hop.MaxPoint.X + 10 * caoChu, y = hop.MaxPoint.Y;
                    string[] ten = { "NÚT", "ĐOẠN", "TỔNG", "PHƯƠNG ÁN" };
                    foreach (string t in ten)
                    {
                        BangKq b = null;
                        foreach (BangKq bb in kq.So.Bang) if (bb.Ten == t) { b = bb; break; }
                        if (b == null) continue;
                        ObjectId id = TT_VeBang(db, tr, ms, b, new Point3d(x, y, 0), caoChu, lopBang, dau);
                        soBang++;
                        Table tb = (Table)tr.GetObject(id, OpenMode.ForRead);
                        double day = double.NaN;
                        try { day = tb.GeometricExtents.MinPoint.Y; } catch (System.Exception) { }
                        y = (double.IsNaN(day) ? y - tb.Height : day) - 5 * caoChu;
                    }
                }
                tr.Commit();
            }
            int nut = 0, doan = 0;
            foreach (NutMang n in PhienThuyLuc.Mang.Nut) if (n.Nhan != "") nut++;
            if (coKq) { HashSet<int> d = new HashSet<int>(); foreach (KqDoan k in kq.Doan) if (k.Doan >= 0) d.Add(k.Doan); doan = d.Count; }
            TT_In(ed, "SODO", "ve=" + (ve + soBang) + " xoa=" + xoa + " nut=" + nut + " doan=" + doan + " bang=" + soBang + " pa=" + pa);
        }

        /// Vẽ mô hình (mục 5.3): Net3 ⇒ Line; ký hiệu ⇒ Line theo NetKyHieu; Nhan3 ⇒ DBText (+ Circle khi KhungTron); Net3.Nhan ⇒ chữ song song đoạn;
        /// VungDaGiac3 ⇒ Polyline kín nét đứt + MText. Hộp bao hình (kể cả chữ) có góc dưới trái tại goc. Trả số entity; hop = hộp bao.
        static int TT_VeMoHinh(Database db, Transaction tr, MoHinh3D mh, PhepChieu pc, Point3d goc, double caoChu, out Extents3d hop)
        {
            KetQuaMang kq = PhienThuyLuc.KetQua;
            bool coKq = kq != null && kq.Loi.Count == 0;
            Dictionary<string, string> dau = new Dictionary<string, string>();
            dau["sodo"] = "thuyluc"; dau["pa"] = coKq && !string.IsNullOrEmpty(kq.Ten) ? kq.Ten : "chinh";
            return TT_VeMoHinh(db, tr, mh, pc, goc, caoChu, dau, coKq, out hop);
        }

        static int TT_VeMoHinh(Database db, Transaction tr, MoHinh3D mh, PhepChieu pc, Point3d goc, double caoChu, Dictionary<string, string> dau,
                               bool coKq, out Extents3d hop)
        {
            double heSo = HeSoMet(db);
            pc.TiLe = 1.0 / heSo; pc.DichU = 0; pc.DichV = 0;
            TT_DamBaoApp(db, tr);
            ObjectId kieu = DamBaoKieuChu(db, tr);
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

            // layer (tên đủ) ⇒ màu đối tượng đầu tiên; ống phần tính 0,35 mm; VUNG nét đứt
            Dictionary<string, short> mau = new Dictionary<string, short>(StringComparer.OrdinalIgnoreCase);
            foreach (Net3 n in mh.Net) if (!mau.ContainsKey(n.Lop)) mau[n.Lop] = n.Mau;
            foreach (KyHieu3 k in mh.KyHieu) if (!mau.ContainsKey(k.Lop)) mau[k.Lop] = k.Mau;
            foreach (Nhan3 n in mh.Nhan) if (!mau.ContainsKey(n.Lop)) mau[n.Lop] = n.Mau;
            foreach (VungDaGiac3 v in mh.Vung) if (!mau.ContainsKey(v.Lop)) mau[v.Lop] = v.Mau;
            Dictionary<string, ObjectId> lop = new Dictionary<string, ObjectId>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, short> p in mau)
            {
                if (string.IsNullOrEmpty(p.Key)) continue;
                bool ongTinh = coKq && p.Key.StartsWith("PCCC_TT_SD_ONG_DN", StringComparison.OrdinalIgnoreCase);
                bool vung = p.Key.EndsWith("_VUNG", StringComparison.OrdinalIgnoreCase);
                lop[p.Key] = TT_DamBaoLayerSoDo(db, tr, p.Key, p.Value, ongTinh ? LineWeight.LineWeight035 : LineWeight.ByLineWeightDefault, vung ? "DASHED" : "Continuous");
            }

            List<Entity> ds = new List<Entity>();
            double s = 1.2 * caoChu;
            foreach (Net3 n in mh.Net)
            {
                double u1, v1, u2, v2;
                pc.Chieu(n.X1, n.Y1, n.Z1, out u1, out v1); pc.Chieu(n.X2, n.Y2, n.Z2, out u2, out v2);
                if (Math.Abs(u1 - u2) + Math.Abs(v1 - v2) > 1e-9) ds.Add(TT_Net(u1, v1, u2, v2, n.Lop));
                if (string.IsNullOrEmpty(n.Nhan)) continue;
                double goc_ = Math.Atan2(v2 - v1, u2 - u1);
                if (goc_ > Math.PI / 2) goc_ -= Math.PI; else if (goc_ <= -Math.PI / 2) goc_ += Math.PI;
                double um = (u1 + u2) / 2 - Math.Sin(goc_) * 0.5 * caoChu, vm = (v1 + v2) / 2 + Math.Cos(goc_) * 0.5 * caoChu;
                ds.Add(TT_Chu(um, vm, n.Nhan, caoChu * 0.8, goc_, n.Lop, kieu, TextHorizontalMode.TextCenter, TextVerticalMode.TextBottom));
            }
            foreach (KyHieu3 k in mh.KyHieu)
            {
                double u, v;
                pc.Chieu(k.X, k.Y, k.Z, out u, out v);
                foreach (double[] g in MoHinh3D.NetKyHieu(k.Loai, u, v, s))
                    if (Math.Abs(g[0] - g[2]) + Math.Abs(g[1] - g[3]) > 1e-12) ds.Add(TT_Net(g[0], g[1], g[2], g[3], k.Lop));
            }
            foreach (Nhan3 n in mh.Nhan)
            {
                if (string.IsNullOrEmpty(n.Chu)) continue;
                double u, v;
                pc.Chieu(n.X, n.Y, n.Z, out u, out v);
                if (n.KhungTron)
                {
                    Circle c = new Circle(new Point3d(u, v, 0), Vector3d.ZAxis, 0.9 * caoChu);
                    TT_ByLayer(c, n.Lop);
                    ds.Add(c);
                    ds.Add(TT_Chu(u, v, n.Chu, caoChu * 0.8, 0, n.Lop, kieu, TextHorizontalMode.TextCenter, TextVerticalMode.TextVerticalMid));
                }
                else ds.Add(TT_Chu(u + 0.3 * caoChu, v + 0.3 * caoChu, n.Chu, caoChu, 0, n.Lop, kieu, TextHorizontalMode.TextLeft, TextVerticalMode.TextBase));
            }
            foreach (VungDaGiac3 vg in mh.Vung)
            {
                if (vg.Dinh.Count < 3) continue;
                Polyline pl = new Polyline();
                double uMax = double.MinValue, vMax = double.MinValue, uTai = 0;
                for (int i = 0; i < vg.Dinh.Count; i++)
                {
                    double[] d = vg.Dinh[i];
                    double u, v;
                    pc.Chieu(d[0], d[1], d.Length > 2 ? d[2] : 0, out u, out v);
                    pl.AddVertexAt(i, new Point2d(u, v), 0, 0, 0);
                    if (v > vMax) { vMax = v; uTai = u; }
                    uMax = Math.Max(uMax, u);
                }
                pl.Closed = true;
                TT_ByLayer(pl, vg.Lop);
                // gạch DASHED in đúng cỡ trên giấy: tỉ lệ nét = mẫu số tỉ lệ / hệ số m (= caoChu / cao chữ in), bù LTSCALE; Plinegen để cạnh ngắn vẫn đứt
                double caoIn = PhienThuyLuc.SoThamSo("TL_SD_CAO_CHU", 2.5);
                pl.LinetypeScale = caoChu / (caoIn > 0 ? caoIn : 2.5) / Math.Max(1e-9, db.Ltscale);
                pl.Plinegen = true;
                ds.Add(pl);
                if (!string.IsNullOrEmpty(vg.Nhan))
                {
                    MText mt = new MText();
                    mt.Location = new Point3d(uTai, vMax + 2 * caoChu, 0);
                    mt.TextHeight = caoChu; mt.TextStyleId = kieu;
                    mt.Attachment = AttachmentPoint.BottomLeft;
                    mt.Contents = vg.Nhan.Replace("\\", "\\\\").Replace("{", "\\{").Replace("}", "\\}");
                    TT_ByLayer(mt, vg.Lop);
                    ds.Add(mt);
                }
            }

            // ghi vào ModelSpace ở vị trí tạm, đo hộp bao thật (chữ, vòng tròn) rồi dời cả khối về goc
            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            foreach (Entity e in ds)
            {
                ms.AppendEntity(e);
                tr.AddNewlyCreatedDBObject(e, true);
                DBText t = e as DBText;
                if (t != null && (t.HorizontalMode != TextHorizontalMode.TextLeft || t.VerticalMode != TextVerticalMode.TextBase))
                {
                    try { t.AdjustAlignment(db); } catch (System.Exception) { }
                }
                try
                {
                    Extents3d x = e.GeometricExtents;
                    x0 = Math.Min(x0, x.MinPoint.X); y0 = Math.Min(y0, x.MinPoint.Y); x1 = Math.Max(x1, x.MaxPoint.X); y1 = Math.Max(y1, x.MaxPoint.Y);
                }
                catch (System.Exception) { } // chữ rỗng / không có hình: không vào hộp bao
                TT_GhiXData(db, tr, e, dau);
            }
            if (x0 > x1) { x0 = 0; y0 = 0; x1 = 0; y1 = 0; }
            Matrix3d doi = Matrix3d.Displacement(new Vector3d(goc.X - x0, goc.Y - y0, 0));
            foreach (Entity e in ds) e.TransformBy(doi);
            hop = new Extents3d(new Point3d(goc.X, goc.Y, 0), new Point3d(goc.X + (x1 - x0), goc.Y + (y1 - y0), 0));
            return ds.Count;
        }

        static Line TT_Net(double u1, double v1, double u2, double v2, string lop)
        {
            Line l = new Line(new Point3d(u1, v1, 0), new Point3d(u2, v2, 0));
            TT_ByLayer(l, lop);
            return l;
        }

        static DBText TT_Chu(double u, double v, string chu, double cao, double gocRad, string lop, ObjectId kieu, TextHorizontalMode ngang, TextVerticalMode doc)
        {
            DBText t = new DBText();
            t.TextString = chu; t.Height = cao; t.Rotation = gocRad; t.TextStyleId = kieu;
            t.Position = new Point3d(u, v, 0);
            t.HorizontalMode = ngang; t.VerticalMode = doc;
            if (ngang != TextHorizontalMode.TextLeft || doc != TextVerticalMode.TextBase) t.AlignmentPoint = new Point3d(u, v, 0);
            TT_ByLayer(t, lop);
            return t;
        }

        static void TT_ByLayer(Entity e, string lop)
        {
            e.Layer = string.IsNullOrEmpty(lop) ? "0" : lop;
            e.Color = Color.FromColorIndex(ColorMethod.ByLayer, 256);
            e.Linetype = "ByLayer";
            e.LineWeight = LineWeight.ByLayer;
        }
    }
}
