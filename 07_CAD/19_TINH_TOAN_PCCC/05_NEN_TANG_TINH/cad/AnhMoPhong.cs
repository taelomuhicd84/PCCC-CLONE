// Nền mô phỏng — ảnh PNG bản đồ màu cho thuyết minh: mảng màu, tường, cửa, ranh phòng, đồng mức, thiết bị có nhãn, chú giải. File THUẦN (System.Drawing).
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Linq;

namespace TKPCCC.TinhToan.MoPhong
{
    public static class AnhMoPhong
    {
        const double IN_MM = 180, CHU_MM = 3.2;                         // ảnh in rộng 180 mm trên A4 đứng thì chữ thường cao 3,2 mm (chữ hoa 2,3 mm)

        /// Nền trắng, rộng rong px, cao theo hình, tối đa khoảng caoMax px.
        public static byte[] Png(BanDoMp bd, int rong = 1600, int caoMax = 2200)
        {
            rong = Math.Max(400, rong);
            double[] h = bd.Hop(); const double LE_M = 0.6;
            double w = h[2] - h[0] + 2 * LE_M, c = h[3] - h[1] + 2 * LE_M; float le = rong / 80f, em = (float)(rong * CHU_MM / IN_MM);
            using (Font f = new Font("Arial", em, GraphicsUnit.Pixel)) using (Font fNho = new Font("Arial", em * 0.85f, GraphicsUnit.Pixel)) using (Font fTo = new Font("Arial", em * 1.25f, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                float dau, chan;
                using (Bitmap t = new Bitmap(1, 1)) using (Graphics g = Graphics.FromImage(t))
                {
                    dau = le + (bd.Ten == "" ? 0 : g.MeasureString(bd.Ten, fTo, rong - (int)(2 * le)).Height + le / 2);
                    chan = ChuGiai(g, bd, f, fNho, le, 0, rong, 1, false);
                }
                double tl = Math.Min((rong - 2 * le) / w, Math.Max(200, caoMax - dau - chan - le) / c);
                chan = 0; float day = (float)(dau + c * tl + le);
                using (Bitmap t = new Bitmap(1, 1)) using (Graphics g = Graphics.FromImage(t)) chan = ChuGiai(g, bd, f, fNho, le, 0, rong, tl, false);
                using (Bitmap bmp = new Bitmap(rong, (int)Math.Ceiling(day + chan + le), PixelFormat.Format32bppArgb))
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White); g.TextRenderingHint = TextRenderingHint.AntiAlias;
                    if (bd.Ten != "") g.DrawString(bd.Ten, fTo, Brushes.Black, new RectangleF(le, le, rong - 2 * le, dau));
                    double ox = (rong - w * tl) / 2 - (h[0] - LE_M) * tl, oy = dau + c * tl + (h[1] - LE_M) * tl;
                    Func<double, double, PointF> P = (x, y) => new PointF((float)(ox + x * tl), (float)(oy - y * tl));
                    RectangleF khung = new RectangleF((float)((rong - w * tl) / 2), dau, (float)(w * tl), (float)(c * tl));
                    g.SetClip(khung);
                    string so = VeHinh(g, bd, P, h, LE_M, rong / 1600f, f, fNho);
                    g.ResetClip();
                    ChuGiai(g, bd, f, fNho, le, day, rong, tl, true);
                    if (so == "") return Luu(bmp);
                    float cao = g.MeasureString(so, fNho, rong - (int)(2 * le)).Height + 2;
                    using (Bitmap b2 = new Bitmap(rong, bmp.Height + (int)Math.Ceiling(cao), PixelFormat.Format32bppArgb)) using (Graphics g2 = Graphics.FromImage(b2))
                    {
                        g2.Clear(Color.White); g2.TextRenderingHint = TextRenderingHint.AntiAlias;
                        g2.DrawImage(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                        g2.DrawString(so, fNho, Brushes.Black, new RectangleF(le, bmp.Height - le, rong - 2 * le, cao));
                        return Luu(b2);
                    }
                }
            }
        }

        static byte[] Luu(Bitmap b) { using (MemoryStream ms = new MemoryStream()) { b.Save(ms, ImageFormat.Png); return ms.ToArray(); } }

