// Thử thẻ Gán block, Layer, Block mẫu của cửa sổ Bóc khối lượng khi tên layer, block của phiên vừa đổi. ThuKlTrang.Chay gọi, chạy bằng thu_kl_trang.ps1.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using TKPCCC.KhoiLuong;

public static class ThuKlGan
{
    static int loi;
    static void Kt(string ten, bool dat, string thay) { if (!dat) loi++; Console.WriteLine((dat ? "DAT  " : "LOI  ") + ten + (dat ? "" : "  << " + thay)); }
    static void Bom() { for (int i = 0; i < 4; i++) { Application.DoEvents(); Thread.Sleep(1); } }
    static T F<T>(object o, string ten) { return (T)o.GetType().GetField(ten, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(o); }
    static IEnumerable<Control> CayCon(Control c) { foreach (Control k in c.Controls) { yield return k; foreach (Control m in CayCon(k)) yield return m; } }
    static void Bam(Control cha, string chu) { ((Button)CayCon(cha).First(c => c is Button && c.Text == chu)).PerformClick(); Bom(); }
    static DataGridViewRow Hang(DataGridView g, string cot, string chu) { return g.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => Convert.ToString(r.Cells[cot].Value) == chu); }
    static string Ten(DataGridView g) { return string.Join(",", g.Rows.Cast<DataGridViewRow>().Select(r => Convert.ToString(r.Cells["ten"].Value))); }

    /// Trả số lỗi.
    public static int Chay()
    {
        PhienKl p = ThuKlTrang.PhienMau(); TKPCCC.Lenh.Phien = p; CuaSoKhoiLuong.Mo(null); Bom();
        Form cs = (Form)typeof(CuaSoKhoiLuong).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null); TabControl tab = F<TabControl>(cs, "tab"); TheKl[] the = F<TheKl[]>(cs, "trang");
        Action<int> mo = delegate(int i) { tab.SelectedIndex = i; Bom(); }; Func<string> cau = () => F<Label>(cs, "cau").Text;

        // Lenh thật đổi tên cả trong phiên (p.Lop, p.Block): lưới của bản vẽ phải đọc lại
        mo(3); DataGridView mau = F<DataGridView>(the[3], "g"), lop = F<DataGridView>(F<LuoiGan>(the[3], "luoi"), "g");
        LopLa l = p.Lop.First(x => x.Lop == "$.2.1DN100"); l.Lop = "ONG 100 MOI";
        DataGridViewRow r = Hang(mau, "ma", "ONG_DN100"); mau.CurrentCell = r.Cells["ten"]; mau.BeginEdit(true); mau.EditingControl.Text = "ONG 100 MOI"; mau.EndEdit(); Bom();
        Kt("đổi tên layer mẫu: lưới layer của bản vẽ theo tên mới", Hang(lop, "ten", "ONG 100 MOI") != null && Hang(lop, "ten", "$.2.1DN100") == null, Ten(lop));

        mo(1); LuoiGan lu = F<LuoiGan>(the[1], "luoi"); DataGridView g = F<DataGridView>(lu, "g"); mo(2);
        p.Block.First(b => b.Ten == "KHUNG_TEN_A1").Ten = "KHUNG MOI"; mo(1);
        Kt("đổi tên block mẫu rồi mở thẻ Gán block: theo tên mới", Hang(g, "ten", "KHUNG MOI") != null && Hang(g, "ten", "KHUNG_TEN_A1") == null, Ten(g));

        // gợi ý chắc nhưng mã không có trong danh mục: bỏ qua, các dòng sau vẫn nhận
        p.Block.First(b => b.Ten == "NUT_AN_1").GoiY.Ma = "KHONG_CO"; TKPCCC.Lenh.DaGan.Clear(); Bam(lu, "Nhận hết dòng chắc");
        Kt("nhận hết dòng chắc: chỉ mã có trong danh mục", string.Join(",", TKPCCC.Lenh.DaGan.ToArray()) == "DAU_NHIET=BC_NHIET", string.Join(",", TKPCCC.Lenh.DaGan.ToArray()));

        TKPCCC.Lenh.KL_DuLieu().BlockThay["BC_COI_DEN"] = "KHUNG MOI"; mo(2); mo(1); string goi = Convert.ToString(Hang(g, "ten", "KHUNG MOI").Cells["goi"].Value); TKPCCC.Lenh.KL_DuLieu().BlockThay.Remove("BC_COI_DEN");
        Kt("block trùng tên block thay mẫu mà chưa gán: nói vì khác hình", goi.Contains("BC_COI_DEN") && goi.Contains("khác hình"), goi);

        mo(2); Bam(the[2], "Thay hết trên bản vẽ"); string ma = ((string[])F<DataGridView>(the[2], "g").CurrentRow.Tag)[0]; Kt("thay hết: cửa sổ hiện câu báo của Lenh (số đã đổi, số bỏ qua)", cau().Contains("Đã thay ký hiệu " + ma + "."), cau());
        return loi;
    }
}
