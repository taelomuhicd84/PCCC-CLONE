// Cửa sổ "Bóc khối lượng" không chặn AutoCAD (lệnh PCCC_KHOILUONG mở bằng TT_GoiUi): 5 thẻ Khối lượng, Gán block, Block mẫu, Layer, Quy ước.
// Không xử lý bản vẽ ở đây: đọc, tính lại qua hàm Lenh.KL_*; việc phải chọn trên bản vẽ thì gửi lệnh bằng GiaoDien.GuiLenh. C# 5.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using TKPCCC.TinhToan;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace TKPCCC.KhoiLuong
{
    /// Một thẻ của cửa sổ. Nap dựng lại từ phiên (null = bản vẽ chưa bóc); cửa sổ chỉ gọi khi thẻ đang hiện.
    public abstract class TheKl : UserControl
    {
        protected readonly CuaSoKhoiLuong Cs;
        protected TheKl(CuaSoKhoiLuong cs) { Cs = cs; Dock = DockStyle.Fill; BackColor = GiaoDien.Nen; }
        public abstract void Nap(PhienKl p);
    }

    public class CuaSoKhoiLuong : Form
    {
        internal const string TIEU_DE = "TKPCCC — Bóc khối lượng";
        internal static readonly Color NEN_DOAN = Color.FromArgb(255, 204, 153), NEN_GO = Color.FromArgb(255, 240, 140);
        static readonly string[] KHOA_THE = { "khoiluong", "block", "mau", "layer", "quyuoc" };

        static CuaSoKhoiLuong the;
        readonly TabControl tab = new TabControl();
        readonly TheKl[] trang;
        readonly bool[] cu; // thẻ còn hiện số của phiên trước: nạp lại lúc mở tới
        readonly Label cau = new Label();
        bool dangBoc;

        /// Phiên đang hiện trên cửa sổ; null = bản vẽ đang mở chưa bóc.
        internal PhienKl Phien { get; private set; }

        /// tenThe: một trong KHOA_THE; null hoặc "" = giữ thẻ đang mở.
        public static void Mo(string tenThe)
        {
            bool moi = the == null || the.IsDisposed;
            if (moi) the = new CuaSoKhoiLuong();
            int i = Array.IndexOf(KHOA_THE, (tenThe ?? "").ToLowerInvariant());
            if (i >= 0) the.tab.SelectedIndex = i;
            the.NapHet();
            if (moi || !the.Visible) AcApp.ShowModelessDialog(the);
            if (the.WindowState == FormWindowState.Minimized) the.WindowState = FormWindowState.Normal;
            the.Activate();
        }

        CuaSoKhoiLuong()
        {
            Text = "Bóc khối lượng";
            Size = new Size(1280, 780); MinimumSize = new Size(900, 540); StartPosition = FormStartPosition.CenterScreen; ShowInTaskbar = false;
            Font = GiaoDien.Chu; BackColor = GiaoDien.Nen; ForeColor = GiaoDien.ChuDam;

            trang = new TheKl[] { new TheKhoiLuong(this), new TheGanBlock(this), new TheBlockMau(this), new TheLayer(this), new TheQuyUoc(this) };
            cu = new bool[trang.Length];
            string[] ten = { "Khối lượng", "Gán block", "Block mẫu", "Layer", "Quy ước" };
            tab.Dock = DockStyle.Fill;
            for (int i = 0; i < trang.Length; i++) { TabPage p = CuaSoTinhToan.The(ten[i]); p.Controls.Add(trang[i]); tab.TabPages.Add(p); }
            tab.SelectedIndex = 0; // chưa có cửa sổ thật thì đang là -1
            tab.SelectedIndexChanged += delegate { GiaoDien.An(NapThe); };

            Panel chan = new Panel(); chan.Dock = DockStyle.Bottom; chan.Height = 40; chan.Padding = new Padding(6, 4, 6, 4);
            cau.Dock = DockStyle.Fill; cau.TextAlign = ContentAlignment.MiddleLeft; cau.AutoEllipsis = true; cau.Padding = new Padding(8, 0, 0, 0);
            chan.Controls.Add(cau);
            chan.Controls.Add(ChuGiai("Vàng: số bạn sửa", NEN_GO));
            chan.Controls.Add(ChuGiai("Cam: máy đoán, cần xem", NEN_DOAN));
            Controls.Add(tab); Controls.Add(chan);

            Deactivate += delegate { Validate(); }; // sang AutoCAD khi ô còn đang gõ: ghi số đó trước
            Activated += delegate { TheoBanVe(); };
            // đổi bản vẽ mà chưa bấm vào cửa sổ: hiện ngay số của bản vẽ đó, không để số bản cũ nằm cạnh bản mới
            Autodesk.AutoCAD.ApplicationServices.DocumentCollectionEventHandler doi = delegate { if (IsHandleCreated) BeginInvoke((MethodInvoker)TheoBanVe); };
            AcApp.DocumentManager.DocumentActivated += doi;
            GiaoDien.DangMo.Add(this);
            FormClosed += delegate { AcApp.DocumentManager.DocumentActivated -= doi; GiaoDien.DangMo.Remove(this); };
        }

        static Label ChuGiai(string chu, Color nen)
        {
            Label l = new Label(); l.Text = chu; l.BackColor = nen; l.ForeColor = Color.Black; l.Dock = DockStyle.Left; l.TextAlign = ContentAlignment.MiddleCenter;
            l.Width = TextRenderer.MeasureText(chu, GiaoDien.Chu).Width + 16;
            return l;
        }

        void TheoBanVe() { if (PhienBanVe() != Phien || tab.SelectedIndex == 0 && PhienCu()) NapHet(); }

        // Gọi trong sự kiện Activated: lỗi mà hiện hộp thoại thì đóng hộp lại Activated, lặp mãi.
        static PhienKl PhienBanVe()
        {
            try { return Lenh.KL_Phien(); }
            catch (Exception) { return null; }
        }

        /// Phiên tự nhớ nó quét theo bảng gán nào, nên đổi gán ở bản vẽ khác hay bằng lệnh gõ tay cũng biết. Không đọc được dữ liệu thì để hàm bóc báo lỗi.
        static bool PhienCu()
        {
            try { return Lenh.KL_PhienCu(); }
            catch (Exception) { return false; }
        }

        /// Đọc lại phiên của bản vẽ đang mở, nạp thẻ đang hiện; thẻ khác nạp khi mở tới.
        internal void NapHet()
        {
            try { Lenh.KL_TinhMoi(); } catch (Exception) { } // thiếu file dữ liệu: thẻ tự báo khi nạp
            Phien = PhienBanVe();
            Text = "Bóc khối lượng" + (Phien == null || Phien.BanVe == "" ? "" : " — " + Phien.BanVe);
            for (int i = 0; i < cu.Length; i++) cu[i] = true;
            Bao(Phien == null ? "Bản vẽ này chưa bóc: bấm Chọn vùng hoặc Bóc lại ở thẻ Khối lượng." : "", false);
            NapThe();
        }

        void NapThe()
        {
            int i = tab.SelectedIndex;
            if (i == 0 && !dangBoc && PhienCu()) { BocLai(); return; }
            if (!cu[i]) return;
            cu[i] = false;
            trang[i].Nap(Phien);
        }

        /// Vừa sửa gán, block, layer: thẻ Khối lượng phải quét lại bản vẽ mới đúng.
        internal void DaSua(string daLam)
        {
            Lenh.KL_DanhDauCu();
            Bao(daLam + (Phien != null ? " Mở thẻ Khối lượng là máy tự bóc lại." : ""), false);
        }

        /// Vừa sửa quy ước, cao độ: tính lại từ số đã quét là đủ.
        internal void DaSuaSo(string daLam)
        {
            if (Phien != null) { Lenh.KL_TinhLai(); cu[0] = true; }
            Bao(daLam + (Phien != null ? " Khối lượng đã tính lại." : ""), false);
            Luu();
        }

        /// Cất phần người dùng gõ vào bản vẽ, gọi sau mỗi lần sửa.
        internal void Luu()
        {
            string loi = Lenh.KL_LuuSua();
            if (loi != "") Bao("Chưa cất được phần bạn gõ vào bản vẽ (đóng bản vẽ là mất): " + loi, true);
        }

        /// Phiên cũ thì bóc lại; false = không bóc lại được, đừng dùng số đang có.
        internal bool SoMoi() { return !PhienCu() || BocLai(); }

        internal bool BocLai()
        {
            string loi;
            Cursor = Cursors.WaitCursor; dangBoc = true;
            try { loi = Lenh.KL_BocLai(); NapHet(); }
            finally { Cursor = Cursors.Default; dangBoc = false; }
            if (loi != "") Bao("Chưa bóc lại được: " + loi, true);
            else if (Phien != null) Bao("Đã bóc lại, " + Phien.Dong.Count(d => !d.An) + " dòng.", false);
            return loi == "";
        }

        internal void Bao(string chu, bool loi)
        {
            cau.Text = chu;
            cau.ForeColor = loi ? GiaoDien.Do : GiaoDien.ChuDam;
            cau.Font = loi ? GiaoDien.Dam : GiaoDien.Chu;
        }

        /// Lệnh phải chọn, bấm điểm trên bản vẽ: cất cửa sổ tới lúc lệnh xong hoặc huỷ.
        internal void Gui(string lenh, string tenLenh, string daXong)
        {
            if (AcApp.DocumentManager.MdiActiveDocument == null) { MessageBox.Show("Chưa mở bản vẽ nào trong AutoCAD.", TIEU_DE); return; }
            Hide();
            GiaoDien.GuiLenh(lenh, tenLenh, delegate
            {
                if (IsDisposed) return;
                if (!Visible) Show();
                NapHet();
                if (daXong != "") DaSua(daXong);
            });
        }

        internal void Xem(List<string> handle)
        {
            if (handle.Count == 0) { Bao("Dòng này không có đối tượng trên bản vẽ (suy ra hoặc gõ tay).", false); return; }
            int n = Lenh.KL_ChonVaPhong(handle);
            Bao(n == 0 ? "Đối tượng của dòng này không còn trên bản vẽ: bấm Bóc lại." : "Đã chọn và phóng tới " + n + " đối tượng trên bản vẽ.", n == 0);
        }

        /// Kết quả hàm Lenh.KL_*: "" = xong, khác "" = câu lỗi. Trả true khi xong.
        internal bool Duoc(string loi)
        {
            if (loi != "") Bao(loi, true);
            return loi == "";
        }

        // ---------- mảnh dùng chung của các thẻ ----------

        internal static Button Nut(FlowLayoutPanel p, string chu, Action viec)
        {
            Button b = new Button(); b.Text = chu; b.AutoSize = true; b.Height = 28;
            b.Click += delegate { GiaoDien.An(viec); };
            p.Controls.Add(b);
            return b;
        }

        internal static ComboBox HopChon(FlowLayoutPanel p, int rong, Action doi, params string[] muc)
        {
            ComboBox c = new ComboBox(); c.DropDownStyle = ComboBoxStyle.DropDownList; c.Width = rong; c.Margin = new Padding(10, 5, 3, 3);
            c.BackColor = GiaoDien.The; c.ForeColor = GiaoDien.ChuDam; c.FlatStyle = FlatStyle.Flat;
            c.Items.AddRange(muc); if (muc.Length > 0) c.SelectedIndex = 0;
            c.SelectedIndexChanged += delegate { GiaoDien.An(doi); };
            p.Controls.Add(c);
            return c;
        }

        internal static TextBox OTim(FlowLayoutPanel p, Action doi)
        {
            TextBox o = new TextBox(); Panel k = GiaoDien.OTim(o, "Tìm, không cần dấu"); k.Dock = DockStyle.None; k.Width = 210; k.Margin = new Padding(3, 0, 3, 0);
            o.TextChanged += delegate { GiaoDien.An(doi); };
            p.Controls.Add(k);
            return o;
        }

        internal static bool Khop(string tim, params string[] chu)
        {
            string k = ChuVn.BoDau(tim).Trim().ToLowerInvariant();
            return k == "" || ChuVn.BoDau(string.Join(" ", chu)).ToLowerInvariant().Contains(k);
        }

        internal static DataGridView Luoi(int caoDong)
        {
            DataGridView g = GiaoDien.Bang();
            g.RowTemplate.Height = caoDong; g.ColumnHeadersHeight = 30; g.ShowCellToolTips = true;
            g.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            return g;
        }

        internal static DataGridViewColumn Cot(DataGridView g, string khoa, string ten, int rong, bool giua, bool sua)
        {
            DataGridViewColumn c = GiaoDien.Cot(ten, rong, giua); c.Name = khoa; c.ReadOnly = !sua;
            g.Columns.Add(c);
            return c;
        }

        /// Cột co giãn theo bề rộng còn lại của lưới.
        internal static void Gian(DataGridViewColumn c, int nhoNhat) { c.MinimumWidth = nhoNhat; c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }

        internal static void CotXem(DataGridView g, Func<DataGridViewRow, List<string>> handle, CuaSoKhoiLuong cs)
        {
            DataGridViewButtonColumn c = new DataGridViewButtonColumn(); c.Name = "xem"; c.HeaderText = "Xem"; c.Text = "Xem"; c.UseColumnTextForButtonValue = true;
            c.Width = 52; c.FlatStyle = FlatStyle.Flat; c.SortMode = DataGridViewColumnSortMode.NotSortable; c.ToolTipText = "Chọn và phóng tới đối tượng trên bản vẽ";
            g.Columns.Add(c);
            g.CellContentClick += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0 && g.Columns[e.ColumnIndex].Name == "xem" && g.Rows[e.RowIndex].Cells["xem"] is DataGridViewButtonCell) GiaoDien.An(delegate { cs.Xem(handle(g.Rows[e.RowIndex])); });
            };
        }

        internal static void CotAnh(DataGridView g)
        {
            DataGridViewImageColumn c = new DataGridViewImageColumn(); c.Name = "anh"; c.HeaderText = "Ảnh"; c.Width = 64; c.ImageLayout = DataGridViewImageCellLayout.Zoom;
            c.DefaultCellStyle.NullValue = null; c.DefaultCellStyle.Padding = new Padding(4);
            c.DefaultCellStyle.BackColor = c.DefaultCellStyle.SelectionBackColor = GiaoDien.The; // ảnh nền trong suốt, nét vẽ hợp nền
            g.Columns.Add(c);
        }

        /// Đọc qua bộ nhớ để không giữ khoá file; không có hoặc hỏng thì ô trống.
        internal static Image DocAnh(string f)
        {
            try
            {
                if (string.IsNullOrEmpty(f) || !File.Exists(f)) return null;
                using (MemoryStream m = new MemoryStream(File.ReadAllBytes(f))) using (Image i = Image.FromStream(m)) return new Bitmap(i);
            }
            catch (Exception) { return null; }
        }

        internal static string O(DataGridViewRow r, string cot) { return Convert.ToString(r.Cells[cot].Value ?? "").Trim(); }

        /// Tô nền ô hoặc dòng; đang chọn thì đậm hơn chứ không mất màu. Color.Empty = trở về màu của lưới.
        internal static void To(DataGridViewCellStyle s, Color nen)
        {
            s.BackColor = nen;
            s.SelectionBackColor = nen.IsEmpty ? nen : Color.FromArgb(nen.R * 85 / 100, nen.G * 85 / 100, nen.B * 85 / 100);
            s.ForeColor = s.SelectionForeColor = nen.IsEmpty ? nen : Color.Black;
        }

        /// Đọc ô số không âm. Sai thì báo ở chân cửa sổ, nơi gọi trả ô về số cũ.
        internal bool DocSo(string chu, string dvt, out double x)
        {
            string loi;
            x = SoVn.DocO(chu, dvt, out loi);
            if (loi == "" && x < 0) loi = "\"" + chu + "\" là số âm";
            if (loi != "") Bao(loi + ". Giữ số cũ.", true);
            return loi == "";
        }

        /// Hộp chọn mã vật tư (BangChonVatTu). them: dòng đặt đầu bảng. Trả null khi đóng hộp.
        internal static string ChonMa(string tieuDe, Func<VatTuKl, bool> loc, string chuLoc, params VatTu[] them)
        {
            List<VatTu> ds = them.ToList();
            foreach (VatTuKl v in Lenh.KL_DuLieu().VatTu.Values.Where(loc)) ds.Add(new VatTu { ma = v.Ma, ten = v.Ten, dvt = v.Dvt, he = v.He, loai = v.Loai });
            VatTu c = BangChonVatTu.Chon(tieuDe, ds, chuLoc);
            return c == null ? null : c.ma;
        }

        /// "Đầu báo khói (BC_KHOI)"; mã không có trong danh mục thì in mã.
        internal static string TenMa(BoDuLieu d, string ma)
        {
            VatTuKl v = d.Tim(ma);
            return ma == "" ? "" : v == null ? ma : v.Ten + " (" + v.Ma + ")";
        }
    }
}
