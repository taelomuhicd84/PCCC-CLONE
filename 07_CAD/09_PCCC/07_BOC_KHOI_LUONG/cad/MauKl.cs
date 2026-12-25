// Block mẫu của bóc khối lượng: lấy block của người dùng thay mẫu, đổi tên, trả về mẫu, thay bản chèn đã có trên bản vẽ; lệnh PCCC_KL_BLOCK. C# 5.
// PCCC_Blocks.dwg (mẫu gốc, tên block = mã) không bao giờ bị ghi ở đây. Của người dùng: PCCC_CUA_TOI.dwg + BoDuLieu.BlockThay {mã: tên block}, cùng thư mục với mau_cua_toi.json.
// Cỡ: block của người dùng vẽ đơn vị nào cũng được, chèn ra to bằng block mẫu (cạnh lớn của khung nét đang thấy).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.KhoiLuong;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;
using Gdi = System.Drawing;

namespace TKPCCC
{
    public partial class Lenh
    {
        [CommandMethod("PCCC_KL_BLOCK")] public void LenhKlBlock() { Chay(KL_LenhBlock); }

        static string KL_FileCuaToi { get { return Path.Combine(Path.GetDirectoryName(KL_FileRieng), "PCCC_CUA_TOI.dwg"); } }

        // ---------- mã ⇒ block, dùng khi chèn ----------

        static readonly HashSet<string> klDaNhac = new HashSet<string>();
        static void KL_NhacMotLan(string s)
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            if (klDaNhac.Add(s) && doc != null) doc.Editor.WriteMessage("\n[TKPCCC] Chú ý: " + s);
        }

        /// Tên block để chèn mã này: block của người dùng thay mẫu, không có thì block mẫu (tên = mã).
        static string KL_TenKhoi(string ma)
        {
            string t;
            try { return KL_DuLieu().BlockThay.TryGetValue(ma, out t) ? t : ma; }
            catch (System.Exception ex) { KL_NhacMotLan("không đọc được bảng block mẫu của bạn, đang dùng block mẫu gốc: " + ex.Message); return ma; }
        }

        /// Định nghĩa block để chèn mã, tự nạp vào bản vẽ khi chưa có; tl = tỉ lệ nhân thêm cho to bằng block mẫu. Null = không có block nào. Gọi NGOÀI vòng duyệt ModelSpace.
        static ObjectId KL_Khoi(Database db, Transaction tr, string ma, out double tl)
        {
            tl = 1;
            string ten = KL_TenKhoi(ma);
            ObjectId mau = TT_HkNap(db, tr, FileThuVien, ma);
            if (ten == ma) return mau;
            ObjectId id = TT_HkNap(db, tr, KL_FileCuaToi, ten);
            if (id.IsNull) { KL_NhacMotLan("không thấy block \"" + ten + "\" thay cho " + ma + " trong " + KL_FileCuaToi + ", đang dùng block mẫu."); return mau; }
            BlockTableRecord b = (BlockTableRecord)tr.GetObject(id, OpenMode.ForRead);
            AttributeDefinition a = b.Cast<ObjectId>().Select(x => tr.GetObject(x, OpenMode.ForRead) as AttributeDefinition).FirstOrDefault(x => x != null && x.Tag.ToUpperInvariant() == TAG_MA);
            if (a == null) // thuộc tính ẩn giữ mã: đổi tên block trong bản vẽ thì bản chèn vẫn đếm được
            {
                b.UpgradeOpen();
                ThemAttDef(b, tr, DamBaoKieuChu(db, tr), TAG_MA, ma, b.Origin);
                if (b.IsDynamicBlock) b.UpdateAnonymousBlocks();
            }
            else if (a.TextString != ma) { a.UpgradeOpen(); a.TextString = ma; }
            double cMau = mau.IsNull ? 0 : KL_Co(tr, mau), c = KL_Co(tr, id);
            if (cMau > 0 && c > 0) tl = cMau / c;
            return id;
        }

        /// Cạnh lớn của khung nét đang thấy, đơn vị trong định nghĩa; block chỉ có chữ thì 0.
        static double KL_Co(Transaction tr, ObjectId btr)
        {
            double[] k = TT_HkKhung(tr, btr);
            return k == null ? 0 : Math.Max(k[2] - k[0], k[3] - k[1]);
        }

