// PCCC_TT_SODOKG: sơ đồ không gian (hình phẳng SoDoKg) vẽ thẳng entity lên ModelSpace tại điểm người dùng chọn + bốn bảng hồ sơ TrinhBayTl.BANG_HO_SO
// (mục 5.4 KE_HOACH_THUY_LUC). Không vẽ 3D thật, không đổi view, không chèn block thư viện (ký hiệu bằng Line ⇒ không bị thống kê là thiết bị).
using System;
using System.Collections.Generic;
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
        [CommandMethod("PCCC_TT_SODOKG")]
        public void TT_LenhSoDo() { TT_ChayTl(TT_SoDo); }

        static void TT_SoDo()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            TT_KiemPhien(doc);
            Editor ed = doc.Editor; Database db = doc.Database;
            if (PhienThuyLuc.Mang == null || PhienThuyLuc.Mang.Doan.Count == 0) throw new System.Exception("mạng ống trống — không có gì để vẽ (kiểm layer ống / khung tầng rồi quét lại)");
            DuLieuQuet dq = PhienThuyLuc.DuLieu; KetQuaMang kq = PhienThuyLuc.KetQua;
            double heSo = dq.HeSoMet, caoChu = TT_CaoChuSoDo(heSo);
            bool coKq = kq != null && kq.Loi.Count == 0;
            if (!coKq) ed.WriteMessage("\n[TKPCCC] Cảnh báo: chưa có kết quả tính hợp lệ — vẽ CHỈ MẠNG (không tên nút, không khu vực tính toán, không bảng).");
            PhepChieu pc = PhienThuyLuc.PhepChieuSoDo();
            double dz = PhienThuyLuc.DzTang(pc);
            string pa = coKq && !string.IsNullOrEmpty(kq.Ten) ? kq.Ten : "chinh";
            Dictionary<string, string> dau = new Dictionary<string, string>();
            dau["sodo"] = "thuyluc"; dau["pa"] = pa; dau["khung"] = ThamSoTl.DauKhung(dq.Tang);
            bool enter;
            Point3d goc = TT_HoiDiem(ed, "Điểm đặt sơ đồ (góc dưới trái): ", false, out enter);
            TT_KiemDoi(dq, kq);
            string traDonVi = TT_TraDonVi(db, heSo); // trước mọi phép đổi m -> đơn vị bản vẽ

            HinhPhang hinh = SoDoKg.Dung(PhienThuyLuc.Mang, coKq ? kq : null, PhienThuyLuc.DauVao, pc, dz, caoChu * heSo);

            int ve, xoa, soBang = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                TT_DamBaoApp(db, tr);
                xoa = TT_XoaSoDoCu(db, tr, dau);
                Extents3d hop;
                ve = TT_VeHinhPhang(db, tr, hinh, goc, caoChu, dau, out hop);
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
            TT_BaoVe(ed, coKq ? "Đã vẽ sơ đồ không gian + " + soBang + " bảng" : "Đã vẽ mạng ống, chưa có tên nút và bảng vì chưa Tính", xoa, traDonVi);
        }

        /// Cao chữ sơ đồ (đơn vị bản vẽ) = cao in × mẫu số tỉ lệ. Ô ngoài miền ⇒ dừng trước khi vẽ: tỉ lệ 1:1 ra hàng vạn chữ DN, AutoCAD đứng.
        static double TT_CaoChuSoDo(double heSo)
        {
            foreach (string ma in new string[] { "TL_SD_TI_LE", "TL_SD_CAO_CHU" })
            {
                ThamSo t = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, ma);
                string loi = t == null ? "" : t.NgoaiMien();
                if (loi != "") throw new System.Exception(loi + ": sửa ở thẻ Tham số rồi vẽ lại");
            }
            double c = PhienThuyLuc.SoThamSo("TL_SD_CAO_CHU", 2.5) / 1000.0 * PhienThuyLuc.SoThamSo("TL_SD_TI_LE", 100) / heSo;
            return c > 0 ? c : 2.5 / 1000.0 * 100 / heSo;
        }

        /// Xoá bản cũ của cùng sơ đồ, cùng khung quét, cùng phương án (bản "chinh" vẽ trước khi đặt tên phương án là bản nháp: phương án nào vẽ cũng thay nó).
        static int TT_XoaSoDoCu(Database db, Transaction tr, Dictionary<string, string> dau)
        {
            return TT_XoaTheoDau(db, tr, delegate(Dictionary<string, string> kv)
            {
                string so, khung, pa, paNay;
                if (!kv.TryGetValue("sodo", out so) || so != dau["sodo"] || !kv.TryGetValue("khung", out khung) || !ThamSoTl.CungKhungSoDo(khung, dau["khung"])) return false;
                return !dau.TryGetValue("pa", out paNay) || !kv.TryGetValue("pa", out pa) || pa == paNay || pa == "chinh";
            });
        }

        static void TT_BaoVe(Editor ed, string daVe, int xoa, string traDonVi)
        {
            TT_Bao(ed, daVe + (xoa > 0 ? ", thay bản cũ của cùng khung quét (đã xoá " + xoa + " đối tượng)." : ".") + (traDonVi == "" ? "" : " " + traDonVi));
        }

        /// Hình phẳng (m) ⇒ Line / Polyline / DBText. Hộp bao hình (kể cả chữ) có góc dưới trái tại goc. caoChu (đơn vị bản vẽ): chỉ để gạch nét đứt in đúng cỡ.
        /// Trả số entity; hop = hộp bao.
        static int TT_VeHinhPhang(Database db, Transaction tr, HinhPhang hinh, Point3d goc, double caoChu, Dictionary<string, string> dau, out Extents3d hop)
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

            List<Entity> ds = new List<Entity>();
            foreach (NetPhang n in hinh.Net)
            {
                Entity e;
                if (n.Dinh.Count == 2 && n.Dinh[0][2] == 0) e = new Line(new Point3d(n.Dinh[0][0] * tl, n.Dinh[0][1] * tl, 0), new Point3d(n.Dinh[1][0] * tl, n.Dinh[1][1] * tl, 0));
                else
                {
                    Polyline pl = new Polyline();
                    for (int i = 0; i < n.Dinh.Count; i++) pl.AddVertexAt(i, new Point2d(n.Dinh[i][0] * tl, n.Dinh[i][1] * tl), n.Dinh[i][2], 0, 0);
                    pl.Closed = n.Kin; e = pl;
                }
                TT_ByLayer(e, n.Lop);
                if (hinh.Lop[n.Lop].Dut) e.LinetypeScale = tlNet;
                ds.Add(e);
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
                TT_GhiXData(db, tr, e, dau);
            }
            if (x0 > x1) { x0 = 0; y0 = 0; x1 = 0; y1 = 0; }
            Matrix3d doi = Matrix3d.Displacement(new Vector3d(goc.X - x0, goc.Y - y0, 0));
            foreach (Entity e in ds) e.TransformBy(doi);
            hop = new Extents3d(new Point3d(goc.X, goc.Y, 0), new Point3d(goc.X + (x1 - x0), goc.Y + (y1 - y0), 0));
            return ds.Count;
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
            e.Layer = string.IsNullOrEmpty(lop) ? "0" : lop;
            e.Color = Color.FromColorIndex(ColorMethod.ByLayer, 256);
            e.Linetype = "ByLayer";
            e.LineWeight = LineWeight.ByLayer;
        }
    }
}
