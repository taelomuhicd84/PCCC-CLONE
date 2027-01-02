// Thu14_MatBang.cs — phép tính 14, chọn chỗ trên mặt bằng (ChoTa.cs): khoang đệm 3 x 3 m giáp hành lang, kho, ngoài nhà; gara 20 x 10 m có miệng hút, cửa xả khói.
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.MoPhong;
using TKPCCC.TinhToan.TangAp;

public class Thu14_MatBang
{
    static List<double[]> H(double x0, double y0, double x1, double y1) { return new List<double[]> { new double[] { x0, y0 }, new double[] { x1, y0 }, new double[] { x1, y1 }, new double[] { x0, y1 } }; }
    static Vach W(double x0, double y0, double x1, double y1) { return new Vach(LoaiVach.Tuong, true, H(x0, y0, x1, y1).ToArray()); }
    static bool Trong(double[] h, double[] p) { return p[0] > h[0] - 0.01 && p[0] < h[2] + 0.01 && p[1] > h[1] - 0.01 && p[1] < h[3] + 0.01; }

    public static void Chay(ThuKiem k)
    {
        MatBangMp mb = new MatBangMp();
        mb.Phong.Add(new PhongMp { Ten = "KHOANG ĐỆM", Bien = H(0, 0, 3, 3) }); mb.Phong.Add(new PhongMp { Ten = "Hành lang", HanhLang = true, Bien = H(3.2, 0, 10, 3) }); mb.Phong.Add(new PhongMp { Ten = "KHO", Bien = H(0, 3.2, 3, 6) });
        mb.Vach = new CoVach(new List<Vach> { W(-0.2, -0.2, 0, 6.2), W(0, -0.2, 10, 0), W(3, 0, 3.2, 0.6), W(3, 1.6, 3.2, 6.2), W(0, 3, 3, 3.2) });
        mb.Cua.Add(new CuaMp { Loai = LoaiVach.Cua, X = 3.1, Y = 1.1, Rong = 1, Ux = 0, Uy = 1, A = 0, B = 1 });
        List<double[]> dem = mb.Phong[0].Bien, khong = new List<double[]>();
        Predicate<KheTa> ngoai = s => s.Nx < -0.5 || s.Ny < -0.5, kin = s => false; Func<int, double> ben = i => i == 2 ? 3 : -1; Func<KheTa, double> them = s => 0;

        List<KheTa> khe = TimChoTa.Khe(mb, dem, 0.6);
        k.Dung("TA-M khe đặt miệng: đủ bốn tường, tường dày 0,2 m", khe.Count(s => s.Nx < -0.5) > 5 && khe.Count(s => s.Ny > 0.5) > 5 && khe.TrueForAll(s => Math.Abs(s.Day - 0.2) < 0.03), khe.Count + " khe");
        k.Dung("  không khe nào chạm ô cửa", khe.Count(s => s.Nx > 0.5) > 0 && khe.Where(s => s.Nx > 0.5).All(s => s.Y - 0.3 > 1.6 - 0.01), string.Join(" ", khe.Where(s => s.Nx > 0.5).Select(s => s.Y.ToString("0.00"))));

        MatBangMp lien = new MatBangMp(); lien.Phong.AddRange(mb.Phong); lien.Cua.AddRange(mb.Cua); lien.Vach = new CoVach(new List<Vach> { W(3, 0, 3.2, 3.2) }); // tường vẽ liền qua ô cửa
        k.Dung("  tường vẽ liền qua ô cửa: vẫn chừa cửa", TimChoTa.Khe(lien, dem, 0.6).Count > 0 && TimChoTa.Khe(lien, dem, 0.6).TrueForAll(s => Math.Abs(s.Y - 1.1) >= 0.79), "");

        Func<List<double[]>, double[], Predicate<KheTa>, Func<int, double>, List<double[]>, ChoTa> truc = (hop, co, ng, b, ban) => TimChoTa.Truc(mb, dem, 0.6, 0.6, 0.5, 0.5, true, hop, co, ng, b, 13, ban, them, -1, i => false);
        ChoTa c = truc(khong, null, kin, ben, khong);
        k.Dung("TA-M không hộp, không ngoài nhà: trục trọn trong kho", c != null && c.Kieu == "phong" && c.Ben == 2 && c.Goc().TrueForAll(p => mb.PhongTai(p[0], p[1]) == 2), c == null ? "null" : c.Kieu + " " + c.Ben);
        k.Dung("  chừa chỗ vẽ van giữa tường và trục", c != null && c.Xa - c.Khe.Day >= 0.34, c == null ? "null" : c.Xa.ToString());
        c = truc(khong, null, kin, i => -1, khong);
        k.Dung("TA-M chỉ còn hành lang, phòng cấm: không đặt trục", c == null, c == null ? "" : c.Kieu + " phòng " + c.Ben);
        double[] hopKt = { 1, 3.2, 2.2, 4.4 }; c = truc(new List<double[]> { hopKt }, null, ngoai, ben, khong);
        k.Dung("TA-M có hộp kỹ thuật lọt trục: vào hộp, không ra ngoài nhà", c != null && c.Kieu == "hop" && c.Goc().TrueForAll(p => Trong(hopKt, p)), c == null ? "null" : c.Kieu);
        c = truc(new List<double[]> { new double[] { 1, 3.2, 1.3, 3.5 } }, null, ngoai, ben, khong);
        k.Dung("  hộp nhỏ hơn trục thì bỏ qua", c != null && c.Kieu != "hop", c == null ? "null" : c.Kieu);
        double[] duoi = { 1.3, 3.85, 1, 0, 0.6, 0.5 }, hd = { 1, 3.6, 1.6, 4.1 }; c = truc(khong, duoi, ngoai, ben, khong);
        k.Dung("TA-M tầng trên dùng đúng trục tầng dưới", c != null && TimChoTa.Hop(c.Goc()).Zip(hd, (a, b) => Math.Abs(a - b)).Max() < 0.001, c == null ? "null" : string.Join(" ", TimChoTa.Hop(c.Goc())));
        c = TimChoTa.Truc(mb, dem, 0.6, 0.6, 0.5, 0.9, true, khong, duoi, ngoai, ben, 13, khong, them, -1, i => false);
        k.Dung("  nhánh rộng hơn trục vẫn nối được", c != null && Math.Abs(c.Ngang) < 0.06, c == null ? "null" : c.Ngang.ToString());
        c = truc(khong, new double[] { 20.3, 20.25, 1, 0, 0.6, 0.5 }, ngoai, ben, khong);
        k.Dung("  trục tầng dưới không với tới: không tự đặt trục khác", c == null, c == null ? "" : c.Kieu);
        ChoTa c0 = truc(khong, null, ngoai, ben, khong); List<double[]> chan = new List<double[]> { TimChoTa.Hop(c0.Goc()) }; c = truc(khong, null, ngoai, ben, chan);
        k.Dung("TA-M trục né hình đã vẽ", c != null && !TimChoTa.De(TimChoTa.Hop(c.Goc()), chan[0], 0), c == null ? "null" : string.Join(" ", c.Tam()));

        Func<MatBangMp, double[], Predicate<KheTa>, Func<int, double>, ChoTa> trongBuong = (m, co, ng, b) => TimChoTa.Truc(m, m.Phong[0].Bien, 0.6, 0.6, 0.5, 0.5, true, khong, co, ng, b, 13, khong, them, 0, i => m.Phong[i].HanhLang);
        c = trongBuong(mb, null, ngoai, ben);
        k.Dung("TA-M trục ở góc trong khoang đệm, trước phòng chính và ngoài nhà", c != null && c.Kieu == "trong" && c.Goc().TrueForAll(p => mb.PhongTai(p[0], p[1]) == 0), c == null ? "null" : c.Kieu);
        k.Dung("  miệng, lưới không chắn ô cửa", c != null && !TimChoTa.De(TimChoTa.Hop(c.Goc()), new double[] { 2, 0.6, 3, 1.6 }, 0), c == null ? "null" : string.Join(" ", TimChoTa.Hop(c.Goc())));
        ChoTa lap = c == null ? null : trongBuong(mb, new double[] { c.Tam()[0], c.Tam()[1], -c.Khe.Ny, c.Khe.Nx, c.A, c.B }, ngoai, ben);
        k.Dung("TA-M trục trong buồng: tầng trên trùng tim tầng dưới", lap != null && lap.Kieu == "trong" && Math.Abs(lap.Tam()[0] - c.Tam()[0]) + Math.Abs(lap.Tam()[1] - c.Tam()[1]) < 0.001, lap == null ? "null" : string.Join(" ", lap.Tam()));
        lap = trongBuong(mb, new double[] { 1.3, 3.85, 1, 0, 0, 0 }, ngoai, ben);
        k.Dung("  chốt bằng toạ độ tim: đúng tim đó", lap != null && Math.Abs(lap.Tam()[0] - 1.3) + Math.Abs(lap.Tam()[1] - 3.85) < 0.001, lap == null ? "null" : string.Join(" ", lap.Tam()));
        lap = trongBuong(mb, new double[] { 2.4, 0.27, 1, 0, 0.6, 0.5 }, ngoai, ben);
        k.Dung("  chốt vào chỗ cánh cửa mở: không đặt", lap == null, lap == null ? "" : string.Join(" ", TimChoTa.Hop(lap.Goc())));
        MatBangMp hep = new MatBangMp(); hep.Phong.Add(new PhongMp { Ten = "KHOANG ĐỆM", Bien = H(0, 0, 1.6, 5) }); // hai cửa ở hai đầu buồng rộng 1,6 m
        hep.Vach = new CoVach(new List<Vach> { W(-0.2, -0.2, 0, 5.2), W(1.6, -0.2, 1.8, 5.2), W(0, -0.2, 0.3, 0), W(1.3, -0.2, 1.6, 0), W(0, 5, 0.3, 5.2), W(1.3, 5, 1.6, 5.2) });
        foreach (double y in new double[] { -0.1, 5.1 }) hep.Cua.Add(new CuaMp { Loai = LoaiVach.Cua, X = 0.8, Y = y, Rong = 1, Ux = 1, Uy = 0, A = 0, B = -1 });
        c = trongBuong(hep, null, kin, ben);
        k.Dung("TA-M trục làm lối đi giữa hai cửa còn dưới 1,2 m: không đặt trong buồng", c == null, c == null ? "" : string.Join(" ", TimChoTa.Hop(c.Goc())));
        c = trongBuong(hep, null, ngoai, ben);
        k.Dung("  hết chỗ trong nhà mới ra ngoài", c != null && c.Kieu == "ngoai", c == null ? "null" : c.Kieu);
        k.Dung("TA-M góc tường nhô ra không phải góc phòng", TimChoTa.Khe(mb, new List<double[]> { new double[] { 0, 0 }, new double[] { 3, 0 }, new double[] { 3, 3 }, new double[] { 1.5, 3 }, new double[] { 1.5, 5 }, new double[] { 0, 5 } }, 0.3).Where(s => s.Ny > 0.5 && s.Y < 3.5).All(s => Math.Abs(s.Bien - (3 - s.X)) < 0.01), "");
        int[] cm; c = TimChoTa.CoMieng(850, 500, 700, 400, (w, n) => w <= 0.45 ? new ChoTa { Gia = 1 } : null, out cm); // mảng tường đặc 450 mm
        k.Dung("TA-M miệng co theo mảng tường: hẹp mà cao, không giảm diện tích", c != null && cm[0] <= 450 && cm[0] >= 300 && cm[1] <= 1200 && cm[0] * cm[1] >= 850 * 500 && cm[2] <= cm[0], cm == null ? "null" : string.Join("x", cm));
        k.Dung("  mảng hẹp dưới 300: bỏ", TimChoTa.CoMieng(850, 500, 700, 400, (w, n) => w < 0.3 ? new ChoTa() : null, out cm) == null, "");

        int phong; KheTa xa = TimChoTa.XaAp(mb, dem, 0.5, ngoai, i => 3, khong, new double[] { 0, 1.5 }, out phong);
        k.Dung("TA-M van xả áp: ra ngoài nhà trước, xa miệng cấp", xa != null && phong == -1 && xa.Ny < -0.5 && xa.X > 2, xa == null ? "null" : xa.X + " " + xa.Y + " phòng " + phong);
        xa = TimChoTa.XaAp(mb, dem, 0.5, kin, i => i == 1 ? 3 : -1, khong, new double[] { 0, 1.5 }, out phong);
        k.Dung("  không có tường ngoài: sang hành lang", xa != null && phong == 1, "phòng " + phong);

        MatBangMp g = new MatBangMp(); g.Phong.Add(new PhongMp { Ten = "GARA", Bien = H(0, 0, 20, 10) }); g.Vach = new CoVach(new List<Vach> { W(-0.2, -0.2, 0, 10.2), W(20, -0.2, 20.2, 10.2), W(0, -0.2, 20, 0), W(0, 10, 20, 10.2) });
        List<double[]> hut = new List<double[]> { new double[] { 14, 5 }, new double[] { 18, 5 } }, cua = new List<double[]>();
        List<KheTa> lam = TimChoTa.Lam(g, g.Phong[0].Bien, 1, 1, s => true, hut, cua, 5, khong);
        k.Dung("TA-M lam bù khí ở đầu xa miệng hút", lam != null && lam[0].X < 1, lam == null ? "null" : lam[0].X + " " + lam[0].Y);
        cua.Add(new double[] { 0, 1 }); cua.Add(new double[] { 0, 9 }); lam = TimChoTa.Lam(g, g.Phong[0].Bien, 1, 1, s => true, hut, cua, 5, khong);
        k.Dung("  cửa xả khói ở đầu đó: dời ra từ 5 m (D.13 c)", lam != null && TimChoTa.Gan(lam[0], cua) >= 5, lam == null ? "null" : TimChoTa.Gan(lam[0], cua).ToString());
        cua.Clear(); lam = TimChoTa.Lam(g, g.Phong[0].Bien, 1, 3, s => true, hut, cua, 5, khong);
        k.Dung("  ba lam không đè nhau", lam != null && lam.Count == 3 && lam.TrueForAll(a => lam.TrueForAll(b => a == b || Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y)) >= 1.29)), "");
        k.Dung("  chỉ còn tường sát miệng hút: không lam", TimChoTa.Lam(g, g.Phong[0].Bien, 1, 1, s => s.Nx > 0.5 && Math.Abs(s.Y - 5) < 1.5, hut, cua, 5, khong) == null, "");
        k.Dung("  không có tường ngoài: không lam", TimChoTa.Lam(g, g.Phong[0].Bien, 1, 1, kin, hut, cua, 5, khong) == null, "");

        double[] hinh = { 0, 0, 1, 1 }; List<double[]> vat = new List<double[]>(); double[] n0 = TimChoTa.Nhan(hinh, 2, 0.5, 0.25, false, vat);
        vat.Add(new double[] { n0[0] - 1, n0[1] - 0.25, n0[0] + 1, n0[1] + 0.25, 10 }); double[] n1 = TimChoTa.Nhan(hinh, 2, 0.5, 0.25, false, vat);
        vat.Add(new double[] { -2.5, -2.5, 3.5, 3.5, 3 }); double[] n2 = TimChoTa.Nhan(hinh, 2, 0.5, 0.25, false, vat); // đè tường còn hơn nét dẫn dài
        k.Dung("TA-M nét dẫn nhãn không quá 3 m", Math.Sqrt(Math.Pow(n2[0] + n2[2] - 0.5, 2) + Math.Pow(n2[1] - 0.25 - 0.5, 2)) <= 3, n2[0] + " " + n2[1]);
        k.Dung("TA-M nhãn né chữ có sẵn", !TimChoTa.De(new double[] { n1[0] - 1, n1[1] - 0.25, n1[0] + 1, n1[1] + 0.25 }, vat[0], 0), n1[0] + " " + n1[1]);
    }
}
