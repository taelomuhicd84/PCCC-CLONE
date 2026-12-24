// Cửa sổ "Mẫu block, layer" của sơ đồ chữa cháy: lưới ký hiệu (tên, ảnh, block mẫu) và lưới loại nét (tên, layer mẫu, màu); nút thay / trả về gốc gọi lệnh PCCC_MAUSODO,
// lệnh xong thì lưới nạp lại. Không xử lý bản vẽ ở đây. C# 5.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Autodesk.AutoCAD.ApplicationServices;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public class CuaSoMauSoDo : Form
    {
        static CuaSoMauSoDo the;
        readonly Form chu; // cửa sổ Tính toán đã mở cửa sổ này: cất cùng lúc khi lệnh chờ chọn trên bản vẽ
        readonly DataGridView gKhoi = GiaoDien.Bang(), gLop = GiaoDien.Bang();
        readonly Label trangThai = new Label();

        public static void Mo(Form chu)
        {
            if (the == null || the.IsDisposed) { the = new CuaSoMauSoDo(chu); AcApp.ShowModelessDialog(the); } else { the.NapLai(); the.Show(); }
            the.Activate();
        }

        /// PCCC_MAUSODO nhánh Mo gọi (Lenh.TT_GoiUi). Mở bản vẽ được khi AutoCAD rảnh, trong lệnh thì không; đang mở rồi thì chuyển sang.
        public static void MoFile(string file)
        {
            EventHandler ranh = null;
            ranh = delegate
            {
                AcApp.Idle -= ranh;
                GiaoDien.An(delegate
                {
                    foreach (Document d in AcApp.DocumentManager) if (string.Equals(d.Name, file, StringComparison.OrdinalIgnoreCase)) { AcApp.DocumentManager.MdiActiveDocument = d; return; }
                    AcApp.DocumentManager.Open(file, false);
                });
            };
            AcApp.Idle += ranh;
        }

        CuaSoMauSoDo(Form chu)
        {
            this.chu = chu;
            Text = "Mẫu block, layer của sơ đồ chữa cháy";
            Size = new Size(1100, 700); MinimumSize = new Size(1000, 420); StartPosition = FormStartPosition.CenterScreen; ShowInTaskbar = false;
            Font = GiaoDien.Chu; BackColor = GiaoDien.Nen; ForeColor = GiaoDien.ChuDam;

            gKhoi.RowTemplate.Height = 56;
            gKhoi.Columns.Add(GiaoDien.Cot("Tên thiết bị", 220, false));
            DataGridViewImageColumn anh = new DataGridViewImageColumn(); anh.HeaderText = "Ảnh"; anh.Width = 110; anh.ImageLayout = DataGridViewImageCellLayout.Normal; gKhoi.Columns.Add(anh);
            gKhoi.Columns.Add(GiaoDien.Cot("Block mẫu", 170, false));
            gLop.Columns.Add(GiaoDien.Cot("Loại nét", 180, false)); gLop.Columns.Add(GiaoDien.Cot("Layer mẫu", 210, false)); gLop.Columns.Add(GiaoDien.Cot("Màu", 80, true));
            foreach (DataGridView g in new DataGridView[] { gKhoi, gLop }) { g.ReadOnly = true; g.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; g.Columns[0].DefaultCellStyle.WrapMode = DataGridViewTriState.True; }

            SplitContainer hai = new SplitContainer(); hai.Dock = DockStyle.Fill; hai.Size = new Size(1080, 600); hai.SplitterDistance = 560;
            Ben(hai.Panel1, gKhoi, "Thay block…", "Block", "Trả ký hiệu về gốc");
            Ben(hai.Panel2, gLop, "Thay layer…", "Layer", "Trả loại nét về gốc");
            FlowLayoutPanel duoi = CuaSoTinhToan.Dai();
            Nut(duoi, "Mở file mẫu", delegate { Gui("Mo ", false); });
            Nut(duoi, "Trả tất cả về gốc", delegate
            {
                if (MessageBox.Show("Bỏ hết ký hiệu, layer đã thay, trở về mẫu gốc?\nFile mẫu cũ được cất cùng chỗ, tên MAU_SO_DO_cu_<ngày giờ>.", "TKPCCC — Mẫu sơ đồ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) Gui("Goc Tatca Co ", false);
            });
            trangThai.AutoSize = true; trangThai.Padding = new Padding(4, 8, 4, 2);
            trangThai.Text = "Chọn một dòng, bấm Thay rồi chọn block hoặc đối tượng trên bản vẽ. Sơ đồ vẽ lần sau dùng mẫu mới.";
            duoi.Controls.Add(trangThai);
            Controls.Add(hai); Controls.Add(duoi);
            GiaoDien.DangMo.Add(this);
            FormClosed += delegate { GiaoDien.DangMo.Remove(this); };
            NapLai();
        }

        void Ben(Control cha, DataGridView g, string chuThay, string loai, string chuGoc)
        {
            FlowLayoutPanel p = CuaSoTinhToan.Dai();
            Nut(p, chuThay, delegate { if (g.CurrentRow != null) Gui(loai + " " + g.CurrentRow.Tag + "\n", true); });
            Nut(p, chuGoc, delegate { if (g.CurrentRow != null) Gui("Goc " + loai + " " + g.CurrentRow.Tag + "\n", false); });
            cha.Controls.Add(g); cha.Controls.Add(p);
        }

        static void Nut(FlowLayoutPanel p, string chu, Action viec)
        {
            Button b = new Button(); b.Text = chu; b.AutoSize = true; b.Height = 28;
            b.Click += delegate { GiaoDien.An(viec); };
            p.Controls.Add(b);
        }

        /// cat: lệnh chờ chọn trên bản vẽ ⇒ cất cửa sổ tới lúc lệnh xong hoặc huỷ.
        void Gui(string traLoi, bool cat)
        {
            if (AcApp.DocumentManager.MdiActiveDocument == null) { MessageBox.Show("Chưa mở bản vẽ nào trong AutoCAD.", "TKPCCC — Mẫu sơ đồ"); return; }
            List<Form> an = new List<Form>();
            if (cat) foreach (Form f in new Form[] { chu, this }) if (f != null && !f.IsDisposed && f.Visible) { f.Hide(); an.Add(f); }
            PhienThuyLuc.CauLenh = "";
            GiaoDien.GuiLenh("PCCC_MAUSODO " + traLoi, "PCCC_MAUSODO", delegate
            {
                foreach (Form f in an) if (!f.IsDisposed) f.Show();
                if (IsDisposed) return;
                NapLai();
                trangThai.Text = PhienThuyLuc.CauLenh == "" ? "Chưa đổi gì (lệnh bị huỷ)." : PhienThuyLuc.CauLenh;
            });
        }

        void NapLai()
        {
            Lenh.TT_NapMau();
            int k = gKhoi.CurrentRow == null ? 0 : gKhoi.CurrentRow.Index, l = gLop.CurrentRow == null ? 0 : gLop.CurrentRow.Index;
            foreach (DataGridViewRow r in gKhoi.Rows) ((Image)r.Cells[1].Value).Dispose();
            gKhoi.Rows.Clear(); gLop.Rows.Clear();
            foreach (KeyValuePair<string, string> p in MauSd.DsKhoi())
            {
                string tu; int r = gKhoi.Rows.Add(p.Value, Anh(p.Key), MauSd.Nguon.TryGetValue(p.Key, out tu) ? tu : "Hình gốc"); gKhoi.Rows[r].Tag = p.Key;
            }
            foreach (LoaiNet n in MauSd.Loai)
            {
                string goc = ""; foreach (string t in n.Lop.Keys) { goc = t; break; }
                string ten = MauSd.TenLop(goc); LopMau m; Color mau = VeGdi.MauAci(n.Lop[goc].Mau); string so = n.Lop[goc].Mau.ToString();
                if (MauSd.LopDoc.TryGetValue(ten, out m)) { mau = Color.FromArgb(255, Color.FromArgb(m.Argb)); so = m.Mau; }
                int r = gLop.Rows.Add(n.Ten, ten + (ten == goc && n.Lop.Count > 1 ? "\nvà " + (n.Lop.Count - 1) + " layer cùng loại" : ""), so); gLop.Rows[r].Tag = n.Khoa;
                if (ten == goc && n.Lop.Count > 1) { gLop.Rows[r].Height = 38; gLop.Rows[r].Cells[1].Style.WrapMode = DataGridViewTriState.True; }
                DataGridViewCellStyle s = gLop.Rows[r].Cells[2].Style; s.BackColor = s.SelectionBackColor = mau; s.ForeColor = s.SelectionForeColor = 0.299 * mau.R + 0.587 * mau.G + 0.114 * mau.B > 110 ? Color.Black : Color.White;
            }
            if (k < gKhoi.Rows.Count) gKhoi.CurrentCell = gKhoi.Rows[k].Cells[0];
            if (l < gLop.Rows.Count) gLop.CurrentCell = gLop.Rows[l].Cells[0];
        }

        static Image Anh(string khoa)
        {
            HinhPhang h = new HinhPhang(); h.Lop[""] = new LopPhang(); KhoiPhang k = new KhoiPhang(); k.Ten = khoa; h.Khoi.Add(k);
            using (MemoryStream m = new MemoryStream(VeGdi.Png(h, 104, 52))) using (Image i = Image.FromStream(m)) return new Bitmap(i);
        }
    }
}
