// Sơ đồ không gian chữa cháy theo khuôn hồ sơ mẫu người dùng giao 24/12/2026: trục đo, ống đỏ theo cao độ thật (kèo mái, giật cấp), ký hiệu là block, chữ DN,
// phòng bơm + bể, họng tiếp nước, bảng ký hiệu, thông số bơm, chi tiết tủ. File THUẦN: ra HinhPhang (m), CAD và ảnh PNG vẽ cùng một hình.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public partial class SoDoKg
    {
        class DoanVe { public double[] A, B; public int Dn; public string Cao = ""; /* " BOP +6.800", trống = không ghi */ }
        const string L = "PCCC_TT_SD_";
        const double DAY = 10; // trọng va chạm chữ – chữ: không bao giờ chấp nhận
        static readonly string[] THU_TU = { "HONG_TIEP_TU", "TU_1", "TU_2", "DAU_LEN", "DAU_XUONG", "DAU_NGANG", "VAN_GIAM_SAT", "CONG_TAC_DONG", "VAN_BAO_DONG", "VAN_1_CHIEU", "VAN_XA_KHI", "DONG_HO", "VAN_GIAM_AP", "VAN_KHOA", "HONG_TIEP_BOM", "HONG_LAY" };
        readonly HinhPhang h = new HinhPhang();
        readonly List<double[]> can = new List<double[]>(); // vật cản của chữ: {u1, v1, u2, v2, trọng}
        readonly List<DoanVe> dsVe = new List<DoanVe>(); readonly Dictionary<string, List<DoanVe>> tai = new Dictionary<string, List<DoanVe>>(); // nét ống trên hình, tra theo đầu mút
        readonly List<object[]> day = new List<object[]>(), dan = new List<object[]>(); // chờ ghi: dãy ống {đầu, cuối, DN}; chữ dẫn {điểm, các dòng}
        readonly MangOng m; readonly KetQuaMang kq; readonly PhepChieu pc; readonly Dictionary<int, double> nang; readonly double dzTang; readonly bool coKq;
        readonly double[][] uv; // toạ độ chiếu của nút
        bool tiepSp; // có họng tiếp nước của mạng chỉ có đầu phun
        string lopQu; // khác null: ống quy ước (không có trên mặt bằng) vẽ vào layer này thay cho ONG_DN*
        readonly string caoDo; readonly DauVaoMang dv; // caoDo: BOP / COP = ghi cao độ cạnh chữ DN (TL_SD_CAO_DO)
        double c;

        /// kq null / còn lỗi ⇒ chỉ vẽ mạng. caoChu: cao chữ DN (m); ≤ 0 ⇒ tự theo khổ mạng (ảnh thuyết minh). ghiKq: khoanh khu vực tính toán + tên nút. caoDo: "BOP" / "COP" = ghi cao độ đáy / tim ống so với sàn.
        public static HinhPhang Dung(MangOng m, KetQuaMang kq, DauVaoMang dv, PhepChieu pc, double dzTang, double caoChu, bool ghiKq = true, string caoDo = "")
        {
            return m == null || m.Doan.Count == 0 ? new HinhPhang() : new SoDoKg(m, kq, dv, pc, dzTang, caoChu, ghiKq, caoDo).h;
        }

        SoDoKg(MangOng m, KetQuaMang kq, DauVaoMang dv, PhepChieu pc, double dzTang, double caoChu, bool ghiKq, string caoDo)
        {
            this.m = m; this.kq = kq; this.pc = pc; this.dzTang = dzTang; this.dv = dv; this.caoDo = caoDo; coKq = kq != null && kq.Loi.Count == 0; ghiKq &= coKq;
            pc.TiLe = 1; pc.DichU = 0; pc.DichV = 0;
            nang = MoHinhThuyLuc.NangTang(m, dzTang);
            uv = new double[m.Nut.Count][];
            double[] b = { double.MaxValue, double.MaxValue, double.MinValue, double.MinValue };
            foreach (NutMang n in m.Nut)
            {
                uv[n.Id] = P(n.X, n.Y, Z(n));
                b[0] = Math.Min(b[0], uv[n.Id][0]); b[1] = Math.Min(b[1], uv[n.Id][1]); b[2] = Math.Max(b[2], uv[n.Id][0]); b[3] = Math.Max(b[3], uv[n.Id][1]);
            }
            c = caoChu > 0 ? caoChu : Math.Max(0.05, Math.Max((b[2] - b[0]) / 190, (b[3] - b[1]) / 170));
            SoLieuBom sl = coKq && dv != null ? SoLieuBom.Tu(m, kq, dv) : null; BomChon bom = sl == null ? null : sl.Bom;
            bool giamAp = bom == null || SoLieuBom.CanGiamAp(bom.H) || kq.DsTuVuot.Count > 0; // áp bơm ≤ 40 m.c.n (0,4 MPa) thì chỉ tủ thấp hơn bơm mới có thể quá áp

            int thieuDn; int soNoi = Ong(out thieuDn);
            bool coDau = false; NutMang tu = null;
            foreach (NutMang n in m.Nut)
                if (n.Loai == LoaiNut.DauPhun) { Dau(uv[n.Id], n.Huong); coDau = true; }
            List<int> nguon = DsNguon(); int dauCho = can.Count; List<object[]> cho = ChoTu(giamAp); int soCho = can.Count - dauCho;
            if (coDau) XaKhi(nguon);
            PhongBom(nguon, coDau && dv != null && dv.ViTriBdk == "nguon", sl);
            can.RemoveRange(dauCho, soCho); CacTu(cho, giamAp); tu = m.Nut.FindLast(n => n.Loai == LoaiNut.Hong); // sau đầu phun, trạm bơm: tủ chọn chỗ trống, tránh trục cấp
            TiepNuoc();         // sau trạm bơm, tủ: tránh trục cấp, tủ
            bool sprinkler = coDau && !(kq != null && kq.ChiHong);
            double[] may = ghiKq && kq.DauHoatDong.Count > 0 ? May(3 * c) : null;
            if (ghiKq) TenNut();
            if (m.Tang.FindAll(t => m.Nut.Exists(n => n.Tang == t.Chi)).Count > 1) NhanTang();
            ChuDn();
            TenOngDung();
            if (may != null)
            {
                ChuDan(may, ChuKhuVuc());
                double[] d = uv[kq.DauChuDao];
                ChuDan(new double[] { d[0], d[1] }, new string[] { "ĐẦU PHUN CHỦ ĐẠO", "q = " + SoVn.VietGon(kq.Q1, 3) + " l/s; P = " + SoVn.VietGon(kq.P1, 4) + " MPa" });
            }
            for (int i = dan.Count - 1; i >= 0; i--) ChuDan((double[])dan[i][0], (string[])dan[i][1]); // họng của trục đứng chật chỗ hơn họng cạnh trạm bơm: đặt trước

            // khung ngoài: bảng ký hiệu + thông số bơm ở trên, chi tiết tủ + tiêu đề ở dưới; mạng rộng mà chữ DN nhỏ thì khung to hơn chữ DN cho đọc được
            double[] k = h.Hop(); double e = Math.Max(c, (k[2] - k[0]) / 330);
            double[] g = KyHieu(k[0], k[3] + 5 * e, e, soNoi, thieuDn);
            if (bom != null) KhungBom(g[0] + 6 * e, g[1], e, bom);
            string td = "SƠ ĐỒ KHÔNG GIAN HỆ THỐNG CHỮA CHÁY " + (sprinkler ? "TỰ ĐỘNG SPRINKLER" : "VÁCH TƯỜNG");
            double um = (k[0] + k[2]) / 2, vd = k[1] - 6 * e, rong = HinhPhang.RongChu(td, 2.4 * e);
            if (tu != null && giamAp) um = Math.Max(um, ChiTietTu(k[0], k[1] - 4 * e, e, tu, dv) + 4 * e + rong / 2);
            Chu(um, vd, 2.4 * e, 0, 0, td, "TIEU_DE", 4);
            Net("TIEU_DE", 4, 0, false, um - rong / 2, vd - 2 * e, um + rong / 2, vd - 2 * e);
        }

        // ===== mạng =====
        double Z(NutMang n) { return n.Z + MoHinhThuyLuc.Nang(nang, n.Tang); }
        double[] P(double x, double y, double z) { double u, v; pc.Chieu(x, y, z, out u, out v); return new double[] { u, v }; }

        // " BOP +6.800": cao độ đáy (BOP) hoặc tim (COP) ống nằm ngang từ DN65 so với sàn của tầng; z: m tuyệt đối
        string ChuCao(DoanMang d, double z1, double z2)
        {
            if (caoDo != "BOP" && caoDo != "COP" || d.Dn < DN_CAO || Math.Abs(z1 - z2) > 1e-3) return "";
            TangQuet t = m.Tang.Find(x => x.Chi == m.Nut[d.Tu].Tang); double z = z1 - (t == null ? 0 : t.CaoSan);
            if (caoDo == "BOP")
            {
                HangB2 h = null; string cb; if (dv != null && !dv.HangOng.TryGetValue(d.Dn, out h)) h = Bang7336.OngTheoDn(dv.LoaiOng, d.Dn, out cb);
                if (h == null) return "";
                z -= h.Od / 2000;
            }
            return " " + caoDo + (z < 0 ? " -" : " +") + Math.Abs(z).ToString("0.000", System.Globalization.CultureInfo.InvariantCulture);
        }
        const int DN_CAO = 65; // chỉ ghi cao độ ống chính, như hồ sơ mẫu

        // đường vẽ của một đoạn {u, v, z m tuyệt đối}: theo Duong (gãy ở nóc, đoạn đứng ở chỗ giật cấp) hoặc thẳng giữa hai nút
        List<double[]> DuongVe(DoanMang d)
        {
            Func<double[], double, double[]> dinh = (p, z) => new double[] { p[0], p[1], z };
            List<double[]> r = new List<double[]>(); r.Add(dinh(uv[d.Tu], m.Nut[d.Tu].Z));
            double n = MoHinhThuyLuc.Nang(nang, m.Nut[d.Tu].Tang);
            for (int i = 0; d.Duong != null && i < d.Duong.Count; i++)
            {
                double[] p = P(d.Duong[i][0], d.Duong[i][1], d.Duong[i][2] + n);
                if (Dai(p, r[r.Count - 1]) > 1e-3 && (i < d.Duong.Count - 1 || Dai(p, uv[d.Toi]) > 1e-3)) r.Add(dinh(p, d.Duong[i][2]));
            }
            if (Dai(r[r.Count - 1], uv[d.Toi]) > 1e-9) r.Add(dinh(uv[d.Toi], m.Nut[d.Toi].Z));
            return r;
        }

        // trả số chỗ nối tầng vẽ nét đứt
        int Ong(out int thieuDn)
        {
            int noi = 0; thieuDn = 0;
            foreach (DoanMang d in m.Doan)
            {
                if (d.Khoa == MangOng.KHOA_NGUON_AO || d.NhanhHong) continue; // nhánh xuống tủ vẽ ở Tu()
                List<double[]> r = DuongVe(d);
                if (r.Count < 2) continue;
                if (d.Dn <= 0) thieuDn++;
                double keo = Math.Abs(MoHinhThuyLuc.Nang(nang, m.Nut[d.Tu].Tang) - MoHinhThuyLuc.Nang(nang, m.Nut[d.Toi].Tang));
                if (keo <= 0)
                {
                    for (int i = 1; i < r.Count; i++)
                    {
                        DoanVe s = new DoanVe(); s.A = r[i - 1]; s.B = r[i]; s.Dn = d.Dn; s.Cao = ChuCao(d, s.A[2], s.B[2]); dsVe.Add(s); can.Add(new double[] { s.A[0], s.A[1], s.B[0], s.B[1], 1 });
                        foreach (double[] p in new double[][] { s.A, s.B }) { string k = Khoa(p); if (!tai.ContainsKey(k)) tai[k] = new List<DoanVe>(); tai[k].Add(s); }
                    }
                    continue;
                }
                // phần nâng thêm giữa hai tầng không phải ống thật: nét đứt ở giữa
                double[] a = r[0], b = r[r.Count - 1]; double dai = Dai(a, b);
                double t = Math.Max(0.15, (1 - keo / dai) / 2), u1 = a[0] + (b[0] - a[0]) * t, v1 = a[1] + (b[1] - a[1]) * t, u2 = b[0] + (a[0] - b[0]) * t, v2 = b[1] + (a[1] - b[1]) * t;
                OngNet(d.Dn, a, D(u1, v1)); OngNet(d.Dn, D(u2, v2), b);
                Net("NOI_TANG", 1, 13, true, u1, v1, u2, v2);
                can.Add(new double[] { a[0], a[1], b[0], b[1], 1 }); if (d.Dn > 0) day.Add(new object[] { a, b, d.Dn });
                noi++;
            }
            HashSet<DoanVe> tham = new HashSet<DoanVe>();
            foreach (DoanVe s in dsVe) if (!tham.Contains(s)) OngNet(s.Dn, Day(s, false, tham).ToArray());
            return noi;
        }

        static string Khoa(double[] p) { return Math.Round(p[0], 3) + "|" + Math.Round(p[1], 3); }

        // dãy nét ống cùng DN nối tiếp từ s về hai phía. thang: chỉ nối nét thẳng hàng (để ghi chữ); không thì rẽ theo cả góc (một polyline liền)
        List<double[]> Day(DoanVe s, bool thang, HashSet<DoanVe> tham)
        {
            List<double[]> r = new List<double[]>(); r.Add(s.A); r.Add(s.B); tham.Add(s);
            for (int dau = 0; dau < 2; dau++)
            {
                while (true)
                {
                    double[] p = r[r.Count - 1], t = r[r.Count - 2]; string kp = Khoa(p); double l = Dai(t, p), hu = (p[0] - t[0]) / l, hv = (p[1] - t[1]) / l;
                    DoanVe noi = null, goc = null; int n = 0;
                    foreach (DoanVe d in tai[kp])
                    {
                        if (d.Dn != s.Dn || d.Cao != s.Cao) continue;
                        n++;
                        if (tham.Contains(d)) continue;
                        double[] q = Khoa(d.A) == kp ? d.B : d.A;
                        if (((q[0] - p[0]) * hu + (q[1] - p[1]) * hv) / Dai(p, q) > 0.9995) noi = d; else goc = d;
                    }
                    bool di = noi != null;
                    if (!di && !thang && n == 2) noi = goc;
                    if (noi == null) break;
                    tham.Add(noi);
                    double[] sau = Khoa(noi.A) == kp ? noi.B : noi.A;
                    if (di) r[r.Count - 1] = sau; else r.Add(sau); // thẳng hàng: kéo dài, không thêm đỉnh
                }
                r.Reverse();
            }
            return r;
        }

        NetPhang OngNet(int dn, params double[][] d)
        {
            double[] x = new double[2 * d.Length]; for (int i = 0; i < d.Length; i++) { x[2 * i] = d[i][0]; x[2 * i + 1] = d[i][1]; }
            NetPhang n = Net(lopQu ?? (dn > 0 ? "ONG_DN" + dn : "ONG_THIEU_DN"), (short)(dn > 0 || lopQu != null ? 1 : 30), dn >= 65 ? 30 : 13, false, x);
            n.Day = (dn >= 65 ? 0.4 : 0.2) * c;
            if (lopQu != null) for (int i = 1; i < d.Length; i++) can.Add(new double[] { d[i - 1][0], d[i - 1][1], d[i][0], d[i][1], 1 });
            return n;
        }

        // ống đứng từ v1 xuống v2, ngắt ở mép từng van; van = {tên, cao độ v của gốc ký hiệu}, từ trên xuống
        void OngDung(int dn, double u, double v1, double v2, params object[] van)
        {
            double v = v1, s = c / KyHieuSd.CHU;
            for (int i = 0; i < van.Length; i += 2)
            {
                string ten = (string)van[i]; double o = (double)van[i + 1]; KhoiSd k = KyHieuSd.Lay(ten); bool nam = k.Nua > 0 || ten == "CONG_TAC_DONG"; // van vẽ cho ống ngang ⇒ quay 90°; công tắc dòng chảy cắm cạnh ống, không ngắt ống
                OngNet(dn, D(u, v), D(u, o + s * (nam ? k.Nua : ten == "VAN_BAO_DONG" ? HinhBom.DAI_VBD : k.Hop[3]))); // ống phụ của van báo động cao hơn thân
                ChanKh(Kh(ten, u, o, nam ? Math.PI / 2 : 0, 1));
                v = o + s * (nam ? -k.Nua : k.Hop[1]);
            }
            OngNet(dn, D(u, v), D(u, v2));
            can.Add(new double[] { u, v1, u, v2, 1 });
        }

        // mỗi dãy thẳng ghi "DNxx" một lần, dãy dài thì lặp
        void ChuDn()
        {
            HashSet<DoanVe> tham = new HashSet<DoanVe>();
            foreach (DoanVe s in dsVe)
            {
                if (tham.Contains(s) || s.Dn <= 0) continue;
                List<double[]> r = Day(s, true, tham);
                if (s.Dn < 65 && Math.Abs(s.A[0] - s.B[0]) < 1e-6 && Dai(r[0], r[r.Count - 1]) < 6 * c) continue; // bậc của ống nhánh giật cấp: cỡ đã ghi ở khúc ngang
                day.Add(new object[] { r[0], r[r.Count - 1], s.Dn, s.Cao });
            }
            day.Sort(delegate(object[] x, object[] y) { return Dai((double[])y[0], (double[])y[1]).CompareTo(Dai((double[])x[0], (double[])x[1])); });
            HashSet<string> da = new HashSet<string>();
            foreach (object[] r in day) { string chu = "DN" + r[2] + (r.Length > 3 ? r[3] : ""); GhiDn((double[])r[0], (double[])r[1], chu, da.Add(chu)); }
        }

        // ===== thiết bị trên mạng =====
        void Dau(double[] p, int huong)
        {
            Kh(huong == 1 ? "DAU_LEN" : huong == 2 ? "DAU_NGANG" : "DAU_XUONG", p[0], p[1], 0, 1);
            can.Add(new double[] { p[0], p[1], huong == 2 ? p[0] + 2.2 * c : p[0], huong == 2 ? p[1] : p[1] + (huong == 1 ? 2.2 : -2.2) * c, 1.8 }); // quá ngưỡng của GhiDn: chữ DN không đè đầu phun
        }

        // tủ ở đáy ống thả đứng từ ống chính (cao thật, thấp quá thì kéo cho đủ chỗ), van giảm áp ở hai phần ba; ống thấp hơn tủ (đi ngầm): lật lên trên
        // ChoTu: gom tủ {nút, đỉnh ống thả, chiều thả (+ xuống), DN}, giữ chỗ cho ống thả và tủ để trạm bơm, ống xả tránh; CacTu: đặt thật
        List<object[]> ChoTu(bool giamAp)
        {
            List<object[]> cho = new List<object[]>();
            foreach (NutMang n in m.Nut)
            {
                if (n.Loai != LoaiNut.Hong) continue;
                double[] p = uv[n.Id]; double tha = 0; int dn = 0;
                foreach (int s in n.Ke)
                {
                    DoanMang d = m.Doan[s]; if (!d.NhanhHong) continue;
                    NutMang o = m.Nut[d.Khac(n.Id)]; dn = d.Dn; p = P(n.X, n.Y, Z(o)); tha = Z(o) - Z(n);
                    if (Dai(uv[o.Id], p) > 0.05 * c) OngNet(dn, uv[o.Id], p);
                }
                cho.Add(new object[] { n, p, (tha < 0 ? -1 : 1) * Math.Max(Math.Abs(tha), (giamAp ? 8 : 4) * c), dn });
            }
            cho.Sort(delegate(object[] x, object[] y) { int s = ((double[])y[1])[1].CompareTo(((double[])x[1])[1]); return s != 0 ? s : ((NutMang)x[0]).Id.CompareTo(((NutMang)y[0]).Id); }); // trên trước: tủ tầng trên nằm trên ống thả của tầng dưới
            double[] hop = KyHieuSd.Lay("TU_1").Hop; double nua = (hop[2] - hop[0]) * c / KyHieuSd.CHU / 2, cao = (hop[3] - hop[1]) * c / KyHieuSd.CHU;
            foreach (object[] x in cho)
            {
                double[] p = (double[])x[1]; double tha = (double)x[2], v = p[1] - tha, v2 = v - Math.Sign(tha) * cao;
                can.Add(new double[] { p[0], p[1], p[0], v, 1 }); can.Add(new double[] { p[0] - nua, v, p[0] + nua, v2, 3 }); can.Add(new double[] { p[0] - nua, v2, p[0] + nua, v, 3 });
            }
            return cho;
        }

        // tủ sát nhau (cặp tủ hai khoang, hai tầng lệch ít) thì dạt tủ sang bên, ống thả ở gần mép tủ, để ống của tủ này không xuyên hình tủ kia
        void CacTu(List<object[]> cho, bool giamAp)
        {
            double[] hop = KyHieuSd.Lay("TU_1").Hop; double s1 = c / KyHieuSd.CHU, rong = (hop[2] - hop[0]) * s1, cao1 = (hop[3] - hop[1]) * s1;
            for (int t = 0; t < cho.Count; t++)
            {
                double[] p = (double[])cho[t][1]; double tha = (double)cho[t][2], tot = double.MaxValue, them = 0, dat = 0; int dn = (int)cho[t][3]; bool len = tha < 0;
                for (int i = 0; i <= 80; i++) // ống, đầu phun cắt ngang tủ: kéo dài ống thả tới chỗ trống
                    for (int ben = 0; ben < 3; ben++)
                    {
                        double x = p[1] - tha - (len ? -i : i) * c, u = p[0] + (ben == 0 ? 0 : ben == 1 ? 0.42 : -0.42) * rong, d = 0.01 * i + (ben == 0 ? 0 : 0.3);
                        d += Cham(u, len ? x + cao1 / 2 : x - cao1 / 2, 0, rong + c, cao1 + 0.6 * c) + Cham(p[0], (p[1] + x) / 2, 0, 0.3 * c, Math.Abs(p[1] - x), 3); // ống thả chỉ tránh ký hiệu, khối phòng bơm
                        for (int k = t + 1; k < cho.Count && d < tot; k++) // ống thả của tủ chưa đặt còn đi qua cao độ này
                        {
                            double[] q = (double[])cho[k][1]; bool len2 = (double)cho[k][2] < 0;
                            if (Math.Abs(q[0] - u) < (rong + c) / 2 && (len2 ? q[1] < (len ? x + cao1 : x) : q[1] > (len ? x : x - cao1))) d += 1.5;
                        }
                        if (d < tot) { tot = d; them = i * c; dat = u; }
                    }
                tha += len ? -them : them; double v = p[1] - tha;
                OngDung(dn, p[0], Math.Max(p[1], v), Math.Min(p[1], v), giamAp ? new object[] { "VAN_GIAM_AP", p[1] - 0.68 * tha } : new object[0]);
                if (dn > 0) day.Add(new object[] { p, D(p[0], p[1] - (giamAp ? 0.5 : 1) * tha), dn });
                ChanKh(Kh("TU_1", dat, len ? v - hop[1] * s1 : v, 0, 1)); // gốc ký hiệu ở mép trên tủ
            }
        }

        // van xả khí ở điểm cao nhất của ống chính, xa nguồn nhất
        void XaKhi(List<int> nguon)
        {
            List<double[]> mb = m.VanMb.FindAll(x => x[3] > 0); // mặt bằng đã có van xả khí, đồng hồ áp: đặt đúng chỗ đó trên ống
            foreach (double[] x in mb)
            {
                double gan = double.MaxValue; double[] p = null, a1 = null, b1 = null;
                foreach (DoanMang d in m.Doan)
                {
                    NutMang a = m.Nut[d.Tu], b = m.Nut[d.Toi]; if (d.Khoa == MangOng.KHOA_NGUON_AO || d.NhanhHong || a.Tang != (int)x[2] || b.Tang != a.Tang) continue;
                    double dx = b.X - a.X, dy = b.Y - a.Y, l2 = dx * dx + dy * dy, t = l2 < 1e-9 ? 0 : Math.Max(0, Math.Min(1, ((x[0] - a.X) * dx + (x[1] - a.Y) * dy) / l2)), xa = Math.Abs(a.X + t * dx - x[0]) + Math.Abs(a.Y + t * dy - x[1]);
                    if (xa < gan) { gan = xa; p = P(a.X + t * dx, a.Y + t * dy, Z(a) + t * (Z(b) - Z(a))); a1 = uv[a.Id]; b1 = uv[b.Id]; }
                }
                if (p == null || gan >= 2) continue;
                // trên mặt bằng hai thứ sát nhau, ở đây ký hiệu to hơn nên đè nhau: trượt dọc ống tới chỗ trống gần nhất
                string ten = x[3] == 1 ? "VAN_XA_KHI" : "DONG_HO"; double[] hop = KyHieuSd.Lay(ten).Hop, cho = p; double s1 = c / KyHieuSd.CHU, dai = Dai(a1, b1), nhe = double.MaxValue;
                for (int i = 0; i <= 24; i++)
                {
                    double l = (i % 2 == 0 ? -1 : 1) * ((i + 1) / 2) * 0.5 * c; double[] q = dai < 1e-9 ? p : D(p[0] + l * (b1[0] - a1[0]) / dai, p[1] + l * (b1[1] - a1[1]) / dai);
                    if (i > 0 && (Dai(q, a1) > dai || Dai(q, b1) > dai)) continue; // ra ngoài đoạn ống
                    double d = Cham(q[0] + (hop[0] + hop[2]) / 2 * s1, q[1] + (hop[1] + hop[3]) / 2 * s1, 0, (hop[2] - hop[0]) * s1, (hop[3] - hop[1]) * s1, 3) + 0.01 * i; if (d < nhe) { nhe = d; cho = q; }
                }
                ChanKh(Kh(ten, cho[0], cho[1], 0, 1));
            }
            if (mb.Exists(x => x[3] == 1)) return;
            if (nguon.Count == 0) return;
            double[] g = uv[nguon[0]], tot = null; double cao = double.MinValue; List<double[]> ds = new List<double[]>();
            foreach (DoanMang d in m.Doan)
            {
                if (d.Dn < 65 || d.Khoa == MangOng.KHOA_NGUON_AO) continue;
                List<double[]> v = new List<double[]>(); double n = MoHinhThuyLuc.Nang(nang, m.Nut[d.Tu].Tang);
                if (d.Duong != null) foreach (double[] x in d.Duong) { double[] p = P(x[0], x[1], x[2] + n); v.Add(new double[] { p[0], p[1], x[2] + n }); }
                else foreach (int i in new int[] { d.Tu, d.Toi }) v.Add(new double[] { uv[i][0], uv[i][1], Z(m.Nut[i]) });
                foreach (double[] x in v) if (Dai(x, g) > c) { ds.Add(x); cao = Math.Max(cao, x[2]); }
            }
            foreach (double[] x in ds) if (x[2] > cao - 0.05 && (tot == null || Dai(x, g) > Dai(tot, g))) tot = x;
            if (tot != null) ChanKh(Kh("VAN_XA_KHI", tot[0], tot[1], 0, 1));
        }

        // họng tiếp nước từ xe: ở mỗi đầu ống có chữ chỉ trên bản vẽ; không có thì mạng tủ lấy góc phải nhất của ống chính; xuống thấp rồi lên van một chiều
        void TiepNuoc()
        {
            HashSet<int> coTu = new HashSet<int>(); Stack<int> cho = new Stack<int>(); // mọi nút thông với một tủ
            foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.Hong) cho.Push(n.Id);
            while (cho.Count > 0) { int i = cho.Pop(); if (coTu.Add(i)) foreach (int s in m.Nut[i].Ke) cho.Push(m.Doan[s].Khac(i)); }
            List<int> ds = new List<int>(m.TiepNuoc);
            if (ds.Count == 0)
            {
                int phai = -1;
                foreach (DoanMang d in m.Doan)
                    if (d.Dn >= 65 && d.Khoa != MangOng.KHOA_NGUON_AO) foreach (int i in new int[] { d.Tu, d.Toi }) if (coTu.Contains(i) && (phai < 0 || uv[i][0] > uv[phai][0])) phai = i;
                if (phai >= 0) ds.Add(phai);
            }
            lopQu = "ONG_VE_BOM"; List<double[]> da = new List<double[]>();
            foreach (int nut in ds)
            {
                int dn = SoLieuBom.DnSat(m, nut, true); if (m.TiepNuoc.Count == 0) dn = Math.Min(100, dn); /* nhánh vẽ sẵn trên mặt bằng thì ghi đúng cỡ đó */ bool tu = coTu.Contains(nut); tiepSp |= !tu;
                double u = 0, v = 0, u2 = 0, v2 = 0, tot = double.MaxValue;
                for (int i = 0; i < 24; i++) // nét, họng nào cũng ở chỗ trống: chạm ống khác trông như nối vào đó
                {
                    double ben = i % 2 == 0 ? 1 : -1, r = 1 + i / 2 % 4, a = uv[nut][0] + ben * 3 * r * c, b = uv[nut][1] - 1.7 * r * c, e = b - (12 + 5 * (i / 8)) * c, f = a + ben * 4.8 * c;
                    while (da.Exists(x => Math.Abs(x[0] - f) < 4.5 * c && Math.Abs(x[1] - e) < 9 * c)) f += ben * 4.8 * c; // hai họng cạnh nhau: họng sau đứng ra ngoài
                    double d = Cham(uv[nut][0] + 0.6 * (a - uv[nut][0]), uv[nut][1] + 0.6 * (b - uv[nut][1]), Math.Atan2(b - uv[nut][1], a - uv[nut][0]), 0.7 * Dai(D(a, b), uv[nut]), 0.3 * c)
                        + Cham(a, (b + e) / 2, 0, c, b - e) + Cham((a + f) / 2, e, 0, Math.Abs(f - a), c) + Cham(f, e + 4.5 * c, 0, 4.5 * c, 7 * c) + 0.1 * i;
                    if (d < tot) { tot = d; u = a; v = b; u2 = f; v2 = e; }
                }
                da.Add(D(u2, v2));
                OngNet(dn, uv[nut], D(u, v), D(u, v2), D(u2, v2), D(u2, v2 + 1.5 * c));
                if (dn > 0) day.Add(new object[] { D(u, v), D(u, v2), dn });
                HongXe("HONG_TIEP_TU", dn, u2, v2 + 1.5 * c, 1, "HỌNG TIẾP NƯỚC", tu ? "TỦ VÁCH TƯỜNG" : "SPRINKLER");
            }
            lopQu = null;
        }

        // van một chiều (nước từ họng xuống) rồi họng ở trên, gốc (u, v) là đầu ống
        void HongXe(string ten, int dn, double u, double v, double s, params string[] chu)
        {
            double nua = KyHieuSd.Lay("VAN_1_CHIEU").Nua * s * c / KyHieuSd.CHU, v1 = v + 2 * nua, v2 = v1 + 0.8 * c;
            ChanKh(Kh("VAN_1_CHIEU", u, v + nua, -Math.PI / 2, s));
            OngNet(dn, D(u, v1), D(u, v2));
            KhoiPhang k = Kh(ten, u, v2, 0, s); ChanKh(k);
            dan.Add(new object[] { D(u, v2 + 0.6 * KyHieuSd.Lay(ten).Hop[3] * k.TiLe), chu });
        }

        // batBuoc: chữ đầu tiên của cỡ này ⇒ ghi cả khi dãy ngắn hơn chữ
        void GhiDn(double[] a, double[] b, string chu, bool batBuoc)
        {
            double w = HinhPhang.RongChu(chu, c), l = Dai(a, b);
            if (l < w && !batBuoc) return;
            double g = Math.Atan2(b[1] - a[1], b[0] - a[0]);
            if (g > Math.PI / 2 + 0.05) g -= Math.PI; else if (g <= -Math.PI / 2 + 0.05) g += Math.PI; // ống gần đứng: luôn đọc từ dưới lên
            int n = Math.Max(1, (int)Math.Round(l / (30 * c)));
            for (int i = 0; i < n; i++)
            {
                double tot = double.MaxValue, ut = 0, vt = 0, giua = (i + 0.5) / n, xa = Math.Max(0, l / n - w) / 2;
                for (int j = 0; j <= 12; j++)
                    for (int ben = -1; ben <= 1; ben += 2) // hồ sơ mẫu: chữ sát dưới ống, ống đứng thì bên phải
                    {
                        double s = (j % 2 == 0 ? 1 : -1) * xa * ((j + 1) / 2) / 6, t = giua + s / l;
                        double u = a[0] + (b[0] - a[0]) * t - Math.Sin(g) * ben * 0.85 * c, v = a[1] + (b[1] - a[1]) * t + Math.Cos(g) * ben * 0.85 * c;
                        double d = Cham(u, v, g, w, 0.9 * c) + 0.03 * j + (ben > 0 ? 0.1 : 0);
                        if (d < tot) { tot = d; ut = u; vt = v; }
                    }
                int cach = chu.IndexOf(' ');
                if (tot < (batBuoc && i == 0 && cach < 0 ? DAY : 1.7)) { Chu(ut, vt, c, g, 0, chu, "CHU_DN", 3); ChanChu(ut, vt, g, w, c); }
                else if (cach > 0) GhiDn(D(a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n), D(a[0] + (b[0] - a[0]) * (i + 1) / n, a[1] + (b[1] - a[1]) * (i + 1) / n), chu.Substring(0, cach), batBuoc && i == 0); // không đủ chỗ cho cao độ: chỉ ghi cỡ
            }
        }

        void TenOngDung()
        {
            foreach (NutMang n in m.Nut)
            {
                if (n.Loai != LoaiNut.OngDung) continue;
                string t = MoHinhThuyLuc.TenOngDung(m, n);
                if (t != "" && !t.StartsWith("?")) DatCanh(uv[n.Id], t, 1.2 * c, "KHAC", 4);
            }
        }

        // tên nút: chỉ đường của bảng hồ sơ, từ đầu chủ đạo về nguồn; nút nối mang số không có trong bảng ⇒ không ghi
        void TenNut()
        {
            foreach (string t in TrinhBayTl.TenDuongChuDao(m, kq))
            {
                KqNut k = kq.Nut.Find(x => x.Nhan == t);
                if (k == null || k.Nut < 0 || k.Nut >= m.Nut.Count || uv[k.Nut] == null) continue;
                LoaiNut l = m.Nut[k.Nut].Loai;
                if ((l != LoaiNut.Thuong && l != LoaiNut.OngDung) || !char.IsDigit(t[0])) DatCanh(uv[k.Nut], t, 1.3 * c, "NUT", 7);
            }
        }

        // ===== khu vực tính toán =====
        string[] ChuKhuVuc() { return new string[] { "KHU VỰC TÍNH TOÁN THỦY LỰC", "S = " + SoVn.VietGon(kq.Stt, 2) + " m²; " + kq.N + " đầu phun" }; }
        // đám mây = bao lồi các đầu hoạt động nới r, viền cung đều; trả các đỉnh cung {u, v, u, v…}
        double[] May(double r)
        {
            List<double[]> ds = new List<double[]>();
            foreach (int i in kq.DauHoatDong)
                for (int j = 0; uv[i] != null && j < 12; j++) ds.Add(new double[] { uv[i][0] + r * Math.Cos(j * Math.PI / 6), uv[i][1] + r * Math.Sin(j * Math.PI / 6) });
            List<double[]> bao = BaoLoi(ds), dc = new List<double[]>();
            double p = 0; for (int i = 0; i < bao.Count; i++) p += Dai(bao[i], bao[(i + 1) % bao.Count]);
            int n = Math.Max(8, (int)Math.Round(p / (3.5 * c)));
            double di = 0; int k = 0;
            for (int i = 0; i < n; i++)
            {
                double s = p * i / n, l;
                while (s > di + (l = Dai(bao[k], bao[(k + 1) % bao.Count])) && k < bao.Count - 1) { di += l; k++; }
                double[] a = bao[k], b = bao[(k + 1) % bao.Count]; l = Dai(a, b); double t = (s - di) / l;
                dc.Add(D(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t));
            }
            return VienMay(dc);
        }

        // viền mây: cung lồi ra ngoài giữa các đỉnh cho sẵn, ngược chiều kim đồng hồ; trả {u, v, u, v…}
        double[] VienMay(List<double[]> dc)
        {
            NetPhang may = new NetPhang(); may.Kin = true; may.Lop = Lop("VUNG", 1, 25, false); int n = dc.Count; List<double> dinh = new List<double>();
            foreach (double[] x in dc) { may.Dinh.Add(new double[] { x[0], x[1], 0.5 }); dinh.Add(x[0]); dinh.Add(x[1]); }
            h.Net.Add(may);
            for (int i = 0; i < n; i++) can.Add(new double[] { dinh[2 * i], dinh[2 * i + 1], dinh[2 * ((i + 1) % n)], dinh[2 * ((i + 1) % n) + 1], 1 });
            return dinh.ToArray();
        }

        // ngược chiều kim đồng hồ (Andrew)
        static List<double[]> BaoLoi(List<double[]> ds)
        {
            ds.Sort(delegate(double[] a, double[] b) { int s = a[0].CompareTo(b[0]); return s != 0 ? s : a[1].CompareTo(b[1]); });
            List<double[]> r = new List<double[]>();
            for (int luot = 0; luot < 2; luot++)
            {
                int dau = r.Count;
                foreach (double[] p in ds)
                {
                    while (r.Count >= dau + 2 && (r[r.Count - 1][0] - r[r.Count - 2][0]) * (p[1] - r[r.Count - 2][1]) - (r[r.Count - 1][1] - r[r.Count - 2][1]) * (p[0] - r[r.Count - 2][0]) <= 0) r.RemoveAt(r.Count - 1);
                    r.Add(p);
                }
                r.RemoveAt(r.Count - 1); ds.Reverse();
            }
            return r;
        }

        // ===== chữ dẫn, chữ cạnh nút =====
        // chữ ở chỗ trống gần nhất quanh các điểm đích, gạch chân dòng đầu + mũi tên về đích gần nhất
        void ChuDan(double[] dich, string[] dong)
        {
            double cao = 1.6 * c, w = 0, um = 0, vm = 0;
            foreach (string s in dong) w = Math.Max(w, HinhPhang.RongChu(s, cao));
            double ho = dong.Length * 1.8 * cao, tot = double.MaxValue, ut = 0, vt = 0;
            for (int i = 0; i < dich.Length; i += 2) { um += dich[i] * 2 / dich.Length; vm += dich[i + 1] * 2 / dich.Length; }
            for (double r = 5 * c; r < 140 * c && tot > 0.5; r += 4 * c)
                for (int j = 0; j < 24; j++)
                {
                    double g = Math.PI / 4 + j * Math.PI / 12, u = um + r * Math.Cos(g) + Math.Sign(Math.Round(Math.Cos(g), 6)) * w / 2, v = vm + r * Math.Sin(g);
                    double d = Cham(u, v, 0, w + 2 * c, ho + c) + r / (400 * c) + (tranh != null && ChamVung(tranh, u, v, w + 2 * c, ho + c) ? DAY : 0)
                        + (nha != null && dich.Length > 2 && u + w / 2 > nha[0] && u - w / 2 < nha[2] && v + ho / 2 > nha[1] && v - ho / 2 < nha[3] ? 0.6 : 0) + (khungMb != null && (u - w / 2 < khungMb[0] || u + w / 2 > khungMb[2] || v - ho / 2 < khungMb[1] || v + ho / 2 > khungMb[3]) ? 0.9 : 0); // chữ khu vực kéo ra ngoài nhà
                    if (d < tot && dich.Length == 2) // mũi tên không đè tên nút sát đích
                    {
                        double gm = Math.Atan2(v + ho / 2 - 1.75 * cao - vm, u - Math.Sign(u - um) * w / 2 - um);
                        d += Cham(um + 2 * c * Math.Cos(gm), vm + 2 * c * Math.Sin(gm), gm, 3 * c, 0.8 * c) >= DAY ? 1 : 0;
                        double ld = (u - Math.Sign(u - um) * w / 2 - um) / Math.Cos(gm) - 4 * c; // đường dẫn không gạch qua van, chữ, ký hiệu khác
                        if (ld > 0) d += Cham(um + (3.5 * c + ld / 2) * Math.Cos(gm), vm + (3.5 * c + ld / 2) * Math.Sin(gm), gm, ld, 0.1 * c, 2) > 0 ? 0.5 : 0;
                    }
                    if (d < tot) { tot = d; ut = u; vt = v; }
                }
            for (int i = 0; i < dong.Length; i++) Chu(ut - w / 2, vt + ho / 2 - (i + 0.5) * 1.8 * cao, cao, 0, -1, dong[i], "GHI_CHU", 7);
            ChanChu(ut, vt, 0, w, ho);
            double vg = vt + ho / 2 - 1.75 * cao, ug = um < ut ? ut - w / 2 : ut + w / 2, gan = double.MaxValue, ud = 0, vd = 0;
            for (int i = 0; i < dich.Length; i += 2) { double d = Dai(new double[] { ug, vg }, new double[] { dich[i], dich[i + 1] }); if (d < gan) { gan = d; ud = dich[i]; vd = dich[i + 1]; } }
            Net("GHI_CHU", 7, 0, false, um < ut ? ut + w / 2 : ut - w / 2, vg, ug, vg, ud, vd);
            can.Add(new double[] { ug, vg, ud, vd, DAY });
            double a = Math.Atan2(vg - vd, ug - ud), t = 1.8 * c;
            NetPhang mui = Net("GHI_CHU", 7, 0, false, ud, vd, ud + t * Math.Cos(a + 0.2), vd + t * Math.Sin(a + 0.2), ud + t * Math.Cos(a - 0.2), vd + t * Math.Sin(a - 0.2)); mui.Kin = mui.To = true;
        }

        // tên ngắn cạnh một điểm: 8 hướng × 3 khoảng cách, chỗ ít đè nhất; đè chữ khác thì bỏ
        void DatCanh(double[] p, string chu, double cao, string lop, short mau)
        {
            double w = HinhPhang.RongChu(chu, cao), tot = DAY, ut = 0, vt = 0;
            for (int r = 1; r <= (nha == null ? 3 : 7); r++)
                for (int j = 0; j < 8; j++)
                {
                    double g = Math.PI / 4 + j * Math.PI / 4, u = p[0] + Math.Cos(g) * (w / 2 + 0.6 * r * cao), v = p[1] + Math.Sin(g) * (0.5 + 0.6 * r) * cao;
                    double d = Cham(u, v, 0, w, cao) + 0.3 * r + 0.01 * j;
                    if (d < tot) { tot = d; ut = u; vt = v; }
                }
            if (tot >= DAY) return;
            Chu(ut, vt, cao, 0, 0, chu, lop, mau); ChanChu(ut, vt, 0, w, cao);
        }

        void NhanTang()
        {
            foreach (TangQuet t in m.Tang)
            {
                double[] trai = null, phai = null;
                foreach (NutMang n in m.Nut)
                    if (n.Tang == t.Chi) { if (trai == null || uv[n.Id][0] < trai[0]) trai = uv[n.Id]; if (phai == null || uv[n.Id][0] > phai[0]) phai = uv[n.Id]; }
                if (trai == null) continue;
                string chu = MoHinhThuyLuc.ChuTang(t).ToUpperInvariant();
                double cao = 1.8 * c, w = HinhPhang.RongChu(chu, cao), tot = double.MaxValue, ut = 0, vt = 0;
                for (int j = 0; j < 40; j++)
                {
                    double u = j % 2 == 0 ? trai[0] - 3 * c - w / 2 : phai[0] + 3 * c + w / 2, v = (j % 2 == 0 ? trai[1] : phai[1]) + (j / 4 % 2 == 0 ? 1 : -1) * 3 * c * ((j / 2 + 1) / 2);
                    double d = Cham(u, v, 0, w + c, 2 * cao) + 0.02 * j;
                    if (d < tot) { tot = d; ut = u; vt = v; }
                }
                Chu(ut, vt, cao, 0, 0, chu, "NHAN", 7); Net("NHAN", 7, 0, false, ut - w / 2, vt - 0.9 * cao, ut + w / 2, vt - 0.9 * cao);
                ChanChu(ut, vt, 0, w, 2 * cao);
            }
        }

        // mọi chỗ nước vào mạng; chỗ thứ 2, 3… của mạng sprinkler không mang LoaiNut.Nguon, chỉ nhận ra qua cạnh ảo nối về nguồn thứ nhất
        List<int> DsNguon()
        {
            List<int> nguon = new List<int>();
            if (m.NutNguon >= 0) nguon.Add(m.NutNguon);
            foreach (int s in m.NutNguonHong) if (!nguon.Contains(s)) nguon.Add(s);
            foreach (DoanMang d in m.Doan) if (d.Khoa == MangOng.KHOA_NGUON_AO) { int s = nguon.Contains(d.Tu) ? d.Toi : d.Tu; if (!nguon.Contains(s)) nguon.Add(s); }
            return nguon;
        }

        // ===== phòng bơm + bể: khối quy ước ngoài mặt bằng, phía trục −x hoặc −y gần nguồn hơn (luôn ở phía trước hình) =====
        void PhongBom(List<int> nguon, bool baoDong, SoLieuBom sl)
        {
            if (nguon.Count == 0) return;
            double[] b = { double.MaxValue, double.MaxValue, double.MinValue, double.MinValue }; double z0 = double.MaxValue;
            // mọi toạ độ ở đây theo mặt bằng đã xoay
            double[][] xy = m.Nut.ConvertAll(n => { double x, y; pc.Quay(n.X, n.Y, out x, out y); return D(x, y); }).ToArray(); double cx = Math.Cos(pc.Goc), sx = Math.Sin(pc.Goc);
            foreach (double[] n in xy) { b[0] = Math.Min(b[0], n[0]); b[1] = Math.Min(b[1], n[1]); b[2] = Math.Max(b[2], n[0]); b[3] = Math.Max(b[3], n[1]); }
            foreach (TangQuet t in m.Tang) z0 = Math.Min(z0, t.CaoSan + MoHinhThuyLuc.Nang(nang, t.Chi));
            double r = 8 * c, cao = 5 * c, tha = (baoDong ? 15 : 10) * c; // r: cạnh phòng bơm; tha: đoạn đứng đủ chỗ cho cụm van
            foreach (int s in nguon) z0 = Math.Min(z0, Z(m.Nut[s]) - tha - cao);
            double z1 = z0 + cao;
            double[] g = xy[nguon[0]];
            bool theoX = g[0] - b[0] < g[1] - b[1] - 0.5; // ở góc: về phía trước bên phải như hồ sơ mẫu
            double mep = theoX ? b[0] : b[1], q = theoX ? g[1] : g[0]; double sg = q <= (theoX ? b[1] + b[3] : b[0] + b[2]) / 2 ? 1 : -1; // bể, ống họng xe chạy về phía mạng còn dài
            Func<double, double, double, double[]> T = delegate(double i, double j, double z) { if (!theoX) { double t = i; i = j; j = t; } return P(i * cx - j * sx, i * sx + j * cx, z); }; // i: hướng ra ngoài, j: dọc mép
            // chỗ phòng bơm + bể: gần mạng nhất mà không đè tủ, ống
            double p = 0, tot = double.MaxValue, sg0 = sg;
            for (int k = 0; k < 16; k++)
            {
                double pk = mep - (16 + 4.5 * (nguon.Count - 1) + 4 * (k / 2)) * c, sk = k % 2 == 0 ? sg0 : -sg0, x = CheKhoi(T, pk - r / 2 - 8 * c, pk + r / 2, q - sk * r / 2, q + sk * 40 * c, z0, z1 + 5 * c) + 0.4 * k;
                if (x < tot) { tot = x; p = pk; sg = sk; }
            }
            lopQu = "ONG_VE_BOM";
            int cut = m.Xa.Count > 0 ? m.Xa[0] : m.Nut.FindIndex(n => n.Ke.Count == 1 && (n.Loai == LoaiNut.Thuong || n.Loai == LoaiNut.OngDung) && m.Doan[n.Ke[0]].Dn >= 50 && !nguon.Contains(n.Id) && !m.TiepNuoc.Contains(n.Id)
                && nguon.Exists(s => m.Nut[s].Tang == n.Tang && Math.Abs(xy[s][0] - xy[n.Id][0]) + Math.Abs(xy[s][1] - xy[n.Id][1]) <= 3));
            HashSet<int> coBd = new HashSet<int>(); // đường cấp có SPR_VAN_BD trên mặt bằng; đường còn lại là van một chiều (cum_van "av")
            if (baoDong && nguon.Count > 0) foreach (double[] x in m.VanBaoDong)
                {
                    int gan = nguon[0]; Func<int, double> xa = s => Math.Abs(m.Nut[s].X - x[0]) + Math.Abs(m.Nut[s].Y - x[1]) + (m.Nut[s].Tang == (int)x[2] ? 0 : 1e6);
                    foreach (int s in nguon) if (xa(s) < xa(gan)) gan = s;
                    coBd.Add(gan);
                }
            double[] xaO = null; double xaBen = 0; int xaDn = 0;
            for (int i = 0; i < nguon.Count; i++)
            {
                NutMang n = m.Nut[nguon[i]];
                RaBom ra = sl == null ? null : sl.Ra.Find(x => x.Nut.Contains(n.Id)); // cùng cỡ với tuyến ra trên sơ đồ nguyên lý bơm
                int dn = ra == null || ra.TuChon ? SoLieuBom.DnSat(m, n.Id, true) : ra.Dn; bool bd = baoDong && !m.NutNguonHong.Contains(n.Id);
                double io = mep - (3 + 4.5 * i) * c, j = xy[n.Id][theoX ? 1 : 0], je = i == 0 || (Math.Abs(j - q) <= r / 2 - c && Math.Abs(j - q) >= 1.2 * c) ? j : q + sg * 1.8 * c * i; // chỗ vào thứ 2 sát chỗ thứ nhất: đi thẳng song song
                double[] o = T(io, j, Z(n)), d1 = T(io, j, z1), d2 = T(p + r / 2, je, z1);
                OngNet(dn, uv[n.Id], o);
                if (bd && coBd.Count > 0 && !coBd.Contains(n.Id)) OngDung(dn, o[0], o[1], d1[1], "VAN_1_CHIEU", o[1] - 6 * c, "VAN_GIAM_SAT", o[1] - 9 * c);
                else if (bd && coBd.Count > 0 && m.VanMb.FindAll(x => x[3] == 0).Count > nguon.Count) OngDung(dn, o[0], o[1], d1[1], "VAN_GIAM_SAT", o[1] - 1.5 * c, "VAN_BAO_DONG", o[1] - 7 * c, "VAN_GIAM_SAT", o[1] - 9.5 * c); // mặt bằng có van cổng cả hai bên van báo động
                else if (bd) OngDung(dn, o[0], o[1], d1[1], "VAN_BAO_DONG", o[1] - 6 * c, "VAN_GIAM_SAT", o[1] - 9 * c);
                else OngDung(dn, o[0], o[1], d1[1], "CONG_TAC_DONG", o[1] - 2.6 * c, "VAN_GIAM_SAT", o[1] - 5.4 * c);
                if (je == j) OngNet(dn, d1, d2); else OngNet(dn, d1, T(io - 2 * c, j, z1), T(io - 2 * c, je, z1), d2);
                if (dn > 0) { day.Add(new object[] { je == j ? d1 : T(io - 2 * c, je, z1), d2, dn }); }
                if (i == 0) { xaO = o; xaBen = d2[0] > d1[0] ? -1 : 1; xaDn = Math.Min(TriSoTl.DN_XA_MIN, dn > 0 ? dn : TriSoTl.DN_XA_MIN); }
            }
            if (cut < 0 && xaO != null)
            {
                // ống xả rẽ ở phía mạng, trên cụm van: dưới van báo động, van một chiều thì nước của mạng không về tới (TCVN 7336:2021 5.5.7); ưu tiên phía không có ống về phòng bơm, tránh ống thả của tủ sát trục
                double vx = xaO[1] - 1.2 * c, ux = 0, it = double.MaxValue;
                for (int k = 0; k < 12; k++) { double x = xaO[0] + (k % 2 == 0 ? xaBen : -xaBen) * (5 + 1.5 * (k / 2)) * c, e = Cham(x, vx - 3.5 * c, 0, 3 * c, 7 * c) + 0.3 * k; if (e < it) { it = e; ux = x; } }
                OngNet(xaDn, D(xaO[0], vx), D(ux, vx)); XaCan(xaDn, ux, vx);
            }
            if (cut >= 0)
            {
                // ống xả vẽ sẵn trên mặt bằng (có chữ XẢ VỀ HỐ GA, không có chữ thì đầu cụt cạnh trục cấp): đi tiếp ra ngoài tới chỗ trống rồi hạ xuống
                double e0 = double.MaxValue, lx; double[] x1 = null, tr = uv[m.Doan[m.Nut[cut].Ke[0]].Khac(cut)], hu = D(uv[cut][0] - tr[0], uv[cut][1] - tr[1]); lx = Math.Max(1e-9, Dai(uv[cut], tr));
                for (int k = 0; k < 12; k++) { double[] x = D(uv[cut][0] + 1.5 * c * k * hu[0] / lx, uv[cut][1] + 1.5 * c * k * hu[1] / lx); double e = Cham(x[0], x[1] - 3.5 * c, 0, 3 * c, 7 * c) + 0.3 * k; if (e < e0) { e0 = e; x1 = x; } }
                int dx = m.Doan[m.Nut[cut].Ke[0]].Dn; if (Math.Abs(x1[0] - uv[cut][0]) > 1e-9) OngNet(dx, uv[cut], x1); XaCan(dx, x1[0], x1[1]);
            }
            // ống ra họng xe chạy sát mép bể
            double js = q + sg * r / 2, ih = p + r / 2 - 1.2 * c;
            double[] a1 = T(ih, js, z1), a2 = T(ih, q + sg * 30 * c, z1), a3 = T(ih, q + sg * 40 * c, z1);
            int dnTiep = sl != null && sl.DnTiep > 0 ? sl.DnTiep : 80; // cùng cỡ với sơ đồ nguyên lý bơm
            OngNet(dnTiep, a1, a3, D(a3[0], a3[1] + 1.5 * c)); OngNet(dnTiep, a2, D(a2[0], a2[1] + 0.8 * c));
            day.Add(new object[] { a1, a2, dnTiep });
            HongXe("HONG_TIEP_BOM", dnTiep, a2[0], a2[1] + 0.8 * c, 0.7, "HỌNG TIẾP NƯỚC", "TRẠM BƠM PCCC");
            KhoiPhang hl = Kh("HONG_LAY", a3[0], a3[1] + 1.5 * c, 0, 0.8); ChanKh(hl);
            dan.Add(new object[] { D(a3[0], a3[1] + 4 * c), new string[] { "HỌNG LẤY NƯỚC", "PCCC" } });
            lopQu = null;

            Hop3D(T, p - r / 2, p + r / 2, q - r / 2, q + r / 2, z0, cao, false);
            double i1 = p - r / 2 - 8 * c, i2 = p + r / 2 - 2.6 * c, j2 = q + sg * (r / 2 + 28 * c);
            Hop3D(T, i1, i2, js, j2, z0, cao, true);
            double[] t1 = T((i1 + i2) / 2, (js + j2) / 2, z1), t2 = T(p, q, z0);
            string be = (sl != null && sl.BeNgang ? "BỂ NƯỚC PCCC" : "BỂ NƯỚC NGẦM PCCC") + (sl == null ? "" : " " + SoVn.VietGon(sl.Bom.VBe, 2) + " m³"), ten = "PHÒNG BƠM PCCC";
            Chu(t1[0], t1[1], 1.3 * c, 0, 0, be, "PHONG_BOM", 7); ChanChu(t1[0], t1[1], 0, HinhPhang.RongChu(be, 1.3 * c), 1.3 * c);
            double wt = HinhPhang.RongChu(ten, 1.3 * c); int ben = Math.Sign(t2[0] - t1[0]); // tên phòng bơm ở phía không có bể, ngoài mép khối
            t2[0] += ben * (Math.Abs(T(p - r / 2, q - r / 2, 0)[0] - T(p + r / 2, q + r / 2, 0)[0]) / 2 + Math.Abs(T(p - r / 2, q + r / 2, 0)[0] - T(p + r / 2, q - r / 2, 0)[0]) / 2 + wt / 2 + c);
            Chu(t2[0], t2[1], 1.3 * c, 0, 0, ten, "PHONG_BOM", 7); ChanChu(t2[0], t2[1], 0, wt, 1.3 * c);
        }

        void XaCan(int dn, double u, double v)
        {
            OngDung(dn, u, v, v - 6 * c, "VAN_KHOA", v - 2.6 * c);
            Net("ONG_VE_BOM", 1, 13, false, u - 0.5 * c, v - 6.5 * c, u + 0.5 * c, v - 6.5 * c).Kin = true;
            foreach (double[] x in h.Net[h.Net.Count - 1].Dinh) x[2] = 1; // hai nửa cung: vòng tròn miệng xả
            dan.Add(new object[] { D(u, v - 6.5 * c), new string[] { "XẢ VỀ HỐ GA", "GẦN NHẤT" } });
        }

        // trọng vật cản nằm trong hình chiếu của khối (ô chữ nhật nghiêng theo cạnh j ôm tám góc)
        double CheKhoi(Func<double, double, double, double[]> T, double i1, double i2, double j1, double j2, double za, double zb)
        {
            double[] o = T(i1, j1, za), h1 = T(i1, j2, za); double g = Math.Atan2(h1[1] - o[1], h1[0] - o[0]), a0 = 1e99, a1 = -1e99, b0 = 1e99, b1 = -1e99;
            foreach (double i in new double[] { i1, i2 }) foreach (double j in new double[] { j1, j2 }) foreach (double z in new double[] { za, zb })
            {
                double[] x = T(i, j, z); double a = x[0] * Math.Cos(g) + x[1] * Math.Sin(g), b = x[1] * Math.Cos(g) - x[0] * Math.Sin(g);
                a0 = Math.Min(a0, a); a1 = Math.Max(a1, a); b0 = Math.Min(b0, b); b1 = Math.Max(b1, b);
            }
            double am = (a0 + a1) / 2, bm = (b0 + b1) / 2;
            return Cham(am * Math.Cos(g) - bm * Math.Sin(g), am * Math.Sin(g) + bm * Math.Cos(g), g, a1 - a0, b1 - b0);
        }

        // khoi: nét liền, bỏ ba cạnh khuất; ngam (bể ngầm): nét đứt, đủ mười hai cạnh như hồ sơ mẫu
        void Hop3D(Func<double, double, double, double[]> T, double i1, double i2, double j1, double j2, double z, double cao, bool ngam)
        {
            double[][] a = new double[4][], b = new double[4][];
            for (int k = 0; k < 4; k++) { double i = k == 0 || k == 3 ? i1 : i2, j = k < 2 ? j1 : j2; a[k] = T(i, j, z); b[k] = T(i, j, z + cao); }
            // góc đáy khuất: không phải góc trái nhất, phải nhất; trong hai góc còn lại là góc cao hơn trên hình
            int trai = 0, phai = 0, khuat = -1;
            for (int k = 1; k < 4; k++) { if (a[k][0] < a[trai][0]) trai = k; if (a[k][0] > a[phai][0]) phai = k; }
            for (int k = 0; !ngam && k < 4; k++) if (k != trai && k != phai && (khuat < 0 || a[k][1] > a[khuat][1])) khuat = k;
            Action<double[], double[], double> canh = delegate(double[] x, double[] y, double nang1)
            { Net(ngam ? "BE_NUOC" : "PHONG_BOM", 7, 0, ngam, x[0], x[1], y[0], y[1]); can.Add(new double[] { x[0], x[1], y[0], y[1], nang1 }); };
            for (int k = 0; k < 4; k++)
            {
                int n = (k + 1) % 4;
                canh(b[k], b[n], ngam ? 2 : DAY);
                if (k != khuat) canh(a[k], b[k], ngam ? 2 : DAY);
                if (k != khuat && n != khuat) canh(a[k], a[n], ngam ? 2 : DAY);
            }
        }

        // ===== khung ngoài =====
        string Nghia(string t)
        {
            if (t == "NOI_TANG") return "ỐNG ĐỨNG NỐI TẦNG (KÉO DÀI KHI VẼ)";
            if (t == "ONG_THIEU_DN") return "ĐOẠN ỐNG CHƯA CÓ ĐƯỜNG KÍNH";
            if (t == "HONG_TIEP_TU" && tiepSp) return "HỌNG TIẾP NƯỚC CHỮA CHÁY"; // tên của ký hiệu chỉ nói tủ vách tường
            double g = double.NaN;
            if (t.StartsWith("DAU_")) // K chung của các đầu cùng hướng, gpm như catalogue; nhiều cỡ thì không ghi
                foreach (NutMang n in m.Nut)
                    if (n.Loai == LoaiNut.DauPhun && (n.Huong == 1 ? "DAU_LEN" : n.Huong == 2 ? "DAU_NGANG" : "DAU_XUONG") == t)
                    {
                        double x = n.K / Bang7336.DoiK(1, "gpm");
                        if (double.IsNaN(x) || (!double.IsNaN(g) && Math.Abs(x - g) > 0.01 * g)) { g = double.NaN; break; }
                        g = x;
                    }
            foreach (double x in new double[] { 2.8, 4.2, 5.6, 8, 11.2, 14, 16.8, 19.6, 22.4, 25.2 }) if (Math.Abs(g - x) < 0.02 * x) g = x;
            return KyHieuSd.Lay(t).Nghia + (double.IsNaN(g) ? "" : ", K = " + SoVn.VietGon(g, 1));
        }

        // bảng ký hiệu: hai cặp cột KÝ HIỆU | TÊN THIẾT BỊ, chỉ thứ có trên sơ đồ; tủ, đầu phun có thêm ký hiệu mặt bằng. (u, v) góc dưới trái; trả {mép phải, mép trên}
        double[] KyHieu(double u, double v, double e, int soNoi, int thieuDn)
        {
            List<string> ds = new List<string>();
            foreach (string t in THU_TU) if (h.Khoi.Exists(k => k.Ten == t)) ds.Add(t);
            if (soNoi > 0) ds.Add("NOI_TANG");
            if (thieuDn > 0) ds.Add("ONG_THIEU_DN");
            if (ds.Count == 0) return D(u, v);
            int hang = (ds.Count + 1) / 2; double r1 = 16 * e, cao = 1.4 * e, ho = 6.5 * e, tren = v + (hang + 1) * ho, x = u;
            for (int j = 0; j * hang < ds.Count; j++)
            {
                double r2 = HinhPhang.RongChu("TÊN THIẾT BỊ", cao) + 3 * e;
                for (int i = j * hang; i < Math.Min(ds.Count, (j + 1) * hang); i++) r2 = Math.Max(r2, HinhPhang.RongChu(Nghia(ds[i]), cao) + 3 * e);
                Chu(x + r1 / 2, tren - ho / 2, cao, 0, 0, "KÝ HIỆU", "KY_HIEU", 7); Chu(x + r1 + r2 / 2, tren - ho / 2, cao, 0, 0, "TÊN THIẾT BỊ", "KY_HIEU", 7);
                for (int i = j * hang; i < Math.Min(ds.Count, (j + 1) * hang); i++)
                {
                    string t = ds[i], mb = t.StartsWith("DAU_") ? "MB_DAU" : t.StartsWith("TU_") ? "MB_" + t : ""; double y = tren - (i - j * hang + 1.5) * ho;
                    if (t == "NOI_TANG") Net("NOI_TANG", 1, 13, true, x + 3 * e, y, x + r1 - 3 * e, y);
                    else if (t == "ONG_THIEU_DN") OngNet(0, D(x + 3 * e, y), D(x + r1 - 3 * e, y));
                    else if (mb == "") KhO(t, x + r1 / 2, y, r1, ho, e);
                    else { KhO(mb, x + r1 / 4, y, r1 / 2, ho, e); KhO(t, x + 3 * r1 / 4, y, r1 / 2, ho, e); Net("KY_HIEU", 7, 0, false, x + r1 / 2, y - ho / 2, x + r1 / 2, y + ho / 2); }
                    Chu(x + r1 + 1.5 * e, y, cao, 0, -1, Nghia(t), "KY_HIEU", 7);
                }
                Net("KY_HIEU", 7, 0, false, x, v, x, tren); Net("KY_HIEU", 7, 0, false, x + r1, v, x + r1, tren);
                x += r1 + r2;
            }
            Net("KY_HIEU", 7, 0, false, x, v, x, tren);
            for (int i = 0; i <= hang + 1; i++) Net("KY_HIEU", 7, 0, false, u, v + i * ho, x, v + i * ho);
            return D(x, tren);
        }

        // ký hiệu đặt giữa ô w × ho, tâm (x, y), to quá thì thu cho vừa
        void KhO(string ten, double x, double y, double w, double ho, double e)
        {
            double[] b = KyHieuSd.Lay(ten).Hop; double s = Math.Min(e / KyHieuSd.CHU, 0.8 * Math.Min(w / (b[2] - b[0]), ho / (b[3] - b[1])));
            Kh(ten, x - s * (b[0] + b[2]) / 2, y - s * (b[1] + b[3]) / 2, 0, s * KyHieuSd.CHU / c);
        }

        // (u, tren): góc trên trái
        void KhungBom(double u, double tren, double e, BomChon b)
        {
            Func<double, double, string> qh = delegate(double q, double cot) { return "Q = " + SoVn.VietGon(q, 2) + " l/s; H = " + SoVn.VietGon(cot, 2) + " m.c.n"; };
            Func<string, string> thieu = delegate(string t) { return t == "" ? "" : " (" + t + ")"; }; string bom = qh(b.Q, b.H) + thieu(TrinhBayTl.ThieuBom(b, kq)), may = "+ 01 MÁY BƠM CHỮA CHÁY ĐỘNG CƠ ";
            List<string> ds = new List<string> { "THÔNG SỐ CỤM BƠM CHỮA CHÁY LỰA CHỌN DỰA VÀO KẾT QUẢ TÍNH TOÁN:", may + "ĐIỆN, LƯU LƯỢNG: " + bom, may + (b.DuPhongDien ? "ĐIỆN DỰ PHÒNG" : "DIESEL") + ", LƯU LƯỢNG: " + bom,
                may + "ĐIỆN BÙ ÁP, LƯU LƯỢNG: " + qh(b.QBu, b.HBu), "BỂ NƯỚC PCCC: V = " + SoVn.VietGon(b.VBe, 2) + " m³" + thieu(TrinhBayTl.ThieuBe(b, kq)) };
            if (!b.CoBu) ds.RemoveAt(3);
            double cao = 1.6 * e, w = 0, buoc = 2 * cao, v = tren - ds.Count * buoc - 2 * cao;
            foreach (string s in ds) w = Math.Max(w, HinhPhang.RongChu(s, cao));
            w += 4 * cao;
            NetPhang k = Net("THONG_SO_BOM", 7, 30, false, u, v, u + w, v, u + w, tren, u, tren); k.Kin = true;
            for (int i = 0; i < ds.Count; i++) Chu(u + 2 * cao, tren - cao - (i + 0.5) * buoc, cao, 0, -1, ds[i], "THONG_SO_BOM", 7);
        }

        // chi tiết lắp tủ góc dưới trái như hồ sơ mẫu; (u, v) góc trên trái, trả mép phải
        double ChiTietTu(double u, double v, double e, NutMang n, DauVaoMang dv)
        {
            int soTia = dv != null && dv.Hong != null ? Math.Max(1, dv.Hong.SoTia) : 1, dn = dv != null && dv.Hong != null ? dv.Hong.Dn : 50;
            double san = 0; foreach (TangQuet t in m.Tang) if (t.Chi == n.Tang) san = t.CaoSan;
            string[] ds = { "- MỖI TỦ HỘP VÁCH TƯỜNG BỐ TRÍ 1 VAN GIẢM ÁP", "ĐẢM BẢO ÁP SUẤT TẠI MỖI VỊ TRÍ < 0,4 MPa,", "BÁN KÍNH BẢO VỆ CỦA MỘT TỦ ĐẢM BẢO", soTia + " TIA NƯỚC PHUN TỚI 1 ĐIỂM CHÁY." };
            double cao = 1.4 * e, w = 0, s = 1.4 * e / KyHieuSd.CHU, vg = v - 8 * e, vt = v - 12 * e, ho = 27 * e + ds.Length * 2 * cao;
            foreach (string t in ds) w = Math.Max(w, HinhPhang.RongChu(t, cao));
            w += 3 * e; double x = u + 0.45 * w; KhoiSd g = KyHieuSd.Lay("VAN_GIAM_AP");
            Net("CHI_TIET", 7, 0, false, u, v, u + w, v, u + w, v - ho, u, v - ho).Kin = true;
            OngNet(dn, D(x, v - 1.5 * e), D(x, vg + s * g.Hop[3])); OngNet(dn, D(x, vg + s * g.Hop[1]), D(x, vt));
            Kh("VAN_GIAM_AP", x, vg, 0, 1.4 * e / c); Kh("TU_1", x, vt, 0, 12 * e / (KyHieuSd.Lay("TU_1").Hop[3] - KyHieuSd.Lay("TU_1").Hop[1]) * KyHieuSd.CHU / c);
            Chu(x - 1.3 * e, v - 3.8 * e, cao, Math.PI / 2, 0, "DN" + dn, "CHU_DN", 3);
            Chu(x + 5 * e, v - 3 * e, 1.8 * e, 0, -1, "CHI TIẾT C", "CHI_TIET", 7);
            if (!double.IsNaN(n.ZDau)) Chu(x + 5 * e, v - 6 * e, cao, 0, -1, "BOP: " + SoVn.Viet(n.ZDau - san, 3) + " m", "CHI_TIET", 7);
            string ga = "VAN GIẢM ÁP"; double wg = HinhPhang.RongChu(ga, cao);
            Chu(x - 5 * e - wg / 2, vg + 1.2 * e, cao, 0, 0, ga, "CHI_TIET", 7); Net("CHI_TIET", 7, 0, false, x - 5 * e - wg, vg, x + s * g.Hop[0], vg);
            for (int i = 0; i < ds.Length; i++) Chu(u + 1.5 * e, v - 26 * e - (i + 0.5) * 2 * cao, cao, 0, -1, ds[i], "CHI_TIET", 7);
            return u + w;
        }

        // ===== nguyên tố =====
        static double Dai(double[] a, double[] b) { return Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1])); }

        static double Xa(NutMang a, NutMang b) { return (a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y); }
        static double[] D(double u, double v) { return new double[] { u, v }; }

        /// Chèn ký hiệu, s = cỡ so với hình gốc ở cao chữ c. Mỗi loại một layer: đầu phun, tủ, họng tiếp nước, van.
        KhoiPhang Kh(string ten, double u, double v, double goc, double s)
        {
            string lop = ten.Contains("DAU_") || ten == "MB_DAU" ? "DAU" : ten.Contains("TU_") ? "TU" : ten.StartsWith("HONG_") ? "HONG_TIEP" : "VAN";
            KhoiPhang k = new KhoiPhang(); k.Ten = ten; k.Lop = Lop(lop, (short)(lop == "TU" ? 5 : 7), 35, false); k.U = u; k.V = v; k.Goc = goc; k.TiLe = s * c / KyHieuSd.CHU; h.Khoi.Add(k);
            return k;
        }

        void ChanKh(KhoiPhang k)
        {
            double[] b = KyHieuSd.Lay(k.Ten).Hop;
            for (int i = 1; i <= 3; i += 2) { double[] p = KyHieuSd.Dat(k, b[0], b[i]), q = KyHieuSd.Dat(k, b[2], b[4 - i]); can.Add(new double[] { p[0], p[1], q[0], q[1], 3 }); }
        }

        string Lop(string ten, short mau, int net, bool dut)
        {
            if (!h.Lop.ContainsKey(L + ten)) { LopPhang l = new LopPhang(); l.Mau = mau; l.Net = net; l.Dut = dut; h.Lop[L + ten] = l; }
            return L + ten;
        }

        NetPhang Net(string lop, short mau, int net, bool dut, params double[] d)
        {
            NetPhang n = new NetPhang(); n.Lop = Lop(lop, mau, net, dut);
            for (int i = 0; i < d.Length; i += 2) n.Dinh.Add(new double[] { d[i], d[i + 1], 0 });
            h.Net.Add(n);
            return n;
        }

        void Chu(double u, double v, double cao, double goc, int canh, string chu, string lop, short mau)
        {
            ChuPhang t = new ChuPhang(); t.U = u; t.V = v; t.Cao = cao; t.Goc = goc; t.Can = canh; t.Chu = chu; t.Lop = Lop(lop, mau, 0, false);
            h.Chu.Add(t);
        }

        // ô chữ đã đặt thành vật cản: ba vạch dọc theo chữ + hai đầu
        void ChanChu(double u, double v, double g, double w, double ho)
        {
            double a = Math.Cos(g), b = Math.Sin(g);
            Action<double, double, double, double> them = delegate(double x1, double y1, double x2, double y2)
            { can.Add(new double[] { u + (x1 * a - y1 * b), v + (x1 * b + y1 * a), u + (x2 * a - y2 * b), v + (x2 * b + y2 * a), DAY }); };
            for (int i = -1; i <= 1; i++) { them(-w / 2, i * ho / 2, w / 2, i * ho / 2); if (i != 0) them(i * w / 2, -ho / 2, i * w / 2, ho / 2); }
        }

        // tổng trọng các vật cản (chỉ kể trọng từ nhe trở lên) cắt ô chữ w × ho, tâm (u, v), nghiêng g
        double Cham(double u, double v, double g, double w, double ho, double nhe = 0)
        {
            double r = (w + ho) / 2, a = Math.Cos(g), b = Math.Sin(g), s = 0;
            foreach (double[] d in can)
            {
                if (d[4] < nhe || Math.Min(d[0], d[2]) > u + r || Math.Max(d[0], d[2]) < u - r || Math.Min(d[1], d[3]) > v + r || Math.Max(d[1], d[3]) < v - r) continue;
                double x1 = (d[0] - u) * a + (d[1] - v) * b, y1 = (d[1] - v) * a - (d[0] - u) * b, dx = (d[2] - d[0]) * a + (d[3] - d[1]) * b, dy = (d[3] - d[1]) * a - (d[2] - d[0]) * b, t0 = 0, t1 = 1;
                if (Cat(-dx, x1 + w / 2, ref t0, ref t1) && Cat(dx, w / 2 - x1, ref t0, ref t1) && Cat(-dy, y1 + ho / 2, ref t0, ref t1) && Cat(dy, ho / 2 - y1, ref t0, ref t1)) s += d[4];
            }
            return s;
        }

        static bool Cat(double p, double q, ref double t0, ref double t1) // Liang–Barsky
        {
            if (Math.Abs(p) < 1e-12) return q > 0;
            double t = q / p;
            if (p < 0) t0 = Math.Max(t0, t); else t1 = Math.Min(t1, t);
            return t0 < t1;
        }
    }
}
