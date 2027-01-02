// Thu10_HinhBom.cs — sơ đồ nguyên lý cụm bơm (HinhBom.cs, thuần): DN lấy từ bảng Về bơm / tự chọn theo vận tốc, số tuyến ra theo nguồn và họng,
// đủ ký hiệu, ký hiệu không đè nhau, ống chạm mép ký hiệu, chữ không đè nét, không đè chữ, không đè ký hiệu. Đặt biến HINHBOM_PNG = đường dẫn ⇒ ghi thêm ảnh để xem bằng mắt.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class Thu10_HinhBom
{
    public static void Chay(ThuKiem k)
    {
        // một nguồn, không họng, không bảng Về bơm: mọi DN tự chọn
        DauVaoMang dv = new DauVaoMang(); KetQuaMang kq = Kq(64.2, 82, 290.5);
        SoLieuBom s = SoLieuBom.Tu(Mang(125, 0, 0), kq, dv);
        k.Dung("HB ra trục sprinkler = DN đoạn sát nguồn", s.Ra.Count == 1 && s.Ra[0].Dn == 125 && !s.Ra[0].TuChon && s.Ra[0].BaoDong, Ra(s));
        k.Dung("HB DN hút tự chọn đạt 2,8 m/s, nhỏ hơn một cỡ thì vượt", s.HutTuChon && V(s.DnHut, 65) <= 2.8 && SoLieuBom.DnNho(65, V(s.DnHut, 65) - 0.01, dv) != s.DnHut && V(125, 65) > 2.8, "DN" + s.DnHut);
        k.Dung("HB ống đẩy tự chọn không nhỏ hơn ống ra trục", s.DayTuChon && s.DnDay == 125 && s.DnGop == 125, "DN" + s.DnDay + " góp DN" + s.DnGop);
        k.Dung("HB mọi tuyến ra qua van giám sát (5.1.15), hình không ghi dấu * hay câu DN máy tự chọn", Co(HinhBom.Tao(s), "DN" + s.DnHut) && Co(HinhBom.Tao(s), "DN125") && !HinhBom.Tao(s).Khoi.Exists(q => q.Ten == "VAN_CONG") && !HinhBom.Tao(s).Chu.Exists(q => q.Chu.Contains("*")));
        k.Dung("HB lưu lượng quá lớn: không bịa DN", SoLieuBom.DnNho(1e6, 2.8, dv) == 0);
        Hinh(k, "một trục", s, 1, 0);

        // hai nguồn + họng riêng + ngoài nhà + bảng Về bơm
        dv.Hong = new HongTl(); dv.Hong.Rieng = true; dv.QNgoai = 15; dv.SoTruc = 2;
        VeBom(dv, 200, false, true); VeBom(dv, 150, true, false); VeBom(dv, 125, true, false); VeBom(dv, 100, false, false);
        s = SoLieuBom.Tu(Mang(125, 100, 65), kq, dv);
        k.Dung("HB hút, góp, đẩy theo bảng Về bơm (ống nửa Q không tính)", s.DnHut == 200 && s.DnGop == 150 && s.DnDay == 125 && !s.HutTuChon && !s.DayTuChon, s.DnHut + " " + s.DnGop + " " + s.DnDay);
        k.Dung("HB hai nguồn + họng riêng + ngoài nhà = 4 tuyến, ra trục theo ống về bơm DN100 đã khai", s.Ra.Count == 4 && s.Ra[0].Dn == 100 && s.Ra[1].Dn == 100 && s.Ra[2].Dn == 65 && !s.Ra[2].BaoDong && s.Ra[3].TuChon && s.Ra[3].Dn == 100, Ra(s));
        HinhPhang h = Hinh(k, "hai trục + họng riêng + ngoài nhà", s, 2, 2);
        k.Dung("HB thể tích bể", Co(h, SoVn.VietGon(s.Bom.VBe, 2) + " m³"));
        string png = Environment.GetEnvironmentVariable("HINHBOM_PNG");
        if (!string.IsNullOrEmpty(png)) System.IO.File.WriteAllBytes(png, VeGdi.Png(h, 3200, 3200));

        // hai trục, ống về bơm mỗi trục to hơn ống sát nguồn: ống ra trục, ống đẩy, ống góp không nhỏ hơn ống đã khai; tuyến họng riêng không theo ống đó
        DauVaoMang hai = new DauVaoMang(); hai.SoTruc = 2; hai.Hong = new HongTl(); hai.Hong.Rieng = true; VeBom(hai, 150, false, false);
        s = SoLieuBom.Tu(Mang(125, 0, 65), kq, hai);
        k.Dung("HB hai trục: ống về bơm DN150 ra đủ hai trục, đẩy, góp", s.Ra.Count == 3 && s.Ra[0].Dn == 150 && s.Ra[1].Dn == 150 && !s.Ra[0].TuChon && s.Ra[2].Dn == 65 && s.DnDay == 150 && s.DnGop == 150, Ra(s) + "đẩy DN" + s.DnDay + " góp DN" + s.DnGop);
        VeBom(hai, 200, true, false); s = SoLieuBom.Tu(Mang(125, 0, 65), kq, hai);
        k.Dung("HB hai trục + ống góp DN200: ra trục vẫn DN150", s.Ra[0].Dn == 150 && s.Ra[1].Dn == 150 && s.DnGop == 200 && s.DnDay == 200, Ra(s) + "góp DN" + s.DnGop);

        // van báo động đặt tại chỗ nước vào mạng: trạm bơm chỉ còn van cổng, DN ra trục không đổi
        hai.ViTriBdk = "nguon"; s = SoLieuBom.Tu(Mang(125, 0, 65), kq, hai);
        k.Dung("HB van báo động tại nguồn: ba tuyến ra, không cụm van báo động, vẫn DN150", s.Ra.Count == 3 && !s.Ra.Exists(r => r.BaoDong) && s.Ra[0].Dn == 150 && s.Ra[1].Dn == 150 && s.Ra[2].Dn == 65, Ra(s));
        Hinh(k, "van báo động tại nguồn", s, 0, 3);

        // một trục: ống về bơm to hơn ống sát nguồn là ống ra trục; khai một trục mà mạng hai nguồn thì ống đó là ống chung
        DauVaoMang mot = new DauVaoMang(); VeBom(mot, 150, false, false);
        k.Dung("HB một trục: ra trục theo ống về bơm DN150", SoLieuBom.Tu(Mang(125, 0, 0), kq, mot).Ra[0].Dn == 150 && SoLieuBom.Tu(Mang(125, 100, 0), kq, mot).Ra[1].Dn == 100);
        mot = new DauVaoMang(); VeBom(mot, 100, false, false); s = SoLieuBom.Tu(Mang(125, 0, 0), kq, mot);
        k.Dung("HB một trục: ống về bơm nhỏ hơn ống sát nguồn vẫn ghi cỡ đã khai", s.Ra[0].Dn == 100 && s.DnDay == 100 && s.DnGop == 100, Ra(s));
        mot = new DauVaoMang(); VeBom(mot, 150, true, false); VeBom(mot, 200, true, false); s = SoLieuBom.Tu(Mang(125, 0, 0), kq, mot);
        k.Dung("HB một trục chỉ khai ống cả Q: ra trục theo dòng đầu", s.Ra[0].Dn == 150 && s.DnGop == 200, Ra(s));

        // họng chung mạch: không có tuyến riêng từ trạm bơm; hai trục khai tay mà mạng một nguồn
        dv.Hong.Rieng = false; dv.QNgoai = 0;
        s = SoLieuBom.Tu(Mang(125, 0, 0), kq, dv);
        k.Dung("HB họng chung mạch: 2 trục cùng DN, tên có họng nước", s.Ra.Count == 2 && s.Ra[0].Dn == 100 && s.Ra[1].Dn == 100 && s.Ra[1].Ten.Contains("họng nước"), Ra(s));
        Hinh(k, "họng chung mạch", s, 2, 0);

        // chỉ họng nước
        kq.ChiHong = true;
        s = SoLieuBom.Tu(Mang(0, 0, 65), kq, dv);
        k.Dung("HB chỉ họng nước: một tuyến, không van báo động, DN100 của ống mỗi trục", s.Ra.Count == 1 && s.Ra[0].Dn == 100 && !s.Ra[0].BaoDong, Ra(s));
        Hinh(k, "chỉ họng nước", s, 0, 1);
        MangOng roi = Mang(0, 0, 80); roi.NutNguonHong.Add(6); Doan(roi, 6, 7, 65, ""); s = SoLieuBom.Tu(roi, kq, new DauVaoMang());
        k.Dung("HB hai mạch họng DN80, DN65: tuyến ra ghi DN80, chỗ vào DN65 không lấy theo", s.Ra.Count == 1 && s.Ra[0].Dn == 80 && s.Ra[0].Nut.Contains(4) && !s.Ra[0].Nut.Contains(6), Ra(s));
        // chỉ họng, hai trục: ống về bơm to hơn ống sát nguồn không mất khỏi sơ đồ; tuyến ngoài nhà không theo ống đó
        hai = new DauVaoMang(); hai.SoTruc = 2; hai.Hong = new HongTl(); hai.QNgoai = 15; VeBom(hai, 150, false, false); s = SoLieuBom.Tu(Mang(0, 0, 100), kq, hai);
        k.Dung("HB chỉ họng, hai trục: ra họng, đẩy, góp theo ống về bơm DN150", s.Ra.Count == 2 && s.Ra[0].Dn == 150 && !s.Ra[0].BaoDong && s.Ra[1].Dn == 100 && s.DnDay == 150 && s.DnGop == 150, Ra(s) + "đẩy DN" + s.DnDay + " góp DN" + s.DnGop);

        k.Dung("HB bảng bơm: lưu lượng, cột áp của bơm chính, dự phòng, bù áp", Dem(h, "65") == 2 && Dem(h, "85") == 2 && Dem(h, "2") == 3 && Dem(h, "95") == 1, Dem(h, "65") + " " + Dem(h, "85") + " " + Dem(h, "2") + " " + Dem(h, "95")); // "2": số ② hai chỗ + bù áp

        TramBom(k);

        // 1–5 tuyến ra, mọi cách chia van báo động / van cổng; DN dài, tên dài
        for (int n = 1; n <= 5; n++)
            for (int bd = 0; bd <= n; bd++)
            {
                SoLieuBom t = new SoLieuBom(); t.Bom = s.Bom; t.DnHut = t.DnDay = t.DnGop = t.DnBu = 250; t.HutTuChon = t.DayTuChon = true;
                for (int i = 0; i < n; i++) { RaBom r = new RaBom(); r.Ten = "Ra hệ thống sprinkler + họng nước chữa cháy (trục " + (i + 1) + ")"; r.Dn = 250; r.TuChon = true; r.BaoDong = i < bd; t.Ra.Add(r); }
                Hinh(k, n + " tuyến ra, " + bd + " van báo động", t, bd, n - bd);
            }
    }

    // ký hiệu có dòng trong bảng ký hiệu: chỉ những thứ có trên hình, đứng cuối Khoi
    static readonly string[] BANG = { "VAN_GIAM_SAT", "VAN_BAO_DONG", "VAN_KHOA", "VAN_1_CHIEU", "VAN_AN_TOAN", "KHOP_MEM", "Y_LOC", "RO_HUT", "DONG_HO", "VAN_XA_KHI", "CONG_TAC_AP", "HONG_TIEP_BOM", "HONG_LAY" };

    // trạm 2 bơm, dự phòng điện, bể ngang bơm, cỡ ống phụ, bồn dầu: mỗi luật của SoLieuBom một ca, rồi mọi tổ hợp soát đè nhau
    static void TramBom(ThuKiem k)
    {
        Func<DauVaoMang, double, double, SoLieuBom> tu = (d, q, be) => { d.QBomChon = q; d.HBomChon = 60; d.VBeChon = be; return SoLieuBom.Tu(new MangOng(), new KetQuaMang(), d); };
        KetQuaMang hong = Kq(5, 40, 18); hong.ChiHong = true; DauVaoMang a = new DauVaoMang();
        SoLieuBom s = SoLieuBom.Tu(Mang(0, 0, 65), hong, a);
        k.Dung("HB hệ chỉ có họng nước: trạm 2 bơm, không bù áp, không bình", s.SoBom == 2 && !s.CoBu && s.DnBu == 0 && s.DnBinh == 0);
        a.BomBu = "co"; k.Dung("HB hệ chỉ có họng nước khai có bù áp: 3 bơm", SoLieuBom.Tu(Mang(0, 0, 65), hong, a).SoBom == 3);
        a = new DauVaoMang(); a.BomBu = "khong"; s = tu(a, 20, 72); k.Dung("HB hệ đầu phun khai không bù áp: 2 bơm, nhắc 5.7.4", s.SoBom == 2 && s.Nhac(true).Exists(t => t.Contains("5.7.4")) && !s.Nhac(false).Exists(t => t.Contains("5.7.4")));
        s = tu(new DauVaoMang(), 20, 72); k.Dung("HB ống bơm bù áp không dưới DN50", s.SoBom == 3 && s.DnBu == 50 && SoLieuBom.DnNho(s.Bom.QBu, 2.8, a) < 50, "DN" + s.DnBu);

        // cấp bể: DN40 ở 2 m/s đủ tới khoảng 239 m³ trong 24 giờ (d trong 42 mm); giờ phục hồi dài hơn thì ống nhỏ hơn
        Func<double, double, int> cap = (be, gio) => { DauVaoMang d = new DauVaoMang(); d.GioPhucHoi = gio; return tu(d, 20, be).DnCapBe; };
        k.Chu("HB cỡ ống cấp bể 50, 235, 250, 600 m³ trong 24 giờ; 250 m³ trong 36 giờ; không có thể tích", cap(50, double.NaN) + " " + cap(235, double.NaN) + " " + cap(250, double.NaN) + " " + cap(600, double.NaN) + " " + cap(250, 36) + " " + cap(0, 24), "40 40 50 65 40 0");
        s = tu(new DauVaoMang(), 20, 235); k.Dung("HB ống cấp bể đủ thể tích trong giờ cho phép, tính bằng đường kính trong", s.GioPhucHoi == 24 && 235 / s.QCapBe <= 24 && Math.Abs(s.QCapBe - 20 * 0.36 / V(s.DnCapBe, 1)) < 0.01 * s.QCapBe, s.QCapBe + "");
        HinhPhang h = HinhBom.Tao(s); k.Dung("HB bảng phục hồi bể ghi số đã tính, bảng bơm có thể tích bể", Co(h, "≤ 24") && Co(h, SoVn.VietGon(s.QCapBe, 2)) && Co(h, "THỂ TÍCH BỂ NƯỚC CHỮA CHÁY") && Dem(h, "235 m³") == 2);
        s = tu(new DauVaoMang(), 20, 0); k.Dung("HB chưa có thể tích bể: DN?, không bảng phục hồi, có nhắc", Co(HinhBom.Tao(s), "ỐNG DN?") && !HinhBom.Tao(s).Chu.Exists(t => t.Chu.Contains("PHỤC HỒI")) && s.Nhac(true).Exists(t => t.Contains("Chưa có thể tích bể")));

        // họng tiếp nước: không dưới DN80 (TCVN 7336:2021 5.8.11), đúng cỡ của ba tờ mẫu biết lưu lượng; đường thử theo lưu lượng bơm
        Func<double, string> tt = q => { SoLieuBom t = tu(new DauVaoMang(), q, 72); return t.DnTiep + "/" + t.DnThu; };
        k.Chu("HB họng tiếp / đường thử: 2,5; 16,5; 50; 65 l/s", tt(2.5) + " " + tt(16.5) + " " + tt(50) + " " + tt(65), "80/50 80/65 100/125 100/125");
        k.Dung("HB lưu lượng quá lớn: họng tiếp ghi DN?, không kẹp về DN80", tu(new DauVaoMang(), 1e6, 72).DnTiep == 0);

        // cỡ người dùng khai thắng cỡ máy chọn: hình, bảng phục hồi, câu nhắc theo cỡ đó
        Func<int, int, int, double, SoLieuBom> khai = (c, t, th, be) => { DauVaoMang d = new DauVaoMang(); d.DnCapBe = c; d.DnTiep = t; d.DnThu = th; return tu(d, 20, be); };
        s = khai(80, 100, 65, 180); h = HinhBom.Tao(s);
        k.Dung("HB khai DN cấp bể 80, họng tiếp 100, đường thử 65: lên hình, tính lại giờ phục hồi, không nhắc", s.DnCapBe == 80 && s.DnTiep == 100 && s.DnThu == 65 && s.QCapBe > 30 && Dem(h, "ỐNG DN80") == 1 && Co(h, SoVn.VietGon(Math.Ceiling(1800 / s.QCapBe) / 10, 1)) && !s.Nhac(true).Exists(t => t.Contains("khai DN")), s.QCapBe + "");
        s = khai(32, 65, 50, 250); k.Dung("HB khai DN nhỏ: nhắc quá 24 giờ (H.1.3.4) và dưới DN80 (5.8.11)", s.Nhac(true).Exists(t => t.Contains("khai DN32") && t.Contains("H.1.3.4")) && s.Nhac(true).Exists(t => t.Contains("khai DN65") && t.Contains("5.8.11")), string.Join(" ", s.Nhac(true).ToArray()));
        k.Dung("HB mọi DN khai được đều có trong Bảng B.2", !Array.Exists(ThamSoTl.DN_TRAM, t => t != "Tự động" && khai(int.Parse(t), 0, 0, 72).QCapBe <= 0));
        List<ThamSo> ds = ThamSoTl.TaoMacDinh(null); List<string> loi = new List<string>(); DauVaoMang dt = ThamSoTl.DocVao(ds, null, null, null, loi);
        k.Dung("HB cửa sổ: DN trạm mặc định tự động, giờ dầu 3 không lỗi", dt.DnCapBe + dt.DnTiep + dt.DnThu == 0 && dt.GioDau == 3 && !loi.Exists(t => t.Contains("TL_GIO_DAU") || t.Contains("TL_KW_DIESEL") || t.Contains("TL_DN_")), string.Join(" ", loi.ToArray()));
        ThamSoTl.Tim(ds, "TL_DN_CAP_BE").GiaTri = "80"; ThamSoTl.Tim(ds, "TL_DN_TIEP").GiaTri = "100"; ThamSoTl.Tim(ds, "TL_DN_THU").GiaTri = "65"; ThamSoTl.Tim(ds, "TL_GIO_DAU").GiaTri = "0"; ThamSoTl.Tim(ds, "TL_KW_DIESEL").GiaTri = "0";
        loi = new List<string>(); dt = ThamSoTl.DocVao(ds, null, null, null, loi);
        k.Dung("HB cửa sổ: DN trạm đã chọn vào số liệu; 0 giờ dầu, 0 kW bị chặn", dt.DnCapBe == 80 && dt.DnTiep == 100 && dt.DnThu == 65 && loi.Exists(t => t.Contains("TL_GIO_DAU")) && loi.Exists(t => t.Contains("TL_KW_DIESEL")), string.Join(" ", loi.ToArray()));

        // quá 1 000 m³ phải chia bể (5.7.13)
        k.Dung("HB bể quá 1 000 m³: nhắc chia hai bể; đúng 1 000 thì không", khai(0, 0, 0, 1000.5).Nhac(true).Exists(t => t.Contains("5.7.13")) && !khai(0, 0, 0, 1000).Nhac(true).Exists(t => t.Contains("5.7.13")));

        // họng mạch riêng mà mạng chưa có ống nối tủ: 5 m/s, không nhỏ hơn van họng
        Func<double, int, int> ho = (q, dn) => { DauVaoMang d = new DauVaoMang(); d.Hong = new HongTl(); d.Hong.Rieng = true; d.Hong.Dn = dn; KetQuaMang r = Kq(20, 50, 72); r.QVT = q; return SoLieuBom.Tu(new MangOng(), r, d).Ra.Find(x => x.Ten.StartsWith("Ra họng nước")).Dn; };
        k.Chu("HB tuyến ra họng chưa biết cỡ: 2,5; 5; 15 l/s van DN50, 5 l/s van DN65", ho(2.5, 50) + " " + ho(5, 50) + " " + ho(15, 50) + " " + ho(5, 65), "50 50 65 65");

        // bản vẽ cũ còn khối PCCC_SD_TU_BOM ghi sẵn ba bơm, khối đã có thì không chép đè: hình mới phải dùng tên khác
        k.Dung("HB tủ bơm không dùng lại tên khối cũ", !KyHieuSd.Goc.ContainsKey("TU_BOM") && KyHieuSd.Goc.ContainsKey("TU_BOM_2"));

        // bể ngang bơm khi khai hoặc khi mực nước thấp nhất cao hơn trục bơm
        Func<string, double, bool> ngang = (cho, zn) => { DauVaoMang d = new DauVaoMang(); d.ChoBe = cho; d.ZNuoc = zn; return tu(d, 20, 72).BeNgang; };
        k.Dung("HB bể ngang bơm: theo khai, không khai thì theo cao độ mực nước", ngang("ngang", 0) && !ngang("", 0) && ngang("", 0.5) && !ngang("duoi", 0.5) && !ngang("", -3));

        a = new DauVaoMang(); a.ChoBe = "ngang"; h = HinhBom.Tao(tu(a, 20, 72)); List<NetPhang> que = h.Net.FindAll(t => t.Lop == "PCCC_TT_SD_BOM_DIEN" && t.Dinh.Count == 3 && t.Dinh[0][0] == 74.9);
        k.Dung("HB bể ngang bơm: ba que đo mực nước đều trên miệng hút bơm chính", que.Count == 3 && que.TrueForAll(t => t.Dinh[2][1] > -0.6) && que[0].Dinh[2][1] > que[1].Dinh[2][1] && que[1].Dinh[2][1] > que[2].Dinh[2][1], que.Count + "");
        ChuPhang cb = h.Chu.Find(t => t.Chu == "DN50" && t.V < -35 && t.V > -38); k.Dung("HB chữ DN nhánh bình tích áp cách ống góp từ 1 mm", cb != null && 216.7 - Hop(cb).Right >= 1, cb == null ? "" : Hop(cb).Right + "");
        k.Dung("HB van xả khí: trên hình và trong bảng ký hiệu cùng layer", h.Khoi.FindAll(t => t.Ten == "VAN_XA_KHI").Count == 2 && h.Khoi.FindAll(t => t.Ten == "VAN_XA_KHI").TrueForAll(t => t.Lop == "PCCC_TT_SD_BOM_KYHIEU"));

        // trục cấp DN100 kéo ống đẩy, ống hút lớn theo
        s = tu(new DauVaoMang(), 10, 72); int hut = s.DnHut; SoDoCc cc = new SoDoCc(); cc.Truc = new int[] { 100 }; cc.DatTruc(s);
        k.Dung("HB ống hút tự chọn không nhỏ hơn ống đẩy", hut == 65 && s.DnDay == 100 && s.DnHut == 100, hut + " " + s.DnDay + " " + s.DnHut);

        // bồn dầu
        a = new DauVaoMang(); a.KwDiesel = 80; s = tu(a, 50, 180); k.Dung("HB bồn dầu 80 kW, 3 giờ đề xuất: 65 lít lên ghi chú", Math.Abs(s.LitDau - 80 * 0.228 / 0.85 * 3) < 1e-9 && HinhBom.Tao(s).Chu.Exists(t => t.Chu.EndsWith("= 65 lít.")) && s.Nhac(true).Exists(t => t.Contains("đề xuất (7/9")));
        a.GioDau = 30; k.Dung("HB bồn dầu quá 500 lít: nhắc 5.8.18", tu(a, 50, 180).Nhac(true).Exists(t => t.Contains("VƯỢT 500")));
        a.DuPhongDien = true; s = tu(a, 50, 180); h = HinhBom.Tao(s);
        k.Dung("HB dự phòng bơm điện: EP-02, hai nguồn điện, không nhắc dầu", Co(h, "EP-02") && !Co(h, "DP-01") && Co(h, "NGUỒN ĐIỆN 2 (ĐỘC LẬP)") && !h.Chu.Exists(t => t.Chu.ToLower().Contains("diesel")) && !s.Nhac(true).Exists(t => t.Contains("dầu")));

        string png = Environment.GetEnvironmentVariable("HINHBOM_PNG");
        foreach (bool bu in new bool[] { true, false }) foreach (bool dien in new bool[] { false, true }) foreach (bool ng in new bool[] { false, true }) foreach (double be in new double[] { 1250.5, 0 }) foreach (int ra in new int[] { 1, 4 })
        {
            a = new DauVaoMang(); a.BomBu = bu ? "co" : "khong"; a.DuPhongDien = dien; a.ChoBe = ng ? "ngang" : "duoi"; a.KwDiesel = 250; a.QNgoai = ra == 4 ? 15 : 0; s = tu(a, 65, be); s.Ra.Clear();
            for (int i = 0; i < ra; i++) { RaBom r = new RaBom(); r.Ten = "Ra hệ thống " + (i + 1); r.Dn = 150; r.BaoDong = bu && i < 2; s.Ra.Add(r); }
            int bd = s.Ra.FindAll(r => r.BaoDong).Count; string ca = s.SoBom + " bơm" + (dien ? " dự phòng điện" : "") + (ng ? " bể ngang" : "") + " bể " + be + " " + ra + " tuyến";
            h = Hinh(k, ca, s, bd, ra - bd);
            if (!string.IsNullOrEmpty(png) && be > 0 && (ra == 1) == !bu) System.IO.File.WriteAllBytes(png.Replace(".png", "_" + s.SoBom + (dien ? "d" : "") + (ng ? "n" : "") + ".png"), VeGdi.Png(h, 3200, 3200));
        }
    }

    static HinhPhang Hinh(ThuKiem k, string ca, SoLieuBom s, int baoDong, int vanCong)
    {
        HinhPhang h = HinhBom.Tao(s);
        string dem = "", sai = ""; int n = s.SoBom, co = s.CoBu ? 1 : 0, duoi = s.BeNgang ? 0 : 1;
        List<KhoiPhang> ve = h.Khoi.GetRange(0, h.Khoi.Count - Array.FindAll(BANG, t => h.Khoi.Exists(q => q.Ten == t)).Length);
        foreach (string l in new string[] { "RO_HUT", "Y_LOC", "KHOP_MEM", "VAN_1_CHIEU", "DONG_HO", "BOM", "BOM_BU", "CONG_TAC_AP", "BINH_TICH_AP", "HONG_TIEP_BOM", "HONG_LAY", "VAN_AN_TOAN", "VAN_PHAO", "TU_BOM_2", "VAN_KHOA", "VAN_BAO_DONG", "VAN_GIAM_SAT", "VAN_XA_KHI" })
            dem += ve.FindAll(delegate(KhoiPhang q) { return q.Ten == l; }).Count + " ";
        k.Chu("HB " + ca + ": đủ ký hiệu", dem.Trim(), string.Join(" ", Array.ConvertAll(new int[] { duoi * n, n, 2 * n, n + 1, 2 * n + 1, 2, co, n, co, 1, 1, 1, 1, 1, 4 + co + duoi * n, baoDong, 2 * n + 1 + baoDong + vanCong, 1 }, x => x.ToString())));

        List<RectangleF> kh = h.Khoi.ConvertAll<RectangleF>(HopKhoi);
        for (int i = 0; i < kh.Count; i++) for (int j = 0; j < i; j++) if (kh[i].IntersectsWith(kh[j])) sai += h.Khoi[i].Ten + " đè " + h.Khoi[j].Ten + "; ";
        k.Dung("HB " + ca + ": ký hiệu không đè nhau", sai == "", sai);

        sai = "";
        foreach (KhoiPhang q in ve)
        {
            if (q.Ten == "TU_BOM_2") continue;
            double nua = KyHieuSd.Lay(q.Ten).Nua; double[] a = KyHieuSd.Dat(q, -nua, 0), b = KyHieuSd.Dat(q, nua, 0);
            bool dau = q.Ten == "VAN_AN_TOAN" || nua > 0; // ống dừng ở mép ký hiệu; nua = 0: ống đi suốt hoặc dừng ở gốc
            if (dau ? !(ChamOng(h, b, true) && (q.Ten == "BINH_TICH_AP" || ChamOng(h, a, true))) : !ChamOng(h, a, false)) sai += q.Ten + " (" + q.U + ";" + q.V + "); ";
        }
        k.Dung("HB " + ca + ": ống chạm mép ký hiệu", sai == "", sai);

        List<RectangleF> hop = new List<RectangleF>(); sai = "";
        foreach (ChuPhang c in h.Chu)
        {
            RectangleF r = Hop(c);
            for (int i = 0; i < hop.Count; i++) if (r.IntersectsWith(hop[i])) sai += "'" + c.Chu + "' đè '" + h.Chu[i].Chu + "'; ";
            hop.Add(r);
            for (int i = 0; i < kh.Count; i++) if (r.IntersectsWith(kh[i])) sai += "'" + c.Chu + "' đè " + h.Khoi[i].Ten + "; ";
            foreach (NetPhang m in h.Net)
            {
                List<double[]> d = KyHieuSd.Duong(m);
                for (int i = 0; i < d.Count - (m.Kin ? 0 : 1); i++)
                    if (Cat(r, d[i][0], d[i][1], d[(i + 1) % d.Count][0], d[(i + 1) % d.Count][1])) { sai += "'" + c.Chu + "' đè nét " + m.Lop + " (" + d[i][0] + ";" + d[i][1] + "); "; break; }
            }
        }
        k.Dung("HB " + ca + ": chữ không đè nét, ký hiệu, chữ", sai == "", sai);
        double[] o = h.Hop(); double tren = double.MinValue, day = double.MaxValue;
        foreach (NetPhang m in h.Net) if (m.Kin) foreach (double[] d in m.Dinh) { tren = Math.Max(tren, d[1] + m.Day / 2); day = Math.Min(day, d[1] - m.Day / 2); }
        k.Dung("HB " + ca + ": mép trên, mép dưới hình là khung bảng (điểm đặt góc trên trái)", o[3] - tren < 1e-9 && day - o[1] < 1e-9, o[1] + " " + o[3]);
        return h;
    }

    static RectangleF HopKhoi(KhoiPhang k)
    {
        double[] b = KyHieuSd.Lay(k.Ten).Hop, p = KyHieuSd.Dat(k, b[0], b[1]), q = KyHieuSd.Dat(k, b[2], b[3]);
        return RectangleF.FromLTRB((float)Math.Min(p[0], q[0]), (float)Math.Min(p[1], q[1]), (float)Math.Max(p[0], q[0]), (float)Math.Max(p[1], q[1]));
    }

    // có ống (layer ONG) dừng đúng tại p (dau) hoặc đi qua p
    static bool ChamOng(HinhPhang h, double[] p, bool dau)
    {
        foreach (NetPhang n in h.Net)
        {
            if (n.Lop != "PCCC_TT_SD_BOM_ONG" || n.To) continue;
            for (int i = 0; i + 1 < n.Dinh.Count; i++)
            {
                double[] a = n.Dinh[i], b = n.Dinh[i + 1]; double ap = Dai(a, p), bp = Dai(b, p);
                if (dau ? ap < 1e-6 || bp < 1e-6 : ap + bp - Dai(a, b) < 1e-6) return true;
            }
        }
        return false;
    }
    static double Dai(double[] a, double[] b) { return Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1])); }

    // hộp chữ: chiều cao chữ CAD = chữ hoa ≈ 0,716 cỡ chữ Arial; V = giữa chữ hoa
    static RectangleF Hop(ChuPhang c)
    {
        using (GraphicsPath p = new GraphicsPath())
        using (FontFamily f = new FontFamily("Arial"))
        {
            p.AddString(c.Chu, f, 0, (float)(c.Cao / 0.716), new PointF(0, 0), StringFormat.GenericTypographic);
            float w = p.GetBounds().Width, cao = (float)c.Cao;
            if (c.Goc != 0) return new RectangleF((float)c.U - cao / 2, (float)c.V - w / 2, cao, w);
            return new RectangleF((float)c.U - (c.Can + 1) * w / 2, (float)c.V - cao / 2, w, cao);
        }
    }

    // đoạn thẳng có đi qua hộp (cắt Liang–Barsky)
    static bool Cat(RectangleF r, double x1, double y1, double x2, double y2)
    {
        double t0 = 0, t1 = 1, dx = x2 - x1, dy = y2 - y1;
        double[] p = { -dx, dx, -dy, dy }, q = { x1 - r.Left, r.Right - x1, y1 - r.Top, r.Bottom - y1 };
        for (int i = 0; i < 4; i++)
        {
            if (p[i] == 0) { if (q[i] < 0) return false; continue; }
            double t = q[i] / p[i];
            if (p[i] < 0) t0 = Math.Max(t0, t); else t1 = Math.Min(t1, t);
        }
        return t0 < t1;
    }

    static KetQuaMang Kq(double qBom, double pbM, double be) { KetQuaMang q = new KetQuaMang(); q.Qbom = q.QNguon = qBom; q.PB_m = pbM; q.WBe = be; q.QVT = 5; return q; }

    // nguồn 0 – 1 (DN dn1), nguồn thêm 2 nối ảo vào 0, 2 – 3 (DN dn2), nguồn họng 4 – 5 (DN dnHong); 0 = không có
    static MangOng Mang(int dn1, int dn2, int dnHong)
    {
        MangOng m = new MangOng();
        if (dn1 > 0) { m.NutNguon = 0; Doan(m, 0, 1, dn1, ""); }
        if (dn2 > 0) { Doan(m, 2, 0, 300, MangOng.KHOA_NGUON_AO); Doan(m, 2, 3, dn2, ""); }
        if (dnHong > 0) { m.NutNguonHong.Add(4); Doan(m, 4, 5, dnHong, ""); }
        return m;
    }
    static void Doan(MangOng m, int a, int b, int dn, string khoa) { DoanMang d = new DoanMang(); d.Id = m.Doan.Count; d.Tu = a; d.Toi = b; d.Dn = dn; d.Khoa = khoa; m.Doan.Add(d); }
    static void VeBom(DauVaoMang dv, int dn, bool caQ, bool hut) { DoanVeBom v = new DoanVeBom(); v.Dn = dn; v.CaQ = caQ; v.Hut = hut; dv.VeBom.Add(v); }
    static double V(int dn, double q) { string cb; double d = Bang7336.OngTheoDn("khi_nuoc", dn, out cb).DTrong(); return 4000 * q / (Math.PI * d * d); }
    static int Dem(HinhPhang h, string chu) { return h.Chu.FindAll(delegate(ChuPhang c) { return c.Chu == chu; }).Count; }
    static bool Co(HinhPhang h, string chu) { return Dem(h, chu) > 0; }
    static string Ra(SoLieuBom s) { string t = ""; foreach (RaBom r in s.Ra) t += r.Ten + " DN" + r.Dn + "; "; return t; }
}
