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
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr GetActiveWindow(); // Form.ActiveForm hỏi cửa sổ đứng trước của cả máy: desktop ẩn luôn null
    static bool Do(DataGridViewCell c) { return c.Style.BackColor == Color.FromArgb(255, 170, 170); }
    static DataGridViewRow HangTs(DataGridView gT, string ma) { foreach (DataGridViewRow r in gT.Rows) { ThamSo t = r.Tag as ThamSo; if (t != null && t.Ma == ma) return r; } return null; }
    static void ChayAq()
    {
        Lenh.LuuTenKhac = false;
        Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Name = "aq.dwg";
        Form f = new Form(); f.Size = new Size(1200, 760); aq = new TrangAcQuy(); f.Controls.Add(aq); f.Show(); Bom();
        DataGridView g = Fa<DataGridView>("g"), gT = (DataGridView)typeof(LuoiThamSo).GetField("g", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Fa<LuoiThamSo>("luoi"));
        TextBox tt = Fa<TextBox>("tomTat"); string h;

        // ----- 1. vừa quét: ô thiếu nền cam, tóm tắt kể đủ, chưa cho vẽ bảng -----
        QuetAq("aq.dwg", "59");
        Kt("AQ vua quet: o Iq, Ia cam, o so luong khong mau", Cam(g.Rows[0].Cells[4]) && Cam(g.Rows[4].Cells[5]) && g.Rows[0].Cells[2].Style.BackColor.IsEmpty, O(g, 0, 4) + O(g, 0, 2));
        Kt("  tom tat ke dong tu va thiet bi con thieu", tt.Text.StartsWith("Chưa tính được") && tt.Text.Contains("AQ_IQ_TU") && tt.Text.Contains("Đèn báo: thiếu dòng tĩnh Iq, dòng báo cháy Ia."), tt.Text);
        int n = GiaoDienLenh(); NutAq(aq, "Vẽ bảng").PerformClick(); Bom(); h = Hop(); Kt("  Ve bang bi chan", h.Contains("Chưa đủ số liệu") && GiaoDienLenh() == n, h);

        string thieuTen = ""; foreach (DataGridViewRow r in gT.Rows) { ThamSo t = r.Tag as ThamSo; if (t != null && !r.Cells[0].ToolTipText.StartsWith(t.Ten)) thieuTen += " | " + t.Ten; }
        Kt("AQ re chuot vao ten tham so: chu giai mo dau bang ten day du (cot hep thi ten bi cat)", thieuTen == "", thieuTen);

        // ----- 2. nhập đủ: kết quả ra ngay sau ô cuối -----
        string[][] dong = { new string[] { "35", "40" }, new string[] { "59", "40" }, new string[] { "0", "14,5" }, new string[] { "0", "30" }, new string[] { "0", "15" } };
        for (int i = 0; i < 5; i++) { Go(g, i, 4, dong[i][0]); Roi(g, i); Go(g, i, 5, dong[i][1]); Roi(g, i); Bom(); }
        GoTs(gT, "AQ_IQ_TU", "100"); GoTs(gT, "AQ_IA_TU", "100");
        Kt("AQ nhap du: chon >= 8,21 Ah, het o cam", tt.Text.Contains("chọn ắc quy ≥ 8,21 Ah") && !Cam(g.Rows[0].Cells[4]) && !Cam(g.Rows[4].Cells[5]), tt.Text);
        GoTs(gT, "AQ_C_CHON", "9"); Kt("  chon 9 Ah: DAT", tt.Text.StartsWith("ĐẠT"), tt.Text);
        GoTs(gT, "AQ_C_CHON", "8,2"); Kt("  chon 8,2 Ah: KHONG DAT", tt.Text.StartsWith("KHÔNG ĐẠT"), tt.Text);
        foreach (string s in new string[] { "chin", "12V 7Ah", "7200" }) { GoTs(gT, "AQ_C_CHON", s); Kt("  chon '" + s + "': o do, khong ra so", Do(HangTs(gT, "AQ_C_CHON").Cells[2]) && tt.Text.StartsWith("Chưa tính được") && !tt.Text.Contains("8,21"), tt.Text); }
        GoTs(gT, "AQ_C_CHON", ""); Kt("  xoa trong o khong bat buoc: khong thanh 'thieu', ve canh bao chua chon", !Cam(HangTs(gT, "AQ_C_CHON").Cells[2]) && !HangTs(gT, "AQ_C_CHON").Cells[2].ToolTipText.Contains("THIẾU") && tt.Text.StartsWith("CẢNH BÁO"), O(gT, HangTs(gT, "AQ_C_CHON").Index, 2) + tt.Text);
        GoTs(gT, "AQ_IQ_TU", ""); Kt("  xoa trong dong tu: 'thieu', nen cam", Cam(HangTs(gT, "AQ_IQ_TU").Cells[2]) && tt.Text.Contains("AQ_IQ_TU"), tt.Text); GoTs(gT, "AQ_IQ_TU", "100"); GoTs(gT, "AQ_C_CHON", "9");
        NutAq(aq, "Vẽ bảng").PerformClick(); Bom(); h = Hop(); Kt("  Ve bang gui lenh", h == "khong hop thoai" && GiaoDienLenh() == n + 1, h);

        // ----- 3. sai đơn vị: ô đỏ có lý do, không tính bằng số cũ, không nhớ số sai -----
        Go(g, 0, 4, "0,035 mA"); Roi(g, 0); Bom();
        Kt("AQ Iq go '0,035 mA': do, noi don vi cua cot", O(g, 0, 4) == "'0,035 mA' DO" && g.Rows[0].Cells[4].ToolTipText.Contains("µA"), O(g, 0, 4) + g.Rows[0].Cells[4].ToolTipText);
        Kt("  khong ra so, so sai khong duoc nho", tt.Text.StartsWith("Chưa tính được") && !tt.Text.Contains("8,21") && CaiDat.Doc("aq_iq_BC_NHIET", "") == "35", tt.Text + CaiDat.Doc("aq_iq_BC_NHIET", ""));
        NutAq(aq, "Thuyết minh").PerformClick(); Bom(); h = Hop(); Kt("  Thuyet minh bi chan", h.Contains("Chưa đủ số liệu"), h);
        Go(g, 0, 4, "35 µA"); Roi(g, 0); Bom(); Kt("  go lai '35 µA': tinh lai, het do", tt.Text.Contains("8,21") && O(g, 0, 4).EndsWith("khong mau"), O(g, 0, 4) + tt.Text);

        Go(g, 0, 2, "24 + 35"); Roi(g, 0); Bom(); Kt("AQ so luong go phep cong: do, khong tinh theo 24", Do(g.Rows[0].Cells[2]) && tt.Text.StartsWith("Chưa tính được"), O(g, 0, 2) + tt.Text); Go(g, 0, 2, "59"); Roi(g, 0); Bom();
        Go(g, 0, 3, "99"); Roi(g, 0); Bom(); Kt("AQ so bao dong 99 > so luong 59: o do, noi vi sao", Do(g.Rows[0].Cells[3]) && g.Rows[0].Cells[3].ToolTipText == "lớn hơn số lượng", O(g, 0, 3) + g.Rows[0].Cells[3].ToolTipText);
        Go(g, 0, 3, "20"); Roi(g, 0); Bom(); Kt("AQ 20 / 59 dau nhiet bao dong: IA = 2,522365, chon >= 6,26 Ah", tt.Text.Contains("≥ 6,26 Ah") && tt.Text.Contains("Phụ tải toàn tải"), tt.Text); Go(g, 0, 3, ""); Roi(g, 0); Bom();
        Go(g, 4, 2, "0"); Roi(g, 4); Go(g, 4, 4, ""); Roi(g, 4); Bom(); Kt("AQ so luong 0: khong doi dong dien, van tinh", !Cam(g.Rows[4].Cells[4]) && !tt.Text.StartsWith("Chưa tính được"), O(g, 4, 4) + tt.Text); Go(g, 4, 4, "0"); Roi(g, 4); Go(g, 4, 2, "11"); Roi(g, 4); Bom();
        // lần bấm đầu bỏ qua: luồng thử là MTA nên WebBrowser của cửa sổ trợ giúp không dựng được, các lần sau vẫn ghi neo
        foreach (string[] m in new string[][] { new string[] { "1", null }, new string[] { "1", "r-aq-tb" }, new string[] { "3", "r-aq-tb-slbao" }, new string[] { "5", "r-aq-tb-ia" } })
        {
            typeof(DataGridView).GetMethod("OnColumnHeaderMouseClick", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(g, new object[] { new DataGridViewCellMouseEventArgs(int.Parse(m[0]), -1, 2, 2, new MouseEventArgs(MouseButtons.Left, 1, 2, 2, 0)) }); Bom();
            string neo = Convert.ToString(typeof(CuaSoTroGiup).GetField("neoCho", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null)); if (m[1] != null) Kt("AQ bam tieu de cot " + g.Columns[int.Parse(m[0])].HeaderText + ": tro giup dung muc", neo == m[1], neo);
        }
        ((Form)typeof(CuaSoTroGiup).GetField("khung", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null)).Close(); Bom();

        // ----- 4. số lượng sửa tay qua lần quét lại -----
        Go(g, 0, 2, "65"); Roi(g, 0); Bom(); QuetAq("aq.dwg", "59");
        Kt("AQ sua tay 65, quet lai van dem 59: con 65, tu va ac quy con", O(g, 0, 2).StartsWith("'65'") && !tt.Text.Contains("Lưu ý") && tt.Text.StartsWith("ĐẠT"), O(g, 0, 2) + tt.Text);
        QuetAq("aq.dwg", "60"); Kt("  dem ra 60: lay 60, co luu y", O(g, 0, 2).StartsWith("'60'") && tt.Text.Contains("Lưu ý: Đầu báo nhiệt: số lượng sửa tay 65 thay bằng số đếm 60"), O(g, 0, 2) + tt.Text);
        g.CurrentCell = g.Rows[1].Cells[1]; Bom(); g.CurrentCell = g.Rows[2].Cells[4]; Bom(); Roi(g, 0); Bom(); Kt("  chi bam qua cac o: luu y con", tt.Text.Contains("Lưu ý: Đầu báo nhiệt") && PhienAcQuy.LuuY.Count == 2, PhienAcQuy.LuuY.Count + tt.Text);
        Go(g, 0, 2, "59"); Roi(g, 0); Bom(); Kt("  sua luoi: het luu y, ve 8,21 Ah", !tt.Text.Contains("Lưu ý") && tt.Text.Contains("8,21"), tt.Text);

        // ----- 5. dòng thêm tay ở cuối lưới: IQ + 0,01 A, IA + 0,1 A ⇒ 1,25·(0,113481·24 + 2·4,181·0,5) = 8,63068 ⇒ 8,64 -----
        int c = g.NewRowIndex; Go(g, c, 1, "Bộ quay số"); Roi(g, c); Go(g, c, 2, "1"); Roi(g, c); Go(g, c, 4, "10000"); Roi(g, c); Go(g, c, 5, "100"); Roi(g, c); Bom();
        Kt("AQ them dong tay: chon >= 8,64 Ah", PhienAcQuy.Tb.Count == 6 && tt.Text.Contains("≥ 8,64 Ah"), PhienAcQuy.Tb.Count + tt.Text);
        Go(g, c, 1, ""); Roi(g, c); Go(g, c, 2, ""); Roi(g, c); Bom(); Kt("  xoa ten, so luong ma con dong dien: o so luong cam, khong tinh thieu im lang", Cam(g.Rows[c].Cells[2]) && tt.Text.StartsWith("Chưa tính được"), O(g, c, 2) + tt.Text);
        g.CurrentCell = g.Rows[c].Cells[0]; Bom(); NutAq(aq, "Xoá dòng").PerformClick(); Bom(); Kt("  nut Xoa dong: mat dung dong dang chon, ve 8,21 Ah", PhienAcQuy.Tb.Count == 5 && g.NewRowIndex == 5 && PhienAcQuy.Tb[4].Ma == "BC_CHI_THI" && tt.Text.Contains("8,21"), PhienAcQuy.Tb.Count + tt.Text);
        g.CurrentCell = g.Rows[g.NewRowIndex].Cells[0]; Bom(); NutAq(aq, "Xoá dòng").PerformClick(); Bom(); Kt("  Xoa dong o dong trong cuoi luoi: khong lam gi", PhienAcQuy.Tb.Count == 5, PhienAcQuy.Tb.Count.ToString());

        // ----- 6. bản vẽ khác: báo ở đầu tóm tắt; không có thiết bị: cảnh báo -----
        Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Name = "khac.dwg"; aq.MoLai(); Bom();
        Kt("AQ sang ban ve khac: bao", tt.Text.StartsWith("SỐ LIỆU CỦA BẢN VẼ KHÁC"), tt.Text);
        foreach (string s in new string[] { "Vẽ bảng", "Thuyết minh" }) { n = GiaoDienLenh(); NutAq(aq, s).PerformClick(); Bom(); h = Hop(); Kt("  " + s + " bi chan, noi vi sao", h.Contains("quét từ bản vẽ khác") && GiaoDienLenh() == n, h); }
        Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Name = "aq.dwg"; NutAq(aq, "Vẽ bảng").PerformClick(); Bom(); h = Hop(); Kt("  ve lai ban ve cu (khong quet lai): dung duoc ngay", h == "khong hop thoai" && GiaoDienLenh() == n + 1 && !tt.Text.Contains("BẢN VẼ KHÁC"), h + tt.Text);
        Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Name = "ten moi.dwg"; Lenh.LuuTenKhac = true; NutAq(aq, "Vẽ bảng").PerformClick(); Bom(); h = Hop(); Lenh.LuuTenKhac = false;
        Kt("AQ luu ten khac roi bam ngay: thuyet minh theo ten va thu muc moi", h == "khong hop thoai" && Fa<KqAcQuy>("kq").So.BanVe == "ten moi.dwg" && PhienAcQuy.ThuMucKq == "thu muc moi", h + Fa<KqAcQuy>("kq").So.BanVe + PhienAcQuy.ThuMucKq);
        PhienAcQuy.Tb.Clear(); aq.MoLai(); Bom(); Kt("AQ khong co thiet bi: canh bao", tt.Text.Contains("Thiết bị nối vào tủ"), tt.Text);
        f.Close(); ChayCuaSo();
    }

    /// Đặt THU_ANH = thư mục thì ghi ảnh cửa sổ để nhìn bằng mắt.
    static void Anh(Control c, string ten)
    {
        string d = Environment.GetEnvironmentVariable("THU_ANH");
        if (string.IsNullOrEmpty(d)) return;
        using (Bitmap b = new Bitmap(c.Width, c.Height)) { c.DrawToBitmap(b, new Rectangle(Point.Empty, c.Size)); b.Save(System.IO.Path.Combine(d, ten + ".png")); }
    }

    /// Cửa sổ Tính toán thật (CuaSoTinhToan): ô còn đang gõ khi sang AutoCAD, khi lệnh quét chạy xong, khi đổi hạng mục.
    static void ChayCuaSo()
    {
        Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Name = "cs.dwg";
        Form acad = new Form(); acad.Text = "AutoCAD"; acad.Show();
        CuaSoTinhToan.Mo("16"); Bom();
        Form cs = (Form)typeof(CuaSoTinhToan).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        aq = (TrangAcQuy)((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cs))["16"];
        DataGridView g = Fa<DataGridView>("g"), gT = (DataGridView)typeof(LuoiThamSo).GetField("g", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Fa<LuoiThamSo>("luoi")); TextBox tt = Fa<TextBox>("tomTat");
        QuetAq("cs.dwg", "59"); GoTs(gT, "AQ_IQ_TU", "100"); GoTs(gT, "AQ_IA_TU", "100"); Kt("CS cua so that mo trang 16, tinh duoc", tt.Text.Contains("8,21"), tt.Text);

        cs.Activate(); g.Focus(); Bom(); Go(g, 0, 2, "65"); Bom(); acad.Activate(); Bom();
        Kt("CS go 65 chua roi o ma sang AutoCAD: so da vao phien, AutoCAD van la cua so dang dung", PhienAcQuy.Tb[0].Sl == "65" && GetActiveWindow() == acad.Handle, PhienAcQuy.Tb[0].Sl + " " + (GetActiveWindow() == cs.Handle ? "Tinh toan" : "?"));
        cs.Activate(); Bom(); Kt("  quay lai: o do van go tiep duoc", g.IsCurrentCellInEditMode && g.CurrentCell.RowIndex == 0 && g.CurrentCell.ColumnIndex == 2 && g.EditingControl.Text == "65", g.IsCurrentCellInEditMode + " " + g.CurrentCell.RowIndex + "," + g.CurrentCell.ColumnIndex);
        cs.Activate(); gT.Focus(); Go(gT, HangTs(gT, "AQ_C_CHON").Index, 2, "9"); acad.Activate(); Bom(); Kt("  o tham so dang go cung vay", PhienAcQuy.Tim(PhienAcQuy.Ts, "AQ_C_CHON").GiaTri == "9" && !tt.Text.Contains("Dung lượng ắc quy"), PhienAcQuy.Tim(PhienAcQuy.Ts, "AQ_C_CHON").GiaTri + tt.Text);

        // gõ liền nhiều ô: tính lại sau mỗi ô mà con trỏ vẫn ở lưới, bảng kết quả vẫn ở thẻ đang xem
        cs.Activate(); TabControl the = (TabControl)typeof(LuoiKetQua).GetField("the", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Fa<LuoiKetQua>("luoiKq")); the.SelectedIndex = 2; g.Focus(); Bom();
        Go(g, 1, 2, "25"); g.CurrentCell = g.Rows[2].Cells[2]; Bom(); the = (TabControl)typeof(LuoiKetQua).GetField("the", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Fa<LuoiKetQua>("luoiKq"));
        Kt("CS go xong mot o, tinh lai: con tro o lai luoi, o ke mo san, the ket qua dang xem giu nguyen", PhienAcQuy.Tb[1].Sl == "25" && g.ContainsFocus && g.IsCurrentCellInEditMode && g.CurrentCell.RowIndex == 2 && the.SelectedIndex == 2, g.ContainsFocus + " " + g.IsCurrentCellInEditMode + " the " + the.SelectedIndex);
        Go(g, 1, 2, "24"); Roi(g, 1); Bom();

        // lệnh PCCC_TT_ACQUY gõ bên AutoCAD khi ô SL của trang còn mở: số vừa đếm không bị lưới cũ đè
        cs.Activate(); g.Focus(); g.CurrentCell = g.Rows[0].Cells[2]; g.BeginEdit(true); Bom(); acad.Activate(); Bom(); cs.Activate(); Bom();
        List<TbAcQuy> moi = new List<TbAcQuy>(); foreach (TbAcQuy t in PhienAcQuy.Tb) { TbAcQuy m = new TbAcQuy(); m.Ma = t.Ma; m.Ten = t.Ten; m.Sl = t.Ma == "BC_NHIET" ? "60" : t.Ma == "BC_KHOI" ? "30" : t.Sl; moi.Add(m); }
        PhienAcQuy.DatQuet("cs.dwg", moi, 1); CuaSoTinhToan.Mo("16"); Bom();
        Kt("CS quet xong khi o con mo: phien va luoi theo so vua dem, luu y con", PhienAcQuy.Tb[0].Sl == "60" && PhienAcQuy.Tb[1].Sl == "30" && O(g, 0, 2).StartsWith("'60'") && O(g, 1, 2).StartsWith("'30'") && tt.Text.Contains("Lưu ý: Đầu báo nhiệt: số lượng sửa tay 65"), PhienAcQuy.Tb[0].Sl + " " + PhienAcQuy.Tb[1].Sl + O(g, 0, 2) + tt.Text);
        g.Focus(); Go(g, 1, 2, "31"); Bom(); acad.Activate(); Bom(); CuaSoTinhToan.Mo("10"); Bom(); CuaSoTinhToan.Mo("16"); Bom(); Kt("CS sang hang muc khac roi quay lai: so dang go con", PhienAcQuy.Tb[1].Sl == "31" && O(g, 1, 2).StartsWith("'31'"), PhienAcQuy.Tb[1].Sl + O(g, 1, 2));

        the = (TabControl)typeof(LuoiKetQua).GetField("the", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Fa<LuoiKetQua>("luoiKq")); the.SelectedIndex = 2; Bom(); Anh(cs, "aq");
        cs.Size = cs.MinimumSize; Bom(); Anh(cs, "aq_nho"); Kt("CS cua so nho nhat: cot Thiet bi, cot Ten tham so con doc duoc", g.Columns[1].Width >= 120 && gT.Columns[0].Width >= 120, g.Columns[1].Width + " " + gT.Columns[0].Width);
        NutAq(aq, "Quét thiết bị").PerformClick(); Bom(); cs.Close(); Bom(); Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Xong(true); Bom(); string h = Hop();
        Kt("CS dong cua so khi Quet thiet bi con cho, roi lenh xong: khong hop loi", h == "khong hop thoai", h);
        acad.Close();
    }
}