        /// Tên phòng không lọt trong phòng thì trên hình ghi P1, P2... (phòng bị ký hiệu chiếm hết chỗ: số nằm ngoài, có nét dẫn); trả dòng kê "P1 = tên; P2 = ...", rỗng khi mọi tên đều lọt.
        static string VeHinh(Graphics g, BanDoMp bd, Func<double, double, PointF> P, double[] h, double le, float net, Font f, Font fNho)
        {
            g.SmoothingMode = SmoothingMode.None;                       // khử răng cưa thì giữa hai ô kề nhau hở vệt trắng
            foreach (KqPhongMp k in bd.Kq)
                foreach (OMau o in k.Luoi.MangMau(k.Gia, bd.Thang))
                {
                    PointF a = P(o.X0, o.Y1), b = P(o.X1, o.Y0);
                    int x = (int)Math.Round(a.X), y = (int)Math.Round(a.Y);
                    using (SolidBrush m = new SolidBrush(bd.Thang.Mau[o.Bac])) g.FillRectangle(m, x, y, (int)Math.Round(b.X) - x, (int)Math.Round(b.Y) - y);
                }
            g.SmoothingMode = SmoothingMode.AntiAlias;
            foreach (Vach v in bd.Mb.Vach.Ds.OrderBy(x => x.Loai == LoaiVach.Tuong ? 1 : 0)) // tường đè lên mép ô cửa
            {
                if (!v.Vong.Exists(d => d.Exists(p => p[0] > h[0] - le) && d.Exists(p => p[0] < h[2] + le) && d.Exists(p => p[1] > h[1] - le) && d.Exists(p => p[1] < h[3] + le))) continue;
                Color m = MauVach(v.Loai);
                using (GraphicsPath gp = new GraphicsPath(FillMode.Alternate)) using (SolidBrush b = new SolidBrush(m)) using (Pen but = new Pen(m, (v.Kin ? 1 : 4) * net))
                {
                    foreach (List<double[]> d in v.Vong)
                    {
                        PointF[] ds = d.ConvertAll(p => P(p[0], p[1])).ToArray();
                        if (v.Kin && ds.Length > 2) gp.AddPolygon(ds); else if (ds.Length > 1) { gp.StartFigure(); gp.AddLines(ds); }
                    }
                    if (v.Kin) g.FillPath(b, gp);
                    g.DrawPath(but, gp);
                }
            }
            using (Pen but = new Pen(Color.FromArgb(90, 90, 90), 1.3f * net))
                foreach (KqPhongMp k in bd.Kq)
                    foreach (List<double[]> d in new List<List<double[]>>(k.Luoi.P.Lo) { k.Luoi.P.Bien }) g.DrawPolygon(but, d.ConvertAll(p => P(p[0], p[1])).ToArray());

            List<RectangleF> da = new List<RectangleF>();
            Func<Font, string, Color, PointF, bool> ghi = (c, s, mau, q) => // chữ lòi khỏi hình thì bị xén: coi như không có chỗ
            {
                SizeF k = g.MeasureString(s, c);
                return g.ClipBounds.Contains(new RectangleF(q.X - k.Width / 2 + 2, q.Y - k.Height / 2 + 2, k.Width - 4, k.Height - 4)) && VeGdi.VeChu(g, c, s, mau, q.X, q.Y, true, false, da, Color.White);
            };
            foreach (TbMp t in bd.Tb)
            {
                PointF p = P(t.X, t.Y); float r = f.Size * 0.42f;
                VeKyHieu(g, t.Kieu, t.Mau, p.X, p.Y, r, net);
                da.Add(new RectangleF(p.X - r, p.Y - r, 2 * r, 2 * r));
            }
            foreach (TbMp t in bd.Tb)
            {
                if (t.Nhan == "") continue;
                PointF p = P(t.X, t.Y); float d = f.Size * 1.05f, rong = g.MeasureString(t.Nhan, f).Width / 2 + d / 2;
                foreach (PointF q in new PointF[] { new PointF(p.X, p.Y - d), new PointF(p.X, p.Y + d), new PointF(p.X + rong, p.Y), new PointF(p.X - rong, p.Y) })
                    if (ghi(f, t.Nhan, Toi(t.Mau), q)) break;
            }
            List<string> so = new List<string>();
            foreach (KqPhongMp k in bd.Kq)
            {
                string ten = k.Nhan ?? k.Luoi.P.Ten; PhongMp p = k.Luoi.P;
                if (ten == "") continue;
                float tl = P(1, 0).X - P(0, 0).X, rong = (float)(p.Bien.Max(q => q[0]) - p.Bien.Min(q => q[0])) * tl;
                List<int> cho = Enumerable.Range(0, k.Luoi.Trong.Length).Where(i => k.Luoi.Trong[i]).OrderByDescending(i => Math.Round(k.Luoi.Cach[i], 1)).ThenBy(i => i).ToList();
                cho = cho.Where((i, n) => n % (cho.Count / 200 + 1) == 0).ToList();
                bool xong = false;
                foreach (int lan in new int[] { 0, 1, 2, 3 })           // chữ thường, chữ nhỏ lọt trong phòng; không lọt thì ghi số, phòng quá nhỏ thì số được lòi ra
                {
                    Font c = lan == 0 ? f : fNho; string chu = lan < 2 ? XuongDong(g, c, ten, rong) : "P" + (so.Count + 1); SizeF s = g.MeasureString(chu, c);
                    double a = s.Width / 2 / tl, b = s.Height / 2 / tl;
                    foreach (int i in cho)
                    {
                        double x = k.Luoi.X(i), y = k.Luoi.Y(i); PointF q = P(x, y);
                        if (lan < 3 && !(p.Trong(x - a, y - b) && p.Trong(x + a, y - b) && p.Trong(x - a, y + b) && p.Trong(x + a, y + b))) continue;
                        if (xong = ghi(c, chu, Color.Black, q)) break;
                    }
                    if (!xong) continue;
                    if (lan >= 2) so.Add(chu + " = " + ten.Replace("\n", ", "));
                    break;
                }
                if (xong) continue;
                PointF tam = cho.Count > 0 ? P(k.Luoi.X(cho[0]), k.Luoi.Y(cho[0])) : P(p.Bien.Average(q => q[0]), p.Bien.Average(q => q[1])); string ma = "P" + (so.Count + 1); SizeF cm = g.MeasureString(ma, fNho);
                for (int n = 0; n < 16 * 12 && !xong; n++)              // vòng 16 hướng, xa dần
                {
                    double goc = n % 16 * Math.PI / 8, xa = f.Size * (1.5 + n / 16 * 0.75); PointF q = new PointF(tam.X + (float)(xa * Math.Cos(goc)), tam.Y - (float)(xa * Math.Sin(goc)));
                    if (!ghi(fNho, ma, Color.Black, q)) continue;
                    xong = true; float cat = (float)Math.Min(1, Math.Min(cm.Width / 2 / Math.Max(1e-6, Math.Abs(q.X - tam.X)), cm.Height / 2 / Math.Max(1e-6, Math.Abs(q.Y - tam.Y))));
                    using (Pen dan = new Pen(Color.Black, net)) g.DrawLine(dan, tam.X, tam.Y, q.X + (tam.X - q.X) * cat, q.Y + (tam.Y - q.Y) * cat);
                }
                if (!xong) VeGdi.VeChu(g, fNho, ma, Color.Black, tam.X, tam.Y, true, false, new List<RectangleF>(), Color.White); // hết chỗ: thà đè ký hiệu còn hơn mất tên phòng
                so.Add(ma + " = " + ten.Replace("\n", ", "));
            }
            using (Pen but = new Pen(Color.FromArgb(50, 50, 50), 1.6f * net))
                foreach (KqPhongMp k in bd.Kq)
                    foreach (double m in bd.Thang.Nguong)
                        foreach (List<double[]> d in k.Luoi.DongMuc(k.Gia, m))
                        {
                            PointF[] ds = d.ConvertAll(p => P(p[0], p[1])).ToArray();
                            g.DrawLines(but, ds);
                            float dai = 0; for (int i = 1; i < ds.Length; i++) dai += Math.Abs(ds[i].X - ds[i - 1].X) + Math.Abs(ds[i].Y - ds[i - 1].Y);
                            if (dai < 6 * f.Size) continue;
                            foreach (int i in new int[] { ds.Length / 2, ds.Length / 4, 3 * ds.Length / 4 })
                                if (ghi(fNho, SoVn.VietGon(m, 3), Color.FromArgb(30, 30, 30), ds[i])) break;
                        }
            return string.Join("; ", so);
        }

