// Gán mã block, bóc khối lượng, bảng thống kê (PCCC_GAN, PCCC_BOC, PCCC_BANG). Tách từ Lenh.cs (26/11/2026: mỗi thư mục số của 07_CAD là một hạng mục tính năng, xem 07_CAD/README.md).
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
using TKPCCC.KhoiLuong;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application; // Core: chạy được cả trong accoreconsole (không giao diện)

namespace TKPCCC
{
    public partial class Lenh
    {
        const int SAU_TOI_DA = 4; // độ sâu block lồng được quét
        const string KHU_NGOAI = "Ngoài khu vực";

        // ----- Gán tên block có sẵn (bản vẽ không vẽ bằng plugin) -> MA_VT, lưu block_alias.json cạnh DLL -----

        static string FileAlias { get { return Path.Combine(ThuMucBlockPccc, "block_alias.json"); } }

        static Dictionary<string, string> DocAlias()
        {
            Dictionary<string, string> a = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (!File.Exists(FileAlias)) return a;
            foreach (KeyValuePair<string, string> p in new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(File.ReadAllText(FileAlias, Encoding.UTF8)))
                a[p.Key] = p.Value;
            return a;
        }

        static string TenBlock(BlockReference br, Transaction tr)
        {
            ObjectId bid = br.IsDynamicBlock ? br.DynamicBlockTableRecord : br.BlockTableRecord;
            return ((BlockTableRecord)tr.GetObject(bid, OpenMode.ForRead)).Name;
        }

        /// Chủng loại của block động = trạng thái Visibility hiện tại (BÌNH CHỮA CHÁY: "BỘT ABC 8KG", ĐÈN EXIT: "2 HƯỚNG"); không có Visibility
        /// thì tham số chữ có danh sách giá trị (Lookup). Độ dài, góc, lật, toạ độ không làm chủng loại. null = block thường hoặc không có tham số đó.
        static string ChungLoai(BlockReference br)
        {
            if (!br.IsDynamicBlock) return null;
            string kq = null;
            using (DynamicBlockReferencePropertyCollection ds = br.DynamicBlockReferencePropertyCollection) foreach (DynamicBlockReferenceProperty p in ds)
            {
                string v = p.Value as string;
                if (string.IsNullOrWhiteSpace(v) || p.GetAllowedValues().Length == 0) continue;
                // .NET không có cờ "đây là Visibility": nhận theo tên mặc định Visibility, Visibility1... (tên đổi tay thì rơi vào nhánh Lookup, vẫn ra chủng loại)
                if (p.PropertyName.StartsWith("Visibility", StringComparison.OrdinalIgnoreCase)) return v.Trim();
                if (kq == null) kq = v.Trim();
            }
            return kq;
        }

        static void GanBlock()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            FileDanhMuc dm = DocDanhMuc();
            Dictionary<string, string> alias = DocAlias();
            while (true)
            {
                PromptEntityOptions o = new PromptEntityOptions("\nChọn block thiết bị có sẵn <Enter = xong>: ");
                o.SetRejectMessage("\nPhải chọn block.");
                o.AddAllowedClass(typeof(BlockReference), false);
                o.AllowNone = true;
                PromptEntityResult r = ed.GetEntity(o);
                if (r.Status != PromptStatus.OK) break;
                string ten, loai = null;
                using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
                {
                    DBObject o2 = tr.GetObject(r.ObjectId, OpenMode.ForRead);
                    ten = o2 is Table ? null : TenBlock((BlockReference)o2, tr);
                    if (ten != null) loai = ChungLoai((BlockReference)o2);
                    tr.Commit();
                }
                if (ten == null) { ed.WriteMessage("\nĐó là bảng, không phải block thiết bị."); continue; }
                // Block động nhiều trạng thái (bình 4 kg / 8 kg...): gán riêng trạng thái đang chọn thì khoá "tên|trạng thái" (MaThietBi xét trước khoá tên).
                if (loai != null)
                {
                    PromptKeywordOptions ko = new PromptKeywordOptions("\nBlock động đang ở trạng thái \"" + loai + "\". Gán mã Rieng trạng thái này hay Chung mọi trạng thái?");
                    ko.Keywords.Add("Rieng"); ko.Keywords.Add("Chung");
                    ko.Keywords.Default = "Rieng";
                    ko.AllowNone = true;
                    PromptResult kr = ed.GetKeywords(ko);
                    if (kr.Status == PromptStatus.Cancel) continue;
                    if (kr.StringResult == "Chung") loai = null;
                }
                string khoa = loai == null ? ten : ten + "|" + loai, cu;
                if (alias.TryGetValue(khoa, out cu)) ed.WriteMessage("\nBlock \"" + khoa + "\" đang gán " + cu + ".");
                VatTu v = HoiMa(ed, dm, "block", "Mã vật tư cho block \"" + khoa + "\"");
                if (v == null) continue;
                alias[khoa] = v.ma;
                File.WriteAllText(FileAlias, new JavaScriptSerializer().Serialize(alias), Encoding.UTF8);
                ed.WriteMessage("\nĐã gán \"" + khoa + "\" = " + v.ma + " (" + v.ten + "). Lưu ở " + FileAlias);
                string che = KL_GanLenhGan(ten, loai, v.ma); // gán ở cửa sổ khối lượng thắng mọi thứ khác: không cập nhật thì lệnh này không có tác dụng
                if (che != "") ed.WriteMessage("\n[TKPCCC] " + che);
            }
        }

        // ----- Khu vực (tầng) -----

        class Khu
        {
            public string Ten, Handle = "";
            public List<Point2d> Dinh; // polyline kín
            public Point2d Tam;         // hoặc hình tròn
            public double R;

