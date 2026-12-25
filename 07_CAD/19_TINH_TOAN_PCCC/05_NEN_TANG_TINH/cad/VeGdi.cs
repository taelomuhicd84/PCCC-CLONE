// Khung tính toán PCCC — vẽ MoHinh3D lên Graphics (khung xem 3D) và ra PNG (thuyết minh). File THUẦN (System.Drawing).
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

namespace TKPCCC.TinhToan
{
    public static class VeGdi
    {
        /// Toạ độ màn hình tối đa (px) vẽ được: GDI+ ném OverflowException quanh 1e9 px, nét đứt treo hàng giây từ 1e6 px.
        public const double GIOI_PX = 2e5;

        /// Mọi góc hộp bao mô hình chiếu ra |u|, |v| ≤ gioi (KhungXem3D: kẹp zoom). Mô hình rỗng ⇒ true.
        public static bool TrongGioi(MoHinh3D mh, PhepChieu pc, double gioi)
        {
            if (mh == null || pc == null) return true;
            double[] h = mh.HopBao();
            for (int i = 0; i < 8; i++)
            {
                double u, v;
                pc.Chieu(h[(i & 1) == 0 ? 0 : 3], h[(i & 2) == 0 ? 1 : 4], h[(i & 4) == 0 ? 2 : 5], out u, out v);
                if (!(Math.Abs(u) <= gioi && Math.Abs(v) <= gioi)) return false;   // NaN ⇒ false
            }
            return true;
        }

        static bool Ve0(PointF p) { return Math.Abs(p.X) <= GIOI_PX && Math.Abs(p.Y) <= GIOI_PX; } // NaN ⇒ false
        /// Màu ACI: 1..9 + 30, 40, 140, 210 (đủ cho màu theo DN); khác ⇒ xám. 7 = trắng (Ve tự đổi thành đen trên nền sáng).
        public static Color MauAci(short aci)
        {
            switch (aci)
            {
                case 1: return Color.FromArgb(255, 0, 0);
                case 2: return Color.FromArgb(255, 255, 0);
                case 3: return Color.FromArgb(0, 255, 0);
                case 4: return Color.FromArgb(0, 255, 255);
                case 5: return Color.FromArgb(0, 0, 255);
                case 6: return Color.FromArgb(255, 0, 255);
                case 7: return Color.FromArgb(255, 255, 255);
                case 8: return Color.FromArgb(128, 128, 128);
                case 9: return Color.FromArgb(192, 192, 192);
                case 30: return Color.FromArgb(255, 127, 0);
                case 40: return Color.FromArgb(255, 191, 0);
                case 140: return Color.FromArgb(0, 191, 255);
                case 210: return Color.FromArgb(255, 0, 255);
                default: return Color.FromArgb(160, 160, 160);
            }
        }

        // Màu thật trên nền: 7 theo nền; màu quá sáng trên nền trắng thì tối bớt để đọc được.
        static Color MauNen(short aci, bool nenToi)
        {
            if (aci == 7) return nenToi ? Color.White : Color.Black;
            Color c = MauAci(aci);
            if (!nenToi && (0.299 * c.R + 0.587 * c.G + 0.114 * c.B) > 140)
                c = Color.FromArgb((int)(c.R * 0.7), (int)(c.G * 0.7), (int)(c.B * 0.7));
            return c;
        }

        /// Đặt TiLe, DichU, DichV để hình chiếu nằm gọn trong khung (lề le px). Màn hình: x = u, y = khung.Bottom − v.
        public static void VuaKhung(MoHinh3D mh, PhepChieu pc, Rectangle khung, double le)
        {
            double tl = pc.TiLe, du = pc.DichU, dv = pc.DichV;
            pc.TiLe = 1; pc.DichU = 0; pc.DichV = 0;
            double umin = double.MaxValue, vmin = double.MaxValue, umax = double.MinValue, vmax = double.MinValue;
            foreach (double[] p in DiemMoHinh(mh))
            {
                double u, v;
                pc.Chieu(p[0], p[1], p[2], out u, out v);
                if (u < umin) umin = u; if (u > umax) umax = u; if (v < vmin) vmin = v; if (v > vmax) vmax = v;
            }
            if (umin > umax) { pc.TiLe = tl; pc.DichU = du; pc.DichV = dv; return; } // mô hình rỗng: giữ nguyên
            double w = Math.Max(1, khung.Width - 2 * le), h = Math.Max(1, khung.Height - 2 * le);
            double rw = umax - umin, rh = vmax - vmin;
            double t;
            if (rw < 1e-12 && rh < 1e-12) t = 1;
            else if (rw < 1e-12) t = h / rh;
            else if (rh < 1e-12) t = w / rw;
            else t = Math.Min(w / rw, h / rh);
            pc.TiLe = t;
            pc.DichU = khung.Left + le + (w - rw * t) / 2 - umin * t;
            pc.DichV = le + (h - rh * t) / 2 - vmin * t;
        }

