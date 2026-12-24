// Phiên thủy lực (THUẦN — không tham chiếu thư viện CAD): dữ liệu quét, mạng, tham số, kết quả, phương án, bảng tầng của hộp thoại.
// Lệnh CAD (LenhThuyLuc.cs, VeSoDoKg.cs) và trang UI (TrangThuyLuc) cùng đọc / ghi; UI nghe DaDoi để làm mới (mục 3.7 KE_HOACH_THUY_LUC).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public static class PhienThuyLuc
    {
        public static string BanVe = "";   // = Document.Name của bản vẽ đã quét (đường dẫn đủ khi DWG đã lưu, "Drawing1.dwg" khi chưa); lưu tên khác ⇒ DoiTen
        // dấu riêng của lần quét, PCCC_TT_THUYLUC đặt cả vào Document.UserData: lưu tên khác vẫn nhận ra bản vẽ của phiên (Lenh.TT_CungBanVe)
        public static string DauBanVe = "";
        public static string ThuMucKq = "";
        public static DuLieuQuet DuLieu; public static MangOng Mang; public static List<ThamSo> DsThamSo;
        public static List<DoanVeBom> VeBom = new List<DoanVeBom>(); public static Dictionary<int, HangB2> HangOng = new Dictionary<int, HangB2>();
        // handle đầu phun ⇒ K dạng lõi sửa ở thẻ Đầu phun (K) (9.3 #9); giữ khi quét lại cùng bản vẽ, PCCC_TT_GHIK ghi vào XData "k" rồi bỏ khỏi đây
        public static Dictionary<string, double> KNhap = new Dictionary<string, double>(StringComparer.Ordinal);
        // DN sửa ở thẻ Đoạn ống ⇒ {DN, số cạnh của đường lúc sửa}; khoá "<handle>#<cạnh>" | "dung:<handle ký hiệu>" | "hong:<handle tủ>"; giữ khi quét lại cùng bản vẽ
        public static Dictionary<string, int[]> DnNhap = new Dictionary<string, int[]>(StringComparer.Ordinal);
        public static DauVaoMang DauVao; public static KetQuaMang KetQua; public static MoHinh3D MoHinh;
        public static List<KetQuaMang> PhuongAn = new List<KetQuaMang>();
        public static event Action DaDoi;
        public static string CauLenh = ""; // câu báo của lệnh CAD chạy gần nhất (đã vẽ gì, vì sao dừng): lệnh ghi rồi gọi BaoDoi, UI hiện ở dòng trạng thái
        public static List<TangQuet> TangNhap = new List<TangQuet>();
        public static string BanVeTang = ""; // bản vẽ của TangNhap (Document.Name); khác BanVe khi đã sang bản vẽ khác mà chưa quét
        public static DateTime LucQuet;      // giờ của lần quét đang dùng
        public static bool TuHopThoai;
        // "Nhận là" ở thẻ Số quét được: UngVien.Khoa ⇒ UngVien.Nhan; quét đọc bảng này TRƯỚC mọi luật. Của một bản vẽ (tên block vô nghĩa không dùng chung được): quét bản vẽ khác ⇒ xoá
        public static Dictionary<string, string> Nhan = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        /// nhan "" = bỏ gán. Lần quét sau mới có tác dụng.
        public static void DatNhan(string khoa, string nhan) { if (string.IsNullOrEmpty(nhan)) Nhan.Remove(khoa); else Nhan[khoa] = nhan; }
        public static int TangDangChon = -1;

        // K đã ghi vào XData bằng PCCC_TT_GHIK: Undo gỡ XData thì lần quét sau đưa lại về KNhap
        static Dictionary<string, double> kDaGhi = new Dictionary<string, double>(StringComparer.Ordinal);
        static Dictionary<string, object> choNap;   // số đã nhập lần trước của BanVeTang, chờ lần quét bản vẽ đó ghép vào
        static Dictionary<string, string> nhanCu;   // nhãn của bản vẽ trong phiên khi đang quét bản vẽ khác: lệnh bị huỷ thì trả lại

        public const string BIEN_THAM_SO = "TKPCCC_TT_THAMSO";
        static List<string> _canhBaoGhiDe = new List<string>(); // của lần GhiDe gần nhất ⇒ Tinh chép vào DauVao.CanhBaoVao
        const string FILE_TRI_THUC = "10_THUY_LUC.md";

        static void PhatDoi()
        {
            LuuNhap();
            Action h = DaDoi;
            if (h != null) h();
        }

        /// Báo UI làm mới sau khi lệnh CAD sửa thẳng TangNhap (PCCC_TT_TANG).
        internal static void BaoDoi() { PhatDoi(); }

        // ---------------- quét / dựng ----------------

        /// Trước khi quét: lần quét trước nếu cùng bản vẽ; bản vẽ khác ⇒ null, nhãn "Nhận là" của bản vẽ cũ thay bằng nhãn đã lưu của bản này.
        public static DuLieuQuet BatDauQuet(bool cungBanVe)
        {
            if (cungBanVe) { TraNhan(); return DuLieu; }
            LuuNhap();
            if (nhanCu == null) nhanCu = Nhan;
            Nhan = DocNhan(choNap);
            return null;
        }

        static void TraNhan() { if (nhanCu != null) { Nhan = nhanCu; nhanCu = null; } }

        /// Quét lại từ hộp thoại (không hỏi nguồn, vùng): khung và gốc các tầng không đổi thì giữ nguồn, vùng đã chọn. false = phải bỏ (khung đã đổi). Gọi trước DatMoi.
        public static bool GiuNguonVung(DuLieuQuet moi)
        {
            DuLieuQuet cu = DuLieu;
            if (CanQuetLai()) return cu.Nguon == null && cu.NguonHong == null && cu.CachVung == "TuDong";
            moi.Nguon = cu.Nguon; moi.NguonThem = cu.NguonThem; moi.NguonHong = cu.NguonHong;
            moi.CachVung = cu.CachVung; moi.DaGiac = cu.DaGiac; moi.TangVung = cu.TangVung;
            return true;
        }

        public static void DatMoi(DuLieuQuet dq)
        {
            if (dq == null) throw new ArgumentNullException("dq");
            Bang7336.Nap(null); // thiếu thuy_luc_7336.json ⇒ Exception nêu đường dẫn đã tìm (lệnh in ra)
            string cu = BanVe ?? "";
            bool cungBanVe = string.Equals(cu, dq.BanVe ?? "", StringComparison.OrdinalIgnoreCase) && DsThamSo != null;
            Dictionary<string, object> luu = null;
            if (!cungBanVe)
            {
                PhuongAn.Clear(); VeBom = new List<DoanVeBom>(); HangOng = new Dictionary<int, HangB2>(); KNhap = new Dictionary<string, double>(StringComparer.Ordinal); DnNhap = new Dictionary<string, int[]>(StringComparer.Ordinal); kDaGhi.Clear();
                luu = DocNhap(dq.BanVe);
                if (luu != null) NapNhap(luu, dq);
            }
            int mat = 0;
            foreach (DauTho d in dq.Dau)
            {
                double k;
                if (d.NguonK != "xdata" && !KNhap.ContainsKey(d.Handle) && kDaGhi.TryGetValue(d.Handle, out k)) { KNhap[d.Handle] = k; kDaGhi.Remove(d.Handle); mat++; }
                if (KNhap.TryGetValue(d.Handle, out k)) DatKNhap(d, k);
            }
            if (mat > 0) dq.CanhBao.Add(mat + " đầu phun: K đã ghi vào bản vẽ không còn (lệnh ghi đã bị lùi lại), dùng lại K sửa tay. Muốn giữ trong bản vẽ thì bấm Ghi K đã sửa vào bản vẽ.");
            BoDnLech(dq);
            ApDn(dq);
            BaoTrong(dq);
            BanVe = dq.BanVe ?? "";
            List<ThamSo> moi = ThamSoTl.TaoMacDinh(dq);
            if (cungBanVe) GiuNhap(DsThamSo, moi); // quét lại cùng bản vẽ: giữ ô người dùng đã nhập
            DsThamSo = moi;
            if (luu != null) ThamSoTl.GhiDe(DsThamSo, FileNhap(dq.BanVe), VeBom, HangOng, null);
            string f = Environment.GetEnvironmentVariable(BIEN_THAM_SO);
            _canhBaoGhiDe = new List<string>();
            if (!string.IsNullOrEmpty(f)) ThamSoTl.GhiDe(DsThamSo, f, VeBom, HangOng, _canhBaoGhiDe);
            ThamSoTl.CapNhatTraBang(DsThamSo);
            DuLieu = dq;
            DauVao = null; KetQua = null;
            BanVeTang = BanVe; choNap = null; nhanCu = null; LucQuet = DateTime.Now;
            DungLai();
            PhatDoi();
        }

        // không nhận được gì thì nói ngay việc phải làm; đứng đầu danh sách vì dòng lệnh chỉ in 12 cảnh báo
        static void BaoTrong(DuLieuQuet dq)
        {
            const string LAM = " mở thẻ Số quét được, cột \"Nhận là\": chọn layer hoặc block đúng rồi bấm nút Nhận và quét lại.";
            if (dq.Dau.Count == 0)
                dq.CanhBao.Insert(0, dq.Hong.Count > 0 ? "Không nhận được đầu phun nào: chỉ tính họng nước. Bản vẽ có đầu phun thì" + LAM : "Không nhận được đầu phun, tủ họng nào:" + LAM);
            if (dq.Doan.Count == 0) dq.CanhBao.Insert(0, "Không nhận được ống nào:" + LAM);
        }

        /// Bản vẽ của phiên vừa lưu sang tên khác: vẫn phiên đó, chỉ đổi tên hiện và thư mục ghi kết quả.
        public static void DoiTen(string ten, string thuMucKq)
        {
            if (CungTen(BanVeTang, BanVe)) BanVeTang = ten;
            BanVe = ten; ThuMucKq = thuMucKq;
            if (DuLieu != null) DuLieu.BanVe = ten;
            if (KetQua != null && KetQua.So != null) KetQua.So.BanVe = ten;
            LuuNhap();
        }

        // ---------------- số đã nhập, lưu theo bản vẽ ----------------
        // File cùng khuôn file ghi đè tham số (ThamSoTl.GhiDe) + các khoá "_…" ở dưới; hỏng, thiếu quyền ghi thì bỏ qua: không bao giờ chặn việc đang làm.

        static readonly string LUOT = Guid.NewGuid().ToString("N").Substring(0, 8); // bản vẽ chưa lưu ("Drawing1.dwg") chỉ nhớ trong một lần mở AutoCAD

        static bool CungTen(string a, string b) { return string.Equals(a ?? "", b ?? "", StringComparison.OrdinalIgnoreCase); }

        /// File giữ số đã nhập của một bản vẽ: trong thư mục kết quả cạnh DWG. null = không lưu (chưa có tên; đang chạy với file ghi đè tham số thì số vào là của file đó).
        public static string FileNhap(string banVe)
        {
            if (string.IsNullOrEmpty(banVe) || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable(BIEN_THAM_SO))) return null;
            try
            {
                return Path.IsPathRooted(banVe) ? Path.Combine(Path.GetDirectoryName(banVe), "TKPCCC_TinhToan", Path.GetFileNameWithoutExtension(banVe) + ".so_da_nhap.json")
                    : Path.Combine(Path.GetTempPath(), "TKPCCC_TinhToan", LUOT + "_" + banVe + ".so_da_nhap.json");
            }
            catch (ArgumentException) { return null; }
        }

        static Dictionary<string, object> DocNhap(string banVe)
        {
            string f = FileNhap(banVe);
            if (f == null || !File.Exists(f)) return null;
            try { return DocJson.Obj(DocJson.Doc(f)); }
            catch (Exception) { return null; }
        }

        static void GhiNhap(string banVe, Dictionary<string, object> o)
        {
            string f = FileNhap(banVe);
            if (f == null) return;
            try { Directory.CreateDirectory(Path.GetDirectoryName(f)); File.WriteAllText(f, DocJson.Viet(o), new UTF8Encoding(false)); }
            catch (Exception) { }
        }

        static object So(double x) { return double.IsNaN(x) || double.IsInfinity(x) ? null : (object)x; }

        static Dictionary<string, object> Obj(params object[] cap)
        {
            Dictionary<string, object> o = new Dictionary<string, object>();
            for (int i = 0; i < cap.Length; i += 2) o[(string)cap[i]] = cap[i + 1];
            return o;
        }

        static object VietTang(List<TangQuet> ds) { return ds.ConvertAll<object>(t => Obj("ten", t.Ten, "goc", new double[] { t.GocX, t.GocY }, "khung", t.Khung, "san", So(t.CaoSan), "ong", So(t.CaoOng))); }

        static void LuuNhap()
        {
            if (DuLieu == null || DsThamSo == null || FileNhap(BanVe) == null) return;
            Dictionary<string, object> o = Obj("_tang", VietTang(CungTen(BanVeTang, BanVe) && TangNhap.Count > 0 ? TangNhap : DuLieu.Tang),
                "_ve_bom", VeBom.ConvertAll<object>(d => Obj("dn", d.Dn, "l", So(d.L), "ca", d.CaQ, "hut", d.Hut, "kt", So(d.KtGhiDe))),
                "_nhan", nhanCu ?? Nhan, "_k", KNhap, "_k_da_ghi", kDaGhi, "_dn", DnNhap,
                "_nguon", DuLieu.Nguon, "_nguon_them", DuLieu.NguonThem, "_nguon_hong", DuLieu.NguonHong, "_cach_vung", DuLieu.CachVung, "_da_giac", DuLieu.DaGiac, "_tang_vung", DuLieu.TangVung,
                "_phuong_an", PhuongAn.ConvertAll<object>(p => Obj("ten", p.Ten, "nhom", p.Nhom, "n", p.N, "stt", So(p.Stt), "qct", So(p.Qct), "qbom", So(p.Qbom), "pb", So(p.PB), "pb_m", So(p.PB_m), "be", So(p.WBe))));
            Dictionary<string, object> ho = new Dictionary<string, object>();
            foreach (KeyValuePair<int, HangB2> kv in HangOng)
                if (kv.Value != null) ho[kv.Key.ToString(CultureInfo.InvariantCulture)] = kv.Value.Loai + "|" + SoVn.VietGon(kv.Value.Od, 4) + "|" + SoVn.VietGon(kv.Value.Day, 4);
            o["_hang_ong"] = ho;
            foreach (ThamSo t in DsThamSo) if (t != null && t.Nguon == NguonSo.Nhap && !string.IsNullOrEmpty(t.GiaTri) && t.Ma != "TL_VUNG") o[t.Ma] = t.GiaTri;
            GhiNhap(BanVe, o);
        }

        // {x, y, …}; phần tử không phải số ⇒ null
        static double[] DaySo(object o)
        {
            object[] m = DocJson.Mang(o);
            double[] d = m == null ? null : Array.ConvertAll<object, double>(m, DocJson.So);
            return d == null || Array.Exists(d, double.IsNaN) ? null : d;
        }

        static List<double[]> DayDiem(object o)
        {
            List<double[]> ds = new List<double[]>();
            foreach (object x in DocJson.Mang(o) ?? new object[0]) { double[] d = DaySo(x); if (d != null) ds.Add(d); }
            return ds;
        }

        static IEnumerable<KeyValuePair<string, object>> Cap(Dictionary<string, object> luu, string khoa) { return DocJson.Obj(DocJson.Lay(luu, khoa)) ?? new Dictionary<string, object>(); }

        static Dictionary<string, string> DocNhan(Dictionary<string, object> luu)
        {
            Dictionary<string, string> n = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, object> kv in Cap(luu, "_nhan")) n[kv.Key] = DocJson.Chu(kv.Value);
            return n;
        }

        static List<TangQuet> DocTang(Dictionary<string, object> luu)
        {
            List<TangQuet> ds = new List<TangQuet>();
            foreach (object x in DocJson.Mang(DocJson.Lay(luu, "_tang")) ?? new object[0])
            {
                Dictionary<string, object> d = DocJson.Obj(x);
                double[] goc = DaySo(DocJson.Lay(d, "goc")), khung = DaySo(DocJson.Lay(d, "khung"));
                if (goc == null || goc.Length != 2) continue;
                TangQuet t = new TangQuet();
                t.Chi = ds.Count; t.Ten = DocJson.Chu(DocJson.Lay(d, "ten")); t.GocX = goc[0]; t.GocY = goc[1]; t.Khung = khung != null && khung.Length == 4 ? khung : null;
                t.CaoSan = DocJson.So(DocJson.Lay(d, "san")); t.CaoOng = DocJson.So(DocJson.Lay(d, "ong"));
                ds.Add(t);
            }
            return ds;
        }

        // ghép số đã lưu vào lần quét dq vừa xong (tham số, đường về bơm, hàng ống: ThamSoTl.GhiDe ở DatMoi)
        static void NapNhap(Dictionary<string, object> luu, DuLieuQuet dq)
        {
            foreach (KeyValuePair<string, object> kv in Cap(luu, "_k")) { double k = DocJson.So(kv.Value); if (k > 0) KNhap[kv.Key] = k; }
            foreach (KeyValuePair<string, object> kv in Cap(luu, "_k_da_ghi")) { double k = DocJson.So(kv.Value); if (k > 0) kDaGhi[kv.Key] = k; }
            foreach (KeyValuePair<string, object> kv in Cap(luu, "_dn")) { double[] d = DaySo(kv.Value); if (d != null && d.Length == 2 && kv.Key.IndexOfAny(new char[] { '#', ':' }) > 0) DnNhap[kv.Key] = new int[] { (int)d[0], (int)d[1] }; }
            foreach (object x in DocJson.Mang(DocJson.Lay(luu, "_phuong_an")) ?? new object[0])
            {
                Dictionary<string, object> d = DocJson.Obj(x);
                if (d == null) continue;
                KetQuaMang p = new KetQuaMang();
                Func<string, double> so = s => DocJson.So(DocJson.Lay(d, s));
                double n = so("n");
                p.Ten = DocJson.Chu(DocJson.Lay(d, "ten")); p.Nhom = DocJson.Chu(DocJson.Lay(d, "nhom")); p.N = double.IsNaN(n) ? 0 : (int)n; p.Stt = so("stt"); p.Qct = so("qct"); p.Qbom = so("qbom"); p.PB = so("pb"); p.PB_m = so("pb_m"); p.WBe = so("be");
                PhuongAn.Add(p);
            }
            // quét từ cửa sổ (không hỏi nguồn, vùng) với đúng khung cũ: dùng lại; lệnh gõ tay thì đã hỏi, theo câu trả lời
            double[] ng = DaySo(DocJson.Lay(luu, "_nguon")), hong = DaySo(DocJson.Lay(luu, "_nguon_hong"));
            if (choNap != null && CungTang(DocTang(luu), dq.Tang))
            {
                if (ng != null && ng.Length == 3) { dq.Nguon = ng; dq.NguonThem = DayDiem(DocJson.Lay(luu, "_nguon_them")); }
                if (hong != null && hong.Length == 3) dq.NguonHong = hong;
                List<double[]> dg = DayDiem(DocJson.Lay(luu, "_da_giac")); double tv = DocJson.So(DocJson.Lay(luu, "_tang_vung"));
                if (dg.Count >= 3 && tv >= 0 && tv < dq.Tang.Count) { dq.CachVung = DocJson.Chu(DocJson.Lay(luu, "_cach_vung")); dq.DaGiac = dg; dq.TangVung = (int)tv; }
            }
            bool chuaNhan = false;
            if (Nhan.Count == 0) { Nhan = DocNhan(luu); chuaNhan = Nhan.Count > 0; }
            object[] vb = DocJson.Mang(DocJson.Lay(luu, "_ve_bom"));
            if (new List<string>(luu.Keys).Exists(s => s.StartsWith("TL_", StringComparison.Ordinal)) || KNhap.Count + DnNhap.Count + PhuongAn.Count + Nhan.Count > 0 || (vb != null && vb.Length > 0))
                dq.CanhBao.Add("Đã dùng lại số nhập lần trước của bản vẽ này (tham số, K, DN, đường về bơm, hàng ống, phương án): xem lại trước khi Tính."
                + (chuaNhan ? " Các layer, block đã nhận bằng tay có tác dụng từ lần quét sau: quét lại một lần nữa." : ""));
        }

        /// Trang thấy bản vẽ đang mở (ten) không phải bản vẽ của bảng tầng: cất bảng tầng đang nhập, thay bằng bảng của bản vẽ này. true = đã đổi; bao = câu cho người dùng ("" = chưa từng nhập).
        public static bool DoiBanVe(string ten, out string bao)
        {
            bao = "";
            if (string.IsNullOrEmpty(ten) || CungTen(BanVeTang, ten)) return false;
            bool chuaBiet = BanVeTang == "" && TangNhap.Count > 0; // bảng tầng nhập bằng lệnh trước khi mở cửa sổ: là của bản vẽ này
            if (DuLieu != null && CungTen(BanVeTang, BanVe)) LuuNhap();
            else if (!chuaBiet && TangNhap.Exists(t => t.Khung != null || !double.IsNaN(t.CaoOng))) { Dictionary<string, object> o = choNap ?? Obj(); o["_tang"] = VietTang(TangNhap); GhiNhap(BanVeTang, o); }
            BanVeTang = ten;
            Dictionary<string, object> luu = DocNhap(ten);
            bool cuaPhien = DuLieu != null && CungTen(BanVe, ten);
            choNap = cuaPhien ? null : luu;
            if (cuaPhien) TraNhan();
            if (chuaBiet) return false;
            List<TangQuet> ds = DocTang(luu);
            if (ds.Count == 0 && cuaPhien) ds = DocTang(Obj("_tang", ((List<object>)VietTang(DuLieu.Tang)).ToArray()));
            TangNhap.Clear(); TangNhap.AddRange(ds);
            if (choNap != null) bao = "Đã nạp lại số nhập lần trước của bản vẽ này: xem lại bảng tầng rồi bấm Quét bản vẽ.";
            return true;
        }

        // ô Nguon = Nhap của danh sách cũ chép sang danh sách mới (cùng mã), trừ ô do bản vẽ quyết định (TL_VUNG)
        static void GiuNhap(List<ThamSo> cu, List<ThamSo> moi)
        {
            foreach (ThamSo t in cu)
            {
                if (t == null || t.Nguon != NguonSo.Nhap || t.Ma == "TL_VUNG") continue;
                ThamSo m = ThamSoTl.Tim(moi, t.Ma);
                if (m == null || m.ChiDoc) continue;
                m.GiaTri = t.GiaTri; m.Nguon = NguonSo.Nhap;
            }
        }

        // Dung sai, cách đọc Z, họng (cao van) lấy từ lưới tham số khi đọc được; không thì mặc định quét.
        static DauVaoMang DvQuet()
        {
            DauVaoMang q = DauVaoMang.MacDinhQuet();
            if (DsThamSo == null) return q;
            try
            {
                DauVaoMang d = ThamSoTl.DocVao(DsThamSo, DuLieu, VeBom, HangOng, new List<string>());
                if (d == null) return q;
                q.DsNut = d.DsNut; q.DsDau = d.DsDau; q.DsHong = d.DsHong; q.DsOngDung = d.DsOngDung; q.DsChuDn = d.DsChuDn;
                q.ZThatTuyetDoi = d.ZThatTuyetDoi; q.NoiGiao = d.NoiGiao; q.ChenhDau = d.ChenhDau; q.Hong = d.Hong;
            }
            catch (Exception) { } // tham số chưa đủ (nhóm…) chỉ ảnh hưởng lúc Tính; dựng xem trước dùng mặc định quét
            return q;
        }

        static void DungLai()
        {
            if (DuLieu == null) { Mang = null; MoHinh = null; return; }
            Mang = DungDoThi.Dung(DuLieu, DvQuet());
            MoHinh = MoHinhThuyLuc.Tao(Mang, null, 0);
        }

        // ---------------- tính ----------------

        public static KetQuaMang Tinh()
        {
            KetQuaMang kq = new KetQuaMang();
            if (DuLieu == null)
            {
                kq.Loi.Add("Chưa quét bản vẽ: chạy PCCC_TT_THUYLUC (nút Quét bản vẽ) trước.");
                TrinhBayTl.DienSo(kq, null, null, DsThamSo);
                KetQua = kq; PhatDoi();
                return kq;
            }
            List<string> loi = new List<string>();
            if (CanQuetLai()) loi.Add("Bảng tầng đã đổi khung / gốc / số tầng so với lần quét: bấm Quét bản vẽ (quét lại) rồi Tính.");
            DauVaoMang dv = null;
            try { dv = ThamSoTl.DocVao(DsThamSo, DuLieu, VeBom, HangOng, loi); if (dv != null) dv.CanhBaoVao.AddRange(_canhBaoGhiDe); }
            catch (Exception ex) { loi.Add("Đọc tham số lỗi: " + ex.Message); }
            if (dv == null && loi.Count == 0) loi.Add("Không đọc được tham số thủy lực.");
            DauVao = dv;
            if (loi.Count > 0)
            {
                kq.Loi.AddRange(loi);
                if (dv != null) kq.Nhom = dv.Nhom;
                TrinhBayTl.DienSo(kq, Mang, dv, DsThamSo);
            }
            else
            {
                Mang = DungDoThi.Dung(DuLieu, dv);
                kq = GiaiMang.Giai(Mang, dv);
                TrinhBayTl.DatTenNut(Mang, kq); // trước DienSo, mô hình, KqJson: mọi nơi cùng một bộ tên nút
                if (kq.Loi.Count == 0) KiemBomChon(kq, dv);
                kq.Nhom = dv.Nhom;
                TrinhBayTl.DienSo(kq, Mang, dv, DsThamSo);
            }
            if (kq.So == null) { kq.So = new SoTinh(); foreach (string l in kq.Loi) kq.So.ThemKiem("Lỗi chặn — chưa tính được", "sửa số liệu rồi tính lại", l, false, false, ""); }
            kq.So.BanVe = BanVe;
            MoHinh = MoHinhThuyLuc.Tao(Mang, kq, 0);
            KetQua = kq;
            VeAnh();
            CapNhatBangPa();
            PhatDoi();
            return kq;
        }

        /// Vẽ (lại) ảnh sơ đồ của kết quả đang có theo các ô TL_SD_* (kiểu, góc, tách tầng): đổi kiểu hình không phải tính lại.
        public static void VeAnh()
        {
            if (KetQua == null || KetQua.So == null) return;
            try
            {
                PhepChieu pc = PhepChieuSoDo();
                KetQua.So.AnhPng = VeGdi.Png(SoDoKg.Dung(Mang, KetQua, DauVao, pc, DzTang(pc), 0), 2400, 2400);
                KetQua.So.ChuThichAnh = "Sơ đồ không gian (TCVN 7336:2021 B.1.7) — " + TenKieuSoDo() + " (quy ước chọn được, CHƯA CÓ NGUYÊN VĂN về kiểu hình chiếu); tên nút trùng bảng.";
            }
            catch (Exception ex) { KetQua.So.GhiChu.Add("Không tạo được ảnh sơ đồ: " + ex.Message); }
        }

        /// Số liệu vào vừa đổi mà không quét lại: bỏ kết quả cũ, mạng và hình 3D dựng lại theo số mới. false = không có kết quả để bỏ. Không báo DaDoi: người gọi đang giữa lưới nhập.
        public static bool BoKetQua()
        {
            if (KetQua == null) return false;
            KetQua = null;
            DungLai();
            return true;
        }

        // bơm / bể người dùng chọn nhỏ hơn kết quả tính ⇒ cảnh báo, không chặn
        static void KiemBomChon(KetQuaMang kq, DauVaoMang dv)
        {
            SoChon(kq, "Bơm chọn không đủ: Q", dv.QBomChon, kq.Qbom, "l/s", "TL_BOM_Q");
            SoChon(kq, "Bơm chọn không đủ: H", dv.HBomChon, kq.PB_m, "m", "TL_BOM_H");
            SoChon(kq, "Bể chọn không đủ: V", dv.VBeChon, kq.WBe, "m³", "TL_BE");
        }

        static void SoChon(KetQuaMang kq, string dau, double chon, double can, string dv, string ma)
        {
            if (chon < can - 1e-6) kq.CanhBao.Add(dau + " chọn " + SoVn.VietGon(chon, 2) + " " + dv + " < " + SoVn.VietGon(can, 2) + " " + dv + " cần theo tính toán (" + ma + ")");
        }

        /// Số của ô tham số mã ma (ô trống / sai ⇒ giá trị mặc định của ô ⇒ duPhong). Dùng cho tham số sơ đồ.
        internal static double SoThamSo(string ma, double duPhong)
        {
            ThamSo t = ThamSoTl.Tim(DsThamSo, ma);
            if (t == null) return duPhong;
            double x = t.So();
            if (double.IsNaN(x)) x = SoVn.DocSoNhap(t.GiaTriMacDinh);
            return double.IsNaN(x) ? duPhong : x;
        }

        static bool SoDoXien() { ThamSo t = ThamSoTl.Tim(DsThamSo, "TL_SD_KIEU"); return t != null && t.GiaTri == ThamSoTl.SD_KIEU[1]; }

        /// Chữ chú thích của kiểu sơ đồ đang chọn.
        public static string TenKieuSoDo()
        {
            return SoDoXien() ? "trục đo xiên góc " + SoVn.VietGon(SoThamSo("TL_SD_GOC", 45), 1) + "°, hệ số " + SoVn.VietGon(SoThamSo("TL_SD_HE_SO", 0.5), 2) : "trục đo đều 30°/30°";
        }

        /// Phép chiếu của sơ đồ theo TL_SD_KIEU — chung cho CAD, ảnh thuyết minh và khung xem 3D.
        public static PhepChieu PhepChieuSoDo()
        {
            if (!SoDoXien()) return PhepChieu.TrucDoDeu();
            return PhepChieu.TrucDoXien(SoThamSo("TL_SD_GOC", 45), SoThamSo("TL_SD_HE_SO", 0.5));
        }

        /// Khoảng nâng mỗi tầng của sơ đồ: TL_SD_TACH_TANG; trống ⇒ tự (độ cao hình chiếu lớn nhất một tầng + 2 m).
        internal static double DzTang(PhepChieu pc)
        {
            ThamSo t = ThamSoTl.Tim(DsThamSo, "TL_SD_TACH_TANG");
            double x = t == null ? double.NaN : t.So();
            return double.IsNaN(x) || x <= 0 ? MoHinhThuyLuc.DzTangTuDong(Mang, pc) : x;
        }

        // ---------------- sửa không quét lại ----------------

        /// Sửa DN một dòng thẻ Đoạn ống (khoa = DoanMang.Khoa; ống đứng: cả trục). dn = 0 ⇒ bỏ số sửa, trả DN của bản vẽ. Dựng lại mạng, bỏ kết quả cũ.
        public static void SuaDn(string khoa, int dn)
        {
            if (DuLieu == null || string.IsNullOrEmpty(khoa)) return;
            foreach (string k in KhoaDn(khoa))
                if (dn > 0) DnNhap[k] = new int[] { dn, SoCanh(DuLieu, k) }; else DnNhap.Remove(k);
            ApDn(DuLieu);
            KetQua = null;
            DungLai();
            PhatDoi();
        }

        /// Dòng thẻ Đoạn ống đang mang DN sửa tay.
        public static bool DnDaSua(string khoa) { return KhoaDn(khoa).Exists(k => DnNhap.ContainsKey(k)); }

        // khoá dòng thẻ Đoạn ống ⇒ khoá của DnNhap; ống đứng "dung:<tên trục>#<tầng>" ⇒ handle mọi ký hiệu của trục (tên trục không tên "?1" đổi theo lần quét)
        static List<string> KhoaDn(string khoa)
        {
            List<string> ds;
            if (!khoa.StartsWith("dung:", StringComparison.Ordinal)) return new List<string> { khoa };
            return Mang != null && Mang.KyHieuDung.TryGetValue(khoa.Substring(0, khoa.LastIndexOf('#')), out ds) ? ds.ConvertAll(h => "dung:" + h) : new List<string>();
        }

        // số cạnh đã quét của đường mang khoá "<handle>#<cạnh>"; 0 = ống đứng, tủ, hoặc đường không có trong lần quét
        static int SoCanh(DuLieuQuet dq, string khoa)
        {
            string dau = khoa.Substring(0, khoa.LastIndexOf('#') + 1);
            return dau == "" ? 0 : dq.Doan.FindAll(d => d.Khoa.StartsWith(dau, StringComparison.Ordinal)).Count;
        }

        // Polyline đổi số cạnh từ lúc sửa DN ⇒ chỉ số cạnh không còn trỏ đúng đoạn: bỏ DN sửa tay của đường đó và báo.
        // shortcut: không so toạ độ; đảo chiều polyline (REVERSE) giữ nguyên số cạnh nên DN sang cạnh đối xứng — thêm so toạ độ khi có người gặp
        static void BoDnLech(DuLieuQuet dq)
        {
            int bo = 0;
            foreach (string k in new List<string>(DnNhap.Keys))
            {
                int n = SoCanh(dq, k);
                if (n != 0 && n != DnNhap[k][1]) { DnNhap.Remove(k); bo++; }
            }
            if (bo > 0) dq.CanhBao.Add(bo + " DN sửa tay ở thẻ Đoạn ống đã bỏ vì polyline đổi số cạnh từ lúc sửa: kiểm lại DN rồi nhập lại.");
        }

        // trả mọi chỗ về DN của bản vẽ rồi ghi lại các DN đang sửa (gọi bao nhiêu lần cũng như một)
        static void ApDn(DuLieuQuet dq)
        {
            int[] v;
            foreach (DoanTho d in dq.Doan)
            {
                if (d.DnGoc >= 0) { d.Dn = d.DnGoc; d.NguonDn = d.NguonDnGoc; d.DnGoc = -1; }
                if (DnNhap.TryGetValue(d.Khoa, out v)) { d.DnGoc = d.Dn; d.NguonDnGoc = d.NguonDn; d.Dn = v[0]; d.NguonDn = "nhap"; }
            }
            foreach (OngDungTho o in dq.OngDung)
            {
                if (o.DnGoc >= 0) { o.Dn = o.DnGoc; o.DnGoc = -1; }
                if (DnNhap.TryGetValue("dung:" + o.Handle, out v)) { o.DnGoc = o.Dn; o.Dn = v[0]; }
            }
            foreach (HongTho t in dq.Hong)
            {
                if (t.DnGoc >= 0) { t.Dn = t.DnGoc; t.DnGoc = -1; }
                if (DnNhap.TryGetValue("hong:" + t.Handle, out v)) { t.DnGoc = t.Dn; t.Dn = v[0]; }
            }
        }

        /// PCCC_TT_GAN vừa ghi / xoá dữ liệu gán của các handle: bỏ K, DN đang sửa tay của chúng để lần quét sau lấy đúng số vừa gán. Trả số đối tượng có số bị bỏ.
        public static int BoNhap(ICollection<string> handle, bool k, bool dn)
        {
            HashSet<string> hs = new HashSet<string>(handle, StringComparer.Ordinal), bo = new HashSet<string>(StringComparer.Ordinal);
            if (k) foreach (string h in hs) { kDaGhi.Remove(h); if (KNhap.Remove(h)) bo.Add(h); }
            if (!dn) return bo.Count;
            if (Mang != null) foreach (List<string> truc in Mang.KyHieuDung.Values) if (truc.Exists(h => hs.Contains(h))) hs.UnionWith(truc); // gán một ký hiệu là gán cả trục
            foreach (string kh in new List<string>(DnNhap.Keys))
            {
                int j = kh.LastIndexOf('#');
                string h = j >= 0 ? kh.Substring(0, j) : kh.Substring(kh.IndexOf(':') + 1);
                if (hs.Contains(h)) { DnNhap.Remove(kh); bo.Add(h); }
            }
            return bo.Count;
        }

        /// Sửa K các đầu (handle) ở thẻ Đầu phun (K): k dạng lõi; NaN ⇒ bỏ sửa, trả K đọc từ bản vẽ (KGoc). Dựng lại mạng, bỏ kết quả cũ.
        public static void SuaK(ICollection<string> handle, double k)
        {
            if (DuLieu == null || handle == null || handle.Count == 0) return;
            HashSet<string> hs = new HashSet<string>(handle, StringComparer.Ordinal);
            foreach (DauTho d in DuLieu.Dau)
            {
                if (!hs.Contains(d.Handle)) continue;
                if (!double.IsNaN(k)) { KNhap[d.Handle] = k; DatKNhap(d, k); continue; }
                KNhap.Remove(d.Handle);
                if (d.NguonK == "nhap") { d.K = d.KGoc; d.NguonK = d.NguonKGoc; }
            }
            KetQua = null;
            DungLai();
            PhatDoi();
        }

        static void DatKNhap(DauTho d, double k)
        {
            if (d.NguonK != "nhap") { d.KGoc = d.K; d.NguonKGoc = d.NguonK; }
            d.K = k; d.NguonK = "nhap";
        }

        /// PCCC_TT_GHIK đã ghi XData "k" cho các handle: K thành của bản vẽ (NguonK "xdata"), bỏ khỏi KNhap.
        public static void DaGhiK(ICollection<string> handle)
        {
            if (DuLieu == null || handle == null || handle.Count == 0) return;
            HashSet<string> hs = new HashSet<string>(handle, StringComparer.Ordinal);
            foreach (DauTho d in DuLieu.Dau)
                if (hs.Contains(d.Handle) && d.NguonK == "nhap") { kDaGhi[d.Handle] = d.K; d.NguonK = "xdata"; d.KGoc = d.K; d.NguonKGoc = "xdata"; }
            foreach (string h in hs) KNhap.Remove(h);
            PhatDoi();
        }

        public static void ThemTang()
        {
            TangQuet t = new TangQuet();
            t.Chi = TangNhap.Count; t.Ten = "Tầng " + (TangNhap.Count + 1);
            t.CaoSan = TangNhap.Count == 0 ? 0 : double.NaN;                   // từ tầng 2 bắt buộc nhập
            t.CaoOng = TangNhap.Count == 0 ? double.NaN : TangNhap[TangNhap.Count - 1].CaoOng;
            TangNhap.Add(t);
            PhatDoi();
        }

        public static void XoaTang(int chi)
        {
            if (chi < 0 || chi >= TangNhap.Count) return;
            TangNhap.RemoveAt(chi);
            for (int i = 0; i < TangNhap.Count; i++) TangNhap[i].Chi = i;
            PhatDoi();
        }

        public static void SuaTang(int chi, double caoSan, double caoOng)
        {
            if (chi >= 0 && chi < TangNhap.Count) { TangNhap[chi].CaoSan = caoSan; TangNhap[chi].CaoOng = caoOng; }
            if (DuLieu != null && chi >= 0 && chi < DuLieu.Tang.Count)
            {
                // bảng tầng lệch lần quét (đã xoá / thêm dòng, đổi khung): chỉ số dòng không còn trỏ đúng tầng đã quét ⇒ không ghi DuLieu
                if (!CanQuetLai()) { DuLieu.Tang[chi].CaoSan = caoSan; DuLieu.Tang[chi].CaoOng = caoOng; DungLai(); }
                KetQua = null;
            }
            PhatDoi();
        }

        /// Bảng tầng (TangNhap) không còn khớp lần quét (số tầng, khung, gốc) ⇒ phải quét lại. TangNhap rỗng (chưa dùng bảng) ⇒ false.
        public static bool CanQuetLai()
        {
            return DuLieu != null && TangNhap.Count > 0 && !CungTang(TangNhap, DuLieu.Tang);
        }

        static bool CungTang(List<TangQuet> ds1, List<TangQuet> ds2)
        {
            if (ds1.Count != ds2.Count) return false;
            for (int i = 0; i < ds1.Count; i++)
            {
                TangQuet a = ds1[i], b = ds2[i];
                if (!CungKhung(a.Khung, b.Khung) || Math.Abs(a.GocX - b.GocX) > 1e-6 || Math.Abs(a.GocY - b.GocY) > 1e-6) return false;
            }
            return true;
        }

        /// Tên tầng trong câu: "1" ⇒ "Tầng 1"; "Tầng 1", "Hầm" giữ nguyên.
        public static string TenTang(string ten) { return ten.Length > 0 && char.IsDigit(ten[0]) ? "Tầng " + ten : ten; }

        /// Bảng tầng đủ để quét (dùng chung cho hộp thoại TrangThuyLuc và lệnh TT_KiemBangTang). "" = đủ; i = tầng thiếu (-1 khi đủ).
        public static string ThieuTang(List<TangQuet> ds, out int i)
        {
            for (i = 0; i < ds.Count; i++)
            {
                TangQuet t = ds[i];
                string ten = TenTang(string.IsNullOrEmpty(t.Ten) ? (i + 1).ToString() : t.Ten);
                if (double.IsNaN(t.CaoOng)) return ten + " chưa có cao tim ống so với sàn";
                if (double.IsNaN(t.CaoSan)) return ten + " chưa có cao độ sàn";
                if (ds.Count > 1 && t.Khung == null) return ten + " chưa chọn khung: nhiều tầng thì mỗi tầng phải có khung riêng (nút Chọn trên bản vẽ…)";
            }
            i = -1;
            return "";
        }

        static bool CungKhung(double[] a, double[] b)
        {
            if (a == null || b == null) return a == b;
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (Math.Abs(a[i] - b[i]) > 1e-6) return false;
            return true;
        }

        /// nguonThem: chỗ nước vào thứ 2, 3… (null = không có); chỉ có nghĩa khi đã chỉ nguồn thứ nhất.
        public static void DatNguon(double[] nguon, double[] nguonHong, List<double[]> nguonThem = null)
        {
            if (DuLieu == null) return;
            DuLieu.Nguon = nguon; DuLieu.NguonHong = nguonHong; DuLieu.NguonThem = nguon == null || nguonThem == null ? new List<double[]>() : nguonThem;
            KetQua = null;
            DungLai();
            PhatDoi();
        }

        public static void DatVung(string cach, List<double[]> daGiac, int tang)
        {
            if (DuLieu == null) return;
            string c = string.IsNullOrEmpty(cach) ? "TuDong" : cach;
            DuLieu.CachVung = c;
            DuLieu.DaGiac = c == "TuDong" ? null : daGiac;
            DuLieu.TangVung = c == "TuDong" ? -1 : tang;
            ThamSo t = ThamSoTl.Tim(DsThamSo, "TL_VUNG");
            if (t != null) { t.GiaTri = ThamSoTl.TenVung(c); t.Nguon = NguonSo.BanVe; }
            KetQua = null;
            PhatDoi();
        }

        // ---------------- phương án ----------------

        public static void LuuPhuongAn(string ten)
        {
            if (KetQua == null || KetQua.Loi.Count > 0) return; // chưa có kết quả hợp lệ: không có gì để lưu
            string t = (ten ?? "").Trim();
            if (t == "")
            {
                int k = 1;
                while (TimPa("PA" + k) >= 0) k++;
                t = "PA" + k;
            }
            KetQua.Ten = t;
            KetQuaMang p = new KetQuaMang(), k0 = KetQua; // bản sao các số của bảng PHƯƠNG ÁN: một kết quả lưu được nhiều tên, lưu tên sau không sửa dòng trước
            p.Ten = t; p.Nhom = k0.Nhom; p.N = k0.N; p.Stt = k0.Stt; p.Qct = k0.Qct; p.Qbom = k0.Qbom; p.PB = k0.PB; p.PB_m = k0.PB_m; p.WBe = k0.WBe;
            int i = TimPa(t);
            if (i >= 0) PhuongAn[i] = p; else PhuongAn.Add(p);
            CapNhatBangPa();
            PhatDoi();
        }

        // bảng PHƯƠNG ÁN trong KetQua.So (thuyết minh HTML, Table CAD của PCCC_TT_SODOKG) lập lại theo PhuongAn hiện có — không giữ bảng chụp lúc Tính
        static void CapNhatBangPa()
        {
            if (KetQua == null || KetQua.So == null) return;
            KetQua.So.Bang.RemoveAll(b => b.Ten == "PHƯƠNG ÁN");
            if (PhuongAn.Count > 0) KetQua.So.Bang.Add(BangPhuongAn());
        }

        static int TimPa(string ten)
        {
            for (int i = 0; i < PhuongAn.Count; i++) if (string.Equals(PhuongAn[i].Ten, ten, StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }

        public static void XoaPhuongAn(string ten)
        {
            int n = PhuongAn.RemoveAll(p => string.Equals(p.Ten, ten, StringComparison.OrdinalIgnoreCase));
            if (n > 0) { CapNhatBangPa(); PhatDoi(); }
        }

        public static BangKq BangPhuongAn()
        {
            BangKq b = new BangKq();
            b.Ten = "PHƯƠNG ÁN";
            b.Cot = new string[] { "Tên", "Nhóm", "Vùng (n; Stt m²)", "Q_CT (l/s)", "Q bơm (l/s)", "PB (MPa)", "PB (m)", "W bể (m³)" };
            double qb = double.NaN, pb = double.NaN, pbm = double.NaN, w = double.NaN;
            foreach (KetQuaMang p in PhuongAn)
            {
                b.Them(MucDat.ThongTin, p.Ten, p.Nhom, p.N + "; " + SoVn.Viet(p.Stt, 1), SoVn.Viet(p.Qct, 2), SoVn.Viet(p.Qbom, 2),
                    SoVn.Viet(p.PB, 3), SoVn.Viet(p.PB_m, 1), SoVn.Viet(p.WBe, 1));
                qb = Lon(qb, p.Qbom); pb = Lon(pb, p.PB); pbm = Lon(pbm, p.PB_m); w = Lon(w, p.WBe);
            }
            b.Them(MucDat.Dat, "Bơm chọn = max", "", "Q theo B.3.8, áp theo B.3.9 của từng phương án", "", SoVn.Viet(qb, 2), SoVn.Viet(pb, 3), SoVn.Viet(pbm, 1), SoVn.Viet(w, 1));
            return b;
        }

        static double Lon(double a, double b)
        {
            if (double.IsNaN(b)) return a;
            return double.IsNaN(a) || b > a ? b : a;
        }

        // ---------------- xuất ----------------

        /// Ghi thuyết minh HTML; chưa có kết quả ⇒ InvalidOperationException nêu việc cần làm (UI / lệnh hiện Message).
        public static string GhiThuyetMinh(string thuMuc)
        {
            if (KetQua == null) throw new InvalidOperationException("Chưa có kết quả: bấm Tính (hoặc chạy PCCC_TT_THUYLUC) trước khi ghi thuyết minh.");
            if (KetQua.So == null) { KetQua.So = new SoTinh(); foreach (string l in KetQua.Loi) KetQua.So.GhiChu.Add(l); }
            CapNhatBangPa();
            string md = null;
            string f = TimDuLieu.FileTriThuc(FILE_TRI_THUC);
            if (f != null) md = MdHtml.LayMuc(TimDuLieu.DocChu(f), 9);
            else if (!KetQua.So.GhiChu.Contains("Không tìm thấy " + FILE_TRI_THUC)) KetQua.So.GhiChu.Add("Không tìm thấy " + FILE_TRI_THUC + " — thuyết minh không có phụ lục căn cứ.");
            return ThuyetMinhHtml.Ghi(KetQua.So, md, string.IsNullOrEmpty(thuMuc) ? ThuMucKq : thuMuc, "THUY_LUC");
        }

        public static string DongQuet()
        {
            DuLieuQuet d = DuLieu;
            if (d == null) return "tang=0 doan=0 dau=0 hong=0 ong_dung=0 thieu_dn=0 dau_le=0 roi=0 minsert=0 dau_trong_block=0 ong_khac=0 chi_hong=0 nguon_them=0 nhan=" + Nhan.Count + " " + DemNguonK(null);
            HashSet<string> dung = new HashSet<string>(StringComparer.Ordinal);
            int thieu = 0;
            if (Mang != null)
                foreach (DoanMang m in Mang.Doan)
                {
                    if (m.Dn <= 0) thieu++;
                    if (m.OngDung) { string k = m.Khoa; int h = k.LastIndexOf('#'); dung.Add(h > 0 ? k.Substring(0, h) : k); }
                }
            return "tang=" + d.Tang.Count + " doan=" + d.Doan.Count + " dau=" + d.Dau.Count + " hong=" + d.Hong.Count + " ong_dung=" + dung.Count +
                " thieu_dn=" + thieu + " dau_le=" + (Mang == null ? 0 : Mang.DauLe.Count) + " roi=" + (Mang == null ? 0 : Mang.SoThanhPhanRoi) +
                " minsert=" + d.SoMInsert + " dau_trong_block=" + d.SoDauTrongBlock + " ong_khac=" + d.SoOngKhac +
                " chi_hong=" + (ThamSoTl.ChiHong(d) ? 1 : 0) + " nguon_them=" + d.NguonThem.Count + " nhan=" + Nhan.Count + " " + DemNguonK(d);
        }

        /// "k_xdata=.. k_thuoc_tinh=.. k_chu=.. k_ten_block=.. k_ghi_chu=.. k_nhap=.. k_mac_dinh=.." (số đầu theo nguồn K; dòng QUET + thẻ Số quét được).
        public static string DemNguonK(DuLieuQuet d)
        {
            string[] ma = { "xdata", "thuoc_tinh", "chu", "ten_block", "ghi_chu", "nhap", "" };
            int[] n = new int[ma.Length];
            if (d != null) foreach (DauTho x in d.Dau) { int i = Array.IndexOf(ma, x.NguonK ?? ""); n[i < 0 ? ma.Length - 1 : i]++; }
            StringBuilder s = new StringBuilder();
            for (int i = 0; i < ma.Length; i++) s.Append(i > 0 ? " " : "").Append("k_").Append(ma[i] == "" ? "mac_dinh" : ma[i]).Append('=').Append(n[i]);
            return s.ToString();
        }

        public static string KqJson()
        {
            KetQuaMang k = KetQua;
            StringBuilder s = new StringBuilder("{");
            s.Append("\"loi\":[");
            if (k == null) s.Append(Chuoi("chưa tính"));
            else for (int i = 0; i < k.Loi.Count; i++) { if (i > 0) s.Append(','); s.Append(Chuoi(k.Loi[i])); }
            s.Append(']');
            if (k == null) { s.Append(",\"pa\":").Append(PhuongAn.Count).Append(",\"ket_luan\":\"KHONG_DAT\"}"); return s.ToString(); }
            int dau = 0;
            if (Mang != null) foreach (NutMang n in Mang.Nut) if (n.Loai == LoaiNut.DauPhun) dau++;
            string chuDao = Mang != null && k.DauChuDao >= 0 && k.DauChuDao < Mang.Nut.Count ? Mang.Nut[k.DauChuDao].Nhan : "";
            s.Append(",\"canh_bao\":").Append(k.CanhBao.Count);
            s.Append(",\"chi_hong\":").Append(k.ChiHong ? "true" : "false");
            s.Append(",\"nguon_them\":").Append(DuLieu == null ? 0 : DuLieu.NguonThem.Count);
            s.Append(",\"nhan\":").Append(Nhan.Count);
            s.Append(",\"dau\":").Append(dau);
            s.Append(",\"doan\":").Append(Mang == null ? 0 : Mang.Doan.Count);
            s.Append(",\"hoat_dong\":").Append(k.DauHoatDong.Count);
            s.Append(",\"chu_dao\":").Append(Chuoi(chuDao));
            So(s, "q1", k.Q1); So(s, "p1", k.P1); So(s, "stt", k.Stt); So(s, "qyc", k.Qyc); So(s, "qct", k.Qct);
            So(s, "pnguon", k.PNguon); So(s, "pj", k.PJ); So(s, "pb", k.PB); So(s, "pb_m", k.PB_m); So(s, "qbom", k.Qbom);
            So(s, "be", k.WBe); So(s, "vmax", k.VMax); So(s, "ap_hong", k.ApHong);
            s.Append(",\"so_khoi_vong\":").Append(k.SoKhoiVong);
            // khối vòng đã quy (mục 4.3b): n, x theo nhãn nút (như chu_dao), loại 0 vòng đơn | 1 khối nhiều vòng | 2 x giữa vùng; px1/px2 áp cuối hai nửa (null khi loại 2)
            s.Append(",\"khoi\":[");
            for (int i = 0; i < k.NutKhoi.Count; i++)
            {
                int[] kv = k.NutKhoi[i];
                double[] px = i < k.PxKhoi.Count ? k.PxKhoi[i] : new double[] { double.NaN, double.NaN };
                if (i > 0) s.Append(',');
                s.Append("{\"n\":").Append(Chuoi(NhanNut(kv[0]))).Append(",\"x\":").Append(Chuoi(NhanNut(kv[1])))
                 .Append(",\"loai\":").Append(kv[3]).Append(",\"so_doan\":").Append(kv[2]);
                So(s, "px1", px[0]); So(s, "px2", px[1]);
                s.Append('}');
            }
            s.Append(']');
            s.Append(",\"cach_giai\":").Append(Chuoi(k.CachGiai));
            s.Append(",\"pa\":").Append(PhuongAn.Count);
            string kl = "KHONG_DAT";
            if (k.Loi.Count == 0 && k.So != null)
            {
                MucDat m = k.So.KetLuan();
                kl = m == MucDat.KhongDat ? "KHONG_DAT" : m == MucDat.CanhBao ? "CANH_BAO" : "DAT";
            }
            s.Append(",\"ket_luan\":\"").Append(kl).Append("\"}");
            return s.ToString();
        }

        static string NhanNut(int v) { return Mang != null && v >= 0 && v < Mang.Nut.Count ? Mang.Nut[v].Nhan : ""; }

        static void So(StringBuilder s, string khoa, double x)
        {
            s.Append(",\"").Append(khoa).Append("\":");
            s.Append(double.IsNaN(x) || double.IsInfinity(x) ? "null" : x.ToString("R", CultureInfo.InvariantCulture));
        }

        static string Chuoi(string x)
        {
            StringBuilder s = new StringBuilder("\"");
            foreach (char c in x ?? "")
            {
                if (c == '"') s.Append("\\\"");
                else if (c == '\\') s.Append("\\\\");
                else if (c < ' ') s.Append("\\u").Append(((int)c).ToString("x4"));
                else s.Append(c);
            }
            return s.Append('"').ToString();
        }

        /// Ghi KQ.json (UTF-8 không BOM) vào thư mục kết quả; trả đường dẫn.
        internal static string GhiKqJson(string thuMuc)
        {
            string d = string.IsNullOrEmpty(thuMuc) ? (string.IsNullOrEmpty(ThuMucKq) ? Path.Combine(Path.GetTempPath(), "TKPCCC_TinhToan") : ThuMucKq) : thuMuc;
            Directory.CreateDirectory(d);
            string f = Path.Combine(d, "KQ.json");
            File.WriteAllText(f, KqJson(), new UTF8Encoding(false));
            return f;
        }
    }
}
