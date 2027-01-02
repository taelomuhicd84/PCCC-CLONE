// Thu13_Tuyen.cs — phép tính 13 (hút khói): dựng cây ống, đề xuất tuyến. Đặt THU_ANH=<thư mục đã có> thì ghi PNG từng tuyến đề xuất để xem.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;

public class Thu13_Tuyen
{
    public static void Chay(ThuKiem k)
    {
        TangHam(k);
        Cung(k);
        LoiTuyen(k);
        Nhan(k);
        DeXuat(k);
    }

    // ---- dựng hình thử ----
    static List<double[]> D(params double[] xy) { List<double[]> d = new List<double[]>(); for (int i = 0; i < xy.Length; i += 2) d.Add(new double[] { xy[i], xy[i + 1] }); return d; }
    static List<double[]> Hcn(double x, double y, double w, double h) { return D(x, y, x + w, y, x + w, y + h, x, y + h); }
    static ThoHk Tho(double[] quat, double[] mieng, params List<double[]>[] ong)
    {
        ThoHk t = new ThoHk { Quat = quat, Ong = ong.ToList() };
        foreach (double[] m in D(mieng)) t.Mieng.Add(new MiengHk { X = m[0], Y = m[1], Rong = 400, Cao = 200 });
        return t;
    }
    static VungHk Vung(string ten, int soMieng, List<double[]> bien, params List<double[]>[] lo)
    {
        VungHk v = new VungHk { Bien = bien, Lo = lo.ToList(), SoMieng = soMieng };
        v.A = DienTich(bien) - lo.Sum(l => DienTich(l));
        v.Ts = ThamSoHk.TaoVung(ten, v.A);
        return v;
    }
    static double DienTich(List<double[]> d) { double s = 0; for (int i = 0, j = d.Count - 1; i < d.Count; j = i++) s += d[j][0] * d[i][1] - d[i][0] * d[j][1]; return Math.Abs(s) / 2; }

    /// Cây viết thành chữ, không phụ thuộc thứ tự nút: chiều dài, góc rẽ, số miệng của từng nút.
    static string Cay(TuyenHk t, int i)
    {
        if (t.Loi.Count > 0) return "LOI " + t.Loi[0].Chu;
        List<string> con = t.Con(i).ConvertAll(c => Cay(t, c));
        con.Sort(string.CompareOrdinal);
        return "(" + t.Nut[i].L.ToString("0.00", CultureInfo.InvariantCulture) + " " + Math.Round(t.GocRe(i)) + " m" + t.Nut[i].Mieng.Count + string.Concat(con) + ")";
    }

    static List<double[]> ONG_HAM() { return D(0, 0, 1.398, 0, 1.398, 2.682, 10.475, 2.682); }
    static ThoHk Ham(params List<double[]>[] ong) { return Tho(new double[] { 10.475, 2.682 }, new double[] { 0, 0, 3.011, 2.682, 8.015, 2.682 }, ong); }
    static ThoHk Doi(ThoHk t, Func<double[], double[]> f)
    {
        ThoHk r = new ThoHk { Quat = f(t.Quat), Ong = t.Ong.ConvertAll(p => p.ConvertAll(q => f(q))) };
        foreach (MiengHk m in t.Mieng) { double[] p = f(new double[] { m.X, m.Y }); r.Mieng.Add(new MiengHk { X = p[0], Y = p[1], Rong = m.Rong, Cao = m.Cao, Vung = m.Vung }); }
        return r;
    }
    static Func<double[], double[]> Xoay(double doGoc) { double c = Math.Cos(doGoc * Math.PI / 180), s = Math.Sin(doGoc * Math.PI / 180); return p => new double[] { p[0] * c - p[1] * s, p[0] * s + p[1] * c }; }

