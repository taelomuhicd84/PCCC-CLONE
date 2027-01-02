// Phép tính 14 tăng áp – bù khí — phiên làm việc: danh sách hệ, quét lại, lấy lưu lượng hút từ phép tính 13, tính cả phiên, thuyết minh, JSON. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using TKPCCC.TinhToan.HutKhoi;

namespace TKPCCC.TinhToan.TangAp
{
    public static class PhienTangAp
    {
        public const string DU_LIEU = "tang_ap.json", TRI_THUC = "14_TANG_AP_BU_KHI.md", TEN = "14 · Tăng áp – bù khí";
        public static readonly string[] MA_LUOI = { "TA_CUA_TEN", "TA_CUA_LOAI", "TA_CUA_TANG", "TA_CUA_RONG", "TA_CUA_CAO", "TA_CUA_CANH", "TA_CUA_CANHLON", "TA_CUA_CHIEU", "TA_CUA_SL", "TA_CUA_SLMO", "TA_CUA_SAU" }; // neo nút ? của các cột lưới cửa
        public static readonly string[] COT_CUA = { "Cửa", "Loại", "Tầng", "Rộng (m)", "Cao (m)", "Số cánh", "Cánh lớn (m)", "Mở", "Số cửa mỗi tầng", "Số cửa mở", "Khe nối tiếp (m²)" };

        // ----- phiên (một bản vẽ một lúc) -----
        public static readonly List<HeTa> He = new List<HeTa>();
        public static string BanVe = "", DauBanVe = "", ThuMucKq;       // DauBanVe: dấu riêng của lần quét, lệnh đặt cả vào Document.UserData
        static readonly List<string> KhoaHe = new List<string>();       // khoá các hệ của lần quét gần nhất
        public const string KHOA_BU = "BuKhi|13|"; const string BO_SO = "Đã bỏ số liệu gõ tay của ";
        public static readonly List<string> LuuY = new List<string>();  // việc plugin tự làm ở lần quét gần nhất
        static readonly Dictionary<string, string> TenQuet = new Dictionary<string, string>(); // khoá ⇒ tên hệ lúc quét, LuuY gọi hệ bằng tên đó
        /// Hai hệ bù khí có thể là một: hệ thêm tay chưa gắn hệ hút khói bên cạnh hệ quét lập, hoặc cùng lấy số một hệ hút khói. "" = không.
        static string CauTrung(HeTa a, HeTa b)
        {
            if (a.Loai != LoaiHe.BuKhi || b.Loai != LoaiHe.BuKhi) return "";
            if (a.He13.Length > 0 && a.He13 == b.He13) return "Hai hệ " + a.Ten() + " và " + b.Ten() + " cùng bù khí cho hệ hút khói " + a.He13 + " ở phép tính 13: xoá bớt một.";
            if (LaBu(a)) { HeTa t = a; a = b; b = t; }
            return a.Khoa.Length > 0 || a.He13.Length > 0 || !LaBu(b) ? "" : "Đang có hệ " + a.Ten() + " thêm tay, chưa gắn hệ hút khói nào, bên cạnh hệ " + b.Ten() + " máy lập cho hệ hút khói ở phép tính 13. Hai hệ cùng bù cho một hệ hút khói thì xoá bớt một.";
        }
        /// Các hệ còn dùng ở phép tính 13. Phần CAD gán Lenh.TT_HkDsHe: bỏ cả hệ mà phép tính 13 đã bỏ.
        public static Func<List<string>> DsHe13 = PhienHutKhoi.DsHe;
        public const string CHUA_LAP = "Chưa lập hệ bù khí", CHUA_BU = "Hệ hút khói ở phép tính 13 chưa có hệ bù khí: ", LUU_THANG = "Bản vẽ không cho biết loại buồng thang", LUU_CUA = "Mặt bằng không ghi chiều cao cửa", LUU_CAO = "Mặt bằng không ghi cao tầng";
        const int CUA_CAO = 4;                                          // cột Cao trong CuaTa.O()

