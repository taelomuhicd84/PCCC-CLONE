using System;
using System.Collections.Generic;
using System.Globalization;

namespace TKPCCC.TinhToan.ThuyLuc
{
    /// Một tầng của sơ đồ nguyên lý: số đầu phun theo hướng, tủ, van báo động, công tắc dòng chảy đếm trên mặt bằng; DnVong = cỡ mạch vòng (0 = chưa biết, ghi "DN?").
    public class TangCc
    {
        public string Ten = "";
        public double Cot; // cao độ sàn, mm
        public int Len, Xuong, Ngang, Tu, Bd, Fs, DnVong;
        public int Osy, Xk, DhAp, Tiep; // van cổng OS&Y, van xả khí, đồng hồ áp, họng tiếp nước đếm trên mặt bằng: có thì vẽ đúng chỗ của mặt bằng
        public int Dau { get { return Len + Xuong + Ngang; } }
    }

    /// Số liệu sơ đồ nguyên lý trọn bộ. Bom = null: không có trạm bơm, chân trục ghi "TỪ TRẠM BƠM"; có Bom thì Bom.Ra[j] là tuyến ra của trục j.
    public class SoDoCc
    {
        public List<TangCc> Tang = new List<TangCc>(); // từ dưới lên
        public int[] Truc = { 100 };
        public int DnTreo = 65;        // vòng từ cỡ này thì tủ lấy nước từ vòng, nhỏ hơn thì từ trục: QCVN 10:2025/BCA H.2.15, khoá hn_ong_min của bo_tri_chuong_exit.json
        public int DnXa = 50, BdTram;  // BdTram = số van báo động đặt ở chân trục khi không vẽ trạm bơm, 0 = mỗi trục một van
        public double Buoc = 30;       // khoảng hai vạch tầng
        public bool GiamAp;
        public SoLieuBom Bom;

        /// Mọi tầng có đầu phun đều có van báo động riêng: van báo động vẽ ở nhánh tầng, không vẽ ở trạm.
        public bool BdTang { get { return Tang.Exists(t => t.Dau > 0) && !Tang.Exists(t => t.Dau > 0 && t.Bd == 0); } }

        /// Tủ treo dưới mạch vòng; số tủ nhiều nhất trên một nhánh cụt (0 = không có nhánh cụt). Hai trục, tầng chỉ có tủ: chia cho cả hai trục, QCVN 10:2025/BCA H.2.11.
        public bool Treo(TangCc t) { return t.Dau > 0 && t.DnVong >= DnTreo; }
        public bool HaiNhanh(TangCc t) { return Truc.Length == 2 && t.Dau == 0 && t.Tu > 1; }
        public int TuMotNhanh(TangCc t) { return Treo(t) ? 0 : HaiNhanh(t) ? (t.Tu + 1) / 2 : t.Tu; }

        /// Thay các tuyến lên trục của trạm bơm bằng Truc (van báo động ở trạm theo BdTang, BdTram); tuyến khác giữ nguyên. DN đẩy, góp máy tự chọn không nhỏ hơn trục.
        public void DatTruc(SoLieuBom s)
        {
            bool bd = Tang.Exists(t => t.Dau > 0) && !BdTang; s.Ra.RemoveAll(r => r.Truc);
            for (int j = 0; j < Truc.Length; j++)
            {
                RaBom r = new RaBom(); r.Ten = "Trục " + (j + 1); r.Dn = Truc[j]; r.Truc = true;
                r.BaoDong = bd && (BdTram == 0 || j < BdTram); r.MotChieu = bd && !r.BaoDong; s.Ra.Insert(j, r);
                if (s.DayTuChon && s.DnDay > 0) s.DnGop = s.DnDay = Math.Max(s.DnDay, r.Dn);
            }
            s.HutKhongNhoHonDay();
        }
    }