        /// Điểm chèn so với hình của block: 0 = ở giữa, 1 = lệch nhưng còn trong khung hình (vd thiết bị gắn tường), 2 = nằm ngoài hình.
        static int KL_GocLech(BlockTableRecord b, double[] k)
        {
            double co = Math.Max(k[2] - k[0], k[3] - k[1]), dx = Math.Abs((k[0] + k[2]) / 2 - b.Origin.X), dy = Math.Abs((k[1] + k[3]) / 2 - b.Origin.Y);
            return dx > (k[2] - k[0]) / 2 + co / 20 || dy > (k[3] - k[1]) / 2 + co / 20 ? 2 : Math.Max(dx, dy) > co / 4 ? 1 : 0;
        }

        static Point3d KL_Tam(double[] k) { return new Point3d((k[0] + k[2]) / 2, (k[1] + k[3]) / 2, 0); }

        // ---------- PCCC_CUA_TOI.dwg ----------

        const string KL_CON = "$con$", KL_GIUA = "_GIUA";

        /// Chép định nghĩa nguon của db vào thư viện tv dưới tên ten; giua = đặt điểm chèn về giữa hình. Block con đổi tên thành "<ten>$con$<tên con>":
        /// hai block cùng chứa block con trùng tên khác hình thì không đè nhau, trong thư viện lẫn trong bản vẽ nạp chúng.
        static void KL_ChepRieng(Database db, ObjectId nguon, string tenNguon, Database tv, string ten, bool giua)
        {
            using (Database tam = new Database(true, true))
            {
                using (ObjectIdCollection ids = new ObjectIdCollection(new ObjectId[] { nguon }))
                using (IdMapping bang = new IdMapping())
                    db.WblockCloneObjects(ids, tam.BlockTableId, bang, DuplicateRecordCloning.Replace, false);
                ObjectId goc;
                using (Transaction tr = tam.TransactionManager.StartTransaction())
                {
                    BlockTable bt = (BlockTable)tr.GetObject(tam.BlockTableId, OpenMode.ForRead);
                    goc = bt[tenNguon];
                    foreach (ObjectId id in bt.Cast<ObjectId>().ToList())
                    {
                        BlockTableRecord b = (BlockTableRecord)tr.GetObject(id, OpenMode.ForRead);
                        if (id == goc || b.IsLayout || b.Name.StartsWith("*", StringComparison.Ordinal) || b.IsFromExternalReference || b.IsFromOverlayReference || b.IsDependent) continue;
                        b.UpgradeOpen(); b.Name = ten + KL_CON + b.Name;
                    }
                    BlockTableRecord g = (BlockTableRecord)tr.GetObject(goc, OpenMode.ForWrite);
                    if (g.Name != ten) g.Name = ten;
                    if (giua) { g.Origin = KL_Tam(TT_HkKhung(tr, goc)); if (g.IsDynamicBlock) g.UpdateAnonymousBlocks(); }
                    tr.Commit();
                }
                using (ObjectIdCollection ids = new ObjectIdCollection(new ObjectId[] { goc }))
                using (IdMapping bang = new IdMapping())
                    tam.WblockCloneObjects(ids, tv.BlockTableId, bang, DuplicateRecordCloning.Replace, false);
            }
        }

        /// Đổi tên block cùng các block con riêng của nó (KL_ChepRieng đặt tên).
        static void KL_DoiTenKhoi(Database db, Transaction tr, string cu, string ten)
        {
            foreach (ObjectId id in ((BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead)).Cast<ObjectId>().ToList())
            {
                BlockTableRecord b = (BlockTableRecord)tr.GetObject(id, OpenMode.ForRead);
                if (!b.Name.Equals(cu, StringComparison.OrdinalIgnoreCase) && !b.Name.StartsWith(cu + KL_CON, StringComparison.OrdinalIgnoreCase)) continue;
                b.UpgradeOpen(); b.Name = ten + b.Name.Substring(cu.Length);
            }
        }

