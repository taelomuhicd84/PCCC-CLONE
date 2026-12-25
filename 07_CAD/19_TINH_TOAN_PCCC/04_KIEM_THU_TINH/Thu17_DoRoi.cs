// Thu17_DoRoi.cs — phép tính 17 (độ rọi đèn sự cố, biển exit): đáp số tay mục 7 của 01_TRI_THUC_TINH/17_DO_ROI_SU_CO.md, tim đường, phân loại phòng, phép kiểm,
// đề xuất đèn, quét lại, thứ tự đưa vào không đổi kết quả, JSON có nguyên văn, mọi mã DR_* có dòng trong bảng mục 3 (đích nút ?).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.DoRoi;

public class Thu17_DoRoi
{
    const double TOL = 1e-9;

    public static void Chay(ThuKiem k)
    {
        k.NguyenVan("DR-JSON", DocJson.Doc(TimDuLieu.FileDuLieu(PhienDoRoi.DU_LIEU)), 18);
        k.CoMien("DR-O", PhienDoRoi.TaoMacDinh());
        Quang(k); Tim(k); Loai(k); HanhLang(k); RongHon(k); TrongPhong(k); Bien(k); LoiDi(k); Loa(k); Them(k); ThuTu(k); QuetLai(k); ONhap(k); Soat(k); TriThuc(k);
    }

    // ----- dựng số liệu -----
    static double[] D(double x, double y) { return new double[] { x, y }; }
    static List<double[]> Hcn(double x0, double y0, double x1, double y1) { return new List<double[]> { D(x0, y0), D(x1, y0), D(x1, y1), D(x0, y1) }; }

    /// Lưới bước b căn từ góc hộp bao, cách ranh tính tới cạnh gần nhất (thay LuoiDiem của nền chung).
    static PhongDr P(string ten, List<double[]> bien, double b = 0.25)
    {
        PhongDr p = new PhongDr { Ten = ten, Bien = bien };
        double x0 = bien.Min(q => q[0]), y0 = bien.Min(q => q[1]), x1 = bien.Max(q => q[0]), y1 = bien.Max(q => q[1]);
        for (double x = x0 + b / 2; x < x1; x += b)
            for (double y = y0 + b / 2; y < y1; y += b)
                if (TimDuong.Trong(new List<List<double[]>> { bien }, D(x, y))) p.Luoi.Add(new double[] { x, y, Ranh(bien, x, y) });
        return p;
    }
    static double Ranh(List<double[]> v, double x, double y)
    {
        double m = double.MaxValue;
        for (int i = 0, j = v.Count - 1; i < v.Count; j = i++)
        {
            double dx = v[i][0] - v[j][0], dy = v[i][1] - v[j][1], t = Math.Max(0, Math.Min(1, ((x - v[j][0]) * dx + (y - v[j][1]) * dy) / (dx * dx + dy * dy)));
            m = Math.Min(m, TinhDoRoi.Cach(D(x, y), D(v[j][0] + t * dx, v[j][1] + t * dy)));
        }
        return m;
    }
    static TbDr T(double x, double y) { return new TbDr { X = x, Y = y }; }

    /// Phiên mới một bản vẽ: đèn Φ = 100 lm, β = 120° (m = 1), cao 2,5 m, MF = 1, bước 0,25 m.
    static void Moi(params PhongDr[] ds)
    {
        PhienDoRoi.DatQuet("moi_" + (dem++) + ".dwg", ds.ToList(), null);
        foreach (LoaiDen d in PhienDoRoi.Den) { d.Phi = "100"; d.Beta = "120"; }
        Dat("DR_MF", "1");
    }
    static int dem;
    static void Dat(string ma, string v) { ThamSo t = PhienDoRoi.Tim(PhienDoRoi.DamBaoThamSo(), ma); t.GiaTri = v; t.Nguon = NguonSo.Nhap; }
    /// Cách xét đường rộng hơn 2 m: 0 = chia dải, 1 = như khoảng trống.
    static void Cach(int i) { ThamSo t = PhienDoRoi.Tim(PhienDoRoi.DamBaoThamSo(), "DR_RONG_HON"); if (t != null) { t.GiaTri = t.LuaChon[i]; t.Nguon = NguonSo.Nhap; } }
    static PhepKiem Kiem(KqDoRoi q, string duoi) { return q.So.Kiem.Find(p => p.Ten.Contains(duoi)); }
    static string Muc(KqDoRoi q, string duoi) { PhepKiem p = Kiem(q, duoi); return p == null ? "(không có)" : p.Muc.ToString(); }

    /// m = −ln 2 / ln cos(β/2): β = 120° ⇒ cos 60° = 1/2 ⇒ m = 1; β = 90° ⇒ cos 45° = 2^(−1/2) ⇒ m = 2.
    static void Quang(ThuKiem k)
    {
        k.So("DR-Q β = 120° ⇒ m = 1", QuangDen.SoMu(120), 1, TOL);
        k.So("DR-Q β = 90° ⇒ m = 2", QuangDen.SoMu(90), 2, TOL);
        QuangDen a = QuangDen.TuQuangThong(100, 120), b = QuangDen.TuCuongDo(50, 90); string loi;
        k.So("DR-Q Φ = 100 lm, m = 1 ⇒ I0 = 100/π = 31,831 cd", a.I0, 31.830988618, TOL);
        k.So("DR-Q Φ = 100 lm, m = 2 ⇒ I0 = 300/2π = 47,746 cd", QuangDen.TuQuangThong(100, 90).I0, 47.746482928, TOL);
        double tp = 0; for (int i = 0; i < 9000; i++) { double t = (i + 0.5) * Math.PI / 18000; tp += 2 * Math.PI * a.I(Math.Cos(t)) * Math.Sin(t) * Math.PI / 18000; }
        k.So("DR-Q cộng I(θ) khắp nửa cầu trả lại đủ 100 lm", tp, 100, 1e-6);
        k.So("DR-Q I(β/2) = I0/2", b.I(Math.Cos(Math.PI / 4)), 25, TOL);
        k.So("DR-Q ngay dưới đèn cao 2,5 m: 31,831/6,25 = 5,093 lux", TinhDoRoi.E(a, 2.5, 0, 0, 1), 31.830988618 / 6.25, TOL);
        k.So("DR-Q cách ngang bằng cao lắp, m = 1: I0/(4H²) = 1,2732 lux", TinhDoRoi.E(a, 2.5, 1.5, 2, 1), 31.830988618 / 25, TOL);
        k.So("DR-Q MF nhân thẳng vào E", TinhDoRoi.E(a, 2.5, 1, 0, 0.8), 0.8 * TinhDoRoi.E(a, 2.5, 1, 0, 1), TOL);
        QuangDen g = QuangDen.TuBang("0:100; 60:40; 80:10", out loi);
        k.Dung("DR-Q bảng cường độ: 30° ⇒ 70, 70° ⇒ 25, quá 80° ⇒ 0", loi == "" && Math.Abs(g.I(Math.Cos(Math.PI / 6)) - 70) < 1e-9 && Math.Abs(g.I(Math.Cos(70 * Math.PI / 180)) - 25) < 1e-9 && g.I(Math.Cos(81 * Math.PI / 180)) == 0, loi);
        k.Dung("DR-Q bảng cánh dơi: lớn nhất ở giữa bảng, trong 60 – 90° là 40", QuangDen.TuBang("0:50;45:120;60:40", out loi).IMax(0, 90) == 120 && Math.Abs(g.IMax(60, 90) - 40) < 1e-9);
        k.Dung("DR-Q bảng có số lẻ kiểu Việt Nam", (g = QuangDen.TuBang("0:12,5;22,5:10", out loi)) != null && Math.Abs(g.I(1) - 12.5) < 1e-9, loi);
        foreach (string s in new string[] { "", "0:100", "10:100;20:50", "0:100;30:90;30:80", "0:100;95:1", "0:-1;30:2", "0:a;30:2", "0 100;30 2", "0:0;30:0" })
            k.Dung("DR-Q bảng sai \"" + s + "\" bị từ chối", QuangDen.TuBang(s, out loi) == null && loi != "");
        List<DenTinh> hai = new List<DenTinh> { new DenTinh { H = 2.5, Q = a }, new DenTinh { X = 4, H = 2.5, Q = a } };
        double e1 = TinhDoRoi.E(a, 2.5, 1, 0, 1), e2 = TinhDoRoi.E(a, 2.5, 3, 0, 1);
        k.So("DR-Q hai đèn cộng dồn", TinhDoRoi.Tong(hai, 1, null, 1, 0), e1 + e2, TOL);
        k.So("DR-Q đèn thứ hai bị chắn thì bỏ", TinhDoRoi.Tong(hai, 1, (i, x, y) => i == 0, 1, 0), e1, TOL);
        k.Dung("DR-Q làm tròn bất lợi: 0,4999 ⇒ 0,49; 0,5 ⇒ 0,5; 40,01 ⇒ 40,1; 0,1 + 0,2 ⇒ 0,3", TinhDoRoi.Xuong(0.4999, 2) == 0.49 && TinhDoRoi.Xuong(0.5, 2) == 0.5 && TinhDoRoi.Len(40.01, 1) == 40.1 && TinhDoRoi.Xuong(0.1 + 0.2, 2) == 0.3 && TinhDoRoi.Len(0.1 + 0.2, 2) == 0.3);
        int[] d; k.So("DR-Q biển ở x = 0; 10; 35: khoảng lớn nhất 25 m", TinhDoRoi.KhoangCachBien(new List<double[]> { D(35, 0), D(0, 0), D(10, 0) }, out d), 25, TOL);
        k.So("DR-Q L = 25 m, Z = 200 ⇒ h = 0,125 m", TinhDoRoi.CaoBien(25, 200), 0.125, TOL);
    }

    static string In(List<NhanhTim> ds) { return string.Join(" | ", ds.Select(n => SoVn.Inv(n.X0, 2) + "," + SoVn.Inv(n.Y0, 2) + ">" + SoVn.Inv(n.X1, 2) + "," + SoVn.Inv(n.Y1, 2) + " w" + SoVn.Inv(n.Rong, 2)).ToArray()); }
    static List<double[]> Xoay(List<double[]> d, double do_) { double r = do_ * Math.PI / 180; return d.Select(p => D(p[0] * Math.Cos(r) - p[1] * Math.Sin(r) + 100, p[0] * Math.Sin(r) + p[1] * Math.Cos(r) - 50)).ToList(); }

    static void Tim(ThuKiem k)
    {
        k.Chu("DR-T hành lang thẳng 20 × 1,5", In(TimDuong.Tim(Hcn(0, 0, 20, 1.5), null)), "0.00,0.75>20.00,0.75 w1.50");
        List<double[]> l = new List<double[]> { D(0, 0), D(10, 0), D(10, 1.6), D(1.6, 1.6), D(1.6, 8), D(0, 8) };
        k.Chu("DR-T chữ L: hai nhánh gặp nhau ở góc (0,8; 0,8)", In(TimDuong.Tim(l, null)), "0.80,0.80>0.80,8.00 w1.60 | 0.80,0.80>10.00,0.80 w1.60");
        List<double[]> t = new List<double[]> { D(0, 0), D(12, 0), D(12, 1.6), D(7, 1.6), D(7, 8), D(5, 8), D(5, 1.6), D(0, 1.6) };
        k.Chu("DR-T chữ T: nhánh ngang liền qua chỗ rẽ, nhánh đứng xuống tới tim nhánh ngang", In(TimDuong.Tim(t, null)), "0.00,0.80>12.00,0.80 w1.60 | 6.00,0.80>6.00,8.00 w2.00");
        List<double[]> hoc = new List<double[]> { D(0, 0), D(4, 0), D(4, -0.2), D(5, -0.2), D(5, 0), D(20, 0), D(20, 1.5), D(0, 1.5) };
        k.Chu("DR-T hốc cửa sâu 0,2 m không cắt tim, không đổi bề rộng", In(TimDuong.Tim(hoc, null)), "0.00,0.75>20.00,0.75 w1.50");
        List<NhanhTim> vong = TimDuong.Tim(Hcn(0, 0, 12, 10), new List<List<double[]>> { Hcn(1.6, 1.6, 10.4, 8.4) });
        k.Dung("DR-T hành lang vòng quanh lõi: bốn nhánh rộng 1,6 khép góc", vong.Count == 4 && vong.TrueForAll(n => Math.Abs(n.Rong - 1.6) < 1e-6) && Math.Abs(vong.Sum(n => n.Dai) - 2 * (10.4 + 8.4)) < 1e-6, In(vong));
        foreach (double g in new double[] { 30, 90, 137 })
        {
            List<NhanhTim> x = TimDuong.Tim(Xoay(l, g), null);
            k.Dung("DR-T chữ L xoay " + g + "°: vẫn hai nhánh 7,2 và 9,2 m, rộng 1,6", x.Count == 2 && Math.Abs(x.Min(n => n.Dai) - 7.2) < 0.02 && Math.Abs(x.Max(n => n.Dai) - 9.2) < 0.02 && x.TrueForAll(n => Math.Abs(n.Rong - 1.6) < 0.01), In(x));
        }
    }

