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
            // so_do_chua_chay gọi thẳng TT_VeSoDoBom và tự trả các câu này trong canh_bao
            SoLieuBom sl = SoLieuBom.Tu(PhienThuyLuc.Mang, kq, PhienThuyLuc.DauVao); List<string> bao = sl.Nhac(!kq.ChiHong); string tu = TT_DnTuChon(sl);
            if (tu != "") bao.Insert(0, "Sơ đồ bơm: " + tu);
            TT_InCanhBao(doc.Editor, bao, null);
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
            h.PhongTo(k);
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
                + " q=" + SoVn.Inv(sl.Bom.Q, 2) + " h=" + SoVn.Inv(sl.Bom.H, 2) + " be=" + SoVn.Inv(sl.Bom.VBe, 2)
                + " so_bom=" + sl.SoBom + " dn_tiep=" + sl.DnTiep + " dn_thu=" + sl.DnThu + " dn_cap_be=" + sl.DnCapBe);
            PhienThuyLuc.XongLenh("Đã vẽ sơ đồ nguyên lý bơm và bảng bơm chữa cháy" + (xoa > 0 ? ", thay hình vẽ lần trước." : "."));
            return ve;
        }

        /// Số liệu trạm bơm trả trong kết quả spec (so_do, so_do_chua_chay).
        static Dictionary<string, object> TT_TramBom(SoLieuBom s)
        {
            return new Dictionary<string, object> { { "so_bom", s.SoBom }, { "du_phong", s.Bom.DuPhongDien ? "dien" : "diesel" }, { "cho_be", s.BeNgang ? "ngang" : "duoi" }, { "dn_truc", s.Ra.FindAll(r => r.Truc).ConvertAll(r => r.Dn).ToArray() }, { "dn_hut", s.DnHut }, { "dn_day", s.DnDay }, { "dn_gop", s.DnGop },
                { "dn_bu", s.DnBu }, { "dn_tiep", s.DnTiep }, { "dn_thu", s.DnThu }, { "dn_cap_be", s.DnCapBe }, { "gio_phuc_hoi", s.GioPhucHoi } };
        }
    }
}
