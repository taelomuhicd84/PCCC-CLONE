using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThuyLuc
{
    // Mục 5.2: MangOng + KetQuaMang → MoHinh3D (m, Z lên). Lop = TÊN LAYER ĐỦ "PCCC_TT_SD_*" (CAD dùng thẳng).
    public static class MoHinhThuyLuc
    {
        public static MoHinh3D Tao(MangOng m, KetQuaMang kq, double dzTang)
        {
            MoHinh3D mh = new MoHinh3D();
            if (m == null) return mh;
            bool coKq = kq != null && kq.Loi.Count == 0;
            Dictionary<int, double> nang = NangTang(m, dzTang);
            HashSet<int> doanTinh = new HashSet<int>();
            Dictionary<int, string> maDoan = new Dictionary<int, string>(); // Net3.Ma = nhãn bảng ĐOẠN; đoạn 2 dòng (khối vòng) lấy dòng đầu
            if (coKq) foreach (KqDoan d in kq.Doan) if (d.Doan >= 0) { doanTinh.Add(d.Doan); if (!maDoan.ContainsKey(d.Doan)) maDoan[d.Doan] = d.Nhan; }
            HashSet<int> dauHd = new HashSet<int>();
            if (coKq) foreach (int h in kq.DauHoatDong) dauHd.Add(h);

            // ống
            Dictionary<int, Net3> netCuaDoan = new Dictionary<int, Net3>();
            foreach (DoanMang d in m.Doan)
            {
                if (d.Khoa == MangOng.KHOA_NGUON_AO) continue;
                NutMang a = m.Nut[d.Tu], b = m.Nut[d.Toi];
                Net3 n = new Net3();
                n.X1 = a.X; n.Y1 = a.Y; n.Z1 = a.Z + Nang(nang, a.Tang); n.X2 = b.X; n.Y2 = b.Y; n.Z2 = b.Z + Nang(nang, b.Tang);
                if (coKq && doanTinh.Contains(d.Id)) { n.Lop = "PCCC_TT_SD_ONG_DN" + d.Dn; n.Mau = MauDn(d.Dn); n.Dam = true; n.Ma = maDoan[d.Id]; }
                else if (coKq) { n.Lop = "PCCC_TT_SD_ONG_KHAC"; n.Mau = 8; }
                else if (d.Dn <= 0) { n.Lop = "PCCC_TT_SD_ONG_THIEU_DN"; n.Mau = 30; }
                else { n.Lop = "PCCC_TT_SD_ONG_DN" + d.Dn; n.Mau = MauDn(d.Dn); }
                mh.Net.Add(n);
                netCuaDoan[d.Id] = n;
            }
            GhiDnDuongChay(m, coKq ? doanTinh : null, netCuaDoan);

            // ký hiệu đầu phun, nguồn, tủ, ống đứng
            foreach (NutMang n in m.Nut)
            {
                double dz = Nang(nang, n.Tang);
                if (n.Loai == LoaiNut.DauPhun)
                {
                    KyHieu3 k = new KyHieu3();
                    k.X = n.X; k.Y = n.Y; k.Z = (double.IsNaN(n.ZDau) ? n.Z : n.ZDau) + dz;
                    k.Loai = n.Huong == 1 ? "DAU_LEN" : (n.Huong == 2 ? "DAU_NGANG" : "DAU_XUONG");
                    bool hd = dauHd.Contains(n.Id);
                    k.Lop = hd ? "PCCC_TT_SD_DAU" : "PCCC_TT_SD_DAU_KHAC"; k.Mau = (short)(hd ? 1 : 8); k.Dam = hd;
                    mh.KyHieu.Add(k);
                }
                else if (n.Loai == LoaiNut.Nguon || n.Loai == LoaiNut.Hong || n.Loai == LoaiNut.OngDung)
                {
                    KyHieu3 k = new KyHieu3();
                    k.X = n.X; k.Y = n.Y; k.Z = n.Z + dz; k.Lop = "PCCC_TT_SD_KHAC"; k.Mau = 4;
                    k.Loai = n.Loai == LoaiNut.Nguon ? "NGUON" : (n.Loai == LoaiNut.Hong ? "HONG" : "ONGDUNG");
                    mh.KyHieu.Add(k);
                    string chu = "";
                    if (n.Loai == LoaiNut.Nguon && n.Id == m.NutNguon) chu = "NGUỒN (cụm van) → bơm: ΣL = " + SoVn.VietGon(TongLVeBom(kq), 2) + " m";
                    else if (n.Loai == LoaiNut.Nguon) chu = "NGUỒN mạch họng";
                    else if (n.Loai == LoaiNut.Hong) chu = "Tủ họng" + (n.Handle != "" ? " " + n.Handle : "");
                    else chu = TenOngDung(m, n);
                    if (chu != "") ThemNhan(mh, n.X, n.Y, n.Z + dz, chu, "PCCC_TT_SD_KHAC", 4, false);
                }
            }

            // số nút (trùng bảng NÚT); nút nối mang số ghi sau: hình chật thì nhường chỗ cho đầu phun, nút chữ
            foreach (bool noi in new bool[] { false, true })
                foreach (KqNut kn in coKq ? kq.Nut : new List<KqNut>())
                {
                    if (kn.Nut < 0 || kn.Nut >= m.Nut.Count || kn.Nhan == "") continue;
                    NutMang n = m.Nut[kn.Nut];
                    if (((n.Loai == LoaiNut.Thuong || n.Loai == LoaiNut.OngDung) && char.IsDigit(kn.Nhan[0])) != noi) continue;
                    ThemNhan(mh, n.X, n.Y, n.Z + Nang(nang, n.Tang), kn.Nhan, "PCCC_TT_SD_NUT", 7, true);
                }

            // vùng tính (B.1.8) + đầu chủ đạo
            if (coKq && kq.DaGiacVung.Count >= 3 && kq.DauChuDao >= 0)
            {
                NutMang h = m.Nut[kq.DauChuDao];
                double dz = Nang(nang, h.Tang);
                VungDaGiac3 v = new VungDaGiac3();
                foreach (double[] p in kq.DaGiacVung) v.Dinh.Add(new double[] { p[0], p[1], (p.Length > 2 ? p[2] : h.ZDau) + dz });
                v.Lop = "PCCC_TT_SD_VUNG"; v.Mau = 2;
                v.Nhan = "VÙNG TÍNH: Stt = " + SoVn.VietGon(kq.Stt, 2) + " m²; n = " + kq.N + "; Ω = " + SoVn.VietGon(kq.Omega, 2) + " m²; i = " + SoVn.VietGon(kq.I, 3) + " l/(s·m²)";
                mh.Vung.Add(v);
                string nh = "1";
                foreach (KqNut kn in kq.Nut) if (kn.Nut == kq.DauChuDao) nh = kn.Nhan;
                ThemNhan(mh, h.X, h.Y, (double.IsNaN(h.ZDau) ? h.Z : h.ZDau) + dz,
                    "Đầu chủ đạo (" + nh + "): q1 = " + SoVn.VietGon(kq.Q1, 3) + " l/s; P1 = " + SoVn.VietGon(kq.P1, 4) + " MPa", "PCCC_TT_SD_VUNG", 2, false);
            }

            // nhãn tầng tại gốc tầng
            List<TangQuet> ds = DsTang(m);
            for (int i = 0; i < ds.Count; i++)
            {
                TangQuet t = ds[i];
                double dz = Nang(nang, t.Chi);
                string chu = ChuTang(t);
                if (dzTang > 0 && dz > 0) chu += " — sơ đồ nâng +" + SoVn.VietGon(dz, 2) + " m, quy ước vẽ";
                ThemNhan(mh, 0, 0, t.CaoSan + dz, chu, "PCCC_TT_SD_NHAN", 7, false);
            }
            return mh;
        }

        internal static string ChuTang(TangQuet t)
        {
            return (t.Ten.StartsWith("Tầng", StringComparison.OrdinalIgnoreCase) ? "" : "Tầng ") + t.Ten + " (" + (t.CaoSan >= 0 ? "+" : "") + SoVn.Viet(t.CaoSan, 3) + ")";
        }

        /// Khoảng nâng nhỏ nhất để hình chiếu hai tầng không chồng nhau ở bất kỳ dải đứng nào + 2 m (mặc định TL_SD_TACH_TANG; quy ước vẽ).
        public static double DzTangTuDong(MangOng m, PhepChieu pc)
        {
            const int DAI = 80;
            if (m == null || pc == null || m.Nut.Count == 0) return 2;
            Func<NutMang, double> U = delegate(NutMang n) { return pc.M[0] * n.X + pc.M[1] * n.Y + pc.M[2] * n.Z; };
            Func<NutMang, double> V = delegate(NutMang n) { return pc.M[3] * n.X + pc.M[4] * n.Y + pc.M[5] * n.Z; };
            double u0 = double.MaxValue, u1 = double.MinValue;
            foreach (NutMang n in m.Nut) { u0 = Math.Min(u0, U(n)); u1 = Math.Max(u1, U(n)); }
            double b = Math.Max(1e-9, (u1 - u0) / DAI);
            Dictionary<int, double[][]> dai = new Dictionary<int, double[][]>(); // tầng ⇒ {vmin, vmax} theo dải u
            foreach (DoanMang d in m.Doan)
            {
                NutMang p = m.Nut[d.Tu], q = m.Nut[d.Toi];
                if (p.Tang != q.Tang) continue;
                double[][] r;
                if (!dai.TryGetValue(p.Tang, out r)) { r = new double[DAI + 1][]; dai[p.Tang] = r; }
                int k = 1 + (int)(Math.Abs(U(q) - U(p)) / b * 2);
                for (int i = 0; i <= k; i++)
                {
                    double t = (double)i / k, v = V(p) + (V(q) - V(p)) * t; int o = (int)((U(p) + (U(q) - U(p)) * t - u0) / b);
                    if (r[o] == null) r[o] = new double[] { v, v };
                    r[o][0] = Math.Min(r[o][0], v); r[o][1] = Math.Max(r[o][1], v);
                }
            }
            double dz = 0; List<TangQuet> ds = DsTang(m); double[][] x, y;
            for (int i = 0; i < ds.Count; i++)
                for (int j = i + 1; j < ds.Count; j++)
                    if (dai.TryGetValue(ds[i].Chi, out x) && dai.TryGetValue(ds[j].Chi, out y))
                        for (int o = 0; o <= DAI; o++) if (x[o] != null && y[o] != null) dz = Math.Max(dz, (x[o][1] - y[o][0]) / (j - i));
            return dz + 2;
        }

        public static short MauDn(int dn)
        {
            if (dn <= 0) return 30;
            if (dn <= 20) return 6;
            if (dn <= 25) return 1;
            if (dn <= 32) return 30;
            if (dn <= 40) return 2;
            if (dn <= 50) return 3;
            if (dn <= 65) return 4;
            if (dn <= 80) return 5;
            if (dn <= 100) return 140;
            if (dn <= 125) return 210;
            return 40;
        }

        // ===== nội bộ =====
        static List<TangQuet> DsTang(MangOng m)
        {
            List<TangQuet> ds = new List<TangQuet>();
            if (m.Tang != null) ds.AddRange(m.Tang);
            ds.Sort(delegate(TangQuet a, TangQuet b) { return a.CaoSan.CompareTo(b.CaoSan); });
            return ds;
        }

        internal static Dictionary<int, double> NangTang(MangOng m, double dzTang)
        {
            Dictionary<int, double> d = new Dictionary<int, double>();
            if (!(dzTang > 0)) return d;
            List<TangQuet> ds = DsTang(m);
            for (int i = 0; i < ds.Count; i++) d[ds[i].Chi] = i * dzTang;
            return d;
        }

        internal static double Nang(Dictionary<int, double> d, int tang) { double v; return d.TryGetValue(tang, out v) ? v : 0; }

        static void ThemNhan(MoHinh3D mh, double x, double y, double z, string chu, string lop, short mau, bool tron)
        {
            Nhan3 n = new Nhan3(); n.X = x; n.Y = y; n.Z = z; n.Chu = chu; n.Lop = lop; n.Mau = mau; n.KhungTron = tron;
            mh.Nhan.Add(n);
        }

        static double TongLVeBom(KetQuaMang kq)
        {
            double s = 0;
            if (kq != null) foreach (KqDoan d in kq.Doan) if (d.VeBom) s += d.L;
            return s;
        }

        internal static string TenOngDung(MangOng m, NutMang n)
        {
            foreach (int s in n.Ke)
            {
                string k = m.Doan[s].Khoa;
                if (k.StartsWith("dung:")) { int h = k.IndexOf('#'); return h > 5 ? k.Substring(5, h - 5) : k.Substring(5); }
            }
            return "";
        }

        // nhãn "DN50" ở đoạn dài nhất mỗi đường chạy (chuỗi qua nút Thuong bậc 2); doanTinh null ⇒ mọi đoạn
        static void GhiDnDuongChay(MangOng m, HashSet<int> doanTinh, Dictionary<int, Net3> net)
        {
            bool[] tham = new bool[m.Doan.Count];
            for (int i = 0; i < m.Doan.Count; i++)
            {
                if (tham[i] || !net.ContainsKey(i) || (doanTinh != null && !doanTinh.Contains(i))) continue; // cạnh ảo giữa hai chỗ nước vào không có nét
                List<int> chay = new List<int>();
                Stack<int> st = new Stack<int>(); st.Push(i); tham[i] = true;
                while (st.Count > 0)
                {
                    int s = st.Pop(); chay.Add(s);
                    foreach (int u in new int[] { m.Doan[s].Tu, m.Doan[s].Toi })
                    {
                        NutMang n = m.Nut[u];
                        if (n.Loai != LoaiNut.Thuong || n.Ke.Count != 2) continue;
                        foreach (int s2 in n.Ke)
                            if (!tham[s2] && m.Doan[s2].Dn == m.Doan[s].Dn && (doanTinh == null || doanTinh.Contains(s2))) { tham[s2] = true; st.Push(s2); }
                    }
                }
                int dai = chay[0];
                foreach (int s in chay) if (m.Doan[s].L > m.Doan[dai].L) dai = s;
                if (m.Doan[dai].Dn > 0) net[dai].Nhan = "DN" + m.Doan[dai].Dn;
            }
        }
    }
    /// Sơ đồ không gian dàn sẵn trên mặt phẳng chiếu theo khuôn hồ sơ: cả mạng, chữ DN, tên nút đường chủ đạo, khu vực tính toán, phòng bơm + bể, ký hiệu, thông số bơm.
    public class SoDoKg
    {
        const string L = "PCCC_TT_SD_";
        const double DAY = 10; // trọng va chạm chữ – chữ: không bao giờ chấp nhận
        readonly HinhPhang h = new HinhPhang();
        readonly List<double[]> can = new List<double[]>(); // vật cản của chữ: {u1, v1, u2, v2, trọng}
        readonly MangOng m; readonly KetQuaMang kq; readonly PhepChieu pc; readonly Dictionary<int, double> nang; readonly double dzTang; readonly bool coKq;
        readonly double[][] uv; readonly bool[] ve; // toạ độ chiếu của nút; đoạn có vẽ
        double c;

        /// kq null / còn lỗi ⇒ chỉ vẽ mạng. caoChu: cao chữ DN (m); ≤ 0 ⇒ tự theo khổ mạng (ảnh thuyết minh).
        public static HinhPhang Dung(MangOng m, KetQuaMang kq, DauVaoMang dv, PhepChieu pc, double dzTang, double caoChu) { double[] tinh; return Dung(m, kq, dv, pc, dzTang, caoChu, out tinh); }

        /// tinh: {u1, v1, u2, v2} khung quanh các đầu hoạt động để phóng to; null = không có đầu, hoặc khu vực đã chiếm quá nửa hình.
        public static HinhPhang Dung(MangOng m, KetQuaMang kq, DauVaoMang dv, PhepChieu pc, double dzTang, double caoChu, out double[] tinh)
        {
            tinh = null; if (m == null || m.Doan.Count == 0) return new HinhPhang();
            SoDoKg s = new SoDoKg(m, kq, dv, pc, dzTang, caoChu);
            if (!s.coKq || kq.DauHoatDong.Count == 0) return s.h;
            double[] a = s.uv[kq.DauHoatDong[0]], t = { a[0], a[1], a[0], a[1] }, b = s.h.Hop(); double le = 14 * s.c;
            foreach (int v in kq.DauHoatDong) { a = s.uv[v]; t[0] = Math.Min(t[0], a[0]); t[1] = Math.Min(t[1], a[1]); t[2] = Math.Max(t[2], a[0]); t[3] = Math.Max(t[3], a[1]); }
            t[0] -= le; t[1] -= le; t[2] += le; t[3] += le;
            if (Math.Max((t[2] - t[0]) / (b[2] - b[0]), (t[3] - t[1]) / (b[3] - b[1])) < 0.6) tinh = t;
            return s.h;
        }

        SoDoKg(MangOng m, KetQuaMang kq, DauVaoMang dv, PhepChieu pc, double dzTang, double caoChu)
        {
            this.m = m; this.kq = kq; this.pc = pc; this.dzTang = dzTang; coKq = kq != null && kq.Loi.Count == 0;
            pc.TiLe = 1; pc.DichU = 0; pc.DichV = 0;
            nang = MoHinhThuyLuc.NangTang(m, dzTang);
            uv = new double[m.Nut.Count][]; ve = new bool[m.Doan.Count];
            double[] b = { double.MaxValue, double.MaxValue, double.MinValue, double.MinValue };
            foreach (NutMang n in m.Nut)
            {
                uv[n.Id] = P(n.X, n.Y, Z(n));
                b[0] = Math.Min(b[0], uv[n.Id][0]); b[1] = Math.Min(b[1], uv[n.Id][1]); b[2] = Math.Max(b[2], uv[n.Id][0]); b[3] = Math.Max(b[3], uv[n.Id][1]);
            }
            c = caoChu > 0 ? caoChu : Math.Max(0.05, Math.Max((b[2] - b[0]) / 190, (b[3] - b[1]) / 170));

            int thieuDn; int soNoi = Ong(out thieuDn);
            int[] soDau = new int[3]; int soTu = 0;
            foreach (NutMang n in m.Nut)
                if (n.Loai == LoaiNut.DauPhun) { Dau(uv[n.Id][0], uv[n.Id][1], n.Huong, true, coKq && kq.DauHoatDong.Contains(n.Id)); soDau[Math.Max(0, Math.Min(2, n.Huong))]++; }
                else if (n.Loai == LoaiNut.Hong) { Tu(uv[n.Id][0], uv[n.Id][1], true); soTu++; }
            List<int> nguon = ChoNuocVao(); foreach (int i in nguon) Van(uv[i][0], uv[i][1], "NGUON", 4);
            PhongBom(nguon);
            bool sprinkler = soDau[0] + soDau[1] + soDau[2] > 0 && !(kq != null && kq.ChiHong);
            List<List<int>> cum = coKq && kq.DauHoatDong.Count > 0 ? CumDau() : null;
            double[] may = null; if (cum != null) foreach (List<int> g in cum) { double[] d = May(g); may = may ?? d; } // chữ dẫn chỉ vào cụm lớn nhất
            if (coKq) TenNut();
            NhanTang();
            ChuDn();
            TenOngDung();
            if (may != null)
            {
                List<string> chu = new List<string> { "KHU VỰC TÍNH TOÁN THỦY LỰC", "S = " + SoVn.VietGon(kq.Stt, 2) + " m²; " + kq.N + " đầu phun (tô đặc)" };
                if (cum.Count > 1) chu.Add("gồm " + cum.Count + " cụm: " + string.Join(" + ", cum.ConvertAll(g => g.Count.ToString()).ToArray()) + " đầu");
                ChuDan(may, chu.ToArray());
                double[] d = uv[kq.DauChuDao];
                ChuDan(new double[] { d[0], d[1] }, new string[] { "ĐẦU PHUN CHỦ ĐẠO", "q = " + SoVn.VietGon(kq.Q1, 3) + " l/s; P = " + SoVn.VietGon(kq.P1, 4) + " MPa" });
            }

            // khung ngoài: bảng ký hiệu + thông số bơm ở trên, tiêu đề ở dưới
            double[] k = h.Hop();
            double x = KyHieu(k[0], k[3] + 5 * c, soDau, soTu, nguon.Count, soNoi, thieuDn) + 6 * c;
            if (coKq && dv != null) KhungBom(x, k[3] + 5 * c, TrinhBayTl.ChonBom(kq, dv));
            string td = "SƠ ĐỒ KHÔNG GIAN HỆ THỐNG CHỮA CHÁY " + (sprinkler ? "TỰ ĐỘNG SPRINKLER" : "VÁCH TƯỜNG");
            double um = (k[0] + k[2]) / 2, vd = k[1] - 6 * c, rong = HinhPhang.RongChu(td, 2.4 * c);
            Chu(um, vd, 2.4 * c, 0, 0, td, "TIEU_DE", 4);
            Net("TIEU_DE", 4, 0, false, um - rong / 2, vd - 2 * c, um + rong / 2, vd - 2 * c);
        }

        // ===== mạng =====
        double Z(NutMang n) { return n.Z + MoHinhThuyLuc.Nang(nang, n.Tang); }
        double[] P(double x, double y, double z) { double u, v; pc.Chieu(x, y, z, out u, out v); return new double[] { u, v }; }

        // trả số chỗ nối tầng vẽ nét đứt
        int Ong(out int thieuDn)
        {
            int noi = 0; thieuDn = 0;
            foreach (DoanMang d in m.Doan)
            {
                if (d.Khoa == MangOng.KHOA_NGUON_AO) continue;
                double[] a = uv[d.Tu], b = uv[d.Toi];
                double dai = Dai(a, b), keo = Math.Abs(MoHinhThuyLuc.Nang(nang, m.Nut[d.Tu].Tang) - MoHinhThuyLuc.Nang(nang, m.Nut[d.Toi].Tang));
                if (dai < 1e-9) continue;
                ve[d.Id] = true; if (d.Dn <= 0) thieuDn++;
                string lop = d.Dn > 0 ? "ONG_DN" + d.Dn : "ONG_THIEU_DN"; short mau = (short)(d.Dn > 0 ? 1 : 30); int net = d.Dn >= 65 ? 30 : 13;
                can.Add(new double[] { a[0], a[1], b[0], b[1], 1 });
                if (keo <= 0) { Net(lop, mau, net, false, a[0], a[1], b[0], b[1]); continue; }
                // phần nâng thêm giữa hai tầng không phải ống thật: nét đứt ở giữa
                double t = Math.Max(0.15, (1 - keo / dai) / 2), u1 = a[0] + (b[0] - a[0]) * t, v1 = a[1] + (b[1] - a[1]) * t, u2 = b[0] + (a[0] - b[0]) * t, v2 = b[1] + (a[1] - b[1]) * t;
                Net(lop, mau, net, false, a[0], a[1], u1, v1); Net(lop, mau, net, false, u2, v2, b[0], b[1]);
                Net("NOI_TANG", 1, 13, true, u1, v1, u2, v2);
                noi++;
            }
            return noi;
        }

        // đoạn liên tiếp cùng DN, thẳng hàng gộp một dãy ⇒ ghi "DNxx" một lần, dãy dài thì lặp
        void ChuDn()
        {
            bool[] tham = new bool[m.Doan.Count];
            List<object[]> day = new List<object[]>();
            foreach (DoanMang d in m.Doan)
            {
                if (tham[d.Id] || !ve[d.Id] || d.Dn <= 0) continue;
                tham[d.Id] = true;
                double[] a = uv[d.Tu], b = uv[d.Toi]; double l = Dai(a, b), hu = (b[0] - a[0]) / l, hv = (b[1] - a[1]) / l;
                day.Add(new object[] { Keo(d, d.Tu, -hu, -hv, tham), Keo(d, d.Toi, hu, hv, tham), d.Dn });
            }
            day.Sort(delegate(object[] x, object[] y) { return Dai((double[])y[0], (double[])y[1]).CompareTo(Dai((double[])x[0], (double[])x[1])); });
            HashSet<int> da = new HashSet<int>();
            foreach (object[] r in day) GhiDn((double[])r[0], (double[])r[1], (int)r[2], da.Add((int)r[2]));
        }

        double[] Keo(DoanMang d, int nut, double hu, double hv, bool[] tham)
        {
            while (true)
            {
                DoanMang noi = null;
                foreach (int s in m.Nut[nut].Ke)
                {
                    if (tham[s] || !ve[s] || m.Doan[s].Dn != d.Dn) continue;
                    double[] a = uv[nut], b = uv[m.Doan[s].Khac(nut)]; double l = Dai(a, b);
                    if (((b[0] - a[0]) * hu + (b[1] - a[1]) * hv) / l > 0.9995) { noi = m.Doan[s]; break; }
                }
                if (noi == null) return uv[nut];
                tham[noi.Id] = true; nut = noi.Khac(nut);
            }
        }

        // batBuoc: chữ đầu tiên của cỡ này ⇒ ghi cả khi dãy ngắn hơn chữ
        void GhiDn(double[] a, double[] b, int dn, bool batBuoc)
        {
            string chu = "DN" + dn; double w = HinhPhang.RongChu(chu, c), l = Dai(a, b);
            if (l < w && !batBuoc) return;
            double g = Math.Atan2(b[1] - a[1], b[0] - a[0]);
            if (g > Math.PI / 2 + 0.05) g -= Math.PI; else if (g <= -Math.PI / 2 + 0.05) g += Math.PI; // ống gần đứng: luôn đọc từ dưới lên
            int n = Math.Max(1, Math.Min(20, (int)Math.Round(l / (45 * c)))); // chữ rất nhỏ (tỉ lệ in 1:1): dãy dài lặp hàng nghìn chữ thì treo
            for (int i = 0; i < n; i++)
            {
                double tot = double.MaxValue, ut = 0, vt = 0, giua = (i + 0.5) / n, xa = Math.Max(0, l / n - w) / 2;
                for (int j = 0; j <= 12; j++)
                    for (int ben = 1; ben >= -1; ben -= 2)
                    {
                        double s = (j % 2 == 0 ? 1 : -1) * xa * ((j + 1) / 2) / 6, t = giua + s / l;
                        double u = a[0] + (b[0] - a[0]) * t - Math.Sin(g) * ben * 0.85 * c, v = a[1] + (b[1] - a[1]) * t + Math.Cos(g) * ben * 0.85 * c;
                        double d = Cham(u, v, g, w, 0.9 * c) + 0.03 * j + (ben < 0 ? 0.1 : 0);
                        if (d < tot) { tot = d; ut = u; vt = v; }
                    }
                if (tot < (batBuoc && i == 0 ? DAY : 1.7)) { Chu(ut, vt, c, g, 0, chu, "CHU_DN", 3); ChanChu(ut, vt, g, w, c); }
            }
        }

        void TenOngDung()
        {
            foreach (NutMang n in m.Nut)
            {
                if (n.Loai != LoaiNut.OngDung) continue;
                string t = MoHinhThuyLuc.TenOngDung(m, n);
                if (t != "" && !t.StartsWith("?") && !t.StartsWith("tự nối")) DatCanh(uv[n.Id], t, 1.2 * c, "KHAC", 4);
            }
        }

        // tên nút: chỉ đường của bảng hồ sơ, từ đầu chủ đạo về nguồn; nút nối mang số không có trong bảng ⇒ không ghi
        void TenNut()
        {
            foreach (string t in TrinhBayTl.TenDuongChuDao(m, kq))
            {
                KqNut k = kq.Nut.Find(x => x.Nhan == t);
                if (k == null || k.Nut < 0 || k.Nut >= m.Nut.Count) continue;
                LoaiNut l = m.Nut[k.Nut].Loai;
                if ((l != LoaiNut.Thuong && l != LoaiNut.OngDung) || !char.IsDigit(t[0])) DatCanh(uv[k.Nut], t, 1.3 * c, "NUT", 7);
            }
        }

        // ===== khu vực tính toán =====
        // cụm = các đầu hoạt động cùng tầng có ô a_n × a_d chạm nhau (nới nửa ô vì bước đầu không đều; cách một đầu không tính là hai cụm); cụm lớn trước
        List<List<int>> CumDau()
        {
            double[] o = VungTinh.BuocDau(m, kq.DauHoatDong); double a = Math.Cos(o[2]), b = Math.Sin(o[2]);
            List<List<int>> r = new List<List<int>>(); List<int> con = new List<int>(kq.DauHoatDong);
            while (con.Count > 0)
            {
                List<int> g = new List<int> { con[0] }; con.RemoveAt(0);
                for (int i = 0; i < g.Count; i++)
                {
                    NutMang p = m.Nut[g[i]];
                    List<int> ke = con.FindAll(j => { NutMang q = m.Nut[j]; double x = q.X - p.X, y = q.Y - p.Y; return q.Tang == p.Tang && Math.Abs(x * a + y * b) < 1.5 * o[0] && Math.Abs(y * a - x * b) < 1.5 * o[1]; });
                    g.AddRange(ke); con.RemoveAll(j => ke.Contains(j));
                }
                r.Add(g);
            }
            r.Sort((x, y) => x.Count != y.Count ? y.Count.CompareTo(x.Count) : x[0].CompareTo(y[0]));
            return r;
        }

        // đám mây = bao lồi các đầu của cụm nới 3 chữ, viền cung đều; trả các đỉnh cung {u, v, u, v…}
        double[] May(List<int> dau)
        {
            List<double[]> ds = new List<double[]>();
            foreach (int i in dau)
                for (int j = 0; j < 12; j++) ds.Add(new double[] { uv[i][0] + 3 * c * Math.Cos(j * Math.PI / 6), uv[i][1] + 3 * c * Math.Sin(j * Math.PI / 6) });
            List<double[]> bao = BaoLoi(ds);
            double p = 0; for (int i = 0; i < bao.Count; i++) p += Dai(bao[i], bao[(i + 1) % bao.Count]);
            int n = Math.Max(8, (int)Math.Round(p / (3.5 * c)));
            NetPhang may = new NetPhang(); may.Kin = true; may.Lop = Lop("VUNG", 1, 25, false);
            double di = 0; int k = 0; List<double> dinh = new List<double>();
            for (int i = 0; i < n; i++)
            {
                double s = p * i / n, l;
                while (s > di + (l = Dai(bao[k], bao[(k + 1) % bao.Count])) && k < bao.Count - 1) { di += l; k++; }
                double[] a = bao[k], b = bao[(k + 1) % bao.Count]; l = Dai(a, b); double t = (s - di) / l;
                may.Dinh.Add(new double[] { a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, 0.5 });
                dinh.Add(may.Dinh[i][0]); dinh.Add(may.Dinh[i][1]);
            }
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
                    double d = Cham(u, v, 0, w + 2 * c, ho + c) + r / (400 * c);
                    if (d < tot) // đường dẫn + mũi tên không gạch qua chữ khác, không vòng qua chữ của chính nó
                    {
                        double[] p = { um < u ? u - w / 2 : u + w / 2, v + ho / 2 - 1.75 * cao }, q = GanNhat(dich, p);
                        if ((um < u ? q[0] > p[0] : q[0] < p[0]) || Cham((p[0] + q[0]) / 2, (p[1] + q[1]) / 2, Math.Atan2(p[1] - q[1], p[0] - q[0]), Dai(p, q), 0.8 * c, DAY) > 0) d += 2;
                    }
                    if (d < tot) { tot = d; ut = u; vt = v; }
                }
            for (int i = 0; i < dong.Length; i++) Chu(ut - w / 2, vt + ho / 2 - (i + 0.5) * 1.8 * cao, cao, 0, -1, dong[i], "GHI_CHU", 7);
            ChanChu(ut, vt, 0, w, ho);
            double vg = vt + ho / 2 - 1.75 * cao, ug = um < ut ? ut - w / 2 : ut + w / 2; double[] toi = GanNhat(dich, new double[] { ug, vg }); double ud = toi[0], vd = toi[1];
            Net("GHI_CHU", 7, 0, false, um < ut ? ut + w / 2 : ut - w / 2, vg, ug, vg, ud, vd);
            can.Add(new double[] { ug, vg, ud, vd, DAY });
            double a = Math.Atan2(vg - vd, ug - ud), t = 1.8 * c;
            NetPhang mui = Net("GHI_CHU", 7, 0, false, ud, vd, ud + t * Math.Cos(a + 0.2), vd + t * Math.Sin(a + 0.2), ud + t * Math.Cos(a - 0.2), vd + t * Math.Sin(a - 0.2)); mui.Kin = true;
        }

        static double[] GanNhat(double[] dich, double[] p)
        {
            double[] r = null;
            for (int i = 0; i < dich.Length; i += 2) { double[] q = { dich[i], dich[i + 1] }; if (r == null || Dai(p, q) < Dai(p, r)) r = q; }
            return r;
        }

        // tên ngắn cạnh một điểm: 8 hướng × 3 khoảng cách, chỗ ít đè nhất; đè chữ khác thì bỏ
        void DatCanh(double[] p, string chu, double cao, string lop, short mau)
        {
            double w = HinhPhang.RongChu(chu, cao), tot = DAY, ut = 0, vt = 0;
            for (int r = 1; r <= 3; r++)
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

        // nguồn sprinkler, nguồn họng, các chỗ nước vào thêm (nối nguồn bằng cạnh ảo)
        List<int> ChoNuocVao()
        {
            List<int> nguon = new List<int>();
            if (m.NutNguon >= 0) nguon.Add(m.NutNguon);
            foreach (int s in m.NutNguonHong) if (!nguon.Contains(s)) nguon.Add(s);
            foreach (DoanMang d in m.Doan) if (d.Khoa == MangOng.KHOA_NGUON_AO) { int s = nguon.Contains(d.Tu) ? d.Toi : d.Tu; if (!nguon.Contains(s)) nguon.Add(s); }
            return nguon;
        }

        // ===== phòng bơm + bể: khối quy ước ngoài mặt bằng, phía trục −x hoặc −y gần nguồn hơn =====
        void PhongBom(List<int> nguon)
        {
            if (nguon.Count == 0) return;
            double x0 = double.MaxValue, y0 = double.MaxValue, z0 = double.MaxValue;
            foreach (NutMang n in m.Nut) { x0 = Math.Min(x0, n.X); y0 = Math.Min(y0, n.Y); z0 = Math.Min(z0, Z(n)); }
            foreach (TangQuet t in m.Tang) z0 = Math.Min(z0, t.CaoSan + MoHinhThuyLuc.Nang(nang, t.Chi));
            NutMang g = m.Nut[nguon[0]];
            bool theoX = g.X - x0 <= g.Y - y0;
            double a = 10 * c, cao = 7 * c, le = 8 * c; // a: cạnh phòng bơm; bể dài 2a
            double p = (theoX ? x0 : y0) - le - a / 2, q = theoX ? g.Y : g.X; // p dọc hướng ra, q ngang
            Func<double, double, double, double[]> T = delegate(double i, double j, double z) { return theoX ? P(i, j, z) : P(j, i, z); };
            foreach (int s in nguon)
            {
                NutMang n = m.Nut[s];
                int dn = 0; foreach (int e in n.Ke) dn = Math.Max(dn, m.Doan[e].Dn);
                if (coKq) foreach (KqDoan d in kq.Doan) if (d.VeBom && d.Dn > 0) { dn = d.Dn; break; }
                double[] o1 = uv[s], o2 = T(p, theoX ? n.Y : n.X, Z(n)), o3 = T(p, q, Z(n)), o4 = T(p, q, z0 + cao);
                Net("ONG_VE_BOM", 1, 30, false, o1[0], o1[1], o2[0], o2[1], o3[0], o3[1], o4[0], o4[1]);
                foreach (double[][] d in new double[][][] { new double[][] { o1, o2 }, new double[][] { o2, o3 }, new double[][] { o3, o4 } }) can.Add(new double[] { d[0][0], d[0][1], d[1][0], d[1][1], 1 });
                if (dn > 0) GhiDn(o1, o2, dn, false);
            }
            Khoi(T, p - 2.5 * a, p + a / 2, q - a / 2, q + a / 2, z0, cao);
            double[] n1 = T(p - a / 2, q - a / 2, z0), n2 = T(p - a / 2, q - a / 2, z0 + cao), n3 = T(p - a / 2, q + a / 2, z0 + cao); // vách ngăn bơm | bể
            Net("PHONG_BOM", 7, 0, false, n1[0], n1[1], n2[0], n2[1], n3[0], n3[1]);
            // tên nằm giữa mặt trên, dọc theo cạnh dài
            double[] t1 = T(p - a / 2, q, z0 + cao), t2 = T(p - 2.5 * a, q, z0 + cao), d1 = T(p, q - a / 2, z0);
            double goc = Math.Atan2(t1[1] - t2[1], t1[0] - t2[0]); if (Math.Abs(goc) > Math.PI / 2) goc += goc > 0 ? -Math.PI : Math.PI;
            Chu((t1[0] + t2[0]) / 2, (t1[1] + t2[1]) / 2, 1.4 * c, goc, 0, "BỂ NƯỚC PCCC", "PHONG_BOM", 7);
            string ten = "PHÒNG BƠM"; double w = HinhPhang.RongChu(ten, 1.4 * c);
            Chu(d1[0], d1[1] - 5 * c, 1.4 * c, 0, 0, ten, "PHONG_BOM", 7); ChanChu(d1[0], d1[1] - 5 * c, 0, w, 1.4 * c);
        }

        void Khoi(Func<double, double, double, double[]> T, double i1, double i2, double j1, double j2, double z, double cao)
        {
            double[][] a = new double[4][], b = new double[4][];
            for (int k = 0; k < 4; k++) { double i = k == 0 || k == 3 ? i1 : i2, j = k < 2 ? j1 : j2; a[k] = T(i, j, z); b[k] = T(i, j, z + cao); }
            // góc đáy khuất: không phải góc trái nhất, phải nhất; trong hai góc còn lại là góc cao hơn trên hình. Ba cạnh khuất không vẽ.
            int trai = 0, phai = 0, khuat = -1;
            for (int k = 1; k < 4; k++) { if (a[k][0] < a[trai][0]) trai = k; if (a[k][0] > a[phai][0]) phai = k; }
            for (int k = 0; k < 4; k++) if (k != trai && k != phai && (khuat < 0 || a[k][1] > a[khuat][1])) khuat = k;
            for (int k = 0; k < 4; k++)
            {
                int n = (k + 1) % 4;
                Net("PHONG_BOM", 7, 0, false, b[k][0], b[k][1], b[n][0], b[n][1]);
                can.Add(new double[] { b[k][0], b[k][1], b[n][0], b[n][1], DAY }); can.Add(new double[] { a[k][0], a[k][1], b[n][0], b[n][1], DAY });
                if (k != khuat) Net("PHONG_BOM", 7, 0, false, a[k][0], a[k][1], b[k][0], b[k][1]);
                if (k != khuat && n != khuat) { Net("PHONG_BOM", 7, 0, false, a[k][0], a[k][1], a[n][0], a[n][1]); can.Add(new double[] { a[k][0], a[k][1], a[n][0], a[n][1], DAY }); }
            }
        }

        // ===== khung ngoài =====
        // bảng KÝ HIỆU | TÊN THIẾT BỊ | SỐ LƯỢNG, góc dưới trái (u, v), chỉ thứ có trên sơ đồ; trả mép phải
        double KyHieu(double u, double v, int[] soDau, int soTu, int soNguon, int soNoi, int thieuDn)
        {
            string[] ten = { "ĐẦU PHUN SPRINKLER HƯỚNG XUỐNG", "ĐẦU PHUN SPRINKLER HƯỚNG LÊN", "ĐẦU PHUN SPRINKLER HƯỚNG NGANG", "TỦ CHỮA CHÁY VÁCH TƯỜNG", "NGUỒN CẤP NƯỚC (CỤM VAN)", "ỐNG ĐỨNG NỐI TẦNG (KÉO DÀI KHI VẼ)", "ĐOẠN ỐNG CHƯA CÓ ĐƯỜNG KÍNH" };
            int[] so = { soDau[0], soDau[1], soDau[2], soTu, soNguon, soNoi, thieuDn };
            double r1 = 14 * c, r3 = 15 * c, r2 = 0, cao = 1.4 * c, hang = 5 * c, w; int n = 0;
            for (int i = 0; i < 7; i++) if (so[i] > 0) { n++; r2 = Math.Max(r2, HinhPhang.RongChu(ten[i], cao) + 3 * c); }
            w = r1 + r2 + r3;
            double y = v + n * hang;
            Action<double, string, string, string> dong = delegate(double yy, string a, string b, string d)
            {
                if (a != "") Chu(u + r1 / 2, yy, cao, 0, 0, a, "KY_HIEU", 7);
                Chu(u + r1 + 1.5 * c, yy, cao, 0, -1, b, "KY_HIEU", 7); Chu(u + r1 + r2 + r3 / 2, yy, cao, 0, 0, d, "KY_HIEU", 7);
            };
            dong(y + hang / 2, "KÝ HIỆU", "TÊN THIẾT BỊ", "SỐ LƯỢNG");
            Net("KY_HIEU", 7, 0, false, u, y + hang, u + w, y + hang);
            for (int i = 0; i < 7; i++)
            {
                if (so[i] <= 0) continue;
                Net("KY_HIEU", 7, 0, false, u, y, u + w, y);
                double g = y - hang / 2, m1 = u + r1 / 2;
                dong(g, "", ten[i], so[i].ToString());
                if (i < 2) Dau(m1, g + (i == 0 ? c : -c), i, false);
                else if (i == 2) Dau(m1 - c, g, 2, false);
                else if (i == 3) Tu(m1, g + 2.4 * c, false);
                else if (i == 4) Van(m1, g, "NGUON", 4);
                else if (i == 6) Net("ONG_THIEU_DN", 30, 13, false, m1 - 4 * c, g, m1 + 4 * c, g);
                else Net("NOI_TANG", 1, 13, true, m1 - 4 * c, g, m1 + 4 * c, g);
                y -= hang;
            }
            Net("KY_HIEU", 7, 0, false, u, v, u + w, v);
            foreach (double x in new double[] { 0, r1, r1 + r2, w }) Net("KY_HIEU", 7, 0, false, u + x, v, u + x, v + (n + 1) * hang);
            return u + w;
        }

        void KhungBom(double u, double v, BomChon b)
        {
            Func<double, double, string> qh = delegate(double q, double cot) { return "Q = " + SoVn.VietGon(q, 2) + " l/s; H = " + SoVn.VietGon(cot, 1) + " m.c.n"; };
            string[] ds = { "THÔNG SỐ CỤM BƠM CHỮA CHÁY LỰA CHỌN DỰA VÀO KẾT QUẢ TÍNH TOÁN:", "+ 01 MÁY BƠM CHỮA CHÁY CHÍNH: " + qh(b.Q, b.H), "+ 01 MÁY BƠM CHỮA CHÁY DỰ PHÒNG: " + qh(b.Q, b.H),
                "+ 01 MÁY BƠM BÙ ÁP: " + qh(b.QBu, b.HBu), "+ BỂ NƯỚC PCCC: V = " + SoVn.VietGon(b.VBe, 1) + " m³" };
            double cao = 1.6 * c, w = 0, buoc = 2 * cao, ho = ds.Length * buoc + 2 * cao;
            foreach (string s in ds) w = Math.Max(w, HinhPhang.RongChu(s, cao));
            w += 4 * cao;
            NetPhang k = Net("THONG_SO_BOM", 7, 30, false, u, v, u + w, v, u + w, v + ho, u, v + ho); k.Kin = true;
            for (int i = 0; i < ds.Length; i++) Chu(u + 2 * cao, v + ho - cao - (i + 0.5) * buoc, cao, 0, -1, ds[i], "THONG_SO_BOM", 7);
        }

        // ===== ký hiệu (gốc = điểm nối ống) =====
        void Dau(double u, double v, int huong, bool chan, bool dac = false)
        {
            double[] d = { 0, 0, 0, 0.9, 0.42, 0.9, 0, 1.75, -0.42, 0.9, 0, 0.9 }, t = { -0.55, 1.9, 0.55, 1.9 };
            foreach (double[] n in new double[][] { d, t })
            {
                double[] r = new double[n.Length];
                for (int i = 0; i < n.Length; i += 2)
                {
                    r[i] = u + c * (huong == 2 ? n[i + 1] : n[i]);
                    r[i + 1] = v + c * (huong == 2 ? n[i] : huong == 1 ? n[i + 1] : -n[i + 1]);
                }
                Net("DAU", 1, 13, false, r);
            }
            if (dac) // tô bằng nét ziczac: hình phẳng không có miền tô
            {
                double[] r = new double[36];
                for (int i = 0; i < 18; i++)
                {
                    double s = i / 2 / 8.0, x = 0.42 * (1 - s) * (i % 4 == 0 || i % 4 == 3 ? -1 : 1), y = 0.9 + 0.85 * s;
                    r[2 * i] = u + c * (huong == 2 ? y : x); r[2 * i + 1] = v + c * (huong == 2 ? x : huong == 1 ? y : -y);
                }
                Net("DAU_TINH", 1, 30, false, r);
            }
            if (chan) can.Add(new double[] { u, v, huong == 2 ? u + 1.9 * c : u, huong == 2 ? v : v + (huong == 1 ? 1.9 : -1.9) * c, 1.2 });
        }

        // van góc trên ống + hộp tủ treo dưới
        void Tu(double u, double v, bool chan)
        {
            Van(u, v - 0.6 * c, "TU", 5);
            double w = 1.3 * c, t = v - 1.5 * c, d = v - 4.7 * c;
            Net("TU", 5, 25, false, u - w, t, u + w, t, u + w, d, u - w, d).Kin = true;
            Net("TU", 5, 25, false, u - w, t - 0.5 * c, u + w, t - 0.5 * c);
            Net("TU", 5, 25, false, u - 0.8 * c, t - 0.9 * c, u + 0.8 * c, t - 0.9 * c, u + 0.8 * c, d + 0.4 * c, u - 0.8 * c, d + 0.4 * c).Kin = true;
            Net("TU", 5, 25, false, u - 0.5 * c, d + 1.2 * c, u + 0.5 * c, t - 1.3 * c);
            if (chan) { can.Add(new double[] { u - w, t, u + w, d, 3 }); can.Add(new double[] { u + w, t, u - w, d, 3 }); }
        }

        void Van(double u, double v, string lop, short mau)
        {
            Net(lop, mau, 25, false, u - 0.9 * c, v - 0.5 * c, u + 0.9 * c, v + 0.5 * c, u + 0.9 * c, v - 0.5 * c, u - 0.9 * c, v + 0.5 * c).Kin = true;
        }

        // ===== nguyên tố =====
        static double Dai(double[] a, double[] b) { return Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1])); }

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

        // tổng trọng các vật cản (nặng ≥ tu) cắt ô chữ w × ho, tâm (u, v), nghiêng g
        double Cham(double u, double v, double g, double w, double ho, double tu = 0)
        {
            double r = (w + ho) / 2, a = Math.Cos(g), b = Math.Sin(g), s = 0;
            foreach (double[] d in can)
            {
                if (d[4] < tu) continue;
                if (Math.Min(d[0], d[2]) > u + r || Math.Max(d[0], d[2]) < u - r || Math.Min(d[1], d[3]) > v + r || Math.Max(d[1], d[3]) < v - r) continue;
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