    static string L(PhongDr p) { PhanLoaiPhong.Xet(p); return p.LoaiMay + "|" + p.Dieu; }
    static void Loai(ThuKiem k)
    {
        foreach (string[] c in new string[][] { new string[] { "HÀNH LANG", "DuongThoatNan|5.1.1 b" }, new string[] { "Sảnh thang máy", "KhoangTrong|5.1.1 b" }, new string[] { "GARA XE MÁY", "KhoangTrong|5.1.1 e" }, new string[] { "KHU ĐỂ XE", "KhoangTrong|5.1.1 e" },
            new string[] { "P. MÁY PHÁT ĐIỆN", "KhoangTrong|5.1.1 g" }, new string[] { "P. KỸ THUẬT THANG MÁY", "KhoangTrong|5.1.1 g" }, new string[] { "PHÒNG BƠM", "KhoangTrong|5.1.1 h" }, new string[] { "BUỒNG THANG BỘ N1", "KhoangTrong|5.1.1 a" },
            new string[] { "BUỒNG THANG MÁY", "KhongCan|" }, new string[] { "WC NAM", "KhongCan|" }, new string[] { "PHÒNG TRỰC ĐIỀU KHIỂN CHỐNG CHÁY", "KhoangTrong|5.1.1 h" } })
            k.Chu("DR-L " + c[0], L(P(c[0], Hcn(0, 0, 20, 20), 1)), c[1]);
        PhongDr p = P("VĂN PHÒNG", Hcn(0, 0, 12, 5), 0.5);
        p.CuaRa.Add(D(0, 0)); k.Dung("DR-L 12 × 5, cửa ở góc: xa nhất đúng 13 m ⇒ không cần (5.1.1 f đòi lớn hơn 13)", L(p) == "KhongCan|5.1.1 f" && p.XaNhat == 13, L(p) + " " + p.XaNhat);
        p = P("VĂN PHÒNG", Hcn(0, 0, 12.1, 5), 0.5); p.CuaRa.Add(D(0, 0));
        k.Chu("DR-L 12,1 × 5: 13,1 m ⇒ khoảng trống", L(p), "KhoangTrong|5.1.1 f");
        p.CuaRa.Add(D(12.1, 5)); k.Chu("DR-L thêm lối ra góc đối diện ⇒ không cần", L(p), "KhongCan|5.1.1 f");
        p.PhuongTien.Add(D(1, 1)); k.Chu("DR-L không cần mà có phương tiện PCCC ⇒ chỗ đặt phương tiện", L(p), "PhuongTien|5.1.1 h, 5.1.6");
        p = P("VĂN PHÒNG", Hcn(0, 0, 20, 10), 1); k.Dung("DR-L phòng lớn không đọc được cửa: coi là cần, ghi chưa rõ", L(p) == "KhoangTrong|5.1.1 f" && p.ChuaRo, L(p));
        p = P("VĂN PHÒNG", Hcn(0, 0, 6, 5), 1); k.Dung("DR-L phòng nhỏ không đọc được cửa: chéo 7,81 m ⇒ chắc chắn không cần", L(p) == "KhongCan|5.1.1 f" && !p.ChuaRo, L(p));
        p = P("", Hcn(0, 0, 20, 1.5)); p.HanhLang = true; k.Chu("DR-L không tên, hình hành lang", L(p), "DuongThoatNan|5.1.1 b");
    }

    /// Hành lang 10 × 1,5 m, một đèn giữa cao 2,5 m, I0 = 100/π cd, m = 1: E(d) = I0·H²/(H² + d²)².
    /// Trung bình dọc tim = (2/10)·∫0..5 E dd = 0,2·I0·H²·[d/(2H²(H² + d²)) + atan(d/H)/(2H³)] = 0,2·I0·[5/(2·31,25) + 1,107149/(2·2,5)] = 0,2·31,83099·0,3014298 = 1,918959.
    static void HanhLang(ThuKiem k)
    {
        PhongDr p = P("HÀNH LANG", Hcn(0, 0, 10, 1.5)); p.Den.Add(T(5, 0.75)); Moi(p);
        KqDoRoi q = PhienDoRoi.Tinh(); KqPhongDr r = q.Phong[0];
        double tb = 0; int n = 0; for (int i = 0; i < r.E.Length; i++) if (r.Bai.Diem[i].Tim) { tb += r.E[i]; n++; }
        k.Dung("DR-H 40 điểm tim (10 m, bước 0,25)", n == 40, n.ToString());
        k.SoTuyetDoi("DR-H trung bình dọc tim = tích phân 1,91896 lux", tb / n, 1.918959, 5e-4);
        double i0 = 100 / Math.PI, xa = 6.25 + 4.99 * 4.99 + 0.375 * 0.375; // đầu hành lang lùi 1 cm: cách 4,99 m, mép dải 0,375 m
        k.So("DR-H mép dải giữa ở cuối hành lang", r.E[r.Xet.IMin], i0 * 6.25 / (xa * xa), TOL);
        k.Dung("DR-H in và so 0,20 lux ⇒ dải giữa KHÔNG ĐẠT, trung bình 1,91 ĐẠT", r.Xet.Min == 0.2 && r.Xet.Tb == 1.91 && Muc(q, "dải giữa rộng 0,75 m") == "KhongDat" && Muc(q, "trung bình dọc tim") == "Dat", r.Xet.Min + " " + r.Xet.Tb);
        // đầu tim (4,99 m): 31,831·6,25/(6,25 + 24,9001)² = 198,944/970,329 = 0,2050
        k.Chu("DR-H in thêm trị nhỏ nhất dọc tim (hình A.2)", Kiem(q, "trung bình dọc tim").GiaTri, "1,91 lux; nhỏ nhất dọc tim 0,2 lux");
        k.Dung("DR-H nhỏ nhất dọc tim dưới 1 lux: vẫn kết luận theo trung bình, ghi rõ hình A.2", Kiem(q, "trung bình dọc tim").GhiChu.Contains("hình A.2") && Kiem(q, "trung bình dọc tim").GhiChu.Contains("bản chép"), Kiem(q, "trung bình dọc tim").GhiChu);
        double max = i0 * 6.25 / Math.Pow(6.25 + 0.125 * 0.125, 2), min = i0 * 6.25 / Math.Pow(6.25 + 4.99 * 4.99, 2);
        k.So("DR-H lớn nhất / nhỏ nhất dọc tim, làm tròn lên", r.Xet.TySo, Math.Ceiling(max / min * 10) / 10, TOL);
        k.Dung("DR-H kết luận chung KHÔNG ĐẠT, bảng tô đúng mức", q.So.KetLuan() == MucDat.KhongDat && r.Muc == MucDat.KhongDat && q.So.Bang[0].MucHang[0] == MucDat.KhongDat);
        BuocTinh b = q.So.Buoc.Find(x => x.Ten.Contains("điểm thấp nhất"));
        k.Dung("DR-H bước điểm thấp nhất in đủ số thay vào", b.ThaySo.Contains("/31,2907") && b.KetQua == "0,2" && b.CanCu.Contains("5.1.2"), b.ThaySo + " ⇒ " + b.KetQua);
        k.Chua("DR-H thuyết minh nói rõ hệ số duy trì là quy ước", ThuyetMinhHtml.Tao(q.So, null), "là quy ước của plugin");

        // 14 m: đầu tim cách 6,99 m ⇒ ((6,25 + 48,8601)/(6,25 + 0,015625))² = (55,1101/6,265625)² = 77,36 > 40
        p = P("HÀNH LANG", Hcn(0, 0, 14, 1.5)); p.Den.Add(T(7, 0.75)); Moi(p); q = PhienDoRoi.Tinh();
        k.Dung("DR-H một đèn cho 14 m: tỉ số 77,4 > 40 ⇒ KHÔNG ĐẠT", Muc(q, "lớn nhất / nhỏ nhất") == "KhongDat" && q.Phong[0].Xet.TySo == 77.4, q.Phong[0].Xet.TySo.ToString());
        BaiDen bd = new BaiDen { TySoMax = 40 }; bd.Diem.Add(new DiemXet { Deu = true }); bd.Diem.Add(new DiemXet { Deu = true });
        k.Dung("DR-H tỉ số đúng 40 đạt, 40,01 in 40,1 không đạt", bd.Xet(new double[] { 40, 1 }).DatTySo && !bd.Xet(new double[] { 40.01, 1 }).DatTySo && !bd.Xet(new double[] { 1, 0 }).DatTySo);

        p = P("HÀNH LANG", Hcn(0, 0, 10, 1.5)); Moi(p); q = PhienDoRoi.Tinh();
        k.Dung("DR-H không đèn: KHÔNG ĐẠT, 0/0 không xét tỉ số, không ra vô cực trong JSON", Muc(q, "có đèn sự cố") == "KhongDat" && Muc(q, "trung bình dọc tim") == "KhongDat" && Kiem(q, "lớn nhất / nhỏ nhất") == null && !PhienDoRoi.KqJson(q).Contains("Infinity"), PhienDoRoi.KqJson(q));

        p = P("HÀNH LANG", Hcn(0, 0, 10, 3)); Moi(p); PhienDoRoi.Phong[0].RongTay = "2"; q = PhienDoRoi.Tinh();
        k.Dung("DR-H gõ bề rộng 2 m: áp 5.1.2, dải giữa 1 m, ghi rõ sửa tay", Muc(q, "dải giữa rộng 1 m") == "KhongDat" && q.So.GhiChu.Exists(g => g.Contains("bề rộng sửa tay 2 m") && g.Contains("rộng 3 m")));

        p = P("HÀNH LANG", Hcn(0, 0, 10, 1.5)); p.Den.Add(T(5, 0.75)); p.Thay = (ax, ay, bx, by) => (ax < 7) == (bx < 7); Moi(p); q = PhienDoRoi.Tinh();
        k.Dung("DR-H vách chắn ở x = 7: phía sau 0 lux", q.Phong[0].Xet.Min == 0 && q.Phong[0].XauNhat()[0] > 7 && Math.Abs(PhienDoRoi.HamDoRoi(p)(5, 0.75) - i0 / 6.25) < 1e-9 && PhienDoRoi.HamDoRoi(p)(8, 0.75) == 0);
    }

