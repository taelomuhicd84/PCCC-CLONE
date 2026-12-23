// Khung giả thay AutoCAD, Lenh, BanQuyen, GiaoDien cho thu_trang.ps1: đủ để dựng trang thật (TrangThuyLuc, TrangAcQuy) ngoài AutoCAD. Trang gọi thêm hàm nào thì thêm vào đây.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
namespace Autodesk.AutoCAD.ApplicationServices
{
    public class Document { public string Name = "a.dwg"; }
    public class DocumentCollection { public Document MdiActiveDocument = new Document(); }
    public static class Application { public static DocumentCollection DocumentManager = new DocumentCollection(); public static void ShowModelessDialog(Form f) { } }
}
namespace Autodesk.AutoCAD.ApplicationServices.Core
{
    public static class Application { public static DocumentCollection DocumentManager { get { return Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager; } } }
}
namespace TKPCCC
{
    // bản thật: dấu trong Document.UserData (LenhThuyLuc.cs); ở đây theo tên, DoiTen giả lập "đã lưu tên khác"
    public class Lenh { public static bool LuuTenKhac; public static bool TT_CungBanVe(Autodesk.AutoCAD.ApplicationServices.Document d) { if (LuuTenKhac) { TKPCCC.TinhToan.ThuyLuc.PhienThuyLuc.DoiTen(d.Name, ""); return true; } return string.Equals(TKPCCC.TinhToan.ThuyLuc.PhienThuyLuc.BanVe, d.Name, StringComparison.OrdinalIgnoreCase); }
        public static bool TT_AcQuyCungBanVe(Autodesk.AutoCAD.ApplicationServices.Document d) { return !TKPCCC.TinhToan.AcQuy.PhienAcQuy.KhacBanVe(d.Name); } }
    static class BanQuyen { public static bool ChoChay() { return true; } }
    static class GiaoDien
    {
        public static Color Xanh = Color.SteelBlue, XanhDam = Color.Navy, XanhNhat = Color.LightBlue, Nen = Color.WhiteSmoke, The = Color.White, Vien = Color.Gray, LuoiKe = Color.LightGray, ChuDam = Color.Black, ChuMo = Color.Gray;
        public static string ChuDe = "sang";
        public static readonly Font Chu = new Font("Segoe UI", 9f), Dam = new Font("Segoe UI", 9f, FontStyle.Bold), Nho = new Font("Segoe UI", 8f);
        public static List<string> Lenh = new List<string>();
        public static void An(Action viec) { try { viec(); } catch (Exception ex) { Console.WriteLine("  [NGOAI LE] " + ex); } }
        public static void GuiLenh(string lenh, string cho, Action sau) { Lenh.Add(lenh); }
        public static DataGridView Bang()
        {
            DataGridView g = new DataGridView();
            g.Dock = DockStyle.Fill; g.AllowUserToAddRows = false; g.AllowUserToDeleteRows = false; g.AllowUserToResizeRows = false; g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect; g.MultiSelect = false; g.EnableHeadersVisualStyles = false;
            g.DefaultCellStyle.BackColor = The; g.DefaultCellStyle.ForeColor = ChuDam;
            typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(g, true, null);
            return g;
        }
        public static DataGridViewTextBoxColumn Cot(string ten, int rong, bool giua)
        {
            DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn(); c.HeaderText = ten; c.Width = rong; c.SortMode = DataGridViewColumnSortMode.NotSortable; c.ReadOnly = true; return c;
        }
    }
}
namespace TKPCCC.TinhToan
{
    public interface ITrangTinh { void MoLai(); }
    public static class CuaSoTinhToan { public static string FileTriThuc(string ma) { return TimDuLieu.FileTriThuc(ma == "16" ? "16_AC_QUY_BAO_CHAY.md" : "10_THUY_LUC.md"); } }
}