        /// Chọn bằng nhấp (KhungXem3D): số nút (Nhan3 KhungTron) hoặc Ma của Net3 (trung điểm; Ma rỗng bỏ qua) gần (px, py) nhất trong banKinh px;
        /// bằng nhau ưu tiên nút. Màn hình y = day − v. Không có ⇒ null.
        public static string TimGan(MoHinh3D mh, PhepChieu pc, int day, double px, double py, double banKinh)
        {
            if (mh == null || pc == null) return null;
            string tot = null;
            double dTot = banKinh * banKinh + 1e-9;
            foreach (Nhan3 t in mh.Nhan)
            {
                if (!t.KhungTron || string.IsNullOrEmpty(t.Chu)) continue;
                double d = KhoangCach2(pc, t.X, t.Y, t.Z, px, py, day);
                if (d <= dTot) { dTot = d; tot = t.Chu; }
            }
            foreach (Net3 n in mh.Net)
            {
                if (string.IsNullOrEmpty(n.Ma)) continue;
                double d = KhoangCach2(pc, (n.X1 + n.X2) / 2, (n.Y1 + n.Y2) / 2, (n.Z1 + n.Z2) / 2, px, py, day);
                if (d < dTot) { dTot = d; tot = n.Ma; }
            }
            return tot;
        }

        static double KhoangCach2(PhepChieu pc, double x, double y, double z, double px, double py, int day)
        {
            double u, v;
            pc.Chieu(x, y, z, out u, out v);
            double dx = u - px, dy = (day - v) - py;
            return dx * dx + dy * dy;
        }

        static IEnumerable<double[]> DiemMoHinh(MoHinh3D mh)
        {
            foreach (Net3 n in mh.Net) { yield return new double[] { n.X1, n.Y1, n.Z1 }; yield return new double[] { n.X2, n.Y2, n.Z2 }; }
            foreach (KyHieu3 k in mh.KyHieu) yield return new double[] { k.X, k.Y, k.Z };
            foreach (Nhan3 t in mh.Nhan) yield return new double[] { t.X, t.Y, t.Z };
            foreach (VungDaGiac3 g in mh.Vung)
                foreach (double[] d in g.Dinh)
                    if (d != null && d.Length >= 3) yield return d;
        }

