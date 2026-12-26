// Trang 18 · Âm thanh còi, chuông, loa của cửa sổ Tính toán PCCC. Trái: lưới Thiết bị, Phòng, Từng cái, Tham số; phải: Kết quả, Bản đồ màu (cửa sổ hẹp thì gộp thành một bộ thẻ).
// Tính lại ngay sau mỗi ô sửa; ảnh bản đồ chỉ dựng khi thẻ của nó đang mở. Số liệu ở PhienAmThanh, bản đồ ở BanDoAt, lệnh ở cad/LenhAmThanh.cs. C# 5.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using TKPCCC.TinhToan.MoPhong;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC.TinhToan.AmThanh
{
    public class TrangAmThanh : UserControl, ITrangTinh
    {
        const int TB_TEN = 0, TB_SL = 1, TB_MAU = 2, TB_DB = 3, TB_R = 4, TB_NAC = 5, TB_P = 6, TB_CAO = 7, TB_GAN = 8;
        const int P_TEN = 0, P_COI = 1, P_LOA = 2, P_LOAI = 3, P_ON = 4, P_NGU = 5, P_TRAN = 6, P_KIEM = 7;
        const int C_NHAN = 0, C_TEN = 1, C_PHONG = 2, C_CAO = 3, C_P = 4, C_TT = 5;
        const string TIEU_DE = "TKPCCC — Âm thanh báo cháy", N_QUET = "Quét bản vẽ", N_DE_XUAT = "Đề xuất thêm thiết bị", N_VE = "Vẽ kết quả", TU_NHAP = "(tự nhập số)", TU = "Tự: ";
        static readonly Color NEN_LOI = Color.FromArgb(255, 170, 170), NEN_THIEU = Color.FromArgb(255, 204, 153), NEN_TU = Color.FromArgb(222, 222, 222),   // cùng màu với LuoiThamSo
            NEN_DAT = Color.FromArgb(198, 239, 206), NEN_CB = Color.FromArgb(255, 235, 156), NEN_KD = Color.FromArgb(255, 199, 206);

        readonly DataGridView gTb, gPhong, gCai;
        readonly LuoiThamSo luoi = new LuoiThamSo();
        readonly LuoiKetQua luoiKq = new LuoiKetQua();
        readonly SplitContainer chia = new SplitContainer();
        readonly TabControl trai = new TabControl(), phai = new TabControl();
        readonly TabPage tKq = CuaSoTinhToan.The("Kết quả"), tBanDo = CuaSoTinhToan.The("Bản đồ màu");
        readonly ComboBox cbDeXuat = Chon(105, "Hệ: tự chọn", "Còi, chuông", "Loa"), cbHe = Chon(100, "Còi, chuông", "Loa"), cbMb = Chon(110);
        readonly KhungAnh khung = new KhungAnh();
        readonly Label mucKl = new Label(), soHe = new Label();
        readonly TextBox cau = new TextBox();
        readonly string fileMd = CuaSoTinhToan.FileTriThuc("18");
        readonly List<string> deXuat = new List<string>();     // việc của lần Đề xuất gần nhất, hết hạn khi sửa ô hoặc quét lại
        KqAmThanh kq, kqBanDo;                                  // kqBanDo, heBanDo, anhDang: bản đồ đang hiện dựng từ đâu
        HeAm heBanDo; int anhDang = -1;
        List<BanDoMp> banDo = new List<BanDoMp>();
        bool dangNap, banVeKhac;
        string nhac = "";                                       // Lenh.TT_AtTin của lệnh vừa gọi

        public TrangAmThanh()
        {
            Dock = DockStyle.Fill;
            FlowLayoutPanel nut = CuaSoTinhToan.Dai(
                Nut(N_QUET, delegate { GuiLenh("PCCC_TT_AMTHANH"); }),
                Nut(N_DE_XUAT, DeXuat), cbDeXuat,
                Nut(N_VE, delegate { if (Du()) GuiLenh("PCCC_TT_AMTHANH_VE"); }),
                Nut("Thuyết minh", ThuyetMinh),
                Nut("?", delegate { CuaSoTroGiup.Mo(fileMd, null, PhienAmThanh.TEN); }));
            foreach (Label l in new Label[] { mucKl, soHe }) { l.AutoSize = true; l.Font = GiaoDien.Dam; l.Padding = new Padding(6, 4, 6, 4); l.Margin = new Padding(3); }
            mucKl.ForeColor = Color.Black;
            cau.Multiline = cau.ReadOnly = true;
            cau.ScrollBars = ScrollBars.Vertical;
            cau.Dock = DockStyle.Top;
            cau.Font = GiaoDien.Chu;
            cau.BackColor = GiaoDien.The; cau.ForeColor = GiaoDien.ChuDam;

            string[] ma = PhienAmThanh.MA_LUOI;
            gTb = Luoi(ma[0], "Bảng thiết bị", SuaTb, Cot("Thiết bị", 110, null, false), Cot("SL", 30, null, true), CotChon("Mẫu của hãng", 112, null), Cot("Mức âm (dB)", 42, ma[1], true), Cot("Đo cách (m)", 42, ma[2], true),
                Cot("Nấc loa (W)", 56, ma[3], true), Cot("Đang dùng (W)", 46, ma[4], true), Cot("Cao lắp (m)", 50, ma[5], true), CotChon("Gắn", 68, ma[6]));
            ((DataGridViewComboBoxColumn)gTb.Columns[TB_GAN]).Items.AddRange("Tường", "Trần");
            gPhong = Luoi(ma[7], "Bảng phòng", SuaPhong, Cot("Phòng", 116, null, false), Cot("Còi, chuông (dBA)", 80, null, true), Cot("Loa (dBA)", 80, null, true), CotChon("Loại phòng", 116, ma[8]),
                Cot("Ồn nền (dBA)", 44, ma[9], true), CotDau("Phòng ngủ", 46, ma[10]), Cot("Cao trần (m)", 40, ma[11], true), CotDau("Kiểm", 40, ma[12]));
            gCai = Luoi(ma[0], "Từng thiết bị", SuaCai, Cot("Số hiệu", 52, null, true), Cot("Thiết bị", 150, null, false), Cot("Phòng", 150, null, false), Cot("Cao lắp (m)", 60, ma[5], true), Cot("Công suất (W)", 66, ma[4], true), Cot("Trên bản vẽ", 82, null, true));
            foreach (DataGridViewColumn c in new DataGridViewColumn[] { gTb.Columns[TB_DB], gTb.Columns[TB_R], gTb.Columns[TB_NAC], gTb.Columns[TB_P], gTb.Columns[TB_CAO], gPhong.Columns[P_ON], gPhong.Columns[P_TRAN], gCai.Columns[C_CAO], gCai.Columns[C_P] }) c.ReadOnly = false;
            foreach (DataGridViewColumn c in new DataGridViewColumn[] { gTb.Columns[TB_TEN], gPhong.Columns[P_TEN], gCai.Columns[C_PHONG] }) { c.MinimumWidth = c.Width; c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }

            luoi.FileMd = fileMd;
            luoi.DaSua += delegate { deXuat.Clear(); Hien(); };

            khung.Dock = DockStyle.Fill;
            FlowLayoutPanel dai = CuaSoTinhToan.Dai(cbMb, cbHe, Nut("+", delegate { khung.Phong(1.4f); }), Nut("−", delegate { khung.Phong(1 / 1.4f); }), Nut("Vừa khung", delegate { khung.Vua(); }));
            foreach (Control c in dai.Controls) if (c.Text.Length == 1) c.MinimumSize = new Size(28, 28);
            tBanDo.Controls.Add(khung);
            tBanDo.Controls.Add(dai);
            cbMb.SelectedIndexChanged += delegate { if (!dangNap) GiaoDien.An(VeBanDo); };
            cbHe.SelectedIndexChanged += delegate { if (!dangNap) GiaoDien.An(VeBanDo); };

            tKq.Controls.Add(luoiKq);
            trai.Dock = phai.Dock = chia.Dock = DockStyle.Fill;
            trai.TabPages.AddRange(new TabPage[] { The("Thiết bị", gTb), The("Phòng", gPhong), The("Từng cái", gCai), The("Tham số", luoi) });
            phai.TabPages.AddRange(new TabPage[] { tKq, tBanDo });
            trai.SelectedIndexChanged += delegate { GiaoDien.An(VeBanDo); };
            phai.SelectedIndexChanged += delegate { GiaoDien.An(VeBanDo); };
            chia.Panel1.Controls.Add(trai);
            chia.Panel2.Controls.Add(phai);
            Controls.AddRange(new Control[] { chia, cau, CuaSoTinhToan.Dai(mucKl, soHe), nut });
            Resize += delegate { cau.Height = Math.Max(56, Math.Min(120, Height / 6)); XepThe(Width < 800); };
            Load += delegate { DatChia(); };
        }

        // ---------- dựng khung ----------

        static Button Nut(string chu, Action viec)
        {
            Button b = new Button();
            b.Text = chu;
            b.AutoSize = true; b.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            b.MinimumSize = new Size(0, 28);
            b.Click += delegate { GiaoDien.An(viec); };
            return b;
        }

        static ComboBox Chon(int rong, params string[] muc)
        {
            ComboBox c = new ComboBox();
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.BackColor = GiaoDien.The; c.ForeColor = GiaoDien.ChuDam; c.FlatStyle = FlatStyle.Flat;
            c.Width = rong; c.Margin = new Padding(3, 5, 3, 3);
            c.Items.AddRange(muc);
            if (muc.Length > 0) c.SelectedIndex = 0;
            return c;
        }

        static TabPage The(string ten, Control c) { TabPage p = CuaSoTinhToan.The(ten); p.Controls.Add(c); return p; }

        // Tag của cột = neo nút ? khi bấm tiêu đề cột; null = cả bảng
        static DataGridViewColumn Cot(string ten, int rong, string neo, bool giua) { DataGridViewColumn c = GiaoDien.Cot(ten, rong, giua); c.Tag = neo; return c; }
        static DataGridViewColumn CotChon(string ten, int rong, string neo) { return new DataGridViewComboBoxColumn { HeaderText = ten, Width = rong, Tag = neo, FlatStyle = FlatStyle.Flat, DropDownWidth = 260, SortMode = DataGridViewColumnSortMode.NotSortable }; }
        static DataGridViewColumn CotDau(string ten, int rong, string neo) { return new DataGridViewCheckBoxColumn { HeaderText = ten, Width = rong, Tag = neo, SortMode = DataGridViewColumnSortMode.NotSortable }; }

        /// Lưới sửa được, có nút ? mỗi dòng và ở tiêu đề cột. sua(hàng, cột) chỉ ghi vào phiên; vẽ lại, tính lại chạy ngay sau đó, ngoài sự kiện của lưới.
        DataGridView Luoi(string neo, string ten, Action<DataGridViewRow, int> sua, params DataGridViewColumn[] cot)
        {
            DataGridView g = GiaoDien.Bang();
            g.SelectionMode = DataGridViewSelectionMode.CellSelect;
            g.EditMode = DataGridViewEditMode.EditOnEnter;
            LuoiThamSo.ChanLan(g);
            g.ShowCellToolTips = true;
            g.ColumnHeadersHeight = 3 * GiaoDien.Dam.Height + 4;
            g.ColumnHeadersDefaultCellStyle.Padding = Padding.Empty;
            g.DefaultCellStyle.Padding = new Padding(2, 0, 2, 0);
            g.Columns.AddRange(cot);
            g.Columns.Add(LuoiThamSo.CotHoi());
            g.Columns["CotHoi"].Width = 26;
            g.CurrentCellDirtyStateChanged += delegate { if (g.IsCurrentCellDirty && !(g.CurrentCell is DataGridViewTextBoxCell)) g.CommitEdit(DataGridViewDataErrorContexts.Commit); };
            DataGridViewCellEventHandler xong = delegate(object s, DataGridViewCellEventArgs e)
            {
                if (dangNap || e.RowIndex < 0) return;
                GiaoDien.An(delegate
                {
                    sua(g.Rows[e.RowIndex], e.ColumnIndex);
                    BeginInvoke((MethodInvoker)delegate { if (!IsDisposed) GiaoDien.An(Hien); });
                });
            };
            g.CellEndEdit += delegate(object s, DataGridViewCellEventArgs e) { if (KhacPhien(g, e)) xong(s, e); };
            g.CellValueChanged += delegate(object s, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0 && !(g.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewTextBoxCell)) xong(s, e); };
            g.DataError += delegate(object s, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; };
            g.CellContentClick += delegate(object s, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0 && g.Columns[e.ColumnIndex].Name == "CotHoi") GiaoDien.An(delegate { LuoiThamSo.NutHoi(fileMd, neo, ten); }); };
            g.ColumnHeaderMouseClick += delegate(object s, DataGridViewCellMouseEventArgs e) { GiaoDien.An(delegate { LuoiThamSo.NutHoi(fileMd, (string)g.Columns[e.ColumnIndex].Tag ?? neo, ten + ": " + g.Columns[e.ColumnIndex].HeaderText); }); };
            return g;
        }

        // EditOnEnter: chỉ bấm lướt qua ô chữ cũng ra CellEndEdit
        bool KhacPhien(DataGridView g, DataGridViewCellEventArgs e)
        {
            if (dangNap || e.RowIndex < 0 || !(g.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewTextBoxCell)) return false;
            object t = g.Rows[e.RowIndex].Tag;
            string[] o = t is LoaiTbAm ? OTb((LoaiTbAm)t) : t is PhongAm ? OPhong((PhongAm)t) : OCai((NguonAm)t);
            return O(g.Rows[e.RowIndex], e.ColumnIndex) != o[e.ColumnIndex];
        }

        static string O(DataGridViewRow r, int c) { return Convert.ToString(r.Cells[c].Value ?? "").Trim(); }

        /// Cửa sổ hẹp: hai nửa chật quá, dồn Kết quả và Bản đồ sang bộ thẻ bên trái.
        void XepThe(bool hep)
        {
            if (hep == chia.Panel2Collapsed) return;
            TabControl tu = hep ? phai : trai, toi = hep ? trai : phai;
            foreach (TabPage p in new TabPage[] { tKq, tBanDo }) { tu.TabPages.Remove(p); toi.TabPages.Add(p); }
            chia.Panel2Collapsed = hep;
            DatChia();
        }
        void DatChia() { if (!chia.Panel2Collapsed && chia.Width > 600) chia.SplitterDistance = chia.Width * 62 / 100; }

        // ---------- lưới: nạp, tô màu, đọc ----------

        public void MoLai()
        {
            deXuat.Clear();
            if (PhienAmThanh.CoHe(HeAm.Loa) != PhienAmThanh.CoHe(HeAm.Coi)) DatHe(PhienAmThanh.CoHe(HeAm.Loa) ? HeAm.Loa : HeAm.Coi);
            luoi.Nap(PhienAmThanh.DamBaoThamSo());
            Hien();
        }

        /// Hàng của đúng các đối tượng ds: còn y nguyên thì chỉ vẽ lại ô, không dựng lại lưới dưới tay người đang gõ.
        void Nap(DataGridView g, IEnumerable<object> doiTuong, Action<DataGridViewRow> tao, Action<DataGridViewRow> ve)
        {
            List<object> ds = doiTuong.ToList();
            dangNap = true;
            try
            {
                if (g.Rows.Count != ds.Count || !g.Rows.Cast<DataGridViewRow>().Select(r => r.Tag).SequenceEqual(ds))
                {
                    if (g.IsCurrentCellInEditMode) g.CancelEdit();
                    g.Rows.Clear();
                    foreach (object o in ds) { DataGridViewRow r = g.Rows[g.Rows.Add()]; r.Tag = o; tao(r); }
                }
                foreach (DataGridViewRow r in g.Rows) ve(r);
                if (g.IsCurrentCellInEditMode && !g.IsCurrentCellDirty) g.RefreshEdit();    // ô kế đã mở sẵn trước khi số tự động của nó đổi
            }
            finally { dangNap = false; }
        }

        static void To(DataGridViewCell o, Color nen, string giai)
        {
            o.Style.BackColor = nen;
            o.Style.ForeColor = nen.IsEmpty ? Color.Empty : Color.Black;
            o.ToolTipText = giai;
        }

        /// Đỏ = không đọc được hoặc ngoài miền; cam = thiếu; xám = số plugin tự lấy; trắng = số người dùng.
        static void ToSo(DataGridViewCell o, string go, string dv, double min, double max, bool batBuoc, bool tuDong, string giai)
        {
            string loi; double x = SoVn.DocO(go, dv, out loi);
            if (loi.Length == 0 && !double.IsNaN(x) && !(x >= min && x <= max)) loi = "ngoài miền " + SoVn.VietGon(min, 3) + " – " + SoVn.VietGon(max, 3) + " " + dv;
            To(o, loi.Length > 0 ? NEN_LOI : batBuoc && double.IsNaN(x) ? NEN_THIEU : tuDong ? NEN_TU : Color.Empty, loi.Length > 0 ? loi : giai);
        }

        // --- thiết bị theo mã ---

        static bool Loa(LoaiTbAm t) { return t.He == HeAm.Loa; }
        static MauAm MauCua(LoaiTbAm t) { return PhienAmThanh.ThuVien(t.He).Find(m => m.Ma == t.Mau && t.Db == SoVn.VietGon(m.Db, 3) && t.R == SoVn.VietGon(m.R, 3)); }
        static List<NguonAm> Cai(LoaiTbAm t) { return PhienAmThanh.Mb.SelectMany(m => m.Nguon).Where(g => g.Ma == t.Ma).ToList(); }
        static string[] OTb(LoaiTbAm t)
        {
            MauAm m = MauCua(t); bool loa = Loa(t);
            return new string[] { t.Ten, Cai(t).Count.ToString(), m == null ? TU_NHAP : m.Ten, t.Db, loa ? "1" : t.R, loa ? t.Nac : "—", loa ? t.CongSuat : "—", t.GanTran && t.Cao.Trim().Length == 0 ? "ở trần" : t.Cao, t.Gan };
        }

        void NapTb()
        {
            // chưa quét thì chưa tạo dòng: lần quét chỉ báo "lấy sẵn mẫu..." cho mã phiên chưa có
            if (PhienAmThanh.Mb.Count > 0) foreach (string ma in new string[] { "AT_DX_COI", "AT_DX_LOA" }) PhienAmThanh.DamBaoLoai(PhienAmThanh.Tim(PhienAmThanh.DamBaoThamSo(), ma).GiaTri);
            Nap(gTb, PhienAmThanh.Loai.Where(t => DeDeXuat(t) || Cai(t).Count > 0).OrderBy(t => t.He).Cast<object>(), delegate(DataGridViewRow r)
            {
                LoaiTbAm t = (LoaiTbAm)r.Tag;
                DataGridViewComboBoxCell c = (DataGridViewComboBoxCell)r.Cells[TB_MAU];
                c.Items.Add(TU_NHAP);
                foreach (MauAm m in PhienAmThanh.ThuVien(t.He)) c.Items.Add(m.Ten);
                foreach (int k in Loa(t) ? new int[] { TB_R } : new int[] { TB_NAC, TB_P }) r.Cells[k].ReadOnly = true;
            }, VeTb);
        }
        static bool DeDeXuat(LoaiTbAm t) { return PhienAmThanh.Tim(PhienAmThanh.Ts, Loa(t) ? "AT_DX_LOA" : "AT_DX_COI").GiaTri == t.Ma; }

        static void VeTb(DataGridViewRow r)
        {
            LoaiTbAm t = (LoaiTbAm)r.Tag; bool loa = Loa(t); string[] o = OTb(t); MauAm m = MauCua(t); List<string> loi = new List<string>();
            for (int c = 0; c < o.Length; c++) if (!Equals(r.Cells[c].Value, o[c])) r.Cells[c].Value = o[c];
            r.Cells[TB_TEN].ToolTipText = t.Ten + " (" + t.Ma + ")" + (DeDeXuat(t) ? ": dùng khi đề xuất thêm thiết bị (đổi ở thẻ Tham số)" : "");
            int dx = Cai(t).Count(ChuaVe);
            r.Cells[TB_SL].ToolTipText = dx > 0 ? "trong đó " + dx + " cái đề xuất, chưa vẽ" : "";
            r.Cells[TB_MAU].ToolTipText = m == null ? "Số bạn tự nhập" : m.Loai + ", số của hãng: " + m.Nguon + (m.GhiChu.Length > 0 ? "\n" + m.GhiChu : "");
            ToSo(r.Cells[TB_DB], t.Db, "dB", 40, 140, true, false, loa ? "Độ nhạy: 1 W, đo cách 1 m" : "Mức âm của hãng, đo ở khoảng cách cột bên");
            if (!loa) ToSo(r.Cells[TB_R], t.R, "m", 0.1, 30, true, false, "Hãng đo mức âm ở cách bao nhiêu mét");
            else
            {
                To(r.Cells[TB_R], NEN_TU, "Loa: độ nhạy luôn lấy ở 1 m");
                PhienAmThanh.DocNac(t.Nac, "", loi);
                To(r.Cells[TB_NAC], loi.Count > 0 ? NEN_LOI : Color.Empty, loi.Count > 0 ? loi[0].TrimStart(',', ' ') : "Các nấc của hãng, cách nhau dấu ;");
                ToSo(r.Cells[TB_P], t.CongSuat, "W", 0.1, 1000, true, false, "Nấc đang đấu; sửa riêng từng loa ở thẻ Từng cái");
            }
            ToSo(r.Cells[TB_CAO], t.Cao, "m", 0.3, 50, !t.GanTran, t.GanTran && t.Cao.Trim().Length == 0, t.GanTran ? "Trống = cao trần của phòng" : "Từ sàn tới đỉnh thiết bị");
        }

        void SuaTb(DataGridViewRow r, int cot)
        {
            LoaiTbAm t = (LoaiTbAm)r.Tag; string v = O(r, cot);
            if (cot == TB_MAU)
            {
                MauAm m = PhienAmThanh.ThuVien(t.He).Find(x => x.Ten == v);
                if (m == null) t.Mau = ""; else PhienAmThanh.DatMau(t, m.Ma);
            }
            else if (cot == TB_DB) t.Db = v;
            else if (cot == TB_R) t.R = v;
            else if (cot == TB_NAC) t.Nac = v;
            else if (cot == TB_P) t.CongSuat = v;
            else if (cot == TB_CAO) t.Cao = v;
            else if (cot == TB_GAN) PhienAmThanh.DatGan(t, v);
            PhienAmThanh.LuuY.RemoveAll(s => s.StartsWith(t.Ma + ":", StringComparison.Ordinal));   // câu "lấy sẵn mẫu..." của mã này hết đúng
            deXuat.Clear();
        }

        // --- phòng ---

        static ThamSo Ts(string ma) { return PhienAmThanh.Tim(PhienAmThanh.DamBaoThamSo(), ma); }
        static string TenLoai(PhongAm p) { return (p.Loai.Length == 0 ? TU : "") + PhienAmThanh.LoaiCua(p).Ten; }
        static string[] OPhong(PhongAm p)
        {
            return new string[] { p.Nhan, null, null, TenLoai(p), p.OnNen.Trim().Length > 0 ? p.OnNen : Ts("AT_ON_" + PhienAmThanh.LoaiCua(p).Ma).GiaTri, null, p.CaoTran.Trim().Length > 0 ? p.CaoTran : Ts("AT_TRAN").GiaTri, null };
        }

        void NapPhong()
        {
            Nap(gPhong, PhienAmThanh.Mb.SelectMany(m => m.Phong).Cast<object>(), delegate(DataGridViewRow r)
            {
                DataGridViewComboBoxCell c = (DataGridViewComboBoxCell)r.Cells[P_LOAI];
                c.Items.Add(TU + PhienAmThanh.LoaiTheoTen(((PhongAm)r.Tag).Ten).Ten);
                foreach (LoaiPhongAm l in PhienAmThanh.DsLoaiPhong()) c.Items.Add(l.Ten);
            }, VePhong);
            gPhong.Columns[P_COI].Visible = kq.Phong.Count == 0 || kq.Phong.Exists(k => k.He == HeAm.Coi);
            gPhong.Columns[P_LOA].Visible = kq.Phong.Exists(k => k.He == HeAm.Loa);
        }

        void VePhong(DataGridViewRow r)
        {
            PhongAm p = (PhongAm)r.Tag; string[] o = OPhong(p);
            for (int c = 0; c < o.Length; c++) if (o[c] != null && !Equals(r.Cells[c].Value, o[c])) r.Cells[c].Value = o[c];
            r.Cells[P_NGU].Value = PhienAmThanh.LaNgu(p);
            r.Cells[P_KIEM].Value = p.DuocKiem;
            r.Cells[P_TEN].ToolTipText = p.Nhan + ", " + SoVn.Viet(p.Dt, 1) + " m²";
            To(r.Cells[P_LOAI], p.Loai.Length == 0 ? NEN_TU : Color.Empty, "Ồn nền gốc: " + PhienAmThanh.LoaiCua(p).Goc);
            ToSo(r.Cells[P_ON], o[P_ON], "dBA", 0, 130, p.DuocKiem, p.OnNen.Trim().Length == 0, p.OnNen.Trim().Length == 0 ? "Theo loại phòng, quy ước (sửa cả loại ở thẻ Tham số)" : "Số bạn nhập; xoá trống = về theo loại phòng");
            To(r.Cells[P_NGU], p.Ngu.Length == 0 ? NEN_TU : Color.Empty, "Phòng ngủ: cần mức cao hơn, đo ngang đầu người nằm");
            ToSo(r.Cells[P_TRAN], o[P_TRAN], "m", 1.5, 50, p.DuocKiem, p.CaoTran.Trim().Length == 0, p.CaoTran.Trim().Length == 0 ? "Theo cao trần chung ở thẻ Tham số" : "Số bạn nhập; xoá trống = về cao trần chung");
            To(r.Cells[P_KIEM], p.Kiem.Length == 0 ? NEN_TU : Color.Empty, p.LyDoBo.Length == 0 ? "Bỏ dấu = không kiểm phòng này" : "Bộ nhận vùng không kiểm: " + p.LyDoBo + ". Đánh dấu = vẫn kiểm; bỏ dấu lại = bạn đã tự soát" + (p.Kiem == "Không" ? " (đang ghi như vậy)" : ""));
            foreach (HeAm he in new HeAm[] { HeAm.Coi, HeAm.Loa })
            {
                DataGridViewCell c = r.Cells[he == HeAm.Coi ? P_COI : P_LOA]; KqPhongAm k = kq.Phong.Find(x => x.He == he && PhienAmThanh.Mb[x.Mb].Phong[x.P] == p);
                c.Value = k == null ? (p.DuocKiem ? "" : "không kiểm") : double.IsInfinity(k.Min) ? "Không nghe" : (k.Muc == MucDat.Dat ? "Đạt " : k.Muc == MucDat.KhongDat ? "Hỏng " : "Xem lại ") + (double.IsNaN(k.Min) ? "" : SoVn.Viet(k.Min, 1));
                To(c, k == null ? Color.Empty : k.Muc == MucDat.Dat ? NEN_DAT : k.Muc == MucDat.KhongDat ? NEN_KD : NEN_CB,
                    k == null ? p.LyDoBo : "Tín hiệu nhỏ nhất trong phòng; cần ≥ " + SoVn.Viet(Math.Ceiling(k.Can * 10 - 1e-6) / 10, 1) + " dBA; " + k.SoTb + " thiết bị trong phòng" + (k.LyDo.Length > 0 ? "\n" + k.LyDo : ""));
            }
        }

        void SuaPhong(DataGridViewRow r, int cot)
        {
            PhongAm p = (PhongAm)r.Tag; string v = O(r, cot); bool co = r.Cells[cot].Value is bool && (bool)r.Cells[cot].Value;
            if (cot == P_LOAI) { LoaiPhongAm l = PhienAmThanh.DsLoaiPhong().Find(x => x.Ten == v); p.Loai = l == null ? "" : l.Ma; }
            else if (cot == P_ON) p.OnNen = v;
            else if (cot == P_TRAN) p.CaoTran = v;
            else if (cot == P_NGU) p.Ngu = co == PhienAmThanh.LoaiCua(p).Ngu ? "" : co ? "Có" : "Không";  // trùng số tự động thì trả về tự động
            else if (cot == P_KIEM) p.Kiem = !co ? "Không" : p.LyDoBo.Length > 0 ? "Có" : "";     // bỏ dấu phòng bị xếp ngoài = đã tự soát, khác với chưa ai xem ("")
            deXuat.Clear();
        }

        // --- từng thiết bị ---

        static string[] OCai(NguonAm g)
        {
            LoaiTbAm t = PhienAmThanh.DamBaoLoai(g.Ma); string[] o = OTb(t);
            return new string[] { g.Nhan, t.Ten, g.Phong < 0 ? "(ngoài mọi phòng)" : PhienAmThanh.Mb[g.Mb].Phong[g.Phong].Nhan, g.Cao.Trim().Length > 0 ? g.Cao : o[TB_CAO], g.CongSuat.Trim().Length > 0 ? g.CongSuat : o[TB_P], ChuaVe(g) ? "đề xuất" : "có" };
        }
        static bool ChuaVe(NguonAm g) { return g.DeXuat && !PhienAmThanh.DaVe.ContainsValue(g); }

        void NapCai()
        {
            Nap(gCai, PhienAmThanh.Mb.SelectMany(m => m.Nguon).OrderBy(g => g.He).ThenBy(g => g.Nhan.Length).ThenBy(g => g.Nhan, StringComparer.Ordinal).Cast<object>(),
                delegate(DataGridViewRow r) { r.Cells[C_P].ReadOnly = ((NguonAm)r.Tag).He == HeAm.Coi; }, delegate(DataGridViewRow r)
            {
                NguonAm g = (NguonAm)r.Tag; string[] o = OCai(g);
                for (int c = 0; c < o.Length; c++) if (!Equals(r.Cells[c].Value, o[c])) r.Cells[c].Value = o[c];
                ToSo(r.Cells[C_CAO], g.Cao, "m", 0.3, 50, false, g.Cao.Trim().Length == 0, g.Cao.Trim().Length == 0 ? "Theo thẻ Thiết bị" : "Số riêng của cái này; xoá trống = theo thẻ Thiết bị");
                if (g.He == HeAm.Loa) ToSo(r.Cells[C_P], g.CongSuat, "W", 0.1, 1000, false, g.CongSuat.Trim().Length == 0, g.CongSuat.Trim().Length == 0 ? "Theo thẻ Thiết bị" : "Số riêng của loa này (bạn nhập hoặc đề xuất); xoá trống = theo thẻ Thiết bị");
                To(r.Cells[C_TT], ChuaVe(g) ? NEN_CB : Color.Empty, ChuaVe(g) ? "Plugin đề xuất, bấm " + N_VE + " để chèn vào bản vẽ" : "");
            });
        }

        void SuaCai(DataGridViewRow r, int cot)
        {
            NguonAm g = (NguonAm)r.Tag;
            if (cot == C_CAO) g.Cao = O(r, cot); else if (cot == C_P) g.CongSuat = O(r, cot);
            deXuat.Clear();
        }

        // ---------- tính, hiện ----------

        static string TenHe(HeAm he) { return he == HeAm.Coi ? "Còi, chuông" : "Loa"; }
        static string BoMa(string s) { return Regex.Replace(s, @"\s*\(AT_[A-Z0-9_]+\)", ""); }  // mã ô của lõi: người dùng không cần thấy

        void Hien()
        {
            if (!BanQuyen.ChoChay()) { kq = null; Muc("Chưa có bản quyền", NEN_KD); cau.Text = "Bản quyền TKPCCC chưa hợp lệ: chạy PCCC_BANQUYEN."; luoiKq.Nap(null, null); VeBanDo(); return; }
            List<string> d = new List<string>();
            Autodesk.AutoCAD.ApplicationServices.Document doc = AcApp.DocumentManager.MdiActiveDocument;
            banVeKhac = doc != null && !Lenh.TT_AtCungBanVe(doc);       // trước Tinh(): bản vẽ vừa lưu tên khác thì tên của phiên đổi theo
            if (nhac.Length > 0 && nhac == Lenh.TT_AtTin) d.Add(nhac);
            if (banVeKhac) d.Add("SỐ LIỆU CỦA BẢN VẼ KHÁC (" + PhienAmThanh.BanVe + "): bấm " + N_QUET + " cho bản vẽ đang mở.");
            if (PhienAmThanh.Mb.Count > 0) d.AddRange(PhienAmThanh.CanGan);
            kq = PhienAmThanh.Tinh();
            NapTb(); NapPhong(); NapCai();

            if (PhienAmThanh.Mb.Count == 0) { Muc("CHƯA CÓ SỐ LIỆU", NEN_CB); d.Add("Bấm " + N_QUET + " rồi chọn mặt bằng: plugin tự nhận phòng, còi, chuông, loa."); }
            else if (kq.So == null)
            {
                Muc("CHƯA TÍNH ĐƯỢC", NEN_KD);
                d.Add("Còn thiếu (ô cam) hoặc sai (ô đỏ):");
                d.AddRange(kq.Loi.Select(BoMa));
            }
            else
            {
                MucDat m = kq.So.KetLuan();
                Muc(banVeKhac ? "BẢN VẼ KHÁC" : SoTinh.ChuMuc(m), banVeKhac || m == MucDat.KhongDat ? NEN_KD : m == MucDat.CanhBao ? NEN_CB : NEN_DAT);
                if (kq.So.LuuYDau.Length > 0) d.AddRange(kq.So.LuuYDau.Split('\n'));
                d.AddRange(deXuat);
                foreach (PhepKiem p in kq.So.Kiem)
                    if (p.Muc == MucDat.KhongDat || p.Muc == MucDat.CanhBao) d.Add(SoTinh.ChuMuc(p.Muc) + " · " + p.Ten + ": " + p.GiaTri + " (cần " + p.DieuKien + "). " + p.GhiChu);
                if (!PhienAmThanh.CoHe(HeAm.Loa) && kq.G1 == ThuocG1.ThieuSo) d.Add("Hệ loa: " + kq.CauG1 + ". Điền ở thẻ Tham số.");
            }
            foreach (string s in PhienAmThanh.LuuY) d.Add("Lưu ý: " + s);
            cau.Text = d.Count == 0 ? "" : "• " + string.Join("\r\n• ", d.ToArray());
            soHe.Text = string.Join("     ", kq.Phong.GroupBy(k => k.He).Select(g => TenHe(g.Key) + ": " + g.Count(k => k.Muc == MucDat.Dat) + "/" + g.Count() + " phòng đạt").ToArray());

            luoiKq.Nap(kq.So == null ? null : kq.So.Bang, kq.So == null ? null : kq.So.Kiem);
            foreach (TabPage p in ((TabControl)luoiKq.Controls[0]).TabPages) // tên bảng in trên bản vẽ dài quá cho thẻ
                p.Text = p.Text == "THIẾT BỊ" ? "Thiết bị" : p.Text.StartsWith("MỨC ÂM CÒI") ? "Còi, chuông" : p.Text.StartsWith("MỨC ÂM LOA") ? "Loa" : p.Text.StartsWith("KIỂM TỪNG LOA") ? "Từng loa" : p.Text;
            VeBanDo();
        }

        void Muc(string chu, Color nen) { mucKl.Text = chu; mucKl.BackColor = nen; }

        // ---------- bản đồ màu ----------

        /// Chọn hệ cho bản đồ, chưa vẽ: Hien() ngay sau đó vẽ một lần.
        void DatHe(HeAm he) { dangNap = true; try { cbHe.SelectedIndex = he == HeAm.Loa ? 1 : 0; } finally { dangNap = false; } }

        void VeBanDo()
        {
            TabControl bo = tBanDo.Parent as TabControl;
            if (bo == null || bo.SelectedTab != tBanDo) return;          // null: đang dời giữa hai bộ thẻ
            HeAm he = cbHe.SelectedIndex == 1 ? HeAm.Loa : HeAm.Coi;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                if (kq == null || kqBanDo != kq || heBanDo != he)
                {
                    banDo = kq == null || kq.So == null ? new List<BanDoMp>() : BanDoAt.Tao(kq, he);
                    kqBanDo = kq; heBanDo = he; anhDang = -1;
                    int cu = cbMb.SelectedIndex;
                    dangNap = true;
                    try
                    {
                        cbMb.Items.Clear();
                        for (int i = 0; i < banDo.Count; i++) cbMb.Items.Add(banDo[i].Mb.Ten.Length > 0 ? banDo[i].Mb.Ten : "Mặt bằng " + (i + 1));
                        if (banDo.Count > 0) cbMb.SelectedIndex = cu >= 0 && cu < banDo.Count ? cu : 0;
                    }
                    finally { dangNap = false; }
                    cbMb.Enabled = banDo.Count > 1;
                }
                if (banDo.Count == 0) { khung.Dat(null, kq == null || kq.So == null ? "Chưa tính được nên chưa có bản đồ." : "Bản vẽ chưa có " + TenHe(he).ToLowerInvariant() + ": bấm " + N_DE_XUAT + "."); return; }
                if (anhDang == cbMb.SelectedIndex) return;
                using (MemoryStream s = new MemoryStream(AnhMoPhong.Png(banDo[cbMb.SelectedIndex]))) using (Image a = Image.FromStream(s)) khung.Dat(new Bitmap(a), "");
                anhDang = cbMb.SelectedIndex;
            }
            catch (Exception ex) { khung.Dat(null, "Không dựng được bản đồ: " + ex.Message); }  // chạy sau mỗi ô sửa: không bật hộp thoại
            finally { Cursor.Current = Cursors.Default; }
        }

        /// Ảnh phóng to được: lăn chuột tại chỗ con trỏ, kéo để dời, bấm đúp = vừa khung.
        class KhungAnh : Control
        {
            Bitmap anh; string chu = "";
            float tl = 1, x, y; bool vua = true; Point tu;

            public KhungAnh()
            {
                DoubleBuffered = ResizeRedraw = true;
                BackColor = GiaoDien.The; ForeColor = GiaoDien.ChuDam;
            }

            /// Ảnh mới cùng cỡ thì giữ chỗ đang xem.
            public void Dat(Bitmap moi, string cauThay)
            {
                bool giu = anh != null && moi != null && anh.Size == moi.Size;
                if (anh != null) anh.Dispose();
                anh = moi; chu = cauThay; Cursor = anh == null ? Cursors.Default : Cursors.SizeAll;
                if (!giu) Vua(); else Invalidate();
            }

            public void Vua()
            {
                vua = true;
                if (anh != null && Width > 0 && Height > 0)
                {
                    tl = Math.Min((float)Width / anh.Width, (float)Height / anh.Height);
                    x = (Width - anh.Width * tl) / 2; y = (Height - anh.Height * tl) / 2;
                }
                Invalidate();
            }

            public void Phong(float k) { Phong(k, Width / 2f, Height / 2f); }
            void Phong(float k, float cx, float cy)
            {
                if (anh == null) return;
                float moi = Math.Max(0.05f, Math.Min(4, tl * k)); k = moi / tl;
                x = cx - (cx - x) * k; y = cy - (cy - y) * k; tl = moi; vua = false;
                Invalidate();
            }

            protected override void OnResize(EventArgs e) { base.OnResize(e); if (vua) Vua(); }
            protected override void OnMouseWheel(MouseEventArgs e) { Phong(e.Delta > 0 ? 1.2f : 1 / 1.2f, e.X, e.Y); }
            protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); Focus(); tu = e.Location; }
            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                if (e.Button != MouseButtons.Left || anh == null || e.Location == tu) return;
                x += e.X - tu.X; y += e.Y - tu.Y; tu = e.Location; vua = false;
                Invalidate();
            }
            protected override void OnMouseDoubleClick(MouseEventArgs e) { base.OnMouseDoubleClick(e); Vua(); }

            protected override void OnPaint(PaintEventArgs e)
            {
                if (anh == null) { TextRenderer.DrawText(e.Graphics, chu, GiaoDien.Chu, ClientRectangle, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak); return; }
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
                e.Graphics.DrawImage(anh, x, y, anh.Width * tl, anh.Height * tl);
            }

            protected override void Dispose(bool d) { if (d && anh != null) anh.Dispose(); base.Dispose(d); }
        }

        // ---------- nút ----------

        /// Cất cửa sổ (che gần hết bản vẽ), gửi lệnh; lệnh xong hoặc huỷ thì hiện lại, nạp số mới.
        void GuiLenh(string lenh)
        {
            if (AcApp.DocumentManager.MdiActiveDocument == null) { Bao("Chưa mở bản vẽ nào trong AutoCAD: mở bản vẽ rồi bấm lại."); return; }
            Form f = FindForm();
            if (f != null) f.Hide();
            Lenh.TT_AtTin = "";
            GiaoDien.GuiLenh(lenh + " ", lenh, delegate
            {
                nhac = Lenh.TT_AtTin;
                if (f != null && !f.IsDisposed) { f.Show(); f.Activate(); }
                if (!IsDisposed) MoLai();
            });
        }

        static void Bao(string s) { MessageBox.Show(s, TIEU_DE); }

        /// Đủ số để làm tiếp chưa; chưa thì nói thiếu gì.
        bool Du()
        {
            Hien();                                                     // bản vẽ có thể vừa lưu tên khác, hoặc vừa sang bản vẽ khác
            string s = kq == null ? cau.Text
                : PhienAmThanh.Mb.Count == 0 ? "Chưa có số liệu: bấm " + N_QUET + " trước."
                : banVeKhac ? "Số liệu quét từ bản vẽ khác (" + PhienAmThanh.BanVe + "): bấm " + N_QUET + " trước."
                : kq.So == null ? "Chưa đủ số liệu:\n" + string.Join("\n", kq.Loi.Select(BoMa).ToArray()) : "";
            if (s.Length > 0) Bao(s);
            return s.Length == 0;
        }

        void DeXuat()
        {
            if (!Du()) return;
            bool coLoa = PhienAmThanh.CoHe(HeAm.Loa);
            List<HeAm> he = new List<HeAm>();                           // tự chọn: hệ đang có trên bản vẽ; loa thì thêm khi công trình buộc phải có (Bảng G.1)
            if (cbDeXuat.SelectedIndex == 1 || cbDeXuat.SelectedIndex == 0 && (PhienAmThanh.CoHe(HeAm.Coi) || !coLoa)) he.Add(HeAm.Coi);
            if (cbDeXuat.SelectedIndex == 2 || cbDeXuat.SelectedIndex == 0 && (coLoa || kq.G1 == ThuocG1.Co)) he.Add(HeAm.Loa);
            List<string> cauDx = new List<string>(), loi = new List<string>();
            foreach (HeAm h in he)
            {
                KqDeXuatAm k = PhienAmThanh.DeXuat(h);
                if (k.Loi.Count > 0) { loi.AddRange(k.Loi); continue; }
                PhienAmThanh.NhanDeXuat(k);
                cauDx.Add("ĐỀ XUẤT " + TenHe(h).ToUpperInvariant() + ": " + (k.Them.Count + k.DoiNac.Count == 0 ? (k.KhongDat.Count > 0 ? "không thêm được gì." : k.BoKiem.Count == 0 ? "mọi phòng đã đủ, không cần thêm." : "các phòng được xét đã đủ.")
                    : "thêm " + k.Them.Count + " thiết bị" + (k.DoiNac.Count > 0 ? ", đổi nấc " + k.DoiNac.Count + " loa" : "") + ". Xem ở thẻ Bản đồ màu, bấm " + N_VE + " để đưa vào bản vẽ."));
                if (k.BoKiem.Count > 0) cauDx.Add("CHƯA xét " + TenHe(h).ToLowerInvariant() + " ở: " + string.Join("; ", k.BoKiem.ToArray()) + ", vì mặt bằng khác cùng tên tầng đã vẽ. Là hai khu khác nhau thì quét riêng từng khu rồi đề xuất.");
                cauDx.AddRange(k.KhongDat.Select(s => "Chưa giải được, " + s));
                cauDx.AddRange(k.TomTat);
            }
            deXuat.Clear();
            deXuat.AddRange(cauDx);
            if (cauDx.Count > 0) DatHe(he[0]);
            Hien();
            if (cauDx.Count > 0) ((TabControl)tBanDo.Parent).SelectedTab = tBanDo;
            if (loi.Count > 0) Bao("Chưa đề xuất được:\n" + string.Join("\n", loi.Select(BoMa).ToArray()));
        }

        void ThuyetMinh()
        {
            if (!Du()) return;
            int doi = Lenh.TT_AtDoiCho(AcApp.DocumentManager.MdiActiveDocument);
            if (doi > 0) { Bao(doi + " thiết bị đề xuất đã được dời sau lần vẽ trước mà kết quả còn tính ở chỗ cũ: bấm " + N_QUET + " (Enter = cửa sổ lần trước) rồi xuất thuyết minh."); return; }
            BanDoAt.GanAnh(kq);
            string f = PhienAmThanh.GhiThuyetMinh(kq, PhienAmThanh.ThuMucKq);
            try { Process.Start(f); }
            catch (Exception ex) { Bao("Đã ghi " + f + " nhưng không mở được trình duyệt: " + ex.Message); }
        }
    }
}
