// Phép tính 15 — hình mặt cắt vẽ theo số đang tính: màn hình, PNG và bản vẽ cùng dùng một HinhPhang. File THUẦN. C# 5.
// Cao độ vẽ đúng tỉ lệ (m); bề ngang chỉ là sơ đồ, tính theo cao chữ c. Mọi chữ trong hình cùng một cao c.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThongGio
{
    public static class HinhTg
    {
        /// Cần kq.A (bằng áp suất) hoặc kq.B (NFPA 204). Toạ độ m, v hướng lên. soChu: nhà cao bằng mấy lần chữ (lớn = hình cao và hẹp, từ 24 trở lên thì chữ không chen nhau).
        public static HinhPhang Tao(KqTg kq, double soChu = 34)
        {
            But b = new But();
            if (kq != null && kq.A != null) CanBang(b, kq.A, soChu);
            else if (kq != null && kq.B != null) LopKhoi(b, kq.B, soChu);
            return b.H;
        }

        // ----- Cách 0: hai cửa trên một bức tường, mặt phẳng cân bằng áp suất ở giữa -----
        static void CanBang(But b, ApSuatKq k, double soChu)
        {
            double dinh = Math.Max(k.Z2 + k.Cao2 / 2, k.Z1 + k.Cao1 / 2), T = dinh * 1.1, c = b.C = T / soChu;
            const double TRAI = -9, PHAI = 18, CHU = 1.8;

            // tường: phần đặc giữa hai ô cửa (hai ô chờm nhau thì nhập một)
            double a1 = k.Z1 - k.Cao1 / 2, a2 = k.Z1 + k.Cao1 / 2, b1 = k.Z2 - k.Cao2 / 2;
            b.Tuong(0, 1, 0, Math.Min(a1, b1)); b.Tuong(0, 1, a2, b1); b.Tuong(0, 1, dinh, T);

            b.Chu(CHU, T + 1.1 * c, "TRẦN NHÀ", -1); b.Chu(CHU, -1.3 * c, "SÀN NHÀ", -1);
            // chữ bên phải: đứng trên trục của nó; trục sát nhau thì đẩy chữ ra và kẻ nét dẫn
            double[] truc = { k.Z1, k.Z0, k.Z2 }, vc = { k.Z1 + c, k.Z0, k.Z2 }, nua = { 0.8 * c, 1.8 * c, 1.8 * c };
            Day(vc, nua, 0, T);
            b.Chu(CHU, vc[0], "TÂM CỬA BÙ KHÍ", -1);
            b.Chu(CHU, vc[1] + c, "MẶT PHẲNG CÂN", -1); b.Chu(CHU, vc[1] - c, "BẰNG ÁP SUẤT", -1);
            b.Chu(CHU, vc[2] + c, "TÂM CỬA", -1); b.Chu(CHU, vc[2] - c, "THOÁT KHÓI", -1);
            for (int i = 0; i < 3; i++) if (Math.Abs(vc[i] - truc[i] - (i == 0 ? c : 0)) > 0.3 * c) b.Net("TRUC", false, 1, truc[i], CHU - 0.2, vc[i]);

            b.KichThuoc(-4.5, 0, k.Z1, "z1", k.Z1, T); b.KichThuoc(-6.5, 0, k.Z0, "z0", k.Z0, T); b.KichThuoc(-8.5, 0, k.Z2, "z2", k.Z2, T);
            string t1 = "H1 = " + So(k.H1), t2 = "H2 = " + So(k.H2);
            double[] vk = { k.Z1 + k.H1 / 2, k.Z0 + k.H2 / 2 };
            Day(vk, new double[] { HinhPhang.RongChu(t1, c) / 2 + 0.25 * c, HinhPhang.RongChu(t2, c) / 2 + 0.25 * c }, 0, T);
            b.Do(15.6, k.Z1, k.Z0, t1, vk[0]); b.Do(15.6, k.Z0, k.Z2, t2, vk[1]);
            b.KichThuoc(17.6, k.Z1, k.Z2, "H", k.H, T);

            // trục vẽ sau chữ: tự ngắt ở chỗ có chữ. Mũi tên nằm ngay trên trục của cửa
            b.Ngang("NET", 0, TRAI, PHAI, false); b.Ngang("NET", T, TRAI, PHAI, false);
            b.Ngang("TRUC", k.Z2, TRAI, -4, true); b.Ngang("TRUC", k.Z2, 0, PHAI, true);
            b.Ngang("TRUC", k.Z1, -5, -4, true); b.Ngang("TRUC", k.Z1, 0, PHAI, true);
            b.Ngang("TRUC", k.Z0, -7, 16, true);
            b.MuiTen("KHI", -3.8, k.Z1, -0.3, k.Z1); b.MuiTen("KHOI", -0.3, k.Z2, -3.8, k.Z2);
        }

        // ----- Cách 1: nhà xưởng có nóc gió, lớp khói dưới mái -----
        static void LopKhoi(But b, NfpaKq k, double soChu)
        {
            double T = k.H, c = b.C = T / soChu;
            const double NHA = 18.8, CHAY = 14.8, NOC1 = 6.4, NOC2 = 12.4;
            double nocCao = Math.Min(Math.Max(2 * k.HvNho, 3.2 * c), 0.4 * T), day = T - nocCao, diem = day - 2.5 * c, tam = T - nocCao / 2, tc = T - k.HvNho; // diem: đỉnh tường; nóc quá thấp / quá cao thì vẽ quy ước, ô cửa ở tam; tc: tâm cửa thật, cho kích thước

            double cua = Math.Min(k.Cao1, diem);
            b.Tuong(-0.8, 0, cua, diem); b.Tuong(NHA, NHA + 0.8, 0, diem);
            b.Net("NET", false, -0.8, diem, NOC1, day); b.Net("NET", false, NHA + 0.8, diem, NOC2, day);
            b.Net("NET", false, NOC1 - 1, T, NOC2 + 1, T);
            double ho = 0.3 * nocCao; // nửa cao ô cửa ở hông nóc gió
            foreach (double u in new double[] { NOC1, NOC2 }) { b.Net("NET", false, u, day, u, tam - ho); b.Net("NET", false, u, tam + ho, u, T); }

            // đám cháy và cột khói lên tới đáy lớp khói
            double len = Math.Min(k.Zs, diem), cao = Math.Min(1, 0.5 * k.Zs / (4.5 * c)), nuaCot = Math.Min(3.8, 2.5 + 0.2 * len / c); // len: cột khói không vẽ quá đỉnh tường
            double[] lua = { -2.5, 0, -1.7, 3, -0.9, 1.7, 0, 4.5, 0.9, 1.8, 1.7, 3.2, 2.5, 0 };
            for (int i = 0; i < lua.Length; i += 2) { lua[i] += CHAY; lua[i + 1] *= c * cao; }
            b.Net("KHOI", true, lua);
            b.Net("LOP_KHOI", false, CHAY - 2.5, 0, CHAY - nuaCot, len); b.Net("LOP_KHOI", false, CHAY + 2.5, 0, CHAY + nuaCot, len);
            b.MuiTen("KHOI", CHAY, len * 0.62, CHAY, len * 0.95);

            double khi = Math.Max(Math.Min(cua, k.Zs) / 2, 1.8 * c); // khí vào dưới lớp khói
            b.Chu(CHAY, -1.3 * c, "ĐÁM CHÁY", 0); b.Chu(3, khi + c, "KHÔNG KHÍ", -1); b.Chu(3, khi - c, "VÀO", -1); b.Chu(NOC1 - 3.7, tam, "KHÓI RA", 1);
            double lop = Math.Max((k.Zs + T) / 2, k.Zs + 1.2 * c); if (lop > diem - c && diem - c > k.Zs + c) lop = diem - c;
            if (T - k.Zs > 2.4 * c) b.Chu(NHA / 2, lop, "LỚP KHÓI", 0);

            b.KichThuoc(-4.4, 0, k.Zs, "zs", k.Zs, T); b.KichThuoc(-6.4, 0, T, "H", k.H, T);
            bool coHv = k.HvNho > 0;
            if (coHv) b.KichThuoc(NHA + 3, tc, T, "hv", k.HvNho, T);
            b.KichThuoc(NHA + 5, k.Zs, tc, "d", k.Dk, T);

            // lớp khói: nét ngang xám dày, không tô đặc vì monochrome.ctb in mọi màu thành đen
            for (double v = k.Zs + 0.6 * c; v < T - 0.2 * c; v += 0.6 * c)
            {
                double lui = v <= diem ? 0 : v >= day ? NOC1 : NOC1 * (v - diem) / (day - diem);
                b.Ngang("LOP_KHOI", v, lui + 0.2, v >= day ? NOC2 - 0.2 : NHA - lui - 0.2, false);
            }
            b.Ngang("NET", 0, -6.9, NHA + 0.8, false);
            b.Ngang("TRUC", k.Zs, -4.9, NHA + 5.5, true);
            b.Ngang("TRUC", T, -6.9, NOC1 - 1, true); b.Ngang("TRUC", T, NOC2 + 1, NHA + (coHv ? 3.5 : 5.5), true);
            if (coHv) b.Ngang("TRUC", tc, tc < day ? NHA + 1.3 : NOC2 + 4, NHA + 5.5, true); // thấp hơn nóc gió thì bắt đầu ngoài tường
            b.MuiTen("KHI", -3.6, khi, 2.5, khi); b.MuiTen("KHOI", NOC1 - 0.3, tam, NOC1 - 3.3, tam); b.MuiTen("KHOI", NOC2 + 0.3, tam, NOC2 + 3.3, tam);
        }

        static string So(double x) { return SoVn.Viet(x, 2) + " m"; }

        /// Dời ít nhất để các đoạn [v − nua, v + nua] (xếp từ dưới lên) không đè nhau và nằm trong [duoi, tren].
        static void Day(double[] v, double[] nua, double duoi, double tren)
        {
            for (int i = 0; i < v.Length; i++) v[i] = Math.Max(v[i], i == 0 ? duoi + nua[0] : v[i - 1] + nua[i - 1] + nua[i]);
            for (int i = v.Length - 1; i >= 0; i--) v[i] = Math.Min(v[i], i == v.Length - 1 ? tren - nua[i] : v[i + 1] - nua[i + 1] - nua[i]);
        }

        /// Bút vẽ: u theo cao chữ C, v theo m.
        class But
        {
            public readonly HinhPhang H = new HinhPhang();
            public double C;
            readonly List<double[]> hop = new List<double[]>(); // khung chữ đã đặt {u1, v1, u2, v2} (m)

            string L(string ten)
            {
                string day = "PCCC_TT_TG_" + ten;
                if (H.Lop.ContainsKey(day)) return day;
                LopPhang l = new LopPhang();
                l.Mau = (short)(ten == "KHI" ? 5 : ten == "KHOI" ? 1 : ten == "TRUC" || ten == "TUONG" ? 8 : ten == "LOP_KHOI" ? 9 : 7);
                l.Net = ten == "NET" ? 35 : 13;
                H.Lop[day] = l;
                return day;
            }

            NetPhang Them(string lop, params double[] d) // u, v đều theo m
            {
                NetPhang n = new NetPhang(); n.Lop = L(lop);
                for (int i = 0; i < d.Length; i += 2) n.Dinh.Add(new double[] { d[i], d[i + 1], 0 });
                H.Net.Add(n);
                return n;
            }

            public void Net(string lop, bool kin, params double[] d)
            {
                double[] m = (double[])d.Clone();
                for (int i = 0; i < m.Length; i += 2) m[i] *= C;
                Them(lop, m).Kin = kin;
            }

            /// can: -1 chữ bắt đầu ở u, 0 giữa, 1 kết thúc ở u. v: giữa chữ.
            public void Chu(double u, double v, string chu, int can)
            {
                double w = HinhPhang.RongChu(chu, C), x = u * C - (can + 1) * w / 2;
                Dat(u * C, v, 0, chu, can); hop.Add(new double[] { x, v - 0.7 * C, x + w, v + 0.7 * C });
            }

            void Dat(double u, double v, double goc, string chu, int can)
            {
                ChuPhang t = new ChuPhang(); t.U = u; t.V = v; t.Cao = C; t.Goc = goc; t.Can = can; t.Chu = chu; t.Lop = L("CHU");
                H.Chu.Add(t);
            }

            /// Kích thước đứng ở cột u; chữ quay dọc bên trái, giữa đoạn, không đè nét sàn, không vượt tren.
            public void KichThuoc(double u, double v1, double v2, string ten, double so, double tren)
            {
                string chu = ten + " = " + So(so); double[] v = { (v1 + v2) / 2 };
                Day(v, new double[] { HinhPhang.RongChu(chu, C) / 2 }, 0.3 * C, tren);
                Do(u, v1, v2, chu, v[0]);
            }

            public void Do(double u, double v1, double v2, string chu, double vChu)
            {
                double x = u * C, w = HinhPhang.RongChu(chu, C) / 2, e = 0.4 * C;
                Them("KT", x, v1 - e, x, v2 + e);
                foreach (double v in new double[] { v1, v2 }) Them("KT", x - e, v - e, x + e, v + e).Day = 0.12 * C;
                Dat(x - 0.95 * C, vChu, Math.PI / 2, chu, 0);
                hop.Add(new double[] { x - 1.65 * C, vChu - w, x - 0.25 * C, vChu + w });
            }

            /// Đoạn tường đặc: khung + gạch chéo 45°. Cao ≤ 0 ⇒ không vẽ.
            public void Tuong(double u1, double u2, double v1, double v2)
            {
                if (!(v2 - v1 > 1e-6 * C)) return;
                Net("NET", true, u1, v1, u2, v1, u2, v2, u1, v2);
                double x1 = u1 * C, r = (u2 - u1) * C;
                for (double v = v1 - r + 0.6 * C; v < v2; v += 0.6 * C)
                {
                    double t1 = Math.Max(0, v1 - v), t2 = Math.Min(r, v2 - v);
                    if (t2 > t1) Them("TUONG", x1 + t1, v + t1, x1 + t2, v + t2);
                }
            }

            /// Nét ngang ngắt ở chỗ có chữ; chamGach: gạch dài, chấm (layer DASHED của CAD không có chấm nên tự chia nét).
            public void Ngang(string lop, double v, double u1, double u2, bool chamGach)
            {
                double x = u1 * C, het = u2 * C; double[] buoc = { 2.4 * C, 0.5 * C, 0.35 * C, 0.5 * C };
                if (!chamGach) { Khuc(lop, v, x, het); return; }
                for (int i = 0; x < het - 1e-9 * C; i++)
                {
                    double y = Math.Min(het, x + buoc[i % 4]);
                    if (i % 2 == 0) Khuc(lop, v, x, y);
                    x = y;
                }
            }

            void Khuc(string lop, double v, double x1, double x2)
            {
                double le = 0.3 * C;
                foreach (double[] h in hop)
                    if (v > h[1] && v < h[3] && x1 < h[2] + le && x2 > h[0] - le)
                    {
                        if (h[0] - le > x1) Khuc(lop, v, x1, h[0] - le);
                        if (h[2] + le < x2) Khuc(lop, v, h[2] + le, x2);
                        return;
                    }
                if (x2 - x1 > 0.02 * C) Them(lop, x1, v, x2, v);
            }

            public void MuiTen(string lop, double u1, double v1, double u2, double v2)
            {
                double x1 = u1 * C, x2 = u2 * C, d = Math.Sqrt((x2 - x1) * (x2 - x1) + (v2 - v1) * (v2 - v1));
                if (!(d > 0)) return;
                double p = (x2 - x1) / d, q = (v2 - v1) / d, a = Math.Min(1.8 * C, 0.8 * d), n = 0.28 * a, xg = x2 - a * p, vg = v2 - a * q;
                Them(lop, x1, v1, xg, vg).Day = 0.12 * C;
                Them(lop, x2, v2, xg - n * q, vg + n * p, xg + n * q, vg - n * p).To = true;
            }
        }
    }
}
