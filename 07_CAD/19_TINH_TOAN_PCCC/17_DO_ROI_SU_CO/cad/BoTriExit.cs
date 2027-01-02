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
                    ExHuong(n, coH, di, max);
                    if (den == null) { foreach (int i in di) ExSuCoBuoc(n, coS, i); if (di.Count > 0) n.Bao.Add("đèn sự cố trong hành lang rải theo bước " + SoVn.VietGon(BtSo("suco_buoc"), 1) + " m (đề xuất), chưa tính độ rọi: có thông số đèn thì gọi kèm \"den\" (" + BtCanCu("suco_do_roi") + ")"); }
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
                else if (c.A >= 0 && c.B >= 0 && !n.VachDon.Contains(c) && !BtLaThang(mb.Phong[c.A]) && !BtLaThang(mb.Phong[c.B])) mb.Cua.Add(c);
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
            BtDo e = BtCoSan(n, i, x, y, lech == 0 ? c.Rong / 2 + 0.5 : BtSo("loi_ra_bat"), m => ExLaBien(m) && !ExLaHuong(m)), moi = BtTrenCua(n, i, c, coE); if (lech != 0) moi = BtGan(i, moi.Fx + c.Ux * lech, moi.Fy + c.Uy * lech, moi.Nx, moi.Ny, coE);
            if (e != null) { if (Math.Abs(e.X - moi.X) + Math.Abs(e.Y - moi.Y) < 0.05) { e.Fx = moi.Fx; e.Fy = moi.Fy; } e.Nx = moi.Nx; e.Ny = moi.Ny; } // biển có sẵn quay mặt vào phòng như biển máy đặt: gọi lại thì tầm nhìn tính ra y như lần đầu
            else
            {
                e = moi;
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
                // Ô rộng hơn cửa (mặt kính có một cánh cửa): tìm quanh một cửa ở đúng chỗ đã khai, không phải quanh cả ô
                CuaMp c = r.Lech == 0 && r.C.Rong <= BtSo("tim_cho_trong") ? r.C : new CuaMp { Loai = r.C.Loai, X = r.P[0], Y = r.P[1], Ux = r.C.Ux, Uy = r.C.Uy, Rong = BtSo("loi_ra_bat"), A = r.C.A, B = r.C.B };
                string lyDo = "cạnh lối ra " + n.O(c.X, c.Y); BtDo san = BtCoSan(n, r.Trong, c.X, c.Y, c.Rong / 2 + BtSo("tim_cho_trong") + 0.5, m => m.Equals(EX_SODO, StringComparison.OrdinalIgnoreCase));
                List<BtDo> b = san != null ? new List<BtDo> { san } : BtCanhCua(n, r.Trong, c, BtSo("so_do_cach_cua"), 0, co);
                if (b == null) n.Bao.Add(lyDo + ": không còn chỗ tường cho sơ đồ chỉ dẫn"); else n.Them(BtGhi(b[0], lyDo, BtCanCu("so_do")));
            }
        }

        // ---------- chỉ hướng ----------
        /// Một chỗ gắn được biển chỉ hướng trên tường hành lang, mũi tên (D.Bien) đã đúng với chỗ đó. P: chỗ người đứng trước biển; Xa: từ đó tới lối ra gần nhất; Mui: chiều mũi tên, biển hai hướng có hai;
        /// Mui null: biển có sẵn không đọc được mũi tên. He: dưới 1 khi biển đè chữ; Thay: số thứ tự các điểm mẫu được biển này chỉ đúng đường.
        class ExCho { public BtDo D; public double[] P; public double Xa, He; public List<double[]> Mui; public List<KeyValuePair<int, double>> Thay; }

        /// Chỗ người đứng trong hành lang phải thấy biển EXIT ở cửa, hoặc biển chỉ hướng mà đi theo thì tới lối ra. Chọn dần chỗ gắn được nhiều chỗ đứng nhìn thấy nhất; không chỗ nào chắc thì không đặt, chỉ cảnh báo.
        static void ExHuong(BtNen n, BtCo co, List<int> di, double max)
        {
            List<Func<double[], double>> ra = n.Ra.Select(r => n.Duong.Tho(r.P)).ToList(); Func<double[], double> xa = p => ra.Min(f => f(p));
            List<double[]> mau = new List<double[]>();
            foreach (int i in di)
            {
                List<double[]> m = n.Duong.Mau(i), cut = m.FindAll(p => xa(p) == double.MaxValue);
                if (cut.Count > 8 || cut.Count > 0 && cut.Count == m.Count) n.Bao.Add(n.Mb.Phong[i].Ten + " (" + n.O(cut[0][0], cut[0][1]) + "): không thấy đường đi tới lối ra nào đã khai, chưa đặt biển chỉ hướng. Thiếu lối ra thì thêm vào loi_ra, cửa chưa nhận được thì vẽ lại");
                mau.AddRange(m.Except(cut));
            }
            if (mau.Count == 0) return;
            n.Duong.BaoXuyen(n.Ra.Select(r => r.P).ToList(), mau);
            // Biển trong phòng không nhìn thấy từ hành lang nên không tính
            List<BtDo> bien = n.Dat.Where(d => ExLaBien(d.Ma) && di.Contains(d.Phong)).ToList(); List<string> sai = new List<string>(), mo = new List<string>(), la = new List<string>();
            // Tường đâm vào giữa ô cửa: biển nằm ngay đầu tường, không chắc ai thấy
            List<BtDo> che = bien.FindAll(d => n.Duong.Chan(d.Fx + d.Nx * 0.1 - d.Ny * 0.15, d.Fy + d.Ny * 0.1 + d.Nx * 0.15, d.Fx + d.Nx * 0.1 + d.Ny * 0.15, d.Fy + d.Ny * 0.1 - d.Nx * 0.15, false));
            if (che.Count > 0) n.Bao.Add("có tường đâm vào giữa ô cửa lối ra, không tính là nhìn thấy biển EXIT ở đó, soát lại chỗ cửa trên bản vẽ: " + string.Join(", ", che.Select(d => n.O(d.X, d.Y))));
            bool[] thay = mau.Select(p => bien.Exists(d => !che.Contains(d) && ExNhin(n, d, p, max) > 0)).ToArray();
            foreach (ExCho c in ExCoSan(n, co, di))
            {
                if (c.Mui == null) mo.Add(n.O(c.D.X, c.D.Y)); else if (!c.Mui.TrueForAll(u => ExMui(n, di, c.P, u, ra) < double.MaxValue)) { sai.Add(n.O(c.D.X, c.D.Y)); continue; }
                n.Them(BtGhi(c.D, "biển chỉ hướng có sẵn", BtCanCu("exit_huong"))); bien.Add(c.D);
                for (int k = 0; k < mau.Count; k++) thay[k] = thay[k] || ExNhin(n, c.D, mau[k], max) > 0 && (c.Mui == null || ExDungDuong(n, di, xa, c, mau[k]));
            }
            // EXIT có sẵn mà không ở lối ra nào đã khai: người ta chạy về đó thì không có lối ra
            foreach (TbMp t in n.Mb.Tb.Where(t => ExLaBien(t.Ma) && !ExLaHuong(t.Ma) && di.Contains(t.Phong) && !n.Dat.Exists(d => d.CoSan && d.X == t.X && d.Y == t.Y) && !n.Ra.Exists(r => TinhDoRoi.Cach(r.P, new double[] { t.X, t.Y }) <= BtSo("tim_cho_trong")))) la.Add(n.O(t.X, t.Y));
            if (sai.Count > 0) n.Bao.Add("biển chỉ hướng có sẵn mà đi theo mũi tên không gần thêm lối ra nào đã khai, không tính các biển này: " + string.Join(", ", sai) + ". Xoá hoặc đổi hướng biển, hoặc khai thiếu lối ra");
            if (mo.Count > 0) n.Bao.Add("biển chỉ hướng có sẵn không đọc được mũi tên, đang coi là chỉ đúng, tự soát: " + string.Join(", ", mo));
            if (la.Count > 0) n.Bao.Add("biển EXIT có sẵn không nằm ở lối ra nào đã khai, không tính các biển này: " + string.Join(", ", la) + ". Đúng là lối ra thì thêm vào loi_ra, không thì xoá biển");

            List<ExCho> cho = ExChoGan(n, co, di, xa, ra);
            // Bước một hai bước là thấy thì thôi. Chỗ thấy phải cách tường 0,45 m: dải vài cm sát tường mới nhìn được biển thì coi như không thấy
            Func<List<int>> khuat = () =>
            {
                List<double[]> da = mau.Where((p, k) => thay[k] && p[3] >= 0.45).ToList();
                return Enumerable.Range(0, mau.Count).Where(k => !thay[k] && !da.Exists(q => TinhDoRoi.Cach(mau[k], q) <= 1.25 && !n.Duong.Chan(mau[k][0], mau[k][1], q[0], q[1], true))).ToList();
            };
            List<int> con = khuat();
            if (con.Count > 0)
                foreach (ExCho c in cho)
                {
                    KiemEsc(); c.Thay = new List<KeyValuePair<int, double>>();
                    for (int k = 0; k < mau.Count; k++) { double v = thay[k] ? 0 : ExNhin(n, c.D, mau[k], max); if (v > 0 && ExDungDuong(n, di, xa, c, mau[k])) c.Thay.Add(new KeyValuePair<int, double>(k, v)); }
                }
            for (; con.Count > 0; con = khuat())
            {
                KiemEsc(); HashSet<int> can = new HashSet<int>(con); cho.RemoveAll(c => n.Chan.Exists(k => BtCham(c.D.K, k, 0.02)));
                var diem = cho.Select(c => new { C = c, Diem = c.He * c.Thay.Where(t => can.Contains(t.Key)).Sum(t => t.Value) }).Where(x => x.Diem > 0).ToList(); if (diem.Count == 0) break;
                double tot = diem.Max(x => x.Diem); ExCho b = diem.Where(x => x.Diem >= 0.9 * tot).OrderBy(x => x.C.Xa).First().C; // ngang nhau thì gần chỗ rẽ, gần lối ra hơn
                n.Them(BtGhi(b.D, "chỗ không nhìn thấy lối ra: " + b.D.LyDo, BtCanCu("exit_huong"))); bien.Add(b.D); foreach (KeyValuePair<int, double> t in b.Thay) thay[t.Key] = true;
            }
            if (con.Count > 0)
            {
                List<double[]> noi = new List<double[]>(); foreach (int k in con) if (!noi.Exists(q => TinhDoRoi.Cach(q, mau[k]) <= 5)) noi.Add(mau[k]);
                n.Bao.Add("có chỗ trong hành lang không nhìn thấy biển EXIT nào chỉ đúng đường, tự đặt thêm biển chỉ hướng: " + string.Join(", ", noi.Select(q => n.O(q[0], q[1]) + " (" + n.Mb.Phong[(int)q[2]].Ten + ")")));
            }

            Func<double[], BtDo> dat = p =>
            {
                ExCho b = cho.Where(c => TinhDoRoi.Cach(c.P, p) <= BtSo("tim_cho_trong") && !n.Chan.Exists(k => BtCham(c.D.K, k, 0.02))).OrderByDescending(c => c.He).ThenBy(c => Math.Round(TinhDoRoi.Cach(c.P, p), 1)).ThenBy(c => c.Xa).FirstOrDefault();
                return b == null ? null : BtGhi(b.D, "hành lang dài: " + b.D.LyDo, BtCanCu("exit_cach"));
            };
            double ho = BtChiaKhe(n, bien.Select(BtDiem).ToList(), cho.Select(c => c.P).ToList(), max, dat);
            if (ho == double.MaxValue) n.Bao.Add("biển EXIT nằm ở các khu không có đường đi nối nhau: khoảng cách " + SoVn.VietGon(max, 1) + " m kiểm riêng trong từng khu, hai khu có thông nhau thì soát cửa");
            else if (ho > max + 1e-6) n.Bao.Add("hai biển EXIT kề nhau còn cách " + SoVn.VietGon(ho, 1) + " m, quá " + SoVn.VietGon(max, 1) + " m (" + BtCanCu("exit_cach") + ")");
        }

        /// Mọi chỗ gắn được biển chỉ hướng trên tường các hành lang mà mũi tên chắc đúng.
        static List<ExCho> ExChoGan(BtNen n, BtCo co, List<int> di, Func<double[], double> xa, List<Func<double[], double>> ra)
        {
            List<ExCho> kq = new List<ExCho>(); double lech = BtSo("hai_huong_lech");
            foreach (int i in di)
                foreach (double[] e in BtVien(n, i))
                    for (double s = 0.125, dai = TinhDoRoi.Cach(e, new double[] { e[2], e[3] }); s < dai; s += 0.25)
                    {
                        KiemEsc();
                        double[] v = BtTaiVien(n, i, (int)e[4], e[5] + s), p = { v[0] + v[2] * 0.6, v[1] + v[3] * 0.6, i }; // đứng cách ranh 0,6 m: qua khỏi cột, gờ tường
                        double gan = xa(p); if (gan == double.MaxValue) continue;
                        double[][] mui = { new double[] { -v[3], v[2] }, new double[] { v[3], -v[2] } }; double[] hai = mui.Select(u => ExMui(n, di, p, u, ra)).ToArray();
                        int m = hai[0] <= hai[1] ? 0 : 1; if (hai[m] > gan + 1e-6) continue; // chưa chắc, hoặc ở đây phải rẽ vuông góc với tường
                        BtDo t = BtThu(n, i, p[0], p[1], v[2], v[3], co, 0.9, 0, true); double he = 1; if (t == null) { t = BtThu(n, i, p[0], p[1], v[2], v[3], co, 0.9, 0, false); he = 0.5; }
                        if (t == null) continue;
                        bool doi = hai[1 - m] < double.MaxValue && hai[1 - m] - hai[m] <= lech + 1e-6, phai = Math.Cos(t.Goc) * mui[m][0] + Math.Sin(t.Goc) * mui[m][1] > 0;
                        t.Bien = doi ? "HAI" : phai ? "" : "TRAI";
                        t.LyDo = doi ? "hai phía xa lối ra gần như nhau (" + SoVn.VietGon(BtDuong.Met(hai[m]), 1) + " và " + SoVn.VietGon(BtDuong.Met(hai[1 - m]), 1) + " m)" : "lối ra gần nhất cách " + SoVn.VietGon(BtDuong.Met(hai[m]), 1) + " m";
                        ExCho c = new ExCho { D = t, P = ExChan(t), Xa = gan, He = he, Mui = doi ? mui.ToList() : new List<double[]> { mui[m] } };
                        if (c.Mui.TrueForAll(u => ExMui(n, di, c.P, u, ra) < double.MaxValue)) kq.Add(c); // xét lại ở chân biển thật: gọi lại đọc biển này lên phải ra cùng kết luận
                    }
            return kq;
        }

        static double[] ExChan(BtDo b) { return new double[] { b.Fx + b.Nx * 0.6, b.Fy + b.Ny * 0.6, b.Phong }; }

        /// Quãng đường từ p tới lối ra gần nhất mà đi 1 m, 2 m theo chiều u đều gần nó hẳn lên; không có thì double.MaxValue: mũi tên chỉ về phía đó là sai.
        static double ExMui(BtNen n, List<int> di, double[] p, double[] u, List<Func<double[], double>> ra)
        {
            double[] a = ExBuoc(n, di, p, u, 1), b = a == null ? null : ExBuoc(n, di, p, u, 2); if (b == null) return double.MaxValue;
            return ra.Select(f => { double d = f(p); return d - f(a) >= 0.6 && d - f(b) >= 1 ? d : double.MaxValue; }).Min();
        }

        /// Biển chỉ hướng đang có trong hành lang: hướng mặt theo tường sau lưng, mũi tên theo tên block và góc xoay.
        static List<ExCho> ExCoSan(BtNen n, BtCo co, List<int> di)
        {
            List<ExCho> kq = new List<ExCho>(); List<TbMp> ds = n.Mb.Tb.FindAll(t => ExLaHuong(t.Ma) && ExLaBien(t.Ma) && di.Contains(t.Phong)); if (ds.Count == 0) return kq;
            List<BlockReference> br = Loc(n.G, null, n.Mb.H).OfType<BlockReference>().Where(b => TenBlock(b, n.G.Tr).StartsWith(EX_HUONG, StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (TbMp t in ds)
            {
                BtDo d = BtTuTb(t); double[] w = n.Wcs(t.X, t.Y); BlockReference b = br.Find(x => Math.Abs(x.Position.X - w[0]) + Math.Abs(x.Position.Y - w[1]) < 0.002 / n.Mb.M); ExCho c = new ExCho { D = d }; kq.Add(c); if (b == null) continue;
                double ux = Math.Cos(b.Rotation), uy = Math.Sin(b.Rotation); string ten = TenBlock(b, n.G.Tr).ToUpperInvariant(); bool hai = ten == EX_HUONG + "_HAI", trai = ten == EX_HUONG + "_TRAI"; if (!hai && !trai && ten != EX_HUONG) continue;
                double gan = double.MaxValue; BtDo m = null; // phía có mặt tường gần hơn là lưng
                foreach (double s in new double[] { 1, -1 })
                {
                    double nx = -uy * s, ny = ux * s, xa = BtMat(n, t.X + nx * 0.3, t.Y + ny * 0.3, nx, ny, 0.9); if (double.IsNaN(xa)) continue;
                    BtDo e = BtGan(t.Phong, t.X + nx * (0.3 - xa), t.Y + ny * (0.3 - xa), nx, ny, co); double l = Math.Abs(e.X - t.X) + Math.Abs(e.Y - t.Y);
                    if (Math.Abs(xa - 0.3) < 0.5 && l < gan) { gan = l; m = e; }
                }
                if (m == null) continue;
                // BtGan đặt đúng chân tường; biển treo lệch dọc tường thì chỉ lấy phương, chỗ đặt theo bản vẽ
                double doc = (t.X - m.X) * ux + (t.Y - m.Y) * uy; d.Fx = m.Fx + ux * doc; d.Fy = m.Fy + uy * doc; d.Nx = m.Nx; d.Ny = m.Ny; c.P = ExChan(d);
                double k = (trai ? -1 : 1) * Math.Sign(b.ScaleFactors.X); c.Mui = new List<double[]> { new double[] { ux * k, uy * k } }; if (hai) c.Mui.Add(new double[] { -ux * k, -uy * k });
            }
            return kq;
        }

        /// Từ p đi thẳng s m theo chiều u; null = vướng tường hoặc ra khỏi hành lang, sảnh.
        static double[] ExBuoc(BtNen n, List<int> di, double[] p, double[] u, double s)
        {
            double x = p[0] + u[0] * s, y = p[1] + u[1] * s; int i = n.Duong.PhongTai(x, y);
            return !di.Contains(i) || n.Duong.Chan(p[0], p[1], x, y, false) ? null : new double[] { x, y, i };
        }

        /// Đứng ở p nhìn thấy mặt biển b: trong max m, phía trước biển, không quá xiên, không có tường, vách một nét, kính, cửa che (nhìn qua kính thì vẫn không đi tới được). 0 = không; nhìn rõ 1, nhìn xiên 0,7. Biển có sẵn không tựa tường, không biết quay mặt đâu thì chỉ xét vật che.
        static double ExNhin(BtNen n, BtDo b, double[] p, double max)
        {
            double[] f = BtDiem(b); double l = TinhDoRoi.Cach(f, p), sin = b.Nx == 0 && b.Ny == 0 ? 1 : ((p[0] - b.Fx) * b.Nx + (p[1] - b.Fy) * b.Ny - 0.06) / Math.Max(l, 0.3); // mặt biển nhô khỏi tường 6 cm
            return l > max || sin < Math.Sin(BtSo("exit_goc_nhin") * Math.PI / 180) || n.Duong.Chan(p[0], p[1], f[0], f[1], true) ? 0 : sin >= 0.34 ? 1 : 0.7;
        }

        /// Người đứng ở p làm theo biển c thì tới lối ra. Mũi tên trỏ ngược về phía người đứng thì từ p đi về phía đó phải gần lối ra lên, không thì biển đưa họ qua lối ra rồi vào đầu cụt.
        static bool ExDungDuong(BtNen n, List<int> di, Func<double[], double> xa, ExCho c, double[] p)
        {
            double l = TinhDoRoi.Cach(c.P, p); if (l < 1) return true;
            foreach (double[] u in c.Mui)
            {
                if (((c.P[0] - p[0]) * u[0] + (c.P[1] - p[1]) * u[1]) / l > -0.5) continue;
                double[] b = ExBuoc(n, di, p, u, 1); if (b == null || xa(b) > xa(p) - 0.3) return false;
            }
            return true;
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
        static void ExSuCoBuoc(BtNen n, BtCo co, int i)
        {
            double buoc = BtSo("suco_buoc"); List<double[]> het = new List<double[]>(); List<NhanhTim> tim = TimDuong.Tim(n.Mb.Phong[i].Bien, n.Mb.Phong[i].Lo);
            if (tim.Count == 0) { n.Bao.Add(n.Mb.Phong[i].Ten + ": không dựng được tim đường (hành lang cong, sảnh không đều), tự đặt đèn sự cố"); return; }
            List<double[]> den = n.Dat.Where(d => d.Phong == i && TT_DrLaDen(d.Ma)).Select(d => new double[] { d.X, d.Y }).Concat(n.Mb.Tb.Where(t => t.Phong == i && TT_DrLaDen(t.Ma)).Select(t => new double[] { t.X, t.Y })).ToList(); // đo ở điểm chèn: gọi lại thì đèn đã đặt ra đúng số cũ
            Action<double, double, double, double, string> dat = (x, y, ux, uy, lyDo) =>
            {
                KiemEsc(); double[] p = { x, y }; if (het.Exists(q => TinhDoRoi.Cach(p, q) < 1)) return;
                for (int k = 0; k <= 60; k++)
                    foreach (double phia in new double[] { 1, -1 })
                    {
                        double dich = (k + 1) / 2 * 0.1 * (k % 2 == 1 ? 1 : -1);
                        BtDo b = BtThu(n, i, x + ux * dich, y + uy * dich, -uy * phia, ux * phia, co, tim.Max(t => t.Rong) + 1, 0, k <= 30);
                        if (b == null || den.Exists(d => TinhDoRoi.Cach(d, new double[] { b.X, b.Y }) < 1)) continue;
                        n.Them(BtGhi(b, lyDo, BtCanCu("suco_cho"))); den.Add(new double[] { b.X, b.Y }); return;
                    }
                het.Add(p); n.Bao.Add(n.Mb.Phong[i].Ten + " " + n.O(x, y) + ": không còn chỗ tường cho đèn sự cố");
            };
            // Lặp tới khi không thêm đèn nào: đèn dời tránh cửa, đèn của nhánh khác làm khe đổi; dừng giữa chừng thì gọi lại sẽ vẽ thêm
            for (int truoc = -1; truoc != den.Count;)
            {
                truoc = den.Count;
                foreach (double[] p in ExGiao(tim).Where(p => n.Mb.Phong[i].Trong(p[0], p[1])))
                    if (!den.Exists(d => TinhDoRoi.Cach(d, p) <= buoc / 2 + 1e-3)) { NhanhTim t = tim.OrderByDescending(x => x.Dai).First(); dat(p[0], p[1], (t.X1 - t.X0) / t.Dai, (t.Y1 - t.Y0) / t.Dai, "chỗ rẽ"); }
                foreach (NhanhTim t in tim.Where(t => t.Dai >= 1))
                {
                    double ux = (t.X1 - t.X0) / t.Dai, uy = (t.Y1 - t.Y0) / t.Dai;
                    List<double> s = den.Where(d => Math.Abs((d[1] - t.Y0) * ux - (d[0] - t.X0) * uy) <= t.Rong / 2 + 0.33).Select(d => (d[0] - t.X0) * ux + (d[1] - t.Y0) * uy).Where(x => x > -2 && x < t.Dai + 2).OrderBy(x => x).ToList(), moi = new List<double>();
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
        }

        /// Chỗ rẽ trong một hành lang: nơi hai nhánh tim khác phương gặp nhau. Hốc ngắn hơn bề rộng đường không phải nhánh.
        static List<double[]> ExGiao(List<NhanhTim> tim)
        {
            List<double[]> kq = new List<double[]>(); List<NhanhTim> ds = tim.FindAll(t => t.Dai > t.Rong + 0.5);
            for (int i = 0; i < ds.Count; i++)
                for (int j = i + 1; j < ds.Count; j++)
                {
                    NhanhTim a = ds[i], b = ds[j]; double ax = (a.X1 - a.X0) / a.Dai, ay = (a.Y1 - a.Y0) / a.Dai, bx = (b.X1 - b.X0) / b.Dai, by = (b.Y1 - b.Y0) / b.Dai, sin = ax * by - ay * bx; if (Math.Abs(sin) < 0.3) continue;
                    double dx = b.X0 - a.X0, dy = b.Y0 - a.Y0, s = (dx * by - dy * bx) / sin, t = (dx * ay - dy * ax) / sin, ra = b.Rong / 2 + 0.3, rb = a.Rong / 2 + 0.3; double[] x = { a.X0 + ax * s, a.Y0 + ay * s };
                    if (s >= -ra && s <= a.Dai + ra && t >= -rb && t <= b.Dai + rb && !kq.Exists(k => TinhDoRoi.Cach(k, x) < 1.5)) kq.Add(x);
                }
            return kq;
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
