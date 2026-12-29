// Lưới tham số dùng chung: Tên · Ký hiệu · Giá trị · Đơn vị · Nguồn · ?; nhóm theo ThamSo.Nhom; tô màu theo nguồn; ô ngoài miền tô đỏ.
// CotHoi / NutHoi: cột "?" và hành vi nút "?" cho MỌI lưới khác (mỗi dòng mở trợ giúp đúng mã). C# 5.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace TKPCCC.TinhToan
{
    public class LuoiThamSo : UserControl
    {
        public string FileMd;                                  // nút ? mở CuaSoTroGiup.Mo(FileMd, ts.Neo(), ts.Ten)
        public event Action<ThamSo> DaSua;

        const int C_TEN = 0, C_KH = 1, C_GT = 2, C_DV = 3, C_NGUON = 4, C_HOI = 5;
        static readonly Color NEN_BAN_VE = Color.FromArgb(207, 226, 255), NEN_MAC_DINH = Color.FromArgb(222, 222, 222),
            NEN_TINH = Color.FromArgb(238, 238, 238), NEN_THIEU = Color.FromArgb(255, 204, 153), NEN_NGOAI = Color.FromArgb(255, 170, 170);

        readonly DataGridView g;
        readonly ToolTip goiY = new ToolTip();
        List<ThamSo> ds = new List<ThamSo>();
        bool dangVe; // VeDong đang gán ô: không phải người dùng sửa (Nap gọi trước khi có cửa sổ thì BeginInvoke ném lỗi)

        public LuoiThamSo()
        {
            g = GiaoDien.Bang();
            g.SelectionMode = DataGridViewSelectionMode.CellSelect;
            g.EditMode = DataGridViewEditMode.EditOnEnter;
            g.ShowCellToolTips = true;
            g.Columns.Add(GiaoDien.Cot("Tên", 260, false));
            g.Columns.Add(GiaoDien.Cot("Ký hiệu", 70, true));
            DataGridViewTextBoxColumn gt = GiaoDien.Cot("Giá trị", 130, false);
            gt.ReadOnly = false;
            g.Columns.Add(gt);
            g.Columns.Add(GiaoDien.Cot("Đơn vị", 80, true));
            g.Columns.Add(GiaoDien.Cot("Nguồn", 90, true));
            g.Columns.Add(CotHoi());
            g.Columns[C_TEN].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            g.Columns[C_TEN].MinimumWidth = 120; // cửa sổ hẹp: thanh cuộn ngang, không để cột Tên co về 0
            ChanLan(g);
            g.CellEndEdit += SauSua;
            g.CurrentCellDirtyStateChanged += delegate
            {
                if (g.IsCurrentCellDirty && g.CurrentCell is DataGridViewComboBoxCell) g.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            g.CellValueChanged += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (!dangVe && e.RowIndex >= 0 && e.ColumnIndex == C_GT && g.Rows[e.RowIndex].Cells[C_GT] is DataGridViewComboBoxCell) SauSua(s, e);
            };
            g.DataError += delegate(object s, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; }; // giá trị lạ trong hộp chọn: không hộp lỗi
            g.CellContentClick += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex < 0 || e.ColumnIndex != C_HOI) return;
                ThamSo ts = g.Rows[e.RowIndex].Tag as ThamSo;
                if (ts != null) GiaoDien.An(delegate { CuaSoTroGiup.Mo(FileMd, ts.Neo(), ts.Ten); });
            };
            Controls.Add(g);
            Dock = DockStyle.Fill;
        }

        /// Nạp danh sách (nhóm theo ThamSo.Nhom: hàng tiêu đề nhóm).
        public void Nap(List<ThamSo> danhSach)
        {
            ds = danhSach ?? new List<ThamSo>();
            g.SuspendLayout();
            g.Rows.Clear();
            string nhom = null;
            foreach (ThamSo ts in ds)
            {
                if (ts == null) continue;
                if (!string.IsNullOrEmpty(ts.Nhom) && ts.Nhom != nhom)
                {
                    nhom = ts.Nhom;
                    int h = g.Rows.Add(nhom, "", "", "", "", "");
                    DataGridViewRow r = g.Rows[h];
                    r.ReadOnly = true;
                    r.DefaultCellStyle.Font = GiaoDien.Dam;
                    r.DefaultCellStyle.BackColor = GiaoDien.Nen;
                    r.Cells[C_HOI] = new DataGridViewTextBoxCell(); // tiêu đề nhóm không có nút ?
                }
                int i = g.Rows.Add(ts.Ten, ts.KyHieu, ts.GiaTri, ts.DonVi, "", "?");
                g.Rows[i].Tag = ts;
                if (ts.LuaChon != null)
                {
                    DataGridViewComboBoxCell cb = new DataGridViewComboBoxCell();
                    cb.FlatStyle = FlatStyle.Flat;
                    cb.Items.AddRange(ts.LuaChon);
                    if (!string.IsNullOrEmpty(ts.GiaTri) && Array.IndexOf(ts.LuaChon, ts.GiaTri) < 0) cb.Items.Add(ts.GiaTri);
                    g.Rows[i].Cells[C_GT] = cb;
                }
                VeDong(g.Rows[i]);
            }
            g.ResumeLayout();
        }

        /// Vẽ lại giá trị + màu từ danh sách đang nạp (sau CapNhatTraBang). Số tham số đổi ⇒ nạp lại.
        public void LamMoi()
        {
            int n = 0;
            foreach (DataGridViewRow r in g.Rows) if (r.Tag is ThamSo) n++;
            int m = 0;
            foreach (ThamSo ts in ds) if (ts != null) m++;
            if (n != m) { Nap(ds); return; }
            foreach (DataGridViewRow r in g.Rows) if (r.Tag is ThamSo) VeDong(r);
        }

        void VeDong(DataGridViewRow r)
        {
            ThamSo ts = (ThamSo)r.Tag;
            DataGridViewComboBoxCell cb = r.Cells[C_GT] as DataGridViewComboBoxCell;
            if (cb != null && !string.IsNullOrEmpty(ts.GiaTri) && !cb.Items.Contains(ts.GiaTri)) cb.Items.Add(ts.GiaTri);
            dangVe = true;
            try { if (!Equals(r.Cells[C_GT].Value, ts.GiaTri)) r.Cells[C_GT].Value = ts.GiaTri; }
            finally { dangVe = false; }
            r.Cells[C_TEN].Value = ts.Ten;
            r.Cells[C_KH].Value = ts.KyHieu;
            ThamSo dv = (ts.DonVi ?? "").StartsWith("theo ", StringComparison.Ordinal) ? ds.Find(x => x != null && x.Ma == ts.DonVi.Substring(5)) : null; // "theo TL_K_DV": hiện đơn vị đang chọn ở ô đó
            r.Cells[C_DV].Value = dv == null ? ts.DonVi : dv.GiaTri;
            r.Cells[C_NGUON].Value = ThuyetMinhHtml.ChuNguon(ts.Nguon);
            r.Cells[C_GT].ReadOnly = ts.ChiDoc;
            Color nen;
            bool coMau = MauNguon(ts.Nguon, out nen);
            foreach (int c in new int[] { C_GT, C_NGUON })
            {
                r.Cells[c].Style.BackColor = coMau ? nen : Color.Empty;
                r.Cells[c].Style.ForeColor = coMau ? Color.Black : Color.Empty;
            }
            string ngoai = ts.NgoaiMien();
            if (ngoai.Length > 0) { r.Cells[C_GT].Style.BackColor = NEN_NGOAI; r.Cells[C_GT].Style.ForeColor = Color.Black; }
            string tip = ts.GhiChu ?? "";
            if (!string.IsNullOrEmpty(ts.CanCu)) tip += (tip.Length > 0 ? "\n" : "") + "Căn cứ: " + ts.CanCu;
            if (ts.Nguon == NguonSo.Thieu) tip = "THIẾU — phải nhập trước khi tính.\n" + tip;
            if (ngoai.Length > 0) tip = ngoai + "\n" + tip;
            if (!double.IsNaN(ts.Min) || !double.IsNaN(ts.Max))
                tip += "\nMiền hợp lệ: [" + (double.IsNaN(ts.Min) ? "-∞" : SoVn.VietGon(ts.Min, 6)) + "; " + (double.IsNaN(ts.Max) ? "+∞" : SoVn.VietGon(ts.Max, 6)) + "]";
            tip = DeDoc(ds, tip);
            r.Cells[C_GT].ToolTipText = tip.Trim();
            r.Cells[C_TEN].ToolTipText = (ts.Ten + "\n" + tip.Trim()).Trim(); // cột hẹp thì tên bị cắt
            r.Cells[C_NGUON].ToolTipText = string.IsNullOrEmpty(ts.CanCu) ? "" : "Căn cứ: " + ts.CanCu;
        }

        static bool MauNguon(NguonSo n, out Color c)
        {
            switch (n)
            {
                case NguonSo.BanVe: c = NEN_BAN_VE; return true;
                case NguonSo.MacDinh: c = NEN_MAC_DINH; return true;
                case NguonSo.Tinh: c = NEN_TINH; return true;
                case NguonSo.Thieu: c = NEN_THIEU; return true;
                default: c = Color.Empty; return false; // Nhập: màu ô thường
            }
        }

        void SauSua(object s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != C_GT) return;
            DataGridViewRow r = g.Rows[e.RowIndex];
            ThamSo ts = r.Tag as ThamSo;
            if (ts == null || ts.ChiDoc) return;
            string moi = Convert.ToString(r.Cells[C_GT].Value ?? "").Trim();
            if (moi == (ts.GiaTri ?? "") && ts.Nguon != NguonSo.Thieu) return;
            if (moi.Length == 0) { ts.GiaTri = ts.GiaTriMacDinh ?? ""; ts.Nguon = ts.GiaTri.Length == 0 ? ts.NguonTrong : NguonSo.MacDinh; }
            else if (moi == ts.GiaTri) return; // ô Thiếu rời đi mà không gõ gì
            else { ts.GiaTri = moi; ts.Nguon = NguonSo.Nhap; }
            // Báo SAU khi lưới xong sự kiện sửa (người nghe có thể gọi LamMoi / Nap: tránh gọi lồng SetCurrentCellAddressCore).
            BeginInvoke((MethodInvoker)delegate
            {
                if (IsDisposed) return;
                LamMoi(); // cả lưới: dòng khác có thể hiện đơn vị theo ô vừa đổi
                Action<ThamSo> h = DaSua;
                if (h != null) GiaoDien.An(delegate { h(ts); });
            });
        }

        /// Câu của lõi tính kèm mã ô: "(TL_K)" bỏ, "TL_K" đứng trong câu thay bằng tên ô.
        public static string DeDoc(List<ThamSo> ds, string s)
        {
            return Regex.Replace(s ?? "", @"\s*\(T[LS]_[A-Z0-9_]+\)|\bT[LS]_[A-Z0-9_]+", delegate(Match m)
            {
                if (m.Value[0] != 'T') return "";
                ThamSo t = ds == null ? null : ds.Find(x => x != null && x.Ma == m.Value);
                return t == null ? m.Value : "ô \"" + t.Ten + "\"";
            });
        }

        /// Hộp chọn mở ngay khi bấm vào ô: chưa xổ thì lăn chuột là cuộn bảng, không đổi lựa chọn. Dùng cho MỌI lưới có ô chọn.
        public static void ChanLan(DataGridView g)
        {
            g.EditingControlShowing += delegate(object s, DataGridViewEditingControlShowingEventArgs e)
            {
                e.Control.MouseWheel -= LanChuot; // lưới dùng lại một hộp cho mọi ô
                if (e.Control is ComboBox) e.Control.MouseWheel += LanChuot;
            };
        }

        static void LanChuot(object s, MouseEventArgs e)
        {
            if (((ComboBox)s).DroppedDown) return;
            ((HandledMouseEventArgs)e).Handled = true;
            DataGridView g = ((IDataGridViewEditingControl)s).EditingControlDataGridView;
            int dau = g.FirstDisplayedScrollingRowIndex;
            if (dau >= 0) g.FirstDisplayedScrollingRowIndex = Math.Max(0, Math.Min(g.Rows.Count - 1, dau - Math.Sign(e.Delta) * SystemInformation.MouseWheelScrollLines));
        }

        /// Cột nút "?" dùng chung cho MỌI lưới (đoạn, tầng, về bơm, ống theo DN, số quét, lưới tính nhanh): người dùng lưới bắt CellContentClick
        /// ở cột này rồi gọi NutHoi(file, mã lưới / mã tham số, tên).
        public static DataGridViewColumn CotHoi()
        {
            DataGridViewButtonColumn c = new DataGridViewButtonColumn();
            c.Name = "CotHoi";
            c.HeaderText = "?";
            c.Text = "?";
            c.UseColumnTextForButtonValue = true;
            c.Width = 30;
            c.FlatStyle = FlatStyle.Flat;
            c.SortMode = DataGridViewColumnSortMode.NotSortable;
            c.ToolTipText = "Trợ giúp dòng này (công thức, căn cứ)";
            return c;
        }

        /// = CuaSoTroGiup.Mo(fileMd, "r-" + ChuVn.Slug(ma), tieuDe); ma rỗng ⇒ đầu trang.
        public static void NutHoi(string fileMd, string ma, string tieuDe)
        {
            CuaSoTroGiup.Mo(fileMd, string.IsNullOrEmpty(ma) ? null : "r-" + ChuVn.Slug(ma), tieuDe);
        }
    }
}