        static string XuongDong(Graphics g, Font f, string s, float rong)
        {
            string kq = "", dong = "";
            foreach (string t in s.Split(' '))
            {
                if (dong != "" && g.MeasureString(dong + " " + t, f).Width > rong) { kq += dong + "\n"; dong = t; }
                else dong += (dong == "" ? "" : " ") + t;
            }
            return kq + dong;
        }

        internal static Color MauVach(LoaiVach l) { return l == LoaiVach.Cua ? Color.FromArgb(150, 95, 40) : l == LoaiVach.Kinh ? Color.FromArgb(70, 150, 220) : Color.FromArgb(85, 85, 85); }
        static Color Toi(Color c) { return (0.299 * c.R + 0.587 * c.G + 0.114 * c.B) > 140 ? Color.FromArgb(c.R * 6 / 10, c.G * 6 / 10, c.B * 6 / 10) : c; }

        static void VeKyHieu(Graphics g, int kieu, Color mau, float x, float y, float r, float net)
        {
            using (SolidBrush b = new SolidBrush(Color.White)) using (Pen p = new Pen(mau, 3 * net))
            {
                PointF[] tg = { new PointF(x, y - r), new PointF(x + r, y + r * 0.8f), new PointF(x - r, y + r * 0.8f) };
                if (kieu == 1) { g.FillRectangle(b, x - r, y - r, 2 * r, 2 * r); g.DrawRectangle(p, x - r, y - r, 2 * r, 2 * r); }
                else if (kieu == 2) { g.FillPolygon(b, tg); g.DrawPolygon(p, tg); }
                else if (kieu == 3) { g.DrawLine(p, x - r, y - r, x + r, y + r); g.DrawLine(p, x - r, y + r, x + r, y - r); }
                else { g.FillEllipse(b, x - r, y - r, 2 * r, 2 * r); g.DrawEllipse(p, x - r, y - r, 2 * r, 2 * r); }
            }
        }

