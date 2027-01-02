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

        /// Số tia tự lấy khi chưa ai nhập: QCVN 10:2025 Bảng H.6, nhà sản xuất, kho hạng A, B, C đến 150 000 m³ (bậc IV cấp S2, S3 hạng C là 3 tia, câu báo có nói).
        static int TT_SoTiaMd() { return Bang7336.CacHangH56().Find(r => r.Bang == "H.6" && r.DoiTuong.Contains("hạng A, B, C") && r.DieuKien.Contains("≤ 150")).SoTia; }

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
            public int TangMai = -1;                              // tầng đặt mái đã chọn; -1 = tầng có Noc, không có Noc thì tầng cao nhất có đầu phun
            public Action SauTinh;                                // chạy sau khi tính, trước khi vẽ
            public List<string> Bao = new List<string>();         // cảnh báo, câu quan trọng đứng trước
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
                y.Kieu = mai == "Keo" ? MaiNha.KEO : MaiNha.CAP; int tang = y.TangMai = TT_TangMai(ed, dq); Point3d[] noc = TT_NocTuNhan(dq, tang);
                if (noc == null) throw new System.Exception("không nhận được nóc: " + dq.Tang[tang].Ten + " không có ống nhánh; đặt nóc bằng PCCC_TT_MAI (nhánh Chon) rồi chạy lại");
                y.Noc.Add(noc);
                double hien = dq.Tang[tang].CaoOng;
                y.ZHien = TT_HoiSo(ed, "Cao tim ống ở mái hiên so với sàn (m) <" + SoVn.VietGon(hien, 3) + ">: ", "m", hien, true, TT_CAO_MIN, TT_CAO_MAX);
                double cao = TT_CaoNocMd(dq, tang, y.Noc, y.ZHien);
                y.ZNoc = TT_HoiSo(ed, "Cao tim ống ở nóc so với sàn (m) <" + SoVn.VietGon(cao, 3) + ">: ", "m", cao, true, TT_CAO_MIN, TT_CAO_MAX);
                if (mai == "Giatcap") y.Buoc = TT_HoiSo(ed, "Chiều dài mỗi cấp (m) <" + SoVn.VietGon(y.Buoc, 3) + ">: ", "m", y.Buoc, true, 0.5, 1000);
            }
            ThamSo nhom = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_NHOM");
            if (nhom != null && string.IsNullOrEmpty(nhom.GiaTri))
            {
                PromptResult r = ed.GetString("\nNhóm nguy cơ phát sinh cháy, TCVN 7336 Phụ lục A (" + string.Join(", ", nhom.LuaChon) + ") <Enter = chỉ vẽ mạng, không tính, xoá sơ đồ bơm cũ nếu có>: ");
                if (r.Status == PromptStatus.Cancel) throw new System.Exception("đã huỷ, bản vẽ không đổi");
                if (!string.IsNullOrEmpty(r.StringResult)) y.ThamSo["TL_NHOM"] = r.StringResult.Trim();
            }
            if (TT_ThieuSoTia())
            {
                double st = TT_HoiSo(ed, "Số tia họng nước chữa cháy đồng thời, QCVN 10:2025 Bảng H.5, H.6 <" + TT_SoTiaMd() + ">: ", "", double.NaN, false, 1, 10);
                if (!double.IsNaN(st)) y.ThamSo["TL_HONG_SO_TIA"] = st; // Enter: số tự lấy, có cảnh báo
            }
            bool enter; Point3d p = TT_HoiDiem(ed, "Chỗ đặt sơ đồ, góc dưới trái <Enter = tự chọn>: ", true, out enter); if (!enter) y.Tai = p;
            TT_VeSdnl(doc, y);
            TT_InCanhBao(ed, y.Bao, null);
        }

        static void TT_QuetSdnl(Document doc, YcSoDo y)
        {
            string loi = TT_KiemBangTang(y.Tang, false); if (loi != "") throw new System.Exception(loi);
            Dictionary<string, string> nhan; DuLieuQuet cu = PhienThuyLuc.BatDauQuet(TT_CungBanVe(doc), out nhan);
            KiemDonVi(doc); double heSo = HeSoMet(doc.Database); // trước mọi phép đổi m -> đơn vị bản vẽ
            bool doiTang = cu != null && PhienThuyLuc.CanQuetLai(y.Tang);
            if (cu != null) cu = doiTang ? null : PhienThuyLuc.TheoHeSo(cu, heSo); // khung, gốc như cũ thì giữ nguồn, vùng đã chọn
            TT_ChayQuet(doc, y.Tang, heSo, nhan, delegate(DuLieuQuet d)
            {
                if (cu != null) { d.Nguon = cu.Nguon; d.NguonThem = cu.NguonThem; d.NguonHong = cu.NguonHong; d.CachVung = cu.CachVung; d.DaGiac = cu.DaGiac; d.TangVung = cu.TangVung; }
                List<double[]> ng = y.Nguon.ConvertAll<double[]>(p => TT_DiemChung(p, y.Tang, heSo));
                if (ng.Contains(null)) throw new System.Exception("điểm nguồn nằm ngoài khung mọi tầng");
                if (ng.Count > 0) { d.Nguon = ng[0]; d.NguonThem = ng.GetRange(1, ng.Count - 1); }
                else if (d.Nguon == null && d.UngVienNguon.FindAll(p => p.Length > 3 && p[3] > 0).Count > 1)
                    y.Bao.Add("Mặt bằng có từ hai công tắc dòng chảy mà không khai \"nguon\": máy chỉ lấy một chỗ làm nguồn. Mỗi đường ống cấp một cái (cum_van \"fs\") thì khai \"nguon\" đủ các đầu ống như lúc gọi cum_van, không thì ống cấp kia vẽ cụt.");
                if (y.Noc.Exists(p => TT_DiemChung(TT_Giua(p), y.Tang, heSo) == null)) throw new System.Exception("đường nóc nằm ngoài khung mọi tầng (xét điểm giữa đường nóc)");
                if (doiTang && PhienThuyLuc.MatNguonVung(d))
                {
                    y.Bao.Add("Khung hoặc gốc tầng đã đổi: nguồn và vùng tính trở về tự chọn, chọn lại bằng nút Nguồn…, Vùng….");
                    d.CanhBao.Insert(0, y.Bao[y.Bao.Count - 1]);
                }
            });
            if (PhienThuyLuc.Mang == null || PhienThuyLuc.Mang.Doan.Count == 0) throw new System.Exception("không thấy ống chữa cháy trong khung: kiểm khung, layer ống (cửa sổ PCCC_TINHTOAN, thẻ Số quét được)");
        }

        /// Sau khi quét: mái, tham số, tính, vẽ hai sơ đồ. Trả bản tóm tắt cho spec.
        static Dictionary<string, object> TT_VeSdnl(Document doc, YcSoDo y)
        {
            Editor ed = doc.Editor; Database db = doc.Database; DuLieuQuet dq = PhienThuyLuc.DuLieu; List<string> bao = y.Bao;
            if (y.Kieu == TT_MAI_PHANG && dq.Noc.Count > 0)
            {
                using (Transaction tr = db.TransactionManager.StartTransaction()) { TT_LayerAn(db, tr, TT_LAYER_NOC, 6); foreach (Line l in TT_CacNoc(db, tr)) if (TT_TimTang(dq, TT_Giua(l)) >= 0) { l.UpgradeOpen(); l.Erase(); } tr.Commit(); }
                TT_CapNhatMai(doc);
            }
            else if (y.Kieu == MaiNha.KEO || y.Kieu == MaiNha.CAP)
            {
                if (y.Noc.Count == 0)
                {
                    y.TangMai = TT_TangMaiMd(dq); Point3d[] t = TT_NocTuNhan(dq, y.TangMai); HashSet<int> coDau = new HashSet<int>();
                    foreach (NutMang n in PhienThuyLuc.Mang.Nut) if (n.Loai == LoaiNut.DauPhun) coDau.Add(n.Tang);
                    if (t == null) bao.Add("Không nhận được nóc mái (không có ống nhánh): vẽ ống phẳng."); else y.Noc.Add(t);
                    if (t != null && coDau.Count > 1) bao.Add("Có " + coDau.Count + " tầng có đầu phun: mái đặt cho tầng cao nhất, «" + dq.Tang[y.TangMai].Ten + "»; mái ở tầng khác thì ghi noc trong khung của tầng đó.");
                }
                for (int tang = 0; tang < dq.Tang.Count; tang++)
                {
                    List<Point3d[]> noc = y.Noc.FindAll(p => (y.TangMai >= 0 ? y.TangMai : TT_TimTang(dq, TT_Giua(p))) == tang); if (noc.Count == 0) continue;
                    // tờ đã gộp sang tờ cùng cao sàn không còn nút nào: không có bề rộng để tính cao nóc
                    if (double.IsNaN(y.ZNoc) && !PhienThuyLuc.Mang.Nut.Exists(n => n.Tang == tang)) throw new System.Exception("«" + dq.Tang[tang].Ten + "» không có ống riêng để tính cao nóc: ghi z_noc, hoặc vẽ noc trong khung có đầu phun");
                    double hien = double.IsNaN(y.ZHien) ? dq.Tang[tang].CaoOng : y.ZHien, cao = double.IsNaN(y.ZNoc) ? TT_CaoNocMd(dq, tang, noc, hien) : y.ZNoc;
                    if (double.IsNaN(y.ZNoc)) bao.Add("Cao tim ống ở nóc tự lấy " + SoVn.VietGon(cao, 2) + " m theo độ dốc quy ước " + SoVn.VietGon(MaiNha.DOC * 100, 1) + " %: khác bản vẽ thì ghi z_noc.");
                    TT_DatNoc(doc, noc, new List<ObjectId>(), TT_KvNoc(y.Kieu, cao, hien, y.Buoc), tang);
                }
            }
            if (TT_ThieuSoTia() && !y.ThamSo.ContainsKey("TL_HONG_SO_TIA"))
            {
                ThamSo st = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_HONG_SO_TIA"); st.GiaTri = TT_SoTiaMd().ToString(); st.Nguon = NguonSo.MacDinh; // không phải số người dùng nhập: quét lại thì báo lại
                bao.Add("Số tia họng nước tự lấy " + st.GiaTri + " (QCVN 10:2025 Bảng H.6: nhà sản xuất, kho hạng A, B, C đến 150 000 m³, trừ nhà bậc IV cấp S2, S3 hạng C là 3 tia): nhà khác loại thì nhập số tia (spec: so_tia).");
            }
            ThamSo bdk = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_VI_TRI_BDK"); // van báo động vẽ trên mặt bằng thì sơ đồ đặt ở đó, không đặt ở trạm bơm
            if (bdk.Nguon == NguonSo.MacDinh) bdk.GiaTri = ThamSoTl.VI_TRI_BDK[dq.UngVienNguon.Exists(p => p.Length < 4 || p[3] == 0) ? 1 : 0];
            if (y.ThamSo.Count > 0) ThamSoTl.GhiDe(PhienThuyLuc.DsThamSo, y.ThamSo, PhienThuyLuc.VeBom, PhienThuyLuc.HangOng, bao);
            ThamSo q1 = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_Q1"); if (q1.Nguon == NguonSo.MacDinh) { q1.GiaTri = ""; q1.Nguon = NguonSo.Tinh; } // q1 máy nâng ở lần vẽ trước: tính lại từ đầu
            TT_TinhVaIn(ed);
            KetQuaMang kq = PhienThuyLuc.KetQua; DauVaoMang dv0 = PhienThuyLuc.DauVao;
            if (kq != null && kq.Loi.Count == 0 && !kq.ChiHong && kq.DauChuDao >= 0 && double.IsNaN(dv0.Q1) && kq.P1 < dv0.PMinHang)
            {
                double k0 = PhienThuyLuc.Mang.Nut[kq.DauChuDao].K; if (!(k0 > 0)) k0 = dv0.KMacDinh;
                q1.GiaTri = SoVn.Viet(Math.Ceiling(1000 * k0 * Math.Sqrt(dv0.PMinHang)) / 1000, 3); q1.Nguon = NguonSo.MacDinh;
                bao.Insert(0, "Đầu chủ đạo theo Ω·i = " + SoVn.Viet(kq.Q1, 3) + " l/s chỉ có P1 = " + SoVn.Viet(kq.P1, 4) + " MPa, dưới áp tối thiểu " + SoVn.VietGon(dv0.PMinHang, 3) + " MPa của đầu phun (TCVN 7336:2021 B.1.9): máy lấy q1 = " + q1.GiaTri + " l/s rồi tính lại vùng, bơm, bể; muốn số khác thì nhập tham số TL_Q1.");
                TT_TinhVaIn(ed); kq = PhienThuyLuc.KetQua;
            }
            bool coKq = kq != null && kq.Loi.Count == 0; if (coKq && y.SauTinh != null) y.SauTinh();
            double chu = PhienThuyLuc.CaoChuSoDo() / HeSoMet(db);
            if (!coKq)
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    if (TT_XoaTheoDau(db, tr, "sodo", "bom") > 0) bao.Insert(0, "Chưa tính được: đã xoá sơ đồ nguyên lý bơm và bảng bơm của lần tính trước.");
                    tr.Commit();
                }
            Point3d tai;
            if (y.Tai != null) tai = y.Tai.Value;
            else
            {
                // bảng dài hơn hình thì hộp có bảng thấp hơn chỗ đặt; layer bảng người dùng đổi tên được nên xét kiểu đối tượng
                string pa = TT_PaSoDo(); Extents3d? cu = TT_HopDau(db, (v, p, e) => v == "thuyluc" && p == pa && !(e is Table)), het = cu == null ? TT_HopDau(db, (v, p, e) => true) : null;
                tai = cu != null ? cu.Value.MinPoint : het != null ? new Point3d(het.Value.MaxPoint.X + 40 * chu, het.Value.MinPoint.Y, 0) : Point3d.Origin;
            }
            Dictionary<string, object> ra = new Dictionary<string, object>(); int ve = TT_VeSoDoKg(doc, tai);
            ra["sodo"] = new object[] { Math.Round(tai.X, 3), Math.Round(tai.Y, 3) };
            if (coKq)
            {
                Extents3d kg = TT_HopDau(db, (v, p, e) => v == "thuyluc").Value; Extents3d? cu = TT_HopDau(db, (v, p, e) => v == "bom"); // góc trên trái sơ đồ bơm: chỗ cũ, sơ đồ không gian lấn tới thì sang phải
                bool lan = cu == null || (cu.Value.MinPoint.X < kg.MaxPoint.X && cu.Value.MaxPoint.X > kg.MinPoint.X && cu.Value.MinPoint.Y < kg.MaxPoint.Y && cu.Value.MaxPoint.Y > kg.MinPoint.Y);
                Point3d g = lan ? new Point3d(kg.MaxPoint.X + 40 * chu, kg.MaxPoint.Y, 0) : new Point3d(cu.Value.MinPoint.X, cu.Value.MaxPoint.Y, 0);
                ve += TT_VeSoDoBom(doc, g); SoLieuBom sl = SoLieuBom.Tu(PhienThuyLuc.Mang, kq, PhienThuyLuc.DauVao); bao.Insert(0, "Sơ đồ bơm: " + TT_DnTuChon(sl) + string.Join(" ", sl.Nhac(!kq.ChiHong).ToArray())); ra["tram"] = TT_TramBom(sl); ra["bom"] = new object[] { Math.Round(g.X, 3), Math.Round(g.Y, 3) };
                BomChon b = TrinhBayTl.ChonBom(kq, PhienThuyLuc.DauVao); ra["q_ls"] = Math.Round(b.Q, 2); ra["h_m"] = Math.Round(b.H, 2); ra["be_m3"] = Math.Round(b.VBe, 1);
                ra["ket_luan"] = SoTinh.ChuMuc(kq.So.KetLuan());
                List<PhepKiem> hong = kq.So.Kiem.FindAll(k => k.Muc == MucDat.KhongDat); if (hong.Count > 0) ra["chua_dat"] = hong.ConvertAll(k => k.Ten + ": " + k.GiaTri + "; cần " + k.DieuKien).ToArray();
                object[] chuDao = TT_ToaDoChuDao(db); if (chuDao != null) ra["dau_chu_dao"] = chuDao;
            }
            else if (kq != null) ra["loi_tinh"] = kq.Loi.ToArray();
            MangOng m = PhienThuyLuc.Mang; double dai = 0; foreach (DoanMang d in m.Doan) if (d.Khoa != MangOng.KHOA_NGUON_AO) dai += d.L;
            ra["ve"] = ve; ra["dau_phun"] = m.Nut.FindAll(n => n.Loai == LoaiNut.DauPhun).Count; ra["tu"] = m.Nut.FindAll(n => n.Loai == LoaiNut.Hong).Count; ra["ong_m"] = Math.Round(dai, 1);
            foreach (List<string> ds in new List<string>[] { kq == null ? new List<string>() : kq.CanhBao, dq.CanhBao, m.CanhBao }) foreach (string s in ds) if (!bao.Contains(s)) bao.Add(s);
            List<string> gon = bao.GetRange(0, Math.Min(12, bao.Count)); if (bao.Count > 12) gon.Add("… còn " + (bao.Count - 12) + " cảnh báo, xem cửa sổ PCCC_TINHTOAN, thẻ Số quét được.");
            if (gon.Count > 0) ra["canh_bao"] = gon.ToArray();
            TT_In(ed, "SDNL", "ve=" + ve + " dau=" + ra["dau_phun"] + " tu=" + ra["tu"] + " ong=" + SoVn.Inv(dai, 1) + " tinh=" + (coKq ? 1 : 0) + " tai=" + SoVn.Inv(tai.X, 3) + ";" + SoVn.Inv(tai.Y, 3));
            PhienThuyLuc.XongLenh(coKq ? "Đã vẽ sơ đồ không gian và sơ đồ nguyên lý bơm." : "Đã vẽ sơ đồ không gian; chưa tính được nên chưa có sơ đồ bơm: " + (kq == null ? "" : kq.Loi[0]));
            return ra;
        }

        /// Các cỡ ống trạm bơm máy tự chọn vì bảng Về bơm không có: báo ở cảnh báo, không in lên hình.
        static string TT_DnTuChon(SoLieuBom s)
        {
            List<string> ds = new List<string>(); if (s.HutTuChon) ds.Add("hút DN" + s.DnHut); if (s.CoBu) ds.Add("bơm bù DN" + s.DnBu);
            foreach (RaBom r in s.Ra) if (r.TuChon) ds.Add(r.Ten.Substring(0, 1).ToLower() + r.Ten.Substring(1) + " DN" + r.Dn + (r.Ten.StartsWith("Ra họng nước") ? " (đề xuất: " + SoVn.VietGon(SoLieuBom.V_DAY, 1) + " m/s, không dưới DN họng)" : ""));
            if (ds.Count == 0) return ""; return "ống máy tự chọn theo vận tốc hút ≤ " + SoVn.VietGon(TriSoTl.V_HUT, 1) + " m/s, tuyến ra ≤ " + SoVn.VietGon(TriSoTl.V_MAX, 1) + " m/s (TCVN 7336:2021 B.1.9): " + string.Join(", ", ds.ToArray()) + ". ";
        }

        /// Hộp bao các đối tượng ModelSpace mà chon(giá trị khoá "sodo", khoá "pa", null = không có; đối tượng) nhận; null = không có.
        static Extents3d? TT_HopDau(Database db, Func<string, string, Entity, bool> chon)
        {
            Extents3d? hop = null;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead, false) as Entity; string v, pa; if (e == null) continue;
                    Dictionary<string, string> xd = TT_DocXData(e); if (TT_LaBanChep(e, xd)) xd.Clear(); xd.TryGetValue("sodo", out v); xd.TryGetValue("pa", out pa); if (!chon(v, pa, e)) continue;
                    try { Extents3d k = e.GeometricExtents; if (hop != null) k.AddExtents(hop.Value); hop = k; } catch (System.Exception) { } // đường dài vô hạn, chữ trống: không có hộp bao
                }
                tr.Commit();
            }
            return hop;
        }

        // tham số ("mã=giá trị") và nguồn (DauNguon) spec đã ghi vào phiên: chạy lần lượt nhiều bản vẽ thì không coi là số người dùng nhập
        static readonly HashSet<string> TT_TuSpec = new HashSet<string>();

        /// {"op":"so_do_chua_chay","khung":[[x1,y1],[x2,y2],…],"cao_san":0,"cao_ong":7,"mai":"keo","z_noc":10,"nhom":"2"}: mọi khoá trừ cao_ong bỏ được.
        static void OpSoDoChuaChay(GoiSpec g, Dictionary<string, object> o)
        {
            bool cung = TT_CungBanVe(g.Doc);
            if (PhienThuyLuc.DuLieu != null && !cung && PhienThuyLuc.CoNhap(TT_TuSpec) && !LayCo(o, "bo_phien", false))
                throw new System.Exception("phiên thủy lực đang giữ số đã nhập (tham số, K, DN, nguồn, vùng, Nhận là, về bơm, phương án) của bản vẽ \"" + System.IO.Path.GetFileName(PhienThuyLuc.BanVe) + "\", chạy ở bản vẽ này thì mất: thêm \"bo_phien\":true để bỏ các số đó và chạy tiếp");
            List<Point3d> k = Lay(o, "khung") == null ? new List<Point3d>() : DsP(g, Lay(o, "khung"), "khung"), goc = Lay(o, "goc") == null ? new List<Point3d>() : DsP(g, Lay(o, "goc"), "goc");
            if (k.Count % 2 != 0) throw new System.Exception("\"khung\" cần số điểm chẵn: mỗi hai góc một khung");
            YcSoDo y = new YcSoDo(); y.ZHien = Lay(o, "z_hien") == null ? double.NaN : TT_CaoOp(o, "z_hien"); y.ZNoc = Lay(o, "z_noc") == null ? double.NaN : TT_CaoOp(o, "z_noc");
            for (int i = 0; i < Math.Max(1, k.Count / 2); i++)
            {
                TangQuet t = new TangQuet(); t.Chi = i; t.CaoSan = TT_SoThu(Lay(o, "cao_san"), i, 0); t.CaoOng = TT_SoThu(Lay(o, "cao_ong"), i, y.ZHien);
                if (double.IsNaN(t.CaoOng)) throw new System.Exception("thiếu \"cao_ong\": cao tim ống so với sàn, mét");
                TT_KiemCao(t.CaoOng, "cao_ong", "cao tim ống so với sàn"); TT_KiemCao(t.CaoSan, "cao_san", "cao độ sàn tầng");
                if (k.Count > 0)
                {
                    Point3d a = k[2 * i], b = k[2 * i + 1]; t.Khung = new double[] { Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y) };
                    t.GocX = i < goc.Count ? goc[i].X : t.Khung[0]; t.GocY = i < goc.Count ? goc[i].Y : t.Khung[1];
                }
                y.Tang.Add(t);
            }
            y.Kieu = LayChu(o, "mai", ""); y.Buoc = LaySo(o, "buoc", MaiNha.BUOC);
            if (!(y.Buoc >= 0.5)) throw new System.Exception("\"buoc\" là chiều dài mỗi cấp, mét, từ 0,5");
            if (y.Kieu == "" && (Lay(o, "noc") != null || Lay(o, "z_noc") != null || Lay(o, "buoc") != null))
            {
                y.Kieu = Lay(o, "buoc") != null ? MaiNha.CAP : MaiNha.KEO;
                y.Bao.Add("Spec có noc, z_noc hoặc buoc mà thiếu mai: hiểu là \"" + y.Kieu + "\"" + (y.Kieu == MaiNha.CAP ? " (giật cấp)." : " (theo kèo)."));
            }
            if (y.Kieu == "" && Lay(o, "z_hien") != null && Lay(o, "cao_ong") != null) y.Bao.Add("Spec có z_hien mà thiếu mai: bỏ qua z_hien.");
            if (y.Kieu != "" && y.Kieu != TT_MAI_PHANG && y.Kieu != MaiNha.KEO && y.Kieu != MaiNha.CAP) throw new System.Exception("\"mai\" là \"" + TT_MAI_PHANG + "\", \"" + MaiNha.KEO + "\" (theo kèo) hoặc \"" + MaiNha.CAP + "\" (giật cấp)");
            List<Point3d> noc = Lay(o, "noc") == null ? new List<Point3d>() : DsP(g, Lay(o, "noc"), "noc"); if (noc.Count % 2 != 0) throw new System.Exception("\"noc\" cần số điểm chẵn: mỗi hai điểm một đường nóc");
            for (int i = 0; i < noc.Count; i += 2) y.Noc.Add(new Point3d[] { noc[i], noc[i + 1] });
            if (Lay(o, "nguon") != null) y.Nguon = DsP(g, Lay(o, "nguon"), "nguon");
            if (Lay(o, "tai") != null) y.Tai = DsP(g, new object[] { Lay(o, "tai") }, "tai")[0];
            Dictionary<string, object> ts = Lay(o, "tham_so") as Dictionary<string, object>; if (ts != null) y.ThamSo = new Dictionary<string, object>(ts);
            if (Lay(o, "nhom") != null) y.ThamSo["TL_NHOM"] = LayChu(o, "nhom", "");
            if (Lay(o, "so_tia") != null) y.ThamSo["TL_HONG_SO_TIA"] = Lay(o, "so_tia");
            // lỗi giữa chừng thì dấu vẫn phải khớp phiên: phiên còn của bản vẽ cũ thì giữ dấu cũ, đã sang bản vẽ này thì ghi dấu mới
            try { TT_QuetSdnl(g.Doc, y); } finally { if (!cung && TT_CungBanVe(g.Doc)) TT_TuSpec.Clear(); }
            Dictionary<string, object> ra;
            List<string> them = new List<string>(); y.SauTinh = delegate { CvTheoChuDao(g, them); };
            try { ra = TT_VeSdnl(g.Doc, y); if (ra.ContainsKey("canh_bao")) them.InsertRange(0, (string[])ra["canh_bao"]); if (them.Count > 0) ra["canh_bao"] = them.ToArray(); ra["op"] = "so_do_chua_chay"; }
            finally
            {
                foreach (string ma in y.ThamSo.Keys) { ThamSo t = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, ma); if (t != null) TT_TuSpec.Add(ma + "=" + t.GiaTri); }
                if (y.Nguon.Count > 0) TT_TuSpec.Add(PhienThuyLuc.DauNguon);
            }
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
