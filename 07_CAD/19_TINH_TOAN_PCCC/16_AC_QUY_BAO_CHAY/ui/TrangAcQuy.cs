// Trang 16 · Ắc quy báo cháy của cửa sổ Tính toán PCCC: lưới thiết bị + lưới tham số AQ_* bên trái, kết quả bên phải; tính lại ngay sau mỗi ô sửa.
// Số liệu ở PhienAcQuy, lệnh PCCC_TT_ACQUY / PCCC_TT_ACQUY_BANG ở cad/LenhAcQuy.cs. C# 5.
using System;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC.TinhToan.AcQuy
{
    public class TrangAcQuy : UserControl, ITrangTinh
    {
        const int C_MA = 0, C_TEN = 1, C_SL = 2, C_BAO = 3, C_IQ = 4, C_IA = 5, C_HOI = 6;
        const string TIEU_DE = "TKPCCC — Ắc quy báo cháy";
        static readonly Color NEN_LOI = Color.FromArgb(255, 170, 170), NEN_THIEU = Color.FromArgb(255, 204, 153);

        readonly DataGridView g = GiaoDien.Bang();
        readonly LuoiThamSo luoi = new LuoiThamSo();
        readonly TextBox tomTat = new TextBox();
        readonly LuoiKetQua luoiKq = new LuoiKetQua();
        readonly string fileMd = CuaSoTinhToan.FileTriThuc("16");
        KqAcQuy kq;
        bool dangNap;     // đang dựng lại lưới: xoá hàng cũng bắn CellEndEdit, không được đọc lưới cũ đè lên số vừa quét
        bool banVeKhac;   // số liệu đang giữ không phải của bản vẽ đang mở

        public TrangAcQuy()
        {
            Dock = DockStyle.Fill;
            FlowLayoutPanel nut = new FlowLayoutPanel();
            nut.Dock = DockStyle.Top;
            nut.Height = 34;
            nut.WrapContents = false;
            Nut(nut, "Quét thiết bị", delegate { GiaoDien.GuiLenh("PCCC_TT_ACQUY ", "PCCC_TT_ACQUY", delegate { if (!IsDisposed) MoLai(); }); });
            Nut(nut, "Xoá dòng", XoaDong);
            Nut(nut, "Vẽ bảng", delegate { if (DuSo()) GiaoDien.GuiLenh("PCCC_TT_ACQUY_BANG ", null, null); });
            Nut(nut, "Thuyết minh", ThuyetMinh);
            Nut(nut, "?", delegate { CuaSoTroGiup.Mo(fileMd, null, PhienAcQuy.TEN); });

            g.AllowUserToAddRows = true;
            g.SelectionMode = DataGridViewSelectionMode.CellSelect;
            g.EditMode = DataGridViewEditMode.EditOnEnter;
            g.ShowCellToolTips = true;
            string[] ten = { "Mã", "Thiết bị", "SL", "Báo động", "Iq (µA/cái)", "Ia (mA/cái)" };
            int[] rong = { 90, 180, 40, 85, 85, 85 };
            for (int c = 0; c < ten.Length; c++)
            {
                DataGridViewTextBoxColumn cot = GiaoDien.Cot(ten[c], rong[c], c >= C_SL);
                cot.ReadOnly = c == C_MA;
                g.Columns.Add(cot);
            }
            g.Columns.Add(LuoiThamSo.CotHoi());
            g.Columns[C_TEN].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            g.Columns[C_TEN].MinimumWidth = 120;
            g.Columns[C_BAO].ToolTipText = "Số cái cùng báo động; trống = tất cả (toàn tải)";
            g.Columns[C_IQ].ToolTipText = "Dòng tĩnh một cái theo catalogue; không đáng kể thì gõ 0";
            g.Columns[C_IA].ToolTipText = "Cả dòng của một cái lúc báo cháy theo catalogue; không đáng kể thì gõ 0";
            g.CellEndEdit += delegate(object s, DataGridViewCellEventArgs e) { if (!dangNap) GiaoDien.An(delegate { SauSua(e.RowIndex, e.ColumnIndex); }); };
            g.CellContentClick += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == C_HOI) GiaoDien.An(delegate { LuoiThamSo.NutHoi(fileMd, PhienAcQuy.MA_LUOI[0], "Bảng thiết bị"); });
            };
            g.ColumnHeaderMouseClick += delegate(object s, DataGridViewCellMouseEventArgs e)
            {
                int i = e.ColumnIndex >= C_SL && e.ColumnIndex <= C_IA ? e.ColumnIndex - C_SL + 1 : 0; // MA_LUOI: bảng, rồi 4 cột số
                GiaoDien.An(delegate { LuoiThamSo.NutHoi(fileMd, PhienAcQuy.MA_LUOI[i], g.Columns[e.ColumnIndex].HeaderText); });
            };

            luoi.FileMd = fileMd;
            luoi.DaSua += delegate { Hien(); };

            tomTat.Multiline = true;
            tomTat.ReadOnly = true;
            tomTat.ScrollBars = ScrollBars.Vertical;
            tomTat.Dock = DockStyle.Top;
            tomTat.Height = 150;
            tomTat.Font = GiaoDien.Chu;

            SplitContainer trai = new SplitContainer(), chia = new SplitContainer();
            trai.Dock = chia.Dock = DockStyle.Fill;
            trai.Orientation = Orientation.Horizontal;
            trai.Panel1.Controls.Add(g);
            trai.Panel2.Controls.Add(luoi);
            chia.Panel1.Controls.Add(trai);
            chia.Panel2.Controls.Add(luoiKq);
            chia.Panel2.Controls.Add(tomTat);
            Controls.Add(chia);
            Controls.Add(nut);
            Load += delegate { if (chia.Width > 500) chia.SplitterDistance = chia.Width * 55 / 100; if (trai.Height > 300) trai.SplitterDistance = trai.Height * 45 / 100; };
        }

        static void Nut(FlowLayoutPanel p, string chu, Action viec)
        {
            Button b = new Button();
            b.Text = chu;
            b.AutoSize = true;
            b.Height = 28;
            b.Click += delegate { GiaoDien.An(viec); };
            p.Controls.Add(b);
        }

        public void MoLai()
        {
            dangNap = true;
            try
            {
                if (g.IsCurrentCellInEditMode) g.CancelEdit();
                g.Rows.Clear();
                foreach (TbAcQuy t in PhienAcQuy.Tb) g.Rows.Add(t.O());
                foreach (DataGridViewRow r in g.Rows) ToMau(r);
            }
            finally { dangNap = false; }
            luoi.Nap(PhienAcQuy.DamBaoThamSo());
            Hien();
        }

        static string O(DataGridViewRow r, int c) { return Convert.ToString(r.Cells[c].Value ?? "").Trim(); }

        void SauSua(int dong, int cot)
        {
            DataGridViewRow r = g.Rows[dong];
            if (O(r, cot) == (dong < PhienAcQuy.Tb.Count ? PhienAcQuy.Tb[dong].O()[cot] : "")) return; // EditOnEnter: chỉ bấm qua ô cũng tới đây
            ToMau(r);
            string ma = O(r, C_MA);
            if (ma.Length > 0 && (cot == C_IQ || cot == C_IA) && r.Cells[cot].Style.BackColor != NEN_LOI)
                CaiDat.Luu((cot == C_IQ ? PhienAcQuy.KHOA_IQ : PhienAcQuy.KHOA_IA) + ma, O(r, cot));
            PhienAcQuy.LuuY.Clear(); // lưu ý của lần quét: người dùng đã sửa lưới thì hết việc
            DocLuoi();
        }

        void XoaDong()
        {
            DataGridViewRow r = g.CurrentRow;
            if (r == null || r.IsNewRow) return;
            dangNap = true;
            try { g.Rows.Remove(r); }
            finally { dangNap = false; }
            DocLuoi();
        }

        static TbAcQuy Doc(DataGridViewRow r)
        {
            TbAcQuy t = new TbAcQuy();
            t.Ma = O(r, C_MA); t.Ten = O(r, C_TEN); t.Sl = O(r, C_SL); t.SlBao = O(r, C_BAO); t.Iq = O(r, C_IQ); t.Ia = O(r, C_IA);
            return t;
        }

        // Ô thiếu nền cam, ô sai nền đỏ + lý do; dòng trống để yên, dòng số lượng 0 (không tính) không đòi dòng điện.
        static void ToMau(DataGridViewRow r)
        {
            double x, n;
            bool trong = r.IsNewRow || Doc(r).Trong(), khongTinh = PhienAcQuy.DocSl(O(r, C_SL), out n) == "" && n == 0;
            for (int c = C_SL; c <= C_IA; c++)
            {
                string v = O(r, c), loi = "";
                if (!trong && !(c == C_BAO && v.Length == 0) && !(khongTinh && c > C_SL)) loi = c == C_IQ ? PhienAcQuy.DocIq(v, out x) : c == C_IA ? PhienAcQuy.DocIa(v, out x) : PhienAcQuy.DocSl(v, out x);
                if (c == C_BAO && loi.Length == 0 && v.Length > 0 && PhienAcQuy.DocSl(v, out x) == "" && x > n) loi = "lớn hơn số lượng";
                r.Cells[c].Style.BackColor = loi.Length == 0 ? Color.Empty : v.Length == 0 ? NEN_THIEU : NEN_LOI;
                r.Cells[c].Style.ForeColor = loi.Length == 0 ? Color.Empty : Color.Black;
                r.Cells[c].ToolTipText = loi;
            }
        }

        void DocLuoi()
        {
            PhienAcQuy.Tb.Clear();
            foreach (DataGridViewRow r in g.Rows) if (!r.IsNewRow) PhienAcQuy.Tb.Add(Doc(r));
            Hien();
        }

        void Hien()
        {
            if (!BanQuyen.ChoChay()) { kq = null; tomTat.Text = "Bản quyền TKPCCC chưa hợp lệ: chạy PCCC_BANQUYEN."; luoiKq.Nap(null, null); return; }
            StringBuilder sb = new StringBuilder(), luuY = new StringBuilder();
            foreach (string s in PhienAcQuy.LuuY) luuY.Append("\r\nLưu ý: ").Append(s);
            Autodesk.AutoCAD.ApplicationServices.Document doc = AcApp.DocumentManager.MdiActiveDocument;
            banVeKhac = doc != null && !Lenh.TT_AcQuyCungBanVe(doc); // trước Tinh(): bản vẽ vừa lưu tên khác thì tên, thư mục kết quả của phiên đổi theo
            if (banVeKhac) sb.Append("SỐ LIỆU CỦA BẢN VẼ KHÁC (").Append(PhienAcQuy.BanVe).Append("): bấm Quét thiết bị.\r\n");
            kq = PhienAcQuy.Tinh();
            if (kq.So == null)
            {
                sb.Append("Chưa tính được, còn thiếu (ô cam: lấy ở catalogue, không đáng kể thì gõ 0) hoặc sai (ô đỏ).").Append(luuY);
                foreach (string l in kq.Loi) sb.Append("\r\n  • ").Append(l);
                tomTat.ForeColor = Color.DarkRed;
                luoiKq.Nap(null, null);
            }
            else
            {
                MucDat kl = kq.So.KetLuan();
                sb.Append(SoTinh.ChuMuc(kl)).Append("\r\n");
                sb.Append("C20 = ").Append(SoVn.VietGon(kq.C20, 4)).Append(" Ah: chọn ắc quy ≥ ").Append(SoVn.VietGon(kq.CanC, 2)).Append(" Ah\r\n");
                sb.Append("IQ = ").Append(SoVn.VietGon(kq.Iq, 3)).Append(" A;  IA = ").Append(SoVn.VietGon(kq.Ia, 3)).Append(" A\r\n");
                sb.Append("Dòng nạp IC ≥ ").Append(SoVn.VietGon(kq.CanNap, 3)).Append(" A;  nguồn chính IPSE ≥ ").Append(SoVn.VietGon(kq.CanNguon, 3)).Append(" A");
                foreach (PhepKiem p in kq.So.Kiem)
                    if (p.Muc == MucDat.KhongDat || p.Muc == MucDat.CanhBao)
                        sb.Append("\r\n  • ").Append(p.Ten).Append(": ").Append(p.GiaTri).Append(" (cần ").Append(p.DieuKien).Append("). ").Append(p.GhiChu);
                tomTat.ForeColor = kl == MucDat.KhongDat ? Color.DarkRed : GiaoDien.ChuDam;
                sb.Append(luuY);
                luoiKq.Nap(kq.So.Bang, kq.So.Kiem);
            }
            tomTat.Text = sb.ToString();
        }

        bool DuSo()
        {
            Hien(); // bản vẽ có thể vừa lưu tên khác, hoặc vừa sang bản vẽ khác
            if (kq != null && kq.So != null && !banVeKhac) return true;
            MessageBox.Show(kq != null && kq.So != null ? "Số liệu quét từ bản vẽ khác (" + PhienAcQuy.BanVe + "): bấm Quét thiết bị trước." : "Chưa đủ số liệu: nhập các ô cam, đỏ trước.", TIEU_DE);
            return false;
        }

        void ThuyetMinh()
        {
            if (!DuSo()) return;
            string f = PhienAcQuy.GhiThuyetMinh(kq, PhienAcQuy.ThuMucKq);
            try { Process.Start(f); }
            catch (Exception ex) { MessageBox.Show("Đã ghi " + f + " nhưng không mở được trình duyệt: " + ex.Message, TIEU_DE); }
        }
    }
}
