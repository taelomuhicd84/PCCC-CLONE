// Trang 19 · Sụt áp, đóng cắt điện thật (TrangDien) trong cửa sổ Tính toán, ngoài AutoCAD; khung thử, desktop ẩn, canh hộp thoại ở ThuTrangTl.cs.
// Số mong đợi: bảng mẫu EL-01 (mục 2 của KE_HOACH_SUT_AP_DONG_CAT.md) với DN_CACH = B2, DN_NHOM = THANG.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using TKPCCC;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.Dien;
public static partial class ThuTrangTl
{
    static TrangDien dn;
    static Form cuaSoDn;
    static T Fd<T>(string ten) { return (T)typeof(TrangDien).GetField(ten, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(dn); }
    static DataGridView LuoiDn { get { return Fd<DataGridView>("g"); } }
    static string TtDn { get { return Fd<TextBox>("tomTat").Text; } }
    static LoDien LoDn(string den) { return PhienDien.Lo.Find(delegate(LoDien l) { return l["DEN"] == den; }); }
    static DataGridViewCell ODn(string den, string cot) { return LuoiDn.Rows[PhienDien.Lo.IndexOf(LoDn(den))].Cells[cot]; }
    static string Hien(DataGridViewCell o) { return Convert.ToString(o.FormattedValue); }
    static void GoDn(string den, string cot, string v) { DataGridViewCell o = ODn(den, cot); Go(LuoiDn, o.RowIndex, o.ColumnIndex, v); LuoiDn.CurrentCell = LuoiDn.Rows[o.RowIndex].Cells["KQ_KL"]; Bom(); }
    static string BamDn(string nut) { NutAq(dn, nut).PerformClick(); Bom(); return Hop(); }
    static string LenhCuoi() { List<string> g = Autodesk.AutoCAD.ApplicationServices.Document.Gui; return g[g.Count - 1]; }
    /// Bấm vào ô hộp chọn (danh sách chưa xổ) rồi lăn chuột xuống ba nấc (luồng MTA mở ô ra chưa chọn dòng nào, hai nấc lại rơi đúng B2).
    static void LanO(DataGridView g, DataGridViewCell o) { g.CurrentCell = o; g.BeginEdit(false); Bom(); for (int i = 0; i < 3; i++) SendMessage(g.EditingControl.Handle, 0x020A, (IntPtr)(-120 << 16), IntPtr.Zero); Bom(); }

    static void MoDn()
    {
        CuaSoTinhToan.Mo("19"); Bom();
        cuaSoDn = (Form)typeof(CuaSoTinhToan).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        dn = (TrangDien)((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cuaSoDn))["19"];
    }

    /// Như lệnh PCCC_TT_DIEN: chín lộ của bảng mẫu, sơ đồ không có chiều dài, công suất lộ vào tủ để trống.
    static void QuetDn(string banVe)
    {
        KqDocSoDo q = new KqDocSoDo();
        foreach (string s in new string[] { "Tủ điện tổng;TĐ-UT;", "TĐ-UT;TTBC;0,093", "TĐ-UT;TTDKXF 1;0,062", "TĐ-UT;TTDKXF 2;0,066", "TĐ-UT;TTDKXF 3;0,063", "TĐ-UT;TTDKXF 4;0,062", "TĐ-UT;TGDKV;0,11", "TĐ-UT;EX;0,051", "TĐ-KUT;EM;0,24" })
        { string[] o = s.Split(';'); LoDien l = new LoDien(); l["TU"] = o[0]; l["DEN"] = o[1]; l["P"] = o[2]; q.Lo.Add(l); }
        q.LuuY.Add("TĐ-BCH: có tên, không có công suất, bỏ qua.");
        PhienDien.DatQuet(banVe, q); dn.MoLai(); Bom();
    }
    static void DatDn(string ma, string v) { ThamSo t = PhienDien.Tim(PhienDien.DamBaoThamSo(), ma); t.GiaTri = v; t.Nguon = NguonSo.Nhap; }
    static void DuDaiDn() { foreach (LoDien l in PhienDien.Lo) PhienDien.DatChieuDai(l["DEN"], l["DEN"] == "TĐ-UT" ? 200 : l["DEN"].StartsWith("E") ? 250 : 50, false); dn.MoLai(); Bom(); }

    static void ChayDn()
    {
        Lenh.LuuTenKhac = false;
        Autodesk.AutoCAD.ApplicationServices.Document doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument; doc.Name = "dn.dwg";
        Form acad = new Form(); acad.Text = "AutoCAD"; acad.Show();
        MoDn(); string h; int n;

        // ----- 1. chưa có lộ nào; vừa quét: thiếu L -----
        n = GiaoDienLenh(); h = BamDn("Vẽ bảng"); Kt("DN chua co lo: noi cach lam, khong gui lenh", h.Contains("Chưa có lộ nào") && h.Contains("ô Từ") && GiaoDienLenh() == n, h);
        DatDn("DN_CACH", "B2"); DatDn("DN_NHOM", "THANG"); BamDn("Quét sơ đồ"); Kt("DN Quet so do: gui lenh", LenhCuoi() == "PCCC_TT_DIEN", LenhCuoi());
        QuetDn("dn.dwg"); doc.Xong(false); Bom();
        Kt("DN vua quet: 9 dong, o L cam co ly do, Tu va Den dung yen", LuoiDn.Rows.Count == 9 && Cam(ODn("TTBC", "L")) && ODn("TTBC", "L").ToolTipText.StartsWith("Thiếu L (m)") && LuoiDn.Columns["TU"].Frozen && LuoiDn.Columns["DEN"].Frozen && !LuoiDn.Columns["TEN"].Frozen, LuoiDn.Rows.Count + ODn("TTBC", "L").ToolTipText);
        LuoiDn.Focus(); LuoiDn.CurrentCell = LuoiDn.Rows[0].Cells["TU"]; Bom(); dn.MoLai(); Bom(); Kt("  o Tu dong dau dang mo khi nap lai: van hien chu", !LuoiDn.IsCurrentCellInEditMode || LuoiDn.EditingControl.Text == "Tủ điện tổng", LuoiDn.EditingControl == null ? "" : "'" + LuoiDn.EditingControl.Text + "'");
        Kt("  ket luan THIEU SO, tom tat ke ten lo va luu y cua lan quet", Hien(ODn("TTBC", "KQ_KL")) == "THIẾU SỐ" && TtDn.Contains("Lộ TTBC: thiếu L.") && TtDn.Contains("Lưu ý: TĐ-BCH"), TtDn);
        foreach (string s in new string[] { "Vẽ bảng", "Thuyết minh" }) { n = GiaoDienLenh(); h = BamDn(s); Kt("  " + s + " bi chan, noi thieu o nao cua lo nao", h.Contains("Lộ TTBC: thiếu L.") && h.Contains("Lộ EX: thiếu L.") && GiaoDienLenh() == n, h); }

        PhienDien.DatChieuDai("TTBC", 50, false); dn.MoLai(); Bom(); Kt("  TTBC du L ma TĐ-UT thieu L: khong ghi DAT, noi vi sao", Hien(ODn("TTBC", "KQ_KL")) == "THIẾU SỐ" && ODn("TTBC", "KQ_KL").ToolTipText.Contains("lộ cấp phía trên"), Hien(ODn("TTBC", "KQ_KL")) + ODn("TTBC", "KQ_KL").ToolTipText);

        // ----- 2. trị máy chọn: hiện chữ xanh nghiêng, không vào dữ liệu -----
        DataGridViewCell at = ODn("TĐ-UT", "AT");
        Kt("DN o trong hien tri may chon AT 16, P 0,507, TB MCB; du lieu van trong", Hien(at) == "16" && Hien(ODn("TĐ-UT", "P")) == "0,507" && Hien(ODn("TĐ-UT", "TB")) == "MCB" && O(LuoiDn, at.RowIndex, at.ColumnIndex) == "'' khong mau" && LoDn("TĐ-UT")["AT"] == "" && LoDn("TĐ-UT").Tay.Count == 0, Hien(at) + " " + Hien(ODn("TĐ-UT", "P")) + " " + LoDn("TĐ-UT")["AT"]);
        DataGridViewCellFormattingEventArgs fe = new DataGridViewCellFormattingEventArgs(at.ColumnIndex, at.RowIndex, "", typeof(string), new DataGridViewCellStyle(at.InheritedStyle));
        MethodInfo ve = typeof(TrangDien).GetMethod("HienMayChon", BindingFlags.Instance | BindingFlags.NonPublic); ve.Invoke(dn, new object[] { null, fe });
        Kt("  chu xanh nghieng, doc duoc tren nen", fe.CellStyle.Font.Italic && fe.CellStyle.ForeColor.B > 180 && TuongPhan(fe.CellStyle.ForeColor, fe.CellStyle.BackColor) >= 3, fe.CellStyle.ForeColor + " " + fe.CellStyle.BackColor);
        DataGridViewCell p = ODn("TTBC", "P"); fe = new DataGridViewCellFormattingEventArgs(p.ColumnIndex, p.RowIndex, "0,093", typeof(string), new DataGridViewCellStyle(p.InheritedStyle)); ve.Invoke(dn, new object[] { null, fe });
        Kt("  o co so: chu thuong", !fe.CellStyle.Font.Italic && !fe.FormattingApplied, fe.CellStyle.Font.ToString());

        // ----- 3. gõ đủ L: đúng số của bảng mẫu; bấm lướt qua ô không thành sửa tay -----
        LuoiDn.Focus(); foreach (LoDien l in new List<LoDien>(PhienDien.Lo)) GoDn(l["DEN"], "L", l["DEN"] == "TĐ-UT" ? "200" : l["DEN"].StartsWith("E") ? "250" : "50");
        Kt("DN go du L: TTBC Idm 0,53, cong don 2,69; EX 3,32", Hien(ODn("TTBC", "KQ_IDM")) == "0,53" && Hien(ODn("TTBC", "KQ_CD")) == "2,69" && Hien(ODn("EX", "KQ_CD")) == "3,32" && !Cam(ODn("TTBC", "L")) && Hien(ODn("TTBC", "S")) == "2,5", Hien(ODn("TTBC", "KQ_IDM")) + " " + Hien(ODn("TTBC", "KQ_CD")) + " " + Hien(ODn("EX", "KQ_CD")) + TtDn);
        Kt("  Icp·K 21,29 A, Ik chua biet, EM chua noi nguon: canh bao co ly do", Hien(ODn("TTBC", "KQ_ICPK")) == "21,29" && Hien(ODn("TTBC", "KQ_IK")) == "—" && Hien(ODn("EM", "KQ_KL")) == "CẢNH BÁO" && ODn("EM", "KQ_KL").ToolTipText.Contains("chưa kể đoạn phía trên"), Hien(ODn("TTBC", "KQ_ICPK")) + ODn("EM", "KQ_KL").ToolTipText);
        int tay = LoDn("TTBC").Tay.Count; foreach (string c in new string[] { "TU", "TB", "AT", "CAP", "S", "L", "KQ_CD" }) { LuoiDn.CurrentCell = ODn("TTBC", c); Bom(); }
        Kt("  luot qua o trong, o hop chon: khong ghi gi", LoDn("TTBC").Tay.Count == tay && LoDn("TTBC")["AT"] == "" && LoDn("TTBC")["TB"] == "", string.Join(",", new List<string>(LoDn("TTBC").Tay).ToArray()));
        Kt("  chua biet may bien ap: o Ket luan CANH BAO, noi chua kiem kha nang cat", Hien(ODn("TTBC", "KQ_KL")) == "CẢNH BÁO" && ODn("TTBC", "KQ_KL").ToolTipText.Contains("chưa kiểm khả năng cắt"), Hien(ODn("TTBC", "KQ_KL")) + ODn("TTBC", "KQ_KL").ToolTipText);
        LuoiDn.CurrentCell = ODn("TTBC", "AT"); LuoiDn.BeginEdit(false); Bom(); Kt("  o trong dang go: trong o khong co san so may chon", LuoiDn.EditingControl != null && LuoiDn.EditingControl.Text == "", LuoiDn.EditingControl == null ? "khong mo" : LuoiDn.EditingControl.Text);

        // ----- 4. gõ ô, ô không đạt, xoá trắng, hộp chọn -----
        GoDn("TTBC", "AT", "32"); Kt("DN go AT 32: day may chon tang len 6 mm2 (51·0,7098 = 36,2 A)", LoDn("TTBC")["AT"] == "32" && Hien(ODn("TTBC", "S")) == "6", Hien(ODn("TTBC", "S")));
        GoDn("TTBC", "S", "1,5"); Kt("  go S 1,5: KHONG DAT, o Den va Ket luan do, noi vi sao", Hien(ODn("TTBC", "KQ_KL")) == "KHÔNG ĐẠT" && Do(ODn("TTBC", "KQ_KL")) && Do(ODn("TTBC", "DEN")) && ODn("TTBC", "DEN").ToolTipText.Contains("AT lớn hơn dòng cho phép của cáp") && TtDn.StartsWith("KHÔNG ĐẠT"), Hien(ODn("TTBC", "KQ_KL")) + ODn("TTBC", "DEN").ToolTipText + TtDn);
        GoDn("TTBC", "S", ""); GoDn("TTBC", "AT", ""); Kt("  xoa trang: ve may chon 10 va 2,5, het do", LoDn("TTBC")["AT"] == "" && Hien(ODn("TTBC", "AT")) == "10" && Hien(ODn("TTBC", "S")) == "2,5" && !Do(ODn("TTBC", "DEN")), Hien(ODn("TTBC", "AT")) + " " + Hien(ODn("TTBC", "S")));
        DataGridViewCell tb = ODn("TTBC", "TB"); LuoiDn.CurrentCell = tb; LuoiDn.BeginEdit(false); ((ComboBox)LuoiDn.EditingControl).SelectedItem = "MCCB"; Bom();
        Kt("DN hop chon MCCB: vao du lieu ngay, chua can roi o", LoDn("TTBC")["TB"] == "MCCB" && LoDn("TTBC").Tay.Contains("TB"), LoDn("TTBC")["TB"]);
        ((ComboBox)LuoiDn.EditingControl).SelectedItem = ""; LuoiDn.CurrentCell = ODn("TTBC", "KQ_KL"); Bom(); Kt("  chon dong trong: ve may chon MCB", LoDn("TTBC")["TB"] == "" && Hien(tb) == "MCB", LoDn("TTBC")["TB"] + Hien(tb));
        LanO(LuoiDn, ODn("EM", "PHA")); Kt("DN lan chuot tren hop chon dang mo cua luoi lo: khong doi tri", LoDn("EM")["PHA"] == "" && !LoDn("EM").Tay.Contains("PHA"), "'" + LoDn("EM")["PHA"] + "'"); LuoiDn.CurrentCell = ODn("EM", "KQ_KL"); Bom();
        DataGridView gCach = (DataGridView)Fd<LuoiThamSo>("luoi").Controls[0]; LanO(gCach, HangTs(gCach, "DN_CACH").Cells[2]); Kt("  luoi tham so cung vay: Cach lap van B2", PhienDien.Tim(PhienDien.Ts, "DN_CACH").GiaTri == "B2", PhienDien.Tim(PhienDien.Ts, "DN_CACH").GiaTri); Roi(gCach, 0); Bom();

        for (int i = 0; i < 20; i++) { LoDien l = new LoDien(); l["DEN"] = "X" + i; PhienDien.Lo.Add(l); } dn.MoLai(); Bom(); // bảng dài hơn khung mới cuộn được
        KtLan("DN lan chuot luoi lo dai", LuoiDn, LuoiDn.Columns["PHA"].Index, true); PhienDien.Lo.RemoveRange(9, 20); dn.MoLai(); Bom();

        // ----- 5. ô sai: đỏ, giữ chữ, nói vì sao, không ra số cũ -----
        foreach (string[] c in new string[][] { new string[] { "L", "50 cm", "không đọc được" }, new string[] { "L", "2x25", "không đọc được" }, new string[] { "COS", "8", "ngoài miền" }, new string[] { "SOI", "1,5", "số nguyên" }, new string[] { "TU", "TTBC", "trùng với ô Đến" } })
        {
            string cu = LoDn("TTBC")[c[0]]; GoDn("TTBC", c[0], c[1]); DataGridViewCell o = ODn("TTBC", c[0]);
            Kt("DN o " + c[0] + " go '" + c[1] + "': do, giu chu, noi vi sao, khong ra so", O(LuoiDn, o.RowIndex, o.ColumnIndex) == "'" + c[1] + "' DO" && o.ToolTipText.Contains(c[2]) && Hien(ODn("EX", "KQ_CD")) == "" && TtDn.StartsWith("Chưa tính được") && TtDn.Contains("Lộ TTBC, ô "), O(LuoiDn, o.RowIndex, o.ColumnIndex) + o.ToolTipText + TtDn);
            h = BamDn("Vẽ bảng"); if (c[1] == "50 cm") Kt("  Ve bang bi chan, ke o sai", h.Contains("Chưa tính được") && h.Contains("Lộ TTBC, ô L"), h);
            GoDn("TTBC", c[0], cu);
        }
        Kt("  go lai dung: ve 2,69", Hien(ODn("TTBC", "KQ_CD")) == "2,69" && !Do(ODn("TTBC", "TU")), TtDn);

        // ô mà câu báo kể ra thì chính ô đó có nền cam, nền đỏ
        GoDn("TTBC", "S", "8"); Kt("DN go S 8, khong phai co chuan: o Day pha nen cam, noi vi sao", Cam(ODn("TTBC", "S")) && ODn("TTBC", "S").ToolTipText.Contains("cỡ chuẩn") && TtDn.StartsWith("Còn thiếu số liệu (ô cam)") && !Cam(ODn("TTBC", "N")), ODn("TTBC", "S").ToolTipText + TtDn);
        GoDn("TTBC", "S", "4"); GoDn("TTBC", "N", "8"); Kt("  go N 8: o Trung tinh cam, o Day pha het cam", Cam(ODn("TTBC", "N")) && !Cam(ODn("TTBC", "S")), ODn("TTBC", "N").ToolTipText + TtDn); GoDn("TTBC", "S", ""); GoDn("TTBC", "N", "");
        GoDn("TTBC", "AT", "4000"); Kt("DN go AT 4000: o AF, o Day pha cua lo do va o AT cua lo cap nen cam", Cam(ODn("TTBC", "AF")) && ODn("TTBC", "AF").ToolTipText.Contains("cỡ khung") && Cam(ODn("TTBC", "S")) && Cam(ODn("TĐ-UT", "AT")) && !Cam(ODn("TTBC", "AT")), ODn("TTBC", "AF").ToolTipText + TtDn);
        GoDn("TTBC", "AT", ""); Kt("  xoa trang: het cam", !Cam(ODn("TTBC", "AF")) && !Cam(ODn("TTBC", "S")) && !Cam(ODn("TĐ-UT", "AT")), TtDn);
        GoDn("TĐ-UT", "TU", "TTBC"); Kt("DN vong kin: o Tu cua hai lo trong vong do, lo ngoai vong khong", Do(ODn("TĐ-UT", "TU")) && Do(ODn("TTBC", "TU")) && ODn("TTBC", "TU").ToolTipText.Contains("Vòng kín") && !Do(ODn("EX", "TU")) && !Do(ODn("EM", "TU")), ODn("TTBC", "TU").ToolTipText + TtDn);
        GoDn("TĐ-UT", "TU", "Tủ điện tổng"); Kt("  go lai tu nguon: het do, ve 2,69", !Do(ODn("TTBC", "TU")) && Hien(ODn("TTBC", "KQ_CD")) == "2,69", TtDn);

        GoDn("TĐ-UT", "DEN", "TĐ-1"); Kt("DN doi ten tu o o Den: o Tu cua lo con doi theo, cong don con nguyen", Hien(ODn("TTBC", "TU")) == "TĐ-1" && Hien(ODn("EX", "TU")) == "TĐ-1" && Hien(ODn("EM", "TU")) == "TĐ-KUT" && Hien(ODn("TTBC", "KQ_CD")) == "2,69" && !TtDn.StartsWith("Chưa tính được"), Hien(ODn("TTBC", "TU")) + " " + Hien(ODn("TTBC", "KQ_CD")) + TtDn);
        GoDn("TĐ-1", "DEN", "TĐ-UT");

        // ----- 6. đang gõ mà bấm nút, sang AutoCAD, đo chiều dài -----
        LuoiDn.Focus(); Go(LuoiDn, ODn("TTBC", "L").RowIndex, ODn("TTBC", "L").ColumnIndex, "60"); n = GiaoDienLenh(); h = BamDn("Vẽ bảng");
        Kt("DN dang go L 60 ma bam Ve bang: so da vao, gui lenh", LoDn("TTBC")["L"] == "60" && h == "khong hop thoai" && GiaoDienLenh() == n + 1 && LenhCuoi() == "PCCC_TT_DIEN_BANG", LoDn("TTBC")["L"] + h + LenhCuoi());
        cuaSoDn.Activate(); LuoiDn.Focus(); Bom(); Go(LuoiDn, ODn("TTBC", "L").RowIndex, ODn("TTBC", "L").ColumnIndex, "70"); acad.Activate(); Bom(); Kt("  dang go 70 ma sang AutoCAD: so da vao phien", LoDn("TTBC")["L"] == "70", LoDn("TTBC")["L"]);
        cuaSoDn.Activate(); LuoiDn.Focus(); LuoiDn.CurrentCell = ODn("TTBC", "L"); Bom(); h = BamDn("Đo chiều dài"); Kt("DN Do chieu dai: ghi lo dang do, gui lenh", PhienDien.LoDangDo == "TTBC" && LenhCuoi() == "PCCC_TT_DIEN_L" && h == "khong hop thoai", PhienDien.LoDangDo + LenhCuoi() + h);
        LuoiDn.BeginEdit(false); PhienDien.DatChieuDai("TTBC", 50, false); doc.Xong(false); Bom(); Kt("  do xong khi o con mo: luoi hien 50, o cu khong de len, van o dong TTBC", LoDn("TTBC")["L"] == "50" && Hien(ODn("TTBC", "L")) == "50" && LuoiDn.CurrentRow.Index == 1 && LuoiDn.CurrentCell.OwningColumn.Name == "L", LoDn("TTBC")["L"] + " " + LuoiDn.CurrentCellAddress);
        Kt("  do xong: quen lo vua do, lenh go tay lan sau hoi ten lo", PhienDien.LoDangDo == "", PhienDien.LoDangDo);

        // ----- 7. thêm, xoá lộ -----
        BamDn("Thêm lộ"); Kt("DN Them lo: dong moi, con tro o cot Den, chua bao thieu", PhienDien.Lo.Count == 10 && LuoiDn.Rows.Count == 10 && LuoiDn.CurrentRow.Index == 9 && LuoiDn.CurrentCell.OwningColumn.Name == "DEN" && PhienDien.Lo[9].ThemTay && !TtDn.Contains("thiếu"), LuoiDn.Rows.Count + TtDn);
        h = BamDn("Đo chiều dài"); Kt("  lo chua co ten: khong do", h.Contains("cột Đến"), h);
        Go(LuoiDn, 9, LuoiDn.Columns["P"].Index, "37"); LuoiDn.CurrentCell = LuoiDn.Rows[9].Cells["KQ_KL"]; Bom(); Kt("  go P truoc ten: o Den nen cam, noi thieu ten", Cam(LuoiDn.Rows[9].Cells["DEN"]) && TtDn.Contains("Lộ thứ 10, ô Đến: thiếu tên"), TtDn);
        Go(LuoiDn, 9, 1, "Bơm chữa cháy"); LuoiDn.CurrentCell = LuoiDn.Rows[9].Cells["KQ_KL"]; Bom(); string[] bom = { "PHA", "3", "COS", "0,85", "ETA", "0,9", "L", "60" };
        LuoiDn.CurrentCell = ODn("Bơm chữa cháy", "PHA"); LuoiDn.BeginEdit(false); ((ComboBox)LuoiDn.EditingControl).SelectedItem = "3"; Bom(); for (int i = 2; i < bom.Length; i += 2) GoDn("Bơm chữa cháy", bom[i], bom[i + 1]);
        Kt("  bom 37 kW 3 pha: Idm 73,48, Itt 88,18, AT 100, loai DONG_CO, cap tu tu nguon", Hien(ODn("Bơm chữa cháy", "KQ_IDM")) == "73,48" && Hien(ODn("Bơm chữa cháy", "KQ_ITT")) == "88,18" && Hien(ODn("Bơm chữa cháy", "AT")) == "100" && Hien(ODn("Bơm chữa cháy", "LOAI")) == "DONG_CO" && Hien(ODn("Bơm chữa cháy", "TU")) == "Tủ điện tổng", Hien(ODn("Bơm chữa cháy", "KQ_IDM")) + " " + Hien(ODn("Bơm chữa cháy", "AT")) + TtDn);

        // ----- 8. quét lại: ô sửa tay, lộ thêm tay còn; vẫn ở dòng đang chọn -----
        GoDn("EX", "KC", "90"); LuoiDn.CurrentCell = ODn("EX", "KC"); Bom(); QuetDn("dn.dwg");
        Kt("DN quet lai: van dong EX, o KC 90 va L con, lo them tay con", LuoiDn.CurrentRow.Index == PhienDien.Lo.IndexOf(LoDn("EX")) && LuoiDn.CurrentCell.OwningColumn.Name == "KC" && Hien(ODn("EX", "KC")) == "90" && LoDn("EX")["L"] == "250" && LoDn("Bơm chữa cháy") != null && LuoiDn.Rows.Count == 10, LuoiDn.CurrentCellAddress + " " + LoDn("EX")["KC"] + LuoiDn.Rows.Count);
        GoDn("EX", "KC", ""); LuoiDn.CurrentCell = ODn("TTDKXF 3", "DEN"); Bom(); BamDn("Xoá lộ"); Kt("DN Xoa lo: mat dung lo dang chon", LoDn("TTDKXF 3") == null && PhienDien.Lo.Count == 9 && LuoiDn.Rows.Count == 9 && LuoiDn.Rows[4].Tag == PhienDien.Lo[4] && !TtDn.Contains("TTDKXF 3"), PhienDien.Lo.Count + TtDn);

        // ----- 9. tham số DN_*: tính lại ngay; ô sai chặn -----
        DataGridView gT = (DataGridView)Fd<LuoiThamSo>("luoi").Controls[0];
        GoTs(gT, "DN_SBA", "2500"); Kt("DN go may bien ap 2500 kVA: Ik dau lo TĐ-UT 60,29 kA", Hien(ODn("TĐ-UT", "KQ_IK")) == "60,29", Hien(ODn("TĐ-UT", "KQ_IK")));
        GoDn("TĐ-UT", "ICU", "16"); Kt("  MCB 16 kA dat dau lo: khong dat, noi vi sao", Do(ODn("TĐ-UT", "DEN")) && ODn("TĐ-UT", "DEN").ToolTipText.Contains("khả năng cắt nhỏ hơn dòng ngắn mạch"), ODn("TĐ-UT", "DEN").ToolTipText); GoDn("TĐ-UT", "ICU", "");
        GoTs(gT, "DN_KAT", "1,5"); Kt("DN he so an toan 1,5: Itt bom 110,23", Hien(ODn("Bơm chữa cháy", "KQ_ITT")) == "110,23", Hien(ODn("Bơm chữa cháy", "KQ_ITT")));
        GoTs(gT, "DN_KAT", "abc"); Kt("  go chu: o do, khong ra so", Do(HangTs(gT, "DN_KAT").Cells[2]) && TtDn.StartsWith("Chưa tính được") && Hien(ODn("EX", "KQ_CD")) == "", TtDn); GoTs(gT, "DN_KAT", ""); Kt("  xoa trang: ve mac dinh 1,2", Hien(ODn("Bơm chữa cháy", "KQ_ITT")) == "88,18", Hien(ODn("Bơm chữa cháy", "KQ_ITT")));

        GoDn("Bơm chữa cháy", "AT", "1600"); bool camB2 = Cam(ODn("Bơm chữa cháy", "S")); GoDn("Bơm chữa cháy", "CACH", "E"); Kt("DN thiet bi 1600 A: B2 khong co co day (nen cam), doi Cach lap cua rieng lo thanh E thi co", camB2 && !Cam(ODn("Bơm chữa cháy", "S")) && Hien(ODn("Bơm chữa cháy", "S")).Length > 0, camB2 + " " + Hien(ODn("Bơm chữa cháy", "S")) + TtDn); GoDn("Bơm chữa cháy", "CACH", ""); GoDn("Bơm chữa cháy", "AT", "");
        GoTs(gT, "DN_SO_MACH", "25"); GoTs(gT, "DN_NHOM", "BO"); Kt("DN bo 25 mach, bang chi toi 20: o So mach di chung nen cam", Cam(HangTs(gT, "DN_SO_MACH").Cells[2]) && HangTs(gT, "DN_SO_MACH").Cells[2].ToolTipText.Contains("bó"), TtDn);
        GoTs(gT, "DN_NHOM", "THANG"); Kt("  xep THANG: het cam", !Cam(HangTs(gT, "DN_SO_MACH").Cells[2]), TtDn);
        GoTs(gT, "DN_SO_MACH", "1,5"); Kt("  so mach 1,5: o do", Do(HangTs(gT, "DN_SO_MACH").Cells[2]) && TtDn.Contains("số nguyên"), TtDn); GoTs(gT, "DN_SO_MACH", "");
        GoTs(gT, "DN_CAP", "Cu/PVC/PVC"); GoTs(gT, "DN_NHIET", "75"); Kt("DN cap PVC o 75 do C, bang khong co he so: o Nhiet do khong khi cam, o Nhiet do dat khong", Cam(HangTs(gT, "DN_NHIET").Cells[2]) && !Cam(HangTs(gT, "DN_NHIET_DAT").Cells[2]), TtDn); GoTs(gT, "DN_NHIET", "");
        GoTs(gT, "DN_CAP", "AXV"); Kt("  cap nhom o Loai cap mac dinh: o do, chi o do", Do(HangTs(gT, "DN_CAP").Cells[2]) && !Do(HangTs(gT, "DN_CACH").Cells[2]) && !Do(HangTs(gT, "DN_SO_MACH").Cells[2]), TtDn); GoTs(gT, "DN_CAP", ""); Kt("  xoa trang: het do", !Do(HangTs(gT, "DN_CAP").Cells[2]) && !TtDn.StartsWith("Chưa tính được"), TtDn);

        // ----- 10. nút ?, bản vẽ khác -----
        // lần bấm đầu bỏ qua: luồng thử là MTA nên WebBrowser của cửa sổ trợ giúp không dựng được, các lần sau vẫn ghi neo
        foreach (string[] m in new string[][] { new string[] { "L", null }, new string[] { "L", "r-l" }, new string[] { "DEN", "r-den" }, new string[] { "KQ_CD", "4-cong-thuc-tung-buoc" } })
        {
            typeof(DataGridView).GetMethod("OnColumnHeaderMouseClick", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(LuoiDn, new object[] { new DataGridViewCellMouseEventArgs(LuoiDn.Columns[m[0]].Index, -1, 2, 2, new MouseEventArgs(MouseButtons.Left, 1, 2, 2, 0)) }); Bom();
            string neo = Convert.ToString(typeof(CuaSoTroGiup).GetField("neoCho", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null));
            if (m[1] != null) Kt("DN bam tieu de cot " + m[0] + ": tro giup dung muc co trong file", neo == m[1] && MdHtml.Doi(TimDuLieu.DocChu(TimDuLieu.FileTriThuc(PhienDien.TRI_THUC)), "").Contains("id=\"" + neo + "\""), neo);
        }
        ((Form)typeof(CuaSoTroGiup).GetField("khung", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null)).Close(); Bom(); Hop();
        string muc9 = MdHtml.LayMuc(TimDuLieu.DocChu(TimDuLieu.FileTriThuc(PhienDien.TRI_THUC)), 9); Kt("DN phu luc can cu in ra ho so: khong co chu repo, duong dan noi bo, ma o", muc9.Contains("[C21]") && !muc9.Contains("repo") && !muc9.Contains("0_QUAN_LY") && !muc9.Contains("_TRI_THUC") && !muc9.Contains("DN_"), muc9);
        doc.Name = "mat bang.dwg"; dn.MoLai(); Bom(); Kt("DN dang o ban ve khac (do tuyen): noi so do cua ban ve nao, van tinh", TtDn.Contains("bản vẽ dn.dwg, đang mở mat bang.dwg") && Hien(ODn("EX", "KQ_CD")).Length > 0, TtDn); doc.Name = "dn.dwg";
        Lenh.LuuTenKhac = true; doc.Name = "luu.dwg"; dn.MoLai(); Bom(); Kt("DN luu ten khac: khong bao ban ve khac, phien theo ten moi", !TtDn.Contains("đang mở") && PhienDien.BanVe == "luu.dwg", TtDn + PhienDien.BanVe); doc.Name = "dn.dwg"; dn.MoLai(); Bom(); Lenh.LuuTenKhac = false;
        string mauCu = GiaoDien.ChuDe; GiaoDien.DatChuDe("toi"); CuaSoTinhToan.Mo("19"); CuaSoTinhToan.Mo("16"); GiaoDien.DatChuDe("sang"); CuaSoTinhToan.Mo("19"); Bom(); TextBox tomDn = Fd<TextBox>("tomTat");
        Kt("DN doi kieu mau khi dang o trang khac: ve lai van doc duoc", TuongPhan(tomDn.ForeColor, tomDn.BackColor) >= 3 && LuoiDn.BackgroundColor == GiaoDien.Bang().BackgroundColor, tomDn.ForeColor + " " + tomDn.BackColor);
        cuaSoDn.Close(); Bom(); MoDn(); // cửa sổ mới: chưa control nào của trang bị ghi màu riêng
        foreach (string s in new string[] { "10", "13", "15", "16" }) { CuaSoTinhToan.Mo(s); Bom(); }
        foreach (string mau in new string[] { "toi", "claude", "sang", "toi" }) // các trang trừ 16 đang khuất lúc đổi kiểu
        {
            CuaSoTinhToan.Mo("16"); GiaoDien.DatChuDe(mau); Bom();
            foreach (string s in new string[] { "10", "13", "15", "19" }) { CuaSoTinhToan.Mo(s); SoiTrang(cuaSoDn, ((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cuaSoDn))[s], "khuat_doi_" + mau + "_" + s); }
            Color dai = NutAq(dn, "Vẽ bảng").Parent.BackColor; Kt("  trang 19: nen dai nut dung kieu " + mau, dai.ToArgb() == GiaoDien.Nen.ToArgb() && dn.BackColor.ToArgb() == GiaoDien.Nen.ToArgb(), dai + " " + dn.BackColor);
        }
        GiaoDien.DatChuDe(mauCu);
        cuaSoDn.Close(); Bom();
        Kt("  dong cua so: khong giu trang nao", GiaoDien.DangMo.Count == 0, GiaoDien.DangMo.Count.ToString());
        foreach (string s in new string[] { "Quét sơ đồ", "Đo chiều dài" })
        {
            MoDn(); LuoiDn.CurrentCell = ODn("TTBC", "L"); Bom(); BamDn(s); cuaSoDn.Close(); Bom(); doc.Xong(true); Bom(); h = Hop();
            Kt("DN dong cua so khi " + s + " con cho, roi lenh xong: khong hop loi, khong con lo dang do", h == "khong hop thoai" && PhienDien.LoDangDo == "", h + PhienDien.LoDangDo);
        }

        // ----- 11. nhìn: mọi kiểu màu, cửa sổ mặc định và nhỏ nhất; ảnh khi đặt THU_ANH -----
        foreach (string mau in new string[] { "toi", "sang", "claude" })
        {
            GiaoDien.DatChuDe(mau); PhienDien.BanVe = ""; PhienDien.Lo.Clear(); PhienDien.Ts.Clear(); MoDn(); QuetDn("dn.dwg");
            LoDien b = new LoDien(); b.ThemTay = true; string[] o = { "DEN", "Bơm chữa cháy", "TEN", "Bơm chữa cháy chính", "PHA", "3", "P", "37", "COS", "0,85", "ETA", "0,9", "IST", "6" }; for (int i = 0; i < o.Length; i += 2) b[o[i]] = o[i + 1]; PhienDien.Lo.Add(b);
            foreach (bool nho in new bool[] { false, true })
            {
                cuaSoDn.Size = nho ? cuaSoDn.MinimumSize : new Size(1280, 800); foreach (LoDien l in PhienDien.Lo) l["L"] = ""; LoDn("TTBC")["AT"] = "1O"; dn.MoLai(); string ten = "trang_" + mau + (nho ? "_nho" : "");
                SoiTrang(cuaSoDn, dn, ten + "_sai"); LoDn("TTBC")["AT"] = ""; PhienDien.DatChieuDai("TTBC", 50, false); dn.MoLai(); LuoiDn.CurrentCell = LuoiDn.Rows[1].Cells["DEN"]; LuoiDn.HorizontalScrollingOffset = 5000; SoiTrang(cuaSoDn, dn, ten + "_thieu"); LuoiDn.HorizontalScrollingOffset = 0;
                DuDaiDn(); DatDn("DN_SBA", "2500"); LoDn("TĐ-UT")["ICU"] = "16"; dn.MoLai(); LuoiDn.CurrentCell = LuoiDn.Rows[1].Cells["DEN"]; SoiTrang(cuaSoDn, dn, ten + "_du");
                LuoiDn.CurrentCell = LuoiDn.Rows[1].Cells["AT"]; LuoiDn.HorizontalScrollingOffset = 700; SoiTrang(cuaSoDn, dn, ten + "_du_giua"); LuoiDn.HorizontalScrollingOffset = 5000; SoiTrang(cuaSoDn, dn, ten + "_du_cuoi"); LoDn("TĐ-UT")["ICU"] = "";
            }
            cuaSoDn.Close(); Bom();
        }
        acad.Close();
    }
}
