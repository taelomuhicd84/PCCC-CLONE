// Thu13_Phien.cs — phép tính 13 (hút khói): ô nhập, quét lại, tính trọn từ vùng tới file xuất. Số mong đợi: tính tay ghi ở từng ca.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;

public class Thu13_Phien
{
    public static void Chay(ThuKiem k)
    {
        k.CoMien("HK-O", ThamSoHk.TaoMacDinh());
        k.CoMien("HK-O vùng", ThamSoHk.TaoVung("HÀNH LANG", 60));
        string tam = PhienHutKhoi.ThuMucKq = Path.Combine(Path.GetTempPath(), "tkpccc_hk_" + Guid.NewGuid().ToString("N").Substring(0, 8));
        try { ChuaCoGi(k); TangHam(k); TronDuong(k); HanhLang(k); HaiVung(k); LonNhat(k); QuetLai(k); DoiTenHe(k); TuyenHeKhac(k); }
        finally { Moi(); PhienHutKhoi.ThuMucKq = null; if (Directory.Exists(tam)) Directory.Delete(tam, true); }
    }

    static void Moi()
    {
        PhienHutKhoi.Vung.Clear(); PhienHutKhoi.Ts = new List<ThamSo>(); PhienHutKhoi.Tho = null; PhienHutKhoi.Goc = null; PhienHutKhoi.BanVe = ""; PhienHutKhoi.HeVung = ""; PhienHutKhoi.LuuY.Clear();
    }
    static void Go(List<ThamSo> ds, string ma, string v) { ThamSo t = Hk.Tim(ds, ma); t.GiaTri = v; t.Nguon = NguonSo.Nhap; }
    static void Go(string ma, string v) { Go(PhienHutKhoi.DamBaoThamSo(), ma, v); }
    static List<double[]> Hcn(double x, double y, double rong, double cao) { return new List<double[]> { new double[] { x, y }, new double[] { x + rong, y }, new double[] { x + rong, y + cao }, new double[] { x, y + cao } }; }
    static VungHk Vung(string ten, double x, double y, double rong, double cao) { VungHk v = new VungHk(); v.Bien = Hcn(x, y, rong, cao); v.A = rong * cao; v.Ts = ThamSoHk.TaoVung(ten, v.A); return v; }
    static void Quet(string banVe, params VungHk[] v) { PhienHutKhoi.DatVung(banVe, v.ToList(), new double[] { 0, 0 }); }
    static void Quat(double x, double y) { PhienHutKhoi.Tho = new ThoHk { Quat = new double[] { x, y } }; }
    static string Loi(KqHk kq) { return string.Join(" | ", kq.Loi.ToArray()); }
    static bool Hien(string ma) { return PhienHutKhoi.DsHien().Exists(delegate(ThamSo t) { return t.Ma == ma; }); }

    static void ChuaCoGi(ThuKiem k)
    {
        Moi();
        KqHk kq = PhienHutKhoi.Tinh();
        k.Chua("HK-PHIEN chưa có gì: nói bấm nút nào", Loi(kq), "bấm Quét mặt bằng");
        k.Dung("  không ra số, không bảng", double.IsNaN(kq.QQuat) && kq.So.Bang.Count == 0 && PhienHutKhoi.KqJson(kq).Contains("\"q_quat\":null") && PhienHutKhoi.KqJson(kq).Contains("\"ket_luan\":null"), PhienHutKhoi.KqJson(kq));
        List<string> loi = new List<string>();
        k.Dung("  đề xuất khi chưa có vùng: null, có câu", PhienHutKhoi.DeXuat(loi) == null && loi.Count > 0 && PhienHutKhoi.LuuY.Count > 0);
        Go("HK_Q", "2000"); Go("HK_V", "mười hai");
        kq = PhienHutKhoi.Tinh();
        k.Dung("HK-PHIEN ô gõ sai: nêu tên ô, không tính", double.IsNaN(kq.QQuat) && Loi(kq).Contains("Vận tốc lớn nhất trong ống") && !Loi(kq).Contains("HK_"), Loi(kq));
        k.Chu("HK-PHIEN tên hệ trống", PhienHutKhoi.TenHe(), "HK-01");
    }