        /// Mở thư viện của người dùng (chưa có thì tạo), làm việc; luu thì ghi ra file tạm rồi mới thế chỗ: hỏng giữa chừng thì file cũ còn nguyên.
        static void KL_CuaToi(bool luu, Action<Database, Transaction> viec)
        {
            string f = KL_FileCuaToi, tam = Path.ChangeExtension(f, ".tam.dwg");
            bool co = File.Exists(f);
            if (!co && !luu) return;
            if (luu) Directory.CreateDirectory(Path.GetDirectoryName(f));
            if (co && luu)
                try { using (new FileStream(f, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { } }
                catch (IOException) { throw new System.Exception("file " + f + " đang mở ở nơi khác: đóng lại rồi làm lại"); }
            using (Database tv = new Database(!co, true))
            {
                if (co) { tv.ReadDwgFile(f, FileOpenMode.OpenForReadAndAllShare, true, ""); tv.CloseInput(true); }
                else tv.Insunits = UnitsValue.Millimeters;
                Database dangLam = HostApplicationServices.WorkingDatabase;
                HostApplicationServices.WorkingDatabase = tv; // đối tượng mới lấy mặc định từ WorkingDatabase, không đổi thì eWrongDatabase
                try { using (Transaction tr = tv.TransactionManager.StartTransaction()) { viec(tv, tr); tr.Commit(); } }
                finally { HostApplicationServices.WorkingDatabase = dangLam; }
                if (!luu) return;
                tv.SaveAs(tam, DwgVersion.Current);
            }
            if (co) File.Replace(tam, f, null); else File.Move(tam, f);
        }

        /// Dữ liệu để sửa: file riêng đang hỏng thì dừng trước khi đổi bất cứ gì.
        static BoDuLieu KL_DuLieuGhi()
        {
            BoDuLieu d = KL_DuLieu();
            if (d.LoiRieng != "") throw new System.Exception(d.LoiRieng);
            return d;
        }

        /// Việc của cửa sổ và lệnh: khoá bản vẽ, một bước Undo, in câu báo; trả "" hoặc câu lỗi (khi đó bản vẽ không đổi).
        static string KL_Lam(Func<Document, Transaction, string> viec)
        {
            try
            {
                Document doc = AcApp.DocumentManager.MdiActiveDocument;
                if (doc == null) return "Chưa mở bản vẽ nào.";
                using (doc.LockDocument())
                using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
                {
                    string bao = viec(doc, tr);
                    tr.Commit();
                    doc.Editor.WriteMessage("\n[TKPCCC] " + bao);
                }
                return "";
            }
            catch (System.Exception ex) { klDl = null; return ex.Message; } // bảng gán có thể đã sửa dở trong bộ nhớ: đọc lại file
        }

        static VatTu KL_MaBlock(string ma)
        {
            VatTu v = TimMa(DocDanhMuc(), ma);
            if (v == null || v.loai != "block") throw new System.Exception("không có mã thiết bị " + ma);
            return v;
        }

        /// Tên này có làm tên block thay cho ma được không; không được thì ném câu lỗi.
        static void KL_KiemTenBlock(BoDuLieu d, string ten, string ma)
        {
            try { SymbolUtilityServices.ValidateSymbolName(ten, false); }
            catch (System.Exception) { throw new System.Exception("tên block \"" + ten + "\" không hợp lệ (trống hoặc có ký tự < > / \\ \" : ; ? * | , = `)"); }
            if (TimMa(DocDanhMuc(), ten) != null) throw new System.Exception("tên \"" + ten + "\" trùng mã của block mẫu: đặt tên khác" + (ten.Equals(ma, StringComparison.OrdinalIgnoreCase) ? " hoặc bấm Trả về mẫu" : ""));
            if (Array.Exists(TT_HK_VAI_TRO, t => t.Equals(ten, StringComparison.OrdinalIgnoreCase)) || ten.StartsWith(TKPCCC.TinhToan.KyHieuSd.TIEN_TO_BLOCK, StringComparison.OrdinalIgnoreCase))
                throw new System.Exception("block \"" + ten + "\" là block riêng của phần ống gió, sơ đồ: không dùng tên đó được");
            string khac = d.BlockThay.Where(p => !p.Key.Equals(ma, StringComparison.OrdinalIgnoreCase) && p.Value.Equals(ten, StringComparison.OrdinalIgnoreCase)).Select(p => p.Key).FirstOrDefault();
            if (khac != null) throw new System.Exception("block \"" + ten + "\" đang thay cho " + khac + ": mỗi block chỉ thay cho một mã");
        }

        /// Block tên cũ không còn là mẫu: gán riêng vào mã ("tên|" = mọi trạng thái) để bản vẽ cũ vẫn đếm. Trạng thái đã gán mã khác thì giữ.
        static void KL_NhoTenCu(BoDuLieu d, string ten, string ma) { if (!d.GanBlock.ContainsKey(ten + "|")) d.GanBlock[ten + "|"] = ma; }

        // ---------- thay, đổi tên, trả về ----------

        /// Định nghĩa của bản chèn người dùng chọn làm mẫu và khung hình của nó; không dùng được thì ném câu lỗi.
        static BlockTableRecord KL_KhoiChon(Transaction tr, ObjectId br, out double[] k)
        {
            BlockReference r = tr.GetObject(br, OpenMode.ForRead) as BlockReference;
            if (r == null || r is Table) throw new System.Exception("đối tượng vừa chọn không phải block");
            ObjectId nguon = r.IsDynamicBlock ? r.DynamicBlockTableRecord : r.BlockTableRecord;
            BlockTableRecord b = (BlockTableRecord)tr.GetObject(nguon, OpenMode.ForRead);
            if (b.IsFromExternalReference || b.IsFromOverlayReference || b.IsDependent || b.IsLayout || b.Name.StartsWith("*", StringComparison.Ordinal)) throw new System.Exception("block này là Xref hoặc block không tên, không dùng được");
            k = TT_HkKhung(tr, nguon);
            if (k == null) throw new System.Exception("block \"" + b.Name + "\" không có nét nào");
            return b;
        }

        /// Lấy block br trên bản vẽ làm block mẫu của mã: giữ tên, giữ block động, chép vào PCCC_CUA_TOI.dwg. Trả câu báo, lỗi thì ném. Bản chèn cũ đổi hình bằng KL_ThayBanVe.
        /// giua: bản chép có điểm chèn ở giữa hình và mang tên riêng "<tên>_GIUA", vì block gốc cùng tên trên bản vẽ giữ nguyên điểm chèn cũ.
        static string KL_ThayBlock(Database db, Transaction tr, ObjectId br, string ma, bool giua)
        {
            ma = KL_MaBlock(ma).ma;
            BoDuLieu d = KL_DuLieuGhi(); double[] k;
            BlockTableRecord b = KL_KhoiChon(tr, br, out k);
            BlockReference r = (BlockReference)tr.GetObject(br, OpenMode.ForRead);
            string goc = b.Name, ten = goc, cu, bao = "";
            KL_KiemTenBlock(d, ten, ma);
            if (giua) bao = " Điểm chèn của bản chép đã đặt về giữa hình; block gốc trên bản vẽ giữ nguyên.";
            else if (KL_GocLech(b, k) > 0) bao = " Điểm chèn của block lệch khỏi tâm hình: ký hiệu sẽ nằm lệch điểm đặt. Muốn đặt về giữa thì lấy lại block và trả lời Co.";

            KL_CuaToi(true, delegate(Database tv, Transaction tt)
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead), bs = (BlockTable)tt.GetObject(tv.BlockTableId, OpenMode.ForRead);
                if (giua) for (int i = 1; i == 1 || bt.Has(ten) || bs.Has(ten); i++) ten = goc + KL_GIUA + (i == 1 ? "" : i.ToString()); // lấy lại lần nữa thì tên mới, bản vẽ đang có bản cũ
                KL_ChepRieng(db, b.ObjectId, goc, tv, ten, giua);
            });
            if (d.BlockThay.TryGetValue(ma, out cu) && !cu.Equals(ten, StringComparison.OrdinalIgnoreCase)) KL_NhoTenCu(d, cu, ma);
            // Trạng thái vừa chọn (và gán chung mọi trạng thái) từng thuộc mã khác: lựa chọn mới thắng.
            string khoa = goc + "|" + (ChungLoai(r) ?? "");
            foreach (string x in d.GanBlock.Where(p => p.Value != ma && (p.Key.Equals(khoa, StringComparison.OrdinalIgnoreCase) || p.Key.Equals(goc + "|", StringComparison.OrdinalIgnoreCase) || p.Key.StartsWith(khoa + "|", StringComparison.OrdinalIgnoreCase))).Select(p => p.Key).ToList())
            {
                bao += " Bỏ gán cũ \"" + x + "\" = " + d.GanBlock[x] + ".";
                d.GanBlock.Remove(x);
            }
            if (giua) KL_NhoTenCu(d, goc, ma); // block gốc trên bản vẽ vẫn đếm là mã này
            d.BlockThay[ma] = ten;
            d.LuuRieng();
            return "Đã lấy block \"" + ten + "\" thay mẫu " + ma + "." + bao;
        }