        /// Hệ mới với ô mặc định, CHƯA vào phiên. ten rỗng ⇒ "TA-01", "BK-01"... chưa trùng. khoa: phần quét đặt, hệ thêm tay để "".
        public static HeTa TaoHe(LoaiHe loai, string ten, string khoa)
        {
            if (string.IsNullOrEmpty(ten))
                for (int i = 1; ten == null || ten.Length == 0 || He.Exists(delegate(HeTa h) { return h.Ten() == ten; }); i++) ten = (loai == LoaiHe.BuKhi ? "BK-" : "TA-") + i.ToString("00");
            return new HeTa { Loai = loai, Khoa = khoa ?? "", Ts = ThamSoTa.Tao(loai, ten) };
        }
        /// Tạo và thêm vào phiên (nút Thêm hệ).
        public static HeTa ThemHe(LoaiHe loai) { HeTa h = TaoHe(loai, "", ""); He.Add(h); return h; }

        /// Đặt trị một ô, kèm nguồn. Phần quét gọi với NguonSo.BanVe.
        public static void Dat(HeTa he, string ma, string giaTri, NguonSo nguon) { ThamSo t = Hk.Tim(he.Ts, ma); t.GiaTri = giaTri; t.Nguon = nguon; }

        /// Số liệu đang giữ quét từ bản vẽ khác (số gõ tay chưa quét lần nào thì dùng được cho mọi bản vẽ).
        public static bool KhacBanVe(string banVe) { return BanVe.Length > 0 && !string.Equals(BanVe, banVe ?? "", StringComparison.OrdinalIgnoreCase); }

        static string TenCua(CuaTa c) { return c.Ten.Trim().Length > 0 ? c.Ten.Trim() : "cửa chưa đặt tên"; }
        /// Phiên có số người dùng gõ.
        public static bool CoSoGo() { return He.Exists(SuaTay); }
        static bool SuaTay(HeTa h)
        {
            return h.Khoa.Length == 0 || h.Ts.Exists(delegate(ThamSo t) { return t.Nguon == NguonSo.Nhap; })
                || h.Cua.Exists(delegate(CuaTa c) { return c.Khoa.Length == 0 ? !c.Trong() : c.Quet != null && string.Join("|", c.O()) != string.Join("|", c.Quet); });
        }

