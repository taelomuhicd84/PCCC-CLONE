// Thu13_TuDong.cs — phép tính 13, lượt tự động từ vùng: xét D.2, D.3, tách hệ, chọn chỗ quạt, lưu nhiều hệ, bảng tổng hợp. Lưu lượng mong đợi: tính tay.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;

public class Thu13_TuDong
{
    const string CO = "CÓ", KHONG = "KHÔNG", CO_XEM = "CÓ, xem lại", KHONG_XEM = "KHÔNG, xem lại";

    public static void Chay(ThuKiem k)
    {
        k.CoMien("HK-TD ô công trình", ThamSoHk.TaoCongTrinh());
        try { HanhLang(k); Phong(k); TenPhong(k); NguoiDung(k); LuuLuong(k); UocNgoai(k); TachHe(k); NhieuChu(k); DauPhun(k); NhieuTang(k); ChonQuat(k); NhieuHe(k); TongHop(k); VungKhoi(k); }
        finally { Moi(); PhienHutKhoi.BanVe = ""; }
    }

    // ---- trợ giúp ----
    /// Sang bản vẽ khác: phiên và mọi hệ đã lưu phải trống.
    static void Moi() { PhienHutKhoi.BanVe = "truoc.dwg"; PhienHutKhoi.DatVung("a.dwg", new List<VungHk>(), null); PhienHutKhoi.LuuY.Clear(); }
    static void Go(List<ThamSo> ds, string ma, string v) { ThamSo t = Hk.Tim(ds, ma); t.GiaTri = v; t.Nguon = NguonSo.Nhap; }
    static void Muc(List<ThamSo> ds, string ma, int i) { Go(ds, ma, Hk.Tim(ds, ma).LuaChon[i]); }
    static List<double[]> Hcn(double x, double y, double rong, double cao) { return new List<double[]> { new double[] { x, y }, new double[] { x + rong, y }, new double[] { x + rong, y + cao }, new double[] { x, y + cao } }; }
    static VungTd Vung(string ten, double x, double y, double rong, double cao, int tang)
    {
        VungHk v = new VungHk { Bien = Hcn(x, y, rong, cao), A = rong * cao };
        v.Ts = ThamSoHk.TaoVung(ten, v.A);
        return new VungTd { V = v, Ten = ten, Tang = tang };
    }
    static VungTd Vung(string ten, double rong, double cao) { return Vung(ten, 0, 0, rong, cao, 1); }
    /// Ô công trình: từng cặp mã, trị; trị dạng "#2" là mục số 2 của hộp chọn.
    static List<ThamSo> Nha(params string[] o)
    {
        List<ThamSo> d = ThamSoHk.TaoCongTrinh();
        for (int i = 0; i < o.Length; i += 2) if (o[i + 1][0] == '#') Muc(d, o[i], int.Parse(o[i + 1].Substring(1))); else Go(d, o[i], o[i + 1]);
        return d;
    }
    static string Kl(VungTd v) { return (v.Hut == VungTd.CO ? CO : KHONG) + (v.XemLai.Length > 0 ? ", xem lại" : ""); }
    static VungTd Ca(ThuKiem k, string ca, VungTd v, List<ThamSo> nha, string mong, string dieu)
    {
        PhanLoaiHk.Xet(new List<VungTd> { v }, nha);
        k.Dung("HK-TD " + ca + ": " + mong + ", " + dieu, Kl(v) == mong && v.Dieu == "QCVN 06 " + dieu && v.LyDo.Length > 0 && v.Bat == (v.Hut == VungTd.CO), Kl(v) + " | " + v.Dieu + " | " + v.LyDo + " | " + v.XemLai);
        return v;
    }
    /// Hành lang vòng khép kín: nửa chu vi ngoài 35 + nửa chu vi lỗ 27,7 = 62,7 m.
    static VungTd Vong(string ten)
    {
        VungTd v = Vung(ten, 20, 15);
        v.V.Lo.Add(Hcn(1.9, 1.75, 16.2, 11.5)); v.V.A = 300 - 16.2 * 11.5;
        return v;
    }

    /// D.7: xưởng 142 x 72 m = 10.224 m² ⇒ 4 vùng khói; cột bước 9 m (x = 8, 17, ... 71; y = 9, 18, ... 63) ⇒ cắt ở trục x = 71, y = 36, mỗi vùng 71 x 36 = 2.556 m².
    static void VungKhoi(ThuKiem k)
    {
        List<double[]> cot = new List<double[]>();
        for (double x = 8; x < 140; x += 9) for (double y = 0.2; y < 72; y += 9) cot.Add(new double[] { x, y });
        VungTd v = Vung("XƯỞNG", 142, 72); v.Bat = true; v.GiapNgoai = true; v.Hut = VungTd.CO;
        v.TuongNgoai.Add(new double[] { 20, 0, 5, 15, 0, 25, 0 }); v.TuongNgoai.Add(new double[] { 120, 72, 5, 115, 72, 125, 72 });
        foreach (double[] c in v.TuongNgoai) v.ChoNgoai.Add(new double[] { c[0], c[1], 8 });
        int so = 0; bool theoCot;
        List<VungTd> d = VungKhoiHk.Chia(v, cot, ref so, out theoCot);
        k.Chu("HK-D7 xưởng 10.224 m²: bốn vùng khói gọn, cắt ở trục cột", d.Count + " " + theoCot + " " + string.Join(" ", d.Select(x => Math.Round(x.V.A) + ":" + x.V.Bien.Max(p => p[0]).ToString("0.0") + ";" + x.V.Bien.Max(p => p[1]).ToString("0.0")).ToArray()), "4 True 2570:71,0;36,2 2542:71,0;72,0 2570:142,0;36,2 2542:142,0;72,0");
        k.Dung("  tổng diện tích giữ nguyên, tường ngoài về đúng vùng, có ranh để vẽ", Math.Abs(d.Sum(x => x.V.A) - 10224) < 0.01 && d[0].TuongNgoai.Count == 1 && d[3].TuongNgoai.Count == 1 && d[1].TuongNgoai.Count == 0 && Math.Abs(d.SelectMany(x => x.DuongCat).Sum(c => Math.Abs(c[0] - c[2]) + Math.Abs(c[1] - c[3])) - 72 - 142) < 0.01);
        k.Chu("  mỗi vùng khói một hệ", string.Join(" ", TachHeHk.Tach(d, null).Select(h => h.Ten + h.Vung.Count).ToArray()), "HK-T1-K-K11 HK-T1-K-K21 HK-T1-K-K31 HK-T1-K-K41");
        so = 0;
        d = VungKhoiHk.Chia(v, new List<double[]>(), ref so, out theoCot);
        k.Dung("  không có cột: chia đều 2.556 m²", d.Count == 4 && !theoCot && d.TrueForAll(x => Math.Abs(x.V.A - 2556) < 0.01));
        so = 0; VungTd nho = Vung("XƯỞNG", 60, 50);
        k.Dung("  đúng 3.000 m²: không chia", VungKhoiHk.Chia(nho, cot, ref so, out theoCot).Count == 1 && so == 0);
        // HK3: tên "HẦM B1" sau khi chia thành "HẦM B1 K1" vẫn là gara (EI 60, đuôi G)
        so = 0; VungTd ham = Vung("HẦM B1", 0, 0, 100, 50, -1); PhanLoaiHk.Xet(new List<VungTd> { ham }, Nha()); ham.Bat = true;
        d = VungKhoiHk.Chia(ham, new List<double[]>(), ref so, out theoCot);
        k.Chu("HK3 gara tên HẦM B1 chia vùng khói: vẫn nhận là gara", string.Join(" ", d.Select(x => x.Ten + "=" + PhanLoaiHk.Nhom(x.Ten)).ToArray()) + " " + string.Join(" ", TachHeHk.Tach(d, null).Select(h => h.Ten).ToArray()), "HẦM B1 K1=Gara HẦM B1 K2=Gara HK-H1-G-K1 HK-H1-G-K2");
        // HK14: phòng xoay 30°, có lỗ; ranh chỉ nằm trong phòng, ngoài lỗ
        Func<List<double[]>, double, List<double[]>> xoay = delegate(List<double[]> b, double gr) { double c = Math.Cos(gr), s = Math.Sin(gr); return b.ConvertAll(p => new double[] { p[0] * c - p[1] * s, p[0] * s + p[1] * c }); };
        so = 0; VungTd lo = Vung("KHO", 100, 70); lo.V.Lo.Add(xoay(Hcn(40, 25, 20, 20), Math.PI / 6)); lo.V.Bien = xoay(lo.V.Bien, Math.PI / 6); lo.V.A = 6600;
        d = VungKhoiHk.Chia(lo, new List<double[]>(), ref so, out theoCot);
        Func<VungTd, double[], bool> giua = delegate(VungTd z, double[] c) { return Enumerable.Range(1, 9).All(i => DungTuyenHk.TrongVung(z.V, c[0] + (c[2] - c[0]) * i / 10, c[1] + (c[3] - c[1]) * i / 10)); };
        k.Dung("HK14 phòng xoay 30°, có lỗ: đủ diện tích, mỗi vùng dưới 3.000 m², ranh không chạy qua lỗ", d.Count == 3 && Math.Abs(d.Sum(x => x.V.A) - 6600) < 0.05 && d.TrueForAll(x => x.V.A <= 3000) && d.SelectMany(x => x.DuongCat).Any() && d.SelectMany(x => x.DuongCat).All(c => giua(lo, c)) && !d.Exists(x => VungKhoiHk.Roi(x.V.Bien)), d.Count + " " + string.Join(" ", d.Select(x => x.V.A.ToString("0.0") + "/" + x.DuongCat.Count).ToArray()));
        // Chữ U: cắt ngang hai cánh ra một vùng gồm hai mảng rời: diện tích vẫn đủ, máy biết mà nhắc
        so = 0; VungTd u = Vung("KHO", 10, 10); u.V.Bien = new List<double[]> { new double[] { 0, 0 }, new double[] { 60, 0 }, new double[] { 60, 120 }, new double[] { 40, 120 }, new double[] { 40, 20 }, new double[] { 20, 20 }, new double[] { 20, 120 }, new double[] { 0, 120 } }; u.V.A = 5200;
        List<double[]> cotU = new List<double[]>(); foreach (double x in new double[] { 5, 15, 45, 55 }) cotU.Add(new double[] { x, 55 });
        d = VungKhoiHk.Chia(u, cotU, ref so, out theoCot);
        k.Dung("  phòng chữ U: đủ diện tích, ranh nằm trong phòng", d.Count == 2 && Math.Abs(d.Sum(x => x.V.A) - 5200) < 0.05 && d.SelectMany(x => x.DuongCat).All(c => giua(u, c)), d.Count + " " + string.Join(" ", d.Select(x => x.V.A.ToString("0.0")).ToArray()));
        k.Chu("  vùng khói gồm hai mảng rời thì nhận ra, chữ L, chữ nhật thì không", VungKhoiHk.Roi(new List<double[]> { new double[] { 0, 50 }, new double[] { 20, 50 }, new double[] { 40, 50 }, new double[] { 60, 50 }, new double[] { 60, 120 }, new double[] { 40, 120 }, new double[] { 40, 50 }, new double[] { 20, 50 }, new double[] { 20, 120 }, new double[] { 0, 120 } }) + " " + VungKhoiHk.Roi(u.V.Bien) + " " + VungKhoiHk.Roi(Hcn(0, 0, 9, 9)), "True False False");
        // Xưởng 2.556 m²: 600 m² một miệng ⇒ 5 miệng; gara cùng cỡ vẫn theo 5.000 m³/h; nhà sản xuất có phòng không tên ⇒ như xưởng
        Func<string, List<ThamSo>, int> mieng = delegate(string ten, List<ThamSo> nha)
        {
            VungHk h = new VungHk { Bien = Hcn(0, 0, 71, 36), A = 2556 }; h.Ts = ThamSoHk.TaoVung(ten, h.A, nha);
            KqHk q = new KqHk { Ts = ThamSoHk.TaoMacDinh() }; q.Vung.Add(h); LuuLuongHk.Tinh(q); return h.SoMieng;
        };
        k.Chu("HK-D7 số miệng: xưởng, gara, phòng không tên của nhà sản xuất", mieng("XƯỞNG", null) + " " + (mieng("BÃI XE", null) > 10) + " " + mieng("Vùng 1", Nha("HK_NHA", "#4")), "5 True 5");
    }

