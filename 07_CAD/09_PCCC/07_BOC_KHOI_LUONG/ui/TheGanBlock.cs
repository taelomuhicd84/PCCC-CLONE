// Thẻ Gán block: mọi block trong bản vẽ, mã máy gợi ý và lý do; nhận, chọn mã khác, bỏ. LuoiGan dùng chung với phần layer của bản vẽ (TheLayer.cs). C# 5.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TKPCCC.TinhToan;

namespace TKPCCC.KhoiLuong
{
    /// Một block hoặc một layer của bản vẽ trong lưới gán.
    class MonGan
    {
        public string Ten = "", Khoa = "";
        public string[] Phu = new string[0]; // ô của các cột riêng
        public string Ma = ""; public bool DaGan; // đã gán mà không có mã = người dùng bảo đừng đếm
        public GoiY Goi; public List<string> Handle;
        public string Nhac = "";             // in trước gợi ý
        public Func<string, string> Gan;     // nhận mã, trả "" hoặc câu lỗi
        public string TinhTrang { get { return DaGan ? (Ma == "" ? "Không đếm" : "Đã gán") : Ma != "" ? "Máy đoán" : "Chưa gán"; } }
        public bool GoiChac { get { return !DaGan && Goi.Chac >= GoiY.NGUONG && Lenh.KL_DuLieu().Tim(Goi.Ma) != null; } }
    }

    class LuoiGan : UserControl
    {
        readonly CuaSoKhoiLuong cs;
        readonly string goi;                 // "block" | "layer"
        readonly string[] cotPhu;
        readonly Func<VatTuKl, bool> maDuoc;
        readonly Func<string, Image> anh;    // null = không có cột ảnh
        readonly DataGridView g;
        readonly ComboBox tinhTrang;
        readonly TextBox tim;
        readonly CheckBox chuaGan = new CheckBox();
        readonly System.Windows.Forms.Timer veAnh = new System.Windows.Forms.Timer(); // vẽ ảnh từng cái giữa các lần rảnh, chỉ hàng đang nhìn thấy: mở thẻ không khựng
        Func<List<MonGan>> nguon = () => new List<MonGan>();

        public LuoiGan(CuaSoKhoiLuong cs, string goi, string tieuDe, string[] cotPhu, int[] rong, Func<VatTuKl, bool> maDuoc, Func<string, Image> anh)
        {
            this.cs = cs; this.goi = goi; this.cotPhu = cotPhu; this.maDuoc = maDuoc; this.anh = anh;
            Dock = DockStyle.Fill;
            FlowLayoutPanel nut = CuaSoTinhToan.Dai();
            CuaSoKhoiLuong.Nut(nut, "Nhận hết dòng chắc", delegate { Gan(nguon().Where(m => m.GoiChac), m => m.Goi.Ma); });
            CuaSoKhoiLuong.Nut(nut, "Nhận gợi ý", delegate { Gan(Chon().Where(m => m.Goi.Ma != ""), m => m.Goi.Ma); });
            CuaSoKhoiLuong.Nut(nut, "Chọn mã…", ChonMa);
            CuaSoKhoiLuong.Nut(nut, "Không đếm", delegate { Gan(Chon(), m => BoDuLieu.BO_QUA); });
            CuaSoKhoiLuong.Nut(nut, "Bỏ gán", delegate { Gan(Chon().Where(m => m.DaGan), m => ""); });
            tinhTrang = CuaSoKhoiLuong.HopChon(nut, 130, Hien, "Tất cả", "Chưa gán", "Máy đoán", "Đã gán", "Không đếm");
            tim = CuaSoKhoiLuong.OTim(nut, Hien);
            chuaGan.Text = "Chỉ hiện chưa gán"; chuaGan.AutoSize = true; chuaGan.Margin = new Padding(6, 8, 6, 3);
            chuaGan.CheckedChanged += delegate { GiaoDien.An(Hien); }; // kể cả dòng máy đoán: bạn chưa nhận
            nut.Controls.Add(chuaGan);

            g = CuaSoKhoiLuong.Luoi(anh == null ? 36 : 52);
            g.ReadOnly = true; g.MultiSelect = true;
            if (anh == null) g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; // có ảnh thì không: cao dòng sẽ theo cỡ thật của ảnh
            CuaSoKhoiLuong.CotXem(g, r => ((MonGan)r.Tag).Handle, cs);
            if (anh != null)
            {
                CuaSoKhoiLuong.CotAnh(g);
                veAnh.Interval = 15; veAnh.Tick += delegate { VeMotAnh(); };
                g.Scroll += delegate { veAnh.Start(); }; g.SizeChanged += delegate { veAnh.Start(); }; g.VisibleChanged += delegate { if (g.Visible) GiaoDien.An(Hien); }; // thẻ Block mẫu có thể vừa đổi tên block
                Disposed += delegate { veAnh.Dispose(); };
            }
            CuaSoKhoiLuong.Cot(g, "ten", goi == "block" ? "Block" : "Layer", 190, false, false);
            for (int i = 0; i < cotPhu.Length; i++) CuaSoKhoiLuong.Cot(g, "phu" + i, cotPhu[i], rong[i], rong[i] < 90, false);
            CuaSoKhoiLuong.Cot(g, "ma", "Đang tính là", 210, false, false);
            CuaSoKhoiLuong.Cot(g, "tt", "Tình trạng", 86, true, false);
            CuaSoKhoiLuong.Gian(CuaSoKhoiLuong.Cot(g, "goi", "Máy gợi ý", 220, false, false), 220);
            Controls.Add(g);
            if (tieuDe != "") Controls.Add(GiaoDien.TieuDe(tieuDe));
            Controls.Add(nut);
        }

