// Lệnh CAD phép tính 17: PCCC_TT_DOROI (hai góc quanh các mặt bằng ⇒ phòng, đèn, biển, lối ra ⇒ phiên; không có UI ⇒ tính, đề xuất đèn, in KQ + HTML). Vẽ: VeDr.cs. C# 5.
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
        const string TT_DAU_DOROI = "TKPCCC_TT_DOROI"; // khoá trong Document.UserData
        static double[] ttDrCua;                         // cửa sổ quét lần trước của phiên, WCS, đơn vị bản vẽ

        public static string TT_DrTin = "";              // lý do lệnh vừa chạy dừng giữa chừng, trang in ở đầu

        [CommandMethod("PCCC_TT_DOROI")]
        public void TT_LenhDoRoi() { Chay(TT_Boc(TT_DoRoi, s => TT_DrTin = s)); }

        static void TT_DoRoi()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            bool cung = TT_DrCungBanVe(doc), coCu = ttDrCua != null && cung && PhienDoRoi.BanVe.Length > 0;
            Point3d a, b; double[] h;
            if (TT_HoiKhung(ed, "Góc cửa sổ quanh các mặt bằng có đèn sự cố, exit" + (coCu ? " <Enter = cửa sổ lần trước>" : "") + ": ", out a, out b)) h = new double[] { a.X, a.Y, b.X, b.Y };
            else if (coCu) h = ttDrCua;
            else throw new System.Exception("chưa có cửa sổ: chạy lại lệnh, bấm hai góc quanh các mặt bằng cần tính độ rọi");
            KiemDonVi(doc);
            List<string> luuY = new List<string>();
            List<MatBangMp> ds = TT_MpQuet(doc, h, luuY);
            TT_MpThietBi(doc, ds, ma => TT_DrLaDen(ma) || TT_DrLaBien(ma) || TT_DrLaPhuongTien(ma), luuY);
            // Bản vẽ khác thì DatQuet bỏ tham số cũ: lưới phải theo bước mặc định, không theo bước gõ cho bản vẽ trước
            double buoc = cung ? PhienDoRoi.BuocLuoi() : SoVn.DocSoNhap(PhienDoRoi.Tim(PhienDoRoi.TaoMacDinh(), "DR_BUOC").GiaTri);
            List<TbMp> tb = ds.SelectMany(mb => mb.Tb).ToList(); int soDen = tb.Count(t => TT_DrLaDen(t.Ma)), soBien = tb.Count(t => TT_DrLaBien(t.Ma));
            FileDanhMuc dm = DocDanhMuc();
            List<LoaiDen> loai = tb.Where(t => TT_DrLaDen(t.Ma)).Select(t => t.Ma).DefaultIfEmpty("DEN_SUCO").Distinct(StringComparer.OrdinalIgnoreCase).Select(delegate(string ma)
            {
                VatTu v = TimMa(dm, ma); string k = PhienDoRoi.KHOA + ma;
                return new LoaiDen { Ma = ma, Ten = ThuVienDen.TenNho(CaiDat.Doc(k + "_ten", ""), v == null ? ma : v.ten), Phi = CaiDat.Doc(k + "_phi", ""), Beta = CaiDat.Doc(k + "_beta", ""), I0 = CaiDat.Doc(k + "_i0", ""), Bang = CaiDat.Doc(k + "_bang", "") };
            }).ToList();
            List<string> nghi = TT_DrNghi(db, h);
            List<PhongDr> phong = TT_DrPhong(ds, buoc); // sau cùng: từ đây tới DatQuet không còn chỗ nào dừng giữa chừng

            PhienDoRoi.DatQuet(doc.Name, phong, loai);
            ttDrCua = h;
            PhienDoRoi.ThuMucKq = TT_ThuMucKetQua(db);
            PhienDoRoi.DauBanVe = Guid.NewGuid().ToString("N");
            doc.UserData[TT_DAU_DOROI] = PhienDoRoi.DauBanVe;
            if (nghi.Count > 0) PhienDoRoi.LuuY.Insert(0, (soDen == 0 ? "KHÔNG THẤY ĐÈN SỰ CỐ NÀO. " : "") + "Block giống đèn mà chưa có mã, đang KHÔNG tính: " + string.Join("; ", nghi) + ". Gán mã bằng PCCC_GAN rồi quét lại." + (nghi.Exists(s => s.Contains(TT_DR_TRONG)) ? " Đèn nằm trong block khác thì PCCC_GAN không bấm tới được: chèn riêng một bản của block đèn ra chỗ trống bằng INSERT, gán mã cho bản đó rồi xoá đi, mã theo tên block nên các đèn bên trong cũng nhận." : ""));
            else if (soDen == 0) PhienDoRoi.LuuY.Insert(0, "Không thấy đèn sự cố nào, cũng không thấy block nào giống đèn. Bản vẽ có đèn thì gán mã DEN_SUCO cho block đó bằng PCCC_GAN rồi quét lại; chưa có thì bấm đề xuất.");
            PhienDoRoi.LuuY.AddRange(luuY);
            int ngoai = tb.Count(t => TT_DrLaDen(t.Ma) && t.Phong < 0);
            if (ngoai > 0) PhienDoRoi.LuuY.Add(ngoai + " đèn sự cố nằm ở chỗ không nhận ra phòng, độ rọi chỗ đó CHƯA TÍNH: vẽ polyline kín quanh sảnh, hành lang, buồng thang đó trên layer " + LAYER_VUNG + " rồi quét lại.");
            foreach (string s in PhienDoRoi.LuuY) ed.WriteMessage("\n[TKPCCC] " + s);
            TT_In(ed, "DOROI", "mat_bang=" + ds.Count + " phong=" + phong.Count + " den=" + soDen + " bien=" + soBien + " phuong_tien=" + (tb.Count - soDen - soBien) + " nghi=" + nghi.Count);
            if (TT_MoUi("17")) return;

            KqDoRoi kq = PhienDoRoi.Tinh(); // không có UI (accoreconsole)
            TT_In(ed, "DOROI_KQ", PhienDoRoi.KqJson(kq));
            if (kq.So == null) { TT_DrInThieu(ed, kq); return; }
            PhienDoRoi.DeXuat();
            foreach (string s in PhienDoRoi.LuuY) ed.WriteMessage("\n[TKPCCC] " + s);
            if (PhienDoRoi.Phong.Exists(p => p.DeXuat.Count > 0)) { kq = PhienDoRoi.Tinh(); TT_In(ed, "DOROI_DX", PhienDoRoi.KqJson(kq)); }
            BanDoDr.GanAnh(kq);
            TT_In(ed, "HTML", PhienDoRoi.GhiThuyetMinh(kq, PhienDoRoi.ThuMucKq));
        }

        static void TT_DrInThieu(Editor ed, KqDoRoi kq) { foreach (string l in kq.Loi) ed.WriteMessage("\n[TKPCCC] Chưa tính được: " + l); }

        /// Số liệu độ rọi đang giữ dùng được cho doc: chưa quét lần nào, hoặc quét từ chính bản vẽ đó (đã lưu tên khác: tên của phiên đổi theo).
        public static bool TT_DrCungBanVe(Document doc)
        {
            if (PhienDoRoi.BanVe.Length == 0) return true;
            if (!TT_CungBanVe(doc, TT_DAU_DOROI, PhienDoRoi.DauBanVe, PhienDoRoi.BanVe)) return false;
            if (PhienDoRoi.KhacBanVe(doc.Name)) { PhienDoRoi.BanVe = doc.Name; PhienDoRoi.ThuMucKq = TT_ThuMucKetQua(doc.Database); }
            return true;
        }
    }
}
