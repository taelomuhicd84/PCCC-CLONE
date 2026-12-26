// Trang 18 · Âm thanh còi, chuông, loa thật (TrangAmThanh) trong cửa sổ Tính toán thật, ngoài AutoCAD; khung thử ở ThuTrangTl.cs. Bản đồ dựng bằng BanDoAt, AnhMoPhong thật.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using TKPCCC;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.AmThanh;
using TKPCCC.TinhToan.MoPhong;
namespace TKPCCC
{
    public partial class Lenh
    {
        public static string TT_AtTin = "";                             // bản thật: LenhAt.cs, lệnh PCCC_TT_AMTHANH, PCCC_TT_AMTHANH_VE đặt
        public static bool TT_AtCungBanVe(Autodesk.AutoCAD.ApplicationServices.Document d)
        {
            if (LuuTenKhac) { PhienAmThanh.BanVe = d.Name; return true; }
            return !PhienAmThanh.KhacBanVe(d.Name);
        }
        public static int DoiCho;                                       // bản thật (VeAt.cs) đếm thiết bị đề xuất đã vẽ mà bị dời
        public static int TT_AtDoiCho(Autodesk.AutoCAD.ApplicationServices.Document d) { return DoiCho; }
    }
}
public static partial class ThuTrangTl
{
    static TrangAmThanh at;
    static T Fat<T>(string ten) { return (T)typeof(TrangAmThanh).GetField(ten, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(at); }

    /// Như lệnh PCCC_TT_AMTHANH. Văn phòng 10 × 8 m: một chuông giữa tường trên, một loa trần giữa phòng; phòng ngủ 6 × 5 không có gì; phòng hát 6 × 3 có chuông; hộp kỹ thuật bộ nhận vùng bỏ.
    static void QuetAt(string banVe)
    {
        MatBangMp mb = new MatBangMp { Ten = "T1" }; MatBangAm m = new MatBangAm { Ten = "T1" }; List<Vach> vach = new List<Vach>();
        Action<string, double, double, double, double, string> phong = delegate(string ten, double x, double y, double r, double c, string bo)
        {
            List<double[]> b = new List<double[]> { new double[] { x, y }, new double[] { x + r, y }, new double[] { x + r, y + c }, new double[] { x, y + c } };
            mb.Phong.Add(new PhongMp { Ten = ten, Bien = b, LyDoBo = bo });
            m.Phong.Add(new PhongAm { Ten = ten, Dt = r * c, X = x + r / 2, Y = y + c / 2, LyDoBo = bo });
            vach.Add(new Vach(LoaiVach.Tuong, false, b.Concat(b.Take(1)).ToArray()));
        };
        phong("Văn phòng", 0, 0, 10, 8, ""); phong("Phòng ngủ 1", 10, 0, 6, 5, ""); phong("Phòng hát VIP", 10, 5, 6, 3, ""); phong("KT", 16, 0, 1, 1, "hộp kỹ thuật");
        mb.Vach = new CoVach(vach);
        for (int i = 0; i < 4; i++) { LuoiDiem l = BanDoAt.Luoi(mb.Phong[i], mb.Vach); for (int k = 0; k < l.Trong.Length; k++) if (l.Trong[k]) m.Phong[i].Diem.Add(new double[] { l.X(k), l.Y(k) }); }
        m.Nguon.Add(new NguonAm { Ma = "BC_CHUONG", Khoa = "A1", X = 5, Y = 7.9, Phong = 0 });
        m.Nguon.Add(new NguonAm { Ma = "BC_CHUONG", Khoa = "A2", X = 13, Y = 7.9, Phong = 2 });
        m.Nguon.Add(new NguonAm { Ma = "BC_LOA_TRAN", Khoa = "A3", X = 5, Y = 4, Phong = 0 });
        PhienAmThanh.DatQuet(banVe, new List<MatBangAm> { m }); PhienAmThanh.CanGan.Add("Block nghi THU"); BanDoAt.Nap(new List<MatBangMp> { mb });
    }
    /// Hai mặt bằng cùng tên T2, mỗi cái một phòng 6 × 5: cái đầu chỉ có chuông, cái sau chỉ có loa.
    static void QuetAtBu(string banVe)
    {
        List<MatBangMp> mp = new List<MatBangMp>(); List<MatBangAm> am = new List<MatBangAm>();
        for (int i = 0; i < 2; i++)
        {
            List<double[]> b = new List<double[]> { new double[] { 0, 0 }, new double[] { 6, 0 }, new double[] { 6, 5 }, new double[] { 0, 5 } };
            MatBangMp mb = new MatBangMp { Ten = "T2", GocX = 40 * i, Vach = new CoVach(new List<Vach> { new Vach(LoaiVach.Tuong, false, b.Concat(b.Take(1)).ToArray()) }) }; mb.Phong.Add(new PhongMp { Ten = "Văn phòng", Bien = b }); mp.Add(mb);
            MatBangAm m = new MatBangAm { Ten = "T2", GocX = 40 * i }; m.Phong.Add(new PhongAm { Ten = "Văn phòng", Dt = 30, X = 3, Y = 2.5, Diem = BanDoAt.DiemDo(mb.Phong[0], mb.Vach) });
            m.Nguon.Add(new NguonAm { Ma = i == 0 ? "BC_CHUONG" : "BC_LOA_TRAN", Khoa = "B" + i, X = 3, Y = i == 0 ? 4.8 : 2.5, Phong = 0 }); am.Add(m);
        }
        PhienAmThanh.DatQuet(banVe, am); BanDoAt.Nap(mp);
    }
    static int HangP(DataGridView g, string ten) { return Hang(g, 0, "T1 · " + ten) >= 0 ? Hang(g, 0, "T1 · " + ten) : Hang(g, 0, ten); }

    static partial void ChayAt()
    {
        var doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument; List<string> gui = Autodesk.AutoCAD.ApplicationServices.Document.Gui;
        Lenh.LuuTenKhac = false; doc.Name = "at.dwg"; GiaoDien.DatChuDe("toi");
        CuaSoTinhToan.Mo("18"); Bom();
        Form cs = (Form)typeof(CuaSoTinhToan).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        at = (TrangAmThanh)((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cs))["18"];
        DataGridView gTb = Fat<DataGridView>("gTb"), gP = Fat<DataGridView>("gPhong"), gC = Fat<DataGridView>("gCai"), gT = (DataGridView)typeof(LuoiThamSo).GetField("g", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Fat<LuoiThamSo>("luoi"));
        TextBox tt = Fat<TextBox>("cau"); Label muc = Fat<Label>("mucKl"); TabControl trai = Fat<TabControl>("trai"), phai = Fat<TabControl>("phai"); string h; int n;

        // ----- 1. chưa quét -----
        Kt("AT chua quet: noi viec phai lam", muc.Text == "CHƯA CÓ SỐ LIỆU" && tt.Text.Contains("Quét bản vẽ"), muc.Text + tt.Text);
        n = gui.Count; foreach (string s in new string[] { "Vẽ kết quả", "Thuyết minh", "Đề xuất thêm thiết bị" }) { NutAq(at, s).PerformClick(); Bom(); h = Hop(); Kt("  " + s + " bi chan", h.Contains("Chưa có số liệu") && gui.Count == n, h); }
        NutAq(at, "Quét bản vẽ").PerformClick(); Bom(); Kt("  nut Quet: gui PCCC_TT_AMTHANH, cat cua so", gui[gui.Count - 1] == "PCCC_TT_AMTHANH" && !cs.Visible, gui[gui.Count - 1] + cs.Visible);

        // ----- 2. vừa quét: karaoke thiếu ồn nền ⇒ cam, chưa ra số; gõ vào thì ra số ngay -----
        QuetAt("at.dwg"); doc.Xong(false); Bom(); trai.SelectedIndex = 1; Bom(); int vp = HangP(gP, "Văn phòng"), ngu = HangP(gP, "Phòng ngủ 1"), hat = HangP(gP, "Phòng hát VIP"), kt = HangP(gP, "KT");
        Kt("AT quet xong: cua so hien lai, du 4 phong", cs.Visible && gP.Rows.Count == 4 && vp >= 0 && ngu >= 0 && hat >= 0 && kt >= 0, cs.Visible + " " + gP.Rows.Count);
        Kt("  luu y ke mau lay san cua ca hai ma", tt.Text.Contains("BC_CHUONG: lấy sẵn mẫu") && tt.Text.Contains("BC_LOA_TRAN: lấy sẵn mẫu"), tt.Text);
        Kt("  phong hat thieu on nen: cam, ke ten phong thieu, khong lo ma o", Cam(gP.Rows[hat].Cells[4]) && muc.Text == "CHƯA TÍNH ĐƯỢC" && !tt.Text.Contains("AT_"), O(gP, hat, 4) + tt.Text);
        Kt("  block nghi dung dau o tom tat; thieu on nen thi noi thieu gi, go o the nao", tt.Text.StartsWith("• Block nghi THU") && tt.Text.Contains("Thiếu ồn nền (dBA) của loại phòng") && tt.Text.Contains("thẻ Tham số") && tt.Text.Contains("thẻ Phòng"), tt.Text);
        Go(gP, hat, 4, "60"); Roi(gP, hat); Bom();
        // chuông 90 dB ở 1 m, cao 2,5; điểm xa nhất (0,125; 0,125) cao 1,5: r = √(4,875² + 7,775² + 1²) = 9,2313; 90 − 20·lg 9,2313 = 70,69 ⇒ 70,6
        // loa 90 dB 1 W, trần 3 m: r = √(4,875² + 3,875² + 1,5²) = 6,4056; 90 − 16,13 = 73,87 ⇒ 73,8
        Kt("AT go on nen 60: ra so, van phong Dat 70,6 (chuong), 73,8 (loa), nen xanh", O(gP, vp, 1).StartsWith("'Đạt 70,6'") && O(gP, vp, 2).StartsWith("'Đạt 73,8'") && gP.Rows[vp].Cells[1].Style.BackColor == Color.FromArgb(198, 239, 206), O(gP, vp, 1) + O(gP, vp, 2));
        Kt("  phong ngu khong co chuong: hong, noi vi sao; phong bo thi 'khong kiem'", O(gP, ngu, 1).StartsWith("'Không nghe'") && gP.Rows[ngu].Cells[1].ToolTipText.Contains("không nghe") && O(gP, kt, 1).StartsWith("'không kiểm'"), O(gP, ngu, 1) + O(gP, kt, 1));
        Kt("  ket luan KHONG DAT, dem phong theo he", muc.Text == "KHÔNG ĐẠT" && Fat<Label>("soHe").Text.Contains("Còi, chuông: 2/3"), muc.Text + Fat<Label>("soHe").Text);
        Kt("  the Ban do dong: chua dung ban do nao", Fat<List<BanDoMp>>("banDo").Count == 0, Fat<List<BanDoMp>>("banDo").Count.ToString());

        // ----- 3. bảng thiết bị: gõ số, ô sai đỏ, chọn mẫu -----
        trai.SelectedIndex = 0; Bom(); int ch = Hang(gTb, 0, "Chuông báo cháy"), lo = Hang(gTb, 7, "ở trần"); int luuY = PhienAmThanh.LuuY.Count;
        for (int c = 1; c < 9; c++) { gTb.CurrentCell = gTb.Rows[ch].Cells[c]; Bom(); } for (int c = 1; c < 9; c++) { gTb.CurrentCell = gTb.Rows[lo].Cells[c]; Bom(); }
        trai.SelectedIndex = 1; Bom(); for (int c = 1; c < 8; c++) { gP.CurrentCell = gP.Rows[vp].Cells[c]; Bom(); } trai.SelectedIndex = 0; Bom();
        Kt("AT bam luot qua moi o: khong thanh sua tay, luu y con", PhienAmThanh.LuuY.Count == luuY && !PhienAmThanh.Mb[0].Phong[0].DaSua && PhienAmThanh.Loai[0].Cao == "2,5" && PhienAmThanh.DamBaoLoai("BC_LOA_TRAN").Cao == "", luuY + " " + PhienAmThanh.LuuY.Count);
        Go(gTb, ch, 3, "85"); Roi(gTb, ch); Bom(); Kt("AT go chuong 85 dB: 65,6, mau ghi tu nhap", O(gP, vp, 1).StartsWith("'Đạt 65,6'") && O(gTb, ch, 2).StartsWith("'(tự nhập số)'"), O(gP, vp, 1) + O(gTb, ch, 2));
        Kt("  luu y 'lay san mau' cua ma do het hien, cua loa con", !PhienAmThanh.LuuY.Exists(s => s.StartsWith("BC_CHUONG:")) && PhienAmThanh.LuuY.Exists(s => s.StartsWith("BC_LOA_TRAN:")), string.Join("|", PhienAmThanh.LuuY.ToArray()));
        foreach (string s in new string[] { "chin muoi", "200", "85 m", "80 + 5" })
        {
            Go(gTb, ch, 3, s); Roi(gTb, ch); Bom(); Kt("AT go '" + s + "': do, giu chu, noi vi sao, khong ra so", O(gTb, ch, 3) == "'" + s + "' DO" && gTb.Rows[ch].Cells[3].ToolTipText.Length > 0 && muc.Text == "CHƯA TÍNH ĐƯỢC" && !O(gP, vp, 1).Contains("65,6"), O(gTb, ch, 3) + muc.Text + O(gP, vp, 1));
        }
        Anh(cs, "o_sai");
        n = gui.Count; NutAq(at, "Vẽ kết quả").PerformClick(); Bom(); h = Hop(); Kt("  Ve bi chan, ke o sai", h.Contains("Chưa đủ số liệu") && h.Contains("mức âm") && gui.Count == n, h);
        Go(gTb, ch, 3, ""); Roi(gTb, ch); Bom(); Kt("  xoa trong: cam", Cam(gTb.Rows[ch].Cells[3]), O(gTb, ch, 3));
        foreach (string[] c in new string[][] { new string[] { "4", "0,05" }, new string[] { "7", "cao" } }) { string cu = Convert.ToString(gTb.Rows[ch].Cells[int.Parse(c[0])].Value); Go(gTb, ch, int.Parse(c[0]), c[1]); Roi(gTb, ch); Bom(); Kt("  o " + gTb.Columns[int.Parse(c[0])].HeaderText + " go '" + c[1] + "': do", Do(gTb.Rows[ch].Cells[int.Parse(c[0])]), O(gTb, ch, int.Parse(c[0]))); Go(gTb, ch, int.Parse(c[0]), cu); Roi(gTb, ch); Bom(); }
        Go(gTb, lo, 5, "1; ba"); Roi(gTb, lo); Bom(); Kt("  nac loa '1; ba': do", Do(gTb.Rows[lo].Cells[5]), O(gTb, lo, 5)); Go(gTb, lo, 5, "1; 3; 6"); Roi(gTb, lo); Bom();
        gTb.Rows[ch].Cells[2].Value = "Horing Lih AH-0218"; Bom(); Kt("AT chon mau AH-0218: 93 dB, tinh lai 73,6", O(gTb, ch, 3) == "'93' khong mau" && O(gP, vp, 1).StartsWith("'Đạt 73,6'"), O(gTb, ch, 3) + O(gP, vp, 1));
        Kt("  loa khoa o khoang cach, chuong khoa o nac", gTb.Rows[lo].Cells[4].ReadOnly && gTb.Rows[ch].Cells[5].ReadOnly && !gTb.Rows[lo].Cells[5].ReadOnly, "");

        trai.SelectedIndex = 0; Bom(); KtLan("AT lan chuot cot Mau", gTb, 2, false); KtLan("AT lan chuot cot Gan", gTb, 8, false);
        trai.SelectedIndex = 1; Bom(); KtLan("AT lan chuot cot Loai phong", gP, 3, false);
        
        // ----- 4. bảng phòng: loại, ngủ, kiểm; ô kế đang mở thấy số mới -----
        trai.SelectedIndex = 1; Bom(); gP.Focus(); gP.CurrentCell = gP.Rows[vp].Cells[4]; Bom(); gP.Rows[vp].Cells[3].Value = "Kho"; Bom();
        Kt("AT doi loai phong thanh Kho: on nen 30 ca o dang mo, roi o khong ghi lai so cu", gP.IsCurrentCellInEditMode && gP.EditingControl.Text == "30", gP.IsCurrentCellInEditMode + O(gP, vp, 4)); Roi(gP, vp); Bom(); Kt("  khong thanh so go tay", PhienAmThanh.Mb[0].Phong[0].OnNen == "" && O(gP, vp, 4).StartsWith("'30'"), PhienAmThanh.Mb[0].Phong[0].OnNen + O(gP, vp, 4));
        gP.Rows[vp].Cells[5].Value = true; Bom(); Kt("  danh dau phong ngu: can 75, do cao 0,7", PhienAmThanh.Mb[0].Phong[0].Ngu == "Có" && O(gP, vp, 1).StartsWith("'Hỏng 73,"), O(gP, vp, 1)); gP.Rows[vp].Cells[5].Value = false; Bom(); Kt("  bo dau: ve tu dong", PhienAmThanh.Mb[0].Phong[0].Ngu == "" && O(gP, vp, 1).StartsWith("'Đạt 73,6'"), O(gP, vp, 1));
        gP.Rows[hat].Cells[7].Value = false; gP.Rows[kt].Cells[7].Value = true; Bom(); Kt("  bo kiem phong hat, bat kiem hop ky thuat", O(gP, hat, 1).StartsWith("'không kiểm'") && O(gP, kt, 1).StartsWith("'Không nghe"), O(gP, hat, 1) + O(gP, kt, 1)); gP.Rows[kt].Cells[7].Value = false; Bom();
        Kt("AT bo dau Kiem phong bi xep ngoai: ghi la da tu soat", PhienAmThanh.Mb[0].Phong[3].Kiem == "Không" && gP.Rows[kt].Cells[7].ToolTipText.Contains("tự soát") && PhienAmThanh.Tinh().So.GhiChu.Exists(x => x.Contains("KT (người dùng đã tự soát)")), PhienAmThanh.Mb[0].Phong[3].Kiem + gP.Rows[kt].Cells[7].ToolTipText);
        Go(gP, vp, 6, "3,4"); Roi(gP, vp); Bom(); Kt("  cao tran 3,4: het xam", PhienAmThanh.Mb[0].Phong[0].CaoTran == "3,4" && O(gP, vp, 6) == "'3,4' khong mau", O(gP, vp, 6));

        // ----- 5. quét lại cùng bản vẽ: mọi số sửa tay còn -----
        trai.SelectedIndex = 2; Bom(); int l1 = Hang(gC, 0, "L1"); Go(gC, l1, 4, "3"); Roi(gC, l1); Bom(); Kt("AT rieng loa L1 3 W: + 4,7 dB", O(gC, l1, 4) == "'3' khong mau" && PhienAmThanh.Mb[0].Nguon.Exists(g => g.CongSuat == "3"), O(gC, l1, 4)); string loa3 = O(gP, vp, 2);
        QuetAt("at.dwg"); at.MoLai(); Bom(); vp = HangP(gP, "Văn phòng"); hat = HangP(gP, "Phòng hát VIP"); l1 = Hang(gC, 0, "L1");
        Kt("AT quet lai: mau chuong, loai phong, on nen, cao tran, bo kiem, nac rieng deu con", O(gTb, ch, 3).StartsWith("'93'") && O(gP, vp, 3).StartsWith("'Kho'") && O(gP, hat, 4).StartsWith("'60'") && O(gP, vp, 6).StartsWith("'3,4'") && O(gP, hat, 1).StartsWith("'không kiểm'") && O(gC, l1, 4).StartsWith("'3'") && O(gP, vp, 2) == loa3,
            O(gTb, ch, 3) + O(gP, vp, 3) + O(gP, hat, 4) + O(gP, vp, 6) + O(gP, hat, 1) + O(gC, l1, 4) + O(gP, vp, 2) + loa3);
        gP.Rows[hat].Cells[7].Value = true; gP.Rows[vp].Cells[3].Value = "Tự: Văn phòng, hành lang, phụ trợ"; Bom(); Kt("  chon lai 'Tu:': het so tay", PhienAmThanh.Mb[0].Phong[0].Loai == "" && O(gP, vp, 4).StartsWith("'55'"), O(gP, vp, 3) + O(gP, vp, 4));

        // ----- 6. tham số: ô sai đỏ, tính lại ngay; mã đề xuất đổi thì lưới thiết bị có dòng của nó -----
        trai.SelectedIndex = 3; Bom(); GoTs(gT, "AT_DL_CUA", "hai chuc"); Kt("AT tham so sai: do, khong ra so", Do(HangTs(gT, "AT_DL_CUA").Cells[2]) && muc.Text == "CHƯA TÍNH ĐƯỢC", muc.Text); GoTs(gT, "AT_DL_CUA", ""); Kt("  xoa trong: tinh lai duoc", muc.Text == "KHÔNG ĐẠT", muc.Text + tt.Text);
        gT.CurrentCell = null; HangTs(gT, "AT_DX_COI").Cells[2].Value = "BC_COI_DEN"; Bom(); Kt("  doi ma de xuat: luoi thiet bi co them dong SL 0", Enumerable.Range(0, gTb.Rows.Count).Any(i => ((LoaiTbAm)gTb.Rows[i].Tag).Ma == "BC_COI_DEN" && O(gTb, i, 1).StartsWith("'0'")), gTb.Rows.Count.ToString()); HangTs(gT, "AT_DX_COI").Cells[2].Value = "BC_CHUONG"; Bom();

        // ----- 7. gõ liền nhiều ô: con trỏ ở lại lưới, thẻ kết quả đang xem giữ nguyên -----
        trai.SelectedIndex = 0; TabControl kqThe = (TabControl)Fat<LuoiKetQua>("luoiKq").Controls[0]; kqThe.SelectedIndex = 2; cs.Activate(); gTb.Focus(); Bom(); Go(gTb, ch, 3, "92"); gTb.CurrentCell = gTb.Rows[ch].Cells[4]; Bom(); kqThe = (TabControl)Fat<LuoiKetQua>("luoiKq").Controls[0];
        Kt("AT go xong mot o: con tro o lai luoi, o ke mo san, the ket qua giu nguyen", PhienAmThanh.DamBaoLoai("BC_CHUONG").Db == "92" && gTb.ContainsFocus && gTb.IsCurrentCellInEditMode && gTb.CurrentCell.ColumnIndex == 4 && kqThe.SelectedIndex == 2, gTb.ContainsFocus + " " + gTb.IsCurrentCellInEditMode + kqThe.SelectedIndex);
        Kt("  ten the ngan", string.Join("|", kqThe.TabPages.Cast<TabPage>().Skip(1).Select(p => p.Text).ToArray()) == "Thiết bị|Còi, chuông|Loa|Từng loa", string.Join("|", kqThe.TabPages.Cast<TabPage>().Select(p => p.Text).ToArray()));

        // ----- 8. bản đồ: mở thẻ mới dựng; đề xuất: có thiết bị mới, mở bản đồ, mọi phòng đạt -----
        FieldInfo anh = Fat<object>("khung").GetType().GetField("anh", BindingFlags.Instance | BindingFlags.NonPublic); Kt("AT ban do van chua dung", anh.GetValue(Fat<object>("khung")) == null, "da dung");
        phai.SelectedIndex = 1; Bom(); Bitmap a1 = (Bitmap)anh.GetValue(Fat<object>("khung")); Kt("AT mo the ban do: co anh, combo co ten mat bang", a1 != null && Convert.ToString(Fat<ComboBox>("cbMb").SelectedItem) == "T1", a1 == null ? "khong anh" : ""); phai.SelectedIndex = 0; Bom();
        NutAq(at, "Đề xuất thêm thiết bị").PerformClick(); Bom(); h = Hop(); ngu = HangP(gP, "Phòng ngủ 1");
        Kt("AT De xuat: hai he deu co tren ban ve nen lam ca hai, tu mo ban do, phong ngu dat", h == "khong hop thoai" && tt.Text.Contains("ĐỀ XUẤT CÒI, CHUÔNG: thêm") && tt.Text.Contains("ĐỀ XUẤT LOA: thêm") && phai.SelectedTab.Text == "Bản đồ màu" && O(gP, ngu, 1).StartsWith("'Đạt") && O(gP, ngu, 2).StartsWith("'Đạt"), h + tt.Text + O(gP, ngu, 1) + O(gP, ngu, 2));
        trai.SelectedIndex = 1; Bom(); Anh(cs, "de_xuat"); trai.SelectedIndex = 0; Bom();
        Kt("  noi ket qua da ke thiet bi de xuat chua co tren ban ve", tt.Text.Contains("thiết bị ĐỀ XUẤT chưa có trên bản vẽ"), tt.Text);
        Kt("  the Tung cai ghi 'de xuat'", Hang(gC, 5, "đề xuất") >= 0, gC.Rows.Count.ToString()); Bitmap a2 = (Bitmap)anh.GetValue(Fat<object>("khung")); Kt("  ban do dung lai", a2 != null && a2 != a1, "");
        MethodInfo ph = Fat<object>("khung").GetType().GetMethod("Phong", new Type[] { typeof(float) }); FieldInfo tl = Fat<object>("khung").GetType().GetField("tl", BindingFlags.Instance | BindingFlags.NonPublic); float t0 = (float)tl.GetValue(Fat<object>("khung"));
        NutAq(at, "+").PerformClick(); float t1 = (float)tl.GetValue(Fat<object>("khung")); NutAq(at, "Vừa khung").PerformClick(); Kt("  nut + phong to, Vua khung tra ve", ph != null && t1 > t0 * 1.3f && (float)tl.GetValue(Fat<object>("khung")) == t0, t0 + " " + t1);
        Fat<ComboBox>("cbHe").SelectedIndex = 1; Bom(); Kt("  chon he Loa: anh khac", anh.GetValue(Fat<object>("khung")) != a2, "");
        n = gui.Count; NutAq(at, "Vẽ kết quả").PerformClick(); Bom(); h = Hop(); Kt("AT Ve ket qua: gui PCCC_TT_AMTHANH_VE, cat cua so", gui.Count == n + 1 && gui[n] == "PCCC_TT_AMTHANH_VE" && !cs.Visible, h + gui[gui.Count - 1]); doc.Xong(true); Bom(); Kt("  huy: hien lai", cs.Visible, "");

        NutAq(at, "Vẽ kết quả").PerformClick(); Bom(); Hop(); Lenh.TT_AtTin = "Lệnh vừa rồi chưa chạy xong: 1 thiết bị đã được dời."; doc.Xong(false); Bom(); Kt("AT lenh Ve bi dung: ly do dung dau o tom tat khi cua so hien lai", tt.Text.StartsWith("• Lệnh vừa rồi chưa chạy xong: 1 thiết bị đã được dời."), tt.Text);
        NutAq(at, "Vẽ kết quả").PerformClick(); Bom(); Hop(); doc.Xong(false); Bom(); Kt("  lan sau chay xong: cau do het", !tt.Text.Contains("chưa chạy xong"), tt.Text);

        Lenh.DoiCho = 2; NutAq(at, "Thuyết minh").PerformClick(); Bom(); h = Hop(); Lenh.DoiCho = 0; Kt("AT Thuyet minh khi thiet bi de xuat da bi doi: chan, bao quet lai", h.Contains("2 thiết bị đề xuất") && h.Contains("Quét bản vẽ"), h);

        // ----- 9. nút ?; lần bấm đầu bỏ qua (luồng thử MTA, như trang 16) -----
        foreach (object[] m in new object[][] { new object[] { gTb, 0, null }, new object[] { gTb, 0, "r-at-tb" }, new object[] { gTb, 5, "r-at-tb-nac" }, new object[] { gP, 4, "r-at-phong-on" }, new object[] { gP, 1, "r-at-phong" }, new object[] { gC, 3, "r-at-tb-cao" } })
        {
            typeof(DataGridView).GetMethod("OnColumnHeaderMouseClick", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(m[0], new object[] { new DataGridViewCellMouseEventArgs((int)m[1], -1, 2, 2, new MouseEventArgs(MouseButtons.Left, 1, 2, 2, 0)) }); Bom();
            string neo = Convert.ToString(typeof(CuaSoTroGiup).GetField("neoCho", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null)); if (m[2] != null) Kt("AT bam tieu de cot " + ((DataGridView)m[0]).Columns[(int)m[1]].HeaderText + ": tro giup dung muc", neo == (string)m[2], neo);
        }
        ((Form)typeof(CuaSoTroGiup).GetField("khung", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null)).Close(); Bom(); Hop();

        // ----- 10. bản vẽ khác, lưu tên khác -----
        doc.Name = "khac.dwg"; at.MoLai(); Bom(); Kt("AT sang ban ve khac: bao", muc.Text == "BẢN VẼ KHÁC" && tt.Text.Contains("SỐ LIỆU CỦA BẢN VẼ KHÁC (at.dwg)"), muc.Text);
        foreach (string s in new string[] { "Vẽ kết quả", "Thuyết minh", "Đề xuất thêm thiết bị" }) { n = gui.Count; NutAq(at, s).PerformClick(); Bom(); h = Hop(); Kt("  " + s + " bi chan", h.Contains("quét từ bản vẽ khác") && gui.Count == n, h); }
        Lenh.LuuTenKhac = true; at.MoLai(); Bom(); Kt("AT luu ten khac: khong bao, theo ten moi", muc.Text != "BẢN VẼ KHÁC" && PhienAmThanh.BanVe == "khac.dwg", muc.Text); Lenh.LuuTenKhac = false;

        // ----- 10b. hai mặt bằng cùng tên tầng, mỗi cái một hệ: câu đề xuất nêu mặt bằng chưa xét -----
        QuetAtBu("khac.dwg"); at.MoLai(); Bom(); Fat<ComboBox>("cbDeXuat").SelectedIndex = 2; NutAq(at, "Đề xuất thêm thiết bị").PerformClick(); Bom(); h = Hop(); Fat<ComboBox>("cbDeXuat").SelectedIndex = 0;
        Kt("AT de xuat loa khi co mat bang bo kiem loa: neu ten, khong noi moi phong da du", tt.Text.Contains("các phòng được xét đã đủ") && tt.Text.Contains("CHƯA xét loa ở: T2 (mặt bằng chỉ có còi, chuông)") && !tt.Text.Contains("mọi phòng đã đủ"), h + tt.Text);

        // ----- 11. nhìn được: ba kiểu màu, hai cỡ, mọi thẻ hai bên -----
        QuetAt("khac.dwg"); at.MoLai(); NutAq(at, "Đề xuất thêm thiết bị").PerformClick(); Bom(); Hop();
        foreach (string mau in new string[] { "toi", "sang", "claude" })
        {
            cs.Close(); Bom(); GiaoDien.DatChuDe(mau); CuaSoTinhToan.Mo("18"); Bom(); cs = (Form)typeof(CuaSoTinhToan).GetField("the", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            at = (TrangAmThanh)((Dictionary<string, Control>)typeof(CuaSoTinhToan).GetField("daTao", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cs))["18"];
            foreach (bool nho in new bool[] { false, true })
            {
                if (nho) cs.Size = cs.MinimumSize; Bom(); trai = Fat<TabControl>("trai"); phai = Fat<TabControl>("phai"); HashSet<string> loi = new HashSet<string>();
                for (int i = 0; i < trai.TabCount; i++) { trai.SelectedIndex = i; if (!nho) phai.SelectedIndex = i % 2; Bom(); Soi(cs, loi); if (mau != "claude") Anh(cs, mau + (nho ? "_800" : "_1280") + "_" + i); }
                Kt("AT nhin duoc: " + mau + (nho ? " nho nhat, du 6 the" : ""), loi.Count == 0 && trai.TabCount == (nho ? 6 : 4), trai.TabCount + " the; " + string.Join(" | ", loi.Take(12).ToArray()));
            }
            cs.Size = new Size(1280, 800); Bom(); Kt("  mo rong lai: Ket qua, Ban do ve ben phai", trai.TabCount == 4 && phai.TabCount == 2, trai.TabCount + " " + phai.TabCount);
        }
        h = Hop(); Kt("AT khong hop thoai la", h == "khong hop thoai", h);
        cs.Close(); Bom(); GiaoDien.DatChuDe("toi");
    }
}