        /// Vẽ: nền, vùng (nét đứt), ống theo độ sâu giảm dần (họa sĩ; Dam ⇒ bút 2,5 px), ký hiệu cỡ 8 px, nhãn. Nhãn đè nhãn đã vẽ thì bỏ (phóng to là hiện); vẽ trước = giữ: chữ thường, số nút theo thứ tự danh sách, chữ DN.
        public static void Ve(Graphics g, MoHinh3D mh, PhepChieu pc, Rectangle khung, bool nenToi, Font chu)
        {
            if (g == null || mh == null || pc == null) return;
            Color mauNen = nenToi ? Color.FromArgb(32, 33, 36) : Color.White;
            using (SolidBrush nen = new SolidBrush(mauNen)) g.FillRectangle(nen, khung);
            Font f = chu ?? SystemFonts.DefaultFont;
            int day = khung.Bottom;
            List<RectangleF> da = new List<RectangleF>();

            foreach (VungDaGiac3 vg in mh.Vung)
            {
                if (vg.Dinh.Count < 2) continue;
                List<PointF> ds = new List<PointF>();
                bool ok = true;
                foreach (double[] d in vg.Dinh) if (d != null && d.Length >= 3) { PointF q = Diem(pc, d[0], d[1], d[2], day); ok &= Ve0(q); ds.Add(q); }
                if (ds.Count < 2 || !ok) continue;
                using (Pen p = new Pen(MauNen(vg.Mau, nenToi), 1.5f))
                {
                    p.DashStyle = DashStyle.Dash;
                    g.DrawPolygon(p, ds.ToArray());
                }
                if (!string.IsNullOrEmpty(vg.Nhan)) VeChu(g, f, vg.Nhan, MauNen(vg.Mau, nenToi), ds[0].X, ds[0].Y - f.Height, false, false, da, mauNen);
            }

            List<Net3> net = new List<Net3>(mh.Net);
            List<double> sau = new List<double>(net.Count);
            foreach (Net3 n in net) sau.Add(pc.DoSau((n.X1 + n.X2) / 2, (n.Y1 + n.Y2) / 2, (n.Z1 + n.Z2) / 2));
            int[] thuTu = new int[net.Count];
            for (int i = 0; i < thuTu.Length; i++) thuTu[i] = i;
            Array.Sort(thuTu, delegate(int a, int b) { return sau[b].CompareTo(sau[a]); }); // xa vẽ trước
            foreach (int i in thuTu)
            {
                Net3 n = net[i];
                PointF a = Diem(pc, n.X1, n.Y1, n.Z1, day), b = Diem(pc, n.X2, n.Y2, n.Z2, day);
                if (!Ve0(a) || !Ve0(b)) continue;
                using (Pen p = new Pen(MauNen(n.Mau, nenToi), n.Dam ? 2.5f : 1f)) g.DrawLine(p, a, b);
            }
            foreach (KyHieu3 k in mh.KyHieu)
            {
                double u, v;
                pc.Chieu(k.X, k.Y, k.Z, out u, out v);
                if (!Ve0(new PointF((float)u, (float)(day - v)))) continue;
                using (Pen p = new Pen(MauNen(k.Mau, nenToi), k.Dam ? 2f : 1f))
                    foreach (double[] l in MoHinh3D.NetKyHieu(k.Loai, u, v, 8))
                        g.DrawLine(p, (float)l[0], (float)(day - l[1]), (float)l[2], (float)(day - l[3]));
            }
            foreach (bool tron in new bool[] { false, true })
                foreach (Nhan3 t in mh.Nhan)
                {
                    if (t.KhungTron != tron || string.IsNullOrEmpty(t.Chu)) continue;
                    PointF a = Diem(pc, t.X, t.Y, t.Z, day);
                    // nhãn chữ thường (đầu chủ đạo, NGUỒN…) lên một dòng trên điểm neo: không đè vòng số nút cùng điểm
                    VeChu(g, f, t.Chu, MauNen(t.Mau, nenToi), a.X, tron ? a.Y : a.Y - f.Height, tron, tron, da, mauNen);
                }
            foreach (Net3 n in net)
            {
                if (string.IsNullOrEmpty(n.Nhan)) continue;
                PointF a = Diem(pc, n.X1, n.Y1, n.Z1, day), b = Diem(pc, n.X2, n.Y2, n.Z2, day);
                VeChu(g, f, n.Nhan, MauNen(n.Mau, nenToi), (a.X + b.X) / 2, (a.Y + b.Y) / 2 - f.Height * 0.6f, true, false, da, mauNen);
            }
        }

        static PointF Diem(PhepChieu pc, double x, double y, double z, int day)
        {
            double u, v;
            pc.Chieu(x, y, z, out u, out v);
            return new PointF((float)u, (float)(day - v));
        }

        // giua: căn giữa tại (x, y); tron: vòng tròn quanh chữ. da: khung các nhãn đã vẽ. Đè nhãn đã vẽ thì bỏ, trả false.
        internal static bool VeChu(Graphics g, Font f, string chu, Color mau, float x, float y, bool giua, bool tron, List<RectangleF> da, Color nen)
        {
            if (!Ve0(new PointF(x, y))) return false;
            SizeF c = g.MeasureString(chu, f);
            float x0 = giua ? x - c.Width / 2 : x + 3, y0 = y - c.Height / 2;
            RectangleF o = new RectangleF(x0 + 2, y0 + 2, Math.Max(1, c.Width - 4), Math.Max(1, c.Height - 4)); // chừa 2 px: MeasureString đo dư lề
            foreach (RectangleF r0 in da) if (r0.IntersectsWith(o)) return false;
            da.Add(o);
            float r = Math.Max(c.Width, c.Height) / 2 + 1;
            using (SolidBrush b = new SolidBrush(Color.FromArgb(200, nen))) { if (tron) g.FillEllipse(b, x - r, y - r, 2 * r, 2 * r); else g.FillRectangle(b, o); } // chữ nổi trên nét ống
            using (SolidBrush b = new SolidBrush(mau)) g.DrawString(chu, f, b, x0, y0);
            if (tron) using (Pen p = new Pen(mau, 1f)) g.DrawEllipse(p, x - r, y - r, 2 * r, 2 * r);
            return true;
        }