    static void HanhLang(ThuKiem k)
    {
        List<ThamSo> hai = Nha("HK_TANG", "2");
        VungTd v = Ca(k, "a hành lang vòng 62,7 m, 2 tầng", Vong("HÀNH LANG"), hai, CO, "D.2 c");
        string khoa;
        k.Dung("  dài 62,7 m, vòng khép kín 20 m một miệng ⇒ 4 miệng", Math.Abs(v.Dai - 62.7) < 1e-9 && DungTuyenHk.DaiHanhLang(v.V, out khoa) > 0 && khoa == "hl_mieng_vong" && Math.Ceiling(v.Dai / HangSo.So(PhienHutKhoi.DU_LIEU, khoa)) == 4, v.Dai.ToString());
        Ca(k, "b hành lang 12 m", Vung("HÀNH LANG", 12, 2), hai, KHONG, "D.2 c");
        Ca(k, "b chưa gõ số tầng", Vung("HÀNH LANG", 12, 2), Nha(), KHONG_XEM, "D.2 c");
        Ca(k, "m hành lang đúng 15 m", Vung("HÀNH LANG", 15, 2), hai, KHONG, "D.2 c");
        Ca(k, "hành lang 15,1 m", Vung("HÀNH LANG", 15.1, 2), hai, CO, "D.2 c");
        Ca(k, "hành lang 40 m nhà 1 tầng", Vung("HÀNH LANG", 40, 2), Nha("HK_TANG", "1"), KHONG, "D.2 c");
        Ca(k, "hành lang 40 m có thông gió tự nhiên", Vung("HÀNH LANG", 40, 2), Nha("HK_TANG", "2", "HK_TGTN", "#1"), KHONG, "D.2 c");
        v = Vung("HÀNH LANG", 40, 2); v.GiapNgoai = true;
        Ca(k, "hành lang giáp ngoài, chưa rõ thông gió", v, hai, CO_XEM, "D.2 c");
        // f: 9 tầng ước 27,45 tới 32,05 m, hai bên ngưỡng 28 m
        Ca(k, "f hành lang nhà ở 9 tầng, chưa gõ chiều cao", Vung("HÀNH LANG", 40, 2), Nha("HK_NHA", "#1", "HK_TANG", "9"), CO_XEM, "D.2 a");
        Ca(k, "f nhà ở cao đúng 28 m", Vung("HÀNH LANG", 40, 2), Nha("HK_NHA", "#1", "HK_TANG", "9", "HK_HPCCC", "28"), KHONG, "D.2 c");
        Ca(k, "f nhà ở cao 30 m", Vung("HÀNH LANG", 40, 2), Nha("HK_NHA", "#1", "HK_TANG", "9", "HK_HPCCC", "30"), CO, "D.2 a");
        Ca(k, "nhà 7 tầng chắc dưới 28 m", Vung("HÀNH LANG", 12, 2), Nha("HK_TANG", "7"), KHONG, "D.2 c");
        Ca(k, "nhà 10 tầng chắc trên 28 m", Vung("HÀNH LANG", 12, 2), Nha("HK_TANG", "10"), CO, "D.2 a");
        Ca(k, "k sảnh thang, nhà thấp", Vung("SẢNH THANG MÁY", 5, 4), hai, KHONG, "D.2 a, d");
        Ca(k, "k sảnh thang, nhà trên 28 m", Vung("SẢNH THANG MÁY", 5, 4), Nha("HK_HPCCC", "40"), CO, "D.2 a");
        Ca(k, "k sảnh thang, có buồng thang không nhiễm khói", Vung("sảnh trước thang bộ", 5, 4), Nha("HK_TANG", "2", "HK_THANGN", "#1"), CO, "D.2 d");
        Ca(k, "k sảnh thang ở hầm", Vung("SẢNH THANG MÁY", 0, 0, 5, 4, -1), hai, KHONG_XEM, "D.10 m");
        Ca(k, "hành lang hầm 8 m", Vung("HÀNH LANG", 0, 0, 8, 2, -1), hai, CO_XEM, "D.2 b");
        Ca(k, "ô hầm chọn Không thắng tên mặt bằng", Vung("HÀNH LANG", 0, 0, 8, 2, -1), Nha("HK_TANG", "2", "HK_HAM", "#2"), KHONG, "D.2 c");
        Ca(k, "n trường học 4 tầng, có đầu báo khói", Vung("HÀNH LANG", 40, 2), Nha("HK_NHA", "#2", "HK_TANG", "4", "HK_BCK", "#1"), KHONG, "D.2 c, chú thích");
        Ca(k, "n chưa gõ số tầng thì không miễn", Vung("HÀNH LANG", 40, 2), Nha("HK_NHA", "#2", "HK_BCK", "#1"), CO_XEM, "D.2 c");
        Ca(k, "n trường học 7 tầng thì không miễn", Vung("HÀNH LANG", 40, 2), Nha("HK_NHA", "#2", "HK_TANG", "7", "HK_BCK", "#1"), CO, "D.2 c");
        v = Ca(k, "o vùng không tên 16 x 2,4 m", Vung("Vùng 3", 16, 2.4), hai, CO_XEM, "D.2 c");
        k.Dung("  vùng không tên thành hành lang công cộng ở cả ô nhập", v.Loai == Hk.LOAI_CONG_CONG && v.V.HanhLang());
        v = Vung("Vùng 4", 18, 18); v.V.A = 68; v.V.Bien.Clear();       // ngã tư, bốn nhánh 8 m rộng 2 m: đường tròn nằm lọt ở giữa 2,83 m
        foreach (double[] p in new double[][] { new double[] { 8, 0 }, new double[] { 10, 0 }, new double[] { 10, 8 }, new double[] { 18, 8 }, new double[] { 18, 10 }, new double[] { 10, 10 },
            new double[] { 10, 18 }, new double[] { 8, 18 }, new double[] { 8, 10 }, new double[] { 0, 10 }, new double[] { 0, 8 }, new double[] { 8, 8 } }) v.V.Bien.Add(p);
        Ca(k, "o ngã tư hành lang không tên", v, hai, CO_XEM, "D.2 c");
        v = Vung("PHÒNG 4", 10, 5); v.V.A = 49.2;                       // 8 vách con 1 m: suy từ chu vi ra dài 20,6 m, rộng 2,4 m, thật ra lòng phòng còn trống 4 m
        for (int i = 7; i >= 0; i--) { double x = 9.5 - 1.2 * i; v.V.Bien.InsertRange(3, new double[][] { new double[] { x, 5 }, new double[] { x, 4 }, new double[] { x - 0.1, 4 }, new double[] { x - 0.1, 5 } }); }
        PhanLoaiHk.Xet(new List<VungTd> { v }, hai);
        k.Dung("HK-TD phòng nhiều hốc, chưa rõ công năng: không coi là hành lang", v.Dai > 20 && v.Rong < 2.5 && !v.V.HanhLang() && v.Hut == VungTd.KHONG, v.Dai + " x " + v.Rong + " | " + v.Dieu + " | " + v.LyDo);

        // Cao một tầng người dùng gõ: 6 tầng x 6 m = 5 x 6 + 1,05 = 31,05 m
        Ca(k, "6 tầng, mỗi tầng 6 m: trên 28 m", Vung("HÀNH LANG", 12, 2), Nha("HK_TANG", "6", "HK_NT_CAO", "6"), CO, "D.2 a");
        Ca(k, "6 tầng, không gõ cao tầng", Vung("HÀNH LANG", 12, 2), Nha("HK_TANG", "6"), KHONG, "D.2 c");
        v = Ca(k, "xưởng hạng A, B 2 tầng: buồng thang không nhiễm khói theo 3.4.13", Vung("HÀNH LANG", 12, 2), Nha("HK_NHA", "#4", "HK_HANG", "#0", "HK_TANG", "2"), CO_XEM, "D.2 d");
        Ca(k, "xưởng hạng A, B 2 tầng, người dùng chọn không có buồng thang đó", Vung("HÀNH LANG", 12, 2), Nha("HK_NHA", "#4", "HK_HANG", "#0", "HK_TANG", "2", "HK_THANGN", "#2"), KHONG, "D.2 c");
        Ca(k, "hành lang bên, nhà trên 28 m", Vung("HÀNH LANG BÊN", 40, 2), Nha("HK_HPCCC", "40"), KHONG_XEM, "D.2 a, d");
        Ca(k, "hành lang bên trái không phải hành lang bên", Vung("HÀNH LANG BÊN TRÁI", 40, 2), Nha("HK_HPCCC", "40"), CO, "D.2 a");
        foreach (int tang in new int[] { 1, -1 })
        {
            v = Vung("HÀNH LANG", 0, 0, 40, 2, tang); PhanLoaiHk.Xet(new List<VungTd> { v }, Nha("HK_TANG", "1", "HK_HPCCC", "30"));
            k.Dung("HK-TD nhà một tầng, câu D.8 chỉ cho tầng nổi, tầng " + tang, v.Bat && v.LyDo.Contains("D.8") == (tang > 0), v.LyDo);
        }

        // Hai đoạn 10 m chạm nhau: 20 m > 15 m; tách nhau 0,3 m hoặc khác tầng thì mỗi đoạn 10 m
        foreach (double[] c in new double[][] { new double[] { 10, 1, 1 }, new double[] { 10.3, 1, 0 }, new double[] { 10, 2, 0 } })
        {
            List<VungTd> d = new List<VungTd> { Vung("HÀNH LANG", 0, 0, 10, 2, 1), Vung("HÀNH LANG", c[0], 0, 10, 2, (int)c[1]) };
            PhanLoaiHk.Xet(d, hai);
            k.Dung("HK-TD hai đoạn hành lang 10 m, đoạn sau ở x = " + c[0] + ", tầng " + c[1] + (c[2] == 1 ? ": cộng dài, CÓ" : ": không cộng"), d.TrueForAll(delegate(VungTd x) { return x.Bat == (c[2] == 1); }), d[0].LyDo);
        }
        List<VungTd> ba = new List<VungTd> { Vung("HÀNH LANG", 0, 0, 40, 2, 1), Vung("HÀNH LANG", 0, 0, 40, 2, 9), Vung("KHO", 0, 0, 4, 4, -1) };
        PhanLoaiHk.Xet(ba, Nha());
        k.Dung("HK-TD chưa gõ số tầng, có mặt bằng tầng 9: lấy 9 tầng", PhanLoaiHk.SoTang(ba, Nha()) == 9 && PhanLoaiHk.SoTang(ba, hai) == 2 && ba[0].Dieu == "QCVN 06 D.2 a", ba[0].LyDo);
    }