        /// Đổi tên block mẫu của mã: trong PCCC_CUA_TOI.dwg, trong bản vẽ đang mở và trong bảng; tên cũ vẫn được đếm. Mã đang dùng mẫu gốc thì chép mẫu sang file riêng với tên mới.
        public static string KL_DoiTenBlock(string ma, string ten)
        {
            return KL_Lam(delegate(Document doc, Transaction tr)
            {
                ma = KL_MaBlock(ma).ma; ten = (ten ?? "").Trim();
                BoDuLieu d = KL_DuLieuGhi();
                KL_KiemTenBlock(d, ten, ma);
                string cu; bool mau = !d.BlockThay.TryGetValue(ma, out cu);
                if (mau) cu = ma;
                if (cu == ten) return "Block mẫu " + ma + " đã tên \"" + ten + "\".";
                bool cungTen = cu.Equals(ten, StringComparison.OrdinalIgnoreCase); // chỉ đổi chữ hoa, thường

                BlockTable bt = (BlockTable)tr.GetObject(doc.Database.BlockTableId, OpenMode.ForRead);
                if (bt.Has(cu))
                {
                    if (bt.Has(ten) && bt[ten] != bt[cu]) throw new System.Exception("bản vẽ đã có block \"" + ten + "\" khác: chọn tên khác, hoặc lấy block đó thay mẫu");
                    KL_DoiTenKhoi(doc.Database, tr, cu, ten);
                }
                KL_CuaToi(true, delegate(Database tv, Transaction tt)
                {
                    BlockTable bs = (BlockTable)tt.GetObject(tv.BlockTableId, OpenMode.ForRead);
                    ObjectId id = mau ? TT_HkNap(tv, tt, FileThuVien, ma) : bs.Has(cu) ? bs[cu] : ObjectId.Null;
                    if (id.IsNull) throw new System.Exception("không thấy block \"" + cu + "\" trong " + (mau ? FileThuVien : KL_FileCuaToi));
                    if (bs.Has(ten) && bs[ten] != id) // block bỏ không dùng nữa còn nằm trong file: nhường tên
                        KL_DoiTenKhoi(tv, tt, ten, ten + "_cu_" + DateTime.Now.ToString("yyyyMMddHHmmss"));
                    KL_DoiTenKhoi(tv, tt, cu, ten);
                });
                if (!cungTen)
                {
                    foreach (string x in d.GanBlock.Keys.Where(x => x.StartsWith(ten + "|", StringComparison.OrdinalIgnoreCase)).ToList()) d.GanBlock.Remove(x);
                    foreach (string x in d.GanBlock.Keys.Where(x => x.StartsWith(cu + "|", StringComparison.OrdinalIgnoreCase)).ToList()) d.GanBlock[ten + x.Substring(cu.Length)] = d.GanBlock[x]; // trạng thái gán mã khác đi theo tên mới
                    if (!mau) KL_NhoTenCu(d, cu, ma);
                }
                d.BlockThay[ma] = ten;
                d.LuuRieng();
                return "Đã đổi tên block mẫu " + ma + ": \"" + cu + "\" thành \"" + ten + "\".";
            });
        }

