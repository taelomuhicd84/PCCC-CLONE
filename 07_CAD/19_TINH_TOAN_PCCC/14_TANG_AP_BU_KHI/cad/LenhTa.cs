// Lệnh CAD phép tính 14: PCCC_TT_TANGAP (quét mặt bằng ⇒ các hệ tăng áp, bù khí ⇒ phiên; không có UI ⇒ tính luôn, in KQ + HTML), PCCC_TT_TANGAP_VE (VeTa.cs). C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.MoPhong;
using TKPCCC.TinhToan.TangAp;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_DAU_TA = "TKPCCC_TT_TANGAP";                    // khoá trong Document.UserData
        const int TT_TA_LUOT = 100;                                     // trần số lần hỏi điểm: kịch bản sai không quay vòng mãi
        static double[] ttTaCua;                                        // cửa sổ quét lần trước, WCS

        [CommandMethod("PCCC_TT_TANGAP")]
        public void TT_LenhTangAp() { Chay(TT_TaBoc(TT_TangAp)); }
        [CommandMethod("PCCC_TT_TANGAP_VE")]
        public void TT_LenhTangApVe() { Chay(TT_TaBoc(TT_TangApVe)); }

        public static string TT_TaTin = "";                             // lý do lệnh vừa chạy không ra số mới, trang in ở đầu: người bấm nút trên trang không nhìn dòng lệnh
        static Action TT_TaBoc(Action viec)
        {
            return delegate
            {
                TT_TaTin = "";
                try { viec(); }
                catch (System.Exception ex) { TT_TaTin = "Lệnh vừa rồi chưa chạy xong, số liệu giữ nguyên: " + ex.Message.TrimEnd('.') + "."; throw; }
            };
        }

        /// Số liệu tăng áp đang giữ dùng được cho doc (y nghĩa TT_AcQuyCungBanVe).
        public static bool TT_TaCungBanVe(Document doc)
        {
            if (PhienTangAp.BanVe.Length == 0) return true;
            if (!TT_CungBanVe(doc, TT_DAU_TA, PhienTangAp.DauBanVe, PhienTangAp.BanVe)) return false;
            if (PhienTangAp.KhacBanVe(doc.Name)) { PhienTangAp.BanVe = doc.Name; PhienTangAp.ThuMucKq = TT_ThuMucKetQua(doc.Database); }
            return true;
        }

        static void TT_TangAp()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            bool cung = TT_TaCungBanVe(doc) && PhienTangAp.BanVe.Length > 0;
            List<TT_BamTa> bamCu = ttTaBam; List<TT_NhoTa> nhoCu = ttTaNho; double[] cuaCu = ttTaCua; bool xong = false, daVe = false;
            ttTaBam = cung ? bamCu.ToList() : new List<TT_BamTa>(); if (!cung) { ttTaNho = new List<TT_NhoTa>(); ttTaCua = null; }
            ttTaCung = cung;
            try { TT_TaHoi(doc, ref daVe); xong = true; }
            finally
            {
                if (!xong)                                              // Esc, lỗi: lần quét sau không được theo các lần bấm của lượt bỏ dở
                {
                    ttTaBam = bamCu; ttTaNho = nhoCu; ttTaCua = cuaCu;
                    if (daVe) ed.WriteMessage("\n[TKPCCC] Vùng máy vừa vẽ trên layer " + LAYER_VUNG + " vẫn còn trên bản vẽ, không cần thì xoá; các lần bấm của lượt này đã bỏ.");
                }
            }
        }

        static void TT_TaHoi(Document doc, ref bool daVe)
        {
            Editor ed = doc.Editor; Database db = doc.Database;
            Point3d a, b; double[] h = ttTaCua;
            if (TT_HoiKhung(ed, "Góc cửa sổ quanh các mặt bằng" + (h != null ? " <Enter = cửa sổ lần trước>" : "") + ": ", out a, out b)) h = new double[] { a.X, a.Y, b.X, b.Y };
            else if (h == null) throw new System.Exception("chưa có cửa sổ: chạy lại lệnh, bấm hai góc quanh các mặt bằng");
            List<string> luuY, ke; List<TT_TangTa> ds; List<HeTa> quet;
            TT_TaQuet(doc, h, ref daVe, out ds, out luuY, out ke, out quet);
            for (int luot = 0; luot < TT_TA_LUOT; luot++)
            {
                foreach (string s in ke) ed.WriteMessage("\n[TKPCCC] " + s);
                if (quet.Count == 0) ed.WriteMessage("\n[TKPCCC] Máy chưa nhận được buồng nào cần tăng áp: bấm vào trong từng buồng thang, giếng thang máy, khoang đệm.");
                bool enter;
                Point3d p = TT_HoiDiem(ed, "Bấm vào buồng máy nhận thiếu để thêm, buồng đã nhận để bỏ <Enter = đủ>: ", true, out enter);
                if (enter) break;
                double m = ds[0].Mb.M; TT_TangTa t;
                TT_BamTa bam = new TT_BamTa { X = p.X * m, Y = p.Y * m };
                TT_PhTa ph = TT_TaTaiWcs(ds, bam.X, bam.Y, out t);
                if (t == null) { ed.WriteMessage("\n[TKPCCC] Điểm bấm nằm ngoài cửa sổ quét."); continue; }
                bool dung = ph == null && TT_TaVungTai(doc, p, m); daVe |= dung;
                if (ph == null && !dung) continue;
                bool dangCo = ph != null && quet.Exists(x => ttTaNho.Exists(n => n.Cha == "" && n.Khoa == x.Khoa && Math.Abs(n.X - ph.X - t.Mb.GocX) + Math.Abs(n.Y - ph.Y - t.Mb.GocY) < 0.01));
                if (!dangCo)
                {
                    string doan = ph == null || ph.Loai == null ? "Dem" : ph.Loai == LoaiHe.BuongThang ? "Thang" : ph.Loai == LoaiHe.GiengThang ? "Gieng" : "Dem";
                    string k = TT_HoiTu(ed, "Đây là buồng thang bộ, giếng thang máy hay khoang đệm", new string[] { "Thang", "Gieng", "Dem" }, doan);
                    bam.Loai = k == "Thang" ? LoaiHe.BuongThang : k == "Gieng" ? LoaiHe.GiengThang : LoaiHe.KhoangDem;
                }
                ttTaBam.RemoveAll(x => ph != null && ph.P.Trong(x.X - t.Mb.GocX, x.Y - t.Mb.GocY)); // bấm lại cùng buồng: theo lần sau
                ttTaBam.Add(bam);
                if (dung) TT_TaQuet(doc, h, ref daVe, out ds, out luuY, out ke, out quet); else { ke = new List<string>(); quet = TT_TaLap(ds, ke); }
            }
            if (quet.Count == 0) { TT_TaTin = "Lần quét vừa rồi không thấy buồng thang, giếng thang máy, khoang đệm nào cần tăng áp: số liệu giữ nguyên. " + string.Join(" ", ke) + " " + string.Join(" ", luuY); ed.WriteMessage("\n[TKPCCC] Không có hệ nào: số liệu giữ nguyên."); return; }

            bool cung13 = TT_HkCungBanVe(doc);
            if (cung13) PhienTangAp.ThemBuKhi(doc.Name, quet);
            PhienTangAp.DatQuet(doc.Name, quet);
            HeTa bu = PhienTangAp.BuKhiDangMo();
            string lyDo = bu == null ? "chưa tính hút khói ở phép tính 13" : PhienTangAp.LayTuHutKhoi(bu);
            if (bu != null && Hk.Chu(bu.Ts, "TA_LH") == "") { PhienTangAp.He.Remove(bu); bu = null; }
            if (bu == null) ke.Add("Chưa lập hệ bù khí: " + lyDo.TrimEnd('.') + ". Có hút khói thì bấm Thêm hệ, gõ lưu lượng khói hút.");
            else ke.Add(bu.Ten() + ": lưu lượng khói hút " + Hk.Chu(bu.Ts, "TA_LH") + " m³/h " + (lyDo == "" ? "lấy từ phép tính 13." : "giữ số cũ, " + lyDo + "."));
            List<string> chua = cung13 ? PhienTangAp.ChuaBuKhi() : new List<string>(); if (bu != null) chua.Remove(PhienHutKhoi.TenHe());
            if (chua.Count > 0) ke.Add("Hệ hút khói ở phép tính 13 chưa có hệ bù khí: " + string.Join(", ", chua) + ". Mở từng hệ ở phép tính 13 rồi quét lại ở đây.");
            ttTaCua = h;
            PhienTangAp.ThuMucKq = TT_ThuMucKetQua(db);
            PhienTangAp.DauBanVe = Guid.NewGuid().ToString("N");
            doc.UserData[TT_DAU_TA] = PhienTangAp.DauBanVe;
            foreach (string s in PhienTangAp.LuuY) ed.WriteMessage("\n[TKPCCC] " + s);
            PhienTangAp.LuuY.AddRange(ke); PhienTangAp.LuuY.AddRange(luuY);
            TT_In(ed, "TANGAP", "mat_bang=" + ds.Count + " he=" + PhienTangAp.He.Count + " cua=" + PhienTangAp.He.Sum(x => x.Cua.Count));
            if (TT_MoUi("14")) return;
            KqPhienTa kq = PhienTangAp.Tinh();                          // không có UI (accoreconsole)
            TT_In(ed, "TANGAP_KQ", PhienTangAp.KqJson(kq));
            foreach (string l in kq.Loi) ed.WriteMessage("\n[TKPCCC] Chưa tính được: " + l);
            if (kq.Loi.Count == 0) TT_In(ed, "HTML", PhienTangAp.GhiThuyetMinh(kq));
        }

        static void TT_TaQuet(Document doc, double[] h, ref bool daVe, out List<TT_TangTa> ds, out List<string> luuY, out List<string> ke, out List<HeTa> quet)
        {
            luuY = new List<string>(); ke = new List<string>();
            HashSet<ObjectId> truoc = TT_TaVungCo(doc.Database);
            List<MatBangMp> mb;
            try { mb = TT_MpQuet(doc, h, luuY); } finally { daVe |= !TT_TaVungCo(doc.Database).SetEquals(truoc); }
            // câu của nền chung về tia sáng, âm: không dính tới phép tính 14
            luuY.RemoveAll(s => s.Contains("ánh sáng và âm") || s.Contains("kết quả là của MỘT tầng") || s.Contains("đang coi là cửa đóng"));
            foreach (string s in luuY) doc.Editor.WriteMessage("\n[TKPCCC] " + s);
            int cu = luuY.Count;
            ds = TT_TaDoc(doc.Database, mb, luuY);
            foreach (string s in luuY.Skip(cu)) doc.Editor.WriteMessage("\n[TKPCCC] " + s);
            quet = TT_TaLap(ds, ke);
        }

        /// Các đối tượng trên layer PCCC_VUNG.
        static HashSet<ObjectId> TT_TaVungCo(Database db)
        {
            HashSet<ObjectId> d = new HashSet<ObjectId>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead))
                    if (string.Equals(((Entity)tr.GetObject(id, OpenMode.ForRead)).Layer, LAYER_VUNG, StringComparison.OrdinalIgnoreCase)) d.Add(id);
                tr.Commit();
            }
            return d;
        }

        /// Chỗ bấm chưa có vùng: dựng vùng quanh điểm như PCCC_TT_HUTKHOI, vẽ trên layer PCCC_VUNG để lần quét sau đọc được. false: không dựng được, đã báo.
        static bool TT_TaVungTai(Document doc, Point3d p, double m)
        {
            Database db = doc.Database; string lyDo; List<Point2d> d; double leM; int khep, nhap; Point2d q = new Point2d(p.X, p.Y);
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                NenKhoi nk = NenKhoiQuanhDiem(db, tr, false, new List<Point3d> { p }, out leM);
                d = VungKhoiGon(nk, leM, q, out khep, out nhap, out lyDo) ?? VungTaiDiem(db, tr, q, HO_CUA_M / m, out lyDo);
                if (d != null) VeTam(tr, (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite), PlVung(d, db.Clayer), DamBaoLayer(db, tr, LAYER_VUNG, 1));
                tr.Commit();
            }
            doc.Editor.WriteMessage(d == null ? "\n[TKPCCC] Không ra buồng ở điểm này: " + lyDo + ". Vẽ polyline kín quanh buồng trên layer " + LAYER_VUNG + " rồi chạy lại."
                : "\n[TKPCCC] Đã vẽ vùng " + SoVn.VietGon(Math.Abs(DienTichDaGiac(d)) * m * m, 1) + " m² trên layer " + LAYER_VUNG + ".");
            return d != null;
        }
    }
}
