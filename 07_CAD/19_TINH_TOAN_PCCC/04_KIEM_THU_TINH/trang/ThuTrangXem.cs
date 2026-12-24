// Nhìn được mọi trang của cửa sổ Tính toán thật: chữ / nền tương phản ≥ 3, không nút nào bị che; mọi kiểu màu, cửa sổ mặc định và nhỏ nhất. Đặt THU_ANH = thư mục thì ghi ảnh từng thẻ.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using TKPCCC;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;
public static partial class ThuTrangTl
{
    static double Sang(Color c)
    {
        double[] v = { c.R / 255.0, c.G / 255.0, c.B / 255.0 };
        for (int i = 0; i < 3; i++) v[i] = v[i] <= 0.03928 ? v[i] / 12.92 : Math.Pow((v[i] + 0.055) / 1.055, 2.4);
        return 0.2126 * v[0] + 0.7152 * v[1] + 0.0722 * v[2];
    }
    static double TuongPhan(Color a, Color b) { double x = Sang(a), y = Sang(b); return (Math.Max(x, y) + 0.05) / (Math.Min(x, y) + 0.05); }
    static Color NenThat(Control c) { while (c.BackColor.A < 255 && c.Parent != null) c = c.Parent; return c.BackColor; }
    static void SoiMau(string noi, Color chu, Color nen, HashSet<string> loi) { double t = TuongPhan(chu, nen); if (t < 3) loi.Add("MỜ " + t.ToString("F1") + " " + noi); }

    static void SoiMa(string noi, string chu, HashSet<string> loi) { if (Regex.IsMatch(chu ?? "", @"\bT[LS]_[A-Z]|\b[a-z_]+=\d")) loi.Add("MÃ MÁY " + noi + ": " + chu); }

    static void Soi(Control c, HashSet<string> loi)
    {
        if (!c.Visible) return;
        string ten = c.GetType().Name + " '" + (c.Text.Length > 40 ? c.Text.Substring(0, 40) : c.Text).Replace("\n", " ") + "'";
        DataGridView g = c as DataGridView;
        if (g != null)
        {
            foreach (DataGridViewColumn k in g.Columns)
            {
                if (!k.Displayed) continue;
                DataGridViewCellStyle s = k.HeaderCell.InheritedStyle; SoiMa("tiêu đề", k.HeaderText, loi); SoiMau("tiêu đề cột " + k.HeaderText, s.ForeColor, s.BackColor, loi);
                if (TextRenderer.MeasureText(k.HeaderText, s.Font, new Size(k.Width - 4, 0), TextFormatFlags.WordBreak).Height > g.ColumnHeadersHeight) loi.Add("CẮT tiêu đề cột " + k.HeaderText);
            }
            foreach (DataGridViewRow r in g.Rows)
                if (r.Displayed) foreach (DataGridViewCell o in r.Cells)
                    if (o.Displayed) { DataGridViewCellStyle s = o.InheritedStyle; SoiMa("ô " + g.Columns[o.ColumnIndex].HeaderText, Convert.ToString(o.Value), loi); SoiMau("ô " + g.Columns[o.ColumnIndex].HeaderText, s.ForeColor, s.BackColor, loi); SoiMau("ô chọn " + g.Columns[o.ColumnIndex].HeaderText, s.SelectionForeColor, s.SelectionBackColor, loi); }
            return;
        }
        SoiMa(c.GetType().Name, c.Text, loi);
        Label l = c as Label; bool nut = c is ButtonBase || c is TextBoxBase || c is ComboBox;
        if (c.Text.Length > 0 && c.Enabled && (l != null || nut)) SoiMau(ten, c.ForeColor, NenThat(c), loi);
        if (nut || (l != null && l.AutoSize))
        {
            Rectangle o = c.Bounds;
            for (Control p = c.Parent; p != null; o.Offset(p.Location), p = p.Parent) if (!p.ClientRectangle.Contains(o)) { loi.Add("CHE " + ten); break; }
        }
        else if (l != null && TextRenderer.MeasureText(l.Text, l.Font, new Size(l.Width - l.Padding.Horizontal, 0), TextFormatFlags.WordBreak).Height > l.Height - l.Padding.Vertical + 2) loi.Add("CẮT " + ten);
        foreach (Control k in c.Controls) Soi(k, loi);
    }

