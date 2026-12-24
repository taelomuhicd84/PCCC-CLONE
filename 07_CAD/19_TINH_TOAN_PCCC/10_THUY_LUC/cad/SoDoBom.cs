// PCCC_TT_SODOBOM: sơ đồ nguyên lý cụm bơm, bảng ký hiệu, bảng bơm (HinhBom), từ kết quả tính của phiên thủy lực, vẽ lên ModelSpace tại điểm người dùng chọn.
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
        [CommandMethod("PCCC_TT_SODOBOM")]
        public void TT_LenhSoDoBom() { TT_ChayTl("PCCC_TT_SODOBOM", TT_SoDoBom); }

        static void TT_SoDoBom()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            if (!TT_KiemPhien(doc)) return;
            KetQuaMang kq = PhienThuyLuc.KetQua;
            if (kq == null || kq.Loi.Count > 0 || PhienThuyLuc.DauVao == null || PhienThuyLuc.Mang == null)
            { TT_BaoTl(doc.Editor, "Lỗi: chưa có kết quả tính hợp lệ — bấm Tính trong cửa sổ PCCC_TINHTOAN rồi vẽ sơ đồ bơm."); return; }
            bool enter;
            TT_VeSoDoBom(doc, TT_HoiDiem(doc.Editor, "Điểm đặt sơ đồ nguyên lý bơm (góc trên trái): ", false, out enter));
        }

        /// Vẽ (vẽ lại) sơ đồ nguyên lý bơm từ kết quả của phiên, góc trên trái tại goc. Trả số đối tượng.
        static int TT_VeSoDoBom(Document doc, Point3d goc)
        {
            Editor ed = doc.Editor; Database db = doc.Database;
            SoLieuBom sl = SoLieuBom.Tu(PhienThuyLuc.Mang, PhienThuyLuc.KetQua, PhienThuyLuc.DauVao);
            KiemDonVi(doc);
            double caoChu = PhienThuyLuc.CaoChuSoDo() / HeSoMet(db);
            TT_NapMau();
            HinhPhang h = HinhBom.Tao(sl);
            TT_ChepMau(db, h);
            // hình tính bằng mm in (chữ cao CHU) ⇒ m thật, đơn vị của TT_VeHinhPhang
            double k = caoChu * HeSoMet(db) / KyHieuSd.CHU;
            foreach (NetPhang n in h.Net) { n.Day *= k; foreach (double[] d in n.Dinh) { d[0] *= k; d[1] *= k; } }
            foreach (KhoiPhang q in h.Khoi) { q.U *= k; q.V *= k; q.TiLe *= k; }
            foreach (ChuPhang c in h.Chu) { c.U *= k; c.V *= k; c.Cao *= k; }
            double[] b = h.Hop(); // mép trên, mép dưới là khung bảng nên chiều cao đúng bằng hộp bao đo trong CAD
            goc = new Point3d(goc.X, goc.Y - (b[3] - b[1]) / HeSoMet(db), 0);
            Dictionary<string, string> dau = new Dictionary<string, string>();
            dau["sodo"] = "bom"; // khoá "sodo": lần quét ống sau bỏ qua, như sơ đồ không gian

            int ve, xoa;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                TT_DamBaoApp(db, tr);
                xoa = TT_XoaTheoDau(db, tr, "sodo", "bom");
                Extents3d hop;
                ve = TT_VeHinhPhang(db, tr, h, goc, caoChu, dau, out hop);
                tr.Commit();
            }
            TT_In(ed, "SODOBOM", "ve=" + ve + " xoa=" + xoa + " ra=" + sl.Ra.Count + " dn_hut=" + sl.DnHut + " dn_day=" + sl.DnDay + " dn_gop=" + sl.DnGop
                + " q=" + SoVn.Inv(sl.Bom.Q, 2) + " h=" + SoVn.Inv(sl.Bom.H, 2) + " be=" + SoVn.Inv(sl.Bom.VBe, 2));
            PhienThuyLuc.XongLenh("Đã vẽ sơ đồ nguyên lý bơm và bảng bơm chữa cháy" + (xoa > 0 ? ", thay hình vẽ lần trước." : "."));
            return ve;
        }
    }
}
