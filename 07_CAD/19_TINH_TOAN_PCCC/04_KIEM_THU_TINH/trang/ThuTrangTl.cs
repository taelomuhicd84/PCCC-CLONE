// Thử trang "Tính PCCC" thật (TrangThuyLuc) ngoài AutoCAD: gõ ô, rời ô, bấm nút, đọc ô đỏ + hộp thoại. Chạy: thu_trang.ps1.
// Cửa sổ dựng trên desktop riêng, không hiện ra màn hình, không lấy bàn phím của người đang làm việc.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using TKPCCC;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;
public static partial class ThuTrangTl
{
    delegate bool CB(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] static extern bool EnumWindows(CB cb, IntPtr l);
    [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr h, CB cb, IntPtr l);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, int m, IntPtr w, IntPtr l);
    [DllImport("user32.dll")] static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)] static extern IntPtr CreateDesktop(string ten, IntPtr tb, IntPtr cd, int co, uint quyen, IntPtr bm);
    [DllImport("user32.dll", SetLastError = true)] static extern bool SetThreadDesktop(IntPtr h);
    static IntPtr banAn;
    static readonly List<string> hop = new List<string>();
    static void CanhHop()
    {
        SetThreadDesktop(banAn); uint me = (uint)System.Diagnostics.Process.GetCurrentProcess().Id;
        while (true)
        {
            Thread.Sleep(10);
            EnumWindows(delegate(IntPtr h, IntPtr l)
            {
                uint p; GetWindowThreadProcessId(h, out p); if (p != me) return true; StringBuilder c = new StringBuilder(64); GetClassName(h, c, 64); if (c.ToString() != "#32770") return true; string chu = "";
                EnumChildWindows(h, delegate(IntPtr k, IntPtr l2) { StringBuilder c2 = new StringBuilder(64), t = new StringBuilder(2000); GetClassName(k, c2, 64); GetWindowText(k, t, 2000); if (c2.ToString() == "Static" && t.Length > 0) chu += t; return true; }, IntPtr.Zero);
                if (chu == "") return true;   // hộp vừa tạo, chưa có chữ (máy bận): đợi lượt sau, đóng lúc này thì mất nội dung
                lock (hop) hop.Add(chu); PostMessage(h, 0x0010, IntPtr.Zero, IntPtr.Zero);
                for (int i = 0; i < 400 && IsWindow(h); i++) Thread.Sleep(5);   // đợi đóng hẳn, không ghi một hộp hai lần
                return true;
            }, IntPtr.Zero);
        }
    }
    static TrangThuyLuc tr;
    static T F<T>(string ten) { return (T)typeof(TrangThuyLuc).GetField(ten, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(tr); }
    static void Bom() { for (int i = 0; i < 4; i++) { Application.DoEvents(); Thread.Sleep(1); } }
    static string Mau(DataGridViewCell c) { Color x = c.Style.BackColor; return x.IsEmpty ? "khong mau" : x.R == 255 && x.G == 170 ? "DO" : x.ToString(); }
    static string O(DataGridView g, int r, int c) { return "'" + g.Rows[r].Cells[c].Value + "' " + Mau(g.Rows[r].Cells[c]); }
    static void Go(DataGridView g, int r, int c, string chu) { g.CurrentCell = g.Rows[r].Cells[c]; g.BeginEdit(false); if (g.EditingControl == null) { Console.WriteLine("  (khong mo o)"); return; } g.EditingControl.Text = chu; }
    static void Roi(DataGridView g, int r) { g.CurrentCell = g.Rows[r].Cells[0]; }
    static string Hop() { lock (hop) { string s = string.Join(" || ", hop.ToArray()); hop.Clear(); return s == "" ? "khong hop thoai" : "HOP: " + s.Replace("\n", "\\n"); } }
    static DuLieuQuet Dq()
    {
        DuLieuQuet dq = new DuLieuQuet(); dq.BanVe = "a.dwg"; TangQuet t = new TangQuet(); t.Chi = 0; t.Ten = "1"; t.CaoSan = 0; t.CaoOng = 3; dq.Tang.Add(t); int h = 0;
        Action<double, double, double, double, int> ong = delegate(double x1, double y1, double x2, double y2, int dn) { DoanTho d = new DoanTho(); d.Khoa = "O" + (++h) + "#0"; d.X1 = x1; d.Y1 = y1; d.X2 = x2; d.Y2 = y2; d.Dn = dn; d.NguonDn = "layer"; dq.Doan.Add(d); };
        ong(0, 0, 10, 0, 65); ong(10, 0, 10, 3, 50); foreach (double y in new double[] { 0, 3 }) { double x = 10; int[] dn = { 40, 40, 32, 25 }; for (int i = 0; i < 4; i++) { double x2 = x + (i == 0 ? 1.5 : 3); ong(x, y, x2, y, dn[i]); DauTho d = new DauTho(); d.Handle = "D" + (++h); d.X = x2; d.Y = y; d.Ten = "SPR_DAU_DOWN"; d.K = Bang7336.DoiK(80, "lpm_bar"); d.NguonK = "xdata"; dq.Dau.Add(d); x = x2; } }
        dq.Nguon = new double[] { 0, 0, 0 }; return dq;
    }
    static void Moi() { PhienThuyLuc.KNhap.Clear(); PhienThuyLuc.DsThamSo = null; PhienThuyLuc.BanVe = ""; PhienThuyLuc.DatMoi(Dq()); PhienThuyLuc.TangNhap.Clear(); foreach (TangQuet q in PhienThuyLuc.DuLieu.Tang) { TangQuet c = new TangQuet(); c.Chi = q.Chi; c.Ten = q.Ten; c.CaoSan = q.CaoSan; c.CaoOng = q.CaoOng; PhienThuyLuc.TangNhap.Add(c); } ThamSo t = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_NHOM"); t.GiaTri = "1"; t.Nguon = NguonSo.Nhap; ThamSoTl.CapNhatTraBang(PhienThuyLuc.DsThamSo); tr.MoLai(); Bom(); }
    static string Kq() { KetQuaMang k = PhienThuyLuc.KetQua; return k == null ? "KetQua null" : k.Loi.Count > 0 ? "LOI " + k.Loi[0] : "PB " + k.PB.ToString("F5"); }
    static int loiSo = 0;
    static void Kt(string ten, bool dat, string thay) { if (!dat) loiSo++; Console.WriteLine((dat ? "DAT  " : "LOI  ") + ten + (dat ? "" : "  << " + thay)); }
    static string Tt() { return F<Label>("trangThai").Text; }
    static int Hang(DataGridView g, int cot, string chu) { for (int i = 0; i < g.Rows.Count; i++) if (Convert.ToString(g.Rows[i].Cells[cot].Value) == chu) return i; return -1; }
    /// Tham số "tl" / "hk" / "aq" / "ta" / "tg" / "dr" / "at" / "dn" / "xem": chỉ trang 10 / trang 13 / trang 16 và cửa sổ / trang 14 / trang 15 / trang 17 / trang 18 / trang 19 / nhìn được mọi trang (ThuTrangXem.cs); bỏ trống = tất cả.
    static partial void ChayTa(); static partial void ChayDr(); static partial void ChayAt();   // trang 14, 17, 18: ThuTrangTa.cs, ThuTrangDr.cs, ThuTrangAt.cs
    public static int Main(string[] a)
    {
        chi = a.Length > 0 ? a[0] : "";
        banAn = CreateDesktop("tkpccc_thu_trang" + chi, IntPtr.Zero, IntPtr.Zero, 0, 0x10000000, IntPtr.Zero);
        int ma = 1; Thread c = new Thread(delegate() { if (SetThreadDesktop(banAn)) ma = Chay(); else Console.WriteLine("LOI  khong dung duoc desktop rieng: " + Marshal.GetLastWin32Error()); });
        c.SetApartmentState(ApartmentState.MTA); c.Start(); c.Join(); return ma;   // luồng STA đã có sẵn cửa sổ ẩn của COM nên không đổi desktop được (lỗi 170)
    }
    static string chi = "";
    static int Chay()
    {
        Console.OutputEncoding = new UTF8Encoding(false); Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException); Application.ThreadException += delegate(object s, ThreadExceptionEventArgs e) { loiSo++; Console.WriteLine("LOI  [NGOAI LE UI] " + e.Exception); };
        Thread t = new Thread(CanhHop); t.IsBackground = true; t.Start(); Bang7336.Nap(null);
        if (chi == "" || chi == "tl") ChayTl(); if (chi == "" || chi == "hk") ChayHk(); if (chi == "" || chi == "aq") ChayAq(); if (chi == "" || chi == "ta") ChayTa(); if (chi == "" || chi == "tg") ChayTg(); if (chi == "" || chi == "dr") ChayDr(); if (chi == "" || chi == "at") ChayAt(); if (chi == "" || chi == "dn") ChayDn(); if (chi == "" || chi == "xem") { ChayXem(); ChayMau(); }
        Console.WriteLine(loiSo == 0 ? "TAT CA DAT" : "CO " + loiSo + " LOI"); return loiSo == 0 ? 0 : 1;
    }
    static void ChayTl()
    {
        Form f = new Form(); f.Size = new Size(1200, 760); tr = new TrangThuyLuc(); f.Controls.Add(tr); f.Show(); Bom();
        DataGridView gK = F<DataGridView>("gK"), gDoan = F<DataGridView>("gDoan"), gTang = F<DataGridView>("gTang"), gVb = F<DataGridView>("gVeBom"); TabControl the = F<TabControl>("the"); Button bTinh = F<Button>("bTinh"), bQuet = F<Button>("bQuet"), bGhiK = F<Button>("bGhiK");
        string h; double k80 = Bang7336.DoiK(80, "lpm_bar");

        // ----- 1. ô K đọc không được: đỏ, báo, chặn Tính; gõ lại đúng thì tính theo K mới -----
        foreach (string s in new string[] { "115 metric", "K 115 (80°C)", "5.6 US", "8,0 US", "115" })
        {
            Moi(); the.SelectedTab = F<TabPage>("tK"); Bom(); Go(gK, 0, 3, s); Roi(gK, 0); Bom();
            Kt("K go '" + s + "': do, giu chu, co bao", O(gK, 0, 3) == "'" + s + "' DO" && Tt().Contains("Đầu phun"), O(gK, 0, 3) + " | " + Tt());
            bTinh.PerformClick(); Bom(); h = Hop(); Kt("  Tinh bi chan, hop thoai ke o do, o van do", PhienThuyLuc.KetQua == null && h.Contains("Còn ô đỏ") && h.Contains("Đầu phun") && O(gK, 0, 3) == "'" + s + "' DO", Kq() + " | " + h + " | " + O(gK, 0, 3));
            Go(gK, 0, 3, "115lpm"); Roi(gK, 0); Bom(); bTinh.PerformClick(); Bom(); h = Hop();
            Kt("  go lai '115lpm': het do, tinh duoc, moi dau K 6,061", h == "khong hop thoai" && PhienThuyLuc.KetQua != null && PhienThuyLuc.KetQua.Loi.Count == 0 && PhienThuyLuc.DuLieu.Dau.TrueForAll(delegate(DauTho d) { return Math.Abs(d.K - 6.061) < 1e-3; }), h + " " + Kq() + " " + PhienThuyLuc.DuLieu.Dau[0].K);
        }
        foreach (string[] c in new string[][] { new string[] { "115lpm", "6.0610" }, new string[] { "115 l/ph.bar", "6.0610" }, new string[] { "80 l/(min·bar^0,5)", "4.2164" }, new string[] { "K8.0 (115)", "" } })
        {
            Moi(); the.SelectedTab = F<TabPage>("tK"); Bom(); Go(gK, 0, 3, c[0]); Roi(gK, 0); Bom(); string o = O(gK, 0, 3); bTinh.PerformClick(); Bom(); h = Hop(); string k = PhienThuyLuc.DuLieu.Dau[0].K.ToString("F4", System.Globalization.CultureInfo.InvariantCulture);
            Kt("K go '" + c[0] + "': " + (c[1] == "" ? "do, K cu giu nguyen, chan Tinh" : "K " + c[1] + ", tinh duoc"), c[1] == "" ? o.EndsWith("DO") && k == "4.2164" && PhienThuyLuc.KetQua == null : o.EndsWith("khong mau") && k == c[1] && Kq().StartsWith("PB"), o + " K " + k + " " + Kq() + " " + h);
        }
        // ----- 2. gõ sai rồi gõ lại số cũ: hết đỏ, không thành sửa tay -----
        Moi(); the.SelectedTab = F<TabPage>("tK"); Bom(); string cu = Convert.ToString(gK.Rows[0].Cells[3].Value); Go(gK, 0, 3, "abc"); Roi(gK, 0); Bom(); Go(gK, 0, 3, cu); Roi(gK, 0); Bom();
        Kt("K go sai roi go lai so cu: het do, khong thanh sua tay", O(gK, 0, 3) == "'" + cu + "' khong mau" && PhienThuyLuc.KNhap.Count == 0 && gK.Rows[0].Cells[3].ToolTipText == "" && !Tt().Contains("không đọc"), O(gK, 0, 3) + " " + PhienThuyLuc.KNhap.Count + " tip=" + gK.Rows[0].Cells[3].ToolTipText + " " + Tt());
        bTinh.PerformClick(); Bom(); h = Hop(); Kt("  Tinh chay", h == "khong hop thoai" && Kq().StartsWith("PB"), h + Kq());
        // ----- 3. ô K đỏ rồi nạp lại lưới (Thêm tầng, đổi nhóm / từng đầu): nói rõ số đã bỏ -----
        Moi(); the.SelectedTab = F<TabPage>("tK"); Bom(); Go(gK, 0, 3, "abc"); Roi(gK, 0); Bom(); F<RadioButton>("rbDauK").Checked = true; Bom(); Kt("K do roi doi sang 'tung dau': khong con do, khong chan Tinh vo hinh", O(gK, 0, 3).EndsWith("khong mau"), O(gK, 0, 3)); bTinh.PerformClick(); Bom(); h = Hop(); Kt("  Tinh chay", h == "khong hop thoai", h); F<RadioButton>("rbNhomK").Checked = true; Bom();
        // ----- 4. DN -----
        foreach (string s in new string[] { "5O", "50,5", "9999" })
        {
            Moi(); the.SelectedTab = F<TabPage>("tDoan"); Bom(); int r = Hang(gDoan, 5, "50"); string kh = (string)gDoan.Rows[r].Tag; Go(gDoan, r, 5, s); Roi(gDoan, r); Bom();
            bool doO = O(gDoan, r, 5) == "'" + s + "' DO"; bTinh.PerformClick(); Bom(); h = Hop(); Kt("DN go '" + s + "': do, chan Tinh", doO && h.Contains("Còn ô đỏ") && h.Contains("Đoạn ") && PhienThuyLuc.KetQua == null, O(gDoan, r, 5) + " " + h + " " + Kq());
            Go(gDoan, r, 5, "80"); Roi(gDoan, r); Bom(); bTinh.PerformClick(); Bom(); h = Hop(); Kt("  go lai 80: tinh, DN 80, danh dau sua tay", h == "khong hop thoai" && PhienThuyLuc.DnDaSua(kh) && PhienThuyLuc.DuLieu.Doan.Find(delegate(DoanTho d) { return d.Khoa == kh; }).Dn == 80, h + Kq());
            // quét lại cùng bản vẽ: DN sửa tay còn; xoá trống: về DN bản vẽ
            PhienThuyLuc.DatMoi(Dq()); tr.MoLai(); Bom(); r = Hang(gDoan, 0, Convert.ToString(gDoan.Rows[r].Cells[0].Value)); DoanTho dt = PhienThuyLuc.DuLieu.Doan.Find(delegate(DoanTho d) { return d.Khoa == kh; });
            Kt("  quet lai: DN 80 con", dt.Dn == 80 && O(gDoan, r, 5).StartsWith("'80'"), dt.Dn + " " + O(gDoan, r, 5));
            Go(gDoan, r, 5, ""); Roi(gDoan, r); Bom(); dt = PhienThuyLuc.DuLieu.Doan.Find(delegate(DoanTho d) { return d.Khoa == kh; }); Kt("  xoa trong: ve DN 50 cua ban ve", dt.Dn == 50 && !PhienThuyLuc.DnDaSua(kh) && O(gDoan, r, 5).StartsWith("'50'"), dt.Dn + " " + O(gDoan, r, 5));
        }
        Moi(); the.SelectedTab = F<TabPage>("tDoan"); Bom(); { int r = Hang(gDoan, 5, "50"); Go(gDoan, r, 5, "DN65"); Roi(gDoan, r); Bom(); Kt("DN go 'DN65': doc 65", O(gDoan, r, 5) == "'65' khong mau", O(gDoan, r, 5)); foreach (string s in new string[] { "50x3", "50 m", "2 ống 50" }) { Go(gDoan, r, 5, s); Roi(gDoan, r); Bom(); Kt("DN go '" + s + "': do, khong doc thanh 50", O(gDoan, r, 5) == "'" + s + "' DO", O(gDoan, r, 5)); } }
        // ----- 5. tầng: cao độ gõ sai chặn Quét + Tính; xoá trống cao tim ống: Tính tắt -----
        Moi(); the.SelectedTab = F<TabPage>("tTang"); Bom(); Go(gTang, 0, 2, "ba met"); Roi(gTang, 0); Bom(); Kt("Tang cao tim ong go sai: do", O(gTang, 0, 2) == "'ba met' DO", O(gTang, 0, 2)); int nLenh = GiaoDienLenh(); bQuet.PerformClick(); Bom(); h = Hop(); Kt("  Quet bi chan", h.Contains("Còn ô đỏ") && GiaoDienLenh() == nLenh, h); bTinh.PerformClick(); Bom(); h = Hop(); Kt("  Tinh bi chan", h.Contains("Còn ô đỏ"), h);
        Go(gTang, 0, 2, ""); Roi(gTang, 0); Bom(); Kt("  xoa trong: cam, Quet + Tinh tat", !bTinh.Enabled && !bQuet.Enabled, O(gTang, 0, 2) + " " + bTinh.Enabled + bQuet.Enabled); Go(gTang, 0, 2, "3,2"); Roi(gTang, 0); Bom(); bTinh.PerformClick(); Bom(); h = Hop(); Kt("  go 3,2: tinh duoc, cao do moi", h == "khong hop thoai" && PhienThuyLuc.DuLieu.Tang[0].CaoOng == 3.2 && Kq().StartsWith("PB"), h + Kq() + PhienThuyLuc.DuLieu.Tang[0].CaoOng);
        // ----- 6. về bơm: dòng sai chặn Tính; xoá dòng thì hết chặn -----
        Moi(); the.SelectedTab = F<TabPage>("tVeBom"); Bom(); Go(gVb, 0, 0, "100"); gVb.CurrentCell = gVb.Rows[0].Cells[1]; Bom(); foreach (string s in new string[] { "12 + 8", "2x10", "10 cm", "muoi" }) { Go(gVb, 0, 1, s); gVb.CurrentCell = gVb.Rows[0].Cells[0]; Bom(); Kt("Ve bom: L go '" + s + "': do", O(gVb, 0, 1) == "'" + s + "' DO", O(gVb, 0, 1)); }
        bTinh.PerformClick(); Bom(); h = Hop(); Kt("  chan Tinh", h.Contains("Về bơm dòng 1") && PhienThuyLuc.KetQua == null, h + Kq()); the.SelectedTab = F<TabPage>("tVeBom"); Bom();
        Go(gVb, 0, 1, "10"); gVb.CurrentCell = gVb.Rows[0].Cells[0]; Bom(); bTinh.PerformClick(); Bom(); h = Hop(); Kt("  go lai 10: tinh duoc, 1 doan ve bom", h == "khong hop thoai" && PhienThuyLuc.VeBom.Count == 1 && Kq().StartsWith("PB"), h + Kq() + PhienThuyLuc.VeBom.Count); string pbCo = Kq();
        the.SelectedTab = F<TabPage>("tVeBom"); Bom(); Go(gVb, 0, 1, "muoi"); gVb.CurrentCell = gVb.Rows[0].Cells[0]; Bom(); Go(gVb, 0, 1, ""); gVb.CurrentCell = gVb.Rows[0].Cells[0]; Bom(); Go(gVb, 0, 0, ""); gVb.CurrentCell = gVb.Rows[0].Cells[1]; Bom(); Kt("  xoa trong dong dang do: khong con o do", O(gVb, 0, 0).EndsWith("khong mau") && O(gVb, 0, 1).EndsWith("khong mau"), O(gVb, 0, 0) + O(gVb, 0, 1));
        bTinh.PerformClick(); Bom(); h = Hop(); Kt("  het chan, tinh khong co ve bom", PhienThuyLuc.VeBom.Count == 0 && h == "khong hop thoai" && Kq().StartsWith("PB") && Kq() != pbCo, gVb.Rows.Count + h + Kq());
        // ----- 7. TL_K kèm đơn vị -----
        LuoiThamSo lts = F<LuoiThamSo>("luoiTs"); DataGridView gT = (DataGridView)typeof(LuoiThamSo).GetField("g", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(lts);
        foreach (string[] c in new string[][] { new string[] { "80lpm", "4.2164" }, new string[] { "80 lpm", "4.2164" }, new string[] { "115 lpm", "6.0610" }, new string[] { "5,6gpm", "4.2549" }, new string[] { "115", "" }, new string[] { "K80", "4.2164" }, new string[] { "abc", "" } })
        {
            Moi(); foreach (DauTho d in PhienThuyLuc.DuLieu.Dau) { d.K = double.NaN; d.NguonK = ""; } PhienThuyLuc.SuaTang(0, 0, 3.01); tr.MoLai(); the.SelectedTab = F<TabPage>("tTs"); Bom();
            int r = -1; for (int i = 0; i < gT.Rows.Count; i++) { ThamSo ts = gT.Rows[i].Tag as ThamSo; if (ts != null && ts.Ma == "TL_K") r = i; }
            Go(gT, r, 2, c[0]); Roi(gT, r); Bom(); string o = O(gT, r, 2); bTinh.PerformClick(); Bom(); h = Hop(); double k = PhienThuyLuc.DauVao == null ? double.NaN : PhienThuyLuc.DauVao.KMacDinh;
            Kt("TL_K go '" + c[0] + "'", c[1] == "" ? h.Contains("TL_K") || h.Contains("K đầu phun") : h == "khong hop thoai" && k.ToString("F4", System.Globalization.CultureInfo.InvariantCulture) == c[1], o + " | " + Kq() + " K " + k + " | " + h);
        }
        // ----- 7b. lăn chuột ở ô chọn: thẻ Tham số, Ống theo DN, Nhận là -----
        Moi(); UngVien uv = new UngVien(); uv.Khoa = "L:ONG"; uv.Ten = "ONG"; uv.So = 3; uv.Nhan = "ong"; uv.DaDung = true; PhienThuyLuc.DuLieu.UngVien.Add(uv);
        ThamSo loaiOng = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_LOAI_ONG"); loaiOng.GiaTri = Array.Find(loaiOng.LuaChon, delegate(string l) { return l.IndexOf("hàn điện", StringComparison.OrdinalIgnoreCase) >= 0; }); PhienThuyLuc.VeBom.Add(new DoanVeBom { Dn = 100, L = 1 }); tr.MoLai(); // chỉ ống hàn điện DN100, 125, 150 có nhiều hàng để chọn
        the.SelectedTab = F<TabPage>("tTs"); Bom(); KtLan("TL lan chuot the Tham so", gT, 2, true);
        the.SelectedTab = F<TabPage>("tOng"); Bom(); foreach (DataGridViewRow r in F<DataGridView>("gOng").Rows) { DataGridViewComboBoxCell c = (DataGridViewComboBoxCell)r.Cells[1]; if (c.Items.Count > 1) c.Value = c.Items[0]; } Bom(); // chọn hàng đầu: còn hàng phía dưới để đổi
        KtLan("TL lan chuot the Ong theo DN", F<DataGridView>("gOng"), 1, false);
        the.SelectedTab = F<TabPage>("tQuet"); Bom(); KtLan("TL lan chuot cot Nhan la", F<DataGridView>("gUv"), 2, false); PhienThuyLuc.Nhan.Clear(); PhienThuyLuc.VeBom.Clear(); PhienThuyLuc.HangOng.Clear();
        // ----- 8. lưu tên khác: phiên còn; bản vẽ khác: chặn -----
        Moi(); Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Name = "b.dwg"; tr.MoLai(); Bom(); Kt("Ban ve khac: bao, chan Tinh", Tt().Contains("BẢN VẼ KHÁC"), Tt()); bTinh.PerformClick(); Bom(); h = Hop(); Kt("  Tinh chan", h.Contains("bản vẽ khác") && PhienThuyLuc.KetQua == null, h);
        Lenh.LuuTenKhac = true; tr.MoLai(); Bom(); Kt("Luu ten khac: khong bao ban ve khac, phien theo ten moi", !Tt().Contains("BẢN VẼ KHÁC") && PhienThuyLuc.BanVe == "b.dwg", Tt() + PhienThuyLuc.BanVe); bTinh.PerformClick(); Bom(); h = Hop(); Kt("  Tinh chay", h == "khong hop thoai" && Kq().StartsWith("PB"), h + Kq());
        f.Close();
    }
    /// Bấm vào ô chọn đầu tiên ở cột cot (chưa xổ, còn mục phía dưới để đổi) rồi lăn chuột xuống một nấc, hai lượt (lưới dùng lại một hộp, gắn chồng thì cuộn gấp bội): lựa chọn giữ nguyên, bảng dài cuộn một nấc, bảng ngắn đứng yên.
    static void KtLan(string ten, DataGridView g, int cot, bool dai)
    {
        DataGridViewComboBoxCell o = null;
        foreach (DataGridViewRow r in g.Rows) { DataGridViewComboBoxCell c = r.Cells[cot] as DataGridViewComboBoxCell; if (o == null && c != null && !c.ReadOnly && c.Items.IndexOf(c.Value) >= 0 && c.Items.IndexOf(c.Value) < c.Items.Count - 1) o = c; }
        if (o == null) { Kt(ten + ": co o chon de thu", false, "khong thay"); return; }
        string cu = Convert.ToString(o.Value); int hang = o.RowIndex;
        for (int lan = 1; lan <= 2; lan++)
        {
            g.CurrentCell = g.Rows[hang].Cells[0]; g.FirstDisplayedScrollingRowIndex = 0; g.CurrentCell = g.Rows[hang].Cells[cot]; g.BeginEdit(true); Bom(); ComboBox hop = g.EditingControl as ComboBox; int dau = g.FirstDisplayedScrollingRowIndex, muon = dai ? SystemInformation.MouseWheelScrollLines : 0;
            if (hop != null) { hop.Text = cu; SendMessage(hop.Handle, 0x020A, new IntPtr(-120 << 16), IntPtr.Zero); } Bom(); int cuon = g.FirstDisplayedScrollingRowIndex - dau; string moi = Convert.ToString(g.Rows[hang].Cells[cot].Value);
            Kt(ten + " lan " + lan + ": lua chon khong doi, bang " + (dai ? "cuon mot nac" : "ngan dung yen"), hop != null && moi == cu && hop.Text == cu && cuon == muon, cu + " -> " + moi + ", hop " + (hop == null ? "null" : hop.Text) + ", cuon " + cuon + "/" + muon);
            g.Rows[hang].Cells[cot].Value = cu; Bom();
        }
        g.CurrentCell = g.Rows[hang].Cells[0]; Bom();
    }
    static int GiaoDienLenh() { return Autodesk.AutoCAD.ApplicationServices.Document.Gui.Count; }
}