    // Ca tầng hầm: 203,764 Pa, ống xả dài nhất 25,318 m
    static void TangHam(ThuKiem k)
    {
        Moi();
        Go("HK_Q", "2000"); Go("HK_CO", "400x200"); Go("HK_R", "0,9"); Go("HK_D", "290"); Go("HK_H", "250");
        ThoHk t = PhienHutKhoi.Tho = new ThoHk { Quat = new double[] { 10.475, 2.682 } };
        t.Ong.Add(new List<double[]> { new double[] { 0, 0 }, new double[] { 1.398, 0 }, new double[] { 1.398, 2.682 }, new double[] { 10.475, 2.682 } });
        foreach (double[] p in new double[][] { new double[] { 0, 0 }, new double[] { 3.011, 2.682 }, new double[] { 8.015, 2.682 } }) t.Mieng.Add(new MiengHk { X = p[0], Y = p[1], Rong = 400, Cao = 200 });
        KqHk kq = PhienHutKhoi.Tinh();
        k.SoTuyetDoi("HK-PHIEN tầng hầm: H cần", kq.HCan, 203.76403959, 1e-6);
        k.SoTuyetDoi("HK-PHIEN tầng hầm: ống xả dài nhất", kq.XaMax, 25.318, 5e-4);
        k.Dung("  không vùng: không có phép so Q; 5 số tạm; ĐẠT", kq.So.Kiem.TrueForAll(delegate(PhepKiem p) { return p.Ten != "Lưu lượng quạt"; }) && kq.SoTam() == 5 && kq.So.KetLuan() == MucDat.Dat, kq.SoTam() + " " + kq.So.KetLuan());
        string js = PhienHutKhoi.KqJson(kq);
        k.Chu("  dòng JSON", js, "{\"q_tinh\":null,\"q_quat\":2000,\"h_can\":203.76404,\"h_chon\":250,\"xa_max\":25.318,\"kw\":0.277778,\"so_doan\":5,\"so_mieng\":3,\"co\":[\"400x200\",\"400x200\",\"400x200\",\"400x200\",\"400x200\"],\"tam\":5,\"ket_luan\":\"Dat\",\"loi\":[]}");
        Go("HK_LX", "5,0");
        k.Dung("  gõ lại 5,0: H như cũ, còn 4 số tạm", !(Math.Abs(PhienHutKhoi.Tinh().HCan - 203.76403959) > 1e-6) && PhienHutKhoi.Tinh().SoTam() == 4);
        Go("HK_Q", "3000");
        k.Dung("  đổi Q thì H đổi theo", PhienHutKhoi.Tinh().HCan > 300, PhienHutKhoi.Tinh().HCan.ToString());
        t.Mieng[1].Y += 1.2;
        kq = PhienHutKhoi.Tinh();
        k.Dung("  miệng xa ống: Q còn, H không có, lỗi vào JSON", kq.QQuat == 3000 && kq.Dong == null && double.IsNaN(kq.HCan) && kq.Tuyen.Loi.Count > 0 && PhienHutKhoi.KqJson(kq).Contains("cách tim ống"), PhienHutKhoi.KqJson(kq));
    }