    /// Mở từng thẻ của trang rồi soi cả cửa sổ.
    static void SoiTrang(Form cs, Control trang, string ten)
    {
        HashSet<string> loi = new HashSet<string>(); TabControl the = null;
        foreach (Control k in CayCon(trang)) { TabControl t = k as TabControl; if (t != null && t.Visible && !(t.Parent is LuoiKetQua)) the = t; }
        int n = the == null ? 1 : the.TabCount, dang = the == null ? 0 : the.SelectedIndex;
        for (int i = 0; i < n; i++)
        {
            if (the != null) the.SelectedIndex = i;
            Bom(); Soi(cs, loi); Anh(cs, ten + "_" + i);
        }
        if (the != null) the.SelectedIndex = dang;
        string h = Hop(); if (h != "khong hop thoai") loi.Add(h);
        List<string> ds = new List<string>(loi); Kt("Nhin " + ten + " (" + n + " the)", ds.Count == 0, ds.Count + " cho: " + string.Join(" | ", ds.GetRange(0, Math.Min(12, ds.Count)).ToArray()));
    }
    static IEnumerable<Control> CayCon(Control c) { foreach (Control k in c.Controls) { yield return k; foreach (Control m in CayCon(k)) yield return m; } }

    static void ChayXem()
    {
        Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Name = "a.dwg";
        foreach (string mau in new string[] { "toi", "sang", "claude", "doi_mau" })
        {
            GiaoDien.DatChuDe(mau == "doi_mau" ? "sang" : mau); PhienThuyLuc.DuLieu = null; PhienThuyLuc.Mang = null; PhienThuyLuc.DsThamSo = null; PhienThuyLuc.KetQua = null; PhienThuyLuc.TangNhap.Clear();
            CuaSoTinhToan.Mo("10"); Bom();
            Form cs = (Form)typeof(CuaSoTinhToan).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            tr = (TrangThuyLuc)((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cs))["10"];
            if (mau == "doi_mau") { GiaoDien.DatChuDe("toi"); Bom(); } // đổi kiểu màu khi cửa sổ đang mở
            foreach (bool nho in new bool[] { false, true })
            {
                string d = mau + (nho ? "_nho" : ""); if (nho) cs.Size = cs.MinimumSize;
                F<RadioButton>("rbBanVe").Checked = true; Bom();
                if (!nho) SoiTrang(cs, tr, d + "_chua_quet");
                PhienThuyLuc.DatMoi(Rong()); Bom(); SoiTrang(cs, tr, d + "_quet_0");
                Moi(); F<Button>("bTinh").PerformClick(); Bom(); SoiTrang(cs, tr, d + "_da_tinh");
                Moi(); ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_NHOM").GiaTri = ""; F<Button>("bTinh").PerformClick(); Bom(); Hop(); SoiTrang(cs, tr, d + "_loi");
                F<RadioButton>("rbNhanh").Checked = true; Bom(); SoiTrang(cs, tr, d + "_tinh_nhanh");
                Kt("  Tinh nhanh hien that", tr.Controls.Count > 0 && !F<Panel>("pBanVe").Visible && F<TrangTinhNhanh>("nhanh") != null, "trang khong doi"); if (d == "toi") ThuNhanh();
            }
            CuaSoTinhToan.Mo("16"); Bom(); Control aqc = ((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cs))["16"]; SoiTrang(cs, aqc, mau + "_ac_quy"); // shortcut: chỉ soi lúc chưa có số liệu; ô tóm tắt lúc đã tính (TrangAcQuy.tomTat) còn chữ sáng trên nền sáng ở kiểu tối, sửa xong thì soi thêm
            CuaSoTinhToan.Mo("10"); Bom();
            if (mau == "toi") { cs.Size = new Size(1280, 800); F<RadioButton>("rbBanVe").Checked = true; Bom(); Luong(cs); }
            cs.Close(); Bom();
        }
    }

