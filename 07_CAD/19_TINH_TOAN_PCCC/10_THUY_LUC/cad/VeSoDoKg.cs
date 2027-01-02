// PCCC_TT_SODOKG: sơ đồ không gian (hình phẳng SoDoKg) vẽ thẳng entity lên ModelSpace tại điểm người dùng chọn + bốn bảng hồ sơ TrinhBayTl.BANG_HO_SO
// (mục 5.4 KE_HOACH_THUY_LUC). Không vẽ 3D thật, không đổi view. Ký hiệu là block PCCC_SD_* trên layer PCCC_TT_SD_*, mang XData sodo ⇒ không bị quét ống hay thống kê thiết bị.
using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.ApplicationServices;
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
        [CommandMethod("PCCC_TT_SODOKG")]
        public void TT_LenhSoDo() { TT_ChayTl("PCCC_TT_SODOKG", TT_SoDo); }

        static void TT_SoDo()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            if (!TT_KiemPhien(doc)) return;
            if (PhienThuyLuc.Mang == null || PhienThuyLuc.Mang.Doan.Count == 0) { TT_BaoTl(doc.Editor, "Lỗi: mạng ống trống — không có gì để vẽ (kiểm layer ống / khung tầng rồi quét lại)."); return; }
            if (PhienThuyLuc.KetQua == null || PhienThuyLuc.KetQua.Loi.Count > 0) TT_BaoTl(doc.Editor, "Cảnh báo: chưa có kết quả tính hợp lệ — vẽ CHỈ MẠNG (không tên nút, không khu vực tính toán, không bảng).");
            bool enter;
            TT_VeSoDoKg(doc, TT_HoiDiem(doc.Editor, "Điểm đặt sơ đồ (góc dưới trái): ", false, out enter));
        }

        /// Tên phương án ghi vào XData "pa" của hình sắp vẽ.
        static string TT_PaSoDo() { KetQuaMang kq = PhienThuyLuc.KetQua; return kq != null && kq.Loi.Count == 0 && !string.IsNullOrEmpty(kq.Ten) ? kq.Ten : "chinh"; }

        /// Vẽ (vẽ lại) sơ đồ không gian + bảng số của phiên, góc dưới trái tại goc. Trả số đối tượng.
        static int TT_VeSoDoKg(Document doc, Point3d goc)
        {
            Editor ed = doc.Editor; Database db = doc.Database;
            KetQuaMang kq = PhienThuyLuc.KetQua;
            bool coKq = kq != null && kq.Loi.Count == 0;
            PhepChieu pc = PhienThuyLuc.PhepChieuSoDo();
            double dz = PhienThuyLuc.DzTang(pc);
            string pa = TT_PaSoDo();
            Dictionary<string, string> dau = new Dictionary<string, string>();
            dau["sodo"] = "thuyluc"; dau["pa"] = pa;
            KiemDonVi(doc); // trước mọi phép đổi m -> đơn vị bản vẽ (Lenh.cs)
            double heSo = HeSoMet(db);
            // cao chữ = cao in × mẫu số tỉ lệ (đơn vị bản vẽ)
            double caoChu = PhienThuyLuc.CaoChuSoDo() / heSo;

            TT_NapMau();
            if (PhienThuyLuc.Mang != null && PhienThuyLuc.DuLieu != null) PhienThuyLuc.Mang.VanBaoDong = PhienThuyLuc.DuLieu.UngVienNguon.FindAll(p => p.Length < 4 || p[3] == 0);
            if (PhienThuyLuc.Mang != null && PhienThuyLuc.DuLieu != null) PhienThuyLuc.Mang.VanMb = PhienThuyLuc.DuLieu.VanMb;
            HinhPhang hinh = SoDoKg.Dung(PhienThuyLuc.Mang, coKq ? kq : null, PhienThuyLuc.DauVao, pc, dz, caoChu * heSo, PhienThuyLuc.SoDoGhiKq(), PhienThuyLuc.SoDoCaoDo());
            TT_ChepMau(db, hinh);
            HinhPhang matBang = TT_HinhMatBang(db, caoChu * heSo); if (matBang != null) TT_ChepMau(db, matBang);

            int ve, xoa, soBang = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                TT_DamBaoApp(db, tr);
                xoa = TT_XoaTheoDau(db, tr, "pa", pa);
                Extents3d hop;
                ve = TT_VeHinhPhang(db, tr, hinh, goc, caoChu, dau, out hop);
                TT_KhoanhMatBang(db, tr, matBang, caoChu); // KhoanhMb.cs; không tính vào ve của sơ đồ
                if (coKq && kq.So != null)
                {
                    List<BangKq> bang = new List<BangKq>();
                    foreach (string t in TrinhBayTl.BANG_HO_SO)
                    {
                        BangKq b = kq.So.Bang.Find(delegate(BangKq bb) { return bb.Ten == t; });
                        if (b != null) bang.Add(b);
                    }
                    soBang = TT_VeCacBang(db, tr, bang, new Point3d(hop.MaxPoint.X + 10 * caoChu, hop.MaxPoint.Y, 0), caoChu, "PCCC_TT_SD_BANG", dau);
                }
                tr.Commit();
            }
            int nut = 0, doan = 0;
            foreach (NutMang n in PhienThuyLuc.Mang.Nut) if (n.Nhan != "") nut++;
            if (coKq) { HashSet<int> d = new HashSet<int>(); foreach (KqDoan k in kq.Doan) if (k.Doan >= 0) d.Add(k.Doan); doan = d.Count; }
            TT_In(ed, "SODO", "ve=" + (ve + soBang) + " xoa=" + xoa + " nut=" + nut + " doan=" + doan + " bang=" + soBang + " pa=" + pa);
            PhienThuyLuc.XongLenh("Đã vẽ sơ đồ không gian" + (soBang > 0 ? " và " + soBang + " bảng" : "") + (xoa > 0 ? ", thay hình vẽ lần trước." : "."));
            return ve + soBang;
        }

        /// Hình phẳng (m) ⇒ Line / Polyline / Solid / BlockReference / DBText. Hộp bao hình (kể cả chữ) có góc dưới trái tại goc. caoChu (đơn vị bản vẽ): chỉ để gạch nét đứt in đúng cỡ.
        /// neo (m, toạ độ của hình): điểm của hình rơi đúng goc, thay cho góc hộp bao. quay: quay cả hình quanh goc (radian). Trả số entity; hop = hộp bao trước khi quay.
        static int TT_VeHinhPhang(Database db, Transaction tr, HinhPhang hinh, Point3d goc, double caoChu, Dictionary<string, string> dau, out Extents3d hop, double[] neo = null, double quay = 0)
        {
            double tl = 1.0 / HeSoMet(db);
            ObjectId kieu = DamBaoKieuChu(db, tr);
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
            foreach (KeyValuePair<string, LopPhang> p in hinh.Lop)
                TT_DamBaoLayerSoDo(db, tr, p.Key, p.Value.Mau, p.Value.Net > 0 ? (LineWeight)p.Value.Net : LineWeight.ByLineWeightDefault, p.Value.Dut ? "DASHED" : "Continuous");
            double caoIn = PhienThuyLuc.SoThamSo("TL_SD_CAO_CHU", 2.5);
            // DASHED (12,7 mm) quá thưa so với chữ: một phần tư; bù LTSCALE
            double tlNet = 0.25 * caoChu / (caoIn > 0 ? caoIn : 2.5) / Math.Max(1e-9, db.Ltscale);
            LinetypeTable blt = (LinetypeTable)tr.GetObject(db.LinetypeTableId, OpenMode.ForRead);
            if (blt.Has("DASHED")) { double dai = ((LinetypeTableRecord)tr.GetObject(blt["DASHED"], OpenMode.ForRead)).PatternLength; if (dai > 0) tlNet *= 19.05 / dai; } // bản vẽ có sẵn DASHED theo inch (0,75): không bù thì in ra thành nét liền

            List<Entity> ds = new List<Entity>();
            foreach (NetPhang n in hinh.Net)
                foreach (Entity e in TT_NetHinh(n, tl))
                {
                    TT_ByLayer(e, n.Lop);
                    if (hinh.Lop[n.Lop].Dut) e.LinetypeScale = tlNet;
                    ds.Add(e);
                }
            foreach (KhoiPhang k in hinh.Khoi)
            {
                BlockReference br = new BlockReference(new Point3d(k.U * tl, k.V * tl, 0), TT_DamBaoKhoi(db, tr, bt, kieu, k.Ten));
                br.ScaleFactors = new Scale3d((k.Lat ? -1 : 1) * k.TiLe * tl, k.TiLe * tl, k.TiLe * tl); br.Rotation = k.Goc;
                TT_ByLayer(br, k.Lop); ds.Add(br);
            }
            foreach (ChuPhang t in hinh.Chu)
                ds.Add(TT_Chu(t.U * tl, t.V * tl, t.Chu, t.Cao * tl, t.Goc, t.Lop, kieu, t.Can < 0 ? TextHorizontalMode.TextLeft : t.Can > 0 ? TextHorizontalMode.TextRight : TextHorizontalMode.TextCenter, TextVerticalMode.TextVerticalMid));

            // ghi vào ModelSpace ở vị trí tạm, đo hộp bao thật (chữ, vòng tròn) rồi dời cả khối về goc
            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            foreach (Entity e in ds)
            {
                ms.AppendEntity(e);
                tr.AddNewlyCreatedDBObject(e, true);
                DBText t = e as DBText;
                if (t != null && (t.HorizontalMode != TextHorizontalMode.TextLeft || t.VerticalMode != TextVerticalMode.TextBase))
                {
                    try { t.AdjustAlignment(db); } catch (System.Exception) { }
                }
                try
                {
                    Extents3d x = e.GeometricExtents;
                    x0 = Math.Min(x0, x.MinPoint.X); y0 = Math.Min(y0, x.MinPoint.Y); x1 = Math.Max(x1, x.MaxPoint.X); y1 = Math.Max(y1, x.MaxPoint.Y);
                }
                catch (System.Exception) { } // chữ rỗng / không có hình: không vào hộp bao
                TT_GhiXData(db, tr, e, TT_KemHandle(e, dau));
            }
            if (x0 > x1) { x0 = 0; y0 = 0; x1 = 0; y1 = 0; }
            Vector3d doi = neo == null ? new Vector3d(goc.X - x0, goc.Y - y0, 0) : new Vector3d(goc.X - neo[0] * tl, goc.Y - neo[1] * tl, 0);
            Matrix3d dat = Matrix3d.Rotation(quay, Vector3d.ZAxis, goc) * Matrix3d.Displacement(doi);
            foreach (Entity e in ds) e.TransformBy(dat);
            hop = new Extents3d(new Point3d(x0 + doi.X, y0 + doi.Y, 0), new Point3d(x1 + doi.X, y1 + doi.Y, 0));
            return ds.Count;
        }

        /// Nét của hình phẳng / ký hiệu ⇒ Line, Polyline (có bề rộng nếu Day > 0); nét tô ⇒ quạt Solid. tl: đơn vị hình sang đơn vị bản vẽ.
        static List<Entity> TT_NetHinh(NetPhang n, double tl)
        {
            List<Entity> ds = new List<Entity>();
            if (n.To)
            {
                List<Point3d> p = KyHieuSd.Duong(n).ConvertAll<Point3d>(delegate(double[] d) { return new Point3d(d[0] * tl, d[1] * tl, 0); });
                for (int i = 1; i + 1 < p.Count; i += 2) // Solid 4 đỉnh: đỉnh 3, 4 đảo so với đa giác
                    ds.Add(i + 2 < p.Count ? new Solid(p[0], p[i], p[i + 2], p[i + 1]) : new Solid(p[0], p[i], p[i + 1]));
                return ds;
            }
            if (n.Dinh.Count == 2 && n.Dinh[0][2] == 0 && !n.Kin && n.Day <= 0)
            {
                ds.Add(new Line(new Point3d(n.Dinh[0][0] * tl, n.Dinh[0][1] * tl, 0), new Point3d(n.Dinh[1][0] * tl, n.Dinh[1][1] * tl, 0)));
                return ds;
            }
            Polyline pl = new Polyline();
            for (int i = 0; i < n.Dinh.Count; i++) pl.AddVertexAt(i, new Point2d(n.Dinh[i][0] * tl, n.Dinh[i][1] * tl), n.Dinh[i][2], n.Day * tl, n.Day * tl);
            pl.Closed = n.Kin; ds.Add(pl);
            return ds;
        }

        /// Định nghĩa block PCCC_SD_<khoá> trong bản vẽ: đã có (của bản vẽ, hoặc TT_ChepMau vừa chép từ file mẫu) thì giữ, chưa có thì tạo từ KyHieuSd.
        /// Nét nằm trên layer 0, ByLayer ⇒ ăn màu, bề dày của layer chèn block.
        static ObjectId TT_DamBaoKhoi(Database db, Transaction tr, BlockTable bt, ObjectId kieu, string ten)
        {
            string t = KyHieuSd.TIEN_TO_BLOCK + ten;
            if (bt.Has(t)) return bt[t];
            BlockTableRecord b = new BlockTableRecord(); b.Name = t; b.Origin = Point3d.Origin; b.Units = UnitsValue.Millimeters;
            if (!bt.IsWriteEnabled) bt.UpgradeOpen();
            ObjectId id = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
            TT_DungKhoi(tr, b, kieu, KyHieuSd.Lay(ten));
            return id;
        }

        /// Đổ hình k vào định nghĩa block, thay mọi thứ đang có trong đó.
        static void TT_DungKhoi(Transaction tr, BlockTableRecord b, ObjectId kieu, KhoiSd k)
        {
            TT_XoaRuot(tr, b);
            List<Entity> ds = TT_HinhKh(k, kieu); b.Comments = k.Nghia + MauSd.DauGoc(TT_DocKhoi(ds));
            foreach (Entity e in ds) { TT_ByLayer(e, "0"); b.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); }
        }

        /// Nét và chữ của ký hiệu thành đối tượng CAD (chưa vào bản vẽ nào).
        static List<Entity> TT_HinhKh(KhoiSd k, ObjectId kieu)
        {
            List<Entity> ds = new List<Entity>();
            foreach (NetPhang n in k.Net) ds.AddRange(TT_NetHinh(n, 1));
            foreach (ChuPhang c in k.Chu)
            {
                MText m = new MText(); m.Contents = c.Chu; if (!kieu.IsNull) m.TextStyleId = kieu; m.TextHeight = c.Cao; m.Attachment = AttachmentPoint.MiddleCenter; m.Location = new Point3d(c.U, c.V, 0);
                ds.Add(m);
            }
            return ds;
        }

        static DBText TT_Chu(double u, double v, string chu, double cao, double gocRad, string lop, ObjectId kieu, TextHorizontalMode ngang, TextVerticalMode doc)
        {
            DBText t = new DBText();
            t.TextString = chu; t.Height = cao; t.Rotation = gocRad; t.TextStyleId = kieu;
            t.Position = new Point3d(u, v, 0);
            t.HorizontalMode = ngang; t.VerticalMode = doc;
            if (ngang != TextHorizontalMode.TextLeft || doc != TextVerticalMode.TextBase) t.AlignmentPoint = new Point3d(u, v, 0);
            TT_ByLayer(t, lop);
            return t;
        }

        static void TT_ByLayer(Entity e, string lop)
        {
            e.Layer = string.IsNullOrEmpty(lop) ? "0" : MauSd.TenLop(lop);
            e.ColorIndex = 256;                                         // theo layer; gán số thì không có đối tượng Color bị .NET huỷ giữa lời gọi
            e.Linetype = "ByLayer";
            e.LineWeight = LineWeight.ByLayer;
        }
    }
}
