// Thẻ Quy ước: tuỳ chọn một lần bóc, cao độ từng khu, số quy ước (hao hụt, cao lắp, chừa đầu dây), quy tắc suy ra, gộp / tách dòng. Sửa xong lưu ngay. C# 5.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TKPCCC.TinhToan;

namespace TKPCCC.KhoiLuong
{
    public class TheQuyUoc : TheKl
    {
        readonly DataGridView gKhu = CuaSoKhoiLuong.Luoi(28), gSo = CuaSoKhoiLuong.Luoi(28), gSuyRa = CuaSoKhoiLuong.Luoi(28), gTach = CuaSoKhoiLuong.Luoi(28);
        readonly List<KeyValuePair<CheckBox, Func<TuyChonKl, bool>>> tuyChon = new List<KeyValuePair<CheckBox, Func<TuyChonKl, bool>>>();
        readonly Button[] nutBo; // không dùng RadioButton: nó tự bấm khi nhận tiêu điểm, đổi mất số người dùng gõ
        readonly Label nhanBo = new Label();
        bool dangNap;

        public TheQuyUoc(CuaSoKhoiLuong cs) : base(cs)
        {
            FlowLayoutPanel dai = CuaSoTinhToan.Dai();
            Chon(dai, "Dùng gợi ý chắc của máy", true, t => t.MayDoan, (t, b) => t.MayDoan = b);
            Chon(dai, "Bỏ bảng ký hiệu, tờ sơ đồ, chi tiết, nét vẽ lặp", true, t => t.BoBangKyHieu, (t, b) => t.BoBangKyHieu = b);
            Chon(dai, "Kể cả layer tắt", true, t => t.KeLayerTat, (t, b) => t.KeLayerTat = b);
            Chon(dai, "Cộng đoạn đứng, chừa đầu dây", false, t => t.CongThem, (t, b) => t.CongThem = b);
            Chon(dai, "Suy ra phụ kiện", false, t => t.SuyRa, (t, b) => t.SuyRa = b);
            Chon(dai, "Ống gió theo m²", false, t => t.OngGioM2, (t, b) => t.OngGioM2 = b);

            Label tieuDe = new Label(); tieuDe.Text = "Bộ hao hụt:"; tieuDe.Font = GiaoDien.Dam;
            foreach (Label l in new[] { tieuDe, nhanBo }) { l.AutoSize = true; l.Margin = new Padding(6, 9, 6, 4); }
            FlowLayoutPanel daiBo = CuaSoTinhToan.Dai(tieuDe);
            nutBo = new[] { BoDuLieu.BO_BANG, BoDuLieu.BO_DINH_MUC }.Select(bo => { Button b = CuaSoKhoiLuong.Nut(daiBo, BoDuLieu.TenBoHaoHut(bo), delegate { DoiBo(bo); }); b.Tag = bo; b.FlatStyle = FlatStyle.Flat; return b; }).ToArray();
            daiBo.Controls.Add(nhanBo);

            CuaSoKhoiLuong.Gian(CuaSoKhoiLuong.Cot(gKhu, "ten", "Khu, tầng", 260, false, false), 200);
            CuaSoKhoiLuong.Cot(gKhu, "tang", "Số tầng giống nhau", 150, true, true);
            CuaSoKhoiLuong.Cot(gKhu, "san", "Cao sàn (m)", 120, true, true);
            CuaSoKhoiLuong.Cot(gKhu, "tuyen", "Cao tuyến dây, ống (m)", 180, true, true).ToolTipText = "Dây, ống đi cách sàn bao nhiêu; trống thì theo dòng Cả công trình";

            CuaSoKhoiLuong.Gian(CuaSoKhoiLuong.Cot(gSo, "ten", "Quy ước", 280, false, false), 240);
            CuaSoKhoiLuong.Cot(gSo, "tri", "Đang dùng", 90, true, true).ToolTipText = "Xoá trống thì trở về số mẫu";
            CuaSoKhoiLuong.Cot(gSo, "goc", "Số mẫu", 80, true, false);
            CuaSoKhoiLuong.Cot(gSo, "dm", "Định mức", 80, true, false).ToolTipText = "Hao hụt theo định mức TT 38/2026";
            CuaSoKhoiLuong.Cot(gSo, "dvt", "ĐVT", 60, true, false);
            CuaSoKhoiLuong.Gian(CuaSoKhoiLuong.Cot(gSo, "cu", "Căn cứ", 300, false, false), 260);

            CotDanh(gSuyRa, "bat", "Bật");
            CuaSoKhoiLuong.Gian(CuaSoKhoiLuong.Cot(gSuyRa, "ten", "Dòng ra", 260, false, false), 220);
            CuaSoKhoiLuong.Gian(CuaSoKhoiLuong.Cot(gSuyRa, "cach", "Cách tính", 260, false, false), 220);
            CuaSoKhoiLuong.Gian(CuaSoKhoiLuong.Cot(gSuyRa, "cu", "Căn cứ (hồ sơ mẫu)", 220, false, false), 180);

            CotDanh(gTach, "bat", "Tách");
            CuaSoKhoiLuong.Gian(CuaSoKhoiLuong.Cot(gTach, "ten", "Dòng gộp", 240, false, false), 200);
            CuaSoKhoiLuong.Gian(CuaSoKhoiLuong.Cot(gTach, "cach", "Tách ra", 260, false, false), 220);
            CuaSoKhoiLuong.Gian(CuaSoKhoiLuong.Cot(gTach, "cu", "Vì sao", 260, false, false), 200);

            TabControl tab = new TabControl(); tab.Dock = DockStyle.Fill;
            string[] ten = { "Khu, cao tuyến", "Số quy ước", "Suy ra", "Gộp, tách dòng" };
            DataGridView[] luoi = { gKhu, gSo, gSuyRa, gTach };
            for (int i = 0; i < luoi.Length; i++)
            {
                DataGridView g = luoi[i];
                g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                g.SelectionMode = DataGridViewSelectionMode.CellSelect;
                TabPage p = CuaSoTinhToan.The(ten[i]); p.Controls.Add(g); tab.TabPages.Add(p);
            }
            Sua(gKhu, SuaKhu); Sua(gSo, SuaSo); Danh(gSuyRa, BatQuyTac); Danh(gTach, DoiTach);
            Controls.Add(tab); Controls.Add(daiBo); Controls.Add(dai);
        }

