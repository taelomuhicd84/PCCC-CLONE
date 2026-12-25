// Bóc khối lượng: lệnh PCCC_KHOILUONG, PCCC_KL_EXCEL, PCCC_KL_BANG, các hàm KL_* cho cửa sổ (../ui), thao tác spec "boc".
// Phần quét ở QuetKl.cs, gộp dòng ở KlTinh.cs; ở đây chỉ hỏi, giữ phiên theo bản vẽ, in, ghi file, vẽ bảng. Thiết kế: ../THIET_KE.md.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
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

        // ---------- Phiên bóc: mỗi bản vẽ một phiên, nằm trong UserData của chính Document nên đóng bản vẽ là hết ----------

        const string KL_KHOA_PHIEN = "TKPCCC_KL", KL_DAU_BANG = "klbang";

        class NhoKl
        {
            public PhienKl P;
            public List<ObjectId> Chon;                 // null = cả Model space (bóc lại thì lấy cả đối tượng vẽ thêm)
            public List<Khu> Khu = new List<Khu>();     // shortcut: đường bao chụp lúc chọn; người dùng sửa đường bao thì chạy lại PCCC_KHOILUONG
            public List<NetKl> Net, Ong; public List<DiemKl> Tb;
            public List<ThemKl> Them = new List<ThemKl>();    // phần cộng thêm của lần tính đang hiện, một tầng: gói gửi web chia số Dùng về khu
            public List<string> CbQuet = new List<string>();  // cảnh báo của bước quét, tách khỏi cảnh báo của bước tính để tính lại không in hai lần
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
            if (p.DuAn == "") p.DuAn = Path.GetFileNameWithoutExtension(doc.Name);
        }

        static List<ObjectId> KL_Model(Database db)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                List<ObjectId> ds = ((BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead)).Cast<ObjectId>().ToList();
                tr.Commit();
                return ds;
            }
        }

        /// Quét rồi tính. khai = số tầng, cao sàn, cao tuyến đã khai theo tên khu; cu = phiên cũ cần giữ số gõ tay (null = không).
        static NhoKl KL_Boc(Document doc, List<ObjectId> chon, List<Khu> khu, List<KhuKl> khai, TuyChonKl tc, PhienKl cu)
        {
            NhoKl n = new NhoKl { Chon = chon, Khu = khu };
            klNet = null; klOng = null; klTb = null;
            n.P = KL_Quet(doc, chon == null ? KL_Model(doc.Database) : chon.Where(id => id.IsValid && !id.IsErased).ToList(), khu, tc);
            n.Net = klNet; n.Ong = klOng; n.Tb = klTb; klNet = null; klOng = null; klTb = null;
            PhienKl p = n.P;
            p.TuyChon = tc; p.Luc = DateTime.Now.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            p.HeSoMet = HeSoMet(doc.Database); p.DonVi = TenDonVi(doc.Database);
            if (cu != null) p.DuAn = cu.DuAn;
            KL_GhiTen(doc, p);
            // Bước quét đã tính một lần với khu chưa khai: câu nào của bước tính thì bỏ, còn lại là cảnh báo của bước quét.
            List<string> cb = new List<string>();
            KL_TinhDong(n, cb, null);
            n.CbQuet = p.CanhBao.Except(cb).ToList();
            foreach (KhuKl k in khai)
            {
                KhuKl co = p.Khu.FirstOrDefault(x => x.Ten == k.Ten);
                if (co == null) { p.Khu.Add(k); continue; }
                co.SoTang = k.SoTang; co.CaoSan = k.CaoSan; co.CaoTuyen = k.CaoTuyen;
            }
            KL_Tinh(n, cu == null ? null : cu.Dong);
            return n;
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
            n.P.Dong = KL_TinhDong(n, cb, cu);
            string loi = KL_DuLieu().LoiRieng;
            n.P.CanhBao = (loi == "" ? new List<string>() : new List<string> { loi }).Concat(n.CbQuet).Concat(cb).Distinct().ToList();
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
                klDau = dau;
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

        /// Quét lại đúng vùng, khu, lựa chọn của phiên đang có, giữ số gõ tay; chưa có phiên thì bóc cả bản vẽ. Đổi gán block, layer hoặc MayDoan, BoBangKyHieu, KeLayerTat thì gọi hàm này.
        public static string KL_BocLai()
        {
            return KL_Khoa(delegate(Document doc)
            {
                NhoKl c = KL_Nho(doc);
                doc.UserData[KL_KHOA_PHIEN] = c == null ? KL_Boc(doc, null, new List<Khu>(), new List<KhuKl>(), new TuyChonKl(), null)
                    : KL_Boc(doc, c.Chon, c.Khu, c.P.Khu, c.P.TuyChon, c.P);
            });
        }

        /// Tính lại từ món đã quét (đổi quy ước, quy tắc, số tầng, cao tuyến, tách / gộp dòng); không đụng bản vẽ.
        public static void KL_TinhLai()
        {
            NhoKl n = KL_Nho(AcApp.DocumentManager.MdiActiveDocument);
            if (n == null) return;
            try { KL_Tinh(n, n.P.Dong); }
            catch (System.Exception ex) { n.P.CanhBao.Insert(0, "Không tính lại được, số trên bảng là số trước khi sửa: " + ex.Message); }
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
            string loi = KL_Gan(ma, v => v.Dvt != "m" && v.Dvt != "m2", "đếm theo cái", delegate(BoDuLieu d, string m)
            {
                string khoa = b.VanTay == "" ? b.Khoa : b.Khoa + "|" + b.VanTay;
                d.GanBlock.Remove(khoa);
                if (m == "") d.GanBlock.Remove(b.Khoa); else d.GanBlock[khoa] = m;
            });
            if (loi == "") { b.Ma = ma == BoDuLieu.BO_QUA ? "" : ma ?? ""; b.DaGan = !string.IsNullOrEmpty(ma); }
            return loi;
        }

        public static string KL_GanLop(LopLa l, string ma)
        {
            string loi = KL_Gan(ma, v => v.Loai == "tuyen" || v.Nhom == "ong_gio", "đo theo mét", delegate(BoDuLieu d, string m)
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
            string vung = TT_HoiTu(ed, "Bóc khối lượng ở đâu", new[] { "Tatca", "Chon", "Khu" }, "Tatca");
            KL_DocModel(ed, vung != "Tatca");
            List<ObjectId> chon = null; List<Khu> khu = new List<Khu>(); List<KhuKl> khai = new List<KhuKl>();
            NhoKl cu = KL_Nho(doc);
            if (vung == "Chon")
            {
                PromptSelectionResult r = ed.GetSelection(new PromptSelectionOptions { MessageForAdding = "\nChọn vùng bóc khối lượng: " });
                if (r.Status != PromptStatus.OK) throw new System.Exception("chưa chọn đối tượng nào, dừng lệnh");
                chon = r.Value.GetObjectIds().ToList();
            }
            else if (vung == "Khu")
            {
                khu = ChonKhu(ed, doc.Database);
                if (khu.Count == 0) throw new System.Exception("chưa chọn đường bao kín nào, dừng lệnh");
                foreach (Khu k in khu) khai.Add(KL_HoiKhu(ed, k.Ten, cu == null ? null : cu.P.Khu.FirstOrDefault(x => x.Ten == k.Ten)));
            }
            // Số gõ tay chỉ còn đúng khi bóc lại cùng vùng; đổi vùng thì in ra những số không mang sang.
            bool cungVung = cu != null && chon == null && cu.Chon == null && cu.Khu.Select(k => k.Ten).SequenceEqual(khu.Select(k => k.Ten));
            NhoKl n = KL_Boc(doc, chon, khu, khai, cu == null ? new TuyChonKl() : cu.P.TuyChon, cungVung ? cu.P : null);
            if (cu != null && !cungVung)
            {
                n.P.DuAn = cu.P.DuAn;
                string bo = string.Join("; ", cu.P.Dong.Where(x => !double.IsNaN(x.Chot)).Select(x => x.Ma + " " + x.QuyCach + " = " + So(x.Chot)).ToArray());
                if (bo != "") ed.WriteMessage("\n[TKPCCC] Vùng bóc khác lần trước nên không mang sang các số bạn đã gõ: " + bo);
            }
            doc.UserData[KL_KHOA_PHIEN] = n;
            KL_In(ed, n.P);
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

        /// Chưa bóc lần nào thì tự bóc cả bản vẽ và in ra, khỏi bắt người dùng chạy hai lệnh.
        static NhoKl KL_CanPhien(Document doc)
        {
            NhoKl n = KL_Nho(doc);
            if (n != null) { KL_GhiTen(doc, n.P); return n; }
            KL_DocModel(doc.Editor, false);
            doc.UserData[KL_KHOA_PHIEN] = n = KL_Boc(doc, null, new List<Khu>(), new List<KhuKl>(), new TuyChonKl(), null);
            KL_In(doc.Editor, n.P);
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

        /// Ghi cạnh bản vẽ; chưa lưu, hoặc thư mục bản vẽ chỉ đọc thì vào TT_ThuMucKetQua. File cũ (có thể người dùng đã sửa tay) chép ra "_cu" trước khi thay.
        static string KL_GhiExcel(Document doc, PhienKl p)
        {
            byte[] b = KlXlsx.Tao(p, KL_DuLieu());
            string ten = Path.GetFileNameWithoutExtension(doc.Name) + "_KHOI_LUONG";
            string kq = TT_ThuMucKetQua(doc.Database), canh = Path.IsPathRooted(doc.Name) && File.Exists(doc.Name) ? Path.GetDirectoryName(doc.Name) : kq;
            try { return KL_GhiFile(canh, ten, b); }
            catch (UnauthorizedAccessException) { if (canh == kq) throw; return KL_GhiFile(kq, ten, b); }
        }

        static string KL_GhiFile(string thuMuc, string ten, byte[] b)
        {
            string f = Path.Combine(thuMuc, ten + ".xlsx");
            try
            {
                if (File.Exists(f)) File.Copy(f, Path.Combine(thuMuc, ten + "_cu.xlsx"), true);
                File.WriteAllBytes(f, b);
                return f;
            }
            catch (IOException ex)
            {
                int ma = ex.HResult & 0xFFFF;
                if (ma != 32 && ma != 33) throw; // sharing / lock violation
                throw new System.Exception("file " + f + " (hoặc bản _cu.xlsx cạnh nó) đang mở trong Excel: đóng lại rồi xuất lần nữa. Số đã bóc và số gõ tay còn nguyên.");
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
                    khu.Add(new Khu { Ten = ten, Dinh = new List<Point2d> { new Point2d(h[0], h[1]), new Point2d(h[2], h[1]), new Point2d(h[2], h[3]), new Point2d(h[0], h[3]) } });
                }
            BlockTableRecord dang = g.Ms; List<ObjectId> chon = null;
            if (hop != null)
                try { g.Ms = (BlockTableRecord)g.Tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(g.Db), OpenMode.ForRead); chon = Loc(g, null, hop, null, true).Select(e => e.ObjectId).ToList(); }
                finally { g.Ms = dang; }
            NhoKl n = KL_Boc(g.Doc, chon, khu, khai, new TuyChonKl(), null);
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
            if (LayCo(o, "excel", false)) kq["excel"] = KL_GhiExcel(g.Doc, ph);
        }
    }
}
