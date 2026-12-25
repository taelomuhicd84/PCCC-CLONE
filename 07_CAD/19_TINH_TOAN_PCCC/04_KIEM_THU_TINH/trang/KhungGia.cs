// Khung giả thay AutoCAD, Lenh, BanQuyen cho thu_trang.ps1: đủ để dựng cửa sổ thật (CuaSoTinhToan), GiaoDien.cs thật (kiểu màu, gửi lệnh) và các trang ngoài AutoCAD. Trang gọi thêm hàm nào thì thêm vào đây.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
namespace Autodesk.AutoCAD.ApplicationServices
{
    public class CommandEventArgs : EventArgs { public string GlobalCommandName; }
    public delegate void CommandEventHandler(object s, CommandEventArgs e);
    public class Document
    {
        public string Name = "a.dwg"; public static List<string> Gui = new List<string>();
        public event CommandEventHandler CommandEnded, CommandCancelled, CommandFailed;
        public void SendStringToExecute(string s, bool a, bool b, bool c) { Gui.Add(s.Trim('\x03', ' ', '\n')); }
        /// Lệnh vừa gửi kết thúc (huy = người dùng bấm Esc), rồi AutoCAD rảnh.
        public void Xong(bool huy)
        {
            CommandEventArgs e = new CommandEventArgs(); e.GlobalCommandName = Gui[Gui.Count - 1].Split(' ')[0];
            CommandEventHandler h = huy ? CommandCancelled : CommandEnded; if (h != null) h(this, e);
            Application.Ranh();
        }
    }
    public class DocumentCollection : System.Collections.IEnumerable
    {
        public Document MdiActiveDocument = new Document(); public static List<string> DaMo = new List<string>();
        public System.Collections.IEnumerator GetEnumerator() { return new Document[] { MdiActiveDocument }.GetEnumerator(); }
        public Document Open(string f, bool chiDoc) { DaMo.Add(f); return MdiActiveDocument; }
    }
    public static class Application
    {
        public static DocumentCollection DocumentManager = new DocumentCollection(); public static void ShowModelessDialog(Form f) { f.Show(); }
        public static event EventHandler Idle; public static void Ranh() { EventHandler h = Idle; if (h != null) h(null, EventArgs.Empty); }
    }
}
namespace Autodesk.AutoCAD.ApplicationServices.Core
{
    public static class Application { public static DocumentCollection DocumentManager { get { return Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager; } } }
}
namespace Autodesk.AutoCAD.Internal { public static class Utils { public static void SetFocusToDwgView() { } } }
namespace Autodesk.AutoCAD.Runtime
{
    public class CommandMethodAttribute : Attribute { public CommandMethodAttribute(string s) { } }
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)] public class CommandClassAttribute : Attribute { public CommandClassAttribute(Type t) { } }
}
namespace TKPCCC
{
    // bản thật: dấu trong Document.UserData (LenhThuyLuc.cs); ở đây theo tên, DoiTen giả lập "đã lưu tên khác"
    public partial class Lenh { public static bool LuuTenKhac, NenSang; public static void TT_NapMau() { } public static bool TT_CungBanVe(Autodesk.AutoCAD.ApplicationServices.Document d) { if (LuuTenKhac) { TKPCCC.TinhToan.ThuyLuc.PhienThuyLuc.DoiTen(d.Name, ""); return true; } return string.Equals(TKPCCC.TinhToan.ThuyLuc.PhienThuyLuc.BanVe, d.Name, StringComparison.OrdinalIgnoreCase); }
        public static bool TT_AcQuyCungBanVe(Autodesk.AutoCAD.ApplicationServices.Document d)
        {
            if (LuuTenKhac) { TKPCCC.TinhToan.AcQuy.PhienAcQuy.BanVe = d.Name; TKPCCC.TinhToan.AcQuy.PhienAcQuy.ThuMucKq = "thu muc moi"; return true; }
            return !TKPCCC.TinhToan.AcQuy.PhienAcQuy.KhacBanVe(d.Name);
        }
        public static bool TT_TgCungBanVe(Autodesk.AutoCAD.ApplicationServices.Document d)
        {
            if (LuuTenKhac) { TKPCCC.TinhToan.ThongGio.PhienThongGio.BanVe = d.Name; return true; }
            return !TKPCCC.TinhToan.ThongGio.PhienThongGio.KhacBanVe(d.Name);
        }
        public static bool TT_HkCungBanVe(Autodesk.AutoCAD.ApplicationServices.Document d)
        {
            if (LuuTenKhac) { TKPCCC.TinhToan.HutKhoi.PhienHutKhoi.BanVe = d.Name; return true; }
            return !TKPCCC.TinhToan.HutKhoi.PhienHutKhoi.KhacBanVe(d.Name);
        }
        public static bool TT_DienCungBanVe(Autodesk.AutoCAD.ApplicationServices.Document d)
        {
            if (LuuTenKhac && TKPCCC.TinhToan.Dien.PhienDien.BanVe.Length > 0) { TKPCCC.TinhToan.Dien.PhienDien.BanVe = d.Name; return true; }
            return !TKPCCC.TinhToan.Dien.PhienDien.KhacBanVe(d.Name);
        }
        // bản thật ở TuDongHk.cs; ở đây vùng, hệ do ca thử đặt, ảnh block vẽ tạm một nét chéo
        public static List<TKPCCC.TinhToan.HutKhoi.VungTd> TT_HkVungTd = new List<TKPCCC.TinhToan.HutKhoi.VungTd>();
        static List<TKPCCC.TinhToan.ThamSo> ct = TKPCCC.TinhToan.HutKhoi.ThamSoHk.TaoCongTrinh();
        public static List<TKPCCC.TinhToan.ThamSo> TT_HkCongTrinh() { return ct; }
        public static string TT_HkTin = "";
        public static List<string> TT_HkDsHe() { return TKPCCC.TinhToan.HutKhoi.PhienHutKhoi.DsHe(); }
        public static bool TT_HkMoHe(string ten)
        {
            if (TKPCCC.TinhToan.HutKhoi.PhienHutKhoi.Vung.Count > 0) TKPCCC.TinhToan.HutKhoi.PhienHutKhoi.LuuHe();
            if (!TKPCCC.TinhToan.HutKhoi.PhienHutKhoi.MoHe(ten)) return false;
            TKPCCC.TinhToan.HutKhoi.PhienHutKhoi.LuuY.Add("Lưu ý của hệ " + ten + ".");
            return true;
        }
        public static string TT_HkAnhBlock(Autodesk.AutoCAD.ApplicationServices.Document doc, string vaiTro, out string ten)
        {
            ten = vaiTro == "HK_CO" ? "CO_CUA_TOI" : vaiTro;
            if (vaiTro == "HK_VAN") throw new Exception("block hỏng");
            string f = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "anh_" + vaiTro + ".png");
            using (Bitmap b = new Bitmap(120, 80)) { using (Graphics g = Graphics.FromImage(b)) using (Pen p = new Pen(NenSang ? Color.Black : Color.White, 3)) g.DrawLine(p, 5, 5, 115, 75); b.Save(f, System.Drawing.Imaging.ImageFormat.Png); }
            return f;
        } }
    static class BanQuyen { public static bool ChoChay() { return true; } }
}
