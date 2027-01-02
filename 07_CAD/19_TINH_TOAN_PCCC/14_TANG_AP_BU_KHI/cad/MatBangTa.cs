// Phép tính 14 tăng áp – bù khí — thao tác spec "tang_ap": quét cửa sổ, lấy hệ hút khói đã vẽ, tính, vẽ trục đứng, nhánh, miệng, van, lam bù khí, quạt lên từng mặt bằng. C# 5.
// Chọn chỗ ở ChoTa.cs (thuần). Hình của thao tác này mang dấu tamb = tên hệ, tai = chỗ (WCS, m); không mang dấu của hút khói nên hai thao tác không xoá nét của nhau.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.MoPhong;
using TKPCCC.TinhToan.TangAp;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_TA_ONG = "PCCC_TT_TAMB_ONG", TT_TA_MIENG = "PCCC_TT_TAMB_MIENG", TT_TA_VAN = "PCCC_TT_TAMB_VAN", TT_TA_NHAN = "PCCC_TT_TAMB_NHAN", TT_TA_AP = "PCCC_TT_TAMB_AP";
        const double TT_TA_DAY_LAM = 0.2; const int TT_TA_CAO_LAM = 1000, TT_TA_CAO_XA = 600; const double TT_TA_NGOAI = 6; // đề xuất: đáy lam cách sàn 0,2 m; lam cao tới 1.000 mm, van xả áp tới 600 mm; ngoài nhà phải trống 6 m
        static readonly Regex TT_TA_Q13 = new Regex(@"^([\d.]+) m³/h, [\d.]+ Pa$"); // dòng số của nhãn quạt hút khói (TrinhBayHk.VeTuyen)

        /// Một hệ hút khói đọc lại từ bản vẽ, WCS, mét.
        class TT_HutTa { public string Ten; public double Q = double.NaN; public Dictionary<string, List<double[]>> Vung = new Dictionary<string, List<double[]>>(); public List<double[]> Mieng = new List<double[]>(), Quat = new List<double[]>(); public bool OTuong; }

        /// Một mặt bằng đang vẽ.
        class TT_VeTa
        {
            public Database Db; public Transaction Tr; public TT_TangTa T; public NenKhoi Nk; public List<TT_VungHk> Ds; public List<Point2d[]> Can;
            public double Cao, M; public string He = ""; public double[] Neo;
            public List<KeyValuePair<string, double>> TrucX = new List<KeyValuePair<string, double>>(), TrucY = new List<KeyValuePair<string, double>>(); // tên trục, chỗ bóng trục
            public List<double[]> Hop = new List<double[]>(), Ban = new List<double[]>(), Chan = new List<double[]>(); // hộp kỹ thuật; hình đã vẽ; vật nhãn phải né {x0, y0, x1, y1, giá}
            public List<Action> Quat = new List<Action>(), Nhan = new List<Action>(); // quạt: sau khi có trục của mọi hệ; nhãn: sau khi vẽ hết hình
            public int Ve;
            public MatBangMp Mb { get { return T.Mb; } }
            public Point3d Ra(double[] p) { return new Point3d((p[0] + Mb.GocX) / M, (p[1] + Mb.GocY) / M, 0); }
            public string Cho(double[] p) { Point3d q = Ra(p); return ToaDoGon(new Point2d(q.X, q.Y)); }
            public bool Ham { get { return TangTa.ThuTu(TT_TaKhoaTang(T)[0]) < 0; } }
        }

        /// "cua_so" [x1,y1,x2,y2] quanh một hay nhiều mặt bằng; "dat" {mã ô TA_*: trị} áp cho mọi hệ có ô đó, chỉ trong lượt này; "truc" {tên hệ: "trục 4-D, lệch +1.250; -600" hoặc [x,y]} chốt tim trục đứng.
        static void OpTangAp(GoiSpec g, Dictionary<string, object> o)
        {
            IList c = DS(Lay(o, "cua_so"), "cua_so");
            if (c.Count < 4) throw new System.Exception("\"cua_so\" phải là [x1,y1,x2,y2]");
            double x1 = D(c[0]) + g.Gx, y1 = D(c[1]) + g.Gy, x2 = D(c[2]) + g.Gx, y2 = D(c[3]) + g.Gy;
            double[] h = { Math.Min(x1, x2), Math.Min(y1, y2), Math.Max(x1, x2), Math.Max(y1, y2) };
            Dictionary<string, string> dat = (Lay(o, "dat") as Dictionary<string, object> ?? new Dictionary<string, object>()).ToDictionary(p => p.Key, p => (Convert.ToString(p.Value, new CultureInfo("vi-VN")) ?? "").Trim());
            TT_TaSoatDat(dat);
            Dictionary<string, object> chot = Lay(o, "truc") as Dictionary<string, object> ?? new Dictionary<string, object>();
            foreach (KeyValuePair<string, object> p in chot.ToList()) { IList q = p.Value as IList; if (q != null && q.Count == 2) chot[p.Key] = new List<object> { D(q[0]) + g.Gx, D(q[1]) + g.Gy }; if (!(q != null && q.Count == 2 || p.Value is string && TT_TA_CHOT.IsMatch((string)p.Value))) throw new System.Exception("\"truc\" của \"" + p.Key + "\" phải là [x,y] hoặc chữ máy đã in, vd \"trục 4-D, lệch +1.250; -600\""); }
            if (!TT_TaCungBanVe(g.Doc) && PhienTangAp.CoSoGo())
                throw new System.Exception("trang Tăng áp đang giữ số người dùng gõ của bản vẽ khác (" + System.IO.Path.GetFileName(PhienTangAp.BanVe) + "), chạy ở đây là mất: làm tiếp trên bản vẽ kia, hoặc báo người dùng tự quét bằng PCCC_TT_TANGAP ở bản vẽ này");
            bool cung = TT_TaCungBanVe(g.Doc) && PhienTangAp.BanVe.Length > 0, daVe = false;
            if (!cung) { ttTaBam = new List<TT_BamTa>(); ttTaNho = new List<TT_NhoTa>(); }
            ttTaCung = cung;
            PhienTangAp.DsHe13 = TT_HkDsHe;
            List<string> luuY, ke; List<TT_TangTa> ds; List<HeTa> quet;
            double m0 = HeSoMet(g.Db); List<string> them = new List<string>(); List<TT_HutTa> hut = TT_TaDocHut(g.Db, h, m0);
            if (hut.Count > 0)                                          // vùng do hut_khoi nhận thiếu buồng thang, gộp khoang đệm: nhận bù ngay, khỏi phải gọi tang_ap trước hut_khoi
                foreach (TT_TangHk t in TT_HkTachTang(g.Db, h, m0))
                    if (TT_MpDocVung(g.Db, t.H).Count > 0) { int n0 = them.Count; TT_MpTheoMat(g.Db, t.H, m0, t.Ten == "" ? "" : t.Ten + ": ", them); if (them.Count > n0) daVe = true; }
            TT_TaQuet(g.Doc, h, ref daVe, out ds, out luuY, out ke, out quet); luuY.InsertRange(0, them);
            if (TT_HkCungBanVe(g.Doc)) TT_HkCat();                      // hệ đang mở ở phép tính 13, số vừa gõ: phải có trong danh sách để mở lại
            foreach (TT_HutTa x in hut) { HeTa bu = TT_TaBuCho(g.Doc, x, luuY); if (bu != null) quet.Add(bu); }
            if (quet.Count == 0) throw new System.Exception("cửa sổ không có hệ hút khói nào đã vẽ, không có buồng thang, giếng thang máy, khoang đệm nào phải tăng áp: " + string.Join(" ", ke.Concat(luuY)));
            foreach (string ten in chot.Keys) if (!quet.Exists(x => x.Ten().Equals(ten, StringComparison.CurrentCultureIgnoreCase))) throw new System.Exception("\"truc\": không có hệ \"" + ten + "\", các hệ trong cửa sổ: " + string.Join("; ", quet.Select(x => x.Ten())));
            PhienTangAp.DatQuet(g.Doc.Name, quet);
            ttTaCua = h; PhienTangAp.ThuMucKq = TT_ThuMucKetQua(g.Db); PhienTangAp.DauBanVe = Guid.NewGuid().ToString("N"); g.Doc.UserData[TT_DAU_TA] = PhienTangAp.DauBanVe;

            List<Action> tra = new List<Action>(); List<object> dsHe = new List<object>(), dsDo = new List<object>(); int ve = 0, xoa = 0;
            try
            {
                string s;
                foreach (ThamSo t in PhienTangAp.He.SelectMany(x => x.Ts))
                    if (dat.TryGetValue(t.Ma, out s) && s != "") { ThamSo t0 = t; string gt = t.GiaTri; NguonSo ng = t.Nguon; tra.Add(delegate { t0.GiaTri = gt; t0.Nguon = ng; }); TT_HkDatO(t, s, NguonSo.Nhap); }
                KqPhienTa kq = PhienTangAp.Tinh();
                using (Transaction tr = g.Db.TransactionManager.StartTransaction())
                {
                    TT_TaLop(g.Db, tr);
                    List<ObjectId> cu = new List<ObjectId>();
                    foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(g.Db), OpenMode.ForRead))
                    {
                        Dictionary<string, string> xd = TT_DocXData((Entity)tr.GetObject(id, OpenMode.ForRead)); string[] q = TT_HkXd(xd, "tai").Split(';'); double x, y;
                        if (xd.ContainsKey("tamb") && q.Length == 2 && double.TryParse(q[0], NumberStyles.Float, CultureInfo.InvariantCulture, out x) && double.TryParse(q[1], NumberStyles.Float, CultureInfo.InvariantCulture, out y)
                            && TT_HkTrong(h, new Point2d(x / ds[0].Mb.M, y / ds[0].Mb.M))) cu.Add(id);
                    }
                    xoa = cu.Count; TT_XoaMoKhoa(tr, cu);
                    List<TT_VeTa> mb = new List<TT_VeTa>();
                    Func<TT_TangTa, TT_VeTa> lay = t => { TT_VeTa v = mb.Find(x => x.T == t); if (v == null) mb.Add(v = TT_TaNen(g.Db, tr, t)); return v; };
                    foreach (KqTa k in kq.He.OrderBy(x => x.He.Loai == LoaiHe.KhoangDem ? 0 : x.He.Loai == LoaiHe.BuKhi ? 2 : 1))  // khoang đệm chật nhất: chọn chỗ trước
                    {
                        Dictionary<string, object> r = new Dictionary<string, object>(); r["ten"] = k.Ten(); r["loai"] = k.He.Loai.ToString();
                        HeTa he = k.He; TT_HutTa x = hut.Find(y => he.Khoa == PhienTangAp.KHOA_BU + y.Ten);
                        if (he.Loai == LoaiHe.BuKhi && x == null) continue; // hệ bù thêm tay, hệ hút ở mặt bằng khác
                        if (k.Loi.Count > 0) { luuY.Add(k.Ten() + ": chưa tính được nên không vẽ. " + string.Join(" ", k.Loi)); dsHe.Add(r); r["chua_ve"] = k.Loi; continue; }
                        object ch = chot.Where(p => p.Key.Equals(k.Ten(), StringComparison.CurrentCultureIgnoreCase)).Select(p => p.Value).FirstOrDefault();
                        int[] co = { k.RongMieng, k.CaoMieng, k.RongNhanh, k.CaoNhanh };
                        try { if (x != null) TT_TaVeBu(k, x, ds, lay, r, luuY, dsDo, ch); else TT_TaVeAp(k, ds, lay, r, luuY, dsDo, hut, ch); } finally { TT_TaCo(k, co); }
                        dsHe.Add(r);
                    }
                    foreach (TT_VeTa v in mb) { foreach (Action a in v.Quat) a(); foreach (Action a in v.Nhan) a(); ve += v.Ve; }
                    tr.Commit();
                }
            }
            finally { foreach (Action a in tra) a(); }
            g.Ve += ve; g.Xoa += xoa;
            PhienTangAp.LuuY.AddRange(ke); PhienTangAp.LuuY.AddRange(luuY);
            foreach (string s in luuY) g.Doc.Editor.WriteMessage("\n[TKPCCC] " + (s.Length > 1500 ? s.Substring(0, 1500) : s));
            Dictionary<string, object> kqOp = new Dictionary<string, object>();
            kqOp["op"] = "tang_ap"; kqOp["he"] = dsHe; kqOp["do"] = dsDo; kqOp["nhan"] = ke; kqOp["luu_y"] = luuY.Distinct().ToList(); kqOp["ve"] = ve; kqOp["xoa"] = xoa;
            g.KqDoc.Add(kqOp);
        }

        static void TT_TaSoatDat(Dictionary<string, string> dat)
        {
            List<ThamSo> o = new LoaiHe[] { LoaiHe.BuongThang, LoaiHe.GiengThang, LoaiHe.KhoangDem, LoaiHe.BuKhi }.SelectMany(l => ThamSoTa.Tao(l, "x")).ToList();
            foreach (KeyValuePair<string, string> p in dat)
            {
                ThamSo t = Hk.Tim(o, p.Key);
                if (t == null || t.ChiDoc || t.Ma == "TA_TEN") throw new System.Exception("không có ô \"" + p.Key + "\" để gõ đè");
                if (p.Value == "") continue;
                if (!TT_HkDatO(t, p.Value, NguonSo.Nhap)) throw new System.Exception(p.Key + " không có mục \"" + p.Value + "\", chọn một trong: " + string.Join("; ", t.LuaChon));
                if (t.NgoaiMien().Length > 0) throw new System.Exception(p.Key + ": " + t.NgoaiMien());
            }
        }

        static void TT_TaLop(Database db, Transaction tr)
        {
            TT_DamBaoLayerSoDo(db, tr, TT_TA_ONG, 5, LineWeight.LineWeight035, "Continuous"); TT_DamBaoLayerSoDo(db, tr, TT_TA_MIENG, 5, LineWeight.LineWeight035, "Continuous");
            TT_DamBaoLayerSoDo(db, tr, TT_TA_VAN, 1, LineWeight.LineWeight035, "Continuous"); TT_DamBaoLayerSoDo(db, tr, TT_TA_NHAN, 7, LineWeight.ByLineWeightDefault, "Continuous");
            TT_DamBaoLayerSoDo(db, tr, TT_TA_AP, 4, LineWeight.ByLineWeightDefault, "Continuous");
        }

        // ---------- hệ hút khói trên bản vẽ ----------

        static List<TT_HutTa> TT_TaDocHut(Database db, double[] h, double m)
        {
            Dictionary<string, TT_HutTa> ds = new Dictionary<string, TT_HutTa>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead); Dictionary<string, string> xd = TT_DocXData(e);
                    string ten = TT_HkXd(xd, "hkten") + TT_HkXd(xd, "hkphu"); TT_HutTa x; double q; Polyline pl = e as Polyline; DBText t = e as DBText; BlockReference br = e as BlockReference;
                    if (ten == "" || ten == TT_HK_MIEN || ten == TT_HK_TONG) continue;
                    if (!ds.TryGetValue(ten, out x)) ds[ten] = x = new TT_HutTa { Ten = ten };
                    Match k = t == null ? Match.Empty : TT_TA_Q13.Match(t.TextString);
                    if (k.Success && double.TryParse(k.Groups[1].Value.Replace(".", ""), NumberStyles.Integer, CultureInfo.InvariantCulture, out q)) x.Q = q;
                    string vung = TT_HkXd(xd, "vung");
                    if (pl != null && vung != "" && pl.Closed && pl.NumberOfVertices > 2)
                    {
                        List<double[]> d = DinhPl(pl).ConvertAll(p => new double[] { p.X * m, p.Y * m }), co;
                        if (!x.Vung.TryGetValue(vung, out co) || Math.Abs(PhongMp.DienTich(d)) > Math.Abs(PhongMp.DienTich(co))) x.Vung[vung] = d; // lỗ của vùng mang cùng dấu, nhỏ hơn
                    }
                    if (TT_HkXd(xd, "hk") != "mieng" && TT_HkXd(xd, "hk") != "quat") continue;
                    double[] tam = TT_HkTamKhoi(tr, e, xd, m);
                    if (tam == null) continue;
                    if (TT_HkXd(xd, "hk") == "mieng") x.Mieng.Add(tam);
                    else { x.Quat.Add(tam); x.OTuong = br != null && TT_HkThamSo(br, "Kieu", "", p => Convert.ToString(p.Value)) == "Quat"; }
                }
                tr.Commit();
            }
            return ds.Values.Where(x => x.Vung.Count > 0 && x.Vung.Values.Any(d => TT_HkTrong(h, new Point2d(d.Average(p => p[0]) / m, d.Average(p => p[1]) / m)))).OrderBy(x => x.Ten, StringComparer.Ordinal).ToList();
        }

        /// Hệ bù khí của một hệ hút khói. Phiên của phép tính 13 còn hệ đó thì lấy số ở phiên; không thì đọc lưu lượng ở nhãn quạt.
        static HeTa TT_TaBuCho(Document doc, TT_HutTa x, List<string> luuY)
        {
            HeTa bu = PhienTangAp.TaoHe(LoaiHe.BuKhi, "Bù khí " + x.Ten, PhienTangAp.KHOA_BU + x.Ten); string ly = "phiên này chưa tính";
            if (TT_HkCungBanVe(doc) && TT_HkDsHe().Contains(x.Ten))
            {
                Action tra = PhienHutKhoi.Chup();
                try { ly = PhienHutKhoi.MoHe(x.Ten) ? PhienTangAp.LayTuHutKhoi(bu) : "không mở lại được"; } finally { tra(); }
                if (ly == "") return bu;
            }
            if (double.IsNaN(x.Q)) { luuY.Add("Hệ hút khói " + x.Ten + ": không đọc được lưu lượng ở nhãn quạt nên chưa có bù khí (" + ly + "). Chạy lại hut_khoi rồi tang_ap."); return null; }
            PhienTangAp.Dat(bu, "TA_LH", SoVn.VietGon(x.Q, 0), NguonSo.BanVe);
            luuY.Add(bu.Ten() + ": lưu lượng khói " + SoVn.Viet(x.Q, 0) + " m³/h đọc ở nhãn quạt, nhiệt độ khói để " + Hk.Chu(bu.Ts, "TA_TK") + " °C vì " + ly + ". Chạy hut_khoi và tang_ap trong cùng một gói thì máy lấy đúng số của phép tính 13.");
            return bu;
        }

        // ---------- nền của một mặt bằng ----------

        static TT_VeTa TT_TaNen(Database db, Transaction tr, TT_TangTa t)
        {
            MatBangMp mb = t.Mb; double m = mb.M;
            TT_VeTa v = new TT_VeTa { Db = db, Tr = tr, T = t, M = m, Cao = TT_HkCaoChu(), Nk = DungNenKhoi(db, tr, false, mb.H) };
            Func<double, double, double, double, double[]> cb = (x0, y0, x1, y1) => new double[] { x0 * m - mb.GocX, y0 * m - mb.GocY, x1 * m - mb.GocX, y1 * m - mb.GocY };
            v.Ds = mb.Phong.ConvertAll(p => TT_HkVungMoi(p.Bien.ConvertAll(q => new Point2d((q[0] + mb.GocX) / m, (q[1] + mb.GocY) / m)), m));
            v.Can = v.Nk.Khoi.SelectMany(k => k.Vong).Concat(v.Nk.Cau).Concat(v.Ds.Select(d => d.D)).SelectMany(d => d.Select((p, i) => new Point2d[] { p, d[(i + 1) % d.Count] })).Concat(v.Nk.DsCua).ToList(); // như TT_HkVungTang
            v.Hop = v.Nk.Khoi.Where(k => k.Nguon == "hop" && Math.Min(k.X1 - k.X0, k.Y1 - k.Y0) * m >= TT_HK_HOP_MIN).Select(k => cb(k.X0, k.Y0, k.X1, k.Y1)).ToList();
            v.Ban.AddRange(v.Nk.Khoi.Where(k => k.Nguon != "hop" && Math.Min(k.X1 - k.X0, k.Y1 - k.Y0) * m > 0.15 && Math.Max(k.X1 - k.X0, k.Y1 - k.Y0) * m < 1.5).Select(k => cb(k.X0, k.Y0, k.X1, k.Y1))); // cột: không xuyên trục, không khoét van
            v.Hop.AddRange(mb.Phong.Where(p => TT_TaLaHop(p)).Select(p => TimChoTa.Hop(p.Bien)));
            foreach (KhoiRan k in v.Nk.Khoi.Where(k => Math.Min(k.X1 - k.X0, k.Y1 - k.Y0) * m < 0.6)) v.Chan.Add(cb(k.X0, k.Y0, k.X1, k.Y1).Concat(new double[] { 3 }).ToArray());
            foreach (KeyValuePair<Point2d, string> c in v.Nk.Chu) { double w = HinhPhang.RongChu(c.Value, v.Cao) / 2, x = c.Key.X * m - mb.GocX, y = c.Key.Y * m - mb.GocY; v.Chan.Add(new double[] { x - w, y - v.Cao, x + w, y + v.Cao, 6 }); }
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead); Extents3d x; Dictionary<string, string> xd = TT_DocXData(e);
                bool hk = xd.ContainsKey("hk") || xd.ContainsKey("hkphu"); BlockReference br = e as BlockReference; DBText chu = e as DBText;
                if (!(chu != null || e is MText || hk && (e is Polyline || br != null)) || xd.ContainsKey("vung")) continue;
                try { x = e.GeometricExtents; } catch (System.Exception) { continue; }
                if (!TT_HkTrong(mb.H, new Point2d(x.MinPoint.X, x.MinPoint.Y))) continue;
                double[] b = cb(x.MinPoint.X, x.MinPoint.Y, x.MaxPoint.X, x.MaxPoint.Y);
                if (hk && chu == null && Math.Min(b[2] - b[0], b[3] - b[1]) > 4) continue; // khung bao của cả nhánh ống, khoang khói: không phải một hình
                v.Chan.Add(b.Concat(new double[] { hk && chu == null ? 3 : 10 }).ToArray());
                if (hk && br != null) v.Ban.Add(b);
            }
            List<Extents3d> kt = new List<Extents3d>(), dac = new List<Extents3d>(); List<KeyValuePair<string, Point3d>> bong = new List<KeyValuePair<string, Point3d>>(); TT_TaKichThuoc((BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead), tr, Matrix3d.Identity, 0, kt, bong, dac);
            TT_TaLuoi(v, bong);
            foreach (Extents3d k in kt) if (TT_HkTrong(mb.H, new Point2d(k.MinPoint.X, k.MinPoint.Y))) v.Chan.Add(cb(k.MinPoint.X, k.MinPoint.Y, k.MaxPoint.X, k.MaxPoint.Y).Concat(new double[] { 5 }).ToArray());
            foreach (Extents3d k in dac) { double a = (k.MaxPoint.X - k.MinPoint.X) * m, c = (k.MaxPoint.Y - k.MinPoint.Y) * m; if (Math.Min(a, c) > 0.15 && Math.Max(a, c) < 1.5 && TT_HkTrong(mb.H, new Point2d(k.MinPoint.X, k.MinPoint.Y))) v.Ban.Add(cb(k.MinPoint.X, k.MinPoint.Y, k.MaxPoint.X, k.MaxPoint.Y)); } // cột tô đặc mà bộ nhận tường bỏ sót
            return v;
        }
        static bool TT_TaLaHop(PhongMp p) { return p.LyDoBo.Contains("hộp") || p.Ten != "" && TT_HK_TRUC.IsMatch(ChuVn.BoDau(p.Ten).ToUpperInvariant()); }

        /// Giá đặt trục trong phòng bên i; âm = cấm: buồng thang, giếng thang, khoang đệm (trừ trục của buồng thang, giếng thang kề nó). Thứ tự: hộp kỹ thuật, khoang đệm của chính hệ (TimChoTa), phòng phụ hoặc hành lang, phòng chính, ngoài nhà.
        static double TT_TaBen(TT_TangTa t, int i, bool dem)
        {
            TT_PhTa p = t.Ph[i];
            if (TT_TaLaHop(p.P)) return 0.5;
            if (p.Loai == LoaiHe.KhoangDem && dem) return 4;
            if (p.Loai != null || p.To || p.Bac >= TT_TA_BAC) return -1;
            return p.P.HanhLang || TT_TA_PHU.IsMatch(ChuVn.BoDau(p.P.Ten).ToUpperInvariant()) ? 4 : p.P.LyDoBo != "" ? 6 : 8;
        }
        const double TT_TA_GIA_NGOAI = 13;
        static void TT_TaCo(KqTa k, int[] co) { k.RongMieng = co[0]; k.CaoMieng = co[1]; k.RongNhanh = co[2]; k.CaoNhanh = co[3]; }
        /// Chọn chỗ và ghi cỡ miệng, nhánh đã co vào k. chot: trục đã chốt, null = tự chọn.
        static ChoTa TT_TaChon(TT_VeTa v, KqTa k, List<double[]> bien, bool van, double[] chot, Predicate<KheTa> ngoai, Func<KheTa, double> them, int trong, IEnumerable<TT_TangTa> tren)
        {
            int[] co; TT_TangTa t = v.T; bool dem = k.He.Loai == LoaiHe.BuongThang || k.He.Loai == LoaiHe.GiengThang;
            List<double[]> ban = new List<double[]>(v.Ban);             // trục đi lên: né cả ô cửa, cánh mở của các tầng trên
            foreach (TT_TangTa x in tren) foreach (CuaMp z in x.Mb.Cua.Where(z => z.Loai != LoaiVach.Kinh)) { double a = Math.Abs(z.Ux) * z.Rong / 2 + Math.Abs(z.Uy) * Math.Max(0.9, z.Rong), b = Math.Abs(z.Uy) * z.Rong / 2 + Math.Abs(z.Ux) * Math.Max(0.9, z.Rong), cx = z.X + x.Dx - t.Dx, cy = z.Y + x.Dy - t.Dy; ban.Add(new double[] { cx - a, cy - b, cx + a, cy + b }); }
            ChoTa c = TimChoTa.CoMieng(k.RongMieng, k.CaoMieng, k.RongNhanh, k.CaoNhanh, (m, n) => TimChoTa.Truc(t.Mb, bien, m, k.Rong / 1000.0, k.Cao / 1000.0, n, van, v.Hop, chot, ngoai, i => TT_TaBen(t, i, dem), TT_TA_GIA_NGOAI, ban, them, trong, i => t.Ph[i].P.HanhLang || t.Ph[i].Loai != null), out co);
            if (c != null) TT_TaCo(k, co);
            return c;
        }
        /// Bốn góc trục đã chốt ở một tầng, {tim, phương, hai cạnh}.
        static List<double[]> TT_TaGoc(double[] c, KqTa k)
        {
            double a = (c[4] > 0 ? c[4] : k.Rong / 1000.0) / 2, d = (c[4] > 0 ? c[5] : k.Cao / 1000.0) / 2; Func<int, int, double[]> g = (p, q) => new double[] { c[0] + c[2] * a * p - c[3] * d * q, c[1] + c[3] * a * p + c[2] * d * q };
            return new List<double[]> { g(-1, -1), g(1, -1), g(1, 1), g(-1, 1) };
        }

        /// Chỗ này của ranh buồng có giáp ngoài nhà không (TT_HkRanhNgoai của phép tính 13).
        static Predicate<KheTa> TT_TaNgoai(TT_VeTa v, List<double[]> bien)
        {
            List<double[]> tuong; MatBangMp mb = v.Mb; double m = v.M;
            List<Point2d> d = bien.ConvertAll(p => new Point2d((p[0] + mb.GocX) / m, (p[1] + mb.GocY) / m));
            List<Point2d[]> khuc = TT_HkRanhNgoai(v.Nk, v.Can, v.Ds, d, m, out tuong).ConvertAll(c => new Point2d[] { new Point2d(c[3], c[4]), new Point2d(c[5], c[6]) });
            List<Point2d[]> vat = v.Can.ToList();                       // sau tường còn tường, bậc thang là buồng chưa có vùng, không phải ngoài nhà
            return s =>
            {
                double[] a = s.Ra(s.Day + 0.05, 0), b = s.Ra(s.Day + TT_TA_NGOAI, 0); Point2d p = new Point2d((a[0] + mb.GocX) / m, (a[1] + mb.GocY) / m), q = new Point2d((b[0] + mb.GocX) / m, (b[1] + mb.GocY) / m);
                Point2d[] tia = { p, q };
                return !v.Nk.Bac.Exists(k => CachDoan(tia, k[0] + (k[1] - k[0]) * 0.5) * m < 1.5) && khuc.Exists(k => CachDoan(k, new Point2d((s.X + mb.GocX) / m, (s.Y + mb.GocY) / m)) * m < 0.05) && !vat.Exists(k => TT_TaCatNhau(p, q, k[0], k[1]));
            };
        }

        static bool TT_TaCatNhau(Point2d a, Point2d b, Point2d c, Point2d d)
        {
            Func<Point2d, Point2d, Point2d, double> w = (p, q, r) => (q.X - p.X) * (r.Y - p.Y) - (q.Y - p.Y) * (r.X - p.X);
            return w(a, b, c) * w(a, b, d) < 0 && w(c, d, a) * w(c, d, b) < 0;
        }

        /// Kích thước (nhãn phải né), mảng tô đặc và chữ của bóng trục, kể cả trong block kiến trúc.
        static void TT_TaKichThuoc(BlockTableRecord b, Transaction tr, Matrix3d tf, int sau, List<Extents3d> ra, List<KeyValuePair<string, Point3d>> bong, List<Extents3d> dac)
        {
            foreach (ObjectId id in b)
            {
                Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead); BlockReference br = e as BlockReference; DBText t = e as DBText; MText mt = e as MText;
                if (br != null && sau < 3 && !br.BlockTableRecord.IsNull) TT_TaKichThuoc((BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead), tr, tf * br.BlockTransform, sau + 1, ra, bong, dac);
                if (br != null) foreach (ObjectId ia in br.AttributeCollection) TT_TaBong(tr.GetObject(ia, OpenMode.ForRead) as DBText, tf, bong);
                if (t != null && !(t is AttributeDefinition)) TT_TaBong(t, tf, bong);
                if (mt != null && TT_TA_BONG.IsMatch(mt.Text.Trim())) bong.Add(new KeyValuePair<string, Point3d>(mt.Text.Trim(), mt.Location.TransformBy(tf)));
                if (!(e is Dimension || e is Solid || e is Hatch && ((Hatch)e).PatternName == "SOLID")) continue;
                try { Extents3d x = e.GeometricExtents; x.TransformBy(tf); (e is Dimension ? ra : dac).Add(x); } catch (System.Exception) { }
            }
        }
        static readonly Regex TT_TA_BONG = new Regex(@"^(\d{1,2}|[A-Z])'{0,2}$"), TT_TA_CHOT = new Regex(@"^\s*(?:trục\s+)?([0-9A-Z']+)\s*-\s*([0-9A-Z']+)\D*?([+-]?[\d.]+)\s*;\s*([+-]?[\d.]+)\s*$", RegexOptions.IgnoreCase);
        static void TT_TaBong(DBText t, Matrix3d tf, List<KeyValuePair<string, Point3d>> bong)
        {
            if (t == null || !TT_TA_BONG.IsMatch(t.TextString.Trim())) return;
            try { Extents3d x = t.GeometricExtents; bong.Add(new KeyValuePair<string, Point3d>(t.TextString.Trim(), (x.MinPoint + (x.MaxPoint - x.MinPoint) * 0.5).TransformBy(tf))); } catch (System.Exception) { }
        }

        /// Lưới trục của mặt bằng: bóng trục số, trục chữ xếp thẳng hàng từ ba cái. Hàng ngang cho X, hàng dọc cho Y; trục nghiêng thì lấy chỗ bóng trục.
        static void TT_TaLuoi(TT_VeTa v, List<KeyValuePair<string, Point3d>> bong)
        {
            List<KeyValuePair<string, double[]>> ds = bong.Where(c => TT_HkTrong(v.Mb.H, new Point2d(c.Value.X, c.Value.Y))).Select(c => new KeyValuePair<string, double[]>(c.Key, new double[] { c.Value.X * v.M - v.Mb.GocX, c.Value.Y * v.M - v.Mb.GocY })).ToList();
            foreach (bool so in new bool[] { true, false })
            {
                List<KeyValuePair<string, double[]>> l = ds.FindAll(c => char.IsDigit(c.Key[0]) == so);
                Func<int, int> hang = u => l.Select(a => l.Where(c => Math.Abs(c.Value[u] - a.Value[u]) < 0.15).Select(c => c.Key).Distinct().Count()).DefaultIfEmpty(0).Max();
                int ngang = hang(1), doc = hang(0), k = ngang >= doc ? 1 : 0; // k: toạ độ chung của cả hàng bóng
                if (Math.Max(ngang, doc) < 3) continue;
                double[] goc = l.OrderByDescending(a => l.Where(c => Math.Abs(c.Value[k] - a.Value[k]) < 0.15).Select(c => c.Key).Distinct().Count()).ThenBy(a => a.Value[k]).First().Value;
                foreach (var t in l.Where(c => Math.Abs(c.Value[k] - goc[k]) < 0.15).GroupBy(c => c.Key)) (k == 1 ? v.TrucX : v.TrucY).Add(new KeyValuePair<string, double>(t.Key, t.First().Value[1 - k]));
            }
        }
        /// Chỗ của tim trục đứng theo lưới trục gần nhất, mm; "" khi bản vẽ không có bóng trục.
        static string TT_TaViTri(TT_VeTa v, double[] p)
        {
            if (v.TrucX.Count == 0 || v.TrucY.Count == 0) return "";
            KeyValuePair<string, double> x = v.TrucX.OrderBy(t => Math.Abs(t.Value - p[0])).First(), y = v.TrucY.OrderBy(t => Math.Abs(t.Value - p[1])).First(); Func<double, string> mm = d => (d < 0 ? "-" : "+") + SoVn.Viet(Math.Abs(d) * 1000, 0);
            return "trục " + x.Key + "-" + y.Key + ", lệch " + mm(p[0] - x.Value) + "; " + mm(p[1] - y.Value);
        }
        /// Ô "truc" của spec ra tim trục ở mặt bằng này; null = mặt bằng không có lưới trục đó, toạ độ ở mặt bằng khác.
        static double[] TT_TaChot(TT_VeTa v, object chot)
        {
            IList q = chot as IList;
            if (q != null) { double x = D(q[0]), y = D(q[1]); return TT_HkTrong(v.Mb.H, new Point2d(x, y)) ? new double[] { x * v.M - v.Mb.GocX, y * v.M - v.Mb.GocY } : null; }
            Match k = TT_TA_CHOT.Match((string)chot); Func<int, double> so = i => double.Parse(k.Groups[i].Value.Replace(".", ""), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture) / 1000;
            List<KeyValuePair<string, double>> a = v.TrucX.FindAll(t => t.Key.Equals(k.Groups[1].Value, StringComparison.OrdinalIgnoreCase)), b = v.TrucY.FindAll(t => t.Key.Equals(k.Groups[2].Value, StringComparison.OrdinalIgnoreCase));
            return a.Count == 0 || b.Count == 0 ? null : new double[] { a[0].Value + so(3), b[0].Value + so(4) };
        }

        /// Tên tờ viết font cũ (VNI, TCVN3) hoặc nằm dưới cửa sổ tới 15 m: chữ cao nhất đọc ra được tầng. "" = không thấy.
        static string TT_TaTimTen(Database db, MatBangMp mb)
        {
            string kq = ""; double cao = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    DBObject e = tr.GetObject(id, OpenMode.ForRead); DBText t = e as DBText; MText mt = e as MText; BlockReference br = e as BlockReference;
                    List<KeyValuePair<string, KeyValuePair<Point3d, double>>> chu = new List<KeyValuePair<string, KeyValuePair<Point3d, double>>>();
                    Action<string, Point3d, double> them = (s, p, c) => chu.Add(new KeyValuePair<string, KeyValuePair<Point3d, double>>(s, new KeyValuePair<Point3d, double>(p, c)));
                    if (t != null) them(t.TextString, t.Position, t.Height);
                    if (mt != null) them(mt.Text, mt.Location, mt.TextHeight);
                    if (br != null) foreach (ObjectId ia in br.AttributeCollection) { DBText a = tr.GetObject(ia, OpenMode.ForRead) as DBText; if (a != null) them(a.TextString, a.Position, a.Height); }
                    foreach (var c in chu)
                    {
                        if (c.Value.Value <= cao || !TT_HkTrong(new double[] { mb.H[0], mb.H[1] - 15 / mb.M, mb.H[2], mb.H[3] }, new Point2d(c.Value.Key.X, c.Value.Key.Y))) continue;
                        foreach (string s in new string[] { c.Key, TT_MpGiai(c.Key), ChuVn.VeUnicode(c.Key, ".VnTime"), ChuVn.VeUnicode(c.Key, "VNI-Times") })
                        {
                            bool sot; string g = Regex.Replace(s, @"\s+", " ").Trim();
                            if (!Regex.IsMatch(ChuVn.BoDau(g).ToUpperInvariant(), @"\bMAT BANG\b.*\b(TANG|HAM|MAI|LAU|TRET)\b|^(TANG|HAM|MAI|LAU|TRET)\b") || TangTa.TrongTen(g, out sot) == "") continue;
                            kq = g; cao = c.Value.Value; break;
                        }
                    }
                }
                tr.Commit();
            }
            return kq;
        }

        // ---------- hình ----------

        static void TT_TaThem(TT_VeTa v, Entity e, string lop) { TT_HkThem(v.Db, v.Tr, e, lop, TT_TaDau(v)); v.Ve++; }
        static Dictionary<string, string> TT_TaDau(TT_VeTa v)
        {
            Dictionary<string, string> d = new Dictionary<string, string>();
            d["tamb"] = v.He; d["tai"] = SoVn.Inv(v.Neo[0] + v.Mb.GocX, 3) + ";" + SoVn.Inv(v.Neo[1] + v.Mb.GocY, 3);
            return d;
        }
        static void TT_TaNet(TT_VeTa v, string lop, bool kin, IEnumerable<double[]> p) { TT_TaThem(v, TaoPline(p.Select(q => v.Ra(q)).ToList(), kin, v.Db.LayerZero), lop); }
        static void TT_TaKhoi(TT_VeTa v, KhoiHk k, string lop, IEnumerable<double[]> thay)
        {
            if (TT_HkChen(v.Db, v.Tr, k, v.Ra(new double[] { k.X, k.Y }), lop, TT_TaDau(v)) != null) v.Ve++; else TT_TaNet(v, lop, true, thay);
        }
        static void TT_TaGiu(TT_VeTa v, params double[][] p) { double[] b = TimChoTa.Hop(p.ToList()); v.Ban.Add(b); v.Chan.Add(b.Concat(new double[] { 8 }).ToArray()); }

        /// Mũi tên gió gãy chữ Z trên trục dọc s, từ doc a tới doc b (b là đầu nhọn).
        static void TT_TaMuiTen(TT_VeTa v, KheTa s, double a, double b, double ngang, string lop)
        {
            double d = b - a, f = Math.Sign(d) * 0.06; double[][] q = { s.Ra(a, ngang), s.Ra(a + 0.35 * d, ngang), s.Ra(a + 0.35 * d + f, ngang + 0.09), s.Ra(a + 0.35 * d + 2 * f, ngang - 0.09), s.Ra(a + 0.35 * d + 3 * f, ngang), s.Ra(b - 2.5 * f, ngang), s.Ra(b, ngang) };
            Polyline pl = TaoPline(q.Select(p => v.Ra(p)).ToList(), false, v.Db.LayerZero);
            pl.SetStartWidthAt(5, 0.1 / v.M); pl.SetEndWidthAt(5, 0);
            TT_TaThem(v, pl, lop);
        }

        /// Khối chữ quanh hình; dan: luôn có nét dẫn tới hình và gạch chân; khung: kẻ ô từng dòng.
        static void TT_TaNhan(TT_VeTa v, double[] hinh, List<string> dong, bool dan, bool khung)
        {
            string he = v.He; double[] neo = v.Neo;
            v.Nhan.Add(delegate
            {
                v.He = he; v.Neo = neo;
                double cao = v.Cao, hang = 1.6 * cao, w = dong.Max(s => HinhPhang.RongChu(s, cao)) + (khung ? cao : 0), ch = dong.Count * hang;
                double[] p = TimChoTa.Nhan(hinh, w, ch, cao, false, v.Chan); double y1 = p[1] + ch / 2, y0 = p[1] - ch / 2;
                for (int i = 0; i < dong.Count; i++) TT_TaChu(v, p[0], y1 - (i + 0.5) * hang, dong[i], TT_TA_NHAN);
                v.Chan.Add(new double[] { p[0] - w / 2 - cao / 2, y0 - cao / 2, p[0] + w / 2 + cao / 2, y1 + cao / 2, 60 });
                if (khung) for (int i = 0; i < dong.Count; i++) TT_TaNet(v, TT_TA_NHAN, true, new double[][] { new double[] { p[0] - w / 2, y1 - i * hang }, new double[] { p[0] + w / 2, y1 - i * hang }, new double[] { p[0] + w / 2, y1 - (i + 1) * hang }, new double[] { p[0] - w / 2, y1 - (i + 1) * hang } });
                if (!dan && TimChoTa.De(hinh, new double[] { p[0] - w / 2, y0, p[0] + w / 2, y1 }, 3 * cao)) return; // nhãn nằm xa hình thì phải có nét dẫn
                double cx = (hinh[0] + hinh[2]) / 2, cy = (hinh[1] + hinh[3]) / 2, gan = p[0] + p[2] * w / 2, xa = p[0] - p[2] * w / 2;
                TT_TaNet(v, TT_TA_NHAN, false, new double[][] { new double[] { cx, cy }, new double[] { gan, y0 }, new double[] { xa, y0 } });
            });
        }
        static void TT_TaChu(TT_VeTa v, double x, double y, string s, string lop)
        {
            Point3d p = v.Ra(new double[] { x, y });
            TT_TaThem(v, TT_Chu(p.X, p.Y, s, v.Cao / v.M, 0, lop, DamBaoKieuChu(v.Db, v.Tr), TextHorizontalMode.TextCenter, TextVerticalMode.TextVerticalMid), lop);
        }

        /// Trục đứng, nhánh, MFD, miệng cấp gắn tường và nhãn. nhanh = false: chỉ trục (tầng giếng thang đi qua).
        static void TT_TaVeTruc(TT_VeTa v, KqTa k, ChoTa c, bool van, string ei, int soMieng)
        {
            KheTa s = c.Khe; double huong = Math.Atan2(-s.Ny, -s.Nx), rn = k.RongNhanh / 1000.0; double[] t = c.Tam();
            string coN = Hk.VietCo(k.RongNhanh, k.CaoNhanh);
            KhoiHk o = new KhoiHk { VaiTro = "HK_QUAT", X = t[0], Y = t[1], Goc = huong }; o.So["Rong"] = c.A * 1000; o.So["Cao"] = c.B * 1000; o.Chon["Kieu"] = "Truc dung";
            TT_TaKhoi(v, o, TT_TA_VAN, c.Goc()); TT_TaGiu(v, c.Goc().ToArray());
            double[] d0 = s.Ra(c.Xa, 0);
            KhoiHk n = new KhoiHk { VaiTro = "HK_ONG", X = d0[0], Y = d0[1], Goc = huong }; n.So["Rong"] = k.RongNhanh; n.So["Dai"] = c.Xa * 1000;
            double[][] vien = { s.Ra(0, -rn / 2), s.Ra(0, rn / 2), s.Ra(c.Xa, rn / 2), s.Ra(c.Xa, -rn / 2) };
            TT_TaKhoi(v, n, TT_TA_ONG, vien); TT_TaGiu(v, vien);
            string mfd = "NHÁNH " + coN + " " + ei;
            if (van)
            {
                double[] x = s.Ra(c.Xa - s.Day >= 0.3 ? c.Xa - 0.15 : Math.Min(s.Day / 2, c.Xa / 2), 0);
                KhoiHk vk = new KhoiHk { VaiTro = "HK_VAN", X = x[0], Y = x[1], Goc = huong > Math.PI / 2 + 1e-9 ? huong - Math.PI : huong <= -Math.PI / 2 + 1e-9 ? huong + Math.PI : huong };
                vk.So["Rong"] = k.RongNhanh; vk.Chon["Loai"] = "MFD";
                TT_TaKhoi(v, vk, TT_TA_VAN, vien);
                mfd = "MFD " + coN + " EI" + SoVn.VietGon(HangSo.So(PhienTangAp.DU_LIEU, k.He.Loai == LoaiHe.KhoangDem ? TinhTa.Kieu(k).EiVan : "ei_van_khac"), 0);
            }
            double rm = k.RongMieng / 1000.0; double[][] mg = { s.Ra(0, -rm / 2), s.Ra(0, rm / 2), s.Ra(-0.1, rm / 2), s.Ra(-0.1, -rm / 2) };
            TT_TaNet(v, TT_TA_MIENG, true, mg); TT_TaNet(v, TT_TA_MIENG, false, new double[][] { s.Ra(-0.05, -rm / 2), s.Ra(-0.05, rm / 2) });
            foreach (int p in new int[] { -1, 1 }) TT_TaMuiTen(v, s, -0.15, -0.7, p * rm / 4, TT_TA_MIENG);
            double[][] ca = { mg[0], mg[1], s.Ra(-0.7, rm / 2), s.Ra(-0.7, -rm / 2) }; TT_TaGiu(v, ca);
            TT_TaNhanTruc(v, k, c.Goc(), ei, mfd, (soMieng > 1 ? soMieng + " x " : "") + "SAG " + Hk.VietCo(k.RongMieng, k.CaoMieng) + " + OBD", SoVn.Viet(k.QMieng, 0) + " m³/h");
        }
        static void TT_TaNhanTruc(TT_VeTa v, KqTa k, List<double[]> goc, string ei, params string[] them)
        {
            List<string> d = new List<string> { (k.He.Loai == LoaiHe.BuKhi ? "TRỤC BÙ KHÍ " : "TRỤC TĂNG ÁP ") + Hk.VietCo(k.Rong, k.Cao) + " " + ei, k.Ten().ToUpper(new CultureInfo("vi-VN")) };
            d.AddRange(them);
            TT_TaNhan(v, TimChoTa.Hop(goc), d, true, false);
        }

        /// Câu nói trục ở đâu, chắc hay chỉ đề xuất.
        static string TT_TaCauTruc(TT_VeTa v, ChoTa c, KqTa k)
        {
            string o = k.Ten() + ", " + TangTa.Goi(v.T.Ten) + ": trục đứng " + Hk.VietCo(k.Rong, k.Cao) + " ở " + v.Cho(c.Tam()), luoi = TT_TaViTri(v, c.Tam()); if (luoi != "") o += " (" + luoi + ")";
            const string DX = ": ĐỀ XUẤT, bản vẽ không có hộp kỹ thuật lọt trục ở gần; phải thống nhất với kiến trúc, kết cấu.";
            if (c.Kieu == "chot" && !TT_TaTrongBao(v, c.Tam()[0], c.Tam()[1])) return o + ", đúng chỗ đã chốt: TRỤC NGOÀI TƯỜNG BAO, KIỂM RANH ĐẤT.";
            if (c.Kieu == "ngoai") return o + ": TRỤC NGOÀI TƯỜNG BAO, KIỂM RANH ĐẤT. Trong nhà không còn chỗ nào lọt trục mà giữ được lối đi 1,2 m" + (v.Ham ? "; tầng hầm phải có giếng hở hoặc hộp đi lên" : "") + ".";
            return c.Kieu == "chot" ? o + ", đúng chỗ đã chốt." : c.Kieu == "hop" ? o + ", trong hộp không tên máy coi là hộp kỹ thuật: soát với bản kiến trúc." : o + (c.Kieu == "trong" ? ", ở góc trong buồng, lối đi giữa các cửa còn từ " + SoVn.VietGon(TimChoTa.LOI_DI, 1) + " m" : ", trong " + (v.Mb.Phong[c.Ben].Ten == "" ? "phòng không tên" : v.Mb.Phong[c.Ben].Ten)) + DX;
        }

        // ---------- bù khí ----------

        static void TT_TaVeBu(KqTa k, TT_HutTa hut, List<TT_TangTa> ds, Func<TT_TangTa, TT_VeTa> lay, Dictionary<string, object> r, List<string> luuY, List<object> dsDo, object chot)
        {
            double xa5 = HangSo.So(PhienTangAp.DU_LIEU, "cach_xa"), cao15 = HangSo.So(PhienTangAp.DU_LIEU, "cach_dung"); bool epQuat = Hk.Tim(k.He.Ts, "TA_BUKIEU").Nguon == NguonSo.Nhap && Hk.Chon(k.He.Ts, "TA_BUKIEU") == 0;
            List<object> hinh = new List<object>(); r["q"] = Math.Round(k.La); r["hinh"] = hinh;
            Func<List<double[]>, int> dem = d => hut.Mieng.Count(p => PhongMp.TrongDaGiac(d, p[0], p[1]));
            int tong = hut.Vung.Values.Sum(dem);
            foreach (KeyValuePair<string, List<double[]>> vg in hut.Vung)
            {
                double f = hut.Vung.Count == 1 ? 1 : tong > 0 ? (double)dem(vg.Value) / tong : 1.0 / hut.Vung.Count, q = k.La * f; // shortcut: chia theo số miệng; hệ chỉ bật vùng cháy thì mỗi vùng cần đủ Q của nó
                if (q <= 0) continue;
                if (hut.Vung.Count > 1) luuY.Add(k.Ten() + ", " + vg.Key + ": lượng bù chia cho các vùng theo số miệng hút. Hệ chỉ bật vùng cháy thì mỗi vùng phải đủ lượng của riêng nó.");
                Point2d w = new Point2d(vg.Value[0][0], vg.Value[0][1]);
                TT_TangTa t = ds.Find(x => TT_HkTrong(x.Mb.H, new Point2d(w.X / x.Mb.M, w.Y / x.Mb.M)));
                if (t == null) { luuY.Add(k.Ten() + ", " + vg.Key + ": mặt bằng của vùng này không đọc được, chưa vẽ bù khí."); continue; }
                TT_VeTa v = lay(t); Converter<double[], double[]> cb = p => new double[] { p[0] - t.Mb.GocX, p[1] - t.Mb.GocY };
                List<double[]> bien = vg.Value.ConvertAll(cb), mieng = hut.Mieng.ConvertAll(cb), cuaXa = hut.OTuong ? hut.Quat.ConvertAll(cb) : new List<double[]>();
                v.He = k.Ten(); v.Neo = bien[0];
                Predicate<KheTa> ngoai = TT_TaNgoai(v, bien); List<KheTa> lam = null; int rong = 0, cao = 0, n = 0;
                bool khongTen = t.Mb.Ten == "" && t.Mb.Chu == "", epLam = Hk.Tim(k.He.Ts, "TA_BUKIEU").Nguon == NguonSo.Nhap && !epQuat; // chưa biết tầng hầm hay nổi: không khoét tường
                if (!epQuat && !v.Ham && (!khongTen || epLam))                                  // tường hầm giáp đất: không đặt lam
                    for (n = 1; n <= 4 && lam == null; n++) { CotApHk.ChonCo(q / n, HangSo.So(PhienTangAp.DU_LIEU, "v_bu"), TT_TA_CAO_LAM, 0, 0, out rong, out cao); lam = TimChoTa.Lam(t.Mb, bien, rong / 1000.0, n, ngoai, mieng, cuaXa, xa5, v.Ban); }
                Dictionary<string, object> kq = new Dictionary<string, object>(); kq["vung"] = vg.Key; hinh.Add(kq);
                double tren;
                if (lam != null)
                {
                    tren = TT_TA_DAY_LAM + cao / 1000.0; kq["lam"] = lam.Count + " x " + Hk.VietCo(rong, cao); kq["tai"] = lam.ConvertAll(s => v.Cho(new double[] { s.X, s.Y }));
                    foreach (KheTa s in lam)
                    {
                        double b = rong / 2000.0; double[][] kh = { s.Ra(0, -b), s.Ra(0, b), s.Ra(s.Day, b), s.Ra(s.Day, -b) };
                        TT_TaNet(v, TT_TA_MIENG, true, kh);
                        for (double y = -b; y < b - 0.03; y += 0.1) TT_TaNet(v, TT_TA_MIENG, false, new double[][] { s.Ra(0, y), s.Ra(s.Day, Math.Min(b, y + 0.07)) });
                        for (int i = 0; i < (rong >= 800 ? 2 : 1); i++) TT_TaMuiTen(v, s, s.Day + 0.75, s.Day + 0.05, rong >= 800 ? (2 * i - 1) * b / 2 : 0, TT_TA_MIENG);
                        double[][] ca = { kh[0], kh[1], s.Ra(s.Day + 0.75, b), s.Ra(s.Day + 0.75, -b) }; TT_TaGiu(v, ca);
                        TT_TaNhan(v, TimChoTa.Hop(ca.ToList()), new List<string> { "LAM BÙ KHÍ " + Hk.VietCo(rong, cao), SoVn.Viet(q / lam.Count, 0) + " m³/h" }, true, false);
                        TT_TaGhiDo(dsDo, k, "lam bù khí cách miệng hút khói gần nhất (mặt bằng)", TimChoTa.Gan(s, mieng), double.NaN, v.Cho(new double[] { s.X, s.Y }), "");
                        if (cuaXa.Count > 0) TT_TaGhiDo(dsDo, k, "cửa lấy gió cách cửa xả khói", TimChoTa.Gan(s, cuaXa), xa5, v.Cho(new double[] { s.X, s.Y }), "D.9 d, D.13 c");
                    }
                    luuY.Add(k.Ten() + ", " + vg.Key + ": " + lam.Count + " lam " + Hk.VietCo(rong, cao) + " là cỡ THÔNG THOÁNG (Q / " + HangSo.So(PhienTangAp.DU_LIEU, "v_bu") + " m/s, D.13 f, D.14.5 a); lam có nan chắn thì cộng thêm theo catalogue. Mép dưới cách sàn " + SoVn.VietGon(TT_TA_DAY_LAM, 2) + " m là đề xuất.");
                    if (Hk.Tim(k.He.Ts, "TA_BUKIEU").Nguon != NguonSo.Nhap && hut.Vung.Count == 1) { PhienTangAp.Dat(k.He, "TA_BUKIEU", ThamSoTa.BU[1], NguonSo.BanVe); PhienTangAp.Dat(k.He, "TA_ALO", SoVn.VietGon(lam.Count * rong * cao * 1e-6, 3), NguonSo.BanVe); }
                }
                else
                {
                    // Vùng chia theo phần thì miệng, nhánh theo phần; trục vẫn cả hệ
                    KqTa kv = k; double a = k.Rong / 1000.0, b = k.Cao / 1000.0;
                    if (f < 1) { kv = new KqTa { He = k.He, Rong = k.Rong, Cao = k.Cao, QMieng = k.QMieng * f }; CotApHk.ChonCo(k.QQuat * f, Hk.So(k.He.Ts, "TA_VO"), (int)Hk.So(k.He.Ts, "TA_CAONH"), 0, 0, out kv.RongNhanh, out kv.CaoNhanh); CotApHk.ChonCo(kv.QMieng, Hk.So(k.He.Ts, "TA_VM"), 1000, 0, 0, out kv.RongMieng, out kv.CaoMieng); }
                    List<double[]> tranh = mieng; double[] cho = chot == null ? null : TT_TaChot(v, chot); int trong = mieng.Count == 0 ? -1 : t.Mb.PhongTai(mieng[0][0], mieng[0][1]);
                    if (trong >= 0 && t.Ph[trong].Loai != null) trong = -1;
                    if (chot != null && cho == null) luuY.Add(k.Ten() + ": mặt bằng này không có lưới trục hay toạ độ ghi ở \"truc\", máy tự chọn chỗ.");
                    ChoTa c = TT_TaChon(v, kv, bien, true, cho == null ? null : new double[] { cho[0], cho[1], 1, 0, 0, 0 }, ngoai, s => TimChoTa.Gan(s, tranh) < TimChoTa.XA_HUT ? double.NaN : 0.2 * (20 - Math.Min(20, TimChoTa.Gan(s, tranh))), trong, new TT_TangTa[0]);
                    string vi = epQuat ? "người dùng chọn quạt bù" : khongTen ? "chưa biết tầng hầm hay tầng nổi" : v.Ham ? "tầng hầm, tường ngoài giáp đất" : "không có mảng tường ngoài đặc nào đủ rộng cho lam mà cách cửa xả khói " + xa5 + " m, cách miệng hút " + TimChoTa.XA_HUT + " m";
                    if (c == null) { kq["chua_ve"] = vi; luuY.Add(k.Ten() + ", " + vg.Key + ": " + vi + ", cũng không có chỗ cho trục bù khí cách miệng hút từ " + TimChoTa.XA_HUT + " m, " + Hk.VietCo(k.Rong, k.Cao) + " sát vùng (quanh " + v.Cho(new double[] { bien.Average(p => p[0]), bien.Average(p => p[1]) }) + "): CHƯA VẼ. Cần " + SoVn.Viet(q, 0) + " m³/h, miệng " + Hk.VietCo(kv.RongMieng, kv.CaoMieng) + "; kỹ sư chọn hộp kỹ thuật, hoặc bù qua cửa, ram dốc (D.14.5)."); continue; }
                    TT_TaVeTruc(v, kv, c, true, TT_TaEi(k, v, c, vg.Key), k.MiengTang);
                    tren = TT_TA_DAY_LAM + kv.CaoMieng / 1000.0; kq["truc"] = Hk.VietCo(k.Rong, k.Cao); kq["mieng"] = Hk.VietCo(kv.RongMieng, kv.CaoMieng); kq["tai"] = v.Cho(c.Tam()); kq["truc_tai"] = TT_TaViTri(v, c.Tam()); kq["kieu"] = c.Kieu;
                    luuY.Add(k.Ten() + ", " + vg.Key + ": bù bằng quạt vì " + vi + "."); luuY.Add(TT_TaCauTruc(v, c, k));
                    TT_TaGhiDo(dsDo, k, "miệng bù cách miệng hút khói gần nhất (mặt bằng)", TimChoTa.Gan(c.Khe, mieng), double.NaN, v.Cho(new double[] { c.Khe.X, c.Khe.Y }), "");
                }
                double yHut = Hk.So(k.He.Ts, "TA_YHUT"); string tai = v.Cho(bien[0]);
                if (!double.IsNaN(yHut)) TT_TaGhiDo(dsDo, k, "miệng hút cao hơn miệng bù, " + vg.Key, yHut - tren, cao15, tai, "D.13 f");
                else luuY.Add(k.Ten() + ", " + vg.Key + ": mặt bằng không có cao độ miệng hút. Mép trên lam, miệng bù cao " + SoVn.VietGon(tren, 2) + " m nên mép dưới miệng hút phải từ " + SoVn.VietGon(tren + cao15, 2) + " m trở lên (D.13 f); biết cao độ thì gõ ô TA_YHUT, máy so.");
            }
        }
        static void TT_TaGhiDo(List<object> ds, KqTa k, string viec, double x, double can, string tai, string dieu)
        {
            Dictionary<string, object> d = new Dictionary<string, object>();
            d["he"] = k.Ten(); d["viec"] = viec; d["do"] = Math.Round(x, 2); d["tai"] = tai;
            if (!double.IsNaN(can)) { d["can"] = can; d["dat"] = x >= can - 0.005; d["dieu"] = dieu; }
            ds.Add(d);
        }

        /// Cấp chịu lửa ghi ở trục, nhánh: trong khoang cháy phục vụ (D.13 b); gara kín 60.
        static string TT_TaEi(KqTa k, TT_VeTa v, ChoTa c, string vung)
        {
            if (k.He.Loai == LoaiHe.BuKhi && PhanLoaiHk.Nhom(vung) == NhomHk.Gara) return "EI" + SoVn.VietGon(HangSo.So(PhienTangAp.DU_LIEU, "ei_ong_n"), 0);
            return TinhTa.EiOng(k).Replace(" ", "");
        }

        // ---------- tăng áp ----------

        static void TT_TaVeAp(KqTa k, List<TT_TangTa> ds, Func<TT_TangTa, TT_VeTa> lay, Dictionary<string, object> r, List<string> luuY, List<object> dsDo, List<TT_HutTa> hut, object chot)
        {
            r["q"] = k.QQuat; r["h"] = k.HChon; r["truc"] = Hk.VietCo(k.Rong, k.Cao); r["mieng"] = Hk.VietCo(k.RongMieng, k.CaoMieng); List<object> hinh = new List<object>(); r["hinh"] = hinh;
            string ma = k.He.Khoa; double[] truc = null; int[] co0 = { k.RongMieng, k.CaoMieng, k.RongNhanh, k.CaoNhanh }; // truc: {tim, phương, hai cạnh} ở toạ độ chung của mọi tầng
            if (chot != null)
            {
                foreach (TT_TangTa t in ds) { double[] p = truc == null ? TT_TaChot(lay(t), chot) : null; if (p != null) truc = new double[] { p[0] + t.Dx, p[1] + t.Dy, 1, 0, 0, 0 }; }
                if (truc == null) luuY.Add(k.Ten() + ": không mặt bằng nào có lưới trục hay toạ độ ghi ở \"truc\", máy tự chọn chỗ.");
            }
            double soTang = Math.Max(k.Tang.Count, double.IsNaN(Hk.So(k.He.Ts, "TA_TANG")) ? 0 : Hk.So(k.He.Ts, "TA_TANG"));
            bool dem = k.He.Loai == LoaiHe.KhoangDem, van = dem && soTang > 1;
            if (dem && !van) luuY.Add(k.Ten() + ": máy chỉ thấy MỘT khoang đệm nên không vẽ MFD (D.13 e). Hệ còn phục vụ tầng khác thì quét cả các tầng đó, hoặc đặt TA_TANG.");
            if (!dem && ds.Count == 1 && ds[0].Mb.SoTang == 1 && soTang <= 1) luuY.Add(k.Ten() + ": cửa sổ chỉ có một tầng, lưu lượng " + SoVn.Viet(k.QQuat, 0) + " m³/h là của MỘT tầng. Quét cả các tầng buồng này đi qua thì mới đủ.");
            foreach (TT_TangTa t in ds)
                foreach (TT_PhTa p in t.Ph.Where(x => x.Loai == k.He.Loai && ttTaNho.Exists(n => n.Cha == "" && n.Khoa == ma && Math.Abs(n.X - x.X - t.Mb.GocX) + Math.Abs(n.Y - x.Y - t.Mb.GocY) < 0.01)))
                {
                    TT_VeTa v = lay(t); List<double[]> bien = p.P.Bien; v.He = k.Ten(); v.Neo = new double[] { p.X, p.Y };
                    Dictionary<string, object> kq = new Dictionary<string, object>(); kq["tang"] = t.Ten; kq["buong"] = v.Cho(v.Neo); hinh.Add(kq);
                    Predicate<KheTa> ngoai = TT_TaNgoai(v, bien);
                    if (dem && !p.Pa)                                   // D.11; buồng đã có chữ này thì thôi
                    {
                        string he = v.He; double[] neo = v.Neo, hb = { p.X - p.W / 2, p.Y - p.H / 2, p.X + p.W / 2, p.Y + p.H / 2 }; string ap = HangSo.So(PhienTangAp.DU_LIEU, "dp_min") + "Pa~" + HangSo.So(PhienTangAp.DU_LIEU, "dp_max") + "Pa";
                        v.Nhan.Insert(0, delegate { v.He = he; v.Neo = neo; double w = HinhPhang.RongChu(ap, v.Cao); double[] q = TimChoTa.Nhan(hb, w, 1.4 * v.Cao, v.Cao, true, v.Chan); TT_TaChu(v, q[0], q[1], ap, TT_TA_AP); v.Chan.Add(new double[] { q[0] - w / 2, q[1] - v.Cao, q[0] + w / 2, q[1] + v.Cao, 10 }); });
                    }
                    if (TT_TaKhoaTang(t).Intersect(k.TangMieng).Any())
                    {
                        double[] co = truc == null ? null : new double[] { truc[0] - t.Dx, truc[1] - t.Dy, truc[2], truc[3], truc[4], truc[5] }; TT_TaCo(k, co0);
                        ChoTa c = TT_TaChon(v, k, bien, van, co, ngoai, s => 0, dem ? p.I : -1, ds.Skip(ds.IndexOf(t) + 1));
                        if (c == null)
                        {
                            kq["chua_ve"] = co == null ? "không có chỗ đặt trục" : "trục đã chốt không tới được buồng";
                            luuY.Add(k.Ten() + ", " + TangTa.Goi(t.Ten) + ", buồng ở " + v.Cho(v.Neo) + ": " + (co == null ? "không có hộp kỹ thuật, góc buồng, phòng bên, tường ngoài nào lọt trục " + Hk.VietCo(k.Rong, k.Cao) + " và miệng (đã thử hẹp tới 300, cao tới " + TimChoTa.CAO_MIENG + " mm) mà còn lối đi " + SoVn.VietGon(TimChoTa.LOI_DI, 1) + " m: CHƯA VẼ trục, miệng. Kiến trúc chừa hộp, hoặc gõ TA_CO, TA_MIENG nhỏ hơn."
                                : "trục đã chốt (ở tầng dưới, hoặc ô truc) không nối thẳng vào được tường buồng này: CHƯA VẼ nhánh, miệng."));
                            if (co != null) { List<double[]> g4 = TT_TaGoc(co, k); TT_TaNet(v, TT_TA_VAN, true, g4); TT_TaGiu(v, g4.ToArray()); TT_TaNhanTruc(v, k, g4, TT_TaEi(k, v, c, "")); }
                        }
                        else
                        {
                            TT_TaVeTruc(v, k, c, van, TT_TaEi(k, v, c, ""), k.MiengTang); kq["tai"] = v.Cho(c.Tam()); kq["truc_tai"] = TT_TaViTri(v, c.Tam()); kq["kieu"] = c.Kieu; kq["mieng"] = Hk.VietCo(k.RongMieng, k.CaoMieng);
                            if (truc == null || truc[4] == 0) { double[] x = c.Tam(); truc = new double[] { x[0] + t.Dx, x[1] + t.Dy, -c.Khe.Ny, c.Khe.Nx, c.A, c.B }; luuY.Add(TT_TaCauTruc(v, c, k)); }
                            if (k.MiengTang > 1) luuY.Add(k.Ten() + ": mỗi tầng " + k.MiengTang + " miệng, máy chỉ vẽ một, nhãn ghi số lượng.");
                            if (dem) TT_TaVeXa(k, v, p, bien, ngoai, c, kq, luuY);
                        }
                    }
                }
            // Tầng đặt quạt: mái (hoặc tầng thấp nhất khi ô Vị trí quạt chọn dưới cùng), có trong cửa sổ thì vẽ
            if (truc == null) return;
            bool duoi = Hk.Chon(k.He.Ts, "TA_QUAT") == 1;
            TT_TangTa tq = duoi ? ds[0] : ds.LastOrDefault(t => TangTa.ThuTu(TT_TaKhoaTang(t)[0]) >= 997);
            if (tq == null) { r["quat"] = "tầng đặt quạt không có trong cửa sổ"; return; }
            // Hình trục ở tầng quạt vẽ ngay, quạt để sau: quạt hệ này không được đè trục hệ kia
            TT_VeTa vq = lay(tq); TT_TaCo(k, co0); List<double[]> g4q = TT_TaGoc(new double[] { truc[0] - tq.Dx, truc[1] - tq.Dy, truc[2], truc[3], truc[4], truc[5] }, k); double[] b = TimChoTa.Hop(g4q);
            vq.He = k.Ten(); vq.Neo = new double[] { (b[0] + b[2]) / 2, (b[1] + b[3]) / 2 };
            if (!vq.Ban.Exists(x => TimChoTa.De(x, b, -0.05))) { TT_TaNet(vq, TT_TA_VAN, true, g4q); TT_TaNet(vq, TT_TA_VAN, false, new double[][] { g4q[0], g4q[2] }); TT_TaGiu(vq, g4q.ToArray()); TT_TaNhanTruc(vq, k, g4q, TT_TaEi(k, vq, null, "")); }
            vq.Quat.Add(delegate { TT_TaVeQuat(k, vq, b, hut, ds, r, luuY, dsDo); });
        }

        /// Van xả áp trên vách khoang đệm.
        static void TT_TaVeXa(KqTa k, TT_VeTa v, TT_PhTa p, List<double[]> bien, Predicate<KheTa> ngoai, ChoTa c, Dictionary<string, object> kq, List<string> luuY)
        {
            List<string> khoa = TT_TaKhoaTang(v.T); double a = k.Dem.Where(d => d.Khoa == "" || khoa.Contains(d.Khoa)).Select(d => d.AVan).DefaultIfEmpty(0).Max(), chon = Hk.So(k.He.Ts, "TA_AVAN");
            if (a <= 0) return;
            if (!double.IsNaN(chon)) a = Math.Max(a, chon);
            int rong, cao, phong; CotApHk.ChonCo(3600 * a, 1, TT_TA_CAO_XA, 0, 0, out rong, out cao);
            KheTa s = TimChoTa.XaAp(v.Mb, bien, rong / 1000.0, ngoai, i => TT_TaBen(v.T, i, false), v.Ban, new double[] { c.Khe.X, c.Khe.Y }, out phong);
            if (s == null) { luuY.Add(k.Ten() + ", " + TangTa.Goi(v.T.Ten) + ", buồng ở " + v.Cho(v.Neo) + ": cần van xả áp thoáng " + SoVn.VietGon(a, 3) + " m² (" + Hk.VietCo(rong, cao) + ") mà vách đệm không có mảng tường đặc nào đủ rộng, không vướng miệng cấp: CHƯA VẼ."); return; }
            double b = rong / 2000.0; double[][] kh = { s.Ra(0, -b), s.Ra(0, b), s.Ra(s.Day, b), s.Ra(s.Day, -b) };
            TT_TaNet(v, TT_TA_VAN, true, kh);
            for (double y = -b + 0.05; y < b - 0.05; y += 0.1) TT_TaNet(v, TT_TA_VAN, false, new double[][] { s.Ra(s.Day * 0.2, y), s.Ra(s.Day * 0.8, Math.Min(b, y + 0.07)) });
            TT_TaMuiTen(v, s, -0.1, s.Day + 0.55, 0, TT_TA_VAN);
            double[][] ca = { s.Ra(-0.1, -b), s.Ra(-0.1, b), s.Ra(s.Day + 0.55, b), s.Ra(s.Day + 0.55, -b) }; TT_TaGiu(v, ca);
            TT_TaNhan(v, TimChoTa.Hop(ca.ToList()), new List<string> { "VAN XẢ ÁP " + Hk.VietCo(rong, cao) }, true, false); kq["xa_ap"] = Hk.VietCo(rong, cao);
            if (phong >= 0) luuY.Add(k.Ten() + ", " + TangTa.Goi(v.T.Ten) + ": van xả áp ở " + v.Cho(new double[] { s.X, s.Y }) + " xả vào " + (v.Mb.Phong[phong].Ten == "" ? "phòng bên" : v.Mb.Phong[phong].Ten) + " vì vách đệm không giáp ngoài nhà: soát vách ngăn cháy chỗ đó, có lối xả ra ngoài trời thì dời.");
        }

        /// Bốn phía đều gặp tường, lan can: nằm trong đường bao mái. shortcut: mái hình chữ U thì sân giữa hai cánh cũng tính là trong.
        static bool TT_TaTrongBao(TT_VeTa v, double x, double y)
        {
            Point2d p = new Point2d((x + v.Mb.GocX) / v.M, (y + v.Mb.GocY) / v.M); double xa = 200 / v.M;
            foreach (Vector2d h in new Vector2d[] { new Vector2d(xa, 1e-3 * xa), new Vector2d(-xa, 1e-3 * xa), new Vector2d(1e-3 * xa, xa), new Vector2d(1e-3 * xa, -xa) }) if (!v.Can.Exists(k => TT_TaCatNhau(p, p + h, k[0], k[1]))) return false;
            return true;
        }

        /// Quạt nằm ngang cạnh trục ở tầng đặt quạt, đầu lấy gió có louver. Hình quạt: PhuKienHk.Dung của phép tính 13.
        static void TT_TaVeQuat(KqTa k, TT_VeTa v, double[] b, List<TT_HutTa> hut, List<TT_TangTa> ds, Dictionary<string, object> r, List<string> luuY, List<object> dsDo)
        {
            TT_TangTa t = v.T; double cx = (b[0] + b[2]) / 2, cy = (b[1] + b[3]) / 2, xa5 = HangSo.So(PhienTangAp.DU_LIEU, "cach_xa");
            v.He = k.Ten(); v.Neo = new double[] { cx, cy };
            List<double[]> cuaXa = new List<double[]>();                // miệng xả ở tầng này; trục hút khói đi thẳng lên mái thì cửa xả ở ngay trên trục
            foreach (TT_HutTa x in hut)
                foreach (double[] p in x.Quat)
                {
                    TT_TangTa s = ds.Find(y => TT_HkTrong(y.Mb.H, new Point2d(p[0] / v.M, p[1] / v.M)));
                    if (s != null && (s == t || !x.OTuong)) cuaXa.Add(new double[] { p[0] - s.Mb.GocX + s.Dx - t.Dx, p[1] - s.Mb.GocY + s.Dy - t.Dy });
                }
            double rg = Math.Max(k.Rong, k.Cao) / 2000.0, tot = -1, dk = 2 * Math.Sqrt(k.Rong * k.Cao / Math.PI) / 1000, can = 1.6 + Math.Min(1, dk) + 2 * Math.Max(0.3, 1.5 * Math.Abs(k.Rong / 1000.0 - dk)); double[] h = null; int dau = 0;
            for (int i = 0; i < 4; i++)
            {
                double ux = i == 0 ? 1 : i == 1 ? -1 : 0, uy = i == 2 ? 1 : i == 3 ? -1 : 0, mep = i < 2 ? (b[2] - b[0]) / 2 : (b[3] - b[1]) / 2, thoang = 0; bool vuong = false;
                for (double d = mep + 0.15; d < mep + 15 && !vuong; d += 0.1)
                {
                    foreach (double ng in new double[] { -rg, 0, rg }) { double x = cx + ux * d - uy * ng, y = cy + uy * d + ux * ng; if (!TT_TaTrongBao(v, x, y) || v.Mb.Vach.TrongTuong(x, y, LoaiVach.TatCa) || v.Ban.Exists(z => x > z[0] && x < z[2] && y > z[1] && y < z[3]) || v.Mb.PhongTai(x, y) >= 0 && v.T.Ph[v.Mb.PhongTai(x, y)].Loai != null || !TT_HkTrong(t.Mb.H, new Point2d((x + t.Mb.GocX) / v.M, (y + t.Mb.GocY) / v.M))) vuong = true; }
                    if (!vuong) thoang = d;
                }
                if (thoang < mep + can + 1.25) continue;                // cả cửa lấy gió, mũi tên gió vào
                double dai = mep + can + 0.3; double[] q = { cx + ux * dai, cy + uy * dai }; double g = Math.Min(50, cuaXa.Select(p => Math.Sqrt((p[0] - q[0]) * (p[0] - q[0]) + (p[1] - q[1]) * (p[1] - q[1]))).DefaultIfEmpty(50).Min()) + 0.01 * thoang;
                if (g > tot) { tot = g; h = q; dau = i; }
            }
            if (h == null) { r["quat"] = "chưa vẽ"; luuY.Add(k.Ten() + ": quanh trục ở " + v.Cho(v.Neo) + ", " + TangTa.Goi(t.Ten) + " không có chỗ trên sân mái, trong đường bao, dài " + SoVn.VietGon(can + 1.25, 1) + " m cho quạt " + SoVn.Viet(k.QQuat, 0) + " m³/h: CHƯA VẼ quạt."); return; }
            TuyenHk ty = new TuyenHk(); double hg = dau < 2 ? (b[2] - b[0]) / 2 : (b[3] - b[1]) / 2, l0 = Math.Sqrt((h[0] - cx) * (h[0] - cx) + (h[1] - cy) * (h[1] - cy)), e0 = hg / l0;
            ty.Nut.Add(new NutHk { X = h[0], Y = h[1], Rong = k.Rong, Cao = k.Cao }); ty.Nut.Add(new NutHk { X = cx + (h[0] - cx) * e0, Y = cy + (h[1] - cy) * e0, Cha = 0, Rong = k.Rong, Cao = k.Cao, Q = k.QQuat });
            List<ThamSo> ts = ThamSoHk.TaoMacDinh(); TT_HkDatO(Hk.Tim(ts, "HK_NVAN"), "0", NguonSo.Nhap); List<string> y0 = new List<string>(); double[] khung = null;
            foreach (KhoiHk x in PhuKienHk.Dung(ty, ts, null, y0, 0, true))
            {
                foreach (List<double[]> n in x.Net)
                {
                    TT_TaNet(v, x.Lop == Hk.LOP_NHAN ? TT_TA_NHAN : TT_TA_MIENG, false, n);
                    if (x.Lop == Hk.LOP_NHAN) khung = TimChoTa.Hop(n);
                }
                if (x.VaiTro != "" && x.VaiTro != "HK_QUAT") TT_TaKhoi(v, x, TT_TA_ONG, new double[][] { new double[] { x.X, x.Y }, new double[] { x.X + 0.1, x.Y } });
            }
            double cs = (h[0] - cx) / l0, sn = (h[1] - cy) / l0; KheTa gio = new KheTa { X = h[0], Y = h[1], Nx = cs, Ny = sn };
            foreach (int p in new int[] { -1, 1 }) TT_TaMuiTen(v, gio, 0.95, 0.2, p * k.Rong / 4000.0, TT_TA_MIENG);
            khung = khung ?? TimChoTa.Hop(new List<double[]> { h, new double[] { cx, cy } }); TT_TaGiu(v, new double[] { khung[0], khung[1] }, new double[] { khung[2], khung[3] }, gio.Ra(0.95, rg), gio.Ra(0.95, -rg));
            TT_TaNhan(v, khung, new List<string> { "QUẠT TĂNG ÁP", k.Ten().ToUpper(new CultureInfo("vi-VN")), SoVn.Viet(k.QQuat, 0) + " m³/h", SoVn.Viet(k.HChon, 0) + " Pa" }, true, true);
            double[] lg = { h[0] - 0.05, h[1] - 0.05, h[0] + 0.05, h[1] + 0.05 }; TT_TaNhan(v, lg, new List<string> { "LẤY GIÓ: LOUVER + LƯỚI CÔN TRÙNG" }, true, false);
            r["quat"] = TangTa.Goi(t.Ten); r["quat_tai"] = v.Cho(h);
            if (cuaXa.Count > 0)
            {
                double x = TimChoTa.Gan(gio, cuaXa); TT_TaGhiDo(dsDo, k, "cửa lấy gió cách cửa xả khói", x, xa5, v.Cho(h), "D.9 d, D.13 c");
                if (x < xa5) luuY.Add(k.Ten() + ": cửa lấy gió ở " + v.Cho(h) + " chỉ cách cửa xả khói " + SoVn.Viet(x, 2) + " m, D.13 c đòi " + xa5 + " m: dời cửa xả khói hoặc kéo ống lấy gió ra xa.");
            }
            else luuY.Add(k.Ten() + ": " + TangTa.Goi(t.Ten) + " chưa vẽ cửa xả khói nên chưa đo được khoảng " + xa5 + " m tới cửa lấy gió ở " + v.Cho(h) + " (D.13 c).");
        }
    }
}