        /// Kết quả một lần quét CẢ công trình; hệ và cửa phải có Khoa ổn định giữa hai lần quét (Khoa hệ rỗng ⇒ lấy loại + tên).
        /// Cùng Khoa: ô, cột cửa đã gõ tay thắng số quét, có báo khi bản vẽ đổi. Hệ thêm tay, cửa thêm tay còn nguyên. Hệ, cửa hết trên bản vẽ thì bỏ. Bản vẽ khác ⇒ bỏ hết số cũ, có báo.
        /// Hệ của lần quét mới sẽ mất dòng cửa người dùng đã gõ: dòng đó không có trong quet và nằm ngoài chỗ đang quét (ngoai: khoá hệ, khoá cửa).
        public static List<string> MatCua(List<HeTa> quet, Func<string, string, bool> ngoai)
        {
            List<string> d = new List<string>();
            foreach (HeTa h in quet)
            {
                HeTa x = h.Khoa.Length == 0 ? null : He.Find(delegate(HeTa y) { return y.Khoa == h.Khoa && y.Loai == h.Loai; });
                if (x != null && x.Cua.Exists(delegate(CuaTa c) { return c.Khoa.Length > 0 && c.Quet != null && string.Join("|", c.O()) != string.Join("|", c.Quet) && !h.Cua.Exists(delegate(CuaTa z) { return z.Khoa == c.Khoa; }) && ngoai(x.Khoa, c.Khoa); })) d.Add(x.Ten());
            }
            return d;
        }
        /// giu: khoá các hệ nằm ngoài chỗ đang quét; hệ nào trong đó có số người dùng gõ thì giữ nguyên.
        public static void DatQuet(string banVe, List<HeTa> quet, ICollection<string> giu = null)
        {
            LuuY.Clear(); TenQuet.Clear();
            if (KhacBanVe(banVe))
            {
                if (He.Exists(SuaTay)) LuuY.Add(BO_SO + Path.GetFileName(BanVe) + ".");
                He.Clear(); KhoaHe.Clear();
            }
            List<HeTa> cu = new List<HeTa>(He), moi = new List<HeTa>();
            foreach (HeTa h in quet)
            {
                if (h.Khoa.Length == 0) h.Khoa = h.Loai + "|" + h.Ten();
                h.KhoaCua = h.Cua.ConvertAll<string>(delegate(CuaTa c) { return c.Khoa; });
                foreach (CuaTa c in h.Cua) c.Quet = c.O();
                HeTa x = cu.Find(delegate(HeTa y) { return y.Khoa == h.Khoa && y.Loai == h.Loai; });
                if (x != null) { cu.Remove(x); GiuTay(x, h); }
                else if (LaBu(h))
                {
                    if (KhoaHe.Contains(h.Khoa)) LuuY.Add("Hệ " + h.Ten() + " đã xoá được lập lại, vì phép tính 13 vẫn còn hệ hút khói đó. Không cần bù khí thì xoá lần nữa.");
                    List<string> con = He13();
                    foreach (HeTa y in cu.FindAll(delegate(HeTa z) { return LaBu(z) && z.He13.Length > 0 && !con.Contains(z.He13); }))
                        LuuY.Add("Phép tính 13 không còn hệ " + y.He13 + ". Hệ " + y.Ten() + " vẫn giữ số cũ, hệ " + h.Ten() + " vừa lập thêm. Nếu là một hệ đã đổi tên thì gõ lại ở hệ " + h.Ten() + " các số đã sửa ở hệ " + y.Ten() + ", rồi mới xoá hệ " + y.Ten() + ".");
                }
                else if (KhoaHe.Contains(h.Khoa)) LuuY.Add("Hệ " + h.Ten() + " đã xoá được thêm lại vì còn trên bản vẽ; không tính thì xoá lần nữa, hoặc bấm vào buồng đó lúc quét để bỏ.");
                moi.Add(h);
            }
            foreach (HeTa x in cu)
                if (x.Khoa.Length == 0 || LaBu(x)) moi.Add(x);          // hệ bù khí không nằm trên mặt bằng: chỉ người dùng xoá
                else if (giu != null && giu.Contains(x.Khoa) && SuaTay(x)) { moi.Add(x); LuuY.Add("Hệ " + x.Ten() + " ở ngoài cửa sổ, có số người dùng gõ: giữ nguyên số, không vẽ lại."); }
                else LuuY.Add("Không có trong vùng quét, đã bỏ hệ " + x.Ten() + (SuaTay(x) ? ", kể cả số đã gõ" : "") + ".");
            He.Clear(); He.AddRange(moi);
            KhoaHe.Clear(); foreach (HeTa h in moi) if (h.Khoa.Length > 0) { KhoaHe.Add(h.Khoa); TenQuet[h.Khoa] = h.Ten(); }
            BanVe = banVe ?? "";
        }

        static void GiuTay(HeTa cu, HeTa moi)
        {
            moi.He13 = cu.He13; moi.BanVe13 = cu.BanVe13; moi.Dau13 = cu.Dau13;
            foreach (ThamSo t in cu.Ts)
            {
                ThamSo n = Hk.Tim(moi.Ts, t.Ma);
                bool tay = t.Nguon == NguonSo.Nhap, may = (t.Nguon == NguonSo.BanVe || t.Nguon == NguonSo.Tinh) && (n.Nguon == NguonSo.MacDinh || n.Nguon == NguonSo.Thieu); // số lấy từ phép tính 13 còn dùng
                if (!tay && !may) continue;
                if (tay && n.Nguon == NguonSo.BanVe && n.GiaTri != t.GiaTri && t.Ma != "TA_TEN") LuuY.Add(cu.Ten() + ": giữ " + t.Ten + " gõ tay " + t.GiaTri + ", bản vẽ cho " + n.GiaTri + ".");
                n.GiaTri = t.GiaTri; n.Nguon = t.Nguon; n.CanCu = t.CanCu;
            }
            foreach (CuaTa c in moi.Cua)
            {
                CuaTa x = c.Khoa.Length == 0 ? null : cu.Cua.Find(delegate(CuaTa y) { return y.Khoa == c.Khoa; });
                if (x == null)
                {
                    if (c.Khoa.Length > 0 && cu.KhoaCua.Contains(c.Khoa)) LuuY.Add(cu.Ten() + ", " + TenCua(c) + ": dòng đã xoá được thêm lại; không tính thì gõ số cửa mỗi tầng 0.");
                    continue;
                }
                string[] o = c.O(), tay = x.O();
                for (int i = 0; i < o.Length; i++)
                {
                    if (x.Quet == null || tay[i] == x.Quet[i]) continue;    // ô không sửa tay: theo bản vẽ
                    if (o[i] != x.Quet[i] && o[i] != tay[i]) LuuY.Add(cu.Ten() + ", " + TenCua(x) + ": giữ " + COT_CUA[i] + " gõ tay \"" + tay[i] + "\", bản vẽ đổi từ \"" + x.Quet[i] + "\" thành \"" + o[i] + "\".");
                    o[i] = tay[i];
                }
                c.DatO(o);
            }
            List<string> bo = new List<string>();
            foreach (CuaTa x in cu.Cua)
                if (x.Khoa.Length == 0) { if (!x.Trong()) moi.Cua.Add(x); }
                else if (!moi.Cua.Exists(delegate(CuaTa c) { return c.Khoa == x.Khoa; })) bo.Add(TenCua(x));
            if (bo.Count > 0) LuuY.Add(cu.Ten() + ": không có trong vùng quét, đã bỏ " + string.Join(", ", bo.ToArray()) + ".");
        }

