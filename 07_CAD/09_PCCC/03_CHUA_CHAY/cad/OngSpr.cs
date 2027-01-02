// Thao tác "tuyen" kiểu "spr": từ đầu phun đã có trên mặt bằng ra cả mạng ống sprinkler (ống chính, ống nhánh, ống nguồn, cỡ ống, chữ, mũi tên).
// Luật: 07_CAD/01_TRI_THUC_VE/ve/ong-sprinkler.md. Trị số: 03_DU_LIEU/ong_nhanh_dn.json (bảng cỡ ống; khoá "mang").
// Tính bằng mét cục bộ của MatBangMp. Mọi bước tính xong mới đụng tới bản vẽ: gói spec vẫn commit khi một thao tác ném lỗi.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.MoPhong;
using TKPCCC.TinhToan.ThuyLuc;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string OS_DAU = "TKPCCC_ONG_SPR";   // XData: mã 1011 là tâm "hop" của lần gọi vẽ ra nét, AutoCAD tự dời, xoay, lật theo nét; rồi handle lúc vẽ, khác handle nay là nét chép
        const double OS_TRUNG = 0.1;              // m: lệch trong thế là cùng cột, cùng chỗ
        const double OS_DO = 0.25;                // m: bước dò dọc ống xem có qua tường, cột, buồng thang

        class OsDau { public Point2d P; public int So, Phong; public bool Xong, Tren; } // Tren: nằm ngay trên ống chính, không có nhịp nhánh
        class OsCanh { public Point2d A, B; public double L { get { return A.GetDistanceTo(B); } } public Vector2d U { get { return (B - A).GetNormal(); } } public Point2d Tai(double s) { return A + U * s; } public double S(Point2d p) { return (p - A).DotProduct(U); } }
        /// Nút của ống nhánh; nút 0 là chân trên ống chính. Dau: số đầu phun tại nút.
        class OsNut { public Point2d P; public int Cha = -1, Dau, Phong = -1; }
        class OsNhanh { public int Canh; public List<OsNut> Nut = new List<OsNut>(); }
        /// Một nhịp ống: A phía nguồn. N: số đầu phun phía sau.
        class OsDoan { public Point2d A, B; public int N; public int Nhanh = -1; }

        class OsMang
        {
            public string Loi; public List<OsCanh> Canh = new List<OsCanh>(); public List<OsNhanh> Nhanh = new List<OsNhanh>(); public List<OsDoan> Gop = new List<OsDoan>();
            public List<OsDau> Sot = new List<OsDau>(); public List<List<Point2d>> Nguon = new List<List<Point2d>>(); public int Vong; public bool HaiDau;
        }

        class OsNen
        {
            public GoiSpec G; public MatBangMp Mb; public BtNen Bt; public bool CoVung, Doc; public List<OsDau> Dau = new List<OsDau>(); public List<Point2d> Nguon = new List<Point2d>();
            public List<double> Noc = new List<double>(); public List<double> Ranh = new List<double>(); // theo phương vuông góc ống chính: nóc; nóc + giữa hai nóc
            public Dictionary<string, object> Ts; public List<string> Bao = new List<string>(); public HashSet<int> Hl = new HashSet<int>(); public Dictionary<int, Point2d> Qua = new Dictionary<int, Point2d>();
            public double So(string k) { object v = Lay(Ts, k); if (v == null) throw new System.Exception("ong_nhanh_dn.json thiếu \"mang\"." + k); return D(v, k); }
            public double U(Point2d p) { return Doc ? p.Y : p.X; }          // dọc ống chính
            public double T(Point2d p) { return Doc ? p.X : p.Y; }          // ngang ống chính
            public Point2d Pt(double u, double t) { return Doc ? new Point2d(t, u) : new Point2d(u, t); }
            public int Mai(Point2d p) { double t = T(p); return Ranh.Count(r => r < t); }
            public string O(Point2d p) { return Bt.O(p.X, p.Y); }
            public string Ke(IEnumerable<Point2d> ps) { List<string> s = ps.Select(p => O(p)).Distinct().ToList(); return string.Join(" ", s.Take(6)) + (s.Count > 6 ? " và " + (s.Count - 6) + " chỗ nữa" : ""); }
            /// Ngoài biên mọi phòng. Không dùng PhongTai: lỗ trong phòng (cột, hình vẽ, khung chữ kín) không phải ngoài nhà.
            public bool Ngoai(Point2d p) { return !Mb.Phong.Exists(r => PhongMp.TrongDaGiac(r.Bien, p.X, p.Y)); }
            /// Chỗ ống không được đi qua: buồng thang, giếng thang máy, hộp kỹ thuật, thông tầng. Trả tên phòng, null = đi được.
            public string Cam(Point2d p, int tru) { int i = CoVung ? Mb.PhongTai(p.X, p.Y) : -1; return i < 0 || i == tru || BtDiDuoc(Mb.Phong[i]) ? null : Mb.Phong[i].Ten; }
            public bool BiCam(Point2d a, Point2d b, int tru) { return CoVung && OsRai(a, b).Any(p => Cam(p, tru) != null); }
        }

        static IEnumerable<Point2d> OsRai(Point2d a, Point2d b) { int n = Math.Max(1, (int)Math.Ceiling(a.GetDistanceTo(b) / OS_DO)); return Enumerable.Range(0, n + 1).Select(i => a + (b - a) * ((double)i / n)); }

        /// Hai đoạn nằm chồng lên nhau trên cùng đường thẳng, quá 5 cm.
        static bool OsDe(Point2d a, Point2d b, Point2d p, Point2d q)
        {
            double l = a.GetDistanceTo(b); if (l < 1e-6) return false;
            Vector2d u = (b - a) / l; Func<Point2d, double> s = x => (x - a).DotProduct(u), d = x => Math.Abs((x.X - a.X) * u.Y - (x.Y - a.Y) * u.X);
            return d(p) < 0.03 && d(q) < 0.03 && Math.Min(l, Math.Max(s(p), s(q))) - Math.Max(0, Math.Min(s(p), s(q))) > 0.05;
        }
        static bool OsVuong(Point2d a, Point2d b, Point2d p, Point2d q, bool ke = true) { return TT_HkCat(a, b, p, q, 0.01) || ke && OsDe(a, b, p, q); }
        static double OsToi(Point2d p, Point2d a, Point2d b) { Vector2d v = b - a; double t = v.LengthSqrd < 1e-12 ? 0 : Math.Max(0, Math.Min(1, (p - a).DotProduct(v) / v.LengthSqrd)); return p.GetDistanceTo(a + v * t); }
        static bool OsNgang(Point2d a, Point2d b) { return Math.Abs(a.Y - b.Y) <= Math.Abs(a.X - b.X); }

        /// Gom số gần nhau (chênh số trước không quá sai số).
        static List<List<OsDau>> OsGom(IEnumerable<OsDau> ds, Func<OsDau, double> f)
        {
            List<List<OsDau>> kq = new List<List<OsDau>>(); double truoc = 0;
            foreach (OsDau d in ds.OrderBy(f)) { double x = f(d); if (kq.Count == 0 || x - truoc > OS_TRUNG) { kq.Add(new List<OsDau>()); truoc = x; } kq[kq.Count - 1].Add(d); }
            return kq;
        }

        // ---------- đọc ----------

        static Dictionary<string, object> OsTs()
        {
            string f = Path.Combine(ThuMuc, "ong_nhanh_dn.json");
            if (!File.Exists(f)) throw new System.Exception("Thiếu " + f + ": chạy lại 07_CAD\\build.bat.");
            Dictionary<string, object> d = new JavaScriptSerializer().DeserializeObject(File.ReadAllText(f, Encoding.UTF8)) as Dictionary<string, object>, m = d == null ? null : Lay(d, "mang") as Dictionary<string, object>;
            if (m == null) throw new System.Exception("ong_nhanh_dn.json thiếu khoá \"mang\" (trị số đi mạng ống sprinkler)");
            return m;
        }

        static OsNen OsDoc(GoiSpec g, Dictionary<string, object> o, double[] h, out int drencher)
        {
            TT_CanModel(g.Doc.Editor);
            double m = HeSoMet(g.Db); OsNen n = new OsNen { G = g, Ts = OsTs() };
            List<TT_TangHk> tang = TT_HkTachTang(g.Db, h, m);
            if (tang.Count > 1) throw new System.Exception("\"hop\" ôm " + tang.Count + " mặt bằng (" + string.Join(", ", tang.Select(t => t.Ten)) + "): mỗi lần gọi một tầng");
            List<string> luuY = new List<string>();
            if (TT_MpDocVung(g.Db, h).Count > 0)
                try { n.Mb = TT_MpQuet(g.Doc, h, luuY)[0]; n.CoVung = true; }
                catch (System.Exception ex) { if (TT_HkPhaiDung(ex, hanChot)) throw; n.Bao.Add("không đọc được vùng " + LAYER_VUNG + " (" + ex.Message + "): đi ống như gian rộng, chưa xét tường, cột, buồng thang"); }
            else n.Bao.Add("chưa có vùng " + LAYER_VUNG + ": đi ống như gian rộng, chưa xét tường, cột, buồng thang; cần thì chạy rai_phong trước rồi gọi lại");
            if (n.Mb == null) n.Mb = new MatBangMp { GocX = h[0] * m, GocY = h[1] * m, M = m, H = h };
            n.Bt = new BtNen { G = g, Mb = n.Mb };
            luuY.Clear();
            TT_MpThietBi(g.Doc, new List<MatBangMp> { n.Mb }, ma => ma == "SPR_DRENCHER" || ma.StartsWith("SPR_DAU_", StringComparison.Ordinal) && ma != "SPR_DAU_DP", luuY);
            n.Bao.AddRange(luuY.Where(s => s.Contains("layer đang tắt")));
            drencher = n.Mb.Tb.Count(t => t.Ma == "SPR_DRENCHER");
            foreach (TbMp t in n.Mb.Tb.Where(t => t.Ma != "SPR_DRENCHER"))
            {
                Point2d p = new Point2d(t.X, t.Y); OsDau d = n.Dau.Find(x => x.P.GetDistanceTo(p) <= 0.05);
                if (d == null) n.Dau.Add(new OsDau { P = p, So = 1, Phong = n.CoVung ? n.Mb.PhongTai(t.X, t.Y) : -1 }); else d.So++; // đầu lên + đầu xuống cùng chỗ: một nút
            }
            if (n.Dau.Count == 0) throw new System.Exception("không có đầu phun (SPR_DAU_...) nào trong \"hop\"" + (drencher > 0 ? ", chỉ có " + drencher + " đầu hở SPR_DRENCHER" : "") + ": rải đầu phun trước");
            List<TbMp> dau = n.Mb.Tb.FindAll(t => t.Ma != "SPR_DRENCHER"); List<int> phong = dau.ConvertAll(t => n.CoVung ? n.Mb.PhongTai(t.X, t.Y) : -1); int soGan = 0; double ganNhat = TriSoTl.KC_MIN - 0.005; Point2d choGan = new Point2d();
            for (int i = 0; i < dau.Count; i++)
                for (int j = i + 1; j < dau.Count; j++)
                {
                    double x = dau[i].X - dau[j].X, y = dau[i].Y - dau[j].Y, l = Math.Sqrt(x * x + y * y); if (l < 0.05 || l >= TriSoTl.KC_MIN - 0.005 || dau[i].Ma != dau[j].Ma || phong[i] != phong[j]) continue; // đầu lên cạnh đầu xuống: hai lớp trần khác nhau
                    soGan++; if (l < ganNhat) { ganNhat = l; choGan = new Point2d(dau[i].X, dau[i].Y); }
                }
            if (soGan > 0) n.Bao.Add(soGan + " cặp đầu phun cách nhau dưới " + SoVn.VietGon(TriSoTl.KC_MIN, 1) + " m, gần nhất " + SoVn.VietGon(ganNhat, 2) + " m ở " + n.O(choGan) + ": dời đầu phun (TCVN 7336:2021 5.2.22)");
            int k = Lay(o, "truc") != null ? 1 : OsCum(n);
            if (k > 1 && n.CoVung) throw new System.Exception("\"hop\" ôm " + k + " cụm vùng cách nhau trên " + TT_HK_CACH_CUM + " m: mỗi lần gọi một mặt bằng; đúng là một tầng thì vẽ vùng chỗ nối hai cụm, hoặc khai \"truc\"");
            if (k > 1) n.Bao.Add("đầu phun nằm thành " + k + " cụm cách nhau trên " + 2 * TT_HK_CACH_CUM + " m: là hai mặt bằng thì gọi riêng từng \"hop\"");
            return n;
        }

        /// Số cụm vùng, đầu phun rời nhau mà có đầu phun. Chưa có vùng thì chỉ theo đầu phun, khe gấp đôi.
        static int OsCum(OsNen n)
        {
            List<List<Point2d>> o = n.Mb.Phong.ConvertAll(p => p.Bien.ConvertAll(q => new Point2d(q[0], q[1]))); o.AddRange(n.Dau.Select(d => new List<Point2d> { d.P }));
            return CumPhong(o, n.CoVung ? TT_HK_CACH_CUM : 2 * TT_HK_CACH_CUM).Skip(n.Mb.Phong.Count).Distinct().Count();
        }

        static Point2d OsCucBo(OsNen n, Point3d p) { return new Point2d(p.X * n.Mb.M - n.Mb.GocX, p.Y * n.Mb.M - n.Mb.GocY); }

        /// Nóc trong khung quyết phương ống chính; không có nóc thì theo phương dài của lưới đầu. Lưới xiên: lỗi.
        static void OsPhuong(OsNen n, double[] h)
        {
            if (n.Dau.Count >= 9)
            {
                int thang = n.Dau.Count(d => n.Dau.Exists(e => e != d && e.P.GetDistanceTo(d.P) <= 6 && Math.Min(Math.Abs(e.P.X - d.P.X), Math.Abs(e.P.Y - d.P.Y)) <= OS_TRUNG));
                if (thang < 0.3 * n.Dau.Count) throw new System.Exception("lưới đầu phun xiên so với trục X, Y: xoay mặt bằng cho thẳng rồi chạy lại");
            }
            double x0 = n.Dau.Min(d => d.P.X), x1 = n.Dau.Max(d => d.P.X), y0 = n.Dau.Min(d => d.P.Y), y1 = n.Dau.Max(d => d.P.Y);
            List<Point2d[]> noc = TT_CacNoc(n.G.Db, n.G.Tr).Where(l => TT_HkTrong(h, new Point2d((l.StartPoint.X + l.EndPoint.X) / 2, (l.StartPoint.Y + l.EndPoint.Y) / 2))).Select(l => new Point2d[] { OsCucBo(n, l.StartPoint), OsCucBo(n, l.EndPoint) }).ToList();
            if (noc.Count == 0) { n.Doc = y1 - y0 > x1 - x0 + 0.01; return; }
            foreach (Point2d[] l in noc) { double dx = Math.Abs(l[0].X - l[1].X), dy = Math.Abs(l[0].Y - l[1].Y); if (Math.Min(dx, dy) > 0.02 * Math.Max(dx, dy)) throw new System.Exception("đường nóc xiên so với trục X, Y: xoay mặt bằng cho thẳng rồi chạy lại"); }
            n.Doc = !OsNgang(noc[0][0], noc[0][1]);
            if (noc.Exists(l => OsNgang(l[0], l[1]) == n.Doc)) throw new System.Exception("trong \"hop\" có nóc theo cả hai phương: mỗi lần gọi một phần nhà có nóc cùng phương");
            foreach (double t in noc.Select(l => (n.T(l[0]) + n.T(l[1])) / 2).OrderBy(x => x)) if (n.Noc.Count == 0 || t - n.Noc[n.Noc.Count - 1] > 0.5) n.Noc.Add(t); // nóc vẽ đứt nhiều khúc: một nóc
            for (int i = 0; i < n.Noc.Count; i++) { if (i > 0) n.Ranh.Add((n.Noc[i - 1] + n.Noc[i]) / 2); n.Ranh.Add(n.Noc[i]); }
        }

        // ---------- ống chính: gian rộng ----------

        static List<OsCanh> OsGian(OsNen n, int soNguon, OsMang kq)
        {
            List<List<OsDau>> mai = n.Dau.GroupBy(d => n.Mai(d.P)).OrderBy(x => x.Key).Select(x => x.ToList()).ToList();
            List<List<double>> hang = mai.ConvertAll(ds => OsHang(n, ds));
            List<int> so = hang.ConvertAll(r => (int)Math.Ceiling(r.Count / n.So(n.Noc.Count > 0 ? "hang_mai" : "hang_phang") - 1e-9));
            int tong = n.Dau.Sum(d => d.So);
            if (so.Sum() == 1 && (tong > n.So("khu_nho") || soNguon > 1)) { if (hang[0].Count >= (soNguon > 1 ? 4 : 3)) so[0] = 2; else if (soNguon > 1) kq.HaiDau = true; }
            List<double> t = new List<double>(); List<List<OsDau>> cua = new List<List<OsDau>>();
            for (int i = 0; i < mai.Count; i++)
            {
                int a = 0, r = hang[i].Count; List<double> tm = new List<double>();
                for (int k = 0; k < so[i]; k++)
                {
                    int g = r / so[i] + (k < r % so[i] ? 1 : 0), lo = g < 2 || g % 2 == 0 || 2 * k < so[i] - 1 || so[i] == 1 ? g / 2 : g - g / 2; // nhóm lẻ: phía ít đầu quay ra tường
                    tm.Add(r == 1 ? hang[i][0] : lo == 0 ? a == 0 ? hang[i][0] - n.So("lech_bien") : OsKhe(n, mai[i], hang[i], a, a, a) : OsKhe(n, mai[i], hang[i], a + lo, a + 1, a + g - 1));
                    a += g;
                }
                t.AddRange(tm); cua.AddRange(tm.Select(x => mai[i].Where(d => tm.OrderBy(y => Math.Abs(y - n.T(d.P))).First() == x).ToList()));
            }
            for (int i = t.Count - 1; i >= 0 && t.Count > 1; i--) if (cua[i].Count == 0) { t.RemoveAt(i); cua.RemoveAt(i); }
            List<double> u0 = cua.ConvertAll(c => c.Min(d => n.U(d.P))), u1 = cua.ConvertAll(c => c.Max(d => n.U(d.P)));
            List<OsCanh> ds2 = new List<OsCanh>();
            if (t.Count == 1)
            {
                if (u1[0] - u0[0] < OS_TRUNG) { u0[0] -= n.So("lech_bien"); u1[0] += n.So("lech_bien"); }
                return new List<OsCanh> { new OsCanh { A = n.Pt(u0[0], t[0]), B = n.Pt(u1[0], t[0]) } };
            }
            List<double> b0 = OsBien(n, t, u0, 1), b1 = OsBien(n, t, u1, -1);
            for (int i = 0; i + 1 < t.Count; i++) if (b1[i] - b0[i] < 1) throw new System.Exception("hai ống chính kề nhau không giao tầm (mặt bằng so le): khai \"truc\", hoặc gọi riêng từng phần nhà");
            for (int i = 0; i < t.Count; i++)
            {
                IEnumerable<int> ke = new int[] { i - 1, i }.Where(k => k >= 0 && k + 1 < t.Count);
                ds2.Add(new OsCanh { A = n.Pt(Math.Min(u0[i], ke.Min(k => b0[k])), t[i]), B = n.Pt(Math.Max(u1[i], ke.Max(k => b1[k])), t[i]) });
            }
            for (int i = 0; i + 1 < t.Count; i++) { ds2.Add(new OsCanh { A = n.Pt(b0[i], t[i]), B = n.Pt(b0[i], t[i + 1]) }); ds2.Add(new OsCanh { A = n.Pt(b1[i], t[i]), B = n.Pt(b1[i], t[i + 1]) }); }
            return ds2;
        }

        /// Các hàng đầu của một mái: theo cột dài nhất, rồi cột dài nhất trong số đầu còn cách mọi hàng đã có quá 2 m (gian bên rải lệch lưới), tới khi hết.
        static List<double> OsHang(OsNen n, List<OsDau> ds)
        {
            List<double> kq = new List<double>();
            for (List<OsDau> con = ds; con.Count > 0; con = con.FindAll(d => kq.TrueForAll(t => Math.Abs(t - n.T(d.P)) > 2)))
                kq.AddRange(OsGom(OsGom(con, d => n.U(d.P)).OrderByDescending(c => OsGom(c, d => n.T(d.P)).Count).ThenByDescending(c => c.Max(d => n.T(d.P)) - c.Min(d => n.T(d.P))).First(), d => n.T(d.P)).ConvertAll(r => r.Average(d => n.T(d.P))));
            kq.Sort(); return kq;
        }

        /// Chỗ đặt ống chính trong khe giữa hàng đầu i - 1 và i: ít đầu phun sát ống, ít nằm trong tường, cột nhất; hoà thì giữa khe.
        /// Khe đó phải chui qua buồng thang, giếng thì thử lùi, tiến một hàng, vẫn trong [min, max].
        static double OsKhe(OsNen n, List<OsDau> ds, List<double> hang, int i, int min, int max)
        {
            double tot = (hang[i - 1] + hang[i]) / 2; int[] dTot = null; double u0 = ds.Min(d => n.U(d.P)), u1 = ds.Max(d => n.U(d.P));
            foreach (int j in new int[] { i, i + 1, i - 1 }.Where(j => j == i || j >= min && j <= max))
            {
                double lo = hang[j - 1], hi = hang[j]; int[] dKhe = dTot;
                for (int k = 0; k * 0.05 <= (hi - lo) / 2 - 0.3 || k == 0; k++)
                    foreach (int s in k == 0 ? new int[] { 1 } : new int[] { -1, 1 })
                    {
                        double x = (lo + hi) / 2 + s * k * 0.05; List<Point2d> r = n.CoVung ? OsRai(n.Pt(u0, x), n.Pt(u1, x)).ToList() : new List<Point2d>();
                        int[] d = { r.Count(p => n.Cam(p, -1) != null), ds.Count(q => Math.Abs(n.T(q.P) - x) < 0.3 && Math.Abs(n.T(q.P) - x) > OS_TRUNG),
                            r.Count(p => new double[] { -0.1, 0, 0.1 }.Any(e => { Point2d q = n.Pt(n.U(p), n.T(p) + e); return n.Mb.Vach.TrongTuong(q.X, q.Y) || n.Ngoai(q); })) };
                        if (dKhe != null && d[0] >= dKhe[0]) continue;       // khe khác chỉ đáng khi bớt được chỗ cấm
                        if (dTot == null || d[0] < dTot[0] || d[0] == dTot[0] && (d[1] < dTot[1] || d[1] == dTot[1] && d[2] < dTot[2])) { dTot = d; tot = x; }
                    }
            }
            return tot;
        }

        /// Ống biên giữa từng cặp ống chính kề nhau, theo ống ngắn hơn. chieu 1: biên phía u nhỏ, -1: phía u lớn.
        static List<double> OsBien(OsNen n, List<double> t, List<double> mut, int chieu)
        {
            List<double> v = Enumerable.Range(0, t.Count - 1).Select(i => Math.Max(chieu * mut[i], chieu * mut[i + 1])).ToList(); // chieu * u: càng nhỏ càng ra ngoài
            v = v.ConvertAll(x => v.Where(y => x - y <= 1 + 1e-6).Min()); // lệch nhau trong 1 m: cho thẳng hàng
            double lech = n.So("lech_bien");
            for (int i = 0; i < v.Count; i++)
            {
                List<OsDau> gan = n.Dau.FindAll(d => n.T(d.P) > t[i] - 0.3 && n.T(d.P) < t[i + 1] + 0.3), ngoai = gan.FindAll(d => d.Phong >= 0 && Math.Abs(chieu * n.U(d.P) - v[i]) <= 1);
                Func<double, double> ra = l => { double y = v[i] - l; for (int k = 0; k < 5; k++) { OsDau c = gan.Find(d => Math.Abs(chieu * n.U(d.P) - y) < 0.299); if (c == null) break; y = chieu * n.U(c.P) - l; } return y; };
                Func<double, bool> cham = y => ngoai.Count > 0 && 2 * ngoai.Count(d => { Point2d p = n.Pt(chieu * y, n.T(d.P)); return !n.Mb.Phong[d.Phong].Trong(p.X, p.Y) || n.Mb.Phong[d.Phong].ToiRanh(p.X, p.Y) < 0.2; }) >= ngoai.Count;
                double x = ra(lech); if (cham(x)) x = ra(0.3);               // sát tường quá thì ép lại gần cột đầu, vẫn hở đầu phun 0,3 m
                if (cham(x))
                {
                    List<double> sau = gan.Select(d => chieu * n.U(d.P)).Where(y => y > v[i] + 0.6).OrderBy(y => y).ToList();
                    if (sau.Count > 0) x = (v[i] + sau[0]) / 2;
                }
                v[i] = x;
            }
            return v.ConvertAll(x => chieu * x);
        }

        // ---------- ống chính: vòng trong hành lang ----------

        /// Co (d > 0) hay nở (d < 0) một đa giác kín bằng AutoCAD. Trả các vòng ra được, lớn trước; rỗng: không co được.
        static List<List<Point2d>> OsCo(List<Point2d> v, double d)
        {
            List<List<Point2d>> tot = new List<List<Point2d>>(); double a0 = Math.Abs(DienTichDaGiac(v));
            using (Polyline pl = new Polyline())
            {
                for (int i = 0; i < v.Count; i++) pl.AddVertexAt(i, v[i], 0, 0, 0);
                pl.Closed = true;
                foreach (int s in new int[] { 1, -1 })
                {
                    List<List<Point2d>> ra = new List<List<Point2d>>();
                    try { using (DBObjectCollection c = pl.GetOffsetCurves(s * d)) foreach (DBObject o in c) { Polyline q = o as Polyline; if (q != null && q.Closed) ra.Add(DinhPl(q)); o.Dispose(); } }
                    catch (Autodesk.AutoCAD.Runtime.Exception) { } // co hết: không còn vòng nào
                    double a = ra.Sum(x => Math.Abs(DienTichDaGiac(x)));
                    if (ra.Count > 0 && (d > 0 ? a < a0 : a > a0)) tot = ra;
                }
            }
            return tot.OrderByDescending(x => Math.Abs(DienTichDaGiac(x))).ToList();
        }

        static List<OsCanh> OsHanhLang(OsNen n)
        {
            int lon = n.Hl.OrderByDescending(i => n.Mb.Phong[i].A()).First(); List<int> con = n.Hl.Where(i => i != lon).ToList();
            List<Point2d> v = n.Mb.Phong[lon].Bien.ConvertAll(q => new Point2d(q[0], q[1]));
            for (bool doi = true; doi; )
            {
                doi = false;
                foreach (int i in con.ToList())                              // hành lang cách cửa ngăn: nở ra, hợp lại, co về
                {
                    List<Point2d> w = n.Mb.Phong[i].Bien.ConvertAll(q => new Point2d(q[0], q[1]));
                    List<List<Point2d>> a = OsCo(v, -0.25), b = OsCo(w, -0.25); HashSet<List<Point2d>> lo = new HashSet<List<Point2d>>(); if (a.Count != 1 || b.Count != 1) continue;
                    List<List<Point2d>> u = BoolVung(a[0], b[0], BooleanOperationType.BoolUnite, 0.001, lo); if (u == null || u.Count != 1 || lo.Count > 0) continue;
                    u = OsCo(u[0], 0.25); if (u.Count != 1) continue;
                    v = u[0]; con.Remove(i); doi = true;
                }
            }
            if (DienTichDaGiac(v) < 0) v.Reverse();
            v = BoThangHang(BoGo(BoGo(BoThangHang(v, 0.01), 1, 3, 0.01), 3, 1.7, 0.01), 0.01); // hốc cửa; ngách hẹp: hai ống đi vào rồi quay ra thì thừa

            List<List<Point2d>> k = OsCo(v, n.So("lech_hanh_lang"));
            if (k.Count != 1) throw new System.Exception(k.Count == 0 ? "hành lang hẹp quá, không đủ chỗ cho vòng ống" : "hành lang thắt lại, vòng ống đứt làm " + k.Count + " vòng");
            List<Point2d> r = BoThangHang(k[0], 0.005);
            List<OsCanh> c = Enumerable.Range(0, r.Count).Select(i => new OsCanh { A = r[i], B = r[(i + 1) % r.Count] }).Where(x => x.L > 0.01).ToList();
            for (int i = 0; i < c.Count; i++)
                for (int j = i + 2; j < c.Count; j++)
                    if (!(i == 0 && j == c.Count - 1) && new double[] { OsToi(c[i].A, c[j].A, c[j].B), OsToi(c[i].B, c[j].A, c[j].B), OsToi(c[j].A, c[i].A, c[i].B), OsToi(c[j].B, c[i].A, c[i].B) }.Min() < 0.3)
                        throw new System.Exception("hành lang hẹp quá, hai ống cách nhau dưới 0,3 m ở " + n.O(c[i].B));
            return c;
        }

        // ---------- ống nhánh ----------

        /// Chân vuông góc của p trên ống chính c; false = ngoài tầm ống.
        static bool OsChan(OsCanh c, Point2d p, out Point2d f, out double d)
        {
            double s = c.S(p); f = c.Tai(Math.Max(0, Math.Min(c.L, s))); d = Math.Abs((p - c.A).X * c.U.Y - (p - c.A).Y * c.U.X);
            return s >= -0.05 && s <= c.L + 0.05;
        }

        static void OsNhanhHoa(OsNen n, OsMang kq, bool hl)
        {
            List<OsCanh> cs = kq.Canh; Dictionary<OsDau, int> ve = new Dictionary<OsDau, int>();
            Func<OsDau, int, double> toi = (d, i) =>                        // cách ống chính i; vô cực = không với tới được, hoặc phải cắt ống chính khác
            {
                Point2d f; double x; if (!OsChan(cs[i], d.P, out f, out x)) return double.MaxValue;
                return x > OS_TRUNG && cs.Where((c, j) => j != i && OsVuong(d.P, f, c.A, c.B)).Any() ? double.MaxValue : x;
            };
            Func<OsDau, IEnumerable<int>, int> gan = (d, ds) => { int t = -1; double x = double.MaxValue; foreach (int i in ds) { double y = toi(d, i); if (y < x - 1e-6) { x = y; t = i; } } return t; };
            List<int> tat = Enumerable.Range(0, cs.Count).ToList();
            if (hl)
                foreach (IGrouping<int, OsDau> g in n.Dau.GroupBy(d => d.Phong))
                {
                    if (g.Key < 0 || n.Hl.Contains(g.Key)) { foreach (OsDau d in g) ve[d] = gan(d, tat); continue; }
                    int c = tat.Where(i => g.Any(d => toi(d, i) < double.MaxValue)).OrderByDescending(i => g.Count(d => toi(d, i) < double.MaxValue)).ThenBy(i => g.Where(d => toi(d, i) < double.MaxValue).Average(d => toi(d, i))).DefaultIfEmpty(-1).First();
                    foreach (OsDau d in g) ve[d] = c >= 0 && toi(d, c) < double.MaxValue ? c : -1;
                }
            else
            {
                List<int> chinh = tat.FindAll(i => OsNgang(cs[i].A, cs[i].B) != n.Doc);
                foreach (OsDau d in n.Dau)
                {
                    int c = gan(d, chinh.Where(i => n.Mai(cs[i].Tai(cs[i].L / 2)) == n.Mai(d.P)));
                    ve[d] = c >= 0 ? c : gan(d, tat.Except(chinh));
                }
            }
            foreach (KeyValuePair<int, Point2d> q in n.Qua)                 // ống góp người dùng bấm: cả phòng về một ống chính
            {
                List<OsDau> ds = n.Dau.FindAll(d => d.Phong == q.Key); if (ds.Count == 0) throw new System.Exception("phòng có điểm \"qua\" " + n.O(q.Value) + " không có đầu phun");
                int c = ds.GroupBy(d => ve[d]).Where(x => x.Key >= 0).OrderByDescending(x => x.Count()).Select(x => x.Key).DefaultIfEmpty(-1).First();
                if (c < 0) throw new System.Exception("điểm \"qua\" " + n.O(q.Value) + ": không có ống chính nào để nối ống góp");
                List<int> dem = new List<int>(); Func<Point2d, Point3d> ba = p => new Point3d(p.X, p.Y, 0);
                List<List<Point3d>> s = TuyenXuongCa(ds.SelectMany(d => Enumerable.Repeat(ba(d.P), d.So)).ToList(), new List<Point3d> { ba(cs[c].A), ba(cs[c].B) }, null, ba(q.Value), OS_TRUNG, dem);
                for (int i = 0; i < s.Count; i++) kq.Gop.Add(new OsDoan { A = new Point2d(s[i][0].X, s[i][0].Y), B = new Point2d(s[i][1].X, s[i][1].Y), N = dem[i] });
                foreach (OsDau d in ds) { d.Xong = true; ve.Remove(d); }
            }
            foreach (IGrouping<int, KeyValuePair<OsDau, int>> gc in ve.Where(x => x.Value >= 0).GroupBy(x => x.Value).OrderBy(x => x.Key))
            {
                OsCanh c = cs[gc.Key]; Vector2d v = new Vector2d(-c.U.Y, c.U.X); Func<OsDau, double> lech = d => (d.P - c.A).DotProduct(v);
                foreach (OsDau d in gc.Select(x => x.Key)) d.Xong = d.Tren = Math.Abs(lech(d)) <= OS_TRUNG;
                foreach (int phia in new int[] { 1, -1 })
                {
                    List<List<OsDau>> cot = OsGom(gc.Select(x => x.Key).Where(d => !d.Xong && lech(d) * phia > 0), d => c.S(d.P)).OrderByDescending(x => x.Count).ToList();
                    while (cot.Count > 0)                                   // cột dài nhất đi thẳng, đầu lệch ít hai bên rẽ ngang vào nó
                    {
                        List<double> ss = cot[0].Select(d => c.S(d.P)).OrderBy(x => x).ToList(); double s0 = Math.Max(0, Math.Min(c.L, ss[ss.Count / 2]));
                        List<List<OsDau>> gop = cot.FindAll(x => x == cot[0] || x.All(d => Math.Abs(c.S(d.P) - s0) <= n.So("re_ngang"))); cot = cot.Except(gop).ToList();
                        OsNhanh b = new OsNhanh { Canh = gc.Key }; b.Nut.Add(new OsNut { P = c.Tai(s0) }); int cuoi = 0;
                        foreach (OsDau d in gop.SelectMany(x => x).OrderBy(d => Math.Abs(lech(d))))
                        {
                            Point2d p = b.Nut[0].P + v * lech(d); bool re = Math.Abs(c.S(d.P) - s0) > OS_TRUNG;
                            if (n.BiCam(b.Nut[cuoi].P, p, d.Phong)) break;
                            if (re && n.BiCam(p, d.P, d.Phong)) continue;
                            if (cuoi == 0 || b.Nut[cuoi].P.GetDistanceTo(p) > 0.05) { b.Nut.Add(new OsNut { P = p, Cha = cuoi, Phong = d.Phong }); cuoi = b.Nut.Count - 1; }
                            if (re) b.Nut.Add(new OsNut { P = new Point2d(OsNgang(p, d.P) ? d.P.X : p.X, OsNgang(p, d.P) ? p.Y : d.P.Y), Cha = cuoi, Dau = d.So, Phong = d.Phong }); else b.Nut[cuoi].Dau += d.So;
                            d.Xong = true;
                        }
                        if (b.Nut.Exists(x => x.Dau > 0)) kq.Nhanh.Add(b);
                    }
                }
            }
            OsNoiThem(n, kq);
        }

        static IEnumerable<OsDoan> OsDoanNhanh(OsMang kq)
        {
            for (int b = 0; b < kq.Nhanh.Count; b++)
            {
                List<OsNut> t = kq.Nhanh[b].Nut; int[] so = t.Select(x => x.Dau).ToArray();
                for (int i = t.Count - 1; i > 0; i--) so[t[i].Cha] += so[i];   // nút con luôn đứng sau nút cha
                for (int i = 1; i < t.Count; i++) yield return new OsDoan { A = t[t[i].Cha].P, B = t[i].P, N = so[i], Nhanh = b };
            }
            foreach (OsDoan d in kq.Gop) yield return d;
        }

        /// Đầu không với tới ống chính: nối vào nút nhánh gần nhất cùng phòng, thẳng hoặc chữ L. Không được thì để lại kq.Sot.
        static void OsNoiThem(OsNen n, OsMang kq)
        {
            List<OsDau> sot = n.Dau.FindAll(d => !d.Xong); double max = n.So("noi_them");
            while (sot.Count > 0)
            {
                KiemEsc();
                List<OsDoan> co = OsDoanNhanh(kq).ToList(); double tot = max + 1e-6; OsDau dT = null; OsNhanh bT = null; int kT = 0; Point2d gT = new Point2d();
                foreach (OsDau d in sot)
                    foreach (OsNhanh b in kq.Nhanh)
                        for (int k = 1; k < b.Nut.Count; k++)
                        {
                            OsNut u = b.Nut[k]; double l = Math.Abs(u.P.X - d.P.X) + Math.Abs(u.P.Y - d.P.Y); if (u.Dau == 0 || u.Phong != d.Phong || l >= tot - 1e-6) continue;
                            foreach (Point2d g in new Point2d[] { new Point2d(u.P.X, d.P.Y), new Point2d(d.P.X, u.P.Y) })
                            {
                                Point2d[][] chan = { new Point2d[] { u.P, g }, new Point2d[] { g, d.P } };
                                if (chan.Any(s => s[0].GetDistanceTo(s[1]) > 0.01 && (kq.Canh.Exists(c => OsVuong(s[0], s[1], c.A, c.B)) || co.Exists(c => OsVuong(s[0], s[1], c.A, c.B)) || n.BiCam(s[0], s[1], d.Phong)
                                    || n.Dau.Exists(e => e != d && e.P.GetDistanceTo(u.P) > 0.15 && OsToi(e.P, s[0], s[1]) < 0.3)))) continue;
                                tot = l; dT = d; bT = b; kT = k; gT = g; break;
                            }
                        }
                if (dT == null) break;
                int cha = kT;
                if (gT.GetDistanceTo(bT.Nut[kT].P) > 0.01 && gT.GetDistanceTo(dT.P) > 0.01) { bT.Nut.Add(new OsNut { P = gT, Cha = kT, Phong = dT.Phong }); cha = bT.Nut.Count - 1; }
                bT.Nut.Add(new OsNut { P = dT.P, Cha = cha, Dau = dT.So, Phong = dT.Phong }); dT.Xong = true; sot.Remove(dT);
            }
            kq.Sot = sot;
        }

        // ---------- nguồn ----------

        static void OsNguon(OsNen n, OsMang kq)
        {
            List<OsDoan> nh = OsDoanNhanh(kq).ToList(); List<OsCanh> cs = kq.Canh;
            Dictionary<int, List<double>> chan = new Dictionary<int, List<double>>();
            for (int i = 0; i < cs.Count; i++)
            {
                OsCanh c = cs[i]; List<double> s = nh.Where(d => OsToi(d.A, c.A, c.B) < 0.02 || OsToi(d.B, c.A, c.B) < 0.02).Select(d => c.S(OsToi(d.A, c.A, c.B) < 0.02 ? d.A : d.B)).Concat(new double[] { 0, c.L }).OrderBy(x => x).ToList();
                chan[i] = Enumerable.Range(0, s.Count - 1).Select(k => (s[k] + s[k + 1]) / 2).Concat(new double[] { 0, c.L }).ToList();
                if (kq.HaiDau) chan[i] = new List<double> { 0, c.L };
            }
            Func<Point2d, List<List<Point2d>>, KeyValuePair<double, List<Point2d>>> tim = (s, da) =>
            {
                double tot = double.MaxValue; List<Point2d> dt = null;
                for (int i = 0; i < cs.Count; i++)
                {
                    OsCanh c = cs[i]; double hc = c.S(s);
                    foreach (double x in hc > 0 && hc < c.L && !kq.HaiDau ? chan[i].Concat(new double[] { hc }) : chan[i])
                    {
                        Point2d f = c.Tai(x); if (da.Exists(q => q[q.Count - 1].GetDistanceTo(f) < 0.5)) continue;
                        bool thang = Math.Min(Math.Abs(f.X - s.X), Math.Abs(f.Y - s.Y)) < 0.002;
                        foreach (Point2d g in thang ? new Point2d[] { f } : new Point2d[] { new Point2d(f.X, s.Y), new Point2d(s.X, f.Y) })
                        {
                            List<Point2d> p = new List<Point2d> { s }; if (!thang) p.Add(g); p.Add(f);
                            double l = 0; bool duoc = true;
                            for (int k = 0; k + 1 < p.Count && duoc; k++)
                            {
                                Point2d a = p[k], b = p[k + 1]; l += a.GetDistanceTo(b);
                                duoc = !cs.Exists(e => OsVuong(a, b, e.A, e.B)) && !da.Exists(q => Enumerable.Range(0, q.Count - 1).Any(j => OsVuong(a, b, q[j], q[j + 1]))) && !n.Dau.Exists(d => d.P.GetDistanceTo(f) > 0.01 && OsToi(d.P, a, b) < 0.3);
                                l += 1000 * nh.Count(d => OsVuong(a, b, d.A, d.B)) + (n.BiCam(a, b, -1) ? 100 : 0);
                            }
                            if (duoc && l < tot - 1e-6) { tot = l; dt = p; }
                        }
                    }
                }
                return new KeyValuePair<double, List<Point2d>>(tot, dt);
            };
            double tong = double.MaxValue;
            foreach (int[] tt in n.Nguon.Count == 1 ? new int[][] { new int[] { 0 } } : new int[][] { new int[] { 0, 1 }, new int[] { 1, 0 } })
            {
                List<List<Point2d>> da = new List<List<Point2d>>(); double l = 0;
                foreach (int i in tt) { KeyValuePair<double, List<Point2d>> r = tim(n.Nguon[i], da); if (r.Value == null) { l = double.MaxValue; break; } l += r.Key; da.Add(r.Value); }
                if (l < tong) { tong = l; kq.Nguon = tt[0] == 0 ? da : Enumerable.Reverse(da).ToList(); }
            }
            if (kq.Nguon.Count == 0) throw new System.Exception("không có đường nối từ nguồn " + n.Ke(n.Nguon) + " tới ống chính mà không đè đầu phun, ống chính khác: dời \"nguon\" hoặc khai \"truc\"");
            if (tong >= 1000) n.Bao.Add("đường từ nguồn vào phải cắt ống nhánh, đi khác cao độ hoặc dời \"nguon\": " + n.Ke(kq.Nguon.Select(q => q[0])));
            foreach (List<Point2d> q in kq.Nguon)
                if (Enumerable.Range(0, q.Count - 1).Max(i => q[i].GetDistanceTo(q[i + 1])) < 2.5) n.Bao.Add("ống nguồn ở " + n.O(q[0]) + " không có đoạn thẳng nào tới 2,5 m: không đủ chỗ vẽ cụm van, dời \"nguon\" ra xa hơn");
        }

        // ---------- đồ thị ống chính ----------

        /// Cắt mọi ống chính tại chỗ gặp nhau và chân nguồn: danh sách đoạn {nút, nút}, toạ độ nút.
        static List<int[]> OsCat(List<OsCanh> cs, List<Point2d> them, out List<Point2d> nut)
        {
            List<Point2d> ds = new List<Point2d>(); List<int[]> kq = new List<int[]>();
            Func<Point2d, int> ma = p => { int i = ds.FindIndex(q => q.GetDistanceTo(p) < 0.02); if (i < 0) { ds.Add(p); i = ds.Count - 1; } return i; };
            List<Point2d> dinh = cs.SelectMany(c => new Point2d[] { c.A, c.B }).Concat(them).ToList();
            for (int i = 0; i < cs.Count; i++)
                for (int j = i + 1; j < cs.Count; j++)
                    if (TT_HkCat(cs[i].A, cs[i].B, cs[j].A, cs[j].B, 0.01)) { Vector2d r = cs[i].B - cs[i].A, s = cs[j].B - cs[j].A, w = cs[j].A - cs[i].A; dinh.Add(cs[i].A + r * ((w.X * s.Y - w.Y * s.X) / (r.X * s.Y - r.Y * s.X))); }
            foreach (OsCanh c in cs)
            {
                List<int> t = dinh.Where(p => OsToi(p, c.A, c.B) < 0.02).OrderBy(p => c.S(p)).Select(ma).ToList();
                for (int i = 0; i + 1 < t.Count; i++) if (t[i] != t[i + 1] && !kq.Exists(e => e[0] == t[i] && e[1] == t[i + 1] || e[0] == t[i + 1] && e[1] == t[i])) kq.Add(new int[] { t[i], t[i + 1] });
            }
            nut = ds; return kq;
        }

        static int OsManh(List<int[]> e, int soNut)
        {
            int[] cha = Enumerable.Range(0, soNut).ToArray(); Func<int, int> goc = null; goc = i => cha[i] == i ? i : (cha[i] = goc(cha[i]));
            foreach (int[] x in e) cha[goc(x[0])] = goc(x[1]);
            return Enumerable.Range(0, soNut).Count(i => goc(i) == i);
        }

        // ---------- soát ----------

        static void OsSoat(OsNen n, OsMang kq, List<OsDoan> nh)
        {
            MatBangMp mb = n.Mb;
            if (n.CoVung)
            {
                Dictionary<string, Point2d> cam = new Dictionary<string, Point2d>(); List<Point2d> cot = new List<Point2d>(), tuong = new List<Point2d>(), ngoai = new List<Point2d>();
                Predicate<Vach> coCot = v => v.Kin && v.Loai == LoaiVach.Tuong && v.Vong.Count == 1 && v.Vong[0].Max(q => q[0]) - v.Vong[0].Min(q => q[0]) <= 1.2 && v.Vong[0].Max(q => q[1]) - v.Vong[0].Min(q => q[1]) <= 1.2
                    && Math.Min(v.Vong[0].Max(q => q[0]) - v.Vong[0].Min(q => q[0]), v.Vong[0].Max(q => q[1]) - v.Vong[0].Min(q => q[1])) >= 0.25;
                List<Vach> vc = mb.Vach.Ds.FindAll(coCot), vr = mb.Roi.FindAll(coCot); List<Point2d> rong = new List<Point2d>();
                foreach (OsCanh c in kq.Canh)
                {
                    double tu = 0, ng = 0; double buoc = c.L / Math.Max(1, Math.Ceiling(c.L / OS_DO));
                    foreach (Point2d p in OsRai(c.A, c.B))
                    {
                        string ten = n.Cam(p, -1); if (ten != null && !cam.ContainsKey(ten)) cam[ten] = p;
                        if (vc.Exists(v => PhongMp.TrongDaGiac(v.Vong[0], p.X, p.Y))) cot.Add(p);
                        if (vr.Exists(v => PhongMp.TrongDaGiac(v.Vong[0], p.X, p.Y))) rong.Add(p);
                        tu = mb.Vach.TrongTuong(p.X, p.Y) ? tu + buoc : 0; if (tu > 1 && tu <= 1 + buoc + 1e-9) tuong.Add(p);
                        ng = n.Ngoai(p) && !mb.Vach.TrongTuong(p.X, p.Y, LoaiVach.TatCa) && !mb.Phong.Exists(r => r.ToiRanh(p.X, p.Y) < 0.5) ? ng + buoc : 0; if (ng > 1 && ng <= 1 + buoc + 1e-9) ngoai.Add(p);
                    }
                }
                foreach (KeyValuePair<string, Point2d> c in cam) n.Bao.Add("ống chính đi qua " + c.Key + " ở " + n.O(c.Value));
                if (cot.Count > 0) n.Bao.Add("ống chính đi qua cột: " + n.Ke(cot));
                if (rong.Count > 0) n.Bao.Add("ống chính đi qua hình cỡ cột không tô đặc: " + n.Ke(rong) + "; là cột thì tô hatch SOLID rồi gọi lại để máy né");
                if (tuong.Count > 0) n.Bao.Add("ống chính nằm dọc trong tường: " + n.Ke(tuong));
                if (ngoai.Count > 0) n.Bao.Add("ống chính ra ngoài mọi vùng quá 1 m: " + n.Ke(ngoai));
            }
            List<Point2d> dai = kq.Nhanh.Where(b => b.Nut.Sum(x => x.Dau) > n.So("dau_nhanh_max")).Select(b => b.Nut[0].P).ToList();
            if (dai.Count > 0) n.Bao.Add(dai.Count + " nhánh quá " + n.So("dau_nhanh_max") + " đầu phun (TCVN 7336:2021 5.5.5 không giới hạn, tính thủy lực quyết): " + n.Ke(dai));
            List<Point2d> cat = new List<Point2d>();
            for (int i = 0; i < nh.Count; i++) for (int j = i + 1; j < nh.Count; j++) if ((nh[i].Nhanh != nh[j].Nhanh || nh[i].Nhanh < 0) && OsVuong(nh[i].A, nh[i].B, nh[j].A, nh[j].B)) cat.Add(nh[i].B);
            if (cat.Count > 0) n.Bao.Add("nhánh cắt nhánh: " + n.Ke(cat));
            if (kq.Sot.Count > 0) n.Bao.Add(kq.Sot.Sum(d => d.So) + " đầu phun chưa nối được, xem chua_noi");
        }

        /// Đoạn ống chính cụt (không thuộc vòng nào) gánh quá 10 đầu; cả mạng cụt thì quá khu_nho.
        static void OsCut(OsNen n, OsMang kq, List<OsDoan> nh, List<int[]> e, List<Point2d> nut)
        {
            if (kq.Vong == 0)
            {
                int t = n.Dau.Sum(d => d.So) - kq.Sot.Sum(d => d.So); // một nguồn, không vòng: ống chính gánh mọi đầu đã nối
                if (!kq.HaiDau && t > n.So("khu_nho")) n.Bao.Add("ống chính cụt gánh " + t + " đầu phun, quá " + n.So("khu_nho") + ": khai \"nguon\" hai điểm để nối hai đầu, hoặc \"truc\" khép vòng");
                return;
            }
            List<Point2d> chan = kq.Nguon.ConvertAll(q => q[q.Count - 1]); double[] so = new double[nut.Count]; List<int[]> con = e.ToList();
            Dictionary<int[], int> cua = e.ToDictionary(x => x, x => 0);
            Action<Point2d, double, int> cong = (p, xa, so1) => { int[] x = e.OrderBy(y => OsToi(p, nut[y[0]], nut[y[1]])).First(); if (OsToi(p, nut[x[0]], nut[x[1]]) < xa) cua[x] += so1; };
            foreach (OsDoan d in nh.Where(d => d.Nhanh < 0 || kq.Nhanh[d.Nhanh].Nut[0].P == d.A)) cong(d.A, 0.02, d.N);
            foreach (OsDau d in n.Dau.Where(d => d.Tren)) cong(d.P, OS_TRUNG + 0.01, d.So);
            for (bool doi = true; doi; )
            {
                doi = false;
                for (int i = 0; i < nut.Count; i++)
                {
                    List<int[]> k = con.FindAll(x => x[0] == i || x[1] == i); if (k.Count != 1 || chan.Exists(p => p.GetDistanceTo(nut[i]) < 0.02)) continue;
                    so[k[0][0] == i ? k[0][1] : k[0][0]] += so[i] + cua[k[0]]; con.Remove(k[0]); doi = true;
                    if (so[i] + cua[k[0]] > 10) n.Bao.Add("đoạn ống chính cụt gánh " + (so[i] + cua[k[0]]) + " đầu phun ở " + n.O(nut[i]) + ": nên khép vòng");
                }
            }
        }

        // ---------- thao tác ----------

        static void OpTuyenSpr(GoiSpec g, Dictionary<string, object> o)
        {
            double[] h = HopOp(g, o); if (h == null) throw new System.Exception("tuyen kiểu \"spr\" cần \"hop\" [x1,y1,x2,y2] quanh một tầng");
            List<Point3d> ng = Lay(o, "nguon") == null ? new List<Point3d>() : DsP(g, Lay(o, "nguon"), "nguon");
            if (ng.Count < 1 || ng.Count > 2) throw new System.Exception("tuyen kiểu \"spr\" cần \"nguon\": 1 hoặc 2 điểm [[x,y],...] chỗ ống đứng hoặc chỗ ống vào nhà");
            double cao = Lay(o, "cao_ong") == null ? double.NaN : TT_CaoOp(o, "cao_ong");
            string maDn = LayChu(o, "dn", ""); VatTu vDn = maDn == "" ? null : TimMa(g.Dm, maDn);
            if (maDn != "" && (vDn == null || vDn.loai != "tuyen" || !LaOngNuoc(vDn))) throw new System.Exception("\"dn\" phải là mã ống trong danh mục, vd ONG_DN100: " + maDn);

            int drencher; OsNen n = OsDoc(g, o, h, out drencher); n.Nguon = ng.ConvertAll(p => OsCucBo(n, p)); int tong = n.Dau.Sum(d => d.So);
            if (n.Nguon.Count == 2 && n.Nguon[0].GetDistanceTo(n.Nguon[1]) < 0.3) throw new System.Exception("hai điểm \"nguon\" trùng nhau");
            OsPhuong(n, h);
            if (Lay(o, "qua") != null)
                foreach (Point3d p in DsP(g, Lay(o, "qua"), "qua"))
                {
                    Point2d q = OsCucBo(n, p); int i = n.Mb.PhongTai(q.X, q.Y);
                    if (i < 0) throw new System.Exception("điểm \"qua\" " + n.O(q) + " không nằm trong vùng " + LAYER_VUNG + " nào");
                    if (n.Qua.ContainsKey(i)) throw new System.Exception("hai điểm \"qua\" cùng nằm trong " + n.Mb.Phong[i].Ten + ": mỗi phòng một điểm");
                    n.Qua[i] = q;
                }
            for (int i = 0; i < n.Mb.Phong.Count; i++)
            {
                PhongMp p = n.Mb.Phong[i]; // máy chỉ đoán theo hình thì phải có từ hai cửa mới tin là hành lang
                if (p.LyDoBo == "hành lang bên" || p.LyDoBo == "" && p.HanhLang && (!BtDoanHanhLang(p) || n.Mb.Cua.Count(c => c.Loai != LoaiVach.Kinh && (c.A == i || c.B == i)) >= 2)) n.Hl.Add(i);
            }

            OsMang kq = null;
            if (Lay(o, "truc") != null) kq = OsKhai(n, g, Lay(o, "truc"));
            else if (n.Hl.Count > 0)
            {
                string hong = null;
                try
                {
                    kq = new OsMang { Loi = "hanh_lang", Canh = OsHanhLang(n) }; OsNhanhHoa(n, kq, true);
                    int dat = tong - kq.Sot.Sum(d => d.So) - kq.Nhanh.Select(b => b.Nut.Sum(x => x.Dau)).Where(x => x > n.So("dau_nhanh_max")).Sum();
                    if (dat < 0.9 * tong) hong = "chỉ " + dat + "/" + tong + " đầu phun với tới được vòng trong hành lang bằng nhánh ngắn";
                }
                catch (System.Exception ex) { if (TT_HkPhaiDung(ex, hanChot) || n.Qua.Count > 0) throw; hong = ex.Message; }
                if (hong != null) { kq = null; foreach (OsDau d in n.Dau) d.Xong = false; n.Bao.Add("không đi vòng ống trong hành lang (" + hong + "): đi như gian rộng; muốn khác thì khai \"truc\""); }
            }
            if (kq == null)
            {
                kq = new OsMang { Loi = "gian" }; kq.Canh = OsGian(n, n.Nguon.Count, kq); OsNhanhHoa(n, kq, false);
                if (n.Noc.Count == 0)
                {
                    double a = n.Dau.Max(d => d.P.X) - n.Dau.Min(d => d.P.X), b = n.Dau.Max(d => d.P.Y) - n.Dau.Min(d => d.P.Y);
                    n.Bao.Add("đang coi là mái phẳng: mái dốc thì vẽ nóc bằng thao tác mai rồi gọi lại" + (Math.Max(a, b) < 1.25 * Math.Min(a, b) ? "; lưới đầu phun gần vuông nên chưa chắc đúng phương kèo" : ""));
                }
            }
            OsNguon(n, kq);
            List<OsDoan> nh = OsDoanNhanh(kq).ToList(); List<Point2d> nut; List<int[]> e = OsCat(kq.Canh, kq.Nguon.ConvertAll(q => q[q.Count - 1]), out nut);
            kq.Vong = e.Count - nut.Count + OsManh(e, nut.Count);
            OsSoat(n, kq, nh); OsCut(n, kq, nh, e, nut);
            if (drencher > 0) n.Bao.Add(drencher + " đầu phun hở SPR_DRENCHER không nối vào mạng sprinkler");
            if (tong > n.So("toi_da_cum")) n.Bao.Add(tong + " đầu phun, quá " + n.So("toi_da_cum") + " đầu một cụm van (TCVN 7336:2021 5.2.3" + (tong > n.So("toi_da_cum_ctdc") ? "; quá cả " : "; tới ") + n.So("toi_da_cum_ctdc") + " khi có công tắc dòng chảy từng vùng hoặc đầu phun có giám sát): chia tầng cho nhiều cụm");
            if (n.Nguon.Count == 1) n.Bao.Add("mới có một đường cấp: cụm van phải có 02 đường cấp (TCVN 7336:2021 5.2.24), khai \"nguon\" hai điểm");

            // Cỡ ống
            string tenMuc; List<KeyValuePair<string, int>> bang = BangDn("Den05", out tenMuc); HashSet<string> thay = new HashSet<string>();
            if (vDn == null)
            {
                if (kq.Vong > 0 || kq.HaiDau)
                {
                    IList dong = DS(Lay(n.Ts, "ong_chinh"), "ong_chinh"); IList chon = dong.Cast<IList>().First(x => x[0] == null || tong <= D(x[0]));
                    vDn = TimMa(g.Dm, Convert.ToString(chon[1])); if (vDn == null) throw new System.Exception("ong_nhanh_dn.json: mã ống chính " + chon[1] + " không có trong vat_tu.json");
                }
                else vDn = MaDn(g.Dm, bang, tong, thay);
            }
            Func<VatTu, int> bac = v => bang.FindIndex(x => x.Key == v.ma); int bChinh = bac(vDn);
            List<VatTu> cua = nh.ConvertAll(d => { VatTu v = MaDn(g.Dm, bang, d.N, thay); return bChinh >= 0 && bac(v) > bChinh ? vDn : v; });
            n.Bao.AddRange(thay); n.Bao.Add("cỡ ống là sơ bộ theo số đầu phun, chờ tính thủy lực");
            KiemEsc();

            Dictionary<string, object> ra = OsVe(n, kq, nh, cua, vDn, cao, e, nut, h);
            ra["kieu"] = "spr"; ra["loi"] = kq.Loi; ra["dau"] = tong; ra["nhanh"] = kq.Nhanh.Count + (kq.Gop.Count > 0 ? n.Qua.Count : 0); ra["vong"] = kq.Vong;
            ra["ong_chinh"] = kq.Canh.Select(c => new double[][] { n.Bt.Ra2(c.A.X, c.A.Y), n.Bt.Ra2(c.B.X, c.B.Y) }).ToArray();
            ra["chua_noi"] = kq.Sot.Select(d => n.Bt.Ra2(d.P.X, d.P.Y)).ToArray(); ra["canh_bao"] = n.Bao.ToArray();
            g.KqTuyen.Add(ra);
        }

        /// "truc": một đường [[x,y],...] hoặc nhiều đường [[[x,y],...],...].
        static OsMang OsKhai(OsNen n, GoiSpec g, object truc)
        {
            IList l = DS(truc, "truc"); IList d0 = l.Count > 0 ? l[0] as IList : null; OsMang kq = new OsMang { Loi = "khai" };
            foreach (object x in d0 != null && d0.Count > 0 && d0[0] is IList ? l.Cast<object>() : new object[] { truc })
            {
                List<Point2d> p = DsP(g, x, "truc").ConvertAll(q => OsCucBo(n, q)); if (p.Count < 2) throw new System.Exception("\"truc\": mỗi đường ống chính cần từ 2 điểm");
                for (int i = 0; i + 1 < p.Count; i++) if (p[i].GetDistanceTo(p[i + 1]) > 0.01) kq.Canh.Add(new OsCanh { A = p[i], B = p[i + 1] });
            }
            if (kq.Canh.Count == 0) throw new System.Exception("\"truc\": các điểm trùng nhau");
            List<Point2d> nut; List<int[]> e = OsCat(kq.Canh, new List<Point2d>(), out nut);
            if (OsManh(e, nut.Count) > 1) throw new System.Exception("các đường \"truc\" rời nhau: nối chúng thành một mạng rồi gọi lại");
            kq.HaiDau = kq.Canh.Count == 1 && n.Nguon.Count == 2;
            double trong = kq.Canh.Sum(c => c.L * OsRai(c.A, c.B).Average(p => n.Hl.Contains(n.Mb.PhongTai(p.X, p.Y)) ? 1.0 : 0)), dai = kq.Canh.Sum(c => c.L);
            if (n.Noc.Count == 0) { OsCanh c = kq.Canh.OrderByDescending(x => Math.Round(x.L, 2)).First(); n.Doc = !OsNgang(c.A, c.B); }
            OsNhanhHoa(n, kq, n.CoVung && trong >= 0.8 * dai);
            return kq;
        }

        // ---------- vẽ ----------

        /// Chỗ trống cho chữ và mũi tên: hộp {x0, y0, x1, y1} đã có trên bản vẽ và vừa vẽ.
        class OsCho
        {
            public List<double[]> Hop = new List<double[]>(), Tuong = new List<double[]>(), Cua = new List<double[]>(); // Tuong: biên phòng, chỉ đè khi hết chỗ. Cua: ô cửa và cánh cửa, không đè
            static bool Trong(double[] h, List<double[]> ds) { return !ds.Exists(k => h[0] < k[2] && k[0] < h[2] && h[1] < k[3] && k[1] < h[3]); }
            /// Góc chữ dọc theo u (radian) để người xem đọc xuôi: không lộn ngược trên khung nhìn đang xoay.
            public double Goc(Vector2d u) { return GocDoc(Math.Abs(u.X) >= Math.Abs(u.Y) ? 0 : Math.PI / 2); }
            /// Đặt hình dài w (dọc ống), cao c, tâm cách tim ống lech, quanh chỗ cách a một khoảng s, trượt tối đa truot. deTuong: cho đè biên phòng. Trả tâm, null = không chỗ nào trống.
            public Point2d? Dat(Point2d a, Vector2d u, double s, double truot, double w, double c, double lech, bool deTuong)
            {
                double g = Goc(u); Vector2d v = new Vector2d(-Math.Sin(g), Math.Cos(g)); bool ngang = Math.Abs(v.Y) > 0.5; // v: phía trên dòng chữ
                for (double t = 0; t <= truot + 1e-9; t += 0.15)
                    foreach (int phia in new int[] { 1, -1 })
                        foreach (int z in t == 0 ? new int[] { 1 } : new int[] { 1, -1 })
                        {
                            Point2d p = a + u * (s + z * t) + v * (phia * lech); double x = (ngang ? w : c) / 2, y = (ngang ? c : w) / 2; double[] h = { p.X - x, p.Y - y, p.X + x, p.Y + y };
                            if (!Trong(h, Hop) || !Trong(h, Cua) || !deTuong && !Trong(h, Tuong)) continue;
                            Hop.Add(h); return p;
                        }
                return null;
            }
        }

        /// Mạng cũ của máy trong h. Nhóm chép (tâm lệch đi) tới 3 nét, hoặc tới nửa số nét gốc, là của người dùng: giữ, báo chỗ.
        static HashSet<ObjectId> OsCu(OsNen n, double[] h, List<Point2d[]> moi)
        {
            List<KeyValuePair<Entity, string>> ds = new List<KeyValuePair<Entity, string>>();
            foreach (ObjectId id in n.G.Ms)
            {
                Entity t = n.G.Tr.GetObject(id, OpenMode.ForRead) as Entity; if (t == null) continue;
                using (ResultBuffer rb = t.GetXDataForApplication(OS_DAU))
                {
                    if (rb == null) continue;
                    TypedValue[] v = rb.AsArray(); Point3d c = (Point3d)v[1].Value;
                    if (TT_HkTrong(h, new Point2d(c.X, c.Y))) ds.Add(new KeyValuePair<Entity, string>(t, (string)v[2].Value == t.Handle.ToString() ? "" : Math.Round(c.X * n.Mb.M, 2) + ";" + Math.Round(c.Y * n.Mb.M, 2)));
                }
            }
            int goc = ds.Count(x => x.Value == "");
            Func<Entity, bool> phu = t => // mảnh BREAK, bản chép nằm trọn trên ống mới
            {
                Polyline pl = t as Polyline; if (pl == null) return false; List<Point2d> d = DinhPl(pl).ConvertAll(p => OsCucBo(n, new Point3d(p.X, p.Y, 0)));
                return Enumerable.Range(0, d.Count - 1).All(i => moi.Exists(x => OsToi(d[i], x[0], x[1]) < 0.03 && OsToi(d[i + 1], x[0], x[1]) < 0.03));
            };
            ILookup<bool, Entity> chia = ds.GroupBy(x => x.Value).SelectMany(x => x.Select(y => new { Cu = x.Key == "" || x.Count() > Math.Max(3, goc / 2) || phu(y.Key), y.Key })).ToLookup(x => x.Cu, x => x.Key);
            if (chia[false].Any()) n.Bao.Add(chia[false].Count() + " nét chép lẻ từ mạng của máy được giữ lại, thừa thì xoá tay: " + n.Ke(chia[false].Select(t => OsCucBo(n, HopBao(t).HasValue ? HopBao(t).Value.MinPoint : Point3d.Origin))));
            return new HashSet<ObjectId>(chia[true].Select(t => t.ObjectId));
        }

        static Dictionary<string, object> OsVe(OsNen n, OsMang kq, List<OsDoan> nh, List<VatTu> cua, VatTu chinh, double caoOng, List<int[]> e, List<Point2d> nut, double[] h)
        {
            GoiSpec g = n.G; double m = n.Mb.M; Point3d tam = new Point3d((h[0] + h[2]) / 2, (h[1] + h[3]) / 2, 0);
            Func<Point2d, Point3d> wcs = p => { double[] w = n.Bt.Wcs(p.X, p.Y); return new Point3d(w[0], w[1], 0); };
            List<Point2d[]> moi = kq.Canh.Select(c => new Point2d[] { c.A, c.B }).Concat(nh.Select(d => new Point2d[] { d.A, d.B })).Concat(kq.Nguon.SelectMany(q => Enumerable.Range(0, q.Count - 1).Select(i => new Point2d[] { q[i], q[i + 1] }))).ToList();
            bool theoOng = false; HashSet<ObjectId> cu = OsCu(n, h, moi); List<Entity> conLai = new List<Entity>(); OsCho cho = new OsCho(); HashSet<string> lopOng = new HashSet<string>(g.Dm.vat_tu.Where(LaOngNuoc).Select(v => CaiDat.TenLop(v.ma)), StringComparer.OrdinalIgnoreCase);
            foreach (ObjectId id in g.Ms)
            {
                Entity t = g.Tr.GetObject(id, OpenMode.ForRead) as Entity; if (t == null || cu.Contains(id)) continue;
                bool ong = lopOng.Contains(t.Layer) && (t is Polyline || t is Line);
                if (!ong && !(t is DBText) && !(t is MText) && !(t is Dimension) && !(t is BlockReference && CaiDat.LopPlugin(t.Layer))) continue;
                Extents3d? b = t is MText ? GomKl.KL_HopChu(t) : HopBao(t); Dimension kt = t as Dimension;
                if (!b.HasValue && kt != null) { t.UpgradeOpen(); kt.RecomputeDimensionBlock(true); b = HopBao(t); } // kích thước vừa vẽ trong cùng gói chưa có hình
                if (!b.HasValue || b.Value.MaxPoint.X < h[0] || b.Value.MinPoint.X > h[2] || b.Value.MaxPoint.Y < h[1] || b.Value.MinPoint.Y > h[3]) continue;
                theoOng |= TT_DocXData(t).Keys.Any(q => q == HN_DAU || q == CV_DAU);
                if (ong) { conLai.Add(t); continue; }
                Point2d p0 = OsCucBo(n, b.Value.MinPoint), p1 = OsCucBo(n, b.Value.MaxPoint);
                if (kt != null) { Point2d c = OsCucBo(n, kt.TextPosition); p0 = new Point2d(c.X - 0.3, c.Y - 0.3); p1 = new Point2d(c.X + 0.3, c.Y + 0.3); }
                else if (t is BlockReference && Math.Max(p1.X - p0.X, p1.Y - p0.Y) > 3) continue;
                cho.Hop.Add(new double[] { p0.X, p0.Y, p1.X, p1.Y });
            }
            foreach (CuaMp c in n.Mb.Cua.Where(c => c.Loai == LoaiVach.Cua))
            {
                double r = c.Rong / 2, vx = -c.Uy, vy = c.Ux, t0 = -0.15, t1 = 0.15; // ô cửa, cộng nửa quạt cánh ở phía cánh mở
                foreach (int s in new int[] { 1, -1 }) if (c.MoVe != -2 && n.Mb.PhongTai(c.X + s * vx * (r + 0.3), c.Y + s * vy * (r + 0.3)) == c.MoVe) { if (s > 0) t1 = 2 * r; else t0 = -2 * r; }
                double[] xs = new double[] { -r, r }.SelectMany(a => new double[] { t0, t1 }.Select(b => c.X + a * c.Ux + b * vx)).ToArray(), ys = new double[] { -r, r }.SelectMany(a => new double[] { t0, t1 }.Select(b => c.Y + a * c.Uy + b * vy)).ToArray();
                cho.Cua.Add(new double[] { xs.Min(), ys.Min(), xs.Max(), ys.Max() });
            }
            foreach (PhongMp p in n.Mb.Phong) for (int i = 0; i < p.Bien.Count; i++)
                { double[] a = p.Bien[i], b = p.Bien[(i + 1) % p.Bien.Count]; if (Math.Min(Math.Abs(a[0] - b[0]), Math.Abs(a[1] - b[1])) < 0.1) cho.Tuong.Add(new double[] { Math.Min(a[0], b[0]), Math.Min(a[1], b[1]), Math.Max(a[0], b[0]), Math.Max(a[1], b[1]) }); }
            foreach (BtKhoi q in HnCot(g, h, m, 0, 0)) { Point2d a = OsCucBo(n, new Point3d((q.X - q.A) / m, (q.Y - q.B) / m, 0)), b = OsCucBo(n, new Point3d((q.X + q.A) / m, (q.Y + q.B) / m, 0)); cho.Tuong.Add(new double[] { Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y) }); }
            List<Point2d> cham = new List<Point2d>();
            foreach (Entity t in conLai)
            {
                List<Point2d> d = t is Line ? new List<Point2d> { OsCucBo(n, ((Line)t).StartPoint), OsCucBo(n, ((Line)t).EndPoint) } : DinhPl((Polyline)t).ConvertAll(p => OsCucBo(n, new Point3d(p.X, p.Y, 0)));
                for (int i = 0; i + 1 < d.Count; i++) { Point2d[] s = moi.Find(x => OsVuong(x[0], x[1], d[i], d[i + 1])); if (s != null) cham.Add(d[i]); }
            }
            if (cham.Count > 0) n.Bao.Add("ống có sẵn trên bản vẽ cắt hoặc đè ống mới, máy không xoá: " + n.Ke(cham));
            if (theoOng) n.Bao.Add("đã có tủ họng, cụm van vẽ theo mạng ống cũ: gọi lại hong_nuoc rồi cum_van");
            TT_XoaMoKhoa(g.Tr, cu.ToList()); g.Xoa += cu.Count; DangKyAppDam(g.Db, g.Tr, OS_DAU);

            Action<Entity> dauXd = t => { using (ResultBuffer rb = new ResultBuffer(new TypedValue((int)DxfCode.ExtendedDataRegAppName, OS_DAU), new TypedValue((int)DxfCode.ExtendedDataWorldXCoordinate, tam), new TypedValue((int)DxfCode.ExtendedDataAsciiString, t.Handle.ToString()))) t.XData = rb; };
            SortedDictionary<int, double> dai = new SortedDictionary<int, double>(); Func<VatTu, int> dn = v => int.Parse(v.ma.Substring(6), CultureInfo.InvariantCulture);
            Action<VatTu, IList<Point2d>> ve = (v, ps) =>
            {
                Polyline pl = TaoPline(ps.Select(wcs).ToList(), false, DamBaoLopDay(g.Db, g.Tr, CaiDat.TenLop(v.ma))); Them(g, pl); dauXd(pl);
                double l; dai.TryGetValue(dn(v), out l); dai[dn(v)] = l + pl.Length * m;
            };
            foreach (OsCanh c in kq.Canh) ve(chinh, new Point2d[] { c.A, c.B });
            foreach (List<Point2d> q in kq.Nguon) ve(chinh, q);
            for (int i = 0; i < nh.Count; i++) ve(cua[i], new Point2d[] { nh[i].A, nh[i].B });
            foreach (Point2d[] s in moi) cho.Hop.Add(new double[] { Math.Min(s[0].X, s[1].X) - 0.02, Math.Min(s[0].Y, s[1].Y) - 0.02, Math.Max(s[0].X, s[1].X) + 0.02, Math.Max(s[0].Y, s[1].Y) + 0.02 });

            // Mũi tên chiều nước, số 1: nguồn, rồi mỗi ống chính ở phần tư gần nguồn
            double k = 0.001 / m; int bo = 0; VatTu mui = TimMa(g.Dm, "NUOC_MUI_TEN");
            Action<Point2d, Point2d, double> muiTen = (a, b, cho1) =>
            {
                double l = a.GetDistanceTo(b); if (l < 0.8) return; Vector2d u = (b - a) / l;
                double s = Math.Max(0.4, l * cho1), truot = Math.Min(3, l / 4 - 0.2);
                Point2d? p = cho.Dat(a, u, s, truot, 0.6, 0.46, 0.35, false) ?? cho.Dat(a, u, s, truot, 0.6, 0.46, 0.35, true); if (!p.HasValue) { bo++; return; }
                BlockReference r = (BlockReference)g.Tr.GetObject(ChenThietBi(g.Db, g.Tr, mui, wcs(p.Value), k, Math.Atan2(u.Y, u.X)), OpenMode.ForWrite); dauXd(r); g.Ve++; MoHop(g, new Extents3d(r.Position, r.Position));
            };
            foreach (List<Point2d> q in kq.Nguon) { int i = Enumerable.Range(0, q.Count - 1).OrderByDescending(j => q[j].GetDistanceTo(q[j + 1])).First(); muiTen(q[i], q[i + 1], 0.75); } // đầu ống nguồn dành chỗ cho cụm van
            double[] xa = nut.Select(p => kq.Nguon.Exists(q => q[q.Count - 1].GetDistanceTo(p) < 0.02) ? 0 : double.MaxValue).ToArray();
            for (bool doi = true; doi; ) { doi = false; foreach (int[] s in e) foreach (int z in new int[] { 0, 1 }) { double l = xa[s[z]] + nut[s[0]].GetDistanceTo(nut[s[1]]); if (xa[s[z]] < double.MaxValue && l < xa[s[1 - z]] - 1e-6) { xa[s[1 - z]] = l; doi = true; } } }
            foreach (OsCanh c in kq.Canh)
                foreach (IGrouping<bool, int[]> s in e.Where(x => OsToi(nut[x[0]], c.A, c.B) < 0.02 && OsToi(nut[x[1]], c.A, c.B) < 0.02).GroupBy(x => xa[x[0]] <= xa[x[1]] == c.S(nut[x[0]]) < c.S(nut[x[1]])))
                {
                    int[] x = s.OrderBy(y => Math.Min(xa[y[0]], xa[y[1]])).First(); bool xuoi = xa[x[0]] <= xa[x[1]]; muiTen(nut[x[xuoi ? 0 : 1]], nut[x[xuoi ? 1 : 0]], 0.25);
                }

            // Chữ cỡ ống
            double co = LaySo(NhomKyHieu("chu"), "cao", 250) * 0.001; ObjectId lop = DamBaoLayer(g.Db, g.Tr, LAYER_NHAN, 7); string cb; HangB2 hang = Bang7336.OngTheoDn("khi_nuoc", dn(chinh), out cb);
            string bop = double.IsNaN(caoOng) || hang == null ? null : "BOP " + (caoOng - hang.Od / 2000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture);
            Func<double, string, bool> ngan = (l, t) => l < 1.5 * t.Split('\n').Max(x => x.Length) * co * 0.88; // nhịp ngắn: không ghi, layer vẫn nói cỡ ống
            Func<Point2d, Point2d, double, double, string, bool, bool> chu = (a, b, s, truot, t, deTuong) =>
            {
                string[] dong = t.Split('\n'); double w = dong.Max(x => x.Length) * co * 0.88, c = co * (1 + 1.67 * (dong.Length - 1)), l = a.GetDistanceTo(b); Vector2d u = (b - a) / l;
                if (truot > 0 && ngan(l, t)) return ngan(l, dong[0]); // chỉ thiếu chỗ cho dòng BOP thì để thử lại một dòng. truot = 0: ghi cả ở nhịp ngắn
                Point2d? p = truot > 0 ? cho.Dat(a, u, s, Math.Min(truot, (l - w) / 2), w, c, c / 2 + 0.35 * co, deTuong) : new double[] { 0, 0.2, 0.4 }.Select(x => cho.Dat(a, u, s, 0.3, w, c, c / 2 + 0.35 * co + x, deTuong)).FirstOrDefault(x => x.HasValue); if (!p.HasValue) return false;
                MText x2 = TaoChu(g, wcs(p.Value), t, co / m, cho.Goc(u) * 180 / Math.PI, true, lop); Them(g, x2); dauXd(x2); return true;
            };
            int thieu = 0; string cChinh = chinh.ma.Substring(4) + (bop == null ? "" : "\n" + bop);
            foreach (Point2d[] s in kq.Canh.Select(c => new Point2d[] { c.A, c.B }).Concat(kq.Nguon.SelectMany(q => Enumerable.Range(0, q.Count - 1).Select(i => new Point2d[] { q[i], q[i + 1] }))))
            {
                double l = s[0].GetDistanceTo(s[1]); int so = Math.Max(1, (int)Math.Round(l / n.So("nhan_chinh")));
                for (int i = 0; i < so; i++) // đủ hai dòng; chật thì chỉ cỡ ống; rồi mới đè lên tường
                    if (!new bool[] { false, true }.Any(de => new string[] { cChinh, chinh.ma.Substring(4) }.Any(x => { if (!chu(s[0], s[1], (i + 0.5) * l / so, l / so / 2 - 1, x, de)) return false; if (bop != null && x != cChinh) thieu++; return true; }))) bo++;
            }
            // Nhịp nhánh: ghi chỗ không đè tường trước; nhịp còn lại mà nhánh đã có chữ cùng cỡ thì thôi, chưa có thì mới đè lên tường, rồi mới ghi cạnh nhịp ngắn hơn chữ
            HashSet<string> coChu = new HashSet<string>(); Func<int, string> khoaChu = i => nh[i].Nhanh < 0 ? "gop" + i : nh[i].Nhanh + cua[i].ma;
            foreach (bool de in new bool[] { false, true })
                for (int i = 0; i < nh.Count; i++)
                {
                    if (de && coChu.Contains(khoaChu(i))) continue;
                    double l = nh[i].A.GetDistanceTo(nh[i].B); string t = cua[i].ma.Substring(4); if (ngan(l, t)) continue;
                    if (chu(nh[i].A, nh[i].B, l / 2, l, t, de)) coChu.Add(khoaChu(i)); else if (de) bo++;
                }
            foreach (IGrouping<string, int> x in Enumerable.Range(0, nh.Count).Where(i => nh[i].Nhanh >= 0 && !coChu.Contains(khoaChu(i))).GroupBy(khoaChu).ToList())
            {
                List<int> dai2 = x.Where(i => ngan(nh[i].A.GetDistanceTo(nh[i].B), cua[i].ma.Substring(4))).OrderByDescending(i => nh[i].A.GetDistanceTo(nh[i].B)).ToList();
                if (dai2.Count == x.Count() && !new bool[] { false, true }.Any(de => dai2.Exists(i => chu(nh[i].A, nh[i].B, nh[i].A.GetDistanceTo(nh[i].B) / 2, 0, cua[i].ma.Substring(4), de)))) bo++;
            }
            if (thieu > 0) n.Bao.Add(thieu + " chữ ống chính chỉ ghi cỡ, không đủ chỗ cho dòng " + bop);
            if (bo > 0) n.Bao.Add(bo + " chữ cỡ ống, mũi tên không ghi vì hết chỗ trống (đè chữ, ký hiệu có sẵn); layer ống vẫn đúng cỡ");
            return new Dictionary<string, object> { { "m", dai.ToDictionary(x => "DN" + x.Key, x => (object)Math.Round(x.Value, 2)) }, { "thay", cu.Count } };
        }
    }
}