    static void TangHam(ThuKiem k)
    {
        TuyenHk t = DungTuyenHk.Dung(Ham(ONG_HAM()), new List<VungHk>());
        string mong = "(0.00 0 m0(2.46 0 m1(5.00 0 m1(1.61 0 m0(2.68 90 m0(1.40 90 m1))))))";
        k.Chu("HK-CAY tầng hầm", Cay(t, 0), mong);
        k.Dung("HK-CAY tầng hầm: không lưu ý, không vùng", t.LuuY.Count == 0 && t.Mieng.TrueForAll(m => m.Vung == -1), string.Join("; ", t.LuuY.ToArray()));
        k.Dung("HK-CAY cha đứng trước con", Enumerable.Range(1, t.Nut.Count - 1).All(i => t.Nut[i].Cha < i && t.Nut[i].Cha >= 0));

        List<double[]> o = ONG_HAM(), nguoc = ONG_HAM(); nguoc.Reverse();
        ThoHk dao = Ham(nguoc); dao.Mieng.Reverse();
        Action<string, ThoHk> nhu = delegate(string ten, ThoHk h) { k.Chu("HK-CAY " + ten, Cay(DungTuyenHk.Dung(h, null), 0), mong); };
        nhu("đảo thứ tự, chiều", dao);
        nhu("tách thành Line", Ham(D(1.398, 2.682, 1.398, 0), D(10.475, 2.682, 1.398, 2.682), D(0, 0, 1.398, 0)));
        nhu("COPY đè", Ham(ONG_HAM(), nguoc));
        nhu("chồng một phần", Ham(D(0, 0, 1.398, 0, 1.398, 2.682, 6, 2.682), D(4, 2.682, 10.475, 2.682)));
        nhu("xoay 30°", Doi(Ham(ONG_HAM()), Xoay(30)));
        nhu("gương", Doi(Ham(ONG_HAM()), p => new double[] { -p[0], p[1] }));
        nhu("dời 2.000 km rồi trừ gốc", Doi(Doi(Ham(ONG_HAM()), p => new double[] { p[0] + 2e6, p[1] - 2e6 }), p => new double[] { p[0] - 2e6, p[1] + 2e6 }));
        nhu("hở 0,1 m", Ham(D(0, 0, 1.398, 0, 1.398, 2.682, 5, 2.682), D(5.1, 2.682, 10.475, 2.682)));
        k.Dung("HK-CAY hở 0,1 m có lưu ý", DungTuyenHk.Dung(Ham(D(0, 0, 1.398, 0, 1.398, 2.682, 5, 2.682), D(5.1, 2.682, 10.475, 2.682)), null).LuuY.Exists(s => s == "đã nối chỗ hở 0,10 m"));
        double b = Math.Tan(Math.PI / 8);
        nhu("góc bo 0,4", Ham(DungTuyenHk.DuoiCung(new List<double[]> { new double[] { 0, 0, 0 }, new double[] { 0.998, 0, b }, new double[] { 1.398, 0.4, 0 }, new double[] { 1.398, 2.282, -b }, new double[] { 1.798, 2.682, 0 }, new double[] { 10.475, 2.682, 0 } })));
    }

    static void Cung(ThuKiem k)
    {
        List<double[]> d = DungTuyenHk.DuoiCung(new List<double[]> { new double[] { 0, 0, 1 }, new double[] { 2, 0, 0 } });
        k.Dung("HK-CUNG nửa vòng tròn thành chữ U 4 đỉnh", d.Count == 4 && Gan(d[1], 0, -1) && Gan(d[2], 2, -1), string.Join(" ", d.Select(p => p[0] + ";" + p[1]).ToArray()));
    }
    static bool Gan(double[] p, double x, double y) { return Math.Abs(p[0] - x) < 1e-9 && Math.Abs(p[1] - y) < 1e-9; }