    /// Phần phân tầng nối vào bên phải sơ đồ cụm bơm: trục đứng, nhánh tầng, trục xả. Toạ độ mm in; (GocX; GocY) = chân trục 1 trên vạch tầng thấp nhất.
    public partial class HinhBom
    {
        public const double GocX = 300, GocY = 50;
        const double X_TEN = 288, BUOC_TRUC = 6, X_VAN = 316, X_CONG = 323, X1 = 332, X2 = 396, X_CHU = 401, X_TIEP = 334; // mép phải tên tầng; khoảng hai trục; van, công tắc dòng chảy của nhánh; hai mép mạch vòng; cột số lượng; ống họng tiếp nước lên vòng
        const double Y_TREN = 20.5, Y_DUOI = 14.5, Y_TU = 8.5, Y_TU_1 = 11.7, Y_TU_TRUC = 5.6, Y_TU_VONG = 9; // trên vạch sàn: cạnh trên, cạnh dưới mạch vòng, nhánh tủ từ trục cuối, từ trục 1, đầu tủ lấy nước từ trục, từ vòng
        const string SD = "PCCC_TT_SD_";

        // tỉ lệ ký hiệu ở phần phân tầng (trạm bơm dùng TI_LE)
        static readonly Dictionary<string, double> TI_LE_TANG = new Dictionary<string, double> {
            { "VAN_GIAM_SAT", 0.8 }, { "VAN_KHOA", 0.8 }, { "VAN_1_CHIEU", 0.8 }, { "CONG_TAC_DONG", 0.9 }, { "VAN_BAO_DONG", 0.45 }, { "DAU_LEN", 0.6 }, { "DAU_XUONG", 0.6 }, { "DAU_NGANG", 0.6 },
            { "TU_1", 0.4 }, { "VAN_GIAM_AP", 0.45 }, { "VAN_XA_KHI", 0.45 }, { "HONG_TIEP_TU", 0.6 }, { "DONG_HO", 0.7 } };
        const string XA = " XẢ VỀ HỐ GA GẦN NHẤT";

