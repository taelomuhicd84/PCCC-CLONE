// Thẻ Layer: trên là bộ layer mẫu (đổi tên, màu, kiểu nét, cả bộ tên), dưới là layer của bản vẽ và mã đang tính (cad/LopKl.cs, cad/LenhKl.cs làm). C# 5.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TKPCCC.TinhToan;

namespace TKPCCC.KhoiLuong
{
    public class TheLayer : TheKl
    {
        readonly DataGridView g = CuaSoKhoiLuong.Luoi(28);
        readonly LuoiGan luoi;
        bool dangNap;

        public TheLayer(CuaSoKhoiLuong cs) : base(cs)
        {
            FlowLayoutPanel nut = CuaSoTinhToan.Dai();
            CuaSoKhoiLuong.Nut(nut, "Bộ tên $.", delegate { Xong(Lenh.KL_BoTen("$."), "Đã đổi layer mẫu sang bộ tên $."); });
            CuaSoKhoiLuong.Nut(nut, "Bộ tên PCCC_", delegate { Xong(Lenh.KL_BoTen("PCCC_"), "Đã đổi layer mẫu sang bộ tên PCCC_."); });
            CuaSoKhoiLuong.Nut(nut, "Tạo vào bản vẽ", delegate { Xong(Lenh.KL_TaoLop(), "Đã tạo bộ layer mẫu trong bản vẽ."); });
            CuaSoKhoiLuong.Nut(nut, "Trả về mẫu", TraMau);

            g.MultiSelect = true;
            CuaSoKhoiLuong.Gian(CuaSoKhoiLuong.Cot(g, "loai", "Dùng cho", 260, false, false), 220);
            CuaSoKhoiLuong.Cot(g, "ma", "Mã", 160, false, false);
            CuaSoKhoiLuong.Cot(g, "ten", "Tên layer", 230, false, true);
            CuaSoKhoiLuong.Cot(g, "mau", "Màu", 70, true, true).ToolTipText = "Số màu AutoCAD 1–255";
            CuaSoKhoiLuong.Cot(g, "net", "Kiểu nét", 140, false, true);
            g.CellEndEdit += delegate(object s, DataGridViewCellEventArgs e) { if (!dangNap) GiaoDien.An(delegate { SauSua(g.Rows[e.RowIndex], g.Columns[e.ColumnIndex].Name); }); };

            luoi = new LuoiGan(cs, "layer", "Layer của bản vẽ: đang tính là gì", new[] { "Màu", "Kiểu nét", "Số nét", "Mét" }, new[] { 50, 100, 62, 80 }, v => v.Loai == "tuyen" || v.Nhom == "ong_gio", null);
            SplitContainer hai = new SplitContainer(); hai.Dock = DockStyle.Fill; hai.Orientation = Orientation.Horizontal; hai.Size = new Size(1000, 620); hai.SplitterDistance = 280;
            hai.Panel1.Controls.Add(g); hai.Panel1.Controls.Add(GiaoDien.TieuDe("Layer mẫu: bấm đúp để sửa tên, màu, kiểu nét")); hai.Panel1.Controls.Add(nut);
            hai.Panel2.Controls.Add(luoi);
            Controls.Add(hai);
        }

        public override void Nap(PhienKl p)
        {
            NapMau();
            luoi.Nap(() => p == null ? new List<MonGan>() : p.Lop.Select(Mon).OrderBy(m => m.DaGan ? 1 : 0).ToList());
        }

        static MonGan Mon(LopLa l)
        {
            return new MonGan
            {
                Ten = l.Lop, Khoa = l.Khoa, Phu = new[] { l.Mau == 256 ? "layer" : l.Mau.ToString(), l.KieuNet, SoVn.VietGon(l.SoNet, 0), SoVn.Viet(l.Met, 2) }, Ma = l.Ma, DaGan = l.DaGan, Goi = l.GoiY, Handle = l.Handle,
                Gan = ma => Lenh.KL_GanLop(l, ma)
            };
        }

