using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThuyLuc
{
    /// Một tuyến ra khỏi ống góp đẩy: BaoDong = qua cụm van báo động (sprinkler), không thì qua van cổng (họng, ngoài nhà).
    public class RaBom { public string Ten = ""; public int Dn; public bool BaoDong, TuChon; }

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
                    s.ThemRa("Ra hệ thống sprinkler" + (hg != null && !hg.Rieng ? " + họng nước" : "") + (nguon.Count > 1 ? " (trục " + (i + 1) + ")" : ""),
                        DnSat(m, nguon[i], false), kq.QNguon / nguon.Count, true, dv);
            }
            if (kq.ChiHong || (hg != null && hg.Rieng))
            {
                int dn = 0;
                foreach (int n in m.NutNguonHong) dn = Math.Max(dn, DnSat(m, n, true));
                if (dn == 0 && kq.ChiHong) dn = DnSat(m, m.NutNguon, true);
                s.ThemRa("Ra họng nước chữa cháy trong nhà", dn, kq.QVT, false, dv);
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
            return s;
        }

        void ThemRa(string ten, int dn, double q, bool baoDong, DauVaoMang dv)
        {
            RaBom r = new RaBom();
            r.Ten = ten; r.BaoDong = baoDong; r.TuChon = dn <= 0; r.Dn = dn > 0 ? dn : DnNho(q, TriSoTl.V_MAX, dv);
            Ra.Add(r);
        }

        static int DnSat(MangOng m, int nut, bool hong)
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

    public class NetBom { public string Lop; public double[] P; /* x1,y1,x2,y2… */ public bool Kin, To; /* To: tô đặc, 3–4 đỉnh */ }
    public class CungBom { public string Lop; public double X, Y, R, Tu, Den; /* độ, ngược chiều kim đồng hồ; 0–360 = tròn */ }
    public class ChuBom { public string Lop, Chu; public double X, Y, Cao, Goc; /* độ */ public bool Giua; /* X, Y là tâm chữ; không thì góc dưới trái */ }

    /// Sơ đồ nguyên lý cụm bơm: nét, cung, chữ theo đơn vị mm in (chữ thường cao 2,5), x sang phải, y lên. Bố cục theo hồ sơ mẫu của người dùng.
    public class HinhBom
    {
        public const double CAO = 2.5, X_TRAI = -35, X_BANG = 205;
        const double CAO_HANG = 11; // một hàng của bảng ký hiệu
        const int DN_XA = 50, DN_MOI = 25, DN_BE = 40, DN_TIEP = 80; // quy ước plugin theo hồ sơ mẫu (không có số tính)
        const string ONG = "PCCC_TT_SD_BOM_ONG", VAN = "PCCC_TT_SD_BOM_VAN", KHOA = "PCCC_TT_SD_BOM_KHOA", BOM = "PCCC_TT_SD_BOM_MAY", BE = "PCCC_TT_SD_BOM_BE",
            DIEN = "PCCC_TT_SD_BOM_DIEN", KY = "PCCC_TT_SD_BOM_KYHIEU", CHU = "PCCC_TT_SD_BOM_CHU"; // tiền tố PCCC_TT_SD: lần quét ống sau bỏ qua
        public static readonly Dictionary<string, short> MauLop = new Dictionary<string, short> { { ONG, 1 }, { VAN, 30 }, { KHOA, 4 }, { BOM, 3 }, { BE, 6 }, { DIEN, 42 }, { KY, 7 }, { CHU, 7 } };

        // ký hiệu nằm trên ống: nửa chiều dài (ống ngắt ở hai mép)
        static readonly Dictionary<string, double> NUA = new Dictionary<string, double> {
            { "giam_sat", 3 }, { "van_cong", 3 }, { "khoa", 2 }, { "mot_chieu", 2.2 }, { "an_toan", 2 }, { "mem", 2.8 }, { "y_loc", 0 }, { "dong_ho", 0 }, { "bom", 4 }, { "bom_bu", 3 }, { "bao_dong", 3 } };
        static readonly string[,] BANG_KY_HIEU = {
            { "giam_sat", "Van cổng có tín hiệu giám sát" }, { "bao_dong", "Van báo động" }, { "van_cong", "Van cổng" }, { "khoa", "Van khóa" }, { "mot_chieu", "Van một chiều" },
            { "an_toan", "Van an toàn" }, { "mem", "Khớp nối mềm" }, { "y_loc", "Y lọc" }, { "ro", "Rọ hút (luppe)" }, { "dong_ho", "Đồng hồ đo áp" }, { "cong_tac", "Công tắc áp lực" },
            { "binh", "Bình tích áp" }, { "tiep_nuoc", "Họng tiếp nước" } };

        public List<NetBom> Net = new List<NetBom>();
        public List<CungBom> Cung = new List<CungBom>();
        public List<ChuBom> Chu = new List<ChuBom>();
        public Dictionary<string, int> Dem = new Dictionary<string, int>(); // số ký hiệu đã vẽ ngoài bảng ký hiệu
        public double YTren = 58, YBang;                                     // mép trên cả hình; mép trên bảng BƠM CHỮA CHÁY đặt ở X_BANG

        public static BangKq Bang(BomChon b)
        {
            BangKq t = new BangKq();
            t.Ten = "BƠM CHỮA CHÁY"; t.Cot = new string[] { "KÍ HIỆU", "MÔ TẢ", "LƯU LƯỢNG (l/s)", "CỘT ÁP (mcn)" };
            string q = SoVn.VietGon(b.Q, 2), h = SoVn.VietGon(b.H, 2);
            t.Them(MucDat.ThongTin, "EP-01", "Máy bơm chữa cháy chính, động cơ điện", q, h);
            t.Them(MucDat.ThongTin, "DP-01", "Máy bơm chữa cháy dự phòng, động cơ diesel", q, h);
            t.Them(MucDat.ThongTin, "JP-01", "Máy bơm bù áp", SoVn.VietGon(b.QBu, 2), SoVn.VietGon(b.HBu, 2));
            return t;
        }

        // shortcut: luôn vẽ bể thấp hơn bơm (có rọ hút, đường mồi) như hồ sơ mẫu; bể cao hơn bơm thì người dùng xoá hai thứ đó, nâng cấp khi có hồ sơ mẫu kiểu ấy
        public static HinhBom Tao(SoLieuBom s)
        {
            HinhBom h = new HinhBom();
            double xg = 262, ra = 362;
            List<RaBom> tren = s.Ra.FindAll(delegate(RaBom r) { return r.BaoDong; }), duoi = s.Ra.FindAll(delegate(RaBom r) { return !r.BaoDong; });

            // bể
            h.Ve(BE, true, 0, -106, 190, -106, 190, -44, 0, -44);
            h.Ve(BE, true, 2, -104, 188, -104, 188, -46, 2, -46);
            h.Ve(BE, false, 2, -58, 188, -58);
            h.To(ONG, 158.8, -56, 161.2, -56, 160, -58); h.Viet(163, -56.8, "Mực nước");
            for (double x = 145; x < 180; x += 9) h.Ve(BE, false, x, -60, x + 2, -59.4, x + 4, -60.6, x + 6, -60);
            h.Viet(127, -82, "BỂ NƯỚC CHỮA CHÁY" + (s.Bom.VBe > 0 ? " " + SoVn.VietGon(s.Bom.VBe, 2) + " m³" : ""));
            h.Tuyen(ONG, X_TRAI, -52, 0, 73, "khoa", 57, "khoa", 71);
            h.Ve(KY, false, 38, -52, 42, -56); h.Tron(KY, 42.7, -56.8, 1);
            h.Viet(X_TRAI, -51, "Cấp nước vào bể"); h.Viet(X_TRAI, -55.8, "DN" + DN_BE); h.Viet(32, -49.5, "Van phao");

            // ba tuyến hút – bơm – đẩy
            string[] ten = { "EP-01", "JP-01", "DP-01" };
            for (int i = 0; i < 3; i++)
            {
                bool bu = i == 1;
                double y = -18 * i, xh = 100 + 7 * i, r = bu ? 3 : 4, xd = 200 + 2 * i;
                h.Ve(ONG, false, xh, -94, xh, y); h.KyHieu("ro", xh, -94, 0);
                h.Tuyen(ONG, xh, y, 0, xg - xh, "dong_ho", 145 - xh, "giam_sat", 155 - xh, "y_loc", 174 - xh, "mem", 183 - xh, bu ? "bom_bu" : "bom", 195 - xh, "mem", 210 - xh,
                    "mot_chieu", 218 - xh, "dong_ho", 236 - xh, "giam_sat", 246 - xh);
                h.Viet(117, y + 0.9, Dn(bu ? s.DnBu : s.DnHut, bu || s.HutTuChon));
                h.Viet(221.5, y + 0.9, Dn(bu ? s.DnBu : s.DnDay, bu || s.DayTuChon));
                h.So(188.5, y + 7.5, i + 1); h.Giua(CHU, 195, y - 6.4, ten[i], CAO, 0);
                h.Ve(DIEN, false, 195, y + r, 195, y + 7, xd, y + 7, xd, 24 + 3 * i, 100, 24 + 3 * i); // cáp từ tủ điều khiển
                // công tắc áp lực của từng bơm, trên ống góp
                double yc = i == 0 ? 9 : -12 - 17 * (i - 1);
                h.Ve(ONG, false, xg, yc, xg + 6, yc); h.KyHieu("cong_tac", xg + 6, yc, 0);
            }
            h.Ve(KY, false, 114, -100, 126, -100); h.Ve(KY, false, 124, -100, 124, -104); h.Viet(125.5, -103.3, "150");
            h.Ve(KY, false, 123.2, -100.8, 124.8, -99.2); h.Ve(KY, false, 123.2, -104.8, 124.8, -103.2);

            // ống thông hai tuyến hút EP, DP: vượt qua tuyến JP
            h.Tuyen(ONG, 164, 0, 270, 16.8, "giam_sat", 9); h.Cong(ONG, 164, -18, 1.2, 270, 450); h.Ve(ONG, false, 164, -19.2, 164, -36);
            h.Giua(CHU, 166.9, -27.5, Dn(s.DnHut, s.HutTuChon), CAO, 90);

            // mồi nước
            h.Ve(DIEN, false, 30, 12, 138, 12); h.Viet(30, 13, "ĐƯỜNG MỒI NƯỚC DN" + DN_MOI); h.Viet(30, 8.2, "nối từ hệ thống cấp nước");
            h.Tuyen(DIEN, 138, 12, 270, 12, "khoa", 6);
            h.Tuyen(DIEN, 133, 12, 270, 48, "khoa", 38);
            h.Ve(DIEN, false, 133, -7, 138, -7); h.Tuyen(DIEN, 138, -7, 270, 11, "khoa", 5.5);

            // tủ điều khiển, cảm biến mực nước, tín hiệu báo cháy
            h.Ve(KY, true, 78, 16, 100, 16, 100, 50, 78, 50);
            for (int i = 0; i < 3; i++) h.Tron(KY, 84 + 5 * i, 47, 0.7);
            h.Ve(KY, true, 85.5, 40.5, 92.5, 40.5, 92.5, 45, 85.5, 45); h.Cong(KY, 89, 41, 2.8, 20, 160); h.Ve(KY, false, 89, 41, 87.6, 43);
            string[] tu = { "Tủ điều khiển", "Bơm điện", "Bơm bù áp", "Bơm diesel" };
            for (int i = 0; i < 4; i++) h.Giua(CHU, 89, 36.5 - 5 * i, tu[i], 2, 0);
            h.So(104, 44, 5);
            for (int i = 0; i < 3; i++) { double x = 82 + 3 * i, y = -61 - 20 * i; h.Ve(DIEN, false, x, 16, x, y); h.Ve(DIEN, false, x - 1, y - 1, x + 1, y + 1); }
            h.Viet(48, -99.8, "Cảm biến mực nước"); h.Ve(KY, false, 48, -101, 88, -101);
            h.Ve(ONG, false, 89, 50, 89, 56, 160, 56); h.MuiTen(160, 56, 1); h.Viet(104, 51.5, "Tín hiệu kết nối vào tủ trung tâm báo cháy");

            // tuyến ra: sprinkler ở trên (chồng lên cao dần), họng ở dưới (thấp dần), dưới cùng là họng tiếp nước
            for (int i = 0; i < tren.Count; i++) h.VeRa(tren[i], xg, ra, 4 + 18 * (tren.Count - 1 - i));
            for (int i = 0; i < duoi.Count; i++) h.VeRa(duoi[i], xg, ra, -34 - 14 * i);
            if (tren.Count > 0)
            {
                double y2 = 4 + 18 * (tren.Count - 1) + 9;
                h.Ve(KY, true, 273, -4, 298, -4, 298, y2, 273, y2); h.Viet(273, y2 + 1.5, "CỤM VAN BÁO ĐỘNG");
                h.YTren = Math.Max(h.YTren, y2 + 6);
            }
            double yt = -34 - 14 * duoi.Count, dinh = Math.Max(38, 4 + 18 * tren.Count - 8), day = Math.Min(yt, -54) - 6;
            h.Tuyen(ONG, 300, yt, 180, 300 - xg, "mot_chieu", 12, "van_cong", 22); h.KyHieu("tiep_nuoc", 304.6, yt, 0);
            h.Viet(263.5, yt + 0.9, "DN" + DN_TIEP); h.Viet(312, yt - 1.2, "Họng tiếp nước từ xe chữa cháy");

            // ống góp, bình tích áp
            h.Ve(ONG, false, xg, day, xg, dinh);
            foreach (double y in new double[] { day, day - 1, dinh, dinh + 1 }) h.Ve(ONG, false, xg - 2, y, xg + 2, y);
            h.Giua(CHU, 259.6, -45, Dn(s.DnGop, s.DayTuChon), CAO, 90);
            h.Ve(ONG, false, 253.2, -54, xg, -54); h.KyHieu("binh", 250, -54, 0); h.So(250, -61.5, 4);

            // xả về bể qua van khoá (thử bơm) và van an toàn
            h.Tuyen(ONG, 212, 34, 0, xg - 212, "khoa", 44); h.MuiTen(212, 34, -1);
            h.Ve(ONG, false, 238, 34, 238, 26); h.Tuyen(ONG, 238, 26, 0, xg - 238, "an_toan", 8, "khoa", 18);
            h.Viet(216, 35, "Ra bể nước"); h.Viet(243, 35, "DN" + DN_XA); h.Viet(239.5, 21.5, "Van an toàn");

            string[] goi = { "Bơm điện EP-01", "Bơm bù áp JP-01", "Bơm diesel DP-01", "Bình tích áp", "Tủ điều khiển bơm" };
            for (int i = 0; i < 5; i++) { h.So(200, -52 - 6 * i, i + 1); h.Viet(204, -53.2 - 6 * i, goi[i]); }
            h.Giua(CHU, 95, -114, "SƠ ĐỒ NGUYÊN LÝ CỤM BƠM CHỮA CHÁY", 4, 0); h.Ve(KY, false, 36, -118, 154, -118);

            h.VeBangKyHieu(375, h.YTren);
            h.YBang = Math.Min(-86, day - 6);
            List<string> gc = new List<string>();
            gc.Add("Van trên đường ống hút, ống đẩy là van có tín hiệu giám sát trạng thái đóng - mở.");
            gc.Add("DN có dấu * do máy tự chọn: nhỏ nhất đạt vận tốc ống hút ≤ " + SoVn.VietGon(TriSoTl.V_HUT, 1) + " m/s, ống đẩy ≤ " + SoVn.VietGon(TriSoTl.V_MAX, 1) + " m/s (TCVN 7336:2021 B.1.9),");
            gc.Add("ống đẩy không nhỏ hơn ống ra trục, ống ngoài nhà không nhỏ hơn DN100: kiểm lại.");
            gc.Add("DN đường xả, mồi nước, cấp nước bể, họng tiếp nước: trị số thường dùng, chưa tính: kiểm lại.");
            gc.Add("Bơm dự phòng có lưu lượng, cột áp không nhỏ hơn bơm chính (QCVN 10:2025/BCA H.3.1; TCVN 7336:2021 5.8.2).");
            gc.Add("Bơm dự phòng dùng động cơ đốt trong: cho phép một nguồn điện (QCVN 10:2025/BCA H.3.2).");
            gc.Add("Trạm bơm có từ 02 máy bơm chữa cháy trở lên: ít nhất 2 đường ống hút (QCVN 10:2025/BCA H.3.1).");
            gc.Add("Bơm bù áp kèm bình tích áp dung tích ít nhất 40 lít (TCVN 7336:2021 5.7.4).");
            h.Viet(0, -126, "Ghi chú:");
            for (int i = 0; i < gc.Count; i++) h.Viet(0, -131 - 4.5 * i, (i == 2 ? "  " : "- ") + gc[i]);
            return h;
        }

        static string Dn(int dn, bool tuChon) { return "DN" + (dn > 0 ? dn.ToString() : "?") + (tuChon ? "*" : ""); }

        void VeRa(RaBom r, double xg, double ra, double y)
        {
            if (r.BaoDong) Tuyen(ONG, xg, y, 0, ra - xg, "giam_sat", 279 - xg, "bao_dong", 290 - xg);
            else Tuyen(ONG, xg, y, 0, ra - xg, "van_cong", 279 - xg);
            MuiTen(ra, y, 1);
            Viet(301, y + 0.9, Dn(r.Dn, r.TuChon)); Viet(301, y - 3.9, r.Ten);
        }

        void VeBangKyHieu(double x, double y)
        {
            int n = BANG_KY_HIEU.GetLength(0);
            double x2 = x + 85, xc = x + 22, day = y - 8 - CAO_HANG * n;
            Ve(KY, true, x, day, x2, day, x2, y, x, y); Ve(KY, false, xc, day, xc, y);
            Giua(CHU, x + 11, y - 4, "KÝ HIỆU", CAO, 0); Giua(CHU, (xc + x2) / 2, y - 4, "GIẢI THÍCH KÝ HIỆU", CAO, 0);
            Dictionary<string, int> giu = Dem; Dem = new Dictionary<string, int>();
            for (int i = 0; i < n; i++)
            {
                double yt = y - 8 - CAO_HANG * i; string l = BANG_KY_HIEU[i, 0];
                Ve(KY, false, x, yt, x2, yt);
                KyHieu(l, x + 11, yt - CAO_HANG / 2 + (l == "dong_ho" || l == "cong_tac" ? -4 : l == "ro" ? 3 : l == "bao_dong" ? -0.6 : 0), 0);
                Viet(xc + 3, yt - CAO_HANG / 2 - CAO / 2, BANG_KY_HIEU[i, 1]);
            }
            Dem = giu;
        }

        /// Ống thẳng dài L từ (x, y) theo hướng quay (độ, bội 90), kh = "ký hiệu", khoảng cách từ đầu ống…; ống ngắt ở hai mép ký hiệu.
        void Tuyen(string lop, double x, double y, int quay, double L, params object[] kh)
        {
            double a = quay * Math.PI / 180, c = Math.Round(Math.Cos(a)), s = Math.Round(Math.Sin(a)), t = 0;
            for (int i = 0; i <= kh.Length; i += 2)
            {
                double tam = i < kh.Length ? Convert.ToDouble(kh[i + 1]) : L, nua = i < kh.Length ? NUA[(string)kh[i]] : 0;
                if (tam - nua > t) Ve(lop, false, x + c * t, y + s * t, x + c * (tam - nua), y + s * (tam - nua));
                if (i < kh.Length) KyHieu((string)kh[i], x + c * tam, y + s * tam, quay);
                t = tam + nua;
            }
        }

        /// Ký hiệu tại (x, y) là tâm trên ống (rọ hút: mép trên); quay (độ) xoay cả ký hiệu.
        void KyHieu(string loai, double x, double y, int quay)
        {
            int n; Dem.TryGetValue(loai, out n); Dem[loai] = n + 1;
            int net0 = Net.Count, cung0 = Cung.Count; // vẽ quanh gốc rồi xoay + dời
            switch (loai)
            {
                case "giam_sat": No(VAN, 3, 1.8); Ve(VAN, false, 0, 0, 0, 3); Ve(VAN, true, -1.2, 3, 1.2, 3, 1.2, 4.4, -1.2, 4.4); break;
                case "van_cong": No(ONG, 3, 1.8); Ve(ONG, false, 0, 0, 0, 3); Ve(ONG, false, -1.8, 3, 1.8, 3); break;
                case "khoa": No(KHOA, 2, 1.3); Ve(KHOA, false, 0, 0, 0, 1.8); Ve(KHOA, false, 0, 1.8, 1.6, 1.8); break;
                case "mot_chieu": Ve(ONG, false, -2.2, -1.8, -2.2, 1.8, 2.2, -1.8, 2.2, 1.8); break;
                case "an_toan": No(ONG, 2, 1.3); Ve(ONG, false, 0, 0, 0, 1, -0.8, 1.4, 0.8, 1.9, -0.8, 2.4, 0.8, 2.9, 0, 3.3, 0, 4.2); break;
                case "mem":
                    foreach (double d in new double[] { -2.8, 2 }) Ve(KY, true, d, -2.6, d + 0.8, -2.6, d + 0.8, 2.6, d, 2.6);
                    Ve(KY, false, -2, 2, -1, 1.5, 1, 1.5, 2, 2); Ve(KY, false, -2, -2, -1, -1.5, 1, -1.5, 2, -2); break;
                case "y_loc": Ve(ONG, false, -1.6, -1.6, -1.6, 1.6); Ve(ONG, false, 2.4, -1.6, 2.4, 1.6); Ve(ONG, false, -1, 0, 1.6, -2.6); Ve(ONG, false, 0.8, -3.4, 2.4, -1.8); break;
                case "dong_ho":
                    Ve(KY, false, 0, 0, 0, 1.2); Ve(KY, true, -0.9, 1.2, 0.9, 1.2, -0.9, 4, 0.9, 4); Ve(KY, false, 0, 4, 0, 4.8);
                    Tron(KY, 0, 6.5, 1.7); Ve(KY, false, -0.8, 5.7, 0.9, 7.4); break;
                case "bom": case "bom_bu": { double r = NUA[loai]; Tron(BOM, 0, 0, r); To(BOM, -r / 2, -r * 0.866, -r / 2, r * 0.866, r, 0); break; }
                case "bao_dong":
                    Ve(BOM, true, -3, -2, 3, -2, 3, 2, -3, 2); Ve(BOM, false, -3, -2, 3, 2); To(BOM, 0.2, 0.9, 1.2, -0.3, 3, 2);
                    Ve(BOM, false, -2, 2, -2, 4, -3.6, 4); Tron(BOM, -4.3, 4, 0.7); Ve(BOM, false, 2, 2, 2, 5, 0.6, 5); Tron(BOM, -0.1, 5, 0.7);
                    Ve(BOM, false, 0, -2, 0, -3.8, 2, -3.8); Tron(BOM, 2.7, -3.8, 0.7); break;
                case "cong_tac": Ve(ONG, false, 0, 0, 0, 2); Ve(ONG, true, -2.4, 2, 2.4, 2, 2.4, 6, -2.4, 6); Giua(CHU, x, y + 4, "SW", 1.6, 0); break;
                case "ro": Ve(ONG, false, -1.8, 0, 1.8, 0); Ve(ONG, true, -1.1, -1.4, 1.1, -1.4, 1.1, 0, -1.1, 0); To(ONG, -1.7, -6, 1.7, -6, 1.7, -1.4, -1.7, -1.4); break;
                case "binh": Tron(KY, 0, 0, 3.2); Tron(KY, 0, 0, 1.6); To(KY, 0, 0, 1.4, 0, 0, 1.4); To(KY, 0, 0, -1.4, 0, 0, -1.4); break;
                case "tiep_nuoc":
                    Ve(ONG, false, -4.6, 0, 4.6, 0);
                    foreach (double d in new double[] { -2.4, 2.4 }) { Tron(ONG, d, 0, 2); Ve(ONG, false, d, -2, d, 2); }
                    Cong(ONG, 0, 0, 3.6, 40, 140); break;
                default: throw new ArgumentException("ký hiệu lạ: " + loai);
            }
            double a = quay * Math.PI / 180, c = Math.Round(Math.Cos(a)), s = Math.Round(Math.Sin(a));
            for (int i = net0; i < Net.Count; i++)
                for (int j = 0; j < Net[i].P.Length; j += 2)
                { double u = Net[i].P[j], v = Net[i].P[j + 1]; Net[i].P[j] = x + c * u - s * v; Net[i].P[j + 1] = y + s * u + c * v; }
            for (int i = cung0; i < Cung.Count; i++)
            { CungBom g = Cung[i]; double u = g.X, v = g.Y; g.X = x + c * u - s * v; g.Y = y + s * u + c * v; g.Tu += quay; g.Den += quay; }
        }

        void No(string lop, double a, double b) { Ve(lop, true, -a, -b, -a, b, a, -b, a, b); } // thân van hình nơ
        void Ve(string lop, bool kin, params double[] p) { NetBom n = new NetBom(); n.Lop = lop; n.P = p; n.Kin = kin; Net.Add(n); }
        void To(string lop, params double[] p) { Ve(lop, true, p); Net[Net.Count - 1].To = true; }
        void Tron(string lop, double x, double y, double r) { Cong(lop, x, y, r, 0, 360); }
        void Cong(string lop, double x, double y, double r, double tu, double den) { CungBom c = new CungBom(); c.Lop = lop; c.X = x; c.Y = y; c.R = r; c.Tu = tu; c.Den = den; Cung.Add(c); }
        void Viet(double x, double y, string chu) { Giua(CHU, x, y, chu, CAO, 0); Chu[Chu.Count - 1].Giua = false; }
        void Giua(string lop, double x, double y, string chu, double cao, double goc) { ChuBom c = new ChuBom(); c.Lop = lop; c.X = x; c.Y = y; c.Chu = chu; c.Cao = cao; c.Goc = goc; c.Giua = true; Chu.Add(c); }
        void So(double x, double y, int so) { Tron(BOM, x, y, 2.3); Giua(CHU, x, y, so.ToString(), CAO, 0); }
        void MuiTen(double x, double y, int huong) { Ve(ONG, false, x - 3 * huong, y + 1.2, x, y, x - 3 * huong, y - 1.2); }
    }
}
