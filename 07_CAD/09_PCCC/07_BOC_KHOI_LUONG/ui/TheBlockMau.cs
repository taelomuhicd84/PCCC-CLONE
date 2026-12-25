// Thẻ Block mẫu: ảnh, mã, tên, block đang dùng; thay bằng block của người dùng, đổi tên, trả về mẫu, chèn, thay hết trên bản vẽ (cad/MauKl.cs làm). C# 5.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TKPCCC.TinhToan;

namespace TKPCCC.KhoiLuong
{
    public class TheBlockMau : TheKl
    {
        readonly DataGridView g = CuaSoKhoiLuong.Luoi(52);
        readonly ComboBox chonHe;
        readonly TextBox tim;
        List<string[]> ds = new List<string[]>(); // {mã, tên, tên mục, block đang dùng, "mau" | "cua_toi", file ảnh}
        bool dangNap;

        public TheBlockMau(CuaSoKhoiLuong cs) : base(cs)
        {
            FlowLayoutPanel nut = CuaSoTinhToan.Dai();
            CuaSoKhoiLuong.Nut(nut, "Lấy block của tôi…", delegate { Lam(m => cs.Gui("PCCC_KL_BLOCK Thay " + m[0] + "\n", "PCCC_KL_BLOCK", "Đã chạy xong lệnh thay block mẫu.")); });
            CuaSoKhoiLuong.Nut(nut, "Đổi tên", delegate { if (g.CurrentRow != null) { g.CurrentCell = g.CurrentRow.Cells["block"]; g.BeginEdit(true); } });
            CuaSoKhoiLuong.Nut(nut, "Trả về mẫu", delegate { Lam(m => Xong(Lenh.KL_TraMau(m[0]), "Đã trả " + m[1] + " về block mẫu.")); });
            CuaSoKhoiLuong.Nut(nut, "Chèn vào bản vẽ", delegate { Lam(m => cs.Gui("PCCC_DAT " + m[0] + "\n", "PCCC_DAT", "Đã chạy xong lệnh chèn.")); });
            CuaSoKhoiLuong.Nut(nut, "Thay hết trên bản vẽ", delegate { Lam(ThayHet); });
            chonHe = CuaSoKhoiLuong.HopChon(nut, 220, Hien, "Tất cả mục");
            tim = CuaSoKhoiLuong.OTim(nut, Hien);

            CuaSoKhoiLuong.CotAnh(g);
            CuaSoKhoiLuong.Gian(CuaSoKhoiLuong.Cot(g, "ten", "Tên thiết bị", 260, false, false), 220);
            CuaSoKhoiLuong.Cot(g, "ma", "Mã", 150, false, false);
            CuaSoKhoiLuong.Cot(g, "he", "Mục", 230, false, false);
            CuaSoKhoiLuong.Cot(g, "block", "Block đang dùng", 200, false, true).ToolTipText = "Bấm đúp để đổi tên; số đếm vẫn theo mã";
            CuaSoKhoiLuong.Cot(g, "nguon", "Nguồn", 90, true, false);
            g.CellEndEdit += delegate(object s, DataGridViewCellEventArgs e) { if (!dangNap) GiaoDien.An(delegate { DoiTen(g.Rows[e.RowIndex]); }); };
            Controls.Add(g); Controls.Add(nut);
            Disposed += delegate { XoaAnh(); };
        }

        void Lam(Action<string[]> viec) { if (g.CurrentRow != null) viec((string[])g.CurrentRow.Tag); }

        void XoaAnh() { foreach (DataGridViewRow r in g.Rows) { Image i = r.Cells["anh"].Value as Image; if (i != null) i.Dispose(); } }

        public override void Nap(PhienKl p)
        {
            BoDuLieu d = Lenh.KL_DuLieu();
            ds = Lenh.KL_DsMauBlock();
            foreach (string[] m in ds) if (d.Tim(m[0]) != null) m[2] = d.TenMuc(d.Tim(m[0]).Muc); // danh mục chỉ trả mã hệ: hiện tên mục như thẻ Khối lượng
            string cu = (string)chonHe.SelectedItem;
            dangNap = true;
            try
            {
                chonHe.Items.Clear(); chonHe.Items.Add("Tất cả mục");
                foreach (string h in ds.Select(m => m[2]).Distinct()) chonHe.Items.Add(h);
                chonHe.SelectedIndex = Math.Max(0, chonHe.Items.IndexOf(cu));
            }
            finally { dangNap = false; }
            Hien();
        }

        void Hien()
        {
            if (dangNap) return;
            string khoa = g.CurrentRow == null ? "" : ((string[])g.CurrentRow.Tag)[0];
            dangNap = true;
            try
            {
                XoaAnh();
                g.Rows.Clear();
                foreach (string[] m in ds)
                {
                    if ((chonHe.SelectedIndex > 0 && m[2] != (string)chonHe.SelectedItem) || !CuaSoKhoiLuong.Khop(tim.Text, m[0], m[1], m[3])) continue;
                    DataGridViewRow r = g.Rows[g.Rows.Add(CuaSoKhoiLuong.DocAnh(m[5]), m[1], m[0], m[2], m[3], m[4] == "mau" ? "Mẫu" : "Của tôi")];
                    r.Tag = m;
                    if (m[4] != "mau" || m[3] != m[0]) CuaSoKhoiLuong.To(r.Cells["block"].Style, CuaSoKhoiLuong.NEN_GO);
                    if (m[0] == khoa) g.CurrentCell = r.Cells["ten"];
                }
            }
            finally { dangNap = false; }
        }

        // Nạp lại lưới ngay trong CellEndEdit gây gọi lồng: hoãn ra ngoài sự kiện.
        void Xong(string loi, string cau)
        {
            if (loi == "") BeginInvoke((Action)delegate { GiaoDien.An(delegate { Nap(Cs.Phien); }); });
            if (Cs.Duoc(loi)) Cs.DaSua(cau);
        }

        void DoiTen(DataGridViewRow r)
        {
            string[] m = (string[])r.Tag; string ten = CuaSoKhoiLuong.O(r, "block");
            if (ten == m[3]) return;
            r.Cells["block"].Value = m[3];
            if (ten != "") Xong(Lenh.KL_DoiTenBlock(m[0], ten), "Đã đổi tên block " + m[3] + " thành " + ten + ".");
        }

        void ThayHet(string[] m)
        {
            if (MessageBox.Show("Thay mọi ký hiệu \"" + m[1] + "\" trên bản vẽ đang mở bằng block " + m[3] + "?\nVị trí, góc xoay, layer giữ nguyên. Bấm U trong AutoCAD để lùi lại.", CuaSoKhoiLuong.TIEU_DE,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string bao, loi = Lenh.KL_ThayBanVe(m[0], out bao);
            Xong(loi, bao);
        }
    }
}
