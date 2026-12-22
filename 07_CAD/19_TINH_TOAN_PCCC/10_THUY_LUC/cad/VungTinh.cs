using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThuyLuc
{
    // Mục 4.5: vùng tính — thứ tự C07 (TuDong), đầu trong đa giác, diện tích hợp ô, bao lồi để vẽ, bước đầu, khoảng cách đường ống.
    public static class VungTinh
    {
        // Thứ tự lấy đầu theo C07: đi từ h0 về nút gốc; tại mỗi nút v của đường, MỌI đầu rẽ ra từ v (mọi nhánh / phía của hàng) gộp một nhóm,
        // h0 trước rồi đầu gần v (theo ống) trước — hai phía chữ T xen kẽ ("hàng cuối chỉ lấy các đầu GẦN NÚT ống chính nhất" [KBT:23, 39, 60]).
        public static List<int> ThuTuC07(MangOng m, int dauChuDao, List<int> ungVien, int nutRe)
        {
            List<int> kq = new List<int>();
            if (m == null || dauChuDao < 0 || nutRe < 0) return kq;
            double[] dist; int[] cha;
            Dijkstra(m, nutRe, out dist, out cha);
            if (double.IsInfinity(dist[dauChuDao])) { kq.Add(dauChuDao); return kq; }
            Dictionary<int, int> viTri = new Dictionary<int, int>();
            List<int> duong = new List<int>();
            for (int v = dauChuDao; v >= 0; v = Cha(m, cha, v)) { viTri[v] = duong.Count; duong.Add(v); if (v == nutRe) break; }
            // nhóm theo vị trí v trên đường (đầu nằm ngay tại v hoặc rẽ ra từ v)
            List<int>[] nhom = new List<int>[duong.Count];
            HashSet<int> daCo = new HashSet<int>();
            List<int> uv = new List<int>(ungVien);
            if (!uv.Contains(dauChuDao)) uv.Add(dauChuDao);
            foreach (int c in uv)
            {
                if (!daCo.Add(c) || double.IsInfinity(dist[c])) continue;
                int v = c;
                while (!viTri.ContainsKey(v)) { v = Cha(m, cha, v); if (v < 0) break; }
                if (v < 0) continue;
                int t = viTri[v];
                if (nhom[t] == null) nhom[t] = new List<int>();
                nhom[t].Add(c);
            }
            for (int t = 0; t < duong.Count; t++)
            {
                if (nhom[t] == null) continue;
                // dist[] đo từ nút gốc nên dist[a] − dist[v] = chiều dài ống từ v tới a (a rẽ ra từ v)
                nhom[t].Sort(delegate(int a, int b)
                {
                    if ((a == dauChuDao) != (b == dauChuDao)) return a == dauChuDao ? -1 : 1;
                    int s = Tron(dist[a]).CompareTo(Tron(dist[b]));   // hai phía chữ T dài bằng nhau: không để nhiễu số thực (chiều vẽ) quyết định
                    return s != 0 ? s : a.CompareTo(b);
                });
                kq.AddRange(nhom[t]);
            }
            return kq;
        }

        // tới 0,1 mm; lệch mốc làm tròn một số lẻ để khoảng chia đều (8450/8 = 1056,25 mm) không rơi đúng mép, ở đó nhiễu 1e-9 cũng lật
        static double Tron(double x) { return Math.Round(x + 3.09017e-5, 4); }

        public static List<int> TrongDaGiac(MangOng m, List<double[]> daGiac, int tang)
        {
            List<int> kq = new List<int>();
            if (m == null || daGiac == null || daGiac.Count < 3) return kq;
            foreach (NutMang n in m.Nut)
                if (n.Loai == LoaiNut.DauPhun && (tang < 0 || n.Tang == tang) && Trong(daGiac, n.X, n.Y)) kq.Add(n.Id);
            return kq;
        }

        // Diện tích HỢP các ô chữ nhật a_n × a_d tâm tại mỗi đầu, trục xoay gocRad (PB tieu-chuan N1).
        // shortcut: O(n² log n), nâng lên quét có cây đoạn khi vùng > 2 000 đầu.
        public static double DienTichO(MangOng m, List<int> dau, double an, double ad, double gocRad)
        {
            if (dau == null || dau.Count == 0) return 0;
            List<double[]> o = OXoay(m, dau, an, ad, gocRad);
            List<double> xs = new List<double>();
            foreach (double[] r in o) { xs.Add(r[0]); xs.Add(r[1]); }
            xs.Sort();
            double tong = 0;
            List<double[]> kh = new List<double[]>();
            for (int i = 0; i + 1 < xs.Count; i++)
            {
                double x0 = xs[i], x1 = xs[i + 1];
                if (x1 - x0 <= 0) continue;
                double xm = 0.5 * (x0 + x1);
                kh.Clear();
                foreach (double[] r in o) if (r[0] <= xm && r[1] >= xm) kh.Add(new double[] { r[2], r[3] });
                if (kh.Count == 0) continue;
                kh.Sort(delegate(double[] a, double[] b) { return a[0].CompareTo(b[0]); });
                double dai = 0, s = kh[0][0], e = kh[0][1];
                for (int j = 1; j < kh.Count; j++)
                {
                    if (kh[j][0] > e) { dai += e - s; s = kh[j][0]; e = kh[j][1]; }
                    else if (kh[j][1] > e) e = kh[j][1];
                }
                dai += e - s;
                tong += dai * (x1 - x0);
            }
            return tong;
        }

        // Bao lồi các góc ô — CHỈ để VẼ khoanh vùng ({x, y} hệ chung)
        public static List<double[]> BaoLoiO(MangOng m, List<int> dau, double an, double ad, double gocRad)
        {
            List<double[]> diem = new List<double[]>();
            if (dau == null) return diem;
            double c = Math.Cos(gocRad), s = Math.Sin(gocRad);
            foreach (int id in dau)
            {
                NutMang n = m.Nut[id];
                for (int i = 0; i < 4; i++)
                {
                    double du = (i == 0 || i == 3) ? -an / 2 : an / 2, dv = i < 2 ? -ad / 2 : ad / 2;
                    diem.Add(new double[] { n.X + du * c - dv * s, n.Y + du * s + dv * c });
                }
            }
            return BaoLoi(diem);
        }

        public static double DienTich(List<double[]> daGiac)
        {
            if (daGiac == null || daGiac.Count < 3) return 0;
            double s = 0;
            for (int i = 0; i < daGiac.Count; i++)
            {
                double[] a = daGiac[i], b = daGiac[(i + 1) % daGiac.Count];
                s += a[0] * b[1] - b[0] * a[1];
            }
            return Math.Abs(s) / 2;
        }

        public static bool Trong(List<double[]> d, double x, double y)
        {
            if (d == null || d.Count < 3) return false;
            bool trong = false;
            for (int i = 0, j = d.Count - 1; i < d.Count; j = i++)
            {
                double xi = d[i][0], yi = d[i][1], xj = d[j][0], yj = d[j][1];
                if ((yi > y) != (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi) trong = !trong;
            }
            return trong;
        }

        // {a_n, a_d, gocRad}: a_n = trung vị bước giữa hai đầu kề nối thẳng qua ống (không qua đầu khác) dọc nhánh — đầu nối nhánh bằng
        // ống ngắn (arm-over) ghép cặp qua nút rẽ của ống ngắn; a_d = trung vị khoảng cách vuông góc giữa hai nhánh kề; gocRad = hướng trội
        // của nhánh; thiếu ⇒ 3 m (quy ước plugin) + canhBao (chỉ vùng TuDong cần: Stt, Ω dùng a_n·a_d; đa giác / Chọn chỉ hiện số)
        public static double[] BuocDau(MangOng m, List<int> dau) { string cb; return BuocDau(m, dau, out cb); }

        public static double[] BuocDau(MangOng m, List<int> dau, out string canhBao)
        {
            canhBao = "";
            List<int[]> cap; List<double> kc;
            CapKe(m, dau, out cap, out kc);
            double goc = HuongTroi(m, cap);
            double an = kc.Count > 0 ? TrungVi(kc) : TriSoTl.BUOC_MAC_DINH;
            List<double> khe = KheNhanh(m, dau, cap, goc, null);
            double ad = khe.Count > 0 ? TrungVi(khe) : TriSoTl.BUOC_MAC_DINH;
            if (m != null && dau != null && dau.Count >= 2 && (kc.Count == 0 || khe.Count == 0))
            {
                canhBao = "Không đo được " + (kc.Count == 0 ? (khe.Count == 0 ? "a_n, a_d" : "a_n (bước đầu dọc nhánh)") : "a_d (khoảng giữa hai nhánh)") +
                    " của vùng tính: tạm " + SoVn.VietGon(TriSoTl.BUOC_MAC_DINH, 2) + " m — nhập TL_Q1 hoặc vẽ đa giác vùng tính.";
            }
            return new double[] { an, ad, goc };
        }

        // K13: bước dọc nhánh và khoảng giữa hai nhánh kề > lMax hoặc < 1,5 m (5.2.22) ⇒ "handle–handle: x m"
        public static List<string> KiemKhoangCach(MangOng m, List<int> dau, double lMax)
        {
            List<string> kq = new List<string>();
            List<int[]> cap; List<double> kc;
            CapKe(m, dau, out cap, out kc);
            for (int i = 0; i < cap.Count; i++)
                if (kc[i] > lMax + TriSoTl.HOA || kc[i] < TriSoTl.KC_MIN - TriSoTl.HOA)
                    kq.Add(m.Nut[cap[i][0]].Handle + "–" + m.Nut[cap[i][1]].Handle + ": " + SoVn.VietGon(kc[i], 2) + " m");
            List<string[]> dai = new List<string[]>();
            List<double> khe = KheNhanh(m, dau, cap, HuongTroi(m, cap), dai);
            for (int i = 0; i < khe.Count; i++)
                if (khe[i] > lMax + TriSoTl.HOA || khe[i] < TriSoTl.KC_MIN - TriSoTl.HOA)
                    kq.Add(dai[i][0] + "–" + dai[i][1] + " (giữa hai nhánh): " + SoVn.VietGon(khe[i], 2) + " m");
            return kq;
        }

        public static double[] KhoangCachDuongOng(MangOng m, int tu)
        {
            double[] dist; int[] cha;
            Dijkstra(m, tu, out dist, out cha);
            return dist;
        }

        // ===== nội bộ =====
        internal static void Dijkstra(MangOng m, int tu, out double[] dist, out int[] doanCha)
        {
            int N = m.Nut.Count;
            dist = new double[N]; doanCha = new int[N];
            for (int i = 0; i < N; i++) { dist[i] = double.PositiveInfinity; doanCha[i] = -1; }
            if (tu < 0 || tu >= N) return;
            dist[tu] = 0;
            DongUuTien h = new DongUuTien();
            h.Them(0, tu);
            bool[] xong = new bool[N];
            while (h.Dem > 0)
            {
                double d; int u = h.Lay(out d);
                if (xong[u]) continue;
                xong[u] = true;
                foreach (int s in m.Nut[u].Ke)
                {
                    DoanMang dm = m.Doan[s];
                    int v = dm.Khac(u);
                    if (xong[v]) continue;
                    double nd = d + dm.L;
                    // hai đường dài bằng nhau ⇒ qua nút chỉ số nhỏ = toạ độ nhỏ (DungDoThi.XuatMang)
                    if (nd < dist[v] - TriSoTl.HOA || (nd <= dist[v] + TriSoTl.HOA && u < m.Doan[doanCha[v]].Khac(v))) { dist[v] = Math.Min(dist[v], nd); doanCha[v] = s; h.Them(dist[v], v); }
                }
            }
        }

        static int Cha(MangOng m, int[] doanCha, int v) { return doanCha[v] < 0 ? -1 : m.Doan[doanCha[v]].Khac(v); }

        // hàng đợi ưu tiên nhị phân (khoá double, giá trị int)
        internal class DongUuTien
        {
            List<double> k = new List<double>(); List<int> g = new List<int>();
            public int Dem { get { return k.Count; } }
            public void Them(double khoa, int v)
            {
                k.Add(khoa); g.Add(v);
                int i = k.Count - 1;
                while (i > 0) { int p = (i - 1) / 2; if (k[p] <= k[i]) break; Doi(i, p); i = p; }
            }
            public int Lay(out double khoa)
            {
                khoa = k[0]; int v = g[0];
                int c = k.Count - 1;
                k[0] = k[c]; g[0] = g[c]; k.RemoveAt(c); g.RemoveAt(c);
                int i = 0;
                while (true)
                {
                    int l = 2 * i + 1, r = l + 1, mn = i;
                    if (l < k.Count && k[l] < k[mn]) mn = l;
                    if (r < k.Count && k[r] < k[mn]) mn = r;
                    if (mn == i) break;
                    Doi(i, mn); i = mn;
                }
                return v;
            }
            void Doi(int a, int b) { double t = k[a]; k[a] = k[b]; k[b] = t; int u = g[a]; g[a] = g[b]; g[b] = u; }
        }

        static List<double[]> OXoay(MangOng m, List<int> dau, double an, double ad, double goc)
        {
            double c = Math.Cos(goc), s = Math.Sin(goc);
            List<double[]> o = new List<double[]>();
            foreach (int id in dau)
            {
                NutMang n = m.Nut[id];
                double x = n.X * c + n.Y * s, y = -n.X * s + n.Y * c;
                o.Add(new double[] { x - an / 2, x + an / 2, y - ad / 2, y + ad / 2 });
            }
            return o;
        }

        // Đầu cụt nối nhánh bằng ống ≤ LMAX_ONG_NGAN = ống ngắn arm-over / ống xuống vẽ trên mặt bằng (quy ước plugin, không phải trị số quy chuẩn).
        const double LMAX_ONG_NGAN = 1.0;

        // cặp đầu kề dọc nhánh: đi từ điểm gắn của đầu (chính đầu, hoặc nút rẽ / khuỷu cuối ống ngắn của đầu cụt) qua các nút Thuong
        // bậc 2 tới điểm gắn của một đầu khác của tập; kc = khoảng giữa hai đầu
        static void CapKe(MangOng m, List<int> dau, out List<int[]> cap, out List<double> kc)
        {
            cap = new List<int[]>(); kc = new List<double>();
            if (dau == null) return;
            HashSet<int> tap = new HashSet<int>(dau);
            Dictionary<int, int> gan = new Dictionary<int, int>(), tay = new Dictionary<int, int>(), dauTai = new Dictionary<int, int>();
            foreach (int h in tap)
            {
                if (m.Nut[h].Ke.Count != 1) continue;
                int s = m.Nut[h].Ke[0], v = m.Doan[s].Khac(h), buoc = 0;
                double L = m.Doan[s].L;
                if (L > LMAX_ONG_NGAN + 1e-9) continue;
                bool co = false;
                while (!tap.Contains(v) && m.Nut[v].Loai == LoaiNut.Thuong && m.Nut[v].Ke.Count >= 2 && buoc++ < 100000)
                {
                    if (m.Nut[v].Ke.Count >= 3) { co = true; break; }                        // nút rẽ trên nhánh
                    int sk = m.Nut[v].Ke[0] == s ? m.Nut[v].Ke[1] : m.Nut[v].Ke[0];
                    if (L + m.Doan[sk].L > LMAX_ONG_NGAN + 1e-9) { co = true; break; }         // khuỷu cuối ống ngắn (đầu cuối nhánh)
                    s = sk; v = m.Doan[sk].Khac(v); L += m.Doan[sk].L;
                }
                if (!co) continue;
                gan[h] = v; tay[h] = s;
                dauTai[v] = dauTai.ContainsKey(v) ? -1 : h;   // nhiều đầu chung một nút rẽ: không coi là arm-over
            }
            HashSet<long> daCo = new HashSet<long>();
            foreach (int h in dau)
            {
                int g;
                bool coGan = gan.TryGetValue(h, out g) && dauTai[g] == h;
                if (!coGan) g = h;
                foreach (int s0 in m.Nut[g].Ke)
                {
                    if (coGan && s0 == tay[h]) continue;
                    int s = s0, v = m.Doan[s0].Khac(g), buoc = 0, h2;
                    while ((h2 = DauTai(tap, dauTai, v)) < 0 && m.Nut[v].Loai == LoaiNut.Thuong && m.Nut[v].Ke.Count == 2 && buoc++ < 100000)
                    {
                        s = m.Nut[v].Ke[0] == s ? m.Nut[v].Ke[1] : m.Nut[v].Ke[0];
                        v = m.Doan[s].Khac(v);
                    }
                    if (h2 < 0 || h2 == h) continue;
                    long khoa = (long)Math.Min(h, h2) * (m.Nut.Count + 1) + Math.Max(h, h2);
                    if (!daCo.Add(khoa)) continue;
                    cap.Add(new int[] { Math.Min(h, h2), Math.Max(h, h2) });
                    kc.Add(Math.Sqrt(Sq(m.Nut[h].X - m.Nut[h2].X) + Sq(m.Nut[h].Y - m.Nut[h2].Y)));
                }
            }
        }
        // đầu của tập gắn tại nút v (đầu nằm ngay tại v, hoặc ống ngắn của đúng một đầu rẽ ra từ v); không ⇒ −1
        static int DauTai(HashSet<int> tap, Dictionary<int, int> dauTai, int v)
        {
            if (tap.Contains(v)) return v;
            int h;
            return dauTai.TryGetValue(v, out h) ? h : -1;
        }

        static double HuongTroi(MangOng m, List<int[]> cap)
        {
            double sc = 0, ss = 0;
            foreach (int[] c in cap)
            {
                double t = Math.Atan2(m.Nut[c[1]].Y - m.Nut[c[0]].Y, m.Nut[c[1]].X - m.Nut[c[0]].X);
                sc += Math.Cos(2 * t); ss += Math.Sin(2 * t);
            }
            if (sc == 0 && ss == 0) return 0;
            double g = 0.5 * Math.Atan2(ss, sc);
            if (Math.Abs(g) < 1e-12) g = 0;
            return g;
        }

        // khoảng vuông góc giữa hai nhánh kề (nhánh = nhóm đầu nối bởi cặp kề); khe < 0,1 m coi là cùng đường (hai phía chữ T)
        static List<double> KheNhanh(MangOng m, List<int> dau, List<int[]> cap, double goc, List<string[]> dai)
        {
            List<double> kq = new List<double>();
            if (dau == null || dau.Count == 0) return kq;
            Dictionary<int, int> me = new Dictionary<int, int>();
            foreach (int h in dau) me[h] = h;
            foreach (int[] c in cap) { int a = Goc(me, c[0]), b = Goc(me, c[1]); if (a != b) me[a] = b; }
            Dictionary<int, double[]> tam = new Dictionary<int, double[]>();
            foreach (int h in dau)
            {
                int r = Goc(me, h);
                double[] t;
                if (!tam.TryGetValue(r, out t)) { t = new double[3]; tam[r] = t; }
                t[0] += m.Nut[h].X; t[1] += m.Nut[h].Y; t[2] += 1;
            }
            double nx = -Math.Sin(goc), ny = Math.Cos(goc);
            List<double[]> lech = new List<double[]>();
            foreach (KeyValuePair<int, double[]> kv in tam)
                lech.Add(new double[] { (kv.Value[0] * nx + kv.Value[1] * ny) / kv.Value[2], kv.Key });
            lech.Sort(delegate(double[] a, double[] b) { return a[0].CompareTo(b[0]); });
            for (int i = 0; i + 1 < lech.Count; i++)
            {
                double k = lech[i + 1][0] - lech[i][0];
                if (k < 0.1) continue;
                kq.Add(k);
                if (dai != null) dai.Add(new string[] { m.Nut[(int)lech[i][1]].Handle, m.Nut[(int)lech[i + 1][1]].Handle });
            }
            return kq;
        }

        static int Goc(Dictionary<int, int> me, int x) { while (me[x] != x) { me[x] = me[me[x]]; x = me[x]; } return x; }

        static double TrungVi(List<double> ds)
        {
            List<double> s = new List<double>(ds); s.Sort();
            int n = s.Count;
            return n % 2 == 1 ? s[n / 2] : 0.5 * (s[n / 2 - 1] + s[n / 2]);
        }

        internal static List<double[]> BaoLoi(List<double[]> p)
        {
            List<double[]> d = new List<double[]>(p);
            d.Sort(delegate(double[] a, double[] b) { int s = a[0].CompareTo(b[0]); return s != 0 ? s : a[1].CompareTo(b[1]); });
            if (d.Count < 3) return d;
            List<double[]> h = new List<double[]>();
            for (int lan = 0; lan < 2; lan++)
            {
                int dau = h.Count;
                for (int i = 0; i < d.Count; i++)
                {
                    double[] q = lan == 0 ? d[i] : d[d.Count - 1 - i];
                    while (h.Count >= dau + 2 && Cross(h[h.Count - 2], h[h.Count - 1], q) <= 0) h.RemoveAt(h.Count - 1);
                    h.Add(q);
                }
                h.RemoveAt(h.Count - 1);
            }
            return h;
        }

        static double Cross(double[] o, double[] a, double[] b) { return (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0]); }
        static double Sq(double x) { return x * x; }
    }
}
