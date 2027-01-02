// Phép tính 14 tăng áp – bù khí — quạt, cửa lấy gió trên mái của thao tác spec "tang_ap" (MatBangTa.cs). C# 5.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.MoPhong;
using TKPCCC.TinhToan.TangAp;

namespace TKPCCC
{
    public partial class Lenh
    {
        /// Mặt bằng mái chỉ có lưới trục, không buồng nào: bộ quét phòng bỏ qua, ở đây vẫn cần để đặt quạt.
        static void TT_TaThemMai(Database db, double[] h, double m, List<TT_TangTa> ds, List<string> luuY)
        {
            bool sot;
            if (ds.Exists(t => TangTa.ThuTu(TT_TaKhoaTang(t)[0]) >= 997)) return;
            foreach (TT_TangHk t in TT_HkTachTang(db, h, m))
            {
                string ten = TangTa.TrongTen(t.Chu, out sot);
                if (ten == "" || ds.Exists(x => x.Mb.H.SequenceEqual(t.H))) continue;
                MatBangMp mb = new MatBangMp { Ten = t.Ten, Chu = t.Chu, SoTang = t.SoTang, GocX = t.H[0] * m, GocY = t.H[1] * m, M = m, H = t.H }; TT_TangTa x0 = new TT_TangTa { Mb = mb, Ten = TT_TaTenTang(mb, luuY), Khop = false };
                if (TangTa.ThuTu(TT_TaKhoaTang(x0)[0]) >= 997) { ds.Add(x0); luuY.RemoveAll(s => s.EndsWith("Tầng này chưa tính.", StringComparison.Ordinal) && s.StartsWith(t.Ten + ":", StringComparison.Ordinal)); return; }
            }
        }

        /// Mặt bằng không trùng phòng nào với tầng dưới: canh theo bóng trục cùng tên.
        static void TT_TaCanLuoi(List<TT_TangTa> ds, Func<TT_TangTa, TT_VeTa> lay, List<string> luuY)
        {
            for (int i = 1; i < ds.Count; i++)
            {
                TT_TangTa t = ds[i];
                if (t.Khop) continue;
                TT_VeTa v = lay(t), d = null; double[] lech = new double[2];
                for (int j = i - 1; j >= 0 && d == null; j--)
                {
                    d = lay(ds[j]);
                    for (int u = 0; u < 2; u++)
                    {
                        List<KeyValuePair<string, double>> a = u == 0 ? v.TrucX : v.TrucY, b = u == 0 ? d.TrucX : d.TrucY;
                        List<double> x = a.Where(p => b.Exists(q => q.Key == p.Key)).Select(p => b.First(q => q.Key == p.Key).Value - p.Value).OrderBy(p => p).ToList();
                        if (x.Count < 2 || x[x.Count - 1] - x[0] > 0.3) { d = null; break; } // trùng tên mà khác nhịp: không phải cùng lưới
                        lech[u] = x[x.Count / 2];
                    }
                    if (d != null) { t.Dx = ds[j].Dx + lech[0]; t.Dy = ds[j].Dy + lech[1]; }
                }
                string goi = TangTa.Goi(t.Ten);
                if (d == null) { if (t.Ph.Count == 0) luuY.Add(goi + ": không có buồng nào, không có lưới trục trùng tên với tầng dưới nên chưa biết trục đứng lên chỗ nào: soát vị trí quạt."); continue; }
                luuY.RemoveAll(s => s.Contains("không khớp được vị trí với mặt bằng tầng khác") && s.StartsWith(goi.Substring(goi.IndexOf(' ') + 1), StringComparison.CurrentCultureIgnoreCase)); t.Khop = true;
                luuY.Add(goi + ": không trùng phòng nào với tầng dưới, máy canh theo lưới trục trùng tên.");
            }
        }

