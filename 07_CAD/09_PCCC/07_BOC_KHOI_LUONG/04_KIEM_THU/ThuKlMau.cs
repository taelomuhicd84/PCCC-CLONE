// DLL chỉ cho thu_kl_mau.ps1: đếm như PCCC_BOC, in từng bản chèn, layer, thử bảng layer của CaiDat, chèn block động. C# 5.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public class ThuKlMau
    {
        static void In(string s) { AcApp.DocumentManager.MdiActiveDocument.Editor.WriteMessage("\n[THU] " + s); }
        static string So(double x) { return Math.Round(x, 3).ToString(CultureInfo.InvariantCulture); }

        [CommandMethod("THU_KL")]
        public void Thu()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument; Database db = doc.Database;
            PromptStringOptions o = new PromptStringOptions("\nviec: "); o.AllowSpaces = true;
            string[] v = doc.Editor.GetString(o).StringResult.Split('~');
            try
            {
                if (v[0] == "dem") In(v[1] + " dem " + string.Join(" ", Lenh.DemBanVe(db).OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => p.Key + "=" + So(p.Value))));
                else if (v[0] == "block") Block(db, v[1]);
                else if (v[0] == "lop") Lop(db, v[1]);
                else if (v[0] == "bam") using (MD5 m = MD5.Create()) In(v[1] + " bam " + BitConverter.ToString(m.ComputeHash(File.ReadAllBytes(v[2]))));
                else if (v[0] == "dong") Dong(db, v[1], v[2], v[3]);
                else if (v[0] == "caidat") BangLop();
                else if (v[0] == "ds") { List<string[]> ds = Lenh.KL_DsMauBlock(); In("ds n=" + ds.Count + " cua_toi=" + string.Join(",", ds.Where(x => x[4] == "cua_toi").Select(x => x[0] + ":" + x[3] + ":" + File.Exists(x[5]))) + " mau_du_anh=" + ds.Where(x => x[4] == "mau").All(x => File.Exists(x[5]))); }
            }
            catch (System.Exception ex) { In("LOI " + ex); }
        }

        static void Block(Database db, string nhan)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    BlockReference r = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                    if (r == null) continue;
                    Extents3d? k = null;
                    using (DBObjectCollection ds = new DBObjectCollection())
                    {
                        r.Explode(ds);
                        foreach (DBObject x in ds)
                        {
                            Entity e = x as Entity;
                            if (e != null && e.Visible && !(e is AttributeDefinition) && !(e is DBText) && !(e is MText)) { Extents3d q = e.GeometricExtents; if (k == null) k = q; else { Extents3d t = k.Value; t.AddExtents(q); k = t; } }
                            x.Dispose();
                        }
                    }
                    string ma = ""; int n = 0;
                    foreach (ObjectId a in r.AttributeCollection) { AttributeReference ar = (AttributeReference)tr.GetObject(a, OpenMode.ForRead); n++; if (ar.Tag == "MA_VT") ma = ar.TextString; }
                    string ten = ((BlockTableRecord)tr.GetObject(r.IsDynamicBlock ? r.DynamicBlockTableRecord : r.BlockTableRecord, OpenMode.ForRead)).Name;
                    In(nhan + " block [" + ten + "] p=" + So(r.Position.X) + "," + So(r.Position.Y) + " goc=" + So(r.Rotation * 180 / Math.PI) + " lop=" + r.Layer + " co=" + (k == null ? "0" : So(Math.Max(k.Value.MaxPoint.X - k.Value.MinPoint.X, k.Value.MaxPoint.Y - k.Value.MinPoint.Y))) + " ma=" + ma + " tt=" + n + " dong=" + r.IsDynamicBlock);
                }
                tr.Commit();
            }
        }

        static void Lop(Database db, string nhan)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead))
                {
                    LayerTableRecord l = (LayerTableRecord)tr.GetObject(id, OpenMode.ForRead);
                    In(nhan + " lop [" + l.Name + "] mau=" + l.Color.ColorIndex + " net=" + ((LinetypeTableRecord)tr.GetObject(l.LinetypeObjectId, OpenMode.ForRead)).Name);
                }
                tr.Commit();
            }
        }

        /// Chép block động từ file mẫu, đổi tên, chèn hai trạng thái đầu của tham số Loai.
        static void Dong(Database db, string file, string ten, string moi)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                using (Database src = new Database(false, true))
                using (ObjectIdCollection ids = new ObjectIdCollection())
                using (IdMapping bang = new IdMapping())
                {
                    src.ReadDwgFile(file, FileOpenMode.OpenForReadAndAllShare, true, "");
                    using (Transaction ts = src.TransactionManager.StartTransaction()) { ids.Add(((BlockTable)ts.GetObject(src.BlockTableId, OpenMode.ForRead))[ten]); ts.Commit(); }
                    src.WblockCloneObjects(ids, db.BlockTableId, bang, DuplicateRecordCloning.Ignore, false);
                }
                ((BlockTableRecord)tr.GetObject(bt[ten], OpenMode.ForWrite)).Name = moi;
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForWrite);
                for (int i = 0; i < 2; i++)
                {
                    BlockReference br = new BlockReference(new Point3d(30000 + 3000 * i, 0, 0), bt[moi]);
                    ms.AppendEntity(br); tr.AddNewlyCreatedDBObject(br, true);
                    using (DynamicBlockReferencePropertyCollection ds = br.DynamicBlockReferencePropertyCollection)
                        foreach (DynamicBlockReferenceProperty p in ds) if (p.PropertyName == "Loai") { p.Value = p.GetAllowedValues()[i]; In("dong " + i + " Loai=" + p.Value); }
                }
                tr.Commit();
            }
        }

        static void BangLop()
        {
            string giu = CaiDat.Doc("lop_day", "");
            Action<string, bool> k = (t, ok) => In((ok ? "DUNG " : "SAI ") + t);
            CaiDat.Luu("lop_day", "");
            k("chua luu: ten, ma mac dinh", CaiDat.TenLop("ONG_DN25") == "PCCC_ONG_DN25" && CaiDat.MaLop("pccc_ong_dn25") == "ONG_DN25");
            k("chua khai: PCCC_ + ma, layer la thi null", CaiDat.TenLop("CAP_CC") == "PCCC_CAP_CC" && CaiDat.TenLop("he:BC") == "PCCC_BC" && CaiDat.MaLop("PCCC_CAP_CC") == null && CaiDat.MaLop("TUONG") == null);
            CaiDat.Luu("lop_day", "PCCC_DAY_BC|6|Continuous|BC|cu;LOP LA|3|HIDDEN|CC|"); // bảng cũ 5 cột
            k("bang cu 5 cot", CaiDat.LopDay().All(r => r.Length == 6) && CaiDat.MaLop("PCCC_DAY_BC") == "DAY_BC" && CaiDat.MaLop("LOP LA") == null);
            CaiDat.LuuLopDay(new[] { new[] { "ONG A", "1", "Continuous", "CC", "", "ONG_DN25" }, new[] { "ONG B", "2", "HIDDEN", "CC", "ghi", "ONG_DN25" }, new[] { "TB BC", "1", "Continuous", "TB", "", "he:BC" } });
            k("hai layer mot ma: ve dong dau, dem ca hai", CaiDat.TenLop("ong_dn25") == "ONG A" && CaiDat.MaLop("ONG A") == "ONG_DN25" && CaiDat.MaLop("ong b") == "ONG_DN25");
            k("layer thiet bi theo he", CaiDat.TenLop("BC") == "TB BC" && CaiDat.MaLop("TB BC") == "he:BC");
            k("day vai tro theo ten moi", CaiDat.DayVaiTro("chuong") == "PCCC_DAY_NGUON_15_FR");
            CaiDat.LuuLopDay(new[] { new[] { "DAY CHUONG", "5", "Continuous", "BC", "", "DAY_NGUON_15_FR" } });
            k("doi ten layer day: vai tro di theo", CaiDat.DayVaiTro("chuong") == "DAY CHUONG");
            CaiDat.Luu("lop_day", giu);
        }
    }
}
