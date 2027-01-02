// Phép tính 13 hút khói — quạt hút khói gắn mái cho kho, xưởng: chọn kiểu ống hay mái, rải quạt, chỗ nhãn, tủ và đường cáp. File THUẦN. C# 5.
// Điều khoản: QCVN 06 D.7 (mỗi cửa thu khói tới 1.000 m²), D.9 d, D.13 c (miệng thải cách miệng lấy gió 5 m). Số ghi "đề xuất" lấy từ bản vẽ mẫu, không phải quy chuẩn.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.TinhToan.HutKhoi
{
    /// Một quạt gắn mái. Nhan: khung nhãn {x0, y0, x1, y1} trong hệ trục của nhà.
    public class QuatMai { public string Ten = ""; public double X, Y, Q, H; public double[] Nhan; }

    /// Một tủ và các đường cáp, mỗi quạt một đường, cùng thứ tự với danh sách quạt. Goc: rad, +Y của tủ hướng vào nhà.
    public class TuMai { public double X, Y, Goc, Rong; public List<List<double[]>> Day = new List<List<double[]>>(); }

    public static class QuatMaiHk
    {
        public const double Q_MAX = 33000;                              // m³/h một quạt: đề xuất, quạt lớn nhất trong 3 hồ sơ mẫu có quạt mái (18.000 tới 33.000)
        public const double H_MAI = 300;                                // Pa: đề xuất theo mẫu 07_066 (07_069 dùng 150); quạt mái không có ống nên không có cột áp để cộng
        public const int MAX_TU = 14;                                   // quạt một tủ: đề xuất, mẫu 07_066 có 14 quạt một tủ
        const double Q_BUOC = 500, CACH_TUONG = 2;                      // m³/h; m: đề xuất
        const double LAY_GIO = 5;                                       // m, QCVN 06, D.9 d, D.13 c
        const double NHIP_MIN = 3, HANG = 3;                            // m, quy ước: nhịp hẹp hơn nhập vào nhịp kề; quạt lệch nhau trong thế là một hàng
        public const int TU_CHON = 0, ONG = 1, MAI = 2;                 // mục của ô HK_KIEU

        /// Diện tích lớn nhất một quạt được tính phục vụ, m².
        public static double Dt() { return HangSo.So(PhienHutKhoi.DU_LIEU, "mieng_dien_tich_max"); }
        public static double BanKinh() { return Math.Sqrt(Dt() / Math.PI); }

        /// Phòng này gắn quạt mái hay đi ống. tren: số tầng nhà khi đã chắc (người dùng gõ, hoặc bản vẽ có mặt bằng mái), 0 = chưa biết. cau: câu phải nhắc, "" = không có gì.
        public static bool LaMai(VungTd v, List<ThamSo> ct, int tren, out string cau)
        {
            cau = "";
            int kieu = Hk.Chon(ct, "HK_KIEU"), nha = Hk.Chon(ct, "HK_NHA"), tang = Math.Max(v.Tang, v.TangCuoi);
            if (kieu == ONG || v.V.HanhLang()) return false;
            NhomHk n = PhanLoaiHk.Nhom(v.Ten);
            bool kho = n == NhomHk.Kho || n == NhomHk.ChuaRo && nha >= 4, dinh = tren > 0 && tang >= tren;
            if (kieu == MAI)
            {
                if (tren > 0 && !dinh) { cau = v.Ten + ": ở tầng " + tang + " trong nhà " + tren + " tầng, phía trên còn tầng khác nên không gắn quạt mái được, đi ống."; return false; }
                if (tren == 0) cau = v.Ten + ": gắn quạt mái theo ô Kiểu hút khói, máy chưa biết đây có phải tầng trên cùng không. Phía trên còn sàn thì chọn lại Ống.";
                return true;
            }
            if (!kho || dinh) return kho;
            if (tren == 0) cau = v.Ten + ": kho, xưởng mà chưa biết số tầng nhà nên máy đi ống. Là tầng trên cùng hay nhà một tầng thì gõ ô Số tầng, hoặc chọn Mái ở ô Kiểu hút khói (đề xuất theo mẫu 07_107).";
            return false;
        }

        // ---------- rải quạt ----------

        /// Ít quạt nhất mà mỗi quạt tới 1.000 m², tới Q_MAX, các vòng bán kính BanKinh() phủ kín vùng, quạt ở giữa ô lưới cột. Chỉ khi giữa ô thì phải thêm quạt mới dời tới 1/4 nhịp, dọc theo kèo (phương ngắn) trước.
        /// cot: tâm cột; ne: hộp phải tránh {x0, y0, x1, y1}; lay: miệng lấy gió. Không rải được ⇒ rỗng, loi nói vì sao.
        public static List<double[]> Rai(VungHk v, double q, List<double[]> cot, List<double[]> ne, List<double[]> lay, out string loi)
        {
            loi = "";
            double g = VungKhoiHk.Phuong(v.Bien), r = BanKinh();
            VungHk n = new VungHk { Bien = v.Bien.ConvertAll(p => VungKhoiHk.Quay(p, -g)), Lo = v.Lo.ConvertAll(l => l.ConvertAll(p => VungKhoiHk.Quay(p, -g))) };
            List<double[]> tam = lay.ConvertAll(p => VungKhoiHk.Quay(p, -g));
            double[] h = { n.Bien.Min(p => p[0]), n.Bien.Min(p => p[1]), n.Bien.Max(p => p[0]), n.Bien.Max(p => p[1]) };
            double[][] truc = { Nhip(Truc(v.Bien, cot, g, 0), h[0], h[2]), Nhip(Truc(v.Bien, cot, g, 1), h[1], h[3]) };
            int n0 = Math.Max((int)Math.Ceiling(v.A / Dt() - 1e-9), (int)Math.Ceiling(q / Q_MAX - 1e-9)), ngan = h[2] - h[0] >= h[3] - h[1] ? 1 : 0;
            double phong = (h[2] - h[0]) * (h[3] - h[1]) / v.A;         // vùng lõm: điểm lưới rơi ngoài vùng không tính
            Predicate<double[]> duoc = p => DungTuyenHk.TrongVung(n, p[0], p[1]) && PhanLoaiHk.ToiRanh(n, p) >= CACH_TUONG - 1e-6
                && !tam.Exists(l => DungTuyenHk.Cach(l[0], l[1], p[0], p[1]) < LAY_GIO) && !ne.Exists(b => { double[] w = VungKhoiHk.Quay(p, g); return w[0] > b[0] && w[0] < b[2] && w[1] > b[1] && w[1] < b[3]; });
            List<double[]> moiO = new List<double[]>();
            foreach (double x in Cho(truc[0], true)) foreach (double y in Cho(truc[1], true)) { double[] p = { x, y }; if (duoc(p)) moiO.Add(p); }
            List<double[]> tot = null; int muc = 0; double diem = 0;
            for (int s = n0; s <= (n0 + 8) * phong + 1 && (tot == null || s <= tot.Count * phong + 1); s++)
                for (int nx = 1; nx <= s; nx++)
                {
                    if (s % nx != 0) continue;
                    for (int k = 0; k < 4; k++)                         // bit 0: dời theo phương ngắn, bit 1: theo phương dài
                        foreach (double[] cx in Chon(truc[0], nx, (k & (ngan == 0 ? 1 : 2)) != 0))
                            foreach (double[] cy in Chon(truc[1], s / nx, (k & (ngan == 1 ? 1 : 2)) != 0))
                            {
                                List<double[]> d = new List<double[]>();
                                foreach (double x in cx)
                                    foreach (double y in cy)
                                    {
                                        double[] p = { x, y };
                                        if (!duoc(p)) p = moiO.Where(o => DungTuyenHk.Cach(o[0], o[1], x, y) <= 6).OrderBy(o => DungTuyenHk.Cach(o[0], o[1], x, y)).FirstOrDefault();
                                        if (p != null && !d.Exists(o => DungTuyenHk.Cach(o[0], o[1], p[0], p[1]) < 1)) d.Add(p);
                                    }
                                if (d.Count < n0 || tot != null && (d.Count > tot.Count || d.Count == tot.Count && k > muc)) continue;
                                double ph = Phu(d, n.Bien, r), c = ph + 0.5 * (Lech(cx, h[0], h[2]) + Lech(cy, h[1], h[3]));
                                if (ph > r + 1e-6 || tot != null && d.Count == tot.Count && k == muc && c >= diem - 1e-6) continue;
                                tot = d; muc = k; diem = c;
                            }
                }
            if (tot == null) { loi = moiO.Count == 0 ? "không có chỗ nào cách tường 2 m, cách miệng lấy gió 5 m, tránh được vật trên mái" : "thử tới " + (n0 + 8) + " quạt vẫn không phủ kín bằng vòng bán kính " + SoVn.Viet(r, 2) + " m"; return new List<double[]>(); }
            return tot.OrderBy(p => Math.Round(p[1], 1)).ThenBy(p => p[0]).Select(p => VungKhoiHk.Quay(p, g)).ToList();
        }

        public static double QMotQuat(double q, int n) { return Math.Ceiling(q / n / Q_BUOC - 1e-9) * Q_BUOC; }

        /// Toạ độ các trục cột trong hệ trục của nhà; d: 0 là x, 1 là y.
        public static double[] Truc(List<double[]> bien, List<double[]> cot, double g, int d)
        {
            double x0 = bien.Min(p => p[0]) - 1, y0 = bien.Min(p => p[1]) - 1, x1 = bien.Max(p => p[0]) + 1, y1 = bien.Max(p => p[1]) + 1;
            return VungKhoiHk.TrucCot(cot.FindAll(p => p[0] > x0 && p[0] < x1 && p[1] > y0 && p[1] < y1).ConvertAll(p => VungKhoiHk.Quay(p, -g)), d);
        }
        /// Mép, các trục cột, mép.
        static double[] Nhip(double[] truc, double lo, double hi) { return new double[] { lo }.Concat(truc.Where(x => x > lo + NHIP_MIN && x < hi - NHIP_MIN)).Concat(new double[] { hi }).ToArray(); }

        /// Toạ độ đặt được: giữa từng nhịp; bon: thêm 1/4, 3/4 nhịp. Không có trục cột ⇒ cứ 0,5 m một chỗ.
        static List<double> Cho(double[] nhip, bool bon)
        {
            List<double> kq = new List<double>();
            if (nhip.Length == 2) { for (double x = nhip[0] + CACH_TUONG; x <= nhip[1] - CACH_TUONG + 1e-6; x += 0.5) kq.Add(x); return kq; }
            for (int i = 0; i + 1 < nhip.Length; i++)
                foreach (double t in bon ? new double[] { 0.25, 0.5, 0.75 } : new double[] { 0.5 }) kq.Add(nhip[i] + t * (nhip[i + 1] - nhip[i]));
            return kq;
        }

        /// Vài cách đặt k toạ độ gần đều nhất, mỗi toạ độ là một trong hai chỗ gần chỗ chia đều.
        static List<double[]> Chon(double[] nhip, int k, bool bon)
        {
            List<double> cho = Cho(nhip, bon);
            double lo = nhip[0], hi = nhip[nhip.Length - 1];
            List<List<double>> ds = new List<List<double>> { new List<double>() };
            if (k > cho.Count || k > 9) return new List<double[]>();
            for (int i = 0; i < k; i++)
            {
                double deu = lo + (i + 0.5) * (hi - lo) / k;
                List<double> gan = cho.OrderBy(x => Math.Round(Math.Abs(x - deu), 3)).ThenBy(x => x).Take(2).ToList();
                ds = ds.SelectMany(c => gan.Where(x => c.Count == 0 || x > c[c.Count - 1] + 1).Select(x => c.Concat(new double[] { x }).ToList())).ToList();
            }
            return ds.Select(c => c.ToArray()).OrderBy(c => Math.Round(Math.Max(Math.Max(c[0] - lo, hi - c[c.Length - 1]), c.Skip(1).Select((x, i) => (x - c[i]) / 2).DefaultIfEmpty(0).Max()), 2)).ThenBy(c => Lech(c, lo, hi)).Take(6).ToList();
        }
        /// Toạ độ lệch chỗ chia đều nhiều nhất: nhỏ thì hai vùng khói kề nhau vẫn đều hàng.
        static double Lech(double[] c, double lo, double hi) { return c.Select((x, i) => Math.Abs(x - lo - (i + 0.5) * (hi - lo) / c.Length)).Max(); }

        /// Bán kính nhỏ nhất để các vòng quanh d phủ kín đa giác: chỗ xa nhất chỉ có thể là đỉnh, chỗ trung trực hai quạt cắt cạnh, hoặc tâm đường tròn qua ba quạt. Quá dung thì dừng sớm.
        public static double Phu(List<double[]> d, List<double[]> bien, double dung)
        {
            double xa = 0; int n = bien.Count;
            Func<double, double, bool> qua = (x, y) => { double c = d.Min(p => DungTuyenHk.Cach(p[0], p[1], x, y)); if (c > xa) xa = c; return c > dung + 1e-6; };
            foreach (double[] p in bien) if (qua(p[0], p[1])) return xa;
            for (int i = 0; i < d.Count; i++)
                for (int j = i + 1; j < d.Count; j++)
                {
                    double ax = d[j][0] - d[i][0], ay = d[j][1] - d[i][1], c = (d[j][0] * d[j][0] + d[j][1] * d[j][1] - d[i][0] * d[i][0] - d[i][1] * d[i][1]) / 2; // ax·x + ay·y = c: trung trực
                    for (int e = 0; e < n; e++)
                    {
                        double[] p = bien[e], q = bien[(e + 1) % n];
                        double a = ax * p[0] + ay * p[1] - c, b = ax * q[0] + ay * q[1] - c;
                        if (a * b < 0 && qua(p[0] + (q[0] - p[0]) * a / (a - b), p[1] + (q[1] - p[1]) * a / (a - b))) return xa;
                    }
                    for (int k = j + 1; k < d.Count; k++)
                    {
                        double bx = d[k][0] - d[i][0], by = d[k][1] - d[i][1], c2 = (d[k][0] * d[k][0] + d[k][1] * d[k][1] - d[i][0] * d[i][0] - d[i][1] * d[i][1]) / 2, det = ax * by - ay * bx;
                        if (Math.Abs(det) < 1e-9) continue;
                        double x = (c * by - ay * c2) / det, y = (ax * c2 - c * bx) / det;
                        if (DungTuyenHk.TrongDaGiac(bien, x, y) && qua(x, y)) return xa;
                    }
                }
            return xa;
        }

        // ---------- nhãn, vòng ----------

        /// Khung nhãn rong x cao quanh quạt ở (x, y), ưu tiên ngay dưới quạt; né hộp có sẵn, nét vòng, trục cột. Mọi toạ độ trong hệ trục của nhà.
        public static double[] ChoNhan(double x, double y, double nua, double rong, double cao, List<double[]> hop, List<double[]> tam, double r, double[] trucX, double[] trucY)
        {
            double[] kq = null; double it = double.MaxValue, khe = 0.25 * nua;
            for (int phia = 0; phia < 4; phia++)                        // dưới, phải, trái, trên
                for (int i = 0; i <= 6; i++)
                    for (int j = -6; j <= 6; j++)
                    {
                        double xa = nua + khe + i * 0.5 * nua, cx = phia == 1 ? x + xa + rong / 2 : phia == 2 ? x - xa - rong / 2 : x + j * rong / 12, cy = phia == 0 ? y - xa - cao / 2 : phia == 3 ? y + xa + cao / 2 : y + j * cao / 6;
                        double[] b = { cx - rong / 2, cy - cao / 2, cx + rong / 2, cy + cao / 2 };
                        double c = (phia == 0 ? 0 : 1.5) + 0.3 * i + 0.1 * Math.Abs(j) + 20 * hop.Count(o => Giao(o, b, khe)) + tam.Count(t => CatVong(b, t[0], t[1], r))
                            + 3 * trucX.Count(t => t > b[0] && t < b[2]) + 3 * trucY.Count(t => t > b[1] && t < b[3]);
                        if (c < it - 1e-9) { it = c; kq = b; }
                    }
            return kq;
        }
        public static bool Giao(double[] a, double[] b, double them) { return a[0] < b[2] + them && a[2] > b[0] - them && a[1] < b[3] + them && a[3] > b[1] - them; }
        public static bool CatVong(double[] b, double x, double y, double r)
        {
            double gx = Math.Max(b[0], Math.Min(x, b[2])) - x, gy = Math.Max(b[1], Math.Min(y, b[3])) - y, xx = Math.Max(Math.Abs(b[0] - x), Math.Abs(b[2] - x)), xy = Math.Max(Math.Abs(b[1] - y), Math.Abs(b[3] - y));
            return gx * gx + gy * gy < r * r && xx * xx + xy * xy > r * r;
        }

        /// Các khúc {góc đầu, góc cuối} (rad, ngược chiều kim đồng hồ) của vòng không đi qua hộp nào; không hộp nào cắt ⇒ rỗng, vẽ cả vòng.
        public static List<double[]> Khuc(double x, double y, double r, List<double[]> hop)
        {
            const int N = 720; List<double[]> kq = new List<double[]>();
            List<double[]> cat = hop.FindAll(b => CatVong(b, x, y, r));
            bool[] an = Enumerable.Range(0, N).Select(i => { double a = 2 * Math.PI * i / N, px = x + r * Math.Cos(a), py = y + r * Math.Sin(a); return cat.Exists(b => px > b[0] && px < b[2] && py > b[1] && py < b[3]); }).ToArray();
            int dau = Array.IndexOf(an, true);
            if (dau < 0) return kq;
            for (int i = 1, tu = -1; i <= N; i++)
            {
                bool a = an[(dau + i) % N];
                if (!a && tu < 0) tu = i;
                if (a && tu >= 0) { if (i - tu > 1) kq.Add(new double[] { 2 * Math.PI * (dau + tu) / N, 2 * Math.PI * (dau + i - 1) / N }); tu = -1; }
            }
            return kq;
        }

        // ---------- tủ, cáp ----------

        /// Chỗ tủ ở mảng tường ngoài đặc gần cửa và đường cáp của từng quạt: ra khỏi quạt, xuống hành lang cáp cạnh hàng quạt, dồn về bó đứng vào tủ; các đường song song cách buoc, không cắt nhau. null = không mảng tường nào đặt được.
        /// g: phương nhà. quat: cục bộ, chưa quay. hop: khung quạt, nhãn, chữ phải né (hệ trục nhà). tuong: VungTd.TuongNgoai. cua: {x, y, nửa bề rộng}: tủ gần cửa mà không chắn cửa. rong, sau: cỡ tủ.
        public static TuMai DiDay(List<QuatMai> quat, double nua, double g, List<double[]> hop, List<List<double[]>> bien, List<double[]> tuong, List<double[]> cua, double[] trucX, double[] trucY, double buoc, double rong, double sau)
        {
            TuMai kq = null; double it = double.MaxValue;
            List<double[]> q = quat.ConvertAll(p => VungKhoiHk.Quay(new double[] { p.X, p.Y }, -g));
            List<List<double[]>> nha = bien.ConvertAll(d => d.ConvertAll(p => VungKhoiHk.Quay(p, -g)));
            foreach (double[] w in tuong)
            {
                double[] a = VungKhoiHk.Quay(new double[] { w[3], w[4] }, -g), b = VungKhoiHk.Quay(new double[] { w[5], w[6] }, -g);
                bool ngang = Math.Abs(a[1] - b[1]) < 0.05;
                if (!ngang && Math.Abs(a[0] - b[0]) > 0.05) continue;
                double tuongO = ngang ? (a[1] + b[1]) / 2 : (a[0] + b[0]) / 2, u0 = Math.Min(a[ngang ? 0 : 1], b[ngang ? 0 : 1]), u1 = Math.Max(a[ngang ? 0 : 1], b[ngang ? 0 : 1]), gu = (u0 + u1) / 2;
                int vao = new int[] { 1, -1 }.FirstOrDefault(d => nha.Exists(n => ngang ? DungTuyenHk.TrongDaGiac(n, gu, tuongO + 0.3 * d) : DungTuyenHk.TrongDaGiac(n, tuongO + 0.3 * d, gu)));
                if (vao == 0) continue;
                // Hệ của mảng tường: U dọc tường, V từ tường vào nhà
                Func<double, double, double[]> vaoHe = (x, y) => ngang ? new double[] { x, (y - tuongO) * vao } : new double[] { y, (x - tuongO) * vao };
                Func<double, double, double[]> raHe = (u, v) => VungKhoiHk.Quay(ngang ? new double[] { u, tuongO + v * vao } : new double[] { tuongO + v * vao, u }, g);
                List<double[]> o = hop.ConvertAll(h => { double[] p = vaoHe(h[0], h[1]), r = vaoHe(h[2], h[3]); return new double[] { Math.Min(p[0], r[0]), Math.Min(p[1], r[1]), Math.Max(p[0], r[0]), Math.Max(p[1], r[1]) }; });
                List<double[]> f = q.ConvertAll(p => vaoHe(p[0], p[1]));
                List<double[]> cuaHe = cua.ConvertAll(p => { double[] c = VungKhoiHk.Quay(p, -g), t = vaoHe(c[0], c[1]); return new double[] { t[0], t[1], p[2] }; });
                List<List<double[]>> day = null;
                for (double u = Math.Ceiling(u0 * 2) / 2; u <= u1; u += 0.5)
                {
                    double diem, giua; List<List<double[]>> d = Bo(f, nua, u, o, ngang ? trucX : trucY, (ngang ? trucY : trucX).Select(t => (t - tuongO) * vao).ToArray(), buoc, sau, out diem, out giua);
                    if (d == null || giua - rong / 2 < u0 + 0.1 || giua + rong / 2 > u1 - 0.1) continue;
                    if (cuaHe.Exists(p => Math.Abs(p[1]) < 4 && Math.Abs(p[0] - giua) < rong / 2 + p[2] + 0.2)) continue;
                    if (cuaHe.Count > 0) diem += cuaHe.Min(p => Math.Abs(p[0] - giua) + Math.Abs(p[1]));
                    if (diem >= it - 1e-6) continue;
                    it = diem; day = d;
                    double[] tu = raHe(giua, 0), huong = raHe(giua, 1);
                    kq = new TuMai { X = tu[0], Y = tu[1], Rong = rong, Goc = Math.Atan2(huong[1] - tu[1], huong[0] - tu[0]) - Math.PI / 2 };
                }
                if (day != null) kq.Day = day.ConvertAll(d => d.ConvertAll(p => raHe(p[0], p[1])));
            }
            return kq;
        }

        /// Bó cáp đứng ở u trong hệ của mảng tường. diem: dài trung bình một đường, cộng phạt khi bó chạy trùng trục cột. null = bó hoặc hành lang cáp đụng quạt, nhãn.
        static List<List<double[]>> Bo(List<double[]> f, double nua, double u, List<double[]> o, double[] trucU, double[] trucV, double s, double sau, out double diem, out double giua)
        {
            diem = giua = 0;
            List<double[]>[] ben = { f.FindAll(p => p[0] < u), f.FindAll(p => p[0] >= u) };
            List<List<double[]>> hang = new List<List<double[]>>();
            foreach (double[] p in f.OrderBy(p => p[1])) if (hang.Count > 0 && p[1] - hang[hang.Count - 1][0][1] <= HANG) hang[hang.Count - 1].Add(p); else hang.Add(new List<double[]> { p });
            double bo0 = u - ben[0].Count * s - 0.3, bo1 = u + ben[1].Count * s + 0.3, cao = 0;
            giua = u + (ben[1].Count - ben[0].Count) * s / 2;
            List<double[]>[] kq = new List<double[]>[f.Count]; int[] dem = { 0, 0 };
            foreach (List<double[]> h in hang)
            {
                double duoi = h.Min(p => p[1]), tren = h.Max(p => p[1]);
                List<double[]> cua = o.FindAll(b => b[3] > duoi - 3 * nua && b[1] < tren + nua && h.Exists(p => b[0] < p[0] + 6 * nua && b[2] > p[0] - 6 * nua)); // khung quạt, nhãn của hàng
                double lan = Math.Max(h.Count(p => p[0] < u), h.Count(p => p[0] >= u)) * s, goc = Math.Min(duoi - nua, cua.Select(b => b[1]).DefaultIfEmpty(duoi).Min()) - 0.4, v = double.NaN;
                double trai = Math.Min(u, h.Min(p => p[0])), phai = Math.Max(u, h.Max(p => p[0]));
                foreach (bool boTruc in new bool[] { false, true })     // nhà nhịp nhỏ: thà trùng trục cột còn hơn không có đường
                    for (double x = goc; x - lan > sau + 0.3 && x > goc - 4 && double.IsNaN(v); x -= 0.2)
                        if (!o.Exists(b => Giao(b, new double[] { trai, x - lan, phai, x }, 0.15)) && (boTruc || !trucV.Any(t => t > x - lan - 0.4 && t < x + 0.4))) v = x;
                if (double.IsNaN(v)) return null;
                cao = Math.Max(cao, v);
                for (int b = 0; b < 2; b++)
                {
                    int dau = b == 0 ? 1 : -1;
                    List<double[]> ds = h.Where(p => p[0] < u == (b == 0)).OrderBy(p => dau * p[0]).ToList(); // từ xa tới gần bó
                    for (int i = 0; i < ds.Count; i++, dem[b]++)
                    {
                        double[] p = ds[i]; double lan1 = v - (ds.Count - 1 - i) * s, dung = u - dau * s * (ben[b].Count - dem[b] - 0.5), x = p[0];
                        List<double[]> d = new List<double[]>();
                        double[] can = o.Find(k => k[0] < x + 0.1 && k[2] > x - 0.1 && k[1] < p[1] - nua - 0.01 && k[3] > lan1 && k[3] < p[1]); // nhãn nằm trên đường xuống: ra bên hông quạt
                        if (can != null) { d.Add(new double[] { x + dau * nua, p[1] }); x = dau > 0 ? Math.Max(can[2], x + nua) + 0.3 : Math.Min(can[0], x - nua) - 0.3; d.Add(new double[] { x, p[1] }); if (dau * (dung - x) < 0) return null; }
                        else d.Add(new double[] { x, p[1] - nua });
                        d.Add(new double[] { x, lan1 }); d.Add(new double[] { dung, lan1 }); d.Add(new double[] { dung, sau });
                        for (int j = 0; j + 1 < d.Count; j++) diem += Math.Abs(d[j][0] - d[j + 1][0]) + Math.Abs(d[j][1] - d[j + 1][1]);
                        kq[f.IndexOf(p)] = d;
                    }
                }
            }
            if (o.Exists(b => Giao(b, new double[] { bo0, 0, bo1, cao }, 0))) return null;
            diem = diem / f.Count + 5 * trucU.Count(t => t > bo0 && t < bo1);
            return kq.ToList();
        }
    }
}