        /// PNG nền trắng của hình phẳng: rộng rong px, cao theo đúng tỉ lệ hình (không chừa khoảng trống), tối đa caoMax px.
        public static byte[] Png(HinhPhang h, int rong, int caoMax)
        {
            const double LE = 15;
            double[] b = h.Hop();
            double w = Math.Max(1e-6, b[2] - b[0]), c = Math.Max(1e-6, b[3] - b[1]), tl = Math.Min((rong - 2 * LE) / w, (caoMax - 2 * LE) / c);
            using (Bitmap bmp = new Bitmap((int)Math.Ceiling(w * tl + 2 * LE), (int)Math.Ceiling(c * tl + 2 * LE), PixelFormat.Format32bppArgb))
            using (Graphics g = Graphics.FromImage(bmp))
            using (StringFormat sf = new StringFormat(StringFormat.GenericTypographic))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = TextRenderingHint.AntiAlias;
                Func<double, double, PointF> P = delegate(double u, double v) { return new PointF((float)(LE + (u - b[0]) * tl), (float)(LE + (b[3] - v) * tl)); };
                Action<NetPhang, short, double, bool, Func<double, double, PointF>> net = delegate(NetPhang n, short mau, double day, bool dut, Func<double, double, PointF> doi)
                {
                    PointF[] ds = KyHieuSd.Duong(n).ConvertAll<PointF>(delegate(double[] p) { return doi(p[0], p[1]); }).ToArray();
                    if (ds.Length < 2) return;
                    if (n.To) { using (SolidBrush b0 = new SolidBrush(MauNen(mau, false))) g.FillPolygon(b0, ds); return; }
                    using (Pen but = new Pen(MauNen(mau, false), (float)day))
                    {
                        but.LineJoin = LineJoin.Round;
                        if (dut) but.DashStyle = DashStyle.Dash;
                        if (n.Kin) g.DrawPolygon(but, ds); else g.DrawLines(but, ds);
                    }
                };
                Action<ChuPhang, short, PointF, double, double> chu = delegate(ChuPhang t, short mau, PointF p, double goc, double cao)
                {
                    float em = (float)(cao * tl / 0.716); // chữ hoa Arial cao 0,716 em
                    if (em < 1) return;
                    using (Font f = new Font("Arial", em, GraphicsUnit.Pixel))
                    using (SolidBrush but = new SolidBrush(MauNen(mau, false)))
                    {
                        float r = g.MeasureString(t.Chu, f, p, sf).Width;
                        g.TranslateTransform(p.X, p.Y); g.RotateTransform((float)(-goc * 180 / Math.PI));
                        g.DrawString(t.Chu, f, but, -(t.Can + 1) * r / 2, -0.547f * em, sf);
                        g.ResetTransform();
                    }
                };
                foreach (NetPhang n in h.Net) { LopPhang l = h.Lop[n.Lop]; net(n, l.Mau, n.Day > 0 ? Math.Max(1, n.Day * tl) : l.Net >= 30 ? 2.6 : 1.1, l.Dut, P); }
                foreach (KhoiPhang k in h.Khoi)
                {
                    KhoiSd b1 = KyHieuSd.Lay(k.Ten); short mau = h.Lop[k.Lop].Mau; double inMm = tl * k.TiLe, netMm = h.Lop[k.Lop].Net / 100.0; // điểm ảnh trên một mm giấy in
                    Func<double, double, PointF> doi = delegate(double x, double y) { double[] p = KyHieuSd.Dat(k, x, y); return P(p[0], p[1]); };
                    foreach (NetPhang n in b1.Net) net(n, mau, Math.Max(1.1, (n.Day > 0 ? n.Day : netMm) * inMm), false, doi);
                    foreach (ChuPhang t in b1.Chu) chu(t, mau, doi(t.U, t.V), k.Goc, t.Cao * k.TiLe);
                }
                foreach (ChuPhang t in h.Chu) chu(t, h.Lop[t.Lop].Mau, P(t.U, t.V), t.Goc, t.Cao);
                using (MemoryStream ms = new MemoryStream()) { bmp.Save(ms, ImageFormat.Png); return ms.ToArray(); }
            }
        }

        /// PNG nền trắng: VuaKhung (lề 20 px) rồi Ve. Đổi TiLe / Dich của pc.
        public static byte[] Png(MoHinh3D mh, PhepChieu pc, int rong, int cao)
        {
            rong = Math.Max(16, rong); cao = Math.Max(16, cao);
            if (mh == null) mh = new MoHinh3D();
            if (pc == null) pc = PhepChieu.TrucDoXien(45, 0.5);
            using (Bitmap bmp = new Bitmap(rong, cao, PixelFormat.Format32bppArgb))
            using (Graphics g = Graphics.FromImage(bmp))
            using (Font f = new Font("Arial", 9f))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                Rectangle k = new Rectangle(0, 0, rong, cao);
                VuaKhung(mh, pc, k, 20);
                Ve(g, mh, pc, k, false, f);
                using (MemoryStream ms = new MemoryStream())
                {
                    bmp.Save(ms, ImageFormat.Png);
                    return ms.ToArray();
                }
            }
        }
    }
}