        public void Nap(Func<List<MonGan>> ds) { nguon = ds; Hien(); }

        /// Vẽ ảnh cho hàng đầu tiên đang nhìn thấy mà chưa vẽ; hết thì nghỉ tới khi cuộn, đổi cỡ, nạp lại.
        void VeMotAnh()
        {
            veAnh.Stop();
            if (!g.Visible || g.FirstDisplayedScrollingRowIndex < 0) return;
            DataGridViewRow r = g.Rows.Cast<DataGridViewRow>().Skip(g.FirstDisplayedScrollingRowIndex).Take(g.DisplayedRowCount(true)).FirstOrDefault(x => x.Cells["anh"].Tag == null);
            if (r == null) return;
            r.Cells["anh"].Tag = true; // đã thử: không vẽ được cũng không thử lại mãi
            r.Cells["anh"].Value = anh(((MonGan)r.Tag).Khoa);
            veAnh.Start();
        }

        List<MonGan> Chon()
        {
            return g.SelectedRows.Cast<DataGridViewRow>().OrderBy(r => r.Index).Select(r => (MonGan)r.Tag).ToList();
        }

        void Hien()
        {
            HashSet<string> chon = new HashSet<string>(Chon().Select(m => m.Khoa));
            int cuon = g.FirstDisplayedScrollingRowIndex;
            BoDuLieu d = Lenh.KL_DuLieu();
            string loc = tinhTrang.SelectedIndex > 0 ? (string)tinhTrang.SelectedItem : null;
            g.Rows.Clear();
            foreach (MonGan m in nguon())
            {
                string ma = CuaSoKhoiLuong.TenMa(d, m.Ma);
                string goiY = m.Nhac + (m.Goi.Ma == "" ? m.Goi.LyDo : CuaSoKhoiLuong.TenMa(d, m.Goi.Ma) + ", chắc " + SoVn.VietGon(m.Goi.Chac * 100, 0) + " %" + (m.Goi.LyDo == "" ? "" : ": " + m.Goi.LyDo));
                if ((loc != null && m.TinhTrang != loc) || (chuaGan.Checked && m.DaGan) || !CuaSoKhoiLuong.Khop(tim.Text, m.Ten, ma, goiY, string.Join(" ", m.Phu))) continue;
                DataGridViewRow r = g.Rows[g.Rows.Add()];
                r.Tag = m;

                r.Cells["ten"].Value = m.Ten; r.Cells["ma"].Value = ma; r.Cells["tt"].Value = m.TinhTrang; r.Cells["goi"].Value = goiY;
                for (int i = 0; i < cotPhu.Length; i++) r.Cells["phu" + i].Value = m.Phu[i];
                foreach (DataGridViewCell o in r.Cells) if (o is DataGridViewTextBoxCell) o.ToolTipText = Convert.ToString(o.Value);
                if (m.TinhTrang == "Máy đoán") foreach (string c in new[] { "ma", "tt" }) CuaSoKhoiLuong.To(r.Cells[c].Style, CuaSoKhoiLuong.NEN_DOAN);
            }
            if (chon.Count > 0 && g.Rows.Count > 0)
            {
                g.ClearSelection();
                foreach (DataGridViewRow r in g.Rows) if (chon.Contains(((MonGan)r.Tag).Khoa)) r.Selected = true;
            }
            if (cuon >= 0 && cuon < g.Rows.Count) g.FirstDisplayedScrollingRowIndex = cuon;
            if (anh != null) veAnh.Start();
        }

