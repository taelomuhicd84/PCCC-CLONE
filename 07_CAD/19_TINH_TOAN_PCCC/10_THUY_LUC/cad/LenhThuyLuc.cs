// Lệnh CAD thủy lực (mục 1.2, 3.7 KE_HOACH_THUY_LUC): PCCC_TT_THUYLUC (quét + phiên; không có UI ⇒ tính luôn, in KQ + HTML),
// PCCC_TT_TANG (chọn khung + gốc một dòng bảng tầng), PCCC_TT_GAN (gán XData), PCCC_TT_NGUON, PCCC_TT_VUNG (đổi nguồn / vùng không quét lại),
// PCCC_TT_GHIK (ghi K sửa ở thẻ Đầu phun (K) vào XData "k", không dấu nhắc).
// Mọi dấu nhắc gõ được trong .scr (accoreconsole). Sơ đồ PCCC_TT_SODOKG ở VeSoDoKg.cs.
using System;
using System.Collections.Generic;
using System.Globalization;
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
        const double TT_CAO_MIN = -50, TT_CAO_MAX = 300; // miền cao độ (m) — quy ước plugin mục 3.9

        /// Chay + câu báo cho cửa sổ (PhienThuyLuc.CauLenh): lệnh gọi từ nút thì người dùng không nhìn dòng lệnh.
        static void TT_ChayTl(Action viec)
        {
            PhienThuyLuc.CauLenh = "";
            Chay(delegate
            {
                try { viec(); }
                catch (System.Exception ex) { TT_GhiCau(char.ToUpper(ex.Message[0]) + ex.Message.Substring(1).TrimEnd('.') + "."); throw; }
            });
            if (PhienThuyLuc.CauLenh != "") PhienThuyLuc.BaoDoi();
        }

        static void TT_GhiCau(string cau) { PhienThuyLuc.CauLenh += (PhienThuyLuc.CauLenh == "" ? "" : " ") + cau; }

        /// In dòng lệnh + ghi vào câu báo của cửa sổ.
        static void TT_Bao(Editor ed, string cau) { ed.WriteMessage("\n[TKPCCC] " + cau); TT_GhiCau(cau); }

        // ======================= PCCC_TT_THUYLUC =======================
        [CommandMethod("PCCC_TT_THUYLUC")]
        public void TT_LenhThuyLuc() { TT_ChayTl(TT_ThuyLuc); }

        static void TT_ThuyLuc()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            bool hopThoai = PhienThuyLuc.TuHopThoai;
            PhienThuyLuc.TuHopThoai = false; // đặt lại ngay: lệnh lỗi giữa chừng cũng không để cờ treo
            string banVe = doc.Name ?? "";
            DuLieuQuet cu = PhienThuyLuc.BatDauQuet(TT_CungBanVe(doc));
            string donVi, doiDonVi = TT_DonViQuet(doc, cu, out donVi); // trước mọi phép đổi m -> đơn vị bản vẽ: INSUNITS sai thì chiều dài ống, Stt nhân sai
            double heSo = HeSoMet(db);

            List<TangQuet> tang;
            double[] nguon = null, nguonHong = null; List<double[]> nguonThem = new List<double[]>();
            string cach = "TuDong"; List<double[]> daGiac = null; int tangVung = -1;
            if (hopThoai)
            {
                tang = new List<TangQuet>();
                foreach (TangQuet t in PhienThuyLuc.TangNhap) tang.Add(TT_ChepTang(t));
                if (tang.Count == 0) { TT_Bao(ed, "Bảng tầng trống: thêm ít nhất một tầng ở thẻ Tầng rồi quét."); return; }
                string loi = TT_KiemBangTang(tang, true);
                if (loi != "") { TT_Bao(ed, loi); return; }
            }
            else
            {
                tang = TT_HoiTang(ed, cu != null ? PhienThuyLuc.TangNhap : null);
                bool giu;
                nguon = TT_HoiNguon(ed, "Điểm nguồn cấp sprinkler (cụm van / chân trục)", tang, heSo, cu == null ? null : cu.Nguon, cu != null, out giu);
                if (!giu) nguonThem = TT_HoiNguonThem(ed, nguon, tang, heSo); else if (cu != null) nguonThem = cu.NguonThem;
                nguonHong = TT_HoiNguon(ed, "Điểm nguồn mạch họng riêng", tang, heSo, cu == null ? null : cu.NguonHong, cu != null, out giu);
                if (!TT_HoiVung(ed, tang, heSo, cu != null, out cach, out daGiac, out tangVung))
                {
                    cach = cu != null ? cu.CachVung : "TuDong"; daGiac = cu != null ? cu.DaGiac : null; tangVung = cu != null ? cu.TangVung : -1;
                }
                // bảng tầng của hộp thoại = câu trả lời vừa nhập
                PhienThuyLuc.TangNhap.Clear();
                foreach (TangQuet t in tang) PhienThuyLuc.TangNhap.Add(TT_ChepTang(t));
            }

            string voLy = ThamSoTl.KhungVoLy(tang, heSo);
            if (voLy != "") throw new System.Exception(voLy);
            DuLieuQuet dq;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                dq = TT_QuetMangOng(db, tr, tang, heSo);
                tr.Commit();
            }
            dq.BanVe = banVe; dq.DonVi = donVi;
            dq.Nguon = nguon; dq.NguonThem = nguonThem; dq.NguonHong = nguonHong;
            dq.CachVung = cach; dq.DaGiac = daGiac; dq.TangVung = tangVung;
            if (hopThoai && cu != null && !PhienThuyLuc.GiuNguonVung(dq))
                dq.CanhBao.Insert(0, "Khung hoặc gốc tầng đã đổi: nguồn và vùng tính trở về tự chọn, chọn lại bằng nút Nguồn nước…, Vùng tính….");
            if (doiDonVi != "") dq.CanhBao.Insert(0, doiDonVi);
            PhienThuyLuc.ThuMucKq = TT_ThuMucKetQua(db);
            PhienThuyLuc.DatMoi(dq);
            PhienThuyLuc.DauBanVe = Guid.NewGuid().ToString("N");
            doc.UserData[TT_DAU_PHIEN] = PhienThuyLuc.DauBanVe;
            TT_In(ed, "QUET", PhienThuyLuc.DongQuet() + " he_so_met=" + heSo.ToString("R", CultureInfo.InvariantCulture));
            TT_InCanhBao(ed, dq.CanhBao, PhienThuyLuc.Mang == null ? null : PhienThuyLuc.Mang.CanhBao);
            TT_GhiCau("Đã quét: " + dq.Dau.Count + " đầu phun, " + dq.Doan.Count + " đoạn ống, " + dq.Hong.Count + " tủ họng." + (doiDonVi == "" ? "" : " " + doiDonVi));
            if (TT_MoUi("10")) return;
            TT_TinhVaIn(ed); // không có UI (accoreconsole): tính với tham số mặc định + file ghi đè
        }

        static IntPtr ttDaTraDv; // bản vẽ vừa được đặt lại đơn vị; người dùng đổi thêm lần nữa ngay sau đó là cố ý

        /// Đơn vị cho lần quét này: KiemDonVi của nền, rồi so với lần quét trước (Undo trả INSUNITS về số sai mà KiemDonVi coi là người dùng gõ lại nên im).
        /// Trả câu báo khi đơn vị đổi hoặc đáng ngờ ("" = không); donVi = câu cho thẻ Số quét được.
        static string TT_DonViQuet(Document doc, DuLieuQuet cu, out string donVi)
        {
            Database db = doc.Database;
            UnitsValue truoc = db.Insunits;
            KiemDonVi(doc);
            double heSo = HeSoMet(db);
            string bao = "", nguon = "";
            if (db.Insunits != truoc)
            {
                nguon = ", máy đã đổi từ " + ThamSoTl.TenDonVi(TT_HeSoCua(truoc));
                bao = "INSUNITS của bản vẽ là " + ThamSoTl.TenDonVi(TT_HeSoCua(truoc)) + ", không khớp hình vẽ: máy đã đặt lại theo " + ThamSoTl.TenDonVi(heSo) + ". Đối chiếu chiều dài một đoạn ống trước khi dùng số.";
            }
            else if (cu != null && Math.Abs(heSo - cu.HeSoMet) > 1e-9)
            {
                UnitsValue[] xet;
                bool nghi = truoc == UnitsValue.Inches || truoc == UnitsValue.Feet || Array.IndexOf(DV, truoc) < 0 || (daXetDv.TryGetValue(db.UnmanagedObject, out xet) && xet[1] == truoc && xet[0] != truoc);
                if (nghi && ttDaTraDv != db.UnmanagedObject)
                {
                    bao = TT_TraDonVi(db, cu.HeSoMet) + " Đúng là vẽ theo " + ThamSoTl.TenDonVi(heSo) + " thì đặt INSUNITS lần nữa rồi quét lại.";
                    nguon = ", máy đã đổi từ " + ThamSoTl.TenDonVi(heSo);
                    heSo = cu.HeSoMet; ttDaTraDv = db.UnmanagedObject;
                }
                else
                {
                    bao = "Đơn vị bản vẽ đổi từ " + ThamSoTl.TenDonVi(cu.HeSoMet) + " sang " + ThamSoTl.TenDonVi(heSo) + " so với lần quét trước: chiều dài, diện tích tính theo " + ThamSoTl.TenDonVi(heSo) + ".";
                    ttDaTraDv = IntPtr.Zero;
                }
            }
            else
            {
                ttDaTraDv = IntPtr.Zero;
                if (truoc == UnitsValue.Inches || truoc == UnitsValue.Feet)
                    bao = "Bản vẽ đang theo " + ThamSoTl.TenDonVi(heSo) + ": nếu vẽ theo mm thì đặt INSUNITS 4, theo m thì đặt INSUNITS 6, rồi quét lại.";
                else if (Array.IndexOf(DV, truoc) < 0) nguon = ", máy đoán vì bản vẽ chưa đặt đơn vị";
            }
            donVi = "1 đơn vị bản vẽ = " + (heSo < 0.1 ? SoVn.VietGon(heSo * 1000, 1) + " mm" : SoVn.VietGon(heSo, 4) + " m") + " (INSUNITS = " + (int)db.Insunits + nguon + ")";
            return bao;
        }

        static double TT_HeSoCua(UnitsValue u) { int i = Array.IndexOf(DV, u); return i < 0 ? double.NaN : DV_M[i]; }

        /// Đặt INSUNITS theo hệ số của lần quét trước; trả câu báo, "" = vốn đã đúng. Lệnh vẽ gọi thay KiemDonVi: hình phải cùng đơn vị với số đã quét.
        static string TT_TraDonVi(Database db, double heSo)
        {
            double nay = HeSoMet(db);
            int i = Array.FindIndex(DV_M, x => Math.Abs(x - heSo) < 1e-9);
            if (i < 0 || Math.Abs(nay - heSo) < 1e-9) return "";
            db.Insunits = DV[i];
            return "Đơn vị bản vẽ đang là " + ThamSoTl.TenDonVi(nay) + ", khác lần quét trước (thường do Undo): đã đặt lại theo " + ThamSoTl.TenDonVi(heSo) + " (INSUNITS = " + (int)DV[i] + ").";
        }

        static void TT_TinhVaIn(Editor ed)
        {
            KetQuaMang kq = PhienThuyLuc.Tinh();
            TT_In(ed, "KQ", PhienThuyLuc.KqJson());
            try { PhienThuyLuc.GhiKqJson(null); }
            catch (System.Exception ex) { ed.WriteMessage("\n[TKPCCC] Không ghi được KQ.json: " + ex.Message); }
            foreach (string l in kq.Loi) ed.WriteMessage("\n[TKPCCC] Lỗi tính: " + l);
            try { TT_In(ed, "HTML", PhienThuyLuc.GhiThuyetMinh(null)); }
            catch (System.Exception ex) { ed.WriteMessage("\n[TKPCCC] Không ghi được thuyết minh: " + ex.Message); }
        }

        static void TT_InCanhBao(Editor ed, List<string> a, List<string> b)
        {
            int n = 0;
            List<string> ds = new List<string>();
            if (a != null) ds.AddRange(a);
            if (b != null) ds.AddRange(b);
            foreach (string s in ds)
            {
                if (++n > 12) { ed.WriteMessage("\n[TKPCCC] … còn " + (ds.Count - 12) + " cảnh báo (xem thẻ Số quét được)."); break; }
                ed.WriteMessage("\n[TKPCCC] Cảnh báo: " + s);
            }
        }

        static TangQuet TT_ChepTang(TangQuet t)
        {
            TangQuet c = new TangQuet();
            c.Chi = t.Chi; c.Ten = t.Ten; c.GocX = t.GocX; c.GocY = t.GocY; c.CaoSan = t.CaoSan; c.CaoOng = t.CaoOng;
            c.Khung = t.Khung == null ? null : (double[])t.Khung.Clone();
            return c;
        }

        /// Bảng tầng của hộp thoại đủ để quét: mọi dòng có cao sàn + cao tim ống; nhiều tầng thì mỗi tầng có khung riêng. "" = đủ.
        static string TT_KiemBangTang(List<TangQuet> tang, bool hopThoai)
        {
            int iThieu;
            string loi = PhienThuyLuc.ThieuTang(tang, out iThieu); // trước khi gán tên mặc định: ThieuTang tự bọc "Tầng …", tránh "Tầng "Tầng 1""
            for (int i = 0; i < tang.Count; i++)
            {
                TangQuet t = tang[i];
                t.Chi = i;
                if (string.IsNullOrEmpty(t.Ten)) t.Ten = "Tầng " + (i + 1);
            }
            return loi == "" ? "" : loi + (hopThoai ? " (thẻ Tầng)." : ".");
        }

        /// Câu 1–4 của mục 1.2. truoc: bảng tầng lần trước cùng bản vẽ (null = lần đầu) ⇒ mặc định = câu trả lời lần trước, Enter = giữ.
        static List<TangQuet> TT_HoiTang(Editor ed, List<TangQuet> truoc)
        {
            List<TangQuet> ds = new List<TangQuet>();
            for (int i = 0; ; i++)
            {
                TangQuet cu = truoc != null && i < truoc.Count ? truoc[i] : null;
                TangQuet t = new TangQuet();
                t.Chi = i; t.Ten = cu != null && !string.IsNullOrEmpty(cu.Ten) ? cu.Ten : "Tầng " + (i + 1);
                Point3d p1, p2;
                bool coKhung = false;
                for (int lan = 0; ; lan++)
                {
                    string md = cu != null ? "giữ" : i == 0 ? "cả bản vẽ" : "bắt buộc chọn";
                    coKhung = TT_HoiKhung(ed, t.Ten + " - góc thứ nhất khung quét <Enter = " + md + ">: ", out p1, out p2);
                    if (coKhung || cu != null || i == 0) break;
                    if (lan >= 9) throw new System.Exception("tầng " + (i + 1) + " chưa có khung, dừng lệnh (bản vẽ không đổi)");
                    ed.WriteMessage("\n[TKPCCC] Từ tầng 2 phải chọn khung quét riêng.");
                }
                if (coKhung)
                {
                    t.Khung = new double[] { p1.X, p1.Y, p2.X, p2.Y };
                    bool enter;
                    Point3d g = TT_HoiDiem(ed, "Điểm gốc tầng (giao trục chung mọi tầng) <góc dưới trái khung>: ", true, out enter);
                    t.GocX = enter ? p1.X : g.X; t.GocY = enter ? p1.Y : g.Y;
                }
                else if (cu != null) { t.Khung = cu.Khung == null ? null : (double[])cu.Khung.Clone(); t.GocX = cu.GocX; t.GocY = cu.GocY; }
                else { t.Khung = null; t.GocX = 0; t.GocY = 0; } // tầng 1, Enter lần đầu: cả ModelSpace, gốc (0,0)

                double sanMd = cu != null ? cu.CaoSan : i == 0 ? 0 : double.NaN;
                t.CaoSan = TT_HoiSo(ed, "Cao độ sàn tầng (m) <" + TT_MacDinhSo(sanMd, "bắt buộc") + ">: ", "m", sanMd, true, TT_CAO_MIN, TT_CAO_MAX);
                double ongMd = cu != null ? cu.CaoOng : i > 0 ? ds[i - 1].CaoOng : double.NaN;
                t.CaoOng = TT_HoiSo(ed, "Cao độ tim ống so với sàn (m) <" + TT_MacDinhSo(ongMd, "bắt buộc") + ">: ", "m", ongMd, true, TT_CAO_MIN, TT_CAO_MAX);
                ds.Add(t);
                string them = TT_HoiTu(ed, "Thêm tầng [Co/Khong] <" + (truoc != null && i + 1 < truoc.Count ? "Co" : "Khong") + ">: ",
                    new string[] { "Co", "Khong" }, truoc != null && i + 1 < truoc.Count ? "Co" : "Khong");
                if (them != "Co") break;
                // Enter = cả bản vẽ chỉ hợp một tầng (mục 1.2): Khung null chứa mọi điểm, TT_TimTang / TT_DiemChung sẽ gán mọi thứ vào tầng này
                if (t.Khung == null) throw new System.Exception(t.Ten + " chưa có khung (Enter = cả bản vẽ chỉ dùng cho một tầng): nhiều tầng thì chọn khung riêng cho mọi tầng, chạy lại lệnh (bản vẽ không đổi)");
                if (i >= 49) throw new System.Exception("quá 50 tầng, dừng lệnh (bản vẽ không đổi)");
            }
            string loi = TT_KiemBangTang(ds, false); // cùng luật đường hộp thoại (tầng "giữ" lần trước có thể không có khung)
            if (loi != "") throw new System.Exception(loi + " Dừng lệnh (bản vẽ không đổi).");
            return ds;
        }

        static string TT_MacDinhSo(double x, string khiNaN) { return double.IsNaN(x) ? khiNaN : SoVn.VietGon(x, 3); }

        /// Câu 5 / 6: điểm WCS ⇒ {x, y, tầng} hệ chung; Enter ⇒ giữ (coTruoc) hoặc tự chọn (null); Tudong ⇒ bỏ điểm đã chọn. Điểm ngoài mọi khung ⇒ báo, như Enter.
        /// giu = nguồn không đổi.
        static double[] TT_HoiNguon(Editor ed, string cau, List<TangQuet> tang, double heSo, double[] truoc, bool coTruoc, out bool giu)
        {
            bool enter, tuDong;
            string md = coTruoc ? (truoc == null ? "giữ: tự chọn" : "giữ điểm đã chọn") : "tự chọn";
            Point3d p = TT_HoiDiem(ed, cau + " [Tudong] <Enter = " + md + ">: ", true, "Tudong", out enter, out tuDong);
            giu = enter || (tuDong && truoc == null);
            if (tuDong) return null;
            double[] c = enter ? null : TT_DiemChung(p, tang, heSo);
            if (c != null) return c;
            if (!enter) { giu = coTruoc; TT_Bao(ed, "Điểm vừa bấm nằm ngoài khung mọi tầng: " + (coTruoc ? "giữ nguồn đang dùng." : "để máy tự chọn nguồn.")); }
            return coTruoc ? truoc : null;
        }

        /// Đã chỉ nguồn thứ nhất: hỏi tiếp chỗ nước vào thứ 2, 3… (hai trục cấp từ một ống góp), Enter = hết. Nguồn tự chọn (null) ⇒ không hỏi: kịch bản cũ giữ nguyên thứ tự câu.
        static List<double[]> TT_HoiNguonThem(Editor ed, double[] nguon, List<TangQuet> tang, double heSo)
        {
            List<double[]> ds = new List<double[]>();
            while (nguon != null)
            {
                bool enter;
                Point3d p = TT_HoiDiem(ed, "Chỗ nước vào thứ " + (ds.Count + 2) + " (nhiều trục cấp từ một ống góp) <Enter = hết>: ", true, out enter);
                if (enter) break;
                double[] c = TT_DiemChung(p, tang, heSo);
                if (c == null) TT_Bao(ed, "Chỗ nước vào thứ " + (ds.Count + 2) + " nằm ngoài khung mọi tầng: bỏ."); else ds.Add(c);
            }
            return ds;
        }

        static double[] TT_DiemChung(Point3d p, List<TangQuet> tang, double heSo)
        {
            for (int i = 0; i < tang.Count; i++)
            {
                double[] k = tang[i].Khung;
                if (k == null || (p.X >= k[0] && p.X <= k[2] && p.Y >= k[1] && p.Y <= k[3]))
                    return new double[] { (p.X - tang[i].GocX) * heSo, (p.Y - tang[i].GocY) * heSo, i };
            }
            return null;
        }

        /// Câu 7. Trả false = giữ vùng lần trước (coTruoc): Enter, hoặc đa giác < 3 đỉnh / không nằm trong khung một tầng (có báo; lần đầu thì TuDong).
        /// DaGiac: các đỉnh, Enter kết thúc; Chon: polyline kín.
        static bool TT_HoiVung(Editor ed, List<TangQuet> tang, double heSo, bool coTruoc, out string cach, out List<double[]> daGiac, out int tangVung)
        {
            cach = "TuDong"; daGiac = null; tangVung = -1;
            string[] tu = { "Tudong", "Dagiac", "Chon" };
            string k = TT_HoiTu(ed, "Vùng tính [Tudong/Dagiac/Chon] <" + (coTruoc ? "giữ" : "Tudong") + ">: ", tu, coTruoc ? "" : "Tudong");
            if (string.IsNullOrEmpty(k)) return false;
            if (k == "Tudong") return true;
            List<Point3d> dinh = new List<Point3d>();
            if (k == "Dagiac")
            {
                for (int i = 0; i < 500; i++)
                {
                    bool enter;
                    Point3d p = TT_HoiDiem(ed, "Đỉnh vùng thứ " + (i + 1) + " <Enter = kết thúc>: ", true, out enter);
                    if (enter) break;
                    dinh.Add(p);
                }
            }
            else
            {
                PromptEntityOptions o = new PromptEntityOptions("\nChọn một polyline kín bao vùng tính: ");
                o.SetRejectMessage("\nChỉ nhận polyline.");
                o.AddAllowedClass(typeof(Polyline), true);
                PromptEntityResult r = ed.GetEntity(o);
                if (r.Status != PromptStatus.OK) throw new System.Exception("đã huỷ, bản vẽ không đổi");
                using (Transaction tr = ed.Document.Database.TransactionManager.StartTransaction())
                {
                    Polyline pl = (Polyline)tr.GetObject(r.ObjectId, OpenMode.ForRead);
                    if (!pl.Closed && pl.NumberOfVertices > 2 && pl.GetPoint3dAt(0).DistanceTo(pl.GetPoint3dAt(pl.NumberOfVertices - 1)) > 1e-6)
                        ed.WriteMessage("\n[TKPCCC] Polyline chưa kín: coi như nối đỉnh cuối về đỉnh đầu.");
                    for (int i = 0; i < pl.NumberOfVertices; i++) dinh.Add(pl.GetPoint3dAt(i));
                    tr.Commit();
                }
            }
            string thay = coTruoc ? ": giữ vùng đang dùng." : ": để máy tự chọn vùng.";
            if (dinh.Count < 3) { TT_Bao(ed, "Vùng cần ít nhất 3 đỉnh" + thay); return !coTruoc; }
            double[] dau = TT_DiemChung(dinh[0], tang, heSo);
            if (dau == null) { TT_Bao(ed, "Đỉnh đầu của vùng nằm ngoài khung mọi tầng" + thay); return !coTruoc; }
            int t = (int)dau[2];
            List<double[]> dg = new List<double[]>();
            foreach (Point3d p in dinh)
            {
                double[] k2 = tang[t].Khung;
                if (k2 != null && (p.X < k2[0] || p.X > k2[2] || p.Y < k2[1] || p.Y > k2[3]))
                { TT_Bao(ed, "Vùng phải nằm trong khung một tầng (" + tang[t].Ten + ")" + thay); return !coTruoc; }
                dg.Add(new double[] { (p.X - tang[t].GocX) * heSo, (p.Y - tang[t].GocY) * heSo });
            }
            cach = k == "Dagiac" ? "DaGiac" : "Chon"; daGiac = dg; tangVung = t;
            return true;
        }

        const string TT_DAU_PHIEN = "TKPCCC_TT_PHIEN"; // khoá trong Document.UserData

        /// Phiên thủy lực có và thuộc doc (bản vẽ đã lưu tên khác: tên của phiên đổi theo).
        public static bool TT_CungBanVe(Document doc)
        {
            if (PhienThuyLuc.DuLieu == null || !TT_CungBanVe(doc, TT_DAU_PHIEN, PhienThuyLuc.DauBanVe, PhienThuyLuc.BanVe)) return false;
            string ten = doc.Name ?? "";
            if (!string.Equals(PhienThuyLuc.BanVe, ten, StringComparison.OrdinalIgnoreCase)) PhienThuyLuc.DoiTen(ten, TT_ThuMucKetQua(doc.Database));
            return true;
        }

        /// Phiên thủy lực có và thuộc bản vẽ hiện hành; không ⇒ ném lỗi.
        static void TT_KiemPhien(Document doc)
        {
            if (PhienThuyLuc.DuLieu == null) throw new System.Exception("chưa có phiên thủy lực — chạy PCCC_TT_THUYLUC (nút Quét bản vẽ) trước");
            if (!TT_CungBanVe(doc)) throw new System.Exception("phiên thủy lực thuộc bản vẽ khác (" + PhienThuyLuc.BanVe + "): quét lại bằng PCCC_TT_THUYLUC");
        }

        /// Sau câu hỏi điểm: lúc chờ, người dùng có thể đã quét bản vẽ khác hoặc tính lại; ghi tiếp thì trộn số của hai lần.
        static void TT_KiemDoi(DuLieuQuet dq, KetQuaMang kq)
        {
            if (PhienThuyLuc.DuLieu != dq || PhienThuyLuc.KetQua != kq) throw new System.Exception("dữ liệu đã được quét hoặc tính lại trong lúc chờ bấm điểm: đã huỷ, chạy lại lệnh");
        }

        // ======================= PCCC_TT_TANG =======================
        [CommandMethod("PCCC_TT_TANG")]
        public void TT_LenhTang() { TT_ChayTl(TT_Tang); }

        static void TT_Tang()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            int chi = PhienThuyLuc.TangDangChon;
            PhienThuyLuc.TangDangChon = -1;
            Point3d p1, p2;
            bool coKhung = TT_HoiKhung(ed, "Góc thứ nhất khung tầng <Enter = cả bản vẽ>: ", out p1, out p2);
            bool enter;
            Point3d g = TT_HoiDiem(ed, "Điểm gốc tầng (giao trục chung mọi tầng) <" + (coKhung ? "góc dưới trái khung" : "0,0") + ">: ", true, out enter);
            if (chi < 0 || chi >= PhienThuyLuc.TangNhap.Count)
            {
                PhienThuyLuc.ThemTang();
                chi = PhienThuyLuc.TangNhap.Count - 1;
            }
            TangQuet t = PhienThuyLuc.TangNhap[chi];
            t.Khung = coKhung ? new double[] { p1.X, p1.Y, p2.X, p2.Y } : null;
            t.GocX = enter ? (coKhung ? p1.X : 0) : g.X;
            t.GocY = enter ? (coKhung ? p1.Y : 0) : g.Y;
            TT_GhiCau("Đã đặt khung và gốc cho " + (string.IsNullOrEmpty(t.Ten) ? "tầng " + (chi + 1) : t.Ten) + ".");
            TT_In(ed, "TANG", "chi=" + chi + " khung=" + (coKhung ? TT_Inv(p1.X) + "," + TT_Inv(p1.Y) + "," + TT_Inv(p2.X) + "," + TT_Inv(p2.Y) : "ca_ban_ve") +
                " goc=" + TT_Inv(t.GocX) + "," + TT_Inv(t.GocY));
        }

        static string TT_Inv(double x) { return SoVn.Inv(x, 3); }

        // ======================= PCCC_TT_GAN =======================
        [CommandMethod("PCCC_TT_GAN", CommandFlags.UsePickSet)]
        public void TT_LenhGan() { TT_ChayTl(TT_Gan); }

        static void TT_Gan()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            PromptSelectionResult sr = ed.SelectImplied();
            if (sr.Status != PromptStatus.OK || sr.Value == null || sr.Value.Count == 0)
            {
                PromptSelectionOptions so = new PromptSelectionOptions();
                so.MessageForAdding = "\nChọn ống / đầu phun / ống đứng cần gán dữ liệu: ";
                sr = ed.GetSelection(so);
            }
            if (sr.Status != PromptStatus.OK || sr.Value == null || sr.Value.Count == 0) { TT_Bao(ed, "Không chọn đối tượng nào."); return; }
            ObjectId[] ids = sr.Value.GetObjectIds();
            string[] tu = { "Caodo", "Dn", "K", "Ongdung", "Bo", "Xoa" };
            string k = TT_HoiTu(ed, "Gán [Caodo/Dn/K/Ongdung/Bo/Xoa] <Dn>: ", tu, "Dn");
            string khoa = null, giaTri = null;
            switch (k)
            {
                case "Caodo":
                    khoa = "z";
                    giaTri = SoVn.Inv(TT_HoiSo(ed, "Cao độ tim ống / đầu so với SÀN tầng (m): ", "m", double.NaN, true, TT_CAO_MIN, TT_CAO_MAX), 4);
                    break;
                case "Dn":
                    {
                        khoa = "dn";
                        for (int lan = 0; ; lan++)
                        {
                            double x = TT_HoiSo(ed, "DN (mm), vd 50: ", "mm", double.NaN, true, 15, 350);
                            int dn = (int)Math.Round(x);
                            if (Math.Abs(x - dn) < 1e-9 && Array.IndexOf(TT_DN_HOP_LE, dn) >= 0) { giaTri = (dn == 70 ? 65 : dn).ToString(CultureInfo.InvariantCulture); break; }
                            if (lan >= 9) throw new System.Exception("DN nhập sai quá 10 lần, dừng lệnh (bản vẽ không đổi)");
                            ed.WriteMessage("\n[TKPCCC] DN phải là một trong: " + string.Join(", ", Array.ConvertAll(TT_DN_HOP_LE, d => d.ToString())) + ".");
                        }
                        break;
                    }
                case "K":
                    {
                        khoa = "k";
                        Bang7336.Nap(null);
                        string dvMa = ThamSoTl.DvKMa(PhienThuyLuc.DsThamSo), dvChu = ThamSoTl.DvKChu(PhienThuyLuc.DsThamSo); // số trần hiểu như ô K của cửa sổ
                        for (int lan = 0; ; lan++)
                        {
                            string s = TT_HoiChu(ed, "K đầu phun (5,6gpm | 80lpm | K80; số không kèm đơn vị = " + dvChu + "): ");
                            string loi = KGhiChu.LoiNhap(s, dvMa, dvChu);
                            if (loi == "")
                            {
                                double kDoc = KGhiChu.DocNhap(s, dvMa);
                                giaTri = SoVn.Inv(kDoc, 6);
                                TT_Bao(ed, "K = " + KGhiChu.HienK(kDoc, "gpm") + " gpm/psi^0,5 = " + SoVn.VietGon(kDoc, 4) + " l/(s·MPa^0,5).");
                                break;
                            }
                            if (lan >= 9) throw new System.Exception("K nhập sai quá 10 lần, dừng lệnh (bản vẽ không đổi)");
                            ed.WriteMessage("\n[TKPCCC] " + loi + ".");
                        }
                        break;
                    }
                case "Ongdung":
                    {
                        khoa = "dung";
                        for (int lan = 0; ; lan++)
                        {
                            giaTri = TT_HoiChu(ed, "Tên ống đứng (vd OD1): ").Trim();
                            if (giaTri != "" && giaTri.IndexOf('#') < 0) break;
                            if (lan >= 9) throw new System.Exception("tên ống đứng trống, dừng lệnh (bản vẽ không đổi)");
                            ed.WriteMessage("\n[TKPCCC] Tên ống đứng không được trống và không chứa '#'.");
                        }
                        break;
                    }
                case "Bo": khoa = "bo"; giaTri = "1"; break;
                case "Xoa": break;
                default: ed.WriteMessage("\n[TKPCCC] Không rõ lựa chọn."); return;
            }
            List<string> da = new List<string>();
            int khoaLayer = 0, soDo = 0, khongK = 0, khoiLa = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BoiCanh bc = khoa == "k" ? new BoiCanh { Tr = tr, Dm = DocDanhMuc(), Alias = DocAlias() } : null;
                TT_QuyUoc qu = khoa == "k" ? TT_DocQuyUoc() : null;
                foreach (ObjectId id in ids)
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead, false) as Entity;
                    if (e == null) continue;
                    LayerTableRecord l = (LayerTableRecord)tr.GetObject(e.LayerId, OpenMode.ForRead);
                    if (l.IsLocked) { khoaLayer++; continue; }
                    Dictionary<string, string> kv = TT_DocXData(e);
                    if (kv.ContainsKey("sodo")) { soDo++; continue; } // ký hiệu sơ đồ của plugin
                    if (khoa == "k")
                    {
                        int nhanK = TT_NhanK(e, kv, bc, qu);
                        if (nhanK < 0) { khongK++; continue; }
                        if (nhanK == 0) khoiLa++;
                    }
                    if (khoa == null) kv.Clear();
                    else kv[khoa] = giaTri;
                    e.UpgradeOpen();
                    TT_GhiXData(db, tr, e, kv);
                    da.Add(e.Handle.ToString());
                }
                tr.Commit();
            }
            if (khoaLayer > 0) ed.WriteMessage("\n[TKPCCC] Bỏ " + khoaLayer + " đối tượng trên layer khoá.");
            if (soDo > 0) ed.WriteMessage("\n[TKPCCC] Bỏ " + soDo + " đối tượng của sơ đồ thủy lực.");
            if (khongK > 0) ed.WriteMessage("\n[TKPCCC] Bỏ " + khongK + " đối tượng không phải đầu phun (tủ họng, ống đứng, thiết bị khác, đối tượng không phải block).");
            if (khoiLa > 0) ed.WriteMessage("\n[TKPCCC] " + khoiLa + " block không có mã / tên đầu phun: đã có K thì lần quét sau tính là ĐẦU PHUN. Chọn nhầm thì chọn lại block đó, PCCC_TT_GAN, Xoa.");
            TT_In(ed, "GAN", "n=" + da.Count + " " + (khoa == null ? "xoa" : khoa + "=" + giaTri));
            int boSua = TT_CungBanVe(doc) ? PhienThuyLuc.BoNhap(da, khoa == null || khoa == "k", khoa == null || khoa == "dn") : 0;
            if (boSua > 0) ed.WriteMessage("\n[TKPCCC] " + boSua + " đối tượng đang có K / DN sửa tay trong cửa sổ: bỏ số sửa tay, theo dữ liệu vừa gán.");
            TT_Bao(ed, (khoa == null ? "Đã xoá dữ liệu gán của " : "Đã gán cho ") + da.Count + " đối tượng" + (da.Count > 0 ? ": quét lại bản vẽ để áp dụng." : "."));
        }

        static string TT_HoiChu(Editor ed, string loiNhac)
        {
            PromptStringOptions o = new PromptStringOptions("\n" + loiNhac);
            o.AllowSpaces = true; // "80 lpm": dấu cách không được là Enter
            PromptResult r = ed.GetString(o);
            if (r.Status != PromptStatus.OK) throw new System.Exception("đã huỷ, bản vẽ không đổi");
            return r.StringResult ?? "";
        }

        // ======================= PCCC_TT_GHIK =======================
        [CommandMethod("PCCC_TT_GHIK")]
        public void TT_LenhGhiK() { TT_ChayTl(TT_GhiK); }

        static void TT_GhiK()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            TT_KiemPhien(doc);
            Editor ed = doc.Editor; Database db = doc.Database;
            if (PhienThuyLuc.KNhap.Count == 0) { TT_In(ed, "GHIK", "n=0 thieu=0 khoa=0"); TT_Bao(ed, "Không có K nào sửa ở thẻ Đầu phun (K)."); return; }
            List<string> da = new List<string>();
            int thieu = 0, khoaLayer = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (KeyValuePair<string, double> kv in PhienThuyLuc.KNhap)
                {
                    ObjectId id = ObjectId.Null;
                    long so;
                    if (!long.TryParse(kv.Key, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out so) || !db.TryGetObjectId(new Handle(so), out id) || id.IsErased)
                    { thieu++; continue; }
                    Entity e = tr.GetObject(id, OpenMode.ForRead, false) as Entity;
                    if (e == null) { thieu++; continue; }
                    LayerTableRecord l = (LayerTableRecord)tr.GetObject(e.LayerId, OpenMode.ForRead);
                    if (l.IsLocked) { khoaLayer++; continue; }
                    Dictionary<string, string> xd = TT_DocXData(e);
                    xd["k"] = SoVn.Inv(kv.Value, 6);
                    e.UpgradeOpen();
                    TT_GhiXData(db, tr, e, xd);
                    da.Add(kv.Key);
                }
                tr.Commit();
            }
            PhienThuyLuc.DaGhiK(da);
            TT_Bao(ed, "Đã ghi K vào " + da.Count + " đầu phun trên bản vẽ.");
            if (thieu > 0) TT_Bao(ed, thieu + " đầu không còn trên bản vẽ (đã xoá?): giữ K đã sửa trong cửa sổ.");
            if (khoaLayer > 0) TT_Bao(ed, khoaLayer + " đầu trên layer khoá: mở khoá rồi ghi lại.");
            TT_In(ed, "GHIK", "n=" + da.Count + " thieu=" + thieu + " khoa=" + khoaLayer);
        }

        // ======================= PCCC_TT_NGUON, PCCC_TT_VUNG =======================
        [CommandMethod("PCCC_TT_NGUON")]
        public void TT_LenhNguon() { TT_ChayTl(TT_Nguon); }

        static void TT_Nguon()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            TT_KiemPhien(doc);
            Editor ed = doc.Editor;
            DuLieuQuet dq = PhienThuyLuc.DuLieu; KetQuaMang kq = PhienThuyLuc.KetQua;
            bool g1, g2;
            double[] n1 = TT_HoiNguon(ed, "Điểm nguồn cấp sprinkler (cụm van / chân trục)", dq.Tang, dq.HeSoMet, dq.Nguon, true, out g1);
            List<double[]> them = g1 ? dq.NguonThem : TT_HoiNguonThem(ed, n1, dq.Tang, dq.HeSoMet);
            double[] n2 = TT_HoiNguon(ed, "Điểm nguồn mạch họng riêng", dq.Tang, dq.HeSoMet, dq.NguonHong, true, out g2);
            TT_KiemDoi(dq, kq);
            if (g1 && g2) TT_Bao(ed, "Giữ nguyên nguồn đang dùng.");
            else { PhienThuyLuc.DatNguon(n1, n2, them); TT_Bao(ed, "Đã đổi nguồn: bấm Tính để tính lại."); }
            TT_In(ed, "NGUON", "nguon=" + TT_ChuDiem(n1) + " nguon_them=" + (them.Count == 0 ? "0" : string.Join(";", them.ConvertAll<string>(TT_ChuDiem).ToArray())) + " nguon_hong=" + TT_ChuDiem(n2));
            TT_InCanhBao(ed, PhienThuyLuc.Mang == null ? null : PhienThuyLuc.Mang.CanhBao, null);
        }

        static string TT_ChuDiem(double[] p)
        {
            return p == null ? "tu_chon" : TT_Inv(p[0]) + "," + TT_Inv(p[1]) + "@" + ((int)p[2]).ToString(CultureInfo.InvariantCulture);
        }

        [CommandMethod("PCCC_TT_VUNG")]
        public void TT_LenhVung() { TT_ChayTl(TT_Vung); }

        static void TT_Vung()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            TT_KiemPhien(doc);
            Editor ed = doc.Editor;
            DuLieuQuet dq = PhienThuyLuc.DuLieu; KetQuaMang kq = PhienThuyLuc.KetQua;
            string cach; List<double[]> dg; int t;
            bool doi = TT_HoiVung(ed, dq.Tang, dq.HeSoMet, true, out cach, out dg, out t);
            TT_KiemDoi(dq, kq);
            if (!doi) { TT_Bao(ed, "Vùng tính hiện tại: " + ThamSoTl.TenVung(dq.CachVung) + "."); return; }
            PhienThuyLuc.DatVung(cach, dg, t);
            TT_Bao(ed, "Đã đổi vùng tính (" + ThamSoTl.TenVung(cach) + "): bấm Tính để tính lại.");
            TT_In(ed, "VUNG", "cach=" + cach + " dinh=" + (dg == null ? 0 : dg.Count) + " tang=" + t);
        }
    }
}
