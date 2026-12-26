// Phép tính 15 — phiên thông gió tự nhiên: ô nhập, tính, danh sách dòng, thuyết minh. File THUẦN. C# 5.
// Công thức, căn cứ: 01_TRI_THUC_TINH/15_THONG_GIO_TU_NHIEN.md; trị số: 03_DU_LIEU_TINH/thong_gio.json. Lưu lượng khói của phòng, hành lang: gọi lõi phép tính 13.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using TKPCCC.TinhToan.HutKhoi;

namespace TKPCCC.TinhToan.ThongGio
{
    public static class PhienThongGio
    {
        public const string DU_LIEU = "thong_gio.json", TRI_THUC = "15_THONG_GIO_TU_NHIEN.md", TEN = "15 · Thông gió tự nhiên";
        public const int AP_SUAT = 0, NFPA = 1;
        public static readonly string[] CACH = { "Bằng áp suất", "NFPA 204" };
        public const string LUU_Y_NFPA = "NFPA 204-2021 chương 9 dùng cho nhà một tầng không có sprinkler (mục 1.1.1), hoặc tầng trên cùng của nhà nhiều tầng (A.1.1.1). Tờ tính lấy một đám cháy, chân ở mặt sàn. Đám cháy dài, hẹp (dãy kệ) thì phải có cạnh dài Ws để nhân thêm khói theo mục 9.2.3.5; tờ để trống Ws là tính cho đám cháy gọn.";
        const string QC = "QCVN 06:2022/BXD phụ lục D, ", TC = "TCVN 5687:2024 ", NF = "NFPA 204-2021 mục ", ASH = "ASHRAE Fundamentals 2021 chương 16", KT = "–", NHAP = "người dùng nhập";
        const string SO_MAU = "số mẫu, sửa theo công trình";
        /// Ô mà mặc định là số mẫu của file Excel, không phải trị số có căn cứ.
        static readonly string[] MAU = { "TGA_CUA1", "TGA_CUA2", "TGA_S", "TGA_H", "TGA_Z1", "TGA_Q",
            "TGB_H", "TGB_S", "TGB_AF", "TGB_QM", "TGB_ZS", "TGB_CUA1", "TGB_CUA2", "TGB_HV", "TGB_KC", "TGB_R" };
        /// Ô mà mặc định mang tên một nguồn: gõ số khác thì căn cứ là người dùng nhập.
        static readonly string[] CO_NGUON = { "TGA_T1", "TGA_K", "TGA_CD", "TGB_CDV", "TGB_CDI" };
        const int GO_SO = 0, PHONG = 1, HANH_LANG = 2;                  // mục của ô TGA_QCACH
        static readonly string[] KHOA_T1 = { "t1_soi", "t1_ran", "t1_long_khi" };
        static readonly int[] LOAI_HK = { 1, 0, 2 };                    // mục của TGA_LOAI -> mục của Hk.LOAI_VUNG

        public static int Cach = AP_SUAT;                  // thẻ đang mở: lệnh chọn vùng, lệnh vẽ làm cho cách này
        public static string BanVe = "", DauBanVe = "", ThuMucKq = null;   // y nghĩa ở PhienAcQuy
        public static readonly List<string> LuuY = new List<string>();     // việc máy tự làm ở lần chọn vùng gần nhất
        static readonly List<ThamSo>[] ts = new List<ThamSo>[2];

        static double So(string khoa) { return HangSo.So(DU_LIEU, khoa); }
        static string V(double x) { return SoVn.VietGon(x, 4); }

        // ----- ô nhập -----
        /// Ô nhập của một cách tính (tạo mặc định ở lần gọi đầu).
        public static List<ThamSo> Ts(int cach) { return ts[cach] ?? (ts[cach] = cach == NFPA ? TaoNfpa() : TaoApSuat()); }
        public static ThamSo Tim(int cach, string ma) { return Hk.Tim(Ts(cach), ma); }

        static ThamSo O(List<ThamSo> ds, string ma, string nhom, string ten, string ky, string dv, string gt, double min, double max, string canCu, string ghiChu)
        {
            ThamSo t = new ThamSo();
            t.Ma = ma; t.Nhom = nhom; t.Ten = ten; t.KyHieu = ky; t.DonVi = dv; t.GiaTri = gt; t.GiaTriMacDinh = gt; t.Nguon = t.NguonTrong = NguonSo.MacDinh;
            t.Min = min; t.Max = max; t.CanCu = canCu; t.GhiChu = ghiChu;
            ds.Add(t);
            return t;
        }
        static void Hop(List<ThamSo> ds, string ma, string nhom, string ten, string canCu, string ghiChu, params string[] muc)
        {
            O(ds, ma, nhom, ten, "", "", muc[0], double.NaN, double.NaN, canCu, ghiChu).LuaChon = muc;
        }
        static void Cua(List<ThamSo> ds, string ma, string nhom, string ten, string gt, string canCu)
        {
            ThamSo t = O(ds, ma, nhom, ten, "", "m", gt, double.NaN, double.NaN, canCu, "Gõ 2x1,3x1,8; thiếu số lượng là một cửa");
            t.Kiem = delegate { double[] c; string l = DocCua(t.GiaTri, out c); return l.Length == 0 ? "" : t.Ten + ": " + l; };
        }
        /// Chép ô của phép tính 13: chữ, miền, mặc định, căn cứ chỉ ở ThamSoHk.
        static void Muon(List<ThamSo> ds, List<ThamSo> hk, string maHk, string ma, string nhom)
        {
            ThamSo m = Hk.Tim(hk, maHk), t = O(ds, ma, nhom, m.Ten, m.KyHieu, m.DonVi, m.GiaTriMacDinh, m.Min, m.Max, m.CanCu, m.GhiChu);
            t.LuaChon = m.LuaChon; t.Nguon = t.NguonTrong = m.NguonTrong;
        }

        const string N_T = "Nhiệt độ", N_BU = "Cửa bù khí", N_THOAT = "Cửa thoát khói", N_Q = "Lưu lượng khói yêu cầu", N_KV = "Khu vực";
        const string CC_T0 = "QCVN 02:2022/BXD Bảng A.5", GC_T0 = "Nhiệt độ cao nhất tuyệt đối ở địa phương; mặc định là trạm Đồng Phú (Đồng Xoài), tháng 3";

        static List<ThamSo> TaoApSuat()
        {
            List<ThamSo> d = new List<ThamSo>(), hk = ThamSoHk.TaoVung("", 0);
            O(d, "TGA_TEN", N_KV, "Tên khu vực", "", "", "Sảnh thông tầng", double.NaN, double.NaN, "", "In ở dòng \"Cụ thể\"; mỗi vùng, mỗi tên một bảng trên bản vẽ");
            O(d, "TGA_T1", N_T, "Nhiệt độ khói trong công trình (T1)", "T1", "°C", V(So(KHOA_T1[0])), 50, 1500, TC + "phụ lục H, H.3", "Điền theo vật cháy, gõ đè được");
            Hop(d, "TGA_LOAI", N_T, "Vật cháy", TC + "phụ lục H, H.3", "Chọn thì T1 điền theo bảng", "Sợi; hành lang, sảnh", "Vật thể rắn", "Chất lỏng, khí");
            O(d, "TGA_T0", N_T, "Nhiệt độ không khí ngoài công trình (T0)", "T0", "°C", V(So("t0")), -10, 60, CC_T0, GC_T0);
            Cua(d, "TGA_CUA1", N_BU, "Cửa bù khí: số × rộng × cao", "1 × 1 × 1", "");
            O(d, "TGA_K", N_BU, "Tỉ lệ diện tích hữu hiệu của cửa (k)", "k", "", V(So("k_hh")), 0.1, 1, "quy ước của bảng Excel", "Dùng cho cả hai cửa");
            Hop(d, "TGA_THOAT", N_BU, "Người thoát nạn qua cửa bù khí", QC + "D.14.5 a", "Không có người thoát nạn qua cửa thì không áp giới hạn vận tốc", "Có", "Không");
            O(d, "TGA_Z1", N_BU, "Cao độ tâm cửa bù khí (z1)", "z1", "m", "0,5", CUA_MIN / 2, 100, "", "Tính từ mặt sàn; chưa gõ thì bằng nửa chiều cao cửa bù khí");
            Cua(d, "TGA_CUA2", N_THOAT, "Cửa thoát khói: số × rộng × cao", "1 × 1,3 × 1,8", QC + "D.2 CHÚ THÍCH 4");
            O(d, "TGA_S", N_THOAT, "Diện tích sàn khu vực (F)", "F", "m²", "76,3", 1, 1e5, QC + "D.2 CHÚ THÍCH 4", "Bấm Chọn vùng để lấy trên bản vẽ");
            O(d, "TGA_H", N_THOAT, "Khoảng cách tâm cửa bù khí và tâm cửa thoát khói (H)", "H", "m", "4,4", 0.2, 200, "", "Theo phương đứng");
            O(d, "TGA_CD", N_THOAT, "Hệ số lưu lượng của cửa (Cd)", "Cd", "", V(So("cd")), 0.1, 1, ASH, "Dùng cho cả hai cửa; gõ 1 là bỏ hệ số như bảng Excel");
            Hop(d, "TGA_QCACH", N_Q, "Cách lấy lưu lượng khói", TC + "phụ lục H", "", "Gõ số", "Phòng: TCVN 5687 H.2", "Hành lang, sảnh: TCVN 5687 H.1");
            O(d, "TGA_Q", N_Q, "Lưu lượng khói yêu cầu", "Q2yc", "m³/h", "3.000", 1, 1e7, "", "Theo bảng tính lưu lượng khói của công trình");
            Muon(d, hk, "HK_VY", "TGA_Y", N_Q); Muon(d, hk, "HK_VSPK", "TGA_SPK", N_Q);
            Hop(d, "TGA_NHA", N_Q, "Loại nhà", TC + "phụ lục H, H.1", "", Hk.LOAI_VUNG[Hk.LOAI_HANH_LANG], Hk.LOAI_VUNG[Hk.LOAI_CONG_CONG]);
            Muon(d, hk, "HK_VB", "TGA_B", N_Q); Muon(d, hk, "HK_VH", "TGA_HC", N_Q); Muon(d, hk, "HK_VKD", "TGA_KD", N_Q);
            return d;
        }