    static void Phong(ThuKiem k)
    {
        List<ThamSo> hai = Nha("HK_TANG", "2"), nuoc = Nha("HK_TANG", "2", "HK_CCTD", "#1");
        Ca(k, "c karaoke 40 m²", Vung("PHÒNG HÁT 3", 8, 5), Nha(), KHONG, "D.2 g");
        Ca(k, "d phòng không tên 250 m²", Vung("", 25, 10), hai, CO_XEM, "D.2 g");
        Ca(k, "phòng không tên 48 m²", Vung("PHÒNG 14", 8, 6), hai, KHONG_XEM, "D.2 g");
        foreach (string ten in new string[] { "GARAGE", "Ga ra ô tô", "GA-RA", "Khu đậu xe", "Bãi đậu xe", "Khu xe máy", "Khu vực để ô tô", "ĐỂ OTO", "BÃI ĐỖ Ô-TÔ", "NHÀ XE", "GIỮ XE", "PARKING", "DỐC XUỐNG HẦM", "ĐƯỜNG XUỐNG HẦM", "XE MÁY" })
            Ca(k, "chỗ để xe " + ten + " 40 m², có sprinkler: không miễn", Vung(ten, 0, 0, 8, 5, -1), nuoc, CO, "D.2 h");
        Ca(k, "vùng chỉ ghi tầng hầm", Vung("TẦNG HẦM", 0, 0, 12, 10, -1), nuoc, CO_XEM, "D.2 h");
        Ca(k, "chưa rõ công năng 120 m² có sprinkler: miễn nhưng xem lại", Vung("PHÒNG 14", 12, 10), nuoc, KHONG_XEM, "D.3 a");
        Ca(k, "kho sơn 150 m² có sprinkler: có thể hạng A, B, không miễn", Vung("KHO SƠN", 15, 10), nuoc, CO_XEM, "D.2 f");
        Ca(k, "phòng pha 150 m², hạng A, B, có sprinkler: không miễn", Vung("PHÒNG PHA CHẾ", 15, 10), Nha("HK_TANG", "2", "HK_NHA", "#4", "HK_HANG", "#0", "HK_CCTD", "#1"), CO_XEM, "D.2 g");
        Ca(k, "gian sản xuất chưa rõ tên 45 m²", Vung("KHU ĐÓNG GÓI", 9, 5), Nha("HK_NHA", "#4"), KHONG_XEM, "D.2 g");
        Ca(k, "e gara ngầm nhỏ, có sprinkler: không miễn", Vung("GARA Ô TÔ", 0, 0, 10, 10, -1), nuoc, CO, "D.2 h");
        VungTd v = Vung("ĐỂ XE", 10, 10); v.GiapNgoai = true;
        Ca(k, "gara nổi giáp ngoài", v, hai, CO_XEM, "D.2 h");
        Ca(k, "g kho 300 m², sprinkler không miễn", Vung("KHO HÀNG", 20, 15), nuoc, CO_XEM, "D.2 f");
        Ca(k, "kho 60 m² có sprinkler", Vung("KHO HÀNG", 10, 6), nuoc, KHONG_XEM, "D.3 a");
        Ca(k, "kho 60 m² đã chọn hạng C, có sprinkler", Vung("KHO HÀNG", 10, 6), Nha("HK_CCTD", "#1", "HK_HANG", "#1"), KHONG, "D.3 a");
        Ca(k, "kho 60 m² hạng A, B có sprinkler: không miễn", Vung("KHO HÀNG", 10, 6), Nha("HK_CCTD", "#1", "HK_HANG", "#0"), CO_XEM, "D.2 f");
        Ca(k, "kho 10 m² nhà công cộng", Vung("KHO", 4, 2.5), hai, KHONG_XEM, "D.2 f");
        Ca(k, "kho 10 m² nhà xưởng", Vung("KHO", 4, 2.5), Nha("HK_NHA", "#4"), CO_XEM, "D.2 f");
        Ca(k, "kho 300 m² hạng khác", Vung("KHO", 20, 15), Nha("HK_HANG", "#3"), KHONG, "D.2 f");
        v = Vung("VĂN PHÒNG", 10, 9); v.GiapNgoai = true;
        Ca(k, "h văn phòng 90 m²", v, hai, KHONG, "D.2");
        Ca(k, "i WC", Vung("WC NAM", 12, 6), hai, KHONG, "D.2");
        Ca(k, "l karaoke 60 m²", Vung("PHÒNG HÁT VIP", 10, 6), hai, CO, "D.2 g");
        Ca(k, "l karaoke 60 m² có sprinkler", Vung("PHÒNG HÁT VIP", 10, 6), nuoc, KHONG, "D.3 a");
        Ca(k, "karaoke đúng 200 m² có sprinkler", Vung("KARAOKE", 20, 10), nuoc, KHONG, "D.3 a");
        Ca(k, "karaoke 201 m² có sprinkler", Vung("KARAOKE", 20.1, 10), nuoc, CO, "D.2 g");
        Ca(k, "m hội trường đúng 50 m²", Vung("HỘI TRƯỜNG", 10, 5), hai, CO, "D.2 g");
        Ca(k, "m cửa hàng đúng 50 m²", Vung("CỬA HÀNG", 10, 5), hai, KHONG, "D.2 g");
        Ca(k, "cửa hàng 50,5 m²", Vung("CỬA HÀNG", 10.1, 5), hai, CO, "D.2 g");
        Ca(k, "phòng họp 60 m²", Vung("PHÒNG HỌP", 10, 6), hai, CO_XEM, "D.2 g");
        Ca(k, "phòng thay đồ 199 m²", Vung("PHÒNG THAY ĐỒ", 19.9, 10), hai, KHONG, "D.2 g");
        Ca(k, "phòng thay đồ 200 m²", Vung("PHÒNG THAY ĐỒ", 20, 10), hai, CO, "D.2 g");

        v = Vung("THÔNG TẦNG", 10, 7.4); PhanLoaiHk.Xet(new List<VungTd> { v }, Nha());
        k.Dung("HK-TD p ô thông tầng: CÓ nhưng để tắt, nhắc nối nhiều tầng, tính như phòng", v.Hut == VungTd.CO && !v.Bat && v.XemLai.Contains("PHẢI hút đồng thời") && v.Dieu == "QCVN 06 D.2 e" && !v.V.HanhLang(), Kl(v) + v.Bat);

        // Gian 50 m² nằm trong lỗ của phòng chính: D.3 d chỉ miễn khi phòng chính đang hút
        foreach (string ten in new string[] { "SIÊU THỊ", "VĂN PHÒNG" })
        {
            VungTd to = Vung(ten, 0, 0, 30, 20, 1), nho = Vung("HỘI TRƯỜNG", 5, 5, 10, 5, 1);
            to.V.Lo.Add(Hcn(4.8, 4.8, 10.4, 5.4));
            PhanLoaiHk.Xet(new List<VungTd> { nho, to }, hai);
            k.Dung("HK-TD gian 50 m² trong " + ten, nho.Bat == (ten == "VĂN PHÒNG") && (nho.Bat || nho.Dieu == "QCVN 06 D.3 d"), nho.Dieu + nho.LyDo);
        }
    }

