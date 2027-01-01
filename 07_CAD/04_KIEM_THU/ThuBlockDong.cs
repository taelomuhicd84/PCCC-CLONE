// Chỉ cho 07_CAD/04_KIEM_THU/chay_thu.ps1: chèn block động từ bản vẽ mẫu của Autodesk (cài cùng AutoCAD, không đưa vào repo) và đặt trạng thái
// Visibility/Lookup, vì accoreconsole không có setpropertyvalue, BEDIT. Không thuộc plugin, không build vào bundle.
// THU_SOAT: gọi hai hàm palette dùng cho danh sách "Chỗ cần soát" (Lenh.DocDauSoat, Lenh.PhongToi), in dấu và khung nhìn sau khi phóng.
// File danh sách (biến môi trường TKPCCC_THU_DONG), mỗi dòng: bản vẽ mẫu|tên block|tên tham số|giá trị|x|y
using System;
using System.Globalization;
using System.IO;
using System.Text;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

[assembly: CommandClass(typeof(TKPCCC.Thu.BlockDong))]

namespace TKPCCC.Thu
{
    public class BlockDong
    {
        [CommandMethod("THU_SOAT")]
        public void Soat()
        {
            Editor ed = AcApp.DocumentManager.MdiActiveDocument.Editor;
            foreach (Tuple<int, double, double, string> d in Lenh.DocDauSoat())
            {
                Lenh.PhongToi(d.Item2, d.Item3);
                using (ViewTableRecord v = ed.GetCurrentView())
                    ed.WriteMessage(string.Format(CultureInfo.InvariantCulture, "\nSOAT={0}@{1:0},{2:0} nhin={3:0},{4:0} cao={5:0} {6}$", d.Item1, d.Item2, d.Item3, v.CenterPoint.X, v.CenterPoint.Y, v.Height, d.Item4));
            }
            ed.WriteMessage("\nSOAT_HET$");
        }

        [CommandMethod("THU_BLOCKDONG")]
        public void Chen()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            int n = 0, sai = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                foreach (string dong in File.ReadAllLines(Environment.GetEnvironmentVariable("TKPCCC_THU_DONG"), Encoding.UTF8))
                {
                    string[] c = dong.Split('|');
                    if (c.Length < 6) continue;
                    if (!bt.Has(c[1]))
                        using (Database mau = new Database(false, true))
                        {
                            mau.ReadDwgFile(c[0], FileOpenMode.OpenForReadAndAllShare, true, "");
                            ObjectIdCollection ids = new ObjectIdCollection();
                            using (Transaction t2 = mau.TransactionManager.StartTransaction())
                            {
                                ids.Add(((BlockTable)t2.GetObject(mau.BlockTableId, OpenMode.ForRead))[c[1]]);
                                t2.Commit();
                            }
                            mau.WblockCloneObjects(ids, db.BlockTableId, new IdMapping(), DuplicateRecordCloning.Ignore, false);
                        }
                    BlockReference br = new BlockReference(new Point3d(double.Parse(c[4], CultureInfo.InvariantCulture), double.Parse(c[5], CultureInfo.InvariantCulture), 0), bt[c[1]]);
                    ms.AppendEntity(br);
                    tr.AddNewlyCreatedDBObject(br, true);
                    bool dat = false;
                    foreach (DynamicBlockReferenceProperty p in br.DynamicBlockReferencePropertyCollection)
                        if (p.PropertyName == c[2]) { p.Value = c[3]; dat = Convert.ToString(p.Value) == c[3]; }
                    if (dat) n++; else sai++;
                }
                tr.Commit();
            }
            doc.Editor.WriteMessage("\n[THU] THU_BLOCKDONG chen=" + n + " sai=" + sai);
        }

        /// Trong mọi khối tên CHE*: đẩy WIPEOUT, HATCH xuống dưới bằng bảng thứ tự vẽ, như người vẽ gõ DRAWORDER trong khối (gõ trước khi tạo khối thì lệnh BLOCK xếp luôn thứ tự thật, không còn bảng).
        [CommandMethod("THU_THUTU")]
        public void ThuTu()
        {
            Database db = AcApp.DocumentManager.MdiActiveDocument.Database;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId k in (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead))
                {
                    BlockTableRecord b = (BlockTableRecord)tr.GetObject(k, OpenMode.ForWrite);
                    if (!b.Name.StartsWith("CHE", StringComparison.Ordinal)) continue;
                    using (ObjectIdCollection ids = new ObjectIdCollection())
                    {
                        foreach (ObjectId id in b) if (id.ObjectClass.DxfName == "WIPEOUT" || id.ObjectClass.DxfName == "HATCH") ids.Add(id);
                        ((DrawOrderTable)tr.GetObject(b.DrawOrderTableId, OpenMode.ForWrite)).MoveToBottom(ids);
                    }
                }
                tr.Commit();
            }
        }
    }
}
