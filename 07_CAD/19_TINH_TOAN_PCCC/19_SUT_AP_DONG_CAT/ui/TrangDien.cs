// Trang 19 · Sụt áp, đóng cắt điện của cửa sổ Tính toán PCCC: lưới lộ (cột nhập từ CotLo.Ds + cột kết quả) ở trên, lưới tham số DN_* và kết quả ở dưới; tính lại ngay sau mỗi ô sửa.
// Số liệu ở PhienDien, lệnh PCCC_TT_DIEN, PCCC_TT_DIEN_L, PCCC_TT_DIEN_BANG ở cad/LenhDien.cs. C# 5.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC.TinhToan.Dien
{
    public class TrangDien : UserControl, ITrangTinh
    {
        const string TIEU_DE = "TKPCCC — Sụt áp, đóng cắt điện", KQ_KL = "KQ_KL";
        static readonly Color NEN_LOI = Color.FromArgb(255, 170, 170), NEN_THIEU = Color.FromArgb(255, 204, 153), NEN_CB = Color.FromArgb(255, 235, 156), NEN_DAT = Color.FromArgb(198, 239, 206);
        static readonly Font NGHIENG = new Font(GiaoDien.Chu, FontStyle.Italic);
        // cột kết quả chỉ đọc: {tên cột, tiêu đề, rộng, chú giải}
        static readonly string[][] COT_KQ = {
            new string[] { "KQ_IDM", "Idm (A)", "60", "Dòng điện định mức của tải" },
            new string[] { "KQ_ITT", "Itt (A)", "60", "Dòng tính toán = hệ số an toàn × Idm, dùng để chọn thiết bị" },
            new string[] { "KQ_ICPK", "Icp·K (A)", "60", "Dòng cho phép của cáp sau khi nhân các hệ số hiệu chỉnh, phải ≥ AT" },
            new string[] { "KQ_DU", "ΔU (%)", "55", "Sụt áp của riêng lộ này" },
            new string[] { "KQ_CD", "Cộng dồn (%)", "70", "Sụt áp từ tủ nguồn tới cuối lộ" },
            new string[] { "KQ_IK", "Ik đầu lộ (kA)", "70", "Dòng ngắn mạch lớn nhất ở tủ cấp điện; — khi chưa biết máy biến áp" },
            new string[] { KQ_KL, "Kết luận", "105", "Kết luận chung của lộ, rê chuột vào ô để xem vì sao" } };

        readonly DataGridView g = GiaoDien.Bang();
        readonly LuoiThamSo luoi = new LuoiThamSo();
        readonly TextBox tomTat = new TextBox();
        readonly LuoiKetQua luoiKq = new LuoiKetQua();
        readonly string fileMd = CuaSoTinhToan.FileTriThuc("19");
        KqDien kq;
        bool dangNap;     // mã đang ghi ô của lưới, không phải người dùng sửa

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, string l);

        public TrangDien()
        {
            Dock = DockStyle.Fill;
            Label chuGiai = new Label();
            chuGiai.Text = "Chữ xanh nghiêng: máy chọn · nền cam: thiếu số · nền đỏ: sai hoặc không đạt · xoá trắng ô: trả về máy chọn";
            chuGiai.AutoSize = true;
            chuGiai.Margin = new Padding(6, 9, 3, 3);
            FlowLayoutPanel nut = CuaSoTinhToan.Dai(
                Nut("Quét sơ đồ", delegate { GiaoDien.GuiLenh("PCCC_TT_DIEN ", "PCCC_TT_DIEN", delegate { if (!IsDisposed) MoLai(); }); }),
                Nut("Đo chiều dài", DoChieuDai),
                Nut("Thêm lộ", ThemLo),
                Nut("Xoá lộ", XoaLo),
                Nut("Tính", delegate { DuSo(); }),
                Nut("Vẽ bảng", delegate { if (DuSo()) GiaoDien.GuiLenh("PCCC_TT_DIEN_BANG ", null, null); }),
                Nut("Thuyết minh", ThuyetMinh),
                Nut("?", delegate { CuaSoTroGiup.Mo(fileMd, null, PhienDien.TEN); }),
                chuGiai);

            TaoCot();
            g.SelectionMode = DataGridViewSelectionMode.CellSelect;
            g.EditMode = DataGridViewEditMode.EditOnEnter;
            g.ShowCellToolTips = true;
            g.CellFormatting += HienMayChon;
            g.EditingControlShowing += delegate { if (IsHandleCreated) BeginInvoke((MethodInvoker)GoiY); }; // gọi sau: lưới còn canh chữ của ô gõ, dựng lại ô làm mất gợi ý
            g.CurrentCellDirtyStateChanged += delegate
            {
                if (g.IsCurrentCellDirty && g.CurrentCell is DataGridViewComboBoxCell) g.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            g.CellValueChanged += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (!dangNap && e.RowIndex >= 0 && e.ColumnIndex < CotLo.Ds.Length) GiaoDien.An(delegate { SauSua(e.RowIndex, e.ColumnIndex); });
            };
            g.DataError += delegate(object s, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; }; // trị lạ trong hộp chọn: lõi tính báo, không hiện hộp lỗi
            g.ColumnHeaderMouseClick += delegate(object s, DataGridViewCellMouseEventArgs e)
            {
                GiaoDien.An(delegate
                {
                    if (e.ColumnIndex < CotLo.Ds.Length) LuoiThamSo.NutHoi(fileMd, CotLo.Ds[e.ColumnIndex].Ma, CotLo.Ds[e.ColumnIndex].Ten);
                    else CuaSoTroGiup.Mo(fileMd, ChuVn.Slug("4. Công thức từng bước"), g.Columns[e.ColumnIndex].HeaderText);
                });
            };

            luoi.FileMd = fileMd;
            luoi.DaSua += delegate { Hien(); };
            DataGridView gTs = (DataGridView)luoi.Controls[0];
            gTs.Columns[3].Width = 60; gTs.Columns[4].Width = 75;
            g.EditingControlShowing += ChanLan;
            gTs.EditingControlShowing += ChanLan;

            tomTat.Multiline = tomTat.ReadOnly = true;
            tomTat.ScrollBars = ScrollBars.Vertical;
            tomTat.Dock = DockStyle.Top;
            tomTat.Font = GiaoDien.Chu;
            tomTat.BackColor = GiaoDien.The;
            tomTat.ForeColor = GiaoDien.ChuDam;

            SplitContainer tren = new SplitContainer(), duoi = new SplitContainer();
            tren.Dock = duoi.Dock = DockStyle.Fill;
            tren.Orientation = Orientation.Horizontal;
            tren.Panel1.Controls.Add(g);
            tren.Panel2.Controls.Add(duoi);
            duoi.Panel1.Controls.Add(luoi);
            duoi.Panel2.Controls.Add(luoiKq);
            duoi.Panel2.Controls.Add(tomTat);
            duoi.Panel2.Resize += delegate { tomTat.Height = Math.Min(130, duoi.Panel2.Height / 2); };
            Resize += delegate { gTs.Columns[1].Visible = Width >= 800; }; // cửa sổ hẹp: bỏ cột Ký hiệu để tên ô còn đọc được
            Controls.Add(tren);
            Controls.Add(nut);
            Load += delegate { if (tren.Height > 200) tren.SplitterDistance = tren.Height / 2; if (duoi.Width > 300) duoi.SplitterDistance = duoi.Width / 2; };
        }

        void TaoCot()
        {
            float tiLe;
            using (Graphics h = Graphics.FromHwnd(IntPtr.Zero)) tiLe = h.DpiX / 96f;
            foreach (CotLo c in CotLo.Ds)
            {
                DataGridViewColumn cot;
                if (c.Chon == null) cot = GiaoDien.Cot("", 0, c.LaSo);
                else
                {
                    DataGridViewComboBoxColumn cb = new DataGridViewComboBoxColumn();
                    cb.FlatStyle = FlatStyle.Flat;
                    cb.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                    cb.SortMode = DataGridViewColumnSortMode.NotSortable;
                    cb.Items.AddRange(c.Chon);
                    cot = cb;
                }
                cot.Name = c.Ma;
                cot.HeaderText = c.Ten + (c.DonVi.Length > 0 ? " (" + c.DonVi + ")" : "");
                cot.ToolTipText = c.GoiY;
                cot.Width = Math.Max((int)(c.Rong * tiLe), TextRenderer.MeasureText(c.Ten, GiaoDien.Dam).Width + (c.DonVi.Length > 0 ? 16 : 0)); // tên một dòng, đơn vị một dòng
                cot.ReadOnly = false;
                cot.Frozen = c.Ma == "TU" || c.Ma == "DEN";
                g.Columns.Add(cot);
            }
            foreach (string[] k in COT_KQ)
            {
                DataGridViewColumn cot = GiaoDien.Cot(k[1], (int)(int.Parse(k[2]) * tiLe), true);
                cot.Name = k[0];
                cot.ToolTipText = k[3];
                cot.DefaultCellStyle.BackColor = GiaoDien.Nen; // chỉ đọc: khác nền ô nhập
                g.Columns.Add(cot);
            }
            g.ColumnHeadersHeight = 2 * GiaoDien.Dam.Height + 8;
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

        static string O(DataGridViewRow r, string ma) { return Convert.ToString(r.Cells[ma].Value ?? "").Trim(); }

        /// Trị máy chọn cho một ô; "" khi ô có chữ, không phải ô nhập, hoặc máy chưa chọn được.
        string MayChon(int dong, int cot)
        {
            if (dong < 0 || cot < 0 || cot >= CotLo.Ds.Length) return "";
            LoDien l = (LoDien)g.Rows[dong].Tag;
            return l == null || l[CotLo.Ds[cot].Ma].Length > 0 ? "" : l.Dung(CotLo.Ds[cot].Ma);
        }

        /// Hộp chọn mở ngay khi bấm vào ô: lăn chuột để cuộn trang không được đổi trị.
        static void ChanLan(object s, DataGridViewEditingControlShowingEventArgs e)
        {
            ComboBox cb = e.Control as ComboBox;
            if (cb == null) return;
            cb.MouseWheel -= NuotLan; // lưới dùng lại một ComboBox cho mọi ô
            cb.MouseWheel += NuotLan;
        }

        static void NuotLan(object s, MouseEventArgs e) { if (!((ComboBox)s).DroppedDown) ((HandledMouseEventArgs)e).Handled = true; }

        /// Ô trống đang gõ: trị máy chọn thành chữ mờ gợi ý (EM_SETCUEBANNER), không nằm trong ô.
        void GoiY()
        {
            if (!g.IsDisposed && g.IsCurrentCellInEditMode && g.EditingControl is TextBox) SendMessage(g.EditingControl.Handle, 0x1501, (IntPtr)1, MayChon(g.CurrentCell.RowIndex, g.CurrentCell.ColumnIndex));
        }

        void HienMayChon(object s, DataGridViewCellFormattingEventArgs e)
        {
            string v = MayChon(e.RowIndex, e.ColumnIndex);
            if (v.Length == 0 || (g.IsCurrentCellInEditMode && g.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))) return; // ô đang gõ hiện đúng chữ đang có
            e.Value = v;
            e.CellStyle.Font = NGHIENG;
            if (g.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor.IsEmpty)
                e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = GiaoDien.ChuDe == "toi" ? Color.FromArgb(125, 185, 255) : Color.FromArgb(0, 90, 200);
            e.FormattingApplied = true;
        }

        public void MoLai()
        {
            LoDien dang = g.CurrentRow == null ? null : (LoDien)g.CurrentRow.Tag;
            int cot = g.CurrentCell == null ? 0 : g.CurrentCell.ColumnIndex;
            dangNap = true;
            try
            {
                if (g.IsCurrentCellInEditMode) g.CancelEdit(); // lệnh vừa ghi số mới vào phiên: chữ dở trong ô cũ không được đè lên
                g.Rows.Clear();
                foreach (LoDien l in PhienDien.Lo) ThemDong(l);
                // quét lại tạo lộ mới: tìm lộ đang chọn theo tên
                int i = dang == null ? -1 : PhienDien.Lo.IndexOf(dang);
                if (i < 0 && dang != null) i = PhienDien.Lo.FindIndex(delegate(LoDien l) { return BangDien.KhoaTen(l["DEN"]) == BangDien.KhoaTen(dang["DEN"]); });
                if (i >= 0) g.CurrentCell = g.Rows[i].Cells[cot];
            }
            finally { dangNap = false; }
            if (g.IsCurrentCellInEditMode) g.RefreshEdit(); // ô mở ra lúc dòng còn trống
            luoi.Nap(PhienDien.DamBaoThamSo());
            Hien();
        }

        DataGridViewRow ThemDong(LoDien l)
        {
            DataGridViewRow r = g.Rows[g.Rows.Add()];
            r.Tag = l;
            foreach (CotLo c in CotLo.Ds)
            {
                DataGridViewComboBoxCell cb = r.Cells[c.Ma] as DataGridViewComboBoxCell;
                if (cb != null && !cb.Items.Contains(l[c.Ma])) cb.Items.Add(l[c.Ma]); // chữ lạ đọc từ sơ đồ vẫn phải hiện ra
                r.Cells[c.Ma].Value = l[c.Ma];
            }
            return r;
        }

        void SauSua(int dong, int cot)
        {
            LoDien l = (LoDien)g.Rows[dong].Tag;
            string ma = CotLo.Ds[cot].Ma, v = O(g.Rows[dong], ma);
            if (l[ma] == v) return;
            if (ma == "DEN")
            {
                PhienDien.DoiDen(l, v);
                dangNap = true;
                try { foreach (DataGridViewRow r in g.Rows) r.Cells["TU"].Value = ((LoDien)r.Tag)["TU"]; } // đổi tên tủ: ô Từ của các lộ con vừa đổi theo
                finally { dangNap = false; }
            }
            else { l[ma] = v; l.Tay.Add(ma); }
            Hien();
        }

        void ThemLo()
        {
            LoDien l = new LoDien();
            l.ThemTay = true;
            PhienDien.Lo.Add(l);
            dangNap = true;
            try { g.CurrentCell = ThemDong(l).Cells["DEN"]; }
            finally { dangNap = false; }
            Hien();
            g.Focus();
        }

        void XoaLo()
        {
            DataGridViewRow r = g.CurrentRow;
            if (r == null) return;
            PhienDien.Lo.Remove((LoDien)r.Tag);
            dangNap = true;
            try { g.Rows.Remove(r); }
            finally { dangNap = false; }
            Hien();
        }

        void DoChieuDai()
        {
            string den = g.CurrentRow == null ? "" : O(g.CurrentRow, "DEN");
            if (den.Length == 0) { MessageBox.Show("Chọn một lộ đã có tên ở cột Đến rồi bấm Đo chiều dài.", TIEU_DE); return; }
            PhienDien.LoDangDo = den;
            GiaoDien.GuiLenh("PCCC_TT_DIEN_L ", "PCCC_TT_DIEN_L", delegate
            {
                PhienDien.LoDangDo = ""; // lệnh gõ tay hoặc lặp bằng Enter sau đó phải hỏi tên lộ
                if (!IsDisposed) MoLai();
            });
        }

        // ---------- hiện kết quả ----------

        static void To(DataGridViewCell o, Color nen, string chuGiai)
        {
            if (o.Style.BackColor != nen)
            {
                o.Style.BackColor = nen;
                o.Style.ForeColor = nen.IsEmpty ? Color.Empty : Color.Black;
            }
            o.ToolTipText = chuGiai;
        }

        /// Lý do lõi tính chê ô này; câu của lõi có dạng "Lộ TTBC, ô AT: …", riêng vòng kín kể tên các lộ.
        string LoiO(string lo, CotLo c)
        {
            string dau = "Lộ " + lo + ", ô " + c.Ten + ": ";
            foreach (string s in kq.Loi) if (s.StartsWith(dau, StringComparison.Ordinal)) return s.Substring(dau.Length);
                else if (c.Ma == "TU" && s.StartsWith(VONG, StringComparison.Ordinal) && (" → " + s.Substring(VONG.Length)).Contains(" → " + lo + " → ")) return s;
            return "";
        }
        const string VONG = "Vòng kín: ";

        // chữ trong câu KqLo.Thieu → cột phải sửa: câu báo nói nền cam thì ô đó phải cam
        static readonly string[][] COT_THIEU = {
            new string[] { "cỡ thiết bị", "AT" }, new string[] { "cỡ khung", "AF" }, new string[] { "cỡ dây", "S" }, new string[] { "dây pha", "S" },
            new string[] { "bảng dòng cho phép", "S" }, new string[] { "dây trung tính", "N" } };

        static string ThieuO(KqLo k, CotLo c)
        {
            if (k != null)
                foreach (string s in k.Thieu)
                {
                    if (s == "thiếu " + c.Ma) return "Thiếu " + c.Ten + (c.DonVi.Length > 0 ? " (" + c.DonVi + ")" : "") + ".";
                    string[] m = Array.Find(COT_THIEU, delegate(string[] x) { return s.Contains(x[0]); });
                    if (m != null && m[1] == c.Ma) return char.ToUpper(s[0]) + s.Substring(1) + ".";
                }
            return "";
        }

        /// Lưới tham số dùng chung chỉ tự tô ô ngoài miền; ô khác mà câu báo gọi tên thì tô ở đây.
        void ToThamSo()
        {
            luoi.LamMoi();
            foreach (DataGridViewRow r in ((DataGridView)luoi.Controls[0]).Rows)
            {
                ThamSo t = r.Tag as ThamSo;
                if (t == null) continue;
                Predicate<string> goi = delegate(string s) { return s.Contains(t.Ten) || t.Ma == "DN_NHIET" && Regex.IsMatch(s, @"hệ số ở \d"); }; // câu của K6 không ghi tên ô
                string sai = kq.Loi.Find(delegate(string s) { return !s.StartsWith("Lộ ", StringComparison.Ordinal) && goi(s); }), thieu = kq.Thieu.Find(goi);
                if (sai != null || thieu != null) To(r.Cells[2], sai != null ? NEN_LOI : NEN_THIEU, (sai ?? "Lộ " + thieu + ".") + "\n" + r.Cells[2].ToolTipText);
            }
        }

        void HienDong(DataGridViewRow r)
        {
            LoDien l = (LoDien)r.Tag;
            KqLo k = l.Kq;
            string ten = l["DEN"].Length > 0 ? l["DEN"] : "thứ " + (r.Index + 1);
            bool trong = true;
            foreach (CotLo c in CotLo.Ds) if (l[c.Ma].Length > 0) trong = false;
            foreach (CotLo c in CotLo.Ds)
            {
                string v = l[c.Ma], loi = LoiO(ten, c), may = MayChon(r.Index, g.Columns[c.Ma].Index);
                bool thieuO = loi.Length == 0 && !trong;
                if (thieuO) loi = c.Ma == "L" && v.Length == 0 ? "Thiếu L (m)." : ThieuO(k, c);
                To(r.Cells[c.Ma], loi.Length == 0 ? Color.Empty : thieuO || v.Length == 0 ? NEN_THIEU : NEN_LOI, (loi.Length > 0 ? loi + "\n" : may.Length > 0 ? "Máy chọn: " + may + ".\n" : "") + c.GoiY);
            }

            double[] so = k == null ? null : new double[] { k.Idm, k.Itt, k.IcpK, k.DuPt, k.CongDon, k.IkDau / 1000 };
            for (int i = 0; i < COT_KQ.Length - 1; i++) r.Cells[COT_KQ[i][0]].Value = so == null ? "" : SoVn.Viet(so[i], 2);
            string kl = "", viSao = "";
            Color nen = Color.Empty;
            if (k != null)
            {
                List<string> y = new List<string>();
                foreach (string s in k.KhongDat) y.Add("Không đạt: " + s);
                foreach (string s in k.Thieu) y.Add("Thiếu số liệu: " + s);
                bool thieu = k.Thieu.Count > 0 || double.IsNaN(k.CongDon);
                if (thieu && k.Thieu.Count == 0) y.Add("Thiếu số liệu: lộ cấp phía trên chưa đủ số, chưa cộng dồn được sụt áp");
                foreach (string s in k.CanhBao) y.Add("Cảnh báo: " + s);
                viSao = string.Join("\n", y.ToArray());
                if (k.KhongDat.Count > 0) { kl = SoTinh.ChuMuc(MucDat.KhongDat); nen = NEN_LOI; }
                else if (thieu) { kl = "THIẾU SỐ"; nen = NEN_THIEU; }
                else if (k.CanhBao.Count > 0) { kl = SoTinh.ChuMuc(MucDat.CanhBao); nen = NEN_CB; }
                else { kl = SoTinh.ChuMuc(MucDat.Dat); nen = NEN_DAT; }
                if (k.KhongDat.Count > 0) To(r.Cells["DEN"], NEN_LOI, viSao); // cột Đến đứng yên: cuộn tới đâu cũng thấy lộ không đạt
            }
            r.Cells[KQ_KL].Value = kl;
            To(r.Cells[KQ_KL], nen, viSao);
        }

        void Hien()
        {
            Autodesk.AutoCAD.ApplicationServices.Document doc = AcApp.DocumentManager.MdiActiveDocument;
            bool khacBanVe = doc != null && !Lenh.TT_DienCungBanVe(doc); // trước khi tính: bản vẽ đã lưu tên khác thì phiên đổi tên, thư mục theo
            bool banQuyen = BanQuyen.ChoChay();
            kq = banQuyen ? PhienDien.Tinh() : new KqDien();
            dangNap = true;
            try { foreach (DataGridViewRow r in g.Rows) HienDong(r); }
            finally { dangNap = false; }
            ToThamSo();
            GoiY();
            g.Invalidate(); // chữ máy chọn vẽ lúc CellFormatting, trị của ô không đổi nên lưới không tự vẽ lại

            StringBuilder sb = new StringBuilder();
            bool xau = true;
            if (!banQuyen) sb.Append("Bản quyền TKPCCC chưa hợp lệ: chạy PCCC_BANQUYEN.");
            else if (kq.Loi.Count > 0) { sb.Append(CHUA_TINH); Ke(sb, kq.Loi, int.MaxValue); }
            else if (kq.Lo.Count == 0) { sb.Append(CHUA_CO); xau = false; }
            else
            {
                MucDat kl = kq.So.KetLuan();
                if (kq.Thieu.Count > 0) { sb.Append("Còn thiếu số liệu (ô cam):"); Ke(sb, Thieu(), int.MaxValue); }
                else
                {
                    sb.Append(SoTinh.ChuMuc(kl));
                    xau = kl == MucDat.KhongDat;
                }
                foreach (MucDat m in new MucDat[] { MucDat.KhongDat, MucDat.CanhBao })
                    foreach (PhepKiem p in kq.So.Kiem)
                        if (p.Muc == m) sb.Append("\r\n  • ").Append(p.Ten).Append(": ").Append(p.GiaTri).Append(" (cần ").Append(p.DieuKien).Append("). ").Append(p.GhiChu);
            }
            foreach (string s in PhienDien.LuuY) sb.Append("\r\nLưu ý: ").Append(s);
            if (khacBanVe) sb.Append("\r\nSơ đồ đã quét ở bản vẽ ").Append(Path.GetFileName(PhienDien.BanVe)).Append(", đang mở ").Append(Path.GetFileName(doc.Name)).Append(".");
            tomTat.ForeColor = xau ? GiaoDien.Do : GiaoDien.ChuDam;
            tomTat.Text = sb.ToString();
            if (kq.So == null || kq.Lo.Count == 0) luoiKq.Nap(null, null); else luoiKq.Nap(kq.So.Bang, kq.So.Kiem);
        }

        const string CHUA_TINH = "Chưa tính được, sửa các ô sau (nền đỏ: sai, nền cam: thiếu):";
        const string CHUA_CO = "Chưa có lộ nào: bấm Quét sơ đồ, hoặc Thêm lộ rồi gõ Đến, P, L; lộ lấy điện từ tủ khác tủ nguồn thì gõ thêm ô Từ.";

        List<string> Thieu() { return kq.Thieu.ConvertAll(delegate(string s) { return "Lộ " + s + "."; }); }

        static void Ke(StringBuilder sb, List<string> ds, int toiDa)
        {
            for (int i = 0; i < ds.Count && i < toiDa; i++) sb.Append("\r\n  • ").Append(ds[i]);
            if (ds.Count > toiDa) sb.Append("\r\n  … và ").Append(ds.Count - toiDa).Append(" chỗ nữa");
        }

        /// Tính lại; chưa đủ số liệu thì nói thiếu, sai ô nào của lộ nào.
        bool DuSo()
        {
            Hien();
            if (kq.So != null && kq.Lo.Count > 0 && kq.Thieu.Count == 0) return true;
            StringBuilder sb = new StringBuilder();
            if (kq.Loi.Count > 0) { sb.Append(CHUA_TINH); Ke(sb, kq.Loi, 15); }
            else if (kq.Thieu.Count > 0) { sb.Append("Còn thiếu số liệu (nền cam):"); Ke(sb, Thieu(), 15); }
            else sb.Append(kq.So == null ? tomTat.Text : CHUA_CO);
            MessageBox.Show(sb.ToString(), TIEU_DE);
            return false;
        }

        void ThuyetMinh()
        {
            if (!DuSo()) return;
            string f = PhienDien.GhiThuyetMinh(kq, PhienDien.ThuMucKq);
            try { Process.Start(f); }
            catch (Exception ex) { MessageBox.Show("Đã ghi " + f + " nhưng không mở được trình duyệt: " + ex.Message, TIEU_DE); }
        }
    }
}
