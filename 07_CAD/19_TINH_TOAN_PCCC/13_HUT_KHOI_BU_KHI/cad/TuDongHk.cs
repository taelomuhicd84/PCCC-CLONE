// Lệnh hút khói tự động từ vùng: PCCC_TT_HK_TUDONG (hai điểm cửa sổ ⇒ nhận vùng, chọn vùng phải hút, tách hệ, đặt quạt, đi ống, tính, vẽ, ghi file), PCCC_TT_HK_THAYBLOCK. C# 5.
// Nút trên trang, lệnh gõ tay, thao tác spec "hut_khoi" đều gọi TT_HkTuDong. Luật chọn vùng ở PhanLoaiHk.cs, tách hệ ở TachHeHk.cs, chỗ đặt quạt ở ChonQuatHk.cs, block ở BlockHk.cs.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;
using Gdi = System.Drawing;

namespace TKPCCC
{
    public partial class Lenh
    {
        const double TT_HK_CACH_CUM = 5;                                // m, quy ước: không đọc được tên mặt bằng thì hai cụm vùng cách nhau hơn thế là hai tầng
        const double TT_HK_CUA = 0.9;                                   // m, quy ước: cánh cửa khi không đọc được
        const double TT_HK_CACH_BANG = 2;                               // m, quy ước: bảng cách cửa sổ quét, cách nhau
        const double TT_HK_NHIN_XA = 15, TT_HK_KHUC = 8;                // m, quy ước: từ ranh nhìn ra xa thế mà thoáng là mặt ngoài nhà; khúc ranh dài hơn thì thử nhiều chỗ đặt quạt
        const double TT_HK_GAN_TRUC = 15, TT_HK_HOP_MIN = 0.5;          // m, quy ước: trục có chữ xa vùng hơn thế thì xét hộp không chữ; cạnh hộp kể cả thành
        const string TT_HK_TONG = "HK-TONG-HOP";                        // dấu hkphu của bảng tổng hợp
        static readonly string[] TT_HK_BO_XET = { "sảnh thang máy", "sảnh trước thang bộ", "ram dốc" }; // lý do bỏ (GhiBo, Rai.cs) mà hút khói vẫn phải xét
        static readonly Regex TT_HK_TRUC = new Regex(@"\b(TRUC (KY THUAT|KT|HUT|GIO|KHOI)|HOP (KY THUAT|KT|GEN)|GEN|SHAFT|GIENG(?! TROI))\b");
        static readonly Regex TT_HK_DAU_PHUN = new Regex(@"^SPR_DAU_|SPRINKLER|DAU[ _-]?PHUN"), TT_HK_BAO_KHOI = new Regex(@"^BC_KHOI|SMOKE|DAU[ _-]?BAO[ _-]?(CHAY[ _-]?)?KHOI");

        /// Vùng, hệ của lượt tự động gần nhất; trang hiện và bật tắt ở đây.
        public static List<VungTd> TT_HkVungTd = new List<VungTd>();
        public static List<TomTatHe> TT_HkHeTd = new List<TomTatHe>();
        static List<ThamSo> ttHkCt;
        static double[] ttHkCua; static string ttHkDauTd = "";          // cửa sổ (WCS), dấu bản vẽ của lượt gần nhất
        static readonly Dictionary<string, string> ttHkTenHo = new Dictionary<string, string>(); // tên phòng không ra vùng ở lần máy nhận vùng, theo khung tầng: lượt sau vẫn phải nhắc
        static readonly Dictionary<string, List<string>> ttHkLuuY = new Dictionary<string, List<string>>(); // lưu ý của từng hệ: MoHe xoá LuuY
        static readonly HashSet<string> ttHkBoHe = new HashSet<string>(); // hệ lượt trước, lượt này không còn
        static readonly Dictionary<string, double[]> ttHkQuatMay = new Dictionary<string, double[]>(); // chỗ máy đặt quạt, m WCS: khác đi là người dùng đã kéo

        /// Ô công trình của lượt tự động, sửa được trước khi chạy.
        public static List<ThamSo> TT_HkCongTrinh() { return ttHkCt ?? (ttHkCt = ThamSoHk.TaoCongTrinh()); }
        /// Tên các hệ mở lại được.
        public static List<string> TT_HkDsHe() { return PhienHutKhoi.DsHe().FindAll(s => !ttHkBoHe.Contains(PhienHutKhoi.DauBanVe + "|" + s)); }

        /// Trang đổi hệ: cất hệ đang mở (số vừa gõ còn), mở hệ kia kèm lưu ý của nó.
        public static bool TT_HkMoHe(string ten)
        {
            if (PhienHutKhoi.Vung.Count > 0) PhienHutKhoi.LuuHe();
            if (!PhienHutKhoi.MoHe(ten)) return false;
            List<string> y;
            if (ttHkLuuY.TryGetValue(PhienHutKhoi.DauBanVe + "|" + ten, out y)) PhienHutKhoi.LuuY.AddRange(y);
            return true;
        }

        [CommandMethod("PCCC_TT_HK_TUDONG")]
        public void TT_LenhHkTuDong() { Chay(TT_HkTuDongTay); }
        [CommandMethod("PCCC_TT_HK_THAYBLOCK")]
        public void TT_LenhHkThayBlock() { Chay(TT_HkThayBlockTay); }

        static void TT_HkTuDongTay()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            bool coCu = ttHkCua != null && TT_HkCungBanVe(doc) && ttHkDauTd == PhienHutKhoi.DauBanVe;
            Point3d a, b;
            double[] h;
            if (TT_HoiKhung(ed, "Góc cửa sổ quanh các mặt bằng" + (coCu ? " <Enter = cửa sổ lần trước>" : "") + ": ", out a, out b)) h = new double[] { a.X, a.Y, b.X, b.Y };
            else if (coCu) h = ttHkCua;
            else throw new System.Exception("chưa có cửa sổ: chạy lại lệnh, bấm hai góc quanh các mặt bằng cần hút khói");
            string kq = TT_HkTuDong(doc, new Extents2d(h[0], h[1], h[2], h[3]), null);
            if (!TT_MoUi(Hk.MA)) TT_In(ed, "HK_TUDONG", kq);
        }