    static void TenPhong(ThuKiem k)
    {
        string[] ds = { "PHÒNG TRỰC", "NgoaiD2", "TRỰC KỸ THUẬT", "NgoaiD2", "TRỤC KỸ THUẬT", "Khong", "KHU LƯU TRÚ", "NgoaiD2", "PHÒNG LƯU TRỮ", "Kho", "KHOANG ĐỆM", "Khong", "PHÒNG AN NINH", "ChuaRo", "PHÒNG ĂN", "CoTheDong", "TRUNG TÂM", "ChuaRo",
            "SẢNH TIỆC", "DongNguoi", "SẢNH THÔNG TẦNG", "ThongTang", "BUỒNG THANG 1", "Khong", "SẢNH THANG MÁY", "Sanh", "Ram dốc", "Gara", "PHÒNG KỸ THUẬT", "NgoaiD2", "GIẾNG TRỜI", "ChuaRo", "", "ChuaRo" };
        List<string> sai = new List<string>();
        for (int i = 0; i < ds.Length; i += 2) if (PhanLoaiHk.Nhom(ds[i]).ToString() != ds[i + 1]) sai.Add(ds[i] + " ra " + PhanLoaiHk.Nhom(ds[i]));
        k.Dung("HK-TD tên phòng dễ lẫn khi bỏ dấu", sai.Count == 0, string.Join("; ", sai.ToArray()));
        k.Dung("  chữ tổ hợp rời dấu vẫn nhận", PhanLoaiHk.Nhom("PHÒNG TRỰC".Normalize(System.Text.NormalizationForm.FormD)) == NhomHk.NgoaiD2);
        Func<string, List<ThamSo>, string> loai = delegate(string ten, List<ThamSo> n) { return Hk.Chon(ThamSoHk.TaoVung(ten, 60, n), "HK_VLOAI") + "/" + Hk.Chon(ThamSoHk.TaoVung(ten, 60, n), "HK_VSPK"); };
        k.Chu("HK-TD ô loại vùng, sprinkler chọn sẵn", string.Join(" ", new string[] { loai("HÀNH LANG", null), loai("SẢNH THÔNG TẦNG", null), loai("SẢNH TIỆC", null), loai("KHO SƠN", null), loai("HÀNH LANG", Nha("HK_NHA", "#1")), loai("KHO", Nha("HK_CCTD", "#1")) }), "4/0 0/0 0/0 2/0 3/0 0/1");
        k.Dung("HK-TD bấm tay: không hiện ô chỉ lệnh tự động dùng", KhongHienVhut());
    }
    static bool KhongHienVhut() { Moi(); PhienHutKhoi.DatVung("a.dwg", new List<VungHk> { Vung("KHO", 20, 10).V }, new double[] { 0, 0 }); return !PhienHutKhoi.DsHien().Exists(delegate(ThamSo t) { return t.Ma == "HK_VHUT"; }); }

    static void NguoiDung(ThuKiem k)
    {
        VungTd wc = Vung("WC", 5, 4), hl = Vung("HÀNH LANG", 40, 2), kho = Vung("KHO", 20, 15);
        Muc(wc.V.Ts, "HK_VHUT", 1); Muc(hl.V.Ts, "HK_VHUT", 2); Muc(kho.V.Ts, "HK_VLOAI", 1); Muc(kho.V.Ts, "HK_VSPK", 0);
        PhanLoaiHk.Xet(new List<VungTd> { wc, hl, kho }, Nha("HK_CCTD", "#1"));
        k.Dung("HK-TD người dùng chọn thắng máy, còn đề xuất của máy", wc.Bat && wc.Hut == VungTd.KHONG && !hl.Bat && hl.Hut == VungTd.CO && wc.LyDo.Contains("Người dùng chọn: có hút") && hl.LyDo.Contains("trên 15 m") && hl.LyDo.Contains("Người dùng chọn: không hút"), wc.LyDo + hl.LyDo);
        k.Dung("  loại vùng, sprinkler đã gõ thì giữ", kho.Loai == 1 && Hk.Chon(kho.V.Ts, "HK_VLOAI") == 1 && Hk.Chon(kho.V.Ts, "HK_VSPK") == 0 && Hk.Chon(wc.V.Ts, "HK_VSPK") == 1);
    }

    static double Q(VungTd v, List<ThamSo> nha, params string[] go)
    {
        for (int i = 0; i < go.Length; i += 2) Go(v.V.Ts, go[i], go[i + 1]);
        PhanLoaiHk.Xet(new List<VungTd> { v }, nha);
        KqHk kq = new KqHk { Ts = ThamSoHk.TaoMacDinh() }; kq.Vung.Add(v.V);
        LuuLuongHk.Tinh(kq);
        return kq.QQuat;
    }
    static void LuuLuong(ThuKiem k)
    {
        k.SoTuyetDoi("HK-TD a Q hành lang công cộng, B 0,9, H 2,1", Q(Vong("HÀNH LANG"), Nha(), "HK_VB", "0,9"), 17523, 1);
        k.SoTuyetDoi("HK-TD f Q hành lang nhà ở", Q(Vung("HÀNH LANG", 40, 2), Nha("HK_NHA", "#1"), "HK_VB", "0,9"), 12558, 1);
        k.SoTuyetDoi("HK-TD d Q phòng 250 m²", Q(Vung("", 25, 10), Nha()), 31630, 1);
        k.SoTuyetDoi("HK-TD d Q phòng 250 m² có sprinkler", Q(Vung("", 25, 10), Nha("HK_CCTD", "#1")), 63173, 1);
        k.SoTuyetDoi("HK-TD l Q karaoke 60 m²", Q(Vung("KARAOKE", 10, 6), Nha()), 21058, 1);
    }

    static void UocNgoai(ThuKiem k)
    {
        Func<int, int, string> uoc = delegate(int tang, int so) { List<ThamSo> t = ThamSoHk.TaoMacDinh(); ThamSoHk.UocNgoai(t, Nha(), tang, so); return Hk.Chu(t, "HK_LX") + "/" + Hk.Chu(t, "HK_NCX") + "/" + Hk.Chu(t, "HK_RX"); };
        // Quạt gắn tường ngoài: hình vẽ xả thẳng qua louver
        List<ThamSo> tt = ThamSoHk.TaoMacDinh(); string ct = ThamSoHk.UocNgoai(tt, Nha(), 1, 2, true);
        k.Dung("HK5 quạt ở tường ngoài: không ống đứng, co, van trong cột áp, có câu nói rõ", Hk.Chu(tt, "HK_LX") + Hk.Chu(tt, "HK_NCX") + Hk.Chu(tt, "HK_NVAN") == "000" && ct.Contains("xả thẳng qua louver"), ct);
        ThamSoHk.UocNgoai(tt, Nha(), 1, 2); k.Chu("  thử lại chỗ trục đứng: số ước, van trở về", Hk.Chu(tt, "HK_LX") + "/" + Hk.Chu(tt, "HK_NCX") + "/" + Hk.Chu(tt, "HK_NVAN"), "9,2/2/1");
        Go(tt, "HK_LX", "15"); Go(tt, "HK_NVAN", "2"); ThamSoHk.UocNgoai(tt, Nha(), 1, 2, true); k.Chu("  số người dùng gõ thì giữ", Hk.Chu(tt, "HK_LX") + "/" + Hk.Chu(tt, "HK_NVAN"), "15/2");
        // tầng 1 nhà 2 tầng: 2 x 3,6 + 2 = 9,2; tầng 2: 5,6; hầm 1: 3 x 3,6 + 2 = 12,8
        k.Chu("HK-TD ước ống ngoài mặt bằng: tầng 1, 2, hầm 1; tầng 3, 2 của nhà 15 tầng", uoc(1, 2) + " " + uoc(2, 2) + " " + uoc(-1, 2) + " " + uoc(3, 15) + " " + uoc(2, 15), "9,2/2/1 5,6/2/1 12,8/2/1 48,8/2/1 52,4/2/1");
        List<ThamSo> ts = ThamSoHk.TaoMacDinh(); Go(ts, "HK_LX", "15");
        string cau = ThamSoHk.UocNgoai(ts, Nha(), 1, 2);
        k.Dung("  đã gõ chiều dài thì giữ, không in câu ước; số ước vẫn là tạm tính", Hk.Chu(ts, "HK_LX") == "15" && cau == "" && Hk.Tam(ts, "HK_NCX") && ThamSoHk.UocNgoai(ThamSoHk.TaoMacDinh(), Nha(), 1, 2).Contains("9,2 m"), cau);
    }