        static List<ThamSo> TaoNfpa()
        {
            List<ThamSo> d = new List<ThamSo>();
            const string N_CHAY = "Nhà và đám cháy";
            O(d, "TGB_TEN", N_KV, "Tên khu vực", "", "", "Nhà xưởng", double.NaN, double.NaN, "", "In ở dòng \"Cụ thể\"; mỗi vùng, mỗi tên một bảng trên bản vẽ");
            O(d, "TGB_H", N_CHAY, "Chiều cao từ sàn tới nóc gió (H)", "H", "m", "11", 2.5, 100, "", "");
            O(d, "TGB_S", N_CHAY, "Diện tích sàn khu vực (F)", "F", "m²", "3.600", 1, 1e6, "", "Bấm Chọn vùng để lấy trên bản vẽ");
            O(d, "TGB_AF", N_CHAY, "Diện tích đám cháy (Af)", "Af", "m²", "45", 0.1, 1e4, "", "");
            O(d, "TGB_WS", N_CHAY, "Cạnh dài đám cháy dãy kệ (Ws)", "Ws", "m", "", 0.1, 1000, NF + "9.2.3.4, 9.2.3.5", "Chỉ gõ khi cháy dãy kệ, dãy hàng, băng tải dài và hẹp. Đám cháy gọn phải để trống: gõ vào thì nhiệt độ khói (dòng 17) ra thấp hơn thật");
            O(d, "TGB_QM", N_CHAY, "Nhiệt giải phóng trên 1 m² sàn (q″)", "q″", "kW/m²", "3.000", 10, 50000, "NFPA 204-2021 Bảng E.5.2(b)", "Chọn theo hàng hoá, cách xếp hàng");
            O(d, "TGB_ZS", N_CHAY, "Chiều cao từ sàn tới đáy lớp khói (zs)", "zs", "m", "3", 0.5, 100, QC + "D.8", "");
            O(d, "TGB_T0", N_T, "Nhiệt độ không khí ngoài công trình (T0)", "T0", "°C", V(So("t0")), -10, 60, CC_T0, GC_T0);
            Cua(d, "TGB_CUA1", N_BU, "Cửa bù khí: số × rộng × cao từ sàn", "3 × 4 × 2,5", QC + "D.14.5 a");
            O(d, "TGB_CDI", N_BU, "Hệ số lưu lượng cửa bù khí (Cdi)", "Cdi", "", V(So("nf_cdi")), 0.1, 1, NF + "9.2.4.2, Bảng 9.2.4.2", "Có số của hãng cửa thì thay");
            Hop(d, "TGB_THOAT", N_BU, "Người thoát nạn qua cửa bù khí", QC + "D.14.5 a", "Không có người thoát nạn qua cửa thì không áp giới hạn vận tốc", "Có", "Không");
            O(d, "TGB_CDV", N_THOAT, "Hệ số lưu lượng cửa thoát khói (Cdv)", "Cdv", "", V(So("nf_cdv")), 0.1, 1, NF + "9.2.4.2, Bảng 9.2.4.2", "Có số của hãng cửa thì thay");
            Cua(d, "TGB_CUA2", N_THOAT, "Cửa thoát trên mái: số × rộng × dài", "2 × 3 × 42", NF + "5.4.1");
            O(d, "TGB_HV", N_THOAT, "Từ tâm cửa thoát khói lên nóc (hv)", "hv", "m", "0,6", 0, 50, "", "");
            O(d, "TGB_KC", N_THOAT, "Khoảng cách tâm hai cửa thoát khói (S)", "S", "m", "32", 0.1, 1000, NF + "5.4.2", "Hai cửa cạnh nhau");
            O(d, "TGB_R", N_THOAT, "Từ điểm tường xa nhất tới tâm cửa thoát gần nhất (r)", "r", "m", "15", 0, 1000, NF + "5.4.3", "Điểm bất kỳ trên tường hoặc rèm, thường là góc nhà");
            return d;
        }

        static readonly Regex DAU_NHAN = new Regex(@"\s*[xX×*]\s*");
        const double CUA_MIN = 0.05, CUA_MAX = 200;                     // m, một cạnh cửa: bắt gõ nhầm mm, không phải trị số quy chuẩn
        /// "2x1,3x1,8", "1.3 × 1.8" (một cửa) ⇒ {số lượng, rộng, cao}, m. Trả "" khi đọc được, ngược lại lý do.
        public static string DocCua(string s, out double[] cua)
        {
            cua = null;
            string t = (s ?? "").Trim(), l;
            string[] p = DAU_NHAN.Split(t);
            if (p.Length < 2 || p.Length > 3) return "không đọc được; gõ dạng 2x1,3x1,8 (m)";
            int le = p.Length - 2;
            double[] c = { 1, SoVn.DocO(p[le], "m", out l), SoVn.DocO(p[le + 1], "m", out l) };
            if (le == 1) c[0] = SoVn.DocO(p[0], "", out l);
            if (double.IsNaN(c[0] + c[1] + c[2])) return "không đọc được; gõ dạng 2x1,3x1,8 (m)";
            if (c[0] < 1 || c[0] > 1000 || c[0] != Math.Floor(c[0])) return "số lượng cửa " + V(c[0]) + " phải là số nguyên từ 1 tới 1.000";
            for (int i = 1; i < 3; i++)
                if (c[i] < CUA_MIN || c[i] > CUA_MAX)
                    return "cạnh cửa " + V(c[i]) + " m ngoài miền [" + V(CUA_MIN) + "; " + V(CUA_MAX) + "]" + (c[i] / 1000 >= CUA_MIN && c[i] / 1000 <= CUA_MAX ? ", có phải " + V(c[i] / 1000) + "?" : "");
            cua = c;
            return "";
        }

        /// Người dùng sửa một ô. Trống ⇒ về mặc định. Chuỗi cửa đọc được thì chuẩn lại dạng "2 × 1,3 × 1,8". Đổi vật cháy ⇒ T1 điền lại theo bảng; đổi cửa bù khí ⇒ z1 chưa gõ tay theo cửa sát sàn.
        public static void Sua(ThamSo o, string giaTri)
        {
            string v = (giaTri ?? "").Trim(), cu = o.GiaTri;
            double[] c;
            if (v.Length == 0) { o.GiaTri = o.GiaTriMacDinh; o.Nguon = o.NguonTrong; }
            else
            {
                if (o.LuaChon != null && Array.IndexOf(o.LuaChon, v) < 0) return;
                o.GiaTri = o.Kiem != null && DocCua(v, out c).Length == 0 ? string.Join(" × ", Array.ConvertAll<double, string>(c, V)) : v;
                o.Nguon = NguonSo.Nhap;
            }
            if (o.Ma == "TGA_CUA1" && DocCua(o.GiaTri, out c).Length == 0)
            {
                ThamSo z1 = Tim(AP_SUAT, "TGA_Z1");
                z1.GiaTriMacDinh = V(c[2] / 2);
                if (z1.Nguon != NguonSo.Nhap) z1.GiaTri = z1.GiaTriMacDinh;
            }
            if (o.Ma != "TGA_LOAI" || o.GiaTri == cu) return;
            ThamSo t1 = Tim(AP_SUAT, "TGA_T1");
            t1.GiaTri = t1.GiaTriMacDinh = V(So(KHOA_T1[Array.IndexOf(o.LuaChon, o.GiaTri)]));
            t1.Nguon = NguonSo.MacDinh;
        }