    static void LoiTuyen(ThuKiem k)
    {
        Action<string, TuyenHk, string, double, double> loi = delegate(string ten, TuyenHk t, string chu, double x, double y)
        {
            k.Dung("HK-LOI " + ten, t.Loi.Count == 1 && t.Loi[0].Chu.Contains(chu) && Math.Abs(t.Loi[0].X - x) < 1e-6 && Math.Abs(t.Loi[0].Y - y) < 1e-6,
                string.Join(" | ", t.Loi.Select(l => l.Chu + " tại " + l.X + ";" + l.Y).ToArray()));
        };
        double[] q0 = { 0, 0 };
        List<double[]> ong = D(0, 0, 10, 0);
        loi("vòng kín", DungTuyenHk.Dung(Tho(q0, new double[] { 14, 0 }, D(0, 0, 5, 0, 5, 5, 10, 5, 10, 0, 5, 0), D(10, 0, 14, 0)), null), "vòng kín", 10, 5);
        loi("miệng cách 1,2 m", DungTuyenHk.Dung(Tho(q0, new double[] { 10, 0, 5, 1.2 }, ong), null), "cách tim ống 1,20 m", 5, 1.2);
        loi("cụm rời hở 0,35 m", DungTuyenHk.Dung(Tho(q0, new double[] { 5, 0, 14, 0 }, ong, D(10.35, 0, 14, 0)), null), "chưa thông về quạt", 14, 0);
        loi("quạt cách 1,5 m", DungTuyenHk.Dung(Tho(new double[] { -1.5, 0 }, new double[] { 10, 0 }, ong), null), "quạt chưa nối ống, hở 1,50 m", -1.5, 0);
        foreach (double ho in new double[] { 0.2, 0.9 })
        {
            TuyenHk c = DungTuyenHk.Dung(Tho(new double[] { -ho, 0 }, new double[] { 10, 0 }, ong), null);
            k.Dung("HK-CAY quạt hở ống " + ho + " m: coi là nối, quá 0,2 m thì nói", c.Loi.Count == 0 && c.LuuY.Exists(delegate(string s) { return s.StartsWith("quạt cách ống 0,90 m"); }) == ho > 0.2, string.Join(" | ", c.LuuY.ToArray()));
        }
        List<VungHk> hai = new List<VungHk> { Vung("A", 1, Hcn(0, -2, 4, 4)), Vung("B", 1, Hcn(12, -2, 4, 4)) };
        loi("miệng ngoài hai vùng", DungTuyenHk.Dung(Tho(q0, new double[] { 3, 0, 8, 0, 11.6, 0 }, D(0, 0, 11.6, 0)), hai), "không thuộc vùng nào", 8, 0);
        TuyenHk v = DungTuyenHk.Dung(Tho(q0, new double[] { 3, 0, 11.6, 0 }, D(0, 0, 11.6, 0)), hai);
        k.Dung("HK-CAY vùng của miệng, sát ranh 0,4 m vẫn nhận", v.Loi.Count == 0 && v.Mieng[0].Vung == 0 && v.Mieng[1].Vung == 1);
        List<VungHk> motVung = new List<VungHk> { hai[0] };
        loi("một vùng, miệng cách ranh 6 m", DungTuyenHk.Dung(Tho(q0, new double[] { 3, 0, 10, 0 }, ong), motVung), "không thuộc vùng nào", 10, 0);
        k.Dung("HK-CAY một vùng, miệng cách ranh 4 m vẫn nhận", DungTuyenHk.Dung(Tho(q0, new double[] { 3, 0, 8, 0 }, ong), motVung).Loi.Count == 0);
        TuyenHk hoLech = DungTuyenHk.Dung(Tho(new double[] { 20, 0.04 }, new double[] { 0, 0 }, D(0, 0, 8, 0), D(8.06, 0.04, 20, 0.04)), null);
        k.Dung("HK-CAY hở 6 cm, lệch tim 4 cm: nối xong vẫn là ống thẳng, không có co giả", hoLech.Loi.Count == 0 && hoLech.Nut.Count == 2, Cay(hoLech, 0));
        loi("chưa có ống", DungTuyenHk.Dung(Tho(q0, new double[] { 1, 1 }), null), "chưa có tim ống", 0, 0);

        TuyenHk t2 = DungTuyenHk.Dung(Tho(q0, new double[] { 10, 0 }, ong, D(5, -3, 5, 3)), null);
        k.Dung("HK-CAY bắt chéo không nối", Cay(t2, 0) == "(0.00 0 m0(10.00 0 m1))" && t2.LuuY.Exists(s => s.Contains("bắt chéo")), Cay(t2, 0) + string.Join("; ", t2.LuuY.ToArray()));
        t2 = DungTuyenHk.Dung(Tho(q0, new double[] { 8, 0 }, ong), null);
        k.Dung("HK-CAY đuôi 2 m bỏ", Cay(t2, 0) == "(0.00 0 m0(8.00 0 m1))" && t2.LuuY.Exists(s => s.Contains("2,00 m đuôi")), Cay(t2, 0) + string.Join("; ", t2.LuuY.ToArray()));
        t2 = DungTuyenHk.Dung(Tho(q0, new double[] { 5, 0.4, 5, -0.4, 10, 0 }, ong), null);
        k.Chu("HK-CAY hai miệng đối diện một nút", Cay(t2, 0), "(0.00 0 m0(5.00 0 m2(5.00 0 m1)))");
        t2 = DungTuyenHk.Dung(Tho(q0, new double[] { 5, 0, 5.02, 0, 10, 0 }, ong), null);
        k.Dung("HK-CAY miệng vẽ trùng bỏ một", t2.Mieng.Count == 2 && t2.LuuY.Count == 1);
        t2 = DungTuyenHk.Dung(Tho(q0, new double[] { 10, 0, 5, 4 }, ong, D(5, 0.15, 5, 4)), null);
        k.Chu("HK-CAY tê hở 0,15 m", Cay(t2, 0), "(0.00 0 m0(5.00 0 m0(4.00 90 m1)(5.00 0 m1)))");
    }

    static void Nhan(ThuKiem k)
    {
        ThoHk h = Ham(ONG_HAM());
        h.Nhan.Add(new NhanHk { X = 5.5, Y = 2.9, Goc = Math.PI, Rong = 600, Cao = 300 });
        h.Nhan.Add(new NhanHk { X = 1.2, Y = 1.3, Goc = Math.PI / 2, Rong = 250, Cao = 200 });
        h.Nhan.Add(new NhanHk { X = 5.5, Y = 6, Goc = 0, Rong = 400, Cao = 200 });
        TuyenHk t = DungTuyenHk.Dung(h, null);
        k.Dung("HK-NHAN gắn đúng đoạn", t.Nut[2].CoTay && t.Nut[2].Rong == 600 && t.Nut[2].Cao == 300 && t.Nut[4].CoTay && t.Nut[4].Rong == 250 && t.Nut.Count(n => n.CoTay) == 2);
        k.Dung("HK-NHAN xa ống thì bỏ, có lưu ý", t.LuuY.Count == 1 && t.LuuY[0].Contains("bỏ nhãn 400x200"));
    }

