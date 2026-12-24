using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThuyLuc
{
    /// Một đường nóc trên mặt bằng (Line trên layer PCCC_TT_NOC). X, Y: m, hệ chung; ZNoc, ZHien: cao tim ống so với sàn ở nóc, ở mái hiên.
    public class NocMai { public int Tang; public double X1, Y1, X2, Y2, ZNoc, ZHien; public string Kieu = MaiNha.KEO; public double Buoc = MaiNha.BUOC; /* m, chiều dài mỗi cấp */ }

    /// Mặt mái của một tầng: ống theo kèo dốc đều từ nóc xuống mái hiên, hoặc giật cấp (từng cấp ngang, xuống bằng đoạn đứng).
    /// shortcut: nóc coi là đường thẳng dài vô hạn; hai cánh nhà nóc vuông góc trên một tầng thì tách thành hai khung tầng.
    public class MaiNha
    {
        public const string KEO = "keo", CAP = "cap";
        public const double BUOC = 6, DOC = 0.15;                 // quy ước plugin: chiều dài cấp (m), độ dốc để gợi ý cao nóc
        public const int DN_CHINH = 65;                           // quy ước plugin: ống từ cỡ này chạy theo chiều dốc thì treo ngang
        const double SONG = 0.26, HOA_Z = 0.005, HOA_XY = 1e-3;   // sin 15°: lệch hướng nóc ít hơn là chạy dọc nóc; m: coi là cùng cao độ, cùng chỗ

        readonly List<NocMai> noc; readonly double rong;

        /// rong: m, từ nóc tới mái hiên; xa hơn thì giữ cao độ mái hiên.
        public MaiNha(List<NocMai> noc, double rong) { this.noc = noc; this.rong = rong; }

        static double Cach(NocMai n, double x, double y)
        {
            double ux = n.X2 - n.X1, uy = n.Y2 - n.Y1;
            return Math.Abs((x - n.X1) * uy - (y - n.Y1) * ux) / Math.Max(1e-9, Math.Sqrt(ux * ux + uy * uy));
        }

        static double CachNoc(List<NocMai> ds, double x, double y) { double d = double.MaxValue; foreach (NocMai n in ds) d = Math.Min(d, Cach(n, x, y)); return d; }

        int SoCap(NocMai n) { return Math.Max(1, (int)Math.Ceiling(rong / n.Buoc - HOA_XY)); }

        double CaoTheo(NocMai n, double x, double y)
        {
            double d = Math.Min(Cach(n, x, y), rong);
            if (rong < HOA_XY) return n.ZNoc;
            if (n.Kieu != CAP) return n.ZNoc - (n.ZNoc - n.ZHien) * d / rong;
            // cấp trong cùng ở cao độ nóc, cấp ngoài cùng ở cao độ mái hiên; đúng ranh thì thuộc cấp phía nóc
            int so = SoCap(n), k = Math.Max(0, Math.Min(so - 1, (int)Math.Ceiling((d - HOA_XY) / n.Buoc) - 1));
            return so == 1 ? n.ZHien : n.ZNoc - (n.ZNoc - n.ZHien) * k / (so - 1);
        }

        /// Cao tim ống so với sàn tại (x, y): cao nhất trong các mái, nên hai nóc gặp nhau thành rãnh.
        public double Cao(double x, double y)
        {
            double z = double.MinValue; foreach (NocMai n in noc) z = Math.Max(z, CaoTheo(n, x, y));
            return z;
        }

        /// Đường ống thẳng trên mặt bằng từ (x1, y1) tới (x2, y2): các đỉnh {x, y, z} so với sàn, gãy ở nóc, ở rãnh; giật cấp có đoạn đứng ở ranh cấp.
        public List<double[]> Duong(double x1, double y1, double x2, double y2)
        {
            List<double> t = new List<double> { 0, 1 };
            foreach (NocMai n in noc)
            {
                double l = Math.Sqrt((n.X2 - n.X1) * (n.X2 - n.X1) + (n.Y2 - n.Y1) * (n.Y2 - n.Y1)); if (l < 1e-9) continue;
                double a = ((x1 - n.X1) * (n.Y2 - n.Y1) - (y1 - n.Y1) * (n.X2 - n.X1)) / l, b = ((x2 - n.X1) * (n.Y2 - n.Y1) - (y2 - n.Y1) * (n.X2 - n.X1)) / l;
                if (Math.Abs(b - a) < 1e-9) continue;
                List<double> moc = new List<double> { 0, rong };
                if (n.Kieu == CAP) for (int k = 1; k < SoCap(n); k++) moc.Add(k * n.Buoc);
                foreach (double s in moc) { t.Add((s - a) / (b - a)); t.Add((-s - a) / (b - a)); }
            }
            t = Xep(t);
            // rãnh: trong từng khoảng mỗi mái là một đường thẳng, hai mái cắt nhau ở đâu thì gãy ở đó
            List<double> them = new List<double>(t);
            for (int k = 0; k + 1 < t.Count; k++)
                for (int i = 0; i < noc.Count; i++)
                    for (int j = i + 1; j < noc.Count; j++)
                    {
                        double[] p = HaiDau(x1, y1, x2, y2, t[k], t[k + 1], delegate(double x, double y) { return CaoTheo(noc[i], x, y) - CaoTheo(noc[j], x, y); });
                        if (p[0] * p[1] < 0) them.Add(t[k] + (t[k + 1] - t[k]) * p[0] / (p[0] - p[1]));
                    }
            t = Xep(them);
            List<double[]> kq = new List<double[]>();
            for (int k = 0; k + 1 < t.Count; k++)
            {
                double[] z = HaiDau(x1, y1, x2, y2, t[k], t[k + 1], Cao);
                Noi(kq, x1 + (x2 - x1) * t[k], y1 + (y2 - y1) * t[k], z[0]); Noi(kq, x1 + (x2 - x1) * t[k + 1], y1 + (y2 - y1) * t[k + 1], z[1]);
            }
            return kq;
        }

        static List<double> Xep(List<double> t)
        {
            t = t.FindAll(delegate(double x) { return x >= 0 && x <= 1; }); t.Sort();
            List<double> kq = new List<double>(); foreach (double x in t) if (kq.Count == 0 || x - kq[kq.Count - 1] > 1e-7) kq.Add(x);
            if (kq.Count > 1) kq[kq.Count - 1] = 1;
            return kq;
        }

        // giá trị ở hai đầu khoảng [a, b] của hàm thẳng trong khoảng, đo ở 1/3 và 2/3: đúng ranh cấp thì hai bên hai cao độ
        static double[] HaiDau(double x1, double y1, double x2, double y2, double a, double b, Func<double, double, double> f)
        {
            double u = a + (b - a) / 3, v = b - (b - a) / 3, p = f(x1 + (x2 - x1) * u, y1 + (y2 - y1) * u), q = f(x1 + (x2 - x1) * v, y1 + (y2 - y1) * v);
            return new double[] { 2 * p - q, 2 * q - p };
        }

        static double Kc(double[] a, double[] b) { return Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1]) + (a[2] - b[2]) * (a[2] - b[2])); }

        // thêm đỉnh; bỏ đỉnh trùng, đỉnh nằm giữa đoạn thẳng
        static void Noi(List<double[]> ds, double x, double y, double z)
        {
            double[] p = { x, y, z }; int n = ds.Count;
            if (n > 0 && Kc(ds[n - 1], p) < 1e-6) return;
            if (n > 1 && Kc(ds[n - 2], ds[n - 1]) + Kc(ds[n - 1], p) - Kc(ds[n - 2], p) < 1e-9) ds.RemoveAt(n - 1);
            ds.Add(p);
        }

        static double Dai(List<double[]> ds) { double l = 0; for (int i = 1; i < ds.Count; i++) l += Kc(ds[i - 1], ds[i]); return l; }

        // ống đứng nối tầng, nhánh xuống tủ, cạnh ảo: hai đầu theo cao độ nút, không có cao độ riêng
        static bool Mem(DoanMang d) { return d.OngDung || d.NhanhHong || d.Khoa == MangOng.KHOA_NGUON_AO; }

        /// Tự nhận nóc của tầng từ mạng: ống nhánh cho chiều dốc; nóc = ống chính DN ≥ 65 vuông góc nhánh, có nhánh hai bên, gần giữa bề rộng nhất; không có ⇒ giữa bề rộng.
        /// Trả {x1, y1, x2, y2}, null = không đủ ống nhánh.
        public static double[] TuNhan(MangOng m, int tang)
        {
            double c2 = 0, s2 = 0; List<DoanMang> nhanh = new List<DoanMang>(), chinh = new List<DoanMang>();
            foreach (DoanMang d in m.Doan)
            {
                NutMang a = m.Nut[d.Tu], b = m.Nut[d.Toi]; double dx = b.X - a.X, dy = b.Y - a.Y, l = Math.Sqrt(dx * dx + dy * dy);
                if (Mem(d) || a.Tang != tang || l < HOA_XY) continue;
                if (d.Dn >= DN_CHINH) { chinh.Add(d); continue; }
                nhanh.Add(d); c2 += (dx * dx - dy * dy) / l; s2 += 2 * dx * dy / l; // góc nhân đôi: hai chiều của một hướng cộng nhau, hướng vuông góc trừ nhau
            }
            if (nhanh.Count == 0 || Math.Abs(c2) + Math.Abs(s2) < 1e-6) return null;
            double g = 0.5 * Math.Atan2(s2, c2), ux = Math.Cos(g), uy = Math.Sin(g), s0 = double.MaxValue, s1 = double.MinValue, v0 = double.MaxValue, v1 = double.MinValue;
            List<NutMang> dau = m.Nut.FindAll(n => n.Tang == tang && n.Loai == LoaiNut.DauPhun);
            if (dau.Count == 0) foreach (DoanMang d in nhanh) { dau.Add(m.Nut[d.Tu]); dau.Add(m.Nut[d.Toi]); }
            foreach (NutMang n in dau)
            {
                double s = n.X * ux + n.Y * uy, v = n.Y * ux - n.X * uy;
                s0 = Math.Min(s0, s); s1 = Math.Max(s1, s); v0 = Math.Min(v0, v); v1 = Math.Max(v1, v);
            }
            if (s1 - s0 < HOA_XY) return null;
            double giua = 0.5 * (s0 + s1), tot = giua, gan = 0.25 * (s1 - s0); // quy ước plugin: "gần giữa" = nửa trong của bề rộng
            foreach (DoanMang d in chinh)
                foreach (int i in new int[] { d.Tu, d.Toi })
                {
                    NutMang n = m.Nut[i], k = m.Nut[d.Khac(i)]; double dx = k.X - n.X, dy = k.Y - n.Y, s = n.X * ux + n.Y * uy;
                    if (Math.Abs(dx * ux + dy * uy) > SONG * Math.Sqrt(dx * dx + dy * dy) || Math.Abs(s - giua) >= gan - 1e-9) continue;
                    bool trai = false, phai = false;
                    foreach (int e in n.Ke) if (!Mem(m.Doan[e]) && m.Doan[e].Dn < DN_CHINH) { NutMang q = m.Nut[m.Doan[e].Khac(i)]; double h = q.X * ux + q.Y * uy - s; if (h > HOA_XY) phai = true; else if (h < -HOA_XY) trai = true; }
                    if (trai && phai) { gan = Math.Abs(s - giua); tot = s; }
                }
            if (v1 - v0 < 1) { v0 -= 0.5; v1 += 0.5; }
            return new double[] { tot * ux - v0 * uy, tot * uy + v0 * ux, tot * ux - v1 * uy, tot * uy + v1 * ux };
        }

        /// m, từ nóc tới đầu phun xa nhất của tầng (không có đầu phun: tới nút ống xa nhất).
        public static double BeRong(MangOng m, int tang, List<NocMai> noc)
        {
            double dau = 0, nut = 0;
            foreach (NutMang n in m.Nut)
                if (n.Tang == tang && n.Ke.Exists(e => !Mem(m.Doan[e]))) { double d = CachNoc(noc, n.X, n.Y); nut = Math.Max(nut, d); if (n.Loai == LoaiNut.DauPhun) dau = Math.Max(dau, d); }
            return dau > HOA_XY ? dau : nut;
        }

        /// Áp mái và cao độ riêng của ống vào mạng vừa dựng phẳng: đặt NutMang.Z, ZDau, DoanMang.Duong, L. Không có mái, mọi ống cùng cao độ với nút ⇒ không đổi gì.
        public static void Ap(MangOng m, List<NocMai> noc)
        {
            if (noc.Count == 0 && !m.Doan.Exists(d => !Mem(d) && (d.ZTu != m.Nut[d.Tu].Z || d.ZToi != m.Nut[d.Toi].Z))) return;
            int soNut = m.Nut.Count, soDoan = m.Doan.Count; double[] zCu = new double[soNut], daiCu = new double[soDoan];
            List<double[]>[] ong = new List<double[]>[soDoan];      // đường từng ống chưa kể đoạn đứng ở hai đầu; null = ống mềm
            for (int i = 0; i < soNut; i++) zCu[i] = m.Nut[i].Z;
            for (int i = 0; i < soDoan; i++)
            {
                DoanMang d = m.Doan[i]; NutMang a = m.Nut[d.Tu], b = m.Nut[d.Toi]; daiCu[i] = Mem(d) ? Math.Abs(a.Z - b.Z) : Kc(new double[] { a.X, a.Y, a.Z }, new double[] { b.X, b.Y, b.Z });
                if (!Mem(d)) { ong[i] = new List<double[]>(); Noi(ong[i], a.X, a.Y, d.ZTu); Noi(ong[i], b.X, b.Y, d.ZToi); }
            }
            HashSet<int> coMai = new HashSet<int>(), ngang = new HashSet<int>(); foreach (NocMai n in noc) coMai.Add(n.Tang);
            foreach (int t in coMai) ApTang(m, t, noc.FindAll(n => n.Tang == t), ong, ngang);
            for (int i = 0; i < soNut; i++) ApNut(m, i, coMai.Contains(m.Nut[i].Tang), ong, ngang);
            for (int i = 0; i < soDoan; i++)
            {
                DoanMang d = m.Doan[i]; NutMang a = m.Nut[d.Tu], b = m.Nut[d.Toi]; double dai = Math.Abs(a.Z - b.Z);
                if (ong[i] != null)
                {
                    List<double[]> p = new List<double[]>(); Noi(p, a.X, a.Y, a.Z); foreach (double[] q in ong[i]) Noi(p, q[0], q[1], q[2]); Noi(p, b.X, b.Y, b.Z);
                    dai = Dai(p); d.Duong = p.Count > 2 ? p : null;
                }
                if (d.Khoa != MangOng.KHOA_NGUON_AO && Math.Abs(dai - daiCu[i]) > 1e-9) d.L += dai - daiCu[i]; // cộng phần chênh: ống cong giữ độ dài cung
            }
        }

        static void ApTang(MangOng m, int tang, List<NocMai> noc, List<double[]>[] ong, HashSet<int> ngang)
        {
            TangQuet tq = m.Tang.Find(t => t.Chi == tang); double san = tq == null ? 0 : tq.CaoSan; int rieng = 0;
            MaiNha mai = new MaiNha(noc, BeRong(m, tang, noc)); Dictionary<int, int> chuoi = new Dictionary<int, int>();  // nút ⇒ chuỗi ống chính chạy theo chiều dốc
            Func<int, int> goc = null; goc = delegate(int v) { int c; if (!chuoi.TryGetValue(v, out c)) chuoi[v] = c = v; return c == v ? v : chuoi[v] = goc(c); };
            List<int> theoMai = new List<int>();
            for (int i = 0; i < ong.Length; i++)
            {
                DoanMang d = m.Doan[i]; NutMang a = m.Nut[d.Tu], b = m.Nut[d.Toi]; if (ong[i] == null || a.Tang != tang) continue;
                if (d.ZRieng) { rieng++; continue; }
                ong[i] = mai.Duong(a.X, a.Y, b.X, b.Y); theoMai.Add(i);
                foreach (double[] p in ong[i]) p[2] += san;
                NocMai n = noc[0]; foreach (NocMai k in noc) if (Cach(k, 0.5 * (a.X + b.X), 0.5 * (a.Y + b.Y)) < Cach(n, 0.5 * (a.X + b.X), 0.5 * (a.Y + b.Y))) n = k;
                double dx = b.X - a.X, dy = b.Y - a.Y, ux = n.X2 - n.X1, uy = n.Y2 - n.Y1;
                if (d.Dn >= DN_CHINH && Math.Abs(dx * uy - dy * ux) > SONG * Math.Sqrt((dx * dx + dy * dy) * (ux * ux + uy * uy))) { ngang.Add(i); chuoi[goc(d.Tu)] = goc(d.Toi); }
            }
            // chuỗi có đầu phun gắn thẳng vào ống là ống nhánh cỡ lớn: đầu phải sát mái ⇒ theo mái
            HashSet<int> coDau = new HashSet<int>(); Dictionary<int, double> thap = new Dictionary<int, double>();
            foreach (int v in new List<int>(chuoi.Keys)) if (m.Nut[v].Loai == LoaiNut.DauPhun && m.Nut[v].Ke.Count <= 2) coDau.Add(goc(v));
            foreach (int i in theoMai)
            {
                if (!ngang.Contains(i)) continue;
                int c = goc(m.Doan[i].Tu); if (coDau.Contains(c)) { ngang.Remove(i); continue; }
                double z = thap.ContainsKey(c) ? thap[c] : double.MaxValue; foreach (double[] p in ong[i]) z = Math.Min(z, p[2]); thap[c] = z;
            }
            foreach (int i in theoMai) if (ngang.Contains(i)) foreach (double[] p in ong[i]) p[2] = thap[goc(m.Doan[i].Tu)];
            string ten = "Tầng " + (tq == null ? "" : tq.Ten); NocMai khac = tq == null ? null : noc.Find(n => Math.Abs(n.ZHien - tq.CaoOng) > HOA_Z);
            if (khac != null) m.CanhBao.Add(ten + ": ống theo mái (nóc " + SoVn.VietGon(khac.ZNoc, 3) + " m, mái hiên " + SoVn.VietGon(khac.ZHien, 3) + " m so với sàn), không dùng cao tim ống " + SoVn.VietGon(tq.CaoOng, 3) + " m của thẻ Tầng.");
            NocMai mot = noc.Find(n => n.Kieu == CAP && mai.rong >= HOA_XY && mai.SoCap(n) == 1 && Math.Abs(n.ZNoc - n.ZHien) > HOA_Z);
            if (mot != null) m.CanhBao.Add(ten + ": mái giật cấp chỉ có một cấp (từ nóc tới đầu phun xa nhất " + SoVn.VietGon(mai.rong, 2) + " m, mỗi cấp " + SoVn.VietGon(mot.Buoc, 2) + " m) nên mọi ống ở cao mái hiên " + SoVn.VietGon(mot.ZHien, 3) + " m, không dùng cao nóc " + SoVn.VietGon(mot.ZNoc, 3) + " m: giảm chiều dài cấp hoặc chọn mái theo kèo.");
            if (rieng > 0) m.CanhBao.Add("Tầng " + (tq == null ? "" : tq.Ten) + " có mái: " + rieng + " đoạn ống có cao độ riêng (XData z hoặc Z thật) giữ nguyên, không theo mái.");
        }

        // cao độ nút = cao độ của nhóm ống giữ nút; nhóm khác cao độ: một ống thì đoạn đứng nằm trong ống đó, từ hai ống thì chung một đoạn đứng riêng
        static void ApNut(MangOng m, int i, bool coMai, List<double[]>[] ong, HashSet<int> ngang)
        {
            NutMang n = m.Nut[i]; List<List<int>> nhom = new List<List<int>>(); List<double> cao = new List<double>();
            foreach (int e in n.Ke)
            {
                if (ong[e] == null) continue;
                double z = ong[e][m.Doan[e].Tu == i ? 0 : ong[e].Count - 1][2]; int k = cao.FindIndex(x => Math.Abs(x - z) < HOA_Z);
                if (k < 0) { k = cao.Count; cao.Add(z); nhom.Add(new List<int>()); }
                nhom[k].Add(e);
            }
            if (cao.Count == 0) return;
            Predicate<int> theoMai = e => !m.Doan[e].ZRieng && !ngang.Contains(e);
            Func<int, double[]> diem = k => new double[] { coMai ? n.Loai == LoaiNut.DauPhun && nhom[k].Exists(theoMai) ? 1 : 0 : -Math.Abs(cao[k] - n.Z), nhom[k].Count, DnLon(m, nhom[k]).Dn, -cao[k] };
            int giu = 0;
            for (int k = 1; k < cao.Count; k++) { double[] p = diem(k), q = diem(giu); int j = 0; while (j < 3 && p[j] == q[j]) j++; if (p[j] > q[j]) giu = k; }
            if (Math.Abs(cao[giu] - n.Z) > 1e-9) { if (n.Loai == LoaiNut.DauPhun && !n.ZDauRieng) n.ZDau += cao[giu] - n.Z; n.Z = cao[giu]; }
            for (int k = 0; k < cao.Count; k++)
            {
                if (k == giu || nhom[k].Count < 2) continue;
                DoanMang lon = DnLon(m, nhom[k]), d = new DoanMang(); NutMang v = new NutMang();
                v.Id = m.Nut.Count; v.Tang = n.Tang; v.X = n.X; v.Y = n.Y; v.Z = cao[k]; m.Nut.Add(v);
                d.Id = m.Doan.Count; d.Tu = i; d.Toi = v.Id; d.Dn = lon.Dn; d.NguonDn = lon.NguonDn; d.Khoa = lon.Khoa; d.KtGhiDe = lon.KtGhiDe; d.ZTu = n.Z; d.ZToi = v.Z; d.L = Math.Abs(v.Z - n.Z); m.Doan.Add(d);
                foreach (int e in nhom[k]) { if (m.Doan[e].Tu == i) m.Doan[e].Tu = v.Id; else m.Doan[e].Toi = v.Id; n.Ke.Remove(e); v.Ke.Add(e); }
                n.Ke.Add(d.Id); v.Ke.Add(d.Id);
            }
        }

        static DoanMang DnLon(MangOng m, List<int> ds) { DoanMang d = m.Doan[ds[0]]; foreach (int e in ds) if (m.Doan[e].Dn > d.Dn) d = m.Doan[e]; return d; }
    }
}
