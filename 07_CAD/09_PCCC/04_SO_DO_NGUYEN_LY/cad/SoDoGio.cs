// Thao tác spec "so_do" he:"gio": sơ đồ nguyên lý hút khói, bù khí, tăng áp của cả nhà. Đầu vào: 07_CAD/01_TRI_THUC_VE/TU_VUNG.md.
// Phần vẽ: SoDoGioVe.cs. Cách vẽ, nguồn từng chi tiết: 07_CAD/01_TRI_THUC_VE/ve/so-do-nguyen-ly.md. Kích thước viết theo mm trên giấy, gốc (0, 0) = đầu trái vạch sàn thấp nhất.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.TangAp;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string GIO = LAYER_SO_DO + "_GIO_", GIO_HUT = GIO + "HUT", GIO_CAP = GIO + "CAP", GIO_MIENG = GIO + "MIENG", GIO_CHU = GIO + "CHU", GIO_SAN = GIO + "TANG", GIO_QUAT = GIO + "QUAT", GIO_VUNG = GIO + "VUNG",
            GIO_CAPQ = LAYER_SO_DO + "_CAP_QUAT", GIO_CAPT = LAYER_SO_DO + "_CAP_DK_FR";
        const double GIO_H = 42, GIO_TEN = 3.5, GIO_C = 1.8;             // khoảng hai vạch sàn, chữ tên tầng, chữ nhãn: đo trên hai mẫu người dùng gửi
        const double GIO_YHUT = 31, GIO_YBU = 14.5, GIO_YDEM = 20, GIO_YQUAT = 28, GIO_YMAI = 12, GIO_YCAP = 37; // cao so với vạch sàn: nhánh hút, nhánh bù, nhánh tăng áp, tim quạt đặt tại tầng, tim quạt trên mái, cáp của quạt tại tầng
        const double GIO_PHAI = 40, GIO_TUONG = 20, GIO_BUONG = 24, GIO_VAN = 9.2, GIO_BUOC = 30, GIO_TU = 34; // hai trục hút kề nhau, trục tới vách buồng, rộng buồng, rộng van, khoảng hai miệng, đỉnh tủ
        const int GIO_MIENG_VE = 4;                                     // vẽ tối đa bấy nhiêu miệng một nhánh, hơn thì ghi số
        static readonly string[] GIO_LOAI = { "hut", "bu", "lam", "dem", "dem_tm", "thang", "gieng", "mai", "nap" };
        static readonly string[] GIO_MA = { "QUAT_HUT_KHOI", "QUAT_BU_KHI", "QUAT_TANG_AP", "TU_QUAT", "VAN_MFD", "CUA_TROI", "LOUVER", "VAN_XA_AP", "MIENG_BU", "BC_TT", "NUT_KHOI" };

        class TangGio
        {
            public string Nhanh, Mieng, Xa; public int So, Nhan = 1;    // Xa: cỡ van xả áp, "" = không có; Nhan: số tầng thật gộp trong hàng này
            public string[] Doan = new string[0];                       // cỡ từng khúc ống giữa hai miệng, từ miệng xa nhất về quạt; rỗng = đều là Nhanh
            public string[] Co = new string[0];                         // cỡ từng miệng hút, xa quạt nhất trước, khi hệ có nhiều cỡ
            public string MiengThu(int i) { return i < Co.Length ? Co[i] : Mieng; }
            public int SoVe { get { return Math.Max(1, Math.Min(GIO_MIENG_VE, So)); } }
            public string Khuc(int i) { return Doan.Length == SoVe ? Doan[i] : Nhanh; }
        }
        /// Một hệ = một cột ống, một quạt (Sl quạt giống nhau vẽ một). Dat: hàng đặt quạt, bằng số hàng = trên mái.
        class HeGio
        {
            public string Loai, Ten, Vung, Cua, Ong; public double Q, Pa, Dt, X, Vach; public int Dat, Sl, SoTang, EiOng, EiNhanh, EiVan; public bool Van, CoTruc, Ham; public KieuDem Kieu; // Vach: trục tới tường ngoài của quạt đặt tại tầng; Ham: quạt ở tầng hầm
            public SortedDictionary<int, TangGio> Tang = new SortedDictionary<int, TangGio>();
            public bool Hut { get { return Loai == "hut"; } }
            public bool HanhLang { get { return Loai == "hut" || Loai == "bu" || Loai == "lam"; } }
            public bool TrenMai { get { return Loai == "mai" || Loai == "nap"; } }
            public bool CoQuat { get { return Loai != "lam" && Loai != "nap"; } }
            public int Thap { get { return Tang.Keys.First(); } }
            public int Cao { get { return Tang.Keys.Last(); } }
            public double YNhanh(int i) { return i * GIO_H + (Hut || Loai == "gieng" ? GIO_YHUT : Loai == "bu" ? GIO_YBU : GIO_YDEM); }
            /// Giếng thang máy chỉ thổi ở đầu gần quạt (đỉnh, hoặc chân khi quạt đặt dưới cùng), xả ở đầu kia; hệ khác mỗi tầng một nhánh.
            public IEnumerable<int> Nhanh { get { return Loai == "gieng" ? new List<int> { Dat <= Thap ? Thap : Cao } : Tang.Keys.ToList(); } }
            public int HangXa { get { return Dat <= Thap ? Cao : Thap; } }
            /// Hệ bù, lam này cấp cho hệ hút h: cùng tầng, và khai "cua" thì phải đúng tên.
            public bool BuCho(HeGio h) { return (Loai == "bu" || Loai == "lam") && (Cua == "" || string.Equals(Cua, h.Ten, StringComparison.OrdinalIgnoreCase)) && (h.TrenMai || h.Hut && h.Tang.Keys.Any(Tang.ContainsKey)); }
            /// Chỗ nhánh tầng i nối vào trục: nhánh xa quạt nhất dừng trước trục 3 mm, GioTruc vẽ nốt liền với trục để góc bo tròn.
            public double XNoi(int i) { return !CoTruc || i == Xa ? X + (Hut ? -3 : 3) : X; }
            public double YQuat; public int Xa { get { return Nhanh.OrderByDescending(i => Math.Abs(YNhanh(i) - YQuat)).First(); } }
        }
        class KyHieuGio { public string Ma, Lop = GIO_QUAT; public double X, Y, R, C; public bool Giua; }
        class DuongGio { public string Lop; public double Day; public List<double[]> P = new List<double[]>(); }

        /// Hình đang dựng: ống và cáp gom lại, vẽ sau cùng để biết chỗ nào cắt ống đứng mà đặt cung nhảy.
        class HinhGio
        {
            public readonly HinhPhang H = new HinhPhang(); public readonly List<KyHieuGio> Khoi = new List<KyHieuGio>(); 
            readonly List<DuongGio> duong = new List<DuongGio>();
            public void Lop(string ten, short mau, int net, bool dut) { H.Lop[ten] = new LopPhang { Mau = mau, Net = net, Dut = dut }; }
            public NetPhang Net(string lop, bool kin, bool to, params double[] p)
            {
                NetPhang n = new NetPhang { Lop = lop, Kin = kin, To = to };
                for (int i = 0; i + 1 < p.Length; i += 2) n.Dinh.Add(new double[] { p[i], p[i + 1], 0 });
                H.Net.Add(n); return n;
            }
            public void Hop(string lop, double x0, double y0, double x1, double y1) { Net(lop, true, false, x0, y0, x1, y0, x1, y1, x0, y1); }
            public void Chu(double x, double y, int can, string chu, double cao = GIO_C, double goc = 0) { H.Chu.Add(new ChuPhang { Lop = GIO_CHU, U = x, V = y, Cao = cao, Can = can, Goc = goc, Chu = chu }); }
            /// Mũi tên đặc, đầu nhọn tại (x, y).
            public void Ten(string lop, double x, double y, double dx, double dy, double dai = 3)
            {
                double bx = x - dx * dai, by = y - dy * dai, w = dai * 0.28;
                Net(lop, true, true, x, y, bx - dy * w, by + dx * w, bx + dy * w, by - dx * w);
            }
            /// Mũi tên gãy chỉ chiều gió ở miệng: gốc (x, y), hướng (dx, dy).
            public void Gay(double x, double y, double dx, double dy, double dai)
            {
                Func<double, double, double[]> p = (a, b) => new double[] { x + dx * a - dy * b, y + dy * a + dx * b };
                double[] q0 = p(0, 0.7), q1 = p(dai * 0.5, 0.7), q2 = p(dai * 0.3, -0.7), q3 = p(dai - 1.2, -0.7), q4 = p(dai, -0.7);
                Net(GIO_MIENG, false, false, q0[0], q0[1], q1[0], q1[1], q2[0], q2[1], q3[0], q3[1]); Ten(GIO_MIENG, q4[0], q4[1], dx, dy, 1.4);
            }
            public void Duong(string lop, double day, params double[] p)
            {
                DuongGio d = new DuongGio { Lop = lop, Day = day };
                for (int i = 0; i + 1 < p.Length; i += 2) d.P.Add(new double[] { p[i], p[i + 1] });
                duong.Add(d);
            }
            /// Vẽ mọi ống, cáp: góc bo tròn, đoạn ngang cắt ống đứng thì nhảy cung.
            public void VeDuong()
            {
                List<double[]> dung = new List<double[]>();
                foreach (DuongGio d in duong.Where(x => x.Day > 0))
                    for (int i = 0; i + 1 < d.P.Count; i++) if (d.P[i][0] == d.P[i + 1][0]) dung.Add(new double[] { d.P[i][0], Math.Min(d.P[i][1], d.P[i + 1][1]), Math.Max(d.P[i][1], d.P[i + 1][1]) });
                const double R = 2, NHAY = 1.3;
                foreach (DuongGio d in duong)
                {
                    NetPhang n = new NetPhang { Lop = d.Lop, Day = d.Day }; int cuoi = d.P.Count - 1;
                    Func<int, double> dai = i => Math.Abs(d.P[i + 1][0] - d.P[i][0]) + Math.Abs(d.P[i + 1][1] - d.P[i][1]);
                    for (int i = 0; i < cuoi; i++)
                    {
                        double[] a = d.P[i], b = d.P[i + 1]; double l = dai(i), ux = (b[0] - a[0]) / l, uy = (b[1] - a[1]) / l;
                        double r0 = i == 0 ? 0 : Math.Min(R, Math.Min(l, dai(i - 1)) / 2), r1 = i == cuoi - 1 ? 0 : Math.Min(R, Math.Min(l, dai(i + 1)) / 2);
                        n.Dinh.Add(new double[] { a[0] + ux * r0, a[1] + uy * r0, 0 });
                        if (uy == 0)
                            foreach (double x in dung.Where(v => v[1] < a[1] - 0.01 && v[2] > a[1] + 0.01 && (v[0] - a[0]) * ux > r0 + NHAY && (b[0] - v[0]) * ux > r1 + NHAY).Select(v => v[0]).Distinct().OrderBy(v => v * ux))
                            {
                                n.Dinh.Add(new double[] { x - ux * NHAY, a[1], -ux }); n.Dinh.Add(new double[] { x + ux * NHAY, a[1], 0 }); // ux > 0: bulge âm là cung phía trên
                            }
                        double bo = 0;
                        if (r1 > 0) { double[] c = d.P[i + 2]; bo = Math.Sign(ux * (c[1] - b[1]) - uy * (c[0] - b[0])) * Math.Tan(Math.PI / 8); }
                        n.Dinh.Add(new double[] { b[0] - ux * r1, b[1] - uy * r1, bo });
                    }
                    H.Net.Add(n);
                }
            }
        }

        static void SoDoGio(GoiSpec g, Dictionary<string, object> o)
        {
            BtNapDuLieu(); // EI ống, van hút: 03_DU_LIEU/bo_tri_chuong_exit.json; EI ống, van cấp: phép tính 14 (tang_ap.json)
            List<string> bao = new List<string>(), thieu = new List<string>();
            double u = LaySo(o, "cao", 0.001 / HeSoMet(g.Db) * LaySo(NhomKyHieu("chu"), "cao", 250)) / 2.5; // 1 mm trên giấy
            if (!(u > 0)) throw new System.Exception("\"cao\" phải > 0");
            Point3d p0 = Lay(o, "p") == null ? new Point3d(g.Gx, g.Gy, 0) : P(g, Lay(o, "p"), "p");

            // --- hệ: khai trong spec, chỗ thiếu lấy ở phép tính 13, 14 của chính bản vẽ này ---
            List<Dictionary<string, object>> phien = GioPhien(g, bao), khai = new List<Dictionary<string, object>>();
            if (Lay(o, "quat") == null) khai = phien;
            else
                foreach (object x in DS(Lay(o, "quat"), "quat"))
                {
                    Dictionary<string, object> q = x as Dictionary<string, object>; if (q == null) throw new System.Exception("mỗi phần tử \"quat\" phải là {\"loai\",\"ten\",\"q\",\"pa\",\"ong\",\"nhanh\",\"mieng\"}");
                    q = new Dictionary<string, object>(q); string ten = LayChu(q, "ten", "").Trim();
                    Dictionary<string, object> cu = ten == "" ? null : phien.Find(y => string.Equals((string)y["ten"], ten, StringComparison.OrdinalIgnoreCase));
                    if (cu != null && q.ContainsKey("nhanh")) cu.Remove("doan"); // khai cỡ nhánh, cỡ miệng thì bỏ cỡ từng khúc, từng miệng đã tính
                    if (cu != null && q.ContainsKey("mieng")) cu.Remove("co_mieng");
                    if (cu != null) foreach (KeyValuePair<string, object> kv in cu) if (!q.ContainsKey(kv.Key)) q[kv.Key] = kv.Value;
                    khai.Add(q);
                }
            if (khai.Count == 0) throw new System.Exception("chưa có hệ nào: tính hút khói, tăng áp trên bản vẽ này trước, hoặc khai \"quat\":[{\"loai\":\"hut\",\"q\":m³/h,\"pa\":Pa,\"ong\":\"800x400\",\"nhanh\":\"800x200\",\"mieng\":\"500x500\",\"so_mieng\":2}]");
            List<double?> cot; string mai = "MÁI"; List<string> tang = GioTang(o, khai, out cot);
            Func<Dictionary<string, object>, bool> chiMai = q => { IList t = Lay(q, "tang") as IList; return t != null && t.Count > 0 && t.Cast<object>().All(x => GioLaMai(x is Dictionary<string, object> ? LayChu((Dictionary<string, object>)x, "ten", "") : Convert.ToString(x, CultureInfo.InvariantCulture))); };
            if (khai.Exists(x => chiMai(x))) mai = "ĐỈNH MÁI";               // có hệ chỉ phục vụ gian ở tầng mái: mái là một hàng như tầng khác
            else if (GioLaMai(tang[tang.Count - 1])) { mai = tang[tang.Count - 1]; tang.RemoveAt(tang.Count - 1); }
            if (tang.Count == 0) throw new System.Exception("\"tang\" chỉ có mái");
            List<HeGio> he = new List<HeGio>();
            foreach (Dictionary<string, object> q in khai) he.Add(GioDoc(q, tang, mai, he.Count + 1, thieu));
            foreach (HeGio h in he) if (he.Exists(x => x != h && x.Ten == h.Ten)) throw new System.Exception("hai hệ cùng tên " + h.Ten);
            List<string> khongBu = he.Where(h => h.Hut && h.Tang.Keys.Any(i => !he.Exists(b => b.BuCho(h) && b.Tang.ContainsKey(i))) || h.Loai == "mai" && !he.Exists(b => b.BuCho(h))).Select(h => h.Ten).ToList(),
                buThua = he.Where(b => (b.Loai == "bu" || b.Loai == "lam") && !he.Exists(h => b.BuCho(h))).Select(b => b.Ten).ToList();
            if (khongBu.Count > 0) bao.Add("Chưa có bù khí ở tầng được hút: " + string.Join(", ", khongBu) + ". Có hút khói phải có bù khí (QCVN 06:2022/BXD, D.14.5): thêm \"bu\" hoặc \"lam\".");
            if (buThua.Count > 0) bao.Add("Bù khí không có hút khói tương ứng: " + string.Join(", ", buThua) + ". Không được cấp không khí bù riêng (QCVN 06:2022/BXD, D.1.6): thêm hệ hút, hoặc sửa \"cua\" (tên hệ hút được bù), \"tang\".");
            if (LayCo(o, "gop", true)) GioGop(he, ref tang, ref cot);

            HinhGio v = GioVe(he, tang, cot, mai);
            if (thieu.Count > 0) bao.Insert(0, "Chưa có số, sơ đồ ghi \"...\": " + string.Join("; ", thieu) + ".");
            // đếm theo tầng thật, không theo hàng đã gộp
            int van = he.Where(h => h.Van).Sum(h => h.Tang.Values.Sum(t => t.Nhan)), mieng = he.Sum(h => h.Nhanh.Sum(i => Math.Max(1, h.Tang[i].So) * (h.Loai == "gieng" ? 1 : h.Tang[i].Nhan))), xaAp = he.Sum(h => h.Loai == "gieng" ? (h.Tang[h.HangXa].Xa != "" ? 1 : 0) : h.Tang.Values.Where(t => t.Xa != "").Sum(t => t.Nhan));
            if (van > 0) bao.Add("Chưa vẽ dây của " + van + " van MFD: chờ người dùng chốt đấu về tủ điều khiển quạt hay tủ báo cháy.");

            // --- kiểm chỗ đặt rồi mới vẽ; gọi lại cùng p thì thay đúng hình cũ ---
            double mm = HeSoMet(g.Db) * 1000; double[] hb = v.H.Hop(), hv = { p0.X + hb[0] * u, p0.Y + hb[1] * u, p0.X + hb[2] * u, p0.Y + hb[3] * u };
            string khoa = "gio;" + Math.Round(p0.X * mm).ToString("0", CultureInfo.InvariantCulture) + ";" + Math.Round(p0.Y * mm).ToString("0", CultureInfo.InvariantCulture);
            double[] dm = CcDeSoDo(g, hv, khoa);
            if (dm != null) throw new System.Exception("sơ đồ (" + CcChuHop(g, hv) + ") đè sơ đồ, bảng tính đã vẽ (" + CcChuHop(g, dm) + "): đặt \"p\" ở [" + CcTron(dm[2] + p0.X - hv[0] + 20 * u - g.Gx) + "," + CcTron(p0.Y - g.Gy) + "]");
            int de = CcDemDe(g, hv, khoa); if (de > 0) bao.Add("Sơ đồ (" + CcChuHop(g, hv) + ") đè lên " + de + " đối tượng có sẵn: đổi \"p\".");
            Dictionary<string, string> dau = new Dictionary<string, string> { { "sodo", "phang" }, { "phang", khoa } };
            v.H.PhongTo(u * HeSoMet(g.Db));
            using (Transaction tr = g.Db.TransactionManager.StartTransaction())
            {
                TT_DamBaoApp(g.Db, tr); g.Xoa += TT_XoaTheoDau(g.Db, tr, "phang", khoa);
                Extents3d hop; g.Ve += TT_VeHinhPhang(g.Db, tr, v.H, p0, 2.5 * u, dau, out hop, new double[] { 0, 0 }); MoHop(g, hop);
                tr.Commit();
            }
            foreach (KyHieuGio b in v.Khoi)
            {
                VatTu vt = TimMa(g.Dm, b.Ma); Extents3d x = HopBlock(g, vt, 1, false);
                double k = Math.Min(b.R * u / (x.MaxPoint.X - x.MinPoint.X), b.C * u / (x.MaxPoint.Y - x.MinPoint.Y));
                Point3d p = new Point3d(p0.X + b.X * u, p0.Y + b.Y * u, 0);
                if (b.Giua) p = new Point3d(p.X - k * (x.MinPoint.X + x.MaxPoint.X) / 2, p.Y - k * (x.MinPoint.Y + x.MaxPoint.Y) / 2, 0);
                BlockReference br = (BlockReference)g.Tr.GetObject(ChenThietBi(g.Db, g.Tr, vt, p, k, 0), OpenMode.ForWrite);
                br.LayerId = DamBaoLayer(g.Db, g.Tr, b.Lop, (short)v.H.Lop[b.Lop].Mau); TT_GhiXData(g.Db, g.Tr, br, TT_KemHandle(br, dau)); g.Ve++;
            }
            Dictionary<string, object> kq = new Dictionary<string, object> { { "op", "so_do" }, { "he", "gio" }, { "quat", he.Where(h => h.CoQuat).Sum(h => h.Sl) }, { "mfd", van }, { "mieng", mieng }, { "xa_ap", xaAp }, { "tang", tang },
                { "nguon", Lay(o, "quat") == null ? "phien" : phien.Count > 0 ? "spec, phien" : "spec" } };
            if (bao.Count > 0) kq["canh_bao"] = bao;
            g.KqDoc.Add(kq);
        }

        // ---------- đọc ----------

        /// Tên các tầng, dưới lên: "tang" là số tầng, hoặc mảng tên / {"ten","cot"}; bỏ thì gom tên tầng của các hệ lấy từ phép tính.
        static List<string> GioTang(Dictionary<string, object> o, List<Dictionary<string, object>> he, out List<double?> cot)
        {
            List<string> ten = new List<string>(); cot = new List<double?>(); object ot = Lay(o, "tang");
            if (ot is int) { if ((int)ot < 1 || (int)ot > 200) throw new System.Exception("\"tang\": số tầng từ 1 đến 200"); for (int i = 1; i <= (int)ot; i++) ten.Add("TẦNG " + i); }
            else if (ot != null)
                foreach (object x in DS(ot, "tang"))
                {
                    Dictionary<string, object> t = x as Dictionary<string, object>; string s = (t == null ? x as string : LayChu(t, "ten", "")) ?? "";
                    if (s.Trim() == "") throw new System.Exception("\"tang\": tầng thứ " + (ten.Count + 1) + " thiếu tên");
                    ten.Add(s.Trim()); cot.Add(t == null || Lay(t, "cot") == null ? (double?)null : SoDc(Lay(t, "cot"), 0, s + ": \"cot\""));
                }
            else
            {
                List<string> khoa = new List<string>(); string loi;
                foreach (object x in he.SelectMany(h => (Lay(h, "tang") as IList ?? new object[0]).Cast<object>())) foreach (string k in TangTa.Doc(x is Dictionary<string, object> ? LayChu((Dictionary<string, object>)x, "ten", "") : Convert.ToString(x, CultureInfo.InvariantCulture), out loi)) if (k != "" && !khoa.Contains(k)) khoa.Add(k);
                TangTa.Xep(khoa); ten.AddRange(khoa.Select(k => TangTa.Ten(k).ToUpper()));
            }
            if (ten.Count == 0) throw new System.Exception("thiếu \"tang\": số tầng, hoặc mảng tên tầng từ dưới lên");
            if (ten.Distinct(StringComparer.OrdinalIgnoreCase).Count() < ten.Count) throw new System.Exception("\"tang\" có hai tầng cùng tên");
            while (cot.Count < ten.Count) cot.Add(null);
            return ten;
        }

        /// Hàng của một tên tầng: trùng chữ, không thì trùng nghĩa ("T2" là "TẦNG 2"); -1 = không có.
        static int GioHang(List<string> tang, string ten)
        {
            int i = tang.FindIndex(t => string.Equals(t, ten.Trim(), StringComparison.OrdinalIgnoreCase)); string loi; if (i >= 0) return i;
            string k = string.Join(",", TangTa.Doc(ten, out loi)); return tang.FindIndex(t => string.Join(",", TangTa.Doc(t, out loi)) == k);
        }

        static bool GioLaMai(string tang) { return Regex.IsMatch(ChuVn.BoDau(tang).Trim(), "^(tang )?mai$", RegexOptions.IgnoreCase); }
        static bool GioHam(string tang) { return Regex.IsMatch(ChuVn.BoDau(tang), @"^(tang |ban )*(ham|b\d)", RegexOptions.IgnoreCase); }

        static string GioCo(Dictionary<string, object> q, string khoa, string he)
        {
            string s = LayChu(q, khoa, "").Trim().ToLowerInvariant().Replace('×', 'x').Replace(" ", ""); if (s == "") return null;
            if (!Regex.IsMatch(s, @"^\d{2,4}x\d{2,4}$")) throw new System.Exception(he + ": \"" + khoa + "\" phải là cỡ mm dạng \"800x400\", đang là \"" + s + "\"");
            return s;
        }

        static HeGio GioDoc(Dictionary<string, object> q, List<string> tang, string mai, int stt, List<string> thieu)
        {
            HeGio h = new HeGio { Loai = LayChu(q, "loai", "").ToLowerInvariant(), Ten = LayChu(q, "ten", "").Trim(), Vung = LayChu(q, "vung", "hanh_lang").ToLowerInvariant(), Cua = LayChu(q, "cua", "").Trim(), Sl = Math.Max(1, SoDem(Lay(q, "sl"), "\"sl\"")) };
            if (!GIO_LOAI.Contains(h.Loai)) throw new System.Exception("\"quat\" thứ " + stt + ": \"loai\" chỉ có " + string.Join(", ", GIO_LOAI) + "; đang là \"" + h.Loai + "\"");
            string diem = LayChu(q, "diem", h.Loai == "dem_tm" ? "b" : "d").ToLowerInvariant(); if (h.Loai == "dem_tm") h.Loai = "dem";
            if (h.Ten == "") h.Ten = (h.Hut || h.Loai == "mai" ? "HK-" : h.Loai == "bu" || h.Loai == "lam" ? "BK-" : h.Loai == "nap" ? "NK-" : "TA-") + stt.ToString("00");
            if (h.Loai == "dem" && (h.Kieu = ThamSoTa.KIEU.FirstOrDefault(k => k.Diem == diem)) == null) throw new System.Exception(h.Ten + ": \"diem\" là điểm của QCVN 06 D.10 cho khoang đệm (" + string.Join(", ", ThamSoTa.KIEU.Select(k => k.Diem)) + "), đang là \"" + diem + "\"");
            if (h.Vung != "hanh_lang" && h.Vung != "phong" && h.Vung != "gara") throw new System.Exception(h.Ten + ": \"vung\" chỉ có hanh_lang, phong, gara");
            h.Q = LaySo(q, "q", 0); h.Pa = LaySo(q, "pa", 0); h.Dt = LaySo(q, "dt", 0); if (h.Q < 0 || h.Pa < 0 || h.Dt < 0) throw new System.Exception(h.Ten + ": \"q\", \"pa\", \"dt\" không âm");
            h.Ong = GioCo(q, "ong", h.Ten); string nhanh = GioCo(q, "nhanh", h.Ten), mieng = GioCo(q, "mieng", h.Ten); int so = SoDem(Lay(q, "so_mieng"), h.Ten + ": \"so_mieng\"");
            h.Dat = tang.Count;
            Func<string, string[]> dsCo = k => Lay(q, k) == null ? new string[0] : DS(Lay(q, k), k).Cast<string>().ToArray(); string[] doan = dsCo("doan"), coMieng = dsCo("co_mieng");
            Func<Dictionary<string, object>, string> xa = d => Lay(d, "xa_ap") == null ? null : Convert.ToString(Lay(d, "xa_ap"), CultureInfo.InvariantCulture) == "0" ? "" : GioCo(d, "xa_ap", h.Ten);
            string xaChung = xa(q) ?? (h.Loai == "dem" || h.Loai == "gieng" ? "..." : "");
            if (!h.TrenMai)
            {
                if (Lay(q, "tang") == null) for (int i = 0; i < tang.Count; i++) h.Tang[i] = new TangGio { Nhanh = nhanh, Mieng = mieng, So = so, Doan = doan, Co = coMieng, Xa = xaChung };
                else
                    foreach (object x in DS(Lay(q, "tang"), "tang"))
                    {
                        Dictionary<string, object> t = x as Dictionary<string, object>; string ten = t == null ? Convert.ToString(x, CultureInfo.InvariantCulture) : LayChu(t, "ten", ""); int i = GioHang(tang, ten);
                        if (i < 0 && GioLaMai(ten) && DS(Lay(q, "tang"), "tang").Count > 1) continue; // buồng thang có cửa ra mái: mái là vạch trên cùng, không phải một hàng
                        if (i < 0) throw new System.Exception(h.Ten + ": tầng \"" + ten + "\" không có trong \"tang\" (" + string.Join(", ", tang) + ")");
                        if (t == null) t = new Dictionary<string, object>();
                        h.Tang[i] = new TangGio { Nhanh = GioCo(t, "nhanh", h.Ten) ?? nhanh, Mieng = GioCo(t, "mieng", h.Ten) ?? mieng, So = Lay(t, "so_mieng") == null ? so : SoDem(Lay(t, "so_mieng"), h.Ten + ": \"so_mieng\""), Doan = doan, Co = coMieng, Xa = xa(t) ?? xaChung };
                    }
                if (h.Tang.Count == 0) throw new System.Exception(h.Ten + ": \"tang\" rỗng"); h.SoTang = h.Tang.Count;
                string dat = LayChu(q, "dat", mai);
                if (!string.Equals(dat, mai, StringComparison.OrdinalIgnoreCase) && !GioLaMai(dat) && (h.Dat = GioHang(tang, dat)) < 0) throw new System.Exception(h.Ten + ": \"dat\" (chỗ đặt quạt) không phải tầng nào: " + dat);
            }
            // D.9 c, D.13 d: nhánh rẽ từ trục có van thường đóng; D.13 e: hệ chỉ một khoang đệm không cần van; buồng thang, giếng thang không có van
            h.CoTruc = !h.TrenMai && h.Loai != "lam" && (h.Loai == "gieng" ? h.Dat != h.Nhanh.First() : h.Tang.Count > 1 || h.Dat != h.Thap);
            h.Van = h.Loai == "dem" ? h.Tang.Count > 1 : (h.Hut || h.Loai == "bu") && h.CoTruc || h.Hut && LayCo(q, "mfd", false); // mfd: mặt bằng đã vẽ van cho hệ không có trục
            Func<string, int> ei = k => (int)HangSo.So(PhienTangAp.DU_LIEU, k); string vung = h.Vung == "gara" ? "gara" : h.Vung == "phong" ? "phong" : "hl";
            if (h.Hut) { h.EiOng = (int)BtSo("gio_ei_truc_" + vung); h.EiNhanh = (int)BtSo(vung == "gara" ? "gio_ei_truc_gara" : "gio_ei_nhanh"); h.EiVan = (int)BtSo("gio_ei_van_" + vung); }
            else if (h.Loai == "dem") { h.EiOng = h.EiNhanh = ei(h.Kieu.EiOng); h.EiVan = ei(h.Kieu.EiVan); }
            else { h.EiOng = h.EiNhanh = ei(h.Loai == "bu" && vung == "gara" ? "ei_ong_n" : "ei_ong_trong"); h.EiVan = ei("ei_van_khac"); }
            if (Lay(q, "ei") != null) h.EiNhanh = SoDem(Lay(q, "ei"), "\"ei\""); if (Lay(q, "ei_truc") != null) h.EiOng = SoDem(Lay(q, "ei_truc"), "\"ei_truc\""); // số của phép tính 13, 14, kể cả ô người dùng đã chọn
            if (!h.CoTruc) foreach (TangGio t in h.Tang.Values) t.Nhanh = t.Nhanh ?? h.Ong;

            List<string> th = new List<string>();
            if (h.CoQuat && h.Q == 0) th.Add("Q"); if (h.CoQuat && h.Pa == 0) th.Add("Pa"); if (h.CoTruc && h.Ong == null) th.Add("cỡ trục (ong)");
            if (!h.TrenMai && h.Loai != "lam" && h.Loai != "gieng" && h.Tang.Values.Any(t => t.Nhanh == null)) th.Add("cỡ nhánh (nhanh)");
            if (!h.TrenMai && !(h.Loai == "lam" && h.Dt > 0) && h.Tang.Values.Any(t => t.Mieng == null)) th.Add("cỡ miệng (mieng)");
            if ((h.Hut || h.Loai == "bu") && h.Tang.Values.Any(t => t.So == 0)) th.Add("số miệng (so_mieng), đang vẽ 1");
            if (h.Loai == "gieng" ? h.Tang[h.HangXa].Xa == "..." : h.Tang.Values.Any(t => t.Xa == "...")) th.Add("cỡ van xả áp (xa_ap, \"0\" = không cần)");
            if (th.Count > 0) thieu.Add(h.Ten + ": " + string.Join(", ", th));
            return h;
        }

        /// Hệ đã tính ở phép tính 13, 14 của bản vẽ này, viết lại y như một phần tử "quat" của spec.
        static List<Dictionary<string, object>> GioPhien(GoiSpec g, List<string> bao)
        {
            List<Dictionary<string, object>> ds = new List<Dictionary<string, object>>();
            Dictionary<string, List<string>> mb = GioMatBang(g.Db);      // chữ trên mặt bằng là số đã giao: sơ đồ ghi y như vậy
            Action<Dictionary<string, object>, string, int, int> co = (d, k, r, c) => { if (r > 0 && c > 0) d[k] = Hk.VietCo(r, c); };
            Action<Dictionary<string, object>, string, double> soLieu = (d, k, x) => { if (x > 0) d[k] = Math.Ceiling(x - 1e-9); };
            Action<Dictionary<string, object>, string, string> ei = (d, k, s) => { s = Regex.Replace(s, @"\D", ""); if (s != "") d[k] = int.Parse(s, CultureInfo.InvariantCulture); };
            if (TT_HkCungBanVe(g.Doc) && (PhienHutKhoi.Vung.Count > 0 || PhienHutKhoi.DsHe().Count > 0))
            {
                Action ve = PhienHutKhoi.Chup(); if (PhienHutKhoi.Vung.Count > 0) TT_HkCat(); // số vừa gõ ở hệ đang mở, hệ quét tay chưa lưu
                List<string> ten = TT_HkDsHe(), khongTang = new List<string>();
                try
                {
                    foreach (string t in ten.Count > 0 ? ten : new List<string> { PhienHutKhoi.TenHe() })
                    {
                        if (ten.Count > 0 && !PhienHutKhoi.MoHe(t)) continue;
                        KqHk k = PhienHutKhoi.Tinh(); Dictionary<string, object> d = new Dictionary<string, object> { { "loai", "hut" }, { "ten", t } };
                        soLieu(d, "q", k.QQuat); soLieu(d, "pa", double.IsNaN(k.HChon) ? k.HCan : k.HChon);
                        d["vung"] = k.Vung.Exists(x => PhanLoaiHk.Nhom(x.Ten()) == NhomHk.Gara) ? "gara" : k.Vung.TrueForAll(x => x.HanhLang()) ? "hanh_lang" : "phong";
                        if (k.Tuyen != null && k.Dong != null)
                        {
                            NutHk goc = k.Tuyen.Nut[0], nh = k.Tuyen.Nut.Where(x => x.Cha == 0).OrderByDescending(x => x.Q).FirstOrDefault(); List<string> cac;
                            co(d, "ong", goc.Rong, goc.Cao); if (nh != null) co(d, "nhanh", nh.Rong, nh.Cao); d["so_mieng"] = k.Tuyen.Mieng.Count; List<object> doan = GioKhuc(k.Tuyen, out cac); if (nh != null) d["doan"] = doan;
                            List<IGrouping<string, string>> loai = cac.Where(x => x != "").GroupBy(x => x).OrderByDescending(x => x.Count()).ToList(); if (loai.Count > 0) d["mieng"] = loai[0].Key;
                            if (loai.Count > 1)
                            {
                                List<string> veMieng = cac.Take(GIO_MIENG_VE).ToList(); int j = veMieng.Count; foreach (string x in loai.Select(y => y.Key).Where(y => !veMieng.Contains(y)).ToList()) if (j > 1) veMieng[--j] = x; // cỡ nào cũng có mặt trên sơ đồ
                                d["co_mieng"] = veMieng.Cast<object>().ToList(); bao.Add(t + " có miệng hút nhiều cỡ: " + string.Join(", ", loai.Select(x => x.Count() + " x " + x.Key)) + (cac.Count > GIO_MIENG_VE ? "; sơ đồ chỉ vẽ " + GIO_MIENG_VE + " miệng." : "."));
                            }
                        }
                        ei(d, "ei", Hk.Chu(k.Ts, "HK_EI")); ei(d, "ei_truc", PhienHutKhoi.EiXa(k.Ts)); if (GioMb(mb, t, "^(MFD) ", bao) != null) d["mfd"] = true;
                        List<object> tang = GioTangHut(g.Db, t, k.Vung.Select(x => x.Ten())).Select(x => (object)TangTa.Ten(x)).ToList();
                        if (k.Tuyen != null && !k.Tuyen.Truc && tang.Count > 0) // quạt ở tường ngoài, ngay tầng đó; quạt trên trục đứng thì ở mái
                        {
                            d["dat"] = tang[0]; if (tang.Count > 1) bao.Add(t + ": mặt bằng dùng cho " + string.Join(", ", tang) + ", quạt ở tường ngoài nên mỗi tầng một quạt. Sơ đồ mới vẽ " + tang[0] + ", tầng khác khai thêm ở \"quat\".");
                            tang.RemoveRange(1, tang.Count - 1);
                        }
                        if (tang.Count > 0) d["tang"] = tang; else khongTang.Add(t);
                        ds.Add(d);
                    }
                }
                finally { ve(); }
                if (khongTang.Count > 0) bao.Add("Không biết tầng của hệ hút khói " + string.Join(", ", khongTang) + ", đang coi là mọi tầng. Khai lại thì phải đủ mọi hệ cần vẽ: \"quat\":[" + string.Join(",", ds.Select(x => "{\"ten\":\"" + x["ten"] + "\"" + (khongTang.Contains((string)x["ten"]) ? ",\"tang\":[...]" : "") + "}")) + ", các hệ bù khí, tăng áp].");
            }
            if (!TT_TaCungBanVe(g.Doc) || PhienTangAp.He.Count == 0) return ds;
            PhienTangAp.DsHe13 = TT_HkDsHe;
            foreach (KqTa k in PhienTangAp.Tinh().He)
            {
                if (k.Loi.Count > 0) { bao.Add("Hệ " + k.Ten() + " ở phép tính 14 chưa tính được, không lấy: " + k.Loi[0]); continue; }
                LoaiHe l = k.He.Loai; Dictionary<string, object> d = new Dictionary<string, object> { { "loai", l == LoaiHe.BuKhi ? (k.CoQuat ? "bu" : "lam") : l == LoaiHe.KhoangDem ? "dem" : l == LoaiHe.BuongThang ? "thang" : "gieng" }, { "ten", k.Ten() } };
                if (l == LoaiHe.KhoangDem) d["diem"] = TinhTa.Kieu(k).Diem;
                List<object> tang = k.Tang.Where(x => x != "").Select(x => (object)TangTa.Ten(x)).ToList(); if (tang.Count > 0) d["tang"] = tang;
                Dictionary<string, object> hut = l == LoaiHe.BuKhi && k.He.He13 != "" ? ds.Find(x => (string)x["loai"] == "hut" && (string)x["ten"] == k.He.He13) : null;
                string c, ten = k.Ten();
                if (hut != null)                                        // bù cho đúng tầng, đúng loại vùng hệ hút đó phục vụ
                {
                    d["cua"] = k.He.He13; d["vung"] = hut["vung"]; tang = hut.ContainsKey("tang") ? (List<object>)hut["tang"] : new List<object>(); if (tang.Count > 0) d["tang"] = tang; else d.Remove("tang");
                }
                if (!(hut != null && (string)hut["vung"] == "gara")) { ei(d, "ei", TinhTa.EiOng(k)); ei(d, "ei_truc", TinhTa.EiOng(k)); }
                if (k.CoQuat) { soLieu(d, "q", k.QQuat); soLieu(d, "pa", k.HChon); co(d, "ong", k.Rong, k.Cao); co(d, "nhanh", k.RongNhanh, k.CaoNhanh); co(d, "mieng", k.RongMieng, k.CaoMieng); d["so_mieng"] = k.MiengTang; }
                else if (k.ALo > 0) d["dt"] = k.ALo;
                if (k.CoQuat && Hk.Chon(k.He.Ts, "TA_QUAT") == 1 && tang.Count > 0) d["dat"] = tang.OrderBy(x => TangTa.ThuTu(TangTa.Doc((string)x, out c)[0])).First(); // quạt dưới cùng

                // số đã in ở mặt bằng thắng số tính lại: tang_ap có thể chạy với "dat", hoặc co miệng cho vừa mảng tường
                List<string> lech = new List<string>();
                Action<string, string, Func<string, object>> theo = (khoa, mau, doi) =>
                {
                    string x = GioMb(mb, ten, mau, bao); if (x == null) return; object moi = doi(x);
                    if (d.ContainsKey(khoa) && Convert.ToString(d[khoa], CultureInfo.InvariantCulture) != Convert.ToString(moi, CultureInfo.InvariantCulture)) lech.Add(khoa + " " + moi + " (tính lại: " + d[khoa] + ")"); d[khoa] = moi;
                };
                Func<string, object> so = x => double.Parse(x.Replace(".", ""), CultureInfo.InvariantCulture);
                Func<string, bool> co1 = x => mb.ContainsKey(ten) && mb[ten].Exists(y => y.StartsWith(x, StringComparison.Ordinal)); bool coLam = co1("LAM BÙ KHÍ "), coTruc = co1("TRỤC ");
                if (coLam && !coTruc)
                {
                    d["loai"] = "lam"; d.Remove("mieng"); theo("mieng", @"^LAM BÙ KHÍ (\d+x\d+)$", x => x); d["so_mieng"] = mb[ten].Count(x => x.StartsWith("LAM BÙ KHÍ", StringComparison.Ordinal));
                }
                else
                {
                    if (coLam) bao.Add(ten + ": mặt bằng có vùng bù bằng lam, có vùng bù bằng quạt. Sơ đồ chỉ vẽ phần quạt; thêm \"lam\" cho vùng kia.");
                    if (coTruc && l == LoaiHe.BuKhi) d["loai"] = "bu";
                    theo("ong", @"^TRỤC .* (\d+x\d+) EI\d+$", x => x); theo("nhanh", @"^(?:MFD|NHÁNH) (\d+x\d+) EI\d+$", x => x); theo("mieng", @"^(?:\d+ x )?SAG (\d+x\d+)", x => x);
                    if (co1("QUẠT ")) { theo("pa", @"^([\d.]+) Pa$", so); string qMb = mb[ten].Select(x => Regex.Match(x, @"^([\d.]+) m³/h$")).Where(x => x.Success).Select(x => x.Groups[1].Value).OrderByDescending(x => (double)so(x)).FirstOrDefault(); if (qMb != null) theo("q", "^(" + Regex.Escape(qMb) + ") m³/h$", so); }
                }
                if (lech.Count > 0) bao.Add(ten + ": mặt bằng khác số tính lại, sơ đồ ghi theo mặt bằng: " + string.Join("; ", lech) + ". Soát số còn lại của hệ này, hoặc chạy lại tang_ap.");
                if (l == LoaiHe.KhoangDem)                              // van xả áp: cỡ ở mặt bằng, chưa vẽ thì chọn cỡ như mặt bằng (TT_TaVeXa)
                {
                    string xaMb = GioMb(mb, ten, @"^VAN XẢ ÁP (\d+x\d+)$", bao); double chon = Hk.So(k.He.Ts, "TA_AVAN");
                    Func<string, string> xa = khoa =>
                    {
                        double a = k.Dem.Where(y => y.Khoa == "" || y.Khoa == khoa).Select(y => y.AVan).DefaultIfEmpty(0).Max(); int rong, cao; if (!(a > 0)) return "0";
                        if (xaMb != null) return xaMb; CotApHk.ChonCo(3600 * (double.IsNaN(chon) ? a : Math.Max(a, chon)), 1, TT_TA_CAO_XA, 0, 0, out rong, out cao); return Hk.VietCo(rong, cao);
                    };
                    if (tang.Count == 0) d["xa_ap"] = xa(""); else d["tang"] = tang.Select(x => (object)new Dictionary<string, object> { { "ten", x }, { "xa_ap", xa(TangTa.Doc((string)x, out c)[0]) } }).ToList();
                }
                ds.Add(d);
            }
            return ds;
        }

        /// Khoá tầng của hệ hút khói, dưới lên: chữ trong tên phòng, rồi tên mặt bằng ứng với ký hiệu máy đặt trong tên hệ (HK-T3-HL, HK-HAM1-G), rồi chính ký hiệu. Rỗng = không biết.
        static List<string> GioTangHut(Database db, string he, IEnumerable<string> phong)
        {
            bool sot; string loi; Match m = Regex.Match(he, @"^HK-(HAM|TRET|LUNG|MAI|T|L)(\d*)(?:\.\d+)?-");
            Func<double, string> ky = x => x < 0 ? "HAM" + -x : x >= 1000 ? "MAI" : x == 0.9 ? "TRET" : x == 1.5 ? "LUNG" : (x == Math.Floor(x) ? "T" : "L") + Math.Floor(x); // như TT_HkTachTang
            List<string> ds = phong.Where(x => !TT_HK_KHONG_TEN.IsMatch(Regex.Replace(x, "^Hành lang ", "Vùng "))).Select(x => TangTa.TrongTen(x, out sot)).Where(x => x != "").ToList(); // "Hành lang T1-3" là vùng thứ 3 của tầng 1
            if (ds.Count == 0 && m.Success) ds = DocTenMatBang(db).Where(x => ky(x.So) == m.Groups[1].Value + m.Groups[2].Value).Select(x => TangTa.TrongTen(x.Chu, out sot)).Where(x => x != "").OrderByDescending(x => TangTa.Doc(x, out loi).Count).Take(1).ToList();
            if (ds.Count == 0 && m.Success) { string s = m.Groups[1].Value; ds.Add(s == "HAM" ? "B" + m.Groups[2].Value : s == "TRET" ? "trệt" : s == "LUNG" ? "lửng" : s == "MAI" ? "mái" : m.Groups[2].Value); }
            List<string> kq = ds.SelectMany(x => TangTa.Doc(x, out loi)).Distinct().ToList(); TangTa.Xep(kq); return kq;
        }

        /// Chữ hut_khoi, tang_ap đã vẽ trên mặt bằng, theo tên hệ.
        static Dictionary<string, List<string>> GioMatBang(Database db)
        {
            Dictionary<string, List<string>> kq = new Dictionary<string, List<string>>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead); DBText t = e as DBText; if (t == null) continue;
                    Dictionary<string, string> xd = TT_DocXData(e); string ten = TT_HkXd(xd, "hkten") + TT_HkXd(xd, "hkphu") + TT_HkXd(xd, "tamb");
                    string chu = t.TextString.Trim(); if (ten == "" || chu == "") continue;
                    if (!kq.ContainsKey(ten)) kq[ten] = new List<string>(); kq[ten].Add(chu);
                }
                tr.Commit();
            }
            return kq;
        }

        static string GioMb(Dictionary<string, List<string>> mb, string ten, string mau, List<string> bao)
        {
            List<string> ds; if (!mb.TryGetValue(ten, out ds)) return null;
            ds = ds.Select(s => Regex.Match(s, mau)).Where(m => m.Success).Select(m => m.Groups[1].Value).Distinct().ToList();
            if (ds.Count > 1) bao.Add("Mặt bằng ghi nhiều cỡ cho " + ten + " (" + string.Join(", ", ds) + "): sơ đồ lấy số của phép tính, soát lại từng tầng.");
            return ds.Count == 1 ? ds[0] : null;
        }

        /// Miệng xa quạt nhất trước ở "mieng" (chưa rõ cỡ = ""). Cỡ từng khúc của nhánh vẽ trên sơ đồ, đọc dọc đường ống từ miệng xa quạt nhất về quạt: khúc thứ i là khúc đầu tiên gom đủ i miệng.
        static List<object> GioKhuc(TuyenHk t, out List<string> mieng)
        {
            int[] dem = t.Nut.Select(x => x.Mieng.Count).ToArray(); double[] xa = new double[dem.Length]; List<object> kq = new List<object>(); List<int> duong = new List<int>();
            for (int i = 1; i < dem.Length; i++) xa[i] = xa[t.Nut[i].Cha] + t.Nut[i].L;
            for (int i = dem.Length - 1; i > 0; i--) dem[t.Nut[i].Cha] += dem[i];
            for (int i = Enumerable.Range(0, dem.Length).Where(x => t.Nut[x].Mieng.Count > 0).OrderByDescending(x => xa[x]).FirstOrDefault(); i > 0; i = t.Nut[i].Cha) duong.Add(i);
            mieng = Enumerable.Range(0, dem.Length).OrderByDescending(x => xa[x]).SelectMany(x => t.Nut[x].Mieng).Select(x => t.Mieng[x].Rong > 0 ? Hk.VietCo(t.Mieng[x].Rong, t.Mieng[x].Cao) : "").ToList();
            int n = Math.Min(GIO_MIENG_VE, t.Mieng.Count); if (duong.Count == 0) return kq;
            for (int i = 1; i <= n; i++) { int can = i == n ? t.Mieng.Count : i, j = duong.FindIndex(x => dem[x] >= can); NutHk u = t.Nut[duong[j < 0 ? duong.Count - 1 : j]]; kq.Add(Hk.VietCo(u.Rong, u.Cao)); }
            return kq;
        }

        /// Từ ba tầng liền nhau y hệt nhau trở lên gộp một hàng "TẦNG 2, 3, 4"; tầng có đặt quạt, tầng đỉnh giếng thang máy giữ riêng.
        static void GioGop(List<HeGio> he, ref List<string> tang, ref List<double?> cot)
        {
            List<string> cu = tang, moi = new List<string>(); List<double?> cotCu = cot, cotMoi = new List<double?>(); int[] hang = new int[cu.Count + 1];
            Func<int, string> dau = i => string.Join("|", he.Select(h => h.Dat == i || h.Loai == "gieng" && h.Nhanh.First() == i ? "#" + i : !h.Tang.ContainsKey(i) ? "-" : h.Tang[i].Nhanh + ";" + h.Tang[i].Mieng + ";" + h.Tang[i].So + ";" + h.Tang[i].Xa)) + "|" + GioHam(cu[i]);
            for (int i = 0; i < cu.Count; )
            {
                int j = i + 1; while (j < cu.Count && dau(j) == dau(i)) j++;
                if (j - i < 3) j = i + 1;
                for (int k = i; k < j; k++) hang[k] = moi.Count;
                if (j - i > 1) moi.Add(GioTenGop(cu.GetRange(i, j - i))); else moi.Add(cu[i]);
                cotMoi.Add(cotCu[i]); i = j;
            }
            hang[cu.Count] = moi.Count;
            foreach (HeGio h in he)
            {
                SortedDictionary<int, TangGio> t = new SortedDictionary<int, TangGio>(); TangGio truoc;
                foreach (KeyValuePair<int, TangGio> x in h.Tang) { x.Value.Nhan = t.TryGetValue(hang[x.Key], out truoc) ? truoc.Nhan + 1 : 1; t[hang[x.Key]] = x.Value; }
                h.Tang = t; h.Dat = hang[h.Dat];
            }
            tang = moi; cot = cotMoi;
        }

        static string GioTenGop(List<string> t)
        {
            string dau = t[0].Substring(0, t[0].LastIndexOf(' ') + 1);
            if (dau == "" || !t.TrueForAll(x => x.StartsWith(dau, StringComparison.Ordinal) && Regex.IsMatch(x.Substring(dau.Length), @"^\d+\w?$"))) return t[0] + " ĐẾN " + t[t.Count - 1];
            return t.Count > 4 ? t[0] + " ĐẾN " + t[t.Count - 1].Substring(dau.Length) : dau + string.Join(", ", t.Select(x => x.Substring(dau.Length)));
        }
    }
}
