// Nền chung của thao tác spec chuong_nut_den (09_PCCC/02_BAO_CHAY), hong_nuoc (09_PCCC/03_CHUA_CHAY) và den_exit (17_DO_ROI_SU_CO): tìm cửa, lối ra của tầng, quãng đường đi qua nhiều phòng,
// gắn ký hiệu sát mặt tường cạnh cửa. Mặt bằng đọc bằng TT_MpQuet, toạ độ mét cục bộ như MatBangMp. Trị số ở 03_DU_LIEU/bo_tri_chuong_exit.json. C# 5.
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
using TKPCCC.TinhToan.DoRoi;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC
{
    public partial class Lenh
    {
        const double BT_BUOC = 0.05, BT_HO = 0.05;   // m: bước dò dọc tường; khe giữa hai ký hiệu
        const double BT_NUA = 0.25;                  // m: nửa cỡ ký hiệu có sẵn trên bản vẽ
        const double BT_TRUOC_CUA = 0.5;             // m: khoảng trước và sau tim ô cửa phải để trống
        const double BT_CUA = 1;                     // m: bề rộng lấy cho một cửa không đọc được cánh trong ô rộng
        const double BT_KHUON = 0.2;                 // m: ô rộng hơn cụm cánh không quá thế là khuôn cửa, không phải còn tấm kính bên cạnh
        const double BT_CANH_HEP = 0.65;             // m: cánh lớn nhất hẹp hơn thế có khi là cửa sổ mở quay: chưa chắc là cửa đi
        const double BT_DAU_TUONG = 0.05;            // m: nửa bề ngang mảng tường, cột hẹp nhất còn gắn được thiết bị

        // ---------- trị số ----------
        static Dictionary<string, object> btDl;

        static void BtNapDuLieu()
        {
            string f = Path.Combine(ThuMuc, "bo_tri_chuong_exit.json");
            if (!File.Exists(f)) throw new System.Exception("thiếu file bo_tri_chuong_exit.json cạnh DLL: chạy lại build.bat");
            btDl = (Dictionary<string, object>)new JavaScriptSerializer().DeserializeObject(File.ReadAllText(f, Encoding.UTF8));
        }
        static object BtTri(string khoa)
        {
            Dictionary<string, object> d = Lay(btDl, khoa) as Dictionary<string, object>;
            if (d == null || Lay(d, "tri") == null) throw new System.Exception("bo_tri_chuong_exit.json thiếu \"" + khoa + "\"");
            return Lay(d, "tri");
        }
        static double BtSo(string khoa) { return D(BtTri(khoa)); }
        static string BtCanCu(string khoa) { return LayChu((Dictionary<string, object>)btDl[khoa], "can_cu", "đề xuất"); }
        static bool BtKhopTen(string ten, string khoa)
        {
            string t = Regex.Replace(ChuVn.BoDau(ten).ToLowerInvariant(), "[^a-z0-9]+", " ");
            return ((IList)BtTri(khoa)).Cast<string>().Any(k => Regex.IsMatch(t, @"\b" + k + @"\b"));
        }

        /// Mã block các thao tác có thể chèn: Spec.cs nạp thư viện trước khi mở transaction vẽ.
        static IEnumerable<string> BtMa(Dictionary<string, object> o)
        {
            if (Lay(o, "loi_ra") == null) return new string[0];
            if (LayChu(o, "op", "") == "hong_nuoc") return new string[] { HN_TU };
            if (LayChu(o, "op", "") == "binh") return BI_MA;
            return LayChu(o, "op", "") == "den_exit" ? new string[] { EX_CUA, EX_HUONG, EX_SUCO, EX_SODO }
                : new string[] { LayChu(o, "ma", "BC_NUTAN"), LayChu(o, "ma_chuong", "BC_COI_DEN"), LayChu(o, "ma_chuong_phong", "BC_CHUONG"), LayChu(o, "ma_den", "BC_CHI_THI") };
        }

        // ---------- kiểu dữ liệu ----------
        /// Ký hiệu của một mã: hộp nét của block, m; Chu = có chữ nên phải đọc được, không được lộn ngược.
        class BtCo { public string Ma; public VatTu V; public double X0, Y0, X1, Y1; public bool Chu; public double A { get { return (X1 - X0) / 2; } } public double B { get { return (Y1 - Y0) / 2; } } }

        /// Hình chữ nhật xoay: tâm, phương dọc tường, nửa dài dọc tường, nửa dài vuông góc.
        class BtKhoi { public double X, Y, Ux, Uy, A, B; public string T = ""; }

        /// Một thiết bị đặt mới, hoặc đã có trên bản vẽ (CoSan). X, Y: điểm chèn; Fx, Fy: điểm trên mặt tường sau lưng; Nx, Ny: hướng vào phòng.
        class BtDo { public string Ma; public BtCo Co; public double X, Y, Goc, Fx, Fy, Nx, Ny; public BtKhoi K; public string LyDo = "", CanCu = "", Bien = "", Nhac = ""; public int Phong; public bool CoSan; }

        /// Một cánh cửa: bản lề H, đầu cánh lúc đang vẽ mở M, đầu cánh lúc đóng D.
        class BtLa
        {
            public double Hx, Hy, Mx, My, Dx, Dy; public double R { get { return Math.Sqrt((Dx - Hx) * (Dx - Hx) + (Dy - Hy) * (Dy - Hy)); } }
            /// Cách nét cánh đang mở, m.
            public double ToiMo(double x, double y) { double r = Math.Sqrt((Mx - Hx) * (Mx - Hx) + (My - Hy) * (My - Hy)); return BtToiDoan((Hx + Mx) / 2, (Hy + My) / 2, (Mx - Hx) / r, (My - Hy) / r, r / 2, x, y); }
            public bool O(CuaMp c) { double x = (Hx + Dx) / 2 - c.X, y = (Hy + Dy) / 2 - c.Y; return Math.Abs((Dx - Hx) * c.Uy - (Dy - Hy) * c.Ux) < 0.34 * R && Math.Abs(x * c.Ux + y * c.Uy) < c.Rong / 2 && Math.Abs(x * c.Uy - y * c.Ux) < 0.35; }
        }

        /// Lối ra của tầng. Trong: phòng phía người đi tới. Lech: m từ giữa ô dọc theo ô tới cửa thật (ô là cả mặt kính mà cửa chỉ là một cánh). P: {x, y, phòng, phương dọc cửa x, y, nửa bề rộng lối đi}.
        class BtLoiRa { public CuaMp C; public double Lech; public int Trong; public string Loai, LyDo; public bool Chac; public string Noi { get { return "lối ra" + (Loai == "buồng thang" ? " vào buồng thang" : Loai == "ra ngoài" ? " ngoài nhà" : ""); } } public double[] P { get { return new double[] { C.X + C.Ux * Lech, C.Y + C.Uy * Lech, Trong, C.Ux, C.Uy, Math.Min(C.Rong, BT_CUA) / 2 }; } } }

        class BtNen
        {
            public GoiSpec G; public MatBangMp Mb; public BtDuong Duong;
            public bool TangTret;                      // tên mặt bằng nói chắc là tầng trệt: chỉ khi đó cửa ra chỗ trống mới chắc là lối ra, không phải ban công
            public List<BtLoiRa> Ra = new List<BtLoiRa>();
            public List<BtDo> Dat = new List<BtDo>();
            public List<BtKhoi> Chan = new List<BtKhoi>(), Chu = new List<BtKhoi>(), Canh = new List<BtKhoi>();
            public List<string> Bao = new List<string>();
            public CoVach Net;                         // nét vẽ trên layer tường, kính, lan can (BtGomNet); lan can ghi loại LoMo: chắn lối đi, không gắn được thiết bị
            public CoVach Thuong;                      // nét liền còn lại, trên layer cửa (Cua) và layer khác (LoMo): chỉ để biết trong bề dày tường có cửa sổ vẽ ba, bốn nét
            public List<double[]> Roi = new List<double[]>(); // {x1, y1, x2, y2} nét trên layer khác: nằm dọc giữa hai vùng lối đi thì coi là vách
            public List<BtLa> La = new List<BtLa>();   // cánh cửa đọc từ ký hiệu cung + nét cánh
            public HashSet<CuaMp> VachDon = new HashSet<CuaMp>(); // "cửa" chỉ có nét đơn trên layer tường, kính, không có ký hiệu cánh: không đi qua được
            public CoVach To;                          // tường, cột có tô hatch
            public CoVach Ngan;                        // nét của Net (tường, kính, lan can), trừ cánh cửa đang mở: vách vẽ một nét chắn giữa hai chỗ
            public Dictionary<int, List<double[]>> Vien = new Dictionary<int, List<double[]>>();
            public double[] Wcs(double x, double y) { return new double[] { (x + Mb.GocX) / Mb.M, (y + Mb.GocY) / Mb.M }; }
            /// Toạ độ trả về trong kết quả: trừ "goc" của gói như mọi thao tác, tròn tới 1 mm.
            public double[] Ra2(double x, double y) { double[] w = Wcs(x, y); int le = Math.Max(0, (int)Math.Ceiling(Math.Log10(Mb.M / 0.001) - 1e-6)); return new double[] { Math.Round(w[0] - G.Gx, le), Math.Round(w[1] - G.Gy, le) }; }
            public string O(double x, double y) { double[] r = Ra2(x, y); return "[" + r[0].ToString(CultureInfo.InvariantCulture) + "," + r[1].ToString(CultureInfo.InvariantCulture) + "]"; }
            public void Them(BtDo d) { Dat.Add(d); if (!d.CoSan) Chan.Add(d.K); if (d.Nhac != "") Bao.Add(d.Ma + " " + O(d.X, d.Y) + " " + d.Nhac); }
        }

        // ---------- quét ----------
        /// Mọi tầng trong "hop", mỗi tầng một BtNen. Chưa có vùng thì báo lỗi, không tự vẽ vùng.
        static List<BtNen> BtQuet(GoiSpec g, Dictionary<string, object> o)
        {
            BtNapDuLieu();
            double[] h = HopOp(g, o);
            if (h == null) throw new System.Exception("cần \"hop\" [x1,y1,x2,y2] quanh mặt bằng");
            double m = HeSoMet(g.Db);
            List<string> thieu = TT_HkTachTang(g.Db, h, m).Where(t => TT_MpDocVung(g.Db, t.H).Count == 0).Select(t => t.Ten).ToList();
            if (thieu.Count > 0)
                throw new System.Exception("trong \"hop\"" + string.Concat(thieu.Where(t => t != "").Select(t => ", tầng " + t)) + " chưa có vùng " + LAYER_VUNG + ": chạy rai_phong (vẽ vùng, soát ranh) trước rồi gọi lại");
            List<string> luuY = new List<string>();
            List<MatBangMp> ds = TT_MpQuet(g.Doc, h, luuY);
            TT_MpThietBi(g.Doc, ds, ma => true, luuY);
            if (Lay(o, "la_phong") != null)
                foreach (Point3d p in DsP(g, Lay(o, "la_phong"), "la_phong"))
                {
                    PhongMp q = ds.Where(x => TT_HkTrong(x.H, new Point2d(p.X, p.Y))).Select(x => { int i = x.PhongTai(p.X * m - x.GocX, p.Y * m - x.GocY); return i < 0 ? null : x.Phong[i]; }).FirstOrDefault();
                    string noi = "la_phong [" + Math.Round(p.X - g.Gx, 3).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(p.Y - g.Gy, 3).ToString(CultureInfo.InvariantCulture) + "]";
                    if (q == null) throw new System.Exception(noi + " không nằm trong vùng nào");
                    if (BtDoanHanhLang(q)) { q.HanhLang = false; q.Ten = Regex.Replace(q.Ten, BT_TEN_DOAN, "Vùng $1"); }
                    if (BtLoiDi(q)) throw new System.Exception(noi + " là " + q.Ten + " theo chữ ghi trên bản vẽ: sai thì sửa chữ đó");
                }
            List<TenMatBang> tenMb = DocTenMatBang(g.Db);
            bool coTret = ds.Exists(x => x.Ten == "T1") && Loc(g, null, null).Exists(e => e is DBText && BtCoChu(((DBText)e).TextString, "tret") || e is MText && BtCoChu(((MText)e).Text, "tret")) || tenMb.Exists(t => t.So == 0.9); // tính cả tờ nằm ngoài "hop": nhà có TRỆT thì TẦNG 1 là lầu một
            List<BtNen> kq = new List<BtNen>();
            foreach (MatBangMp mb in ds)
            {
                mb.Cua = mb.Cua.SelectMany(BtTheoCanh).ToList();
                BtNen n = new BtNen { G = g, Mb = mb, To = new CoVach(mb.Vach.Ds.FindAll(v => v.To)) }; BtGomNet(n); BtCuaSot(n); BtVachDon(n);
                n.TangTret = BtLaTret(mb, tenMb, coTret);
                n.Duong = new BtDuong(n, c => c.A >= 0 && c.B >= 0 && BtDiDuoc(mb.Phong[c.A]) && BtDiDuoc(mb.Phong[c.B]) && !n.VachDon.Contains(c));
                n.Chan.AddRange(mb.Tb.Select(t => new BtKhoi { X = t.X, Y = t.Y, Ux = 1, A = BT_NUA, B = BT_NUA }));
                BtGomChu(n);
                // Cánh cửa đang mở: ký hiệu tránh như tránh chữ
                n.Canh.AddRange(mb.Cua.SelectMany(BtCanhMo));
                n.Ngan = new CoVach(n.Net.Ds.FindAll(v => !n.Canh.Exists(k => v.Vong[0].All(q => BtToiDoan(k.X, k.Y, k.Ux, k.Uy, k.A, q[0], q[1]) <= 0.12))));
                kq.Add(n);
            }
            List<string> chuaTinh = MatBangMp.ChuaTinh(luuY);
            kq[0].Bao.AddRange(luuY.Where(s => Regex.IsMatch(s, @"\(TCVN3\)|Tầng này chưa tính") || chuaTinh.Contains(s) && Regex.IsMatch(s, "phòng có tên mà nằm ngoài|buồng thang|layer đang tắt")));
            return kq;
        }

        /// Hộp các dòng chữ trong khung mặt bằng, để ký hiệu tránh. shortcut: chữ nằm trong block, xref chưa xét.
        static void BtGomChu(BtNen n)
        {
            double m = n.Mb.M;
            foreach (Entity e in Loc(n.G, null, n.Mb.H))
            {
                if (!(e is DBText || e is MText) || e.Layer.StartsWith(LAYER_VUNG, StringComparison.OrdinalIgnoreCase)) continue;
                Extents3d x = HopBao(e).Value; MText mt = e as MText;
                n.Chu.Add(new BtKhoi { T = Regex.Replace(mt != null ? mt.Text : ((DBText)e).TextString, @"\s+", " ").Trim(), X = (x.MinPoint.X + x.MaxPoint.X) / 2 * m - n.Mb.GocX, Y = (x.MinPoint.Y + x.MaxPoint.Y) / 2 * m - n.Mb.GocY, Ux = 1, A = (x.MaxPoint.X - x.MinPoint.X) / 2 * m, B = (x.MaxPoint.Y - x.MinPoint.Y) / 2 * m });
            }
        }

        /// Ô cửa theo CÁNH thật. Cả vách kính có một cánh hay bị đọc thành một ô: mỗi cụm cánh liền nhau thành một cửa có tâm và bề rộng của cụm. Cánh chiếm hết ô (chỉ hơn khuôn cửa) thì giữ ô;
        /// không đọc được cánh thì cũng giữ ô nhưng chưa chắc là cửa: tấm kính cố định, cửa sổ một nét đọc ra y như vậy.
        static IEnumerable<CuaMp> BtTheoCanh(CuaMp c)
        {
            List<double[]> cum = new List<double[]>();
            foreach (double[] l in c.La.OrderBy(x => x.Min()))
                if (cum.Count > 0 && l.Min() <= cum[cum.Count - 1][1] + 0.1) cum[cum.Count - 1][1] = Math.Max(cum[cum.Count - 1][1], l.Max()); else cum.Add(new double[] { l.Min(), l.Max() });
            if (cum.Count == 0 || c.La.Max(l => Math.Abs(l[1] - l[0])) < BT_CANH_HEP) c.Chac = false;
            if (cum.Count == 0 || cum.Count == 1 && c.Rong - (cum[0][1] - cum[0][0]) <= BT_KHUON) { yield return c; yield break; }
            foreach (double[] k in cum)
            {
                double g = (k[0] + k[1]) / 2; List<double[]> la = c.La.Where(l => l.Min() >= k[0] && l.Max() <= k[1]).Select(l => new double[] { l[0] - g, l[1] - g }).ToList(); bool p = la.Exists(l => l[0] > 0), t = la.Exists(l => l[0] < 0);
                yield return new CuaMp { Loai = c.Loai, X = c.X + c.Ux * g, Y = c.Y + c.Uy * g, Rong = k[1] - k[0], Ux = c.Ux, Uy = c.Uy, A = c.A, B = c.B, Chac = c.Chac, MoVe = c.MoVe, Canh = la.Max(l => Math.Abs(l[1] - l[0])), BanLe = p == t ? 0 : p ? 1 : -1, La = la };
            }
        }

        /// Ô rộng mà không đọc được cánh nào: không biết cửa thật nằm ở đâu trong ô.
        static bool BtKhongCanh(CuaMp c) { return c.La.Count == 0 && c.Rong > 3 * BT_CUA; }
        /// Câu nhắc cho ô rộng hơn một cửa mà không đọc được cánh (cánh không vẽ cung, cung vẽ bằng ELLIPSE, SPLINE); "" = không phải nhắc.
        static string BtNhacCanh(BtNen n, CuaMp c)
        {
            return c.Loai != LoaiVach.Cua || c.La.Count > 0 || c.Rong <= BT_CUA + BT_KHUON ? ""
                : "cửa " + n.O(c.X, c.Y) + " đọc thành ô rộng " + SoVn.VietGon(c.Rong, 1) + " m, không thấy cánh cửa nào trong đó: khoảng cách thiết bị tới cửa đang tính từ mép ô, cánh thật có thể xa hơn tới " + SoVn.VietGon(c.Rong - BT_CUA, 1) + " m, soát lại chỗ đặt";
        }

        /// Cửa để đặt thiết bị cạnh lối ra r: ô rộng không đọc được cánh thì lấy một cửa ở chỗ người gọi đã khai.
        static CuaMp BtCuaRa(BtLoiRa r) { CuaMp c = r.C; return !BtKhongCanh(c) ? c : new CuaMp { Loai = c.Loai, X = r.P[0], Y = r.P[1], Rong = BT_CUA, Ux = c.Ux, Uy = c.Uy, A = c.A, B = c.B }; }

        static readonly Regex BT_LOP_KINH = new Regex("KINH|GLASS|GLAZ|CURTAIN|WINDOW|CUA[ _-]?SO"), BT_LOP_TUONG = new Regex(@"TUONG|WALL|(?<![A-Z])(COT|COLUMN|VACH)(?![A-Z])"), BT_LOP_LAN_CAN = new Regex("LAN[ _-]?CAN|RAILING|HANDRAIL|HRAL|TAY[ _-]?VIN"),
            BT_LOP_CUA = new Regex("(?<![A-Z])CUA(?![A-Z])|DOOR"),
            BT_LOP_SAN = new Regex(@"(?<![A-Z])(NEN|SAN|GACH|LAT|TRAN|DAM|BEAM|CEILING|TRUC|AXIS|GRID|DIM|HATCH|KHUAT|THANG|STAIR)(?![A-Z])"), // tên layer đã bỏ dấu; LOP_SAN: nét nền, trần, dầm, trục không chắn người đi
            BT_LOP_GHI = new Regex(@"(?<!(KIEN|CAU)[ _-]?)TRUC|(?<![A-Z])TIM|AXIS|CNTR|CENTER|GRID|OPEN|HEAD|HATCH|(?<![A-Z])(SON|KE|DIM)(?![A-Z])|PCCC"); // có chữ TUONG, COT, WALL mà không phải mặt tường: trục, tim, đường bao lỗ mở, tô, vạch sơn, kích thước

        /// Đọc nét trong khung mặt bằng, kể cả trong block: n.Net, n.Thuong, n.Roi, n.La. Bộ nhận vùng không xem tên layer: vách kính hai nét, cửa sổ ba nét thành tường đặc, tường vẽ một nét thì không thấy.
        static void BtGomNet(BtNen n)
        {
            GoiSpec g = n.G; MatBangMp mb = n.Mb; NenKhoi nk = new NenKhoi { Db = g.Db, Tr = g.Tr, M = mb.M }; double rong = (mb.H[2] - mb.H[0]) * mb.M, cao = (mb.H[3] - mb.H[1]) * mb.M;
            List<Vach> ds = new List<Vach>(), thuong = new List<Vach>(); Dictionary<string, LoaiVach?[]> lop = new Dictionary<string, LoaiVach?[]>(StringComparer.OrdinalIgnoreCase);
            List<double[][]> cung = new List<double[][]>(); Dictionary<long, List<double[][]>> ngan = new Dictionary<long, List<double[][]>>(); // cung cỡ cánh cửa {tâm, hai đầu}; nét cỡ cánh cửa theo ô 1 m của điểm giữa
            LayerTable lt = (LayerTable)g.Tr.GetObject(g.Db.LayerTableId, OpenMode.ForRead); Func<double, double, long> o = (x, y) => (long)Math.Floor(x) * 1000003 + (long)Math.Floor(y);
            // {loại cho n.Net: null = nét hệ thống, nội thất, nền, trục, của plugin; TatCa = không rõ là gì; loại cho n.Thuong}
            Func<string, LoaiVach?[]> loai = ten =>
            {
                LoaiVach?[] k; if (lop.TryGetValue(ten, out k)) return k;
                LayerTableRecord l = (LayerTableRecord)g.Tr.GetObject(lt[ten], OpenMode.ForRead); string s = ChuVn.BoDau(ten.Substring(Math.Max(ten.LastIndexOf('|'), ten.LastIndexOf('$')) + 1)).ToUpperInvariant(); // bỏ tên tệp xref: trong đó hay có chữ PCCC, TƯỜNG, CỐT
                bool bo = l.IsOff || l.IsFrozen || TT_MP_LOP_HE.IsMatch(s), ghi = BT_LOP_GHI.IsMatch(s), kinh = BT_LOP_KINH.IsMatch(s), tuong = BT_LOP_TUONG.IsMatch(s);
                return lop[ten] = new LoaiVach?[] { bo ? null : BT_LOP_LAN_CAN.IsMatch(s) ? LoaiVach.LoMo : !ghi && kinh ? LoaiVach.Kinh : !ghi && tuong ? LoaiVach.Tuong : LopBoKhoi(nk, ten) || BT_LOP_SAN.IsMatch(s) ? null : (LoaiVach?)LoaiVach.TatCa,
                    bo || ghi || kinh || tuong ? (LoaiVach?)null : BT_LOP_CUA.IsMatch(s) ? LoaiVach.Cua : LoaiVach.LoMo };
            };
            Action<BlockTableRecord, Matrix3d, string, int, bool> doc = null;
            doc = (btr, xf, cha, sau, cua) =>
            {
                Func<Point3d, double[]> w = q => { Point2d p2 = P2K(q, xf); return new double[] { p2.X * mb.M - mb.GocX, p2.Y * mb.M - mb.GocY }; };
                foreach (ObjectId id in btr)
                {
                    if ((++demKiem & 511) == 0) KiemEsc();
                    Entity e = g.Tr.GetObject(id, OpenMode.ForRead) as Entity; BlockReference b = e as BlockReference; Line l = e as Line; Polyline p = e as Polyline; Arc a = e as Arc; Ellipse el = e as Ellipse;
                    if (b == null && l == null && p == null && a == null && el == null || b is Table || !e.Visible || sau == 0 && !GiaoHop(e, mb.H)) continue;
                    string ten = e.Layer == "0" && cha != null ? cha : e.Layer;
                    if (b != null) { if (sau < SAU_TOI_DA && !((LayerTableRecord)g.Tr.GetObject(lt[ten], OpenMode.ForRead)).IsFrozen) doc((BlockTableRecord)g.Tr.GetObject(b.BlockTableRecord, OpenMode.ForRead), xf * b.BlockTransform, ten, sau + 1, cua || LoaiBlockKhoi(nk, b) == 1); continue; }
                    LoaiVach?[] k2 = loai(ten); LoaiVach? k = k2[0], th = k2[1]; if (!k.HasValue && !th.HasValue) continue;
                    if (a != null || el != null) { Curve c = (Curve)e; if (k.HasValue && !c.Closed) cung.Add(new double[][] { w(a != null ? a.Center : el.Center), w(c.StartPoint), w(c.EndPoint) }); continue; }
                    List<Point2d[]> net = new List<Point2d[]>(); if (p != null) ThemCanhPl(net, p); else net.Add(new Point2d[] { new Point2d(l.StartPoint.X, l.StartPoint.Y), new Point2d(l.EndPoint.X, l.EndPoint.Y) });
                    for (int i = 0; k.HasValue && p != null && i < p.NumberOfVertices - (p.Closed ? 0 : 1); i++) if (p.GetSegmentType(i) == SegmentType.Arc) { CircularArc3d q = p.GetArcSegmentAt(i); cung.Add(new double[][] { w(q.Center), w(q.StartPoint), w(q.EndPoint) }); }
                    if (k.HasValue && p != null && !p.Closed && net.Count >= 3 && net.Count <= 40)
                    {
                        // Cung cánh cửa vẽ bằng nét gãy: tâm là đỉnh góc vuông cân dựng trên dây cung, mọi đỉnh cách tâm như nhau
                        double[][] q = net.Select(s => s[0]).Concat(new Point2d[] { net[net.Count - 1][1] }).Select(z => w(new Point3d(z.X, z.Y, 0))).ToArray(); double[] q0 = q[0], q1 = q[q.Length - 1];
                        foreach (int d in new int[] { 1, -1 })
                        {
                            double[] tam = { (q0[0] + q1[0] + d * (q1[1] - q0[1])) / 2, (q0[1] + q1[1] - d * (q1[0] - q0[0])) / 2 }; double r = TinhDoRoi.Cach(tam, q0);
                            if (r >= 0.4 && r <= 1.6 && q.All(z => Math.Abs(TinhDoRoi.Cach(tam, z) - r) <= 0.12 * r)) cung.Add(new double[][] { tam, q0, q1 });
                        }
                    }
                    bool dut = k != LoaiVach.LoMo && NetDutKhoi(nk, e, ten); // trục, ranh thông, nét khuất không phải mặt tường; lan can vẽ nét gì cũng chắn
                    foreach (Point2d[] s in net)
                    {
                        double[][] d = s.Select(q => w(new Point3d(q.X, q.Y, 0))).ToArray(); double dai = TinhDoRoi.Cach(d[0], d[1]);
                        if (k.HasValue && dai >= 0.2 && dai <= 1.8) { long m = o((d[0][0] + d[1][0]) / 2, (d[0][1] + d[1][1]) / 2); List<double[][]> x; if (!ngan.TryGetValue(m, out x)) ngan[m] = x = new List<double[][]>(); x.Add(d); }
                        if (dut || d.Max(q => q[0]) < 0 || d.Max(q => q[1]) < 0 || d.Min(q => q[0]) > rong || d.Min(q => q[1]) > cao) continue;
                        if (k.HasValue && k != LoaiVach.TatCa) ds.Add(new Vach(k.Value, false, d)); else if (k.HasValue && th.HasValue && !cua && dai >= 0.3) n.Roi.Add(new double[] { d[0][0], d[0][1], d[1][0], d[1][1] });
                        if (th.HasValue) thuong.Add(new Vach(th.Value, false, d));
                    }
                }
            };
            doc((BlockTableRecord)g.Tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(g.Db), OpenMode.ForRead), Matrix3d.Identity, null, 0, false);
            n.Net = new CoVach(ds); n.Thuong = new CoVach(thuong);
            foreach (double[][] c in cung)
            {
                double r = TinhDoRoi.Cach(c[0], c[1]), goc = ((c[1][0] - c[0][0]) * (c[2][0] - c[0][0]) + (c[1][1] - c[0][1]) * (c[2][1] - c[0][1])) / (r * r);
                if (r < 0.4 || r > 1.6 || Math.Abs(TinhDoRoi.Cach(c[0], c[2]) - r) > 0.15 * r || Math.Abs(goc) > 0.5) continue; // cung 60 tới 120 độ
                Func<double[], int> canh = d =>
                {
                    double x = (c[0][0] + d[0]) / 2, y = (c[0][1] + d[1]) / 2; int so = 0; List<double[][]> l;
                    for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) if (ngan.TryGetValue(o(x + i, y + j), out l)) so += l.Count(s => TinhDoRoi.Cach(s[0], s[1]) >= 0.5 * r && s.All(q => BtToiDoan(x, y, (d[0] - c[0][0]) / r, (d[1] - c[0][1]) / r, r / 2, q[0], q[1]) <= 0.12 * r));
                    return so;
                };
                int c1 = canh(c[1]), c2 = canh(c[2]); if (c1 == c2) continue; // phía nhiều nét hơn là cánh đang mở, phía kia nhiều lắm là nét ngưỡng; bằng nhau thì không biết
                double[] mo = c1 > c2 ? c[1] : c[2], dong = c1 > c2 ? c[2] : c[1]; n.La.Add(new BtLa { Hx = c[0][0], Hy = c[0][1], Mx = mo[0], My = mo[1], Dx = dong[0], Dy = dong[1] });
            }
        }

        /// Cửa có ký hiệu cánh mà bộ quét không nhận ra ô: mép ô sát tường bên, cửa ngăn giữa một hành lang. Thêm vào mặt bằng: vật che tầm nhìn, và cửa nếu hai bên là hai phòng (hay ngoài nhà).
        static void BtCuaSot(BtNen n)
        {
            MatBangMp mb = n.Mb; List<Vach> them = new List<Vach>(); List<BtLa> con = n.La.FindAll(l => !mb.Cua.Exists(c => c.Loai != LoaiVach.LoMo && l.O(c))); // ô bộ quét cho là trống mà có cánh thì là cửa
            while (con.Count > 0)
            {
                KiemEsc(); BtLa a = con[0]; con.RemoveAt(0); double r = a.R, ux = (a.Dx - a.Hx) / r, uy = (a.Dy - a.Hy) / r, rong = r; List<double[]> la = new List<double[]>();
                BtLa b = con.Find(l => TinhDoRoi.Cach(new double[] { l.Dx, l.Dy }, new double[] { a.Dx, a.Dy }) <= 0.15 && ((l.Dx - l.Hx) * ux + (l.Dy - l.Hy) * uy) / l.R < -0.94); // cánh kia của cửa hai cánh
                if (b != null) { con.Remove(b); rong = (b.Hx - a.Hx) * ux + (b.Hy - a.Hy) * uy; la.Add(new double[] { rong / 2, rong / 2 - b.R }); }
                la.Add(new double[] { -rong / 2, r - rong / 2 });
                double x = a.Hx + ux * rong / 2, y = a.Hy + uy * rong / 2, wx = -uy, wy = ux, ho = 0.45; // ho: mép ô cách mặt tường xa nhất mà còn là một cửa
                Func<int, double> keo = d => { List<CatVach> c = mb.Vach.Cat(x + d * ux * (rong / 2 - 0.05), y + d * uy * (rong / 2 - 0.05), x + d * ux * (rong / 2 + ho), y + d * uy * (rong / 2 + ho), LoaiVach.Tuong); return rong / 2 + (c.Count == 0 ? 0.2 : Math.Max(0, c[0].Vao - 0.05)); }; // không gặp tường: kéo lố 0,2 m, cung vẽ nét gãy lệch vài cm thì không hở khe ở bản lề
                double k1 = keo(-1), k2 = keo(1); them.Add(new Vach(LoaiVach.Cua, false, new double[] { x - ux * k1, y - uy * k1 }, new double[] { x + ux * k2, y + uy * k2 }));
                int[] ben = { -1, -1 }; double[] xa = { 0.6, 0.6 };
                for (int i = 0; i < 2; i++) foreach (double d in new double[] { 0.15, 0.3, 0.6 }) { int s = i == 0 ? 1 : -1, q = mb.PhongTai(x + wx * s * d, y + wy * s * d); if (q < 0) continue; if (!n.Net.BiChan(x, y, x + wx * s * 0.15, y + wy * s * 0.15, LoaiVach.Tuong) && n.Net.BiChan(x, y, x + wx * s * d, y + wy * s * d, LoaiVach.Tuong)) { xa[i] = 0.15; break; } /* sau khe hở còn một bức tường nữa: phòng bên kia tường không phải phòng của cửa này */ ben[i] = q; xa[i] = d; break; }
                if (ben[0] == ben[1]) { if (ben[0] >= 0) n.Chan.Add(new BtKhoi { X = x, Y = y, Ux = ux, Uy = uy, A = Math.Max(k1, k2), B = 0.15 }); continue; }
                if (mb.Vach.BiChan(x + wx * xa[0], y + wy * xa[0], x - wx * xa[1], y - wy * xa[1], LoaiVach.Tuong | LoaiVach.Kinh)) continue; // cánh tủ, cánh vẽ đè lên tường đặc
                mb.Cua.RemoveAll(c => c.Loai == LoaiVach.LoMo && a.O(c) && c.Rong <= rong + 0.5);
                mb.Cua.Add(new CuaMp { Loai = LoaiVach.Cua, X = x, Y = y, Rong = rong, Ux = ux, Uy = uy, A = ben[0], B = ben[1], MoVe = (a.Mx - a.Hx) * wx + (a.My - a.Hy) * wy > 0 ? ben[0] : ben[1], Canh = r, BanLe = b == null ? -1 : 0, La = la, Chac = la.Max(l => Math.Abs(l[1] - l[0])) >= BT_CANH_HEP });
            }
            if (them.Count > 0) mb.Vach = new CoVach(mb.Vach.Ds.Concat(them).ToList());
        }

        /// Ô giữa hai đầu tường chỉ có một vách kính, hay một nét tường chắn suốt mà không có ký hiệu cánh: bộ quét coi là cửa, ở đây là vách cố định.
        static void BtVachDon(BtNen n)
        {
            foreach (CuaMp c in n.Mb.Cua.Where(c => c.Loai == LoaiVach.Cua && c.La.Count == 0 && !n.La.Exists(l => l.O(c))))
                if (new double[] { -0.3, 0, 0.3 }.All(t =>
                {
                    double x = c.X + c.Ux * c.Rong * t, y = c.Y + c.Uy * c.Rong * t; List<CatVach> k = n.Net.Cat(x - c.Uy * 0.3, y + c.Ux * 0.3, x + c.Uy * 0.3, y - c.Ux * 0.3);
                    return k.Exists(v => v.Loai == LoaiVach.Kinh) || k.Count > 0 && k.Max(v => v.Ra) - k.Min(v => v.Vao) <= 0.05;
                })) n.VachDon.Add(c);
            List<string> noi = n.VachDon.Where(c => c.A >= 0 && c.B >= 0 && (BtLoiDi(n.Mb.Phong[c.A]) || BtLoiDi(n.Mb.Phong[c.B]))).Select(c => n.O(c.X, c.Y)).ToList();
            if (noi.Count > 0) n.Bao.Add("ô chỉ có nét đơn trên layer tường, kính, không có ký hiệu cánh cửa: coi là vách, không đi qua được: " + BtGon(noi) + ". Là cửa thì vẽ thêm cánh rồi gọi lại");
        }
        static string BtGon(List<string> noi) { return string.Join(", ", noi.Take(12)) + (noi.Count > 12 ? " và " + (noi.Count - 12) + " chỗ nữa" : ""); }

        const string BT_KHONG_TRET = @"lung|gac|mai|san thuong|ban cong|ky thuat|tum|ham|lau|thong tang|dien hinh|xem|ghi chu|cot [1-9]\d*|(tang )?0*1 ((den|toi|va|cong) )?(tang )?\d+|tang (?!0*1\b|tret\b)\w+";
        /// Tên mặt bằng nói chắc là tầng trệt: TRỆT, hoặc TẦNG 1 mà bản vẽ không có chữ TRỆT nào; tên nằm trong khung hay ngay dưới khung 5 m (tên ở bên trái, phải, trên khung có khi của tờ khác), không lẫn tên tầng khác, không kèm chữ LỬNG, MÁI, BAN CÔNG...
        static bool BtLaTret(MatBangMp mb, List<TenMatBang> ten, bool coTret)
        {
            double so = mb.Ten == "TRET" ? 0.9 : 1; if (so == 1 && (mb.Ten != "T1" || mb.SoTang != 1 || coTret)) return false;
            double duoi = 5 / mb.M; List<TenMatBang> t = ten.FindAll(x => TT_HkTrong(new double[] { mb.H[0], mb.H[1] - duoi, mb.H[2], mb.H[3] }, x.P));
            return t.Exists(x => x.Chu == mb.Chu) && t.TrueForAll(x => x.So == so && !BtCoChu(Regex.Replace(ChuVn.BoDau(x.Chu).ToLowerInvariant(), "[^a-z0-9]+", " "), BT_KHONG_TRET));
        }

        // ---------- loại phòng ----------
        const string BT_THANG = "thang bo|cau thang|buong thang|thang thoat( nan| hiem)?";
        static bool BtCoChu(string s, string mau) { return Regex.IsMatch(ChuVn.BoDau(s).ToLowerInvariant(), @"\b(" + mau + @")\b"); }
        static bool BtTen(PhongMp p, string mau) { return BtCoChu(p.Ten + " " + p.LyDoBo, mau); }
        /// Buồng thang theo tên; kho, WC, phòng kỹ thuật... ở gầm thang, cạnh thang thì không, trừ khi bộ nhận vùng thấy chính vùng đó có bậc thang.
        static bool BtLaThang(PhongMp p) { return BtTen(p, BT_THANG) && !BtTen(p, "sanh") && !BtCoChu(p.Ten, "hanh lang") && (BtCoChu(p.LyDoBo, BT_THANG) || !BtCoChu(p.Ten, "gam|duoi|canh|kho|wc|ve sinh|toilet|ky thuat|hop|tu dien")); }
        /// Tên chỉ nói buồng thang, số thang, kiểu thang; còn chữ khác (trang trí, nội bộ, gầm...) thì chưa chắc là thang thoát nạn.
        static bool BtChacThang(PhongMp p) { return Regex.Replace(Regex.Replace(ChuVn.BoDau(p.Ten).ToLowerInvariant(), "[^a-z0-9]+", " "), @"\b(thang|bo|cau|buong|phong|dem|thoat|nan|hiem|so|kin|khong|nhiem|khoi|loai|tang|ap|co|[a-z]{0,2}\d+[a-z]?|[a-z])\b", "").Trim() == ""; }
        /// Chỗ người đi qua để tới lối ra của tầng: không đi xuyên buồng thang, thang máy, hộp kỹ thuật.
        static bool BtDiDuoc(PhongMp p) { return !BtLaThang(p) && !(p.LyDoBo != "" && BtTen(p, "thang may|gieng|ky thuat|hop gen|thong tang|o thong")); }
        const string BT_LOI_DI = "sanh|hanh lang|loi di", BT_TEN_DOAN = @"^Hành lang ((\S+-)?\d+)$"; // tên máy đặt cho vùng không đọc được chữ
        /// Hành lang bên: bộ nhận vùng bỏ vì không rải đầu báo, nhưng vẫn là đường thoát nạn.
        static bool BtLoiDi(PhongMp p) { return p.LyDoBo == "" && (p.HanhLang || BtTen(p, BT_LOI_DI)) || p.LyDoBo == "hành lang bên"; }
        /// Hành lang máy đoán theo hình, bản vẽ không ghi chữ: có thể là phòng hẹp dài.
        static bool BtDoanHanhLang(PhongMp p) { return p.HanhLang && (Regex.IsMatch(p.Ten, BT_TEN_DOAN) || !BtTen(p, BT_LOI_DI)); }

        // ---------- lối ra của tầng ----------
        /// Cửa máy cho là lối ra của tầng: vào buồng thang, hoặc mở ra chỗ không thuộc phòng nào.
        static List<BtLoiRa> BtTimLoiRa(BtNen nen)
        {
            MatBangMp mb = nen.Mb; List<BtLoiRa> kq = new List<BtLoiRa>();
            foreach (CuaMp c in mb.Cua.Where(c => c.Loai == LoaiVach.Cua || c.Loai == LoaiVach.LoMo))
                foreach (bool daoA in new bool[] { true, false })
                {
                    int t = daoA ? c.A : c.B, n = daoA ? c.B : c.A;
                    if (t < 0 || !BtDiDuoc(mb.Phong[t]) && n >= 0) continue;
                    if (n >= 0 && !BtLaThang(mb.Phong[n])) continue;
                    if (n < 0 && !BtDiDuoc(mb.Phong[t]) && !BtLaThang(mb.Phong[t])) continue;
                    BtLoiRa r = new BtLoiRa { C = c, Trong = t, Chac = c.Chac && c.Loai == LoaiVach.Cua && !nen.VachDon.Contains(c) };
                    string o = nen.VachDon.Contains(c) ? "ô chỉ có nét đơn, không có ký hiệu cánh, có thể là vách kính" : c.Loai == LoaiVach.LoMo ? "ô trống không cửa" : c.Chac ? "cửa" : "ô có nét ngang, chưa chắc là cửa";
                    if (n >= 0)
                    {
                        r.Loai = "buồng thang"; r.LyDo = o + " từ " + mb.Phong[t].Ten + " vào " + mb.Phong[n].Ten;
                        PhongMp q = mb.Phong[n]; // lý do bỏ ghép "thang máy, buồng thang": tin tên ghi trên bản vẽ
                        if (BtCoChu(q.Ten, "thang may") || !BtCoChu(q.Ten, BT_THANG) && BtCoChu(q.LyDoBo, "thang may")) { r.Loai = "chưa rõ"; r.LyDo += ", có thể là thang máy"; r.Chac = false; }
                        else if (q.TenMay) { r.Chac = false; r.LyDo += ", máy đoán là thang theo hình, bản vẽ không ghi chữ"; }
                        else if (!BtChacThang(q)) { r.Chac = false; r.LyDo += ", tên có chữ khác ngoài buồng thang: soát có đúng là thang thoát nạn"; }
                    }
                    else
                    {
                        // Ngoài cửa còn tường thì có thể là phòng, ban công, hành lang bên chưa có vùng chứ không phải ngoài nhà
                        double s = daoA ? -1 : 1, wx = -c.Uy * s, wy = c.Ux * s; bool thoang = true;
                        foreach (double g in new double[] { -0.7, 0, 0.7 })
                        {
                            double x = wx * Math.Cos(g) - wy * Math.Sin(g), y = wx * Math.Sin(g) + wy * Math.Cos(g);
                            thoang = thoang && !mb.Vach.BiChan(c.X + 0.5 * wx, c.Y + 0.5 * wy, c.X + 0.5 * wx + 30 * x, c.Y + 0.5 * wy + 30 * y, LoaiVach.Tuong)
                                && !nen.Ngan.BiChan(c.X + 0.5 * wx, c.Y + 0.5 * wy, c.X + 0.5 * wx + 30 * x, c.Y + 0.5 * wy + 30 * y, LoaiVach.Kinh); // sảnh vây kính chưa có vùng
                        }
                        r.Loai = thoang ? "ra ngoài" : "chưa rõ"; r.Chac = r.Chac && thoang && nen.TangTret;
                        r.LyDo = o + " của " + mb.Phong[t].Ten + (thoang ? " mở ra chỗ trống ngoài nhà" + (nen.TangTret ? "" : (mb.Ten == "" ? ", không đọc được tên tầng" : ", tầng " + mb.Ten + " không chắc là tầng trệt (chỉ chắc khi tên TRỆT hay TẦNG 1 nằm trong \"hop\" hay ngay dưới, không kèm tên tầng khác)") + ": có thể là ban công, sân thượng") : ", ngoài cửa còn tường: có thể là phòng, ban công chưa có vùng");
                        if (!thoang)
                        {
                            // Nói cho người gọi thứ nhìn thấy ngay ngoài cửa: vế thang, tên phòng
                            double qx = c.X + 0.5 * wx, qy = c.Y + 0.5 * wy; Func<double, double, double, bool> thay = (x, y, xa) => (x - c.X) * wx + (y - c.Y) * wy > 0 && Math.Sqrt((x - qx) * (x - qx) + (y - qy) * (y - qy)) <= xa && !mb.Vach.BiChan(qx, qy, x, y, LoaiVach.Tuong | LoaiVach.Cua);
                            List<string> chu = nen.Chu.Where(k => Regex.IsMatch(ChuVn.BoDau(k.T), "[A-Za-z]{2}") && thay(k.X, k.Y, 6)).OrderBy(k => Math.Abs(k.X - qx) + Math.Abs(k.Y - qy)).Select(k => "\"" + k.T + "\"").Distinct().Take(3).ToList();
                            if (mb.VeNgoai.Exists(v => thay(v[0], v[1], 6)) || chu.Exists(k => BtCoChu(k, BT_THANG))) { r.Loai = "buồng thang"; r.LyDo = o + " của " + mb.Phong[t].Ten + ", ngoài cửa thấy thang chưa có vùng"; }
                            if (chu.Count > 0) r.LyDo += ", chữ ngoài cửa: " + string.Join(", ", chu);
                        }
                        if (BtLaThang(mb.Phong[t])) { r.Chac = false; r.LyDo += ", chỉ là lối ra của người từ thang xuống"; }
                    }
                    kq.Add(r); break;
                }
            return kq;
        }

        /// Đoạn ô cửa tới điểm (x, y), m.
        static double BtToiCua(CuaMp c, double x, double y) { return BtToiDoan(c.X, c.Y, c.Ux, c.Uy, c.Rong / 2, x, y); }

        /// Đoạn tâm (cx, cy), phương u, nửa dài nua tới điểm (x, y), m.
        static double BtToiDoan(double cx, double cy, double ux, double uy, double nua, double x, double y)
        {
            double a = (x - cx) * ux + (y - cy) * uy, b = (y - cy) * ux - (x - cx) * uy, du = Math.Max(0, Math.Abs(a) - nua);
            return Math.Sqrt(du * du + b * b);
        }

        /// Nhận "loi_ra" người gọi khai vào n.Ra của từng tầng; điểm không trúng cửa nào thì báo lỗi kèm các cửa nên dùng.
        static void BtNhanLoiRa(GoiSpec g, List<BtNen> ds, object khai)
        {
            List<Point3d> ps = DsP(g, khai, "loi_ra"); double bat = BtSo("loi_ra_bat");
            if (ps.Count == 0) throw new System.Exception("\"loi_ra\" rỗng: gọi lại không có \"loi_ra\" để máy liệt kê lối ra");
            foreach (Point3d p in ps)
            {
                BtNen n = ds.Find(x => TT_HkTrong(x.Mb.H, new Point2d(p.X, p.Y)));
                if (n == null) throw new System.Exception("loi_ra [" + Math.Round(p.X - g.Gx, 3).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(p.Y - g.Gy, 3).ToString(CultureInfo.InvariantCulture) + "] nằm ngoài \"hop\"");
                MatBangMp mb = n.Mb; double x0 = p.X * mb.M - mb.GocX, y0 = p.Y * mb.M - mb.GocY;
                CuaMp c = mb.Cua.Where(k => k.Loai != LoaiVach.Kinh && k.Loai != LoaiVach.Tuong && (k.A >= 0 || k.B >= 0)).OrderBy(k => BtToiCua(k, x0, y0)).FirstOrDefault();
                double d = c == null ? double.MaxValue : BtToiCua(c, x0, y0);
                if (d > bat)
                    throw new System.Exception("loi_ra " + n.O(x0, y0) + " không trúng cửa nào" + (c == null ? "" : ", cửa gần nhất " + n.O(c.X, c.Y) + " cách " + SoVn.VietGon(d, 1) + " m") + ". Lối ra máy thấy: "
                        + string.Join(", ", BtTimLoiRa(n).Select(r => n.O(r.C.X, r.C.Y) + " " + r.Loai).DefaultIfEmpty("không có")) + ". Cửa thiếu trên bản vẽ thì vẽ thêm bằng thao tác cua");
                // Ô rộng bất thường (mặt kính có cửa bên trong): giữ đúng chỗ người gọi chỉ, không nhảy về giữa ô
                double mep = Math.Max(0, c.Rong / 2 - 0.5), lech = Math.Max(-mep, Math.Min(mep, (x0 - c.X) * c.Ux + (y0 - c.Y) * c.Uy)); if (Math.Abs(lech) <= bat) lech = 0;
                if (n.Ra.Exists(r => r.C == c && Math.Abs(r.Lech - lech) <= bat)) continue;
                if (lech != 0) n.Bao.Add("loi_ra " + n.O(x0, y0) + " cách giữa ô " + n.O(c.X, c.Y) + " rộng " + SoVn.VietGon(c.Rong, 1) + " m tới " + SoVn.VietGon(Math.Abs(lech), 1) + " m: lấy chỗ đã khai, soát lại đúng cửa chưa");
                BtLoiRa t = BtTimLoiRa(n).Find(r => r.C == c);
                if (t == null)
                {
                    // Người gọi chỉ một cửa giữa hai phòng thường (thang chưa nhận ra): phía hành lang, sảnh là phía trong
                    int trong = c.A < 0 ? c.B : c.B < 0 ? c.A : BtLoiDi(mb.Phong[c.A]) == BtLoiDi(mb.Phong[c.B]) ? (mb.Phong[c.A].A() >= mb.Phong[c.B].A() ? c.A : c.B) : BtLoiDi(mb.Phong[c.A]) ? c.A : c.B;
                    t = new BtLoiRa { C = c, Trong = trong, Loai = "người gọi chỉ" };
                }
                t.Lech = lech; n.Ra.Add(t);
            }
            foreach (BtNen n in ds.Where(x => x.Ra.Count == 0)) n.Bao.Add("tầng " + n.Mb.Ten + " không có điểm loi_ra nào: không đặt gì ở tầng này");
            foreach (BtNen n in ds.Where(x => x.Ra.Count > 0))
                foreach (BtLoiRa r in BtTimLoiRa(n).Where(r => r.Loai == "buồng thang" && !n.Ra.Exists(x => x.C == r.C)))
                    n.Bao.Add("cửa buồng thang " + n.O(r.C.X, r.C.Y) + " không có trong loi_ra nên không coi là lối ra; là thang bộ thoát nạn thì thêm vào");
        }

        /// Bước 1 của cả hai thao tác: lối ra máy tìm được, phòng kín có cửa, chỗ cần soát. Không vẽ gì.
        static Dictionary<string, object> BtBuoc1(List<BtNen> ds)
        {
            List<object> ra = new List<object>(), phong = new List<object>(), doan = new List<object>(); List<string> bao = ds.SelectMany(n => n.Bao).ToList();
            foreach (BtNen n in ds)
            {
                string tang = n.Mb.Ten;
                Func<Dictionary<string, object>, Dictionary<string, object>> gan = d => { if (ds.Count > 1) d["tang"] = tang; return d; };
                List<BtLoiRa> lr = BtTimLoiRa(n);
                foreach (BtLoiRa r in lr) ra.Add(gan(new Dictionary<string, object> { { "p", n.Ra2(r.C.X, r.C.Y) }, { "loai", r.Loai }, { "chac", r.Chac }, { "ly_do", r.LyDo } }));
                if (lr.Count == 0) bao.Add((tang == "" ? "" : tang + ": ") + "không thấy lối ra nào của tầng: soát cửa buồng thang, cửa ra ngoài trên bản vẽ, rồi tự khai loi_ra");
                else if (lr.Exists(r => !r.Chac)) bao.Add((tang == "" ? "" : tang + ": ") + "có lối ra chưa chắc (chac = false): xem bản vẽ, chỉ khai vào loi_ra cửa đúng là lối thoát nạn");
                if (tang == "" && lr.Exists(r => r.Loai == "ra ngoài")) bao.Add("không đọc được tên tầng có số nên chưa biết cửa ra chỗ trống là lối ra ở tầng trệt hay ra ban công: ghi chữ MẶT BẰNG TẦNG TRỆT, TẦNG 1, TẦNG 2... cạnh mặt bằng, hoặc tự xác nhận từng cửa rồi mới khai vào loi_ra");
                for (int i = 0; i < n.Mb.Phong.Count; i++)
                {
                    PhongMp p = n.Mb.Phong[i]; int cua = n.Mb.Cua.Count(c => c.Loai == LoaiVach.Cua && (c.A == i || c.B == i));
                    if (BtDoanHanhLang(p)) { double[] d = BtGiua(p); doan.Add(gan(new Dictionary<string, object> { { "ten", p.Ten }, { "p", n.Ra2(d[0], d[1]) }, { "m2", Math.Round(p.A(), 1) }, { "cua", cua } })); }
                    if (p.LyDoBo != "" || BtLoiDi(p) || BtLaThang(p) || cua == 0) continue;
                    double[] q = BtGiua(p);
                    phong.Add(gan(new Dictionary<string, object> { { "ten", p.Ten }, { "p", n.Ra2(q[0], q[1]) }, { "m2", Math.Round(p.A(), 1) }, { "cua", cua }, { "dau_bao", n.Mb.Tb.Count(t => t.Phong == i && BtDauBao(t.Ma)) }, { "can_chuong", BtCanChuong(p) } }));
                }
            }
            if (doan.Count > 0) bao.Add("hanh_lang_doan: " + doan.Count + " vùng bản vẽ không ghi tên, máy đoán là hành lang theo hình; vùng nào là phòng thì thêm \"la_phong\":[[x,y],...] (điểm trong vùng) ở mọi lần gọi sau");
            bao.Add("chưa vẽ gì: gọi lại kèm \"loi_ra\":[[x,y],...] là các lối ra đúng của tầng");
            return new Dictionary<string, object> { { "buoc", 1 }, { "loi_ra", ra }, { "phong", phong }, { "hanh_lang_doan", doan }, { "canh_bao", bao } };
        }

        static bool BtDauBao(string ma) { return Regex.IsMatch(ma, "^BC_(KHOI|NHIET|LUA|HON_HOP|BEAM)", RegexOptions.IgnoreCase); }
        static bool BtCanChuong(PhongMp p) { return BtKhopTen(p.Ten, "chuong_phong_ten") && !BtKhopTen(p.Ten, "khong_chuong_ten"); }
        static double[] BtGiua(PhongMp p) { LuoiDiem l = new LuoiDiem(p, 0.5); int k = Enumerable.Range(0, l.Trong.Length).Where(i => l.Trong[i]).DefaultIfEmpty(0).OrderByDescending(i => Math.Round(l.Cach[i], 2)).First(); return new double[] { l.X(k), l.Y(k) }; }

        // ---------- quãng đường đi ----------
        /// Quãng đường đi của cả tầng trên MỘT lưới ô; mũi tên, chỗ cần biển, khoảng cách giữa các biển, các nút đều đọc từ đây. Điểm = {x, y, số phòng}.
        /// Trong phòng đi được mọi chỗ không có tường, kính, ranh phòng chắn; sang phòng khác qua cửa, ô trống; hai vùng hành lang, sảnh giáp nhau không có gì chắn thì thông thẳng.
        /// Giữa đường chỉ đi hành lang, sảnh; không còn lối nào như thế mới xuyên phòng khác (ít phòng nhất).
        partial class BtDuong // đường đi giữa lối đi để vẽ tuyến thoát nạn: DuongTam.cs
        {
            const double PHAT = 1e6;                 // m cộng thêm cho mỗi phòng phải xuyên qua
            const double O = 0.25, KHE = 0.6;        // m: cạnh ô; hai vùng hành lang, hay hai mảnh của cùng một hành lang, hở nhau tới thế (bề dày tường) vẫn là giáp nhau
            class Truong { public double[] D; public int[] Qua; } // Qua: ô cuối cùng của phòng vừa phải xuyên, -1 = không xuyên phòng nào
            readonly BtNen n; readonly MatBangMp mb; readonly bool[] loiDi; readonly Func<CuaMp, bool> diDuoc; readonly HashSet<int> daBao = new HashSet<int>();
            readonly Dictionary<string, Truong> nho = new Dictionary<string, Truong>();
            double x0, y0, o; int nx, ny; int[] phong; byte[] mo; CoVach ranh, don;  // ranh: ranh các vùng; don: vách vẽ một nét, lan can; mo: 1 = sang được ô bên phải, 2 = lên được ô trên
            readonly Dictionary<int, List<int>> noi = new Dictionary<int, List<int>>(); // ô nối nhau qua cửa, qua khe giữa hai vùng
            public BtDuong(BtNen n, Func<CuaMp, bool> diDuoc) { this.n = n; mb = n.Mb; this.diDuoc = diDuoc; loiDi = mb.Phong.Select(BtLoiDi).ToArray(); }

            double X(int k) { return x0 + (k % nx + 0.5) * o; }
            double Y(int k) { return y0 + (k / nx + 0.5) * o; }
            double Cach(int a, int b) { return TinhDoRoi.Cach(new double[] { X(a), Y(a) }, new double[] { X(b), Y(b) }); }
            bool Don(double ax, double ay, double bx, double by) { return don.BiChan(ax, ay, bx, by, LoaiVach.TatCa | LoaiVach.LoMo); }
            bool Tuong(double ax, double ay, double bx, double by) { return mb.Vach.BiChan(ax, ay, bx, by, LoaiVach.Tuong | LoaiVach.Kinh) || ranh.BiChan(ax, ay, bx, by); }
            /// Đi thẳng từ a tới b vướng tường, kính, lan can, kể cả vách vẽ một nét; cua: cửa cũng tính, để xét nhìn thấy.
            public bool Chan(double ax, double ay, double bx, double by, bool cua) { if (phong == null) Dung(); return mb.Vach.BiChan(ax, ay, bx, by, LoaiVach.Tuong | LoaiVach.Kinh | (cua ? LoaiVach.Cua : 0)) || Don(ax, ay, bx, by); }
            void Noi(int a, int b) { foreach (int k in new int[] { a, b }) { List<int> l; if (!noi.TryGetValue(k, out l)) noi[k] = l = new List<int>(); l.Add(a + b - k); } }

            /// Các ô cách (x, y) không quá r m, gần trước.
            IEnumerable<int> Quanh(double x, double y, double r)
            {
                List<KeyValuePair<double, int>> kq = new List<KeyValuePair<double, int>>();
                for (int i = Math.Max(0, (int)((x - r - x0) / o)); i <= Math.Min(nx - 1, (int)((x + r - x0) / o)); i++)
                    for (int j = Math.Max(0, (int)((y - r - y0) / o)); j <= Math.Min(ny - 1, (int)((y + r - y0) / o)); j++)
                    {
                        double d = TinhDoRoi.Cach(new double[] { X(i), Y(j * nx) }, new double[] { x, y }); if (d <= r) kq.Add(new KeyValuePair<double, int>(d, j * nx + i));
                    }
                return kq.OrderBy(k => k.Key).Select(k => k.Value);
            }
            /// Ô trống của phòng i gần (x, y) nhất, trong 1,2 m; -1 = không có.
            int OTrong(int i, double x, double y) { return Quanh(x, y, 1.2).Where(k => phong[k] == i && !mb.Vach.TrongTuong(X(k), Y(k))).DefaultIfEmpty(-1).First(); }

            void Dung()
            {
                List<double[]> d = mb.Phong.SelectMany(p => p.Bien).ToList(); const double LE = 1; // m: viền trống quanh lưới
                x0 = d.Min(q => q[0]) - LE; y0 = d.Min(q => q[1]) - LE; double w = d.Max(q => q[0]) + LE - x0, h = d.Max(q => q[1]) + LE - y0;
                o = Math.Max(O, Math.Sqrt(w * h / 1e6)); nx = (int)(w / o) + 1; ny = (int)(h / o) + 1;
                int[] ph = Enumerable.Repeat(-1, nx * ny).ToArray(); mo = new byte[ph.Length];
                ranh = new CoVach(mb.Phong.SelectMany(p => p.Lo.Concat(new List<double[]>[] { p.Bien })).Select(v => new Vach(LoaiVach.Tuong, true, v.ToArray())).ToList());
                for (int i = 0; i < mb.Phong.Count; i++)
                {
                    KiemEsc(); PhongMp p = mb.Phong[i];
                    for (int b = (int)((p.Bien.Min(q => q[1]) - y0) / o); b <= (int)((p.Bien.Max(q => q[1]) - y0) / o); b++)
                        for (int a = (int)((p.Bien.Min(q => q[0]) - x0) / o); a <= (int)((p.Bien.Max(q => q[0]) - x0) / o); a++)
                            if (ph[b * nx + a] < 0 && p.Trong(X(a), Y(b * nx))) ph[b * nx + a] = i;
                }
                phong = ph;
                // Nét đơn: trên layer tường, kính, lan can thì chắn ở mọi chỗ (trừ nét cánh cửa đang mở); trên layer khác chỉ khi chạy dọc giữa hai vùng lối đi
                List<Vach> ngan = n.Net.Ds.FindAll(v => { double[] p = v.Vong[0][0], q = v.Vong[0][1]; return TinhDoRoi.Cach(p, q) > 1.8 || !n.La.Exists(l => l.ToiMo(p[0], p[1]) <= 0.12 * l.R && l.ToiMo(q[0], q[1]) <= 0.12 * l.R); });
                Func<double, double, double, double, int> ben = (x, y, ux, uy) => { for (double t = o; t <= KHE + o / 2; t += 0.2) { int i = PhongTai(x + ux * t, y + uy * t); if (i >= 0) return loiDi[i] ? i : -1; } return -1; };
                foreach (double[] r in n.Roi)
                {
                    KiemEsc(); double dai = TinhDoRoi.Cach(r, new double[] { r[2], r[3] }), ux = (r[2] - r[0]) / dai, uy = (r[3] - r[1]) / dai; int so = (int)Math.Ceiling(dai / 0.1);
                    for (int i = 0; i < so; i++)
                    {
                        double x = r[0] + (r[2] - r[0]) * (i + 0.5) / so, y = r[1] + (r[3] - r[1]) * (i + 0.5) / so; int a = ben(x, y, -uy, ux), b = a < 0 ? -1 : ben(x, y, uy, -ux);
                        if (b >= 0 && a != b) ngan.Add(new Vach(LoaiVach.LoMo, false, new double[] { x - ux * 0.055, y - uy * 0.055 }, new double[] { x + ux * 0.055, y + uy * 0.055 }));
                    }
                }
                don = new CoVach(ngan); List<double[]> chiDon = new List<double[]>();
                Action<double, double, double, double> nho1 = (ax, ay, bx, by) => { double[] g = { (ax + bx) / 2, (ay + by) / 2 }; if (!chiDon.Exists(q => TinhDoRoi.Cach(q, g) <= 5) && !mb.Vach.Gan(ax, ay, 0.3) && !mb.Vach.Gan(bx, by, 0.3)) chiDon.Add(g); };
                for (int k = 0; k < ph.Length; k++)
                {
                    if ((k & 1023) == 0) KiemEsc();
                    if (ph[k] < 0) continue;
                    double x = X(k), y = Y(k); bool sat = mb.Vach.Gan(x, y, 1.1 * o) || ranh.Gan(x, y, 1.1 * o), satDon = don.Gan(x, y, 1.1 * o);
                    foreach (int b in new int[] { 1, 2 })
                    {
                        int buoc = b == 1 ? 1 : nx;
                        if (ph[k + buoc] == ph[k])
                        {
                            if (sat && Tuong(x, y, X(k + buoc), Y(k + buoc))) continue;
                            if (!satDon || !Don(x, y, X(k + buoc), Y(k + buoc))) mo[k] |= (byte)b; else if (loiDi[ph[k]]) nho1(x, y, X(k + buoc), Y(k + buoc));
                            continue;
                        }
                        if (!loiDi[ph[k]]) continue;
                        int c = 1; while (ph[k + c * buoc] < 0 && (c + 1) * o <= KHE + o) c++;
                        int s = k + c * buoc; if (ph[s] < 0 || !loiDi[ph[s]] || mb.Vach.BiChan(x, y, X(s), Y(s))) continue;
                        if (Don(x, y, X(s), Y(s))) { nho1(x, y, X(s), Y(s)); continue; }
                        if (c == 1) mo[k] |= (byte)b; else Noi(k, s);
                    }
                }
                foreach (CuaMp c in mb.Cua.Where(c => (c.Loai == LoaiVach.Cua || c.Loai == LoaiVach.LoMo) && diDuoc(c)))
                {
                    double nua = c.Loai == LoaiVach.LoMo ? Math.Max(0, c.Rong / 2 - 0.3) : 0; // ô trống rộng thì đi chỗ nào cũng được, cửa thì qua giữa ô
                    for (double t = -nua; t <= nua + 1e-9; t += 0.5)
                    {
                        double x = c.X + c.Ux * t, y = c.Y + c.Uy * t; int a = OTrong(c.A, x - c.Uy * 0.3, y + c.Ux * 0.3), b = OTrong(c.B, x + c.Uy * 0.3, y - c.Ux * 0.3);
                        if (a >= 0 && b >= 0) Noi(a, b);
                    }
                }
                if (chiDon.Count > 0) n.Bao.Add("nét đơn chắn ngang hành lang, sảnh, coi là vách, lan can, không đi qua được: " + BtGon(chiDon.Select(q => n.O(q[0], q[1])).ToList()) + ". Thật ra đi qua được (nét ngưỡng, nét nền, dầm) thì đổi nét sang layer NEN rồi gọi lại");
            }

            /// Loang từ s ra cả tầng (fast marching: quãng đường theo mọi hướng, không chỉ dọc ngang).
            Truong Loang(double[] s)
            {
                string khoa = s[0].ToString("R") + "|" + s[1].ToString("R") + "|" + s[2]; Truong t; if (nho.TryGetValue(khoa, out t)) return t;
                if (phong == null) Dung();
                int i0 = (int)s[2]; double[] d = Enumerable.Repeat(double.MaxValue, phong.Length).ToArray(); int[] qua = Enumerable.Repeat(-1, phong.Length).ToArray(); bool[] xong = new bool[phong.Length];
                List<KeyValuePair<double, int>> dong = new List<KeyValuePair<double, int>>(); // đống nhị phân, nhỏ nhất ở đầu
                Action<int, double, int> ghi = (k, v, q) =>
                {
                    if (xong[k] || v >= d[k]) return;
                    d[k] = v; qua[k] = q; int i = dong.Count; KeyValuePair<double, int> moi = new KeyValuePair<double, int>(v, k); dong.Add(moi);
                    for (int cha; i > 0 && dong[cha = (i - 1) / 2].Key > v; i = cha) dong[i] = dong[cha];
                    dong[i] = moi;
                };
                // Nguồn ở cửa, sát tường: dời vào phòng. Quanh nguồn đo thẳng, lưới sai nhiều nhất ở đó
                double[] g = mb.Phong[i0].KeoVao(s[0], s[1], 0.1); double ho = TinhDoRoi.Cach(s, g); Func<int, double> toi = k => ho + TinhDoRoi.Cach(g, new double[] { X(k), Y(k) });
                foreach (double t1 in s.Length > 3 ? new double[] { 0, s[5] - 0.15, 0.15 - s[5] } : new double[] { 0 })
                {
                    // Tường ngăn đâm vào giữa ô cửa: giữa cửa nằm trong thân tường, người hai bên tường vẫn ra được qua nửa cửa phía mình
                    double[] h = t1 == 0 ? g : mb.Phong[i0].KeoVao(s[0] + s[3] * t1, s[1] + s[4] * t1, 0.1); if (t1 != 0 && !Tuong(g[0], g[1], h[0], h[1]) && !Don(g[0], g[1], h[0], h[1])) continue;
                    double hoH = TinhDoRoi.Cach(s, h); foreach (int k in Quanh(h[0], h[1], 1)) if (phong[k] == i0 && !Tuong(h[0], h[1], X(k), Y(k)) && !Don(h[0], h[1], X(k), Y(k))) ghi(k, hoH + TinhDoRoi.Cach(h, new double[] { X(k), Y(k) }), -1);
                }
                if (dong.Count == 0) { int k = OTrong(i0, g[0], g[1]); if (k >= 0) ghi(k, toi(k), -1); }
                for (int dem = 0; dong.Count > 0; dem++)
                {
                    if ((dem & 4095) == 0) KiemEsc();
                    int k = dong[0].Value; KeyValuePair<double, int> cuoi = dong[dong.Count - 1]; dong.RemoveAt(dong.Count - 1);
                    if (dong.Count > 0)
                    {
                        int i = 0;
                        for (int c; (c = 2 * i + 1) < dong.Count; i = c) { if (c + 1 < dong.Count && dong[c + 1].Key < dong[c].Key) c++; if (dong[c].Key >= cuoi.Key) break; dong[i] = dong[c]; }
                        dong[i] = cuoi;
                    }
                    if (xong[k]) continue;
                    xong[k] = true;
                    if ((mo[k] & 1) != 0) ghi(k + 1, Ke(d, xong, k + 1), qua[k]);
                    if ((mo[k] & 2) != 0) ghi(k + nx, Ke(d, xong, k + nx), qua[k]);
                    if ((mo[k - 1] & 1) != 0) ghi(k - 1, Ke(d, xong, k - 1), qua[k]);
                    if ((mo[k - nx] & 2) != 0) ghi(k - nx, Ke(d, xong, k - nx), qua[k]);
                    List<int> sang; if (!noi.TryGetValue(k, out sang)) continue;
                    foreach (int j in sang) { bool xuyen = phong[j] != phong[k] && phong[k] != i0 && !loiDi[phong[k]]; ghi(j, d[k] + Cach(k, j) + (xuyen ? PHAT : 0), xuyen ? k : qua[k]); }
                }
                return nho[khoa] = new Truong { D = d, Qua = qua };
            }
            /// Quãng đường ở ô k tính từ các ô kề đã xong.
            double Ke(double[] d, bool[] xong, int k)
            {
                double a = Math.Min((mo[k - 1] & 1) != 0 && xong[k - 1] ? d[k - 1] : double.MaxValue, (mo[k] & 1) != 0 && xong[k + 1] ? d[k + 1] : double.MaxValue);
                double b = Math.Min((mo[k - nx] & 2) != 0 && xong[k - nx] ? d[k - nx] : double.MaxValue, (mo[k] & 2) != 0 && xong[k + nx] ? d[k + nx] : double.MaxValue);
                return Math.Abs(a - b) >= o ? Math.Min(a, b) + o : (a + b + Math.Sqrt(2 * o * o - (a - b) * (a - b))) / 2;
            }
            /// Quãng đường đọc ở điểm p; ke: ô đã lấy, -1 = không có đường tới.
            double Doc(double[] d, double[] p, out int ke)
            {
                ke = -1; double m = double.MaxValue; int i0 = (int)Math.Floor((p[0] - x0) / o - 0.5), j0 = (int)Math.Floor((p[1] - y0) / o - 0.5);
                for (int r = 0; r <= 2 && ke < 0; r += 2)
                    for (int i = Math.Max(0, i0 - r); i <= Math.Min(nx - 1, i0 + 1 + r); i++)
                        for (int j = Math.Max(0, j0 - r); j <= Math.Min(ny - 1, j0 + 1 + r); j++)
                        {
                            int k = j * nx + i; if (phong[k] != (int)p[2] || d[k] == double.MaxValue) continue;
                            double dx = X(k) - p[0], dy = Y(k) - p[1], v = d[k] + Math.Sqrt(dx * dx + dy * dy); if (v < m) { m = v; ke = k; }
                        }
                return m;
            }

            /// Hàm đo từ s tới một điểm, còn cộng PHAT cho mỗi phòng phải xuyên: để so các đường với nhau. Không có đường tới thì double.MaxValue.
            public Func<double[], double> Tho(double[] s) { Truong t = Loang(s); return p => { int k; return Doc(t.D, p, out k); }; }
            /// Hàm đo từ s tới một điểm, m.
            public Func<double[], double> Tu(double[] s) { Func<double[], double> f = Tho(s); return p => Met(f(p)); }
            public static double Met(double d) { return d == double.MaxValue ? d : d % PHAT; }

            /// Hàm đo tầm với của vòi chữa cháy từ s: vòi trải theo lối đi không quá dai m, phần còn lại là tia nước bay thẳng không quá tia m, không xuyên tường, kính.
            /// Với tới thì trả quãng đường (không quá dai + tia), không thì số lớn hơn dai + tia.
            public Func<double[], double> TuVoi(double[] s, double dai, double tia)
            {
                Truong t = Loang(s);
                return p =>
                {
                    int k; double d = Met(Doc(t.D, p, out k)); if (d <= dai || d > dai + tia) return d;
                    while (k >= 0 && Met(t.D[k]) > dai) k = Truoc(t.D, k);
                    return k >= 0 && !Chan(X(k), Y(k), p[0], p[1], false) ? d : d + dai + tia;
                };
            }
            /// Ô kề ô k nằm gần nguồn nhất, -1 = đã ở nguồn.
            int Truoc(double[] d, int k)
            {
                int kq = -1; double m = d[k]; Action<int> thu = j => { if (d[j] < m) { m = d[j]; kq = j; } };
                if ((mo[k] & 1) != 0) thu(k + 1); if ((mo[k] & 2) != 0) thu(k + nx); if ((mo[k - 1] & 1) != 0) thu(k - 1); if ((mo[k - nx] & 2) != 0) thu(k - nx);
                List<int> sang; if (noi.TryGetValue(k, out sang)) sang.ForEach(thu);
                return kq;
            }
            /// Đường đi từ s tới p kéo căng thành nét gãy, để vẽ; null = không có đường.
            public List<double[]> Net(double[] s, double[] p)
            {
                Truong t = Loang(s); int k; if (Doc(t.D, p, out k) == double.MaxValue) return null;
                List<double[]> o = new List<double[]> { p }, kq = new List<double[]> { p };
                for (; k >= 0; k = Truoc(t.D, k)) o.Add(new double[] { X(k), Y(k) });
                o.Add(s);
                for (int i = 0, j; i < o.Count - 1; i = j) { for (j = o.Count - 1; j > i + 1 && !Thang(o[i], o[j]); j--) { } kq.Add(o[j]); }
                kq.Reverse(); return kq;
            }
            /// Đi thẳng từ a tới b được: cách tường 0,08 m, không băng qua chỗ ngoài vùng rộng hơn KHE.
            bool Thang(double[] a, double[] b)
            {
                double l = TinhDoRoi.Cach(a, b), ux = (b[0] - a[0]) / l, uy = (b[1] - a[1]) / l, ngoai = 0; if (l < 1e-6) return true;
                if (Chan(a[0], a[1], b[0], b[1], false)) return false;
                if (l > 0.8) foreach (double v in new double[] { -0.08, 0.08 }) if (Chan(a[0] + ux * 0.3 - uy * v, a[1] + uy * 0.3 + ux * v, b[0] - ux * 0.3 - uy * v, b[1] - uy * 0.3 + ux * v, false)) return false;
                for (double x = 0; x < l; x += 0.1) { ngoai = PhongTai(a[0] + ux * x, a[1] + uy * x) < 0 ? ngoai + 0.1 : 0; if (ngoai > KHE) return false; }
                return true;
            }

            /// Cảnh báo các phòng phải đi xuyên để từ mỗi điểm của can tới được điểm gần nhất trong toi. gop: mọi phòng chung một câu.
            public void BaoXuyen(List<double[]> toi, IEnumerable<double[]> can, bool gop = false)
            {
                List<string> chung = new List<string>(); List<Truong> ds = toi.Select(Loang).ToList();
                foreach (double[] p in can)
                {
                    double m = double.MaxValue; int c = -1; Truong gan = null; foreach (Truong t in ds) { int k; double v = Doc(t.D, p, out k); if (v < m) { m = v; c = t.Qua[k]; gan = t; } }
                    for (; c >= 0; c = gan.Qua[c])
                    {
                        if (!daBao.Add(phong[c])) continue;
                        double[] g = BtGiua(mb.Phong[phong[c]]); if (gop) { chung.Add(mb.Phong[phong[c]].Ten + " " + n.O(g[0], g[1])); continue; }
                        n.Bao.Add("không thấy đường nào chỉ theo hành lang, sảnh nên đang tính đi xuyên " + mb.Phong[phong[c]].Ten + " " + n.O(g[0], g[1]) + ": phòng đó khoá thì không đi được, soát cửa trên bản vẽ");
                    }
                }
                if (chung.Count > 0) n.Bao.Add("có phòng chỉ tới được bằng cách đi xuyên phòng khác: " + BtGon(chung) + ": phòng đó khoá thì không đi được, soát cửa trên bản vẽ");
            }

            /// Phòng ở điểm (x, y), đọc theo ô; -1 = ngoài mọi phòng.
            public int PhongTai(double x, double y) { if (phong == null) Dung(); int i = (int)Math.Floor((x - x0) / o), j = (int)Math.Floor((y - y0) / o); return i < 0 || j < 0 || i >= nx || j >= ny ? -1 : phong[j * nx + i]; }

            /// Điểm mẫu chỗ người đi trong phòng i: mỗi mảnh 0,5 m một điểm (1 m thì khe hở giữa hai biển lọt giữa hai điểm), chỗ xa ranh nhất của mảnh, bỏ chỗ sát tường.
            public List<double[]> Mau(int i)
            {
                if (phong == null) Dung();
                Dictionary<long, double[]> kq = new Dictionary<long, double[]>(); int manh = Math.Max(1, (int)Math.Round(0.5 / o));
                for (int k = 0; k < phong.Length; k++)
                {
                    if (phong[k] != i) continue;
                    long m = (long)(k / nx / manh) * nx + k % nx / manh; double c = mb.Phong[i].ToiRanh(X(k), Y(k)); double[] cu;
                    if (c < 0.35 || kq.TryGetValue(m, out cu) && cu[3] >= c - 1e-6 || mb.Vach.Gan(X(k), Y(k), 0.3) || don.Gan(X(k), Y(k), 0.3) || mb.Vach.TrongTuong(X(k), Y(k))) continue; // don: lòng cột vẽ một nét cũng không phải chỗ đứng
                    kq[m] = new double[] { X(k), Y(k), i, c };
                }
                return kq.Values.ToList();
            }
        }

        // ---------- ký hiệu ----------
        static BtCo BtLayCo(GoiSpec g, string ma)
        {
            VatTu v = TimMa(g.Dm, ma); double tl;
            if (v == null || v.loai != "block") throw new System.Exception("mã thiết bị không có trong danh mục: " + ma);
            ObjectId id = KL_Khoi(g.Db, g.Tr, v.ma, out tl);
            if (id.IsNull) throw new System.Exception("Thư viện không có block " + v.ma);
            bool chu; Extents3d? x = BtHop(g.Tr, id, null, out chu);
            if (!x.HasValue) throw new System.Exception("block " + v.ma + " trong thư viện không có nét nào");
            double k = 0.001 * tl;
            return new BtCo { Ma = v.ma, V = v, Chu = chu, X0 = x.Value.MinPoint.X * k, Y0 = x.Value.MinPoint.Y * k, X1 = x.Value.MaxPoint.X * k, Y1 = x.Value.MaxPoint.Y * k };
        }

        /// Hộp nét nhìn thấy của định nghĩa block (không kể thuộc tính); chon = chỉ các đối tượng thoả điều kiện.
        static Extents3d? BtHop(Transaction tr, ObjectId btr, Func<Entity, bool> chon, out bool coChu)
        {
            Extents3d? h = null; coChu = false;
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(btr, OpenMode.ForRead))
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null || e is AttributeDefinition || !e.Visible || chon != null && !chon(e)) continue;
                Extents3d? x = HopBao(e); if (!x.HasValue) continue;
                coChu |= e is DBText || e is MText;
                if (h.HasValue) { Extents3d t = h.Value; t.AddExtents(x.Value); h = t; } else h = x;
            }
            return h;
        }

        /// Hai hình chữ nhật gần nhau dưới ho.
        static bool BtCham(BtKhoi a, BtKhoi b, double ho)
        {
            foreach (BtKhoi k in new BtKhoi[] { a, b })
                foreach (double[] t in new double[][] { new double[] { k.Ux, k.Uy }, new double[] { -k.Uy, k.Ux } })
                {
                    Func<BtKhoi, double> nua = q => q.A * Math.Abs(q.Ux * t[0] + q.Uy * t[1]) + q.B * Math.Abs(q.Ux * t[1] - q.Uy * t[0]);
                    if (Math.Abs((a.X - b.X) * t[0] + (a.Y - b.Y) * t[1]) >= nua(a) + nua(b) + ho - 1e-6) return false;
                }
            return true;
        }

        /// Ký hiệu co dựa lưng vào điểm F của mặt tường, n = hướng vào phòng i: mép ký hiệu chạm mặt tường. Có chữ thì giữ góc đọc được (-90; 90].
        static BtDo BtGan(int i, double fx, double fy, double nx, double ny, BtCo co)
        {
            double goc = Math.Atan2(ny, nx) - Math.PI / 2; bool lat = false;
            while (goc <= -Math.PI + 1e-6) goc += 2 * Math.PI;
            const double XE = 0.02; // rad: tường vẽ lệch vài phần độ vẫn là tường đứng
            if (co.Chu && (goc <= -Math.PI / 2 + XE || goc > Math.PI / 2 + XE)) { goc += goc <= 0 ? Math.PI : -Math.PI; lat = true; }
            double ux = Math.Cos(goc), uy = Math.Sin(goc), cx = (co.X0 + co.X1) / 2, lui = lat ? co.Y1 : -co.Y0;
            return new BtDo { Ma = co.Ma, Co = co, Phong = i, Goc = goc, Fx = fx, Fy = fy, Nx = nx, Ny = ny, X = fx + nx * lui - ux * cx, Y = fy + ny * lui - uy * cx,
                K = new BtKhoi { X = fx + nx * co.B, Y = fy + ny * co.B, Ux = ux, Uy = uy, A = co.A, B = co.B } };
        }

        /// Từ q đi ngược hướng n gặp mặt tường, cột ở cách bao nhiêu m, không có khối nào thì tới tường vẽ một nét; gặp cửa, kính, lan can trước, cánh cửa đang mở, hoặc quá xa thì NaN.
        /// gan: mặt đó phải gắn được thiết bị. Có lan can ở mặt đó thì NaN. Trong bề dày tường có kính thì NaN: nét trên layer kính, ô kính bộ nhận vùng đọc được; ở mảng không tô thì cả nét dọc tường trên layer cửa,
        /// hay nét bất kỳ giữa hai mặt (cửa sổ ba, bốn nét). shortcut: cửa sổ hai nét ở hai mặt tường trên layer khác thì y hệt tường không tô, không phân biệt được.
        static double BtMat(BtNen n, double qx, double qy, double nx, double ny, double xa, bool gan = true)
        {
            Func<CoVach, LoaiVach, double, List<CatVach>> cat = (v, l, s) => v.Cat(qx - ny * s, qy + nx * s, qx - ny * s - nx * xa, qy + nx * s - ny * xa, l);
            List<CatVach> c = cat(n.Mb.Vach, LoaiVach.TatCa, 0), net = cat(n.Net, LoaiVach.TatCa | LoaiVach.LoMo, 0); if (c.Count == 0) c = net;
            if (c.Count == 0 || c[0].Loai != LoaiVach.Tuong || c[0].Vao < 0.01) return double.NaN;
            double truoc = c[0].Vao, sau = Math.Min(c[0].Ra, truoc + KC_DAY_MAX_M); // tia chui dọc tường vuông góc phía sau thì Ra là hết tia
            if (n.La.Exists(l => l.ToiMo(qx - nx * truoc, qy - ny * truoc) <= 0.05)) return double.NaN;
            if (!gan) return truoc;
            // Mép bậc thang đọc thành mặt tường: ngay sau nó còn nét bậc. shortcut: tường không tô hatch, dưới 0,36 m, có bậc sát lưng cũng bị loại; tô hatch thì chắc là tường
            if (!n.To.TrongTuong(qx - nx * (truoc + 0.01), qy - ny * (truoc + 0.01)) && n.Mb.Bac.Cat(qx, qy, qx - nx * (truoc + 0.36), qy - ny * (truoc + 0.36), LoaiVach.LoMo).Exists(k => k.Ra > truoc - 0.02)) return double.NaN;
            if (c.Concat(net).Any(k => k.Loai == LoaiVach.Kinh && k.Vao <= sau + 0.03 || k.Loai == LoaiVach.LoMo && k.Vao <= truoc + 0.03)) return double.NaN;
            Func<double, List<CatVach>> giua = s => cat(n.Thuong, LoaiVach.Cua | LoaiVach.LoMo, s).FindAll(k => { double le = k.Loai == LoaiVach.Cua ? -0.01 : 0.03; return k.Vao > truoc + le && k.Vao < sau - le; }); // nét thường sát mặt dưới 0,03 là lớp trát
            List<CatVach> a = giua(-0.05), b = giua(0.05);
            return a.Exists(k => b.Exists(l => Math.Abs(k.Vao - l.Vao) < 0.005) && !n.To.TrongTuong(qx - nx * (k.Vao + 0.01), qy - ny * (k.Vao + 0.01)) && !n.To.TrongTuong(qx - nx * (k.Vao - 0.01), qy - ny * (k.Vao - 0.01))) ? double.NaN : truoc;
        }

        /// Thử gắn co lên tường nhìn từ điểm q trong phòng i. null = tường không phẳng đủ rộng, trước ô cửa, đè thứ khác, hoặc trước mặt không trống đủ trong (m).
        /// neChu: tránh cả chữ lẫn cánh cửa đang mở. hep: đầu tường, cột hẹp hơn ký hiệu cũng được, miễn giữa ký hiệu nằm trên đó (thiết bị thật nhỏ hơn ký hiệu).
        static BtDo BtThu(BtNen n, int i, double qx, double qy, double nx, double ny, BtCo co, double xa, double trong, bool neChu, bool hep = false)
        {
            PhongMp p = n.Mb.Phong[i]; double ux = -ny, uy = nx, nua = hep ? BT_DAU_TUONG : co.A; LoaiVach chan = hep ? LoaiVach.Tuong : LoaiVach.TatCa;
            if (!p.Trong(qx, qy) || n.Mb.Vach.TrongTuong(qx, qy, LoaiVach.TatCa)) return null;
            double d = BtMat(n, qx, qy, nx, ny, xa);
            if (double.IsNaN(d)) return null;
            foreach (double s in new double[] { -nua, nua })
            {
                double sx = qx + ux * s, sy = qy + uy * s, d2 = p.Trong(sx, sy) ? BtMat(n, sx, sy, nx, ny, xa) : double.NaN;
                if (!(Math.Abs(d2 - d) <= 0.03)) return null;
            }
            BtDo t = BtGan(i, qx - nx * d, qy - ny * d, nx, ny, co);
            foreach (double a in new double[] { -1, 1 })
                foreach (double b in new double[] { 0.03, 2 * co.B })
                {
                    double x = t.Fx + ux * a * (co.A - 0.01) + nx * b, y = t.Fy + uy * a * (co.A - 0.01) + ny * b;
                    if (!p.Trong(x, y) || n.Mb.Vach.TrongTuong(x, y, chan)) return null;
                }
            if (n.Mb.Cua.Exists(c => c.Loai != LoaiVach.Kinh && (c.Loai == LoaiVach.LoMo || !BtKhongCanh(c)) && (c.A == i || c.B == i) && BtCham(t.K, new BtKhoi { X = c.X, Y = c.Y, Ux = c.Ux, Uy = c.Uy, A = c.Rong / 2, B = neChu || Math.Abs(nx * c.Uy - ny * c.Ux) > 0.7 ? BT_TRUOC_CUA : 0.1 }, 0))) return null; // hết chỗ thì góc tường sát cửa của tường vuông góc cũng được: thiết bị thật mỏng, không chắn lối
            if (n.Chan.Exists(k => BtCham(t.K, k, 0.02)) || neChu && n.Chu.Concat(n.Canh).Any(k => BtCham(t.K, k, 0.02))) return null;
            double bx = ux * (co.A - 0.01), by = uy * (co.A - 0.01), tx = t.Fx + nx * 0.1, ty = t.Fy + ny * 0.1;
            if (n.Ngan.BiChan(tx - bx, ty - by, tx + bx, ty + by, LoaiVach.TatCa | LoaiVach.LoMo)) return null; // lan can, vách một nét cắt ngang ký hiệu
            if (trong > 0 && n.Mb.Bac.BiChan(tx - bx, ty - by, tx + bx, ty + by, LoaiVach.LoMo)) return null; // nút ấn không đặt trên bậc thang
            if (trong > 0)
                foreach (double g in new double[] { -Math.PI / 4, 0, Math.PI / 4 })
                {
                    double x = nx * Math.Cos(g) - ny * Math.Sin(g), y = nx * Math.Sin(g) + ny * Math.Cos(g);
                    if (n.Mb.Vach.BiChan(t.Fx + nx * 0.02, t.Fy + ny * 0.02, t.Fx + x * trong, t.Fy + y * trong, LoaiVach.Tuong)) return null;
                }
            return t;
        }

        /// Từ ô (cửa, thiết bị đã đặt) tâm (x, y), phương u, nửa rộng nua tới trước mặt d không vướng tường, vách kính: một vùng gộp cả hai bên vách thì chỗ gần ô nhất có khi ở bên kia vách.
        /// Xét sát tường, rồi xa tường hơn để vượt cột lồi ra.
        static bool BtThong(BtNen n, double x, double y, double ux, double uy, double nua, BtDo d)
        {
            double px = d.Fx + d.Nx * 0.3 - x, py = d.Fy + d.Ny * 0.3 - y, s = py * ux - px * uy < 0 ? -1 : 1, le = Math.Max(0, nua - 0.1), a = Math.Max(-le, Math.Min(le, px * ux + py * uy));
            return new double[] { 0.3, 0.8 }.Any(h =>
            {
                double ax = x + ux * a - uy * s * h, ay = y + uy * a + ux * s * h, bx = d.Fx + d.Nx * h, by = d.Fy + d.Ny * h;
                return !n.Mb.Vach.BiChan(ax, ay, bx, by, LoaiVach.Tuong | LoaiVach.Kinh) && !n.Ngan.BiChan(ax, ay, bx, by, LoaiVach.TatCa | LoaiVach.LoMo);
            });
        }

        /// Các cạnh ranh phòng i: {x1, y1, x2, y2, số vòng, dài cộng dồn đầu cạnh, dài cả vòng}.
        static List<double[]> BtVien(BtNen n, int i)
        {
            List<double[]> kq; if (n.Vien.TryGetValue(i, out kq)) return kq;
            kq = new List<double[]>(); PhongMp p = n.Mb.Phong[i]; int vong = 0;
            foreach (List<double[]> v in new List<List<double[]>>(p.Lo) { p.Bien })
            {
                double s = 0; int dau = kq.Count;
                for (int a = 0; a < v.Count; a++)
                {
                    double[] x = v[a], y = v[(a + 1) % v.Count]; double l = TinhDoRoi.Cach(x, y);
                    if (l > 1e-6) kq.Add(new double[] { x[0], x[1], y[0], y[1], vong, s, 0 });
                    s += l;
                }
                for (int a = dau; a < kq.Count; a++) kq[a][6] = s;
                vong++;
            }
            return n.Vien[i] = kq;
        }

        /// Điểm ở toạ độ dọc ranh s của vòng: {x, y, nx, ny}, n hướng vào phòng.
        static double[] BtTaiVien(BtNen n, int i, int vong, double s)
        {
            List<double[]> ds = BtVien(n, i).FindAll(c => (int)c[4] == vong); double tong = ds[0][6]; s = (s % tong + tong) % tong;
            double[] e = ds.FindLast(c => c[5] <= s + 1e-9); double l = Math.Sqrt((e[2] - e[0]) * (e[2] - e[0]) + (e[3] - e[1]) * (e[3] - e[1])), t = Math.Min(s - e[5], l), ux = (e[2] - e[0]) / l, uy = (e[3] - e[1]) / l;
            double mx = (e[0] + e[2]) / 2, my = (e[1] + e[3]) / 2, h = Math.Min(0.01, l / 4); int dau = n.Mb.Phong[i].Trong(mx - uy * h, my + ux * h) ? 1 : -1;
            return new double[] { e[0] + ux * t, e[1] + uy * t, -uy * dau, ux * dau };
        }

        /// Chỗ trên ranh phòng i gần (x, y) nhất: {vòng, s}.
        static double[] BtLenVien(BtNen n, int i, double x, double y)
        {
            double gan = double.MaxValue; double[] kq = null;
            foreach (double[] e in BtVien(n, i))
            {
                double dx = e[2] - e[0], dy = e[3] - e[1], l = Math.Sqrt(dx * dx + dy * dy), t = Math.Max(0, Math.Min(l, ((x - e[0]) * dx + (y - e[1]) * dy) / l)), a = e[0] + dx / l * t - x, b = e[1] + dy / l * t - y;
                if (a * a + b * b < gan - 1e-12) { gan = a * a + b * b; kq = new double[] { e[4], e[5] + t }; }
            }
            return kq;
        }

        /// Gắn dãy ký hiệu bo lên tường phòng i, đi dọc ranh từ hai mép của một ô (cửa, hoặc thiết bị đã đặt) tâm (x, y), phương u, nửa rộng nua: cái đầu cách mép gần muon nhất,
        /// các cái sau nối tiếp cùng mặt tường. tranh: phía (dấu dọc u; 2 = cả hai) bị cánh cửa che tới canh m. Thử lần lượt: trong gan m chỗ trống hẳn, rồi chỗ đè chữ; xa dần từng nấc gan, tới xa m;
        /// cuối cùng là chỗ sau cánh cửa. Chỗ nào không trống hẳn hay quá gan thì ghi BtDo.Nhac. Hết chỗ ⇒ null.
        static List<BtDo> BtCanh(BtNen n, int i, double x, double y, double ux, double uy, double nua, int tranh, double canh, double muon, double gan, double xa, double trong, params BtCo[] bo)
        {
            if (ux < -1e-6 || ux < 1e-6 && uy < 0) { ux = -ux; uy = -uy; tranh = -tranh; } // hai phía ngang nhau thì luôn lấy bên phải, bên trên
            List<double[]> luot = new List<double[]>(); // {né như BtCanhLuot, xa nhất, 1 = cả đầu tường, cột hẹp}
            Action<double, int> them = (toi, ne) => { luot.Add(new double[] { ne, toi, 0 }); luot.Add(new double[] { ne, toi, 1 }); };
            for (double toi = gan; ; toi = Math.Min(xa, toi + gan)) { them(toi, 2); them(toi, 1); if (toi >= xa) break; }
            if (bo.Length == 1) them(gan, 0); // đi cặp thì không lấy chỗ sau cánh cửa: người gọi còn tách từng cái ra tìm
            foreach (double[] l in luot)
            {
                List<BtDo> kq = BtCanhLuot(n, i, x, y, ux, uy, nua, tranh, canh, muon, l[1], trong, l[2] == 1, (int)l[0], bo);
                if (kq == null) continue;
                foreach (BtDo d in kq)
                {
                    BtKhoi chu = n.Chu.Find(k => BtCham(d.K, k, 0.02));
                    if (n.Canh.Exists(k => BtCham(d.K, k, 0.02))) d.Nhac = "nằm sau cánh cửa khi cửa mở";
                    else if (chu != null) d.Nhac = "đè lên chữ \"" + chu.T + "\"";
                }
                double c = BtToiDoan(x, y, ux, uy, nua, kq[0].Fx, kq[0].Fy);
                if (c > gan + 1e-6) kq[0].Nhac += (kq[0].Nhac == "" ? "" : ", ") + "cách " + SoVn.VietGon(c, 2) + " m vì gần hơn không còn chỗ tường trống (nên trong " + SoVn.VietGon(gan, 1) + " m)";
                return kq;
            }
            return null;
        }

        /// Một lượt của BtCanh: cái đầu của bo cách ô không quá toi m. ne: 2 = tránh chữ và cánh cửa đang mở, 1 = chỉ tránh cánh, 0 = không tránh.
        static List<BtDo> BtCanhLuot(BtNen n, int i, double x, double y, double ux, double uy, double nua, int tranh, double canh, double muon, double toi, double trong, bool hep, int ne, BtCo[] bo)
        {
            List<BtDo> tot = null; double diem = double.MaxValue;
            foreach (int phia in new int[] { 1, -1 })
            {
                const double RA = 0.08;
                double[] goc = BtLenVien(n, i, x + ux * phia * (nua + RA), y + uy * phia * (nua + RA)); int vong = (int)goc[0];
                Func<double, double> cach = s => { double[] q = BtTaiVien(n, i, vong, s); return (q[0] - x) * (q[0] - x) + (q[1] - y) * (q[1] - y); };
                int di = cach(goc[1] + 0.1) >= cach(goc[1] - 0.1) ? 1 : -1;
                for (double t = 0; t <= 2 * toi; t += BT_BUOC)
                    for (int dao = 0; dao < (bo.Length > 1 ? 2 : 1); dao++)
                    {
                        double d = t + RA, s = goc[1] + di * t, diemNay = Math.Abs(d - muon) + ((phia == tranh || Math.Abs(tranh) == 2) && d < canh + 0.1 ? 5 : 0) + 0.3 * dao;
                        if (diemNay >= diem - 1e-9) continue;
                        List<BtDo> day = new List<BtDo>(); IEnumerable<BtCo> thu = dao == 0 ? bo : bo.Reverse(); BtCo truoc = null; double[] q0 = null;
                        foreach (BtCo c in thu)
                        {
                            if (truoc != null) s += di * (truoc.A + c.A + BT_HO);
                            double[] q = BtTaiVien(n, i, vong, s); q0 = q0 ?? q;
                            BtDo b = q[2] * q0[2] + q[3] * q0[3] < 0.99 ? null : BtThu(n, i, q[0] + q[2] * 0.3, q[1] + q[3] * 0.3, q[2], q[3], c, 0.9, c == bo[0] ? trong : 0, ne == 2, hep);
                            if (b == null || ne == 1 && n.Canh.Exists(k => BtCham(b.K, k, 0.02)) || c == bo[0] && BtToiDoan(x, y, ux, uy, nua, b.Fx, b.Fy) > toi + 1e-6 || !BtThong(n, x, y, ux, uy, nua, b)) { day = null; break; }
                            day.Add(b); truoc = c;
                        }
                        if (day == null) continue;
                        // Vòng sang tường bên cạnh góc: chỉ khi tường có cửa không còn chỗ
                        if (Math.Abs(q0[2] * ux + q0[3] * uy) > 0.3) diemNay += 0.4;
                        if (diemNay < diem - 1e-9) { diem = diemNay; tot = dao == 0 ? day : Enumerable.Reverse(day).ToList(); }
                    }
            }
            return tot;
        }

        /// Cạnh cửa c, phía phòng i: trong "sat_cua" m, hết chỗ thì tới "tim_cho_trong" m kèm cảnh báo.
        static List<BtDo> BtCanhCua(BtNen n, int i, CuaMp c, double muon, double trong, params BtCo[] bo)
        {
            int tranh = c.MoVe == i || c.MoVe == -2 ? BtHaiCanh(c) ? 2 : c.BanLe : 0; // cánh mở về phòng khác thì không che tường phía này
            return BtCanh(n, i, c.X, c.Y, c.Ux, c.Uy, c.Rong / 2, tranh, double.IsNaN(c.Canh) ? c.Rong : c.Canh, muon, BtSo("sat_cua"), BtSo("tim_cho_trong"), trong, bo);
        }

        /// Cửa hai cánh: không có một bản lề, cánh ngắn hơn hẳn ô.
        static bool BtHaiCanh(CuaMp c) { return c.BanLe == 0 && c.Canh > 0 && c.Canh < 0.75 * c.Rong; }

        /// Chỗ các cánh của cửa c chiếm khi mở vuông góc.
        static IEnumerable<BtKhoi> BtCanhMo(CuaMp c)
        {
            if (c.MoVe < 0 || !(c.Canh > 0)) yield break;
            double s = c.A == c.MoVe ? 1 : -1, vx = -c.Uy * s, vy = c.Ux * s;
            foreach (int le in BtHaiCanh(c) ? new int[] { 1, -1 } : c.BanLe != 0 ? new int[] { c.BanLe } : new int[0])
                yield return new BtKhoi { X = c.X + c.Ux * le * c.Rong / 2 + vx * c.Canh / 2, Y = c.Y + c.Uy * le * c.Rong / 2 + vy * c.Canh / 2, Ux = vx, Uy = vy, A = c.Canh / 2, B = 0.05 };
        }

        /// Ký hiệu nằm giữa ô cửa, dựa mặt tường phía phòng i.
        static BtDo BtTrenCua(BtNen n, int i, CuaMp c, BtCo co)
        {
            double s = c.A == i ? 1 : -1, nx = -c.Uy * s, ny = c.Ux * s, ra = double.MinValue;
            foreach (double a in new double[] { -1, 1 })
            {
                double q = a * (c.Rong / 2 + 0.15), x = c.X + c.Ux * q + nx * 0.7, y = c.Y + c.Uy * q + ny * 0.7;
                bool trong = n.Mb.Phong[i].Trong(x, y); double d = trong ? BtMat(n, x, y, nx, ny, 0.9, false) : double.NaN; List<CatVach> net = trong && double.IsNaN(d) ? n.Net.Cat(x, y, x - nx * 0.9, y - ny * 0.9) : null; if (net != null && net.Count > 0 && net[0].Loai == LoaiVach.Tuong && net[0].Vao >= 0.5) d = net[0].Vao; // gần hơn 0,5 m là tường ngăn cạnh cửa, không phải tường có cửa. Ô đọc rộng hơn cửa, lấn cả mảng tường cạnh cửa: lấy theo nét tường
                if (!double.IsNaN(d)) ra = Math.Max(ra, 0.7 - d); // âm: ô đọc lùi vào phòng so với mặt tường (mặt bằng có bậc tường cạnh cửa)
            }
            if (ra == double.MinValue) ra = 0.1;                        // không đọc được mặt tường cạnh cửa: coi tường dày 0,2 m
            return BtGan(i, c.X + nx * ra, c.Y + ny * ra, nx, ny, co);
        }

        /// Thiết bị có sẵn cùng loại, trong phòng i, cách (x, y) không quá r m; null = chưa có.
        static BtDo BtCoSan(BtNen n, int i, double x, double y, double r, Func<string, bool> laMa)
        {
            TbMp t = n.Mb.Tb.Where(b => b.Phong == i && laMa(b.Ma) && TinhDoRoi.Cach(new double[] { b.X, b.Y }, new double[] { x, y }) <= r).OrderBy(b => TinhDoRoi.Cach(new double[] { b.X, b.Y }, new double[] { x, y })).FirstOrDefault();
            return t == null ? null : BtTuTb(t);
        }
        static BtDo BtTuTb(TbMp t) { return new BtDo { Ma = t.Ma, X = t.X, Y = t.Y, Fx = t.Xt, Fy = t.Yt, Phong = t.Phong, CoSan = true }; }

        // ---------- chia theo quãng đường ----------
        static double[] BtDiem(BtDo d) { return new double[] { d.Fx + d.Nx * 0.3, d.Fy + d.Ny * 0.3, d.Phong }; }

        /// Điểm mẫu phủ kín phòng i, kể cả các góc: {x, y, i}.
        static List<double[]> BtMau(BtNen n, int i)
        {
            PhongMp p = n.Mb.Phong[i]; LuoiDiem l = new LuoiDiem(p, Math.Max(0.5, Math.Sqrt(p.A() / 400)), n.Mb.Vach);
            return Enumerable.Range(0, l.Trong.Length).Where(k => l.Trong[k]).Select(k => new double[] { l.X(k), l.Y(k), i })
                .Concat(p.Bien.Select(b => p.KeoVao(b[0], b[1], 0.05)).Where(q => p.Trong(q[0], q[1]) && !n.Mb.Vach.TrongTuong(q[0], q[1], LoaiVach.TatCa)).Select(q => new double[] { q[0], q[1], i })).ToList();
        }
        /// Điểm đi được trước mặt chỗ gắn tường gần (x, y) nhất của phòng i: {x, y, i}, như BtDiem của thiết bị đặt ở đó.
        static double[] BtDiemTuong(BtNen n, int i, double x, double y) { double[] q; PhongMp p = n.Mb.Phong[i]; p.ToiRanh(x, y, out q); q = p.KeoVao(q[0], q[1], 0.3); return new double[] { q[0], q[1], i }; }

        /// Thêm thiết bị tới khi mọi điểm của can có đường tới một cái trong co không quá max m, cái mới nối tiếp cái đã có nếu được, không gần cái đã có trong cùng phòng dưới thua m. Không thêm cái nào chỉ phủ được
        /// dưới 2 % số điểm mẫu của phòng: giữa gian quá rộng thì từ tường không với tới. dat: gắn lên tường gần chỗ đó, null = không được. Trả các điểm vẫn chưa đạt.
        /// lan: mỗi điểm cần chừng ấy cái trong tầm. toi: hàm đo từ một thiết bị (bỏ = quãng đường đi). cho: chỗ được thử {x, y, phòng, ...} (bỏ = tường gần các điểm của can).
        /// nguong: phần điểm mẫu của phòng mà dưới đó thì không thêm (bỏ = 2 %). bao: mỗi phòng phải đi xuyên một câu, false = gộp một câu.
        static List<double[]> BtPhu(BtNen n, List<double[]> co, List<double[]> can, double max, double thua, Func<double[], BtDo> dat, int lan = 1, Func<double[], Func<double[], double>> toi = null, List<double[]> cho = null, Func<double, double> nguong = null, bool bao = true)
        {
            toi = toi ?? n.Duong.Tu; nguong = nguong ?? (i => 0.02);
            double tam = max * 0.92; // chừa 8 % vì còn dời dọc tường
            Func<double[], double[], bool> sat = (a, b) => a[2] == b[2] && TinhDoRoi.Cach(a, b) < thua;
            Dictionary<double, int> tong = can.GroupBy(p => p[2]).ToDictionary(x => x.Key, x => x.Count());
            Func<IEnumerable<double[]>, bool> dang = ds => ds.GroupBy(p => p[2]).Any(x => x.Count() >= nguong(x.Key) * tong[x.Key]);
            List<Func<double[], double>> tu = co.Select(toi).ToList(); Func<double[], double> gan = p => lan == 1 ? tu.Select(f => f(p)).DefaultIfEmpty(double.MaxValue).Min() : tu.Count < lan ? double.MaxValue : tu.Select(f => f(p)).OrderBy(d => d).ElementAt(lan - 1);
            List<double[]> con = can.Where(p => gan(p) > max + 1e-6).ToList(), thu = con.OrderByDescending(gan).ToList();
            cho = cho ?? can.Select(p => BtDiemTuong(n, (int)p[2], p[0], p[1])).GroupBy(p => new { X = Math.Round(p[0]), Y = Math.Round(p[1]), I = p[2] }).Select(x => x.First()).ToList();
            while (thu.Count > 0)
            {
                // Loang cả tầng đắt, nên lọc bằng khoảng cách thẳng (không bao giờ dài hơn đường đi) trước
                KiemEsc(); double[] p = thu[0]; BtDo d = null;
                List<double[]> ung = cho.Where(c => TinhDoRoi.Cach(c, p) <= tam && !co.Exists(k => sat(k, c)) && dang(con.Where(q => TinhDoRoi.Cach(c, q) <= tam))).ToList();
                if (ung.Count > 0)
                {
                    Func<double[], double> f = n.Duong.Tu(p);
                    foreach (double[] c in ung.Where(c => f(c) <= tam).Select(c => { List<double> g = con.Select(q => TinhDoRoi.Cach(c, q)).Where(x => x <= tam).ToList(); return new { C = c, So = g.Count, Xa = g.Sum(), Noi = gan(c) <= tam }; })
                        .OrderByDescending(x => x.Noi).ThenByDescending(x => x.So).ThenBy(x => x.Xa).Take(10).Select(x => x.C).ToList())
                    {
                        d = dat(c); if (d == null) continue;
                        double[] q = BtDiem(d); Func<double[], double> moi = toi(q);
                        if (!co.Exists(k => sat(k, q)) && dang(con.Where(x => moi(x) <= max + 1e-6))) { n.Them(d); co.Add(q); tu.Add(moi); break; }
                        d = null;
                    }
                }
                if (d == null) { thu.RemoveAll(q => sat(p, q)); continue; }
                con = con.Where(q => gan(q) > max + 1e-6).ToList(); thu = thu.Where(q => gan(q) > max + 1e-6).OrderByDescending(gan).ToList();
            }
            n.Duong.BaoXuyen(co, can, !bao);
            return con;
        }

        /// Thêm thiết bị tới khi hai cái kề nhau cách không quá max m theo quãng đường đi; các cái không có đường đi tới nhau thì chia riêng trong từng cụm.
        /// Trả khoảng hở lớn nhất còn lại; mọi cụm đều đạt mà có từ hai cụm thì double.MaxValue: giữa các cụm chưa kiểm được.
        static double BtChiaKhe(BtNen n, List<double[]> co, List<double[]> cho, double max, Func<double[], BtDo> dat)
        {
            List<List<double[]>> cum = new List<List<double[]>>(); double lon = 0;
            foreach (double[] c in co) { List<double[]> k = cum.Find(x => n.Duong.Tu(x[0])(c) < double.MaxValue); if (k == null) cum.Add(k = new List<double[]>()); k.Add(c); }
            foreach (List<double[]> k in cum)
                while (true)
                {
                    KiemEsc();
                    int[] doan; double ho = TinhDoRoi.KhoangCachBien(k, out doan, n.Duong.Tu); BtDo d = null;
                    if (ho > max + 1e-6)
                    {
                        Func<double[], double> a = n.Duong.Tu(k[doan[0]]), b = n.Duong.Tu(k[doan[1]]); double buoc = ho / Math.Ceiling(ho / (max * 0.92));
                        foreach (double[] c in cho.Where(p => a(p) < double.MaxValue && b(p) < double.MaxValue).OrderBy(p => Math.Abs(a(p) - buoc) + Math.Abs(a(p) + b(p) - ho)).Take(10).ToList())
                        {
                            d = dat(c); if (d != null && Math.Max(a(BtDiem(d)), b(BtDiem(d))) < ho - 0.5) break;
                            d = null;
                        }
                    }
                    if (d == null) { lon = Math.Max(lon, ho); break; }
                    n.Them(d); k.Add(BtDiem(d)); co.Add(BtDiem(d));
                }
            return lon <= max + 1e-6 && cum.Count > 1 ? double.MaxValue : lon;
        }

        // ---------- vẽ, kết quả ----------
        /// Vẽ các thiết bị mới của mọi tầng, trả kết quả bước 2. dau: khoá XData ghi vào block để gọi lại thì thay (bỏ = không ghi).
        static Dictionary<string, object> BtVe(GoiSpec g, List<BtNen> ds, string dau = null)
        {
            List<object> dat = new List<object>(); SortedDictionary<string, int> so = new SortedDictionary<string, int>(StringComparer.Ordinal); int coSan = 0;
            foreach (BtNen n in ds)
                foreach (BtDo d in n.Dat)
                {
                    Dictionary<string, object> k = new Dictionary<string, object> { { "ma", d.Ma }, { "p", n.Ra2(d.X, d.Y) } };
                    if (d.CoSan) { k["co_san"] = true; coSan++; }
                    else
                    {
                        double[] w = n.Wcs(d.X, d.Y); Point3d p = new Point3d(w[0], w[1], 0);
                        ObjectId id = ChenThietBi(g.Db, g.Tr, d.Co.V, p, 0.001 / n.Mb.M, d.Goc);
                        if (d.Bien != "") ((BlockReference)g.Tr.GetObject(id, OpenMode.ForWrite)).BlockTableRecord = BtBienTheHuong(g, d.Bien);
                        if (dau != null) TT_GhiXData(g.Db, g.Tr, (Entity)g.Tr.GetObject(id, OpenMode.ForWrite), new Dictionary<string, string> { { dau, "1" } });
                        g.Ve++; MoHop(g, new Extents3d(p, p));
                        int c; so.TryGetValue(d.Ma, out c); so[d.Ma] = c + 1;
                        k["goc"] = Math.Round(d.Goc * 180 / Math.PI, 1);
                    }
                    if (d.LyDo != "") k["ly_do"] = d.LyDo;
                    if (d.CanCu != "") k["can_cu"] = d.CanCu;
                    dat.Add(k);
                }
            return new Dictionary<string, object> { { "buoc", 2 }, { "so", so }, { "co_san", coSan }, { "dat", dat }, { "canh_bao", ds.SelectMany(n => n.Bao).Distinct().ToList() } };
        }

        static BtDo BtGhi(BtDo d, string lyDo, string canCu) { d.LyDo = lyDo; d.CanCu = canCu; return d; }
    }
}
