// Khung giả thay AutoCAD và các hàm Lenh.KL_* cho thu_kl_trang.ps1: đủ dựng cửa sổ Bóc khối lượng thật ngoài AutoCAD. Cửa sổ gọi thêm hàm nào thì thêm vào đây.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using TKPCCC.KhoiLuong;
namespace Autodesk.AutoCAD.ApplicationServices
{
    public class CommandEventArgs : EventArgs { public string GlobalCommandName; }
    public delegate void CommandEventHandler(object s, CommandEventArgs e);
    public class Document
    {
        public string Name = "thu.dwg"; public static List<string> Gui = new List<string>();
        public event CommandEventHandler CommandEnded, CommandCancelled, CommandFailed;
        public void SendStringToExecute(string s, bool a, bool b, bool c) { Gui.Add(s.Trim('\x03', ' ', '\n')); }
        /// Lệnh vừa gửi kết thúc (huy = người dùng bấm Esc), rồi AutoCAD rảnh.
        public void Xong(bool huy)
        {
            CommandEventArgs e = new CommandEventArgs(); e.GlobalCommandName = Gui[Gui.Count - 1].Split(' ')[0];
            CommandEventHandler h = huy ? CommandCancelled : CommandEnded; if (h != null) h(this, e);
            Application.Ranh();
        }
        public void Hong() { if (CommandFailed != null) CommandFailed(this, new CommandEventArgs()); }
    }
    public delegate void DocumentCollectionEventHandler(object sender, EventArgs e);
    public class DocumentCollection
    {
        public Document MdiActiveDocument = new Document(); public event DocumentCollectionEventHandler DocumentActivated;
        public int SoNghe { get { return DocumentActivated == null ? 0 : DocumentActivated.GetInvocationList().Length; } }
        public void DoiBanVe() { if (DocumentActivated != null) DocumentActivated(this, EventArgs.Empty); }
    }
    public static class Application
    {
        public static DocumentCollection DocumentManager = new DocumentCollection();
        public static Action<Form> TrongHop; // việc người dùng làm trong hộp chặn (bảng chọn vật tư)
        public static void ShowModelessDialog(Form f) { f.Show(); }
        public static void ShowModalDialog(Form f) { f.Show(); System.Windows.Forms.Application.DoEvents(); TrongHop(f); if (!f.IsDisposed) f.Close(); }
        public static event EventHandler Idle; public static void Ranh() { EventHandler h = Idle; if (h != null) h(null, EventArgs.Empty); }
    }
}
namespace Autodesk.AutoCAD.Internal { public static class Utils { public static void SetFocusToDwgView() { } } }
namespace Autodesk.AutoCAD.Runtime
{
    public class CommandMethodAttribute : Attribute { public CommandMethodAttribute(string s) { } }
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)] public class CommandClassAttribute : Attribute { public CommandClassAttribute(Type t) { } }
}
namespace TKPCCC
{
    public class VatTu { public string ma { get; set; } public string ten { get; set; } public string dvt { get; set; } public string he { get; set; } public string loai { get; set; } }

    public partial class Lenh
    {
        public static bool NenSang;
        public static string ThuMucAnh = AppDomain.CurrentDomain.BaseDirectory;
        public static string BoDau(string s) { return TKPCCC.TinhToan.ChuVn.BoDau(s).ToLowerInvariant(); }

        // ---------- phiên giả ----------
        static PhienKl phien; static readonly Dictionary<PhienKl, string> dau = new Dictionary<PhienKl, string>();
        /// Phiên mới đặt vào coi như vừa quét xong: nhớ dấu của bảng gán lúc đó, như Lenh thật.
        public static PhienKl Phien { get { return phien; } set { phien = value; if (value != null && !dau.ContainsKey(value)) dau[value] = Dau(value); } }
        public static int LanGan; static string Dau(PhienKl p) { return LanGan + "|" + p.TuyChon.MayDoan + p.TuyChon.BoBangKyHieu + p.TuyChon.KeLayerTat; }
        public static bool KL_PhienCu() { return phien != null && dau[phien] != Dau(phien); }
        public static void KL_DanhDauCu() { if (phien != null) dau[phien] = ""; }
        public static void KL_TinhMoi() { }
        public static int SoLanLuu; public static string LoiLuu = "", FileCat = "";
        public static string KL_LuuSua() { SoLanLuu++; return LoiLuu; }
        public static Dong KL_DongTay(string ma)
        {
            Dong r = KlTinh.Gop(new List<Mon> { new Mon { Ma = ma, Sl = 1 } }, new List<ThemKl>(), new List<KhuKl>(), KL_DuLieu(), new TuyChonKl { SuyRa = false }, new List<string>()).First(x => x.Ma == ma);
            return new Dong { Muc = r.Muc, Ma = ma, Ten = r.Ten, Dvt = r.Dvt, HaoHut = r.HaoHut, HaoHutMay = r.HaoHutMay, Cach = CachKl.Tay, Chot = 0 };
        }
        public static int SoLanBoc, SoLanTinh; public static List<string> DaXem = new List<string>(); public static List<string> DaGan = new List<string>(); public static string LoiGan = "";
        public static string FileRieng; static BoDuLieu dl; static List<LopMauKl> lop; static Dictionary<string, string> tenBlock = new Dictionary<string, string>();