        /// Bỏ block của người dùng, mã dùng lại mẫu gốc. Block đã chèn giữ nguyên hình và vẫn được đếm; muốn đổi hình thì KL_ThayBanVe.
        public static string KL_TraMau(string ma)
        {
            return KL_Lam(delegate(Document doc, Transaction tr)
            {
                ma = KL_MaBlock(ma).ma;
                BoDuLieu d = KL_DuLieuGhi(); string cu;
                if (!d.BlockThay.TryGetValue(ma, out cu)) return ma + " đang dùng block mẫu.";
                KL_NhoTenCu(d, cu, ma);
                d.BlockThay.Remove(ma);
                d.LuuRieng();
                return "Mã " + ma + " dùng lại block mẫu; \"" + cu + "\" đã vẽ trên bản vẽ vẫn được đếm là " + ma + ".";
            });
        }

        /// Đổi mọi bản chèn của mã (kể cả nằm trong block khác) sang block mẫu đang dùng: giữ điểm chèn, góc, lật, layer, thuộc tính; cỡ bằng cỡ đang thấy.
        /// Block cũ hoặc mới có điểm chèn nằm ngoài hình thì giữ chỗ của HÌNH thay cho điểm chèn: ký hiệu không nhảy đi chỗ khác.
        public static string KL_ThayBanVe(string ma)
        {
            return KL_Lam(delegate(Document doc, Transaction tr)
            {
                Database db = doc.Database; double tl;
                VatTu v = KL_MaBlock(ma); ma = v.ma;
                ObjectId moi = KL_Khoi(db, tr, ma, out tl);
                if (moi.IsNull) throw new System.Exception("không có block mẫu cho " + ma + ": chạy PCCC_LIB");
                BlockTableRecord bMoi = (BlockTableRecord)tr.GetObject(moi, OpenMode.ForRead);
                double cMoi = KL_Co(tr, moi);
                double[] kMoi = TT_HkKhung(tr, moi); bool lechMoi = kMoi != null && KL_GocLech(bMoi, kMoi) == 2;
                BoiCanh bc = new BoiCanh { Tr = tr, Dm = DocDanhMuc(), Alias = DocAlias(), Khu = new List<Khu>(), HeSo = HeSoMet(db), Kq = new KetQua() };
                List<ObjectId> doi = new List<ObjectId>(); int boQua = 0;
                foreach (ObjectId bid in (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead))
                {
                    BlockTableRecord b = (BlockTableRecord)tr.GetObject(bid, OpenMode.ForRead);
                    if (b.IsFromExternalReference || b.IsFromOverlayReference || b.IsDependent || !b.IsLayout && b.Name.StartsWith("*", StringComparison.Ordinal)) continue;
                    List<ObjectId> co = new List<ObjectId>();
                    foreach (ObjectId id in b)
                    {
                        BlockReference r = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                        if (r == null || r is Table || (r.IsDynamicBlock ? r.DynamicBlockTableRecord : r.BlockTableRecord) == moi) continue;
                        if (((BlockTableRecord)tr.GetObject(r.BlockTableRecord, OpenMode.ForRead)).IsFromExternalReference || MaThietBi(r, bc) != ma) continue;
                        co.Add(id);
                    }
                    if (co.Count > 0 && (bid == moi || TT_ChuaKhoi(tr, bMoi, bid))) boQua += co.Count; // block thay chứa chính bản chèn này: đổi thì block tự chứa nó
                    else doi.AddRange(co);
                }
                foreach (ObjectId id in doi)
                {
                    BlockReference r = (BlockReference)tr.GetObject(id, OpenMode.ForWrite, false, true); // mở được cả trên layer khoá
                    Scale3d s = r.ScaleFactors; double f = Math.Abs(s.X);
                    double[] k = TT_HkKhung(tr, r.BlockTableRecord);
                    if (k != null && cMoi > 0) f = Math.Max((k[2] - k[0]) * Math.Abs(s.X), (k[3] - k[1]) * Math.Abs(s.Y)) / cMoi;
                    bool theoHinh = k != null && kMoi != null && (lechMoi || KL_GocLech((BlockTableRecord)tr.GetObject(r.BlockTableRecord, OpenMode.ForRead), k) == 2);
                    Point3d tam = theoHinh ? KL_Tam(k).TransformBy(r.BlockTransform) : Point3d.Origin;
                    if (r.IsDynamicBlock) r.ConvertToStaticBlock();
                    r.BlockTableRecord = moi;
                    r.ScaleFactors = new Scale3d(s.X < 0 ? -f : f, s.Y < 0 ? -f : f, f);
                    if (theoHinh) r.Position += tam - KL_Tam(kMoi).TransformBy(r.BlockTransform);
                    KL_ThuocTinh(tr, r, bMoi, ma);
                }
                if (doi.Count == 0 && boQua == 0) return "Không có bản chèn nào của " + ma + " phải đổi.";
                return "PCCC_KL_BLOCK n=" + doi.Count + " " + ma + " -> \"" + bMoi.Name + "\"" + (boQua > 0 ? ", bỏ qua " + boQua + " cái nằm trong chính block đó" : "");
            });
        }