    // ---- đề xuất tuyến ----
    static void DeXuat(ThuKiem k)
    {
        List<double[]> n0 = Hcn(0, 0, 20, 10);
        ThoHk p = Mot(k, "phong_20x10", 22, 5, 0, Vung("P", 4, n0));
        if (p != null)
        {
            List<double> x = p.Mieng.Select(m => m.X).OrderBy(t => t).ToList();
            k.Dung("HK-DX phòng 20 x 10: một ống thẳng, miệng cách 5 m", p.Ong.Count == 1 && p.Ong[0].Count == 2 && x.Count == 4 && Enumerable.Range(1, 3).All(i => Math.Abs(x[i] - x[i - 1] - 5) <= 0.26));
        }
        Mot(k, "phong_30x12_quat_lech", 32, 6.4, 0, Vung("P", 4, Hcn(0, 0, 30, 12)));
        Mot(k, "L", 22, 2.5, 1, Vung("L", 3, D(0, 0, 20, 0, 20, 5, 5, 5, 5, 20, 0, 20)));
        Mot(k, "T", 10, -1, 3, Vung("T", 4, D(0, 0, 30, 0, 30, 6, 18, 6, 18, 20, 12, 20, 12, 6, 0, 6)));
        Mot(k, "U", -1.5, 10, 4, Vung("U", 5, D(0, 0, 24, 0, 24, 20, 18, 20, 18, 6, 6, 6, 6, 20, 0, 20)));
        Mot(k, "loi_giua_quat_ngoai", 42, 10, 4, Vung("H", 6, Hcn(0, 0, 40, 20), Hcn(16, 6, 8, 8)));
        Mot(k, "loi_giua_quat_trong_loi", 20, 10, 5, Vung("H", 6, Hcn(0, 0, 40, 20), Hcn(16, 6, 8, 8)));
        Mot(k, "vuong_40x40", 42, 20, 4, Vung("H", 6, Hcn(0, 0, 40, 40)));
        Mot(k, "hai_phong", 26, 4, 4, Vung("P1", 2, Hcn(0, 0, 12, 8)), Vung("P2", 2, Hcn(12.2, 0, 12, 8)));
        Mot(k, "hanh_lang_40", 42, 0.75, 0, Vung("HÀNH LANG", 1, Hcn(0, 0, 40, 1.5)));
        ThoHk hl = Mot(k, "hanh_lang_100", 102, 0.75, 0, Vung("HÀNH LANG", 1, Hcn(0, 0, 100, 1.5)));
        k.Dung("HK-DX hành lang 100 m: 3 miệng", hl != null && hl.Mieng.Count == 3);
        // Hành lang chữ L đọc từ bản vẽ: nhánh xiên 3°, chỗ gấp rộng; nhánh ngang từng bị bỏ trống
        ThoHk chuL = Mot(k, "hành lang chữ L nhánh xiên", 16.83, 11.78, 6, Vung("HÀNH LANG", 4, D(8.25, 2.15, 8.25, 2.325, 19.805, 2.326, 19.649, 5.149, 18.521, 14.677, 16.62, 14.571, 17.118, 8.05, 17.4, 8.05, 17.4, 3.95, 10.5, 3.95, 10.5, 4.05, 10.4, 4.05, 10.4, 4.35, 8.6, 4.35, 8.25, 3.95, 0, 3.95, 0, 2.15, 6.05, 2.15, 6.05, 2.326, 6.4, 2.326, 6.4, 2.15, 6.2, 2.15, 6.2, 0, 10.861, 0, 10.861, 2.15)));
        k.Dung("  không phần nào bị bỏ trống", chuL != null && chuL.Sot.Count == 0, chuL == null ? "" : string.Join(" ", chuL.Sot.Select(s => s[1].ToString("0.0") + "@" + s[2].ToString("0.0") + ";" + s[3].ToString("0.0")).ToArray()));
        k.Dung("  cả hai nhánh đều có miệng", chuL != null && chuL.Mieng.Exists(m => m.X < 8) && chuL.Mieng.Exists(m => m.Y > 7), chuL == null ? "" : string.Join(" ", chuL.Mieng.Select(m => m.X.ToString("0.0") + ";" + m.Y.ToString("0.0")).ToArray()));
        // gõ 1 miệng thì chỉ một trục, nhánh kia của chữ L bỏ trống: phải báo đúng diện tích, kèm điểm nằm trong nhánh đó
        VungHk go1 = Vung("HÀNH LANG", 1, D(0, 0, 30, 0, 30, 2, 2, 2, 2, 20, 0, 20)); ThamSo vn1 = Hk.Tim(go1.Ts, "HK_VN"); vn1.GiaTri = "1"; vn1.Nguon = NguonSo.Nhap;
        ThoHk bo = DeXuatHk.Tao(new List<VungHk> { go1 }, new double[] { 31, 1 }, 0.5, new List<string>(), new List<string>());
        k.Dung("HK-DX nhánh không trục nào phủ: báo một chỗ sót, đúng nhánh, 30 tới 40 m²", bo != null && bo.Sot.Count == 1 && bo.Sot[0][1] > 30 && bo.Sot[0][1] < 40 && bo.Sot[0][2] < 2 && bo.Sot[0][3] > 5, bo == null ? "" : string.Join(" ", bo.Sot.Select(s => s[1].ToString("0.0") + "@" + s[2].ToString("0.0") + ";" + s[3].ToString("0.0")).ToArray()));
        Mot(k, "phong_5x4", 6, 2, 1, Vung("P", 2, Hcn(0, 0, 5, 4)));
        Mot(k, "ham_25x40", 9.5, 28, 5, Vung("HẦM XE", 6, D(0, 0, 18, 0, 25, 8, 25, 40, 0, 40), Hcn(8, 16, 6, 8), Hcn(8, 26, 4, 4)));
        Mot(k, "ham_25x40_xoay_guong", 9.5, 28, 5, p1 => Xoay(-12)(new double[] { -p1[0], p1[1] }), Vung("HẦM XE", 6, D(0, 0, 18, 0, 25, 8, 25, 40, 0, 40), Hcn(8, 16, 6, 8), Hcn(8, 26, 4, 4)));
        Mot(k, "tuong_xien", 31, 3, 3, Vung("P", 4, D(0, 0, 30, 0, 30, 14, 12, 17, 0, 12)));
        VungHk[] tang = new VungHk[7];
        for (int i = 0; i < 6; i++) tang[i] = Vung("P" + i, 1, Hcn(i % 3 * 12, i < 3 ? 0 : 10, 11.8, i < 3 ? 7.8 : 9));
        tang[6] = Vung("HÀNH LANG", 1, Hcn(0, 8, 35.8, 1.8));
        Mot(k, "tang_6_phong_hanh_lang", 37.5, 9, 20, tang);
        Mot(k, "xuong_60x30", 62, 12, 0, Vung("XƯỞNG", 8, Hcn(0, 0, 60, 30)));

        ThoHk a = Tao(k, "xoay", 22, 2.5, new VungHk[] { Vung("L", 3, D(0, 0, 20, 0, 20, 5, 5, 5, 5, 20, 0, 20)) }, p1 => p1), b = Mot(k, "L_xoay_30", 22, 2.5, 1, Xoay(30), Vung("L", 3, D(0, 0, 20, 0, 20, 5, 5, 5, 5, 20, 0, 20)));
        k.Dung("HK-DX nhà xoay 30° ra cùng tuyến", a != null && b != null && Math.Abs(Dai(a) - Dai(b)) <= 0.5 && a.Mieng.Count == b.Mieng.Count);

        VungHk go = Vung("P", 1, Hcn(0, 0, 40, 40)); ThamSo vn = Hk.Tim(go.Ts, "HK_VN"); vn.GiaTri = "1"; vn.Nguon = NguonSo.Nhap;
        ThoHk mot = Mot(k, "go_1_mieng", 42, 20, 0, go);
        k.Dung("HK-DX gõ 1 miệng thì chỉ 1 miệng, giữa phòng", mot != null && mot.Mieng.Count == 1 && Math.Abs(mot.Mieng[0].X - 20) < 0.3);
        Mot(k, "quat_tren_truc", 12, 6, 0, Vung("P", 4, Hcn(0, 0, 30, 12)));
        Mot(k, "hep_0,7", 11, 0.35, 0, Vung("KHE", 1, Hcn(0, 0, 10, 0.7)));
        ThoHk vong = DeXuatHk.Tao(new List<VungHk> { Vung("HÀNH LANG", 3, D(0, 0, 19.8, 0, 19.8, 7.2, 33, 7.2, 33, 9, 0, 9), D(1.8, 1.8, 17.1, 1.8, 17.1, 7.2, 1.8, 7.2)) }, new double[] { 19.8, 1.8 }, 0.85, new List<string>(), new List<string>());
        List<double[]> dinh = vong == null ? new List<double[]>() : vong.Ong.SelectMany(o => o).ToList();
        double ganNhat = dinh.SelectMany(p1 => dinh.Select(p2 => Math.Sqrt((p1[0] - p2[0]) * (p1[0] - p2[0]) + (p1[1] - p2[1]) * (p1[1] - p2[1])))).Where(x => x > 1e-3).DefaultIfEmpty(0).Min();
        k.Dung("HK-DX ống 850 trong hành lang vòng: hai chỗ rẽ cách nhau từ 1 m, đủ chỗ cho hai phụ kiện", ganNhat >= 0.99, ganNhat.ToString("0.###"));
        // Phòng một miệng, quạt lệch tâm phòng: miệng vào thẳng tim ống, không có nhánh cụt ngắn dưới 1 m
        List<string> cutLoi = new List<string>();
        foreach (double lech in new double[] { -0.75, -0.5, -0.25, 0, 0.25, 0.5 })
        {
            ThoHk cutM = DeXuatHk.Tao(new List<VungHk> { Vung("KHO", 1, n0) }, new double[] { 10 + lech, 0 }, 1.35, new List<string>(), new List<string>());
            if (cutM == null || cutM.Mieng.Count != 1 || cutM.Ong.Count != 1 || cutM.Ong[0].Count != 2 || Math.Abs(cutM.Mieng[0].X - 10 - lech) > 1e-6) cutLoi.Add(lech + ": " + (cutM == null ? "null" : cutM.Ong.Count + " ống, " + cutM.Ong[0].Count + " đỉnh"));
        }
        k.Dung("HK9 miệng đơn lệch tim ống dưới 1 m: nằm thẳng trên ống, không nhánh cụt", cutLoi.Count == 0, string.Join("; ", cutLoi.ToArray()));
        // Quạt ở tường bên nhánh đứng hành lang chữ L, trục ống chỉ cách quạt 0,9 m: miệng từng nằm ngay dưới hộp quạt
        VungHk canh = Vung("HÀNH LANG", 4, D(0, 0, 19.2, 0, 19.2, 14, 17.4, 14, 17.4, 1.8, 0, 1.8));
        List<string> satLoi = new List<string>();
        for (int lan = 0; lan < 76; lan++)
        {
            double yq = 4 + lan % 19 * 0.5; int soM = 3 + lan / 19; canh.SoMieng = soM;
            ThoHk sat = DeXuatHk.Tao(new List<VungHk> { canh }, new double[] { 17.4, yq }, 1.05, new List<string>(), new List<string>());
            List<double[]> dinhSat = sat == null ? new List<double[]>() : sat.Ong.SelectMany(o => o).Concat(sat.Mieng.Select(m => new double[] { m.X, m.Y })).ToList();
            double ganQuat = sat == null ? 0 : sat.Mieng.Min(m => DungTuyenHk.Cach(m.X, m.Y, 17.4, yq)), ganNut = dinhSat.SelectMany(a1 => dinhSat.Select(a2 => DungTuyenHk.Cach(a1[0], a1[1], a2[0], a2[1]))).Where(x => x > 1e-3).DefaultIfEmpty(0).Min();
            if (sat == null || sat.Mieng.Count != soM || ganQuat < 2.3 || ganNut < 0.74) satLoi.Add(soM + " miệng, quạt y = " + yq + ": miệng cách quạt " + ganQuat.ToString("0.##") + ", hai nút cách " + ganNut.ToString("0.##") + " [" + string.Join(" ", dinhSat.Select(a1 => a1[0].ToString("0.00") + ";" + a1[1].ToString("0.00")).ToArray()) + "]");
        }
        k.Dung("HK-DX miệng cách quạt 2,5 m (bớt tới 0,2 m khi phải dời khỏi tê), không nút nào cách nhau dưới 0,75 m, 3 tới 6 miệng, quạt ở 19 chỗ dọc nhánh đứng", satLoi.Count == 0, string.Join("; ", satLoi.ToArray()));
        foreach (double yq in new double[] { 6, 7, 8, 9 })
        {
            ThoHk motBen = DeXuatHk.Tao(new List<VungHk> { Vung("HÀNH LANG", 4, D(0, 0, 32, 0, 32, 14, 30.2, 14, 30.2, 1.8, 0, 1.8)) }, new double[] { 30.2, yq }, 1.05, new List<string>(), new List<string>());
            k.Dung("HK-DX nhánh đứng có một miệng, quạt y = " + yq + ": miệng ở phía các miệng còn lại, ống vào quạt không thành chạc ba", motBen != null && motBen.Mieng.Count(m => m.Y > 2) == 1 && motBen.Mieng.TrueForAll(m => m.Y < yq), motBen == null ? "" : string.Join(" ", motBen.Mieng.Select(m => m.X.ToString("0.00") + ";" + m.Y.ToString("0.00")).ToArray()));
        }
        NhanhHep(k);
        NgauNhien(k);

        List<string> loi = new List<string>();
        DeXuatHk.Tao(new List<VungHk> { Vung("P", 1, Hcn(0, 0, 10, 10)) }, new double[] { 5000, 5000 }, 0.5, loi, new List<string>());
        k.Dung("HK-DX quạt cách 5 km: báo, không vẽ", loi.Count == 1 && loi[0].Contains("quá xa nhau"));
        System.Diagnostics.Stopwatch dongHo = System.Diagnostics.Stopwatch.StartNew();
        VungHk lon = Vung("LỚN", 20, Hcn(0, 0, 96, 96));
        k.Dung("HK-DX lưới gần trần 160.000 ô", Mot(k, "lon_96x96", 97, 48, 6, lon) != null);
        Console.WriteLine("      hai lượt đề xuất lưới lớn: " + dongHo.ElapsedMilliseconds + " ms");
        k.Dung("HK-DX lưới lớn dưới 3 giây một lượt", dongHo.ElapsedMilliseconds < 6000);
    }

