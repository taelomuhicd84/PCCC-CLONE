// Thu10_HinhBom.cs — sơ đồ nguyên lý cụm bơm (HinhBom.cs, thuần): DN lấy từ bảng Về bơm / tự chọn theo vận tốc, số tuyến ra theo nguồn và họng,
// đủ ký hiệu, chữ không đè nét ống, không đè chữ khác, không tràn vào bảng ký hiệu. Đặt biến HINHBOM_PNG = đường dẫn ⇒ ghi thêm ảnh để xem bằng mắt.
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
        k.Dung("HB bảng Về bơm rỗng: DN tự chọn có dấu *", Co(HinhBom.Tao(s), "DN" + s.DnHut + "*") && Co(HinhBom.Tao(s), "DN125*") && Co(HinhBom.Tao(s), "DN125"));
        k.Dung("HB lưu lượng quá lớn: không bịa DN", SoLieuBom.DnNho(1e6, 2.8, dv) == 0);
        Hinh(k, "một trục", s, 1, 0);

        // hai nguồn + họng riêng + ngoài nhà + bảng Về bơm
        dv.Hong = new HongTl(); dv.Hong.Rieng = true; dv.QNgoai = 15; dv.SoTruc = 2;
        VeBom(dv, 200, false, true); VeBom(dv, 150, true, false); VeBom(dv, 125, true, false); VeBom(dv, 100, false, false);
        s = SoLieuBom.Tu(Mang(125, 100, 65), kq, dv);
        k.Dung("HB hút, góp, đẩy theo bảng Về bơm (ống nửa Q không tính)", s.DnHut == 200 && s.DnGop == 150 && s.DnDay == 125 && !s.HutTuChon && !s.DayTuChon, s.DnHut + " " + s.DnGop + " " + s.DnDay);
        k.Dung("HB hai nguồn + họng riêng + ngoài nhà = 4 tuyến, đúng DN", s.Ra.Count == 4 && s.Ra[0].Dn == 125 && s.Ra[1].Dn == 100 && s.Ra[2].Dn == 65 && !s.Ra[2].BaoDong && s.Ra[3].TuChon && s.Ra[3].Dn == 100, Ra(s));
        HinhBom h = Hinh(k, "hai trục + họng riêng + ngoài nhà", s, 2, 2);
        k.Dung("HB thể tích bể", Co(h, "BỂ NƯỚC CHỮA CHÁY 291 m³"));
        Anh(h, Environment.GetEnvironmentVariable("HINHBOM_PNG"));

        // hai trục, ống về bơm mỗi trục to hơn ống sát nguồn: ống ra trục, ống đẩy, ống góp không nhỏ hơn ống đã khai; tuyến họng riêng không theo ống đó
        DauVaoMang hai = new DauVaoMang(); hai.SoTruc = 2; hai.Hong = new HongTl(); hai.Hong.Rieng = true; VeBom(hai, 150, false, false);
        s = SoLieuBom.Tu(Mang(125, 0, 65), kq, hai);
        k.Dung("HB hai trục: ống về bơm DN150 ra đủ hai trục, đẩy, góp", s.Ra.Count == 3 && s.Ra[0].Dn == 150 && s.Ra[1].Dn == 150 && !s.Ra[0].TuChon && s.Ra[2].Dn == 65 && s.DnDay == 150 && s.DnGop == 150, Ra(s) + "đẩy DN" + s.DnDay + " góp DN" + s.DnGop);
        VeBom(hai, 200, true, false); s = SoLieuBom.Tu(Mang(125, 0, 65), kq, hai);
        k.Dung("HB hai trục + ống góp DN200: ra trục vẫn DN150", s.Ra[0].Dn == 150 && s.Ra[1].Dn == 150 && s.DnGop == 200 && s.DnDay == 200, Ra(s) + "góp DN" + s.DnGop);

        // họng chung mạch: không có tuyến riêng từ trạm bơm; hai trục khai tay mà mạng một nguồn
        dv.Hong.Rieng = false; dv.QNgoai = 0;
        s = SoLieuBom.Tu(Mang(125, 0, 0), kq, dv);
        k.Dung("HB họng chung mạch: 2 trục cùng DN, tên có họng nước", s.Ra.Count == 2 && s.Ra[1].Dn == 125 && s.Ra[1].Ten.Contains("họng nước"), Ra(s));
        Hinh(k, "họng chung mạch", s, 2, 0);

        // chỉ họng nước
        kq.ChiHong = true;
        s = SoLieuBom.Tu(Mang(0, 0, 65), kq, dv);
        k.Dung("HB chỉ họng nước: một tuyến, không van báo động, DN100 của ống mỗi trục", s.Ra.Count == 1 && s.Ra[0].Dn == 100 && !s.Ra[0].BaoDong, Ra(s));
        Hinh(k, "chỉ họng nước", s, 0, 1);
        // chỉ họng, hai trục: ống về bơm to hơn ống sát nguồn không mất khỏi sơ đồ; tuyến ngoài nhà không theo ống đó
        hai = new DauVaoMang(); hai.SoTruc = 2; hai.Hong = new HongTl(); hai.QNgoai = 15; VeBom(hai, 150, false, false); s = SoLieuBom.Tu(Mang(0, 0, 100), kq, hai);
        k.Dung("HB chỉ họng, hai trục: ra họng, đẩy, góp theo ống về bơm DN150", s.Ra.Count == 2 && s.Ra[0].Dn == 150 && !s.Ra[0].BaoDong && s.Ra[1].Dn == 100 && s.DnDay == 150 && s.DnGop == 150, Ra(s) + "đẩy DN" + s.DnDay + " góp DN" + s.DnGop);

        BangKq b = HinhBom.Bang(s.Bom);
        k.Chu("HB bảng bơm", string.Join("|", b.Cot) + "/" + string.Join("|", b.Hang[0]) + "/" + b.Hang[1][0] + "|" + b.Hang[1][2] + "|" + b.Hang[1][3] + "/" + b.Hang[2][0] + "|" + b.Hang[2][2] + "|" + b.Hang[2][3],
            "KÍ HIỆU|MÔ TẢ|LƯU LƯỢNG (l/s)|CỘT ÁP (mcn)/EP-01|Máy bơm động cơ điện (bơm chính)|65|85/DP-01|65|85/JP-01|2|95");
    }

    static HinhBom Hinh(ThuKiem k, string ca, SoLieuBom s, int baoDong, int vanCong)
    {
        HinhBom h = HinhBom.Tao(s);
        string dem = "";
        foreach (string l in new string[] { "ro", "y_loc", "mem", "mot_chieu", "dong_ho", "bom", "bom_bu", "cong_tac", "binh", "tiep_nuoc", "an_toan", "bao_dong", "van_cong" }) { int n; h.Dem.TryGetValue(l, out n); dem += n + " "; }
        k.Chu("HB " + ca + ": đủ ký hiệu", dem.Trim(), "3 3 6 4 6 2 1 3 1 1 1 " + baoDong + " " + (vanCong + 1));
        List<RectangleF> hop = new List<RectangleF>(); string sai = "";
        foreach (ChuBom c in h.Chu)
        {
            RectangleF r = Hop(c);
            for (int i = 0; i < hop.Count; i++) if (r.IntersectsWith(hop[i])) sai += "'" + c.Chu + "' đè '" + h.Chu[i].Chu + "'; ";
            hop.Add(r);
            foreach (NetBom n in h.Net)
                for (int i = 0; i < n.P.Length - 2 + (n.Kin ? 2 : 0); i += 2)
                    if (Cat(r, n.P[i], n.P[i + 1], n.P[(i + 2) % n.P.Length], n.P[(i + 3) % n.P.Length])) { sai += "'" + c.Chu + "' đè nét " + n.Lop + " (" + n.P[i] + ";" + n.P[i + 1] + "); "; break; }
            if (c.Chu.Length > 1) foreach (CungBom g in h.Cung) if (r.IntersectsWith(new RectangleF((float)(g.X - g.R), (float)(g.Y - g.R), (float)(2 * g.R), (float)(2 * g.R)))) sai += "'" + c.Chu + "' đè cung; ";
        }
        k.Dung("HB " + ca + ": chữ không đè nét, không đè chữ", sai == "", sai);
        return h;
    }

    // hộp chữ: chiều cao chữ CAD = chữ hoa ≈ 0,716 cỡ chữ Arial
    static RectangleF Hop(ChuBom c)
    {
        using (GraphicsPath p = new GraphicsPath())
        using (FontFamily f = new FontFamily("Arial"))
        {
            p.AddString(c.Chu, f, 0, (float)(c.Cao / 0.716), new PointF(0, 0), StringFormat.GenericTypographic);
            float w = p.GetBounds().Width, cao = (float)c.Cao;
            if (c.Goc == 90) return new RectangleF((float)c.X - cao / 2, (float)c.Y - w / 2, cao, w);
            return c.Giua ? new RectangleF((float)c.X - w / 2, (float)c.Y - cao / 2, w, cao) : new RectangleF((float)c.X, (float)c.Y, w, cao);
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

    static void Anh(HinhBom h, string f)
    {
        if (string.IsNullOrEmpty(f)) return;
        using (Bitmap b = new Bitmap(2000, 850))
        using (Graphics g = Graphics.FromImage(b))
        {
            g.Clear(Color.White); g.SmoothingMode = SmoothingMode.AntiAlias; g.ScaleTransform(4, -4); g.TranslateTransform(37, -(float)h.YTren - 2);
            Color[] mau = { Color.Black, Color.Red, Color.Orange, Color.Green, Color.DeepSkyBlue, Color.Blue, Color.Magenta, Color.Black };
            foreach (NetBom n in h.Net)
            {
                PointF[] p = new PointF[n.P.Length / 2]; for (int i = 0; i < p.Length; i++) p[i] = new PointF((float)n.P[2 * i], (float)n.P[2 * i + 1]);
                short m = HinhBom.MauLop[n.Lop]; using (Pen but = new Pen(m < 8 ? mau[m] : m == 30 ? Color.Orange : Color.Olive, 0.25f)) using (Brush co = new SolidBrush(but.Color))
                { if (n.To) g.FillPolygon(co, p); else if (n.Kin) g.DrawPolygon(but, p); else g.DrawLines(but, p); }
            }
            using (Pen but = new Pen(Color.Green, 0.25f)) foreach (CungBom c in h.Cung) g.DrawArc(but, (float)(c.X - c.R), (float)(c.Y - c.R), (float)(2 * c.R), (float)(2 * c.R), (float)c.Tu, (float)(c.Den - c.Tu));
            foreach (ChuBom c in h.Chu)
            {
                RectangleF r = Hop(c); GraphicsState t = g.Save();
                if (c.Goc == 90) { g.TranslateTransform(r.Right, r.Top); g.RotateTransform(90); } else g.TranslateTransform(r.Left, r.Top);
                g.ScaleTransform(1, -1);
                using (Font fo = new Font("Arial", (float)(c.Cao / 0.716), GraphicsUnit.World)) g.DrawString(c.Chu, fo, Brushes.Black, 0, -(float)(c.Cao / 0.716 * 0.905), StringFormat.GenericTypographic);
                g.Restore(t);
            }
            b.Save(f);
        }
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
    static bool Co(HinhBom h, string chu) { return h.Chu.Exists(delegate(ChuBom c) { return c.Chu == chu; }); }
    static string Ra(SoLieuBom s) { string t = ""; foreach (RaBom r in s.Ra) t += r.Ten + " DN" + r.Dn + "; "; return t; }
}