        public static HinhPhang Phang(SoDoCc s)
        {
            HinhBom b = new HinhBom();
            if (s.Bom != null) b.TramBom(s.Bom);
            int n = s.Truc.Length, duoi = s.Tang.FindIndex(t => t.Dau + t.Tu > 0), tiep = duoi >= 0 && s.Tang[duoi].Dau > 0 && s.Tang[duoi].Tiep > 0 ? duoi : -1; // tầng có họng tiếp nước vào thẳng mạch vòng
            // shortcut: họng tiếp nước chỉ vẽ vào vòng của tầng dưới cùng có thiết bị; họng nối vòng tầng trên thì vẫn vẽ vào trục, nâng khi gặp bản vẽ như vậy
            int[] dinh = new int[n]; double[] cao = new double[n]; // tầng cao nhất, cao độ cao nhất mỗi trục cấp tới
            for (int j = 0; j < n; j++) { dinh[j] = -1; cao[j] = GocY; }

            double rong = 0, xr = X_CHU + 1;
            foreach (TangCc t in s.Tang)
            {
                rong = Math.Max(rong, HinhPhang.RongChu(t.Ten, CAO));
                if (t.Dau > 0 && s.DnXa > 0) xr = Math.Max(xr, X_CHU + 1 + HinhPhang.RongChu("DN" + s.DnXa + XA, CAO));
                foreach (string q in DongDem(t)) xr = Math.Max(xr, X_CHU + 1 + HinhPhang.RongChu(q, CAO));
            }
            double xl = Math.Min(255, X_TEN - rong);
            for (int i = 0; i < s.Tang.Count; i++)
            {
                TangCc t = s.Tang[i]; double y = GocY + i * s.Buoc;
                if (t.Dau > 0) for (int j = 0; j < n; j++) { dinh[j] = i; cao[j] = y + (j == 0 ? Y_TREN : Y_DUOI); }
                if (t.Tu > 0 && !s.Treo(t)) for (int j = s.HaiNhanh(t) ? 0 : n - 1; j < n; j++) { dinh[j] = i; cao[j] = Math.Max(cao[j], y + (j < n - 1 ? Y_TU_1 : Y_TU)); }
            }
            bool[] xk = new bool[n]; b.ngon = new double[n]; // đỉnh trục có van xả khí thì nhô quá mạch vòng, không thì dừng ở nhánh trên cùng của nó
            for (int j = 0; j < n; j++) { xk[j] = dinh[j] < 0 || s.Tang[dinh[j]].Xk == 0; b.ngon[j] = !xk[j] ? cao[j] : dinh[j] < 0 ? GocY : GocY + dinh[j] * s.Buoc + Y_TREN + 2; }
            for (int i = 0; i < s.Tang.Count; i++)
            {
                TangCc t = s.Tang[i]; double y = GocY + i * s.Buoc;
                b.NetL("NHAN", false, xl, y, xr, y); b.NetL("NHAN", true, xl + 2.5, y, xl + 1, y + 2.5, xl + 4, y + 2.5);
                b.Chu("NHAN", xl + 5.5, y + 2.2, (t.Cot == 0 ? "±" : t.Cot > 0 ? "+" : "-") + Math.Abs(t.Cot / 1000).ToString("0.000", CultureInfo.InvariantCulture), -1);
                b.Chu("NHAN", xl, y - 2.4, t.Ten, -1);
                if (t.Dau > 0) b.VongTang(s, t, y);
                if (t.Tu > 0) b.TuTang(s, t, y, i == tiep);
                List<string> dem = DongDem(t);
                for (int q = 0; q < dem.Count; q++) b.Chu("GHI_CHU", X_CHU, y + Y_TREN - 4.2 * q, dem[q], -1);
            }
            for (int j = 0; j < n; j++) b.TrucDung(s, j, b.ngon[j], xk[j]);
            if (s.Bom == null) b.Chu("GHI_CHU", (GocX + XTruc(n - 1)) / 2, 19.6, "TỪ TRẠM BƠM", 0);
            if (tiep >= 0) // như mặt bằng: vào thẳng mạch vòng, sau cụm van
            {
                int dn = s.Tang[tiep].DnVong; double nua = KyHieuSd.Lay("VAN_1_CHIEU").Nua * TI_LE_TANG["VAN_1_CHIEU"];
                b.Ong(dn, X_TIEP, GocY + tiep * s.Buoc + Y_DUOI, X_TIEP, 44.5 + nua); b.Ky("VAN_1_CHIEU", X_TIEP, 44.5, 90); b.Ong(dn, X_TIEP, 44.5 - nua, X_TIEP, 36.5, 341, 36.5); b.Ky("HONG_TIEP_TU", 341, 36.5, 0);
                b.Chu("GHI_CHU", 346, 38.5, "HỌNG TIẾP NƯỚC CHO XE CHỮA CHÁY", -1);
            }
            else if (s.Tang.Exists(t => t.Tu > 0)) // QCVN 10:2025/BCA H.2.13: họng chờ tiếp nước ngoài nhà, tối thiểu DN65, có van một chiều
            {
                b.Ngang(65, 330, XTruc(n - 1), 36.5, new double[0], "VAN_1_CHIEU", 318.0); b.Ky("HONG_TIEP_TU", 330, 36.5, 0);
                b.Chu("GHI_CHU", 335, 38.5, "HỌNG TIẾP NƯỚC CHO XE CHỮA CHÁY", -1);
            }

            // bảng ký hiệu: chỉ ký hiệu có trên hình, thứ tự của trạm bơm trước
            List<string> ds = new List<string>(); foreach (string ten in BANG_KY_HIEU) if (b.h.Khoi.Exists(k => k.Ten == ten)) ds.Add(ten);
            foreach (KhoiPhang k in b.h.Khoi) if (TI_LE_TANG.ContainsKey(k.Ten) && !ds.Contains(k.Ten)) ds.Add(k.Ten);
            b.BangKyHieu(345, 30 - HANG * ds.Count - DAU, ds);
            b.Chu("TIEU_DE", s.Bom != null ? 215 : 347, b.h.Hop()[1] - 9, "SƠ ĐỒ NGUYÊN LÝ HỆ THỐNG CHỮA CHÁY BẰNG NƯỚC", 0).Cao = 5;
            foreach (KhoiPhang k in b.h.Khoi) { if (!LOP.ContainsKey(k.Ten) && TI_LE_TANG.ContainsKey(k.Ten)) k.Lop = MauSd.LopKhoi(k.Ten); b.KhaiLop(k.Lop); }
            foreach (NetPhang k in b.h.Net) b.KhaiLop(k.Lop);
            foreach (ChuPhang k in b.h.Chu) b.KhaiLop(k.Lop);
            return b.h;
        }