    /// Đường 10 × 3 m chia hai dải 1,5 m, tim dải lệch trục 0,75 m, dải giữa của mỗi dải rộng 0,75 m (mép ngoài lệch 1,125 m). Đèn (5; 1,5) cao 2,5 m, Φ = 100 lm, I0 = 31,831 cd.
    /// Trung bình trên tim một dải, a² = 6,25 + 0,75² = 6,8125: 0,2·I0·6,25·[5/(2·a²·(a² + 25)) + atan(5/a)/(2·a³)] = 1,67818. Mép ngoài ở đầu đường: 198,944/(6,25 + 4,99² + 1,125²)² = 0,18933.
    static void RongHon(ThuKiem k)
    {
        PhongDr p = P("HÀNH LANG", Hcn(0, 0, 10, 3)); p.Den.Add(T(5, 1.5)); Moi(p); KqDoRoi q = PhienDoRoi.Tinh(); KqXet x = q.Phong[0].Xet;
        k.Dung("DR-R rộng 3 m, chia 2 dải: trung bình 1,67 ĐẠT, mép dải 0,18 KHÔNG ĐẠT, tỉ số 4,26704/0,19782 = 21,6", x.Tb == 1.67 && x.Min == 0.18 && x.TySo == 21.6 && Muc(q, "trung bình dọc tim") == "Dat" && Muc(q, "dải giữa") == "KhongDat", x.Tb + " " + x.Min + " " + x.TySo + " " + Muc(q, "trung bình dọc tim") + " " + Muc(q, "dải giữa"));
        k.Dung("DR-R in rõ đã chia dải, căn cứ theo bản chép, có trong bảng kết quả", Kiem(q, "dải giữa").GhiChu.Contains("2 dải rộng 1,5 m") && Kiem(q, "dải giữa").GhiChu.Contains("chưa đối chiếu bản chính thức") && q.So.Bang[0].Hang[0][2] == "3 (2 dải)", Kiem(q, "dải giữa").GhiChu + " / " + q.So.Bang[0].Hang[0][2]);
        PhienDoRoi.Den[0].Phi = "300"; q = PhienDoRoi.Tinh(); // gấp ba: mép dải 0,568 lux
        k.Dung("DR-R 300 lm: đủ cả ba điều, nói ĐẠT chứ không bỏ lửng", q.Phong[0].Xet.Min == 0.56 && Muc(q, "trung bình dọc tim") == "Dat" && Muc(q, "dải giữa") == "Dat" && Muc(q, "lớn nhất / nhỏ nhất") == "Dat", q.Phong[0].Xet.Min + " " + Muc(q, "dải giữa"));
        // 200 lm: mép dải 0,37866 lux (chia dải KHÔNG ĐẠT); góc lõi (0,5; 0,5) cách đèn (4,5; 1): 397,887/(6,25 + 21,25)² = 0,52613 (khoảng trống ĐẠT)
        PhienDoRoi.Den[0].Phi = "200"; q = PhienDoRoi.Tinh(); k.Dung("DR-R 200 lm, chia dải: 0,37 lux KHÔNG ĐẠT", q.Phong[0].Xet.Min == 0.37 && Muc(q, "dải giữa") == "KhongDat", q.Phong[0].Xet.Min.ToString());
        Cach(1); q = PhienDoRoi.Tinh(); PhepKiem m = Kiem(q, "mọi điểm vùng lõi");
        k.Dung("DR-R 200 lm, chọn cách khoảng trống: 0,52 lux ĐẠT, không đòi 1 lux dọc tim, in rõ cách đã dùng", m != null && q.Phong[0].Xet.Min == 0.52 && m.Muc == MucDat.Dat && Kiem(q, "trung bình dọc tim") == null && m.GhiChu.Contains("như khoảng trống") && m.GhiChu.Contains("chưa đối chiếu bản chính thức") && q.So.Bang[0].Hang[0][2] == "3 (như khoảng trống)", m == null ? "không có" : q.Phong[0].Xet.Min + " " + m.Muc + " " + m.GhiChu);
        k.Chu("DR-R cách khoảng trống: căn cứ điểm thấp nhất là 5.1.3", q.So.Buoc.Find(b => b.Ten.Contains("điểm thấp nhất")).CanCu.Contains("5.1.3") ? "" : "sai điều", "");
        PhienDoRoi.Den[0].Phi = "100"; q = PhienDoRoi.Tinh(); k.Chu("DR-R 100 lm, cách khoảng trống: 0,26 lux KHÔNG ĐẠT", Muc(q, "mọi điểm vùng lõi"), "KhongDat");

        // Đèn lệch hẳn về một bên (y = 0,75), 70 lm: dải gần 1,3433 lux, dải xa (cách 1,5 m) 0,8306 lux, gộp chung 1,087 lux
        p = P("HÀNH LANG", Hcn(0, 0, 10, 3)); p.Den.Add(T(5, 0.75)); Moi(p); PhienDoRoi.Den[0].Phi = "70"; q = PhienDoRoi.Tinh();
        k.Dung("DR-R mỗi dải là một đường: dải tối 0,83 lux KHÔNG ĐẠT dù gộp chung trên 1 lux", q.Phong[0].Xet.Tb == 0.83 && Muc(q, "trung bình dọc tim") == "KhongDat", q.Phong[0].Xet.Tb.ToString());
        PhongDr r = P("HÀNH LANG", Hcn(0, 0, 10, 4.5)); Moi(r); q = PhienDoRoi.Tinh(); k.Dung("DR-R rộng 4,5 m, không đèn: 3 dải 1,5 m, KHÔNG ĐẠT", Muc(q, "trung bình dọc tim") == "KhongDat" && Kiem(q, "dải giữa").GhiChu.Contains("3 dải rộng 1,5 m"), Kiem(q, "dải giữa").GhiChu);

        // Chữ L: nhánh đứng rộng 3 m, nhánh ngang rộng 1,6 m. Nhánh 1,6 m bắt buộc theo 5.1.2 nên không được xét cả đường như khoảng trống
        r = P("HÀNH LANG", new List<double[]> { D(0, 0), D(12, 0), D(12, 1.6), D(3, 1.6), D(3, 9), D(0, 9) }); Moi(r); Cach(1); q = PhienDoRoi.Tinh();
        k.Dung("DR-R có nhánh 1,6 m: chọn khoảng trống vẫn chia dải, có nói", Kiem(q, "trung bình dọc tim") != null && Kiem(q, "trung bình dọc tim").GhiChu.Contains("có nhánh rộng không quá 2 m"), In(r.Tim));
        PhienDoRoi.Phong[0].RongTay = "3"; q = PhienDoRoi.Tinh(); k.Dung("DR-R gõ 3 m cho cả đường: nhánh 1,6 m vẫn được chấm điểm", Kiem(q, "trung bình dọc tim") != null && q.Phong[0].Bai.Diem.Exists(d => d.Tim && d.X > 10));

        p = P("HÀNH LANG", Hcn(0, 0, 20, 3)); Moi(p); PhienDoRoi.DeXuat(); q = PhienDoRoi.Tinh();
        k.Dung("DR-R đề xuất cho đường 20 × 3 m: đạt, không quá 5 đèn", p.DeXuatLoi == "" && q.Phong[0].Muc == MucDat.Dat && p.DeXuat.Count > 0 && p.DeXuat.Count <= 5, Vt(p) + " " + p.DeXuatLoi + " " + q.Phong[0].Muc);
    }

    static void TrongPhong(ThuKiem k)
    {
        // 8 × 8, lưới 0,5: lõi bỏ viền 0,5 m còn 14 × 14 điểm (tâm ô cách ranh 0,25 bị bỏ)
        PhongDr p = P("GARA", Hcn(0, 0, 8, 8), 0.5); p.Den.Add(T(4, 4)); Moi(p); KqDoRoi q = PhienDoRoi.Tinh(); KqPhongDr r = q.Phong[0];
        double i0 = 100 / Math.PI, xa = 6.25 + 2 * 3.5 * 3.5; // góc lõi (0,5; 0,5), lưới chỉ tới (0,75; 0,75)
        k.Dung("DR-P lõi 196 điểm lưới, thêm điểm đường viền", r.Bai.Diem.Count(d => !d.Mep) == 196 && r.E.Length > 196, r.E.Length.ToString());
        k.So("DR-P góc lõi cách đèn 3,5 × 3,5", r.E[r.Xet.IMin], i0 * 6.25 / (xa * xa), TOL);
        PhepKiem md = Kiem(q, "mọi điểm vùng lõi");
        k.Dung("DR-P góc lõi 198,944/30,75² = 0,2104 lux, trung bình vẫn trên 0,5: so trị nhỏ nhất ⇒ KHÔNG ĐẠT", r.Xet.Min == 0.21 && r.TbLoi > 0.5 && md.Muc == MucDat.KhongDat && Kiem(q, "trung bình vùng lõi") == null, r.Xet.Min + " " + r.TbLoi + " " + md.Muc);
        k.Dung("DR-P căn cứ nói rõ 5.1.3 nhắc cả trung bình lẫn mọi điểm, hình A.3 theo bản chép", md.CanCu.Contains("hình A.3") && md.CanCu.Contains("\"trung bình\" lẫn \"mọi điểm\"") && md.CanCu.Contains("chưa đối chiếu bản chính thức"), md.CanCu);
        PhienDoRoi.Den[0].Phi = "300"; q = PhienDoRoi.Tinh(); k.Dung("DR-P 300 lm: góc lõi 0,6312 lux, tỉ số 23,3 ⇒ phòng ĐẠT", q.Phong[0].Xet.Min == 0.63 && q.Phong[0].Muc == MucDat.Dat, q.Phong[0].Xet.Min + " " + q.Phong[0].Xet.TySo);
        p = P("GARA", Hcn(0, 0, 8, 8), 0.5); Moi(p); q = PhienDoRoi.Tinh();
        k.Dung("DR-P không đèn: 0 lux ⇒ KHÔNG ĐẠT", Muc(q, "mọi điểm vùng lõi") == "KhongDat");
        p = P("SẢNH", Hcn(0, 0, 6, 0.9), 0.1); p.Den.Add(T(3, 0.45)); Moi(p); q = PhienDoRoi.Tinh();
        k.Dung("DR-P phòng rộng 0,9 m: bỏ viền thì hết điểm ⇒ xét cả phòng, có báo, không nói đạt", q.Phong[0].E.Length == p.Luoi.Count && Muc(q, "mọi điểm vùng lõi") == "CanhBao" && q.Phong[0].TbLoi > 0.5 && Kiem(q, "mọi điểm vùng lõi").GhiChu.Contains("không còn điểm nào"));
        // Hành lang cong, không có đoạn ranh nào song song: không dựng được tim ⇒ không được nói đạt theo mức 0,5 lux của khoảng trống
        p = P("HÀNH LANG", Enumerable.Range(0, 24).Select(i => D(3 * Math.Cos(i * Math.PI / 12), 3 * Math.Sin(i * Math.PI / 12))).ToList()); p.Den.Add(T(0, 0)); Moi(p); PhienDoRoi.Phong[0].Tim.Clear(); PhienDoRoi.Den[0].Phi = "900"; q = PhienDoRoi.Tinh();
        k.Dung("DR-P đường thoát nạn không dựng được tim: đủ 0,5 lux vẫn CẢNH BÁO", q.Phong[0].Xet.DatMin && Muc(q, "mọi điểm vùng lõi") == "CanhBao" && Kiem(q, "mọi điểm vùng lõi").GhiChu.Contains("5.1.2"));
        // Cột 0,4 × 0,4 ở giữa hành lang, trên tim: điểm trong thân cột không phải mặt sàn, không được tính là chỗ 0 lux
        p = P("HÀNH LANG", Hcn(0, 0, 10, 2)); Func<double, double, bool> cot = (x, y) => Math.Abs(x - 5) < 0.2 && Math.Abs(y - 1) < 0.2; p.Luoi.RemoveAll(d => cot(d[0], d[1])); p.Thay = (ax, ay, bx, by) => cot(ax, ay) == cot(bx, by); p.Den.Add(T(2.5, 1)); p.Den.Add(T(7.5, 1)); Moi(p); q = PhienDoRoi.Tinh();
        k.Dung("DR-P điểm nằm trong thân cột bị bỏ", q.Phong[0].Xet.EMin > 0 && !q.Phong[0].Bai.Diem.Exists(d => cot(d.X, d.Y)));
        // Nút ấn trong phòng nhỏ: ngay dưới đèn 5,09 lux đạt; cách 0,5 m: I0·H²/(H² + 0,25)² = 4,708 không đạt
        foreach (double x in new double[] { 2, 2.5 })
        {
            p = P("KHO", Hcn(0, 0, 4, 4)); p.PhuongTien.Add(D(x, 2)); p.Den.Add(T(2, 2)); Moi(p); q = PhienDoRoi.Tinh();
            k.Dung("DR-P phương tiện PCCC cách chân đèn " + (x - 2) + " m: " + (x == 2 ? "5,09 lux ĐẠT" : "4,7 lux KHÔNG ĐẠT"), q.Phong[0].Xet.Min == (x == 2 ? 5.09 : 4.7) && Muc(q, "phương tiện PCCC") == (x == 2 ? "Dat" : "KhongDat"), q.Phong[0].Xet.Min.ToString());
        }
        p = P("VĂN PHÒNG", Hcn(0, 0, 20, 10), 0.5); Moi(p); q = PhienDoRoi.Tinh();
        k.Dung("DR-P chưa rõ lối ra: mọi phép kiểm của phòng chỉ cảnh báo", q.Phong[0].Muc == MucDat.CanhBao && q.So.KetLuan() == MucDat.CanhBao);
        PhienDoRoi.Phong[0].LoaiTay = LoaiPhong.KhoangTrong; k.Dung("DR-P người dùng chốt khoảng trống ⇒ KHÔNG ĐẠT", PhienDoRoi.Tinh().Phong[0].Muc == MucDat.KhongDat);
        PhienDoRoi.Phong[0].LoaiTay = LoaiPhong.KhongCan; q = PhienDoRoi.Tinh(); k.Dung("DR-P người dùng chọn không cần: không xét, có kể tên", q.Phong.Count == 0 && q.So.GhiChu.Exists(g => g.Contains("VĂN PHÒNG (người dùng chọn)")));
    }

