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
        Quang(k); Tim(k); Loai(k); HanhLang(k); TrongPhong(k); Bien(k); LoiDi(k); Loa(k); Them(k); ThuTu(k); QuetLai(k); ONhap(k); TriThuc(k);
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

        p = P("HÀNH LANG", Hcn(0, 0, 10, 3)); Moi(p); q = PhienDoRoi.Tinh();
        k.Dung("DR-H rộng 3 m: 5.1.2 chỉ CẢNH BÁO, nêu chưa có nguyên văn, kể cả khi đủ sáng", Muc(q, "trung bình dọc tim") == "CanhBao" && Muc(q, "dải giữa") == "CanhBao" && Kiem(q, "dải giữa").GhiChu.Contains("CHƯA CÓ NGUYÊN VĂN"));
        PhienDoRoi.Den[0].Phi = "9000"; q = PhienDoRoi.Tinh(); PhienDoRoi.Phong[0].Den.Add(T(5, 1.5)); q = PhienDoRoi.Tinh();
        k.Dung("DR-H rộng 3 m, đủ sáng: vẫn CẢNH BÁO, không nói đạt", q.Phong[0].Xet.DatTb && q.Phong[0].Xet.DatMin && Muc(q, "trung bình dọc tim") == "CanhBao" && Muc(q, "dải giữa") == "CanhBao");
        PhienDoRoi.Phong[0].Den.Clear(); PhienDoRoi.Den[0].Phi = "100";
        PhienDoRoi.Phong[0].RongTay = "2"; q = PhienDoRoi.Tinh();
        k.Dung("DR-H gõ bề rộng 2 m: áp 5.1.2, dải giữa 1 m, ghi rõ sửa tay", Muc(q, "dải giữa rộng 1 m") == "KhongDat" && q.So.GhiChu.Exists(g => g.Contains("bề rộng sửa tay 2 m") && g.Contains("rộng 3 m")));

        p = P("HÀNH LANG", Hcn(0, 0, 10, 1.5)); p.Den.Add(T(5, 0.75)); p.Thay = (ax, ay, bx, by) => (ax < 7) == (bx < 7); Moi(p); q = PhienDoRoi.Tinh();
        k.Dung("DR-H vách chắn ở x = 7: phía sau 0 lux", q.Phong[0].Xet.Min == 0 && q.Phong[0].XauNhat()[0] > 7 && Math.Abs(PhienDoRoi.HamDoRoi(p)(5, 0.75) - i0 / 6.25) < 1e-9 && PhienDoRoi.HamDoRoi(p)(8, 0.75) == 0);
    }

    static void TrongPhong(ThuKiem k)
    {
        // 8 × 8, lưới 0,5: lõi bỏ viền 0,5 m còn 14 × 14 điểm (tâm ô cách ranh 0,25 bị bỏ)
        PhongDr p = P("GARA", Hcn(0, 0, 8, 8), 0.5); p.Den.Add(T(4, 4)); Moi(p); KqDoRoi q = PhienDoRoi.Tinh(); KqPhongDr r = q.Phong[0];
        double i0 = 100 / Math.PI, xa = 6.25 + 2 * 3.5 * 3.5; // góc lõi (0,5; 0,5), lưới chỉ tới (0,75; 0,75)
        k.Dung("DR-P lõi 196 điểm lưới, thêm điểm đường viền", r.Bai.Diem.Count(d => !d.Mep) == 196 && r.E.Length > 196, r.E.Length.ToString());
        k.So("DR-P góc lõi cách đèn 3,5 × 3,5", r.E[r.Xet.IMin], i0 * 6.25 / (xa * xa), TOL);
        k.Dung("DR-P góc lõi 0,21 lux, trung bình vẫn trên 0,5: trung bình ĐẠT, mọi điểm chỉ CẢNH BÁO", r.Xet.Min == 0.21 && Muc(q, "trung bình vùng lõi") == "Dat" && Muc(q, "mọi điểm vùng lõi") == "CanhBao", r.Xet.Min + " " + r.TbLoi);
        p = P("GARA", Hcn(0, 0, 8, 8), 0.5); Moi(p); q = PhienDoRoi.Tinh();
        k.Dung("DR-P không đèn: trung bình lõi 0 ⇒ KHÔNG ĐẠT", Muc(q, "trung bình vùng lõi") == "KhongDat");
        p = P("SẢNH", Hcn(0, 0, 6, 0.9), 0.1); p.Den.Add(T(3, 0.45)); Moi(p); q = PhienDoRoi.Tinh();
        k.Dung("DR-P phòng rộng 0,9 m: bỏ viền thì hết điểm ⇒ xét cả phòng, có báo, không nói đạt", q.Phong[0].E.Length == p.Luoi.Count && Muc(q, "trung bình vùng lõi") == "CanhBao" && q.Phong[0].TbLoi > 0.5 && Kiem(q, "trung bình vùng lõi").GhiChu.Contains("không còn điểm nào"));
        // Hành lang cong, không có đoạn ranh nào song song: không dựng được tim ⇒ không được nói đạt theo mức 0,5 lux của khoảng trống
        p = P("HÀNH LANG", Enumerable.Range(0, 24).Select(i => D(3 * Math.Cos(i * Math.PI / 12), 3 * Math.Sin(i * Math.PI / 12))).ToList()); p.Den.Add(T(0, 0)); Moi(p); PhienDoRoi.Phong[0].Tim.Clear(); PhienDoRoi.Den[0].Phi = "900"; q = PhienDoRoi.Tinh();
        k.Dung("DR-P đường thoát nạn không dựng được tim: đủ 0,5 lux vẫn CẢNH BÁO", q.Phong[0].Xet.DatMin && Muc(q, "trung bình vùng lõi") == "CanhBao" && Kiem(q, "trung bình vùng lõi").GhiChu.Contains("5.1.2"));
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
        d.I0 = "1000"; KqDoRoi q = PhienDoRoi.Tinh(); // trong 60 – 90°: 1000·cos 60° = 500
        k.Dung("DR-LOA 1000 cd ⇒ chỉ CẢNH BÁO, nói rõ trong 60 – 90° là 500 cd", Muc(q, "Lóa") == "CanhBao" && Kiem(q, "Lóa").GhiChu.Contains("500 cd, không vượt"), Kiem(q, "Lóa").GhiChu);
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
