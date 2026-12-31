// Chỉ cho thu_bot.ps1: thư mục dự án của khung Bot chat (mã thật 12_BOT_CHAT/, API AutoCAD giả ở cuối tệp). Không hiện cửa sổ, không gọi claude, agy thật.
// AI tự sửa tệp trong thư mục làm việc (--permission-mode acceptEdits): khung ghi dự án nào thì phải chạy đúng ở đó, không được thì báo.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace TKPCCC
{
    partial class BotChat
    {
        public string TNut { get { return nutDuAn.Text.Replace("▾", "").Trim(); } }
        public string TLam { get { return ThuMucLam(); } }
        public int TGanDay { get { return duAnDs.Count + thuMuc.Count + skill.Count; } }
        public void TDoi(string d) { DoiDuAn(d); }
        public string TGui() { return Gui("thu") ? "(da chay)" : trangThai.Text; }
        public string TNoi(string ra) { if (!Gui("thu")) return trangThai.Text; p.WaitForExit(20000); return File.ReadAllText(ra); }
        public string THang(string dangGo, params string[] ds) { foreach (string d in ds) hangCho.Enqueue(d); nhap.Text = dangGo; GuiHang(); return nhap.Text.Replace("\r\n", "|") + ", hang con " + hangCho.Count; }
    }

    static class ThuBotDuAn
    {
        static int loi;
        static void Kiem(bool dk, string ten) { Console.WriteLine((dk ? "DAT   " : "LOI   ") + ten); if (!dk) loi++; }
        static void Dat(string json) { File.WriteAllText(CaiDat.FileCaiDat, json, new UTF8Encoding(false)); }

        [STAThread]
        static int Main(string[] a)
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("TKPCCC_CAI_DAT"))) throw new Exception("thieu TKPCCC_CAI_DAT"); // chạy tay: đừng ghi vào cài đặt của người dùng
            string x = Path.Combine(a[0], "Dự án X"), y = Path.Combine(a[0], "Dự án Y"), cad = Path.Combine(a[0], "repo", "07_CAD"), goc = "{\"chat_ai\":\"gemini\"}"; // agy: thu_bot.ps1 đặt bản giả
            Directory.CreateDirectory(x); Directory.CreateDirectory(y);
            Dat(goc);
            using (BotChat b = new BotChat()) { b.TDoi(x); Kiem(b.TLam == x && b.TNut == "Dự án X", "chon du an: lam viec o do (" + b.TLam + ")"); }
            using (BotChat b = new BotChat()) Kiem(b.TLam == x && b.TNut == "Dự án X", "mo lai AutoCAD: con nho du an (" + b.TLam + ")");
            string hong = Path.Combine(a[0], "hong"), h;
            Directory.CreateDirectory(Path.Combine(hong, "agy", "bin")); File.WriteAllText(Path.Combine(hong, "agy", "bin", "agy.exe"), "");
            Environment.SetEnvironmentVariable("LOCALAPPDATA", hong);
            using (BotChat b = new BotChat()) { h = b.THang("dang go", "cau 2", "cau 3"); Kiem(h == "cau 2|cau 3|dang go, hang con 0", "CLI hong luc con hang cho: tra ca hang ve o nhap (" + h + ")"); }
            Environment.SetEnvironmentVariable("LOCALAPPDATA", a[0]);
            using (BotChat b = new BotChat()) { h = b.TNoi(Path.Combine(a[0], "agy", "bin", "cwd.txt")); Kiem(h == x, "gui that: AI chay o thu muc du an (" + h + ")"); }
            Dat(goc);
            using (BotChat b1 = new BotChat())
            using (BotChat b2 = new BotChat())
            {
                b1.TDoi(x); b2.TDoi(y);
                Kiem(b1.TLam == x && b2.TLam == y, "hai AutoCAD hai du an: khung nao lam o du an cua khung do (" + b1.TLam + ")");
                b2.TDoi(null);
                Kiem(b1.TLam == x && b2.TLam == cad && b2.TNut == "TKPCCC CAD", "AutoCAD kia ve mac dinh: khung nay giu du an (" + b1.TLam + ")");
                Directory.Delete(x);
                Kiem(b1.TGui().StartsWith("Không thấy thư mục dự án " + x) && b1.TLam == x, "mat thu muc du an: bao, khong chay o 07_CAD (" + b1.TGui() + ")");
                h = b1.THang("dang go", "cau 2", "cau 3");
                Kiem(h == "cau 2|cau 3|dang go, hang con 0", "mat thu muc luc con hang cho: tra ca hang ve o nhap (" + h + ")");
            }
            Dat("{\"chat_ai\":\"gemini\",\"chat_du_an\":\"D:Du anA\",\"chat_du_an_ds\":\"D:Du anA|D:HOSO\",\"chat_thu_muc\":\"D:Ho so\",\"chat_skill\":\"C:UsersA.claude\"}");
            using (BotChat b = new BotChat()) Kiem(b.TLam == cad && b.TNut == "TKPCCC CAD" && b.TGanDay == 0, "duong dan ban cu luu mat dau gach nguoc: bo, ve mac dinh (" + b.TNut + ", con " + b.TGanDay + " muc)");
            Console.WriteLine(loi == 0 ? "TAT CA DAT" : "CO " + loi + " LOI");
            return loi;
        }
    }
}

// ---------- API AutoCAD giả, đủ cho 12_BOT_CHAT/ biên dịch ----------
namespace Autodesk.AutoCAD.ApplicationServices
{
    public class Document
    {
        public string Name = "";
        public DatabaseServices.Database Database = new DatabaseServices.Database();
        public IDisposable LockDocument() { return new DatabaseServices.Transaction(); }
        public void SendStringToExecute(string s, bool a, bool b, bool c) { }
    }
    public class DocumentCollection : IEnumerable
    {
        public Document MdiActiveDocument { get { return null; } }
        public IEnumerator GetEnumerator() { return new List<Document>().GetEnumerator(); }
    }
    public class PreTranslateMessageEventArgs : EventArgs { public System.Windows.Interop.MSG Message; public bool Handled; }
    public delegate void PreTranslateMessageEventHandler(object s, PreTranslateMessageEventArgs e);
    public static class Application { public static event PreTranslateMessageEventHandler PreTranslateMessage { add { } remove { } } }
}
namespace Autodesk.AutoCAD.ApplicationServices.Core
{
    public static class Application { public static DocumentCollection DocumentManager = new DocumentCollection(); }
}
namespace Autodesk.AutoCAD.DatabaseServices
{
    public enum OpenMode { ForRead }
    public class RXClass { public string DxfName = ""; }
    public struct ObjectId { public bool IsValid { get { return false; } } public bool IsErased { get { return false; } } public RXClass ObjectClass { get { return new RXClass(); } } public long Handle { get { return 0; } } }
    public struct Point3d { public double X, Y; }
    public struct Extents3d { public Point3d MinPoint, MaxPoint; public void AddExtents(Extents3d x) { } }
    public class DBObject { }
    public class Entity : DBObject { public string Layer = ""; public Extents3d GeometricExtents; }
    public class BlockReference : Entity { public bool IsDynamicBlock; public ObjectId DynamicBlockTableRecord, BlockTableRecord; }
    public class BlockTableRecord : DBObject { public string Name = ""; }
    public class Transaction : IDisposable { public DBObject GetObject(ObjectId i, OpenMode m) { return null; } public void Commit() { } public void Dispose() { } }
    public class TransactionManager { public Transaction StartTransaction() { return new Transaction(); } }
    public class Database { public TransactionManager TransactionManager = new TransactionManager(); }
}