        static bool LaBu(HeTa h) { return h.Khoa.StartsWith(KHOA_BU, StringComparison.Ordinal); }
        /// Thêm vào lần quét hệ bù khí của hệ đang mở ở phép tính 13, trừ khi đã có hệ lấy số từ chính hệ đó. Gọi trước DatQuet; các hệ bù khí khác DatQuet tự giữ.
        public static void ThemBuKhi(string banVe, List<HeTa> quet)
        {
            string ten = PhienHutKhoi.TenHe();
            if (He13().Contains(ten) && (KhacBanVe(banVe) || !He.Exists(delegate(HeTa h) { return h.Loai == LoaiHe.BuKhi && h.He13 == ten && h.Khoa != KHOA_BU + ten; }))) quet.Add(TaoHe(LoaiHe.BuKhi, "Bù khí " + ten, KHOA_BU + ten));
        }
        /// Hệ bù khí của hệ đang mở ở phép tính 13; null = không có.
        public static HeTa BuKhiDangMo()
        {
            string ten = PhienHutKhoi.TenHe();
            return He.Find(delegate(HeTa h) { return h.Khoa == KHOA_BU + ten; }) ?? He.Find(delegate(HeTa h) { return h.Loai == LoaiHe.BuKhi && h.He13 == ten; });
        }
        /// Các hệ hút khói ở phép tính 13 chưa có hệ bù khí nào lấy số.
        public static List<string> ChuaBuKhi() { return He13().FindAll(delegate(string s) { return !He.Exists(delegate(HeTa h) { return h.Loai == LoaiHe.BuKhi && h.He13 == s; }); }); }
        static List<string> He13()
        {
            List<string> d = DsHe13();
            string ten = PhienHutKhoi.TenHe();
            if (PhienHutKhoi.Vung.Count > 0 && !d.Contains(ten) && !PhienHutKhoi.DsHe().Contains(ten)) d.Add(ten); // có trong DsHe mà không có trong DsHe13: phép tính 13 đã bỏ hệ này
            return d;
        }
        static string CauChuaBu(List<string> ten) { return CHUA_BU + string.Join(", ", ten.ToArray()) + ". Mở từng hệ ở phép tính 13 rồi quét lại ở đây."; }
        /// Câu nhắc các hệ hút khói chưa có hệ bù khí, tru: hệ vừa báo riêng; "" = đủ.
        public static string NhacChuaBu(string tru) { List<string> d = ChuaBuKhi(); d.Remove(tru); return d.Count == 0 ? "" : CauChuaBu(d); }

