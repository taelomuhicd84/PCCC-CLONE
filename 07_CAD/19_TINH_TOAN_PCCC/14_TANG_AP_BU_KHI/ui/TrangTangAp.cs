// Trang 14 · Tăng áp – bù khí của cửa sổ Tính toán PCCC: danh sách hệ, lưới cửa + lưới tham số của hệ đang chọn, tóm tắt, bảng kết quả, sơ đồ nguyên lý. Tính lại ngay sau mỗi ô sửa.
// Cửa sổ hẹp: thẻ Kết quả, Sơ đồ dời sang chung hàng thẻ với hai lưới nhập. Số liệu ở PhienTangAp, lệnh PCCC_TT_TANGAP / PCCC_TT_TANGAP_VE ở cad/. C# 5.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using TKPCCC.TinhToan.HutKhoi;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC.TinhToan.TangAp
{
    public class TrangTangAp : UserControl, ITrangTinh
    {
        const string TIEU_DE = "TKPCCC — Tăng áp, bù khí", N_QUET = "Quét bản vẽ";
        const int H_TEN = 0, H_LOAI = 1, H_Q = 2, H_H = 3, H_KL = 4, H_HOI = 5, C_LOAI = 1, C_MO = 7;
        static readonly Color NEN_DAT = Color.FromArgb(198, 239, 206), NEN_CB = Color.FromArgb(255, 235, 156), NEN_KD = Color.FromArgb(255, 199, 206),
            NEN_LOI = Color.FromArgb(255, 170, 170), NEN_THIEU = Color.FromArgb(255, 204, 153);
        // chữ lõi gọi từng cột trong câu lỗi, theo COT_CUA; cột 0 (tên) không sai được
        static readonly string[] TEN_LOI = { null, "loại cửa", "tầng", "rộng", "cao", "số cánh", "rộng cánh lớn", "chiều mở", "số cửa mỗi tầng", "số cửa mở", "khe nối tiếp" };
        static readonly string[] MACH = { "", "", "Dạng 5, 2-14, B1, trệt, mái; trống = một tầng không tên", "", "", "1 hoặc 2", "Cửa hai cánh; trống = nửa bề rộng", "Cánh mở vào hay ra khỏi vùng tăng áp; trống = lấy khe lớn hơn",
            "0 = không tính dòng này", "Trống = máy chọn. Thang, giếng thang: chỉ dùng cho cách A, gõ 0 là đóng; khoang đệm: gõ một dòng thì dòng trống là đóng", "Khe phía sau cửa, vd cửa khoang đệm; trống = không có" };

        readonly DataGridView gHe = GiaoDien.Bang(), g = GiaoDien.Bang();   // g: lưới cửa, Tag của dòng = CuaTa
        readonly LuoiThamSo luoi = new LuoiThamSo();
        readonly LuoiKetQua luoiKq = new LuoiKetQua();
        readonly KhungAnh soDo = new KhungAnh();
        readonly Label mucKl = new Label();
        readonly TextBox tomTat = new TextBox();
        readonly SplitContainer chia = new SplitContainer();
        readonly TabControl the = new TabControl(), thePhai = new TabControl(), kho = new TabControl(); // kho: ẩn, giữ thẻ Cửa khi hệ là bù khí; rời khỏi cây control thì đổi kiểu màu bỏ sót
        readonly TabPage tCua = CuaSoTinhToan.The("Cửa"), tSo = CuaSoTinhToan.The("Số liệu"), tKq = CuaSoTinhToan.The("Kết quả"), tSd = CuaSoTinhToan.The("Sơ đồ nguyên lý");
        readonly ContextMenuStrip menuThem = new ContextMenuStrip();
        readonly string fileMd = CuaSoTinhToan.FileTriThuc("14");
        HeTa he;                // hệ đang chọn; null = chưa có hệ
        KqPhienTa kq;           // null = chưa có bản quyền
        string nhac = "";       // câu của việc vừa bấm (lấy từ hút khói), mất khi sửa ô
        bool dangNap, dangXep;  // đang dựng lại lưới / xếp lại thẻ: sự kiện của lưới, thẻ không phải do người dùng
        bool banVeKhac, anhCu;

        public TrangTangAp()
        {
            Dock = DockStyle.Fill;
            PhienTangAp.DsHe13 = Lenh.TT_HkDsHe;
            for (int i = 0; i < ThamSoTa.TEN_LOAI.Length; i++)
            {
                LoaiHe loai = (LoaiHe)i;
                menuThem.Items.Add(ThamSoTa.TEN_LOAI[i], null, delegate { GiaoDien.An(delegate { ThemHe(loai); }); });
            }
            Button them = null;
            them = Nut("Thêm hệ ▾", delegate { menuThem.Show(them, new Point(0, them.Height)); });
            FlowLayoutPanel nut = CuaSoTinhToan.Dai(
                Nut(N_QUET, delegate { GuiLenh("PCCC_TT_TANGAP"); }),
                them,
                Nut("Xoá hệ", XoaHe),
                Nut("Xoá cửa", XoaCua),
                Nut("Lấy từ hút khói", LayHutKhoi),
                Nut("Vẽ kết quả", delegate { if (Du()) GuiLenh("PCCC_TT_TANGAP_VE"); }),
                Nut("Thuyết minh", ThuyetMinh),
                Nut("?", delegate { CuaSoTroGiup.Mo(fileMd, null, PhienTangAp.TEN); }));

            mucKl.Dock = DockStyle.Top; mucKl.Height = 24; mucKl.AutoEllipsis = true; mucKl.TextAlign = ContentAlignment.MiddleLeft;
            mucKl.Font = GiaoDien.Dam; mucKl.ForeColor = Color.Black; mucKl.Padding = new Padding(4, 0, 4, 0);

            tomTat.Multiline = tomTat.ReadOnly = true;
            tomTat.ScrollBars = ScrollBars.Vertical;
            tomTat.Dock = DockStyle.Top;
            tomTat.Font = GiaoDien.Chu;
            tomTat.BackColor = GiaoDien.The; tomTat.ForeColor = GiaoDien.ChuDam;

            TaoLuoiHe();
            TaoLuoiCua();
            luoi.FileMd = fileMd;
            luoi.DaSua += delegate { nhac = ""; Hien(); };
            DataGridView o = (DataGridView)luoi.Controls[0];
            o.Columns[0].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            o.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            o.Columns[1].Width = 64; o.Columns[3].Width = 60; o.Columns[4].Width = 75;
            luoi.Resize += delegate { o.Columns[1].Visible = luoi.Width >= 540; o.Columns[2].Width = Math.Max(170, luoi.Width * 32 / 100); };

            tCua.Controls.Add(g); tSo.Controls.Add(luoi); tKq.Controls.Add(luoiKq); tSd.Controls.Add(soDo);
            the.Dock = thePhai.Dock = chia.Dock = DockStyle.Fill;
            the.SelectedIndexChanged += delegate { GiaoDien.An(VeSoDo); };
            thePhai.SelectedIndexChanged += delegate { GiaoDien.An(VeSoDo); };
            chia.Panel1.Controls.Add(the);
            chia.Panel1.Controls.Add(gHe);
            chia.Panel2.Controls.Add(thePhai);
            kho.Visible = false;
            Controls.AddRange(new Control[] { chia, mucKl, nut, kho });
            XepThe();
            Load += delegate { if (chia.Width > 500) chia.SplitterDistance = chia.Width * 55 / 100; };
            Resize += delegate { XepThe(); CaoHe(); };
        }

        void TaoLuoiHe()
        {
            string[] ten = { "Hệ", "Loại", "Q (m³/h)", "H (Pa)", "Kết luận" };
            int[] rong = { 110, 110, 95, 60, 120 };
            for (int c = 0; c < ten.Length; c++) gHe.Columns.Add(GiaoDien.Cot(ten[c], rong[c], c == H_Q || c == H_H));
            gHe.Columns.Add(LuoiThamSo.CotHoi());
            gHe.Columns[H_KL].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            gHe.Columns[H_KL].MinimumWidth = 110;
            gHe.Columns[H_TEN].ReadOnly = false;
            gHe.Columns[H_TEN].ToolTipText = "Bấm đúp để đổi tên";
            gHe.ShowCellToolTips = true;
            gHe.Dock = DockStyle.Top;
            gHe.CurrentCellChanged += delegate
            {
                if (dangNap || gHe.CurrentCell == null || PhienTangAp.He[gHe.CurrentCell.RowIndex] == he) return;
                GiaoDien.An(delegate { he = PhienTangAp.He[gHe.CurrentCell.RowIndex]; NapHe(); Hien(); });
            };
            gHe.CellEndEdit += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (dangNap || e.ColumnIndex != H_TEN) return;
                HeTa h = PhienTangAp.He[e.RowIndex];
                string ten1 = Convert.ToString(gHe.Rows[e.RowIndex].Cells[H_TEN].Value).Trim();
                if (ten1.Length > 0 && ten1 != h.Ten()) { PhienTangAp.Dat(h, "TA_TEN", ten1, NguonSo.Nhap); luoi.LamMoi(); }
                GiaoDien.An(Hien);                                          // để trống thì hiện lại tên cũ
            };
            gHe.CellContentClick += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == H_HOI) GiaoDien.An(delegate { LuoiThamSo.NutHoi(fileMd, "TA_TEN", "Hệ tăng áp, bù khí"); });
            };
        }

        void TaoLuoiCua()
        {
            g.AllowUserToAddRows = true;
            g.SelectionMode = DataGridViewSelectionMode.CellSelect;
            g.EditMode = DataGridViewEditMode.EditOnEnter;
            LuoiThamSo.ChanLan(g);
            g.ShowCellToolTips = true;
            g.ColumnHeadersHeight = 2 * GiaoDien.Dam.Height + 10;
            int[] rong = { 90, 130, 55, 55, 50, 50, 70, 60, 75, 60, 80 };
            for (int c = 0; c < rong.Length; c++)
            {
                DataGridViewColumn cot = GiaoDien.Cot(PhienTangAp.COT_CUA[c], rong[c], c > C_LOAI);
                if (c == C_LOAI || c == C_MO)
                {
                    DataGridViewComboBoxColumn hop = new DataGridViewComboBoxColumn { HeaderText = cot.HeaderText, Width = cot.Width, FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable };
                    if (c == C_MO) hop.Items.Add("");
                    hop.Items.AddRange(c == C_MO ? CuaTa.MO : CuaTa.LOAI);
                    cot = hop;
                }
                cot.ReadOnly = false;
                cot.ToolTipText = MACH[c];
                g.Columns.Add(cot);
            }
            g.Columns.Add(LuoiThamSo.CotHoi());
            g.Columns[rong.Length].DisplayIndex = 1;                        // lưới rộng hơn khung: tên cửa và nút ? luôn thấy khi cuộn ngang
            g.Columns[0].Frozen = g.Columns[rong.Length].Frozen = true;
            g.DefaultValuesNeeded += delegate(object s, DataGridViewRowEventArgs e)
            {
                string[] o = new CuaTa().O();
                for (int c = 0; c < o.Length; c++) e.Row.Cells[c].Value = o[c];
            };
            g.CurrentCellDirtyStateChanged += delegate { if (g.IsCurrentCellDirty && g.CurrentCell is DataGridViewComboBoxCell) g.CommitEdit(DataGridViewDataErrorContexts.Commit); };
            g.CellValueChanged += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (!dangNap && e.RowIndex >= 0 && g.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewComboBoxCell) GiaoDien.An(delegate { SauSuaCua(g.Rows[e.RowIndex]); });
            };
            g.CellEndEdit += delegate(object s, DataGridViewCellEventArgs e) { if (!dangNap) GiaoDien.An(delegate { SauSuaCua(g.Rows[e.RowIndex]); }); };
            g.DataError += delegate(object s, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; };
            g.RowsRemoved += delegate                                       // nút Xoá cửa, hoặc Esc bỏ dòng đang thêm
            {
                if (dangNap || he == null) return;
                List<object> con = new List<object>();
                foreach (DataGridViewRow r in g.Rows) con.Add(r.Tag);
                if (he.Cua.RemoveAll(delegate(CuaTa c) { return !con.Contains(c); }) > 0) BeginInvoke((MethodInvoker)delegate { if (!IsDisposed) GiaoDien.An(Hien); });
            };
            g.CellContentClick += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == PhienTangAp.MA_LUOI.Length) GiaoDien.An(delegate { LuoiThamSo.NutHoi(fileMd, PhienTangAp.MA_LUOI[0], "Bảng cửa"); });
            };
            g.ColumnHeaderMouseClick += delegate(object s, DataGridViewCellMouseEventArgs e)
            {
                int i = e.ColumnIndex % PhienTangAp.MA_LUOI.Length;         // tiêu đề cột ? ⇒ đầu bảng
                GiaoDien.An(delegate { LuoiThamSo.NutHoi(fileMd, PhienTangAp.MA_LUOI[i], PhienTangAp.COT_CUA[i]); });
            };
        }

        static Button Nut(string chu, Action viec)
        {
            Button b = new Button();
            b.Text = chu;
            b.AutoSize = true;
            b.Height = 28;
            b.Click += delegate { GiaoDien.An(viec); };
            return b;
        }

        // ---------- xếp trang ----------

        /// Thẻ theo bề rộng trang và loại hệ (bù khí không có bảng cửa).
        void XepThe()
        {
            bool hep = Width < 800;
            List<TabPage> trai = new List<TabPage>(), phai = new List<TabPage>();
            if (he == null || he.Loai != LoaiHe.BuKhi) trai.Add(tCua);
            trai.Add(tSo);
            (hep ? trai : phai).AddRange(new TabPage[] { tKq, tSd });
            if (Cung(the, trai) && Cung(thePhai, phai)) return;
            TabPage chon = the.SelectedTab, chonPhai = thePhai.SelectedTab;
            dangXep = true;
            try
            {
                the.TabPages.Clear(); thePhai.TabPages.Clear(); kho.TabPages.Clear();
                if (!trai.Contains(tCua)) kho.TabPages.Add(tCua);
                the.TabPages.AddRange(trai.ToArray()); thePhai.TabPages.AddRange(phai.ToArray());
                if (chon != null && trai.Contains(chon)) the.SelectedTab = chon;
                if (chonPhai != null && phai.Contains(chonPhai)) thePhai.SelectedTab = chonPhai;
                chia.Panel2Collapsed = hep;
                (hep ? (Control)tKq : chia.Panel2).Controls.Add(tomTat);
                tomTat.Height = hep ? 90 : 190;
            }
            finally { dangXep = false; }
            VeSoDo();
        }

        static bool Cung(TabControl t, List<TabPage> ds)
        {
            if (t.TabPages.Count != ds.Count) return false;
            for (int i = 0; i < ds.Count; i++) if (t.TabPages[i] != ds[i]) return false;
            return true;
        }

        void CaoHe() { gHe.Height = gHe.ColumnHeadersHeight + gHe.RowTemplate.Height * Math.Max(2, Math.Min(Height < 500 ? 3 : 6, gHe.Rows.Count)) + 2; }

        // ---------- nạp ----------

        public void MoLai()
        {
            HeTa cu = he;
            he = PhienTangAp.He.Find(delegate(HeTa h) { return h == cu; });
            if (he == null && cu != null) he = PhienTangAp.He.Find(delegate(HeTa h) { return h.Loai == cu.Loai && h.Khoa == cu.Khoa && (h.Khoa.Length > 0 || h.Ten() == cu.Ten()); });
            if (he == null && PhienTangAp.He.Count > 0) he = PhienTangAp.He[0];
            dangNap = true;
            try
            {
                if (gHe.IsCurrentCellInEditMode) gHe.CancelEdit();
                gHe.Rows.Clear();
                foreach (HeTa h in PhienTangAp.He) gHe.Rows.Add(h.Ten(), ThamSoTa.TEN_LOAI[(int)h.Loai], "", "", "");
                if (he != null) gHe.CurrentCell = gHe.Rows[PhienTangAp.He.IndexOf(he)].Cells[H_TEN];
            }
            finally { dangNap = false; }
            CaoHe();
            NapHe();
            Hien();
        }

        /// Nạp hai lưới nhập theo hệ đang chọn.
        void NapHe()
        {
            XepThe();
            dangNap = true;
            try
            {
                if (g.IsCurrentCellInEditMode) g.CancelEdit();
                g.Rows.Clear();
                g.Enabled = he != null;
                if (he != null) foreach (CuaTa c in he.Cua) g.Rows[g.Rows.Add(c.O())].Tag = c;
                g.HorizontalScrollingOffset = 0;
            }
            finally { dangNap = false; }
            luoi.Nap(he == null ? null : he.Ts);
            foreach (DataGridViewRow r in ((DataGridView)luoi.Controls[0]).Rows) { DataGridViewComboBoxCell o = r.Cells[2] as DataGridViewComboBoxCell; if (o != null) o.DropDownWidth = 380; }
        }

        void SauSuaCua(DataGridViewRow r)
        {
            if (r.IsNewRow || he == null) return;
            CuaTa c = r.Tag as CuaTa;
            string[] o = new string[PhienTangAp.COT_CUA.Length];
            for (int i = 0; i < o.Length; i++) o[i] = Convert.ToString(r.Cells[i].Value ?? "").Trim();
            if (string.Join("|", o) == string.Join("|", (c ?? new CuaTa()).O())) return; // EditOnEnter: chỉ bấm qua ô cũng tới đây
            if (c == null) { r.Tag = c = new CuaTa(); he.Cua.Add(c); }
            c.DatO(o);
            nhac = "";
            Hien();
        }

        // ---------- nút ----------

        void ThemHe(LoaiHe loai)
        {
            he = PhienTangAp.ThemHe(loai);
            nhac = "";
            if (loai == LoaiHe.BuKhi) { string s = PhienTangAp.LayTuHutKhoi(he); if (s.Length > 0) nhac = "Chưa lấy được lưu lượng khói hút: " + s + "."; }
            MoLai();
            the.SelectedIndex = 0;                                          // buồng thang, giếng, khoang đệm: bảng cửa; bù khí: số liệu
        }

        void XoaHe()
        {
            if (he == null) return;
            bool coSo = he.Cua.Count > 0 || he.Ts.Exists(delegate(ThamSo t) { return t.Nguon == NguonSo.Nhap; });
            if (coSo && MessageBox.Show("Xoá hệ " + he.Ten() + " cùng số liệu đã nhập?", TIEU_DE, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK) return;
            int i = PhienTangAp.He.IndexOf(he);
            PhienTangAp.He.Remove(he);
            he = PhienTangAp.He.Count == 0 ? null : PhienTangAp.He[Math.Min(i, PhienTangAp.He.Count - 1)];
            nhac = "";
            MoLai();
        }

        void XoaCua()
        {
            if (he == null || he.Loai == LoaiHe.BuKhi || g.CurrentRow == null || g.CurrentRow.IsNewRow) { Bao("Chọn một dòng ở bảng Cửa rồi bấm lại."); return; }
            g.Rows.Remove(g.CurrentRow);
        }

        void LayHutKhoi()
        {
            if (he == null) { Bao("Chưa có hệ nào: bấm Thêm hệ, chọn " + ThamSoTa.TEN_LOAI[(int)LoaiHe.BuKhi] + "."); return; }
            string s = PhienTangAp.LayTuHutKhoi(he);
            if (s.Length > 0) { Bao("Không lấy được: " + s + "."); return; }
            nhac = Hk.Tim(he.Ts, "TA_LH").Nguon == NguonSo.Nhap ? "Giữ lưu lượng khói hút đã gõ. Muốn lấy số của phép tính 13 thì xoá trống ô đó rồi bấm lại." : "Đã lấy lưu lượng khói hút từ phép tính 13.";
            luoi.LamMoi();
            Hien();
        }

        /// Cất cửa sổ (che gần hết bản vẽ), gửi lệnh; lệnh xong hoặc huỷ thì hiện lại, nạp số mới.
        void GuiLenh(string lenh)
        {
            if (AcApp.DocumentManager.MdiActiveDocument == null) { Bao("Chưa mở bản vẽ nào trong AutoCAD: mở bản vẽ rồi bấm lại."); return; }
            Form f = FindForm();
            if (f != null) f.Hide();
            Lenh.TT_TaTin = "";
            GiaoDien.GuiLenh(lenh + " ", lenh, delegate
            {
                nhac = Lenh.TT_TaTin;
                if (f != null && !f.IsDisposed) { f.Show(); f.Activate(); }
                if (!IsDisposed) MoLai();
            });
        }

        static void Bao(string s) { MessageBox.Show(s, TIEU_DE); }

        /// Đủ số để vẽ, xuất chưa; chưa thì nói thiếu gì.
        bool Du()
        {
            Hien();                                                         // bản vẽ có thể vừa lưu tên khác, hoặc vừa sang bản vẽ khác
            string s = kq == null ? tomTat.Text
                : banVeKhac ? "Số liệu quét từ bản vẽ khác (" + PhienTangAp.BanVe + "): bấm " + N_QUET + " trước."
                : string.Join("\n", kq.Loi.ToArray());
            if (s.Length > 0) Bao(s);
            return s.Length == 0;
        }

        void ThuyetMinh()
        {
            if (!Du()) return;
            string f = PhienTangAp.GhiThuyetMinh(kq);
            try { Process.Start(f); }
            catch (Exception ex) { Bao("Đã ghi " + f + " nhưng không mở được: " + ex.Message); }
        }

        // ---------- kết quả ----------

        /// Như cột Kết luận của bảng TỔNG HỢP CÁC HỆ; bảng đó chỉ có khi mọi hệ hết lỗi.
        static MucDat KetLuan(KqTa k)
        {
            return k.So.Kiem.Exists(delegate(PhepKiem p) { return p.Muc != MucDat.ThongTin; }) ? k.So.KetLuan() : MucDat.ThongTin;
        }

        static Color Nen(MucDat m) { return m == MucDat.Dat ? NEN_DAT : m == MucDat.CanhBao ? NEN_CB : m == MucDat.KhongDat ? NEN_KD : Color.Empty; }

        static string So(double x, int soLe) { return SoVn.VietGon(x, soLe); }

        void Hien()
        {
            anhCu = true;
            if (!BanQuyen.ChoChay())
            {
                kq = null;
                Muc("Chưa có bản quyền", NEN_KD);
                tomTat.Text = "Bản quyền TKPCCC chưa hợp lệ: chạy PCCC_BANQUYEN.";
                luoiKq.Nap(null, null); soDo.Dat(null, "");
                return;
            }
            Autodesk.AutoCAD.ApplicationServices.Document doc = AcApp.DocumentManager.MdiActiveDocument;
            banVeKhac = doc != null && !Lenh.TT_TaCungBanVe(doc);           // trước Tinh(): bản vẽ vừa lưu tên khác thì tên của phiên đổi theo
            kq = PhienTangAp.Tinh();
            luoi.LamMoi();                                                  // Tinh() vừa lấy lại số của phép tính 13: ô còn chữ cũ thì bấm lướt qua là thành số gõ tay
            int dang = he == null ? -1 : PhienTangAp.He.IndexOf(he);
            for (int i = 0; i < kq.He.Count && i < gHe.Rows.Count; i++) DongHe(gHe.Rows[i], kq.He[i]);
            KqTa k = dang < 0 ? null : kq.He[dang];
            ToMauCua(k != null && k.Loi.Count > 0);

            List<string> d = new List<string>();                            // lý do chưa có kết quả đứng đầu, rồi mới tới số và các câu lưu ý
            bool tin = nhac.Length > 0 && nhac == Lenh.TT_TaTin;
            if (tin) d.Add(nhac);
            foreach (string l in k != null && k.Loi.Count > 0 ? k.Loi : kq.Loi) d.Add((k != null && k.Loi.Count == 0 ? "Chưa vẽ, chưa xuất được: " : "") + l);
            if (banVeKhac) d.Add("SỐ LIỆU CỦA BẢN VẼ KHÁC (" + PhienTangAp.BanVe + "): bấm " + N_QUET + " cho bản vẽ đang mở.");
            if (k == null) Muc("Chưa có hệ nào", NEN_CB);
            else if (k.Loi.Count > 0) Muc(k.Ten() + " · CHƯA TÍNH ĐƯỢC · " + k.Loi.Count + " chỗ thiếu hoặc sai", NEN_LOI);
            else
            {
                MucDat m = KetLuan(k);
                Muc((banVeKhac ? "BẢN VẼ KHÁC · " : "") + k.Ten() + " · " + SoTinh.ChuMuc(m) + (k.CoQuat ? " · Q " + SoVn.Viet(k.QQuat, 0) + " m³/h · H " + So(k.HChon, 1) + " Pa" : " · bù tự nhiên"), m == MucDat.ThongTin ? NEN_CB : Nen(m));
                TomTat(k, d);
            }
            if (nhac.Length > 0 && !tin) d.Add(nhac);
            foreach (string s in PhienTangAp.LuuYCon()) d.Add("Lưu ý: " + s);
            tomTat.Text = d.Count == 0 ? "" : "• " + string.Join("\r\n• ", d.ToArray());

            if (k == null || k.Loi.Count > 0) luoiKq.Nap(null, null);
            else
            {
                List<BangKq> bang = new List<BangKq>(k.So.Bang);
                if (kq.So != null && kq.He.Count > 1) bang.Insert(0, kq.So.Bang[0]); // tổng hợp các hệ
                luoiKq.Nap(bang, k.So.Kiem);
            }
            VeSoDo();
        }

        void Muc(string chu, Color nen) { mucKl.Text = chu; mucKl.BackColor = nen; }

        static void DongHe(DataGridViewRow r, KqTa k)
        {
            bool loi = k.Loi.Count > 0;
            MucDat m = loi ? MucDat.KhongDat : KetLuan(k);
            r.Cells[H_TEN].Value = k.Ten();
            r.Cells[H_Q].Value = loi ? "" : k.CoQuat ? SoVn.Viet(k.QQuat, 0) : "tự nhiên";
            r.Cells[H_H].Value = loi || !k.CoQuat ? "" : So(k.HChon, 1);
            DataGridViewCell o = r.Cells[H_KL];
            o.Value = loi ? "CHƯA TÍNH ĐƯỢC" : SoTinh.ChuMuc(m);
            o.ToolTipText = string.Join("\n", k.Loi.ToArray());
            o.Style.BackColor = o.Style.SelectionBackColor = Nen(m);
            o.Style.ForeColor = o.Style.SelectionForeColor = Nen(m).IsEmpty ? Color.Empty : Color.Black;
        }

        static void TomTat(KqTa k, List<string> d)
        {
            if (k.He.Loai == LoaiHe.BuKhi) d.Add("Không khí bù " + SoVn.Viet(k.La, 0) + " m³/h cho " + SoVn.Viet(k.Gk, 0) + " kg/h khói hút." + (k.CoQuat || double.IsNaN(k.ALo) ? "" : " Lỗ bù cần ≥ " + So(k.ALo, 3) + " m²."));
            else
            {
                double[] q = { k.QA, k.QB };
                for (int i = 0; i < 2; i++) d.Add(ThamSoTa.CACH[i] + " = " + So(q[i], 3) + " m³/s" + (Hk.Chu(k.He.Ts, "TA_CACH") == ThamSoTa.CACH[i] ? "  ◄ đang chọn" : ""));
                if (!double.IsNaN(k.Q13)) d.Add("Theo 1,3 m/s qua cửa mở (D.11) = " + So(k.Q13, 3) + " m³/s");
            }
            if (k.CoQuat)
            {
                d.Add("Quạt: Q = " + SoVn.Viet(k.QQuat, 0) + " m³/h; H = " + So(k.HChon, 1) + " Pa (cần " + So(CongThucTa.LenTren(k.HCan, 1), 1) + "); động cơ ≥ " + So(CongThucTa.LenTren(k.Kw, 2), 2) + " kW");
                d.Add("Trục " + Hk.VietCo(k.Rong, k.Cao) + "; miệng " + Hk.VietCo(k.RongMieng, k.CaoMieng) + " mm" + (double.IsNaN(k.AVan) ? "" : "; van xả áp: " + (k.AVan > 0 ? "cần " + KqTa.VanM2(k.GhiVan()) : "không cần")));
            }
            d.AddRange(k.So.GhiChu.FindAll(delegate(string s) { return s.StartsWith("Cột Số cửa mở", StringComparison.Ordinal); }));
            foreach (PhepKiem p in k.So.Kiem)
                if (p.Muc == MucDat.KhongDat || p.Muc == MucDat.CanhBao)
                    d.Add(SoTinh.ChuMuc(p.Muc) + " · " + p.Ten + ": " + p.GiaTri + " (cần " + p.DieuKien + "). " + p.GhiChu);
        }

        /// Ô thiếu nền cam, ô sai nền đỏ + lý do. Hỏi lõi từng cửa một để biết lỗi của dòng nào, không chép lại miền trị số ở đây.
        void ToMauCua(bool coLoi)
        {
            foreach (DataGridViewRow r in g.Rows)
            {
                string[] tip = new string[TEN_LOI.Length];
                CuaTa c = r.Tag as CuaTa;
                if (coLoi && c != null && !c.Trong())
                {
                    CuaTa mot = new CuaTa();
                    string[] o = c.O();
                    o[0] = "x";
                    mot.DatO(o);
                    HeTa h = new HeTa { Loai = he.Loai, Ts = he.Ts };
                    h.Cua.Add(mot);
                    foreach (string l in PhienTangAp.TinhHe(h).Loi)
                    {
                        if (!l.StartsWith("x: ", StringComparison.Ordinal)) continue;
                        string cau = l.Substring(3), ten = cau.StartsWith("thiếu ", StringComparison.Ordinal) ? cau.Substring(6) : cau;
                        int cot = -1;
                        for (int i = 1; i < TEN_LOI.Length; i++) if (ten.StartsWith(TEN_LOI[i], StringComparison.Ordinal) && (cot < 0 || TEN_LOI[i].Length > TEN_LOI[cot].Length)) cot = i;
                        if (cot > 0) tip[cot] = cau;
                    }
                }
                for (int i = 1; i < tip.Length; i++)
                {
                    DataGridViewCellStyle s = r.Cells[i].Style;
                    s.BackColor = tip[i] == null ? Color.Empty : tip[i].StartsWith("thiếu", StringComparison.Ordinal) ? NEN_THIEU : NEN_LOI;
                    s.ForeColor = tip[i] == null ? Color.Empty : Color.Black;
                    r.Cells[i].ToolTipText = tip[i] ?? "";
                }
            }
        }

        /// Ảnh sơ đồ nặng: chỉ dựng khi thẻ đang mở.
        void VeSoDo()
        {
            if (dangXep || !anhCu || kq == null || (the.SelectedTab != tSd && thePhai.SelectedTab != tSd)) return;
            anhCu = false;
            soDo.Dat(kq.Loi.Count > 0 ? null : PhienTangAp.Anh(kq), "Chưa có sơ đồ: nhập đủ số liệu của mọi hệ trước.");
        }

        /// Ảnh lăn chuột để phóng, kéo để dời, bấm đúp để vừa khung.
        class KhungAnh : Panel
        {
            Image anh;
            string thieu = "";
            float tl = 0, x, y;         // tl = 0: vừa khung
            Point truoc;

            public KhungAnh() { Dock = DockStyle.Fill; BackColor = Color.White; DoubleBuffered = true; ResizeRedraw = true; }

            /// png null ⇒ hiện câu thieu. Đang phóng chỗ nào thì ảnh mới vẫn ở chỗ đó.
            public void Dat(byte[] png, string cauThieu)
            {
                if (anh != null) anh.Dispose();
                anh = png == null ? null : Image.FromStream(new MemoryStream(png));
                thieu = cauThieu;
                Invalidate();
            }

            void Vua()
            {
                tl = Math.Max(0.01f, Math.Min((float)ClientSize.Width / anh.Width, (ClientSize.Height - 20f) / anh.Height));
                x = (ClientSize.Width - anh.Width * tl) / 2; y = 20;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                if (anh == null) { TextRenderer.DrawText(e.Graphics, thieu, GiaoDien.Chu, ClientRectangle, Color.Black, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak); return; }
                float giu = tl;
                if (tl == 0) Vua();
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.DrawImage(anh, x, y, anh.Width * tl, anh.Height * tl);
                tl = giu;
                e.Graphics.FillRectangle(Brushes.White, 0, 0, ClientSize.Width, 20);
                TextRenderer.DrawText(e.Graphics, "Lăn chuột: phóng · kéo: dời · bấm đúp: vừa khung", GiaoDien.Nho, new Point(4, 3), Color.DimGray);
            }

            protected override void OnMouseWheel(MouseEventArgs e)
            {
                base.OnMouseWheel(e);
                if (anh == null) return;
                if (tl == 0) Vua();
                float moi = Math.Max(0.05f, Math.Min(8f, tl * (float)Math.Pow(1.2, e.Delta / 120.0)));
                x = e.X - (e.X - x) * moi / tl; y = e.Y - (e.Y - y) * moi / tl; // điểm dưới con trỏ đứng yên
                tl = moi;
                Invalidate();
            }
            protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); Focus(); truoc = e.Location; }
            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                if (anh == null || e.Button == MouseButtons.None || e.Location == truoc) return;
                if (tl == 0) Vua();
                x += e.X - truoc.X; y += e.Y - truoc.Y; truoc = e.Location;
                Invalidate();
            }
            protected override void OnMouseDoubleClick(MouseEventArgs e) { base.OnMouseDoubleClick(e); tl = 0; Invalidate(); }
            protected override void Dispose(bool disposing) { if (disposing && anh != null) anh.Dispose(); base.Dispose(disposing); }
        }
    }
}
