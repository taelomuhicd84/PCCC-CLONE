// Thu13_Mai.cs — phép tính 13, quạt hút khói gắn mái: chọn kiểu, rải quạt, chỗ nhãn, tủ và cáp. Số mong đợi: tính tay.
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;

public class Thu13_Mai
{
    public static void Chay(ThuKiem k) { Kieu(k); Rai(k); Nhan(k); Day(k); }

    static List<double[]> Hcn(double x, double y, double rong, double cao) { return new List<double[]> { new double[] { x, y }, new double[] { x + rong, y }, new double[] { x + rong, y + cao }, new double[] { x, y + cao } }; }
    static VungHk Vung(double x, double y, double rong, double cao) { return new VungHk { Bien = Hcn(x, y, rong, cao), A = rong * cao }; }
    static List<double[]> Cot(double x0, double y0, double bx, double by, int nx, int ny) { return Enumerable.Range(0, nx).SelectMany(i => Enumerable.Range(0, ny).Select(j => new double[] { x0 + i * bx, y0 + j * by })).ToList(); }
    static readonly List<double[]> KHONG = new List<double[]>();

    static string Kieu(string ten, int kieu, int nha, int tang, int tren)
    {
        List<ThamSo> ct = ThamSoHk.TaoCongTrinh();
        foreach (KeyValuePair<string, int> o in new Dictionary<string, int> { { "HK_KIEU", kieu }, { "HK_NHA", nha } }) { ThamSo t = Hk.Tim(ct, o.Key); t.GiaTri = t.LuaChon[o.Value]; }
        VungHk v = Vung(0, 0, 50, 40); v.Ts = ThamSoHk.TaoVung(ten, v.A);
        string cau; bool mai = QuatMaiHk.LaMai(new VungTd { V = v, Ten = ten, Tang = tang }, ct, tren, out cau);
        return (mai ? "mái" : "ống") + (cau == "" ? "" : ", nhắc");
    }

    static void Kieu(ThuKiem k)
    {
        k.Chu("HK-MAI tự chọn: kho nhà 1 tầng; tầng 2 trong 2; tầng 1 trong 2; chưa biết số tầng", string.Join(" | ", Kieu("KHO 1", 0, 4, 1, 1), Kieu("KHO 1", 0, 4, 2, 2), Kieu("KHO 1", 0, 4, 1, 2), Kieu("KHO 1", 0, 4, 1, 0)), "mái | mái | ống | ống, nhắc");
        k.Chu("  phòng không phải kho; phòng không tên ở nhà sản xuất, ở nhà công cộng", string.Join(" | ", Kieu("HỘI TRƯỜNG", 0, 4, 1, 1), Kieu("Vùng 1", 0, 4, 1, 1), Kieu("Vùng 1", 0, 0, 1, 1)), "ống | mái | ống");
        k.Chu("HK-MAI chọn ống; chọn mái; chọn mái chưa biết số tầng; chọn mái mà còn tầng trên", string.Join(" | ", Kieu("KHO 1", 1, 4, 1, 1), Kieu("HỘI TRƯỜNG", 2, 0, 1, 1), Kieu("KHO 1", 2, 4, 1, 0), Kieu("KHO 1", 2, 4, 1, 2)), "ống | mái | mái, nhắc | ống, nhắc");
    }

    static string Viet(List<double[]> d) { return string.Join(" ", d.Select(p => SoVn.VietGon(p[0], 2) + ";" + SoVn.VietGon(p[1], 2))); }

