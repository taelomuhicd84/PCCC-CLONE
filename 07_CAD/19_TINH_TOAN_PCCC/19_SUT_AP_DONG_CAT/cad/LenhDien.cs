// Lệnh CAD phép tính 19: PCCC_TT_DIEN (đọc chữ, nét của sơ đồ một sợi ⇒ phiên; không có UI ⇒ tính luôn, in KQ + HTML), PCCC_TT_DIEN_L (đo chiều dài cáp của một lộ
// trên mặt bằng), PCCC_TT_DIEN_BANG (vẽ bảng tính, VeBangDien.cs). C# 5.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.Dien;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        [CommandMethod("PCCC_TT_DIEN")]
        public void TT_LenhDien() { Chay(TT_Dien); }

        static void TT_Dien()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            PromptSelectionOptions so = new PromptSelectionOptions();
            so.MessageForAdding = "\nChọn vùng sơ đồ nguyên lý điện (sơ đồ một sợi) <Enter = cả model space>: ";
            PromptSelectionResult sr = ed.GetSelection(so);
            if (sr.Status == PromptStatus.Cancel) return;
            if (sr.Status != PromptStatus.OK) ed.WriteMessage("\n[TKPCCC] Không chọn đối tượng nào: đọc cả model space.");
            TT_DocDien d = new TT_DocDien(); d.Kiem = KiemEsc;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                IEnumerable<ObjectId> ids = sr.Status == PromptStatus.OK ? (IEnumerable<ObjectId>)sr.Value.GetObjectIds()
                    : ((BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead)).Cast<ObjectId>().ToList();
                d.Doc(db, tr, ids);
                tr.Commit();
            }
            if (d.QuaSau > 0) ed.WriteMessage("\n[TKPCCC] Chú ý: " + d.QuaSau + " block lồng sâu hơn " + TT_DocDien.SAU + " tầng chưa được đọc.");
            if (d.BoQua > 0) ed.WriteMessage("\n[TKPCCC] Chú ý: " + d.BoQua + " đối tượng MLINE không đọc được: EXPLODE rồi quét lại nếu là dây dẫn.");
            int dem = 0;
            KqDocSoDo q = DocSoDoDien.Doc(d.Chu, d.Net, delegate { if (++dem % 100 == 0) KiemEsc(); });
            if (d.MoHo.Count > 0) q.LuuY.Add("Chữ đặt font mã cũ nhưng không chắc gõ bằng mã nào, xem lại: " + string.Join(", ", d.MoHo.Distinct().Take(12).ToArray()) + (d.MoHo.Distinct().Count() > 12 ? "..." : "") + ".");
            if (q.Lo.Count == 0)
            {
                foreach (string s in q.LuuY) ed.WriteMessage("\n[TKPCCC] " + s);
                ed.WriteMessage("\n[TKPCCC] Không đọc ra lộ điện nào, số liệu giữ nguyên: " + (d.Chu.Count == 0 ? "vùng chọn không có chữ (chữ đã phá thành nét, là ảnh, hoặc nằm trên layer tắt, đóng băng)."
                    : "vùng chọn có " + d.Chu.Count + " chữ, " + d.Net.Count + " nét nhưng không thấy lộ nào có công suất (kW), aptomat hoặc cáp. Chọn đúng vùng sơ đồ một sợi, hoặc gõ tay từng lộ trong cửa sổ."));
                return;
            }
            // bản vẽ đã lưu tên khác: đổi tên phiên trước, không thì DatQuet coi là bản vẽ khác và bỏ hết số gõ tay
            if (!TT_DienCungBanVe(doc) && (PhienDien.Lo.Exists(delegate(LoDien l) { return l.ThemTay || l.Tay.Count > 0; }) || PhienDien.Ts.Exists(delegate(ThamSo t) { return t.Nguon == NguonSo.Nhap; }))
                && TT_HoiTu(ed, "Bảng lộ đang giữ số gõ tay, chiều dài đã đo của " + System.IO.Path.GetFileName(PhienDien.BanVe) + ". Bỏ hết để lấy " + q.Lo.Count + " lộ của bản vẽ này", new[] { "Giu", "Bo" }, "Giu") != "Bo")
            { ed.WriteMessage("\n[TKPCCC] Giữ nguyên bảng lộ cũ, không lấy số liệu của bản vẽ này. Đo chiều dài thì dùng PCCC_TT_DIEN_L."); return; }
            PhienDien.DatQuet(doc.Name, q);
            PhienDien.ThuMucKq = TT_ThuMucKetQua(db);
            PhienDien.DauBanVe = Guid.NewGuid().ToString("N");
            doc.UserData[TT_DAU_DIEN] = PhienDien.DauBanVe;
            foreach (string s in PhienDien.LuuY) ed.WriteMessage("\n[TKPCCC] " + s);
            KqDien kq = PhienDien.Tinh();
            TT_In(ed, "DIEN", "lo=" + q.Lo.Count + " kva=" + (double.IsNaN(q.SBa) ? "-" : q.SBa.ToString(CultureInfo.InvariantCulture)) + " thieu=" + kq.Thieu.Count + " loi=" + kq.Loi.Count + " luuy=" + PhienDien.LuuY.Count + " chu=" + d.Chu.Count + " net=" + d.Net.Count);
            if (TT_MoUi("19")) return;
            // không có UI (accoreconsole): một dòng dài quá khoảng 4.000 ký tự làm console nuốt mọi dòng sau, nên chia khúc; bộ thử ghép lại
            string js = PhienDien.KqJson(kq);
            for (int i = 0; i < js.Length; i += 3000) TT_In(ed, "DIEN_KQ", js.Substring(i, Math.Min(3000, js.Length - i)));
            if (TT_DuSoDien(ed, kq)) TT_In(ed, "HTML", PhienDien.GhiThuyetMinh(kq, PhienDien.ThuMucKq));
        }

        const string TT_DAU_DIEN = "TKPCCC_TT_DIEN"; // khoá trong Document.UserData

        /// Số liệu điện đang giữ dùng được cho doc: chưa quét lần nào (toàn số gõ tay), hoặc quét từ chính bản vẽ đó (đã lưu tên khác: tên của phiên đổi theo).
        public static bool TT_DienCungBanVe(Document doc)
        {
            if (PhienDien.BanVe.Length == 0) return true;
            if (!TT_CungBanVe(doc, TT_DAU_DIEN, PhienDien.DauBanVe, PhienDien.BanVe)) return false;
            if (PhienDien.KhacBanVe(doc.Name)) { PhienDien.BanVe = doc.Name; PhienDien.ThuMucKq = TT_ThuMucKetQua(doc.Database); }
            return true;
        }

        /// false: bảng lộ trống, sai hoặc thiếu số, đã in lý do.
        static bool TT_DuSoDien(Editor ed, KqDien kq)
        {
            foreach (string l in kq.Loi) ed.WriteMessage("\n[TKPCCC] Chưa tính được: " + l);
            if (kq.Loi.Count > 0) return false;
            if (kq.Lo.Count == 0) { ed.WriteMessage("\n[TKPCCC] Chưa có lộ điện nào: quét sơ đồ bằng PCCC_TT_DIEN hoặc gõ trong cửa sổ PCCC_TINHTOAN."); return false; }
            if (kq.Thieu.Count > 0) ed.WriteMessage("\n[TKPCCC] Còn thiếu số liệu: " + string.Join("; ", kq.Thieu.ToArray()) + ".");
            return kq.Thieu.Count == 0;
        }

        // ---------- đo chiều dài ----------

        [CommandMethod("PCCC_TT_DIEN_L")]
        public void TT_LenhDienL() { Chay(TT_DienL); }

        /// Tuyến cáp thường nằm ở file mặt bằng, khác file sơ đồ: không so bản vẽ với phiên.
        static void TT_DienL()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            string dang = PhienDien.LoDangDo; PhienDien.LoDangDo = ""; // chỉ dùng cho lần đo này: gõ lại lệnh thì phải hỏi tên lộ
            TT_CanModel(ed);
            if (PhienDien.Lo.Count == 0) { ed.WriteMessage("\n[TKPCCC] Chưa có lộ điện nào: quét sơ đồ bằng PCCC_TT_DIEN hoặc gõ trong cửa sổ PCCC_TINHTOAN."); return; }
            LoDien lo = TT_TimLo(dang);
            if (lo == null)
            {
                PromptStringOptions o = new PromptStringOptions("\nTên lộ cần đo (cột Đến): ");
                o.AllowSpaces = true;
                PromptResult r = ed.GetString(o);
                if (r.Status != PromptStatus.OK) return;
                lo = TT_TimLo(r.StringResult);
                if (lo == null)
                {
                    ed.WriteMessage("\n[TKPCCC] Không có lộ \"" + r.StringResult + "\". Các lộ đang có: " + string.Join(", ", PhienDien.Lo.Select(l => l["DEN"]).Where(s => s.Length > 0).ToArray()) + ".");
                    return;
                }
            }
            string den = lo["DEN"], cu = lo["L"];
            ThamSo tCong = PhienDien.Tim(PhienDien.DamBaoThamSo(), "DN_L_CONG");
            string loi = tCong.NgoaiMien();
            if (loi.Length > 0) { ed.WriteMessage("\n[TKPCCC] Chưa đo, chiều dài lộ " + den + " giữ nguyên. Sửa ô " + loi + "."); return; }
            double them = tCong.So();
            ed.WriteMessage("\n[TKPCCC] Đang đo lộ " + den + (lo["TEN"].Length > 0 ? " (" + lo["TEN"] + ")" : "") + ", chiều dài đang ghi: " + (cu.Length > 0 ? cu + " m" : "chưa có") + ".");
            PromptSelectionOptions so = new PromptSelectionOptions();
            so.MessageForAdding = "\nChọn tuyến cáp của lộ " + den + " (line, polyline, arc, spline): ";
            PromptSelectionResult sr = ed.GetSelection(so, new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "LINE,LWPOLYLINE,POLYLINE,ARC,SPLINE") }));
            if (sr.Status != PromptStatus.OK) { ed.WriteMessage("\n[TKPCCC] Không chọn tuyến nào: chiều dài lộ " + den + " giữ nguyên."); return; }
            KiemDonVi(doc);
            double dai = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in sr.Value.GetObjectIds())
                {
                    Curve c = (Curve)tr.GetObject(id, OpenMode.ForRead);
                    try { dai += c.GetDistanceAtParameter(c.EndParam) - c.GetDistanceAtParameter(c.StartParam); }
                    catch (Autodesk.AutoCAD.Runtime.Exception) { } // đường suy biến, dài 0
                }
                tr.Commit();
            }
            double met = dai * HeSoMet(db) + (double.IsNaN(them) ? 0 : them);
            if (!(dai > 0)) { ed.WriteMessage("\n[TKPCCC] Tuyến đã chọn dài 0 m: chiều dài lộ " + den + " giữ nguyên."); return; }
            string moTa = SoVn.VietGon(met, 2) + " m" + (them > 0 ? " (đã cộng " + SoVn.VietGon(them, 2) + " m đoạn đứng, đấu nối)" : "");
            bool cong = cu.Length > 0 && TT_HoiTu(ed, "Vừa đo " + moTa + ", lộ " + den + " đang ghi " + cu + " m", new[] { "Thay", "Cong" }, "Thay") == "Cong";
            if (!PhienDien.DatChieuDai(den, met, cong)) { ed.WriteMessage("\n[TKPCCC] Lỗi: chưa ghi chiều dài, " + (TT_TimLo(den) == null ? "bảng không còn lộ " + den : "ô L của lộ " + den + " đang ghi \"" + cu + "\", không đọc ra số: sửa ô đó hoặc đo lại rồi chọn Thay") + "."); return; }
            ed.WriteMessage("\n[TKPCCC] Lộ " + den + ": chiều dài " + (cu.Length > 0 ? cu + " m" : "(trống)") + " → " + lo["L"] + " m; vừa đo " + sr.Value.Count + " đường, " + moTa + (cong ? ", cộng thêm." : "."));
            TT_In(ed, "DIEN_L", "lo=" + den + " m=" + lo["L"]);
            TT_MoUi("19");
        }

        static LoDien TT_TimLo(string den)
        {
            string k = BangDien.KhoaTen(den);
            return k.Length == 0 ? null : PhienDien.Lo.Find(delegate(LoDien l) { return BangDien.KhoaTen(l["DEN"]) == k; });
        }

        // ---------- bảng ----------

        [CommandMethod("PCCC_TT_DIEN_BANG")]
        public void TT_LenhDienBang() { Chay(TT_DienBang); }

        static void TT_DienBang()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            if (!TT_DienCungBanVe(doc))
            { ed.WriteMessage("\n[TKPCCC] Lỗi: bảng lộ quét từ bản vẽ khác (" + PhienDien.BanVe + "): sang bản vẽ đó rồi vẽ bảng, hoặc quét lại ở đây bằng PCCC_TT_DIEN."); return; }
            KqDien kq = PhienDien.Tinh();
            if (!TT_DuSoDien(ed, kq)) return;
            bool enter;
            Point3d goc = TT_HoiDiem(ed, "Điểm chèn bảng (góc trên trái): ", false, out enter);
            KiemDonVi(doc);
            double cao = 0.25 / HeSoMet(db); // chữ in 2,5 mm ở tỉ lệ 1/100, như PCCC_BANG
            cao = TT_HoiSo(ed, "Chiều cao chữ (đơn vị bản vẽ) <" + SoVn.VietGon(cao, 6) + ">: ", "", cao, false, 1e-6, double.NaN);
            BangDn b = XuatDien.Bang(kq);
            Dictionary<string, string> dau = new Dictionary<string, string>();
            dau["dien"] = "bang";
            int xoa;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                xoa = TT_XoaTheoDau(db, tr, "dien", "bang");
                TT_VeBangDien(db, tr, b, goc, cao, dau);
                tr.Commit();
            }
            TT_In(ed, "DIEN_BANG", "bang=1 xoa=" + xoa + " lo=" + kq.Lo.Count + " cot=" + b.Rong.Length);
        }
    }

    /// Chữ và nét thẳng của sơ đồ: chữ rời, MText, thuộc tính, cả trong block lồng, đã đổi về toạ độ bản vẽ và chữ Unicode. Bỏ thứ không hiện (layer tắt, đóng băng, trạng thái ẩn của block động).
    class TT_DocDien
    {
        public const int SAU = 5; // số tầng block lồng được đọc
        public readonly List<ChuBv> Chu = new List<ChuBv>();
        public readonly List<NetBv> Net = new List<NetBv>();
        public int QuaSau, BoQua;
        public readonly List<string> MoHo = new List<string>(); // chữ không chắc bảng mã (ChuVn.VeUnicode)
        public Action Kiem; int dem; // Kiem: ném lỗi khi người dùng nhấn Esc
        Transaction tr; ObjectId lop0;
        readonly Dictionary<ObjectId, string> font = new Dictionary<ObjectId, string>();
        readonly Dictionary<ObjectId, LayerTableRecord> lop = new Dictionary<ObjectId, LayerTableRecord>();

        public void Doc(Database db, Transaction t, IEnumerable<ObjectId> ids)
        {
            tr = t; lop0 = db.LayerZero;
            Duyet(ids, Matrix3d.Identity, 0, ObjectId.Null);
        }

        void Duyet(System.Collections.IEnumerable ids, Matrix3d m, int sau, ObjectId lopCha)
        {
            foreach (ObjectId id in ids)
            {
                if (++dem % 500 == 0) Kiem();
                Entity e = tr.GetObject(id, OpenMode.ForRead, false) as Entity;
                if (e == null || !e.Visible) continue;
                ObjectId idLop = e.LayerId == lop0 && !lopCha.IsNull ? lopCha : e.LayerId; // layer 0 trong block theo layer của block
                LayerTableRecord l;
                if (!lop.TryGetValue(idLop, out l)) lop[idLop] = l = (LayerTableRecord)tr.GetObject(idLop, OpenMode.ForRead);
                if (l.IsFrozen) continue;
                BlockReference br = e as BlockReference;
                if (br != null)
                {
                    if (br is Table) continue; // bảng tính, bảng thống kê không phải sơ đồ
                    Duyet(br.AttributeCollection, m, sau, idLop);
                    if (sau == SAU) { QuaSau++; continue; }
                    Duyet((BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead), m * br.BlockTransform, sau + 1, idLop); // block trên layer TẮT vẫn hiện phần ở layer khác
                    continue;
                }
                if (l.IsOff) continue;
                Line n = e as Line; MText mt = e as MText; DBText dt = e as DBText; MLeader ml = e as MLeader;
                if (n != null) ThemNet(n.StartPoint, n.EndPoint, m);
                else if (e is Polyline || e is Polyline2d || e is Polyline3d) DocDa((Curve)e, m);
                else if (e is Mline) BoQua++;
                else if (ml != null) { if (ml.ContentType == ContentType.MTextContent) using (MText x = ml.MText) DocMText(x, m); }
                else if (mt != null) DocMText(mt, m);
                else if (dt != null)
                {
                    AttributeDefinition ad = e as AttributeDefinition; AttributeReference ar = e as AttributeReference;
                    if ((ad != null && (sau == 0 || !ad.Constant || ad.Invisible)) || (ar != null && ar.Invisible)) continue;
                    if (ar != null && ar.IsMTextAttribute) using (MText x = ar.MTextAttribute) DocMText(x, m);
                    else DocDong(dt, m);
                }
            }
        }

        /// Các cạnh thẳng của polyline mới, cũ: đỉnh ứng với tham số nguyên, điểm giữa cạnh cong không nằm trên dây cung.
        void DocDa(Curve c, Matrix3d m)
        {
            try
            {
                for (double t = c.StartParam; t + 1 <= c.EndParam + 1e-9; t++)
                {
                    Point3d a = c.GetPointAtParameter(t), b = c.GetPointAtParameter(Math.Min(t + 1, c.EndParam)), g = c.GetPointAtParameter(t + 0.5);
                    if (g.DistanceTo(a + (b - a) / 2) <= 1e-3 * a.DistanceTo(b)) ThemNet(a, b, m);
                }
            }
            catch (Autodesk.AutoCAD.Runtime.Exception) { } // đường suy biến
        }

        void ThemNet(Point3d a, Point3d b, Matrix3d m)
        {
            a = a.TransformBy(m); b = b.TransformBy(m);
            NetBv n = new NetBv(); n.X1 = a.X; n.Y1 = a.Y; n.X2 = b.X; n.Y2 = b.Y;
            Net.Add(n);
        }

        /// goc: góc dưới trái của chữ; u, v: cạnh dài và cạnh cao của khung chữ.
        void ThemChu(string s, Point3d goc, Vector3d u, Vector3d v, Matrix3d m)
        {
            if (s.Trim().Length == 0) return;
            Point3d tam = (goc + u / 2 + v / 2).TransformBy(m);
            u = u.TransformBy(m); v = v.TransformBy(m);
            double dai = Math.Sqrt(u.X * u.X + u.Y * u.Y), tich = u.X * v.Y - u.Y * v.X;
            if (!(dai > 0) || tich == 0) return;
            if (tich < 0) u = -u; // block lật gương: giữ dòng trên ở trên
            ChuBv c = new ChuBv();
            c.Chu = s.Trim(); c.X = tam.X; c.Y = tam.Y; c.Dai = dai; c.Cao = Math.Abs(tich) / dai;
            c.Goc = (Math.Atan2(u.Y, u.X) * 180 / Math.PI + 360) % 360;
            Chu.Add(c);
        }

        void DocDong(DBText t, Matrix3d m)
        {
            string f;
            if (!font.TryGetValue(t.TextStyleId, out f))
            {
                TextStyleTableRecord s = (TextStyleTableRecord)tr.GetObject(t.TextStyleId, OpenMode.ForRead);
                font[t.TextStyleId] = f = string.IsNullOrEmpty(s.Font.TypeFace) ? s.FileName : s.Font.TypeFace;
            }
            Vector3d u = Vector3d.XAxis.RotateBy(t.Rotation, Vector3d.ZAxis).TransformBy(Matrix3d.PlaneToWorld(t.Normal)), v = t.Normal.CrossProduct(u);
            double x0, x1;
            try // đo khung của bản chép đã quay về nằm ngang
            {
                using (Entity ngang = t.GetTransformedCopy(Matrix3d.AlignCoordinateSystem(t.Position, u, v, t.Normal, Point3d.Origin, Vector3d.XAxis, Vector3d.YAxis, Vector3d.ZAxis)))
                { Extents3d h = ngang.GeometricExtents; x0 = h.MinPoint.X; x1 = h.MaxPoint.X; }
            }
            catch (Autodesk.AutoCAD.Runtime.Exception) { return; } // chữ rỗng không có khung
            ThemChu(ChuVn.VeUnicode(t.TextString, f, MoHo), t.Position + u * x0, u * (x1 - x0), v * t.Height, m);
        }

        /// Mỗi dòng của MText thành một chữ: các mảnh (đổi font giữa dòng) đổi mã theo font của mảnh rồi mới ghép.
        void DocMText(MText t, Matrix3d m)
        {
            Vector3d u = t.Direction.GetNormal(), v = t.Normal.CrossProduct(u);
            StringBuilder s = new StringBuilder();
            double x0 = 0, x1 = 0, y0 = 0, y1 = 0; // khung của dòng đang ghép, theo u, v từ điểm chèn
            Action ghi = delegate { ThemChu(s.ToString(), t.Location + u * x0 + v * y0, u * (x1 - x0), v * (y1 - y0), m); s.Length = 0; };
            t.ExplodeFragments(delegate(MTextFragment f, object o)
            {
                Vector3d d = f.Location - t.Location;
                double x = d.DotProduct(u), y = d.DotProduct(v), cao = f.CapsHeight, dai = f.Extents.X;
                string chu = ChuVn.VeUnicode(f.Text, string.IsNullOrEmpty(f.TrueTypeFont) ? f.ShxFont : f.TrueTypeFont, MoHo);
                bool cungDong = s.Length > 0 && y < y1 && y + cao > y0 && x > x1 - cao && x < x1 + 3 * cao; // số mũ lệch cao vẫn cùng dòng; cách xa hơn là cột khác
                if (cungDong)
                {
                    if (x - x1 > 0.25 * cao) s.Append(' ');
                    x1 = Math.Max(x1, x + dai);
                }
                else { ghi(); x0 = x; x1 = x + dai; y0 = y; y1 = y + cao; }
                s.Append(chu);
                return MTextFragmentCallbackStatus.Continue;
            });
            ghi();
        }
    }
}
