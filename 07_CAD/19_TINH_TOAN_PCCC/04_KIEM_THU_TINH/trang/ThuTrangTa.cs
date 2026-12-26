// Trang 14 · Tăng áp – bù khí thật (TrangTangAp) trong cửa sổ thật, ngoài AutoCAD; khung thử, desktop ẩn, canh hộp thoại ở ThuTrangTl.cs. Đặt THU_ANH = thư mục thì ghi ảnh từng thẻ.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using TKPCCC;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.TangAp;
using TKPCCC.TinhToan.HutKhoi;
namespace TKPCCC
{
    public partial class Lenh
    {
        public static string TT_TaTin = "";                             // bản thật: LenhTa.cs, lệnh PCCC_TT_TANGAP đặt
        // bản thật: dấu trong Document.UserData (cad/ của phép tính 14)
        public static bool TT_TaCungBanVe(Autodesk.AutoCAD.ApplicationServices.Document d)
        {
            if (LuuTenKhac) { PhienTangAp.BanVe = d.Name; return true; }
            return !PhienTangAp.KhacBanVe(d.Name);
        }
    }
}
public static partial class ThuTrangTl
{
    static TrangTangAp ta;
    static T Ft<T>(string ten) { return (T)typeof(TrangTangAp).GetField(ten, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(ta); }
    static DataGridView LuoiTsTa() { return (DataGridView)Ft<LuoiThamSo>("luoi").Controls[0]; }
    static string ChuTa() { return Ft<Label>("mucKl").Text + " || " + Ft<TextBox>("tomTat").Text; }
    static string BamTa(string nut) { NutAq(ta, nut).PerformClick(); Bom(); return Hop(); }
    static void TheTa(string ten) { foreach (string t in new string[] { "the", "thePhai" }) foreach (TabPage p in Ft<TabControl>(t).TabPages) if (p.Text == ten) Ft<TabControl>(t).SelectedTab = p; Bom(); }
    static void GoTa(string ma, string v)
    {
        TheTa("Số liệu"); DataGridViewRow r = HangTs(LuoiTsTa(), ma); if (r == null) { Kt("TA co o " + ma, false, "khong thay"); return; }
        if (r.Cells[2] is DataGridViewComboBoxCell) { r.DataGridView.CurrentCell = r.Cells[2]; r.Cells[2].Value = v; } else { Go(r.DataGridView, r.Index, 2, v); Roi(r.DataGridView, r.Index); }
        Bom();
    }
    static void GoCua(int dong, int cot, string v) { TheTa("Cửa"); DataGridView g = Ft<DataGridView>("g"); Go(g, dong, cot, v); Roi(g, dong); Bom(); }
    /// Như lệnh PCCC_TT_TANGAP: một buồng thang, một khoang đệm.
    static void QuetTa(string banVe, string rong, string dp)
    {
        HeTa a = PhienTangAp.TaoHe(LoaiHe.BuongThang, "THANG 1", "thang#1"), b = PhienTangAp.TaoHe(LoaiHe.KhoangDem, "ĐỆM TM 1", "dem#1");
        PhienTangAp.Dat(a, "TA_DP", dp, NguonSo.BanVe);
        a.Cua.Add(new CuaTa { Ten = "D1", Tang = "1-14", Rong = rong, Cao = "2,2", Mo = "Vào", SlMo = "2", Khoa = "c1" });
        a.Cua.Add(new CuaTa { Ten = "D2", Loai = CuaTa.NGOAI, Tang = "1", Rong = "1,6", Cao = "2,2", Canh = "2", Mo = "Ra", Khoa = "c2" });
        b.Cua.Add(new CuaTa { Ten = "D3", Tang = "1-14", Rong = "0,9", Cao = "2,2", Mo = "Vào", Khoa = "c3" });
        b.Cua.Add(new CuaTa { Ten = "TM", Loai = CuaTa.THANG_MAY, Tang = "1-14", Rong = "1,1", Cao = "2,1", Khoa = "c4" });
        PhienTangAp.DatQuet(banVe, new List<HeTa> { a, b });
    }

    static partial void ChayTa()
    {
        var doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument; List<string> gui = Autodesk.AutoCAD.ApplicationServices.Document.Gui; string h; int n;
        doc.Name = "ta.dwg"; Lenh.LuuTenKhac = false; PhienTangAp.He.Clear(); PhienTangAp.LuuY.Clear(); PhienTangAp.BanVe = ""; PhienHutKhoi.Vung.Clear(); PhienHutKhoi.BanVe = "";
        CuaSoTinhToan.Mo("14"); Bom();
        Form cs = (Form)typeof(CuaSoTinhToan).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        ta = (TrangTangAp)((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cs))["14"];
        DataGridView g = Ft<DataGridView>("g"), gHe = Ft<DataGridView>("gHe"); ContextMenuStrip menu = Ft<ContextMenuStrip>("menuThem"); TabControl the = Ft<TabControl>("the");

        // ----- 1. chưa có hệ nào -----
        Kt("TA chua co he: noi bam nut nao", ChuTa().StartsWith("Chưa có hệ nào") && ChuTa().Contains("Thêm hệ"), ChuTa());
        n = gui.Count; foreach (string s in new string[] { "Vẽ kết quả", "Thuyết minh", "Lấy từ hút khói" }) { h = BamTa(s); Kt("  " + s + " bi chan, co loi nhan", h.Contains("Chưa có hệ nào") && gui.Count == n && cs.Visible, h); }

        // ----- 2. thêm tay buồng thang, gõ cửa: đáp số bảng tính mẫu I.4 = 2·1,3·0,9·2,2 + 12·1,5·0,022·0,83·√30 = 6,948 m³/s -----
        menu.Items[0].PerformClick(); Bom(); HeTa he = PhienTangAp.He[0];
        Kt("TA them buong thang: mot dong he, mo the Cua, chua tinh duoc", gHe.Rows.Count == 1 && the.SelectedTab.Text == "Cửa" && ChuTa().Contains("CHƯA TÍNH ĐƯỢC") && ChuTa().Contains("Chưa có cửa"), ChuTa());
        g.CurrentCell = g.Rows[0].Cells[3]; Bom(); g.CurrentCell = g.Rows[0].Cells[5]; Bom(); Kt("  luot qua dong moi: khong sinh cua", he.Cua.Count == 0 && g.Rows.Count == 1, he.Cua.Count + " cua");
        GoCua(0, 0, "Cửa thang"); g.CurrentCell = g.Rows[0].Cells[2]; Bom();   // GoCua rời về cột 0, ở đây chính là cột 0
        Kt("  go ten: mot cua, loai Cua vao, 1 canh; o Rong, Cao mau cam", he.Cua.Count == 1 && he.Cua[0].Loai == CuaTa.VAO && he.Cua[0].Canh == "1" && Cam(g.Rows[0].Cells[3]) && Cam(g.Rows[0].Cells[4]) && !Cam(g.Rows[0].Cells[5]), he.Cua.Count + O(g, 0, 3));
        GoCua(0, 2, "1-14"); GoCua(0, 4, "2,2");
        foreach (string s in new string[] { "chín", "90", "0,9 x 2" }) { GoCua(0, 3, s); Kt("  go Rong '" + s + "': do, giu chu, co ly do, khong ra so", O(g, 0, 3) == "'" + s + "' DO" && g.Rows[0].Cells[3].ToolTipText.Contains("rộng") && ChuTa().Contains("CHƯA TÍNH ĐƯỢC") && !ChuTa().Contains("Cách A"), O(g, 0, 3) + ChuTa()); }
        GoCua(0, 3, "0,9"); Kt("  go lai 0,9: het do, ra so", O(g, 0, 3) == "'0,9' khong mau" && ChuTa().Contains("Cách A"), O(g, 0, 3) + ChuTa());
        string dongB = Array.Find(ChuTa().Split('\n'), delegate(string s) { return s.Contains(ThamSoTa.CACH[1]); }) ?? ""; Kt("  he moi: mac dinh cach B", dongB.Contains("◄ đang chọn"), ChuTa());
        GoCua(0, 9, "3"); Kt("  cach B go So cua mo: trang noi cot do khong dung", ChuTa().Contains("chỉ dùng cho cách A"), ChuTa()); GoCua(0, 9, ""); Kt("  xoa thi het cau do", !ChuTa().Contains("chỉ dùng cho cách A"), ChuTa()); GoTa("TA_CACH", ThamSoTa.CACH[0]);
        g.CurrentCell = g.Rows[0].Cells[7]; g.CurrentCell.Value = "Vào"; Bom(); GoCua(0, 9, "2"); GoTa("TA_KHE_VAO", "0,02");
        Kt("  dap so bang mau I.4: 6,948 m3/s", he.Cua[0].Mo == "Vào" && ChuTa().Contains("= 6,948 m³/s  ◄ đang chọn") && ChuTa().Contains("Cách B"), ChuTa());
        TheTa("Cửa"); KtLan("TA lan chuot cot Loai cua", g, 1, false); KtLan("TA lan chuot cot Mo", g, 7, false);
        KqPhienTa cu = Ft<KqPhienTa>("kq"); TheTa("Cửa"); for (int c = 0; c < 11; c++) { g.CurrentCell = g.Rows[0].Cells[c]; Bom(); }
        Kt("  luot qua ca dong: khong tinh lai, khong doi so", Ft<KqPhienTa>("kq") == cu, "tinh lai");
        GoCua(0, 9, "2 cửa"); GoCua(0, 9, "20"); Kt("  mo 20 cua trong 14: do o So cua mo", Do(g.Rows[0].Cells[9]) && !Do(g.Rows[0].Cells[8]), O(g, 0, 9)); GoCua(0, 9, "2");
        Control la = cs; while (la is ContainerControl && ((ContainerControl)la).ActiveControl != null) la = ((ContainerControl)la).ActiveControl; bool trongLuoi = false; for (Control c = la; c != null; c = c.Parent) if (c == g) trongLuoi = true;
        Kt("  tinh lai xong: con tro van o luoi cua", trongLuoi, la.GetType().Name);

        // ----- 3. ô tham số: sai thì đỏ, đổi cách tính, gõ đè lưu lượng -----
        GoTa("TA_DP", "ba mươi"); Kt("TA ap du go chu: o do, khong ra so", Do(HangTs(LuoiTsTa(), "TA_DP").Cells[2]) && ChuTa().Contains("CHƯA TÍNH ĐƯỢC") && Convert.ToString(gHe.Rows[0].Cells[4].Value) == "CHƯA TÍNH ĐƯỢC", ChuTa());
        GoTa("TA_DP", "30"); GoTa("TA_CACH", ThamSoTa.CACH[1]); Kt("  chon cach B: danh dau cach B", ChuTa().Contains(ThamSoTa.CACH[1] + " = ") && !ChuTa().Contains("6,948 m³/s  ◄"), ChuTa()); GoTa("TA_CACH", ThamSoTa.CACH[0]);
        GoTa("TA_Q", "20000"); Kt("  go de Q 20.000: thieu so voi tinh ⇒ KHONG DAT o dau trang va o danh sach", ChuTa().Contains("Q 20.000 m³/h") && ChuTa().Contains("KHÔNG ĐẠT") && Convert.ToString(gHe.Rows[0].Cells[4].Value) == "KHÔNG ĐẠT", ChuTa()); GoTa("TA_Q", "");

        // ----- 4. sơ đồ chỉ dựng khi mở thẻ; phóng, dời -----
        object soDo = Ft<object>("soDo"); FieldInfo fAnh = soDo.GetType().GetField("anh", BindingFlags.Instance | BindingFlags.NonPublic), fTl = soDo.GetType().GetField("tl", BindingFlags.Instance | BindingFlags.NonPublic);
        Kt("TA so do chua mo the: chua dung anh", fAnh.GetValue(soDo) == null, "da dung"); TheTa("Sơ đồ nguyên lý"); Kt("  mo the: co anh", fAnh.GetValue(soDo) != null, "khong co anh"); object anh1 = fAnh.GetValue(soDo);
        soDo.GetType().GetMethod("OnMouseWheel", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(soDo, new object[] { new MouseEventArgs(MouseButtons.None, 0, 100, 100, 240) }); float tl = (float)fTl.GetValue(soDo);
        GoTa("TA_HT", "4"); Kt("  sua so luc the dang mo: anh moi, giu muc phong", fAnh.GetValue(soDo) != anh1 && tl > 0 && (float)fTl.GetValue(soDo) == tl, "tl " + tl);
        soDo.GetType().GetMethod("OnMouseDoubleClick", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(soDo, new object[] { new MouseEventArgs(MouseButtons.Left, 2, 100, 100, 0) }); TheTa("Kết quả");

        // ----- 5. quét: cất cửa sổ, nạp hai hệ; hệ thêm tay còn; số sửa tay sống qua lần quét sau -----
        h = BamTa("Quét bản vẽ"); Kt("TA Quet: gui dung lenh, cat cua so", gui[gui.Count - 1] == "PCCC_TT_TANGAP" && !cs.Visible && h == "khong hop thoai", gui[gui.Count - 1] + h);
        QuetTa("ta.dwg", "0,9", "30"); doc.Xong(false); Bom(); Kt("  xong: hien lai, hai he quet + he go tay, van chon he cu", cs.Visible && gHe.Rows.Count == 3 && Ft<HeTa>("he") == he && gHe.CurrentCell.RowIndex == 2, gHe.Rows.Count + " he");
        gHe.CurrentCell = gHe.Rows[0].Cells[1]; Bom(); Kt("  chon THANG 1: nap hai cua", g.Rows.Count == 3 && Convert.ToString(g.Rows[1].Cells[0].Value) == "D2" && ChuTa().StartsWith("THANG 1"), ChuTa());
        GoCua(0, 3, "1,0"); GoTa("TA_DP", "40"); BamTa("Quét bản vẽ"); QuetTa("ta.dwg", "0,95", "35"); doc.Xong(false); Bom();
        Kt("  quet lai: Rong 1,0 va ap du 40 go tay con, co bao", Convert.ToString(g.Rows[0].Cells[3].Value) == "1,0" && Convert.ToString(HangTs(LuoiTsTa(), "TA_DP").Cells[2].Value) == "40" && ChuTa().StartsWith("THANG 1") && ChuTa().Contains("Lưu ý: THANG 1: giữ") && ChuTa().Contains("bản vẽ cho 35"), O(g, 0, 3) + ChuTa());
        BamTa("Quét bản vẽ"); doc.Xong(true); Bom(); Kt("  Esc: hien lai, so con", cs.Visible && Convert.ToString(g.Rows[0].Cells[3].Value) == "1,0", O(g, 0, 3));
        BamTa("Quét bản vẽ"); Lenh.TT_TaTin = "Lần quét vừa rồi không thấy buồng thang nào."; doc.Xong(false); Bom(); Kt("TA quet khong thay buong nao: cau dau tien cua o tom tat, truoc cac cau luu y", Ft<TextBox>("tomTat").Text.StartsWith("• Lần quét vừa rồi không thấy buồng thang nào.") && ChuTa().Contains("Lưu ý: "), ChuTa());
        GoCua(0, 3, "sai"); Kt("  so lieu sai: ly do dung truoc cac cau luu y", Ft<TextBox>("tomTat").Text.IndexOf("rộng") >= 0 && Ft<TextBox>("tomTat").Text.IndexOf("rộng") < Ft<TextBox>("tomTat").Text.IndexOf("Lưu ý: "), ChuTa()); GoCua(0, 3, "1,0");

        // ----- 6. đổi tên, trùng tên -----
        Go(gHe, 0, 0, "TA-04"); gHe.CurrentCell = gHe.Rows[0].Cells[1]; Bom(); Kt("TA doi ten o danh sach: o Ten he doi theo", PhienTangAp.He[0].Ten() == "TA-04" && Convert.ToString(HangTs(LuoiTsTa(), "TA_TEN").Cells[2].Value) == "TA-04", PhienTangAp.He[0].Ten());
        GoTa("TA_TEN", "ĐỆM TM 1"); Kt("  trung ten: noi ro, van con ket qua cua he", Convert.ToString(gHe.Rows[0].Cells[0].Value) == "ĐỆM TM 1" && ChuTa().Contains("Hai hệ cùng tên") && ChuTa().Contains("Cách A"), ChuTa());
        n = gui.Count; h = BamTa("Vẽ kết quả"); Kt("  Ve bi chan", h.Contains("Hai hệ cùng tên") && gui.Count == n && cs.Visible, h); GoTa("TA_TEN", "THANG 1");
        h = BamTa("Vẽ kết quả"); Kt("  het trung: gui lenh ve", gui[gui.Count - 1] == "PCCC_TT_TANGAP_VE" && !cs.Visible, h); doc.Xong(false); Bom();

        // ----- 7. bù khí: không có bảng cửa, tự lấy lưu lượng từ phép tính 13 -----
        menu.Items[3].PerformClick(); Bom(); HeTa bu = Ft<HeTa>("he");
        Kt("TA them bu khi: an the Cua, noi vi sao chua co luu luong", bu.Loai == LoaiHe.BuKhi && the.TabPages[0].Text == "Số liệu" && ChuTa().Contains("phép tính 13 chưa có vùng") && Cam(HangTs(LuoiTsTa(), "TA_LH").Cells[2]), ChuTa());
        h = BamTa("Lấy từ hút khói"); Kt("  bam Lay tu hut khoi khi 13 trong: noi ly do", h.Contains("phép tính 13 chưa có vùng"), h); h = BamTa("Xoá cửa"); Kt("  Xoa cua o he bu khi: khong lam gi, co nhac", h.Contains("Chọn một dòng"), h);
        PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh(); PhienHutKhoi.DatVung("ta.dwg", new List<VungHk> { VungHkMoi("KHO", 0, 20, 10) }, new double[] { 0, 0 });
        h = BamTa("Lấy từ hút khói"); string lh = Hk.Chu(bu.Ts, "TA_LH"); Kt("  co hut khoi: o Luu luong co so, ra Q", h == "khong hop thoai" && lh.Length > 0 && Convert.ToString(HangTs(LuoiTsTa(), "TA_LH").Cells[2].Value) == lh && ChuTa().Contains("Không khí bù"), h + ChuTa());
        GoTa("TA_LH", "20000"); BamTa("Lấy từ hút khói"); Kt("  so go tay 20.000 duoc giu, co noi", Hk.Chu(bu.Ts, "TA_LH") == "20000" && ChuTa().Contains("Giữ lưu lượng khói hút đã gõ"), ChuTa());
        GoTa("TA_BUKIEU", ThamSoTa.BU[1]); Kt("  bu tu nhien: noi dien tich lo, khong co quat", ChuTa().Contains("Lỗ bù cần ≥") && !ChuTa().Contains("Quạt: Q"), ChuTa()); GoTa("TA_BUKIEU", ThamSoTa.BU[0]);

        // ----- 8. nhìn: hai cỡ, hai kiểu màu -----
        foreach (string mau in new string[] { "sang", "toi" })
        {
            GiaoDien.DatChuDe(mau); ta.MoLai(); Kt("TA doi kieu mau luc dang o he bu khi: luoi cua an cung doi", g.DefaultCellStyle.BackColor.ToArgb() == GiaoDien.The.ToArgb(), g.DefaultCellStyle.BackColor.ToString());
            foreach (bool nho in new bool[] { false, true })
            {
                cs.Size = nho ? cs.MinimumSize : new Size(1280, 800); Bom();
                foreach (int he1 in new int[] { 0, 3 })
                {
                    gHe.CurrentCell = gHe.Rows[he1].Cells[1]; Bom(); HashSet<string> loi = new HashSet<string>(); int stt = 0;
                    foreach (string t in new string[] { "Cửa", "Số liệu", "Kết quả", "Sơ đồ nguyên lý" }) { if (he1 == 3 && stt == 0) { stt++; continue; } TheTa(t); Soi(cs, loi); Anh(cs, "ta_" + (he1 == 0 ? "thang" : "bu") + "_" + mau + (nho ? "_nho_" : "_") + stt++); }
                    Kt("Nhin TA he " + he1 + " " + mau + (nho ? " nho" : ""), loi.Count == 0, string.Join(" | ", new List<string>(loi).ToArray()));
                }
                Kt("  " + (nho ? "cua so hep: bon the mot hang" : "cua so rong: ket qua ben phai"), Ft<SplitContainer>("chia").Panel2Collapsed == nho && the.TabPages.Count == (nho ? 3 : 1), the.TabPages.Count.ToString());
            }
        }
        cs.Size = new Size(1280, 800); Bom(); Kt("TA khong lo ma o", !System.Text.RegularExpressions.Regex.IsMatch(ChuTa(), @"\bTA_[A-Z]"), ChuTa());

        // ----- 9. xoá cửa, xoá hệ -----
        gHe.CurrentCell = gHe.Rows[0].Cells[1]; Bom(); GoCua(0, 3, "sai"); if (Environment.GetEnvironmentVariable("THU_ANH") != null) Anh(cs, "ta_o_do"); BamTa("Xoá cửa"); Kt("TA xoa cua: con D2, luoi va phien khop", PhienTangAp.He[0].Cua.Count == 1 && PhienTangAp.He[0].Cua[0].Ten == "D2" && g.Rows.Count == 2, PhienTangAp.He[0].Cua.Count + " cua");
        h = BamTa("Xoá hệ"); Kt("  xoa he co so lieu: hoi, bam Huy thi con", h.Contains("Xoá hệ THANG 1") && PhienTangAp.He.Count == 4, h);
        menu.Items[1].PerformClick(); Bom(); h = BamTa("Xoá hệ"); Kt("  xoa he vua them: khong hoi", h == "khong hop thoai" && PhienTangAp.He.Count == 4 && gHe.Rows.Count == 4, h + PhienTangAp.He.Count);

        // ----- 10. bản vẽ khác; không có bản vẽ -----
        doc.Name = "khac.dwg"; ta.MoLai(); Bom(); n = gui.Count; h = BamTa("Vẽ kết quả"); Kt("TA ban ve khac: bao, chan ve", ChuTa().Contains("SỐ LIỆU CỦA BẢN VẼ KHÁC (ta.dwg)") && h.Contains("bản vẽ khác") && gui.Count == n, ChuTa() + h); doc.Name = "ta.dwg";
        var dsDoc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager; dsDoc.MdiActiveDocument = null; h = BamTa("Quét bản vẽ"); dsDoc.MdiActiveDocument = doc; Kt("  khong co ban ve: bao, cua so con", h.Contains("Chưa mở bản vẽ") && cs.Visible, h);
        // ----- 11. phép tính 13 đổi sau khi đã lấy số (14C-8) -----
        PhienTangAp.He.Clear(); PhienTangAp.LuuY.Clear(); PhienTangAp.BanVe = ""; PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh(); PhienHutKhoi.DatVung("ta.dwg", new List<VungHk> { VungHkMoi("KHO", 0, 20, 10) }, new double[] { 0, 0 });
        HeTa he8 = PhienTangAp.ThemHe(LoaiHe.BuKhi); PhienTangAp.LayTuHutKhoi(he8); ta.MoLai(); Bom(); TheTa("Số liệu"); string lh1 = Hk.Chu(he8.Ts, "TA_LH");
        PhienHutKhoi.DatVung("ta.dwg", new List<VungHk> { VungHkMoi("KHO", 0, 40, 10) }, new double[] { 0, 0 }); ta.MoLai(); Bom(); string lh2 = Hk.Chu(he8.Ts, "TA_LH");
        Kt("TA phep tinh 13 doi, mo lai trang: o Luu luong khoi hut theo so moi", lh1 != lh2 && Convert.ToString(HangTs(LuoiTsTa(), "TA_LH").Cells[2].Value) == lh2, lh1 + " / " + lh2 + " / " + HangTs(LuoiTsTa(), "TA_LH").Cells[2].Value);
        Kt("  cau luu y theo so moi (14D-7)", ChuTa().Contains("lưu lượng khói hút " + lh2 + " m³/h lấy từ phép tính 13") && !ChuTa().Contains("khói hút " + lh1 + " m³/h"), ChuTa());
        DataGridView l8 = LuoiTsTa(); cs.Activate(); l8.Focus(); Bom();
        foreach (string ma in new string[] { "TA_LH", "TA_TK", "TA_YK", "TA_TKK" }) { l8.CurrentCell = HangTs(l8, ma).Cells[2]; if (!l8.IsCurrentCellInEditMode) l8.BeginEdit(false); Bom(); }
        Kt("  bam luot qua o, khong go gi: so va nguon con nguyen", Hk.Chu(he8.Ts, "TA_LH") == lh2 && Hk.Tim(he8.Ts, "TA_LH").Nguon == NguonSo.Tinh && Hk.Tim(he8.Ts, "TA_TK").Nguon == NguonSo.Tinh, Hk.Chu(he8.Ts, "TA_LH") + " " + Hk.Tim(he8.Ts, "TA_LH").Nguon);
        // ----- 12. khoang đệm: tầng 1 rò đủ, tầng 2-3 cần van (14D-8); mặt bằng đọc tên chưa hết (14D-5) -----
        PhienTangAp.He.Clear(); HeTa he12 = PhienTangAp.ThemHe(LoaiHe.KhoangDem); he12.Cua.Add(new CuaTa { Ten = "D1", Tang = "1-3", Rong = "0,9", Cao = "2,2", Mo = "Vào", Sot = "\"MẶT BẰNG TẦNG 1-3 VÀ TẦNG X\": máy đọc được tầng 1-3" });
        he12.Cua.Add(new CuaTa { Ten = "D2", Loai = CuaTa.PHU, Tang = "1", Rong = "1,8", Cao = "2,2", Mo = "Ra", Sl = "100" }); ta.MoLai(); Bom();
        Kt("TA van tung tang: tach tang khong can, mot don vi", ChuTa().Contains(" m² ở tầng 2-3; tầng 1 không cần") && !ChuTa().Contains("cần không cần") && !ChuTa().Contains("không cần m²"), ChuTa());
        he12.Cua[0].Quet = he12.Cua[0].O(); ta.MoLai(); Bom(); bool co12 = ChuTa().Contains("CẢNH BÁO · Số tầng") && ChuTa().Contains("TẦNG X"); GoCua(0, 2, "tầng 1-3");
        Kt("TA ten mat bang doc sot: canh bao; go lai o Tang thi het", co12 && !ChuTa().Contains("TẦNG X"), co12 + ChuTa());
        cs.Close(); Bom(); PhienTangAp.He.Clear(); PhienTangAp.LuuY.Clear(); PhienTangAp.BanVe = ""; PhienHutKhoi.Vung.Clear(); PhienHutKhoi.Ts = new List<ThamSo>(); PhienHutKhoi.BanVe = "";
    }
}
