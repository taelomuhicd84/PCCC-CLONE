// Bảng "Thay block" của trang Hút khói: chín vai trò phụ kiện ống gió, ảnh block đang dùng; nút lấy block trên bản vẽ, nút trả về mẫu. Chỉ chọn lệnh, trang gửi (PCCC_TT_HK_THAYBLOCK ở cad/TuDongHk.cs). C# 5.
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC.TinhToan.HutKhoi
{
    public class BangThayBlockHk : Form
    {
        static readonly string[][] VAI_TRO = {
            new[] { "HK_ONG", "Ống thẳng" }, new[] { "HK_CO", "Co" }, new[] { "HK_TE", "Tê" }, new[] { "HK_THAP", "Thập, bốn nhánh" }, new[] { "HK_CHAC", "Chạc hai nhánh" },
            new[] { "HK_CON", "Côn thu" }, new[] { "HK_MIENG", "Miệng hút" }, new[] { "HK_VAN", "Van chặn lửa" }, new[] { "HK_QUAT", "Quạt, trục đứng" } };

        public string LenhChon;                                         // lệnh trang phải gửi; null = đóng bảng, không làm gì

        public BangThayBlockHk()
        {
            Text = "TKPCCC — Thay block phụ kiện ống gió";
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = MinimizeBox = ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(714, 668);
            Font = GiaoDien.Chu; BackColor = GiaoDien.Nen; ForeColor = GiaoDien.ChuDam;
            Label dau = new Label();
            dau.Text = "Block động có đúng tên tham số như block mẫu thì đổi cỡ theo ống; block khác thì máy co giãn cho khít. Thay xong máy vẽ lại mọi hệ đang giữ; các bản vẽ sau cũng dùng block này.";
            dau.Dock = DockStyle.Top; dau.Height = 44; dau.Padding = new Padding(8, 6, 8, 0);
            FlowLayoutPanel luoi = new FlowLayoutPanel();
            luoi.Dock = DockStyle.Fill; luoi.Padding = new Padding(4); luoi.AutoScroll = true;
            foreach (string[] v in VAI_TRO) luoi.Controls.Add(The(v[0], v[1]));
            Controls.Add(luoi); Controls.Add(dau);
        }

        Control The(string ma, string chu)
        {
            string ten = "", loi = null; Image anh = null;
            try
            {
                string f = Lenh.TT_HkAnhBlock(AcApp.DocumentManager.MdiActiveDocument, ma, out ten);
                if (f != null) using (MemoryStream s = new MemoryStream(File.ReadAllBytes(f))) using (Image a = Image.FromStream(s)) anh = new Bitmap(a); // không giữ file: lần mở sau ghi đè
            }
            catch (Exception ex) { loi = ex.Message; }
            TableLayoutPanel p = new TableLayoutPanel();
            p.Size = new Size(228, 198); p.Margin = new Padding(3); p.Padding = new Padding(4); p.BackColor = GiaoDien.The; p.ColumnCount = 1;
            Label dau = new Label { Text = chu, Font = GiaoDien.Dam, Dock = DockStyle.Fill, AutoEllipsis = true };
            Label duoi = new Label { Text = loi ?? (ten == ma ? "Block mẫu" : ten == "" ? "Không có block mẫu: cài lại plugin" : ten), Font = GiaoDien.Nho, ForeColor = GiaoDien.ChuMo, Dock = DockStyle.Fill, AutoEllipsis = true };
            PictureBox o = new PictureBox { Image = anh, SizeMode = PictureBoxSizeMode.Zoom, Dock = DockStyle.Fill };
            p.Controls.Add(dau, 0, 0); p.Controls.Add(o, 0, 1); p.Controls.Add(duoi, 0, 2);
            p.Controls.Add(Nut("Lấy block trên bản vẽ thay", ma + " Chon"), 0, 3);
            Button mau = Nut("Trả về mẫu", ma + " Mau");
            mau.Enabled = ten != ma;
            p.Controls.Add(mau, 0, 4);
            foreach (int cao in new int[] { 20, 0, 18, 31, 31 }) p.RowStyles.Add(cao == 0 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, cao));
            Disposed += delegate { if (anh != null) anh.Dispose(); };
            return p;
        }

        Button Nut(string chu, string vai)
        {
            Button b = new Button { Text = chu, Dock = DockStyle.Fill };
            b.Click += delegate { LenhChon = "PCCC_TT_HK_THAYBLOCK " + vai; Close(); };
            return b;
        }
    }
}
