// Phép tính 14 tăng áp – bù khí — vẽ sơ đồ nguyên lý (SoDoTa) và các bảng kết quả vào model; vẽ lại thì thay bản cũ. C# 5.
using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.TangAp;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        static void TT_TangApVe()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            if (!TT_TaCungBanVe(doc)) throw new System.Exception("số liệu tăng áp quét từ bản vẽ khác (" + PhienTangAp.BanVe + "): quét lại bằng PCCC_TT_TANGAP");
            KqPhienTa kq = PhienTangAp.Tinh();
            if (kq.Loi.Count > 0) { foreach (string l in kq.Loi) ed.WriteMessage("\n[TKPCCC] Chưa tính được: " + l); return; }
            bool enter;
            Point3d goc = TT_HoiDiem(ed, "Điểm đặt sơ đồ nguyên lý (góc trên trái; bảng nằm dưới sơ đồ): ", false, out enter);
            KiemDonVi(doc);
            double cao = 0.25 / HeSoMet(db);                            // chữ in 2,5 mm ở tỉ lệ 1/100, như PCCC_BANG
            cao = TT_HoiSo(ed, "Chiều cao chữ (đơn vị bản vẽ) <" + SoVn.VietGon(cao, 6) + ">: ", "", cao, false, 1e-6, double.NaN);
            HinhPhang h = kq.Hinh;                                      // mm in với chữ cao CHU ⇒ m thật, đơn vị của TT_VeHinhPhang
            double k = cao * HeSoMet(db) / SoDoTa.CHU;
            foreach (NetPhang n in h.Net) { n.Day *= k; foreach (double[] d in n.Dinh) { d[0] *= k; d[1] *= k; } }
            foreach (ChuPhang c in h.Chu) { c.U *= k; c.V *= k; c.Cao *= k; }
            Dictionary<string, string> dau = new Dictionary<string, string>();
            dau["tangap"] = "1";
            int xoa, ve, bang;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                xoa = TT_XoaTheoDau(db, tr, "tangap", "1");
                Extents3d hop;
                ve = TT_VeHinhPhang(db, tr, h, goc, cao, dau, out hop); // vẽ với góc dưới trái tại goc, biết cao rồi dời xuống
                Matrix3d doi = Matrix3d.Displacement(new Vector3d(0, goc.Y - hop.MaxPoint.Y, 0));
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead);
                    if (TT_DocXData(e).ContainsKey("tangap")) { e.UpgradeOpen(); e.TransformBy(doi); }
                }
                bang = TT_VeCacBang(db, tr, kq.So.Bang, new Point3d(goc.X, goc.Y - (hop.MaxPoint.Y - hop.MinPoint.Y) - 8 * cao, 0), cao, "PCCC_TT_BANG", dau);
                tr.Commit();
            }
            TT_In(ed, "TANGAP_VE", "ve=" + ve + " bang=" + bang + " xoa=" + xoa);
        }
    }
}
