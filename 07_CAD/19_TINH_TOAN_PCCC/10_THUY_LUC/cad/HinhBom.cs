using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThuyLuc
{
    /// Một tuyến ra khỏi ống góp đẩy: BaoDong = qua cụm van báo động (sprinkler), không thì qua van cổng (họng, ngoài nhà).
    /// Nut: các chỗ nước vào mạng mà tuyến cấp tới; sơ đồ không gian lấy DN đường về bơm theo đó.
    /// MotChieu = van giám sát + van một chiều (trục không mang van báo động của sơ đồ phân tầng); Y = cao độ tuyến trên hình, ghi khi vẽ.
    /// Truc = tuyến lên trục cấp của mạng trong nhà (không phải mạch họng riêng, ngoài nhà).
    public class RaBom { public string Ten = ""; public int Dn; public double Y; public bool BaoDong, MotChieu, Truc, TuChon; public List<int> Nut = new List<int>(); }

    /// Số liệu ghi trên sơ đồ nguyên lý cụm bơm. DN = 0: không ống nào của Bảng B.2 đạt vận tốc ⇒ ghi "DN?".
    public class SoLieuBom
    {
        const int DN_NGOAI_MIN = 100; // QCVN 10:2025/BCA H.1.4.5 (qcvn10-2025-phu-luc-h.md:119): khu dân cư, cơ sở sản xuất "không được nhỏ hơn 100 mm"
        public BomChon Bom;
        public int DnHut, DnDay, DnGop, DnBu;
        public bool HutTuChon, DayTuChon;             // DN không có ở bảng "Về bơm" ⇒ ghi dấu *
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
                s.Ra[s.Ra.Count - 1].Nut.AddRange(m.NutNguonHong.FindAll(n => DnSat(m, n, true) == dn)); if (kq.ChiHong) { s.Ra[s.Ra.Count - 1].Nut.Add(m.NutNguon); s.Ra[s.Ra.Count - 1].Truc = true; }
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
                s.DnDay = DnNho(s.Bom.Q, TriSoTl.V_MAX, dv);
                if (s.DnDay > 0) s.DnDay = Math.Max(s.DnDay, raMax); // quy ước plugin: ống đẩy, ống góp không nhỏ hơn ống ra trục
                s.DnGop = s.DnDay;
            }
            s.DnBu = DnNho(s.Bom.QBu, TriSoTl.V_HUT, dv); // quy ước plugin: ống đẩy bơm bù áp cùng DN ống hút
            if (dv.ViTriBdk == "nguon") foreach (RaBom t in s.Ra) t.BaoDong = false; // van báo động ở chỗ nước vào mạng (sơ đồ không gian vẽ), trạm bơm chỉ có van cổng
            return s;
        }

        /// Áp bơm quá 0,4 MPa (40 m.c.n) thì tủ phải có van giảm áp: TCVN 7336:2021 5.2.23 (tcvn-7336-2021-thuy-luc.md:360).
        public static bool CanGiamAp(double h) { return h > 40; }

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
                HangB2 h; string cb;
                if (!dv.HangOng.TryGetValue(dn, out h)) h = Bang7336.OngTheoDn(dv.LoaiOng, dn, out cb);
                if (h != null && 4000 * q / (Math.PI * h.DTrong() * h.DTrong()) <= vMax + 1e-9) return dn;
            }
            return 0;
        }
    }

    /// Sơ đồ nguyên lý cụm bơm ra HinhPhang: đơn vị mm in (chữ cao 2,5), x sang phải, y lên. Bố cục đo theo hồ sơ mẫu của người dùng;
    /// GIAN = khoảng nới giữa bơm và khớp mềm đẩy để tên bơm chữ Arial không đè cáp.
    public partial class HinhBom
    {
        const double CAO = 2.5, NET_ONG = 0.3, NET_BANG = 0.25, GIAN = 8;
        const double XG = 208.7 + GIAN, X_RA = 272.4 + GIAN, BUOC_RA = 12.8; // trục ống góp; mũi tên tuyến ra; khoảng hai tuyến ra
        const int DN_XA = 50, DN_MOI = 25, DN_CAP = 40, DN_PHAO = 32, DN_TIEP = 80; // quy ước plugin theo hồ sơ mẫu (không có số tính)
        const string ONG = "PCCC_TT_SD_BOM_ONG", VAN = "PCCC_TT_SD_BOM_VAN", KHOA = "PCCC_TT_SD_BOM_KHOA", BOM = "PCCC_TT_SD_BOM_MAY", BE = "PCCC_TT_SD_BOM_BE",
            DIEN = "PCCC_TT_SD_BOM_DIEN", KY = "PCCC_TT_SD_BOM_KYHIEU", CHU = "PCCC_TT_SD_BOM_CHU"; // tiền tố PCCC_TT_SD: lần quét ống sau bỏ qua
        static readonly Dictionary<string, short> MAU = new Dictionary<string, short> { { ONG, 1 }, { VAN, 2 }, { KHOA, 4 }, { BOM, 3 }, { BE, 8 }, { DIEN, 42 }, { KY, 7 }, { CHU, 7 } };

        // layer của từng ký hiệu, tỉ lệ chèn trên hình (bảng ký hiệu tự co theo ô)
        static readonly Dictionary<string, string> LOP = new Dictionary<string, string> {
            { "VAN_GIAM_SAT", VAN }, { "VAN_KHOA", KHOA }, { "BOM", BOM }, { "BOM_BU", BOM }, { "VAN_BAO_DONG", BOM }, { "VAN_1_CHIEU", KY }, { "KHOP_MEM", KY }, { "Y_LOC", KY },
            { "DONG_HO", KY }, { "BINH_TICH_AP", KY }, { "TU_BOM", KY }, { "VAN_PHAO", KY }, { "HONG_TIEP_BOM", KY } }; // không có ở đây: layer ống
        static readonly Dictionary<string, double> TI_LE = new Dictionary<string, double> {
            { "VAN_GIAM_SAT", 0.8 }, { "VAN_CONG", 0.8 }, { "VAN_KHOA", 0.8 }, { "VAN_1_CHIEU", 0.91 }, { "VAN_AN_TOAN", 0.8 }, { "VAN_BAO_DONG", 0.58 }, { "RO_HUT", 1.1 }, { "DONG_HO", 0.9 },
            { "HONG_TIEP_BOM", 0.73 }, { "HONG_LAY", 0.65 } }; // không có ở đây: 1
        static readonly string[] BANG_KY_HIEU = { "VAN_GIAM_SAT", "VAN_BAO_DONG", "VAN_CONG", "VAN_KHOA", "VAN_1_CHIEU", "VAN_AN_TOAN", "KHOP_MEM", "Y_LOC", "RO_HUT", "DONG_HO", "CONG_TAC_AP", "HONG_TIEP_BOM", "HONG_LAY" };

        readonly HinhPhang h = new HinhPhang();

        // shortcut: luôn vẽ bể thấp hơn bơm (có rọ hút, đường mồi) như hồ sơ mẫu; bể cao hơn bơm thì người dùng xoá hai thứ đó, nâng cấp khi có hồ sơ mẫu kiểu ấy
        /// Ký hiệu của hình đứng trước trong Khoi, ký hiệu của bảng ký hiệu là các khối cuối.
        public static HinhPhang Tao(SoLieuBom s)
        {
            HinhBom b = new HinhBom();
            b.BangKyHieu(247.4, b.TramBom(s), BANG_KY_HIEU);
            return b.h;
        }

        /// Cụm bơm không có bảng ký hiệu. Trả mép dưới chỗ đặt bảng ký hiệu góc trên phải.
        double TramBom(SoLieuBom s)
        {
            foreach (KeyValuePair<string, short> l in MAU) { LopPhang p = new LopPhang(); p.Mau = l.Value; h.Lop[l.Key] = p; }
            BeNuoc(s.Bom.VBe);
            BaTuyen(s);
            TuDien();
            double yTren = TuyenRa(s), yTiep = PhiaOngGop(s);
            ChuThich();
            BangBom(s.Bom, Math.Min(-96, yTiep - 36));
            return yTren;
        }

        void BeNuoc(double vBe)
        {
            Net(BE, true, 20.9, -78.4, 154.4, -78.4, 154.4, -30.4, 20.9, -30.4);
            Net(BE, true, 21.9, -77.4, 153.4, -77.4, 153.4, -30.4, 21.9, -30.4);
            Net(BE, false, 21.9, -43.4, 153.4, -43.4);
            foreach (double x in new double[] { 46.1, 51, 55.9, 124, 128.9, 133.8, 138.9 }) // gợn nước
                Net(BE, false, x + 1.67, -43.5, x + 0.2, -43.6, x + 1.88, -44, x + 2.6, -44.4, x + 0.35, -44.6, x + 2.55, -44.8, x + 0.3, -44.95, x + 0.05, -45.2, x + 0.8, -45.7);
            To(ONG, 124.5, -42.1, 125.7, -42.1, 125.1, -43.4); Viet(120.9, -41.5, "Mực nước", 1.7);
            Giua(128, -58, "BỂ NƯỚC NGẦM PCCC"); if (vBe > 0) Giua(128, -62.6, SoVn.VietGon(vBe, 2) + " m³");

            // cấp nước vào bể: nhánh dưới qua van phao, nhánh trên xả thẳng
            Tuyen(-6, -42, 0, 65.76, "VAN_KHOA", 59.4); Dat("VAN_PHAO", 59.76, -42, 0);
            Net(ONG, false, 30, -42, 30, -36.5); Tuyen(30, -36.5, 0, 40, "VAN_KHOA", 23.4); Net(ONG, false, 70, -36.5, 70, -63.6); MuiTen(ONG, 70, -63.6, -90);
            string[] nguon = { "ỐNG DN" + DN_CAP, "Đến hệ thống", "cấp nước trong" };
            for (int i = 0; i < 3; i++) Viet(-4, -32 - 4.3 * i, nguon[i]);
            Viet(-4, -45.6, "24h");
            Viet(31, -41.2, "Ống DN" + DN_PHAO); Viet(55.7, -35.7, "Ống DN" + DN_PHAO); Giua(70, -65.9, "Cấp nước");
            Viet(33.5, -27.5, "Khóa DN" + DN_PHAO); ChiDan(1.2, 33.5, -28.4, 51.5, -28.4, 53, -35.2); ChiDan(1.2, 51.5, -28.4, 51.5, -28.4, 52.2, -40.8);
            Viet(37, -50.1, "Van phao DN" + DN_PHAO); ChiDan(1.2, 37, -51, 65.8, -51, 65.8, -43.5);

            // khoảng cách miệng hút tới đáy bể
            Net(KY, false, 103.7, -71.98, 107.4, -71.98); Net(KY, false, 106.1, -70.4, 106.1, -78.6);
            foreach (double y in new double[] { -71.98, -77.4 }) Day(KY, 0.35, 105.5, y + 0.6, 106.7, y - 0.6);
            ChuPhang c = Giua(107.9, -74.7, "150"); c.Cao = 2; c.Goc = Math.PI / 2;
            Giua(97, -86, "SƠ ĐỒ NGUYÊN LÝ CỤM BƠM CHỮA CHÁY").Cao = 3; Day(KY, NET_ONG, 53, -88.6, 141, -88.6);
        }

        /// Ba tuyến hút – bơm – đẩy, ống thông hai tuyến hút, đường mồi nước.
        void BaTuyen(SoLieuBom s)
        {
            string[] ten = { "EP-01", "JP-01", "DP-01" };
            double[] ys = { -0.6, -13.4, -26.2 }, yc = { -3.4, -17.7, -32.1 }, yCap = { 4.93, -8.8, -20.68 }, r = { 1, 1.5, 2 };
            for (int i = 0; i < 3; i++)
            {
                bool bu = i == 1;
                double y = ys[i], xh = 92.7 + 4.3 * i, xc = 165.9 + 2.5 * i + GIAN, yd = y + (bu ? 2.15 : 3.05), yt = 15.2 + 2.45 * i;
                Day(ONG, NET_ONG, xh, -68.2, xh, y, xh + 1, y); Dat("RO_HUT", xh, -68.2, 0);
                Tuyen(xh + 1, y, 0, XG - xh - 1, "DONG_HO", 122.3 - xh, "VAN_GIAM_SAT", 129.5 - xh, "Y_LOC", 145.1 - xh, "KHOP_MEM", 151.3 - xh, bu ? "BOM_BU" : "BOM", 159.35 - xh,
                    "KHOP_MEM", 173.8 + GIAN - xh, "VAN_1_CHIEU", 180.7 + GIAN - xh, "DONG_HO", 188.3 + GIAN - xh, "VAN_GIAM_SAT", 195.7 + GIAN - xh);
                Viet(101.2, y + 0.8, Dn(bu ? s.DnBu : s.DnHut, bu || s.HutTuChon));
                Viet(175.2 + GIAN, y + 2.7, Dn(bu ? s.DnBu : s.DnDay, bu || s.DayTuChon));
                So(156.8, y + 5.6 - 0.4 * i, i + 1); Viet(163.6, y + (bu ? 1.1 : 2.7), ten[i]);
                // cáp từ tủ điều khiển, bo góc
                NetPhang cap = Net(DIEN, false, 91, yt, xc - r[i], yt, xc, yt - r[i], xc, yCap[i] + r[i], xc - r[i], yCap[i], 161.35, yCap[i], 160.35, yCap[i] - 1, 160.35, yd);
                cap.Dinh[1][2] = cap.Dinh[3][2] = -0.4142; cap.Dinh[5][2] = 0.4142;
                // công tắc áp lực của từng bơm, trên ống góp
                Net(ONG, false, XG, yc[i], XG + 2.4, yc[i]); Dat("CONG_TAC_AP", XG + 2.4, yc[i], 0);
            }
            // ống thông: vượt tuyến JP bằng cung
            Tuyen(137.2, -0.6, 270, 11.85, "VAN_GIAM_SAT", 6.7); Net(ONG, false, 137.2, -12.45, 137.2, -14.35).Dinh[0][2] = -1; Net(ONG, false, 137.2, -14.35, 137.2, -26.2);
            Doc(139.6, -19.8, Dn(s.DnHut, s.HutTuChon));

            Net(ONG, false, 12, 5, 118.7, 5); Viet(12, 6.2, "ĐƯỜNG MỒI NƯỚC"); Viet(12, 1, "DN" + DN_MOI + " NỐI ĐẾN HỆ THỐNG CẤP NƯỚC");
            Tuyen(114.7, 5, 270, 31.2, "VAN_KHOA", 25.6); Tuyen(118.7, 5, 270, 5.6, "VAN_KHOA", 2.6);
            Net(ONG, false, 114.7, -4.6, 118.7, -4.6); Tuyen(118.7, -4.6, 270, 8.8, "VAN_KHOA", 3.2);
        }

        void TuDien()
        {
            Dat("TU_BOM", 82.95, 10.1, 0); So(93.8, 25.1, 5);
            Net(DIEN, false, 82.95, 34.3, 82.95, 43.3, 166, 43.3); MuiTen(DIEN, 166, 43.3, 0); Viet(94, 38.4, "Tín hiệu kết nối vào tủ trung tâm báo cháy");
            for (int i = 0; i < 3; i++)
            {
                double x = 80.4 + 2.55 * i, y = -43.4 - 15 * i; // cảm biến mực nước
                Net(DIEN, false, x, 10.1, x, y); Net(DIEN, false, x - 0.7, y - 0.7, x + 0.7, y + 0.7);
            }
            Viet(48, -72.4, "Cảm biến mực nước"); ChiDan(1.2, 48, -73.4, 84, -73.4, 85.2, -73.4);
        }

        /// Tuyến ra: qua van báo động ở trên (chồng cao dần), qua van cổng ở dưới (thấp dần). Trả mép dưới của bảng ký hiệu.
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
                else Tuyen(XG, y, 0, X_RA - XG, r.BaoDong ? "VAN_GIAM_SAT" : "VAN_CONG", 8.95);
                MuiTen(ONG, X_RA, y, 0);
                if (r.BaoDong) Dat("VAN_BAO_DONG", 222.7 + GIAN, y, -90);
                Viet(232.5 + GIAN, y + 0.8, Dn(r.Dn, r.TuChon)); Viet(232.1 + GIAN, y - 5.5, r.Ten);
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
            double yt = Math.Min(-52, yRaCuoi - 18), dinh = Math.Max(30.3, yRaDau), x1 = 229.6 + GIAN, x2 = 240 + GIAN;
            Net(ONG, false, XG, yt - 4.5, XG, dinh);
            foreach (double y in new double[] { yt - 4.5, yt - 5, dinh, dinh + 0.5 }) Day(ONG, NET_ONG, XG - 0.9, y, XG + 0.9, y);
            Doc(XG + 2.3, (yRaCuoi + yt) / 2, Dn(s.DnGop, s.DayTuChon));
            Tuyen(194.15 + GIAN, -38.4, 0, XG - 194.15 - GIAN, "BINH_TICH_AP", 0); So(198.4 + GIAN, -43.2, 4);

            Net(ONG, false, XG, yt, x2, yt, x2, yt + 3.5); Dat("HONG_LAY", x2, yt + 3.5, 0);
            Tuyen(x1, yt + 6.6, 270, 6.6, "VAN_1_CHIEU", 3.6); Dat("HONG_TIEP_BOM", x1, yt + 6.6, 0);
            Viet(225.8 + GIAN, yt - 3.6, "DN" + DN_TIEP);
            string[] ten = { "Họng tiếp nước bơm PCCC", "Họng lấy nước PCCC" };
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
            Viet(158.5, 21.8, "Ra bể nước PCCC"); Viet(191.5 + GIAN, 27.2, "DN" + DN_XA); Viet(183.5 + GIAN, 17.2, "DN" + DN_XA);
            Viet(177 + GIAN, 11.6, "Van an toàn"); ChiDan(0, 177 + GIAN, 10.5, 195.96 + GIAN, 10.5, xa, 16);
            return yt;
        }

        void ChuThich()
        {
            string[] goi = { "Bơm điện", "Bơm bù áp", "Bơm diesel", "Bình tích áp 100L", "Tủ điều khiển máy bơm" };
            for (int i = 0; i < 5; i++) { So(162, -35.7 - 5.25 * i, i + 1); Viet(164.9, -36.95 - 5.25 * i, goi[i]); }
        }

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

        /// Bảng bơm song ngữ góc dưới trái (mép trên ở y), ghi chú bên phải bảng.
        void BangBom(BomChon b, double y)
        {
            double[] x = { 0, 19, 108, 137, 156 };
            double[] hang = { y, y - 5, y - 13.5, y - 18, y - 23, y - 28, y - 33 };
            Khung(x[0], hang[6], x[4], y);
            foreach (int i in new int[] { 1, 3, 4, 5 }) Net(KY, false, x[0], hang[i], x[4], hang[i]);
            Net(KY, false, x[2], hang[2], x[4], hang[2]);
            for (int i = 1; i < 4; i++) Net(KY, false, x[i], hang[1], x[i], hang[6]);
            Viet(2, y - 3.75, "FIRE PUMP LEVEL GROUND BƠM CHỮA CHÁY");
            string[] anh = { "LEGEND", "DESCRIPTION", "FLOWRATE", "HEAD" }, viet = { "KÍ HIỆU", "MÔ TẢ", "LƯU LƯỢNG", "CỘT ÁP" }, donVi = { "", "", "(L/s)", "(mcn)" };
            for (int i = 0; i < 4; i++)
            {
                double xc = (x[i] + x[i + 1]) / 2;
                if (i < 2) { Viet(x[i] + 2, y - 8.6, anh[i]); Viet(x[i] + 2, y - 12.7, viet[i]); }
                else { Giua(xc, y - 7.35, anh[i]); Giua(xc, y - 11.45, viet[i]); Giua(xc, y - 15.75, donVi[i]); }
            }
            string q = SoVn.VietGon(b.Q, 2), cot = SoVn.VietGon(b.H, 2);
            string[,] o = { { "EP-01", "MÁY BƠM ĐỘNG CƠ ĐIỆN (BƠM CHÍNH)", q, cot }, { "DP-01", "MÁY BƠM ĐỘNG CƠ DIESEL (BƠM DỰ PHÒNG)", q, cot }, { "JP-01", "MÁY BƠM BÙ ÁP", SoVn.VietGon(b.QBu, 2), SoVn.VietGon(b.HBu, 2) } };
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 4; j++) { double yc = hang[i + 3] - 2.5; if (j < 2) Viet(x[j] + 2, yc - 1.25, o[i, j]); else Giua((x[j] + x[j + 1]) / 2, yc, o[i, j]); }

            string[] gc = { "Ghi chú:", "- Van trên đường ống hút, ống đẩy là van có tín hiệu giám sát trạng thái đóng - mở.",
                "- DN có dấu * do máy tự chọn: nhỏ nhất đạt vận tốc ống hút ≤ " + SoVn.VietGon(TriSoTl.V_HUT, 1) + " m/s, ống đẩy ≤ " + SoVn.VietGon(TriSoTl.V_MAX, 1) + " m/s",
                "  (TCVN 7336:2021 B.1.9), ống đẩy không nhỏ hơn ống ra trục, ống ngoài nhà không nhỏ hơn", "  DN100: kiểm lại.",
                "- DN đường xả, mồi nước, cấp nước bể, họng tiếp nước, dung tích bình tích áp:", "  trị số thường dùng, chưa tính: kiểm lại." };
            for (int i = 0; i < gc.Length; i++) Viet(x[4] + 6, y - 3.75 - 4.7 * i, gc[i]);
        }

        static string Dn(int dn, bool tuChon) { return "DN" + (dn > 0 ? dn.ToString() : "?") + (tuChon ? "*" : ""); }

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
