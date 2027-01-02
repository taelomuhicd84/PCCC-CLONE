// Lệnh CAD phép tính 13: PCCC_TT_HUTKHOI (quét mặt bằng), PCCC_TT_HK_DEXUAT (vẽ tuyến máy đề xuất), PCCC_TT_HK_TUYEN (quét lại tuyến), PCCC_TT_HK_VE (nhãn + bảng). C# 5.
using System;
using System.Collections.Generic;
using System.Globalization;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_DAU_HK = "TKPCCC_TT_HUTKHOI"; // khoá trong Document.UserData
        const int TT_HK_LUOT = 200;                   // trần số lần hỏi điểm: kịch bản sai không quay vòng mãi

        [CommandMethod("PCCC_TT_HUTKHOI")]
        public void TT_LenhHutKhoi() { Chay(TT_HkBoc(TT_HutKhoi)); }
        [CommandMethod("PCCC_TT_HK_DEXUAT")]
        public void TT_LenhHkDeXuat() { Chay(TT_HkBoc(TT_HkDeXuat)); }
        [CommandMethod("PCCC_TT_HK_TUYEN")]
        public void TT_LenhHkTuyen() { Chay(TT_HkBoc(TT_HkTuyen)); }
        [CommandMethod("PCCC_TT_HK_VE")]
        public void TT_LenhHkVe() { Chay(TT_HkBoc(TT_HkVe)); }

        public static string TT_HkTin = "";                             // tin của lệnh vừa chạy, trang in ở đầu: người bấm nút trên trang không nhìn dòng lệnh

        /// Bọc mọi lệnh hút khói: lỗi vẫn in ở dòng lệnh, thêm lên đầu trang.
        static Action TT_HkBoc(Action viec)
        {
            return delegate
            {
                TT_HkTin = "";
                try { viec(); }
                catch (System.Exception ex) { TT_HkTin = ("Lệnh vừa rồi chưa chạy xong: " + ex.Message.TrimEnd('.') + ". " + TT_HkTin).TrimEnd(); throw; } // câu đã bỏ số của bản vẽ kia vẫn phải còn
            };
        }

        /// Số liệu hút khói đang giữ dùng được cho doc (y nghĩa TT_AcQuyCungBanVe).
        public static bool TT_HkCungBanVe(Document doc)
        {
            if (PhienHutKhoi.BanVe.Length == 0) return true;
            if (!TT_CungBanVe(doc, TT_DAU_HK, PhienHutKhoi.DauBanVe, PhienHutKhoi.BanVe)) return false;
            if (PhienHutKhoi.KhacBanVe(doc.Name)) { PhienHutKhoi.BanVe = doc.Name; PhienHutKhoi.ThuMucKq = TT_ThuMucKetQua(doc.Database); }
            return true;
        }

        /// Gắn phiên vào bản vẽ này. Phiên của bản vẽ khác ⇒ bỏ số liệu cũ (có báo); phiên chưa gắn bản vẽ nào ⇒ giữ số đã gõ ở trang.
        static void TT_HkNhanBanVe(Document doc)
        {
            bool cung = TT_HkCungBanVe(doc);
            if (cung && PhienHutKhoi.BanVe.Length > 0) return;
            if (!cung)
            {
                PhienHutKhoi.DatVung(doc.Name, new List<VungHk>(), null);
                TT_HkTin = string.Join(" ", PhienHutKhoi.LuuY.ToArray()); // bỏ số của bản vẽ khác: chỉ báo ở trang và dòng lệnh, hồ sơ của bản vẽ này không nêu tên bản vẽ kia
                if (TT_HkTin != "") doc.Editor.WriteMessage("\n[TKPCCC] " + TT_HkTin);
                PhienHutKhoi.LuuY.Clear();
            }
            PhienHutKhoi.Goc = null; PhienHutKhoi.Tho = null;
            PhienHutKhoi.BanVe = doc.Name;
            PhienHutKhoi.ThuMucKq = TT_ThuMucKetQua(doc.Database);
            PhienHutKhoi.DauBanVe = Guid.NewGuid().ToString("N");
            doc.UserData[TT_DAU_HK] = PhienHutKhoi.DauBanVe;
        }

        static void TT_HkCanCungBanVe(Document doc, string lamGi)
        {
            if (!TT_HkCungBanVe(doc)) throw new System.Exception("số liệu hút khói đang giữ là của bản vẽ khác (" + PhienHutKhoi.BanVe + "): " + lamGi);
        }

        // ---------- quét mặt bằng ----------

        static void TT_HutKhoi()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            TT_CanModel(ed);
            KiemDonVi(doc);
            double m = HeSoMet(db);
            List<TT_VungHk> ds = new List<TT_VungHk>();
            for (int luot = 0; luot < TT_HK_LUOT; luot++)
            {
                PromptPointOptions o = new PromptPointOptions("\nBấm vào phòng cần hút khói <Enter = xong>"); // AutoCAD tự nối " [Chon]: "
                o.Keywords.Add("Chon");
                o.AllowNone = true;
                PromptPointResult r = ed.GetPoint(o);
                if (r.Status == PromptStatus.None) break;
                if (r.Status == PromptStatus.Keyword) { TT_HkChonVung(ed, db, ds, m); continue; }
                if (r.Status != PromptStatus.OK) throw new System.Exception("đã huỷ, bản vẽ không đổi");
                Point3d p = r.Value.TransformBy(ed.CurrentUserCoordinateSystem);
                string lyDo = ""; List<Point2d> d; NenKhoi nk;
                Point2d q2 = new Point2d(p.X, p.Y); double leM = 0; int khep, nhap;
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    // Khối cứng trước như PCCC_RAI: bản vẽ thật đầy nét đồ đạc thì mặt kín nhỏ nhất quanh điểm chỉ là một ô vụn. Không ra mới dùng mặt kín nhỏ nhất.
                    nk = CachVung() == "cu" ? null : NenKhoiQuanhDiem(db, tr, false, new List<Point3d> { p }, out leM);
                    d = nk == null ? null : VungKhoiGon(nk, leM, q2, out khep, out nhap, out lyDo);
                    if (d == null) { nk = null; d = VungTaiDiem(db, tr, q2, HO_CUA_M / m, out lyDo); }
                    tr.Commit();
                }
                if (d == null) ed.WriteMessage("\n[TKPCCC] Không ra phòng ở điểm này: " + lyDo + ". Gõ C để chọn polyline kín.");
                else
                {
                    TT_HkThemVung(ed, ds, d, Math.Abs(DienTichDaGiac(d)) * m * m, m);
                    if (nk != null && ds.Count > 0 && ds[ds.Count - 1].D == d) TT_HkGop(ed, ds, nk);
                }
            }
            if (ds.Count > 0)
            {
                bool enter;
                Point3d q = TT_HoiDiem(ed, "Điểm đặt quạt / trục hút <Enter = quạt đã có>: ", true, out enter);
                PhienHutKhoi.LuuY.Clear();
                TT_HkNhanBanVe(doc);
                TT_HkGhiVung(ed, db, ds, enter ? (Point3d?)null : q, m);
            }
            TT_HkXong(doc, null, false);
        }

        static void TT_HkChonVung(Editor ed, Database db, List<TT_VungHk> ds, double m)
        {
            PromptSelectionOptions o = new PromptSelectionOptions();
            o.MessageForAdding = "\nChọn polyline kín hoặc vòng tròn làm ranh vùng: ";
            PromptSelectionResult r = ed.GetSelection(o, new SelectionFilter(new TypedValue[] {
                new TypedValue((int)DxfCode.Operator, "<OR"), new TypedValue((int)DxfCode.Start, "LWPOLYLINE"), new TypedValue((int)DxfCode.Start, "CIRCLE"), new TypedValue((int)DxfCode.Operator, "OR>") }));
            if (r.Status != PromptStatus.OK) { ed.WriteMessage("\n[TKPCCC] Không chọn được polyline kín nào (polyline kiểu cũ, 3D: đổi bằng CONVERT hoặc vẽ lại)."); return; }
            int ho = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in r.Value.GetObjectIds())
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead);
                    Dictionary<string, string> xd = TT_DocXData(e);
                    if (xd.ContainsKey("hk") || (xd.ContainsKey("hkphu") && !xd.ContainsKey("vung"))) continue; // miệng, quạt, số nút của plugin
                    List<Point2d> d = TT_HkDaGiac(e);
                    if (d == null) { ho++; continue; }
                    TT_HkThemVung(ed, ds, d, Math.Abs(((Curve)e).Area) * m * m, m);
                }
                tr.Commit();
            }
            if (ho > 0) ed.WriteMessage("\n[TKPCCC] Bỏ " + ho + " polyline không kín.");
        }

        /// Đưa vùng vào phiên, vẽ ranh vùng và quạt. quat null = giữ quạt đang có.
        static void TT_HkGhiVung(Editor ed, Database db, List<TT_VungHk> ds, Point3d? quat, double m)
        {
            int lo = 0; double tong = 0; bool coQuat;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                string[] ten = TT_HkTenPhong(db, tr, ds, m);
                if (quat != null) TT_HkVeQuat(db, tr, quat.Value, m);
                TT_HkDoc(db, tr); // có quạt mà phiên chưa có gốc cục bộ thì đặt gốc tại quạt
                PhienHutKhoi.LuuY.Clear(); // đọc lại ở dưới, khỏi báo hai lần
                double[] g = PhienHutKhoi.Goc ?? new double[] { ds[0].D[0].X * m, ds[0].D[0].Y * m };
                List<VungHk> moi = new List<VungHk>();
                for (int i = 0; i < ds.Count; i++)
                {
                    VungHk v = new VungHk();
                    v.A = ds[i].Con();
                    v.Bien = TT_HkCucBo(ds[i].D, g, m);
                    foreach (TT_VungHk l in ds[i].Lo) v.Lo.Add(TT_HkCucBo(l.D, g, m));
                    v.Ts = ThamSoHk.TaoVung(ten[i], v.A);
                    moi.Add(v);
                    lo += v.Lo.Count; tong += v.A;
                    ed.WriteMessage("\n[TKPCCC] Vùng " + (i + 1) + ": " + ten[i] + ", " + SoVn.Viet(v.A, 2) + " m²");
                }
                PhienHutKhoi.DatVung(PhienHutKhoi.BanVe, moi, g);
                ttHkGiu.Remove(TT_HkKhoaBang(PhienHutKhoi.TenHe())); ttHkCauTuyen.Remove(TT_HkKhoaBang(PhienHutKhoi.TenHe())); // vùng mới: câu của lượt tự động, của lần đi ống hết đúng
                foreach (string s in ten) if (TT_HK_TCVN3.IsMatch(s)) PhienHutKhoi.LuuY.Add("Tên vùng \"" + s + "\" gõ bằng font cũ (TCVN3), máy không đọc được: xem lại ô Tên vùng, Loại vùng và Giới hạn chịu lửa.");
                foreach (VungHk v in moi)
                {
                    string khoa; double dai = DungTuyenHk.DaiHanhLang(v, out khoa), rong = v.A / dai;
                    if (!v.HanhLang() && rong <= 4 && dai >= 8 * rong) PhienHutKhoi.LuuY.Add(v.Ten() + ": dài khoảng " + SoVn.Viet(dai, 0) + " m, rộng khoảng " + SoVn.Viet(rong, 1) + " m, giống hành lang. Là hành lang thì đổi ô Loại vùng; máy đang tính như phòng.");
                }
                PhienHutKhoi.Goc = g;
                PhienHutKhoi.Tho = TT_HkDoc(db, tr);
                coQuat = PhienHutKhoi.Tho.Quat != null;
                TT_HkVeVung(db, tr, m);
                tr.Commit();
            }
            if (!coQuat) PhienHutKhoi.LuuY.Add("Chưa có quạt: bấm Quét mặt bằng lại và chỉ điểm đặt quạt trước khi đề xuất tuyến.");
            TT_In(ed, "HK_VUNG", "vung=" + ds.Count + " lo=" + lo + " a=" + SoVn.Inv(tong, 2) + " quat=" + (coQuat ? 1 : 0));
        }

        static List<double[]> TT_HkCucBo(List<Point2d> d, double[] g, double m) { return d.ConvertAll(delegate(Point2d p) { return new double[] { p.X * m - g[0], p.Y * m - g[1] }; }); }

        // ---------- đề xuất tuyến ----------

        static void TT_HkDeXuat()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            TT_CanModel(ed);
            TT_HkCanCungBanVe(doc, "chạy PCCC_TT_HUTKHOI để quét mặt bằng bản vẽ này");
            KiemDonVi(doc);
            double m = HeSoMet(db);
            string ten = PhienHutKhoi.TenHe();
            bool daCo;
            Action ve = PhienHutKhoi.Chup();                            // giữ tuyến cũ, Esc, lỗi: phiên về như trước lệnh, đủ lưu ý
            PhienHutKhoi.LuuY.Clear();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                daCo = TT_HkTim(db, tr, ten, TT_HkLaTuyen).Count > 0;
                PhienHutKhoi.Tho = TT_HkDoc(db, tr); // quạt có thể vừa được dời
                tr.Commit();
            }
            PhienHutKhoi.LuuY.Clear(); // lưu ý của tuyến sắp thay
            List<string> loi = new List<string>();
            if (PhienHutKhoi.Vung.Count == 0) loi.Add("chưa có vùng hút khói, quét mặt bằng trước");
            else if (PhienHutKhoi.HeKhac() != "") loi.Add(PhienHutKhoi.HeKhac());
            else if (PhienHutKhoi.Tho.Quat == null) loi.Add("chưa có quạt, quét mặt bằng lại và chỉ điểm đặt quạt");
            KqHk kq = null;
            if (loi.Count == 0)
            {
                try
                {
                    if (daCo && TT_HoiTu(ed, "Xoá tuyến cũ, vẽ tuyến mới?", new string[] { "Co", "Khong" }, "Khong") != "Co")
                    {
                        using (Transaction tr = db.TransactionManager.StartTransaction()) { kq = TT_HkVeLai(ed, db, tr, null, 0, false); tr.Commit(); } // như Quét lại tuyến, Enter: người dùng có thể vừa kéo tuyến, quạt
                        ed.WriteMessage("\n[TKPCCC] Giữ tuyến cũ."); TT_HkXong(doc, kq, false); return;
                    }
                    kq = TT_HkThayTuyen(ed, db, loi, null, m);
                }
                catch (System.Exception) { ve(); throw; }
            }
            foreach (string s in loi) PhienHutKhoi.LuuY.Add("Chưa đề xuất được tuyến: " + s);
            TT_HkXong(doc, kq, false);
        }

        static bool TT_HkLaTuyen(Entity e, Dictionary<string, string> xd) { return TT_HkXd(xd, "hk") == "tuyen" || TT_HkXd(xd, "hk") == "mieng"; }

        /// Phần không hỏi của đề xuất, lệnh tự động gọi chung: tính tuyến mới, thay tuyến cũ, vẽ lại phần phụ. gocMoi null = bảng ở chỗ cũ. Không ra tuyến ⇒ null, lý do ở loi, bản vẽ không đổi.
        static KqHk TT_HkThayTuyen(Editor ed, Database db, List<string> loi, Point3d? gocMoi, double m)
        {
            ThoHk moi = PhienHutKhoi.DeXuat(loi);
            if (moi == null || loi.Count > 0) return null;
            foreach (double[] s in moi.Sot)
            {
                Point3d p = TT_HkRa(s[2], s[3], m);
                TT_HkNhac(PhienHutKhoi.Vung[(int)s[0]].Ten() + ": phần " + SoVn.Viet(s[1], 0) + " m² quanh " + ToaDoGon(new Point2d(p.X, p.Y)) + " chưa có ống, miệng hút nào tới, hãy tự vẽ thêm nhánh.");
            }
            List<string> cau = new List<string>(PhienHutKhoi.LuuY);     // câu của lần đi ống này
            string ten = PhienHutKhoi.TenHe();
            KqHk kq;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in TT_HkTim(db, tr, ten, TT_HkLaTuyen))
                    if (TT_HkXd(TT_DocXData((Entity)tr.GetObject(id, OpenMode.ForRead)), "may") == "1") TT_HkXoa(tr, new List<ObjectId> { id });
                    else TT_HkGoDau(db, tr, id); // nét người dùng tự vẽ: không xoá
                Point3d? goc;
                TT_HkXoaPhu(db, tr, ten, true, false, out goc);
                TT_HkVeTuyen(db, tr, moi, m);
                kq = TT_HkVeLai(ed, db, tr, gocMoi ?? goc, 0, false);
                foreach (ObjectId id in TT_HkTim(db, tr, ten, delegate(Entity e, Dictionary<string, string> xd) { return TT_HkXd(xd, "hk") == "quat"; }))
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForWrite, false, true);
                    Dictionary<string, string> xd = TT_DocXData(e);
                    xd["tuyen"] = TT_HkDauTuyen(PhienHutKhoi.Tho); // lượt tự động sau so lại, biết tuyến đã bị sửa tay chưa
                    double[] q = TT_HkTamKhoi(tr, e, xd, m);
                    if (q != null) xd["cho"] = q[0].ToString("R", CultureInfo.InvariantCulture) + ";" + q[1].ToString("R", CultureInfo.InvariantCulture); // copy cả mặt bằng thì mọi nét lệch đúng bằng quạt: vẫn là tuyến của máy
                    TT_GhiXData(db, tr, e, xd);
                }
                tr.Commit();
            }
            ttHkCauTuyen[TT_HkKhoaBang(ten)] = new KeyValuePair<string, List<string>>(TT_HkDauTuyen(PhienHutKhoi.Tho), cau);
            return kq;
        }

        // ---------- quét lại tuyến ----------

        static void TT_HkTuyen()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            TT_CanModel(ed);
            KiemDonVi(doc);
            double m = HeSoMet(db);
            PromptSelectionOptions so = new PromptSelectionOptions();
            so.MessageForAdding = "\nChọn tim ống và miệng hút, thêm nhánh thì chọn cả tuyến cũ <Enter = tuyến đã có của " + PhienHutKhoi.TenHe() + ">: ";
            PromptSelectionResult sr = ed.GetSelection(so);
            if (sr.Status == PromptStatus.Cancel) return;
            // Enter tìm tuyến theo tên hệ đang mở: bản vẽ khác có hệ trùng tên thì đi tiếp là xoá số của bản vẽ kia
            if (sr.Status != PromptStatus.OK) TT_HkCanCungBanVe(doc, "hệ máy vẽ tự động ở bản vẽ này thì bấm Tự động từ vùng để mở lại; hệ quét tay thì bấm Quét mặt bằng, quét đúng phòng của HK-01, hệ tên khác thì sau đó mới gõ Tên hệ rồi quét phòng của hệ đó; tuyến mới tự vẽ thì chọn tim ống và miệng hút");
            List<string> cu = new List<string>(PhienHutKhoi.LuuY);
            PhienHutKhoi.LuuY.Clear();
            string ten = PhienHutKhoi.TenHe();
            Dictionary<ObjectId, string> chon = new Dictionary<ObjectId, string>();
            int net = 0, bo = 0, kieuCu = 0;
            SortedDictionary<string, int> khoi = new SortedDictionary<string, int>(), chuyen = new SortedDictionary<string, int>(); // tên block nhận làm miệng; hệ cũ của đối tượng ⇒ số đối tượng
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                if (sr.Status == PromptStatus.OK)
                    foreach (ObjectId id in sr.Value.GetObjectIds())
                    {
                        Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                        Dictionary<string, string> xd = TT_DocXData(e);
                        if (TT_HkXd(xd, "hk") == "quat") continue;
                        string loai = e == null ? "" : TT_HkLoai(tr, e, xd, m);
                        if (e is Polyline2d || e is Polyline3d || e is Spline) kieuCu++;
                        if (loai == "") bo++; else { chon[id] = loai; if (loai == "tuyen") net++; }
                        if (loai == "mieng" && e is BlockReference) khoi[TenBlock((BlockReference)e, tr)] = 1;
                    }
                else net = TT_HkTim(db, tr, ten, delegate(Entity e, Dictionary<string, string> xd) { return TT_HkXd(xd, "hk") == "tuyen"; }).Count;
                tr.Commit();
            }
            if (sr.Status == PromptStatus.OK) ed.WriteMessage("\n[TKPCCC] Nhận " + net + " nét, " + (chon.Count - net) + " miệng, bỏ " + bo + " đối tượng.");
            if (kieuCu > 0) PhienHutKhoi.LuuY.Add("Bỏ " + kieuCu + " polyline kiểu cũ, polyline 3D hoặc spline: vẽ lại bằng Polyline thường.");
            if (net == 0)
            {
                PhienHutKhoi.LuuY.Add(sr.Status == PromptStatus.OK ? "Chỗ vừa chọn không có tim ống nào: tuyến cũ giữ nguyên." : "Bản vẽ chưa có tuyến của " + ten + ": chọn tim ống và miệng hút, hoặc bấm Đề xuất tuyến. Hệ máy vẽ tự động từ lần mở trước thì bấm Tự động từ vùng.");
                if (sr.Status == PromptStatus.OK) foreach (string s in cu) TT_HkNhac(s);
                else using (Transaction tr = db.TransactionManager.StartTransaction()) { PhienHutKhoi.Tho = TT_HkDoc(db, tr); tr.Commit(); } // vừa Undo hết tuyến: phiên cũng về theo bản vẽ
                TT_HkXong(doc, null, false);
                return;
            }
            TT_HkNhanBanVe(doc); // sau khi chắc có tuyến: chọn nhầm thì số liệu của bản vẽ khác còn nguyên
            ten = PhienHutKhoi.TenHe();
            bool enter, coQuat;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                coQuat = TT_HkTim(db, tr, ten, delegate(Entity e, Dictionary<string, string> xd) { return TT_HkXd(xd, "hk") == "quat"; }).Count > 0;
                tr.Commit();
            }
            Point3d q = coQuat ? Point3d.Origin : TT_HoiDiem(ed, "Điểm đặt quạt / trục hút: ", false, out enter);
            KqHk kq;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                if (chon.Count > 0)
                {
                    int roi = 0;
                    foreach (ObjectId id in TT_HkTim(db, tr, ten, delegate(Entity e, Dictionary<string, string> xd) { return TT_HkXd(xd, "hk") == "tuyen" || TT_HkXd(xd, "hk") == "mieng"; }))
                        if (!chon.ContainsKey(id)) { TT_HkGoDau(db, tr, id); roi++; }
                    if (roi > 0) PhienHutKhoi.LuuY.Add("Đã bỏ " + roi + " nét, miệng cũ khỏi " + ten + " vì không nằm trong phần vừa chọn: thêm nhánh thì chọn cả tuyến cũ lẫn nhánh mới. Chọn nhầm thì Undo rồi bấm Quét lại tuyến, Enter.");
                    foreach (KeyValuePair<ObjectId, string> p in chon)
                    {
                        Entity e = (Entity)tr.GetObject(p.Key, OpenMode.ForWrite, false, true); // true: cả khi layer bị khoá
                        Dictionary<string, string> xd = TT_DocXData(e);
                        string heCu = TT_HkXd(xd, "hkten"); int n;
                        if (heCu != "" && heCu != ten) { chuyen.TryGetValue(heCu, out n); chuyen[heCu] = n + 1; xd.Remove("may"); } // còn may=1 thì lần đề xuất sau xoá mất
                        xd["sodo"] = "hutkhoi"; xd["hk"] = p.Value; xd["hkten"] = ten;
                        TT_GhiXData(db, tr, e, xd);
                    }
                }
                if (!coQuat) TT_HkVeQuat(db, tr, q, m);
                foreach (KeyValuePair<string, int> p in chuyen) PhienHutKhoi.LuuY.Add("Đã chuyển " + p.Value + PhienHutKhoi.CauChuyen(p.Key) + ten + ": chọn nhầm thì Undo rồi bấm Quét lại tuyến, Enter.");
                if (khoi.Count > 1) PhienHutKhoi.LuuY.Add("Nhận miệng hút từ " + khoi.Count + " loại block (" + string.Join(", ", new List<string>(khoi.Keys).ToArray()) + "): loại nào không phải miệng hút thì quét lại, bỏ loại đó ra.");
                kq = TT_HkVeLai(ed, db, tr, null, bo, false);
                tr.Commit();
            }
            TT_HkXong(doc, kq, false);
        }

        // ---------- vẽ kết quả ----------

        static void TT_HkVe()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            TT_CanModel(ed);
            TT_HkCanCungBanVe(doc, "chạy PCCC_TT_HUTKHOI hoặc PCCC_TT_HK_TUYEN ở bản vẽ này trước");
            KiemDonVi(doc);
            bool enter;
            Point3d p = TT_HoiDiem(ed, "Góc trên trái của bảng <Enter = chỗ cũ, chưa có thì không vẽ bảng>: ", true, out enter);
            TT_HkNhanBanVe(doc);
            PhienHutKhoi.LuuY.Clear();
            KqHk kq;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                kq = TT_HkVeLai(ed, db, tr, enter ? (Point3d?)null : p, 0, true);
                tr.Commit();
            }
            TT_HkXong(doc, kq, true);
        }

        /// Đọc lại bản vẽ, tính, thay phần phụ. goc null = bảng ở chỗ cũ (chưa có bảng thì không vẽ). Thiếu số liệu ⇒ không đụng nhãn, bảng cũ: mở lại file thì đó là chỗ duy nhất còn số.
        static KqHk TT_HkVeLai(Editor ed, Database db, Transaction tr, Point3d? goc, int bo, bool inVe)
        {
            PhienHutKhoi.Tho = TT_HkDoc(db, tr);
            KqHk kq = PhienHutKhoi.Tinh();
            string thieu = PhienHutKhoi.HeKhac();
            if (thieu == "") thieu = kq.Loi.Count > 0 ? string.Join(" ", kq.Loi.ToArray()) : kq.Tuyen == null ? "chưa có tim ống" : "";
            int xoa = 0; int[] so = new int[3];
            if (thieu != "") PhienHutKhoi.LuuY.Add("Chưa vẽ lại, nhãn và bảng cũ (nếu có) giữ nguyên: " + thieu.TrimEnd('.') + ".");
            else
            {
                Point3d? cu;
                xoa = TT_HkXoaPhu(db, tr, PhienHutKhoi.TenHe(), PhienHutKhoi.Vung.Count > 0, kq.Dong == null, out cu);
                so = TT_HkVePhu(db, tr, kq, goc ?? cu);
            }
            TT_In(ed, "HK_TUYEN", "ong=" + PhienHutKhoi.Tho.Ong.Count + " mieng=" + PhienHutKhoi.Tho.Mieng.Count + " nhan=" + PhienHutKhoi.Tho.Nhan.Count + " bo=" + bo + " loi=" + (kq.Tuyen == null ? 0 : kq.Tuyen.Loi.Count));
            if (inVe) TT_In(ed, "HK_VE", "nhan=" + so[0] + " nut=" + so[1] + " bang=" + so[2] + " xoa=" + xoa);
            return kq;
        }

        /// Cuối mọi lệnh: in lưu ý, mở trang. Không có giao diện (accoreconsole) ⇒ in kết quả; ghiFile ⇒ ghi thêm thuyết minh, Excel.
        static void TT_HkXong(Document doc, KqHk kq, bool ghiFile)
        {
            Editor ed = doc.Editor;
            TT_HkTraLuuY();
            if (kq != null && TT_HkCoTrongTong(doc.Database, PhienHutKhoi.TenHe())) PhienHutKhoi.LuuY.Add("Bảng TỔNG HỢP HÚT KHÓI trên bản vẽ còn số cũ của " + PhienHutKhoi.TenHe() + ": bấm Tự động từ vùng rồi Enter để máy vẽ lại.");
            foreach (string s in PhienHutKhoi.LuuY) ed.WriteMessage("\n[TKPCCC] " + s);
            if (TT_MoUi(Hk.MA)) return;
            TT_HkCanCungBanVe(doc, "chạy PCCC_TT_HUTKHOI để quét mặt bằng bản vẽ này");
            if (kq == null) kq = PhienHutKhoi.Tinh();
            TT_In(ed, "HUTKHOI_KQ", PhienHutKhoi.KqJson(kq));
            foreach (string s in kq.Loi) ed.WriteMessage("\n[TKPCCC] Chưa tính được: " + s);
            if (!ghiFile || kq.Dong == null) return;
            if (string.IsNullOrEmpty(PhienHutKhoi.ThuMucKq)) PhienHutKhoi.ThuMucKq = TT_ThuMucKetQua(doc.Database);
            TT_In(ed, "HTML", PhienHutKhoi.GhiThuyetMinh(kq));
            TT_In(ed, "XLSX", PhienHutKhoi.GhiExcel(kq));
        }
    }
}