    static void TachHe(ThuKiem k)
    {
        List<VungTd> d = new List<VungTd> { Vung("KARAOKE", 30, 0, 10, 6, 1), Vung("GARA", 0, 40, 20, 20, 1), Vung("KHO", 0, 10, 20, 15, 1), Vung("HÀNH LANG", 0, 0, 20, 2, 1), Vung("HỘI TRƯỜNG", 50, 0, 10, 6, 1),
            Vung("HÀNH LANG", 0, 0, 20, 2, 2), Vung("WC", 0, 0, 3, 2, 2), Vung("HÀNH LANG", 0, 0, 20, 2, -1) };
        Func<Dictionary<int, string>, string> tach = delegate(Dictionary<int, string> ten) { return string.Join(" ", TachHeHk.Tach(d, ten).ConvertAll(delegate(HeTd h) { return h.Ten + (h.HanhLang ? "*" : "") + h.Vung.Count; }).ToArray()); };
        PhanLoaiHk.Xet(d, Nha());
        k.Chu("HK-TD tách hệ theo tầng, hành lang, phòng, gara, kho", tach(null), "HK-H1-HL*1 HK-T1-HL*1 HK-T1-P2 HK-T1-G1 HK-T1-K1 HK-T2-HL*1");
        k.Chu("  tên theo mặt bằng, hai mặt bằng trùng tên không đè nhau", tach(new Dictionary<int, string> { { 1, "MẶT BẰNG TẦNG 1" }, { 2, "Tầng 1" }, { -1, "TẦNG HẦM" } }), "HK-HAM-HL*1 HK-T1-HL*1 HK-T1-P2 HK-T1-G1 HK-T1-K1 HK-T1.2-HL*1");
        d.Reverse();
        k.Chu("  đổi thứ tự vẽ: vùng trong hệ vẫn trái sang phải", string.Join(" ", TachHeHk.Tach(d, null).Find(delegate(HeTd h) { return h.Ten == "HK-T1-P"; }).Vung.ConvertAll(delegate(VungTd v) { return v.Ten; }).ToArray()), "KARAOKE HỘI TRƯỜNG");
    }

    static VungTd Them(VungTd v, params string[] khac) { v.TenKhac.AddRange(khac); return v; }
    static void NhieuChu(ThuKiem k)
    {
        List<ThamSo> hai = Nha("HK_TANG", "2");
        VungTd v = Ca(k, "vùng 1000 m² ghi SẢNH THANG MÁY và KHU ĐỂ XE ở hầm", Them(Vung("SẢNH THANG MÁY", 0, 0, 40, 25, -1), "SẢNH THANG MÁY", "KHU ĐỂ XE"), hai, CO_XEM, "D.2 h");
        k.Dung("  tên vùng, ô Tên vùng theo chữ nặng hơn, kể chữ còn lại", v.Ten == "KHU ĐỂ XE" && Hk.Chu(v.V.Ts, "HK_VTEN") == "KHU ĐỂ XE" && v.XemLai.Contains("SẢNH THANG MÁY") && !v.XemLai.Contains("KHU ĐỂ XE"), v.Ten + " | " + v.XemLai);
        string truoc = v.Ten + v.XemLai + v.Dieu; PhanLoaiHk.Xet(new List<VungTd> { v }, hai);
        k.Chu("  xét lại lần nữa vẫn thế", v.Ten + v.XemLai + v.Dieu, truoc);
        foreach (string cao in new string[] { "10", "40" })
        {
            v = Ca(k, "siêu thị 600 m² có chữ SẢNH ĐÓN, nhà cao " + cao + " m", Them(Vung("SẢNH ĐÓN", 30, 20), "SẢNH ĐÓN", "SIÊU THỊ"), Nha("HK_HPCCC", cao), CO_XEM, "D.2 g");
            k.Dung("  tính như phòng", !v.V.HanhLang() && v.Ten == "SIÊU THỊ", v.Ten);
        }
        v = Ca(k, "gara hầm có chữ HÀNH LANG", Them(Vung("HÀNH LANG", 0, 0, 40, 25, -1), "ĐỂ XE"), hai, CO_XEM, "D.2 h");
        v = Ca(k, "hành lang vòng có chữ KHO", Them(Vong("HÀNH LANG"), "KHO", "HÀNH LANG"), hai, CO_XEM, "D.2 c");
        v = Ca(k, "siêu thị có chữ THÔNG TẦNG vẫn bật", Them(Vung("THÔNG TẦNG", 30, 20), "SIÊU THỊ"), hai, CO_XEM, "D.2 g");
        Ca(k, "nhiều chữ cùng công năng thì không nhắc", Them(Vung("GARA", 0, 0, 40, 25, -1), "ĐỂ XE MÁY", "KHU ĐỂ XE"), hai, CO, "D.2 h");
        v = Them(Vung("WC", 10, 6), "KARAOKE"); Go(v.V.Ts, "HK_VTEN", "WC");
        Ca(k, "người dùng đã gõ tên vùng thì theo họ", v, hai, KHONG, "D.2");
        v = Ca(k, "chữ font TCVN3", Vung("S\u00B6nh thang m\u00B8y", 6, 5), hai, KHONG_XEM, "D.2 g");
        k.Dung("  nói rõ font cũ", v.XemLai.Contains("TCVN3") && !PhanLoaiHk.TCVN3.IsMatch("SẢNH THANG MÁY 12 m² Đỗ xe ủ"), v.XemLai);
    }

    static void DauPhun(ThuKiem k)
    {
        VungTd co = Vung("KARAOKE", 0, 0, 10, 6, 1), khong = Vung("KARAOKE", 20, 0, 10, 6, 1), tren = Vung("HỘI TRƯỜNG", 0, 0, 10, 6, 2);
        List<VungTd> d = new List<VungTd> { co, khong, tren };
        Func<string, string> bat = delegate(string cctd) { PhanLoaiHk.Xet(d, cctd == "" ? Nha("HK_TANG", "2") : Nha("HK_TANG", "2", "HK_CCTD", cctd)); return string.Join(" ", d.ConvertAll(delegate(VungTd v) { return (v.Bat ? 1 : 0) + "/" + Hk.Chon(v.V.Ts, "HK_VSPK"); }).ToArray()); };
        co.Phun = true;
        k.Chu("HK-TD chỉ vùng có đầu phun nằm trong được miễn D.3 a, tính Q như có sprinkler", bat(""), "0/1 1/0 1/0");
        k.Chu("  người dùng gõ Nước, bọt: mọi vùng; gõ Không: không vùng nào", bat("#1") + " " + bat("#2"), "0/1 0/1 0/1 1/0 1/0 1/0");
        VungTd h1 = Vung("HÀNH LANG", 0, 0, 40, 2, 1), h2 = Vung("HÀNH LANG", 0, 0, 40, 2, 2), p1 = Vung("PHÒNG HỌC", 0, 10, 8, 6, 1); p1.BaoKhoi = true;
        PhanLoaiHk.Xet(new List<VungTd> { h1, h2, p1 }, Nha("HK_NHA", "#2", "HK_TANG", "4"));
        k.Dung("HK-TD nhà F4: chỉ tầng có đầu báo khói được miễn theo chú thích D.2 c", !h1.Bat && h2.Bat, h1.LyDo + h2.LyDo);
    }

    static void NhieuTang(ThuKiem k)
    {
        Func<string, string> day = delegate(string s) { int dau, cuoi, n = TachHeHk.DayTang(s, out dau, out cuoi); return n + ":" + dau + "-" + cuoi; };
        string[] ds = { "MẶT BẰNG TẦNG 3-15", "13:3-15", "MẶT BẰNG TẦNG 3 ĐẾN 15", "13:3-15", "MB TẦNG 3 ĐẾN TẦNG 15 (TL 1/100)", "13:3-15", "TẦNG ĐIỂN HÌNH 3 – 15", "13:3-15", "TẦNG 2, 4", "2:2-4", "TẦNG 2, 4-6", "4:2-6",
            "MẶT BẰNG TẦNG 1", "1:1-1", "MẶT BẰNG TẦNG 1 - TỈ LỆ 1/100", "1:1-1", "MẶT BẰNG TẦNG 1 - 1/100", "1:1-1", "TẦNG 12 - 05", "1:12-12", "TẦNG ĐIỂN HÌNH", "0:0-0" };
        List<string> sai = new List<string>();
        for (int i = 0; i < ds.Length; i += 2) if (day(ds[i]) != ds[i + 1]) sai.Add(ds[i] + " ra " + day(ds[i]));
        k.Dung("HK-TD đọc dãy tầng trong tên mặt bằng", sai.Count == 0, string.Join("; ", sai.ToArray()));
        VungTd v = Vung("HÀNH LANG", 0, 0, 12, 2, 3); v.TangCuoi = 15;
        k.Dung("  số tầng nhà lấy tầng cao nhất của dãy", PhanLoaiHk.SoTang(new List<VungTd> { v }, Nha()) == 15);

        string[] ten = { "HỘI TRƯỜNG", "SIÊU THỊ", "PHÒNG HỌC", "NHÀ HÀNG", "TRIỂN LÃM", "PHÒNG ĐA NĂNG", "KARAOKE" };
        List<VungTd> d = new List<VungTd>();
        for (int i = 0; i < ten.Length; i++) d.Add(Vung(ten[i], 20 * i, 0, 12, 10, 1));
        PhanLoaiHk.Xet(d, Nha("HK_TANG", "2"));
        Func<string> tach = delegate { return string.Join(" ", TachHeHk.Tach(d, null).ConvertAll(delegate(HeTd h) { return h.Ten + h.Vung.Count + (h.LuuY.Contains("D.1.6") ? "!" : ""); }).ToArray()); };
        k.Chu("HK-TD D.1.6: phòng khác công năng mỗi loại một hệ, chưa rõ vào -P", tach(), "HK-T1-P1 HK-T1-AN1 HK-T1-HOC1 HK-T1-KG2 HK-T1-TL1 HK-T1-TM1");
        d.RemoveAll(delegate(VungTd x) { return x.Ten != "KARAOKE" && x.Ten != "PHÒNG ĐA NĂNG"; });
        k.Chu("  một công năng thì vẫn -P, có phòng chưa rõ thì nhắc", tach(), "HK-T1-P2!");
        d[1].Ten = "PHÒNG ĐA NĂNG 2"; k.Chu("  nhiều phòng chưa rõ cùng tên: không nhắc", tach(), "HK-T1-P2");
        d[1].Ten = "PHÒNG CHỜ"; k.Chu("  khác tên: nhắc", tach(), "HK-T1-P2!");
    }