    // Phòng 20 x 10 m, γ = 5: Pf = 0,38·√200 = 5,37401; G = 678,8·Pf·2,5^1,5 = 14.419,4 kg/h; Q = G·9,81/5 = 28.291 m³/h
    static void TronDuong(ThuKiem k)
    {
        Moi();
        Quet("a.dwg", Vung("PHÒNG", 0, 0, 20, 10)); Quat(22, 5);
        KqHk kq = PhienHutKhoi.Tinh();
        double q = Math.Round(678.8 * 0.38 * Math.Sqrt(200) * Math.Pow(2.5, 1.5) * 9.81 / 5);
        k.SoTuyetDoi("HK-PHIEN phòng 20 x 10: Q", kq.QQuat, q, 1e-9);
        k.Dung("  chưa có tuyến: có Q, bảng vùng, chưa có H", kq.Loi.Count == 0 && kq.Tuyen == null && double.IsNaN(kq.HCan) && kq.So.Bang.Count == 1, Loi(kq));
        List<string> loi = new List<string>();
        ThoHk t = PhienHutKhoi.DeXuat(loi);
        if (!k.Dung("  đề xuất được tuyến", t != null && t == PhienHutKhoi.Tho && loi.Count == 0, string.Join(" | ", loi.ToArray()))) return;
        // 28.291 / 5.000 ⇒ 6 miệng; q = 4.715 m³/h, 8 m/s ⇒ 0,1637 m² ⇒ 450x400
        k.Dung("  6 miệng 450x400", t.Mieng.Count == 6 && t.Mieng.TrueForAll(delegate(MiengHk m) { return m.Rong == 450 && m.Cao == 400; }), t.Mieng.Count + " x " + Hk.VietCo(t.Mieng[0].Rong, t.Mieng[0].Cao));
        kq = PhienHutKhoi.Tinh();
        k.Dung("  tính ra H, đủ bảng", kq.Loi.Count == 0 && kq.Tuyen.Loi.Count == 0 && kq.HCan > 0 && kq.HChon >= kq.HCan && kq.So.Bang.Count == 4, Loi(kq) + kq.HCan);
        PhienHutKhoi.LuuY.Add("câu thử của máy"); PhienHutKhoi.GhiThuyetMinh(kq);
        string html = PhienHutKhoi.GhiThuyetMinh(kq), xlsx = PhienHutKhoi.GhiExcel(kq);
        k.Dung("  ghi thuyết minh, Excel vào thư mục bản vẽ", File.Exists(html) && File.Exists(xlsx) && Path.GetDirectoryName(html) == PhienHutKhoi.ThuMucKq && Path.GetDirectoryName(xlsx) == PhienHutKhoi.ThuMucKq, html + " " + xlsx);
        string chu = File.ReadAllText(html);
        k.Dung("  thuyết minh có ảnh, câu tham khảo", chu.Contains("data:image/png") && chu.Contains(Hk.THAM_KHAO));
        string to2;
        using (ZipArchive z = new ZipArchive(File.OpenRead(xlsx), ZipArchiveMode.Read)) to2 = string.Join("", z.Entries.Where(e => e.FullName.StartsWith("xl/worksheets/sheet")).Select(e => { using (StreamReader r = new StreamReader(e.Open())) return r.ReadToEnd(); }).ToArray());
        k.Dung("  lưu ý của máy có trong thuyết minh (ghi hai lần vẫn một câu) và trong Excel", Regex.Matches(chu, "Lưu ý: Câu thử của máy").Count == 1 && to2.Contains("Câu thử của máy.") && to2.Contains("5. Lưu ý của máy"), Regex.Matches(chu, "Câu thử của máy").Count + "");
        PhienHutKhoi.Tho.OngDung = true; PhienHutKhoi.LuuHe(); PhienHutKhoi.MoHe(PhienHutKhoi.TenHe());
        k.Dung("  ống quay đứng: tính lại, đổi hệ rồi về vẫn nhớ, ảnh trong thuyết minh có nhãn", TrinhBayHk.Hinh(PhienHutKhoi.Tinh(), 0.25).Chu.Exists(c => c.Chu.StartsWith("ống đứng ")));
        PhienHutKhoi.Tho.CoVe = "100x100"; kq = PhienHutKhoi.Tinh();
        string coVe = kq.OngDung + " " + kq.Tuyen.LuuY.Exists(c => c.StartsWith("cỡ ống ở quạt đã đổi từ 100x100 thành "));
        PhienHutKhoi.Tho.CoVe = Hk.VietCo(kq.Tuyen.Nut[0].Rong, kq.Tuyen.Nut[0].Cao); kq = PhienHutKhoi.Tinh();
        k.Chu("  cỡ ống đổi sau lần vẽ: nhắc vẽ lại, bỏ dấu ống quay đứng cũ; còn cỡ lúc vẽ thì thôi", coVe + ", " + kq.OngDung + " " + kq.Tuyen.LuuY.Exists(c => c.StartsWith("cỡ ống ở quạt đã đổi")), "False True, True False");
        PhienHutKhoi.Tho.OngDung = false;
        PhienHutKhoi.LuuY.AddRange(new string[] { ThamSoHk.UocNgoai(ThamSoHk.TaoMacDinh(), ThamSoHk.TaoCongTrinh(), 1, 2), PhienHutKhoi.Vung[0].Ten() + ": máy đo cánh cửa lớn " + PhienHutKhoi.CUA_RA + " rộng 0,89 m." });
        Func<string> cauCu = delegate { PhienHutKhoi.Tinh(); return PhienHutKhoi.LuuY.Exists(s => s.StartsWith("Ống ngoài mặt bằng máy ước", StringComparison.Ordinal)) + " " + PhienHutKhoi.LuuY.Exists(s => s.Contains("0,89 m")); };
        ThamSo lx = Hk.Tim(PhienHutKhoi.Ts, "HK_LX"), vb = Hk.Tim(PhienHutKhoi.Vung[0].Ts, "HK_VB"); string giuLx = lx.GiaTri, giuVb = vb.GiaTri; NguonSo ngLx = lx.Nguon, ngVb = vb.Nguon;
        lx.Nguon = vb.Nguon = NguonSo.MacDinh; string cauMay = cauCu();
        lx.GiaTri = "12"; lx.Nguon = NguonSo.Nhap; cauMay += ", " + cauCu();
        ThamSo ten = Hk.Tim(PhienHutKhoi.Vung[0].Ts, "HK_VTEN"); string giuTen = ten.GiaTri; ten.GiaTri = "TÊN VỪA SỬA";
        vb.GiaTri = "1,2"; vb.Nguon = NguonSo.Nhap; cauMay += ", " + cauCu(); ten.GiaTri = giuTen;
        k.Chu("  gõ đè số máy ước, máy đo: câu lưu ý cũ của ô đó mất dù đã sửa Tên vùng, câu của ô khác còn", cauMay, "True True, False True, False False");
        lx.GiaTri = giuLx; lx.Nguon = ngLx; vb.GiaTri = giuVb; vb.Nguon = ngVb;
        double h = kq.HCan;
        Go("HK_DPM", "50");
        k.SoTuyetDoi("  miệng 30 thành 50 Pa: H tăng 20 · 1,1", PhienHutKhoi.Tinh().HCan - h, 22, 1e-6);
        Go("HK_MIENG", "300x300"); loi.Clear();
        k.Dung("  cỡ miệng gõ tay thắng máy chọn", PhienHutKhoi.DeXuat(loi).Mieng.TrueForAll(delegate(MiengHk m) { return m.Rong == 300 && m.Cao == 300; }));
        PhienHutKhoi.Tho.Quat = null; loi.Clear(); ThoHk cu = PhienHutKhoi.Tho;
        k.Dung("  mất quạt: không đề xuất, tuyến cũ còn, câu nói cách đặt quạt", PhienHutKhoi.DeXuat(loi) == null && PhienHutKhoi.Tho == cu && loi[0].Contains("điểm đặt quạt"), string.Join(" | ", loi.ToArray()));
    }