        public static BoDuLieu KL_DuLieu()
        {
            string g = Path.Combine(Environment.GetEnvironmentVariable("TKPCCC_KL_GOC"), "03_DU_LIEU");
            return dl ?? (dl = BoDuLieu.Doc(Path.Combine(g, "vat_tu.json"), Path.Combine(g, "khoi_luong.json"), FileRieng));
        }
        public static void DocLaiDuLieu() { dl = null; }
        public static PhienKl KL_Phien() { return Phien; }
        public static string KL_BocLai()
        {
            SoLanBoc++;
            PhienKl cu = Phien, p = ThuKlTrang.PhienMau();
            if (cu != null) { p.TuyChon = cu.TuyChon; p.Khu = cu.Khu; p.Block = cu.Block; p.Lop = cu.Lop; foreach (Dong d in cu.Dong) if (!double.IsNaN(d.Chot)) { Dong m = p.Dong.FirstOrDefault(x => x.Khoa == d.Khoa); if (m == null) p.Dong.Add(d); else m.Chot = d.Chot; } }
            Phien = p; return "";
        }
        /// Phiên có món mang mã: tính bằng KlTinh thật như bản thật. Phiên mẫu dựng sẵn dòng: dòng là đối tượng MỚI, cuộn vòi = số tủ × số họng (quy tắc HVT_VOI), số tủ 0 thì mất dòng cuộn vòi.
        public static void KL_TinhLai()
        {
            SoLanTinh++;
            if (Phien.Mon.Any(m => m.Ma != "")) { Phien.CanhBao.Clear(); Phien.Dong = KlTinh.Gop(Phien.Mon, new List<ThemKl>(), Phien.Khu, KL_DuLieu(), Phien.TuyChon, Phien.CanhBao, Phien.Dong); return; }
            Phien.Dong = Phien.Dong.Select(d => d.Chep()).ToList();
            Dong tu = Phien.Dong.First(d => d.Ma == "HVT_TU"), voi = Phien.Dong.First(d => d.Ma == "HVT_VOI");
            voi.May = tu.Dung * KL_DuLieu().Tri("SO_HONG_TU"); voi.An = voi.May == 0;
        }
        public static string KL_XuatExcel(out string file) { file = "Z:\\khong_co\\thu_KL.xlsx"; Phien.FileCat = FileCat; return ""; }
        public static string LoiWeb = "Web nội bộ chưa bật.", NhacWeb = "";
        public static string KL_GuiWeb(out string nhac) { nhac = NhacWeb; return LoiWeb; }
        public static int KL_ChonVaPhong(List<string> h) { DaXem = h; return h.Count; }
        public static string KL_GanBlock(BlockLa b, string ma) { if (LoiGan != "") return LoiGan; LanGan++; DaGan.Add(b.Ten + "=" + ma); b.Ma = ma == "-" ? "" : ma; b.DaGan = ma != ""; return ""; }
        public static string KL_GanLop(LopLa l, string ma) { LanGan++; DaGan.Add(l.Lop + "=" + ma); l.Ma = ma == "-" ? "" : ma; l.DaGan = ma != ""; return ""; }
        public static int SoLanAnh;
        public static string KL_AnhBlock(BlockLa b) { SoLanAnh++; return Ve("la_" + b.So, b.Chu.Count > 0 ? b.Chu[0] : ""); }

        static string Ve(string ten, string chu)
        {
            string f = Path.Combine(ThuMucAnh, "anh_" + ten + ".png");
            using (Bitmap b = new Bitmap(96, 96)) { using (Graphics g = Graphics.FromImage(b)) using (Pen p = new Pen(NenSang ? Color.Black : Color.White, 4)) using (Font c = new Font("Arial", 24)) { g.DrawEllipse(p, 6, 6, 84, 84); g.DrawString(chu, c, p.Brush, 14, 28); } b.Save(f, System.Drawing.Imaging.ImageFormat.Png); }
            return f;
        }
        public static List<string[]> KL_DsMauBlock()
        {
            return KL_DuLieu().VatTu.Values.Where(v => v.Loai == "block").Select(v => new[] { v.Ma, v.Ten, v.He, tenBlock.ContainsKey(v.Ma) ? tenBlock[v.Ma] : v.Ma, tenBlock.ContainsKey(v.Ma) ? "cua_toi" : "mau", Ve(v.He, v.He) }).ToList();
        }
        public static string KL_DoiTenBlock(string ma, string ten) { tenBlock[ma] = ten; return ""; }
        public static string KL_TraMau(string ma) { tenBlock.Remove(ma); return ""; }
        public static string KL_ThayBanVe(string ma, out string bao) { DaGan.Add("thay " + ma); bao = "Đã thay ký hiệu " + ma + "."; return ""; }
        public static List<LopMauKl> KL_DsLopMau()
        {
            if (lop == null) lop = KL_DuLieu().LopMau;
            return lop.Select(l => new LopMauKl { Ma = l.Ma, Ten = l.Ten, Mau = l.Mau, KieuNet = l.KieuNet, Nhom = l.Nhom, GhiChu = l.GhiChu, BoTen = l.BoTen }).ToList();
        }
        public static string KL_LuuLopMau(List<LopMauKl> ds) { lop = ds; return ""; }
        public static string KL_DoiTenLop(string ma, string ten) { List<LopMauKl> ds = KL_DsLopMau(); if (ds.Any(l => l.Ten == ten)) return "Đã có layer mẫu tên " + ten + "."; ds.First(l => l.Ma == ma).Ten = ten; lop = ds; return ""; }
        public static string KL_TaoLop() { return ""; }
        public static string KL_BoTen(string bo) { List<LopMauKl> ds = KL_DsLopMau(); foreach (LopMauKl l in ds) if (l.BoTen.ContainsKey(bo)) l.Ten = l.BoTen[bo].Split('|')[0]; else if (bo == "PCCC_") l.Ten = KL_DuLieu().LopMau.First(x => x.Ma == l.Ma).Ten; lop = ds; return ""; }
    }
}
