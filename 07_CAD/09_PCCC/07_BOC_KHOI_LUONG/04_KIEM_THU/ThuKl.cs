// Chỉ cho thu_kl.ps1 (không thuộc plugin, không build vào bundle): accoreconsole không đặt được tham số block động, không ghi được XData, không bấm được cửa sổ.
// THU_KL_CHEN: đọc file ở biến TKPCCC_THU_CHEN, mỗi dòng: dwg|block mẫu|tên mới|x|y|layer|tham số=trị;...|khoá XData=trị;... (dwg trống = MTEXT, tên mới là nội dung; dwg "NET0" = nét dài 0; block đã có trong bản vẽ thì không đọc dwg).
// THU_KL_CUASO: gọi các hàm KL_* đúng như cửa sổ gọi. THU_KL_GO, _XEM, _CU, _HONG: phần người dùng gõ, vùng bóc, dấu bảng gán.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
            // xuất đè bản còn nguyên của plugin: không cất. Excel lưu lại (thêm docProps/app.xml) rồi xuất ba lần: cất đúng một bản, còn đủ phần sửa. File không phải zip: cất bản thứ hai
            Func<string[]> cat = () => Directory.GetFiles(Path.GetDirectoryName(f), "*_KHOI_LUONG_cu_*.xlsx");
            Lenh.KL_XuatExcel(out f); string kq = cat().Length + Lenh.KL_Phien().FileCat + ";";
            using (ZipArchive z = ZipFile.Open(f, ZipArchiveMode.Update)) using (StreamWriter w = new StreamWriter(z.CreateEntry("docProps/app.xml").Open())) w.Write("don gia 120000");
            for (int i = 0; i < 3; i++) { Lenh.KL_XuatExcel(out f); kq += (Lenh.KL_Phien().FileCat != "") + ";"; }
            using (ZipArchive z = ZipFile.OpenRead(cat()[0])) using (StreamReader r = new StreamReader(z.GetEntry("docProps/app.xml").Open())) kq += cat().Length + r.ReadToEnd() + ";";
            File.WriteAllText(f, "khong phai zip"); Lenh.KL_XuatExcel(out f); In("EXCEL_CAT", kq + cat().Length);
        }

        const string GHI = "gồm 2 cái dự phòng";
        static int lan;

        /// Như người dùng gõ trên bảng: đè số đầu báo khói, ghi chú, hao hụt riêng đầu báo nhiệt, thêm tay 30 m ống DN80.
        [CommandMethod("THU_KL_GO")]
        public void Go()
        {
            Tim("BC_KHOI").Chot = 9; Tim("BC_KHOI").GhiChu = GHI; Tim("BC_NHIET").HaoHut = 5;
            if (Tim("ONG_DN80") == null) { Dong t = Lenh.KL_DongTay("ONG_DN80"); t.Chot = 30; Lenh.KL_Phien().Dong.Add(t); }
            In("GO", Lenh.KL_LuuSua() == "");
        }

        /// máy đếm BC_KHOI; số dùng; còn ghi chú; hao hụt BC_NHIET (-1 = không có dòng); đặt hàng ONG_DN80; bản vẽ có phần cất; vùng; có câu báo bỏ số 9 cái
        [CommandMethod("THU_KL_XEM")]
        public void Xem()
        {
            PhienKl p = Lenh.KL_Phien(); Dong k = Tim("BC_KHOI"), n = p.Dong.FirstOrDefault(d => d.Ma == "BC_NHIET" && !d.An);
            string vung = p.Luc.Contains(" khung") ? "khung" : p.Luc.Contains("đang bóc 3 đối tượng đã chọn") ? "chon3" : p.Luc.Contains(",") ? p.Luc : "ca";
            In("XEM" + ++lan, k.May + ";" + k.Dung + ";" + (k.GhiChu == GHI) + ";" + (n == null ? -1 : n.HaoHut) + ";" + Math.Round(p.Dong.Where(d => d.Ma == "ONG_DN80").Sum(d => d.DatHang), 3).ToString(CultureInfo.InvariantCulture) + ";" + (Nod(null) != "") + ";" + vung
                + ";" + p.CanhBao.Any(c => c.Contains("bỏ các số bạn đã gõ") && c.Contains(k.Ten + " = 9 cái")));
        }

        /// ghi != null: ghi đè phần cất trong bản vẽ. Trả chữ đang cất, "" = chưa có.
        static string Nod(string ghi)
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                DBDictionary nod = (DBDictionary)tr.GetObject(doc.Database.NamedObjectsDictionaryId, OpenMode.ForRead);
                if (!nod.Contains("TKPCCC_KHOI_LUONG")) return "";
                Xrecord x = (Xrecord)tr.GetObject(nod.GetAt("TKPCCC_KHOI_LUONG"), OpenMode.ForWrite);
                if (ghi != null) using (ResultBuffer rb = new ResultBuffer(new TypedValue(1, ghi))) x.Data = rb;
                string s; using (ResultBuffer rb = x.Data) s = string.Concat(rb.Cast<TypedValue>().Select(v => (string)v.Value).ToArray());
                tr.Commit(); return s;
            }
        }

        [CommandMethod("THU_KL_CU")]
        public void Cu()
        {
            Lenh.KL_BocLai(); string kq = Lenh.KL_PhienCu() + ";";
            Lenh.KL_GanLop(new LopLa { Lop = "TRUC", Mau = 256, KieuNet = "ByLayer" }, "-"); kq += Lenh.KL_PhienCu() + ";"; // gán ở thẻ Layer: phiên thành cũ
            Lenh.KL_BocLai(); kq += Lenh.KL_PhienCu() + ";";
            Lenh.KL_Phien().TuyChon.KeLayerTat = true; kq += Lenh.KL_PhienCu() + ";"; Lenh.KL_Phien().TuyChon.KeLayerTat = false;
            QuyUocKl q = Lenh.KL_DuLieu().QuyUoc.First(x => x.Ma == "HH_ONG"); double cu = q.Tri; q.Tri = 10; kq += Lenh.KL_PhienCu() + ";"; // quy ước: chỉ tính lại
            Lenh.KL_TinhMoi(); kq += Math.Round(Tim("ONG_DN80").DatHang, 3); q.Tri = cu; Lenh.KL_TinhMoi();
            In("CU", kq);
            // file gán bị khoá đúng lúc đọc: hết khoá là đọc lại được, dù giờ file không đổi
            string f = Path.Combine(Environment.GetEnvironmentVariable("TKPCCC_MAU_RIENG"), "mau_cua_toi.json");
            File.SetLastWriteTimeUtc(f, DateTime.UtcNow.AddSeconds(5)); System.Threading.Thread.Sleep(400);
            bool hut; using (new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.None)) hut = Lenh.KL_DuLieu().LoiRieng != "";
            System.Threading.Thread.Sleep(400);
            In("KHOA", hut && Lenh.KL_DuLieu().LoiRieng == "" && Lenh.KL_DuLieu().GanLop.Count > 0);
        }

        static int lanP;
        /// Bước của bản vẽ phien.dwg, gõ tên bước: go = gõ BC_KHOI 9; cao = cao tuyến cả công trình 3,2; gan = gán DAU_LA là BC_LUA; xem = in số máy, số dùng của BC_KHOI; có câu bỏ số gõ; phần cất có số 9; dự án; phần đứng của dây; số BC_LUA, BC_NHIET.
        [CommandMethod("THU_KL_PHIEN")]
        public void PhienNho()
        {
            string buoc = AcApp.DocumentManager.MdiActiveDocument.Editor.GetString("\nBuoc: ").StringResult; PhienKl p = Lenh.KL_Phien();
            if (buoc == "go") { Tim("BC_KHOI").Chot = 9; Lenh.KL_TinhLai(); Lenh.KL_LuuSua(); return; }
            if (buoc == "cao") { p.TuyChon.CaoTuyen = 3.2; Lenh.KL_TinhLai(); Lenh.KL_LuuSua(); return; }
            if (buoc == "gan") { Lenh.KL_GanBlock(p.Block.First(b => b.Ten == "DAU_LA"), "BC_LUA"); Lenh.KL_BocLai(); return; }
            string nhac, web = Lenh.KL_GoiWeb(out nhac); Dong k = Tim("BC_KHOI"), day = Tim("DAY_BC_10");
            In("PHIEN" + ++lanP, k.May + ";" + k.Dung + ";" + p.CanhBao.Any(c => c.Contains("bỏ các số bạn đã gõ")) + ";" + Nod(null).Contains("\"chot\":9") + ";" + Regex.Match(web, "\"du_an\":\"([^\"]*)").Groups[1].Value
                + ";" + (day == null ? 0 : Math.Round(day.Them, 2)).ToString(CultureInfo.InvariantCulture) + ";" + Dung("BC_LUA") + ";" + Dung("BC_NHIET"));
        }

        /// Bản vẽ trống: block, layer đặt tên thường gặp mà chưa gán. DOAN1 = máy đoán; DOAN2 = gán layer ABC là ống gió hút khói; DOAN3 = tắt máy đoán. Mỗi dòng: mã quy cách = số.
        [CommandMethod("THU_KL_DOAN")]
        public void Doan()
        {
            Database db = AcApp.DocumentManager.MdiActiveDocument.Database;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite); LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForWrite);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                foreach (string l in new[] { "ABC", "$.2.3DN100" }) { LayerTableRecord r = new LayerTableRecord { Name = l }; lt.Add(r); tr.AddNewlyCreatedDBObject(r, true); }
                Func<double, double, Point3d> P = (x, y) => new Point3d(x, y, 0);
                Action<BlockTableRecord, Entity, string> them = (b, e, l) => { e.Layer = l; b.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); };
                Action<string, double, double> chu = (s, x, y) => them(ms, new DBText { TextString = s, Position = P(x, y), Height = 200 }, "0");
                Func<string, BlockTableRecord> moi = ten => { BlockTableRecord b = new BlockTableRecord { Name = ten }; bt.Add(b); tr.AddNewlyCreatedDBObject(b, true); return b; };
                Action<string, double, double> dat = (ten, x, y) =>
                {
                    if (!bt.Has(ten)) { BlockTableRecord b = moi(ten); them(b, new Line(P(-200, -200), P(200, 200)), "0"); them(b, new Line(P(-200, 200), P(200, -200)), "0"); }
                    them(ms, new BlockReference(P(x, y), bt[ten]), "0");
                };
                // hai mép ống gió 10 m rộng 400; ống DN100 20 m có van giám sát chưa ghi cỡ; bơm, quạt ghi loại ở chữ bên cạnh
                them(ms, new Line(P(0, 0), P(10000, 0)), "ABC"); them(ms, new Line(P(0, 400), P(10000, 400)), "ABC"); chu("400x200", 4000, 600);
                them(ms, new Line(P(0, 5000), P(20000, 5000)), "$.2.3DN100"); dat("VAN GIAM SAT", 8000, 5000);
                dat("PUMP 1", 12000, 8000); chu("DP-01", 12400, 8000); dat("QUAT 1", 16000, 8000); chu("SEF-01", 16400, 8000); dat("MIENG GIO THAI 400x200", 3000, 9000);
                dat("DAU BAO KHOI", 5000, 11000); dat("DAU BAO KHOI", 9000, 11000); dat("DAU BAO NHIET", 13000, 11000); dat("NUT AN", 17000, 11000);
                // bảng ký hiệu dán thành một block: ba ký hiệu trong đó không đếm
                BlockTableRecord kh = moi("KH_ABC"); string[] mau = { "DAU BAO KHOI", "DAU BAO NHIET", "NUT AN" }, nghia = { "ĐẦU BÁO CHÁY KHÓI", "ĐẦU BÁO NHIỆT", "NÚT ẤN BÁO CHÁY" };
                for (int i = 0; i < 3; i++) { them(kh, new BlockReference(P(0, -1000 * i), bt[mau[i]]), "0"); them(kh, new DBText { TextString = nghia[i], Position = P(800, -1000 * i - 100), Height = 200 }, "0"); }
                dat("KH_ABC", 25000, 11000); tr.Commit();
            }
            LopLa abc = new LopLa { Lop = "ABC", Mau = 256, KieuNet = "ByLayer" };
            for (int lan = 1; lan <= 3; lan++)
            {
                if (lan == 2) Lenh.KL_GanLop(abc, "ONG_GIO_HK");
                if (lan == 3) Lenh.KL_Phien().TuyChon.MayDoan = false;
                Lenh.KL_BocLai();
                In("DOAN" + lan, string.Join(";", Lenh.KL_Phien().Mon.GroupBy(m => (m.Ma + " " + m.QuyCach).Trim()).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => g.Key + "=" + Math.Round(g.Sum(m => m.Sl), 2).ToString(CultureInfo.InvariantCulture)).ToArray()));
            }
            Lenh.KL_GanLop(abc, "");
        }

        /// Bóc lại rồi in mọi món đã gộp theo mã quy cách, cả phụ kiện, và từng câu báo.
        [CommandMethod("THU_KL_MON")]
        public void MonThu()
        {
            Lenh.KL_BocLai(); PhienKl p = Lenh.KL_Phien();
            In("MON", string.Join(";", p.Mon.GroupBy(m => (m.Ma + " " + m.QuyCach).Trim()).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => g.Key + "=" + Math.Round(g.Sum(m => m.Sl), 2).ToString(CultureInfo.InvariantCulture)).ToArray()));
            foreach (string c in p.CanhBao) In("CB", c);
        }

        [CommandMethod("THU_KL_HONG")]
        public void Hong()
        {
            Nod("{hong"); AcApp.DocumentManager.MdiActiveDocument.UserData["TKPCCC_KL"] = null;
            In("HONG", (Lenh.KL_BocLai() == "" && Lenh.KL_Phien().CanhBao[0].Contains("bị hỏng")) + ";" + Dung("BC_KHOI"));
        }
    }
}
