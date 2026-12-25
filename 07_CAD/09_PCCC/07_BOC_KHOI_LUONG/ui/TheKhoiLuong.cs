// Thẻ Khối lượng: lưới nhóm theo mục, gõ đè cột Dùng, Hao hụt, Ghi chú; dưới lưới là diễn giải của dòng đang chọn và cảnh báo của lần bóc. C# 5.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using TKPCCC.TinhToan;

namespace TKPCCC.KhoiLuong
{
    public class TheKhoiLuong : TheKl
    {
        const string MA_TAY = "TAY_"; // dòng tự gõ tên: mã riêng từng dòng để Dong.Khoa không trùng nhau
        static readonly string[] COT_SO = { "may", "them", "hh", "dung", "dat" };

        readonly DataGridView g = CuaSoKhoiLuong.Luoi(28);
        readonly ComboBox chonMuc;
        readonly TextBox tim, dienGiai = OChu(), canhBao = OChu();
        readonly Label tomTat = new Label(), nhanCanhBao = new Label(), haoHut = new Label();
        List<string> cotKhu; // null = chưa dựng cột
        bool dangNap;

        public TheKhoiLuong(CuaSoKhoiLuong cs) : base(cs)
        {
            FlowLayoutPanel nut = CuaSoTinhToan.Dai();
            CuaSoKhoiLuong.Nut(nut, "Bóc lại", delegate { cs.BocLai(); });
            CuaSoKhoiLuong.Nut(nut, "Chọn vùng…", delegate { cs.Gui("PCCC_KHOILUONG ", "PCCC_KHOILUONG", ""); });
            CuaSoKhoiLuong.Nut(nut, "Thêm dòng…", ThemDong);
            CuaSoKhoiLuong.Nut(nut, "Xoá dòng", XoaDong);
            CuaSoKhoiLuong.Nut(nut, "Xuất Excel", XuatExcel);
            CuaSoKhoiLuong.Nut(nut, "Chèn bảng", delegate { if (CoSo()) cs.Gui("PCCC_KL_BANG ", "PCCC_KL_BANG", ""); });
            CuaSoKhoiLuong.Nut(nut, "Gửi web", GuiWeb);
            chonMuc = CuaSoKhoiLuong.HopChon(nut, 250, Loc);
            tim = CuaSoKhoiLuong.OTim(nut, Loc);
            tomTat.AutoSize = true; tomTat.Padding = new Padding(4, 4, 4, 4);
            FlowLayoutPanel dong2 = CuaSoTinhToan.Dai(tomTat);

            g.SelectionMode = DataGridViewSelectionMode.CellSelect;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            CuaSoKhoiLuong.CotXem(g, r => ((Dong)r.Tag).Handle, cs);
            g.CellEndEdit += delegate(object s, DataGridViewCellEventArgs e) { if (!dangNap) GiaoDien.An(delegate { SauSua(g.Rows[e.RowIndex], g.Columns[e.ColumnIndex].Name); }); };
            g.CurrentCellChanged += delegate { if (!dangNap) HienDienGiai(); };
            g.RowPostPaint += VeNhom;

            SplitContainer duoi = new SplitContainer(); duoi.Dock = DockStyle.Bottom; duoi.Size = new Size(1000, 118); duoi.SplitterDistance = 500;
            Khung(duoi.Panel1, "Diễn giải dòng đang chọn", new Label(), dienGiai);
            Khung(duoi.Panel2, "Cảnh báo", nhanCanhBao, canhBao);
            haoHut.Dock = DockStyle.Bottom; haoHut.Height = 24; haoHut.TextAlign = ContentAlignment.MiddleLeft; haoHut.AutoEllipsis = true;
            Controls.Add(g); Controls.Add(duoi); Controls.Add(haoHut); Controls.Add(dong2); Controls.Add(nut);
        }

        void GuiWeb()
        {
            string nhac;
            if (CoSo() && Cs.Duoc(Lenh.KL_GuiWeb(out nhac))) Cs.Bao("Đã gửi khối lượng lên web báo giá, dự án \"" + Cs.Phien.DuAn + "\". " + nhac, nhac != "");
        }

        void HienHaoHut()
        {
            int n = Cs.Phien == null ? 0 : Cs.Phien.Dong.Count(x => !x.An && SuaHaoHut(x));
            haoHut.Text = "Hao hụt: " + BoDuLieu.TenBoHaoHut(Lenh.KL_DuLieu().BoHaoHut) + ", chỉ nhân vào cột Đặt hàng, đổi bộ ở thẻ Quy ước." + (n == 0 ? "" : " Bạn sửa riêng " + n + " dòng (ô vàng): xoá trống ô thì về số máy.");
        }