        /// Lệnh chọn vùng: đặt tên, diện tích sàn cho cách đang mở; ô khác giữ nguyên. Bản vẽ khác ⇒ mọi ô về mặc định, có báo ở LuuY.
        public static void DatVung(string banVe, string ten, double a)
        {
            LuuY.Clear();
            if (KhacBanVe(banVe))
            {
                LuuY.Add("Đã bỏ số liệu của " + Path.GetFileName(BanVe) + ": mọi ô của cả hai cách tính về mặc định.");
                ts[AP_SUAT] = ts[NFPA] = null;
            }
            BanVe = banVe ?? "";
            string dau = Cach == NFPA ? "TGB_" : "TGA_", dt = SoVn.VietGon(a, 2);
            ThamSo oTen = Tim(Cach, dau + "TEN"), oS = Tim(Cach, dau + "S");
            if (oS.Nguon == NguonSo.Nhap && oS.GiaTri != dt) LuuY.Add("Diện tích sàn gõ tay " + oS.GiaTri + " m² thay bằng số đo trên bản vẽ " + dt + " m².");
            oS.GiaTri = dt; oS.Nguon = NguonSo.BanVe;
            if (string.IsNullOrEmpty(ten) || ten.Trim().Length == 0) return;
            oTen.GiaTri = ten.Trim(); oTen.Nguon = NguonSo.BanVe;
        }
        public static bool KhacBanVe(string banVe) { return BanVe.Length > 0 && !string.Equals(BanVe, banVe ?? "", StringComparison.OrdinalIgnoreCase); }

        // ----- tính -----
        static bool KhacNguon(ThamSo o) { string l; return Array.IndexOf(CO_NGUON, o.Ma) >= 0 && o.So() != SoVn.DocO(o.GiaTriMacDinh, o.DonVi, out l); }

        /// Ô đang dùng: ô của cách lấy lưu lượng khói không chọn thì không hiện, không kiểm.
        static bool Hien(string ma)
        {
            int c = Array.IndexOf(new string[] { "TGA_Q", "TGA_Y", "TGA_SPK", "TGA_NHA", "TGA_B", "TGA_HC", "TGA_KD" }, ma);
            if (c < 0) return true;
            if (ma == "TGA_KD" && Hk.Chon(Ts(AP_SUAT), "TGA_NHA") != 1) return false;
            if (ma == "TGA_Y") return Hk.Chon(Ts(AP_SUAT), "TGA_QCACH") != HANH_LANG; // hành lang, sảnh: đáy lớp khói lấy z_min
            return Hk.Chon(Ts(AP_SUAT), "TGA_QCACH") == (c == 0 ? GO_SO : c < 3 ? PHONG : HANH_LANG);
        }

        /// Dựng tờ tính: mỗi hàm Them* thêm một dòng vào kq.Dong; Kiem ghi câu kiểm vào dòng và phép kiểm vào kq.So.
        class To
        {
            public KqTg Kq = new KqTg();
            public Dictionary<string, string> Loi = new Dictionary<string, string>();  // mã ô -> "tên ô: lý do"
            public bool Dung { get { return Loi.Count == 0; } }
            readonly List<string> dongSai = new List<string>(), dongCanhBao = new List<string>();
            string tt = "";

            public To(int cach)
            {
                Kq.Cach = cach;
                Kq.Ten = Ts(cach)[0].GiaTri;
                foreach (ThamSo o in Ts(cach))
                {
                    if (!Hien(o.Ma)) continue;
                    string l = o.GiaTri.Trim().Length == 0 && o.NguonTrong == NguonSo.Thieu ? o.Ten + ": chưa nhập" : o.NgoaiMien();
                    if (l.Length > 0) Loi[o.Ma] = l;
                }
            }
            public void Sai(string ma, string lyDo) { Loi[ma] = Tim(Kq.Cach, ma).Ten + ": " + lyDo; }
            /// NaN khi ô đang sai.
            public double So(string ma) { return Loi.ContainsKey(ma) ? double.NaN : Tim(Kq.Cach, ma).So(); }
            public double[] Cua(string ma) { double[] c; return DocCua(Tim(Kq.Cach, ma).GiaTri, out c).Length == 0 ? c : new double[] { double.NaN, double.NaN, double.NaN }; }
            public bool LaMau(ThamSo o) { return o.Nguon == NguonSo.MacDinh && Array.IndexOf(MAU, o.Ma) >= 0; }
            public string DoK(string ma) { double x = So(ma); return double.IsNaN(x) ? "" : "= " + V(x + PhienThongGio.So("do_k")) + " K; "; }

            DongTg Them(string soTt, string ten, string giaTri, string dv, string ghiChu)
            {
                DongTg d = new DongTg();
                d.Tt = soTt; d.Con = soTt.Length == 0; d.Ten = ten; d.GiaTri = giaTri; d.DonVi = dv; d.GhiChu = ghiChu;
                if (soTt.Length > 0) tt = soTt;
                Kq.Dong.Add(d);
                return d;
            }
            public void Nhom(string soTt, string ten) { Them(soTt, ten, "", "", "").Nhom = true; }
            public DongTg O(string soTt, string ma, string ghiChu)
            {
                ThamSo o = Tim(Kq.Cach, ma);
                DongTg d = Them(soTt, o.Ten, o.GiaTri.Length > 0 ? o.GiaTri : KT, o.DonVi, !LaMau(o) ? ghiChu : ghiChu.Length > 0 ? "số mẫu; " + ghiChu : SO_MAU);
                d.O = o; d.KyHieu = o.GhiChu; d.CanCu = o.CanCu;
                if (KhacNguon(o)) { d.CanCu = NHAP; d.GhiChu = (ma == "TGA_T1" ? DoK(ma) : "") + NHAP; }
                string l;
                if (Loi.TryGetValue(ma, out l)) d.Loi = l.StartsWith(o.Ten, StringComparison.Ordinal) ? l.Substring(o.Ten.Length).TrimStart(':', ' ') : l; // tên ô đã ở cột Thông số
                return d;
            }
            public DongTg HangSo(string soTt, string ten, string khoa, string dv, string canCu)
            {
                DongTg d = Them(soTt, ten, V(PhienThongGio.So(khoa)), dv, "");
                d.CanCu = canCu;
                return d;
            }
            /// Ô tính; thaySo chỉ ghi khi mọi ô nhập đều đúng.
            public DongTg Tinh(string soTt, string ten, double x, int le, string dv, string ghiChu, string congThuc, string kyHieu, string thaySo, string canCu)
            {
                DongTg d = Them(soTt, ten, Dung && !double.IsNaN(x) ? SoVn.Viet(x, le) : KT, dv, ghiChu);
                d.CongThuc = congThuc; d.KyHieu = kyHieu; d.CanCu = canCu;
                if (Dung) d.ThaySo = thaySo;
                return d;
            }

            public void Ghi(DongTg d, MucDat muc, string cau)
            {
                if (muc > d.Muc) d.Muc = muc;
                d.Cau += (d.Cau.Length > 0 ? "; " : "") + cau;
                List<string> ds = muc == MucDat.KhongDat ? dongSai : muc == MucDat.CanhBao ? dongCanhBao : null;
                if (ds != null && !ds.Contains(tt)) ds.Add(tt);
            }

            /// a ≥ b (nhoHon: a ≤ b). So bằng số chưa làm tròn; không đạt mà hai số in ra trùng nhau thì in thêm số lẻ. im: đạt thì không in câu.
            public void Kiem(DongTg d, string ten, string kyA, double a, bool nhoHon, string kyB, double b, int le, string dv, bool chiCanhBao, bool im, string canCu, string them)
            {
                if (!Dung) return;
                bool bang = SoVn.Viet(a, 6) == SoVn.Viet(b, 6), dat = bang || (nhoHon ? a < b : a > b);
                int le1 = le;
                if (!dat) while (SoVn.Viet(a, le1) == SoVn.Viet(b, le1)) le1++;
                if (le1 > le && d.O == null && d.GiaTri == SoVn.Viet(a, le)) d.GiaTri = SoVn.Viet(a, le1);
                string donVi = dv.Length > 0 ? " " + dv : "", sa = SoVn.VietGon(a, le1), sb = (kyB.Length > 0 ? kyB + " = " : "") + SoVn.VietGon(b, le1) + donVi;
                PhepKiem k = Kq.So.ThemKiem(ten, kyA + (nhoHon ? " ≤ " : " ≥ ") + sb, sa + donVi, dat, chiCanhBao, canCu);
                if (dat && im) return;
                if (!dat && them.Length > 0) { k.GhiChu = them; d.GhiChu = (d.O != null && LaMau(d.O) ? "số mẫu; " : "") + them; } // cách sửa thay chỗ công thức: dòng vẫn chỉ hai dòng chữ
                Ghi(d, k.Muc, (dat ? "Đảm bảo " : SoTinh.ChuMuc(k.Muc) + ": ") + kyA + " = " + sa + (nhoHon ? dat ? " ≤ " : " > " : dat ? " ≥ " : " < ") + sb);
            }