        static double XTruc(int j) { return GocX + j * BUOC_TRUC; }
        double[] ngon; // cao độ đỉnh mỗi trục: nhánh ngang chỉ vượt trục còn đi lên quá nó
        static string LopOng(int dn) { return SD + (dn > 0 ? "ONG_DN" + dn : "ONG_THIEU_DN"); }

        /// Nhánh vào (van giám sát + công tắc dòng chảy hoặc van báo động), mạch vòng, đầu phun, nhánh xả ở cuối vòng của một tầng; y = vạch sàn.
        void VongTang(SoDoCc s, TangCc t, double y)
        {
            int n = s.Truc.Length; bool kin = n == 2 || t.DnVong >= s.DnTreo || t.DnVong == 0; double yd = kin ? Y_DUOI : Y_TREN;
            for (int j = 0; j < n; j++)
            {
                string cong = !s.BdTang ? "CONG_TAC_DONG" : j < t.Bd ? "VAN_BAO_DONG" : "VAN_1_CHIEU"; double yn = y + (j == 0 ? Y_TREN : Y_DUOI);
                List<double> qua = new List<double>(); for (int q = j + 1; q < n; q++) if (ngon[q] > yn + 1e-6) qua.Add(XTruc(q));
                string osy = j < t.Osy - n ? "VAN_GIAM_SAT" : null; // van cổng thứ hai, sau van báo động
                if (s.BdTang && t.Fs > 0) Ngang(s.Truc[j], XTruc(j), X1, yn, qua.ToArray(), "VAN_GIAM_SAT", X_VAN - 3.5, cong, cong == "VAN_BAO_DONG" ? X_CONG - 7.1 : X_CONG - 4.6, "CONG_TAC_DONG", X_CONG, osy, X_CONG + 5.5); // tầng có cả hai: công tắc sau van
                else Ngang(s.Truc[j], XTruc(j), X1, yn, qua.ToArray(), "VAN_GIAM_SAT", X_VAN, cong, cong == "VAN_BAO_DONG" ? X_CONG - 2.5 : X_CONG, osy, X_CONG + 5.5);
            }
            Ong(t.DnVong, X1, y + Y_TREN, X2, y + Y_TREN);
            if (kin) { Ong(t.DnVong, X2, y + Y_TREN, X2, y + Y_DUOI, X1, y + Y_DUOI); if (n == 1) Ong(t.DnVong, X1, y + Y_DUOI, X1, y + Y_TREN); }
            Chu("CHU_DN", 384, y + Y_TREN + 2.2, t.DnVong > 0 ? "DN" + t.DnVong : "DN?", 0);

            double[] xs = { 338, 343, 364, 369 }; // tối đa bốn ký hiệu một cạnh, nhiều hơn thì "....."
            for (int canh = 0; canh < 2; canh++)
            {
                bool len = canh == 0; int so = len ? t.Len : t.Xuong + t.Ngang; double yc = y + (len ? Y_TREN : yd);
                for (int q = 0; q < Math.Min(so, 4); q++)
                {
                    bool ngang = !len && (t.Xuong == 0 || q == 3 && t.Ngang > 0);
                    Ky(len ? "DAU_LEN" : ngang ? "DAU_NGANG" : "DAU_XUONG", xs[q], yc, ngang ? -90 : 0);
                }
                if (so > 4) Chu("GHI_CHU", 353.5, yc + (len ? 1.8 : -1.8), ".....", 0);
            }
            if (t.Xk > 0) Ky("VAN_XA_KHI", X2, y + Y_TREN, 0);
            if (t.DhAp > 0) Ky("DONG_HO", X2 - 4, y + Y_TREN, 0);
            if (s.DnXa == 0) return;
            double nua = KyHieuSd.Lay("VAN_KHOA").Nua * TI_LE_TANG["VAN_KHOA"]; // xả ở chỗ xa nguồn nhất của vòng: TCVN 7336:2021 5.5.6, 5.5.7
            Ong(s.DnXa, X2, y + yd, X2, y + 9 + nua); Ky("VAN_KHOA", X2, y + 9, 90); Ong(s.DnXa, X2, y + 9 - nua, X2, y + 2.5); MuiTen(LopOng(s.DnXa), X2, y + 2.5, -90);
            Chu("CHU_DN", X_CHU, y + 3.4, "DN" + s.DnXa + XA, -1);
        }

