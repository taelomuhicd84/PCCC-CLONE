// Ca thử nền mô phỏng (LuoiMoPhong.cs, AnhMoPhong.cs). Đáp số tính tay ghi ngay ở ca. Đặt THU_ANH=<thư mục> thì ghi ảnh mẫu ra để xem.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC.TinhToan
{
    public static class Thu05_MoPhong
    {
        public static void Chay(ThuKiem k) { ChuL(k); CoLo(k); HaiNguon(k); MotNguon(k); Vach(k); QuetTho(k); Phong(k); TrongKhoi(k); LuoiManh(k); Thang(k); Anh(k); }

        static double[] D(double x, double y) { return new double[] { x, y }; }
        static double[][] Hcn(double x0, double y0, double x1, double y1) { return new double[][] { D(x0, y0), D(x1, y0), D(x1, y1), D(x0, y1) }; }
        static PhongMp P(string ten, params double[][] d) { PhongMp p = new PhongMp(); p.Ten = ten; p.Bien.AddRange(d); return p; }
        /// Đèn i0 cd treo cao cao m, chiếu xuống: E = I·h / (h² + r²)^1,5.
        static double E(double i0, double cao, double dx, double dy) { return i0 * cao / Math.Pow(cao * cao + dx * dx + dy * dy, 1.5); }

        static PhongMp L() { return P("PHÒNG CHỮ L", D(0, 0), D(10, 0), D(10, 4), D(4, 4), D(4, 10), D(0, 10)); }
        static CoVach VachL() { return new CoVach(new List<Vach> { new Vach(LoaiVach.Tuong, true, Hcn(4, 4, 10, 10)) }); }

        /// Khối tường lấp góc lõm, nguồn (9; 2). Mép bóng đi từ nguồn qua góc (4; 4): y = 4 + 0,4·(4 − x); bóng = 24 − 0,4·8 = 20,8 m² trong 64 m².
        static void ChuL(ThuKiem k)
        {
            PhongMp p = L(); CoVach v = VachL();
            k.So("MP-L diện tích 64 m²", p.A(), 64, 1e-12);
            k.Dung("MP-L tia tới (2; 9) bị tường góc chắn, tới (2; 2) thì không", v.BiChan(9, 2, 2, 9) && !v.BiChan(9, 2, 2, 2));
            k.Dung("MP-L mép bóng ở x = 1 là y = 5,2", !v.BiChan(9, 2, 1, 5.15) && v.BiChan(9, 2, 1, 5.25));
            LuoiDiem l = new LuoiDiem(p, 0.1, v);
            double[] g = l.Tinh((x, y) => v.BiChan(9, 2, x, y) ? 0 : 1);
            k.So("MP-L lưới 0,1 m: 6400 điểm", l.Trong.Count(x => x), 6400, 1e-12);
            k.So("MP-L diện tích bóng 20,8 m²", g.Count(x => x == 0) * 0.01, 20.8, 0.01);
            ThongKe t = new ThongKe(l, g);
            k.So("MP-L trung bình = phần sáng 43,2 / 64", t.Tb, 43.2 / 64, 0.01);
            k.Dung("MP-L điểm xấu nhất nằm trong bóng", t.Min == 0 && v.BiChan(9, 2, t.XMin, t.YMin));
            List<CatVach> c = v.Cat(9, 2, 2, 9);
            k.Dung("MP-L tia (9; 2) tới (2; 9) qua một bức tường, vào 2√2, ra 5√2", c.Count == 1 && Math.Abs(c[0].Vao - 2 * Math.Sqrt(2)) < 1e-9 && Math.Abs(c[0].Ra - 5 * Math.Sqrt(2)) < 1e-9);
            k.So("MP-L mảng màu phủ kín phòng", l.MangMau(g, new ThangMau(new double[] { 0.5 }, 0.5, "")).Sum(o => (o.X1 - o.X0) * (o.Y1 - o.Y0)), 64, 1e-6);
        }

        /// 10 × 8 m, lỗ 2 × 2 m ở giữa: 76 m². Lưới 0,5 m: 320 − 16 = 304 điểm; bỏ viền 0,5 m: 18 × 14 − 6 × 6 = 216 điểm (góc lỗ cách 0,354 m cũng bỏ).
        static void CoLo(ThuKiem k)
        {
            PhongMp p = P("PHÒNG CÓ LỖ", Hcn(0, 0, 10, 8)); p.Lo.Add(Hcn(4, 3, 6, 5).ToList());
            k.So("MP-LO diện tích trừ lỗ", p.A(), 76, 1e-12);
            k.Dung("MP-LO điểm trong lỗ là ngoài phòng", !p.Trong(5, 4) && p.Trong(3, 4) && !p.Trong(-1, 4));
            LuoiDiem l = new LuoiDiem(p, 0.5); double[] g = l.Tinh((x, y) => x);
            k.So("MP-LO 304 điểm", new ThongKe(l, g).SoDiem, 304, 0);
            k.So("MP-LO bỏ viền 0,5 m còn 216 điểm", new ThongKe(l, g, 0.5).SoDiem, 216, 0);
            k.So("MP-LO lọc nửa trái: lớn nhất 4,75", new ThongKe(l, g, 0, (x, y) => x < 5).Max, 4.75, 1e-12);
            ThongKe hep = new ThongKe(new LuoiDiem(P("HẸP", Hcn(0, 0, 10, 0.9)), 0.5), new LuoiDiem(P("HẸP", Hcn(0, 0, 10, 0.9)), 0.5).Tinh((x, y) => 1), 0.5);
            k.Dung("MP-LO phòng hẹp hơn hai viền: 0 điểm, số là NaN chứ không phải 0", hep.SoDiem == 0 && double.IsNaN(hep.Min) && double.IsNaN(hep.Tb));
            k.Nem("MP-LO hàm trả NaN thì báo lỗi", () => l.Tinh((x, y) => double.NaN));
            k.Dung("MP-LO phòng 400 × 400 m bước 0,25: nới bước, không quá 40.000 ô", new LuoiDiem(P("LỚN", Hcn(0, 0, 400, 400)), 0.25).Trong.Length <= 40401);
        }

        /// 12 × 4 m, hai đèn 50 cd cao 2,5 m ở (3; 2) và (9; 2). Ô góc (0,25; 0,25): 125/16,875^1,5 + 125/85,875^1,5 = 1,80320 + 0,15708 = 1,96028.
        static void HaiNguon(ThuKiem k)
        {
            LuoiDiem l = new LuoiDiem(P("HAI NGUỒN", Hcn(0, 0, 12, 4)), 0.5);
            double[] g = l.Tinh((x, y) => E(50, 2.5, x - 3, y - 2) + E(50, 2.5, x - 9, y - 2));
            double lech = 0;
            for (int j = 0; j < l.Ny; j++) for (int i = 0; i < l.Nx; i++) lech = Math.Max(lech, Math.Max(Math.Abs(g[j * l.Nx + i] - g[j * l.Nx + l.Nx - 1 - i]), Math.Abs(g[j * l.Nx + i] - g[(l.Ny - 1 - j) * l.Nx + i])));
            k.Dung("MP-2 hai nguồn đối xứng: bản đồ đối xứng cả hai trục", l.Nx == 24 && l.Ny == 8 && lech < 1e-12);
            ThongKe t = new ThongKe(l, g);
            k.So("MP-2 nhỏ nhất ở ô góc = 1,96028", t.Min, 1.96028, 1e-5);
            k.Dung("MP-2 chỗ nhỏ nhất là một trong bốn góc", Math.Abs(Math.Abs(t.XMin - 6) - 5.75) < 1e-9 && Math.Abs(Math.Abs(t.YMin - 2) - 1.75) < 1e-9);
            List<List<double[]>> d = l.DongMuc(g, 6);
            k.Dung("MP-2 mức 6: hai vòng kín quanh hai đèn", d.Count == 2 && d.All(x => x[0] == x[x.Count - 1]) && Math.Abs(d[0].Average(q => q[0]) + d[1].Average(q => q[0]) - 12) < 0.05, d.Count + " đường");
        }

        /// Đèn 100 cd cao 3 m: E = 1 lux ở r = √(300^(2/3) − 9) = 5,98448 m.
        static void MotNguon(ThuKiem k)
        {
            const double R = 5.98448;
            LuoiDiem l = new LuoiDiem(P("MỘT NGUỒN", Hcn(0, 0, 16, 16)), 0.25); double[] g = l.Tinh((x, y) => E(100, 3, x - 8, y - 8));
            List<List<double[]>> d = l.DongMuc(g, 1);
            k.Dung("MP-1 đồng mức 1 lux là một vòng kín", d.Count == 1 && d[0][0] == d[0][d[0].Count - 1], d.Count + " đường");
            k.SoTuyetDoi("MP-1 mọi đỉnh cách nguồn 5,984 m", d.SelectMany(x => x).Max(q => Math.Abs(Math.Sqrt((q[0] - 8) * (q[0] - 8) + (q[1] - 8) * (q[1] - 8)) - R)), 0, 0.005);
            k.So("MP-1 diện tích trong vòng = πr²", Math.Abs(PhongMp.DienTich(d[0])), Math.PI * R * R, 0.003);
            List<OMau> o = l.MangMau(g, new ThangMau(new double[] { 1 }, 1, "lux"));
            k.So("MP-1 mảng màu ≥ 1 lux = πr²", o.Where(x => x.Bac == 1).Sum(x => (x.X1 - x.X0) * (x.Y1 - x.Y0)), Math.PI * R * R, 0.005);
            // Yên ngựa: x·y trên ô vuông quanh gốc, mức 0 là hai đường, không đường nào mất điểm
            LuoiDiem yn = new LuoiDiem(P("YÊN", Hcn(-2, -2, 2, 2)), 0.5);
            k.Dung("MP-1 yên ngựa: hai nhánh hyperbol xy = 0,3", yn.DongMuc(yn.Tinh((a, b) => a * b), 0.3).Count == 2);
            // Vô cực (bị chặn hẳn): đồng mức vẫn ra, bám mép bóng
            double[] c = yn.Tinh((a, b) => a < 0.1 ? double.NegativeInfinity : 70);
            List<List<double[]>> e = yn.DongMuc(c, 65);
            k.Dung("MP-1 trị âm vô cực không làm hỏng đồng mức, thống kê", e.Count == 1 && e[0].All(q => q[0] > -0.26 && q[0] < 0.26) && double.IsNegativeInfinity(new ThongKe(yn, c).Min));
        }

        static void Vach(ThuKiem k)
        {
            // Tường 200 ở x = 6 do hai khối chồng nhau (hatch và hai nét), ô cửa y 1..2 đóng, tường thứ hai ở x = 9, kính ở x = 11
            CoVach v = new CoVach(new List<Vach> {
                new Vach(LoaiVach.Tuong, true, Hcn(5.9, 2, 6.1, 8)), new Vach(LoaiVach.Tuong, true, Hcn(5.9, 2, 6.09, 8)), new Vach(LoaiVach.Tuong, true, Hcn(5.9, 0, 6.1, 1)),
                new Vach(LoaiVach.Cua, true, Hcn(5.9, 1, 6.1, 2)), new Vach(LoaiVach.Tuong, true, Hcn(8.9, 0, 9.1, 8)), new Vach(LoaiVach.Kinh, false, D(11, 0), D(11, 8)) });
            Func<List<CatVach>, string> chu = c => string.Join(" ", c.Select(x => x.Loai + ":" + SoVn.Inv(x.Vao, 2) + "-" + SoVn.Inv(x.Ra, 2)));
            k.Chu("MP-V hai khối chồng là một tường; tường, tường, kính", chu(v.Cat(1, 5, 12, 5)), "Tuong:4.90-5.10 Tuong:7.90-8.10 Kinh:10.00-10.00");
            k.Chu("MP-V qua cửa đóng", chu(v.Cat(1, 1.5, 7, 1.5)), "Cua:4.90-5.10");
            k.Dung("MP-V chỉ xét tường: cửa đóng cho qua", !v.BiChan(1, 1.5, 7, 1.5, LoaiVach.Tuong) && v.BiChan(1, 1.5, 7, 1.5) && v.BiChan(1, 1.5, 7, 1.5, LoaiVach.Cua));
            k.Chu("MP-V tia bắt đầu trong ruột tường", chu(v.Cat(6, 5, 8, 5)), "Tuong:0.00-0.10");
            k.Chu("MP-V tia kết thúc trong ruột tường", chu(v.Cat(5, 5, 6, 5)), "Tuong:0.90-1.00");
            k.Dung("MP-V hai điểm hai bên mặt tường, nguồn ngay trên mặt tường: không bị chính mặt đó chặn", !v.BiChan(5.9, 5, 2, 5) && v.BiChan(5.9, 5, 7, 5));
            // Hai hàm cho lõi 17, 18: thiết bị 0 ở (1; 5) qua tường, tường, kính = 40 + 40 + 30 = 110 dB; thiết bị 1 ở (1; 1,5) qua cửa = 20 dB; cùng phòng = 0
            MatBangMp mb = new MatBangMp(); mb.Vach = v; TbMp[] tb = { new TbMp { Xt = 1, Yt = 5 }, new TbMp { Xt = 1, Yt = 1.5 } };
            Func<int, double, double, double> giam = mb.Giam(tb, c => c.Loai == LoaiVach.Tuong ? 40 : c.Loai == LoaiVach.Cua ? 20 : 30);
            k.Dung("MP-V hàm suy giảm: 110, 20, 0 dB", giam(0, 12, 5) == 110 && giam(1, 7, 1.5) == 20 && giam(0, 5, 1) == 0, giam(0, 12, 5) + "; " + giam(1, 7, 1.5) + "; " + giam(0, 5, 1));
            k.Dung("MP-V hàm thấy: cùng phòng thấy, qua cửa đóng không, chỉ xét tường thì thấy", mb.Thay(tb)(0, 5, 1) && !mb.Thay(tb)(1, 7, 1.5) && mb.Thay(tb, LoaiVach.Tuong)(1, 7, 1.5));
            k.Dung("MP-V chặn hẳn: dương vô cực", double.IsPositiveInfinity(mb.Giam(tb, c => double.PositiveInfinity)(1, 7, 1.5)));
            k.Dung("MP-V trong ruột tường, gần vách", v.TrongTuong(6, 5) && !v.TrongTuong(6, 1.5) && !v.TrongTuong(7, 5) && v.Gan(5.8, 5, 0.15) && !v.Gan(5.7, 5, 0.15));
            k.Dung("MP-V không có vách nào: không chặn", !new CoVach(new List<Vach>()).BiChan(0, 0, 5, 5) && new CoVach(new List<Vach>()).Cat(0, 0, 5, 5).Count == 0);
        }

        /// 300 vách ngẫu nhiên, 3000 tia: chỉ mục ô phải ra y như xét mọi vách.
        static void QuetTho(ThuKiem k)
        {
            Random r = new Random(7); List<Vach> ds = new List<Vach>(); List<double[]> c = new List<double[]>();
            for (int i = 0; i < 300; i++)
            {
                double x = r.NextDouble() * 60 - 20, y = r.NextDouble() * 40 - 10, x2 = x + r.NextDouble() * 6 - 3, y2 = y + r.NextDouble() * 6 - 3;
                ds.Add(new Vach(LoaiVach.Tuong, false, D(x, y), D(x2, y2))); c.Add(new double[] { x, y, x2, y2 });
            }
            CoVach v = new CoVach(ds); int sai = 0, chan = 0;
            Func<double, double, double, double, double, double, double> phia = (ax, ay, bx, by, px, py) => (bx - ax) * (py - ay) - (by - ay) * (px - ax);
            for (int i = 0; i < 3000; i++)
            {
                double ax = r.NextDouble() * 70 - 25, ay = r.NextDouble() * 50 - 15, bx = i % 3 == 0 ? ax : ax + r.NextDouble() * 20 - 10, by = i % 3 == 1 ? ay : ay + r.NextDouble() * 20 - 10;
                int n = c.Count(e => phia(ax, ay, bx, by, e[0], e[1]) * phia(ax, ay, bx, by, e[2], e[3]) < 0 && phia(e[0], e[1], e[2], e[3], ax, ay) * phia(e[0], e[1], e[2], e[3], bx, by) < 0);
                if (n > 0) chan++;
                if ((n > 0) != v.BiChan(ax, ay, bx, by)) sai++;
            }
            k.Dung("MP-Q 3000 tia: chỉ mục ô = xét mọi vách (" + chan + " tia bị chặn)", sai <= 1 && chan > 500, sai + " tia khác"); // 1: tia cắt sát đầu mút dưới 1 mm
        }

        static void Phong(ThuKiem k)
        {
            MatBangMp m = new MatBangMp(); m.Phong.Add(P("A", Hcn(0, 0, 6, 4))); m.Phong.Add(P("B", Hcn(6.2, 0, 10, 4)));
            Func<double, double, TbMp> t = delegate(double x, double y) { TbMp b = new TbMp(); b.X = x; b.Y = y; m.GanPhong(b); return b; };
            TbMp a = t(3, 2), c = t(6.02, 1), d = t(6.1, 1), e = t(20, 2), g = t(0, 0);
            k.Dung("MP-P thiết bị giữa phòng: để nguyên", a.Phong == 0 && a.Xt == 3 && a.Yt == 2);
            k.Dung("MP-P gắn tường phía phòng A: kéo vào 5 cm", c.Phong == 0 && !c.Ngo && Math.Abs(c.Xt - 5.95) < 1e-9 && Math.Abs(c.Yt - 1) < 1e-9);
            k.Dung("MP-P ngay tim tường: báo không chắc phòng nào", d.Phong >= 0 && d.Ngo);
            k.Dung("MP-P ngoài nhà: không phòng", e.Phong == -1);
            k.Dung("MP-P góc phòng: kéo vào trong", g.Phong == 0 && m.Phong[0].Trong(g.Xt, g.Yt) && m.Phong[0].ToiRanh(g.Xt, g.Yt) > 0);
        }

        /// Điểm chèn lọt vào ruột cột, ruột tường, ô cửa đóng: điểm tính phải ra khỏi khối, về phía trong phòng, cách mặt khối 5 cm.
        static void TrongKhoi(ThuKiem k)
        {
            Func<MatBangMp, double, double, TbMp> t = delegate(MatBangMp m, double x, double y) { TbMp b = new TbMp { X = x, Y = y }; m.GanPhong(b); return b; };
            Func<MatBangMp, TbMp, double> thay = delegate(MatBangMp m, TbMp b)
            {
                LuoiDiem l = new LuoiDiem(m.Phong[b.Phong], 0.25, m.Vach);
                return Enumerable.Range(0, l.Trong.Length).Count(i => l.Trong[i] && !m.Vach.BiChan(b.Xt, b.Yt, l.X(i), l.Y(i))) / (double)l.Trong.Count(x => x);
            };
            // Hầm 20 × 12, cột 600 ở (5; 6): đèn (5; 5,72) lọt vào cột 20 mm ⇒ ra (5; 5,65); đèn đúng tim cột ⇒ ra cách mặt cột 5 cm, tức cách tim 0,35 m
            MatBangMp cot = new MatBangMp(); cot.Phong.Add(P("HẦM XE", Hcn(0, 0, 20, 12))); cot.Vach = new CoVach(new List<Vach> { new Vach(LoaiVach.Tuong, true, Hcn(4.7, 5.7, 5.3, 6.3)) });
            TbMp a = t(cot, 5, 5.72), b2 = t(cot, 5, 6);
            k.Dung("MP-K đèn lọt vào cột 20 mm: tính ở (5; 5,65), thấy trên nửa hầm", Math.Abs(a.Xt - 5) < 0.011 && Math.Abs(a.Yt - 5.65) < 0.011 && thay(cot, a) > 0.5, a.Xt + "; " + a.Yt + "; " + thay(cot, a));
            k.Dung("MP-K đèn ở tim cột: ra khỏi cột", !cot.Vach.TrongTuong(b2.Xt, b2.Yt) && Math.Abs(Math.Max(Math.Abs(b2.Xt - 5), Math.Abs(b2.Yt - 6)) - 0.35) < 0.011, b2.Xt + "; " + b2.Yt);
            // Phòng lòng 10 × 8, tường 200, vùng vẽ theo tim tường; ô cửa đóng y = 6..7 ở tường trái
            MatBangMp tim = new MatBangMp(); tim.Phong.Add(P("PHÒNG HỌP", Hcn(-0.1, -0.1, 10.1, 8.1))); Vach w = new Vach(LoaiVach.Tuong, true, Hcn(-0.2, -0.2, 10.2, 8.2)); w.Vong.Add(Hcn(0, 0, 10, 8).ToList());
            tim.Vach = new CoVach(new List<Vach> { w });
            TbMp c = t(tim, -0.1, 4);
            k.Dung("MP-K vùng theo tim tường, đèn ở tim tường: tính ở (0,05; 4), thấy cả phòng", Math.Abs(c.Xt - 0.05) < 0.011 && Math.Abs(c.Yt - 4) < 0.011 && thay(tim, c) == 1, c.Xt + "; " + c.Yt + "; " + thay(tim, c));
            tim.Vach = new CoVach(new List<Vach> { new Vach(LoaiVach.Tuong, true, Hcn(-0.2, -0.2, 0, 6)), new Vach(LoaiVach.Cua, true, Hcn(-0.2, 6, 0, 7)), new Vach(LoaiVach.Tuong, true, Hcn(-0.2, 7, 0, 8.2)) });
            c = t(tim, -0.1, 6.5);
            k.Dung("MP-K đèn exit vẽ giữa ô cửa đóng: tính ở mặt trong của cửa", Math.Abs(c.Xt - 0.05) < 0.011 && thay(tim, c) == 1, c.Xt + "; " + c.Yt);
            // Hai phòng vẽ chung một đường tim tường x = 6,1: đèn đúng đường đó thì không chắc phòng nào, lệch 50 mm thì chắc
            MatBangMp hai = new MatBangMp(); hai.Phong.Add(P("A", Hcn(0, 0, 6.1, 4))); hai.Phong.Add(P("B", Hcn(6.1, 0, 12, 4))); hai.Vach = new CoVach(new List<Vach> { new Vach(LoaiVach.Tuong, true, Hcn(6, 0, 6.2, 4)) });
            k.Dung("MP-K đèn ở tim tường chung của hai vùng: báo không chắc phòng nào", t(hai, 6.1, 2).Ngo && !t(hai, 6.05, 2).Ngo && !t(hai, 5.5, 2).Ngo && t(hai, 6.05, 2).Xt < 6);
            // Phòng nằm trọn trong khối đặc: không dời được, TrongTuong còn đúng để người gọi báo
            MatBangMp dac = new MatBangMp(); dac.Phong.Add(P("HỘP", Hcn(0, 0, 1, 1))); dac.Vach = new CoVach(new List<Vach> { new Vach(LoaiVach.Tuong, true, Hcn(-1, -1, 2, 2)) });
            TbMp d = t(dac, 0.5, 0.5);
            k.Dung("MP-K không có chỗ dời: để nguyên", d.Xt == 0.5 && d.Yt == 0.5 && dac.Vach.TrongTuong(d.Xt, d.Yt));
        }

        /// Hành lang chữ H rộng 1,4 m, nhà 120 × 80 m: hộp bao 9600 m² nhưng phòng chỉ 2·1,4·80 + 117,2·1,4 = 388,08 m² ⇒ 6209 ô 0,25 m, không được nới bước.
        /// Nhánh giữa có trị 0, viền 0,5 m: dải còn lại 0,4 m rộng hơn bước nên mọi vị trí nhánh đều phải thấy số 0.
        static void LuoiManh(ThuKiem k)
        {
            int sot = 0; double buoc = 0;
            for (int i = 0; i < 25; i++)
            {
                double y = 30 + i * 0.04;
                PhongMp p = P("HÀNH LANG", D(0, 0), D(1.4, 0), D(1.4, y), D(118.6, y), D(118.6, 0), D(120, 0), D(120, 80), D(118.6, 80), D(118.6, y + 1.4), D(1.4, y + 1.4), D(1.4, 80), D(0, 80));
                LuoiDiem l = new LuoiDiem(p, 0.25); buoc = l.Buoc;
                if (i == 0) k.So("MP-H diện tích chữ H", p.A(), 388.08, 1e-9);
                if (new ThongKe(l, l.Tinh((x, yy) => x > 5 && x < 115 ? 0 : 10), 0.5).Min != 0) sot++;
            }
            k.Dung("MP-H hành lang chữ H: giữ bước 0,25, không sót nhánh giữa", buoc == 0.25 && sot == 0, "bước " + buoc + ", sót " + sot + "/25");
            k.Dung("MP-H hành lang vòng 1000 × 1000 m: hộp bao không quá 400.000 ô", new LuoiDiem(P("VÒNG", D(0, 0), D(1000, 0), D(1000, 2), D(2, 2), D(2, 1000), D(0, 1000)), 0.25).Trong.Length <= 402000);
        }

        static void Thang(ThuKiem k)
        {
            ThangMau t = new ThangMau(new double[] { 5, 0.5, 1 }, 1, "lux");
            k.Chu("MP-T tên bậc", string.Join("; ", Enumerable.Range(0, 4).Select(i => t.Ten(i))), "< 0,5 lux; 0,5 – 1 lux; 1 – 5 lux; ≥ 5 lux");
            k.Dung("MP-T bậc: đúng ngưỡng là bậc trên", t.Bac(0.49) == 0 && t.Bac(0.5) == 1 && t.Bac(1) == 2 && t.Bac(7) == 3 && t.Bac(double.NegativeInfinity) == 0);
            k.Dung("MP-T dưới ngưỡng đạt tô đỏ, cam; từ ngưỡng đạt không đỏ", t.Mau[0].R > t.Mau[0].G + 60 && t.Mau[1].R > t.Mau[1].G + 40 && t.Mau[2].G >= t.Mau[2].R && t.Mau[3].B > t.Mau[3].R);
            ThangMau a = new ThangMau(new double[] { 65, 75, 85, 105 }, 65, "dBA", 105);
            k.Dung("MP-T vượt trần có màu riêng", a.Mau.Length == 5 && a.Mau[4].B > a.Mau[4].G + 60 && a.Mau[3].G > a.Mau[3].R);
        }

        static void Anh(ThuKiem k)
        {
            BanDoMp b = new BanDoMp(); b.Ten = "ĐỘ RỌI GIẢ LẬP – PHÒNG CHỮ L"; b.Mb = new MatBangMp(); b.Mb.Phong.Add(L()); b.Mb.Vach = VachL(); b.Thang = new ThangMau(new double[] { 0.5, 1, 2, 5 }, 1, "lux");
            KqPhongMp q = new KqPhongMp(); q.Luoi = new LuoiDiem(L(), 0.25, b.Mb.Vach); q.Gia = q.Luoi.Tinh((x, y) => b.Mb.Vach.BiChan(9, 2, x, y) ? 0 : E(100, 2.5, x - 9, y - 2)); b.Kq.Add(q);
            ThongKe t = new ThongKe(q.Luoi, q.Gia, 0.5);
            b.Tb.Add(new TbMp { Ma = "Đèn sự cố", Nhan = "Đ1", X = 9, Y = 2 }); b.Tb.Add(new TbMp { Ma = "Điểm xấu nhất", Nhan = SoVn.Viet(t.Min, 2), X = t.XMin, Y = t.YMin, Kieu = 3, Mau = Color.DarkRed });
            b.GhiChu.Add("Ghi chú thử: chỉ tính tia trực tiếp.");
            byte[] png = AnhMoPhong.Png(b);
            string dir = Environment.GetEnvironmentVariable("THU_ANH");
            if (!string.IsNullOrEmpty(dir)) File.WriteAllBytes(Path.Combine(dir, "mp_chu_l.png"), png);
            // Cùng hình, tên dài quá phòng ⇒ ghi P1 và thêm dòng kê dưới ảnh: ảnh cao hơn, rộng như cũ
            q.Nhan = string.Join("_", Enumerable.Repeat("TENDAIKHONGLOTPHONG", 6)); byte[] pDai = AnhMoPhong.Png(b); q.Nhan = null;
            using (MemoryStream m1 = new MemoryStream(png)) using (Bitmap a1 = new Bitmap(m1)) using (MemoryStream m2 = new MemoryStream(pDai)) using (Bitmap a2 = new Bitmap(m2))
                k.Dung("MP-A tên không lọt phòng: ghi số, kê tên dưới ảnh", a2.Width == a1.Width && a2.Height > a1.Height, a1.Height + " -> " + a2.Height);
            // Nhà rộng 110 m, năm kho 2,3 × 2,3 m mỗi kho một đèn giữa phòng: không chỗ nào đặt được số mà không đè đèn ⇒ số ra ngoài phòng, tên đủ năm kho trong dòng kê
            BanDoMp n = new BanDoMp { Ten = "PHÒNG NHỎ", Mb = new MatBangMp(), Thang = b.Thang };
            for (int i = 0; i < 6; i++)
            {
                PhongMp p = P(i == 0 ? "PHÒNG LỚN" : "KHO " + i, i == 0 ? Hcn(0, 3, 110, 60) : Hcn(i * 3 - 3, 0, i * 3 - 0.7, 2.3)); n.Mb.Phong.Add(p);
                LuoiDiem l = new LuoiDiem(p, 0.25); n.Kq.Add(new KqPhongMp { Luoi = l, Gia = l.Tinh((x, y) => i) }); if (i > 0) n.Tb.Add(new TbMp { Ma = "DEN", X = i * 3 - 1.85, Y = 1.15 });
            }
            byte[] nho = AnhMoPhong.Png(n); if (!string.IsNullOrEmpty(dir)) File.WriteAllBytes(Path.Combine(dir, "mp_phong_nho.png"), nho);
            for (int i = 1; i < 6; i++) n.Kq[i].Nhan = "";               // không ghi tên năm kho: ảnh không có dòng kê
            using (MemoryStream m1 = new MemoryStream(nho)) using (Bitmap a1 = new Bitmap(m1)) using (MemoryStream m2 = new MemoryStream(AnhMoPhong.Png(n))) using (Bitmap a2 = new Bitmap(m2))
                k.Dung("MP-A phòng nhỏ có đèn giữa phòng: vẫn có số và dòng kê", a1.Height > a2.Height + 20, a2.Height + " -> " + a1.Height);
            // Nhà dài 160 m, phòng 1 x 1 m ở đầu phải: tl = 1560 / 161,2 = 9,7 px/m, tâm phòng cách mép hình 1,1 m = 10,6 px, chữ "P1" rộng khoảng 34 px ⇒ đặt giữa phòng là bị xén. Mép hình ở x = 1580
            BanDoMp e = new BanDoMp { Ten = "SÁT MÉP", Mb = new MatBangMp(), Thang = b.Thang };
            foreach (PhongMp p in new PhongMp[] { P("PHÒNG LỚN", Hcn(0, 0, 159, 30)), P("KHO SÁT MÉP", Hcn(159, 14, 160, 15)) }) { e.Mb.Phong.Add(p); LuoiDiem l = new LuoiDiem(p, 0.25); e.Kq.Add(new KqPhongMp { Luoi = l, Gia = l.Tinh((x, y) => 3) }); }
            byte[] mep = AnhMoPhong.Png(e); if (!string.IsNullOrEmpty(dir)) File.WriteAllBytes(Path.Combine(dir, "mp_sat_mep.png"), mep);
            using (MemoryStream ms = new MemoryStream(mep)) using (Bitmap a = new Bitmap(ms))
            {
                int den = 0; for (int y = 60; y < a.Height; y++) for (int x = 1576; x < 1580; x++) if (a.GetPixel(x, y).GetBrightness() < 0.4) den++;
                k.Dung("MP-A nhãn phòng sát mép ảnh không bị xén", den == 0, den + " điểm đen ở mép");
            }
            using (MemoryStream ms = new MemoryStream(png)) using (Bitmap a = new Bitmap(ms))
            {
                HashSet<int> mau = new HashSet<int>();
                for (int y = 0; y < a.Height; y += 3) for (int x = 0; x < a.Width; x += 3) mau.Add(a.GetPixel(x, y).ToArgb());
                k.Dung("MP-A ảnh 1600 px, đủ năm bậc màu và màu tường", a.Width == 1600 && a.Height <= 2300 && b.Thang.Mau.All(m => mau.Contains(m.ToArgb())) && mau.Contains(Color.FromArgb(85, 85, 85).ToArgb()), a.Width + "x" + a.Height);
            }
        }
    }
}
