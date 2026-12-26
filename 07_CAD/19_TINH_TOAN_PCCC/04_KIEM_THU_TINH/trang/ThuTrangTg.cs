// Trang 15 · Thông gió tự nhiên thật (TrangThongGio) ngoài AutoCAD; khung thử, desktop ẩn, canh hộp thoại ở ThuTrangTl.cs. Số mong đợi: bảng đối chứng mục 3 của KE_HOACH_THONG_GIO.md. Đặt THU_ANH = thư mục thì ghi ảnh hai thẻ.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using TKPCCC;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThongGio;
public static partial class ThuTrangTl
{
    const int TG_GT = 2, TG_GHI = 4;
    static TrangThongGio tg;
    static ToTinhTg ToTg(int cach) { return ((ToTinhTg[])typeof(TrangThongGio).GetField("to", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(tg))[cach]; }
    static T Ftg<T>(string ten) { return (T)typeof(ToTinhTg).GetField(ten, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(ToTg(PhienThongGio.Cach)); }
    static DataGridView Gtg { get { return Ftg<DataGridView>("g"); } }
    /// Hàng có ô nhập mang mã ma, hoặc có số thứ tự ma ("13"), hoặc hàng kết luận ("KL"); không hiện ⇒ null.
    static DataGridViewRow Htg(string ma)
    {
        foreach (DataGridViewRow r in Gtg.Rows) { DongTg d = r.Tag as DongTg; if (d != null && (d.O != null && d.O.Ma == ma || d.Tt == ma || ma == "KL" && d.KetLuan)) return r; }
        return null;
    }
    static string Vtg(string ma) { DataGridViewRow r = Htg(ma); return r == null ? "(không có dòng " + ma + ")" : Convert.ToString(r.Cells[TG_GT].Value); }
    static string Ghi(string ma) { DataGridViewRow r = Htg(ma); return r == null ? "(không có dòng " + ma + ")" : Convert.ToString(r.Cells[TG_GHI].Value); }
    static void GoTg(string ma, string v)
    {
        DataGridViewRow r = Htg(ma); if (r == null) { Kt("TG co o " + ma, false, "khong thay"); return; }
        if (r.Cells[TG_GT] is DataGridViewComboBoxCell) r.Cells[TG_GT].Value = v; else { Go(Gtg, r.Index, TG_GT, v); Roi(Gtg, r.Index); }
        Bom();
    }
    static string BamTg(string nut) { NutAq(tg, nut).PerformClick(); Bom(); return Hop(); }

    /// Mọi chữ trong bảng nằm gọn trong ô: đo lại bằng phông đang vẽ, cả chiều cao lẫn từ dài nhất.
    static string CutTg()
    {
        DataGridView g = Gtg; string loi = "";
        foreach (DataGridViewRow r in g.Rows)
        {
            DongTg d = r.Tag as DongTg; if (d == null || d.Nhom) continue;
            foreach (DataGridViewCell c in r.Cells)
            {
                Font f = c.InheritedStyle.Font; int w = g.Columns[c.ColumnIndex].Width - 2 - c.InheritedStyle.Padding.Horizontal - (c is DataGridViewComboBoxCell ? 18 : 0); string s = Convert.ToString(c.Value); if (c.ColumnIndex == TG_GHI) s = ToTinhTg.Vua(s, w - 4);
                int h = c.ColumnIndex == TG_GHI ? TextRenderer.MeasureText(d.GhiChu, f, new Size(w, 0), TextFormatFlags.WordBreak).Height * (d.GhiChu.Length > 0 ? 1 : 0) + (d.Cau.Length > 0 ? TextRenderer.MeasureText(d.Cau, new Font(f, FontStyle.Bold), new Size(w, 0), TextFormatFlags.WordBreak).Height : 0) : TextRenderer.MeasureText(s, f, new Size(w, 0), TextFormatFlags.WordBreak).Height;
                if (h > r.Height) loi += " CAO " + s;
                foreach (string t in s.Split(' ', '\n')) if (TextRenderer.MeasureText(t, f, Size.Empty, TextFormatFlags.NoPadding).Width > w) loi += " RỘNG " + t;
            }
        }
        return loi;
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int m, IntPtr w, IntPtr l);

    /// Chữ quay dọc (kích thước) cùng một cột cách nhau từ 0,3 lần cao chữ, không đè nét sàn. Trả chỗ sai.
    static string DeHinh(double z1, double cao1, double h1, double h2, double cao2)
    {
        ApSuatKq a = new ApSuatKq(); a.Z1 = z1; a.H1 = h1; a.H2 = h2; a.H = h1 + h2; a.Z0 = z1 + h1; a.Z2 = a.Z0 + h2; a.Cao1 = cao1; a.Cao2 = cao2;
        KqTg k = new KqTg(); k.A = a; string loi = "";
        foreach (double so in new double[] { 24, 34, 42 })
        {
            List<ChuPhang> dung = HinhTg.Tao(k, so).Chu.FindAll(delegate(ChuPhang t) { return t.Goc > 1; });
            for (int i = 0; i < dung.Count; i++)
            {
                double duoi = dung[i].V - HinhPhang.RongChu(dung[i].Chu, dung[i].Cao) / 2; if (duoi < 0.2 * dung[i].Cao) loi += " | " + so + ": đè sàn " + dung[i].Chu;
                for (int j = 0; j < dung.Count; j++) if (j != i && dung[j].U == dung[i].U && dung[j].V <= dung[i].V && duoi - dung[j].V - HinhPhang.RongChu(dung[j].Chu, dung[j].Cao) / 2 < 0.3 * dung[i].Cao) loi += " | " + so + ": " + dung[j].Chu + dung[i].Chu;
            }
        }
        return loi;
    }

    static void ChayTg()
    {
        var doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument; List<string> gui = Autodesk.AutoCAD.ApplicationServices.Document.Gui; string h;
        doc.Name = "tg.dwg"; Lenh.LuuTenKhac = false; GiaoDien.DatChuDe("toi");
        CuaSoTinhToan.Mo("15"); Bom();
        Form cs = (Form)typeof(CuaSoTinhToan).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        tg = ((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cs))["15"] as TrangThongGio;
        Kt("TG mo duoc trang 15", tg != null, "trang khac"); if (tg == null) { cs.Close(); return; }
        TabControl the = (TabControl)typeof(TrangThongGio).GetField("the", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(tg); Label tin = (Label)typeof(TrangThongGio).GetField("tin", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(tg);
        Color vang = Color.FromArgb(255, 252, 204), doO = Color.FromArgb(255, 170, 170);

        // ----- 1. tờ tính đủ dòng, đúng số đối chứng -----
        string cot = ""; foreach (DataGridViewColumn c in Gtg.Columns) cot += c.HeaderText + "|"; string tt = ""; for (int i = 1; i <= 23; i++) if (Htg(i.ToString()) == null) tt += " " + i;
        Kt("TG nam cot nhu Excel, du dong 1 toi 23", cot == "TT|Thông số|Giá trị|Đơn vị|Ghi chú|" && tt == "" && ((DongTg)Gtg.Rows[0].Tag).Nhom, cot + " thieu" + tt);
        Kt("  so mau: z0 3,80, V1 5,41, Q2 5,46", Vtg("13").StartsWith("3,8") && Vtg("19").StartsWith("5,41") && Vtg("22").StartsWith("5,46"), Vtg("13") + " " + Vtg("19") + " " + Vtg("22"));
        Kt("  ten khu vuc o dong Cu the", Ftg<TextBox>("ten").Text == "Sảnh thông tầng", Ftg<TextBox>("ten").Text);
        Kt("  o nhap vang sua duoc, o tinh chi doc", Htg("TGA_H").Cells[TG_GT].Style.BackColor == vang && !Htg("TGA_H").Cells[TG_GT].ReadOnly && Htg("13").Cells[TG_GT].Style.BackColor.IsEmpty && Htg("13").Cells[TG_GT].ReadOnly, Htg("TGA_H").Cells[TG_GT].ReadOnly + " " + Htg("13").Cells[TG_GT].ReadOnly);
        Kt("  re chuot: cong thuc, thay so", Htg("10").Cells[TG_GHI].ToolTipText.Contains("H1"), Htg("10").Cells[TG_GHI].ToolTipText);

        // ----- 2. câu kiểm đổi theo số, tô đúng màu -----
        Image anh = Ftg<Image>("anh"); GoTg("TGA_Q", "30000");
        Kt("TG go 30.000 m3/h: dong 22 va ket luan KHONG DAT, chu do", Ghi("22").Contains("KHÔNG ĐẠT") && Vtg("KL") == "KHÔNG ĐẠT" && Htg("KL").Cells[TG_GT].Style.ForeColor == Color.FromArgb(196, 0, 0), Ghi("22") + " | " + Vtg("KL"));
        Kt("  hinh ve lai", Ftg<Image>("anh") != null && !ReferenceEquals(anh, Ftg<Image>("anh")), "van hinh cu");
        cs.Size = new Size(1280, 800); Bom(); Gtg.FirstDisplayedScrollingRowIndex = Gtg.Rows.Count - 1; Bom(); Anh(cs, "tg_khong_dat"); GoTg("TGA_Q", "3000"); Kt("  go lai 3.000: het", !Ghi("22").Contains("KHÔNG ĐẠT"), Ghi("22"));

        // ----- 3. ô sai -----
        foreach (string[] c in new string[][] { new string[] { "TGA_T0", "nóng" }, new string[] { "TGA_CUA2", "2x" }, new string[] { "TGA_H", "-3" } })
        {
            string cu = Vtg(c[0]); GoTg(c[0], c[1]); DataGridViewRow r = Htg(c[0]);
            Kt("TG o " + c[0] + " go '" + c[1] + "': do, giu chu, co ly do", r.Cells[TG_GT].Style.BackColor == doO && Vtg(c[0]) == c[1] && ((DongTg)r.Tag).Loi.Length > 0 && Ghi(c[0]).Contains(((DongTg)r.Tag).Loi), Vtg(c[0]) + " " + Ghi(c[0]));
            Kt("  so cu khong con: o tinh in gach, khong hinh, du dong", !Vtg("13").Contains("3,8") && !Vtg("22").Contains("5,46") && Ftg<Image>("anh") == null && Htg("KL") != null, Vtg("13") + " " + Vtg("22"));
            if (c[0] == "TGA_T0") { Gtg.FirstDisplayedScrollingRowIndex = 0; Bom(); Anh(cs, "tg_o_sai"); }
            int n = gui.Count; h = BamTg("Vẽ bảng"); Kt("  Ve bang bi chan", h.Contains("Còn ô đỏ") && gui.Count == n && cs.Visible, h); h = BamTg("Thuyết minh"); Kt("  Thuyet minh bi chan", h.Contains("Còn ô đỏ"), h);
            GoTg(c[0], cu); Kt("  go lai: het do, co hinh", Htg(c[0]).Cells[TG_GT].Style.BackColor == vang && Ftg<Image>("anh") != null && Vtg("13").StartsWith("3,8"), Vtg("13"));
        }
        GoTg("TGA_CUA2", "1.3x1.8"); Kt("TG chuoi cua go kieu khac: doc duoc, viet lai cho deu", Vtg("TGA_CUA2") == "1 × 1,3 × 1,8", Vtg("TGA_CUA2"));

        // ----- 4. hộp chọn: dòng con đổi theo, không nhảy chỗ -----
        string[] qc = PhienThongGio.Tim(PhienThongGio.AP_SUAT, "TGA_QCACH").LuaChon;
        Gtg.CurrentCell = Htg("TGA_QCACH").Cells[TG_GT]; Gtg.FirstDisplayedScrollingRowIndex = Htg("TGA_QCACH").Index - 12; Bom(); int dau = Gtg.FirstDisplayedScrollingRowIndex;
        GoTg("TGA_QCACH", qc[1]); Kt("TG Q cua phong: dong con doi theo", Htg("TGA_Q") == null && Htg("TGA_Y") != null && Htg("TGA_SPK") != null && Htg("TGA_B") == null, Vtg("TGA_Q") + Vtg("TGA_Y"));
        Kt("  luoi khong nhay, van dung o o vua chon", Gtg.FirstDisplayedScrollingRowIndex == dau && Gtg.CurrentRow == Htg("TGA_QCACH"), dau + " -> " + Gtg.FirstDisplayedScrollingRowIndex + ", hang " + Gtg.CurrentCellAddress.Y);
        GoTg("TGA_QCACH", qc[2]); Kt("TG Q cua hanh lang: hien o rong canh cua, con trong thi chua tinh", Htg("TGA_B") != null && Htg("TGA_Y") == null && Htg("TGA_B").Cells[TG_GT].Style.BackColor == doO && !Vtg("22").Contains("5,46"), Vtg("TGA_B") + Vtg("22"));
        GoTg("TGA_B", "0,9"); Kt("  go 0,9: tinh duoc", Vtg("18").Contains(",") && Ftg<Image>("anh") != null, Vtg("18")); Kt("  khong chu nao cut", CutTg() == "", CutTg());
        GoTg("TGA_QCACH", qc[0]); Kt("  ve Go so: 3.000 con", Vtg("TGA_Q") == "3.000" || Vtg("TGA_Q") == "3000", Vtg("TGA_Q"));

        // vừa đổi vật cháy vừa bước sang ô T1 đang mở: hộp gõ phải có số mới, rời ô không ghi đè số cũ
        cs.Activate(); Gtg.Focus(); string[] loai = PhienThongGio.Tim(PhienThongGio.AP_SUAT, "TGA_LOAI").LuaChon; Htg("TGA_LOAI").Cells[TG_GT].Value = loai[1]; Gtg.CurrentCell = Htg("TGA_T1").Cells[TG_GT]; Bom();
        Kt("TG doi vat chay: o T1 dang mo hien 450", Vtg("TGA_T1") == "450" && Gtg.EditingControl != null && Gtg.EditingControl.Text == "450", Vtg("TGA_T1") + " / " + (Gtg.EditingControl == null ? "khong mo" : Gtg.EditingControl.Text));
        Roi(Gtg, 0); Bom(); Kt("  roi o: van 450", Vtg("TGA_T1") == "450", Vtg("TGA_T1")); GoTg("TGA_LOAI", loai[0]); Kt("  tra lai: 300", Vtg("TGA_T1") == "300", Vtg("TGA_T1"));

        // ----- 4b. lăn chuột ở ô chọn; gõ lại đúng số mẫu; chữ kích thước -----
        foreach (string ma in new string[] { "TGA_THOAT", "TGA_LOAI", "TGA_THOAT" }) // lần ba: hộp dùng lại, gắn chồng thì cuộn gấp bội
        {
            Gtg.FirstDisplayedScrollingRowIndex = 0; Gtg.CurrentCell = Htg(ma).Cells[TG_GT]; Gtg.BeginEdit(true); Bom(); string cu = Vtg(ma); ComboBox hop = Gtg.EditingControl as ComboBox; int dau0 = Gtg.FirstDisplayedScrollingRowIndex;
            if (hop != null) hop.Text = cu; // luồng thử là MTA nên lưới không tự đặt được chữ vào hộp; AutoCAD (STA) thì đặt được
            if (hop != null) SendMessage(hop.Handle, 0x020A, new IntPtr(-120 << 16), IntPtr.Zero); Bom(); int cuon = Gtg.FirstDisplayedScrollingRowIndex - dau0;
            Kt("TG lan chuot o o " + ma + ": lua chon khong doi, bang cuon mot nac", hop != null && Vtg(ma) == cu && hop.Text == cu && cuon == SystemInformation.MouseWheelScrollLines, cu + " -> " + Vtg(ma) + ", hop " + (hop == null ? "null" : hop.Text) + ", cuon " + cuon + "/" + SystemInformation.MouseWheelScrollLines);
            GoTg(ma, cu);
        }
        ThamSo z1 = PhienThongGio.Tim(PhienThongGio.AP_SUAT, "TGA_Z1"); Gtg.CurrentCell = Htg("TGA_Z1").Cells[TG_GT]; Gtg.BeginEdit(true); Bom(); Roi(Gtg, 0); Bom();
        Kt("TG buoc qua o so mau ma khong go: van la so mau", z1.Nguon == NguonSo.MacDinh && Ghi("TGA_Z1").Contains("số mẫu"), z1.Nguon + Ghi("TGA_Z1"));
        Gtg.CurrentCell = Htg("TGA_Z1").Cells[TG_GT]; Gtg.BeginEdit(true); Bom(); Gtg.EditingControl.Text = ""; Bom(); GoTg("TGA_Z1", "0,5"); Kt("  go lai dung 0,5: da xac nhan, het chu so mau", z1.Nguon == NguonSo.Nhap && !Ghi("TGA_Z1").Contains("số mẫu"), z1.Nguon + Ghi("TGA_Z1"));
        h = DeHinh(1.5, 3, 0.71, 1.29, 3); Kt("TG hinh: H1, H2 ngan khong dinh chu", h == "", h); h = DeHinh(0.5, 1, 3.3, 1.1, 1.8); Kt("  chu z1 khong de net san", h == "", h);
        NfpaKq thap = new NfpaKq(); thap.H = 9; thap.Zs = 2; thap.Dk = 6.5; thap.HvNho = 0.5; thap.Cao1 = 5; KqTg kThap = new KqTg(); kThap.B = thap;
        NetPhang vao = HinhTg.Tao(kThap).Net.Find(delegate(NetPhang n) { return n.Lop == "PCCC_TT_TG_KHI"; }); Kt("  mui ten khi vao nam duoi lop khoi (cua cao hon zs)", vao != null && vao.Dinh[0][1] < thap.Zs, vao == null ? "" : vao.Dinh[0][1].ToString());

        // ----- 5. đổi thẻ rồi quay lại -----
        cs.Activate(); Gtg.Focus(); GoTg("TGA_H", "5"); Go(Gtg, Htg("TGA_S").Index, TG_GT, "80"); the.Focus(); the.SelectedIndex = 1; Bom();
        Kt("TG the NFPA 204: dat Cach, to rieng", PhienThongGio.Cach == PhienThongGio.NFPA && Htg("TGB_H") != null && Htg("28") != null && Ftg<Image>("anh") != null, PhienThongGio.Cach + " " + Vtg("TGB_H"));
        Kt("  so mau: Av can 26,8", Vtg("23").StartsWith("26,8"), Vtg("23")); GoTg("TGB_ZS", "4"); the.SelectedIndex = 0; Bom();
        Kt("  quay lai: 5 m va o dang go do 80 m2 con nguyen", Vtg("TGA_H") == "5" && Vtg("TGA_S") == "80", Vtg("TGA_H") + " " + Vtg("TGA_S"));
        the.SelectedIndex = 1; Bom(); Kt("  the kia cung con 4 m", Vtg("TGB_ZS") == "4", Vtg("TGB_ZS")); GoTg("TGB_ZS", "3");
        // ô Ws trống được: nền vàng, không đỏ; gõ thì thêm dòng kdh, xoá trống thì bớt
        int hang = Gtg.Rows.Count; string avGon = Vtg("23"); DataGridViewRow ws = Htg("TGB_WS");
        Kt("TG o Ws de trong: nen vang, van tinh", ws != null && Vtg("TGB_WS") == "" && ws.Cells[TG_GT].Style.BackColor == vang && avGon.StartsWith("26,8") && Ghi("TGB_WS").StartsWith("trống"), Vtg("TGB_WS") + avGon + Ghi("TGB_WS"));
        GoTg("TGB_WS", "15"); Kt("  go 15: them dong kdh, khoi 622,99", Gtg.Rows.Count == hang + 1 && Vtg("16") == "622,99" && Vtg("TGB_WS") == "15", Gtg.Rows.Count + " / " + hang + " " + Vtg("16"));
        foreach (bool nho in new bool[] { false, true }) { Size s0 = cs.Size; cs.Size = nho ? cs.MinimumSize : new Size(1280, 800); Bom(); Kt("  khong chu nao cut" + (nho ? ", cua so nho" : ""), CutTg() == "", CutTg()); Anh(cs, "tg_ws" + (nho ? "_nho" : "")); cs.Size = s0; Bom(); }
        GoTg("TGB_WS", "5"); Kt("  go 5: do, co ly do", Htg("TGB_WS").Cells[TG_GT].Style.BackColor == doO && Ghi("TGB_WS").Contains("√Af"), Ghi("TGB_WS"));
        GoTg("TGB_WS", ""); Kt("  xoa trong: het do, bot dong, so cu", Htg("TGB_WS").Cells[TG_GT].Style.BackColor == vang && Gtg.Rows.Count == hang && Vtg("23") == avGon, Gtg.Rows.Count + " / " + hang + " " + Vtg("23"));
        the.SelectedIndex = 0; Bom(); GoTg("TGA_H", "4,4"); GoTg("TGA_S", "76,3");

        // ----- 6. tên khu vực, chọn vùng, bản vẽ khác -----
        TextBox ten = Ftg<TextBox>("ten"); ten.Focus(); ten.Text = "Sảnh A"; Gtg.Focus(); Bom(); Kt("TG sua ten khu vuc", PhienThongGio.Tinh(0).Ten == "Sảnh A" && ten.Text == "Sảnh A", PhienThongGio.Tinh(0).Ten);
        h = BamTg("Chọn vùng"); Kt("TG Chon vung: gui lenh, cat cua so", gui[gui.Count - 1] == "PCCC_TT_THONGGIO" && !cs.Visible && h == "khong hop thoai", gui[gui.Count - 1] + h);
        PhienThongGio.DatVung("tg.dwg", "SẢNH TẦNG 1", 120.5); PhienThongGio.LuuY.Add("câu thử."); doc.Xong(false); Bom();
        Kt("  xong: hien lai, ten va dien tich moi, co luu y", cs.Visible && ten.Text == "SẢNH TẦNG 1" && Vtg("TGA_S") == "120,5" && tin.Visible && tin.Text.Contains("câu thử."), ten.Text + Vtg("TGA_S") + tin.Text);
        GoTg("TGA_S", "76,3"); Kt("  sua o: het luu y", !tin.Visible, tin.Text);
        h = BamTg("Vẽ bảng"); Kt("TG Ve bang: gui lenh", gui[gui.Count - 1] == "PCCC_TT_THONGGIO_BANG" && h == "khong hop thoai", gui[gui.Count - 1] + h); doc.Xong(true); Bom(); Kt("  Esc: hien lai", cs.Visible, "an");
        doc.Name = "khac.dwg"; int m = gui.Count; h = BamTg("Vẽ bảng"); Kt("TG ban ve khac: bao, chan ve", h.Contains("bản vẽ khác") && gui.Count == m && tin.Text.Contains("BẢN VẼ KHÁC (tg.dwg)"), h + tin.Text); doc.Name = "tg.dwg"; tg.MoLai(); Bom(); Kt("  ve lai ban ve cu: het bao", !tin.Visible, tin.Text);
        var ds = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager; ds.MdiActiveDocument = null; h = BamTg("Chọn vùng"); ds.MdiActiveDocument = doc; Kt("TG khong co ban ve: bao, cua so khong bien mat", h.Contains("Chưa mở bản vẽ") && cs.Visible, h);

        // ----- 7. nhìn: mọi kiểu nền vẫn là giấy trắng chữ đen, hai cỡ cửa sổ, không chữ cụt -----
        foreach (string mau in new string[] { "sang", "claude", "toi" })
        {
            GiaoDien.DatChuDe(mau); Bom(); Color nen = Htg("13").Cells[1].InheritedStyle.BackColor, chu = Htg("13").Cells[1].InheritedStyle.ForeColor;
            SoiTrang(cs, tg, "tg_" + mau);
            Kt("TG doi kieu " + mau + " khi dang mo: giay trang, chu den", nen.R == 255 && nen.G == 255 && nen.B >= 250 && chu.ToArgb() == Color.Black.ToArgb() && Gtg.GridColor.ToArgb() == Color.Black.ToArgb(), nen + " " + chu + " " + Gtg.GridColor);
        }
        foreach (bool nho in new bool[] { false, true })
        {
            cs.Size = nho ? cs.MinimumSize : new Size(1280, 800); Bom(); string d = nho ? "_nho" : "";
            for (int c = 0; c < 2; c++) { the.SelectedIndex = c; Bom(); Gtg.ClearSelection(); Gtg.FirstDisplayedScrollingRowIndex = 0; Bom(); string cut = CutTg(); Kt("TG the " + c + d + ": khong chu nao cut", cut == "", cut);
                if (nho) continue;
                string cao = ""; foreach (DataGridViewRow r in Gtg.Rows) if (r.Height > 2 * TextRenderer.MeasureText("Ấg", Gtg.Columns[TG_GT].InheritedStyle.Font).Height + 5 && !Convert.ToString(r.Cells[TG_GHI].Value).Contains("KHÔNG ĐẠT")) cao += " | " + r.Height + " " + r.Cells[1].Value;
                Kt("  mo ra thay tu 22 hang (" + Gtg.DisplayedRowCount(false) + "), hang cao toi da hai dong chu", Gtg.DisplayedRowCount(false) >= 22 && cao == "", Gtg.DisplayedRowCount(false) + cao); }
            the.SelectedIndex = 0; Bom(); SoiTrang(cs, tg, "tg" + d);
            for (int c = 0; c < 2; c++) { the.SelectedIndex = c; Bom(); Gtg.FirstDisplayedScrollingRowIndex = Gtg.Rows.Count - 1; Bom(); Anh(cs, "tg" + d + "_" + c + "_cuoi"); Kt("  the " + c + ": " + (nho ? "hinh la hang cuoi, thay tron" : "hinh ben phai, rong tu 290 px"), nho ? Gtg.Rows[Gtg.Rows.Count - 1].Tag == null && Gtg.GetRowDisplayRectangle(Gtg.Rows.Count - 1, true).Height >= Ftg<Image>("anh").Height : Ftg<PictureBox>("hinh").Visible && Ftg<Image>("anh").Width >= 290, Ftg<Image>("anh").Size.ToString()); }
        }
        cs.Close(); Bom();

        // ----- 8. màn hình phóng 125 %, 150 %: giả lập bằng phông to lên (phông tính theo điểm nên máy thật cũng to lên đúng như vậy) -----
        string[] tenPhong = { "THUONG", "DAM", "TEN_TO" }; Font[] goc = new Font[3];
        for (int i = 0; i < 3; i++) goc[i] = (Font)typeof(ToTinhTg).GetField(tenPhong[i], BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        foreach (float tl in new float[] { 1.25f, 1.5f })
        {
            for (int i = 0; i < 3; i++) typeof(ToTinhTg).GetField(tenPhong[i], BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, new Font(goc[i].FontFamily, goc[i].Size * tl, goc[i].Style));
            CuaSoTinhToan.Mo("15"); Bom(); cs = (Form)typeof(CuaSoTinhToan).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            tg = (TrangThongGio)((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cs))["15"]; the = (TabControl)typeof(TrangThongGio).GetField("the", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(tg);
            for (int c = 0; c < 2; c++)
            {
                the.SelectedIndex = c; Bom(); string cut = CutTg(); HashSet<string> loi = new HashSet<string>(); Soi(cs, loi); TextBox o = Ftg<TextBox>("ten"); foreach (Control l in o.Parent.Controls) if (l is Label && l.Right > o.Left) cut += " Cụ thể đè tên";
                Kt("TG man hinh phong " + tl * 100 + " %, the " + c + ": khong chu nao cut", cut == "" && loi.Count == 0, cut + string.Join(" | ", new List<string>(loi).ToArray())); Anh(cs, "tg_phong" + tl * 100 + "_" + c);
            }
            cs.Close(); Bom();
        }
        for (int i = 0; i < 3; i++) typeof(ToTinhTg).GetField(tenPhong[i], BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, goc[i]);
    }
}
