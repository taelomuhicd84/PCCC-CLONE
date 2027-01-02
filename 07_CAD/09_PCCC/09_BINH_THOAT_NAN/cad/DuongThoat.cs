// Thao tác spec "duong_thoat": tuyến thoát nạn trên mặt bằng từ chỗ xa nhất tới lối ra, mũi tên, L = … m; xưởng, kho thì vẽ dải lối đi hai nét. Hai bước như den_exit, nền chung BoTriTuong.cs, đường đi giữa lối đi ở DuongTam.cs.
// Trị số: 03_DU_LIEU/bo_tri_chuong_exit.json (thoat_*). Bài: 07_CAD/01_TRI_THUC_VE/ve/binh-thoat-nan.md. C# 5.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.Binh;
using TKPCCC.TinhToan.DoRoi;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string DT_DAU = "duong_thoat"; // khoá XData của hình do máy vẽ

        /// hop, loi_ra, la_phong; tu "diem_xa" (chỗ xa nhất trong phòng) | "cua" (tâm cửa phòng); dai (mm, bề rộng dải lối đi: vẽ hai nét thay cho một nét); gioi_han (m, Phụ lục G QCVN 06); p (chỗ đặt ghi chú ký hiệu). Không có loi_ra: chỉ trả lối ra.
        static void OpDuongThoat(GoiSpec g, Dictionary<string, object> o)
        {
            HnPhaiModel(g); BtNapDuLieu(); string tu = LayChu(o, "tu", "diem_xa"); double dai = LaySo(o, "dai", 0) * 0.001, gioiHan = LaySo(o, "gioi_han", 0);
            if (tu != "diem_xa" && tu != "cua") throw new System.Exception("\"tu\" là \"diem_xa\" (từ chỗ xa nhất trong phòng) hoặc \"cua\" (từ tâm cửa phòng, khi phòng ngăn cháy với đường thoát nạn), " + BtCanCu("thoat_do"));
            if (dai < 0 || dai > 0 && (dai < 0.6 || dai > 10) || gioiHan < 0) throw new System.Exception("\"dai\" là bề rộng dải lối đi, mm (vd 1200); \"gioi_han\" là m");
            List<BtNen> ds = BtQuet(g, o); Dictionary<string, object> kq; if (Lay(o, "loi_ra") == null) { kq = BtBuoc1(ds); kq["op"] = "duong_thoat"; g.KqDoc.Add(kq); return; }
            BtNhanLoiRa(g, ds, Lay(o, "loi_ra")); double[] hop = HopOp(g, o); List<object> tuyen = new List<object>(); List<BtNen> ve = ds.FindAll(n => n.Ra.Count > 0);
            List<KeyValuePair<BtNen, List<DtTuyen>>> tinh = ve.Select(n => new KeyValuePair<BtNen, List<DtTuyen>>(n, DtChon(n, tu == "cua"))).ToList();
            HnXoa(g, hop, DT_DAU); // tính xong hết mới xoá hình cũ
            foreach (KeyValuePair<BtNen, List<DtTuyen>> x in tinh)
            {
                BtNen n = x.Key; HnMb k = HnGom(g, ds.Count == 1 ? hop : n.Mb.H, n.Mb.GocX, n.Mb.GocY, DT_DAU); k.Vach = n.Mb.Vach; DtVe(n, k, x.Value, dai); DtTuyen xa = x.Value.Where(t => !t.Phu).OrderByDescending(t => t.L).FirstOrDefault();
                foreach (DtTuyen t in x.Value.Where(t => !t.Phu))
                {
                    double[] d = t.P[0], c = t.P[t.P.Count - 1]; Dictionary<string, object> r = new Dictionary<string, object> { { "tu", n.Ra2(d[0], d[1]) }, { "phong", t.Phong }, { "toi", n.Ra2(c[0], c[1]) }, { "l_m", t.L } }; if (ds.Count > 1) r["tang"] = n.Mb.Ten; if (t == xa) r["xa_nhat"] = true; tuyen.Add(r);
                }
                if (xa != null && gioiHan > 0 && xa.L > gioiHan) n.Bao.Add("tuyến dài nhất " + SoVn.VietGon(xa.L, 1) + " m quá giới hạn đã khai " + SoVn.VietGon(gioiHan, 1) + " m");
                foreach (DtTuyen t in x.Value.Where(t => !t.Phu && n.Ra.Count > 1 && t.Cut)) n.Bao.Add(t.Phong + " " + n.O(t.P[0][0], t.P[0][1]) + " chỉ có một hướng thoát nạn: so với giới hạn của hành lang cụt");
            }
            if (Lay(o, "p") != null) DtGhiChu(g, P(g, Lay(o, "p"), "p"));
            List<string> bao = ds.SelectMany(n => n.Bao).Distinct().ToList();
            if (gioiHan == 0) bao.Add("chưa so với giới hạn: tra Phụ lục G QCVN 06:2022/BXD theo nhóm nhà, bậc chịu lửa, mật độ người rồi thêm \"gioi_han\" (m)");
            bao.Add(tu == "cua" ? "đo từ tâm cửa phòng: chỉ đúng khi phòng ngăn cháy với đường thoát nạn, " + BtCanCu("thoat_do") : "đo từ chỗ xa nhất trong phòng; phòng ngăn cháy với đường thoát nạn thì được đo từ tâm cửa, thêm \"tu\":\"cua\" (" + BtCanCu("thoat_do") + ")");
            g.KqDoc.Add(new Dictionary<string, object> { { "op", "duong_thoat" }, { "buoc", 2 }, { "tuyen", tuyen }, { "canh_bao", bao } });
        }

        /// Một tuyến: P từ chỗ xa nhất (hoặc cửa phòng) tới lối ra; L = m, cộng các đoạn đã vẽ; Phu = nhánh từ cửa phòng nhập vào tuyến chính, chỉ vẽ mũi tên; Cut = chỉ tới được một lối ra.
        class DtTuyen { public List<double[]> P; public double L; public string Phong = ""; public bool Phu, Cut; }

        /// Mỗi lối ra một tuyến từ chỗ xa nhất trong các chỗ gần lối ra đó nhất; rồi nhánh từ những cửa phòng chưa có tuyến nào đi qua.
        static List<DtTuyen> DtChon(BtNen n, bool tuCua)
        {
            MatBangMp mb = n.Mb; List<DtTuyen> kq = new List<DtTuyen>(); List<Func<double[], double>> f = n.Ra.Select(r => n.Duong.Tho(r.P)).ToList();
            List<int> phong = Enumerable.Range(0, mb.Phong.Count).Where(i => BtDiDuoc(mb.Phong[i]) && (mb.Phong[i].LyDoBo == "" || BtLoiDi(mb.Phong[i]))).ToList();
            // Cửa phòng mở ra lối đi: {x, y, phòng lối đi}, kèm hướng từ phòng ra và số phòng
            List<double[]> cua = mb.Cua.Where(c => c.Loai == LoaiVach.Cua && c.A >= 0 && c.B >= 0 && !n.VachDon.Contains(c) && phong.Contains(c.A) && phong.Contains(c.B) && BtLoiDi(mb.Phong[c.A]) != BtLoiDi(mb.Phong[c.B]))
                .Select(c => { bool a = BtLoiDi(mb.Phong[c.A]); double s = a ? 1 : -1; return new double[] { c.X, c.Y, a ? c.A : c.B, -c.Uy * s, c.Ux * s, a ? c.B : c.A }; }).ToList();
            List<double[]> diem = phong.Where(i => !tuCua || BtLoiDi(mb.Phong[i])).SelectMany(i => BtMau(n, i)).ToList(); if (tuCua) { diem = cua.Concat(diem.Where(p => cua.Count == 0)).ToList(); foreach (int i in phong.Where(i => !BtLoiDi(mb.Phong[i]) && !cua.Exists(c => (int)c[5] == i) && !n.Ra.Exists(r => r.Trong == i))) diem.AddRange(BtMau(n, i)); }
            var bi = diem.Where(p => f.All(x => x(p) == double.MaxValue)).GroupBy(p => (int)p[2]).Where(x => x.Count() * 2 > diem.Count(p => p[2] == x.Key)).ToList(); List<string> kin = bi.Select(x => mb.Phong[x.Key].Ten + " " + n.O(x.First()[0], x.First()[1])).ToList(); diem.RemoveAll(p => bi.Exists(x => x.Key == (int)p[2])); // phòng chỉ đọc được một góc thì không lấy góc đó làm chỗ xa nhất
            if (kin.Count > 0) n.Bao.Add("không đọc được đường đi từ lối ra nào tới: " + BtGon(kin) + ". Chưa vẽ tuyến từ đó, soát cửa trên bản vẽ");
            List<double[]> toi = new List<double[]>();
            for (int j = 0; j < n.Ra.Count; j++)
            {
                double[] xa = null; double m = 0; foreach (double[] p in diem) { double v = f[j](p); if (v == double.MaxValue || Enumerable.Range(0, f.Count).Any(i => i != j && f[i](p) < v)) continue; if (BtDuong.Met(v) > m) { m = BtDuong.Met(v); xa = p; } }
                if (xa == null || m < 2) { n.Bao.Add("lối ra " + n.O(n.Ra[j].P[0], n.Ra[j].P[1]) + ": không có chỗ nào gần lối ra này hơn các lối ra khác, không vẽ tuyến"); continue; }
                List<double[]> t = n.Duong.Tam(n.Ra[j].P, xa); if (t == null) continue; int ph = xa.Length > 5 ? (int)xa[5] : (int)xa[2]; toi.Add(xa);
                kq.Add(new DtTuyen { P = t, L = Math.Round(TinhBinh.Dai(t), 1, MidpointRounding.AwayFromZero), Phong = mb.Phong[ph].Ten, Cut = f.Count(x => x(xa) < 1e6) < 2 });
            }
            n.Duong.BaoXuyen(n.Ra.Select(r => r.P).ToList(), toi);
            foreach (double[] c in cua)
            {
                Func<double[], double[]> gan = q => kq.Select(t => TinhBinh.GanNhat(t.P, q)).OrderBy(x => x[2]).FirstOrDefault() ?? new double[] { 0, 0, double.MaxValue };
                if (gan(c)[2] < 0.4) continue; int j = Enumerable.Range(0, f.Count).OrderBy(i => f[i](c)).First(); List<double[]> t0 = f[j](c) < double.MaxValue ? n.Duong.Tam(n.Ra[j].P, c) : null; if (t0 == null) continue;
                // Mũi tên bắt đầu từ trong phòng, qua giữa cửa; nhánh dừng ở chỗ nhập vào tuyến đã có
                List<double[]> p = new List<double[]> { new double[] { c[0] - c[3] * 0.5, c[1] - c[4] * 0.5 }, new double[] { c[0], c[1] } }; bool nhap = false;
                for (int i = 0; i + 1 < t0.Count && !nhap; i++) { double l = TinhDoRoi.Cach(t0[i], t0[i + 1]); for (double s = 0.1; s < l && !nhap; s += 0.1) { double[] q = { t0[i][0] + (t0[i + 1][0] - t0[i][0]) * s / l, t0[i][1] + (t0[i + 1][1] - t0[i][1]) * s / l }; double[] v = gan(q); if (v[2] < 0.4) { p.Add(v); nhap = true; } } if (!nhap) p.Add(t0[i + 1]); }
                kq.Add(new DtTuyen { P = TinhBinh.Nan(p, (a, b) => false), Phu = true });
            }
            return kq;
        }

        static void DtVe(BtNen n, HnMb k, List<DtTuyen> ds, double dai)
        {
            GoiSpec g = k.G; ObjectId lop = DamBaoLayer(g.Db, g.Tr, LAYER_THOAT_NAN, 8); IList kich = (IList)BtTri(dai > 0 ? "thoat_mui_dai" : "thoat_mui"); double lMui = D(kich[0]), cach = D(kich[1]);
            Action<Entity> them = e => { e.ColorIndex = 1; HnThem(k, e, DT_DAU, "1"); }; Func<List<double[]>, bool, Polyline> net = (p, kin) => TaoPline(p.Select(q => k.W(q[0], q[1])).ToList(), kin, lop); List<KeyValuePair<DtTuyen, double[]>> mui = new List<KeyValuePair<DtTuyen, double[]>>();
            foreach (DtTuyen t in ds)
            {
                if (dai > 0)
                {
                    Polyline tim = net(t.P, false);
                    foreach (double s in new double[] { dai / 2, -dai / 2 }) try { foreach (DBObject x in tim.GetOffsetCurves(s / k.M)) { Polyline y = x as Polyline; if (y == null) x.Dispose(); else { y.LayerId = lop; them(y); } } } catch (Autodesk.AutoCAD.Runtime.Exception) { n.Bao.Add("tuyến từ " + n.O(t.P[0][0], t.P[0][1]) + " gấp khúc quá ngắn, không vẽ được một mép dải: vẽ tay"); }
                    tim.Dispose();
                }
                else them(net(t.P, false));
                List<double[]> m = TinhBinh.MuiTen(t.P, lMui, cach).FindAll(q => !mui.Exists(x => TinhDoRoi.Cach(x.Value, q) < 0.7 * lMui)); mui.AddRange(m.Select(q => new KeyValuePair<DtTuyen, double[]>(t, q)));
            }
            // Giữa mỗi lối ra một mũi tên chỉ ra
            foreach (BtLoiRa r in n.Ra) { double e = r.C.A == r.Trong ? -1 : 1, nx = -r.C.Uy * e, ny = r.C.Ux * e; mui.RemoveAll(x => TinhDoRoi.Cach(x.Value, r.P) < 0.7 * lMui); mui.Add(new KeyValuePair<DtTuyen, double[]>(null, new double[] { r.P[0] + nx * 0.2, r.P[1] + ny * 0.2, nx, ny })); }
            // Mũi tên đè chữ có sẵn thì bỏ, trừ mũi tên ở lối ra và mũi tên duy nhất của tuyến
            List<BtKhoi> chuCu = k.Chu.ToList(); foreach (DtTuyen t in ds) { List<KeyValuePair<DtTuyen, double[]>> cua = mui.FindAll(x => x.Key == t), de = cua.FindAll(x => chuCu.Exists(z => BtCham(new BtKhoi { X = x.Value[0], Y = x.Value[1], Ux = x.Value[2], Uy = x.Value[3], A = lMui / 2, B = 0.12 }, z, 0))); if (de.Count < cua.Count) mui.RemoveAll(x => de.Exists(y => y.Value == x.Value)); }
            foreach (double[] q in mui.Select(x => x.Value)) { them(DtMui(k, q, lMui, dai > 0, lop)); k.Chu.Add(new BtKhoi { X = q[0], Y = q[1], Ux = q[2], Uy = q[3], A = lMui / 2, B = dai > 0 ? dai / 2 : 0.15 }); }
            foreach (DtTuyen t in ds) for (int i = 0; i + 1 < t.P.Count; i++) k.Chu.Add(HnKhoi(new HnOng { X1 = t.P[i][0], Y1 = t.P[i][1], X2 = t.P[i + 1][0], Y2 = t.P[i + 1][1] }));
            foreach (DtTuyen t in ds.Where(t => !t.Phu))
            {
                double[] d = t.P[0]; const double R = 0.3; foreach (double r in new double[] { R, R / 2 }) { Circle v = new Circle(k.W(d[0], d[1]), Vector3d.ZAxis, r / k.M) { LayerId = lop }; them(v); }
                k.Chu.Add(new BtKhoi { X = d[0], Y = d[1], Ux = 1, A = R, B = R }); int j = Enumerable.Range(0, t.P.Count - 1).OrderByDescending(i => TinhDoRoi.Cach(t.P[i], t.P[i + 1])).First(); string chu = "L=" + t.L.ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ',') + "m";
                DtChu(k, t.P[j], t.P[j + 1], chu, lop, dai > 0 ? dai / 2 : 0, them);
                if (dai > 0) { double[] a = t.P[j], b = t.P[j + 1]; double l = TinhDoRoi.Cach(a, b), ux = (b[0] - a[0]) / l, uy = (b[1] - a[1]) / l, x = a[0] + ux * l * 0.15, y = a[1] + uy * l * 0.15; VeKt(g, k.W(x - uy * dai / 2, y + ux * dai / 2), k.W(x + uy * dai / 2, y - ux * dai / 2), 0, k.Cao / k.M, lop); DtDanhDauCuoi(k); }
            }
        }

        /// Ghi dấu cho đối tượng vừa thêm cuối cùng (VeKt tự thêm vào bản vẽ).
        static void DtDanhDauCuoi(HnMb k) { Entity e = (Entity)k.G.Tr.GetObject(k.G.Ms.Cast<ObjectId>().Last(), OpenMode.ForWrite); e.ColorIndex = 1; TT_GhiXData(k.G.Db, k.G.Tr, e, new Dictionary<string, string> { { DT_DAU, "1" } }); }

        /// Mũi tên giữa q, hướng q[2], q[3]: đặc (đầu nhọn trên nét tuyến) hoặc rỗng (nằm giữa dải lối đi).
        static Entity DtMui(HnMb k, double[] q, double l, bool rong, ObjectId lop)
        {
            Func<double, double, Point3d> w = (x, y) => k.W(q[0] + q[2] * x - q[3] * y, q[1] + q[3] * x + q[2] * y);
            if (rong) { double b = l * 0.11, c = l * 0.24, d = l * 0.12; return TaoPline(new Point3d[] { w(-l / 2, b), w(d, b), w(d, c), w(l / 2, 0), w(d, -c), w(d, -b), w(-l / 2, -b) }.ToList(), true, lop); }
            Polyline p = TaoPline(new List<Point3d> { w(-l / 2, 0), w(l / 2 - 0.4, 0), w(l / 2, 0) }, false, lop); p.SetStartWidthAt(0, 0.05 / k.M); p.SetEndWidthAt(0, 0.05 / k.M); p.SetStartWidthAt(1, 0.24 / k.M); p.SetEndWidthAt(1, 0); return p;
        }

        /// Chữ L=… dọc đoạn a-b, hai bên, chỗ ít đè thứ khác nhất; ra xa thêm nửa bề rộng dải.
        static void DtChu(HnMb k, double[] a, double[] b, string t, ObjectId lop, double nua, Action<Entity> them)
        {
            double l = TinhDoRoi.Cach(a, b), g = GocDoc(Math.Atan2(b[1] - a[1], b[0] - a[0])), u = Math.Cos(g), v = Math.Sin(g), r = HnRong(k, t) / 2; List<BtKhoi> can = k.Chu.Concat(k.Tb.Select(x => x.K)).Concat(k.Cot).ToList(); BtKhoi tot = null; double diem = double.MaxValue;
            for (double s = Math.Min(r + 0.2, l / 2); s <= Math.Max(l / 2, l - r - 0.2) + 1e-6; s += 0.4)
                foreach (double d in new double[] { 1, -1, 1.6, -1.6, 2.4, -2.4 })
                {
                    double e = d * k.Cao + Math.Sign(d) * nua; BtKhoi q = new BtKhoi { X = a[0] + (b[0] - a[0]) * s / l - v * e, Y = a[1] + (b[1] - a[1]) * s / l + u * e, Ux = u, Uy = v, A = r, B = 0.6 * k.Cao };
                    double m = 3 * can.Count(z => BtCham(q, z, 0.03)) + 0.5 * Math.Abs(d) + Math.Abs(s / l - 0.5); foreach (double c in new double[] { -0.6, 0, 0.6 }) m += 2 * k.Vach.Cat(q.X - u * r - v * c * k.Cao, q.Y - v * r + u * c * k.Cao, q.X + u * r - v * c * k.Cao, q.Y + v * r + u * c * k.Cao, LoaiVach.TatCa).Count;
                    if (m < diem) { diem = m; tot = q; }
                }
            k.Chu.Add(tot); them(TaoChu(k.G, k.W(tot.X, tot.Y), t, k.Cao / k.M, g * 180 / Math.PI, true, lop));
        }

        /// Ghi chú ký hiệu tại p (góc trên trái). Gọi lại cùng chỗ thì thay, chỗ khác thì thêm một bản (bản vẽ nhiều tầng có thể cần nhiều bản).
        static void DtGhiChu(GoiSpec g, Point3d p)
        {
            double m = HeSoMet(g.Db); HnMb k = new HnMb { G = g, M = m, Gx = p.X * m, Gy = p.Y * m, Cao = LaySo(NhomKyHieu("chu"), "cao", 250) * 0.001 }; ObjectId lop = DamBaoLayer(g.Db, g.Tr, LAYER_THOAT_NAN, 8); double c = k.Cao; string khoa = "ghi_chu_thoat";
            string dau = Math.Round(k.Gx).ToString("0", CultureInfo.InvariantCulture) + ";" + Math.Round(k.Gy).ToString("0", CultureInfo.InvariantCulture); g.Xoa += TT_XoaTheoDau(g.Db, g.Tr, khoa, dau);
            Action<Entity, int> them = (e, mau) => { e.ColorIndex = mau; HnThem(k, e, khoa, dau); }; Action<double, string> chu = (y, t) => { MText x = TaoChu(g, k.W(5 * c, y), t, c / m, 0, false, lop); x.Attachment = AttachmentPoint.MiddleLeft; them(x, 1); };
            foreach (double r in new double[] { 0.3, 0.15 }) them(new Circle(k.W(2 * c, -c), Vector3d.ZAxis, r / m) { LayerId = lop }, 1); chu(-c, "VỊ TRÍ XA NHẤT TỚI LỐI RA THOÁT NẠN");
            them(DtMui(k, new double[] { 2 * c, -3.4 * c, 1, 0 }, 0.7, false, lop), 1); chu(-3.4 * c, "HƯỚNG THOÁT NẠN"); chu(-5.8 * c, "CHIỀU DÀI ĐƯỜNG THOÁT NẠN"); MText l = TaoChu(g, k.W(2 * c, -5.8 * c), "L=…m", c / m, 0, true, lop); them(l, 1);
        }
    }
}
