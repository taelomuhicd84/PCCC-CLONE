// Cửa sổ không chặn "Tính toán PCCC" (lệnh PCCC_TINHTOAN): cột trái liệt kê hạng mục, bên phải trang của hạng mục (UserControl, ITrangTinh).
// Trang tạo bằng phản chiếu theo tên kiểu ⇒ thêm hạng mục = thêm một dòng bảng HANG_MUC, không sửa chỗ khác. C# 5.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Autodesk.AutoCAD.Runtime;

// BẮT BUỘC: UI.dll đã có [assembly: CommandClass] khác (BangBlock.cs, BanQuyenUi.cs) ⇒ AutoCAD chỉ quét kiểu đã khai; thiếu dòng này thì
// PCCC_TINHTOAN báo "Unknown command" (KE_HOACH_THUY_LUC.md mục 3.3).
[assembly: CommandClass(typeof(TKPCCC.TinhToan.LenhTinhToanUi))]

namespace TKPCCC.TinhToan
{
    /// Trang của một hạng mục: làm mới từ phiên (sau quét / sau lệnh).
    public interface ITrangTinh { void MoLai(); }

    public class LenhTinhToanUi
    {
        [CommandMethod("PCCC_TINHTOAN")]
        public void Mo() { GiaoDien.An(delegate { CuaSoTinhToan.Mo(null); }); }
    }

    public class CuaSoTinhToan : Form
    {
        // {mã, tên hiện, kiểu trang (UserControl, ITrangTinh), file tri thức}. Kiểu rỗng ⇒ hiện mờ "chưa có".
        static readonly string[][] HANG_MUC = {
            new string[] { "10", "10 · Thủy lực (sprinkler + họng nước)", "TKPCCC.TinhToan.ThuyLuc.TrangThuyLuc", "10_THUY_LUC.md" },
            new string[] { "11", "11 · Bọt chữa cháy", "", "" },
            new string[] { "12", "12 · Bơm", "", "" },
            new string[] { "13", "13 · Hút khói", "TKPCCC.TinhToan.HutKhoi.TrangHutKhoi", "13_HUT_KHOI.md" },
            new string[] { "14", "14 · Tăng áp", "", "" },
            new string[] { "15", "15 · Thông gió tự nhiên", "TKPCCC.TinhToan.ThongGio.TrangThongGio", "15_THONG_GIO_TU_NHIEN.md" },
            new string[] { "16", "16 · Ắc quy báo cháy", "TKPCCC.TinhToan.AcQuy.TrangAcQuy", "16_AC_QUY_BAO_CHAY.md" },
            new string[] { "17", "17 · Độ rọi sự cố", "", "" },
            new string[] { "18", "18 · Âm thanh báo cháy", "", "" },
            new string[] { "19", "19 · Sụt áp, đóng cắt điện", "TKPCCC.TinhToan.Dien.TrangDien", "19_SUT_AP_DONG_CAT.md" } };

        static CuaSoTinhToan the;

        readonly ListBox ds = new ListBox();
        readonly Panel trang = new Panel();
        readonly Label tieuDe = new Label();
        readonly Dictionary<string, Control> daTao = new Dictionary<string, Control>();
        string maDang;

        /// Một thể hiện; Application.ShowModelessDialog lần đầu; chọn trang; gọi ITrangTinh.MoLai(). maHangMuc null ⇒ giữ trang đang mở (lần đầu: "10").
        public static void Mo(string maHangMuc)
        {
            bool moi = the == null || the.IsDisposed;
            if (moi) the = new CuaSoTinhToan();
            the.Chon(maHangMuc ?? the.maDang ?? HANG_MUC[0][0]);
            if (moi || !the.Visible) Autodesk.AutoCAD.ApplicationServices.Application.ShowModelessDialog(the);
            if (the.WindowState == FormWindowState.Minimized) the.WindowState = FormWindowState.Normal;
            the.Activate();
        }

        /// "10" ⇒ TimDuLieu.FileTriThuc("10_THUY_LUC.md"); không có hạng mục / file ⇒ null.
        public static string FileTriThuc(string maHangMuc)
        {
            string[] h = Tim(maHangMuc);
            return h == null || h[3].Length == 0 ? null : TimDuLieu.FileTriThuc(h[3]);
        }

        /// Dải nút / chữ (Label AutoSize) đầu trang, đầu thẻ: cửa sổ hẹp thì xuống dòng và cao lên, không cuộn ngang che nút.
        public static FlowLayoutPanel Dai(params Control[] con)
        {
            FlowLayoutPanel p = new FlowLayoutPanel();
            p.Dock = DockStyle.Top; p.AutoSize = true; p.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            p.Controls.AddRange(con);
            return p;
        }

        /// Nền thẻ mặc định là màu hệ thống (sáng) còn chữ thừa hưởng ChuDam: kiểu tối thành chữ trắng trên nền sáng.
        public static TabPage The(string ten)
        {
            TabPage p = new TabPage(ten);
            p.BackColor = GiaoDien.Nen;
            return p;
        }

        static string[] Tim(string ma)
        {
            foreach (string[] h in HANG_MUC) if (h[0] == ma) return h;
            return null;
        }

