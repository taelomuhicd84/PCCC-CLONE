using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThuyLuc
{
    // Mạng con cho GiaiLuoi; chỉ số CỤC BỘ 0..SoNut−1 (GiaiMang dựng từ tập chỉ số riêng, không sửa m)
    public class LuoiCon
    {
        public int SoNut; public int[] NutGoc;                         // NutGoc[i] = NutMang.Id
        public double[] Z;                                             // m tuyệt đối (tim ống)
        public List<int[]> Doan = new List<int[]>();                   // {u, v} cục bộ; Q dương theo u → v
        public List<double> A = new List<double>();                    // sức cản a (MPa·s²/l²) từng đoạn: ΔH = a·Q·|Q|
        public List<int> DoanGoc = new List<int>();                    // DoanMang.Id
        public double[] K, ZDau;                                       // đầu MỞ: K > 0 (dạng lõi) + ZDau (m tuyệt đối); K NaN/0 = không phải đầu mở
        public double[] QCoDinh;                                       // l/s lấy ra CỐ ĐỊNH tại nút; 0 = không
        public int Nguon;                                              // nút áp cố định
    }

    public class KqLuoi
    {
        public double[] P; /* MPa tim ống */ public double[] Q; /* theo Doan, dấu u→v */ public double[] QDau; public double QNguon;
        public int SoVong; public double SaiSo; /* max |mất cân bằng nút| / QNguon */ public string Loi = "";
        public double LechAp;   // MPa: Σ |ΔH − a·Q²| của các đoạn tính tuyến tính (G_TUYEN) = mức lệch lớn nhất giữa hiệu áp nút và tổng tổn thất dọc một đường; 0 khi không dùng nhánh đó
    }

    // Mục 4.4: GGA (Todini–Pilati 1988, cách EPANET). Cột áp H = P + z/100 (MPa).
    // Đoạn u→v: H_u − H_v = a·Q·|Q|; đầu mở i = "đoạn" một chiều tới bể ảo cột áp ZDau_i/100, sức cản 1/K².
    // KHÔNG ném lỗi: mọi lỗi ⇒ KqLuoi.Loi.
    public static class GiaiLuoi
    {
        const int MAX_VONG = 100;
        const double TOL_Q = 1e-10;
        const double TOL_Q_NEN = 1e-6;    // dưới mức này mà ΔQ không giảm nữa = nền nhiễu số thực
        public const double SAI_SO_MAX = 1e-6;   // KqLuoi.SaiSo cho phép: đoạn Q ≈ 0 có p = 1/G_MIN nên riêng làm tròn H (1e-16) đã lệch cỡ 1e-9; ngưỡng 1e-9 từng báo lỗi mạng hợp lệ
        // Gradient tối thiểu 2a|Q| (MPa per l/s), như RQtol của EPANET: đoạn Q ≈ 0 không làm p = 1/g bùng nổ (nghiệm điểm bất động KHÔNG đổi, chỉ đổi tốc độ hội tụ)
        const double G_MIN = 1e-7;
        // Đoạn ngắn cỡ lớn (DN150 dài 0,3 m) có 2a|Q| < G_MIN: mỗi vòng chỉ sửa được 2a|Q|/G_MIN phần sai, 100 vòng không xong ⇒ quá VONG_TUYEN vòng (mạng thường xong trước đó) thì đoạn có
        // 2a|Q| < G_TUYEN tính ΔH = ½·G_TUYEN·Q: Newton chạy đúng bậc, ΔH lệch ≤ ½·G_TUYEN·|Q| (Q = 10 l/s: 5e-8 MPa). G_TUYEN nhỏ hơn nữa thì làm tròn H lộ ra ở cân bằng nút
        const int VONG_TUYEN = 20; const double G_TUYEN = 1e-8;

        public static KqLuoi Giai(LuoiCon l, double pNguon, KqLuoi khoiDau)
        {
            BoGiai bg;
            string loi = BoGiai.Tao(l, out bg);
            if (loi != "") { KqLuoi k = new KqLuoi(); k.Loi = loi; return k; }
            return bg.Chay(pNguon, khoiDau);
        }

        // Tìm pNguon sao cho min_i q_i/q1 = 1 trên mọi đầu mở (f tăng đơn điệu theo pNguon).
        public static KqLuoi GiaiTheoQ1(LuoiCon l, double q1, out double pNguon)
        {
            pNguon = double.NaN;
            BoGiai bg;
            string loi = BoGiai.Tao(l, out bg);
            KqLuoi kl = new KqLuoi();
            if (loi != "") { kl.Loi = loi; return kl; }
            if (!(q1 > 0)) { kl.Loi = "lưu lượng đầu chủ đạo q1 không hợp lệ"; return kl; }
            double zng = l.Z[l.Nguon];
            double lo = double.PositiveInfinity;
            for (int i = 0; i < l.SoNut; i++)
            {
                if (i == l.Nguon || !MoDau(l, i)) continue;
                double v = (q1 / l.K[i]) * (q1 / l.K[i]) + (l.ZDau[i] - zng) / TriSoTl.M_MPA;
                if (v < lo) lo = v;
            }
            if (double.IsInfinity(lo)) { kl.Loi = "vùng tính không có đầu phun mở"; return kl; }

            KqLuoi kLo = bg.Chay(lo, null);
            if (kLo.Loi != "") return kLo;
            double fLo = HamF(l, kLo, q1);
            if (fLo >= 0) { pNguon = lo; return kLo; }
            double buoc = 0.1, hi = lo + buoc;
            KqLuoi kHi = bg.Chay(hi, kLo);
            if (kHi.Loi != "") return kHi;
            double fHi = HamF(l, kHi, q1);
            int dem = 0;
            while (fHi < 0)
            {
                if (++dem > 60) { kHi.Loi = "lỗi nội bộ: không tìm được áp nguồn đạt q1"; return kHi; }
                lo = hi; fLo = fHi; kLo = kHi;
                buoc *= 2; hi = lo + buoc;
                kHi = bg.Chay(hi, kLo);
                if (kHi.Loi != "") return kHi;
                fHi = HamF(l, kHi, q1);
            }
            // Illinois (dây cung có kẹp) + chia đôi dự phòng; ≤ 200 vòng
            KqLuoi kTot = Math.Abs(fLo) < Math.Abs(fHi) ? kLo : kHi;
            double pTot = Math.Abs(fLo) < Math.Abs(fHi) ? lo : hi, fTot = Math.Min(Math.Abs(fLo), Math.Abs(fHi));
            int phia = 0;
            for (int v = 0; v < 200; v++)
            {
                if (fTot <= 1e-14 || (hi - lo) <= 1e-13 * Math.Max(1, Math.Abs(hi))) break;
                double c = hi - fHi * (hi - lo) / (fHi - fLo);
                if (!(c > lo && c < hi)) c = 0.5 * (lo + hi);
                KqLuoi kc = bg.Chay(c, kTot);
                if (kc.Loi != "") return kc;
                double fc = HamF(l, kc, q1);
                if (Math.Abs(fc) < fTot) { fTot = Math.Abs(fc); kTot = kc; pTot = c; }
                if (fc < 0) { lo = c; fLo = fc; if (phia == -1) fHi *= 0.5; phia = -1; }
                else { hi = c; fHi = fc; if (phia == 1) fLo *= 0.5; phia = 1; }
            }
            pNguon = pTot;
            return kTot;
        }

        static bool MoDau(LuoiCon l, int i)
        {
            return l.K != null && i < l.K.Length && l.K[i] > 0 && l.ZDau != null && !double.IsNaN(l.ZDau[i]);
        }

        static double HamF(LuoiCon l, KqLuoi k, double q1)
        {
            double mn = double.PositiveInfinity;
            for (int i = 0; i < l.SoNut; i++)
                if (i != l.Nguon && MoDau(l, i)) mn = Math.Min(mn, k.QDau[i] / q1);
            return mn - 1;
        }

        // Bộ giải dựng một lần cho mỗi LuoiCon: thứ tự khử bậc nhỏ nhất + cấu trúc LDLᵀ thưa; Chay() lặp GGA
        class BoGiai
        {
            LuoiCon l;
            int n;                    // số ẩn (mọi nút trừ nguồn)
            int[] viTri;              // nút → vị trí khử (−1 = nguồn)
            int[] nutTaiViTri;
            int[][] cotHang;          // cột k của L: các hàng (vị trí > k, tăng dần)
            List<int[]>[] hangCot;    // hàng j: {cột k, chỉ số trong cotHang[k]}
            int[] oDoanCot, oDoanChi; // đoạn giữa hai ẩn: ô (cột, chỉ số) của L; −1 nếu một đầu là nguồn / hai đầu trùng
            int soDoan;

            public static string Tao(LuoiCon l, out BoGiai bg)
            {
                bg = null;
                if (l == null || l.SoNut <= 0) return "mạng con rỗng";
                if (l.Nguon < 0 || l.Nguon >= l.SoNut) return "lỗi nội bộ: nút nguồn ngoài mạng con";
                if (l.Z == null || l.Z.Length < l.SoNut) return "lỗi nội bộ: thiếu cao độ nút";
                if (l.A.Count != l.Doan.Count) return "lỗi nội bộ: số sức cản khác số đoạn";
                for (int i = 0; i < l.Doan.Count; i++)
                {
                    int[] d = l.Doan[i];
                    if (d[0] < 0 || d[0] >= l.SoNut || d[1] < 0 || d[1] >= l.SoNut) return "lỗi nội bộ: đoạn trỏ nút ngoài mạng con";
                    if (!(l.A[i] >= 0)) return "lỗi nội bộ: sức cản đoạn không hợp lệ";
                }
                bg = new BoGiai();
                bg.l = l;
                return bg.KyHieu();
            }

            string KyHieu()
            {
                int N = l.SoNut;
                n = N - 1;
                int[] an = new int[N];   // nút → chỉ số ẩn
                int[] nutCuaAn = new int[n];
                int c = 0;
                for (int i = 0; i < N; i++) { if (i == l.Nguon) an[i] = -1; else { an[i] = c; nutCuaAn[c] = i; c++; } }
                List<HashSet<int>> ke = new List<HashSet<int>>(n);
                for (int i = 0; i < n; i++) ke.Add(new HashSet<int>());
                soDoan = l.Doan.Count;
                bool[] noiNguon = new bool[n];
                foreach (int[] d in l.Doan)
                {
                    int u = an[d[0]], v = an[d[1]];
                    if (u >= 0 && v >= 0 && u != v) { ke[u].Add(v); ke[v].Add(u); }
                    if (u < 0 && v >= 0) noiNguon[v] = true;
                    if (v < 0 && u >= 0) noiNguon[u] = true;
                }
                // mỗi thành phần ẩn phải chạm nguồn (không thì ma trận suy biến)
                bool[] tham = new bool[n];
                Queue<int> hq = new Queue<int>();
                for (int i = 0; i < n; i++) if (noiNguon[i]) { tham[i] = true; hq.Enqueue(i); }
                while (hq.Count > 0) { int u = hq.Dequeue(); foreach (int v in ke[u]) if (!tham[v]) { tham[v] = true; hq.Enqueue(v); } }
                for (int i = 0; i < n; i++) if (!tham[i]) return "mạng con có nút không nối nguồn (nút " + nutCuaAn[i] + ")";

                // khử bậc nhỏ nhất (tham lam), mô phỏng lấp đầy
                int[] bac = new int[n];
                SortedSet<long> hang = new SortedSet<long>();
                long M = n + 1;
                for (int i = 0; i < n; i++) { bac[i] = ke[i].Count; hang.Add(bac[i] * M + i); }
                int[] thuTu = new int[n];
                int[] viTriAn = new int[n];
                List<int>[] cauTruc = new List<int>[n];
                for (int k = 0; k < n; k++)
                {
                    long kh = hang.Min; hang.Remove(kh);
                    int v = (int)(kh % M);
                    thuTu[k] = v; viTriAn[v] = k;
                    List<int> nb = new List<int>(ke[v]);
                    cauTruc[k] = nb;
                    foreach (int a in nb) ke[a].Remove(v);
                    for (int i = 0; i < nb.Count; i++)
                        for (int j = i + 1; j < nb.Count; j++)
                            if (ke[nb[i]].Add(nb[j])) ke[nb[j]].Add(nb[i]);
                    foreach (int a in nb)
                    {
                        if (ke[a].Count != bac[a]) { hang.Remove(bac[a] * M + a); bac[a] = ke[a].Count; hang.Add(bac[a] * M + a); }
                    }
                    ke[v].Clear();
                }
                viTri = new int[N];
                nutTaiViTri = new int[n];
                for (int i = 0; i < N; i++) viTri[i] = an[i] < 0 ? -1 : viTriAn[an[i]];
                for (int k = 0; k < n; k++) nutTaiViTri[k] = nutCuaAn[thuTu[k]];
                cotHang = new int[n][];
                hangCot = new List<int[]>[n];
                for (int k = 0; k < n; k++) hangCot[k] = new List<int[]>();
                for (int k = 0; k < n; k++)
                {
                    int[] r = new int[cauTruc[k].Count];
                    for (int t = 0; t < r.Length; t++) r[t] = viTriAn[cauTruc[k][t]];
                    Array.Sort(r);
                    cotHang[k] = r;
                    for (int t = 0; t < r.Length; t++) hangCot[r[t]].Add(new int[] { k, t });
                }
                oDoanCot = new int[soDoan]; oDoanChi = new int[soDoan];
                for (int i = 0; i < soDoan; i++)
                {
                    int pu = viTri[l.Doan[i][0]], pv = viTri[l.Doan[i][1]];
                    oDoanCot[i] = -1; oDoanChi[i] = -1;
                    if (pu < 0 || pv < 0 || pu == pv) continue;
                    int k = Math.Min(pu, pv), r = Math.Max(pu, pv);
                    int t = Array.BinarySearch(cotHang[k], r);
                    if (t < 0) return "lỗi nội bộ: cấu trúc LDLᵀ thiếu ô";
                    oDoanCot[i] = k; oDoanChi[i] = t;
                }
                return "";
            }

            bool Mo(int i) { return MoDau(l, i) && i != l.Nguon; }

            public KqLuoi Chay(double pNguon, KqLuoi khoiDau)
            {
                KqLuoi kq = new KqLuoi();
                int N = l.SoNut;
                double hNg = pNguon + l.Z[l.Nguon] / TriSoTl.M_MPA;
                double[] Q = new double[soDoan];
                double[] Qe = new double[N];
                double[] qcd = new double[N];
                double[] hBe = new double[N];
                double[] R = new double[N];
                for (int i = 0; i < N; i++)
                {
                    qcd[i] = (l.QCoDinh != null && i < l.QCoDinh.Length && i != l.Nguon) ? l.QCoDinh[i] : 0;
                    if (Mo(i)) { R[i] = 1.0 / (l.K[i] * l.K[i]); hBe[i] = l.ZDau[i] / TriSoTl.M_MPA; }
                }
                bool am = khoiDau != null && khoiDau.Q != null && khoiDau.Q.Length == soDoan && khoiDau.QDau != null && khoiDau.QDau.Length == N;
                if (am)
                {
                    Array.Copy(khoiDau.Q, Q, soDoan);
                    for (int i = 0; i < N; i++) Qe[i] = Mo(i) ? khoiDau.QDau[i] : 0;
                }
                else KhoiTao(Q, Qe, qcd);

                double[] H = new double[N];
                double[] p = new double[soDoan], y = new double[soDoan];
                double[] pe = new double[N], ye = new double[N];
                double[] D = new double[n];
                double[][] Lv = new double[n][];
                double[][] Ao = new double[n][];
                for (int k = 0; k < n; k++) { Lv[k] = new double[cotHang[k].Length]; Ao[k] = new double[cotHang[k].Length]; }
                double[] Ad = new double[n], F = new double[n], w = new double[n];
                double tlTruoc = double.PositiveInfinity; bool tuyen = false;
                int vongDat = -1;
                int vong;
                for (vong = 1; vong <= MAX_VONG; vong++)
                {
                    for (int k = 0; k < n; k++) { Ad[k] = 0; F[k] = 0; Array.Clear(Ao[k], 0, Ao[k].Length); }
                    for (int i = 0; i < soDoan; i++)
                    {
                        double a = Math.Max(l.A[i], 1e-14);
                        double g = 2 * a * Math.Abs(Q[i]);
                        if (tuyen && g < G_TUYEN) { p[i] = 2 / G_TUYEN; y[i] = Q[i]; }
                        else { p[i] = 1 / Math.Max(g, tuyen ? G_TUYEN : G_MIN); y[i] = p[i] * a * Q[i] * Math.Abs(Q[i]); }
                        int u = l.Doan[i][0], v = l.Doan[i][1];
                        if (u == v) continue;
                        int pu = viTri[u], pv = viTri[v];
                        double t = Q[i] - y[i];
                        if (pu >= 0) { Ad[pu] += p[i]; F[pu] -= t; }
                        if (pv >= 0) { Ad[pv] += p[i]; F[pv] += t; }
                        if (pu >= 0 && pv >= 0) Ao[oDoanCot[i]][oDoanChi[i]] -= p[i];
                        else if (pu < 0 && pv >= 0) F[pv] += p[i] * hNg;
                        else if (pv < 0 && pu >= 0) F[pu] += p[i] * hNg;
                    }
                    for (int i = 0; i < N; i++)
                    {
                        int pi = viTri[i];
                        if (pi < 0) continue;
                        F[pi] -= qcd[i];
                        if (!Mo(i)) continue;
                        if (Qe[i] <= 0) { pe[i] = 1e-12; Qe[i] = 0; ye[i] = 0; }
                        else { double g = 2 * R[i] * Math.Max(Qe[i], 1e-6); pe[i] = 1 / g; ye[i] = pe[i] * R[i] * Qe[i] * Qe[i]; }
                        Ad[pi] += pe[i];
                        F[pi] += -(Qe[i] - ye[i]) + pe[i] * hBe[i];
                    }
                    if (!PhanTich(Ad, Ao, D, Lv, w)) { kq.Loi = "lỗi nội bộ: ma trận GGA suy biến"; return kq; }
                    GiaiHe(D, Lv, F);
                    for (int i = 0; i < N; i++) H[i] = viTri[i] < 0 ? hNg : F[viTri[i]];
                    double tongDQ = 0, tongQ = 0;
                    for (int i = 0; i < soDoan; i++)
                    {
                        int u = l.Doan[i][0], v = l.Doan[i][1];
                        double qm = u == v ? Q[i] : Q[i] - y[i] + p[i] * (H[u] - H[v]);
                        tongDQ += Math.Abs(qm - Q[i]); tongQ += Math.Abs(qm); Q[i] = qm;
                    }
                    for (int i = 0; i < N; i++)
                    {
                        if (!Mo(i)) continue;
                        double qm = Qe[i] - ye[i] + pe[i] * (H[i] - hBe[i]);
                        if (Qe[i] == 0) qm = l.K[i] * Math.Sqrt(Math.Max(0, H[i] - hBe[i]));   // đầu đóng mở lại theo áp: từ q ≈ 0 thì 1/(2Rq) rất lớn, Newton dao động
                        if (qm < 0) qm = 0;
                        tongDQ += Math.Abs(qm - Qe[i]); tongQ += Math.Abs(qm); Qe[i] = qm;
                    }
                    if (double.IsNaN(tongDQ)) { kq.Loi = "lỗi nội bộ: GGA ra NaN"; return kq; }
                    // Đoạn mang Q gần 0 (nhánh cụt, vòng chết) có p = 1/(2a|Q|) rất lớn ⇒ ΔQ dừng ở nền nhiễu số thực (1e-10…1e-8 tương đối), không về 0:
                    // nhận hội tụ khi ΔQ ≤ TOL_Q_NEN và không giảm nữa (Newton đang hội tụ thì mỗi vòng giảm ít nhất một nửa) (G7c, G9e).
                    double tl = tongQ == 0 ? 0 : tongDQ / tongQ;
                    bool dat = tl <= TOL_Q || (tl <= TOL_Q_NEN && tl > 0.7 * tlTruoc);
                    tlTruoc = tl;
                    if (vongDat >= 0) break;                       // đã thêm 1 vòng Newton sau khi đạt
                    if (dat) vongDat = vong; else if (vong == VONG_TUYEN) tuyen = true;
                }
                if (vongDat < 0) { kq.Loi = "lỗi nội bộ: GGA không hội tụ"; kq.SoVong = MAX_VONG; return kq; }
                kq.SoVong = Math.Min(vong, MAX_VONG);
                kq.P = new double[N]; kq.Q = Q; kq.QDau = new double[N];
                for (int i = 0; i < N; i++) { kq.P[i] = H[i] - l.Z[i] / TriSoTl.M_MPA; kq.QDau[i] = Mo(i) ? Qe[i] : 0; }
                kq.P[l.Nguon] = pNguon;
                double[] canBang = new double[N];
                for (int i = 0; i < soDoan; i++) { canBang[l.Doan[i][0]] -= Q[i]; canBang[l.Doan[i][1]] += Q[i]; }
                kq.QNguon = -canBang[l.Nguon];
                double mx = 0;
                for (int i = 0; i < N; i++)
                {
                    if (i == l.Nguon) continue;
                    mx = Math.Max(mx, Math.Abs(canBang[i] - kq.QDau[i] - qcd[i]));
                }
                kq.SaiSo = kq.QNguon > 0 ? mx / kq.QNguon : mx;
                if (tuyen)
                    for (int i = 0; i < soDoan; i++) { double q = Math.Abs(Q[i]), a = Math.Max(l.A[i], 1e-14); if (2 * a * q < G_TUYEN) kq.LechAp += (G_TUYEN / 2 - a * q) * q; }
                return kq;
            }

            // Q ban đầu: q đầu = K·√0,05; đoạn cây BFS mang tổng phía xa; đoạn ngoài cây 1e-3 l/s
            void KhoiTao(double[] Q, double[] Qe, double[] qcd)
            {
                int N = l.SoNut;
                List<int>[] ke = new List<int>[N];
                for (int i = 0; i < N; i++) ke[i] = new List<int>();
                for (int i = 0; i < soDoan; i++) { ke[l.Doan[i][0]].Add(i); ke[l.Doan[i][1]].Add(i); }
                int[] cha = new int[N], doanCha = new int[N];
                for (int i = 0; i < N; i++) { cha[i] = -2; doanCha[i] = -1; }
                List<int> thuTu = new List<int>();
                Queue<int> hq = new Queue<int>();
                cha[l.Nguon] = -1; hq.Enqueue(l.Nguon);
                while (hq.Count > 0)
                {
                    int u = hq.Dequeue(); thuTu.Add(u);
                    foreach (int d in ke[u])
                    {
                        int v = l.Doan[d][0] == u ? l.Doan[d][1] : l.Doan[d][0];
                        if (cha[v] != -2) continue;
                        cha[v] = u; doanCha[v] = d; hq.Enqueue(v);
                    }
                }
                double[] tong = new double[N];
                for (int i = 0; i < N; i++)
                {
                    Qe[i] = Mo(i) ? l.K[i] * Math.Sqrt(0.05) : 0;
                    tong[i] = Qe[i] + qcd[i];
                }
                for (int i = 0; i < soDoan; i++) Q[i] = 1e-3;
                for (int t = thuTu.Count - 1; t > 0; t--)
                {
                    int v = thuTu[t], d = doanCha[v];
                    if (d < 0) continue;
                    Q[d] = l.Doan[d][1] == v ? tong[v] : -tong[v];
                    if (Math.Abs(Q[d]) < 1e-3) Q[d] = Q[d] < 0 ? -1e-3 : 1e-3;
                    tong[cha[v]] += tong[v];
                }
            }

            bool PhanTich(double[] Ad, double[][] Ao, double[] D, double[][] Lv, double[] w)
            {
                for (int j = 0; j < n; j++)
                {
                    int[] rj = cotHang[j];
                    for (int t = 0; t < rj.Length; t++) w[rj[t]] = Ao[j][t];
                    double dj = Ad[j];
                    foreach (int[] kc in hangCot[j])
                    {
                        int k = kc[0], idx = kc[1];
                        double ljk = Lv[k][idx], f = ljk * D[k];
                        dj -= ljk * f;
                        int[] rk = cotHang[k];
                        double[] lk = Lv[k];
                        for (int t = idx + 1; t < rk.Length; t++) w[rk[t]] -= lk[t] * f;
                    }
                    if (!(dj > 0) || double.IsInfinity(dj)) return false;
                    D[j] = dj;
                    for (int t = 0; t < rj.Length; t++) { Lv[j][t] = w[rj[t]] / dj; w[rj[t]] = 0; }
                }
                return true;
            }

            // F (theo chỉ số ẩn thứ tự nút) → nghiệm H ghi đè vào F theo vị trí nút
            void GiaiHe(double[] D, double[][] Lv, double[] F)
            {
                double[] yv = new double[n];
                for (int i = 0; i < l.SoNut; i++) if (viTri[i] >= 0) yv[viTri[i]] = F[viTri[i]];
                for (int k = 0; k < n; k++)
                {
                    double yk = yv[k]; int[] rk = cotHang[k];
                    if (yk != 0) for (int t = 0; t < rk.Length; t++) yv[rk[t]] -= Lv[k][t] * yk;
                }
                for (int k = 0; k < n; k++) yv[k] /= D[k];
                for (int k = n - 1; k >= 0; k--)
                {
                    int[] rk = cotHang[k]; double s = yv[k];
                    for (int t = 0; t < rk.Length; t++) s -= Lv[k][t] * yv[rk[t]];
                    yv[k] = s;
                }
                for (int k = 0; k < n; k++) F[k] = yv[k];
            }
        }
    }
}