    static void Rai(ThuKiem k)
    {
        string loi; double r = QuatMaiHk.BanKinh();
        k.Dung("HK-MAI bán kính phủ của 1.000 m² là 17,84 m", Math.Abs(r - 17.84) < 0.005, r.ToString());
        // 2.556 m², Q 126.346: 3 quạt đủ diện tích, 4 đủ lưu lượng, vòng phủ kín cần 6 (4 = 2x2: nửa chéo ô 25,2 m; 5 = 5x1: 19,4 m)
        List<double[]> cot = Cot(8, 0, 9, 9, 15, 9);
        VungHk v = Vung(0, 0, 71, 36);
        List<double[]> d = QuatMaiHk.Rai(v, 126346, cot, KHONG, KHONG, out loi);
        k.Dung("HK-MAI xưởng 2.556 m², cột 9 m: 6 quạt, 3 x 2", d.Count == 6 && loi == "" && d.Select(p => Math.Round(p[0], 2)).Distinct().Count() == 3, Viet(d) + loi);
        k.Dung("  các vòng phủ kín vùng", QuatMaiHk.Phu(d, v.Bien, 99) <= r + 1e-6, QuatMaiHk.Phu(d, v.Bien, 99).ToString());
        k.Dung("  không quạt nào trên trục cột, cách tường từ 2 m", d.TrueForAll(p => cot.TrueForAll(c => Math.Abs(c[0] - p[0]) > 1.9 && Math.Abs(c[1] - p[1]) > 1.9) && PhanLoaiHk.ToiRanh(v, p) >= 2), Viet(d));
        k.Dung("  Q một quạt làm tròn lên 500: 126.346 / 6 = 21.058 ⇒ 21.500", QuatMaiHk.QMotQuat(126346, 6) == 21500);
        k.Dung("HK-MAI phủ kín thử ngược: bỏ một quạt là hở", QuatMaiHk.Phu(d.Skip(1).ToList(), v.Bien, 99) > r);
        d = QuatMaiHk.Rai(Vung(0, 0, 24, 24), 90000, Cot(0, 0, 8, 8, 4, 4), KHONG, KHONG, out loi);
        k.Dung("HK-MAI 576 m² nhưng 90.000 m³/h: 3 quạt vì mỗi quạt tới 33.000", d.Count == 3, Viet(d));
        d = QuatMaiHk.Rai(Vung(0, 0, 24, 24), 20000, Cot(0, 0, 8, 8, 4, 4), KHONG, KHONG, out loi);
        k.Chu("HK-MAI 576 m², 20.000 m³/h: một quạt giữa ô cột giữa", Viet(d), "12;12");
        // Phòng 20 x 20, nhịp 5 m: một quạt ở (7,5; 7,5), từ đó tới góc xa 17,7 m; dời sang ô giữa khác vẫn phủ kín
        d = QuatMaiHk.Rai(Vung(0, 0, 20, 20), 20000, Cot(0, 0, 5, 5, 5, 5), KHONG, KHONG, out loi);
        k.Chu("HK-MAI phòng 20 x 20, nhịp 5 m", Viet(d), "7,5;7,5");
        d = QuatMaiHk.Rai(Vung(0, 0, 20, 20), 20000, Cot(0, 0, 5, 5, 5, 5), new List<double[]> { new double[] { 6, 0, 9, 20 } }, KHONG, out loi);
        k.Dung("HK-MAI nóc gió x = 6 tới 9: quạt dời khỏi", d.Count == 1 && d[0][0] > 9, Viet(d));
        d = QuatMaiHk.Rai(Vung(0, 0, 20, 20), 20000, Cot(0, 0, 5, 5, 5, 5), KHONG, new List<double[]> { new double[] { 7.5, 7 } }, out loi);
        k.Dung("HK-MAI miệng lấy gió: quạt cách từ 5 m", d.Count == 1 && DungTuyenHk.Cach(d[0][0], d[0][1], 7.5, 7) >= 5, Viet(d));
        // Nhà xoay 30°: như nhà thẳng
        double g = Math.PI / 6;
        VungHk xoay = new VungHk { Bien = v.Bien.ConvertAll(p => VungKhoiHk.Quay(p, g)), A = v.A };
        k.Dung("HK-MAI nhà xoay 30°: vẫn 6 quạt", QuatMaiHk.Rai(xoay, 126346, cot.ConvertAll(p => VungKhoiHk.Quay(p, g)), KHONG, KHONG, out loi).Count == 6, loi);
        // Vùng chữ L 40 x 40 bỏ góc 20 x 20 = 1.200 m²
        VungHk l = new VungHk { Bien = new List<double[]> { new double[] { 0, 0 }, new double[] { 40, 0 }, new double[] { 40, 20 }, new double[] { 20, 20 }, new double[] { 20, 40 }, new double[] { 0, 40 } }, A = 1200 };
        d = QuatMaiHk.Rai(l, 20000, KHONG, KHONG, KHONG, out loi);
        k.Dung("HK-MAI vùng chữ L: quạt nằm trong vùng, phủ kín", d.Count >= 2 && d.Count <= 4 && d.TrueForAll(p => DungTuyenHk.TrongVung(l, p[0], p[1])) && QuatMaiHk.Phu(d, l.Bien, 99) <= r + 1e-6, Viet(d) + loi);
        d = QuatMaiHk.Rai(Vung(0, 0, 3.5, 40), 20000, KHONG, KHONG, KHONG, out loi);
        k.Dung("HK-MAI phòng rộng 3,5 m: không rải, nói lý do", d.Count == 0 && loi != "", loi);
    }

