// Trang 13 · Hút khói thật (TrangHutKhoi) ngoài AutoCAD; khung thử, desktop ẩn, canh hộp thoại ở ThuTrangTl.cs. Đặt THU_ANH = thư mục thì ghi ảnh từng thẻ.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using TKPCCC;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
public static partial class ThuTrangTl
{
    static TrangHutKhoi hk;
    static T Fh<T>(string ten) { return (T)typeof(TrangHutKhoi).GetField(ten, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(hk); }
    static VungHk VungHkMoi(string ten, double x, double rong, double cao)
    {
        VungHk v = new VungHk(); v.A = rong * cao; v.Ts = ThamSoHk.TaoVung(ten, v.A);
        v.Bien.AddRange(new double[][] { new double[] { x, 0 }, new double[] { x + rong, 0 }, new double[] { x + rong, cao }, new double[] { x, cao } });
        return v;
    }
    /// Ô giá trị của lần gặp thứ lan của mã (ô vùng lặp theo từng vùng); không hiện ⇒ null.
    static DataGridViewCell OHk(string ma, int lan)
    {
        DataGridView g = (DataGridView)Fh<LuoiThamSo>("luoi").Controls[0];
        foreach (DataGridViewRow r in g.Rows) { ThamSo t = r.Tag as ThamSo; if (t != null && t.Ma == ma && lan-- == 0) return r.Cells[2]; }
        return null;
    }
    static void GoHk(string ma, int lan, string v)
    {
        DataGridViewCell o = OHk(ma, lan); if (o == null) { Kt("HK co o " + ma, false, "khong thay"); return; }
        if (o is DataGridViewComboBoxCell) o.Value = v; else { Go(o.DataGridView, o.RowIndex, 2, v); Roi(o.DataGridView, o.RowIndex); }
        Bom();
    }
    static string BamHk(string nut) { NutAq(hk, nut).PerformClick(); Bom(); return Hop(); }
    static string ChuHk() { string s = Fh<Label>("mucKl").Text; foreach (Label l in Fh<Label[]>("soChinh")) s += " · " + l.Text; return s + " || " + Fh<TextBox>("cau").Text; }

    static void ChayHk()
    {
        var doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument; List<string> gui = Autodesk.AutoCAD.ApplicationServices.Document.Gui; string h;
        doc.Name = "hk.dwg"; PhienHutKhoi.Vung.Clear(); PhienHutKhoi.Tho = null; PhienHutKhoi.Ts = new List<ThamSo>();
        CuaSoTinhToan.Mo("13"); Bom();
        Form cs = (Form)typeof(CuaSoTinhToan).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        hk = (TrangHutKhoi)((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cs))["13"];
        TabControl the = Fh<TabControl>("the");

        // ----- 1. chưa có gì -----
        Kt("HK chua co gi: noi bam nut nao", ChuHk().StartsWith("CHƯA TÍNH ĐƯỢC") && ChuHk().Contains("bấm Quét mặt bằng"), ChuHk());
        SoiHai(cs, "1_chua_co_gi");
        int n = gui.Count;
        foreach (string s in new string[] { "2 Đề xuất tuyến", "4 Vẽ kết quả", "Thuyết minh", "Excel" }) { h = BamHk(s); Kt("  " + s + " khi thieu so: noi thieu gi, khong gui lenh", h.Contains("Chưa có vùng hút khói") && gui.Count == n && cs.Visible, h); }

        // ----- 2. bốn nút lệnh cất cửa sổ, xong hoặc Esc thì hiện lại -----
        h = BamHk("1 Quét mặt bằng"); Kt("HK Quet: gui lenh, cat cua so", gui[gui.Count - 1] == "PCCC_TT_HUTKHOI" && !cs.Visible && h == "khong hop thoai", h);
        PhienHutKhoi.DatVung("hk.dwg", new List<VungHk> { VungHkMoi("KHO VẬT TƯ", 0, 20, 10), VungHkMoi("HÀNH LANG TẦNG HẦM", 20.2, 12, 2.4) }, new double[] { 0, 0 });
        PhienHutKhoi.Tho = new ThoHk { Quat = new double[] { 34, 1.2 } };
        doc.Xong(false); Bom(); Kt("  lenh xong: hien lai, co hai vung, bao thieu rong canh cua bang ten o", cs.Visible && OHk("HK_VTEN", 1) != null && ChuHk().Contains("HÀNH LANG TẦNG HẦM: thiếu Rộng cánh cửa lớn nhất"), ChuHk());
        h = BamHk("2 Đề xuất tuyến"); Kt("  De xuat khi con thieu o: noi ten o", h.Contains("Rộng cánh cửa lớn nhất") && !h.Contains("HK_"), h);
        GoHk("HK_VB", 0, "0,9"); Kt("  go 0,9: ra Q, nhac viec ke", ChuHk().Contains("CHƯA CÓ TUYẾN") && ChuHk().Contains("m³/h") && ChuHk().Contains("2 Đề xuất tuyến"), ChuHk());
        KtLan("HK lan chuot the So lieu", (DataGridView)Fh<LuoiThamSo>("luoi").Controls[0], 2, true);
        SoiHai(cs, "2_co_vung");
        foreach (string s in new string[] { "Thuyết minh", "Excel" }) { h = BamHk(s); Kt("  " + s + " khi chua co tuyen: noi vi sao", h.Contains("Chưa có tuyến ống"), h); }

        // ----- 3. đổi loại vùng: ô hiện, ô ẩn theo loại; số của vùng khác còn -----
        GoHk("HK_VY", 0, "3"); GoHk("HK_VLOAI", 0, Hk.LOAI_VUNG[Hk.LOAI_HANH_LANG]);
        Kt("HK vung 1 thanh hanh lang: o cua hien, o phong an, vung 2 con 0,9", OHk("HK_VY", 0) == null && Convert.ToString(OHk("HK_VB", 0).Value) == "" && Convert.ToString(OHk("HK_VB", 1).Value) == "0,9", ChuHk());
        GoHk("HK_VLOAI", 0, Hk.LOAI_VUNG[0]); Kt("  tro lai phong: so 3 m con", Convert.ToString(OHk("HK_VY", 0).Value) == "3" && OHk("HK_VB", 1) == null, ChuHk());
        GoHk("HK_VTEN", 0, "GARA"); Kt("  doi ten vung: tieu de nhom doi, ong EI 60", Convert.ToString(OHk("HK_VTEN", 0).DataGridView.Rows[0].Cells[0].Value) == "Vùng 1 · GARA" && Convert.ToString(OHk("HK_EI", 0).Value) == "EI 60", Convert.ToString(OHk("HK_EI", 0).Value));
        DataGridView gT = OHk("HK_VTEN", 0).DataGridView; gT.FirstDisplayedScrollingRowIndex = 3; GoHk("HK_GOP", 0, Hk.Tim(PhienHutKhoi.Ts, "HK_GOP").LuaChon[1]);
        Kt("  doi hop chon: luoi khong nhay ve dau", gT.FirstDisplayedScrollingRowIndex > 0, gT.FirstDisplayedScrollingRowIndex.ToString());

        // ----- 4. có tuyến: tự sang thẻ Kết quả một lần -----
        BamHk("2 Đề xuất tuyến"); List<string> loi = new List<string>(); PhienHutKhoi.DeXuat(loi); doc.Xong(false); Bom();
        Kt("HK de xuat xong: ra H, sang the Ket qua", gui[gui.Count - 1] == "PCCC_TT_HK_DEXUAT" && the.SelectedIndex == 1 && ChuHk().Contains("H cần") && ChuHk().Contains("số tạm tính (*)"), string.Join("|", loi.ToArray()) + ChuHk());
        SoiHai(cs, "3_du_ket_qua");
        the.SelectedIndex = 0; Bom(); string cu = ChuHk(); GoHk("HK_Q", 0, "9000"); Kt("  go Q: H doi, van o the So lieu", ChuHk().Contains("Q 9.000 m³/h") && ChuHk() != cu && the.SelectedIndex == 0, ChuHk());
        GoHk("HK_H", 0, "100"); Kt("  chon 100 Pa: KHONG DAT", ChuHk().StartsWith("KHÔNG ĐẠT") && ChuHk().Contains("chọn 100 Pa"), ChuHk());
        BamHk("4 Vẽ kết quả"); Kt("  Ve ket qua: gui lenh", gui[gui.Count - 1] == "PCCC_TT_HK_VE" && !cs.Visible, gui[gui.Count - 1]); doc.Xong(true); Bom(); Kt("  Esc: hien lai, so con", cs.Visible && ChuHk().Contains("chọn 100 Pa"), ChuHk());

        // ----- 5. tuyến có lỗi -----
        PhienHutKhoi.Tho.Mieng[0].Y += 1.6; PhienHutKhoi.Tho.Quat[0] += 3; hk.MoLai(); Bom();
        Kt("HK tuyen loi: con Q, het H, chi cach sua", ChuHk().StartsWith("TUYẾN CÓ LỖI") && ChuHk().Contains("Q 9.000") && !ChuHk().Contains("H cần") && ChuHk().Contains("3 Quét lại tuyến"), ChuHk());
        SoiHai(cs, "4_tuyen_loi");
        h = BamHk("Excel"); Kt("  Excel bi chan, noi loi", h.Contains("Lỗi 1") && h.Contains("khoanh đỏ"), h);

        PhienHutKhoi.Tho.He = "HK-09"; hk.MoLai(); Bom(); h = BamHk("Thuyết minh"); PhienHutKhoi.Tho.He = "";
        Kt("HK tuyen cua he khac: bao loi, chi nut, khong ghi ho so", ChuHk().StartsWith("TUYẾN CÓ LỖI") && !ChuHk().Contains("H cần") && h.Contains("Tuyến đang giữ là của hệ HK-09, bấm Quét lại tuyến"), ChuHk() + h);

        // ----- 6. bản vẽ khác; không có bản vẽ -----
        doc.Name = "khac.dwg"; hk.MoLai(); Bom(); Kt("HK ban ve khac: bao", ChuHk().StartsWith("BẢN VẼ KHÁC") && ChuHk().Contains("hk.dwg") && ChuHk().Contains("số đã gõ của bản vẽ kia mất"), ChuHk());
        n = gui.Count; h = BamHk("4 Vẽ kết quả"); Kt("  Ve bi chan", h.Contains("bản vẽ khác") && gui.Count == n, h); doc.Name = "hk.dwg";
        var ds = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager; ds.MdiActiveDocument = null; h = BamHk("1 Quét mặt bằng"); ds.MdiActiveDocument = doc;
        Kt("HK khong co ban ve: bao, cua so khong bien mat", h.Contains("Chưa mở bản vẽ") && cs.Visible, h);

        // ----- 7. lượt tự động: hộp chọn hệ, lưới vùng, ô công trình -----
        ComboBox heChon = Fh<ComboBox>("heChon"); DataGridView gV = Fh<DataGridView>("gVung");
        Kt("HK chua co he nao luu: hop chon he an", !heChon.Visible, heChon.Items.Count.ToString());
        h = BamHk("Tự động từ vùng"); Kt("  Tu dong: gui lenh, cat cua so", gui[gui.Count - 1] == "PCCC_TT_HK_TUDONG" && !cs.Visible && h == "khong hop thoai", h);
        foreach (string he in new string[] { "HK-T1-P", "HK-T2-P" })
        {
            PhienHutKhoi.Vung.Clear(); PhienHutKhoi.Tho = null; PhienHutKhoi.HeVung = ""; PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh(); Hk.Tim(PhienHutKhoi.Ts, "HK_TEN").GiaTri = he;
            PhienHutKhoi.DatVung("hk.dwg", new List<VungHk> { VungHkMoi("HỘI TRƯỜNG " + he, 0, 20, 15) }, new double[] { 0, 0 }); PhienHutKhoi.LuuHe();
        }
        int stt = 0;
        foreach (string ten in new string[] { "HỘI TRƯỜNG TẦNG 1", "HÀNH LANG", "KHO" })
        {
            VungHk v = VungHkMoi(ten, 0, 20 - 8 * stt, 15 - 6 * stt); v.Ts = ThamSoHk.TaoVung(ten, v.A, Lenh.TT_HkCongTrinh());
            Lenh.TT_HkVungTd.Add(new VungTd { V = v, Ten = ten, Tang = stt == 2 ? -1 : 1, GiapNgoai = true }); stt++;
        }
        PhanLoaiHk.Xet(Lenh.TT_HkVungTd, Lenh.TT_HkCongTrinh()); doc.Xong(false); Bom();
        the.SelectedIndex = 2; Bom();
        Kt("HK tu dong xong: hai he de chon, luoi ba vung co ly do + dieu", heChon.Visible && heChon.Items.Count == 2 && (string)heChon.SelectedItem == "HK-T2-P" && gV.Rows.Count == 3 && (bool)gV.Rows[0].Cells[4].Value && Convert.ToString(gV.Rows[0].Cells[5].Value).StartsWith("QCVN 06 D.2") && Convert.ToString(gV.Rows[2].Cells[1].Value) == "Hầm 1",
            heChon.Items.Count + " he, " + gV.Rows.Count + " vung, " + (gV.Rows.Count > 0 ? Convert.ToString(gV.Rows[0].Cells[5].Value) : ""));
        SoiHai(cs, "5_tu_dong"); the.SelectedIndex = 2; Bom();
        gV.CurrentCell = gV.Rows[0].Cells[4]; gV.BeginEdit(false); gV.CurrentCell.Value = false; Bom(); ThamSo vh = Hk.Tim(Lenh.TT_HkVungTd[0].V.Ts, "HK_VHUT");
        Kt("  tat cot Hut: ghi o HK_VHUT = Khong, nhac chay lai", !Lenh.TT_HkVungTd[0].Bat && vh.GiaTri == "Không" && vh.Nguon == NguonSo.Nhap && Convert.ToString(gV.Rows[0].Cells[6].Value).Contains("áp dụng"), vh.GiaTri);
        the.SelectedIndex = 0; Bom(); GoHk("HK_Q", 0, "7000"); heChon.SelectedItem = "HK-T1-P"; Bom();
        Kt("HK doi he: sang vung cua he kia, co luu y cua he do", Convert.ToString(OHk("HK_VTEN", 0).Value).EndsWith("HK-T1-P") && Convert.ToString(OHk("HK_Q", 0).Value) == "" && ChuHk().Contains("Lưu ý của hệ HK-T1-P"), ChuHk());
        heChon.SelectedItem = "HK-T2-P"; Bom(); Kt("  quay lai: so vua go con", Convert.ToString(OHk("HK_Q", 0).Value) == "7000", Convert.ToString(OHk("HK_Q", 0).Value));

        Lenh.TT_HkTin = "Lệnh vừa rồi chưa chạy xong: đang ở layout."; hk.MoLai(); Bom(); Kt("HK lenh loi: cau loi len dau trang", ChuHk().Contains("• Lệnh vừa rồi chưa chạy xong: đang ở layout."), ChuHk());
        Lenh.TT_HkTin = ""; hk.MoLai(); Bom(); Kt("  lenh sau chay duoc: het cau loi", !ChuHk().Contains("Lệnh vừa rồi"), ChuHk());
        PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh(); Hk.Tim(PhienHutKhoi.Ts, "HK_TEN").GiaTri = "HK-T2-P"; GoHk("HK_Q", 0, "8000"); // như spec chạy lúc trang đang mở
        Kt("HK phien thay o luc trang dang mo: nap lai luoi, co bao", ChuHk().Contains("trang đã nạp lại") && PhienHutKhoi.Ts.Contains((ThamSo)OHk("HK_Q", 0).OwningRow.Tag) && Convert.ToString(OHk("HK_Q", 0).Value) == "", ChuHk());
        GoHk("HK_Q", 0, "8000"); Kt("  go lai: vao phep tinh, het bao", ChuHk().Contains("Q 8.000") && !ChuHk().Contains("trang đã nạp lại"), ChuHk());
        doc.Name = "hk1.dwg"; PhienHutKhoi.DatVung("hk1.dwg", new List<VungHk> { VungHkMoi("KHO", 0, 20, 10) }, new double[] { 0, 0 }); PhienHutKhoi.LuuHe(); hk.MoLai(); Bom();
        Kt("HK mot he dang mo: hop chon he an", !heChon.Visible && heChon.Items.Count == 1, heChon.Items.Count.ToString());
        PhienHutKhoi.Vung.Clear(); PhienHutKhoi.Tho = null; PhienHutKhoi.HeVung = ""; hk.MoLai(); Bom(); bool hien = heChon.Visible && heChon.SelectedItem == null; heChon.SelectedIndex = 0; Bom();
        Kt("HK phien trong ma con mot he da luu: chon mo lai duoc", hien && PhienHutKhoi.Vung.Count == 1 && !heChon.Visible, "hien " + hien + ", " + PhienHutKhoi.Vung.Count + " vung"); doc.Name = "hk.dwg";

        // ----- 8. bảng Thay block -----
        foreach (string mau in new string[] { "sang", "toi" })
        {
            GiaoDien.DatChuDe(mau); Lenh.NenSang = mau == "sang";
            using (BangThayBlockHk b = new BangThayBlockHk())
            {
                b.Show(cs); Bom(); HashSet<string> loiB = new HashSet<string>(); Soi(b, loiB); Anh(b, "hk_6_thay_block_" + mau); List<Button> nut = new List<Button>(); int anh = 0;
                foreach (Control c in CayCon(b)) { if (c is Button) nut.Add((Button)c); PictureBox p = c as PictureBox; if (p != null && p.Image != null) anh++; }
                Kt("HK bang Thay block " + mau + ": 9 vai tro, 8 anh (mot block hong van mo duoc), chi vai da thay moi tra ve mau duoc", nut.Count == 18 && anh == 8 && nut[3].Enabled && !nut[1].Enabled && loiB.Count == 0, nut.Count + " nut, " + anh + " anh | " + string.Join(" | ", new List<string>(loiB).ToArray()));
                nut[mau == "sang" ? 2 : 3].PerformClick(); Bom(); Kt("  nut gui dung lenh", b.LenhChon == "PCCC_TT_HK_THAYBLOCK HK_CO " + (mau == "sang" ? "Chon" : "Mau"), b.LenhChon);
            }
        }
        typeof(TrangHutKhoi).GetMethod("GuiLenh", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(hk, new object[] { "PCCC_TT_HK_THAYBLOCK HK_CO Mau" }); bool cat = !cs.Visible; doc.Xong(false); Bom();
        Kt("HK lenh co tham so: xong thi cua so hien lai", cat && cs.Visible, gui[gui.Count - 1]); Lenh.TT_HkVungTd.Clear(); Lenh.NenSang = false;
        cs.Close(); Bom();
        PhienHutKhoi.Vung.Clear(); PhienHutKhoi.Tho = null; PhienHutKhoi.Ts = new List<ThamSo>(); PhienHutKhoi.BanVe = "";
    }

    /// Soi cả hai thẻ ở cỡ mặc định và cỡ nhỏ nhất, kiểu tối và kiểu sáng.
    static void SoiHai(Form cs, string ten)
    {
        foreach (string mau in new string[] { "sang", "toi" })
        {
            GiaoDien.DatChuDe(mau); hk.MoLai(); Bom();   // nạp lại: hàng tiêu đề nhóm của LuoiThamSo không tự đổi màu khi đổi kiểu lúc đang mở
            cs.Size = new Size(1280, 800); Bom(); SoiTrang(cs, hk, "hk_" + ten + "_" + mau);
            cs.Size = cs.MinimumSize; Bom(); SoiTrang(cs, hk, "hk_" + ten + "_" + mau + "_nho");
        }
        if (PhienHutKhoi.Tinh().Dong != null)                           // bảng cột áp, bảng đoạn ống
        {
            TabControl trong = (TabControl)typeof(LuoiKetQua).GetField("the", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Fh<LuoiKetQua>("luoiKq")); Fh<TabControl>("the").SelectedIndex = 1;
            DataGridView b = (DataGridView)trong.TabPages[1].Controls[0]; trong.SelectedIndex = 1; Bom(); b.FirstDisplayedScrollingColumnIndex = 15; Bom(); Kt("HK bang cot ap cuon toi cot cuoi: con thay ten dong", b.Columns[1].Displayed && b.Columns[20].Displayed, "");
            for (int i = 1; i <= 2; i++) { trong.SelectedIndex = i; Bom(); Anh(cs, "hk_bang" + i + "_nho"); cs.Size = new Size(1280, 800); Bom(); Anh(cs, "hk_bang" + i); cs.Size = cs.MinimumSize; }
        }
        cs.Size = new Size(1280, 800); Bom();
    }
}