        void NapMau()
        {
            BoDuLieu d = Lenh.KL_DuLieu();
            string khoa = g.CurrentRow == null ? "" : ((LopMauKl)g.CurrentRow.Tag).Ma;
            dangNap = true;
            try
            {
                g.Rows.Clear();
                foreach (LopMauKl l in Lenh.KL_DsLopMau())
                {
                    VatTuKl v = d.Tim(l.Ma); LopMauKl goc = Goc(d, l.Ma);
                    DataGridViewRow r = g.Rows[g.Rows.Add(v != null ? v.Ten : l.GhiChu, l.Ma, l.Ten, l.Mau, l.KieuNet)];
                    r.Tag = l;
                    if (l.Ma == khoa) g.CurrentCell = r.Cells["ten"];
                    foreach (string c in new[] { "ten", "net" }) if (goc != null && Chu(l, c) != Chu(goc, c)) CuaSoKhoiLuong.To(r.Cells[c].Style, CuaSoKhoiLuong.NEN_GO);
                    short aci;
                    if (short.TryParse(l.Mau, out aci) && aci > 0 && aci < 256 && (aci < 10 || VeGdi.MauAci(aci) != VeGdi.MauAci(255))) // MauAci chỉ biết vài màu, còn lại trả xám: để ô không màu
                    {
                        Color m = VeGdi.MauAci(aci); DataGridViewCellStyle s = r.Cells["mau"].Style;
                        s.BackColor = s.SelectionBackColor = m; s.ForeColor = s.SelectionForeColor = 0.299 * m.R + 0.587 * m.G + 0.114 * m.B > 110 ? Color.Black : Color.White;
                    }
                }
            }
            finally { dangNap = false; }
        }

        static LopMauKl Goc(BoDuLieu d, string ma) { return d.LopMau.FirstOrDefault(x => x.Ma == ma); }
        static string Chu(LopMauKl l, string cot) { return cot == "ten" ? l.Ten : cot == "mau" ? l.Mau : l.KieuNet; }

        void SauSua(DataGridViewRow r, string cot)
        {
            LopMauKl l = (LopMauKl)r.Tag; string v = CuaSoKhoiLuong.O(r, cot), cu = Chu(l, cot); int so;
            if (v == cu) return;
            r.Cells[cot].Value = cu;
            if (v == "") return;
            if (cot == "mau" && (!int.TryParse(v, out so) || so < 1 || so > 255)) { Cs.Bao("Màu phải là số 1–255, đang gõ \"" + v + "\". Giữ màu cũ.", true); return; }
            Xong(cot == "ten" ? Lenh.KL_DoiTenLop(l.Ma, v) : LuuMau(new List<string> { l.Ma }, x => { if (cot == "mau") x.Mau = v; else x.KieuNet = v; }), "Đã sửa layer mẫu " + (cot == "ten" ? v : l.Ten) + ".");
        }

        static string LuuMau(List<string> ma, Action<LopMauKl> sua)
        {
            List<LopMauKl> ds = Lenh.KL_DsLopMau();
            foreach (LopMauKl x in ds) if (ma.Contains(x.Ma)) sua(x);
            return Lenh.KL_LuuLopMau(ds);
        }

        void TraMau()
        {
            BoDuLieu d = Lenh.KL_DuLieu();
            List<LopMauKl> chon = g.SelectedRows.Cast<DataGridViewRow>().Select(r => (LopMauKl)r.Tag).Where(l => Goc(d, l.Ma) != null).ToList();
            if (chon.Count == 0) return;
            Xong(LuuMau(chon.Select(l => l.Ma).ToList(), x => { LopMauKl goc = Goc(d, x.Ma); x.Ten = goc.Ten; x.Mau = goc.Mau; x.KieuNet = goc.KieuNet; }), "Đã trả " + chon.Count + " layer về mẫu.");
        }

        // Nạp lại lưới ngay trong CellEndEdit gây gọi lồng: hoãn ra ngoài sự kiện. Lỗi giữa chừng cũng nạp lại để thấy phần đã đổi.
        void Xong(string loi, string cau)
        {
            BeginInvoke((Action)delegate { GiaoDien.An(delegate { Nap(Cs.Phien); }); }); // cả lưới dưới: layer của bản vẽ vừa đổi tên theo
            if (Cs.Duoc(loi)) Cs.DaSua(cau);
        }
    }
}
