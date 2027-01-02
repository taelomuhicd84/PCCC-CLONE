// Bảng trên mặt bằng như bộ bản vẽ mẫu của người dùng (07_CAD/01_TRI_THUC_VE/mau/hoc-ban-ve-mau-dwg.md mục 2, học 14/11):
// bảng KÝ HIỆU | TÊN THIẾT BỊ (chỉ thiết bị, tuyến có trong vùng chọn, đếm như PCCC_BOC) và bảng QUY ĐỊNH LẮP ĐẶT ĐẦU BÁO CHÁY
// THEO TCVN 7568-14:2025 (trị số đọc 03_DU_LIEU/khoang_cach_rai.json, không chép số vào mã). Lệnh PCCC_KYHIEU, PCCC_QUYDINH; thao tác spec "bang".
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        [CommandMethod("PCCC_KYHIEU")] public void LenhKyHieu() { Chay(delegate { BangTay(true); }); }
        [CommandMethod("PCCC_QUYDINH")] public void LenhQuyDinh() { Chay(delegate { BangTay(false); }); }

        const string LAYER_BANG = "PCCC_BANG";
        const string TIEU_DE_QUY_DINH = "QUY ĐỊNH LẮP ĐẶT ĐẦU BÁO CHÁY THEO TCVN 7568-14:2025";

        /// Đếm thiết bị, tuyến trong các đối tượng (cùng cách đếm của PCCC_BOC: bỏ bảng, ký hiệu sơ đồ, bản copy đè). khu: chia theo khung, đọc ở TheoKhu.
        static KetQua DemTrongVung(Database db, Transaction tr, IEnumerable<ObjectId> ids, FileDanhMuc dm, List<Khu> khu = null)
        {
            BoiCanh bc = new BoiCanh();
            bc.Tr = tr; bc.Dm = dm; bc.Alias = DocAlias(); bc.Khu = khu ?? new List<Khu>(); bc.HeSo = HeSoMet(db); bc.Kq = new KetQua();
            foreach (ObjectId id in ids)
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e != null) Duyet(e, Matrix3d.Identity, 0, 1, bc);
            }
            return bc.Kq;
        }

        /// Mã đã đếm theo thứ tự danh mục, mã ngoài danh mục ở cuối.
        static List<string> MaDaDem(KetQua kq, FileDanhMuc dm)
        {
            List<string> ma = dm.vat_tu.Select(v => v.ma).Where(m => kq.Tong.ContainsKey(m)).ToList();
            ma.AddRange(kq.Tong.Keys.Where(m => !ma.Contains(m)).OrderBy(m => m));
            return ma;
        }

        static List<string> MaTrongVung(Database db, Transaction tr, IEnumerable<ObjectId> ids, FileDanhMuc dm) { KetQua kq = DemTrongVung(db, tr, ids, dm); return MaDaDem(kq, dm).Concat(kq.ChuThich.OrderBy(m => m)).ToList(); }

        /// Dòng bảng quy định: [tên, R, S, cách tường] (m, dấu phẩy) cho mỗi loại đầu báo có trị số trong khoang_cach_rai.json.
        static List<string[]> DongQuyDinh()
        {
            string f = Path.Combine(ThuMuc, "khoang_cach_rai.json");
            if (!File.Exists(f)) throw new System.Exception("thiếu khoang_cach_rai.json cạnh DLL (chạy 07_CAD\\build.bat)");
            Dictionary<string, object> d = new JavaScriptSerializer().DeserializeObject(File.ReadAllText(f, Encoding.UTF8)) as Dictionary<string, object>;
            IList ds = d == null ? null : Lay(d, "thiet_bi") as IList;
            CultureInfo vi = CultureInfo.GetCultureInfo("vi-VN");
            Func<Dictionary<string, object>, string, string> so = (x, k) => Lay(x, k) == null ? "–" : D(Lay(x, k)).ToString("0.0##", vi);
            List<string[]> kq = new List<string[]>();
            foreach (Dictionary<string, object> x in (ds ?? new ArrayList()).OfType<Dictionary<string, object>>())
            {
                IList ma = Lay(x, "ma") as IList;
                if (ma == null || !ma.Cast<object>().Any(m => Convert.ToString(m).StartsWith("BC_"))) continue;
                kq.Add(new[] { LayChu(x, "ten", Convert.ToString(ma[0])), so(x, "r"), so(x, "s"), so(x, "tuong") });
            }
            if (kq.Count == 0) throw new System.Exception("khoang_cach_rai.json không có dòng đầu báo (mã BC_...)");
            return kq;
        }

        /// Dựng bảng (chưa thêm vào bản vẽ). kyHieu: bảng KÝ HIỆU (ma = mã cần liệt kê; > 7 dòng thì chia 2 cặp cột như bản mẫu),
        /// không thì bảng QUY ĐỊNH. p = góc trên trái, h = cao chữ. Viền xanh lá, chữ xanh dương như bản mẫu.
        static Table DungBang(Database db, Transaction tr, bool kyHieu, List<string> ma, FileDanhMuc dm, Point3d p, double h, ObjectId lop)
        {
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            ObjectId kieu = DamBaoKieuChu(db, tr);
            Table t = new Table();
            t.TableStyle = db.Tablestyle;
            t.Position = p;
            t.LayerId = lop;
            t.Color = Color.FromColorIndex(ColorMethod.ByAci, 3);
            int nCot, nDong, dau; // dau = số dòng tiêu đề + đầu cột
            double[] rong;
            Dictionary<int, Color> mauDay = new Dictionary<int, Color>(); // ô (dòng * 10 + cột) nét mẫu của dây, ống: màu layer của nó, để phân biệt các loại dây
            if (kyHieu)
            {
                LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
                int cap = ma.Count > 7 ? 2 : 1, n = (ma.Count + cap - 1) / cap;
                nCot = 2 * cap; nDong = n + 1; dau = 1;
                t.SetSize(nDong, nCot);
                try { t.UnmergeCells(CellRange.Create(t, 0, 0, 0, nCot - 1)); } catch (Autodesk.AutoCAD.Runtime.Exception) { } // kiểu bảng gộp sẵn dòng tiêu đề
                for (int c = 0; c < cap; c++) { t.Cells[0, 2 * c].TextString = "KÝ HIỆU"; t.Cells[0, 2 * c + 1].TextString = "TÊN THIẾT BỊ"; }
                for (int i = 0; i < ma.Count; i++)
                {
                    int r = i % n + 1, c = 2 * (i / n);
                    VatTu v = TimMa(dm, ma[i]);
                    ObjectId kh = KL_KhoiCo(bt, tr, ma[i]); // block của người dùng thay mẫu, trùng tên mà khác hình thì không lấy
                    if (!kh.IsNull && (v == null || v.loai != "tuyen"))
                    {
                        t.Cells[r, c].BlockTableRecordId = kh;
                        BlockTableRecord b = (BlockTableRecord)tr.GetObject(kh, OpenMode.ForRead); Extents3d? hop = null;
                        foreach (ObjectId id in b) { Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity; Extents3d? x = e == null || e is AttributeDefinition ? null : HopBao(e); if (x.HasValue) { Extents3d y = x.Value; if (hop.HasValue) y.AddExtents(hop.Value); hop = y; } }
                        double rongKh = hop.HasValue ? hop.Value.MaxPoint.X - hop.Value.MinPoint.X : 0, caoKh = hop.HasValue ? hop.Value.MaxPoint.Y - hop.Value.MinPoint.Y : 0;
                        if (rongKh > 1e-6 && caoKh > 1e-6) { t.Cells[r, c].Contents[0].IsAutoScale = false; t.Cells[r, c].Contents[0].Scale = Math.Min(4.5 * h / rongKh, 1.6 * h / caoKh); } else t.Cells[r, c].Contents[0].IsAutoScale = true; // chừa khe giữa hai dòng
                    }
                    else
                    {
                        t.Cells[r, c].TextString = "———";
                        string l = CaiDat.TenLop(ma[i]);
                        if (lt.Has(l)) mauDay[r * 10 + c] = ((LayerTableRecord)tr.GetObject(lt[l], OpenMode.ForRead)).Color;
                    }
                    t.Cells[r, c + 1].TextString = " " + (v != null ? v.ten : ma[i]).ToUpper(CultureInfo.GetCultureInfo("vi-VN"));
                }
                rong = Enumerable.Range(0, nCot).Select(c => c % 2 == 0 ? 6.0 : Math.Max(26, 0.9 * ma.Skip(c / 2 * n).Take(n).Max(x => (TimMa(dm, x) == null ? x : TimMa(dm, x).ten).Length + 1))).ToArray(); // tên dài không xuống dòng
            }
            else
            {
                List<string[]> ds = DongQuyDinh();
                nCot = 4; nDong = ds.Count + 2; dau = 2;
                t.SetSize(nDong, nCot);
                try { t.MergeCells(CellRange.Create(t, 0, 0, 0, nCot - 1)); } catch (Autodesk.AutoCAD.Runtime.Exception) { }
                t.Cells[0, 0].TextString = TIEU_DE_QUY_DINH;
                string[] cot = { "Loại đầu báo cháy", "Bán kính bảo vệ tối đa (m)", "Khoảng cách tối đa giữa các đầu báo (m)", "Khoảng cách tối đa từ đầu báo đến tường (m)" };
                for (int c = 0; c < nCot; c++) t.Cells[1, c].TextString = cot[c];
                for (int i = 0; i < ds.Count; i++)
                    for (int c = 0; c < nCot; c++) t.Cells[i + 2, c].TextString = (c == 0 ? " " : "") + ds[i][c];
                rong = new double[] { 27, 11, 13, 13 };
            }
            DinhDangBang(t, kieu, h, rong, r => (kyHieu && r >= dau ? 2.6 : 2.2) * (!kyHieu && r == 1 ? 2 : 1), (r, c) => r >= dau && (kyHieu ? c % 2 == 1 : c == 0), mauDay);
            return t;
        }

        /// Chữ xanh dương cao h, kiểu chữ dự án; caoDong, rong tính theo số lần cao chữ; trai(dòng, cột) = ô canh trái; mau: màu riêng của ô (dòng * 10 + cột).
        static void DinhDangBang(Table t, ObjectId kieu, double h, double[] rong, Func<int, double> caoDong, Func<int, int, bool> trai, Dictionary<int, Color> mau = null)
        {
            Color xanh = Color.FromColorIndex(ColorMethod.ByAci, 5);
            for (int r = 0; r < t.Rows.Count; r++)
            {
                t.Rows[r].Height = h * caoDong(r);
                for (int c = 0; c < rong.Length; c++)
                {
                    Color m;
                    t.Cells[r, c].TextStyleId = kieu;
                    t.Cells[r, c].TextHeight = h;
                    t.Cells[r, c].ContentColor = mau != null && mau.TryGetValue(r * 10 + c, out m) ? m : xanh;
                    t.Cells[r, c].Alignment = trai(r, c) ? CellAlignment.MiddleLeft : CellAlignment.MiddleCenter;
                }
            }
            for (int c = 0; c < rong.Length; c++) t.Columns[c].Width = h * rong[c];
            t.GenerateLayout();
        }

        /// PCCC_KYHIEU (kyHieu) / PCCC_QUYDINH: chọn vùng mặt bằng (Enter = cả model space; chỉ bảng ký hiệu), bấm góc trên trái, cao chữ.
        static void BangTay(bool kyHieu)
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            FileDanhMuc dm = DocDanhMuc();
            PromptSelectionResult sr = null;
            if (kyHieu)
            {
                PromptSelectionOptions so = new PromptSelectionOptions();
                so.MessageForAdding = "\nChọn mặt bằng cần lập bảng ký hiệu <Enter = cả model space>: ";
                sr = ed.GetSelection(so);
                if (sr.Status == PromptStatus.Cancel) return;
            }
            PromptPointResult pp = ed.GetPoint("\nĐiểm chèn bảng (góc trên trái): ");
            if (pp.Status != PromptStatus.OK) return;
            PromptDoubleOptions ho = new PromptDoubleOptions("\nChiều cao chữ (đơn vị bản vẽ): ");
            ho.DefaultValue = 0.25 / HeSoMet(db); // chữ 2,5 mm khi in tỉ lệ 1/100, như PCCC_BANG
            ho.UseDefaultValue = true;
            ho.AllowNegative = false; ho.AllowZero = false;
            PromptDoubleResult hr = ed.GetDouble(ho);
            if (hr.Status != PromptStatus.OK) return;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                List<string> ma = null;
                if (kyHieu)
                {
                    IEnumerable<ObjectId> ids = sr.Status == PromptStatus.OK ? (IEnumerable<ObjectId>)sr.Value.GetObjectIds()
                        : ((BlockTableRecord)tr.GetObject(((BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead))[BlockTableRecord.ModelSpace], OpenMode.ForRead)).Cast<ObjectId>().ToList();
                    ma = MaTrongVung(db, tr, ids, dm);
                    if (ma.Count == 0) { ed.WriteMessage("\nVùng chọn không có thiết bị, tuyến PCCC nào (vẽ bằng PCCC_DAT / PCCC_RAI, hoặc gán block bằng PCCC_GAN)."); return; }
                }
                Table t = DungBang(db, tr, kyHieu, ma, dm, pp.Value.TransformBy(ed.CurrentUserCoordinateSystem), hr.Value, DamBaoLayer(db, tr, LAYER_BANG, 3));
                BlockTableRecord space = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                space.AppendEntity(t);
                tr.AddNewlyCreatedDBObject(t, true);
                tr.Commit();
                ed.WriteMessage("\n[TKPCCC] " + (kyHieu ? "PCCC_KYHIEU dong=" + ma.Count + " " + string.Join(",", ma) : "PCCC_QUYDINH dong=" + (t.Rows.Count - 2)));
            }
        }

        [CommandMethod("PCCC_THUYETMINH")] public void LenhThuyetMinh() { Chay(ThuyetMinhTay); }

        // Mục văn mẫu tổng quát theo hệ (tiêu đề "## ..." trong mau-thuyet-minh-pccc.md). Bỏ các mục có số liệu riêng của công trình mẫu
        // (lưu lượng, bể, bơm, họng nước kèm khối tích bể): những mục đó phải tính cho từng công trình.
        static readonly string[][] MUC_THEO_HE = {
            new[] { "BC", "Báo cháy — thuyết minh chung, trung tâm, nút ấn, đầu báo", "Báo cháy — thiết bị chỉ thị, âm thanh, cáp tín hiệu, ghi chú khác",
                "Báo cháy — tủ trung tâm (5.12.3–5.12.7)", "Báo cháy — cắt điện khi cháy" },
            new[] { "SPR", "Chữa cháy — lý do chọn sprinkler nước", "Chữa cháy — ghi chú chung đường ống, đai giữ" },
            new[] { "HVT", "Chữa cháy — vách tường, van giảm áp" },
            new[] { "NUOC", "Trạm bơm — thuyết minh phòng bơm", "Trạm bơm — nguyên lý hoạt động cụm bơm (auto, cưỡng bức)" },
            new[] { "DEN", "Đèn EXIT — EM — thuyết minh, tính độ rọi", "Đèn EXIT — EM — thông số đèn", "Đèn EXIT — EM — thông số đèn exit" },
            new[] { "BINH", "Bình chữa cháy xách tay" } };

        /// Đọc các mục "## tiêu đề" + khối ```text``` của file văn mẫu (build.bat chép cạnh DLL).
        static Dictionary<string, string> DocVanMau()
        {
            string f = Path.Combine(ThuMuc, "mau-thuyet-minh-pccc.md");
            if (!File.Exists(f)) throw new System.Exception("thiếu mau-thuyet-minh-pccc.md cạnh DLL (chạy 07_CAD\\build.bat)");
            Dictionary<string, string> kq = new Dictionary<string, string>();
            string muc = null;
            StringBuilder b = null;
            foreach (string l in File.ReadAllLines(f, Encoding.UTF8))
            {
                if (l.StartsWith("## ")) { muc = l.Substring(3).Trim(); continue; }
                if (muc == null) continue;
                if (b == null && l.StartsWith("```text")) { b = new StringBuilder(); continue; }
                if (b != null && l.StartsWith("```")) { kq[muc] = b.ToString().TrimEnd(); b = null; muc = null; continue; }
                if (b != null) b.AppendLine(l);
            }
            return kq;
        }

        /// PCCC_THUYETMINH: chèn thuyết minh theo các hệ có thiết bị trong model space (đếm như PCCC_BOC), mỗi hệ một cột MText trên layer PCCC_THUYET_MINH.
        static void ThuyetMinhTay()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            FileDanhMuc dm = DocDanhMuc();
            Dictionary<string, string> mau = DocVanMau();
            PromptPointResult pp = ed.GetPoint("\nĐiểm chèn thuyết minh (góc trên trái): ");
            if (pp.Status != PromptStatus.OK) return;
            PromptDoubleOptions ho = new PromptDoubleOptions("\nChiều cao chữ (đơn vị bản vẽ): ");
            ho.DefaultValue = 0.25 / HeSoMet(db);
            ho.UseDefaultValue = true;
            ho.AllowNegative = false; ho.AllowZero = false;
            PromptDoubleResult hr = ed.GetDouble(ho);
            if (hr.Status != PromptStatus.OK) return;
            double h = hr.Value;
            List<string> he;
            int soMuc;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTableRecord space = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                he = ChenThuyetMinh(db, tr, space, mau, HeTrongBanVe(db, tr, dm), pp.Value.TransformBy(ed.CurrentUserCoordinateSystem), h, out soMuc).Keys.ToList();
                tr.Commit();
            }
            if (he.Count == 0) { ed.WriteMessage("\nBản vẽ chưa có thiết bị PCCC nào (đếm như PCCC_BOC): không có hệ để viết thuyết minh."); return; }
            ed.WriteMessage("\n[TKPCCC] PCCC_THUYETMINH he=" + string.Join(",", he) + " muc=" + soMuc
                + " (văn mẫu của bộ bản vẽ người dùng: đọc lại, sửa số liệu, điều khoản cho đúng công trình)");
        }

        /// Các hệ có thiết bị, tuyến trong model space.
        static HashSet<string> HeTrongBanVe(Database db, Transaction tr, FileDanhMuc dm)
        {
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead);
            return new HashSet<string>(MaDaDem(DemTrongVung(db, tr, ms.Cast<ObjectId>().ToList(), dm), dm).Select(x => TimMa(dm, x)).Where(x => x != null).Select(x => x.he));
        }

        /// Lõi chung của PCCC_THUYETMINH và thao tác "thuyet_minh": mỗi hệ có văn mẫu một cột chữ từ p sang phải. Trả hệ đã viết (theo thứ tự cột) và chữ của nó.
        static Dictionary<string, MText> ChenThuyetMinh(Database db, Transaction tr, BlockTableRecord space, Dictionary<string, string> mau, HashSet<string> coHe, Point3d p, double h, out int soMuc)
        {
            Dictionary<string, MText> kq = new Dictionary<string, MText>();
            soMuc = 0;
            double rong = 90 * h;
            foreach (string[] dong in MUC_THEO_HE)
            {
                if (!coHe.Contains(dong[0])) continue;
                List<string> doan = dong.Skip(1).Where(x => mau.ContainsKey(x)).Select(x => mau[x]).ToList();
                if (doan.Count == 0) continue;
                MText t = new MText();
                t.Location = p + new Vector3d(kq.Count * (rong + 5 * h), 0, 0);
                t.Attachment = AttachmentPoint.TopLeft;
                t.Width = rong;
                t.TextHeight = h;
                t.TextStyleId = DamBaoKieuChu(db, tr); // kiểu chữ hiện hành có thể là font SHX không dấu
                t.LayerId = DamBaoLayer(db, tr, "PCCC_THUYET_MINH", 7);
                t.Contents = E(string.Join("\n\n", doan).Replace("\r", ""));
                space.AppendEntity(t);
                tr.AddNewlyCreatedDBObject(t, true);
                kq[dong[0]] = t;
                soMuc += doan.Count;
            }
            return kq;
        }

        /// Thao tác "thuyet_minh": p góc trên trái; cao (chữ, mặc định như lệnh); he ["BC",...] (bỏ = các hệ có thiết bị trong bản vẽ). Hệ không có văn mẫu trả ở "khong_mau".
        static void OpThuyetMinh(GoiSpec g, Dictionary<string, object> o)
        {
            Point3d p = P(g, Lay(o, "p"), "p");
            bool to = LayCo(o, "to", false); // ngắt thành tờ A3 hai cột: CtToGhiChu ở 08_CHI_TIET/cad/ChiTiet.cs
            double h = LaySo(o, "cao", 0.25 / HeSoMet(g.Db));
            if (h <= 0) throw new System.Exception("thuyet_minh: \"cao\" phải > 0 (đơn vị bản vẽ)");
            string coMau = string.Join(", ", MUC_THEO_HE.Select(x => x[0]));
            object v = Lay(o, "he");
            HashSet<string> he;
            if (v == null) // ống, dây, phụ kiện không phải hệ: văn của chúng nằm trong mục của hệ dùng chúng
                he = new HashSet<string>(HeTrongBanVe(g.Db, g.Tr, g.Dm).Where(x => x != "ONG" && x != "PK" && x != "KHAC"));
            else
            {
                he = new HashSet<string>((v is string ? new object[] { v } : DS(v, "he").Cast<object>()).Select(x => Convert.ToString(x, CultureInfo.InvariantCulture).Trim().ToUpperInvariant()));
                List<string> la = he.Where(x => !g.Dm.he.ContainsKey(x)).ToList();
                if (la.Count > 0) throw new System.Exception("thuyet_minh: không có hệ \"" + string.Join("\", \"", la) + "\"; hệ có văn mẫu: " + coMau);
            }
            if (he.Count == 0) throw new System.Exception("thuyet_minh: " + (v == null ? "bản vẽ chưa có thiết bị PCCC nào, ghi rõ \"he\"" : "\"he\" đang rỗng") + "; hệ có văn mẫu: " + coMau);
            if (to)
            {
                List<string> da = CtToGhiChu(g, o, DocVanMau(), he), thieu = he.Where(x => !da.Contains(x)).ToList();
                if (da.Count == 0) throw new System.Exception("thuyet_minh: chưa có văn mẫu cho hệ " + string.Join(", ", thieu) + ", chưa viết gì; hệ có văn mẫu: " + coMau);
                if (thieu.Count > 0) ((Dictionary<string, object>)g.KqDoc[g.KqDoc.Count - 1])["khong_mau"] = thieu;
                return;
            }
            int soMuc;
            Dictionary<string, MText> cot = ChenThuyetMinh(g.Db, g.Tr, g.Ms, DocVanMau(), he, p, h, out soMuc);
            List<string> khongMau = he.Where(x => !cot.ContainsKey(x)).ToList();
            if (cot.Count == 0) throw new System.Exception("thuyet_minh: chưa có văn mẫu cho hệ " + string.Join(", ", khongMau) + ", chưa viết gì; hệ có văn mẫu: " + coMau);
            foreach (MText t in cot.Values) { g.Ve++; MoHop(g, t.GeometricExtents); }
            Dictionary<string, object> kq = new Dictionary<string, object> { { "gi", "thuyet_minh" }, { "he", cot.Keys.ToList() }, { "muc", soMuc },
                { "luu_y", "văn mẫu: đọc lại, sửa số liệu, điều khoản cho đúng công trình" } };
            if (khongMau.Count > 0) kq["khong_mau"] = khongMau;
            g.KqDoc.Add(kq);
        }

        /// Thao tác spec "bang": loai "ky_hieu" (thiết bị trong "hop" [x1,y1,x2,y2], bỏ = cả bản vẽ) | "quy_dinh" | "dau_phun" (BangDauPhun.cs); p góc trên trái; cao (chữ, mặc định 2,5 mm × 100).
        static void OpBang(GoiSpec g, Dictionary<string, object> o)
        {
            string loai = LayChu(o, "loai", "");
            if (loai == "dau_phun") { BangDauPhun(g, o); return; }
            if (loai != "ky_hieu" && loai != "quy_dinh") throw new System.Exception("bang: \"loai\" là \"ky_hieu\", \"quy_dinh\" hoặc \"dau_phun\"");
            bool kyHieu = loai == "ky_hieu";
            double h = LaySo(o, "cao", 0.25 / HeSoMet(g.Db));
            List<string> ma = null;
            if (kyHieu)
            {
                double[] hop = HopOp(g, o);
                List<ObjectId> ids = new List<ObjectId>();
                foreach (ObjectId id in g.Ms)
                {
                    Entity e = g.Tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (e == null) continue;
                    if (hop != null)
                    {
                        Extents3d x;
                        try { x = e.GeometricExtents; } catch (System.Exception) { continue; }
                        if (x.MaxPoint.X < hop[0] || x.MinPoint.X > hop[2] || x.MaxPoint.Y < hop[1] || x.MinPoint.Y > hop[3]) continue;
                    }
                    ids.Add(id);
                }
                ma = MaTrongVung(g.Db, g.Tr, ids, g.Dm);
                if (ma.Count == 0) throw new System.Exception("bang ky_hieu: vùng không có thiết bị, tuyến PCCC nào");
            }
            Table t = DungBang(g.Db, g.Tr, kyHieu, ma, g.Dm, P(g, Lay(o, "p"), "p"), h, DamBaoLayer(g.Db, g.Tr, LAYER_BANG, 3));
            Them(g, t); BangTranh(g, t, h, kyHieu ? "BẢNG KÝ HIỆU" : "");
        }

        /// Bảng vừa chèn đè bảng, chữ, khối khác thì dời sang phải tới chỗ trống, ghi vào kết quả. ten: tên bảng ghi trên mép trên, trống = bảng đã có dòng tên.
        static Entity BangTranh(GoiSpec g, Table t, double h, string ten)
        {
            t.GenerateLayout(); Extents3d x = t.GeometricExtents; double x0 = x.MinPoint.X, tren = ten == "" ? 0 : 3 * h; List<Extents3d> can = new List<Extents3d>();
            foreach (ObjectId id in g.Ms) { Entity e = g.Tr.GetObject(id, OpenMode.ForRead) as Entity; if (e == t || !(e is MText || e is DBText || e is BlockReference)) continue; Extents3d? y = e is MText ? GomKl.KL_HopChu(e) : HopBao(e); if (y.HasValue) can.Add(y.Value); }
            double xa = 0, rong = x.MaxPoint.X - x0;
            for (int lan = 0; lan < 200; lan++)
            {
                // khối trùm cả bảng là khung tên, nền bản vẽ
                List<Extents3d> de = can.FindAll(y => y.MinPoint.X < x0 + xa + rong && y.MaxPoint.X > x0 + xa && y.MinPoint.Y < x.MaxPoint.Y + tren && y.MaxPoint.Y > x.MinPoint.Y && !(y.MinPoint.X <= x0 && y.MaxPoint.X >= x0 + rong && y.MinPoint.Y <= x.MinPoint.Y && y.MaxPoint.Y >= x.MaxPoint.Y));
                if (de.Count == 0) break; xa = de.Max(y => y.MaxPoint.X) + 4 * h - x0;
            }
            if (xa > 0) { t.TransformBy(Matrix3d.Displacement(new Vector3d(xa, 0, 0))); MoHop(g, t.GeometricExtents); g.KqDoc.Add(new Dictionary<string, object> { { "op", "bang" }, { "doi_cho", new double[] { Math.Round(t.Position.X - g.Gx, 3), Math.Round(t.Position.Y - g.Gy, 3) } }, { "canh_bao", new List<string> { "chỗ đặt bảng đã có bảng, chữ khác: máy dời bảng sang phải" } } }); }
            if (ten == "") return null; Entity chu = TaoChu(g, new Point3d(x0 + xa + rong / 2, x.MaxPoint.Y + 1.5 * h, 0), ten, 1.4 * h, 0, true, t.LayerId); Them(g, chu); return chu;
        }
    }
}
