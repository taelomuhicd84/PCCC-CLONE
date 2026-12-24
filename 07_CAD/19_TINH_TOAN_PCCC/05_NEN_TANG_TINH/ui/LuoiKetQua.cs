// Hiện các BangKq (mỗi bảng một thẻ) + danh sách PhepKiem, tô màu ĐẠT / CẢNH BÁO / KHÔNG ĐẠT. Chọn dòng bảng NÚT / ĐOẠN ⇒ ChonNhan(ô đầu). C# 5.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TKPCCC.TinhToan
{
    public class LuoiKetQua : UserControl
    {
        public event Action<string> ChonNhan;

        static readonly Color NEN_DAT = Color.FromArgb(198, 239, 206), NEN_CB = Color.FromArgb(255, 235, 156), NEN_KD = Color.FromArgb(255, 199, 206);

        TabControl the = new TabControl();
        readonly List<DataGridView> luoiNhan = new List<DataGridView>(); // bảng có nhãn nút / đoạn ở ô đầu

        public LuoiKetQua()
        {
            the.Dock = DockStyle.Fill;
            the.Visible = false; // chưa có bảng: bộ thẻ trống là một mảng sáng ở kiểu tối
            Controls.Add(the);
            Dock = DockStyle.Fill;
        }

        /// Dựng bộ thẻ mới rồi thay cả cụm: bỏ thẻ đang chọn của bộ cũ thì TabControl giành con trỏ, đang gõ ở lưới nhập là đứt. Đang xem thẻ thứ mấy thì vẫn thẻ đó.
        /// dau = bảng đứng trước cả bảng Kiểm tra (cảnh báo của phép tính); null = không có.
        public void Nap(List<BangKq> bang, List<PhepKiem> kiem, BangKq dau = null)
        {
            TabControl cu = the;
            the = new TabControl();
            the.Dock = DockStyle.Fill;
            luoiNhan.Clear();
            if (dau != null) NapBang(dau);
            if (kiem != null)
            {
                int kd = 0, cb = 0;
                foreach (PhepKiem k in kiem) { if (k.Muc == MucDat.KhongDat) kd++; else if (k.Muc == MucDat.CanhBao) cb++; }
                DataGridView g = Luoi(new string[] { "Kiểm", "Điều kiện", "Giá trị", "Kết luận", "Căn cứ", "Ghi chú" });
                foreach (PhepKiem k in kiem)
                {
                    int i = g.Rows.Add(k.Ten, k.DieuKien, k.GiaTri, SoTinh.ChuMuc(k.Muc), k.CanCu, k.GhiChu);
                    To(g.Rows[i], k.Muc);
                }
                Them(g, "Kiểm tra (" + kiem.Count + (kd > 0 ? ", " + kd + " không đạt" : "") + (cb > 0 ? ", " + cb + " cảnh báo" : "") + ")");
            }
            if (bang != null) foreach (BangKq b in bang) if (b != null) NapBang(b);
            if (cu.SelectedIndex > 0 && cu.SelectedIndex < the.TabPages.Count) the.SelectedIndex = cu.SelectedIndex;
            the.Visible = the.TabPages.Count > 0;
            Controls.Add(the);
            Controls.Remove(cu);
            cu.Dispose();
        }

        void NapBang(BangKq b)
        {
            int nCot = b.Cot != null ? b.Cot.Length : 0;
            foreach (string[] h in b.Hang) if (h != null && h.Length > nCot) nCot = h.Length;
            string[] cot = new string[Math.Max(1, nCot)];
            for (int c = 0; c < cot.Length; c++) cot[c] = b.Cot != null && c < b.Cot.Length ? b.Cot[c] : "";
            DataGridView g = Luoi(cot);
            if (cot.Length == 1) // bảng toàn câu chữ: xuống dòng theo bề rộng khung, không cuộn ngang
            {
                g.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                g.Columns[0].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
            for (int i = 0; i < b.Hang.Count; i++)
            {
                object[] o = new object[cot.Length];
                string[] h = b.Hang[i] ?? new string[0];
                for (int c = 0; c < o.Length; c++) o[c] = c < h.Length ? h[c] : "";
                int r = g.Rows.Add(o);
                To(g.Rows[r], i < b.MucHang.Count ? b.MucHang[i] : MucDat.ThongTin);
            }
            string ten = string.IsNullOrEmpty(b.Ten) ? "Bảng" : b.Ten;
            if (LaBangNhan(ten))
            {
                luoiNhan.Add(g);
                g.CellClick += delegate(object s, DataGridViewCellEventArgs e)
                {
                    if (e.RowIndex < 0) return;
                    string nhan = Convert.ToString(((DataGridView)s).Rows[e.RowIndex].Cells[0].Value);
                    Action<string> h2 = ChonNhan;
                    if (h2 != null && !string.IsNullOrEmpty(nhan)) GiaoDien.An(delegate { h2(nhan); });
                };
            }
            Them(g, ten);
        }

        static bool LaBangNhan(string ten)
        {
            string t = ChuVn.BoDau(ten).ToUpperInvariant();
            return t.StartsWith("NUT") || t.StartsWith("DOAN");
        }

        /// Chọn + cuộn tới dòng có ô đầu = nhan trong bảng NÚT hoặc ĐOẠN; không có ⇒ bỏ qua.
        public void ChonDong(string nhan)
        {
            if (string.IsNullOrEmpty(nhan)) return;
            foreach (DataGridView g in luoiNhan)
                foreach (DataGridViewRow r in g.Rows)
                {
                    if (!string.Equals(Convert.ToString(r.Cells[0].Value), nhan, StringComparison.Ordinal)) continue;
                    TabPage p = g.Parent as TabPage;
                    if (p != null) the.SelectedTab = p;
                    g.ClearSelection();
                    r.Selected = true;
                    g.CurrentCell = r.Cells[0];
                    try { g.FirstDisplayedScrollingRowIndex = Math.Max(0, r.Index - 3); } catch (InvalidOperationException) { } // lưới chưa hiện
                    return;
                }
        }

        static DataGridView Luoi(string[] cot)
        {
            DataGridView g = GiaoDien.Bang();
            g.ReadOnly = true;
            g.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            g.ShowCellToolTips = true;
            foreach (string c in cot) g.Columns.Add(GiaoDien.Cot(c ?? "", 90, false));
            return g;
        }

        static void To(DataGridViewRow r, MucDat m)
        {
            Color c = m == MucDat.Dat ? NEN_DAT : m == MucDat.CanhBao ? NEN_CB : m == MucDat.KhongDat ? NEN_KD : Color.Empty;
            if (c.IsEmpty) return;
            r.DefaultCellStyle.BackColor = c;
            r.DefaultCellStyle.ForeColor = Color.Black;
            r.DefaultCellStyle.SelectionBackColor = Color.FromArgb(c.R * 4 / 5, c.G * 4 / 5, c.B * 4 / 5);
            r.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        void Them(DataGridView g, string ten)
        {
            foreach (DataGridViewRow r in g.Rows)
            {
                int dong = 1;
                foreach (DataGridViewCell o in r.Cells) dong = Math.Max(dong, Convert.ToString(o.Value).Split('\n').Length);
                if (dong == 1) continue;
                r.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                r.Height += (dong - 1) * (GiaoDien.Chu.Height + 1);
            }
            TabPage p = CuaSoTinhToan.The(ten);
            p.Controls.Add(g);
            the.TabPages.Add(p);
        }
    }
}