        /// Các câu của LuuY còn đúng với phiên lúc này: người dùng có thể đã xoá hệ, thêm hệ bù khí, sửa cửa sau khi quét.
        public static List<string> LuuYCon()
        {
            bool bu = He.Exists(delegate(HeTa h) { return h.Loai == LoaiHe.BuKhi; });
            List<string> d = new List<string>();
            foreach (string s0 in LuuY)
            {
                string s = s0; bool bo = false;
                foreach (KeyValuePair<string, string> t in TenQuet)
                    if (!He.Exists(delegate(HeTa h) { return h.Khoa == t.Key; }) // câu bắt đầu bằng tên hệ đã xoá, hoặc nói hệ đó được giữ, được lập lại
                        && (s.StartsWith(t.Value + ":", StringComparison.Ordinal) || s.StartsWith(t.Value + ",", StringComparison.Ordinal) || s.StartsWith(t.Value + " (", StringComparison.Ordinal) || s.StartsWith("Hệ " + t.Value + " đã xoá", StringComparison.Ordinal) || s.Contains("Hệ " + t.Value + " vẫn giữ số cũ"))) bo = true;
                if (s.StartsWith(CHUA_LAP, StringComparison.Ordinal)) bo = bu;
                else if (s.StartsWith(CHUA_BU, StringComparison.Ordinal) && !PhienHutKhoi.KhacBanVe(BanVe)) { List<string> c = ChuaBuKhi(); bo = c.Count == 0; if (!bo && bu) s = CauChuaBu(c); }
                else if (s.StartsWith(LUU_THANG, StringComparison.Ordinal)) bo = !He.Exists(delegate(HeTa h) { return h.Loai == LoaiHe.BuongThang; });
                else if (s.StartsWith(LUU_CUA, StringComparison.Ordinal)) bo = !He.Exists(delegate(HeTa h) { return h.Cua.Exists(delegate(CuaTa c) { return c.Quet != null && c.Cao == c.Quet[CUA_CAO]; }); });
                else if (s.StartsWith(LUU_CAO, StringComparison.Ordinal)) bo = !He.Exists(delegate(HeTa h) { return h.Loai != LoaiHe.BuKhi && Hk.Tim(h.Ts, "TA_HT").Nguon != NguonSo.Nhap; });
                if (!bo) d.Add(s);
            }
            for (int i = 0; i < He.Count; i++) for (int j = 0; j < i; j++) { string s = CauTrung(He[j], He[i]); if (s.Length > 0) d.Add(s); }
            foreach (HeTa h in He)                                      // số và nguồn đang tính, không phải lúc quét
            {
                if (h.Loai != LoaiHe.BuKhi || h.He13.Length == 0) continue;
                ThamSo q = Hk.Tim(h.Ts, "TA_LH");
                if (q.GiaTri.Trim().Length > 0) d.Add(h.Ten() + ": lưu lượng khói hút " + q.GiaTri.Trim() + " m³/h " + (q.Nguon == NguonSo.Nhap ? "gõ tay, không theo phép tính 13." : h.Lech13.Length > 0 ? "giữ số cũ, " + h.Lech13 + "." : "lấy từ phép tính 13, hệ " + h.He13 + "."));
            }
            return d;
        }

        /// Phép tính 13 có thể đã đổi: hệ bù khí lấy lại số của đúng hệ hút khói đó; không lấy lại được thì ghi Lech13 để lõi cảnh báo.
        public static void DongBo13()
        {
            foreach (HeTa h in He)
            {
                h.Lech13 = "";
                if (h.Loai != LoaiHe.BuKhi || h.He13.Length == 0 || Hk.Tim(h.Ts, "TA_LH").Nguon == NguonSo.Nhap) continue;
                string ly;
                if (h.BanVe13.Length > 0 && PhienHutKhoi.KhacBanVe(h.BanVe13) && (h.Dau13.Length == 0 || h.Dau13 != PhienHutKhoi.DauBanVe)) ly = "phép tính 13 đang giữ số của bản vẽ khác với lúc lấy số"; // cùng tệp quét lại: dấu mới; lưu tên khác: dấu cũ
                else if (h.He13 == PhienHutKhoi.TenHe() && PhienHutKhoi.Vung.Count == 0) ly = Lay13(h);
                else if (!He13().Contains(h.He13)) ly = "phép tính 13 không còn hệ " + h.He13 + " trong danh sách hệ";
                else if (h.He13 == PhienHutKhoi.TenHe()) ly = Lay13(h);
                else
                {
                    Action tra = PhienHutKhoi.Chup();
                    try { PhienHutKhoi.MoHe(h.He13); ly = Lay13(h); } finally { tra(); }
                }
                h.Lech13 = ly;
            }
        }