    /// Hành lang gấp khúc, vòng kín rộng 1,5 tới 3 m: không chỗ nào xa miệng quá 15 m (đường chim bay), số miệng đủ theo QCVN 06 D.6.
    static void NhanhHep(ThuKiem k)
    {
        foreach (double w in new double[] { 1.5, 2, 3 })
        {
            Phu(k, "hl_L_" + w, 42, w / 2, w, D(0, 0, 40, 0, 40, w, w, w, w, 30, 0, 30));
            Phu(k, "hl_T_" + w, 20, -2, w, D(0, 0, 40, 0, 40, w, 20 + w / 2, w, 20 + w / 2, 25, 20 - w / 2, 25, 20 - w / 2, w, 0, w));
            Phu(k, "hl_U_" + w, -2, 1, w, D(0, 0, 40, 0, 40, 25, 40 - w, 25, 40 - w, w, w, w, w, 25, 0, 25));
            Phu(k, "hl_vong_" + w, 42, 12, w, Hcn(0, 0, 40, 25), Hcn(w, w, 40 - 2 * w, 25 - 2 * w));
        }
    }
    static void Phu(ThuKiem k, string ten, double qx, double qy, double w, List<double[]> bien, params List<double[]>[] lo)
    {
        VungHk v = Vung("HÀNH LANG", 1, bien, lo); ThamSo loai = Hk.Tim(v.Ts, "HK_VLOAI"); loai.GiaTri = Hk.LOAI_VUNG[Hk.LOAI_CONG_CONG];
        ThoHk t = Mot(k, ten, qx, qy, 12, v);
        if (t == null) return;
        double xa = 0;
        for (double x = 0.25; x < 40; x += 0.5) for (double y = 0.25; y < 30; y += 0.5) if (DungTuyenHk.TrongVung(v, x, y)) xa = Math.Max(xa, t.Mieng.Min(m => Math.Sqrt((m.X - x) * (m.X - x) + (m.Y - y) * (m.Y - y))));
        double dai = v.A / w; int can = (int)Math.Ceiling(dai / (lo.Length > 0 ? 20 : 30) - 1e-6);
        k.Dung("HK-DX " + ten + ": phủ hết, từ " + can + " miệng", xa <= 15 && t.Mieng.Count >= can, "xa nhất " + xa.ToString("0.0") + " m, " + t.Mieng.Count + " miệng");
    }