    static void Bien(ThuKiem k)
    {
        PhongDr p = P("HÀNH LANG", Hcn(0, 0, 60, 1.5)); p.BienBao.Add(T(0, 0.75)); p.BienBao.Add(T(26, 0.75)); p.BienBao.Add(T(50, 0.75)); Moi(p); KqDoRoi q = PhienDoRoi.Tinh();
        k.Dung("DR-B hai biển cách 26 m ⇒ KHÔNG ĐẠT", Muc(q, "Khoảng cách giữa hai biển") == "KhongDat" && Kiem(q, "Khoảng cách giữa hai biển").GiaTri == "26 m");
        // giữa hai biển 0 và 26: điểm lưới 12,875 / 13,125 cách biển gần nhất 12,875; lệch ngang 0,625 ⇒ 12,8902 ⇒ 12,9 m ⇒ 12,9/200 = 64,5 ⇒ 65 mm
        k.Dung("DR-B bề cao cần 65 mm, chưa nhập ⇒ thông tin", Kiem(q, "Bề cao biển").DieuKien == "h_biển ≥ 65 mm" && Muc(q, "Bề cao biển") == "ThongTin", Kiem(q, "Bề cao biển").DieuKien);
        Dat("DR_BIEN_H", "64"); k.Chu("DR-B biển 64 mm ⇒ KHÔNG ĐẠT", Muc(PhienDoRoi.Tinh(), "Bề cao biển"), "KhongDat");
        Dat("DR_BIEN_H", "65"); k.Chu("DR-B biển 65 mm ⇒ ĐẠT", Muc(PhienDoRoi.Tinh(), "Bề cao biển"), "Dat");
        PhienDoRoi.Tim(PhienDoRoi.Ts, "DR_BIEN_Z").GiaTri = PhienDoRoi.Tim(PhienDoRoi.Ts, "DR_BIEN_Z").LuaChon[1]; k.Chu("DR-B Z = 100 ⇒ cần 129 mm", Kiem(PhienDoRoi.Tinh(), "Bề cao biển").DieuKien, "h_biển ≥ 129 mm");
        foreach (string[] c in new string[][] { new string[] { "1,9", "KhongDat" }, new string[] { "2", "Dat" }, new string[] { "2,7", "Dat" }, new string[] { "2,8", "CanhBao" } })
        { Dat("DR_BIEN_CAO", c[0]); k.Chu("DR-B lắp cao " + c[0] + " m ⇒ " + c[1], Muc(PhienDoRoi.Tinh(), "Cao độ lắp biển"), c[1]); }
        k.Dung("DR-B nhắc 5.2.8: chỗ khói tụ thì thấp hơn trần 0,5 m, không dùng biển chiếu ngoài; đang chọn Z = 100 thì nói thêm", q.So.GhiChu.Exists(g => g.Contains("thấp hơn trần từ 0,5 m") && g.Contains("chưa đối chiếu bản chính thức") && !g.Contains("Đang chọn")) && PhienDoRoi.Tinh().So.GhiChu.Exists(g => g.Contains("Đang chọn biển chiếu sáng từ bên ngoài")));
        PhongDr nho = P("HÀNH LANG", Hcn(0, 0, 30, 1.5)); nho.BienBao.Add(T(1, 0.75)); nho.BienBao.Add(new TbDr { X = 29, Y = 3, TrongPhong = false }); Moi(nho); KqDoRoi qn = PhienDoRoi.Tinh();
        k.Dung("DR-B biển phòng bên: tính vào tầm nhìn, không tính vào khoảng cách hai biển", Kiem(qn, "Khoảng cách giữa hai biển") == null && qn.Phong[0].Nhin < 16 && Muc(qn, "Biển trên đường") == "(không có)", qn.Phong[0].Nhin.ToString());
        k.Chu("DR-B hành lang có biển thì không báo thiếu", Muc(q, "Biển trên đường thoát nạn"), "(không có)");
        p = P("HÀNH LANG", Hcn(0, 0, 10, 1.5)); p.BienBao.Add(T(1, 0.75)); p.Thay = (ax, ay, bx, by) => (ax < 7) == (bx < 7);
        PhongDr h = P("HỘI TRƯỜNG", Hcn(0, 0, 20, 10), 1); h.CuaRa.Add(D(0, 0)); h.CuaRa.Add(D(20, 10)); PhongDr hl2 = P("HÀNH LANG 2", Hcn(0, 0, 10, 1.5)); Moi(p, h, hl2); q = PhienDoRoi.Tinh();
        PhongDr mu = P("HÀNH LANG", Hcn(0, 0, 10, 1.5)); mu.BienBao.Add(T(1, 0.75)); mu.Thay = (ax, ay, bx, by) => false; Moi(mu); KqDoRoi qm = PhienDoRoi.Tinh();
        k.Dung("DR-B không chỗ nào thấy biển: không in bề cao 0 mm, vẫn cảnh báo tầm nhìn", Kiem(qm, "Bề cao biển") == null && Muc(qm, "Tầm nhìn tới biển") == "CanhBao" && Muc(qm, "Cao độ lắp biển") == "ThongTin"); Moi(p, h, hl2);
        k.Dung("DR-B chỗ khuất sau vách ⇒ CẢNH BÁO 5.2.2, đếm 12 × 6 điểm", Muc(q, "Tầm nhìn tới biển") == "CanhBao" && Kiem(q, "Tầm nhìn").GiaTri.Contains("(72 / 240 điểm)"), Kiem(q, "Tầm nhìn").GiaTri);
        k.Dung("DR-B hành lang không biển ⇒ KHÔNG ĐẠT; phòng hai lối ra ⇒ cảnh báo", Muc(q, "Biển trên đường thoát nạn") == "KhongDat" && Kiem(q, "Biển trên đường").GiaTri == "chưa có: HÀNH LANG 2" && Muc(q, "từ 2 lối ra") == "CanhBao");
    }

    /// Phòng chữ L 10 × 9,5 khuyết góc (4; 4): từ (10; 2) tới (0; 9,5) vòng qua góc lõm = √(36 + 4) + √(16 + 30,25) = 13,1253 m.
    static void LoiDi(ThuKiem k)
    {
        List<double[]> l = new List<double[]> { D(0, 0), D(10, 0), D(10, 4), D(4, 4), D(4, 9.5), D(0, 9.5) }; const double M = 13.125290575;
        Func<double[], double> f = TimDuong.QuangDuong(l, null, new List<double[]> { D(10, 2) });
        k.So("DR-D vòng qua góc lõm", f(D(0, 9.5)), M, TOL); k.So("DR-D chỗ nhìn thẳng thì đo thẳng", f(D(1, 1)), Math.Sqrt(82), TOL);
        k.So("DR-D đi dọc ranh không coi là ra ngoài", f(D(10, 0)), 2, TOL);
        k.So("DR-D đảo chiều đỉnh không đổi số", TimDuong.QuangDuong(Enumerable.Reverse(l).ToList(), null, new List<double[]> { D(10, 2) })(D(0, 9.5)), M, TOL);
        k.So("DR-D cửa vẽ ở tim tường, ngoài ranh 0,1 m: cộng đoạn qua tường", TimDuong.QuangDuong(l, null, new List<double[]> { D(10.1, 2) })(D(0, 9.5)), M + 0.1, TOL);
        // lõi thang 1,6..10,4 × 1,6..8,4 giữa phòng 12 × 10: từ (0; 5) sang (12; 5) vòng hai góc lõi: 2·√(1,6² + 3,4²) + 8,8
        k.So("DR-D vòng quanh lỗ", TimDuong.QuangDuong(Hcn(0, 0, 12, 10), new List<List<double[]>> { Hcn(1.6, 1.6, 10.4, 8.4) }, new List<double[]> { D(0, 5) })(D(12, 5)), 2 * Math.Sqrt(1.6 * 1.6 + 3.4 * 3.4) + 8.8, TOL);
        PhongDr p = P("VĂN PHÒNG", l); p.CuaRa.Add(D(10, 2)); k.Dung("DR-D chim bay 12,5 m, đi 13,13 m ⇒ phải có đèn (5.1.1 f)", L(p) == "KhoangTrong|5.1.1 f" && p.XaNhat == 13.13, p.XaNhat.ToString());
        p = new PhongDr { Ten = "VĂN PHÒNG" }; k.Dung("DR-D không có ranh phòng: chưa rõ, không coi là phòng nhỏ", L(p) == "KhoangTrong|5.1.1 f" && p.ChuaRo);
        p = P("HÀNH LANG", Hcn(0, 0, 20, 1.5)); p.Den.Add(T(5, 0.75)); p.Den.Add(T(5.01, 0.75)); p.Den.Add(new TbDr { X = 15, Y = 0.75, Cao = 0 }); p.BienBao.Add(T(1, 0.75)); p.BienBao.Add(T(1, 0.75)); Moi(p);
        k.Dung("DR-D đèn, biển chép chồng: chỉ đếm một, có báo", p.Den.Count == 2 && p.BienBao.Count == 1 && LuuY().Contains("bỏ 1 đèn, 1 biển vẽ chồng"), LuuY());
        KqDoRoi q = PhienDoRoi.Tinh(); k.Dung("DR-D cao độ 0 trên bản vẽ: lấy cao lắp ở lưới, có báo, không chia cho 0", double.IsNaN(p.Den[1].Cao) && LuuY().Contains("1 đèn có cao độ") && q.Phong[0].E.All(e => e > 0 && e < 10), LuuY());
        PhienDoRoi.Den[0].Bang = "0:100;50:80"; q = PhienDoRoi.Tinh();
        k.Dung("DR-D bảng cường độ dừng ở 50°: cảnh báo thiếu góc", Muc(q, "Bảng cường độ") == "CanhBao" && Kiem(q, "Bảng cường độ").GiaTri == "tới 50°");
        PhienDoRoi.Den[0].Bang = "0:100;50:0"; k.Chu("DR-D bảng về 0 trước 90° là đủ", Muc(PhienDoRoi.Tinh(), "Bảng cường độ"), "(không có)");
        PhienDoRoi.Phong[0].LoaiTay = LoaiPhong.PhuongTien; k.Chua("DR-D chọn chỗ đặt phương tiện mà không có cái nào: nói đúng lý do", Kiem(PhienDoRoi.Tinh(), "điểm tính").GhiChu, "Không đọc được phương tiện PCCC");
    }

    static void Loa(ThuKiem k)
    {
        foreach (double[] c in new double[][] { new double[] { 2.4, 500 }, new double[] { 2.5, 900 }, new double[] { 3, 1600 }, new double[] { 3.5, 2500 }, new double[] { 4, 3500 }, new double[] { 4.5, 5000 }, new double[] { 9, 5000 } })
            k.So("DR-LOA H = " + c[0] + " m ⇒ " + c[1] + " cd", PhienDoRoi.GioiHanLoa(c[0]), c[1], TOL);
        PhongDr p = P("HÀNH LANG", Hcn(0, 0, 10, 1.5)); p.Den.Add(T(5, 0.75)); Moi(p); LoaiDen d = PhienDoRoi.Den[0];
        d.Phi = ""; d.I0 = "900"; k.Chu("DR-LOA 900 cd ở 2,5 m ⇒ ĐẠT", Muc(PhienDoRoi.Tinh(), "Lóa"), "Dat");
        d.I0 = "1800"; KqDoRoi q = PhienDoRoi.Tinh(); // β = 120° ⇒ m = 1; trong 60 – 90° lớn nhất ở 60°: 1800·cos 60° = 900, giới hạn 900 cd
        k.Dung("DR-LOA sàn ngang, 1800 cd: 60 – 90° là 900 cd ⇒ ĐẠT, dặn không lắp ở thang bộ", Muc(q, "Lóa") == "Dat" && Kiem(q, "Lóa").GiaTri == "lớn nhất 900 cd" && Kiem(q, "Lóa").GhiChu.Contains("1.800 cd") && Kiem(q, "Lóa").GhiChu.Contains("thang bộ"), Kiem(q, "Lóa").GiaTri + " " + Kiem(q, "Lóa").GhiChu);
        k.Dung("DR-LOA căn cứ ghi góc đo từ phương thẳng đứng, theo bản chép", Kiem(q, "Lóa").CanCu.Contains("phương thẳng đứng hướng xuống") && Kiem(q, "Lóa").CanCu.Contains("chưa đối chiếu bản chính thức"), Kiem(q, "Lóa").CanCu);
        d.I0 = "1802"; k.Chu("DR-LOA sàn ngang, 1802 cd: 901 cd ⇒ KHÔNG ĐẠT", Muc(PhienDoRoi.Tinh(), "Lóa"), "KhongDat");
        d.I0 = ""; d.Bang = "0:100;50:80"; k.Chu("DR-LOA bảng dừng ở 50°: không có số 60 – 90° ⇒ CẢNH BÁO, không nói đạt", Muc(PhienDoRoi.Tinh(), "Lóa"), "CanhBao"); d.Bang = "";
        // Cùng một mã đèn 1000 cd ở hành lang (500 cd trong 60 – 90°) và ở thang, đường dốc (1000 cd > 900 cd ở góc 0)
        foreach (string ten in new string[] { "CẦU THANG BỘ", "ĐƯỜNG DỐC XUỐNG HẦM" })
        {
            PhongDr h = P("HÀNH LANG", Hcn(0, 0, 10, 1.5)), t = P(ten, Hcn(0, 0, 4, 4)); h.Den.Add(T(5, 0.75)); t.Den.Add(T(2, 2)); Moi(h, t); PhienDoRoi.Den[0].Phi = ""; PhienDoRoi.Den[0].I0 = "1000"; q = PhienDoRoi.Tinh();
            List<PhepKiem> lo = q.So.Kiem.FindAll(x => x.Ten.StartsWith("Lóa"));
            k.Dung("DR-LOA " + ten + ": xét mọi góc ⇒ KHÔNG ĐẠT, hành lang cùng đèn ĐẠT", lo.Count == 2 && lo[0].Muc == MucDat.Dat && lo[1].Muc == MucDat.KhongDat && lo[1].DieuKien.Contains("mọi góc"), string.Join(" | ", lo.Select(x => x.Ten + " " + x.GiaTri + " " + x.Muc).ToArray()));
        }
        k.Dung("DR-LOA phòng đọc không phải đường dốc", !PhanLoaiPhong.Doc(new PhongDr { Ten = "PHÒNG ĐỌC" }) && PhanLoaiPhong.Doc(new PhongDr { Ten = "RAM DỐC" }));
        Moi(p); q = PhienDoRoi.Tinh();
        k.Chu("DR-LOA chưa nhập pin ⇒ CẢNH BÁO", Muc(q, "Thời gian sáng"), "CanhBao");
        Dat("DR_PIN", "90"); k.Chu("DR-LOA pin 90 min ⇒ KHÔNG ĐẠT", Muc(PhienDoRoi.Tinh(), "Thời gian sáng"), "KhongDat");
        Dat("DR_PIN", "120"); k.Chu("DR-LOA pin 120 min ⇒ ĐẠT", Muc(PhienDoRoi.Tinh(), "Thời gian sáng"), "Dat");
    }

    static string Vt(PhongDr p) { return string.Join(" ", p.DeXuat.Select(v => SoVn.Inv(v[0], 3) + "," + SoVn.Inv(v[1], 3)).ToArray()); }

