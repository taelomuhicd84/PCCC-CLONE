// DLL chỉ cho thu_kl_mau.ps1: đếm như PCCC_BOC, in từng bản chèn, layer, thử bảng layer của CaiDat, chèn block động. C# 5.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.KhoiLuong;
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
                else if (v[0] == "web") GuiWeb();
                else if (v[0] == "ca") typeof(ThuKlMau).GetMethod("Ca" + v[1], BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null);
                else if (v[0] == "ds") { List<string[]> ds = Lenh.KL_DsMauBlock(); In("ds n=" + ds.Count + " cua_toi=" + string.Join(",", ds.Where(x => x[4] == "cua_toi").Select(x => x[0] + ":" + x[3] + ":" + File.Exists(x[5]))) + " mau_du_anh=" + ds.Where(x => x[4] == "mau").All(x => File.Exists(x[5]))); }
            }
            catch (System.Exception ex) { In("LOI " + ex); }
        }

        // ---------- gán, đổi tên từ cửa sổ (thu_kl_mau.ps1 lần 7): mỗi phép in "ca DUNG" hoặc "ca SAI" ----------

        static Database Db { get { return AcApp.DocumentManager.MdiActiveDocument.Database; } }
        static void Kt(string ten, string thay, string mong) { In("ca " + (thay == mong ? "DUNG " + ten : "SAI " + ten + " << " + thay + " >> mong " + mong)); }
        static void Co(string ten, string thay, string chua) { thay = Lenh.BoDau(thay); In("ca " + (thay.Contains(chua) ? "DUNG " + ten : "SAI " + ten + " << " + thay + " >> phai co " + chua)); }
        static string Dem() { return string.Join(" ", Lenh.DemBanVe(Db).OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => p.Key + "=" + So(p.Value))); }
        static string BocDem() { string l = Lenh.KL_BocLai(); return l != "" ? l : Dem(); }
        static object Goi(string ham, params object[] a) { try { return typeof(Lenh).GetMethods(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static).First(x => x.Name == ham && x.GetParameters().Length == a.Length).Invoke(null, a); } catch (TargetInvocationException ex) { throw ex.InnerException; } }
        static T Lam<T>(Func<Transaction, T> v) { using (Transaction tr = Db.TransactionManager.StartTransaction()) { T k = v(tr); tr.Commit(); return k; } }
        static void Them(Transaction tr, Entity e) { ((BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(Db), OpenMode.ForWrite)).AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); }
        /// Nét dài m mét (bản vẽ mm); mau 0 = theo layer.
        static void Net(string lop, double y, double m, short mau)
        {
            Lam(tr =>
            {
                LayerTable lt = (LayerTable)tr.GetObject(Db.LayerTableId, OpenMode.ForWrite);
                if (!lt.Has(lop)) { LayerTableRecord l = new LayerTableRecord { Name = lop }; lt.Add(l); tr.AddNewlyCreatedDBObject(l, true); }
                Line a = new Line(new Point3d(0, y, 0), new Point3d(m * 1000, y, 0)); a.LayerId = lt[lop]; if (mau > 0) a.ColorIndex = mau;
                Them(tr, a); return 0;
            });
        }
        /// n bản chèn của block chữ nhật w x h (ten "=MA": block của plugin cho mã đó, chèn bằng ChenThietBi).
        static void Dat(string ten, int n, double y, double w, double h)
        {
            Lam(tr =>
            {
                for (int i = 0; i < n; i++)
                {
                    Point3d p = new Point3d(3000 * i, y, 0);
                    if (ten[0] == '=') { Goi("ChenThietBi", Db, tr, Goi("KL_MaBlock", ten.Substring(1)), p, 1.0, 0.0); continue; }
                    BlockTable bt = (BlockTable)tr.GetObject(Db.BlockTableId, OpenMode.ForWrite);
                    if (!bt.Has(ten))
                    {
                        BlockTableRecord b = new BlockTableRecord { Name = ten }; bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
                        Polyline c = new Polyline(); double[][] d = { new[] { -w, -h }, new[] { w, -h }, new[] { w, h }, new[] { -w, h } };
                        for (int k = 0; k < 4; k++) c.AddVertexAt(k, new Point2d(d[k][0] / 2, d[k][1] / 2), 0, 0, 0);
                        c.Closed = true; b.AppendEntity(c); tr.AddNewlyCreatedDBObject(c, true);
                    }
                    Them(tr, new BlockReference(p, bt[ten]));
                }
                return 0;
            });
        }
        static List<BlockReference> Chen(Transaction tr) { return ((BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(Db), OpenMode.ForRead)).Cast<ObjectId>().Select(i => tr.GetObject(i, OpenMode.ForRead) as BlockReference).Where(r => r != null).ToList(); }
        static string Khoi() { return Lam(tr => string.Join(" ", Chen(tr).GroupBy(r => r.Name).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => g.Key + ":" + g.Count()))); }
        static void LayMau(string ten, string ma) { Lam(tr => Goi("KL_ThayBlock", Db, tr, Chen(tr).First(r => r.Name == ten).ObjectId, ma, false)); }
        static LopLa L(string ten, int mau) { return Lenh.KL_Phien().Lop.First(l => l.Lop == ten && l.Mau == mau); }
        static BlockLa B(string ten) { return Lenh.KL_Phien().Block.First(b => b.Ten == ten); }

        static void CaLop()
        {
            Net("PCCC_ONG_DN25", 0, 10, 0); Net("PCCC_ONG_DN25", 1000, 4, 1); Net("PCCC_DAY_BC_10", 2000, 7, 0); BocDem();
            Lenh.KL_GanLop(L("PCCC_ONG_DN25", 1), "ONG_DN32"); Lenh.KL_GanLop(L("PCCC_DAY_BC_10", 256), "-");
            const string DU = "ONG_DN25=10 ONG_DN32=4"; // 10 m theo layer, 4 m màu đỏ gán DN32, 7 m dây không đếm
            Kt("G-T2 truoc khi doi ten", BocDem(), DU);
            Lenh.KL_DoiTenLop("ONG_DN25", "ONG NHANH"); Lenh.KL_DoiTenLop("DAY_BC_10", "DAY TIN HIEU"); Kt("G-T2 doi ten layer: so nhu cu", BocDem(), DU);
            Lenh.KL_BoTen("$."); Kt("G-T2 doi ca bo ten: so nhu cu", BocDem(), DU);
            Lenh.KL_GanLop(Lenh.KL_Phien().Lop.First(l => l.Mau == 1), "-"); Kt("G-T2 bo not net do", BocDem(), "ONG_DN25=10");
            Kt("G-T2 tra ve ten goc: nhan", Lenh.KL_BoTen("PCCC_"), ""); Kt("G-T2 tra ve ten goc: theo lan gan sau cung", BocDem(), "ONG_DN25=10");
            // G-T3
            Net("PCCC_ONG_DN40", 3000, 10, 0); BocDem(); LopLa cu = L("PCCC_ONG_DN40", 256), sai = new LopLa { Lop = cu.Lop, Mau = cu.Mau, KieuNet = cu.KieuNet };
            Lenh.KL_DoiTenLop("ONG_DN40", "ONG 40 CUA TOI"); Kt("G-T3 phien dang mo doi ten theo", cu.Lop, "ONG 40 CUA TOI");
            Co("G-T3 layer khong con trong ban ve: tu choi", Lenh.KL_GanLop(sai, "-"), "khong con trong ban ve"); Kt("G-T3 khong ghi khoa sai", Lenh.KL_DuLieu().GanLop.Keys.Count(k => k.StartsWith("PCCC_ONG_DN40|")).ToString(), "0");
            Kt("G-T3 khong dem o dong vua doi ten", Lenh.KL_GanLop(cu, "-") + BocDem(), "ONG_DN25=10");
            // G-T11
            Net("TUYEN 7", 4000, 9, 0); BocDem(); Lenh.KL_GanLop(L("TUYEN 7", 256), "ONG_DN50"); string truoc = BocDem(); Kt("G-T11 truoc", truoc, "ONG_DN25=10 ONG_DN50=9");
            Co("G-T11 ten layer dang gan ma khac: tu choi", Lenh.KL_DoiTenLop("ONG_DN25", "TUYEN 7"), "gan cho ong_dn50"); Kt("G-T11 so khong doi", BocDem(), truoc);
            // mã gợi ý không có trong danh mục: lệnh Nhanhet ngay sau đây phải bỏ qua
            Net("LOP LA", 5000, 3, 0); BocDem(); L("LOP LA", 256).GoiY = new GoiY { Ma = "KHONG_CO", Chac = 1 };
        }

        static void CaBlock()
        {
            Dat("=BC_CHUONG", 2, 0, 0, 0); Kt("G-T7 truoc", BocDem(), "BC_CHUONG=2");
            Lenh.KL_GanBlock(B("BC_CHUONG"), "-"); Kt("G-T7 Khong dem thang MA_VT", BocDem(), "");
            Lenh.KL_GanBlock(B("BC_CHUONG"), "BC_COI_DEN"); Kt("G-T7 chon ma khac thang MA_VT", BocDem(), "BC_COI_DEN=2");
            Lenh.KL_GanBlock(B("BC_CHUONG"), ""); Kt("G-T7 bo gan: ve MA_VT", BocDem(), "BC_CHUONG=2");
            Co("G-T7 khong con gi de bo: noi ro", Lenh.KL_GanBlock(B("BC_CHUONG"), ""), "ma_vt");
            Dat("KH LA", 2, 5000, 90, 90); BocDem(); Lenh.KL_GanBlock(B("KH LA"), "BC_NHIET");
            Co("G-T11 ten block dang gan ma khac: tu choi", Lenh.KL_DoiTenBlock("BC_NUTAN", "KH LA"), "gan cho bc_nhiet"); Kt("G-T11 so khong doi", BocDem(), "BC_CHUONG=2 BC_NHIET=2");
            // G-T12: 5 cái máy đoán theo tên + 1 cái vừa lấy làm mẫu
            Dat("DAU BAO KHOI", 5, 10000, 300, 300); Dat("KY HIEU MOI", 1, 15000, 400, 200); LayMau("KY HIEU MOI", "BC_KHOI"); BocDem();
            object[] a = { "BC_KHOI", "" }; Kt("G-T12 thay het: khong loi", (string)Goi("KL_ThayBanVe", a), ""); Co("G-T12 bao so da doi", (string)a[1], "da doi 5 ky hieu");
            Kt("G-T12 block may doan doi hinh", Khoi(), "BC_CHUONG:2 KH LA:2 KY HIEU MOI:6"); Kt("G-T12 dem du 6", BocDem(), "BC_CHUONG=2 BC_KHOI=6 BC_NHIET=2");
            a = new object[] { "BC_KHOI", "" }; Goi("KL_ThayBanVe", a); Co("G-T12 lan nua: noi khong co gi doi", (string)a[1], "khong co ky hieu");
            // G-T14: bảng gán đang bị giữ lúc đổi tên
            string j = Path.Combine(Environment.GetEnvironmentVariable("TKPCCC_MAU_RIENG"), "mau_cua_toi.json");
            using (new FileStream(j, FileMode.Open, FileAccess.Read, FileShare.Read)) Kt("G-T14 khong ghi duoc bang: bao loi", (Lenh.KL_DoiTenBlock("BC_KHOI", "KH MOI") != "").ToString(), "True");
            Kt("G-T14 ban ve, thu vien con ten cu", Khoi() + " " + ThuVien("KY HIEU MOI") + ThuVien("KH MOI"), "BC_CHUONG:2 KH LA:2 KY HIEU MOI:6 TrueFalse");
            BocDem(); BlockLa k = B("KY HIEU MOI"); Kt("G-T14 lam lai duoc", Lenh.KL_DoiTenBlock("BC_KHOI", "KH MOI"), ""); Kt("G-T14 thu vien ten moi", ThuVien("KY HIEU MOI") + "" + ThuVien("KH MOI"), "FalseTrue");
            Kt("G-T3 block cua phien doi ten theo", k.Ten, "KH MOI"); Kt("G-T14 so nhu cu", BocDem(), "BC_CHUONG=2 BC_KHOI=6 BC_NHIET=2");
            // G-T10: bấm Không đếm rồi lệnh Gan ngay sau đây
            Dat("KHX", 1, 20000, 120, 120); BocDem(); Lenh.KL_GanBlock(B("KHX"), "-");
        }
        static void CaGan() { Kt("G-T10 lenh Gan thang Khong dem cua cua so", BocDem(), "BC_CHUONG=2 BC_KHOI=6 BC_LUA=1 BC_NHIET=2"); }
        static bool ThuVien(string ten)
        {
            using (Database d = new Database(false, true))
            {
                d.ReadDwgFile(Path.Combine(Environment.GetEnvironmentVariable("TKPCCC_MAU_RIENG"), "PCCC_CUA_TOI.dwg"), FileOpenMode.OpenForReadAndAllShare, true, "");
                using (Transaction tr = d.TransactionManager.StartTransaction()) { bool co = ((BlockTable)tr.GetObject(d.BlockTableId, OpenMode.ForRead)).Has(ten); tr.Commit(); return co; }
            }
        }

        // G-T8, ba bản vẽ chung thư viện riêng: KH1 vuông 300x300 lấy làm BC_COI_DEN; bản hai có KH1 khác là 300x100 (cùng một nét kín, chỉ khác hình)
        static void CaHinh1() { Dat("KH1", 1, 0, 300, 300); LayMau("KH1", "BC_COI_DEN"); Kt("G-T8 ban goc", BocDem(), "BC_COI_DEN=1"); }
        static void CaHinh2()
        {
            Dat("KH1", 6, 0, 300, 100); Kt("G-T8 trung ten khac hinh: chua gan", BocDem() + B("KH1").DaGan, "False");
            Dat("=BC_COI_DEN", 2, 5000, 0, 0); Kt("G-T8 chen hai cai: chi dem hai cai do", BocDem(), "BC_COI_DEN=2");
            Kt("G-T8 KH1 cua ho con nguyen, block chen ten khac", Lam(tr => Chen(tr).Count(r => r.Name == "KH1") + " " + Chen(tr).Count(r => r.Name.StartsWith("KH1_")) + " " + ((BlockTableRecord)tr.GetObject(((BlockTable)tr.GetObject(Db.BlockTableId, OpenMode.ForRead))["KH1"], OpenMode.ForRead)).Cast<ObjectId>().Count()), "6 2 1");
            Kt("G-T8 hinh chen ra la hinh cua thu vien (vuong)", Lam(tr => { Extents3d k = Chen(tr).First(r => r.Name.StartsWith("KH1_")).GeometricExtents; return So((k.MaxPoint.X - k.MinPoint.X) / (k.MaxPoint.Y - k.MinPoint.Y)); }), "1");
            Lenh.KL_TraMau("BC_COI_DEN"); Kt("G-T8 tra ve mau: KH1 cua ho van khong dem", BocDem(), "BC_COI_DEN=2");
        }
        static void CaHinh3() { Dat("KH1", 3, 0, 300, 300); Kt("G-T8 ban ve cu dung hinh: van dem sau khi tra ve mau", BocDem(), "BC_COI_DEN=3"); LayMau("KH1", "BC_COI_DEN"); }
        // bản vẽ khác lấy KH1 khác hình cho chính mã đó: thư viện đổi sang hình mới
        static void CaHinh4()
        {
            Dat("KH1", 2, 0, 300, 100); Kt("G-T8 lay lai: truoc khi lay chua dem", BocDem(), ""); LayMau("KH1", "BC_COI_DEN"); Kt("G-T8 lay lai: dem hinh moi", BocDem(), "BC_COI_DEN=2");
            Dat("=BC_COI_DEN", 1, 5000, 0, 0); Kt("G-T8 lay lai: chen dung block do", Khoi(), "KH1:3");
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
                    In(nhan + " block [" + ten + "] p=" + So(r.Position.X) + "," + So(r.Position.Y) + " goc=" + So(r.Rotation * 180 / Math.PI) + " lop=" + r.Layer + " co=" + (k == null ? "0" : So(Math.Max(k.Value.MaxPoint.X - k.Value.MinPoint.X, k.Value.MaxPoint.Y - k.Value.MinPoint.Y))) + " ma=" + ma + " tt=" + n + " dong=" + r.IsDynamicBlock
                        + (k == null ? "" : " tam=" + So((k.Value.MinPoint.X + k.Value.MaxPoint.X) / 2) + "," + So((k.Value.MinPoint.Y + k.Value.MaxPoint.Y) / 2) + " cao/rong=" + So((k.Value.MaxPoint.Y - k.Value.MinPoint.Y) / (k.Value.MaxPoint.X - k.Value.MinPoint.X))));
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

        /// Gõ đè BC_KHOI = 9, BC_NHIET = 5, thêm một dòng tự gõ tên rồi gửi thật tới máy chủ giả; in gói nhận được.
        static void GuiWeb()
        {
            TKPCCC.KhoiLuong.PhienKl p = Lenh.KL_Phien();
            p.Dong.First(x => x.Ma == "BC_KHOI").Chot = 9; p.Dong.First(x => x.Ma == "BC_NHIET").Chot = 5;
            p.Dong.Add(new TKPCCC.KhoiLuong.Dong { Muc = "KHAC", Ma = "TAY_1", Ten = "Gia treo", Dvt = "bo", Cach = TKPCCC.KhoiLuong.CachKl.Tay, Chot = 2 });
            Lenh.KL_TinhLai(); p = Lenh.KL_Phien();
            string nhan = "", nhac, loi;
            TcpListener may = new TcpListener(IPAddress.Loopback, 0); may.Start();
            Thread t = new Thread(delegate()
            {
                using (TcpClient c = may.AcceptTcpClient()) using (NetworkStream s = c.GetStream())
                {
                    List<byte> b = new List<byte>(); byte[] o = new byte[65536]; int n, dau, dai = -1;
                    while ((n = s.Read(o, 0, o.Length)) > 0)
                    {
                        b.AddRange(o.Take(n)); string chu = Encoding.GetEncoding(28591).GetString(b.ToArray()); dau = chu.IndexOf("\r\n\r\n", StringComparison.Ordinal);
                        if (dau < 0) continue;
                        if (dai < 0) dai = int.Parse(System.Text.RegularExpressions.Regex.Match(chu, @"Content-Length: (\d+)").Groups[1].Value);
                        if (b.Count >= dau + 4 + dai) { nhan = Encoding.UTF8.GetString(b.ToArray(), dau + 4, dai); break; }
                    }
                    byte[] tl = Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Length: 2\r\nConnection: close\r\n\r\n{}"); s.Write(tl, 0, tl.Length);
                }
            });
            t.IsBackground = true; t.Start();
            string cu = Environment.GetEnvironmentVariable("TKPCCC_URL");
            Environment.SetEnvironmentVariable("TKPCCC_URL", "http://127.0.0.1:" + ((IPEndPoint)may.LocalEndpoint).Port);
            try { loi = Lenh.KL_GuiWeb(out nhac); } finally { Environment.SetEnvironmentVariable("TKPCCC_URL", cu); }
            t.Join(5000); may.Stop();
            In("web loi=[" + loi + "]"); In("web nhac=[" + Lenh.BoDau(nhac) + "]");
            Dictionary<string, object> goi = (Dictionary<string, object>)new JavaScriptSerializer().DeserializeObject(nhan);
            Func<object, Dictionary<string, double>> doc = x => ((object[])x).Cast<Dictionary<string, object>>().ToDictionary(k => (string)k["ma"], k => Convert.ToDouble(k["sl"], CultureInfo.InvariantCulture));
            Dictionary<string, double> tong = doc(goi["dong"]), cong = new Dictionary<string, double>();
            foreach (string m in new[] { "BC_KHOI", "BC_NHIET", "DAY_BC_10" }) In("web tong " + m + "=" + (tong.ContainsKey(m) ? So(tong[m]) : "khong co"));
            foreach (Dictionary<string, object> k in (object[])goi["khu_vuc"])
                foreach (KeyValuePair<string, double> x in doc(k["dong"]))
                {
                    double c; cong.TryGetValue(x.Key, out c); cong[x.Key] = c + x.Value;
                    if (x.Key == "BC_KHOI" || x.Key == "BC_NHIET" || x.Key == "DAY_BC_10") In("web khu [" + Lenh.BoDau((string)k["ten"]) + "] " + x.Key + "=" + So(x.Value));
                }
            In("web co_dong_go_tay=" + tong.ContainsKey("TAY_1") + " lech_khu=[" + string.Join(",", tong.Where(x => !cong.ContainsKey(x.Key) || Math.Abs(cong[x.Key] - x.Value) > 0.0015).Select(x => x.Key)) + "]");
            // số trong gói phải bằng cột Dùng của bảng, từng mã
            In("web lech_bang=[" + string.Join(",", p.Dong.Where(x => !x.An && x.Dung > 0 && x.Ma != "TAY_1").GroupBy(x => x.Ma).Where(g => !tong.ContainsKey(g.Key) || Math.Abs(tong[g.Key] - g.Sum(x => x.Dung)) > 0.0015).Select(g => g.Key)) + "] so_ma=" + tong.Count);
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
            DateTime gio = File.GetLastWriteTimeUtc(CaiDat.FileCaiDat); // hai lần ghi rơi cùng một nhịp đồng hồ: giờ ghi y hệt
            CaiDat.LuuLopDay(new[] { new[] { "CHUONG 2", "5", "Continuous", "BC", "", "DAY_NGUON_15_FR" } }); File.SetLastWriteTimeUtc(CaiDat.FileCaiDat, gio);
            k("ghi hai lan cung gio: theo bang moi", CaiDat.TenLop("DAY_NGUON_15_FR") == "CHUONG 2");
            // cai_dat.json dùng chung với bot chat (lưu ở luồng nền), YouTube, AutoCAD thứ hai
            string tep = CaiDat.FileCaiDat, goc = File.ReadAllText(tep);
            using (new FileStream(tep, FileMode.Open, FileAccess.Read, FileShare.Write)) CaiDat.Luu("thu_x", "1"); // nơi khác chặn đọc, không chặn ghi
            k("khong doc duoc tep thi khong ghi de", CaiDat.LopDay()[0][0] == "CHUONG 2");
            Thread nen = new Thread(() => { for (int i = 0; i < 50; i++) CaiDat.Luu("thu_nen_" + i, "1"); }); nen.Start();
            for (int i = 0; i < 50; i++) CaiDat.Luu("thu_chinh_" + i, "1");
            nen.Join();
            k("hai luong cung luu: khong mat khoa nao", CaiDat.DocTatCa().Keys.Count(x => x.StartsWith("thu_nen_") || x.StartsWith("thu_chinh_")) == 100 && CaiDat.LopDay()[0][0] == "CHUONG 2");
            int hut = 0; nen = new Thread(() => { for (int i = 0; i < 100; i++) CaiDat.Luu("thu_doc_" + i, "1"); }); nen.Start();
            while (nen.IsAlive) if (CaiDat.LopDay()[0][0] != "CHUONG 2") hut++;
            k("vua luu vua doc: doc ra bang that, khong lan luu nao hong", hut == 0 && CaiDat.DocTatCa().Keys.Count(x => x.StartsWith("thu_doc_")) == 100);
            string duong = @"D:\Du an\A|\\may\chung\"; CaiDat.Luu("thu_duong", duong); CaiDat.Luu("thu_x", "2"); // lưu khoá khác: ghi lại cả tệp
            k("duong dan giu du dau gach nguoc", CaiDat.Doc("thu_duong", "") == duong);
            // trang Báo cháy lưu dây theo tên layer: đổi tên trong bảng thì theo tên mới, đúng dòng khi hai dòng cùng mã
            Action<string[]> bang = ten => CaiDat.LuuLopDay(ten.Select(x => new[] { x, "1", "Continuous", "BC", "", "DAY_BC" }));
            bang(new[] { "DAY A", "DAY B" }); CaiDat.Luu("day_zm", "DAY B");
            bang(new[] { "DAY A", "DAY C" }); string lan1 = CaiDat.DayVaiTro("zm"); bang(new[] { "DAY A", "DAY D" });
            k("doi ten layer hai lan: day da chon theo ten moi", lan1 == "DAY C" && CaiDat.DayVaiTro("zm") == "DAY D");
            bang(new[] { "DAY A" }); string xoa = CaiDat.DayVaiTro("zm"); CaiDat.LuuLopDay(new[] { new[] { "DAY N", "5", "Continuous", "BC", "", "DAY_NGUON_15_FR" } });
            k("xoa dong layer: day sang dong cung ma, het dong cung ma thi ve layer goc", xoa == "DAY A" && CaiDat.DayVaiTro("zm") == "PCCC_DAY_BC");
            Action<string, string, string[][]> hai = (bc, ng, doi) => CaiDat.LuuLopDay(new[] { new[] { bc, "1", "Continuous", "BC", "", "DAY_BC" }, new[] { ng, "2", "Continuous", "BC", "", "DAY_NGUON_15_FR" } }, doi);
            hai("LOP 1", "LOP 2", null); CaiDat.Luu("day_zm", "LOP 1"); CaiDat.Luu("day_chuong", "LOP 2"); hai("LOP 2", "LOP 1", new[] { new[] { "LOP 1", "LOP 2" }, new[] { "LOP 2", "LOP 1" } });
            k("hoan doi ten hai dong: day theo dong cua no", CaiDat.DayVaiTro("zm") == "LOP 2" && CaiDat.DayVaiTro("chuong") == "LOP 1");
            hai("LOP 1", "LOP 2", null); k("sua cot Ma, giu ten: day giu layer da chon", CaiDat.DayVaiTro("zm") == "LOP 2" && CaiDat.DayVaiTro("chuong") == "LOP 1");
            File.WriteAllText(tep, goc);
            CaiDat.Luu("lop_day", giu);
        }
    }
}
