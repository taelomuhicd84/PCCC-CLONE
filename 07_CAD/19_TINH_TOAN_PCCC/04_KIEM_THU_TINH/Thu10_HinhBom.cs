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

        // 1–5 tuyến ra, mọi cách chia van báo động / van cổng; DN dài, tên dài
        for (int n = 1; n <= 5; n++)
            for (int bd = 0; bd <= n; bd++)
            {
                SoLieuBom t = new SoLieuBom(); t.Bom = s.Bom; t.DnHut = t.DnDay = t.DnGop = t.DnBu = 250; t.HutTuChon = t.DayTuChon = true;
                for (int i = 0; i < n; i++) { RaBom r = new RaBom(); r.Ten = "Ra hệ thống sprinkler + họng nước chữa cháy (trục " + (i + 1) + ")"; r.Dn = 250; r.TuChon = true; r.BaoDong = i < bd; t.Ra.Add(r); }
                Hinh(k, n + " tuyến ra, " + bd + " van báo động", t, bd, n - bd);
            }
    }

    const int BANG = 13; // số ký hiệu của bảng ký hiệu, đứng cuối Khoi

    static HinhPhang Hinh(ThuKiem k, string ca, SoLieuBom s, int baoDong, int vanCong)
    {
        HinhPhang h = HinhBom.Tao(s);
        string dem = "", sai = "";
        List<KhoiPhang> ve = h.Khoi.GetRange(0, h.Khoi.Count - BANG);
        foreach (string l in new string[] { "RO_HUT", "Y_LOC", "KHOP_MEM", "VAN_1_CHIEU", "DONG_HO", "BOM", "BOM_BU", "CONG_TAC_AP", "BINH_TICH_AP", "HONG_TIEP_BOM", "HONG_LAY", "VAN_AN_TOAN", "VAN_PHAO", "TU_BOM", "VAN_KHOA", "VAN_BAO_DONG", "VAN_GIAM_SAT" })
            dem += ve.FindAll(delegate(KhoiPhang q) { return q.Ten == l; }).Count + " ";
        k.Chu("HB " + ca + ": đủ ký hiệu", dem.Trim(), "3 3 6 4 6 2 1 3 1 1 1 0 1 1 7 " + baoDong + " " + (7 + baoDong + vanCong));

        List<RectangleF> kh = h.Khoi.ConvertAll<RectangleF>(HopKhoi);
        for (int i = 0; i < kh.Count; i++) for (int j = 0; j < i; j++) if (kh[i].IntersectsWith(kh[j])) sai += h.Khoi[i].Ten + " đè " + h.Khoi[j].Ten + "; ";
        k.Dung("HB " + ca + ": ký hiệu không đè nhau", sai == "", sai);

        sai = "";
        foreach (KhoiPhang q in ve)
        {
            if (q.Ten == "TU_BOM") continue;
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
            foreach (NetPhang n in h.Net)
            {
                List<double[]> d = KyHieuSd.Duong(n);
                for (int i = 0; i < d.Count - (n.Kin ? 0 : 1); i++)
                    if (Cat(r, d[i][0], d[i][1], d[(i + 1) % d.Count][0], d[(i + 1) % d.Count][1])) { sai += "'" + c.Chu + "' đè nét " + n.Lop + " (" + d[i][0] + ";" + d[i][1] + "); "; break; }
            }
        }
        k.Dung("HB " + ca + ": chữ không đè nét, ký hiệu, chữ", sai == "", sai);
        double[] o = h.Hop(); double tren = double.MinValue, duoi = double.MaxValue;
        foreach (NetPhang n in h.Net) if (n.Kin) foreach (double[] d in n.Dinh) { tren = Math.Max(tren, d[1] + n.Day / 2); duoi = Math.Min(duoi, d[1] - n.Day / 2); }
        k.Dung("HB " + ca + ": mép trên, mép dưới hình là khung bảng (điểm đặt góc trên trái)", o[3] - tren < 1e-9 && duoi - o[1] < 1e-9, o[1] + " " + o[3]);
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