    static void Them(ThuKiem k)
    {
        PhongDr p = P("HÀNH LANG", Hcn(0, 0, 20, 1.5)); Moi(p);
        k.Dung("DR-X đề xuất chạy được", PhienDoRoi.DeXuat().Count == 0); KqDoRoi q = PhienDoRoi.Tinh();
        // một đèn đủ 0,5 lux tới 3,55 m (E(d) = I0·H²/(H² + d²)²) ⇒ 20 m cần ít nhất 3 đèn
        k.Dung("DR-X hành lang trống 20 m: đủ 5.1.2, 5.1.4 bằng 3 hoặc 4 đèn", p.DeXuatLoi == "" && q.Phong[0].Xet.Dat && (p.DeXuat.Count == 3 || p.DeXuat.Count == 4), Vt(p) + " " + p.DeXuatLoi);
        k.Dung("DR-X thuyết minh nói rõ đang kể đèn chưa vẽ", q.So.LuuYDau.Contains(p.DeXuat.Count + " đèn ĐỀ XUẤT"));
        List<double[]> het = p.DeXuat; bool thua = false;
        foreach (double[] v in het) { p.DeXuat = het.FindAll(x => x != v); if (PhienDoRoi.Tinh().Phong[0].Xet.Dat) thua = true; }
        k.Dung("DR-X bỏ bất kỳ đèn nào cũng hết đạt", !thua);
        PhienDoRoi.BoDeXuat(); k.Dung("DR-X bỏ đề xuất", p.DeXuat.Count == 0);

        p = P("HÀNH LANG", Hcn(0, 0, 20, 1.5)); foreach (double x in new double[] { 2.5, 7.5, 12.5, 17.5 }) p.Den.Add(T(x, 0.75)); Moi(p); PhienDoRoi.DeXuat();
        k.Dung("DR-X đèn có sẵn đã đủ: không thêm", p.DeXuat.Count == 0 && p.DeXuatLoi == "" && PhienDoRoi.LuuY[0].Contains("đã đủ"), Vt(p));

        p = P("GARA", Hcn(0, 0, 20, 14), 0.5); p.Den.Add(T(3, 3)); Moi(p); PhienDoRoi.DeXuat(); q = PhienDoRoi.Tinh();
        k.Dung("DR-X gara 20 × 14 có một đèn góc: thêm tới khi mọi điểm lõi đạt, không quá 6 đèn (chỉ thêm dần thì 9)", p.DeXuatLoi == "" && q.Phong[0].Xet.Dat && p.DeXuat.Count > 0 && p.DeXuat.Count <= 6, p.DeXuat.Count + " đèn: " + Vt(p));

        p = P("KHO", Hcn(0, 0, 4, 4)); p.PhuongTien.Add(D(3.8, 2)); Moi(p); PhienDoRoi.DeXuat();
        k.Dung("DR-X phương tiện PCCC ở mép: đèn đặt trong tầm 5 lux", p.DeXuat.Count >= 1 && PhienDoRoi.Tinh().Phong[0].Xet.Dat, Vt(p) + p.DeXuatLoi);

        p = P("HÀNH LANG", Hcn(0, 0, 10, 1.5)); p.ViTri = new List<double[]> { D(1, 0.75), D(2, 0.75) }; p.Thay = (ax, ay, bx, by) => (ax < 7) == (bx < 7); Moi(p); PhienDoRoi.DeXuat(); q = PhienDoRoi.Tinh();
        k.Dung("DR-X không chỗ đặt nào chiếu tới sau vách: dừng, nói không đạt được", p.DeXuatLoi.Contains("không chỗ đặt đèn nào") && Muc(q, "đề xuất đèn") == "CanhBao" && PhienDoRoi.LuuY.Exists(l => l.Contains("vẫn chưa đạt")), p.DeXuatLoi);
        p = P("HÀNH LANG", Hcn(0, 0, 10, 1.5)); p.ViTri = new List<double[]>(); Moi(p); PhienDoRoi.DeXuat();
        k.Dung("DR-X không có chỗ được phép ⇒ báo", p.DeXuat.Count == 0 && p.DeXuatLoi.Contains("không có chỗ nào"), p.DeXuatLoi);
        PhongDr sang = P("HÀNH LANG", Hcn(0, 0, 2, 1.5)); sang.Den.Add(new TbDr { X = 1, Y = 0.75, TrongPhong = false }); Moi(sang); PhienDoRoi.DeXuat();
        k.Dung("DR-X đủ sáng nhờ đèn phòng bên nhưng phòng bắt buộc có đèn: thêm đúng một", sang.DeXuat.Count == 1, Vt(sang));

        // Nhiều chỗ cùng đạt: lấy chỗ làm điểm tối nhất sáng nhất, không phải chỗ đứng đầu theo toạ độ
        p = P("KHO", Hcn(0, 0, 4, 4)); p.LoaiTay = LoaiPhong.KhoangTrong; Moi(p); p.LoaiTay = LoaiPhong.KhoangTrong; PhienDoRoi.DeXuat();
        k.Dung("DR-X phòng 4 × 4 m cần một đèn: đặt giữa phòng, không dồn vào góc", p.DeXuat.Count == 1 && Math.Abs(p.DeXuat[0][0] - 2) <= 0.3 && Math.Abs(p.DeXuat[0][1] - 2) <= 0.3, Vt(p));
        p = P("KHO", Hcn(0, 0, 5, 5)); p.Den.Add(T(0.7, 0.7)); Moi(p); p.LoaiTay = LoaiPhong.KhoangTrong; PhienDoRoi.DeXuat();
        k.Dung("DR-X góc phòng đã có đèn: đèn thêm nằm cách đèn đó từ 2 m", p.DeXuat.Count == 1 && TinhDoRoi.Cach(p.DeXuat[0], D(0.7, 0.7)) >= 2, Vt(p));

        // Hành lang chữ L {dài, sâu, rộng, số đèn đủ}: đèn không kẹt cặp cạnh nhau, đã đều rồi thì bỏ tiếp được đèn thừa
        foreach (double[] o in new double[][] { new double[] { 10, 8, 1.6, 3 }, new double[] { 18, 14, 1.6, 4 } })
        {
            double a = o[0], c = o[1], w = o[2], gan = 99; p = P("HÀNH LANG", new List<double[]> { D(0, 0), D(a, 0), D(a, c), D(a - w, c), D(a - w, w), D(0, w) }); Moi(p); PhienDoRoi.DeXuat();
            foreach (double[] x in p.DeXuat) foreach (double[] y in p.DeXuat) if (x != y) gan = Math.Min(gan, TinhDoRoi.Cach(x, y));
            k.Dung("DR-X hành lang chữ L " + a + " × " + c + " m: " + o[3] + " đèn, cách nhau từ 3 m", p.DeXuat.Count == o[3] && gan >= 3, p.DeXuat.Count + " đèn, gần nhất " + Math.Round(gan, 2) + " m");
        }

        BaiDen b = new BaiDen(); for (int i = 0; i < 10; i++) b.Diem.Add(new DiemXet { X = i, Can = 1 });
        KqDeXuat kq = DeXuatDen.Tim(b, new double[10], b.Diem.Select(d => D(d.X, 0)).ToList(), (i, x, y) => x == i ? 1 : 0, 4);
        k.Dung("DR-X quá số đèn cho phép thì dừng ở 4, báo chưa đạt", kq.Chon.Count == 4 && !kq.Dat && kq.LyDo.Contains("4 đèn"), kq.LyDo);
        List<double[]> day = new List<double[]>(); for (int i = 0; i < 100; i++) for (int j = 0; j < 30; j++) day.Add(D(i, j));
        List<int> t = DeXuatDen.Thua(day, 300); k.Dung("DR-X lấy thưa 3000 điểm còn 150 – 300", t.Count <= 300 && t.Count >= 150, t.Count.ToString());
    }

    /// Cùng mặt bằng, đảo thứ tự phòng, điểm lưới, đèn, vị trí, đỉnh đầu đa giác ⇒ kết quả y nguyên.
    static void ThuTu(ThuKiem k)
    {
        Func<bool, PhongDr[]> lap = delegate(bool dao)
        {
            PhongDr a = P("GARA", Hcn(0, 0, 20, 14), 0.5), b = P("HÀNH LANG", new List<double[]> { D(0, 0), D(15, 0), D(15, 1.6), D(1.6, 1.6), D(1.6, 9), D(0, 9) });
            a.Den.Add(T(3, 3)); a.Den.Add(T(15, 9)); b.Den.Add(T(7, 0.8)); a.ViTri = a.Luoi.Where(d => d[2] >= 1).Select(d => D(d[0], d[1])).ToList();
            if (!dao) return new PhongDr[] { a, b };
            foreach (PhongDr p in new PhongDr[] { a, b }) { p.Luoi.Reverse(); p.Den.Reverse(); p.Bien.Add(p.Bien[0]); p.Bien.RemoveAt(0); p.Bien.Reverse(); }
            a.ViTri.Reverse(); return new PhongDr[] { b, a };
        };
        PhongDr[] x = lap(false), y = lap(true);
        Moi(x); PhienDoRoi.DeXuat(); KqDoRoi q1 = PhienDoRoi.Tinh(); Moi(y); PhienDoRoi.DeXuat(); KqDoRoi q2 = PhienDoRoi.Tinh();
        for (int i = 0; i < 2; i++)
        {
            PhongDr a = x[i], b = y[1 - i]; KqXet u = q1.Phong[i].Xet, v = q2.Phong[1 - i].Xet;
            k.Dung("DR-TT " + a.Ten + ": đề xuất như nhau", a.DeXuat.Count > 0 && Vt(a) == Vt(b), Vt(a) + " / " + Vt(b));
            k.Dung("DR-TT " + a.Ten + ": số như nhau", u.Min == v.Min && u.TySo == v.TySo && u.Tb.Equals(v.Tb) && u.SoThieu == v.SoThieu);
        }
    }

    static void QuetLai(ThuKiem k)
    {
        Func<double, PhongDr[]> nha = delegate(double doi) // doi: gốc cục bộ dời đi, toạ độ WCS không đổi
        {
            PhongDr a = P("PHÒNG A", Hcn(0 - doi, 0, 10 - doi, 8), 0.5), b = P("HÀNH LANG", Hcn(10 - doi, 0, 30 - doi, 3), 0.5); a.GocX = b.GocX = 100 + doi; a.Den.Add(T(5 - doi, 4)); return new PhongDr[] { a, b };
        };
        PhienDoRoi.DatQuet("a.dwg", nha(0).ToList(), null); PhienDoRoi.Den[0].Phi = "300"; PhienDoRoi.Den[0].Beta = "110"; Dat("DR_PIN", "180");
        PhienDoRoi.Phong[0].LoaiTay = LoaiPhong.KhoangTrong; PhienDoRoi.Phong[1].RongTay = "2"; PhienDoRoi.DeXuat(); int dx = PhienDoRoi.Phong.Sum(p => p.DeXuat.Count);
        PhienDoRoi.DatQuet("A.DWG", nha(7).Reverse().ToList(), null);
        k.Dung("DR-QL cùng bản vẽ, đổi thứ tự phòng và gốc cục bộ: loại, bề rộng sửa tay về đúng phòng", PhienDoRoi.Phong[1].LoaiTay == LoaiPhong.KhoangTrong && PhienDoRoi.Phong[0].RongTay == "2" && PhienDoRoi.Phong[0].LoaiTay == null);
        k.Dung("DR-QL thông số đèn, tham số còn", PhienDoRoi.Den[0].Phi == "300" && PhienDoRoi.Den[0].Beta == "110" && PhienDoRoi.Tim(PhienDoRoi.Ts, "DR_PIN").GiaTri == "180");
        k.Dung("DR-QL đèn đề xuất cũ bị bỏ, có báo", dx > 0 && PhienDoRoi.Phong.Sum(p => p.DeXuat.Count) == 0 && LuuY().Contains("bỏ " + dx + " đèn đề xuất"), LuuY());
        PhienDoRoi.DatQuet("a.dwg", nha(0).Take(1).ToList(), null);
        k.Dung("DR-QL phòng ra khỏi vùng quét: báo bỏ số sửa tay", LuuY().Contains("HÀNH LANG: không còn trong vùng quét, đã bỏ bề rộng sửa tay 2 m"), LuuY());
        PhienDoRoi.DatQuet("a.dwg", nha(0).ToList(), new List<LoaiDen> { new LoaiDen { Phi = "50", Beta = "90" } });
        k.Dung("DR-QL số đang gõ thắng số nhớ từ lần trước", PhienDoRoi.Den.Count == 1 && PhienDoRoi.Den[0].Phi == "300");
        PhienDoRoi.DatQuet("b.dwg", nha(0).ToList(), new List<LoaiDen> { new LoaiDen { Phi = "50", Beta = "90" } });
        k.Dung("DR-QL bản vẽ khác: bỏ số cũ, lấy số nhớ, có báo", PhienDoRoi.Phong[0].LoaiTay == null && PhienDoRoi.Den[0].Phi == "50" && PhienDoRoi.Tim(PhienDoRoi.DamBaoThamSo(), "DR_PIN").GiaTri == "" && LuuY().Contains("Đã bỏ số liệu gõ tay của a.dwg") && LuuY().Contains("nhớ theo mã"), LuuY());
        PhongDr[] n = nha(0); n[0].Den[0].Ma = "DEN_LA"; PhienDoRoi.DatQuet("c.dwg", n.ToList(), null);
        k.Dung("DR-QL bản vẽ chỉ có đèn lạ: không đòi thông số DEN_SUCO", PhienDoRoi.Den.Count == 1 && PhienDoRoi.Den[0].Ma == "DEN_LA");
    }
    static string LuuY() { return string.Join(" | ", PhienDoRoi.LuuY.ToArray()); }

