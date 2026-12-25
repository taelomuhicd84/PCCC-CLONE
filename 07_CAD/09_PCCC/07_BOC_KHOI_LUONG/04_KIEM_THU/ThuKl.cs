// Chỉ cho thu_kl.ps1 (không thuộc plugin, không build vào bundle): accoreconsole không đặt được tham số block động, không ghi được XData, không bấm được cửa sổ.
// THU_KL_CHEN: đọc file ở biến TKPCCC_THU_CHEN, mỗi dòng: dwg|block mẫu|tên mới|x|y|layer|tham số=trị;...|khoá XData=trị;... (dwg trống = MTEXT, tên mới là nội dung; dwg "NET0" = nét dài 0; block đã có trong bản vẽ thì không đọc dwg).
// THU_KL_CUASO: gọi các hàm KL_* đúng như cửa sổ gọi.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.KhoiLuong;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

[assembly: CommandClass(typeof(TKPCCC.Thu.ThuKl))]

namespace TKPCCC.Thu
{
    public class ThuKl
    {
        static double So(string s) { return double.Parse(s, CultureInfo.InvariantCulture); }
        static string[][] Cap(string s) { return s.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Split(new[] { '=' }, 2)).ToArray(); }

        [CommandMethod("THU_KL_CHEN")]
        public void Chen()
        {
            Database db = AcApp.DocumentManager.MdiActiveDocument.Database;
            int n = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                RegAppTable rat = (RegAppTable)tr.GetObject(db.RegAppTableId, OpenMode.ForWrite);
                if (!rat.Has("TKPCCC_TT")) { RegAppTableRecord r = new RegAppTableRecord { Name = "TKPCCC_TT" }; rat.Add(r); tr.AddNewlyCreatedDBObject(r, true); }
                foreach (string dong in File.ReadAllLines(Environment.GetEnvironmentVariable("TKPCCC_THU_CHEN"), Encoding.UTF8))
                {
                    string[] c = dong.Split('|');
                    if (c.Length < 8) continue;
                    Point3d p = new Point3d(So(c[3]), So(c[4]), 0);
                    LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForWrite);
                    if (!lt.Has(c[5])) { LayerTableRecord l = new LayerTableRecord { Name = c[5] }; lt.Add(l); tr.AddNewlyCreatedDBObject(l, true); }
                    Entity e; BlockReference br = null;
                    if (c[0] == "") e = new MText { Contents = c[2], Location = p, TextHeight = 200 };
                    else if (c[0] == "NET0") e = new Line(p, p);
                    else { Nap(db, tr, c[0], c[1], c[2]); e = br = new BlockReference(p, bt[c[2]]); }
                    e.Layer = c[5];
                    ms.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true);
                    foreach (string[] t in Cap(c[6]))
                        using (DynamicBlockReferencePropertyCollection ds = br.DynamicBlockReferencePropertyCollection)
                        {
                            DynamicBlockReferenceProperty d = ds.Cast<DynamicBlockReferenceProperty>().First(x => x.PropertyName == t[0]);
                            d.Value = d.Value is double ? (object)So(t[1]) : t[1];
                        }
                    if (c[7] != "")
                        using (ResultBuffer rb = new ResultBuffer(new TypedValue(1001, "TKPCCC_TT")))
                        {
                            foreach (string[] x in Cap(c[7])) rb.Add(new TypedValue(1000, x[0] + "=" + x[1]));
                            e.XData = rb;
                        }
                    n++;
                }
                tr.Commit();
            }
            AcApp.DocumentManager.MdiActiveDocument.Editor.WriteMessage("\nTHU_KL_CHEN=" + n + "$");
        }

        static void Nap(Database db, Transaction tr, string dwg, string mau, string ten)
        {
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            if (bt.Has(ten)) return;
            using (Database src = new Database(false, true))
            using (ObjectIdCollection ids = new ObjectIdCollection())
            using (IdMapping map = new IdMapping())
            {
                src.ReadDwgFile(dwg, FileOpenMode.OpenForReadAndAllShare, true, "");
                using (Transaction t2 = src.TransactionManager.StartTransaction())
                {
                    ObjectId id = ((BlockTable)t2.GetObject(src.BlockTableId, OpenMode.ForRead))[mau];
                    if (ten != mau) ((BlockTableRecord)t2.GetObject(id, OpenMode.ForWrite)).Name = ten;
                    ids.Add(id);
                    t2.Commit();
                }
                src.WblockCloneObjects(ids, db.BlockTableId, map, DuplicateRecordCloning.Ignore, false);
            }
        }

        static void In(string ten, object tri) { AcApp.DocumentManager.MdiActiveDocument.Editor.WriteMessage("\nKL_" + ten + "=" + Convert.ToString(tri, CultureInfo.InvariantCulture) + "$"); }
        static Dong Tim(string ma) { return Lenh.KL_Phien().Dong.FirstOrDefault(d => d.Ma == ma); }
        static double Dung(string ma) { return Lenh.KL_Phien().Dong.Where(d => d.Ma == ma).Sum(d => d.Dung); }

        [CommandMethod("THU_KL_CUASO")]
        public void CuaSo()
        {
            PhienKl p = Lenh.KL_Phien();
            BlockLa b = p.Block.FirstOrDefault(x => x.Ten == "DAU_KHACH");
            In("BLOCK_LA", b == null ? -1 : b.So);
            if (b != null)
            {
                string png = Lenh.KL_AnhBlock(b);
                In("ANH", png != "" && new FileInfo(png).Length > 100);
                File.Delete(png);
                In("GAN_SAI", Lenh.KL_GanBlock(b, "KHONG_CO_MA") != "" && Lenh.KL_GanBlock(b, "ONG_DN50") != "");
                In("GAN", Lenh.KL_GanBlock(b, "BC_LUA") == "");
            }
            // gõ đè một số rồi bóc lại: số vẫn còn, đối tượng dữ liệu không bị thay sau khi chính plugin ghi file
            Tim("ONG_DN100").Chot = 12;
            BoDuLieu d = Lenh.KL_DuLieu();
            System.Threading.Thread.Sleep(400);
            In("GIU_DOI_TUONG", object.ReferenceEquals(d, Lenh.KL_DuLieu()));
            In("BOC_LAI", Lenh.KL_BocLai() == "" && !object.ReferenceEquals(p, Lenh.KL_Phien()));
            In("BC_LUA", Dung("BC_LUA"));
            In("CHOT", Dung("ONG_DN100"));
            // tính lại không quét: đổi quy ước rồi trả về
            QuyUocKl q = d.QuyUoc.First(x => x.Ma == "HH_ONG");
            double cu = q.Tri; q.Tri = 10;
            Lenh.KL_TinhLai();
            In("DAT_DN50", Lenh.KL_Phien().Dong.Where(x => x.Ma == "ONG_DN50").Sum(x => x.DatHang));
            int cb = Lenh.KL_Phien().CanhBao.Count;
            q.Tri = cu;
            Lenh.KL_TinhLai();
            In("CANH_BAO_KHONG_LAP", Lenh.KL_Phien().CanhBao.Count == cb && Lenh.KL_Phien().CanhBao.Distinct().Count() == cb);
            Tim("ONG_DN100").Chot = double.NaN;
            // đổi cao tuyến rồi tính lại, không quét: đoạn đứng xuống tủ họng theo số mới, bỏ cao tuyến thì hết
            string dung = "";
            foreach (double cao in new[] { 3.2, 4.25, double.NaN }) { Lenh.KL_Phien().TuyChon.CaoTuyen = cao; Lenh.KL_TinhLai(); dung += Math.Round(Tim("ONG_DN100").Them, 3).ToString(CultureInfo.InvariantCulture) + ";"; }
            In("DUNG_DN100", dung);
            string nhac0; In("GOI_WEB_BO", Lenh.KL_GoiWeb(out nhac0).IndexOf("CHUA_RO", StringComparison.Ordinal) < 0 && nhac0.Contains("Ống chữa cháy chưa rõ cỡ (layer CHUA CHAY)"));
            In("CHON", Lenh.KL_ChonVaPhong(Tim("ONG_DN100").Handle.Concat(new[] { "FFFFFF", "xx" }).ToList()));
            using (ViewTableRecord v = AcApp.DocumentManager.MdiActiveDocument.Editor.GetCurrentView())
                In("NHIN", Math.Round(v.CenterPoint.X) + "," + Math.Round(v.CenterPoint.Y));
            string nhac, loi = Lenh.KL_GuiWeb(out nhac); // bộ thử trỏ web tới cổng không ai nghe
            In("GUI_WEB", loi.Contains("127.0.0.1:9/"));
            // Excel đang mở file: báo rõ, phiên còn nguyên
            string f; loi = Lenh.KL_XuatExcel(out f);
            In("EXCEL", loi == "" && File.Exists(f));
            using (new FileStream(f, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) loi = Lenh.KL_XuatExcel(out f);
            In("EXCEL_DANG_MO", loi.Contains("Excel") && Lenh.KL_Phien() != null && Lenh.KL_Phien().Dong.Count > 0);
        }
    }
}
