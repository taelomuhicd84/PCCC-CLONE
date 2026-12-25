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
        const string TT_DR_BANG = "doroi", TT_DR_DEN = "doroiden", TT_DR_XY = "doroixy"; // khoá XData: bảng theo tên tầng, kèm doroi0, doroi1... = dấu các bản đồ bảng nói tới; đèn theo lần quét, nên đèn đã vẽ mà quét lại thì thành đèn của bản vẽ, không bị xoá

        static string ttDrLanVe = ""; static int ttDrSoVe; // lần quét và số đèn đề xuất của lần vẽ gần nhất

        [CommandMethod("PCCC_TT_DOROI_VE")]
        public void TT_LenhDoRoiVe() { Chay(TT_Boc(TT_DrVe, s => TT_DrTin = s)); }

        static void TT_DrVe()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            if (PhienDoRoi.Phong.Count == 0) throw new System.Exception("chưa quét mặt bằng: chạy PCCC_TT_DOROI trước.");
            if (!TT_DrCungBanVe(doc)) throw new System.Exception("số liệu độ rọi quét từ bản vẽ khác (" + PhienDoRoi.BanVe + "): quét lại bằng PCCC_TT_DOROI.");
            KqDoRoi kq = PhienDoRoi.Tinh();
            if (kq.So == null) { TT_DrInThieu(ed, kq); return; }
            int doi = TT_DrDenDoi(doc, false);
            if (doi > 0) throw new System.Exception(doi + " đèn đề xuất đã vẽ nay được dời hoặc chép thêm: quét lại bằng PCCC_TT_DOROI để tính theo vị trí thật rồi hãy vẽ. Chưa vẽ gì.");
            List<BanDoMp> bd = BanDoDr.Tao(kq);
            KiemDonVi(doc);
            const double CHU = 0.25;                                    // m, chữ trên bản vẽ
            double m = HeSoMet(db); double[] h = ttDrCua;
            bool enter;
            Point3d goc = TT_HoiDiem(ed, "Điểm chèn chú giải và bảng (góc trên trái) <Enter = chỗ của lần vẽ trước, chưa vẽ thì bên phải mặt bằng>: ", true, out enter);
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
            int soVe = 0, soBang, xoaDen; bool mat = false;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                List<string> khoa = new List<string>(); foreach (BanDoMp b in bd) khoa.Add(TT_DrKhoa(db, tr, b.Mb, khoa));
                if (!enter) foreach (string k in khoa) TT_XoaTheoDau(db, tr, TT_MP_DAU + "cg", k); // đã bấm chỗ mới thì chú giải cũng dời theo
                foreach (BanDoMp b in bd)                               // chú giải trên, bảng dưới, đều ngoài mặt bằng để không đè kích thước
                {
                    soVe += TT_MpVe(db, tr, b, khoa[bd.IndexOf(b)], CHU, new Point2d(goc.X, goc.Y));
                    goc = new Point3d(goc.X, goc.Y - (b.Thang.Mau.Length + b.GhiChu.Count + 4) * 1.8 * CHU / m, 0);
                }
                xoaDen = TT_XoaTheoDau(db, tr, TT_DR_DEN, PhienDoRoi.DauBanVe);
                foreach (Point3d p in den) TT_GhiXData(db, tr, (Entity)tr.GetObject(ChenThietBi(db, tr, v, p, 0.001 / m, 0), OpenMode.ForWrite), new Dictionary<string, string> { { TT_DR_DEN, PhienDoRoi.DauBanVe }, { TT_DR_XY, SoVn.Inv(p.X, 3) + ";" + SoVn.Inv(p.Y, 3) } });
                Dictionary<string, string> dau = new Dictionary<string, string> { { TT_DR_BANG, ten } };
                for (int i = 0; i < khoa.Count; i++) dau[TT_DR_BANG + i] = khoa[i];
                Point3d? cu = TT_DrXoaBang(db, tr, ten, khoa, out mat); if (enter && cu.HasValue) goc = cu.Value;
                soBang = TT_VeCacBang(db, tr, kq.So.Bang, goc, CHU / m, "PCCC_TT_BANG", dau);
                tr.Commit();
            }
            ttDrLanVe = PhienDoRoi.DauBanVe; ttDrSoVe = den.Count;
            if (den.Count > 0) ed.WriteMessage("\n[TKPCCC] Đã đặt " + den.Count + " đèn đề xuất: soát, dời cho hợp lý rồi quét lại bằng PCCC_TT_DOROI để tính theo vị trí thật.");
            if (mat) ed.WriteMessage("\n[TKPCCC] Bảng cũ có cả mặt bằng ngoài lần quét này, đã thay bằng bảng mới: cần bảng chung thì quét một lượt đủ các mặt bằng rồi vẽ lại.");
            if (xoaDen > 0) ed.WriteMessage("\n[TKPCCC] Đã thay " + xoaDen + " đèn đề xuất của lần vẽ trước.");
            TT_In(ed, "DOROI_VE", "ban_do=" + bd.Count + " doi_tuong=" + soVe + " den=" + den.Count + " xoa_den=" + xoaDen + " bang=" + soBang);
        }

        /// Số đèn đề xuất của lần quét này không còn ở chỗ đã đặt: người dùng đã dời hoặc chép (bản chép mang theo dấu). Vẽ lại sẽ xoá mất chúng. caXoa: kể cả đèn đã xoá hay chép chồng, thuyết minh không được ghi như còn đủ.
        public static int TT_DrDenDoi(Document doc, bool caXoa)
        {
            if (doc == null) return 0;                                      // nút Thuyết minh, đã đóng hết bản vẽ
            Database db = doc.Database; int n = 0, co = 0; double sai = 0.002 / HeSoMet(db);
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference; if (br == null) continue;
                    Dictionary<string, string> x = TT_DocXData(br); string k, xy;
                    if (!x.TryGetValue(TT_DR_DEN, out k) || k != PhienDoRoi.DauBanVe || !x.TryGetValue(TT_DR_XY, out xy)) continue;
                    co++;
                    double[] c = xy.Split(';').Select(s => double.Parse(s, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                    if (Math.Abs(br.Position.X - c[0]) > sai || Math.Abs(br.Position.Y - c[1]) > sai) n++;
                }
                tr.Commit();
            }
            return n > 0 || !caXoa || ttDrLanVe != PhienDoRoi.DauBanVe ? n : Math.Abs(co - ttDrSoVe);
        }

        /// Xoá mọi bảng độ rọi nói tới một trong các bản đồ khoa (bảng vẽ từ bản trước chưa ghi dấu bản đồ thì theo tên tầng). Trả về chỗ của bảng trên cùng; mat: bảng bị xoá có cả bản đồ ngoài khoa.
        static Point3d? TT_DrXoaBang(Database db, Transaction tr, string ten, List<string> khoa, out bool mat)
        {
            Point3d? cu = null; mat = false; List<ObjectId> xoa = new List<ObjectId>();
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                Table t = tr.GetObject(id, OpenMode.ForRead) as Table; string v; if (t == null) continue;
                Dictionary<string, string> x = TT_DocXData(t);
                if (!x.TryGetValue(TT_DR_BANG, out v)) continue;
                List<string> co = new List<string>(); for (int i = 0; x.ContainsKey(TT_DR_BANG + i); i++) co.Add(x[TT_DR_BANG + i]);
                if (co.Count == 0 ? v != ten : !co.Exists(khoa.Contains)) continue;
                if (co.Exists(k => !khoa.Contains(k))) mat = true;
                if (!cu.HasValue || t.Position.Y > cu.Value.Y) cu = t.Position;
                xoa.Add(id);
            }
            TT_XoaMoKhoa(tr, xoa);
            return cu;
        }

        /// Dấu của bản đồ mặt bằng mb: theo tên tầng, da = dấu đã cấp trong lần vẽ này. Bản đồ cũ cùng tên nằm trong mặt bằng thì nhận lại dấu của nó; cùng tên mà nằm chỗ khác là của nhà khác, không tên cũng vậy: cấp dấu mới.
        static string TT_DrKhoa(Database db, Transaction tr, MatBangMp mb, List<string> da)
        {
            string goc = "17-" + mb.Ten, dau = "17-" + (mb.Ten == "" ? "o" : mb.Ten + "#"); bool moi = mb.Ten == "" || da.Contains(goc);
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference; string k;
                if (br == null) continue;
                Dictionary<string, string> x = TT_DocXData(br);
                if (!x.TryGetValue(TT_MP_DAU, out k) || k != goc && !k.StartsWith(dau, StringComparison.Ordinal) || x.ContainsKey(TT_MP_DAU + "cg") || da.Contains(k)) continue;
                try { double[] h = HopWcs(br.GeometricExtents, Matrix3d.Identity); if (TT_HkTrong(mb.H, new Point2d((h[0] + h[2]) / 2, (h[1] + h[3]) / 2))) return k; } catch (System.Exception) { }
                moi = true;
            }
            return moi ? dau + Guid.NewGuid().ToString("N").Substring(0, 8) : goc;
        }
    }
}
