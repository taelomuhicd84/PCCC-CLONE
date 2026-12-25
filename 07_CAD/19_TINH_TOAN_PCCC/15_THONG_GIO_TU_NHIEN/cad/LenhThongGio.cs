// Lệnh CAD phép tính 15: PCCC_TT_THONGGIO (chọn vùng ⇒ tên, diện tích sàn vào phiên; không có UI ⇒ tính luôn, in KQ + HTML), PCCC_TT_THONGGIO_BANG (vẽ bảng + hình mặt cắt). C# 5.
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
using TKPCCC.TinhToan.ThongGio;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_DAU_TG = "TKPCCC_TT_THONGGIO"; // khoá trong Document.UserData
        /// Tâm khu vực đã chọn của từng cách tính, "x;y" theo m, làm tròn 0,1; "" = số gõ tay. Vào khoá vẽ lại: hai phòng trùng tên hoặc không tên giữ hai bảng.
        public static readonly string[] TT_TgTam = { "", "" };

        [CommandMethod("PCCC_TT_THONGGIO")]
        public void TT_LenhThongGio() { Chay(TT_ThongGio); }
        [CommandMethod("PCCC_TT_THONGGIO_BANG")]
        public void TT_LenhThongGioBang() { Chay(TT_ThongGioBang); }

        /// Số liệu thông gió đang giữ dùng được cho doc (y nghĩa TT_AcQuyCungBanVe).
        public static bool TT_TgCungBanVe(Document doc)
        {
            if (PhienThongGio.BanVe.Length == 0) return true;
            if (!TT_CungBanVe(doc, TT_DAU_TG, PhienThongGio.DauBanVe, PhienThongGio.BanVe)) return false;
            if (PhienThongGio.KhacBanVe(doc.Name)) { PhienThongGio.BanVe = doc.Name; PhienThongGio.ThuMucKq = TT_ThuMucKetQua(doc.Database); }
            return true;
        }

        static void TT_ThongGio()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            TT_CanModel(ed);
            KiemDonVi(doc);
            double m = HeSoMet(db);
            List<TT_VungHk> ds = TT_TgHoiVung(ed, db, m);
            if (ds.Count == 0)
            {
                ed.WriteMessage("\n[TKPCCC] Không chọn vùng nào: số liệu giữ nguyên.");
                TT_MoUi("15");
                return;
            }
            string[] phong; double a = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                phong = TT_HkTenPhong(db, tr, ds, m);
                tr.Commit();
            }
            foreach (TT_VungHk v in ds) a += v.Con();
            TT_TgCungBanVe(doc); // bản vẽ đã lưu tên khác: đổi tên phiên trước, không thì DatVung coi là bản vẽ khác và bỏ hết số gõ tay
            int cach = PhienThongGio.Cach; string oTen = cach == PhienThongGio.NFPA ? "TGB_TEN" : "TGA_TEN";
            bool khac = PhienThongGio.KhacBanVe(doc.Name), giu = !khac && phong.All(s => TT_HK_KHONG_TEN.IsMatch(s)) && PhienThongGio.Tim(cach, oTen).Nguon == NguonSo.Nhap;
            PhienThongGio.DatVung(doc.Name, giu ? "" : string.Join(" + ", phong), a); // tên rỗng: giữ tên người dùng gõ
            string ten = PhienThongGio.Tim(cach, oTen).GiaTri;
            if (khac) TT_TgTam[0] = TT_TgTam[1] = "";
            List<Point2d> dinh = ds.SelectMany(v => v.D).ToList();
            TT_TgTam[cach] = string.Format(CultureInfo.InvariantCulture, "{0:0.0};{1:0.0}", (dinh.Min(p => p.X) + dinh.Max(p => p.X)) / 2 * m, (dinh.Min(p => p.Y) + dinh.Max(p => p.Y)) / 2 * m);
            if (phong.Any(s => TT_HK_KHONG_TEN.IsMatch(s)))
                PhienThongGio.LuuY.Add((ds.Count > 1 ? "Có vùng" : "Vùng vừa chọn") + " không có chữ tên trong bản vẽ: " + (giu ? "giữ tên bạn đã gõ" : "tạm đặt tên") + " \"" + ten + "\", " + (giu ? "là khu vực khác thì " : "") + "đặt lại tên ở dòng Cụ thể.");
            if (TT_HK_TCVN3.IsMatch(ten)) PhienThongGio.LuuY.Add("Tên khu vực \"" + ten + "\" gõ bằng font cũ (TCVN3), máy không đọc được: sửa lại ở dòng Cụ thể.");
            PhienThongGio.ThuMucKq = TT_ThuMucKetQua(db);
            PhienThongGio.DauBanVe = Guid.NewGuid().ToString("N");
            doc.UserData[TT_DAU_TG] = PhienThongGio.DauBanVe;
            foreach (string s in PhienThongGio.LuuY) ed.WriteMessage("\n[TKPCCC] " + s);
            TT_In(ed, "THONGGIO", "vung=" + ds.Count + " a=" + SoVn.Inv(a, 2) + " cach=" + cach + " ten=" + ten);
            if (TT_MoUi("15")) return;
            KqTg kq = PhienThongGio.Tinh(cach); // không có UI (accoreconsole)
            TT_In(ed, "THONGGIO_KQ", PhienThongGio.KqJson(kq));
            if (kq.Loi.Count > 0) TT_InLoiTg(ed, kq);
            else TT_In(ed, "HTML", PhienThongGio.GhiThuyetMinh(kq));
        }

        /// Hỏi vùng như PCCC_TT_HUTKHOI (LenhHutKhoi.cs, TT_HutKhoi: sửa cách nhận phòng thì sửa cả hai chỗ), không hỏi quạt. Rỗng = Enter ngay.
        static List<TT_VungHk> TT_TgHoiVung(Editor ed, Database db, double m)
        {
            List<TT_VungHk> ds = new List<TT_VungHk>();
            for (int luot = 0; luot < TT_HK_LUOT; luot++)
            {
                PromptPointOptions o = new PromptPointOptions("\nBấm vào phòng cần tính thông gió tự nhiên <Enter = xong>"); // AutoCAD tự nối " [Chon]: "
                o.Keywords.Add("Chon");
                o.AllowNone = true;
                PromptPointResult r = ed.GetPoint(o);
                if (r.Status == PromptStatus.None) break;
                if (r.Status == PromptStatus.Keyword) { TT_HkChonVung(ed, db, ds, m); continue; }
                if (r.Status != PromptStatus.OK) throw new System.Exception("đã huỷ, số liệu giữ nguyên");
                Point3d p = r.Value.TransformBy(ed.CurrentUserCoordinateSystem);
                Point2d q = new Point2d(p.X, p.Y);
                string lyDo = ""; List<Point2d> d; NenKhoi nk; double leM = 0; int khep, nhap;
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    // Khối cứng trước, không ra mới dùng mặt kín nhỏ nhất quanh điểm (có thể chỉ là một ô vụn của nét đồ đạc)
                    nk = CachVung() == "cu" ? null : NenKhoiQuanhDiem(db, tr, false, new List<Point3d> { p }, out leM);
                    d = nk == null ? null : VungKhoiGon(nk, leM, q, out khep, out nhap, out lyDo);
                    if (d == null) { nk = null; d = VungTaiDiem(db, tr, q, HO_CUA_M / m, out lyDo); }
                    tr.Commit();
                }
                if (d == null) { ed.WriteMessage("\n[TKPCCC] Không ra phòng ở điểm này: " + lyDo + ". Gõ C để chọn polyline kín."); continue; }
                TT_HkThemVung(ed, ds, d, Math.Abs(DienTichDaGiac(d)) * m * m, m);
                if (nk != null && ds.Count > 0 && ds[ds.Count - 1].D == d) TT_HkGop(ed, ds, nk);
            }
            return ds;
        }

        static void TT_InLoiTg(Editor ed, KqTg kq)
        {
            foreach (string l in kq.Loi) ed.WriteMessage("\n[TKPCCC] Chưa tính được: " + l);
        }

        static void TT_ThongGioBang()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            if (!TT_TgCungBanVe(doc))
            { ed.WriteMessage("\n[TKPCCC] Lỗi: số liệu thông gió tự nhiên chọn từ bản vẽ khác (" + PhienThongGio.BanVe + "): chọn lại vùng bằng PCCC_TT_THONGGIO."); return; }
            KqTg kq = PhienThongGio.Tinh(PhienThongGio.Cach);
            if (kq.Loi.Count > 0) { TT_InLoiTg(ed, kq); return; }
            bool enter;
            Point3d goc = TT_HoiDiem(ed, "Điểm chèn bảng (góc trên trái): ", false, out enter);
            KiemDonVi(doc);
            double m = HeSoMet(db), cao = 0.25 / m; // chữ in 2,5 mm ở tỉ lệ 1/100, như PCCC_BANG
            cao = TT_HoiSo(ed, "Chiều cao chữ (đơn vị bản vẽ) <" + SoVn.VietGon(cao, 6) + ">: ", "", cao, false, 1e-6, double.NaN);
            // XData cắt ở 255 ký tự: tên nối từ nhiều phòng dài hơn thì rút gọn, thêm mã băm để hai tên khác nhau vẫn khác dấu
            string ten = kq.Ten.Trim(), khoa = kq.Cach + "|" + (ten.Length <= 200 ? ten : ten.Substring(0, 180) + "#" + ten.GetHashCode());
            if (TT_TgTam[kq.Cach] != "") khoa += "|" + TT_TgTam[kq.Cach];
            Dictionary<string, string> dau = new Dictionary<string, string>();
            dau["thonggio"] = khoa;
            HinhPhang h = kq.Hinh;
            BangKq bang = PhienThongGio.Bang(kq);
            foreach (string[] o in bang.Hang) for (int i = 0; i < o.Length; i++) o[i] = o[i].TrimStart('=', ' '); // ô Table mở đầu bằng "=" bị hiểu là công thức, in ra ####
            int xoa, ve;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                xoa = TT_XoaTheoDau(db, tr, "thonggio", khoa);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForWrite);
                ObjectId lop = TT_DamBaoLayerSoDo(db, tr, "PCCC_TT_BANG", 7, LineWeight.ByLineWeightDefault, "Continuous");
                Table t = (Table)tr.GetObject(TT_VeBang(db, tr, ms, bang, goc, cao, lop, dau), OpenMode.ForRead);
                double k = cao * m / h.Chu[0].Cao; // hình dàn theo mét thật, mọi chữ cùng một cỡ ⇒ phóng cho bằng chữ của bảng
                foreach (NetPhang n in h.Net) { n.Day *= k; foreach (double[] d in n.Dinh) { d[0] *= k; d[1] *= k; } }
                foreach (ChuPhang c in h.Chu) { c.U *= k; c.V *= k; c.Cao *= k; }
                double[] b = h.Hop();
                Extents3d hop;
                ve = TT_VeHinhPhang(db, tr, h, new Point3d(goc.X + t.Width + 5 * cao, goc.Y - (b[3] - b[1]) / m, 0), cao, dau, out hop);
                tr.Commit();
            }
            if (xoa > 0) ed.WriteMessage("\n[TKPCCC] Đã thay bảng và hình cũ của khu vực \"" + ten + "\" (" + PhienThongGio.CACH[kq.Cach] + ").");
            TT_In(ed, "THONGGIO_BANG", "cach=" + kq.Cach + " bang=1 hinh=" + ve + " xoa=" + xoa);
        }
    }
}
