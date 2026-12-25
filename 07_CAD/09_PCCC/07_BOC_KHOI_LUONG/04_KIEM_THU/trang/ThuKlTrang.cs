// Thử cửa sổ Bóc khối lượng thật ngoài AutoCAD: gõ ô, lọc, gán, bấm nút, soi chữ cụt, chụp ảnh. Chạy: thu_kl_trang.ps1.
// Cửa sổ dựng trên desktop riêng, không hiện ra màn hình (cách của 19_TINH_TOAN_PCCC/04_KIEM_THU_TINH/trang/ThuTrangTl.cs).
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using TKPCCC;
using TKPCCC.KhoiLuong;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Application;
using AcDoc = Autodesk.AutoCAD.ApplicationServices.Document;

public static class ThuKlTrang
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
    static int loiSo; static volatile int traLoi = 7; // hộp hỏi "Đổi sang …": 6 = Có, 7 = Không

    // Đóng hộp thoại (nút Có / OK), ghi lại chữ.
    static void CanhHop()
    {
        SetThreadDesktop(banAn); uint me = (uint)System.Diagnostics.Process.GetCurrentProcess().Id;
        while (true)
        {
            Thread.Sleep(10);
            EnumWindows(delegate(IntPtr h, IntPtr l)
            {
                uint p; GetWindowThreadProcessId(h, out p); if (p != me) return true;
                StringBuilder c = new StringBuilder(64); GetClassName(h, c, 64); if (c.ToString() != "#32770") return true;
                string chu = "";
                EnumChildWindows(h, delegate(IntPtr k, IntPtr l2) { StringBuilder c2 = new StringBuilder(64), t = new StringBuilder(2000); GetClassName(k, c2, 64); GetWindowText(k, t, 2000); if (c2.ToString() == "Static" && t.Length > 0) chu += t; return true; }, IntPtr.Zero);
                if (chu == "") return true; // hộp vừa tạo, chưa có chữ
                lock (hop) hop.Add(chu);
                PostMessage(h, 0x0111, (IntPtr)(chu.StartsWith("Thay mọi") ? 6 : chu.StartsWith("Đổi sang") ? traLoi : 2), IntPtr.Zero); // WM_COMMAND: IDYES; hộp một nút OK nhận IDCANCEL
                for (int i = 0; i < 400 && IsWindow(h); i++) Thread.Sleep(5);
                return true;
            }, IntPtr.Zero);
        }
    }
    static string Hop() { lock (hop) { string s = string.Join(" || ", hop.ToArray()); hop.Clear(); return s; } }
    static void Bom() { for (int i = 0; i < 4; i++) { Application.DoEvents(); Thread.Sleep(1); } }
    static void Kt(string ten, bool dat, string thay) { if (!dat) loiSo++; Console.WriteLine((dat ? "DAT  " : "LOI  ") + ten + (dat ? "" : "  << " + thay)); }

    public static int Main()
    {
        banAn = CreateDesktop("tkpccc_thu_kl", IntPtr.Zero, IntPtr.Zero, 0, 0x10000000, IntPtr.Zero);
        int ma = 1; Thread c = new Thread(delegate() { if (SetThreadDesktop(banAn)) ma = Chay(); else Console.WriteLine("LOI  khong dung duoc desktop rieng: " + Marshal.GetLastWin32Error()); });
        c.SetApartmentState(ApartmentState.MTA); c.Start(); c.Join(); return ma; // luồng STA có sẵn cửa sổ ẩn của COM nên không đổi desktop được
    }

    static int Chay()
    {
        Console.OutputEncoding = new UTF8Encoding(false); Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += delegate(object s, ThreadExceptionEventArgs e) { loiSo++; Console.WriteLine("LOI  [NGOAI LE UI] " + e.Exception); };
        Thread t = new Thread(CanhHop); t.IsBackground = true; t.Start();
        Lenh.FileRieng = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "mau_cua_toi.json");
        ChuaBoc(); KhoiLuong(); DoiBanVe(); Gan(); Mau(); Layer(); QuyUoc(); SuyRaThat(); AnhBlock(); Nhin();
        loiSo += ThuKlGan.Chay();
        Console.WriteLine(loiSo == 0 ? "TAT CA DAT" : "CO " + loiSo + " LOI"); return loiSo == 0 ? 0 : 1;
    }

    // ---------- phiên mẫu: hai khu, khu "Tầng 2-4" có 3 tầng giống nhau ----------
    static Dong D(string ma, string qc, CachKl cach, double t1, double t2, double them, params string[] dg)
    {
        VatTuKl v = Lenh.KL_DuLieu().Tim(ma);
        return new Dong { Muc = v.Muc, Ma = ma, Ten = v.Ten, Dvt = v.Dvt, QuyCach = qc, Cach = cach, May = t1 + t2, Them = them, TheoKhu = new Dictionary<string, double> { { "Tầng 1", t1 }, { "Tầng 2-4", t2 } },
            DienGiai = dg.ToList(), Handle = cach == CachKl.SuyRa ? new List<string>() : new List<string> { ma + "_1", ma + "_2" } };
    }
    public static PhienKl PhienMau()
    {
        PhienKl p = new PhienKl { BanVe = "thu.dwg", Luc = "25/12/2026 14:00", DonVi = "mm", Mon = Enumerable.Range(0, 1234).Select(i => new Mon()).ToList() };
        p.Khu.Add(new KhuKl { Ten = "Tầng 1", CaoSan = 0, CaoTuyen = 3.2 }); p.Khu.Add(new KhuKl { Ten = "Tầng 2-4", SoTang = 3 });
        p.Dong.Add(D("BC_TT", "", CachKl.Dem, 1, 0, 0)); p.Dong.Add(D("BC_KHOI", "", CachKl.Dem, 10, 30, 0, "Tầng 1: 10 cái", "Tầng 2-4: 10 cái × 3 tầng = 30 cái"));
        Dong nut = D("BC_NUTAN", "", CachKl.Dem, 2, 6, 0, "block NUT_AN_1, máy đoán theo chữ trong block"); nut.Ngo = true; p.Dong.Add(nut);
        p.Dong.Add(D("HVT_TU", "", CachKl.Dem, 1, 3, 0)); p.Dong.Add(D("HVT_VOI", "", CachKl.SuyRa, 1, 3, 0, "suy ra từ số tủ × số họng"));
        Dong day = D("DAY_BC_10_FR", "", CachKl.Do, 60, 0, 20, "mặt bằng 60,00 m", "xuống thiết bị 20,00 m"); day.HaoHut = day.HaoHutMay = 1; p.Dong.Add(day);
        Dong ong = D("ONG_DN100", "", CachKl.Do, 125.5, 1234.25, 0); ong.HaoHut = ong.HaoHutMay = 0.5; ong.Ngo = true; p.Dong.Add(ong);
        Dong gio = D("ONG_GIO_HK", "400x200 EI30", CachKl.OngGio, 22.4, 0, 0); gio.M2 = 26.88; p.Dong.Add(gio); // 22,4 × 2 × (0,4 + 0,2) = 26,88
        Dong an = D("PK_CO90", "DN100", CachKl.Dem, 7, 0, 0); an.An = true; p.Dong.Add(an);
        p.CanhBao.Add("Đã bỏ 23 nét mẫu layer và 14 ký hiệu trong bảng ký hiệu."); p.CanhBao.Add("Khu Tầng 2-4 chưa có cao tuyến: chưa cộng đoạn xuống thiết bị. Nhập ở thẻ Quy ước.");
        Action<string, string, int, string, bool, string, double, string, string> bl = (ten, tt, so, ma, gan, goi, chac, ly, chu) => p.Block.Add(new BlockLa { Ten = ten, TrangThai = tt, So = so, Ma = ma, DaGan = gan, GoiY = new GoiY { Ma = goi, Chac = chac, LyDo = ly }, Chu = chu == "" ? new List<string>() : new List<string> { chu }, Handle = new List<string> { "H" + so }, VanTay = chu });
        bl("A$C0A1B2C3D", "", 40, "BC_KHOI", true, "BC_KHOI", 1, "chữ S trong vòng tròn", "S"); bl("NUT_AN_1", "", 8, "BC_NUTAN", false, "BC_NUTAN", 0.9, "tên block có NUT AN", "P");
        bl("DEN_TREN_TRAN", "Loại 2 mặt", 12, "", false, "DEN_EXIT_1", 0.55, "chữ EXIT nằm cạnh ký hiệu", "E"); bl("KHUNG_TEN_A1", "", 3, "", false, "", 0, "khung tên bản vẽ", "");
        bl("DAU_NHIET", "", 5, "BC_NHIET", false, "BC_NHIET", 0.95, "chữ H trong vòng tròn", "H"); bl("CAY_XANH", "", 90, "", true, "", 0, "", "");
        Action<string, int, string, int, double, string, bool, string, double, string> lo = (ten, mau, net, so, met, ma, gan, goi, chac, ly) => p.Lop.Add(new LopLa { Lop = ten, Mau = mau, KieuNet = net, SoNet = so, Met = met, Ma = ma, DaGan = gan, GoiY = new GoiY { Ma = goi, Chac = chac, LyDo = ly }, Handle = new List<string> { "L" + so } });
        lo("$.1.FA-FR-SMOKE", 256, "TÍN_HIỆU", 44, 60, "DAY_BC_10_FR", true, "DAY_BC_10_FR", 1, "layer mẫu"); lo("$.2.1DN100", 256, "Continuous", 310, 1359.75, "ONG_DN100", false, "ONG_DN100", 0.95, "tên layer có DN100");
        lo("ONG NUOC", 3, "Continuous", 52, 210.4, "", false, "", 0.6, "ống nước chưa rõ cỡ: thêm chữ DN cạnh ống hoặc chọn mã"); lo("M-DUCT", 4, "Continuous", 18, 96.12, "", false, "ONG_GIO_HK", 0.5, "tên có DUCT");
        return p;
    }

    // ---------- tiện ích ----------
    static Form cs; static TabControl tab;
    static T F<T>(object o, string ten) { return (T)o.GetType().GetField(ten, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(o); }
    static TheKl The(int i) { return F<TheKl[]>(cs, "trang")[i]; }
    static void MoThe(int i) { tab.SelectedIndex = i; Bom(); }
    static string Cau() { return F<Label>(cs, "cau").Text; }
    static IEnumerable<Control> CayCon(Control c) { foreach (Control k in c.Controls) { yield return k; foreach (Control m in CayCon(k)) yield return m; } }
    static void Bam(Control cha, string chu) { ((Button)CayCon(cha).First(c => c is Button && c.Text == chu)).PerformClick(); Bom(); }
    static string O(DataGridViewRow r, string cot) { return Convert.ToString(r.Cells[cot].Value); }
    static DataGridViewRow Hang(DataGridView g, string cot, string chu) { return g.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => O(r, cot) == chu); }
    static DataGridViewRow HangMa(DataGridView g, string ma) { return g.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => r.Tag is Dong && ((Dong)r.Tag).Ma == ma); }
    /// Gõ vào ô như người dùng rồi rời ô; chu null = mở ô rồi thôi.
    static void Go(DataGridViewRow r, string cot, string chu)
    {
        DataGridView g = r.DataGridView; g.CurrentCell = r.Cells[cot]; g.BeginEdit(true);
        if (g.EditingControl == null) { Kt("mở được ô " + cot, false, "không mở"); return; }
        if (chu != null) g.EditingControl.Text = chu;
        g.EndEdit(); Bom();
    }
    static void Mo(PhienKl p) { Lenh.Phien = p; CuaSoKhoiLuong.Mo(null); Bom(); cs = (Form)typeof(CuaSoKhoiLuong).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null); tab = F<TabControl>(cs, "tab"); }
    static DataGridView Kl() { return F<DataGridView>(The(0), "g"); }

    static void ChuaBoc()
    {
        Mo(null);
        for (int i = 4; i >= 0; i--) MoThe(i);
        Kt("chưa bóc: mở đủ 5 thẻ, lưới trống, có câu chỉ việc", Kl().Rows.Count == 0 && Cau().Contains("chưa bóc") && Hop() == "", Kl().Rows.Count + " " + Cau());
        Bam(The(0), "Xuất Excel"); string h = Hop(); Kt("chưa bóc mà xuất Excel: báo bấm Bóc lại", h.Contains("Chưa có khối lượng"), h);
        AcDoc d = AcApp.DocumentManager.MdiActiveDocument; AcApp.DocumentManager.MdiActiveDocument = null; Bam(The(0), "Chọn vùng…"); h = Hop(); AcApp.DocumentManager.MdiActiveDocument = d;
        Kt("không có bản vẽ: có báo, cửa sổ còn hiện", h.Contains("Chưa mở bản vẽ") && cs.Visible, h);
    }

    static void KhoiLuong()
    {
        Mo(PhienMau()); DataGridView g = Kl(); DataGridViewRow r;
        // 8 dòng không ẩn ở 5 mục (báo cháy, vách tường, khói, dây, ống) = 13 hàng
        Kt("8 dòng + 5 dòng nhóm, dòng ẩn không hiện", g.Rows.Count == 13 && HangMa(g, "PK_CO90") == null, g.Rows.Count.ToString());
        r = HangMa(g, "DAY_BC_10_FR"); // (60 + 20) × 1,01 = 80,8
        Kt("dây: máy 60,00, cộng thêm 20,00, dùng 80,00, đặt hàng 80,80", O(r, "may") == "60,00" && O(r, "them") == "20,00" && O(r, "dung") == "80,00" && O(r, "dat") == "80,80", O(r, "may") + "|" + O(r, "them") + "|" + O(r, "dung") + "|" + O(r, "dat"));
        Go(r, "hh", "5"); r = HangMa(g, "DAY_BC_10_FR"); string chan = F<Label>(The(0), "haoHut").Text, dgh = F<TextBox>(The(0), "dienGiai").Text; // 80 × 1,05 = 84
        Kt("sửa hao hụt 5: đặt hàng 84,00, ô vàng, chân thẻ và diễn giải nói số máy", O(r, "dat") == "84,00" && r.Cells["hh"].InheritedStyle.BackColor == Vang && chan.Contains("riêng 1 dòng") && chan.Contains("Theo bảng của bạn") && dgh.Contains("số máy là 1 %"), O(r, "dat") + "|" + chan + "|" + dgh);
        Go(r, "hh", ""); r = HangMa(g, "DAY_BC_10_FR"); chan = F<Label>(The(0), "haoHut").Text; Kt("  xoá trống ô hao hụt: về số máy 1, hết vàng", O(r, "hh") == "1" && O(r, "dat") == "80,80" && r.Cells["hh"].InheritedStyle.BackColor != Vang && !chan.Contains("riêng"), O(r, "hh") + "|" + chan);
        Go(HangMa(g, "ONG_DN100"), "dung", null); Kt("mở ô Dùng rồi thôi: không chốt số", double.IsNaN(((Dong)HangMa(g, "ONG_DN100").Tag).Chot), "đã chốt");
        Go(HangMa(g, "ONG_DN100"), "dung", "1.200"); r = HangMa(g, "ONG_DN100"); // 1200 × 1,005 = 1206
        Kt("gõ 1.200 = 1200, đặt hàng 1.206,00, ô vàng, dòng cam", ((Dong)r.Tag).Chot == 1200 && O(r, "dat") == "1.206,00" && r.Cells["dung"].InheritedStyle.BackColor == Vang && r.Cells["ten"].InheritedStyle.BackColor == Cam, O(r, "dat"));
        Go(r, "dung", "3,5"); Kt("gõ 3,5", ((Dong)HangMa(g, "ONG_DN100").Tag).Chot == 3.5, O(r, "dung"));
        Go(r, "dung", "abc"); Kt("gõ abc: báo, giữ số cũ", Cau().Contains("Giữ số cũ") && O(r, "dung") == "3,50" && ((Dong)r.Tag).Chot == 3.5, Cau() + O(r, "dung"));
        Go(r, "dung", "-5"); Kt("gõ -5: báo số âm", Cau().Contains("số âm") && ((Dong)r.Tag).Chot == 3.5, Cau());
        Go(r, "dung", ""); Kt("xoá trống: về số máy 1.359,75", O(HangMa(g, "ONG_DN100"), "dung") == "1.359,75", O(HangMa(g, "ONG_DN100"), "dung")); // 125,5 + 1234,25

        ComboBox muc = F<ComboBox>(The(0), "chonMuc"); TextBox tim = F<TextBox>(The(0), "tim"); PhienKl p = Lenh.Phien;
        muc.SelectedIndex = muc.Items.IndexOf(Lenh.KL_DuLieu().TenMuc("VACH_TUONG")); Bom();
        Kt("lọc một mục: 1 nhóm + 2 dòng", g.Rows.Count == 3, g.Rows.Count.ToString());
        Go(HangMa(g, "HVT_TU"), "dung", "6"); r = HangMa(g, "HVT_VOI"); // 6 tủ × 1 họng
        Kt("đang lọc, sửa số tủ thành 6: cuộn vòi suy ra 6, phiên còn đủ 9 dòng", O(r, "dung") == "6" && Lenh.Phien.Dong.Count == 9 && ReferenceEquals(r.Tag, Lenh.Phien.Dong.First(d => d.Ma == "HVT_VOI")), O(r, "dung") + " " + p.Dong.Count);
        Go(HangMa(g, "HVT_TU"), "dung", "0"); Bom(); Kt("tủ 0: dòng cuộn vòi mất, lưới dựng lại", g.Rows.Count == 2 && HangMa(g, "HVT_VOI") == null, g.Rows.Count.ToString());
        Go(HangMa(g, "HVT_TU"), "dung", ""); Bom(); Kt("trả lại số máy: dòng cuộn vòi hiện lại", g.Rows.Count == 3 && O(HangMa(g, "HVT_VOI"), "dung") == "4", g.Rows.Count.ToString());
        muc.SelectedIndex = 0; tim.Text = "dau bao khoi"; Bom(); Kt("tìm không dấu ra đầu báo khói", HangMa(g, "BC_KHOI") != null && HangMa(g, "HVT_TU") == null, g.Rows.Count.ToString()); tim.Text = ""; Bom();

        g.CurrentCell = HangMa(g, "ONG_GIO_HK").Cells["ten"]; Bom(); string dg = F<TextBox>(The(0), "dienGiai").Text; Kt("diễn giải có m² ống gió", dg.Contains("26,88 m²"), dg);
        r = HangMa(g, "BC_KHOI"); BamO(g, r, "xem"); Kt("Xem: gửi đúng handle", string.Join(",", Lenh.DaXem.ToArray()) == "BC_KHOI_1,BC_KHOI_2" && Cau().Contains("2 đối tượng"), Cau());
        BamO(g, HangMa(g, "HVT_VOI"), "xem"); Kt("Xem dòng suy ra: nói không có đối tượng", Cau().Contains("không có đối tượng"), Cau());

        AcApp.TrongHop = f => { F<TextBox>(f, "loc").Text = "tu go ten"; Bom(); f.GetType().GetMethod("Xong", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(f, null); };
        g.CurrentCell = HangMa(g, "HVT_TU").Cells["ten"]; Bam(The(0), "Thêm dòng…"); Bam(The(0), "Thêm dòng…"); r = HangMa(g, "TAY_2");
        Kt("thêm hai dòng tự gõ: mã khác nhau, cùng mục đang chọn, sửa được tên", HangMa(g, "TAY_1") != null && r != null && ((Dong)r.Tag).Muc == "VACH_TUONG" && !r.Cells["ten"].ReadOnly, g.Rows.Count.ToString());
        Go(r, "ten", "Giá treo tủ"); Go(r, "dung", "2,2"); Kt("  hàng đếm cái đặt hàng làm tròn lên 3", O(HangMa(g, "TAY_2"), "dat") == "3" && O(HangMa(g, "TAY_2"), "ten") == "Giá treo tủ", O(HangMa(g, "TAY_2"), "dat"));
        g.CurrentCell = HangMa(g, "TAY_1").Cells["ten"]; Bam(The(0), "Xoá dòng"); Kt("  xoá dòng gõ tay", HangMa(g, "TAY_1") == null && HangMa(g, "TAY_2") != null, "còn");
        g.CurrentCell = HangMa(g, "BC_KHOI").Cells["ten"]; Bam(The(0), "Xoá dòng"); Kt("  dòng máy đo không xoá, chỉ cách gõ 0", HangMa(g, "BC_KHOI") != null && Cau().Contains("gõ 0"), Cau());

        int luu = Lenh.SoLanLuu; Go(HangMa(g, "BC_KHOI"), "ghi", "gồm 2 cái dự phòng"); Go(HangMa(g, "BC_KHOI"), "dung", "42"); Go(HangMa(g, "BC_KHOI"), "dung", null); Kt("sửa ghi chú, số: cất vào bản vẽ mỗi lần một lượt, mở ô rồi thôi thì không", Lenh.SoLanLuu == luu + 2, (Lenh.SoLanLuu - luu).ToString());
        Lenh.LoiLuu = "bản vẽ đang khoá"; Go(HangMa(g, "BC_KHOI"), "dung", ""); Lenh.LoiLuu = ""; Kt("  không cất được: báo ở chân cửa sổ", Cau().Contains("Chưa cất được") && Cau().Contains("đang khoá"), Cau());
        Bam(The(0), "Xuất Excel"); Kt("xuất Excel: báo đường dẫn", Cau().Contains("thu_KL.xlsx") && !Cau().Contains("cất thành"), Cau());
        Lenh.FileCat = "Z:\\khong_co\\thu_KL_cu_20261225_200000.xlsx"; Bam(The(0), "Xuất Excel"); Lenh.FileCat = ""; Kt("  file cũ đã sửa: nói cất thành tên gì", Cau().Contains("cất thành thu_KL_cu_20261225_200000.xlsx"), Cau()); Bam(The(0), "Gửi web"); Kt("web chưa bật: báo lỗi", Cau().Contains("chưa bật"), Cau());
        string loiWeb = Lenh.LoiWeb; Lenh.LoiWeb = ""; Lenh.NhacWeb = "Không gửi 1 dòng vì không có mã trong danh mục: Giá treo tủ."; Bam(The(0), "Gửi web"); Kt("gửi web xong: nói dòng nào không gửi", Cau().Contains("Đã gửi") && Cau().Contains("Giá treo tủ"), Cau()); Lenh.LoiWeb = loiWeb; Lenh.NhacWeb = "";
        AcDoc doc = AcApp.DocumentManager.MdiActiveDocument; Bam(The(0), "Chèn bảng"); Kt("chèn bảng: gửi lệnh, cất cửa sổ", AcDoc.Gui.Last() == "PCCC_KL_BANG" && !cs.Visible, AcDoc.Gui.Last()); doc.Xong(true); Bom(); Kt("  Esc thì hiện lại", cs.Visible, "mất");
        Bam(The(0), "Bóc lại"); Kt("bóc lại: giữ dòng gõ tay", HangMa(g, "TAY_2") != null && Cau().Contains("Đã bóc lại"), Cau());
        string h = Hop(); Kt("không hộp thoại lạ", h == "", h);
    }
    static readonly Color Vang = Color.FromArgb(255, 240, 140), Cam = Color.FromArgb(255, 204, 153);
    // Người dùng bấm sang bản vẽ khác, chưa bấm vào cửa sổ này nên không có sự kiện Activated.
    static void DoiBanVe()
    {
        Mo(PhienMau()); MoThe(0); PhienKl b = new PhienKl { BanVe = "ban_2.dwg", Luc = "25/12/2026 15:00", DonVi = "mm" }; b.Dong.Add(D("BC_KHOI", "", CachKl.Dem, 7, 0, 0));
        Lenh.Phien = b; AcApp.DocumentManager.DoiBanVe(); Bom(); DataGridViewRow r = HangMa(Kl(), "BC_KHOI");
        Kt("đổi bản vẽ: cửa sổ hiện ngay số của bản đó", cs.Text.Contains("ban_2.dwg") && Kl().Rows.Count == 2 && r != null && O(r, "dung") == "7", cs.Text + " " + Kl().Rows.Count);
        Lenh.Phien = null; AcApp.DocumentManager.DoiBanVe(); Bom();
        Kt("  sang bản chưa bóc: lưới trống, có câu chỉ việc", Kl().Rows.Count == 0 && Cau().Contains("chưa bóc") && !cs.Text.Contains(".dwg"), cs.Text + " " + Kl().Rows.Count + " " + Cau());

        // hai bản vẽ cùng đã bóc, gán ở bản A: bản nào mở lại cũng phải bóc lại, dù cửa sổ đã sang bản khác ở giữa
        b = PhienMau(); b.BanVe = "ban_2.dwg"; Lenh.Phien = b; PhienKl a = PhienMau(); Mo(a); MoThe(1); int boc = Lenh.SoLanBoc;
        LuoiGan lu = F<LuoiGan>(The(1), "luoi"); DataGridView g = F<DataGridView>(lu, "g"); g.ClearSelection(); Hang(g, "ten", "KHUNG_TEN_A1").Selected = true; Bam(lu, "Không đếm");
        Lenh.Phien = b; AcApp.DocumentManager.DoiBanVe(); Bom(); Lenh.Phien = a; AcApp.DocumentManager.DoiBanVe(); Bom(); Kt("gán ở bản A, sang B rồi về A: đang ở thẻ khác thì chưa bóc", Lenh.SoLanBoc == boc, (Lenh.SoLanBoc - boc).ToString());
        MoThe(0); Kt("  mở thẻ Khối lượng của A: bóc lại đúng một lần", Lenh.SoLanBoc == boc + 1 && Cau().Contains("Đã bóc lại"), (Lenh.SoLanBoc - boc) + Cau());
        Lenh.Phien = b; AcApp.DocumentManager.DoiBanVe(); Bom(); Kt("  sang B khi đang ở thẻ Khối lượng: B cũng bóc lại một lần", Lenh.SoLanBoc == boc + 2, (Lenh.SoLanBoc - boc).ToString());
        AcApp.DocumentManager.DoiBanVe(); Bom(); Kt("  không đổi gì thì thôi", Lenh.SoLanBoc == boc + 2, (Lenh.SoLanBoc - boc).ToString());
        Lenh.LanGan++; Bam(The(0), "Xuất Excel"); Kt("gán bằng lệnh gõ tay rồi bấm Xuất Excel: bóc lại trước khi ghi", Lenh.SoLanBoc == boc + 3 && Cau().Contains("Đã ghi"), (Lenh.SoLanBoc - boc) + Cau());
        Lenh.LanGan++; Bam(The(0), "Gửi web"); Kt("  Gửi web cũng vậy", Lenh.SoLanBoc == boc + 4, (Lenh.SoLanBoc - boc).ToString());
        Lenh.LanGan++; Bam(The(0), "Chèn bảng"); Kt("  Chèn bảng cũng vậy", Lenh.SoLanBoc == boc + 5 && AcDoc.Gui.Last() == "PCCC_KL_BANG", (Lenh.SoLanBoc - boc).ToString()); AcApp.DocumentManager.MdiActiveDocument.Xong(true); Bom();
    }

    static void BamO(DataGridView g, DataGridViewRow r, string cot)
    {
        typeof(DataGridView).GetMethod("OnCellContentClick", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(g, new object[] { new DataGridViewCellEventArgs(g.Columns[cot].Index, r.Index) }); Bom();
    }

    static void Gan()
    {
        Mo(PhienMau()); MoThe(1); LuoiGan lu = F<LuoiGan>(The(1), "luoi"); DataGridView g = F<DataGridView>(lu, "g"); int boc = Lenh.SoLanBoc;
        Kt("gán block: đủ 6 block, chưa gán đứng trước", g.Rows.Count == 6 && O(g.Rows[0], "tt") != "Đã gán" && O(g.Rows[5], "tt") != "Chưa gán", g.Rows.Count.ToString());
        Lenh.DaGan.Clear(); Bam(lu, "Nhận hết dòng chắc"); // chắc ≥ 0,8 và chưa gán: NUT_AN_1 (0,9), DAU_NHIET (0,95)
        Kt("nhận hết dòng chắc: đúng 2 block", string.Join(",", Lenh.DaGan.ToArray()) == "NUT_AN_1=BC_NUTAN,DAU_NHIET=BC_NHIET" && O(Hang(g, "ten", "DAU_NHIET"), "tt") == "Đã gán", string.Join(",", Lenh.DaGan.ToArray()));
        g.ClearSelection(); Hang(g, "ten", "KHUNG_TEN_A1").Selected = true; Bam(lu, "Không đếm"); Kt("không đếm khung tên", O(Hang(g, "ten", "KHUNG_TEN_A1"), "tt") == "Không đếm" && Lenh.DaGan.Last() == "KHUNG_TEN_A1=-", Lenh.DaGan.Last());
        Bam(lu, "Bỏ gán"); Kt("  bỏ gán về Chưa gán", O(Hang(g, "ten", "KHUNG_TEN_A1"), "tt") == "Chưa gán", O(Hang(g, "ten", "KHUNG_TEN_A1"), "tt"));
        g.ClearSelection(); Hang(g, "ten", "DEN_TREN_TRAN").Selected = true;
        AcApp.TrongHop = f => { F<TextBox>(f, "loc").Text = "BC_KHOI"; Bom(); DataGridView ds = F<DataGridView>(f, "ds"); ds.CurrentCell = ds.Rows.Cast<DataGridViewRow>().First(r => ((VatTu)r.Tag).ma == "BC_KHOI").Cells[1]; f.GetType().GetMethod("Xong", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(f, null); };
        Bam(lu, "Chọn mã…"); Kt("chọn mã khác", Lenh.DaGan.Last() == "DEN_TREN_TRAN=BC_KHOI", Lenh.DaGan.Last());
        Lenh.LoiGan = "file riêng đang hỏng"; Bam(lu, "Không đếm"); Lenh.LoiGan = ""; Kt("ghi hỏng: báo lỗi, giữ mã cũ", Cau().Contains("đang hỏng") && O(Hang(g, "ten", "DEN_TREN_TRAN"), "tt") == "Đã gán", Cau());
        Kt("gán chưa bóc lại ngay", Lenh.SoLanBoc == boc, Lenh.SoLanBoc.ToString()); MoThe(0); Kt("  mở thẻ Khối lượng thì bóc lại đúng một lần", Lenh.SoLanBoc == boc + 1, Lenh.SoLanBoc.ToString());
        MoThe(1); MoThe(0); Kt("  không sửa gì thì không bóc lại", Lenh.SoLanBoc == boc + 1, Lenh.SoLanBoc.ToString());
        string h = Hop(); Kt("không hộp thoại lạ", h == "", h);
    }

    static void Mau()
    {
        MoThe(2); DataGridView g = F<DataGridView>(The(2), "g"); int n = g.Rows.Count;
        Go(Hang(g, "ma", "BC_KHOI"), "block", "DAU_KHOI_CUA_TOI"); Bom(); DataGridViewRow r = Hang(g, "ma", "BC_KHOI");
        Kt("đổi tên block mẫu", n > 50 && O(r, "block") == "DAU_KHOI_CUA_TOI" && O(r, "nguon") == "Của tôi" && r.Cells["block"].Style.BackColor == Vang, O(r, "block"));
        g.CurrentCell = r.Cells["ten"]; Bam(The(2), "Lấy block của tôi…"); Kt("lấy block của tôi: gửi lệnh kèm mã, cất cửa sổ", AcDoc.Gui.Last() == "PCCC_KL_BLOCK Thay BC_KHOI" && !cs.Visible, AcDoc.Gui.Last()); AcApp.DocumentManager.MdiActiveDocument.Xong(false); Bom();
        g.CurrentCell = Hang(g, "ma", "BC_KHOI").Cells["ten"]; Bam(The(2), "Trả về mẫu"); Bom(); Kt("trả về mẫu", O(Hang(g, "ma", "BC_KHOI"), "nguon") == "Mẫu", O(Hang(g, "ma", "BC_KHOI"), "nguon"));
        Bam(The(2), "Thay hết trên bản vẽ"); string h = Hop(); Kt("thay hết: hỏi trước rồi mới thay", h.Contains("Thay mọi ký hiệu") && Lenh.DaGan.Last() == "thay BC_KHOI", h + Lenh.DaGan.Last());
    }

    static void Layer()
    {
        MoThe(3); DataGridView g = F<DataGridView>(The(3), "g"); LuoiGan lu = F<LuoiGan>(The(3), "luoi"); DataGridView d = F<DataGridView>(lu, "g");
        Bam(The(3), "Bộ tên $."); Bom(); Kt("bộ tên $.", O(Hang(g, "ma", "ONG_DN25"), "ten") == "$.2.9DN25", O(Hang(g, "ma", "ONG_DN25"), "ten"));
        Go(Hang(g, "ma", "ONG_DN25"), "ten", "ONG CUA TOI"); Bom(); Kt("đổi tên layer mẫu", O(Hang(g, "ma", "ONG_DN25"), "ten") == "ONG CUA TOI", O(Hang(g, "ma", "ONG_DN25"), "ten"));
        Go(Hang(g, "ma", "ONG_DN32"), "ten", "ONG CUA TOI"); Bom(); Kt("  trùng tên: báo, giữ tên cũ", Cau().Contains("Đã có layer") && O(Hang(g, "ma", "ONG_DN32"), "ten") != "ONG CUA TOI", Cau());
        Go(Hang(g, "ma", "ONG_DN25"), "mau", "300"); Kt("màu 300: báo, giữ màu cũ", Cau().Contains("1–255") && O(Hang(g, "ma", "ONG_DN25"), "mau") == "3", Cau());
        Go(Hang(g, "ma", "ONG_DN25"), "mau", "5"); Bom(); Kt("màu 5", O(Hang(g, "ma", "ONG_DN25"), "mau") == "5", O(Hang(g, "ma", "ONG_DN25"), "mau"));
        g.ClearSelection(); Hang(g, "ma", "ONG_DN25").Selected = true; Bam(The(3), "Trả về mẫu"); Bom(); DataGridViewRow r = Hang(g, "ma", "ONG_DN25"); Kt("trả về mẫu cả tên lẫn màu", O(r, "ten") == "PCCC_ONG_DN25" && O(r, "mau") == "3", O(r, "ten") + O(r, "mau"));
        Bam(The(3), "Bộ tên PCCC_"); Bom(); Lenh.DaGan.Clear(); Bam(lu, "Nhận hết dòng chắc"); Kt("layer bản vẽ: nhận đúng 1 dòng chắc", d.Rows.Count == 4 && string.Join(",", Lenh.DaGan.ToArray()) == "$.2.1DN100=ONG_DN100", string.Join(",", Lenh.DaGan.ToArray()));
        string h = Hop(); Kt("không hộp thoại lạ", h == "", h);
    }

    static void QuyUoc()
    {
        MoThe(0); int boc0 = Lenh.SoLanBoc, tinh0 = Lenh.SoLanTinh;
        MoThe(4); TheKl t = The(4); TabControl con = CayCon(t).OfType<TabControl>().First(); DataGridView kh = F<DataGridView>(t, "gKhu"), so = F<DataGridView>(t, "gSo"), sr = F<DataGridView>(t, "gSuyRa"), ta = F<DataGridView>(t, "gTach");
        Go(Hang(kh, "ten", "Tầng 2-4"), "tuyen", "3,2"); Go(Hang(kh, "ten", "Tầng 1"), "san", "-3,5"); Go(Hang(kh, "ten", "Tầng 2-4"), "tang", "2,5");
        Kt("  sửa khu tính lại ngay, không quét lại", Lenh.SoLanBoc == boc0 && Lenh.SoLanTinh == tinh0 + 2, Lenh.SoLanTinh + " " + tinh0); Kt("khu: cao tuyến 3,2; sàn hầm -3,5; số tầng 2,5 bị chặn", Lenh.Phien.Khu[1].CaoTuyen == 3.2 && Lenh.Phien.Khu[0].CaoSan == -3.5 && Lenh.Phien.Khu[1].SoTang == 3 && Cau().Contains("số nguyên"), Cau());
        // cao độ sàn ghi như trên bản vẽ: +3.600 là 3,6 m, cùng cách đọc với dòng lệnh
        Kt("cao sàn +3.600, 3.600, 7,2, −3,5, ±0.000: 3,6; 3,6; 7,2; -3,5; 0", string.Join(" ", new[] { "+3.600", "", "3.600", "7,2", "\u22123,5", "±0.000" }.Select(s => { Go(Hang(kh, "ten", "Tầng 2-4"), "san", s); return Lenh.Phien.Khu[1].CaoSan.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) + "[" + O(Hang(kh, "ten", "Tầng 2-4"), "san") + "]"; }).ToArray()) == "3.6[3,6] NaN[] 3.6[3,6] 7.2[7,2] -3.5[-3,5] 0[0]",
            Lenh.Phien.Khu[1].CaoSan + " " + O(Hang(kh, "ten", "Tầng 2-4"), "san"));
        Go(Hang(kh, "ten", "Tầng 2-4"), "san", "abc"); Kt("  gõ abc: báo, giữ số cũ", Cau().Contains("Giữ số cũ") && Cau().Contains("abc") && Lenh.Phien.Khu[1].CaoSan == 0 && O(Hang(kh, "ten", "Tầng 2-4"), "san") == "0", Cau());
        Kt("cao tuyến 3.200 là 3,2 m; 3200, 0, -1 bị chặn", string.Join(" ", new[] { "3.200", "3200", "0", "-1", "4,5" }.Select(s => { Go(Hang(kh, "ten", "Tầng 2-4"), "tuyen", s); return Lenh.Phien.Khu[1].CaoTuyen.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture); }).ToArray()) == "3.2 3.2 3.2 3.2 4.5", Lenh.Phien.Khu[1].CaoTuyen + " " + Cau());
        Go(Hang(kh, "ten", "Tầng 2-4"), "san", "3600"); Kt("  cao sàn 3600 (gõ theo mm): báo, giữ số cũ", Cau().Contains("theo m") && Lenh.Phien.Khu[1].CaoSan == 0, Lenh.Phien.Khu[1].CaoSan + " " + Cau());
        con.SelectedIndex = 1; Bom(); string ten = Lenh.KL_DuLieu().QuyUoc.First(q => q.Ma == "HH_DAY").Ten; Go(Hang(so, "ten", ten), "tri", "2,5"); Lenh.DocLaiDuLieu();
        Kt("quy ước hao hụt dây 2,5: ghi file, đọc lại đúng", Lenh.KL_DuLieu().Tri("HH_DAY") == 2.5 && Hang(so, "ten", ten).Cells["tri"].Style.BackColor == Vang, Lenh.KL_DuLieu().Tri("HH_DAY").ToString());
        Go(Hang(so, "ten", ten), "tri", ""); Lenh.DocLaiDuLieu(); Kt("  xoá trống: về số mẫu 10", Lenh.KL_DuLieu().Tri("HH_DAY") == 10 && O(Hang(so, "ten", ten), "tri") == "10", O(Hang(so, "ten", ten), "tri"));
        con.SelectedIndex = 2; Bom(); DataGridViewRow r = sr.Rows.Cast<DataGridViewRow>().First(x => (string)x.Tag == "HVT_VOI"); r.Cells["bat"].Value = false; Bom(); Lenh.DocLaiDuLieu();
        Kt("tắt quy tắc cuộn vòi: ghi file", !Lenh.KL_DuLieu().QuyTac.First(q => q.Ma == "HVT_VOI").Bat, "còn bật");
        con.SelectedIndex = 3; Bom(); r = ta.Rows.Cast<DataGridViewRow>().First(x => ((GopTachKl)x.Tag).MaGop == "HVT_TU"); r.Cells["bat"].Value = false; Bom(); Kt("HVT_TU mặc định tách, bỏ đánh dấu: ghi ngược mặc định", Lenh.Phien.TuyChon.Tach.Contains("HVT_TU"), "không");
        r.Cells["bat"].Value = true; Bom(); Kt("  đánh dấu lại: hết", !Lenh.Phien.TuyChon.Tach.Contains("HVT_TU"), "còn");
        CheckBox c = CayCon(t).OfType<CheckBox>().First(x => x.Text.StartsWith("Kể cả layer tắt")); c.Checked = true; Bom(); Kt("tuỳ chọn layer tắt vào phiên", Lenh.Phien.TuyChon.KeLayerTat, "không");
        int boc = Lenh.SoLanBoc; MoThe(0); Kt("  sang Khối lượng: bóc lại, giữ tuỳ chọn", Lenh.SoLanBoc == boc + 1 && Lenh.Phien.TuyChon.KeLayerTat && cs.Visible, Lenh.SoLanBoc.ToString());
        File.WriteAllText(Lenh.FileRieng, "{hỏng"); Lenh.DocLaiDuLieu(); MoThe(4); con.SelectedIndex = 1; Bom(); Go(Hang(so, "ten", ten), "tri", "9"); string h = Hop();
        Kt("file riêng hỏng: báo, giữ số cũ, không ghi đè file", h.Contains("Không đọc được") && O(Hang(so, "ten", ten), "tri") == "10" && File.ReadAllText(Lenh.FileRieng) == "{hỏng", h); File.Delete(Lenh.FileRieng); Lenh.DocLaiDuLieu(); con.SelectedIndex = 0;
    }

    /// Tính bằng KlTinh thật: sửa số tủ thì vòi, lăng đổi theo ngay; đổi bộ hao hụt thì cột Đặt hàng đổi ngay.
    static void SuyRaThat()
    {
        PhienKl p = new PhienKl { BanVe = "thu.dwg" };
        p.Mon.Add(new Mon { Ma = "HVT_TU", Sl = 4, Handle = "1" }); p.Mon.Add(new Mon { Ma = "ONG_DN100", Sl = 100, Handle = "2", Cach = CachKl.Do });
        Lenh.Phien = p; Lenh.KL_TinhLai(); Mo(p); MoThe(0); DataGridView g = Kl(); int boc = Lenh.SoLanBoc;
        Kt("suy ra thật: 4 tủ ra 4 vòi, 4 lăng; ống 100 m × 1,2 = 120,00", O(HangMa(g, "HVT_VOI"), "dung") == "4" && O(HangMa(g, "HVT_LANG"), "dung") == "4" && O(HangMa(g, "ONG_DN100"), "dat") == "120,00", O(HangMa(g, "ONG_DN100"), "dat"));
        Go(HangMa(g, "HVT_TU"), "dung", "6"); // 6 tủ × 1 cuộn, 1 lăng mỗi tủ
        Kt("  gõ 6 tủ: vòi 6, lăng 6 ngay trên lưới, không quét lại", O(HangMa(g, "HVT_VOI"), "dung") == "6" && O(HangMa(g, "HVT_LANG"), "dung") == "6" && Lenh.SoLanBoc == boc, O(HangMa(g, "HVT_VOI"), "dung"));
        Go(HangMa(g, "HVT_TU"), "dung", ""); Kt("  xoá trống: vòi, lăng về 4", O(HangMa(g, "HVT_VOI"), "dung") == "4" && O(HangMa(g, "HVT_LANG"), "dung") == "4", O(HangMa(g, "HVT_VOI"), "dung"));

        // dòng thêm tay có mã: hao hụt, mục in như dòng máy đo. Ống thép 20 %: 30 × 1,2 = 36; dây báo cháy in ở mục Báo cháy chứ không phải mục Dây
        Action<string> chonMa = ma => { AcApp.TrongHop = f => { F<TextBox>(f, "loc").Text = ma; Bom(); DataGridView ds = F<DataGridView>(f, "ds"); ds.CurrentCell = ds.Rows.Cast<DataGridViewRow>().First(x => ((VatTu)x.Tag).ma == ma).Cells[1]; f.GetType().GetMethod("Xong", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(f, null); }; Bam(The(0), "Thêm dòng…"); };
        chonMa("ONG_DN50"); Go(HangMa(g, "ONG_DN50"), "dung", "30"); Kt("thêm tay ONG_DN50 30 m: hao hụt 20, đặt hàng 36,00", O(HangMa(g, "ONG_DN50"), "hh") == "20" && O(HangMa(g, "ONG_DN50"), "dat") == "36,00", O(HangMa(g, "ONG_DN50"), "hh") + "|" + O(HangMa(g, "ONG_DN50"), "dat"));
        chonMa("DAY_BC_10"); Kt("  thêm tay DAY_BC_10: vào mục BAO_CHAY, hao hụt 10", ((Dong)HangMa(g, "DAY_BC_10").Tag).Muc == "BAO_CHAY" && O(HangMa(g, "DAY_BC_10"), "hh") == "10", ((Dong)HangMa(g, "DAY_BC_10").Tag).Muc);
        foreach (string ma in new[] { "ONG_DN50", "DAY_BC_10" }) { g.CurrentCell = HangMa(g, ma).Cells["ten"]; Bam(The(0), "Xoá dòng"); }

        // mã máy đo được: thêm dòng riêng cộng vào; xoá, sửa quy cách dòng thêm tay thì phụ kiện suy ra theo ngay
        Func<string, DataGridViewRow> tay = ma => g.Rows.Cast<DataGridViewRow>().First(x => x.Tag is Dong && ((Dong)x.Tag).Ma == ma && ((Dong)x.Tag).Cach == CachKl.Tay);
        chonMa("ONG_DN100"); string cau = Cau(); Go(tay("ONG_DN100"), "dung", "30");
        Kt("thêm dòng cho ống máy đo 100 m: dòng riêng, câu báo nói cộng vào, có câu nhắc", cau.Contains("cộng vào 100,00 m") && O(HangMa(g, "ONG_DN100"), "dung") == "100,00" && O(tay("ONG_DN100"), "dung") == "30,00" && p.CanhBao.Any(c => c.Contains("100,00 + 30,00 m")), cau);
        chonMa("HVT_VOI"); Kt("  mã đang suy ra: vào đúng dòng đó, nói số gõ sẽ thay", Cau().Contains("sẽ thay số đó") && g.Rows.Cast<DataGridViewRow>().Count(x => x.Tag is Dong && ((Dong)x.Tag).Ma == "HVT_VOI") == 1, Cau());
        chonMa("HVT_TU"); Go(tay("HVT_TU"), "dung", "5"); Kt("  thêm 5 tủ vào 4 tủ máy đếm: vòi 9", O(HangMa(g, "HVT_VOI"), "dung") == "9", O(HangMa(g, "HVT_VOI"), "dung"));
        Go(tay("HVT_TU"), "qc", "TỦ 2 CUỘN VÒI"); Bom(); Kt("  quy cách 2 cuộn vòi: vòi 4 + 5 × 2 = 14 ngay", O(HangMa(g, "HVT_VOI"), "dung") == "14", O(HangMa(g, "HVT_VOI"), "dung"));
        g.CurrentCell = tay("HVT_TU").Cells["ten"]; Bam(The(0), "Xoá dòng"); Kt("  xoá dòng thêm tay: vòi về 4 ngay", O(HangMa(g, "HVT_VOI"), "dung") == "4", O(HangMa(g, "HVT_VOI"), "dung"));
        g.CurrentCell = tay("ONG_DN100").Cells["ten"]; Bam(The(0), "Xoá dòng");

        // ô Cảnh báo đi theo số vừa sửa dù bộ dòng không đổi
        Func<string> cb = () => F<Label>(The(0), "nhanCanhBao").Text + " | " + F<TextBox>(The(0), "canhBao").Text;
        chonMa("ONG_DN100"); Go(tay("ONG_DN100"), "dung", "30"); string cb30 = cb(); Go(tay("ONG_DN100"), "dung", "35"); string cb35 = cb(); Go(tay("ONG_DN100"), "dvt", "cây"); string cbCay = cb(); Go(tay("ONG_DN100"), "dung", "0");
        Kt("  thêm tay 30 rồi 35, đổi ĐVT, rồi 0: ô Cảnh báo đổi theo từng lần, cuối cùng hết câu", cb30.Contains("(1)") && cb30.Contains("100,00 + 30,00 m") && cb35.Contains("100,00 + 35,00 m") && !cb35.Contains("30,00") && cbCay.Contains("100,00 m và 35 cây") && cb() == "Cảnh báo: không có | ", cb30 + " || " + cb35 + " || " + cbCay + " || " + cb());
        g.CurrentCell = tay("ONG_DN100").Cells["ten"]; Bam(The(0), "Xoá dòng");

        // tủ gõ 5 rồi bị xoá trên bản vẽ: sửa ghi chú dòng đó, gõ số dòng khác thì vòi, lăng vẫn 5
        Go(HangMa(g, "HVT_TU"), "dung", "5"); Mon tuVe = p.Mon[0]; p.Mon.RemoveAt(0); Lenh.KL_TinhLai(); Mo(p); Go(HangMa(g, "HVT_TU"), "ghi", "tủ dự phòng"); Go(HangMa(g, "ONG_DN100"), "dung", "120"); Bom();
        Kt("  tủ mất trên bản vẽ, đã sửa ghi chú: tủ 5, vòi 5, lăng 5", new[] { "HVT_TU", "HVT_VOI", "HVT_LANG" }.All(ma => HangMa(g, ma) != null && O(HangMa(g, ma), "dung") == "5") && O(HangMa(g, "HVT_TU"), "ghi").StartsWith("tủ dự phòng"), string.Join(",", p.Dong.Where(x => !x.An).Select(x => x.Ma + "=" + x.Dung).ToArray()));
        Go(HangMa(g, "HVT_TU"), "dung", ""); p.Mon.Insert(0, tuVe); Lenh.KL_TinhLai(); Mo(p); Go(HangMa(g, "ONG_DN100"), "dung", ""); Bom();

        MoThe(4); TheKl t = The(4); Button bang = CayCon(t).OfType<Button>().First(b => b.Text == "Theo bảng của bạn"), dm = CayCon(t).OfType<Button>().First(b => b.Text.StartsWith("Theo định mức")); Label sua = F<Label>(t, "nhanBo"); DataGridView so = F<DataGridView>(t, "gSo");
        Func<string> sang = () => (bang.BackColor == GiaoDien.Cam ? "bang " : "") + (dm.BackColor == GiaoDien.Cam ? "dm " : "") + (sua.Visible ? "sua" : "");
        Kt("bộ hao hụt mặc định: sáng nút Theo bảng của bạn", sang() == "bang ", sang());
        dm.PerformClick(); Bom(); Lenh.DocLaiDuLieu();
        Kt("  bấm định mức: sáng nút, đã ghi file, 0,5 / 1 / 2 %", sang() == "dm " && Lenh.KL_DuLieu().BoHaoHut == BoDuLieu.BO_DINH_MUC && Lenh.KL_DuLieu().Tri("HH_ONG") == 0.5 && Lenh.KL_DuLieu().Tri("HH_DAY") == 1 && Lenh.KL_DuLieu().Tri("HH_LUON_NHUA") == 2, sang() + Lenh.KL_DuLieu().BoHaoHut);
        MoThe(0); Kt("  thẻ Khối lượng tính lại ngay: 100 × 1,005 = 100,50, chân thẻ ghi bộ định mức", O(HangMa(g, "ONG_DN100"), "dat") == "100,50" && F<Label>(The(0), "haoHut").Text.Contains("Theo định mức TT 38/2026") && Lenh.SoLanBoc == boc, O(HangMa(g, "ONG_DN100"), "dat"));
        MoThe(4); CayCon(t).OfType<TabControl>().First().SelectedIndex = 1; Bom(); string ten = Lenh.KL_DuLieu().QuyUoc.First(q => q.Ma == "HH_ONG").Ten;
        Go(Hang(so, "ten", ten), "tri", "7"); Kt("  sửa tay một số: hiện Số bạn sửa, không nút nào sáng, ô vàng", sang() == "sua" && sua.Text == "Số bạn sửa" && Hang(so, "ten", ten).Cells["tri"].Style.BackColor == Vang, sang());
        Go(Hang(so, "ten", ten), "tri", ""); Kt("  xoá trống khi đang theo định mức: về 0,5, sáng lại nút định mức", sang() == "dm " && O(Hang(so, "ten", ten), "tri") == "0,5", sang() + O(Hang(so, "ten", ten), "tri"));
        bang.PerformClick(); Bom(); MoThe(0); Kt("  bấm Theo bảng của bạn: về 120,00", sang() == "bang " && O(HangMa(g, "ONG_DN100"), "dat") == "120,00", sang() + O(HangMa(g, "ONG_DN100"), "dat"));
        Go(HangMa(g, "ONG_DN100"), "hh", "0,5"); MoThe(4); dm.PerformClick(); Bom(); bang.PerformClick(); Bom(); MoThe(0);
        Kt("  hao hụt riêng 0,5 trùng số định mức: đổi bộ qua lại vẫn 0,5", O(HangMa(g, "ONG_DN100"), "dat") == "100,50", O(HangMa(g, "ONG_DN100"), "dat")); Go(HangMa(g, "ONG_DN100"), "hh", "");
        MoThe(4); Go(Hang(so, "ten", ten), "tri", "15"); Hop(); dm.PerformClick(); Bom(); string hoi = Hop();
        Kt("  bộ đang là số bạn gõ: hỏi trước, kê số sẽ mất; trả lời Không thì giữ 15", hoi.StartsWith("Đổi sang") && hoi.Contains("15 %") && Lenh.KL_DuLieu().Tri("HH_ONG") == 15, hoi);
        traLoi = 6; dm.PerformClick(); Bom(); Kt("  trả lời Có: theo định mức 0,5", Hop().StartsWith("Đổi sang") && Lenh.KL_DuLieu().Tri("HH_ONG") == 0.5, Lenh.KL_DuLieu().Tri("HH_ONG").ToString());
        File.Delete(Lenh.FileRieng); Lenh.DocLaiDuLieu();
        string h = Hop(); Kt("không hộp thoại lạ", h == "", h);
    }

    static void ChoAnh() { for (int i = 0, n = -1; i < 12; i++) { if (n != Lenh.SoLanAnh) { n = Lenh.SoLanAnh; i = 0; } Thread.Sleep(20); Application.DoEvents(); } }

    /// 300 loại block: chỉ vẽ ảnh của hàng đang nhìn thấy, bóc lại không vẽ lại, đổi vân tay mới vẽ lại.
    static void AnhBlock()
    {
        PhienKl p = PhienMau(); p.Block.Clear();
        for (int i = 0; i < 300; i++) p.Block.Add(new BlockLa { Ten = "B" + i, So = i + 1, VanTay = "v", Handle = new List<string> { "H" + i }, GoiY = new GoiY { Ma = i % 100 == 0 ? "BC_KHOI" : "", Chac = 0.5 }, DaGan = i == 299 });
        Mo(p); MoThe(0); Lenh.SoLanAnh = 0; MoThe(1); LuoiGan lu = F<LuoiGan>(The(1), "luoi"); DataGridView g = F<DataGridView>(lu, "g"); F<ComboBox>(lu, "tinhTrang").SelectedIndex = 0; ChoAnh();
        int thay = g.DisplayedRowCount(true), n1 = Lenh.SoLanAnh;
        Kt("300 block: chỉ vẽ ảnh hàng đang thấy", thay > 3 && n1 == thay && g.Rows[0].Cells["anh"].Value != null && g.Rows[150].Cells["anh"].Value == null, "thấy " + thay + ", vẽ " + n1);
        // có gợi ý trước (B200 201 cái, B100, B0), rồi nhiều cái nhất (B298 299 cái), đã gán B299 xuống cuối
        string tt = string.Join(",", new[] { 0, 1, 2, 3, 299 }.Select(i => O(g.Rows[i], "ten")).ToArray()); Kt("  thứ tự: có gợi ý, nhiều cái, đã gán cuối", tt == "B200,B100,B0,B298,B299", tt);
        g.FirstDisplayedScrollingRowIndex = 150; ChoAnh(); int n2 = Lenh.SoLanAnh; Kt("  cuộn tới hàng 150: vẽ thêm đúng phần đang thấy", g.Rows[150].Cells["anh"].Value != null && n2 > n1 && n2 <= n1 + g.DisplayedRowCount(true) + 1, n1 + " " + n2);
        g.FirstDisplayedScrollingRowIndex = 0; MoThe(0); Bam(The(0), "Bóc lại"); MoThe(1); ChoAnh(); Kt("  bóc lại: ảnh cũ dùng tiếp, không vẽ lại", Lenh.SoLanAnh == n2 && g.Rows[0].Cells["anh"].Value != null, n2 + " " + Lenh.SoLanAnh);
        Lenh.Phien.Block.First(b => b.Ten == "B200").VanTay = "v2"; MoThe(0); Bam(The(0), "Bóc lại"); MoThe(1); ChoAnh(); Kt("  đổi vân tay một block: vẽ lại đúng một ảnh", Lenh.SoLanAnh == n2 + 1, n2 + " " + Lenh.SoLanAnh);
        CheckBox loc = F<CheckBox>(lu, "chuaGan"); loc.Checked = true; Bom(); Kt("  Chỉ hiện chưa gán: bớt block đã gán", g.Rows.Count == 299 && Hang(g, "ten", "B299") == null, g.Rows.Count.ToString()); loc.Checked = false; Bom();
        string h = Hop(); Kt("không hộp thoại lạ", h == "", h);
    }

    // ---------- nhìn: chữ cụt, nút bị che, ảnh từng thẻ ----------
    static void Soi(Control c, HashSet<string> loi)
    {
        if (!c.Visible) return;
        string ten = c.GetType().Name + " '" + (c.Text.Length > 40 ? c.Text.Substring(0, 40) : c.Text) + "'";
        DataGridView g = c as DataGridView;
        if (g != null)
        {
            foreach (DataGridViewColumn k in g.Columns) if (k.Displayed && TextRenderer.MeasureText(k.HeaderText, k.HeaderCell.InheritedStyle.Font).Width > k.Width + 2) loi.Add("CẮT tiêu đề cột " + k.HeaderText);
            foreach (DataGridViewRow r in g.Rows) if (r.Displayed) foreach (DataGridViewCell o in r.Cells)
                if (o.Displayed && o is DataGridViewTextBoxCell && Convert.ToString(o.Value) != "" && TextRenderer.MeasureText(Convert.ToString(o.Value), o.InheritedStyle.Font, new Size(o.Size.Width - 8, 0), TextFormatFlags.WordBreak).Height > o.Size.Height + 1) loi.Add("CẮT ô " + g.Columns[o.ColumnIndex].HeaderText + ": " + o.Value);
            return;
        }
        Label l = c as Label;
        if (c is ButtonBase || c is TextBoxBase || c is ComboBox || (l != null && l.AutoSize))
        {
            Rectangle o = c.Bounds;
            for (Control p = c.Parent; p != null; o.Offset(p.Location), p = p.Parent) if (!p.ClientRectangle.Contains(o)) { loi.Add("CHE " + ten); break; }
        }
        else if (l != null && l.Text != "" && TextRenderer.MeasureText(l.Text, l.Font, new Size(l.Width - l.Padding.Horizontal, 0), TextFormatFlags.WordBreak).Height > l.Height - l.Padding.Vertical + 2) loi.Add("CẮT " + ten);
        foreach (Control k in c.Controls) Soi(k, loi);
    }

    static void Anh(string ten)
    {
        string d = Environment.GetEnvironmentVariable("THU_ANH"); if (string.IsNullOrEmpty(d)) return;
        using (Bitmap b = new Bitmap(cs.Width, cs.Height)) { cs.DrawToBitmap(b, new Rectangle(Point.Empty, cs.Size)); b.Save(Path.Combine(d, ten + ".png")); }
    }

    static void Nhin()
    {
        string[] the = { "khoi_luong", "gan_block", "block_mau", "layer", "quy_uoc" };
        cs.Close(); Bom(); Kt("đóng cửa sổ: thôi nghe việc đổi bản vẽ", AcApp.DocumentManager.SoNghe == 0, AcApp.DocumentManager.SoNghe.ToString());
        foreach (string mau in new[] { "toi", "sang", "claude" })
        {
            GiaoDien.DatChuDe(mau); Mo(PhienMau());
            foreach (bool nho in new[] { false, true })
            {
                if (nho) cs.Size = cs.MinimumSize;
                for (int i = 0; i < the.Length; i++)
                {
                    MoThe(i); TabControl con = i == 4 ? CayCon(The(4)).OfType<TabControl>().First() : null;
                    if (i == 0) Go(HangMa(Kl(), "HVT_TU"), "dung", "6");
                    for (int j = 0; j < (con == null ? 1 : con.TabCount); j++)
                    {
                        if (con != null) { con.SelectedIndex = j; Bom(); }
                        string ten = mau + (nho ? "_nho_" : "_") + the[i] + (con == null ? "" : "_" + j);
                        HashSet<string> loi = new HashSet<string>(); Soi(cs, loi); Anh(ten);
                        Kt("nhìn " + ten, loi.Count == 0, string.Join(" | ", loi.Take(8).ToArray()));
                    }
                }
            }
            cs.Close(); Bom();
        }
        string h = Hop(); Kt("không hộp thoại lạ", h == "", h);
    }
}