            /// Dòng KẾT LUẬN, bước tính, bảng, hình. Gọi sau khi đã đặt Kq.A hoặc Kq.B.
            public KqTg Xong(string luuYDau)
            {
                List<string> mau = new List<string>();
                foreach (ThamSo o in Ts(Kq.Cach)) if (Hien(o.Ma) && LaMau(o)) mau.Add(o.Ten);
                foreach (string l in Loi.Values) Kq.Loi.Add(l.EndsWith("?") ? l : l + ".");
                Kq.KetLuan = Dung ? Kq.So.KetLuan() : MucDat.ThongTin;
                DongTg d = Them("", "KẾT LUẬN", Dung ? SoTinh.ChuMuc(Kq.KetLuan) : KT, "", mau.Count > 0 ? "còn " + mau.Count + " ô số mẫu chưa sửa" : "");
                d.Con = false; d.KetLuan = true; d.Muc = Kq.KetLuan;
                if (!Dung) { Kq.So = null; Kq.A = null; Kq.B = null; return Kq; }
                List<string> cau = new List<string>();
                if (dongSai.Count > 0) cau.Add("Không đạt dòng " + string.Join(", ", dongSai.ToArray()));
                if (dongCanhBao.Count > 0) cau.Add((cau.Count > 0 ? "cảnh báo" : "Cảnh báo") + " dòng " + string.Join(", ", dongCanhBao.ToArray()));
                d.Cau = cau.Count > 0 ? string.Join("; ", cau.ToArray()) : "Mọi điều kiện đều đạt";

                SoTinh so = Kq.So;
                so.TieuDe = "Thuyết minh tính thông gió (thoát khói) tự nhiên: " + Kq.Ten;
                so.HangMuc = TEN + ", " + CACH[Kq.Cach]; so.BanVe = BanVe; so.CheDo = BanVe.Length == 0 ? "Nhập tay" : "Theo bản vẽ";
                so.LuuYDau = luuYDau + (mau.Count == 0 ? "" : (luuYDau.Length > 0 ? "\n" : "") + "Còn " + mau.Count + " ô đang là số mẫu, chưa sửa theo công trình: " + string.Join("; ", mau.ToArray()) + ".");
                foreach (ThamSo o in Ts(Kq.Cach))
                    if (o.GiaTri.Length == 0) continue; // ô được để trống thì không phải số liệu vào
                    else if (Hien(o.Ma) && !KhacNguon(o)) so.DsThamSo.Add(o);
                    else if (Hien(o.Ma)) PhienThongGio.O(so.DsThamSo, o.Ma, o.Nhom, o.Ten, o.KyHieu, o.DonVi, o.GiaTri, o.Min, o.Max, NHAP, o.GhiChu).Nguon = o.Nguon; // bản chép: ô gốc giữ căn cứ của nguồn
                List<BuocTinh> loi13 = so.Buoc;                         // bước tính lưu lượng khói của lõi 13: xếp sau
                so.Buoc = new List<BuocTinh>();
                string nhom = "";
                foreach (DongTg x in Kq.Dong)
                    if (x.Nhom) nhom = x.Ten;
                    else if (x.CongThuc.Length > 0) so.ThemBuoc(nhom, x.Ten, x.CongThuc, x.KyHieu, x.ThaySo, x.GiaTri, x.DonVi, x.CanCu).Muc = x.Muc;
                so.Buoc.AddRange(loi13);
                so.Bang.Add(Bang(Kq));
                so.GhiChu.Add("Chưa xét: gió, cửa ở phía đón gió, sprinkler làm nguội khói.");
                Kq.Hinh = HinhTg.Tao(Kq);
                so.ChuThichAnh = "Mặt cắt vẽ theo số đang tính.";
                return Kq;
            }
        }

        public static KqTg Tinh(int cach)
        {
            To t = new To(cach);
            t.Kq.So = new SoTinh();
            return cach == NFPA ? TinhNfpa(t) : TinhApSuat(t);
        }

        static string GcT0(To t, string ma)
        {
            return t.DoK(ma) + (Tim(t.Kq.Cach, ma).Nguon == NguonSo.MacDinh ? "QCVN 02 A.5, trạm Đồng Phú" : "QCVN 02:2022 Bảng A.5");
        }

        static string GcThoat(bool coNguoi) { return (coNguoi ? "Có: v ≤ " : "Không: bỏ giới hạn ") + V(So("v_max")) + " m/s, QCVN 06 D.14.5 a"; }

