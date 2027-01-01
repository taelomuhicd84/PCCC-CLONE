// Thao tác spec "den_exit": biển EXIT trên cửa lối ra, EXIT chỉ hướng trong hành lang, đèn sự cố, sơ đồ chỉ dẫn thoát nạn.
// Luật: 07_CAD/01_TRI_THUC_VE/ve/den-exit-su-co.md; trị số: 03_DU_LIEU/bo_tri_chuong_exit.json; nền chung: 05_NEN_TANG_TINH/cad/BoTriTuong.cs; độ rọi: PhienDoRoi.cs. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.DoRoi;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string EX_CUA = "DEN_EXIT", EX_HUONG = "DEN_EXIT_HUONG", EX_SUCO = "DEN_SUCO", EX_SODO = "DEN_SO_DO";

        static bool ExLaHuong(string ma) { return ma.StartsWith(EX_HUONG, StringComparison.OrdinalIgnoreCase); }
        /// Biển tính vào khoảng cách 5.2.6: EXIT trên cửa, EXIT chỉ hướng; không kể biển tầm thấp.
        static bool ExLaBien(string ma) { return TT_DrLaBien(ma) && !ma.StartsWith("DEN_EXIT_THAP", StringComparison.OrdinalIgnoreCase); }

        /// hop, loi_ra; la_phong; moi_phong, so_do; den:{phi, beta | i0, beta | bang, cao, mf}. Không có loi_ra: chỉ trả danh sách lối ra, không vẽ.
        static void OpDenExit(GoiSpec g, Dictionary<string, object> o)
        {
            Dictionary<string, object> den = null;
            if (Lay(o, "den") != null && (den = Lay(o, "den") as Dictionary<string, object>) == null) throw new System.Exception("\"den\" phải là {\"phi\":lm, \"beta\":độ} hoặc {\"i0\":cd, \"beta\":độ} hoặc {\"bang\":\"góc:cd; ...\"}, thêm \"cao\" (m), \"mf\" nếu khác mặc định");
            List<BtNen> ds = BtQuet(g, o); Dictionary<string, object> kq;
            if (Lay(o, "loi_ra") == null) kq = BtBuoc1(ds);
            else
            {
                BtNhanLoiRa(g, ds, Lay(o, "loi_ra"));
                BtCo coE = BtLayCo(g, EX_CUA), coH = BtLayCo(g, EX_HUONG), coS = BtLayCo(g, EX_SUCO); double max = BtSo("exit_cach");
                foreach (BtNen n in ds.Where(x => x.Ra.Count > 0))
                {
                    ExTrenCua(n, coE, coS, LayCo(o, "moi_phong", false));
                    if (LayCo(o, "so_do", false)) ExSoDo(n, BtLayCo(g, EX_SODO));
                    else if (n.Ra.Count > 1) n.Bao.Add("tầng có " + n.Ra.Count + " lối ra, phải có sơ đồ chỉ dẫn thoát nạn (" + BtCanCu("so_do") + "): thêm \"so_do\":true");
                    List<int> di = Enumerable.Range(0, n.Mb.Phong.Count).Where(i => BtLoiDi(n.Mb.Phong[i])).ToList();
                    if (di.Count == 0) n.Bao.Add("không thấy hành lang, sảnh nào (theo tên phòng, theo hình): chưa đặt biển chỉ hướng, đèn sự cố dọc đường");
                    Dictionary<int, List<NhanhTim>> tim = di.ToDictionary(i => i, i => TimDuong.Tim(n.Mb.Phong[i].Bien, n.Mb.Phong[i].Lo));
                    foreach (int i in di.Where(i => tim[i].Count == 0)) n.Bao.Add(n.Mb.Phong[i].Ten + ": không dựng được tim đường (hành lang cong, sảnh không đều), tự đặt biển chỉ hướng" + (den == null ? ", đèn sự cố" : ""));
                    ExHuong(n, coH, tim, max);
                    if (den == null) { foreach (int i in di) ExSuCoBuoc(n, coS, i, tim[i]); if (di.Count > 0) n.Bao.Add("đèn sự cố trong hành lang rải theo bước " + SoVn.VietGon(BtSo("suco_buoc"), 1) + " m (đề xuất), chưa tính độ rọi: có thông số đèn thì gọi kèm \"den\" (" + BtCanCu("suco_do_roi") + ")"); }
                    else if (di.Count > 0) ExSuCoTinh(n, coS, di, den);
                }
                // Dựng biến thể mũi tên trước khi vẽ: block thay mẫu không tách được mũi tên thì báo lỗi lúc bản vẽ còn nguyên
                foreach (string b in ds.SelectMany(n => n.Dat).Select(d => d.Bien).Where(b => b != "").Distinct().ToList()) BtBienTheHuong(g, b);
                kq = BtVe(g, ds);
            }
            kq["op"] = "den_exit"; g.KqDoc.Add(kq);
        }

        // ---------- trên cửa ----------
        static void ExTrenCua(BtNen n, BtCo coE, BtCo coS, bool moiPhong)
        {
            // Cửa ra ngoài, cửa buồng thang người gọi không khai là lối ra thì không được tính là lối thoát của phòng
            MatBangMp mb = new MatBangMp { Phong = n.Mb.Phong };
            foreach (CuaMp c in n.Mb.Cua)
            {
                BtLoiRa r = n.Ra.Find(x => x.C == c);
                if (r != null) mb.Cua.Add(new CuaMp { Loai = c.Loai, X = c.X, Y = c.Y, A = r.Trong, B = -1 });
                else if (c.A >= 0 && c.B >= 0 && !BtLaThang(mb.Phong[c.A]) && !BtLaThang(mb.Phong[c.B])) mb.Cua.Add(c);
            }
            foreach (BtLoiRa r in n.Ra) ExMotCua(n, r.Trong, r.C, coE, coS, r.Noi, r.Lech);
            for (int i = 0; i < mb.Phong.Count; i++)
            {
                PhongMp p = mb.Phong[i]; if (p.LyDoBo != "" || BtLoiDi(p) || BtLaThang(p)) continue;
                List<CuaMp> ra = mb.Cua.FindAll(c => c.Loai == LoaiVach.Cua && TT_DrLoiRa(mb, c, i));
                if (ra.Count < 2 && !moiPhong) continue;
                foreach (CuaMp c in ra.Where(c => n.Mb.Cua.Contains(c))) ExMotCua(n, i, c, coE, coS, "cửa " + p.Ten + (ra.Count > 1 ? " (phòng " + ra.Count + " lối ra)" : ""));
            }
        }

        /// lech: m từ giữa ô dọc theo ô tới chỗ đặt biển.
        static void ExMotCua(BtNen n, int i, CuaMp c, BtCo coE, BtCo coS, string lyDo, double lech = 0)
        {
            double x = c.X + c.Ux * lech, y = c.Y + c.Uy * lech;
            BtDo e = BtCoSan(n, i, x, y, lech == 0 ? c.Rong / 2 + 0.5 : BtSo("loi_ra_bat"), m => ExLaBien(m) && !ExLaHuong(m));
            if (e == null)
            {
                e = BtTrenCua(n, i, c, coE); if (lech != 0) e = BtGan(i, e.Fx + c.Ux * lech, e.Fy + c.Uy * lech, e.Nx, e.Ny, coE);
                if (n.Chan.Exists(k => BtCham(k, e.K, 0))) n.Bao.Add("biển EXIT ở cửa " + n.O(x, y) + " đè thiết bị có sẵn: dời thiết bị đó");
            }
            n.Them(BtGhi(e, lyDo, BtCanCu("exit_cua")));
            BtDo s = BtCoSan(n, i, c.X, c.Y, c.Rong / 2 + 1.5, TT_DrLaDen);
            if (s == null)
            {
                // Sát cạnh biển, vẫn trên đầu cửa; hết chỗ thì ra mảng tường cạnh cửa
                double sg = c.A == i ? 1 : -1, nx = -c.Uy * sg, ny = c.Ux * sg, xa = (c.Ux < -1e-6 || c.Ux < 1e-6 && c.Uy < 0 ? -1 : 1) * (coE.A + coS.A + BT_HO);
                foreach (double d in new double[] { xa, -xa })
                {
                    double a = Math.Abs(e.Nx) + Math.Abs(e.Ny) > 0 ? lech : (e.Fx - c.X) * c.Ux + (e.Fy - c.Y) * c.Uy; BtDo m = BtTrenCua(n, i, c, coS);
                    double dx = c.Ux * (d + a), dy = c.Uy * (d + a); m = BtGan(i, m.Fx + dx, m.Fy + dy, nx, ny, coS);
                    bool lot = new double[] { -1, 1 }.All(k => n.Mb.Phong[i].Trong(m.Fx + c.Ux * k * coS.A + nx * coS.B, m.Fy + c.Uy * k * coS.A + ny * coS.B) && !n.Mb.Vach.TrongTuong(m.Fx + c.Ux * k * coS.A + nx * 0.03, m.Fy + c.Uy * k * coS.A + ny * 0.03, LoaiVach.Tuong));
                    if (lot && !n.Chan.Exists(k => BtCham(k, m.K, 0.02)) && !n.Chu.Exists(k => BtCham(k, m.K, 0.02))) { s = m; break; }
                }
                if (s == null) { List<BtDo> b = BtCanhCua(n, i, c, coS.A, 0, coS); if (b != null) s = b[0]; }
            }
            if (s == null) n.Bao.Add("cửa " + n.O(x, y) + ": không còn chỗ cho đèn sự cố cạnh biển EXIT"); else n.Them(BtGhi(s, "cạnh EXIT " + lyDo, BtCanCu("suco_cho")));
        }

        static void ExSoDo(BtNen n, BtCo co)
        {
            foreach (BtLoiRa r in n.Ra)
            {
                string lyDo = "cạnh lối ra " + n.O(r.P[0], r.P[1]); BtDo san = BtCoSan(n, r.Trong, r.C.X, r.C.Y, r.C.Rong / 2 + BtSo("tim_cho_trong") + 0.5, m => m.Equals(EX_SODO, StringComparison.OrdinalIgnoreCase));
                List<BtDo> b = san != null ? new List<BtDo> { san } : BtCanhCua(n, r.Trong, r.C, BtSo("so_do_cach_cua"), 0, co);
                if (b == null) n.Bao.Add(lyDo + ": không còn chỗ tường cho sơ đồ chỉ dẫn"); else n.Them(BtGhi(b[0], lyDo, BtCanCu("so_do")));
            }
        }

        // ---------- chỉ hướng ----------
        /// Một nhánh tim của hành lang, sảnh số Phong.
        class ExNhanh
        {
            public int Phong; public NhanhTim T; public double Ux, Uy;
            public ExNhanh(int phong, NhanhTim t) { Phong = phong; T = t; Ux = (t.X1 - t.X0) / t.Dai; Uy = (t.Y1 - t.Y0) / t.Dai; }
            public double Doc(double[] p) { return (p[0] - T.X0) * Ux + (p[1] - T.Y0) * Uy; }
            public double Ngang(double[] p) { return Math.Abs((p[1] - T.Y0) * Ux - (p[0] - T.X0) * Uy); }
            public double[] Tai(double s) { return new double[] { T.X0 + Ux * s, T.Y0 + Uy * s, Phong }; }
            /// Chỗ trên nhánh gần p nhất.
            public double[] Gan(double[] p) { return Tai(Math.Max(0, Math.Min(T.Dai, Doc(p)))); }
            public bool CatNgang(ExNhanh o) { return Math.Abs(Ux * o.Uy - Uy * o.Ux) >= 0.3; }
        }

        static void ExHuong(BtNen n, BtCo co, Dictionary<int, List<NhanhTim>> tim, double max)
        {
            // Biển trong phòng không nhìn thấy từ hành lang nên không tính vào khoảng cách dọc hành lang
            Func<List<BtDo>> bien = () => n.Dat.Where(d => ExLaBien(d.Ma) && tim.ContainsKey(d.Phong)).Concat(n.Mb.Tb.Where(t => ExLaBien(t.Ma) && tim.ContainsKey(t.Phong) && !n.Dat.Exists(d => d.CoSan && d.Fx == t.Xt && d.Fy == t.Yt)).Select(BtTuTb)).ToList();
            List<ExNhanh> nhanh = new List<ExNhanh>(); List<double[]> mau = new List<double[]>();
            foreach (KeyValuePair<int, List<NhanhTim>> k in tim)
            {
                List<double[]> doc = k.Value.SelectMany(t => ExMauNhanh(n, k.Key, t)).ToList(); if (doc.Count == 0) continue;
                if (n.Ra.TrueForAll(r => n.Duong.Tu(r.P)(doc[0]) == double.MaxValue)) { n.Bao.Add(n.Mb.Phong[k.Key].Ten + " (" + n.O(doc[0][0], doc[0][1]) + "): không thấy đường đi tới lối ra nào đã khai, chưa đặt biển chỉ hướng. Thiếu lối ra thì thêm vào loi_ra, cửa chưa nhận được thì vẽ lại"); continue; }
                mau.AddRange(doc); nhanh.AddRange(k.Value.Select(t => new ExNhanh(k.Key, t)));
            }
            if (mau.Count == 0) return;
            foreach (double[] p in ExNga(n, nhanh))
            {
                List<ExNhanh> qua = ExQua(n, nhanh, p); double rong = qua.Max(t => t.T.Rong), xa = BtSo("tim_cho_trong") + rong / 2; string noi = "chỗ rẽ " + n.O(p[0], p[1]);
                List<List<double[]>> canh = ExCanh(n, qua, p); List<BtDo> co0 = bien();
                // Từ chỗ rẽ và từ mọi nhánh đều nhìn thấy biển trên cửa ngay cạnh thì biển đó đã chỉ đường
                if (co0.Exists(d => !ExLaHuong(d.Ma) && TinhDoRoi.Cach(BtDiem(d), p) <= BtSo("huong_gan_cua") && ExNhin(n, d, p) && canh.TrueForAll(c => ExThay(n, new List<BtDo> { d }, c)))) continue;
                BtDo b = qua.Select(t => t.Phong).Distinct().Select(i => BtCoSan(n, i, p[0], p[1], Math.Sqrt(xa * xa + rong * rong / 4), ExLaHuong)).FirstOrDefault(d => d != null);
                if (b != null) { n.Them(BtGhi(b, noi, BtCanCu("exit_huong"))); continue; }
                // Nhánh chưa nhìn thấy biển nào thì đáng kể hơn hẳn nhánh đã thấy
                List<int> can = canh.Select(c => ExThay(n, co0, c) ? 1 : 10).ToList();
                b = ExGanHuong(n, co, nhanh, p, xa, d => canh.Select((c, k) => ExThay(n, new List<BtDo> { d }, c) ? can[k] : 0).Sum());
                if (b == null) { n.Bao.Add(noi + " ở " + n.Mb.Phong[(int)p[2]].Ten + ": không còn mảng tường trống cho biển chỉ hướng"); continue; }
                n.Them(BtGhi(b, noi + ": " + b.LyDo, BtCanCu("exit_huong")));
            }
            List<double[]> cho = bien().Select(BtDiem).ToList();
            Func<double[], BtDo> dat = p => { BtDo b = ExGanHuong(n, co, nhanh, p, BtSo("tim_cho_trong"), null); return b == null ? null : BtGhi(b, "hành lang dài: " + b.LyDo, BtCanCu("exit_cach")); };
            List<double[]> con = BtPhu(n, cho, mau, mau, max, dat); double ho = BtChiaKhe(n, cho, mau, max, dat);
            if (con.Count > 0) n.Bao.Add("có chỗ trong hành lang cách biển gần nhất quá " + SoVn.VietGon(max, 1) + " m, vd " + n.O(con[0][0], con[0][1]) + ": tự đặt thêm biển chỉ hướng");
            if (ho == double.MaxValue) n.Bao.Add("biển EXIT nằm ở các khu không có đường đi nối nhau: khoảng cách " + SoVn.VietGon(max, 1) + " m kiểm riêng trong từng khu, hai khu có thông nhau thì soát cửa");
            else if (ho > max + 1e-6) n.Bao.Add("hai biển EXIT kề nhau còn cách " + SoVn.VietGon(ho, 1) + " m, quá " + SoVn.VietGon(max, 1) + " m (" + BtCanCu("exit_cach") + ")");

            // Chỗ nào trong hành lang chưa nhìn thấy biển nào (lối ra trong hốc, chỗ rẽ không dựng được tim): thêm biển thấy được từ nhiều chỗ nhất
            Func<List<double[]>> khuat = () =>
            {
                List<BtDo> co1 = bien(); List<double[]> thay = mau.FindAll(p => co1.Exists(d => ExNhin(n, d, p))), mat = mau.Except(thay).ToList();
                return mat.FindAll(p => !thay.Exists(q => TinhDoRoi.Cach(p, q) <= 1 && !n.Mb.Vach.BiChan(p[0], p[1], q[0], q[1]))); // bước một hai bước là thấy thì thôi
            };
            for (con = khuat(); con.Count > 0; con = khuat())
            {
                KiemEsc();
                BtDo b = BtThua(con, 40).Select(p => ExGanHuong(n, co, nhanh, p, BtSo("tim_cho_trong"), null)).Where(d => d != null).Select(d => new { D = d, So = con.Count(p => ExNhin(n, d, p)), Xa = n.Ra.Min(r => n.Duong.Tu(r.P)(BtDiem(d))) }).Where(x => x.So > 0).OrderByDescending(x => x.So).ThenBy(x => x.Xa).Select(x => x.D).FirstOrDefault();
                if (b == null) { n.Bao.Add("có chỗ trong hành lang không nhìn thấy biển EXIT nào, vd " + n.O(con[0][0], con[0][1]) + " (" + n.Mb.Phong[(int)con[0][2]].Ten + "): tự đặt thêm biển chỉ hướng"); break; }
                n.Them(BtGhi(b, "chỗ không nhìn thấy biển nào: " + b.LyDo, BtCanCu("exit_huong")));
            }
        }

        static IEnumerable<double[]> ExMauNhanh(BtNen n, int i, NhanhTim t)
        {
            int so = Math.Max(1, (int)Math.Ceiling(t.Dai / 0.5));
            for (int k = 0; k <= so; k++) { double x = t.X0 + (t.X1 - t.X0) * k / so, y = t.Y0 + (t.Y1 - t.Y0) * k / so; if (n.Mb.Phong[i].Trong(x, y)) yield return new double[] { x, y, i }; }
        }

        /// Đứng ở p nhìn thấy mặt biển b: ở phía trước biển, không có tường, cửa che. Biển có sẵn không biết quay mặt đâu thì chỉ xét vật che.
        static bool ExNhin(BtNen n, BtDo b, double[] p)
        {
            double[] f = BtDiem(b);
            return (b.CoSan || (p[0] - b.Fx) * b.Nx + (p[1] - b.Fy) * b.Ny > 0.05) && !n.Mb.Vach.BiChan(p[0], p[1], f[0], f[1], LoaiVach.Tuong | LoaiVach.Cua);
        }
        /// Người đi dọc nhánh thấy một trong các biển ở gần như mọi chỗ (từ 8 phần 10 số điểm).
        static bool ExThay(BtNen n, List<BtDo> bien, List<double[]> canh) { return canh.Count(p => bien.Exists(b => ExNhin(n, b, p))) >= 0.8 * canh.Count; }

        /// Chỗ rẽ, ngã ba, ngã tư {x, y, phòng}: nơi hai nhánh tim khác phương gặp nhau, kể cả hai nhánh ở hai vùng thông nhau. Nhánh hành lang mở vào sảnh dừng ở mép sảnh
        /// nên được hụt tới nửa bề rộng nhánh kia. Hốc ngắn hơn bề rộng đường không phải nhánh.
        static List<double[]> ExNga(BtNen n, List<ExNhanh> tim)
        {
            List<double[]> kq = new List<double[]>(); List<ExNhanh> ds = tim.FindAll(t => t.T.Dai > t.T.Rong + 0.5);
            for (int a = 0; a < ds.Count; a++)
                for (int b = a + 1; b < ds.Count; b++)
                {
                    ExNhanh p = ds[a], q = ds[b]; if (!p.CatNgang(q)) continue;
                    double s = ((q.T.X0 - p.T.X0) * q.Uy - (q.T.Y0 - p.T.Y0) * q.Ux) / (p.Ux * q.Uy - p.Uy * q.Ux); double[] x = p.Tai(s);
                    x[2] = ExVung(n, p.Phong, x) >= 0 ? p.Phong : q.Phong;
                    if (ExVung(n, (int)x[2], x) < 0 || !ExTren(n, p, x, q.T.Rong / 2) || !ExTren(n, q, x, p.T.Rong / 2)) continue;
                    if (!kq.Exists(k => TinhDoRoi.Cach(k, x) < 1.5)) kq.Add(x);
                }
            return kq;
        }
        /// i nếu điểm p nằm trong phòng i, không thì -1.
        static int ExVung(BtNen n, int i, double[] p) { return n.Mb.Phong[i].Trong(p[0], p[1]) ? i : -1; }
        /// Điểm x nằm trên nhánh t hoặc trên phần kéo dài không quá du m, giữa hai chỗ không có tường.
        static bool ExTren(BtNen n, ExNhanh t, double[] x, double du) { double[] g = t.Gan(x); return TinhDoRoi.Cach(g, x) <= du + 0.3 && t.Ngang(x) < 0.5 && !n.Mb.Vach.BiChan(x[0], x[1], g[0], g[1], LoaiVach.Tuong); }
        /// Các nhánh đi qua điểm p.
        static List<ExNhanh> ExQua(BtNen n, List<ExNhanh> tim, double[] p) { return tim.FindAll(t => ExTren(n, t, p, tim.Where(o => o != t && o.CatNgang(t) && o.Ngang(p) < 0.5).Select(o => o.T.Rong / 2).DefaultIfEmpty(0).Max())); }

        /// Các ngả từ chỗ rẽ p: điểm mẫu dọc mỗi nửa nhánh, bỏ đoạn còn nằm trong chỗ giao.
        static List<List<double[]>> ExCanh(BtNen n, List<ExNhanh> qua, double[] p)
        {
            List<List<double[]>> kq = new List<List<double[]>>();
            foreach (ExNhanh t in qua)
                foreach (int dau in new int[] { 1, -1 })
                {
                    List<double[]> c = new List<double[]>(); double s0 = t.Doc(p);
                    for (double d = qua.Where(o => o != t).Select(o => o.T.Rong / 2).DefaultIfEmpty(0).Max() + 0.5; d <= t.T.Dai; d += 0.5) { double s = s0 + dau * d; if (s >= 0 && s <= t.T.Dai && ExVung(n, t.Phong, t.Tai(s)) >= 0) c.Add(t.Tai(s)); }
                    if (c.Count > 1) kq.Add(c);
                }
            return kq;
        }

        /// Hướng người ở q trên nhánh t đi tới lối ra gần nhất: {vx, vy, quãng đường, quãng đường tới lối ra gần nhất của phía ngược lại}.
        /// null = ở q phải rẽ sang nhánh khác, hoặc đang ngay ngang cửa: biển dọc nhánh t sẽ chỉ sai.
        static double[] ExDi(BtNen n, List<ExNhanh> tim, ExNhanh t, double[] q)
        {
            const double B = 0.5; // m: bước thử về mỗi phía
            List<double[]> huong = new List<double[]>(), thu = new List<double[]>();
            foreach (ExNhanh o in new ExNhanh[] { t }.Concat(tim.Where(o => o != t && o.CatNgang(t) && o.Ngang(q) <= o.T.Rong / 2 && TinhDoRoi.Cach(o.Gan(q), q) <= Math.Max(t.T.Rong, o.T.Rong) / 2 + 0.3)))
                foreach (int dau in new int[] { 1, -1 })
                {
                    double[] a = { q[0] + o.Ux * dau * B, q[1] + o.Uy * dau * B, 0 }; int i = ExVung(n, t.Phong, a); if (i < 0) i = ExVung(n, o.Phong, a); a[2] = i;
                    huong.Add(new double[] { o.Ux * dau, o.Uy * dau }); thu.Add(i < 0 || n.Mb.Vach.BiChan(q[0], q[1], a[0], a[1], LoaiVach.Tuong) ? null : a);
                }
            double[] xa = huong.Select(h => double.MaxValue).ToArray(); double gan = double.MaxValue;
            foreach (BtLoiRa r in n.Ra)
            {
                Func<double[], double> f = n.Duong.Tu(r.P); double d = f(q), giam = 0.05; int k = -1; if (d == double.MaxValue) continue;
                gan = Math.Min(gan, d);
                // So phần quãng đường giảm được: nhiều nhánh cùng rút ngắn thì nhánh giảm nhiều nhất mới là đường đi
                for (int h = 0; h < thu.Count; h++) { double g = thu[h] == null ? 0 : d - f(thu[h]); if (g > giam + 1e-6) { giam = g; k = h; } }
                if (k >= 0) xa[k] = Math.Min(xa[k], d);
            }
            int m = xa[0] <= xa[1] ? 0 : 1;
            return xa[m] == double.MaxValue || xa[m] > gan + 1e-6 ? null : new double[] { huong[m][0], huong[m][1], xa[m], xa[1 - m] };
        }

        /// Biển chỉ hướng gắn lên tường dọc nhánh, gần điểm p trên tim đường, cách không quá xa m; mũi tên luôn đúng với chỗ đặt. cham: điểm của một chỗ đặt, lấy chỗ cao điểm nhất rồi gần nhất;
        /// null = lấy chỗ gần nhất. LyDo = mũi tên chỉ đâu. Trả null = không còn chỗ tường.
        static BtDo ExGanHuong(BtNen n, BtCo co, List<ExNhanh> tim, double[] p, double xa, Func<BtDo, int> cham)
        {
            List<ExNhanh> qua = ExQua(n, tim, p); double lech = BtSo("hai_huong_lech"); BtDo tot = null; int diem = -1;
            foreach (bool neChu in new bool[] { true, false })
            {
                for (int k = 0; k <= (int)(xa / 0.1) * 2; k++)
                    foreach (ExNhanh t in qua)
                    {
                        double[] q = t.Tai(t.Doc(p) + (k + 1) / 2 * 0.1 * (k % 2 == 1 ? 1 : -1)), v = ExVung(n, t.Phong, q) < 0 ? null : ExDi(n, tim, t, q); if (v == null) continue;
                        foreach (double phia in new double[] { 1, -1 })
                        {
                            BtDo b = BtThu(n, t.Phong, q[0], q[1], -v[1] * phia, v[0] * phia, co, t.T.Rong + 1, 0, neChu); if (b == null) continue;
                            bool hai = v[3] < double.MaxValue && v[3] - v[2] <= lech + 1e-6, phai = Math.Cos(b.Goc) * v[0] + Math.Sin(b.Goc) * v[1] > 0;
                            b.Bien = hai ? "HAI" : phai ? "" : "TRAI"; b.LyDo = hai ? "hai phía xa lối ra gần như nhau (" + SoVn.VietGon(v[2], 1) + " và " + SoVn.VietGon(v[3], 1) + " m)" : "lối ra gần nhất cách " + SoVn.VietGon(v[2], 1) + " m";
                            if (cham == null) return b;
                            int d = cham(b); if (d > diem) { diem = d; tot = b; }
                        }
                    }
                if (tot != null) return tot;
            }
            return null;
        }

        // ---------- biến thể mũi tên ----------
        /// Định nghĩa block mũi tên trái ("TRAI"), hai hướng ("HAI"): lấy trong thư viện, không có thì dựng từ block DEN_EXIT_HUONG đang dùng. Chữ không lật.
        static ObjectId BtBienTheHuong(GoiSpec g, string kieu)
        {
            double tl; ObjectId goc = KL_Khoi(g.Db, g.Tr, EX_HUONG, out tl); BlockTableRecord a = (BlockTableRecord)g.Tr.GetObject(goc, OpenMode.ForRead);
            string ten = a.Name + "_" + kieu; BlockTable bt = (BlockTable)g.Tr.GetObject(g.Db.BlockTableId, OpenMode.ForRead);
            if (bt.Has(ten)) return bt[ten];
            if (a.Name == EX_HUONG) { ObjectId tv = TT_HkNap(g.Db, g.Tr, FileThuVien, ten); if (!tv.IsNull) return tv; }
            bool coChu; Extents3d h = BtHop(g.Tr, goc, null, out coChu).Value; double rong = h.MaxPoint.X - h.MinPoint.X, giua = (h.MinPoint.X + h.MaxPoint.X) / 2;
            Func<Entity, bool> laChu = e => e is DBText || e is MText, laTen = e => { if (laChu(e)) return false; Extents3d? x = HopBao(e); return x.HasValue && x.Value.MaxPoint.X - x.Value.MinPoint.X < 0.9 * rong; };
            Matrix3d lat = Matrix3d.Mirroring(new Line3d(new Point3d(giua, 0, 0), Vector3d.YAxis));
            Extents3d? ht = BtHop(g.Tr, goc, laTen, out coChu), hc = BtHop(g.Tr, goc, laChu, out coChu); Matrix3d dat = Matrix3d.Identity;
            if (kieu == "HAI" && ht.HasValue && hc.HasValue && ht.Value.MaxPoint.Y > hc.Value.MinPoint.Y && ht.Value.MinPoint.Y < hc.Value.MaxPoint.Y)
            {
                // Mũi tên nằm ngang hàng chữ: chữ vào giữa, mũi tên thu vừa chỗ trống mỗi bên
                double le = 0.03 * rong, cho = (rong - (hc.Value.MaxPoint.X - hc.Value.MinPoint.X)) / 2 - 2 * le, co = Math.Max(0.3, Math.Min(1, cho / (ht.Value.MaxPoint.X - ht.Value.MinPoint.X)));
                Point3d tam = new Point3d((ht.Value.MinPoint.X + ht.Value.MaxPoint.X) / 2, (ht.Value.MinPoint.Y + ht.Value.MaxPoint.Y) / 2, 0);
                dat = Matrix3d.Displacement(new Vector3d(h.MaxPoint.X - le - (ht.Value.MaxPoint.X - ht.Value.MinPoint.X) * co / 2 - tam.X, 0, 0)) * Matrix3d.Scaling(co, tam);
            }
            bool bo; // nét đứng của khung cũng hẹp nhưng không phải mũi tên
            if (!BtHop(g.Tr, goc, e => laTen(e) && HopBao(e).Value.MaxPoint.X - HopBao(e).Value.MinPoint.X > 0.01 * rong, out bo).HasValue)
                throw new System.Exception("block " + a.Name + " đang dùng cho " + EX_HUONG + ": không tách được mũi tên (hình là một khối liền, hoặc mũi tên dài gần hết biển) nên không dựng được biển " + (kieu == "HAI" ? "hai hướng" : "chỉ trái")
                    + ". Vẽ mũi tên thành nét riêng ngắn hơn biển, hoặc vẽ sẵn block " + ten + " trong bản vẽ");
            BlockTableRecord b = new BlockTableRecord { Name = ten, Origin = a.Origin, Units = a.Units };
            bt.UpgradeOpen(); ObjectId id = bt.Add(b); g.Tr.AddNewlyCreatedDBObject(b, true);
            foreach (ObjectId x in a)
            {
                Entity e = g.Tr.GetObject(x, OpenMode.ForRead) as Entity; if (e == null) continue;
                List<Matrix3d> ms = new List<Matrix3d>();
                if (e is AttributeDefinition) ms.Add(Matrix3d.Identity);
                else if (laChu(e))
                {
                    Extents3d c = HopBao(e).Value; double cx = (c.MinPoint.X + c.MaxPoint.X) / 2;
                    ms.Add(Matrix3d.Displacement(new Vector3d((kieu == "HAI" ? 1 : 2) * (giua - cx), 0, 0)));
                }
                else if (!laTen(e)) ms.Add(Matrix3d.Identity);
                else if (kieu == "HAI") { ms.Add(dat); ms.Add(lat * dat); }
                else ms.Add(lat);
                foreach (Matrix3d m in ms)
                {
                    Entity c = (Entity)e.Clone();
                    try { c.TransformBy(m); } catch (System.Exception) { c.Dispose(); throw; }
                    b.AppendEntity(c); g.Tr.AddNewlyCreatedDBObject(c, true);
                }
            }
            return id;
        }

        // ---------- đèn sự cố dọc đường ----------
        /// Không có thông số đèn: chỗ rẽ một đèn, dọc mỗi nhánh cách nhau không quá bước đề xuất, đầu cụt không quá nửa bước.
        static void ExSuCoBuoc(BtNen n, BtCo co, int i, List<NhanhTim> tim)
        {
            double buoc = BtSo("suco_buoc");
            List<double[]> den = n.Dat.Where(d => d.Phong == i && TT_DrLaDen(d.Ma)).Select(BtDiem).Concat(n.Mb.Tb.Where(t => t.Phong == i && TT_DrLaDen(t.Ma)).Select(t => new double[] { t.Xt, t.Yt, i })).ToList();
            Action<double, double, double, double, string> dat = (x, y, ux, uy, lyDo) =>
            {
                for (int k = 0; k <= 60; k++)
                    foreach (double phia in new double[] { 1, -1 })
                    {
                        double dich = (k + 1) / 2 * 0.1 * (k % 2 == 1 ? 1 : -1);
                        BtDo b = BtThu(n, i, x + ux * dich, y + uy * dich, -uy * phia, ux * phia, co, tim.Max(t => t.Rong) + 1, 0, k <= 30);
                        if (b == null) continue;
                        n.Them(BtGhi(b, lyDo, BtCanCu("suco_cho"))); den.Add(BtDiem(b)); return;
                    }
                n.Bao.Add(n.Mb.Phong[i].Ten + " " + n.O(x, y) + ": không còn chỗ tường cho đèn sự cố");
            };
            foreach (double[] p in ExNga(n, tim.Select(t => new ExNhanh(i, t)).ToList()))
                if (!den.Exists(d => TinhDoRoi.Cach(d, p) <= buoc / 2)) { NhanhTim t = tim.OrderByDescending(x => x.Dai).First(); dat(p[0], p[1], (t.X1 - t.X0) / t.Dai, (t.Y1 - t.Y0) / t.Dai, "chỗ rẽ"); }
            foreach (NhanhTim t in tim.Where(t => t.Dai >= 1))
            {
                double ux = (t.X1 - t.X0) / t.Dai, uy = (t.Y1 - t.Y0) / t.Dai;
                List<double> s = den.Where(d => Math.Abs((d[1] - t.Y0) * ux - (d[0] - t.X0) * uy) <= t.Rong / 2 + 0.3).Select(d => (d[0] - t.X0) * ux + (d[1] - t.Y0) * uy).Where(x => x > -2 && x < t.Dai + 2).OrderBy(x => x).ToList(), moi = new List<double>();
                if (s.Count == 0) { int so = (int)Math.Ceiling(t.Dai / buoc - 1e-6); for (int k = 0; k < so; k++) moi.Add((k + 0.5) * t.Dai / so); }
                else
                {
                    for (int k = 1; k < s.Count; k++) { int so = (int)Math.Ceiling((s[k] - s[k - 1]) / buoc - 0.05); for (int q = 1; q < so; q++) moi.Add(s[k - 1] + (s[k] - s[k - 1]) * q / so); } // dư 5 % bước vẫn nhận: đèn có khi dời tránh cửa
                    Action<double, int> cut = (tu, dau) => { double dai = dau > 0 ? t.Dai - tu : tu; int so = (int)Math.Ceiling((dai - buoc / 2) / buoc - 0.05); for (int q = 1; q <= so; q++) moi.Add(tu + dau * dai * q / (so + 0.5)); };
                    cut(s[0], -1); cut(s[s.Count - 1], 1);
                }
                foreach (double x in moi.OrderBy(v => v)) dat(t.X0 + ux * x, t.Y0 + uy * x, ux, uy, "dọc hành lang, bước " + SoVn.VietGon(buoc, 1) + " m");
            }
        }

        /// Có thông số đèn: chọn chỗ trên tường bằng lõi đề xuất của phép tính 17. Phiên độ rọi người dùng đang mở ở trang Tính toán được trả lại nguyên vẹn.
        static void ExSuCoTinh(BtNen n, BtCo co, List<int> di, Dictionary<string, object> den)
        {
            Func<string, string> chu = k => { object v = Lay(den, k); return v == null ? "" : v is string ? (string)v : SoVn.VietGon(D(v), 4); };
            LoaiDen loai = new LoaiDen { Phi = chu("phi"), Beta = chu("beta"), I0 = chu("i0"), Bang = chu("bang") }; if (chu("cao") != "") loai.Cao = chu("cao");
            List<PhongDr> cuP = PhienDoRoi.Phong.ToList(); List<LoaiDen> cuD = PhienDoRoi.Den.ToList(); List<ThamSo> cuT = PhienDoRoi.Ts; string cuV = PhienDoRoi.BanVe; List<string> cuL = PhienDoRoi.LuuY.ToList(), cuX = PhienDoRoi.LuuYDx.ToList();
            try
            {
                PhienDoRoi.Phong.Clear(); PhienDoRoi.Den.Clear(); PhienDoRoi.BanVe = ""; PhienDoRoi.Ts = PhienDoRoi.TaoMacDinh();
                if (chu("mf") != "") { ThamSo mf = PhienDoRoi.Tim(PhienDoRoi.Ts, "DR_MF"); mf.GiaTri = chu("mf"); mf.Nguon = NguonSo.Nhap; }
                List<List<BtDo>> cho = new List<List<BtDo>>(); List<PhongDr> ds = new List<PhongDr>();
                foreach (int i0 in di)
                {
                    int i = i0; PhongMp q = n.Mb.Phong[i]; LuoiDiem l = new LuoiDiem(q, PhienDoRoi.BuocLuoi(), n.Mb.Vach);
                    PhongDr p = new PhongDr { Ten = q.Ten, Tang = n.Mb.Ten, HanhLang = true, GocX = n.Mb.GocX, GocY = n.Mb.GocY, Bien = q.Bien, Lo = q.Lo, Thay = (ax, ay, bx, by) => !n.Mb.Vach.BiChan(ax, ay, bx, by) };
                    for (int k = 0; k < l.Trong.Length; k++) if (l.Trong[k]) p.Luoi.Add(new double[] { l.X(k), l.Y(k), l.Cach[k] });
                    foreach (BtDo d in n.Dat.Where(d => d.Phong == i && TT_DrLaDen(d.Ma) && !d.CoSan)) p.Den.Add(new TbDr { Ma = EX_SUCO, X = d.K.X, Y = d.K.Y });
                    foreach (TbMp t in n.Mb.Tb.Where(t => t.Phong == i && TT_DrLaDen(t.Ma))) p.Den.Add(new TbDr { Ma = EX_SUCO, X = t.Xt, Y = t.Yt });
                    foreach (BtLoiRa r in n.Ra.Where(r => r.Trong == i)) p.CuaRa.Add(r.P);
                    List<BtDo> c = new List<BtDo>();
                    foreach (double[] e in BtVien(n, i))
                        for (double s = 0.25, dai = TinhDoRoi.Cach(e, new double[] { e[2], e[3] }); s < dai; s += 0.5)
                        {
                            double[] v = BtTaiVien(n, i, (int)e[4], e[5] + s); BtDo b = BtThu(n, i, v[0] + v[2] * 0.3, v[1] + v[3] * 0.3, v[2], v[3], co, 0.9, 0, true);
                            if (b != null) c.Add(b);
                        }
                    p.ViTri = c.Select(b => new double[] { b.K.X, b.K.Y }).ToList(); cho.Add(c); ds.Add(p);
                }
                PhienDoRoi.DatQuet("", ds, new List<LoaiDen> { loai });
                List<string> loi = PhienDoRoi.DeXuat(); if (loi.Count > 0) throw new System.Exception("\"den\": " + string.Join(" ", loi.ToArray()));
                for (int k = 0; k < ds.Count; k++)
                {
                    foreach (double[] v in ds[k].DeXuat)
                    {
                        BtDo b = cho[k].Find(x => x.K.X == v[0] && x.K.Y == v[1]);
                        if (n.Chan.Exists(c => BtCham(c, b.K, 0.02))) { n.Bao.Add(ds[k].Ten + " " + n.O(b.X, b.Y) + ": đèn sự cố đề xuất đè thiết bị khác, tự đặt"); continue; }
                        n.Them(BtGhi(b, "theo độ rọi", BtCanCu("suco_do_roi")));
                    }
                    if (ds[k].DeXuatLoi != "") n.Bao.Add(ds[k].Ten + ": thêm đèn vẫn chưa đủ độ rọi (" + ds[k].DeXuatLoi + ")");
                }
                n.Bao.Add("đèn sự cố trong hành lang đặt theo độ rọi với thông số đèn đã khai; thuyết minh đầy đủ: phép tính 17");
            }
            finally
            {
                PhienDoRoi.Phong.Clear(); PhienDoRoi.Phong.AddRange(cuP); PhienDoRoi.Den.Clear(); PhienDoRoi.Den.AddRange(cuD); PhienDoRoi.Ts = cuT; PhienDoRoi.BanVe = cuV;
                PhienDoRoi.LuuY.Clear(); PhienDoRoi.LuuY.AddRange(cuL); PhienDoRoi.LuuYDx.Clear(); PhienDoRoi.LuuYDx.AddRange(cuX);
            }
        }
    }
}
