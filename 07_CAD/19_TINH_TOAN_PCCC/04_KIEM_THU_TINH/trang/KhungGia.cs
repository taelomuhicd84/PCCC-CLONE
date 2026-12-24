// Khung giả thay AutoCAD, Lenh, BanQuyen, GiaoDien cho thu_trang.ps1: đủ để dựng cửa sổ thật (CuaSoTinhToan) và các trang ngoài AutoCAD. Trang gọi thêm hàm nào thì thêm vào đây.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
namespace Autodesk.AutoCAD.ApplicationServices
{
    public class Document { public string Name = "a.dwg"; }
    public class DocumentCollection { public Document MdiActiveDocument = new Document(); }
    public static class Application { public static DocumentCollection DocumentManager = new DocumentCollection(); public static void ShowModelessDialog(Form f) { f.Show(); } }
}
namespace Autodesk.AutoCAD.ApplicationServices.Core
{
    public static class Application { public static DocumentCollection DocumentManager { get { return Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager; } } }
}
namespace Autodesk.AutoCAD.Runtime
{
    public class CommandMethodAttribute : Attribute { public CommandMethodAttribute(string s) { } }
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)] public class CommandClassAttribute : Attribute { public CommandClassAttribute(Type t) { } }
}
namespace TKPCCC
{
    // bản thật: dấu trong Document.UserData (LenhThuyLuc.cs); ở đây theo tên, DoiTen giả lập "đã lưu tên khác"
    public class Lenh { public static bool LuuTenKhac; public static bool TT_CungBanVe(Autodesk.AutoCAD.ApplicationServices.Document d) { if (LuuTenKhac) { TKPCCC.TinhToan.ThuyLuc.PhienThuyLuc.DoiTen(d.Name, ""); return true; } return string.Equals(TKPCCC.TinhToan.ThuyLuc.PhienThuyLuc.BanVe, d.Name, StringComparison.OrdinalIgnoreCase); }
        public static bool TT_AcQuyCungBanVe(Autodesk.AutoCAD.ApplicationServices.Document d)
        {
            if (LuuTenKhac) { TKPCCC.TinhToan.AcQuy.PhienAcQuy.BanVe = d.Name; TKPCCC.TinhToan.AcQuy.PhienAcQuy.ThuMucKq = "thu muc moi"; return true; }
            return !TKPCCC.TinhToan.AcQuy.PhienAcQuy.KhacBanVe(d.Name);
        } }
    static class BanQuyen { public static bool ChoChay() { return true; } }
    static class GiaoDien
    {
        public static Color Xanh = Color.SteelBlue, XanhDam = Color.Navy, XanhNhat = Color.LightBlue, Nen = Color.WhiteSmoke, The = Color.White, Vien = Color.Gray, LuoiKe = Color.LightGray, ChuDam = Color.Black, ChuMo = Color.Gray;
        public static string ChuDe = "sang";
        public static readonly Font Chu = new Font("Segoe UI", 9f), Dam = new Font("Segoe UI", 9f, FontStyle.Bold), Nho = new Font("Segoe UI", 8f);
        public static readonly List<Control> DangMo = new List<Control>();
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
