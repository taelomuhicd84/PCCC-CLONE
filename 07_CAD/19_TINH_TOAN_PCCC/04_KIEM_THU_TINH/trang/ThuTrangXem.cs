// Nhìn được mọi trang của cửa sổ Tính toán thật: chữ / nền tương phản ≥ 3, không nút nào bị che; mọi kiểu màu, cửa sổ mặc định và nhỏ nhất. Đặt THU_ANH = thư mục thì ghi ảnh từng thẻ.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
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
                DataGridViewCellStyle s = k.HeaderCell.InheritedStyle; SoiMau("tiêu đề cột " + k.HeaderText, s.ForeColor, s.BackColor, loi);
                if (TextRenderer.MeasureText(k.HeaderText, s.Font, new Size(k.Width - 4, 0), TextFormatFlags.WordBreak).Height > g.ColumnHeadersHeight) loi.Add("CẮT tiêu đề cột " + k.HeaderText);
            }
            foreach (DataGridViewRow r in g.Rows)
                if (r.Displayed) foreach (DataGridViewCell o in r.Cells)
                    if (o.Displayed) { DataGridViewCellStyle s = o.InheritedStyle; SoiMau("ô " + g.Columns[o.ColumnIndex].HeaderText, s.ForeColor, s.BackColor, loi); SoiMau("ô chọn " + g.Columns[o.ColumnIndex].HeaderText, s.SelectionForeColor, s.SelectionBackColor, loi); }
            return;
        }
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
                Moi(); F<Button>("bTinh").PerformClick(); Bom(); SoiTrang(cs, tr, d + "_da_tinh");
                Moi(); ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_NHOM").GiaTri = ""; F<Button>("bTinh").PerformClick(); Bom(); Hop(); SoiTrang(cs, tr, d + "_loi");
                F<RadioButton>("rbNhanh").Checked = true; Bom(); SoiTrang(cs, tr, d + "_tinh_nhanh");
                Kt("  Tinh nhanh hien that", tr.Controls.Count > 0 && !F<Panel>("pBanVe").Visible && F<TrangTinhNhanh>("nhanh") != null, "trang khong doi");
            }
            cs.Close(); Bom();
        }
    }
}
