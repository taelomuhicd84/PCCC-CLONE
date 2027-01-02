// Lệnh PCCC_NAPBLOCK: chép hàng loạt block chọn từ các bản vẽ mẫu vào thư viện sưu tầm PCCC_SUU_TAM.dwg, để thao tác spec "chen" chèn lại bằng tên. C# 5.
// Danh sách .json: {"ra": tệp đích (bỏ trống = PCCC_SUU_TAM.dwg cạnh PCCC_Blocks.dwg), "muc":[{"tep","khoi","ten", "ma", "rong"|"cao"|"tl", "goc":"giu"|"giua"|"duoi"|[x,y]}]}.
// rong, cao: mm muốn có; tl: nhân vào số đo trong bản vẽ nguồn; bỏ cả ba = đổi theo INSUNITS của nguồn. goc [x,y] theo toạ độ trong định nghĩa block gốc. Đường dẫn tương đối tính từ thư mục của danh sách.
// Block trong thư viện tự đủ hình: mọi nét ở layer 0 và mang sẵn màu, kiểu nét, bề dày của layer cũ; chữ Unicode, kiểu PCCC_ARIAL; đơn vị mm.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        [CommandMethod("PCCC_NAPBLOCK")] public void LenhNapBlock() { Chay(NapBlock); }

        const string NAP_CU = "$cu$"; // tên tạm của bản đang bị thay, dọn trước khi ghi

        [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
        static extern bool MoveFileEx(string cu, string moi, int co);

        static void NapBlock()
        {
            Editor ed = AcApp.DocumentManager.MdiActiveDocument.Editor;
            string s = HoiChu(ed, "File danh sách block .json", true);
            if (string.IsNullOrEmpty(s)) return;
            string f = Path.GetFullPath(s.Trim('"')), thuMuc = Path.GetDirectoryName(f);
            Dictionary<string, object> goi = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.DeserializeObject(File.ReadAllText(f, Encoding.UTF8)) as Dictionary<string, object>;
            if (goi == null) throw new System.Exception("danh sách phải là {\"muc\":[...]}");
            List<Dictionary<string, object>> muc = DS(Lay(goi, "muc"), "muc").Cast<object>().Select(x => x as Dictionary<string, object> ?? new Dictionary<string, object>()).ToList();
            Func<Dictionary<string, object>, string> tepCua = delegate(Dictionary<string, object> o)
            {
                string t = LayChu(o, "tep", "");
                try { return t == "" ? "" : Path.GetFullPath(Path.Combine(thuMuc, t)); } catch (System.Exception) { return t; } // đường dẫn sai: lỗi của riêng mục đó, báo lúc chép
            };
            string ra = LayChu(goi, "ra", "");
            ra = ra == "" ? Path.Combine(ThuMucBlockPccc, "PCCC_SUU_TAM.dwg") : Path.GetFullPath(Path.Combine(thuMuc, ra));
            if (muc.Any(o => tepCua(o).Equals(ra, StringComparison.OrdinalIgnoreCase))) throw new System.Exception("\"ra\" trùng một bản vẽ nguồn: " + ra);
            bool co = File.Exists(ra);
            if (co)
                try { using (new FileStream(ra, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { } }
                catch (System.Exception ex) { throw new System.Exception("không ghi được " + ra + " (đang mở ở AutoCAD hoặc chỉ đọc), giữ nguyên bản cũ, chưa nạp gì: " + ex.Message); }

            string moi = Path.ChangeExtension(ra, ".tam.dwg");
            if (!co && File.Exists(moi)) throw new System.Exception("không có " + ra + " mà còn " + moi + " của lần chạy bị tắt ngang, chưa nạp gì: mở xem, đủ hình thì đổi tên thành " + Path.GetFileName(ra) + ", không thì xoá, rồi chạy lại");

            FileDanhMuc dm = DocDanhMuc();
            HashSet<string> daCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string chep = Path.Combine(Path.GetTempPath(), "tkpccc_nap_" + Guid.NewGuid().ToString("N") + ".dwg");
            int nap = 0, loi = 0; bool daGhi = false;
            Action<Dictionary<string, object>, string> bao = (o, cau) => ed.WriteMessage("\n[TKPCCC] NAP " + (muc.IndexOf(o) + 1) + " \"" + LayChu(o, "ten", "") + "\" " + cau);
            Database dangLam = HostApplicationServices.WorkingDatabase;
            try
            {
                using (Database tv = new Database(!co, true))
                {
                    if (co) { tv.ReadDwgFile(ra, FileOpenMode.OpenForReadAndAllShare, true, ""); tv.CloseInput(true); }
                    else tv.Insunits = UnitsValue.Millimeters;
                    foreach (IGrouping<string, Dictionary<string, object>> nhom in muc.GroupBy(tepCua, StringComparer.OrdinalIgnoreCase))
                        using (Database nguon = new Database(false, true))
                        {
                            string hong = null;
                            try
                            {
                                if (nhom.Key == "") throw new System.Exception("thiếu \"tep\"");
                                File.Copy(nhom.Key, chep, true); // không mở tệp nguồn: chỉ đọc bản chép
                                File.SetAttributes(chep, FileAttributes.Normal);
                                nguon.ReadDwgFile(chep, FileOpenMode.OpenForReadAndAllShare, true, "");
                                nguon.CloseInput(true);
                                doanUnitless.Remove(nguon.UnmanagedObject); // bộ nhớ đoán đơn vị theo địa chỉ: bản vẽ trước đã đóng có thể nằm đúng địa chỉ này
                            }
                            catch (System.Exception ex) { hong = "không đọc được " + nhom.Key + ": " + ex.Message; }
                            foreach (Dictionary<string, object> o in nhom)
                            {
                                KiemEsc();
                                try
                                {
                                    if (hong != null) throw new System.Exception(hong);
                                    if (daCo.Contains(LayChu(o, "ten", ""))) throw new System.Exception("trùng \"ten\" với mục đã nạp ở trên");
                                    string cau = Nap_Mot(nguon, o, dm, tv);
                                    daCo.Add(LayChu(o, "ten", ""));
                                    nap++; bao(o, cau);
                                }
                                catch (System.Exception ex) { loi++; bao(o, "LỖI: " + ex.Message); }
                            }
                            doanUnitless.Remove(nguon.UnmanagedObject); // nguồn sắp đóng: bản vẽ mở sau có thể nằm đúng địa chỉ này
                        }
                    if (nap > 0)
                    {
                        HostApplicationServices.WorkingDatabase = tv;
                        Nap_DonMoCoi(tv);
                        Directory.CreateDirectory(Path.GetDirectoryName(ra));
                        tv.SaveAs(moi, DwgVersion.Current);
                    }
                }
                if (nap > 0)
                {
                    using (FileStream x = new FileStream(moi, FileMode.Open, FileAccess.ReadWrite)) x.Flush(true);
                    daGhi = true;
                    // thay đè (1) và ghi thẳng xuống đĩa (8) trong một bước; File.Replace đổi tên hai bước, tắt ngang ở giữa là mất kho
                    if (!MoveFileEx(moi, ra, 1 | 8)) throw new System.Exception("không thay được " + ra + ", " + nap + " block vừa đọc chưa vào kho" + (File.Exists(ra) ? ", giữ nguyên bản cũ" : ", bản mới còn ở " + moi) + ": " + new System.ComponentModel.Win32Exception().Message);
                }
            }
            finally
            {
                HostApplicationServices.WorkingDatabase = dangLam;
                foreach (string x in daGhi && !File.Exists(ra) ? new[] { chep } : new[] { chep, moi }) try { File.Delete(x); } catch (System.Exception) { } // không che lỗi chính
            }
            ed.WriteMessage("\n[TKPCCC] PCCC_NAPBLOCK nap=" + nap + " loi=" + loi + (nap > 0 ? " -> " : ", không ghi ") + ra);
        }

        /// Một mục của danh sách: chép sang database tạm, làm sạch, cân cỡ, rồi chép vào thư viện tv. Trả câu báo; lỗi thì ném, tv không đổi.
        static string Nap_Mot(Database nguon, Dictionary<string, object> o, FileDanhMuc dm, Database tv)
        {
            string ten = LayChu(o, "ten", ""), khoi = LayChu(o, "khoi", ""), ma = LayChu(o, "ma", "");
            try { SymbolUtilityServices.ValidateSymbolName(ten, false); }
            catch (System.Exception) { throw new System.Exception("\"ten\" không hợp lệ (trống hoặc có ký tự < > / \\ \" : ; ? * | , = `)"); }
            if (ten.Contains(KL_CON) || ten.StartsWith(NAP_CU, StringComparison.Ordinal)) throw new System.Exception("\"ten\" không được chứa " + KL_CON + " hoặc " + NAP_CU);
            if (TimMa(dm, ten) != null) throw new System.Exception("\"ten\" trùng mã của block mẫu trong PCCC_Blocks.dwg: đặt tên khác, mã ghi ở \"ma\"");
            if (ma != "")
            {
                VatTu v = TimMa(dm, ma);
                if (v == null || v.loai != "block") throw new System.Exception("không có mã thiết bị \"" + ma + "\" trong vat_tu.json");
                ma = v.ma;
            }
            string[] co = new[] { "rong", "cao", "tl" }.Where(x => Lay(o, x) != null).ToArray();
            if (co.Length > 1) throw new System.Exception("chỉ ghi một trong rong, cao, tl");
            double tri = co.Length == 0 ? HeSoMet(nguon) * 1000 : D(Lay(o, co[0]));
            if (!(tri > 0) || double.IsInfinity(tri)) throw new System.Exception("\"" + co[0] + "\" phải > 0");

            ObjectId id = ObjectId.Null;
            using (Transaction ts = nguon.TransactionManager.StartTransaction())
            {
                BlockTable bs = (BlockTable)ts.GetObject(nguon.BlockTableId, OpenMode.ForRead);
                if (khoi != "" && bs.Has(khoi)) id = bs[khoi];
                if (id.IsNull) throw new System.Exception("không có block \"" + khoi + "\" trong " + LayChu(o, "tep", ""));
                BlockTableRecord b = (BlockTableRecord)ts.GetObject(id, OpenMode.ForRead);
                if (b.IsLayout || b.IsAnonymous || b.IsFromExternalReference || b.IsFromOverlayReference || b.IsDependent) throw new System.Exception("\"" + khoi + "\" là Xref, layout hoặc block không tên");
                Nap_ThuTu(ts, id, new HashSet<ObjectId>()); // nguon chỉ nằm trong bộ nhớ, không lưu lại
                ts.Commit();
            }

            Database dangLam = HostApplicationServices.WorkingDatabase;
            using (Database tam = new Database(true, true))
            try
            {
                HostApplicationServices.WorkingDatabase = tam; // đối tượng mới lấy mặc định từ WorkingDatabase, không đổi thì eWrongDatabase
                KL_ChepRieng(nguon, id, khoi, tam, ten, false, DuplicateRecordCloning.Replace);
                string cau = Nap_LamSach(tam, ten, ma, co.Length == 0 ? "tl" : co[0], tri, Lay(o, "goc"));
                if (co.Length == 0) cau += ", nguồn theo " + TenDonVi(nguon);
                HostApplicationServices.WorkingDatabase = tv;
                using (Transaction tr = tv.TransactionManager.StartTransaction())
                {
                    BlockTable bt = (BlockTable)tr.GetObject(tv.BlockTableId, OpenMode.ForRead);
                    ObjectId cu = bt.Has(ten) ? bt[ten] : ObjectId.Null, goc;
                    if (!cu.IsNull) KL_DoiTenKhoi(tv, tr, ten, NAP_CU + ten);
                    using (Transaction tt = tam.TransactionManager.StartTransaction()) { goc = ((BlockTable)tt.GetObject(tam.BlockTableId, OpenMode.ForRead))[ten]; tt.Commit(); }
                    using (ObjectIdCollection ids = new ObjectIdCollection(new[] { goc }))
                    using (IdMapping bang = new IdMapping())
                        tam.WblockCloneObjects(ids, tv.BlockTableId, bang, DuplicateRecordCloning.Ignore, false); // kiểu nét, kiểu chữ trùng tên: giữ của thư viện
                    if (!cu.IsNull)
                    {
                        foreach (ObjectId r in Nap_BanChen(tr, cu)) ((BlockReference)tr.GetObject(r, OpenMode.ForWrite, false, true)).BlockTableRecord = bt[ten];
                        cau += ", thay bản cũ";
                    }
                    tr.Commit();
                }
                return cau;
            }
            finally { HostApplicationServices.WorkingDatabase = dangLam; } // trước khi tam đóng
        }

        /// Thứ tự vẽ (DRAWORDER) của khoi và mọi khối con thành thứ tự thật của đối tượng, rồi bỏ bảng ACAD_SORTENTS: WblockCloneObjects chép sang bản vẽ khác là bảng đó rỗng, WIPEOUT nổi lên che chữ.
        static void Nap_ThuTu(Transaction tr, ObjectId khoi, HashSet<ObjectId> daXet)
        {
            if (!daXet.Add(khoi)) return;
            BlockTableRecord b = (BlockTableRecord)tr.GetObject(khoi, OpenMode.ForRead);
            foreach (ObjectId id in b)
            {
                BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                if (br == null) continue;
                Nap_ThuTu(tr, br.BlockTableRecord, daXet);
                if (br.IsDynamicBlock) Nap_ThuTu(tr, br.DynamicBlockTableRecord, daXet);
            }
            if (b.ExtensionDictionary.IsNull) return;
            DBDictionary d = (DBDictionary)tr.GetObject(b.ExtensionDictionary, OpenMode.ForRead);
            if (!d.Contains("ACAD_SORTENTS")) return;
            DrawOrderTable bang = (DrawOrderTable)tr.GetObject(d.GetAt("ACAD_SORTENTS"), OpenMode.ForWrite);
            using (ObjectIdCollection ve = bang.GetFullDrawOrder(0)) Nap_Xep(tr, b, ve);
            bang.Erase();
        }

        /// Xếp lại đối tượng trong khối theo thuTu (đủ mọi đối tượng, dưới lên trên): chuyển sang khối tạm rồi chuyển về, mã đối tượng giữ nguyên nên block động vẫn động.
        static void Nap_Xep(Transaction tr, BlockTableRecord b, ObjectIdCollection thuTu)
        {
            if (b.Cast<ObjectId>().SequenceEqual(thuTu.Cast<ObjectId>())) return;
            using (BlockTableRecord tam = new BlockTableRecord { Name = "$xep$" })
            {
                ((BlockTable)tr.GetObject(b.Database.BlockTableId, OpenMode.ForWrite)).Add(tam);
                tr.AddNewlyCreatedDBObject(tam, true);
                if (!b.IsWriteEnabled) b.UpgradeOpen();
                tam.AssumeOwnershipOf(thuTu);
                b.AssumeOwnershipOf(thuTu);
                tam.Erase();
            }
        }

        /// Mọi bản chèn của một định nghĩa, kể cả bản đã đổi tham số của block động.
        static List<ObjectId> Nap_BanChen(Transaction tr, ObjectId khoi)
        {
            BlockTableRecord b = (BlockTableRecord)tr.GetObject(khoi, OpenMode.ForRead);
            List<ObjectId> kq = new List<ObjectId>();
            using (ObjectIdCollection c = b.GetBlockReferenceIds(true, true)) kq.AddRange(c.Cast<ObjectId>());
            if (b.IsDynamicBlock) using (ObjectIdCollection c = b.GetAnonymousBlockIds()) foreach (ObjectId a in c) kq.AddRange(Nap_BanChen(tr, a));
            return kq;
        }

        /// Xoá khối con, khối vô danh và bản bị thay không còn ai dùng; lặp vì khối con lồng nhau.
        static void Nap_DonMoCoi(Database tv)
        {
            for (bool con = true; con; )
                using (Transaction tr = tv.TransactionManager.StartTransaction())
                using (ObjectIdCollection ids = new ObjectIdCollection())
                {
                    foreach (ObjectId id in (BlockTable)tr.GetObject(tv.BlockTableId, OpenMode.ForRead))
                    {
                        BlockTableRecord b = (BlockTableRecord)tr.GetObject(id, OpenMode.ForRead);
                        if (!b.IsLayout && (b.IsAnonymous || b.Name.Contains(KL_CON) || b.Name.StartsWith(NAP_CU, StringComparison.Ordinal))) ids.Add(id);
                    }
                    tv.Purge(ids); // chỉ còn lại khối không ai dùng
                    foreach (ObjectId id in ids) tr.GetObject(id, OpenMode.ForWrite).Erase();
                    con = ids.Count > 0;
                    tr.Commit();
                }
        }

        // ---------- làm sạch một block trong database tạm ----------

        static string Nap_LamSach(Database tam, string ten, string ma, string cachCo, double tri, object goc)
        {
            string cau;
            using (Transaction tr = tam.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(tam.BlockTableId, OpenMode.ForRead);
                BlockTableRecord b = (BlockTableRecord)tr.GetObject(bt[ten], OpenMode.ForWrite);
                Func<List<BlockTableRecord>> moiKhoi = () => bt.Cast<ObjectId>().Select(x => (BlockTableRecord)tr.GetObject(x, OpenMode.ForWrite)).Where(x => !x.IsLayout).ToList();
                foreach (BlockTableRecord k in moiKhoi()) if (!k.IsDynamicBlock && !k.IsAnonymous) Nap_No(tr, k);
                List<BlockTableRecord> khoi = moiKhoi();
                ObjectId kieu = DamBaoKieuChu(tam, tr);
                List<string> moHo = new List<string>();
                bool chuThich = b.Annotative == AnnotativeStates.True;
                foreach (BlockTableRecord k in khoi)
                {
                    if (k.IsFromExternalReference || k.IsFromOverlayReference) throw new System.Exception("block chứa Xref \"" + k.Name + "\"");
                    if (k.Annotative == AnnotativeStates.True) k.Annotative = AnnotativeStates.False; // cỡ theo mm, không theo tỉ lệ chú thích của bản vẽ
                    k.Units = UnitsValue.Millimeters;
                    foreach (ObjectId id in k)
                    {
                        Entity e = tr.GetObject(id, OpenMode.ForWrite, false, true) as Entity;
                        if (e == null) continue;
                        if (e is MInsertBlock) throw new System.Exception("block chứa dãy MINSERT, không đo được cỡ: vẽ lại thành từng bản chèn rồi nạp");
                        if (e is ProxyEntity) throw new System.Exception("block chứa đối tượng của phần mềm khác (proxy), nổ ra nét thường rồi lấy lại");
                        if (e is RasterImage && !(e is Wipeout) || e is UnderlayReference || e is Ole2Frame) throw new System.Exception("block chứa ảnh hoặc nền PDF nằm ở tệp khác");
                        if (e.Annotative == AnnotativeStates.True) e.Annotative = AnnotativeStates.False;
                        Nap_Chu(tr, e, kieu, moHo);
                        BlockReference br = e as BlockReference;
                        if (br != null) foreach (ObjectId a in br.AttributeCollection) Nap_Chu(tr, (Entity)tr.GetObject(a, OpenMode.ForWrite, false, true), kieu, moHo);
                    }
                }
                Dictionary<ObjectId, int> co = new Dictionary<ObjectId, int>();
                foreach (BlockTableRecord k in khoi) Nap_Co(tr, k.ObjectId, co);
                int an = 0; SortedSet<string> lech = new SortedSet<string>();
                foreach (BlockTableRecord k in khoi) Nap_VeLop0(tr, k, k.ObjectId != b.ObjectId, co, ref an, lech);

                double[] h = Nap_Khung(tr, b.ObjectId, Matrix3d.Identity, null);
                if (h == null) throw new System.Exception("block rỗng: không có nét nào đang hiện (chữ không tính)");
                double canh = cachCo == "rong" ? h[2] - h[0] : cachCo == "cao" ? h[3] - h[1] : 1, kl = tri / canh;
                if (!(canh > 1e-9)) throw new System.Exception("hình không có " + (cachCo == "rong" ? "bề rộng" : "chiều cao") + " để cân theo \"" + cachCo + "\"");
                Point3d p = b.Origin; IList xy = goc as IList; string g = goc as string;
                if (g == "giua") p = new Point3d((h[0] + h[2]) / 2, (h[1] + h[3]) / 2, p.Z);
                else if (g == "duoi") p = new Point3d((h[0] + h[2]) / 2, h[1], p.Z);
                else if (xy != null && xy.Count == 2) p = new Point3d(D(xy[0]), D(xy[1]), p.Z);
                else if (goc != null && g != "giu") throw new System.Exception("\"goc\" phải là \"giu\", \"giua\", \"duoi\" hoặc [x,y]");
                if (b.IsDynamicBlock)
                {
                    if (Math.Abs(kl - 1) > 1e-4) throw new System.Exception("block động không đổi cỡ được mà còn động (hệ số " + Nap_So(kl, 4) + "): ghi \"tl\":1 rồi chỉnh tỉ lệ lúc chèn, hoặc vẽ lại");
                    b.Origin = p;
                }
                else
                {
                    Matrix3d m = Matrix3d.Scaling(kl, Point3d.Origin) * Matrix3d.Displacement(Point3d.Origin - p);
                    foreach (ObjectId id in b)
                    {
                        Entity e = tr.GetObject(id, OpenMode.ForWrite, false, true) as Entity; if (e == null) continue;
                        e.TransformBy(m);
                        MText c = e as MText; // TransformBy bỏ sót cao chữ tuyệt đối ghi trong MTEXT
                        if (c != null) c.Contents = R_NAP_CAO.Replace(c.Contents, x => x.Groups[1].Success ? "\\H" + (double.Parse(x.Groups[1].Value, CultureInfo.InvariantCulture) * kl).ToString("0.######", CultureInfo.InvariantCulture) + ";" : x.Value);
                    }
                    b.Origin = Point3d.Origin;
                }
                if (ma != "")
                {
                    List<AttributeDefinition> cu = b.Cast<ObjectId>().Select(x => tr.GetObject(x, OpenMode.ForWrite) as AttributeDefinition).Where(a => a != null && a.Tag.Equals(TAG_MA, StringComparison.OrdinalIgnoreCase)).ToList();
                    foreach (AttributeDefinition a in cu) { a.Constant = false; a.TextString = ma; } // hằng thì bản chèn không mang thuộc tính, dem không thấy
                    if (cu.Count == 0) ThemAttDef(b, tr, kieu, TAG_MA, ma, b.Origin);
                }
                if (b.IsDynamicBlock) b.UpdateAnonymousBlocks();
                h = Nap_Khung(tr, b.ObjectId, Matrix3d.Identity, null);
                cau = Nap_So(h[2] - h[0], 1) + " x " + Nap_So(h[3] - h[1], 1) + " mm, " + Nap_SoNet(tr, b.ObjectId) + " nét" + (ma == "" ? "" : ", mã " + ma) + (b.IsDynamicBlock ? ", động" : "")
                    + (chuThich ? ", vốn là block chú thích nên hình gốc theo cỡ trên giấy" : "") + (an == 0 ? "" : ", " + an + " đối tượng ở layer đang tắt trong nguồn") + (lech.Count == 0 ? "" : ", màu khối con có thể lệch: " + string.Join(", ", lech))
                    + (moHo.Count == 0 ? "" : ", chữ không chắc bảng mã: " + string.Join(", ", moHo.Distinct()));
                tr.Commit();
            }
            using (Transaction tr = tam.TransactionManager.StartTransaction())
            using (ObjectIdCollection thua = new ObjectIdCollection())
            {
                List<ObjectId> lop = ((LayerTable)tr.GetObject(tam.LayerTableId, OpenMode.ForRead)).Cast<ObjectId>().Where(x => x != tam.LayerZero).ToList();
                foreach (ObjectId x in lop) thua.Add(x);
                tam.Purge(thua); // chỉ còn lại layer không ai dùng
                foreach (ObjectId x in thua) tr.GetObject(x, OpenMode.ForWrite).Erase(); // WblockCloneObjects tự kéo theo Defpoints khi nguồn có layer đó, dù không nét nào dùng
                string con = string.Join(", ", lop.Where(x => !thua.Contains(x)).Select(x => ((LayerTableRecord)tr.GetObject(x, OpenMode.ForRead)).Name));
                tr.Commit();
                return cau + (con == "" ? "" : ", còn kéo theo layer: " + con);
            }
        }

        static string Nap_So(double v, int le) { return Math.Round(v, le).ToString(CultureInfo.InvariantCulture); }

        /// Khung {x0, y0, x1, y1} của nét đang hiện, không kể chữ, đi cả vào khối con (GeometricExtents của bản chèn tính cả chữ và trạng thái ẩn của block động). Không có nét ⇒ null.
        static double[] Nap_Khung(Transaction tr, ObjectId khoi, Matrix3d m, double[] h)
        {
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(khoi, OpenMode.ForRead))
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null || !e.Visible || e is DBText || e is MText) continue;
                BlockReference br = e as BlockReference;
                if (br != null) { h = Nap_Khung(tr, br.BlockTableRecord, m * br.BlockTransform, h); continue; }
                Extents3d x;
                try { using (Entity c = e.GetTransformedCopy(m)) x = c is Polyline ? Nap_NetDay((Polyline)c) : c.GeometricExtents; }
                catch (System.Exception) // khối con co giãn lệch phương: biến đổi hộp
                {
                    try { x = e.GeometricExtents; x.TransformBy(m); } catch (System.Exception) { continue; } // tia, nét suy biến không có hộp
                }
                if (h == null) h = new[] { x.MinPoint.X, x.MinPoint.Y, x.MaxPoint.X, x.MaxPoint.Y };
                else { h[0] = Math.Min(h[0], x.MinPoint.X); h[1] = Math.Min(h[1], x.MinPoint.Y); h[2] = Math.Max(h[2], x.MaxPoint.X); h[3] = Math.Max(h[3], x.MaxPoint.Y); }
            }
            return h;
        }

        /// Hộp của polyline kể cả bề rộng nét (GeometricExtents chỉ lấy đường tim): chấm tròn vẽ bằng DONUT to gấp mấy lần đường tim.
        static Extents3d Nap_NetDay(Polyline p)
        {
            Extents3d x = p.GeometricExtents;
            for (int i = 0; i < p.NumberOfVertices - (p.Closed ? 0 : 1); i++)
            {
                double a = p.GetStartWidthAt(i) / 2, b = p.GetEndWidthAt(i) / 2;
                if (a + b <= 0) continue;
                if (p.GetSegmentType(i) == SegmentType.Arc)
                    using (CircularArc3d c = p.GetArcSegmentAt(i))
                    using (BoundBlock3d h = c.OrthoBoundBlock)
                    {
                        Vector3d r = new Vector3d(Math.Max(a, b), Math.Max(a, b), 0);
                        x.AddPoint(h.GetMinimumPoint() - r); x.AddPoint(h.GetMaximumPoint() + r);
                    }
                else if (p.GetSegmentType(i) == SegmentType.Line)
                    using (LineSegment3d c = p.GetLineSegmentAt(i))
                    {
                        Vector3d n = c.Direction.CrossProduct(p.Normal);
                        x.AddPoint(c.StartPoint + n * a); x.AddPoint(c.StartPoint - n * a); x.AddPoint(c.EndPoint + n * b); x.AddPoint(c.EndPoint - n * b);
                    }
            }
            return x;
        }

        /// Số đối tượng đang hiện, tính cả trong khối con, không kể thuộc tính.
        static int Nap_SoNet(Transaction tr, ObjectId khoi)
        {
            int n = 0;
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(khoi, OpenMode.ForRead))
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null || !e.Visible || e is AttributeDefinition) continue;
                n += e is BlockReference ? Nap_SoNet(tr, ((BlockReference)e).BlockTableRecord) : 1;
            }
            return n;
        }

        /// Kích thước, chú dẫn, bảng thành nét và chữ thường: đổi cỡ thì số đo tự nhảy, lại kéo theo kiểu chữ của bản vẽ cũ.
        static void Nap_No(Transaction tr, BlockTableRecord b)
        {
            using (ObjectIdCollection thuTu = new ObjectIdCollection()) // nét nổ ra đứng đúng chỗ của đối tượng cũ trong thứ tự vẽ
            {
                foreach (ObjectId id in b.Cast<ObjectId>().ToList())
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (!(e is Dimension || e is Leader || e is MLeader || e is FeatureControlFrame || e is Table)) { thuTu.Add(id); continue; }
                    int[] k = null;
                    using (DBObjectCollection manh = new DBObjectCollection())
                    {
                        e.Explode(manh);
                        foreach (Entity n in manh.Cast<Entity>().ToList())
                        {
                            if (n is DBPoint) { n.Dispose(); continue; } // điểm đo của kích thước
                            thuTu.Add(b.AppendEntity(n)); tr.AddNewlyCreatedDBObject(n, true);
                            k = Nap_Kieu(n);
                            if (k[0] == 2) using (Color c = e.Color) n.Color = c;
                            if (k[1] == 2) n.LinetypeId = e.LinetypeId;
                            if (k[2] == 2) n.LineWeight = e.LineWeight;
                            if (n.LayerId == b.Database.LayerZero) n.LayerId = e.LayerId;
                        }
                    }
                    tr.GetObject(id, OpenMode.ForWrite, false, true).Erase(); // layer khoá vẫn xoá được
                }
                Nap_Xep(tr, b, thuTu);
            }
        }

        // ---------- chữ ----------

        static readonly Regex R_NAP_KY_HIEU = new Regex("^(symbol|wingdings|webdings|gdt|amgdt)", RegexOptions.IgnoreCase); // phông hình vẽ: đổi sang Arial là mất hình
        static readonly Regex R_NAP_MTEXT = new Regex(@"\\[fF](?<font>[^|;]*)(?<kieu>[^;]*);|\\S(?<so>[^;]*);|\\[ACcHQTWp][^;]*;|\\.|(?<ngoac>[{}])|(?<chu>[^\\{}]+)", RegexOptions.Singleline);

        static readonly Regex R_NAP_CAO = new Regex(@"\\\\|\\H(\d*\.?\d+);"); // \H2.5; là cao tuyệt đối, \H0.5x; là tương đối; \\ là dấu gạch chéo thật

        /// Chữ, MText, thuộc tính (một dòng, nhiều dòng): đổi mã cũ về Unicode theo phông của nó, rồi về kiểu PCCC_ARIAL.
        static void Nap_Chu(Transaction tr, Entity e, ObjectId kieu, List<string> moHo)
        {
            DBText t = e as DBText; AttributeDefinition ad = e as AttributeDefinition; AttributeReference ar = e as AttributeReference;
            MText m = e as MText ?? (ad != null && ad.IsMTextAttributeDefinition ? ad.MTextAttributeDefinition : ar != null && ar.IsMTextAttribute ? ar.MTextAttribute : null);
            if (t == null && m == null) return;
            TextStyleTableRecord s = (TextStyleTableRecord)tr.GetObject(t != null ? t.TextStyleId : m.TextStyleId, OpenMode.ForRead);
            string font = string.IsNullOrEmpty(s.Font.TypeFace) ? s.FileName : s.Font.TypeFace;
            if (R_NAP_KY_HIEU.IsMatch(font)) return;
            if (ad != null) ad.Prompt = ChuVn.VeUnicode(ad.Prompt, font);
            if (m != null)
            {
                string c = Nap_MText(m.Contents, font, moHo);
                m.Contents = s.XScale > 0 && Math.Abs(s.XScale - 1) > 1e-3 ? "\\W" + Nap_So(s.XScale, 4) + ";" + c : c; // độ hẹp nằm ở kiểu chữ cũ
                m.TextStyleId = kieu;
            }
            if (t != null)
            {
                if (m == null) t.TextString = ChuVn.VeUnicode(t.TextString, font, moHo);
                t.TextStyleId = kieu;
                if (m == null) t.AdjustAlignment(t.Database);
                else if (ad != null) ad.MTextAttributeDefinition = m;
                else ar.MTextAttribute = m;
            }
        }

        static string Nap_MText(string s, string font, List<string> moHo)
        {
            Stack<string> ngoai = new Stack<string>(); // phông trước dấu { để trả lại sau dấu }
            return R_NAP_MTEXT.Replace(s, delegate(Match x)
            {
                if (x.Groups["font"].Success)
                {
                    font = x.Groups["font"].Value;
                    return R_NAP_KY_HIEU.IsMatch(font) ? x.Value : "\\fArial" + Regex.Replace(x.Groups["kieu"].Value, @"\|[cp]\d+", "") + "|c0|p34;";
                }
                if (x.Groups["so"].Success) return "\\S" + ChuVn.VeUnicode(x.Groups["so"].Value, font, moHo) + ";";
                if (x.Groups["chu"].Success) return ChuVn.VeUnicode(x.Value, font, moHo);
                if (x.Value == "{") ngoai.Push(font);
                else if (x.Value == "}" && ngoai.Count > 0) font = ngoai.Pop();
                return x.Value;
            });
        }

        // ---------- layer 0 ----------

        /// Màu, kiểu nét, bề dày: 0 = trị riêng, 1 = ByLayer, 2 = ByBlock.
        static int[] Nap_Kieu(Entity e)
        {
            int mau;
            using (Color c = e.Color) mau = c.IsByLayer ? 1 : c.IsByBlock ? 2 : 0;
            return new[] { mau, e.LinetypeId == e.Database.ByLayerLinetype ? 1 : e.LinetypeId == e.Database.ByBlockLinetype ? 2 : 0, e.LineWeight == LineWeight.ByLayer ? 1 : e.LineWeight == LineWeight.ByBlock ? 2 : 0 };
        }

        static void Nap_DatKieu(Entity e, int[] cach, LayerTableRecord l)
        {
            Database db = l.Database;
            if (cach[0] == 0) using (Color c = l.Color) e.Color = c;
            else if (cach[0] > 0) e.ColorIndex = cach[0] == 1 ? 256 : 0;
            if (cach[1] >= 0) e.LinetypeId = cach[1] == 0 ? l.LinetypeObjectId : cach[1] == 1 ? db.ByLayerLinetype : db.ByBlockLinetype;
            if (cach[2] >= 0) e.LineWeight = cach[2] == 0 ? l.LineWeight : cach[2] == 1 ? LineWeight.ByLayer : LineWeight.ByBlock;
            e.LayerId = db.LayerZero;
        }

        /// Khối có nét lấy trị từ bên ngoài không: bit i = theo LAYER của bản chèn (nét ByLayer trên layer 0), bit i+3 = theo trị của bản chèn (ByBlock); i = màu, kiểu nét, bề dày.
        static int Nap_Co(Transaction tr, ObjectId khoi, Dictionary<ObjectId, int> nho)
        {
            int co;
            if (nho.TryGetValue(khoi, out co)) return co;
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(khoi, OpenMode.ForRead))
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null) continue;
                bool lop0 = e.LayerId == e.Database.LayerZero;
                int con = e is BlockReference ? Nap_Co(tr, ((BlockReference)e).BlockTableRecord, nho) : 63 & ~7; // nét thường: chỉ có trị của chính nó
                int[] k = Nap_Kieu(e);
                for (int i = 0; i < 3; i++)
                {
                    bool theoTri = (con >> (i + 3) & 1) != 0;
                    if (lop0 && ((con >> i & 1) != 0 || theoTri && k[i] == 1)) co |= 1 << i;
                    if (theoTri && k[i] == 2) co |= 8 << i;
                }
            }
            return nho[khoi] = co;
        }

        /// Mọi đối tượng của khối về layer 0, mang sẵn trị của layer cũ. trong = khối con: nét ByLayer trên layer 0 thành ByBlock, còn bản chèn nó nhận trị của layer, vì sau khi về layer 0 bản chèn không còn layer để truyền.
        /// shortcut: khối con vừa có nét theo layer vừa có nét ByBlock mà bản chèn nó có trị riêng thì một trong hai loại nét lệch màu, báo ở lech; cần đúng thì phải nhân đôi khối con.
        static void Nap_VeLop0(Transaction tr, BlockTableRecord b, bool trong, Dictionary<ObjectId, int> co, ref int an, SortedSet<string> lech)
        {
            bool dong = b.IsDynamicBlock || b.IsAnonymous; // nét ẩn của block động là trạng thái khác: không được xoá
            foreach (ObjectId id in b.Cast<ObjectId>().ToList())
            {
                Entity e = tr.GetObject(id, OpenMode.ForWrite, false, true) as Entity;
                if (e == null) continue;
                LayerTableRecord l = (LayerTableRecord)tr.GetObject(e.LayerId, OpenMode.ForRead);
                BlockReference br = e as BlockReference;
                bool lop0 = e.LayerId == b.Database.LayerZero;
                int con = br == null ? 0 : co[br.BlockTableRecord], ngoai = lop0 ? (trong ? 2 : 1) : 0;
                if (!dong && !e.Visible) { e.Erase(); continue; }
                if (!lop0 && (l.IsFrozen || l.IsOff)) an++; // vẫn lấy: layer tắt là của cả bản vẽ lúc lưu (có bản vẽ đóng băng hết layer của block), ảnh block lúc chọn cũng hiện đủ
                int[] k = Nap_Kieu(e), cach = new int[3];
                for (int i = 0; i < 3; i++)
                {
                    cach[i] = k[i] == 1 ? ngoai : k[i] == 2 ? 2 : -1;
                    if ((con >> i & 1) == 0) continue;
                    if ((con >> (i + 3) & 1) == 0) cach[i] = ngoai;
                    else if (k[i] == 0 || k[i] == 2 && !lop0) { string t = ((BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead)).Name; lech.Add(t.Substring(t.LastIndexOf('$') + 1)); }
                }
                Nap_DatKieu(e, cach, l);
                if (br == null) continue;
                foreach (ObjectId x in br.AttributeCollection)
                {
                    AttributeReference a = (AttributeReference)tr.GetObject(x, OpenMode.ForWrite, false, true);
                    LayerTableRecord la = (LayerTableRecord)tr.GetObject(a.LayerId, OpenMode.ForRead);
                    bool a0 = a.LayerId == b.Database.LayerZero;
                    Nap_DatKieu(a, Nap_Kieu(a).Select(v => v == 1 ? (a0 ? 2 : 0) : v == 2 ? 2 : -1).ToArray(), la);
                }
            }
        }
    }
}