        /// Cả lượt tự động, không hỏi gì. cua: WCS, đơn vị bản vẽ. ghiDe: mã ô ⇒ trị (chữ như gõ vào ô; hộp chọn nhận cả số thứ tự từ 0), thắng số máy đọc, máy ước. Trả JSON của TongHopHk cộng "luu_y".
        static string TT_HkTuDong(Document doc, Extents2d cua, Dictionary<string, string> ghiDe)
        {
            Editor ed = doc.Editor; Database db = doc.Database;
            TT_CanModel(ed);
            KiemDonVi(doc);
            double m = HeSoMet(db);
            double[] h = { cua.MinPoint.X, cua.MinPoint.Y, cua.MaxPoint.X, cua.MaxPoint.Y }, g = { h[0] * m, h[1] * m }; // g: gốc cục bộ chung của mọi hệ
            if ((h[2] - h[0]) * m < 1 || (h[3] - h[1]) * m < 1) throw new System.Exception("cửa sổ quét nhỏ hơn 1 m: bấm hai góc quanh cả mặt bằng");
            ghiDe = ghiDe ?? new Dictionary<string, string>();
            TT_HkSoatGhiDe(ghiDe);

            PhienHutKhoi.LuuY.Clear();
            bool cung = ttHkDauTd != "" && TT_HkCungBanVe(doc) && ttHkDauTd == PhienHutKhoi.DauBanVe;
            bool lai = cung && Enumerable.Range(0, 4).All(i => Math.Abs(ttHkCua[i] - h[i]) * m < 1e-3);
            if (!cung && ttHkDauTd != "") ttHkCt = null;                // bản vẽ khác là công trình khác
            TT_HkNhanBanVe(doc);
            List<string> chung = new List<string>(PhienHutKhoi.LuuY);
            if (PhienHutKhoi.Vung.Count > 0) PhienHutKhoi.LuuHe();      // hệ đang mở, số vừa gõ
            TT_GoHk go = lai ? TT_HkNhoSo(g) : new TT_GoHk();
            List<string> heCu = lai ? TT_HkHeTd.ConvertAll(x => x.Ten) : new List<string>();
            List<ThamSo> ct = TT_HkCongTrinh();
            TT_HkApGhiDe(ct, ghiDe);
            TT_HkThietBiCo(db, h, ct, chung);

            // 1. vùng của từng tầng
            List<VungTd> vung = new List<VungTd>();
            List<TomTatHe> he = new List<TomTatHe>();
            Dictionary<int, string> tenTang = new Dictionary<int, string>();
            TT_NenHk nen = new TT_NenHk();
            int han = hanChot;                                          // spec có hạn chung của cả gói; lệnh gõ tay đặt hạn cho từng tầng
            foreach (TT_TangHk t in TT_HkTachTang(db, h, m))
            {
                try
                {
                    if (han == 0) hanChot = (Environment.TickCount + HAN_SPEC_S * 1000) | 1;
                    List<VungTd> v = TT_HkVungTang(doc, t, g, ct, m, nen, chung);
                    foreach (VungTd x in v) x.Tang = t.So;
                    vung.AddRange(v);
                    if (t.Ten != "") tenTang[t.So] = t.Ten;
                }
                catch (System.Exception ex)
                {
                    if (TT_HkPhaiDung(ex, han)) throw;
                    he.Add(TT_HkHong(t.Ten == "" ? "Cửa sổ quét" : "Tầng " + t.Ten, 0, "KHÔNG RA VÙNG", ex.Message));
                }
                finally { hanChot = han; }
            }
            if (vung.Count > 0 && tenTang.Count == 0) TT_HkChiaCum(vung, chung);

            // 2. số đã gõ, luật, tách hệ
            foreach (VungTd v in vung) { go.TraVung(v.V, g); TT_HkApGhiDe(v.V.Ts, ghiDe); }
            List<HeTd> ds = new List<HeTd>(); int soTang = 1;
            if (vung.Count > 0)
            {
                PhanLoaiHk.Xet(vung, ct);
                foreach (VungTd v in vung.Where(x => x.Loai >= Hk.LOAI_HANH_LANG && TT_HK_KHONG_TEN.IsMatch(x.Ten))) // sau Xet: câu "hình giống hành lang" vẫn còn
                {
                    v.Ten = "Hành lang " + v.Ten.Substring(5);
                    ThamSo o = Hk.Tim(v.V.Ts, "HK_VTEN");
                    o.GiaTriMacDinh = v.Ten;
                    if (o.Nguon != NguonSo.Nhap) o.GiaTri = v.Ten;
                }
                ds = TachHeHk.Tach(vung, tenTang);
                soTang = PhanLoaiHk.SoTang(vung, ct);
                if (Hk.Tam(ct, "HK_TANG")) chung.Add("Số tầng nhà máy lấy " + soTang + ": khác thì gõ lại ở ô Số tầng.");
            }
            foreach (VungTd v in vung) if (v.Hut == VungTd.CO && !v.Bat && Hk.Chon(v.V.Ts, "HK_VHUT") != 2) chung.Add(v.Ten + ": " + v.LyDo + " " + v.XemLai);

            // 3. từng hệ một giao dịch
            List<ObjectId> bang = new List<ObjectId>();                 // bảng lần đầu vẽ: xếp một hàng dưới cửa sổ, cuối lượt dời ra chỗ trống
            foreach (HeTd t in ds)
            {
                try { he.Add(TT_HkMotHe(doc, t, h, g, ct, soTang, nen, ghiDe, go, bang, m)); }
                catch (System.Exception ex)
                {
                    if (TT_HkPhaiDung(ex, han)) throw;
                    if (PhienHutKhoi.HeVung == t.Ten) { PhienHutKhoi.Tho = null; ttHkLuuY.Remove(PhienHutKhoi.DauBanVe + "|" + t.Ten); PhienHutKhoi.LuuHe(); } // mở lại được để tự đặt quạt, tự vẽ tuyến
                    he.Add(TT_HkHong(t.Ten, t.Vung.Count, "CHƯA LÀM ĐƯỢC", ex.Message));
                }
            }
            foreach (string s in heCu) if (!he.Exists(x => x.Ten == s)) TT_HkBoHe(db, s, chung);
            foreach (TomTatHe t in he) ttHkBoHe.Remove(PhienHutKhoi.DauBanVe + "|" + t.Ten);
            TT_HkVeTong(db, he, h, bang, m);
            TT_HkDoiBang(db, bang, h, m);

            TT_HkVungTd = vung; TT_HkHeTd = he; ttHkCua = h; ttHkDauTd = PhienHutKhoi.DauBanVe;
            PhienHutKhoi.Vung.Clear(); PhienHutKhoi.Tho = null; PhienHutKhoi.HeVung = ""; PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh();
            PhienHutKhoi.LuuY.Clear();
            TomTatHe dau = he.Find(x => !double.IsNaN(x.Q)) ?? he.Find(x => TT_HkDsHe().Contains(x.Ten));
            if (dau != null) TT_HkMoHe(dau.Ten);
            PhienHutKhoi.LuuY.InsertRange(0, chung.Concat(he.Where(x => double.IsNaN(x.Q)).Select(x => x.Ten + ": " + x.KetLuan + ". " + x.CanhBao[0])));
            foreach (string s in chung) ed.WriteMessage("\n[TKPCCC] " + s);
            foreach (TomTatHe t in he) ed.WriteMessage("\n[TKPCCC] " + t.Ten + ": " + t.KetLuan + (double.IsNaN(t.Q) && t.CanhBao.Count > 0 ? ": " + t.CanhBao[0] : ""));
            JavaScriptSerializer js = new JavaScriptSerializer();
            js.MaxJsonLength = int.MaxValue;
            Dictionary<string, object> kq = (Dictionary<string, object>)js.DeserializeObject(TongHopHk.Json(he, vung));
            kq["luu_y"] = chung;
            return js.Serialize(kq);
        }

        /// Thao tác "hut_khoi": như lệnh PCCC_TT_HK_TUDONG. "cua_so" [x1,y1,x2,y2]; "dat" {mã ô: trị}.
        static void OpHutKhoi(GoiSpec g, Dictionary<string, object> o)
        {
            IList c = DS(Lay(o, "cua_so"), "cua_so");
            if (c.Count < 4) throw new System.Exception("\"cua_so\" phải là [x1,y1,x2,y2]");
            double x1 = D(c[0]) + g.Gx, y1 = D(c[1]) + g.Gy, x2 = D(c[2]) + g.Gx, y2 = D(c[3]) + g.Gy;
            Dictionary<string, object> dat = Lay(o, "dat") as Dictionary<string, object> ?? new Dictionary<string, object>();
            string kq = TT_HkTuDong(g.Doc, new Extents2d(Math.Min(x1, x2), Math.Min(y1, y2), Math.Max(x1, x2), Math.Max(y1, y2)),
                dat.ToDictionary(p => p.Key, p => Convert.ToString(p.Value, new CultureInfo("vi-VN")))); // ô đọc số kiểu Việt Nam: 3.6 trong JSON ⇒ "3,6"
            g.KqDoc.Add(new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.DeserializeObject(kq));
        }

        /// Esc, hoặc gói spec hết giờ: dừng cả lượt. Lỗi khác chỉ bỏ tầng đó, hệ đó.
        static bool TT_HkPhaiDung(System.Exception ex, int han) { return ex.Message.StartsWith("đã dừng bằng Esc", StringComparison.Ordinal) || (han != 0 && Environment.TickCount - han > 0); }

        static TomTatHe TT_HkHong(string ten, int soVung, string ketLuan, string lyDo)
        {
            TomTatHe t = new TomTatHe { Ten = ten, SoVung = soVung, KetLuan = ketLuan };
            t.CanhBao.Add(PhienHutKhoi.Cau(lyDo));
            return t;
        }

        // ---------- ô gõ đè, số đã gõ ----------

        /// false = hộp chọn không có mục đó.
        static bool TT_HkDatO(ThamSo t, string gt, NguonSo nguon)
        {
            if (t.LuaChon != null)
            {
                int i = Array.FindIndex(t.LuaChon, s => string.Equals(s, gt.Trim(), StringComparison.OrdinalIgnoreCase)), k;
                if (i < 0 && int.TryParse(gt, out k) && k >= 0 && k < t.LuaChon.Length) i = k;
                if (i < 0) return false;
                gt = t.LuaChon[i];
            }
            t.GiaTri = gt; t.Nguon = nguon;
            return true;
        }

        /// Sai mã, sai trị thì dừng trước khi đụng bản vẽ.
        static void TT_HkSoatGhiDe(Dictionary<string, string> ghiDe)
        {
            List<ThamSo> o = ThamSoHk.TaoCongTrinh();
            o.AddRange(ThamSoHk.TaoMacDinh()); o.AddRange(ThamSoHk.TaoVung("", 1));
            foreach (KeyValuePair<string, string> p in ghiDe)
            {
                ThamSo t = Hk.Tim(o, p.Key);
                if (t == null || t.ChiDoc || t.Ma == "HK_TEN" || t.Ma == "HK_VTEN") throw new System.Exception("không có ô \"" + p.Key + "\" để gõ đè");
                if (!TT_HkDatO(t, p.Value, NguonSo.Nhap)) throw new System.Exception(p.Key + " không có mục \"" + p.Value + "\", chọn một trong: " + string.Join("; ", t.LuaChon));
                if (t.NgoaiMien().Length > 0) throw new System.Exception(p.Key + ": " + t.NgoaiMien());
            }
        }

        static void TT_HkApGhiDe(List<ThamSo> ts, Dictionary<string, string> ghiDe)
        {
            string s;
            foreach (ThamSo t in ts) if (ghiDe.TryGetValue(t.Ma, out s)) TT_HkDatO(t, s, NguonSo.Nhap);
        }