            public bool Chua(Point3d p)
            {
                if (Dinh == null) return Tam.GetDistanceTo(new Point2d(p.X, p.Y)) <= R;
                bool trong = false; // ray casting; shortcut: bỏ qua cung (bulge) của polyline
                for (int i = 0, j = Dinh.Count - 1; i < Dinh.Count; j = i++)
                {
                    Point2d a = Dinh[i], b = Dinh[j];
                    if ((a.Y > p.Y) != (b.Y > p.Y) && p.X < (b.X - a.X) * (p.Y - a.Y) / (b.Y - a.Y) + a.X) trong = !trong;
                }
                return trong;
            }
        }

        /// Chọn đường bao kín quanh từng tầng/khu; tên = chữ cao nhất nằm trong đường bao.
        static List<Khu> ChonKhu(Editor ed, Database db)
        {
            PromptSelectionOptions o = new PromptSelectionOptions();
            o.MessageForAdding = "\nChọn các đường bao kín (polyline/circle) quanh từng tầng/khu vực: ";
            SelectionFilter f = new SelectionFilter(new TypedValue[] {
                new TypedValue((int)DxfCode.Operator, "<OR"),
                new TypedValue((int)DxfCode.Start, "LWPOLYLINE"), new TypedValue((int)DxfCode.Start, "CIRCLE"),
                new TypedValue((int)DxfCode.Operator, "OR>") });
            PromptSelectionResult r = ed.GetSelection(o, f);
            List<Khu> ds = new List<Khu>();
            if (r.Status != PromptStatus.OK) return ds;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in r.Value.GetObjectIds())
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead);
                    Polyline pl = e as Polyline;
                    Circle c = e as Circle;
                    if (e.Layer.Equals(LAYER_SOAT, StringComparison.OrdinalIgnoreCase) || e.Layer.Equals(LAYER_VUNG_BO, StringComparison.OrdinalIgnoreCase)) continue; // vòng dấu soát, ranh phòng bỏ không phải đường bao khu
                    Khu k = new Khu { Handle = e.Handle.ToString() };
                    if (pl != null)
                    {
                        if (pl.NumberOfVertices < 3) continue;
                        if (!pl.Closed && pl.GetPoint2dAt(0).GetDistanceTo(pl.GetPoint2dAt(pl.NumberOfVertices - 1)) > 1e-6) continue;
                        k.Dinh = new List<Point2d>();
                        for (int i = 0; i < pl.NumberOfVertices; i++) k.Dinh.Add(pl.GetPoint2dAt(i));
                    }
                    else { k.Tam = new Point2d(c.Center.X, c.Center.Y); k.R = c.Radius; }
                    ds.Add(k);
                }
                // Đặt tên theo chữ cao nhất bên trong.
                double[] cao = new double[ds.Count];
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead))
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    string chu = null; double h = 0; Point3d p = Point3d.Origin;
                    DBText t = e as DBText; MText m = e as MText;
                    if (t != null) { chu = t.TextString; h = t.Height; p = t.Position; }
                    else if (m != null) { chu = m.Text; h = m.TextHeight; p = m.Location; }
                    if (string.IsNullOrWhiteSpace(chu) || e.Layer.Equals(LAYER_SOAT, StringComparison.OrdinalIgnoreCase) || e.Layer.Equals(LAYER_VUNG_BO, StringComparison.OrdinalIgnoreCase)) continue;
                    for (int i = 0; i < ds.Count; i++)
                        if (h > cao[i] && ds[i].Chua(p)) { cao[i] = h; ds[i].Ten = chu.Trim(); }
                }
                tr.Commit();
            }
            if (r.Value.Count > ds.Count) ed.WriteMessage("\nBỏ " + (r.Value.Count - ds.Count) + " polyline không kín.");
            for (int i = 0; i < ds.Count; i++) if (ds[i].Ten == null) ds[i].Ten = "Khu " + (i + 1);
            // Trùng tên thì thêm số thứ tự để không gộp nhầm.
            HashSet<string> da = new HashSet<string>();
            foreach (Khu k in ds) { string t = k.Ten; int n = 2; while (!da.Add(k.Ten)) k.Ten = t + " (" + n++ + ")"; }
            return ds;
        }

        // ----- Quét -----

        class KetQua
        {
            public Dictionary<string, double> Tong = new Dictionary<string, double>();
            public Dictionary<string, Dictionary<string, double>> TheoKhu = new Dictionary<string, Dictionary<string, double>>();
            public List<string> TenKhu = new List<string>();
            public HashSet<string> ViTri = new HashSet<string>();
            public int Trung, NgoaiDanhMuc, QuaSau;
            public HashSet<string> ChuThich = new HashSet<string>(); // mã chú thích (mũi tên, trục ống đứng) có mặt: chỉ cho bảng ký hiệu
            public int KhongDem; // block người dùng đặt "Không đếm" ở cửa sổ khối lượng
            public int BoHinh; // vòng tròn, spline, mũi chỉ, nét kín trong block trên layer đã gán mã: không phải tuyến
            public int SuyBien; // nét trên layer ống, dây dài 0, trùng điểm: không đo được
            public Dictionary<string, double> Kin = new Dictionary<string, double>(); // layer của người dùng -> mét nét kín nằm thẳng trong Model, đã cộng: mạch vòng, có thể lẫn khung, ký hiệu
            public HashSet<string> Xref = new HashSet<string>(StringComparer.OrdinalIgnoreCase); // xref không đọc vào trong
            public Dictionary<string, double> LopBo = new Dictionary<string, double>(); // layer trong BoiCanh.Bo -> số đối tượng đã bỏ
            /// Dòng tách chủng loại block động: khoá DongKhoa(mã, chủng loại). Tong, TheoKhu giữ theo mã cho web, sơ đồ, bảng PCCC_BLOCK.
            public Dictionary<string, double> Dong = new Dictionary<string, double>();
            public Dictionary<string, Dictionary<string, double>> DongKhu = new Dictionary<string, Dictionary<string, double>>();
        }

        const char TACH_LOAI = '\t'; // mã \t chủng loại ("" = block thường, ống)
        static string DongKhoa(string ma, string loai) { return ma + TACH_LOAI + (loai ?? ""); }
        static string MaCuaDong(string dong) { return dong.Substring(0, dong.IndexOf(TACH_LOAI)); }
        static string LoaiCuaDong(string dong) { return dong.Substring(dong.IndexOf(TACH_LOAI) + 1); }

        /// Mã lấy ở đâu ra, thứ tự ưu tiên giảm dần (THIET_KE.md của 07_BOC_KHOI_LUONG, Đ3, Đ4).
        enum NguonMa { MaVt, GanTay, Mau, Ten, Alias, MayDoan, Khong }

        class BoiCanh
        {
            // ----- Móc của KL_Quet (07_BOC_KHOI_LUONG/cad/QuetKl.cs); null = đếm như cũ -----
            /// Nhận từng món kèm đối tượng, phép biến hình của block cha, nguồn mã. Ma "" = nét hoặc block chưa biết mã (nét: Sl vẫn là mét).
            public Action<Mon, Entity, Matrix3d, NguonMa> NhanMon;
            /// Block ống gió: true = đã nhận, khỏi đếm như thiết bị. Số lần lặp 0 = chỉ hỏi có phải ống gió không.
            public Func<BlockReference, Matrix3d, int, bool> OngGio;
            /// Máy đoán mã cho nét hoặc block chưa ai gán.
            public Func<Entity, string> Doan;
            /// Đối tượng hoặc layer không đếm.
            public HashSet<ObjectId> Bo;
            public ObjectId Goc; // đối tượng ngoài cùng đang duyệt

            // ----- Phần người dùng gán, áp cho mọi lệnh -----
            BoDuLieu dl;
            static bool daBaoDl;
            public BoDuLieu Dl
            {
                get
                {
                    if (dl != null) return dl;
                    try { dl = KL_DuLieu(); }
                    catch (System.Exception ex)
                    {
                        dl = new BoDuLieu();
                        if (!daBaoDl) AcApp.DocumentManager.MdiActiveDocument.Editor.WriteMessage("\n[TKPCCC] Không đọc được dữ liệu bóc khối lượng (" + ex.Message + "): phần gán layer, block của bạn chưa được áp.");
                        daBaoDl = true;
                    }
                    return dl;
                }
            }
            /// Layer -> mã tuyến theo bảng layer mẫu rồi PCCC_<mã>; "" = layer có gán nhưng không phải tuyến, null = không biết.
            public readonly Dictionary<string, string> LopMa = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            /// Định nghĩa block -> chữ và số đối tượng trong block (KL_Ruot).
            public readonly Dictionary<ObjectId, RuotBlock> Ruot = new Dictionary<ObjectId, RuotBlock>();
            HashSet<string> tenGan; Dictionary<string, string> tenThay;
            readonly Dictionary<ObjectId, string> hinh = new Dictionary<ObjectId, string>(); // định nghĩa block -> KL_VanTayHinh
            /// Câu nhắc: block trùng tên block thay mẫu mà khác hình nên không áp.
            public readonly HashSet<string> KhacHinh = new HashSet<string>();
            /// Mã gán đích danh ở cửa sổ, lệnh Gan: "tên|trạng thái|vân tay" > "tên|trạng thái". Thắng cả MA_VT. null = chưa gán.
            public string GanRieng(BlockReference br, string ten)
            {
                if (tenGan == null) tenGan = new HashSet<string>(Dl.GanBlock.Keys.Select(k => k.Split('|')[0]), StringComparer.OrdinalIgnoreCase);
                if (!tenGan.Contains(ten)) return null;
                string ma, khoa = ten + "|" + (ChungLoai(br) ?? "");
                return Dl.GanBlock.TryGetValue(khoa + "|" + KL_Ruot(br, this).VanTay, out ma) || Dl.GanBlock.TryGetValue(khoa, out ma) ? ma : null;
            }
            /// Mã theo block từng thay mẫu ("tên|*|vân tay hình"; file cũ "tên|") > block đang thay mẫu, trùng tên mà khác hình thì không áp. Gọi sau GanRieng. null = không phải.
            public string GanMau(BlockReference br, string ten)
            {
                if (tenThay == null)
                {
                    tenThay = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); string v;
                    foreach (KeyValuePair<string, string> p in Dl.BlockThay) { tenThay[p.Value] = p.Key; if (Dl.VanTayThay.TryGetValue(p.Key, out v)) tenThay[KL_TenKhacHinh(p.Value, v)] = p.Key; }
                }
                string ma, vt, maThay;
                if (!tenThay.TryGetValue(ten, out maThay)) maThay = null;
                if (maThay == null && !tenGan.Contains(ten)) return null;
                ObjectId dn = br.IsDynamicBlock ? br.DynamicBlockTableRecord : br.BlockTableRecord;
                if (!hinh.TryGetValue(dn, out vt)) hinh[dn] = vt = KL_VanTayHinh(Tr, dn);
                if (Dl.GanBlock.TryGetValue(ten + "|*|" + vt, out ma) || Dl.GanBlock.TryGetValue(ten + "|", out ma)) return ma;
                if (maThay == null || !Dl.VanTayThay.TryGetValue(maThay, out ma) || ma == vt) return maThay;
                string nhac = "Block \"" + ten + "\" trùng tên block bạn đã lấy thay mẫu " + maThay + " nhưng khác hình nên không tính là " + maThay + ": xem ở thẻ Gán block.";
                if (KhacHinh.Add(nhac)) KL_NhacMotLan(nhac);
                return null;
            }

            public Transaction Tr;
            public FileDanhMuc Dm;
            public Dictionary<string, string> Alias;
            public List<Khu> Khu;
            public double HeSo;
            public KetQua Kq;
            /// Định nghĩa block -> có thể chứa thiết bị / nét PCCC_ không (review 15/11: không duyệt lại nội thất cho từng bản chèn).
            public Dictionary<ObjectId, bool> CoTb = new Dictionary<ObjectId, bool>();
            HashSet<string> tenAliasLoai;
            /// Tên block có alias riêng theo chủng loại ("tên|trạng thái"): chỉ những block này mới phải đọc tham số động trong MaThietBi.
            public bool CoAliasLoai(string ten)
            {
                if (tenAliasLoai == null)
                    tenAliasLoai = new HashSet<string>(Alias.Keys.Where(k => k.IndexOf('|') > 0).Select(k => k.Substring(0, k.IndexOf('|'))), StringComparer.OrdinalIgnoreCase);
                return tenAliasLoai.Contains(ten);
            }
        }

        /// Block bid (kể cả block lồng) có thể chứa thứ được đếm: bản chèn mang mã thiết bị hoặc Curve trên layer PCCC_. Nhớ theo định nghĩa.
        static bool CoThietBi(ObjectId bid, BoiCanh bc)
        {
            bool co;
            if (bc.CoTb.TryGetValue(bid, out co)) return co;
            bc.CoTb[bid] = true; // đang xét (block không tự lồng chính nó); lỗi giữa chừng thì vẫn duyệt như cũ
            co = false;
            foreach (ObjectId id in (BlockTableRecord)bc.Tr.GetObject(bid, OpenMode.ForRead))
            {
                Entity e = bc.Tr.GetObject(id, OpenMode.ForRead) as Entity;
                BlockReference br = e as BlockReference;
                NguonMa ng;
                if (br != null)
                {
                    if (br is Table) continue;
                    string ma = MaKhoi(br, bc, out ng);
                    if (ma != null ? ma != BoDuLieu.BO_QUA : CoThietBi(br.BlockTableRecord, bc) || bc.OngGio != null && bc.OngGio(br, Matrix3d.Identity, 0)) { co = true; break; }
                }
                else if (e is Curve && (e.Layer.StartsWith(TIEN_TO_LAYER, StringComparison.OrdinalIgnoreCase) || MaTuyen(e, bc, out ng) != null)) { co = true; break; }
            }
            bc.CoTb[bid] = co;
            return co;
        }

        static void Cong(Dictionary<string, double> kl, string ma, double sl)
        {
            double cu;
            kl.TryGetValue(ma, out cu);
            kl[ma] = cu + sl;
        }

        static string TenKhu(BoiCanh bc, Point3d p) { Khu k = bc.Khu.FirstOrDefault(x => x.Chua(p)); return k != null ? k.Ten : bc.Khu.Count == 0 ? "" : KHU_NGOAI; }

        /// Điểm xét khu của block: điểm chèn; hình vẽ cách điểm chèn quá hai lần cỡ hình (gốc block đặt xa) thì lấy tâm hình.
        static Point3d DiemKhu(BoiCanh bc, BlockReference br, Matrix3d tf, Point3d p)
        {
            if (bc.Khu.Count == 0) return p;
            try
            {
                Extents3d x = br.GeometricExtents; Point3d tam = (x.MinPoint + (x.MaxPoint - x.MinPoint) / 2).TransformBy(tf);
                return tam.DistanceTo(p) > 2 * x.MinPoint.DistanceTo(x.MaxPoint) * tf.GetScale() ? tam : p;
            }
            catch (Autodesk.AutoCAD.Runtime.Exception) { return p; } // block rỗng: không có hộp bao
        }

        static void Ghi(BoiCanh bc, string ma, double sl, Point3d p, string loai)
        {
            Cong(bc.Kq.Tong, ma, sl);
            Cong(bc.Kq.Dong, DongKhoa(ma, loai), sl);
            if (bc.Khu.Count == 0) return;
            string ten = TenKhu(bc, p);
            if (!bc.Kq.TheoKhu.ContainsKey(ten)) { bc.Kq.TheoKhu[ten] = new Dictionary<string, double>(); bc.Kq.DongKhu[ten] = new Dictionary<string, double>(); }
            Cong(bc.Kq.TheoKhu[ten], ma, sl);
            Cong(bc.Kq.DongKhu[ten], DongKhoa(ma, loai), sl);
        }

        /// Mã viết theo danh mục: "bc_khoi" gõ tay ở attribute là BC_KHOI, không thành loại thứ hai. Mã lạ giữ nguyên.
        static string MaChuan(BoiCanh bc, string ma) { VatTu v = TimMa(bc.Dm, ma); return v != null ? v.ma : ma; }

        /// Mã thiết bị của block, null = không phải thiết bị (hoặc người dùng bảo đừng đếm).
        static string MaThietBi(BlockReference br, BoiCanh bc) { NguonMa ng; string ma = MaKhoi(br, bc, out ng); return ma == BoDuLieu.BO_QUA ? null : ma; }

        /// Người dùng gán đích danh ở cửa sổ > attribute MA_VT > block thay mẫu (bóc khối lượng) > gán riêng trạng thái block động ("tên|chủng loại", PCCC_GAN Rieng) > tên block là mã
        /// trong danh mục > tên block đã gán (PCCC_GAN) > máy đoán. Trả BO_QUA khi người dùng bảo đừng đếm.
        static string MaKhoi(BlockReference br, BoiCanh bc, out NguonMa nguon)
        {
            nguon = NguonMa.GanTay;
            string ten = TenBlock(br, bc.Tr), ma = bc.GanRieng(br, ten);
            if (ma != null) return ma == BoDuLieu.BO_QUA ? ma : MaChuan(bc, ma);
            nguon = NguonMa.MaVt;
            foreach (ObjectId id in br.AttributeCollection)
            {
                AttributeReference ar = bc.Tr.GetObject(id, OpenMode.ForRead) as AttributeReference;
                if (ar != null && ar.Tag.ToUpperInvariant() == TAG_MA && ar.TextString.Trim() != "") return MaChuan(bc, ar.TextString.Trim());
            }
            ma = bc.GanMau(br, ten);
            nguon = NguonMa.GanTay;
            if (ma != null) return ma == BoDuLieu.BO_QUA ? ma : MaChuan(bc, ma);
            nguon = NguonMa.Alias;
            if (br.IsDynamicBlock && bc.CoAliasLoai(ten))
            {
                string loai = ChungLoai(br);
                if (loai != null && bc.Alias.TryGetValue(ten + "|" + loai, out ma)) return MaChuan(bc, ma);
            }
            VatTu v = TimMa(bc.Dm, ten);
            if (v != null && v.loai == "block") { nguon = NguonMa.Ten; return v.ma; }
            if (bc.Alias.TryGetValue(ten, out ma)) return MaChuan(bc, ma);
            ma = bc.Doan == null ? null : bc.Doan(br);
            nguon = ma != null ? NguonMa.MayDoan : NguonMa.Khong;
            return ma;
        }

        /// Khoá "tên|màu|kiểu nét" của một nét, như LopLa.Khoa.
        static string KhoaNet(Entity e) { return e.Layer + "|" + e.ColorIndex + "|" + e.Linetype; }

        /// Mã tuyến (ống, dây) của nét theo layer: người dùng gán "layer|màu|kiểu nét" > gán theo tên layer > bảng layer mẫu > PCCC_<mã> > máy đoán. null = không phải tuyến.
        static string MaTuyen(Entity e, BoiCanh bc, out NguonMa nguon)
        {
            string lop = e.Layer, ma = null;
            nguon = NguonMa.GanTay;
            Dictionary<string, string> gan = bc.Dl.GanLop;
            if (gan.Count > 0 && (gan.TryGetValue(KhoaNet(e), out ma) || gan.TryGetValue(lop, out ma))) return MaLaTuyen(bc, ma);
            bool plugin = lop.StartsWith(TIEN_TO_LAYER, StringComparison.OrdinalIgnoreCase);
            nguon = plugin ? NguonMa.Ten : NguonMa.Mau;
            if (!bc.LopMa.TryGetValue(lop, out ma))
            {
                ma = CaiDat.MaLop(lop) ?? (plugin ? lop.Substring(TIEN_TO_LAYER.Length) : null);
                bc.LopMa[lop] = ma = ma == null ? null : MaLaTuyen(bc, ma) ?? "";
            }
            if (!string.IsNullOrEmpty(ma)) return ma;
            if (ma == null || plugin) // layer PCCC_ONG... không có trong danh mục vẫn cho máy đoán
            {
                ma = bc.Doan == null ? null : bc.Doan(e);
                nguon = ma != null ? NguonMa.MayDoan : NguonMa.Khong;
                return ma;
            }
            return null;
        }
        static string MaLaTuyen(BoiCanh bc, string ma) { VatTu v = TimMa(bc.Dm, ma); return v != null && v.loai == "tuyen" ? v.ma : null; }

        static readonly string[] NGUON_CHU = { " (MA_VT)", " (gán tay)", " (mẫu)", "", " (block_alias)", " (máy đoán)", "" }; // theo thứ tự NguonMa
        static void BaoMon(BoiCanh bc, Entity e, Matrix3d tf, string ma, double sl, Point3d p, string quyCach, NguonMa nguon)
        {
            if (bc.NhanMon == null) return;
            BlockReference br = e as BlockReference;
            bc.NhanMon(new Mon { Ma = ma ?? "", Sl = sl, X = p.X, Y = p.Y, QuyCach = quyCach ?? "", Khu = TenKhu(bc, br != null ? DiemKhu(bc, br, tf, p) : p), Handle = bc.Goc.Handle.ToString(), Cach = br != null ? CachKl.Dem : CachKl.Do,
                Ngo = nguon == NguonMa.MayDoan, Nguon = (br != null ? "block " + TenBlock(br, bc.Tr) : "layer " + e.Layer) + NGUON_CHU[(int)nguon] }, e, tf, nguon);
        }

        /// nhan = số lần lặp của các MINSERT cha (block nằm trong MINSERT 3x4 được đếm 12 lần).
        static void Duyet(Entity e, Matrix3d tf, int sau, int nhan, BoiCanh bc)
        {
            if (sau == 0) bc.Goc = e.ObjectId;
            if (!e.Visible) return; // ẩn theo visibility của dynamic block cha
            if (bc.Bo != null && (bc.Bo.Contains(e.ObjectId) || bc.Bo.Contains(e.LayerId))) { Cong(bc.Kq.LopBo, e.Layer, 1); return; }
            if (e is Table) return; // Table kế thừa BlockReference: ký hiệu trong bảng thống kê không phải thiết bị
            if (e.Layer.StartsWith(LAYER_SO_DO, StringComparison.OrdinalIgnoreCase)) return; // ký hiệu sơ đồ nguyên lý (SoDo.cs): thiết bị thật đếm ở mặt bằng
            BlockReference br = e as BlockReference;
            if (br != null)
            {
                BlockTableRecord btr = (BlockTableRecord)bc.Tr.GetObject(br.BlockTableRecord, OpenMode.ForRead);
                if (btr.IsFromExternalReference || btr.IsDependent) { bc.Kq.Xref.Add(btr.Name); return; } // bỏ XREF (cửa, nội thất của kiến trúc)
                if (btr.Name.StartsWith(TKPCCC.TinhToan.KyHieuSd.TIEN_TO_BLOCK, StringComparison.OrdinalIgnoreCase)) return; // ký hiệu sơ đồ chữa cháy: thiết bị thật đếm ở mặt bằng
                MInsertBlock mi = br as MInsertBlock;
                int lap = nhan * (mi != null ? mi.Rows * mi.Columns : 1);
                if (bc.OngGio != null && bc.OngGio(br, tf, lap)) return;
                NguonMa nk;
                string ma = MaKhoi(br, bc, out nk);
                VatTu ct = ma == null ? null : TimMa(bc.Dm, ma);
                if (ct != null && ct.chu_thich) { bc.Kq.ChuThich.Add(ct.ma); return; }
                Point3d p = br.Position.TransformBy(tf);
                if (ma == null || ma == BoDuLieu.BO_QUA) BaoMon(bc, br, tf, ma, lap, p, bc.NhanMon == null ? null : ChungLoai(br), nk);
                if (ma == BoDuLieu.BO_QUA) { bc.Kq.KhongDem += lap; return; }
                if (ma != null)
                {
                    if (lap == 1)
                    {
                        // Không đếm trùng: cùng mã, cùng điểm chèn (sai số 1 mm) = bản copy đè.
                        double tol = 0.001 / bc.HeSo;
                        string key = ma + "|" + Math.Round(p.X / tol) + "|" + Math.Round(p.Y / tol) + "|" + Math.Round(p.Z / tol);
                        if (!bc.Kq.ViTri.Add(key)) { bc.Kq.Trung++; return; }
                    }
                    if (TimMa(bc.Dm, ma) == null) bc.Kq.NgoaiDanhMuc += lap;
                    string loai = ChungLoai(br);
                    Ghi(bc, ma, lap, DiemKhu(bc, br, tf, p), loai);
                    BaoMon(bc, br, tf, ma, lap, p, loai, nk);
                    return;
                }
                if (sau >= SAU_TOI_DA) { bc.Kq.QuaSau++; return; }
                if (!CoThietBi(br.BlockTableRecord, bc)) return;
                Matrix3d tf2 = tf * br.BlockTransform;
                foreach (ObjectId id in btr)
                {
                    Entity con = bc.Tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (con != null) Duyet(con, tf2, sau + 1, lap, bc);
                }
                return;
            }
            Curve c = e as Curve;
            if (c == null) return;
            NguonMa nl;
            string mt = MaTuyen(e, bc, out nl);
            if (mt == null && bc.NhanMon == null || TT_DocXData(e).ContainsKey("sodo")) return; // nét sơ đồ chữa cháy có thể nằm trên layer ống của người dùng
            // Layer PCCC_<mã> do plugin vẽ: lệnh cũ cộng mọi đường như trước. Layer của người dùng có cả vòng tròn, cột chữ I, mũi chỉ: cộng nét hở, và polyline kín nằm thẳng trong Model (ống mạch vòng: hai bản vẽ thật bỏ nó thì thiếu 150-290 m).
            bool plugin = nl == NguonMa.Ten;
            if (!(plugin && bc.NhanMon == null) && !(c is Line || c is Arc || (c is Polyline || c is Polyline2d || c is Polyline3d) && (plugin || !c.Closed || sau == 0)))
            {
                if (mt != null) bc.Kq.BoHinh++;
                return;
            }
            double dai;
            Point3d giua = Point3d.Origin; // đoạn tính vào khu chứa trung điểm
            try
            {
                dai = c.GetDistanceAtParameter(c.EndParam) - c.GetDistanceAtParameter(c.StartParam);
                if (dai > 0) giua = c.GetPointAtDist(dai / 2).TransformBy(tf); // nét dài 0: AutoCAD ném eDegenerateGeometry ở đây chứ không ở dòng trên
            }
            catch (Autodesk.AutoCAD.Runtime.Exception) { dai = 0; } // đường suy biến, xline/ray
            if (!(dai > 0)) { if (mt != null) bc.Kq.SuyBien++; return; }
            dai = nhan * dai * bc.HeSo * Math.Abs(tf.GetScale());
            if (mt != null) Ghi(bc, mt, dai, giua, null);
            if (mt != null && !plugin && c.Closed) Cong(bc.Kq.Kin, e.Layer, dai);
            BaoMon(bc, e, tf, mt, dai, giua, null, nl);
        }

        static void BocKhoiLuong()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            PromptKeywordOptions ko = new PromptKeywordOptions("\nTách khối lượng theo tầng/khu vực?");
            ko.Keywords.Add("Co"); ko.Keywords.Add("Khong");
            ko.Keywords.Default = "Khong";
            ko.AllowNone = true;
            PromptResult kr = ed.GetKeywords(ko);
            if (kr.Status == PromptStatus.Cancel) return;
            List<Khu> khu = kr.StringResult == "Co" ? ChonKhu(ed, db) : new List<Khu>();

            PromptSelectionOptions so = new PromptSelectionOptions();
            so.MessageForAdding = "\nChọn vùng bóc khối lượng <Enter = cả model space>: ";
            PromptSelectionResult sr = ed.GetSelection(so);
            if (sr.Status == PromptStatus.Cancel) return;

            BoiCanh bc = new BoiCanh();
            bc.Dm = DocDanhMuc();
            bc.Alias = DocAlias();
            bc.Khu = khu;
            bc.HeSo = HeSoMet(db);
            bc.Kq = new KetQua();
            bc.Kq.TenKhu = khu.Select(k => k.Ten).ToList();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                bc.Tr = tr;
                IEnumerable<ObjectId> ids;
                if (sr.Status == PromptStatus.OK) ids = sr.Value.GetObjectIds();
                else
                {
                    BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                    ids = ((BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead)).Cast<ObjectId>().ToList();
                }
                foreach (ObjectId id in ids)
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (e != null) Duyet(e, Matrix3d.Identity, 0, 1, bc);
                }
                tr.Commit();
            }
            KetQua kq = bc.Kq;
            if (kq.TheoKhu.ContainsKey(KHU_NGOAI)) kq.TenKhu.Add(KHU_NGOAI);

            if (kq.KhongDem > 0) ed.WriteMessage("\nĐã bỏ " + kq.KhongDem + " block bạn đặt \"Không đếm\" ở cửa sổ Bóc khối lượng, thẻ Gán block.");
            if (kq.Tong.Count == 0) { ed.WriteMessage("\nKhông tìm thấy thiết bị/ống PCCC nào. Vẽ bằng PCCC_DAT / PCCC_ONG, hoặc gán block có sẵn bằng PCCC_GAN."); return; }
            if (db.Insunits != UnitsValue.Millimeters && db.Insunits != UnitsValue.Meters && db.Insunits != UnitsValue.Centimeters)
                ed.WriteMessage("\nChú ý: INSUNITS không phải mm/cm/m — chiều dài ống tính theo giả định bản vẽ đơn vị mm.");

            ed.WriteMessage("\n--- KHỐI LƯỢNG ---");
            foreach (KeyValuePair<string, double> p in kq.Tong.OrderBy(x => x.Key))
            {
                VatTu v = TimMa(bc.Dm, p.Key);
                ed.WriteMessage("\n  " + p.Key.PadRight(16) + So(p.Value).PadLeft(10) + " " + (v != null ? v.dvt + "  " + v.ten : "(ngoài danh mục)"));
                foreach (KeyValuePair<string, double> d in kq.Dong.Where(x => MaCuaDong(x.Key) == p.Key && LoaiCuaDong(x.Key) != "").OrderBy(x => x.Key))
                    ed.WriteMessage("\n      + chủng loại \"" + LoaiCuaDong(d.Key) + "\": " + So(d.Value));
            }
            foreach (string t in kq.TenKhu)
                ed.WriteMessage("\n  [" + t + "] " + string.Join(", ", kq.TheoKhu.ContainsKey(t) ? kq.TheoKhu[t].OrderBy(x => x.Key).Select(x => x.Key + "=" + So(x.Value)).ToArray() : new string[0]));
            if (kq.Trung > 0) ed.WriteMessage("\nĐã bỏ " + kq.Trung + " block trùng vị trí (copy đè).");
            if (kq.NgoaiDanhMuc > 0) ed.WriteMessage("\nChú ý: " + kq.NgoaiDanhMuc + " block có MA_VT ngoài danh mục vat_tu.json.");
            if (kq.QuaSau > 0) ed.WriteMessage("\nChú ý: " + kq.QuaSau + " block lồng sâu hơn " + SAU_TOI_DA + " tầng chưa được quét.");
            foreach (KeyValuePair<string, double> k in kq.Kin) ed.WriteMessage("\nĐã cộng " + So(k.Value) + " m nét kín trên layer " + k.Key + " (coi là mạch vòng): là khung, ký hiệu thì chuyển layer rồi bóc lại.");
            if (kq.SuyBien > 0) ed.WriteMessage("\nĐã bỏ " + kq.SuyBien + " nét dài 0 trên layer đã gán mã.");
            if (kq.BoHinh > 0) ed.WriteMessage("\nĐã bỏ " + kq.BoHinh + " vòng tròn, spline, mũi chỉ, nét kín trong block trên layer đã gán mã (không phải tuyến).");
            doc.UserData["TKPCCC_KQ"] = kq; // cho PCCC_BANG

            string banVe = Path.GetFileNameWithoutExtension(doc.Name);
            PromptStringOptions po = new PromptStringOptions("\nTên dự án gửi lên web"); // AutoCAD tự nối " <mặc định>: "
            po.AllowSpaces = true;
            po.DefaultValue = banVe;
            po.UseDefaultValue = true;
            PromptResult pr = ed.GetString(po);
            if (pr.Status != PromptStatus.OK) return;
            string duAn = pr.StringResult.Trim() == "" ? banVe : pr.StringResult.Trim();

            Dictionary<string, object> goi = new Dictionary<string, object>();
            goi["du_an"] = duAn;
            goi["ban_ve"] = Path.GetFileName(doc.Name);
            goi["luc"] = DateTime.Now.ToString("o");
            goi["dong"] = DongJson(kq.Tong);
            if (kq.TenKhu.Count > 0)
                goi["khu_vuc"] = kq.TenKhu.Select(t => new Dictionary<string, object> { { "ten", t }, { "dong", DongJson(kq.TheoKhu.ContainsKey(t) ? kq.TheoKhu[t] : new Dictionary<string, double>()) } }).ToList();
            string json = new JavaScriptSerializer().Serialize(goi);

            string url = (Environment.GetEnvironmentVariable("TKPCCC_URL") ?? "http://127.0.0.1:8787") + "/api/khoi-luong";
            try
            {
                using (WebClient wc = new WebClient())
                {
                    wc.Encoding = Encoding.UTF8;
                    wc.Headers[HttpRequestHeader.ContentType] = "application/json";
                    wc.UploadString(url, "POST", json);
                }
                ed.WriteMessage("\nĐã gửi khối lượng lên " + url + " — mở web để xem báo giá. PCCC_BANG để chèn bảng vào bản vẽ.");
            }
            catch (WebException ex)
            {
                // Runner không chạy: ghi file cạnh bản vẽ để không mất kết quả.
                string thuMuc = Path.IsPathRooted(doc.Name) ? Path.GetDirectoryName(doc.Name) : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string f = Path.Combine(thuMuc, banVe + "_KL.json");
                File.WriteAllText(f, json, Encoding.UTF8);
                ed.WriteMessage("\nKhông gửi được tới runner (" + ex.Message + "). Đã lưu " + f + " — bật runner (npm start) rồi chạy lại PCCC_BOC.");
            }
        }

        static List<Dictionary<string, object>> DongJson(Dictionary<string, double> kl)
        {
            return kl.OrderBy(x => x.Key).Select(x => new Dictionary<string, object> { { "ma", x.Key }, { "sl", Math.Round(x.Value, 3) } }).ToList();
        }

        static string So(double x)
        {
            return Math.Round(x, 2).ToString("#,##0.##", CultureInfo.GetCultureInfo("vi-VN"));
        }

        // ----- Bảng thống kê trên bản vẽ -----

        static void ChenBang()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            KetQua kq = doc.UserData["TKPCCC_KQ"] as KetQua;
            if (kq == null) { ed.WriteMessage("\nChưa có kết quả: chạy PCCC_BOC trước."); return; }
            FileDanhMuc dm = DocDanhMuc();

            PromptPointResult pp = ed.GetPoint("\nĐiểm chèn bảng (góc trên trái): ");
            if (pp.Status != PromptStatus.OK) return;
            PromptDoubleOptions ho = new PromptDoubleOptions("\nChiều cao chữ (đơn vị bản vẽ): ");
            ho.DefaultValue = 0.25 / HeSoMet(db); // chữ 2,5 mm khi in tỉ lệ 1/100
            ho.UseDefaultValue = true;
            ho.AllowNegative = false; ho.AllowZero = false;
            PromptDoubleResult hr = ed.GetDouble(ho);
            if (hr.Status != PromptStatus.OK) return;
            double h = hr.Value;

            // Thứ tự dòng theo danh mục (nhóm theo hệ), mã ngoài danh mục ở cuối; block động mỗi chủng loại (Visibility) một dòng.
            List<string> ma = dm.vat_tu.Select(v => v.ma).Where(m => kq.Tong.ContainsKey(m)).ToList();
            ma.AddRange(kq.Tong.Keys.Where(m => !ma.Contains(m)).OrderBy(m => m));
            List<string> dong = ma.SelectMany(m => kq.Dong.Keys.Where(d => MaCuaDong(d) == m).OrderBy(d => d)).ToList();
            bool coKhu = kq.TenKhu.Count > 0, coLoai = dong.Any(d => LoaiCuaDong(d) != "");
            int cLoai = coLoai ? 1 : 0; // cột "Chủng loại" chỉ có khi có block động: bảng block thường giữ như cũ
            int nCot = 4 + cLoai + (coKhu ? kq.TenKhu.Count : 0) + 1;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                ObjectId kieu = DamBaoKieuChu(db, tr);
                Table t = new Table();
                t.TableStyle = db.Tablestyle;
                t.Position = pp.Value.TransformBy(ed.CurrentUserCoordinateSystem);
                t.SetSize(dong.Count + 2, nCot);
                try { t.MergeCells(CellRange.Create(t, 0, 0, 0, nCot - 1)); }
                catch (Autodesk.AutoCAD.Runtime.Exception) { } // kiểu bảng đã tự gộp dòng tiêu đề
                t.Cells[0, 0].TextString = "BẢNG THỐNG KÊ THIẾT BỊ, VẬT TƯ PCCC";
                string[] dau = coLoai ? new string[] { "STT", "Ký hiệu", "Tên vật tư", "Chủng loại", "ĐVT" } : new string[] { "STT", "Ký hiệu", "Tên vật tư", "ĐVT" };
                for (int c = 0; c < dau.Length; c++) t.Cells[1, c].TextString = dau[c];
                for (int k = 0; coKhu && k < kq.TenKhu.Count; k++) t.Cells[1, 4 + cLoai + k].TextString = kq.TenKhu[k];
                t.Cells[1, nCot - 1].TextString = coKhu ? "Tổng" : "Số lượng";
                for (int i = 0; i < dong.Count; i++)
                {
                    int r = i + 2;
                    string m = MaCuaDong(dong[i]);
                    VatTu v = TimMa(dm, m);
                    t.Cells[r, 0].TextString = (i + 1).ToString();
                    ObjectId kh = KL_KhoiCo(bt, tr, m); // block của người dùng thay mẫu
                    if (!kh.IsNull)
                    {
                        t.Cells[r, 1].BlockTableRecordId = kh;
                        t.Cells[r, 1].Contents[0].IsAutoScale = true; // ký hiệu co theo ô
                    }
                    else t.Cells[r, 1].TextString = v != null && v.loai == "tuyen" ? "—" : m;
                    t.Cells[r, 2].TextString = " " + (v != null ? v.ten : m); // cách mép trái ô (lề mặc định của kiểu bảng rất nhỏ)
                    if (coLoai) t.Cells[r, 3].TextString = LoaiCuaDong(dong[i]);
                    t.Cells[r, 3 + cLoai].TextString = v != null ? v.dvt : "";
                    for (int k = 0; coKhu && k < kq.TenKhu.Count; k++)
                    {
                        double sl;
                        Dictionary<string, double> d;
                        if (kq.DongKhu.TryGetValue(kq.TenKhu[k], out d) && d.TryGetValue(dong[i], out sl)) t.Cells[r, 4 + cLoai + k].TextString = So(sl);
                    }
                    t.Cells[r, nCot - 1].TextString = So(kq.Dong[dong[i]]);
                }
                for (int r = 0; r < dong.Count + 2; r++)
                {
                    t.Rows[r].Height = h * 2.2;
                    for (int c = 0; c < nCot; c++)
                    {
                        t.Cells[r, c].TextStyleId = kieu;
                        t.Cells[r, c].TextHeight = h;
                        t.Cells[r, c].Alignment = c == 2 && r > 1 ? CellAlignment.MiddleLeft : CellAlignment.MiddleCenter;
                    }
                }
                double[] rong = coLoai ? new double[] { 4, 6, 26, 14, 5 } : new double[] { 4, 6, 26, 5 };
                for (int c = 0; c < nCot; c++) t.Columns[c].Width = h * (c < rong.Length ? rong[c] : 7);
                t.GenerateLayout();
                BlockTableRecord space = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                space.AppendEntity(t); tr.AddNewlyCreatedDBObject(t, true);
                tr.Commit();
            }
            ed.WriteMessage("\n[TKPCCC] PCCC_BANG dong=" + dong.Count + (coLoai ? " chung_loai=" + string.Join(";", dong.Where(d => LoaiCuaDong(d) != "").Select(d => MaCuaDong(d) + ":" + LoaiCuaDong(d)).ToArray()) : ""));
        }

        // ----- Vùng bảo vệ -----

    }
}
