// Vòng bán kính bảo vệ (PCCC_VUNGBV). Tách từ Lenh.cs (26/11/2026: mỗi thư mục số của 07_CAD là một hạng mục tính năng, xem 07_CAD/README.md).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Web.Script.Serialization;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application; // Core: chạy được cả trong accoreconsole (không giao diện)

namespace TKPCCC
{
    public partial class Lenh
    {
        static void VungBaoVe()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            FileDanhMuc dm = DocDanhMuc();
            VatTu v = HoiMa(ed, dm, "block", "Mã thiết bị cần vẽ vùng bảo vệ (vd BC_KHOI, SPR_DAU_DOWN)");
            if (v == null) return;
            // Plugin không tra tiêu chuẩn: bán kính do người thiết kế nhập theo TCVN đang áp dụng.
            PromptDoubleOptions ro = new PromptDoubleOptions("\nBán kính bảo vệ R (m) theo tiêu chuẩn áp dụng: ");
            ro.AllowNegative = false; ro.AllowZero = false;
            PromptDoubleResult rr = ed.GetDouble(ro);
            if (rr.Status != PromptStatus.OK) return;
            string tenLop;
            int so, xoa, le;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                so = VongBaoVe(db, tr, ms, dm, v, rr.Value, null, out tenLop, out xoa, out le).Count;
                tr.Commit();
            }
            ed.WriteMessage("\nĐã vẽ " + so + " vùng bảo vệ R = " + rr.Value + " m trên layer " + tenLop + (v.he == "HVT" ? " (nét đứt, in được)" : " (không in)")
                + (xoa > 0 ? ", thay " + xoa + " vòng cũ" : "") + "."
                + (le > 0 && so > 1 ? " Có " + le + " thiết bị đứng lẻ (cách thiết bị gần nhất > 2R) — kiểm tra khoảng hở." : ""));
        }

        /// Lõi chung của PCCC_VUNGBV và thao tác "vong_bv": vẽ vòng bán kính rM (mét) quanh mọi thiết bị mã v, thay vòng cũ của loại đó.
        /// hop: chỉ thiết bị và vòng cũ có tâm trong hộp. le = số thiết bị không có thiết bị cùng loại nào trong phạm vi 2R (vùng bảo vệ không chạm nhau).
        /// shortcut: chỉ xét block đặt trực tiếp trong ms; thiết bị nằm trong block lồng thì phải duyệt như Duyet (BocKhoiLuong.cs).
        static List<Circle> VongBaoVe(Database db, Transaction tr, BlockTableRecord ms, FileDanhMuc dm, VatTu v, double rM, double[] hop, out string tenLop, out int xoa, out int le)
        {
            double r = rM / HeSoMet(db), tol = 0.001 / HeSoMet(db);
            tenLop = "PCCC_VUNGBV_" + v.ma; // mỗi loại 1 layer: chạy lại chỉ thay vòng của loại đó
            BoiCanh bc = new BoiCanh();
            bc.Dm = dm; bc.Alias = DocAlias(); bc.Tr = tr;
            Func<Point3d, bool> trong = p => hop == null || (p.X >= hop[0] && p.Y >= hop[1] && p.X <= hop[2] && p.Y <= hop[3]);
            ObjectId lop = DamBaoLayer(db, tr, tenLop, 8);
            LayerTableRecord lr = (LayerTableRecord)tr.GetObject(lop, OpenMode.ForWrite);
            // Tủ họng vách tường: bộ bản vẽ mẫu IN vòng bán kính bảo vệ bằng nét đứt (hoc-ban-ve-mau-dwg.md mục 4); loại khác chỉ để kiểm, không in.
            bool inVong = v.he == "HVT";
            lr.IsPlottable = inVong;
            if (inVong)
            {
                LinetypeTable lt = (LinetypeTable)tr.GetObject(db.LinetypeTableId, OpenMode.ForRead);
                if (!lt.Has("DASHED")) foreach (string f in new[] { "acadiso.lin", "acad.lin" }) { try { db.LoadLineTypeFile("DASHED", f); break; } catch (System.Exception) { } }
                if (lt.Has("DASHED")) lr.LinetypeObjectId = lt["DASHED"];
            }
            List<Point3d> tam = new List<Point3d>();
            HashSet<string> daCo = new HashSet<string>(); // bản copy đè cùng điểm chỉ vẽ 1 vòng
            xoa = 0;
            foreach (ObjectId id in ms.Cast<ObjectId>().ToList())
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                BlockReference br = e as BlockReference;
                // ký hiệu trên sơ đồ nguyên lý (SoDo.cs) không phải thiết bị, như "dem"
                if (br != null && !br.Layer.StartsWith(LAYER_SO_DO, StringComparison.OrdinalIgnoreCase) && MaThietBi(br, bc) == v.ma)
                {
                    if (daCo.Add(Math.Round(br.Position.X / tol) + "|" + Math.Round(br.Position.Y / tol))) tam.Add(br.Position);
                }
                else if (e is Circle && e.LayerId == lop && trong(((Circle)e).Center)) { e.UpgradeOpen(); e.Erase(); xoa++; }
            }
            List<Circle> vong = new List<Circle>();
            le = 0;
            foreach (Point3d p in tam.Where(trong))
            {
                Circle c = new Circle(p, Vector3d.ZAxis, r);
                c.LayerId = lop;
                ms.AppendEntity(c); tr.AddNewlyCreatedDBObject(c, true);
                vong.Add(c);
                if (tam.Count(q => q != p && p.DistanceTo(q) <= 2 * r) == 0) le++; // so với cả thiết bị ngoài hộp
            }
            return vong;
        }

        /// Thao tác "vong_bv": ma (mã thiết bị), r (mét, theo tiêu chuẩn đang áp dụng), hop (bỏ = cả Model). Luôn vẽ ở Model như PCCC_VUNGBV.
        static void OpVongBv(GoiSpec g, Dictionary<string, object> o)
        {
            string ma = LayChu(o, "ma", "");
            VatTu v = TimMa(g.Dm, ma);
            if (v == null || v.loai != "block") throw new System.Exception("vong_bv: mã thiết bị không có trong danh mục: \"" + ma + "\" (ma là mã block, vd HVT_TU, BC_KHOI)");
            double r = LaySo(o, "r", 0);
            if (r <= 0) throw new System.Exception("vong_bv cần \"r\" > 0: bán kính bảo vệ theo MÉT, lấy theo tiêu chuẩn đang áp dụng");
            if (r > 100) throw new System.Exception("vong_bv: \"r\" = " + r.ToString(CultureInfo.InvariantCulture) + " m là quá lớn; \"r\" tính theo MÉT, không theo đơn vị bản vẽ (26 m thì ghi 26)");
            BlockTableRecord ms = (BlockTableRecord)g.Tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(g.Db), OpenMode.ForWrite);
            string lop;
            int xoa, le;
            List<Circle> vong = VongBaoVe(g.Db, g.Tr, ms, g.Dm, v, r, HopOp(g, o), out lop, out xoa, out le);
            g.Xoa += xoa;
            if (vong.Count == 0) throw new System.Exception("vong_bv: không có thiết bị " + v.ma + " nào " + (Lay(o, "hop") == null ? "trong Model" : "có điểm chèn trong \"hop\"") + " (chỉ xét block đặt trực tiếp, không xét thiết bị nằm trong block khác)" + (xoa > 0 ? " (đã xoá " + xoa + " vòng cũ)" : ""));
            foreach (Circle c in vong) { g.Ve++; MoHop(g, c.GeometricExtents); }
            g.KqDoc.Add(new Dictionary<string, object> { { "gi", "vong_bv" }, { "n", vong.Count }, { "l", lop }, { "thay", xoa }, { "le", le } });
        }
    }
}