        /// Thuộc tính của bản chèn theo định nghĩa mới: cùng tag thì về đúng chỗ, giữ chữ; thiếu thì thêm; tag cũ không có trong block mới vẫn giữ (có thể là số hiệu người dùng gõ).
        static void KL_ThuocTinh(Transaction tr, BlockReference r, BlockTableRecord b, string ma)
        {
            Dictionary<string, AttributeReference> co = new Dictionary<string, AttributeReference>(StringComparer.OrdinalIgnoreCase);
            foreach (ObjectId id in r.AttributeCollection) { AttributeReference a = (AttributeReference)tr.GetObject(id, OpenMode.ForWrite, false, true); co[a.Tag] = a; }
            foreach (ObjectId id in b)
            {
                AttributeDefinition ad = tr.GetObject(id, OpenMode.ForRead) as AttributeDefinition;
                if (ad == null || ad.Constant) continue;
                AttributeReference a; bool them = !co.TryGetValue(ad.Tag, out a);
                if (them) a = new AttributeReference();
                string chu = them ? null : a.TextString;
                a.SetAttributeFromBlock(ad, r.BlockTransform);
                if (chu != null) a.TextString = chu;
                if (ad.Tag.ToUpperInvariant() == TAG_MA) a.TextString = ma;
                if (them) { r.AttributeCollection.AppendAttribute(a); tr.AddNewlyCreatedDBObject(a, true); }
            }
        }