        /// Lấy lưu lượng quạt hút của hệ đang mở ở phép tính 13 vào hệ bù khí: TA_LH, TA_TK (từ γ của vùng, giữ đúng khối lượng), TA_YK. "" = được, khác = lý do. Ô người dùng đã gõ thì giữ.
        public static string LayTuHutKhoi(HeTa he)
        {
            string ly = Lay13(he);
            if (ly.Length == 0) { he.He13 = PhienHutKhoi.TenHe(); he.BanVe13 = PhienHutKhoi.BanVe; he.Dau13 = PhienHutKhoi.DauBanVe; }
            return ly;
        }
        static string Lay13(HeTa he)
        {
            if (he.Loai != LoaiHe.BuKhi) return "chỉ hệ bù khí mới lấy lưu lượng hút khói";
            if (PhienHutKhoi.Vung.Count == 0) return "phép tính 13 chưa có vùng hút khói: gõ lưu lượng khói hút, hoặc tính hút khói trước";
            if (BanVe.Length > 0 && PhienHutKhoi.KhacBanVe(BanVe)) return "phép tính 13 đang giữ số của bản vẽ khác";
            KqHk k = PhienHutKhoi.Tinh();
            if (k.Loi.Count > 0 || double.IsNaN(k.QQuat)) return "phép tính 13 chưa ra lưu lượng: " + string.Join(" ", k.Loi.ToArray());
            string[] gamma = { "gamma_ran", "gamma_soi", "gamma_long_khi", "gamma_hanh_lang", "gamma_hanh_lang" };  // theo thứ tự Hk.LOAI_VUNG
            double q = 0, g = 0, y = double.MaxValue;
            bool lonNhat = Hk.Chon(PhienHutKhoi.Ts, "HK_GOP") == 1;     // chỉ bật vùng cháy: lấy vùng nhiều khói nhất theo khối lượng, không lấy trung bình
            foreach (VungHk v in k.Vung)
            {
                double gv = v.Q * HangSo.So(PhienHutKhoi.DU_LIEU, gamma[Hk.Chon(v.Ts, "HK_VLOAI")]) / CongThucTa.G;
                if (!lonNhat) { q += v.Q; g += gv; } else if (gv > g) { q = v.Q; g = gv; }
                double yv = Hk.So(v.Ts, "HK_VY");
                if (!v.HanhLang() && !double.IsNaN(yv)) y = Math.Min(y, yv);
            }
            string nguon = "phép tính 13, hệ " + PhienHutKhoi.TenHe();
            Lay(he, "TA_LH", SoVn.VietGon(k.QQuat, 0), nguon);
            Lay(he, "TA_TK", SoVn.VietGon(353 * q / g - 273, 1), nguon + ", suy từ γ của khói");
            if (y < double.MaxValue) Lay(he, "TA_YK", SoVn.VietGon(y, 3), nguon);
            return "";
        }
        static void Lay(HeTa he, string ma, string giaTri, string nguon)
        {
            ThamSo t = Hk.Tim(he.Ts, ma);
            if (t.Nguon == NguonSo.Nhap) return;
            t.GiaTri = giaTri; t.Nguon = NguonSo.Tinh; t.CanCu = nguon;
        }

        // ----- tính -----
        /// Tính một hệ; không động tới phiên.
        public static KqTa TinhHe(HeTa he) { return TinhTa.Tinh(he, null); }