        /// Số người dùng đã gõ ở lượt trước trên cùng cửa sổ, để lượt sau không mất.
        class TT_GoHk
        {
            public Dictionary<string, List<ThamSo>> He = new Dictionary<string, List<ThamSo>>();
            public List<KeyValuePair<double[], List<ThamSo>>> Vung = new List<KeyValuePair<double[], List<ThamSo>>>(); // {x, y, A}, m WCS

            public void NhoVung(VungHk v, double[] g, bool vhut) { Vung.Add(new KeyValuePair<double[], List<ThamSo>>(Tam(v, g), Go(v.Ts).FindAll(t => (t.Ma == "HK_VHUT") == vhut))); }
            /// Cùng chỗ, diện tích lệch dưới 5 % (như PhienHutKhoi.DatVung) là vẫn vùng đó.
            public void TraVung(VungHk v, double[] g)
            {
                double[] a = Tam(v, g);
                foreach (KeyValuePair<double[], List<ThamSo>> p in Vung)
                    if (Math.Abs(p.Key[2] - a[2]) <= 0.05 * a[2] && Math.Max(Math.Abs(p.Key[0] - a[0]), Math.Abs(p.Key[1] - a[1])) <= 0.05 * Math.Sqrt(a[2])) Tra(v.Ts, p.Value);
            }
            static double[] Tam(VungHk v, double[] g) { return new double[] { g[0] + (v.Bien.Min(p => p[0]) + v.Bien.Max(p => p[0])) / 2, g[1] + (v.Bien.Min(p => p[1]) + v.Bien.Max(p => p[1])) / 2, v.A }; }
            public static List<ThamSo> Go(List<ThamSo> ts) { return ts.FindAll(t => t.Nguon == NguonSo.Nhap && t.Ma != "HK_TEN"); }
            public static void Tra(List<ThamSo> ts, List<ThamSo> go) { foreach (ThamSo t in go) { ThamSo n = Hk.Tim(ts, t.Ma); n.GiaTri = t.GiaTri; n.Nguon = NguonSo.Nhap; } }
        }

        static TT_GoHk TT_HkNhoSo(double[] g)
        {
            TT_GoHk go = new TT_GoHk();
            foreach (string ten in TT_HkDsHe())
            {
                PhienHutKhoi.MoHe(ten);
                go.He[ten] = TT_GoHk.Go(PhienHutKhoi.Ts);
                foreach (VungHk v in PhienHutKhoi.Vung) go.NhoVung(v, PhienHutKhoi.Goc, false);
            }
            foreach (VungTd v in TT_HkVungTd) go.NhoVung(v.V, g, true); // ô Hút khói vùng này chỉ sửa ở lưới vùng của trang
            return go;
        }

        static readonly List<Point2d> ttHkPhun = new List<Point2d>(), ttHkKhoi = new List<Point2d>(); // đầu phun, đầu báo khói trong cửa sổ của lượt đang chạy