        static KqTg TinhApSuat(To t)
        {
            double k0 = So("do_k"), k = t.So("TGA_K"), cd = t.So("TGA_CD"), f = t.So("TGA_S"), h = t.So("TGA_H"), z1 = t.So("TGA_Z1"), t1 = t.So("TGA_T1"), t0 = t.So("TGA_T0");
            double[] c1 = t.Cua("TGA_CUA1"), c2 = t.Cua("TGA_CUA2");
            if (t1 <= t0) t.Sai("TGA_T1", "phải lớn hơn T0 = " + V(t0) + " °C");
            if (z1 - c1[2] / 2 < -1e-9) t.Sai("TGA_Z1", "mép dưới cửa dưới sàn; sát sàn z1 = " + V(c1[2] / 2) + " m");
            int qc = Hk.Chon(Ts(AP_SUAT), "TGA_QCACH");
            List<PhepKiem> kiemQ = new List<PhepKiem>();
            string gcQ = "";
            double q = !t.Dung ? double.NaN : qc == GO_SO ? t.So("TGA_Q") : KhoiYeuCau(t, qc, f, t1, kiemQ, out gcQ);

            ApSuatKq a = TinhThongGio.ApSuat(c1[0] * c1[1] * c1[2] * k, c2[0] * c2[1] * c2[2] * k, h, z1, t1 + k0, t0 + k0, cd);
            a.Q2yc = q / 3600; a.Q1yc = So("bu_ty_le") * a.Q2yc * a.Rho1 / a.Rho0;
            // lúc đáy lớp khói ở Y: khói chỉ đẩy trên đoạn Y tới z2, không khí chỉ vào phần cửa nằm dưới Y
            double y = a.Y = qc == HANH_LANG ? So("z_min") : t.So("TGA_Y"), hk = Math.Round(a.Z2 - y, 9);   // làm tròn: 2,5 − 2,9 + 0,4 của máy không ra đúng 0
            a.A1k = a.A1 * Math.Round(Math.Max(0, Math.Min(1, (y - z1 + c1[2] / 2) / c1[2])), 9);
            a.Q2k = hk > 0 && a.A1k > 0 ? TinhThongGio.ApSuat(a.A1k, a.A2, hk, y, a.T1, a.T0, cd).Q2 : 0;
            a.A2Can = TinhThongGio.A2Can(a.A1k, hk, a.T1, a.T0, cd, a.Q2yc * a.Rho1);
            if (t.Dung) { a.N1 = (int)c1[0]; a.Rong1 = c1[1]; a.Cao1 = c1[2]; a.N2 = (int)c2[0]; a.Rong2 = c2[1]; a.Cao2 = c2[2]; }
            t.Kq.A = a;

            const string EX = "bảng tính Excel người dùng giao";
            string kgm3 = "kg/m³", p = V(So("p")), g = V(So("g")), r = V(So("r")), h24 = ASH + ", công thức (24)", h38 = ASH + ", công thức (38)", vat = "phương trình trạng thái khí lý tưởng";
            t.Nhom("I", "Áp suất tại cửa bù khí và cửa thoát khói tự nhiên");
            t.HangSo("1", "Gia tốc trọng trường (g)", "g", "m/s²", EX);
            t.O("2", "TGA_T1", t.DoK("TGA_T1") + TC + "H.3");
            ThamSo oT1 = Tim(AP_SUAT, "TGA_T1");
            t.O("", "TGA_LOAI", oT1.Nguon == NguonSo.Nhap ? "T1 gõ tay; theo bảng là " + oT1.GiaTriMacDinh + " °C" : V(So(KHOA_T1[0])) + " °C; rắn " + V(So(KHOA_T1[1])) + " °C; lỏng, khí " + V(So(KHOA_T1[2])) + " °C");
            t.O("3", "TGA_T0", GcT0(t, "TGA_T0"));
            t.HangSo("4", "Hằng số không khí (R)", "r", "J/(kg·K)", EX);
            t.Tinh("5", "Khối lượng riêng không khí bên ngoài (ρ0)", a.Rho0, 3, kgm3, "ρ0 = P/(R·T0), P = " + p + " Pa", "ρ0 = P / (R·T0)", "P: áp suất khí quyển, Pa; T0: K", p + " / (" + r + "·" + V(a.T0) + ")", vat);
            t.Tinh("6", "Khối lượng riêng khói bên trong (ρ1)", a.Rho1, 3, kgm3, "ρ1 = P/(R·T1)", "ρ1 = P / (R·T1)", "T1: K", p + " / (" + r + "·" + V(a.T1) + ")", vat);
            t.Tinh("7", "Diện tích hữu hiệu cửa bù khí (A1)", a.A1, 2, "m²", "A1 = số cửa × rộng × cao × k", "A1 = n·rộng·cao·k", "n: số cửa; k: tỉ lệ diện tích hữu hiệu", V(c1[0]) + "·" + V(c1[1]) + "·" + V(c1[2]) + "·" + V(k), "quy ước của bảng Excel");
            t.O("", "TGA_CUA1", "");
            t.O("", "TGA_K", "quy ước bảng Excel, dùng cho cả hai cửa");
            bool coNguoi = Hk.Chon(Ts(AP_SUAT), "TGA_THOAT") == 0;
            t.O("", "TGA_THOAT", GcThoat(coNguoi));
            DongTg d = t.Tinh("8", "Diện tích hữu hiệu cửa thoát khói (A2)", a.A2, 2, "m²", "A2 = số cửa × rộng × cao × k", "A2 = n·rộng·cao·k", "n: số cửa; k: tỉ lệ diện tích hữu hiệu", V(c2[0]) + "·" + V(c2[1]) + "·" + V(c2[2]) + "·" + V(k), QC + "D.2 CHÚ THÍCH 4");
            t.Kiem(d, "Diện tích cửa thoát khói", "A2", a.A2, false, V(So("a2_ty_le") * 100) + " % F", So("a2_ty_le") * f, 2, "m²", false, false, QC + "D.2 CHÚ THÍCH 4", "");
            d = t.O("", "TGA_CUA2", "");
            t.Kiem(d, "Mép dưới cửa thoát khói", "mép dưới", a.Z2 - c2[2] / 2, false, "", So("cua_thoat_thap"), 2, "m", false, false, QC + "D.2 CHÚ THÍCH 4", "");
            t.O("", "TGA_S", Tim(AP_SUAT, "TGA_S").Nguon == NguonSo.BanVe ? "đo trên bản vẽ" : "");
            t.O("9", "TGA_H", Tim(AP_SUAT, "TGA_H").Nguon == NguonSo.Nhap && Tim(AP_SUAT, "TGA_Z1").Nguon == NguonSo.MacDinh ? "tính từ z1 = " + V(z1) + " m; đổi cửa thì đo lại" : "");
            t.Tinh("10", "Từ tâm cửa bù khí tới mặt phẳng cân bằng áp suất (H1)", a.H1, 2, "m", "H1 = H / (1 + (ρ0/ρ1)·(A1/A2)²)", "H1 = H / (1 + (ρ0/ρ1)·(A1/A2)²)", "khối lượng không khí vào bằng khối lượng khói ra",
                V(h) + " / (1 + (" + V(a.Rho0) + "/" + V(a.Rho1) + ")·(" + V(a.A1) + "/" + V(a.A2) + ")²)", "suy từ " + h24 + " và cân bằng khối lượng");
            t.Tinh("11", "Từ tâm cửa thoát khói tới mặt phẳng cân bằng áp suất (H2)", a.H2, 2, "m", "H2 = H − H1", "H2 = H − H1", "", V(h) + " − " + V(a.H1), "");
            d = t.O("12", "TGA_Z1", Tim(AP_SUAT, "TGA_Z1").Nguon == NguonSo.MacDinh ? "cửa sát sàn: nửa chiều cao cửa" : "");
            t.Kiem(d, "Dòng một chiều qua cửa bù khí", "mép trên cửa", z1 + c1[2] / 2, true, "z0", a.Z0, 2, "m", true, true, h38, "khí đi hai chiều qua cửa");
            d = t.Tinh("13", "Cao độ mặt phẳng cân bằng áp suất (z0)", a.Z0, 2, "m", "z1 + H1; không phải biên dưới lớp khói", "z0 = z1 + H1", "", V(z1) + " + " + V(a.H1), "");
            t.Kiem(d, "Cao độ mặt phẳng cân bằng", "z0", a.Z0, false, "", So("z_min"), 2, "m", false, false, EX + ": trên z0 khói bị đẩy ra qua khe cửa", "");
            d = t.Tinh("14", "Cao độ tâm cửa thoát khói (z2)", a.Z2, 2, "m", "z2 = z1 + H", "z2 = z1 + H", "", V(z1) + " + " + V(h), "");
            t.Kiem(d, "Dòng một chiều qua cửa thoát khói", "mép dưới cửa", a.Z2 - c2[2] / 2, false, "z0", a.Z0, 2, "m", true, true, h38, "khí đi hai chiều qua cửa");
            string roro = "(" + V(a.Rho0) + " − " + V(a.Rho1) + ")·" + g + "·";
            t.Tinh("15", "Áp suất tại cửa bù khí (P1)", a.P1, 2, "Pa", "dương: không khí từ ngoài vào", "P1 = (ρ0 − ρ1)·g·H1", "", roro + V(a.H1), h24);
            t.Tinh("16", "Áp suất tại cửa thoát khói (P2)", a.P2, 2, "Pa", "âm: khói từ trong ra", "P2 = −(ρ0 − ρ1)·g·H2", "", "−" + roro + V(a.H2), h24);
            t.Tinh("17", "Lưu lượng bù khí yêu cầu (Q1yc)", a.Q1yc, 2, "m³/s", V(So("bu_ty_le")) + "·Q2yc·ρ1/ρ0, TCVN 5687 G.7.1", "Q1yc = " + V(So("bu_ty_le")) + "·Q2yc·ρ1/ρ0", "ρ1/ρ0: đổi lượng khói (kg) ra thể tích không khí ngoài",
                V(So("bu_ty_le")) + "·" + V(a.Q2yc) + "·" + V(a.Rho1) + "/" + V(a.Rho0), TC + "G.7.1 (cho không gian có thể tích lớn)");
            d = t.Tinh("18", "Lưu lượng thoát khói yêu cầu (Q2yc)", a.Q2yc, 2, "m³/s", double.IsNaN(q) ? "" : "= " + V(q) + " m³/h" + gcQ, "Q2yc = Q / 3600", "Q: lưu lượng khói, m³/h", V(q) + " / 3600", qc == GO_SO ? "người dùng nhập" : TC + "phụ lục H");
            foreach (PhepKiem x in kiemQ) { t.Kq.So.Kiem.Add(x); if (x.Muc > MucDat.Dat) t.Ghi(d, x.Muc, (d.Muc == x.Muc ? "" : SoTinh.ChuMuc(x.Muc) + ": ") + "cần " + x.DieuKien + ", đang " + x.GiaTri); }
            t.O("", "TGA_QCACH", "");
            foreach (ThamSo o in Ts(AP_SUAT)) if (o.Nhom == N_Q && o.Ma != "TGA_QCACH" && Hien(o.Ma))
                {
                    d = t.O("", o.Ma, o.Ma == "TGA_Y" ? "đáy lớp khói, dùng ở dòng 23" : "");
                    if (o.Ma == "TGA_Y") t.Kiem(d, "Mép dưới lớp khói", "Y", y, false, "", So("z_min"), 2, "m", false, false, QC + "D.1.2, D.8", "");
                }
            d = t.Tinh("19", "Vận tốc không khí qua cửa bù khí (V1)", a.V1, 2, "m/s", "V1 = √(2·P1/ρ0); Q1tt/A1 = Cd·V1", "V1 = √(2·P1/ρ0)", "Cd·V1 = Q1tt/A1: vận tốc trung bình qua cửa, số đem so với giới hạn", "√(2·" + V(a.P1) + "/" + V(a.Rho0) + ")", "áp suất động p = ρ·V²/2");
            if (coNguoi) t.Kiem(d, "Vận tốc qua cửa bù khí", "Cd·V1", cd * a.V1, true, "", So("v_max"), 2, "m/s", false, false, QC + "D.14.5 a", "");
            t.Tinh("20", "Vận tốc khói qua cửa thoát khói (V2)", a.V2, 2, "m/s", "V2 = √(2·|P2|/ρ1)", "V2 = √(2·|P2|/ρ1)", "", "√(2·" + V(-a.P2) + "/" + V(a.Rho1) + ")", "áp suất động p = ρ·V²/2");
            d = t.Tinh("21", "Lưu lượng bù khí tính toán (Q1tt)", a.Q1, 2, "m³/s", "Q1tt = Cd·A1·V1" + (t.Dung ? " (" + SoVn.Viet(a.M, 2) + " kg/s)" : ""), "Q1tt = Cd·A1·V1; m = Q1tt·ρ0", "m: khối lượng không khí vào, kg/s", V(cd) + "·" + V(a.A1) + "·" + V(a.V1) + "; m = " + V(a.M) + " kg/s", h38);
            t.Kiem(d, "Lưu lượng bù khí", "Q1tt", a.Q1, false, "Q1yc", a.Q1yc, 2, "m³/s", false, false, TC + "G.7.1", "");
            t.O("", "TGA_CD", "ASHRAE 2021 chương 16; gõ 1 là bỏ hệ số");
            d = t.Tinh("22", "Lưu lượng thoát khói tính toán (Q2tt)", a.Q2, 2, "m³/s", "Q2tt = Cd·A2·V2" + (t.Dung ? " (" + SoVn.Viet(a.M2, 2) + " kg/s)" : ""), "Q2tt = Cd·A2·V2; m = Q2tt·ρ1", "m: khối lượng khói ra, bằng khối lượng không khí vào", V(cd) + "·" + V(a.A2) + "·" + V(a.V2) + "; m = " + V(a.M2) + " kg/s", h38);
            t.Kiem(d, "Lưu lượng thoát khói", "Q2tt", a.Q2, false, "Q2yc", a.Q2yc, 2, "m³/s", false, false, TC + "phụ lục H", "");
            double r1k = a.Rho0 / a.Rho1 * (a.A1k / a.A2) * (a.A1k / a.A2);
            d = t.Tinh("23", "Q2 khi đáy lớp khói ở Y (Q2k)", a.Q2k, 2, "m³/s", !t.Dung ? "" : a.A1k < a.A1 ? "Y = " + V(y) + " m; cửa bù khí chỉ tính phần dưới Y" : "chỉ kể đoạn khói từ Y = " + V(y) + " m lên z2",
                "Q2k = Cd·A2·√(2·(ρ0 − ρ1)·g·H2k/ρ1), H2k = (z2 − Y)·r/(1 + r), r = (ρ0/ρ1)·(A1k/A2)²", "Y: đáy lớp khói; A1k: phần A1 của cửa bù khí nằm dưới Y",
                a.Q2k > 0 ? "A1k = " + V(a.A1k) + "; r = (" + V(a.Rho0) + "/" + V(a.Rho1) + ")·(" + V(a.A1k) + "/" + V(a.A2) + ")² = " + V(r1k) + "; H2k = (" + V(a.Z2) + " − " + V(y) + ")·r/(1 + r) = " + V(hk * r1k / (1 + r1k))
                    + "; Q2k = " + V(cd) + "·" + V(a.A2) + "·√(2·" + roro + V(hk * r1k / (1 + r1k)) + "/" + V(a.Rho1) + ")" : hk > 0 ? "cửa bù khí không có phần nào dưới Y" : "z2 = " + V(a.Z2) + " ≤ Y = " + V(y),
                QC + "D.8, D.14.5 a; " + h24 + ", (38)");
            t.Kiem(d, "Lưu lượng thoát khói khi đáy lớp khói ở Y", "Q2k", a.Q2k, false, "Q2yc", a.Q2yc, 2, "m³/s", false, false, QC + "D.8, D.14.5 a; " + TC + "phụ lục H",
                !(hk > 0) ? "cửa thoát phải cao hơn đáy khói" : a.A1k == 0 ? "cửa bù khí phải nằm dưới đáy khói" : double.IsNaN(a.A2Can) ? "phải tăng cửa bù khí hoặc khoảng cách H" : "cần A2 ≥ " + SoVn.Viet(Math.Ceiling(a.A2Can * 100 - 1e-6) / 100, 2) + " m²");
            return t.Xong("");
        }