    static void Nhan(ThuKiem k)
    {
        double[] b = QuatMaiHk.ChoNhan(0, 0, 0.8, 5, 2.5, KHONG, KHONG, 17.84, new double[0], new double[0]);
        k.Dung("HK-MAI nhãn: trống thì ngay dưới quạt", b[3] < -0.8 && b[3] > -1.5 && Math.Abs(b[0] + b[2]) < 1e-9, string.Join(" ", b));
        b = QuatMaiHk.ChoNhan(0, 0, 0.8, 5, 2.5, new List<double[]> { new double[] { -3, -6, 3, -1 } }, KHONG, 17.84, new double[0], new double[0]);
        k.Dung("  có chữ bên dưới: dời đi, không đè", !QuatMaiHk.Giao(b, new double[] { -3, -6, 3, -1 }, 0), string.Join(" ", b));
        b = QuatMaiHk.ChoNhan(0, 0, 0.8, 5, 2.5, KHONG, KHONG, 17.84, new double[] { 1.5 }, new double[0]);
        k.Dung("  trục cột x = 1,5: nhãn lệch sang bên", b[2] <= 1.5 || b[0] >= 1.5, string.Join(" ", b));
        b = QuatMaiHk.ChoNhan(0, 0, 0.8, 5, 2.5, KHONG, new List<double[]> { new double[] { 18, -2 } }, 17.84, new double[0], new double[0]);
        k.Dung("  nét vòng của quạt bên: nhãn né", !QuatMaiHk.CatVong(b, 18, -2, 17.84), string.Join(" ", b));
        List<double[]> kh = QuatMaiHk.Khuc(0, 0, 10, new List<double[]> { new double[] { 9, -1, 11, 1 } });
        k.Dung("HK-MAI vòng ngắt ở nhãn: một khúc 360° trừ 2 x 5,74°", kh.Count == 1 && Math.Abs((kh[0][1] - kh[0][0]) * 180 / Math.PI - 348.5) < 1.1, kh.Count == 0 ? "" : ((kh[0][1] - kh[0][0]) * 180 / Math.PI).ToString());
        k.Dung("  không gì cắt: vẽ cả vòng", QuatMaiHk.Khuc(0, 0, 10, KHONG).Count == 0);
    }

    static bool Cat(double[] a, double[] b, double[] c, double[] d)
    {
        Func<double[], double[], double[], double> t = (p, q, s) => (q[0] - p[0]) * (s[1] - p[1]) - (q[1] - p[1]) * (s[0] - p[0]);
        return t(a, b, c) * t(a, b, d) < -1e-9 && t(c, d, a) * t(c, d, b) < -1e-9;
    }