        /// Tính mọi hệ của phiên: lưới kết quả, bảng trên bản vẽ, sơ đồ và thuyết minh cùng lấy từ đây.
        public static KqPhienTa Tinh()
        {
            KqPhienTa p = new KqPhienTa();
            if (He.Count == 0) { p.Loi.Add("Chưa có hệ nào: quét mặt bằng hoặc bấm Thêm hệ."); return p; }
            DongBo13();
            List<string> nha = SoDoTa.TangNha(He.ConvertAll<KqTa>(TinhHe)); // trục của hệ này đi qua cả tầng chỉ hệ khác có
            foreach (HeTa h in He)
            {
                KqTa k = TinhTa.Tinh(h, nha);
                p.He.Add(k);
                if (h.Loai != LoaiHe.BuKhi)
                    foreach (string l in LuuYCon())
                        if (l.EndsWith("Tầng này chưa tính.", StringComparison.Ordinal)) k.So.ThemKiem("Số tầng", "mọi mặt bằng trong vùng quét đọc được phòng", l, false, true, "QCVN 06:2022/BXD, D.11").GhiChu = "Buồng của hệ đi qua tầng này thì lưu lượng đang thiếu: vẽ polyline kín quanh buồng rồi quét lại, hoặc thêm tầng đó vào cột Tầng của bảng cửa.";
                foreach (string l in k.Loi) p.Loi.Add(h.Ten() + ": " + l);
            }
            for (int i = 0; i < He.Count; i++)
                for (int j = 0; j < i; j++) if (He[i].Ten() == He[j].Ten()) p.Loi.Add("Hai hệ cùng tên " + He[i].Ten() + ": đổi tên một hệ.");
            if (p.Loi.Count > 0) return p;
            p.Hinh = SoDoTa.Tao(p.He);
            p.So = Gop(p.He);
            return p;
        }

        /// Câu của lần quét nói có buồng thang, giếng thang, khoang đệm máy chưa xét: các hệ đã tính vẫn đúng, nhưng thuyết minh chung không được ĐẠT.
        public const string KT_SOT = "Buồng máy chưa xét";
        static readonly Regex BUONG_SOT = new Regex(@"chưa tính thang đó|nên chưa tính: giếng thang|chưa chắc là buồng thang|máy chưa tính: (?:(?!\. Cần).)*(?:thang|đệm)", RegexOptions.IgnoreCase);

        static SoTinh Gop(List<KqTa> ds)
        {
            SoTinh s = new SoTinh { TieuDe = "Thuyết minh tính tăng áp – bù khí", HangMuc = TEN, BanVe = BanVe, CheDo = BanVe.Length > 0 ? "Theo bản vẽ" : "Nhập tay", TenAnh = "SƠ ĐỒ NGUYÊN LÝ" };
            s.LuuYDau = string.Join("\n", LuuYCon().FindAll(delegate(string l) { return !l.StartsWith(BO_SO, StringComparison.Ordinal); }).ToArray()); // hồ sơ của bản vẽ này không nêu tên bản vẽ kia
            BangKq t = new BangKq { Ten = "TỔNG HỢP CÁC HỆ", Cot = new string[] { "Hệ", "Loại", "Cách A (m³/s)", "Cách B (m³/s)", "Q quạt (m³/h)", "H quạt (Pa)", "Trục (mm)", "Van xả áp (m²)", "Kết luận" } };
            s.Bang.Add(t);
            foreach (KqTa k in ds)
            {
                string ten = k.Ten();
                bool bu = k.He.Loai == LoaiHe.BuKhi;
                MucDat kl = TinhTa.KetLuan(k);
                t.Them(kl, ten, ThamSoTa.TEN_LOAI[(int)k.He.Loai], bu ? "—" : SoVn.VietGon(k.QA, 3), bu ? "—" : SoVn.VietGon(k.QB, 3), k.CoQuat ? SoVn.Viet(k.QQuat, 0) : "bù tự nhiên", k.CoQuat ? SoVn.VietGon(k.HChon, 1) : "—",
                    k.CoQuat ? Hk.VietCo(k.Rong, k.Cao) : "—", bu ? "—" : k.GhiVan(), SoTinh.ChuMuc(kl));
                foreach (ThamSo o in k.He.Ts)
                    if (o.GiaTri.Trim().Length > 0)
                    {
                        ThamSo c = new ThamSo { Ma = o.Ma, Nhom = ten + " · " + o.Nhom, Ten = o.Ten, KyHieu = o.KyHieu, GiaTri = o.GiaTri, DonVi = o.DonVi, Nguon = o.Nguon, CanCu = o.CanCu };
                        s.DsThamSo.Add(c);
                    }
                foreach (BuocTinh b in k.So.Buoc) s.ThemBuoc(ten + " · " + b.Nhom, b.Ten, b.CongThuc, b.KyHieu, b.ThaySo, b.KetQua, b.DonVi, b.CanCu);
                foreach (PhepKiem q in k.So.Kiem) s.Kiem.Add(new PhepKiem { Ten = ten + " — " + q.Ten, DieuKien = q.DieuKien, GiaTri = q.GiaTri, CanCu = q.CanCu, GhiChu = q.GhiChu, Muc = q.Muc });
                foreach (string g in k.So.GhiChu) s.GhiChu.Add(ten + ": " + g);
                s.Bang.AddRange(k.So.Bang);
            }
            List<string> sot = LuuYCon().FindAll(delegate(string l) { return BUONG_SOT.IsMatch(l); });
            if (sot.Count > 0) s.ThemKiem(KT_SOT, "buồng thang, giếng thang máy, khoang đệm nào cũng được xét", sot.Count + " điều phải soát", false, true, "").GhiChu = string.Join(" ", sot.ToArray());
            if (ds.Exists(delegate(KqTa k) { return k.He.Loai == LoaiHe.BuKhi; })) s.GhiChu.Add("Hệ bù khí chỉ được dùng cùng hệ hút xả khói tương ứng (D.1.6).");
            s.GhiChu.Add("Công thức rò khe, khe hở cửa, rò ống, lực mở cửa lấy theo EN 12101-6:2005, chỉ để tham khảo; QCVN 06 phụ lục D chỉ cho mức áp dư, vận tốc và trường hợp tính.");
            s.GhiChu.Add("Dòng tô vàng ở bảng cột áp là số tạm tính: thay bằng số của tuyến ống thật và catalogue.");
            return s;
        }

