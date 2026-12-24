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
                List<double[]> dg = d.Duong != null && d.Duong.Count > 1 ? d.Duong : new List<double[]> { new double[] { a.X, a.Y, a.Z }, new double[] { b.X, b.Y, b.Z } };
                double daiNhat = -1;
                for (int i = 1; i < dg.Count; i++)
                {
                    double[] p = dg[i - 1], q = dg[i];
                    Net3 n = new Net3();
                    n.X1 = p[0]; n.Y1 = p[1]; n.Z1 = p[2] + Nang(nang, a.Tang); n.X2 = q[0]; n.Y2 = q[1]; n.Z2 = q[2] + Nang(nang, i == dg.Count - 1 ? b.Tang : a.Tang);
                    if (coKq && doanTinh.Contains(d.Id)) { n.Lop = "PCCC_TT_SD_ONG_DN" + d.Dn; n.Mau = MauDn(d.Dn); n.Dam = true; n.Ma = maDoan[d.Id]; }
                    else if (coKq) { n.Lop = "PCCC_TT_SD_ONG_KHAC"; n.Mau = 8; }
                    else if (d.Dn <= 0) { n.Lop = "PCCC_TT_SD_ONG_THIEU_DN"; n.Mau = 30; }
                    else { n.Lop = "PCCC_TT_SD_ONG_DN" + d.Dn; n.Mau = MauDn(d.Dn); }
                    mh.Net.Add(n);
                    double dai = (p[0] - q[0]) * (p[0] - q[0]) + (p[1] - q[1]) * (p[1] - q[1]);
                    if (dai > daiNhat) { daiNhat = dai; netCuaDoan[d.Id] = n; } // nhãn DN ghi ở khúc dài nhất
                }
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
            Func<NutMang, double[]> UV = delegate(NutMang n) { double u, v; pc.Chieu(n.X, n.Y, n.Z, out u, out v); return new double[] { (u - pc.DichU) / pc.TiLe, (v - pc.DichV) / pc.TiLe }; };
            double u0 = double.MaxValue, u1 = double.MinValue;
            foreach (NutMang n in m.Nut) { double u = UV(n)[0]; u0 = Math.Min(u0, u); u1 = Math.Max(u1, u); }
            double b = Math.Max(1e-9, (u1 - u0) / DAI);
            Dictionary<int, double[][]> dai = new Dictionary<int, double[][]>(); // tầng ⇒ {vmin, vmax} theo dải u
            foreach (DoanMang d in m.Doan)
            {
                NutMang p = m.Nut[d.Tu], q = m.Nut[d.Toi];
                if (p.Tang != q.Tang) continue;
                double[][] r;
                if (!dai.TryGetValue(p.Tang, out r)) { r = new double[DAI + 1][]; dai[p.Tang] = r; }
                double[] e = UV(p), f = UV(q); int k = 1 + (int)(Math.Abs(f[0] - e[0]) / b * 2);
                for (int i = 0; i <= k; i++)
                {
                    double t = (double)i / k, v = e[1] + (f[1] - e[1]) * t; int o = (int)((e[0] + (f[0] - e[0]) * t - u0) / b);
                    if (r[o] == null) r[o] = new double[] { v, v };
                    r[o][0] = Math.Min(r[o][0], v); r[o][1] = Math.Max(r[o][1], v);
                }
            }
            double dz = 0; List<TangQuet> ds = DsTang(m); double[][] x, y; Dictionary<int, double> bac = NangTang(m, 1);
            for (int i = 0; i < ds.Count; i++)
                for (int j = i + 1; j < ds.Count; j++)
                    if (bac[ds[j].Chi] > bac[ds[i].Chi] && dai.TryGetValue(ds[i].Chi, out x) && dai.TryGetValue(ds[j].Chi, out y))
                        for (int o = 0; o <= DAI; o++) if (x[o] != null && y[o] != null) dz = Math.Max(dz, (x[o][1] - y[o][0]) / (bac[ds[j].Chi] - bac[ds[i].Chi]));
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
            for (int i = 0, bac = 0; i < ds.Count; i++) d[ds[i].Chi] = (i > 0 && ds[i].CaoSan > ds[i - 1].CaoSan + 0.05 ? ++bac : bac) * dzTang; // hai khung cùng cao sàn (mặt bằng đầu phun, mặt bằng tủ) là một tầng
            return d;
        }

        /// Góc xoay mặt bằng của sơ đồ (rad) như hồ sơ mẫu: trục x' chạy dọc ống, theo đường nóc (không mái: theo cạnh dài của mạng), nguồn nước gần góc dưới của hình nhất.
        public static double GocXoay(MangOng m, List<NocMai> noc)
        {
            double a = 0, b = 0;
            if (m == null) return 0;
            foreach (DoanMang d in m.Doan)
            {
                double dx = m.Nut[d.Toi].X - m.Nut[d.Tu].X, dy = m.Nut[d.Toi].Y - m.Nut[d.Tu].Y, l = Math.Sqrt(dx * dx + dy * dy), g = 4 * Math.Atan2(dy, dx); // nhân bốn: ống vuông góc nhau cộng vào nhau
                if (d.Khoa != MangOng.KHOA_NGUON_AO) { a += l * Math.Cos(g); b += l * Math.Sin(g); }
            }
            double goc0 = Math.Abs(a) + Math.Abs(b) < 1e-9 ? 0 : Math.Atan2(b, a) / 4, chon = 0, tot = double.MaxValue;
            if (Math.Abs(goc0) < 0.01) goc0 = 0;
            int ng = m.NutNguon >= 0 ? m.NutNguon : m.NutNguonHong.Count > 0 ? m.NutNguonHong[0] : -1;
            for (int k = 0; k < 4; k++)
            {
                PhepChieu pc = new PhepChieu(); pc.Goc = goc0 + k * Math.PI / 2; double x0 = 1e99, x1 = -1e99, y0 = 1e99, y1 = -1e99, x = 0, y = 0;
                foreach (NutMang n in m.Nut) { pc.Quay(n.X, n.Y, out x, out y); x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); }
                bool lech = x1 - x0 < 0.8 * (y1 - y0);
                if (noc != null && noc.Count > 0) { pc.Quay(noc[0].X2 - noc[0].X1, noc[0].Y2 - noc[0].Y1, out x, out y); lech = Math.Abs(x) < Math.Abs(y); }
                if (ng >= 0) pc.Quay(m.Nut[ng].X, m.Nut[ng].Y, out x, out y);
                double diem = (lech ? 1e6 : 0) + (ng < 0 ? 0 : x - x0 + y - y0) + 1e-3 * k;
                if (diem < tot) { tot = diem; chon = pc.Goc; }
            }
            return chon;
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
                if (k.StartsWith("dung:tự nối ")) continue; // tên nội bộ của ống đứng máy tự nối (DungDoThi), bản vẽ không có trục này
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
}
