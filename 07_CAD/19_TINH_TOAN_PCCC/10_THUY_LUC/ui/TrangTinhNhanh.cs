// Chế độ TÍNH NHANH (không bản vẽ) của trang Thủy lực = lõi web thuy_luc.ts chép sang C# (LoiTs), KE_HOACH_THUY_LUC.md mục 1.3, 3.8.
// Lưới số liệu ThamSoTs (mỗi dòng có ?) + 4 lưới đoạn (nhánh trái, nhánh phải, ống chính, vòng) + nút Tính · q1 đạt Qmin · Tối ưu DN · Chọn số đầu ·
// Sơ bộ từ mặt bằng · Thuyết minh · ?. Lỗi số liệu hiện ở ô kết quả (không ném ra ngoài). C# 5.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public class TrangTinhNhanh : UserControl
    {
        const string DAI_GHI_CHU = "Khác web: " + TrinhBayTs.KHAC_WEB + ". " + TrinhBayTs.R4_BAT + ". " + TrinhBayTs.R4_TAT + ". " + TrinhBayTs.CC_LUU_Y;
        const int SO_HANG_TOI_DA = 8;  // như web chonSoDau(sl, soHangToiDa = 8)
        const int C_NHAN = 0, C_DN = 1, C_L = 2, C_KT = 3, C_CA = 4, C_HOI = 5;
        static readonly Color NEN_LOI = Color.FromArgb(255, 170, 170);

        // giữ qua các lần đóng, mở cửa sổ (cửa sổ chỉ có một): số đã gõ và bốn lưới đoạn (theo mã lưới)
        static readonly List<ThamSo> ds = ThamSoTs.TaoMacDinh();
        static readonly Dictionary<string, List<object[]>> doanDaGo = new Dictionary<string, List<object[]>>();
        readonly LuoiThamSo luoi = new LuoiThamSo();
        readonly DataGridView gTrai, gPhai, gChinh, gVong;
        readonly TextBox tomTat = new TextBox();
        readonly LuoiKetQua luoiKq = new LuoiKetQua();
        readonly TabControl the = new TabControl();
        readonly ToolTip goiY = new ToolTip();
        TabPage theKq;
        string fileMd;
        TsSoLieu slCuoi; TsKetQua kqCuoi;

        public TrangTinhNhanh()
        {
            Dock = DockStyle.Fill;
            fileMd = CuaSoTinhToan.FileTriThuc("10");

            Label ghiChu = new Label();
            ghiChu.AutoSize = true;
            ghiChu.Padding = new Padding(6, 2, 6, 2);
            ghiChu.BackColor = Color.FromArgb(255, 243, 205);
            ghiChu.ForeColor = Color.Black;
            ghiChu.Text = "Tính nhanh theo thuật toán lõi web (Excel mẫu); có vài điểm khác web, rê chuột vào đây để đọc.";
            goiY.AutoPopDelay = 30000;
            goiY.SetToolTip(ghiChu, LuoiThamSo.DeDoc(ds, DAI_GHI_CHU).Replace(". ", ".\n"));

            FlowLayoutPanel nut = CuaSoTinhToan.Dai();
            Nut(nut, "Tính", delegate { Tinh(); });
            Nut(nut, "q1 đạt Qmin", Q1DatQmin);
            Nut(nut, "Tối ưu DN", ToiUuDn);
            Nut(nut, "Chọn số đầu", ChonSoDau);
            Nut(nut, "Sơ bộ từ mặt bằng", SoBo);
            Nut(nut, "Thuyết minh", ThuyetMinh);
            Nut(nut, "?", delegate { CuaSoTroGiup.Mo(fileMd, null, "10 · Thủy lực — tính nhanh"); });

            luoi.FileMd = fileMd;
            luoi.Nap(ds);
            luoi.DaSua += delegate { SoLieuDoi(); };

            gTrai = LuoiDoan("TS_DOAN_TRAI");
            gPhai = LuoiDoan("TS_DOAN_PHAI");
            gChinh = LuoiDoan("TS_DOAN_CHINH");
            gVong = LuoiDoan("TS_DOAN_VONG");
            The(gTrai, "Nhánh trái (hàng I)");
            The(gPhai, "Nhánh phải (trống = đối xứng / một phía)");
            The(gChinh, "Ống chính về bơm");
            The(gVong, "Vòng (trống = không)");

            tomTat.Multiline = true;
            tomTat.ReadOnly = true;
            tomTat.ScrollBars = ScrollBars.Vertical;
            tomTat.Dock = DockStyle.Top;
            tomTat.Height = 130;
            tomTat.Font = GiaoDien.Chu;
            tomTat.BackColor = GiaoDien.The; // ô chỉ đọc mặc định nền hệ thống (sáng)
            tomTat.ForeColor = GiaoDien.ChuDam;
            tomTat.Text = "Nhập số liệu bên trái + các đoạn, rồi bấm Tính.";
            theKq = CuaSoTinhToan.The("Kết quả");
            luoiKq.Dock = DockStyle.Fill;
            theKq.Controls.Add(luoiKq);
            theKq.Controls.Add(tomTat);
            the.TabPages.Add(theKq);
            the.Dock = DockStyle.Fill;

            SplitContainer chia = new SplitContainer();
            chia.Dock = DockStyle.Fill;
            chia.Panel1.Controls.Add(luoi);
            chia.Panel2.Controls.Add(the);
            Controls.Add(chia);
            Controls.Add(nut);
            Controls.Add(CuaSoTinhToan.Dai(ghiChu));
            EventHandler dat = null;
            dat = delegate // lúc Load chưa có bề rộng thật; đủ chỗ cho cột Đơn vị, Nguồn ở cửa sổ 1280
            {
                if (chia.Width <= 700) return;
                chia.SizeChanged -= dat;
                chia.SplitterDistance = Math.Max(chia.Width * 45 / 100, Math.Min(550, chia.Width * 55 / 100));
            };
            chia.SizeChanged += dat;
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

        void The(DataGridView g, string ten)
        {
            TabPage p = CuaSoTinhToan.The(ten);
            p.Controls.Add(g);
            the.TabPages.Add(p);
        }

        // ---------- lưới đoạn (DN | L | K_T ghi đè | cả Q | nhãn | ?) ----------
        DataGridView LuoiDoan(string maLuoi)
        {
            DataGridView g = GiaoDien.Bang();
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            g.Tag = maLuoi;
            g.AllowUserToAddRows = true;
            g.AllowUserToDeleteRows = true;
            g.SelectionMode = DataGridViewSelectionMode.CellSelect;
            g.EditMode = DataGridViewEditMode.EditOnEnter;
            g.ShowCellToolTips = true;
            DataGridViewTextBoxColumn c;
            c = GiaoDien.Cot("Nhãn", 70, true); c.ReadOnly = false; g.Columns.Add(c);
            c = GiaoDien.Cot("DN (mm)", 70, true); c.ReadOnly = false; c.Tag = maLuoi; g.Columns.Add(c);
            c = GiaoDien.Cot("L (m)", 80, true); c.ReadOnly = false; c.Tag = "TS_DOAN_L"; g.Columns.Add(c);
            c = GiaoDien.Cot("K_T ghi đè (l⁶/s²)", 120, true); c.ReadOnly = false; c.Tag = "TS_DOAN_KT"; g.Columns.Add(c);
            DataGridViewCheckBoxColumn ca = new DataGridViewCheckBoxColumn();
            ca.HeaderText = "Cả Q"; ca.Width = 50; ca.Tag = "TS_DOAN_CA"; ca.SortMode = DataGridViewColumnSortMode.NotSortable;
            g.Columns.Add(ca);
            g.Columns.Add(LuoiThamSo.CotHoi());
            g.Columns[C_NHAN].ToolTipText = "Nhãn nút / đoạn (tùy chọn, hiện trong bảng)";
            g.Columns[C_KT].ToolTipText = "Trống = tra Bảng B.2 theo DN";
            List<object[]> cu;
            if (doanDaGo.TryGetValue(maLuoi, out cu)) foreach (object[] h in cu) g.Rows.Add(h);
            g.CellValueChanged += delegate(object s, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) { NhoDoan(g); SoLieuDoi(); } };
            g.UserDeletedRow += delegate { NhoDoan(g); SoLieuDoi(); };
            g.CellEndEdit += delegate(object s, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) KiemO(g, g.Rows[e.RowIndex], e.ColumnIndex); };
            g.CellContentClick += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == C_HOI) GiaoDien.An(delegate { LuoiThamSo.NutHoi(fileMd, maLuoi, "Lưới đoạn ống"); });
            };
            g.ColumnHeaderMouseClick += delegate(object s, DataGridViewCellMouseEventArgs e)
            {
                string ma = g.Columns[e.ColumnIndex].Tag as string;
                if (ma != null) GiaoDien.An(delegate { LuoiThamSo.NutHoi(fileMd, ma, g.Columns[e.ColumnIndex].HeaderText); });
            };
            g.DataError += delegate(object s, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; };
            return g;
        }

        static void NhoDoan(DataGridView g)
        {
            List<object[]> h = new List<object[]>();
            foreach (DataGridViewRow r in g.Rows)
                if (!r.IsNewRow) h.Add(new object[] { r.Cells[C_NHAN].Value, r.Cells[C_DN].Value, r.Cells[C_L].Value, r.Cells[C_KT].Value, r.Cells[C_CA].Value });
            doanDaGo[(string)g.Tag] = h;
        }

        static string O(DataGridViewRow r, int c) { return Convert.ToString(r.Cells[c].Value ?? "").Trim(); }

        static double So(DataGridViewRow r, int c, out string loi) { return SoVn.DocO(O(r, c), c == C_DN ? "mm" : c == C_L ? "m" : "", out loi); }

        // Tô đỏ ô sai ngay khi rời ô; trả thông báo lỗi ("" = đúng / trống).
        static string KiemO(DataGridView g, DataGridViewRow r, int c)
        {
            if (r.IsNewRow || c < C_DN || c > C_KT) return "";
            string loi;
            double x = So(r, c, out loi);
            if (!double.IsNaN(x))
            {
                if (c == C_DN && (x < 15 || x > 350 || Math.Abs(x - Math.Round(x)) > 1e-9)) loi = "DN phải là số nguyên 15…350 mm";
                else if (c == C_L && (x <= 0 || x > 2000)) loi = "L phải trong (0; 2 000] m";
                else if (c == C_KT && (x <= 0)) loi = "K_T phải > 0";
            }
            r.Cells[c].Style.BackColor = loi.Length > 0 ? NEN_LOI : Color.Empty;
            r.Cells[c].Style.ForeColor = loi.Length > 0 ? Color.Black : Color.Empty;
            r.Cells[c].ToolTipText = loi;
            return loi;
        }

        // Đọc lưới đoạn ⇒ List<TsDoan>; dòng trống bỏ; trả null khi lưới trống và rongLaNull (nhánh phải, vòng).
        static List<TsDoan> DocDoan(DataGridView g, string ten, bool rongLaNull, List<string> loi)
        {
            List<TsDoan> kq = new List<TsDoan>();
            foreach (DataGridViewRow r in g.Rows)
            {
                if (r.IsNewRow) continue;
                if (O(r, C_NHAN) == "" && O(r, C_DN) == "" && O(r, C_L) == "" && O(r, C_KT) == "") continue;
                bool sai = false;
                string l;
                for (int c = C_DN; c <= C_KT; c++)
                {
                    l = KiemO(g, r, c);
                    if (l.Length > 0) { loi.Add(ten + " dòng " + (r.Index + 1) + ": " + l); sai = true; }
                }
                if (sai) continue;
                TsDoan d = new TsDoan();
                d.Nut = O(r, C_NHAN);
                double dn = So(r, C_DN, out l);
                d.Dn = double.IsNaN(dn) ? 0 : (int)Math.Round(dn);
                double l2 = So(r, C_L, out l);
                d.L = double.IsNaN(l2) ? 0 : l2;
                d.Kt = So(r, C_KT, out l);
                d.Ca = r.Cells[C_CA].Value is bool && (bool)r.Cells[C_CA].Value;
                kq.Add(d); // DN / L thiếu: ThamSoTs.DocVao báo "thiếu DN", "L phải > 0"
            }
            return kq.Count == 0 && rongLaNull ? null : kq;
        }

        static void NapDoan(DataGridView g, List<TsDoan> ds)
        {
            g.Rows.Clear();
            if (ds != null)
                foreach (TsDoan d in ds)
                    if (d != null)
                        g.Rows.Add(d.Nut ?? "", d.Dn > 0 ? d.Dn.ToString() : "", d.L > 0 ? SoVn.VietGon(d.L, 3) : "",
                            double.IsNaN(d.Kt) ? "" : SoVn.VietGon(d.Kt, 6), d.Ca);
            NhoDoan(g);
        }

        // ---------- đọc vào ----------
        TsSoLieu DocVao()
        {
            List<string> loi = new List<string>();
            List<TsDoan> trai = DocDoan(gTrai, "Nhánh trái", false, loi), phai = DocDoan(gPhai, "Nhánh phải", true, loi),
                chinh = DocDoan(gChinh, "Ống chính", false, loi), vong = DocDoan(gVong, "Vòng", true, loi);
            TsSoLieu sl = loi.Count == 0 ? ThamSoTs.DocVao(ds, trai, phai, chinh, vong, loi) : null;
            if (loi.Count > 0 || sl == null)
            {
                if (loi.Count == 0) loi.Add("Không đọc được số liệu.");
                BaoLoi("Chưa tính được — sửa số liệu:", loi);
                return null;
            }
            return sl;
        }

        // Kết quả cũ không để cạnh số mới: thuyết minh sẽ trộn hai bộ số.
        void XoaKetQua() { slCuoi = null; kqCuoi = null; luoiKq.Nap(null, null); }

        void SoLieuDoi()
        {
            if (kqCuoi == null) return; // đang hiện danh sách lỗi: giữ để người dùng sửa hết
            XoaKetQua();
            tomTat.ForeColor = GiaoDien.ChuDam;
            tomTat.Text = "Số liệu đã đổi: bấm Tính.";
        }

        void BaoLoi(string dau, List<string> loi)
        {
            XoaKetQua();
            StringBuilder sb = new StringBuilder(dau);
            foreach (string l in loi) sb.Append("\r\n  • ").Append(LuoiThamSo.DeDoc(ds, l));
            tomTat.ForeColor = GiaoDien.Do;
            tomTat.Text = sb.ToString();
            the.SelectedTab = theKq;
        }

        // Chạy một phép của lõi: lỗi số liệu (Exception của LoiTs / Bang7336) hiện ở ô kết quả, không ném ra ngoài.
        bool Chay(Action viec)
        {
            try { viec(); return true; }
            catch (Exception ex)
            {
                BaoLoi("Không tính được:", new List<string> { ex.Message });
                return false;
            }
        }

        // ---------- các nút ----------
        bool Tinh()
        {
            TsSoLieu sl = DocVao();
            if (sl == null) return false;
            TsKetQua kq = null;
            if (!Chay(delegate { kq = LoiTs.TinhThuyLuc(sl); })) return false;
            for (int i = 0; i < kq.CanhBao.Count; i++) if (!sl.CanhBaoVao.Contains(kq.CanhBao[i])) kq.CanhBao[i] = ThamSoTs.SoKieuVn(kq.CanhBao[i]);
            slCuoi = sl; kqCuoi = kq;
            HienKetQua(sl, kq);
            return true;
        }

        void HienKetQua(TsSoLieu sl, TsKetQua kq)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(kq.Dat ? "ĐẠT" : "KHÔNG ĐẠT").Append(sl.SuaR4 ? "   (Sửa R4: bật)" : "   (Sửa R4: tắt — số như web / Excel mẫu)").Append("\r\n");
            sb.Append("q1 = ").Append(SoVn.Viet(sl.Q1, 3)).Append(" l/s;  P1 = ").Append(SoVn.Viet(kq.P1, 4)).Append(" MPa;  K = ").Append(SoVn.Viet(kq.K, 4)).Append(" l/(s·MPa^0,5)\r\n");
            sb.Append("Q sprinkler = ").Append(SoVn.Viet(kq.Qsp, 3)).Append(" l/s;  PJ = ").Append(SoVn.Viet(kq.PJ, 4)).Append(" MPa\r\n");
            sb.Append("PB = ").Append(SoVn.Viet(kq.PB, 4)).Append(" MPa = ").Append(SoVn.Viet(kq.PB_m, 2)).Append(" m;  Q bơm = ").Append(SoVn.Viet(kq.Qbom, 3))
              .Append(" l/s (").Append(SoVn.Viet(kq.Qbom * 3.6, 2)).Append(" m³/h)\r\n");
            sb.Append("Bể = ").Append(SoVn.Viet(kq.BeM3, 2)).Append(" m³;  v max = ").Append(SoVn.Viet(kq.VMax, 2)).Append(" m/s\r\n");
            if (kq.CanhBao.Count > 0)
            {
                sb.Append("Cảnh báo:");
                foreach (string c in kq.CanhBao) sb.Append("\r\n  • ").Append(LuoiThamSo.DeDoc(ds, c));
            }
            tomTat.ForeColor = kq.Dat ? GiaoDien.ChuDam : GiaoDien.Do;
            tomTat.Text = sb.ToString();
            SoTinh so = TrinhBayTs.Tao(sl, kq, null);
            luoiKq.Nap(so.Bang, so.Kiem);
            the.SelectedTab = theKq;
        }

        // Đưa số liệu (sau q1 đạt Qmin / Tối ưu / Chọn số đầu / Sơ bộ) về lưới tham số + 4 lưới đoạn.
        void NapSoLieu(TsSoLieu sl)
        {
            ThamSoTs.GhiRa(sl, ds);
            luoi.LamMoi();
            NapDoan(gTrai, sl.NhanhTrai);
            NapDoan(gPhai, sl.NhanhPhai);
            NapDoan(gChinh, sl.OngChinh);
            NapDoan(gVong, sl.Vong);
        }

        void Q1DatQmin()
        {
            TsSoLieu sl = DocVao();
            if (sl == null) return;
            double q1 = double.NaN;
            if (!Chay(delegate { q1 = LoiTs.Q1DatQmin(sl); })) return;
            sl.Q1 = q1;
            NapSoLieu(sl);
            Tinh();
        }

        void ToiUuDn()
        {
            TsSoLieu sl = DocVao();
            if (sl == null) return;
            List<TsPhuongAn> pa = null;
            if (!Chay(delegate { pa = LoiTs.ToiUuThuyLuc(sl); })) return;
            List<string[]> hang = new List<string[]>();
            foreach (TsPhuongAn p in pa)
                hang.Add(new string[] { p.MoTa, SoVn.Viet(p.Q1, 3), SoVn.Viet(p.P1, 4), SoVn.Viet(p.Qsp, 3), SoVn.Viet(p.PB, 4), SoVn.Viet(p.Qbom, 3),
                    SoVn.Viet(p.BeM3, 2), SoVn.Viet(p.VMax, 2), p.CanhBao == null ? "0" : p.CanhBao.Count.ToString() });
            int i = ChonTrongBang(this, "Tối ưu DN — chọn phương án (sắp theo PB tăng dần)", "Mỗi phương án đã đặt q1 để Q sprinkler đạt Q_min.",
                new string[] { "Phương án", "q1 (l/s)", "P1 (MPa)", "Qsp (l/s)", "PB (MPa)", "Qbơm (l/s)", "Bể (m³)", "v max (m/s)", "Cảnh báo" }, hang, 0);
            if (i < 0) return;
            NapSoLieu(pa[i].SoLieu);
            Tinh();
        }

        void ChonSoDau()
        {
            TsSoLieu sl = DocVao();
            if (sl == null) return;
            TsChonSoDau c = null;
            if (!Chay(delegate { c = LoiTs.ChonSoDau(sl, SO_HANG_TOI_DA); })) return;
            if (c.PhuongAn.Count == 0) { BaoLoi("Chọn số đầu:", new List<string> { "Không có phương án số đầu nào (kiểm lại nhóm, S, i_min, đoạn nhánh)." }); return; }
            List<string[]> hang = new List<string[]>();
            int macDinh = 0;
            for (int k = 0; k < c.PhuongAn.Count; k++)
            {
                TsDongChon d = c.PhuongAn[k];
                if (d == c.Chon) macDinh = k;
                hang.Add(new string[] { d.N.ToString(), d.HangDayDu.ToString(), d.DauHangCuoi.ToString(), SoVn.Viet(d.Qsp, 3), SoVn.Viet(d.Qbom, 3),
                    SoVn.Viet(d.PB_m, 2), SoVn.Viet(d.VMax, 2), d.Dat ? "Đạt" : "Không đạt" });
            }
            string ghi = "Ω = " + SoVn.Viet(c.Omega, 3) + " m² (" + c.NguonOmega + "); q1 = " + SoVn.Viet(c.Q1, 3) + " l/s; n tối thiểu = " + c.NMin
                + (c.Chon != null ? "; gợi ý n = " + c.Chon.N : "")
                + (c.CanhBao.Count > 0 ? " — CẢNH BÁO: " + ThamSoTs.SoKieuVn(string.Join("; ", c.CanhBao.ToArray())) : "");
            int i = ChonTrongBang(this, "Chọn số đầu phun vùng tính", ghi,
                new string[] { "n", "Hàng đủ", "Đầu hàng cuối", "Qsp (l/s)", "Qbơm (l/s)", "PB (m)", "v max (m/s)", "Kết luận" }, hang, macDinh);
            if (i < 0 || c.PhuongAn[i].SoLieu == null) return;
            NapSoLieu(c.PhuongAn[i].SoLieu);
            Tinh();
        }

        void SoBo()
        {
            List<string> loi = new List<string>();
            TsMatBang mb = ThamSoTs.DocMatBang(ds, loi);
            if (loi.Count > 0 || mb == null) { BaoLoi("Sơ bộ từ mặt bằng — sửa nhóm \"Sơ bộ (mặt bằng)\":", loi.Count > 0 ? loi : new List<string> { "Không đọc được số liệu sơ bộ." }); return; }
            TsSoBo sb = null;
            if (!Chay(delegate { sb = LoiTs.SoBoThuyLuc(mb); })) return;
            if (sb.SoLieu == null) { BaoLoi("Sơ bộ từ mặt bằng:", sb.LoiBoTri.Count > 0 ? sb.LoiBoTri : new List<string> { "Không lập được số liệu." }); return; }
            NapSoLieu(sb.SoLieu);
            if (!Tinh()) return;
            if (sb.LoiBoTri.Count + sb.GiaDinh.Count == 0) return;
            StringBuilder s = new StringBuilder(tomTat.Text);
            if (sb.GiaDinh.Count > 0) { s.Append("\r\nGiả định sơ bộ:"); foreach (string g in sb.GiaDinh) s.Append("\r\n  • ").Append(ThamSoTs.SoKieuVn(g)); }
            if (sb.LoiBoTri.Count > 0) { s.Append("\r\nBố trí chưa đạt:"); foreach (string g in sb.LoiBoTri) s.Append("\r\n  • ").Append(ThamSoTs.SoKieuVn(g)); }
            tomTat.Text = s.ToString();
        }

        void ThuyetMinh()
        {
            if (slCuoi == null || kqCuoi == null) { MessageBox.Show("Bấm Tính trước khi lập thuyết minh.", "TKPCCC — Tính nhanh"); return; }
            string md = "";
            string f = fileMd ?? CuaSoTinhToan.FileTriThuc("10");
            if (f != null) md = MdHtml.LayMuc(TimDuLieu.DocChu(f), 9);
            string duong = ThuyetMinhHtml.Ghi(TrinhBayTs.Tao(slCuoi, kqCuoi, ds), md, PhienThuyLuc.ThuMucKq, "THUY_LUC_NHANH");
            try { Process.Start(duong); }
            catch (Exception ex) { MessageBox.Show("Đã ghi " + duong + " nhưng không mở được trình duyệt: " + ex.Message, "TKPCCC — Thuyết minh"); }
        }

        /// Hộp chọn một dòng trong bảng (Tối ưu DN, Chọn số đầu, dòng H.5/H.6 của trang bản vẽ). Trả chỉ số dòng, −1 = huỷ.
        internal static int ChonTrongBang(IWin32Window cha, string tieuDe, string ghiChu, string[] cot, List<string[]> hang, int macDinh)
        {
            using (Form f = new Form())
            {
                f.Text = tieuDe;
                f.Size = new Size(900, 420);
                f.StartPosition = FormStartPosition.CenterParent;
                f.Font = GiaoDien.Chu;
                f.MinimizeBox = false; f.MaximizeBox = false; f.ShowInTaskbar = false;
                Label l = new Label();
                l.Dock = DockStyle.Top; l.Height = 34; l.Padding = new Padding(6, 4, 6, 0); l.Text = ghiChu ?? "";
                DataGridView g = GiaoDien.Bang();
                g.ReadOnly = true;
                g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                foreach (string c in cot) g.Columns.Add(GiaoDien.Cot(c, 90, false));
                foreach (string[] h in hang) g.Rows.Add(h);
                if (macDinh >= 0 && macDinh < g.Rows.Count) { g.ClearSelection(); g.Rows[macDinh].Selected = true; g.CurrentCell = g.Rows[macDinh].Cells[0]; }
                FlowLayoutPanel duoi = new FlowLayoutPanel();
                duoi.Dock = DockStyle.Bottom; duoi.Height = 38; duoi.FlowDirection = FlowDirection.RightToLeft;
                Button huy = new Button(); huy.Text = "Huỷ"; huy.DialogResult = DialogResult.Cancel;
                Button ok = new Button(); ok.Text = "Chọn"; ok.DialogResult = DialogResult.OK;
                duoi.Controls.Add(huy); duoi.Controls.Add(ok);
                f.AcceptButton = ok; f.CancelButton = huy;
                g.CellDoubleClick += delegate(object s, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) { f.DialogResult = DialogResult.OK; f.Close(); } };
                f.Controls.Add(g); f.Controls.Add(duoi); f.Controls.Add(l);
                if (f.ShowDialog(cha) != DialogResult.OK || g.CurrentRow == null) return -1;
                return g.CurrentRow.Index;
            }
        }
    }
}