    static void Day(ThuKiem k)
    {
        // Nhà 71 x 72, 12 quạt bốn hàng; mảng tường đặc ở tường dưới 20..35 và tường trên 20..35, cửa ở (18, 0)
        List<QuatMai> q = new List<QuatMai>();
        foreach (double y in new double[] { 8, 26, 44, 62 }) foreach (double x in new double[] { 12, 35, 58 }) q.Add(new QuatMai { X = x, Y = y });
        List<double[]> nhan = q.ConvertAll(p => new double[] { p.X - 2.5, p.Y - 3.7, p.X + 2.5, p.Y - 1 }), hop = nhan.Concat(q.Select(p => new double[] { p.X - 0.8, p.Y - 0.8, p.X + 0.8, p.Y + 0.8 })).ToList(), bien = Hcn(0, 0, 71, 72);
        List<double[]> tuong = new List<double[]> { new double[] { 27.5, 0, 7, 20, 0, 35, 0 }, new double[] { 27.5, 72, 7, 20, 72, 35, 72 } }, cua = new List<double[]> { new double[] { 18, 0, 1.5 } };
        foreach (double g in new double[] { 0, 0.3 })
        {
            Converter<double[], double[]> xoay = p => VungKhoiHk.Quay(p, g);
            List<QuatMai> qx = q.ConvertAll(p => { double[] r = xoay(new double[] { p.X, p.Y }); return new QuatMai { X = r[0], Y = r[1] }; });
            List<double[]> tx = tuong.ConvertAll(w => { double[] a = xoay(new double[] { w[3], w[4] }), b = xoay(new double[] { w[5], w[6] }); return new double[] { 0, 0, 7, a[0], a[1], b[0], b[1] }; });
            TuMai t = QuatMaiHk.DiDay(qx, 0.8, g, hop, new List<List<double[]>> { bien.ConvertAll(xoay) }, tx, cua.ConvertAll(p => { double[] r = xoay(p); return new double[] { r[0], r[1], p[2] }; }), new double[0], new double[0], 0.2, 2.6, 0.6);
            string ca = "HK-MAI cáp, nhà xoay " + g + " rad";
            k.Dung(ca + ": có tủ ở mảng tường gần cửa", t != null && Math.Abs(VungKhoiHk.Quay(new double[] { t.X, t.Y }, -g)[1]) < 0.01);
            if (t == null) continue;
            k.Dung("  tủ không chắn cửa rộng 3 m", VungKhoiHk.Quay(new double[] { t.X, t.Y }, -g)[0] - t.Rong / 2 > 19.5);
            List<List<double[]>> d = t.Day.ConvertAll(l => l.ConvertAll(p => VungKhoiHk.Quay(p, -g)));
            k.Dung("  mỗi quạt một đường, từ mép quạt về mặt tủ", d.Count == 12 && Enumerable.Range(0, 12).All(i => Math.Abs(Math.Max(Math.Abs(d[i][0][0] - q[i].X), Math.Abs(d[i][0][1] - q[i].Y)) - 0.8) < 1e-6 && Math.Abs(d[i][d[i].Count - 1][1] - 0.6) < 1e-6));
            List<KeyValuePair<int, double[][]>> doan = d.SelectMany((l, i) => l.Skip(1).Select((p, j) => new KeyValuePair<int, double[][]>(i, new double[][] { l[j], p }))).ToList();
            k.Dung("  đường vuông góc theo nhà, không đè nhãn", doan.TrueForAll(x => Math.Min(Math.Abs(x.Value[0][0] - x.Value[1][0]), Math.Abs(x.Value[0][1] - x.Value[1][1])) < 1e-6
                && !nhan.Exists(b => QuatMaiHk.Giao(b, new double[] { Math.Min(x.Value[0][0], x.Value[1][0]), Math.Min(x.Value[0][1], x.Value[1][1]), Math.Max(x.Value[0][0], x.Value[1][0]), Math.Max(x.Value[0][1], x.Value[1][1]) }, 0))));
            k.Dung("  không hai đường nào cắt nhau", !doan.Exists(a => doan.Exists(b => b.Key > a.Key && Cat(a.Value[0], a.Value[1], b.Value[0], b.Value[1]))));
            k.Dung("  bó vào tủ: 12 chỗ cách đều 0,2 m, nằm trong bề rộng tủ", d.Select(l => l[l.Count - 1][0]).OrderBy(x => x).Aggregate(new List<double>(), (s, x) => { s.Add(x); return s; }).Select((x, i) => x - 0.2 * i).Max() - d.Min(l => l[l.Count - 1][0]) < 1e-6 && t.Rong >= 2.6 - 1e-9);
        }
        k.Dung("HK-MAI không có mảng tường ngoài đặc: không đặt tủ", QuatMaiHk.DiDay(q, 0.8, 0, hop, new List<List<double[]>> { bien }, KHONG, cua, new double[0], new double[0], 0.2, 1.5, 0.6) == null);
    }
}