        // ----- xuất -----
        /// PNG của sơ đồ nguyên lý.
        public static byte[] Anh(KqPhienTa p) { return VeGdi.Png(p.Hinh, 1600, 2400); }

        /// Ghi thuyết minh HTML có sơ đồ, trả đường dẫn. Cần p.Loi rỗng.
        public static string GhiThuyetMinh(KqPhienTa p)
        {
            string md = TimDuLieu.DocChu(TimDuLieu.FileTriThuc(TRI_THUC));
            p.So.AnhPng = Anh(p);
            p.So.ChuThichAnh = "Sơ đồ nguyên lý tăng áp – bù khí. Lưu lượng, cỡ ống theo kết quả tính.";
            return ThuyetMinhHtml.Ghi(p.So, md == null ? null : MdHtml.LayMuc(md, 9), ThuMucKq, "TANG_AP_BU_KHI");
        }

        /// Một dòng JSON (số InvariantCulture) cho bộ thử và cho AI đọc dòng lệnh; trị chưa có là null.
        public static string KqJson(KqPhienTa p)
        {
            List<object> ds = new List<object>();
            foreach (KqTa k in p.He)
            {
                Dictionary<string, object> o = new Dictionary<string, object>();
                bool co = k.Loi.Count == 0;
                o["ten"] = k.Ten(); o["loai"] = k.He.Loai.ToString();
                o["qa_m3s"] = So(k.QA, 6); o["qb_m3s"] = So(k.QB, 6); o["q13_m3s"] = So(k.Q13, 6); o["q_chon_m3s"] = So(k.QChon, 6); o["q_quat_m3h"] = So(k.QQuat, 0);
                o["h_can"] = So(k.HCan, 1); o["h_chon"] = So(k.HChon, 1); o["kw"] = So(k.Kw, 3); o["van_xa_m2"] = So(k.AVan, 3); o["p_mo_pa"] = So(k.PMo, 1); o["v_mo_ms"] = So(k.VMo, 2);
                o["la_m3h"] = So(k.La, 1); o["a_lo_m2"] = So(k.ALo, 3);
                o["truc"] = k.Dong == null ? null : Hk.VietCo(k.Rong, k.Cao); o["mieng"] = k.Dong == null ? null : Hk.VietCo(k.RongMieng, k.CaoMieng);
                o["so_tang"] = k.Tang.Count; o["ket_luan"] = co ? TinhTa.KetLuan(k).ToString() : null;
                ds.Add(o);
            }
            Dictionary<string, object> r = new Dictionary<string, object>();
            r["he"] = ds; r["loi"] = p.Loi;
            return DocJson.Viet(r);
        }
        static object So(double x, int soLe) { return double.IsNaN(x) ? null : (object)Math.Round(x, soLe); }
    }
}