        /// Tủ chữa cháy (vẽ tối đa ba): lấy nước từ mạch vòng của tầng (Treo), không thì từ trục cuối, hai trục mà tầng chỉ có tủ thì mỗi trục một nhánh.
        void TuTang(SoDoCc s, TangCc t, double y, bool tiep)
        {
            bool treo = s.Treo(t); int so = Math.Min(t.Tu, 3), cuoi = s.HaiNhanh(t) ? (so + 1) / 2 : so; double[] xs = { 378, 384, 390 };
            double yo = y + (treo ? Y_DUOI : Y_TU), yt = y + (treo ? Y_TU_VONG : Y_TU_TRUC);
            if (!treo) Ngang(50, XTruc(s.Truc.Length - 1), xs[cuoi - 1], yo, tiep ? new double[] { X_TIEP } : new double[0], "VAN_KHOA", 322.0);
            if (cuoi < so) Ngang(50, XTruc(0), xs[so - 1], y + Y_TU_1, ngon[1] > y + Y_TU_1 + 1e-6 ? new double[] { XTruc(1) } : new double[0], "VAN_KHOA", 322.0);
            for (int q = 0; q < so; q++)
            {
                double yn = q < cuoi ? yo : y + Y_TU_1;
                if (s.GiamAp)
                {
                    double yg = (yo + yt) / 2, nua = 2.475 * TI_LE_TANG["VAN_GIAM_AP"];
                    Ky("VAN_GIAM_AP", xs[q], yg, 0); Ong(50, xs[q], yn, xs[q], yg + nua); Ong(50, xs[q], yg - nua, xs[q], yt);
                }
                else Ong(50, xs[q], yn, xs[q], yt);
                Ky("TU_1", xs[q], yt, 0);
            }
        }

        /// Trục j từ tuyến ra của trạm bơm (không trạm: từ chân trục có van giám sát) lên yDinh; xk = đỉnh trục có van xả khí.
        void TrucDung(SoDoCc s, int j, double yDinh, bool xk)
        {
            double x = XTruc(j), y; int dn = s.Truc[j];
            if (s.Bom != null) { y = s.Bom.Ra[j].Y; Ong(dn, X_RA, y, x, y); }
            else
            {
                bool bd = s.Tang.Exists(t => t.Dau > 0) && !s.BdTang, motChieu = bd && s.BdTram > 0 && j >= s.BdTram;
                double nuaVan = KyHieuSd.Lay("VAN_GIAM_SAT").Nua * 0.8, nua1 = KyHieuSd.Lay("VAN_1_CHIEU").Nua * 0.8;
                Ky("VAN_GIAM_SAT", x, 26, 90); Ong(dn, x, 22, x, 26 - nuaVan); y = 26 + nuaVan;
                if (bd) { Ky(motChieu ? "VAN_1_CHIEU" : "VAN_BAO_DONG", x, motChieu ? 31.5 : 28.6, motChieu ? 90 : 0); Ong(dn, x, y, x, motChieu ? 31.5 - nua1 : 28.6); y = motChieu ? 31.5 + nua1 : 28.6 + DAI_VBD * TI_LE_TANG["VAN_BAO_DONG"]; }
            }
            Ong(dn, x, y, x, yDinh); if (xk) Ky("VAN_XA_KHI", x, yDinh, 0);
            Chu("CHU_DN", x - (j == 0 ? 2.2 : 3), 41.5, "DN" + (dn > 0 ? dn.ToString() : "?"), 0).Goc = Math.PI / 2;
        }
        internal const double DAI_VBD = 9.714; // dài thân van báo động (hai mặt bích) của ký hiệu, tính từ gốc; phần cao hơn là ống phụ

