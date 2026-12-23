// Lệnh CAD phép tính 16: PCCC_TT_ACQUY (quét thiết bị báo cháy của MỘT tủ ⇒ phiên; không có UI ⇒ tính luôn, in KQ + HTML), PCCC_TT_ACQUY_BANG (vẽ hai bảng). C# 5.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.AcQuy;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        [CommandMethod("PCCC_TT_ACQUY")]
        public void TT_LenhAcQuy() { Chay(TT_AcQuy); }

        static void TT_AcQuy()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            PromptSelectionOptions so = new PromptSelectionOptions();
            so.MessageForAdding = "\nChọn vùng thiết bị báo cháy của MỘT tủ trung tâm <Enter = cả model space>: ";
            PromptSelectionResult sr = ed.GetSelection(so);
            if (sr.Status == PromptStatus.Cancel) return;
            if (sr.Status != PromptStatus.OK) ed.WriteMessage("\n[TKPCCC] Không chọn đối tượng nào: đếm cả model space, kể cả layer đang tắt, đóng băng.");
            KiemDonVi(doc); // block trùng vị trí nhận theo mm: INSUNITS sai thì module đặt sát nhau bị coi là copy đè
            FileDanhMuc dm = DocDanhMuc();
            KetQua dem;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                IEnumerable<ObjectId> ids = sr.Status == PromptStatus.OK ? (IEnumerable<ObjectId>)sr.Value.GetObjectIds()
                    : ((BlockTableRecord)tr.GetObject(((BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead))[BlockTableRecord.ModelSpace], OpenMode.ForRead)).Cast<ObjectId>().ToList();
                dem = DemTrongVung(db, tr, ids, dm);
                tr.Commit();
            }
            List<TbAcQuy> tb = new List<TbAcQuy>();
            List<string> la = new List<string>(); // mã không có trong danh mục, không phải BC_*: không biết có phải thiết bị báo cháy không
            int soTu = 0, tong = 0;
            foreach (string ma in MaDaDem(dem, dm))
            {
                VatTu v = TimMa(dm, ma);
                int n = (int)Math.Round(dem.Tong[ma]);
                if (v == null ? !ma.StartsWith("BC_", StringComparison.OrdinalIgnoreCase) : v.he != "BC" || v.loai != "block") { if (v == null) la.Add(ma + " (" + n + ")"); continue; }
                if (string.Equals(ma, "BC_TT", StringComparison.OrdinalIgnoreCase)) { soTu += n; continue; }
                TbAcQuy t = new TbAcQuy();
                t.Ma = ma; t.Ten = v == null ? ma : v.ten; t.Sl = n.ToString(CultureInfo.InvariantCulture);
                t.Iq = CaiDat.Doc(PhienAcQuy.KHOA_IQ + ma, ""); t.Ia = CaiDat.Doc(PhienAcQuy.KHOA_IA + ma, "");
                tb.Add(t);
                tong += n;
            }
            if (la.Count > 0) ed.WriteMessage("\n[TKPCCC] Chú ý: không tính mã ngoài danh mục " + string.Join(", ", la.ToArray()) + "; là thiết bị báo cháy thì gán lại mã bằng PCCC_GAN.");
            if (tb.Count == 0)
            {
                ed.WriteMessage("\n[TKPCCC] Vùng chọn không có thiết bị báo cháy nào (block BC_* của thư viện, hoặc block đã gán mã bằng PCCC_GAN): số liệu giữ nguyên.");
                return;
            }
            if (dem.Trung > 0) ed.WriteMessage("\n[TKPCCC] Đã bỏ " + dem.Trung + " block trùng vị trí (copy đè).");
            if (dem.QuaSau > 0) ed.WriteMessage("\n[TKPCCC] Chú ý: " + dem.QuaSau + " block lồng sâu hơn " + SAU_TOI_DA + " tầng chưa được quét.");
            TT_AcQuyCungBanVe(doc); // bản vẽ đã lưu tên khác: đổi tên phiên trước, không thì DatQuet coi là bản vẽ khác và bỏ hết số gõ tay
            PhienAcQuy.DatQuet(doc.Name, tb, soTu);
            PhienAcQuy.ThuMucKq = TT_ThuMucKetQua(db);
            PhienAcQuy.DauBanVe = Guid.NewGuid().ToString("N");
            doc.UserData[TT_DAU_ACQUY] = PhienAcQuy.DauBanVe;
            foreach (string s in PhienAcQuy.LuuY) ed.WriteMessage("\n[TKPCCC] " + s);
            TT_In(ed, "ACQUY", "thiet_bi=" + tong + " loai=" + tb.Count + " tu=" + soTu + " trung=" + dem.Trung + " la=" + la.Count);
            if (TT_MoUi("16")) return;
            KqAcQuy kq = PhienAcQuy.Tinh(); // không có UI (accoreconsole)
            TT_In(ed, "ACQUY_KQ", PhienAcQuy.KqJson(kq));
            TT_InThieuAcQuy(ed, kq);
            if (kq.So != null) TT_In(ed, "HTML", PhienAcQuy.GhiThuyetMinh(kq, PhienAcQuy.ThuMucKq));
        }

        const string TT_DAU_ACQUY = "TKPCCC_TT_ACQUY"; // khoá trong Document.UserData

        /// Số liệu ắc quy đang giữ dùng được cho doc: chưa quét lần nào (toàn số gõ tay), hoặc quét từ chính bản vẽ đó (đã lưu tên khác: tên của phiên đổi theo).
        public static bool TT_AcQuyCungBanVe(Document doc)
        {
            if (PhienAcQuy.BanVe.Length == 0) return true;
            if (!TT_CungBanVe(doc, TT_DAU_ACQUY, PhienAcQuy.DauBanVe, PhienAcQuy.BanVe)) return false;
            if (PhienAcQuy.KhacBanVe(doc.Name)) { PhienAcQuy.BanVe = doc.Name; PhienAcQuy.ThuMucKq = TT_ThuMucKetQua(doc.Database); }
            return true;
        }

        static void TT_InThieuAcQuy(Editor ed, KqAcQuy kq)
        {
            foreach (string l in kq.Loi) ed.WriteMessage("\n[TKPCCC] Chưa tính được: " + l);
        }

        [CommandMethod("PCCC_TT_ACQUY_BANG")]
        public void TT_LenhAcQuyBang() { Chay(TT_AcQuyBang); }

        static void TT_AcQuyBang()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            if (!TT_AcQuyCungBanVe(doc))
            { ed.WriteMessage("\n[TKPCCC] Lỗi: số liệu ắc quy quét từ bản vẽ khác (" + PhienAcQuy.BanVe + "): quét lại bằng PCCC_TT_ACQUY."); return; }
            KqAcQuy kq = PhienAcQuy.Tinh();
            if (kq.So == null) { TT_InThieuAcQuy(ed, kq); return; }
            bool enter;
            Point3d goc = TT_HoiDiem(ed, "Điểm chèn bảng (góc trên trái): ", false, out enter);
            KiemDonVi(doc);
            double cao = 0.25 / HeSoMet(db); // chữ in 2,5 mm ở tỉ lệ 1/100, như PCCC_BANG
            cao = TT_HoiSo(ed, "Chiều cao chữ (đơn vị bản vẽ) <" + SoVn.VietGon(cao, 6) + ">: ", "", cao, false, 1e-6, double.NaN);
            string ten = PhienAcQuy.Tim(PhienAcQuy.Ts, "AQ_TEN").GiaTri.Trim();
            foreach (BangKq b in kq.So.Bang) b.Ten = "TÍNH ẮC QUY DỰ PHÒNG — " + ten + ": " + b.Ten;
            Dictionary<string, string> dau = new Dictionary<string, string>();
            dau["acquy"] = ten;
            int xoa, ve;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                xoa = TT_XoaTheoDau(db, tr, "acquy", ten);
                ve = TT_VeCacBang(db, tr, kq.So.Bang, goc, cao, "PCCC_TT_BANG", dau);
                tr.Commit();
            }
            TT_In(ed, "ACQUY_BANG", "bang=" + ve + " xoa=" + xoa);
        }
    }
}