        /// Sáng nút của bộ đang dùng; sửa tay một số thì không nút nào sáng, chữ bên cạnh nói "Số bạn sửa".
        void HienBo(BoDuLieu d)
        {
            string bo = d.BoHaoHut;
            foreach (Button b in nutBo) { b.BackColor = (string)b.Tag == bo ? GiaoDien.Cam : GiaoDien.The; b.ForeColor = (string)b.Tag == bo ? Color.Black : GiaoDien.ChuDam; }
            nhanBo.Text = BoDuLieu.TenBoHaoHut(BoDuLieu.BO_SUA);
            nhanBo.Visible = bo == BoDuLieu.BO_SUA; nhanBo.BackColor = CuaSoKhoiLuong.NEN_GO; nhanBo.ForeColor = Color.Black;
        }

        void DoiBo(string bo)
        {
            BoDuLieu d = Lenh.KL_DuLieu(); Dictionary<QuyUocKl, double> cu = d.QuyUoc.ToDictionary(q => q, q => q.Tri);
            string[] go = d.QuyUoc.Where(q => !double.IsNaN(q.DinhMuc) && q.Tri != q.Goc && q.Tri != q.DinhMuc).Select(q => q.Ten + ": " + So(q.Tri) + " " + q.Dvt).ToArray();
            if (go.Length > 0 && MessageBox.Show("Đổi sang \"" + BoDuLieu.TenBoHaoHut(bo) + "\" thì mất các số hao hụt bạn đã gõ, ở mọi bản vẽ:\n\n" + string.Join("\n", go) + "\n\nĐổi không?", CuaSoKhoiLuong.TIEU_DE,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            d.DatBoHaoHut(bo);
            try { Luu(d, delegate { foreach (KeyValuePair<QuyUocKl, double> x in cu) x.Key.Tri = x.Value; }); }
            finally { NapSo(d); HienBo(d); }
            Cs.DaSuaSo("Hao hụt: " + BoDuLieu.TenBoHaoHut(bo) + ".");
        }

        /// Lưới số quy ước. Vàng = khác cả số mẫu lẫn định mức, tức bạn tự gõ.
        void NapSo(BoDuLieu d)
        {
            bool giu = dangNap; dangNap = true;
            try
            {
                gSo.Rows.Clear();
                foreach (QuyUocKl q in d.QuyUoc)
                {
                    string nguon = q.Tri == q.DinhMuc && q.Tri != q.Goc ? q.NguonDm : (q.CoNguon || q.Nguon.StartsWith("quy ước") || q.Nguon.StartsWith("công thức") ? "" : "quy ước; ") + q.Nguon;
                    DataGridViewRow r = gSo.Rows[gSo.Rows.Add(q.Ten, So(q.Tri), So(q.Goc), So(q.DinhMuc), q.Dvt, nguon)];
                    r.Tag = q.Ma;
                    ToSo(r, q);
                }
            }
            finally { dangNap = giu; }
        }

        static void ToSo(DataGridViewRow r, QuyUocKl q) { CuaSoKhoiLuong.To(r.Cells["tri"].Style, q.Tri == q.Goc || q.Tri == q.DinhMuc ? Color.Empty : CuaSoKhoiLuong.NEN_GO); }

        /// Số trở về khi xoá trống ô: các hao hụt khác đang theo định mức thì số định mức, không thì số mẫu.
        static double SoVe(BoDuLieu d, QuyUocKl q)
        {
            List<QuyUocKl> khac = d.QuyUoc.Where(x => x != q && !double.IsNaN(x.DinhMuc)).ToList();
            return !double.IsNaN(q.DinhMuc) && khac.Count > 0 && khac.All(x => x.Tri == x.DinhMuc) ? q.DinhMuc : q.Goc;
        }

        void Chon(FlowLayoutPanel p, string chu, bool phaiQuet, Func<TuyChonKl, bool> doc, Action<TuyChonKl, bool> ghi)
        {
            CheckBox c = new CheckBox(); c.Text = chu; c.AutoSize = true; c.Margin = new Padding(6, 6, 8, 4);
            c.CheckedChanged += delegate { if (!dangNap) { ghi(Cs.Phien.TuyChon, c.Checked); string cau = "Đã đổi: " + chu.ToLower() + "."; if (phaiQuet) Cs.DaSua(cau); else Cs.DaSuaSo(cau); } };
            tuyChon.Add(new KeyValuePair<CheckBox, Func<TuyChonKl, bool>>(c, doc));
            p.Controls.Add(c);
        }

        static void CotDanh(DataGridView g, string khoa, string ten)
        {
            DataGridViewCheckBoxColumn c = new DataGridViewCheckBoxColumn(); c.Name = khoa; c.HeaderText = ten; c.Width = 52; c.SortMode = DataGridViewColumnSortMode.NotSortable;
            g.Columns.Add(c);
        }

        void Sua(DataGridView g, Action<DataGridViewRow, string> viec)
        {
            g.CellEndEdit += delegate(object s, DataGridViewCellEventArgs e) { if (!dangNap) GiaoDien.An(delegate { viec(g.Rows[e.RowIndex], g.Columns[e.ColumnIndex].Name); }); };
        }

        /// Ô đánh dấu: ghi ngay khi bấm, không đợi rời ô.
        void Danh(DataGridView g, Action<DataGridViewRow, bool> viec)
        {
            g.CurrentCellDirtyStateChanged += delegate { if (g.IsCurrentCellDirty) g.CommitEdit(DataGridViewDataErrorContexts.Commit); };
            g.CellValueChanged += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (dangNap || e.RowIndex < 0 || g.Columns[e.ColumnIndex].Name != "bat") return;
                GiaoDien.An(delegate { viec(g.Rows[e.RowIndex], (bool)g.Rows[e.RowIndex].Cells["bat"].Value); });
            };
        }

        public override void Nap(PhienKl p)
        {
            BoDuLieu d = Lenh.KL_DuLieu();
            dangNap = true;
            try
            {
                foreach (KeyValuePair<CheckBox, Func<TuyChonKl, bool>> c in tuyChon) { c.Key.Enabled = p != null; c.Key.Checked = c.Value(p == null ? new TuyChonKl() : p.TuyChon); }
                NapSo(d); HienBo(d);
                gKhu.Rows.Clear(); gSuyRa.Rows.Clear(); gTach.Rows.Clear();
                if (p != null)
                {
                    DataGridViewRow r = gKhu.Rows[gKhu.Rows.Add("Cả công trình", "", "", So(p.TuyChon.CaoTuyen))];
                    r.Cells["tang"].ReadOnly = r.Cells["san"].ReadOnly = true;
                    foreach (KhuKl k in p.Khu) gKhu.Rows[gKhu.Rows.Add(k.Ten, k.SoTang.ToString(), So(k.CaoSan), So(k.CaoTuyen))].Tag = k;
                }
                foreach (IGrouping<string, QuyTacKl> n in d.QuyTac.GroupBy(q => q.Ma)) // LuuRieng ghi bật tắt theo Ma
                {
                    QuyTacKl q = n.First();
                    gSuyRa.Rows[gSuyRa.Rows.Add(q.Bat, CuaSoKhoiLuong.TenMa(d, q.Ra), (q.Soat ? "chỉ soát, không ra dòng: " : "") + string.Join("; ", n.Select(x => x.DienGiai).ToArray()), q.CanCu)].Tag = q.Ma;
                }
                foreach (GopTachKl t in d.GopTach)
                {
                    DataGridViewRow r = gTach.Rows[gTach.Rows.Add(t.MacDinhTach != (p != null && p.TuyChon.Tach.Contains(t.MaGop)), CuaSoKhoiLuong.TenMa(d, t.MaGop), string.Join(", ", t.MaTach.Select(m => d.Tim(m) == null ? m : d.Tim(m).Ten).ToArray()), t.LyDo)];
                    r.Tag = t; r.Cells["bat"].ReadOnly = p == null;
                }
            }
            finally { dangNap = false; }
        }

        static string So(double x) { return double.IsNaN(x) ? "" : SoVn.VietGon(x, 3); }

        void SuaKhu(DataGridViewRow r, string cot)
        {
            KhuKl k = r.Tag as KhuKl; TuyChonKl t = Cs.Phien.TuyChon; double x;
            double cu = cot == "tang" ? k.SoTang : cot == "san" ? k.CaoSan : k == null ? t.CaoTuyen : k.CaoTuyen;
            string v = CuaSoKhoiLuong.O(r, cot);
            if (v == So(cu)) return;
            r.Cells[cot].Value = So(cu);
            if (cot == "san") // đọc như dòng lệnh: "+3.600" trên bản vẽ là 3,6 m; hầm thì cao sàn âm
            {
                x = v == "" ? double.NaN : SoVn.DocSoCote(v.Replace('\u2212', '-'));
                if (v != "" && double.IsNaN(x)) { Cs.Bao("\"" + v + "\" không đọc được, ô này chỉ nhận một số theo m. Giữ số cũ.", true); return; }
            }
            else if (!Cs.DocSo(v, cot == "tang" ? "tầng" : "m", out x)) return;
            if (cot == "tang" && !(x >= 1 && x == Math.Floor(x) && x < 1000)) { Cs.Bao("Số tầng phải là số nguyên từ 1. Giữ số cũ.", true); return; }
            if (cot == "tang") k.SoTang = (int)x; else if (cot == "san") k.CaoSan = x; else if (k == null) t.CaoTuyen = x; else k.CaoTuyen = x;
            r.Cells[cot].Value = So(x);
            Cs.DaSuaSo("Đã sửa " + r.Cells["ten"].Value + ".");
        }

        void SuaSo(DataGridViewRow r, string cot)
        {
            BoDuLieu d = Lenh.KL_DuLieu(); QuyUocKl q = d.QuyUoc.First(y => y.Ma == (string)r.Tag);
            string v = CuaSoKhoiLuong.O(r, "tri"); double x, cu = q.Tri;
            if (v == So(cu)) return;
            r.Cells["tri"].Value = So(cu);
            if (!Cs.DocSo(v, q.Dvt, out x)) return;
            q.Tri = double.IsNaN(x) ? SoVe(d, q) : x;
            Luu(d, delegate { q.Tri = cu; });
            r.Cells["tri"].Value = So(q.Tri);
            ToSo(r, q); HienBo(d);
            Cs.DaSuaSo("Đã lưu " + q.Ten.ToLower() + " = " + So(q.Tri) + " " + q.Dvt + ".");
        }

        void BatQuyTac(DataGridViewRow r, bool bat)
        {
            BoDuLieu d = Lenh.KL_DuLieu(); List<QuyTacKl> ds = d.QuyTac.Where(q => q.Ma == (string)r.Tag).ToList();
            foreach (QuyTacKl q in ds) q.Bat = bat;
            Luu(d, delegate { foreach (QuyTacKl q in ds) q.Bat = !bat; BeginInvoke((Action)delegate { Nap(Cs.Phien); }); });
            Cs.DaSuaSo((bat ? "Đã bật: " : "Đã tắt: ") + r.Cells["ten"].Value + ".");
        }

        void DoiTach(DataGridViewRow r, bool tach)
        {
            GopTachKl t = (GopTachKl)r.Tag;
            if (tach == t.MacDinhTach) Cs.Phien.TuyChon.Tach.Remove(t.MaGop); else Cs.Phien.TuyChon.Tach.Add(t.MaGop);
            Cs.DaSuaSo((tach ? "Tách: " : "Gộp: ") + r.Cells["ten"].Value + ".");
        }

        /// Không ghi được file riêng thì trả số cũ rồi ném tiếp cho GiaoDien.An báo.
        static void Luu(BoDuLieu d, Action traLai)
        {
            try { d.LuuRieng(); }
            catch (Exception) { traLai(); throw; }
        }
    }
}
