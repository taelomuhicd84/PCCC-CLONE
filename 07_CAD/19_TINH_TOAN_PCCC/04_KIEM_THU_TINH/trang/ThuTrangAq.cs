// Trang 16 · Ắc quy báo cháy thật (TrangAcQuy) ngoài AutoCAD; khung thử, desktop ẩn, canh hộp thoại ở ThuTrangTl.cs. Số mong đợi: ví dụ tay mục 7 của 16_AC_QUY_BAO_CHAY.md.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using TKPCCC;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.AcQuy;
public static partial class ThuTrangTl
{
    static TrangAcQuy aq;
    static T Fa<T>(string ten) { return (T)typeof(TrangAcQuy).GetField(ten, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(aq); }
    static Button NutAq(Control c, string chu)
    {
        foreach (Control k in c.Controls) { Button b = k as Button; if (b != null && b.Text == chu) return b; b = NutAq(k, chu); if (b != null) return b; }
        return null;
    }
    static bool Cam(DataGridViewCell c) { return c.Style.BackColor == Color.FromArgb(255, 204, 153); }
    /// Như lệnh PCCC_TT_ACQUY: đếm theo mã, dòng điện lấy số đã nhớ.
    static void QuetAq(string banVe, string slNhiet)
    {
        List<TbAcQuy> ds = new List<TbAcQuy>();
        foreach (string[] m in new string[][] { new string[] { "BC_NHIET", "Đầu báo nhiệt", slNhiet }, new string[] { "BC_KHOI", "Đầu báo khói", "24" }, new string[] { "BC_COI_DEN", "Còi đèn", "28" }, new string[] { "BC_NUTAN", "Nút ấn", "3" }, new string[] { "BC_CHI_THI", "Đèn báo", "11" } })
        {
            TbAcQuy t = new TbAcQuy(); t.Ma = m[0]; t.Ten = m[1]; t.Sl = m[2]; ds.Add(t);
            t.Iq = CaiDat.Doc(PhienAcQuy.KHOA_IQ + t.Ma, ""); t.Ia = CaiDat.Doc(PhienAcQuy.KHOA_IA + t.Ma, "");
        }
        PhienAcQuy.DatQuet(banVe, ds, 1); aq.MoLai(); Bom();
    }
    static void GoTs(DataGridView gT, string ma, string v)
    {
        for (int i = 0; i < gT.Rows.Count; i++) { ThamSo t = gT.Rows[i].Tag as ThamSo; if (t != null && t.Ma == ma) { Go(gT, i, 2, v); Roi(gT, i); Bom(); return; } }
        Kt("co dong tham so " + ma, false, "khong thay");
    }
    static void ChayAq()
    {
        Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Name = "aq.dwg";
        Form f = new Form(); f.Size = new Size(1200, 760); aq = new TrangAcQuy(); f.Controls.Add(aq); f.Show(); Bom();
        DataGridView g = Fa<DataGridView>("g"), gT = (DataGridView)typeof(LuoiThamSo).GetField("g", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Fa<LuoiThamSo>("luoi"));
        TextBox tt = Fa<TextBox>("tomTat"); string h;

        // ----- 1. vừa quét: ô thiếu nền cam, tóm tắt kể đủ, chưa cho vẽ bảng -----
        QuetAq("aq.dwg", "59");
        Kt("AQ vua quet: o Iq, Ia cam, o so luong khong mau", Cam(g.Rows[0].Cells[4]) && Cam(g.Rows[4].Cells[5]) && g.Rows[0].Cells[2].Style.BackColor.IsEmpty, O(g, 0, 4) + O(g, 0, 2));
        Kt("  tom tat ke dong tu va thiet bi con thieu", tt.Text.StartsWith("Chưa tính được") && tt.Text.Contains("AQ_IQ_TU") && tt.Text.Contains("Đèn báo: dòng báo cháy Ia thiếu"), tt.Text);
        int n = GiaoDienLenh(); NutAq(aq, "Vẽ bảng").PerformClick(); Bom(); h = Hop(); Kt("  Ve bang bi chan", h.Contains("Chưa đủ số liệu") && GiaoDienLenh() == n, h);

        // ----- 2. nhập đủ: kết quả ra ngay sau ô cuối -----
        string[][] dong = { new string[] { "35", "40" }, new string[] { "59", "40" }, new string[] { "0", "14,5" }, new string[] { "0", "30" }, new string[] { "0", "15" } };
        for (int i = 0; i < 5; i++) { Go(g, i, 4, dong[i][0]); Roi(g, i); Go(g, i, 5, dong[i][1]); Roi(g, i); Bom(); }
        GoTs(gT, "AQ_IQ_TU", "100"); GoTs(gT, "AQ_IA_TU", "100");
        Kt("AQ nhap du: chon >= 8,21 Ah, het o cam", tt.Text.Contains("chọn ắc quy ≥ 8,21 Ah") && !Cam(g.Rows[0].Cells[4]) && !Cam(g.Rows[4].Cells[5]), tt.Text);
        GoTs(gT, "AQ_C_CHON", "9"); Kt("  chon 9 Ah: DAT", tt.Text.StartsWith("ĐẠT"), tt.Text);
        GoTs(gT, "AQ_C_CHON", "8,2"); Kt("  chon 8,2 Ah: KHONG DAT", tt.Text.StartsWith("KHÔNG ĐẠT"), tt.Text);
        GoTs(gT, "AQ_C_CHON", "chin"); Kt("  chon 'chin': khong ra so", tt.Text.StartsWith("Chưa tính được") && !tt.Text.Contains("8,21"), tt.Text); GoTs(gT, "AQ_C_CHON", "9");
        NutAq(aq, "Vẽ bảng").PerformClick(); Bom(); h = Hop(); Kt("  Ve bang gui lenh", h == "khong hop thoai" && GiaoDienLenh() == n + 1, h);

        // ----- 3. sai đơn vị: ô đỏ có lý do, không tính bằng số cũ, không nhớ số sai -----
        Go(g, 0, 4, "0,035 mA"); Roi(g, 0); Bom();
        Kt("AQ Iq go '0,035 mA': do, noi don vi cua cot", O(g, 0, 4) == "'0,035 mA' DO" && g.Rows[0].Cells[4].ToolTipText.Contains("µA"), O(g, 0, 4) + g.Rows[0].Cells[4].ToolTipText);
        Kt("  khong ra so, so sai khong duoc nho", tt.Text.StartsWith("Chưa tính được") && !tt.Text.Contains("8,21") && CaiDat.Doc("aq_iq_BC_NHIET", "") == "35", tt.Text + CaiDat.Doc("aq_iq_BC_NHIET", ""));
        NutAq(aq, "Thuyết minh").PerformClick(); Bom(); h = Hop(); Kt("  Thuyet minh bi chan", h.Contains("Chưa đủ số liệu"), h);
        Go(g, 0, 4, "35 µA"); Roi(g, 0); Bom(); Kt("  go lai '35 µA': tinh lai, het do", tt.Text.Contains("8,21") && O(g, 0, 4).EndsWith("khong mau"), O(g, 0, 4) + tt.Text);

        // ----- 4. số lượng sửa tay qua lần quét lại -----
        Go(g, 0, 2, "65"); Roi(g, 0); Bom(); QuetAq("aq.dwg", "59");
        Kt("AQ sua tay 65, quet lai van dem 59: con 65, tu va ac quy con", O(g, 0, 2).StartsWith("'65'") && !tt.Text.Contains("Lưu ý") && tt.Text.StartsWith("ĐẠT"), O(g, 0, 2) + tt.Text);
        QuetAq("aq.dwg", "60"); Kt("  dem ra 60: lay 60, co luu y", O(g, 0, 2).StartsWith("'60'") && tt.Text.Contains("Lưu ý: Đầu báo nhiệt: số lượng sửa tay 65 thay bằng số đếm 60"), O(g, 0, 2) + tt.Text);
        Go(g, 0, 2, "59"); Roi(g, 0); Bom(); Kt("  sua luoi: het luu y, ve 8,21 Ah", !tt.Text.Contains("Lưu ý") && tt.Text.Contains("8,21"), tt.Text);

        // ----- 5. dòng thêm tay ở cuối lưới: IQ + 0,01 A, IA + 0,1 A ⇒ 1,25·(0,113481·24 + 2·4,181·0,5) = 8,63068 ⇒ 8,64 -----
        int c = g.NewRowIndex; Go(g, c, 1, "Bộ quay số"); Roi(g, c); Go(g, c, 2, "1"); Roi(g, c); Go(g, c, 4, "10000"); Roi(g, c); Go(g, c, 5, "100"); Roi(g, c); Bom();
        Kt("AQ them dong tay: chon >= 8,64 Ah", PhienAcQuy.Tb.Count == 6 && tt.Text.Contains("≥ 8,64 Ah"), PhienAcQuy.Tb.Count + tt.Text);

        // ----- 6. bản vẽ khác: báo ở đầu tóm tắt; không có thiết bị: cảnh báo -----
        Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Name = "khac.dwg"; aq.MoLai(); Bom();
        Kt("AQ sang ban ve khac: bao", tt.Text.StartsWith("SỐ LIỆU CỦA BẢN VẼ KHÁC"), tt.Text);
        PhienAcQuy.Tb.Clear(); aq.MoLai(); Bom(); Kt("AQ khong co thiet bi: canh bao", tt.Text.Contains("Thiết bị nối vào tủ"), tt.Text);
        f.Close();
    }
}
