// Khung xem 3D (GDI+) của mô hình MoHinh3D: xoay / zoom / pan, chọn nút / đoạn theo nhãn (KE_HOACH_THUY_LUC.md mục 5.5). Chỉ chiếu + vẽ, không tính lại mô hình.
// Chuột trái kéo: xoay (ψ += dx·0,6°, θ kẹp −89…89,5°); phải / giữa kéo: dời; cuộn: ×1,15 giữ điểm dưới con trỏ; nhấp đúp: vừa khung; nhấp trái không kéo: chọn. C# 5.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace TKPCCC.TinhToan
{
    public class KhungXem3D : Panel
    {
        const double LE_VUA = 0.08;       // vừa khung chiếm 84 % ⇒ lề 8 % mỗi bên
        const int NGUONG_KEO = 3;         // px: dịch dưới ngưỡng = nhấp (chọn)
        const int BAN_KINH_CHON = 6;      // px
        const int NET_NHIEU = 20000;      // mô hình lớn: bỏ nhãn khi đang kéo

        MoHinh3D mh;
        PhepChieu pc = PhepChieu.Xoay(-45, 30);
        double psi = -45, theta = 30;
        bool xoay = true;                 // false = đang ở trục đo xiên (không xoay được tới khi kéo chuột trái)
        bool daVua;
        Point chuotXuong, chuotTruoc;
        MouseButtons nutXuong = MouseButtons.None;
        bool daKeo;
        string sang;                      // nhãn đang tô nổi

        public event Action<string> ChonNhan;

        public KhungXem3D()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
            TabStop = true;
        }

        /// Nạp mô hình: giữ góc nhìn; lần đầu (hoặc mô hình trước rỗng) thì vừa khung.
        public void Nap(MoHinh3D moHinh)
        {
            bool rongTruoc = mh == null || (mh.Net.Count == 0 && mh.KyHieu.Count == 0);
            mh = moHinh;
            if (!daVua || rongTruoc) VuaKhung();
            Invalidate();
        }

        /// Đặt nhanh trục đo xiên (giống sơ đồ CAD), rồi vừa khung.
        public void TrucDoXien(double gocDo, double heSoY)
        {
            pc = PhepChieu.TrucDoXien(gocDo, heSoY);
            xoay = false;
            VuaKhung();
        }

        /// Nhìn từ trên (θ = 89,5° — tránh suy biến), giữ ψ = 0 cho trục X nằm ngang.
        public void TuTren()
        {
            psi = 0; theta = 89.5; xoay = true;
            pc = PhepChieu.Xoay(psi, theta);
            VuaKhung();
        }

        public void VuaKhung()
        {
            if (mh == null) { Invalidate(); return; }
            Rectangle k = ClientRectangle;
            if (k.Width < 4 || k.Height < 4) return; // chưa có kích thước: lần OnResize đầu sẽ vừa khung
            VeGdi.VuaKhung(mh, pc, k, Math.Min(k.Width, k.Height) * LE_VUA);
            daVua = true;
            Invalidate();
        }

        /// Nhãn nút (Nhan3 KhungTron) hoặc trung điểm Net3 có Nhan gần p nhất trong 6 px; không ⇒ null.
        public string TimGan(Point p)
        {
            if (mh == null) return null;
            int day = ClientRectangle.Bottom;
            string tot = null;
            double dTot = BAN_KINH_CHON * BAN_KINH_CHON + 1e-9;
            foreach (Nhan3 t in mh.Nhan)
            {
                if (!t.KhungTron || string.IsNullOrEmpty(t.Chu)) continue;
                double d = KhoangCach2(t.X, t.Y, t.Z, p, day);
                if (d <= dTot) { dTot = d; tot = t.Chu; }
            }
            foreach (Net3 n in mh.Net)
            {
                if (string.IsNullOrEmpty(n.Nhan)) continue;
                double d = KhoangCach2((n.X1 + n.X2) / 2, (n.Y1 + n.Y2) / 2, (n.Z1 + n.Z2) / 2, p, day);
                if (d < dTot) { dTot = d; tot = n.Nhan; }
            }
            return tot;
        }

        double KhoangCach2(double x, double y, double z, Point p, int day)
        {
            double u, v;
            pc.Chieu(x, y, z, out u, out v);
            double dx = u - p.X, dy = (day - v) - p.Y;
            return dx * dx + dy * dy;
        }

        /// Tô nổi nút / đoạn có nhãn đó (vòng tròn đỏ); null ⇒ bỏ tô.
        public void ToSang(string nhan)
        {
            sang = string.IsNullOrEmpty(nhan) ? null : nhan;
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (!daVua && mh != null) VuaKhung();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            bool toi = GiaoDien.ChuDe == "toi";
            if (mh == null || (mh.Net.Count == 0 && mh.KyHieu.Count == 0))
            {
                g.Clear(toi ? Color.FromArgb(32, 33, 36) : Color.White);
                TextRenderer.DrawText(g, "Chưa có mô hình: bấm Quét bản vẽ (rồi Tính để có số nút / đoạn).", GiaoDien.Chu, ClientRectangle,
                    toi ? Color.Gainsboro : Color.DimGray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                return;
            }
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            MoHinh3D ve = mh;
            if (daKeo && mh.Net.Count > NET_NHIEU) ve = BoNhan(mh);
            try
            {
                VeGdi.Ve(g, ve, pc, ClientRectangle, toi, GiaoDien.Nho);
                if (sang != null) VeSang(g);
            }
            catch (Exception ex) // lỗi GDI+ trong OnPaint: báo một dòng thay hình, không để Panel chết (dấu X đỏ)
            {
                g.Clear(toi ? Color.FromArgb(32, 33, 36) : Color.White);
                TextRenderer.DrawText(g, "Không vẽ được hình (" + ex.Message + "): nhấp đúp để vừa khung.", GiaoDien.Chu, ClientRectangle,
                    toi ? Color.Gainsboro : Color.DimGray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            }
            string goc = xoay ? "ψ = " + SoVn.VietGon(psi, 1) + "°, θ = " + SoVn.VietGon(theta, 1) + "°" : "trục đo xiên";
            TextRenderer.DrawText(g, goc + "  ·  trái kéo: xoay · phải/giữa kéo: dời · cuộn: zoom · nhấp đúp: vừa khung · nhấp: chọn", GiaoDien.Nho,
                new Point(4, 4), toi ? Color.Silver : Color.DimGray);
        }

        static MoHinh3D BoNhan(MoHinh3D m)
        {
            MoHinh3D x = new MoHinh3D();
            x.Net = m.Net; x.KyHieu = m.KyHieu; x.Vung = m.Vung; // Nhan rỗng: nhẹ khi đang kéo
            return x;
        }

        void VeSang(Graphics g)
        {
            int day = ClientRectangle.Bottom;
            using (Pen p = new Pen(Color.Red, 2f))
            {
                foreach (Nhan3 t in mh.Nhan)
                    if (t.KhungTron && t.Chu == sang) VongDo(g, p, t.X, t.Y, t.Z, day, 12);
                foreach (Net3 n in mh.Net)
                {
                    if (n.Nhan != sang) continue;
                    double u1, v1, u2, v2;
                    pc.Chieu(n.X1, n.Y1, n.Z1, out u1, out v1);
                    pc.Chieu(n.X2, n.Y2, n.Z2, out u2, out v2);
                    using (Pen q = new Pen(Color.FromArgb(160, Color.Red), 5f)) g.DrawLine(q, (float)u1, (float)(day - v1), (float)u2, (float)(day - v2));
                    VongDo(g, p, (n.X1 + n.X2) / 2, (n.Y1 + n.Y2) / 2, (n.Z1 + n.Z2) / 2, day, 10);
                }
            }
        }

        void VongDo(Graphics g, Pen p, double x, double y, double z, int day, float r)
        {
            double u, v;
            pc.Chieu(x, y, z, out u, out v);
            g.DrawEllipse(p, (float)u - r, (float)(day - v) - r, 2 * r, 2 * r);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            nutXuong = e.Button;
            chuotXuong = chuotTruoc = e.Location;
            daKeo = false;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (nutXuong == MouseButtons.None) return;
            int dx = e.X - chuotTruoc.X, dy = e.Y - chuotTruoc.Y;
            if (!daKeo && Math.Abs(e.X - chuotXuong.X) < NGUONG_KEO && Math.Abs(e.Y - chuotXuong.Y) < NGUONG_KEO) return;
            daKeo = true;
            chuotTruoc = e.Location;
            if (nutXuong == MouseButtons.Left) Xoay(dx, dy);
            else { pc.DichU += dx; pc.DichV -= dy; } // màn hình y = đáy − v
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            bool nhap = nutXuong == MouseButtons.Left && !daKeo;
            nutXuong = MouseButtons.None;
            if (daKeo) { daKeo = false; Invalidate(); return; }
            if (!nhap) return;
            string nhan = TimGan(e.Location);
            if (nhan == null) return;
            ToSang(nhan);
            Action<string> h = ChonNhan;
            if (h != null) GiaoDien.An(delegate { h(nhan); });
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            VuaKhung();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (mh == null || e.Delta == 0) return;
            double k = Math.Pow(1.15, e.Delta / 120.0);
            double v0 = ClientRectangle.Bottom - e.Y; // điểm dưới con trỏ (hệ u, v) đứng yên
            double du = pc.DichU, dv = pc.DichV, tl = pc.TiLe;
            pc.DichU = e.X - (e.X - pc.DichU) * k;
            pc.DichV = v0 - (v0 - pc.DichV) * k;
            pc.TiLe *= k;
            // kẹp zoom: hộp bao mô hình chiếu quá GIOI_PX / 2 thì giữ mức cũ (GDI+ tràn / treo khi toạ độ quá lớn)
            if (k > 1 && !VeGdi.TrongGioi(mh, pc, VeGdi.GIOI_PX / 2)) { pc.DichU = du; pc.DichV = dv; pc.TiLe = tl; return; }
            Invalidate();
        }

        // Xoay quanh tâm khung: giữ TiLe, đặt lại Dich sao cho điểm mô hình đang ở tâm khung vẫn ở tâm.
        void Xoay(int dx, int dy)
        {
            if (!xoay) { psi = -45; theta = 30; xoay = true; }
            double[] tam = DiemTam();
            psi += dx * 0.6;
            if (psi > 180) psi -= 360; else if (psi < -180) psi += 360;
            theta = Math.Max(-89, Math.Min(89.5, theta + dy * 0.5));
            PhepChieu moi = PhepChieu.Xoay(psi, theta);
            moi.TiLe = pc.TiLe;
            double cu = ClientRectangle.Width / 2.0, cv = ClientRectangle.Height / 2.0;
            double u, v;
            moi.Chieu(tam[0], tam[1], tam[2], out u, out v);
            moi.DichU = cu - u;
            moi.DichV = cv - v;
            pc = moi;
        }

        // Điểm 3D đang hiện ở tâm khung: tâm hộp bao mô hình, dời theo pan hiện tại trong mặt phẳng màn hình (độ sâu giữ ở tâm hộp).
        double[] DiemTam()
        {
            double[] hop = mh == null ? null : mh.HopBao();
            if (hop == null || hop.Length < 6) return new double[] { 0, 0, 0 };
            double x = (hop[0] + hop[3]) / 2, y = (hop[1] + hop[4]) / 2, z = (hop[2] + hop[5]) / 2;
            double u, v;
            pc.Chieu(x, y, z, out u, out v);
            double du = (ClientRectangle.Width / 2.0 - u) / pc.TiLe, dv = (ClientRectangle.Height / 2.0 - v) / pc.TiLe;
            // Dời (du, dv) trong mặt phẳng chiếu: giải M2x3 · d = (du, dv) theo nghiệm chuẩn nhỏ nhất (giả nghịch đảo).
            double[] m = pc.M;
            double a1 = m[0], a2 = m[1], a3 = m[2], b1 = m[3], b2 = m[4], b3 = m[5];
            double aa = a1 * a1 + a2 * a2 + a3 * a3, ab = a1 * b1 + a2 * b2 + a3 * b3, bb = b1 * b1 + b2 * b2 + b3 * b3;
            double det = aa * bb - ab * ab;
            if (Math.Abs(det) < 1e-12) return new double[] { x, y, z };
            double s = (bb * du - ab * dv) / det, t = (aa * dv - ab * du) / det;
            return new double[] { x + s * a1 + t * b1, y + s * a2 + t * b2, z + s * a3 + t * b3 };
        }
    }
}
