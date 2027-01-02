using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThuyLuc
{
    /// Một tuyến ra khỏi ống góp đẩy: BaoDong = qua cụm van báo động (sprinkler), không thì chỉ qua van cổng giám sát (họng, ngoài nhà).
    /// Nut: các chỗ nước vào mạng mà tuyến cấp tới; sơ đồ không gian lấy DN đường về bơm theo đó.
    /// MotChieu = van giám sát + van một chiều (trục không mang van báo động của sơ đồ phân tầng); Y = cao độ tuyến trên hình, ghi khi vẽ.
    /// Truc = tuyến lên trục cấp của mạng trong nhà (không phải mạch họng riêng, ngoài nhà).
    public class RaBom { public string Ten = ""; public int Dn; public double Y; public bool BaoDong, MotChieu, Truc, TuChon; public List<int> Nut = new List<int>(); }

    /// Số liệu ghi trên sơ đồ nguyên lý cụm bơm. DN = 0: không ống nào của Bảng B.2 đạt vận tốc ⇒ ghi "DN?".
    public class SoLieuBom
    {
        /// Cỡ máy tự chọn theo vận tốc, ĐỀ XUẤT theo tờ mẫu, không phải quy chuẩn (TCVN 7336:2021 B.1.9 chỉ chặn trên 10 m/s): ống đẩy, ống góp, đường thử bơm 5 m/s (50 l/s ra DN125, 16,5 l/s ra DN65–80);
        /// ống họng tiếp nước 7,5 m/s (65 và 50 l/s ra DN100, 16,5 l/s ra DN80: đúng 3/3 tờ biết lưu lượng); ống cấp bể 2 m/s (1/2 tờ có tính).
        public const double V_DAY = 5, V_TIEP = 7.5, V_CAP_BE = 2;
        public const int DN_MOI = 25, DN_AN_TOAN = 50, BINH_LIT = 100;      // trị số thường dùng ở tờ mẫu, không có số tính
        const int DN_BU_MIN = 50, DN_THU_MIN = 50, DN_CAP_MIN = 40, DN_BINH = 50; // không khai thì cỡ nhỏ nhất gặp ở tờ mẫu (bù áp DN50: 6/9)
        const double KG_KWH = 0.228, KG_LIT = 0.85;                         // dầu diesel: công thức của tờ mẫu, kW × 0,228 / 0,85 × giờ
        const int DN_NGOAI_MIN = 100; // QCVN 10:2025/BCA H.1.4.5 (qcvn10-2025-phu-luc-h.md:119): khu dân cư, cơ sở sản xuất "không được nhỏ hơn 100 mm"
        public BomChon Bom;
        public int DnHut, DnDay, DnGop, DnBu;
        public int DnTiep, DnThu, DnCapBe, DnBinh;    // họng tiếp nước và lấy nước, đường thử bơm về bể, cấp nước vào bể (cả nhánh van phao), bình tích áp; 0 = chưa biết
        public bool BeNgang;                          // mực nước thấp nhất cao hơn trục bơm: ống hút ra ngang thành bể, không rọ hút, không mồi (TCVN 4513:1988 7.13)
        public double GioPhucHoi, QCapBe;             // giờ phục hồi bể cho phép (QCVN 10:2025/BCA H.1.3.4); lưu lượng ống cấp bể ở V_CAP_BE, m³/h
        public double GioDau, KwDiesel, LitDau;       // bồn dầu: giờ chạy (đề xuất), kW động cơ, lít; NaN = chưa chọn máy
        public bool CoBu { get { return Bom.CoBu; } } // có bơm bù áp, bình tích áp
        public int SoBom { get { return CoBu ? 3 : 2; } }
        public bool HutTuChon, DayTuChon, TiepTuChon, ThuTuChon, CapTuChon;             // DN không có ở bảng "Về bơm": máy chọn, lệnh vẽ báo ở cảnh báo, không ghi lên hình
        public List<RaBom> Ra = new List<RaBom>();

        public static SoLieuBom Tu(MangOng m, KetQuaMang kq, DauVaoMang dv)
        {
            SoLieuBom s = new SoLieuBom();
            s.Bom = TrinhBayTl.ChonBom(kq, dv);
            HongTl hg = dv.Hong;
            if (!kq.ChiHong && m.NutNguon >= 0)
            {
                List<int> nguon = new List<int>(); nguon.Add(m.NutNguon);
                foreach (DoanMang d in m.Doan)
                    if (d.Khoa == MangOng.KHOA_NGUON_AO && (d.Tu == m.NutNguon || d.Toi == m.NutNguon)) nguon.Add(d.Khac(m.NutNguon));
                while (nguon.Count < dv.SoTruc) nguon.Add(m.NutNguon); // khai 2 trục mà mạng một nguồn: hai trục cùng DN
                for (int i = 0; i < nguon.Count; i++)
                {
                    s.ThemRa("Ra hệ thống sprinkler" + (hg != null && !hg.Rieng ? " + họng nước" : "") + (nguon.Count > 1 ? " (trục " + (i + 1) + ")" : ""),
                        DnSat(m, nguon[i], false), kq.QNguon / nguon.Count, true, dv);
                    s.Ra[i].Nut.Add(nguon[i]); s.Ra[i].Truc = true;
                }
            }
            if (kq.ChiHong || (hg != null && hg.Rieng))
            {
                int dn = 0;
                foreach (int n in m.NutNguonHong) dn = Math.Max(dn, DnSat(m, n, true));
                if (dn == 0 && kq.ChiHong) dn = DnSat(m, m.NutNguon, true);
                s.ThemRa("Ra họng nước chữa cháy trong nhà", dn, kq.QVT, false, dv);
                s.Ra[s.Ra.Count - 1].Nut.AddRange(m.NutNguonHong.FindAll(n => DnSat(m, n, true) == dn));
                // chưa biết cỡ: cùng vận tốc ống đẩy, không nhỏ hơn van họng (QCVN 10:2025/BCA H.2.7 chú thích 2: DN50, DN65), ĐỀ XUẤT
                if (s.Ra[s.Ra.Count - 1].TuChon) s.Ra[s.Ra.Count - 1].Dn = KhongDuoi(hg != null ? hg.Dn : 50, DnNho(kq.QVT, V_DAY, dv));
                if (kq.ChiHong) { s.Ra[s.Ra.Count - 1].Nut.Add(m.NutNguon); s.Ra[s.Ra.Count - 1].Truc = true; }
            }
            if (dv.QNgoai > 0)
            {
                s.ThemRa("Ra hệ thống chữa cháy ngoài nhà", 0, dv.QNgoai, false, dv);
                RaBom r = s.Ra[s.Ra.Count - 1];
                if (r.Dn > 0) r.Dn = Math.Max(r.Dn, DN_NGOAI_MIN);
            }

            int gopMin = int.MaxValue, nhanh = 0, raMax = 0;
            foreach (DoanVeBom v in dv.VeBom)
                if (v.Hut) s.DnHut = Math.Max(s.DnHut, v.Dn);
                else if (v.CaQ) { s.DnGop = Math.Max(s.DnGop, v.Dn); gopMin = Math.Min(gopMin, v.Dn); }
                else nhanh = Math.Max(nhanh, v.Dn);
            if (nhanh == 0 && dv.SoTruc == 1) { DoanVeBom v = dv.VeBom.Find(x => !x.Hut); if (v != null) nhanh = v.Dn; } // một trục chỉ khai ống "cả Q": dòng đầu là ống sát nguồn
            // ống về bơm không "cả Q" là ống của từng trục sprinkler; hệ chỉ có họng thì là ống của tuyến họng. Khai một trục mà mạng nhiều chỗ vào: ống đó là ống chung, không của riêng trục nào
            if (nhanh > 0 && (dv.SoTruc == 2 || s.Ra.FindAll(t => t.BaoDong).Count < 2))
                foreach (RaBom t in s.Ra) if ((t.BaoDong || kq.ChiHong && t == s.Ra[0])) { t.Dn = nhanh; t.TuChon = false; }
            foreach (RaBom t in s.Ra) raMax = Math.Max(raMax, t.Dn);
            s.HutTuChon = s.DnHut == 0;
            if (s.HutTuChon) s.DnHut = DnNho(s.Bom.Q, TriSoTl.V_HUT, dv);
            if (s.DnGop > 0) s.DnDay = gopMin;
            else if (nhanh > 0 && dv.SoTruc == 1) s.DnDay = s.DnGop = nhanh; // một trục: ống về bơm mang cả Q như ống góp
            else
            {
                s.DayTuChon = true;
                s.DnDay = DnNho(s.Bom.Q, V_DAY, dv);
                if (s.DnDay > 0) s.DnDay = Math.Max(s.DnDay, raMax); // quy ước plugin: ống đẩy, ống góp không nhỏ hơn ống ra trục
                s.DnGop = s.DnDay;
            }
            s.HutKhongNhoHonDay();
            s.DnBu = s.CoBu ? KhongDuoi(DN_BU_MIN, DnNho(s.Bom.QBu, TriSoTl.V_HUT, dv)) : 0; // quy ước plugin: ống đẩy bơm bù áp cùng DN ống hút
            s.DnBinh = s.CoBu ? DN_BINH : 0;
            s.TiepTuChon = dv.DnTiep <= 0; s.ThuTuChon = dv.DnThu <= 0; s.CapTuChon = dv.DnCapBe <= 0;
            s.DnTiep = s.TiepTuChon ? KhongDuoi((int)Bang7336.Nguong("dn_tiep_min"), DnNho(s.Bom.Q, V_TIEP, dv)) : dv.DnTiep;
            s.DnThu = s.ThuTuChon ? KhongDuoi(DN_THU_MIN, DnNho(s.Bom.Q, V_DAY, dv)) : dv.DnThu;
            s.BeNgang = dv.ChoBe == "ngang" || dv.ChoBe != "duoi" && dv.ZNuoc > dv.ZBom + 1e-9;
            s.GioPhucHoi = double.IsNaN(dv.GioPhucHoi) ? Bang7336.Nguong("gio_phuc_hoi_abc") : dv.GioPhucHoi;
            s.DnCapBe = dv.DnCapBe;
            if (s.Bom.VBe > 0)
            {
                if (s.CapTuChon) s.DnCapBe = KhongDuoi(DN_CAP_MIN, DnNho(s.Bom.VBe / s.GioPhucHoi / 3.6, V_CAP_BE, dv));
                HangB2 o = s.DnCapBe > 0 ? Ong(s.DnCapBe, dv) : null; if (o != null) s.QCapBe = V_CAP_BE * Math.PI * o.DTrong() * o.DTrong() / 4 * 3600 / 1e6; // đường kính TRONG
            }
            s.GioDau = dv.GioDau; s.KwDiesel = s.Bom.DuPhongDien ? double.NaN : dv.KwDiesel; s.LitDau = s.KwDiesel * KG_KWH / KG_LIT * s.GioDau;
            if (dv.ViTriBdk == "nguon") foreach (RaBom t in s.Ra) t.BaoDong = false; // van báo động ở chỗ nước vào mạng (sơ đồ không gian vẽ), trạm bơm chỉ có van cổng giám sát
            return s;
        }

        /// Áp bơm quá 0,4 MPa (40 m.c.n) thì tủ phải có van giảm áp: TCVN 7336:2021 5.2.23 (tcvn-7336-2021-thuy-luc.md:360).
        public static bool CanGiamAp(double h) { return h > 40; }

        /// Ống hút máy tự chọn không nhỏ hơn ống đẩy (trục cấp lớn kéo ống đẩy lớn theo).
        public void HutKhongNhoHonDay() { if (HutTuChon && DnHut > 0) DnHut = Math.Max(DnHut, DnDay); }

        static int KhongDuoi(int min, int dn) { return dn > 0 ? Math.Max(min, dn) : 0; }

        /// Điều phải báo cùng sơ đồ bơm: số nào là đề xuất, số nào chưa tính, chỗ trái quy chuẩn.
        public List<string> Nhac(bool coDauPhun)
        {
            List<string> d = new List<string>();
            List<string> tu = new List<string>(); string vd = " theo " + SoVn.VietGon(V_DAY, 1) + " m/s", vc = SoVn.VietGon(V_CAP_BE, 1) + " m/s", gio = SoVn.VietGon(GioPhucHoi, 0) + " giờ";
            if (ThuTuChon) tu.Add("đường thử bơm DN" + DnThu + vd);
            if (DayTuChon) tu.Add("ống đẩy và góp DN" + DnDay + vd + " (không nhỏ hơn trục cấp)");
            if (TiepTuChon) tu.Add("họng tiếp nước DN" + DnTiep + " theo " + SoVn.VietGon(V_TIEP, 1) + " m/s");
            if (QCapBe > 0) tu.Add(CapTuChon ? "cấp bể DN" + DnCapBe + " theo " + vc + ", phục hồi " + gio : "giờ phục hồi bể qua ống DN" + DnCapBe + " tính ở " + vc);
            d.Add("Trạm " + SoBom + " bơm. " + (tu.Count > 0 ? "Vận tốc chọn cỡ là đề xuất theo tờ mẫu: " + string.Join("; ", tu.ToArray()) + ". " : "") + "Trị số thường dùng, chưa tính: van an toàn DN" + DN_AN_TOAN + (BeNgang ? "" : ", mồi nước DN" + DN_MOI) + (CoBu ? ", bình tích áp " + BINH_LIT + " L" : "") + ".");
            if (!TiepTuChon && DnTiep < Bang7336.Nguong("dn_tiep_min")) d.Add("Ống họng tiếp nước khai DN" + DnTiep + ", TCVN 7336:2021 5.8.11 đòi từ DN" + SoVn.VietGon(Bang7336.Nguong("dn_tiep_min"), 0) + " trở lên.");
            if (!CapTuChon && QCapBe > 0 && Bom.VBe / QCapBe > GioPhucHoi) d.Add("Ống cấp bể khai DN" + DnCapBe + " cần " + SoVn.VietGon(Math.Ceiling(10 * Bom.VBe / QCapBe) / 10, 1) + " giờ mới đầy bể ở " + vc + ", quá " + gio + " của QCVN 10:2025/BCA H.1.3.4.");
            if (Bom.VBe > Bang7336.Nguong("be_mot_max")) d.Add("Bể " + SoVn.VietGon(Bom.VBe, 2) + " m³ quá " + SoVn.VietGon(Bang7336.Nguong("be_mot_max"), 0) + " m³: phải chia ít nhất 2 bể, mỗi bể 50 % lượng nước (TCVN 7336:2021 5.7.13), sơ đồ đang vẽ một bể.");
            if (Bom.VBe <= 0) d.Add("Chưa có thể tích bể: " + (CapTuChon ? "cỡ ống cấp bể ghi DN?, " : "") + "không có bảng phục hồi bể.");
            else if (DnCapBe == 0) d.Add("Không ống nào của Bảng B.2 cấp đủ bể trong " + SoVn.VietGon(GioPhucHoi, 0) + " giờ: cỡ ống cấp bể ghi DN?.");
            if (!Bom.DuPhongDien) d.Add("Bồn dầu bơm diesel tính " + SoVn.VietGon(GioDau, 1) + " giờ chạy là đề xuất (7/9 công trình mẫu ghi 3 giờ), quy chuẩn trong kho không nói số giờ" + (double.IsNaN(LitDau) ? "; khai công suất động cơ thì ghi được số lít"
                : LitDau > Bang7336.Nguong("bon_dau_max") ? "; " + SoVn.VietGon(LitDau, 0) + " lít VƯỢT " + SoVn.VietGon(Bang7336.Nguong("bon_dau_max"), 0) + " lít của TCVN 7336:2021 5.8.18" : "") + ".");
            if (coDauPhun && !CoBu) d.Add("Hệ có đầu phun mà khai không bơm bù áp: TCVN 7336:2021 5.7.4 đòi thiết bị cấp nước tự động (bình tích áp, bơm bù áp kèm bình).");
            return d;
        }

        void ThemRa(string ten, int dn, double q, bool baoDong, DauVaoMang dv)
        {
            RaBom r = new RaBom();
            r.Ten = ten; r.BaoDong = baoDong; r.TuChon = dn <= 0; r.Dn = dn > 0 ? dn : DnNho(q, TriSoTl.V_MAX, dv);
            Ra.Add(r);
        }

        /// DN lớn nhất của ống chạm nút, bỏ cạnh ảo; hong = false: bỏ cả nhánh xuống tủ.
        internal static int DnSat(MangOng m, int nut, bool hong)
        {
            int dn = 0;
            foreach (DoanMang d in m.Doan)
                if ((d.Tu == nut || d.Toi == nut) && d.Khoa != MangOng.KHOA_NGUON_AO && (hong || !d.NhanhHong)) dn = Math.Max(dn, d.Dn);
            return dn;
        }

        /// DN nhỏ nhất của Bảng B.2 có v = 4Q/(πd²) ≤ vMax (TCVN 7336:2021 B.1.9); 0 = không có.
        public static int DnNho(double q, double vMax, DauVaoMang dv)
        {
            SortedDictionary<int, bool> ds = new SortedDictionary<int, bool>();
            foreach (HangB2 r in Bang7336.CacHangB2("", 0)) ds[r.Dn] = true;
            foreach (int dn in ds.Keys)
            {
                if (dn == 90) continue; // Bảng B.2 có DN90 nhưng bản vẽ, van, khớp nối chỉ gọi DN80, DN100
                HangB2 h = Ong(dn, dv);
                if (h != null && 4000 * q / (Math.PI * h.DTrong() * h.DTrong()) <= vMax + 1e-9) return dn;
            }
            return 0;
        }
        static HangB2 Ong(int dn, DauVaoMang dv) { HangB2 h; string cb; return dv.HangOng.TryGetValue(dn, out h) ? h : Bang7336.OngTheoDn(dv.LoaiOng, dn, out cb); }
    }

    /// Sơ đồ nguyên lý cụm bơm ra HinhPhang: đơn vị mm in (chữ cao 2,5), x sang phải, y lên. Bố cục đo theo hồ sơ mẫu của người dùng;
    /// GIAN = khoảng nới giữa bơm và khớp mềm đẩy để tên bơm chữ Arial không đè cáp.
    public partial class HinhBom
    {
        const double CAO = 2.5, NET_ONG = 0.3, NET_BANG = 0.25, GIAN = 8;
        const double XG = 208.7 + GIAN, X_RA = 272.4 + GIAN, BUOC_RA = 12.8; // trục ống góp; mũi tên tuyến ra; khoảng hai tuyến ra
        const double X_BE = 69, D_BE = -22, N_BE = 52;  // bể ngang bơm: mặt trong thành bể phía bơm; khoảng dời ngang, dời lên của phần cấp nước, mặt nước so với bể ngầm
        const string ONG = "PCCC_TT_SD_BOM_ONG", VAN = "PCCC_TT_SD_BOM_VAN", KHOA = "PCCC_TT_SD_BOM_KHOA", BOM = "PCCC_TT_SD_BOM_MAY", BE = "PCCC_TT_SD_BOM_BE",
            DIEN = "PCCC_TT_SD_BOM_DIEN", KY = "PCCC_TT_SD_BOM_KYHIEU", CHU = "PCCC_TT_SD_BOM_CHU"; // tiền tố PCCC_TT_SD: lần quét ống sau bỏ qua
        static readonly Dictionary<string, short> MAU = new Dictionary<string, short> { { ONG, 1 }, { VAN, 2 }, { KHOA, 4 }, { BOM, 3 }, { BE, 8 }, { DIEN, 42 }, { KY, 7 }, { CHU, 7 } };

        // layer của từng ký hiệu, tỉ lệ chèn trên hình (bảng ký hiệu tự co theo ô)
        static readonly Dictionary<string, string> LOP = new Dictionary<string, string> {
            { "VAN_GIAM_SAT", VAN }, { "VAN_KHOA", KHOA }, { "BOM", BOM }, { "BOM_BU", BOM }, { "VAN_BAO_DONG", BOM }, { "VAN_1_CHIEU", KY }, { "KHOP_MEM", KY }, { "Y_LOC", KY },
            { "DONG_HO", KY }, { "BINH_TICH_AP", KY }, { "TU_BOM_2", KY }, { "VAN_PHAO", KY }, { "HONG_TIEP_BOM", KY }, { "VAN_XA_KHI", KY } }; // không có ở đây: layer ống
        static readonly Dictionary<string, double> TI_LE = new Dictionary<string, double> {
            { "VAN_GIAM_SAT", 0.8 }, { "VAN_KHOA", 0.8 }, { "VAN_1_CHIEU", 0.91 }, { "VAN_AN_TOAN", 0.8 }, { "VAN_BAO_DONG", 0.58 }, { "RO_HUT", 1.1 }, { "DONG_HO", 0.9 },
            { "HONG_TIEP_BOM", 0.73 }, { "HONG_LAY", 0.65 }, { "VAN_XA_KHI", 0.45 } }; // không có ở đây: 1
        static readonly string[] BANG_KY_HIEU = { "VAN_GIAM_SAT", "VAN_BAO_DONG", "VAN_KHOA", "VAN_1_CHIEU", "VAN_AN_TOAN", "KHOP_MEM", "Y_LOC", "RO_HUT", "DONG_HO", "VAN_XA_KHI", "CONG_TAC_AP", "HONG_TIEP_BOM", "HONG_LAY" };

        readonly HinhPhang h = new HinhPhang();

        /// Ký hiệu của hình đứng trước trong Khoi, ký hiệu của bảng ký hiệu (chỉ thứ có trên hình) là các khối cuối.
        public static HinhPhang Tao(SoLieuBom s)
        {
            HinhBom b = new HinhBom();
            double y = b.TramBom(s); b.BangKyHieu(247.4, y, Array.FindAll(BANG_KY_HIEU, t => b.h.Khoi.Exists(k => k.Ten == t)));
            return b.h;
        }

        /// Cụm bơm không có bảng ký hiệu. Trả mép dưới chỗ đặt bảng ký hiệu góc trên phải.
        double TramBom(SoLieuBom s)
        {
            foreach (KeyValuePair<string, short> l in MAU) { LopPhang p = new LopPhang(); p.Mau = l.Value; h.Lop[l.Key] = p; }
            bool ng = s.BeNgang;
            BeNuoc(s);
            TuyenBom(s);
            TuDien(s);
            double yTren = TuyenRa(s), yTiep = PhiaOngGop(s);
            ChuThich(s);
            // bảng bơm là mép dưới của hình: đáy không cao hơn dòng ghi chú cuối; bể ngang bơm thì bảng đưa lên dưới bể
            double yGc = Math.Min(-96, yTiep - 36), cao = 5 + 8.5 + 4.5 + 5 * s.SoBom + (s.Bom.VBe > 0 ? 5 : 0) + (s.QCapBe > 0 ? 18.5 : 0), yBang = Math.Min(ng ? yGc + 29 : yGc, GhiChu(s, yGc) - 1.5 + cao);
            BangBom(s, yBang);
            Giua(97, ng ? yBang + 13 : -86, "SƠ ĐỒ NGUYÊN LÝ CỤM BƠM CHỮA CHÁY").Cao = 3; Day(KY, NET_ONG, 53, (ng ? yBang + 13 : -86) - 2.6, 141, (ng ? yBang + 13 : -86) - 2.6);
            return yTren;
        }

        /// Bể: thấp hơn bơm (bể ngầm), hoặc ngang bơm (bồn cùng sàn) thì cả phần cấp nước, mặt nước dời D_BE, N_BE.
        void BeNuoc(SoLieuBom s)
        {
            bool ng = s.BeNgang; double dx = ng ? D_BE : 0, dy = ng ? N_BE : 0, x1 = 20.9 + dx, x2 = ng ? X_BE + 1 : 154.4, y1 = ng ? -34 : -78.4, y2 = -30.4 + dy, yn = -43.4 + dy;
            Net(BE, true, x1, y1, x2, y1, x2, y2, x1, y2);
            Net(BE, true, x1 + 1, y1 + 1, x2 - 1, y1 + 1, x2 - 1, y2, x1 + 1, y2);
            Net(BE, false, x1 + 1, yn, x2 - 1, yn);
            foreach (double xg in ng ? new double[] { 46.1, 51, 55.9 } : new double[] { 46.1, 51, 55.9, 124, 128.9, 133.8, 138.9 }) // gợn nước
            {
                double x = xg + dx;
                Net(BE, false, x + 1.67, yn - 0.1, x + 0.2, yn - 0.2, x + 1.88, yn - 0.6, x + 2.6, yn - 1, x + 0.35, yn - 1.2, x + 2.55, yn - 1.4, x + 0.3, yn - 1.55, x + 0.05, yn - 1.8, x + 0.8, yn - 2.3);
            }
            double xm = ng ? 53.3 : 125.1, xt = ng ? 22 : 128, yt = ng ? -17 : -58;
            To(ONG, xm - 0.6, yn + 1.3, xm + 0.6, yn + 1.3, xm, yn); Viet(xm - 4.2, yn + 1.9, "Mực nước", 1.8);
            Giua(xt, yt, ng ? "BỂ NƯỚC PCCC" : "BỂ NƯỚC NGẦM PCCC"); if (s.Bom.VBe > 0) Giua(xt, yt - 4.6, Be(s));

            // cấp nước vào bể: nhánh dưới qua van phao, nhánh trên xả thẳng; hai nhánh cùng cỡ vì nhánh nào cũng phải mang đủ lưu lượng phục hồi
            Tuyen(-6 + dx, -42 + dy, 0, 65.76, "VAN_KHOA", 59.4); Dat("VAN_PHAO", 59.76 + dx, -42 + dy, 0);
            Net(ONG, false, 30 + dx, -42 + dy, 30 + dx, -36.5 + dy); Tuyen(30 + dx, -36.5 + dy, 0, 40, "VAN_KHOA", 23.4); Net(ONG, false, 70 + dx, -36.5 + dy, 70 + dx, -63.6 + dy); MuiTen(ONG, 70 + dx, -63.6 + dy, -90);
            string dn = Dn(s.DnCapBe); string[] nguon = { "ỐNG " + dn, "Từ hệ thống", "cấp nước" };
            for (int i = 0; i < 3; i++) Viet(-4 + dx, -32 - 4.3 * i + dy, nguon[i]);
            Viet(-4 + dx, -45.6 + dy, SoVn.VietGon(s.GioPhucHoi, 0) + "h");
            Viet(31 + dx, -41.2 + dy, "Ống " + dn); Viet(55.7 + dx, -35.7 + dy, "Ống " + dn); Giua(70 + dx, -65.9 + dy, "Cấp nước");
            Viet(33.5 + dx, -27.5 + dy, "Khóa " + dn); ChiDan(1.2, 33.5 + dx, -28.4 + dy, 51.5 + dx, -28.4 + dy, 53 + dx, -35.2 + dy); ChiDan(1.2, 51.5 + dx, -28.4 + dy, 51.5 + dx, -28.4 + dy, 52.2 + dx, -40.8 + dy);
            Viet(37 + dx, -50.1 + dy, "Van phao " + dn); ChiDan(1.2, 37 + dx, -51 + dy, 65.8 + dx, -51 + dy, 65.8 + dx, -43.5 + dy);
            if (ng) return;

            // khoảng cách miệng hút tới đáy bể
            Net(KY, false, 103.7, -71.98, 107.4, -71.98); Net(KY, false, 106.1, -70.4, 106.1, -78.6);
            foreach (double y in new double[] { -71.98, -77.4 }) Day(KY, 0.35, 105.5, y + 0.6, 106.7, y - 0.6);
            ChuPhang c = Giua(107.9, -74.7, "150"); c.Cao = 2; c.Goc = Math.PI / 2;
        }
        static string Be(SoLieuBom s) { return SoVn.VietGon(s.Bom.VBe, 2) + " m³"; }

        static string[] TenBom(SoLieuBom s) { string dp = s.Bom.DuPhongDien ? "EP-02" : "DP-01"; return s.CoBu ? new string[] { "EP-01", "JP-01", dp } : new string[] { "EP-01", dp }; }

        /// Tuyến hút – bơm – đẩy của từng bơm (bù áp ở giữa), ống thông hai tuyến hút, đường mồi nước.
        void TuyenBom(SoLieuBom s)
        {
            int n = s.SoBom; string[] ten = TenBom(s); double[] ys = { -0.6, -13.4, -26.2 }; double yc = ys[n - 1];
            for (int i = 0; i < n; i++)
            {
                bool bu = s.CoBu && i == 1;
                double y = ys[i], xh = 92.7 + 4.3 * i, x0 = s.BeNgang ? X_BE : xh + 1, xc = 165.9 + 2.5 * i + GIAN, yd = y + (bu ? 2.15 : 3.05), yt = 15.2 + 2.45 * i, yCap = y + (bu ? 4.6 : 5.53), r = 1 + 0.5 * i;
                if (!s.BeNgang) { Day(ONG, NET_ONG, xh, -68.2, xh, y, xh + 1, y); Dat("RO_HUT", xh, -68.2, 0); }
                Tuyen(x0, y, 0, XG - x0, "DONG_HO", 122.3 - x0, "VAN_GIAM_SAT", 129.5 - x0, "Y_LOC", 145.1 - x0, "KHOP_MEM", 151.3 - x0, bu ? "BOM_BU" : "BOM", 159.35 - x0,
                    "KHOP_MEM", 173.8 + GIAN - x0, "VAN_1_CHIEU", 180.7 + GIAN - x0, "DONG_HO", 188.3 + GIAN - x0, "VAN_GIAM_SAT", 195.7 + GIAN - x0);
                Viet(101.2, y + 0.8, Dn(bu ? s.DnBu : s.DnHut));
                Viet(175.2 + GIAN, y + 2.7, Dn(bu ? s.DnBu : s.DnDay));
                So(156.8, y + (bu ? 5.2 : 5.4), i + 1); Viet(163.6, y + (bu ? 1.1 : 2.7), ten[i]);
                // cáp từ tủ điều khiển, bo góc
                NetPhang cap = Net(DIEN, false, 91, yt, xc - r, yt, xc, yt - r, xc, yCap + r, xc - r, yCap, 161.35, yCap, 160.35, yCap - 1, 160.35, yd);
                cap.Dinh[1][2] = cap.Dinh[3][2] = -0.4142; cap.Dinh[5][2] = 0.4142;
            }
            // ống thông: vượt tuyến bơm bù áp bằng cung
            Tuyen(137.2, ys[0], 270, 11.85, "VAN_GIAM_SAT", 6.7); DocCung(137.2, ys[0] - 11.85, yc, s.CoBu ? ys[1] : double.NaN);
            if (s.CoBu) Doc(139.6, -19.8, Dn(s.DnHut)); else Viet(124.5, -9.6, Dn(s.DnHut));
            if (s.BeNgang) return; // mực nước cao hơn trục bơm: không mồi (TCVN 4513:1988 7.13)

            Net(ONG, false, 12, 5, 118.7, 5); Viet(12, 6.2, "ĐƯỜNG MỒI NƯỚC"); Viet(12, 1, "DN" + SoLieuBom.DN_MOI + " NỐI ĐẾN HỆ THỐNG CẤP NƯỚC");
            double nua = KyHieuSd.Lay("VAN_KHOA").Nua * TI_LE["VAN_KHOA"];
            DocCung(114.7, 5, yc + 5.6 + nua, ys[0], s.CoBu ? ys[1] : double.NaN); Dat("VAN_KHOA", 114.7, yc + 5.6, 270); Net(ONG, false, 114.7, yc + 5.6 - nua, 114.7, yc); // tuyến dưới cùng
            Tuyen(118.7, 5, 270, 5.6, "VAN_KHOA", 2.6);
            if (!s.CoBu) return;
            Net(ONG, false, 114.7, -4.6, 118.7, -4.6); Tuyen(118.7, -4.6, 270, 8.8, "VAN_KHOA", 3.2);
        }

        /// Ống đứng từ y1 xuống y2, vượt các ống ngang ở cao độ qua bằng nửa cung (NaN = bỏ qua).
        void DocCung(double x, double y1, double y2, params double[] qua)
        {
            NetPhang n = Net(ONG, false, x, y1);
            foreach (double y in qua) if (!double.IsNaN(y)) { n.Dinh.Add(new double[] { x, y + 0.95, -1 }); n.Dinh.Add(new double[] { x, y - 0.95, 0 }); }
            n.Dinh.Add(new double[] { x, y2, 0 });
        }

        void TuDien(SoLieuBom s)
        {
            Dat("TU_BOM_2", 82.95, 10.1, 0); So(93.8, 25.1, s.CoBu ? 5 : 3);
            Net(DIEN, false, 77.5, 34.3, 77.5, 43.3, 6, 43.3); MuiTen(DIEN, 6, 43.3, 180); Viet(9, 38.6, "Tín hiệu kết nối vào tủ trung tâm báo cháy");
            // nguồn điện: dự phòng là động cơ đốt trong thì một nguồn, hai bơm điện thì hai nguồn độc lập (QCVN 10:2025/BCA H.3.2)
            string[] nguon = s.Bom.DuPhongDien ? new string[] { "NGUỒN ĐIỆN 1", "NGUỒN ĐIỆN 2 (ĐỘC LẬP)" } : new string[] { "NGUỒN ĐIỆN ƯU TIÊN" };
            for (int i = 0; i < nguon.Length; i++)
            {
                double x = 80 + 2.5 * i, y = 49.5 + 5.5 * i;
                Net(DIEN, false, x, 34.3, x, y, 30, y); Net(DIEN, false, 30.3, y + 1.4, 29.5, y + 0.8, 30, y, 30.4, y - 0.7, 29.5, y - 1.2); Viet(33, y + 1, nguon[i]);
            }
            Net(DIEN, false, 91, 12, 94.5, 12, 94.5, 9.9); for (int i = 0; i < 3; i++) Net(DIEN, false, 93.1 + 0.45 * i, 9.9 - 0.7 * i, 95.9 - 0.45 * i, 9.9 - 0.7 * i); // nối đất
            Viet(97.2, 8.3, "Nối đất");
            for (int i = 0; i < 3; i++) // cảm biến mực nước: cạn, giữa, đầy; bể ngang bơm: que cạn phải trên miệng hút cao nhất (y = -0,6)
            {
                double x = s.BeNgang ? X_BE - 3 - 2.5 * i : 80.4 + 2.55 * i, y = s.BeNgang ? -43.4 + N_BE - 3.3 * i : -43.4 - 15 * i, yt = 26 + 1.5 * i;
                if (s.BeNgang) Net(DIEN, false, 74.9, yt, x, yt, x, y); else Net(DIEN, false, x, 10.1, x, y);
                Net(DIEN, false, x - 0.7, y - 0.7, x + 0.7, y + 0.7);
            }
            if (s.BeNgang) { Viet(24, -27.4, "Cảm biến mực nước"); ChiDan(1.2, 24, -28.4, 60, -28.4, 60.8, 1.3); }
            else { Viet(48, -72.4, "Cảm biến mực nước"); ChiDan(1.2, 48, -73.4, 84, -73.4, 85.2, -73.4); }
        }

        /// Tuyến ra: qua van báo động ở trên (chồng cao dần), tuyến khác ở dưới (thấp dần); tuyến nào cũng qua van có giám sát (TCVN 7336:2021 5.1.15). Trả mép dưới của bảng ký hiệu.
        double TuyenRa(SoLieuBom s)
        {
            int tren = 0, duoi = 0;
            foreach (RaBom r in s.Ra) if (r.BaoDong) tren++;
            double yMay = -5.3 + BUOC_RA * (tren - 1) + 4.9, xm = 213.7 + GIAN;
            int iTren = 0;
            foreach (RaBom r in s.Ra)
            {
                double y = r.BaoDong ? -5.3 + BUOC_RA * (tren - 1 - iTren++) : -24.3 - BUOC_RA * duoi++;
                r.Y = y;
                if (r.MotChieu) Tuyen(XG, y, 0, X_RA - XG, "VAN_GIAM_SAT", 8.95, "VAN_1_CHIEU", 20);
                else Tuyen(XG, y, 0, X_RA - XG, "VAN_GIAM_SAT", 8.95);
                MuiTen(ONG, X_RA, y, 0);
                if (r.BaoDong) Dat("VAN_BAO_DONG", 222.7 + GIAN, y, -90);
                Viet(232.5 + GIAN, y + 0.8, Dn(r.Dn)); Viet(232.1 + GIAN, y - 5.5, r.Ten);
            }
            yRaCuoi = Math.Min(-37, -24.3 - BUOC_RA * (duoi - 1)); yRaDau = yMay;
            if (tren == 0) return 21.3;
            May(xm, -11.1, xm + 17.1, yMay);
            ChiDan(2.2, xm + 32, yMay + 5.4, xm + 10.5, yMay + 5.4, xm + 10.5, yMay); Viet(xm + 7.7, yMay + 6.6, "CỤM VAN BÁO ĐỘNG");
            return Math.Max(21.3, yMay + 12.5);
        }
        double yRaCuoi, yRaDau; // tuyến ra thấp nhất; mép trên cụm van báo động

        /// Ống góp, bình tích áp, họng tiếp nước, họng lấy nước, đường xả. Trả cao độ ống họng tiếp nước.
        double PhiaOngGop(SoLieuBom s)
        {
            double yt = Math.Min(-52, yRaCuoi - 18), dinh = Math.Max(41, yRaDau), x1 = 229.6 + GIAN, x2 = 240 + GIAN;
            Net(ONG, false, XG, yt - 4.5, XG, dinh);
            foreach (double y in new double[] { yt - 4.5, yt - 5, dinh, dinh + 0.5 }) Day(ONG, NET_ONG, XG - 0.9, y, XG + 0.9, y);
            Doc(XG + 2.3, (yRaCuoi + yt) / 2, Dn(s.DnGop));
            Dat("VAN_XA_KHI", XG, dinh + 0.5, 0); // chỗ cao nhất của ống góp
            if (s.CoBu) { Tuyen(199, -38.4, 0, XG - 199, "BINH_TICH_AP", 0, "VAN_KHOA", 5.3); Viet(206.5, -37.6, Dn(s.DnBinh)); So(195.3, -42.65, 4); }

            // nhánh đo áp trên ống góp: đồng hồ, mỗi bơm một công tắc áp (ký hiệu có van), dây về tủ
            const double Y_AP = 36; double xa0 = XG - 11 - 5.5 * (s.SoBom - 1);
            Net(ONG, false, XG, Y_AP, xa0, Y_AP); Dat("DONG_HO", XG - 5, Y_AP, 0);
            for (int i = 0; i < s.SoBom; i++)
            {
                double x = xa0 + 5.5 * i, y = 42.5 + 1.6 * i, xt = 89 - 1.6 * i;
                Dat("CONG_TAC_AP", x, Y_AP, 0); Net(DIEN, false, x, Y_AP + KyHieuSd.Lay("CONG_TAC_AP").Hop[3], x, y, xt, y, xt, 34.3);
            }

            Net(ONG, false, XG, yt, x2, yt, x2, yt + 3.5); Dat("HONG_LAY", x2, yt + 3.5, 0);
            Tuyen(x1, yt + 6.6, 270, 6.6, "VAN_1_CHIEU", 3.6); Dat("HONG_TIEP_BOM", x1, yt + 6.6, 0);
            Viet(225.8 + GIAN, yt - 3.6, Dn(s.DnTiep));
            string[] ten = { "Họng tiếp nước bơm PCCC (2xDN65)", "Họng lấy nước PCCC (2xDN65)" };
            for (int i = 0; i < 2; i++)
            {
                double x = (i == 0 ? 220.3 : 233.5) + GIAN, y = yt - 12.6 - 10 * i;
                ChiDan(5, x - HinhPhang.RongChu(ten[i], CAO), y, x, y, i == 0 ? x1 - 1 : x2 - 0.4, i == 0 ? yt + 5.8 : yt + 3.6); Viet(x - HinhPhang.RongChu(ten[i], CAO) + 1, y + 0.8, ten[i]);
            }

            // xả về bể qua van khoá (thử bơm) và qua van an toàn
            Tuyen(157.4, 26.2, 0, XG - 157.4, "VAN_KHOA", 47.3 + GIAN);
            Net(KY, false, 157.7, 27.6, 156.9, 27, 157.4, 26.2, 157.8, 25.5, 156.9, 25);
            double xa = 197.76 + GIAN;
            Net(ONG, false, 191.3 + GIAN, 26.2, 191.3 + GIAN, 20.7, xa - 1.4, 20.7, xa - 1.4, 18.9, xa - 0.9, 18.9);
            Tuyen(xa, 20.7, 0, XG - xa, "VAN_KHOA", 204.7 + GIAN - xa); Dat("VAN_AN_TOAN", xa, 20.7, 0);
            Viet(158.5, 21.8, "Ra bể nước PCCC"); Viet(191.5 + GIAN, 27.2, Dn(s.DnThu)); Viet(183.5 + GIAN, 17.2, "DN" + SoLieuBom.DN_AN_TOAN);
            Viet(177 + GIAN, 11.6, "Van an toàn"); ChiDan(0, 177 + GIAN, 10.5, 195.96 + GIAN, 10.5, xa, 16);
            return yt;
        }

        void ChuThich(SoLieuBom s)
        {
            List<string> goi = new List<string> { "Bơm điện", s.Bom.DuPhongDien ? "Bơm điện dự phòng" : "Bơm diesel", "Tủ điều khiển máy bơm" };
            if (s.CoBu) { goi.Insert(1, "Bơm bù áp"); goi.Insert(3, "Bình tích áp " + SoLieuBom.BINH_LIT + "L"); }
            for (int i = 0; i < goi.Count; i++) { So(162, -35.7 - 5.25 * i, i + 1); Viet(164.9, -36.95 - 5.25 * i, goi[i]); }
        }

        /// Ghi chú bên phải bảng bơm, dòng đầu ở y. Trả đáy dòng cuối.
        double GhiChu(SoLieuBom s, double y)
        {
            List<string> gc = new List<string> { "Ghi chú:", "- Van trên đường ống hút, ống đẩy là van có tín hiệu giám sát trạng thái đóng - mở.",
                "- Họng tiếp nước đặt ngoài trạm bơm, cao " + So(Bang7336.Nguong("cao_hong_tiep")) + " ± " + So(Bang7336.Nguong("cao_hong_tiep_sai")) + " m, khớp nối DN65 (TCVN 7336:2021, 5.8.11).",
                "- Trạm bơm ngầm, bán ngầm phải chống ngập: động cơ điện cao hơn sàn ít nhất " + So(Bang7336.Nguong("cao_dong_co_ngam")) + " m, thoát nước sự cố,", "  bơm thoát nước hố thu (TCVN 7336:2021, 5.8.16)." };
            gc.Add(s.Bom.DuPhongDien ? "- Hai bơm động cơ điện nối với hai nguồn điện độc lập (QCVN 10:2025/BCA, H.3.2)."
                : "- Bồn dầu bơm diesel đủ cho bơm chạy " + So(s.GioDau) + " giờ" + (double.IsNaN(s.LitDau) ? "." : ": " + So(s.KwDiesel) + " kW x 0,228 / 0,85 x " + So(s.GioDau) + " = " + SoVn.VietGon(Math.Ceiling(s.LitDau), 0) + " lít."));
            for (int i = 0; i < gc.Count; i++) Viet(162, y - 3.75 - 4.7 * i, gc[i]);
            return y - 3.75 - 4.7 * (gc.Count - 1);
        }
        static string So(double x) { return SoVn.VietGon(x, 2); }

        const double HANG = 6.1, DAU = 7.9; // cao một dòng, cao dòng tiêu đề bảng ký hiệu

        /// Bảng ký hiệu của các ký hiệu ds, góc dưới trái ở (X; y).
        void BangKyHieu(double X, double y, IList<string> ds)
        {
            int n = ds.Count; double XC = X + 16, rong = 67, dinh = y + HANG * n + DAU;
            foreach (string t in ds) rong = Math.Max(rong, HinhPhang.RongChu(NghiaKh(t), CAO) + 7);
            double X2 = XC + rong;
            Khung(X, y, X2, dinh); Day(KY, NET_BANG, XC, y, XC, dinh);
            Giua((X + XC) / 2, dinh - DAU / 2, "KÝ HIỆU"); Giua((XC + X2) / 2, dinh - DAU / 2, "GIẢI THÍCH KÝ HIỆU");
            for (int i = 0; i < n; i++)
            {
                double yt = dinh - DAU - HANG * i, goc = ds[i] == "VAN_AN_TOAN" ? Math.PI / 2 : 0;
                KhoiSd k = KyHieuSd.Lay(ds[i]); double[] b = k.Hop;
                if (goc > 0) b = new double[] { -b[3], b[0], -b[1], b[2] }; // van an toàn nằm ngang như mẫu
                double tl = Math.Min(1, Math.Min(5 / (b[3] - b[1]), 11 / (b[2] - b[0])));
                Day(KY, NET_BANG, X, yt, X2, yt);
                KhoiPhang q = Khoi(k.Ten, (X + XC) / 2 - tl * (b[0] + b[2]) / 2, yt - HANG / 2 - tl * (b[1] + b[3]) / 2, tl); q.Goc = goc;
                Viet(XC + 2.6, yt - HANG / 2 - CAO / 2, NghiaKh(k.Ten));
            }
        }
        static string NghiaKh(string ten) { return ten == "HONG_LAY" ? "HỌNG LẤY NƯỚC CHỮA CHÁY" : KyHieuSd.Lay(ten).Nghia; }

        /// Bảng bơm song ngữ góc dưới trái (mép trên ở y), dòng cuối là thể tích bể; nối liền bên dưới là bảng phục hồi bể.
        void BangBom(SoLieuBom s, double y)
        {
            BomChon b = s.Bom; int n = s.SoBom; bool be = b.VBe > 0;
            double[] x = { 0, 19, 108, 137, 156 }; double y3 = y - 18, yb = y3 - 5 * n, day = yb - (be ? 5 : 0);
            Khung(x[0], day, x[4], y);
            Net(KY, false, x[0], y - 5, x[4], y - 5); for (int i = 0; i < n; i++) Net(KY, false, x[0], y3 - 5 * i, x[4], y3 - 5 * i);
            Net(KY, false, x[2], y - 13.5, x[4], y - 13.5);
            for (int i = 1; i < 4; i++) Net(KY, false, x[i], y - 5, x[i], yb);
            Viet(2, y - 3.75, "FIRE PUMP LEVEL GROUND BƠM CHỮA CHÁY");
            string[] anh = { "LEGEND", "DESCRIPTION", "FLOWRATE", "HEAD" }, viet = { "KÍ HIỆU", "MÔ TẢ", "LƯU LƯỢNG", "CỘT ÁP" }, donVi = { "", "", "(L/s)", "(mcn)" };
            for (int i = 0; i < 4; i++)
            {
                double xc = (x[i] + x[i + 1]) / 2;
                if (i < 2) { Viet(x[i] + 2, y - 8.6, anh[i]); Viet(x[i] + 2, y - 12.7, viet[i]); }
                else { Giua(xc, y - 7.35, anh[i]); Giua(xc, y - 11.45, viet[i]); Giua(xc, y - 15.75, donVi[i]); }
            }
            string q = So(b.Q), cot = So(b.H); string[] ten = TenBom(s);
            List<string[]> o = new List<string[]> { new string[] { ten[0], "MÁY BƠM ĐỘNG CƠ ĐIỆN (BƠM CHÍNH)", q, cot }, new string[] { ten[n - 1], "MÁY BƠM ĐỘNG CƠ " + (b.DuPhongDien ? "ĐIỆN" : "DIESEL") + " (BƠM DỰ PHÒNG)", q, cot } };
            if (s.CoBu) o.Add(new string[] { ten[1], "MÁY BƠM BÙ ÁP", So(b.QBu), So(b.HBu) });
            for (int i = 0; i < n; i++)
                for (int j = 0; j < 4; j++) { double yc = y3 - 5 * i - 2.5; if (j < 2) Viet(x[j] + 2, yc - 1.25, o[i][j]); else Giua((x[j] + x[j + 1]) / 2, yc, o[i][j]); }
            if (!be) return;
            Net(KY, false, x[0], yb, x[4], yb); Net(KY, false, x[2], yb, x[2], day); Viet(2, yb - 3.75, "THỂ TÍCH BỂ NƯỚC CHỮA CHÁY"); Giua((x[2] + x[4]) / 2, yb - 2.5, Be(s));
            if (s.QCapBe <= 0) return;

            // phục hồi nước dự trữ: V / (v·π/4·d²), d là đường kính trong
            Khung(x[0], day - 18.5, x[4], day); foreach (double yk in new double[] { day - 5, day - 13.5 }) Net(KY, false, x[0], yk, x[4], yk);
            Viet(2, day - 3.75, "THỜI GIAN PHỤC HỒI NƯỚC DỰ TRỮ CHỮA CHÁY (QCVN 10:2025/BCA, H.1.3.4)");
            string[,] p = { { "ỐNG CẤP BỂ", "", Dn(s.DnCapBe) }, { "VẬN TỐC", "(m/s)", SoVn.Viet(SoLieuBom.V_CAP_BE, 1) }, { "LƯU LƯỢNG", "(m³/h)", So(s.QCapBe) }, { "THỂ TÍCH BỂ", "(m³)", So(b.VBe) },
                { "PHỤC HỒI", "(giờ)", SoVn.VietGon(Math.Ceiling(10 * b.VBe / s.QCapBe - 1e-9) / 10, 1) }, { "CHO PHÉP", "(giờ)", "≤ " + So(s.GioPhucHoi) } };
            for (int i = 0; i < 6; i++)
            {
                double xc = 26 * i + 13; if (i > 0) Net(KY, false, 26 * i, day - 5, 26 * i, day - 18.5);
                Giua(xc, day - (p[i, 1] == "" ? 9.25 : 7.35), p[i, 0]); if (p[i, 1] != "") Giua(xc, day - 11.45, p[i, 1]); Giua(xc, day - 16, p[i, 2]);
            }
        }

        static string Dn(int dn) { return "DN" + (dn > 0 ? dn.ToString() : "?"); }

        /// Ống thẳng dài L từ (x, y) theo hướng quay (độ, bội 90), kh = "ký hiệu", khoảng cách từ đầu ống…; ống ngắt ở hai mép ký hiệu.
        void Tuyen(double x, double y, int quay, double L, params object[] kh)
        {
            double a = quay * Math.PI / 180, c = Math.Round(Math.Cos(a)), s = Math.Round(Math.Sin(a)), t = 0;
            for (int i = 0; i <= kh.Length; i += 2)
            {
                double tam = L, nua = 0;
                if (i < kh.Length) { tam = Convert.ToDouble(kh[i + 1]); KhoiPhang k = Dat((string)kh[i], x + c * tam, y + s * tam, quay); nua = KyHieuSd.Lay(k.Ten).Nua * k.TiLe; }
                if (i < kh.Length && nua == 0) continue;
                if (tam - nua > t) Net(ONG, false, x + c * t, y + s * t, x + c * (tam - nua), y + s * (tam - nua));
                t = tam + nua;
            }
        }

        KhoiPhang Dat(string ten, double x, double y, int quay) { double tl; KhoiPhang k = Khoi(ten, x, y, TI_LE.TryGetValue(ten, out tl) ? tl : 1); k.Goc = quay * Math.PI / 180; return k; }
        KhoiPhang Khoi(string ten, double x, double y, double tl)
        {
            KhoiPhang k = new KhoiPhang(); string l;
            k.Ten = ten; k.Lop = LOP.TryGetValue(ten, out l) ? l : ONG; k.U = x; k.V = y; k.TiLe = tl; h.Khoi.Add(k); return k;
        }

        NetPhang Net(string lop, bool kin, params double[] p)
        {
            NetPhang n = new NetPhang(); n.Lop = lop; n.Kin = kin; if (lop == ONG) n.Day = NET_ONG;
            for (int i = 0; i < p.Length; i += 2) n.Dinh.Add(new double[] { p[i], p[i + 1], 0 });
            h.Net.Add(n); return n;
        }
        void Day(string lop, double day, params double[] p) { Net(lop, false, p).Day = day; }
        void To(string lop, params double[] p) { NetPhang n = Net(lop, true, p); n.To = true; n.Day = 0; }
        void Khung(double x1, double y1, double x2, double y2) { Net(KY, true, x1, y1, x2, y1, x2, y2, x1, y2).Day = NET_BANG; }

        ChuPhang Giua(double x, double y, string chu) { ChuPhang c = new ChuPhang(); c.Lop = CHU; c.U = x; c.V = y; c.Chu = chu; c.Cao = CAO; h.Chu.Add(c); return c; } // (x, y): tâm chữ
        void Viet(double x, double y, string chu) { Viet(x, y, chu, CAO); }
        void Viet(double x, double y, string chu, double cao) { ChuPhang c = Giua(x, y + cao / 2, chu); c.Can = -1; c.Cao = cao; } // (x, y): góc dưới trái
        void Doc(double x, double y, string chu) { Giua(x, y, chu).Goc = -Math.PI / 2; }
        void So(double x, double y, int so) { NetPhang n = Net(BOM, true, x - 2.1, y, x + 2.1, y); n.Dinh[0][2] = n.Dinh[1][2] = 1; Giua(x, y, so.ToString()); }

        void MuiTen(string lop, double x, double y, int huong) // mũi tên hở, huong độ
        {
            double a = huong * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            Net(lop, false, x - 2.6 * c - 0.85 * s, y - 2.6 * s + 0.85 * c, x, y, x - 2.6 * c + 0.85 * s, y - 2.6 * s - 0.85 * c);
        }

        /// Đường dẫn gãy một lần (x1, y1) – (x2, y2) – (x, y), đầu mũi đặc dài mui.
        void ChiDan(double mui, double x1, double y1, double x2, double y2, double x, double y)
        {
            double L = Math.Sqrt((x - x2) * (x - x2) + (y - y2) * (y - y2)), c = (x - x2) / L, s = (y - y2) / L;
            Net(KY, false, x1, y1, x2, y2, x, y);
            if (mui > 0) To(KY, x, y, x - mui * c - mui * s / 6, y - mui * s + mui * c / 6, x - mui * c + mui * s / 6, y - mui * s - mui * c / 6);
        }

        /// Khung mây: cung lồi ra ngoài, mỗi cung ≈ 1,3 mm.
        void May(double x1, double y1, double x2, double y2)
        {
            NetPhang n = Net(KY, true);
            double[,] g = { { x1, y1, x2, y1 }, { x2, y1, x2, y2 }, { x2, y2, x1, y2 }, { x1, y2, x1, y1 } };
            for (int i = 0; i < 4; i++)
            {
                double dx = g[i, 2] - g[i, 0], dy = g[i, 3] - g[i, 1]; int m = (int)Math.Round((Math.Abs(dx) + Math.Abs(dy)) / 1.3);
                for (int j = 0; j < m; j++) n.Dinh.Add(new double[] { g[i, 0] + dx * j / m, g[i, 1] + dy * j / m, 0.5 });
            }
        }
    }
}