    /// 40 phòng ngẫu nhiên (hạt cố định): cắt góc, có lõi, xoay, quạt đặt bất kỳ; phải luôn dựng được cây vuông góc đủ miệng.
    static void NgauNhien(ThuKiem k)
    {
        Random r = new Random(13); List<string> hong = new List<string>();
        for (int lan = 0; lan < 40; lan++)
        {
            double w = 8 + r.Next(30), h = 6 + r.Next(24), a = w * 0.3 * r.NextDouble(), b = h * 0.4 * r.NextDouble();
            List<List<double[]>> lo = new List<List<double[]>>();
            if (r.Next(2) == 0) lo.Add(Hcn(w * 0.4, h * 0.35, w * 0.2, h * 0.3));
            Func<double[], double[]> f = Xoay(r.Next(180));
            List<double[]> bien = r.Next(2) == 0 ? D(0, 0, w - a, 0, w, b, w, h, 0, h) : D(0, 0, w - a, 0, w - a, b, w, b, w, h, 0, h);
            VungHk v = Vung("P", 1 + r.Next(6), bien.ConvertAll(p => f(p)), lo.Select(l => l.ConvertAll(p => f(p))).ToArray());
            List<string> loi = new List<string>();
            ThoHk t = DeXuatHk.Tao(new List<VungHk> { v }, f(new double[] { -2 + r.NextDouble() * (w + 4), -2 + r.NextDouble() * (h + 4) }), 0.4, loi, new List<string>());
            TuyenHk c = t == null ? null : DungTuyenHk.Dung(t, null);
            if (c == null || t.Mieng.Count < v.SoMieng || !Enumerable.Range(1, c.Nut.Count - 1).All(i => c.GocRe(i) < 0.01 || Math.Abs(c.GocRe(i) - 90) < 0.01)) hong.Add(lan + ": " + string.Join(";", loi.ToArray()));
        }
        k.Dung("HK-DX 40 phòng ngẫu nhiên đều dựng được", hong.Count == 0, string.Join(" | ", hong.ToArray()));
    }