    /// Phát hiện của lượt soát 25/12: tên phòng bị sót, cảnh báo lúc quét, chỗ phình của hành lang, thiếu biển, pin của biển, đèn hai đầu.
    static void Soat(ThuKiem k)
    {
        foreach (string[] c in new string[][] { new string[] { "THANG N1", "5.1.1 a" }, new string[] { "THANG SỐ 1", "5.1.1 a" }, new string[] { "THANG 2", "5.1.1 a" }, new string[] { "THANG BỘ + THANG MÁY", "5.1.1 a" }, new string[] { "THANG MÁY, THANG BỘ", "5.1.1 a" },
            new string[] { "P. BƠM", "5.1.1 h" }, new string[] { "PHÒNG MÁY BƠM", "5.1.1 h" }, new string[] { "PHÒNG TRỰC BAN PCCC", "5.1.1 h" }, new string[] { "P. ĐIỀU KHIỂN PCCC", "5.1.1 h" }, new string[] { "PHÒNG ĐIỀU KHIỂN BÁO CHÁY", "5.1.1 h" },
            new string[] { "KHOANG ĐỆM", "5.1.1 b" }, new string[] { "BUỒNG ĐỆM", "5.1.1 b" }, new string[] { "GARAGE", "5.1.1 e" }, new string[] { "HẦM XE", "5.1.1 e" }, new string[] { "PHÒNG BIẾN THẾ", "5.1.1 g" }, new string[] { "P. KT THANG MÁY", "5.1.1 g" }, new string[] { "PHÒNG MÁY THANG", "5.1.1 g" } })
        { PhongDr n = P(c[0], Hcn(0, 0, 5, 4), 1); n.CuaRa.Add(D(0, 0)); k.Dung("DR-S " + c[0] + " 5 × 4 m: phải tính", L(n) == "KhoangTrong|" + c[1] && !n.ChuaRo, L(n)); }
        foreach (string t in new string[] { "BUỒNG THANG MÁY", "CẦU THANG MÁY", "THANG MÁY 1", "WC TẦNG 2", "HỘP KỸ THUẬT" }) { PhongDr n = P(t, Hcn(0, 0, 2, 2), 1); n.CuaRa.Add(D(0, 0)); k.Chu("DR-S " + t + ": không cần", L(n), "KhongCan|"); }
        PhongDr r = P("RAM DỐC", Hcn(0, 0, 5, 4), 1); r.CuaRa.Add(D(0, 0)); k.Dung("DR-S ram dốc: chưa rõ có trên đường thoát nạn, chỉ cảnh báo, lóa xét mọi góc", L(r) == "KhoangTrong|5.1.1 c" && r.ChuaRo && PhanLoaiPhong.Doc(r), L(r));
        foreach (string[] c in new string[][] { new string[] { "CT-01", "buồng thang", "5.1.1 a", "" }, new string[] { "", "thang hở", "5.1.1 a", "" }, new string[] { "", "sảnh trước thang bộ", "5.1.1 b", "" }, new string[] { "", "ram dốc", "5.1.1 c", "?" },
            new string[] { "", "ô hẹp, buồng đệm", "5.1.1 b", "?" }, new string[] { "", "thang máy, buồng thang", "5.1.1 a", "?" }, new string[] { "THANG MÁY", "buồng thang", "5.1.1 a", "?" }, new string[] { "Thang máy, buồng thang", "thang máy, buồng thang", "5.1.1 a", "?" }, new string[] { "", "hành lang bên", "5.1.1 b", "" } })
        { PhongDr n = P(c[0], Hcn(0, 0, 3, 3), 1); n.LyDoBo = c[1]; k.Dung("DR-S \"" + c[0] + "\", bộ nhận vùng bỏ vì " + c[1] + ": phải tính" + (c[3] == "" ? "" : ", chỉ cảnh báo"), L(n).EndsWith("|" + c[2]) && n.LoaiMay != LoaiPhong.KhongCan && n.ChuaRo == (c[3] != ""), L(n) + " " + n.ChuaRo); }
        foreach (string t in new string[] { "WC", "sảnh thang máy", "ô dấu X" }) { PhongDr n = P("", Hcn(0, 0, 2, 2), 1); n.LyDoBo = t; L(n); k.Dung("DR-S bộ nhận vùng bỏ vì " + t, n.LoaiMay == (t[0] == 's' ? LoaiPhong.KhoangTrong : LoaiPhong.KhongCan), n.LoaiMay.ToString()); }

        // Hành lang đủ đèn, đủ biển; thang không đèn ⇒ tầng KHÔNG ĐẠT
        Func<PhongDr> hl = delegate { PhongDr h = P("HÀNH LANG", Hcn(0, 0, 20, 1.8)); foreach (double x in new double[] { 2.5, 7.5, 12.5, 17.5 }) h.Den.Add(T(x, 0.9)); h.BienBao.Add(T(0.5, 0.9)); return h; };
        Func<PhongDr[], KqDoRoi> du = delegate(PhongDr[] ds) { Moi(ds); PhienDoRoi.Den[0].Phi = "300"; Dat("DR_PIN", "120"); return PhienDoRoi.Tinh(); };
        KqDoRoi q = du(new PhongDr[] { hl() }); k.Chu("DR-S hành lang đủ đèn, đủ biển (nền của các ca sau)", q.So.KetLuan().ToString(), "Dat");
        // tên viết tắt hay gặp trên bản vẽ Việt Nam; phòng 4 × 3 m có một lối ra nên không trúng tên thì thành "Không cần" mà không báo gì
        foreach (string[] c in new string[][] {
            new string[] { "5.1.1 a", "THANG", "THANG A", "THANG B1", "THANG TB1", "THANG T1", "THANG EXIT", "THANG KÍN", "THANG LOẠI 3", "LỒNG THANG", "T.BỘ", "T. BỘ 1", "CT-01", "CT1", "CẦU THANG" },
            new string[] { "5.1.1 b", "P. ĐỆM", "P.ĐỆM", "ĐỆM", "KHÔNG GIAN ĐỆM", "TIỀN PHÒNG", "TIỀN PHÒNG THANG", "HL", "HL1", "HL 2", "H.LANG", "LỐI RA", "LỐI VÀO" },
            new string[] { "5.1.1 c", "DỐC HẦM", "DỐC XUỐNG HẦM", "RAMP DỐC", "RAMP", "DỐC" },
            new string[] { "5.1.1 e", "CHỖ ĐỖ Ô TÔ", "KHU ĐỖ Ô TÔ", "ĐỂ Ô TÔ", "KHU XE MÁY", "BÃI ĐỖ OTO" },
            new string[] { "5.1.1 g", "TBA", "MBA", "TRẠM ĐIỆN", "KỸ THUẬT THANG" },
            new string[] { "5.1.1 h", "P. ĐK PCCC", "P.ĐK BÁO CHÁY", "PHÒNG TT BÁO CHÁY", "TRUNG TÂM BÁO CHÁY", "PHÒNG PCCC", "PHÒNG CHỈ HUY PCCC", "PHÒNG KIỂM SOÁT PCCC", "FCC" },
            new string[] { "", "THANG MÁY 1", "PHÒNG THANG MÁY", "HỐ THANG MÁY", "GIẾNG THANG", "THANG HÀNG", "THANG CUỐN", "THANG NÂNG HÀNG", "KHO GẦM CẦU THANG", "KHO DƯỚI THANG", "TRỤC ỐNG PCCC", "TRỤC CẤP NƯỚC CHỮA CHÁY", "TRỤC ĐIỆN + BÁO CHÁY", "PHÒNG ĐỌC", "PHÒNG TRỰC ĐÊM", "KHO HÓA CHẤT ĐỘC HẠI", "PHÒNG MÁY PHÁT THANH", "VĂN PHÒNG" } })
            foreach (string t in c.Skip(1))
            {
                PhongDr x = P(t, Hcn(0, 0, 4, 3)); x.CuaRa.Add(new double[] { 0, 1.5 }); PhanLoaiPhong.Xet(x);
                k.Chu("DR-S tên viết tắt " + t, x.Loai == LoaiPhong.KhongCan ? "" : x.Dieu, c[0]);
            }

        PhongDr th = P("THANG N1", Hcn(0, 0, 5, 2.6)); th.LyDoBo = "buồng thang"; q = du(new PhongDr[] { hl(), th }); k.Chu("DR-S thêm THANG N1 không đèn", q.So.KetLuan().ToString(), "KhongDat");

        // Cảnh báo lúc quét: còn sau đề xuất, sau bỏ đề xuất, có trong thuyết minh, không để ĐẠT trơn
        const string NG = "6 đèn sự cố nằm ở chỗ không nhận ra phòng, độ rọi chỗ đó CHƯA TÍNH", TEN = "T1: phòng có tên mà nằm ngoài mọi vùng, máy chưa tính: Sảnh chung.";
        du(new PhongDr[] { hl() }); PhienDoRoi.LuuY.Add(NG); PhienDoRoi.LuuY.Add(TEN); PhienDoRoi.DeXuat(); k.Dung("DR-S đề xuất không xoá cảnh báo lúc quét", LuuY().Contains(NG) && LuuY().Contains(TEN), LuuY());
        PhienDoRoi.DeXuat(); k.Dung("DR-S đề xuất hai lần: câu của lần trước được thay", PhienDoRoi.LuuY.Count(s => s.Contains("đã đủ")) == 1, LuuY());
        PhienDoRoi.BoDeXuat(); k.Dung("DR-S bỏ đề xuất: chỉ bỏ câu của lần đề xuất", LuuY().Contains(NG) && !LuuY().Contains("đã đủ"), LuuY());
        q = PhienDoRoi.Tinh(); string html = ThuyetMinhHtml.Tao(q.So, null);
        k.Dung("DR-S còn chỗ chưa tính: CẢNH BÁO chứ không ĐẠT, thuyết minh và bảng vẽ ghi đủ", q.So.KetLuan() == MucDat.CanhBao && html.Contains("6 đèn sự cố nằm ở chỗ không nhận ra phòng") && html.Contains("Sảnh chung") && q.So.LuuYDau.Contains("2 ") && q.So.Bang[0].Hang.Exists(h => h[h.Length - 1].Contains("Sảnh chung")), q.So.KetLuan() + " " + q.So.LuuYDau);

        // 17E-1: nền chung nói đọc chưa chắc chỗ có bậc thang thì cũng không được ĐẠT
        foreach (string c in new string[] { "T1: vùng có bậc thang mà không ghi tên, máy chưa chắc là buồng thang: 30 m² ở 1,2. Ghi chữ BUỒNG THANG hay HÀNH LANG vào trong vùng rồi quét lại.", "1 khối kề bậc thang, dày bằng bậc, máy đang coi là bậc nên ánh sáng và âm đi qua, ở 1,2. Khối nào là tường thì tô hatch rồi quét lại." })
        {
            du(new PhongDr[] { hl() }); k.Chu("DR-S hành lang đủ đèn, không có câu nhắc", PhienDoRoi.Tinh().So.KetLuan().ToString(), "Dat");
            PhienDoRoi.LuuY.Add(c); k.Chu("DR-S 17E-1 " + c.Substring(0, 24) + "...: CẢNH BÁO", PhienDoRoi.Tinh().So.KetLuan().ToString(), "CanhBao");
        }

        // Sảnh bên 4,2 × 2,5 m liền hành lang 20 × 1,8 m, đèn chỉ ở hành lang và bị góc tường che: phần phình ra phải được chấm
        List<double[]> phinh = new List<double[]> { D(0, 0), D(20, 0), D(20, 1.8), D(12.2, 1.8), D(12.2, 4.3), D(8, 4.3), D(8, 1.8), D(0, 1.8) };
        PhongDr s1 = P("HÀNH LANG", phinh); s1.Thay = (ax, ay, bx, by) => ThayDr(phinh, ax, ay, bx, by); foreach (double x in new double[] { 3, 7, 13.5, 17.5 }) s1.Den.Add(T(x, 0.9)); s1.BienBao.Add(T(0.5, 0.9)); q = du(new PhongDr[] { s1 }); KqPhongDr ks = q.Phong[0];
        k.Dung("DR-S sảnh bên tối: KHÔNG ĐẠT, điểm xấu nhất nằm trong sảnh", ks.Muc == MucDat.KhongDat && ks.XauNhat()[1] > 1.8, ks.Muc + " " + ks.XauNhat()[0] + ";" + ks.XauNhat()[1]);
        k.Dung("DR-S nói rõ đã chấm phần phình theo 5.1.3", Kiem(q, "dải giữa").GhiChu.Contains("phình") && Kiem(q, "dải giữa").CanCu.Contains("5.1.3") && q.So.Buoc.Exists(b => b.Ten.Contains("điểm thấp nhất") && b.CanCu.Contains("5.1.3")), Kiem(q, "dải giữa").GhiChu + " / " + Kiem(q, "dải giữa").CanCu);
        PhienDoRoi.DeXuat(); q = PhienDoRoi.Tinh(); k.Dung("DR-S đề xuất đèn cho cả sảnh bên", s1.DeXuat.Count > 0 && q.Phong[0].Muc == MucDat.Dat, Vt(s1) + " " + s1.DeXuatLoi);
        foreach (List<double[]> hinh in new List<double[]>[] { new List<double[]> { D(0, 0), D(10, 0), D(10, 1.6), D(1.6, 1.6), D(1.6, 8), D(0, 8) }, new List<double[]> { D(0, 0), D(12, 0), D(12, 1.6), D(7, 1.6), D(7, 8), D(5, 8), D(5, 1.6), D(0, 1.6) } })
        { PhongDr l = P("HÀNH LANG", hinh); Moi(l); k.Dung("DR-S góc chữ L, chữ T không bị coi là phần phình", !Kiem(PhienDoRoi.Tinh(), "dải giữa").GhiChu.Contains("phình")); }

        // Hành lang vòng 14 × 12 m rộng 1,8 m, đèn 60 lm, β 90°, cao 3 m: bóng góc lõi. Soát lại bằng mẫu 1 cm trong dải giữa: không chỗ nào dưới 0,5 lux
        List<double[]> ng = Hcn(0, 0, 14, 12), lo = Hcn(1.8, 1.8, 12.2, 10.2); PhongDr v = P("HÀNH LANG", ng); v.Lo.Add(lo); v.Luoi.RemoveAll(d => TimDuong.Trong(new List<List<double[]>> { lo }, d));
        foreach (double[] d in v.Luoi) d[2] = Math.Min(d[2], Ranh(lo, d[0], d[1])); v.Thay = (ax, ay, bx, by) => ThayDr(lo, ax, ay, bx, by) && ThayDr(ng, ax, ay, bx, by);
        Moi(v); PhienDoRoi.Den[0].Phi = "60"; PhienDoRoi.Den[0].Beta = "90"; PhienDoRoi.Den[0].Cao = "3"; Dat("DR_MF", "0,8"); PhienDoRoi.DeXuat(); Func<double, double, double> e = PhienDoRoi.HamDoRoi(v); double thap = 9;
        foreach (NhanhTim t in v.Tim) for (double l = 0.005; l < t.Dai; l += 0.01) for (double n = -0.45; n < 0.451; n += 0.05) { double ux = (t.X1 - t.X0) / t.Dai, uy = (t.Y1 - t.Y0) / t.Dai; thap = Math.Min(thap, e(t.X0 + l * ux - n * uy, t.Y0 + l * uy + n * ux)); }
        k.Dung("DR-S đèn đề xuất chịu được lưới mịn 1 cm", v.DeXuat.Count > 0 && v.DeXuatLoi == "" && thap >= 0.5, v.DeXuat.Count + " đèn, " + thap);

        // Đường chữ L rộng 4 m chia hai dải: ô vuông góc ngoài không nằm trên dải nào, phải chấm như khoảng trống
        List<double[]> chuL = new List<double[]> { D(0, 0), D(16, 0), D(16, 12), D(12, 12), D(12, 4), D(0, 4) }; PhongDr r4 = P("HÀNH LANG", chuL); r4.Thay = (ax, ay, bx, by) => ThayDr(chuL, ax, ay, bx, by);
        Moi(r4); PhienDoRoi.Den[0].Phi = "100"; PhienDoRoi.Den[0].Beta = "60"; PhienDoRoi.Den[0].Cao = "3"; PhienDoRoi.DeXuat(); e = PhienDoRoi.HamDoRoi(r4); thap = 9;
        for (int i = 0; i <= 15; i++) for (int j = 0; j <= 15; j++) thap = Math.Min(thap, e(14 + i * 0.1, 0.5 + j * 0.1));
        k.Dung("DR-S góc ngoài chữ L rộng 4 m, cách tường từ 0,5 m: không chỗ nào dưới 0,5 lux", r4.DeXuat.Count > 0 && r4.DeXuatLoi == "" && thap >= 0.5, r4.DeXuat.Count + " đèn, " + thap);

        // Phần phình là khoảng trống nên có tỉ số 40:1 riêng, dù dọc tim chỉ 32
        List<double[]> ben = new List<double[]> { D(0, 0), D(20, 0), D(20, 1.8), D(16, 1.8), D(16, 6.8), D(10, 6.8), D(10, 1.8), D(0, 1.8) }; PhongDr s2 = P("HÀNH LANG", ben); s2.Thay = (ax, ay, bx, by) => ThayDr(ben, ax, ay, bx, by);
        foreach (double x in new double[] { 2, 7, 12, 17 }) s2.Den.Add(T(x, 0.9)); s2.Den.Add(T(13, 5.8)); s2.BienBao.Add(T(1, 0.9)); s2.BienBao.Add(T(19, 0.9)); Moi(s2); PhienDoRoi.Den[0].Phi = "700"; PhienDoRoi.Den[0].Beta = "60"; q = PhienDoRoi.Tinh(); double[] ep = q.Phong[0].E.Where((x, i) => q.Phong[0].Bai.Diem[i].Phinh).ToArray();
        k.Dung("DR-S tỉ số 40:1 xét riêng phần phình", ep.Max() / ep.Min() > 40 && q.Phong[0].Xet.DatMin && Muc(q, "lớn nhất / nhỏ nhất") == "KhongDat" && q.So.Buoc.Exists(b => b.Ten.Contains("độ đồng đều") && b.KyHieu.Contains("phình")), ep.Max() / ep.Min() + " / in " + q.Phong[0].Xet.TySo + " " + Muc(q, "lớn nhất / nhỏ nhất"));

        // Đèn hành lang nhìn thấy từ thang qua ô trống không phải đèn của thang: lóa vẫn chỉ xét 60° – 90°
        PhongDr hlx = hl(), thx = P("THANG BỘ", Hcn(0, 0, 4, 2.6)); foreach (TbDr d in hlx.Den) d.Ma = "DEN_X"; thx.Den.Add(T(2, 1.3)); thx.Den.Add(new TbDr { Ma = "DEN_X", X = 4.5, Y = 1.3, TrongPhong = false }); Moi(hlx, thx);
        foreach (LoaiDen d in PhienDoRoi.Den) { d.Phi = "300"; d.Beta = "120"; if (d.Ma == "DEN_X") { d.Phi = d.Beta = ""; d.Bang = "0:1000; 60:500; 90:0"; } } q = PhienDoRoi.Tinh();
        k.Dung("DR-S đèn hành lang thấy từ thang không bị xét lóa mọi góc", q.So != null && q.So.Kiem.Exists(x => x.Ten.Contains("Lóa") && x.Ten.Contains("DEN_X")) && !q.So.Kiem.Exists(x => x.Ten.Contains("DEN_X") && x.Ten.Contains("cầu thang")), string.Join(" | ", q.So == null ? q.Loi.ToArray() : q.So.Kiem.Select(x => x.Ten).ToArray()));

        // Câu nền chung lần quét nào cũng in, người dùng không làm cho hết được, không được kéo kết luận xuống CẢNH BÁO; vẫn có trong ghi chú
        const string KT = "T1: kiến trúc nằm trong block nên 60 nét, ký hiệu, chữ vẽ rời đè lên (tuyến thoát nạn, dây, ống, thiết bị) không tính là tường.", CUA = "T1: 3 ô có nét chắn ngang mà không chắc là cửa, đang coi là cửa đóng.";
        du(new PhongDr[] { hl() }); PhienDoRoi.LuuY.Add(KT); PhienDoRoi.LuuY.Add(CUA); q = PhienDoRoi.Tinh();
        k.Dung("DR-S câu nền chung luôn có: vẫn ĐẠT, ghi ở lưu ý", q.So.KetLuan() == MucDat.Dat && q.So.GhiChu.Exists(x => x.Contains(KT)) && q.So.GhiChu.Exists(x => x.Contains(CUA)), q.So.KetLuan() + " " + q.So.LuuYDau);

        PhongDr mot = P("SẢNH", Hcn(0, 0, 8, 8)); mot.ViTri = new List<double[]> { D(4, 4) }; Moi(mot); PhienDoRoi.Den[0].Phi = "248"; PhienDoRoi.DeXuat(); // góc lõi 0,210 × 2,48 = 0,52 lux: đạt mà không dư nổi 10 %
        k.Dung("DR-S chỗ đặt duy nhất cho 0,52 lux: vẫn đề xuất, không báo thất bại", mot.DeXuat.Count == 1 && mot.DeXuatLoi == "" && PhienDoRoi.Tinh().Phong[0].Muc == MucDat.Dat, mot.DeXuat.Count + " " + mot.DeXuatLoi);

        // 5.2.1: thang không biển, phòng 2 lối ra mới có 1 biển
        th = P("BUỒNG THANG BỘ", Hcn(0, 0, 5, 2.6)); foreach (double x in new double[] { 1.25, 3.75 }) th.Den.Add(T(x, 1.3)); PhongDr ho = P("PHÒNG HỌP", Hcn(0, 0, 8, 5)); ho.CuaRa.Add(D(0, 0)); ho.CuaRa.Add(D(8, 5)); ho.BienBao.Add(T(0.5, 0.5));
        q = du(new PhongDr[] { hl(), th, ho }); PhepKiem bt = Kiem(q, "lối vào thang"), bp = Kiem(q, "từ 2 lối ra");
        k.Dung("DR-S thang không biển ⇒ CẢNH BÁO 5.2.1", bt != null && bt.Muc == MucDat.CanhBao && bt.GiaTri.Contains("BUỒNG THANG BỘ") && bt.CanCu.Contains("5.2.1"), bt == null ? "không có" : bt.GiaTri);
        k.Dung("DR-S phòng 2 lối ra, 1 biển ⇒ CẢNH BÁO, in 1 / 2", bp != null && bp.Muc == MucDat.CanhBao && bp.GiaTri.Contains("PHÒNG HỌP (1 / 2)"), bp == null ? "không có" : bp.GiaTri);
        th = P("BUỒNG THANG BỘ", Hcn(0, 2, 5, 4.6)); th.CuaRa.Add(D(1, 1.9)); q = du(new PhongDr[] { hl(), th }); k.Dung("DR-S biển gắn phía hành lang, cạnh cửa thang: đã có", Kiem(q, "lối vào thang") == null, "vẫn báo");

        // Phòng hẹp chỉ cảnh báo: mọi dòng cùng một mức
        PhongDr hep = P("PHÒNG BƠM", Hcn(0, 0, 8, 0.95)); hep.Den.Add(T(0.5, 0.45)); Moi(hep); q = PhienDoRoi.Tinh();
        k.Dung("DR-S phòng hẹp: tỉ số vượt 40 cũng chỉ CẢNH BÁO như dòng độ rọi", q.Phong[0].Xet.TySo > 40 && Muc(q, "lớn nhất / nhỏ nhất") == "CanhBao" && q.Phong[0].Muc == MucDat.CanhBao, q.Phong[0].Xet.TySo + " " + Muc(q, "lớn nhất / nhỏ nhất"));

        // Hành lang 60 m một biển ở đầu: đầu kia cách 59,4 m
        PhongDr dai = P("HÀNH LANG", Hcn(0, 0, 60, 1.8)); dai.BienBao.Add(T(0.5, 0.9)); Moi(dai); q = PhienDoRoi.Tinh(); PhepKiem xa = Kiem(q, "tới biển gần nhất");
        k.Dung("DR-S hành lang 60 m một biển ⇒ CẢNH BÁO xa quá 25 m", xa != null && xa.Muc == MucDat.CanhBao && xa.GiaTri.StartsWith("59,"), xa == null ? "không có" : xa.GiaTri);
        k.Chu("DR-S hành lang 20 m một biển: không nhắc", Muc(du(new PhongDr[] { hl() }), "tới biển gần nhất"), "(không có)");

        // Pin lấy theo mẫu đèn, bản vẽ có biển: chưa biết pin của biển
        du(new PhongDr[] { hl() }); ThamSo pin = PhienDoRoi.Tim(PhienDoRoi.Ts, "DR_PIN"); pin.GiaTri = "180"; pin.Nguon = NguonSo.Tinh; q = PhienDoRoi.Tinh();
        k.Dung("DR-S pin 180 min của mẫu đèn, có biển ⇒ CẢNH BÁO, nói chưa có pin của biển", Muc(q, "Thời gian sáng") == "CanhBao" && Kiem(q, "Thời gian sáng").GhiChu.Contains("pin của biển"), Muc(q, "Thời gian sáng"));
        // Hai loại đèn, chỉ một loại biết pin, không có biển
        PhongDr hai = P("PHÒNG MÁY BƠM", Hcn(0, 0, 4, 3)); hai.Den.Add(T(2, 1.5)); hai.Den.Add(new TbDr { Ma = "DEN_SUCO_2", X = 1, Y = 1 }); Moi(hai); ThuVienDen.Chon(PhienDoRoi.Den[0], ThuVienDen.Ds().Find(m => m.Pin >= 120).Ten);
        foreach (LoaiDen d in PhienDoRoi.Den) { d.Phi = "300"; d.Beta = "120"; } pin = PhienDoRoi.Tim(PhienDoRoi.Ts, "DR_PIN"); pin.GiaTri = "180"; pin.Nguon = NguonSo.Tinh; q = PhienDoRoi.Tinh();
        k.Dung("DR-S pin của một mẫu không nói thay cho loại đèn khác", Muc(q, "Thời gian sáng") == "CanhBao" && Kiem(q, "Thời gian sáng").GhiChu.Contains("DEN_SUCO_2"), Muc(q, "Thời gian sáng") + " " + (q.So == null ? string.Join(" ", q.Loi.ToArray()) : Kiem(q, "Thời gian sáng").GhiChu));
        du(new PhongDr[] { hl() }); pin = PhienDoRoi.Tim(PhienDoRoi.Ts, "DR_PIN"); pin.GiaTri = "180"; pin.Nguon = NguonSo.Tinh;
        ThuVienDen.Chon(PhienDoRoi.Den[0], ThuVienDen.Ds().Find(m => m.Ten.Contains("EML2")).Ten); PhienDoRoi.Den[0].Phi = "250"; q = PhienDoRoi.Tinh();
        k.Dung("DR-S mẫu đèn hai đầu: CẢNH BÁO mô hình một chùm, kể cả khi gõ lại Φ", q.So.KetLuan() != MucDat.Dat && q.So.Kiem.Exists(p => p.Muc == MucDat.CanhBao && p.GhiChu.Contains("hai đầu")));
        k.Dung("DR-S pin ghi rõ lấy theo mẫu nào", pin.CanCu.Contains("EML2") && pin.CanCu.Contains("4.5"), pin.CanCu); Dat("DR_PIN", "180"); PhienDoRoi.Tinh(); k.Dung("DR-S gõ tay pin: hết ghi theo mẫu", !pin.CanCu.Contains("EML2") && Muc(PhienDoRoi.Tinh(), "Thời gian sáng") == "Dat", pin.CanCu);
        // Pin không gõ tay thì luôn theo các mẫu đèn đang có trên bản vẽ
        PhongDr m1 = P("PHÒNG MÁY BƠM", Hcn(0, 0, 4, 3)), m2 = P("PHÒNG MÁY BƠM", Hcn(0, 0, 4, 3)); m1.Den.Add(T(2, 1.5)); m2.Den.Add(new TbDr { Ma = "DEN_SUCO_2", X = 1, Y = 1 });
        MauDen mau = ThuVienDen.Ds().Find(m => m.Pin >= 120); LoaiDen lm = new LoaiDen(); ThuVienDen.Chon(lm, mau.Ten); PhienDoRoi.DatQuet("pin.dwg", new List<PhongDr> { m1 }, new List<LoaiDen> { lm });
        k.Chu("DR-S quét ra đèn theo mẫu đã nhớ: có luôn pin của mẫu", PhienDoRoi.Tim(PhienDoRoi.DamBaoThamSo(), "DR_PIN").GiaTri, SoVn.VietGon(mau.Pin, 0));
        PhienDoRoi.DatQuet("pin.dwg", new List<PhongDr> { m2 }, null);
        k.Chu("DR-S đèn theo mẫu không còn trên bản vẽ: bỏ pin của mẫu đó", PhienDoRoi.Tim(PhienDoRoi.DamBaoThamSo(), "DR_PIN").GiaTri, "");

        // Lý do bỏ gộp hai loại chỗ: có thể là giếng thang máy, máy không đặt đèn hộ
        foreach (string[] c in new string[][] { new string[] { "Thang máy, buồng thang", "thang máy, buồng thang" }, new string[] { "Ô hẹp, buồng đệm", "ô hẹp, buồng đệm" } })
        {
            PhongDr gop = P(c[0], Hcn(0, 0, 2.2, 2)); gop.LyDoBo = c[1]; du(new PhongDr[] { hl(), gop }); PhienDoRoi.DeXuat();
            k.Dung("DR-S lý do \"" + c[1] + "\": không đề xuất đèn, bảo chọn loại phòng", gop.DeXuat.Count == 0 && Muc(PhienDoRoi.Tinh(), "đề xuất đèn") == "CanhBao" && LuuY().Contains("Chọn Loại phòng"), gop.DeXuat.Count + " " + LuuY());
            gop.LoaiTay = LoaiPhong.KhoangTrong; PhienDoRoi.DeXuat(); k.Dung("  người dùng chọn loại rồi: đề xuất như thường", gop.DeXuat.Count > 0 && !LuuY().Contains("Chọn Loại phòng"), gop.DeXuat.Count + " " + LuuY());
        }
        // Phòng lý do ghép đã đủ đèn trên bản vẽ: bấm đề xuất không đổi kết luận
        PhongDr gd = P("Thang máy, buồng thang", Hcn(0, 0, 2.2, 2)); gd.LyDoBo = "thang máy, buồng thang"; gd.Den.Add(T(1.1, 1)); Moi(gd); MucDat truoc = PhienDoRoi.Tinh().Phong[0].Muc; PhienDoRoi.DeXuat(); q = PhienDoRoi.Tinh();
        k.Dung("DR-S lý do ghép mà đã đủ đèn: đề xuất xong vẫn ĐẠT", truoc == MucDat.Dat && q.Phong[0].Muc == MucDat.Dat && LuuY().Contains("Đèn đang có đã đủ"), truoc + " " + q.Phong[0].Muc + " " + LuuY());
        // Gara 100 × 60 m: bớt, dời đèn có trần số lượt; đếm tia chứ không đo giờ
        PhongDr ga = P("GARA", Hcn(0, 0, 100, 60), 30); long tia = 0; TKPCCC.TinhToan.MoPhong.LuoiDiem lg = new TKPCCC.TinhToan.MoPhong.LuoiDiem(new TKPCCC.TinhToan.MoPhong.PhongMp { Bien = ga.Bien }, 0.25);
        ga.Luoi.Clear(); for (int i = 0; i < lg.Trong.Length; i++) if (lg.Trong[i]) ga.Luoi.Add(new double[] { lg.X(i), lg.Y(i), lg.Cach[i] }); // lưới như lệnh quét
        ga.Thay = (ax, ay, bx, by) => { if (++tia > 12000000) throw new Exception("quá 12 triệu tia"); return (ax - bx) * (ax - bx) + (ay - by) * (ay - by) < 225; };
        Moi(ga); PhienDoRoi.Den[0].Phi = "310"; PhienDoRoi.Den[0].Beta = "90"; PhienDoRoi.Den[0].Cao = "3"; string vo = ""; try { PhienDoRoi.DeXuat(); } catch (Exception ex) { vo = ex.Message; }
        k.Dung("DR-S gara 6.000 m²: đề xuất dừng trong trần số lượt, đủ đèn, có nhắc dừng sớm", vo == "" && ga.DeXuat.Count > 0 && ga.DeXuatLoi == "" && LuuY().Contains("máy dừng sớm, số đèn có thể bớt thêm được: GARA"), vo + " " + tia + " tia, " + ga.DeXuat.Count + " đèn, " + ga.DeXuatLoi + " " + LuuY());
        PhongDr rg = P("HÀNH LANG", Hcn(0, 0, 20, 3)); Moi(rg); rg.RongTay = "6"; q = PhienDoRoi.Tinh();
        k.Dung("DR-S gõ rộng hơn số đo: in bề rộng dải thật đem tính", q.So.Kiem.Exists(p => p.Ten.Contains("dải giữa rộng 0,5 m của mỗi dải")) && q.So.Kiem.Exists(p => p.GhiChu.Contains("Bề rộng gõ tay 6 m, số đo trên bản vẽ 3 m") && p.GhiChu.Contains("3 dải rộng 1 m")), string.Join(" | ", q.So.Kiem.Select(p => p.Ten + " " + p.GhiChu).ToArray()));
        // không chia dải thì không nói số dải
        Action<string> khongDai = delegate(string ca) { q = PhienDoRoi.Tinh(); k.Dung("DR-S gõ bề rộng, " + ca + ": không nói số dải theo số gõ", !q.So.Kiem.Exists(p => p.GhiChu.Contains("theo số gõ")), string.Join(" | ", q.So.Kiem.Select(p => p.GhiChu).ToArray())); };
        rg.LoaiTay = LoaiPhong.KhoangTrong; khongDai("phòng là khoảng trống"); rg.LoaiTay = null; Cach(1); khongDai("đường rộng xét như khoảng trống"); Cach(0);
    }
    /// Tia không cắt ranh.
    static bool ThayDr(List<double[]> v, double ax, double ay, double bx, double by)
    {
        for (int i = 0, j = v.Count - 1; i < v.Count; j = i++)
        {
            Func<double, double, double, double, double, double, double> s = (px, py, qx, qy, rx, ry) => (qx - px) * (ry - py) - (qy - py) * (rx - px);
            if (s(ax, ay, bx, by, v[i][0], v[i][1]) * s(ax, ay, bx, by, v[j][0], v[j][1]) < 0 && s(v[i][0], v[i][1], v[j][0], v[j][1], ax, ay) * s(v[i][0], v[i][1], v[j][0], v[j][1], bx, by) < 0) return false;
        }
        return true;
    }

