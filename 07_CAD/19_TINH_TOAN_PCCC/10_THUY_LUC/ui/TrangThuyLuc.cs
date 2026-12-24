// Trang "10 · Thủy lực" của cửa sổ Tính toán PCCC (KE_HOACH_THUY_LUC.md mục 1.2, 3.8): chế độ THEO BẢN VẼ (thẻ Tầng, Số quét được, Tham số,
// Đoạn ống, Đầu phun (K) — khu sửa K 9.3 #9, Ống theo DN, Về bơm, Kết quả, 3D) và chế độ TÍNH NHANH (TrangTinhNhanh). Mọi lưới có nút ? mỗi dòng (LuoiThamSo.CotHoi / NutHoi,
// mã lưới mục 3.9). Dữ liệu ở PhienThuyLuc; trang chỉ hiện + gửi lệnh. Nghe PhienThuyLuc.DaDoi, gỡ khi HandleDestroyed / Dispose. C# 5.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public class TrangThuyLuc : UserControl, ITrangTinh
    {
        static readonly Color NEN_CAM = Color.FromArgb(255, 204, 153), NEN_CAM_NHAT = Color.FromArgb(255, 229, 204), NEN_DO = Color.FromArgb(255, 170, 170);
        static readonly Font CHU_SO = new Font("Segoe UI", 12f, FontStyle.Bold);
        const double CAO_MIN = -50, CAO_MAX = 300, DN_MIN = 15, DN_MAX = 350, L_MAX = 2000;   // miền mục 3.9 (quy ước plugin)

        readonly string fileMd;
        readonly RadioButton rbBanVe = new RadioButton(), rbNhanh = new RadioButton();
        readonly Panel pBanVe = new Panel(), pNoi = new Panel();
        TrangTinhNhanh nhanh;
        readonly Button bQuet, bTinh, bVe, bBom, bTm, bNguon, bVung, bGhiK;
        readonly Label trangThai = new Label();
        readonly TabControl the = new TabControl();
        readonly TabPage tTang, tQuet, tTs, tDoan, tK, tOng, tVeBom, tKq, t3D;
        readonly DataGridView gTang, gQuet, gDoan, gK, gOng, gVeBom;
        readonly RadioButton rbNhomK = new RadioButton(), rbDauK = new RadioButton();
        readonly LuoiThamSo luoiTs = new LuoiThamSo();
        readonly Label lNguonVung = new Label(), lSo = new Label(), lKq = new Label(), l3D = new Label();
        readonly LuoiKetQua luoiKq = new LuoiKetQua();
        readonly TextBox tenPa = new TextBox();
        readonly KhungXem3D k3d = new KhungXem3D();
        readonly ComboBox cbSoTruc = new ComboBox();
        readonly ToolTip goiY = new ToolTip();
        readonly Timer khoa = new Timer(); // đang bật = lệnh vừa gửi chưa xong: khoá nút, bấm đúp không gửi hai lần. Tự mở sau 5 giây phòng khi lệnh không bao giờ chạy (bản vẽ đóng giữa chừng)
        // thẻ Số quét được: layer / block máy thấy ⇒ người dùng chọn "Nhận là", nhận và quét lại một lần bấm
        static readonly string[] NHAN_CHU = { "Tự động", "Ống", "Đầu phun xuống", "Đầu phun lên", "Đầu phun ngang", "Tủ họng", "Ống đứng", "Bỏ" },
            NHAN_MA = { "", "ong", "dau", "dau_len", "dau_ngang", "tu", "dung", "khong" };
        readonly Panel pUv = new Panel();
        readonly DataGridView gUv = Luoi("TL_QUET");
        readonly List<string> maQuet = new List<string>();        // mã ? của từng dòng thẻ Số quét
        readonly List<List<HangB2>> hangOngDong = new List<List<HangB2>>(); // hàng B.2 của từng dòng thẻ Ống theo DN
        readonly Dictionary<DataGridViewCell, string> oSai = new Dictionary<DataGridViewCell, string>(); // ô đỏ đang chờ sửa ⇒ lời báo; còn ô đỏ thì không Quét, không Tính
        List<ThamSo> dsDangNap;
        bool dangNap, choLamMoi, daNghe;
        string choY = ""; // câu cần chú ý (lệnh bị huỷ, lý do dừng): thongBao còn là câu này thì dòng trạng thái tô nền
        string thongBao = "";

        public TrangThuyLuc()
        {
            Dock = DockStyle.Fill;
            fileMd = CuaSoTinhToan.FileTriThuc("10");

            // ----- đầu trang: chế độ -----
            FlowLayoutPanel dau = CuaSoTinhToan.Dai();
            rbBanVe.Text = "Theo bản vẽ"; rbBanVe.AutoSize = true; rbBanVe.Checked = true;
            rbNhanh.Text = "Tính nhanh (bảng như web)"; rbNhanh.AutoSize = true;
            rbNhanh.CheckedChanged += delegate { GiaoDien.An(DoiCheDo); };
            dau.Controls.Add(rbBanVe); dau.Controls.Add(rbNhanh);

            // ----- chế độ theo bản vẽ -----
            FlowLayoutPanel nut = CuaSoTinhToan.Dai();
            bQuet = Nut(nut, "Quét bản vẽ", Quet);
            bNguon = Nut(nut, "Nguồn nước…", delegate { GuiLenhCanQuet("PCCC_TT_NGUON"); }); // thứ tự nút = thứ tự làm
            bVung = Nut(nut, "Vùng tính…", delegate { GuiLenhCanQuet("PCCC_TT_VUNG"); });
            bTinh = Nut(nut, "Tính", Tinh);
            bVe = Nut(nut, "Vẽ sơ đồ + bảng", delegate { if (CanPhien("vẽ sơ đồ")) GuiLenh("PCCC_TT_SODOKG", true, null, null); });
            bBom = Nut(nut, "Vẽ sơ đồ nguyên lý bơm", delegate { if (CoKetQua("vẽ sơ đồ nguyên lý bơm")) GuiLenh("PCCC_TT_SODOBOM", true, null, null); });
            bTm = Nut(nut, "Thuyết minh", ThuyetMinh);
            Nut(nut, "?", delegate { CuaSoTroGiup.Mo(fileMd, null, "10 · Thủy lực"); });

            trangThai.AutoSize = true; trangThai.MinimumSize = new Size(0, 36); trangThai.Padding = new Padding(4, 2, 4, 2);

            // Tầng
            gTang = Luoi("TL_TANG");
            gTang.Columns.Add(Cot("Tên", 110, false, null));
            gTang.Columns.Add(Cot("Cao sàn (m)", 90, false, "TL_TANG_CAO_SAN"));
            gTang.Columns.Add(Cot("Cao tim ống so với sàn (m)", 150, false, "TL_TANG_CAO_ONG"));
            gTang.Columns.Add(Cot("Khung", 220, true, "TL_TANG_KHUNG"));
            gTang.Columns.Add(Cot("Gốc", 140, true, "TL_TANG_GOC"));
            DataGridViewButtonColumn chon = new DataGridViewButtonColumn();
            chon.HeaderText = ""; chon.Text = "Chọn trên bản vẽ…"; chon.UseColumnTextForButtonValue = true; chon.Width = 130; chon.FlatStyle = FlatStyle.Flat;
            gTang.Columns.Add(chon);
            GanHoi(gTang, "TL_TANG", null);
            gTang.CellEndEdit += SuaTang;
            gTang.CellContentClick += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == 5) GiaoDien.An(delegate { ChonTang(e.RowIndex); });
            };
            FlowLayoutPanel nutTang = CuaSoTinhToan.Dai();
            Nut(nutTang, "Thêm tầng", delegate { PhienThuyLuc.ThemTang(); MoLai(); });
            Nut(nutTang, "Xoá tầng", XoaTang);
            Label hdTang = new Label();
            hdTang.AutoSize = true; hdTang.Padding = new Padding(8, 8, 0, 0);
            hdTang.Text = "Gốc = một giao trục chung mọi tầng. Đổi khung, gốc, số tầng thì quét lại; đổi cao độ thì không cần.";
            nutTang.Controls.Add(hdTang);
            tTang = The("Tầng", gTang, nutTang);

            // Số quét được
            gQuet = Luoi("TL_QUET");
            gQuet.Columns.Add(Cot("Mục", 360, true, null));
            gQuet.Columns.Add(Cot("Số", 380, true, null));
            gQuet.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            gQuet.RowTemplate.MinimumHeight = gQuet.RowTemplate.Height; gQuet.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; // cảnh báo dài xuống dòng
            GanHoi(gQuet, "TL_QUET", delegate(int i) { return i < maQuet.Count ? maQuet[i] : "TL_QUET"; });
            FlowLayoutPanel nuv = CuaSoTinhToan.Dai();
            Nut(nuv, "Nhận và quét lại", NhanUngVien).Font = GiaoDien.Dam;
            Label hdUv = new Label();
            hdUv.AutoSize = true; hdUv.Padding = new Padding(4, 8, 0, 0);
            hdUv.Text = "Máy nhận sai hoặc sót: đổi cột Nhận là, rồi bấm nút này. Tự động = để máy tự nhận.";
            nuv.Controls.Add(hdUv);
            gUv.Columns.Add(Cot("Layer / block", 200, true, null));
            gUv.Columns.Add(Cot("Số nét, số cái", 60, true, null));
            DataGridViewComboBoxColumn cNhan = new DataGridViewComboBoxColumn();
            cNhan.HeaderText = "Nhận là"; cNhan.Width = 150; cNhan.FlatStyle = FlatStyle.Flat; cNhan.Items.AddRange(NHAN_CHU);
            gUv.Columns.Add(cNhan);
            gUv.Columns.Add(Cot("Tình trạng", 130, true, null));
            gUv.Columns.Add(Cot("Dấu hiệu", 200, true, null));
            gUv.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; gUv.Columns[4].MinimumWidth = 120;
            GanHoi(gUv, "TL_QUET", null);
            gUv.CurrentCellDirtyStateChanged += delegate { if (gUv.IsCurrentCellDirty) gUv.CommitEdit(DataGridViewDataErrorContexts.Commit); };
            pUv.Dock = DockStyle.Top; pUv.Visible = false;
            pUv.Controls.Add(gUv); pUv.Controls.Add(nuv);
            tQuet = The("Số quét được", gQuet, pUv);
            tQuet.Resize += delegate { CaoUngVien(); };

            // Tham số (+ dòng Nguồn / Vùng)
            luoiTs.FileMd = fileMd;
            luoiTs.DaSua += SuaThamSo;
            FlowLayoutPanel nv = CuaSoTinhToan.Dai();
            lNguonVung.AutoSize = true; lNguonVung.Padding = new Padding(4, 8, 8, 0);
            nv.Controls.Add(lNguonVung);
            Nut(nv, "Nguồn nước…", delegate { GuiLenhCanQuet("PCCC_TT_NGUON"); });
            Nut(nv, "Vùng tính…", delegate { GuiLenhCanQuet("PCCC_TT_VUNG"); });
            Nut(nv, "Chọn dòng H.5/H.6…", ChonH56);
            tTs = The("Tham số", luoiTs, nv);

            // Đoạn ống
            gDoan = Luoi("TL_DOAN_DN");
            gDoan.Columns.Add(Cot("Nét trên bản vẽ", 120, true, null));
            gDoan.Columns.Add(Cot("Loại", 90, true, null));
            gDoan.Columns.Add(Cot("Tầng", 50, true, null));
            gDoan.Columns.Add(Cot("Nhãn", 70, true, null));
            gDoan.Columns.Add(Cot("L (m)", 70, true, null));
            gDoan.Columns.Add(Cot("DN (mm)", 70, false, "TL_DOAN_DN"));
            gDoan.Columns.Add(Cot("Nguồn DN", 190, true, null));
            GanHoi(gDoan, "TL_DOAN_DN", null);
            gDoan.CellEndEdit += SuaDoan;
            gDoan.CellDoubleClick += delegate(object s, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0 && e.ColumnIndex != 5) GiaoDien.An(delegate { PhongToi(HandleDoan(gDoan.Rows[e.RowIndex].Tag as string)); }); };
            Label hdDoan = new Label();
            hdDoan.AutoSize = true; hdDoan.Padding = new Padding(4, 6, 0, 4);
            hdDoan.Text = "Bấm đúp một dòng: bản vẽ phóng tới ống đó (cửa sổ này thu nhỏ, bấm vào để mở lại). Ô cam = thiếu DN hoặc DN máy đoán.";
            tDoan = The("Đoạn ống", gDoan, CuaSoTinhToan.Dai(hdDoan));

            // Đầu phun (K): KHU SỬA K theo nhóm block / từng đầu (9.3 #9); dòng giữ danh sách handle ở Tag
            gK = Luoi("TL_SUA_K");
            gK.Columns.Add(Cot("Block (nhóm) · handle đầu", 220, true, null));
            gK.Columns.Add(Cot("Tầng", 50, true, null));
            gK.Columns.Add(Cot("Số đầu", 60, true, null));
            gK.Columns.Add(Cot("K", 120, false, "TL_SUA_K"));
            gK.Columns.Add(Cot("K dạng q = K·√P (l/(s·MPa^0,5))", 170, true, null));
            gK.Columns.Add(Cot("Nguồn K", 220, true, null));
            gK.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            GanHoi(gK, "TL_SUA_K", null);
            gK.CellEndEdit += SuaK;
            gK.CellDoubleClick += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex < 0 || e.ColumnIndex == 3) return;
                List<string> h = gK.Rows[e.RowIndex].Tag as List<string>;
                GiaoDien.An(delegate { if (h != null && h.Count == 1) PhongToi(h[0]); else { thongBao = "Dòng này gồm nhiều đầu phun: chọn Từng đầu rồi bấm đúp để phóng tới một đầu."; CapNhatNut(); } });
            };
            FlowLayoutPanel nk = CuaSoTinhToan.Dai();
            rbNhomK.Text = "Theo nhóm block"; rbNhomK.AutoSize = true; rbNhomK.Checked = true;
            rbDauK.Text = "Từng đầu"; rbDauK.AutoSize = true;
            rbDauK.CheckedChanged += delegate { if (!dangNap) GiaoDien.An(delegate { dangNap = true; try { NapK(); } finally { dangNap = false; } }); };
            nk.Controls.Add(rbNhomK); nk.Controls.Add(rbDauK);
            bGhiK = Nut(nk, "Ghi K đã sửa vào bản vẽ", GhiK);
            Label hdK = new Label();
            hdK.AutoSize = true; hdK.Padding = new Padding(8, 8, 0, 0);
            hdK.Text = "Gõ số theo đơn vị ở tiêu đề cột, hoặc kèm đơn vị (5,6gpm · 80lpm). Xoá trống = trả K của bản vẽ. Ô cam = K máy đoán. Bấm đúp dòng ở Từng đầu: phóng tới đầu đó.";
            nk.Controls.Add(hdK);
            tK = The("Đầu phun (K)", gK, nk);

            // Ống theo DN
            gOng = Luoi("TL_ONG_HANG_B2");
            gOng.Columns.Add(Cot("DN", 50, true, null));
            DataGridViewComboBoxColumn cHang = new DataGridViewComboBoxColumn();
            cHang.HeaderText = "Hàng Bảng B.2 (OD × dày — K_T)"; cHang.Width = 330; cHang.FlatStyle = FlatStyle.Flat; cHang.Tag = "TL_ONG_HANG_B2";
            gOng.Columns.Add(cHang);
            gOng.Columns.Add(Cot("d trong (mm)", 90, true, null));
            gOng.Columns.Add(Cot("Ghi chú", 300, true, null));
            gOng.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            GanHoi(gOng, "TL_ONG_HANG_B2", null);
            gOng.CurrentCellDirtyStateChanged += delegate { if (gOng.IsCurrentCellDirty) gOng.CommitEdit(DataGridViewDataErrorContexts.Commit); };
            gOng.CellValueChanged += ChonHangOng;
            tOng = The("Ống theo DN", gOng, null);

            // Về bơm
            gVeBom = Luoi("TL_VE_BOM");
            gVeBom.AllowUserToAddRows = true; gVeBom.AllowUserToDeleteRows = true;
            gVeBom.Columns.Add(Cot("DN (mm)", 70, false, null));
            gVeBom.Columns.Add(Cot("L (m)", 80, false, null));
            gVeBom.Columns.Add(CotTick("Cả Q (ống góp sát bơm)", "TL_VE_BOM_CA"));
            gVeBom.Columns.Add(CotTick("Ống hút", "TL_VE_BOM_HUT"));
            gVeBom.Columns.Add(Cot("K_T ghi đè (l⁶/s²)", 120, false, null));
            GanHoi(gVeBom, "TL_VE_BOM", null);
            gVeBom.CurrentCellDirtyStateChanged += delegate
            {
                if (gVeBom.IsCurrentCellDirty && gVeBom.CurrentCell is DataGridViewCheckBoxCell) gVeBom.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            gVeBom.CellValueChanged += delegate(object s, DataGridViewCellEventArgs e) { if (!dangNap && e.RowIndex >= 0) HoanLai(GhiVeBom); };
            gVeBom.UserDeletedRow += delegate { if (!dangNap) HoanLai(GhiVeBom); };
            FlowLayoutPanel vb = CuaSoTinhToan.Dai();
            Label lTruc = new Label(); lTruc.Text = "Số trục cấp từ trạm bơm:"; lTruc.AutoSize = true; lTruc.Padding = new Padding(4, 8, 0, 0);
            cbSoTruc.BackColor = tenPa.BackColor = GiaoDien.The; cbSoTruc.ForeColor = tenPa.ForeColor = GiaoDien.ChuDam; // đủ cặp: đổi kiểu màu chỉ đổi màu nằm trong bộ màu
            cbSoTruc.DropDownStyle = ComboBoxStyle.DropDownList; cbSoTruc.Width = 50; cbSoTruc.Items.AddRange(new object[] { "1", "2" });
            cbSoTruc.SelectedIndexChanged += delegate { if (!dangNap) GiaoDien.An(DoiSoTruc); };
            vb.Controls.Add(lTruc); vb.Controls.Add(cbSoTruc);
            Nut(vb, "?", delegate { LuoiThamSo.NutHoi(fileMd, "TL_VE_BOM_SO_TRUC", "Số trục cấp"); });
            Label hdVb = new Label(); hdVb.AutoSize = true; hdVb.Padding = new Padding(8, 8, 0, 0);
            hdVb.Text = "Ghi từ nguồn về bơm. \"Cả Q\", \"ống hút\" = đoạn chung cả bơm; 2 trục thì dòng còn lại mang ½ Q. Bỏ dòng: xoá trống các ô số.";
            vb.Controls.Add(hdVb);
            tVeBom = The("Về bơm", gVeBom, vb);

            // Kết quả
            FlowLayoutPanel pa = CuaSoTinhToan.Dai();
            Label lPa = new Label(); lPa.Text = "Tên phương án:"; lPa.AutoSize = true; lPa.Padding = new Padding(4, 8, 0, 0);
            tenPa.Width = 140;
            pa.Controls.Add(lPa); pa.Controls.Add(tenPa);
            Nut(pa, "Lưu phương án", LuuPa);
            Nut(pa, "Xoá phương án", XoaPa);
            Nut(pa, "?", delegate { LuoiThamSo.NutHoi(fileMd, "TL_PHUONG_AN", "Phương án"); });
            lSo.AutoSize = lKq.AutoSize = true; lSo.Padding = lKq.Padding = new Padding(4, 4, 4, 4);
            lSo.Font = CHU_SO;
            luoiKq.ChonNhan += delegate(string nhan) { k3d.ToSang(nhan); l3D.Text = MoTaNhan(nhan); };
            tKq = The("Kết quả", luoiKq, CuaSoTinhToan.Dai(lSo, lKq));
            tKq.Controls.Add(pa);

            // 3D
            FlowLayoutPanel n3 = CuaSoTinhToan.Dai();
            Nut(n3, "Như sơ đồ", delegate { k3d.NhuSoDo(PhienThuyLuc.PhepChieuSoDo(), PhienThuyLuc.TenKieuSoDo()); });
            Nut(n3, "Từ trên", k3d.TuTren);
            Nut(n3, "Vừa khung", k3d.VuaKhung);
            l3D.AutoSize = true; l3D.Padding = new Padding(8, 8, 0, 0);
            n3.Controls.Add(l3D);
            k3d.Dock = DockStyle.Fill;
            k3d.ChonNhan += delegate(string nhan)
            {
                luoiKq.ChonDong(nhan);
                string mt = MoTaNhan(nhan);
                l3D.Text = mt;
                Point p = k3d.PointToClient(Cursor.Position);
                goiY.Show(mt, k3d, p.X + 12, p.Y + 12, 6000);
            };
            t3D = The("3D", k3d, n3);

            the.Dock = DockStyle.Fill;
            pBanVe.Dock = DockStyle.Fill;
            pBanVe.Controls.Add(the);
            pBanVe.Controls.Add(CuaSoTinhToan.Dai(trangThai));
            pBanVe.Controls.Add(nut);
            pNoi.Dock = DockStyle.Fill;
            pNoi.Controls.Add(pBanVe);
            Controls.Add(pNoi);
            Controls.Add(dau);

            khoa.Interval = 5000;
            khoa.Tick += delegate { khoa.Stop(); CapNhatNut(); };
            HandleCreated += delegate { Nghe(true); };
            HandleDestroyed += delegate { Nghe(false); };
        }

        // ================= khung chung =================
        static Button Nut(FlowLayoutPanel p, string chu, Action viec)
        {
            Button b = new Button();
            b.Text = chu; b.AutoSize = true; b.Height = 28;
            b.Click += delegate { GiaoDien.An(viec); };
            p.Controls.Add(b);
            return b;
        }

        TabPage The(string ten, Control than, Control tren)
        {
            TabPage p = CuaSoTinhToan.The(ten);
            than.Dock = DockStyle.Fill;
            p.Controls.Add(than);
            if (tren != null) p.Controls.Add(tren);
            the.TabPages.Add(p);
            return p;
        }

        static DataGridView Luoi(string maLuoi)
        {
            DataGridView g = GiaoDien.Bang();
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize; // tiêu đề hai dòng
            g.Tag = maLuoi;
            g.SelectionMode = DataGridViewSelectionMode.CellSelect;
            g.EditMode = DataGridViewEditMode.EditOnEnter;
            g.ShowCellToolTips = true;
            g.DataError += delegate(object s, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; };
            return g;
        }

        static DataGridViewTextBoxColumn Cot(string ten, int rong, bool chiDoc, string ma)
        {
            DataGridViewTextBoxColumn c = GiaoDien.Cot(ten, rong, true);
            c.ReadOnly = chiDoc;
            c.Tag = ma;
            if (ma != null) c.ToolTipText = "Bấm tiêu đề cột để xem giải thích";
            return c;
        }

        static DataGridViewCheckBoxColumn CotTick(string ten, string ma)
        {
            DataGridViewCheckBoxColumn c = new DataGridViewCheckBoxColumn();
            c.HeaderText = ten; c.Width = 120; c.Tag = ma; c.SortMode = DataGridViewColumnSortMode.NotSortable;
            c.ToolTipText = "Bấm tiêu đề cột để xem giải thích";
            return c;
        }

        // Cột ? cuối lưới: mỗi dòng mở trợ giúp theo mã dòng (maDong) hoặc mã lưới; bấm tiêu đề cột có mã cột ⇒ trợ giúp mã cột (mục 3.9).
        void GanHoi(DataGridView g, string maLuoi, Func<int, string> maDong)
        {
            g.Columns.Add(LuoiThamSo.CotHoi());
            int cHoi = g.Columns.Count - 1;
            g.CellContentClick += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex < 0 || e.ColumnIndex != cHoi || g.Rows[e.RowIndex].IsNewRow) return;
                string ma = maDong == null ? maLuoi : maDong(e.RowIndex);
                GiaoDien.An(delegate { LuoiThamSo.NutHoi(fileMd, ma, "Thủy lực"); });
            };
            g.ColumnHeaderMouseClick += delegate(object s, DataGridViewCellMouseEventArgs e)
            {
                string ma = g.Columns[e.ColumnIndex].Tag as string;
                if (ma != null) GiaoDien.An(delegate { LuoiThamSo.NutHoi(fileMd, ma, g.Columns[e.ColumnIndex].HeaderText); });
            };
        }

        // Việc đổi phiên sau khi lưới xong sự kiện sửa (tránh gọi lồng SetCurrentCellAddressCore khi MoLai nạp lại lưới).
        void HoanLai(Action viec)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke((MethodInvoker)delegate { if (!IsDisposed) GiaoDien.An(viec); });
        }

        static string O(DataGridViewRow r, int c) { return Convert.ToString(r.Cells[c].Value ?? "").Trim(); }

        // Nền nhấn thì chữ đen; không nhấn thì theo khung cha: đọc được ở mọi kiểu màu.
        static void ToNen(Control c, Color nen) { c.BackColor = nen; c.ForeColor = nen.IsEmpty ? Color.Empty : Color.Black; }

        static void ToO(DataGridViewCell o, Color nen, string tip)
        {
            o.Style.BackColor = nen;
            o.Style.ForeColor = nen.IsEmpty ? Color.Empty : Color.Black;
            o.ToolTipText = tip ?? "";
        }

        // Đọc ô theo donVi trong miền [min; max]; sai ⇒ NaN + lời báo (kèm gợi ý khi "3.200" bị đọc là 3 200).
        static double DocSo(string s, string donVi, double min, double max, out string loi)
        {
            double x = SoVn.DocO(s, donVi, out loi);
            if (loi.Length > 0) return double.NaN;
            if (x < min || x > max)
            {
                loi = "Ngoài miền [" + SoVn.VietGon(min, 3) + "; " + SoVn.VietGon(max, 3) + "]: \"" + s + "\" đọc là " + SoVn.VietGon(x, 3);
                if (Math.Abs(x) > max && x / 1000 >= min && x / 1000 <= max) loi += " — có phải " + SoVn.VietGon(x / 1000, 3) + "? (dấu chấm = phân cách nghìn)";
                return double.NaN;
            }
            return x;
        }

        static double DocDn(string s, out string loi)
        {
            if (s.Length == 0) { loi = "Thiếu DN"; return double.NaN; }
            double x = DocSo(s, "mm", DN_MIN, DN_MAX, out loi);
            if (!double.IsNaN(x) && Math.Abs(x - Math.Round(x)) > 1e-9) { loi = "DN phải là số nguyên (mm)"; return double.NaN; }
            return x;
        }

        // Nạp lại lưới: ô đỏ của lưới mất theo ⇒ nói rõ số vừa gõ không được dùng.
        void XoaHang(DataGridView g)
        {
            if (g.IsCurrentCellInEditMode) g.CancelEdit();
            foreach (DataGridViewCell o in new List<DataGridViewCell>(oSai.Keys))
                if (o.DataGridView == g) { thongBao = oSai[o] + " — đã bỏ, dùng số cũ."; oSai.Remove(o); }
            g.Rows.Clear();
        }

        // Ô gõ sai: tô đỏ, giữ chữ đã gõ, báo ở dòng trạng thái; số đang dùng vẫn là số cũ.
        void BaoSai(DataGridViewCell o, string ten, string loi)
        {
            ToO(o, NEN_DO, loi);
            oSai[o] = thongBao = ten + ": " + loi;
            CapNhatNut();
        }

        // Người dùng vừa gõ lại ô o: bỏ lời báo cũ. true = ô đang đỏ.
        bool HetSai(DataGridViewCell o)
        {
            if (!oSai.Remove(o)) return false;
            thongBao = "";
            return true;
        }

        bool ConOSai()
        {
            if (oSai.Count == 0) return false;
            MessageBox.Show("Còn ô đỏ gõ sai, số đó chưa được dùng:\n\n• " + string.Join("\n• ", new List<string>(oSai.Values).ToArray()) + "\n\nSửa ô đỏ rồi bấm lại.", "TKPCCC — Thủy lực");
            return true;
        }

        // ================= nghe phiên =================
        void Nghe(bool co)
        {
            if (daNghe) { PhienThuyLuc.DaDoi -= PhienDoi; AcApp.DocumentManager.DocumentActivated -= SangBanVe; }
            daNghe = false;
            if (co && !IsDisposed) { PhienThuyLuc.DaDoi += PhienDoi; AcApp.DocumentManager.DocumentActivated += SangBanVe; daNghe = true; }
        }

        void PhienDoi()
        {
            if (IsDisposed || !IsHandleCreated || choLamMoi) return;
            choLamMoi = true;
            BeginInvoke((MethodInvoker)delegate
            {
                choLamMoi = false;
                if (!IsDisposed) GiaoDien.An(MoLai);
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { Nghe(false); goiY.Dispose(); khoa.Dispose(); }
            base.Dispose(disposing);
        }

        void DoiCheDo()
        {
            bool tinhNhanh = rbNhanh.Checked;
            if (tinhNhanh && nhanh == null)
            {
                nhanh = new TrangTinhNhanh();
                nhanh.Dock = DockStyle.Fill;
                pNoi.Controls.Add(nhanh);
            }
            pBanVe.Visible = !tinhNhanh;
            if (nhanh != null) nhanh.Visible = tinhNhanh;
        }

        // ================= nạp lại từ phiên =================
        public void MoLai()
        {
            DoiTheoBanVe();
            dangNap = true;
            try
            {
                if (PhienThuyLuc.TangNhap.Count == 0)
                {
                    TangQuet t = new TangQuet();
                    t.Chi = 0; t.Ten = "Tầng 1"; t.Khung = null; t.CaoSan = 0; t.CaoOng = double.NaN;
                    PhienThuyLuc.TangNhap.Add(t);
                }
                NapTang();
                NapQuet();
                NapThamSo();
                NapDoan();
                NapK();
                NapOng();
                NapVeBom();
                NapKetQua();
                k3d.Nap(PhienThuyLuc.MoHinh);
                CapNhatNut();
            }
            finally { dangNap = false; }
        }

        // Sang bản vẽ khác: bảng tầng (khung, gốc) là của bản vẽ cũ, thay bằng bảng của bản vẽ đang mở. true = vừa thay.
        bool DoiTheoBanVe()
        {
            Autodesk.AutoCAD.ApplicationServices.Document doc = AcApp.DocumentManager.MdiActiveDocument;
            if (doc == null) return false;
            BanVeKhac(); // bản vẽ vừa lưu tên khác: phiên lấy tên mới trước đã
            string bao;
            if (!PhienThuyLuc.DoiBanVe(doc.Name, out bao)) return false;
            thongBao = bao;
            return true;
        }

        void SangBanVe(object s, Autodesk.AutoCAD.ApplicationServices.DocumentCollectionEventArgs e) { HoanLai(delegate { if (DoiTheoBanVe()) MoLai(); }); }

        static string TenBanVeCu() { return System.IO.Path.GetFileName(PhienThuyLuc.BanVe); }

        bool BanVeKhac()
        {
            Autodesk.AutoCAD.ApplicationServices.Document doc = AcApp.DocumentManager.MdiActiveDocument;
            return PhienThuyLuc.DuLieu != null && doc != null && !Lenh.TT_CungBanVe(doc);
        }

        static bool ThieuMang() { DuLieuQuet d = PhienThuyLuc.DuLieu; return d.Doan.Count == 0 || d.Dau.Count + d.Hong.Count == 0; }

        // đủ ống, đầu phun mà chưa biết nước vào từ đâu: Tính chắc chắn dừng
        static bool ThieuNguon() { MangOng m = PhienThuyLuc.Mang; return !ThieuMang() && (PhienThuyLuc.DuLieu.Dau.Count > 0 ? NutNoiNguon(m) == null : m.NutNguonHong.Count == 0); }

        static string TomTatQuet()
        {
            DuLieuQuet d = PhienThuyLuc.DuLieu;
            MangOng m = PhienThuyLuc.Mang;
            string s = d.Doan.Count + " đoạn ống, " + d.Dau.Count + " đầu phun, " + d.Hong.Count + " tủ, " + m.KyHieuDung.Count + " trục đứng";
            if (ThieuMang())
                return "Quét được " + s + ": chưa đủ để tính. " + (d.UngVien.Count > 0
                    ? "Ở thẻ Số quét được, chọn cột Nhận là cho layer ống và block đầu phun / tủ, rồi bấm Nhận và quét lại."
                    : "Trong khung không có nét hay block nào giống ống, đầu phun: xem lại khung ở thẻ Tầng, bản vẽ có nằm trong xref không.");
            int chua = m.DauLe.Count, thieu = 0;
            bool[] noi = NutNoiNguon(m);
            if (noi != null) foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun && !noi[n.Id]) chua++;
            foreach (DoanMang o in m.Doan) if (o.Dn <= 0 && o.Khoa != MangOng.KHOA_NGUON_AO) thieu++;
            return s + "; " + (ThieuNguon() ? "CHƯA CÓ NGUỒN NƯỚC: bấm Nguồn nước… rồi chỉ chỗ nước vào mạng ống" : chua + " đầu chưa nối") + "; " + thieu + " đoạn thiếu DN."
                + " Quét lúc " + PhienThuyLuc.LucQuet.ToString("HH:mm") + ", sửa bản vẽ sau đó thì quét lại.";
        }

        void CapNhatNut()
        {
            int iThieu;
            string thieu = PhienThuyLuc.ThieuTang(PhienThuyLuc.TangNhap, out iThieu);
            bool duCao = thieu == "";
            bool coQuet = PhienThuyLuc.DuLieu != null && PhienThuyLuc.Mang != null;
            bool khac = BanVeKhac(), quetLai = coQuet && !khac && PhienThuyLuc.CanQuetLai();
            bQuet.Text = quetLai ? "Quét bản vẽ (cần quét lại)" : "Quét bản vẽ";
            ToNen(bQuet, quetLai ? NEN_CAM : Color.Empty);
            bool ranh = !khoa.Enabled;
            bQuet.Enabled = ranh && duCao;
            bTinh.Enabled = ranh && coQuet && PhienThuyLuc.DsThamSo != null && !quetLai && duCao;
            bVe.Enabled = bBom.Enabled = ranh && coQuet;
            bTm.Enabled = ranh && PhienThuyLuc.KetQua != null && PhienThuyLuc.KetQua.Loi.Count == 0 && PhienThuyLuc.KetQua.So != null;
            bNguon.Enabled = bVung.Enabled = ranh && coQuet;
            bGhiK.Enabled = ranh && coQuet && PhienThuyLuc.KNhap.Count > 0;

            StringBuilder sb = new StringBuilder();
            if (khac) sb.Append("Đang mở bản vẽ khác (số liệu trước là của " + TenBanVeCu() + "): kiểm khung, cao độ từng tầng rồi bấm Quét bản vẽ.  ");
            if (!duCao) sb.Append(thieu).Append(" — bổ sung ở thẻ Tầng (ô cam) rồi bấm Quét bản vẽ.  ");
            else if (!coQuet) sb.Append(PhienThuyLuc.TangNhap.Count == 1 && PhienThuyLuc.TangNhap[0].Khung == null
                ? "Chưa quét. Bản vẽ có nhiều mặt bằng: bấm Chọn trên bản vẽ… để khoanh khung từng tầng. Chỉ có một mặt bằng: bấm Quét bản vẽ.  " : "Chưa quét: bấm Quét bản vẽ.  ");
            if (quetLai) sb.Append("Bảng tầng đã đổi khung / gốc / số tầng: quét lại.  ");
            if (coQuet && !khac) sb.Append(TomTatQuet()).Append("  ");
            if (thongBao.Length > 0) sb.Append(thongBao);
            trangThai.Text = sb.ToString().Trim();
            ToNen(trangThai, !duCao || khac || quetLai || (thongBao != "" && thongBao == choY) || (coQuet && ThieuNguon()) ? NEN_CAM : Color.Empty);
        }

        // ----- Tầng -----
        void NapTang()
        {
            XoaHang(gTang);
            List<TangQuet> ds = PhienThuyLuc.TangNhap;
            for (int i = 0; i < ds.Count; i++)
            {
                TangQuet t = ds[i];
                string khung = t.Khung == null || t.Khung.Length < 4 ? "cả bản vẽ"
                    : SoVn.VietGon(t.Khung[0], 2) + "; " + SoVn.VietGon(t.Khung[1], 2) + " – " + SoVn.VietGon(t.Khung[2], 2) + "; " + SoVn.VietGon(t.Khung[3], 2);
                int r = gTang.Rows.Add(t.Ten, SoVn.VietGon(t.CaoSan, 3), double.IsNaN(t.CaoOng) ? "" : SoVn.VietGon(t.CaoOng, 3), khung,
                    SoVn.VietGon(t.GocX, 2) + "; " + SoVn.VietGon(t.GocY, 2));
                if (double.IsNaN(t.CaoOng)) ToO(gTang.Rows[r].Cells[2], NEN_CAM, "Thiếu — bắt buộc trước khi quét");
                if (double.IsNaN(t.CaoSan)) ToO(gTang.Rows[r].Cells[1], NEN_CAM, "Thiếu — bắt buộc từ tầng 2");
                if (ds.Count > 1 && t.Khung == null) ToO(gTang.Rows[r].Cells[3], NEN_CAM, "Nhiều tầng: mỗi tầng phải chọn khung riêng (Chọn trên bản vẽ…)");
            }
        }

        void SuaTang(object s, DataGridViewCellEventArgs e)
        {
            if (dangNap || e.RowIndex < 0 || e.RowIndex >= PhienThuyLuc.TangNhap.Count) return;
            int i = e.RowIndex;
            DataGridViewRow r = gTang.Rows[i];
            TangQuet t = PhienThuyLuc.TangNhap[i];
            if (e.ColumnIndex == 0)
            {
                string ten = O(r, 0);
                if (ten.Length == 0) { r.Cells[0].Value = t.Ten; return; }
                t.Ten = ten;
                if (PhienThuyLuc.DuLieu != null && i < PhienThuyLuc.DuLieu.Tang.Count && !PhienThuyLuc.CanQuetLai()) PhienThuyLuc.DuLieu.Tang[i].Ten = ten; // bảng lệch lần quét: chỉ số i không còn đúng tầng quét
                return;
            }
            if (e.ColumnIndex != 1 && e.ColumnIndex != 2) return;
            HetSai(r.Cells[e.ColumnIndex]);
            string chu = O(r, e.ColumnIndex), loi;
            double x;
            if (chu.Length == 0)
            {
                if (e.ColumnIndex == 1 && i > 0) { t.CaoSan = double.NaN; ToO(r.Cells[1], NEN_CAM, "Thiếu — bắt buộc từ tầng 2"); CapNhatNut(); return; }
                x = e.ColumnIndex == 1 ? 0 : double.NaN;
                if (double.IsNaN(x)) { t.CaoOng = double.NaN; ToO(r.Cells[2], NEN_CAM, "Thiếu — bắt buộc trước khi quét"); CapNhatNut(); return; }
            }
            else
            {
                x = DocSo(chu, "m", CAO_MIN, CAO_MAX, out loi);
                if (double.IsNaN(x)) { BaoSai(r.Cells[e.ColumnIndex], "Tầng " + t.Ten, loi); return; }
            }
            ToO(r.Cells[e.ColumnIndex], Color.Empty, "");
            thongBao = "";
            // đi qua ô (EditOnEnter) / gõ lại số cũ: không xoá kết quả, không dựng lại mạng (ô hiện số làm tròn 3 chữ số ⇒ dung sai 5e-4)
            double cu = e.ColumnIndex == 1 ? t.CaoSan : t.CaoOng;
            // ghi lại ô bằng số đang giữ: gõ lệch < 0,5 mm thì ô không được hiện số khác dữ liệu
            if (!double.IsNaN(cu) && Math.Abs(x - cu) < 5e-4) { r.Cells[e.ColumnIndex].Value = SoVn.VietGon(cu, 3); CapNhatNut(); return; }
            double san = e.ColumnIndex == 1 ? x : t.CaoSan, ong = e.ColumnIndex == 2 ? x : t.CaoOng;
            if (double.IsNaN(san))
            {
                // tầng 2 trở đi chưa có cao sàn: chỉ ghi cao tim ống, KHÔNG gán sàn = 0 (trùng cao độ tầng 1 ⇒ ống đứng dài 0)
                if (i > 0) { t.CaoOng = ong; ToO(r.Cells[1], NEN_CAM, "Thiếu — bắt buộc từ tầng 2"); CapNhatNut(); return; }
                san = 0;
            }
            HoanLai(delegate { PhienThuyLuc.SuaTang(i, san, ong); MoLai(); });
        }

        void XoaTang()
        {
            int i = gTang.CurrentCell == null ? -1 : gTang.CurrentCell.RowIndex;
            if (i < 0) { MessageBox.Show("Chọn một dòng tầng cần xoá.", "TKPCCC — Thủy lực"); return; }
            if (PhienThuyLuc.TangNhap.Count <= 1) { MessageBox.Show("Phải còn ít nhất một tầng.", "TKPCCC — Thủy lực"); return; }
            if (MessageBox.Show("Xoá " + PhienThuyLuc.TenTang(PhienThuyLuc.TangNhap[i].Ten) + "? Khung, gốc và cao độ đã nhập của tầng này sẽ mất.", "TKPCCC — Thủy lực", MessageBoxButtons.OKCancel) != DialogResult.OK) return;
            PhienThuyLuc.XoaTang(i);
            MoLai();
        }

        void ChonTang(int i)
        {
            if (DoiTheoBanVe()) { MoLai(); return; } // vừa thay bảng tầng: dòng i không còn là tầng người dùng bấm
            PhienThuyLuc.TangDangChon = i;
            GuiLenh("PCCC_TT_TANG", true, null, BaoHuy);
        }

        // ----- Quét, Tính, Vẽ, Thuyết minh, Nguồn / Vùng -----
        void Quet()
        {
            if (ConOSai()) return;
            if (DoiTheoBanVe()) { MoLai(); the.SelectedTab = tTang; return; } // cho người dùng thấy khung sắp quét
            int iThieu;
            string thieu = PhienThuyLuc.ThieuTang(PhienThuyLuc.TangNhap, out iThieu);
            if (thieu != "")
            {
                the.SelectedTab = tTang;
                NapTang();
                MessageBox.Show(thieu + " (ô cam, thẻ Tầng).", "TKPCCC — Thủy lực");
                return;
            }
            thongBao = "";
            if (!BanVeKhac()) GhiNhan(false);
            DuLieuQuet cu = PhienThuyLuc.DuLieu;
            Action sau = delegate
            {
                PhienThuyLuc.TuHopThoai = false;
                if (PhienThuyLuc.DuLieu != cu) { the.SelectedTab = tQuet; return; }
                MessageBox.Show("Chưa quét được, số liệu cũ giữ nguyên. " + (PhienThuyLuc.CauLenh != "" ? PhienThuyLuc.CauLenh : "Lệnh bị huỷ hoặc báo lỗi: đọc dòng lệnh AutoCAD (phím F2)."), "TKPCCC — Thủy lực");
            };
            if (GuiLenh("PCCC_TT_THUYLUC", false, sau, sau)) PhienThuyLuc.TuHopThoai = true; // lệnh chạy sau khi hàm này xong; không gửi được thì không để cờ treo
        }

        bool CanPhien(string viec)
        {
            if (PhienThuyLuc.DuLieu == null || PhienThuyLuc.Mang == null)
            {
                MessageBox.Show("Chưa có dữ liệu quét: bấm Quét bản vẽ trước khi " + viec + ".", "TKPCCC — Thủy lực");
                return false;
            }
            if (BanVeKhac())
            {
                MessageBox.Show("Số liệu đang có là của bản vẽ khác (" + TenBanVeCu() + "): bấm Quét bản vẽ cho bản vẽ đang mở.", "TKPCCC — Thủy lực");
                return false;
            }
            return true;
        }

        bool CoKetQua(string viec)
        {
            KetQuaMang kq = PhienThuyLuc.KetQua;
            if (!CanPhien(viec)) return false;
            if (kq != null && kq.Loi.Count == 0 && kq.So != null) return true;
            MessageBox.Show("Bấm Tính (không còn lỗi) trước khi " + viec + ".", "TKPCCC — Thủy lực");
            return false;
        }

        /// Gửi lệnh, xong thì nạp lại trang. cat = lệnh chờ bấm điểm: cất cửa sổ (che gần hết bản vẽ) tới lúc lệnh xong hoặc huỷ.
        /// Phiên không đổi gì (Esc, lệnh báo lỗi) ⇒ khongDoi thay cho xong; số liệu cũ còn nguyên. Câu báo của lệnh (PhienThuyLuc.CauLenh) hiện ở dòng trạng thái. false = không gửi được.
        bool GuiLenh(string lenh, bool cat, Action xong, Action khongDoi)
        {
            if (AcApp.DocumentManager.MdiActiveDocument == null) { MessageBox.Show("Chưa mở bản vẽ nào trong AutoCAD.", "TKPCCC — Thủy lực"); return false; }
            if (khoa.Enabled) return false;
            khoa.Start();
            CapNhatNut();
            PhienThuyLuc.CauLenh = "";
            Form f = cat ? FindForm() : null;
            bool doi = false;
            Action nghe = delegate { doi = true; };
            PhienThuyLuc.DaDoi += nghe;
            if (f != null) f.Hide();
            GiaoDien.GuiLenh(lenh + " ", lenh, delegate
            {
                PhienThuyLuc.DaDoi -= nghe;
                if (f != null && !f.IsDisposed) { f.Show(); f.Activate(); }
                if (IsDisposed) return;
                khoa.Stop();
                thongBao = PhienThuyLuc.CauLenh ?? "";
                choY = thongBao.StartsWith("Đã ", StringComparison.Ordinal) ? "" : thongBao; // "Đã vẽ…" là xong việc; câu khác là lý do dừng
                MoLai();
                Action sau = doi ? xong : khongDoi;
                if (sau != null) sau();
            });
            return true;
        }

        // Handle đối tượng của một dòng thẻ Đoạn ống (khoá: "<handle>#<cạnh>", "hong:<handle tủ>", "dung:<trục>#<tầng>"); null = máy tự nối, không có nét
        static string HandleDoan(string khoa)
        {
            if (khoa == null) return null;
            if (khoa.StartsWith("hong:", StringComparison.Ordinal)) return khoa.Substring(5);
            string dau = khoa.Substring(0, Math.Max(0, khoa.LastIndexOf('#')));
            List<string> ds;
            if (!dau.StartsWith("dung:", StringComparison.Ordinal)) return dau;
            return PhienThuyLuc.Mang != null && PhienThuyLuc.Mang.KyHieuDung.TryGetValue(dau, out ds) && ds.Count > 0 ? ds[0] : null;
        }

        // Phóng bản vẽ tới một đối tượng rồi chọn sáng nó; cửa sổ thu nhỏ vì che đúng giữa màn hình.
        void PhongToi(string handle)
        {
            if (!CanPhien("tìm trên bản vẽ")) return;
            if (string.IsNullOrEmpty(handle) || !Regex.IsMatch(handle, "^[0-9A-Za-z]+$")) { thongBao = "Đoạn này do máy tự nối, không có nét trên bản vẽ."; CapNhatNut(); return; }
            Form f = FindForm();
            if (f != null) f.WindowState = FormWindowState.Minimized;
            GiaoDien.GuiLenh("((lambda (e) (if (and e (entget e)) (progn (command \"_.ZOOM\" \"_O\" e \"\") (sssetfirst nil (ssadd e))) (princ \"\\n[TKPCCC] Doi tuong khong con tren ban ve: quet lai.\")) (princ)) (handent \"" + handle + "\"))\n", null, null);
        }

        void BaoHuy() { if (PhienThuyLuc.CauLenh != "") return; thongBao = "Chưa đổi gì (lệnh bị huỷ): số liệu cũ giữ nguyên."; choY = thongBao; CapNhatNut(); }

        void GuiLenhCanQuet(string lenh)
        {
            if (!CanPhien(lenh == "PCCC_TT_NGUON" ? "đổi nguồn" : "đổi vùng tính")) return;
            GuiLenh(lenh, true, null, BaoHuy);
        }

        void Tinh()
        {
            if (!CanPhien("tính") || ConOSai()) return;
            if (ThieuMang()) { the.SelectedTab = tQuet; MessageBox.Show(TomTatQuet(), "TKPCCC — Thủy lực"); return; }
            if (PhienThuyLuc.DsThamSo == null) { MessageBox.Show("Chưa có tham số: bấm Quét bản vẽ.", "TKPCCC — Thủy lực"); return; }
            if (!BanQuyen.ChoChay()) { MessageBox.Show("Bản quyền TKPCCC chưa hợp lệ: chạy PCCC_BANQUYEN.", "TKPCCC — Thủy lực"); return; }
            KetQuaMang kq = PhienThuyLuc.Tinh();
            thongBao = "";
            MoLai();
            if (kq == null) return;
            if (kq.Loi.Count > 0)
            {
                StringBuilder sb = new StringBuilder("Chưa tính được — sửa các mục sau:\n");
                for (int i = 0; i < kq.Loi.Count && i < 15; i++) sb.Append("\n• ").Append(DeDoc(kq.Loi[i])).Append("\n   → ").Append(ViecCanLam(kq.Loi[i]));
                if (kq.Loi.Count > 15) sb.Append("\n… và ").Append(kq.Loi.Count - 15).Append(" lỗi nữa (thẻ Kết quả).");
                the.SelectedTab = tKq;
                MessageBox.Show(sb.ToString(), "TKPCCC — Thủy lực");
                return;
            }
            the.SelectedTab = tKq;
        }

        void ThuyetMinh()
        {
            if (!CoKetQua("lập thuyết minh")) return;
            BanVeKhac(); // bản vẽ vừa lưu tên khác: thuyết minh ghi tên mới, vào thư mục mới
            string f = PhienThuyLuc.GhiThuyetMinh(null);
            thongBao = "Đã ghi thuyết minh: " + f;
            CapNhatNut();
            try { Process.Start(f); }
            catch (Exception ex) { MessageBox.Show("Đã ghi " + f + " nhưng không mở được trình duyệt: " + ex.Message, "TKPCCC — Thuyết minh"); }
        }

        // ----- Số quét được -----
        void DongQuet(string muc, string so, string ma, bool canXem)
        {
            int r = gQuet.Rows.Add(muc, so);
            maQuet.Add(ma);
            if (so.Length > 60) { gQuet.Rows[r].Cells[1].Style.WrapMode = DataGridViewTriState.True; gQuet.Rows[r].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleLeft; }
            if (canXem) gQuet.Rows[r].DefaultCellStyle.BackColor = NEN_CAM_NHAT;
            if (canXem) gQuet.Rows[r].DefaultCellStyle.ForeColor = Color.Black;
        }

        void CaoUngVien() { pUv.Height = Math.Min(80 + (gUv.Rows.Count + 1) * gUv.RowTemplate.Height, tQuet.ClientSize.Height * 6 / 10); }

        void NapUngVien()
        {
            XoaHang(gUv);
            List<UngVien> ds = PhienThuyLuc.DuLieu == null ? new List<UngVien>() : PhienThuyLuc.DuLieu.UngVien;
            foreach (UngVien u in ds)
            {
                bool goiY = !u.DaDung && !u.NguoiDung && u.Nhan != "";
                int r = gUv.Rows.Add((u.Khoa.StartsWith("K:", StringComparison.Ordinal) ? "Block " : "Layer ") + u.Ten, u.So, NHAN_CHU[Math.Max(0, Array.IndexOf(NHAN_MA, u.Nhan))],
                    u.NguoiDung ? "Bạn chọn" : u.DaDung ? "Đang dùng" : goiY ? "Gợi ý, chưa dùng" : "Chưa nhận", u.LyDo);
                gUv.Rows[r].Tag = u;
                if (goiY) ToO(gUv.Rows[r].Cells[2], NEN_CAM, "Máy đoán, chưa dùng: đúng thì bấm Nhận và quét lại");
            }
            pUv.Visible = ds.Count > 0;
            CaoUngVien();
        }

        void NhanUngVien()
        {
            GhiNhan(true);
            Quet();
        }

        // ô Nhận là khác lúc nạp = người dùng vừa đổi: ghi lại; ô máy gợi ý mà không ai đụng thì chỉ nút Nhận và quét lại mới nhận
        void GhiNhan(bool caGoiY)
        {
            foreach (DataGridViewRow r in gUv.Rows)
            {
                UngVien u = (UngVien)r.Tag;
                string ma = NHAN_MA[Math.Max(0, Array.IndexOf(NHAN_CHU, O(r, 2)))];
                if (ma != u.Nhan || (caGoiY && !u.DaDung)) PhienThuyLuc.DatNhan(u.Khoa, ma); // máy đang dùng đúng thì để máy tự nhận, không ghim
            }
        }

        void NapQuet()
        {
            NapUngVien();
            XoaHang(gQuet);
            maQuet.Clear();
            DuLieuQuet dq = PhienThuyLuc.DuLieu;
            MangOng m = PhienThuyLuc.Mang;
            if (dq == null) { DongQuet("Chưa quét bản vẽ", "Nhập bảng tầng rồi bấm Quét bản vẽ", "TL_QUET", false); return; }
            if (!string.IsNullOrEmpty(dq.DonVi)) DongQuet("Đơn vị bản vẽ", dq.DonVi, "TL_QUET", dq.DonVi.Contains("máy")); // máy đã đổi / máy đoán: chiều dài sai theo hệ số nếu đoán sai
            bool[] noiNguon = NutNoiNguon(m);
            for (int t = 0; t < dq.Tang.Count; t++)
            {
                string ten = PhienThuyLuc.TenTang(dq.Tang[t].Ten) + " (sàn " + SoVn.VietGon(dq.Tang[t].CaoSan, 3) + " m): ";
                int dau = 0, doan = 0, thieu = 0, dung = 0, hong = 0;
                SortedDictionary<int, double> theoDn = new SortedDictionary<int, double>();
                Action<int, double> cong = delegate(int dn, double l) { double cu; theoDn.TryGetValue(dn, out cu); theoDn[dn] = cu + l; if (dn <= 0) thieu++; };
                foreach (DauTho d in dq.Dau) if (d.Tang == t) dau++;
                foreach (DoanTho d in dq.Doan)
                {
                    if (d.Tang != t || d.BoQua) continue;
                    doan++;
                    if (m == null) cong(d.Dn, double.IsNaN(d.LCung) ? Math.Sqrt((d.X2 - d.X1) * (d.X2 - d.X1) + (d.Y2 - d.Y1) * (d.Y2 - d.Y1)) : d.LCung);
                }
                if (m != null) foreach (DoanMang d in m.Doan) if (!d.OngDung && d.Khoa != MangOng.KHOA_NGUON_AO && m.Nut[d.Tu].Tang == t) cong(d.Dn, d.L); // DN của mạng: đã đọc chữ DN trên bản vẽ
                foreach (OngDungTho o in dq.OngDung) if (o.Tang == t) dung++;
                foreach (HongTho h in dq.Hong) if (h.Tang == t) hong++;
                StringBuilder sb = new StringBuilder();
                foreach (KeyValuePair<int, double> kv in theoDn)
                    sb.Append(sb.Length > 0 ? "; " : "").Append(kv.Key > 0 ? "DN" + kv.Key : "chưa DN").Append(": ").Append(SoVn.Viet(kv.Value, 1)).Append(" m");
                DongQuet(ten + "đầu phun", dau.ToString(), "TL_QUET", dau == 0);
                if (noiNguon != null)
                {
                    int nhan = 0, khong = 0;
                    foreach (NutMang n in m.Nut)
                        if (n.Loai == LoaiNut.DauPhun && n.Tang == t) { if (noiNguon[n.Id]) nhan++; else khong++; }
                    DongQuet(ten + "đầu phun nối nguồn sprinkler · không nối", nhan + " · " + khong, "TL_QUET_ROI", khong > 0);
                }
                DongQuet(ten + "đoạn ống", doan.ToString(), "TL_QUET", doan == 0);
                DongQuet(ten + "tổng dài theo DN (mặt bằng)", sb.Length > 0 ? sb.ToString() : "—", "TL_QUET", false);
                DongQuet(ten + "đoạn thiếu DN", thieu.ToString(), "TL_QUET_THIEU_DN", thieu > 0);
                DongQuet(ten + "ký hiệu ống đứng", dung.ToString(), "TL_QUET", false);
                DongQuet(ten + "tủ họng", hong.ToString(), "TL_QUET", false);
            }
            string[] maK = { "xdata", "thuoc_tinh", "chu", "ten_block", "ghi_chu", "nhap", "" }, tenK = { "gán sẵn", "thuộc tính block", "nhãn cạnh đầu", "tên block", "ghi chú chung", "sửa tay", "chưa có (lấy K ở thẻ Tham số)" };
            List<string> nk = new List<string>();
            for (int i = 0; i < maK.Length; i++) { int n = dq.Dau.FindAll(d => (d.NguonK ?? "") == maK[i]).Count; if (n > 0) nk.Add(n + " " + tenK[i]); }
            DongQuet("K đầu phun lấy từ", nk.Count == 0 ? "—" : string.Join("; ", nk.ToArray()), "TL_SUA_K", dq.Dau.Exists(d => d.NguonK != "xdata" && d.NguonK != "thuoc_tinh" && d.NguonK != "nhap"));
            if (m != null)
            {
                int dungNoi = 0;
                foreach (DoanMang d in m.Doan) if (d.OngDung) dungNoi++;
                DongQuet("Đầu phun không nối ống", m.DauLe.Count.ToString(), "TL_QUET_DAU_LE", m.DauLe.Count > 0);
                DongQuet("Phần mạng không nối nguồn", m.SoThanhPhanRoi.ToString(), "TL_QUET_ROI", m.SoThanhPhanRoi > 0);
                DongQuet("Đoạn ống đứng đã nối", dungNoi.ToString(), "TL_QUET", false);
                DongQuet("Nút / đoạn của mạng", m.Nut.Count + " / " + m.Doan.Count, "TL_QUET", false);
            }
            DongQuet("Đầu phun trong block khác (cần EXPLODE), ống trong block lồng", dq.SoDauTrongBlock + " · " + dq.SoOngTrongBlock, "TL_QUET_TRONG_BLOCK",
                dq.SoDauTrongBlock + dq.SoOngTrongBlock > 0);
            string[] tenBo = { "Bản vẽ tham chiếu (xref)", "Block chèn thành mảng (MINSERT)", "Đối tượng bỏ qua", "Cạnh cong của ống" };
            int[] soBo = { dq.SoXref, dq.SoMInsert, dq.SoBoQua, dq.SoCung };
            for (int i = 0; i < soBo.Length; i++) if (soBo[i] > 0) DongQuet(tenBo[i], soBo[i].ToString(), "TL_QUET_TRONG_BLOCK", i < 2);
            foreach (string c in dq.CanhBao) DongQuet("Cảnh báo quét", DeDoc(c), "TL_QUET", true);
            if (m != null && !ThieuMang()) foreach (string c in m.CanhBao) DongQuet("Cảnh báo mạng", DeDoc(c), "TL_QUET", true);
        }

        // ----- Tham số -----
        void NapThamSo()
        {
            List<ThamSo> ds = PhienThuyLuc.DsThamSo;
            if (ds == null) { if (dsDangNap != null || luoiTs.Tag == null) { luoiTs.Nap(new List<ThamSo>()); luoiTs.Tag = "rong"; } dsDangNap = null; }
            else if (!ReferenceEquals(ds, dsDangNap)) { luoiTs.Nap(ds); dsDangNap = ds; luoiTs.Tag = "co"; }
            else luoiTs.LamMoi();
            DuLieuQuet dq = PhienThuyLuc.DuLieu;
            if (dq == null) { lNguonVung.Text = "Nguồn: — · Vùng: — (quét trước)"; return; }
            MangOng m = PhienThuyLuc.Mang;
            string chon = m != null && m.NutNguon >= 0 ? "máy chọn tại " + Diem(new double[] { m.Nut[m.NutNguon].X, m.Nut[m.NutNguon].Y, m.Nut[m.NutNguon].Tang }) + ", kiểm ở thẻ 3D" : "chưa có";
            lNguonVung.Text = "Nguồn sprinkler: " + (dq.Nguon == null ? chon : Diem(dq.Nguon)) + string.Concat(dq.NguonThem.ConvertAll(p => " + " + Diem(p)).ToArray()) + " · nguồn họng riêng: " + Diem(dq.NguonHong) + " · Vùng: " + ChuVung(dq);
        }

        static string Diem(double[] p)
        {
            if (p == null || p.Length < 2) return "máy tự chọn";
            return SoVn.VietGon(p[0], 2) + "; " + SoVn.VietGon(p[1], 2) + " (m, từ gốc tầng" + (p.Length > 2 ? " " + ((int)p[2] + 1) : "") + ")";
        }

        static string ChuVung(DuLieuQuet dq)
        {
            if (dq.CachVung == "DaGiac" || dq.CachVung == "Chon")
                return (dq.CachVung == "DaGiac" ? "đa giác bấm" : "polyline chọn") + " (" + (dq.DaGiac == null ? 0 : dq.DaGiac.Count) + " đỉnh"
                    + (dq.TangVung >= 0 ? ", tầng " + (dq.TangVung + 1) : "") + ")";
            return "tự động";
        }

        void SuaThamSo(ThamSo ts)
        {
            List<ThamSo> ds = PhienThuyLuc.DsThamSo;
            if (ds == null) return;
            ThamSoTl.CapNhatTraBang(ds);
            luoiTs.LamMoi();
            if (ts != null && ts.Ma.StartsWith("TL_SD_", StringComparison.Ordinal)) PhienThuyLuc.VeAnh(); else BoKetQua(); // ô Sơ đồ chỉ đổi hình vẽ
            if (ts != null && ts.Ma == "TL_LOAI_ONG")
            {
                // hàng B.2 đã chọn (tay / _hang_ong) của loại cũ: bỏ để Tính khớp hàng lưới hiện (DocVao ưu tiên HangOng); giữ DN loại mới không có
                string loai = LoaiOng();
                List<int> bo = new List<int>();
                foreach (KeyValuePair<int, HangB2> kv in PhienThuyLuc.HangOng)
                    if (kv.Value != null && kv.Value.Loai != loai && Bang7336.CacHangB2(loai, kv.Key).Count > 0) bo.Add(kv.Key);
                foreach (int dn in bo) PhienThuyLuc.HangOng.Remove(dn);
                dangNap = true; try { NapOng(); } finally { dangNap = false; }
            }
            if (ts != null && ts.Ma == "TL_VE_BOM_SO_TRUC") { dangNap = true; try { NapVeBom(); } finally { dangNap = false; } }
            if (ts != null && ts.Ma == "TL_K_DV") { dangNap = true; try { NapK(); } finally { dangNap = false; } }
            CapNhatNut();
        }

        // nút cùng thành phần liên thông với nguồn sprinkler (null = chưa có mạng / chưa có nguồn)
        static bool[] NutNoiNguon(MangOng m)
        {
            if (m == null || m.NutNguon < 0 || m.NutNguon >= m.Nut.Count) return null;
            bool[] da = new bool[m.Nut.Count];
            Stack<int> s = new Stack<int>();
            da[m.NutNguon] = true; s.Push(m.NutNguon);
            while (s.Count > 0)
            {
                int u = s.Pop();
                foreach (int d in m.Nut[u].Ke)
                {
                    int v = m.Doan[d].Khac(u);
                    if (v >= 0 && v < da.Length && !da[v]) { da[v] = true; s.Push(v); }
                }
            }
            return da;
        }

        void ChonH56()
        {
            List<ThamSo> ds = PhienThuyLuc.DsThamSo;
            if (ds == null) { MessageBox.Show("Chưa có tham số: bấm Quét bản vẽ.", "TKPCCC — Thủy lực"); return; }
            List<HangH56> h = Bang7336.CacHangH56();
            if (h.Count == 0) { MessageBox.Show("File dữ liệu thiếu Bảng H.5/H.6 (thuy_luc_7336.json).", "TKPCCC — Thủy lực"); return; }
            List<string[]> hang = new List<string[]>();
            foreach (HangH56 x in h)
                hang.Add(new string[] { x.Bang, x.DoiTuong, x.DieuKien, x.SoTia.ToString(), SoVn.VietGon(x.Q, 2), SoVn.VietGon(x.QThem, 2), x.Nguon });
            int i = TrangTinhNhanh.ChonTrongBang(this, "QCVN 10:2025 Bảng H.5 / H.6 — chọn dòng", "Chọn dòng đúng đối tượng ⇒ điền Số tia, q tối thiểu 1 tia, lưu lượng tăng thêm.",
                new string[] { "Bảng", "Đối tượng", "Điều kiện", "Số tia", "q 1 tia (l/s)", "Q thêm (l/s)", "Căn cứ" }, hang, -1);
            if (i < 0) return;
            // dòng H.2.3 "lưu lượng tăng thêm" không ghi số tia / q (JSON null ⇒ 0): giữ số tia, q đã chọn
            if (h[i].SoTia > 0) Dat(ds, "TL_HONG_SO_TIA", h[i].SoTia.ToString(), h[i]);
            if (h[i].Q > 0) Dat(ds, "TL_HONG_Q_MIN", SoVn.VietGon(h[i].Q, 3), h[i]);
            Dat(ds, "TL_HONG_Q_THEM", SoVn.VietGon(h[i].QThem, 3), h[i]);
            SuaThamSo(null);
        }

        static void Dat(List<ThamSo> ds, string ma, string gt, HangH56 h)
        {
            ThamSo t = ThamSoTl.Tim(ds, ma);
            if (t == null) return;
            t.GiaTri = gt; t.Nguon = NguonSo.Nhap;
            t.CanCu = "QCVN 10:2025 " + h.Bang + (string.IsNullOrEmpty(h.Nguon) ? "" : " [" + h.Nguon + "]");
        }

        // ----- Đoạn ống -----
        void NapDoan()
        {
            XoaHang(gDoan);
            MangOng m = PhienThuyLuc.Mang;
            if (m == null) return;
            Dictionary<int, NutMang> nut = new Dictionary<int, NutMang>();
            foreach (NutMang n in m.Nut) nut[n.Id] = n;
            Dictionary<string, int> dong = new Dictionary<string, int>();
            foreach (DoanMang d in m.Doan)
            {
                string khoa = d.Khoa ?? "";
                if (khoa.Length == 0 || khoa == MangOng.KHOA_NGUON_AO) continue;
                int r;
                if (dong.TryGetValue(khoa, out r))
                {
                    double l = SoVn.DocSoNhap(O(gDoan.Rows[r], 4));
                    gDoan.Rows[r].Cells[4].Value = SoVn.VietGon((double.IsNaN(l) ? 0 : l) + d.L, 2);
                    if (!string.IsNullOrEmpty(d.Nhan)) gDoan.Rows[r].Cells[3].Value = (O(gDoan.Rows[r], 3) + " " + d.Nhan).Trim();
                    continue;
                }
                NutMang n0;
                string tang = nut.TryGetValue(d.Tu, out n0) ? (n0.Tang + 1).ToString() : "";
                string loai = d.OngDung ? "ống đứng" : d.NhanhHong ? "nhánh họng" : "ống";
                r = gDoan.Rows.Add(TenDoan(khoa), loai, tang, d.Nhan ?? "", SoVn.VietGon(d.L, 2), d.Dn > 0 ? d.Dn.ToString() : "", NguonDn(d.NguonDn));
                gDoan.Rows[r].Tag = khoa;
                dong[khoa] = r;
                if (d.Dn <= 0) ToO(gDoan.Rows[r].Cells[5], NEN_CAM, "Thiếu DN — nhập DN (lỗi chặn khi tính)");
                else if (d.NguonDn == "chu" || d.NguonDn == "lan" || d.NguonDn == "") ToO(gDoan.Rows[r].Cells[5], NEN_CAM_NHAT, "DN đoán (chữ gần ống / lan từ ống liền / mặc định) — kiểm lại");
            }
        }

        static string NguonDn(string n)
        {
            switch (n ?? "")
            {
                case "xdata": return "đã gán trên bản vẽ";
                case "layer": return "layer";
                case "chu": return "chữ DN (đoán)";
                case "lan": return "theo ống liền (đoán)";
                case "nhap": return "Nhập";
                default: return "—";
            }
        }

        void SuaDoan(object s, DataGridViewCellEventArgs e)
        {
            if (dangNap || e.RowIndex < 0 || e.ColumnIndex != 5) return;
            DataGridViewRow r = gDoan.Rows[e.RowIndex];
            string khoa = r.Tag as string;
            if (khoa == null) return;
            string chu = O(r, 5), loi;
            bool dangDo = HetSai(r.Cells[5]);
            DoanMang dc = null;
            if (PhienThuyLuc.Mang != null) foreach (DoanMang d in PhienThuyLuc.Mang.Doan) if (d.Khoa == khoa) { dc = d; break; }
            if (chu == "")
            {
                // xoá trống = bỏ DN sửa tay, trả DN của bản vẽ; chưa sửa tay thì nạp lại số cũ (ô thiếu DN vốn trống: chỉ đi qua)
                if (PhienThuyLuc.DnDaSua(khoa)) HoanLai(delegate { PhienThuyLuc.SuaDn(khoa, 0); MoLai(); });
                else if (dangDo || (dc != null && dc.Dn > 0)) HoanLai(MoLai);
                return;
            }
            double x = DocDn(chu, out loi);
            if (double.IsNaN(x)) { BaoSai(r.Cells[5], "Đoạn " + TenDoan(khoa), loi); return; }
            int dn = (int)Math.Round(x);
            if (dc != null && dc.Dn == dn) { if (dangDo) HoanLai(MoLai); return; } // đi qua ô (EditOnEnter) / gõ lại đúng DN cũ: giữ nguồn DN (cờ "đoán") và kết quả
            HoanLai(delegate { PhienThuyLuc.SuaDn(khoa, dn); MoLai(); });
        }

        // ----- Đầu phun (K) -----
        void NapK()
        {
            XoaHang(gK);
            DuLieuQuet dq = PhienThuyLuc.DuLieu;
            if (dq == null) return;
            string dvMa = ThamSoTl.DvKMa(PhienThuyLuc.DsThamSo);
            gK.Columns[3].HeaderText = "K (" + ThamSoTl.DvKChu(PhienThuyLuc.DsThamSo) + ")";
            List<string> thuTu = new List<string>();
            Dictionary<string, List<DauTho>> nhom = new Dictionary<string, List<DauTho>>(StringComparer.Ordinal);
            foreach (DauTho d in dq.Dau)
            {
                string khoa = rbDauK.Checked ? d.Handle : (d.Ten ?? "");
                List<DauTho> ds;
                if (!nhom.TryGetValue(khoa, out ds)) { ds = new List<DauTho>(); nhom[khoa] = ds; thuTu.Add(khoa); }
                ds.Add(d);
            }
            if (!rbDauK.Checked) thuTu.Sort(StringComparer.OrdinalIgnoreCase);
            foreach (string khoa in thuTu)
            {
                List<DauTho> ds = nhom[khoa];
                DauTho d0 = ds[0];
                bool cungK = true, cungNguon = true;
                SortedSet<int> tang = new SortedSet<int>();
                List<string> handle = new List<string>();
                foreach (DauTho d in ds)
                {
                    handle.Add(d.Handle); tang.Add(d.Tang + 1);
                    if (d.NguonK != d0.NguonK) cungNguon = false;
                    if (!(double.IsNaN(d.K) && double.IsNaN(d0.K)) && !(Math.Abs(d.K - d0.K) <= 1e-9 * Math.Max(1, Math.Abs(d0.K)))) cungK = false;
                }
                string ten = rbDauK.Checked ? (d0.Ten ?? "") + " · " + d0.Handle : (khoa == "" ? "(không tên)" : khoa);
                string chuK = !cungK ? "nhiều giá trị" : KGhiChu.HienK(d0.K, dvMa);
                string chuLoi = !cungK ? "" : double.IsNaN(d0.K) ? "theo ô K ở thẻ Tham số" : SoVn.VietGon(d0.K, 4);
                string tg = string.Join(", ", new List<int>(tang).ConvertAll(x => x.ToString()).ToArray());
                int r = gK.Rows.Add(ten, tg, ds.Count.ToString(), chuK, chuLoi, !cungNguon ? "nhiều nguồn" : d0.NguonK == "nhap" ? "Sửa tay (chưa ghi bản vẽ)" : DeDoc(KGhiChu.TenNguon(d0.NguonK)));
                gK.Rows[r].Tag = handle;
                bool doan = !cungNguon || d0.NguonK == "" || KGhiChu.LaDoan(d0.NguonK);
                if (doan) ToO(gK.Rows[r].Cells[3], d0.NguonK == "" && cungNguon ? NEN_CAM : NEN_CAM_NHAT, "K đoán / mặc định — kiểm catalogue rồi nhập K; đúng K đang hiện thì gõ lại kèm đơn vị để xác nhận, vd 5,6gpm · 80lpm");
            }
        }

        void SuaK(object s, DataGridViewCellEventArgs e)
        {
            if (dangNap || e.RowIndex < 0 || e.ColumnIndex != 3) return;
            DataGridViewRow r = gK.Rows[e.RowIndex];
            List<string> handle = r.Tag as List<string>;
            if (handle == null) return;
            string chu = O(r, 3), dvMa = ThamSoTl.DvKMa(PhienThuyLuc.DsThamSo);
            bool dangDo = HetSai(r.Cells[3]);
            if (chu == "nhiều giá trị") return; // đi qua ô không sửa
            double k = double.NaN;
            if (chu != "")
            {
                k = KGhiChu.DocNhap(chu, dvMa);
                if (double.IsNaN(k)) { BaoSai(r.Cells[3], "Đầu phun " + O(r, 0), KGhiChu.LoiNhap(chu, dvMa, ThamSoTl.DvKChu(PhienThuyLuc.DsThamSo))); return; }
            }
            bool nhap = false, giong = true;
            foreach (DauTho d in PhienThuyLuc.DuLieu.Dau)
                if (handle.Contains(d.Handle))
                {
                    if (d.NguonK == "nhap") nhap = true;
                    if (double.IsNaN(k) ? !double.IsNaN(d.K) || d.NguonK != "" : !KGhiChu.GiuK(d, chu, k, dvMa)) giong = false;
                }
            if (double.IsNaN(k) ? !nhap : giong) { if (dangDo || !giong) HoanLai(MoLai); return; } // đi qua ô / gõ lại đúng K cũ / xoá ô chưa sửa tay: chỉ nạp lại số cũ
            HoanLai(delegate { PhienThuyLuc.SuaK(handle, k); MoLai(); });
        }

        void GhiK()
        {
            if (!CanPhien("ghi K vào bản vẽ")) return;
            if (PhienThuyLuc.KNhap.Count == 0) { MessageBox.Show("Chưa sửa K nào ở thẻ Đầu phun (K).", "TKPCCC — Thủy lực"); return; }
            GuiLenh("PCCC_TT_GHIK", false, null, null);
        }

        // ----- Ống theo DN -----
        string LoaiOng()
        {
            ThamSo t = PhienThuyLuc.DsThamSo == null ? null : ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_LOAI_ONG");
            return t != null && (t.GiaTri ?? "").IndexOf("hàn điện", StringComparison.OrdinalIgnoreCase) >= 0 ? "han_dien" : "khi_nuoc";
        }

        static string ChuHang(HangB2 h)
        {
            return "Ø" + SoVn.VietGon(h.Od, 1) + " × " + SoVn.VietGon(h.Day, 1) + " — K_T = " + SoVn.VietGon(h.Kt, 2)
                + (h.Loai == "han_dien" ? " (hàn điện)" : " (khí và nước)") + (h.MacDinh ? " *" : "") + (h.NgoaiNha ? " [ngoài nhà]" : "");
        }

        void NapOng()
        {
            XoaHang(gOng);
            hangOngDong.Clear();
            MangOng m = PhienThuyLuc.Mang;
            if (m == null) return;
            SortedDictionary<int, bool> dns = new SortedDictionary<int, bool>();
            foreach (DoanMang d in m.Doan) if (d.Dn > 0 && d.Khoa != MangOng.KHOA_NGUON_AO) dns[d.Dn] = true;
            foreach (DoanVeBom d in PhienThuyLuc.VeBom) if (d.Dn > 0) dns[d.Dn] = true;
            string loai = LoaiOng();
            try
            {
                foreach (int dn in dns.Keys)
                {
                    List<HangB2> ds = Bang7336.CacHangB2(loai, dn);
                    bool khac = false;
                    if (ds.Count == 0) { ds = Bang7336.CacHangB2(null, dn); khac = ds.Count > 0; }
                    int r = gOng.Rows.Add(dn.ToString(), null, "", "");
                    hangOngDong.Add(ds);
                    DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)gOng.Rows[r].Cells[1];
                    foreach (HangB2 h in ds) cb.Items.Add(ChuHang(h));
                    if (ds.Count == 0)
                    {
                        gOng.Rows[r].Cells[3].Value = "DN" + dn + " không có trong Bảng B.2: sửa DN ở thẻ Đoạn ống";
                        ToO(gOng.Rows[r].Cells[3], NEN_CAM, "");
                        continue;
                    }
                    HangB2 chon;
                    int k = -1;
                    if (PhienThuyLuc.HangOng.TryGetValue(dn, out chon) && chon != null)
                        for (int j = 0; j < ds.Count; j++)
                            if (ds[j].Loai == chon.Loai && Math.Abs(ds[j].Od - chon.Od) < 1e-9 && Math.Abs(ds[j].Day - chon.Day) < 1e-9) k = j;
                    if (k < 0) for (int j = 0; j < ds.Count; j++) if (ds[j].MacDinh) { k = j; break; }
                    if (k < 0) k = 0;
                    cb.Value = cb.Items[k];
                    gOng.Rows[r].Cells[2].Value = SoVn.VietGon(ds[k].DTrong(), 2);
                    gOng.Rows[r].Cells[3].Value = khac ? "Loại ống đã chọn không có DN" + dn + " ⇒ lấy loại kia (cảnh báo khi tính)" : "* = hàng mặc định";
                    if (khac) ToO(gOng.Rows[r].Cells[1], NEN_CAM, "Loại ống đã chọn không có DN này");
                }
            }
            catch (Exception ex)
            {
                XoaHang(gOng);
                hangOngDong.Clear();
                gOng.Rows.Add("", null, "", "Không đọc được Bảng B.2: " + ex.Message);
                hangOngDong.Add(new List<HangB2>());
            }
        }

        void ChonHangOng(object s, DataGridViewCellEventArgs e)
        {
            if (dangNap || e.RowIndex < 0 || e.ColumnIndex != 1 || e.RowIndex >= hangOngDong.Count) return;
            DataGridViewComboBoxCell cb = gOng.Rows[e.RowIndex].Cells[1] as DataGridViewComboBoxCell;
            if (cb == null || cb.Value == null) return;
            int k = cb.Items.IndexOf(cb.Value);
            List<HangB2> ds = hangOngDong[e.RowIndex];
            if (k < 0 || k >= ds.Count) return;
            PhienThuyLuc.HangOng[ds[k].Dn] = ds[k];
            gOng.Rows[e.RowIndex].Cells[2].Value = SoVn.VietGon(ds[k].DTrong(), 2);
            BoKetQua();
            CapNhatNut();
        }

        // ----- Về bơm -----
        void NapVeBom()
        {
            XoaHang(gVeBom);
            foreach (DoanVeBom d in PhienThuyLuc.VeBom)
                gVeBom.Rows.Add(d.Dn > 0 ? d.Dn.ToString() : "", SoVn.VietGon(d.L, 2), d.CaQ, d.Hut, double.IsNaN(d.KtGhiDe) ? "" : SoVn.VietGon(d.KtGhiDe, 4));
            ThamSo t = PhienThuyLuc.DsThamSo == null ? null : ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_VE_BOM_SO_TRUC");
            cbSoTruc.Enabled = t != null;
            cbSoTruc.SelectedItem = t != null && (t.GiaTri ?? "").Trim() == "2" ? "2" : "1";
        }

        void DoiSoTruc()
        {
            ThamSo t = PhienThuyLuc.DsThamSo == null ? null : ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_VE_BOM_SO_TRUC");
            if (t == null || cbSoTruc.SelectedItem == null) return;
            string v = cbSoTruc.SelectedItem.ToString();
            if (v == (t.GiaTri ?? "").Trim()) return;
            t.GiaTri = v; t.Nguon = NguonSo.Nhap;
            SuaThamSo(t);
        }

        // Ghi lưới Về bơm vào PhienThuyLuc.VeBom (dòng sai tô đỏ, chưa dùng; còn dòng đỏ thì Tính dừng).
        void GhiVeBom()
        {
            foreach (DataGridViewCell o in new List<DataGridViewCell>(oSai.Keys)) if (o.DataGridView == null || o.DataGridView == gVeBom) oSai.Remove(o); // ghi lại từ đầu; dòng vừa xoá: ô không còn lưới
            List<DoanVeBom> moi = new List<DoanVeBom>();
            int sai = 0; string nhac = "";
            foreach (DataGridViewRow r in gVeBom.Rows)
            {
                if (r.IsNewRow) continue;
                string sDn = O(r, 0), sL = O(r, 1), sKt = O(r, 4), loi, dong = "Về bơm dòng " + (r.Index + 1);
                if (sDn == "" && sL == "" && sKt == "") { foreach (int c in new int[] { 0, 1, 4 }) ToO(r.Cells[c], Color.Empty, ""); continue; } // xoá trống = bỏ dòng
                bool ok = true;
                double dn = DocDn(sDn, out loi);
                if (double.IsNaN(dn)) { BaoSai(r.Cells[0], dong, loi); ok = false; } else ToO(r.Cells[0], Color.Empty, "");
                double l = sL == "" ? double.NaN : DocSo(sL, "m", 0, L_MAX, out loi);
                if (sL == "") loi = "Thiếu L";
                if (double.IsNaN(l) || l <= 0) { BaoSai(r.Cells[1], dong, l <= 0 ? "L phải > 0" : loi); ok = false; }
                else { nhac = l < 1000 ? nhac : dong + ": L đọc là " + SoVn.Inv(l, 0) + " m (dấu chấm = phân cách nghìn)."; ToO(r.Cells[1], l < 1000 ? Color.Empty : NEN_CAM_NHAT, l < 1000 ? "" : nhac); }
                double kt = double.NaN;
                if (sKt != "")
                {
                    kt = DocSo(sKt, "", 1e-9, 1e12, out loi);
                    if (double.IsNaN(kt)) { BaoSai(r.Cells[4], dong, loi); ok = false; } else ToO(r.Cells[4], Color.Empty, "");
                }
                if (!ok) { sai++; continue; }
                DoanVeBom d = new DoanVeBom();
                d.Dn = (int)Math.Round(dn); d.L = l; d.KtGhiDe = kt;
                d.CaQ = r.Cells[2].Value is bool && (bool)r.Cells[2].Value;
                d.Hut = r.Cells[3].Value is bool && (bool)r.Cells[3].Value;
                moi.Add(d);
            }
            PhienThuyLuc.VeBom.Clear();
            PhienThuyLuc.VeBom.AddRange(moi);
            thongBao = "";
            BoKetQua();
            if (nhac != "") thongBao = nhac;
            if (sai > 0) thongBao = "Về bơm: " + sai + " dòng sai (ô đỏ) chưa dùng.";
            CapNhatNut();
        }

        // ----- Kết quả + phương án -----
        // Số liệu vừa đổi ở lưới nhập: kết quả cũ không còn đúng, bỏ khỏi thẻ Kết quả, hình 3D, thuyết minh. Chỉ nạp lại hai chỗ đó: lưới đang gõ giữ nguyên.
        void BoKetQua()
        {
            if (!PhienThuyLuc.BoKetQua()) return;
            thongBao = "Số liệu đã đổi, kết quả cũ đã bỏ: bấm Tính.";
            NapKetQua();
            k3d.Nap(PhienThuyLuc.MoHinh);
        }

        static string DeDoc(string s) { return LuoiThamSo.DeDoc(PhienThuyLuc.DsThamSo, Regex.Replace(s ?? "", @"\s*\[KBT:\d+\]", "")); }

        // Khoá đoạn ống viết cho người đọc: "hong:1935" ⇒ "tủ 1935", "dung:OD1#0" ⇒ "trục OD1#0"
        static string TenDoan(string khoa) { return khoa.Replace("hong:", "tủ ").Replace("dung:", "trục "); }

        static string ViecCanLam(string loi)
        {
            if (loi.StartsWith("lỗi nội bộ", StringComparison.Ordinal)) return "Lỗi của plugin: lưu bản vẽ, gửi kèm câu này cho người làm plugin";
            if (loi.StartsWith("Về bơm", StringComparison.Ordinal)) return "Thẻ Về bơm: sửa dòng đó";
            ThamSo t = PhienThuyLuc.DsThamSo == null ? null : ThamSoTl.Tim(PhienThuyLuc.DsThamSo, Regex.Match(loi, "TL_[A-Z0-9_]+").Value);
            if (t != null) return "Thẻ Tham số: " + (t.LuaChon != null ? "chọn" : "nhập") + " ô \"" + t.Ten + "\"";
            if (loi.Contains("DN")) return "Thẻ Đoạn ống: nhập DN ở ô cam, hoặc ghi chữ DN cạnh ống rồi quét lại";
            if (loi.Contains("đa giác")) return "Nút Vùng tính…: bấm lại vùng ôm các đầu phun";
            if (loi.Contains("đầu phun") || loi.Contains("tủ") || loi.Contains("họng")) return "Thẻ Số quét được: xem dòng không nối nguồn; nối liền nét ống rồi quét lại, hoặc nút Nguồn nước… bấm lại chỗ nước vào";
            if (loi.Contains("nguồn")) return "Nút Nguồn nước…: bấm chỗ nước vào mạng ống";
            if (loi.Contains("Quét") || loi.Contains("quét")) return "Bấm Quét bản vẽ";
            return "Xem thẻ Số quét được và thẻ Tham số";
        }

        void NapKetQua()
        {
            KetQuaMang kq = PhienThuyLuc.KetQua;
            List<BangKq> bang = new List<BangKq>();
            List<PhepKiem> kiem = null; // chưa tính / lỗi: không dựng thẻ "Kiểm tra (0)" trống đứng trước thẻ LỖI
            BangKq canhBao = null;
            lSo.Text = "";
            if (kq == null)
            {
                lKq.Text = PhienThuyLuc.Mang == null ? "Chưa quét." : "Chưa tính: nhập tham số (ô cam) rồi bấm Tính.";
                ToNen(lKq, Color.Empty);
            }
            else if (kq.Loi.Count > 0)
            {
                lKq.Text = "Chưa tính được: " + kq.Loi.Count + " lỗi. Làm theo cột Việc cần làm rồi bấm Tính.";
                ToNen(lKq, NEN_DO);
                BangKq b = new BangKq();
                b.Ten = "LỖI"; b.Cot = new string[] { "Lỗi", "Việc cần làm" };
                foreach (string l in kq.Loi) b.Them(MucDat.KhongDat, DeDoc(l), ViecCanLam(l));
                bang.Add(b);
            }
            else
            {
                List<string> cb = kq.CanhBao.FindAll(s => !s.StartsWith("Thông tin:", StringComparison.Ordinal)); // câu chỉ để biết: hiện cuối bảng, không đếm
                MucDat kl = kq.So == null ? MucDat.ThongTin : kq.So.KetLuan();
                lSo.Text = "P_bơm = " + SoVn.Viet(kq.PB, 3) + " MPa (" + SoVn.Viet(kq.PB_m, 1) + " m)   ·   Q bơm = " + SoVn.Viet(kq.Qbom, 2) + " l/s (" + SoVn.Viet(kq.Qbom * 3.6, 1)
                    + " m³/h)   ·   Bể " + SoVn.Viet(kq.WBe, 1) + " m³";
                lKq.Text = "Kết luận: " + SoTinh.ChuMuc(kl) + " · Q chữa cháy trong nhà = " + SoVn.Viet(kq.Qct, 2) + " l/s · v lớn nhất = " + SoVn.Viet(kq.VMax, 2) + " m/s" + (cb.Count > 0 ? " · đọc " + cb.Count + " câu ở thẻ CẢNH BÁO" : "");
                ToNen(lKq, kl == MucDat.KhongDat ? NEN_DO : kl == MucDat.CanhBao || cb.Count > 0 ? NEN_CAM_NHAT : Color.Empty);
                if (kq.CanhBao.Count > 0)
                {
                    canhBao = new BangKq();
                    canhBao.Ten = cb.Count > 0 ? "CẢNH BÁO (" + cb.Count + ")" : "LƯU Ý"; canhBao.Cot = new string[] { "Đọc trước khi dùng số ở trên" };
                    foreach (string c in cb) canhBao.Them(MucDat.CanhBao, DeDoc(c));
                    foreach (string c in kq.CanhBao) if (!cb.Contains(c)) canhBao.Them(MucDat.ThongTin, DeDoc(c));
                }
                BangKq pa = null;
                if (PhienThuyLuc.PhuongAn.Count > 0)
                {
                    try { pa = PhienThuyLuc.BangPhuongAn(); }
                    catch (Exception ex) { lKq.Text += " · không lập được bảng phương án: " + ex.Message; }
                }
                if (kq.So != null)
                {
                    foreach (BangKq b in kq.So.Bang) if (pa == null || b.Ten != pa.Ten) bang.Add(b);
                    kiem = kq.So.Kiem;
                }
                if (pa != null) bang.Add(pa);
            }
            luoiKq.Nap(bang, kiem, canhBao);
        }

        void LuuPa()
        {
            KetQuaMang kq = PhienThuyLuc.KetQua;
            if (kq == null || kq.Loi.Count > 0) { MessageBox.Show("Tính (không còn lỗi) trước khi lưu phương án.", "TKPCCC — Thủy lực"); return; }
            PhienThuyLuc.LuuPhuongAn(tenPa.Text.Trim());
            thongBao = "Đã lưu phương án \"" + kq.Ten + "\" (" + PhienThuyLuc.PhuongAn.Count + " phương án). Đổi nhóm / vùng rồi Tính để so tiếp.";
            dangNap = true;
            try { NapKetQua(); } finally { dangNap = false; }
            CapNhatNut();
        }

        void XoaPa()
        {
            string ten = tenPa.Text.Trim();
            if (ten.Length == 0) { MessageBox.Show("Gõ tên phương án cần xoá vào ô Tên phương án.", "TKPCCC — Thủy lực"); return; }
            int truoc = PhienThuyLuc.PhuongAn.Count;
            PhienThuyLuc.XoaPhuongAn(ten);
            thongBao = PhienThuyLuc.PhuongAn.Count < truoc ? "Đã xoá phương án \"" + ten + "\"." : "Không có phương án tên \"" + ten + "\".";
            dangNap = true;
            try { NapKetQua(); } finally { dangNap = false; }
            CapNhatNut();
        }

        // P, Q, z, DN, v của nút / đoạn có nhãn đó (chọn trên 3D hoặc bảng).
        static string MoTaNhan(string nhan)
        {
            KetQuaMang kq = PhienThuyLuc.KetQua;
            if (string.IsNullOrEmpty(nhan)) return "";
            if (kq == null || kq.Loi.Count > 0) return nhan + ": chưa có kết quả (bấm Tính)";
            foreach (KqNut n in kq.Nut)
                if (n.Nhan == nhan)
                    return "Nút " + nhan + ": z = " + SoVn.Viet(n.Z, 3) + " m; P = " + SoVn.Viet(n.P, 4) + " MPa" + (n.QDau > 0 ? "; q đầu = " + SoVn.Viet(n.QDau, 3) + " l/s" : "")
                        + (n.QBen > 0 ? "; Q nhánh bên = " + SoVn.Viet(n.QBen, 3) + " l/s" : "");
            foreach (KqDoan d in kq.Doan)
                if (d.Nhan == nhan)
                    return "Đoạn " + nhan + ": DN" + d.Dn + " (d = " + SoVn.Viet(d.D, 1) + " mm); L = " + SoVn.Viet(d.L, 2) + " m; Q = " + SoVn.Viet(d.Q, 3) + " l/s; v = "
                        + SoVn.Viet(d.V, 2) + " m/s; ΔP = " + SoVn.Viet(d.DeltaP, 4) + " MPa";
            return nhan;
        }
    }
}
