// Lệnh CAD phép tính 18: PCCC_TT_AMTHANH (quét mặt bằng ⇒ phiên; không có UI ⇒ tính luôn, in KQ + HTML), PCCC_TT_AMTHANH_VE (thiết bị đề xuất, bản đồ mức âm, bảng). C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.AmThanh;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_DAU_AT = "TKPCCC_TT_AMTHANH";                       // khoá trong Document.UserData
        static double[] ttAtCua;                                            // cửa sổ {x0, y0, x1, y1} của lần quét đang giữ, WCS

        [CommandMethod("PCCC_TT_AMTHANH")]
        public void TT_LenhAmThanh() { Chay(TT_AtBoc(TT_AmThanh)); }

        public static string TT_AtTin = "";                             // lý do lệnh vừa chạy bị dừng, trang in ở đầu: người bấm nút trên trang không nhìn dòng lệnh
        static Action TT_AtBoc(Action viec)
        {
            return delegate
            {
                TT_AtTin = "";
                try { viec(); }
                catch (System.Exception ex) { TT_AtTin = "Lệnh vừa rồi chưa chạy xong, số liệu giữ nguyên: " + ex.Message.TrimEnd('.') + "."; throw; }
            };
        }

        static void TT_AmThanh()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            bool coCu = ttAtCua != null && PhienAmThanh.BanVe.Length > 0 && TT_AtCungBanVe(doc);
            Point3d a, b; double[] h;
            if (TT_HoiKhung(ed, "Góc cửa sổ quanh các mặt bằng báo cháy, loa" + (coCu ? " <Enter = cửa sổ lần trước>" : "") + ": ", out a, out b)) h = new double[] { a.X, a.Y, b.X, b.Y };
            else if (coCu) h = ttAtCua;
            else throw new System.Exception("chưa có cửa sổ: chạy lại lệnh, bấm hai góc quanh các mặt bằng cần tính mức âm");
            int so = TT_AtQuet(doc, h);
            ttAtCua = h;
            PhienAmThanh.ThuMucKq = TT_ThuMucKetQua(doc.Database);
            PhienAmThanh.DauBanVe = Guid.NewGuid().ToString("N");
            doc.UserData[TT_DAU_AT] = PhienAmThanh.DauBanVe;
            foreach (string s in PhienAmThanh.CanGan.Concat(PhienAmThanh.LuuY)) ed.WriteMessage("\n[TKPCCC] " + s);
            TT_In(ed, "AMTHANH", "mat_bang=" + PhienAmThanh.Mb.Count + " phong=" + PhienAmThanh.Mb.Sum(m => m.Phong.Count(p => p.DuocKiem)) + " thiet_bi=" + so);
            if (TT_MoUi("18")) return;
            KqAmThanh kq = PhienAmThanh.Tinh();                             // không có UI (accoreconsole)
            TT_In(ed, "AMTHANH_KQ", PhienAmThanh.KqJson(kq));
            TT_AtInThieu(ed, kq);
            if (kq.So == null) return;
            BanDoAt.GanAnh(kq);
            TT_In(ed, "HTML", PhienAmThanh.GhiThuyetMinh(kq, PhienAmThanh.ThuMucKq));
        }

        /// Số liệu đang giữ dùng được cho doc: chưa quét lần nào, hoặc quét từ chính bản vẽ đó (đã lưu tên khác: tên của phiên đổi theo).
        public static bool TT_AtCungBanVe(Document doc)
        {
            if (PhienAmThanh.BanVe.Length == 0) return true;
            if (!TT_CungBanVe(doc, TT_DAU_AT, PhienAmThanh.DauBanVe, PhienAmThanh.BanVe)) return false;
            foreach (string k in PhienAmThanh.DaVe.Keys.Where(x => TT_AtBlock(doc.Database, x).IsNull).ToList()) PhienAmThanh.DaVe.Remove(k);   // đã xoá, đã Undo: lại là chưa vẽ
            if (PhienAmThanh.KhacBanVe(doc.Name)) { PhienAmThanh.BanVe = doc.Name; PhienAmThanh.ThuMucKq = TT_ThuMucKetQua(doc.Database); }
            return true;
        }

        static void TT_AtInThieu(Editor ed, KqAmThanh kq) { foreach (string l in kq.Loi) ed.WriteMessage("\n[TKPCCC] Chưa tính được: " + l); }

        [CommandMethod("PCCC_TT_AMTHANH_VE")]
        public void TT_LenhAmThanhVe() { Chay(TT_AtBoc(TT_AmThanhVe)); }

        static void TT_AmThanhVe()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            if (PhienAmThanh.BanVe.Length == 0) throw new System.Exception("chưa có mặt bằng nào: quét bằng PCCC_TT_AMTHANH trước");
            if (!TT_AtCungBanVe(doc)) throw new System.Exception("số liệu âm thanh quét từ bản vẽ khác (" + PhienAmThanh.BanVe + "): quét lại bằng PCCC_TT_AMTHANH");
            int doi = TT_AtDoiCho(db);
            if (doi > 0) throw new System.Exception(doi + " thiết bị đề xuất đã được dời sau lần vẽ trước mà kết quả đang giữ còn tính ở chỗ cũ. Quét lại bằng PCCC_TT_AMTHANH (Enter = cửa sổ lần trước) rồi vẽ: thiết bị giữ nguyên chỗ bạn dời");
            KqAmThanh kq = PhienAmThanh.Tinh();
            if (kq.So == null) { TT_AtInThieu(ed, kq); return; }
            bool enter;
            Point3d goc = TT_HoiDiem(ed, "Điểm chèn bảng (góc trên trái): ", false, out enter);
            KiemDonVi(doc);
            double cao = 0.25 / HeSoMet(db);                                // chữ in 2,5 mm ở tỉ lệ 1/100, như PCCC_BANG
            cao = TT_HoiSo(ed, "Chiều cao chữ (đơn vị bản vẽ) <" + SoVn.VietGon(cao, 6) + ">: ", "", cao, false, 1e-6, double.NaN);
            string ten = PhienAmThanh.Tim(PhienAmThanh.Ts, "AT_TEN").GiaTri.Trim();
            foreach (BangKq b in kq.So.Bang) b.Ten = "MỨC ÂM BÁO CHÁY, LOA — " + ten + ": " + b.Ten;
            FileDanhMuc dm = DocDanhMuc();
            if (PhienAmThanh.Mb.Exists(m => m.Nguon.Exists(g => g.DeXuat))) { DamBaoThuVien(dm); NapBlock(db, dm, false); }
            int[] dx, bd; int bang, xoa; Dictionary<string, NguonAm> daVe = new Dictionary<string, NguonAm>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                dx = TT_AtVeDeXuat(db, tr, dm, daVe);
                xoa = TT_XoaTheoDau(db, tr, "amthanh", ten);
                bang = TT_VeCacBang(db, tr, kq.So.Bang, goc, cao, "PCCC_TT_BANG", new Dictionary<string, string> { { "amthanh", ten } });
                double day = goc.Y;                                         // chú giải bản đồ nằm dưới các bảng: chỗ trống người dùng đã chọn, không đè trục, tên bản vẽ
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    Table t = tr.GetObject(id, OpenMode.ForRead) as Table; string v;
                    if (t != null && TT_DocXData(t).TryGetValue("amthanh", out v) && v == ten) day = Math.Min(day, t.Position.Y - t.Height);
                }
                bd = TT_AtVeBanDo(db, tr, kq, new Point2d(goc.X, day - 1 / HeSoMet(db)));
                tr.Commit();
            }
            PhienAmThanh.DaVe.Clear(); foreach (KeyValuePair<string, NguonAm> d in daVe) PhienAmThanh.DaVe[d.Key] = d.Value;
            TT_In(ed, "AMTHANH_VE", "ban_do=" + bd[0] + " de_xuat=" + dx[0] + " xoa_de_xuat=" + dx[1] + " bang=" + bang + " xoa_bang=" + xoa);
            if (bd[1] == 1) ed.WriteMessage("\n[TKPCCC] Bản đồ của loa nằm chồng lên bản đồ của chuông nên layer PCCC_TT_AT_LOA đang đóng băng: muốn xem loa thì đóng băng PCCC_TT_AT_COI, mở PCCC_TT_AT_LOA.");
            if (xoa > 0) ed.WriteMessage("\n[TKPCCC] Đã thay các bảng cũ cùng tên \"" + ten + "\". Muốn giữ bảng của mặt bằng khác thì đổi ô Tên bảng ở thẻ Tham số trước khi vẽ.");
            if (dx[2] > 0) ed.WriteMessage("\n[TKPCCC] " + dx[2] + " thiết bị chép thêm từ thiết bị đề xuất chưa được tính, giữ nguyên trên bản vẽ: quét lại bằng PCCC_TT_AMTHANH để tính cả chúng.");
            if (dx[0] > 0) ed.WriteMessage("\n[TKPCCC] Đã đặt " + dx[0] + " thiết bị đề xuất. Dời, xoá cái nào thì quét lại bằng PCCC_TT_AMTHANH (Enter = cửa sổ lần trước).");
        }
    }
}