    static string Diem(double[] p) { return p == null ? "null" : SoVn.Inv(p[0], 2) + ";" + SoVn.Inv(p[1], 2); }
    static void ChonQuat(ThuKiem k)
    {
        VungTd v = Vung("HÀNH LANG", 0, 0, 30, 2, 1);
        HeTd he = new HeTd { Vung = { v } };
        Func<double[], double> toi = delegate(double[] p) { return 100 + Math.Abs(p[0] - 30) + Math.Abs(p[1] - 1); }, deu = delegate { return 100; };
        List<double[]> truc = new List<double[]> { new double[] { 10, 8 }, new double[] { 20, -3 }, new double[] { 60, 1 } }, khong = new List<double[]>();
        string cach;
        k.Chu("HK-TD quạt ở trục gần nhất, dù chỗ khác rẻ hơn", Diem(ChonQuatHk.Chon(he, truc, toi, out cach)), "20.00;-3.00");
        k.Dung("  câu giải thích: khoảng cách, cần xem lại, kéo sửa được", cach.Contains("3,0 m") && cach.Contains("Cần xem lại") && cach.Contains("kéo quạt"), cach);
        k.Chu("  trục đó không đi ống được: sang trục kế", Diem(ChonQuatHk.Chon(he, truc, delegate(double[] p) { return p[1] < 0 ? double.NaN : 100; }, out cach)), "10.00;8.00");
        k.Chu("  trục xa quá 15 m: bỏ, lấy cạnh ranh có cột áp nhỏ nhất", Diem(ChonQuatHk.Chon(he, truc.GetRange(2, 1), toi, out cach)), "30.00;1.00");
        k.Dung("  nói rõ không có chỗ giáp ngoài, câu nhắc dời đứng sau số cột áp", cach.Contains("không có chỗ giáp mặt ngoài") && cach.Contains("100 Pa. Chỗ này có thể là ô cửa: phải dời quạt"), cach);
        VungTd v2 = Vung("HÀNH LANG", 0, 10, 30, 2, 1); v2.GiapNgoai = true; he.Vung.Add(v2);
        k.Chu("  vùng giáp ngoài được xét trước", Diem(ChonQuatHk.Chon(he, khong, toi, out cach)) + (cach.Contains("(máy đoán)") ? "" : cach), "30.00;11.00");
        v2.ChoNgoai.Add(new double[] { 5, 10, 4 }); v2.ChoNgoai.Add(new double[] { 25, 10, 8 });
        k.Chu("  biết khúc ranh nào giáp ngoài: chỉ thử các khúc đó", Diem(ChonQuatHk.Chon(he, khong, toi, out cach)), "25.00;10.00");
        Func<double[], double> re27 = delegate(double[] p) { return 100 + Math.Abs(p[0] - 27); };
        double ong = 500;
        Func<double, string> co = delegate(double x) { return Diem(ChonQuatHk.Chon(he, khong, re27, out cach, delegate { return new double[] { x, 10, ong }; })); };
        k.Chu("  ống ngoặt ngay trước quạt: dời quạt tới chỗ ngoặt khi rẻ hơn và còn trong khúc ranh đó", co(27) + " " + co(22) + " " + co(35), "27.00;10.00 25.00;10.00 25.00;10.00");
        // Mảng tường đặc đã trừ ô cửa, cửa sổ, thang ngoài: chỉ đặt ở đó; số thứ ba là khoảng dời được (0 thì đứng yên giữa mảng tường), âm là mảng hẹp dưới 1 m; bốn số sau là hai đầu mảng
        v2.TuongNgoai.Add(new double[] { 28, 10, -0.4, 27.7, 10, 28.3, 10 });
        k.Dung("  chỉ có mảng tường hẹp: vẫn hơn giữa khúc ranh, không dời theo chỗ ngoặt, nhắc soát phía trên", co(27.9) == "28.00;10.00" && cach.Contains("Pa. Ống xả ra ở tường này: tự soát ban công"), cach);
        k.Chu("  bề rộng tường đều hai bên quạt: giữa mảng 0,6 m, lệch 0,2 m, ngoài mảng, tường đối diện", string.Join(" ", new double[][] { new double[] { 28, 10 }, new double[] { 28.2, 10 }, new double[] { 28.4, 10 }, new double[] { 28, 12 } }.Select(p => ChonQuatHk.Mang(he, p) == null ? "0" : ChonQuatHk.RongTuong(ChonQuatHk.Mang(he, p), p).ToString("0"))), "600 200 0 0");
        k.Chu("  kéo quạt lệch khỏi mặt tường: 0,1 và 0,3 m vẫn tính như ở tường, 0,6 m thì thôi", string.Join(" ", new double[] { 9.9, 10.3, 10.6 }.Select(oy => (ChonQuatHk.Mang(he, new double[] { 28.1, oy }) == null ? 0 : ChonQuatHk.RongTuong(ChonQuatHk.Mang(he, new double[] { 28.1, oy }), new double[] { 28.1, oy })).ToString("0"))), "400 400 0");
        HeTd haiTuong = new HeTd(); VungTd v3 = Vung("HÀNH LANG", 0, 0, 30, 2, 1); haiTuong.Vung.Add(v3);
        v3.TuongNgoai.Add(new double[] { 1, 2, 0, -1, 2, 3, 2 }); v3.TuongNgoai.Add(new double[] { 0, 1.4, 0, 0, 1, 0, 1.8 });
        k.Chu("  gần hai mảng tường: lấy mảng sát quạt, không lấy mảng dài", ChonQuatHk.RongTuong(ChonQuatHk.Mang(haiTuong, new double[] { 0.1, 1.65 }), new double[] { 0.1, 1.65 }).ToString("0"), "300");
        v2.TuongNgoai.Add(new double[] { 5, 10, 0, 4.5, 10, 5.5, 10 }); v2.TuongNgoai.Add(new double[] { 21, 10, 2, 19.5, 10, 22.5, 10 });
        k.Chu("  có mảng tường đặc: chỗ rẻ nhất trong các mảng tường, không lấy giữa khúc ranh (ô cửa)", Diem(ChonQuatHk.Chon(he, khong, toi, out cach)) + (cach.Contains("né ô cửa") && !cach.Contains("hẹp") ? "" : cach), "21.00;10.00");
        k.Chu("  dời theo chỗ ống ngoặt: chỉ trong mảng tường", co(22) + " " + co(23), "22.00;10.00 21.00;10.00");
        ong = 1200; k.Chu("  chỗ ngoặt cách mép tường 0,5 m, ống 1200 không lọt: đứng yên giữa mảng", co(22), "21.00;10.00"); ong = 500;
        Func<double[], double> hongTuong = delegate(double[] p) { return p[0] == 25 ? 100 : double.NaN; };
        k.Dung("  mảng tường không đi ống được: lấy khúc ranh, câu nhắc dời khỏi ô cửa", Diem(ChonQuatHk.Chon(he, khong, hongTuong, out cach)) == "25.00;10.00" && cach.Contains("ô cửa") && cach.Contains("dời quạt"), cach);
        v2.TuongNgoai.Clear();
        ChonQuatHk.Chon(he, khong, toi, out cach); k.Dung("  không còn mảng tường nào: cũng nhắc", cach.Contains("dời quạt"), cach);
        v2.ChoNgoai.Clear();
        k.Dung("  không chỗ nào đi được: null, có câu", ChonQuatHk.Chon(he, khong, delegate { return double.NaN; }, out cach) == null && cach.Contains("tự chỉ điểm"), cach);

        // Mọi chỗ bằng giá: vẽ ngược chiều, đổi đỉnh đầu, đổi thứ tự vùng đều ra cùng một chỗ
        const string mong = "0.00;11.00";
        k.Chu("HK-TD bằng giá: lấy chỗ trái nhất, dưới nhất", Diem(ChonQuatHk.Chon(he, khong, deu, out cach)), mong);
        HeTd nguoc = new HeTd { Vung = { v2, v } };
        foreach (VungTd x in nguoc.Vung) { x.V.Bien.Reverse(); x.V.Bien.Add(x.V.Bien[0]); x.V.Bien.RemoveAt(0); }
        k.Chu("  không theo thứ tự vẽ", Diem(ChonQuatHk.Chon(nguoc, khong, deu, out cach)), mong);
        k.Chu("  hai trục cách đều", Diem(ChonQuatHk.Chon(he, new List<double[]> { new double[] { 20, -3 }, new double[] { 10, -3 } }, deu, out cach)) + " " + Diem(ChonQuatHk.Chon(he, new List<double[]> { new double[] { 10, -3 }, new double[] { 20, -3 } }, deu, out cach)), "10.00;-3.00 10.00;-3.00");

        // D.9 d: phòng 40 x 10, tường nam đặc suốt, cửa sổ ở x = 18..20; tuyến rẻ nhất ở giữa x = 20
        VungTd xuong = Vung("XƯỞNG", 0, 0, 40, 10, 1); xuong.GiapNgoai = true;
        for (int i = 0; i < 5; i++) xuong.TuongNgoai.Add(new double[] { 4 + 8 * i, 0, 7, 0, 0, 40, 0 });
        HeTd hx = new HeTd { Vung = { xuong } }; double[] pCuoi = null;
        Func<double[], double> g20 = delegate(double[] p) { pCuoi = p; return 100 + Math.Abs(p[0] - 20); };
        Func<double[]> ong20 = delegate { return new double[] { 2000, 30 + Math.Abs(pCuoi[0] - 20) }; };
        Func<double[][], double[]> xa = delegate(double[][] cua) { return ChonQuatHk.Chon(hx, khong, g20, out cach, null, cua.ToList(), ong20); };
        double[] s1 = { 18, 0, 20, 0, 0, -1 }, qx = xa(new double[][] { s1 }), mg = { 0, 0, 40, 0 };
        k.Dung("HK4 D.9 d: cửa xả rộng 2 m dời tới chỗ mép cách mép cửa sổ từ 5 m, chỗ rẻ nhất", (qx[0] - 1 - 20 >= 5 || 18 - qx[0] - 1 >= 5) && Math.Abs(qx[0] - 20) <= 10 && cach.Contains("né ô cửa, cửa sổ"), Diem(qx) + cach);
        k.Dung("  câu đối chiếu: có số đo, đạt, nói rõ chưa kiểm phương đứng và cao 2 m", ChonQuatHk.CauXa(hx, qx, 2000, 9, new List<double[]> { s1 }).Contains("đạt mức từ 5 m") && ChonQuatHk.CauXa(hx, qx, 2000, 9, new List<double[]> { s1 }).Contains("chưa kiểm phương đứng") && ChonQuatHk.CauXa(hx, qx, 2000, 9, new List<double[]> { s1 }).Contains("hơn 2 m"));
        double[][] day = Enumerable.Range(0, 5).Select(i => new double[] { 2 + 8 * i, 0, 4 + 8 * i, 0, 0, -1 }).ToArray(); // cửa sổ 2 m, hở 6 m
        qx = xa(day); string cx = ChonQuatHk.CauXa(hx, qx, 2000, 9.26, day.ToList());
        k.Dung("  không chỗ nào đủ 5 m: lấy chỗ xa cửa nhất, giữa hai cửa sổ", Math.Abs(ChonQuatHk.CachCua(hx, mg, qx, 2000, day.ToList()) - 2) < 0.13 && !cach.Contains("né ô cửa") && cach.Contains("chỗ này xa ô cửa nhất, cột áp cần "), Diem(qx) + cach);
        k.Dung("  cảnh báo khoảng cách thật, vận tốc, hai lối ra", cx.StartsWith("KHÔNG ĐẠT QCVN 06, D.9 d") && cx.Contains("m, phải từ 5 m") && cx.Contains("20 m/s, đang khoảng 9,3 m/s") && cx.Contains("lên quá mái") && cx.Contains("quạt gắn mái"), cx);
        k.Dung("  xả từ 20 m/s thì được gần hơn", ChonQuatHk.CauXa(hx, qx, 2000, 20, day.ToList()).Contains("được đặt gần hơn"));
        xa(new double[][] { new double[] { 1, 0, 37, 0, 0, -1 } });
        k.Dung("  chỗ xa cửa mà ống dài quá 1,5 lần: không lấy", Enumerable.Range(0, 1).All(i => { double[] z = ChonQuatHk.Chon(hx, khong, g20, out cach, null, new List<double[]> { new double[] { 10, 0, 30, 0, 0, -1 } }, delegate { return new double[] { 2000, 10 + 2 * Math.Abs(pCuoi[0] - 20) }; }); return Math.Abs(z[0] - 20) <= 2.6; }), cach);
        Func<double[], string> cc = c => { double z = ChonQuatHk.CachCua(hx, mg, new double[] { 20, 0 }, 2000, new List<double[]> { c }); return double.IsInfinity(z) ? "bỏ" : SoVn.Inv(z, 2); };
        k.Chu("  cửa sổ mặt sau nhà bỏ qua; tường hồi vuông góc, nhà chữ U đối diện thì tính", cc(new double[] { 19, 10, 21, 10, 0, 1 }) + " " + cc(new double[] { 24, -4, 24, -2, 1, 0 }) + " " + cc(new double[] { 19, -3, 21, -3, 0, 1 }), "bỏ 3.61 3.00");
        // Hai hệ một trục: véc tơ dọc ranh để đặt ống thứ hai cạnh ống thứ nhất
        k.Chu("HK8 hướng đặt ống cạnh trục đã dùng: dọc theo ranh vùng", Diem(ChonQuatHk.DocRanh(hx, new double[] { 20, -3 }).Select(x => Math.Abs(x)).ToArray()) + " " + Diem(ChonQuatHk.DocRanh(hx, new double[] { 43, 5 }).Select(x => Math.Abs(x)).ToArray()), "1.00;0.00 0.00;1.00");

        // 60 cạnh ngắn quanh vòng tròn: thử không quá 12 chỗ, cách nhau từ 3 m
        VungTd tron = Vung("KARAOKE", 1, 1); tron.V.Bien.Clear();
        for (int i = 0; i < 60; i++) tron.V.Bien.Add(new double[] { 10 * Math.Cos(i * Math.PI / 30), 10 * Math.Sin(i * Math.PI / 30) });
        List<double[]> thu = new List<double[]>();
        ChonQuatHk.Chon(new HeTd { Vung = { tron } }, khong, delegate(double[] p) { thu.Add(p); return 1; }, out cach);
        k.Dung("  tối đa 12 chỗ thử, cách nhau từ 3 m", thu.Count == 12 && thu.TrueForAll(delegate(double[] a) { return thu.TrueForAll(delegate(double[] b) { return a == b || Math.Sqrt(Math.Pow(a[0] - b[0], 2) + Math.Pow(a[1] - b[1], 2)) >= 3 - 1e-6; }); }), thu.Count.ToString());

        // Giá thật: cột áp của tuyến máy đề xuất
        Moi();
        VungTd hl = Vung("HÀNH LANG", 0, 0, 40, 2, 1); Go(hl.V.Ts, "HK_VB", "0,9");
        PhienHutKhoi.DatVung("a.dwg", new List<VungHk> { hl.V }, new double[] { 0, 0 });
        Func<double[], double> that = delegate(double[] p) { PhienHutKhoi.Tho = new ThoHk { Quat = p }; return PhienHutKhoi.DeXuat(new List<string>()) == null ? double.NaN : PhienHutKhoi.Tinh().HCan; };
        double[] q = ChonQuatHk.Chon(new HeTd { Vung = { hl } }, khong, that, out cach);
        k.Dung("HK-TD chọn quạt bằng cột áp thật: ra chỗ, có số Pa", q != null && that(q) > 0 && cach.Contains(SoVn.Viet(Math.Round(that(q), 1), 0) + " Pa"), Diem(q) + cach);
    }

