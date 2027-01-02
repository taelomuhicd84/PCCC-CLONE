// Phép tính 13 hút khói — đề xuất tuyến ống tham khảo từ vùng, số miệng, chỗ đặt quạt. File THUẦN. C# 5.
// Cách làm: xoay theo phương nhà, rải lưới ô vuông, chọn trục ống giữa các dải, chia miệng dọc trục, nối các trục về quạt bằng đường ít co.
// Hướng d: 0 = ngang (dọc hàng ô), 1 = dọc. Ô = y·nx + x.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class DeXuatHk
    {
        // Quy ước của plugin
        const int MAX_O = 160000, MAX_VONG = 8, MAX_MANH = 60, MAX_LAY = 5000000, MAX_TRUOT = 200;
        const int GIA_SAT = 3, GIA_NGOAI = 10;                          // giá một ô: sát tường hoặc sát ống khác; ngoài vùng
        const int TI_LE = 8, XA_QUAT = 2;                               // giá tính theo 1/8 ô; điểm rẽ nhánh xa quạt thêm 1 ô ống thì đắt thêm 2/8 ô
        const double RE = 3.0, GAN_MIENG = 1.0, TUONG = 2.0;            // m: một lần rẽ đổi được bấy nhiêu ống; miệng cách co, tê; ống cách tường khi đủ chỗ
        const double XA_MIENG_QUAT = 2.5;                               // m: miệng cách quạt khi trục còn chỗ, đủ cho côn, nối mềm, thân quạt, thêm 300 mm hở
        const double THANG_HANG = 1.18;                                 // ưu tiên trục thẳng hàng với quạt, trục khác: lệch tâm dải tới 1/10 bề rộng thì đi thẳng, khỏi thêm hai co
        const double DAI_RONG = 40;                                     // m: kho, xưởng (vùng có ô HK_VAM): một hàng miệng lo dải rộng tới đây; mẫu đi một hàng ở dải 36 m
        const double SOT_MIN = 8, SOT_XA = 5;                           // m²; m: phần vùng không trục nào phủ, rộng từng ấy và có chỗ cách mọi trục ống xa hơn thế thì phải báo
        const string TU_VE = "không dựng được tuyến, hãy tự vẽ tim ống";

        /// rongOng: m. null khi có loi; Mieng có Vung, chưa có cỡ.
        public static ThoHk Tao(List<VungHk> vung, double[] quat, double rongOng, List<string> loi, List<string> luuY)
        {
            if (vung == null || vung.Count == 0) { loi.Add("chưa có vùng hút khói"); return null; }
            if (quat == null) { loi.Add("chưa có quạt"); return null; }
            May m = new May { Vung = vung, Quat = quat, Loi = loi, LuuY = luuY };
            ThoHk kq = m.Chay(Math.Max(0.15, Math.Min(0.5, rongOng / 2 + 0.1)));
            if (kq == null) return null;
            kq.Sot = m.Sot;
            TuyenHk t = DungTuyenHk.Dung(kq, vung);
            if (t.Loi.Count == 0 && t.Mieng.Count == kq.Mieng.Count) return kq;
            loi.Add(TU_VE);
            return null;
        }

        /// Trục ống ứng viên: ô A…B trên một hàng (cột).
        class Truc { public int D, Hang, A, B, Tong; public int[] Phu; public int SoMieng = 1; }
        /// Mảnh trục từ miệng đầu tới miệng cuối, chờ nối về quạt.
        class Manh { public int D, Vung; public int[] O; public bool Noi; }

        class May
        {
            public List<double[]> Sot = new List<double[]>();
            public List<VungHk> Vung; public double[] Quat; public List<string> Loi, LuuY;
            double o, cos, sin, canhMieng; int nx, ny, n, oQuat, tran; // tran: số trục, số dải tối đa của vùng đang xét
            int[] vungO; float[] toiTuong;                              // vùng của ô (-1 ngoài, -2 lỗ, -3 lỗ chứa quạt); khoảng cách tới tường, chỉ đúng khi < 1 m
            int[][] dau = new int[2][], cuoi = new int[2][];            // dây ngang, dây dọc qua ô: vị trí đầu, cuối
            byte[] phuong;                                              // bit 1 thuộc phương ngang, bit 2 phương dọc
            bool[] daPhu;
            HashSet<int>[] thangHang = { new HashSet<int>(), new HashSet<int>() };
            List<Manh> manh = new List<Manh>(); List<int[]> mieng = new List<int[]>();  // mieng: {ô, vùng}
            int[] manhO; bool[] satOng;                                 // mảnh của ô (0 = không); ô chạy sát ống
            int[] cha, huong, xa;                                           // cây ô: cha (-1 gốc, -2 ngoài cây), hướng ống tại ô (-1 mọi hướng), số ô tới quạt

            int Buoc(int d) { return d == 0 ? 1 : nx; }
            int O(int d, int hang, int p) { return d == 0 ? hang * nx + p : p * nx + hang; }
            int SoHang(int d) { return d == 0 ? ny : nx; }
            int SoCot(int d) { return d == 0 ? nx : ny; }

            public ThoHk Chay(double c)
            {
                if (!RaiLuoi(PhuongNha())) { Loi.Add("vùng hoặc quạt quá xa nhau: kiểm tầng, đơn vị bản vẽ"); return null; }
                manhO = new int[n]; satOng = new bool[n]; daPhu = new bool[n];
                cha = Enumerable.Repeat(-2, n).ToArray(); huong = new int[n]; xa = new int[n];
                thangHang[0].Add(oQuat / nx); thangHang[1].Add(oQuat % nx);
                for (int v = 0; v < Vung.Count; v++)
                {
                    List<Truc> truc = ChonTruc(v, c);
                    if (truc.Count == 0 && c > 0.15) { truc = ChonTruc(v, 0.15); if (truc.Count > 0) LuuY.Add(Vung[v].Ten() + ": vùng hẹp hơn ống, kiểm lại chỗ đi ống"); }
                    if (truc.Count == 0) { Loi.Add(Vung[v].Ten() + ": vùng quá hẹp, không đặt được ống"); return null; }
                    ChiaMieng(v, truc);
                    TimSot(v, truc);
                }
                if (!NoiVeQuat(c)) return null;
                DoiMieng();
                return RaNet();
            }

            /// Góc phương nhà, rad trong (-45°; 45°].
            double PhuongNha()
            {
                List<double[]> canh = new List<double[]>(); double chuVi = 0;
                foreach (VungHk v in Vung)
                    for (int i = 0, j = v.Bien.Count - 1; i < v.Bien.Count; j = i++)
                    {
                        double dx = v.Bien[i][0] - v.Bien[j][0], dy = v.Bien[i][1] - v.Bien[j][1], l = Math.Sqrt(dx * dx + dy * dy);
                        if (l > 1e-6) { canh.Add(new double[] { Math.Atan2(dy, dx), l }); chuVi += l; }
                    }
                double tot = 0, goc = 0;
                foreach (double[] k in canh)
                {
                    double tong = 0, lech = 0;
                    foreach (double[] e in canh)
                    {
                        double g = Math.IEEERemainder(e[0] - k[0], Math.PI / 2);
                        if (Math.Abs(g) <= 3 * Math.PI / 180 + 1e-9) { tong += e[1]; lech += g * e[1]; }
                    }
                    if (tong > tot + 1e-6) { tot = tong; goc = k[0] + lech / tong; }
                }
                if (tot < 0.4 * chuVi) LuuY.Add("vùng không có phương chính rõ, nên tự vẽ tim ống");
                return Math.IEEERemainder(goc, Math.PI / 2);
            }

            double[] VeLuoi(double[] p) { double x = p[0] - Quat[0], y = p[1] - Quat[1]; return new double[] { x * cos + y * sin, y * cos - x * sin }; }

            bool RaiLuoi(double goc)
            {
                cos = Math.Cos(goc); sin = Math.Sin(goc);
                List<List<double[]>> bien = Vung.ConvertAll(v => v.Bien.ConvertAll(p => VeLuoi(p)));
                List<List<List<double[]>>> lo = Vung.ConvertAll(v => v.Lo.ConvertAll(l => l.ConvertAll(p => VeLuoi(p))));
                double x0 = 0, y0 = 0, x1 = 0, y1 = 0;                  // quạt là gốc
                foreach (double[] p in bien.SelectMany(b => b)) { x0 = Math.Min(x0, p[0]); x1 = Math.Max(x1, p[0]); y0 = Math.Min(y0, p[1]); y1 = Math.Max(y1, p[1]); }
                int trai = 0, duoi = 0;
                for (o = 0.25; ; o *= 2)
                {
                    if (o > 1) return false;
                    if (!(((x1 - x0) / o + 9) * ((y1 - y0) / o + 9) <= MAX_O)) continue;
                    trai = (int)Math.Ceiling(-x0 / o) + 3; duoi = (int)Math.Ceiling(-y0 / o) + 3;
                    nx = trai + (int)Math.Ceiling(x1 / o) + 4; ny = duoi + (int)Math.Ceiling(y1 / o) + 4;
                    break;
                }
                n = nx * ny; oQuat = duoi * nx + trai;
                vungO = Enumerable.Repeat(-1, n).ToArray(); toiTuong = Enumerable.Repeat(1f, n).ToArray();
                // Lỗ trước, vùng sau: phòng nằm trong lỗ của vùng khác vẫn có thể là một vùng riêng. Lỗ chứa quạt (trục đứng trong lõi) thì ống ra được.
                foreach (List<double[]> l in lo.SelectMany(t => t)) To(new List<List<double[]>> { l }, trai, duoi, DungTuyenHk.TrongDaGiac(l, 0, 0) ? -3 : -2);
                for (int v = 0; v < bien.Count; v++) To(new List<List<double[]>>(lo[v]) { bien[v] }, trai, duoi, v);
                foreach (List<double[]> r in bien.Concat(lo.SelectMany(t => t)))
                    for (int i = 0, j = r.Count - 1; i < r.Count; j = i++) DoTuong(r[j], r[i], trai, duoi);
                DoDay();
                return true;
            }

            /// Tô ô có tâm nằm trong (chẵn lẻ) các vòng.
            void To(List<List<double[]>> vong, int trai, int duoi, int so)
            {
                List<double> cat = new List<double>();
                for (int y = 0; y < ny; y++)
                {
                    double yy = (y - duoi) * o;
                    cat.Clear();
                    foreach (List<double[]> r in vong)
                        for (int i = 0, j = r.Count - 1; i < r.Count; j = i++)
                            if ((r[i][1] > yy) != (r[j][1] > yy)) cat.Add(r[i][0] + (yy - r[i][1]) * (r[j][0] - r[i][0]) / (r[j][1] - r[i][1]));
                    cat.Sort();
                    for (int k = 0; k + 1 < cat.Count; k += 2)
                        for (int x = (int)Math.Ceiling(cat[k] / o - 1e-6) + trai; (x - trai) * o < cat[k + 1] - 1e-6; x++) vungO[y * nx + x] = so;
                }
            }

            void DoTuong(double[] a, double[] b, int trai, int duoi)
            {
                int xa = (int)((Math.Min(a[0], b[0]) - 1) / o) + trai, xb = (int)((Math.Max(a[0], b[0]) + 1) / o) + trai, ya = (int)((Math.Min(a[1], b[1]) - 1) / o) + duoi, yb = (int)((Math.Max(a[1], b[1]) + 1) / o) + duoi;
                double t;
                for (int y = Math.Max(0, ya); y <= Math.Min(ny - 1, yb); y++)
                    for (int x = Math.Max(0, xa); x <= Math.Min(nx - 1, xb); x++)
                        toiTuong[y * nx + x] = Math.Min(toiTuong[y * nx + x], (float)DungTuyenHk.ToiDoan((x - trai) * o, (y - duoi) * o, a, b, out t));
            }

            void DoDay()
            {
                for (int d = 0; d < 2; d++)
                {
                    dau[d] = new int[n]; cuoi[d] = new int[n];
                    for (int h = 0; h < SoHang(d); h++)
                        for (int p = 0, q; p < SoCot(d); p = q)
                        {
                            for (q = p + 1; q < SoCot(d) && vungO[O(d, h, q)] == vungO[O(d, h, p)]; q++) { }
                            for (int i = p; i < q; i++) { dau[d][O(d, h, i)] = p; cuoi[d][O(d, h, i)] = q - 1; }
                        }
                }
                phuong = new byte[n];
                for (int i = 0; i < n; i++)
                {
                    int g = cuoi[0][i] - dau[0][i] + 1, s = cuoi[1][i] - dau[1][i] + 1;
                    phuong[i] = (byte)((g >= 0.8 * s ? 1 : 0) | (s >= 0.8 * g ? 2 : 0));
                }
            }

            /// Dải mà trục hướng d, hàng h phủ được tại ô i: dây vuông góc chia đều thành dải rộng tới √(diện tích một miệng), không xa trục quá r ô.
            void Dai(int d, int i, int h, int r, out int tu, out int den)
            {
                int a = dau[1 - d][i], w = cuoi[1 - d][i] - a + 1, k = SoDai(w), j = (h - a) * k / w;
                tu = Math.Max(a + j * w / k, h - r); den = Math.Min(a + (j + 1) * w / k - 1, h + r);
            }
            int SoDai(int w) { return Math.Min(tran, Math.Max(1, (int)Math.Ceiling(w * o / canhMieng - 0.05))); }

            /// Phủ kín vùng v bằng ít trục nhất: mỗi lượt lấy trục phủ được nhiều nhất và cân hai bên nhất.
            List<Truc> ChonTruc(int v, double c)
            {
                List<Truc> kq = new List<Truc>(); HashSet<int> bo = new HashSet<int>(); // bo: {ô đầu, hướng} của trục phủ thêm quá ít, khỏi xét lại
                canhMieng = double.IsNaN(Hk.So(Vung[v].Ts, "HK_VAM")) ? Math.Sqrt(So("mieng_dien_tich_max")) : DAI_RONG;
                int dem = 0; int[] tam = new int[2];
                tran = !Hk.Tam(Vung[v].Ts, "HK_VN") ? Math.Min(MAX_VONG, Vung[v].SoMieng) : MAX_VONG;
                for (int i = 0; i < n; i++) if (vungO[i] == v) dem++;
                for (int d = 0; d < 2; d++)
                {
                    List<int> w = new List<int>();
                    for (int i = 0; i < n; i++) if (vungO[i] == v && (phuong[i] & (d + 1)) != 0) w.Add(cuoi[1 - d][i] - dau[1 - d][i] + 1);
                    if (w.Count == 0) continue;
                    w.Sort();
                    int giua = w[w.Count / 2];
                    tam[d] = (int)Math.Ceiling(giua / 2.0 / SoDai(giua)) + 2;
                }
                int[] tong = new int[n];
                while (kq.Count < tran)
                {
                    double diemTot = double.MinValue; Truc tot = null;
                    for (int d = 0; d < 2; d++)
                    {
                        int bv = Buoc(1 - d), r = tam[d];
                        for (int i = 0; i < n; i++) tong[i] = (i >= bv && (d == 0 || i % nx > 0) ? tong[i - bv] : 0) + (vungO[i] == v && !daPhu[i] && (phuong[i] & (d + 1)) != 0 ? 1 : 0);
                        for (int h = 0; h < SoHang(d); h++)
                            for (int p = 0; p < SoCot(d); p++)
                            {
                                double diem = 0; int a = p;
                                for (int i; p < SoCot(d) && vungO[i = O(d, h, p)] == v && toiTuong[i] >= c - 1e-4; p++)
                                {
                                    int tu, den, t0 = dau[1 - d][i], t1 = cuoi[1 - d][i];
                                    Dai(d, i, h, r, out tu, out den);
                                    int len = tong[i + (den - h) * bv] - tong[i], xuong = tong[i - bv] - tong[i - (h - tu + 1) * bv];
                                    diem += len + xuong - 0.5 * Math.Abs(len - xuong) + tong[i] - tong[i - bv];
                                    if (Math.Min(h - t0, t1 - h) + 0.5 < Math.Min(TUONG / o, 0.4 * (t1 - t0 + 1)) - 1e-9) diem -= 2 * Math.Min(t1 - t0 + 1, 2 * r); // chỗ hai nhánh giao nhau dây dài bằng cả nhánh kia
                                }
                                if (p == a || bo.Contains(2 * O(d, h, a) + d)) continue;
                                if (thangHang[d].Contains(h)) diem *= THANG_HANG;
                                if (diem > diemTot + 1e-6) { diemTot = diem; tot = new Truc { D = d, Hang = h, A = a, B = p - 1 }; }
                            }
                    }
                    if (tot == null) break;
                    if (!Phu(tot, tam[tot.D], kq.Count == 0 ? 0 : Math.Max(0.1 * dem, 10 / (o * o))))
                    {
                        bo.Add(2 * O(tot.D, tot.Hang, tot.A) + tot.D);  // trục điểm cao mà phủ ít (ngã rẽ): nhánh khác có thể còn trống cả dải
                        if (bo.Count > MAX_TRUOT) break;
                        continue;
                    }
                    kq.Add(tot);
                    thangHang[tot.D].Add(tot.Hang);
                }
                return kq;
            }

            /// Đếm ô trục t phủ thêm; đủ itNhat thì đánh dấu, nhận trục.
            bool Phu(Truc t, int r, double itNhat)
            {
                t.Phu = new int[t.B - t.A + 1];
                List<int> moi = new List<int>();
                // Ô cuối trục phủ luôn phần sát tường, cho miệng chia đều theo cả bề dài phòng.
                for (int p = dau[t.D][O(t.D, t.Hang, t.A)]; p <= cuoi[t.D][O(t.D, t.Hang, t.B)]; p++)
                {
                    int i = O(t.D, t.Hang, p), bv = Buoc(1 - t.D);
                    if (p < t.A && dau[t.D][O(t.D, t.Hang, t.A)] < t.A - 1.5 / o || p > t.B && cuoi[t.D][O(t.D, t.Hang, t.B)] > t.B + 1.5 / o) continue;
                    int tu, den;
                    Dai(t.D, i, t.Hang, r, out tu, out den);
                    for (int q = tu; q <= den; q++)
                    {
                        int j = i + (q - t.Hang) * bv;
                        if (daPhu[j] || (phuong[j] & (t.D + 1)) == 0) continue;
                        moi.Add(j); t.Phu[Math.Max(0, Math.Min(t.B - t.A, p - t.A))]++;
                    }
                }
                t.Tong = moi.Count;
                if (t.Tong == 0 || t.Tong < itNhat) return false;
                foreach (int j in moi) daPhu[j] = true;
                return true;
            }

            /// Mảng ô liền nhau của vùng v chưa trục nào phủ, từ SOT_MIN m² trở lên: ghi diện tích và một điểm nằm trong mảng.
            void TimSot(int v, List<Truc> truc)
            {
                bool[] qua = new bool[n];
                double ho = SOT_XA + (double.IsNaN(Hk.So(Vung[v].Ts, "HK_VAM")) ? 0 : DAI_RONG / 2);  // kho, xưởng: D.7 chỉ buộc 1.000 m² một miệng, góc xa hơn nửa dải một chút không phải chỗ sót
                for (int i = 0; i < n; i++)
                {
                    if (qua[i] || daPhu[i] || vungO[i] != v) continue;
                    List<int> m = new List<int> { i }; qua[i] = true;
                    for (int k = 0; k < m.Count; k++)
                        foreach (int b in new int[] { 1, -1, nx, -nx })
                        {
                            int j = m[k] + b;
                            if (j < 0 || j >= n || Math.Abs(b) == 1 && j / nx != m[k] / nx || qua[j] || daPhu[j] || vungO[j] != v) continue;
                            qua[j] = true; m.Add(j);
                        }
                    Func<int, Truc, double> xa = delegate(int j, Truc t)
                    {
                        int doc = t.D == 0 ? j % nx : j / nx, ngang = t.D == 0 ? j / nx : j % nx, d = Math.Max(0, Math.Max(t.A - doc, doc - t.B));
                        return Math.Sqrt((double)d * d + (double)(ngang - t.Hang) * (ngang - t.Hang)) * o;
                    };
                    if (m.Count * o * o < SOT_MIN || !m.Exists(j => truc.TrueForAll(t => xa(j, t) > ho))) continue;
                    double x = m.Average(j => j % nx), y = m.Average(j => j / nx);
                    double[] p = Diem(m.OrderBy(j => Math.Abs(j % nx - x) + Math.Abs(j / nx - y)).First());
                    Sot.Add(new double[] { v, m.Count * o * o, p[0], p[1] });
                }
            }

            static double So(string khoa) { return HangSo.So(PhienHutKhoi.DU_LIEU, khoa); }

            /// Chia số miệng cho các trục theo diện tích phủ, đặt miệng, chẻ trục tại chỗ cắt trục cũ.
            void ChiaMieng(int v, List<Truc> truc)
            {
                VungHk vg = Vung[v];
                int so = Math.Max(vg.SoMieng, truc.Count);
                if (vg.HanhLang())
                {
                    string khoa; double dai = DungTuyenHk.DaiHanhLang(vg, out khoa);
                    so = Math.Max(so, (int)Math.Ceiling(dai / So(khoa) - 1e-6));
                    if (dai > So("hl_doan_max") + 1e-6) LuuY.Add(vg.Ten() + ": QCVN 06 D.4 a: chia hành lang thành đoạn không quá " + SoVn.VietGon(So("hl_doan_max"), 0) + " m");
                }
                if (so > vg.SoMieng && !Hk.Tam(vg.Ts, "HK_VN")) LuuY.Add(vg.Ten() + ": đặt " + so + " miệng, nhiều hơn " + vg.SoMieng + " miệng đã gõ, để phủ hết vùng");
                for (int i = truc.Count; i < so; i++) truc.OrderByDescending(t => (double)t.Tong / t.SoMieng).First().SoMieng++;
                foreach (Truc t in truc)
                {
                    List<int> o1 = new List<int>();
                    for (int z = 0, p = 0, truoc = 0; z < t.SoMieng; z++)
                    {
                        double moc = (z + 0.5) / t.SoMieng * t.Tong;
                        while (p < t.B - t.A && truoc + t.Phu[p] < moc - 1e-9) truoc += t.Phu[p++];
                        int cho = Tranh(t, t.A + p);
                        if (cho < 0 || o1.Contains(cho)) LuuY.Add(vg.Ten() + ": quá nhiều miệng cho vùng, bỏ bớt 1 miệng"); else o1.Add(cho);
                    }
                    o1.Sort();
                    for (int i = 0, j; i < o1.Count; i = j)             // một mảnh: các miệng liền nhau không bị trục cũ chen giữa
                    {
                        for (j = i + 1; j < o1.Count && Enumerable.Range(o1[j - 1], o1[j] - o1[j - 1]).All(p => manhO[O(t.D, t.Hang, p)] == 0); j++) { }
                        ThemManh(v, t, o1.GetRange(i, j - i));
                    }
                }
            }

            /// Miệng rơi vào chỗ trục cũ đi qua: dời dọc trục ra cách 1 m; sát quạt thì dời ra cách XA_MIENG_QUAT. Không còn chỗ ⇒ -1.
            int Tranh(Truc t, int p)
            {
                int xa = (int)Math.Round(GAN_MIENG / o);
                Func<int, double> toiQuat = q => { int i = O(t.D, t.Hang, q), dx = i % nx - oQuat % nx, dy = i / nx - oQuat / nx; return Math.Sqrt((double)dx * dx + (double)dy * dy) * o; };
                Func<int, bool> trong = q => q >= t.A && q <= t.B && Enumerable.Range(q - xa + 1, 2 * xa - 1).All(i => i < t.A || i > t.B || manhO[O(t.D, t.Hang, i)] == 0);
                if (toiQuat(p) < XA_MIENG_QUAT)
                {
                    // Về phía phần lớn vùng trước: các miệng còn lại ở phía đó thì ống vào quạt chỉ rẽ một co, không thành chạc ba
                    int v = vungO[O(t.D, t.Hang, t.A)], dem = 0; double tam = 0;
                    for (int i = 0; i < n; i++) if (vungO[i] == v) { tam += t.D == 0 ? i % nx : i / nx; dem++; }
                    int dau1 = tam / dem >= p ? 1 : -1;
                    foreach (int b in new int[] { dau1, -dau1 }) for (int k = 0; k <= 6 * xa; k++) if (trong(p + b * k) && toiQuat(p + b * k) >= XA_MIENG_QUAT) return p + b * k;
                }
                for (int k = 0; k <= 4 * xa; k++) { if (trong(p + k)) return p + k; if (trong(p - k)) return p - k; }
                return -1;
            }

            void ThemManh(int v, Truc t, List<int> cho)
            {
                Manh g = new Manh { D = t.D, Vung = v, O = Enumerable.Range(cho[0], cho[cho.Count - 1] - cho[0] + 1).Select(p => O(t.D, t.Hang, p)).ToArray() };
                manh.Add(g);
                foreach (int p in cho) mieng.Add(new int[] { O(t.D, t.Hang, p), v });
                foreach (int i in g.O) { manhO[i] = manh.Count; if (g.O.Length > 1) DanhSat(i, g.D); }
            }

            /// Ô hai bên ống trong 1 m: đi song song sát ống thì đắt.
            void DanhSat(int i, int d)
            {
                int b = Buoc(1 - d);
                for (int k = 1; k * o <= 1 + 1e-9; k++) { if (i + k * b < n) satOng[i + k * b] = true; if (i - k * b >= 0) satOng[i - k * b] = true; }
            }

            // ---- nối các mảnh về quạt ----
            bool NoiVeQuat(double c)
            {
                if (manh.Count > MAX_MANH) { Loi.Add(TU_VE); return false; }
                cha[oQuat] = -1; huong[oQuat] = -1;
                if (manhO[oQuat] > 0) NhanManh(oQuat, -1);
                int[] gia = new int[n];
                for (int i = 0; i < n; i++) gia[i] = vungO[i] == -2 ? -1 : TI_LE * (vungO[i] == -1 ? GIA_NGOAI : vungO[i] == -3 || toiTuong[i] < c - 1e-4 ? GIA_SAT : 1);
                int re = (int)Math.Round(RE / o * TI_LE), lay = 0;
                int[] kc = new int[4 * n], truoc = new int[4 * n];
                Dong hang = new Dong();
                while (manh.Exists(g => !g.Noi))
                {
                    int dich = TimDuong(gia, re, kc, truoc, hang, ref lay);
                    if (dich < 0) { Loi.Add(Vung[manh.Find(g => !g.Noi).Vung].Ten() + ": không có đường đi ống về quạt"); return false; }
                    if (lay > MAX_LAY) { Loi.Add(TU_VE); return false; }
                    List<int> duong = new List<int>();
                    for (int st = dich; truoc[st] >= 0; st = truoc[st]) duong.Add(st);
                    duong.Reverse();
                    foreach (int st in duong)
                    {
                        int i = st / 4;
                        cha[i] = truoc[st] / 4; xa[i] = xa[cha[i]] + 1; huong[i] = st % 4 % 2;
                        if (st != dich) DanhSat(i, huong[i]);
                    }
                    NhanManh(dich / 4, dich % 4 % 2);
                }
                return true;
            }

            /// Đưa cả mảnh chứa ô "vao" vào cây, chảy về ô đó. h = hướng ống tới (mảnh chỉ có một ô thì lấy theo).
            void NhanManh(int vao, int h)
            {
                Manh g = manh[manhO[vao] - 1]; int t = Array.IndexOf(g.O, vao);
                g.Noi = true;
                for (int i = 0; i < g.O.Length; i++) { if (i != t) { cha[g.O[i]] = g.O[i < t ? i + 1 : i - 1]; xa[g.O[i]] = xa[vao] + Math.Abs(i - t); } huong[g.O[i]] = g.O.Length > 1 ? g.D : h; }
            }

            /// Đường rẻ nhất từ cây tới một mảnh chưa nối; trả trạng thái đích (ô·4 + hướng), không có ⇒ -1. Hướng: 0 phải, 1 lên, 2 trái, 3 xuống.
            int TimDuong(int[] gia, int re, int[] kc, int[] truoc, Dong hang, ref int lay)
            {
                for (int i = 0; i < kc.Length; i++) kc[i] = int.MaxValue;
                hang.So = 0;
                long he = 4L * n;
                bool[] khuc = Khuc(); int sat = (int)Math.Round(GAN_MIENG / o);
                for (int i = 0; i < n; i++)
                {
                    if (cha[i] == -2) continue;
                    // rẽ nhánh cách một co, tê dưới 1 m: không đủ chỗ cho hai phụ kiện, thà rẽ ngay tại chỗ đó
                    int chat = !khuc[i] && Enumerable.Range(1, sat - 1).Any(k => new int[] { i - k, i + k, i - k * nx, i + k * nx }.Any(j => j >= 0 && j < n && khuc[j])) ? re : 0;
                    for (int h = 0; h < 4; h++) { kc[4 * i + h] = xa[i] * XA_QUAT + chat + (huong[i] < 0 || huong[i] == h % 2 ? 0 : re); truoc[4 * i + h] = -1; hang.Them(kc[4 * i + h] * he + 4 * i + h); }
                }
                while (hang.So > 0 && ++lay <= MAX_LAY)
                {
                    long k = hang.Lay();
                    int st = (int)(k % he), gt = (int)(k / he), i = st / 4, h0 = st % 4;
                    if (gt > kc[st]) continue;
                    if (manhO[i] > 0 && cha[i] == -2) return st;
                    int x = i % nx, y = i / nx;
                    for (int h = 0; h < 4; h++)
                    {
                        if (h == (h0 + 2) % 4 || (truoc[st] < 0 && h != h0)) continue; // ô nguồn đã có đủ bốn hướng riêng
                        int x2 = h == 0 ? x + 1 : h == 2 ? x - 1 : x, y2 = h == 1 ? y + 1 : h == 3 ? y - 1 : y, j = y2 * nx + x2;
                        if (x2 < 0 || y2 < 0 || x2 >= nx || y2 >= ny || gia[j] < 0 || cha[j] != -2) continue;
                        bool dich = manhO[j] > 0;
                        int g2 = gt + (satOng[j] && !dich ? Math.Max(GIA_SAT * TI_LE, gia[j]) : gia[j]) + (h == h0 ? 0 : re + (GanRe(st, truoc) ? re : 0));
                        if (dich) { Manh g = manh[manhO[j] - 1]; if (g.O.Length > 1 && g.D != h % 2) g2 += re; }
                        if (g2 >= kc[4 * j + h]) continue;
                        kc[4 * j + h] = g2; truoc[4 * j + h] = st;
                        hang.Them(g2 * he + 4 * j + h);
                    }
                }
                return -1;
            }

            /// Từ trạng thái st lùi dưới 1 m đã gặp chỗ rẽ khác hoặc cây ống.
            bool GanRe(int st, int[] truoc)
            {
                int k = (int)Math.Round(1 / o), s = st;
                for (int i = 0; i < k; i++) { if (truoc[s] < 0) return i > 0; if (truoc[s] % 4 != s % 4) return true; s = truoc[s]; }
                return false;
            }

            /// Ô đang có co, tê, chạc của cây ống.
            bool[] Khuc()
            {
                bool[] khuc = new bool[n]; int[] soCon = new int[n];
                for (int i = 0; i < n; i++)
                {
                    int c = cha[i];
                    if (c >= 0 && (++soCon[c] > 1 || (cha[c] >= 0 && c - i != cha[c] - c))) khuc[c] = true;
                }
                return khuc;
            }

            /// Nhánh chỉ có một miệng, ngắn dưới 1 m: miệng vốn nằm gọn trong bề rộng ống kia. Đưa miệng vào tim ống, bỏ nhánh.
            void BoNhanhCut()
            {
                int xaO = (int)Math.Round(GAN_MIENG / o);
                foreach (int[] g in mieng)
                {
                    Manh m = manh[manhO[g[0]] - 1]; bool[] khuc = Khuc(); int c = g[0];
                    if (m.O.Length > 1 || Enumerable.Range(0, n).Any(i => cha[i] == g[0])) continue;
                    int k = 0;
                    for (; k < xaO && cha[c] >= 0 && (c == g[0] || !khuc[c]); k++) c = cha[c];
                    int x = Math.Abs(c % nx - oQuat % nx), y = Math.Abs(c / nx - oQuat / nx);
                    if (k == xaO || !khuc[c] || vungO[c] != g[1] || Math.Sqrt((double)x * x + (double)y * y) * o < XA_MIENG_QUAT || mieng.Exists(t => t != g && Math.Max(Math.Abs(t[0] % nx - c % nx), Math.Abs(t[0] / nx - c / nx)) < xaO)) continue;
                    for (int i = g[0], j; i != c; i = j) { j = cha[i]; cha[i] = -2; manhO[i] = 0; }
                    if (manhO[c] == 0) { m.O = new int[] { c }; manh.Add(m); manhO[c] = manh.Count; }
                    g[0] = c;
                }
            }

            /// Miệng sát co, tê, quạt thì dời dọc trục tới chỗ gần nhất cách 1 m; không có chỗ thì để nguyên.
            void DoiMieng()
            {
                BoNhanhCut();
                bool[] khuc = Khuc();
                khuc[oQuat] = true;
                int xaO = (int)Math.Round(GAN_MIENG / o);
                foreach (int[] g in mieng)
                {
                    Manh m = manh[manhO[g[0]] - 1]; int[] d = m.O; int p = Array.IndexOf(d, g[0]), b = Buoc(m.D);
                    // Xét cả ô nối dài hai đầu mảnh: co có thể nằm ngay ngoài miệng cuối.
                    Func<int, IEnumerable<int>> quanh = q => Enumerable.Range(q - xaO + 1, 2 * xaO - 1).Select(i => d[0] + i * b).Where(i => i >= 0 && i < n && cha[i] != -2);
                    Func<int, bool> tot = q => q >= 0 && q < d.Length && quanh(q).All(i => !khuc[i] && !mieng.Exists(t => t != g && t[0] == i));
                    if (!quanh(p).Any(i => khuc[i])) continue;
                    for (int k = 1; k <= 3 * xaO; k++)
                    {
                        int q = tot(p + k) ? p + k : tot(p - k) ? p - k : -1;
                        if (q < 0) continue;
                        g[0] = d[q];
                        break;
                    }
                }
            }

            // ---- đổi cây ô thành nét ----
            ThoHk RaNet()
            {
                ThoHk kq = new ThoHk { Quat = new double[] { Quat[0], Quat[1] } };
                int[] soCon = new int[n]; int ngoai = 0;
                for (int i = 0; i < n; i++) if (cha[i] >= 0) { soCon[cha[i]]++; if (vungO[i] < 0) ngoai++; }
                if (ngoai > 0) LuuY.Add("ống đi ngoài vùng " + SoVn.Viet(ngoai * o, 1) + " m: kiểm chỗ xuyên tường");
                bool[] daVe = new bool[n];
                foreach (int[] g in mieng.OrderByDescending(t => xa[t[0]]).ThenBy(t => t[0]).ToList())
                {
                    double[] q = Diem(g[0]);
                    kq.Mieng.Add(new MiengHk { X = q[0], Y = q[1], Vung = g[1] });
                    if (daVe[g[0]]) continue;
                    List<double[]> net = new List<double[]> { q };
                    int i = g[0];
                    for (int truoc = i; !daVe[i] && cha[i] >= 0; truoc = i, i = cha[i])
                    {
                        daVe[i] = true;
                        if (i != g[0] && (soCon[i] > 1 || i - truoc != cha[i] - i)) net.Add(Diem(i));
                    }
                    daVe[i] = true;
                    if (i != g[0]) net.Add(Diem(i));
                    net.Reverse();
                    if (net.Count > 1) kq.Ong.Add(net);
                }
                return kq;
            }

            double[] Diem(int i)
            {
                double x = (i % nx - oQuat % nx) * o, y = (i / nx - oQuat / nx) * o;
                return new double[] { Quat[0] + x * cos - y * sin, Quat[1] + x * sin + y * cos };
            }
        }

        /// Hàng đợi ưu tiên (đống nhị phân) trên một mảng: lưới 160.000 ô không cấp phát từng phần tử.
        class Dong
        {
            long[] d = new long[1 << 16]; public int So;
            public void Them(long k)
            {
                if (So == d.Length) Array.Resize(ref d, 2 * So);
                int i = So++;
                for (int c; i > 0 && d[c = (i - 1) / 2] > k; i = c) d[i] = d[c];
                d[i] = k;
            }
            public long Lay()
            {
                long kq = d[0], k = d[--So];
                int i = 0;
                for (int c; (c = 2 * i + 1) < So; i = c)
                {
                    if (c + 1 < So && d[c + 1] < d[c]) c++;
                    if (d[c] >= k) break;
                    d[i] = d[c];
                }
                d[i] = k;
                return kq;
            }
        }
    }
}
