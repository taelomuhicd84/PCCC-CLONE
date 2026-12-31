// Chỉ cho thu_trang_cai_dat.ps1: lưới layer trang Cài đặt và ô chọn dây trang Báo cháy (mã thật, script bóc từ BangChinh.cs, BangBoTri.cs). Không cần AutoCAD, chạy trên desktop ẩn.
using System; using System.Collections.Generic; using System.Drawing; using System.IO; using System.Linq; using System.Runtime.InteropServices; using System.Threading; using System.Windows.Forms;
namespace TKPCCC {
  public class NutBo : Button { public NutBo(string t, Color c) { Text = t; } }
  public static class GiaoDien { // rút gọn: hộp báo thành chuỗi, đếm số lần lưu
    public static Color Nen = Color.White, ChuMo = Color.Gray, ChuDam = Color.Black, Xanh = Color.Blue; public static Font Nho = SystemFonts.DefaultFont; public static string Loi = ""; public static int SoLuu;
    public static DataGridView Bang() { DataGridView g = new DataGridView(); g.AllowUserToAddRows = false; g.AllowUserToDeleteRows = false; g.RowHeadersVisible = false; g.MultiSelect = false; return g; }
    public static void An(Action v) { Loi = ""; try { v(); } catch (Exception e) { Loi = e.Message; } }
    public static void LuuCaiDat(string k, string v) { SoLuu++; CaiDat.Luu(k, v); }
  }
  public class LopMauKl { public string Ma; }
  public static class Lenh { public static List<string[]> DsLopBanVe() { return new List<string[]>(); } public static List<LopMauKl> KL_DsLopMau() { return new[] { "DAY_BC", "DAY_BC_10", "DAY_NGUON_15_FR", "ONG_DN100", "ONG_DN50", "ONG_DN25" }.Select(x => new LopMauKl { Ma = x }).ToList(); } }
}
class ThuTrangCaiDat {
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr CreateDesktop(string n, IntPtr a, IntPtr b, int c, uint d, IntPtr e);
  [DllImport("user32.dll")] static extern bool SetThreadDesktop(IntPtr h);
  [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int m, IntPtr w, IntPtr l);
  static int sai; static string f;
  static void K(string t, bool d, string g = "") { if (!d) sai++; Console.WriteLine((d ? "DAT   " : "LOI   ") + t + (g == "" ? "" : "  [" + g + "]")); }
  static int Main() {
    int ma = 1; IntPtr ban = CreateDesktop("tkpccc_thu_tcd", IntPtr.Zero, IntPtr.Zero, 0, 0x10000000, IntPtr.Zero);
    Thread t = new Thread(delegate() { if (!SetThreadDesktop(ban)) { Console.WriteLine("LOI   khong dung duoc desktop an"); return; } try { ma = Chay(); } catch (Exception e) { Console.WriteLine("LOI   " + e); } });
    t.Start(); if (!t.Join(50000)) { Console.WriteLine("LOI   qua gio"); Environment.Exit(2); } return ma;
  }
  static string[] D(string ten, string ma, string mau = "1") { return new[] { ten, mau, "Continuous", "BC", "", ma }; }
  static void Doi(string ma, string ten) { List<string[]> b = TKPCCC.CaiDat.LopDay(); b.First(r => r[5] == ma)[0] = ten; TKPCCC.CaiDat.LuuLopDay(b); } // the Layer / AutoCAD khac doi ten
  static string Ten(string ma) { return TKPCCC.CaiDat.TenLop(ma); }
  static int Chay() {
    f = Environment.GetEnvironmentVariable("TKPCCC_CAI_DAT"); if (string.IsNullOrEmpty(f)) throw new Exception("thieu TKPCCC_CAI_DAT");
    Form w = new Form { ShowInTaskbar = false, Size = new Size(700, 500) }; Panel tr1 = new Panel { Dock = DockStyle.Fill }, tr2 = new Panel { Dock = DockStyle.Fill, Visible = false }; w.Controls.Add(tr1); w.Controls.Add(tr2); w.Show();
    Action sang = delegate { tr1.Visible = false; tr2.Visible = true; Application.DoEvents(); }, ve = delegate { tr2.Visible = false; tr1.Visible = true; Application.DoEvents(); };
    // ---- luoi layer
    File.WriteAllText(f, "{}"); Control p = TKPCCC.LuoiThat.BangLopDay(); tr1.Controls.Add(p); Application.DoEvents();
    DataGridView g = p.Controls.OfType<DataGridView>().First(); Func<string, Button> nut = c => p.Controls.OfType<Button>().First(x => x.Text == c); Func<string, int> dong = m => g.Rows.Cast<DataGridViewRow>().First(r => (string)r.Cells[5].Value == m).Index; Func<string, string> o = m => (string)g.Rows[dong(m)].Cells[0].Value, mau = m => (string)g.Rows[dong(m)].Cells[1].Value;
    K("mo trang: luoi 6 dong mac dinh", g.Rows.Count == 6);
    Doi("ONG_DN25", "ONG NHANH"); sang(); ve(); K("doi ten o the Layer, mo lai trang: luoi theo ten moi", o("ONG_DN25") == "ONG NHANH", o("ONG_DN25"));
    g.Rows[dong("ONG_DN50")].Cells[1].Value = "4"; nut("Lưu").PerformClick(); K("sua mau dong khac, Luu: ten moi con", Ten("ONG_DN25") == "ONG NHANH" && TKPCCC.CaiDat.LopDay().First(r => r[5] == "ONG_DN50")[1] == "4" && TKPCCC.GiaoDien.Loi == "", Ten("ONG_DN25") + " " + TKPCCC.GiaoDien.Loi);
    g.Rows[dong("ONG_DN50")].Cells[1].Value = "5"; nut("Lưu").PerformClick(); K("Luu lan nua ngay: duoc", TKPCCC.CaiDat.LopDay().First(r => r[5] == "ONG_DN50")[1] == "5" && TKPCCC.GiaoDien.Loi == "", TKPCCC.GiaoDien.Loi);
    Doi("ONG_DN25", "ONG KHAC"); g.Rows[dong("ONG_DN50")].Cells[1].Value = "6"; nut("Lưu").PerformClick();
    K("bang doi o noi khac khi trang dang mo, Luu: khong ghi de, co bao", Ten("ONG_DN25") == "ONG KHAC" && TKPCCC.GiaoDien.Loi.StartsWith("Chưa lưu"), Ten("ONG_DN25") + " | " + TKPCCC.GiaoDien.Loi);
    K("sau khi bao: luoi la bang moi", o("ONG_DN25") == "ONG KHAC" && mau("ONG_DN50") == "5", o("ONG_DN25") + " " + mau("ONG_DN50"));
    g.Rows[dong("ONG_DN50")].Cells[1].Value = "6"; nut("Lưu").PerformClick(); K("sua lai roi Luu: duoc", Ten("ONG_DN25") == "ONG KHAC" && TKPCCC.CaiDat.LopDay().First(r => r[5] == "ONG_DN50")[1] == "6" && TKPCCC.GiaoDien.Loi == "", TKPCCC.GiaoDien.Loi);
    g.Rows[dong("ONG_DN50")].Cells[1].Value = "3"; sang(); ve(); K("dang sua do, chuyen trang roi ve: con nguyen", mau("ONG_DN50") == "3", mau("ONG_DN50"));
    TKPCCC.CaiDat.Luu("agy_models", "a|b"); nut("Lưu").PerformClick(); K("noi khac luu khoa khac: khong bao nham", TKPCCC.GiaoDien.Loi == "" && TKPCCC.CaiDat.LopDay().First(r => r[5] == "ONG_DN50")[1] == "3", TKPCCC.GiaoDien.Loi);
    nut("Mặc định").PerformClick(); sang(); ve(); K("bam Mac dinh chua Luu, chuyen trang: con mac dinh", o("ONG_DN25") == "PCCC_ONG_DN25", o("ONG_DN25")); nut("Lưu").PerformClick(); K("Mac dinh roi Luu: duoc", Ten("ONG_DN25") == "PCCC_ONG_DN25" && TKPCCC.GiaoDien.Loi == "", TKPCCC.GiaoDien.Loi);
    g.Rows[dong("ONG_DN50")].Cells[1].Value = "999"; nut("Lưu").PerformClick(); K("mau sai: bao loi cu, khong luu", TKPCCC.GiaoDien.Loi.Contains("ACI") && TKPCCC.CaiDat.LopDay().First(r => r[5] == "ONG_DN50")[1] == "1", TKPCCC.GiaoDien.Loi);
    // ---- o dang go do (chua Enter)
    File.WriteAllText(f, "{}"); sang(); ve(); nut("Mặc định").PerformClick(); nut("Lưu").PerformClick(); w.Activate(); g.Focus();
    g.CurrentCell = g.Rows[dong("ONG_DN50")].Cells[0]; bool go = g.BeginEdit(true); if (g.EditingControl != null) g.EditingControl.Text = "ONG GO DO"; Console.WriteLine("      vao che do go: " + go + ", o go " + (g.EditingControl != null));
    sang(); ve(); K("dang go do o, chuyen trang roi ve: chu vua go con", (g.IsCurrentCellInEditMode && g.EditingControl.Text == "ONG GO DO") || o("ONG_DN50") == "ONG GO DO", "o = " + o("ONG_DN50") + ", dang go = " + g.IsCurrentCellInEditMode);
    if (!g.IsCurrentCellInEditMode) { g.CurrentCell = g.Rows[dong("ONG_DN50")].Cells[0]; g.BeginEdit(true); } if (g.EditingControl != null) g.EditingControl.Text = "ONG GO DO 2";
    nut("Lưu").PerformClick(); K("dang go do o ma bam Luu: chu vua go duoc luu", Ten("ONG_DN50") == "ONG GO DO 2" && TKPCCC.GiaoDien.Loi == "", Ten("ONG_DN50") + " " + TKPCCC.GiaoDien.Loi);
    // ---- chon day trang Bao chay
    File.WriteAllText(f, "{}"); TKPCCC.CaiDat.LuuLopDay(new[] { D("DAY A", "DAY_BC"), D("DAY TH", "DAY_BC_10"), D("DAY CH", "DAY_NGUON_15_FR") }); TKPCCC.GiaoDien.SoLuu = 0;
    TKPCCC.TrangDay tr = new TKPCCC.TrangDay { Dock = DockStyle.Fill }; tr2.Controls.Add(tr); sang(); K("mo trang Bao chay: khong tu luu", TKPCCC.GiaoDien.SoLuu == 0, "luu " + TKPCCC.GiaoDien.SoLuu + " lan");
    Func<string, ComboBox> cb = k => tr.Chon.First(x => x.Key == k).Value; K("o chon theo bang", (string)cb("zm").SelectedItem == "DAY A" && (string)cb("chuong").SelectedItem == "DAY CH", cb("zm").SelectedItem + ", " + cb("chuong").SelectedItem);
    string lan = ""; foreach (KeyValuePair<string, ComboBox> kv in tr.Chon) foreach (int tin in new[] { 0x020A, 0x020E }) foreach (int nac in new[] { -120, 120 }) { object truoc = kv.Value.SelectedItem; SendMessage(kv.Value.Handle, tin, (IntPtr)(nac << 16), IntPtr.Zero); if (!Equals(kv.Value.SelectedItem, truoc)) lan += " " + kv.Key + (tin == 0x020A ? " doc: " : " ngang: ") + truoc + " > " + kv.Value.SelectedItem; }
    K("lan chuot doc, ngang tren 9 o chon day: khong doi, khong luu", tr.Chon.Count == 9 && lan == "" && TKPCCC.GiaoDien.SoLuu == 0, "luu " + TKPCCC.GiaoDien.SoLuu + " lan" + lan);
    ComboBox dai = (ComboBox)Activator.CreateInstance(cb("zm").GetType(), true); dai.DropDownStyle = ComboBoxStyle.DropDownList; for (int i = 0; i < 40; i++) dai.Items.Add("DAY " + i); tr.Controls.Add(dai); dai.SelectedIndex = 0; dai.DroppedDown = true;
    SendMessage(dai.Handle, 0x020A, (IntPtr)(-120 << 16), IntPtr.Zero); int dongDau = (int)SendMessage(dai.Handle, 0x015B, IntPtr.Zero, IntPtr.Zero); K("danh sach 40 layer dang mo: lan chuot van cuon danh sach", dai.DroppedDown && dongDau > 0 && dai.SelectedIndex == 0, "dong dau " + dongDau); dai.Dispose();
    ve(); Doi("DAY_BC", "DAY B"); sang(); ve(); Doi("DAY_BC", "DAY C"); sang(); K("doi ten hai lan, giua co mo trang: di day theo ten moi", TKPCCC.CaiDat.DayVaiTro("zm") == "DAY C" && (string)cb("zm").SelectedItem == "DAY C", TKPCCC.CaiDat.DayVaiTro("zm") + ", o chon " + cb("zm").SelectedItem);
    TKPCCC.GiaoDien.SoLuu = 0; cb("zm").SelectedItem = "DAY TH"; K("nguoi dung chon: luu dung mot lan", TKPCCC.GiaoDien.SoLuu == 1 && TKPCCC.CaiDat.Doc("day_zm", "") == "DAY TH", TKPCCC.GiaoDien.SoLuu + " lan, " + TKPCCC.CaiDat.Doc("day_zm", ""));
    Doi("DAY_BC_10", "DAY TH2"); K("day nguoi dung chon, doi ten layer: theo ten moi", TKPCCC.CaiDat.DayVaiTro("zm") == "DAY TH2", TKPCCC.CaiDat.DayVaiTro("zm"));
    ve(); using (new FileStream(f, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { sang(); } ve(); sang(); K("tep bi khoa luc mo trang: lua chon con nguyen", TKPCCC.CaiDat.DayVaiTro("zm") == "DAY TH2" && (string)cb("zm").SelectedItem == "DAY TH2", TKPCCC.CaiDat.DayVaiTro("zm"));
    // ---- luoi va day cung luc: moi vai tro theo dong cua no
    Func<string, string> day = k => TKPCCC.CaiDat.DayVaiTro(k); Action<string, string> chon = (k, l) => TKPCCC.CaiDat.Luu("day_" + k, l); Func<string, int> hang = t => g.Rows.Cast<DataGridViewRow>().First(r => (string)r.Cells[0].Value == t).Index;
    Action<string[][]> dat = b => { File.WriteAllText(f, "{}"); TKPCCC.CaiDat.LuuLopDay(b); sang(); ve(); }; Action<string, string> ten = (a, b) => g.Rows[hang(a)].Cells[0].Value = b; Action luu = delegate { nut("Lưu").PerformClick(); }; Func<string> zc = delegate { return day("zm") + ", " + day("cm") + " " + TKPCCC.GiaoDien.Loi; };
    if (g.IsCurrentCellInEditMode) g.EndEdit(); dat(new[] { D("DAY ZM", "DAY_BC"), D("DAY CM", "DAY_BC") }); K("luoi nap bang vua dat", g.Rows.Count == 2, g.Rows.Count + " dong");
    chon("zm", "DAY ZM"); chon("cm", "DAY CM"); ten("DAY ZM", "BC ZM"); ten("DAY CM", "BC CM"); luu(); K("doi ten hai dong cung ma mot luot: day nao theo dong nay", zc() == "BC ZM, BC CM ", zc());
    ten("BC ZM", "BC ZM 2"); luu(); K("doi ten tiep ngay sau khi Luu", zc() == "BC ZM 2, BC CM ", zc());
    ten("BC ZM 2", "TAM"); ten("BC CM", "BC ZM 2"); ten("TAM", "BC CM"); luu(); K("hoan doi ten hai dong", zc() == "BC CM, BC ZM 2 ", zc());
    dat(new[] { D("FA TIN HIEU", "DAY_NGUON_15_FR"), D("FA NGUON", "DAY_BC") }); chon("zm", "FA TIN HIEU"); chon("cm", "FA NGUON"); g.Rows[0].Cells[5].Value = "DAY_BC"; g.Rows[1].Cells[5].Value = "DAY_NGUON_15_FR"; luu(); K("sua cot Ma, giu ten: day giu layer da chon", zc() == "FA TIN HIEU, FA NGUON ", zc());
    dat(new[] { D("DAY A", "DAY_BC"), D("DAY B", "DAY_BC"), D("DAY E", "DAY_BC") }); chon("zm", "DAY B"); chon("cm", "DAY E"); g.CurrentCell = g.Rows[0].Cells[0]; nut("Xoá dòng").PerformClick(); ten("DAY B", "DAY B2"); ten("DAY E", "DAY E2"); g.Rows.Add("DAY C", "1", "Continuous", "BC", "", "DAY_BC"); luu();
    K("xoa mot dong, doi ten hai dong, them mot dong cung ma", g.Rows.Count == 3 && zc() == "DAY B2, DAY E2 ", g.Rows.Count + " dong, " + zc());
    ten("DAY B2", "DAY G"); g.Rows[hang("DAY G")].Cells[5].Value = "DAY_BC_10"; luu(); K("doi ca ten lan ma, con dong khac cung ma cu: day sang dong do", TKPCCC.CaiDat.MaLop(day("zm")) == "DAY_BC" && day("cm") == "DAY E2", zc());
    g.CurrentCell = g.Rows[hang("DAY E2")].Cells[0]; nut("Xoá dòng").PerformClick(); luu(); K("xoa dong cua day, con dong khac cung ma: day sang dong do", zc() == "DAY C, DAY C ", zc());
    nut("Mặc định").PerformClick(); luu(); K("Mac dinh roi Luu: day ve ten mac dinh cung ma", zc() == "PCCC_DAY_BC, PCCC_DAY_BC ", zc());
    Action<int, string, string> de = (i, t, m) => { g.Rows[i].Cells[0].Value = t; g.Rows[i].Cells[5].Value = m; };
    dat(new[] { D("PCCC_DAY_BC", "DAY_BC"), D("PCCC_DAY_NGUON_15_FR", "DAY_NGUON_15_FR") }); chon("zm", "PCCC_DAY_BC"); chon("cm", "PCCC_DAY_NGUON_15_FR"); de(0, "FA NGUON", "DAY_NGUON_15_FR"); de(1, "FA TIN HIEU", "DAY_BC"); luu(); K("go de ca ten lan ma hai dong: day theo dung ma", zc() == "FA TIN HIEU, FA NGUON ", zc());
    de(0, "FA TIN HIEU", "DAY_BC"); de(1, "FA NGUON", "DAY_NGUON_15_FR"); luu(); K("go lai hai dong cho doi thu tu: day giu nguyen", zc() == "FA TIN HIEU, FA NGUON ", zc());
    de(0, "FA LOOP", "DAY_BC_10"); luu(); K("doi loai cap, khong con ma cu: day theo dong do", zc() == "FA LOOP, FA NGUON ", zc());
    dat(new[] { D("PCCC_DAY_BC_10", "DAY_BC"), D("FA 10", "DAY_BC_10") }); chon("zm", "PCCC_DAY_BC_10"); chon("cm", "FA 10"); nut("Mặc định").PerformClick(); luu(); K("dong mang ten layer goc cua ma khac, bam Mac dinh: day theo ma", zc() == "PCCC_DAY_BC, PCCC_DAY_BC_10 ", zc());
    dat(new[] { D("FA C", "DAY_BC"), D("FA A", "DAY_BC"), D("FA B", "DAY_NGUON_15_FR") }); chon("zm", "FA A"); chon("cm", "FA C"); de(1, "FA B", "DAY_NGUON_15_FR"); de(2, "FA A", "DAY_BC"); luu(); K("doi cho hai dong, dong khac cung ma dung truoc: day giu nguyen", zc() == "FA A, FA C ", zc());
    g.CurrentCell = g.Rows[hang("FA A")].Cells[0]; nut("Xoá dòng").PerformClick(); g.Rows.Add("FA D", "1", "Continuous", "BC", "", "DAY_BC"); luu(); K("xoa dong cua day roi them dong cung ma: day sang dong moi them", zc() == "FA D, FA C ", zc());
    dat(new[] { D("PCCC_DAY_BC", "DAY_BC"), D("FA NGUON", "DAY_NGUON_15_FR") }); chon("zm", "PCCC_DAY_BC"); chon("cm", "FA NGUON"); ten("PCCC_DAY_BC", "FA LOOP"); luu(); g.CurrentCell = g.Rows[hang("FA LOOP")].Cells[0]; nut("Xoá dòng").PerformClick(); luu(); K("doi ten roi xoa dong duy nhat cua ma: day ve layer goc", zc() == "PCCC_DAY_BC, FA NGUON ", zc());
    nut("Mặc định").PerformClick(); luu(); K("roi bam Mac dinh: day van o layer goc", zc() == "PCCC_DAY_BC, PCCC_DAY_NGUON_15_FR ", zc());
    Action<string> tep = s => { File.WriteAllText(f, s); sang(); ve(); }; Action<string, string> ma = (a, b) => g.Rows[hang(a)].Cells[5].Value = b; Action<string> xoa = t => { g.CurrentCell = g.Rows[hang(t)].Cells[0]; nut("Xoá dòng").PerformClick(); };
    tep("{}"); ten("PCCC_DAY_BC", "FA LOOP"); luu(); ma("FA LOOP", "DAY_BC_10"); luu(); K("may moi, chua co khoa day_: doi ten roi sua ma, day theo dong", zc() == "FA LOOP, FA LOOP ", zc());
    tep("{}"); ten("PCCC_DAY_BC", "FA LOOP"); ma("FA LOOP", "DAY_BC_10"); luu(); K("may moi: sua ca ten lan ma mot lan, day theo dong", zc() == "FA LOOP, FA LOOP ", zc());
    tep("{\"lop_day\":\"FA LOOP|1|Continuous|BC||DAY_BC\",\"day_zm\":\"PCCC_DAY_BC\"}"); ma("FA LOOP", "DAY_BC_10"); luu(); K("khoa con ten goc, bang da doi ten tu ban cu: day theo dong", zc() == "FA LOOP, FA LOOP ", zc());
    foreach (string m in new[] { "DAY_BC_10", "" })
    {
        dat(new[] { D("PCCC_DAY_BC", "DAY_BC"), D("FA ZM", "DAY_BC") }); chon("zm", "FA ZM"); xoa("FA ZM"); g.Rows.Add("FA ZM", "1", "Continuous", "BC", "", m); luu(); if (m == "") { ma("FA ZM", "DAY_BC"); luu(); }
        K("xoa dong roi them lai dung ten, " + (m == "" ? "dien ma sau" : "ma khac") + ": day giu layer", zc() == "FA ZM, PCCC_DAY_BC ", zc());
    }
    dat(new[] { D("FA LOOP", "DAY_BC"), D("FA ZM", "") }); chon("zm", "FA ZM"); chon("cm", "FA LOOP"); xoa("FA ZM"); luu(); K("xoa dong khong ghi ma: day ve layer mac dinh cua vai tro", zc() == "FA LOOP, FA LOOP ", zc());
    w.Dispose(); File.Delete(f); Console.WriteLine(sai == 0 ? "TAT CA DAT" : "CO " + sai + " LOI"); return sai;
  }
}