    static double Dai(ThoHk t) { return t.Ong.Sum(o => Enumerable.Range(1, o.Count - 1).Sum(i => Math.Sqrt((o[i][0] - o[i - 1][0]) * (o[i][0] - o[i - 1][0]) + (o[i][1] - o[i - 1][1]) * (o[i][1] - o[i - 1][1])))); }

    static ThoHk Tao(ThuKiem k, string ten, double qx, double qy, VungHk[] vung, Func<double[], double[]> f)
    {
        foreach (VungHk v in vung) { v.Bien = v.Bien.ConvertAll(p => f(p)); v.Lo = v.Lo.ConvertAll(l => l.ConvertAll(p => f(p))); }
        List<string> loi = new List<string>(), luuY = new List<string>();
        ThoHk t = DeXuatHk.Tao(vung.ToList(), f(new double[] { qx, qy }), 0.6, loi, luuY);
        k.Dung("HK-DX " + ten + ": có tuyến", t != null && loi.Count == 0, string.Join("; ", loi.ToArray()));
        if (luuY.Count > 0) Console.WriteLine("      lưu ý: " + string.Join("; ", luuY.ToArray()));
        return t;
    }

    static ThoHk Mot(ThuKiem k, string ten, double qx, double qy, int reToiDa, params VungHk[] vung) { return Mot(k, ten, qx, qy, reToiDa, p => p, vung); }

