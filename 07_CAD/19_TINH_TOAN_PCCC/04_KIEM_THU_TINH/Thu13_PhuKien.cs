// Thu13_PhuKien.cs — phép tính 13 (hút khói): từ tim ống ra khối phải vẽ (ống, co, tê, chữ thập, chạc ba, côn, van, quạt).
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;

public class Thu13_PhuKien
{
    static List<double[]> D(params double[] xy) { List<double[]> d = new List<double[]>(); for (int i = 0; i < xy.Length; i += 2) d.Add(new double[] { xy[i], xy[i + 1] }); return d; }
    static ThoHk Tho(double[] quat, double[] mieng, params List<double[]>[] ong)
    {
        ThoHk t = new ThoHk { Quat = quat, Ong = ong.ToList() };
        foreach (double[] m in D(mieng)) t.Mieng.Add(new MiengHk { X = m[0], Y = m[1], Rong = 400, Cao = 200 });
        return t;
    }
    /// co: x, y (điểm trên đoạn), góc độ, rộng, cao của các đoạn sửa tay.
    static ThoHk Co(ThoHk t, params double[] co)
    {
        for (int i = 0; i < co.Length; i += 5) t.Nhan.Add(new NhanHk { X = co[i], Y = co[i + 1], Goc = co[i + 2] * Math.PI / 180, Rong = (int)co[i + 3], Cao = (int)co[i + 4] });
        return t;
    }
    static KqHk Tinh(ThoHk t, double q, params string[] o)
    {
        KqHk kq = new KqHk { Ts = ThamSoHk.TaoMacDinh(), QQuat = q };
        for (int i = 0; i < o.Length; i += 2) { ThamSo s = Hk.Tim(kq.Ts, o[i]); s.GiaTri = o[i + 1]; s.Nguon = NguonSo.Nhap; }
        kq.Tuyen = DungTuyenHk.Dung(t, null);
        if (kq.Tuyen.Loi.Count == 0) CotApHk.Tinh(kq); else throw new Exception(kq.Tuyen.Loi[0].Chu);
        return kq;
    }
    static List<KhoiHk> Dung(KqHk kq, List<string> y) { return PhuKienHk.Dung(kq.Tuyen, kq.Ts, null, y); }
    static List<KhoiHk> Vai(List<KhoiHk> ds, string vaiTro) { return ds.FindAll(x => x.VaiTro == vaiTro); }
    static string Dem(List<KhoiHk> ds) { return string.Join(" ", ds.GroupBy(x => x.VaiTro).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => (g.Key == "" ? "net" : g.Key) + "=" + g.Count()).ToArray()); }
    static bool Bang(double a, double b) { return Math.Abs(a - b) < 1e-6; }
    static string In(KhoiHk x) { return x.VaiTro + " " + x.X.ToString("0.###") + ";" + x.Y.ToString("0.###") + " " + (x.Goc * 180 / Math.PI).ToString("0.#") + (x.Lat ? " lat " : " ") + string.Join(",", x.So.Select(s => s.Key + "=" + s.Value.ToString("0.###")).ToArray()) + " " + string.Join(",", x.Chon.Values.ToArray()); }
    static string In(List<KhoiHk> ds) { return string.Join(" | ", ds.Select(x => In(x)).ToArray()); }
    static bool La(KhoiHk x, double px, double py, double goc, params object[] so)
    {
        if (!Bang(x.X, px) || !Bang(x.Y, py) || Math.Abs(Math.Sin((x.Goc - goc * Math.PI / 180) / 2)) > 1e-6) return false;
        for (int i = 0; i < so.Length; i += 2) if (!Bang(x.So[(string)so[i]], Convert.ToDouble(so[i + 1]))) return false;
        return true;
    }

    public static void Chay(ThuKiem k)
    {
        List<string> y = new List<string>();
        double[] q20 = { 20, 0 };
        List<double[]> chinh = D(0, 0, 20, 0);

        // đi thẳng, đổi cỡ trước miệng giữa: côn dài max(300; 1,5 x 200) = 300, mép sau cách nút 200 + 100
        ThoHk thang = Co(Tho(q20, new double[] { 0, 0, 10, 0 }, chinh), 5, 0, 0, 400, 300, 15, 0, 0, 600, 300);
        List<KhoiHk> d = Dung(Tinh(thang, 6000), y);
        k.Chu("HK-PK đi thẳng đổi cỡ: số khối", Dem(d), "HK_CON=1 HK_ONG=2 HK_QUAT=1 HK_VAN=1");
        k.Dung("HK-PK côn nằm trước miệng giữa", La(Vai(d, "HK_CON")[0], 9.4, 0, 0, "Rong1", 400, "Rong2", 600, "Dai", 300), In(d));
        k.Dung("HK-PK ống đầu quá miệng 300, ống sau nối liền côn, cắt ở mép quạt", Vai(d, "HK_ONG").Exists(x => La(x, -0.3, 0, 0, "Dai", 9700, "Rong", 400)) && Vai(d, "HK_ONG").Exists(x => La(x, 9.7, 0, 0, "Dai", 10150, "Rong", 600)), In(d));
        k.Dung("HK-PK quạt mang cỡ ống xả, van MFD cách mép 300", La(Vai(d, "HK_QUAT")[0], 20, 0, 0, "Rong", 600, "Cao", 300) && La(Vai(d, "HK_VAN")[0], 19.45, 0, 0, "Rong", 600) && Vai(d, "HK_VAN")[0].Chon["Loai"] == "MFD", In(d));
        k.Dung("HK-PK không có gì phải lưu ý", y.Count == 0, string.Join("; ", y.ToArray()));
        BatBien(k, "đi thẳng", thang, 6000);

        // quạt ở tường ngoài: nằm dọc ống giữa hai côn, trong khung bao; không qua giếng thu khói thì không vẽ van
        KqHk kt = Tinh(Tho(q20, new double[] { 0, 0, 10, 0 }, chinh), 6000, "HK_CO", "600x300");
        d = PhuKienHk.Dung(kt.Tuyen, kt.Ts, null, y, 0, true);
        List<KhoiHk> cq = Vai(d, "HK_CON"); KhoiHk khung = d.Find(x => x.So.ContainsKey("DaiKhung"));
        k.Dung("HK-QUATDOC côn trước, côn sau, khung bao trùm cả hai", cq.Count == 2 && khung != null && khung.Lop == Hk.LOP_NHAN && Bang(cq[0].So["Rong1"], 600) && Bang(cq[1].So["Rong2"], 600) && Bang(cq[0].So["Rong2"], cq[1].So["Rong1"])
            && cq[0].X > khung.X - khung.So["DaiKhung"] / 2000 && cq[1].X + cq[1].So["Dai"] / 1000 < khung.X + khung.So["DaiKhung"] / 2000, In(d));
        KhoiHk lv = Vai(d, "LOUVER").FirstOrDefault();
        k.Dung("HK-QUATDOC louver ở mặt tường là khối mang mã LOUVER, rộng đúng theo ống", lv != null && lv.Ten == "HK_LOUVER_600x300_100" && Bang(lv.So["Rong"], 600) && Bang(lv.So["Cao"], 300) && Bang(lv.X, 20) && Bang(lv.Net.Max(x => x.Max(p => p[1])), 0.3) && Bang(lv.Net.Max(x => x.Max(p => p[0])), 20.1), In(d));
        k.Dung("HK-QUATDOC ống hai bên không chui vào quạt, chạy tới mặt tường", Vai(d, "HK_ONG").Count == 3 && Vai(d, "HK_ONG").Exists(x => Bang(x.X + x.So["Dai"] / 1000, cq[0].X)) && Vai(d, "HK_ONG").Exists(x => Bang(x.X, cq[1].X + cq[1].So["Dai"] / 1000) && Bang(x.X + x.So["Dai"] / 1000, 20)), In(d));
        k.Dung("HK-QUATDOC không có van MFD, có câu D.9 c", Vai(d, "HK_VAN").Count == 0 && y.Count == 1 && y[0].Contains("D.9 c"), string.Join("; ", y.ToArray())); y.Clear();
        kt = Tinh(Tho(q20, new double[] { 0, 0, 10, 0 }, chinh), 6000, "HK_CO", "600x300", "HK_NVAN", "1");
        k.Dung("HK-QUATDOC gõ số van thì vẽ van, không đè quạt", Vai(d = PhuKienHk.Dung(kt.Tuyen, kt.Ts, null, y, 0, true), "HK_VAN").Count == 1 && Vai(d, "HK_VAN")[0].X + 0.1 <= Vai(d, "HK_CON")[0].X, In(d)); y.Clear();
        kt = Tinh(Tho(new double[] { 1, 0 }, new double[] { 0, 0 }, D(0, 0, 1, 0)), 3000, "HK_CO", "600x300");
        k.Dung("HK-QUATDOC ống quá ngắn: không vẽ quạt dọc ống", !PhuKienHk.Dung(kt.Tuyen, kt.Ts, null, y, 0, true).Exists(x => x.So.ContainsKey("DaiKhung"))); y.Clear();

        // co: rẽ trái rồi rẽ phải, cỡ đổi ở co đầu
        ThoHk co = Co(Tho(new double[] { 10, 4 }, new double[] { 0, 0 }, D(0, 0, 3, 0, 3, 4, 10, 4)), 1, 0, 0, 400, 200, 3, 2, 90, 500, 200, 6, 4, 0, 500, 200);
        d = Dung(Tinh(co, 2000), y);
        List<KhoiHk> c = Vai(d, "HK_CO");
        k.Dung("HK-PK co: rẽ trái không lật, rẽ phải lật, cỡ theo ống vào", c.Count == 2 && c.Exists(x => La(x, 3, 0, 0, "Rong", 400) && !x.Lat) && c.Exists(x => La(x, 3, 4, 90, "Rong", 500) && x.Lat) && c.TrueForAll(x => x.Chon["Kieu"] == "Cong 90"), In(d));
        k.Dung("HK-PK đổi cỡ ở co: côn ngay sau co", La(Vai(d, "HK_CON")[0], 3, 0.4, 90, "Rong1", 400, "Rong2", 500, "Dai", 300), In(d));
        k.Dung("HK-PK HK_R = 0 là co vát", Vai(Dung(Tinh(co, 2000, "HK_R", "0"), y), "HK_CO").TrueForAll(x => x.Chon["Kieu"] == "Vat 90") && y.Count == 0);
        Dung(Tinh(co, 2000, "HK_R", "0,9", "HK_NVAN", "2"), y);
        k.Dung("HK-PK HK_R = 0,9 và hai van: hai lưu ý", y.Count == 2 && y[0].Contains("r/W = 0,9") && y[1].Contains("một van"), string.Join("; ", y.ToArray())); y.Clear();
        k.Dung("HK-PK HK_NVAN = 0 không có van", Vai(Dung(Tinh(co, 2000, "HK_NVAN", "0"), y), "HK_VAN").Count == 0);
        BatBien(k, "co", co, 2000);
        ThoHk cheo = Tho(q20, new double[] { 0, -5 }, D(0, -5, 5, -5, 10, 0, 20, 0));
        c = Vai(Dung(Tinh(cheo, 2000, "HK_CO", "400x200"), y), "HK_CO");
        k.Dung("HK-PK hai co 45", c.Count == 2 && c.TrueForAll(x => x.Chon["Kieu"] == "Cong 45") && c.Count(x => x.Lat) == 1, In(c));
        BatBien(k, "co 45", cheo, 2000);

        // tê: nhánh bên trái không lật, bên phải lật
        ThoHk te = Co(Tho(q20, new double[] { 0, 0, 10, 8 }, chinh, D(10, 8, 10, 0)), 5, 0, 0, 400, 300, 10, 4, 90, 300, 300, 15, 0, 0, 600, 300);
        d = Dung(Tinh(te, 6000), y);
        k.Dung("HK-PK tê: cỡ ba phía, không có côn", Dem(d) == "HK_ONG=3 HK_QUAT=1 HK_TE=1 HK_VAN=1" && La(Vai(d, "HK_TE")[0], 10, 0, 0, "Rong1", 400, "Rong2", 600, "RongN", 300) && !Vai(d, "HK_TE")[0].Lat, In(d));
        k.Dung("HK-PK tê: ống nhánh dừng cách nút 600/2 + 150", Vai(d, "HK_ONG").Exists(x => La(x, 10, 8.3, -90, "Dai", 7850)), In(d));
        d = Dung(Tinh(Tho(q20, new double[] { 0, 0, 10, -8 }, chinh, D(10, -8, 10, 0)), 6000), y);
        k.Dung("HK-PK tê nhánh bên phải thì lật", Vai(d, "HK_TE")[0].Lat, In(d));
        BatBien(k, "tê", te, 6000);
        ThoHk satTe = Co(Tho(q20, new double[] { 0, 0, 5.5, 0, 6, 8 }, chinh, D(6, 8, 6, 0)), 3, 0, 0, 400, 300, 5.75, 0, 0, 500, 300, 6, 4, 90, 400, 300, 15, 0, 0, 600, 300);
        KqHk kSat = Tinh(satTe, 6000);
        KhoiHk oSat = Vai(Dung(kSat, new List<string>()), "HK_ONG").Find(x => Math.Abs(kSat.Tuyen.Nut[x.Nut].X - 5.5) < 1e-6);
        k.Dung("HK-PK ống ngắn cạnh miệng: giữa block nằm ở đoạn kề, dấu giữa đoạn thì đúng", oSat != null && DoanKeo(kSat, satTe, oSat, oSat.So["Dai"] / 2000) != oSat.Nut && DoanKeo(kSat, satTe, oSat, oSat.Giua) == oSat.Nut, oSat == null ? "không thấy ống" : In(oSat));
        BatBien(k, "miệng cách tê 0,5 m", satTe, 6000);

        ThoHk thap = Co(Tho(q20, new double[] { 0, 0, 10, 8, 10, -8 }, chinh, D(10, 8, 10, 0, 10, -8)), 5, 0, 0, 400, 300, 10, 4, 90, 300, 300, 10, -4, 90, 500, 300, 15, 0, 0, 800, 300);
        d = Dung(Tinh(thap, 9000), y);
        k.Dung("HK-PK chữ thập: RongN theo nhánh lớn, côn ở nhánh nhỏ", Vai(d, "HK_THAP").Count == 1 && La(Vai(d, "HK_THAP")[0], 10, 0, 0, "Rong1", 400, "Rong2", 800, "RongN", 500) && Vai(d, "HK_CON").Count == 1 && La(Vai(d, "HK_CON")[0], 10, 0.875, -90, "Rong1", 300, "Rong2", 500, "Dai", 300), In(d));
        BatBien(k, "chữ thập", thap, 9000);

        ThoHk chac = Co(Tho(q20, new double[] { 10, 8, 10, -8 }, D(10, 8, 10, 0, 10, -8), D(10, 0, 20, 0)), 10, 4, 90, 500, 300, 10, -4, 90, 300, 300, 15, 0, 0, 600, 300);
        d = Dung(Tinh(chac, 6000), y);
        k.Dung("HK-PK chạc ba", Vai(d, "HK_CHAC").Count == 1 && La(Vai(d, "HK_CHAC")[0], 10, 0, 0, "Rong", 600, "RongN", 500) && Vai(d, "HK_CON").Count == 1 && La(Vai(d, "HK_CON")[0], 10, -0.775, 90, "Rong1", 300, "Rong2", 500), In(d));
        // vát 0,25 x rộng nhánh, tối thiểu 100: nhánh 300 dùng block mẫu; nhánh 500 vát 125. Mặt bằng 500 x (600 + 350) + (125 + 50) x 600 + 125² = 595625; vách 950 + 2 x (50 + 125√2 + 50) = 1503,553
        KhoiHk vat = Vai(d, "HK_CHAC")[0];
        k.Dung("HK-VAT nhánh 500: chạc vát 125 dựng từ nét, đủ mặt bằng và vách để bóc m²", vat.Net.Count == 1 && vat.Ten == "HK_CHAC_VAT_600x500" && Bang(vat.So["MatBang"], 595625) && Math.Abs(vat.So["Vach"] - 1503.553) < 0.01, In(vat));
        k.Dung("  nhánh 300: vẫn block mẫu", Vai(Dung(Tinh(te, 6000), new List<string>()), "HK_TE")[0].Net.Count == 0);
        vat = Vai(Dung(Tinh(thap, 9000), new List<string>()), "HK_THAP")[0];                  // 100 x 400 + 500 x (800 + 350) + 125 x 800 + 125²
        k.Dung("  chữ thập nhánh 500: mặt bằng 730625", vat.Net.Count == 1 && Bang(vat.So["MatBang"], 730625), In(vat));
        // tê nhánh 800 cách co 1,1 m: vát 200 thì tê + co cong hết chỗ, lùi về vát mẫu chứ không mất tê
        ThoHk teHep = Co(Tho(new double[] { 10.95, 9 }, new double[] { 0, 0, 10, -8 }, D(0, 0, 10.95, 0, 10.95, 9), D(10, -8, 10, 0)), 5, 0, 0, 400, 300, 10, -4, 90, 800, 300, 10.5, 0, 0, 800, 300, 10.95, 5, 90, 800, 300);
        vat = Vai(Dung(Tinh(teHep, 6000), new List<string>()), "HK_TE").FirstOrDefault();
        k.Dung("  tê nhánh 800 chật chỗ: về vát 100 của block mẫu", vat != null && vat.Net.Count == 0, vat == null ? "mất tê" : In(vat));
        BatBien(k, "chạc ba", chac, 6000);
        k.Dung("HK-PK tới đây chưa có lưu ý nào", y.Count == 0, string.Join("; ", y.ToArray()));

        // không có block mẫu khớp, chân không đủ chỗ, đoạn cuối ngắn
        ThoHk le = Tho(q20, new double[] { 0, 0, 10, 8 }, chinh, D(10, 8, 6, 0));
        d = Dung(Tinh(le, 6000), y);
        k.Dung("HK-PK nhánh xiên: vẽ vòng tròn, một lưu ý", Vai(d, "").Count == 1 && Vai(d, "")[0].Net.Count == 1 && Vai(d, "HK_TE").Count == 0 && y.Count == 1 && y[0].StartsWith("1 chỗ nối"), In(d) + string.Join("; ", y.ToArray())); y.Clear();
        BatBien(k, "nhánh xiên", le, 6000);
        ThoHk sat = Tho(new double[] { 10, 0.5 }, new double[] { 0, 0 }, D(0, 0, 3, 0, 3, 0.5, 10, 0.5));
        d = Dung(Tinh(sat, 2000, "HK_CO", "400x200"), y);
        k.Dung("HK-PK hai co cách nhau 0,5 m: hết chỗ cho co cong, vẽ hai co vuông", Vai(d, "HK_CO").Count == 2 && Vai(d, "HK_CO").TrueForAll(x => x.Chon["Kieu"] == "Vat 90") && Vai(d, "").Count == 0 && y.Count == 1 && y[0].StartsWith("2 chỗ hẹp"), In(d) + string.Join("; ", y.ToArray())); y.Clear();
        BatBien(k, "hai co vuông", Co(sat, 1, 0, 0, 400, 200, 3, 0.25, 90, 400, 200, 6, 0.5, 0, 400, 200), 2000);
        sat = Tho(new double[] { 10, 0.3 }, new double[] { 0, 0 }, D(0, 0, 3, 0, 3, 0.3, 10, 0.3));
        d = Dung(Tinh(sat, 2000, "HK_CO", "400x200"), y);
        k.Dung("HK-PK hai co cách nhau 0,3 m: co vuông cũng không đủ chỗ, bỏ một, giữ một", Vai(d, "HK_CO").Count == 1 && Vai(d, "").Count == 1 && y.Count == 2, In(d) + string.Join("; ", y.ToArray())); y.Clear();
        ThoHk satQuat = Tho(new double[] { 5, 0.95 }, new double[] { 0, 0 }, D(0, 0, 5, 0, 5, 0.95));
        d = Dung(Tinh(satQuat, 2000, "HK_CO", "900x500"), y);
        k.Dung("HK-PK co cách quạt 0,95 m, ống 900x500: co vuông, không vòng tròn", Vai(d, "HK_CO").Count == 1 && Vai(d, "HK_CO")[0].Chon["Kieu"] == "Vat 90" && Vai(d, "").Count == 0, In(d)); y.Clear();
        sat = Tho(new double[] { 10, 0.5 }, new double[] { 0, 0 }, D(0, 0, 3, 0, 3, 0.5, 10, 0.5));
        Dung(Tinh(Co(sat, 1, 0, 0, 250, 200, 3, 0.25, 90, 250, 250, 6, 0.5, 0, 250, 250), 2000), y); // 250x200 rồi 250x250: hai chân vừa hết đoạn, không còn chỗ cho côn
        k.Dung("HK-PK đổi cỡ mà hết chỗ vẽ côn: có lưu ý", y.Count == 1 && y[0].StartsWith("1 chỗ đổi cỡ"), string.Join("; ", y.ToArray())); y.Clear();
        BatBien(k, "hai co sát nhau", Tho(new double[] { 10, 0.3 }, new double[] { 0, 0 }, D(0, 0, 3, 0, 3, 0.3, 10, 0.3)), 9000);
        ThoHk gan = Co(Tho(new double[] { 10, 0 }, new double[] { 0, 0, 9.5, 0 }, D(0, 0, 10, 0)), 5, 0, 0, 400, 200, 9.7, 0, 0, 400, 200);
        d = Dung(Tinh(gan, 2000), y);
        k.Dung("HK-PK đoạn cuối 0,4 m, miệng 400 ở đầu đoạn: van ở giữa mép miệng và quạt", La(Vai(d, "HK_VAN")[0], 9.8, 0, 0) && y.Count == 0, In(d));
        BatBien(k, "đoạn cuối ngắn", gan, 2000);
        ThoHk ngan = Co(Tho(new double[] { 10, 0 }, new double[] { 0, 0, 0.6, 0 }, D(0, 0, 10, 0)), 0.3, 0, 0, 400, 200, 5, 0, 0, 1000, 200);
        BatBien(k, "côn trên đoạn 0,6 m", ngan, 2000);
        d = Dung(Tinh(ngan, 2000), y);
        k.Dung("HK-PK côn không quá 60 % đoạn, bội 50", La(Vai(d, "HK_CON")[0], 0.16, 0, 0, "Dai", 200), In(d));

        // miệng cách tê 1 m, nhánh 1.600: chân tê 900 + côn ăn qua miệng sang đoạn sau, vẫn là tê mẫu, không vòng tròn
        ThoHk teTo = Co(Tho(q20, new double[] { 0, 0, 9.3, 0, 10, 8 }, chinh, D(10, 8, 10, 0)), 5, 0, 0, 600, 300, 9.6, 0, 0, 800, 300, 10, 4, 90, 1600, 300, 15, 0, 0, 2000, 300);
        d = Dung(Tinh(teTo, 9000), y);
        k.Dung("HK-PK chân tê dài hơn đoạn sát miệng: ăn sang đoạn kế, không bỏ tê", Vai(d, "HK_TE").Count == 1 && Vai(d, "").Count == 0 && Vai(d, "HK_ONG").Exists(x => La(x, -0.3, 0, 0, "Rong", 600) && x.X + x.So["Dai"] / 1000 <= 9.1 + 1e-6), In(d) + string.Join("; ", y.ToArray())); y.Clear();
        // hai tê cách nhau 0,7 m, nhánh 400: chân mẫu 300 + 300 vừa; cách 0,5 m thì một bên thành hộp nối bằng nét: ống nhánh dừng ở mép ống chính, mép ống chính hở đúng bề rộng nhánh
        ThoHk haiTe = Tho(q20, new double[] { 0, 0, 10, 8, 10.5, -8 }, chinh, D(10, 8, 10, 0), D(10.5, -8, 10.5, 0));
        d = Dung(Tinh(haiTe, 6000, "HK_CO", "400x300"), y);
        KhoiHk hop = Vai(d, "HK_TE").Find(x => x.Ten == "HK_HOP_400x0x400x400" || x.Ten == "HK_HOP_400x400x400x0");
        k.Dung("HK-PK hai tê sát nhau: hộp nối là khối mang vai trò tê để bóc đếm được, không vòng tròn, không nét chạy trong lòng", hop != null && hop.Net.Count == 2 && Bang(hop.So["RongN"], 400) && Bang(hop.So["MatBang"], 160000) && !d.Exists(x => x.Lop == Hk.LOP_SOAT)
            && Vai(d, "HK_ONG").Exists(x => Math.Abs(Math.Sin(x.Goc)) > 0.9 && Bang(Math.Abs(x.Y + Math.Sin(x.Goc) * x.So["Dai"] / 1000), 0.2)), In(d) + string.Join("; ", y.ToArray())); y.Clear();

        // block người dùng: chân đo được thay chân mẫu
        d = PhuKienHk.Dung(Tinh(co, 2000).Tuyen, Tinh(co, 2000).Ts, delegate(string v, Dictionary<string, double> so, Dictionary<string, string> ch) { return v == "HK_CO" ? new double[] { -700, -300, 300, 900 } : null; }, y);
        k.Dung("HK-PK chân co đo từ block thay: vào 700, ra 900", Vai(d, "HK_ONG").Exists(x => La(x, -0.3, 0, 0, "Dai", 2600)) && La(Vai(d, "HK_CON")[0], 3, 0.9, 90) && Vai(d, "HK_ONG").Exists(x => La(x, 3.9, 4, 0, "Dai", 6000)), In(d));
        // người dùng đang để quạt ở trạng thái Quat (vuông theo Rong): hàm đo đổi trạng thái
        d = PhuKienHk.Dung(Tinh(thang, 6000).Tuyen, Tinh(thang, 6000).Ts, delegate(string v, Dictionary<string, double> so, Dictionary<string, string> ch) { if (v == "HK_QUAT") ch["Kieu"] = "Quat"; return null; }, y);
        k.Dung("HK-PK quạt vuông: ống dừng cách tâm 300", Vai(d, "HK_ONG").Exists(x => La(x, 9.7, 0, 0, "Dai", 10000)), In(d));

        // quạt gắn mảng tường hẹp hơn ống 600x300: cạnh 300 nằm dọc tường, nửa khung dọc ống 600/2, côn 600 về 300 dài 1,5 x 300 = 450, van trước côn 300
        Func<double, ThoHk, List<KhoiHk>> hep = delegate(double tuong, ThoHk t) { y.Clear(); KqHk q = Tinh(t, 6000); return PhuKienHk.Dung(q.Tuyen, q.Ts, null, y, tuong); };
        Func<string> cau = delegate { return string.Join("; ", y.ToArray()); };
        d = hep(400, thang);
        k.Dung("HK-PK tường 0,4 m, ống 600x300: quay quạt, côn sát quạt, van trước côn", La(Vai(d, "HK_QUAT")[0], 20, 0, 0, "Rong", 300, "Cao", 600) && Vai(d, "HK_CON").Exists(x => La(x, 19.25, 0, 0, "Rong1", 600, "Rong2", 300, "Dai", 450)) && La(Vai(d, "HK_VAN")[0], 18.85, 0, 0, "Rong", 600), In(d));
        k.Dung("  một lưu ý: chỗ trống mỗi bên, cỡ ống, cạnh dọc tường, khung không phải thân quạt, chưa cộng côn", y.Count == 1 && y[0].Contains("khoảng 0,20 m") && y[0].Contains("không phải cỡ thân quạt") && y[0].Contains("600x300") && y[0].Contains("cạnh 300 mm nằm dọc tường") && y[0].Contains("chưa cộng tổn thất") && y[0].Contains("Không quay được thì dời quạt"), cau());
        d = hep(200, thang);
        k.Dung("  tường 0,2 m: quay rồi vẫn chưa lọt, phải dời", La(Vai(d, "HK_QUAT")[0], 20, 0, 0, "Rong", 300) && y.Count == 1 && y[0].Contains("Vẫn chưa lọt, phải dời quạt"), cau());
        d = hep(600, thang);
        k.Dung("  tường đo 600, ống 600: máy dò có thể dư 50, quay cho chắc", La(Vai(d, "HK_QUAT")[0], 20, 0, 0, "Rong", 300, "Cao", 600) && y.Count == 1, In(d) + cau());
        foreach (double rong in new double[] { 0, 650, 2000 })
        {
            d = hep(rong, thang);
            k.Dung("  tường " + rong + " mm (0 = không rõ): để nguyên, không lưu ý", La(Vai(d, "HK_QUAT")[0], 20, 0, 0, "Rong", 600, "Cao", 300) && Vai(d, "HK_CON").Count == 1 && y.Count == 0, In(d) + cau());
        }
        d = hep(400, Co(Tho(q20, new double[] { 0, 0 }, chinh), 5, 0, 0, 500, 500));
        k.Dung("  ống vuông 500x500: quay không ích gì, chỉ nhắc dời", La(Vai(d, "HK_QUAT")[0], 20, 0, 0, "Rong", 500, "Cao", 500) && Vai(d, "HK_CON").Count == 0 && y.Count == 1 && y[0].EndsWith("phải dời quạt."), In(d) + cau()); y.Clear();

        // co cong 900 cách quạt 1,6 m, tường 0,55 m: côn 900 về 500 cần 600, co cong chiếm 900 nên nhường chỗ (co vuông 450): đoạn trống 700, côn 60 % là 400
        Func<double, List<KhoiHk>> coCon = delegate(double dai) { y.Clear(); KqHk q = Tinh(Tho(new double[] { 5, dai }, new double[] { 0, 0 }, D(0, 0, 5, 0, 5, dai)), 2000, "HK_CO", "900x500"); return PhuKienHk.Dung(q.Tuyen, q.Ts, null, y, 550); };
        d = coCon(1.6);
        k.Dung("HK-PK co cong sát quạt đã quay: đổi co vuông cho côn đủ dài, lưu ý có số nút", Vai(d, "HK_CO")[0].Chon["Kieu"] == "Vat 90" && Vai(d, "HK_CON").Count == 1 && Bang(Vai(d, "HK_CON")[0].So["Dai"], 400) && y.Exists(s => s.StartsWith("1 chỗ hẹp (nút ")) && !y.Exists(s => s.Contains("ngắn hơn")), In(d) + cau());
        d = coCon(1.3);
        k.Dung("  vẫn chật: côn 200, có nhắc", Bang(Vai(d, "HK_CON")[0].So["Dai"], 200) && y.Exists(s => s.StartsWith("1 côn chuyển phải vẽ ngắn hơn 300 mm")), In(d) + cau());
        d = coCon(3);
        k.Dung("  rộng chỗ: giữ co cong, côn 600", Vai(d, "HK_CO")[0].Chon["Kieu"] == "Cong 90" && Bang(Vai(d, "HK_CON")[0].So["Dai"], 600), In(d) + cau()); y.Clear();

        // co 900x500 vát chân 450, quạt nửa khung 250: đoạn 0,85 m chỉ còn 150 < van 200 ⇒ van lùi về đoạn trước, cách co 300; miệng ở chỗ co thì không được lùi
        ThoHk vanNgan = Tho(new double[] { 5, 0.85 }, new double[] { 0, 0 }, D(0, 0, 5, 0, 5, 0.85));
        d = Dung(Tinh(vanNgan, 2000, "HK_CO", "900x500", "HK_R", "0"), y);
        k.Dung("HK-PK đoạn vào quạt không đủ chỗ cho van: van ở đoạn trước", La(Vai(d, "HK_VAN")[0], 4.15, 0, 0, "Rong", 900) && y.Count == 0, In(d) + cau()); y.Clear();
        vanNgan = Tho(new double[] { 5, 0.85 }, new double[] { 0, 0, 5, 0 }, D(0, 0, 5, 0, 5, 0.85));
        d = Dung(Tinh(vanNgan, 2000, "HK_CO", "900x500", "HK_R", "0"), y);
        k.Dung("  chỗ co có miệng: van vẫn ở đoạn vào quạt", Vai(d, "HK_VAN").Count == 1 && Bang(Vai(d, "HK_VAN")[0].X, 5) && Vai(d, "HK_VAN")[0].Y > 0.4, In(d)); y.Clear();
        // miệng 400 cách co 1 m: van lùi về đoạn đó, đứng giữa mép miệng (4,2) và chân co (4,55), không đè miệng
        vanNgan = Tho(new double[] { 5, 0.85 }, new double[] { 0, 0, 4, 0 }, D(0, 0, 5, 0, 5, 0.85));
        d = Dung(Tinh(vanNgan, 2000, "HK_CO", "900x500", "HK_R", "0"), y);
        k.Dung("  miệng cách co 1 m: van đứng giữa miệng và co", La(Vai(d, "HK_VAN")[0], 4.375, 0, 0) && !y.Exists(s => s.Contains("van")), In(d) + cau()); y.Clear();
        vanNgan = Tho(new double[] { 5, 0.85 }, new double[] { 0, 0, 4.3, 0 }, D(0, 0, 5, 0, 5, 0.85));
        d = Dung(Tinh(vanNgan, 2000, "HK_CO", "900x500", "HK_R", "0"), y);
        k.Dung("  miệng cách co 0,7 m: hết chỗ, có nhắc tự dời van", y.Exists(s => s.Contains("van vẽ đè miệng hoặc phụ kiện")), In(d) + cau()); y.Clear();
    }

    // ---- bất biến ----

    /// Quét lại sau khi kéo Rong của ống o thêm 100 mm, cỡ mới đặt cách gốc block doc (m): chỉ số đoạn nhận cỡ sửa tay, -1 = mất.
    static int DoanKeo(KqHk kq, ThoHk t, KhoiHk o, double doc)
    {
        NutHk a = kq.Tuyen.Nut[o.Nut];
        ThoHk r = new ThoHk { Quat = t.Quat, Ong = t.Ong, Mieng = t.Mieng };
        r.Nhan.Add(new NhanHk { X = o.X + doc * Math.Cos(o.Goc), Y = o.Y + doc * Math.Sin(o.Goc), Goc = o.Goc, Rong = a.Rong + 100, Cao = a.Cao });
        return DungTuyenHk.Dung(r, null).Nut.FindIndex(x => x.CoTay);
    }

    static void BatBien(ThuKiem k, string ten, ThoHk t, double q)
    {
        List<string> y = new List<string>();
        KqHk kq = Tinh(t, q);
        List<KhoiHk> d = Dung(kq, y);
        List<string> hong = new List<string>();
        for (int i = 1; i < kq.Tuyen.Nut.Count; i++) { string s = PhuDoan(kq.Tuyen, d, i); if (s != "") hong.Add(s); }
        k.Dung("HK-PK " + ten + ": ống + chân + côn phủ kín từng đoạn, không chồng", hong.Count == 0, string.Join("; ", hong.ToArray()) + " / " + In(d));

        List<string> lac = new List<string>();
        foreach (KhoiHk o in Vai(d, "HK_ONG")) { int i = DoanKeo(kq, t, o, o.Giua); if (i != o.Nut) lac.Add(In(o) + " rơi vào đoạn " + i); }
        k.Dung("HK-PK " + ten + ": kéo rộng ống nào thì đúng đoạn đó đổi cỡ", lac.Count == 0, string.Join(" | ", lac.ToArray()));

        // so với bảng cột áp, tuyến bất lợi nhất; phụ kiện mẫu không khớp thì bảng vẫn tính nên trừ ra
        List<NutHk> nut = kq.Tuyen.Nut;
        Func<string, int> dong = dau => kq.Dong.Where(x => x.Loai == LoaiDong.PhuKien && x.Ten.StartsWith(dau, StringComparison.Ordinal) && !x.Ten.Contains("đứng trên ống xả")).Sum(x => x.SoLuong);
        int soCo = 0, soRe = 0, soDoi = 0, le = 0;
        for (int i = 1; i < nut.Count; i++)
        {
            int j = nut[i].Cha;
            if (!nut[i].BatLoi || j == 0) continue;
            KhoiHk p = d.Find(x => x.Nut == j && x.VaiTro != "HK_ONG" && x.VaiTro != "HK_CON" && x.VaiTro != "HK_VAN");
            if (p != null && p.VaiTro == "") { le++; continue; }
            if (p != null && p.VaiTro == "HK_CO") soCo++;
            else if (p != null && kq.Tuyen.GocRe(i) > 45) { soRe++; continue; }
            if (p != null && p.So.ContainsKey("Rong1") ? p.So["Rong1"] != p.So["Rong2"] : d.Exists(x => x.VaiTro == "HK_CON" && x.Nut == j)) soDoi++;
        }
        if (le == 0) k.Chu("HK-PK " + ten + ": số co, nhánh rẽ, đổi cỡ khớp bảng cột áp", soCo + " " + soRe + " " + soDoi, (dong("Co cong") + dong("Co vát")) + " " + dong("Nhánh rẽ") + " " + dong("Đổi cỡ"));

        double g = 30 * Math.PI / 180, cs = Math.Cos(g), sn = Math.Sin(g);
        Nhu(k, ten + ", xoay 30°", t, q, d, p => new double[] { p[0] * cs - p[1] * sn, p[0] * sn + p[1] * cs }, false);
        Nhu(k, ten + ", lật", t, q, d, p => new double[] { -p[0], p[1] }, true);
        Nhu(k, ten + ", dời gốc", t, q, d, p => new double[] { p[0] + 123.4, p[1] - 56.7 }, false);
    }

    /// Chân của phụ kiện tại nút về phía đoạn (bảng ở thiết kế, tính lại độc lập với mã).
    static double Chan(TuyenHk t, List<KhoiHk> d, int nut, int doan)
    {
        KhoiHk p = d.Find(x => x.Nut == nut && (nut == 0 ? x.VaiTro == "HK_QUAT" : x.VaiTro == "HK_CO" || x.VaiTro == "HK_TE" || x.VaiTro == "HK_THAP" || x.VaiTro == "HK_CHAC"));
        if (p == null) return 0;
        bool nhanh = nut != doan && t.GocRe(doan) > 45;
        double vat = p.So.ContainsKey("RongN") && p.Net.Count > 0 ? p.So["RongN"] / 4 : 100;
        switch (p.VaiTro)
        {
            case "HK_QUAT": return p.So["Cao"] / 2;
            case "HK_CO": return p.So["Rong"] * (p.Chon["Kieu"].Contains("45") ? 0.414213562 : p.Chon["Kieu"] == "Vat 90" ? 0.5 : 1);
            case "HK_CHAC": return (nhanh ? p.So["Rong"] : p.So["RongN"]) / 2 + 50 + vat;
            default: return nhanh ? p.So["Rong2"] / 2 + 50 + vat : p.So["RongN"] / 2 + (nut == doan ? vat : 100);
        }
    }

    static string PhuDoan(TuyenHk t, List<KhoiHk> d, int i)
    {
        NutHk a = t.Nut[i], b = t.Nut[a.Cha];
        double l = 1000 * Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y)), ux = (b.X - a.X) * 1000 / l, uy = (b.Y - a.Y) * 1000 / l;
        List<double[]> doan = new List<double[]> { new double[] { 0, Chan(t, d, i, i) }, new double[] { l - Chan(t, d, a.Cha, i), l } };
        foreach (KhoiHk x in d)
        {
            if (x.VaiTro != "HK_ONG" && x.VaiTro != "HK_CON") continue;
            double dx = (x.X - a.X) * 1000, dy = (x.Y - a.Y) * 1000, s = dx * ux + dy * uy;
            if (Math.Abs(dy * ux - dx * uy) > 0.1 || Math.Cos(x.Goc) * ux + Math.Sin(x.Goc) * uy < 0.9999) continue;
            double tu = Math.Max(0, s), den = Math.Min(l, s + x.So["Dai"]);
            if (den > tu + 1e-6) doan.Add(new double[] { tu, den });
        }
        doan = doan.OrderBy(x => x[0]).ThenBy(x => x[1]).ToList();
        for (int j = 1; j < doan.Count; j++) if (Math.Abs(doan[j][0] - doan[j - 1][1]) > 1) return "đoạn " + i + " hở hoặc chồng tại " + doan[j][0].ToString("0.0") + " / " + doan[j - 1][1].ToString("0.0");
        return "";
    }

    static void Nhu(ThuKiem k, string ten, ThoHk t, double q, List<KhoiHk> goc, Func<double[], double[]> f, bool lat)
    {
        ThoHk r = new ThoHk { Quat = f(t.Quat), Ong = t.Ong.ConvertAll(p => p.ConvertAll(x => f(x))) };
        foreach (MiengHk m in t.Mieng) { double[] p = f(new double[] { m.X, m.Y }); r.Mieng.Add(new MiengHk { X = p[0], Y = p[1], Rong = m.Rong, Cao = m.Cao }); }
        Func<double, double, double, double> huong = delegate(double x, double y, double g) { double[] a = f(new double[] { x, y }), b = f(new double[] { x + Math.Cos(g), y + Math.Sin(g) }); return Math.Atan2(b[1] - a[1], b[0] - a[0]); };
        foreach (NhanHk h in t.Nhan) { double[] p = f(new double[] { h.X, h.Y }); r.Nhan.Add(new NhanHk { X = p[0], Y = p[1], Goc = huong(h.X, h.Y, h.Goc), Rong = h.Rong, Cao = h.Cao }); }
        List<KhoiHk> moi = Dung(Tinh(r, q), new List<string>());
        List<string> mat = new List<string>();
        int so = moi.Count;
        foreach (KhoiHk x in goc)
        {
            double[] p = f(new double[] { x.X, x.Y }); double g = huong(x.X, x.Y, x.Goc);
            int i = moi.FindIndex(z => z.VaiTro == x.VaiTro && Math.Abs(z.X - p[0]) < 1e-3 && Math.Abs(z.Y - p[1]) < 1e-3 && z.So.Count == x.So.Count && x.So.All(s => Math.Abs(z.So[s.Key] - s.Value) < 1)
                && x.Chon.All(s => z.Chon[s.Key] == s.Value) && (x.VaiTro == "" || Math.Abs(Math.Sin((z.Goc - g) / (x.VaiTro == "HK_VAN" ? 1 : 2))) < 1e-4)
                && ((x.VaiTro != "HK_CO" && x.VaiTro != "HK_TE") || z.Lat == (x.Lat ^ lat)));
            if (i < 0) mat.Add(In(x)); else moi.RemoveAt(i);
        }
        k.Dung("HK-PK " + ten + ": cùng tập khối", mat.Count == 0 && so == goc.Count, "thiếu " + string.Join(" | ", mat.ToArray()) + " / thừa " + In(moi));
    }
}