        // ---------- cho cửa sổ ----------

        /// Bảng block mẫu: {mã, tên, hệ, tên block đang dùng, "mau" | "cua_toi", file ảnh}.
        public static List<string[]> KL_DsMauBlock()
        {
            Dictionary<string, string> he, thay = KL_DuLieu().BlockThay; string anh;
            List<VatTu> ds = DanhMucBlock(out he, out anh);
            Func<string, string> f = m => Path.Combine(anh, "cua_toi_" + m + (NenSang ? "_sang.png" : ".png"));
            DateTime luc = File.GetLastWriteTimeUtc(KL_FileCuaToi);
            List<VatTu> ve = ds.Where(v => thay.ContainsKey(v.ma) && File.GetLastWriteTimeUtc(f(v.ma)) < luc).ToList();
            if (ve.Count > 0)
            {
                Dictionary<string, Gdi.Color> lop = MauLopBanVe();
                KL_CuaToi(false, delegate(Database tv, Transaction tt)
                {
                    BlockTable bt = (BlockTable)tt.GetObject(tv.BlockTableId, OpenMode.ForRead);
                    foreach (VatTu v in ve.Where(x => bt.Has(thay[x.ma])))
                        VeAnhBlock(tt, (BlockTableRecord)tt.GetObject(bt[thay[v.ma]], OpenMode.ForRead), f(v.ma), MauChen(v.he ?? "", lop), lop);
                });
            }
            return ds.Select(v => thay.ContainsKey(v.ma) ? new[] { v.ma, v.ten, v.he, thay[v.ma], "cua_toi", f(v.ma) } : new[] { v.ma, v.ten, v.he, v.ma, "mau", Path.Combine(anh, v.ma + ".png") }).ToList();
        }

        // ---------- lệnh PCCC_KL_BLOCK ----------

        static string KL_HoiTuKhoa(Editor ed, string cau, params string[] tu)
        {
            PromptKeywordOptions o = new PromptKeywordOptions("\n" + cau);
            foreach (string t in tu) o.Keywords.Add(t);
            o.Keywords.Default = tu[0];
            o.AllowNone = true;
            PromptResult r = ed.GetKeywords(o);
            return r.Status == PromptStatus.OK ? r.StringResult : null;
        }