        void HienCanhBao()
        {
            PhienKl p = Cs.Phien;
            canhBao.Text = p == null ? "" : string.Join("\r\n", p.CanhBao.Select(c => "• " + c).ToArray());
            nhanCanhBao.Text = p == null || p.CanhBao.Count == 0 ? "Cảnh báo: không có" : "Cảnh báo (" + p.CanhBao.Count + ")";
        }

        static bool SuaHaoHut(Dong d) { return d.HhRieng; }

        static TextBox OChu()
        {
            TextBox t = new TextBox(); t.Multiline = true; t.ReadOnly = true; t.ScrollBars = ScrollBars.Vertical; t.Dock = DockStyle.Fill; t.BorderStyle = BorderStyle.None;
            t.BackColor = GiaoDien.The; t.ForeColor = GiaoDien.ChuDam;
            return t;
        }

        static void Khung(Control cha, string ten, Label nhan, TextBox o)
        {
            nhan.Text = ten; nhan.Font = GiaoDien.Dam; nhan.Dock = DockStyle.Top; nhan.Height = 22; nhan.TextAlign = ContentAlignment.MiddleLeft;
            cha.Controls.Add(o); cha.Controls.Add(nhan);
        }

        public override void Nap(PhienKl p)
        {
            string chon = chonMuc.SelectedItem as string;
            dangNap = true;
            try
            {
                chonMuc.Items.Clear(); chonMuc.Items.Add("Tất cả mục");
                if (p != null)
                {
                    BoDuLieu d = Lenh.KL_DuLieu();
                    foreach (string m in XepMuc(p.Dong.Where(x => !x.An), d).Select(x => d.TenMuc(x.Muc)).Distinct()) chonMuc.Items.Add(m);
                }
                chonMuc.SelectedIndex = Math.Max(0, chonMuc.Items.IndexOf(chon ?? ""));
                DungCot(p);
            }
            finally { dangNap = false; }
            tomTat.Text = p == null ? "Chưa bóc bản vẽ này." : "Bóc lúc " + p.Luc + "  ·  đơn vị " + p.DonVi + "  ·  " + SoVn.VietGon(p.Mon.Count, 0) + " đối tượng, " + p.Dong.Count(x => !x.An)
                + " dòng, " + p.Dong.Count(x => !x.An && x.Ngo) + " dòng máy đoán";
            HienCanhBao(); HienHaoHut();
            Loc();
        }

        void DungCot(PhienKl p)
        {
            List<string> khu = p == null ? new List<string>() : p.CotKhu();
            if (khu.Count == 1 && p.Khu.Count == 0) khu.Clear(); // không chia khu: cột khu trùng cột Máy đo
            if (cotKhu != null && cotKhu.SequenceEqual(khu)) return;
            cotKhu = khu;
            g.Rows.Clear();
            while (g.Columns.Count > 1) g.Columns.RemoveAt(1);
            CuaSoKhoiLuong.Cot(g, "stt", "Mục", 48, true, false);
            CuaSoKhoiLuong.Cot(g, "ten", "Tên", 270, false, true).Frozen = true;
            CuaSoKhoiLuong.Cot(g, "qc", "Quy cách", 110, false, true);
            CuaSoKhoiLuong.Cot(g, "dvt", "ĐVT", 48, true, true);
            for (int i = 0; i < khu.Count; i++)
                CuaSoKhoiLuong.Cot(g, "khu" + i, khu[i], Math.Max(70, TextRenderer.MeasureText(khu[i], GiaoDien.Dam).Width + 14), true, false);
            CuaSoKhoiLuong.Cot(g, "may", "Máy đo", 78, true, false);
            CuaSoKhoiLuong.Cot(g, "them", "Cộng thêm", 86, true, false).ToolTipText = "Đoạn đứng, chừa đầu dây, kéo về tủ: không vẽ trên mặt bằng";
            CuaSoKhoiLuong.Cot(g, "hh", "Hao hụt %", 82, true, true).ToolTipText = "Gõ số để dùng riêng cho dòng này; xoá trống thì trở về số máy (bộ hao hụt chọn ở thẻ Quy ước)";
            CuaSoKhoiLuong.Cot(g, "dung", "Dùng", 84, true, true).ToolTipText = "Gõ số để dùng thay số máy; xoá trống thì trở về số máy";
            CuaSoKhoiLuong.Cot(g, "dat", "Đặt hàng", 84, true, false).ToolTipText = "Dùng × (1 + hao hụt)";
            CuaSoKhoiLuong.Cot(g, "cach", "Cách lấy", 150, false, false);
            CuaSoKhoiLuong.Gian(CuaSoKhoiLuong.Cot(g, "ghi", "Ghi chú", 140, false, true), 120);
        }