    /// Dấu vân tay của phiên: mọi ô, vùng, tuyến, gốc và kết quả tính.
    static string Anh()
    {
        Func<List<ThamSo>, string> o = delegate(List<ThamSo> ds) { return string.Join(",", ds.ConvertAll(delegate(ThamSo t) { return t.Ma + "=" + t.GiaTri + "/" + t.Nguon + "/" + t.GiaTriMacDinh; }).ToArray()); };
        ThoHk h = PhienHutKhoi.Tho;
        return o(PhienHutKhoi.Ts) + "|" + string.Join(";", PhienHutKhoi.Vung.ConvertAll(delegate(VungHk v) { return o(v.Ts) + v.A + ":" + v.Lo.Count + ":" + string.Join(" ", v.Bien.ConvertAll(Diem).ToArray()); }).ToArray()) + "|" + PhienHutKhoi.HeVung + "|" + Diem(PhienHutKhoi.Goc)
            + "|" + (h == null ? "null" : Diem(h.Quat) + string.Join(";", h.Ong.ConvertAll(delegate(List<double[]> d) { return string.Join(" ", d.ConvertAll(Diem).ToArray()); }).ToArray()) + string.Join(";", h.Mieng.ConvertAll(delegate(MiengHk m) { return m.X + " " + m.Y + " " + m.Rong + "x" + m.Cao + " " + m.Vung; }).ToArray()) + h.Nhan.Count)
            + "|" + PhienHutKhoi.KqJson(PhienHutKhoi.Tinh());
    }
    static void Mo(string he, VungTd v, double[] goc, double[] quat)
    {
        Go(PhienHutKhoi.DamBaoThamSo(), "HK_TEN", he);
        PhienHutKhoi.DatVung("a.dwg", new List<VungHk> { v.V }, goc);
        PhienHutKhoi.Tho = new ThoHk { Quat = quat };
        PhienHutKhoi.DeXuat(new List<string>());
    }
    static void NhieuHe(ThuKiem k)
    {
        Moi();
        VungTd a = Vong("HÀNH LANG"), b = Vung("KHO", 20, 10);
        Go(a.V.Ts, "HK_VB", "0,9");
        Mo("HK-T1-HL", a, new double[] { 100, 50 }, new double[] { 1, -3 }); Go(PhienHutKhoi.Ts, "HK_DPM", "45"); Go(PhienHutKhoi.Ts, "HK_MIENG", "500x500");
        PhienHutKhoi.Tho.Nhan.Add(new NhanHk { X = 1, Y = -1, Goc = Math.PI / 2, Rong = 900, Cao = 400 });
        string anhA = Anh(); PhienHutKhoi.LuuHe();
        PhienHutKhoi.Ts = new List<ThamSo>();
        Mo("HK-T1-K", b, new double[] { 0, 0 }, new double[] { 22, 5 }); Go(PhienHutKhoi.Vung[0].Ts, "HK_VY", "3");
        string anhB = Anh(); PhienHutKhoi.LuuHe();
        k.Dung("HK-HE2 hai hệ có số thật, khác nhau", anhA != anhB && anhA.Contains("\"h_can\":") && !anhA.Contains("\"h_can\":null") && !anhB.Contains("\"h_can\":null"), anhA.Split('|').Last());
        k.Chu("  danh sách theo thứ tự lưu", string.Join(" ", PhienHutKhoi.DsHe().ToArray()), "HK-T1-HL HK-T1-K");
        k.Dung("  mở hệ đầu: số gõ, vùng, tuyến, nhãn, kết quả như lúc lưu", PhienHutKhoi.MoHe("HK-T1-HL") && Anh() == anhA && PhienHutKhoi.HeKhac() == "", Anh());

        // Sửa hệ đang mở không được lọt vào ảnh chụp
        Go(PhienHutKhoi.Vung[0].Ts, "HK_VH", "2,4"); Go(PhienHutKhoi.Ts, "HK_DPM", "99"); PhienHutKhoi.Tho.Mieng[0].X += 5; PhienHutKhoi.Tho.Ong[0][0][0] += 5; PhienHutKhoi.Tho.Quat[0] += 5; PhienHutKhoi.Tho.Nhan.Clear(); PhienHutKhoi.Vung[0].Lo.Clear();
        k.Dung("  sửa rồi mở lại: vẫn như lúc lưu", PhienHutKhoi.MoHe("HK-T1-HL") && Anh() == anhA, Anh());
        k.Dung("  sang hệ kia cũng đúng", PhienHutKhoi.MoHe("HK-T1-K") && Anh() == anhB, Anh());
        Go(PhienHutKhoi.Ts, "HK_MIENG", "abc");
        k.Dung("  phép kiểm riêng của ô đi theo ô mới", Hk.Tim(PhienHutKhoi.Ts, "HK_MIENG").NgoaiMien().Contains("abc"), Hk.Tim(PhienHutKhoi.Ts, "HK_MIENG").NgoaiMien());
        PhienHutKhoi.MoHe("HK-T1-K"); Go(PhienHutKhoi.Ts, "HK_DPM", "50"); PhienHutKhoi.LuuHe(); PhienHutKhoi.MoHe("HK-T1-HL"); PhienHutKhoi.MoHe("HK-T1-K");
        k.Dung("  lưu lại hệ cũ: thay tại chỗ", PhienHutKhoi.DsHe().Count == 2 && Hk.Chu(PhienHutKhoi.Ts, "HK_DPM") == "50");
        string truoc = Anh();
        k.Dung("  hệ không có: false, phiên giữ nguyên", !PhienHutKhoi.MoHe("HK-9") && Anh() == truoc);
        PhienHutKhoi.DatVung("A.DWG", new List<VungHk>(PhienHutKhoi.Vung), null);
        k.Dung("  quét lại cùng bản vẽ: còn hai hệ", PhienHutKhoi.DsHe().Count == 2);
        PhienHutKhoi.DatVung("b.dwg", new List<VungHk>(), null);
        k.Dung("  đổi bản vẽ: xoá hết", PhienHutKhoi.DsHe().Count == 0 && !PhienHutKhoi.MoHe("HK-T1-HL"));
    }