        /// Đọc chỗ đặt đầu phun, đầu báo khói trên bản vẽ: TT_HkVungTang gán cho từng vùng. Nhắc luôn ô Loại nhà chưa chọn.
        static void TT_HkThietBiCo(Database db, double[] h, List<ThamSo> ct, List<string> luuY)
        {
            ttHkPhun.Clear(); ttHkKhoi.Clear();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead))
                {
                    BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                    if (br == null || br is Table || !TT_HkTrong(h, new Point2d(br.Position.X, br.Position.Y))) continue;
                    List<string> ten = new List<string> { TenBlock(br, tr) };
                    foreach (ObjectId a in br.AttributeCollection)
                    {
                        AttributeReference t = tr.GetObject(a, OpenMode.ForRead) as AttributeReference;
                        if (t != null && t.Tag.ToUpperInvariant() == TAG_MA) ten.Add(t.TextString.Trim());
                    }
                    List<string> k = ten.ConvertAll(s => ChuVn.BoDau(s).ToUpperInvariant());
                    if (k.Exists(TT_HK_DAU_PHUN.IsMatch)) ttHkPhun.Add(new Point2d(br.Position.X, br.Position.Y));
                    if (k.Exists(TT_HK_BAO_KHOI.IsMatch)) ttHkKhoi.Add(new Point2d(br.Position.X, br.Position.Y));
                }
                tr.Commit();
            }
            if (ttHkPhun.Count > 0 && Hk.Chon(ct, "HK_CCTD") == 0) luuY.Add("Bản vẽ có đầu phun: máy chỉ tính là có chữa cháy tự động ở vùng có đầu phun nằm trong. Cả nhà đều có thì chọn Nước, bọt ở ô Chữa cháy tự động.");
            if (ttHkKhoi.Count > 0 && Hk.Chon(ct, "HK_BCK") == 0) luuY.Add("Bản vẽ có đầu báo khói: máy chỉ tính cho tầng có đầu báo nằm trong vùng. Tầng khác cũng có thì chọn Có ở ô Tầng có đầu báo cháy khói.");
            if (Hk.Tam(ct, "HK_NHA")) luuY.Add("Loại nhà máy lấy mặc định là " + Hk.Chu(ct, "HK_NHA") + ": nhà ở, trường học, văn phòng, nhà sản xuất, kho thì chọn lại ở ô Loại nhà rồi chạy lại.");
        }

        static bool TT_HkTrong(double[] h, Point2d p) { return p.X >= h[0] && p.X <= h[2] && p.Y >= h[1] && p.Y <= h[3]; }

        // ---------- tầng ----------

        /// Cuoi, SoTang: mặt bằng dùng cho nhiều tầng ("TẦNG 3-15": So 3, Cuoi 15, SoTang 13). KhongSo: tên mặt bằng không có số tầng.
        class TT_TangHk { public string Ten = "", Chu = ""; public int So = 1, Cuoi, SoTang = 1; public bool KhongSo; public double[] H; }

        static readonly Regex TT_HK_TANG_KHONG_SO = new Regex(@"^(?:[0-9]+ )?(?:MAT BANG|MB) (.*?)\b(TANG (?!DUOI|NAY|CUONG|AP(?! MAI)|TREN(?! CUNG))[A-Z].*|(?:SAN THUONG|LUNG|DIEN HINH)\b.*)$");

        /// Tên mặt bằng của một tầng mà không đọc ra số ("TẦNG ĐIỂN HÌNH", "TẦNG KỸ THUẬT", "SÂN THƯỢNG"): So = NaN, Chu = phần nói tầng nào; ghi "ĐIỂN HÌNH 3-15" thì đọc được số.
        static List<TenMatBang> TT_HkTenKhongSo(Database db)
        {
            List<TenMatBang> kq = new List<TenMatBang>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead))
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    DBText dt = e as DBText; MText mt = e as MText; BlockReference br = e as BlockReference;
                    List<string> chu = new List<string>();
                    if (dt != null) chu.Add(dt.TextString);
                    else if (mt != null) { chu.Add(Regex.Replace(mt.Text, @"\s+", " ")); chu.AddRange(mt.Text.Split('\r', '\n')); }
                    else if (br != null && !(br is Table)) foreach (ObjectId a in br.AttributeCollection) { AttributeReference r = tr.GetObject(a, OpenMode.ForRead) as AttributeReference; if (r != null) chu.Add(r.TextString); }
                    if (chu.Count == 0 || chu.Exists(s => !double.IsNaN(SoTang(s)))) continue;
                    foreach (string s in chu)
                    {
                        Match k = TT_HK_TANG_KHONG_SO.Match(Regex.Replace(BoDau(Regex.Replace(s, "%%[uUoO]", "")).ToUpperInvariant(), "[^A-Z0-9]+", " ").Trim());
                        if (s.Length > 80 || !k.Success) continue;
                        Extents3d x;
                        try { x = e.GeometricExtents; } catch (System.Exception) { break; }
                        int dau, cuoi;
                        kq.Add(new TenMatBang { P = new Point2d((x.MinPoint.X + x.MaxPoint.X) / 2, (x.MinPoint.Y + x.MaxPoint.Y) / 2), So = TachHeHk.DayTang(s, out dau, out cuoi) > 0 ? dau : double.NaN,
                            Chu = s.Trim(), Loai = ("MAT BANG " + k.Groups[1].Value).Trim(), Kieu = id.ObjectClass.DxfName });
                        break;
                    }
                }
                tr.Commit();
            }
            return kq;
        }

        /// Cắt cửa sổ thành từng mặt bằng theo tên mặt bằng có số tầng. Không có tên ⇒ một mảnh, tách sau khi có vùng (TT_HkChiaCum).
        static List<TT_TangHk> TT_HkTachTang(Database db, double[] h, double m)
        {
            List<List<TenMatBang>> bo = new List<List<TenMatBang>>();
            // Tờ ghi tên hai lần (dưới hình, ở khung tên), hoặc cửa sổ có cả mặt bằng khác loại: lấy bộ tên nhiều tầng nhất
            foreach (IGrouping<string, TenMatBang> k in TenCuaKhung(h, new List<double[]> { h }, DocTenMatBang(db), m).GroupBy(x => x.Kieu))
                if (k.GroupBy(x => x.So).Any(s => s.Count() > 1)) bo.AddRange(k.GroupBy(x => x.Loai).Select(l => l.ToList())); else bo.Add(k.ToList());
            if (bo.Count == 0) return new List<TT_TangHk> { new TT_TangHk { H = h } };
            List<TenMatBang> ds = bo.OrderByDescending(l => l.Select(x => x.So).Distinct().Count()).ThenBy(l => l[0].Kieu + l[0].Loai, StringComparer.Ordinal).First()
                .ToList();
            // Mặt bằng không có số tầng: tầng riêng, không nhập vào tầng có số. Cùng tên ghi nhiều chỗ thì lấy chỗ cùng kiểu, cùng loại với tên có số
            foreach (IGrouping<string, TenMatBang> k in TenCuaKhung(h, new List<double[]> { h }, TT_HkTenKhongSo(db), m).GroupBy(x => ChuVn.Slug(x.Chu.Substring(Math.Max(0, ChuVn.BoDau(x.Chu).ToUpperInvariant().IndexOf("TANG", StringComparison.Ordinal))))).ToList())
            {
                List<TenMatBang> l = k.ToList();
                if (l.Exists(x => x.Kieu == ds[0].Kieu)) l.RemoveAll(x => x.Kieu != ds[0].Kieu);
                if (l.Exists(x => x.Loai == ds[0].Loai)) l.RemoveAll(x => x.Loai != ds[0].Loai);
                ds.AddRange(l);
            }
            ds = ds.OrderBy(x => double.IsNaN(x.So)).ThenBy(x => x.So).ThenBy(x => x.P.X).ThenBy(x => x.P.Y).ToList();
            // Mặt bằng xếp chồng: ranh nằm sát tên chứ không ở giữa hai tên. Tên ở dưới hay trên hình: xem mép nào của cửa sổ gần tên hơn
            bool duoi = ds.Min(x => x.P.Y) - h[1] <= h[3] - ds.Max(x => x.P.Y);
            List<TT_TangHk> kq = new List<TT_TangHk>();
            HashSet<int> daDung = new HashSet<int>();
            foreach (TenMatBang a in ds)
            {
                double[] c = (double[])h.Clone();
                foreach (TenMatBang b in ds)
                {
                    Vector2d v = b.P - a.P;
                    if (b == a || v.Length * m < 1) continue;
                    if (Math.Abs(v.X) >= Math.Abs(v.Y))
                    {
                        double x = (a.P.X + b.P.X) / 2;
                        if (v.X > 0) c[2] = Math.Min(c[2], x); else c[0] = Math.Max(c[0], x);
                        continue;
                    }
                    double tren = Math.Max(a.P.Y, b.P.Y), thap = Math.Min(a.P.Y, b.P.Y), y = a.Kieu == "INSERT" ? (tren + thap) / 2 : duoi ? tren - 2 / m : thap + 2 / m;
                    if (v.Y > 0) c[3] = Math.Min(c[3], y); else c[1] = Math.Max(c[1], y);
                }
                // Số của SoTang: hầm âm, trệt 0.9, lửng 1.5, lầu n = n.9, mái từ 1000; không có số: số thấp nhất còn trống, ống đứng ước dài hơn thật chứ không hụt
                bool mai = a.So >= 1000, khong = double.IsNaN(a.So);
                int so = khong ? 1 : a.So < 0 ? (int)a.So : mai ? kq.Select(x => Math.Max(x.So, x.Cuoi)).DefaultIfEmpty(0).Max(x => Math.Max(x, 0)) + 1 : (int)Math.Ceiling(a.So);
                while (!daDung.Add(so)) so += so < 0 ? -1 : 1;          // lửng, hai nhà cùng tầng: số kế tiếp
                if (khong)
                {
                    string tk = Regex.Replace(ChuVn.Slug(a.Chu).ToUpperInvariant(), "^.*?(TANG-|(?=SAN-THUONG|LUNG|DIEN-HINH))|-(TL|TI-LE|TY-LE)-.*$", "");
                    kq.Add(new TT_TangHk { Ten = tk.Length > 20 ? tk.Substring(0, 20).TrimEnd('-') : tk, So = so, KhongSo = true, Chu = a.Chu, H = c });
                    continue;
                }
                int dau = 0, cuoi = 0, soTang = a.So < 0 || mai || a.So == 0.9 || a.So == 1.5 ? 1 : TachHeHk.DayTang(a.Chu, out dau, out cuoi);
                string ten = a.So < 0 ? "HAM" + -a.So : mai ? "MAI" : a.So == 0.9 ? "TRET" : a.So == 1.5 ? "LUNG" : (a.So == Math.Floor(a.So) ? "T" : "L") + (int)a.So;
                kq.Add(new TT_TangHk { Ten = ten, So = so, Chu = a.Chu, Cuoi = soTang > 1 ? so + cuoi - dau : 0, SoTang = Math.Max(1, soTang), H = c });
            }
            return kq;
        }

        /// Không có tên mặt bằng: mỗi cụm vùng một tầng, đánh số trái sang phải rồi dưới lên.
        static void TT_HkChiaCum(List<VungTd> vung, List<string> luuY)
        {
            int[] cum = CumPhong(vung.ConvertAll(v => v.V.Bien.ConvertAll(p => new Point2d(p[0], p[1]))), TT_HK_CACH_CUM);
            Func<int, int, double> mep = (c, k) => Math.Round(Enumerable.Range(0, cum.Length).Where(i => cum[i] == c).Min(i => vung[i].V.Bien.Min(p => p[k])), 1);
            List<int> tt = cum.Distinct().OrderBy(c => mep(c, 0)).ThenBy(c => mep(c, 1)).ToList();
            for (int i = 0; i < cum.Length; i++) vung[i].Tang = tt.IndexOf(cum[i]) + 1;
            luuY.Add("Không đọc được tên mặt bằng: " + tt.Count + " cụm vùng, máy đánh số trái sang phải từ T1, đang coi là tầng nổi.");
        }

        // ---------- vùng của một tầng ----------

        /// Bộ nhận vùng của PCCC_RAI, chỉ vẽ vùng PCCC_VUNG trong h (WCS), mọi phòng, không hỏi. Trả tên phòng có trên bản vẽ mà không ra vùng.
        static string TT_HkNhanVung(Editor ed, Database db, double[] h, double m)
        {
            List<ObjectId> ds = new List<ObjectId>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead))
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (e != null && GiaoHop(e, h)) ds.Add(id);
                }
                tr.Commit();
            }
            ObjectId[] ids = BoDauSoat(db, ds.ToArray());
            ids = ids.Except(VungTrongChon(db, ids)).ToArray();         // vùng của tầng bên thò sang: còn trong Ids thì bộ nhận vùng thôi không dựng
            TuyChonRai t = new TuyChonRai { Db = db, Ed = new GhiDong(s => ed.WriteMessage(s)), V = TimMa(DocDanhMuc(), "BC_KHOI"), M = m, K = 0.001 / m,
                CachMin = CachMinRai(null, m), Ids = ids, HopChon = h, ChiVung = true, Cach = CachVung() };
            t.HoiDiem = delegate(bool dau, out Point2d p) { p = Point2d.Origin; return dau ? TAT_CA : XONG; };
            t.HoiMatBao = cau => XONG;
            int[] demSo;
            DamThongSo(db, ids, 0, t.TimTay, t.IdDam, out demSo, null); // dầm có cỡ không phải tường
            RaiTheoCach(t);
            return string.Join(", ", (t.TenKhongVung ?? new List<string>()).Select(x => x.Substring(0, x.LastIndexOf('@')))
                .Where(x => PhanLoaiHk.Nhom(x) != NhomHk.Khong && PhanLoaiHk.Nhom(x) != NhomHk.NgoaiD2).Distinct());
        }

        static readonly Regex TT_HK_KHONG_TEN = new Regex(@"^Vùng (\S+-)?\d+$"); // TT_HkTenPhong đặt khi vùng không có chữ, TT_HkVungTang thêm tên tầng
        /// Gợi ý chỗ đặt quạt của mọi tầng, m cục bộ: trục có chữ, hộp không chữ.
        class TT_NenHk { public List<double[]> Truc = new List<double[]>(), Hop = new List<double[]>(); }

        static List<VungTd> TT_HkVungTang(Document doc, TT_TangHk t, double[] g, List<ThamSo> ct, double m, TT_NenHk nen, List<string> luuY)
        {
            Editor ed = doc.Editor; Database db = doc.Database;
            string o = t.Ten == "" ? "" : t.Ten + ": ", khoa = PhienHutKhoi.DauBanVe + "|" + string.Join(";", t.H.Select(x => SoVn.Inv(x * m, 1))), ho;
            Func<List<List<Point2d>>> docVung = () => VungCoSan(db).Where(d => d.Count > 2 && TT_HkTrong(t.H, DiemTrongMat(d))).ToList();
            List<List<Point2d>> co = docVung();
            if (co.Count == 0)
            {
                ttHkTenHo[khoa] = TT_HkNhanVung(ed, db, t.H, m);
                co = docVung();
                if (co.Count == 0) throw new System.Exception("bộ nhận vùng không ra gian phòng nào: vẽ polyline kín quanh từng phòng trên layer " + LAYER_VUNG + " rồi chạy lại");
                luuY.Add(o + "máy tự nhận " + co.Count + " vùng, vẽ trên layer " + LAYER_VUNG + ": soát ranh vùng trước khi dùng kết quả.");
            }
            if (ttHkTenHo.TryGetValue(khoa, out ho) && ho != "") luuY.Add(o + "có tên trên bản vẽ mà không nhận ra vùng: " + ho + ". Xem D.2 có đòi hút ở đó không; có thì vẽ polyline kín trên layer " + LAYER_VUNG + " rồi chạy lại.");
            List<VungTd> kq = new List<VungTd>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                NenKhoi nk = DungNenKhoi(db, tr, false, t.H);
                List<TT_VungHk> ds = new List<TT_VungHk>();
                foreach (List<Point2d> d in co)
                {
                    KiemEsc();
                    TT_VungHk v = TT_HkVungMoi(d, m);
                    if (v.A < 0.01 || ds.Exists(c => TT_HkTrung(v, c))) continue;
                    ds.Add(v);
                }
                int hl = TT_HkGopHanhLang(ed, db, tr, ds, nk, ct, m);
                if (hl > 0) luuY.Add(o + "gộp các mảnh hành lang giáp nhau, bớt " + hl + " vùng. Có màn ngăn khói ở giữa thì sửa ranh hai vùng cách nhau trên 10 mm.");
                ds = ds.OrderByDescending(v => v.A).ToList();           // vùng lớn trước: lỗ của lỗ không bị trừ hai lần
                List<string> chong = new List<string>();
                for (int i = 0; i < ds.Count; i++)
                    for (int j = i + 1; j < ds.Count; j++)
                    {
                        int qh = TT_HkQuanHe(ds[j], ds[i], 0.005 / m);
                        Point2d p = DiemTrongMat(ds[j].D);
                        if (qh == 3) chong.Add(ToaDoGon(p));
                        else if (qh == 1 && !ds[i].Lo.Exists(l => TrongDaGiac(l.D, p))) ds[i].Lo.Add(ds[j]); // phòng nằm trong phòng: trừ ra, vẫn là vùng riêng
                    }
                if (chong.Count > 0) luuY.Add(o + chong.Count + " vùng chồng một phần lên vùng khác (" + string.Join("; ", chong.Take(5)) + "): diện tích bị tính hai lần, sửa ranh trên layer " + LAYER_VUNG + ".");
                if (t.SoTang > 1) luuY.Add(o + "mặt bằng \"" + t.Chu + "\" dùng cho " + t.SoTang + " tầng: mỗi hệ " + t.Ten + " máy vẽ, tính cho MỘT tầng, ống đứng theo tầng thấp nhất (tầng " + t.So + "), đại diện cho " + t.SoTang + " tầng. Bóc khối lượng nhân " + t.SoTang + "; các tầng dùng chung trục đứng thì tự tính trục chung.");
                if (t.KhongSo) luuY.Add(o + "mặt bằng \"" + t.Chu + "\" không ghi số tầng: máy tách riêng, tạm coi là tầng " + t.So + " khi ước ống đứng. Khác thì sửa tên mặt bằng có số tầng rồi chạy lại.");
                if (t.Ten != "" && ds.Count > 0 && CumPhong(ds.ConvertAll(v => v.D), TT_HK_CACH_CUM / m).Distinct().Count() > 1) luuY.Add(o + "vùng nằm thành nhiều cụm cách nhau trên " + TT_HK_CACH_CUM + " m mà chỉ đọc được một tên mặt bằng: là hai tầng thì quét riêng từng mặt bằng.");
                List<string>[] khac = ds.Select(v => new List<string>()).ToArray();
                List<string> ten = TT_HkTenPhong(db, tr, ds, m, khac).ToList();
                List<string> cuFont = ten.Where(s => TT_HK_TCVN3.IsMatch(s)).Distinct().ToList();
                if (cuFont.Count > 0) luuY.Add(o + "tên vùng gõ bằng font cũ (TCVN3), máy không đọc được: " + string.Join(", ", cuFont.Take(5)) + (cuFont.Count > 5 ? "..." : "") + ". Đổi chữ sang Unicode rồi chạy lại, hoặc tự xem các vùng đó.");
                for (int i = 0; i < ten.Count; i++) if (TT_HK_KHONG_TEN.IsMatch(ten[i])) ten[i] = "Vùng " + (t.Ten == "" ? "" : t.Ten + "-") + (i + 1);

                List<KeyValuePair<List<Point2d>, string>> bo = TT_HkVungBo(db, tr, t.H, m);
                foreach (KeyValuePair<List<Point2d>, string> b in bo)
                {
                    Point2d p = DiemTrongMat(b.Key);
                    if (!TT_HK_BO_XET.Contains(b.Value) || ds.Exists(v => TrongDaGiac(v.D, p))) continue;
                    ds.Add(TT_HkVungMoi(b.Key, m));
                    ten.Add(char.ToUpper(b.Value[0]) + b.Value.Substring(1));
                }
                List<Point2d[]> can = nk.Khoi.SelectMany(k => k.Vong).Concat(nk.Cau).Concat(ds.Select(v => v.D)).SelectMany(d => d.Select((p, i) => new Point2d[] { p, d[(i + 1) % d.Count] })).Concat(nk.DsCua).ToList();
                for (int i = 0; i < ds.Count; i++)
                {
                    KiemEsc();
                    VungHk v = new VungHk { A = ds[i].Con(), Bien = TT_HkCucBo(ds[i].D, g, m) };
                    foreach (TT_VungHk l in ds[i].Lo) v.Lo.Add(TT_HkCucBo(l.D, g, m));
                    v.Ts = ThamSoHk.TaoVung(ten[i], v.A, ct);
                    List<double[]> ngoai = TT_HkRanhNgoai(nk, can, ds, ds[i].D, m);
                    TT_VungHk vi = ds[i];
                    Predicate<Point2d> trong = p => TrongDaGiac(vi.D, p) && !vi.Lo.Exists(l => TrongDaGiac(l.D, p));
                    kq.Add(new VungTd { V = v, Ten = ten[i], TenKhac = i < khac.Length ? khac[i] : new List<string>(), TangCuoi = t.Cuoi, Phun = ttHkPhun.Exists(trong), BaoKhoi = ttHkKhoi.Exists(trong), GiapNgoai = ngoai.Count > 0, ChoNgoai = ngoai.ConvertAll(c => new double[] { c[0] * m - g[0], c[1] * m - g[1], c[2] }) });
                }
                TT_HkCua(nk, ds, kq, bo, m);
                nen.Truc.AddRange(TT_HkCucBo(nk.Chu.Where(c => TT_HK_TRUC.IsMatch(ChuVn.BoDau(c.Value).ToUpperInvariant())).Select(c => c.Key).ToList(), g, m));
                nen.Hop.AddRange(TT_HkCucBo(nk.Khoi.Where(k => k.Nguon == "hop" && Math.Min(k.X1 - k.X0, k.Y1 - k.Y0) * m >= TT_HK_HOP_MIN).Select(k => new Point2d((k.X0 + k.X1) / 2, (k.Y0 + k.Y1) / 2)).ToList(), g, m));
                tr.Commit();
            }
            return kq;
        }

        /// Bộ nhận vùng cắt hành lang vòng thành mảnh để rải đầu báo; để riêng thì mỗi mảnh ra một Q. Hành lang (theo tên, hoặc không tên mà hình giống) chung cạnh ⇒ một vùng. Trả số vùng bớt đi.
        static int TT_HkGopHanhLang(Editor ed, Database db, Transaction tr, List<TT_VungHk> ds, NenKhoi nk, List<ThamSo> ct, double m)
        {
            List<string>[] khac = ds.Select(v => new List<string>()).ToArray();
            string[] ten = TT_HkTenPhong(db, tr, ds, m, khac);
            List<VungTd> thu = ds.Select((v, i) => new VungTd { Ten = ten[i], TenKhac = khac[i], Tang = 1, V = new VungHk { A = v.A, Bien = TT_HkCucBo(v.D, new double[] { v.D[0].X * m, v.D[0].Y * m }, m), Ts = ThamSoHk.TaoVung(ten[i], v.A, ct) } }).ToList();
            if (thu.Count > 0) PhanLoaiHk.Xet(thu, ct);                 // chỉ mượn cách nhận hành lang theo tên, theo hình; kết quả bỏ
            List<TT_VungHk> hl = ds.Where((v, i) => thu[i].Loai >= Hk.LOAI_HANH_LANG && PhanLoaiHk.Nhom(thu[i].Ten) != NhomHk.Sanh).ToList(), gop = new List<TT_VungHk>();
            for (int k = 0; k < hl.Count; k++)
            {
                List<Point2d> d = hl[k].D;                              // cách nhận vùng cũ không ghi đường cắt vào DsCat; hai bên tường không bao giờ chung cạnh
                for (int i = 0; i < d.Count; i++) nk.DsCat.Add(new Point2d[] { d[i], d[(i + 1) % d.Count] });
                // khúc ngắn không tên, rộng tới 4 m, thông với hành lang: cũng là hành lang (hai đầu hành lang vòng)
                for (int i = 0; i < ds.Count; i++)
                    if (TT_HK_KHONG_TEN.IsMatch(ten[i]) && thu[i].Rong <= 4 && !hl.Contains(ds[i]) && TT_HkChoThong(nk, d, ds[i].D).Count > 0) hl.Add(ds[i]);
            }
            foreach (TT_VungHk v in hl) { gop.Add(v); TT_HkGop(ed, gop, nk); }
            ds.RemoveAll(hl.Contains);
            ds.AddRange(gop);
            return hl.Count - gop.Count;
        }

        static TT_VungHk TT_HkVungMoi(List<Point2d> d0, double m)
        {
            List<Point2d> d = new List<Point2d>(d0);
            if (DienTichDaGiac(d) < 0) d.Reverse();
            return new TT_VungHk { D = d, A = DienTichDaGiac(d) * m * m };
        }

        /// Phòng bộ nhận vùng đã bỏ, đọc lại từ layer PCCC_VUNG_BO: ranh + lý do (VeVungBo, LoaiTru.cs đặt chữ ngay trên điểm trong của ranh).
        static List<KeyValuePair<List<Point2d>, string>> TT_HkVungBo(Database db, Transaction tr, double[] h, double m)
        {
            List<List<Point2d>> ranh = new List<List<Point2d>>();
            List<KeyValuePair<Point2d, string>> chu = new List<KeyValuePair<Point2d, string>>();
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead))
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null || !string.Equals(e.Layer, LAYER_VUNG_BO, StringComparison.OrdinalIgnoreCase)) continue;
                Polyline pl = e as Polyline; MText mt = e as MText;
                if (pl != null && KinPl(pl) && pl.NumberOfVertices > 2) { List<Point2d> d = DinhPl(pl); if (TT_HkTrong(h, DiemTrongMat(d))) ranh.Add(d); }
                else if (mt != null) chu.Add(new KeyValuePair<Point2d, string>(new Point2d(mt.Location.X, mt.Location.Y - mt.TextHeight), mt.Text.Trim()));
            }
            return ranh.ConvertAll(delegate(List<Point2d> d)
            {
                Point2d p = DiemTrongMat(d);
                KeyValuePair<Point2d, string> c = chu.OrderBy(x => x.Key.GetDistanceTo(p)).FirstOrDefault();
                return new KeyValuePair<List<Point2d>, string>(d, c.Value != null && c.Key.GetDistanceTo(p) * m <= 0.1 ? c.Value : "");
            });
        }

        /// {x, y, dài m} giữa từng khúc ranh giáp mặt ngoài nhà, máy đoán: khúc dài từ 1 m, dài quá TT_HK_KHUC thì chia. can: cạnh tường, cầu khép cửa, ranh vùng của cả tầng.
        static List<double[]> TT_HkRanhNgoai(NenKhoi nk, List<Point2d[]> can, List<TT_VungHk> ds, List<Point2d> d, double m)
        {
            List<double[]> kq = new List<double[]>();
            double chieu = DienTichDaGiac(d) < 0 ? -1 : 1;
            for (int i = 0; i < d.Count; i++)
            {
                Vector2d u = d[(i + 1) % d.Count] - d[i];
                double dai = u.Length;
                if (dai * m < 1) continue;
                u = u / dai;
                Vector2d ra = new Vector2d(u.Y, -u.X) * chieu;
                int n = (int)Math.Ceiling(dai * m), tu = 0;             // mẫu cách nhau không quá 1 m
                for (int k = 0; k <= n; k++)
                {
                    if (k < n && TT_HkRaNgoai(nk, can, ds, d[i] + u * (dai * (k + 0.5) / n), ra, m)) continue;
                    double khuc = dai * m * (k - tu) / n;
                    int chia = khuc < 1 ? 0 : (int)Math.Ceiling(khuc / TT_HK_KHUC);
                    for (int j = 0; j < chia; j++)
                    {
                        Point2d p = d[i] + u * (dai * (tu + (k - tu) * (j + 0.5) / chia) / n);
                        kq.Add(new double[] { p.X, p.Y, khuc / chia });
                    }
                    tu = k + 1;
                }
            }
            return kq;
        }

        /// Ngay ngoài tường không phải vùng hay mặt kín, và quá nửa số tia xoè ra 15 m không gặp gì: sảnh dưới lỗ thông tầng không có vùng nên phải nhìn xa mới biết còn trong nhà.
        static bool TT_HkRaNgoai(NenKhoi nk, List<Point2d[]> can, List<TT_VungHk> ds, Point2d q, Vector2d ra, double m)
        {
            foreach (double xa in new double[] { 0.6, 1.5, 3 })
            {
                Point2d p = q + ra * (xa / m);
                if (ds.Exists(v => TrongDaGiac(v.D, p)) || MatNhoNhat(nk.Mat, p) != null) return false;
            }
            int thoat = 0;
            for (int k = -2; k <= 2; k++)
            {
                double g = k * Math.PI / 6;
                Vector2d t = ra.RotateBy(g);
                Point2d x = q + t * (0.6 / m / Math.Cos(g)), y = q + t * (TT_HK_NHIN_XA / m);
                double x0 = Math.Min(x.X, y.X), x1 = Math.Max(x.X, y.X), y0 = Math.Min(x.Y, y.Y), y1 = Math.Max(x.Y, y.Y);
                if (!can.Exists(c => Math.Max(c[0].X, c[1].X) >= x0 && Math.Min(c[0].X, c[1].X) <= x1 && Math.Max(c[0].Y, c[1].Y) >= y0 && Math.Min(c[0].Y, c[1].Y) <= y1 && CatNhau(x, y, c))) thoat++;
            }
            return thoat >= 3;
        }

        /// VungTd.Cua = cánh lớn nhất của cửa mở từ vùng ra buồng thang hoặc ra ngoài (TCVN 5687 H.1). Không thấy cánh ⇒ để NaN.
        static void TT_HkCua(NenKhoi nk, List<TT_VungHk> ds, List<VungTd> kq, List<KeyValuePair<List<Point2d>, string>> bo, double m)
        {
            foreach (List<Point2d> q in nk.Cau)
            {
                if (q.Count != 4 || !CoCuaO(nk, q) || LaCuaSo(nk, q)) continue;
                Point2d a = q[1] + (q[2] - q[1]) * 0.5, b = q[3] + (q[0] - q[3]) * 0.5;
                if (a.GetDistanceTo(b) * m < 1e-3) continue;
                Vector2d u = (a - b).GetNormal() * (0.3 / m);
                a += u; b -= u;
                int ia = ds.FindIndex(v => TrongDaGiac(v.D, a)), ib = ds.FindIndex(v => TrongDaGiac(v.D, b));
                if ((ia < 0) == (ib < 0)) continue;                     // giữa hai vùng, hoặc không giáp vùng nào
                Point2d kia = ia < 0 ? a : b;
                KeyValuePair<List<Point2d>, string> x = bo.Find(z => TrongDaGiac(z.Key, kia));
                List<Point2d> mat = x.Key == null ? MatNhoNhat(nk.Mat, kia) : null;
                bool raThang = x.Key != null ? x.Value.Contains("thang") && !x.Value.Contains("không có thang") : mat != null && nk.Bac.Count(z => TrongDaGiac(mat, z[0] + (z[1] - z[0]) * 0.5)) >= 3;
                if (!raThang && (x.Key != null || mat != null)) continue; // WC, hộp, phòng khác; không có mặt kín nào là ra ngoài
                double canh = nk.DuongCua.Where(z => CachVien(q, z[0]) * m <= 0.3).Select(z => z[0].GetDistanceTo(z[1]) * m).Where(z => z >= 0.4 && z <= 1.6).DefaultIfEmpty(0).Max();
                VungTd v0 = kq[Math.Max(ia, ib)];
                if (canh > 0 && !(v0.Cua >= canh)) v0.Cua = Math.Round(canh, 2);
            }
        }

        // ---------- một hệ ----------

        /// Ghi hệ vào phiên, chọn chỗ đặt quạt, đi ống, tính, vẽ (một giao dịch), ghi thuyết minh + Excel, lưu hệ. bang: các bảng mới của lượt này; hệ đã có bảng thì bảng giữ chỗ cũ.
        static TomTatHe TT_HkMotHe(Document doc, HeTd t, double[] h, double[] g, List<ThamSo> ct, int soTang, TT_NenHk nen, Dictionary<string, string> ghiDe, TT_GoHk go, List<ObjectId> bang, double m)
        {
            Editor ed = doc.Editor; Database db = doc.Database;
            KiemEsc();
            t.Ten = TT_HkTenTrong(db, t.Ten, h, m);
            List<string> y = new List<string>();
            PhienHutKhoi.Vung.Clear(); PhienHutKhoi.Tho = null; PhienHutKhoi.HeVung = "";
            List<ThamSo> ts = PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh(), daGo;
            TT_HkDatO(Hk.Tim(ts, "HK_TEN"), t.Ten, NguonSo.Nhap);
            if (go.He.TryGetValue(t.Ten, out daGo)) TT_GoHk.Tra(ts, daGo);
            TT_HkApGhiDe(ts, ghiDe);
            string uoc = ThamSoHk.UocNgoai(ts, ct, t.Tang, soTang);
            if (uoc != "") y.Add(uoc);
            if (t.LuuY != "") y.Add(t.LuuY);
            foreach (VungTd v in t.Vung)
            {
                ThamSo b = Hk.Tim(v.V.Ts, "HK_VB");
                if (!v.V.HanhLang() || b.Nguon == NguonSo.Nhap) continue;
                bool doDuoc = !double.IsNaN(v.Cua);
                TT_HkDatO(b, SoVn.VietGon(doDuoc ? v.Cua : TT_HK_CUA, 2), doDuoc ? NguonSo.BanVe : NguonSo.MacDinh);
                y.Add(v.Ten + ": " + (doDuoc ? "máy đo cánh cửa lớn ra thang hoặc ra ngoài rộng " + b.GiaTri + " m." : "không đọc được cửa ra thang hoặc ra ngoài, lấy cánh rộng " + b.GiaTri + " m (quy ước): đo lại rồi gõ vào ô."));
            }
            PhienHutKhoi.DatVung(PhienHutKhoi.BanVe, t.Vung.ConvertAll(v => v.V), g);

            // Quạt người dùng đã kéo, tuyến người dùng tự vẽ hoặc đã sửa: giữ
            bool tay = false; double[] q, cho;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                ThoHk cu = TT_HkDoc(db, tr);
                q = cu.Quat;
                if (cu.Ong.Count > 0)                                   // xoá hết tim ống là muốn máy đi lại
                    TT_HkTim(db, tr, t.Ten, delegate(Entity e, Dictionary<string, string> xd)
                    {
                        string dau = TT_HkXd(xd, "tuyen");              // ở quạt, TT_HkThayTuyen ghi
                        if (TT_HkLaTuyen(e, xd) && TT_HkXd(xd, "may") != "1" || dau != "" && (cu.Nhan.Count > 0 || dau != TT_HkDauTuyen(cu))) tay = true;
                        return false;
                    });
                tr.Commit();
            }
            string khoa = PhienHutKhoi.DauBanVe + "|" + t.Ten;
            bool giu = q != null && (tay || !ttHkQuatMay.TryGetValue(khoa, out cho) || Math.Max(Math.Abs(cho[0] - q[0] - g[0]), Math.Abs(cho[1] - q[1] - g[1])) > 0.005);
            if (giu) t.CachChonQuat = "Giữ quạt ở chỗ đang có trên bản vẽ, máy không chọn lại.";
            else if (tay) throw new System.Exception("tuyến tự vẽ của hệ này chưa có quạt: chạy PCCC_TT_HK_TUYEN để chỉ quạt");
            else q = TT_HkChonQuat(t, nen);
            t.Quat = q;
            y.Add(t.CachChonQuat);

            KqHk kq;
            PhienHutKhoi.LuuY.Clear();
            Point3d? goc = TT_HkBang(db, t.Ten).Count > 0 ? (Point3d?)null : TT_HkGocBang(db, bang, h, m);
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                if (!giu) TT_HkVeQuat(db, tr, TT_HkRa(q[0], q[1], m), m, t.Vung.Exists(v => v.ChoNgoai.Exists(c => c[0] == q[0] && c[1] == q[1])) ? "Quat" : "Truc dung");
                if (tay)
                {
                    kq = TT_HkVeLai(ed, db, tr, goc, 0, false);
                    y.Add("Tuyến của hệ này đã sửa tay (nét tự vẽ, nét máy bị kéo hay xoá, cỡ ống đổi): giữ nguyên, chỉ tính lại. Muốn máy đi ống lại từ đầu thì bấm Đề xuất tuyến.");
                }
                else
                {
                    PhienHutKhoi.Tho = TT_HkDoc(db, tr);
                    List<string> loi = new List<string>();
                    kq = TT_HkThayTuyen(ed, db, loi, goc, m);
                    if (kq == null) throw new System.Exception(string.Join("; ", loi)); // giao dịch bỏ: hình cũ của hệ còn nguyên
                }
                tr.Commit();
            }
            if (goc != null) bang.AddRange(TT_HkBang(db, t.Ten));
            if (!giu) ttHkQuatMay[khoa] = new double[] { q[0] + g[0], q[1] + g[1] };
            PhienHutKhoi.LuuY.InsertRange(0, y);
            ttHkLuuY[khoa] = new List<string>(PhienHutKhoi.LuuY);
            TomTatHe th = PhienHutKhoi.TomTat(kq);
            if (kq.Dong != null) { th.Html = PhienHutKhoi.GhiThuyetMinh(kq); th.Xlsx = PhienHutKhoi.GhiExcel(kq); }
            PhienHutKhoi.LuuHe();
            return th;
        }

        /// Dấu hình của tim ống, miệng (WCS, tới mm), không theo thứ tự vẽ: lượt sau khác đi là người dùng đã kéo nét, dời miệng, xoá bớt.
        static string TT_HkDauTuyen(ThoHk t)
        {
            Func<double, int, string> so = (x, i) => Math.Round((x + PhienHutKhoi.Goc[i]) * 1000 + 0.27).ToString("F0", CultureInfo.InvariantCulture); // 0,27: toạ độ chẵn nửa mm không rơi vào mép làm tròn
            IEnumerable<string> nd = t.Ong.Select(o => string.Join(" ", o.Select(p => so(p[0], 0) + "," + so(p[1], 1)))).Concat(t.Mieng.Select(g => so(g.X, 0) + "," + so(g.Y, 1) + "," + Hk.VietCo(g.Rong, g.Cao)));
            uint h = 2166136261;                                        // FNV-1a
            foreach (char c in string.Join(";", nd.OrderBy(s => s, StringComparer.Ordinal))) h = unchecked((h ^ c) * 16777619);
            return h.ToString("x8");
        }

        static bool TT_HkSat(double[] a, double[] b) { return DungTuyenHk.Cach(a[0], a[1], b[0], b[1]) <= 1e-3; }

        /// Chỗ đặt quạt của hệ đang ở trong phiên. Trục có chữ trước, không có mới xét hộp không chữ; đặt ở ranh thì chỉ đoạn giáp mặt ngoài, hết cách mới lấy ranh trong.
        static double[] TT_HkChonQuat(HeTd t, TT_NenHk nen)
        {
            List<double[]> truc = nen.Truc.Exists(p => t.Vung.Exists(v => DungTuyenHk.TrongVung(v.V, p[0], p[1]) || PhanLoaiHk.ToiRanh(v.V, p) <= TT_HK_GAN_TRUC)) ? nen.Truc : nen.Hop;
            string lyDo = "";
            double[] q = ChonQuatHk.Chon(t, truc, delegate(double[] p)
            {
                KiemEsc();
                List<string> l = new List<string>();
                PhienHutKhoi.Tho = new ThoHk { Quat = p };
                if (PhienHutKhoi.DeXuat(l) == null) { if (lyDo == "") lyDo = string.Join("; ", l); return double.NaN; }
                return PhienHutKhoi.Tinh().HCan;
            }, out t.CachChonQuat, delegate(double[] p)
            {
                PhienHutKhoi.Tho = new ThoHk { Quat = p };
                ThoHk th = PhienHutKhoi.DeXuat(new List<string>());
                List<double[]> o = th == null ? null : th.Ong.Find(x => x.Count > 2 && (TT_HkSat(x[0], p) || TT_HkSat(x[x.Count - 1], p)));
                return o == null ? null : TT_HkSat(o[0], p) ? o[1] : o[o.Count - 2];
            });
            if (q == null) throw new System.Exception(t.CachChonQuat + (lyDo == "" ? "" : " Lý do ở chỗ thử đầu tiên: " + lyDo));
            if (truc == nen.Hop && truc.Contains(q)) t.CachChonQuat += " Hộp này không có chữ, có thể là hộp kỹ thuật hoặc tủ chữa cháy âm tường.";
            return q;
        }

        /// Tên hệ đã dùng cho mặt bằng ngoài cửa sổ này (nhà khác cùng bản vẽ) ⇒ thêm số, không đè hệ kia.
        static string TT_HkTenTrong(Database db, string ten, double[] h, double m)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
                for (int i = 1; ; i++)
                {
                    string s = i == 1 ? ten : ten + "-" + i;
                    bool trong = false, ngoai = false;
                    TT_HkTim(db, tr, s, delegate(Entity e, Dictionary<string, string> xd)
                    {
                        double[] c = xd.ContainsKey("hk") ? TT_HkTam(e, m) : null;
                        if (c != null) if (TT_HkTrong(h, new Point2d(c[0] / m, c[1] / m))) trong = true; else ngoai = true;
                        return false;
                    });
                    if (trong || !ngoai) return s;
                }
        }

        static List<ObjectId> TT_HkBang(Database db, string ten)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                List<ObjectId> kq = TT_HkTim(db, tr, ten, (e, xd) => e is Table);
                tr.Commit();
                return kq;
            }
        }

        /// Hộp bao {x0, y0, x1, y1} của các hình đang hiện; hình không có hộp bao (nét vô hạn, block rỗng) thì bỏ.
        static List<double[]> TT_HkHopBao(Transaction tr, IEnumerable ids)
        {
            List<double[]> kq = new List<double[]>();
            foreach (ObjectId id in ids)
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null) continue;
                LayerTableRecord l = (LayerTableRecord)tr.GetObject(e.LayerId, OpenMode.ForRead);
                if (l.IsOff || l.IsFrozen) continue;
                try { Extents3d x = e.GeometricExtents; kq.Add(new double[] { x.MinPoint.X, x.MinPoint.Y, x.MaxPoint.X, x.MaxPoint.Y }); }
                catch (System.Exception) { }
            }
            return kq;
        }

        /// Góc trên trái của bảng kế tiếp trong hàng tạm dưới cửa sổ.
        static Point3d TT_HkGocBang(Database db, List<ObjectId> bang, double[] h, double m)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                double x = TT_HkHopBao(tr, bang).Select(b => b[2] + TT_HK_CACH_BANG / m).DefaultIfEmpty(h[0]).Max();
                tr.Commit();
                return new Point3d(x, h[1] - TT_HK_CACH_BANG / m, 0);
            }
        }

        /// Dời cả hàng bảng mới tới chỗ trống gần cửa sổ: không đè khung tên, bảng có sẵn, mặt bằng khác.
        static void TT_HkDoiBang(Database db, List<ObjectId> bang, double[] h, double m)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                List<double[]> b = TT_HkHopBao(tr, bang);
                if (b.Count == 0) return;
                double x0 = b.Min(p => p[0]), y0 = b.Min(p => p[1]);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead);
                double[] q = TongHopHk.ChoTrong(TT_HkHopBao(tr, ms.Cast<ObjectId>().Except(bang)), h, b.Max(p => p[2]) - x0, b.Max(p => p[3]) - y0, TT_HK_CACH_BANG / m);
                foreach (ObjectId id in bang) ((Entity)tr.GetObject(id, OpenMode.ForWrite)).TransformBy(Matrix3d.Displacement(new Vector3d(q[0] - x0, q[1] - y0, 0)));
                tr.Commit();
            }
        }

        /// Hệ lượt trước không còn vùng nào bật: xoá nét máy vẽ. Có nét người dùng tự vẽ thì để nguyên cả hệ.
        static void TT_HkBoHe(Database db, string ten, List<string> luuY)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                if (TT_HkTim(db, tr, ten, (e, xd) => TT_HkLaTuyen(e, xd) && TT_HkXd(xd, "may") != "1").Count > 0)
                {
                    luuY.Add("Hệ " + ten + " không còn vùng nào phải hút nhưng có nét người dùng tự vẽ: máy để nguyên trên bản vẽ.");
                    return;
                }
                if (TT_HkXoa(tr, TT_HkTim(db, tr, ten, (e, xd) => true)) > 0) luuY.Add("Đã xoá hệ " + ten + " của lượt trước: không còn vùng nào phải hút.");
                tr.Commit();
            }
            ttHkBoHe.Add(PhienHutKhoi.DauBanVe + "|" + ten);
        }

        /// Bảng tổng hợp ở bên phải bảng của hệ cuối; lượt sau trên cùng cửa sổ thay bảng cũ, tại chỗ.
        static void TT_HkVeTong(Database db, List<TomTatHe> he, double[] h, List<ObjectId> bang, double m)
        {
            string cua = string.Join(";", h.Select(x => SoVn.Inv(x * m, 2)));
            Point3d moi = TT_HkGocBang(db, bang, h, m);
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                Func<List<ObjectId>> tim = () => TT_HkTim(db, tr, TT_HK_TONG, (e, xd) => TT_HkXd(xd, "cua") == cua);
                List<Table> cu = tim().Select(id => (Table)tr.GetObject(id, OpenMode.ForRead)).ToList();
                Point3d goc = cu.Count > 0 ? cu[0].Position : moi;
                TT_HkXoa(tr, tim());
                if (he.Count > 0)
                {
                    Dictionary<string, string> dau = TT_HkDau("hkphu", TT_HK_TONG);
                    dau["cua"] = cua;
                    TT_VeCacBang(db, tr, new List<BangKq> { TongHopHk.Bang(he) }, goc, TT_HkCaoChu() / m, "PCCC_TT_BANG", dau);
                    if (cu.Count == 0) bang.AddRange(tim());
                }
                tr.Commit();
            }
        }

        // ---------- thay block ----------

        static void TT_HkThayBlockTay()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            TT_CanModel(ed);
            KiemDonVi(doc);
            PromptResult r = ed.GetString(new PromptStringOptions("\nVai trò của block (" + string.Join(", ", TT_HK_VAI_TRO) + "): "));
            if (r.Status != PromptStatus.OK) throw new System.Exception("đã huỷ, không đổi gì");
            string vt = r.StringResult.Trim().ToUpperInvariant(), bao;
            if (Array.IndexOf(TT_HK_VAI_TRO, vt) < 0) throw new System.Exception("không có vai trò \"" + vt + "\"");
            if (TT_HoiTu(ed, "Chọn block trên bản vẽ để thay, hay trả về block mẫu?", new string[] { "Chon", "Mau" }, "Chon") == "Mau") { TT_HkTraMau(vt); bao = "Đã trả " + vt + " về block mẫu."; }
            else
            {
                PromptSelectionOptions o = new PromptSelectionOptions();
                o.MessageForAdding = "\nChọn một block làm " + vt + ": ";
                o.SingleOnly = true;
                PromptSelectionResult s = ed.GetSelection(o, new SelectionFilter(new TypedValue[] { new TypedValue((int)DxfCode.Start, "INSERT") }));
                if (s.Status != PromptStatus.OK) throw new System.Exception("chưa chọn block nào, không đổi gì");
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    bao = TT_HkThayBlock(db, tr, s.Value.GetObjectIds()[0], vt);
                    tr.Commit();
                }
            }
            ed.WriteMessage("\n[TKPCCC] " + bao);
            TT_In(ed, "HK_BLOCK", "vai=" + vt + " ve_lai=" + TT_HkVeLaiMoiHe(doc));
            TT_MoUi(Hk.MA);
        }

        /// Vẽ lại phần phụ của mọi hệ đang giữ (block mới hiện ra), xong mở lại hệ đang làm. Trả số hệ.
        static int TT_HkVeLaiMoiHe(Document doc)
        {
            Editor ed = doc.Editor; Database db = doc.Database;
            if (PhienHutKhoi.Vung.Count == 0 || PhienHutKhoi.HeKhac() != "" || !TT_HkCungBanVe(doc)) return 0;
            string dang = PhienHutKhoi.TenHe();
            List<string> luuY = new List<string>(PhienHutKhoi.LuuY);
            PhienHutKhoi.LuuHe();
            List<string> ds = TT_HkDsHe();
            foreach (string ten in ds)
            {
                KiemEsc();
                PhienHutKhoi.MoHe(ten);
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    TT_HkVeLai(ed, db, tr, null, 0, false);
                    tr.Commit();
                }
                PhienHutKhoi.LuuHe();
            }
            PhienHutKhoi.MoHe(dang);
            foreach (string s in luuY) TT_HkNhac(s);
            return ds.Count;
        }

        /// Ảnh PNG của block đang dùng cho một vai trò, cho bảng Thay block. ten = tên block; không có block ⇒ null.
        public static string TT_HkAnhBlock(Document doc, string vaiTro, out string ten)
        {
            ten = "";
            string d = Path.Combine(Path.GetTempPath(), "TKPCCC_HK_ANH"), f = Path.Combine(d, vaiTro + ".png");
            Directory.CreateDirectory(d);
            using (doc.LockDocument())
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction()) // không Commit: chỉ để xem, không chép block vào bản vẽ
            {
                ObjectId id = TT_HkBlock(doc.Database, tr, vaiTro);
                if (id.IsNull) return null;
                BlockTableRecord b = (BlockTableRecord)tr.GetObject(id, OpenMode.ForRead);
                ten = b.Name;
                VeAnhBlock(tr, b, f, NenSang ? Gdi.Color.Black : Gdi.Color.White, MauLopBanVe());
            }
            return f;
        }
    }
}
