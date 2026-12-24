// PCCC_TT_SODOBOM: sơ đồ nguyên lý cụm bơm (HinhBom) + bảng BƠM CHỮA CHÁY, từ kết quả tính của phiên thủy lực, vẽ lên ModelSpace tại điểm người dùng chọn.
using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan.ThuyLuc;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        [CommandMethod("PCCC_TT_SODOBOM")]
        public void TT_LenhSoDoBom() { TT_ChayTl("PCCC_TT_SODOBOM", TT_SoDoBom); }

        static void TT_SoDoBom()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            if (!TT_KiemPhien(doc)) return;
            Editor ed = doc.Editor; Database db = doc.Database;
            KetQuaMang kq = PhienThuyLuc.KetQua;
            if (kq == null || kq.Loi.Count > 0 || PhienThuyLuc.DauVao == null || PhienThuyLuc.Mang == null)
            { TT_BaoTl(ed, "Lỗi: chưa có kết quả tính hợp lệ — bấm Tính trong cửa sổ PCCC_TINHTOAN rồi vẽ sơ đồ bơm."); return; }
            SoLieuBom sl = SoLieuBom.Tu(PhienThuyLuc.Mang, kq, PhienThuyLuc.DauVao);
            HinhBom h = HinhBom.Tao(sl);
            bool enter;
            Point3d goc = TT_HoiDiem(ed, "Điểm đặt sơ đồ nguyên lý bơm (góc trên trái): ", false, out enter);
            KiemDonVi(doc);
            double caoIn = PhienThuyLuc.SoThamSo("TL_SD_CAO_CHU", 2.5), caoChu = caoIn / 1000.0 * PhienThuyLuc.SoThamSo("TL_SD_TI_LE", 100) / HeSoMet(db);
            if (!(caoChu > 0)) caoChu = 2.5 / 1000.0 * 100 / HeSoMet(db);
            double k = caoChu / HinhBom.CAO;
            Dictionary<string, string> dau = new Dictionary<string, string>();
            dau["sodo"] = "bom"; // khoá "sodo": lần quét ống sau bỏ qua, như sơ đồ không gian

            int ve, xoa;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                TT_DamBaoApp(db, tr);
                xoa = TT_XoaTheoDau(db, tr, "sodo", "bom");
                foreach (KeyValuePair<string, short> l in HinhBom.MauLop) TT_DamBaoLayerSoDo(db, tr, l.Key, l.Value, LineWeight.ByLineWeightDefault, "Continuous");
                ObjectId kieu = DamBaoKieuChu(db, tr);
                List<Entity> ds = new List<Entity>();
                foreach (NetBom n in h.Net)
                {
                    Entity e; int c = n.P.Length / 2;
                    if (n.To) // Solid: đỉnh 3, 4 đảo so với đa giác
                    {
                        Point3d[] p = new Point3d[4];
                        for (int i = 0; i < 4; i++) { int j = c == 4 && i > 1 ? 5 - i : Math.Min(i, c - 1); p[i] = new Point3d(n.P[2 * j], n.P[2 * j + 1], 0); }
                        e = new Solid(p[0], p[1], p[2], p[3]);
                    }
                    else
                    {
                        Polyline pl = new Polyline();
                        for (int i = 0; i < c; i++) pl.AddVertexAt(i, new Point2d(n.P[2 * i], n.P[2 * i + 1]), 0, 0, 0);
                        pl.Closed = n.Kin;
                        e = pl;
                    }
                    TT_ByLayer(e, n.Lop); ds.Add(e);
                }
                foreach (CungBom c in h.Cung)
                {
                    Point3d tam = new Point3d(c.X, c.Y, 0);
                    Entity e = c.Den - c.Tu >= 360 ? (Entity)new Circle(tam, Vector3d.ZAxis, c.R) : new Arc(tam, c.R, c.Tu * Math.PI / 180, c.Den * Math.PI / 180);
                    TT_ByLayer(e, c.Lop); ds.Add(e);
                }
                foreach (ChuBom c in h.Chu)
                    ds.Add(TT_Chu(c.X, c.Y, c.Chu, c.Cao, c.Goc * Math.PI / 180, c.Lop, kieu, c.Giua ? TextHorizontalMode.TextCenter : TextHorizontalMode.TextLeft,
                        c.Giua ? TextVerticalMode.TextVerticalMid : TextVerticalMode.TextBase));

                Matrix3d doi = Matrix3d.Displacement(goc - new Point3d(HinhBom.X_TRAI * k, h.YTren * k, 0)) * Matrix3d.Scaling(k, Point3d.Origin);
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                foreach (Entity e in ds)
                {
                    ms.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true);
                    DBText t = e as DBText;
                    if (t != null && t.HorizontalMode != TextHorizontalMode.TextLeft) t.AdjustAlignment(db);
                    e.TransformBy(doi);
                    TT_GhiXData(db, tr, e, dau);
                }
                List<TKPCCC.TinhToan.BangKq> bang = new List<TKPCCC.TinhToan.BangKq>();
                bang.Add(HinhBom.Bang(sl.Bom));
                ve = ds.Count + TT_VeCacBang(db, tr, bang, new Point3d(HinhBom.X_BANG, h.YBang, 0).TransformBy(doi), caoChu, "PCCC_TT_SD_BANG", dau);
                tr.Commit();
            }
            TT_In(ed, "SODOBOM", "ve=" + ve + " xoa=" + xoa + " ra=" + sl.Ra.Count + " dn_hut=" + sl.DnHut + " dn_day=" + sl.DnDay + " dn_gop=" + sl.DnGop
                + " q=" + TKPCCC.TinhToan.SoVn.Inv(sl.Bom.Q, 2) + " h=" + TKPCCC.TinhToan.SoVn.Inv(sl.Bom.H, 2) + " be=" + TKPCCC.TinhToan.SoVn.Inv(sl.Bom.VBe, 2));
            PhienThuyLuc.XongLenh("Đã vẽ sơ đồ nguyên lý bơm và bảng bơm chữa cháy" + (xoa > 0 ? ", thay hình vẽ lần trước." : "."));
        }
    }
}
