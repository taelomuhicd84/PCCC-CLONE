// Phép tính 13 hút khói — dựng cây ống từ hình thô (nối hở, cắt tê, gắn miệng, bắt vòng kín). File THUẦN. C# 5.
// Nét và miệng xếp theo toạ độ ngay từ đầu nên thứ tự vẽ, chiều vẽ không đổi kết quả.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class DungTuyenHk
    {
        // Dung sai, m (quy ước của plugin)
        const double NGAN = 0.02, GOP = 0.05, HO = 0.20, SAT_NUT = 0.15, XA = 1.0, DUOI = 0.30, NGOAI_RANH = 0.5, MOT_VUNG = 5, HOC = 0.3;
        const double THANG = 5, LECH_NHAN = 10; // độ
        const int MAX_DOAN = 400, MAX_MIENG = 200;

        class Mang
        {
            public List<double[]> P = new List<double[]>();             // nút
            public List<int[]> E = new List<int[]>();                   // đoạn: hai nút

            public int ThemNut(double x, double y, double dungSai)
            {
                int tot = -1; double d0 = dungSai;
                for (int i = 0; i < P.Count; i++) { double d = Cach(P[i][0], P[i][1], x, y); if (d <= d0 && (tot < 0 || d < d0 - 1e-9)) { d0 = d; tot = i; } }
                if (tot >= 0) return tot;
                P.Add(new double[] { x, y });
                return P.Count - 1;
            }
            public double Dai(int[] e) { return Cach(P[e[0]][0], P[e[0]][1], P[e[1]][0], P[e[1]][1]); }

            /// Bỏ đoạn trùng cặp nút và đoạn không dài; trả số mét trùng đã bỏ.
            public double BoTrung()
            {
                HashSet<long> co = new HashSet<long>(); double bo = 0;
                List<int[]> moi = new List<int[]>();
                foreach (int[] e in E)
                {
                    if (e[0] == e[1]) continue;
                    if (co.Add((long)Math.Min(e[0], e[1]) * 1000000 + Math.Max(e[0], e[1]))) moi.Add(e); else bo += Dai(e);
                }
                E = moi;
                return bo;
            }

            /// Đoạn gần điểm nhất (bỏ đoạn chạm nút trừ); f = chân đã kẹp vào đoạn. Không có ⇒ -1.
            public int GanNhat(double x, double y, int tru, out double d, out double[] f)
            {
                int tot = -1; d = double.MaxValue; f = null;
                for (int i = 0; i < E.Count; i++)
                {
                    if (E[i][0] == tru || E[i][1] == tru) continue;
                    double t, dd = ToiDoan(x, y, P[E[i][0]], P[E[i][1]], out t);
                    if (tot >= 0 && dd >= d - 1e-9) continue;
                    double[] a = P[E[i][0]], b = P[E[i][1]];
                    tot = i; d = dd; f = new double[] { a[0] + t * (b[0] - a[0]), a[1] + t * (b[1] - a[1]) };
                }
                return tot;
            }

            /// Nút tại chân: dùng nút sẵn có của đoạn đó khi sát, không thì thêm nút.
            public int NutTaiChan(int doan, double[] f)
            {
                int tot = -1; double d0 = SAT_NUT, t;
                for (int i = 0; i < P.Count; i++)
                {
                    double d = Cach(P[i][0], P[i][1], f[0], f[1]);
                    if (d <= d0 + 1e-9 && (tot < 0 || d < d0 - 1e-9) && ToiDoan(P[i][0], P[i][1], P[E[doan][0]], P[E[doan][1]], out t) <= GOP) { d0 = d; tot = i; }
                }
                if (tot >= 0) return tot;
                P.Add(f);
                return P.Count - 1;
            }
        }

        /// Không bao giờ null; lỗi ở TuyenHk.Loi.
        public static TuyenHk Dung(ThoHk tho, List<VungHk> vung)
        {
            TuyenHk kq = new TuyenHk { Truc = tho.Truc };
            Mang m = new Mang();
            List<double[]> net = TachDoan(tho.Ong);
            double[] cho = net.Count > 0 ? net[0] : tho.Quat ?? new double[2];  // chỗ khoanh đỏ của lỗi chung
            string thieu = net.Count > MAX_DOAN || tho.Mieng.Count > MAX_MIENG ? "chọn quá nhiều (" + net.Count + " đoạn, " + tho.Mieng.Count + " miệng): chỉ chọn tim ống và miệng hút"
                : net.Count == 0 ? "chưa có tim ống" : tho.Mieng.Count == 0 ? "chưa có miệng hút" : tho.Quat == null ? "chưa có quạt" : "";
            if (thieu.Length > 0) { kq.Loi.Add(new LoiHk(cho[0], cho[1], thieu)); return kq; }

            foreach (double[] s in net) m.E.Add(new int[] { m.ThemNut(s[0], s[1], GOP), m.ThemNut(s[2], s[3], GOP) });
            double trung = m.BoTrung();
            NoiHo(m, kq.LuuY);

            Dictionary<int, List<int>> miengO = new Dictionary<int, List<int>>();
            foreach (MiengHk g in tho.Mieng.OrderBy(t => t.X).ThenBy(t => t.Y).ThenByDescending(t => t.Rong * t.Cao))
            {
                if (kq.Mieng.Exists(t => Cach(t.X, t.Y, g.X, g.Y) < GOP)) { kq.LuuY.Add("bỏ một miệng hút vẽ trùng chỗ"); continue; }
                kq.Mieng.Add(new MiengHk { X = g.X, Y = g.Y, Rong = g.Rong, Cao = g.Cao });
                double d; double[] f; int e = m.GanNhat(g.X, g.Y, -1, out d, out f);
                if (d > XA) { kq.Loi.Add(new LoiHk(g.X, g.Y, "miệng hút cách tim ống " + SoVn.Viet(d, 2) + " m")); continue; }
                int nut = m.NutTaiChan(e, f);
                if (!miengO.ContainsKey(nut)) miengO[nut] = new List<int>();
                miengO[nut].Add(kq.Mieng.Count - 1);
            }
            GanVung(kq, vung);
            double dq; double[] fq; int eq = m.GanNhat(tho.Quat[0], tho.Quat[1], -1, out dq, out fq);
            if (dq > XA) { kq.Loi.Add(new LoiHk(tho.Quat[0], tho.Quat[1], "quạt chưa nối ống, hở " + SoVn.Viet(dq, 2) + " m")); return kq; }
            if (dq > HO) kq.LuuY.Add("quạt cách ống " + SoVn.Viet(dq, 2) + " m, máy coi là đã nối: hở thật thì kéo ống tới quạt rồi bấm Quét lại tuyến"); // kéo quạt mà giữ tuyến đã sửa tay
            int goc = m.NutTaiChan(eq, fq);

            CatTaiNut(m);
            trung += m.BoTrung();
            if (trung > GOP) kq.LuuY.Add("bỏ " + SoVn.Viet(trung, 2) + " m ống vẽ trùng nhau");
            int cheo = DemCheo(m);
            if (cheo > 0) kq.LuuY.Add(cheo + " chỗ hai ống bắt chéo không nối nhau: muốn nối thì thêm đỉnh");
            Duyet(m, goc, miengO, kq);
            GanNhan(tho.Nhan, kq);
            return kq;
        }

        /// {x1, y1, x2, y2}, đầu có toạ độ nhỏ đứng trước, xếp theo toạ độ. Đỉnh sát đỉnh trước thì bỏ, chuỗi đoạn rất ngắn vẫn liền.
        static List<double[]> TachDoan(List<List<double[]>> ong)
        {
            List<double[]> d = new List<double[]>();
            foreach (List<double[]> pl in ong)
            {
                List<double[]> q = new List<double[]>();
                foreach (double[] p in pl) if (q.Count == 0 || Cach(p[0], p[1], q[q.Count - 1][0], q[q.Count - 1][1]) >= NGAN) q.Add(p);
                for (int i = 1; i < q.Count; i++)
                {
                    double[] a = q[i - 1], b = q[i];
                    if (a[0] > b[0] || (a[0] == b[0] && a[1] > b[1])) { a = q[i]; b = q[i - 1]; }
                    d.Add(new double[] { a[0], a[1], b[0], b[1] });
                }
            }
            return d.OrderBy(s => s[0]).ThenBy(s => s[1]).ThenBy(s => s[2]).ThenBy(s => s[3]).ToList();
        }

        /// Đầu ống hở (nút một đoạn) cách nút hay thân đoạn khác tới 0,20 m thì dời tới đó. Một lượt.
        static void NoiHo(Mang m, List<string> luuY)
        {
            for (int i = 0; i < m.P.Count; i++)
            {
                List<int[]> cua = m.E.FindAll(e => e[0] == i || e[1] == i);
                if (cua.Count != 1) continue;
                int kia = cua[0][0] == i ? cua[0][1] : cua[0][0];
                double x = m.P[i][0], y = m.P[i][1], d; double[] f;
                m.GanNhat(x, y, i, out d, out f);
                if (d <= GOP || d > HO + 1e-9) continue;
                int nut = -1; double dn = HO + 1e-9;
                for (int j = 0; j < m.P.Count; j++)
                {
                    if (j == i || j == kia || !m.E.Exists(e => e[0] == j || e[1] == j)) continue;
                    double c = Cach(m.P[j][0], m.P[j][1], x, y);
                    if (c < dn - 1e-9) { dn = c; nut = j; }
                }
                // Đoạn gần nhất có thể là đoạn kề qua nút kia: đuôi ngắn, không phải chỗ hở.
                if (nut < 0 && Cach(f[0], f[1], m.P[kia][0], m.P[kia][1]) <= GOP) continue;
                if (nut >= 0)
                {
                    foreach (int[] e in m.E) for (int k = 0; k < 2; k++) if (e[k] == i) e[k] = nut;
                    m.P[i] = new double[] { double.NaN, double.NaN };  // nút không còn đoạn: để lại thì CatTaiNut bẻ ống tại đó, thành co giả
                }
                else m.P[i] = f;
                luuY.Add("đã nối chỗ hở " + SoVn.Viet(nut >= 0 ? dn : d, 2) + " m");
            }
        }

        /// Chẻ mỗi đoạn tại mọi nút nằm trên thân: tê vẽ chạm thân, chân miệng, chân quạt.
        static void CatTaiNut(Mang m)
        {
            List<int[]> moi = new List<int[]>();
            foreach (int[] e in m.E)
            {
                List<KeyValuePair<double, int>> tren = new List<KeyValuePair<double, int>>();
                for (int i = 0; i < m.P.Count; i++)
                {
                    double t;
                    if (i != e[0] && i != e[1] && ToiDoan(m.P[i][0], m.P[i][1], m.P[e[0]], m.P[e[1]], out t) <= GOP && t > 0 && t < 1) tren.Add(new KeyValuePair<double, int>(t, i));
                }
                int truoc = e[0];
                foreach (KeyValuePair<double, int> t in tren.OrderBy(t => t.Key)) { moi.Add(new int[] { truoc, t.Value }); truoc = t.Value; }
                moi.Add(new int[] { truoc, e[1] });
            }
            m.E = moi;
        }

        static int DemCheo(Mang m)
        {
            int n = 0;
            for (int i = 0; i < m.E.Count; i++)
                for (int j = i + 1; j < m.E.Count; j++)
                {
                    int[] e = m.E[i], g = m.E[j];
                    if (e[0] == g[0] || e[0] == g[1] || e[1] == g[0] || e[1] == g[1]) continue;
                    double[] a = m.P[e[0]], b = m.P[e[1]], c = m.P[g[0]], d = m.P[g[1]];
                    if (Phia(a, b, c) * Phia(a, b, d) < 0 && Phia(c, d, a) * Phia(c, d, b) < 0) n++;
                }
            return n;
        }

        /// Duyệt rộng từ quạt; bắt vòng kín, cụm rời; bỏ đuôi không miệng; gộp nút thẳng.
        static void Duyet(Mang m, int goc, Dictionary<int, List<int>> miengO, TuyenHk kq)
        {
            int n = m.P.Count;
            List<int>[] ke = new List<int>[n];
            for (int i = 0; i < n; i++) ke[i] = new List<int>();
            foreach (int[] e in m.E) { ke[e[0]].Add(e[1]); ke[e[1]].Add(e[0]); }
            int[] cha = new int[n]; double[] dai = new double[n]; bool[] tham = new bool[n];
            List<int> thuTu = new List<int> { goc };
            cha[goc] = -1; tham[goc] = true;
            HashSet<int> vong = new HashSet<int>();
            for (int q = 0; q < thuTu.Count; q++)
            {
                int a = thuTu[q];
                foreach (int b in ke[a].OrderBy(t => m.P[t][0]).ThenBy(t => m.P[t][1]))
                {
                    if (b == cha[a]) continue;
                    if (tham[b]) { if (thuTu.IndexOf(b) > q && vong.Add(b)) kq.Loi.Add(new LoiHk(m.P[b][0], m.P[b][1], "ống nối thành vòng kín: xoá bớt một đoạn")); continue; }
                    tham[b] = true; cha[b] = a; dai[b] = m.Dai(new int[] { a, b });
                    thuTu.Add(b);
                }
            }
            foreach (KeyValuePair<int, List<int>> c in miengO)
                if (!tham[c.Key]) foreach (int g in c.Value) kq.Loi.Add(new LoiHk(kq.Mieng[g].X, kq.Mieng[g].Y, "miệng hút chưa thông về quạt"));
            if (kq.Loi.Count > 0) return;
            int roi = m.E.Count(e => !tham[e[0]]);
            if (roi > 0) kq.LuuY.Add("bỏ " + roi + " đoạn ống rời, không có miệng, không nối về quạt");

            int[] soCon = new int[n]; bool[] bo = new bool[n]; double duoi = 0;
            foreach (int a in thuTu) if (cha[a] >= 0) soCon[cha[a]]++;
            for (int q = thuTu.Count - 1; q > 0; q--) // cha đứng trước con nên một lượt ngược là hết đuôi
            {
                int a = thuTu[q];
                if (soCon[a] > 0 || miengO.ContainsKey(a)) continue;
                bo[a] = true; duoi += dai[a]; soCon[cha[a]]--;
            }
            if (duoi > DUOI) kq.LuuY.Add("bỏ " + SoVn.Viet(duoi, 2) + " m đuôi ống không có miệng");
            for (int q = 1; q < thuTu.Count; q++)
            {
                int a = thuTu[q], c = cha[a];
                if (bo[a] || soCon[a] != 1 || miengO.ContainsKey(a)) continue;
                int con = ke[a].First(t => cha[t] == a && !bo[t]);
                double ux = m.P[a][0] - m.P[c][0], uy = m.P[a][1] - m.P[c][1], vx = m.P[con][0] - m.P[a][0], vy = m.P[con][1] - m.P[a][1];
                if (Math.Abs(Math.Atan2(ux * vy - uy * vx, ux * vx + uy * vy)) * 180 / Math.PI >= THANG) continue;
                bo[a] = true; dai[con] += dai[a]; cha[con] = c;
            }
            int[] so = new int[n];
            foreach (int a in thuTu)
            {
                if (bo[a]) continue;
                NutHk t = new NutHk { X = m.P[a][0], Y = m.P[a][1], Cha = a == goc ? -1 : so[cha[a]], L = Hk.Tron2(dai[a]) };
                if (miengO.ContainsKey(a)) t.Mieng = miengO[a];
                so[a] = kq.Nut.Count;
                kq.Nut.Add(t);
            }
        }

        static void GanVung(TuyenHk kq, List<VungHk> vung)
        {
            if (vung == null || vung.Count == 0) return;
            foreach (MiengHk g in kq.Mieng)
            {
                g.Vung = vung.FindIndex(v => TrongVung(v, g.X, g.Y));
                if (g.Vung >= 0) continue;
                double d0 = vung.Count == 1 ? MOT_VUNG : NGOAI_RANH;
                for (int i = 0; i < vung.Count; i++) { double d = ToiRanh(vung[i], g.X, g.Y); if (d <= d0 && (g.Vung < 0 || d < d0 - 1e-9)) { d0 = d; g.Vung = i; } }
                if (g.Vung < 0) kq.Loi.Add(new LoiHk(g.X, g.Y, "miệng hút không thuộc vùng nào"));
            }
        }

        static void GanNhan(List<NhanHk> nhan, TuyenHk kq)
        {
            if (kq.Loi.Count > 0) return;
            foreach (NhanHk h in nhan)
            {
                int tot = -1; double d0 = XA, t;
                for (int i = 1; i < kq.Nut.Count; i++)
                {
                    NutHk a = kq.Nut[i], b = kq.Nut[a.Cha];
                    double d = ToiDoan(h.X, h.Y, new double[] { a.X, a.Y }, new double[] { b.X, b.Y }, out t);
                    double lech = Math.Abs(Math.IEEERemainder(Math.Atan2(b.Y - a.Y, b.X - a.X) - h.Goc, Math.PI)) * 180 / Math.PI;
                    if (d <= d0 && (tot < 0 || d < d0 - 1e-9) && t > 0 && t < 1 && lech < LECH_NHAN) { d0 = d; tot = i; }
                }
                if (tot < 0) { kq.LuuY.Add("bỏ nhãn " + Hk.VietCo(h.Rong, h.Cao) + ": không còn ống ở đó, máy chọn lại cỡ"); continue; }
                NutHk n = kq.Nut[tot];
                if (!n.CoTay || h.Rong * h.Cao > n.Rong * n.Cao) { n.Rong = h.Rong; n.Cao = h.Cao; }
                n.CoTay = true;
            }
        }

        /// {x, y, bulge} ⇒ {x, y}: cung thay bằng hai tiếp tuyến.
        public static List<double[]> DuoiCung(List<double[]> dinh)
        {
            List<double[]> kq = new List<double[]>();
            for (int i = 0; i < dinh.Count; i++)
            {
                double[] a = dinh[i];
                kq.Add(new double[] { a[0], a[1] });
                if (i + 1 == dinh.Count || a.Length < 3 || a[2] == 0) continue;
                double[] b = dinh[i + 1];
                double quet = 4 * Math.Atan(a[2]), k = 0.5 / Math.Tan(quet / 2);        // tâm = giữa dây + k·pháp tuyến trái
                double cx = (a[0] + b[0]) / 2 - k * (b[1] - a[1]), cy = (a[1] + b[1]) / 2 + k * (b[0] - a[0]);
                int n = (int)Math.Ceiling(Math.Abs(quet) / (Math.PI / 2) - 1e-6);
                double r = Cach(a[0], a[1], cx, cy), g0 = Math.Atan2(a[1] - cy, a[0] - cx), nua = quet / n / 2;
                if (2 * r * Math.Abs(Math.Sin(nua)) < 0.01) continue;
                for (int j = 0; j < n; j++) { double g = g0 + (2 * j + 1) * nua, rg = r / Math.Cos(nua); kq.Add(new double[] { cx + rg * Math.Cos(g), cy + rg * Math.Sin(g) }); }
            }
            return kq;
        }

        // ---- hình học nhỏ, DeXuatHk và phần bản vẽ dùng chung ----
        internal static double Cach(double x1, double y1, double x2, double y2) { return Math.Sqrt((x1 - x2) * (x1 - x2) + (y1 - y2) * (y1 - y2)); }
        static double Phia(double[] a, double[] b, double[] c) { return (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]); }
        /// Khoảng cách từ điểm tới đoạn a–b; t = vị trí chân, đã kẹp 0…1.
        internal static double ToiDoan(double x, double y, double[] a, double[] b, out double t)
        {
            double dx = b[0] - a[0], dy = b[1] - a[1], l2 = dx * dx + dy * dy;
            t = l2 < 1e-18 ? 0 : Math.Max(0, Math.Min(1, ((x - a[0]) * dx + (y - a[1]) * dy) / l2));
            return Cach(x, y, a[0] + t * dx, a[1] + t * dy);
        }
        /// Chiều dài tim hành lang rộng đều: dải dài L, rộng w có nửa chu vi L + w, diện tích L·w; vòng kín thì nửa chu vi (kể lỗ) = L. khoa = trị số QCVN 06 D.6 theo hình hành lang.
        internal static double DaiHanhLang(VungHk v, out string khoa)
        {
            double s = 0, canh = 0;
            foreach (List<double[]> r in new List<List<double[]>>(v.Lo) { v.Bien })
                for (int i = 0, j = r.Count - 1; i < r.Count; j = i++) s += Cach(r[i][0], r[i][1], r[j][0], r[j][1]) / 2;
            for (int i = 0, j = v.Bien.Count - 1; i < v.Bien.Count; j = i++)    // cạnh dài nhất, kể cả tường bị chẻ bởi đỉnh thừa, hốc cửa
            {
                double[] a = v.Bien[j], b = v.Bien[i]; double l = Cach(a[0], a[1], b[0], b[1]);
                if (l < NGAN) continue;
                List<double> doc = v.Bien.Where(p => Math.Abs(Phia(a, b, p)) <= HOC * l).Select(p => ((p[0] - a[0]) * (b[0] - a[0]) + (p[1] - a[1]) * (b[1] - a[1])) / l).ToList();
                canh = Math.Max(canh, doc.Max() - doc.Min());
            }
            double dai = v.Lo.Count > 0 ? s : (s + Math.Sqrt(Math.Max(0, s * s - 4 * v.A))) / 2;
            khoa = v.Lo.Count > 0 ? "hl_mieng_vong" : canh >= 0.9 * dai ? "hl_mieng_thang" : "hl_mieng_gap";
            return dai;
        }
        internal static bool TrongDaGiac(List<double[]> d, double x, double y)
        {
            bool trong = false;
            for (int i = 0, j = d.Count - 1; i < d.Count; j = i++)
                if ((d[i][1] > y) != (d[j][1] > y) && x < d[i][0] + (y - d[i][1]) * (d[j][0] - d[i][0]) / (d[j][1] - d[i][1])) trong = !trong;
            return trong;
        }
        internal static bool TrongVung(VungHk v, double x, double y) { return TrongDaGiac(v.Bien, x, y) && !v.Lo.Exists(l => TrongDaGiac(l, x, y)); }
        static double ToiRanh(VungHk v, double x, double y)
        {
            double d = double.MaxValue, t;
            foreach (List<double[]> r in new List<List<double[]>>(v.Lo) { v.Bien })
                for (int i = 0, j = r.Count - 1; i < r.Count; j = i++) d = Math.Min(d, ToiDoan(x, y, r[j], r[i], out t));
            return d;
        }
    }
}