    /// Một hình: dựng lại không lỗi, đủ miệng, miệng trong vùng, mọi góc 90°, không quá số chỗ rẽ (co + nhánh), chạy lại y nguyên; ghi PNG.
    static ThoHk Mot(ThuKiem k, string ten, double qx, double qy, int reToiDa, Func<double[], double[]> f, params VungHk[] vung)
    {
        ThoHk t = Tao(k, ten, qx, qy, vung, f);
        if (t == null) return null;
        Anh(ten, vung, t);
        TuyenHk c = DungTuyenHk.Dung(t, vung.ToList());
        List<double> goc = Enumerable.Range(1, c.Nut.Count - 1).Select(i => c.GocRe(i)).Where(g => g > 1).ToList();
        k.Dung("HK-DX " + ten + ": đủ miệng, trong vùng", c.Loi.Count == 0 && c.Mieng.Count == t.Mieng.Count && t.Mieng.Count >= vung.Sum(v => v.SoMieng)
            && t.Mieng.TrueForAll(m => DungTuyenHk.TrongVung(vung[m.Vung], m.X, m.Y)), t.Mieng.Count + " miệng; " + string.Join("; ", c.Loi.Select(l => l.Chu).ToArray()));
        k.Dung("HK-DX " + ten + ": góc 90°, tối đa " + reToiDa + " chỗ rẽ", goc.TrueForAll(g => Math.Abs(g - 90) <= 0.01) && goc.Count <= reToiDa, goc.Count + " chỗ rẽ, dài " + Dai(t).ToString("0.00"));
        List<string> bo = new List<string>();
        ThoHk l2 = DeXuatHk.Tao(vung.ToList(), f(new double[] { qx, qy }), 0.6, bo, bo);
        k.Chu("HK-DX " + ten + ": chạy lại y nguyên", In(l2), In(t));
        return t;
    }
    static string In(ThoHk t) { return string.Join("/", t.Ong.Select(o => string.Join(" ", o.Select(p => p[0].ToString("R") + ";" + p[1].ToString("R")).ToArray())).ToArray()) + string.Concat(t.Mieng.Select(m => "|" + m.X + ";" + m.Y).ToArray()); }

    static void Anh(string ten, VungHk[] vung, ThoHk t)
    {
        string thuMuc = Environment.GetEnvironmentVariable("THU_ANH");
        if (string.IsNullOrEmpty(thuMuc)) return;
        HinhPhang h = new HinhPhang();
        h.Lop["vung"] = new LopPhang { Mau = 8 }; h.Lop["lo"] = new LopPhang { Mau = 8, Dut = true }; h.Lop["ong"] = new LopPhang { Mau = 1, Net = 50 }; h.Lop["mieng"] = new LopPhang { Mau = 5, Net = 30 }; h.Lop["quat"] = new LopPhang { Mau = 3, Net = 50 };
        foreach (VungHk v in vung)
        {
            h.Net.Add(new NetPhang { Dinh = v.Bien, Kin = true, Lop = "vung" });
            foreach (List<double[]> l in v.Lo) h.Net.Add(new NetPhang { Dinh = l, Kin = true, Lop = "lo" });
        }
        foreach (List<double[]> o in t.Ong) h.Net.Add(new NetPhang { Dinh = o, Lop = "ong" });
        foreach (MiengHk m in t.Mieng) h.Net.Add(new NetPhang { Dinh = Hcn(m.X - 0.35, m.Y - 0.35, 0.7, 0.7), Kin = true, Lop = "mieng" });
        h.Net.Add(new NetPhang { Dinh = new List<double[]> { new double[] { t.Quat[0] - 0.6, t.Quat[1], 1 }, new double[] { t.Quat[0] + 0.6, t.Quat[1], 1 } }, Kin = true, Lop = "quat" });
        File.WriteAllBytes(Path.Combine(thuMuc, ten + ".png"), VeGdi.Png(h, 700, 700));
    }
}