        /// Chú giải từ y xuống, tự xuống dòng; ve = false chỉ đo. Trả chiều cao.
        static float ChuGiai(Graphics g, BanDoMp bd, Font f, Font fNho, float le, float y, int rong, double tl, bool ve)
        {
            float y0 = y, x = le, cao = f.Size * 1.6f, o = f.Size * 1.1f; float net = rong / 1600f;
            Action<string, Action<float, float>> muc = delegate(string chu, Action<float, float> hinh)
            {
                float r = o * 1.4f + g.MeasureString(chu, f).Width + o;
                if (x > le && x + r > rong - le) { x = le; y += cao; }
                if (ve) { hinh(x, y); g.DrawString(chu, f, Brushes.Black, x + o * 1.4f, y - f.Size * 0.05f); }
                x += r;
            };
            Action<Color, float, float> hop = delegate(Color m, float a, float b) { using (SolidBrush s = new SolidBrush(m)) g.FillRectangle(s, a, b, o * 1.2f, o); g.DrawRectangle(Pens.DimGray, a, b, o * 1.2f, o); };
            for (int i = 0; i < bd.Thang.Mau.Length; i++) { Color m = bd.Thang.Mau[i]; muc(bd.Thang.Ten(i), (a, b) => hop(m, a, b)); }
            x = le; y += cao;
            foreach (KeyValuePair<LoaiVach, string> v in new Dictionary<LoaiVach, string> { { LoaiVach.Tuong, "Tường, cột" }, { LoaiVach.Cua, "Cửa đóng" }, { LoaiVach.Kinh, "Cửa sổ, vách kính" } })
                if (bd.Mb.Vach.Ds.Exists(d => d.Loai == v.Key)) { LoaiVach l = v.Key; muc(v.Value, (a, b) => hop(MauVach(l), a, b)); }
            foreach (IGrouping<string, TbMp> t in bd.Tb.Where(t => t.Ma + t.Ten != "").GroupBy(t => t.Ma + "|" + t.Ten + "|" + t.Kieu + "|" + t.Mau.ToArgb()))
            { TbMp d = t.First(); muc((d.Ten == "" ? d.Ma : d.Ten) + (t.Count() > 1 ? " (" + t.Count() + ")" : ""), (a, b) => VeKyHieu(g, d.Kieu, d.Mau, a + o * 0.6f, b + o * 0.5f, o * 0.42f, net)); }
            // Thước: 1, 2, 5, 10... m, dài không quá một phần tư ảnh
            double thuoc = 1; foreach (double s in new double[] { 2, 5, 10, 20, 50, 100 }) if (s * tl <= rong / 4.0) thuoc = s;
            float dt = (float)(thuoc * tl);
            if (x > le && x + dt + 6 * f.Size > rong - le) { x = le; y += cao; }
            if (ve) using (Pen p = new Pen(Color.Black, 2.5f * net))
            {
                g.DrawLine(p, x, y + o * 0.6f, x + dt, y + o * 0.6f); g.DrawLine(p, x, y + o * 0.2f, x, y + o); g.DrawLine(p, x + dt, y + o * 0.2f, x + dt, y + o);
                g.DrawString(SoVn.VietGon(thuoc, 0) + " m", f, Brushes.Black, x + dt + o * 0.3f, y - f.Size * 0.05f);
            }
            y += cao;
            foreach (string s in bd.GhiChu)
            {
                SizeF k = g.MeasureString(s, fNho, rong - (int)(2 * le));
                if (ve) g.DrawString(s, fNho, Brushes.Black, new RectangleF(le, y, rong - 2 * le, k.Height + 2));
                y += k.Height;
            }
            return y - y0;
        }
    }
}
