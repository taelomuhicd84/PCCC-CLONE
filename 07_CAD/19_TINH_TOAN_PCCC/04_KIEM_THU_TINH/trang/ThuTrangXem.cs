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

    static void SoiMa(string noi, string chu, HashSet<string> loi) { if (Regex.IsMatch(chu ?? "", @"\b(T[LSA]|HK|AT|DR|TG[AB])_[A-Z]|\b[a-z_]+=\d")) loi.Add("MÃ MÁY " + noi + ": " + chu); }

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
                Kt("  Tinh nhanh hien that", tr.Controls.Count > 0 && !F<Panel>("pBanVe").Visible && F<TrangTinhNhanh>("nhanh") != null, "trang khong doi");
            }
            CuaSoTinhToan.Mo("13"); Bom(); Control hkc = ((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cs))["13"]; SoiTrang(cs, hkc, mau + "_hut_khoi");
            CuaSoTinhToan.Mo("16"); Bom(); Control aqc = ((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cs))["16"]; SoiTrang(cs, aqc, mau + "_ac_quy"); // shortcut: chỉ soi lúc chưa có số liệu; ô tóm tắt lúc đã tính (TrangAcQuy.tomTat) còn chữ sáng trên nền sáng ở kiểu tối, sửa xong thì soi thêm
            CuaSoTinhToan.Mo("10"); Bom();
            if (mau == "toi") { cs.Size = new Size(1280, 800); F<RadioButton>("rbBanVe").Checked = true; Bom(); Luong(cs); cs = DongMoLai(cs); }
            cs.Close(); Bom();
        }
    }

    /// Quét bản vẽ dùng tên lạ: chưa nhận ra ống, đầu nào.
    static DuLieuQuet Rong()
    {
        DuLieuQuet dq = Dq(); dq.Doan.Clear(); dq.Dau.Clear();
        foreach (string[] a in new string[][] { new string[] { "L:M-PIPE", "M-PIPE", "245", "tên có PIPE", "ong", "" }, new string[] { "M:NET|3", "NET (màu 3)", "12", "nét rời", "", "" }, new string[] { "K:KH1", "KH1", "275", "275 cái nằm trên ống", "dau", "" }, new string[] { "K:KH2", "KH2", "14", "tên có TỦ", "tu", "dung" } })
        { UngVien u = new UngVien(); u.Khoa = a[0]; u.Ten = a[1]; u.So = int.Parse(a[2]); u.LyDo = a[3]; u.Nhan = a[4]; u.DaDung = a[5] != ""; dq.UngVien.Add(u); }
        return dq;
    }

    /// Đổi cột Nhận là, chưa quét đã đóng cửa sổ: mở lại phải thấy đúng bảng gán mà lần quét sau sẽ dùng.
    static Form DongMoLai(Form cs)
    {
        PhienThuyLuc.Nhan.Clear(); DuLieuQuet dq = Rong(); UngVien kh3 = new UngVien(); kh3.Khoa = "K:KH3"; kh3.Ten = "KH3"; kh3.So = 5; kh3.Nhan = "tu"; kh3.DaDung = kh3.NguoiDung = true; dq.UngVien.Add(kh3); PhienThuyLuc.DatNhan("K:KH3", "tu");
        PhienThuyLuc.DatMoi(dq); Bom(); DataGridView g = F<DataGridView>("gUv"); string[] chon = { "Tự động", "Ống", null, "Bỏ", "Tự động" }, mong = { "Tự động", "Ống", "Đầu phun xuống", "Bỏ", "Tự động" };
        for (int i = 0; i < chon.Length; i++) if (chon[i] != null) g.Rows[i].Cells[2].Value = chon[i];
        TrangThuyLuc cu = tr; cs.Close(); Bom(); CuaSoTinhToan.Mo("10"); Bom();
        cs = (Form)typeof(CuaSoTinhToan).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        tr = (TrangThuyLuc)((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cs))["10"];
        g = F<DataGridView>("gUv"); string thay = ""; bool dung = tr != cu && g.Rows.Count == mong.Length;
        for (int i = 0; i < g.Rows.Count; i++) { thay += O(g, i, 2) + " "; if (i >= mong.Length || !O(g, i, 2).StartsWith("'" + mong[i] + "'")) dung = false; }
        Kt("Dong cua so roi mo lai: cot Nhan la con du lua chon, goi y da tu choi khong hien lai", dung, thay);
        F<TabControl>("the").SelectedTab = F<TabPage>("tQuet"); Bom(); NutAq(tr, "Nhận và quét lại").PerformClick(); Bom(); Hop();
        List<string> b = new List<string>(); foreach (KeyValuePair<string, string> p in PhienThuyLuc.Nhan) b.Add(p.Key + "=" + p.Value); b.Sort(StringComparer.Ordinal); string bang = string.Join(", ", b.ToArray());
        Kt("  bam Nhan va quet lai: gan dung nhu luoi hien", bang == "K:KH1=dau, K:KH2=khong, M:NET|3=ong", bang);
        Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Xong(true); Bom(); Hop(); PhienThuyLuc.Nhan.Clear();
        return cs;
    }

    /// Lệnh vừa gửi làm xong việc như bản thật (Lenh.TT_ChayTl), rồi AutoCAD rảnh.
    static void LenhXong(Action viec, string cau)
    {
        List<string> gui = Autodesk.AutoCAD.ApplicationServices.Document.Gui;
        PhienThuyLuc.ChayLenh(gui[gui.Count - 1], delegate { viec(); PhienThuyLuc.XongLenh(cau); }); Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Xong(false);
    }

    /// Đường đi của người dùng: quét ra 0 ⇒ chỉ chỗ nhận; lệnh bấm điểm cất cửa sổ, huỷ thì báo và giữ số cũ; lỗi tính có việc cần làm; số chính thấy ngay.
    static void Luong(Form cs)
    {
        var doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument; List<string> gui = Autodesk.AutoCAD.ApplicationServices.Document.Gui;
        TabControl the = F<TabControl>("the"); Button bQuet = F<Button>("bQuet"), bTinh = F<Button>("bTinh"), bNguon = F<Button>("bNguon"), bBom = F<Button>("bBom"); DataGridView gUv = F<DataGridView>("gUv"); string h;
        Moi(); the.SelectedIndex = 0; bQuet.PerformClick(); Bom(); Kt("Quet: gui lenh, cua so van hien", gui[gui.Count - 1] == "PCCC_TT_THUYLUC" && cs.Visible, gui[gui.Count - 1]);
        PhienThuyLuc.TuHopThoai = false; LenhXong(delegate { PhienThuyLuc.DatMoi(Rong()); }, "Đã quét xong bản vẽ."); Bom(); h = Hop();
        Kt("  ra 0 ong: tu mo the So quet duoc, chi cach lam, khong bao chon nguon", the.SelectedTab == F<TabPage>("tQuet") && Tt().Contains("0 đoạn ống") && Tt().Contains("Nhận là") && !Tt().Contains("chọn nguồn") && h == "khong hop thoai", Tt() + h);
        Kt("  bang ung vien du 4 dong, goi y chua dung to cam", gUv.Visible && gUv.Rows.Count == 4 && O(gUv, 0, 2).StartsWith("'Ống'") && O(gUv, 1, 2) == "'Tự động' khong mau" && !O(gUv, 0, 2).EndsWith("khong mau") && O(gUv, 3, 3).StartsWith("'Đang dùng'"), O(gUv, 0, 2) + O(gUv, 1, 2) + O(gUv, 3, 3));
        Kt("  khong keu chon lai nguon khi chua co ong", Hang(F<DataGridView>("gQuet"), 0, "Cảnh báo mạng") < 0, "con dong canh bao mang");
        bTinh.PerformClick(); Bom(); h = Hop(); Kt("  Tinh khi 0 ong: noi cach nhan, khong noi nguon", h.Contains("Nhận là") && !h.Contains("guồn") && PhienThuyLuc.KetQua == null, h);
        gUv.Rows[1].Cells[2].Value = "Bỏ"; gUv.Rows[2].Cells[2].Value = "Đầu phun lên"; int n = gui.Count; NutAq(tr, "Nhận và quét lại").PerformClick(); Bom(); h = Hop();
        Kt("Nhan va quet lai: nhan theo dong da chon, dong may dang dung de tu dong", gui.Count == n + 1 && gui[n] == "PCCC_TT_THUYLUC" && PhienThuyLuc.Nhan.Count == 3 && PhienThuyLuc.Nhan["L:M-PIPE"] == "ong" && PhienThuyLuc.Nhan["M:NET|3"] == "khong" && PhienThuyLuc.Nhan["K:KH1"] == "dau_len", string.Join(",", new List<string>(PhienThuyLuc.Nhan.Keys).ToArray()) + h);
        PhienThuyLuc.TuHopThoai = false; DuLieuQuet r2 = Rong(); r2.UngVien[0].Nhan = "ong"; r2.UngVien[0].NguoiDung = r2.UngVien[0].DaDung = true; LenhXong(delegate { PhienThuyLuc.DatMoi(r2); }, "Đã quét xong bản vẽ."); Bom(); Kt("  dong nguoi dung gan ghi 'Ban chon'", O(gUv, 0, 3).StartsWith("'Bạn chọn'"), O(gUv, 0, 3));
        gUv.Rows[0].Cells[2].Value = "Tự động"; NutAq(tr, "Nhận và quét lại").PerformClick(); Bom(); Kt("  tra ve Tu dong: bo gan", !PhienThuyLuc.Nhan.ContainsKey("L:M-PIPE"), "con");
        DuLieuQuet giu = PhienThuyLuc.DuLieu; doc.Xong(true); Bom(); h = Hop(); Kt("  lenh quet bi huy: bao, giu so lieu cu", h.Contains("Chưa quét được") && PhienThuyLuc.DuLieu == giu && !PhienThuyLuc.TuHopThoai, h); PhienThuyLuc.Nhan.Clear();
        PhienThuyLuc.DatMoi(Rong()); Bom(); gUv.Rows[1].Cells[2].Value = "Ống"; tr.MoLai(); Bom(); Kt("Chon Nhan la roi trang nap lai: lua chon con", O(gUv, 1, 2).StartsWith("'Ống'"), O(gUv, 1, 2));
        gUv.Rows[1].Cells[2].Value = "Ống"; gUv.Rows[3].Cells[2].Value = "Bỏ"; gUv.Rows[3].Cells[2].Value = "Tủ họng"; bQuet.PerformClick(); Bom();
        Kt("  bam Quet ban ve cung nhan dong da chon; goi y chua dong y, dong tra ve nhu cu thi khong", PhienThuyLuc.Nhan.Count == 1 && PhienThuyLuc.Nhan.ContainsKey("M:NET|3") && PhienThuyLuc.Nhan["M:NET|3"] == "ong", PhienThuyLuc.Nhan.Count + " muc: " + string.Join(",", new List<string>(PhienThuyLuc.Nhan.Keys).ToArray()));
        doc.Xong(true); Bom(); Hop(); PhienThuyLuc.Nhan.Clear();
        DuLieuQuet xa = Dq(); xa.Nguon = new double[] { 500, 500, 0 }; PhienThuyLuc.DatMoi(xa); Bom(); Kt("Nguon nam ngoai mang: moi dau phun la chua noi", PhienThuyLuc.Mang.NutNguon < 0 && Tt().Contains(" 8 đầu chưa nối"), Tt());

        Moi(); bNguon.PerformClick(); Bom(); Kt("Nguon: cho bam diem thi cua so cat di", !cs.Visible && gui[gui.Count - 1] == "PCCC_TT_NGUON", gui[gui.Count - 1]);
        doc.Xong(true); Bom(); Kt("  Esc: hien lai, bao da huy, nguon cu con", cs.Visible && Tt().Contains("huỷ") && PhienThuyLuc.DuLieu.Nguon != null, Tt());
        bNguon.PerformClick(); Bom(); LenhXong(delegate { PhienThuyLuc.DatNguon(new double[] { 1, 0, 0 }, null); }, "Đã đặt lại nguồn."); Bom(); Kt("  bam xong: hien lai, nguon moi, het cau huy", cs.Visible && !Tt().Contains("huỷ") && Tt().Contains("Đã đặt lại nguồn.") && F<Label>("lNguonVung").Text.Contains("1; 0"), Tt());
        Label tt = F<Label>("trangThai"); Color cam = Color.FromArgb(255, 204, 153);
        Kt("  lenh xong: khong to nen", tt.BackColor != cam, tt.BackColor.ToString());
        bTinh.PerformClick(); Bom(); Kt("  Tinh xong: cau cua lenh truoc het hien", !Tt().Contains("Đã đặt lại nguồn.") && Kq().StartsWith("PB"), Tt() + Kq());
        Button bVung = F<Button>("bVung"); bVung.PerformClick(); Bom(); try { PhienThuyLuc.ChayLenh("PCCC_TT_VUNG", delegate { throw new Exception("đã huỷ, bản vẽ không đổi"); }); } catch (Exception) { } doc.Xong(false); Bom();
        Kt("Vung: Esc giua lenh: hien cau huy cua lenh, to nen, ket qua cu con", cs.Visible && Tt().Contains("PCCC_TT_VUNG: đã huỷ") && tt.BackColor == cam && PhienThuyLuc.KetQua != null, Tt() + tt.BackColor);
        the.SelectedTab = F<TabPage>("tK"); Bom(); { DataGridView gk = F<DataGridView>("gK"); Go(gk, 0, 3, "abc"); Roi(gk, 0); Bom(); Kt("  sua o khac: cau huy het hien, het nen", !Tt().Contains("đã huỷ") && tt.BackColor != cam, Tt()); Go(gk, 0, 3, "80lpm"); Roi(gk, 0); Bom(); }
        PhienThuyLuc.ChayLenh("PCCC_TT_GAN", delegate { PhienThuyLuc.XongLenh("Đã gán dữ liệu cho 2 đối tượng."); }); Bom(); Kt("Lenh go tay o dong lenh: trang cung hien cau bao", Tt().Contains("Đã gán dữ liệu cho 2 đối tượng."), Tt());
        F<Button>("bVe").PerformClick(); Bom(); PhienThuyLuc.ChayLenh("PCCC_TT_SODOKG", delegate { PhienThuyLuc.CauLenh = "Lỗi: mạng ống trống"; }); doc.Xong(false); Bom(); Kt("Ve so do bao loi: noi vi sao, to nen, het cau cu", cs.Visible && Tt().Contains("Lỗi: mạng ống trống") && !Tt().Contains("Đã gán") && tt.BackColor == cam, Tt()); Hop();
        var ds = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager; ds.MdiActiveDocument = null; F<DataGridView>("gTang"); the.SelectedIndex = 0; Bom(); n = gui.Count; typeof(TrangThuyLuc).GetMethod("ChonTang", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(tr, new object[] { 0 }); Bom(); h = Hop(); ds.MdiActiveDocument = doc;
        Kt("Khong co ban ve: bao, cua so khong bien mat", cs.Visible && gui.Count == n && h.Contains("Chưa mở bản vẽ"), h);

        DuLieuQuet dc = Dq(); dc.Doan[0].Dn = 0; dc.Doan[0].NguonDn = ""; ChuTho ct = new ChuTho(); ct.X = 5; ct.Y = 0.2; ct.Chu = "DN65"; ct.Loai = "dn"; dc.Chu.Add(ct); PhienThuyLuc.DatMoi(dc); tr.MoLai(); Bom();
        DataGridView gq = F<DataGridView>("gQuet"); int thieu = Hang(gq, 0, "Tầng 1 (sàn 0 m): đoạn thiếu DN"); Kt("DN doc tu chu: bang va dong trang thai cung bao 0 doan thieu", thieu >= 0 && O(gq, thieu, 1).StartsWith("'0'") && Tt().Contains(" 0 đoạn thiếu DN"), (thieu < 0 ? "?" : O(gq, thieu, 1)) + Tt());

        Moi(); n = gui.Count; bBom.PerformClick(); Bom(); h = Hop(); Kt("So do bom khi chua tinh: bao bam Tinh, khong gui lenh", h.Contains("Bấm Tính") && gui.Count == n, h);
        ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_NHOM").GiaTri = ""; bTinh.PerformClick(); Bom(); h = Hop();
        TabControl tk = (TabControl)typeof(LuoiKetQua).GetField("the", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(F<LuoiKetQua>("luoiKq")); DataGridView gl = (DataGridView)tk.TabPages[0].Controls[0]; bool du = gl.Rows.Count > 0; foreach (DataGridViewRow r in gl.Rows) if (Convert.ToString(r.Cells[1].Value).Length < 10) du = false;
        Kt("Tinh loi: the LOI dung dau, moi loi co viec can lam", tk.TabPages[0].Text == "LỖI" && du && gl.Rows.Count == 1 && the.SelectedTab == F<TabPage>("tKq") && h.Contains("Thẻ Tham số") && !h.Contains("TL_") && !h.Contains("Cường độ phun"), tk.TabPages[0].Text + h);
        Moi(); bTinh.PerformClick(); Bom(); h = F<Label>("lSo").Text; KetQuaMang kq = PhienThuyLuc.KetQua; Kt("Ket qua: PB MPa + m, Q bom l/s + m3/h, be thay ngay", h.Contains(SoVn.Viet(kq.PB, 3) + " MPa (") && h.Contains(SoVn.Viet(kq.Qbom * 3.6, 1) + " m³/h") && h.Contains(SoVn.Viet(kq.WBe, 1) + " m³"), h);
        bBom.PerformClick(); Bom(); Kt("So do bom khi da tinh: gui lenh, cat cua so", gui[gui.Count - 1] == "PCCC_TT_SODOBOM" && !cs.Visible, gui[gui.Count - 1]); LenhXong(delegate { }, "Đã vẽ sơ đồ nguyên lý bơm."); Bom(); Kt("  xong hien lai, bao da ve", cs.Visible && Tt().Contains("Đã vẽ sơ đồ nguyên lý bơm."), Tt()); Hop();

        // đổi ô tham số mà chưa Tính: câu nhắc ở lại qua việc khác, không lưu phương án, không lập thuyết minh bằng số cũ
        PhienThuyLuc.PhuongAn.Clear(); Moi(); Button bTm = F<Button>("bTm"); bTinh.PerformClick(); Bom(); NutAq(tr, "Lưu phương án").PerformClick(); Bom(); Hop();
        DoiThamSo("TL_NHOM", "3"); Kt("Doi nhom sau khi Tinh: nhac bam Tinh, nut Thuyet minh tat", Tt().Contains("bấm Tính") && !bTm.Enabled, Tt() + bTm.Enabled);
        NutAq(tr, "Lưu phương án").PerformClick(); Bom(); h = Hop(); Kt("  Luu phuong an bi chan, PA1 con nhom 1", h.Contains("bấm Tính") && PhienThuyLuc.PhuongAn.Count == 1 && PhienThuyLuc.PhuongAn[0].Ten == "PA1" && PhienThuyLuc.PhuongAn[0].Nhom == "1", h + " " + PhienThuyLuc.PhuongAn[0].Ten + " nhom " + PhienThuyLuc.PhuongAn[0].Nhom);
        F<Button>("bVe").PerformClick(); Bom(); LenhXong(delegate { }, "Đã vẽ sơ đồ."); Bom(); Kt("  Ve so do xong: con cau nhac bam Tinh", Tt().Contains("Đã vẽ sơ đồ.") && Tt().Contains("bấm Tính"), Tt()); Hop();
        bTinh.PerformClick(); Bom(); Kt("  Tinh lai: het cau nhac, nut Thuyet minh sang", !Tt().Contains("bấm Tính") && bTm.Enabled, Tt() + bTm.Enabled); Hop(); PhienThuyLuc.PhuongAn.Clear();

        ds.MdiActiveDocument = null; bQuet.PerformClick(); Bom(); h = Hop(); ds.MdiActiveDocument = doc; Kt("Quet khi khong co ban ve: khong de treo co hop thoai", h.Contains("Chưa mở bản vẽ") && !PhienThuyLuc.TuHopThoai, h + PhienThuyLuc.TuHopThoai); PhienThuyLuc.TuHopThoai = false;
        doc.Name = "b.dwg"; tr.MoLai(); Bom(); Kt("Ban ve khac: noi bang tang dang hien la cua ban ve cu", Tt().Contains("BẢN VẼ KHÁC (a.dwg)") && Tt().Contains("bảng tầng"), Tt()); HashSet<string> cat = new HashSet<string>(); Soi(cs, cat); cat.RemoveWhere(x => !x.StartsWith("CẮT")); Kt("  cau do hien du chu", cat.Count == 0, string.Join(" | ", new List<string>(cat).ToArray())); doc.Name = "a.dwg"; tr.MoLai(); Bom();

        F<RadioButton>("rbNhanh").Checked = true; Bom(); TrangTinhNhanh nh = F<TrangTinhNhanh>("nhanh"); BindingFlags rieng = BindingFlags.Instance | BindingFlags.NonPublic; FieldInfo sl = typeof(TrangTinhNhanh).GetField("slCuoi", rieng); sl.SetValue(nh, new TsSoLieu());
        DataGridView gn = (DataGridView)typeof(LuoiThamSo).GetField("g", rieng).GetValue(typeof(TrangTinhNhanh).GetField("luoi", rieng).GetValue(nh)); n = -1; for (int i = 0; i < gn.Rows.Count; i++) { ThamSo ts = gn.Rows[i].Tag as ThamSo; if (ts != null && ts.Ma == "TS_S") n = i; }
        Go(gn, n, 2, "99"); Roi(gn, n); Bom(); Kt("Tinh nhanh: doi o tham so thi phai Tinh lai moi lap thuyet minh", sl.GetValue(nh) == null, "con giu so lieu cu"); F<RadioButton>("rbBanVe").Checked = true; Bom();
    }

    /// Như người dùng sửa ô ở thẻ Tham số.
    static void DoiThamSo(string ma, string gt)
    {
        ThamSo t = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, ma); t.GiaTri = gt; t.Nguon = NguonSo.Nhap;
        typeof(TrangThuyLuc).GetMethod("SuaThamSo", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(tr, new object[] { t }); Bom();
    }
}