    // Hành lang công cộng, B 0,9, H 2,0: 16.286 m³/h
    static void HanhLang(ThuKiem k)
    {
        Moi();
        Quet("a.dwg", Vung("HÀNH LANG", 0, 0, 40, 2)); Quat(42, 1);
        KqHk kq = PhienHutKhoi.Tinh();
        k.Dung("HK-PHIEN hành lang thiếu bề rộng cửa: nêu tên vùng, tên ô, không ra số", double.IsNaN(kq.QQuat) && kq.Loi.Count == 1 && Loi(kq).Contains("HÀNH LANG") && Loi(kq).Contains("Rộng cánh cửa lớn nhất") && !Loi(kq).Contains("HK_"), Loi(kq));
        k.Dung("  hiện ô cửa, ẩn ô của phòng, ẩn ô nhiều vùng", Hien("HK_VB") && Hien("HK_VH") && Hien("HK_VKD") && !Hien("HK_VY") && !Hien("HK_VSPK") && !Hien("HK_GOP"));
        List<ThamSo> v = PhienHutKhoi.Vung[0].Ts;
        Go(v, "HK_VB", "0,9"); Go(v, "HK_VH", "2");
        k.SoTuyetDoi("  gõ 0,9: Q", PhienHutKhoi.Tinh().QQuat, 16286, 1e-9);
        Go(v, "HK_VLOAI", Hk.LOAI_VUNG[Hk.LOAI_HANH_LANG]);
        k.Dung("  nhà ở: ẩn ô số người", !Hien("HK_VKD") && Hien("HK_VB"));
        Go(v, "HK_VLOAI", Hk.LOAI_VUNG[0]);
        k.Dung("  thành phòng: ô cửa ẩn, ô lớp khói hiện", !Hien("HK_VB") && Hien("HK_VY"));
    }

