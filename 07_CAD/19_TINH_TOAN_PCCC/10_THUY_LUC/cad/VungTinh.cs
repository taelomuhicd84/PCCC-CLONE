using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThuyLuc
{
    // Mục 4.5: vùng tính — thứ tự C07 (TuDong), thứ tự gần dần của vùng gọn, đầu trong đa giác, diện tích hợp ô, bao lồi để vẽ, bước đầu, khoảng cách đường ống.
    public static class VungTinh
    {
        // Thứ tự lấy đầu theo C07: đi từ h0 về nút gốc; tại mỗi chỗ rẽ của đường, MỌI đầu rẽ ra (mọi nhánh / phía của hàng) gộp một nhóm,
        // h0 trước rồi đầu gần chỗ rẽ (theo ống) trước — hai phía chữ T xen kẽ ("hàng cuối chỉ lấy các đầu GẦN NÚT ống chính nhất" [KBT:23, 39, 60]).
        // Hai đường về gốc bằng hệt nhau (h0 giữa cạnh xa của vòng) ⇒ đi CẢ HAI, nhóm theo khoảng cách từ h0 tới chỗ rẽ: chọn một đường theo toạ độ thì nhà lật gương cho vùng khác
        // nhom (nếu cần): nhom[i] = vị trí đứng đầu nhóm hoà nhau (cùng chỗ rẽ, cùng khoảng cách, cùng cỡ ống) có đầu thứ i; trong nhóm lấy đầu nào trước cũng đúng C07
        public static List<int> ThuTuC07(MangOng m, int dauChuDao, List<int> ungVien, int nutRe, List<int> nhom = null)
        {
            List<int> kq = new List<int>();
            if (m == null || dauChuDao < 0 || nutRe < 0) return kq;
            double[] dist, can, distH, canH; int[] cha; List<int> xaDan = new List<int>();
            Dijkstra(m, nutRe, out dist, out cha, out can, xaDan);
            double D = dist[dauChuDao], C = can[dauChuDao];
            if (double.IsInfinity(D)) { kq.Add(dauChuDao); return kq; }
            Dijkstra(m, dauChuDao, out distH, out cha, out canH);
            // re[v]: từ h0 tới chỗ v rẽ khỏi đường; xa dần gốc nên nút phía gốc của v đã có re
            double[] re = new double[m.Nut.Count]; bool[] co = new bool[m.Nut.Count];
            foreach (int v in xaDan)
            {
                re[v] = D - dist[v];
                if (dist[v] + distH[v] > D + 2 * TriSoTl.HOA || can[v] + canH[v] < C * (1 - 2e-5))
                {
                    re[v] = double.PositiveInfinity;
                    foreach (int s in m.Nut[v].Ke) { int u = m.Doan[s].Khac(v); if (co[u] && dist[u] + m.Doan[s].L <= dist[v] + TriSoTl.HOA) re[v] = Math.Min(re[v], re[u]); }
                }
                co[v] = true;
            }
            HashSet<int> uv = new HashSet<int>(ungVien); uv.Add(dauChuDao);
            foreach (int c in uv) if (!double.IsInfinity(dist[c])) kq.Add(c);
            Comparison<int> soSanh = delegate(int a, int b)
            {
                int s = Tron(re[a]).CompareTo(Tron(re[b]));
                if (s == 0 && (a == dauChuDao) != (b == dauChuDao)) return a == dauChuDao ? -1 : 1;
                if (s == 0) s = Tron(dist[a]).CompareTo(Tron(dist[b]));   // dist đo từ gốc: cùng chỗ rẽ thì hơn kém nhau đúng bằng chiều dài nhánh. Hai phía chữ T dài bằng nhau: không để nhiễu số thực (chiều vẽ) quyết định
                return s != 0 ? s : Bac(can[b]).CompareTo(Bac(can[a]));
            };
            Xep(kq, soSanh, nhom);
            return kq;
        }

        // Thứ tự lấy đầu của vùng GỌN (đối chiếu K20): gần h0 trước, đo thẳng trên mặt bằng. Cách đều thì đầu có đường ống về nguồn dài hơn, rồi ống nhỏ hơn trước
        // (bất lợi hơn, và không theo cách vẽ); vẫn hoà ⇒ cùng nhóm, như ThuTuC07. dist, can: từ nguồn
        internal static List<int> ThuTuGan(MangOng m, int h0, List<int> ungVien, double[] dist, double[] can, List<int> nhom)
        {
            List<int> kq = new List<int>(ungVien); NutMang g = m.Nut[h0];
            Func<int, double> xa = delegate(int h) { return Tron(Math.Sqrt(Sq(m.Nut[h].X - g.X) + Sq(m.Nut[h].Y - g.Y))); };
            Xep(kq, delegate(int a, int b)
            {
                if (a == h0 || b == h0) return a == b ? 0 : a == h0 ? -1 : 1;
                int s = xa(a).CompareTo(xa(b));
                if (s == 0) s = Tron(dist[b]).CompareTo(Tron(dist[a]));
                return s != 0 ? s : Bac(can[b]).CompareTo(Bac(can[a]));
            }, nhom);
            return kq;
        }

        static void Xep(List<int> ds, Comparison<int> soSanh, List<int> nhom)
        {
            ds.Sort(delegate(int a, int b) { int s = soSanh(a, b); return s != 0 ? s : a.CompareTo(b); });
            if (nhom != null) for (int i = 0; i < ds.Count; i++) nhom.Add(i > 0 && soSanh(ds[nhom[i - 1]], ds[i]) == 0 ? nhom[i - 1] : i);
        }

        // tới 0,1 mm; lệch mốc làm tròn một số lẻ để khoảng chia đều (8450/8 = 1056,25 mm) không rơi đúng mép, ở đó nhiễu 1e-9 cũng lật
        static double Tron(double x) { return Math.Round(x + 3.09017e-5, 4); }

        public static List<int> TrongDaGiac(MangOng m, List<double[]> daGiac, int tang)
        {
            List<int> kq = new List<int>();
            if (m == null || daGiac == null || daGiac.Count < 3) return kq;
            foreach (NutMang n in m.Nut)
                if (n.Loai == LoaiNut.DauPhun && (tang < 0 || n.Tang == tang) && (Trong(daGiac, n.X, n.Y) || TrenCanh(daGiac, n.X, n.Y))) kq.Add(n.Id);
            return kq;
        }

        // Diện tích HỢP các ô chữ nhật a_n × a_d tâm tại mỗi đầu, trục xoay gocRad (PB tieu-chuan N1).
        // shortcut: O(n² log n), nâng lên quét có cây đoạn khi vùng > 2 000 đầu.
        public static double DienTichO(MangOng m, List<int> dau, double an, double ad, double gocRad)
        {
            if (dau == null || dau.Count == 0) return 0;
            List<double[]> o = OXoay(m, dau, an, ad, gocRad);
            o.Sort(delegate(double[] a, double[] b) { return a[2].CompareTo(b[2]); });
            List<double> xs = new List<double>();
            foreach (double[] r in o) { xs.Add(r[0]); xs.Add(r[1]); }
            xs.Sort();
            double tong = 0;
            for (int i = 0; i + 1 < xs.Count; i++)
            {
                double x0 = xs[i], x1 = xs[i + 1];
                if (x1 - x0 <= 0) continue;
                double xm = 0.5 * (x0 + x1);
                double dai = 0, s = 0, e = 0; bool co = false;
                foreach (double[] r in o)
                {
                    if (r[0] > xm || r[1] < xm) continue;
                    if (!co) { s = r[2]; e = r[3]; co = true; }
                    else if (r[2] > e) { dai += e - s; s = r[2]; e = r[3]; }
                    else if (r[3] > e) e = r[3];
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

        // đa giác bắt điểm vào đúng đầu phun: đầu trên cạnh (lệch ≤ 1 mm) thuộc vùng — Trong() chỉ nhận cạnh trái / dưới, bỏ sót im lặng đầu trên cạnh phải / trên
        static bool TrenCanh(List<double[]> d, double x, double y)
        {
            for (int i = 0; i < d.Count; i++)
            {
                double[] a = d[i], b = d[(i + 1) % d.Count]; double ux = b[0] - a[0], uy = b[1] - a[1], l2 = ux * ux + uy * uy;
                double t = l2 > 0 ? Math.Max(0, Math.Min(1, ((x - a[0]) * ux + (y - a[1]) * uy) / l2)) : 0, dx = a[0] + t * ux - x, dy = a[1] + t * uy - y;
                if (dx * dx + dy * dy <= 1e-6) return true;
            }
            return false;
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
        // ống ngắn (arm-over) ghép cặp qua nút rẽ của ống ngắn; a_d = trung vị khoảng cách vuông góc giữa hai nhánh NẰM CẠNH NHAU (KheNhanh); gocRad = hướng trội
        // của nhánh; thiếu ⇒ 3 m (quy ước plugin) + canhBao, a_n chỉ đo được ở dưới nửa số đầu ⇒ canhBao (chỉ vùng TuDong cần: Stt, Ω dùng a_n·a_d; đa giác / Chọn chỉ hiện số)
        public static double[] BuocDau(MangOng m, List<int> dau) { string cb; return BuocDau(m, dau, out cb); }

        public static double[] BuocDau(MangOng m, List<int> dau, out string canhBao)
        {
            canhBao = "";
            List<int[]> cap; List<double> kc; string so;
            CapKe(m, dau, out cap, out kc, out so);
            double goc = HuongTroi(m, dau, cap);
            double an = kc.Count > 0 ? TrungVi(kc) : TriSoTl.BUOC_MAC_DINH;
            List<double> khe = KheNhanh(m, dau, cap, goc, an, null);
            double ad = khe.Count > 0 ? TrungVi(khe) : TriSoTl.BUOC_MAC_DINH;
            if (m != null && dau != null && dau.Count >= 2 && (kc.Count == 0 || khe.Count == 0))
            {
                canhBao = "Không đo được " + (kc.Count == 0 ? (khe.Count == 0 ? "a_n, a_d" : "a_n (bước đầu dọc nhánh)") : "a_d (khoảng giữa hai nhánh)") +
                    " của vùng tính: tạm " + SoVn.VietGon(TriSoTl.BUOC_MAC_DINH, 2) + " m — nhập TL_Q1 hoặc vẽ đa giác vùng tính.";
            }
            else if (kc.Count > 0)
            {
                HashSet<int> co = new HashSet<int>(); foreach (int[] c in cap) co.UnionWith(c);
                if (2 * co.Count < dau.Count) canhBao = "Bước đầu dọc nhánh a_n = " + SoVn.VietGon(an, 2) + " m chỉ đo được ở " + co.Count + "/" + dau.Count + " đầu phun, có thể nhỏ hơn thật: kiểm lại, cần thì nhập TL_Q1 hoặc vẽ đa giác vùng tính.";
            }
            if (so != "") canhBao += (canhBao == "" ? "" : " ") + so;
            return new double[] { an, ad, goc };
        }

        // K13: bước dọc nhánh và khoảng giữa hai nhánh kề > lMax hoặc < 1,5 m (5.2.22) ⇒ "handle–handle: x m"
        public static List<string> KiemKhoangCach(MangOng m, List<int> dau, double lMax)
        {
            List<string> kq = new List<string>();
            List<int[]> cap; List<double> kc; string so;
            CapKe(m, dau, out cap, out kc, out so);
            for (int i = 0; i < cap.Count; i++)
                if (kc[i] > lMax + TriSoTl.HOA || kc[i] < TriSoTl.KC_MIN - TriSoTl.HOA)
                    kq.Add(m.Nut[cap[i][0]].Handle + "–" + m.Nut[cap[i][1]].Handle + ": " + SoVn.VietGon(kc[i], 2) + " m");
            List<string[]> dai = new List<string[]>();
            List<double> khe = KheNhanh(m, dau, cap, HuongTroi(m, dau, cap), TriSoTl.BUOC_MAC_DINH, dai);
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
        internal static void Dijkstra(MangOng m, int tu, out double[] dist, out int[] doanCha) { double[] can; Dijkstra(m, tu, out dist, out doanCha, out can); }

        // can[v] = Σ L/DN⁵ dọc đường, chỉ để phân xử khi chiều dài BẰNG nhau: lấy phía ống nhỏ (bất lợi); phân xử bằng toạ độ thì nhà lật gương cho kết quả khác, có khi thấp hơn nửa
        // xaDan (nếu cần): các nút theo thứ tự xa dần tu, nút cha luôn đứng trước
        internal static void Dijkstra(MangOng m, int tu, out double[] dist, out int[] doanCha, out double[] can, List<int> xaDan = null)
        {
            int N = m.Nut.Count;
            dist = new double[N]; doanCha = new int[N]; can = new double[N];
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
                xong[u] = true; if (xaDan != null) xaDan.Add(u);
                foreach (int s in m.Nut[u].Ke)
                {
                    DoanMang dm = m.Doan[s];
                    int v = dm.Khac(u);
                    if (xong[v]) continue;
                    double nd = d + dm.L, nc = can[u] + (dm.Dn > 0 ? dm.L / Math.Pow(dm.Dn, 5) : 0);
                    int c = nd < dist[v] - TriSoTl.HOA ? 1 : nd > dist[v] + TriSoTl.HOA ? -1 : Bac(nc).CompareTo(Bac(can[v]));
                    // hoà cả hai ⇒ qua nút chỉ số nhỏ = toạ độ nhỏ (DungDoThi.XuatMang)
                    if (c > 0 || (c == 0 && u < m.Doan[doanCha[v]].Khac(v))) { dist[v] = Math.Min(dist[v], nd); can[v] = nc; doanCha[v] = s; h.Them(dist[v], v); }
                }
            }
        }

        // mức sức cản làm tròn tới 1e-5 (nhiễu số thực không lật)
        static double Bac(double can) { return can > 0 ? Math.Round(Math.Log(can) + 3.09017e-6, 5) : double.NegativeInfinity; }
        // a xa hơn b (> 0): đường dài hơn, bằng nhau thì ống nhỏ hơn; 0 = như nhau
        internal static int SoXa(double[] dist, double[] can, int a, int b) { return Math.Abs(dist[a] - dist[b]) > TriSoTl.HOA ? dist[a].CompareTo(dist[b]) : Bac(can[a]).CompareTo(Bac(can[b])); }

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
        // bậc 2 tới điểm gắn của một đầu khác của tập; kc = khoảng giữa hai đầu; canhBao: xem BoCapPhong
        static void CapKe(MangOng m, List<int> dau, out List<int[]> cap, out List<double> kc, out string canhBao)
        {
            cap = new List<int[]>(); kc = new List<double>(); canhBao = ""; List<int[]> ong = new List<int[]>();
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
                    kc.Add(Kc(m, h, h2));
                    ong.Add(coGan ? new int[] { h, h2, g, m.Doan[s0].Khac(g), v } : v != h2 ? new int[] { h2, h, v, m.Doan[s].Khac(v), g } : new int[] { h, h2, g, -1, v });
                }
            }
            canhBao = BoCapPhong(m, dau, cap, kc, ong);
        }

        // Hai đầu kề lệch phía nhau so với ống đi qua chỗ rẽ của ống ngắn: hai đầu so le trên MỘT nhánh, hay hai phòng hai bên hành lang (nhánh vào phòng không quá 1 m)?
        // Coi nhầm hai phòng là một nhánh thì a_n là khoảng cách qua ống chính, Ω, q1, PB thấp: KHÔNG an toàn. Cỡ ống không phân biệt được (ống nhánh, ống hành lang đều to dần về nguồn) nên xét chỗ đặt đầu (quy ước plugin):
        //   ben: có đoạn ống mang đầu khác chạy song song, cách 1–4,5 m ⇒ là nhánh trong một phòng rộng;
        //   phong: hàng đầu cùng phía cách nhau ≤ 4,5 m ⇒ mỗi phía đã tự đủ bước, không cần đầu phía kia ⇒ hai dãy phòng;
        //   thua: cùng phía cách nhau hơn 4,5 m mà đầu phía kia nằm xen giữa, cách đều được ⇒ đầu so le trên một nhánh.
        // Đọc là hai phòng thì bỏ cặp. Trả câu báo kèm toạ độ khi không chắc. ong[i] = {đầu trên ống ngắn; đầu kia; nút rẽ của nó; nút kế trên ống về phía đầu kia (−1: không có ống ngắn); chỗ gắn của đầu kia}
        static string BoCapPhong(MangOng m, List<int> dau, List<int[]> cap, List<double> kc, List<int[]> ong)
        {
            const double GAN = 1.5 * TriSoTl.BUOC_MAC_DINH; HashSet<int> bo = new HashSet<int>(), dauPhong = new HashSet<int>(); int[] so = new int[2]; string[] cho = new string[2];
            for (int i = 0; i < ong.Count; i++)
            {
                if (ong[i][3] < 0) continue;
                int a = ong[i][0], b = ong[i][1]; NutMang g = m.Nut[ong[i][2]], w = m.Nut[ong[i][3]]; double ux = w.X - g.X, uy = w.Y - g.Y, l = Math.Sqrt(ux * ux + uy * uy);
                if (l < 1e-3) continue;
                ux /= l; uy /= l; Func<int, double> doc = delegate(int x) { return (m.Nut[x].X - g.X) * ux + (m.Nut[x].Y - g.Y) * uy; }, lech = delegate(int x) { return (m.Nut[x].Y - g.Y) * ux - (m.Nut[x].X - g.X) * uy; };
                double va = lech(a), vb = lech(b), ta = doc(a), tb = doc(b), cung = double.PositiveInfinity; int pa = Phia(va), pb = Phia(vb); bool xen = false;
                // ống ngắn và nhánh một đầu ở hai phía cùng một tê: bước giữa hai đầu của một hàng ngang qua ống chính, hay hai phòng đối diện? Dưới 3 m thì không lấy: bước tạm 3 m cho q1 lớn hơn
                if (pa == 0 && pb == 0 && ta < -0.1 && tb > 0.1 && m.Nut[b].Ke.Count == 1 && kc[i] < TriSoTl.BUOC_MAC_DINH - TriSoTl.HOA) { bo.Add(i); dauPhong.Add(a); Ghi(m, 0, a, b, so, cho); continue; }
                if (pa == pb) continue;
                foreach (int x in dau)
                {
                    if (x == a || x == b || m.Nut[x].Tang != m.Nut[a].Tang) continue;
                    double v = lech(x), t = doc(x); int p = Phia(v);
                    bool quaB = p == pa && t > tb && Math.Abs(v) <= Math.Max(LMAX_ONG_NGAN, Math.Abs(va)) + 0.1, quaA = p == pb && t < ta && Math.Abs(v) <= Math.Max(LMAX_ONG_NGAN, Math.Abs(vb)) + 0.1;
                    if (!quaB && !quaA) continue;
                    cung = Math.Min(cung, Kc(m, x, quaB ? a : b)); xen |= Kc(m, x, quaB ? b : a) <= GAN;
                }
                bool phong = cung <= GAN + TriSoTl.HOA, thua = !phong && xen && kc[i] <= GAN;
                if (!phong && pa * pb == 0) continue;      // một đầu trên ống, đầu kia ống ngắn, không có gì cho thấy là phòng: nhánh thường
                bool ben = NhanhBen(m, ong, i, ux, uy, GAN);
                if (ben && !phong) continue;
                int k = ben || thua || (double.IsPositiveInfinity(cung) && kc[i] > TriSoTl.BUOC_MAC_DINH + TriSoTl.HOA) ? 1 : 0; if (k == 0) { bo.Add(i); dauPhong.Add(a); if (ong[i][4] != b) dauPhong.Add(b); }
                Ghi(m, k, a, b, so, cho);
            }
            // đầu đã đọc là của một phòng thì khoảng sang phòng cạnh nó (dọc ống hành lang) cũng không phải bước dọc nhánh
            for (int i = cap.Count - 1; i >= 0; i--) if (bo.Contains(i) || dauPhong.Contains(cap[i][0]) || dauPhong.Contains(cap[i][1])) { cap.RemoveAt(i); kc.RemoveAt(i); }
            if (so[0] + so[1] == 0) return "";
            return "Đầu phun trên ống ngắn không quá 1 m, lệch phía nhau, không phân biệt chắc chắn được đầu so le trên một nhánh với phòng hai bên hành lang: " +
                (so[0] > 0 ? so[0] + " cặp đọc là hai phòng, không lấy khoảng giữa hai đầu làm bước a_n" + cho[0] : "") + (so[0] > 0 && so[1] > 0 ? "; " : "") +
                (so[1] > 0 ? so[1] + " cặp đọc là cùng một nhánh, a_n lấy cả khoảng giữa hai đầu (nếu thật ra là hai phòng thì q1, PB thấp hơn thật)" + cho[1] : "") + ". Kiểm lại, đọc sai thì nhập TL_Q1 hoặc vẽ đa giác vùng tính.";
        }
        static void Ghi(MangOng m, int k, int a, int b, int[] so, string[] cho)
        {
            if (so[k]++ == 0) cho[k] = ", ví dụ hai đầu tại (" + SoVn.VietGon(m.Nut[a].X, 2) + "; " + SoVn.VietGon(m.Nut[a].Y, 2) + ") và (" + SoVn.VietGon(m.Nut[b].X, 2) + "; " + SoVn.VietGon(m.Nut[b].Y, 2) + ")";
        }
        static int Phia(double lech) { return lech > 0.1 ? 1 : lech < -0.1 ? -1 : 0; }

        // có đoạn ống nối hai đầu kề khác chạy song song với ống của cặp i (hướng ux, uy), cách hơn 1 m tới xa, hình chiếu dọc ống phủ nhau
        static bool NhanhBen(MangOng m, List<int[]> ong, int i, double ux, double uy, double xa)
        {
            NutMang p = m.Nut[ong[i][2]], q = m.Nut[ong[i][4]]; double nua = Math.Abs((q.X - p.X) * ux + (q.Y - p.Y) * uy) / 2;
            foreach (int[] o in ong)
            {
                NutMang r = m.Nut[o[2]], s = m.Nut[o[4]]; double x = s.X - r.X, y = s.Y - r.Y, l = Math.Sqrt(x * x + y * y), dx = (r.X + s.X - p.X - q.X) / 2, dy = (r.Y + s.Y - p.Y - q.Y) / 2, kc = Math.Abs(ux * dy - uy * dx);
                if (l > 0.1 && r.Tang == p.Tang && kc > LMAX_ONG_NGAN && kc <= xa + TriSoTl.HOA && Math.Abs(ux * y - uy * x) <= LECH_SONG_SONG * l && Math.Abs(ux * dx + uy * dy) <= nua + l / 2 - 0.1) return true;
            }
            return false;
        }
        static double Kc(MangOng m, int a, int b) { return Math.Sqrt(Sq(m.Nut[a].X - m.Nut[b].X) + Sq(m.Nut[a].Y - m.Nut[b].Y)); }

        // đầu của tập gắn tại nút v (đầu nằm ngay tại v, hoặc ống ngắn của đúng một đầu rẽ ra từ v); không ⇒ −1
        static int DauTai(HashSet<int> tap, Dictionary<int, int> dauTai, int v)
        {
            if (tap.Contains(v)) return v;
            int h;
            return dauTai.TryGetValue(v, out h) ? h : -1;
        }

        // không có cặp nào (mỗi nhánh một đầu) ⇒ theo đoạn ngang dài nhất của nhánh: đặt cứng trục X thì bản vẽ xoay 90° đo ra bước khác. Không nhánh nào có đoạn ngang ⇒ macDinh
        // Mỗi đầu một phiếu, đầu có ống đi qua nửa phiếu: đầu của hành lang nằm trên ống chính không được kéo hướng nhánh về hướng ống chính
        static double HuongTroi(MangOng m, List<int> dau, List<int[]> cap, double macDinh = 0)
        {
            List<double> phieu = new List<double>();
            if (cap.Count == 0 && dau != null) { cap = new List<int[]>(); foreach (int h in dau) { List<int[]> d = DoanNgangDai(m, h); cap.AddRange(d); foreach (int[] x in d) phieu.Add((m.Nut[h].Ke.Count == 1 ? 1.0 : 0.5) / d.Count); } }
            double sc = 0, ss = 0, c0 = 0, s0 = 0;
            for (int i = 0; i < cap.Count; i++)
            {
                int[] c = cap[i]; double t = Math.Atan2(m.Nut[c[1]].Y - m.Nut[c[0]].Y, m.Nut[c[1]].X - m.Nut[c[0]].X), w = phieu.Count > 0 ? phieu[i] : 1;
                sc += w * Math.Cos(2 * t); ss += w * Math.Sin(2 * t); if (c0 == 0 && s0 == 0) { c0 = sc; s0 = ss; }
            }
            if (cap.Count == 0) return macDinh;
            if (sc * sc + ss * ss < 1e-12 * cap.Count * cap.Count) { sc = c0; ss = s0; }      // nhánh ngang và nhánh dọc nhiều bằng nhau: lấy theo cặp đầu tiên (TuDong đưa vào theo thứ tự C07 ⇒ nhánh của đầu chủ đạo), không để nhiễu số thực chọn
            double g = 0.5 * Math.Atan2(ss, sc);
            if (Math.Abs(g) < 1e-12) g = 0;
            return g;
        }

        // {nút, nút} hai mút đoạn thẳng nằm ngang dài nhất từ đầu h tới nút rẽ đầu tiên (dài bằng nhau thì lấy hết): ống nối ngay vào đầu có thể là khúc quặt ngang hoặc ống đứng.
        // cuoi (nếu cần): nút dừng của từng phía, tức chỗ nhánh gắn vào ống chính (hoặc đầu cụt).
        // Đi quá 1 m mà ống to lên thì đã ra ống chính (nhánh nối vào cuối ống chính không có nút rẽ)
        static List<int[]> DoanNgangDai(MangOng m, int h, List<int> cuoi = null)
        {
            List<int[]> kq = new List<int[]>(); double dai = 1e-3;
            foreach (int s0 in m.Nut[h].Ke)
            {
                int s = s0, a = h, v = m.Doan[s0].Khac(h), buoc = 0;
                while (true)
                {
                    double x = m.Nut[v].X - m.Nut[a].X, y = m.Nut[v].Y - m.Nut[a].Y, l = Math.Sqrt(x * x + y * y);
                    if (l > dai + TriSoTl.HOA) { kq.Clear(); dai = l; }
                    if (l >= dai - TriSoTl.HOA) kq.Add(new int[] { a, v });
                    if (m.Nut[v].Loai != LoaiNut.Thuong || m.Nut[v].Ke.Count != 2 || buoc++ >= 100000) break;
                    int sk = m.Nut[v].Ke[0] == s ? m.Nut[v].Ke[1] : m.Nut[v].Ke[0], w = m.Doan[sk].Khac(v); if (dai > LMAX_ONG_NGAN && m.Doan[sk].Dn > m.Doan[s].Dn) break;
                    double ux = m.Nut[w].X - m.Nut[v].X, uy = m.Nut[w].Y - m.Nut[v].Y, lu = Math.Sqrt(ux * ux + uy * uy);
                    if (x * ux + y * uy <= 0 || Math.Abs(x * uy - y * ux) > LECH_SONG_SONG * l * lu) a = v;      // rẽ hướng: đoạn thẳng mới bắt đầu từ v
                    s = sk; v = w;
                }
                if (cuoi != null) cuoi.Add(v);
            }
            return kq;
        }

        // Khoảng vuông góc từ mỗi khoảng đầu trên nhánh sang nhánh song song GẦN NHẤT ở từng phía mà hình chiếu dọc nhánh phủ nhau (mỗi khoảng đầu một số ⇒ trung vị tự theo số đầu); < 0,1 m là cùng đường.
        // Chiếu chung mọi nhánh lên một phương thì nhánh phía kia ống chính, phòng khác, nhánh cụt xen giữa làm a_d nhỏ hơn thật ⇒ Ω, q1, PB thấp: KHÔNG an toàn.
        // Khe > 6 m, hoặc > 4,5 m và hơn 1,5 lần khe phía kia, là sang phòng khác, không phải bước nhánh (quy ước plugin).
        // Nhánh 1 đầu chỉ dùng khi không còn gì khác, hoặc khi quá nửa số đầu là nhánh 1 đầu (hành lang mỗi phòng một đầu): vài nhánh của một sảnh nhỏ không được quyết định bước cả tầng. dai != null (K13): mọi cặp nhánh, kể cả nhánh 1 đầu, mỗi cặp một dòng
        static List<double> KheNhanh(MangOng m, List<int> dau, List<int[]> cap, double goc, double an, List<string[]> dai)
        {
            List<double> kq = new List<double>();
            if (dau == null || dau.Count == 0) return kq;
            Dictionary<int, int> me = new Dictionary<int, int>();
            foreach (int h in dau) me[h] = h;
            HashSet<int> coCap = new HashSet<int>(); List<double[]> ds = new List<double[]>();     // {x, y giữa khoảng; hướng; nửa dài; đầu}
            foreach (int[] c in cap)
            {
                NutMang p = m.Nut[c[0]], q = m.Nut[c[1]]; double l = Math.Sqrt(Sq(p.X - q.X) + Sq(p.Y - q.Y));
                int a = Goc(me, c[0]), b = Goc(me, c[1]); if (a != b) me[a] = b;
                coCap.Add(c[0]); coCap.Add(c[1]);
                if (l > 0.1) ds.Add(new double[] { (p.X + q.X) / 2, (p.Y + q.Y) / 2, (q.X - p.X) / l, (q.Y - p.Y) / l, l / 2, c[0] });
            }
            HashSet<string> daKe = new HashSet<string>();
            for (int lan = dai != null || 2 * coCap.Count < me.Count ? 1 : 0; lan < 2 && kq.Count == 0; lan++)
            {
                if (lan == 1)
                {
                    List<int> le = dau.FindAll(delegate(int h) { return !coCap.Contains(h); });
                    double g = HuongTroi(m, le, new List<int[]>(), goc);      // theo ống của chính các nhánh 1 đầu: sảnh có nhánh quay ngang thì goc là hướng của sảnh
                    foreach (int h in le)
                    {
                        // khoảng ± a_n/2 quanh đầu, phía ống chính chỉ tới nửa nhánh: vượt qua ống chính thì nhánh của phòng đối diện thành nhánh kề, a_d ra khoảng so le.
                        // Nửa nhánh chứ không trọn nhánh: ống chính chéo thì chỗ gắn của hai nhánh đối diện lệch nhau
                        double c = Math.Cos(g), s = Math.Sin(g), t0 = -an / 2, t1 = an / 2; List<int> cuoi = new List<int>(); DoanNgangDai(m, h, cuoi); bool ngang = false, vao = false;
                        if (cap.Count > 0 && cuoi.Count == 1 && Kc(m, cuoi[0], h) <= LMAX_ONG_NGAN + TriSoTl.HOA) foreach (int so in m.Nut[cuoi[0]].Ke) { int w = m.Doan[so].Khac(cuoi[0]); double lx = m.Nut[w].X - m.Nut[cuoi[0]].X, ly = m.Nut[w].Y - m.Nut[cuoi[0]].Y, lw = Math.Sqrt(lx * lx + ly * ly); if (w != h && lw > 0.1 && Math.Abs(lx * Math.Sin(goc) - ly * Math.Cos(goc)) <= LECH_SONG_SONG * lw) { vao = true; c = Math.Cos(goc); s = Math.Sin(goc); } }
                        foreach (int v in cuoi)
                        {
                            double t = (m.Nut[v].X - m.Nut[h].X) * c + (m.Nut[v].Y - m.Nut[h].Y) * s, l = Kc(m, v, h);
                            ngang |= l > 0.1; vao |= m.Nut[h].Ke.Count > 1 ? !me.ContainsKey(v) && Math.Abs(t) >= Math.Max(0.1, l / 2) : Math.Abs(t) >= 0.1;
                            if (m.Nut[v].Ke.Count < 2 || Math.Abs(t) < 0.1) continue;
                            if (t < 0) t0 = Math.Max(t0, t / 2); else t1 = Math.Min(t1, t / 2);
                        }
                        if (ngang && !vao) continue;      // ống ở mọi phía đều vuông góc với nhánh: đầu của hành lang nằm trên ống chính, không phải một nhánh (coi là nhánh thì a_d ra khoảng từ tê tới đầu đó)
                        double tg = (t0 + t1) / 2; ds.Add(new double[] { m.Nut[h].X + tg * c, m.Nut[h].Y + tg * s, c, s, (t1 - t0) / 2, h });
                    }
                }
                foreach (double[] a in ds)
                {
                    double[] gan = { double.PositiveInfinity, double.PositiveInfinity }; int[] kia = new int[2];
                    foreach (double[] b in ds)
                    {
                        double dx = b[0] - a[0], dy = b[1] - a[1], v = a[2] * dy - a[3] * dx; int phia = v > 0 ? 1 : 0;
                        if (Math.Abs(v) < 0.1 || Math.Abs(v) >= gan[phia] || Math.Abs(a[2] * dx + a[3] * dy) > a[4] + b[4] - 0.1
                            || Math.Abs(a[2] * b[3] - a[3] * b[2]) > LECH_SONG_SONG || m.Nut[(int)a[5]].Tang != m.Nut[(int)b[5]].Tang) continue;
                        gan[phia] = Math.Abs(v); kia[phia] = (int)b[5];
                    }
                    for (int t = 0; t < 2; t++)
                    {
                        if (double.IsInfinity(gan[t])) continue;
                        if (dai == null) { if (gan[t] - TriSoTl.HOA <= Math.Min(2 * TriSoTl.BUOC_MAC_DINH, Math.Max(1.5 * gan[1 - t], 1.5 * TriSoTl.BUOC_MAC_DINH))) kq.Add(gan[t]); continue; }
                        int r1 = Goc(me, (int)a[5]), r2 = Goc(me, kia[t]);
                        if (!daKe.Add(Math.Min(r1, r2) + " " + Math.Max(r1, r2) + " " + Math.Round(gan[t], 1))) continue;
                        kq.Add(gan[t]); dai.Add(new string[] { m.Nut[(int)a[5]].Handle, m.Nut[kia[t]].Handle });
                    }
                }
            }
            return kq;
        }
        const double LECH_SONG_SONG = 0.1736;   // sin 10°: hai nhánh lệch hướng không quá mức này là song song (quy ước plugin)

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
