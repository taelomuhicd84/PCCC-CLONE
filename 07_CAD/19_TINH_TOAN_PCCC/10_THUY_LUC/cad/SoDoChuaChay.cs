// PCCC_TT_SDNL và thao tác spec "so_do_chua_chay": một lần gọi từ mặt bằng ống ra sơ đồ không gian + sơ đồ nguyên lý bơm
// (quét, đặt mái, tính thủy lực, vẽ). Không mở cửa sổ; phiên để lại cho PCCC_TINHTOAN sửa số rồi vẽ lại.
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
        const string TT_MAI_PHANG = "phang";
        const int TT_SO_TIA = 2; // QCVN 10:2025 Bảng H.6: nhà sản xuất, kho hạng A, B, C đến 150 000 m³

        /// Bản vẽ có tủ mà chưa ai nhập số tia đồng thời.
        static bool TT_ThieuSoTia()
        {
            ThamSo t = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_HONG_SO_TIA");
            return t != null && string.IsNullOrEmpty(t.GiaTri) && PhienThuyLuc.Mang.Nut.Exists(n => n.Loai == LoaiNut.Hong);
        }

        class YcSoDo
        {
            public List<TangQuet> Tang = new List<TangQuet>(); public List<Point3d> Nguon = new List<Point3d>();
            public string Kieu = "";                              // "" = theo đường nóc có sẵn trên bản vẽ; TT_MAI_PHANG = bỏ nóc; MaiNha.KEO / CAP
            public List<Point3d[]> Noc = new List<Point3d[]>();   // trống = tự nhận
            public double ZNoc = double.NaN, ZHien = double.NaN, Buoc = MaiNha.BUOC; // NaN = cao tim ống của tầng, độ dốc quy ước
            public Dictionary<string, object> ThamSo = new Dictionary<string, object>();
            public Point3d? Tai;                                  // góc dưới trái sơ đồ không gian; null = chỗ hình vẽ lần trước, chưa có thì bên phải bản vẽ
        }

        [CommandMethod("PCCC_TT_SDNL")]
        public void TT_LenhSdnl() { TT_ChayTl("PCCC_TT_SDNL", TT_Sdnl); }

        static void TT_Sdnl()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument; Editor ed = doc.Editor;
            YcSoDo y = new YcSoDo(); y.Tang = TT_HoiTang(ed, TT_CungBanVe(doc) ? PhienThuyLuc.TangNhap : null);
            TT_QuetSdnl(doc, y);
            DuLieuQuet dq = PhienThuyLuc.DuLieu; string[] tu = { "Giu", "Phang", "Keo", "Giatcap" };
            if (dq.Noc.Count == 0) tu = new string[] { "Phang", "Keo", "Giatcap" };
            string mai = TT_HoiTu(ed, "Ống theo mái [" + string.Join("/", tu) + "] <" + tu[0] + ">: ", tu, tu[0]);
            if (mai == "Phang") y.Kieu = TT_MAI_PHANG;
            if (mai == "Keo" || mai == "Giatcap")
            {
                y.Kieu = mai == "Keo" ? MaiNha.KEO : MaiNha.CAP; int tang = TT_TangMaiMd(dq); Point3d[] noc = TT_NocTuNhan(dq, tang);
                if (noc == null) throw new System.Exception("không nhận được nóc: " + dq.Tang[tang].Ten + " không có ống nhánh; đặt nóc bằng PCCC_TT_MAI (nhánh Chon) rồi chạy lại");
                y.Noc.Add(noc);
                double hien = dq.Tang[tang].CaoOng;
                y.ZHien = TT_HoiSo(ed, "Cao tim ống ở mái hiên so với sàn (m) <" + SoVn.VietGon(hien, 3) + ">: ", "m", hien, true, TT_CAO_MIN, TT_CAO_MAX);
                double cao = TT_CaoNocMd(dq, tang, noc, y.ZHien);
                y.ZNoc = TT_HoiSo(ed, "Cao tim ống ở nóc so với sàn (m) <" + SoVn.VietGon(cao, 3) + ">: ", "m", cao, true, TT_CAO_MIN, TT_CAO_MAX);
                if (mai == "Giatcap") y.Buoc = TT_HoiSo(ed, "Chiều dài mỗi cấp (m) <" + SoVn.VietGon(y.Buoc, 3) + ">: ", "m", y.Buoc, true, 0.5, 1000);
            }
            ThamSo nhom = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_NHOM");
            if (nhom != null && string.IsNullOrEmpty(nhom.GiaTri))
            {
                PromptResult r = ed.GetString("\nNhóm nguy cơ phát sinh cháy, TCVN 7336 Phụ lục A (" + string.Join(", ", nhom.LuaChon) + ") <Enter = chỉ vẽ mạng, không tính>: ");
                if (r.Status == PromptStatus.Cancel) throw new System.Exception("đã huỷ, bản vẽ không đổi");
                if (!string.IsNullOrEmpty(r.StringResult)) y.ThamSo["TL_NHOM"] = r.StringResult.Trim();
            }
            if (TT_ThieuSoTia()) y.ThamSo["TL_HONG_SO_TIA"] = TT_HoiSo(ed, "Số tia họng nước chữa cháy đồng thời, QCVN 10:2025 Bảng H.5, H.6 <" + TT_SO_TIA + ">: ", "", TT_SO_TIA, true, 1, 10);
            bool enter; Point3d p = TT_HoiDiem(ed, "Chỗ đặt sơ đồ, góc dưới trái <Enter = tự chọn>: ", true, out enter); if (!enter) y.Tai = p;
            TT_VeSdnl(doc, y);
        }

        static void TT_QuetSdnl(Document doc, YcSoDo y)
        {
            string loi = TT_KiemBangTang(y.Tang, false); if (loi != "") throw new System.Exception(loi);
            Dictionary<string, string> nhan; DuLieuQuet cu = PhienThuyLuc.BatDauQuet(TT_CungBanVe(doc), out nhan);
            KiemDonVi(doc); double heSo = HeSoMet(doc.Database); // trước mọi phép đổi m -> đơn vị bản vẽ
            if (cu != null) cu = PhienThuyLuc.CanQuetLai(y.Tang) ? null : PhienThuyLuc.TheoHeSo(cu, heSo); // khung, gốc như cũ thì giữ nguồn, vùng đã chọn
            TT_ChayQuet(doc, y.Tang, heSo, nhan, delegate(DuLieuQuet d)
            {
                if (cu != null) { d.Nguon = cu.Nguon; d.NguonThem = cu.NguonThem; d.NguonHong = cu.NguonHong; d.CachVung = cu.CachVung; d.DaGiac = cu.DaGiac; d.TangVung = cu.TangVung; }
                List<double[]> ng = y.Nguon.ConvertAll<double[]>(p => TT_DiemChung(p, y.Tang, heSo));
                if (ng.Contains(null)) throw new System.Exception("điểm nguồn nằm ngoài khung mọi tầng");
                if (ng.Count > 0) { d.Nguon = ng[0]; d.NguonThem = ng.GetRange(1, ng.Count - 1); }
            });
            if (PhienThuyLuc.Mang == null || PhienThuyLuc.Mang.Doan.Count == 0) throw new System.Exception("không thấy ống chữa cháy trong khung: kiểm khung, layer ống (cửa sổ PCCC_TINHTOAN, thẻ Số quét được)");
        }

        /// Sau khi quét: mái, tham số, tính, vẽ hai sơ đồ. Trả bản tóm tắt cho spec.
        static Dictionary<string, object> TT_VeSdnl(Document doc, YcSoDo y)
        {
            Editor ed = doc.Editor; Database db = doc.Database; DuLieuQuet dq = PhienThuyLuc.DuLieu; List<string> bao = new List<string>();
            if (y.Kieu == TT_MAI_PHANG && dq.Noc.Count > 0)
            {
                using (Transaction tr = db.TransactionManager.StartTransaction()) { foreach (Line l in TT_CacNoc(db, tr)) if (TT_TimTang(dq, TT_Giua(l)) >= 0) { l.UpgradeOpen(); l.Erase(); } tr.Commit(); }
                TT_CapNhatMai(doc);
            }
            else if (y.Kieu == MaiNha.KEO || y.Kieu == MaiNha.CAP)
            {
                int tang = TT_TangMaiMd(dq); List<Point3d[]> noc = y.Noc;
                if (noc.Count == 0) { Point3d[] t = TT_NocTuNhan(dq, tang); if (t == null) bao.Add("Không nhận được nóc mái (không có ống nhánh): vẽ ống phẳng."); else noc.Add(t); }
                if (noc.Count > 0)
                {
                    double hien = double.IsNaN(y.ZHien) ? dq.Tang[tang].CaoOng : y.ZHien, cao = double.IsNaN(y.ZNoc) ? TT_CaoNocMd(dq, tang, noc[0], hien) : y.ZNoc;
                    if (double.IsNaN(y.ZNoc)) bao.Add("Cao tim ống ở nóc tự lấy " + SoVn.VietGon(cao, 2) + " m theo độ dốc quy ước " + SoVn.VietGon(MaiNha.DOC * 100, 1) + " %: khác bản vẽ thì ghi z_noc.");
                    TT_DatNoc(doc, noc, new List<ObjectId>(), TT_KvNoc(y.Kieu, cao, hien, y.Buoc), tang);
                }
            }
            if (TT_ThieuSoTia() && !y.ThamSo.ContainsKey("TL_HONG_SO_TIA"))
            {
                y.ThamSo["TL_HONG_SO_TIA"] = TT_SO_TIA;
                bao.Add("Số tia họng nước tự lấy " + TT_SO_TIA + " (QCVN 10:2025 Bảng H.6, hạng A, B, C đến 150 000 m³): nhà khác loại thì ghi so_tia.");
            }
            if (y.ThamSo.Count > 0) ThamSoTl.GhiDe(PhienThuyLuc.DsThamSo, y.ThamSo, PhienThuyLuc.VeBom, PhienThuyLuc.HangOng, bao);
            TT_TinhVaIn(ed);

            KetQuaMang kq = PhienThuyLuc.KetQua; bool coKq = kq != null && kq.Loi.Count == 0; double chu = PhienThuyLuc.CaoChuSoDo() / HeSoMet(db);
            Point3d tai;
            if (y.Tai != null) tai = y.Tai.Value;
            else
            {
                Extents3d? cu = TT_HopDau(db, (v, l) => v == "thuyluc" && l != "PCCC_TT_SD_BANG"), het = cu == null ? TT_HopDau(db, (v, l) => v == null) : null;
                tai = cu != null ? cu.Value.MinPoint : het != null ? new Point3d(het.Value.MaxPoint.X + 40 * chu, het.Value.MinPoint.Y, 0) : Point3d.Origin;
            }
            Dictionary<string, object> ra = new Dictionary<string, object>(); int ve = TT_VeSoDoKg(doc, tai);
            ra["sodo"] = new object[] { Math.Round(tai.X, 3), Math.Round(tai.Y, 3) };
            if (coKq)
            {
                Extents3d kg = TT_HopDau(db, (v, l) => v == "thuyluc").Value; Extents3d? cu = TT_HopDau(db, (v, l) => v == "bom"); // góc trên trái sơ đồ bơm: chỗ cũ, sơ đồ không gian lấn tới thì sang phải
                bool lan = cu == null || (cu.Value.MinPoint.X < kg.MaxPoint.X && cu.Value.MaxPoint.X > kg.MinPoint.X && cu.Value.MinPoint.Y < kg.MaxPoint.Y && cu.Value.MaxPoint.Y > kg.MinPoint.Y);
                Point3d g = lan ? new Point3d(kg.MaxPoint.X + 40 * chu, kg.MaxPoint.Y, 0) : new Point3d(cu.Value.MinPoint.X, cu.Value.MaxPoint.Y, 0);
                ve += TT_VeSoDoBom(doc, g); ra["bom"] = new object[] { Math.Round(g.X, 3), Math.Round(g.Y, 3) };
                BomChon b = TrinhBayTl.ChonBom(kq, PhienThuyLuc.DauVao); ra["q_ls"] = Math.Round(b.Q, 2); ra["h_m"] = Math.Round(b.H, 2); ra["be_m3"] = Math.Round(b.VBe, 1);
            }
            else if (kq != null) ra["loi_tinh"] = kq.Loi.ToArray();
            MangOng m = PhienThuyLuc.Mang; double dai = 0; foreach (DoanMang d in m.Doan) if (d.Khoa != MangOng.KHOA_NGUON_AO) dai += d.L;
            ra["ve"] = ve; ra["dau_phun"] = m.Nut.FindAll(n => n.Loai == LoaiNut.DauPhun).Count; ra["tu"] = m.Nut.FindAll(n => n.Loai == LoaiNut.Hong).Count; ra["ong_m"] = Math.Round(dai, 1);
            bao.AddRange(m.CanhBao); if (bao.Count > 12) { int du = bao.Count - 12; bao.RemoveRange(12, du); bao.Add("… còn " + du + " cảnh báo, xem cửa sổ PCCC_TINHTOAN, thẻ Số quét được."); }
            if (bao.Count > 0) ra["canh_bao"] = bao.ToArray();
            TT_In(ed, "SDNL", "ve=" + ve + " dau=" + ra["dau_phun"] + " tu=" + ra["tu"] + " ong=" + SoVn.Inv(dai, 1) + " tinh=" + (coKq ? 1 : 0) + " tai=" + SoVn.Inv(tai.X, 3) + ";" + SoVn.Inv(tai.Y, 3));
            PhienThuyLuc.XongLenh(coKq ? "Đã vẽ sơ đồ không gian và sơ đồ nguyên lý bơm." : "Đã vẽ sơ đồ không gian; chưa tính được nên chưa có sơ đồ bơm: " + (kq == null ? "" : kq.Loi[0]));
            return ra;
        }

        /// Hộp bao các đối tượng ModelSpace mà chon(giá trị khoá "sodo" hoặc null, tên layer) nhận; null = không có.
        static Extents3d? TT_HopDau(Database db, Func<string, string, bool> chon)
        {
            Extents3d? hop = null;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead, false) as Entity; string v; if (e == null) continue;
                    TT_DocXData(e).TryGetValue("sodo", out v); if (!chon(v, e.Layer)) continue;
                    try { Extents3d k = e.GeometricExtents; if (hop != null) k.AddExtents(hop.Value); hop = k; } catch (System.Exception) { } // đường dài vô hạn, chữ trống: không có hộp bao
                }
                tr.Commit();
            }
            return hop;
        }

        /// {"op":"so_do_chua_chay","khung":[[x1,y1],[x2,y2],…],"cao_san":0,"cao_ong":7,"mai":"keo","z_noc":10,"nhom":"2"}: mọi khoá trừ cao_ong bỏ được.
        static void OpSoDoChuaChay(GoiSpec g, Dictionary<string, object> o)
        {
            List<Point3d> k = Lay(o, "khung") == null ? new List<Point3d>() : DsP(g, Lay(o, "khung"), "khung"), goc = Lay(o, "goc") == null ? new List<Point3d>() : DsP(g, Lay(o, "goc"), "goc");
            if (k.Count % 2 != 0) throw new System.Exception("\"khung\" cần số điểm chẵn: mỗi hai góc một khung");
            YcSoDo y = new YcSoDo(); y.ZHien = Lay(o, "z_hien") == null ? double.NaN : TT_CaoOp(o, "z_hien"); y.ZNoc = Lay(o, "z_noc") == null ? double.NaN : TT_CaoOp(o, "z_noc");
            for (int i = 0; i < Math.Max(1, k.Count / 2); i++)
            {
                TangQuet t = new TangQuet(); t.Chi = i; t.CaoSan = TT_SoThu(Lay(o, "cao_san"), i, 0); t.CaoOng = TT_SoThu(Lay(o, "cao_ong"), i, y.ZHien);
                if (double.IsNaN(t.CaoOng)) throw new System.Exception("thiếu \"cao_ong\": cao tim ống so với sàn, mét");
                if (k.Count > 0)
                {
                    Point3d a = k[2 * i], b = k[2 * i + 1]; t.Khung = new double[] { Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y) };
                    t.GocX = i < goc.Count ? goc[i].X : t.Khung[0]; t.GocY = i < goc.Count ? goc[i].Y : t.Khung[1];
                }
                y.Tang.Add(t);
            }
            y.Kieu = LayChu(o, "mai", ""); y.Buoc = LaySo(o, "buoc", MaiNha.BUOC);
            if (y.Kieu != "" && y.Kieu != TT_MAI_PHANG && y.Kieu != MaiNha.KEO && y.Kieu != MaiNha.CAP) throw new System.Exception("\"mai\" là \"" + TT_MAI_PHANG + "\", \"" + MaiNha.KEO + "\" (theo kèo) hoặc \"" + MaiNha.CAP + "\" (giật cấp)");
            List<Point3d> noc = Lay(o, "noc") == null ? new List<Point3d>() : DsP(g, Lay(o, "noc"), "noc"); if (noc.Count % 2 != 0) throw new System.Exception("\"noc\" cần số điểm chẵn: mỗi hai điểm một đường nóc");
            for (int i = 0; i < noc.Count; i += 2) y.Noc.Add(new Point3d[] { noc[i], noc[i + 1] });
            if (Lay(o, "nguon") != null) y.Nguon = DsP(g, Lay(o, "nguon"), "nguon");
            if (Lay(o, "tai") != null) y.Tai = DsP(g, new object[] { Lay(o, "tai") }, "tai")[0];
            Dictionary<string, object> ts = Lay(o, "tham_so") as Dictionary<string, object>; if (ts != null) y.ThamSo = new Dictionary<string, object>(ts);
            if (Lay(o, "nhom") != null) y.ThamSo["TL_NHOM"] = LayChu(o, "nhom", "");
            if (Lay(o, "so_tia") != null) y.ThamSo["TL_HONG_SO_TIA"] = Lay(o, "so_tia");
            TT_QuetSdnl(g.Doc, y);
            Dictionary<string, object> ra = TT_VeSdnl(g.Doc, y); ra["op"] = "so_do_chua_chay";
            g.KqDoc.Add(ra); g.Ve += (int)ra["ve"];
        }

        // số thứ i của một số hoặc một mảng số; mảng ngắn hơn thì lấy số cuối
        static double TT_SoThu(object v, int i, double md)
        {
            object[] a = v as object[]; if (a != null) v = a.Length == 0 ? null : a[Math.Min(i, a.Length - 1)];
            return v == null ? md : D(v);
        }
    }
}