    static void HaiVung(ThuKiem k)
    {
        Moi();
        Quet("a.dwg", Vung("KHO", 0, 0, 20, 10), Vung("HẦM XE", 20.2, 0, 20, 10)); Quat(42, 5);
        KqHk kq = PhienHutKhoi.Tinh();
        double q = PhienHutKhoi.Vung[0].Q;
        k.Dung("HK-PHIEN hai vùng: cộng", kq.QQuat == 2 * q && Hien("HK_GOP"), kq.QQuat + " " + q);
        k.Chu("  tên nhóm ô theo số thứ tự và tên", Hk.Tim(PhienHutKhoi.Vung[1].Ts, "HK_VA").Nhom, "Vùng 2 · HẦM XE");
        k.Chu("  có hầm xe: ống EI 60", Hk.Chu(PhienHutKhoi.Ts, "HK_EI"), "EI 60");
        Go("HK_GOP", Hk.Tim(PhienHutKhoi.Ts, "HK_GOP").LuaChon[1]);
        k.Dung("  lớn nhất", PhienHutKhoi.Tinh().QQuat == q);
        List<string> loi = new List<string>();
        ThoHk t = PhienHutKhoi.DeXuat(loi);
        kq = PhienHutKhoi.Tinh();
        k.Dung("  đề xuất rồi tính: hai vùng đều có miệng, ra H", t != null && t.Mieng.Exists(delegate(MiengHk m) { return m.Vung == 0; }) && t.Mieng.Exists(delegate(MiengHk m) { return m.Vung == 1; }) && kq.HCan > 0, string.Join(" | ", loi.ToArray()) + Loi(kq));
        Go(PhienHutKhoi.Vung[1].Ts, "HK_VTEN", "NHÀ XE"); PhienHutKhoi.DsHien();
        k.Chu("  tên khác của chỗ để xe cũng EI 60, kể cả ống xả đứng", Hk.Chu(PhienHutKhoi.Ts, "HK_EI") + PhienHutKhoi.EiXa(PhienHutKhoi.Ts), "EI 60EI 60");
        Go(PhienHutKhoi.Vung[1].Ts, "HK_VTEN", "KHO 2"); PhienHutKhoi.DsHien();
        k.Chu("  đổi tên, hết chữ hầm: về EI 30", Hk.Chu(PhienHutKhoi.Ts, "HK_EI"), "EI 30");
        k.Chu("  ống xả đứng EI 45", PhienHutKhoi.EiXa(PhienHutKhoi.Ts), "EI 45");
        Go("HK_EI", "EI 120"); PhienHutKhoi.DsHien();
        k.Chu("  người dùng chọn thì giữ", Hk.Chu(PhienHutKhoi.Ts, "HK_EI") + PhienHutKhoi.EiXa(PhienHutKhoi.Ts), "EI 120EI 120");
    }