        /// Lưu lượng khói (m³/h) theo lõi phép tính 13; bước tính, phép kiểm của lõi chép sang tờ này.
        static double KhoiYeuCau(To t, int cachQ, double f, double t1, List<PhepKiem> kiem, out string ghiChu)
        {
            List<ThamSo> d = Ts(AP_SUAT);
            KqHk hk = new KqHk();
            VungHk v = new VungHk();
            v.A = f; v.Ts = ThamSoHk.TaoVung(t.Kq.Ten, f);
            Dat(v, "HK_VLOAI", cachQ == PHONG ? Hk.LOAI_VUNG[LOAI_HK[Hk.Chon(d, "TGA_LOAI")]] : Hk.Chu(d, "TGA_NHA"));
            Dat(v, "HK_VY", Hk.Chu(d, "TGA_Y")); Dat(v, "HK_VSPK", Hk.Chu(d, "TGA_SPK"));
            Dat(v, "HK_VB", Hk.Chu(d, "TGA_B")); Dat(v, "HK_VH", Hk.Chu(d, "TGA_HC")); Dat(v, "HK_VKD", Hk.Chu(d, "TGA_KD"));
            hk.Vung.Add(v);
            LuuLuongHk.Tinh(hk);
            ghiChu = cachQ == PHONG ? "; TCVN 5687 H.2" : "; TCVN 5687 H.1";
            if (hk.Loi.Count > 0) { t.Sai("TGA_QCACH", string.Join("; ", hk.Loi.ToArray())); return double.NaN; }
            double q = v.Q;
            foreach (BuocTinh b in hk.So.Buoc)
            {
                if (b.Nhom == "Lưu lượng quạt") continue;
                b.KyHieu = b.KyHieu.Replace(" vì hút bằng quạt", "");    // lõi 13 viết cho quạt
                t.Kq.So.Buoc.Add(b);
            }
            if (cachQ == PHONG && Hk.Chon(d, "TGA_SPK") == 1)
            {
                double ks = So("ks_tu_nhien");
                q = ks * v.Q;
                ghiChu += ", Ks = " + V(ks);
                t.Kq.So.ThemBuoc(hk.So.Buoc[0].Nhom, "Hút khói tự nhiên kết hợp sprinkler", "Q = L·Ks", "Ks: thay cho hệ số 1 ở bước trên", V(v.Q) + "·" + V(ks), V(q), "m³/h", TC + "phụ lục H, H.2 (hệ số Ks)");
            }
            kiem.AddRange(hk.So.Kiem.FindAll(delegate(PhepKiem x) { return !x.Ten.StartsWith("Mép dưới lớp khói"); })); // Y ≥ 2 m đã kiểm ở ô TGA_Y
            double tBang = So(KHOA_T1[cachQ == PHONG ? Hk.Chon(d, "TGA_LOAI") : 0]); // lõi 13 đổi kg ra m³ theo nhiệt độ này: khói nóng hơn nở nhiều hơn, Q2yc bị thiếu
            if (t1 > tBang)
                kiem.Add(new SoTinh().ThemKiem("Nhiệt độ khói theo H.3", "T1 ≤ " + V(tBang) + " °C", V(t1) + " °C", false, true, TC + "phụ lục H, H.3"));
            return q;
        }
        static void Dat(VungHk v, string ma, string giaTri) { Hk.Tim(v.Ts, ma).GiaTri = giaTri; }