        /// Chọn đối tượng; null = thôi.
        static ObjectId[] KL_Chon(Editor ed, string cau, string loai)
        {
            PromptSelectionOptions o = new PromptSelectionOptions();
            o.MessageForAdding = "\n" + cau + ": ";
            PromptSelectionResult r = ed.GetSelection(o, new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, loai) }));
            return r.Status == PromptStatus.OK ? r.Value.GetObjectIds() : null;
        }

        static void KL_Nem(string loi) { if (loi != "") throw new System.Exception(loi); }

        /// Phiên bóc của bản vẽ, chưa bóc lần nào thì bóc.
        static PhienKl KL_PhienCo()
        {
            PhienKl p = KL_Phien();
            if (p == null || p.Lop.Count + p.Block.Count == 0) { KL_Nem(KL_BocLai()); p = KL_Phien(); }
            return p;
        }

        static void KL_LenhBlock()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            string viec = KL_HoiTuKhoa(ed, "Block mẫu", "Gan", "Nhanhet", "Thay", "Doiten", "Trave", "Thaybanve");
            if (viec == null) return;
            if (viec == "Nhanhet")
            {
                int n = 0;
                foreach (BlockLa b in KL_PhienCo().Block.Where(x => !x.DaGan && x.GoiY.Chac >= GoiY.NGUONG && KL_DuLieu().Tim(x.GoiY.Ma) != null).ToList()) { KL_Nem(KL_GanBlock(b, b.GoiY.Ma)); n++; }
                ed.WriteMessage("\n[TKPCCC] PCCC_KL_BLOCK nhan=" + n);
                return;
            }
            FileDanhMuc dm = DocDanhMuc();
            if (viec == "Gan") { KL_GanChon(doc, dm); return; }
            VatTu v = HoiMa(ed, dm, "block", "Mã thiết bị"); // hỏi mã trước: cửa sổ gửi sẵn "PCCC_KL_BLOCK Thay <mã>"
            if (v == null) return;
            if (viec == "Thay")
            {
                ObjectId[] chon = KL_Chon(ed, "Chọn MỘT block của bạn để thay mẫu " + v.ma, "INSERT");
                if (chon == null) return;
                if (chon.Length != 1) throw new System.Exception("chọn đúng một block (đang chọn " + chon.Length + ")");
                int lech;
                using (Transaction tr = doc.Database.TransactionManager.StartTransaction()) { double[] k; BlockTableRecord b = KL_KhoiChon(tr, chon[0], out k); lech = KL_GocLech(b, k); tr.Commit(); }
                string giua = "Khong";
                if (lech > 0) giua = KL_HoiTuKhoa(ed, "Điểm chèn của block nằm " + (lech == 2 ? "ngoài hình" : "lệch khỏi giữa hình") + ". Đặt gốc về giữa hình", lech == 2 ? new[] { "Co", "Khong" } : new[] { "Khong", "Co" });
                if (giua == null) return;
                KL_Nem(KL_Lam((dc, tr) => KL_ThayBlock(dc.Database, tr, chon[0], v.ma, giua == "Co")));
            }
            else if (viec == "Trave") KL_Nem(KL_TraMau(v.ma));
            else if (viec == "Thaybanve") KL_Nem(KL_ThayBanVe(v.ma));
            else
            {
                string ten = HoiChu(ed, "Tên block mới cho " + v.ma + " (đang là \"" + KL_TenKhoi(v.ma) + "\")", true);
                if (!string.IsNullOrEmpty(ten)) KL_Nem(KL_DoiTenBlock(v.ma, ten));
            }
        }

        static void KL_GanChon(Document doc, FileDanhMuc dm)
        {
            ObjectId[] chon = KL_Chon(doc.Editor, "Chọn các block cần gán mã", "INSERT");
            if (chon == null) return;
            Dictionary<string, BlockLa> ds = new Dictionary<string, BlockLa>(StringComparer.OrdinalIgnoreCase);
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in chon)
                {
                    BlockReference r = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                    if (r == null || r is Table) continue;
                    BlockLa b = new BlockLa { Ten = TenBlock(r, tr), TrangThai = ChungLoai(r) ?? "" };
                    if (!ds.ContainsKey(b.Khoa)) ds[b.Khoa] = b;
                    ds[b.Khoa].So++;
                }
                tr.Commit();
            }
            foreach (BlockLa b in ds.Values)
            {
                VatTu v = HoiMa(doc.Editor, dm, "block", "Mã thiết bị cho block \"" + b.Ten + (b.TrangThai != "" ? "\" trạng thái \"" + b.TrangThai : "") + "\"");
                if (v == null) continue;
                KL_Nem(KL_GanBlock(b, v.ma));
                doc.Editor.WriteMessage("\n[TKPCCC] PCCC_KL_BLOCK gan \"" + b.Khoa + "\" = " + v.ma);
            }
        }
    }
}