    // Phòng 300 m² gần quạt, phòng 120 m² ở xa: Q = 34.649 và 21.914 m³/h; tuyến bất lợi là của phòng nhỏ
    static void LonNhat(ThuKiem k)
    {
        Moi();
        Quet("a.dwg", Vung("PHÒNG LỚN", 10, 0, 20, 15), Vung("PHÒNG NHỎ", 150, 0, 12, 10)); Quat(0, 5);
        PhienHutKhoi.Tho.Ong.Add(new List<double[]> { new double[] { 156, 5 }, new double[] { 0, 5 } });
        foreach (double x in new double[] { 156, 20 }) PhienHutKhoi.Tho.Mieng.Add(new MiengHk { X = x, Y = 5 });
        KqHk kq = PhienHutKhoi.Tinh();
        k.Chu("HK-PHIEN hai vùng cộng: bảng cột áp không có dòng giải thích lưu lượng", DongLuuLuong(kq), "");
        Go("HK_GOP", Hk.Tim(PhienHutKhoi.Ts, "HK_GOP").LuaChon[1]);
        kq = PhienHutKhoi.Tinh();
        if (!k.Dung("HK-PHIEN lớn nhất, phòng nhỏ ở xa: quạt 34.649, cột áp tính với 21.914", kq.QQuat == 34649 && kq.Dong != null && Math.Abs(kq.Dong.Find(delegate(DongCotAp d) { return d.Loai == LoaiDong.Ong; }).Q - 21914) < 1e-6, Loi(kq) + kq.QQuat)) return;
        k.Chu("  bảng cột áp nói tính cho vùng nào, quạt chọn theo Q nào", DongLuuLuong(kq), "Cột áp tính khi chỉ hút PHÒNG NHỎ, 21.914 m³/h; quạt chọn theo Q = 34.649 m³/h");
        string s;
        using (ZipArchive z = new ZipArchive(File.OpenRead(PhienHutKhoi.GhiExcel(kq)), ZipArchiveMode.Read))
        using (StreamReader r = new StreamReader(z.GetEntry("xl/worksheets/sheet1.xml").Open())) s = r.ReadToEnd();
        Match m = Regex.Match(s, @"MAX\(G30:G\d+\)\*([\d.]+),0\).*?<v>(.*?)</v>");
        k.Chu("  Excel: dòng lưu lượng hút là Q quạt", m.Groups[2].Value, "Lưu lượng hút 34.649 m3/h");
        k.SoTuyetDoi("  công thức sống của dòng đó ra cùng số", 21914 * double.Parse("0" + m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture), 34649, 0.01);
        Go("HK_Q", "20000");
        k.Chu("  thêm gõ đè Q: bảng in cả Q tính", DongLuuLuong(PhienHutKhoi.Tinh()), "Q do người dùng nhập: 20.000; Q tính: 34.649 m³/h|Cột áp tính khi chỉ hút PHÒNG NHỎ, 12.649 m³/h; quạt chọn theo Q = 20.000 m³/h");
    }
    static string DongLuuLuong(KqHk kq) { return string.Join("|", TrinhBayHk.Bang(kq, false)[0].Hang.FindAll(delegate(string[] h) { return h[1].StartsWith("Lưu lượng"); }).ConvertAll(delegate(string[] h) { return h[2]; }).ToArray()); }

    // Phiên chỉ giữ vùng, số gõ của một hệ: đổi tên hệ mà chưa quét lại thì không được ra ĐẠT im lặng
    static void DoiTenHe(ThuKiem k)
    {
        const string PHEP = "Vùng của hệ đang mở";
        Moi(); Go("HK_TEN", "HK-01"); Quet("a.dwg", Vung("KHO", 0, 0, 20, 10)); Go("HK_H", "850");
        k.Dung("HK-HE đúng hệ: không có phép kiểm thừa", PhienHutKhoi.HeKhac() == "" && !PhienHutKhoi.Tinh().So.Kiem.Exists(delegate(PhepKiem p) { return p.Ten == PHEP; }));
        Go("HK_TEN", "HK-02");
        PhepKiem q = PhienHutKhoi.Tinh().So.Kiem.Find(delegate(PhepKiem p) { return p.Ten == PHEP; });
        k.Dung("  đổi tên, chưa quét lại: CẢNH BÁO, nêu hệ đang giữ và việc phải làm", q != null && q.Muc == MucDat.CanhBao && q.GiaTri.Contains("HK-01") && q.GhiChu.Contains("Quét mặt bằng"), q == null ? "" : q.GiaTri + q.GhiChu);
        Quet("a.dwg", Vung("KHO 2", 50, 0, 20, 10));
        k.Dung("  quét cho hệ mới: hết cảnh báo, nhắc số gõ của hệ trước", PhienHutKhoi.HeKhac() == "" && PhienHutKhoi.LuuY.Exists(delegate(string s) { return s.Contains("HK-01 vẫn dùng cho HK-02") && s.Contains("Cột áp quạt chọn"); }), string.Join(" | ", PhienHutKhoi.LuuY.ToArray()));
        Quet("a.dwg", Vung("KHO 2", 50, 0, 20, 10));
        k.Dung("  quét lại cùng hệ: không nhắc nữa", PhienHutKhoi.LuuY.Count == 0, string.Join(" | ", PhienHutKhoi.LuuY.ToArray()));
    }