    static string LoiTinh() { return string.Join(" | ", PhienDoRoi.Tinh().Loi.ToArray()); }
    static void ONhap(ThuKiem k)
    {
        PhienDoRoi.DatQuet("trong.dwg", new List<PhongDr>(), null); k.Chu("DR-O chưa quét phòng nào", LoiTinh(), "Chưa có phòng nào: quét mặt bằng trước.");
        PhienDoRoi.DatQuet("o.dwg", new List<PhongDr> { P("GARA", Hcn(0, 0, 8, 8), 0.5) }, null); LoaiDen d = PhienDoRoi.Den[0];
        k.Dung("DR-O vừa quét: đòi góc chùm và quang thông, không bịa số", LoiTinh().Contains("thiếu góc chùm β và quang thông Φ hoặc cường độ I0") && PhienDoRoi.HamDoRoi(PhienDoRoi.Phong[0]) == null && PhienDoRoi.DeXuat().Count == 1, LoiTinh());
        d.Phi = "100"; k.Chua("DR-O có Φ mà thiếu β", LoiTinh(), "thiếu góc chùm β, lấy ở catalogue");
        d.Beta = "120"; k.Chu("DR-O đủ số", LoiTinh(), "");
        d.Beta = "120 độ x"; k.Chua("DR-O β gõ sai", LoiTinh(), "góc chùm β");
        d.Beta = "200"; k.Chua("DR-O β ngoài miền", LoiTinh(), "ngoài miền [5; 170]");
        d.Beta = "120"; d.Cao = ""; k.Chua("DR-O cao lắp trống", LoiTinh(), "cao lắp còn trống");
        d.Cao = "2500"; k.Chua("DR-O cao lắp gõ theo mm", LoiTinh(), "cao lắp \"2500\" ngoài miền");
        d.Cao = "2,5"; d.Bang = "0:100;60"; k.Chua("DR-O bảng cường độ sai", LoiTinh(), "bảng cường độ \"60\"");
        d.Bang = "0:100;60:40"; d.Beta = ""; k.Chu("DR-O có bảng thì không cần β, Φ", LoiTinh(), "");
        PhienDoRoi.Phong[0].RongTay = "2m5"; k.Chua("DR-O bề rộng gõ sai: nêu tên phòng", LoiTinh(), "GARA: bề rộng");
        PhienDoRoi.Phong[0].RongTay = ""; Dat("DR_MF", "80"); k.Chua("DR-O MF gõ 80 thay vì 0,8", LoiTinh(), "DR_MF");
    }

