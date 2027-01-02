// Phần vẽ của thao tác spec "so_do" he:"gio" (đọc khai báo, lấy số: SoDoGio.cs). Kích thước viết theo mm trên giấy, gốc (0, 0) = đầu trái vạch sàn thấp nhất.
// Trái sang phải: tên tầng, tường ngoài, các cột hệ, tường ngoài, ống xả lên khỏi mặt đất của quạt tầng hầm, cáp, tủ điều khiển quạt.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.TangAp;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string GIO_NHA = GIO + "NHA";                             // tường ngoài, cốt đất
        const double GIO_NGOAI = 20, GIO_HAM = 43, GIO_ONGXA = 6;       // chỗ cho louver ở tường ngoài; chỗ cho quạt hầm bên trục; khoảng hai ống đứng ngoài nhà

        static HinhGio GioVe(List<HeGio> he, List<string> tang, List<double?> cot, string mai)
        {
            HinhGio v = new HinhGio(); int n = tang.Count, dat = tang.FindIndex(t => !GioHam(t)); string loi; double yMai = n * GIO_H; if (dat < 0) dat = n; double thuTu = TangTa.ThuTu(TangTa.Doc(tang[0], out loi)[0]); bool coDat = dat > 0 || thuTu <= 1 || thuTu >= 500; // dat: hàng có mặt đất; hàng thấp nhất là tầng 4 thì không vẽ cốt đất
            v.Lop(GIO_HUT, 1, 35, false); v.Lop(GIO_CAP, 5, 35, false); v.Lop(GIO_MIENG, 30, 18, false); v.Lop(GIO_CHU, 7, 18, false); v.Lop(GIO_SAN, 8, 13, false); v.Lop(GIO_QUAT, 3, 25, false); v.Lop(GIO_VUNG, 8, 13, true);
            v.Lop(GIO_CAPQ, 30, 18, true); v.Lop(GIO_CAPT, 6, 18, true); v.Lop(GIO_NHA, 7, 35, false);

            // --- chia cột: các hệ hút cùng loại vùng, khác tầng chung một lòng hành lang, hệ bù vào cột hệ hút của nó; quạt đặt tại tầng ra sát tường ngoài: quạt cấp bên trái, quạt hút bên phải ---
            List<List<HeGio>> nhom = new List<List<HeGio>>();
            foreach (HeGio h in he.OrderBy(x => x.Hut ? 0 : 1))
            {
                h.Ham = h.Dat < dat && h.Dat < n; h.YQuat = h.Dat * GIO_H + (h.Dat < n ? GIO_YQUAT : GIO_YMAI); h.Vach = h.Dat == n || h.Ham ? 0 : h.Hut && !h.CoTruc ? 29 : 41;
                List<HeGio> co = !h.HanhLang ? null : nhom.Find(a => a[0].HanhLang && !a.Exists(b => b.Hut == h.Hut && b.Tang.Keys.Any(h.Tang.ContainsKey)) && (h.Hut ? a[0].Vung == h.Vung : a.Exists(b => h.BuCho(b))));
                if (co == null) nhom.Add(new List<HeGio> { h }); else co.Add(h);
            }
            nhom = nhom.OrderBy(a => a.Exists(h => h.Hut && h.Dat < n) ? 2 : a.Exists(h => h.CoQuat && h.Dat < n) ? 0 : 1).ToList();
            List<HeGio> dauT = nhom[0], cuoiP = nhom[nhom.Count - 1], hamCap = he.Where(h => h.Ham && !h.Hut).OrderByDescending(h => h.Dat).ThenBy(h => h.X).ToList();
            double xT = tang.Concat(new string[] { mai }).Max(t => HinhPhang.RongChu(t, GIO_TEN)) + 10 + (hamCap.Count > 0 ? GIO_ONGXA * hamCap.Count + 17 : 0) + (dauT.Exists(h => !h.Hut && h.Vach > 0) ? GIO_NGOAI : 0);
            double duoi = xT + 1, tren = xT + 1;                       // mép phải đã dùng dưới mái, trên mái
            foreach (List<HeGio> a in nhom)
            {
                HeGio h = a[0]; double trai = duoi, xTang = double.NaN; List<HeGio> nh = a;
                Func<HeGio, double> cho = b => b.Dat == n ? Math.Max(duoi + 4, tren + 38) : nh == dauT ? xT + (b.Ham ? GIO_HAM : b.Vach) : duoi + (b.Ham ? GIO_HAM : b.Vach + GIO_NGOAI); // trục cấp: quạt nằm bên trái trục
                if (h.TrenMai) { h.X = tren + 36; tren = h.X + 10; duoi = Math.Max(duoi, h.X + 6); continue; }
                if (!h.HanhLang)
                {
                    h.X = cho(h); duoi = h.X + GIO_TUONG + GIO_BUONG + (h.Tang.Values.Any(t => t.Xa != "") ? 8 : 2); tren = Math.Max(tren, h.X + 22); GioBuong(v, h); continue;
                }
                double giua = duoi + 4;
                foreach (HeGio b in a.Where(x => x.Loai == "bu").OrderBy(x => x.Thap))
                {
                    bool rieng = b.CoTruc || b.Dat == n; b.X = rieng || double.IsNaN(xTang) ? cho(b) : xTang; if (!rieng) xTang = b.X; // mỗi tầng một quạt thì thẳng hàng nhau
                    giua = duoi = b.X; tren = Math.Max(tren, b.X + 22);
                }
                double x1 = giua + a.SelectMany(x => x.Tang.Values.Select(t => x.Hut ? 56 + GIO_BUOC * (t.SoVe - 1) : x.Loai == "bu" ? 50 + GIO_BUOC * (t.SoVe - 1) : 0)).Max(); x1 = Math.Max(x1, giua + 86); duoi = x1;
                foreach (HeGio b in a.Where(x => x.Hut).OrderBy(x => x.CoTruc || x.Dat == n ? 0 : 1).ThenByDescending(x => x.Thap))
                {
                    b.X = x1; GioNhanhHut(v, b, giua); duoi = Math.Max(duoi, b.X + (b.Dat == n ? 4 : b.Ham ? GIO_HAM : b.Vach + (a == cuoiP ? 1 : GIO_NGOAI))); if (b.Dat == n) tren = Math.Max(tren, b.X + GIO_PHAI);
                    if (b.Dat == n) x1 += GIO_PHAI; else if (b.CoTruc) x1 = duoi + 4;
                }
                foreach (HeGio b in a.Where(x => x.Loai != "hut")) GioNhanhBu(v, b, giua);
                if (a.Exists(x => x.Hut && x.Dat == n)) tren += 8;      // cửa lấy gió của cột kế không sát cửa xả khói
                string vung = a.Exists(x => x.Vung == "gara") ? "GARA" : a.Exists(x => x.Vung == "phong") ? "PHÒNG" : "HÀNH LANG", ten = a.Exists(x => x.Hut) ? a.Exists(x => !x.Hut) ? "HÚT KHÓI, BÙ KHÍ " : "HÚT KHÓI " : "BÙ KHÍ ";
                v.Chu((trai + duoi) / 2, -4, 0, ten + vung, 1.9);
            }

            // --- tường ngoài bên phải: ngay chỗ quạt hút xả ngang qua tường, không thì sau cột cuối ---
            double xP = cuoiP.Where(h => h.Hut && h.Vach > 0).Select(h => h.X + h.Vach).DefaultIfEmpty(-1).Max(); bool sat = xP > 0; if (!sat || xP + 1 < duoi || xP < tren) xP = Math.Max(duoi, tren) + (sat ? GIO_NGOAI : 4);
            foreach (HeGio h in he.Where(x => x.CoQuat && !x.TrenMai)) GioTruc(v, h, n);
            foreach (HeGio h in he.Where(x => x.CoQuat || x.Loai == "nap")) GioQuat(v, h, n, xT, xP);
            List<HeGio> hamHut = he.Where(h => h.Ham && h.Hut).OrderByDescending(h => h.Dat).ThenByDescending(h => h.X).ToList(); hamCap = hamCap.OrderByDescending(h => h.Dat).ThenBy(h => h.X).ToList();
            GioRaDat(v, hamHut, cuoiP, 1, xP, dat); GioRaDat(v, hamCap, dauT, -1, xT, dat);
            double xDat = xP + (hamHut.Count > 0 ? GIO_ONGXA * hamHut.Count + 4 : 2);
            foreach (double[] x in new double[][] { new double[] { xT - 0.8, xT }, new double[] { xP, xP + 0.8 } }) foreach (double y in x) v.Net(GIO_NHA, false, false, y, 0, y, yMai);
            v.Chu(xP + 2.9, yMai - GIO_H + 13, 0, "TƯỜNG NGOÀI", GIO_C, Math.PI / 2); if (coDat) v.Chu(xDat, dat * GIO_H + 1.8, -1, "CỐT ĐẤT");
            if (coDat) foreach (double[] x in new double[][] { new double[] { xT - 8.8, xT - 0.8 }, new double[] { xP + 0.8, xDat + 12 } })
            {
                double y = dat * GIO_H; v.Net(GIO_NHA, false, false, x[0], y, x[1], y); for (double c = x[0] + 1.2; c <= x[1]; c += 1.6) v.Net(GIO_NHA, false, false, c, y, c - 1.2, y - 1.2);
            }

            // --- cáp: mỗi quạt một đường riêng về tủ, lồng nhau. Quạt càng thấp, càng gần tủ thì đường đứng càng ở trong ---
            List<HeGio> quat = he.Where(x => x.CoQuat).OrderBy(x => x.Dat).ThenByDescending(x => x.X).ToList(); int m = quat.Count;
            double xc = Math.Max(Math.Max(xP + (sat ? GIO_NGOAI + 8 : 0), xDat + 16), tren) + 10, buoc = m > 1 ? Math.Min(3, 16.0 / (m - 1)) : 0, xt = xc + (m - 1) * buoc / 2; int iMai = 0, iTang = 0;
            for (int i = 0; i < m; i++)
            {
                HeGio h = quat[i]; iTang = i > 0 && quat[i - 1].Dat == h.Dat ? iTang + 1 : 0;
                double x = h.Loai == "mai" ? h.X + 4 : h.Hut ? h.X + 16 : h.X - 17, y0 = h.Loai == "mai" ? yMai + 9 : h.YQuat + 4.5;
                double y = h.Dat < n ? h.Dat * GIO_H + GIO_YCAP + 4.2 * iTang / quat.Count(q => q.Dat == h.Dat) : yMai + 37 + 4.6 * iMai++;
                v.Duong(GIO_CAPQ, 0, x, y0, x, y, xc + i * buoc, y, xc + i * buoc, GIO_TU);
                if (h.Dat == n) v.Chu(xc - 4, y + 1.7, 1, "CÁP CHỐNG CHÁY " + GioTen(h) + (h.Sl > 1 ? " x" + h.Sl : ""));
            }
            double phai = m > 0 ? GioTu(v, xt) : xDat + 12;
            for (int i = 0; i <= n; i++)
            {
                v.Net(GIO_SAN, false, false, 0, i * GIO_H, xP, i * GIO_H); v.Chu(1, i * GIO_H + 3.2, -1, i == n ? mai : tang[i], GIO_TEN);
                if (i < n && cot[i].HasValue) v.Chu(1, i * GIO_H - 2.2, -1, ChuCaoDo(cot[i].Value));
            }
            v.VeDuong(); GioGhiChu(v, he, phai);
            return v;
        }

        static string GioChu(string co, int ei) { return (co ?? "...") + " EI" + ei; }
        static string GioSo(double x) { return x > 0 ? SoVn.Viet(x, 0) : "..."; }
        static string GioLop(HeGio h) { return h.Hut ? GIO_HUT : GIO_CAP; }
        /// Tên hệ viết hoa như nhãn ở mặt bằng.
        static string GioTen(HeGio h) { return h.Ten.ToUpper(new CultureInfo("vi-VN")); }

        static void GioVan(HinhGio v, HeGio h, double x, double y)
        {
            v.Khoi.Add(new KyHieuGio { Ma = "VAN_MFD", X = x + GIO_VAN / 2, Y = y, R = GIO_VAN, C = 99 }); v.Chu(x + GIO_VAN / 2, y - 6.4, 0, "EI" + h.EiVan);
        }

        /// Đầu ống ngoài trời có lưới chắn côn trùng; (x, y): cuối ống, d: phía ra ngoài.
        static void GioDauOng(HinhGio v, string lop, bool hut, double x, double y, double d)
        {
            v.Net(lop, true, false, x, y, x + d * 4, y + 2.4, x + d * 4, y - 2.4); v.Chu(x + d * 3, y + 4.2, 0, "c/w I.S");
            double xg = x + d * (hut ? 5.5 : 11.5); v.Gay(xg, y + 1.7, hut ? d : -d, 0, 6); v.Gay(xg, y - 1.7, hut ? d : -d, 0, 6);
        }

        /// Quạt tầng hầm: ống qua tường ngoài rồi lên trên cốt đất. Hệ sát tường đi thẳng; hệ bên trong luồn dưới các cột kia. d = 1: xả, bên phải; -1: lấy gió, bên trái.
        static void GioRaDat(HinhGio v, List<HeGio> ds, List<HeGio> sat, double d, double xw, int dat)
        {
            for (int k = 0; k < ds.Count; k++)
            {
                HeGio h = ds[k]; string lop = GioLop(h); double xr = xw + d * (GIO_ONGXA * k + 7), yr = dat * GIO_H + 12 + 8 * (ds.Count - 1 - k), yn = 3.2 * (ds.Count - k) / ds.Count; // tầng sâu hơn thì ống đứng xa nhà hơn: không cắt nhau
                if (sat.Contains(h) && !ds.Exists(x => x.Dat == h.Dat && (x.X - h.X) * d > 0)) v.Duong(lop, 0.35, h.X + d * 21, h.YQuat, xr, h.YQuat, xr, yr, xr + d * 3, yr);
                else v.Duong(lop, 0.35, h.X + d * 21, h.YQuat, h.X + d * 41, h.YQuat, h.X + d * 41, h.Dat * GIO_H + yn, xr, h.Dat * GIO_H + yn, xr, yr, xr + d * 3, yr);
                GioDauOng(v, lop, h.Hut, xr + d * 3, yr, d); v.Ten(lop, xr, dat * GIO_H + 6 + 1.5 * d, 0, d);
                v.Chu(xr + d * 2.9, dat * GIO_H - 7.5, 0, h.Ong ?? h.Tang[h.Thap].Nhanh ?? "...", GIO_C, Math.PI / 2);
            }
        }

        /// Miệng hút nhìn ngang, treo dưới ống ở cao y: hộp dẹt có lá, hai mũi tên gãy chỉ chiều gió.
        static void GioMiengHut(HinhGio v, double x, double y)
        {
            double a = y - 2.4, b = a - 1.6; v.Duong(GIO_HUT, 0.35, x, y, x, a); v.Hop(GIO_MIENG, x - 3.5, b, x + 3.5, a);
            for (int i = -2; i <= 2; i++) v.Net(GIO_MIENG, false, false, x + i * 1.3 - 0.4, b + 0.2, x + i * 1.3 + 0.4, a - 0.2);
            foreach (double d in new double[] { -1.7, 1.7 }) v.Gay(x + d, b - 4.8, 0, 1, 4.4);
        }

        static void GioNhanhHut(HinhGio v, HeGio h, double giua)
        {
            foreach (KeyValuePair<int, TangGio> t in h.Tang)
            {
                double y = h.YNhanh(t.Key), xv = h.X - 3 - GIO_VAN; int so = t.Value.SoVe; double x0 = giua + (so == 1 ? 42 : 26);
                v.Duong(GIO_HUT, 0.35, x0, y, h.Van ? xv : h.XNoi(t.Key), y);
                for (int i = 0; i < so; i++)
                {
                    double x = x0 + i * GIO_BUOC, xc = x + (i < so - 1 ? GIO_BUOC / 2 : 9);
                    GioMiengHut(v, x, y); v.Chu(x, y - 11.4, 0, "SEAG " + (t.Value.MiengThu(i) ?? "...") + " + OBD"); v.Chu(xc, y + 1.9, 0, GioChu(t.Value.Khuc(i), h.EiNhanh)); v.Ten(GIO_HUT, xc + 2, y, 1, 0);
                }
                if (t.Value.So > so) v.Chu(x0 + GIO_BUOC / 2, y - 3, 0, "(" + t.Value.So + " MIỆNG)");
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
                    double xl = giua + 10; v.Net(GIO_SAN, false, false, xl, y0, xl, y0 + 4); v.Net(GIO_SAN, false, false, xl, y0 + 12, xl, y0 + GIO_H);
                    v.Khoi.Add(new KyHieuGio { Ma = "LOUVER", Lop = GIO_MIENG, X = xl, Y = y0 + 8, R = 99, C = 8, Giua = true });
                    v.Gay(xl - 12, y0 + 9.7, 1, 0, 5.5); v.Gay(xl - 12, y0 + 6.3, 1, 0, 5.5);
                    v.Chu(xl + 8, y0 + 9.4, -1, "LAM BÙ KHÍ TỰ NHIÊN"); v.Chu(xl + 8, y0 + 6.4, -1, (t.Value.So > 1 ? t.Value.So + " x " : "") + (t.Value.Mieng ?? (h.Dt > 0 ? "A ≥ " + SoVn.VietGon(Math.Ceiling(h.Dt * 100 - 1e-9) / 100, 2) + " m²" : "...")));
                    continue;
                }
                int so = t.Value.SoVe; double x0 = giua + (so == 1 ? 47 : 32), xv = h.X + 3;
                if (h.Van) { if (t.Key != h.Xa) v.Duong(GIO_CAP, 0.35, h.X, y, xv, y); GioVan(v, h, xv, y); }
                v.Duong(GIO_CAP, 0.35, h.Van ? xv + GIO_VAN : h.XNoi(t.Key), y, x0 + (so - 1) * GIO_BUOC, y); v.Chu(giua + 22.5, y + 1.9, 0, GioChu(t.Value.Nhanh, h.EiNhanh)); v.Ten(GIO_CAP, giua + 26, y, 1, 0);
                for (int i = 0; i < so; i++)
                {
                    double x = x0 + i * GIO_BUOC; v.Duong(GIO_CAP, 0.35, x, y, x, y - 2); v.Khoi.Add(new KyHieuGio { Ma = "MIENG_BU", Lop = GIO_MIENG, X = x, Y = y - 5.5, R = 99, C = 7, Giua = true });
                    v.Chu(x + 6, y - 5.4, -1, "SAG " + (t.Value.Mieng ?? "...")); v.Chu(x + 6, y - 8.2, -1, "+ OBD");
                }
                if (t.Value.So > so) v.Chu(x0 + GIO_BUOC / 2, y + 1.9, 0, "(" + t.Value.So + " MIỆNG)");
            }
        }

        /// Khoang đệm, buồng thang, giếng thang: hai vạch đứng; miệng trên vách phía trục, van xả áp trên vách kia, mức áp dư ghi trong lòng buồng (D.11).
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
                v.Gay(xw + 1.6, y + 1.7, 1, 0, 6); v.Gay(xw + 1.6, y - 1.7, 1, 0, 6);
                v.Chu(xw + 2, y - 6, -1, (t.So > 1 ? t.So + " x " : "") + "SAG " + (t.Mieng ?? "...")); v.Chu(xw + 2, y - 8.8, -1, "+ OBD");
            }
            string ap = HangSo.So(PhienTangAp.DU_LIEU, "dp_min") + "Pa~" + HangSo.So(PhienTangAp.DU_LIEU, "dp_max") + "Pa";
            foreach (KeyValuePair<int, TangGio> t in h.Tang)
            {
                v.Chu(xw + GIO_BUONG / 2, t.Key * GIO_H + 7.2, 0, ap); if (t.Value.Xa == "" || h.Loai == "gieng" && t.Key != h.HangXa) continue; // giếng thang: thổi một đầu, xả đầu kia (đề xuất)
                double y = t.Key * GIO_H + (h.Loai == "gieng" ? 14 : 33); v.Khoi.Add(new KyHieuGio { Ma = "VAN_XA_AP", Lop = GIO_MIENG, X = xw2, Y = y, R = 10, C = 8, Giua = true });
                v.Chu(xw2 - 5.6, y + 1.5, 1, "VAN XẢ ÁP"); v.Chu(xw2 - 5.6, y - 1.5, 1, t.Value.Xa);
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
                double c = new double[] { h.Hut ? 16 : 31, 16, 11 }.Select(k => i * GIO_H + k).FirstOrDefault(k => k - 9 >= y1 && k + 9 <= y2 && Math.Abs(k - yq) > 10); if (c == 0) continue; // không đè ống ra quạt
                v.Chu(h.X + d * 2.9, c, 0, GioChu(h.Ong, h.EiOng), GIO_C, Math.PI / 2); nhan++; double len = c < yq ? d : -d; v.Ten(GioLop(h), h.X, c + 1.5 * len, 0, len); // khí hút về phía quạt, khí cấp từ quạt đi ra
            }
            // trục chỉ thò lên mái: viết phía ngoài khúc rẽ, trục của một tầng thì không ghi EI (ống trên mái)
            if (nhan == 0) v.Chu(h.X - d * 2.9, h.Dat == n ? n * GIO_H + 9.5 : (y1 + y2) / 2, 0, h.SoTang > 1 ? GioChu(h.Ong, h.EiOng) : h.Ong ?? "...", GIO_C, Math.PI / 2);
        }

        /// Quạt nhìn ngang trong khung, bảng tên – lưu lượng – cột áp. Quạt hút bên phải trục, quạt cấp bên trái; quạt đặt tại tầng nổi thì thổi qua louver ở tường ngoài.
        static void GioQuat(HinhGio v, HeGio h, int n, double xT, double xP)
        {
            double x = h.X, y = h.YQuat, yMai = n * GIO_H; string lop = GioLop(h); bool taiTang = h.Dat < n;
            double bx = !taiTang ? h.Hut ? x - 22 : x - 14 : !h.Hut ? x - 38 : h.CoTruc || h.Ham ? x + 4 : x - 10, by = taiTang ? y - 7 : y + 21;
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
                v.Hop(GIO_QUAT, xk - 7.5, y - 4.5, xk + 7.5, y + 4.5); v.Khoi.Add(new KyHieuGio { Ma = h.Hut ? "QUAT_HUT_KHOI" : h.Loai == "bu" ? "QUAT_BU_KHI" : "QUAT_TANG_AP", X = xk, Y = y, R = 13.6, C = 8, Giua = true });
                if (h.Sl > 1) v.Chu(xk - d * 0.5, y - 6.4, 0, "x" + h.Sl, 2.5);
                if (!taiTang)
                {
                    foreach (double c in new double[] { -5, 5 }) v.Net(GIO_QUAT, false, false, xk + c, y - 4.5, xk + c, yMai);
                    v.Duong(lop, 0.35, x + d * 21, y, x + d * 25, y); GioDauOng(v, lop, h.Hut, x + d * 25, y, d);
                }
                else if (!h.Ham)
                {
                    double xw = x + d * h.Vach, y0 = h.Dat * GIO_H; if (Math.Abs(xw - xT) > 0.01 && Math.Abs(xw - xP) > 0.01) foreach (double c in new double[] { 0, d * 0.8 }) v.Net(GIO_NHA, false, false, xw + c, y0, xw + c, y0 + GIO_H);
                    v.Duong(lop, 0.35, x + d * 21, y, xw - d * 1.5, y); v.Khoi.Add(new KyHieuGio { Ma = "LOUVER", Lop = GIO_MIENG, X = xw, Y = y, R = 99, C = 8, Giua = true });
                    foreach (double c in new double[] { -1.7, 1.7 }) v.Gay(xw + d * (h.Hut ? 6 : 12), y + c, 1, 0, 6);
                    v.Chu(xw + d * 1.8, y + 7.8, h.Hut ? -1 : 1, "LOUVER +"); v.Chu(xw + d * 1.8, y + 5.2, h.Hut ? -1 : 1, "LƯỚI CÔN TRÙNG");
                }
            }
            List<string[]> dong = new List<string[]> { new string[] { (h.Loai == "nap" ? "NẮP THOÁT KHÓI " : h.Hut || h.Loai == "mai" ? "QUẠT HÚT KHÓI " : h.Loai == "bu" ? "QUẠT BÙ KHÍ " : "QUẠT TĂNG ÁP ") + (h.Loai == "bu" ? Regex.Replace(GioTen(h), "^BÙ KHÍ +", "") : GioTen(h)) } };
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

        /// Tủ điều khiển quạt nhìn mặt trước (biển tên, đồng hồ, đèn báo, nút, tay nắm) và bốn đường vào tủ. Trả mép phải.
        static double GioTu(HinhGio v, double xt)
        {
            double x0 = xt - 11, x1 = xt + 11, xp = x1, xChu = xp + 22, phai = xChu;
            v.Hop(GIO_QUAT, x0, 4, x1, GIO_TU); v.Hop(GIO_QUAT, x0 + 1, 5, x1 - 1, GIO_TU - 1); v.Hop(GIO_QUAT, xt - 5, 30, xt + 5, 32);
            foreach (double x in new double[] { xt - 5, xt + 5 }) { v.Hop(GIO_QUAT, x - 2, 24.5, x + 2, 28.5); v.Net(GIO_QUAT, false, false, x - 1, 25.5, x + 1, 27.5); } // vôn kế, ampe kế
            Action<double, double, double, bool> tron = (x, y, r, to) => v.Net(GIO_QUAT, true, to, Enumerable.Range(0, 24).Select(k => k % 2 == 0 ? x + r * Math.Cos(k / 2 * Math.PI / 6) : y + r * Math.Sin(k / 2 * Math.PI / 6)).ToArray());
            foreach (double x in new double[] { xt - 5, xt, xt + 5 }) { tron(x, 21.8, 0.9, false); tron(x, 18.6, 0.9, true); }
            v.Hop(GIO_QUAT, x1 - 2.4, 9, x1 - 1.6, 14); v.Khoi.Add(new KyHieuGio { Ma = "TU_QUAT", X = xt, Y = 11, R = 15, C = 11, Giua = true }); v.Chu(xt, 2, 0, "TỦ ĐIỀU KHIỂN QUẠT");
            string[] chu = { "TÍN HIỆU TỪ TỦ TRUNG TÂM BÁO CHÁY", "NGUỒN ĐIỆN LƯỚI", "NGUỒN ĐIỆN MÁY PHÁT", "NÚT ĐIỀU KHIỂN BẰNG TAY TẠI PHÒNG TRỰC" }, ma = { "BC_TT", null, null, "NUT_KHOI" };
            for (int i = 0; i < 4; i++)
            {
                double y = new double[] { 29, 21.5, 16.5, 9 }[i]; string lop = ma[i] == null ? GIO_CAPQ : GIO_CAPT; v.Duong(lop, 0, xp, y, ma[i] == null ? xp + 20 : xp + 10, y); v.Chu(xChu, y, -1, chu[i]); phai = Math.Max(phai, xChu + HinhPhang.RongChu(chu[i], GIO_C));
                v.Ten(lop, xp, y, -1, 0, 2); if (ma[i] != null) v.Khoi.Add(new KyHieuGio { Ma = ma[i], X = xp + 15, Y = y, R = 9.5, C = 7.5, Giua = true });
            }
            return phai;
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
            if (bu) d.Add("Miệng bù khí thấp hơn miệng hút ít nhất " + SoVn.VietGon(BtSo("gio_cach_bu"), 1) + " m (" + QC + "D.13 f)" + (he.Exists(h => h.Loai == "lam") ? "; vận tốc gió qua lam có người thoát nạn qua không quá " + SoVn.VietGon(BtSo("gio_v_lam"), 1) + " m/s (D.14.5 a)." : "."));
            if (he.Exists(h => h.Hut || h.Loai == "mai") && he.Exists(h => h.CoQuat && !h.Hut && !h.TrenMai)) d.Add("Cửa lấy gió cách cửa xả khói ít nhất " + SoVn.VietGon(BtSo("gio_cach_xa"), 1) + " m (" + QC + "D.13 c).");
            if (ta) d.Add("Áp suất dư trong buồng thang, khoang đệm, giếng thang máy từ " + so("dp_min") + " Pa đến " + so("dp_max") + " Pa (" + QC + "D.11)." + (v.Khoi.Exists(k => k.Ma == "VAN_XA_AP") ? " Van xả áp (PRD) mở khi áp suất dư vượt mức trên." : ""));
            d.Add((hut ? "SEAG: miệng hút khói. " : "") + (cap ? "SAG: miệng cấp gió. " : "") + "OBD: cánh chỉnh lưu lượng. MFD: van ngăn cháy thường đóng có động cơ. c/w I.S: kèm lưới chắn côn trùng." + (v.Khoi.Exists(k => k.Ma == "LOUVER") ? " LV: louver, lam gió." : ""));
            double y = -23; v.Chu(3, y, -1, "GHI CHÚ:", 2.5); double w = 0;
            for (int i = 0; i < d.Count; i++) { string s = (i + 1) + ". " + d[i]; v.Chu(3, y -= 3.8, -1, s, 1.9); w = Math.Max(w, HinhPhang.RongChu(s, 1.9)); }
            v.Hop(GIO_CHU, 0, y - 3, w + 6, -20);
        }
    }
}
