// Cửa sổ nút "?": nạp file tri thức .md → HTML (MdHtml) vào WebBrowser, cuộn tới neo (id tiêu đề / hàng bảng "r-<mã>") và tô dòng đó. C# 5.
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TKPCCC.TinhToan
{
    public static class CuaSoTroGiup
    {
        static Form khung;
        static WebBrowser web;
        static string neoCho;

        /// neo null = đầu trang. Không có file ⇒ MessageBox nêu đường dẫn đã tìm.
        public static void Mo(string fileMd, string neo, string tieuDe)
        {
            if (string.IsNullOrEmpty(fileMd) || !File.Exists(fileMd))
            {
                MessageBox.Show("Không tìm thấy file trợ giúp" + (string.IsNullOrEmpty(fileMd) ? "" : ": " + fileMd) + ".\n\nCách sửa: "
                    + TimDuLieu.MoTaCachTim(), "TKPCCC — Trợ giúp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string md;
            try { md = TimDuLieu.DocChu(fileMd); }
            catch (Exception ex)
            {
                MessageBox.Show("Không đọc được " + fileMd + ": " + ex.Message, "TKPCCC — Trợ giúp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (khung == null || khung.IsDisposed) Tao();
            khung.Text = "Trợ giúp — " + (string.IsNullOrEmpty(tieuDe) ? Path.GetFileName(fileMd) : tieuDe);
            neoCho = neo;
            web.DocumentText = MdHtml.Doi(md, khung.Text);
            if (!khung.Visible) Autodesk.AutoCAD.ApplicationServices.Application.ShowModelessDialog(khung);
            if (khung.WindowState == FormWindowState.Minimized) khung.WindowState = FormWindowState.Normal;
            khung.Activate();
        }

        static void Tao()
        {
            khung = new Form();
            khung.Size = new Size(820, 720);
            khung.StartPosition = FormStartPosition.CenterScreen;
            khung.ShowInTaskbar = false;
            khung.Font = GiaoDien.Chu;
            web = new WebBrowser();
            web.Dock = DockStyle.Fill;
            web.ScriptErrorsSuppressed = true;
            web.AllowWebBrowserDrop = false;
            web.IsWebBrowserContextMenuEnabled = true;
            web.DocumentCompleted += delegate { CuonToiNeo(); };
            khung.Controls.Add(web);
        }

        static void CuonToiNeo()
        {
            if (web == null || web.Document == null || string.IsNullOrEmpty(neoCho)) return;
            HtmlElement e = web.Document.GetElementById(neoCho);
            if (e == null)
            {
                khung.Text += "  (chưa có mục " + neoCho + " trong file — hiện đầu trang)";
                return;
            }
            e.ScrollIntoView(true);
            e.SetAttribute("className", "chon"); // CSS tr.chon td: tô dòng tham số đang hỏi
        }
    }
}
