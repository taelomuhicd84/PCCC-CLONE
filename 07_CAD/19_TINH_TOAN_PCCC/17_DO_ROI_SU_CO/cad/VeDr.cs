// Phép tính 17 — PCCC_TT_DOROI_VE: bản đồ độ rọi từng mặt bằng, đèn đề xuất bằng block thư viện, bảng kết quả. Vẽ lại thì thay bản cũ. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.DoRoi;
using TKPCCC.TinhToan.MoPhong;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_DR_BANG = "doroi", TT_DR_DEN = "doroiden"; // khoá XData: bảng theo tên tầng; đèn theo lần quét, nên đèn đã vẽ mà quét lại thì thành đèn của bản vẽ, không bị xoá

        [CommandMethod("PCCC_TT_DOROI_VE")]
        public void TT_LenhDoRoiVe() { Chay(TT_DrVe); }

        static void TT_DrVe()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            if (PhienDoRoi.Phong.Count == 0) { ed.WriteMessage("\n[TKPCCC] Lỗi: chưa quét mặt bằng: chạy PCCC_TT_DOROI trước."); return; }
            if (!TT_DrCungBanVe(doc)) { ed.WriteMessage("\n[TKPCCC] Lỗi: số liệu độ rọi quét từ bản vẽ khác (" + PhienDoRoi.BanVe + "): quét lại bằng PCCC_TT_DOROI."); return; }
            KqDoRoi kq = PhienDoRoi.Tinh();
            if (kq.So == null) { TT_DrInThieu(ed, kq); return; }
            List<BanDoMp> bd = BanDoDr.Tao(kq);
            KiemDonVi(doc);
            const double CHU = 0.25;                                    // m, chữ trên bản vẽ
            double m = HeSoMet(db); double[] h = ttDrCua;
            bool enter;
            Point3d goc = TT_HoiDiem(ed, "Điểm chèn chú giải và bảng (góc trên trái) <Enter = bên phải mặt bằng>: ", true, out enter);
            if (enter) goc = new Point3d(h[2] + 2 / m, h[3], 0);
            FileDanhMuc dm = DocDanhMuc(); VatTu v = TimMa(dm, PhienDoRoi.Den[0].Ma) ?? TimMa(dm, "DEN_SUCO");
            List<Point3d> den = PhienDoRoi.Phong.SelectMany(p => p.DeXuat.Select(d => new Point3d((d[0] + p.GocX) / m, (d[1] + p.GocY) / m, 0))).ToList();
            if (den.Count > 0)
            {
                bool co;
                using (Transaction tr = db.TransactionManager.StartTransaction()) { co = ((BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead)).Has(v.ma); tr.Commit(); }
                if (!co) NapVaoBanVe(doc, dm);
            }
            string ten = string.Join(", ", PhienDoRoi.Phong.Select(p => p.Tang).Distinct().Where(t => t != "")); if (ten.Length > 200) ten = ten.Substring(0, 200);
            foreach (BangKq b in kq.So.Bang) b.Ten = "ĐÈN SỰ CỐ, EXIT" + (ten == "" ? "" : " — " + ten) + ": " + b.Ten;
            int soVe = 0, soBang, xoaDen;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (BanDoMp b in bd)                               // chú giải trên, bảng dưới, đều ngoài mặt bằng để không đè kích thước
                {
                    soVe += TT_MpVe(db, tr, b, TT_DrKhoa(db, tr, b.Mb), CHU, new Point2d(goc.X, goc.Y));
                    goc = new Point3d(goc.X, goc.Y - (b.Thang.Mau.Length + b.GhiChu.Count + 4) * 1.8 * CHU / m, 0);
                }
                xoaDen = TT_XoaTheoDau(db, tr, TT_DR_DEN, PhienDoRoi.DauBanVe);
                foreach (Point3d p in den) TT_GhiXData(db, tr, (Entity)tr.GetObject(ChenThietBi(db, tr, v, p, 0.001 / m, 0), OpenMode.ForWrite), new Dictionary<string, string> { { TT_DR_DEN, PhienDoRoi.DauBanVe } });
                TT_XoaTheoDau(db, tr, TT_DR_BANG, ten);
                soBang = TT_VeCacBang(db, tr, kq.So.Bang, goc, CHU / m, "PCCC_TT_BANG", new Dictionary<string, string> { { TT_DR_BANG, ten } });
                tr.Commit();
            }
            if (den.Count > 0) ed.WriteMessage("\n[TKPCCC] Đã đặt " + den.Count + " đèn đề xuất: soát, dời cho hợp lý rồi quét lại bằng PCCC_TT_DOROI để tính theo vị trí thật.");
            if (xoaDen > 0) ed.WriteMessage("\n[TKPCCC] Đã thay " + xoaDen + " đèn đề xuất của lần vẽ trước.");
            TT_In(ed, "DOROI_VE", "ban_do=" + bd.Count + " doi_tuong=" + soVe + " den=" + den.Count + " xoa_den=" + xoaDen + " bang=" + soBang);
        }

        /// Dấu của bản đồ: theo tên tầng. Mặt bằng không đọc được tên tầng: nhận lại bản đồ cũ nằm trong cửa sổ quét, không có thì dấu mới.
        static string TT_DrKhoa(Database db, Transaction tr, MatBangMp mb)
        {
            if (mb.Ten != "") return "17-" + mb.Ten;
            const string DAU = "17-o";
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference; string k;
                if (br == null) continue;
                Dictionary<string, string> x = TT_DocXData(br);
                if (!x.TryGetValue(TT_MP_DAU, out k) || !k.StartsWith(DAU) || x.ContainsKey(TT_MP_DAU + "cg")) continue;
                try { double[] h = HopWcs(br.GeometricExtents, Matrix3d.Identity); if (TT_HkTrong(mb.H, new Point2d((h[0] + h[2]) / 2, (h[1] + h[3]) / 2))) return k; } catch (System.Exception) { }
            }
            return DAU + Guid.NewGuid().ToString("N").Substring(0, 8);
        }
    }
}
