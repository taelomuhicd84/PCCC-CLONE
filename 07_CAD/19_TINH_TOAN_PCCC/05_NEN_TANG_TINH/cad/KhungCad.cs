// Khung tính toán PCCC — phần CAD dùng chung (partial class Lenh, mọi thành viên mới bắt đầu TT_): XData app TKPCCC_TT, xoá theo dấu,
// layer sơ đồ, vẽ Table từ BangKq, hỏi khung / điểm / số VN / từ khoá, mở UI bằng phản chiếu, thư mục kết quả.
// Chỉ acdbmgd + accoremgd (chạy được trong accoreconsole). C# 5.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_APP = "TKPCCC_TT";

        /// doc có phải bản vẽ mà một phiên tính đã quét: theo dấu (mỗi lần quét một dấu) đặt vào Document.UserData[khoa], nên lưu tên khác vẫn là bản vẽ đó.
        /// Không bản vẽ đang mở nào mang dấu (đóng rồi mở lại) ⇒ theo tên.
        static bool TT_CungBanVe(Document doc, string khoa, string dau, string tenPhien)
        {
            if (TT_MangDau(doc, khoa, dau)) return true;
            foreach (Document d in AcApp.DocumentManager) if (TT_MangDau(d, khoa, dau)) return false;
            if (!string.Equals(tenPhien, doc.Name ?? "", StringComparison.OrdinalIgnoreCase)) return false;
            doc.UserData[khoa] = dau;
            return true;
        }

        static bool TT_MangDau(Document d, string khoa, string dau) { return dau.Length > 0 && d.UserData[khoa] as string == dau; }

        /// Đăng ký RegApp TKPCCC_TT nếu chưa có (mẫu DangKyAppDam, Dam.cs).
        static void TT_DamBaoApp(Database db, Transaction tr)
        {
            RegAppTable rat = (RegAppTable)tr.GetObject(db.RegAppTableId, OpenMode.ForRead);
            if (rat.Has(TT_APP)) return;
            rat.UpgradeOpen();
            RegAppTableRecord r = new RegAppTableRecord();
            r.Name = TT_APP;
            rat.Add(r);
            tr.AddNewlyCreatedDBObject(r, true);
        }

        /// XData app TKPCCC_TT dạng chuỗi "khoa=giatri" ⇒ dictionary (khoá chữ thường). Không có ⇒ dictionary rỗng (không null).
        static Dictionary<string, string> TT_DocXData(Entity e)
        {
            Dictionary<string, string> kv = new Dictionary<string, string>(StringComparer.Ordinal);
            if (e == null) return kv;
            using (ResultBuffer rb = e.GetXDataForApplication(TT_APP))
            {
                if (rb == null) return kv;
                foreach (TypedValue t in rb.AsArray())
                {
                    if (t.TypeCode != (short)DxfCode.ExtendedDataAsciiString) continue;
                    string s = Convert.ToString(t.Value);
                    int i = s == null ? -1 : s.IndexOf('=');
                    if (i <= 0) continue;
                    kv[s.Substring(0, i).Trim().ToLowerInvariant()] = s.Substring(i + 1);
                }
            }
            return kv;
        }

        /// Ghi XData app TKPCCC_TT (e đã ForWrite). kv rỗng / null ⇒ xoá XData của app. Mỗi chuỗi tối đa 255 ký tự (giới hạn DXF 1000).
        static void TT_GhiXData(Database db, Transaction tr, Entity e, Dictionary<string, string> kv)
        {
            TT_DamBaoApp(db, tr);
            using (ResultBuffer rb = new ResultBuffer(new TypedValue((short)DxfCode.ExtendedDataRegAppName, TT_APP)))
            {
                if (kv != null)
                    foreach (KeyValuePair<string, string> p in kv)
                    {
                        if (string.IsNullOrEmpty(p.Key)) continue;
                        string s = p.Key.ToLowerInvariant() + "=" + (p.Value ?? "");
                        if (s.Length > 255) s = s.Substring(0, 255);
                        rb.Add(new TypedValue((short)DxfCode.ExtendedDataAsciiString, s));
                    }
                e.XData = rb; // chỉ có tên app ⇒ AutoCAD xoá XData của app đó
            }
        }

        // Dấu kèm handle của chính đối tượng: lệnh COPY chép cả XData nhưng handle mới khác, nên nhận ra bản người dùng chép ra (không xoá, không coi là chỗ vẽ lần trước).
        static Dictionary<string, string> TT_KemHandle(Entity e, Dictionary<string, string> dau) { Dictionary<string, string> kv = new Dictionary<string, string>(dau); kv["hnd"] = e.Handle.ToString(); return kv; }
        static bool TT_LaBanChep(Entity e, Dictionary<string, string> xd) { string h; return xd.TryGetValue("hnd", out h) && h != e.Handle.ToString(); }

        /// Xoá mọi entity ModelSpace có XData khoa=giaTri, trừ bản người dùng chép ra (TT_LaBanChep); trả số đã xoá. Layer khoá ⇒ mở khoá tạm rồi khoá lại (không ném eOnLockedLayer).
        static int TT_XoaTheoDau(Database db, Transaction tr, string khoa, string giaTri)
        {
            if (string.IsNullOrEmpty(khoa)) return 0;
            string k = khoa.ToLowerInvariant();
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);
            List<ObjectId> xoa = new List<ObjectId>();
            foreach (ObjectId id in ms)
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead, false) as Entity;
                if (e == null) continue;
                string v; Dictionary<string, string> xd = TT_DocXData(e);
                if (xd.TryGetValue(k, out v) && string.Equals(v, giaTri ?? "", StringComparison.Ordinal) && !TT_LaBanChep(e, xd)) xoa.Add(id);
            }
            TT_XoaMoKhoa(tr, xoa);
            return xoa.Count;
        }

        /// Xoá đối tượng, kể cả trên layer đang khoá (mở tạm rồi khoá lại).
        static void TT_XoaMoKhoa(Transaction tr, List<ObjectId> xoa)
        {
            List<LayerTableRecord> khoaLai = new List<LayerTableRecord>();
            try
            {
                foreach (ObjectId id in xoa)
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead, false);
                    LayerTableRecord l = (LayerTableRecord)tr.GetObject(e.LayerId, OpenMode.ForRead);
                    if (l.IsLocked) { l.UpgradeOpen(); l.IsLocked = false; khoaLai.Add(l); }
                    e.UpgradeOpen();
                    e.Erase();
                }
            }
            finally
            {
                foreach (LayerTableRecord l in khoaLai) l.IsLocked = true;
            }
        }

        /// Layer của sơ đồ theo tên người dùng chọn (TKPCCC.TinhToan.ThuyLuc.MauSd): MỞ băng / bật / mở khoá; bản vẽ đã có layer thì giữ màu, nét của nó.
        static ObjectId TT_DamBaoLayerSoDo(Database db, Transaction tr, string ten, short mau, LineWeight lw, string linetype) { return TT_TaoLayer(db, tr, TKPCCC.TinhToan.ThuyLuc.MauSd.TenLop(ten), mau, lw, linetype); }

        /// Như trên nhưng đúng tên đưa vào. Layer mới: linetype đã có thì dùng; chưa có thì nạp acadiso.lin; lỗi ⇒ Continuous.
        static ObjectId TT_TaoLayer(Database db, Transaction tr, string ten, short mau, LineWeight lw, string linetype)
        {
            bool co = ((LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead)).Has(ten);
            ObjectId id = DamBaoLayer(db, tr, ten, mau);
            LayerTableRecord l = (LayerTableRecord)tr.GetObject(id, OpenMode.ForWrite);
            if (l.IsFrozen && id != db.Clayer) l.IsFrozen = false;
            if (l.IsOff) l.IsOff = false;
            if (l.IsLocked) l.IsLocked = false;
            if (co) return id;
            l.LineWeight = lw; l.LinetypeObjectId = TT_KieuNet(db, tr, linetype);
            return id;
        }

        static ObjectId TT_KieuNet(Database db, Transaction tr, string linetype)
        {
            string lt = string.IsNullOrEmpty(linetype) ? "Continuous" : linetype;
            LinetypeTable ltt = (LinetypeTable)tr.GetObject(db.LinetypeTableId, OpenMode.ForRead);
            if (!ltt.Has(lt))
            {
                try { db.LoadLineTypeFile(lt, "acadiso.lin"); }
                catch (System.Exception) { } // không có file .lin / tên lạ: dùng Continuous
                ltt = (LinetypeTable)tr.GetObject(db.LinetypeTableId, OpenMode.ForRead);
            }
            return ltt.Has(lt) ? ltt[lt] : db.ContinuousLinetype;
        }

        /// Table từ BangKq: dòng tiêu đề (gộp) + đầu cột + hàng; nền hàng theo MucDat (vàng, đỏ nhạt như trang; đạt, ThongTin không tô: bảng nộp nền trắng); gắn XData dau.
        /// Nền, chữ là màu thật: màu ACI in bằng monochrome.ctb ra đen hết, mất chữ của dòng kết luận.
        static ObjectId TT_VeBang(Database db, Transaction tr, BlockTableRecord ms, BangKq b, Point3d gocTrenTrai, double caoChu,
                                  ObjectId lop, Dictionary<string, string> dau)
        {
            if (b == null) return ObjectId.Null;
            Table t = new Table();
            try { return TT_DungBang(t, db, tr, ms, b, gocTrenTrai, caoChu, lop, dau); }
            catch (System.Exception) { if (t.ObjectId.IsNull) t.Dispose(); throw; } // chưa vào bản vẽ thì không ai trả hộ
        }

        static ObjectId TT_DungBang(Table t, Database db, Transaction tr, BlockTableRecord ms, BangKq b, Point3d gocTrenTrai, double caoChu,
                                    ObjectId lop, Dictionary<string, string> dau)
        {
            if (!(caoChu > 0)) caoChu = 2.5 / Math.Max(1e-9, HeSoMet(db) * 1000); // 2,5 mm in khi người gọi quên cỡ chữ
            int nCot = b.Cot != null ? b.Cot.Length : 0;
            foreach (string[] h in b.Hang) if (h != null && h.Length > nCot) nCot = h.Length;
            if (nCot == 0) nCot = 1;
            int coDau = b.Cot != null && b.Cot.Length > 0 ? 1 : 0;
            int nDong = 1 + coDau + b.Hang.Count;
            ObjectId kieu = DamBaoKieuChu(db, tr);

            t.TableStyle = db.Tablestyle;
            t.Position = gocTrenTrai;
            if (!lop.IsNull) t.LayerId = lop;
            t.ColorIndex = 256; // Table mới lấy màu hiện hành của bản vẽ: đang để đỏ thì cả bảng ra đỏ
            t.SetSize(nDong, nCot);
#pragma warning disable 618 // API thay thế đặt theo từng cạnh của từng ô
            t.HorizontalCellMargin = 0.5 * caoChu; // lề của kiểu bảng là số tuyệt đối (1,5): bản vẽ mm chữ dính vạch ("8,94" nhìn như "3,94"), bản vẽ mét ô phình ra
            t.VerticalCellMargin = 0.2 * caoChu;
#pragma warning restore 618
            if (nCot > 1)
                try { t.MergeCells(CellRange.Create(t, 0, 0, 0, nCot - 1)); } catch (Autodesk.AutoCAD.Runtime.Exception) { } // kiểu bảng gộp sẵn dòng tiêu đề

            int[] doDai = new int[nCot];
            t.Cells[0, 0].TextString = b.Ten ?? "";
            if (coDau == 1)
                for (int c = 0; c < nCot; c++)
                {
                    string s = c < b.Cot.Length ? (b.Cot[c] ?? "") : "";
                    t.Cells[1, c].TextString = s.Replace("\n", "\\P");
                    foreach (string x in s.Split('\n')) doDai[c] = Math.Max(doDai[c], x.Length);
                }
            Color chuDen = Color.FromRgb(0, 0, 0);
            for (int i = 0; i < b.Hang.Count; i++)
            {
                int r = 1 + coDau + i;
                string[] h = b.Hang[i] ?? new string[0];
                MucDat m = i < b.MucHang.Count ? b.MucHang[i] : MucDat.ThongTin;
                Color nen = m == MucDat.CanhBao ? Color.FromRgb(255, 235, 156) : m == MucDat.KhongDat ? Color.FromRgb(255, 199, 206) : null;
                for (int c = 0; c < nCot; c++)
                {
                    string s = c < h.Length ? (h[c] ?? "") : "";
                    t.Cells[r, c].TextString = s.Replace("\n", "\\P");
                    if (h.Length == nCot || c < h.Length - 1) foreach (string x in s.Split('\n')) doDai[c] = Math.Max(doDai[c], x.Length); // ô trải nhiều cột tự xuống dòng
                    if (nen != null) { t.Cells[r, c].BackgroundColor = nen; t.Cells[r, c].ContentColor = chuDen; }
                }
            }
            for (int r = 0; r < nDong; r++)
            {
                t.Rows[r].Height = caoChu * (r == 0 ? 2.4 : 2.0);
                for (int c = 0; c < nCot; c++)
                {
                    t.Cells[r, c].TextStyleId = kieu;
                    t.Cells[r, c].TextHeight = r == 0 ? caoChu * 1.25 : caoChu;
                    t.Cells[r, c].Alignment = r == 0 || b.CanGiua(c, nCot, doDai[c]) ? CellAlignment.MiddleCenter : CellAlignment.MiddleLeft;
                }
            }
            for (int i = 0, tren = 0; i < b.Hang.Count; i++)
            {
                int r0 = 1 + coDau, n = b.Hang[i] == null ? 0 : b.Hang[i].Length;
                if (n > 0 && n < nCot) { t.MergeCells(CellRange.Create(t, r0 + i, n - 1, r0 + i, nCot - 1)); t.Cells[r0 + i, n - 1].Alignment = CellAlignment.MiddleLeft; }
                if (!b.HoSo || n == 0) continue;
                if (b.Hang[i][0] != "") tren = i;
                if (i > tren && (i + 1 == b.Hang.Count || b.Hang[i + 1][0] != "")) t.MergeCells(CellRange.Create(t, r0 + tren, 0, r0 + i, 0));
            }
            int tieuDe = (b.Ten ?? "").Length;
            double tong = 0;
            for (int c = 0; c < nCot; c++)
            {
                t.Columns[c].Width = caoChu * (Math.Min(60, Math.Max(3, doDai[c])) * 0.75 + 2);
                tong += t.Columns[c].Width;
            }
            double canTieuDe = caoChu * 1.25 * (tieuDe * 0.75 + 2);
            if (tong < canTieuDe) t.Columns[nCot - 1].Width += canTieuDe - tong; // tiêu đề dài hơn tổng cột
            t.GenerateLayout();
            ObjectId id = ms.AppendEntity(t);
            tr.AddNewlyCreatedDBObject(t, true);
            if (dau != null && dau.Count > 0) TT_GhiXData(db, tr, t, TT_KemHandle(t, dau));
            return id;
        }

        /// Vẽ các bảng vào ModelSpace, từ trên xuống, cách nhau 5 lần cao chữ, layer lop (màu 7); trả số bảng.
        static int TT_VeCacBang(Database db, Transaction tr, List<BangKq> bang, Point3d gocTrenTrai, double caoChu, string lop, Dictionary<string, string> dau)
        {
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
            ObjectId idLop = TT_DamBaoLayerSoDo(db, tr, lop, 7, LineWeight.ByLineWeightDefault, "Continuous");
            double y = gocTrenTrai.Y;
            foreach (BangKq b in bang)
            {
                Table tb = (Table)tr.GetObject(TT_VeBang(db, tr, ms, b, new Point3d(gocTrenTrai.X, y, gocTrenTrai.Z), caoChu, idLop, dau), OpenMode.ForRead);
                double day = double.NaN;
                try { day = tb.GeometricExtents.MinPoint.Y; } catch (System.Exception) { }
                y = (double.IsNaN(day) ? y - tb.Height : day) - 5 * caoChu;
            }
            return bang.Count;
        }

        /// Mọi lệnh tính vẽ, quét ở model space: đang ở giấy (layout, chưa vào khung nhìn) thì điểm bấm là toạ độ giấy, bảng vẽ ra nằm sai chỗ mà không thấy.
        static void TT_CanModel(Editor ed)
        {
            Database db = ed.Document.Database;
            if (db.CurrentSpaceId != SymbolUtilityServices.GetBlockModelSpaceId(db)) throw new System.Exception("đang ở layout: sang thẻ Model rồi chạy lại lệnh");
        }

        static Matrix3d TT_Ucs(Editor ed, out bool laWorld)
        {
            Matrix3d ucs = ed.CurrentUserCoordinateSystem;
            laWorld = ucs.IsEqualTo(Matrix3d.Identity);
            return ucs;
        }

        /// false = Enter (cả bản vẽ); Esc ⇒ throw. p1, p2 = {min, max} hộp bao WCS của 4 góc (UCS → WCS). UCS khác World ⇒ nhắc đặt UCS World.
        static bool TT_HoiKhung(Editor ed, string loiNhac, out Point3d p1, out Point3d p2)
        {
            p1 = Point3d.Origin; p2 = Point3d.Origin;
            Point3d[] goc;
            if (!TT_HoiKhung(ed, loiNhac, out goc)) return false;
            bool laWorld;
            TT_Ucs(ed, out laWorld);
            if (!laWorld) ed.WriteMessage("\n[TKPCCC] Chú ý: UCS khác World — khung quét lấy hộp bao WCS của 4 góc; nên đặt UCS World (lệnh UCS, W) trước khi quét.");
            p1 = new Point3d(goc.Min(g => g.X), goc.Min(g => g.Y), goc.Min(g => g.Z)); p2 = new Point3d(goc.Max(g => g.X), goc.Max(g => g.Y), goc.Max(g => g.Z));
            return true;
        }

        /// Như trên nhưng trả bốn góc WCS theo thứ tự quanh khung, không nhắc UCS: nơi gọi tự giữ đúng ô xiên.
        static bool TT_HoiKhung(Editor ed, string loiNhac, out Point3d[] goc)
        {
            goc = null;
            TT_CanModel(ed);
            PromptPointOptions o = new PromptPointOptions("\n" + loiNhac);
            o.AllowNone = true;
            PromptPointResult r = ed.GetPoint(o);
            if (r.Status == PromptStatus.None) return false;
            if (r.Status != PromptStatus.OK) throw new System.Exception("đã huỷ, bản vẽ không đổi");
            PromptCornerOptions oc = new PromptCornerOptions("\nGóc đối diện: ", r.Value);
            PromptPointResult r2 = ed.GetCorner(oc);
            if (r2.Status != PromptStatus.OK) throw new System.Exception("đã huỷ, bản vẽ không đổi");
            bool laWorld;
            Matrix3d ucs = TT_Ucs(ed, out laWorld);
            Point3d a = r.Value, b = r2.Value;
            goc = new[] { a, new Point3d(b.X, a.Y, a.Z), new Point3d(b.X, b.Y, a.Z), new Point3d(a.X, b.Y, a.Z) }.Select(g => g.TransformBy(ucs)).ToArray();
            return true;
        }

        /// Điểm (UCS → WCS). choEnter: Enter ⇒ daEnter = true, trả gốc WCS; Esc ⇒ throw.
        static Point3d TT_HoiDiem(Editor ed, string loiNhac, bool choEnter, out bool daEnter)
        {
            daEnter = false;
            TT_CanModel(ed);
            PromptPointOptions o = new PromptPointOptions("\n" + loiNhac);
            o.AllowNone = choEnter;
            PromptPointResult r = ed.GetPoint(o);
            if (r.Status == PromptStatus.None && choEnter) { daEnter = true; return Point3d.Origin; }
            if (r.Status != PromptStatus.OK) throw new System.Exception("đã huỷ, bản vẽ không đổi");
            bool laWorld;
            return r.Value.TransformBy(TT_Ucs(ed, out laWorld));
        }

        /// Hỏi số kiểu VN theo donVi (GetString → SoVn.DocO). Enter ⇒ macDinh (batBuoc mà macDinh NaN ⇒ hỏi lại). Không đọc được / ngoài [min, max]
        /// (có ít nhất một cận) ⇒ in lý do như ThamSo.NgoaiMien rồi hỏi lại. Esc ⇒ throw. Hỏi lại tối đa 10 lần (kịch bản .scr sai không quay vòng mãi).
        static double TT_HoiSo(Editor ed, string loiNhac, string donVi, double macDinh, bool batBuoc, double min, double max)
        {
            for (int lan = 0; lan < 10; lan++)
            {
                PromptStringOptions o = new PromptStringOptions("\n" + loiNhac);
                o.AllowSpaces = false;
                PromptResult r = ed.GetString(o);
                if (r.Status != PromptStatus.OK) throw new System.Exception("đã huỷ, bản vẽ không đổi");
                string s = (r.StringResult ?? "").Trim();
                if (s.Length == 0)
                {
                    if (batBuoc && double.IsNaN(macDinh)) { ed.WriteMessage("\n[TKPCCC] Bắt buộc nhập một số (kiểu VN: \"3,5\")."); continue; }
                    return macDinh;
                }
                ThamSo ts = new ThamSo();
                ts.Ten = "Giá trị"; ts.DonVi = donVi; ts.GiaTri = s; ts.Min = min; ts.Max = max;
                string nm = ts.NgoaiMien();
                if (nm.Length > 0) { ed.WriteMessage("\n[TKPCCC] " + nm + ". Nhập lại (kiểu VN, vd \"3,5\" hoặc \"1.200\")."); continue; }
                return ts.So();
            }
            throw new System.Exception("nhập sai số quá 10 lần, dừng lệnh (bản vẽ không đổi)");
        }

        /// GetKeywords, AllowNone ⇒ macDinh. Từ khoá chỉ viết hoa chữ ĐẦU, chữ đầu khác nhau trong một dấu nhắc (Tudong/Dagiac/Chon, Co/Khong).
        static string TT_HoiTu(Editor ed, string loiNhac, string[] tuKhoa, string macDinh)
        {
            PromptKeywordOptions o = new PromptKeywordOptions("\n" + loiNhac);
            foreach (string k in tuKhoa) o.Keywords.Add(k);
            o.AllowNone = true;
            if (!string.IsNullOrEmpty(macDinh) && Array.IndexOf(tuKhoa, macDinh) >= 0) o.Keywords.Default = macDinh;
            PromptResult r = ed.GetKeywords(o);
            if (r.Status == PromptStatus.None) return macDinh;
            if (r.Status != PromptStatus.OK) throw new System.Exception("đã huỷ, bản vẽ không đổi");
            return string.IsNullOrEmpty(r.StringResult) ? macDinh : r.StringResult;
        }

        /// Mở cửa sổ Tính toán PCCC (TKPCCC.UI.dll) bằng phản chiếu: không có UI.dll đã nạp (accoreconsole) ⇒ false.
        static bool TT_MoUi(string maHangMuc) { return TT_GoiUi("TKPCCC.TinhToan.CuaSoTinhToan", "Mo", maHangMuc, "cửa sổ Tính toán PCCC"); }

        static bool TT_GoiUi(string kieu, string ham, string thamSo, string tenHien)
        {
            foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (a.GetName().Name != "TKPCCC.UI") continue;
                Type t = a.GetType(kieu, false);
                if (t == null) return false;
                MethodInfo m = t.GetMethod(ham, BindingFlags.Public | BindingFlags.Static, null, new Type[] { typeof(string) }, null);
                if (m == null) return false;
                try { m.Invoke(null, new object[] { thamSo }); return true; }
                catch (TargetInvocationException ex)
                {
                    System.Exception g = ex.InnerException ?? ex;
                    try
                    {
                        var doc = AcApp.DocumentManager.MdiActiveDocument;
                        if (doc != null) doc.Editor.WriteMessage("\n[TKPCCC] Không mở được " + tenHien + ": " + g.Message);
                    }
                    catch (System.Exception) { }
                    return false;
                }
            }
            return false;
        }

        /// <thư mục DWG>\TKPCCC_TinhToan (tạo nếu chưa có); DWG chưa lưu / thư mục không ghi được ⇒ %TEMP%\TKPCCC_TinhToan.
        static string TT_ThuMucKetQua(Database db)
        {
            string tam = Path.Combine(Path.GetTempPath(), "TKPCCC_TinhToan");
            string f = null;
            try { f = db.Filename; } catch (System.Exception) { }
            if (!string.IsNullOrEmpty(f) && f.EndsWith(".dwg", StringComparison.OrdinalIgnoreCase) && File.Exists(f))
            {
                try
                {
                    string d = Path.Combine(Path.GetDirectoryName(f), "TKPCCC_TinhToan");
                    Directory.CreateDirectory(d);
                    return d;
                }
                catch (System.Exception) { } // thư mục bản vẽ chỉ đọc
            }
            Directory.CreateDirectory(tam);
            return tam;
        }

        /// Việc của một lệnh mở từ trang: dừng giữa chừng thì đưa lý do cho trang (tin), vì người bấm nút trên trang không nhìn dòng lệnh.
        static Action TT_Boc(Action viec, Action<string> tin)
        {
            return delegate
            {
                tin("");
                try { viec(); }
                catch (System.Exception ex) { tin("Lệnh vừa rồi chưa chạy xong, số liệu giữ nguyên: " + ex.Message.TrimEnd('.') + "."); throw; }
            };
        }

        const int TT_IN_MAX = 2000;                                     // ký tự mỗi dòng: dòng dài quá khoảng 4.000 ký tự thì accoreconsole ngừng ghi ra từ đó, lệnh vẫn chạy xong mà nhìn như treo. Dòng nối tiếp mở đầu bằng [TKPCCC_TT+]

        static void TT_In(Editor ed, string viec, string noiDung)
        {
            if (ed == null) return;
            string s = "\n[TKPCCC_TT] " + viec + " " + noiDung;
            for (int i = 0, n; i < s.Length; i += n)
            {
                n = Math.Min(TT_IN_MAX, s.Length - i);
                while (n > 1 && s[i + n - 1] == ' ') n--;               // console bỏ dấu cách cuối dòng
                ed.WriteMessage((i > 0 ? "\n[TKPCCC_TT+] " : "") + s.Substring(i, n));
            }
        }
    }
}
