// Trang "Hút khói" của cửa sổ Tính toán PCCC (phép tính 13): thẻ Số liệu + Kết quả của hệ đang mở, thẻ Vùng tự động (ô công trình, lưới vùng của lượt tự động). Tính lại ngay sau mỗi ô sửa.
// Số liệu ở PhienHutKhoi, lệnh ở cad/LenhHutKhoi.cs, cad/TuDongHk.cs. C# 5.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC.TinhToan.HutKhoi
{
    public class TrangHutKhoi : UserControl, ITrangTinh
    {
        const string TIEU_DE = "TKPCCC — Hút khói", N_QUET = "1 Quét mặt bằng", N_DE_XUAT = "2 Đề xuất tuyến", N_TUYEN = "3 Quét lại tuyến", N_VE = "4 Vẽ kết quả", N_TU_DONG = "Tự động từ vùng";
        static readonly Color NEN_DAT = Color.FromArgb(198, 239, 206), NEN_CB = Color.FromArgb(255, 235, 156), NEN_LOI = Color.FromArgb(255, 199, 206);

        readonly LuoiThamSo luoi = new LuoiThamSo();
        readonly DataGridView g;                     // lưới bên trong luoi
        readonly LuoiKetQua luoiKq = new LuoiKetQua();
        readonly LuoiThamSo luoiCt = new LuoiThamSo();   // ô công trình của lượt tự động
        readonly DataGridView gVung = GiaoDien.Bang();
        readonly ComboBox heChon = new ComboBox();
        readonly TabControl the = new TabControl();
        readonly Label mucKl = new Label();
        readonly Label[] soChinh = new Label[5];     // Q, H cần, H chọn, ống xả dài nhất, động cơ
        readonly TextBox cau = new TextBox();
        readonly string fileMd = CuaSoTinhToan.FileTriThuc(Hk.MA);
        KqHk kq;
        bool banVeKhac, daChuyenThe, dangNap;
        List<ThamSo> daNap = new List<ThamSo>();     // các ô đang nằm trong luoi

        public TrangHutKhoi()
        {
            Dock = DockStyle.Fill;
            heChon.DropDownStyle = ComboBoxStyle.DropDownList;
            heChon.BackColor = GiaoDien.The; heChon.ForeColor = GiaoDien.ChuDam; heChon.FlatStyle = FlatStyle.Flat;
            heChon.Width = 130; heChon.Margin = new Padding(3, 5, 3, 3);
            heChon.SelectedIndexChanged += delegate { if (!dangNap) GiaoDien.An(DoiHe); };
            FlowLayoutPanel nut = CuaSoTinhToan.Dai(
                Nut(N_TU_DONG, delegate { GuiLenh("PCCC_TT_HK_TUDONG"); }),
                heChon,
                Nut(N_QUET, delegate { GuiLenh("PCCC_TT_HUTKHOI"); }),
                Nut(N_DE_XUAT, delegate { if (Du(true, false)) GuiLenh("PCCC_TT_HK_DEXUAT"); }),
                Nut(N_TUYEN, delegate { GuiLenh("PCCC_TT_HK_TUYEN"); }),
                Nut(N_VE, delegate { if (Du(false, false)) GuiLenh("PCCC_TT_HK_VE"); }),
                Nut("Thuyết minh", ThuyetMinh),
                Nut("Excel", Excel),
                Nut("Thay block", ThayBlock),
                Nut("?", delegate { CuaSoTroGiup.Mo(fileMd, null, Hk.TEN); }));

            FlowLayoutPanel tomTat = CuaSoTinhToan.Dai(mucKl);
            mucKl.AutoSize = true; mucKl.Font = GiaoDien.Dam; mucKl.ForeColor = Color.Black; mucKl.Padding = new Padding(6, 4, 6, 4); mucKl.Margin = new Padding(3);
            for (int i = 0; i < soChinh.Length; i++)
            {
                Label l = soChinh[i] = new Label();
                l.AutoSize = true; l.Font = GiaoDien.Dam; l.Padding = new Padding(4); l.Margin = new Padding(3);
                tomTat.Controls.Add(l);
            }

            cau.Multiline = cau.ReadOnly = true;
            cau.ScrollBars = ScrollBars.Vertical;
            cau.Dock = DockStyle.Top;
            cau.Font = GiaoDien.Chu;
            cau.BackColor = GiaoDien.The; cau.ForeColor = GiaoDien.ChuDam;

            Label thamKhao = new Label();
            thamKhao.Text = Hk.THAM_KHAO;
            thamKhao.Dock = DockStyle.Top;
            thamKhao.Padding = new Padding(4, 3, 4, 3);

            the.Dock = DockStyle.Fill;
            foreach (Control c in new Control[] { luoi, luoiKq })
            {
                TabPage p = CuaSoTinhToan.The(c == luoi ? "Số liệu" : "Kết quả");
                p.Controls.Add(c);
                the.TabPages.Add(p);
            }
            TabPage tuDong = CuaSoTinhToan.The("Vùng tự động");
            tuDong.Controls.Add(TheVung());
            the.TabPages.Add(tuDong);
            g = (DataGridView)luoi.Controls[0];
            g.Columns[0].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            g.Columns[3].Width = 65; g.Columns[4].Width = 75;
            luoi.FileMd = fileMd;
            luoi.DaSua += delegate(ThamSo t)
            {
                if (t.Ma == "HK_VLOAI" || t.Ma == "HK_VTEN" || t.Ma == "HK_GOP") NapLuoi();
                Hien();
            };
            Resize += delegate
            {
                cau.Height = Math.Max(56, Math.Min(110, Height / 7));   // cửa sổ thấp: chừa chỗ cho lưới
                thamKhao.Height = TextRenderer.MeasureText(thamKhao.Text, thamKhao.Font, new Size(Math.Max(50, Width - 8), 0), TextFormatFlags.WordBreak).Height + 6;
                bool hep = Width < 800;                                 // cửa sổ hẹp: bỏ cột Ký hiệu để mục hộp chọn và tên ô còn đọc được
                g.Columns[1].Visible = !hep;
                g.Columns[2].Width = hep ? 200 : 310;
            };
            Controls.AddRange(new Control[] { the, thamKhao, cau, tomTat, nut });
        }

        static Button Nut(string chu, Action viec)
        {
            Button b = new Button();
            b.Text = chu;
            b.AutoSize = true;
            b.Height = 28;
            b.Click += delegate { GiaoDien.An(viec); };
            return b;
        }

        public void MoLai() { NapLuoi(); NapTuDong(); Hien(); }

        // ---------- lượt tự động ----------

        Control TheVung()
        {
            Label huong = new Label();
            huong.Text = "Đổi ô công trình, bật tắt cột Hút rồi bấm " + N_TU_DONG + ", Enter = cửa sổ lần trước. Ô đã gõ, quạt và tuyến bạn đã sửa được giữ.";
            huong.AutoEllipsis = true; huong.Dock = DockStyle.Fill; huong.TextAlign = ContentAlignment.MiddleLeft;
            luoiCt.FileMd = fileMd;
            ((DataGridView)luoiCt.Controls[0]).Columns[1].Visible = false;  // ô công trình không có ký hiệu; chừa chỗ cho mục hộp chọn
            ((DataGridView)luoiCt.Controls[0]).Columns[2].Width = 230;
            string[] cot = { "Vùng", "Tầng", "m²", "Loại", "Hút", "Lý do", "Xem lại" };
            int[] rong = { 130, 50, 65, 150, 40, 200, 170 };
            for (int i = 0; i < cot.Length; i++)
            {
                DataGridViewColumn c = i == 4 ? new DataGridViewCheckBoxColumn { HeaderText = cot[i], Width = rong[i], SortMode = DataGridViewColumnSortMode.NotSortable } : (DataGridViewColumn)GiaoDien.Cot(cot[i], rong[i], i == 1 || i == 2);
                c.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                gVung.Columns.Add(c);
            }
            gVung.Columns[5].AutoSizeMode = gVung.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            gVung.Columns[5].MinimumWidth = 160; gVung.Columns[6].MinimumWidth = 120;
            gVung.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            gVung.CurrentCellDirtyStateChanged += delegate { if (gVung.IsCurrentCellDirty) gVung.CommitEdit(DataGridViewDataErrorContexts.Commit); };
            gVung.CellValueChanged += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (dangNap || e.RowIndex < 0 || e.ColumnIndex != 4) return;
                VungTd v = (VungTd)gVung.Rows[e.RowIndex].Tag;
                v.Bat = (bool)gVung.Rows[e.RowIndex].Cells[4].Value;
                ThamSo t = Hk.Tim(v.V.Ts, "HK_VHUT");                   // ô này không hiện ở thẻ Số liệu
                t.GiaTri = t.LuaChon[v.Bat ? 1 : 2]; t.Nguon = NguonSo.Nhap;
                gVung.Rows[e.RowIndex].Cells[6].Value = "Bạn vừa đổi: bấm " + N_TU_DONG + " để áp dụng.";
            };
            TableLayoutPanel b = new TableLayoutPanel();
            b.Dock = DockStyle.Fill; b.ColumnCount = 1; b.RowCount = 3;
            b.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); b.RowStyles.Add(new RowStyle(SizeType.Percent, 40)); b.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            b.Controls.Add(huong, 0, 0); b.Controls.Add(luoiCt, 0, 1); b.Controls.Add(gVung, 0, 2);
            return b;
        }

        void NapTuDong()
        {
            dangNap = true;
            try
            {
                heChon.Items.Clear();
                heChon.Items.AddRange(Lenh.TT_HkDsHe().ToArray());
                string dang = PhienHutKhoi.Vung.Count == 0 ? null : PhienHutKhoi.TenHe(); // phiên trống: để trống, chọn hệ nào cũng mở được
                heChon.Visible = heChon.Items.Count > 1 || (heChon.Items.Count == 1 && !heChon.Items[0].Equals(dang));
                heChon.SelectedItem = dang;                             // hệ chưa lưu: để trống
                luoiCt.Nap(Lenh.TT_HkCongTrinh());
                gVung.Rows.Clear();
                foreach (VungTd v in Lenh.TT_HkVungTd)
                {
                    int i = gVung.Rows.Add(v.Ten, v.Tang < 0 ? "Hầm " + -v.Tang : v.Tang.ToString(), SoVn.Viet(v.V.A, 1), Hk.LOAI_VUNG[v.Loai], v.Bat, v.Dieu + ": " + v.LyDo, v.XemLai);
                    gVung.Rows[i].Tag = v;
                }
            }
            finally { dangNap = false; }
        }

        void DoiHe()
        {
            Lenh.TT_HkMoHe((string)heChon.SelectedItem);
            MoLai();
        }

        void ThayBlock()
        {
            if (AcApp.DocumentManager.MdiActiveDocument == null) { Bao("Chưa mở bản vẽ nào trong AutoCAD: mở bản vẽ rồi bấm lại."); return; }
            string lenh;
            using (BangThayBlockHk b = new BangThayBlockHk()) { b.ShowDialog(FindForm()); lenh = b.LenhChon; }
            if (lenh != null) GuiLenh(lenh);
        }

        void NapLuoi()
        {
            int dau = g.FirstDisplayedScrollingRowIndex;
            luoi.Nap(daNap = PhienHutKhoi.DsHien());
            foreach (DataGridViewRow r in g.Rows) { DataGridViewComboBoxCell o = r.Cells[2] as DataGridViewComboBoxCell; if (o != null) o.DropDownWidth = 330; }
            if (dau > 0 && dau < g.Rows.Count) g.FirstDisplayedScrollingRowIndex = dau;   // đang sửa vùng 3 thì vẫn thấy vùng 3
        }

        /// Cất cửa sổ (che gần hết bản vẽ), gửi lệnh; lệnh xong hoặc huỷ thì hiện lại, nạp số mới.
        void GuiLenh(string lenh)
        {
            if (AcApp.DocumentManager.MdiActiveDocument == null) { Bao("Chưa mở bản vẽ nào trong AutoCAD: mở bản vẽ rồi bấm lại."); return; }
            Form f = FindForm();
            if (f != null) f.Hide();
            GiaoDien.GuiLenh(lenh + " ", lenh.Split(' ')[0], delegate
            {
                if (f != null && !f.IsDisposed) { f.Show(); f.Activate(); }
                if (!IsDisposed) MoLai();
            });
        }

        void Hien()
        {
            List<string> d = new List<string>();
            foreach (Label l in soChinh) l.Text = "";
            if (!BanQuyen.ChoChay()) { kq = null; Muc("Chưa có bản quyền", NEN_LOI); cau.Text = "Bản quyền TKPCCC chưa hợp lệ: chạy PCCC_BANQUYEN."; luoiKq.Nap(null, null); return; }
            List<ThamSo> oMoi = PhienHutKhoi.DsHien();
            bool thay = oMoi.Count != daNap.Count || !oMoi.TrueForAll(daNap.Contains); // spec, lệnh gõ tay vừa thay ô lúc trang đang mở
            if (thay) { NapLuoi(); NapTuDong(); }
            Autodesk.AutoCAD.ApplicationServices.Document doc = AcApp.DocumentManager.MdiActiveDocument;
            banVeKhac = doc != null && !Lenh.TT_HkCungBanVe(doc);       // trước Tinh(): bản vẽ vừa lưu tên khác thì tên của phiên đổi theo
            if (banVeKhac) d.Add("SỐ LIỆU CỦA BẢN VẼ KHÁC (" + PhienHutKhoi.BanVe + "): quét ở bản vẽ đang mở thì số đã gõ của bản vẽ kia mất. Đã có hệ máy vẽ tự động thì bấm " + N_TU_DONG + ", chưa có thì bấm " + N_QUET + ".");
            kq = PhienHutKhoi.Tinh();
            d.AddRange(CauLoi());

            if (d.Count > 0) Muc(double.IsNaN(kq.QQuat) ? "CHƯA TÍNH ĐƯỢC" : banVeKhac ? "BẢN VẼ KHÁC" : "TUYẾN CÓ LỖI", NEN_LOI);
            else if (kq.Dong == null)
            {
                Muc("CÓ LƯU LƯỢNG, CHƯA CÓ TUYẾN ỐNG", NEN_CB);
                d.Add("Việc kế: " + (PhienHutKhoi.Vung.Count == 0 ? "" : "bấm " + N_DE_XUAT + " để máy vẽ thử, hoặc ") + "tự vẽ tim ống và miệng hút trên bản vẽ rồi bấm " + N_TUYEN + ".");
            }
            else { MucDat m = kq.So.KetLuan(); Muc(TrinhBayHk.KetLuan(kq), m == MucDat.Dat ? NEN_DAT : m == MucDat.CanhBao ? NEN_CB : NEN_LOI); }

            if (!double.IsNaN(kq.QQuat)) soChinh[0].Text = "Q " + SoVn.Viet(kq.QQuat, 0) + " m³/h";
            if (kq.Dong != null)
            {
                soChinh[1].Text = "H cần " + SoVn.Viet(Math.Ceiling(kq.HCan * 10 - 1e-6) / 10, 1) + " Pa";
                soChinh[2].Text = (Hk.Chu(kq.Ts, "HK_H").Length > 0 ? "chọn " : "gợi ý ") + SoVn.VietGon(kq.HChon, 1) + " Pa";
                soChinh[3].Text = "ống xả dài nhất " + SoVn.Viet(kq.XaIn(), 1) + " m";
                soChinh[4].Text = "động cơ ≥ " + SoVn.Viet(kq.Kw, 2) + " kW";
            }
            foreach (Label l in soChinh) l.Visible = l.Text.Length > 0;

            foreach (PhepKiem p in kq.So.Kiem)
                if (p.Muc == MucDat.KhongDat || p.Muc == MucDat.CanhBao)
                    d.Add(SoTinh.ChuMuc(p.Muc) + " · " + p.Ten + ": " + p.GiaTri + " (cần " + p.DieuKien + "). " + p.GhiChu);
            string kichBan = TrinhBayHk.CauKichBan(kq);
            if (kichBan.Length > 0) d.Add(kichBan + ".");
            if (kq.Tuyen != null) foreach (string s in kq.Tuyen.LuuY) d.Add("Tuyến: " + s + ".");
            foreach (string s in PhienHutKhoi.LuuY) d.Add("Lưu ý: " + s);
            if (Lenh.TT_HkTin != "") d.Insert(0, Lenh.TT_HkTin);
            if (thay) d.Insert(0, "Một lượt chạy khác vừa thay số liệu: trang đã nạp lại. Số vừa gõ không còn trong bảng thì gõ lại.");
            cau.Text = d.Count == 0 ? "" : "• " + string.Join("\r\n• ", d.ToArray());

            NapKetQua();
            if (kq.Dong != null && !daChuyenThe) { daChuyenThe = true; the.SelectedIndex = 1; }
        }

        void NapKetQua()
        {
            if (double.IsNaN(kq.QQuat)) { luoiKq.Nap(null, null); return; }
            List<BangKq> bang = TrinhBayHk.Bang(kq, true);
            foreach (BangKq b in bang)                                  // dòng Kết luận đã ở đầu trang; để lại thì chữ dài của nó nới rộng cột số
                for (int i = b.Hang.Count - 1; i >= 0; i--) if (b.Hang[i].Length < b.Cot.Length) { b.Hang.RemoveAt(i); b.MucHang.RemoveAt(i); }
            luoiKq.Nap(bang, kq.So.Kiem);
            foreach (TabPage p in ((TabControl)luoiKq.Controls[0]).TabPages)
            {
                DataGridView o = (DataGridView)p.Controls[0];
                foreach (DataGridViewColumn c in o.Columns) if (c.HeaderText.Contains("\n")) o.ColumnHeadersHeight = 2 * GiaoDien.Dam.Height + 10;
                if (o.Columns.Count > 15) o.Columns[1].Frozen = true;   // bảng cột áp: cuộn tới ΔP vẫn thấy tên dòng
            }
        }

        void Muc(string chu, Color nen) { mucKl.Text = chu; mucKl.BackColor = nen; }

        /// Lỗi của lần tính, kèm việc phải làm.
        List<string> CauLoi()
        {
            List<string> d = new List<string>();
            d.AddRange(kq.Loi);
            if (kq.Tuyen == null) return d;
            for (int i = 0; i < kq.Tuyen.Loi.Count; i++) d.Add("Lỗi " + (i + 1) + ": " + PhienHutKhoi.Cau(kq.Tuyen.Loi[i].Chu));
            if (kq.Tuyen.Loi.Count > 0) d.Add("Chỗ sai được khoanh đỏ trên bản vẽ (chưa thấy thì bấm " + N_VE + "): sửa ở đó rồi bấm " + N_TUYEN + ".");
            else if (d.Count > 0) d.Add("Sửa trên bản vẽ rồi bấm " + N_TUYEN + ".");
            return d;
        }

        /// Đủ số để làm tiếp chưa; chưa thì nói thiếu gì. tuyenDung: tuyến (nếu có) phải hết lỗi.
        bool Du(bool canVung, bool tuyenDung)
        {
            Hien();                                                     // bản vẽ có thể vừa lưu tên khác, hoặc vừa sang bản vẽ khác
            string s = kq == null ? cau.Text
                : banVeKhac ? "Số liệu quét từ bản vẽ khác (" + PhienHutKhoi.BanVe + "). Bản vẽ này đã có hệ máy vẽ tự động thì bấm " + N_TU_DONG + ", chưa có thì bấm " + N_QUET + "."
                : double.IsNaN(kq.QQuat) || (tuyenDung && CauLoi().Count > 0) ? string.Join("\n", CauLoi().ToArray())
                : canVung && PhienHutKhoi.Vung.Count == 0 ? "Chưa có vùng hút khói: bấm " + N_QUET + ", chọn vùng rồi mới đề xuất tuyến." : "";
            if (s.Length > 0) Bao(s);
            return s.Length == 0;
        }

        static void Bao(string s) { MessageBox.Show(s, TIEU_DE); }

        /// Hồ sơ mang tên "lưu lượng và cột áp": chưa có cột áp thì chưa ghi.
        bool CoBang()
        {
            if (!Du(false, true)) return false;
            if (kq.Dong == null) Bao("Chưa có tuyến ống nên chưa có bảng cột áp: bấm " + N_DE_XUAT + " hoặc " + N_TUYEN + " trước.");
            return kq.Dong != null;
        }

        void ThuyetMinh()
        {
            if (CoBang()) Mo(PhienHutKhoi.GhiThuyetMinh(kq), false);
        }

        void Excel()
        {
            if (CoBang()) Mo(PhienHutKhoi.GhiExcel(kq), true);
        }

        /// trongThuMuc: mở thư mục, chọn sẵn file.
        static void Mo(string f, bool trongThuMuc)
        {
            try { if (trongThuMuc) Process.Start("explorer.exe", "/select,\"" + f + "\""); else Process.Start(f); }
            catch (Exception ex) { Bao("Đã ghi " + f + " nhưng không mở được: " + ex.Message); }
        }
    }
}