        static IEnumerable<Dong> XepMuc(IEnumerable<Dong> ds, BoDuLieu d)
        {
            return ds.OrderBy(x => { int i = d.Muc.FindIndex(m => m.Ma == x.Muc); return i < 0 ? int.MaxValue : i; }); // OrderBy giữ thứ tự cũ trong mục
        }

        /// Các dòng qua bộ lọc, kèm số thứ tự "2.3" tính trên cả bảng (lọc không đổi số).
        List<KeyValuePair<string, Dong>> DongHien(PhienKl p, BoDuLieu d)
        {
            List<KeyValuePair<string, Dong>> kq = new List<KeyValuePair<string, Dong>>();
            string muc = chonMuc.SelectedIndex > 0 ? (string)chonMuc.SelectedItem : null;
            int nhom = 0;
            foreach (IGrouping<string, Dong> n in XepMuc(p.Dong.Where(x => !x.An), d).GroupBy(x => x.Muc))
            {
                nhom++; int i = 0;
                foreach (Dong x in n)
                {
                    i++;
                    if ((muc == null || d.TenMuc(n.Key) == muc) && CuaSoKhoiLuong.Khop(tim.Text, x.Ten, x.Ma, x.QuyCach, x.GhiChu)) kq.Add(new KeyValuePair<string, Dong>(nhom + "." + i, x));
                }
            }
            return kq;
        }

        void Loc()
        {
            if (dangNap || cotKhu == null) return;
            DataGridViewCell o = g.CurrentCell;
            string khoa = o != null && o.OwningRow.Tag is Dong ? ((Dong)o.OwningRow.Tag).Khoa : null, cot = o == null ? "dung" : o.OwningColumn.Name;
            dangNap = true; // xoá hàng cũng bắn CellEndEdit, CurrentCellChanged
            try
            {
                if (g.IsCurrentCellInEditMode) g.CancelEdit();
                g.Rows.Clear();
                PhienKl p = Cs.Phien;
                if (p == null) return;
                BoDuLieu d = Lenh.KL_DuLieu();
                string muc = null; DataGridViewCell chon = null;
                foreach (KeyValuePair<string, Dong> x in DongHien(p, d))
                {
                    DataGridViewRow r;
                    if (x.Value.Muc != muc)
                    {
                        muc = x.Value.Muc;
                        r = g.Rows[g.Rows.Add()];
                        r.Tag = x.Key.Split('.')[0] + ".  " + d.TenMuc(muc);
                        r.Cells["xem"] = new DataGridViewTextBoxCell();
                        r.ReadOnly = true;
                        r.DefaultCellStyle.BackColor = r.DefaultCellStyle.SelectionBackColor = GiaoDien.Nen;
                    }
                    r = g.Rows[g.Rows.Add()];
                    r.Tag = x.Value; r.Cells["stt"].Value = x.Key;
                    VeDong(r);
                    if (chon == null || x.Value.Khoa == khoa) chon = r.Cells[g.Columns.Contains(cot) ? cot : "dung"];
                }
                if (chon != null) g.CurrentCell = chon;
            }
            finally { dangNap = false; HienDienGiai(); }
        }

