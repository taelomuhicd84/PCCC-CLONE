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
        /// Bốn phía đều gặp tường, lan can: nằm trong đường bao mái. shortcut: mái hình chữ U thì sân giữa hai cánh cũng tính là trong.
        static bool TT_TaTrongBao(TT_VeTa v, double x, double y)
        {
            Point2d p = new Point2d((x + v.Mb.GocX) / v.M, (y + v.Mb.GocY) / v.M); double xa = 200 / v.M;
            foreach (Vector2d h in new Vector2d[] { new Vector2d(xa, 1e-3 * xa), new Vector2d(-xa, 1e-3 * xa), new Vector2d(1e-3 * xa, xa), new Vector2d(1e-3 * xa, -xa) }) if (!v.Can.Exists(k => TT_TaCatNhau(p, p + h, k[0], k[1]))) return false;
            return true;
        }

        /// Quạt nằm ngang cạnh trục ở tầng đặt quạt, đầu lấy gió có louver. Hình quạt: PhuKienHk.Dung của phép tính 13.
        static void TT_TaVeQuat(KqTa k, TT_VeTa v, double[] b, List<TT_HutTa> hut, List<TT_TangTa> ds, Dictionary<string, object> r, List<string> luuY, List<object> dsDo)
        {
            TT_TangTa t = v.T; double cx = (b[0] + b[2]) / 2, cy = (b[1] + b[3]) / 2, xa5 = HangSo.So(PhienTangAp.DU_LIEU, "cach_xa");
            v.He = k.Ten(); v.Neo = new double[] { cx, cy };
            List<double[]> cuaXa = new List<double[]>();                // miệng xả ở tầng này; trục hút khói đi thẳng lên mái thì cửa xả ở ngay trên trục
            foreach (TT_HutTa x in hut)
                foreach (double[] p in x.Quat)
                {
                    TT_TangTa s = ds.Find(y => TT_HkTrong(y.Mb.H, new Point2d(p[0] / v.M, p[1] / v.M)));
                    if (s != null && (s == t || !x.OTuong)) cuaXa.Add(new double[] { p[0] - s.Mb.GocX + s.Dx - t.Dx, p[1] - s.Mb.GocY + s.Dy - t.Dy });
                }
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
                double dai = mep + can + 0.3; double[] q = { cx + ux * dai, cy + uy * dai }; double g = Math.Min(50, cuaXa.Select(p => Math.Sqrt((p[0] - q[0]) * (p[0] - q[0]) + (p[1] - q[1]) * (p[1] - q[1]))).DefaultIfEmpty(50).Min()) + 0.01 * thoang;
                if (g > tot) { tot = g; h = q; dau = i; }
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
            khung = khung ?? TimChoTa.Hop(new List<double[]> { h, new double[] { cx, cy } }); TT_TaGiu(v, new double[] { khung[0], khung[1] }, new double[] { khung[2], khung[3] }, gio.Ra(0.95, rg), gio.Ra(0.95, -rg));
            TT_TaNhan(v, khung, new List<string> { "QUẠT TĂNG ÁP", k.Ten().ToUpper(new CultureInfo("vi-VN")), SoVn.Viet(k.QQuat, 0) + " m³/h", SoVn.Viet(k.HChon, 0) + " Pa" }, true, true);
            double[] lg = { h[0] - 0.05, h[1] - 0.05, h[0] + 0.05, h[1] + 0.05 }; TT_TaNhan(v, lg, new List<string> { "LẤY GIÓ: LOUVER + LƯỚI CÔN TRÙNG" }, true, false);
            r["quat"] = TangTa.Goi(t.Ten); r["quat_tai"] = v.Cho(h);
            if (cuaXa.Count > 0)
            {
                double x = TimChoTa.Gan(gio, cuaXa); TT_TaGhiDo(dsDo, k, "cửa lấy gió cách cửa xả khói", x, xa5, v.Cho(h), "D.9 d, D.13 c");
                if (x < xa5) luuY.Add(k.Ten() + ": cửa lấy gió ở " + v.Cho(h) + " chỉ cách cửa xả khói " + SoVn.Viet(x, 2) + " m, D.13 c đòi " + xa5 + " m: dời cửa xả khói hoặc kéo ống lấy gió ra xa.");
            }
            else luuY.Add(k.Ten() + ": " + TangTa.Goi(t.Ten) + " chưa vẽ cửa xả khói nên chưa đo được khoảng " + xa5 + " m tới cửa lấy gió ở " + v.Cho(h) + " (D.13 c).");
        }
    }
}
