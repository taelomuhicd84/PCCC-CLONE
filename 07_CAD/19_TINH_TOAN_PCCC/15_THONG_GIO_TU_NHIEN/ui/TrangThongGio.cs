// Trang 15 · Thông gió tự nhiên của cửa sổ Tính toán PCCC: mỗi thẻ là một tờ tính kiểu Excel (ô nhập, ô tính, câu kiểm chung một bảng) + hình mặt cắt; tính lại ngay sau mỗi ô sửa.
// Số liệu, danh sách dòng ở PhienThongGio; hình ở HinhTg; lệnh PCCC_TT_THONGGIO / PCCC_TT_THONGGIO_BANG ở cad/LenhThongGio.cs. C# 5.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC.TinhToan.ThongGio
{
    public class TrangThongGio : UserControl, ITrangTinh
    {
        const string TIEU_DE = "TKPCCC — Thông gió tự nhiên";

        readonly TabControl the = new TabControl();
        readonly ToTinhTg[] to = new ToTinhTg[PhienThongGio.CACH.Length];
        readonly Label tin = new Label(); // bản vẽ khác, việc máy tự làm ở lần chọn vùng; không có gì để nói thì ẩn
        bool dangNap, banVeKhac;

        public TrangThongGio()
        {
            Dock = DockStyle.Fill;
            FlowLayoutPanel nut = CuaSoTinhToan.Dai(
                Nut("Chọn vùng", delegate { GuiLenh("PCCC_TT_THONGGIO"); }),
                Nut("Vẽ bảng", delegate { if (DuSo()) GuiLenh("PCCC_TT_THONGGIO_BANG"); }),
                Nut("Thuyết minh", ThuyetMinh),
                Nut("?", delegate { CuaSoTroGiup.Mo(CuaSoTinhToan.FileTriThuc("15"), null, PhienThongGio.TEN); }));
            tin.Dock = DockStyle.Top; tin.AutoSize = true; tin.Font = GiaoDien.Dam; tin.Padding = new Padding(4, 2, 4, 6);
            the.Dock = DockStyle.Fill;
            for (int i = 0; i < to.Length; i++)
            {
                TabPage p = CuaSoTinhToan.The(PhienThongGio.CACH[i]);
                to[i] = new ToTinhTg(i);
                to[i].DaSua += delegate { PhienThongGio.LuuY.Clear(); Hien(false); };
                p.Controls.Add(to[i]);
                the.TabPages.Add(p);
            }
            the.SelectedIndexChanged += delegate { if (!dangNap) GiaoDien.An(delegate { PhienThongGio.Cach = the.SelectedIndex; Hien(true); }); };
            Controls.Add(the);
            Controls.Add(tin);
            Controls.Add(nut);
            SizeChanged += delegate { tin.MaximumSize = new Size(ClientSize.Width, 0); };
        }

        static Button Nut(string chu, Action viec)
        {
            Button b = new Button();
            b.Text = chu; b.AutoSize = true; b.Height = 28;
            b.Click += delegate { GiaoDien.An(viec); };
            return b;
        }

        public void MoLai()
        {
            dangNap = true;
            try { the.SelectedIndex = PhienThongGio.Cach; }
            finally { dangNap = false; }
            Hien(true);
        }

        /// boGo: số của phiên thắng chữ đang gõ dở trong ô (vừa chọn vùng, vừa đổi thẻ).
        void Hien(bool boGo)
        {
            if (!BanQuyen.ChoChay()) { Tin("Bản quyền TKPCCC chưa hợp lệ: chạy PCCC_BANQUYEN."); the.Visible = false; return; }
            the.Visible = true;
            Autodesk.AutoCAD.ApplicationServices.Document doc = AcApp.DocumentManager.MdiActiveDocument;
            banVeKhac = doc != null && !Lenh.TT_TgCungBanVe(doc); // trước Tinh(): bản vẽ vừa lưu tên khác thì tên, thư mục kết quả của phiên đổi theo
            List<string> d = new List<string>();
            if (banVeKhac) d.Add("SỐ LIỆU CỦA BẢN VẼ KHÁC (" + PhienThongGio.BanVe + "): bấm Chọn vùng.");
            foreach (string s in PhienThongGio.LuuY) d.Add("Lưu ý: " + s);
            Tin(string.Join("\n", d.ToArray()));
            to[PhienThongGio.Cach].Nap(PhienThongGio.Tinh(PhienThongGio.Cach), boGo);
        }

        void Tin(string s) { tin.Text = s; tin.Visible = s.Length > 0; }

        /// Lệnh chờ bấm điểm: cất cửa sổ (che gần hết bản vẽ), xong hoặc huỷ thì hiện lại, nạp số mới.
        void GuiLenh(string lenh)
        {
            if (AcApp.DocumentManager.MdiActiveDocument == null) { MessageBox.Show("Chưa mở bản vẽ nào trong AutoCAD: mở bản vẽ rồi bấm lại.", TIEU_DE); return; }
            Form f = FindForm();
            if (f != null) f.Hide();
            GiaoDien.GuiLenh(lenh + " ", lenh, delegate
            {
                if (f != null && !f.IsDisposed) { f.Show(); f.Activate(); }
                if (!IsDisposed) MoLai();
            });
        }

        bool DuSo()
        {
            Hien(false); // bản vẽ có thể vừa lưu tên khác, hoặc vừa sang bản vẽ khác
            if (!the.Visible) return false;
            List<string> loi = to[PhienThongGio.Cach].Kq.Loi;
            if (loi.Count == 0 && !banVeKhac) return true;
            MessageBox.Show(loi.Count == 0 ? "Số liệu lấy từ bản vẽ khác (" + PhienThongGio.BanVe + "): bấm Chọn vùng trước." : "Còn ô đỏ hoặc ô trống, sửa trước:\n" + string.Join("\n", loi.ToArray()), TIEU_DE);
            return false;
        }

        void ThuyetMinh()
        {
            if (!DuSo()) return;
            string f = PhienThongGio.GhiThuyetMinh(to[PhienThongGio.Cach].Kq);
            try { Process.Start(f); }
            catch (Exception ex) { MessageBox.Show("Đã ghi " + f + " nhưng không mở được trình duyệt: " + ex.Message, TIEU_DE); }
        }
    }

    /// Tờ tính của một cách: tên tờ, dòng "Cụ thể", bảng năm cột, hình mặt cắt bên phải (cửa sổ hẹp: hình là hàng cuối của bảng).
    class ToTinhTg : UserControl
    {
        const int C_TT = 0, C_TEN = 1, C_GT = 2, C_DV = 3, C_GHI = 4;
        const int HEP = 760; // tờ hẹp hơn chừng này (px ở 96 dpi) thì hình để cạnh bảng không còn đọc được số
        enum Kieu { Nhom, Doc, Go, Chon, Hinh }

        // Tờ giấy trắng chữ đen ở mọi kiểu nền. Trắng 255,255,254: DatChuDe đổi mọi màu trùng bảng màu cũ, mà trắng tuyền là màu thẻ của kiểu sáng.
        static readonly Color GIAY = Color.FromArgb(255, 255, 254), DEN = Color.Black, O_NHAP = Color.FromArgb(255, 252, 204), O_SAI = Color.FromArgb(255, 170, 170), CHON = Color.FromArgb(217, 230, 244),
            DAT = Color.FromArgb(0, 110, 45), KHONG = Color.FromArgb(196, 0, 0), CANH_BAO = Color.FromArgb(178, 84, 0);
        static readonly Font THUONG = new Font("Times New Roman", 9f), DAM = new Font("Times New Roman", 9f, FontStyle.Bold), TEN_TO = new Font("Times New Roman", 13f, FontStyle.Bold);
        /// Kích thước viết ở 96 dpi đổi theo màn hình 125 %, 150 %: phông tính theo điểm nên tự to lên, 13,8 là dòng cao của THUONG ở 96 dpi.
        static int Px(int n) { return (int)Math.Round(n * THUONG.GetHeight() / 13.8); }
        const TextFormatFlags XUONG_DONG = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix;

        public event Action DaSua;
        public KqTg Kq;

        readonly int cach;
        readonly DataGridView g = GiaoDien.Bang();
        readonly TextBox ten = new TextBox();
        readonly PictureBox hinh = new PictureBox();
        Image anh;
        bool dangNap, dangXep, hen;

        public ToTinhTg(int cach)
        {
            this.cach = cach;
            Dock = DockStyle.Fill;
            BackColor = GIAY; ForeColor = DEN;

            Label tenTo = new Label();
            tenTo.Text = "THÔNG GIÓ TỰ NHIÊN"; tenTo.Font = TEN_TO; tenTo.Dock = DockStyle.Top; tenTo.Height = Px(28); tenTo.TextAlign = ContentAlignment.MiddleCenter;
            Panel cuThe = new Panel();
            cuThe.Dock = DockStyle.Top; cuThe.Height = Px(24);
            Label l = new Label();
            l.Text = "Cụ thể:"; l.Font = DAM; l.AutoSize = true; l.Location = new Point(3, 3);
            ten.Font = DAM; ten.BorderStyle = BorderStyle.None; ten.BackColor = O_NHAP; ten.ForeColor = DEN; ten.Location = new Point(Px(58), 4);
            ten.TextChanged += delegate { XepTen(); };
            cuThe.SizeChanged += delegate { XepTen(); };
            ten.KeyDown += delegate(object s, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; GiaoDien.An(SuaTen); } };
            ten.Validated += delegate { GiaoDien.An(SuaTen); };
            cuThe.Controls.Add(l); cuThe.Controls.Add(ten);

            g.BackgroundColor = GIAY; g.GridColor = DEN;
            g.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            g.SelectionMode = DataGridViewSelectionMode.CellSelect;
            g.EditMode = DataGridViewEditMode.EditOnEnter;
            g.ShowCellToolTips = true;
            g.ScrollBars = ScrollBars.Vertical;
            g.AllowUserToResizeColumns = false; // bề rộng theo cỡ cửa sổ (XepCao)
            DataGridViewCellStyle k = g.DefaultCellStyle, d = g.ColumnHeadersDefaultCellStyle;
            k.Font = THUONG; k.BackColor = GIAY; k.ForeColor = k.SelectionForeColor = DEN; k.SelectionBackColor = CHON; k.WrapMode = DataGridViewTriState.True; k.Padding = new Padding(2, 0, 2, 0);
            d.Font = DAM; d.BackColor = d.SelectionBackColor = GIAY; d.ForeColor = d.SelectionForeColor = DEN;
            g.ColumnHeadersHeight = Px(22);
            string[] cot = { "TT", "Thông số", "Giá trị", "Đơn vị", "Ghi chú" };
            for (int i = 0; i < cot.Length; i++)
            {
                DataGridViewTextBoxColumn c = GiaoDien.Cot(cot[i], 60, i == C_TT || i == C_GT || i == C_DV);
                if (i == C_TT || i == C_GT) c.DefaultCellStyle.Font = DAM;
                if (i == C_DV) c.DefaultCellStyle.Padding = Padding.Empty;
                c.ReadOnly = i != C_GT;
                g.Columns.Add(c);
            }
            g.CurrentCellDirtyStateChanged += delegate { if (g.IsCurrentCellDirty && g.CurrentCell is DataGridViewComboBoxCell) g.CommitEdit(DataGridViewDataErrorContexts.Commit); };
            g.CellValueChanged += SauSua;
            g.CellParsing += XacNhan;
            g.EditingControlShowing += delegate(object s, DataGridViewEditingControlShowingEventArgs e) { e.Control.MouseWheel -= LanChuot; if (e.Control is ComboBox) e.Control.MouseWheel += LanChuot; }; // lưới dùng lại một hộp
            g.DataError += delegate(object s, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; };
            g.CellPainting += VeO;
            g.RowPostPaint += VeHang;
            g.SizeChanged += delegate { XepCao(); };

            hinh.Dock = DockStyle.Right; hinh.BackColor = GIAY;
            hinh.Paint += delegate(object s, PaintEventArgs e) { VeAnh(e.Graphics, hinh.ClientRectangle); };

            foreach (Control c in new Control[] { tenTo, cuThe }) c.Paint += delegate(object s, PaintEventArgs e) { e.Graphics.DrawLine(Pens.Black, 0, 0, 0, ((Control)s).Height); }; // bảng tự có nét trái, nét trên
            Control[] con = { g, cuThe, Ke(DockStyle.Top), tenTo, Ke(DockStyle.Top), Ke(DockStyle.Right), hinh };
            Controls.AddRange(con);
            SizeChanged += delegate { XepHinh(); };
        }

        static Panel Ke(DockStyle ben)
        {
            Panel p = new Panel();
            p.Dock = ben; p.Width = p.Height = 1; p.BackColor = DEN;
            return p;
        }

        protected override void Dispose(bool disposing) { if (disposing && anh != null) anh.Dispose(); base.Dispose(disposing); }

        // ----- tên khu vực -----
        ThamSo OTen() { return PhienThongGio.Tim(cach, cach == PhienThongGio.NFPA ? "TGB_TEN" : "TGA_TEN"); }

        void XepTen() { ten.Width = Math.Max(120, Math.Min(ten.Parent.ClientSize.Width - ten.Left - 4, TextRenderer.MeasureText(ten.Text + "M", DAM).Width)); }

        void SuaTen()
        {
            ThamSo o = OTen();
            if (dangNap || ten.Text.Trim() == o.GiaTri) return;
            PhienThongGio.Sua(o, ten.Text.Trim());
            Hen();
        }

        // ----- bảng -----
        static Kieu KieuO(DongTg d) { return d == null ? Kieu.Hinh : d.Nhom ? Kieu.Nhom : d.O == null || d.O.ChiDoc ? Kieu.Doc : d.O.LuaChon == null ? Kieu.Go : Kieu.Chon; }

        /// Cùng danh sách dòng thì chỉ thay chữ; dòng con thêm, bớt thì dựng lại, giữ ô đang đứng và chỗ cuộn.
        public void Nap(KqTg kq, bool boGo)
        {
            Kq = kq;
            dangNap = true;
            try
            {
                if (boGo && g.IsCurrentCellInEditMode) g.CancelEdit();
                if (!ten.Focused || boGo) ten.Text = OTen().GiaTri;
                List<DongTg> ds = new List<DongTg>(kq.Dong);
                if (Hep()) ds.Add(null);
                bool khop = g.Rows.Count == ds.Count;
                for (int i = 0; khop && i < ds.Count; i++)
                {
                    DongTg cu = (DongTg)g.Rows[i].Tag;
                    khop = KieuO(cu) == KieuO(ds[i]) && (cu == null || cu.O == ds[i].O);
                }
                if (!khop) DungHang(ds);
                for (int i = 0; i < ds.Count; i++) if (ds[i] != null) DatHang(g.Rows[i], ds[i]);
            }
            finally { dangNap = false; }
            VeHinh();
            XepCao();
            g.Invalidate();
        }

        void DungHang(List<DongTg> ds)
        {
            int dau = g.FirstDisplayedScrollingRowIndex; Point dung = g.CurrentCellAddress;
            DongTg cu = dung.Y < 0 ? null : (DongTg)g.Rows[dung.Y].Tag;
            g.Rows.Clear();
            foreach (DongTg d in ds)
            {
                DataGridViewRow r = g.Rows[g.Rows.Add()];
                Kieu k = KieuO(d);
                r.Tag = d;
                r.ReadOnly = k != Kieu.Go && k != Kieu.Chon;
                if (r.ReadOnly) continue;
                if (k == Kieu.Chon)
                {
                    DataGridViewComboBoxCell cb = new DataGridViewComboBoxCell();
                    cb.FlatStyle = FlatStyle.Flat; cb.Items.AddRange(d.O.LuaChon);
                    int w = 0;
                    foreach (string s in d.O.LuaChon) w = Math.Max(w, TextRenderer.MeasureText(s, DAM).Width);
                    cb.DropDownWidth = w + 24;
                    r.Cells[C_GT] = cb;
                }
            }
            int moi = cu == null || cu.O == null ? dung.Y : ds.FindIndex(delegate(DongTg d) { return d != null && d.O == cu.O; });
            if (moi < 0) moi = dung.Y;
            XepCao(); // cuộn tới đúng chỗ cần chiều cao hàng thật
            if (moi >= 0 && moi < g.Rows.Count) g.CurrentCell = g.Rows[moi].Cells[dung.X]; else g.ClearSelection();
            if (dau > 0) try { g.FirstDisplayedScrollingRowIndex = Math.Min(dau, g.Rows.Count - 1); } catch (InvalidOperationException) { } // lưới chưa hiện
        }

        void DatHang(DataGridViewRow r, DongTg d)
        {
            r.Tag = d;
            string gt = d.O != null ? d.O.GiaTri ?? "" : d.GiaTri, cau = d.Loi.Length > 0 ? d.Loi : d.Cau;
            Dat(r.Cells[C_TT], d.Tt); Dat(r.Cells[C_TEN], d.Ten); Dat(r.Cells[C_DV], d.DonVi);
            Dat(r.Cells[C_GHI], d.GhiChu + (d.GhiChu.Length > 0 && cau.Length > 0 ? "\n" : "") + cau);
            DataGridViewComboBoxCell cb = r.Cells[C_GT] as DataGridViewComboBoxCell;
            if (cb != null && gt.Length > 0 && !cb.Items.Contains(gt)) cb.Items.Add(gt);
            // Ô đang mở mà số đổi theo ô khác (đổi vật cháy ⇒ T1): nạp lại hộp gõ, không thì rời ô là số cũ ghi đè
            if (!(r.Cells[C_GT].IsInEditMode && g.IsCurrentCellDirty) && Dat(r.Cells[C_GT], gt) && r.Cells[C_GT].IsInEditMode) g.RefreshEdit();

            r.Cells[C_TEN].Style.Padding = new Padding(d.Con ? Px(16) : 2, 0, 2, 0);
            if (d.KetLuan) r.Cells[C_TEN].Style.Font = DAM;
            DataGridViewCellStyle o = r.Cells[C_GT].Style;
            o.BackColor = d.Loi.Length > 0 ? O_SAI : d.O != null && !d.O.ChiDoc ? O_NHAP : Color.Empty;
            o.SelectionBackColor = o.BackColor;
            o.ForeColor = o.SelectionForeColor = d.KetLuan && d.Loi.Length == 0 ? MauMuc(d.Muc) : DEN;
            string meo = "";
            foreach (string s in new string[] { d.Loi, d.CongThuc, d.KyHieu, d.ThaySo, d.CanCu.Length > 0 ? "Căn cứ: " + d.CanCu : "" }) if (!string.IsNullOrEmpty(s)) meo += (meo.Length > 0 ? "\n" : "") + s;
            foreach (DataGridViewCell c in r.Cells) c.ToolTipText = meo;
        }

        static bool Dat(DataGridViewCell c, string v) { if (Equals(c.Value, v)) return false; c.Value = v; return true; }

        static Color MauMuc(MucDat m) { return m == MucDat.Dat ? DAT : m == MucDat.KhongDat ? KHONG : m == MucDat.CanhBao ? CANH_BAO : DEN; }

        void SauSua(object s, DataGridViewCellEventArgs e)
        {
            if (dangNap || e.RowIndex < 0 || e.ColumnIndex != C_GT) return;
            DongTg d = g.Rows[e.RowIndex].Tag as DongTg;
            if (d == null || d.O == null) return;
            string v = Convert.ToString(g.Rows[e.RowIndex].Cells[C_GT].Value ?? "").Trim();
            GiaoDien.An(delegate { if (v != d.O.GiaTri) PhienThongGio.Sua(d.O, v); });
            Hen();
        }

        /// Gõ lại đúng số mẫu là xác nhận số đó; lưới không báo CellValueChanged khi số không đổi. Bước qua không gõ thì không tới đây.
        void XacNhan(object s, DataGridViewCellParsingEventArgs e)
        {
            DongTg d = g.Rows[e.RowIndex].Tag as DongTg;
            if (dangNap || d == null || d.O == null || Convert.ToString(e.Value).Trim() != d.O.GiaTri) return;
            GiaoDien.An(delegate { PhienThongGio.Sua(d.O, d.O.GiaTri); });
            Hen();
        }

        /// Hộp chọn chưa xổ thì lăn chuột là cuộn bảng, không đổi lựa chọn.
        void LanChuot(object s, MouseEventArgs e)
        {
            if (((ComboBox)s).DroppedDown) return;
            ((HandledMouseEventArgs)e).Handled = true;
            int dau = g.FirstDisplayedScrollingRowIndex - Math.Sign(e.Delta) * SystemInformation.MouseWheelScrollLines;
            if (g.FirstDisplayedScrollingRowIndex >= 0) g.FirstDisplayedScrollingRowIndex = Math.Max(0, Math.Min(g.Rows.Count - 1, dau));
        }

        /// Báo trang tính lại SAU khi lưới xong sự kiện sửa (dựng lại hàng ngay trong sự kiện thì lưới ném lỗi gọi lồng).
        void Hen()
        {
            if (hen) return;
            hen = true;
            BeginInvoke((MethodInvoker)delegate { hen = false; Action h = DaSua; if (!IsDisposed && h != null) GiaoDien.An(h); });
        }

        static int Cao(string s, Font f, int rong) { return string.IsNullOrEmpty(s) ? 0 : TextRenderer.MeasureText(s, f, new Size(Math.Max(20, rong), 0), XUONG_DONG).Height; }

        /// Bề rộng cột theo cỡ bảng, chiều cao hàng theo chữ. Hàng dài quá bảng thì chừa chỗ thanh cuộn rồi xếp lại.
        void XepCao()
        {
            if (dangXep || g.Rows.Count == 0 || g.Width < 100) return;
            dangXep = true;
            try { if (XepCao(g.Width - 1) > g.Height - g.ColumnHeadersHeight - 1) XepCao(g.Width - 1 - SystemInformation.VerticalScrollBarWidth); }
            finally { dangXep = false; }
        }

        int XepCao(int rong)
        {
            int[] w = { Px(30), 0, Px(100), Px(62), 0 }; int con = rong - w[C_TT] - w[C_GT] - w[C_DV], tong = 0;
            w[C_TEN] = con * 45 / 100; w[C_GHI] = con - w[C_TEN];
            for (int i = 0; i < w.Length; i++) g.Columns[i].Width = w[i];
            foreach (DataGridViewRow r in g.Rows)
            {
                DongTg d = (DongTg)r.Tag; int h = d == null ? CaoHinh() : 0;
                if (d != null)
                {
                    h = Math.Max(d.Nhom ? Cao(d.Ten, DAM, RongNhom() - 8) : Cao(d.Ten, d.KetLuan ? DAM : THUONG, w[C_TEN] - (d.Con ? Px(16) + 6 : 8)), CaoGhi(d));
                    h = Math.Max(h, Cao(Convert.ToString(r.Cells[C_GT].Value), DAM, w[C_GT] - (KieuO(d) == Kieu.Chon ? SystemInformation.VerticalScrollBarWidth + 8 : 8)));
                    h = Math.Max(h, Cao(d.DonVi, THUONG, w[C_DV] - 6)) + 4;
                }
                if (r.Height != h) r.Height = h;
                tong += h;
            }
            return tong;
        }

        int RongNhom() { return g.Columns[C_TEN].Width + g.Columns[C_GT].Width + g.Columns[C_DV].Width; }
        int CaoGhi(DongTg d) { int w = g.Columns[C_GHI].Width - 10; return Cao(Vua(d.GhiChu, w), THUONG, w) + Cao(d.Loi.Length > 0 ? d.Loi : d.Cau, DAM, w); }

        /// Công thức dài hơn cả cột: cho xuống dòng ở dấu nhân (chữ liền mạch thì WordBreak không ngắt, bị cụt).
        public static string Vua(string s, int rong)
        {
            foreach (string t in s.Split(' ')) if (TextRenderer.MeasureText(t, THUONG).Width > rong) return s.Replace("·", "· ");
            return s;
        }

        /// Ghi chú hai kiểu chữ trong một ô; dòng nhóm chữ chạy qua ba cột như ô gộp của Excel; hàng hình.
        void VeO(object s, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            DongTg d = (DongTg)g.Rows[e.RowIndex].Tag; Rectangle o = e.CellBounds;
            if (d != null && !(d.Nhom && e.ColumnIndex != C_TT) && e.ColumnIndex != C_GHI) return;
            e.Handled = true;
            if (d != null && !d.Nhom)
            {
                e.PaintBackground(o, (e.State & DataGridViewElementStates.Selected) != 0);
                string cau = d.Loi.Length > 0 ? d.Loi : d.Cau;
                int w = o.Width - 10; string ghi = Vua(d.GhiChu, w); int h = Cao(ghi, THUONG, w), y = o.Y + (o.Height - CaoGhi(d)) / 2;
                TextRenderer.DrawText(e.Graphics, ghi, THUONG, new Rectangle(o.X + 4, y, w, h), DEN, XUONG_DONG);
                TextRenderer.DrawText(e.Graphics, cau, DAM, new Rectangle(o.X + 4, y + h, w, o.Bottom - y - h), d.Loi.Length > 0 ? KHONG : MauMuc(d.Muc), XUONG_DONG);
                return;
            }
            using (SolidBrush b = new SolidBrush(GIAY)) e.Graphics.FillRectangle(b, o);
            e.Graphics.DrawLine(Pens.Black, o.X, o.Bottom - 1, o.Right - 1, o.Bottom - 1);
            if (e.ColumnIndex == C_GHI || (d != null && e.ColumnIndex == C_DV)) e.Graphics.DrawLine(Pens.Black, o.Right - 1, o.Y, o.Right - 1, o.Bottom - 1);
        }

        void VeHang(object s, DataGridViewRowPostPaintEventArgs e)
        {
            DongTg d = (DongTg)g.Rows[e.RowIndex].Tag;
            if (d == null) { VeAnh(e.Graphics, new Rectangle(e.RowBounds.X + 2, e.RowBounds.Y + 2, g.Columns.GetColumnsWidth(DataGridViewElementStates.Visible) - 4, e.RowBounds.Height - 4)); return; }
            if (!d.Nhom) return;
            Rectangle o = new Rectangle(e.RowBounds.X + g.Columns[C_TT].Width + 4, e.RowBounds.Y, RongNhom() - 8, e.RowBounds.Height);
            int h = Cao(d.Ten, DAM, o.Width);
            TextRenderer.DrawText(e.Graphics, d.Ten, DAM, new Rectangle(o.X, o.Y + (o.Height - h) / 2, o.Width, h), DEN, XUONG_DONG);
        }

        // ----- hình -----
        bool Hep() { return Width < Px(HEP); }
        int CaoHinh() { return Math.Max(120, Math.Min(g.ClientSize.Height - g.ColumnHeadersHeight - 4, Width)); }

        void XepHinh()
        {
            if (Width <= 0 || Height <= 0) return;
            hinh.Visible = !Hep();
            hinh.Width = Width * 30 / 100;
            if (Kq == null) return;
            if (Hep() != (g.Rows.Count > Kq.Dong.Count)) Nap(Kq, false); // vừa qua ngưỡng: thêm / bớt hàng hình
            else { VeHinh(); XepCao(); }
        }

        void VeHinh()
        {
            if (anh != null) { anh.Dispose(); anh = null; }
            int w = (Hep() ? Width - 24 : hinh.Width) - 4, h = Hep() ? CaoHinh() - 6 : hinh.Height;
            if (Kq != null && Kq.Hinh != null && w > 40 && h > 40)
            {
                // chọn dáng hình theo khung để chữ to nhất: khung cao thì kéo cao, khung thấp (hình là hàng cuối của bảng) thì ép lại
                double rongChu = Kq.A != null ? 28.5 : 32.5, cao = Math.Max(24, Math.Min(42, (h - 30) * rongChu / (w - 30) - 4));
                anh = Image.FromStream(new MemoryStream(VeGdi.Png(HinhTg.Tao(Kq, cao), w, h)));
            }
            hinh.Invalidate();
        }

        void VeAnh(Graphics gr, Rectangle o)
        {
            if (anh != null) gr.DrawImage(anh, o.X + (o.Width - anh.Width) / 2, o.Y, anh.Width, anh.Height);
            else TextRenderer.DrawText(gr, "Sửa ô đỏ hoặc ô trống trong bảng thì có hình mặt cắt.", THUONG, new Rectangle(o.X + 8, o.Y + 8, o.Width - 16, 60), DEN, XUONG_DONG | TextFormatFlags.HorizontalCenter);
        }
    }
}