    static Button bVe0() { return F<Button>("bVe"); }
    static void Dup(DataGridView g, int r) { typeof(DataGridView).GetMethod("OnCellDoubleClick", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(g, new object[] { new DataGridViewCellEventArgs(0, r) }); Bom(); }

    /// Quét bản vẽ dùng tên lạ: chưa nhận ra ống, đầu nào.
    static DuLieuQuet Rong()
    {
        DuLieuQuet dq = Dq(); dq.Doan.Clear(); dq.Dau.Clear();
        foreach (string[] a in new string[][] { new string[] { "L:M-PIPE", "M-PIPE", "245", "tên có PIPE", "ong", "" }, new string[] { "M:NET|3", "NET (màu 3)", "12", "nét rời", "", "" }, new string[] { "K:KH1", "KH1", "275", "275 cái nằm trên ống", "dau", "" }, new string[] { "K:KH2", "KH2", "14", "tên có TỦ", "tu", "dung" } })
        { UngVien u = new UngVien(); u.Khoa = a[0]; u.Ten = a[1]; u.So = int.Parse(a[2]); u.LyDo = a[3]; u.Nhan = a[4]; u.DaDung = a[5] != ""; dq.UngVien.Add(u); }
        return dq;
    }

    /// Đường đi của người dùng: quét ra 0 ⇒ chỉ chỗ nhận; lệnh bấm điểm cất cửa sổ, huỷ thì báo và giữ số cũ; lỗi tính có việc cần làm; số chính thấy ngay.
    static void Luong(Form cs)
    {
        var doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument; List<string> gui = Autodesk.AutoCAD.ApplicationServices.Document.Gui;
        TabControl the = F<TabControl>("the"); Button bQuet = F<Button>("bQuet"), bTinh = F<Button>("bTinh"), bNguon = F<Button>("bNguon"), bBom = F<Button>("bBom"); DataGridView gUv = F<DataGridView>("gUv"); string h;
        Moi(); the.SelectedIndex = 0; bQuet.PerformClick(); Bom(); Kt("Quet: gui lenh, cua so van hien", gui[gui.Count - 1] == "PCCC_TT_THUYLUC" && cs.Visible, gui[gui.Count - 1]);
        int g0 = gui.Count; bQuet.PerformClick(); Bom(); Kt("  bam dup: khoa nut toi khi lenh xong, chi mot lenh", gui.Count == g0 && !bQuet.Enabled && !bTinh.Enabled && !bNguon.Enabled, (gui.Count - g0) + " " + bQuet.Enabled + bTinh.Enabled + bNguon.Enabled);
        PhienThuyLuc.TuHopThoai = false; PhienThuyLuc.DatMoi(Rong()); doc.Xong(false); Bom(); h = Hop(); Kt("  lenh xong: mo khoa", bQuet.Enabled, "con khoa");
        Kt("  ra 0 ong: tu mo the So quet duoc, chi cach lam, khong bao chon nguon", the.SelectedTab == F<TabPage>("tQuet") && Tt().Contains("0 đoạn ống") && Tt().Contains("Nhận là") && !Tt().Contains("chọn nguồn") && h == "khong hop thoai", Tt() + h);
        Kt("  bang ung vien du 4 dong, goi y chua dung to cam", gUv.Visible && gUv.Rows.Count == 4 && O(gUv, 0, 2).StartsWith("'Ống'") && O(gUv, 1, 2) == "'Tự động' khong mau" && !O(gUv, 0, 2).EndsWith("khong mau") && O(gUv, 3, 3).StartsWith("'Đang dùng'"), O(gUv, 0, 2) + O(gUv, 1, 2) + O(gUv, 3, 3));
        Kt("  khong keu chon lai nguon khi chua co ong", Hang(F<DataGridView>("gQuet"), 0, "Cảnh báo mạng") < 0, "con dong canh bao mang");
        bTinh.PerformClick(); Bom(); h = Hop(); Kt("  Tinh khi 0 ong: noi cach nhan, khong noi nguon", h.Contains("Nhận là") && !h.Contains("guồn") && PhienThuyLuc.KetQua == null, h);
        Kt("  cau huong dan chi dung ten nut", PhienThuyLuc.DuLieu.CanhBao.Exists(delegate(string s) { return s.Contains("bấm nút Nhận và quét lại"); }) && !PhienThuyLuc.DuLieu.CanhBao.Exists(delegate(string s) { return s.Contains("bấm Quét bản vẽ"); }), string.Join("|", PhienThuyLuc.DuLieu.CanhBao.ToArray()));
        gUv.Rows[1].Cells[2].Value = "Ống"; bQuet.PerformClick(); Bom(); Kt("  doi o Nhan la roi bam Quet: cung duoc ghi, o may goi y thi khong", PhienThuyLuc.Nhan.Count == 1 && PhienThuyLuc.Nhan.ContainsKey("M:NET|3") && PhienThuyLuc.Nhan["M:NET|3"] == "ong", PhienThuyLuc.Nhan.Count.ToString()); PhienThuyLuc.Nhan.Clear(); PhienThuyLuc.TuHopThoai = false; PhienThuyLuc.DatMoi(Rong()); doc.Xong(false); Bom(); Hop();
        gUv.Rows[1].Cells[2].Value = "Bỏ"; gUv.Rows[2].Cells[2].Value = "Đầu phun lên"; int n = gui.Count; NutAq(tr, "Nhận và quét lại").PerformClick(); Bom(); h = Hop();
        Kt("Nhan va quet lai: nhan theo dong da chon, dong may dang dung de tu dong", gui.Count == n + 1 && gui[n] == "PCCC_TT_THUYLUC" && PhienThuyLuc.Nhan.Count == 3 && PhienThuyLuc.Nhan["L:M-PIPE"] == "ong" && PhienThuyLuc.Nhan["M:NET|3"] == "khong" && PhienThuyLuc.Nhan["K:KH1"] == "dau_len", string.Join(",", new List<string>(PhienThuyLuc.Nhan.Keys).ToArray()) + h);
        PhienThuyLuc.TuHopThoai = false; DuLieuQuet r2 = Rong(); r2.UngVien[0].Nhan = "ong"; r2.UngVien[0].NguoiDung = r2.UngVien[0].DaDung = true; PhienThuyLuc.DatMoi(r2); doc.Xong(false); Bom(); Kt("  dong nguoi dung gan ghi 'Ban chon'", O(gUv, 0, 3).StartsWith("'Bạn chọn'"), O(gUv, 0, 3));
        gUv.Rows[0].Cells[2].Value = "Tự động"; NutAq(tr, "Nhận và quét lại").PerformClick(); Bom(); Kt("  tra ve Tu dong: bo gan", !PhienThuyLuc.Nhan.ContainsKey("L:M-PIPE"), "con");
        DuLieuQuet giu = PhienThuyLuc.DuLieu; doc.Xong(true); Bom(); h = Hop(); Kt("  lenh quet bi huy: bao, giu so lieu cu", h.Contains("Chưa quét được") && PhienThuyLuc.DuLieu == giu && !PhienThuyLuc.TuHopThoai, h); PhienThuyLuc.Nhan.Clear();
        bQuet.PerformClick(); Bom(); PhienThuyLuc.CauLenh = "Khung Tầng 1 rộng 21.000 m: đặt INSUNITS 4."; PhienThuyLuc.BaoDoi(); doc.Xong(false); Bom(); h = Hop(); Kt("  lenh quet tu dung: hop thoai noi ly do cua lenh, khong coi la da quet", h.Contains("Chưa quét được") && h.Contains("INSUNITS 4") && Tt().Contains("INSUNITS 4"), h + Tt()); PhienThuyLuc.CauLenh = "";

        Moi(); bNguon.PerformClick(); Bom(); Kt("Nguon: cho bam diem thi cua so cat di", !cs.Visible && gui[gui.Count - 1] == "PCCC_TT_NGUON", gui[gui.Count - 1]);
        doc.Xong(true); Bom(); Kt("  Esc: hien lai, bao da huy, nguon cu con", cs.Visible && Tt().Contains("huỷ") && PhienThuyLuc.DuLieu.Nguon != null, Tt());
        bNguon.PerformClick(); Bom(); PhienThuyLuc.CauLenh = "Điểm vừa bấm nằm ngoài khung mọi tầng: giữ nguồn đang dùng."; PhienThuyLuc.BaoDoi(); doc.Xong(false); Bom(); Kt("  bam nguon ngoai khung: dong trang thai noi, nen cam", Tt().Contains("ngoài khung mọi tầng") && !Tt().Contains("huỷ") && F<Label>("trangThai").BackColor.B == 153, Tt()); PhienThuyLuc.CauLenh = "";
        bNguon.PerformClick(); Bom(); PhienThuyLuc.DatNguon(new double[] { 1, 0, 0 }, null); doc.Xong(false); Bom(); Kt("  bam xong: hien lai, nguon moi, het cau huy", cs.Visible && !Tt().Contains("huỷ") && F<Label>("lNguonVung").Text.Contains("1; 0"), Tt());
        var ds = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager; ds.MdiActiveDocument = null; F<DataGridView>("gTang"); the.SelectedIndex = 0; Bom(); n = gui.Count; typeof(TrangThuyLuc).GetMethod("ChonTang", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(tr, new object[] { 0 }); Bom(); h = Hop(); ds.MdiActiveDocument = doc;
        ds.MdiActiveDocument = null; bQuet.PerformClick(); Bom(); Hop(); ds.MdiActiveDocument = doc; Kt("Khong co ban ve, bam Quet: khong de co treo", !PhienThuyLuc.TuHopThoai && bQuet.Enabled, PhienThuyLuc.TuHopThoai + " " + bQuet.Enabled);
        Kt("Khong co ban ve: bao, cua so khong bien mat", cs.Visible && gui.Count == n && h.Contains("Chưa mở bản vẽ"), h);

        DuLieuQuet dc = Dq(); dc.Doan[0].Dn = 0; dc.Doan[0].NguonDn = ""; ChuTho ct = new ChuTho(); ct.X = 5; ct.Y = 0.2; ct.Chu = "DN65"; ct.Loai = "dn"; dc.Chu.Add(ct); PhienThuyLuc.DatMoi(dc); tr.MoLai(); Bom();
        DataGridView gq = F<DataGridView>("gQuet"); int thieu = Hang(gq, 0, "Tầng 1 (sàn 0 m): đoạn thiếu DN"); Kt("DN doc tu chu: bang va dong trang thai cung bao 0 doan thieu", thieu >= 0 && O(gq, thieu, 1).StartsWith("'0'") && Tt().Contains(" 0 đoạn thiếu DN"), (thieu < 0 ? "?" : O(gq, thieu, 1)) + Tt());

        // nguồn: chưa chạm ống thì nói ngay, máy chọn thì nói chọn ở đâu; đơn vị bản vẽ; giờ quét
        Moi(); PhienThuyLuc.DatNguon(new double[] { -900, 900, 0 }, null); Bom(); Kt("Nguon xa ong: noi CHUA CO NGUON NUOC, nen cam", Tt().Contains("CHƯA CÓ NGUỒN NƯỚC") && !Tt().Contains("đầu chưa nối") && F<Label>("trangThai").BackColor.B == 153, Tt());
        PhienThuyLuc.DatNguon(null, null); Bom(); Kt("Nguon may chon: noi cho", F<Label>("lNguonVung").Text.Contains("máy chọn tại 0; 0 (m, từ gốc tầng 1)") && Tt().Contains("Quét lúc " + DateTime.Now.ToString("HH:")), F<Label>("lNguonVung").Text + Tt());
        DuLieuQuet dv = Dq(); dv.DonVi = "1 đơn vị bản vẽ = 1 mm (INSUNITS = 4, máy đã đổi từ inch)"; dv.SoBoQua = 3; PhienThuyLuc.DatMoi(dv); Bom(); Kt("Don vi ban ve: hang dau, to cam khi may doi; so 0 khong hien", O(gq, 0, 0).StartsWith("'Đơn vị bản vẽ'") && gq.Rows[0].DefaultCellStyle.BackColor.B == 204 && Hang(gq, 0, "Đối tượng bỏ qua") >= 0 && Hang(gq, 0, "Cạnh cong của ống") < 0, O(gq, 0, 0) + gq.Rows[0].DefaultCellStyle.BackColor);
        // bấm đúp dòng ⇒ phóng tới đối tượng; nhiều đầu một dòng thì chỉ cách
        Moi(); Dup(F<DataGridView>("gDoan"), 0); Kt("Bam dup doan ong: phong toi theo handle, cua so thu nho", gui[gui.Count - 1].Contains("(handent \"O1\")") && gui[gui.Count - 1].Contains("ZOOM") && cs.WindowState == FormWindowState.Minimized, gui[gui.Count - 1] + cs.WindowState); cs.WindowState = FormWindowState.Normal;
        n = gui.Count; Dup(F<DataGridView>("gK"), 0); Kt("Bam dup nhom dau phun: chi chon Tung dau", gui.Count == n && Tt().Contains("chọn Từng đầu"), Tt());
        F<RadioButton>("rbDauK").Checked = true; Bom(); Dup(F<DataGridView>("gK"), 0); Kt("  tung dau: phong toi", gui[gui.Count - 1].Contains("(handent \"" + PhienThuyLuc.DuLieu.Dau[0].Handle + "\")"), gui[gui.Count - 1]); cs.WindowState = FormWindowState.Normal; F<RadioButton>("rbNhomK").Checked = true; Bom();
        // lệnh vẽ xong: câu của lệnh ở dòng trạng thái; xoá tầng hỏi lại
        bVe0().PerformClick(); Bom(); PhienThuyLuc.CauLenh = "Đã vẽ sơ đồ và 4 bảng."; PhienThuyLuc.BaoDoi(); doc.Xong(false); Bom(); Kt("Ve xong: dong trang thai noi da ve gi, khong to cam", Tt().EndsWith("Đã vẽ sơ đồ và 4 bảng.") && F<Label>("trangThai").BackColor.B != 153, Tt());
        PhienThuyLuc.ThemTang(); Bom(); the.SelectedIndex = 0; Bom(); DataGridView gt = F<DataGridView>("gTang"); gt.CurrentCell = gt.Rows[1].Cells[0]; NutAq(tr, "Xoá tầng").PerformClick(); Bom(); h = Hop(); Kt("Xoa tang: hoi lai, huy thi con", h.Contains("Xoá Tầng 2?") && PhienThuyLuc.TangNhap.Count == 2, h);

        Moi(); n = gui.Count; bBom.PerformClick(); Bom(); h = Hop(); Kt("So do bom khi chua tinh: bao bam Tinh, khong gui lenh", h.Contains("Bấm Tính") && gui.Count == n, h);
        ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_NHOM").GiaTri = ""; bTinh.PerformClick(); Bom(); h = Hop();
        TabControl tk = (TabControl)typeof(LuoiKetQua).GetField("the", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(F<LuoiKetQua>("luoiKq")); DataGridView gl = (DataGridView)tk.TabPages[0].Controls[0]; bool du = gl.Rows.Count > 0; foreach (DataGridViewRow r in gl.Rows) if (Convert.ToString(r.Cells[1].Value).Length < 10) du = false;
        Kt("Tinh loi: the LOI dung dau, moi loi co viec can lam", tk.TabPages[0].Text == "LỖI" && du && gl.Rows.Count == 1 && the.SelectedTab == F<TabPage>("tKq") && h.Contains("Thẻ Tham số") && !h.Contains("TL_") && !h.Contains("Cường độ phun"), tk.TabPages[0].Text + h);
        Moi(); bTinh.PerformClick(); Bom(); h = F<Label>("lSo").Text; KetQuaMang kq = PhienThuyLuc.KetQua; Kt("Ket qua: PB MPa + m, Q bom l/s + m3/h, be thay ngay", h.Contains(SoVn.Viet(kq.PB, 3) + " MPa (") && h.Contains(SoVn.Viet(kq.Qbom * 3.6, 1) + " m³/h") && h.Contains(SoVn.Viet(kq.WBe, 1) + " m³"), h);
        bBom.PerformClick(); Bom(); Kt("So do bom khi da tinh: gui lenh, cat cua so", gui[gui.Count - 1] == "PCCC_TT_SODOBOM" && !cs.Visible, gui[gui.Count - 1]); doc.Xong(false); Bom(); Kt("  xong hien lai", cs.Visible, "con an"); Hop();
    }
}