    // Gõ Tên hệ khác rồi bấm nút 2, 3, 4 là phiên giữ tuyến hệ kia; quay lại hệ cũ thì không được tính tuyến đó với vùng của hệ cũ
    static void TuyenHeKhac(ThuKiem k)
    {
        Moi(); Go("HK_TEN", "HK-01"); Quet("a.dwg", Vung("KHO", 0, 0, 20, 10)); Quat(22, 5); PhienHutKhoi.DeXuat(new List<string>()); PhienHutKhoi.Tho.He = "HK-01";
        double h = PhienHutKhoi.Tinh().HCan; ThoHk cu = PhienHutKhoi.Tho;
        Go("HK_TEN", "HK-02"); KqHk kq = PhienHutKhoi.Tinh();
        k.Dung("HK-HE chỉ gõ tên, chưa bấm nút nào: vẫn tuyến, vùng một hệ, chỉ CẢNH BÁO", h > 0 && kq.HCan == h && kq.Loi.Count == 0, Loi(kq));
        Quat(22, 5); PhienHutKhoi.DeXuat(new List<string>()); PhienHutKhoi.Tho.He = "HK-02"; PhienHutKhoi.LuuY.Add("Đã chuyển 5" + PhienHutKhoi.CauChuyen("HK-01") + "HK-02: chọn nhầm thì Undo."); kq = PhienHutKhoi.Tinh();
        k.Dung("  bấm 3: vùng HK-01, tuyến HK-02 thì không ra cột áp, câu của lệnh vừa chạy còn", double.IsNaN(kq.HCan) && Loi(kq).Contains("là của hệ HK-01, bấm Quét mặt bằng") && PhienHutKhoi.LuuY.Exists(s => s.StartsWith("Đã chuyển 5")), Loi(kq));
        Go("HK_TEN", "HK-01"); PhienHutKhoi.LuuHe(); PhienHutKhoi.LuuY.Add("Câu của HK-02."); kq = PhienHutKhoi.Tinh();
        const string CHI = "Tuyến đang giữ là của hệ HK-02, bấm Quét lại tuyến rồi Enter để đọc tuyến của HK-01.";
        k.Dung("  gõ lại tên cũ: vẫn chặn, chỉ nút phải bấm, hết câu của hệ kia, còn câu báo hệ này vừa mất nét; JSON không kết luận", double.IsNaN(kq.HCan) && !double.IsNaN(kq.QQuat) && Loi(kq) == CHI && PhienHutKhoi.LuuY.Count == 1 && PhienHutKhoi.LuuY[0].StartsWith("Đã chuyển 5") && PhienHutKhoi.KqJson(kq).Contains("\"ket_luan\":null") && PhienHutKhoi.TomTat(kq).KetLuan == "CHƯA TÍNH ĐƯỢC CỘT ÁP", Loi(kq));
        k.Dung("  cất rồi mở lại ở hộp chọn hệ: vẫn chặn", PhienHutKhoi.MoHe("HK-01") && Loi(PhienHutKhoi.Tinh()) == CHI, Loi(PhienHutKhoi.Tinh()));
        PhienHutKhoi.Tho = cu; k.Dung("  đọc lại đúng tuyến: ra số như cũ", PhienHutKhoi.Tinh().HCan == h);
        PhienHutKhoi.Tho = new ThoHk { He = "HK-02" }; k.Dung("  hệ kia chưa có tuyến: không báo đang giữ tuyến của nó, chỉ nút đọc lại tuyến hệ này", Loi(PhienHutKhoi.Tinh()) == "Chưa đọc lại tuyến của HK-01, bấm Quét lại tuyến rồi Enter; chưa vẽ tuyến thì bấm Đề xuất tuyến.", Loi(PhienHutKhoi.Tinh()));

        // 60 m hành lang cần từ 2 miệng trở lên, gõ 1
        Moi(); VungHk hl = Vung("HÀNH LANG", 0, 0, 60, 2); Go(hl.Ts, "HK_VB", "0,9"); Go(hl.Ts, "HK_VN", "1"); Quet("a.dwg", hl); Quat(62, 1); PhienHutKhoi.DeXuat(new List<string>());
        Func<bool> con = delegate { PhienHutKhoi.Tinh(); return PhienHutKhoi.LuuY.Exists(delegate(string s) { return s.Contains("nhiều hơn 1 miệng đã gõ"); }); };
        bool truoc = con(); Go(PhienHutKhoi.Vung[0].Ts, "HK_VN", "2");
        k.Dung("HK-HE sửa ô Số miệng: hết câu nhiều hơn số miệng đã gõ", truoc && !con(), truoc + "");

        // số gõ chỉ còn ở hệ đã cất
        Moi(); Quet("a.dwg", Vung("KHO", 0, 0, 20, 10)); Go("HK_LX", "30"); PhienHutKhoi.LuuHe(); PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh(); Quet("b.dwg");
        k.Dung("HK-HE sang bản vẽ khác: số gõ ở hệ đã cất cũng báo là bỏ", PhienHutKhoi.LuuY.Count == 1 && PhienHutKhoi.LuuY[0].Contains("a.dwg"), string.Join(" | ", PhienHutKhoi.LuuY.ToArray()));
    }