        /// Dòng nhóm: tên mục viết liền qua các cột.
        void VeNhom(object s, DataGridViewRowPostPaintEventArgs e)
        {
            string ten = g.Rows[e.RowIndex].Tag as string;
            if (ten == null) return;
            TextRenderer.DrawText(e.Graphics, ten, GiaoDien.Dam, new Rectangle(8, e.RowBounds.Y, g.ClientSize.Width - 16, e.RowBounds.Height), GiaoDien.ChuDam,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        static string So(double x, Dong d) { return d.DemCai ? SoVn.VietGon(x, 2) : SoVn.Viet(x, 2); }

        static string Chu(Dong d, string cot)
        {
            switch (cot)
            {
                case "ten": return d.Ten;
                case "qc": return d.QuyCach;
                case "dvt": return d.Dvt.Replace('2', '²').Replace('3', '³'); // danh mục ghi m2, m3
                case "may": return d.Cach == CachKl.Tay ? "" : So(d.May, d);
                case "them": return d.Them == 0 ? "" : So(d.Them, d);
                case "hh": return SoVn.VietGon(d.HaoHut, 2);
                case "dung": return So(d.Dung, d);
                case "dat": return So(d.DatHang, d);
                case "cach": return new[] { "Đếm block", "Đo nét vẽ", "Đo ống gió", "Suy ra", "Gõ tay" }[(int)d.Cach] + (d.Ngo ? ", máy đoán" : "");
                case "ghi": return d.GhiChu;
            }
            return "";
        }

        void VeDong(DataGridViewRow r)
        {
            Dong d = (Dong)r.Tag;
            foreach (string c in new[] { "ten", "qc", "dvt", "cach", "ghi" }.Concat(COT_SO)) r.Cells[c].Value = Chu(d, c);
            for (int i = 0; i < cotKhu.Count; i++) { double x; r.Cells["khu" + i].Value = d.TheoKhu.TryGetValue(cotKhu[i], out x) && x != 0 ? So(x, d) : ""; }
            foreach (string c in new[] { "ten", "qc", "dvt" }) r.Cells[c].ReadOnly = d.Cach != CachKl.Tay;
            CuaSoKhoiLuong.To(r.DefaultCellStyle, d.Ngo ? CuaSoKhoiLuong.NEN_DOAN : Color.Empty);
            CuaSoKhoiLuong.To(r.Cells["dung"].Style, double.IsNaN(d.Chot) ? Color.Empty : CuaSoKhoiLuong.NEN_GO);
            CuaSoKhoiLuong.To(r.Cells["hh"].Style, SuaHaoHut(d) ? CuaSoKhoiLuong.NEN_GO : Color.Empty);
        }

        void HienDienGiai()
        {
            Dong d = g.CurrentRow == null ? null : g.CurrentRow.Tag as Dong;
            if (d == null) { dienGiai.Text = ""; return; }
            List<string> t = d.DienGiai.ToList();
            if (d.M2 > 0) t.Add("diện tích vỏ " + SoVn.Viet(d.M2, 2) + " m²");
            if (!double.IsNaN(d.Chot) && d.Cach != CachKl.Tay) t.Add("bạn gõ đè " + So(d.Chot, d) + " " + d.Dvt + ", số máy là " + So(d.May + d.Them, d) + " " + d.Dvt);
            if (SuaHaoHut(d)) t.Add("bạn sửa hao hụt " + SoVn.VietGon(d.HaoHut, 2) + " %, số máy là " + SoVn.VietGon(d.HaoHutMay, 2) + " %");
            dienGiai.Text = KlXlsx.TenHang(d, Lenh.KL_DuLieu()) + "\r\n" + string.Join("\r\n", t.Select(x => "• " + x).ToArray());
        }

        void SauSua(DataGridViewRow r, string cot)
        {
            Dong d = r.Tag as Dong;
            string v = CuaSoKhoiLuong.O(r, cot);
            if (d == null || v == Chu(d, cot)) return; // mở ô rồi thôi: không được chốt số đã làm tròn
            double x;
            switch (cot)
            {
                case "ghi": d.GhiChu = v; Cs.Luu(); return;
                case "ten": if (v == "") VeDong(r); else { d.Ten = v; Cs.Luu(); } return;
                case "qc": d.QuyCach = v; break; // "TỦ 2 CUỘN VÒI" đổi số vòi suy ra
                case "dvt": d.Dvt = v.Replace('²', '2').Replace('³', '3'); break; // câu cảnh báo có ghi đơn vị
                case "hh":
                    if (!Cs.DocSo(v, "%", out x)) { VeDong(r); return; }
                    d.SuaHh = !double.IsNaN(x); d.HaoHut = d.SuaHh ? x : d.HaoHutMay; break;
                case "dung":
                    if (!Cs.DocSo(v, d.Dvt, out x)) { VeDong(r); return; }
                    d.Chot = x; break; // ô trống = NaN = trở về số máy
            }
            Cs.Bao("", false);
            TinhLai();
        }

        /// Tính lại dòng suy ra rồi chỉ vẽ lại ô; bộ dòng đổi (dòng suy ra mới, dòng mất) thì mới dựng lại lưới, hoãn ra ngoài sự kiện sửa ô.
        void TinhLai()
        {
            Lenh.KL_TinhLai();
            Cs.Luu();
            List<KeyValuePair<string, Dong>> ds = DongHien(Cs.Phien, Lenh.KL_DuLieu());
            List<DataGridViewRow> hang = g.Rows.Cast<DataGridViewRow>().Where(r => r.Tag is Dong).ToList();
            if (ds.Count != hang.Count || ds.Where((x, i) => x.Value.Khoa != ((Dong)hang[i].Tag).Khoa).Any()) { BeginInvoke((Action)delegate { GiaoDien.An(delegate { Nap(Cs.Phien); }); }); return; }
            for (int i = 0; i < ds.Count; i++) { hang[i].Tag = ds[i].Value; hang[i].Cells["stt"].Value = ds[i].Key; VeDong(hang[i]); }
            HienDienGiai(); HienCanhBao(); HienHaoHut();
        }

        bool CoSo()
        {
            if (Cs.Phien != null && Cs.Phien.Dong.Count > 0) return Cs.SoMoi();
            MessageBox.Show("Chưa có khối lượng: bấm Bóc lại hoặc Chọn vùng trước.", CuaSoKhoiLuong.TIEU_DE);
            return false;
        }

        void ThemDong()
        {
            if (Cs.Phien == null) { CoSo(); return; }
            string ma = CuaSoKhoiLuong.ChonMa("Thêm dòng khối lượng", v => true, "", new VatTu { ma = MA_TAY, ten = "Dòng tự gõ tên", dvt = "" });
            if (ma == null) return;
            List<Dong> ds = Cs.Phien.Dong;
            Dong dang = g.CurrentRow == null ? null : g.CurrentRow.Tag as Dong, d;
            VatTuKl vt = Lenh.KL_DuLieu().Tim(ma);
            // máy đo được mã này thì thêm dòng riêng cộng vào; dòng suy ra, dòng giữ số gõ cũ thì gõ thẳng vào dòng đó
            if (vt != null) d = ds.Where(x => x.Ma == vt.Ma && x.QuyCach == "" && !x.An && (x.Cach == CachKl.Tay || x.Cach == CachKl.SuyRa || x.May + x.Them == 0)).OrderByDescending(x => x.Cach == CachKl.Tay).FirstOrDefault() ?? Lenh.KL_DongTay(vt.Ma);
            else
            {
                int n = 1; while (ds.Any(x => x.Ma == MA_TAY + n)) n++;
                d = new Dong { Muc = dang == null ? "KHAC" : dang.Muc, Ma = MA_TAY + n, Ten = "Dòng mới", Dvt = "cái", Cach = CachKl.Tay, Chot = 0 };
            }
            bool daCo = ds.Contains(d);
            if (!daCo) ds.Add(d);
            double may = vt == null || daCo ? 0 : ds.Where(x => x.Ma == vt.Ma && !x.An && x != d).Sum(x => x.Dung);
            chonMuc.SelectedIndex = 0; tim.Text = "";
            Nap(Cs.Phien);
            DataGridViewRow r = g.Rows.Cast<DataGridViewRow>().First(x => x.Tag == d);
            g.CurrentCell = r.Cells[vt == null ? "ten" : "dung"];
            Cs.Bao(daCo ? d.Cach == CachKl.Tay ? "Bảng đã có dòng thêm tay này: sửa số ở cột Dùng." : "Máy đang ghi " + So(d.Dung, d) + " " + d.Dvt + ": số bạn gõ ở cột Dùng sẽ thay số đó."
                : may > 0 ? "Đã thêm dòng riêng, cộng vào " + So(may, d) + " " + d.Dvt + " máy đo: gõ phần thêm vào cột Dùng." : "Đã thêm dòng: gõ số vào cột Dùng.", false);
            Cs.Luu(); // sau cùng: câu "chưa cất được" không bị đè
        }

        void XoaDong()
        {
            Dong d = g.CurrentRow == null ? null : g.CurrentRow.Tag as Dong;
            if (d == null) return;
            if (d.Cach != CachKl.Tay) { Cs.Bao("Dòng máy đo không xoá được: không tính thì gõ 0 vào cột Dùng.", false); return; }
            Cs.Phien.Dong.Remove(d);
            Lenh.KL_TinhLai(); // phụ kiện suy ra từ dòng này đi theo
            Nap(Cs.Phien);
            Cs.Luu();
        }

        void XuatExcel()
        {
            if (!CoSo()) return;
            string f;
            if (!Cs.Duoc(Lenh.KL_XuatExcel(out f))) return;
            string cat = Cs.Phien.FileCat;
            Cs.Bao("Đã ghi " + f + (cat == "" ? "" : ". File cũ bạn đã sửa được cất thành " + Path.GetFileName(cat)), false);
            if (File.Exists(f)) Process.Start("explorer.exe", "/select,\"" + f + "\"");
        }
    }
}