    static void TongHop(ThuKiem k)
    {
        // Chỗ trống cho bảng 40 x 10 quanh cửa sổ 100 x 50, cách 2
        List<double[]> vat = new List<double[]>();
        Func<string> cho = delegate { return Diem(TongHopHk.ChoTrong(vat, new double[] { 0, 0, 100, 50 }, 40, 10, 2)); };
        k.Chu("HK-TH bảng không vướng gì: ngay dưới cửa sổ", cho(), "0.00;-12.00");
        vat.Add(new double[] { -5, -20, 105, 55 });
        k.Chu("  khung tên bao quanh: sang phía ra khỏi khung gần nhất", cho(), "107.00;40.00");
        vat.Add(new double[] { 110, -20, 220, 55 });
        k.Chu("  bên phải là tờ khác: lên trên", cho(), "0.00;57.00");
        vat.Add(new double[] { -1000, -20, -5, 55 }); vat.Add(new double[] { 220, -20, 1000, 55 }); vat.Add(new double[] { -5, 55, 105, 1000 }); vat.Add(new double[] { 10, -35, 30, -25 });
        k.Chu("  ba phía kín: xuống dưới, qua cả bảng có sẵn", cho(), "0.00;-47.00");

        Moi();
        VungTd a = Vong("HÀNH LANG"), hat = Vung("PHÒNG HÁT 1", 8, 5), kho = Vung("KHO", 4, 2.5), tt = Vung("THÔNG TẦNG", 10, 7.4);
        List<VungTd> vung = new List<VungTd> { a, hat, kho, tt };
        PhanLoaiHk.Xet(vung, Nha()); Go(a.V.Ts, "HK_VB", "0,9");
        Mo("HK-T1-HL", a, new double[] { 0, 0 }, new double[] { 1, -3 });
        KqHk kq = PhienHutKhoi.Tinh();
        TomTatHe t = PhienHutKhoi.TomTat(kq);
        k.Dung("HK-TH tóm tắt lấy đúng số của hệ", t.Ten == "HK-T1-HL" && t.SoVung == 1 && t.SoMieng == 4 && t.Q == kq.QQuat && t.H == kq.HCan && t.Kw == kq.Kw && t.Co == Hk.VietCo(kq.Tuyen.Nut[0].Rong, kq.Tuyen.Nut[0].Cao) && t.KetLuan == TrinhBayHk.KetLuan(kq), t.Ten + t.SoMieng + t.Co + t.KetLuan);
        k.Dung("  cảnh báo có câu D.4 a (62,7 m trên 60 m), không trùng câu", t.CanhBao.Exists(delegate(string s) { return s.Contains("D.4 a"); }) && t.CanhBao.Distinct().Count() == t.CanhBao.Count, string.Join(" | ", t.CanhBao.ToArray()));
        PhienHutKhoi.Tho = null;
        TomTatHe chua = PhienHutKhoi.TomTat(PhienHutKhoi.Tinh());
        k.Dung("  chưa có tuyến: có Q, không có H, nói rõ", chua.Q > 0 && double.IsNaN(chua.H) && chua.Co == "" && chua.KetLuan.Contains("CHƯA TÍNH"), chua.KetLuan);
        BangKq b = TongHopHk.Bang(new List<TomTatHe> { t, chua }, new List<string> { "Câu một.", "Câu hai." });
        k.Dung("  lưu ý chung của lượt: một dòng cuối, trải hết bề ngang bảng", b.Hang.Count == 3 && string.Join("|", b.Hang[2]) == "Chung|Câu một. Câu hai." && b.MucHang[2] == MucDat.ThongTin);
        double hCu = t.H; t.H = 617.2116;
        k.Chu("  H cần làm tròn lên như trang: gõ đúng số in ra là đạt", TongHopHk.Bang(new List<TomTatHe> { t }, new List<string>()).Hang[0][3], "617,3"); t.H = hCu;
        b = TongHopHk.Bang(new List<TomTatHe> { t, chua }, new List<string>());
        k.Dung("HK-TH bảng: mỗi hệ một dòng đủ cột, hệ chưa có cột áp là KHÔNG ĐẠT", b.Hang.Count == 2 && b.Hang.TrueForAll(delegate(string[] h) { return h.Length == b.Cot.Length; }) && b.Hang[0][2] == SoVn.Viet(t.Q, 0) && b.MucHang[0] == MucDat.CanhBao && b.MucHang[1] == MucDat.KhongDat, string.Join(" | ", b.Hang[0]));
        Dictionary<string, object> js = DocJson.Obj(DocJson.DocChuoi(TongHopHk.Json(new List<TomTatHe> { t, chua }, vung)));
        object[] he = DocJson.Mang(js["he"]), v = DocJson.Mang(js["vung"]), kh = DocJson.Mang(js["khong_hut"]);
        k.Dung("  JSON đọc lại được: hệ, trị chưa có là null", he.Length == 2 && DocJson.So(DocJson.Obj(he[0])["q"]) == Math.Round(t.Q) && DocJson.Obj(he[1])["h"] == null && DocJson.Chu(DocJson.Obj(he[0])["co"]) == t.Co);
        k.Dung("  vùng phải hút hoặc cần xem lại có lý do, vùng chắc không hút chỉ còn tên", v.Length == 3 && kh.Length == 1 && (string)kh[0] == "PHÒNG HÁT 1" && !(bool)DocJson.Obj(v[2])["bat"] && DocJson.Chu(DocJson.Obj(v[2])["xem_lai"]).Length > 0, v.Length + " " + kh.Length);
    }
}