    static void TriThuc(ThuKiem k)
    {
        string f = TimDuLieu.FileTriThuc(PhienDoRoi.TRI_THUC);
        if (!k.Dung("DR-MD có " + PhienDoRoi.TRI_THUC, f != null)) return;
        string md = File.ReadAllText(f, System.Text.Encoding.UTF8), html = MdHtml.DoiThan(md);
        List<string> thieu = PhienDoRoi.MA_LUOI.Concat(PhienDoRoi.TaoMacDinh().Select(t => t.Ma)).Where(m => !html.Contains("id=\"r-" + ChuVn.Slug(m) + "\"")).ToList();
        k.Dung("DR-MD mọi mã có dòng trong bảng mục 3 (nút ?)", thieu.Count == 0, string.Join(", ", thieu.ToArray()));
        foreach (ThamSo t in PhienDoRoi.TaoMacDinh().Where(t => t.GiaTriMacDinh.Length > 0))
        {
            int i = md.IndexOf("| `" + t.Ma + "` |", StringComparison.Ordinal);
            if (i >= 0) k.Chu("DR-MD mặc định " + t.Ma + " trong trợ giúp = trong mã", md.Substring(i, md.IndexOf('\n', i) - i).Split('|')[6].Trim(), t.GiaTriMacDinh);
        }
        k.Dung("DR-MD có mục 9 cho phụ lục căn cứ", (MdHtml.LayMuc(md, 9) ?? "").Contains("[C1]"));
    }
}
