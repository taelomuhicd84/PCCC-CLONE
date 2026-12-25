// File mẫu MAU_SO_DO.dwg (cạnh PCCC_Blocks.dwg): block PCCC_SD_* và layer của sơ đồ chữa cháy, người dùng mở ra sửa rồi lưu là được; lệnh PCCC_MAUSODO thay từng cái
// từ bản vẽ đang mở. Vẽ sơ đồ: TT_NapMau() trước khi dựng hình, TT_ChepMau(db, hình) trước khi mở transaction. Bảng loại nét, ánh xạ layer: MauSd.cs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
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
        const string TT_BIEN_MAU = "TKPCCC_MAU_SD"; // biến môi trường: thư mục chứa file mẫu (bộ thử), trống = cùng chỗ PCCC_Blocks.dwg
        static string ttMauDoc = ""; // dấu của file mẫu đã nạp; "" = chưa nạp được, đang dùng hình gốc

        static string TT_FileMau { get { string d = Environment.GetEnvironmentVariable(TT_BIEN_MAU); return Path.Combine(string.IsNullOrEmpty(d) ? ThuMucBlockPccc : d, "MAU_SO_DO.dwg"); } }
        static string TT_FileAnhXa { get { return Path.ChangeExtension(TT_FileMau, ".json"); } }

        /// Dấu của file mẫu; "" = chưa có file. So nội dung, không so giờ ghi: AutoCAD còn giữ file vừa ghi thì giờ ghi chưa đổi.
        static string TT_DauMau()
        {
            if (!File.Exists(TT_FileMau)) return "";
            string s = TT_FileMau;
            foreach (string f in new string[] { TT_FileMau, TT_FileAnhXa })
                if (File.Exists(f))
                    using (FileStream d = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                    { byte[] b = new byte[d.Length]; d.Read(b, 0, b.Length); s += "|" + Convert.ToBase64String(b); }
            return s;
        }

        // ======================= nạp mẫu =======================

        /// Nạp file mẫu vào KyHieuSd.Thay, MauSd (file không đổi từ lần trước thì thôi): chưa có file thì tạo, thiếu ký hiệu / layer thì bổ sung. Không đọc được ⇒ hình gốc + báo một dòng, không ném lỗi.
        public static void TT_NapMau()
        {
            try
            {
                if (ttMauDoc != "" && ttMauDoc == TT_DauMau()) return;
                ttMauDoc = ""; KyHieuSd.Thay.Clear(); MauSd.Nguon.Clear(); MauSd.LopDoc.Clear(); MauSd.AnhXa.Clear();
                Directory.CreateDirectory(Path.GetDirectoryName(TT_FileMau));
                TT_DocMau();
                MauSd.AnhXa = MauSd.DocAnhXa(TT_FileAnhXa);
                ttMauDoc = TT_DauMau();
            }
            catch (System.Exception ex)
            {
                ttMauDoc = ""; KyHieuSd.Thay.Clear(); MauSd.Nguon.Clear(); MauSd.LopDoc.Clear(); MauSd.AnhXa.Clear();
                Document doc = AcApp.DocumentManager.MdiActiveDocument;
                if (doc != null) TT_BaoTl(doc.Editor, "Không dùng được file mẫu sơ đồ " + TT_FileMau + " (" + ex.Message + "): vẽ bằng ký hiệu, layer gốc.");
            }
        }

        static void TT_DocMau()
        {
            bool moi = !File.Exists(TT_FileMau), them, doi;
            using (Database db = new Database(moi, true))
            {
                if (moi) db.Insunits = UnitsValue.Millimeters;
                else { db.ReadDwgFile(TT_FileMau, FileOpenMode.OpenForReadAndAllShare, true, ""); db.CloseInput(true); }
                Database dangLam = HostApplicationServices.WorkingDatabase;
                HostApplicationServices.WorkingDatabase = db; // đối tượng mới lấy mặc định từ đây, không đổi thì eWrongDatabase
                try
                {
                    using (Transaction tr = db.TransactionManager.StartTransaction())
                    {
                        them = TT_BoSungMau(db, tr, out doi);
                        BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                        foreach (KhoiSd g in KyHieuSd.Goc.Values)
                        {
                            BlockTableRecord b = (BlockTableRecord)tr.GetObject(bt[KyHieuSd.TIEN_TO_BLOCK + g.Ten], OpenMode.ForRead);
                            KhoiSd k = TT_DocKhoi(TT_Ruot(tr, b));
                            if (k.Net.Count == 0 || MauSd.Giong(k, TT_DocKhoi(TT_HinhKh(g, ObjectId.Null)))) continue;
                            k.Ten = g.Ten; k.Nghia = g.Nghia; k.Mau = g.Mau; k.Nua = g.Nua; KyHieuSd.TinhHop(k);
                            KyHieuSd.Thay[g.Ten] = k;
                            MauSd.Nguon[g.Ten] = (b.Comments ?? "").StartsWith(MauSd.THAY_BANG) ? b.Comments.Substring(MauSd.THAY_BANG.Length) : "sửa trong file mẫu";
                        }
                        foreach (ObjectId id in (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead))
                        {
                            LayerTableRecord l = (LayerTableRecord)tr.GetObject(id, OpenMode.ForRead);
                            LopMau m = new LopMau(); m.Argb = l.Color.ColorValue.ToArgb(); m.Mau = TT_TenMau(l.Color); m.KieuNet = ((LinetypeTableRecord)tr.GetObject(l.LinetypeObjectId, OpenMode.ForRead)).Name;
                            MauSd.LopDoc[l.Name] = m;
                        }
                        tr.Commit();
                    }
                }
                finally { HostApplicationServices.WorkingDatabase = dangLam; }
                if (!them) return;
                string cat = doi ? TT_ChoCat() + ".dwg" : null; // dấu gốc chỉ xét hình, màu và nét của layer: người dùng có thể đã sửa màu, chữ, thuộc tính trong ký hiệu bị thay
                try { if (cat != null) File.Copy(TT_FileMau, cat); db.SaveAs(TT_FileMau, DwgVersion.Current); }
                catch (System.Exception) { if (cat != null) File.Delete(cat); if (moi) throw; return; } // file đang mở nơi khác, chỉ thiếu vài ký hiệu mới: vẫn dùng được phần đã đọc, lần sau bổ sung
                Document doc = AcApp.DocumentManager.MdiActiveDocument;
                if (cat != null && doc != null) TT_BaoTl(doc.Editor, "File mẫu sơ đồ: ký hiệu, layer chưa ai sửa hình đã đổi theo bản plugin này; bản trước cất ở " + cat + ".");
            }
        }

        /// Đường dẫn (chưa có đuôi) để cất file mẫu đang có: không đè bản cất nào, hình người dùng sửa chỉ có ở đó.
        static string TT_ChoCat()
        {
            string g = Path.Combine(Path.GetDirectoryName(TT_FileMau), "MAU_SO_DO_cu_" + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture)), t = g;
            for (int i = 2; File.Exists(t + ".dwg"); i++) t = g + "_" + i;
            return t;
        }

        static string TT_TenMau(Color c) { return c.ColorMethod == ColorMethod.ByAci ? c.ColorIndex.ToString(CultureInfo.InvariantCulture) : c.ColorValue.R + "," + c.ColorValue.G + "," + c.ColorValue.B; }

        /// Thêm ký hiệu, layer file mẫu chưa có và bày ra model space; cái đã có mà người dùng chưa sửa (còn khớp dấu MauSd.DauGoc) thì theo hình gốc của bản plugin này (doi). Trả có thêm hoặc đổi gì không.
        static bool TT_BoSungMau(Database db, Transaction tr, out bool doi)
        {
            const double RONG = 45, CAO = 40; const int COT = 8; // mm, ô bày một ký hiệu
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead); LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
            ObjectId kieu = DamBaoKieuChu(db, tr); List<Entity> bay = new List<Entity>(); double y = 0; doi = false;
            Action<double, double, double, double, string> chu = delegate(double x0, double y0, double cao, double rong, string s)
            { MText t = new MText(); t.Contents = s; t.TextStyleId = kieu; t.TextHeight = cao; t.Width = rong; t.Attachment = AttachmentPoint.TopLeft; t.Location = new Point3d(x0, y0, 0); bay.Add(t); };
            if (!bt.Has(KyHieuSd.TIEN_TO_BLOCK + "VAN_CONG")) chu(0, 14, 3, COT * RONG, "MẪU SƠ ĐỒ CHỮA CHÁY: sửa hình bằng BEDIT (block " + KyHieuSd.TIEN_TO_BLOCK + "…, gốc 0,0 là điểm nối ống), sửa màu và nét bằng LAYER (" + MauSd.TIEN_TO_LOP + "…), rồi lưu file.");
            foreach (LoaiNet l in MauSd.Loai)
                foreach (KeyValuePair<string, LopPhang> p in l.Lop)
                {
                    y -= 5;
                    if (lt.Has(p.Key))
                    {
                        LayerTableRecord co = (LayerTableRecord)tr.GetObject(lt[p.Key], OpenMode.ForRead); string cu = co.Description;
                        if (cu == TT_DauLop(tr, co) && cu != TT_DauLop(p.Value)) { TT_LopGoc(db, tr, p.Key, p.Value); doi = true; }
                        continue;
                    }
                    TT_LopGoc(db, tr, p.Key, p.Value);
                    Line n = new Line(new Point3d(COT * RONG + 20, y, 0), new Point3d(COT * RONG + 50, y, 0)); n.Layer = p.Key; n.LinetypeScale = 0.25; bay.Add(n);
                    chu(COT * RONG + 54, y + 1, 2, 120, p.Key + ": " + l.Ten);
                }
            int i = -1;
            foreach (KhoiSd k in KyHieuSd.Goc.Values)
            {
                i++;
                if (bt.Has(KyHieuSd.TIEN_TO_BLOCK + k.Ten))
                {
                    BlockTableRecord co = (BlockTableRecord)tr.GetObject(bt[KyHieuSd.TIEN_TO_BLOCK + k.Ten], OpenMode.ForRead); string dau = MauSd.DauGoc(TT_DocKhoi(TT_Ruot(tr, co)));
                    if ((co.Comments ?? "").EndsWith(dau) && dau != MauSd.DauGoc(TT_DocKhoi(TT_HinhKh(k, ObjectId.Null)))) { co.UpgradeOpen(); TT_DungKhoi(tr, co, kieu, k); doi = true; }
                    continue;
                }
                double x0 = i % COT * RONG, y0 = -(i / COT) * CAO;
                BlockReference br = new BlockReference(new Point3d(x0 + RONG / 2 - (k.Hop[0] + k.Hop[2]) / 2, y0 - 13 - (k.Hop[1] + k.Hop[3]) / 2, 0), TT_DamBaoKhoi(db, tr, bt, kieu, k.Ten));
                br.Layer = MauSd.LopKhoi(k.Ten); bay.Add(br);
                chu(x0 + 2, y0 - 28, 1.5, RONG - 4, k.Ten + "\\P" + MauSd.TenKhoi(k.Ten));
            }
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
            foreach (Entity e in bay) { ms.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); }
            return doi || bay.Count > 0;
        }

        static string TT_DauLop(LopPhang g) { return MauSd.DauGoc(g.Mau.ToString(CultureInfo.InvariantCulture), TT_BeDay(g), g.Dut ? "DASHED" : "Continuous"); }
        static string TT_DauLop(Transaction tr, LayerTableRecord l) { return MauSd.DauGoc(TT_TenMau(l.Color), (int)l.LineWeight, ((LinetypeTableRecord)tr.GetObject(l.LinetypeObjectId, OpenMode.ForRead)).Name); }
        static int TT_BeDay(LopPhang g) { return g.Net > 0 ? g.Net : (int)LineWeight.ByLineWeightDefault; }

        static void TT_LopGoc(Database db, Transaction tr, string ten, LopPhang g)
        {
            TT_GanLop(db, tr, ten, Color.FromColorIndex(ColorMethod.ByAci, g.Mau), (LineWeight)TT_BeDay(g), g.Dut ? "DASHED" : "Continuous").Description = TT_DauLop(g);
        }

        static LayerTableRecord TT_GanLop(Database db, Transaction tr, string ten, Color mau, LineWeight day, string kieuNet)
        {
            LayerTableRecord l = (LayerTableRecord)tr.GetObject(DamBaoLayer(db, tr, ten, 7), OpenMode.ForWrite);
            l.Color = mau; l.LineWeight = day; l.LinetypeObjectId = TT_KieuNet(db, tr, kieuNet); return l;
        }

        /// Chép từ file mẫu sang bản vẽ những ký hiệu, layer hình này dùng mà bản vẽ CHƯA có. Gọi ngoài transaction; TT_VeHinhPhang tự tạo cái còn thiếu theo hình gốc.
        static void TT_ChepMau(Database db, HinhPhang h)
        {
            if (ttMauDoc == "") return;
            HashSet<string> khoi = new HashSet<string>(StringComparer.OrdinalIgnoreCase), lop = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead); LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
                foreach (KhoiPhang k in h.Khoi) if (!bt.Has(KyHieuSd.TIEN_TO_BLOCK + k.Ten)) khoi.Add(KyHieuSd.TIEN_TO_BLOCK + k.Ten);
                foreach (string t in new List<string>(h.Lop.Keys) { MauSd.TIEN_TO_LOP + "BANG" }) if (!lt.Has(MauSd.TenLop(t))) lop.Add(MauSd.TenLop(t));
                tr.Commit();
            }
            if (khoi.Count + lop.Count == 0) return;
            try
            {
                using (Database mau = new Database(false, true))
                {
                    mau.ReadDwgFile(TT_FileMau, FileOpenMode.OpenForReadAndAllShare, true, "");
                    TT_Chep(mau, mau.LayerTableId, lop, db, db.LayerTableId);
                    TT_Chep(mau, mau.BlockTableId, khoi, db, db.BlockTableId);
                }
            }
            catch (System.Exception ex) { TT_BaoTl(AcApp.DocumentManager.MdiActiveDocument.Editor, "Không chép được từ file mẫu sơ đồ (" + ex.Message + "): dùng ký hiệu, layer tự tạo."); }
        }

        static void TT_Chep(Database nguon, ObjectId bangNguon, ICollection<string> ten, Database dich, ObjectId bangDich)
        {
            using (ObjectIdCollection ids = new ObjectIdCollection())
            using (IdMapping bang = new IdMapping())
            {
                using (Transaction tr = nguon.TransactionManager.StartTransaction())
                {
                    SymbolTable b = (SymbolTable)tr.GetObject(bangNguon, OpenMode.ForRead);
                    foreach (string t in ten) if (b.Has(t)) ids.Add(b[t]);
                    tr.Commit();
                }
                if (ids.Count > 0) nguon.WblockCloneObjects(ids, bangDich, bang, DuplicateRecordCloning.Ignore, false);
            }
        }

        // ======================= block ⇒ KhoiSd (ảnh PNG vẽ đúng hình người dùng thay) =======================

        static List<Entity> TT_Ruot(Transaction tr, BlockTableRecord b)
        {
            List<Entity> ds = new List<Entity>();
            foreach (ObjectId id in b) { Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity; if (e != null) ds.Add(e); }
            return ds;
        }

        static void TT_XoaRuot(Transaction tr, BlockTableRecord b) { TT_XoaMoKhoa(tr, TT_Ruot(tr, b).ConvertAll<ObjectId>(e => e.ObjectId)); }

        /// Thứ không hiện ra khi chèn ký hiệu: bị block động ẩn, thuộc tính chưa có giá trị.
        static bool TT_KhongHien(Entity e) { AttributeDefinition a = e as AttributeDefinition; return !e.Visible || (a != null && (!a.Constant || a.Invisible)); }

        static KhoiSd TT_DocKhoi(IEnumerable<Entity> ds) { KhoiSd k = new KhoiSd(); foreach (Entity e in ds) TT_DocHinh(e, k, 0); return k; }

        static void TT_DocHinh(Entity e, KhoiSd k, int sau)
        {
            if (TT_KhongHien(e)) return;
            Func<bool, bool, NetPhang> net = delegate(bool kin, bool to) { NetPhang n = new NetPhang(); n.Kin = kin; n.To = to; k.Net.Add(n); return n; };
            Action<NetPhang, double, double, double> them = delegate(NetPhang n, double x, double y, double b) { n.Dinh.Add(new double[] { x, y, b }); };
            Line ln = e as Line; Polyline pl = e as Polyline; Circle tr = e as Circle; Arc cg = e as Arc; Solid sl = e as Solid; Hatch ha = e as Hatch; DBText dt = e as DBText; MText mt = e as MText;
            if (ln != null) { NetPhang n = net(false, false); them(n, ln.StartPoint.X, ln.StartPoint.Y, 0); them(n, ln.EndPoint.X, ln.EndPoint.Y, 0); }
            else if (pl != null)
            {
                NetPhang n = net(pl.Closed, false); n.Day = pl.NumberOfVertices > 0 ? pl.GetStartWidthAt(0) : 0;
                for (int i = 0; i < pl.NumberOfVertices; i++) { Point3d p = pl.GetPoint3dAt(i); them(n, p.X, p.Y, pl.Normal.Z < 0 ? -pl.GetBulgeAt(i) : pl.GetBulgeAt(i)); }
            }
            else if (tr != null) { NetPhang n = net(true, false); them(n, tr.Center.X - tr.Radius, tr.Center.Y, 1); them(n, tr.Center.X + tr.Radius, tr.Center.Y, 1); }
            else if (cg != null)
            {
                NetPhang n = net(false, false); them(n, cg.StartPoint.X, cg.StartPoint.Y, Math.Tan(cg.TotalAngle / 4) * (cg.Normal.Z < 0 ? -1 : 1)); them(n, cg.EndPoint.X, cg.EndPoint.Y, 0);
            }
            else if (sl != null) { NetPhang n = net(true, true); foreach (short i in new short[] { 0, 1, 3, 2 }) { Point3d p = sl.GetPointAt(i); them(n, p.X, p.Y, 0); } }
            else if (ha != null && (ha.IsSolidFill || ha.IsGradient))
                for (int i = 0; i < ha.NumberOfLoops; i++) // shortcut: lỗ trong hatch cũng tô đặc trên ảnh PNG (bản vẽ CAD vẫn đúng), sửa khi có ký hiệu cần lỗ
                {
                    NetPhang n = net(true, true); HatchLoop l = ha.GetLoopAt(i);
                    if (l.IsPolyline) foreach (BulgeVertex v in l.Polyline) them(n, v.Vertex.X, v.Vertex.Y, v.Bulge);
                    else foreach (Curve2d c in l.Curves) { Point2d[] p = c.GetSamplePoints(c is LineSegment2d ? 2 : 17); for (int j = 0; j + 1 < p.Length; j++) them(n, p[j].X, p[j].Y, 0); }
                }
            else if (dt != null || mt != null)
            {
                ChuPhang t = new ChuPhang(); string s = dt != null ? dt.TextString : mt.Contents; Point3d p;
                if (mt != null && (s.IndexOf('\\') >= 0 || s.IndexOf('{') >= 0)) s = mt.Text;
                t.Chu = s.Replace("\r", "").Replace('\n', ' ').Trim(); t.Cao = dt != null ? dt.Height : mt.TextHeight;
                if (t.Chu == "") return;
                if (mt != null && mt.Attachment == AttachmentPoint.MiddleCenter) p = mt.Location;
                else { Extents3d h; try { h = e.GeometricExtents; } catch (System.Exception) { return; } p = h.MinPoint + (h.MaxPoint - h.MinPoint) / 2; }
                t.U = p.X; t.V = p.Y; k.Chu.Add(t);
            }
            else if (e is Ellipse || e is Spline) // không nổ được: lấy 25 điểm
            {
                Curve c = (Curve)e; NetPhang n = net(false, false);
                for (int i = 0; i <= 24; i++) { Point3d p = c.GetPointAtParameter(c.StartParam + (c.EndParam - c.StartParam) * i / 24); them(n, p.X, p.Y, 0); }
            }
            else if (sau < SAU_TOI_DA) // block lồng, hatch gạch, polyline cũ, kích thước…
                using (DBObjectCollection con = new DBObjectCollection())
                {
                    try { e.Explode(con); } catch (System.Exception) { return; }
                    foreach (DBObject o in con) { Entity x = o as Entity; if (x != null) TT_DocHinh(x, k, sau + 1); o.Dispose(); }
                }
        }

        // ======================= PCCC_MAUSODO =======================
        [CommandMethod("PCCC_MAUSODO")]
        public void TT_LenhMauSoDo() { TT_ChayTl("PCCC_MAUSODO", TT_MauSoDo); }

        static void TT_MauSoDo()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument; Editor ed = doc.Editor;
            string viec = TT_HoiTu(ed, "Mẫu sơ đồ chữa cháy [Block/Layer/Mo/Goc] <Block>: ", new string[] { "Block", "Layer", "Mo", "Goc" }, "Block");
            TT_NapMau();
            if (viec == "Mo")
            {
                TT_In(ed, "MAUSODO", "mo=" + TT_FileMau);
                PhienThuyLuc.XongLenh(TT_GoiUi("TKPCCC.TinhToan.ThuyLuc.CuaSoMauSoDo", "MoFile", TT_FileMau, "file mẫu") ? "Mở file mẫu: sửa xong lưu lại là được, sơ đồ vẽ lần sau theo hình mới." : "File mẫu: " + TT_FileMau);
                return;
            }
            string pham = viec == "Goc" ? TT_HoiTu(ed, "Trả về mẫu gốc [Block/Layer/Tatca] <Block>: ", new string[] { "Block", "Layer", "Tatca" }, "Block") : viec;
            if (pham == "Tatca")
            {
                if (TT_HoiTu(ed, "Bỏ hết ký hiệu, layer đã thay? [Co/Khong] <Khong>: ", new string[] { "Co", "Khong" }, "Khong") != "Co") { TT_BaoTl(ed, "Giữ nguyên file mẫu."); return; }
                string cat = TT_ChoCat();
                foreach (string f in new string[] { TT_FileMau, TT_FileAnhXa }) if (File.Exists(f)) File.Move(f, cat + Path.GetExtension(f));
                TT_VeGoc(doc, KyHieuSd.Goc.Keys, MauSd.Loai);
                TT_NapMau();
                TT_In(ed, "MAUSODO", "goc=tatca cu=" + cat + ".dwg");
                PhienThuyLuc.XongLenh("Đã trả mọi ký hiệu, layer về mẫu gốc; file cũ cất ở " + cat + ".dwg.");
                return;
            }
            string khoa = pham == "Block" ? TT_HoiMau(ed, "Ký hiệu (khoá hoặc tên, không cần dấu, Enter = liệt kê): ", MauSd.DsKhoi()) : TT_HoiMau(ed, "Loại nét (khoá hoặc tên, không cần dấu, Enter = liệt kê): ", MauSd.DsLoai());
            if (viec == "Goc") TT_MauGoc(doc, pham, khoa); else if (pham == "Block") TT_MauBlock(doc, khoa); else TT_MauLayer(doc, MauSd.Loai.Find(l => l.Khoa == khoa));
            TT_NapMau();
            ed.Regen();
        }

        static string TT_HoiMau(Editor ed, string cau, List<KeyValuePair<string, string>> ds)
        {
            for (int lan = 0; lan < 10; lan++)
            {
                string s = TT_HoiChu(ed, cau).Trim(); List<string> r = MauSd.Tim(s, ds);
                if (r.Count == 1) return r[0];
                foreach (KeyValuePair<string, string> p in ds) if (r.Count == 0 || r.Contains(p.Key)) ed.WriteMessage("\n  " + p.Key.PadRight(16) + p.Value);
                ed.WriteMessage(s == "" ? "\n" : r.Count == 0 ? "\n[TKPCCC] Không có tên nào khớp \"" + s + "\": gõ một tên trong danh sách trên." : "\n[TKPCCC] \"" + s + "\" khớp " + r.Count + " tên ở trên: gõ rõ hơn.");
            }
            throw new System.Exception("gõ sai tên quá 10 lần, dừng lệnh (mẫu không đổi)");
        }

        static ObjectId TT_ChonMot(Editor ed, string cau, string loai)
        {
            PromptSelectionOptions o = new PromptSelectionOptions(); o.MessageForAdding = "\n" + cau;
            PromptSelectionResult r = loai == null ? ed.GetSelection(o) : ed.GetSelection(o, new SelectionFilter(new TypedValue[] { new TypedValue((int)DxfCode.Start, loai) }));
            if (r.Status != PromptStatus.OK || r.Value == null || r.Value.Count == 0) throw new System.Exception("chưa chọn được đối tượng nào, mẫu không đổi");
            return r.Value.GetObjectIds()[0];
        }

        static void TT_KiemGhiMau()
        {
            if (ttMauDoc == "") throw new System.Exception("không đọc được file mẫu " + TT_FileMau + ", mẫu không đổi");
            try { using (File.Open(TT_FileMau, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { } }
            catch (System.Exception ex) { throw new System.Exception("file mẫu đang mở ở chỗ khác hoặc không ghi được: lưu, đóng " + TT_FileMau + " rồi chạy lại (" + ex.Message + ")"); }
        }

        /// Mở file mẫu, chep (chép từ bản vẽ khác vào), sua (sửa trong transaction của file mẫu), ghi lại.
        static void TT_SuaMau(Action<Database> chep, Action<Database, Transaction> sua)
        {
            using (Database m = new Database(false, true))
            {
                m.ReadDwgFile(TT_FileMau, FileOpenMode.OpenForReadAndAllShare, true, ""); m.CloseInput(true);
                if (chep != null) chep(m);
                if (sua != null)
                {
                    Database dangLam = HostApplicationServices.WorkingDatabase; HostApplicationServices.WorkingDatabase = m;
                    try { using (Transaction tr = m.TransactionManager.StartTransaction()) { sua(m, tr); tr.Commit(); } }
                    finally { HostApplicationServices.WorkingDatabase = dangLam; }
                }
                m.SaveAs(TT_FileMau, DwgVersion.Current);
            }
        }

        /// Thay ký hiệu: định nghĩa PCCC_SD_<khoá> dựng ngay trong bản vẽ đang mở (sơ đồ đã vẽ đổi theo) rồi chép sang file mẫu.
        static void TT_MauBlock(Document doc, string khoa)
        {
            Editor ed = doc.Editor; Database db = doc.Database; KhoiSd g = KyHieuSd.Goc[khoa]; string ten = KyHieuSd.TIEN_TO_BLOCK + khoa, tu; double tl; int bo = 0;
            ObjectId chon = TT_ChonMot(ed, "Chọn block thay cho " + MauSd.TenKhoi(khoa) + ": ", "INSERT");
            double quay = TT_HoiSo(ed, "Góc quay thêm (độ) <0>: ", "độ", 0, false, -360, 360) * Math.PI / 180;
            TT_KiemGhiMau();
            ObjectId idKhoi; List<Entity> moi = new List<Entity>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockReference br = tr.GetObject(chon, OpenMode.ForRead) as BlockReference;
                if (br == null || br is Table) throw new System.Exception("đối tượng chọn không phải block, mẫu không đổi");
                BlockTableRecord nguon = (BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead); // block động: định nghĩa vô danh đúng trạng thái đang hiện
                if (nguon.IsFromExternalReference || nguon.IsDependent) throw new System.Exception("đó là bản vẽ tham chiếu (xref), mẫu không đổi");
                tu = TenBlock(br, tr);
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                if (bt.Has(ten) && nguon.ObjectId != bt[ten] && TT_ChuaKhoi(tr, nguon, bt[ten])) throw new System.Exception("block \"" + tu + "\" chứa chính ký hiệu " + ten + ": nổ (EXPLODE) phần đó rồi tạo block lại");
                foreach (Entity e in TT_Ruot(tr, nguon))
                {
                    if (TT_KhongHien(e)) continue;
                    try { moi.Add(e.GetTransformedCopy(Matrix3d.Displacement(Point3d.Origin - nguon.Origin))); } catch (System.Exception) { bo++; }
                }
                tl = MauSd.TiLeCo(g, MauSd.HopQuay(TT_DocKhoi(moi), quay));
                if (!(tl > 0)) throw new System.Exception("block \"" + tu + "\" không có nét nào để làm ký hiệu, mẫu không đổi");
                Matrix3d m = Matrix3d.Scaling(tl, Point3d.Origin) * Matrix3d.Rotation(quay, Vector3d.ZAxis, Point3d.Origin);
                BlockTableRecord b = (BlockTableRecord)tr.GetObject(idKhoi = TT_DamBaoKhoi(db, tr, bt, DamBaoKieuChu(db, tr), khoa), OpenMode.ForWrite);
                TT_XoaRuot(tr, b); b.Comments = MauSd.THAY_BANG + tu;
                foreach (Entity e in moi)
                {
                    e.TransformBy(m); b.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true);
                    Hatch h = e as Hatch; if (h != null && h.Associative) h.Associative = false; // đường biên nằm ở block cũ
                }
                double[] hop = MauSd.HopQuay(TT_DocKhoi(moi), 0);
                if (g.Nua > 0 && Math.Abs(hop[0] + hop[2]) > 0.3 * g.Nua) TT_BaoTl(ed, "Lưu ý: điểm chèn của block \"" + tu + "\" không ở giữa chiều dài, ký hiệu sẽ lệch khỏi chỗ ngắt ống. Đổi điểm gốc block (BEDIT) rồi thay lại.");
                tr.Commit();
            }
            using (ObjectIdCollection ids = new ObjectIdCollection { idKhoi })
                TT_SuaMau(delegate(Database mau) { using (IdMapping bang = new IdMapping()) db.WblockCloneObjects(ids, mau.BlockTableId, bang, DuplicateRecordCloning.Replace, false); }, null);
            TT_In(ed, "MAUSODO", "block=" + khoa + " ti_le=" + SoVn.Inv(tl, 6) + " goc=" + SoVn.Inv(quay * 180 / Math.PI, 2) + " doi_tuong=" + moi.Count + " bo=" + bo + " tu=" + tu);
            PhienThuyLuc.XongLenh("Đã thay ký hiệu " + MauSd.TenKhoi(khoa) + " bằng block \"" + tu + "\"" + (bo > 0 ? " (bỏ " + bo + " đối tượng không chép được)." : "."));
        }

        static bool TT_ChuaKhoi(Transaction tr, BlockTableRecord b, ObjectId tim)
        {
            foreach (Entity e in TT_Ruot(tr, b))
            {
                BlockReference r = e as BlockReference;
                if (r != null && (r.BlockTableRecord == tim || TT_ChuaKhoi(tr, (BlockTableRecord)tr.GetObject(r.BlockTableRecord, OpenMode.ForRead), tim))) return true;
            }
            return false;
        }

        /// Lấy layer của đối tượng chọn làm mẫu cho loại nét: tên (nếu là layer riêng của người dùng), màu, bề dày, kiểu nét.
        static void TT_MauLayer(Document doc, LoaiNet loai)
        {
            Editor ed = doc.Editor; Database db = doc.Database; string ten, kieuNet; Color mau; LineWeight day;
            ObjectId chon = TT_ChonMot(ed, "Chọn một đối tượng nằm trên layer dùng cho " + loai.Ten + ": ", null);
            TT_KiemGhiMau();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                LayerTableRecord l = (LayerTableRecord)tr.GetObject(((Entity)tr.GetObject(chon, OpenMode.ForRead)).LayerId, OpenMode.ForRead);
                ten = l.Name; mau = l.Color; day = l.LineWeight; kieuNet = ((LinetypeTableRecord)tr.GetObject(l.LinetypeObjectId, OpenMode.ForRead)).Name;
                tr.Commit();
            }
            bool dungTen = MauSd.DungTen(ten); ICollection<string> dich = dungTen ? (ICollection<string>)new string[] { ten } : loai.Lop.Keys;
            TT_SuaMau(delegate(Database m) { TT_Chep(db, db.LinetypeTableId, new string[] { kieuNet }, m, m.LinetypeTableId); }, delegate(Database m, Transaction tr) { foreach (string t in dich) TT_GanLop(m, tr, t, mau, day, kieuNet); });
            Dictionary<string, string> ax = new Dictionary<string, string>(MauSd.AnhXa);
            if (dungTen) ax[loai.Khoa] = ten; else ax.Remove(loai.Khoa);
            MauSd.GhiAnhXa(TT_FileAnhXa, ax);
            if (!dungTen) TT_LopBanVe(db, loai, delegate(Transaction tr, string t) { TT_GanLop(db, tr, t, mau, day, kieuNet); });
            TT_In(ed, "MAUSODO", "layer=" + loai.Khoa + " mau=" + TT_TenMau(mau) + " day=" + (int)day + " doi_ten=" + (dungTen ? 1 : 0) + " kieu=" + kieuNet + " ten=" + ten);
            PhienThuyLuc.XongLenh(loai.Ten + ": " + (dungTen ? "vẽ trên layer \"" + ten + "\"." : "lấy màu, nét của layer \"" + ten + "\"."));
        }

        /// Layer gốc của loại nét có trong bản vẽ đang mở.
        static void TT_LopBanVe(Database db, LoaiNet loai, Action<Transaction, string> viec)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
                foreach (string t in loai.Lop.Keys) if (lt.Has(t)) viec(tr, t);
                tr.Commit();
            }
        }

        static void TT_MauGoc(Document doc, string pham, string khoa)
        {
            TT_KiemGhiMau();
            LoaiNet loai = pham == "Block" ? null : MauSd.Loai.Find(l => l.Khoa == khoa);
            TT_SuaMau(null, delegate(Database m, Transaction tr)
            {
                if (loai != null) { foreach (KeyValuePair<string, LopPhang> p in loai.Lop) TT_LopGoc(m, tr, p.Key, p.Value); return; }
                BlockTable bt = (BlockTable)tr.GetObject(m.BlockTableId, OpenMode.ForRead);
                TT_DungKhoi(tr, (BlockTableRecord)tr.GetObject(bt[KyHieuSd.TIEN_TO_BLOCK + khoa], OpenMode.ForWrite), DamBaoKieuChu(m, tr), KyHieuSd.Goc[khoa]);
            });
            if (loai != null) { Dictionary<string, string> ax = new Dictionary<string, string>(MauSd.AnhXa); if (ax.Remove(khoa)) MauSd.GhiAnhXa(TT_FileAnhXa, ax); }
            TT_VeGoc(doc, loai == null ? new string[] { khoa } : new string[0], loai == null ? new List<LoaiNet>() : new List<LoaiNet> { loai });
            TT_In(doc.Editor, "MAUSODO", "goc=" + pham.ToLowerInvariant() + " khoa=" + khoa);
            PhienThuyLuc.XongLenh("Đã trả về mẫu gốc: " + (loai == null ? MauSd.TenKhoi(khoa) : loai.Ten) + ".");
        }

        /// Ký hiệu, layer gốc của sơ đồ đang có trong bản vẽ đang mở: trả về hình, màu, nét gốc.
        static void TT_VeGoc(Document doc, IEnumerable<string> khoi, List<LoaiNet> loai)
        {
            Database db = doc.Database;
            foreach (LoaiNet l in loai) { LoaiNet l0 = l; TT_LopBanVe(db, l0, delegate(Transaction tr, string t) { TT_LopGoc(db, tr, t, l0.Lop[t]); }); }
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                foreach (string k in khoi) if (bt.Has(KyHieuSd.TIEN_TO_BLOCK + k)) TT_DungKhoi(tr, (BlockTableRecord)tr.GetObject(bt[KyHieuSd.TIEN_TO_BLOCK + k], OpenMode.ForWrite), DamBaoKieuChu(db, tr), KyHieuSd.Goc[k]);
                tr.Commit();
            }
            doc.Editor.Regen();
        }
    }
}