        static KqTg TinhNfpa(To t)
        {
            double k0 = So("do_k"), h = t.So("TGB_H"), f = t.So("TGB_S"), af = t.So("TGB_AF"), qm = t.So("TGB_QM"), zs = t.So("TGB_ZS"), t0 = t.So("TGB_T0") + k0, ws = t.So("TGB_WS");
            double cdi = t.So("TGB_CDI"), cdv = t.So("TGB_CDV"), hv = t.So("TGB_HV"), s = t.So("TGB_KC"), r = t.So("TGB_R");
            double[] c1 = t.Cua("TGB_CUA1"), c2 = t.Cua("TGB_CUA2");
            if (af > f) t.Sai("TGB_AF", "lớn hơn diện tích sàn " + V(f) + " m²");
            if (ws < Math.Sqrt(af) - 1e-4) t.Sai("TGB_WS", "nhỏ hơn √Af = " + V(Math.Sqrt(af)) + " m, xem lại Ws, Af"); // kích thước ngang lớn nhất của hình có diện tích Af; 1e-4: gõ lại đúng số vừa in (4 số lẻ) thì nhận
            if (zs >= h) t.Sai("TGB_ZS", "phải thấp hơn nóc gió " + V(h) + " m");
            else if (hv >= h - zs - 1e-9) t.Sai("TGB_HV", "phải nhỏ hơn H − zs = " + V(h - zs) + " m");
            double cao1 = Math.Min(c1[2], zs), ai = c1[0] * c1[1] * cao1;
            NfpaKq b = TinhThongGio.Nfpa204(af, qm, h - hv, zs, t0, cdv, cdi, ai, ws); // Hình 5.4.2(b): H, d của tiêu chuẩn đo tới TÂM cửa thoát
            b.H = h;
            double toiDa = So("nf_av_max") * b.Dk * b.Dk, mot = c2[1] * c2[2], qMax = So("nf_q_max") * Math.Pow(zs, 2.5);
            b.AvCo = c2[0] * mot;
            b.HvNho = hv; b.Hv = h - hv; b.S = s; b.R = r;
            if (t.Dung) { b.N1 = (int)c1[0]; b.Rong1 = c1[1]; b.Cao1 = c1[2]; b.N2 = (int)c2[0]; b.Rong2 = c2[1]; b.Dai2 = c2[2]; }
            t.Kq.B = b;

            bool lua = b.L >= zs, dai = !double.IsNaN(ws);
            string g = V(So("g")), xc = V(So("nf_xc")), KHONG_AP = "NFPA 204 không áp dụng: ";
            t.Nhom("I", "Nhà một tầng, không sprinkler; đám cháy thiết kế");
            t.O("1", "TGB_H", "");
            t.O("2", "TGB_S", Tim(NFPA, "TGB_S").Nguon == NguonSo.BanVe ? "đo trên bản vẽ" : "");
            t.O("3", "TGB_AF", "");
            t.O("", "TGB_WS", Tim(NFPA, "TGB_WS").GiaTri.Length == 0 ? "trống: đám cháy gọn, không nhân khói" : "đám cháy dài, hẹp" + (t.Dung ? ", rộng Af/Ws = " + SoVn.VietGon(af / ws, 2) + " m" : ""));
            t.O("4", "TGB_QM", "NFPA 204 Bảng E.5.2(b)");
            string cQ = "Qmax = " + V(So("nf_q_max")) + "·zs^2,5";
            DongTg d = t.Tinh("5", "Tổng nhiệt lượng đám cháy (Q)", b.Q, 0, "kW", "Q = Af·q″; " + cQ, "Q = Af·q″", "", V(af) + "·" + V(qm), NF + "8.2.5");
            t.Kiem(d, "Nhiệt lượng đám cháy", "Q", b.Q, true, "Qmax", qMax, 0, "kW", false, false, NF + "1.3.5: " + cQ, KHONG_AP + "nâng zs, bớt cháy");
            t.Tinh("6", "Đường kính đám cháy (D)", b.D, 2, "m", "D = √(4·Af/π)", "D = √(4·Af/π)", "", "√(4·" + V(af) + "/π)", NF + "8.2.4");
            t.Tinh("7", "Nhiệt lượng đối lưu (Qc)", b.Qc, 0, "kW", "Qc = " + xc + "·Q", "Qc = " + xc + "·Q", "", xc + "·" + V(b.Q), NF + "9.2.3.6");
            d = t.O("8", "TGB_ZS", "");
            t.Kiem(d, "Đáy lớp khói", "zs", zs, false, "", So("z_min"), 2, "m", false, false, QC + "D.1.2, D.8", "");
            string w4 = V(So("nf_ws")) + "·Ws";
            if (dai) t.Tinh("", "Hệ số nhân khói do cạnh dài (kdh)", b.Kdh, 2, "", "kdh = (" + w4 + "/zs)^(2/3), không dưới 1", "zs < " + w4 + ": kdh = (" + w4 + "/zs)^(2/3); zs ≥ " + w4 + ": kdh = 1", "Ws: cạnh dài nhất của đám cháy, m; zs: m",
                b.Kdh > 1 ? "(" + V(So("nf_ws")) + "·" + V(ws) + "/" + V(zs) + ")^(2/3)" : V(zs) + " ≥ " + V(So("nf_ws")) + "·" + V(ws), NF + "9.2.3.4, 9.2.3.5");
            t.Tinh("9", "Độ dày lớp khói tới tâm cửa thoát (d)", b.Dk, 2, "m", "d = H − hv − zs", "d = H − hv − zs", "", V(h) + " − " + V(hv) + " − " + V(zs), NF + "3.3.6, Hình 5.4.2(b)");
            t.Nhom("II", "Nhiệt độ và lưu lượng khói");
            t.O("10", "TGB_T0", GcT0(t, "TGB_T0"));
            t.Tinh("11", "Khối lượng riêng không khí bên ngoài (ρ0)", b.Rho0, 3, "kg/m³", "ρ0 = P/(R·T0), P = " + V(So("p")) + " Pa", "ρ0 = P / (R·T0)", "P: áp suất khí quyển, Pa; T0: K", V(So("p")) + " / (" + V(So("r")) + "·" + V(t0) + ")", "phương trình trạng thái khí lý tưởng");
            t.HangSo("12", "Nhiệt dung riêng của khói (cp)", "nf_cp", "kJ/(kg·K)", NF + "9.2.4.3, D.6").GhiChu = "NFPA 204 mục 9.2.4.3, D.6";
            t.HangSo("13", "Tỉ lệ nhiệt đối lưu giữ trong lớp khói (K)", "nf_k", "", NF + "9.2.4.4").GhiChu = "NFPA 204 mục 9.2.4.4";
            string cL = "L = " + V(So("nf_l_q")) + "·Q^0,4 − " + V(So("nf_l_d")) + "·D", cZ = "zv = " + V(So("nf_zv_q")) + "·Q^0,4 − " + V(So("nf_zv_d")) + "·D";
            t.Tinh("14", "Chiều cao ngọn lửa (L)", b.L, 2, "m", cL, cL, "Q: kW; D: m", V(So("nf_l_q")) + "·" + V(b.Q) + "^0,4 − " + V(So("nf_l_d")) + "·" + V(b.D), NF + "9.2.3.1");
            t.Tinh("15", "Gốc ảo của cột khói (zv)", b.Zv, 2, "m", cZ, cZ, "Q: kW; D: m", V(So("nf_zv_q")) + "·" + V(b.Q) + "^0,4 − " + V(So("nf_zv_d")) + "·" + V(b.D), NF + "9.2.3.2");
            string kdh = dai ? "kdh·" : "", soKdh = dai ? V(b.Kdh) + "·" : "", m0 = V(So("nf_mp_lua")), m1 = V(So("nf_mp_1")), m2 = V(So("nf_mp_2"));
            t.Tinh("16", "Khối lượng khói vào lớp khói (mp)", b.Mp, 2, "kg/s", !t.Dung ? "" : lua ? "L ≥ zs: mp = " + kdh + m0 + "·Qc·zs/L" : dai ? "L < zs: cột khói trên ngọn lửa, nhân kdh" : "L < zs: cột khói phía trên ngọn lửa",
                lua ? "L ≥ zs: mp = " + kdh + m0 + "·Qc·zs/L" : "L < zs: mp = " + kdh + m1 + "·Qc^(1/3)·(zs − zv)^(5/3)·[1 + " + m2 + "·Qc^(2/3)·(zs − zv)^(−5/3)]", "Qc: kW; zs, zv, L: m",
                soKdh + (lua ? m0 + "·" + V(b.Qc) + "·" + V(zs) + "/" + V(b.L) : m1 + "·" + V(b.Qc) + "^(1/3)·" + V(zs - b.Zv) + "^(5/3)·[1 + " + m2 + "·" + V(b.Qc) + "^(2/3)·" + V(zs - b.Zv) + "^(−5/3)]"), NF + (lua ? "9.2.3.7" : "9.2.3.6") + (dai ? ", 9.2.3.5" : ""));
            d = t.Tinh("17", "Nhiệt độ lớp khói (T)", b.T - k0, 0, "°C", (t.Dung ? "= " + SoVn.Viet(b.T, 0) + " K; " : "") + "T = T0 + K·Qc/(cp·mp)", "T = T0 + K·Qc/(cp·mp)", "T, T0: K", V(t0) + " + " + V(So("nf_k")) + "·" + V(b.Qc) + "/(" + V(So("nf_cp")) + "·" + V(b.Mp) + ") = " + V(b.T) + " K", NF + "9.2.4.3");
            t.Kiem(d, "Nhiệt độ lớp khói", "T", b.T - k0, true, "", So("nf_t_max"), 0, "°C", false, false, NF + "1.3.4, A.1.3.4", KHONG_AP + "nâng zs, bớt cháy");
            d = t.Tinh("18", "Chênh nhiệt độ khói và không khí ngoài (ΔT)", b.DeltaT, 0, "K", "ΔT = T − T0", "ΔT = T − T0", "", V(b.T) + " − " + V(t0), NF + "A.4.4.3");
            t.Kiem(d, "Chênh nhiệt độ", "ΔT", b.DeltaT, false, "", So("nf_dt"), 0, "K", true, false, NF + "A.10.1.1, A.4.4.3", "khói nguội, khó tự thoát");
            t.Nhom("III", "Cửa bù khí và cửa thoát khói trên mái");
            t.Tinh("19", "Diện tích cửa bù khí (Ai)", b.Ai, 2, "m²", t.Dung && cao1 < c1[2] ? "chỉ tính cao " + V(cao1) + " m, tới đáy lớp khói" : "Ai = số cửa × rộng × cao", "Ai = n·rộng·min(cao, zs)", "phần cửa nằm dưới đáy lớp khói", V(c1[0]) + "·" + V(c1[1]) + "·" + V(cao1), QC + "D.14.5 a");
            t.O("", "TGB_CUA1", "");
            t.O("", "TGB_CDI", "NFPA 204 Bảng 9.2.4.2");
            bool coNguoi = Hk.Chon(Ts(NFPA), "TGB_THOAT") == 0;
            t.O("", "TGB_THOAT", GcThoat(coNguoi));
            d = t.Tinh("20", "Vận tốc không khí qua cửa bù khí (v)", b.V, 2, "m/s", "v = mp/(ρ0·Ai)", "v = mp / (ρ0·Ai)", "không khí vào bằng khối lượng khói ra", V(b.Mp) + " / (" + V(b.Rho0) + "·" + V(b.Ai) + ")", QC + "D.14.5 a");
            if (coNguoi) t.Kiem(d, "Vận tốc qua cửa bù khí", "v", b.V, true, "", So("v_max"), 2, "m/s", false, false, QC + "D.14.5 a", "");
            t.Tinh("21", "Diện tích khí động cần của cửa thoát khói (Ava)", b.Ava, 2, "m²", "Ava = mp/√(2·ρ0²·g·d·T0·ΔT/T²)", "Ava = mp / √(2·ρ0²·g·d·T0·ΔT/T²)", "mp: kg/s; T, T0: K; d: m",
                V(b.Mp) + " / √(2·" + V(b.Rho0) + "²·" + g + "·" + V(b.Dk) + "·" + V(t0) + "·" + V(b.DeltaT) + "/" + V(b.T) + "²)", NF + "9.2.4.1, D.7");
            d = t.Tinh("22", "Hệ số hiệu chỉnh do cửa bù khí (M)", b.M, 3, "", "M = 1/√(1 − x)" + (t.Dung ? ", x = " + SoVn.Viet(b.X, 3) : ""), "M = 1/√(1 − x), x = (Ava/(Cdi·Ai))²·T0/T", "suy từ công thức 9.2.4.1 khi khói ra bằng khói vào: mv = mp",
                "x = (" + V(b.Ava) + "/(" + V(cdi) + "·" + V(b.Ai) + "))²·" + V(t0) + "/" + V(b.T) + " = " + V(b.X), NF + "9.2.4.1, 9.2.5.3");
            if (t.Dung && double.IsNaN(b.M))
            {
                d.GhiChu = "tăng cửa thoát khói cũng không đủ";
                t.Kq.So.ThemKiem("Diện tích cửa bù khí", "x < 1", V(b.X), false, false, NF + "9.2.4.1, 9.2.5.3").GhiChu = "Cửa bù khí quá nhỏ, tăng cửa thoát khói cũng không đủ.";
                t.Ghi(d, MucDat.KhongDat, "KHÔNG ĐẠT: cửa bù khí quá nhỏ");
            }
            t.Tinh("23", "Diện tích cửa thoát khói cần (Av cần)", b.AvCan, 2, "m²", "Av cần = M·Ava/Cdv", "Av cần = M·Ava / Cdv", "", double.IsNaN(b.M) ? "không có M" : V(b.M) + "·" + V(b.Ava) + " / " + V(cdv), NF + "9.2.4.1, 9.2.5.3");
            t.O("", "TGB_CDV", "NFPA 204 Bảng 9.2.4.2");
            d = t.Tinh("24", "Diện tích cửa thoát khói có (Av có)", b.AvCo, 2, "m²", "Av có = số cửa × rộng × dài", "Av có = n·rộng·dài", "n: số cửa trong khu vực đang tính", V(c2[0]) + "·" + V(c2[1]) + "·" + V(c2[2]), NF + "9.2.5.1");
            if (!double.IsNaN(b.AvCan)) t.Kiem(d, "Diện tích cửa thoát khói", "Av có", b.AvCo, false, "Av cần", b.AvCan, 2, "m²", false, false, NF + "9.2.5.1, 9.2.5.3", "");
            d = t.O("", "TGB_CUA2", "");
            t.Kiem(d, "Diện tích một cửa thoát khói", "1 cửa", mot, true, V(So("nf_av_max")) + "d²", toiDa, 2, "m²", false, false, NF + "5.4.1.1, 5.4.1.2", "chia nhỏ cửa, tăng số cửa"); // diện tích ≤ 2d² mà dài > 2 lần rộng thì rộng < d: 5.4.1.2 tự thoả
            t.O("25", "TGB_HV", "");
            t.Tinh("26", "Từ sàn tới tâm cửa thoát khói (Hv)", b.Hv, 2, "m", "Hv = H − hv", "Hv = H − hv", "NFPA 204 ký hiệu là H", V(h) + " − " + V(hv), NF + "5.4.2, Hình 5.4.2(b)");
            d = t.O("27", "TGB_KC", c2[0] == 1 ? "chỉ một cửa: không kiểm" : "");
            if (c2[0] > 1) t.Kiem(d, "Khoảng cách hai cửa thoát khói", "S", s, true, V(So("nf_s")) + "Hv", So("nf_s") * b.Hv, 2, "m", false, false, NF + "5.4.2", "");
            d = t.O("28", "TGB_R", "");
            t.Kiem(d, "Từ điểm tường xa nhất tới tâm cửa thoát gần nhất", "r", r, true, V(So("nf_r")) + "Hv", So("nf_r") * b.Hv, 2, "m", false, false, NF + "5.4.3", "");
            List<string> gc = t.Kq.So.GhiChu;
            gc.Add("Phải kiểm riêng theo NFPA 204-2021: rèm chặn khói hoặc tường bao phải hạ tới đáy lớp khói hoặc thấp hơn (mục 9.2.2.2), sâu ít nhất 20 % Hv (mục 7.3.1). Khu vực giữa các rèm dài và rộng không quá 8Hv (mục 7.4.1). Rèm sâu dưới 30 % Hv thì các rèm cách nhau ít nhất 1Hv (mục 7.4.2).");
            gc.Add("Mỗi khu vực giữa các rèm, tường bao một tờ tính, chỉ đếm cửa thoát trong khu vực đó (mục 9.1.4, 9.2.5.1).");
            gc.Add("Lối đi quanh khối hàng cháy rộng ít nhất " + V(So("nf_lan")) + "·√Q = " + SoVn.Viet(So("nf_lan") * Math.Sqrt(b.Q), 2) + " m thì lửa mới không lan sang khối bên (mục 8.2.3). Hẹp hơn thì Af phải gồm cả khối bên cạnh, Ws (nếu có gõ) đo lại theo cả cụm.");
            gc.Add("Không khí vào tới cột khói không quá 1 m/s (mục 6.6.3). Đường dẫn khí từ cửa bù khí tới khu vực đó có diện tích ít nhất 3 lần cửa (mục 6.7). Phải xét lúc phát hiện cháy và mở cửa (mục 9.2.5.4).");
            return t.Xong(LUU_Y_NFPA);
        }