    static void QuetLai(ThuKiem k)
    {
        Moi();
        Quet("a.dwg", Vung("KHO", 0, 0, 20, 10), Vung("P2", 30, 0, 5, 5)); Quat(22, 5);
        Go(PhienHutKhoi.Vung[0].Ts, "HK_VY", "3"); Go(PhienHutKhoi.Vung[1].Ts, "HK_VY", "2,2"); Go("HK_DPM", "45");
        VungHk lai = Vung("KHO", 0.05, 0, 20, 10); lai.Lo.Add(Hcn(8, 3, 4, 4)); lai.A = 184; Hk.Tim(lai.Ts, "HK_VA").GiaTri = "184,00";
        Quet("A.DWG", Vung("P9", 0, 20, 6, 6), lai);
        List<ThamSo> v = PhienHutKhoi.Vung[1].Ts;
        k.Dung("HK-PHIEN quét lại, thêm lõi thang: giữ số gõ, lấy diện tích mới", Hk.Chu(v, "HK_VY") == "3" && Hk.Chu(v, "HK_VA") == "184,00" && Hk.Tim(v, "HK_VY").Nguon == NguonSo.Nhap, Hk.Chu(v, "HK_VY"));
        k.Dung("  vùng mới không lấy số vùng khác; ô chung, quạt còn", Hk.Tam(PhienHutKhoi.Vung[0].Ts, "HK_VY") && Hk.Chu(PhienHutKhoi.Ts, "HK_DPM") == "45" && PhienHutKhoi.Tho != null);
        k.Dung("  báo vùng mất số", PhienHutKhoi.LuuY.Count == 1 && PhienHutKhoi.LuuY[0].Contains("P2"), string.Join(" | ", PhienHutKhoi.LuuY.ToArray()));
        PhienHutKhoi.DatVung("a.dwg", PhienHutKhoi.Vung, null);
        k.Dung("  đưa lại chính danh sách đang giữ: không mất vùng", PhienHutKhoi.Vung.Count == 2 && PhienHutKhoi.LuuY.Count == 0);
        PhienHutKhoi.DatVung("b.dwg", new List<VungHk>(), null);
        k.Dung("HK-PHIEN sang bản vẽ khác: bỏ hết, có báo", PhienHutKhoi.Vung.Count == 0 && PhienHutKhoi.Tho == null && PhienHutKhoi.Goc == null && Hk.Chu(PhienHutKhoi.DamBaoThamSo(), "HK_DPM") == "30" && PhienHutKhoi.LuuY.Count == 1 && PhienHutKhoi.LuuY[0].Contains("a.dwg"), string.Join(" | ", PhienHutKhoi.LuuY.ToArray()));
        k.Dung("  nhận bản vẽ không phân biệt hoa thường", PhienHutKhoi.KhacBanVe("a.dwg") && !PhienHutKhoi.KhacBanVe("B.DWG"));
    }
}
