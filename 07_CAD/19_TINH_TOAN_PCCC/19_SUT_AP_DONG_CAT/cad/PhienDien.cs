// PhienDien.cs — phép tính 19 (sụt áp, thiết bị đóng cắt điện): số liệu của phiên, tham số DN_*, trình tự tính cả bảng lộ, phép kiểm, quét lại, xuất.
// Công thức, căn cứ: 01_TRI_THUC_TINH/19_SUT_AP_DONG_CAT.md; trị số: 03_DU_LIEU_TINH/dien_ha_ap.json. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.Dien
{
    public static class PhienDien
    {
        public const string DU_LIEU = BangDien.DU_LIEU, TRI_THUC = "19_SUT_AP_DONG_CAT.md", TEN = "19 · Sụt áp, đóng cắt điện";
        const string QC = "QCVN 12:2014/BXD ", QU = "quy ước, theo hồ sơ mẫu", ABB = "tham khảo ABB Electrical installation handbook Vol. 2 (2006), ";

        // tên phép kiểm trong SoTinh.Kiem
        public const string KT_DONG = "Dòng điện và thiết bị bảo vệ", KT_CAP = "Dòng cho phép của cáp", KT_SUT_AP = "Sụt áp cộng dồn", KT_PHIA_TREN = "Đủ đường cấp điện từ nguồn",
            KT_CAT = "Khả năng cắt ngắn mạch", KT_VI_TRI = "Chỗ đặt thiết bị bảo vệ", KT_CUOI_DAY = "Cắt tức thời khi ngắn mạch cuối dây", KT_CHON_LOC = "Chọn lọc giữa hai cấp",
            KT_TIET_DIEN = "Tiết diện dây pha nhỏ nhất", KT_TRUNG_TINH = "Tiết diện dây trung tính", KT_PE = "Tiết diện dây PE", KT_CAP_CHAY = "Cáp chống cháy",
            KT_TONG_P = "Công suất lộ tổng", KT_KHOI_DONG = "Khởi động động cơ", KT_KHUNG = "Cỡ khung thiết bị", KT_XEP = "Cách xếp cáp và cách lắp", KT_DU_SO = "Đủ số liệu", KT_NHU_CAU = "Hệ số nhu cầu của bơm";

        // ----- phiên (một bản vẽ một lúc) -----
        public static readonly List<LoDien> Lo = new List<LoDien>();
        public static List<ThamSo> Ts = new List<ThamSo>();
        public static string BanVe = "", DauBanVe = "", ThuMucKq = null;
        public static string LoDangDo = ""; // ô Đến của lộ trang đang chọn, lệnh đo chiều dài đọc
        public static readonly List<string> LuuY = new List<string>(); // việc plugin tự làm, chỗ đọc không chắc ở lần quét gần nhất

        public static List<ThamSo> DamBaoThamSo() { if (Ts.Count == 0) Ts = TaoMacDinh(); return Ts; }

        /// Số liệu đang giữ quét từ bản vẽ khác (số gõ tay chưa quét lần nào thì dùng được cho mọi bản vẽ).
        public static bool KhacBanVe(string banVe) { return BanVe.Length > 0 && !string.Equals(BanVe, banVe ?? "", StringComparison.OrdinalIgnoreCase); }

        static string Khoa(LoDien l) { return BangDien.KhoaTen(l["TU"]) + "|" + BangDien.KhoaTen(l["DEN"]); }
        static bool Trong(LoDien l) { foreach (CotLo c in CotLo.Ds) if (l[c.Ma].Length > 0) return false; return true; }

        /// Kết quả một lần quét: ô đã sửa tay, lộ thêm tay giữ nguyên; lộ cũ có ô sửa tay mà bản vẽ không còn thì giữ và báo. Bản vẽ khác ⇒ bỏ hết số liệu cũ.
        public static void DatQuet(string banVe, KqDocSoDo q)
        {
            LuuY.Clear();
            if (KhacBanVe(banVe))
            {
                if (Lo.Exists(delegate(LoDien l) { return l.ThemTay || l.Tay.Count > 0; }) || Ts.Exists(delegate(ThamSo t) { return t.Nguon == NguonSo.Nhap; }))
                    LuuY.Add("Đã bỏ số liệu gõ tay của " + Path.GetFileName(BanVe) + ".");
                Lo.Clear(); Ts.Clear(); LoDangDo = "";
            }
            List<LoDien> cu = new List<LoDien>(Lo), daDo = Lo.FindAll(delegate(LoDien l) { return l["L"].Length > 0 && l.Tay.Contains("L"); }), moi = new List<LoDien>();
            GhiKhoaQuet(q.Lo);
            HashSet<string> khoa = new HashSet<string>();
            foreach (LoDien n in q.Lo) khoa.Add(n.KhoaQuet);
            foreach (LoDien n in q.Lo)
            {
                // khớp khoá lúc quét; rồi khoá đang hiện; rồi ô Đến (bản vẽ đổi tên tủ cấp). Lộ còn nguyên khoá trên bản vẽ thì để dành cho chính nó.
                // Tên gốc có ở nhiều lộ thì số đi kèm đổi theo thứ tự đọc sơ đồ: chỉ tin khoá lúc quét
                string tu = n["TU"]; LoDien n1 = n;
                LoDien c = cu.Find(delegate(LoDien l) { return l.KhoaQuet == n1.KhoaQuet; })
                    ?? cu.Find(delegate(LoDien l) { return !khoa.Contains(l.KhoaQuet) && Khoa(l) == Khoa(n1) && (l.ThemTay || DuyNhat(l, Lo) && DuyNhat(n1, q.Lo)); })
                    ?? cu.Find(delegate(LoDien l) { return !khoa.Contains(l.KhoaQuet) && BangDien.KhoaTen(l["DEN"]) == BangDien.KhoaTen(n1["DEN"]) && DuyNhat(l, Lo) && DuyNhat(n1, q.Lo); });
                if (c != null)
                {
                    cu.Remove(c);
                    if (c.KhoaQuet.Length > 0 && c.Tay.Contains("L") && c["L"].Length > 0 && c.KhoaQuet.Split('|')[0] != n.KhoaQuet.Split('|')[0])
                        LuuY.Add(n["DEN"] + ": tủ cấp đổi từ " + (c["TU"].Length > 0 ? c["TU"] : "(trống)") + " sang " + (tu.Length > 0 ? tu : "(trống)") + ", L = " + c["L"] + " m đang giữ là số đo cũ, đo lại.");
                    List<string> khac = new List<string>();
                    foreach (CotLo o in CotLo.Ds)
                    {
                        if (!c.Tay.Contains(o.Ma) && !(c.ThemTay && c[o.Ma].Length > 0)) continue;
                        if (n[o.Ma].Length > 0 && n[o.Ma] != c[o.Ma]) khac.Add(o.Ten + " = " + (c[o.Ma].Length > 0 ? c[o.Ma] : "(trống)") + " (bản vẽ " + n[o.Ma] + ")");
                        n[o.Ma] = c[o.Ma]; n.Tay.Add(o.Ma);
                    }
                    n.DenCu = c.DenCu;
                    if (khac.Count > 0) LuuY.Add(n.DenQuet + ": giữ ô sửa tay " + string.Join(", ", khac.ToArray()) + ".");
                }
                moi.Add(n);
            }
            List<string> bo = new List<string>();
            foreach (LoDien l in cu) if (!l.ThemTay && l.Tay.Count == 0) bo.Add(l["DEN"]);
            cu.RemoveAll(delegate(LoDien l) { return l.ThemTay ? Trong(l) : l.Tay.Count == 0; });
            moi.AddRange(cu);
            Lo.Clear(); Lo.AddRange(cu); // DoiDen chỉ được đổi ô Từ của các lộ giữ lại, không đụng lộ vừa đọc và lộ sắp bỏ
            foreach (LoDien l in cu)
            {
                string den = l["DEN"], ten = den;
                if (CoTen(q.Lo, den)) // trùng tên thì cả bảng không tính được
                {
                    string goc = ten = den + " (" + (l["TU"].Length > 0 ? l["TU"] : "lộ cũ") + ")";
                    for (int i = 2; CoTen(moi, ten); i++) ten = goc + " " + i;
                    DoiDen(l, ten);
                }
                string doi = ten == den ? "" : ", đổi tên thành " + ten + " vì trùng tên lộ vừa đọc";
                if (!l.ThemTay) { l.KhongConBv = true; LuuY.Add(den + ": không có trong vùng vừa quét, giữ lại vì có ô sửa tay" + doi + "; không dùng thì xoá lộ."); }
                else if (doi.Length > 0) LuuY.Add(den + ": lộ thêm tay" + doi + ".");
            }
            if (bo.Count > 0) LuuY.Add("Không có trong vùng quét, đã bỏ lộ: " + string.Join(", ", bo.ToArray()) + ".");
            // tủ đã đổi tên bằng tay: lộ quét về còn ghi tên cũ thì theo tên mới
            foreach (LoDien t in moi)
            {
                string ten = BangDien.KhoaTen(t.DenQuet);
                if (ten.Length == 0 || t["DEN"].Length == 0 || moi.Exists(delegate(LoDien l) { return BangDien.KhoaTen(l["DEN"]) == ten; })) continue;
                foreach (LoDien l in moi) if (!l.ThemTay && !l.Tay.Contains("TU") && BangDien.KhoaTen(l["TU"]) == ten) l["TU"] = t["DEN"];
            }
            foreach (KeyValuePair<string, List<LoDien>> g in TheoTu(q.Lo))
            {
                LoDien lech = daDo.Find(delegate(LoDien l) { return TuGoc(l) == g.Key && l.SoCung != g.Value.Count; });
                if (lech != null)
                    LuuY.Add("Số lộ cùng tên ở tủ " + (g.Value[0]["TU"].Length > 0 ? g.Value[0]["TU"] : "(trống)") + " đổi từ " + lech.SoCung + " thành " + g.Value.Count + ", chiều dài đã đo có thể sang nhầm lộ, xem lại L: "
                        + string.Join(", ", g.Value.ConvertAll(delegate(LoDien l) { return l["DEN"]; }).ToArray()) + ".");
                foreach (LoDien l in cu) if (TuGoc(l) == g.Key) l.SoCung = g.Value.Count; // lộ giữ lại: lần sau không nhắc nữa
            }
            Lo.Clear(); Lo.AddRange(moi);
            ThamSo s = Tim(DamBaoThamSo(), "DN_SBA");
            if (!double.IsNaN(q.SBa) && s.Nguon != NguonSo.Nhap) { s.GiaTri = V(q.SBa); s.Nguon = NguonSo.BanVe; }
            else if (double.IsNaN(q.SBa) && s.Nguon == NguonSo.BanVe && s.GiaTri.Length > 0) LuuY.Add("Vùng vừa quét không có chữ kVA: đang giữ công suất máy biến áp " + s.GiaTri + " kVA đọc ở lần quét trước, xem lại.");
            LuuY.AddRange(q.LuuY);
            BanVe = banVe ?? "";
        }

        static bool CoTen(List<LoDien> lo, string den) { string t = BangDien.KhoaTen(den); return t.Length > 0 && lo.Exists(delegate(LoDien l) { return BangDien.KhoaTen(l["DEN"]) == t; }); }

        /// Ghi DenQuet, KhoaQuet = tủ|tên gốc|thứ tự trong tủ, SoCung. Tên gốc: số bộ đọc sơ đồ thêm cho lộ trùng tên đổi theo thứ tự đọc cả bản vẽ, nên không kể.
        static void GhiKhoaQuet(List<LoDien> lo)
        {
            Dictionary<string, int> dem = new Dictionary<string, int>();
            foreach (LoDien l in lo)
            {
                l.DenQuet = l["DEN"];
                string k = BangDien.KhoaTen(l["TU"]) + "|" + BangDien.KhoaTen(l.DenGoc.Length > 0 ? l.DenGoc : l["DEN"]); int n;
                dem[k] = n = dem.TryGetValue(k, out n) ? n + 1 : 1;
                l.KhoaQuet = k + "|" + n;
            }
            foreach (LoDien l in lo) l.SoCung = dem[TuGoc(l)];
        }
        /// Tủ|tên gốc của lộ quét về.
        static string TuGoc(LoDien l) { return l.KhoaQuet.Length == 0 ? "" : l.KhoaQuet.Substring(0, l.KhoaQuet.LastIndexOf('|')); }
        static Dictionary<string, List<LoDien>> TheoTu(List<LoDien> lo)
        {
            Dictionary<string, List<LoDien>> r = new Dictionary<string, List<LoDien>>();
            foreach (LoDien l in lo)
            {
                if (l.KhoaQuet.Length == 0) continue;
                if (!r.ContainsKey(TuGoc(l))) r[TuGoc(l)] = new List<LoDien>();
                r[TuGoc(l)].Add(l);
            }
            return r;
        }
        /// Tên gốc của lộ chỉ có một lần trong bảng; lộ thêm tay không có tên gốc.
        static bool DuyNhat(LoDien l, List<LoDien> lo)
        {
            return l.KhoaQuet.Length == 0 || lo.FindAll(delegate(LoDien x) { return x.KhoaQuet.Length > 0 && x.KhoaQuet.Split('|')[1] == l.KhoaQuet.Split('|')[1]; }).Count == 1;
        }

        /// Ghi chiều dài đo được vào lộ có ô Đến = den; cong: cộng vào số đang có. false (ô L giữ nguyên) khi không có lộ đó, hoặc phải cộng mà số đang có không đọc được.
        public static bool DatChieuDai(string den, double met, bool cong)
        {
            LoDien l = Lo.Find(delegate(LoDien x) { return BangDien.KhoaTen(x["DEN"]) == BangDien.KhoaTen(den); });
            if (l == null || BangDien.KhoaTen(den).Length == 0) return false;
            string loi;
            double co = SoVn.DocO(l["L"], "m", out loi);
            if (cong && loi.Length > 0)
            {
                string cau = l["DEN"] + ": chưa cộng chiều dài vừa đo, sửa ô L trước (" + loi + ").";
                if (!LuuY.Contains(cau)) LuuY.Add(cau);
                return false;
            }
            l["L"] = SoVn.VietGon(met + (cong && !double.IsNaN(co) ? co : 0), 2);
            l.Tay.Add("L");
            return true;
        }

        /// Sơ đồ không ghi tủ cấp cho lộ này và người dùng chưa gõ: không coi là nối tới tủ nguồn. Lộ thêm tay để trống ô Từ thì là tủ nguồn.
        static bool KhongRoTu(LoDien l) { return l.KhoaQuet.Length > 0 && l["TU"].Length == 0; }

        /// Người dùng đổi ô Đến của một lộ: các lộ nhận điện từ tủ đó đổi ô Từ theo. Tên cũ hoặc tên mới đang là của lộ khác thì không biết lộ con thuộc tủ nào, để nguyên.
        public static void DoiDen(LoDien l, string den)
        {
            string cu = BangDien.KhoaTen(l["DEN"].Length > 0 ? l["DEN"] : l.DenCu), moi = BangDien.KhoaTen(den), nguon = BangDien.KhoaTen(Tim(DamBaoThamSo(), "DN_NGUON").GiaTri);
            if (cu.Length > 0 && moi.Length > 0 && cu != moi && !Lo.Exists(delegate(LoDien x) { string t = BangDien.KhoaTen(x["DEN"]); return x != l && (t == cu || t == moi); }))
                foreach (LoDien x in Lo)
                    if (x != l && !Trong(x) && !KhongRoTu(x) && (x["TU"].Length > 0 ? BangDien.KhoaTen(x["TU"]) : nguon) == cu) { x["TU"] = den; x.Tay.Add("TU"); } // Tay: quét lại không trả về tên cũ
            l.DenCu = moi.Length > 0 ? "" : l["DEN"].Length > 0 ? l["DEN"] : l.DenCu;
            l["DEN"] = den; l.Tay.Add("DEN");
        }

        // ----- tham số -----
        const string TU_DONG = "TU DONG"; // DN_NHOM: cách xếp theo cách lắp của từng lộ
        const int SOI_MAX = 6;             // máy thêm cáp song song tới số này

        static ThamSo O(List<ThamSo> ds, string ma, string nhom, string ten, string ky, string dv, string gt, double min, double max, string canCu, string ghiChu, params string[] chon)
        {
            ThamSo t = new ThamSo();
            t.Ma = ma; t.Nhom = nhom; t.Ten = ten; t.KyHieu = ky; t.DonVi = dv; t.GiaTri = gt; t.GiaTriMacDinh = gt; t.Min = min; t.Max = max; t.CanCu = canCu; t.GhiChu = ghiChu;
            t.Nguon = t.NguonTrong = gt.Length > 0 || ma == "DN_SBA" ? NguonSo.MacDinh : NguonSo.Tinh; // ô trống được: máy tự lấy
            if (chon.Length > 0) t.LuaChon = chon;
            ds.Add(t);
            return t;
        }

        static string V(double x) { return SoVn.VietGon(x, 6); }

        public static List<ThamSo> TaoMacDinh()
        {
            List<ThamSo> d = new List<ThamSo>();
            const string NG = "Nguồn điện", TT = "Tải và giới hạn", CA = "Cáp", HS = "Hệ số dòng cho phép", TB = "Thiết bị đóng cắt";
            double KO = double.NaN;
            O(d, "DN_NGUON", NG, "Tên tủ nguồn", "", "", "Tủ điện tổng", KO, KO, "", "Tủ đầu tiên của bảng; TBA, MBA, MSB, trạm biến áp cũng được coi là nguồn");
            O(d, "DN_U1", NG, "Điện áp pha", "U1", "V", "220", 100, 300, "TCVN 9206:2012 4.3", "Lộ 1 pha");
            O(d, "DN_U3", NG, "Điện áp dây", "U3", "V", "380", 200, 700, "TCVN 9206:2012 4.3", "Lộ 3 pha");
            O(d, "DN_SBA", NG, "Công suất máy biến áp", "SBA", "kVA", "", 10, 10000, QC + "2.6.5.1", "Đọc từ sơ đồ hoặc gõ. Trống = chưa kiểm được khả năng cắt");
            O(d, "DN_UK", NG, "Điện áp ngắn mạch máy biến áp", "uk", "%", "", 1, 20, "tham khảo IEC 60076-5 bảng 1", "Trống = tra theo công suất máy biến áp");
            O(d, "DN_DU0", NG, "Sụt áp có sẵn tới tủ nguồn", "ΔU0", "%", "0", 0, 10, QC + "2.1.7", "Từ máy biến áp tới tủ nguồn");
            O(d, "DN_COS", TT, "Hệ số công suất mặc định", "cosφ", "", "0,8", 0.1, 1, QU, "Dùng cho lộ để trống ô cosφ; lộ cấp cho tủ thì gộp từ các lộ nhận điện");
            O(d, "DN_KAT", TT, "Hệ số an toàn dòng tính toán", "K", "", "1,2", 1, 3, QU, "Itt = K·Idm");
            O(d, "DN_DU_MAX", TT, "Sụt áp cho phép tới tải", "ΔUmax", "%", V(BangDien.H("du_max")), 0.5, 15, QC + "2.1.7", "Cộng dồn từ tủ nguồn tới tải. Gõ quá 5 % thì lộ vượt 5 % có cảnh báo");
            O(d, "DN_DU_TU", TT, "Sụt áp tới tủ khi máy chọn dây", "", "%", "3", 0.5, 15, QU, "Chừa phần còn lại cho các lộ sau tủ; không phải điều kiện đạt");
            O(d, "DN_DU_KD", TT, "Sụt áp cho phép khi khởi động", "ΔUkđ", "%", V(BangDien.H("du_kd")), 1, 40, "TCVN 9206:2012 4.5", "Chỉ kiểm được động cơ có ô Ikđ/Idm");
            O(d, "DN_COS_KD", TT, "cosφ lúc khởi động", "cosφkđ", "", "0,35", 0.1, 1, "quy ước", "Có số của hãng thì sửa");
            O(d, "DN_CAP", CA, "Loại cáp mặc định", "", "", "Cu/XLPE/PVC-FR", KO, KO, "TCVN 9207:2012 5.3", "Dùng cho lộ để trống ô Loại cáp, kể cả để biết cách điện");
            O(d, "DN_CACH_DIEN", CA, "Cách điện mặc định", "", "", "XLPE", KO, KO, "", "Chỉ dùng khi tên cáp (ô Loại cáp, trống thì Loại cáp mặc định) không cho biết: XLPE, CXV; PVC, CV, CVV, VV", "XLPE", "PVC");
            O(d, "DN_CACH", CA, "Cách lắp mặc định", "", "", "E", KO, KO, ABB + "bảng 3", "B1: dây đơn trong ống; B2: cáp trong ống, hộp; C: sát tường, trần; E: cáp nhiều ruột trên thang, máng; F: cáp một ruột trên thang, máng; D: chôn đất", "B1", "B2", "C", "E", "F", "D");
            O(d, "DN_X", CA, "Điện kháng cáp", "x", "Ω/km", "", 0, 1, "tham khảo", "Trống = " + V(BangDien.H("x_nho")) + " tới " + V(BangDien.H("x_moc")) + " mm², " + V(BangDien.H("x_lon")) + " từ cỡ lớn hơn");
            O(d, "DN_L_CONG", CA, "Cộng thêm mỗi tuyến khi đo", "", "m", "0", 0, 500, "", "Đoạn đứng, đấu nối không có trên mặt bằng");
            O(d, "DN_NHOM", HS, "Cách xếp cáp", "", "", TU_DONG, KO, KO, ABB + "bảng 5", "TU DONG: theo cách lắp của từng lộ (E, F: THANG; C: TUONG; B1, B2: BO). THANG: một lớp trên thang cáp; MANG: máng đục lỗ; TUONG: sát tường, sàn, máng kín; BO: bó chung, trong ống; RIENG: đi riêng", TU_DONG, "THANG", "MANG", "TUONG", "BO", "RIENG");
            O(d, "DN_SO_MACH", HS, "Số mạch đi chung", "", "", "", 1, 100, ABB + "bảng 5, bảng 11", "Trống = tổng số cáp trong bảng, kể cả cáp song song máy chọn; cáp chôn đếm riêng");
            O(d, "DN_NHIET", HS, "Nhiệt độ không khí", "", "°C", "40", 10, 80, ABB + "bảng 4", "Tra K6");
            O(d, "DN_NHIET_DAT", HS, "Nhiệt độ đất", "", "°C", "25", 10, 80, ABB + "bảng 10", "Tra K1, chỉ dùng cho cách lắp D");
            O(d, "DN_K1", HS, "Hệ số nhiệt độ đất", "K1", "", "", 0.1, 2, ABB + "bảng 10", "Trống = tra theo nhiệt độ đất. Chỉ dùng cho cách lắp D");
            O(d, "DN_K2", HS, "Độ chôn sâu", "K2", "", "1", 0.1, 2, QU, "Chỉ dùng cho cách lắp D");
            O(d, "DN_K3", HS, "Nhiệt trở đất", "K3", "", "1", 0.1, 2, ABB + "bảng 14", "Chỉ dùng cho cách lắp D");
            O(d, "DN_K4", HS, "Nhóm mạch chôn trong đất", "K4", "", "", 0.1, 2, ABB + "bảng 11", "Trống = tra theo số mạch đi chung, coi như chôn sát nhau. Chỉ dùng cho cách lắp D");
            O(d, "DN_AT_MIN", TB, "AT nhỏ nhất", "", "A", "10", 1, 100, QU, "Máy không chọn thiết bị nhỏ hơn");
            O(d, "DN_DT", TB, "Đặc tính cắt của MCB", "", "", "C", KO, KO, "tham khảo EN 60898-1", "B: 3–5·In; C: 5–10·In; D: 10–20·In", "B", "C", "D");
            return d;
        }

        public static ThamSo Tim(List<ThamSo> ds, string ma)
        {
            foreach (ThamSo t in ds) if (t.Ma == ma) return t;
            return null;
        }

        /// Tên ô tham số như trên màn hình, để câu báo chỉ đúng chỗ: "ô Loại cáp mặc định".
        internal static string TenO(string ma) { return "ô " + Tim(TaoMacDinh(), ma).Ten; }

        // ----- tính -----
        /// Một lộ đang tính: số đọc từ ô, chỗ của nó trong cây, tổng trở dồn từ nguồn.
        class Nut
        {
            public LoDien Lo; public KqLo Kq; public string KTu, KDen, Loai, Tb, CachDien;
            public Dictionary<string, double> So = new Dictionary<string, double>();
            public Nut Cha; public readonly List<Nut> Con = new List<Nut>();
            public bool Nguon, BaPha; public int PhaGo; public string OPha; // Nguon: nhận điện thẳng từ tủ nguồn; PhaGo: 0 = các ô không cho biết; OPha: ô nói số pha
            public double At, Af, S, N, Pe, Soi, L, Icu;
            public bool HetCo;                                // ô Dây pha, Số cáp trống mà cả 6 cáp cỡ lớn nhất cũng không đủ
            public double Dem = 1;                            // số cáp kể vào số mạch đi chung
            public double RPha, XPha, RTt, XTt;               // Ω từ sau máy biến áp tới cuối lộ, ruột ở 20 °C: dây pha, trung tính
            public double LsPha, LsTt;                        // m/mm², kể mọi sợi song song: phần của các lộ sau tính tiếp
            public double O(string ma) { return So[ma]; }
            public string Ten { get { return Lo["DEN"]; } }
            /// Số của ô; trống thì lấy số máy chọn và ghi vào DeXuat.
            public double Chon(string ma, double may)
            {
                double x = So[ma];
                if (!double.IsNaN(x)) return x;
                if (!double.IsNaN(may)) Kq.DeXuat[ma] = SoVn.VietGon(may, 3);
                return may;
            }
            public string Chu(string ma, string may)
            {
                if (Lo[ma].Length > 0) return Lo[ma];
                Kq.DeXuat[ma] = may;
                return may;
            }
        }

        public static KqDien Tinh()
        {
            KqDien kq = Tinh(Lo, DamBaoThamSo(), BanVe);
            if (kq.So == null || BanVe.Length == 0) return kq;
            List<string> sua = new List<string>(), them = new List<string>(), mat = new List<string>();
            foreach (LoDien l in kq.Lo)
            {
                List<string> o = new List<string>();
                foreach (CotLo c in CotLo.Ds) if (l.Tay.Contains(c.Ma) && c.Ma != "L" && l[c.Ma].Length > 0) o.Add(c.Ten + " = " + l[c.Ma]);
                if (l.ThemTay) them.Add(l["DEN"]); else if (o.Count > 0) sua.Add(l["DEN"] + " (" + string.Join(", ", o.ToArray()) + ")");
                if (l.KhongConBv) mat.Add(l["DEN"]);
            }
            if (sua.Count > 0) kq.So.GhiChu.Add("Ô sửa tay, không lấy theo sơ đồ: " + string.Join("; ", sua.ToArray()) + ".");
            if (them.Count > 0) kq.So.GhiChu.Add("Lộ thêm tay, không có trên sơ đồ: " + string.Join(", ", them.ToArray()) + ".");
            if (mat.Count > 0) Nhac(kq, "Lộ không có trong vùng vừa quét, giữ theo số gõ tay: " + string.Join(", ", mat.ToArray()) + ".");
            return kq;
        }

        /// Câu ghi vào thuyết minh và cả dưới bảng trên bản vẽ.
        static void Nhac(KqDien kq, string cau) { kq.So.GhiChu.Add(cau); kq.GhiChuBang.Add(cau); }

        public static KqDien Tinh(List<LoDien> lo, List<ThamSo> ts, string banVe)
        {
            KqDien kq = new KqDien();
            kq.BanVe = banVe ?? "";
            DocThamSo(ts, kq.Loi);
            List<Nut> ds = DocLo(lo, kq.Loi);
            if (kq.Loi.Count == 0) ds = NoiCay(ds, ts, kq.Loi);
            if (kq.Loi.Count > 0) { foreach (LoDien l in lo) l.Kq = null; return kq; }

            kq.SBa = G(ts, "DN_SBA");
            if (!double.IsNaN(kq.SBa))
            {
                kq.Uk = double.IsNaN(G(ts, "DN_UK")) ? BangDien.Uk(kq.SBa) : G(ts, "DN_UK");
                kq.IkNguon = TinhDien.IkMax(U20(ts), 0, TinhDien.XBienAp(kq.SBa, kq.Uk, U20(ts)));
            }
            double go = G(ts, "DN_SO_MACH");
            bool tuDem = double.IsNaN(go);
            double[] soMach = { go, go }; // [0] cáp trong không khí, [1] cáp chôn: hai bên không nung nhau nên đếm riêng
            if (tuDem) { soMach[0] = soMach[1] = 0; foreach (Nut n in ds) soMach[Chon(n, ts)] += double.IsNaN(n.O("SOI")) ? 1 : n.O("SOI"); }
            while (true)
            {
                for (int i = ds.Count - 1; i >= 0; i--) TaiVaThietBi(ds[i], ts);
                foreach (Nut n in ds) CapVaSutAp(n, ts, soMach[Chon(n, ts)], kq);
                double[] dem = new double[2];
                foreach (Nut n in ds)
                {
                    if (n.HetCo) n.Dem = SOI_MAX; // hết cỡ dây: cần từ 6 cáp trở lên, không phải 1
                    else if (!double.IsNaN(n.S) || n.Soi > n.Dem) n.Dem = n.Soi; // chưa có dây (số mạch vừa vượt bảng hệ số): giữ số cáp của lượt trước
                    dem[Chon(n, ts)] += n.Dem;
                }
                if (!tuDem || dem[0] <= soMach[0] && dem[1] <= soMach[1]) break;
                for (int i = 0; i < 2; i++) soMach[i] = Math.Max(soMach[i], dem[i]); // máy vừa thêm cáp song song: đi chung nhiều cáp hơn thì hệ số nhóm nhỏ hơn, tính lại. Số mạch chỉ tăng, mỗi lộ tối đa 6 cáp nên chắc chắn dừng
            }
            foreach (Nut n in ds)
            {
                kq.Lo.Add(n.Lo);
                foreach (string t in n.Kq.Thieu) kq.Thieu.Add(n.Ten + ": " + t);
            }

            SoTinh so = new SoTinh();
            kq.So = so;
            so.TieuDe = "Thuyết minh tính sụt áp, chọn cáp và thiết bị đóng cắt điện";
            so.HangMuc = TEN; so.BanVe = kq.BanVe; so.CheDo = kq.BanVe.Length == 0 ? "Nhập tay" : "Theo bản vẽ";
            so.DsThamSo = ts;
            KiemTra(so, ds, ts, kq);
            if (ds.Exists(delegate(Nut n) { return n.Loai == "DONG_CO"; }))
                so.GhiChu.Add("Động cơ chữa cháy, hút khói: nơi cắt quá tải làm mất điện gây nguy hiểm lớn hơn thì thiết bị bảo vệ quá tải không được tự động cắt, mà phải có biện pháp theo dõi quá tải (" + QC + "2.3.8.3).");
            List<string> motPha = new List<string>();
            foreach (Nut n in ds)
            {
                int dem = n.BaPha && !n.Kq.MotPha ? Dem1Pha(n) : 0;
                if (dem > 0) motPha.Add(n.Ten + " (" + dem + " lộ 1 pha)");
            }
            if (motPha.Count > 0) Nhac(kq, "Lộ 3 pha cấp cho tải 1 pha, dòng điện tính như tải chia đều ba pha: " + string.Join(", ", motPha.ToArray()) + ". Phải nối các lộ 1 pha đều vào ba pha; dồn lệch thì dòng điện và sụt áp của pha nặng nhất lớn hơn số đã tính.");
            string ten = Ten(ds, delegate(Nut n) { return n.Kq.MotPha; });
            if (ten.Length > 0) Nhac(kq, "Lộ 3 pha chỉ cấp một tải 1 pha, dòng điện và sụt áp tính theo 1 pha: " + ten + ".");
            ten = Ten(ds, delegate(Nut n) { return !n.BaPha && n.OPha == "Pha" && n.Lo["PHA"].Length == 0 && n.Lo["LOI"] == "3C"; });
            if (ten.Length > 0) Nhac(kq, "Cáp 3 lõi, không có số pha, số cực: tính là 1 pha (hai lõi và dây PE), tải 3 pha thì gõ ô Pha: " + ten + ".");
            if (BangDien.CachDienTen(C(ts, "DN_CAP")) == "XLPE" && C(ts, "DN_CACH_DIEN") == "PVC" && ds.Exists(delegate(Nut n) { return n.Lo["CAP"].Length == 0; }))
                Nhac(kq, TenO("DN_CACH_DIEN") + " ghi PVC nhưng " + TenO("DN_CAP") + " ghi " + C(ts, "DN_CAP") + " là XLPE: lộ để trống ô Loại cáp tính theo XLPE. Dùng cáp PVC thì sửa " + TenO("DN_CAP") + ".");
            ten = Ten(ds, delegate(Nut n) { return n.Kq.DuPhong && n.Kq.KhongCong; });
            if (ten.Length > 0) Nhac(kq, "Động cơ dự phòng không cộng vào công suất tủ cấp điện (TCVN 9206:2012 5.9): " + ten + ".");
            List<string> dongCo = new List<string>(); // bảng không có cột η, Ikđ/Idm: không ghi thì bấm lại Idm, P của tủ không ra
            foreach (Nut n in ds)
            {
                string eta = double.IsNaN(n.O("ETA")) ? "" : "η = " + V(n.O("ETA")), ist = double.IsNaN(n.O("IST")) ? "" : "Ikđ/Idm = " + V(n.O("IST"));
                if (eta.Length + ist.Length > 0) dongCo.Add(n.Ten + " (" + eta + (eta.Length > 0 && ist.Length > 0 ? "; " : "") + ist + ")");
            }
            if (dongCo.Count > 0) Nhac(kq, "Hiệu suất, bội số dòng khởi động đã gõ: " + string.Join(", ", dongCo.ToArray()) + ". Lộ không ghi η thì η = 1; tủ để trống ô P: P = Σ Ptt/η của các lộ nhận điện.");
            ten = Ten(ds, delegate(Nut n) { return n.Con.Exists(delegate(Nut c) { return c.Kq.KhongCong && !c.Kq.DuPhong; }); });
            if (ten.Length > 0) Nhac(kq, "Tủ có động cơ dự phòng lớn hơn tổng các tải khác, công suất tủ lấy theo động cơ dự phòng lớn nhất để chọn dây và thiết bị (TCVN 9206:2012 5.9): " + ten + ".");
            GhiTen(so, ds, delegate(Nut n) { return n.Soi >= 3; }, "Lộ từ 3 cáp song song (", "): một thiết bị bảo vệ chung không chắc tác động khi chạm chập trên một cáp thì phải đặt thiết bị bảo vệ ngắn mạch ở cả hai đầu của từng cáp (" + QC + "2.6.5.3 b).");
            GhiTen(so, ds, delegate(Nut n) { return n.Soi >= 4; }, "Lộ từ 4 cáp song song (", "): phải xem xét phương án dùng thanh dẫn (" + QC + "2.1.4.5).");
            so.GhiChu.Add("Chưa kiểm năng lượng nhiệt cho qua (" + QC + "2.6.5.4 b, c): cần số I²t của nhà chế tạo thiết bị.");
            so.GhiChu.Add("Dòng cho phép, hệ số hiệu chỉnh, điện kháng, công thức ngắn mạch lấy theo tài liệu nước ngoài, dùng tham khảo; yêu cầu bắt buộc theo " + QC + "và TCVN 9206:2012.");
            if (kq.Lo.Count > 0 && kq.Thieu.Count == 0) XuatDien.Buoc(so, kq);
            return kq;
        }

        /// Số lộ 1 pha phía sau, kể cả sau tủ con 3 pha.
        static int Dem1Pha(Nut n) { int t = 0; foreach (Nut c in n.Con) t += c.BaPha ? Dem1Pha(c) : 1; return t; }

        /// Một câu lưu ý kèm tên các lộ hợp điều kiện; không lộ nào thì không ghi.
        static void GhiTen(SoTinh so, List<Nut> ds, Predicate<Nut> chon, string truoc, string sau)
        {
            string ten = Ten(ds, chon);
            if (ten.Length > 0) so.GhiChu.Add(truoc + ten + sau);
        }
        static string Ten(List<Nut> ds, Predicate<Nut> chon) { return string.Join(", ", ds.FindAll(chon).ConvertAll(delegate(Nut n) { return n.Ten; }).ToArray()); }

        static double G(List<ThamSo> ts, string ma) { return Tim(ts, ma).So(); }
        static string C(List<ThamSo> ts, string ma) { return Tim(ts, ma).GiaTri.Trim(); }
        static double U20(List<ThamSo> ts) { return BangDien.H("he_so_u20") * G(ts, "DN_U3"); }

        static void DocThamSo(List<ThamSo> ts, List<string> loi)
        {
            foreach (ThamSo t in ts)
            {
                string l = t.NgoaiMien(), g = (t.GiaTri ?? "").Trim();
                if (l.Length > 0) loi.Add(l + ".");
                else if (g.Length == 0 && t.GiaTriMacDinh.Length > 0) loi.Add("Thiếu: " + t.Ten + ".");
                else if (t.LuaChon != null && Array.IndexOf(t.LuaChon, g) < 0) loi.Add(t.Ten + ": \"" + g + "\" không có trong danh sách chọn.");
                else if (t.Ma == "DN_CAP" && BangDien.CapNhom(g)) loi.Add(t.Ten + ": bảng dòng cho phép chỉ có ruột đồng.");
            }
            if (loi.Count > 0) return;
            double m = G(ts, "DN_SO_MACH");
            if (m != Math.Round(m) && !double.IsNaN(m)) loi.Add("Số mạch đi chung phải là số nguyên.");
        }

        /// Đọc ô của mọi lộ; lộ trống hết thì bỏ qua.
        static List<Nut> DocLo(List<LoDien> lo, List<string> loi)
        {
            List<Nut> ds = new List<Nut>();
            for (int i = 0; i < lo.Count; i++)
            {
                LoDien l = lo[i];
                l.Kq = null;
                if (Trong(l)) continue;
                Nut n = new Nut();
                n.Lo = l; n.KTu = BangDien.KhoaTen(l["TU"]); n.KDen = BangDien.KhoaTen(l["DEN"]);
                string ten = "Lộ " + (l["DEN"].Length > 0 ? l["DEN"] : "thứ " + (i + 1));
                if (n.KDen.Length == 0) loi.Add(ten + ", ô Đến: thiếu tên tủ hoặc thiết bị nhận điện.");
                foreach (CotLo c in CotLo.Ds)
                {
                    string g = l[c.Ma], e = "";
                    if (c.LaSo)
                    {
                        double x = n.So[c.Ma] = SoVn.DocO(g, c.DonVi, out e);
                        if (e.Length == 0 && (x < c.Min || x > c.Max)) e = g + " ngoài miền [" + V(c.Min) + "; " + V(c.Max) + "]";
                        if (e.Length == 0 && (c.Ma == "CUC" || c.Ma == "SOI") && !double.IsNaN(x) && x != Math.Round(x)) e = g + " phải là số nguyên";
                    }
                    else if (c.Chon != null && Array.IndexOf(c.Chon, g) < 0) e = "\"" + g + "\" không có trong danh sách chọn";
                    if (e.Length > 0) loi.Add(ten + ", ô " + c.Ten + ": " + e + ".");
                }
                if (BangDien.CapNhom(l["CAP"])) loi.Add(ten + ", ô Loại cáp: bảng dòng cho phép chỉ có ruột đồng.");
                ds.Add(n);
            }
            return ds;
        }

        /// Nối cây theo tên tủ, soát pha; trả danh sách đã xếp: nguồn trước, mỗi lộ rồi tới các lộ của tủ nó cấp.
        static List<Nut> NoiCay(List<Nut> ds, List<ThamSo> ts, List<string> loi)
        {
            Dictionary<string, Nut> theoDen = new Dictionary<string, Nut>();
            string nguon = C(ts, "DN_NGUON");
            foreach (Nut n in ds)
            {
                if (theoDen.ContainsKey(n.KDen)) loi.Add("Lộ " + n.Ten + ", ô Đến: trùng tên với lộ khác, mỗi lộ một tên.");
                else theoDen[n.KDen] = n;
                bool trong = n.KTu.Length == 0;
                if (trong && !KhongRoTu(n.Lo)) n.KTu = BangDien.KhoaTen(nguon);
                if (n.KTu == n.KDen) loi.Add("Lộ " + n.Ten + ", ô Từ: " + (trong ? "để trống là tủ nguồn (" + TenO("DN_NGUON") + "), " : "") + "trùng với ô Đến.");
            }
            if (loi.Count > 0) return ds;
            foreach (Nut n in ds)
                if (theoDen.TryGetValue(n.KTu, out n.Cha)) n.Cha.Con.Add(n);
                else n.Nguon = n.KTu.Length > 0 && BangDien.LaNguon(n.KTu, nguon);
            List<Nut> xep = new List<Nut>();
            foreach (Nut n in ds) if (n.Cha == null && n.Nguon) Xep(n, xep);
            foreach (Nut n in ds) if (n.Cha == null && !n.Nguon) Xep(n, xep);
            if (xep.Count < ds.Count) // lộ không tới được từ gốc nào: nằm trong hoặc sau một vòng kín
            {
                Nut n = ds.Find(delegate(Nut x) { return !xep.Contains(x); });
                for (int i = 0; i < ds.Count; i++) n = n.Cha; // chắc chắn đứng trong vòng
                List<string> vong = new List<string>();
                Nut dau = n;
                do { vong.Insert(0, n.Ten); n = n.Cha; } while (n != dau);
                loi.Add("Vòng kín: " + string.Join(" → ", vong.ToArray()) + " → " + vong[0] + ". Sửa ô Từ của một lộ.");
                return ds;
            }
            for (int i = xep.Count - 1; i >= 0; i--)
            {
                Nut n = xep[i];
                double cuc = n.O("CUC"); string pha = n.Lo["PHA"], loiCap = n.Lo["LOI"];
                n.PhaGo = pha.Length > 0 ? (pha == "3" ? 3 : 1) : cuc <= 2 ? 1 : cuc >= 3 ? 3 : loiCap == "2C" ? 1 : loiCap == "4C" || loiCap == "3C" && (n.Lo["LOAI"].Length > 0 ? n.Lo["LOAI"] : DoanLoai(n)) == "DONG_CO" ? 3 : 0; // 3C không phải động cơ: thường là hai lõi và PE
                n.OPha = pha.Length > 0 || n.PhaGo == 0 ? "Pha" : !double.IsNaN(cuc) ? "Pole" : "Lõi";
                n.BaPha = n.PhaGo == 3 || (n.PhaGo == 0 && n.Con.Exists(delegate(Nut c) { return c.BaPha; }));
                if (n.BaPha && cuc < 3) loi.Add("Lộ " + n.Ten + ", ô Pole: lộ 3 pha phải cắt cả ba pha.");
                if (n.BaPha && loiCap == "2C") loi.Add("Lộ " + n.Ten + ", ô Lõi: lộ 3 pha không dùng cáp 2 lõi.");
            }
            foreach (Nut n in xep)
                if (n.BaPha && n.Cha != null && !n.Cha.BaPha) loi.Add("Lộ " + n.Ten + ", ô " + n.OPha + ": lộ 3 pha nhận điện từ lộ 1 pha " + n.Cha.Ten + " (xem ô " + n.Cha.OPha + " của lộ " + n.Cha.Ten + ").");
            return xep;
        }

        static void Xep(Nut n, List<Nut> ra) { ra.Add(n); foreach (Nut c in n.Con) Xep(c, ra); }

        static string DoanLoai(Nut n)
        {
            if (n.Con.Count > 0) return "TU";
            string t = (n.Lo["DEN"] + " " + n.Lo["TEN"]).ToLowerInvariant();
            if (Regex.IsMatch(t, @"\bđèn|\bexit") || Regex.IsMatch(ChuVn.BoDau(n.Lo["DEN"]).ToUpperInvariant(), @"^\s*(EX|EM)(?![A-Z])")) return "DEN";
            if (Regex.IsMatch(t, @"\bbơm|\bbom\b|\bquạt|\bquat\b|thang máy|thang may|động cơ|dong co|motor")) return "DONG_CO";
            // loa, tủ báo hiệu sự cố, tủ chiếu sáng không phải mạch chiếu sáng: dây nhỏ nhất 2,5 chứ không 1,5
            return Regex.IsMatch(t, @"chiếu sáng|chieu sang|thoát nạn|thoat nan|sự cố|su co|\bden\b") && !Regex.IsMatch(t, @"\bloa\b|âm thanh|am thanh|\btủ\b|\btu\b") ? "DEN" : "DIEU_KHIEN";
        }

        /// Từ dưới lên: công suất, dòng điện, thiết bị.
        static void TaiVaThietBi(Nut n, List<ThamSo> ts)
        {
            KqLo k = n.Kq = n.Lo.Kq = new KqLo();
            n.Loai = n.Chu("LOAI", DoanLoai(n));
            n.Chu("PHA", n.BaPha ? "3" : "1");
            if (n.Lo["TU"].Length == 0 && !KhongRoTu(n.Lo)) k.DeXuat["TU"] = C(ts, "DN_NGUON");
            k.DuPhong = LaDuPhong(n);
            ChonCong(n);
            double kc = n.Chon("KC", 100), p = n.Chon("P", n.Con.Count > 0 ? TongCon(n) : double.NaN);
            if (double.IsNaN(p) && n.Con.Count == 0) k.Thieu.Add("thiếu P");
            k.Ptt = p * kc / 100;
            k.Cos = n.Chon("COS", n.Con.Count > 0 ? CosGop(n) : G(ts, "DN_COS")); k.Sin = TinhDien.Sin(k.Cos);
            k.Eta = n.Chon("ETA", 1);
            // tủ 3 pha phía sau chỉ có một tải 1 pha: cả dòng đi một pha, về trung tính. Gõ P lớn hơn tải đó thì còn tải không có trong bảng
            k.MotPha = n.BaPha && n.Con.Count == 1 && (!n.Con[0].BaPha || n.Con[0].Kq.MotPha) && !(n.O("P") > TongCon(n) + 1e-6);
            k.U = G(ts, Tinh3(n) ? "DN_U3" : "DN_U1");
            k.Idm = TinhDien.Idm(k.Ptt, k.U, k.Cos, k.Eta, Tinh3(n));
            k.Itt = G(ts, "DN_KAT") * k.Idm;

            double can = Math.Max(k.Itt, G(ts, "DN_AT_MIN")); // NaN khi thiếu P
            foreach (Nut c in n.Con) if (!double.IsNaN(can) && !(c.At < can)) can = c.At + 1e-6; // lớn hơn hẳn thiết bị của lộ con: chọn lọc; lộ con chưa có AT thì cũng chưa biết
            n.At = n.Chon("AT", BangDien.ToiThieu(BangDien.Day("day", "at"), can));
            if (double.IsNaN(n.At) && !double.IsNaN(can)) k.Thieu.Add("không có cỡ thiết bị nào đủ dòng");
            n.Tb = double.IsNaN(n.At) ? n.Lo["TB"] : n.Chu("TB", n.At <= 63 ? "MCB" : n.At <= 800 ? "MCCB" : "ACB");
            ChonAf(n);
            if (double.IsNaN(n.Af) && !double.IsNaN(n.At)) k.Thieu.Add("AT " + V(n.At) + " A lớn hơn mọi cỡ khung trong dãy, gõ ô AF");
            n.Chon("CUC", n.BaPha ? 3 : 2);
            n.Chu("VT", "DAU");
        }

        static void ChonAf(Nut n) { n.Af = n.Chon("AF", BangDien.ToiThieu(BangDien.Day("day", "af"), n.Tb == "MCCB" ? Math.Max(n.At, BangDien.H("af_mccb")) : n.At)); }

        /// Dòng điện, sụt áp của lộ tính theo công thức 3 pha.
        static bool Tinh3(Nut n) { return n.BaPha && !n.Kq.MotPha; }

        /// Lộ con nào cộng vào công suất tủ: mọi tải thường; động cơ dự phòng lớn nhất nếu nó lớn hơn tổng đó thì chỉ mình nó, vì dây và thiết bị của tủ phải chịu được khi nó chạy
        /// (TCVN 9206:2012 5.9, phần ngoại lệ). Tủ chỉ có động cơ dự phòng: cộng hết.
        static void ChonCong(Nut n)
        {
            if (n.Con.TrueForAll(delegate(Nut c) { return c.Kq.DuPhong; })) return;
            foreach (Nut c in n.Con) c.Kq.KhongCong = c.Kq.DuPhong;
            double lon = TongCon(n); Nut thay = null;
            foreach (Nut c in n.Con) if (c.Kq.DuPhong && c.Kq.Ptt / c.Kq.Eta > lon + 1e-6) { thay = c; lon = c.Kq.Ptt / c.Kq.Eta; }
            if (thay != null) foreach (Nut c in n.Con) c.Kq.KhongCong = c != thay;
        }

        /// Động cơ bơm: phải lấy đủ công suất (TCVN 9206:2012 5.10).
        static bool LaBom(Nut n) { return n.Loai == "DONG_CO" && Regex.IsMatch(ChuVn.BoDau(n.Lo["DEN"] + " " + n.Lo["TEN"]).ToUpperInvariant(), @"\bBOM(?![A-Z])"); }

        /// Tủ có bơm ở bất kỳ cấp nào phía sau: 5.10 "số lượng động cơ bất kì" nên hệ số ở lộ tủ cũng phải bằng 1.
        static bool CoBom(Nut n) { return LaBom(n) || n.Con.Exists(CoBom); }

        static bool LaDuPhong(Nut n) { return n.Loai == "DONG_CO" && ChuVn.BoDau(n.Lo["DEN"] + " " + n.Lo["TEN"]).ToUpperInvariant().Contains("DU PHONG"); }

        /// Công suất điện các lộ con lấy từ tủ, kW: động cơ kể cả tổn hao (Ptt/η), chỉ các lộ ChonCong đã chọn.
        static double TongCon(Nut n) { double t = 0; foreach (Nut c in n.Con) if (!c.Kq.KhongCong) t += c.Kq.Ptt / c.Kq.Eta; return t; }

        /// Hệ số công suất của tủ, gộp từ các lộ con: ΣP/√(ΣP² + ΣQ²). NaN khi không có lộ con hoặc lộ con thiếu P.
        static double CosGop(Nut n)
        {
            double p = TongCon(n), q = 0;
            foreach (Nut c in n.Con) if (!c.Kq.KhongCong) q += c.Kq.Ptt / c.Kq.Eta * c.Kq.Sin / c.Kq.Cos;
            return p / Math.Sqrt(p * p + q * q);
        }

        /// PE đi riêng nhỏ nhất, mm² (QCVN 12:2014/BXD 2.2.5.3): cáp đi hở không có bảo vệ cơ; trong ống, chôn đất thì có.
        static double PeRoi(string cach) { return BangDien.H(cach == "C" || cach == "E" || cach == "F" ? "pe_roi_ho" : "pe_roi"); }
        static double SMin(string loai) { return BangDien.H(loai == "DEN" ? "s_den" : loai == "TU" ? "s_tu" : "s_dong_luc"); }
        /// Lộ 1 pha, hoặc lộ 3 pha có tải 1 pha ở bất kỳ cấp nào phía sau.
        static bool CanTrungTinh(Nut n) { return !n.BaPha || n.Con.Exists(CanTrungTinh); }

        /// Từ trên xuống: cáp, dòng cho phép, sụt áp cộng dồn, ngắn mạch.
        /// 1: cáp của lộ chôn trong đất (cách lắp D), 0: đi trong không khí.
        static int Chon(Nut n, List<ThamSo> ts) { return (n.Lo["CACH"].Length > 0 ? n.Lo["CACH"] : C(ts, "DN_CACH")) == "D" ? 1 : 0; }

        static void CapVaSutAp(Nut n, List<ThamSo> ts, double soMach, KqDien kq)
        {
            KqLo k = n.Kq; Nut cha = n.Cha;
            k.SoMach = soMach;
            k.DuPhiaTren = cha == null ? n.Nguon : cha.Kq.DuPhiaTren;
            // chưa có dây thì tổng trở là chưa biết, không phải 0: lộ con nối sau nó cũng chưa tính được ngắn mạch
            n.Icu = n.RPha = n.XPha = n.RTt = n.XTt = n.LsPha = n.LsTt = double.NaN;
            if (k.DuPhiaTren && !double.IsNaN(kq.SBa)) k.IkDau = cha == null ? kq.IkNguon : cha.Kq.IkCuoi;
            n.HetCo = false; n.L = n.O("L");
            if (double.IsNaN(n.L)) k.Thieu.Add("thiếu L");
            n.CachDien = BangDien.CachDienTen(n.Chu("CAP", C(ts, "DN_CAP")));
            if (n.CachDien.Length == 0) n.CachDien = C(ts, "DN_CACH_DIEN"); // phép kiểm dòng cho phép báo
            string cach = n.Chu("CACH", C(ts, "DN_CACH"));
            if (cach == "D")
            {
                for (int i = 1; i <= 4; i++) k.Ki[i] = G(ts, "DN_K" + i);
                if (double.IsNaN(k.Ki[1])) k.Ki[1] = BangDien.KNhietDat(n.CachDien, G(ts, "DN_NHIET_DAT"));
                if (double.IsNaN(k.Ki[1])) k.Thieu.Add("cách điện " + n.CachDien + " không có hệ số ở đất " + C(ts, "DN_NHIET_DAT") + " °C, gõ " + TenO("DN_K1"));
                if (double.IsNaN(k.Ki[4])) k.Ki[4] = BangDien.KNhomDat(soMach);
                if (double.IsNaN(k.Ki[4])) k.Thieu.Add("bảng hệ số nhóm cáp chôn không có trị cho " + V(soMach) + " mạch, gõ " + TenO("DN_K4"));
            }
            else
            {
                k.Nhom = C(ts, "DN_NHOM");
                if (k.Nhom == TU_DONG) k.Nhom = cach == "C" ? "TUONG" : cach == "E" || cach == "F" ? "THANG" : "BO";
                k.Ki[5] = BangDien.KNhom(k.Nhom, soMach);
                k.Ki[6] = BangDien.KNhiet(n.CachDien, G(ts, "DN_NHIET"));
                if (double.IsNaN(k.Ki[5])) k.Thieu.Add("bảng hệ số nhóm không có trị cho bó " + V(soMach) + " mạch, gõ số mạch thật đi chung một bó ở " + TenO("DN_SO_MACH"));
                if (double.IsNaN(k.Ki[6])) k.Thieu.Add("cách điện " + n.CachDien + " không có hệ số ở " + C(ts, "DN_NHIET") + " °C");
            }
            k.K = 1;
            for (int i = 1; i <= 6; i++) k.K *= k.Ki[i];

            double truoc = cha != null ? cha.Kq.CongDon : G(ts, "DN_DU0"); // % tới đầu lộ; tủ chưa nối nguồn thì ít nhất cũng sụt chừng đó
            double theta = n.CachDien == "XLPE" ? 90 : 70, x = G(ts, "DN_X");
            n.S = n.O("S"); n.Soi = n.O("SOI");
            if (double.IsNaN(n.S) && !double.IsNaN(n.At) && !double.IsNaN(k.K))
            {
                double gh = G(ts, "DN_DU_MAX");
                if (n.Loai == "TU") gh = Math.Min(gh, G(ts, "DN_DU_TU"));
                // phía trên đã quá giới hạn (hoặc chưa biết): cỡ dây của lộ này không cứu được, chọn theo dòng điện
                bool xetDu = truoc < gh - 1e-9, vuongDu = false; // vuongDu: có cỡ đủ dòng điện mà sụt áp quá
                for (double m = double.IsNaN(n.Soi) ? 1 : n.Soi; double.IsNaN(n.S) && m <= (double.IsNaN(n.Soi) ? SOI_MAX : n.Soi); m++)
                    foreach (double s in BangDien.CoDay())
                    {
                        if (s < SMin(n.Loai) || !(m * BangDien.Icp(cach, n.CachDien, n.BaPha ? 3 : 2, s) * k.K >= n.At - 1e-9)) continue;
                        double du = TinhDien.SutAp(k.Idm, n.L, TinhDien.RNong(BangDien.R20(s), theta) / m, (double.IsNaN(x) ? TinhDien.XCap(s) : x) / m, k.Cos, Tinh3(n)) / k.U * 100;
                        if (xetDu && truoc + du > gh + 1e-9) { vuongDu = true; continue; }
                        n.S = s; n.Soi = n.Chon("SOI", m);
                        break;
                    }
                if (double.IsNaN(n.S)) { n.HetCo = double.IsNaN(n.Soi); k.Thieu.Add("không có cỡ dây nào đủ cho AT " + V(n.At) + " A" + (vuongDu ? " và sụt áp cộng dồn ≤ " + V(gh) + " %" : "") + ": đổi ô Cách lắp của riêng lộ này, hoặc gõ ô Số cáp, Dây pha"); }
                else n.Chon("S", n.S);
            }
            if (double.IsNaN(n.Soi)) n.Soi = double.IsNaN(n.S) ? 1 : n.Chon("SOI", 1); // chưa có dây: chỉ để đếm số mạch, không hiện là đã chọn
            bool khongTt = n.BaPha && !CanTrungTinh(n) && (n.Loai == "DONG_CO" || n.Lo["LOI"] == "3C");
            n.N = n.Chon("N", double.IsNaN(n.S) ? double.NaN : khongTt ? 0 : n.S);
            n.Pe = n.Chon("PE", double.IsNaN(n.S) ? double.NaN : BangDien.ToiThieu(BangDien.CoDay(), Math.Max(BangDien.PeMin(n.S), PeRoi(cach))));
            n.Chu("LOI", cach == "B1" || cach == "F" ? "1C" : !n.BaPha ? "2C" : n.N == 0 || khongTt ? "3C" : "4C");
            if (double.IsNaN(n.S)) { ThietBiTheoIk(n, ts); return; }

            double r20 = BangDien.R20(n.S), sTt = n.N > 0 ? n.N : n.S, rTt = BangDien.R20(sTt); // thiếu dây trung tính (phép kiểm báo): tính như bằng dây pha
            k.Icp = BangDien.Icp(cach, n.CachDien, n.BaPha ? 3 : 2, n.S);
            if (double.IsNaN(r20)) k.Thieu.Add("dây pha " + V(n.S) + " mm² không phải cỡ chuẩn trong bảng");
            else if (double.IsNaN(k.Icp)) k.Thieu.Add("bảng dòng cho phép không có cỡ " + V(n.S) + " mm² ở cách lắp " + cach);
            if (double.IsNaN(rTt) && !double.IsNaN(r20)) k.Thieu.Add("dây trung tính " + V(n.N) + " mm² không phải cỡ chuẩn trong bảng");
            k.IcpK = n.Soi * k.Icp * k.K;
            double xKm = double.IsNaN(x) ? TinhDien.XCap(n.S) : x, xKmTt = double.IsNaN(x) ? TinhDien.XCap(sTt) : x;
            k.R = TinhDien.RNong(r20, theta) / n.Soi; k.X = xKm / n.Soi;
            k.DuV = TinhDien.SutAp(k.Idm, n.L, k.R, k.X, k.Cos, Tinh3(n));
            k.DuPt = k.DuV / k.U * 100;
            k.CongDon = truoc + k.DuPt;
            double ist = n.O("IST");
            if (!double.IsNaN(ist))
            {
                // ΔU thường của các lộ phía trên + phần dòng thêm (Ikđ − Idm) chạy qua chúng; lộ của động cơ chịu cả dòng khởi động
                double cosKd = G(ts, "DN_COS_KD");
                k.DuKd = truoc + TinhDien.SutAp(ist * k.Idm, n.L, k.R, k.X, cosKd, Tinh3(n)) / k.U * 100;
                for (Nut t = cha; t != null; t = t.Cha) k.DuKd += TinhDien.SutAp((ist - 1) * k.Idm, t.L, t.Kq.R, t.Kq.X, cosKd, Tinh3(n)) / k.U * 100;
            }

            double lOm = n.L / 1000 / n.Soi;
            n.RPha = (cha == null ? 0 : cha.RPha) + r20 * lOm; n.XPha = (cha == null ? 0 : cha.XPha) + xKm * lOm;
            n.RTt = (cha == null ? 0 : cha.RTt) + rTt * lOm; n.XTt = (cha == null ? 0 : cha.XTt) + xKmTt * lOm;
            if (k.DuPhiaTren && !double.IsNaN(kq.SBa))
            {
                double xba = TinhDien.XBienAp(kq.SBa, kq.Uk, U20(ts));
                k.IkCuoi = n.BaPha ? TinhDien.IkMax(U20(ts), n.RPha, xba + n.XPha) : TinhDien.IkMax(U20(ts), n.RPha + n.RTt, xba + n.XPha + n.XTt);
            }
            double ksec = BangDien.KSec(n.S), lsP = n.L / (n.S * ksec), lsT = n.L / (sTt * ksec), kp = TinhDien.KPar(n.Soi);
            double lsPT = cha == null ? 0 : cha.LsPha, lsTT = cha == null ? 0 : cha.LsTt;
            n.LsPha = lsPT + lsP / n.Soi; n.LsTt = lsTT + lsT / n.Soi;
            bool coTt = !n.BaPha || n.N > 0;
            k.IkMin = TinhDien.IkMin(G(ts, coTt ? "DN_U1" : "DN_U3"), coTt ? lsPT + lsTT + (lsP + lsT) / kp : 2 * (lsPT + lsP / kp));
            double tran = TinhDien.IkTran(k.IkCuoi, coTt);
            if (tran < k.IkMin) k.IkMin = tran; // công thức ABB bỏ trở kháng máy biến áp: dây ngắn, to thì ra lớn hơn cả ngắn mạch lớn nhất
            ThietBiTheoIk(n, ts);
        }

        /// Phần của thiết bị theo ngắn mạch tại chỗ đặt: có được cả khi lộ chưa có dây (thiết bị đặt ở đầu lộ).
        static void ThietBiTheoIk(Nut n, List<ThamSo> ts)
        {
            KqLo k = n.Kq;
            if (n.Lo["TB"].Length == 0 && n.Tb == "MCB" && VuotMcb(n)) { k.DeXuat["TB"] = n.Tb = "MCCB"; ChonAf(n); }
            if (!double.IsNaN(n.At)) k.NguongTu = TinhDien.NguongTu(n.Tb, C(ts, "DN_DT"), n.At);
            n.Icu = n.Chon("ICU", BangDien.ToiThieu(BangDien.Day("day", "icu_ka"), IkCho(n) / 1000));
        }

        /// Ngắn mạch lớn nhất tại chỗ đặt thiết bị, A.
        static double IkCho(Nut n) { return n.Lo["VT"] == "CUOI" ? n.Kq.IkCuoi : n.Kq.IkDau; }

        /// Chỗ đặt cần khả năng cắt lớn hơn dãy Icn của MCB (dừng ở 25 kA).
        static bool VuotMcb(Nut n) { return IkCho(n) > BangDien.H("icn_mcb") * 1000 + 1e-6; }

        // ----- phép kiểm -----
        /// Một loại phép kiểm trên cả bảng: giữ trị số của lộ bất lợi nhất, tên các lộ không đạt, các lộ cảnh báo.
        class Kt
        {
            public PhepKiem P; public string Them = ""; public int SoLo;
            double xau = double.NegativeInfinity;
            readonly List<string> kd = new List<string>(), cb = new List<string>();
            public Kt(string ten, string dieuKien, string canCu) { P = new PhepKiem(); P.Ten = ten; P.DieuKien = dieuKien; P.CanCu = canCu; P.GiaTri = P.GhiChu = ""; P.Muc = MucDat.Dat; }
            /// ty: càng lớn càng bất lợi. cau: câu ngắn ghi vào lộ khi không đạt.
            public void Xet(Nut n, MucDat muc, double ty, string giaTri, string cau)
            {
                SoLo++;
                if (muc == MucDat.KhongDat) { kd.Add(n.Ten); n.Kq.KhongDat.Add(cau); }
                if (muc == MucDat.CanhBao) { if (!cb.Contains(n.Ten)) cb.Add(n.Ten); n.Kq.CanhBao.Add(cau); }
                double d = (int)muc * 1e9 + (ty > 1e8 ? 1e8 : ty);
                if (!(d <= xau)) { xau = d; P.GiaTri = n.Ten + ": " + giaTri; P.Muc = muc; }
            }
            public void Ghi(SoTinh so)
            {
                if (SoLo == 0) return;
                List<string> g = new List<string>();
                if (kd.Count > 0) g.Add("Không đạt: " + string.Join(", ", kd.ToArray()) + ".");
                if (cb.Count > 0) g.Add("Cảnh báo: " + string.Join(", ", cb.ToArray()) + ".");
                if (g.Count > 0 && Them.Length > 0) g.Add(Them);
                P.GhiChu = string.Join(" ", g.ToArray());
                so.Kiem.Add(P);
            }
        }

        /// Căn cứ của ngưỡng sụt áp: gõ quá mức quy chuẩn thì ngưỡng đó không phải của quy chuẩn.
        public static string CanCuDu(double duMax) { return duMax > BangDien.H("du_max") + 1e-9 ? "ngưỡng gõ tay, vượt mức " + V(BangDien.H("du_max")) + " % của " + QC + "2.1.7" : QC + "2.1.7"; }

        static MucDat M(bool dat, bool chiCanhBao) { return dat ? MucDat.Dat : chiCanhBao ? MucDat.CanhBao : MucDat.KhongDat; }
        static string V2(double x) { return SoVn.Viet(x, 2); }
        static string Sat(double x, double nguong) { return XuatDien.VietSat(x, nguong, 2); }

        static void KiemTra(SoTinh so, List<Nut> ds, List<ThamSo> ts, KqDien kq)
        {
            double duMax = G(ts, "DN_DU_MAX"), duKd = G(ts, "DN_DU_KD");
            Kt dong = new Kt(KT_DONG, "Idm ≤ AT (nên Itt = " + C(ts, "DN_KAT") + "·Idm ≤ AT)", QC + "2.6.3.1"), cap = new Kt(KT_CAP, "AT ≤ Icp·K", QC + "2.6.3.1"),
                ap = new Kt(KT_SUT_AP, "ΔU cộng dồn ≤ " + V(duMax) + " %", CanCuDu(duMax)), tren = new Kt(KT_PHIA_TREN, "có lộ cấp điện tới mọi tủ trong bảng", QC + "2.1.7"),
                cat = new Kt(KT_CAT, "Icu ≥ Ik tại chỗ đặt", QC + "2.3.4.2, 2.6.5.4 a"), viTri = new Kt(KT_VI_TRI, "thiết bị đặt ở đầu đường dây", QC + "2.6.3.2 a, 2.6.5.2 a"),
                cuoi = new Kt(KT_CUOI_DAY, "Ik nhỏ nhất ở cuối dây ≥ ngưỡng cắt tức thời", QC + "2.6.5.4 b, 2.4.2.2; " + ABB + "tr. 73"), loc = new Kt(KT_CHON_LOC, "AT lộ cấp > AT lộ nhận", QC + "2.3.8.5"),
                td = new Kt(KT_TIET_DIEN, "S ≥ cỡ nhỏ nhất theo loại tải", QC + "2.1.5.1"), tt = new Kt(KT_TRUNG_TINH, "N ≥ cỡ nhỏ nhất theo dây pha", QC + "2.1.5.2"),
                pe = new Kt(KT_PE, "PE ≥ cỡ nhỏ nhất theo dây pha", QC + "2.2.5.1 e, Bảng 2; 2.2.5.3"), chay = new Kt(KT_CAP_CHAY, "tên cáp ghi loại chống cháy (FR, mica)", "TCVN 9207:2012 5.3"),
                tong = new Kt(KT_TONG_P, "P lộ tổng ≥ tổng công suất các lộ nhận", ""), khung = new Kt(KT_KHUNG, "AT ≤ AF", "định nghĩa cỡ khung (AF)"),
                nhuCau = new Kt(KT_NHU_CAU, "Kc của bơm, của tủ cấp cho bơm = 100 %", "TCVN 9206:2012 5.10"),
                xep = new Kt(KT_XEP, "hệ số nhóm lấy đúng hàng của cách lắp, đủ số mạch", ABB + "bảng 5 tr. 34, bảng 11 tr. 45"), kd = new Kt(KT_KHOI_DONG, "ΔU khi khởi động ≤ " + V(duKd) + " %; thiết bị không cắt nhầm lúc khởi động", "TCVN 9206:2012 4.5");
            tren.Them = "Sụt áp cộng dồn chưa kể đoạn từ nguồn tới tủ đầu: thêm lộ cấp cho tủ đó, hoặc khai nó là tủ nguồn (" + TenO("DN_NGUON") + ") kèm " + TenO("DN_DU0") + ".";
            string khongRo = Ten(ds, delegate(Nut n) { return KhongRoTu(n.Lo); });
            if (khongRo.Length > 0) tren.Them += " Sơ đồ không ghi tủ cấp cho " + khongRo + ": gõ ô Từ (cấp thẳng từ tủ nguồn thì gõ " + C(ts, "DN_NGUON") + ").";
            viTri.Them = "Đường dây phía trước thiết bị phải có thiết bị bảo vệ khác ở đầu.";
            cuoi.Them = "Chạm chập ở cuối tuyến có thể không cắt tức thời: tăng tiết diện hoặc chọn đặc tính B. Chạm vỏ: phải có RCD (2.4.2.2).";
            xep.Them = "THANG, MANG đi với cách lắp E, F; TUONG đi với C; BO, RIENG đi với mọi cách. Để " + TenO("DN_NHOM") + " = " + TU_DONG + ", " + TenO("DN_SO_MACH") + " trống thì máy tự ghép. B1, F là dây, cáp một lõi; cáp nhiều lõi trong ống là B2, trên thang, máng là E.";
            nhuCau.Them = "Động cơ của thiết bị chữa cháy phải lấy hệ số yêu cầu bằng 1; bơm không dùng cho chữa cháy thì bỏ qua cảnh báo này.";
            cap.Them = "Không đạt thì tăng tiết diện hoặc số cáp.";
            kd.Them = "Chưa có Ikđ/Idm thì lấy theo nhãn hoặc catalogue của động cơ, gõ vào ô Ikđ/Idm.";
            bool catMcb = false, catThieu = false;
            foreach (Nut n in ds)
            {
                KqLo k = n.Kq;
                if (!double.IsNaN(k.Idm + n.At))
                {
                    bool idmDat = k.Idm <= n.At + 1e-9;
                    dong.Xet(n, M(k.Itt <= n.At + 1e-9, idmDat), k.Itt / n.At, "Idm " + Sat(k.Idm, n.At) + " A, Itt " + Sat(k.Itt, n.At) + " A, AT " + V(n.At) + " A", idmDat ? "dòng tính toán (kể hệ số an toàn) lớn hơn AT" : "dòng định mức lớn hơn AT");
                }
                if (!double.IsNaN(n.At + n.Af)) khung.Xet(n, M(n.At <= n.Af + 1e-9, false), n.At / n.Af, "AT " + V(n.At) + " A, AF " + V(n.Af) + " A", "AT lớn hơn cỡ khung AF");
                if (!double.IsNaN(k.IcpK + n.At)) cap.Xet(n, M(n.At <= k.IcpK + 1e-9, false), n.At / k.IcpK, "AT " + V(n.At) + " A, Icp·K " + Sat(k.IcpK, n.At) + " A", "AT lớn hơn dòng cho phép của cáp");
                if (BangDien.CachDienTen(n.Lo.Dung("CAP")).Length == 0)
                    cap.Xet(n, MucDat.CanhBao, 0, n.Lo.Dung("CAP") + " tính theo " + n.CachDien, "chưa chắc dòng cho phép: tên cáp không cho biết cách điện, đang tính theo " + n.CachDien + " (" + TenO("DN_CACH_DIEN") + ")");
                string loiCap = n.Lo.Dung("LOI");
                if (loiCap == "1C" && n.O("SOI") >= 3)
                    cap.Xet(n, MucDat.CanhBao, 0, "một lõi, " + V(n.Soi) + " cáp mỗi pha", "chưa chắc dòng cho phép: cáp một lõi, Số cáp là số sợi của mỗi pha, đang tính " + V(n.Soi) + " sợi mỗi pha");
                if (k.Nhom.Length > 0)
                {
                    string cach = n.Lo.Dung("CACH");
                    bool hop = k.Nhom == "BO" || k.Nhom == "RIENG" || (k.Nhom == "TUONG" ? cach == "C" : cach == "E" || cach == "F"), duMach = k.Nhom == "RIENG" || n.Soi <= k.SoMach;
                    xep.Xet(n, M(hop && duMach, true), 0, "cách lắp " + cach + ", xếp " + k.Nhom + ", " + V(k.SoMach) + " mạch", hop ? "số cáp song song nhiều hơn số mạch đi chung đã gõ" : "cách xếp " + k.Nhom + " không đi với cách lắp " + cach);
                }
                else if (double.IsNaN(G(ts, "DN_K4")) && n.Soi > k.SoMach) // cáp chôn: K4 tra theo số mạch gõ, thiếu cáp song song thì K4 lớn quá
                    xep.Xet(n, MucDat.CanhBao, 0, "cáp chôn, " + V(n.Soi) + " cáp song song, " + V(k.SoMach) + " mạch", "số cáp song song nhiều hơn số mạch đi chung đã gõ");
                string cachLap = n.Lo.Dung("CACH");
                if (loiCap.Length > 0 && loiCap != "1C" && (cachLap == "B1" || cachLap == "F"))
                    xep.Xet(n, MucDat.CanhBao, 1, "cáp " + loiCap + ", cách lắp " + cachLap, "cáp nhiều lõi không đi với cách lắp " + cachLap + " (dây, cáp một lõi), chưa chắc dòng cho phép: chọn " + (cachLap == "B1" ? "B2" : "E"));
                if (CoBom(n))
                {
                    double kc = double.IsNaN(n.O("KC")) ? 100 : n.O("KC");
                    nhuCau.Xet(n, M(kc >= 100, true), 100 / kc, "Kc " + V(kc) + " %", "hệ số nhu cầu của bơm chữa cháy, của tủ cấp cho bơm phải là 100 %");
                }
                double duQc = BangDien.H("du_max");
                if (!double.IsNaN(k.CongDon)) ap.Xet(n, k.CongDon > duMax + 1e-9 ? MucDat.KhongDat : k.CongDon > duQc + 1e-9 ? MucDat.CanhBao : MucDat.Dat, k.CongDon, Sat(k.CongDon, k.CongDon > duMax ? duMax : duQc) + " %",
                    k.CongDon > duMax + 1e-9 ? "sụt áp cộng dồn quá " + V(duMax) + " %" : "sụt áp cộng dồn quá mức " + V(duQc) + " % của " + QC + "2.1.7, chỉ đạt ngưỡng gõ tay " + V(duMax) + " %");
                bool khongTu = KhongRoTu(n.Lo);
                string tuDau = khongTu ? "cấp điện (sơ đồ không ghi)" : n.Lo.Dung("TU");
                tren.Xet(n, M(k.DuPhiaTren, true), khongTu ? 1 : 0, k.DuPhiaTren ? "nối tới nguồn" : khongTu ? "sơ đồ không ghi tủ cấp" : "chưa nối tới nguồn", "cộng dồn chưa kể đoạn phía trên" + (khongTu ? ": sơ đồ không ghi tủ cấp, gõ ô Từ" : ""));
                if (!double.IsNaN(kq.SBa) && !double.IsNaN(n.Icu))
                {
                    double ik = IkCho(n);
                    if (!double.IsNaN(ik))
                    {
                        bool du = n.Icu * 1000 >= ik - 1e-6, mcb = n.Tb == "MCB" && VuotMcb(n);
                        cat.Xet(n, du && mcb ? MucDat.CanhBao : M(du, false), ik / n.Icu / 1000, "Icu " + V(n.Icu) + " kA, Ik " + Sat(ik / 1000, n.Icu) + " kA",
                            du ? "cần hơn " + V(BangDien.H("icn_mcb")) + " kA, dãy khả năng cắt của MCB không có" : "khả năng cắt nhỏ hơn dòng ngắn mạch tại chỗ đặt");
                        catMcb |= mcb; catThieu |= !du;
                    }
                }
                if (double.IsNaN(kq.SBa)) k.CanhBao.Add("chưa kiểm khả năng cắt: chưa biết công suất máy biến áp"); // phép kiểm ghi một dòng chung ở dưới
                else if (!k.DuPhiaTren) cat.Xet(n, MucDat.CanhBao, 0, "chưa biết Ik ở tủ " + tuDau, "chưa kiểm khả năng cắt: chưa nối tới nguồn");
                else if (!double.IsNaN(IkCho(n)) && double.IsNaN(n.Icu)) cat.Xet(n, MucDat.KhongDat, 1e8, "Ik " + SoVn.Viet(IkCho(n) / 1000, 2) + " kA", "dòng ngắn mạch vượt mọi cỡ khả năng cắt trong dãy");
                bool sau = n.Lo["VT"] == "CUOI";
                viTri.Xet(n, M(!sau, true), 0, sau ? "đặt ở cuối dây, tại " + n.Ten : "đặt ở đầu dây", "đầu đường dây chưa có thiết bị bảo vệ");
                if (!double.IsNaN(k.IkMin + k.NguongTu)) cuoi.Xet(n, M(k.IkMin >= k.NguongTu - 1e-9, true), k.NguongTu / k.IkMin, "Ik nhỏ nhất " + Sat(k.IkMin, k.NguongTu) + " A, ngưỡng " + Sat(k.NguongTu, k.IkMin) + " A", "ngắn mạch cuối dây nhỏ hơn ngưỡng cắt tức thời");
                if (n.Cha != null && !double.IsNaN(n.At + n.Cha.At)) loc.Xet(n, M(n.Cha.At > n.At, true), n.At / n.Cha.At, "AT " + V(n.At) + " A, lộ cấp " + n.Cha.Ten + " AT " + V(n.Cha.At) + " A", "AT không nhỏ hơn AT của lộ cấp");
                if (!double.IsNaN(n.S))
                {
                    double sMin = SMin(n.Loai), nMin = BangDien.NMin(n.S, n.BaPha), peMin = BangDien.PeMin(n.S);
                    td.Xet(n, M(n.S >= sMin, false), sMin / n.S, V(n.S) + " mm², nhỏ nhất " + V(sMin) + " mm²", "dây pha nhỏ hơn " + V(sMin) + " mm²");
                    if (n.N > 0 || CanTrungTinh(n))
                    {
                        bool nhoHon = n.N >= nMin - 1e-9 && n.N < n.S - 1e-9; // 3 pha trên 16 mm²: đủ mức nhỏ nhất nhưng nhỏ hơn dây pha
                        tt.Xet(n, nhoHon ? MucDat.CanhBao : M(n.N >= nMin - 1e-9, false), n.S / n.N, V(n.N) + " mm², dây pha " + V(n.S) + " mm², nhỏ nhất " + V(nMin) + " mm²",
                            nhoHon ? "dây trung tính nhỏ hơn dây pha, phải đủ điều kiện của 2.1.5.2 c" : n.N == 0 ? "thiếu dây trung tính cho tải 1 pha" : "dây trung tính nhỏ hơn quy định");
                        if (nhoHon) tt.Them = "Dây trung tính nhỏ hơn dây pha chỉ được khi đủ cả ba (2.1.5.2 c): tải cân bằng giữa các pha, sóng hài bậc 3 và bội lẻ của 3 không quá 15 %; dây trung tính có bảo vệ quá dòng; dây trung tính từ 50 % dây pha và từ " + V(BangDien.H("n_min")) + " mm².";
                    }
                    if (n.O("N") > 0 && n.Soi > 1 && (loiCap == "1C" || loiCap == "3C")) // 2C, 4C: trung tính nằm trong từng cáp
                        tt.Xet(n, MucDat.CanhBao, 0, V(n.N) + " mm² mỗi cáp, " + V(n.Soi) + " cáp", "dây trung tính tính cho mỗi cáp: ô Trung tính gõ tổng của cả lộ thì chia cho " + V(n.Soi) + " cáp");
                    double peRoi = PeRoi(n.Lo.Dung("CACH"));
                    bool chungVo = n.Pe >= peMin - 1e-9 && n.Pe < peRoi - 1e-9;
                    pe.Xet(n, M(n.Pe >= peMin - 1e-9 && !chungVo, n.Pe == 0 || chungVo), peMin / n.Pe, n.Pe == 0 ? "bản vẽ không ghi dây PE" : V(n.Pe) + " mm², nhỏ nhất " + V(peMin) + " mm²",
                        n.Pe == 0 ? "bản vẽ không ghi dây PE" : chungVo ? "dây PE dưới " + V(peRoi) + " mm² chỉ được khi chung vỏ cáp, chung ống với dây pha" : "dây PE nhỏ hơn quy định");
                    if (n.O("PE") > 0 && n.Soi > 1)
                        pe.Xet(n, MucDat.CanhBao, 0, V(n.Pe) + " mm² mỗi cáp, " + V(n.Soi) + " cáp", "dây PE tính cho mỗi cáp: ô PE gõ một dây chung của cả lộ thì chia cho " + V(n.Soi) + " cáp");
                    if (chungVo) pe.Them = "PE nhỏ hơn mức đi riêng chỉ được khi nằm chung vỏ cáp, chung ống với dây pha. Mức đi riêng (2.2.5.3): " + V(BangDien.H("pe_roi")) + " mm² khi có bảo vệ cơ (cách lắp B1, B2, D), " + V(BangDien.H("pe_roi_ho")) + " mm² khi không có (C, E, F).";
                }
                string ten = n.Lo.Dung("CAP");
                bool fr = BangDien.CapChongChay(ten);
                chay.Xet(n, M(fr, true), 0, ten, "tên cáp không ghi loại chống cháy");
                if (n.Con.Count > 0 && !double.IsNaN(n.O("P") + TongCon(n)))
                    tong.Xet(n, M(n.O("P") >= TongCon(n) - 1e-6, true), TongCon(n) / n.O("P"), Sat(n.O("P"), TongCon(n)) + " kW, các lộ nhận " + Sat(TongCon(n), n.O("P")) + " kW", "P nhỏ hơn tổng công suất các lộ nhận");
                if (n.Loai == "DONG_CO" && double.IsNaN(n.O("IST"))) kd.Xet(n, MucDat.CanhBao, 0, "chưa có Ikđ/Idm", "chưa kiểm lúc khởi động: thiếu Ikđ/Idm của động cơ");
                if (!double.IsNaN(n.O("IST") + k.Idm))
                {
                    double ikd = n.O("IST") * k.Idm, duoi = double.IsNaN(n.At) ? double.NaN : TinhDien.NguongTuDuoi(n.Tb, C(ts, "DN_DT"), n.At);
                    string gt = "ΔU " + Sat(k.DuKd, duKd) + " %, Ikđ " + Sat(ikd, duoi) + " A, ngưỡng cắt từ dưới " + Sat(duoi, ikd) + " A";
                    bool qua = k.DuKd > duKd + 1e-9, nham = ikd > duoi + 1e-9;
                    if (qua) kd.Xet(n, MucDat.KhongDat, k.DuKd, gt, "sụt áp khi khởi động quá " + V(duKd) + " %");
                    if (nham) kd.Xet(n, MucDat.CanhBao, ikd / duoi, gt, "dòng khởi động có thể làm thiết bị cắt nhầm");
                    if (!qua && !nham && !double.IsNaN(k.DuKd + duoi)) kd.Xet(n, MucDat.Dat, k.DuKd, gt, "");
                }
            }
            string truc = Ten(ds, delegate(Nut n) { return n.Loai == "TU" && n.S < BangDien.H("s_truc_dung"); });
            if (catMcb) cat.Them = "MCB chỉ có khả năng cắt tới " + V(BangDien.H("icn_mcb")) + " kA: dùng MCCB. ";
            if (catThieu) cat.Them += "Ngoại lệ của 2.6.5.4 a: phía nguồn đã có thiết bị đủ khả năng cắt, và năng lượng cho qua nằm trong sức chịu của thiết bị phía sau và dây (số của nhà chế tạo).";
            if (kq.Thieu.Count > 0)
                so.ThemKiem(KT_DU_SO, "mọi lộ đủ số liệu để tính", "thiếu " + kq.Thieu.Count + " chỗ", false, true, "").GhiChu = string.Join("; ", kq.Thieu.ToArray()) + ". Các phép kiểm khác chưa kể phần còn thiếu.";
            foreach (Kt x in new Kt[] { nhuCau, dong, khung, cap, xep, ap, tren }) x.Ghi(so);
            if (double.IsNaN(kq.SBa) && ds.Count > 0) so.ThemKiem(KT_CAT, cat.P.DieuKien, "chưa biết máy biến áp", false, true, cat.P.CanCu).GhiChu = "Chưa kiểm: gõ " + TenO("DN_SBA") + " hoặc quét sơ đồ có ghi kVA.";
            else cat.Ghi(so);
            foreach (Kt x in new Kt[] { viTri, cuoi, loc, td, tt, pe, chay, tong, kd }) x.Ghi(so);
            if (truc.Length > 0) td.P.GhiChu = (td.P.GhiChu + " Lộ cấp tủ dưới " + V(BangDien.H("s_truc_dung")) + " mm² (" + truc + ") chỉ dùng được khi không đi trục đứng cấp điện cho tầng.").Trim();
        }

        // ----- xuất -----
        /// Một dòng JSON (số InvariantCulture) cho bộ thử và cho AI đọc dòng lệnh.
        public static string KqJson(KqDien kq)
        {
            Dictionary<string, object> o = new Dictionary<string, object>();
            List<object> lo = new List<object>();
            foreach (LoDien l in kq.Lo)
            {
                KqLo k = l.Kq;
                Dictionary<string, object> d = new Dictionary<string, object>();
                d["tu"] = l.Dung("TU"); d["den"] = l["DEN"]; d["loai"] = l.Dung("LOAI"); d["tb"] = l.Dung("TB");
                foreach (string ma in new string[] { "P", "AF", "AT", "ICU", "SOI", "S", "N", "PE", "L" }) { string loi; d[ma.ToLowerInvariant()] = So4(SoVn.DocO(l.Dung(ma), CotLo.Tim(ma).DonVi, out loi)); }
                d["idm"] = So4(k.Idm); d["itt"] = So4(k.Itt); d["icp"] = So4(k.Icp); d["k"] = So4(k.K); d["icp_k"] = So4(k.IcpK);
                d["du_v"] = So4(k.DuV); d["du_pt"] = So4(k.DuPt); d["cong_don"] = So4(k.CongDon); d["du_kd"] = So4(k.DuKd); d["du_phia_tren"] = k.DuPhiaTren;
                d["ik_dau"] = So4(k.IkDau); d["ik_cuoi"] = So4(k.IkCuoi); d["ik_min"] = So4(k.IkMin); d["nguong_tu"] = So4(k.NguongTu);
                d["khong_dat"] = k.KhongDat; d["canh_bao"] = k.CanhBao;
                lo.Add(d);
            }
            o["lo"] = lo; o["sba_kva"] = So4(kq.SBa); o["ik_nguon"] = So4(kq.IkNguon);
            o["ket_luan"] = kq.So == null ? null : kq.So.KetLuan().ToString();
            o["thieu"] = kq.Thieu; o["loi"] = kq.Loi;
            return DocJson.Viet(o);
        }
        static object So4(double x) { return double.IsNaN(x) || double.IsInfinity(x) ? null : (object)Math.Round(x, 4); }

        public static string GhiThuyetMinh(KqDien kq, string thuMuc)
        {
            string md = TimDuLieu.DocChu(TimDuLieu.FileTriThuc(TRI_THUC));
            return ThuyetMinhHtml.Ghi(kq.So, md == null ? null : MdHtml.LayMuc(md, 9), thuMuc, "SUT_AP_DONG_CAT");
        }
    }
}