        /// Ống ngang xa -> xb ở cao độ y: ngắt ở hai mép ký hiệu (tên, x…), vượt bằng nét cầu ở các x trong qua.
        void Ngang(int dn, double xa, double xb, double y, double[] qua, params object[] kh)
        {
            const double R = 1; int d = xb > xa ? 1 : -1;
            List<double[]> cho = new List<double[]>(); // {đầu, cuối, 1 = nét cầu}
            for (int i = 0; i < kh.Length; i += 2)
            {
                if (kh[i] == null) continue;
                KhoiPhang k = Ky((string)kh[i], (double)kh[i + 1], y, 0); double nua = KyHieuSd.Lay(k.Ten).Nua * k.TiLe;
                if (k.Ten == "VAN_BAO_DONG") { k.Goc = -Math.PI / 2; cho.Add(new double[] { k.U, k.U + DAI_VBD * k.TiLe, 0 }); continue; }
                if (d < 0 && k.Ten == "VAN_1_CHIEU") k.Goc = Math.PI; // van khác giữ tay van phía trên
                cho.Add(new double[] { k.U - d * nua, k.U + d * nua, 0 });
            }
            foreach (double x in qua) cho.Add(new double[] { x - d * R, x + d * R, 1 });
            cho.Sort((a, b) => (d * a[0]).CompareTo(d * b[0]));
            NetPhang n = Ong(dn, xa, y);
            foreach (double[] c in cho)
            {
                n.Dinh.Add(new double[] { c[0], y, c[2] == 1 ? -d : 0 });
                if (c[2] == 1) n.Dinh.Add(new double[] { c[1], y, 0 }); else n = Ong(dn, c[1], y);
            }
            n.Dinh.Add(new double[] { xb, y, 0 });
        }

        static List<string> DongDem(TangCc t)
        {
            List<string> d = new List<string>();
            if (t.Len > 0) d.Add("ĐẦU PHUN HƯỚNG LÊN: " + t.Len);
            if (t.Xuong > 0) d.Add("ĐẦU PHUN HƯỚNG XUỐNG: " + t.Xuong);
            if (t.Ngang > 0) d.Add("ĐẦU PHUN HƯỚNG NGANG: " + t.Ngang);
            if (t.Tu > 0) d.Add("TỦ CHỮA CHÁY: " + t.Tu);
            return d;
        }

        void KhaiLop(string lop)
        {
            LopPhang p; if (h.Lop.ContainsKey(lop)) return;
            short mau; if (MAU.TryGetValue(lop, out mau)) { p = new LopPhang(); p.Mau = mau; h.Lop[lop] = p; return; }
            foreach (LoaiNet n in MauSd.Loai) if (n.Lop.TryGetValue(lop, out p)) { h.Lop[lop] = p; return; }
            throw new InvalidOperationException("Sơ đồ nguyên lý: layer " + lop + " không có trong MauSd.");
        }
        KhoiPhang Ky(string ten, double x, double y, int quay) { KhoiPhang k = Khoi(ten, x, y, TI_LE_TANG[ten]); k.Goc = quay * Math.PI / 180; return k; }
        NetPhang Ong(int dn, params double[] p) { NetPhang n = Net(LopOng(dn), false, p); n.Day = NET_ONG; return n; }
        void NetL(string lop, bool kin, params double[] p) { Net(SD + lop, kin, p); }
        ChuPhang Chu(string lop, double x, double y, string s, int can) { ChuPhang c = Giua(x, y, s); c.Can = can; c.Lop = SD + lop; return c; }
    }
}
