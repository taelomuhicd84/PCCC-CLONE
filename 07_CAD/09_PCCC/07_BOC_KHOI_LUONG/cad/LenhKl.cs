// Bóc khối lượng: lệnh PCCC_KHOILUONG, PCCC_KL_EXCEL, PCCC_KL_BANG, các hàm KL_* cho cửa sổ (../ui), thao tác spec "boc".
// Phần quét ở QuetKl.cs, gộp dòng ở KlTinh.cs; ở đây chỉ hỏi, giữ phiên theo bản vẽ, in, ghi file, vẽ bảng. Thiết kế: ../THIET_KE.md.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.KhoiLuong;
using TKPCCC.TinhToan;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        [CommandMethod("PCCC_KHOILUONG")] public void LenhKhoiLuong() { Chay(KL_LenhBoc); }
        [CommandMethod("PCCC_KL_EXCEL")] public void LenhKlExcel() { Chay(KL_LenhExcel); }
        [CommandMethod("PCCC_KL_BANG")] public void LenhKlBang() { Chay(KL_LenhBang); }

        // ---------- Phiên bóc: mỗi bản vẽ một phiên, nằm trong UserData của chính Document. Phần người dùng gõ cất thêm trong bản vẽ (KL_LuuSua) ----------

        const string KL_KHOA_PHIEN = "TKPCCC_KL", KL_DAU_BANG = "klbang", KL_KHOA_NOD = "TKPCCC_KHOI_LUONG";

        class NhoKl
        {
            public PhienKl P;
            public List<ObjectId> Chon;                 // người dùng chọn từng đối tượng; null = theo Khung
            public List<double[]> Khung;                // {x0, y0, x1, y1} WCS, bóc lại thì lấy cả đối tượng vẽ thêm trong khung; null = cả Model space
            public List<Khu> Khu = new List<Khu>();     // shortcut: đường bao chụp lúc chọn; người dùng sửa đường bao thì chạy lại PCCC_KHOILUONG
            public List<NetKl> Net, Ong; public List<DiemKl> Tb;
            public List<ThemKl> Them = new List<ThemKl>();    // phần cộng thêm của lần tính đang hiện, một tầng: gói gửi web chia số Dùng về khu
            public List<string> CbQuet = new List<string>();  // cảnh báo của bước quét, tách khỏi cảnh báo của bước tính để tính lại không in hai lần
            public string Dau = "", DauTinh = "", Nhac = "";  // dấu của bảng gán lúc quét, của quy ước lúc tính (KL_DauGan, KL_DauTinh); Nhac: phần cất trong bản vẽ hỏng, hoặc số gõ bị bỏ vì đổi vùng, giữ qua các lần bóc lại
        }

        /// KL_Quet đặt ba danh sách đã đưa vào KlDay.Them (klNet, klTb) và KlDay.ThemOng (klOng, klTb), để KL_TinhLai tính lại phần cộng thêm (đổi số tầng, cao tuyến, quy ước) mà không phải quét lại bản vẽ.
        static List<NetKl> klNet, klOng; static List<DiemKl> klTb;

        static NhoKl KL_Nho(Document doc) { return doc == null ? null : doc.UserData[KL_KHOA_PHIEN] as NhoKl; }

        /// Phiên bóc của bản vẽ đang hiện; null = chưa bóc.
        public static PhienKl KL_Phien()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            NhoKl n = KL_Nho(doc);
            if (n == null) return null;
            KL_GhiTen(doc, n.P); // có thể vừa lưu tên khác
            return n.P;
        }

        static void KL_GhiTen(Document doc, PhienKl p)
        {
            p.DuongDan = doc.Name; p.BanVe = Path.GetFileName(doc.Name);
            p.DuAn = Path.GetFileNameWithoutExtension(doc.Name); // luôn theo tên đang có: giữ tên cũ sau Save As thì web cộng cả hai bản vào một dự án
        }

        /// khung khác null: chỉ đối tượng chạm một khung; phần nằm ngoài của đối tượng đó KL_Boc bỏ sau khi quét.
        static List<ObjectId> KL_Model(Database db, List<double[]> khung)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                List<ObjectId> ds = ((BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead)).Cast<ObjectId>().ToList();
                if (khung != null) ds = ds.Where(delegate(ObjectId id) { Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity; return e != null && khung.Any(h => GiaoHop(e, h)); }).ToList();
                tr.Commit();
                return ds;
            }
        }

        /// Quét rồi tính. chon, khung: xem NhoKl. khai = số tầng, cao sàn, cao tuyến đã khai theo tên khu; cu = phiên cũ cần giữ số gõ tay (null = không).
        static NhoKl KL_Boc(Document doc, List<ObjectId> chon, List<double[]> khung, List<Khu> khu, List<KhuKl> khai, TuyChonKl tc, NhoKl cu)
        {
            NhoKl n = new NhoKl { Chon = chon, Khung = khung, Khu = khu, Dau = KL_DauGan(tc) };
            List<ObjectId> ids = chon == null ? KL_Model(doc.Database, khung) : chon.Where(id => id.IsValid && !id.IsErased).ToList();
            // Khung là khu không tên: món trong khung có Khu "" như khi không chia khu, món ngoài khung mang KHU_NGOAI nên bỏ được, kể cả món trong block lớn nằm vắt qua khung.
            bool theoKhung = khung != null && khu.Count == 0;
            klNet = null; klOng = null; klTb = null;
            n.P = KL_Quet(doc, ids, theoKhung ? khung.Select(h => KL_KhuHop("", h)).ToList() : khu, tc);
            n.Net = klNet; n.Ong = klOng; n.Tb = klTb; klNet = null; klOng = null; klTb = null;
            PhienKl p = n.P;
            p.TuyChon = tc; p.Luc = DateTime.Now.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            if (chon != null) p.Luc += ", đang bóc " + ids.Count + " đối tượng đã chọn"; else if (khung != null) p.Luc += ", chỉ trong " + khung.Count + " khung đã chọn"; // Excel, cửa sổ in nguyên câu này
            p.HeSoMet = HeSoMet(doc.Database); p.DonVi = TenDonVi(doc.Database);
            KL_GhiTen(doc, p);
            // Bước quét đã tính một lần với khu chưa khai: câu nào của bước tính thì bỏ, còn lại là cảnh báo của bước quét.
            List<string> cb = new List<string>();
            KL_TinhDong(n, cb, null);
            n.CbQuet = p.CanhBao.Except(cb).ToList();
            if (cu != null && cu.Nhac != "") n.CbQuet.Insert(0, n.Nhac = cu.Nhac);
            if (theoKhung)
            {
                p.Khu.Clear(); p.Mon.RemoveAll(m => m.Khu == KHU_NGOAI);
                foreach (List<NetKl> net in new[] { n.Net, n.Ong }) if (net != null) net.RemoveAll(x => x.Khu == KHU_NGOAI);
                if (n.Tb != null) n.Tb.RemoveAll(x => x.Khu == KHU_NGOAI);
            }
            foreach (KhuKl k in khai)
            {
                KhuKl co = p.Khu.FirstOrDefault(x => x.Ten == k.Ten);
                if (co == null) { p.Khu.Add(k); continue; }
                co.SoTang = k.SoTang; co.CaoSan = k.CaoSan; co.CaoTuyen = k.CaoTuyen;
            }
            KL_Tinh(n, cu == null ? null : cu.P.Dong);
            return n;
        }

        /// h = {x1, y1, x2, y2}; UCS xoay thì thêm bốn góc thật của ô người dùng bấm (KL_KhungGoc).
        static Khu KL_KhuHop(string ten, double[] h)
        {
            double[] g = h.Length > 4 ? h.Skip(4).ToArray() : new[] { h[0], h[1], h[2], h[1], h[2], h[3], h[0], h[3] };
            return new Khu { Ten = ten, Dinh = Enumerable.Range(0, 4).Select(i => new Point2d(g[2 * i], g[2 * i + 1])).ToList() };
        }

        /// Hộp bao của bốn góc WCS; ô nằm xiên thì kèm luôn bốn góc.
        static double[] KL_KhungGoc(Point3d[] g)
        {
            double[] h = { g.Min(p => p.X), g.Min(p => p.Y), g.Max(p => p.X), g.Max(p => p.Y) };
            double sai = 1e-6 * (h[2] - h[0] + h[3] - h[1]);
            bool thang = g.All(p => Math.Min(p.X - h[0], h[2] - p.X) <= sai && Math.Min(p.Y - h[1], h[3] - p.Y) <= sai);
            return thang ? h : h.Concat(g.SelectMany(p => new[] { p.X, p.Y })).ToArray();
        }

        /// Khu theo đường bao, không theo tên hay thứ tự bấm: hai đường bao khác nhau có thể cùng tên "Khu 1".
        static HashSet<string> KL_DauKhu(List<Khu> khu)
        {
            return new HashSet<string>(khu.Select(k => string.Join(" ", (k.Dinh == null ? new[] { k.Tam.X, k.Tam.Y, k.R } : k.Dinh.SelectMany(p => new[] { p.X, p.Y })).Select(v => v.ToString("F3", CultureInfo.InvariantCulture)).ToArray())));
        }

        /// Dấu của mọi thứ làm đổi kết quả quét ngoài bản vẽ: bảng gán, block thay, bảng layer mẫu, các ô bật tắt buộc quét lại. Quy ước, quy tắc chỉ cần tính lại nên không ở đây.
        static string KL_DauGan(TuyChonKl tc)
        {
            BoDuLieu d = KL_DuLieu();
            Func<Dictionary<string, string>, string[]> xep = t => t.Select(p => p.Key + "=" + p.Value).OrderBy(s => s, StringComparer.Ordinal).ToArray();
            return new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(new object[] { xep(d.GanLop), xep(d.GanBlock), xep(d.BlockThay), xep(d.VanTayThay), xep(DocAlias()), d.BlockGio,
                CaiDat.LopDay().Select(r => r[0] + "=" + r[5]).ToArray(), tc.MayDoan, tc.BoBangKyHieu, tc.KeLayerTat });
        }

        static string KL_DauTinh()
        {
            BoDuLieu d = KL_DuLieu();
            return string.Join("|", d.QuyUoc.Select(q => q.Tri.ToString("R", CultureInfo.InvariantCulture)).Concat(d.QuyTac.Select(q => q.Bat ? "1" : "0")).ToArray());
        }

        /// Phiên của bản vẽ đang hiện quét từ trước khi bảng gán, bảng layer hoặc ô bật tắt đổi (có thể đổi lúc đang ở bản vẽ khác): phải KL_BocLai mới dùng được số.
        public static bool KL_PhienCu()
        {
            NhoKl n = KL_Nho(AcApp.DocumentManager.MdiActiveDocument);
            return n != null && n.Dau != KL_DauGan(n.P.TuyChon);
        }

        /// Cửa sổ vừa làm việc có thể đổi chính bản vẽ này (thay block, đổi tên layer): coi phiên là cũ dù bảng gán không đổi.
        public static void KL_DanhDauCu()
        {
            NhoKl n = KL_Nho(AcApp.DocumentManager.MdiActiveDocument);
            if (n != null) n.Dau = "";
        }

        /// cu = các dòng đang mang số gõ tay, null = không có.
        static List<Dong> KL_TinhDong(NhoKl n, List<string> cb, List<Dong> cu)
        {
            BoDuLieu d = KL_DuLieu();
            PhienKl p = n.P;
            List<ThemKl> them = new List<ThemKl>();
            if (p.TuyChon.CongThem && n.Net != null)
            {
                them.AddRange(KlDay.Them(n.Net, n.Tb ?? new List<DiemKl>(), p.Khu, d, p.TuyChon, cb));
                if (n.Ong != null) them.AddRange(KlDay.ThemOng(n.Ong, n.Tb ?? new List<DiemKl>(), p.Khu, d, p.TuyChon, cb));
            }
            else if (p.TuyChon.CongThem) cb.Add("Bước quét không trả hình học dây: phần cộng thêm (đoạn đứng, chừa đầu, về tủ) chưa được tính.");
            List<Dong> kq = KlTinh.Gop(p.Mon, them, p.Khu, d, p.TuyChon, cb, cu);
            n.Them = them;
            return kq;
        }

        static void KL_Tinh(NhoKl n, List<Dong> cu)
        {
            List<string> cb = new List<string>();
            n.DauTinh = KL_DauTinh();
            n.P.Dong = KL_TinhDong(n, cb, cu);
            // Dòng thêm tay chép nguyên từ lần trước: đổi bộ hao hụt thì số máy của nó cũng đổi, số người dùng sửa riêng thì giữ.
            foreach (Dong x in n.P.Dong.Where(x => x.Cach == CachKl.Tay && KL_DuLieu().Tim(x.Ma) != null))
            {
                double h = KL_DongTay(x.Ma).HaoHut;
                if (x.HhRieng) x.SuaHh = true; else x.HaoHut = h;
                x.HaoHutMay = h;
            }
            string loi = KL_DuLieu().LoiRieng;
            n.P.CanhBao = (loi == "" ? new List<string>() : new List<string> { loi }).Concat(n.CbQuet).Concat(cb).Distinct().ToList();
        }

        /// Dòng thêm tay cho một mã trong danh mục, chưa có số: tên, đơn vị, mục in, hao hụt như dòng máy đo của mã đó (tính thử một món bằng chính KlTinh).
        public static Dong KL_DongTay(string ma)
        {
            NhoKl n = KL_Nho(AcApp.DocumentManager.MdiActiveDocument);
            TuyChonKl tc = new TuyChonKl { SuyRa = false, CongThem = false, OngGioM2 = n != null && n.P.TuyChon.OngGioM2 };
            Dong r = KlTinh.Gop(new List<Mon> { new Mon { Ma = ma, Sl = 1 } }, new List<ThemKl>(), new List<KhuKl>(), KL_DuLieu(), tc, new List<string>()).First(x => x.Ma.Equals(ma, StringComparison.OrdinalIgnoreCase));
            return new Dong { Muc = r.Muc, Ma = r.Ma, Ten = r.Ten, Dvt = r.Dvt, HaoHut = r.HaoHut, HaoHutMay = r.HaoHutMay, Cach = CachKl.Tay, Chot = 0 };
        }

        // ---------- Phần người dùng gõ, cất trong bản vẽ: Xrecord chữ ở NOD, khoá TKPCCC_KHOI_LUONG ----------

        static bool KL_GoDe(Dong x) { return x.Cach != CachKl.Tay && !(double.IsNaN(x.Chot) && double.IsNaN(x.ChotCu)); }

        /// Cất số gõ đè, hao hụt riêng, ghi chú, dòng thêm tay, khu, vùng bóc, lựa chọn vào bản vẽ đang mở. Gọi sau mỗi lần người dùng sửa, sau mỗi lần bóc lại; chưa sửa gì thì không đụng bản vẽ.
        public static string KL_LuuSua() { return KL_Khoa(KL_Cat); }

        static void KL_Cat(Document doc)
        {
            NhoKl n = KL_Nho(doc);
            if (n == null) return;
            string js = KL_VietSua(n);
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                if (js == KL_DocNod(tr, doc.Database)) return;
                DBDictionary nod = (DBDictionary)tr.GetObject(doc.Database.NamedObjectsDictionaryId, OpenMode.ForWrite);
                if (js == "") tr.GetObject(nod.GetAt(KL_KHOA_NOD), OpenMode.ForWrite).Erase();
                else
                {
                    Xrecord x;
                    if (nod.Contains(KL_KHOA_NOD)) x = (Xrecord)tr.GetObject(nod.GetAt(KL_KHOA_NOD), OpenMode.ForWrite);
                    else { x = new Xrecord(); nod.SetAt(KL_KHOA_NOD, x); tr.AddNewlyCreatedDBObject(x, true); }
                    using (ResultBuffer rb = new ResultBuffer())
                    {
                        for (int i = 0; i < js.Length; i += 250) rb.Add(new TypedValue((int)DxfCode.Text, js.Substring(i, Math.Min(250, js.Length - i))));
                        x.Data = rb;
                    }
                }
                tr.Commit();
            }
        }

        /// Lệnh U gỡ phần đã cất mà bảng vẫn hiện số gõ; lúc gõ số cũng có khi chưa cất được vì lệnh khác đang chạy. Cất lại ngay trước khi AutoCAD ghi file.
        static void KL_TruocLuu(object s, DatabaseIOEventArgs e)
        {
            Document doc = null;
            try
            {
                doc = AcApp.DocumentManager.GetDocument((Database)s);
                if (doc != null) using (doc.LockDocument()) KL_Cat(doc);
            }
            catch (System.Exception ex) { if (doc != null) doc.Editor.WriteMessage("\n[TKPCCC] Chưa cất được số bạn gõ ở bảng khối lượng vào bản vẽ: " + ex.Message); }
        }

        static void KL_DatPhien(Document doc, NhoKl n)
        {
            if (KL_Nho(doc) == null) doc.Database.BeginSave += KL_TruocLuu;
            doc.UserData[KL_KHOA_PHIEN] = n;
        }

        /// Chữ đang cất trong bản vẽ, "" = chưa có.
        static string KL_DocNod(Transaction tr, Database db)
        {
            DBDictionary nod = (DBDictionary)tr.GetObject(db.NamedObjectsDictionaryId, OpenMode.ForRead);
            if (!nod.Contains(KL_KHOA_NOD)) return "";
            Xrecord x = tr.GetObject(nod.GetAt(KL_KHOA_NOD), OpenMode.ForRead) as Xrecord;
            if (x == null) return " ";
            using (ResultBuffer rb = x.Data) return rb == null ? " " : string.Concat(rb.Cast<TypedValue>().Select(v => Convert.ToString(v.Value, CultureInfo.InvariantCulture)).ToArray());
        }

        static string KL_VietSua(NhoKl n)
        {
            Action<Dictionary<string, object>, string, double> so = (o, k, v) => { if (!double.IsNaN(v)) o[k] = v; }; // JSON không có NaN
            List<object> dong = new List<object>(), khu = new List<object>();
            foreach (Dong x in n.P.Dong.Where(x => x.Cach == CachKl.Tay || KL_GoDe(x) || x.HhRieng || x.GhiChu != ""))
            {
                Dictionary<string, object> o = new Dictionary<string, object> { { "muc", x.Muc }, { "ma", x.Ma }, { "qc", x.QuyCach }, { "ten", x.Ten }, { "dvt", x.Dvt }, { "cach", (int)x.Cach }, { "may", x.May + x.Them }, { "hh", x.HaoHut }, { "hh_may", x.HaoHutMay }, { "ghi", x.GhiChu } };
                so(o, "chot", x.Chot); so(o, "chot_cu", x.ChotCu); if (x.ChotCuDvt != "") o["chot_cu_dvt"] = x.ChotCuDvt; if (x.SuaHh) o["sua_hh"] = true;
                dong.Add(o);
            }
            foreach (Khu k in n.Khu)
            {
                KhuKl v = n.P.Khu.First(x => x.Ten == k.Ten);
                Dictionary<string, object> o = new Dictionary<string, object> { { "ten", k.Ten }, { "h", k.Handle }, { "so_tang", v.SoTang } };
                so(o, "cao_san", v.CaoSan); so(o, "cao_tuyen", v.CaoTuyen);
                if (k.Dinh != null) o["p"] = k.Dinh.SelectMany(p => new[] { p.X, p.Y }).ToArray(); else o["tron"] = new[] { k.Tam.X, k.Tam.Y, k.R };
                khu.Add(o);
            }
            Dictionary<string, object> tc = KL_VietTuyChon(n.P.TuyChon);
            if (dong.Count + khu.Count + tc.Count == 0) return "";
            Dictionary<string, object> goi = new Dictionary<string, object> { { "dong", dong }, { "khu", khu } };
            if (tc.Count > 0) goi["tuy_chon"] = tc;
            if (n.Khung != null) goi["khung"] = n.Khung;
            if (n.Chon != null) goi["chon"] = n.Chon.Where(id => id.IsValid && !id.IsErased).Select(id => id.Handle.ToString()).ToArray();
            // chỉ ASCII: DWG đời trước 2007 lưu chữ theo bảng mã, chữ Việt dài ra quá 255 byte một đoạn
            return Regex.Replace(new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(goi), "[^ -~]", m => "\\u" + ((int)m.Value[0]).ToString("x4", CultureInfo.InvariantCulture));
        }

        /// Chỉ các lựa chọn khác mặc định.
        static Dictionary<string, object> KL_VietTuyChon(TuyChonKl t)
        {
            TuyChonKl md = new TuyChonKl(); Dictionary<string, object> o = new Dictionary<string, object>();
            if (t.MayDoan != md.MayDoan) o["may_doan"] = t.MayDoan;
            if (t.BoBangKyHieu != md.BoBangKyHieu) o["bo_bang"] = t.BoBangKyHieu;
            if (t.KeLayerTat != md.KeLayerTat) o["layer_tat"] = t.KeLayerTat;
            if (t.CongThem != md.CongThem) o["cong_them"] = t.CongThem;
            if (t.SuyRa != md.SuyRa) o["suy_ra"] = t.SuyRa;
            if (t.OngGioM2 != md.OngGioM2) o["gio_m2"] = t.OngGioM2;
            if (t.Tach.Count > 0) o["tach"] = t.Tach.OrderBy(x => x, StringComparer.Ordinal).ToArray();
            if (!double.IsNaN(t.CaoTuyen)) o["cao_tuyen"] = t.CaoTuyen;
            return o;
        }

        static TuyChonKl KL_DocTuyChon(Dictionary<string, object> o)
        {
            TuyChonKl t = new TuyChonKl();
            t.MayDoan = LayCo(o, "may_doan", t.MayDoan); t.BoBangKyHieu = LayCo(o, "bo_bang", t.BoBangKyHieu); t.KeLayerTat = LayCo(o, "layer_tat", t.KeLayerTat);
            t.CongThem = LayCo(o, "cong_them", t.CongThem); t.SuyRa = LayCo(o, "suy_ra", t.SuyRa); t.OngGioM2 = LayCo(o, "gio_m2", t.OngGioM2); t.CaoTuyen = LaySo(o, "cao_tuyen", double.NaN);
            if (Lay(o, "tach") != null) foreach (object m in DS(o["tach"], "tach")) t.Tach.Add((string)m);
            return t;
        }

        /// Phiên của bản vẽ; chưa có thì dựng từ phần đã cất trong bản vẽ (chỉ có vùng, khu, dòng người dùng sửa: phải quét mới có số). null = chưa có gì.
        static NhoKl KL_NhoHoacNod(Document doc)
        {
            NhoKl n = KL_Nho(doc);
            if (n != null) return n;
            Database db = doc.Database; string js;
            using (Transaction tr = db.TransactionManager.StartTransaction()) { js = KL_DocNod(tr, db); tr.Commit(); }
            if (js == "") return null;
            n = new NhoKl { P = new PhienKl() };
            try
            {
                Dictionary<string, object> goi = (Dictionary<string, object>)new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.DeserializeObject(js);
                foreach (Dictionary<string, object> o in DS(goi["dong"], "dong"))
                    n.P.Dong.Add(new Dong { Muc = LayChu(o, "muc", ""), Ma = LayChu(o, "ma", ""), QuyCach = LayChu(o, "qc", ""), Ten = LayChu(o, "ten", ""), Dvt = LayChu(o, "dvt", ""), Cach = (CachKl)(int)LaySo(o, "cach", 0), May = LaySo(o, "may", 0),
                        HaoHut = LaySo(o, "hh", 0), HaoHutMay = LaySo(o, "hh_may", 0), SuaHh = LayCo(o, "sua_hh", false), GhiChu = LayChu(o, "ghi", ""), Chot = LaySo(o, "chot", double.NaN), ChotCu = LaySo(o, "chot_cu", double.NaN), ChotCuDvt = LayChu(o, "chot_cu_dvt", "") });
                foreach (Dictionary<string, object> o in DS(goi["khu"], "khu"))
                {
                    Khu k = new Khu { Ten = LayChu(o, "ten", ""), Handle = LayChu(o, "h", "") };
                    double[] p = DS(Lay(o, "p") ?? o["tron"], "p").Cast<object>().Select(D).ToArray();
                    if (Lay(o, "p") != null) k.Dinh = Enumerable.Range(0, p.Length / 2).Select(i => new Point2d(p[2 * i], p[2 * i + 1])).ToList(); else { k.Tam = new Point2d(p[0], p[1]); k.R = p[2]; }
                    n.Khu.Add(k);
                    n.P.Khu.Add(new KhuKl { Ten = k.Ten, Handle = k.Handle, SoTang = (int)LaySo(o, "so_tang", 1), CaoSan = LaySo(o, "cao_san", double.NaN), CaoTuyen = LaySo(o, "cao_tuyen", double.NaN) });
                }
                if (Lay(goi, "khung") != null) n.Khung = DS(goi["khung"], "khung").Cast<IList>().Select(h => h.Cast<object>().Select(D).ToArray()).ToList();
                if (Lay(goi, "tuy_chon") != null) n.P.TuyChon = KL_DocTuyChon((Dictionary<string, object>)goi["tuy_chon"]);
                if (Lay(goi, "chon") != null)
                {
                    n.Chon = new List<ObjectId>(); ObjectId id;
                    foreach (object h in DS(goi["chon"], "chon")) if (db.TryGetObjectId(new Handle(long.Parse((string)h, NumberStyles.HexNumber, CultureInfo.InvariantCulture)), out id)) n.Chon.Add(id);
                }
                return n;
            }
            catch (System.Exception ex)
            {
                return new NhoKl { P = new PhienKl(), Nhac = "Phần số gõ tay cất trong bản vẽ bị hỏng (" + ex.Message + "): đã bỏ qua, xem lại số gõ đè, ghi chú, khu." };
            }
        }

        // ---------- Dữ liệu: giữ trong bộ nhớ, file đổi giờ sửa thì đọc lại ----------

        static BoDuLieu klDl; static string klDau = ""; static int klLuc;

        static string KL_FileRieng
        {
            get
            {
                string d = Environment.GetEnvironmentVariable("TKPCCC_MAU_RIENG");
                return Path.Combine(string.IsNullOrEmpty(d) ? ThuMucBlockPccc : d, "mau_cua_toi.json");
            }
        }

        public static BoDuLieu KL_DuLieu()
        {
            if (klDl != null && (uint)unchecked(Environment.TickCount - klLuc) < 300) return klDl; // bộ đếm hỏi theo từng nét: không hỏi giờ file mỗi lần
            string vt = Path.Combine(ThuMuc, "vat_tu.json"), kl = Path.Combine(ThuMuc, "khoi_luong.json"), rieng = KL_FileRieng;
            foreach (string f in new[] { vt, kl })
                if (!File.Exists(f)) throw new FileNotFoundException("Thiếu " + f + " — chạy lại 07_CAD\\build.bat để chép dữ liệu bóc khối lượng.");
            string dau = string.Join("|", new[] { vt, kl, rieng, Path.Combine(Path.GetDirectoryName(rieng), "tu_dien_block.json") }
                .Select(f => f + "@" + File.GetLastWriteTimeUtc(f).Ticks.ToString(CultureInfo.InvariantCulture)).ToArray());
            if (klDl == null || dau != klDau)
            {
                BoDuLieu moi = BoDuLieu.Doc(vt, kl, rieng);
                // File đổi vì chính plugin vừa LuuRieng thì giữ đối tượng cũ: cửa sổ đang gắn từng quy ước vào ô lưới, thay đối tượng là lần sửa sau rơi mất.
                JavaScriptSerializer js = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                if (klDl == null || js.Serialize(moi) != js.Serialize(klDl)) klDl = moi;
                klDau = moi.LoiRieng == "" ? dau : ""; // đọc hụt (file đang bị khoá): lần gọi sau đọc lại, dù giờ file không đổi
            }
            klLuc = Environment.TickCount;
            return klDl;
        }

        // ---------- Hàm cho cửa sổ: ngữ cảnh ứng dụng, tự khoá bản vẽ, trả "" hoặc câu lỗi ----------

        static string KL_Khoa(Action<Document> viec)
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            if (doc == null) return "Chưa mở bản vẽ nào.";
            try { using (doc.LockDocument()) viec(doc); return ""; }
            catch (System.Exception ex) { return ex.Message; }
        }

        /// Quét lại đúng vùng, khu, lựa chọn của phiên đang có (chưa có phiên thì của lần cất trong bản vẽ), giữ số gõ tay; chưa có gì thì bóc cả bản vẽ. KL_PhienCu trả true thì gọi hàm này.
        public static string KL_BocLai() { return KL_Khoa(delegate(Document doc) { KL_QuetLai(doc); }); }

        static NhoKl KL_QuetLai(Document doc)
        {
            NhoKl c = KL_NhoHoacNod(doc), n = c == null ? KL_Boc(doc, null, null, new List<Khu>(), new List<KhuKl>(), new TuyChonKl(), null)
                : KL_Boc(doc, c.Chon, c.Khung, c.Khu, c.P.Khu, c.P.TuyChon, c);
            KL_DatPhien(doc, n);
            KL_Cat(doc);
            return n;
        }

        /// Tính lại từ món đã quét (đổi quy ước, quy tắc, số tầng, cao tuyến, tách / gộp dòng); không đụng bản vẽ.
        public static void KL_TinhLai()
        {
            NhoKl n = KL_Nho(AcApp.DocumentManager.MdiActiveDocument);
            if (n == null) return;
            try { KL_Tinh(n, n.P.Dong); }
            catch (System.Exception ex) { n.P.CanhBao.Insert(0, "Không tính lại được, số trên bảng là số trước khi sửa: " + ex.Message); }
        }

        /// Quy ước, quy tắc đổi lúc đang ở bản vẽ khác: tính lại phiên của bản vẽ đang hiện. Cửa sổ gọi trước khi nạp phiên.
        public static void KL_TinhMoi()
        {
            NhoKl n = KL_Nho(AcApp.DocumentManager.MdiActiveDocument);
            if (n != null && n.DauTinh != KL_DauTinh()) KL_TinhLai();
        }

        public static string KL_XuatExcel(out string file)
        {
            string f = "";
            string loi = KL_Khoa(delegate(Document doc)
            {
                if (KL_Nho(doc) == null) throw new System.Exception("Bản vẽ này chưa bóc khối lượng: bấm Bóc lại trước.");
                f = KL_GhiExcel(doc, KL_Phien());
            });
            file = f;
            return loi;
        }

        /// Tô sáng và phóng tới các đối tượng (handle ngoài cùng trong Model); trả số đối tượng còn trên bản vẽ.
        public static int KL_ChonVaPhong(List<string> handle)
        {
            int so = 0;
            KL_Khoa(delegate(Document doc)
            {
                Database db = doc.Database;
                List<ObjectId> ids = new List<ObjectId>();
                Extents3d hop = new Extents3d(); bool coHop = false;
                ObjectId ms = SymbolUtilityServices.GetBlockModelSpaceId(db);
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    foreach (string h in handle.Distinct())
                    {
                        long v; ObjectId id;
                        if (!long.TryParse(h, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out v) || !db.TryGetObjectId(new Handle(v), out id) || id.IsErased) continue;
                        Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                        if (e == null || e.OwnerId != ms) continue;
                        ids.Add(id);
                        try { if (coHop) hop.AddExtents(e.GeometricExtents); else { hop = e.GeometricExtents; coHop = true; } }
                        catch (System.Exception) { } // đối tượng rỗng: vẫn chọn, không kể khung
                    }
                    tr.Commit();
                }
                if (ids.Count == 0) return;
                if (Convert.ToInt32(AcApp.GetSystemVariable("TILEMODE")) == 0) AcApp.SetSystemVariable("TILEMODE", (short)1);
                if (coHop)
                    using (ViewTableRecord v = doc.Editor.GetCurrentView())
                    {
                        double[][] g = { WcsSangDcs(hop.MinPoint.X, hop.MinPoint.Y), WcsSangDcs(hop.MaxPoint.X, hop.MinPoint.Y), WcsSangDcs(hop.MaxPoint.X, hop.MaxPoint.Y), WcsSangDcs(hop.MinPoint.X, hop.MaxPoint.Y) };
                        double x0 = g.Min(p => p[0]), x1 = g.Max(p => p[0]), y0 = g.Min(p => p[1]), y1 = g.Max(p => p[1]), tl = v.Width / v.Height;
                        double cao = Math.Max(1.3 * Math.Max(y1 - y0, (x1 - x0) / tl), 5 / HeSoMet(db)); // chừa lề; một ký hiệu nhỏ thì khung cao 5 m
                        v.CenterPoint = new Point2d((x0 + x1) / 2, (y0 + y1) / 2);
                        v.Height = cao; v.Width = cao * tl;
                        doc.Editor.SetCurrentView(v);
                    }
                doc.Editor.SetImpliedSelection(ids.ToArray());
                so = ids.Count;
            });
            return so;
        }

        /// ma: mã vật tư, BoDuLieu.BO_QUA = đừng đếm, "" = bỏ gán. Chỉ ghi bảng gán: gán xong (cả loạt) cửa sổ gọi KL_BocLai.
        public static string KL_GanBlock(BlockLa b, string ma)
        {
            bool coGan = false;
            string loi = KL_Gan(ma, v => v.Dvt != "m" && v.Dvt != "m2", "đếm theo cái", delegate(BoDuLieu d, string m)
            {
                string khoa = b.VanTay == "" ? b.Khoa : b.Khoa + "|" + b.VanTay;
                if (m != "") { d.GanBlock[khoa] = m; return; }
                foreach (string k in d.GanBlock.Keys.Where(k => KL_Cung(k, khoa) || KL_Cung(k, b.Khoa) || b.TrangThai == "" && k.StartsWith(b.Ten + "|*|", StringComparison.OrdinalIgnoreCase)).ToList()) { d.GanBlock.Remove(k); coGan = true; }
            });
            if (loi == "" && string.IsNullOrEmpty(ma) && b.DaGan && !coGan)
                return "block này được tính theo thuộc tính MA_VT, theo tên hoặc theo block mẫu, không có gán riêng để bỏ. Không muốn tính thì bấm Không đếm, muốn mã khác thì bấm Chọn mã.";
            if (loi == "") { b.Ma = ma == BoDuLieu.BO_QUA ? "" : ma ?? ""; b.DaGan = !string.IsNullOrEmpty(ma); }
            return loi;
        }

        /// PCCC_GAN vừa gán tên (hoặc tên + trạng thái): các dòng gán của chính block đó ở cửa sổ khối lượng nhận cùng mã. Trả câu báo, "" = không có dòng nào che.
        static string KL_GanLenhGan(string ten, string loai, string ma)
        {
            Func<string, bool> cung = delegate(string k) { string[] p = k.Split('|'); return KL_Cung(p[0], ten) && (loai == null || p.Length > 1 && KL_Cung(p[1], loai)); };
            List<string> khoa = KL_DuLieu().GanBlock.Keys.Where(cung).ToList();
            if (khoa.Count == 0) return "";
            string loi = KL_Gan(ma, v => true, "", delegate(BoDuLieu d, string m) { foreach (string k in khoa) d.GanBlock[k] = m; });
            return loi == "" ? "Block này còn được gán ở cửa sổ Bóc khối lượng: đã đổi theo mã vừa gán." : "Block này đang gán mã khác ở cửa sổ Bóc khối lượng và số đó được dùng trước: " + loi;
        }

        public static string KL_GanLop(LopLa l, string ma)
        {
            string loi = KL_ThieuLop(l.Lop); // tên không còn trong bản vẽ thì khoá ghi ra chỉ làm sai bản vẽ khác
            if (loi == "") loi = KL_Gan(ma, v => v.Loai == "tuyen" || v.Nhom == "ong_gio", "đo theo mét", delegate(BoDuLieu d, string m)
            {
                d.GanLop.Remove(l.Khoa);
                if (m == "") d.GanLop.Remove(l.Lop); else d.GanLop[l.Khoa] = m;
            });
            if (loi == "") { l.Ma = ma == BoDuLieu.BO_QUA ? "" : ma ?? ""; l.DaGan = !string.IsNullOrEmpty(ma); }
            return loi;
        }

        static string KL_Gan(string ma, Func<VatTuKl, bool> hop, string kieu, Action<BoDuLieu, string> ghi)
        {
            try
            {
                BoDuLieu d = KL_DuLieu();
                ma = (ma ?? "").Trim();
                if (ma != "" && ma != BoDuLieu.BO_QUA)
                {
                    VatTuKl v = d.Tim(ma);
                    if (v == null) return "Không có mã " + ma + " trong danh mục vật tư.";
                    if (!hop(v)) return v.Ma + " (" + v.Ten + ") không phải mã " + kieu + ".";
                    ma = v.Ma;
                }
                if (d.LoiRieng != "") return d.LoiRieng;
                ghi(d, ma);
                try { d.LuuRieng(); } catch (System.Exception) { klDl = null; throw; } // chưa ghi được thì đọc lại file, không để bộ nhớ khác file
                return "";
            }
            catch (System.Exception ex) { return "Không ghi được bảng gán: " + ex.Message; }
        }

        const string KL_CHUNG = "CÔNG TRÌNH"; // phần không biết của khu nào, cùng tên cột với Excel

        /// Số Dùng của một dòng chia về từng khu: máy đo + cộng thêm của khu, tổng các khu bằng số Dùng. Số gõ đè không biết của khu nào nên chỉ giữ khu khi dòng có đúng một khu.
        static Dictionary<string, double> KL_ChiaKhu(NhoKl n, Dong x)
        {
            Dictionary<string, double> kq = new Dictionary<string, double>(); double c;
            foreach (KeyValuePair<string, double> k in x.TheoKhu) if (k.Value != 0) { string t = k.Key == "" ? KL_CHUNG : k.Key; kq.TryGetValue(t, out c); kq[t] = c + k.Value; }
            var them = n.Them.Where(t => t.Ma.Equals(x.Ma, StringComparison.OrdinalIgnoreCase))
                .Select(t => new { Khu = t.Khu == "" ? KL_CHUNG : t.Khu, Met = t.Met * n.P.Khu.Where(k => k.Ten == t.Khu).Select(k => Math.Max(1, k.SoTang)).DefaultIfEmpty(1).First() }).ToList();
            double tongThem = them.Sum(t => t.Met);
            if (x.Them > 0 && tongThem > 0) foreach (var t in them) { kq.TryGetValue(t.Khu, out c); kq[t.Khu] = c + t.Met * x.Them / tongThem; } // một mã nhiều dòng: chia theo phần thêm của dòng
            if (!double.IsNaN(x.Chot)) { string k = kq.Count == 1 ? kq.Keys.First() : KL_CHUNG; kq.Clear(); kq[k] = x.Dung; }
            double du = x.Dung - kq.Values.Sum();
            if (Math.Abs(du) > 1e-6) { kq.TryGetValue(KL_CHUNG, out c); kq[KL_CHUNG] = c + du; }
            return kq;
        }

        /// Gói JSON gửi web báo giá, cùng dạng với PCCC_BOC; mỗi mã một số bằng tổng cột Dùng của mã đó. nhac = tên các dòng không gửi được vì không có mã trong danh mục, "" = gửi đủ.
        public static string KL_GoiWeb(out string nhac)
        {
            nhac = "";
            KL_Phien(); // ghi lại tên bản vẽ
            NhoKl n = KL_Nho(AcApp.DocumentManager.MdiActiveDocument);
            if (n == null) throw new System.Exception("Bản vẽ này chưa bóc khối lượng.");
            PhienKl p = n.P; BoDuLieu d = KL_DuLieu();
            List<Dong> co = p.Dong.Where(x => !x.An && x.Dung > 0).ToList(), dong = co.Where(x => d.Tim(x.Ma) != null).ToList(), bo = co.Where(x => d.Tim(x.Ma) == null).ToList();
            if (bo.Count > 0) nhac = "Không gửi " + bo.Count + " dòng vì không có mã trong danh mục: " + string.Join(", ", bo.Select(x => x.Ten).ToArray()) + ".";
            if (dong.Count == 0) throw new System.Exception("Không có dòng nào để gửi. " + nhac);
            Dong khac = dong.FirstOrDefault(x => d.Tim(x.Ma).Dvt != x.Dvt);
            if (khac != null) throw new System.Exception("Dòng " + khac.Ten + " đang tính theo " + KL_Dvt(khac.Dvt) + ", web báo giá tính theo " + KL_Dvt(d.Tim(khac.Ma).Dvt) + ": đổi lại đơn vị rồi gửi.");
            Dictionary<string, object> goi = new Dictionary<string, object> { { "du_an", p.DuAn }, { "ban_ve", p.BanVe }, { "luc", DateTime.Now.ToString("o") },
                { "dong", DongJson(dong.GroupBy(x => x.Ma).ToDictionary(g => g.Key, g => g.Sum(x => x.Dung))) } };
            if (p.Khu.Count > 0)
            {
                var chia = dong.SelectMany(x => KL_ChiaKhu(n, x).Select(k => new { Khu = k.Key, x.Ma, Sl = k.Value })).ToList();
                goi["khu_vuc"] = p.CotKhu().Concat(new[] { KL_CHUNG }).Distinct().Where(k => k != KL_CHUNG || chia.Any(c => c.Khu == k))
                    .Select(k => new Dictionary<string, object> { { "ten", k }, { "dong", DongJson(chia.Where(c => c.Khu == k).GroupBy(c => c.Ma).ToDictionary(g => g.Key, g => g.Sum(c => c.Sl))) } }).ToList();
            }
            return new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(goi);
        }

        /// Trả "" hoặc câu lỗi; nhac: xem KL_GoiWeb.
        public static string KL_GuiWeb(out string nhac)
        {
            nhac = "";
            string url = (Environment.GetEnvironmentVariable("TKPCCC_URL") ?? "http://127.0.0.1:8787") + "/api/khoi-luong";
            try
            {
                string goi = KL_GoiWeb(out nhac);
                using (WebClient wc = new WebClient { Encoding = Encoding.UTF8 })
                {
                    wc.Headers[HttpRequestHeader.ContentType] = "application/json";
                    wc.UploadString(url, "POST", goi);
                }
                return "";
            }
            catch (WebException ex) { return "Không gửi được tới " + url + " (" + ex.Message + "): bật web (npm start) rồi bấm lại, số đã bóc còn nguyên."; }
            catch (System.Exception ex) { return ex.Message; }
        }

        /// Ảnh xem trước của block trong bản vẽ đang mở cho thẻ Gán block; "" = không vẽ được. Mỗi lần ghi đè cùng một file tạm: nơi gọi đọc xong ngay.
        public static string KL_AnhBlock(BlockLa b)
        {
            string f = Path.Combine(Path.GetTempPath(), "tkpccc_kl_" + System.Diagnostics.Process.GetCurrentProcess().Id + ".png");
            string loi = KL_Khoa(delegate(Document doc)
            {
                Dictionary<string, System.Drawing.Color> lop = MauLopBanVe();
                using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
                {
                    ObjectId id = ((BlockTable)tr.GetObject(doc.Database.BlockTableId, OpenMode.ForRead))[b.Ten];
                    long v; ObjectId dau;
                    // block động: định nghĩa ẩn danh của bản chèn mới đúng trạng thái đang thấy (handle là đối tượng ngoài cùng, block lồng thì tên khác)
                    if (b.Handle.Count > 0 && long.TryParse(b.Handle[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out v) && doc.Database.TryGetObjectId(new Handle(v), out dau) && !dau.IsErased)
                    {
                        BlockReference br = tr.GetObject(dau, OpenMode.ForRead) as BlockReference;
                        if (br != null && TenBlock(br, tr) == b.Ten) id = br.BlockTableRecord;
                    }
                    VeAnhBlock(tr, (BlockTableRecord)tr.GetObject(id, OpenMode.ForRead), f, MauChen("", lop), lop);
                    tr.Commit();
                }
            });
            return loi == "" ? f : "";
        }

        // ---------- Lệnh ----------

        static void KL_LenhBoc()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            string vung = TT_HoiTu(ed, "Bóc khối lượng ở đâu", new[] { "Tatca", "Chon", "Khu", "Doituong" }, "Tatca");
            KL_DocModel(ed, vung != "Tatca");
            List<ObjectId> chon = null; List<double[]> khung = null; List<Khu> khu = new List<Khu>(); List<KhuKl> khai = new List<KhuKl>();
            NhoKl cu = KL_NhoHoacNod(doc);
            if (vung == "Chon")
            {
                bool lai = cu != null && (cu.Khung != null || cu.Chon != null);
                Point3d[] goc; khung = new List<double[]>();
                while (TT_HoiKhung(ed, khung.Count > 0 ? "Góc thứ nhất của vùng kế tiếp <xong>: " : "Góc thứ nhất của vùng bóc" + (lai ? " <vùng lần trước>" : "") + ": ", out goc)) khung.Add(KL_KhungGoc(goc));
                if (khung.Count == 0)
                {
                    if (!lai) throw new System.Exception("chưa chọn vùng nào, dừng lệnh");
                    khung = cu.Khung; chon = cu.Chon;
                }
            }
            else if (vung == "Doituong")
            {
                PromptSelectionResult r = ed.GetSelection(new PromptSelectionOptions { MessageForAdding = "\nChọn từng đối tượng cần bóc (vẽ thêm thì phải chọn lại): " });
                if (r.Status != PromptStatus.OK) throw new System.Exception("chưa chọn đối tượng nào, dừng lệnh");
                chon = r.Value.GetObjectIds().ToList();
            }
            else if (vung == "Khu")
            {
                khu = ChonKhu(ed, doc.Database);
                if (khu.Count == 0) throw new System.Exception("chưa chọn đường bao kín nào, dừng lệnh");
                foreach (Khu k in khu) khai.Add(KL_HoiKhu(ed, k.Ten, cu == null ? null : cu.P.Khu.FirstOrDefault(x => x.Ten == k.Ten)));
            }
            TuyChonKl tc = cu == null ? new TuyChonKl() : cu.P.TuyChon;
            NhoKl n = KL_Boc(doc, chon, khung, khu, khai, tc, null);
            if (cu != null)
            {
                List<Dong> dong = cu.P.Dong, go = dong.Where(KL_GoDe).ToList();
                n.Nhac = KL_Nho(doc) == null ? cu.Nhac : ""; // câu kê số bị bỏ của lần đổi vùng trước hết hạn khi người dùng chọn vùng lại
                // Số gõ đè chỉ còn đúng khi bóc lại cùng vùng: bấm lại hai góc không bao giờ trùng khít, nên so các món vùng cũ và vùng mới bắt được lúc này.
                if (go.Count > 0 && !(KL_DauKhu(cu.Khu).SetEquals(KL_DauKhu(khu)) && (cu.Chon == null && cu.Khung == null && chon == null && khung == null
                    || new HashSet<string>(KL_Boc(doc, cu.Chon, cu.Khung, cu.Khu, new List<KhuKl>(), tc, null).P.Mon.Select(m => m.Handle)).SetEquals(n.P.Mon.Select(m => m.Handle)))))
                {
                    dong = dong.Select(x => x.Chep()).ToList();
                    foreach (Dong x in dong.Where(KL_GoDe)) { x.Chot = x.ChotCu = double.NaN; x.ChotCuDvt = ""; }
                    n.Nhac = "Vùng bóc khác lần trước nên bỏ các số bạn đã gõ ở cột Dùng: " + string.Join("; ", go.Select(x => KL_TenHang(x) + " = "
                        + So(double.IsNaN(x.Chot) ? x.ChotCu : x.Chot) + " " + KL_Dvt(double.IsNaN(x.Chot) ? x.ChotCuDvt : x.Dvt)).ToArray()) + ". Dòng thêm tay, ghi chú, hao hụt sửa riêng vẫn giữ.";
                }
                if (n.Nhac != "") n.CbQuet.Insert(0, n.Nhac);
                KL_Tinh(n, dong);
            }
            KL_DatPhien(doc, n);
            KL_In(ed, n.P);
            string loi = KL_LuuSua();
            if (loi != "") ed.WriteMessage("\n[TKPCCC] Chưa cất được phần bạn gõ vào bản vẽ: " + loi);
            if (!TT_GoiUi("TKPCCC.KhoiLuong.CuaSoKhoiLuong", "Mo", "", "cửa sổ Bóc khối lượng"))
                ed.WriteMessage("\n[TKPCCC] Xuất Excel: PCCC_KL_EXCEL. Chèn bảng vào bản vẽ: PCCC_KL_BANG.");
        }

        /// Bản vẽ hay được lưu ở thẻ layout: khối lượng vẫn đọc ở Model. sang = phải chọn trên bản vẽ nên chuyển hẳn sang thẻ Model.
        static void KL_DocModel(Editor ed, bool sang)
        {
            if (!KL_OLayout(ed.Document.Database)) return;
            if (sang) AcApp.SetSystemVariable("TILEMODE", (short)1);
            ed.WriteMessage("\n[TKPCCC] " + KL_DANG_LAYOUT + (sang ? " Đã chuyển sang thẻ Model." : ""));
        }
        const string KL_DANG_LAYOUT = "Bản vẽ đang ở thẻ layout: khối lượng lấy ở Model.";
        static bool KL_OLayout(Database db) { return db.CurrentSpaceId != SymbolUtilityServices.GetBlockModelSpaceId(db); }

        /// Một dòng cho mỗi khu: "số tầng; cao sàn; cao tuyến". Enter = số đang ghi trong ngoặc nhọn.
        static KhuKl KL_HoiKhu(Editor ed, string ten, KhuKl cu)
        {
            KhuKl md = cu ?? new KhuKl { Ten = ten, SoTang = KL_SoTang(ten) };
            for (int lan = 0; lan < 5; lan++)
            {
                PromptResult r = ed.GetString(new PromptStringOptions("\nKhu \"" + ten + "\": số tầng giống nhau; cao độ sàn (m); dây, ống cách sàn (m) <" + md.SoTang + "; "
                    + KL_SoHoac(md.CaoSan) + "; " + KL_SoHoac(md.CaoTuyen) + ">: ") { AllowSpaces = true });
                if (r.Status != PromptStatus.OK) throw new System.Exception("đã huỷ, bản vẽ không đổi");
                KhuKl k = new KhuKl { Ten = ten, SoTang = md.SoTang, CaoSan = md.CaoSan, CaoTuyen = md.CaoTuyen };
                string[] o = r.StringResult.Split(';').Select(x => x.Trim()).ToArray();
                string loi = o.Length > 3 ? "chỉ nhận ba số cách nhau bằng dấu chấm phẩy" : "", l;
                if (loi == "" && o[0] != "" && (!int.TryParse(o[0], out k.SoTang) || k.SoTang < 1)) loi = "số tầng phải là số nguyên từ 1";
                if (loi == "" && o.Length > 1 && o[1] != "" && double.IsNaN(k.CaoSan = SoVn.DocSoCote(o[1]))) loi = "không đọc được cao độ sàn \"" + o[1] + "\"";
                if (loi == "" && o.Length > 2 && o[2] != "") { k.CaoTuyen = SoVn.DocO(o[2], "m", out l); loi = l != "" ? l : k.CaoTuyen <= 0 ? "dây, ống cách sàn phải lớn hơn 0" : ""; }
                if (loi == "") return k;
                ed.WriteMessage("\n[TKPCCC] " + loi + ". Nhập lại, vd \"3; 7,2; 3,2\".");
            }
            throw new System.Exception("nhập sai 5 lần, dừng lệnh");
        }

        static string KL_SoHoac(double x) { return double.IsNaN(x) ? "chưa biết" : So(x); }

        /// "TẦNG 2-4", "Tầng 5 đến 12" là 3, 8 tầng giống nhau; tên khác thì 1.
        static int KL_SoTang(string ten)
        {
            Match m = Regex.Match(BoDau(ten), @"\btang\s*(\d{1,3})\s*(?:-|–|÷|~|>|den|toi)+\s*(?:tang\s*)?(\d{1,3})\b");
            int n = m.Success ? int.Parse(m.Groups[2].Value) - int.Parse(m.Groups[1].Value) + 1 : 1;
            return Math.Max(1, n);
        }

        static void KL_LenhExcel()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            NhoKl n = KL_CanPhien(doc);
            doc.Editor.WriteMessage("\n[TKPCCC] XLSX " + KL_GhiExcel(doc, n.P));
            if (n.P.FileCat != "") doc.Editor.WriteMessage("\n[TKPCCC] File cũ bạn đã sửa được cất thành " + n.P.FileCat);
        }

        static void KL_LenhBang()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor; Database db = doc.Database;
            NhoKl n = KL_CanPhien(doc);
            KL_DocModel(ed, true);
            bool enter;
            Point3d goc = TT_HoiDiem(ed, "Điểm chèn bảng (góc trên trái): ", false, out enter);
            double cao = 0.25 / HeSoMet(db); // chữ in 2,5 mm ở tỉ lệ 1/100, như PCCC_BANG
            cao = TT_HoiSo(ed, "Chiều cao chữ (đơn vị bản vẽ) <" + SoVn.VietGon(cao, 6) + ">: ", "", cao, false, 1e-6, double.NaN);
            int xoa;
            using (Transaction tr = db.TransactionManager.StartTransaction()) { xoa = KL_VeBang(db, tr, n.P, goc, cao); tr.Commit(); }
            ed.WriteMessage("\n[TKPCCC] KL_BANG dong=" + n.P.Dong.Count(d => !d.An) + " xoa=" + xoa);
        }

        /// Luôn bóc lại (giữ số gõ): bản vẽ có thể đã đổi từ lần bóc trước. Chưa bóc lần nào thì in cả bảng, khỏi bắt người dùng chạy hai lệnh.
        static NhoKl KL_CanPhien(Document doc)
        {
            bool moi = KL_Nho(doc) == null;
            KL_DocModel(doc.Editor, false);
            NhoKl n = KL_QuetLai(doc);
            if (moi) KL_In(doc.Editor, n.P);
            else doc.Editor.WriteMessage("\n[TKPCCC] Đã bóc lại lúc " + n.P.Luc + ": " + n.P.Dong.Count(d => !d.An) + " dòng, " + n.P.CanhBao.Count + " cảnh báo.");
            return n;
        }

        /// "Hao hụt ống thép khi đặt hàng" thành "ống thép".
        static string KL_TenGon(string ten) { return Regex.Replace(ten, @"^\s*hao hụt\s+|\s+khi đặt hàng|\s*\(.*$", "", RegexOptions.IgnoreCase); }

        static string KL_TenHang(Dong d) { return KlXlsx.TenHang(d, KL_DuLieu()); }
        static string KL_Dvt(string dvt) { return dvt == "m2" ? "m²" : dvt == "m3" ? "m³" : dvt; }

        static void KL_In(Editor ed, PhienKl p)
        {
            List<Dong> dong = p.Dong.Where(d => !d.An).ToList();
            ed.WriteMessage("\n[TKPCCC] KHOI_LUONG don_vi=" + p.DonVi + " he_so=" + p.HeSoMet.ToString(CultureInfo.InvariantCulture) + " mon=" + p.Mon.Count + " dong=" + dong.Count
                + " may_doan=" + dong.Count(d => d.Ngo) + " canh_bao=" + p.CanhBao.Count);
            BoDuLieu dl = KL_DuLieu();
            ed.WriteMessage("\n  Hao hụt: " + BoDuLieu.TenBoHaoHut(dl.BoHaoHut) + " (" + string.Join(", ", dl.QuyUoc.Where(q => !double.IsNaN(q.DinhMuc)).Select(q => KL_TenGon(q.Ten) + " " + So(q.Tri) + " %").ToArray())
                + "), chỉ nhân vào cột Đặt hàng. Đổi bộ ở thẻ Quy ước.");
            foreach (KhuKl k in p.Khu)
                ed.WriteMessage("\n  Khu \"" + k.Ten + "\": " + k.SoTang + " tầng giống nhau, cao sàn " + KL_SoHoac(k.CaoSan) + ", dây ống cách sàn " + KL_SoHoac(k.CaoTuyen));
            string muc = null;
            foreach (Dong d in dong)
            {
                if (d.Muc != muc) { muc = d.Muc; ed.WriteMessage("\n  " + KL_DuLieu().TenMuc(muc).ToUpper(CultureInfo.GetCultureInfo("vi-VN"))); }
                ed.WriteMessage("\n    " + d.Ma.PadRight(16) + So(d.Dung).PadLeft(10) + " " + KL_Dvt(d.Dvt).PadRight(5) + KL_TenHang(d) + (KL_GhiChu(d) == "" ? "" : "  [" + KL_GhiChu(d) + "]"));
            }
            if (dong.Count == 0) ed.WriteMessage("\n  Không thấy thiết bị, ống, dây nào nhận được mã: gán block bằng PCCC_KL_BLOCK, gán layer bằng PCCC_KL_LAYER.");
            foreach (string c in p.CanhBao) ed.WriteMessage("\n  Chú ý: " + c);
        }

        static string KL_GhiChu(Dong d)
        {
            List<string> s = new List<string>();
            if (!double.IsNaN(d.Chot)) s.Add("số gõ tay, máy ra " + So(d.May + d.Them));
            else if (d.Them != 0) s.Add("đo " + So(d.May) + " + thêm " + So(d.Them));
            if (d.Ngo) s.Add("máy đoán");
            if (d.Cach == CachKl.SuyRa) s.Add("suy ra");
            if (d.M2 > 0) s.Add(So(d.M2) + " m²");
            if (d.GhiChu != "") s.Add(d.GhiChu);
            return string.Join("; ", s.ToArray());
        }

        /// Ghi cạnh bản vẽ; chưa lưu, hoặc thư mục bản vẽ chỉ đọc thì vào TT_ThuMucKetQua. File cũ người dùng đã sửa thì cất riêng, đường dẫn ở p.FileCat.
        static string KL_GhiExcel(Document doc, PhienKl p)
        {
            byte[] b = KlXlsx.Tao(p, KL_DuLieu());
            string ten = Path.GetFileNameWithoutExtension(doc.Name) + "_KHOI_LUONG";
            string kq = TT_ThuMucKetQua(doc.Database), canh = Path.IsPathRooted(doc.Name) && File.Exists(doc.Name) ? Path.GetDirectoryName(doc.Name) : kq;
            try { return KL_GhiFile(canh, ten, b, out p.FileCat); }
            catch (UnauthorizedAccessException) { if (canh == kq) throw; return KL_GhiFile(kq, ten, b, out p.FileCat); }
        }

        /// Excel, LibreOffice lưu lại là thêm docProps/… vào file, bản plugin ghi thì không có. Không mở được như file zip cũng coi là của người dùng.
        static bool KL_DaSuaTay(string f, byte[] banMoi)
        {
            Func<Stream, string> muc = s => { using (ZipArchive z = new ZipArchive(s, ZipArchiveMode.Read)) return string.Join("|", z.Entries.Select(e => e.FullName).ToArray()); };
            try { using (FileStream cu = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) using (MemoryStream m = new MemoryStream(banMoi)) return muc(cu) != muc(m); }
            catch (InvalidDataException) { return true; }
        }

        static string KL_GhiFile(string thuMuc, string ten, byte[] b, out string cat)
        {
            cat = "";
            string f = Path.Combine(thuMuc, ten + ".xlsx");
            try
            {
                if (File.Exists(f) && KL_DaSuaTay(f, b))
                {
                    string goc = Path.Combine(thuMuc, ten + "_cu_" + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture)), moi = goc + ".xlsx";
                    for (int i = 2; File.Exists(moi); i++) moi = goc + "_" + i + ".xlsx"; // hai lần xuất trong một giây
                    File.Move(f, moi);
                    cat = moi;
                }
                File.WriteAllBytes(f, b);
                return f;
            }
            catch (IOException ex)
            {
                int ma = ex.HResult & 0xFFFF;
                if (ma != 32 && ma != 33) throw; // sharing / lock violation
                throw new System.Exception("file " + f + " đang mở trong Excel: đóng lại rồi xuất lần nữa. Số đã bóc và số gõ tay còn nguyên.");
            }
        }

        /// Xoá bảng khối lượng cũ rồi vẽ bảng mới; trả số bảng đã xoá.
        static int KL_VeBang(Database db, Transaction tr, PhienKl p, Point3d goc, double cao)
        {
            BoDuLieu dl = KL_DuLieu();
            List<string> khu = p.Khu.Count == 0 ? new List<string>() : p.CotKhu();
            BangKq b = new BangKq { Ten = "BẢNG KHỐI LƯỢNG PCCC", HoSo = true };
            b.Cot = new[] { "STT", "TÊN HÀNG HOÁ, QUY CÁCH", "ĐVT" }.Concat(khu).Concat(new[] { "KHỐI LƯỢNG", "ĐẶT HÀNG", "GHI CHÚ" }).ToArray();
            string muc = null; int iMuc = 0, stt = 0;
            foreach (Dong d in p.Dong.Where(x => !x.An))
            {
                if (d.Muc != muc) { muc = d.Muc; stt = 0; b.Them(MucDat.ThongTin, ((char)('A' + iMuc++)).ToString(), dl.TenMuc(muc).ToUpper(CultureInfo.GetCultureInfo("vi-VN"))); }
                b.Them(d.Ngo ? MucDat.CanhBao : MucDat.ThongTin, new[] { (++stt).ToString(CultureInfo.InvariantCulture), KL_TenHang(d), KL_Dvt(d.Dvt) }
                    .Concat(khu.Select(k => d.TheoKhu.ContainsKey(k) ? So(d.TheoKhu[k]) : "")).Concat(new[] { So(d.Dung), So(d.DatHang), KL_GhiChu(d) }).ToArray());
            }
            if (stt == 0) throw new System.Exception("chưa có dòng khối lượng nào để lập bảng");
            int xoa = TT_XoaTheoDau(db, tr, KL_DAU_BANG, "1");
            TT_VeCacBang(db, tr, new List<BangKq> { b }, goc, cao, "PCCC_TT_BANG", new Dictionary<string, string> { { KL_DAU_BANG, "1" } });
            return xoa;
        }

        // ---------- Thao tác spec ----------

        /// "boc" {hop, khu:[{ten, hop, so_tang, cao_san, cao_tuyen}], excel, p, cao}: bóc đủ hệ, trả ở "doc". Không đụng phiên người dùng đang mở trong cửa sổ (số gõ tay của họ còn nguyên).
        static void OpBoc(GoiSpec g, Dictionary<string, object> o)
        {
            object p = Lay(o, "p");
            Point3d goc = p == null ? Point3d.Origin : P(g, p, "p");
            double cao = LaySo(o, "cao", 0.25 / HeSoMet(g.Db));
            if (cao <= 0) throw new System.Exception("boc: \"cao\" phải > 0");
            double[] hop = HopOp(g, o);
            List<Khu> khu = new List<Khu>(); List<KhuKl> khai = new List<KhuKl>();
            if (Lay(o, "khu") != null)
                foreach (object x in DS(o["khu"], "khu"))
                {
                    Dictionary<string, object> k = x as Dictionary<string, object>;
                    double[] h = k == null ? null : HopOp(g, k);
                    string ten = k == null ? "" : LayChu(k, "ten", "").Trim();
                    if (h == null || ten == "" || khu.Any(y => y.Ten == ten)) throw new System.Exception("boc: mỗi khu cần \"ten\" (không trùng nhau) và \"hop\":[x1,y1,x2,y2]");
                    KhuKl kh = new KhuKl { Ten = ten, SoTang = (int)LaySo(k, "so_tang", KL_SoTang(ten)), CaoSan = LaySo(k, "cao_san", double.NaN), CaoTuyen = LaySo(k, "cao_tuyen", double.NaN) };
                    if (kh.SoTang < 1) throw new System.Exception("boc: \"so_tang\" của khu \"" + ten + "\" phải từ 1");
                    khai.Add(kh);
                    khu.Add(KL_KhuHop(ten, h));
                }
            NhoKl n = KL_Boc(g.Doc, null, hop == null ? null : new List<double[]> { hop }, khu, khai, new TuyChonKl(), null);
            PhienKl ph = n.P;
            if (KL_OLayout(g.Db)) ph.CanhBao.Insert(0, KL_DANG_LAYOUT);
            List<object> dong = new List<object>();
            foreach (Dong d in ph.Dong.Where(x => !x.An))
            {
                Dictionary<string, object> r = new Dictionary<string, object> { { "muc", d.Muc }, { "ma", d.Ma }, { "ten", d.Ten }, { "dvt", d.Dvt }, { "dung", Math.Round(d.Dung, 3) }, { "dat", Math.Round(d.DatHang, 3) }, { "cach", d.Cach.ToString() } };
                if (d.QuyCach != "") r["quy_cach"] = d.QuyCach;
                if (d.Them != 0) { r["may"] = Math.Round(d.May, 3); r["them"] = Math.Round(d.Them, 3); }
                if (d.M2 > 0) r["m2"] = Math.Round(d.M2, 3);
                if (khu.Count > 0) r["khu"] = d.TheoKhu.ToDictionary(x => x.Key, x => (object)Math.Round(x.Value, 3));
                if (d.Ngo) r["may_doan"] = true;
                dong.Add(r);
            }
            Dictionary<string, object> kq = new Dictionary<string, object> { { "gi", "boc" }, { "don_vi", ph.DonVi }, { "he_so", ph.HeSoMet }, { "mon", ph.Mon.Count }, { "dong", dong }, { "canh_bao", ph.CanhBao } };
            if (khai.Count > 0) kq["khu"] = ph.Khu.Select(k => k.Ten + ": " + k.SoTang + " tầng").ToList();
            // Layer, block chưa có mã: trả gọn để biết còn sót gì, xếp nhiều trước.
            if (ph.Lop.Any(l => l.Ma == "")) kq["layer_la"] = ph.Lop.Where(l => l.Ma == "").OrderByDescending(l => l.Met).Take(15).Select(l => l.Khoa + ": " + So(l.Met) + " m").ToList();
            if (ph.Block.Any(b => b.Ma == "")) kq["block_la"] = ph.Block.Where(b => b.Ma == "").OrderByDescending(b => b.So).Take(15).Select(b => b.Khoa + ": " + b.So).ToList();
            g.KqDoc.Add(kq);
            if (p != null) { g.Xoa += KL_VeBang(g.Db, g.Tr, ph, goc, cao); g.Ve++; }
            if (LayCo(o, "excel", false)) { kq["excel"] = KL_GhiExcel(g.Doc, ph); if (ph.FileCat != "") kq["excel_cu"] = ph.FileCat; }
        }
    }
}
