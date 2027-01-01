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

        /// hop, loi_ra; moi_phong, so_do; den:{phi, beta | i0, beta | bang, cao, mf}. Không có loi_ra: chỉ trả danh sách lối ra, không vẽ.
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
            foreach (BtLoiRa r in n.Ra) ExMotCua(n, r.Trong, r.C, coE, coS, r.Noi);
            for (int i = 0; i < mb.Phong.Count; i++)
            {
                PhongMp p = mb.Phong[i]; if (p.LyDoBo != "" || BtLoiDi(p) || BtLaThang(p)) continue;
                List<CuaMp> ra = mb.Cua.FindAll(c => c.Loai == LoaiVach.Cua && TT_DrLoiRa(mb, c, i));
                if (ra.Count < 2 && !moiPhong) continue;
                foreach (CuaMp c in ra.Where(c => n.Mb.Cua.Contains(c))) ExMotCua(n, i, c, coE, coS, "cửa " + p.Ten + (ra.Count > 1 ? " (phòng " + ra.Count + " lối ra)" : ""));
            }
        }

        static void ExMotCua(BtNen n, int i, CuaMp c, BtCo coE, BtCo coS, string lyDo)
        {
            BtDo e = BtCoSan(n, i, c.X, c.Y, c.Rong / 2 + 0.5, m => ExLaBien(m) && !ExLaHuong(m));
            if (e == null)
            {
                e = BtTrenCua(n, i, c, coE);
                if (n.Chan.Exists(k => BtCham(k, e.K, 0))) n.Bao.Add("biển EXIT ở cửa " + n.O(c.X, c.Y) + " đè thiết bị có sẵn: dời thiết bị đó");
            }
            n.Them(BtGhi(e, lyDo, BtCanCu("exit_cua")));
            BtDo s = BtCoSan(n, i, c.X, c.Y, c.Rong / 2 + 1.5, TT_DrLaDen);
            if (s == null)
            {
                // Sát cạnh biển, vẫn trên đầu cửa; hết chỗ thì ra mảng tường cạnh cửa
                double sg = c.A == i ? 1 : -1, nx = -c.Uy * sg, ny = c.Ux * sg, xa = (c.Ux < -1e-6 || c.Ux < 1e-6 && c.Uy < 0 ? -1 : 1) * (coE.A + coS.A + BT_HO);
                foreach (double d in new double[] { xa, -xa })
                {
                    double a = Math.Abs(e.Nx) + Math.Abs(e.Ny) > 0 ? 0 : (e.Fx - c.X) * c.Ux + (e.Fy - c.Y) * c.Uy; BtDo m = BtTrenCua(n, i, c, coS);
                    double dx = c.Ux * (d + a), dy = c.Uy * (d + a); m = BtGan(i, m.Fx + dx, m.Fy + dy, nx, ny, coS);
                    bool lot = new double[] { -1, 1 }.All(k => n.Mb.Phong[i].Trong(m.Fx + c.Ux * k * coS.A + nx * coS.B, m.Fy + c.Uy * k * coS.A + ny * coS.B) && !n.Mb.Vach.TrongTuong(m.Fx + c.Ux * k * coS.A + nx * 0.03, m.Fy + c.Uy * k * coS.A + ny * 0.03, LoaiVach.Tuong));
                    if (lot && !n.Chan.Exists(k => BtCham(k, m.K, 0.02)) && !n.Chu.Exists(k => BtCham(k, m.K, 0.02))) { s = m; break; }
                }
                if (s == null) { List<BtDo> b = BtCanhCua(n, i, c, coS.A, 0, coS); if (b != null) s = b[0]; }
            }
            if (s == null) n.Bao.Add("cửa " + n.O(c.X, c.Y) + ": không còn chỗ cho đèn sự cố cạnh biển EXIT"); else n.Them(BtGhi(s, "cạnh EXIT " + lyDo, BtCanCu("suco_cho")));
        }

        static void ExSoDo(BtNen n, BtCo co)
        {
            foreach (BtLoiRa r in n.Ra)
            {
                string lyDo = "cạnh lối ra " + n.O(r.C.X, r.C.Y); BtDo san = BtCoSan(n, r.Trong, r.C.X, r.C.Y, r.C.Rong / 2 + BtSo("tim_cho_trong") + 0.5, m => m.Equals(EX_SODO, StringComparison.OrdinalIgnoreCase));
                List<BtDo> b = san != null ? new List<BtDo> { san } : BtCanhCua(n, r.Trong, r.C, BtSo("so_do_cach_cua"), 0, co);
                if (b == null) n.Bao.Add(lyDo + ": không còn chỗ tường cho sơ đồ chỉ dẫn"); else n.Them(BtGhi(b[0], lyDo, BtCanCu("so_do")));
            }
        }

        // ---------- chỉ hướng ----------
        static void ExHuong(BtNen n, BtCo co, Dictionary<int, List<NhanhTim>> tim, double max)
        {
            // Biển trong phòng không nhìn thấy từ hành lang nên không tính vào khoảng cách dọc hành lang
            List<double[]> bien = n.Dat.Where(d => ExLaBien(d.Ma) && tim.ContainsKey(d.Phong)).Select(BtDiem).ToList();
            foreach (TbMp t in n.Mb.Tb.Where(t => ExLaBien(t.Ma) && tim.ContainsKey(t.Phong))) if (!bien.Exists(p => p[0] == t.Xt && p[1] == t.Yt)) bien.Add(new double[] { t.Xt, t.Yt, t.Phong });
            double gan = BtSo("huong_gan_cua"); List<double[]> mau = new List<double[]>();
            foreach (KeyValuePair<int, List<NhanhTim>> k in tim)
            {
                int i = k.Key; List<double[]> doc = k.Value.SelectMany(t => ExMauNhanh(n, i, t)).ToList(); if (doc.Count == 0) continue;
                if (n.Ra.TrueForAll(r => n.Duong.Tu(r.P)(doc[0]) == double.MaxValue)) { n.Bao.Add(n.Mb.Phong[i].Ten + " (" + n.O(doc[0][0], doc[0][1]) + "): không thấy đường đi tới lối ra nào đã khai, chưa đặt biển chỉ hướng. Thiếu lối ra thì thêm vào loi_ra, cửa chưa nhận được thì vẽ lại"); continue; }
                mau.AddRange(doc);
                List<double[]> nga = ExNga(k.Value, i);
                foreach (double[] p in nga)
                {
                    // Từ chỗ rẽ nhìn thấy ngay biển trên cửa thì biển đó đã chỉ đường
                    if (n.Dat.Exists(d => d.Ma.Equals(EX_CUA, StringComparison.OrdinalIgnoreCase) && d.Phong == i && TinhDoRoi.Cach(BtDiem(d), p) <= gan && !n.Mb.Vach.BiChan(p[0], p[1], BtDiem(d)[0], BtDiem(d)[1], LoaiVach.Tuong))) continue;
                    BtDo san = BtCoSan(n, i, p[0], p[1], BtSo("tim_cho_trong") + k.Value.Max(t => t.Rong) / 2, ExLaHuong);
                    if (san != null) { n.Them(BtGhi(san, "chỗ rẽ " + n.O(p[0], p[1]), BtCanCu("exit_huong"))); continue; }
                    BtDo b = ExGanHuong(n, co, k.Value, p);
                    if (b == null) { n.Bao.Add("chỗ rẽ " + n.O(p[0], p[1]) + " ở " + n.Mb.Phong[i].Ten + ": không còn mảng tường trống cho biển chỉ hướng"); continue; }
                    n.Them(BtGhi(b, "chỗ rẽ " + n.O(p[0], p[1]) + ": " + b.LyDo, BtCanCu("exit_huong"))); bien.Add(BtDiem(b));
                }
            }
            if (mau.Count == 0) return;
            Func<double[], BtDo> dat = p => { BtDo b = ExGanHuong(n, co, tim[(int)p[2]], p); return b == null ? null : BtGhi(b, "hành lang dài: " + b.LyDo, BtCanCu("exit_cach")); };
            List<double[]> con = BtPhu(n, bien, mau, mau, max, dat); double ho = BtChiaKhe(n, bien, mau, max, dat);
            if (con.Count > 0) n.Bao.Add("có chỗ trong hành lang cách biển gần nhất quá " + SoVn.VietGon(max, 1) + " m, vd " + n.O(con[0][0], con[0][1]) + ": tự đặt thêm biển chỉ hướng");
            if (ho == double.MaxValue) n.Bao.Add("có biển EXIT không tìm được đường đi tới biển khác: chưa kiểm được khoảng cách " + SoVn.VietGon(max, 1) + " m");
            else if (ho > max + 1e-6) n.Bao.Add("hai biển EXIT kề nhau còn cách " + SoVn.VietGon(ho, 1) + " m, quá " + SoVn.VietGon(max, 1) + " m (" + BtCanCu("exit_cach") + ")");
        }

        static IEnumerable<double[]> ExMauNhanh(BtNen n, int i, NhanhTim t)
        {
            int so = Math.Max(1, (int)Math.Ceiling(t.Dai / 0.5));
            for (int k = 0; k <= so; k++) { double x = t.X0 + (t.X1 - t.X0) * k / so, y = t.Y0 + (t.Y1 - t.Y0) * k / so; if (n.Mb.Phong[i].Trong(x, y)) yield return new double[] { x, y, i }; }
        }

        /// Chỗ rẽ, ngã ba, ngã tư: nơi hai nhánh tim khác phương gặp nhau. Hốc ngắn hơn bề rộng đường không phải nhánh.
        static List<double[]> ExNga(List<NhanhTim> tim, int i)
        {
            List<double[]> kq = new List<double[]>(); List<NhanhTim> ds = tim.FindAll(t => t.Dai > t.Rong + 0.5);
            for (int a = 0; a < ds.Count; a++)
                for (int b = a + 1; b < ds.Count; b++)
                {
                    NhanhTim p = ds[a], q = ds[b]; double ux = (p.X1 - p.X0) / p.Dai, uy = (p.Y1 - p.Y0) / p.Dai, vx = (q.X1 - q.X0) / q.Dai, vy = (q.Y1 - q.Y0) / q.Dai, sin = ux * vy - uy * vx;
                    if (Math.Abs(sin) < 0.3) continue;
                    double s = ((q.X0 - p.X0) * vy - (q.Y0 - p.Y0) * vx) / sin, t = ((q.X0 - p.X0) * uy - (q.Y0 - p.Y0) * ux) / sin;
                    if (s < -0.3 || s > p.Dai + 0.3 || t < -0.3 || t > q.Dai + 0.3) continue;
                    double[] x = { p.X0 + ux * s, p.Y0 + uy * s, i };
                    if (!kq.Exists(k => TinhDoRoi.Cach(k, x) < 1.5)) kq.Add(x);
                }
            return kq;
        }

        /// Biển chỉ hướng gắn lên tường dọc theo phương đi tiếp ở điểm p trên tim đường. LyDo = mũi tên chỉ đâu. null = không còn chỗ tường.
        static BtDo ExGanHuong(BtNen n, BtCo co, List<NhanhTim> tim, double[] p)
        {
            int i = (int)p[2]; PhongMp ph = n.Mb.Phong[i]; double lech = BtSo("hai_huong_lech");
            List<Func<double[], double>> ra = n.Ra.Select(r => n.Duong.Tu(r.P)).ToList(); double tot = double.MaxValue, vx = 0, vy = 0, nguoc = double.MaxValue;
            List<NhanhTim> qua = tim.FindAll(t => { double ux = (t.X1 - t.X0) / t.Dai, uy = (t.Y1 - t.Y0) / t.Dai, s = (p[0] - t.X0) * ux + (p[1] - t.Y0) * uy; return s > -0.5 && s < t.Dai + 0.5 && Math.Abs((p[1] - t.Y0) * ux - (p[0] - t.X0) * uy) < 0.5; });
            foreach (NhanhTim t in qua)
            {
                double ux = (t.X1 - t.X0) / t.Dai, uy = (t.Y1 - t.Y0) / t.Dai; const double B = 0.5; // m: bước thử về mỗi phía
                double[] a = { p[0] + ux * B, p[1] + uy * B, i }, b = { p[0] - ux * B, p[1] - uy * B, i }; bool coA = ph.Trong(a[0], a[1]), coB = ph.Trong(b[0], b[1]);
                double da = double.MaxValue, db = double.MaxValue;
                foreach (Func<double[], double> f in ra)
                {
                    double xa = f(p); if (xa == double.MaxValue) continue;
                    double fa = coA ? f(a) : double.MaxValue, fb = coB ? f(b) : double.MaxValue;
                    if (fa < xa - 0.05 && fa <= fb) da = Math.Min(da, xa); else if (fb < xa - 0.05) db = Math.Min(db, xa);
                }
                if (Math.Min(da, db) < tot - 1e-6) { tot = Math.Min(da, db); nguoc = Math.Max(da, db); int d = da <= db ? 1 : -1; vx = ux * d; vy = uy * d; }
            }
            if (tot == double.MaxValue) return null;
            bool hai = nguoc < double.MaxValue && nguoc - tot <= lech + 1e-6;
            // Ở góc rẽ: tường đối diện nhánh người đi tới nhìn thấy trước
            double ex = 0, ey = 0;
            foreach (NhanhTim t in qua) { double mx = (t.X0 + t.X1) / 2 - p[0], my = (t.Y0 + t.Y1) / 2 - p[1], doc = mx * vx + my * vy; mx -= doc * vx; my -= doc * vy; ex += mx; ey += my; }
            double[] uu = { -vy, vx }; if (ex * uu[0] + ey * uu[1] < -0.1) uu = new double[] { vy, -vx };
            bool lechPhia = Math.Abs(ex * uu[0] + ey * uu[1]) > 0.1; double rong = qua.Max(t => t.Rong);
            foreach (bool neChu in new bool[] { true, false })
                for (int k = 0; k <= (int)(BtSo("tim_cho_trong") / 0.1) * 2; k++)
                    foreach (double phia in new double[] { 1, -1 })
                    {
                        // Phía không ưu tiên chỉ xét khi phía kia đã dời quá 1 m
                        int buoc = lechPhia && phia < 0 ? k - 20 : k; if (buoc < 0) continue;
                        double dich = (buoc + 1) / 2 * 0.1 * (buoc % 2 == 1 ? 1 : -1), x = p[0] + vx * dich, y = p[1] + vy * dich;
                        BtDo b = BtThu(n, i, x, y, uu[0] * phia, uu[1] * phia, co, rong + 1, 0, neChu);
                        if (b == null) continue;
                        bool phai = Math.Cos(b.Goc) * vx + Math.Sin(b.Goc) * vy > 0;
                        b.Bien = hai ? "HAI" : phai ? "" : "TRAI"; b.LyDo = hai ? "hai phía xa lối ra gần như nhau (" + SoVn.VietGon(tot, 1) + " và " + SoVn.VietGon(nguoc, 1) + " m)" : "lối ra gần nhất cách " + SoVn.VietGon(tot, 1) + " m";
                        return b;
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
            foreach (double[] p in ExNga(tim, i))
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