        // ----- xuất -----
        /// Bảng nộp trên bản vẽ và trong thuyết minh, dựng từ kq.Dong.
        public static BangKq Bang(KqTg kq)
        {
            BangKq b = new BangKq();
            b.Ten = "THÔNG GIÓ TỰ NHIÊN, " + CACH[kq.Cach].ToUpper() + ". Cụ thể: " + kq.Ten;
            b.Cot = new string[] { "TT", "Thông số", "Giá trị", "Đơn vị", "Ghi chú" };
            foreach (DongTg d in kq.Dong)
                if (d.Nhom) b.Them(d.Muc, d.Tt, d.Ten);
                else b.Them(d.Muc, d.Tt, (d.Con ? "- " : "") + d.Ten, d.GiaTri, d.DonVi, d.GhiChu + (d.GhiChu.Length > 0 && d.Cau.Length > 0 ? "\n" : "") + d.Cau);
            return b;
        }

        /// Ghi HTML, trả đường dẫn. Cần kq.Loi rỗng.
        public static string GhiThuyetMinh(KqTg kq)
        {
            if (kq.Loi.Count > 0) throw new InvalidOperationException(string.Join(" ", kq.Loi.ToArray()));
            if (kq.Hinh != null && kq.Hinh.Net.Count > 0) kq.So.AnhPng = VeGdi.Png(kq.Hinh, 1000, 420);
            string md = TimDuLieu.DocChu(TimDuLieu.FileTriThuc(TRI_THUC));
            return ThuyetMinhHtml.Ghi(kq.So, md == null ? null : MdHtml.LayMuc(md, 9), ThuMucKq, kq.Cach == NFPA ? "THONG_GIO_NFPA_204" : "THONG_GIO_AP_SUAT");
        }

        /// Một dòng JSON cho dòng lệnh và ca thử; dùng được cả khi có lỗi.
        public static string KqJson(KqTg kq)
        {
            Dictionary<string, object> o = new Dictionary<string, object>();
            o["cach"] = CACH[kq.Cach]; o["ten"] = kq.Ten; o["ket_luan"] = kq.Loi.Count > 0 ? null : kq.KetLuan.ToString();
            object nguon = (object)kq.A ?? kq.B;
            if (nguon != null)                                          // khoá = tên trường của ApSuatKq, NfpaKq
                foreach (System.Reflection.FieldInfo f in nguon.GetType().GetFields())
                {
                    double x = Convert.ToDouble(f.GetValue(nguon));
                    o[f.Name] = double.IsNaN(x) ? null : (object)Math.Round(x, 6);
                }
            o["loi"] = kq.Loi;
            return DocJson.Viet(o);
        }
    }
}
