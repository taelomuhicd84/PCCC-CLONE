// Trang 17 · Độ rọi đèn sự cố, exit của cửa sổ Tính toán PCCC: lưới loại đèn, lưới phòng (kết quả tô màu), lưới tham số; tóm tắt, bảng kết quả, bản đồ màu. Tính lại ngay sau mỗi ô sửa.
// Số liệu ở PhienDoRoi, mẫu đèn ở ThuVienDen, bản đồ ở BanDoDr, lệnh PCCC_TT_DOROI / PCCC_TT_DOROI_VE ở cad/. C# 5.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using TKPCCC.TinhToan.MoPhong;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC.TinhToan.DoRoi
{
    public class TrangDoRoi : UserControl, ITrangTinh
    {
        const string TIEU_DE = "TKPCCC — Độ rọi đèn sự cố", N_QUET = "Quét bản vẽ", N_DE_XUAT = "Đề xuất thêm đèn", N_BO = "Bỏ đề xuất", N_VE = "Vẽ kết quả";
        const int D_MA = 0, D_TEN = 1, D_PHI = 2, D_BETA = 3, D_I0 = 4, D_BANG = 5, D_CAO = 6, D_HOI = 7;                                    // D_MA..D_CAO: thứ tự LoaiDen.O()
        const int P_TEN = 0, P_LOAI = 1, P_MUC = 2, P_RONG = 3, P_DEN = 4, P_TB = 5, P_MIN = 6, P_LYDO = 7, P_HOI = 8;
        static readonly Color NEN_LOI = Color.FromArgb(255, 170, 170), NEN_THIEU = Color.FromArgb(255, 204, 153), NEN_MAY = Color.FromArgb(207, 226, 255),
            NEN_DAT = Color.FromArgb(198, 239, 206), NEN_CB = Color.FromArgb(255, 235, 156), NEN_KD = Color.FromArgb(255, 199, 206);

        readonly DataGridView gDen = GiaoDien.Bang(), gPhong = GiaoDien.Bang();
        readonly LuoiThamSo luoi = new LuoiThamSo();
        readonly LuoiKetQua luoiKq = new LuoiKetQua();
        readonly TextBox tomTat = new TextBox();
        readonly KhungAnhDr khungAnh = new KhungAnhDr();
        readonly ComboBox matBang = new ComboBox();
        readonly Panel pDen = new Panel();
        readonly TabControl theTrai = new TabControl(), thePhai = new TabControl();
        readonly TabPage tDen = CuaSoTinhToan.The("Loại đèn"), tPhong = CuaSoTinhToan.The("Phòng"), tTs = CuaSoTinhToan.The("Tham số"), tKq = CuaSoTinhToan.The("Kết quả"), tBanDo = CuaSoTinhToan.The("Bản đồ màu");
        readonly SplitContainer chia = new SplitContainer();
        readonly Button bBo;
        readonly string fileMd = CuaSoTinhToan.FileTriThuc("17");
        KqDoRoi kq;
        List<BanDoMp> banDo;     // null = số vừa đổi, chưa dựng lại
        bool dangNap;            // đang dựng lưới: không phải người dùng sửa
        bool banVeKhac;          // số liệu đang giữ không phải của bản vẽ đang mở
        bool deXuatCu;           // đã sửa số sau lần đề xuất
        bool? hep;

        public TrangDoRoi()
        {
            Dock = DockStyle.Fill;
            FlowLayoutPanel nut = CuaSoTinhToan.Dai(
                Nut(N_QUET, delegate { GuiLenh("PCCC_TT_DOROI"); }),
                Nut(N_DE_XUAT, DeXuat),
                bBo = Nut(N_BO, delegate { PhienDoRoi.BoDeXuat(); Hien(); }),
                Nut(N_VE, delegate { if (DuSo()) GuiLenh("PCCC_TT_DOROI_VE"); }),
                Nut("Thuyết minh", ThuyetMinh),
                Nut("?", delegate { CuaSoTroGiup.Mo(fileMd, null, PhienDoRoi.TEN); }));

            Cot(gDen, D_MA, "Mã", 84, true); CotChon(gDen, "Mẫu đèn", 130); Cot(gDen, D_PHI, "Φ (lm)", 54, false); Cot(gDen, D_BETA, "β (°)", 48, false); Cot(gDen, D_I0, "I0 (cd)", 54, false); Cot(gDen, D_BANG, "Bảng I(θ)", 60, false); Cot(gDen, D_CAO, "Cao (m)", 58, false);
            gDen.Columns[D_TEN].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            gDen.Columns[D_TEN].ToolTipText = "Chọn mẫu của hãng: máy điền số hãng công bố, số nào hãng không ghi thì để trống";
            gDen.Columns[D_PHI].ToolTipText = "Quang thông ở chế độ sự cố, theo catalogue";
            gDen.Columns[D_BETA].ToolTipText = "Góc chùm: góc giữa hai phía mà cường độ còn một nửa";
            gDen.Columns[D_I0].ToolTipText = "Cường độ ngay dưới đèn, chế độ sự cố. Có I0 thì không cần Φ";
            gDen.Columns[D_BANG].ToolTipText = "Bảng cường độ của hãng, góc : cd, vd 0:120; 30:100; 60:40. Có bảng thì không cần Φ, β, I0";
            Cot(gPhong, P_TEN, "Phòng", 122, true); CotChon(gPhong, "Loại", 126); Cot(gPhong, P_MUC, "Kết luận", 90, true); Cot(gPhong, P_RONG, "Rộng (m)", 50, false); Cot(gPhong, P_DEN, "Đèn", 46, true); Cot(gPhong, P_TB, "TB (lux)", 46, true); Cot(gPhong, P_MIN, "Min (lux)", 46, true); Cot(gPhong, P_LYDO, "Máy xếp loại vì", 260, true);
            gPhong.Columns[P_TEN].Frozen = true;
            gPhong.Columns[P_LOAI].ToolTipText = "Nền xanh = máy chọn; sửa được";
            gPhong.Columns[P_RONG].ToolTipText = "Bề rộng đường thoát nạn. Nền xanh = đo từ bản vẽ; xoá trống = trả về số đo";
            gPhong.Columns[P_DEN].ToolTipText = "Đèn có trên bản vẽ + đèn đề xuất";
            gPhong.Columns[P_TB].ToolTipText = "Đường thoát nạn: trung bình dọc tim (đường chia dải: của dải thấp nhất). Khoảng trống: trung bình vùng lõi";
            Noi(gDen, D_HOI, PhienDoRoi.MA_LUOI, new int[] { 0, 0, 1, 2, 3, 4, 5, 0 }, SuaDen);
            Noi(gPhong, P_HOI, PhienDoRoi.MA_LUOI, new int[] { 6, 7, 6, 8, 6, 6, 6, 7, 6 }, SuaPhong);
            gPhong.Columns[P_HOI].DisplayIndex = P_LYDO; // chữ dài nằm cuối, nút ? khỏi phải cuộn mới thấy

            luoi.FileMd = fileMd;
            DataGridView gTs = (DataGridView)luoi.Controls[0];
            gTs.Columns[0].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            gTs.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            luoi.DaSua += delegate { deXuatCu = true; Lenh.TT_DrTin = ""; Hien(); };

            Label huong = new Label();
            huong.Text = "Loại đèn: chọn mẫu hoặc gõ số ở chế độ sự cố. Cần Φ + β, hoặc I0 + β, hoặc bảng I(θ).";
            huong.Dock = DockStyle.Top; huong.Height = 20; huong.AutoEllipsis = true;
            pDen.Controls.Add(gDen); pDen.Controls.Add(huong);

            tomTat.Multiline = tomTat.ReadOnly = true;
            tomTat.ScrollBars = ScrollBars.Vertical;
            tomTat.Dock = DockStyle.Top;
            tomTat.Font = GiaoDien.Chu;
            tomTat.BackColor = GiaoDien.The; tomTat.ForeColor = GiaoDien.ChuDam;

            matBang.DropDownStyle = ComboBoxStyle.DropDownList; matBang.FlatStyle = FlatStyle.Flat; matBang.Width = 170; matBang.Margin = new Padding(3, 5, 3, 3);
            matBang.BackColor = GiaoDien.The; matBang.ForeColor = GiaoDien.ChuDam;
            matBang.SelectedIndexChanged += delegate { if (!dangNap) GiaoDien.An(delegate { VeAnh(true); }); };
            tBanDo.Controls.Add(khungAnh);
            tBanDo.Controls.Add(CuaSoTinhToan.Dai(matBang, Nut("+", delegate { khungAnh.Phong(1.25f); }), Nut("−", delegate { khungAnh.Phong(0.8f); }), Nut("Vừa khung", khungAnh.VuaKhung)));

            tPhong.Controls.Add(gPhong); tTs.Controls.Add(luoi); tKq.Controls.Add(luoiKq);
            theTrai.Dock = thePhai.Dock = chia.Dock = DockStyle.Fill;
            theTrai.SelectedIndexChanged += delegate { GiaoDien.An(CanAnh); };
            thePhai.SelectedIndexChanged += delegate { GiaoDien.An(CanAnh); };
            chia.Panel1.Controls.Add(theTrai);
            chia.Panel2.Controls.Add(thePhai);
            Controls.Add(chia); Controls.Add(nut);
            Resize += delegate { XepCho(); };
            XepCho();
        }

        /// Rộng: đèn trên, phòng + tham số dưới, kết quả bên phải. Hẹp dưới 800 px: mọi phần thành thẻ của một bộ, mỗi thẻ dùng hết trang.
        void XepCho()
        {
            bool h = Width < 800;
            tomTat.Height = h ? Math.Max(56, Height / 6) : Math.Max(80, Math.Min(190, Height / 4));
            if (hep == h) return;
            hep = h;
            theTrai.TabPages.Clear(); thePhai.TabPages.Clear();
            if (h)
            {
                pDen.Dock = DockStyle.Fill; tDen.Controls.Add(pDen);
                theTrai.TabPages.AddRange(new TabPage[] { tDen, tPhong, tTs, tKq, tBanDo });
                Controls.Add(tomTat); Controls.SetChildIndex(tomTat, 1); // dưới dải nút, trên bộ thẻ
            }
            else
            {
                pDen.Dock = DockStyle.Top; CaoDen(); chia.Panel1.Controls.Add(pDen);
                theTrai.TabPages.AddRange(new TabPage[] { tPhong, tTs });
                thePhai.TabPages.AddRange(new TabPage[] { tKq, tBanDo });
                chia.Panel2.Controls.Add(tomTat);
            }
            chia.Panel2Collapsed = h;
            if (!h) chia.SplitterDistance = Width * 58 / 100;
        }

        /// Lưới đèn ở trên cao vừa số dòng (nhiều hơn 5 thì cuộn), chừa chỗ cho lưới phòng.
        void CaoDen() { if (hep == false) pDen.Height = 26 + gDen.ColumnHeadersHeight + 22 * Math.Max(1, Math.Min(5, gDen.Rows.Count)); }

        static Button Nut(string chu, Action viec)
        {
            Button b = new Button();
            b.Text = chu;
            b.AutoSize = true; b.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            b.Height = 28;
            b.Click += delegate { GiaoDien.An(viec); };
            return b;
        }

        static void Cot(DataGridView g, int viTri, string ten, int rong, bool chiDoc)
        {
            DataGridViewTextBoxColumn c = GiaoDien.Cot(ten, rong, viTri >= 2 && ten != "Máy xếp loại vì");
            c.ReadOnly = chiDoc;
            g.Columns.Add(c);
        }

        static void CotChon(DataGridView g, string ten, int rong)
        {
            DataGridViewComboBoxColumn c = new DataGridViewComboBoxColumn();
            c.HeaderText = ten; c.Width = c.MinimumWidth = rong; c.FlatStyle = FlatStyle.Flat; c.DropDownWidth = 330; c.SortMode = DataGridViewColumnSortMode.NotSortable;
            g.Columns.Add(c);
        }

        /// Phần chung của hai lưới: ô mở sẵn khi tới, đọc ô khi rời, cột và tiêu đề nào cũng hỏi được.
        void Noi(DataGridView g, int cotHoi, string[] ma, int[] neo, Action<int, int> sua)
        {
            g.Columns.Add(LuoiThamSo.CotHoi());
            g.SelectionMode = DataGridViewSelectionMode.CellSelect;
            g.EditMode = DataGridViewEditMode.EditOnEnter;
            LuoiThamSo.ChanLan(g);
            g.ShowCellToolTips = true;
            g.ColumnHeadersHeight = 2 * GiaoDien.Dam.Height + 10; // đơn vị xuống dòng hai
            g.DataError += delegate(object s, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; };
            g.CurrentCellDirtyStateChanged += delegate { if (g.IsCurrentCellDirty && g.CurrentCell is DataGridViewComboBoxCell) g.CommitEdit(DataGridViewDataErrorContexts.Commit); };
            g.CellValueChanged += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (!dangNap && e.RowIndex >= 0 && g.Columns[e.ColumnIndex] is DataGridViewComboBoxColumn) GiaoDien.An(delegate { sua(e.RowIndex, e.ColumnIndex); });
            };
            g.CellEndEdit += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (!dangNap && !(g.Columns[e.ColumnIndex] is DataGridViewComboBoxColumn)) GiaoDien.An(delegate { sua(e.RowIndex, e.ColumnIndex); });
            };
            g.CellContentClick += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == cotHoi) GiaoDien.An(delegate { LuoiThamSo.NutHoi(fileMd, ma[neo[cotHoi]], PhienDoRoi.TEN); });
            };
            g.ColumnHeaderMouseClick += delegate(object s, DataGridViewCellMouseEventArgs e) { GiaoDien.An(delegate { LuoiThamSo.NutHoi(fileMd, ma[neo[e.ColumnIndex]], g.Columns[e.ColumnIndex].HeaderText); }); };
        }

        public void MoLai()
        {
            dangNap = true;
            try
            {
                foreach (DataGridView g in new DataGridView[] { gDen, gPhong }) { if (g.IsCurrentCellInEditMode) g.CancelEdit(); g.Rows.Clear(); }
                foreach (LoaiDen d in PhienDoRoi.Den)
                {
                    DataGridViewRow r = gDen.Rows[gDen.Rows.Add()]; r.Tag = d;
                    DataGridViewComboBoxCell o = (DataGridViewComboBoxCell)r.Cells[D_TEN];
                    o.Items.Add(ThuVienDen.Tim(d) == null ? d.Ten : d.Ma == "DEN_SUCO" ? new LoaiDen().Ten : d.Ma); // về lại đèn tự nhập số
                    foreach (MauDen m in ThuVienDen.Ds()) o.Items.Add(m.Ten);
                }
                foreach (PhongDr p in PhienDoRoi.Phong)
                {
                    DataGridViewRow r = gPhong.Rows[gPhong.Rows.Add()]; r.Tag = p;
                    DataGridViewComboBoxCell o = (DataGridViewComboBoxCell)r.Cells[P_LOAI];
                    if (p.LyDoGhep) o.Items.Add(PhanLoaiPhong.CHUA_RO);
                    o.Items.AddRange(PhanLoaiPhong.TEN);
                }
            }
            finally { dangNap = false; }
            CaoDen();
            luoi.Nap(PhienDoRoi.DamBaoThamSo());
            Hien();
        }

        static string O(DataGridView g, int r, int c) { return Convert.ToString(g.Rows[r].Cells[c].Value ?? "").Trim(); }

        void SuaDen(int r, int c)
        {
            LoaiDen d = (LoaiDen)gDen.Rows[r].Tag; string v = O(gDen, r, c), khoa = PhienDoRoi.KHOA + d.Ma;
            if (c > D_CAO || v == d.O()[c]) return; // EditOnEnter: chỉ bấm qua ô cũng tới đây
            double x; string loi;
            if (c == D_TEN)
            {
                ThuVienDen.Chon(d, v); PhienDoRoi.PinTheoMau(); luoi.LamMoi();
                CaiDat.Luu(khoa + "_ten", ThuVienDen.Tim(d) == null ? "" : d.Ten);
                if (ThuVienDen.Tim(d) != null) { CaiDat.Luu(khoa + "_phi", d.Phi); CaiDat.Luu(khoa + "_beta", d.Beta); CaiDat.Luu(khoa + "_i0", d.I0); CaiDat.Luu(khoa + "_bang", d.Bang); }
            }
            else if (c == D_PHI) { d.Phi = v; if (PhienDoRoi.DocPhi(v, out x) == "") CaiDat.Luu(khoa + "_phi", v); }
            else if (c == D_BETA) { d.Beta = v; if (PhienDoRoi.DocBeta(v, out x) == "") CaiDat.Luu(khoa + "_beta", v); }
            else if (c == D_I0) { d.I0 = v; if (PhienDoRoi.DocI0(v, out x) == "") CaiDat.Luu(khoa + "_i0", v); }
            else if (c == D_BANG) { d.Bang = v; if (v.Length > 0) QuangDen.TuBang(v, out loi); else loi = ""; if (loi == "") CaiDat.Luu(khoa + "_bang", v); }
            else if (c == D_CAO) d.Cao = v;
            SauSua();
        }

        void SuaPhong(int r, int c)
        {
            PhongDr p = (PhongDr)gPhong.Rows[r].Tag; string v = O(gPhong, r, c);
            if (c == P_LOAI)
            {
                int i = Array.IndexOf(PhanLoaiPhong.TEN, v);            // -1 = "Chưa rõ"
                LoaiPhong? l = i < 0 || !p.LyDoGhep && i == (int)p.LoaiMay ? (LoaiPhong?)null : (LoaiPhong)i;
                if (l == p.LoaiTay) return;
                p.LoaiTay = l;
            }
            else if (c == P_RONG && v != ChuRong(p)) p.RongTay = v;
            else return;
            SauSua();
        }

        /// Hiện lại SAU khi lưới xong sự kiện sửa: đang đổi ô mà gán ô khác thì lưới gọi lồng nhau.
        void SauSua()
        {
            deXuatCu = true; Lenh.TT_DrTin = "";
            BeginInvoke((MethodInvoker)delegate { if (!IsDisposed) GiaoDien.An(Hien); });
        }

        static string ChuRong(PhongDr p) { return p.RongTay.Trim().Length > 0 ? p.RongTay.Trim() : p.Loai == LoaiPhong.DuongThoatNan && !double.IsNaN(p.RongMay) ? SoVn.VietGon(p.RongMay, 2) : ""; }
        static string ChuLux(double x) { return double.IsNaN(x) ? "" : SoVn.VietGon(x, 2); }

        static void Dat(DataGridViewCell o, object chu, Color nen, string nhac)
        {
            if (!Equals(o.Value, chu)) o.Value = chu;
            o.Style.BackColor = nen; o.Style.ForeColor = nen.IsEmpty ? Color.Empty : Color.Black;
            o.ToolTipText = nhac;
        }

        // Ô thiếu nền cam, ô sai nền đỏ + lý do.
        static void VeDong(DataGridViewRow r, LoaiDen d)
        {
            double x, phi, beta, i0; string[] v = d.O(), loi = new string[v.Length]; bool coBang = v[D_BANG].Trim().Length > 0;
            loi[D_MA] = loi[D_TEN] = loi[D_BANG] = "";
            loi[D_PHI] = PhienDoRoi.DocPhi(v[D_PHI], out phi); loi[D_BETA] = PhienDoRoi.DocBeta(v[D_BETA], out beta); loi[D_I0] = PhienDoRoi.DocI0(v[D_I0], out i0); loi[D_CAO] = PhienDoRoi.DocCao(v[D_CAO], out x);
            if (coBang) QuangDen.TuBang(v[D_BANG], out loi[D_BANG]);
            for (int c = 0; c < v.Length; c++)
            {
                bool trong = v[c].Trim().Length == 0, thieu = trong && (c == D_CAO || !coBang && (c == D_BETA || (c == D_PHI || c == D_I0) && v[D_PHI].Trim().Length + v[D_I0].Trim().Length == 0));
                string nhac = thieu ? c == D_CAO ? "Thiếu cao lắp" : c == D_BETA ? "Thiếu góc chùm: lấy ở catalogue" : "Cần Φ hoặc I0: lấy ở catalogue" : loi[c];
                MauDen m = c == D_TEN ? ThuVienDen.Tim(d) : null;
                if (m != null) nhac = (m.LuuY + "\nNguồn: " + m.Nguon + " (" + m.NgayXem + ")").Trim();
                Dat(r.Cells[c], v[c], thieu ? NEN_THIEU : loi[c].Length > 0 ? NEN_LOI : c == D_PHI && ThuVienDen.CanhBao(d).Length > 0 ? NEN_CB : Color.Empty, c == D_PHI && nhac.Length == 0 ? ThuVienDen.CanhBao(d) : nhac);
            }
        }

        static void VeDong(DataGridViewRow r, PhongDr p, KqPhongDr k, bool coKq)
        {
            double x; string loi = PhienDoRoi.DocRong(p.RongTay, out x), rong = ChuRong(p);
            Dat(r.Cells[P_TEN], p.TenDu, Color.Empty, p.TenDu);
            Dat(r.Cells[P_LOAI], p.TenLoai, p.ChuaChon ? NEN_CB : p.LoaiTay == null ? NEN_MAY : Color.Empty, p.ChuaChon ? "Chọn loại phòng. " + p.LyDo : p.LoaiTay == null ? "Máy chọn: " + p.LyDo : "Sửa tay. Máy chọn: " + PhanLoaiPhong.TEN[(int)p.LoaiMay] + ", " + p.LyDo);
            Dat(r.Cells[P_RONG], rong, loi.Length > 0 ? NEN_LOI : rong.Length > 0 && p.RongTay.Trim().Length == 0 ? NEN_MAY : Color.Empty, loi.Length > 0 ? loi : double.IsNaN(p.RongMay) ? "" : "Đo từ bản vẽ: " + SoVn.VietGon(p.RongMay, 2) + " m");
            Dat(r.Cells[P_DEN], p.Den.Count(d => d.TrongPhong) + (p.DeXuat.Count > 0 ? " + " + p.DeXuat.Count : ""), Color.Empty, p.DeXuatLoi);
            Color nen = k == null ? Color.Empty : k.Muc == MucDat.Dat ? NEN_DAT : k.Muc == MucDat.CanhBao ? NEN_CB : k.Muc == MucDat.KhongDat ? NEN_KD : Color.Empty;
            Dat(r.Cells[P_TB], k == null ? "" : ChuLux(double.IsNaN(k.Xet.Tb) ? k.TbLoi : k.Xet.Tb), nen, "");
            Dat(r.Cells[P_MIN], k == null ? "" : ChuLux(k.Xet.Min), nen, "");
            Dat(r.Cells[P_MUC], k != null ? SoTinh.ChuMuc(k.Muc) : !coKq ? "chưa tính" : "không xét", nen, "");
            Dat(r.Cells[P_LYDO], (p.Dieu + (p.Dieu.Length > 0 ? ": " : "") + p.LyDo), p.ChuaRo && p.LoaiTay == null ? NEN_CB : Color.Empty, p.LyDo);
        }

        void Hien()
        {
            banDo = null;
            if (!BanQuyen.ChoChay()) { kq = null; tomTat.Text = "Bản quyền TKPCCC chưa hợp lệ: chạy PCCC_BANQUYEN."; luoiKq.Nap(null, null); CanAnh(); return; }
            Autodesk.AutoCAD.ApplicationServices.Document doc = AcApp.DocumentManager.MdiActiveDocument;
            banVeKhac = doc != null && !Lenh.TT_DrCungBanVe(doc);   // trước Tinh(): bản vẽ vừa lưu tên khác thì tên của phiên đổi theo
            kq = PhienDoRoi.Tinh();
            int them = PhienDoRoi.Phong.Sum(p => p.DeXuat.Count);
            if (them == 0) deXuatCu = false;
            bBo.Enabled = them > 0;
            List<string> nhac = PhienDoRoi.Den.Select(ThuVienDen.CanhBao).Where(s => s.Length > 0).ToList(), d = new List<string>();

            dangNap = true;
            try
            {
                foreach (DataGridViewRow r in gDen.Rows) VeDong(r, (LoaiDen)r.Tag);
                foreach (DataGridViewRow r in gPhong.Rows) VeDong(r, (PhongDr)r.Tag, kq.Phong.Find(k => k.P == r.Tag), kq.So != null);
            }
            finally { dangNap = false; }

            if (Lenh.TT_DrTin.Length > 0) d.Add(Lenh.TT_DrTin);
            if (banVeKhac) d.Add("SỐ LIỆU CỦA BẢN VẼ KHÁC (" + PhienDoRoi.BanVe + "): bấm " + N_QUET + ".");
            MucDat kl = MucDat.ThongTin;
            if (PhienDoRoi.Phong.Count == 0) d.Add("Chưa có số liệu. Bấm " + N_QUET + " rồi khoanh mặt bằng: máy tự lấy phòng, đèn, biển exit, lối ra.");
            else if (kq.So == null)
            {
                d.Add("Chưa tính được, còn thiếu (ô cam) hoặc sai (ô đỏ).");
                foreach (string l in kq.Loi) d.Add("  • " + l);
            }
            else
            {
                kl = kq.So.KetLuan();
                int co = PhienDoRoi.Phong.Sum(p => p.Den.Count(x => x.TrongPhong)), ngoaiXet = co - kq.Phong.Sum(k => k.P.Den.Count(x => x.TrongPhong));
                d.Add(SoTinh.ChuMuc(kl) + ": " + kq.Phong.Count(k => k.Muc == MucDat.Dat) + " / " + kq.Phong.Count + " phòng phải xét đạt; đèn có " + co + (ngoaiXet > 0 ? " (" + ngoaiXet + " ở phòng không phải xét, bản đồ không vẽ)" : "") + (them > 0 ? ", đề xuất thêm " + them : "") + ".");
                if (kq.So.LuuYDau.Length > 0) d.Add(kq.So.LuuYDau);
                foreach (LoaiDen x in PhienDoRoi.Den) if (ThuVienDen.CanhBao(x).Length > 0) kq.So.GhiChu.Add(ThuVienDen.CanhBao(x) + " Nguồn: " + ThuVienDen.Tim(x).Nguon + ", xem ngày " + ThuVienDen.Tim(x).NgayXem + "."); // thuyết minh phải nói cùng điều trang đang nhắc
            }
            if (deXuatCu) d.Add("Đã sửa số sau khi đề xuất: bấm " + N_DE_XUAT + " để lập lại, hoặc " + N_BO + ".");
            foreach (string s in nhac) d.Add("CẦN SOÁT · " + s);
            List<string> luuY = PhienDoRoi.LuuY.Select(s => "Lưu ý: " + s).ToList();
            bool khongDen = PhienDoRoi.Phong.TrueForAll(p => p.Den.Count == 0); // phòng nào cũng không đạt: câu nói vì sao không thấy đèn phải đứng trước danh sách đó
            if (khongDen) d.AddRange(luuY);
            if (kq.So != null)
                foreach (PhepKiem p in kq.So.Kiem)
                    if (p.Muc == MucDat.KhongDat || p.Muc == MucDat.CanhBao) d.Add("  • " + SoTinh.ChuMuc(p.Muc) + " · " + p.Ten + ": " + p.GiaTri + " (cần " + p.DieuKien + "). " + p.GhiChu);
            if (!khongDen) d.AddRange(luuY);
            tomTat.Text = string.Join("\r\n", d.ToArray());
            tomTat.ForeColor = kq.So == null && PhienDoRoi.Phong.Count > 0 || kl == MucDat.KhongDat || banVeKhac || Lenh.TT_DrTin.Length > 0 ? GiaoDien.Do : GiaoDien.ChuDam;
            if (kq.So == null) luoiKq.Nap(null, null); else luoiKq.Nap(kq.So.Bang, kq.So.Kiem);
            CanAnh();
        }

        // ---------- bản đồ màu ----------

        /// Ảnh nặng: chỉ dựng khi thẻ bản đồ đang mở.
        void CanAnh()
        {
            if (banDo != null || theTrai.SelectedTab != tBanDo && thePhai.SelectedTab != tBanDo) return;
            Cursor = Cursors.WaitCursor;
            try
            {
                banDo = kq == null || kq.So == null ? new List<BanDoMp>() : BanDoDr.Tao(kq);
                string dang = Convert.ToString(matBang.SelectedItem); dangNap = true;
                try
                {
                    matBang.Items.Clear();
                    foreach (BanDoMp b in banDo) matBang.Items.Add((b.Mb.Ten.Length > 0 ? b.Mb.Ten : "Mặt bằng") + (banDo.Count(o => o.Mb.Ten == b.Mb.Ten) > 1 ? " (" + (banDo.IndexOf(b) + 1) + ")" : ""));
                    matBang.SelectedIndex = banDo.Count == 0 ? -1 : Math.Max(0, matBang.Items.IndexOf(dang));
                }
                finally { dangNap = false; }
                VeAnh(Convert.ToString(matBang.SelectedItem) != dang);
            }
            finally { Cursor = Cursors.Default; }
        }

        /// vuaKhung: sang mặt bằng khác thì hiện vừa khung; cùng mặt bằng thì giữ chỗ đang phóng.
        void VeAnh(bool vuaKhung)
        {
            int i = matBang.SelectedIndex;
            khungAnh.Dat(i < 0 ? null : AnhMoPhong.Png(banDo[i]), kq == null || kq.So == null ? "Chưa có bản đồ: nhập đủ số liệu trước." : "Không có phòng nào phải xét nên không có bản đồ.", vuaKhung);
        }

        // ---------- nút ----------

        static void Bao(string s) { MessageBox.Show(s, TIEU_DE); }

        /// Cất cửa sổ (che bản vẽ), gửi lệnh; lệnh xong hoặc huỷ thì hiện lại, nạp số mới.
        void GuiLenh(string lenh)
        {
            if (AcApp.DocumentManager.MdiActiveDocument == null) { Bao("Chưa mở bản vẽ nào trong AutoCAD: mở bản vẽ rồi bấm lại."); return; }
            Form f = FindForm();
            if (f != null) f.Hide();
            Lenh.TT_DrTin = "";
            GiaoDien.GuiLenh(lenh + " ", lenh, delegate
            {
                if (f != null && !f.IsDisposed) { f.Show(); f.Activate(); }
                if (!IsDisposed) MoLai();
            });
        }

        void DeXuat()
        {
            Hien();
            if (banVeKhac) { DuSo(); return; }
            Lenh.TT_DrTin = "";
            Cursor = Cursors.WaitCursor; List<string> loi;
            try { loi = PhienDoRoi.DeXuat(); if (loi.Count == 0) { deXuatCu = false; Hien(); } }
            finally { Cursor = Cursors.Default; }
            if (loi.Count > 0) Bao("Chưa đề xuất được:\n• " + string.Join("\n• ", loi.ToArray()));
        }

        bool DuSo()
        {
            Hien(); // bản vẽ có thể vừa lưu tên khác, hoặc vừa sang bản vẽ khác
            if (kq != null && kq.So != null && !banVeKhac) return true;
            Bao(banVeKhac ? "Số liệu quét từ bản vẽ khác (" + PhienDoRoi.BanVe + "): bấm " + N_QUET + " trước."
                : PhienDoRoi.Phong.Count == 0 ? "Chưa có số liệu: bấm " + N_QUET + " trước." : "Chưa đủ số liệu: nhập các ô cam, đỏ trước.");
            return false;
        }

        void ThuyetMinh()
        {
            if (!DuSo()) return;
            if (Lenh.TT_DrDenDoi(AcApp.DocumentManager.MdiActiveDocument, true) > 0) { Bao("Đèn đề xuất đã vẽ nay bị dời, xoá hoặc chép thêm: bấm " + N_QUET + " để tính theo bản vẽ rồi hãy lập thuyết minh. Chưa ghi gì."); return; }
            string f; Cursor = Cursors.WaitCursor;
            try { BanDoDr.GanAnh(kq); f = PhienDoRoi.GhiThuyetMinh(kq, PhienDoRoi.ThuMucKq); }
            finally { Cursor = Cursors.Default; }
            try { Process.Start(f); }
            catch (Exception ex) { Bao("Đã ghi " + f + " nhưng không mở được trình duyệt: " + ex.Message); }
        }
    }

    /// Khung xem ảnh: lăn chuột phóng to tại con trỏ, giữ chuột kéo, bấm đúp về vừa khung.
    class KhungAnhDr : Control
    {
        Image anh; string chu = ""; float tl = 1, x, y; bool vua = true; Point keo;

        public KhungAnhDr()
        {
            Dock = DockStyle.Fill; DoubleBuffered = true; BackColor = GiaoDien.The; ForeColor = GiaoDien.ChuDam;
            AccessibleRole = AccessibleRole.Graphic; AccessibleName = "Bản đồ độ rọi";
            MouseDown += delegate(object s, MouseEventArgs e) { Focus(); keo = e.Location; };
            MouseMove += delegate(object s, MouseEventArgs e)
            {
                if (e.Button != MouseButtons.Left || anh == null) return;
                x += e.X - keo.X; y += e.Y - keo.Y; keo = e.Location; vua = false; Giu(); Invalidate();
            };
            MouseWheel += delegate(object s, MouseEventArgs e) { Phong(e.Delta > 0 ? 1.25f : 0.8f, e.X, e.Y); };
            DoubleClick += delegate { VuaKhung(); };
            Resize += delegate { if (vua) VuaKhung(); else { Giu(); Invalidate(); } };
        }

        /// png null = không có ảnh, hiện câu trong.
        public void Dat(byte[] png, string trong, bool vuaKhung)
        {
            if (anh != null) anh.Dispose();
            anh = null; chu = trong;
            if (png != null) using (MemoryStream ms = new MemoryStream(png)) using (Image i = Image.FromStream(ms)) anh = new Bitmap(i); // Image.FromStream đòi giữ luồng mở
            if (vuaKhung || vua) VuaKhung(); else { Giu(); Invalidate(); }
        }

        public void VuaKhung()
        {
            vua = true;
            if (anh != null) { tl = Math.Max(0.01f, Math.Min((float)Width / anh.Width, (float)Height / anh.Height)); Giu(); }
            Invalidate();
        }

        public void Phong(float k) { Phong(k, Width / 2f, Height / 2f); }
        void Phong(float k, float cx, float cy)
        {
            if (anh == null) return;
            float moi = Math.Max(0.05f, Math.Min(8, tl * k)); k = moi / tl;
            x = cx - (cx - x) * k; y = cy - (cy - y) * k; tl = moi; vua = false; Giu(); Invalidate();
        }

        /// Ảnh nhỏ hơn khung thì nằm giữa, lớn hơn thì không kéo hở mép.
        void Giu() { if (anh == null) return; x = Trong(x, anh.Width * tl, Width); y = Trong(y, anh.Height * tl, Height); }
        static float Trong(float v, float dai, float khung) { return dai <= khung ? (khung - dai) / 2 : Math.Min(0, Math.Max(khung - dai, v)); }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (anh == null) { TextRenderer.DrawText(e.Graphics, chu, Font, ClientRectangle, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak); return; }
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.DrawImage(anh, x, y, anh.Width * tl, anh.Height * tl);
        }

        protected override void Dispose(bool disposing) { if (disposing && anh != null) anh.Dispose(); base.Dispose(disposing); }
    }
}
