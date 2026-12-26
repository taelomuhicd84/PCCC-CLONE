// Trang 17 · Độ rọi đèn sự cố thật (TrangDoRoi) ngoài AutoCAD; khung thử, desktop ẩn, canh hộp thoại ở ThuTrangTl.cs. Đặt THU_ANH = thư mục thì ghi ảnh từng thẻ.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using TKPCCC;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.DoRoi;
using TKPCCC.TinhToan.MoPhong;
namespace TKPCCC
{
    public partial class Lenh
    {
        public static string TT_DrTin = "";                             // bản thật: LenhDr.cs, hai lệnh PCCC_TT_DOROI đặt
        // bản thật: dấu trong Document.UserData (LenhDoRoi.cs)
        public static bool TT_DrCungBanVe(Autodesk.AutoCAD.ApplicationServices.Document d)
        {
            if (LuuTenKhac) { PhienDoRoi.BanVe = d.Name; return true; }
            return !PhienDoRoi.KhacBanVe(d.Name);
        }
        public static int DrDoi;                                        // bản thật: đếm trên bản vẽ (VeDr.cs)
        public static int TT_DrDenDoi(Autodesk.AutoCAD.ApplicationServices.Document d, bool caXoa) { return caXoa ? DrDoi : 0; }
    }
}
public static partial class ThuTrangTl
{
    const string MPE_AT = "MPE EM-AT (âm trần 3 W)", PHILIPS = "Philips EM120B LED2S EL3 (âm trần)", KENTOM = "Kentom KT-403 (đèn chiếu sáng sự cố 6 W)";
    static TrangDoRoi dr;
    static T Fr<T>(string ten) { return (T)typeof(TrangDoRoi).GetField(ten, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(dr); }
    static DataGridView Trong(Control c) { return (DataGridView)c.Controls[0]; }
    static string Ts17(string ma) { return PhienDoRoi.Tim(PhienDoRoi.Ts, ma).GiaTri; }

    static PhongDr PhongThu(MatBangMp mb, string ten, bool hl, double x, double y, double w, double h, double[] cua, params double[][] den)
    {
        PhongMp q = new PhongMp { Ten = ten, HanhLang = hl }; q.Bien.AddRange(new double[][] { new double[] { x, y }, new double[] { x + w, y }, new double[] { x + w, y + h }, new double[] { x, y + h } });
        mb.Phong.Add(q); LuoiDiem l = new LuoiDiem(q, PhienDoRoi.BuocLuoi());
        PhongDr p = new PhongDr { Ten = ten, Tang = mb.Ten, HanhLang = hl, Bien = q.Bien };
        for (int i = 0; i < l.Trong.Length; i++) if (l.Trong[i]) p.Luoi.Add(new double[] { l.X(i), l.Y(i), l.Cach[i] });
        if (cua != null) p.CuaRa.Add(cua);
        foreach (double[] d in den) p.Den.Add(new TbDr { X = d[0], Y = d[1] });
        BanDoDr.Nap(p, mb, q); return p;
    }
    /// Như lệnh PCCC_TT_DOROI: tầng 1 có hành lang 24 × 1,8 m hai đèn, phòng họp 16 × 9 m chưa đèn, văn phòng nhỏ; tầng 2 một hành lang. Thông số đèn lấy số đã nhớ.
    static void QuetDr(string banVe)
    {
        BanDoDr.Xoa(); MatBangMp a = new MatBangMp { Ten = "T1" }, b = new MatBangMp { Ten = "T2" };
        List<PhongDr> ds = new List<PhongDr> { PhongThu(a, "Hành lang", true, 0, 0, 24, 1.8, new double[] { 0, 0.9 }, new double[] { 4, 0.9 }, new double[] { 12, 0.9 }),
            PhongThu(a, "Phòng họp lớn", false, 0, 2, 16, 9, new double[] { 1, 2 }), PhongThu(a, "Văn phòng", false, 16.2, 2, 6, 5, new double[] { 17, 2 }), PhongThu(b, "Hành lang", true, 0, 0, 12, 1.6, new double[] { 0, 0.8 }, new double[] { 6, 0.8 }) };
        LoaiDen d = new LoaiDen(); string k = PhienDoRoi.KHOA + d.Ma, ten = CaiDat.Doc(k + "_ten", ""); if (ThuVienDen.Ds().Exists(m => m.Ten == ten)) d.Ten = ten; d.Phi = CaiDat.Doc(k + "_phi", ""); d.Beta = CaiDat.Doc(k + "_beta", ""); d.I0 = CaiDat.Doc(k + "_i0", ""); d.Bang = CaiDat.Doc(k + "_bang", "");
        PhienDoRoi.DatQuet(banVe, ds, new List<LoaiDen> { d }); dr.MoLai(); Bom();
    }
    static void GoDr(DataGridView g, int r, int c, string v) { if (g.Rows[r].Cells[c] is DataGridViewComboBoxCell) g.Rows[r].Cells[c].Value = v; else { Go(g, r, c, v); Roi(g, r); } Bom(); }

    static partial void ChayDr()
    {
        Lenh.LuuTenKhac = false; string h; int n;
        var doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument; doc.Name = "dr.dwg"; List<string> gui = Autodesk.AutoCAD.ApplicationServices.Document.Gui;
        CuaSoTinhToan.Mo("17"); Bom();
        Form cs = (Form)typeof(CuaSoTinhToan).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        dr = (TrangDoRoi)((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cs))["17"];
        DataGridView gD = Fr<DataGridView>("gDen"), gP = Fr<DataGridView>("gPhong"), gT = Trong(Fr<LuoiThamSo>("luoi")); TextBox tt = Fr<TextBox>("tomTat"); TabControl trai = Fr<TabControl>("theTrai"), phai = Fr<TabControl>("thePhai");

        // ----- 1. chưa quét: chỉ việc cần làm; nút quét gửi đúng lệnh, cất cửa sổ, xong hiện lại -----
        Kt("DR chua quet: chi bam Quet ban ve", tt.Text.Contains("Bấm Quét bản vẽ"), tt.Text);
        NutAq(dr, "Vẽ kết quả").PerformClick(); Bom(); h = Hop(); Kt("  Ve ket qua bi chan", h.Contains("Quét bản vẽ"), h);
        NutAq(dr, "Quét bản vẽ").PerformClick(); Bom(); Kt("  Quet gui PCCC_TT_DOROI, cat cua so", gui[gui.Count - 1] == "PCCC_TT_DOROI" && !cs.Visible, gui[gui.Count - 1] + cs.Visible); doc.Xong(false); Bom(); Kt("  lenh xong: cua so hien lai", cs.Visible, "an");

        // ----- 2. vừa quét: ô thiếu nền cam, kể đủ -----
        QuetDr("dr.dwg");
        Kt("DR vua quet: 4 phong, o Φ, β, I0 cam, cao 2,5", gP.Rows.Count == 4 && Cam(gD.Rows[0].Cells[2]) && Cam(gD.Rows[0].Cells[3]) && Cam(gD.Rows[0].Cells[4]) && O(gD, 0, 6) == "'2,5' khong mau", gP.Rows.Count + O(gD, 0, 2) + O(gD, 0, 6));
        Kt("  loai, be rong do may lay: nen xanh; chua tinh", O(gP, 0, 1).StartsWith("'Đường thoát nạn'") && O(gP, 0, 3).StartsWith("'1,8'") && gP.Rows[0].Cells[3].Style.BackColor == Color.FromArgb(207, 226, 255) && O(gP, 0, 2).StartsWith("'chưa tính'"), O(gP, 0, 1) + O(gP, 0, 3) + O(gP, 0, 2));
        Kt("  tom tat noi thieu gi", tt.Text.StartsWith("Chưa tính được") && tt.Text.Contains("góc chùm β"), tt.Text);
        NutAq(dr, "Đề xuất thêm đèn").PerformClick(); Bom(); h = Hop(); Kt("  De xuat khi thieu so: noi thieu gi", h.Contains("góc chùm β"), h);

        // ----- 3. chọn mẫu: điền số của hãng, nhắc lumen chế độ thường; hãng ghi rõ chế độ sự cố thì không nhắc -----
        GoDr(gD, 0, 1, MPE_AT);
        Kt("DR chon MPE EM-AT: Φ 270, β 120, pin 120, tinh ngay", O(gD, 0, 2).StartsWith("'270'") && O(gD, 0, 3).StartsWith("'120'") && Ts17("DR_PIN") == "120" && !tt.Text.StartsWith("Chưa tính"), O(gD, 0, 2) + O(gD, 0, 3) + Ts17("DR_PIN") + tt.Text);
        Kt("  nhac so lumen co the la che do thuong, thuyet minh cung ghi", tt.Text.Contains("270 lm có thể là số của chế độ thường") && Fr<KqDoRoi>("kq").So.GhiChu.Exists(s => s.Contains("270 lm có thể")), tt.Text);
        Kt("  nho cho lan sau", CaiDat.Doc("dr_den_DEN_SUCO_phi", "") == "270" && CaiDat.Doc("dr_den_DEN_SUCO_beta", "") == "120", CaiDat.Doc("dr_den_DEN_SUCO_phi", ""));
        GoDr(gD, 0, 2, "90"); Kt("  go lai Φ 90: het nhac, van tinh", !tt.Text.Contains("chế độ thường") && !tt.Text.StartsWith("Chưa tính"), tt.Text);
        GoDr(gD, 0, 1, KENTOM); Kt("DR pin lay theo mau den, ban ve co bien: canh bao chua co pin cua bien", PhienDoRoi.Tim(PhienDoRoi.Ts, "DR_PIN").Nguon == NguonSo.Tinh && (!PhienDoRoi.Phong.Exists(p => p.BienBao.Count > 0) || tt.Text.Contains("pin của biển")), tt.Text); Kt("DR doi sang mau hang khong ghi goc: β trong, cam, khong giu so den cu", O(gD, 0, 2).StartsWith("'200'") && O(gD, 0, 3).StartsWith("''") && Cam(gD.Rows[0].Cells[3]) && Ts17("DR_PIN") == "180", O(gD, 0, 2) + O(gD, 0, 3) + Ts17("DR_PIN"));
        GoDr(gD, 0, 1, PHILIPS); Kt("DR chon Philips EM120B: hang ghi che do su co, khong nhac", O(gD, 0, 2) == "'180' khong mau" && O(gD, 0, 3).StartsWith("'105'") && !tt.Text.Contains("chế độ thường"), O(gD, 0, 2) + tt.Text);
        double min0 = Fr<KqDoRoi>("kq").Phong[0].Xet.Min;
        Kt("  luoi phong co ket qua, to mau; phong nho khong xet", O(gP, 0, 6).StartsWith("'" + SoVn.VietGon(min0, 2) + "'") && O(gP, 1, 2).StartsWith("'KHÔNG ĐẠT'") && gP.Rows[1].Cells[2].Style.BackColor == Color.FromArgb(255, 199, 206) && O(gP, 2, 2).StartsWith("'không xét'"), O(gP, 0, 6) + O(gP, 1, 2) + O(gP, 2, 2));

        // ----- 4. ô sai: đỏ, nói tên ô, không ra số -----
        foreach (string[] c in new string[][] { new string[] { "2", "180 cd", "180" }, new string[] { "3", "200", "105" }, new string[] { "4", "abc", "" }, new string[] { "5", "0:120; 30", "" }, new string[] { "6", "2500", "2,5" } })
        {
            int k = int.Parse(c[0]); GoDr(gD, 0, k, c[1]);
            Kt("DR " + gD.Columns[k].HeaderText + " go '" + c[1] + "': do, co ly do, khong ra so", Do(gD.Rows[0].Cells[k]) && gD.Rows[0].Cells[k].ToolTipText.Length > 0 && tt.Text.StartsWith("Chưa tính được") && O(gP, 0, 2).StartsWith("'chưa tính'"), O(gD, 0, k) + tt.Text); GoDr(gD, 0, k, c[2]);
        }
        Kt("  so sai khong duoc nho; go lai dung thi tinh lai nhu cu", CaiDat.Doc("dr_den_DEN_SUCO_phi", "") == "180" && Fr<KqDoRoi>("kq").Phong[0].Xet.Min == min0, CaiDat.Doc("dr_den_DEN_SUCO_phi", "") + tt.Text);
        GoDr(gP, 0, 3, "hai met"); Kt("DR be rong go chu: do", Do(gP.Rows[0].Cells[3]) && tt.Text.Contains("bề rộng"), O(gP, 0, 3) + tt.Text); GoDr(gP, 0, 3, "");
        Kt("  xoa trong: ve so do 1,8", O(gP, 0, 3).StartsWith("'1,8'") && PhienDoRoi.Phong[0].RongTay == "", O(gP, 0, 3));
        GoDr(gD, 0, 5, "0:80; 30:60; 60:20"); Kt("DR co bang cuong do: khong doi Φ, β", !tt.Text.StartsWith("Chưa tính"), tt.Text); GoDr(gD, 0, 5, "");
        trai.SelectedIndex = 1; Bom(); GoTs(gT, "DR_MF", "8"); Kt("DR he so duy tri 8: do, chan", Do(HangTs(gT, "DR_MF").Cells[2]) && tt.Text.StartsWith("Chưa tính được"), tt.Text); GoTs(gT, "DR_MF", ""); trai.SelectedIndex = 0; Bom();

        // ----- 5. chỉ bấm qua các ô: không đổi số, không ghi sửa tay -----
        foreach (DataGridView g in new DataGridView[] { gD, gP }) foreach (DataGridViewColumn c in g.Columns) { g.CurrentCell = g.Rows[0].Cells[c.Index]; Bom(); }
        Kt("DR bam luot qua moi o: khong thanh sua tay", PhienDoRoi.Phong[0].LoaiTay == null && PhienDoRoi.Phong[0].RongTay == "" && PhienDoRoi.Den[0].Phi == "180", PhienDoRoi.Phong[0].RongTay);

        trai.SelectedIndex = 0; Bom(); KtLan("DR lan chuot cot mau den", gD, 1, false); KtLan("DR lan chuot cot Loai phong", gP, 1, false);
        
        // ----- 6. số sửa tay sống qua quét lại -----
        GoDr(gP, 0, 3, "1,5"); GoDr(gP, 2, 1, "Khoảng trống"); Kt("DR sua loai phong nho: vao dien xet", !O(gP, 2, 2).StartsWith("'không xét'") && PhienDoRoi.Phong[2].LoaiTay == LoaiPhong.KhoangTrong, O(gP, 2, 2));
        GoTs(gT, "DR_PIN", "150"); QuetDr("dr.dwg");
        Kt("DR quet lai: mau den, be rong, loai, pin sua tay con", O(gD, 0, 1).StartsWith("'" + PHILIPS) && O(gP, 0, 3) == "'1,5' khong mau" && O(gP, 2, 1) == "'Khoảng trống' khong mau" && Ts17("DR_PIN") == "150", O(gD, 0, 1) + O(gP, 0, 3) + O(gP, 2, 1) + Ts17("DR_PIN"));
        GoDr(gD, 0, 1, MPE_AT); Kt("  doi mau: pin go tay 150 giu", Ts17("DR_PIN") == "150", Ts17("DR_PIN")); GoDr(gD, 0, 1, PHILIPS);
        GoDr(gP, 2, 1, "Không cần"); Kt("  chon lai dung loai cua may: het la sua tay", PhienDoRoi.Phong[2].LoaiTay == null, "con"); GoDr(gP, 0, 3, "");

        // ----- 7. đề xuất, bỏ đề xuất -----
        Button bBo = Fr<Button>("bBo"); Kt("DR chua de xuat: nut Bo tat", !bBo.Enabled, "sang"); NutAq(dr, "Đề xuất thêm đèn").PerformClick(); Bom(); h = Hop(); n = PhienDoRoi.Phong.Sum(p => p.DeXuat.Count);
        Kt("DR de xuat: phong hop dat, noi so den them", h == "khong hop thoai" && n > 0 && O(gP, 1, 2).StartsWith("'ĐẠT'") && O(gP, 1, 4).StartsWith("'0 + ") && tt.Text.Contains("đề xuất thêm " + n) && bBo.Enabled, h + n + O(gP, 1, 2) + O(gP, 1, 4) + tt.Text);
        GoDr(gD, 0, 2, "170"); Kt("  sua Φ sau khi de xuat: nhac lap lai", tt.Text.Contains("Đã sửa số sau khi đề xuất"), tt.Text); GoDr(gD, 0, 2, "180");

        // ----- 8. bản đồ màu: chỉ dựng khi mở thẻ; phóng, kéo; đổi mặt bằng -----
        phai.SelectedIndex = 0; Bom(); GoDr(gD, 0, 2, "180"); GoDr(gD, 0, 6, "3"); Kt("DR the ban do dong: khong dung anh", Fr<List<BanDoMp>>("banDo") == null, "da dung");
        phai.SelectedIndex = 1; Bom(); ComboBox mb = Fr<ComboBox>("matBang"); Control kh = Fr<Control>("khungAnh"); FieldInfo fA = kh.GetType().GetField("anh", BindingFlags.Instance | BindingFlags.NonPublic), fT = kh.GetType().GetField("tl", BindingFlags.Instance | BindingFlags.NonPublic);
        Kt("  mo the: hai mat bang, co anh", mb.Items.Count == 2 && fA.GetValue(kh) != null, mb.Items.Count.ToString());
        float t0 = (float)fT.GetValue(kh); NutAq(dr, "+").PerformClick(); Bom(); float t1 = (float)fT.GetValue(kh); object a0 = fA.GetValue(kh); GoDr(gD, 0, 6, "2,5");
        Kt("  phong to, sua o: anh moi, giu muc phong", t1 > t0 * 1.2f && (float)fT.GetValue(kh) == t1 && fA.GetValue(kh) != a0, t0 + " " + t1 + " " + fT.GetValue(kh));
        mb.SelectedIndex = 1; Bom(); GoDr(gD, 0, 6, "2,6"); Kt("  xem tang 2 roi sua o: van tang 2", mb.SelectedIndex == 1 && Convert.ToString(mb.SelectedItem).StartsWith("T2"), Convert.ToString(mb.SelectedItem)); GoDr(gD, 0, 6, "2,5");
        GoDr(gD, 0, 3, ""); Kt("  thieu so: khong con anh cu", fA.GetValue(kh) == null, "con anh"); GoDr(gD, 0, 3, "105"); phai.SelectedIndex = 0; Bom();
        PhienDoRoi.LuuY.Add("T9: 1 chỗ sàn chưa thuộc vùng nào."); // cảnh báo của lần quét: bấm Bỏ không được làm mất
        bBo.PerformClick(); Bom(); Kt("DR bo de xuat: con canh bao luc quet, het cau de xuat", tt.Text.Contains("Lưu ý: T9: 1 chỗ sàn") && !tt.Text.Contains("Lưu ý: Đề xuất"), tt.Text); Kt("DR bo de xuat: phong hop lai khong dat", PhienDoRoi.Phong.Sum(p => p.DeXuat.Count) == 0 && O(gP, 1, 2).StartsWith("'KHÔNG ĐẠT'") && !tt.Text.Contains("Đã sửa số"), O(gP, 1, 2) + tt.Text);

        PhienDoRoi.Phong[2].Den.Add(new TbDr { X = 19, Y = 4 }); dr.MoLai(); Bom(); Kt("DR den o phong khong phai xet: tom tat noi ro, khop ban do", tt.Text.Contains(" (1 ở phòng không phải xét"), tt.Text);
        foreach (PhongDr p in PhienDoRoi.Phong) p.Den.Clear(); dr.MoLai(); Bom(); n = tt.Text.IndexOf("Lưu ý: T9");
        Kt("DR khong co den nao: cau cua lan quet dung truoc danh sach khong dat", n > 0 && tt.Text.IndexOf("•") > n, tt.Text);

        // ----- 9. gõ liền: con trỏ ở lại lưới; sang AutoCAD khi ô còn mở thì số đã vào -----
        cs.Activate(); gD.Focus(); Go(gD, 0, 2, "185"); gD.CurrentCell = gD.Rows[0].Cells[3]; Bom(); Kt("DR go xong mot o: o ke mo san, khong mat con tro", PhienDoRoi.Den[0].Phi == "185" && gD.ContainsFocus && gD.IsCurrentCellInEditMode && gD.CurrentCell.ColumnIndex == 3, PhienDoRoi.Den[0].Phi + gD.ContainsFocus + gD.IsCurrentCellInEditMode);
        Go(gD, 0, 2, "190"); QuetDr("dr.dwg"); Kt("  nap lai khi o con mo: khong ghi de so vua quet", PhienDoRoi.Den[0].Phi == "185" && O(gD, 0, 2).StartsWith("'185'"), PhienDoRoi.Den[0].Phi + O(gD, 0, 2));

        // ----- 10. nút ? đúng mục -----
        NutAq(dr, "?").PerformClick(); Bom(); // lần đầu bỏ qua: luồng thử là MTA nên WebBrowser không dựng được
        foreach (object[] m in new object[][] { new object[] { gD, 1, "r-dr-den" }, new object[] { gD, 5, "r-dr-den-bang" }, new object[] { gP, 1, "r-dr-phong-loai" }, new object[] { gP, 3, "r-dr-phong-rong" } })
        {
            typeof(DataGridView).GetMethod("OnColumnHeaderMouseClick", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(m[0], new object[] { new DataGridViewCellMouseEventArgs((int)m[1], -1, 2, 2, new MouseEventArgs(MouseButtons.Left, 1, 2, 2, 0)) }); Bom();
            string neo = Convert.ToString(typeof(CuaSoTroGiup).GetField("neoCho", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null)); Kt("DR tieu de cot " + ((DataGridView)m[0]).Columns[(int)m[1]].HeaderText + ": tro giup dung muc", neo == (string)m[2] && MdHtml.Doi(TimDuLieu.DocChu(Fr<string>("fileMd")), "").Contains("\"" + neo + "\""), neo);
        }
        ((Form)typeof(CuaSoTroGiup).GetField("khung", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null)).Close(); Bom(); Hop();

        // ----- 11. vẽ, bản vẽ khác -----
        NutAq(dr, "Vẽ kết quả").PerformClick(); Bom(); h = Hop(); Kt("DR Ve ket qua gui PCCC_TT_DOROI_VE", h == "khong hop thoai" && gui[gui.Count - 1] == "PCCC_TT_DOROI_VE", h + gui[gui.Count - 1]); doc.Xong(true); Bom(); Kt("  Esc: cua so hien lai", cs.Visible, "an");
        NutAq(dr, "Vẽ kết quả").PerformClick(); Bom(); Hop(); Lenh.TT_DrTin = "Lệnh vừa rồi chưa chạy xong, số liệu giữ nguyên: 1 đèn đề xuất đã vẽ nay được dời."; doc.Xong(false); Bom();
        Kt("DR lenh ve dung giua chung: ly do dung dau o tom tat, chu do", tt.Text.StartsWith("Lệnh vừa rồi chưa chạy xong") && tt.ForeColor == GiaoDien.Do, tt.Text);
        NutAq(dr, "Vẽ kết quả").PerformClick(); Bom(); Hop(); doc.Xong(false); Bom(); Kt("  lan sau ve xong: het cau do", !tt.Text.Contains("Lệnh vừa rồi"), tt.Text);
        GoDr(gD, 0, 1, KENTOM); QuetDr("nha_khac.dwg"); Kt("DR ban ve khac: nho ca ten mau den, pin theo mau", O(gD, 0, 1).StartsWith("'" + KENTOM) && Ts17("DR_PIN").Length > 0, O(gD, 0, 1) + Ts17("DR_PIN"));
        GoDr(gD, 0, 1, new LoaiDen().Ten); QuetDr("nha_nua.dwg"); Kt("  ve lai den tu nhap so: khong nho mau cu", !O(gD, 0, 1).StartsWith("'" + KENTOM) && Ts17("DR_PIN") == "", O(gD, 0, 1) + Ts17("DR_PIN")); GoDr(gD, 0, 1, PHILIPS); QuetDr("dr.dwg");

        // ----- 12. phòng máy chưa rõ là giếng hay thang; câu đỏ của lệnh dừng; đèn đã vẽ bị sửa -----
        PhongDr gh = PhongThu(new MatBangMp { Ten = "T1" }, "Thang máy, buồng thang", false, 0, 0, 2.2, 2, null); gh.LyDoBo = "thang máy, buồng thang"; PhienDoRoi.DatQuet("dr.dwg", new List<PhongDr> { gh }, null); dr.MoLai(); Bom();
        Kt("DR phong ly do ghep: cot Loai hien Chua ro", O(gP, 0, 1).StartsWith("'Chưa rõ'"), O(gP, 0, 1));
        NutAq(dr, "Đề xuất thêm đèn").PerformClick(); Bom(); Hop(); Kt("  chua chon loai: khong de xuat den", gh.DeXuat.Count == 0, gh.DeXuat.Count.ToString());
        GoDr(gP, 0, 1, "Khoảng trống"); NutAq(dr, "Đề xuất thêm đèn").PerformClick(); Bom(); Hop(); Kt("  chon Khoang trong roi De xuat: co den", gh.LoaiTay == LoaiPhong.KhoangTrong && gh.DeXuat.Count > 0, gh.LoaiTay + " " + gh.DeXuat.Count);
        Action dung = delegate { Lenh.TT_DrTin = "Lệnh vừa rồi chưa chạy xong, số liệu giữ nguyên: thử."; dr.MoLai(); Bom(); };
        dung(); GoDr(gD, 0, 2, "175"); Kt("DR lenh dung giua chung roi sua o: het cau do", !tt.Text.Contains("Lệnh vừa rồi"), tt.Text);
        dung(); GoDr(gP, 0, 1, "Đường thoát nạn"); Kt("  roi sua loai phong: het cau do", !tt.Text.Contains("Lệnh vừa rồi"), tt.Text);
        dung(); NutAq(dr, "Đề xuất thêm đèn").PerformClick(); Bom(); Hop(); Kt("  roi bam De xuat: het cau do", !tt.Text.Contains("Lệnh vừa rồi"), tt.Text); Lenh.TT_DrTin = "";
        string cu = PhienDoRoi.ThuMucKq; PhienDoRoi.ThuMucKq = "|"; Lenh.DrDoi = 1; // tên thư mục sai: chặn hỏng thì ra lỗi, không ghi, không mở trình duyệt
        NutAq(dr, "Thuyết minh").PerformClick(); Bom(); h = Hop(); Kt("DR thuyet minh khi den da ve bi doi, xoa: chan, bao quet lai", h.Contains("bấm Quét bản vẽ"), h); Lenh.DrDoi = 0; PhienDoRoi.ThuMucKq = cu; GoDr(gD, 0, 2, "180"); QuetDr("dr.dwg");

        doc.Name = "khac.dwg"; dr.MoLai(); Bom(); n = gui.Count; Kt("DR sang ban ve khac: bao o dau", tt.Text.StartsWith("SỐ LIỆU CỦA BẢN VẼ KHÁC"), tt.Text);
        foreach (string s in new string[] { "Vẽ kết quả", "Thuyết minh", "Đề xuất thêm đèn" }) { NutAq(dr, s).PerformClick(); Bom(); h = Hop(); Kt("  " + s + " bi chan", h.Contains("bản vẽ khác") && gui.Count == n, h); }
        doc.Name = "dr.dwg"; cs.Close(); Bom();
        foreach (string mau in new string[] { "sang", "toi" })
        {
            GiaoDien.DatChuDe(mau); CuaSoTinhToan.Mo("17"); Bom(); cs = (Form)typeof(CuaSoTinhToan).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            dr = (TrangDoRoi)((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cs))["17"];
            QuetDr("dr.dwg"); GoDr(Fr<DataGridView>("gDen"), 0, 1, MPE_AT); NutAq(dr, "Đề xuất thêm đèn").PerformClick(); Bom(); PhienDoRoi.Phong[1].DeXuat.Clear(); dr.MoLai(); Bom();
            foreach (Size co in new Size[] { new Size(1280, 800), new Size(800, 500), new Size(1280, 800) }) { cs.Size = co; Bom(); SoiDr(cs, "17_" + mau + "_" + co.Width); }
            cs.Close(); Bom();
        }
    }

    /// Mở lần lượt mọi thẻ của hai bộ: chữ đọc được, nút không bị che, cột không bị cắt; ghi ảnh.
    static void SoiDr(Form cs, string ten)
    {
        HashSet<string> loi = new HashSet<string>(); TabControl t = Fr<TabControl>("theTrai"), p = Fr<TabControl>("thePhai");
        for (int i = 0; i < Math.Max(t.TabCount, p.TabCount); i++) { if (i < t.TabCount) t.SelectedIndex = i; if (i < p.TabCount) p.SelectedIndex = i; Bom(); Soi(cs, loi); Anh(cs, ten + "_" + i); }
        t.SelectedIndex = 0; if (p.TabCount > 0) p.SelectedIndex = 0; Bom();
        Kt("Nhin " + ten, loi.Count == 0, string.Join(" | ", loi.Take(12).ToArray()));
    }
}
