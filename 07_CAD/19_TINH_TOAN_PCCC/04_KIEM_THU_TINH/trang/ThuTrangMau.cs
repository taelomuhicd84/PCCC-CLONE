// Cửa sổ "Mẫu block, layer" thật ngoài AutoCAD: đủ dòng, có ảnh, chữ nhìn được, nút gửi đúng câu trả lời của PCCC_MAUSODO, cất cửa sổ khi lệnh chờ chọn.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;
using TKPCCC;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;
public static partial class ThuTrangTl
{
    static void ChayMau()
    {
        CuaSoTinhToan.Mo("10"); Bom();
        Form cha = (Form)typeof(CuaSoTinhToan).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        NutAq(cha, "Mẫu block, layer…").PerformClick(); Bom();
        CuaSoMauSoDo cs = (CuaSoMauSoDo)typeof(CuaSoMauSoDo).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        Func<string, DataGridView> luoi = ten => (DataGridView)typeof(CuaSoMauSoDo).GetField(ten, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cs);
        DataGridView gK = luoi("gKhoi"), gL = luoi("gLop"); var doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument; List<string> gui = Autodesk.AutoCAD.ApplicationServices.Document.Gui;
        Kt("Mau: du dong, moi ky hieu co anh", gK.Rows.Count == KyHieuSd.Goc.Count && gL.Rows.Count == MauSd.Loai.Count && gK.Rows[0].Cells[1].Value is System.Drawing.Image, gK.Rows.Count + " " + gL.Rows.Count);
        foreach (bool nho in new bool[] { false, true })
        {
            if (nho) cs.Size = cs.MinimumSize;
            Bom(); HashSet<string> loi = new HashSet<string>(); Soi(cs, loi); Anh(cs, "mau_so_do" + (nho ? "_nho" : "")); Kt("Mau: nhin duoc" + (nho ? " (cua so nho nhat)" : ""), loi.Count == 0, string.Join(" | ", new List<string>(loi).ToArray()));
        }
        gK.CurrentCell = gK.Rows[1].Cells[0]; gL.CurrentCell = gL.Rows[2].Cells[0];
        NutAq(cs, "Thay block…").PerformClick(); Bom(); Kt("Mau: Thay block gui lenh, cat hai cua so", gui[gui.Count - 1] == "PCCC_MAUSODO Block " + gK.Rows[1].Tag && !cs.Visible && !cha.Visible, gui[gui.Count - 1] + cs.Visible + cha.Visible);
        gui[gui.Count - 1] = "PCCC_MAUSODO"; MauSd.Nguon[(string)gK.Rows[1].Tag] = "VAN CUA TOI"; LenhXong(delegate { }, "Đã thay."); Bom();
        Kt("Mau: lenh xong cua so hien lai, luoi cap nhat, giu dong dang chon", cs.Visible && cha.Visible && Convert.ToString(gK.Rows[1].Cells[2].Value) == "VAN CUA TOI" && gK.CurrentRow.Index == 1 && gL.CurrentRow.Index == 2, Convert.ToString(gK.Rows[1].Cells[2].Value) + cs.Visible + cha.Visible);
        NutAq(cs, "Trả loại nét về gốc").PerformClick(); Bom(); Kt("Mau: tra loai net ve goc", gui[gui.Count - 1] == "PCCC_MAUSODO Goc Layer " + gL.Rows[2].Tag && cs.Visible, gui[gui.Count - 1]);
        gui[gui.Count - 1] = "PCCC_MAUSODO"; doc.Xong(true); Bom();
        CuaSoMauSoDo.MoFile("mau.dwg"); Autodesk.AutoCAD.ApplicationServices.Application.Ranh(); Bom(); Kt("Mau: mo file mau", Autodesk.AutoCAD.ApplicationServices.DocumentCollection.DaMo.Contains("mau.dwg"), "");
        MauSd.Nguon.Clear(); string h = Hop(); Kt("Mau: khong hop thoai la", h == "khong hop thoai", h); cs.Close(); cha.Close(); Bom();
    }
}