        CuaSoTinhToan()
        {
            Text = "Tính toán PCCC";
            Size = new Size(1280, 800);
            MinimumSize = new Size(800, 500);
            StartPosition = FormStartPosition.CenterScreen;
            Font = GiaoDien.Chu;
            BackColor = GiaoDien.Nen;
            ForeColor = GiaoDien.ChuDam;
            ShowInTaskbar = false;

            Panel trai = new Panel();
            trai.Dock = DockStyle.Left;
            trai.Width = 240;
            trai.Padding = new Padding(6);
            Label lb = new Label();
            lb.Text = "Hạng mục";
            lb.Font = GiaoDien.Dam;
            lb.Dock = DockStyle.Top;
            lb.Height = 26;
            ds.Dock = DockStyle.Fill;
            ds.BorderStyle = BorderStyle.None;
            ds.BackColor = GiaoDien.The;
            ds.ForeColor = GiaoDien.ChuDam;
            ds.DrawMode = DrawMode.OwnerDrawFixed;
            ds.ItemHeight = 28;
            foreach (string[] h in HANG_MUC) ds.Items.Add(h[1]);
            ds.DrawItem += VeMuc;
            ds.SelectedIndexChanged += delegate
            {
                if (ds.SelectedIndex < 0 || dangChon) return;
                GiaoDien.An(delegate { Chon(HANG_MUC[ds.SelectedIndex][0]); });
            };
            trai.Controls.Add(ds);
            trai.Controls.Add(lb);

            tieuDe.Dock = DockStyle.Top;
            tieuDe.Height = 30;
            tieuDe.Font = GiaoDien.Dam;
            tieuDe.TextAlign = ContentAlignment.MiddleLeft;
            tieuDe.Padding = new Padding(8, 0, 0, 0);
            trang.Dock = DockStyle.Fill;
            trang.Padding = new Padding(4);

            Controls.Add(trang);
            Controls.Add(tieuDe);
            Controls.Add(trai);

            // Sang AutoCAD khi ô còn đang gõ: ghi số đó trước, không thì lệnh gõ bên đó chạy với số cũ. Validate đóng ô, nên quay lại thì mở ra để gõ tiếp.
            Deactivate += delegate { Validate(); };
            Activated += delegate
            {
                Control c = this;
                while (c is ContainerControl) c = ((ContainerControl)c).ActiveControl;
                DataGridView g = c as DataGridView;
                if (g != null && g.CurrentCell != null && g.EditMode == DataGridViewEditMode.EditOnEnter) g.BeginEdit(true);
            };
            GiaoDien.DangMo.Add(this);
            FormClosed += delegate { GiaoDien.DangMo.Remove(this); foreach (Control c in daTao.Values) GiaoDien.DangMo.Remove(c); };
        }

        bool dangChon;

        void VeMuc(object s, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            string[] h = HANG_MUC[e.Index];
            bool co = h[2].Length > 0;
            bool chon = (e.State & DrawItemState.Selected) != 0;
            using (SolidBrush nen = new SolidBrush(chon ? GiaoDien.XanhNhat : GiaoDien.The)) e.Graphics.FillRectangle(nen, e.Bounds);
            string chu = h[1] + (co ? "" : "  (chưa có)");
            TextRenderer.DrawText(e.Graphics, chu, GiaoDien.Chu, new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height),
                co ? GiaoDien.ChuDam : GiaoDien.ChuMo, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        void Chon(string ma)
        {
            string[] h = Tim(ma) ?? HANG_MUC[0];
            maDang = h[0];
            dangChon = true;
            try { ds.SelectedIndex = Array.IndexOf(HANG_MUC, h); }
            finally { dangChon = false; }
            tieuDe.Text = h[1];
            Control c;
            if (!daTao.TryGetValue(h[0], out c) || c.IsDisposed)
            {
                c = TaoTrang(h);
                daTao[h[0]] = c;
                GiaoDien.DangMo.Add(c); // trang không đang hiện nằm ngoài cây control của cửa sổ: đổi kiểu màu phải tới được nó
            }
            trang.SuspendLayout();
            trang.Controls.Clear(); // trang cũ giữ trong daTao (không Dispose) để quay lại không mất số đang nhập
            trang.Controls.Add(c);
            trang.ResumeLayout();
            ITrangTinh t = c as ITrangTinh;
            if (t != null) t.MoLai();
        }

        static Control TaoTrang(string[] h)
        {
            string loi = null;
            if (h[2].Length > 0)
            {
                Type kieu = typeof(CuaSoTinhToan).Assembly.GetType(h[2], false);
                if (kieu != null && typeof(Control).IsAssignableFrom(kieu))
                {
                    try
                    {
                        Control c = (Control)Activator.CreateInstance(kieu);
                        c.Dock = DockStyle.Fill;
                        return c;
                    }
                    catch (System.Reflection.TargetInvocationException ex) { loi = (ex.InnerException ?? ex).Message; }
                    catch (System.Exception ex) { loi = ex.Message; }
                }
            }
            Label l = new Label();
            l.Dock = DockStyle.Fill;
            l.TextAlign = ContentAlignment.MiddleCenter;
            l.ForeColor = GiaoDien.ChuMo;
            l.Text = loi == null ? h[1] + "\n\nchưa có" : h[1] + "\n\nkhông mở được trang: " + loi;
            return l;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                foreach (Control c in daTao.Values) if (!c.IsDisposed && c.Parent == null) c.Dispose(); // trang không đang hiện: Form không tự Dispose
            base.Dispose(disposing);
        }
    }
}