        /// Bốn phía đều gặp tường, lan can: nằm trong đường bao mái. shortcut: mái hình chữ U thì sân giữa hai cánh cũng tính là trong.
        static bool TT_TaTrongBao(TT_VeTa v, double x, double y)
        {
            Point2d p = new Point2d((x + v.Mb.GocX) / v.M, (y + v.Mb.GocY) / v.M); double xa = 200 / v.M;
            foreach (Vector2d h in new Vector2d[] { new Vector2d(xa, 1e-3 * xa), new Vector2d(-xa, 1e-3 * xa), new Vector2d(1e-3 * xa, xa), new Vector2d(1e-3 * xa, -xa) }) if (!v.Can.Exists(k => TT_TaCatNhau(p, p + h, k[0], k[1]))) return v.Duoi != null && TT_TaTrongBao(v.Duoi, x + v.T.Dx - v.Duoi.T.Dx, y + v.T.Dy - v.Duoi.T.Dy);
            return true;
        }

        /// Quạt nằm ngang cạnh trục ở tầng đặt quạt, đầu lấy gió có louver. Hình quạt: PhuKienHk.Dung của phép tính 13.
        static void TT_TaVeQuat(KqTa k, TT_VeTa v, double[] b, List<TT_HutTa> hut, List<TT_TangTa> ds, Dictionary<string, object> r, List<string> luuY, List<object> dsDo)
        {
            TT_TangTa t = v.T; double cx = (b[0] + b[2]) / 2, cy = (b[1] + b[3]) / 2, xa5 = HangSo.So(PhienTangAp.DU_LIEU, "cach_xa");
            v.He = k.Ten(); v.Neo = new double[] { cx, cy };
            List<double[]> cuaXa = TT_TaCuaXa(hut, ds, t);
            double rg = Math.Max(k.Rong, k.Cao) / 2000.0, tot = -1, dk = 2 * Math.Sqrt(k.Rong * k.Cao / Math.PI) / 1000, can = 1.6 + Math.Min(1, dk) + 2 * Math.Max(0.3, 1.5 * Math.Abs(k.Rong / 1000.0 - dk)); double[] h = null; int dau = 0;
            for (int i = 0; i < 4; i++)
            {
                double ux = i == 0 ? 1 : i == 1 ? -1 : 0, uy = i == 2 ? 1 : i == 3 ? -1 : 0, mep = i < 2 ? (b[2] - b[0]) / 2 : (b[3] - b[1]) / 2, thoang = 0; bool vuong = false;
                for (double d = mep + 0.15; d < mep + 15 && !vuong; d += 0.1)
                {
                    foreach (double ng in new double[] { -rg, 0, rg }) { double x = cx + ux * d - uy * ng, y = cy + uy * d + ux * ng; if (!TT_TaTrongBao(v, x, y) || v.Mb.Vach.TrongTuong(x, y, LoaiVach.TatCa) || v.Ban.Exists(z => x > z[0] && x < z[2] && y > z[1] && y < z[3]) || v.Mb.PhongTai(x, y) >= 0 && v.T.Ph[v.Mb.PhongTai(x, y)].Loai != null || !TT_HkTrong(t.Mb.H, new Point2d((x + t.Mb.GocX) / v.M, (y + t.Mb.GocY) / v.M))) vuong = true; }
                    if (!vuong) thoang = d;
                }
                if (thoang < mep + can + 1.25) continue;                // cả cửa lấy gió, mũi tên gió vào
                for (double dai = mep + can + 0.3; dai <= Math.Min(thoang - 0.95, mep + can + 10); dai += 0.5) // ngắn nhất mà cách cửa xả khói đủ xa; không chỗ nào đủ thì xa nhất
                {
                    double[] q = { cx + ux * dai, cy + uy * dai }; double xa = TimChoTa.GanMep(q[0], q[1], cuaXa, k.Rong / 2000.0), g = xa < xa5 ? xa : 1000 - dai + 0.01 * thoang;
                    if (g > tot) { tot = g; h = q; dau = i; }
                }
            }
            if (h == null) { r["quat"] = "chưa vẽ"; luuY.Add(k.Ten() + ": quanh trục ở " + v.Cho(v.Neo) + ", " + TangTa.Goi(t.Ten) + " không có chỗ trên sân mái, trong đường bao, dài " + SoVn.VietGon(can + 1.25, 1) + " m cho quạt " + SoVn.Viet(k.QQuat, 0) + " m³/h: CHƯA VẼ quạt."); return; }
            TuyenHk ty = new TuyenHk(); double hg = dau < 2 ? (b[2] - b[0]) / 2 : (b[3] - b[1]) / 2, l0 = Math.Sqrt((h[0] - cx) * (h[0] - cx) + (h[1] - cy) * (h[1] - cy)), e0 = hg / l0;
            ty.Nut.Add(new NutHk { X = h[0], Y = h[1], Rong = k.Rong, Cao = k.Cao }); ty.Nut.Add(new NutHk { X = cx + (h[0] - cx) * e0, Y = cy + (h[1] - cy) * e0, Cha = 0, Rong = k.Rong, Cao = k.Cao, Q = k.QQuat });
            List<ThamSo> ts = ThamSoHk.TaoMacDinh(); TT_HkDatO(Hk.Tim(ts, "HK_NVAN"), "0", NguonSo.Nhap); List<string> y0 = new List<string>(); double[] khung = null;
            foreach (KhoiHk x in PhuKienHk.Dung(ty, ts, null, y0, 0, true))
            {
                foreach (List<double[]> n in x.Net)
                {
                    TT_TaNet(v, x.Lop == Hk.LOP_NHAN ? TT_TA_NHAN : TT_TA_MIENG, false, n);
                    if (x.Lop == Hk.LOP_NHAN) khung = TimChoTa.Hop(n);
                }
                if (x.VaiTro != "" && x.VaiTro != "HK_QUAT") TT_TaKhoi(v, x, TT_TA_ONG, new double[][] { new double[] { x.X, x.Y }, new double[] { x.X + 0.1, x.Y } });
            }
            double cs = (h[0] - cx) / l0, sn = (h[1] - cy) / l0; KheTa gio = new KheTa { X = h[0], Y = h[1], Nx = cs, Ny = sn };
            foreach (int p in new int[] { -1, 1 }) TT_TaMuiTen(v, gio, 0.95, 0.2, p * k.Rong / 4000.0, TT_TA_MIENG);
            khung = khung ?? TimChoTa.Hop(new List<double[]> { h, new double[] { cx, cy } }); TT_TaGiu(v, new double[] { khung[0], khung[1] }, new double[] { khung[2], khung[3] }, gio.Ra(0.95, rg), gio.Ra(0.95, -rg), gio.Ra(hg - l0, rg), gio.Ra(hg - l0, -rg));
            TT_TaNhan(v, khung, new List<string> { "QUẠT TĂNG ÁP", k.Ten().ToUpper(new CultureInfo("vi-VN")), SoVn.Viet(k.QQuat, 0) + " m³/h", SoVn.Viet(k.HChon, 0) + " Pa" }, true, true);
            double[] lg = { h[0] - 0.05, h[1] - 0.05, h[0] + 0.05, h[1] + 0.05 }; TT_TaNhan(v, lg, new List<string> { "LẤY GIÓ: LOUVER + LƯỚI CÔN TRÙNG" }, true, false);
            r["quat"] = TangTa.Goi(t.Ten); r["quat_tai"] = v.Cho(h);
            if (v.Duoi != null) luuY.Add(k.Ten() + ": " + TangTa.Goi(t.Ten) + " không vẽ tường bao, máy lấy đường bao tầng dưới để đặt quạt ở " + v.Cho(h) + ": soát chỗ đó là sàn mái chịu lực, không phải mái tôn.");
            if (cuaXa.Count > 0)
            {
                double x = TimChoTa.GanMep(gio.X, gio.Y, cuaXa, k.Rong / 2000.0); TT_TaGhiDo(dsDo, k, "cửa lấy gió cách cửa xả khói", x, xa5, v.Cho(h), "D.9 d, D.13 c");
                if (x < xa5) luuY.Add(k.Ten() + ": cửa lấy gió ở " + v.Cho(h) + " chỉ cách cửa xả khói " + SoVn.Viet(x, 2) + " m, D.13 c đòi " + xa5 + " m: dời cửa xả khói hoặc kéo ống lấy gió ra xa.");
            }
            else luuY.Add(k.Ten() + ": " + TangTa.Goi(t.Ten) + " chưa vẽ cửa xả khói nên chưa đo được khoảng " + xa5 + " m tới cửa lấy gió ở " + v.Cho(h) + " (D.13 c).");
        }
    }
}
