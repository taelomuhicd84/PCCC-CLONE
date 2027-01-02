// Thao tác spec "so_do" he:"gio": sơ đồ nguyên lý hút khói, bù khí, tăng áp của cả nhà. Đầu vào: 07_CAD/01_TRI_THUC_VE/TU_VUNG.md.
// Cách vẽ, nguồn từng chi tiết: 07_CAD/01_TRI_THUC_VE/ve/so-do-nguyen-ly.md. Kích thước viết theo mm trên giấy, gốc (0, 0) = đầu trái vạch sàn thấp nhất.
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
        const double GIO_YHUT = 33, GIO_YBU = 14.5, GIO_YDEM = 20, GIO_YQUAT = 30, GIO_YMAI = 12, GIO_YCAP = 39.6; // cao so với vạch sàn: nhánh hút, nhánh bù, nhánh tăng áp, tim quạt đặt tại tầng, tim quạt trên mái, cáp của quạt tại tầng
        const double GIO_GIUA = 86, GIO_TRAI = 38, GIO_PHAI = 40, GIO_TUONG = 20, GIO_BUONG = 24, GIO_VAN = 9.2; // lòng hành lang, chỗ quạt cấp bên trái trục, chỗ quạt hút bên phải trục, trục tới vách buồng, rộng buồng, rộng van
        static readonly string[] GIO_LOAI = { "hut", "bu", "lam", "dem", "dem_tm", "thang", "gieng", "mai", "nap" };
        static readonly string[] GIO_MA = { "QUAT_HUT_KHOI", "QUAT_BU_KHI", "QUAT_TANG_AP", "TU_QUAT", "VAN_MFD", "CUA_TROI", "BC_TT", "NUT_KHOI" };

        class TangGio { public string Nhanh, Mieng; public int So; }
        /// Một hệ = một cột ống, một quạt (Sl quạt giống nhau vẽ một). Dat: hàng đặt quạt, bằng số hàng = trên mái.
        class HeGio
        {
            public string Loai, Ten, Vung, Ong; public double Q, Pa, Dt, X; public int Dat, Sl, SoTang, EiOng, EiNhanh, EiVan; public bool Van, CoTruc; public KieuDem Kieu;
            public SortedDictionary<int, TangGio> Tang = new SortedDictionary<int, TangGio>();
            public bool Hut { get { return Loai == "hut"; } }
            public bool HanhLang { get { return Loai == "hut" || Loai == "bu" || Loai == "lam"; } }
            public bool TrenMai { get { return Loai == "mai" || Loai == "nap"; } }
            public bool CoQuat { get { return Loai != "lam" && Loai != "nap"; } }
            public int Thap { get { return Tang.Keys.First(); } }
            public int Cao { get { return Tang.Keys.Last(); } }
            public double YNhanh(int i) { return i * GIO_H + (Hut || Loai == "gieng" ? GIO_YHUT : Loai == "bu" ? GIO_YBU : GIO_YDEM); }
            /// Giếng thang máy chỉ thổi ở đỉnh, hệ khác mỗi tầng một nhánh.
            public IEnumerable<int> Nhanh { get { return Loai == "gieng" ? new List<int> { Cao } : Tang.Keys.ToList(); } }
            /// Chỗ nhánh tầng i nối vào trục: nhánh xa quạt nhất dừng trước trục 3 mm, GioTruc vẽ nốt liền với trục để góc bo tròn.
            public double XNoi(int i) { return !CoTruc || i == Xa ? X + (Hut ? -3 : 3) : X; }
            public double YQuat; public int Xa { get { return Nhanh.OrderByDescending(i => Math.Abs(YNhanh(i) - YQuat)).First(); } }
        }
        class KyHieuGio { public string Ma; public double X, Y, R, C; public bool Giua; }
        class DuongGio { public string Lop; public double Day; public List<double[]> P = new List<double[]>(); }

        /// Hình đang dựng: ống và cáp gom lại, vẽ sau cùng để biết chỗ nào cắt ống đứng mà đặt cung nhảy.
        class HinhGio
        {
            public readonly HinhPhang H = new HinhPhang(); public readonly List<KyHieuGio> Khoi = new List<KyHieuGio>(); public int Van, Mieng, Nhay;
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
                                n.Dinh.Add(new double[] { x - ux * NHAY, a[1], -ux }); n.Dinh.Add(new double[] { x + ux * NHAY, a[1], 0 }); Nhay++; // ux > 0: bulge âm là cung phía trên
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
                    if (cu != null) foreach (KeyValuePair<string, object> kv in cu) if (!q.ContainsKey(kv.Key)) q[kv.Key] = kv.Value;
                    khai.Add(q);
                }
            if (khai.Count == 0) throw new System.Exception("chưa có hệ nào: tính hút khói, tăng áp trên bản vẽ này trước, hoặc khai \"quat\":[{\"loai\":\"hut\",\"q\":m³/h,\"pa\":Pa,\"ong\":\"800x400\",\"nhanh\":\"800x200\",\"mieng\":\"500x500\",\"so_mieng\":2}]");
            List<double?> cot; string mai = "MÁI"; List<string> tang = GioTang(o, khai, out cot);
            if (Regex.IsMatch(ChuVn.BoDau(tang[tang.Count - 1]).Trim(), "^(tang )?mai$", RegexOptions.IgnoreCase)) { mai = tang[tang.Count - 1]; tang.RemoveAt(tang.Count - 1); }
            if (tang.Count == 0) throw new System.Exception("\"tang\" chỉ có mái");
            List<HeGio> he = new List<HeGio>();
            foreach (Dictionary<string, object> q in khai) he.Add(GioDoc(q, tang, mai, he.Count + 1, thieu));
            foreach (HeGio h in he) if (he.Exists(x => x != h && x.Ten == h.Ten)) throw new System.Exception("hai hệ cùng tên " + h.Ten);
            List<string> khongBu = he.Where(h => h.Hut).Where(h => h.Tang.Keys.Any(i => !he.Exists(b => (b.Loai == "bu" || b.Loai == "lam") && b.Tang.ContainsKey(i)))).Select(h => h.Ten).ToList();
            if (khongBu.Count > 0) bao.Add("Chưa có bù khí ở tầng được hút: " + string.Join(", ", khongBu) + ". Có hút khói phải có bù khí (QCVN 06:2022/BXD, D.14.5): thêm \"bu\" hoặc \"lam\".");
            if (LayCo(o, "gop", true)) GioGop(he, ref tang, ref cot);

            HinhGio v = GioVe(he, tang, cot, mai);
            if (thieu.Count > 0) bao.Insert(0, "Chưa có số, sơ đồ ghi \"...\": " + string.Join("; ", thieu) + ".");
            if (v.Van > 0) bao.Add("Chưa vẽ dây của " + v.Van + " van MFD: chờ người dùng chốt đấu về tủ điều khiển quạt hay tủ báo cháy.");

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
            ObjectId lop = DamBaoLayer(g.Db, g.Tr, GIO_QUAT, 3);
            foreach (KyHieuGio b in v.Khoi)
            {
                VatTu vt = TimMa(g.Dm, b.Ma); Extents3d x = HopBlock(g, vt, 1, false);
                double k = Math.Min(b.R * u / (x.MaxPoint.X - x.MinPoint.X), b.C * u / (x.MaxPoint.Y - x.MinPoint.Y));
                Point3d p = new Point3d(p0.X + b.X * u, p0.Y + b.Y * u, 0);
                if (b.Giua) p = new Point3d(p.X - k * (x.MinPoint.X + x.MaxPoint.X) / 2, p.Y - k * (x.MinPoint.Y + x.MaxPoint.Y) / 2, 0);
                BlockReference br = (BlockReference)g.Tr.GetObject(ChenThietBi(g.Db, g.Tr, vt, p, k, 0), OpenMode.ForWrite);
                br.LayerId = lop; TT_GhiXData(g.Db, g.Tr, br, TT_KemHandle(br, dau)); g.Ve++;
            }
            Dictionary<string, object> kq = new Dictionary<string, object> { { "op", "so_do" }, { "he", "gio" }, { "quat", he.Where(h => h.CoQuat).Sum(h => h.Sl) }, { "mfd", v.Van }, { "mieng", v.Mieng }, { "tang", tang },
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
                foreach (object x in he.SelectMany(h => (Lay(h, "tang") as IList ?? new object[0]).Cast<object>())) foreach (string k in TangTa.Doc(Convert.ToString(x, CultureInfo.InvariantCulture), out loi)) if (k != "" && !khoa.Contains(k)) khoa.Add(k);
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

        static string GioCo(Dictionary<string, object> q, string khoa, string he)
        {
            string s = LayChu(q, khoa, "").Trim().ToLowerInvariant().Replace('×', 'x').Replace(" ", ""); if (s == "") return null;
            if (!Regex.IsMatch(s, @"^\d{2,4}x\d{2,4}$")) throw new System.Exception(he + ": \"" + khoa + "\" phải là cỡ mm dạng \"800x400\", đang là \"" + s + "\"");
            return s;
        }

        static HeGio GioDoc(Dictionary<string, object> q, List<string> tang, string mai, int stt, List<string> thieu)
        {
            HeGio h = new HeGio { Loai = LayChu(q, "loai", "").ToLowerInvariant(), Ten = LayChu(q, "ten", "").Trim(), Vung = LayChu(q, "vung", "hanh_lang").ToLowerInvariant(), Sl = Math.Max(1, SoDem(Lay(q, "sl"), "\"sl\"")) };
            if (!GIO_LOAI.Contains(h.Loai)) throw new System.Exception("\"quat\" thứ " + stt + ": \"loai\" chỉ có " + string.Join(", ", GIO_LOAI) + "; đang là \"" + h.Loai + "\"");
            string diem = LayChu(q, "diem", h.Loai == "dem_tm" ? "b" : "d").ToLowerInvariant(); if (h.Loai == "dem_tm") h.Loai = "dem";
            if (h.Ten == "") h.Ten = (h.Hut || h.Loai == "mai" ? "HK-" : h.Loai == "bu" || h.Loai == "lam" ? "BK-" : h.Loai == "nap" ? "NK-" : "TA-") + stt.ToString("00");
            if (h.Loai == "dem" && (h.Kieu = ThamSoTa.KIEU.FirstOrDefault(k => k.Diem == diem)) == null) throw new System.Exception(h.Ten + ": \"diem\" là điểm của QCVN 06 D.10 cho khoang đệm (" + string.Join(", ", ThamSoTa.KIEU.Select(k => k.Diem)) + "), đang là \"" + diem + "\"");
            if (h.Vung != "hanh_lang" && h.Vung != "phong" && h.Vung != "gara") throw new System.Exception(h.Ten + ": \"vung\" chỉ có hanh_lang, phong, gara");
            h.Q = LaySo(q, "q", 0); h.Pa = LaySo(q, "pa", 0); h.Dt = LaySo(q, "dt", 0); if (h.Q < 0 || h.Pa < 0 || h.Dt < 0) throw new System.Exception(h.Ten + ": \"q\", \"pa\", \"dt\" không âm");
            h.Ong = GioCo(q, "ong", h.Ten); string nhanh = GioCo(q, "nhanh", h.Ten), mieng = GioCo(q, "mieng", h.Ten); int so = SoDem(Lay(q, "so_mieng"), h.Ten + ": \"so_mieng\"");
            h.Dat = tang.Count;
            if (!h.TrenMai)
            {
                if (Lay(q, "tang") == null) for (int i = 0; i < tang.Count; i++) h.Tang[i] = new TangGio { Nhanh = nhanh, Mieng = mieng, So = so };
                else
                    foreach (object x in DS(Lay(q, "tang"), "tang"))
                    {
                        Dictionary<string, object> t = x as Dictionary<string, object>; string ten = t == null ? Convert.ToString(x, CultureInfo.InvariantCulture) : LayChu(t, "ten", ""); int i = GioHang(tang, ten);
                        if (i < 0) throw new System.Exception(h.Ten + ": tầng \"" + ten + "\" không có trong \"tang\" (" + string.Join(", ", tang) + ")");
                        if (t == null) t = new Dictionary<string, object>();
                        h.Tang[i] = new TangGio { Nhanh = GioCo(t, "nhanh", h.Ten) ?? nhanh, Mieng = GioCo(t, "mieng", h.Ten) ?? mieng, So = Lay(t, "so_mieng") == null ? so : SoDem(Lay(t, "so_mieng"), h.Ten + ": \"so_mieng\"") };
                    }
                if (h.Tang.Count == 0) throw new System.Exception(h.Ten + ": \"tang\" rỗng"); h.SoTang = h.Tang.Count;
                string dat = LayChu(q, "dat", mai);
                if (!string.Equals(dat, mai, StringComparison.OrdinalIgnoreCase) && (h.Dat = GioHang(tang, dat)) < 0) throw new System.Exception(h.Ten + ": \"dat\" (chỗ đặt quạt) không phải tầng nào: " + dat);
                if (h.Dat < tang.Count && !h.Tang.ContainsKey(h.Dat)) throw new System.Exception(h.Ten + ": quạt đặt ở " + dat + " mà hệ không phục vụ tầng đó: đặt ở mái hoặc ở một tầng của hệ");
            }
            // D.9 c, D.13 d: nhánh rẽ từ trục có van thường đóng; D.13 e: hệ chỉ một khoang đệm không cần van; buồng thang, giếng thang không có van
            h.CoTruc = !h.TrenMai && h.Loai != "lam" && (h.Tang.Count > 1 || h.Dat != h.Thap);
            h.Van = h.Loai == "dem" ? h.Tang.Count > 1 : (h.Hut || h.Loai == "bu") && h.CoTruc;
            Func<string, int> ei = k => (int)HangSo.So(PhienTangAp.DU_LIEU, k); string vung = h.Vung == "gara" ? "gara" : h.Vung == "phong" ? "phong" : "hl";
            if (h.Hut) { h.EiOng = (int)BtSo("gio_ei_truc_" + vung); h.EiNhanh = (int)BtSo(vung == "gara" ? "gio_ei_truc_gara" : "gio_ei_truc_hl"); h.EiVan = (int)BtSo("gio_ei_van_" + vung); }
            else if (h.Loai == "dem") { h.EiOng = h.EiNhanh = ei(h.Kieu.EiOng); h.EiVan = ei(h.Kieu.EiVan); }
            else { h.EiOng = h.EiNhanh = ei(h.Loai == "bu" && vung == "gara" ? "ei_ong_n" : "ei_ong_trong"); h.EiVan = ei("ei_van_khac"); }
            if (!h.CoTruc) foreach (TangGio t in h.Tang.Values) t.Nhanh = t.Nhanh ?? h.Ong;

            List<string> th = new List<string>();
            if (h.CoQuat && h.Q == 0) th.Add("Q"); if (h.CoQuat && h.Pa == 0) th.Add("Pa"); if (h.CoTruc && h.Ong == null) th.Add("cỡ trục (ong)");
            if (!h.TrenMai && h.Loai != "lam" && h.Loai != "gieng" && h.Tang.Values.Any(t => t.Nhanh == null)) th.Add("cỡ nhánh (nhanh)");
            if (!h.TrenMai && !(h.Loai == "lam" && h.Dt > 0) && h.Tang.Values.Any(t => t.Mieng == null)) th.Add("cỡ miệng (mieng)");
            if ((h.Hut || h.Loai == "bu") && h.Tang.Values.Any(t => t.So == 0)) th.Add("số miệng (so_mieng), đang vẽ 1");
            if (th.Count > 0) thieu.Add(h.Ten + ": " + string.Join(", ", th));
            return h;
        }

        /// Hệ đã tính ở phép tính 13, 14 của bản vẽ này, viết lại y như một phần tử "quat" của spec.
        static List<Dictionary<string, object>> GioPhien(GoiSpec g, List<string> bao)
        {
            List<Dictionary<string, object>> ds = new List<Dictionary<string, object>>();
            Action<Dictionary<string, object>, string, int, int> co = (d, k, r, c) => { if (r > 0 && c > 0) d[k] = Hk.VietCo(r, c); };
            Action<Dictionary<string, object>, string, double> soLieu = (d, k, x) => { if (x > 0) d[k] = Math.Ceiling(x - 1e-9); };
            if (TT_HkCungBanVe(g.Doc) && (PhienHutKhoi.Vung.Count > 0 || PhienHutKhoi.DsHe().Count > 0))
            {
                Action ve = PhienHutKhoi.Chup(); List<string> ten = TT_HkDsHe();
                try
                {
                    foreach (string t in ten.Count > 0 ? ten : new List<string> { PhienHutKhoi.TenHe() })
                    {
                        if (ten.Count > 0 && !PhienHutKhoi.MoHe(t)) continue;
                        KqHk k = PhienHutKhoi.Tinh(); Dictionary<string, object> d = new Dictionary<string, object> { { "loai", "hut" }, { "ten", t } }; bool sot;
                        soLieu(d, "q", k.QQuat); soLieu(d, "pa", double.IsNaN(k.HChon) ? k.HCan : k.HChon);
                        d["vung"] = k.Vung.Exists(x => PhanLoaiHk.Nhom(x.Ten()) == NhomHk.Gara) ? "gara" : k.Vung.TrueForAll(x => x.HanhLang()) ? "hanh_lang" : "phong";
                        if (k.Tuyen != null && k.Dong != null)
                        {
                            NutHk goc = k.Tuyen.Nut[0], nh = k.Tuyen.Nut.Where(x => x.Cha == 0).OrderByDescending(x => x.Q).FirstOrDefault(); MiengHk m = k.Tuyen.Mieng.FirstOrDefault();
                            co(d, "ong", goc.Rong, goc.Cao); if (nh != null) co(d, "nhanh", nh.Rong, nh.Cao); if (m != null) co(d, "mieng", m.Rong, m.Cao); d["so_mieng"] = k.Tuyen.Mieng.Count;
                        }
                        List<object> tang = k.Vung.Select(x => x.Ten()).Concat(new string[] { t }).Select(x => TangTa.TrongTen(x, out sot)).Where(x => x != "").Distinct().Cast<object>().ToList();
                        if (tang.Count > 0) d["tang"] = tang; else bao.Add("Hệ hút khói " + t + " ở phép tính 13 không cho biết tầng: ghi \"quat\":[{\"ten\":\"" + t + "\",\"tang\":[...]}], đang coi là mọi tầng.");
                        ds.Add(d);
                    }
                }
                finally { ve(); }
            }
            ds.AddRange(TT_HkMaiSoDo(g.Db, g.Tr));
            if (!TT_TaCungBanVe(g.Doc) || PhienTangAp.He.Count == 0) return ds;
            PhienTangAp.DsHe13 = TT_HkDsHe;
            foreach (KqTa k in PhienTangAp.Tinh().He)
            {
                if (k.Loi.Count > 0) { bao.Add("Hệ " + k.Ten() + " ở phép tính 14 chưa tính được, không lấy: " + k.Loi[0]); continue; }
                LoaiHe l = k.He.Loai; Dictionary<string, object> d = new Dictionary<string, object> { { "loai", l == LoaiHe.BuKhi ? (k.CoQuat ? "bu" : "lam") : l == LoaiHe.KhoangDem ? "dem" : l == LoaiHe.BuongThang ? "thang" : "gieng" }, { "ten", k.Ten() } };
                if (l == LoaiHe.KhoangDem) d["diem"] = TinhTa.Kieu(k).Diem;
                List<object> tang = k.Tang.Where(x => x != "").Select(x => (object)TangTa.Ten(x)).ToList(); if (tang.Count > 0) d["tang"] = tang;
                Dictionary<string, object> hut = l == LoaiHe.BuKhi && k.He.He13 != "" ? ds.Find(x => (string)x["loai"] == "hut" && (string)x["ten"] == k.He.He13) : null;
                if (hut != null && hut.ContainsKey("tang")) d["tang"] = hut["tang"];       // bù cho đúng các tầng hệ hút đó phục vụ
                if (k.CoQuat) { soLieu(d, "q", k.QQuat); soLieu(d, "pa", k.HChon); co(d, "ong", k.Rong, k.Cao); co(d, "nhanh", k.RongNhanh, k.CaoNhanh); co(d, "mieng", k.RongMieng, k.CaoMieng); d["so_mieng"] = k.MiengTang; }
                else if (k.ALo > 0) d["dt"] = k.ALo;
                ds.Add(d);
            }
            return ds;
        }

        /// Từ ba tầng liền nhau y hệt nhau trở lên gộp một hàng "TẦNG 2, 3, 4"; tầng có đặt quạt, tầng đỉnh giếng thang máy giữ riêng.
        static void GioGop(List<HeGio> he, ref List<string> tang, ref List<double?> cot)
        {
            List<string> cu = tang, moi = new List<string>(); List<double?> cotCu = cot, cotMoi = new List<double?>(); int[] hang = new int[cu.Count + 1];
            Func<int, string> dau = i => string.Join("|", he.Select(h => !h.Tang.ContainsKey(i) ? "-" : h.Dat == i || h.Loai == "gieng" && h.Cao == i ? "#" + i : h.Tang[i].Nhanh + ";" + h.Tang[i].Mieng + ";" + h.Tang[i].So));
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
                SortedDictionary<int, TangGio> t = new SortedDictionary<int, TangGio>(); foreach (KeyValuePair<int, TangGio> x in h.Tang) t[hang[x.Key]] = x.Value;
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

        // ---------- vẽ ----------

        static HinhGio GioVe(List<HeGio> he, List<string> tang, List<double?> cot, string mai)
        {
            HinhGio v = new HinhGio(); int n = tang.Count; double yMai = n * GIO_H;
            v.Lop(GIO_HUT, 1, 35, false); v.Lop(GIO_CAP, 5, 35, false); v.Lop(GIO_MIENG, 30, 18, false); v.Lop(GIO_CHU, 7, 18, false); v.Lop(GIO_SAN, 8, 13, false); v.Lop(GIO_QUAT, 3, 25, false); v.Lop(GIO_VUNG, 8, 13, true);
            v.Lop(GIO_CAPQ, 30, 18, true); v.Lop(GIO_CAPT, 6, 18, true);

            // --- chia cột: hút và bù không trùng tầng nhau thì chung một lòng hành lang; trên: mép phải đã dùng phía trên mái, duoi: dưới mái ---
            double duoi = tang.Concat(new string[] { mai }).Max(t => HinhPhang.RongChu(t, GIO_TEN)) + 4, tren = duoi; List<List<HeGio>> nhom = new List<List<HeGio>>();
            foreach (HeGio h in he)
            {
                h.YQuat = h.Dat * GIO_H + (h.Dat < n ? GIO_YQUAT : GIO_YMAI);
                List<HeGio> co = !h.HanhLang ? null : nhom.Find(a => a[0].HanhLang && !a.Exists(b => b.Hut == h.Hut && b.Tang.Keys.Any(h.Tang.ContainsKey)));
                if (co == null) nhom.Add(new List<HeGio> { h }); else co.Add(h);
            }
            foreach (List<HeGio> a in nhom)
            {
                HeGio h = a[0]; double trai = duoi;
                Func<HeGio, double> cho = b => Math.Max(duoi + (b.Dat < n ? GIO_TRAI : 4), b.Dat < n ? 0 : tren + GIO_TRAI); // trục cấp: quạt nằm bên trái trục
                if (h.TrenMai) { h.X = tren + 36; tren = h.X + 10; duoi = Math.Max(duoi, h.X + 6); continue; }
                if (!h.HanhLang)
                {
                    h.X = cho(h); duoi = h.X + GIO_TUONG + GIO_BUONG + 2; tren = Math.Max(tren, h.X + 22); GioBuong(v, h); continue;
                }
                double giua = duoi + 4;
                foreach (HeGio b in a.Where(x => x.Loai == "bu").OrderBy(x => x.Thap)) { b.X = cho(b); giua = duoi = b.X; tren = Math.Max(tren, b.X + 22); }
                duoi = giua + GIO_GIUA;
                foreach (HeGio b in a.Where(x => x.Loai != "hut")) GioNhanhBu(v, b, giua);
                double x1 = giua + GIO_GIUA;
                foreach (HeGio b in a.Where(x => x.Hut).OrderByDescending(x => x.Thap)) { b.X = x1; GioNhanhHut(v, b, giua); duoi = b.X + (b.Dat < n ? GIO_PHAI : 4); tren = Math.Max(tren, b.X + (b.Dat < n ? 0 : GIO_PHAI)); x1 += GIO_PHAI; }
                if (a.Exists(x => x.Hut && x.Dat == n)) tren += 8;      // cửa lấy gió của cột kế không sát cửa xả khói
                string vung = a.Exists(x => x.Vung == "gara") ? "GARA" : a.Exists(x => x.Vung == "phong") ? "PHÒNG" : "HÀNH LANG", ten = a.Exists(x => x.Hut) ? a.Exists(x => !x.Hut) ? "HÚT KHÓI, BÙ KHÍ " : "HÚT KHÓI " : "BÙ KHÍ ";
                v.Chu((trai + duoi) / 2, -4, 0, ten + vung, 1.9);
            }
            foreach (HeGio h in he.Where(x => x.CoQuat && !x.TrenMai)) GioTruc(v, h, n);
            foreach (HeGio h in he.Where(x => x.CoQuat || x.Loai == "nap")) GioQuat(v, h, n);

            // --- cáp: mỗi quạt một đường riêng về tủ, lồng nhau. Quạt càng thấp, càng gần tủ thì đường đứng càng ở trong ---
            List<HeGio> quat = he.Where(x => x.CoQuat).OrderBy(x => x.Dat).ThenByDescending(x => x.X).ToList(); int m = quat.Count;
            double xc = Math.Max(duoi, tren) + 12, buoc = m > 1 ? Math.Min(3, 16.0 / (m - 1)) : 0, xt = xc + (m - 1) * buoc / 2, xp = xt + 10, xChu = xp + 17, phai = xChu + 62; int iMai = 0, iTang = 0;
            for (int i = 0; i < m; i++)
            {
                HeGio h = quat[i]; iTang = i > 0 && quat[i - 1].Dat == h.Dat ? iTang + 1 : 0;
                double x = h.Loai == "mai" ? h.X + 4 : h.Hut ? h.X + 16 : h.X - 17, y0 = h.Dat < n ? h.Dat * GIO_H + GIO_YQUAT + 4.5 : h.Loai == "mai" ? yMai + 9 : yMai + GIO_YMAI + 4.5;
                double y = h.Dat < n ? h.Dat * GIO_H + GIO_YCAP + 1.8 * iTang / quat.Count(q => q.Dat == h.Dat) : yMai + 37 + 4.6 * iMai++;
                v.Duong(GIO_CAPQ, 0, x, y0, x, y, xc + i * buoc, y, xc + i * buoc, 22);
                if (h.Dat == n) v.Chu(xc - 4, y + 1.7, 1, "CÁP CHỐNG CHÁY " + h.Ten);
            }
            if (m > 0) GioTu(v, xt, xp, xChu);
            double yc = yMai + 37 + 4.6 * Math.Max(0, iMai - 1);

            for (int i = 0; i <= n; i++)
            {
                v.Net(GIO_SAN, false, false, 0, i * GIO_H, m > 0 ? phai : Math.Max(duoi, tren) + 4, i * GIO_H); v.Chu(1, i * GIO_H + 3.2, -1, i == n ? mai : tang[i], GIO_TEN);
                if (i < n && cot[i].HasValue) v.Chu(1, i * GIO_H - 2.2, -1, ChuCaoDo(cot[i].Value));
            }
            v.VeDuong(); GioGhiChu(v, he, m > 0 ? phai : Math.Max(duoi, tren) + 4);
            return v;
        }

        static string GioChu(string co, int ei) { return (co ?? "...") + " EI" + ei; }
        static string GioSo(double x) { return x > 0 ? SoVn.Viet(x, 0) : "..."; }
        static string GioLop(HeGio h) { return h.Hut ? GIO_HUT : GIO_CAP; }

        static void GioVan(HinhGio v, HeGio h, double x, double y)
        {
            v.Khoi.Add(new KyHieuGio { Ma = "VAN_MFD", X = x + GIO_VAN / 2, Y = y, R = GIO_VAN, C = 99 }); v.Chu(x + GIO_VAN / 2, y - 6.4, 0, "EI" + h.EiVan); v.Van++;
        }

        /// Miệng nhìn ngang, treo dưới ống ở cao y: hộp dẹt có lá, hai mũi tên gãy chỉ chiều gió.
        static void GioMieng(HinhGio v, string lop, double x, double y, double stub, bool hut)
        {
            double a = y - stub, b = a - 1.6; v.Duong(lop, 0.35, x, y, x, a); v.Hop(GIO_MIENG, x - 3.5, b, x + 3.5, a);
            for (int i = -2; i <= 2; i++) v.Net(GIO_MIENG, false, false, x + i * 1.3 - 0.4, b + 0.2, x + i * 1.3 + 0.4, a - 0.2);
            foreach (double d in new double[] { -1.7, 1.7 }) if (hut) v.Gay(x + d, b - 4.8, 0, 1, 4.4); else v.Gay(x + d, b - 0.4, 0, -1, 4.4);
            v.Mieng++;
        }

        static void GioNhanhHut(HinhGio v, HeGio h, double giua)
        {
            foreach (KeyValuePair<int, TangGio> t in h.Tang)
            {
                double y = h.YNhanh(t.Key); double[] xs = t.Value.So > 1 ? new double[] { giua + 26, giua + 58 } : new double[] { giua + 42 }; double xv = h.X - 3 - GIO_VAN;
                v.Duong(GIO_HUT, 0.35, xs[0], y, h.Van ? xv : h.XNoi(t.Key), y);
                foreach (double x in xs) { GioMieng(v, GIO_HUT, x, y, 2.4, true); v.Chu(x, y - 11.4, 0, "SEAG " + (t.Value.Mieng ?? "...") + " + OBD"); }
                if (xs.Length > 1) { v.Chu(giua + 42, y + 1.9, 0, GioChu(t.Value.Nhanh, h.EiNhanh)); v.Ten(GIO_HUT, giua + 44, y, 1, 0); }
                v.Chu(giua + 66, y + 1.9, 0, GioChu(t.Value.Nhanh, h.EiNhanh)); v.Ten(GIO_HUT, giua + 68, y, 1, 0);
                if (t.Value.So > 2) v.Chu(giua + 42, y - 3, 0, "(" + t.Value.So + " MIỆNG)");
                if (h.Van) { GioVan(v, h, xv, y); if (t.Key != h.Xa) v.Duong(GIO_HUT, 0.35, h.X - 3, y, h.X, y); }
            }
        }

        static void GioNhanhBu(HinhGio v, HeGio h, double giua)
        {
            foreach (KeyValuePair<int, TangGio> t in h.Tang)
            {
                double y0 = t.Key * GIO_H, y = h.YNhanh(t.Key);
                if (h.Loai == "lam")                                   // lam ở phần thấp của tường ngoài (D.14.5 a), gió tự vào
                {
                    double xl = giua + 8; v.Net(GIO_SAN, false, false, xl, y0, xl, y0 + 4); v.Net(GIO_SAN, false, false, xl, y0 + 12, xl, y0 + GIO_H);
                    v.Hop(GIO_MIENG, xl - 0.9, y0 + 4, xl + 0.9, y0 + 12); for (int i = 0; i < 5; i++) v.Net(GIO_MIENG, false, false, xl - 0.7, y0 + 4.6 + i * 1.5, xl + 0.7, y0 + 5.4 + i * 1.5);
                    v.Gay(xl - 7, y0 + 8, 1, 0, 5.5); v.Gay(xl + 1.6, y0 + 8, 1, 0, 5.5);
                    v.Chu(xl + 9, y0 + 9.4, -1, "LAM BÙ KHÍ TỰ NHIÊN"); v.Chu(xl + 9, y0 + 6.4, -1, (t.Value.So > 1 ? t.Value.So + " x " : "") + (t.Value.Mieng ?? (h.Dt > 0 ? "A ≥ " + SoVn.VietGon(h.Dt, 2) + " m²" : "...")));
                    v.Mieng++; continue;
                }
                double[] xs = t.Value.So > 1 ? new double[] { giua + 32, giua + 62 } : new double[] { giua + 47 }; double xv = h.X + 3;
                if (h.Van) { if (t.Key != h.Xa) v.Duong(GIO_CAP, 0.35, h.X, y, xv, y); GioVan(v, h, xv, y); }
                v.Duong(GIO_CAP, 0.35, h.Van ? xv + GIO_VAN : h.XNoi(t.Key), y, xs[xs.Length - 1], y); v.Chu(giua + 22.5, y + 1.9, 0, GioChu(t.Value.Nhanh, h.EiNhanh)); v.Ten(GIO_CAP, giua + 26, y, 1, 0);
                foreach (double x in xs) { GioMieng(v, GIO_CAP, x, y, 2, false); v.Chu(x + 5, y - 5.4, -1, "SAG " + (t.Value.Mieng ?? "...")); v.Chu(x + 5, y - 8.2, -1, "+ OBD"); }
                if (t.Value.So > 2) v.Chu(giua + 48, y + 1.9, 0, "(" + t.Value.So + " MIỆNG)");
            }
        }

        /// Khoang đệm, buồng thang, giếng thang: hai vạch đứng; miệng trên vách phía trục.
        static void GioBuong(HinhGio v, HeGio h)
        {
            double xw = h.X + GIO_TUONG, xw2 = xw + GIO_BUONG, y1 = h.Thap * GIO_H, y2 = (h.Cao + 1) * GIO_H;
            v.Net(GIO_VUNG, false, false, xw, y1, xw, y2); v.Net(GIO_VUNG, false, false, xw2, y1, xw2, y2);
            v.Chu((h.X + xw2) / 2, -4, 0, h.Loai == "thang" ? "BUỒNG THANG" : h.Loai == "gieng" ? "GIẾNG THANG MÁY" : h.Kieu.Diem == "b" ? "KHOANG ĐỆM THANG MÁY CHỮA CHÁY" : h.Kieu.Diem == "d" || h.Kieu.Diem == "h" ? "KHOANG ĐỆM BUỒNG THANG" : "KHOANG ĐỆM", 1.9);
            foreach (int i in h.Nhanh)
            {
                TangGio t = h.Tang[i]; double y = h.YNhanh(i);
                if (h.Van) { if (i != h.Xa) v.Duong(GIO_CAP, 0.35, h.X, y, h.X + 3, y); GioVan(v, h, h.X + 3, y); }
                v.Duong(GIO_CAP, 0.35, h.Van ? h.X + 3 + GIO_VAN : h.XNoi(i), y, xw - 1, y); if (!h.Van) v.Ten(GIO_CAP, h.X + 11, y, 1, 0);
                v.Chu(h.X + 10, y + (h.Van ? 7 : 1.9), 0, GioChu(h.Loai == "gieng" ? t.Nhanh ?? h.Ong : t.Nhanh, h.EiNhanh));
                v.Hop(GIO_MIENG, xw - 1, y - 3.5, xw + 1, y + 3.5); for (int k = -2; k <= 2; k++) v.Net(GIO_MIENG, false, false, xw - 0.8, y + k * 1.3 - 0.4, xw + 0.8, y + k * 1.3 + 0.4);
                v.Gay(xw + 1.6, y + 1.7, 1, 0, 6); v.Gay(xw + 1.6, y - 1.7, 1, 0, 6); v.Mieng++;
                v.Chu(xw + 2, y - 6, -1, (t.So > 1 ? t.So + " x " : "") + "SAG " + (t.Mieng ?? "...")); v.Chu(xw + 2, y - 8.8, -1, "+ OBD");
            }
        }

        /// Ống từ nhánh xa nhất qua trục đứng tới quạt, cỡ ống viết dọc theo trục; quạt đặt giữa các tầng của hệ thì thêm đoạn trục phía bên kia.
        static void GioTruc(HinhGio v, HeGio h, int n)
        {
            double yq = h.YQuat, d = h.Hut ? 1 : -1, xa = h.YNhanh(h.Xa); List<double> y = h.Nhanh.Select(i => h.YNhanh(i)).Concat(new double[] { yq }).ToList(); double y1 = y.Min(), y2 = y.Max();
            v.Duong(GioLop(h), 0.35, h.X - d * 3, xa, h.X, xa, h.X, yq, h.X + d * 6, yq);
            if (!h.CoTruc) return;
            if (y1 < Math.Min(xa, yq)) v.Duong(GioLop(h), 0.35, h.X, yq, h.X, y1); if (y2 > Math.Max(xa, yq)) v.Duong(GioLop(h), 0.35, h.X, yq, h.X, y2);
            int nhan = 0;
            for (int i = 0; i < n; i++)
            {
                double c = i * GIO_H + (h.Hut ? 16 : 31); if (c - 9 < y1 || c + 9 > y2) continue;
                v.Chu(h.X + d * 1.9, c, 0, GioChu(h.Ong, h.EiOng), GIO_C, Math.PI / 2); nhan++; double len = c < yq ? d : -d; v.Ten(GioLop(h), h.X, c + 1.5 * len, 0, len); // khí hút về phía quạt, khí cấp từ quạt đi ra
            }
            // trục chỉ thò lên mái: viết phía ngoài khúc rẽ, trục của một tầng thì không ghi EI (ống trên mái)
            if (nhan == 0) v.Chu(h.X - d * 1.9, h.Dat == n ? n * GIO_H + 9.5 : (y1 + y2) / 2, 0, h.SoTang > 1 ? GioChu(h.Ong, h.EiOng) : h.Ong ?? "...", GIO_C, Math.PI / 2);
        }

        /// Quạt nhìn ngang trong khung, đầu ngoài trời có lưới chắn côn trùng, bảng tên – lưu lượng – cột áp. Quạt hút bên phải trục, quạt cấp bên trái.
        static void GioQuat(HinhGio v, HeGio h, int n)
        {
            double x = h.X, y = h.YQuat, yMai = n * GIO_H; string lop = GioLop(h); bool bangDuoi = h.Dat < n; double bx = h.Hut ? x - 22 : x - 14, by = bangDuoi ? y - 7 : y + 21;
            if (h.TrenMai)
            {
                bx = x - 32; by = yMai + 26;
                if (h.Loai == "nap") v.Khoi.Add(new KyHieuGio { Ma = "CUA_TROI", X = x, Y = yMai + 4, R = 11, C = 8, Giua = true });
                else                                                    // quạt gắn mái: bệ, thân, chụp
                {
                    v.Hop(GIO_QUAT, x - 5, yMai, x + 5, yMai + 2); v.Hop(GIO_QUAT, x - 4, yMai + 2, x + 4, yMai + 6); v.Net(GIO_QUAT, true, false, x - 6, yMai + 6, x + 6, yMai + 6, x + 4, yMai + 9, x - 4, yMai + 9);
                    v.Net(GIO_QUAT, true, true, x, yMai + 4, x - 3, yMai + 5, x - 3, yMai + 3); v.Net(GIO_QUAT, true, true, x, yMai + 4, x + 3, yMai + 5, x + 3, yMai + 3);
                }
                v.Gay(x - 2, yMai - 7, 0, 1, 6); v.Gay(x + 2, yMai - 7, 0, 1, 6); if (h.Sl > 1) v.Chu(x + 7.5, yMai + 4, -1, "x" + h.Sl, 2.5);
            }
            else
            {
                double d = h.Hut ? 1 : -1, xk = x + d * 13.5;           // d: phía quạt so với trục
                v.Duong(lop, 0.35, x + d * 21, y, x + d * 25, y);
                v.Hop(GIO_QUAT, xk - 7.5, y - 4.5, xk + 7.5, y + 4.5); v.Khoi.Add(new KyHieuGio { Ma = h.Hut ? "QUAT_HUT_KHOI" : h.Loai == "bu" ? "QUAT_BU_KHI" : "QUAT_TANG_AP", X = xk, Y = y, R = 13.6, C = 8, Giua = true });
                if (!bangDuoi) foreach (double c in new double[] { -5, 5 }) v.Net(GIO_QUAT, false, false, xk + c, y - 4.5, xk + c, yMai);
                v.Net(lop, true, false, x + d * 25, y, x + d * 29, y + 2.4, x + d * 29, y - 2.4); v.Chu(x + d * 28, y + 4.2, 0, "c/w I.S");
                double xg = h.Hut ? x + 30.5 : x - 36.5; v.Gay(xg, y + 1.7, 1, 0, 6); v.Gay(xg, y - 1.7, 1, 0, 6);
                if (h.Sl > 1) v.Chu(xk - d * 0.5, y - 6.4, 0, "x" + h.Sl, 2.5);
                if (bangDuoi) bx = h.Hut ? x + 4 : x - 38;
            }
            List<string[]> dong = new List<string[]> { new string[] { (h.Loai == "nap" ? "NẮP THOÁT KHÓI " : h.Hut || h.Loai == "mai" ? "QUẠT HÚT KHÓI " : h.Loai == "bu" ? "QUẠT BÙ KHÍ " : "QUẠT TĂNG ÁP ") + (h.Loai == "bu" ? Regex.Replace(h.Ten, "^bù khí +", "", RegexOptions.IgnoreCase) : h.Ten) } };
            if (h.CoQuat) dong.Add(new string[] { GioSo(h.Q) + " m³/h", GioSo(h.Pa) + " Pa" });
            if (h.Hut || h.Loai == "mai") dong.Add(new string[] { (string)BtTri("gio_chiu_nhiet") });
            const double W = 34, C = 4.4;
            for (int i = 0; i < dong.Count; i++)
                for (int j = 0; j < dong[i].Length; j++)
                {
                    double w = W / dong[i].Length, a = bx + j * w, b = by - i * C; v.Hop(GIO_CHU, a, b - C, a + w, b);
                    v.Chu(a + w / 2, b - C / 2, 0, dong[i][j], Math.Min(GIO_C, GIO_C * (w - 1.5) / HinhPhang.RongChu(dong[i][j], GIO_C)));
                }
        }

        /// Tủ điều khiển quạt ở hàng thấp nhất và bốn đường vào tủ.
        static void GioTu(HinhGio v, double xt, double xp, double xChu)
        {
            v.Hop(GIO_QUAT, xt - 10, 4, xt + 10, 22); v.Khoi.Add(new KyHieuGio { Ma = "TU_QUAT", X = xt, Y = 13.5, R = 18.5, C = 14.5, Giua = true }); v.Chu(xt, 2, 0, "TỦ ĐIỀU KHIỂN QUẠT");
            string[] chu = { "TÍN HIỆU TỪ TỦ TRUNG TÂM BÁO CHÁY", "NGUỒN ĐIỆN LƯỚI", "NGUỒN ĐIỆN MÁY PHÁT", "NÚT ĐIỀU KHIỂN BẰNG TAY TẠI PHÒNG TRỰC" }, ma = { "BC_TT", null, null, "NUT_KHOI" };
            for (int i = 0; i < 4; i++)
            {
                double y = 20 - i * 4.6; v.Duong(ma[i] == null ? GIO_CAPQ : GIO_CAPT, 0, xp, y, ma[i] == null ? xp + 15 : xp + 10, y); v.Chu(xChu, y, -1, chu[i]);
                v.Ten(ma[i] == null ? GIO_CAPQ : GIO_CAPT, xp, y, -1, 0, 2); if (ma[i] != null) v.Khoi.Add(new KyHieuGio { Ma = ma[i], X = xp + 12.5, Y = y, R = 5, C = 4.2, Giua = true });
            }
        }

        static void GioGhiChu(HinhGio v, List<HeGio> he, double phai)
        {
            bool hut = he.Exists(h => h.Hut || h.TrenMai), bu = he.Exists(h => h.Loai == "bu" || h.Loai == "lam"), ta = he.Exists(h => !h.HanhLang && !h.TrenMai), cap = ta || he.Exists(h => h.Loai == "bu"), quat = he.Exists(h => h.CoQuat); const string QC = "QCVN 06:2022/BXD, ", QU = " (quy ước theo hồ sơ mẫu).";
            Func<string, string> so = k => SoVn.VietGon(HangSo.So(PhienTangAp.DU_LIEU, k), 1);
            List<string> ten = new List<string>(), d = new List<string>(); if (hut) ten.Add("HÚT KHÓI"); if (bu) ten.Add("BÙ KHÍ"); if (ta) ten.Add("TĂNG ÁP");
            v.Chu(phai / 2, -13, 0, "SƠ ĐỒ NGUYÊN LÝ HỆ THỐNG " + string.Join(", ", ten), 5);
            if (he.Exists(h => h.Hut || h.Loai == "mai")) d.Add("Quạt hút khói chịu nhiệt " + ((string)BtTri("gio_chiu_nhiet")).ToLower().Replace("°c", "°C") + QU.TrimEnd('.', ')') + "); đối chiếu nhiệt độ tính toán của dòng khí theo " + QC + "D.9 a.");
            if (quat) d.Add("Tủ điều khiển quạt cấp điện từ hai nguồn: điện lưới và máy phát" + QU);
            if (quat) d.Add("Quạt tự chạy theo tín hiệu báo cháy và chạy tay bằng nút ở phòng trực" + QU);
            if (hut) d.Add("Khi bật hút khói: tắt thông gió, điều hòa không khí chung, đóng van ngăn cháy thường mở (" + QC + "D.1.4).");
            if (quat) d.Add("Cáp cấp nguồn quạt là cáp chống cháy, mỗi quạt một đường cáp riêng" + QU);
            d.Add("Chỗ ống, cáp xuyên tường, sàn bịt kín bằng vật liệu chống cháy" + QU);
            if (he.Exists(h => h.Van)) d.Add("Van MFD là van ngăn cháy thường đóng có động cơ. Giới hạn chịu lửa của ống, van: " + QC + (hut ? "D.9 b, D.9 c (hút)" : "") + (hut && cap ? "; " : "") + (cap ? "D.13 b, D.13 d (cấp)" : "") + ".");
            if (bu) d.Add("Miệng bù khí thấp hơn miệng hút ít nhất " + SoVn.VietGon(BtSo("gio_cach_bu"), 1) + " m (" + QC + "D.13 f)" + (he.Exists(h => h.Loai == "lam") ? "; vận tốc gió qua lam không quá " + SoVn.VietGon(BtSo("gio_v_lam"), 1) + " m/s (D.14.5 a)." : "."));
            if (he.Exists(h => h.Hut || h.Loai == "mai") && he.Exists(h => h.CoQuat && !h.Hut && !h.TrenMai)) d.Add("Cửa lấy gió cách cửa xả khói ít nhất " + SoVn.VietGon(BtSo("gio_cach_xa"), 1) + " m (" + QC + "D.13 c).");
            if (ta) d.Add("Áp suất dư trong buồng thang, khoang đệm, giếng thang máy từ " + so("dp_min") + " Pa đến " + so("dp_max") + " Pa (" + QC + "D.11).");
            d.Add((hut ? "SEAG: miệng hút khói. " : "") + (cap ? "SAG: miệng cấp gió. " : "") + "OBD: cánh chỉnh lưu lượng. MFD: van ngăn cháy thường đóng có động cơ. c/w I.S: kèm lưới chắn côn trùng.");
            double y = -23; v.Chu(3, y, -1, "GHI CHÚ:", 2.5); double w = 0;
            for (int i = 0; i < d.Count; i++) { string s = (i + 1) + ". " + d[i]; v.Chu(3, y -= 3.8, -1, s, 1.9); w = Math.Max(w, HinhPhang.RongChu(s, 1.9)); }
            v.Hop(GIO_CHU, 0, y - 3, w + 6, -20);
        }
    }
}
