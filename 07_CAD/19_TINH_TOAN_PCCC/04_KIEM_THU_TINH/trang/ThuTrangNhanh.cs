// Chế độ TÍNH NHANH trong cửa sổ thật: đổi số thì kết quả cũ mất, mở lại còn số đã gõ, đọc được cột Đơn vị, số trong câu cảnh báo kiểu Việt Nam. Gọi từ ChayXem.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;
public static partial class ThuTrangTl
{
    static T Fn<T>(object o, string ten) { return (T)o.GetType().GetField(ten, BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).GetValue(o); }

    static void ThuNhanh()
    {
        TrangTinhNhanh n = F<TrangTinhNhanh>("nhanh");
        List<ThamSo> ds = Fn<List<ThamSo>>(n, "ds");
        foreach (string[] c in new string[][] { new string[] { "TS_NHOM", "1" }, new string[] { "TS_Z", "1,2" }, new string[] { "TS_Q1", "1" } })
        { ThamSo t = ThamSoTl.Tim(ds, c[0]); t.GiaTri = c[1]; t.Nguon = NguonSo.Nhap; }
        foreach (string l in new string[] { "gTrai", "gChinh" })
        {
            DataGridView g = Fn<DataGridView>(n, l);
            foreach (string dn in new string[] { "32", "50" }) { int i = g.Rows.Add(); g.Rows[i].Cells[1].Value = dn; g.Rows[i].Cells[2].Value = "3"; }
        }
        Action tinh = delegate { typeof(TrangTinhNhanh).GetMethod("Tinh", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(n, null); Bom(); };
        TextBox tt = Fn<TextBox>(n, "tomTat");
        Func<bool> co = delegate { return Fn<TsKetQua>(n, "kqCuoi") != null; };
        tinh();
        Kt("  Tinh nhanh: tinh duoc, nhac K mac dinh", co() && tt.Text.Contains("số mặc định 5,6 gpm"), tt.Text);
        Kt("  Tinh nhanh: canh bao so kieu Viet Nam", tt.Text.Contains(" MPa > 1 MPa") && !Regex.IsMatch(tt.Text, @"PB \d\.\d"), tt.Text);
        Fn<DataGridView>(n, "gTrai").Rows[0].Cells[1].Value = "40"; Bom();
        Kt("  Tinh nhanh: doi so thi bo ket qua cu", !co() && tt.Text.Contains("đã đổi") && Fn<TabControl>(Fn<LuoiKetQua>(n, "luoiKq"), "the").TabCount == 0, tt.Text);
        tinh(); ThamSoTl.Tim(ds, "TS_Z").GiaTri = "abc"; tinh();
        Kt("  Tinh nhanh: loi so lieu thi bo ket qua cu", !co(), tt.Text);
        ThamSoTl.Tim(ds, "TS_Z").GiaTri = "0,1";
        using (TrangTinhNhanh moi = new TrangTinhNhanh())
            Kt("  Tinh nhanh: mo lai con so da go", Convert.ToString(Fn<DataGridView>(moi, "gTrai").Rows[0].Cells[1].Value) == "40" && ThamSoTl.Tim(Fn<List<ThamSo>>(moi, "ds"), "TS_Z").GiaTri == "0,1", "mat so");
        DataGridView lt = Fn<DataGridView>(Fn<LuoiThamSo>(n, "luoi"), "g");
        Kt("  Tinh nhanh: thay du cot Don vi", lt.GetColumnDisplayRectangle(3, true).Width == lt.Columns[3].Width, "luoi rong " + lt.Width);
    }
}