        void ChonMa()
        {
            List<MonGan> ds = Chon();
            if (ds.Count == 0) return;
            string ma = CuaSoKhoiLuong.ChonMa((ds.Count == 1 ? ds[0].Ten : ds.Count + " " + goi) + " là gì?", maDuoc, "");
            if (ma != null) Gan(ds, m => ma);
        }

        void Gan(IEnumerable<MonGan> ds, Func<MonGan, string> ma)
        {
            int n = 0; string loi = "";
            foreach (MonGan m in ds.ToList())
            {
                loi = m.Gan(ma(m));
                if (loi != "") { loi = m.Ten + ": " + loi; break; }
                n++;
            }
            Hien();
            if (n > 0) cs.DaSua("Đã sửa " + n + " " + goi + ".");
            else if (loi == "") cs.Bao("Không có " + goi + " nào để làm việc này: chọn dòng khác.", false);
            if (loi != "") cs.Bao((n > 0 ? "Đã sửa " + n + " " + goi + ", dừng ở " : "") + loi, true);
        }
    }

    public class TheGanBlock : TheKl
    {
        readonly LuoiGan luoi;
        readonly Dictionary<string, Image> anh = new Dictionary<string, Image>(); // giữ qua các lần bóc lại, khoá có vân tay nên block đổi hình thì vẽ lại: vẽ một ảnh phải đọc bản vẽ
        PhienKl phien; string banVe = "";

        public TheGanBlock(CuaSoKhoiLuong cs) : base(cs)
        {
            luoi = new LuoiGan(cs, "block", "", new[] { "Trạng thái", "Số", "Chữ trong block" }, new[] { 110, 52, 120 }, v => v.Dvt != "m" && v.Dvt != "m2", Anh);
            Controls.Add(luoi);
            Disposed += delegate { XoaAnh(); };
        }

        void XoaAnh() { foreach (Image i in anh.Values) if (i != null) i.Dispose(); anh.Clear(); }

        Image Anh(string khoa)
        {
            Image i; string k = khoa + "|" + Lenh.NenSang; // nét vẽ hợp màu nền
            if (anh.TryGetValue(k, out i)) return i;
            i = CuaSoKhoiLuong.DocAnh(Lenh.KL_AnhBlock(phien.Block.First(x => Khoa(x) == khoa)));
            if (i != null) anh[k] = i; // chưa vẽ được (bản vẽ đang bận): lần nạp sau thử lại
            return i;
        }

        static string Khoa(BlockLa b) { return b.Khoa + "|" + b.VanTay; }

        public override void Nap(PhienKl p)
        {
            string bv = p == null ? "" : p.DuongDan;
            if (bv != banVe) { luoi.Nap(() => new List<MonGan>()); XoaAnh(); } // lưới bỏ ảnh cũ trước khi huỷ ảnh
            phien = p; banVe = bv;
            // Việc còn phải làm lên trước: chưa gán, có gợi ý, nhiều cái nhất.
            luoi.Nap(() => p == null ? new List<MonGan>() : p.Block.OrderBy(b => b.DaGan ? 1 : 0).ThenBy(b => b.GoiY.Ma == "" ? 1 : 0).ThenByDescending(b => b.So).Select(Mon).ToList());
        }

        static MonGan Mon(BlockLa b)
        {
            string trung = b.DaGan ? null : Lenh.KL_DuLieu().BlockThay.Where(p => p.Value.Equals(b.Ten, StringComparison.OrdinalIgnoreCase)).Select(p => p.Key).FirstOrDefault();
            return new MonGan
            {
                Nhac = trung == null ? "" : "Trùng tên block thay mẫu " + trung + " nhưng khác hình nên chưa tính. ",
                Ten = b.Ten, Khoa = Khoa(b), Phu = new[] { b.TrangThai, SoVn.VietGon(b.So, 0), string.Join(", ", b.Chu.ToArray()) }, Ma = b.Ma, DaGan = b.DaGan, Goi = b.GoiY, Handle = b.Handle,
                Gan = ma => Lenh.KL_GanBlock(b, ma)
            };
        }
    }
}
