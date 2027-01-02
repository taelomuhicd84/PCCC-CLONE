// DLL CHỈ CHO THỬ (thu_cad_tinh.ps1, accoreconsole): lệnh THU_TT_DUNG <ca> dựng bản vẽ thủy lực bằng mã (mm, INSUNITS 4) cho các ca 7.4 KE_HOACH_THUY_LUC,
// đặt file ghi đè tham số TKPCCC_TT_THAMSO = <TKPCCC_TT_DIR>\04_KIEM_THU_TINH\ca\<ca>.json và xoá phiên (mỗi ca bắt đầu sạch).
// Ca phụ: HOPTHOAI (thay nút Quét của hộp thoại), TRANGTHAI (in cờ phiên), KIEMSODO (đếm entity sơ đồ + x nhỏ nhất),
// SUAK (thay ô K thẻ Đầu phun (K): sửa K đầu ĐẦU TIÊN của phiên = 4 dạng lõi), KDAU (in vị trí, nguồn K, K của mọi đầu trong phiên),
// DAUMAT (bản vẽ đóng rồi mở lại: Document mới, UserData trống), DAUKHAC (DAUMAT + phiên của bản vẽ tên khác).
// SD2 (hai tầng đều có đầu phun: ca A thêm tủ; tầng 2 như TT1, ống chính DN65; không file ghi đè), LUUPA (lưu phương án từ kết quả đang có),
// AQ (125 thiết bị báo cháy của ví dụ tay phép tính 16 + tủ, đầu phun, một bản copy đè, một mã lạ), AQM (11 nút ấn trên bản vẽ theo mét mà INSUNITS = mm, một mã BC_ ngoài danh mục, một nút ấn lồng 5 tầng block), AQTEN (đổi tên tủ), AQTU (thay ô tham số tủ của trang 16),
// MAUKHOI (block + layer của người dùng để PCCC_MAUSODO chọn, thêm vào bản vẽ đang có), KIEMMAU (ký hiệu van, layer của sơ đồ bơm vừa vẽ), MAUCU (file mẫu do bản plugin trước dựng),
// HK (phép tính 13: hai phòng tường LINE hai mép, chữ tên phòng, lõi thang giữa phòng lớn), HKHAM (thêm tuyến ca tầng hầm người dùng tự vẽ, không xoá bản vẽ), KIEMHK (đếm theo dấu hk, hkphu),
// HKKEO, HKHO, HKGAN (kéo dài ống cùng miệng bất lợi 0,5 m; dời miệng đó khỏi ống 1,5 m; trả lại), HKNHAN (sửa tay nhãn đoạn đó thành 600x300), HKBANG (dời bảng),
// HKTL (tỉ lệ in 1/200), HKMOI (phiên trống như vừa mở lại AutoCAD), HKTEN1..3 (đổi tên hệ; 2: gõ thêm H chọn 850), HKKHAC (phiên thành của bản vẽ khác, có số gõ tay), HKFONT (tên phòng mã TCVN3, VNI), HKDAUBAO (hai thiết bị PCCC và một miệng của hệ HK-09 nằm trên ống HKHAM).
// HKHAMM (như HKHAM, bản vẽ theo mét), HKRONG<mm> (kéo Rong của HK_ONG đoạn số 1), HKTHAY, HKTRA (thay HK_CO bằng một block tĩnh gốc lệch; trả về mẫu), HKCU (quạt thành vòng tròn như bản vẽ cũ),
// HKPHONG (SCALE 1,5 lần HK_ONG đoạn số 1), HKTHAYQ (thay HK_QUAT bằng block tĩnh gốc lệch), HKTHAYTE (lấy đúng block đó thay HK_TE: phải bị từ chối), HKLA (block tĩnh lạ tên HK_CO), HKGOP (gộp mảnh hành lang vòng có nhánh vào giữa bằng Region thật, mọi thứ tự),
// HKKHOI (đếm block theo tên, tổng dài HK_ONG, khung của mọi co; m).
// HKCOPY, HKBOTEN, HKTHEM (sửa mặt bằng của HKTD), HKDUNG / HKTHOI (lượt tự động dừng như Esc ở hệ HK-T2-HL / thôi), HKGO, HKGOTEN, HKGOKHO (gõ Chiều dài ống ngoài, Tên vùng của hệ đang mở), HKTENTD, HKMOTD (gõ Tên hệ thành HK-T2-HL; chọn HK-T1-P ở hộp chọn hệ), HKRANH, HKQUATXA (kéo ranh vùng, kéo quạt), HKQUATT3<mm>, HKQUATT3X<mm> (kéo quạt hệ HK-T3-HL lên, sang phải chừng đó), HKQUEN (quên hệ nào do lượt tự động vẽ, như mở lại AutoCAD), KIEMHE (đếm theo tên hệ).
// HKTD (hai mặt bằng có tên cạnh nhau cho PCCC_TT_HK_TUDONG: tầng 1 một hội trường, tầng 2 hành lang vòng quanh hai phòng nhỏ; nhà 3 tầng).
// HKTD2 (ba mặt bằng TẦNG 1, TẦNG ĐIỂN HÌNH, TẦNG 3-15; đầu phun chỉ ở một phòng; phòng có hai chữ tên; chỗ để xe; chữ TCVN3).
// HKLO (năm mặt bằng cho PCCC_TT_HK_TUDONG: hai nhà chỉ có phòng nhỏ; kho 80 x 50 m có block cửa sổ; tầng hầm tên gõ VNI; hành lang và hội trường chung một hộp kỹ thuật), HKLOM (như HKLO, bản vẽ mét),
// KIEMLO (chỗ chữ KHÔNG HÚT KHÓI, số đo các kích thước, tên hệ), HKNHAP (nhập hệ K2 của kho vào K1 như hệ cũ sửa tay), HKSUALECH (gõ 900x400 vào nhãn đã dẫn ra ngoài của HK-T3-HL), HKMO_<tên hệ>.
// HKNGANG, HKNGANGC, HKNGANGN (hành lang vòng có hành lang ngang 2 m nối thẳng góc giữa hai khối phòng, cho PCCC_TT_HK_TUDONG; C: hai đầu hành lang ngang có cửa hai cánh; N: cửa cuốn chỉ vẽ một nét).
// MP (nền mô phỏng: HKCUA thêm đèn sự cố, block gán bằng PCCC_GAN lệch điểm chèn, đèn trong block lồng, đèn giữa tường), KIEMMP (quét, thiết bị, tia, vẽ hai lần, ảnh PNG),
// MP2 (hầm có lõi thang, hộp kín, cột, bàn, đèn lọt vào cột, MINSERT; dãy phòng chỉ một phòng có vùng, ranh có cung), KIEMMP2 (quét hai cửa sổ của MP2), KIEMMP3 (quét bản vẽ của ca HK, chưa có vùng),
// TA (phép tính 14: tầng 1 và tầng 2-10, buồng thang, khoang đệm, thang máy, hành lang), TASUA (sửa tay một ô cửa, như gõ ở trang), KIEMTA (in các hệ, dòng cửa, số đối tượng của sơ đồ),
// MPL (kiến trúc nằm trong một block, tuyến thoát nạn, chữ ghi dây vẽ rời chạy dọc hành lang), KIEMMPL (quét, in phòng), MPL2, KIEMMPL2 (chín nhà cách nhau 100 m: tên phòng kèm zone, kích thước, font VNI; ống trên layer có chữ TUONG; kiến trúc vẽ rời có khung tên; thang ngoài mọi vùng; vách trượt một nét; tam cấp, thang hai vế có vách giữa; vùng người dùng vẽ quanh thang; tường không tô sát bậc thang; vùng gồm hành lang và thang hở),
// MPTHAT (bản vẽ đang mở: quét cửa sổ TKPCCC_MP_HOP, một nguồn giả lập giữa mỗi phòng, vẽ và xuất ảnh vào TKPCCC_MP_PNG).
// DR (phép tính 17: tầng 1 hành lang, hai phòng, WC trong phòng; tầng 2 sảnh thông hành lang qua ô trống), KIEMDR (phòng của phiên, đếm đèn, bản đồ, bảng trên bản vẽ), DRANH (ghi PNG từng bản đồ vào TKPCCC_MP_PNG),
// TG, TGM (phép tính 15: mặt bằng HK + hai polyline kín 10 x 8 m, 5 x 4 m có chữ tên + hai polyline 4 x 3 m không tên; TGM theo mét), TGNFPA (mở thẻ NFPA 204), TGSAI, TGDUNG (gõ sai, gõ lại ô khoảng cách hai cửa của thẻ bằng áp suất, về thẻ đó), TGKHAC (phiên thành của bản vẽ khác), TGTEN (gõ tay tên khu vực), KIEMTG (đếm bảng, hình theo dấu thonggio).
// AQTAY (thay lưới thiết bị của trang 16: đầu nhiệt sửa tay 59 thành 65, thêm một dòng), KIEMAQ (bảng ắc quy trên bản vẽ).
// DN (phép tính 19: sơ đồ một sợi ca\19_so_do_mau.txt, chữ .VnArialH, MText đổi font giữa dòng, thuộc tính, lộ EX trong block lồng xoay và phóng to, chữ rác trên layer đóng băng, layer tắt, đối tượng ẩn),
// DN2 (như DN: dây là polyline kiểu cũ, cỡ cáp ghi bằng MLEADER), DNSO (cách lắp, cách xếp của bảng mẫu), DNTUYEN, DNDOAN (tuyến 30 + 20 m; thêm đoạn 20 m), DNCHON (lộ EX đang chọn trên trang), DNKHAC, DNTRA (phiên thành của bản vẽ khác; trả lại), DNDU (gõ đủ chiều dài),
// KIEMDN (so lộ của phiên với DocSoDoDien đọc thẳng file mẫu), KIEMDNB (bảng trên bản vẽ so với XuatDien.Bang).
// Biên dịch: acdbmgd + accoremgd + TKPCCC.Cad.dll (PhienThuyLuc). Không nằm trong glob build.bat (04_KIEM_THU_TINH không có thư mục cad/).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.AcQuy;
using TKPCCC.TinhToan.DoRoi;
using TKPCCC.TinhToan.AmThanh;
using TKPCCC.TinhToan.Dien;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.MoPhong;
using TKPCCC.TinhToan.TangAp;
using TKPCCC.TinhToan.ThongGio;
using TKPCCC.TinhToan.ThuyLuc;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

[assembly: CommandClass(typeof(TKPCCC.ThuTinh.ThuCadTinh))]
namespace TKPCCC.ThuTinh
{
    public class ThuCadTinh
    {
        const string APP = "TKPCCC_TT";
        Database db; Transaction tr; BlockTableRecord ms;
        string zDau;   // ca C2: XData "z=<zDau>" trên mọi đầu phun; null = không gắn

        [CommandMethod("THU_TT_DUNG")]
        public void Dung()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            PromptResult r = ed.GetString("\nCa: ");
            if (r.Status != PromptStatus.OK) return;
            string ca = r.StringResult.Trim().ToUpperInvariant();
            try
            {
                if (ca == "HOPTHOAI") { HopThoai(ed); return; }
                if (ca == "SUAK")
                {
                    if (PhienThuyLuc.DuLieu == null || PhienThuyLuc.DuLieu.Dau.Count == 0) { ed.WriteMessage("\n[THU] LOI SUAK: chua co dau phun trong phien"); return; }
                    string h0 = PhienThuyLuc.DuLieu.Dau[0].Handle, ng = PhienThuyLuc.DuLieu.Dau[0].NguonK;
                    PhienThuyLuc.SuaK(new List<string> { h0 }, 4.0);
                    ed.WriteMessage("\n[THU] SUAK h=" + h0 + " nguon_cu=" + ng + " knhap=" + PhienThuyLuc.KNhap.Count);
                    return;
                }
                if (ca == "KDAU")
                {
                    if (PhienThuyLuc.DuLieu != null)
                        foreach (DauTho d in PhienThuyLuc.DuLieu.Dau)
                            ed.WriteMessage(string.Format(CultureInfo.InvariantCulture, "\n[THU] KDAU o={0:0.0},{1:0.0} nguon={2} k={3:F6}", d.X, d.Y, d.NguonK == "" ? "mac_dinh" : d.NguonK, d.K));
                    return;
                }
                if (ca == "NDKHONG") { PhienThuyLuc.DatNhan("K:ZZ_DAU", "khong"); return; }
                if (ca == "LUUPA") { PhienThuyLuc.LuuPhuongAn(""); return; }
                if (ca == "NDIN") { InNhanDang(ed); return; }
                if (ca == "TRANGTHAI")
                {
                    ed.WriteMessage("\n[THU] TRANGTHAI TuHopThoai=" + PhienThuyLuc.TuHopThoai + " tang_nhap=" + PhienThuyLuc.TangNhap.Count + " dang_chon=" + PhienThuyLuc.TangDangChon
                        + " knhap=" + PhienThuyLuc.KNhap.Count + " k_sai=" + (PhienThuyLuc.DuLieu == null ? 0 : PhienThuyLuc.DuLieu.SoKSai) + " ban_ve=" + Path.GetFileName(PhienThuyLuc.BanVe));
                    return;
                }
                if (ca == "DAUMAT" || ca == "DAUKHAC")
                {
                    doc.UserData.Remove("TKPCCC_TT_PHIEN");
                    if (ca == "DAUKHAC") PhienThuyLuc.BanVe = "khac.dwg";
                    ed.WriteMessage("\n[THU] " + ca + " ok");
                    return;
                }
                db = doc.Database;
                if (ca == "GCEP")
                {
                    // Dọn bộ nhớ .NET liên tục ở luồng khác: đối tượng AutoCAD mà mã quên Dispose bị huỷ ngay giữa lệnh, lỗi "sập lúc có lúc không" lộ ra trong vài lượt (25/12)
                    System.Threading.Thread gt = new System.Threading.Thread(delegate() { while (true) { GC.Collect(); GC.WaitForPendingFinalizers(); System.Threading.Thread.Sleep(1); } });
                    gt.IsBackground = true; gt.Start(); return;
                }
                if (ca == "KIEMSODO") { KiemSoDo(ed); return; }
                if (ca == "KIEMAQ") { KiemAcQuy(ed); return; }
                if (ca == "KIEMDN") { KiemDien(ed); return; }
                if (ca == "KIEMDNB") { KiemBangDien(ed); return; }
                if (ca == "DNCHON") { PhienDien.LoDangDo = "EX"; return; }
                if (ca == "DNKHAC" || ca == "DNTRA") { PhienDien.BanVe = ca == "DNTRA" ? doc.Name : "khac.dwg"; PhienDien.DauBanVe = "khac"; return; }
                if (ca == "DNSO") { NhapDien("DN_CACH", "B2"); NhapDien("DN_NHOM", "THANG"); return; }
                if (ca == "DNTUYEN" || ca == "DNDOAN") { TuyenDien(ca == "DNDOAN"); return; }
                if (ca == "DNDU")
                {
                    foreach (LoDien l in PhienDien.Lo) PhienDien.DatChieuDai(l["DEN"], l["DEN"] == "TD-UT" ? 200 : l["DEN"] == "EX" || l["DEN"].StartsWith("ĐÈN") ? 250 : l["DEN"].StartsWith("TỦ") ? 30 : 50, false);
                    LoDien u = PhienDien.Lo.Find(delegate(LoDien l) { return l["DEN"].StartsWith("TỦ"); });
                    if (u != null) { u["CACH"] = "E"; u.Tay.Add("CACH"); } // 1600 A: bảng B2 hết cỡ
                    return;
                }
                if (ca == "MAUKHOI") { MauKhoi(); return; }
                if (ca == "KIEMMAU") { KiemMau(ed); return; }
                if (ca == "MAUCU") { MauCu(ed); return; }
                if (ca == "KIEMHK") { KiemHk(ed); return; }
                if (ca == "HKHAM" || ca == "HKKEO" || ca == "HKHO" || ca == "HKGAN" || ca == "HKNHAN" || ca == "HKBANG" || ca == "HKFONT" || ca == "HKDAUBAO" || ca == "HKHAMM" || ca.StartsWith("HKRONG") || ca == "HKPHONG" || ca == "HKLA" || ca == "HKTRA" || ca == "HKCU") { SuaHk(ed, ca); return; }
                if (ca == "HKTHAY") { ThayCoHk(ed, "HK_CO", "CO_CUA_TOI"); return; }
                if (ca == "HKTHAYQ" || ca == "HKTHAYTE") { ThayCoHk(ed, ca == "HKTHAYQ" ? "HK_QUAT" : "HK_TE", "QUAT_CUA_TOI"); return; }
                if (ca == "HKGOP") { GopHk(ed); return; }
                if (ca == "KIEMLO" || ca == "HKNHAP" || ca == "HKSUALECH") { KiemLo(ed, ca); return; }
                if (ca.StartsWith("HKMO_")) { TKPCCC.Lenh.TT_HkMoHe(ca.Substring(5)); return; }
                if (ca == "HKKHOI") { KhoiHk13(ed); return; }
                if (ca == "HKMOI") { XoaPhienHk(); return; }
                if (ca == "KIEMMP") { KiemMp(doc); return; }
                if (ca == "KIEMMP2") { KiemMp2(doc); return; }
                if (ca == "KIEMMP3") { QuetMp(doc, new double[] { -2000, -2000, 29000, 13000 }, s => s == "DEN_SUCO"); return; }
                if (ca == "KIEMMPL2") { for (int i = 1; i < 10; i++) { ed.WriteMessage("\n[THU] MPNHA " + i); MatBangMp mb = QuetMp(doc, new double[] { 100000 * i - 5000, -6000, 100000 * i + 26000, 16000 }, x => false)[0]; if (i == 6) TiaBac(ed, mb); if (i > 6 && i < 9) TiaTuong(ed, mb, i); } return; }
                if (ca == "KIEMMPL") { QuetMp(doc, new double[] { -2000, -5000, 25000, 12000 }, s => s == "DEN_SUCO"); return; }
                if (ca == "MPTHAT") { MpThat(doc); return; }
                if (ca == "KIEMTA") { KiemTa(ed); return; }
                if (ca == "TASUA") { PhienTangAp.He[0].Cua[0].Cao = "2,2"; return; }
                if (ca == "KIEMDR") { KiemDr(doc); return; }
                if (ca == "DRANH") { AnhDr(); return; }
                if (ca == "DRSUA" || ca == "DRBANG" || ca == "DRXOA") { SuaDr(doc.Database, ca == "DRBANG", ca == "DRXOA"); return; }
                if (ca.StartsWith("KIEMAT")) { KiemAt(doc, ca.Substring(6)); return; }
                if (ca == "KIEMHE") { KiemHe(ed); return; }
                if (ca == "HKCOPY" || ca == "HKBOTEN" || ca == "HKTHEM") { SuaMatBang(ca); return; }
                if (ca == "HKDUNG" || ca == "HKTHOI") { typeof(TKPCCC.Lenh).GetField("ttHkThuDung", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, ca == "HKDUNG" ? "HK-T2-HL" : ""); return; }
                if (ca == "HKGO") { NhapHk("HK_LX", "30"); return; }
                if (ca == "HKGOTEN") { ThamSo t = Hk.Tim(PhienHutKhoi.Vung[0].Ts, "HK_VTEN"); t.GiaTri = "PHÒNG NGỦ LỚN"; t.Nguon = NguonSo.Nhap; return; }
                if (ca == "HKGOKHO") { ThamSo t = Hk.Tim(PhienHutKhoi.Vung[0].Ts, "HK_VTEN"); t.GiaTri = "KHO"; t.Nguon = NguonSo.Nhap; return; }
                if (ca == "HKQUEN") { ((IDictionary)typeof(TKPCCC.Lenh).GetField("ttHkQuatMay", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null)).Clear(); TKPCCC.Lenh.TT_HkHeTd = new List<TomTatHe>(); return; }
                if (ca == "HKRANH" || ca == "HKQUATXA") { KeoHk(ca == "HKRANH"); return; }
                if (ca.StartsWith("HKQUATT3")) { bool nga = ca[8] == 'X'; int xa = int.Parse(ca.Substring(nga ? 9 : 8)); KeoHk(false, "HK-T3-HL", nga ? 0 : xa, nga ? xa : 0); return; }
                if (ca == "HKTL") { NhapHk("HK_TL", "200"); return; }
                if (ca == "HKMIENG") { foreach (VungHk v in PhienHutKhoi.Vung) { ThamSo a = Hk.Tim(v.Ts, "HK_VAM"); a.GiaTri = ""; a.Nguon = NguonSo.Nhap; } return; } // kho chia theo 5.000 m³/h một miệng cho có dãy miệng
                if (ca == "HKTENTD") { NhapHk("HK_TEN", "HK-T2-HL"); return; }
                if (ca == "HKMOTD") { TKPCCC.Lenh.TT_HkMoHe("HK-T1-P"); ed.WriteMessage("\n[THU] MOHE " + string.Join(" ", PhienHutKhoi.Tinh().Loi.ToArray())); return; }
                if (ca.StartsWith("HKTEN")) { NhapHk("HK_TEN", "HK-0" + ca[5]); if (ca == "HKTEN2") NhapHk("HK_H", "850"); return; }
                if (ca == "HKKHAC") { NhapHk("HK_H", "650"); PhienHutKhoi.BanVe = "khac.dwg"; PhienHutKhoi.DauBanVe = "khac"; return; }
                if (ca == "KIEMTG") { KiemTg(ed); return; }
                if (ca == "TGNFPA") { PhienThongGio.Cach = PhienThongGio.NFPA; return; }
                if (ca == "TGSAI" || ca == "TGDUNG") { PhienThongGio.Cach = PhienThongGio.AP_SUAT; PhienThongGio.Sua(PhienThongGio.Tim(PhienThongGio.AP_SUAT, "TGA_H"), ca == "TGSAI" ? "abc" : "4,4"); return; }
                if (ca == "TGTEN") { PhienThongGio.Sua(PhienThongGio.Tim(PhienThongGio.AP_SUAT, "TGA_TEN"), "Kho tạm"); return; }
                if (ca == "TGKHAC") { PhienThongGio.BanVe = "khac.dwg"; PhienThongGio.DauBanVe = "khac"; return; }
                if (ca == "AQTAY")
                {
                    PhienAcQuy.Tb.Find(delegate(TbAcQuy t) { return t.Ma == "BC_NHIET"; }).Sl = "65";
                    TbAcQuy them = new TbAcQuy(); them.Ten = "Bộ quay số"; them.Sl = "1"; them.Iq = "10000"; them.Ia = "100"; PhienAcQuy.Tb.Add(them);
                    return;
                }
                if (ca == "AQTU")
                {
                    string[] gt = { "AQ_IQ_TU", "100", "AQ_IA_TU", "100", "AQ_C_CHON", "9" };
                    for (int i = 0; i < gt.Length; i += 2) PhienAcQuy.Tim(PhienAcQuy.DamBaoThamSo(), gt[i]).GiaTri = gt[i + 1];
                    return;
                }
                if (ca == "AQTEN") { PhienAcQuy.Tim(PhienAcQuy.DamBaoThamSo(), "AQ_TEN").GiaTri = "Tủ 2"; PhienAcQuy.Tim(PhienAcQuy.Ts, "AQ_C_CHON").GiaTri = "1"; return; }
                string fileCa = ca == "A" ? "A" : ca.StartsWith("B") ? "B" : ca == "C2" ? "C2" : "C";
                zDau = null;
                string goc = Environment.GetEnvironmentVariable("TKPCCC_TT_DIR") ?? "";
                Environment.SetEnvironmentVariable(PhienThuyLuc.BIEN_THAM_SO, Path.Combine(goc, "04_KIEM_THU_TINH", "ca", fileCa + ".json"));
                XoaPhien();
                db.Insunits = UnitsValue.Millimeters;
                using (tr = db.TransactionManager.StartTransaction())
                {
                    BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                    ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                    foreach (ObjectId id in ms) { Entity e = (Entity)tr.GetObject(id, OpenMode.ForWrite); e.Erase(); }
                    DamBaoApp();
                    switch (ca)
                    {
                        case "A": CaA(); break;
                        case "B": CaB(false, false); break;
                        case "B2": CaB(true, false); break;
                        case "B3": CaB(false, true); break;
                        case "C1": Tt1(0, true); break;
                        case "C": CaC(); break;
                        case "C2": zDau = "0"; CaC(); break;
                        case "D": CaD(); break;
                        case "SD2": Environment.SetEnvironmentVariable(PhienThuyLuc.BIEN_THAM_SO, null); CaA(); ChenKhoi("HVT_TU", 5500, 500); foreach (int h in new int[] { -1, 1 }) Chuoi(100000, 0, 0, h, new double[] { 1500, 3000 }, new int[] { 25, 25 }); Ong(100000, 0, 110000, 0, 65); OngDung(110000, 0, "OD1", 65); OngDung(0, 0, "OD1", 65); break;
                        case "K": CaK(); break;
                        case "KM": CaK(); CaKm(); break;
                        case "ND": CaNd(); break;
                        case "NDB": CaNdb(); break;
                        case "AQ": CaAcQuy(); break;
                        case "AQM": CaAcQuyMet(); break;
                        case "DN": case "DN2": CaDien(ca == "DN2"); break;
                        case "HK": CaHk(); break;
                        case "TG": case "TGM": CaTg(ca == "TGM"); break;
                        case "HKVONG": VongHk(); break;
                        case "HKTD": TuDongHk(); break;
                        case "HKTD2": TuDongHk2(); break;
                        case "HKLO": case "HKLOM": LoHk(ca == "HKLOM"); break;
                        case "HKNGANG": NgangHk(false); break;
                        case "HKCUA": CuaHk(); break;
                        case "MP": CuaHk(); TbMpThu(); break;
                        case "MP2": MpThu2(); break;
                        case "MPL": MpLoc(); break;
                        case "MPL2": MpLoc2(); break;
                        case "MPX": NhaXline(); break;
                        case "TA": CaTa(true); break;
                        case "TAK": CaTa(false); break;
                        case "DR": CaDr(); break;
                        case "DR2": CaDr(); NhaBDr(); break;
                        case "AT": CaAt(); break;
                        case "ATU": CaAt(); AnAt(); break;
                        case "AT2": CaAt(); HaiMatBangAt(); break;
                        case "HKNGANGC": NgangHk(true); break;
                        case "HKNGANGN": NgangHk(false); foreach (int y in new int[] { 2100, 6900 }) { Line l = new Line(new Point3d(9000, y, 0), new Point3d(11000, y, 0)); l.Layer = "0"; Them(l); } break;
                        default: ed.WriteMessage("\n[THU] khong co ca " + ca); return;
                    }
                    tr.Commit();
                }
                if (ca == "AQM" || ca == "TGM") db.UpdateExt(true); // khổ bản vẽ là căn cứ đoán đơn vị (Lenh.KiemDonVi)
                ed.WriteMessage("\n[THU] DUNG " + ca + " thamso=" + fileCa + ".json");
            }
            catch (System.Exception ex) { ed.WriteMessage("\n[THU] LOI " + ca + ": " + ex.Message); }
        }

        static void XoaPhien()
        {
            PhienThuyLuc.DuLieu = null; PhienThuyLuc.Mang = null; PhienThuyLuc.KetQua = null; PhienThuyLuc.DauVao = null; PhienThuyLuc.MoHinh = null;
            PhienThuyLuc.DsThamSo = null; PhienThuyLuc.BanVe = ""; PhienThuyLuc.TangNhap.Clear(); PhienThuyLuc.PhuongAn.Clear();
            PhienThuyLuc.VeBom = new List<DoanVeBom>(); PhienThuyLuc.HangOng = new Dictionary<int, HangB2>();
            PhienThuyLuc.KNhap.Clear(); PhienThuyLuc.DnNhap.Clear(); PhienThuyLuc.DauBanVe = "";
            PhienThuyLuc.TuHopThoai = false; PhienThuyLuc.TangDangChon = -1; PhienThuyLuc.Nhan.Clear();
            PhienAcQuy.Tb.Clear(); PhienAcQuy.Ts.Clear(); PhienAcQuy.BanVe = "";
            PhienDoRoi.Phong.Clear(); PhienDoRoi.Den.Clear(); PhienDoRoi.Ts.Clear(); PhienDoRoi.BanVe = "";
            PhienAmThanh.Mb.Clear(); PhienAmThanh.Loai.Clear(); PhienAmThanh.Ts.Clear(); PhienAmThanh.BanVe = "";
            PhienDien.Lo.Clear(); PhienDien.Ts.Clear(); PhienDien.BanVe = ""; PhienDien.LoDangDo = "";
            XoaPhienHk();
            PhienThongGio.Cach = PhienThongGio.AP_SUAT; PhienThongGio.BanVe = ""; PhienThongGio.DauBanVe = ""; PhienThongGio.LuuY.Clear(); Lenh.TT_TgTam[0] = Lenh.TT_TgTam[1] = "";
            foreach (int c in new int[] { PhienThongGio.AP_SUAT, PhienThongGio.NFPA }) foreach (ThamSo o in new List<ThamSo>(PhienThongGio.Ts(c))) PhienThongGio.Sua(o, "");
        }

        // ---------------- phép tính 15 thông gió tự nhiên ----------------

        void CaTg(bool met)
        {
            CaHk();
            Them(KhungHk(5000, -8000, 10000, 8000)); ChuHk(2000, -8000, "SẢNH THÔNG TẦNG", 300);
            Them(KhungHk(14500, -10000, 5000, 4000)); ChuHk(13000, -10000, "HÀNH LANG", 300);
            Them(KhungHk(32000, -10500, 4000, 3000)); Them(KhungHk(38000, -10500, 4000, 3000));
            if (!met) return;
            foreach (ObjectId id in ms) { Entity e = (Entity)tr.GetObject(id, OpenMode.ForWrite); if (!e.IsErased) e.TransformBy(Matrix3d.Scaling(0.001, Point3d.Origin)); }
            db.Insunits = UnitsValue.Meters;
        }

        /// Một dòng cho mỗi dấu thonggio: bảng và hình, để so chỗ đặt, cỡ chữ; dòng cuối là số đối tượng của cả model space.
        void KiemTg(Editor ed)
        {
            using (tr = db.TransactionManager.StartTransaction())
            {
                SortedDictionary<string, List<Entity>> nhom = new SortedDictionary<string, List<Entity>>(StringComparer.Ordinal); int tong = 0;
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead); tong++;
                    using (ResultBuffer rb = e.GetXDataForApplication(APP))
                    {
                        if (rb == null) continue;
                        foreach (TypedValue v in rb)
                        {
                            string s = v.Value as string; if (s == null || !s.StartsWith("thonggio=")) continue;
                            if (!nhom.ContainsKey(s)) nhom[s] = new List<Entity>();
                            nhom[s].Add(e);
                        }
                    }
                }
                foreach (KeyValuePair<string, List<Entity>> n in nhom)
                {
                    Table t = null; int hinh = 0, bang = 0; double chu = double.MaxValue, trai = double.MaxValue, tren = double.MinValue; bool lopDung = true;
                    foreach (Entity e in n.Value)
                    {
                        if (e is Table) { t = (Table)e; bang++; continue; }
                        hinh++; lopDung &= e.Layer.StartsWith("PCCC_TT_TG_");
                        DBText c = e as DBText; if (c != null) chu = Math.Min(chu, c.Height);
                        trai = Math.Min(trai, e.GeometricExtents.MinPoint.X); tren = Math.Max(tren, e.GeometricExtents.MaxPoint.Y);
                    }
                    if (t == null) { ed.WriteMessage("\n[THU] LOI KIEMTG: co hinh, khong co bang " + n.Key); continue; }
                    Extents3d x = t.GeometricExtents; int hong = 0;
                    for (int r = 0; r < t.Rows.Count; r++) for (int c = 0; c < t.Columns.Count; c++) if (t.Cells[r, c].TextString.Contains("##")) hong++;
                    ed.WriteMessage(string.Format(CultureInfo.InvariantCulture, "\n[THU] KIEMTG bang={0} dong={1} x={2:0.##} tren={3:0.##} cao={4:0.###} lop={5} hinh={6} cach_cao={7:0.#} lech_cao={8:0.#} chu={9:0.###} lop_hinh={10} hong={11} {12}",
                        bang, t.Rows.Count, x.MinPoint.X, x.MaxPoint.Y, t.Cells[2, 0].TextHeight, t.Layer, hinh, (trai - x.MaxPoint.X) / t.Cells[2, 0].TextHeight, (tren - x.MaxPoint.Y) / t.Cells[2, 0].TextHeight, chu, lopDung ? 1 : 0, hong, n.Key));
                }
                ed.WriteMessage("\n[THU] KIEMTGTONG " + tong);
                tr.Commit();
            }
        }

        // ---------------- phép tính 19 sụt áp, thiết bị đóng cắt ----------------

        static void NhapDien(string ma, string gt) { ThamSo t = PhienDien.Tim(PhienDien.DamBaoThamSo(), ma); t.GiaTri = gt; t.Nguon = NguonSo.Nhap; }

        static List<string[]> SoDoMau()
        {
            List<string[]> ds = new List<string[]>();
            foreach (string d in File.ReadAllLines(Path.Combine(TimDuLieu.ThuMucGoc(), "04_KIEM_THU_TINH", "ca", "19_so_do_mau.txt"), Encoding.UTF8))
                if (d.StartsWith("C\t") || d.StartsWith("N\t")) ds.Add(d.Split('\t'));
            return ds;
        }
        static double D(string s) { return double.Parse(s, CultureInfo.InvariantCulture); }

        DBText ChuVe(string chu, double x, double y, double cao, double goc, ObjectId kieu)
        {
            DBText t = new DBText();
            t.SetDatabaseDefaults(db); t.TextStyleId = kieu; t.Height = cao; t.Rotation = goc * Math.PI / 180; t.TextString = chu; t.Layer = "0";
            t.Justify = AttachmentPoint.MiddleCenter; t.AlignmentPoint = new Point3d(x, y, 0); t.AdjustAlignment(db);
            return t;
        }
        void ThemVao(BlockTableRecord b, Entity e) { b.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); }
        BlockTableRecord KhoiTrong(string ten)
        {
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite);
            BlockTableRecord b = new BlockTableRecord(); b.Name = ten; bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
            return b;
        }

        void CaDien(bool cu)
        {
            string duoi = cu ? "_2" : "";
            TextStyleTable tst = (TextStyleTable)tr.GetObject(db.TextStyleTableId, OpenMode.ForWrite);
            TextStyleTableRecord st = new TextStyleTableRecord();
            st.Name = "DN_VNH" + duoi; st.Font = new Autodesk.AutoCAD.GraphicsInterface.FontDescriptor(".VnArialH", false, false, 0, 0);
            ObjectId kieu = tst.Add(st); tr.AddNewlyCreatedDBObject(st, true);

            // lộ EX nằm trong DN_TRONG (xoay 30°, nhỏ 1/2) trong DN_NGOAI (xoay 60°, to gấp 4): hình trong block là ảnh ngược của phép biến đổi chung
            Matrix3d trong = Matrix3d.Displacement(new Vector3d(70, -20, 0)) * Matrix3d.Rotation(Math.PI / 6, Vector3d.ZAxis, Point3d.Origin) * Matrix3d.Scaling(0.5, Point3d.Origin);
            Matrix3d ngoai = Matrix3d.Displacement(new Vector3d(300, 90, 0)) * Matrix3d.Rotation(Math.PI / 3, Vector3d.ZAxis, Point3d.Origin) * Matrix3d.Scaling(4, Point3d.Origin), nguoc = (ngoai * trong).Inverse();
            BlockTableRecord k1 = KhoiTrong("DN_TRONG" + duoi), k2 = KhoiTrong("DN_NGOAI" + duoi), tba = KhoiTrong("DN_TBA" + duoi);
            foreach (string[] d in SoDoMau())
            {
                Entity e; bool ex;
                if (d[0] == "N")
                {
                    double x1 = D(d[1]), y1 = D(d[2]), x2 = D(d[3]), y2 = D(d[4]);
                    ex = Math.Min(x1, x2) > 820 && Math.Max(x1, x2) < 860 && Math.Max(y1, y2) < 547;
                    if (cu) using (Point3dCollection ds = new Point3dCollection(new Point3d[] { new Point3d(x1, y1, 0), new Point3d(x2, y2, 0) })) e = new Polyline2d(Poly2dType.SimplePoly, ds, 0, false, 0, 0, null);
                    else e = new Line(new Point3d(x1, y1, 0), new Point3d(x2, y2, 0));
                    e.Layer = "0";
                }
                else
                {
                    double x = D(d[1]), y = D(d[2]);
                    string chu = d[7];
                    if (chu == "BÁO CHÁY" || chu == "TBA" || chu == "2500kVA") continue; // gộp vào MText, thuộc tính bên dưới
                    ex = x > 820 && x < 870 && y < 530;
                    if (chu == "TỦ TRUNG TÂM" && x < 250)
                    {
                        MText m = new MText(); // T{\fArial;Ủ} TRUNG T¢M / B¸O CH¸Y
                        m.SetDatabaseDefaults(db); m.TextStyleId = kieu; m.TextHeight = D(d[3]); m.Attachment = AttachmentPoint.MiddleCenter; m.Location = new Point3d(x, 166.7, 0);
                        m.Contents = "T{\\fArial|b0|i0|c163|p34;Ủ} {\\fArial|b0|i0|c163|p34;TRUNG} T¢M\\PB¸O CH¸Y"; m.Layer = "0";
                        e = m;
                    }
                    else if (cu && !ex && chu.ToUpperInvariant().Contains("MM2"))
                    {
                        MLeader ml = new MLeader(); ml.SetDatabaseDefaults(db); ml.ContentType = ContentType.MTextContent; ml.Layer = "0";
                        using (MText m = new MText())
                        {
                            m.SetDatabaseDefaults(db); m.TextStyleId = kieu; m.TextHeight = D(d[3]); m.Attachment = AttachmentPoint.MiddleCenter; m.Location = new Point3d(x, y, 0); m.Rotation = D(d[4]) * Math.PI / 180; m.Contents = chu;
                            ml.MText = m;
                        }
                        e = ml;
                    }
                    else e = ChuVe(chu, x, y, D(d[3]), D(d[4]), kieu);
                }
                if (ex) { e.TransformBy(nguoc); ThemVao(k1, e); } else Them(e);
            }
            BlockReference r1 = new BlockReference(Point3d.Origin, k1.ObjectId); r1.BlockTransform = trong; r1.Layer = "0"; ThemVao(k2, r1);
            BlockReference r2 = new BlockReference(Point3d.Origin, k2.ObjectId); r2.BlockTransform = ngoai; r2.Layer = "0"; Them(r2);

            BlockReference tb = new BlockReference(new Point3d(584, 748, 0), tba.ObjectId); tb.ScaleFactors = new Scale3d(2); tb.Layer = "0"; Them(tb);
            string[] ma = { "TEN", "KVA" }, gt = { "TBA", "2500kVA" };
            for (int i = 0; i < 2; i++)
            {
                AttributeDefinition ad = new AttributeDefinition(new Point3d(-6, 4 - 9 * i, 0), gt[i], ma[i], "", kieu); ad.Height = 4.9; ad.Layer = "0"; ThemVao(tba, ad);
                AttributeReference ar = new AttributeReference(); ar.SetAttributeFromBlock(ad, tb.BlockTransform); ar.TextString = gt[i];
                tb.AttributeCollection.AppendAttribute(ar); tr.AddNewlyCreatedDBObject(ar, true);
            }

            // chữ rác không hiện trên bản vẽ, nằm ngay cột TTBC: đọc phải là sai công suất, sai aptomat
            Layer("DN_BANG"); Layer("DN_TAT");
            LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
            foreach (string lop in new string[] { "DN_BANG", "DN_TAT", "0" })
            {
                double x = lop == "DN_BANG" ? 241 : lop == "DN_TAT" ? 341 : 441;
                foreach (string c in new string[] { "9,999 kw|118", "MCB 3P 99a|500", "RAC|180" })
                { DBText t = ChuVe(c.Split('|')[0], x, D(c.Split('|')[1]), 7.6, 0, kieu); t.Layer = lop; t.Visible = lop != "0"; Them(t); }
            }
            BlockReference rb = new BlockReference(new Point3d(300, 0, 0), k2.ObjectId); rb.Layer = "DN_BANG"; Them(rb); // block trên layer đóng băng: cả lộ EX thứ hai không hiện
            ((LayerTableRecord)tr.GetObject(lt["DN_BANG"], OpenMode.ForWrite)).IsFrozen = true;
            ((LayerTableRecord)tr.GetObject(lt["DN_TAT"], OpenMode.ForWrite)).IsOff = true;
        }

        void TuyenDien(bool doan)
        {
            using (tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead); ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                if (doan) Them(new Line(new Point3d(0, -20000, 0), new Point3d(20000, -20000, 0)));
                else
                {
                    Them(new Line(new Point3d(0, -5000, 0), new Point3d(30000, -5000, 0)));
                    Polyline p = new Polyline(); double[] xy = { 30000, -5000, 30000, -10000, 15000, -10000 };
                    for (int i = 0; i < 3; i++) p.AddVertexAt(i, new Point2d(xy[2 * i], xy[2 * i + 1]), 0, 0, 0);
                    Them(p);
                }
                tr.Commit();
            }
        }

        static string GonDien(LoDien l)
        {
            List<string> o = new List<string>();
            foreach (string ma in new string[] { "TU", "DEN", "TEN", "P", "TB", "CUC", "AT", "ICU", "CAP", "LOI", "S", "N", "PE", "VT" }) o.Add(l[ma]);
            return string.Join("|", o.ToArray());
        }

        static void KiemDien(Editor ed)
        {
            List<ChuBv> chu = new List<ChuBv>(); List<NetBv> net = new List<NetBv>();
            foreach (string[] d in SoDoMau())
                if (d[0] == "N") { NetBv n = new NetBv(); n.X1 = D(d[1]); n.Y1 = D(d[2]); n.X2 = D(d[3]); n.Y2 = D(d[4]); net.Add(n); }
                else { ChuBv c = new ChuBv(); c.X = D(d[1]); c.Y = D(d[2]); c.Cao = D(d[3]); c.Goc = D(d[4]); c.Dai = D(d[5]); c.Chu = ChuVn.VeUnicode(d[7], d[6]); chu.Add(c); }
            List<string> mong = new List<string>(), co = new List<string>();
            foreach (LoDien l in DocSoDoDien.Doc(chu, net).Lo) mong.Add(GonDien(l));
            foreach (LoDien l in PhienDien.Lo) { co.Add(GonDien(l)); ed.WriteMessage("\n[THU] DNLO " + GonDien(l) + "|L=" + l["L"]); }
            int khop = 0;
            foreach (string m in mong) if (co.Contains(m)) khop++; else ed.WriteMessage("\n[THU] DNTHIEU " + m);
            ed.WriteMessage("\n[THU] KIEMDN lo=" + co.Count + " mong=" + mong.Count + " khop=" + khop + " sba=" + PhienDien.Tim(PhienDien.DamBaoThamSo(), "DN_SBA").So().ToString(CultureInfo.InvariantCulture) + " ban_ve=" + Path.GetFileName(PhienDien.BanVe));
        }

        void KiemBangDien(Editor ed)
        {
            BangDn b = XuatDien.Bang(PhienDien.Tinh());
            using (tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead))
                {
                    Table t = tr.GetObject(id, OpenMode.ForRead) as Table;
                    if (t == null) continue;
                    double cao = t.Cells[1, 0].TextHeight.Value; int may = 0, vang = 0, xuong = 0; List<string> sai = new List<string>();
                    foreach (ODn o in b.O)
                    {
                        Cell c = t.Cells[o.Hang + 1, o.Cot]; string nen = c.BackgroundColor.ToString();
                        bool gop = o.SoHang > 1 || o.SoCot > 1;
                        CellRange g = gop && c.IsMerged == true ? c.GetMergeRange() : null;
                        bool dung = gop ? g != null && g.TopRow == o.Hang + 1 && g.LeftColumn == o.Cot && g.BottomRow == o.Hang + o.SoHang && g.RightColumn == o.Cot + o.SoCot - 1 : c.IsMerged != true;
                        if (!dung) sai.Add("gop " + o.Hang + "," + o.Cot);
                        if (c.TextString.Replace("\\P", "\n") != o.Chu) sai.Add("chu " + o.Hang + "," + o.Cot + " " + c.TextString);
                        if (nen == "221,235,247") may++; else if (nen == "255,235,156") vang++;
                    }
                    for (int h = 0; h < b.SoHang; h++) // chữ tự xuống dòng thì hàng cao hơn số dòng đã chia sẵn
                    {
                        int dong = 1;
                        foreach (ODn o in b.O) if (o.Hang == h && o.SoHang == 1) dong = Math.Max(dong, o.Chu.Split('\n').Length);
                        if (t.Rows[h + 1].Height > cao * (2.65 + 1.95 * (dong - 1))) { xuong++; sai.Add("cao " + h + " " + (t.Rows[h + 1].Height / cao).ToString("0.00", CultureInfo.InvariantCulture)); }
                    }
                    string cuoi = t.Cells[t.Rows.Count - 1, 0].TextString;
                    ed.WriteMessage(string.Format(CultureInfo.InvariantCulture, "\n[THU] KIEMDNB lop={0} hang={1} cot={2} x={3:0} tren={4:0} cao={5:0.##} rong={6:0.0} o={7} may={8} vang={9} xuong={10} ghi_chu={11} sai={12} {13}", t.Layer, t.Rows.Count, t.Columns.Count,
                        t.GeometricExtents.MinPoint.X, t.GeometricExtents.MaxPoint.Y, cao, t.Width / cao, b.O.Count, may, vang, xuong, cuoi.Contains("K1") && cuoi.Contains("CẢNH BÁO"), sai.Count, string.Join("; ", sai.ToArray())));
                }
                tr.Commit();
            }
        }

        // ---------------- phép tính 13 hút khói ----------------

        static void XoaPhienHk()
        {
            PhienHutKhoi.Ts.Clear(); PhienHutKhoi.Vung.Clear(); PhienHutKhoi.LuuY.Clear();
            PhienHutKhoi.Tho = null; PhienHutKhoi.Goc = null; PhienHutKhoi.BanVe = ""; PhienHutKhoi.DauBanVe = ""; PhienHutKhoi.HeVung = "";
        }

        /// HẦM XE 20 x 12 m có lõi thang 4 x 4 m ở giữa (lòng 3,6 x 3,6 m), KHO 8 x 12 m; tường 200 mm vẽ hai mép bằng LINE.
        void CaHk()
        {
            Layer("TUONG");
            Tuong(-200, -200, 28400, 12200); Tuong(0, 0, 20000, 12000); Tuong(20200, 0, 28200, 12000);
            Tuong(8000, 4000, 12000, 8000); Tuong(8200, 4200, 11800, 7800);
            ChuHk(2000, 10500, "HẦM XE", 300); ChuHk(2000, 9800, "S = 227 m²", 400); ChuHk(9200, 5000, "THANG BỘ", 250); ChuHk(22000, 10500, "KHO (S = 96 m²)", 300);
        }

        /// Hành lang rộng 2 m vòng quanh khối 16 × 5 m có hai phòng 7,7 × 4,6 m, tường 200; một phòng để xe, hành lang chỉ có chữ chú thích.
        void VongHk()
        {
            Layer("TUONG");
            Tuong(-200, -200, 20200, 9200); Tuong(0, 0, 20000, 9000);
            Tuong(2000, 2000, 18000, 7000); Tuong(2200, 2200, 9900, 6800); Tuong(10100, 2200, 17800, 6800);
            ChuHk(3000, 3000, "VỊ TRÍ ĐỂ XE MÁY", 250); ChuHk(4000, 800, "TỈ LỆ CỬA TRÊN TƯỜNG", 250);
        }

        /// Hội trường 20 × 10 m; cách 40 m là hành lang rộng 2 m vòng quanh khối 16 × 5 m có hai phòng ngủ 7,7 × 4,6 m; tên mặt bằng ở dưới.
        void TuDongHk()
        {
            Layer("TUONG");
            Tuong(-200, -200, 20200, 10200); Tuong(0, 0, 20000, 10000);
            ChuHk(7000, 5000, "HỘI TRƯỜNG", 300); ChuHk(6000, -3000, "MẶT BẰNG TẦNG 1", 500);
            Tuong(39800, -200, 60200, 9200); Tuong(40000, 0, 60000, 9000);
            Tuong(42000, 2000, 58000, 7000); Tuong(42200, 2200, 49900, 6800); Tuong(50100, 2200, 57800, 6800);
            ChuHk(43000, 4000, "PHÒNG NGỦ 1", 250); ChuHk(51000, 4000, "PHÒNG NGỦ 2", 250); ChuHk(47000, 800, "HÀNH LANG", 250); ChuHk(46000, -3000, "MẶT BẰNG TẦNG 2", 500);
            ChuHk(0, -7500, "KHUNG TÊN", 500);                          // ngoài cửa sổ quét, ngay chỗ đặt bảng
            ThamSo t = Hk.Tim(TKPCCC.Lenh.TT_HkCongTrinh(), "HK_TANG"); t.GiaTri = "3"; t.Nguon = NguonSo.Nhap;
        }

        /// Tầng 1: hội trường 120 m² có đầu phun, siêu thị 120 m² còn chữ SẢNH ĐÓN; tầng điển hình (không số): hội trường 200 m²; tầng 3-15: khu đậu xe 120 m², phòng 48 m² chữ TCVN3.
        void TuDongHk2()
        {
            Layer("TUONG");
            Tuong(-200, -200, 24400, 10200); Tuong(0, 0, 12000, 10000); Tuong(12200, 0, 24200, 10000);
            ChuHk(3000, 5000, "HỘI TRƯỜNG", 300); DauTt("DAU_PHUN_THU", 6000, 8000, "MA_VT", "SPR_DAU_UP");
            ChuHk(15000, 6000, "SIÊU THỊ", 400); ChuHk(15000, 2000, "SẢNH ĐÓN", 250); ChuHk(6000, -3000, "MẶT BẰNG TẦNG 1", 500);
            Tuong(39800, -200, 60200, 10200); Tuong(40000, 0, 60000, 10000);
            ChuHk(47000, 5000, "HỘI TRƯỜNG", 300); ChuHk(46000, -3000, "MẶT BẰNG TẦNG ĐIỂN HÌNH", 500);
            Tuong(79800, -200, 97200, 10200); Tuong(80000, 0, 92000, 10000); Tuong(92200, 0, 97000, 10000);
            ChuHk(83000, 5000, "KHU ĐẬU XE", 300); ChuHk(92500, 5000, "S\u00B6nh thang m\u00B8y", 250); ChuHk(84000, -3000, "MẶT BẰNG TẦNG 3-15", 500);
            ChuHk(97800, 5000, "KHO ĐỒ", 250);                          // ngoài tường: có tên mà không ra vùng
        }

        /// Hành lang vòng 20 × 9 m rộng 2 m, hành lang ngang rộng 2 m giữa hai phòng ngủ: vòng 100 + ngang 2 × 4,6 + hai ô mở 2 × 0,2 = 110 m². coCua: mỗi ô mở một cửa hai cánh 1 m.
        void NgangHk(bool coCua)
        {
            Layer("TUONG");
            Tuong(-200, -200, 20200, 9200); Tuong(0, 0, 20000, 9000);
            Tuong(2000, 2000, 9000, 7000); Tuong(2200, 2200, 8800, 6800); Tuong(11000, 2000, 18000, 7000); Tuong(11200, 2200, 17800, 6800);
            ChuHk(3000, 4000, "PHÒNG NGỦ 1", 250); ChuHk(12000, 4000, "PHÒNG NGỦ 2", 250); ChuHk(4000, 800, "HÀNH LANG", 250); ChuHk(6000, -3000, "MẶT BẰNG TẦNG 2", 500);
            ThamSo t = Hk.Tim(TKPCCC.Lenh.TT_HkCongTrinh(), "HK_TANG"); t.GiaTri = "3"; t.Nguon = NguonSo.Nhap;
            if (!coCua) return;
            ObjectId id = KhoiCuaThu();
            foreach (int y in new int[] { 2100, 6900 })
                foreach (int x in new int[] { 9000, 11000 })
                { BlockReference br = new BlockReference(new Point3d(x, y, 0), id); br.ScaleFactors = new Scale3d(x == 9000 ? 1 : -1, y == 2100 ? 1 : -1, 1); br.Layer = "0"; Them(br); }
        }

        // ---------------- nền mô phỏng (phép tính 14, 17, 18) ----------------

        /// Hành lang tầng 1 (0..20 × 4..6 m) có đèn ở (10; 5,9) copy đè hai lần; phòng ngủ 1 có hình block "ĐẦU BÁO CHÁY" (đã gán BC_KHOI trong block_alias.json) ở (5; 1,5) mà điểm chèn ở y = -3,5 m;
        /// phòng ngủ 2 có đèn lồng trong block ở (15; 8); một đèn ngay tim tường 200 giữa phòng ngủ 1 và hành lang.
        void TbMpThu()
        {
            foreach (ObjectId id in ms) { Entity e = (Entity)tr.GetObject(id, OpenMode.ForWrite); if (e.Bounds.HasValue && e.Bounds.Value.MinPoint.X > 78000) e.Erase(); } // bỏ tầng 3 của ca HK, chỗ đó dựng tầng 3 riêng
            ObjectId den = Khoi("DEN_SUCO");
            foreach (double[] p in new double[][] { new double[] { 10000, 5900 }, new double[] { 10000, 5900 }, new double[] { 2000, 3900 } }) Them(new BlockReference(new Point3d(p[0], p[1], 0), den) { Layer = "0" });
            LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForWrite);
            foreach (string l in new string[] { "DEN TAT", "DEN DONG BANG" }) // đèn không hiện trên bản vẽ: không được đếm, phải nhắc
            {
                LayerTableRecord r = new LayerTableRecord { Name = l, IsOff = l == "DEN TAT", IsFrozen = l != "DEN TAT" }; lt.Add(r); tr.AddNewlyCreatedDBObject(r, true);
                Them(new BlockReference(new Point3d(l == "DEN TAT" ? 13000 : 15000, 5000, 0), den) { Layer = l });
            }
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite);
            Action<string, Entity, double, double> khoi = delegate(string ten, Entity con, double x, double y)
            {
                BlockTableRecord b = new BlockTableRecord { Name = ten }; ObjectId id = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
                con.Layer = "0"; b.AppendEntity(con); tr.AddNewlyCreatedDBObject(con, true);
                Them(new BlockReference(new Point3d(x, y, 0), id) { Layer = "0" });
            };
            khoi("ĐẦU BÁO CHÁY", new Circle(new Point3d(0, 5000, 0), Vector3d.ZAxis, 100), 5000, -3500);
            khoi("CUM_DEN", new BlockReference(new Point3d(1000, 1000, 0), den), 14000, 7000);
            // Tầng 3: hai phòng 5 × 6 và 4,8 × 6 m, tường ngăn 200 ở x = 85 m có ô cửa 1 m (y = 2..3 m), cánh mở vào phòng họp; đèn ở (82; 2,5)
            Tuong(79800, -200, 90200, 6200);
            foreach (double[] n in new double[][] { new double[] { 85000, 2000, 85000, 0, 80000, 0, 80000, 6000, 85000, 6000, 85000, 3000, 85200, 3000, 85200, 6000, 90000, 6000, 90000, 0, 85200, 0, 85200, 2000, 85000, 2000 } })
                for (int i = 0; i + 3 < n.Length; i += 2) Them(new Line(new Point3d(n[i], n[i + 1], 0), new Point3d(n[i + 2], n[i + 3], 0)) { Layer = "TUONG" });
            Them(new BlockReference(new Point3d(85000, 2000, 0), bt["CUA_THU"]) { Layer = "0", Rotation = Math.PI / 2 });
            ChuHk(81000, 4500, "PHÒNG HỌP", 250); ChuHk(86500, 4500, "KHO", 250); ChuHk(82000, -3000, "MẶT BẰNG TẦNG 3", 500);
            Them(new BlockReference(new Point3d(82000, 2500, 0), den) { Layer = "0" });
        }

        /// Hầm 20 × 12 m có vùng: lõi thang lòng 3,6 × 3,6 m đã có ranh PCCC_VUNG_BO; hộp kín lòng 2 × 2 m, tường 100, không ranh; cột 600 có tô; bàn 0,6 × 1,2 m là polyline kín không tô, ghế 0,36 × 0,4 m có lưng vẽ hai nét (bộ nhận vùng xếp là tường);
        /// đèn (5; 5,72) lọt vào cột 20 mm; MINSERT xoay 90 độ, 3 cột × 2 hàng, mỗi ô một đèn ở (16 − 1,5·hàng; 2 + cột).
        /// Cách 30 m: năm phòng 5 × 6 m, chỉ PHÒNG HỌP có vùng, cạnh trên của vùng là nửa vòng tròn bán kính 2,5 m.
        void MpThu2()
        {
            Layer("TUONG"); Layer("PCCC_VUNG"); Layer("PCCC_VUNG_BO");
            Func<string, double, double, double, double, Polyline> hcn = delegate(string lop, double x0, double y0, double x1, double y1)
            {
                Polyline p = new Polyline(); double[] d = { x0, y0, x1, y0, x1, y1, x0, y1 };
                for (int i = 0; i < 4; i++) p.AddVertexAt(i, new Point2d(d[2 * i], d[2 * i + 1]), 0, 0, 0);
                p.Closed = true; p.Layer = lop; Them(p); return p;
            };
            Tuong(-200, -200, 20200, 12200); Tuong(0, 0, 20000, 12000); hcn("PCCC_VUNG", 0, 0, 20000, 12000); ChuHk(2000, 10500, "HẦM XE", 300);
            Tuong(8000, 4000, 12000, 8000); Tuong(8200, 4200, 11800, 7800); hcn("PCCC_VUNG_BO", 8200, 4200, 11800, 7800); ChuHk(9200, 5000, "THANG BỘ", 250);
            Tuong(14000, 8000, 16200, 10200); Tuong(14100, 8100, 16100, 10100);
            hcn("0", 3000, 8000, 3600, 9200); hcn("0", 3120, 7500, 3480, 7900); Tuong(3120, 7400, 3480, 7530);
            Polyline cot = hcn("0", 4700, 5700, 5300, 6300); Hatch to = new Hatch(); to.SetDatabaseDefaults(); to.Layer = "0"; Them(to); to.SetHatchPattern(HatchPatternType.PreDefined, "SOLID"); to.Associative = false;
            to.AppendLoop(HatchLoopTypes.External, new ObjectIdCollection(new ObjectId[] { cot.ObjectId })); to.EvaluateHatch(true);
            ObjectId den = Khoi("DEN_SUCO"); Them(new BlockReference(new Point3d(5000, 5720, 0), den) { Layer = "0" });
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite); BlockTableRecord b = new BlockTableRecord { Name = "CUM_DEN_LUOI" }; ObjectId cum = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
            BlockReference con = new BlockReference(new Point3d(1000, 1000, 0), den) { Layer = "0" }; b.AppendEntity(con); tr.AddNewlyCreatedDBObject(con, true);
            Them(new MInsertBlock(new Point3d(17000, 1000, 0), cum, 3, 2, 1000, 1500) { Layer = "0", Rotation = Math.PI / 2 });

            string[] ten = { "PHÒNG HỌP", "PHÒNG NGỦ 2", "VĂN PHÒNG", "P. KẾ TOÁN", "KHO" }; Tuong(29800, -200, 56000, 6200);
            for (int i = 0; i < 5; i++) { Tuong(30000 + i * 5200, 0, 35000 + i * 5200, 6000); ChuHk(30600 + i * 5200, 3000, ten[i], 250); }
            ChuHk(30600, -1000, "TỈ LỆ 1/100", 250); ChuHk(41000, 1000, "CỬA ĐI D1", 200);
            hcn("PCCC_VUNG", 30000, 0, 35000, 6000).SetBulgeAt(2, 1);
        }

        /// Tia dọc hành lang qua tam cấp, dọc một vế thang, ngang qua vách giữa hai vế của nhà 6.
        static void TiaBac(Editor ed, MatBangMp mb)
        {
            Func<double, double, double, double, bool> chan = (x0, y0, x1, y1) => mb.Vach.BiChan(600 + x0 - mb.GocX, y0 - mb.GocY, 600 + x1 - mb.GocX, y1 - mb.GocY);
            ed.WriteMessage("\n[THU] MPTIA6 tam_cap=" + chan(2, 5, 6, 5) + " ve=" + chan(16.5, 0.9, 19.8, 0.9) + " vach=" + chan(18.2, 0.9, 18.2, 2.9));
        }

        /// Tia ngang qua các khúc tường không tô của nhà 8, qua dãy bậc ô kín cạnh đó, qua khối dày bằng bậc ngăn đôi phòng (ngan) và trong một phòng (ke). Nhà 7: chỉ có ngan.
        static void TiaTuong(Editor ed, MatBangMp mb, int nha)
        {
            Func<double, double, double, double, bool> chan = (x0, y0, x1, y1) => mb.Vach.BiChan(100 * nha + x0 - mb.GocX, y0 - mb.GocY, 100 * nha + x1 - mb.GocX, y1 - mb.GocY);
            ed.WriteMessage("\n[THU] MPTIA" + nha + " dau_ve=" + chan(18.2, 0.6, 19.8, 0.6) + " vuong=" + chan(12.3, 2, 13.2, 2) + " khuc=" + chan(15, 7.2, 15, 8.2) + " bac=" + chan(11.8, 0.6, 13.6, 0.6) + " ngan=" + chan(4.9, 1.5, 6.5, 1.5) + " ke=" + chan(4.9, 6.8, 6.5, 6.8));
        }

        static void KiemMp2(Document doc)
        {
            MatBangMp mb = QuetMp(doc, new double[] { -2000, -2000, 22000, 14000 }, s => s == "DEN_SUCO")[0]; double gx = mb.GocX, gy = mb.GocY;
            doc.Editor.WriteMessage("\n[THU] MPTIA2 ban=" + mb.Vach.BiChan(2 - gx, 8.6 - gy, 4.5 - gx, 8.6 - gy) + " ghe=" + (mb.Vach.BiChan(2 - gx, 7.45 - gy, 4.5 - gx, 7.45 - gy) || mb.Vach.BiChan(2 - gx, 7.7 - gy, 4.5 - gx, 7.7 - gy)) + " cot=" + mb.Vach.BiChan(4 - gx, 6 - gy, 6 - gx, 6 - gy) + " ngoai=" + mb.PhongTai(15.1 - gx, 9.1 - gy));
            QuetMp(doc, new double[] { 29000, -2000, 57000, 10000 }, s => s == "DEN_SUCO");
        }

        /// Mặt bằng 20 × 10 m là một block: hành lang 20 × 2 m (y = 4..6 m) giữa bốn phòng 9,9 × 3,8 m, mỗi phòng một cửa 1 m; tên phòng nằm trong block, phòng dưới phải không tên.
        /// Vẽ rời: tuyến thoát nạn hai nét cách 100 chạy dọc rồi rẽ ngang hết bề rộng hành lang (đúng kiểu nét tường), trên layer có chữ "TUONG"; chữ "ZONE 2" và "1x2Cx2.5mm2" trong hành lang và phòng không tên; đèn.
        void MpLoc()
        {
            Layer("TUYEN THOAT NAN");
            NhaMp(0, "MAT BANG KT", "TUONG", new object[] { "PHÒNG HỌP", 2000, 1500 }, new object[] { "KHO", 2000, 8000 }, new object[] { "VĂN PHÒNG", 12500, 8000 });
            Action<string, bool, double[]> net = (lop, roi, n) => NetMp(e => { e.Layer = lop; Them(e); }, 0, n);
            foreach (double d in new double[] { 0, 100 }) { net("TUYEN THOAT NAN", true, new double[] { 300, 4950 + d, 19700, 4950 + d }); net("TUYEN THOAT NAN", true, new double[] { 9000 + d, 4000, 9000 + d, 6000 }); }
            ChuHk(3000, 5300, "ZONE 2", 200); ChuHk(12500, 1500, "1x2Cx2.5mm2", 200); ChuHk(6000, -3000, "MẶT BẰNG TẦNG 1", 500);
            Them(new BlockReference(new Point3d(10000, 5500, 0), Khoi("DEN_SUCO")) { Layer = "0" });
        }

        static void NetMp(Action<Entity> vao, double ox, params double[] n)
        {
            for (int i = 0; i + 3 < n.Length; i += 2) vao(new Line(new Point3d(ox + n[i], n[i + 1], 0), new Point3d(ox + n[i + 2], n[i + 3], 0)));
        }

        /// Nhà 20 x 10 m ở x = ox: bốn phòng 9,9 x 3,8 = 37,62 m², hành lang 20 x 2 = 40 m². kt: tên block chứa cả nhà, null = vẽ rời. chu: {chữ, x, y} cùng chỗ với nhà; them: vẽ thêm vào cùng chỗ.
        /// Thang hai vế ở phòng dưới phải của NhaMp, mỗi vế mười nét bậc cách 270.
        static void HaiVe(Action<Entity, string> v, double ox) { for (int i = 0; i < 10; i++) foreach (double y in new double[] { 0, 2000 }) NetMp(e => v(e, "0"), ox, 17000 + 270 * i, y, 17000 + 270 * i, y + 1800); }

        /// Phòng dưới trái của NhaMp: vế mười nét bậc cách 270, ngay đầu vế là tường không tô dày đúng 270, cùng khúc 220 ngăn phòng làm hai.
        static void VeTuong270(Action<Entity, string> v, Action<Action<Entity, string>, double, string, double, double, double, double> kin, double ox)
        {
            for (int i = 0; i < 10; i++) NetMp(e => v(e, "0"), ox, 3000 + 270 * i, 0, 3000 + 270 * i, 2900);
            kin(v, ox, "TUONG", 5430, 0, 270, 2900); kin(v, ox, "TUONG", 5430, 2900, 220, 900);
        }

        void NhaMp(double ox, string kt, string lop, params object[][] chu) { NhaMp(ox, kt, lop, null, chu); }
        void NhaMp(double ox, string kt, string lop, Action<Action<Entity, string>> them, params object[][] chu)
        {
            Layer("TUONG"); Layer(lop); ObjectId cua = KhoiCuaThu();
            BlockTableRecord b = null;
            if (kt != null) { BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite); b = new BlockTableRecord { Name = kt }; bt.Add(b); tr.AddNewlyCreatedDBObject(b, true); }
            Action<Entity, string> vao = delegate(Entity e, string l) { Layer(l); e.Layer = l; if (b == null) Them(e); else { b.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); } };
            Action<string, double[]> net = (l, n) => NetMp(e => vao(e, l), ox, n);
            net(lop, new double[] { -200, -200, 20200, -200, 20200, 10200, -200, 10200, -200, -200 });
            foreach (int tren in new int[] { 0, 1 })
            {
                Func<double, double> y = v => tren == 0 ? v : 10000 - v;
                foreach (double x in new double[] { 0, 10100 })
                {
                    net(lop, new double[] { x + 6000, y(3800), x + 9900, y(3800), x + 9900, y(0), x, y(0), x, y(3800), x + 5000, y(3800) });
                    foreach (double ma in new double[] { x + 5000, x + 6000 }) net(lop, new double[] { ma, y(3800), ma, y(4000) });
                    vao(new BlockReference(new Point3d(ox + x + 5000, y(3800), 0), cua) { ScaleFactors = new Scale3d(1, tren == 0 ? -1 : 1, 1) }, "0");
                }
                net(lop, new double[] { 0, y(4000), 5000, y(4000) }); net(lop, new double[] { 6000, y(4000), 15100, y(4000) }); net(lop, new double[] { 16100, y(4000), 20000, y(4000) });
            }
            net(lop, new double[] { 0, 4000, 0, 6000 }); net(lop, new double[] { 20000, 4000, 20000, 6000 });
            foreach (object[] t in chu) vao(new MText { Contents = (string)t[0], TextHeight = 250, Location = new Point3d(ox + (int)t[1], (int)t[2], 0) }, "0");
            if (them != null) them(vao);
            if (b != null) Them(new BlockReference(Point3d.Origin, b.ObjectId) { Layer = "0" });
        }

        void MpLoc2()
        {
            // 1: tên phòng vẽ rời, dòng đầu hoặc cả chữ kèm zone, công suất; một tên gõ font VNI; hai nét ống cách 200 trên layer có chữ TUONG chạy dọc hành lang
            NhaMp(100000, "KT 1", "TUONG"); Layer("CHU"); Layer("ONG VACH TUONG");
            foreach (object[] t in new object[][] { new object[] { "PHÒNG BƠM\\P2x55kW", 1000, 2000 }, new object[] { "ZONE 2: XƯỞNG MAY", 1500, 8000 }, new object[] { "L2 - PHÒNG HỌP", 12500, 8000 }, new object[] { "PHOØNG NGUÛ 1", 12500, 2000 }, new object[] { "ZONE 3", 8000, 5600 } })
                Them(new MText { Contents = (string)t[0], TextHeight = 250, Location = new Point3d(100000 + (int)t[1], (int)t[2], 0), Layer = "CHU" });
            foreach (double y in new double[] { 4900, 5100 }) NetMp(e => { e.Layer = "ONG VACH TUONG"; Them(e); }, 100000, 300, y, 19700, y);
            // 2: tên trong block; chữ ghi dây có nhắc tên phòng khác không được thành tên; font TCVN3 phải nhắc
            NhaMp(200000, "KT 2", "TUONG", new object[] { "ZONE 2\\PXƯỞNG MAY", 1500, 8000 }, new object[] { "KHO THÀNH PHẨM - ZONE A", 11500, 8000 }, new object[] { "PHOØNG HOÏP", 12500, 2000 }, new object[] { "2C x 1.5mm2 VỀ PHÒNG TRỰC", 1000, 2000 }, new object[] { "Phßng kü thuËt", 8000, 5300 });
            // 3: kiến trúc vẽ rời trên layer không mang tên tường, khung tên 500 nét trùm ngoài: không được ẩn nét nào
            NhaMp(300000, null, "NET CAT", new object[] { "PHÒNG HỌP", 1000, 2000 }, new object[] { "KHO", 2000, 8000 }); Layer("KHUNG");
            BlockTableRecord k = new BlockTableRecord { Name = "KHUNG TEN" }; ObjectId ik = ((BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite)).Add(k); tr.AddNewlyCreatedDBObject(k, true);
            Action<Entity> vk = e => { e.Layer = "KHUNG"; k.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); };
            foreach (double q in new double[] { 0, 1000 }) NetMp(vk, 296000, q, q - 5000, 29700 - q, q - 5000, 29700 - q, 15000 - q, q, 15000 - q, q, q - 5000);
            for (int i = 0; i < 500; i++) NetMp(vk, 296000, 27000 + i % 25 * 100, 12000 - i / 25 * 400, 27000 + i % 25 * 100, 12350 - i / 25 * 400);
            Them(new BlockReference(Point3d.Origin, ik) { Layer = "KHUNG" });
            // 4: vế thang 10 bậc cạnh nhà, không tường bao
            NhaMp(400000, "KT 4", "TUONG", v => { for (int i = 0; i < 10; i++) NetMp(e => v(e, "0"), 400000, 21500, 2000 + 270 * i, 22700, 2000 + 270 * i); });
            // 5: phòng dưới trái có vách 100 ngang ở y = 1,9..2,0 từ x = 2,75 sang phải, vách dọc 100 lên tường trên; từ x = 0,05 tới 2,75 chỉ có vách trượt một nét layer CUA (hụt 50 như lớp trát): buồng 2,75 x 1,8 và phòng 9,9 x 1,9
            NhaMp(500000, "KT 5", "TUONG", v => { NetMp(e => v(e, "TUONG"), 500000, 2750, 3800, 2750, 1900, 9900, 1900); NetMp(e => v(e, "TUONG"), 500000, 2850, 3800, 2850, 2000, 9900, 2000); NetMp(e => v(e, "CUA"), 500000, 50, 1900, 2750, 1900); });
            Action<Action<Entity, string>, double, string, double, double, double, double> kin = (v, ox, l, x, y, r, c) =>
            {
                Polyline o = new Polyline(); double[] d = { 0, 0, r, 0, r, c, 0, c };
                for (int j = 0; j < 4; j++) o.AddVertexAt(j, new Point2d(ox + x + d[2 * j], y + d[2 * j + 1]), 0, 0, 0);
                o.Closed = true; v(o, l);
            };
            // 6: tam cấp bốn ô kín 250 x 2000 chắn hết bề rộng hành lang ở x = 3..4; phòng dưới phải có thang hai vế, mỗi vế mười nét bậc cách 270 (x = 17..19,43), vách 200 giữa hai vế
            NhaMp(600000, "KT 6", "TUONG", v =>
            {
                for (int i = 0; i < 4; i++) kin(v, 600000, "0", 3000 + 250 * i, 4000, 250, 2000);
                HaiVe(v, 600000); kin(v, 600000, "TUONG", 17000, 1800, 2430, 200);
            });
            // 7: người dùng tự vẽ vùng quanh buồng thang 6 x 3,8 = 22,8 m² và hành lang, không ghi tên; phòng dưới trái như nhà 8, vẽ hai vùng hai bên tường 270
            NhaMp(700000, "KT 7", "TUONG", v => { HaiVe(v, 700000); VeTuong270(v, kin, 700000); }); Layer("PCCC_VUNG");
            Action<Entity, string> vung = (e, l) => { e.Layer = l; Them(e); };
            kin(vung, 700000, "PCCC_VUNG", 0, 0, 5430, 3800); kin(vung, 700000, "PCCC_VUNG", 5700, 0, 4200, 3800);
            kin(vung, 700000, "PCCC_VUNG", 14000, 0, 6000, 3800); kin(vung, 700000, "PCCC_VUNG", 0, 4000, 20000, 2000);
            // 8: tường polyline kín không tô sát bậc. Phòng dưới phải: vế 10 nét x = 17..19,43 có tường 200 chắn ngang đầu vế; vế 5 ô kín x = 12..13,35 có tường 200 dài 2 m, đầu tường tựa mép vế.
            // Phòng trên phải: vế nét liền 2,5 m có khúc vách 220 dài 0,79 m. Phòng dưới trái: tường 270 ngăn đôi, máy tự nhận vùng gộp hai bên làm một. Phòng trên trái: ô 270 kề bậc trong cùng một phòng
            NhaMp(800000, "KT 8", "TUONG", v =>
            {
                for (int i = 0; i < 10; i++) { double x = 270 * i; NetMp(e => v(e, "0"), 800000, 17000 + x, 0, 17000 + x, 1200); NetMp(e => v(e, "0"), 800000, 14000 + x, 6400, 14000 + x, 8900); NetMp(e => v(e, "0"), 800000, 3000 + x, 6200, 3000 + x, 7400); }
                VeTuong270(v, kin, 800000); kin(v, 800000, "0", 5430, 6200, 270, 1200);
                for (int i = 0; i < 5; i++) kin(v, 800000, "0", 12000 + 270 * i, 0, 270, 1200);
                kin(v, 800000, "TUONG", 19430, 0, 200, 1200); kin(v, 800000, "TUONG", 12545, 1200, 200, 2000);
                kin(v, 800000, "TUONG", 14600, 7600, 790, 220);
            });
            // 9: vùng người dùng vẽ gồm khúc hành lang 8 x 2 và thang hở 3 x 4 = 28 m², không ghi tên
            NhaMp(900000, "KT 9", "TUONG", v => HaiVe(v, 900000));
            Polyline hl = new Polyline(); double[] dv = { 12000, 4000, 17000, 4000, 17000, 0, 20000, 0, 20000, 6000, 12000, 6000 };
            for (int j = 0; j < 6; j++) hl.AddVertexAt(j, new Point2d(900000 + dv[2 * j], dv[2 * j + 1]), 0, 0, 0);
            hl.Closed = true; vung(hl, "PCCC_VUNG");
        }

        /// Nhà ba phòng 5 x 6 m ở x = 1000 m; cửa giữa hai phòng đầu là block có con XLINE (đường dóng), AutoCAD không cho hộp bao của cả block.
        void NhaXline()
        {
            Tuong(999800, -200, 1015600, 6200);
            for (int i = 0; i < 3; i++) Tuong(1000000 + i * 5200, 0, 1005000 + i * 5200, 6000);
            ObjectId cua = KhoiCuaThu(); BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite);
            BlockTableRecord b = new BlockTableRecord { Name = "CUA XLINE" }; ObjectId ib = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
            foreach (Entity e in new Entity[] { new BlockReference(Point3d.Origin, cua), new Xline { BasePoint = Point3d.Origin, UnitDir = Vector3d.XAxis } }) { e.Layer = "0"; b.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); }
            Them(new BlockReference(new Point3d(1005000, 1000, 0), ib) { Layer = "0", Rotation = Math.PI / 2 });
        }

        /// Quét, in phòng, cửa; ký hiệu {0} bất biến văn hoá.
        static List<MatBangMp> QuetMp(Document doc, double[] h, Func<string, bool> ma)
        {
            Editor ed = doc.Editor; List<string> luuY = new List<string>();
            List<MatBangMp> ds = (List<MatBangMp>)GoiLenh("TT_MpQuet", doc, h, luuY);
            GoiLenh("TT_MpThietBi", doc, ds, ma, luuY);
            Func<double, int, string> S = (x, n) => SoVn.Inv(x, n);
            foreach (MatBangMp mb in ds)
            {
                ed.WriteMessage("\n[THU] MPTANG ten=" + mb.Ten + " phong=" + mb.Phong.Count + " vach=" + mb.Vach.Ds.Count + " cua=" + mb.Cua.Count + " tb=" + mb.Tb.Count);
                foreach (PhongMp p in mb.Phong) ed.WriteMessage("\n[THU] MPPHONG " + mb.Ten + " a=" + S(p.A(), 2) + " hl=" + (p.HanhLang ? 1 : 0) + " ho=" + S(p.RanhHo, 1) + " may=" + (p.TenMay ? 1 : 0) + " lo=" + p.Lo.Count + " bo=" + p.LyDoBo.Replace(' ', '_') + " ten=" + p.Ten);
                foreach (CuaMp c in mb.Cua) ed.WriteMessage("\n[THU] MPCUA " + mb.Ten + " loai=" + c.Loai + " rong=" + S(c.Rong, 2) + " canh=" + S(c.Canh, 2) + " mo=" + c.MoVe + " a=" + c.A + " b=" + c.B + " chac=" + (c.Chac ? 1 : 0) + " x=" + S(c.X + mb.GocX, 2) + " y=" + S(c.Y + mb.GocY, 2));
                if (mb.Tb.Count <= 20) foreach (TbMp t in mb.Tb) ed.WriteMessage("\n[THU] MPTB " + mb.Ten + " ma=" + t.Ma + " x=" + S(t.X + mb.GocX, 2) + " y=" + S(t.Y + mb.GocY, 2) + " xt=" + S(t.Xt + mb.GocX, 2) + " yt=" + S(t.Yt + mb.GocY, 2) + " phong=" + t.Phong + " ngo=" + (t.Ngo ? 1 : 0));
            }
            foreach (string s in luuY) ed.WriteMessage("\n[THU] MPLUUY " + s);
            return ds;
        }

        /// Nguồn giả lập 100 cd cao 2,5 m: E = 100·2,5/(2,5² + r²)^1,5, tường, cửa đóng, kính chặn hẳn. Chỉ để thử hình, không phải phép tính 17.
        static BanDoMp BanDoThu(MatBangMp mb, List<TbMp> tb, double buoc)
        {
            BanDoMp bd = new BanDoMp { Ten = "THỬ NỀN MÔ PHỎNG (NGUỒN GIẢ LẬP) " + mb.Ten, Mb = mb, Thang = new ThangMau(new double[] { 0.5, 1, 2, 5 }, 1, "lux") };
            Func<int, double, double, bool> thay = mb.Thay(tb);
            foreach (PhongMp p in mb.Phong.Where(x => x.LyDoBo == ""))
            {
                KqPhongMp k = new KqPhongMp { Luoi = new LuoiDiem(p, buoc, mb.Vach) };
                k.Gia = k.Luoi.Tinh((x, y) => Enumerable.Range(0, tb.Count).Sum(i => { double r2 = (x - tb[i].Xt) * (x - tb[i].Xt) + (y - tb[i].Yt) * (y - tb[i].Yt); return r2 < 900 && thay(i, x, y) ? 250 / Math.Pow(6.25 + r2, 1.5) : 0; }));
                bd.Kq.Add(k);
            }
            bd.Tb.AddRange(tb);
            KqPhongMp hl = bd.Kq.Find(k => k.Luoi.P.HanhLang) ?? bd.Kq[0]; ThongKe t = new ThongKe(hl.Luoi, hl.Gia);
            if (t.SoDiem > 0) bd.Tb.Add(new TbMp { Ten = "Điểm xấu nhất của hành lang", Nhan = SoVn.Viet(t.Min, 2), X = t.XMin, Y = t.YMin, Kieu = 3, Mau = System.Drawing.Color.DarkRed });
            bd.GhiChu.Add("Nguồn giả lập 100 cd, cao 2,5 m, chỉ tia trực tiếp: hình thử nền, không phải kết quả tính độ rọi.");
            return bd;
        }

        static int VeMpThu(Document doc, BanDoMp bd, string khoa)
        {
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction()) { int n = (int)GoiLenh("TT_MpVe", doc.Database, tr, bd, khoa, 0.25, null); tr.Commit(); return n; }
        }

        /// Đếm trên model space: nét, chữ, block của bản đồ; ruột block màu; chỗ block chú giải. doi > 0: dời chú giải.
        static string DemMp(Database db, double doi)
        {
            int n = 0, solid = 0, dau = -1, stt = 0; string cg = "";
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead);
                foreach (ObjectId id in ((DrawOrderTable)tr.GetObject(ms.DrawOrderTableId, OpenMode.ForRead)).GetFullDrawOrder(0))
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead); Dictionary<string, string> xd = DauHk(e); BlockReference br = e as BlockReference;
                    if (xd.ContainsKey("mophong"))
                    {
                        n++;
                        if (xd.ContainsKey("mophongcg")) { if (doi > 0) { br.UpgradeOpen(); br.Position += new Vector3d(doi, 0, 0); } cg = SoVn.Inv(br.Position.X, 0) + "," + SoVn.Inv(br.Position.Y, 0); }
                        else if (br != null) { dau = stt; foreach (ObjectId c in (BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead)) if (tr.GetObject(c, OpenMode.ForRead) is Solid) solid++; }
                    }
                    stt++;
                }
                tr.Commit();
            }
            return "n=" + n + " solid=" + solid + " thu_tu=" + dau + " cg=" + cg;
        }

        static void KiemMp(Document doc)
        {
            Editor ed = doc.Editor;
            List<MatBangMp> ds = QuetMp(doc, new double[] { -2000, -5000, 92000, 12000 }, s => s == "DEN_SUCO" || s == "BC_KHOI");
            MatBangMp mb = ds.Find(x => x.Ten == "T1") ?? ds[0];
            List<TbMp> den = mb.Tb.FindAll(t => t.Ma == "DEN_SUCO" && t.Y + mb.GocY > 5 && t.Y + mb.GocY < 7);
            Func<int, double, double, bool> thay = mb.Thay(den); Func<int, double, double, double> giam = mb.Giam(den, c => c.Loai == LoaiVach.Tuong ? 40 : c.Loai == LoaiVach.Cua ? 20 : 30);
            double gx = mb.GocX, gy = mb.GocY;
            // Từ đèn (10; 5,9): đầu kia hành lang thấy; phòng ngủ 1, 2 qua một tường 200; ngoài nhà qua cửa mà nét tường vẽ suốt: tính như tường
            ed.WriteMessage("\n[THU] MPTIA den=" + den.Count + " hl=" + thay(0, 1 - gx, 5 - gy) + " p1=" + thay(0, 10 - gx, 2 - gy) + " p2=" + thay(0, 10 - gx, 8 - gy) + " giam=" + giam(0, 1 - gx, 5 - gy) + ";" + giam(0, 10 - gx, 2 - gy) + ";" + giam(0, 10 - gx, 8 - gy) + ";" + giam(0, -1 - gx, 5 - gy));
            MatBangMp t3 = ds.Find(x => x.Ten == "T3"); // (82; 2,5) sang (88; 2,5) qua cửa đóng, sang (88; 5) cắt tường ngăn ở y = 3,8
            ed.WriteMessage("\n[THU] MPTIA3 giam=" + t3.Giam(t3.Tb, c => c.Loai == LoaiVach.Tuong ? 40 : c.Loai == LoaiVach.Cua ? 20 : 30)(0, 88 - t3.GocX, 2.5 - t3.GocY) + ";" + t3.Giam(t3.Tb, c => c.Loai == LoaiVach.Tuong ? 40 : c.Loai == LoaiVach.Cua ? 20 : 30)(0, 88 - t3.GocX, 5 - t3.GocY));
            BanDoMp bd = BanDoThu(mb, den, 0.25);
            ed.WriteMessage("\n[THU] MPVE ve=" + VeMpThu(doc, bd, "17-T1") + " " + DemMp(doc.Database, 0));
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction()) // mức sát nhau: hai số không đè nhau; màu hiện hành là đỏ mà chú giải vẫn màu 7
            {
                Autodesk.AutoCAD.Colors.Color cu = doc.Database.Cecolor; doc.Database.Cecolor = Autodesk.AutoCAD.Colors.Color.FromColorIndex(Autodesk.AutoCAD.Colors.ColorMethod.ByAci, 1);
                BanDoMp day = BanDoThu(mb, den, 0.25); day.Thang = new ThangMau(new double[] { 1, 1.05, 1.1, 1.15 }, 1, "lux"); GoiLenh("TT_MpVe", doc.Database, tr, day, "DAY", 0.25, null); BangKq bk = new BangKq { Ten = "MÀU BẢNG", Cot = new[] { "A", "B" } }; bk.Them(MucDat.Dat, "1", "2"); GoiLenh("TT_VeCacBang", doc.Database, tr, new List<BangKq> { bk }, new Point3d(0, 0, 0), 250.0, "PCCC_TT_BANG", new Dictionary<string, string> { { "mophong", "DAY" } });
                List<Point3d> so = new List<Point3d>(); string mau = ""; int mauBang = -1;
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(doc.Database), OpenMode.ForRead))
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead); string v; if (!DauHk(e).TryGetValue("mophong", out v) || v != "DAY") continue; if (e is Table) mauBang = e.ColorIndex;
                    if (e is DBText && ((DBText)e).TextString.StartsWith("1")) so.Add(((DBText)e).AlignmentPoint);
                    if (DauHk(e).ContainsKey("mophongcg")) foreach (ObjectId c in (BlockTableRecord)tr.GetObject(((BlockReference)e).BlockTableRecord, OpenMode.ForRead)) { DBText t = tr.GetObject(c, OpenMode.ForRead) as DBText; if (t != null && !mau.Contains(t.ColorIndex + ";")) mau += t.ColorIndex + ";"; }
                }
                double gan = 1e9; for (int i = 0; i < so.Count; i++) for (int j = i + 1; j < so.Count; j++) gan = Math.Min(gan, so[i].DistanceTo(so[j]));
                ed.WriteMessage("\n[THU] MPSO so=" + so.Count + " gan=" + SoVn.Inv(gan, 0) + " mau=" + mau + " bang=" + mauBang);
                doc.Database.Cecolor = cu; tr.Abort();
            }
            DemMp(doc.Database, 7000);
            ed.WriteMessage("\n[THU] MPVE ve=" + VeMpThu(doc, bd, "17-T1") + " " + DemMp(doc.Database, 0));
            string f = Path.Combine(Path.GetDirectoryName(doc.Database.Filename), "mp_t1.png");
            File.WriteAllBytes(f, AnhMoPhong.Png(bd));
            ed.WriteMessage("\n[THU] MPPNG " + f);
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction()) // xoá vùng 28,8 m² của KHO ở tầng 3: lần quét sau phải nhắc, không được im
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(doc.Database), OpenMode.ForRead))
                { Polyline pl = tr.GetObject(id, OpenMode.ForRead) as Polyline; if (pl != null && pl.Layer == "PCCC_VUNG" && Math.Abs(pl.Area - 28.8e6) < 1e4) { pl.UpgradeOpen(); pl.Erase(); } }
                tr.Commit();
            }
            QuetMp(doc, new double[] { -2000, -5000, 92000, 12000 }, s => s == "DEN_SUCO"); // bản đồ vừa vẽ không được đọc thành tường, tên phòng
        }

        // ---------------- phép tính 14 tăng áp – bù khí ----------------

        /// Hai mặt bằng lệch nhau (40; 3) m, tường 200 vẽ hai mép: BUỒNG THANG BỘ 3 × 5,2 m có 10 bậc; KHOANG ĐỆM 3 × 3 m; THANG MÁY 2 × 3 m, ô 1,1 m không cánh ra khoang đệm; HÀNH LANG 10,8 × 2 m; PHÒNG HỌP 5,4 × 3 m.
        /// Cửa 1 m thang – đệm mở vào thang, đệm – hành lang mở vào đệm (tầng 2-10: 0,9 m); tầng 1 có thêm cửa hai cánh 1,2 m từ thang ra ngoài trời, mở ra.
        /// dem = false: phòng cạnh thang ở tầng 1 không có chữ, ở tầng 2-10 là phòng kỹ thuật.
        void CaTa(bool dem)
        {
            Layer("TUONG");
            ObjectId id = KhoiCuaThu();
            foreach (bool t1 in new bool[] { true, false })
            {
                double x0 = t1 ? 0 : 40000, y0 = t1 ? 0 : 3000, r = t1 ? 1 : 0.9;
                double[][] phong = { new double[] { 0, 0, 3000, 5200 }, new double[] { 3200, 0, 6200, 3000 }, new double[] { 6400, 0, 8400, 3000 }, new double[] { 3200, 3200, 14000, 5200 }, new double[] { 8600, 0, 14000, 3000 }, new double[] { -200, -200, 14200, 5400 } };
                List<double[]> o = new List<double[]> { new double[] { 3000, 1000, 3200, 2000 }, new double[] { 4000, 3000, 4000 + 1000 * r, 3200 }, new double[] { 6200, 1000, 6400, 2100 }, new double[] { 10000, 3000, 11000, 3200 } }; // ô cửa trong tường
                if (t1) o.Add(new double[] { -200, 3500, 0, 4700 });
                Action<double, double, double, double> net = delegate(double a, double b, double c, double d) { Them(new Line(new Point3d(x0 + a, y0 + b, 0), new Point3d(x0 + c, y0 + d, 0)) { Layer = "TUONG" }); };
                foreach (double[] p in phong)
                    foreach (double[] c in new double[][] { new double[] { p[0], p[1], p[2], p[1] }, new double[] { p[0], p[3], p[2], p[3] }, new double[] { p[0], p[1], p[0], p[3] }, new double[] { p[2], p[1], p[2], p[3] } })
                    {
                        bool ngang = c[1] == c[3]; int u = ngang ? 0 : 1; double z = c[1 - u], dau = c[u];
                        foreach (double[] q in o.Where(k => k[3 - u] - k[1 - u] == 200 && z >= k[1 - u] && z <= k[3 - u] && k[u] >= c[u] && k[u + 2] <= c[u + 2]).OrderBy(k => k[u]))
                        {
                            if (ngang) net(dau, z, q[0], z); else net(z, dau, z, q[1]);
                            dau = q[u + 2];
                        }
                        if (ngang) net(dau, z, c[2], z); else net(z, dau, z, c[3]);
                    }
                foreach (double[] q in o)
                    if (q[2] - q[0] == 200) { net(q[0], q[1], q[2], q[1]); net(q[0], q[3], q[2], q[3]); } else { net(q[0], q[1], q[0], q[3]); net(q[2], q[1], q[2], q[3]); }
                Action<double, double, double, double, double> cua = delegate(double x, double y, double goc, double sx, double sy) { Them(new BlockReference(new Point3d(x0 + x, y0 + y, 0), id) { Layer = "0", Rotation = goc, ScaleFactors = new Scale3d(sx, sy, 1) }); };
                cua(3000, 1000, Math.PI / 2, 1, 1); cua(4000, 3000, 0, r, -r); cua(10000, 3000, 0, 1, -1);
                if (t1) { cua(-200, 3500, Math.PI / 2, 0.6, 0.6); cua(-200, 4700, Math.PI / 2, -0.6, 0.6); }
                for (int i = 0; i < 10; i++) Them(new Line(new Point3d(x0 + 100, y0 + 2300 + 270 * i, 0), new Point3d(x0 + 1300, y0 + 2300 + 270 * i, 0)) { Layer = "0" });
                ChuHk(x0 + 300, y0 + 600, "BUỒNG THANG BỘ", 150); if (dem || !t1) ChuHk(x0 + 3500, y0 + 1300, dem ? "KHOANG ĐỆM" : "P. KỸ THUẬT", 200); ChuHk(x0 + 6500, y0 + 1500, "THANG MÁY", 200); ChuHk(x0 + 7000, y0 + 4000, "HÀNH LANG", 200); ChuHk(x0 + 10000, y0 + 1200, "PHÒNG HỌP", 200);
                ChuHk(x0 + 3000, -4000, t1 ? "MẶT BẰNG TẦNG 1" : "MẶT BẰNG TẦNG 2-10", 500);
            }
        }

        static void KiemTa(Editor ed)
        {
            foreach (HeTa h in PhienTangAp.He)
            {
                ed.WriteMessage("\n[THU] TAHE " + h.Loai + " khoa=" + h.Khoa + " ten=" + h.Ten() + (h.Loai == LoaiHe.KhoangDem ? " kieu=" + Hk.Chu(h.Ts, "TA_KIEU") : ""));
                foreach (CuaTa c in h.Cua) ed.WriteMessage("\n[THU] TACUA " + h.Loai + " tang=" + c.Tang.Replace(" ", "") + " loai=" + Array.IndexOf(CuaTa.LOAI, c.Loai) + " rong=" + c.Rong + " cao=" + c.Cao + " canh=" + c.Canh + " mo=" + Array.IndexOf(CuaTa.MO, c.Mo) + " khoa=" + c.Khoa + " ten=" + c.Ten);
            }
            int n = 0, bang = 0;
            using (Transaction t = ed.Document.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId i in (BlockTableRecord)t.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(ed.Document.Database), OpenMode.ForRead))
                {
                    Entity e = (Entity)t.GetObject(i, OpenMode.ForRead);
                    using (ResultBuffer rb = e.GetXDataForApplication("TKPCCC_TT"))
                        if (rb != null && rb.AsArray().Any(v => "tangap=1".Equals(v.Value))) { n++; if (e is Table) bang++; }
                }
                t.Commit();
            }
            ed.WriteMessage("\n[THU] TAVE n=" + n + " bang=" + bang);
        }

        static void MpThat(Document doc)
        {
            double[] h = Environment.GetEnvironmentVariable("TKPCCC_MP_HOP").Split(',').Select(s => double.Parse(s, CultureInfo.InvariantCulture)).ToArray();
            string dir = Environment.GetEnvironmentVariable("TKPCCC_MP_PNG"); int i = 0;
            foreach (MatBangMp mb in QuetMp(doc, h, s => s.StartsWith("BC_") || s.StartsWith("DEN_")))
            {
                List<TbMp> tb = new List<TbMp>();
                foreach (PhongMp p in mb.Phong.Where(x => x.LyDoBo == ""))
                {
                    LuoiDiem l = new LuoiDiem(p, 0.25, mb.Vach); int k = Enumerable.Range(0, l.Trong.Length).OrderByDescending(j => l.Trong[j] ? l.Cach[j] : -1).First();
                    if (l.Trong[k]) tb.Add(new TbMp { Ten = "Nguồn giả lập", X = l.X(k), Y = l.Y(k), Xt = l.X(k), Yt = l.Y(k), Mau = System.Drawing.Color.FromArgb(20, 40, 160) });
                }
                BanDoMp bd = BanDoThu(mb, tb, 0.25); bd.Ten = "NỀN MÔ PHỎNG, NGUỒN GIẢ LẬP" + (mb.Ten == "" ? "" : ", TẦNG " + mb.Ten);
                doc.Editor.WriteMessage("\n[THU] MPVE ve=" + VeMpThu(doc, bd, "THU-" + ++i) + " " + DemMp(doc.Database, 0));
                File.WriteAllBytes(Path.Combine(dir, "mat_bang_that_" + i + ".png"), AnhMoPhong.Png(bd, 2400));
            }
        }

        // ---------------- phép tính 17 độ rọi ----------------

        /// Tầng 1: hành lang 20 × 2 m, đầu trái có cửa ra ngoài, đèn giữa (10; 5), exit (0,5; 5). PHÒNG HỌP 20 × 3,8 m, cửa 1 m ở x = 2..3 ra hành lang. VĂN PHÒNG 10 × 3,8 m, cửa ở x = 1..2 ra hành lang, có bình chữa cháy;
        /// WC chỉ có cửa vào VĂN PHÒNG: không phải lối ra. Tầng 2: SẢNH 6 × 6 m có đèn giữa (43; 3), ô trống 1,4 m không cửa sang hành lang 13,8 × 2 m không đèn.
        /// Chưa có mã: hai "DEN KHAN CAP" (tên), một "AAA" có chữ EXIT trong ruột, một sơ đồ thoát nạn có chữ (không phải đèn).
        void CaDr()
        {
            Layer("TUONG");
            foreach (double[] n in new double[][] {
                new double[] { 3000,3800, 20000,3800, 20000,0, 0,0, 0,3800, 2000,3800, 2000,4000, 0,4000, 0,4400, -200,4400, -200,-200, 20200,-200, 20200,10200, -200,10200, -200,5600, 0,5600, 0,6000, 1000,6000, 1000,6200, 0,6200, 0,10000,
                    10000,10000, 10000,8500, 10200,8500, 10200,10000, 20000,10000, 20000,6200, 10200,6200, 10200,7500, 10000,7500, 10000,6200, 2000,6200, 2000,6000, 20000,6000, 20000,4000, 3000,4000, 3000,3800 },
                new double[] { 46000,2300, 46000,0, 40000,0, 40000,6000, 46000,6000, 46000,3700, 46200,3700, 46200,4000, 60000,4000, 60000,2000, 46200,2000, 46200,2300, 46000,2300 },
                new double[] { 39800,-200, 46200,-200, 46200,1800, 60200,1800, 60200,4200, 46200,4200, 46200,6200, 39800,6200, 39800,-200 } })
                for (int i = 0; i + 3 < n.Length; i += 2) Them(new Line(new Point3d(n[i], n[i + 1], 0), new Point3d(n[i + 2], n[i + 3], 0)) { Layer = "TUONG" });
            ObjectId cua = KhoiCuaThu();
            foreach (double[] c in new double[][] { new double[] { 2000, 3800, 1, -1, 0 }, new double[] { 1000, 6200, 1, 1, 0 }, new double[] { 10000, 7500, 1, 1, 90 }, new double[] { -100, 4400, 0.6, 0.6, 90 }, new double[] { -100, 5600, -0.6, 0.6, 90 } })
                Them(new BlockReference(new Point3d(c[0], c[1], 0), cua) { ScaleFactors = new Scale3d(c[2], c[3], 1), Rotation = c[4] * Math.PI / 180, Layer = "0" });
            ChuHk(12000, 1500, "PHÒNG HỌP", 250); ChuHk(14000, 8000, "WC", 250); ChuHk(14000, 4800, "HÀNH LANG", 250); ChuHk(6000, -3000, "MẶT BẰNG TẦNG 1", 500);
            ChuHk(41000, 4500, "SẢNH", 250); ChuHk(52000, 2800, "HÀNH LANG", 250); ChuHk(46000, -3000, "MẶT BẰNG TẦNG 2", 500);
            foreach (double[] p in new double[][] { new double[] { 10000, 5000 }, new double[] { 43000, 3000 } }) Them(new BlockReference(new Point3d(p[0], p[1], 0), Khoi("DEN_SUCO")) { Layer = "0" });
            Them(new BlockReference(new Point3d(500, 5000, 0), Khoi("DEN_EXIT")) { Layer = "0" });
            Them(new BlockReference(new Point3d(9000, 9000, 0), Khoi("BINH_BOT")) { Layer = "0" });
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite);
            BlockTableRecord kt = new BlockTableRecord { Name = "KIEN TRUC" }; ObjectId idKt = bt.Add(kt); tr.AddNewlyCreatedDBObject(kt, true); // tên phòng nằm trong block kiến trúc
            foreach (DBText t in new DBText[] { new DBText { TextString = "VĂN PHÒNG", Height = 250, Position = new Point3d(4000, 8500, 0), Layer = "0" }, new DBText { TextString = "+0.750", Height = 250, Position = new Point3d(14000, 9000, 0), Layer = "0" } }) { kt.AppendEntity(t); tr.AddNewlyCreatedDBObject(t, true); }
            Them(new BlockReference(Point3d.Origin, idKt) { Layer = "0" });
            foreach (string[] k in new string[][] { new string[] { "DEN KHAN CAP", "", "8000,1000", "9000,1000" }, new string[] { "AAA", "EXIT", "1000,1000" }, new string[] { "SDTN_1", "SƠ ĐỒ CHỈ DẪN THOÁT NẠN - EXIT", "3000,1000" } })
            {
                BlockTableRecord b = new BlockTableRecord { Name = k[0] }; ObjectId id = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
                List<Entity> con = new List<Entity> { new Circle(Point3d.Origin, Vector3d.ZAxis, 100) }; if (k[1] != "") con.Add(new DBText { TextString = k[1], Height = 60 });
                foreach (Entity e in con) { e.Layer = "0"; b.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); }
                foreach (string v in k.Skip(2)) { string[] o = v.Split(','); Them(new BlockReference(new Point3d(double.Parse(o[0]), double.Parse(o[1]), 0), id) { Layer = "0" }); }
            }
            Layer("DIEN CHIEU SANG"); Them(new BlockReference(new Point3d(7000, 1000, 0), bt["DEN KHAN CAP"]) { Layer = "DIEN CHIEU SANG" }); // layer đóng băng: người dùng không thấy, máy không nhắc
            ((LayerTableRecord)tr.GetObject(((LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead))["DIEN CHIEU SANG"], OpenMode.ForWrite)).IsFrozen = true;
        }

        static void KiemDr(Document doc)
        {
            Editor ed = doc.Editor;
            foreach (PhongDr p in PhienDoRoi.Phong)
                ed.WriteMessage("\n[THU] DRPHONG " + p.Tang + " loai=" + p.Loai + " dieu=" + p.Dieu.Replace(' ', '_') + " den=" + p.Den.Count(d => d.TrongPhong) + " ngoai=" + p.Den.Count(d => !d.TrongPhong) + " bien=" + p.BienBao.Count(d => d.TrongPhong) + " pt=" + p.PhuongTien.Count
                    + " ra=" + p.CuaRa.Count + " dx=" + p.DeXuat.Count + " xa=" + SoVn.Inv(p.XaNhat, 1) + " rong=" + SoVn.Inv(p.RongMay, 2) + " bo=" + p.LyDoBo.Replace(' ', '_') + " ten=" + p.Ten);
            int den = 0, dau = 0, bang = 0;
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(doc.Database), OpenMode.ForRead))
                {
                    BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference; if (br == null) continue;
                    if (br.Name == "DEN_SUCO") den++;
                    if (DauHk(br).ContainsKey("doroiden")) dau++;
                    if (DauHk(br).ContainsKey("doroi")) bang++;
                }
                tr.Commit();
            }
            ed.WriteMessage("\n[THU] KIEMDR den=" + den + " dau=" + dau + " bang=" + bang + " " + DemMp(doc.Database, 0));
            foreach (string s in PhienDoRoi.LuuY) ed.WriteMessage("\n[THU] DRLUUY " + s);
            List<string> nen = new List<string>(), viTri = new List<string>(), cg = new List<string>();
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(doc.Database), OpenMode.ForRead))
                {
                    BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference; if (br == null) continue;
                    Dictionary<string, string> xd = DauHk(br); string o = SoVn.Inv(br.Position.X, 0) + ";" + SoVn.Inv(br.Position.Y, 0);
                    if (xd.ContainsKey("mophongcg")) cg.Add(o); else if (xd.ContainsKey("mophong")) nen.Add(SoVn.Inv(br.GeometricExtents.MinPoint.X / 1000, 0)); else if (xd.ContainsKey("doroi")) viTri.Add(o);
                }
                tr.Commit();
            }
            ed.WriteMessage("\n[THU] DRLECH ve=" + Lenh.TT_DrDenDoi(doc, false) + " thuyet_minh=" + Lenh.TT_DrDenDoi(doc, true));
            ed.WriteMessage("\n[THU] DRVE so_nen=" + nen.Count + " nen=" + string.Join(",", nen.OrderBy(x => x)) + " so_bang=" + viTri.Count + " bang=" + string.Join(",", viTri) + " cg=" + string.Join(",", cg));
        }

        /// Nhà thứ hai ở x từ 100 m, cũng tên MẶT BẰNG TẦNG 1: sảnh và hành lang y như tầng 2 của nhà đầu.
        void NhaBDr()
        {
            foreach (double[] n in new double[][] {
                new double[] { 46000,2300, 46000,0, 40000,0, 40000,6000, 46000,6000, 46000,3700, 46200,3700, 46200,4000, 60000,4000, 60000,2000, 46200,2000, 46200,2300, 46000,2300 },
                new double[] { 39800,-200, 46200,-200, 46200,1800, 60200,1800, 60200,4200, 46200,4200, 46200,6200, 39800,6200, 39800,-200 } })
                for (int i = 0; i + 3 < n.Length; i += 2) Them(new Line(new Point3d(n[i] + 60000, n[i + 1], 0), new Point3d(n[i + 2] + 60000, n[i + 3], 0)) { Layer = "TUONG" });
            ChuHk(101000, 4500, "SẢNH", 250); ChuHk(112000, 2800, "HÀNH LANG", 250); ChuHk(106000, -3000, "MẶT BẰNG TẦNG 1", 500);
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite); BlockTableRecord b = new BlockTableRecord { Name = "CUM B" }; ObjectId cum = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true); // đèn chưa có mã nằm trong block khác
            BlockReference con = new BlockReference(new Point3d(200, 0, 0), bt["DEN KHAN CAP"]) { Layer = "0" }; b.AppendEntity(con); tr.AddNewlyCreatedDBObject(con, true);
            Them(new BlockReference(new Point3d(104000, 1000, 0), cum) { Layer = "0" });
        }

        /// bang: dời mọi bảng độ rọi lên 30 m. Không thì như người dùng sửa đèn đề xuất: MOVE một cái 0,5 m, COPY một cái (bản sao mang theo XData). xoa: xoá một đèn đề xuất.
        static void SuaDr(Database db, bool bang, bool xoa)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForWrite); int n = 0;
                foreach (ObjectId id in ms.Cast<ObjectId>().ToList())
                {
                    BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference; if (br == null) continue;
                    if (bang) { if (DauHk(br).ContainsKey("doroi")) { br.UpgradeOpen(); br.TransformBy(Matrix3d.Displacement(new Vector3d(0, 30000, 0))); } continue; }
                    if (!DauHk(br).ContainsKey("doroiden") || ++n > 2) continue;
                    BlockReference d = br;
                    if (xoa) { if (n == 1) { br.UpgradeOpen(); br.Erase(); } continue; }
                    if (n == 1) d.UpgradeOpen(); else { d = (BlockReference)br.Clone(); ms.AppendEntity(d); tr.AddNewlyCreatedDBObject(d, true); }
                    d.TransformBy(Matrix3d.Displacement(new Vector3d(500, 0, 0)));
                }
                tr.Commit();
            }
        }

        static void AnhDr()
        {
            int i = 0; KqDoRoi kq = PhienDoRoi.Tinh();
            foreach (BanDoMp bd in BanDoDr.Tao(kq)) File.WriteAllBytes(Path.Combine(Environment.GetEnvironmentVariable("TKPCCC_MP_PNG"), "ban_do_" + ++i + ".png"), AnhMoPhong.Png(bd, 2400));
        // ---------------- phép tính 18 âm thanh ----------------
        }

        /// Phòng họp A 10 × 6 m và kho B 8 × 6 m, tường ngăn 200 ở x = 10 m có cửa đóng 1 m (y = 2,5..3,5 m). Chuông ở mặt tường trái phòng A (0; 3), copy đè hai lần; đèn báo cháy trong A; loa âm trần giữa kho (14,2; 3).
        /// Hai block chưa có mã: một cái layer "1-6 Chuông", một cái tên vô nghĩa mà trong có chữ "6W".
        void CaAt()
        {
            Layer("TUONG"); Layer("1-6 Chuông"); KhoiCuaThu();
            Tuong(-200, -200, 18400, 6200);
            double[] n = { 10000, 2500, 10000, 0, 0, 0, 0, 6000, 10000, 6000, 10000, 3500, 10200, 3500, 10200, 6000, 18200, 6000, 18200, 0, 10200, 0, 10200, 2500, 10000, 2500 };
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite);
            Them(new BlockReference(new Point3d(10000, 2500, 0), bt["CUA_THU"]) { Layer = "0", Rotation = Math.PI / 2 });
            ChuHk(3000, 4500, "PHÒNG HỌP A", 250); ChuHk(13000, 1500, "ZONE 1", 250); ChuHk(6000, -3000, "MẶT BẰNG TẦNG 1", 500);
            ChenKhoi("BC_CHUONG", 0, 3000); ChenKhoi("BC_CHUONG", 0, 3000); ChenKhoi("BC_DEN", 5000, 5900); ChenKhoi("BC_LOA_TRAN", 14200, 3000);
            ChenKhoi("A$C1", 15000, 5000).Layer = "1-6 Chuông";
            BlockTableRecord b = new BlockTableRecord { Name = "A$C2" }; ObjectId id = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
            MText t = new MText { Contents = "6W", TextHeight = 200, Layer = "0" }; b.AppendEntity(t); tr.AddNewlyCreatedDBObject(t, true);
            Them(new BlockReference(new Point3d(16000, 1000, 0), id) { Layer = "0" });
            // Ký hiệu ghép ba lớp, tên ngoài vô nghĩa: phải nêu tên block ngoài cùng vì PCCC_GAN gán cho nó
            BlockTableRecord trong = new BlockTableRecord { Name = "NUT NHAN KHAN" }, giua = new BlockTableRecord { Name = "FGFD" }, ngoaiB = new BlockTableRecord { Name = "FDS" };
            foreach (BlockTableRecord x in new BlockTableRecord[] { trong, giua, ngoaiB }) { bt.Add(x); tr.AddNewlyCreatedDBObject(x, true); }
            Circle vong = new Circle(Point3d.Origin, Vector3d.ZAxis, 100) { Layer = "0" }; trong.AppendEntity(vong); tr.AddNewlyCreatedDBObject(vong, true);
            foreach (BlockTableRecord[] x in new BlockTableRecord[][] { new BlockTableRecord[] { giua, trong }, new BlockTableRecord[] { ngoaiB, giua } }) { BlockReference l = new BlockReference(Point3d.Origin, x[1].ObjectId) { Layer = "0" }; x[0].AppendEntity(l); tr.AddNewlyCreatedDBObject(l, true); }
            Them(new BlockReference(new Point3d(2000, 1000, 0), ngoaiB.ObjectId) { Layer = "0" }); Them(new BlockReference(new Point3d(3000, 1000, 0), ngoaiB.ObjectId) { Layer = "0" });
            // Tường ngăn và tên phòng nằm trong block kiến trúc, chữ ZONE nằm ngoài: tên phải là KHO B
            BlockTableRecord kt = new BlockTableRecord { Name = "KT_THU" }; ObjectId idKt = bt.Add(kt); tr.AddNewlyCreatedDBObject(kt, true);
            DBText tk = new DBText { TextString = "KHO B", Height = 250, Position = new Point3d(12500, 4500, 0), Layer = "0" }; kt.AppendEntity(tk); tr.AddNewlyCreatedDBObject(tk, true);
            for (int i = 0; i + 3 < n.Length; i += 2) { Line l = new Line(new Point3d(n[i], n[i + 1], 0), new Point3d(n[i + 2], n[i + 3], 0)) { Layer = "TUONG" }; kt.AppendEntity(l); tr.AddNewlyCreatedDBObject(l, true); }
            Them(new BlockReference(Point3d.Origin, idKt) { Layer = "0" });
            // Ký hiệu tô đặc 0,5 x 0,5 m đứng rời giữa phòng A: không được chắn âm
            Hatch hk = new Hatch { Layer = "TUONG" }; Them(hk); hk.SetHatchPattern(HatchPatternType.PreDefined, "SOLID");
            hk.AppendLoop(HatchLoopTypes.Polyline, new Point2dCollection { new Point2d(5000, 2750), new Point2d(5500, 2750), new Point2d(5500, 3250), new Point2d(5000, 3250), new Point2d(5000, 2750) }, new DoubleCollection { 0, 0, 0, 0, 0 });
            hk.EvaluateHatch(true);
        }

        /// Phương án cũ còn nằm trên layer không hiện: chuông ở kho, block nghi là chuông. Không được đếm, không nhắc gán mã.
        void AnAt()
        {
            LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForWrite);
            foreach (string l in new string[] { "CHUONG CU TAT", "CHUONG CU BANG" })
            {
                LayerTableRecord r = new LayerTableRecord { Name = l, IsOff = l == "CHUONG CU TAT", IsFrozen = l != "CHUONG CU TAT" }; lt.Add(r); tr.AddNewlyCreatedDBObject(r, true);
                double x = l == "CHUONG CU TAT" ? 12000 : 16000; ChenKhoi("BC_CHUONG", x, 5900).Layer = l; ChenKhoi("CHUONG CU", x, 1000).Layer = l;
            }
        }

        /// Cùng tầng 1 hai mặt bằng: báo cháy (bản gốc, bỏ loa) và loa (bản chép sang phải 40 m, bỏ chuông).
        void HaiMatBangAt()
        {
            using (ObjectIdCollection ids = new ObjectIdCollection(ms.Cast<ObjectId>().Where(x => !x.IsErased).ToArray())) using (IdMapping map = new IdMapping())
            {
                db.DeepCloneObjects(ids, ms.ObjectId, map, false);
                foreach (ObjectId x in ids) XoaKhoiAt(x, "BC_LOA_TRAN");
                foreach (IdPair p in map) if (p.IsCloned && p.IsPrimary) { ((Entity)tr.GetObject(p.Value, OpenMode.ForWrite)).TransformBy(Matrix3d.Displacement(new Vector3d(40000, 0, 0))); XoaKhoiAt(p.Value, "BC_CHUONG"); }
            }
        }
        void XoaKhoiAt(ObjectId id, string ten) { BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference; if (br != null && br.Name == ten) { br.UpgradeOpen(); br.Erase(); } }

        /// Người dùng dời (chep = false) hoặc chép thêm thiết bị lệnh vẽ đặt gần nhất.
        static void DoiAt(Document doc, bool chep, Vector3d d)
        {
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(doc.Database), OpenMode.ForWrite);
                BlockReference br = ms.Cast<ObjectId>().Select(x => tr.GetObject(x, OpenMode.ForRead) as BlockReference).Last(x => x != null && DauHk(x).ContainsKey("amthanhdx")); br.UpgradeOpen();
                if (chep) { BlockReference c = (BlockReference)br.Clone(); c.TransformBy(Matrix3d.Displacement(d)); ms.AppendEntity(c); tr.AddNewlyCreatedDBObject(c, true); } else br.TransformBy(Matrix3d.Displacement(d));
                tr.Commit();
            }
        }

        /// KIEMATDOI, KIEMATCHEP: dời, chép thiết bị đề xuất đã vẽ. KIEMATGO, KIEMATXOA: gõ cao riêng 2,4 m cho chuông đầu tiên, xoá chuông đó khỏi bản vẽ. KIEMAT: phiên + số thứ đã vẽ. KIEMATDX: nhận đề xuất cả hai hệ. KIEMATCUA: cửa đóng giảm 20 dB, mức chuông trong kho thẳng qua cửa và lệch cửa.
        /// KIEMATTEN: đổi tên block theo biến TKPCCC_AT_MA "tên cũ=mã;..." (bản vẽ thật); KIEMATON: gõ ồn nền karaoke; KIEMATPNG: ảnh bản đồ vào TKPCCC_MP_PNG.
        static void KiemAt(Document doc, string viec)
        {
            Editor ed = doc.Editor; Func<double, int, string> S = (x, n) => double.IsInfinity(x) ? "-vc" : SoVn.Inv(x, n);
            if (viec == "DX")
                foreach (HeAm he in new HeAm[] { HeAm.Coi, HeAm.Loa })
                {
                    if (he == HeAm.Loa && !PhienAmThanh.CoHe(he)) continue;
                    KqDeXuatAm d = PhienAmThanh.DeXuat(he);
                    ed.WriteMessage("\n[THU] ATDX he=" + he + " them=" + PhienAmThanh.NhanDeXuat(d) + " doi=" + d.DoiNac.Count + " khong=" + d.KhongDat.Count + " loi=" + d.Loi.Count + " | " + string.Join(" | ", d.Loi.Concat(d.KhongDat).Concat(d.TomTat).Take(30)));
                    foreach (NguonAm g in d.Them) ed.WriteMessage("\n[THU] ATDXTB he=" + he + " ma=" + g.Ma + " x=" + S(g.X + PhienAmThanh.Mb[g.Mb].GocX, 2) + " y=" + S(g.Y + PhienAmThanh.Mb[g.Mb].GocY, 2) + " phong=" + PhienAmThanh.Mb[g.Mb].Phong[g.Phong].Nhan);
                }
            else if (viec == "CUA")
            {
                ThamSo t = PhienAmThanh.Tim(PhienAmThanh.Ts, "AT_DL_CUA"); t.GiaTri = "20"; t.Nguon = NguonSo.Nhap;
                MatBangAm m = PhienAmThanh.Mb[0]; Func<double, double, double> f = PhienAmThanh.Truong(HeAm.Coi, 0, m.Phong.FindIndex(p => p.Ten.StartsWith("KHO")));
                ed.WriteMessage("\n[THU] ATCUA thang=" + S(f(14 - m.GocX, 3 - m.GocY), 2) + " lech=" + S(f(14 - m.GocX, 5.5 - m.GocY), 2));
                t.GiaTri = ""; t.Nguon = NguonSo.MacDinh;
            }
            else if (viec == "DOI") DoiAt(doc, false, new Vector3d(0, -700, 0));
            else if (viec == "GO") PhienAmThanh.Mb[0].Nguon.Find(g => g.Ma == "BC_CHUONG").Cao = "2,4";
            else if (viec == "XOA")
                using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
                {
                    ObjectId id; doc.Database.TryGetObjectId(new Handle(Convert.ToInt64(PhienAmThanh.Mb[0].Nguon.Find(g => g.Ma == "BC_CHUONG").Khoa, 16)), out id);
                    BlockReference br = (BlockReference)tr.GetObject(id, OpenMode.ForWrite);
                    foreach (ObjectId x in ((BlockTableRecord)tr.GetObject(br.BlockId, OpenMode.ForRead)).Cast<ObjectId>().ToList()) { BlockReference b = tr.GetObject(x, OpenMode.ForRead) as BlockReference; if (b != null && x != id && b.Name == br.Name && b.Position.DistanceTo(br.Position) < 1) { b.UpgradeOpen(); b.Erase(); } }     // cả bản copy đè
                    br.Erase(); tr.Commit();
                }
            else if (viec == "CHEP") DoiAt(doc, true, new Vector3d(-1500, -1000, 0));
            else if (viec == "ON") { ThamSo t = PhienAmThanh.Tim(PhienAmThanh.DamBaoThamSo(), "AT_ON_NHAC"); t.GiaTri = "60"; t.Nguon = NguonSo.Nhap; }
            else if (viec == "TEN")
                using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
                {
                    BlockTable bt = (BlockTable)tr.GetObject(doc.Database.BlockTableId, OpenMode.ForRead);
                    foreach (string c in Environment.GetEnvironmentVariable("TKPCCC_AT_MA").Split(';'))
                    {
                        string[] k = c.Split('='); int n = 0;
                        // đổi tên bản chèn sang block mới mang mã, ruột là block cũ: block ẩn danh không đổi tên được
                        BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                        foreach (ObjectId id in ms.Cast<ObjectId>().ToList())
                        {
                            BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                            if (br == null || ((BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead)).Name != k[0]) continue;
                            if (!bt.Has(k[1]))
                            {
                                bt.UpgradeOpen(); BlockTableRecord b = new BlockTableRecord { Name = k[1] }; bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
                                BlockReference con = new BlockReference(Point3d.Origin, br.BlockTableRecord); b.AppendEntity(con); tr.AddNewlyCreatedDBObject(con, true); bt.DowngradeOpen();
                            }
                            br.UpgradeOpen(); br.BlockTableRecord = bt[k[1]]; n++;
                        }
                        ed.WriteMessage("\n[THU] ATTEN " + k[1] + "=" + n);
                    }
                    tr.Commit();
                }
            else if (viec.StartsWith("PNG"))
            {
                KqAmThanh kq = PhienAmThanh.Tinh(); BanDoAt.GanAnh(kq);
                if (kq.So != null && kq.So.AnhPng != null) File.WriteAllBytes(Environment.GetEnvironmentVariable("TKPCCC_MP_PNG").Replace(".png", viec.Substring(3) + ".png"), kq.So.AnhPng);
                ed.WriteMessage("\n[THU] ATPNG " + (kq.So == null ? "khong" : "co") + " " + PhienAmThanh.KqJson(kq));
            }
            else
            {
                foreach (MatBangAm m in PhienAmThanh.Mb)
                {
                    foreach (PhongAm p in m.Phong) ed.WriteMessage("\n[THU] ATPHONG diem=" + p.Diem.Count + " tuong=" + p.Tuong.Count + " den=" + (p.CoDen ? 1 : 0) + " dt=" + S(p.Dt, 1) + " kiem=" + (p.DuocKiem ? 1 : 0) + " loai=" + PhienAmThanh.LoaiCua(p).Ma + " ten=" + p.Nhan);
                    foreach (NguonAm g in m.Nguon) ed.WriteMessage("\n[THU] ATNGUON ma=" + g.Ma + " x=" + S(g.X + m.GocX, 2) + " y=" + S(g.Y + m.GocY, 2) + " khoa=" + (g.Khoa == "" ? 0 : 1) + " dx=" + (g.DeXuat ? 1 : 0) + " phong=" + (g.Phong < 0 ? "ngoai" : m.Phong[g.Phong].Nhan));
                }
                Dictionary<string, int> dem = new Dictionary<string, int>(); string bang = "";
                using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
                {
                    Action<string> cong = k => { int n; dem.TryGetValue(k, out n); dem[k] = n + 1; };
                    foreach (string k in new string[] { "chuong", "loa", "dau", "nen_COI", "nen_LOA", "bang" }) dem[k] = 0;
                    foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(doc.Database), OpenMode.ForRead))
                    {
                        Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead); BlockReference br = e as BlockReference; Dictionary<string, string> xd = DauHk(e); string v;
                        if (e is Table) { if (xd.ContainsKey("amthanh")) cong("bang"); continue; }
                        if (br == null) continue;
                        string ten = ((BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead)).Name;
                        if (ten == "BC_CHUONG") cong("chuong"); if (ten == "BC_LOA_TRAN") cong("loa"); if (xd.ContainsKey("amthanhdx")) cong("dau");
                        if (xd.TryGetValue("mophong", out v) && !xd.ContainsKey("mophongcg")) { cong("nen_" + v.Substring(3, 3)); bang += v + "@" + e.Layer + ((LayerTableRecord)tr.GetObject(e.LayerId, OpenMode.ForRead)).IsFrozen + ";"; }
                    }
                    tr.Commit();
                }
                ed.WriteMessage("\n[THU] ATVE " + string.Join(" ", dem.Select(k => k.Key + "=" + k.Value)) + " ban_do=" + bang);
            }
        }

        /// Block cửa một cánh 1 m: bản lề ở gốc, đóng dọc +X, mở về +Y.
        ObjectId KhoiCuaThu()
        {
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite);
            if (bt.Has("CUA_THU")) return bt["CUA_THU"];
            BlockTableRecord b = new BlockTableRecord(); b.Name = "CUA_THU";
            ObjectId id = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
            foreach (Entity e in new Entity[] { new Arc(Point3d.Origin, 1000, 0, Math.PI / 2), new Line(Point3d.Origin, new Point3d(0, 1000, 0)) }) { e.Layer = "0"; b.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); }
            return id;
        }

        /// Tầng 1: hành lang 20 × 2 m giữa hai dãy phòng ngủ, đầu trái có cửa hai cánh 1,2 m ra ngoài mà hai nét tường vẽ suốt qua ô cửa, đầu phải tường đặc.
        /// Tầng 2: hành lang 20 × 2 m chạy dọc mặt ngoài phía dưới, thang ngoài nhà 6 m áp giữa mặt ngoài đó (x = 47..53 m). Hai đầu hành lang rẻ hơn mà không đặt được: đầu trái là cửa sổ 1,6 m
        /// (nét tường chạy suốt, khung là một polyline kín đúng bề dày tường, một nét kính ở giữa), đầu phải có cột dẹt 0,2 × 1 m giữa tường.
        /// Tầng 3: hành lang 20 × 2 m giữa hai dãy phòng, đầu trái toàn cửa sổ, đầu phải cửa sổ chừa 0,6 m tường: ống rộng hơn mảng đó, phải quay đứng.
        void CuaHk()
        {
            Layer("TUONG");
            Action<double, double, double, double> net = delegate(double x0, double y0, double x1, double y1) { Line l = new Line(new Point3d(x0, y0, 0), new Point3d(x1, y1, 0)); l.Layer = "TUONG"; Them(l); };
            Tuong(0, 0, 20000, 3800); Tuong(0, 6200, 20000, 10000);
            net(-200, -200, 20200, -200); net(20200, -200, 20200, 10200); net(20200, 10200, -200, 10200);
            net(0, 4000, 20000, 4000); net(20000, 4000, 20000, 6000); net(20000, 6000, 0, 6000);
            net(-200, -200, -200, 4400); net(-200, 4400, 0, 4400); net(0, 4400, 0, 4000);      // má dưới của cửa
            net(-200, 10200, -200, 5600); net(-200, 5600, 0, 5600); net(0, 5600, 0, 6000);     // má trên
            net(0, 4400, 0, 5600); net(-200, 4400, -200, 5600);
            ObjectId id = KhoiCuaThu();
            foreach (int k in new int[] { 1, -1 }) { BlockReference br = new BlockReference(new Point3d(-100, k > 0 ? 4400 : 5600, 0), id); br.ScaleFactors = new Scale3d(0.6 * k, 0.6, 1); br.Rotation = Math.PI / 2; br.Layer = "0"; Them(br); }
            ChuHk(3000, 1500, "PHÒNG NGỦ 1", 250); ChuHk(3000, 8000, "PHÒNG NGỦ 2", 250); ChuHk(9000, 4800, "HÀNH LANG", 250); ChuHk(6000, -3000, "MẶT BẰNG TẦNG 1", 500);
            Tuong(39800, -200, 60200, 6200); Tuong(40000, 0, 60000, 2000); Tuong(40000, 2200, 60000, 6000);
            for (int x = 47000; x <= 53000; x += 300) { Line l = new Line(new Point3d(x, -1500, 0), new Point3d(x, -250, 0)); l.Layer = "0"; Them(l); }
            Tuong(79800, -200, 100200, 10200); Tuong(80000, 0, 100000, 3800); Tuong(80000, 4000, 100000, 6000); Tuong(80000, 6200, 100000, 10000);
            foreach (double[] h in new double[][] { new double[] { 39800, 200, 40000, 1800 }, new double[] { 60000, 500, 60200, 1500 }, new double[] { 79800, 4000, 80000, 6000 }, new double[] { 100000, 4600, 100200, 6000 } })
            {
                Polyline o = new Polyline(); o.Layer = "0"; o.Closed = true;
                for (int i = 0; i < 4; i++) o.AddVertexAt(i, new Point2d(h[i == 1 || i == 2 ? 2 : 0], h[i < 2 ? 1 : 3]), 0, 0, 0);
                Them(o);
            }
            net(39900, 250, 39900, 1750); net(79900, 4050, 79900, 5950); net(100100, 4650, 100100, 5950);
            ChuHk(83000, 1500, "PHÒNG NGỦ 4", 250); ChuHk(83000, 8000, "PHÒNG NGỦ 5", 250); ChuHk(89000, 4800, "HÀNH LANG", 250); ChuHk(86000, -3000, "MẶT BẰNG TẦNG 3", 500);
            ChuHk(43000, 4000, "PHÒNG NGỦ 3", 250); ChuHk(49000, 800, "HÀNH LANG", 250); ChuHk(46000, -3500, "MẶT BẰNG TẦNG 2", 500);
            ThamSo t = Hk.Tim(TKPCCC.Lenh.TT_HkCongTrinh(), "HK_TANG"); t.GiaTri = "3"; t.Nguon = NguonSo.Nhap;
        }

        /// Năm mặt bằng rời, x = -50, 0, 100, 250, 350 m; tường dày 0,2 m.
        void LoHk(bool met)
        {
            Layer("TUONG");
            Action<double, double, double, double> phong = delegate(double x0, double y0, double x1, double y1) { Tuong(x0, y0, x1, y1); };
            foreach (int x in new int[] { -50000, 0 }) { phong(x - 200, -200, x + 4200, 3200); phong(x, 0, x + 4000, 3000); ChuHk(x + 800, 1400, "PHÒNG NGỦ", 250); ChuHk(x, -3000, x == 0 ? "MẶT BẰNG TẦNG 1" : "MẶT BẰNG TẦNG 4", 500); }
            // Kho 4.000 m²: nửa trái chỉ tường nam có hai cửa sổ, nửa phải cửa sổ dày khắp ba mặt, không chỗ nào cách đủ 5 m
            phong(99800, -200, 180200, 50200); phong(100000, 0, 180000, 50000);
            Layer("KINH_THU"); Layer("TAT_THU");
            ((LayerTableRecord)tr.GetObject(((LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead))["TAT_THU"], OpenMode.ForWrite)).IsOff = true;
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite);
            BlockTableRecord b = new BlockTableRecord(); b.Name = "CS_THU"; ObjectId id = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
            foreach (Entity e in new Entity[] { KhungHk(0, 0, 3000, 200), new Line(new Point3d(-1500, 0, 0), new Point3d(1500, 0, 0)) }) { e.Layer = "KINH_THU"; b.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); }
            Action<double, double, double> cuaSo = delegate(double x, double y, double g) { BlockReference br = new BlockReference(new Point3d(x, y, 0), id); br.Rotation = g; br.Layer = y < 0 && x > 130000 ? "TAT_THU" : "0"; Them(br); }; // hàng cửa sổ tường nam nửa phải: layer tắt, nét con vẫn hiện
            cuaSo(104000, -100, 0); cuaSo(112000, -100, 0);
            for (int i = 0; i < 6; i++) { cuaSo(137000 + 8000 * i, -100, 0); cuaSo(137000 + 8000 * i, 50100, 0); cuaSo(180100, 5000 + 8000 * i, Math.PI / 2); }
            ChuHk(120000, 24000, "KHO", 500); ChuHk(130000, -4000, "MẶT BẰNG TẦNG 2", 500);
            phong(249800, -200, 280200, 2200); phong(250000, 0, 280000, 2000); ChuHk(262000, 800, "HÀNH LANG", 250); ChuHk(262000, -3000, "MAËT BAÈNG TAÀNG HAÀM", 500);
            phong(349800, -200, 380200, 12400); phong(350000, 0, 380000, 2000); phong(350000, 2200, 380000, 12200); ChuHk(352000, 800, "HÀNH LANG", 250); ChuHk(360000, 7000, "HỘI TRƯỜNG", 250);
            phong(364000, -4000, 366000, -2000); ChuHk(364300, -3100, "HỘP KT", 250); ChuHk(360000, -8000, "MẶT BẰNG TẦNG 3", 500);
            ThamSo t = Hk.Tim(TKPCCC.Lenh.TT_HkCongTrinh(), "HK_TANG"); t.GiaTri = "4"; t.Nguon = NguonSo.Nhap;
            if (!met) return;
            foreach (ObjectId i in ms) ((Entity)tr.GetObject(i, OpenMode.ForWrite, false, true)).TransformBy(Matrix3d.Scaling(0.001, Point3d.Origin));
        }

        void KiemLo(Editor ed, string ca)
        {
            List<string> mien = new List<string>(), kt = new List<string>(); int sua = 0;
            using (tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead); Dictionary<string, string> xd = DauHk(e); DBText t = e as DBText; MText mt = e as MText; AlignedDimension d = e as AlignedDimension; string ten, hk;
                    string chu = t != null ? t.TextString : mt != null ? mt.Text : "";
                    if (ca == "KIEMLO")
                    {
                        if (chu.Contains("KHÔNG HÚT KHÓI")) { Point3d p = TamHk(e); mien.Add(string.Format(CultureInfo.InvariantCulture, "{0:0},{1:0}", p.X, p.Y)); }
                        if (d != null && xd.ContainsKey("hkphu")) { DBObjectCollection no = new DBObjectCollection(); d.Explode(no); foreach (DBObject x in no) { MText c = x as MText; if (c != null) kt.Add(c.Text.Trim()); x.Dispose(); } } // đúng chữ in ra
                        continue;
                    }
                    string khoa = xd.ContainsKey("hkten") ? "hkten" : "hkphu";
                    if (!xd.TryGetValue(khoa, out ten)) continue;
                    if (ca == "HKSUALECH" && t != null && ten == "HK-T3-HL" && xd.ContainsKey("lech") && sua == 0) { t.UpgradeOpen(); t.TextString = "900x400 EI30"; sua++; }
                    if (ca != "HKNHAP" || ten != "HK-T2-K-K2") continue;
                    e.UpgradeOpen(); sua++;
                    if (xd.TryGetValue("hk", out hk) && hk == "quat") { e.Erase(); continue; }
                    xd[khoa] = "HK-T2-K-K1"; typeof(TKPCCC.Lenh).GetMethod("TT_GhiXData", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[] { db, tr, e, xd });
                }
                tr.Commit();
            }
            kt.Sort(StringComparer.Ordinal);
            if (ca == "KIEMLO") ed.WriteMessage("\n[THU] KIEMLO mien=" + string.Join(";", mien) + " kt=" + string.Join(";", kt)); else ed.WriteMessage("\n[THU] " + (sua > 0 ? ca + " " + sua : "LOI " + ca + ": khong thay gi de sua"));
        }

        void Tuong(double x0, double y0, double x1, double y1)
        {
            double[] x = { x0, x1, x1, x0 }, y = { y0, y0, y1, y1 };
            for (int i = 0; i < 4; i++) { Line l = new Line(new Point3d(x[i], y[i], 0), new Point3d(x[(i + 1) % 4], y[(i + 1) % 4], 0)); l.Layer = "TUONG"; Them(l); }
        }

        /// HKCOPY: COPY mặt bằng trái (mọi thứ có mép trái dưới x = 35 m, kể cả hệ hút khói, bảng) lên 80 m. HKBOTEN: xoá chữ tên mặt bằng. HKTHEM: thêm KHO 8 × 6 m trong mặt bằng trái, chưa có vùng.
        void SuaMatBang(string ca)
        {
            using (tr = db.TransactionManager.StartTransaction())
            using (ObjectIdCollection ids = new ObjectIdCollection())
            using (IdMapping map = new IdMapping())
            {
                ObjectId idMs = SymbolUtilityServices.GetBlockModelSpaceId(db);
                ms = (BlockTableRecord)tr.GetObject(idMs, ca == "HKTHEM" ? OpenMode.ForWrite : OpenMode.ForRead);
                foreach (ObjectId id in ms)
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead); DBText t = e as DBText;
                    if (ca == "HKBOTEN" && t != null && t.TextString.StartsWith("MẶT BẰNG")) { t.UpgradeOpen(); t.Erase(); }
                    double x = 0; try { x = e.GeometricExtents.MinPoint.X; } catch (System.Exception) { }
                    if (ca == "HKCOPY" && (x < 35000 || DauHk(e).ContainsKey("hkphu")) && !(t != null && t.TextString == "KHUNG TÊN")) ids.Add(id);
                }
                if (ca == "HKTHEM") { Tuong(22000, 0, 30000, 6000); Tuong(21800, -200, 30200, 6200); ChuHk(24000, 3000, "KHO SÁCH", 250); }
                if (ids.Count > 0)
                {
                    db.DeepCloneObjects(ids, idMs, map, false);
                    foreach (IdPair p in map) if (p.IsCloned && p.IsPrimary) ((Entity)tr.GetObject(p.Value, OpenMode.ForWrite, false, true)).TransformBy(Matrix3d.Displacement(new Vector3d(0, 80000, 0)));
                }
                tr.Commit();
            }
        }

        /// HKRANH: kéo cạnh phải ranh hội trường tầng 1 của HKTD vào 3 m (200 còn 170 m²). HKQUATXA: kéo quạt hệ HK-T1-P xuống 40 m.
        void KeoHk(bool ranh, string he = "HK-T1-P", double len = -40000, double phai = 0)
        {
            using (tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead); Polyline p = e as Polyline; Dictionary<string, string> xd = DauHk(e); string hk, ten;
                    if (ranh && p != null && p.Layer == "PCCC_VUNG" && p.GeometricExtents.MaxPoint.X < 21000)
                    {
                        p.UpgradeOpen();
                        for (int i = 0; i < p.NumberOfVertices; i++) { Point2d v = p.GetPoint2dAt(i); if (v.X > 19000) p.SetPointAt(i, new Point2d(v.X - 3000, v.Y)); }
                    }
                    else if (!ranh && xd.TryGetValue("hk", out hk) && hk == "quat" && xd.TryGetValue("hkten", out ten) && ten == he) { e.UpgradeOpen(); e.TransformBy(Matrix3d.Displacement(new Vector3d(phai, len, 0))); }
                }
                tr.Commit();
            }
        }

        /// Mọi thứ trên bản vẽ và từng hệ theo tên (đếm quạt, miệng, tim ống, phần phụ, bảng; chỗ quạt), hệ đang mở trong phiên. Hai dòng bằng nhau là bản vẽ và phiên y như nhau.
        void KiemHe(Editor ed)
        {
            SortedDictionary<string, int[]> he = new SortedDictionary<string, int[]>(StringComparer.Ordinal); Dictionary<string, string> cho = new Dictionary<string, string>();
            int tong = 0, vung = 0, lop = 0; List<string> co = new List<string>();
            using (tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead)) lop++;
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead);
                    tong++; if (e.Layer == "PCCC_VUNG") vung++;
                    Dictionary<string, string> xd = DauHk(e); string ten, hk;
                    if (!xd.TryGetValue("hkten", out ten) && !xd.TryGetValue("hkphu", out ten)) continue;
                    int[] n; if (!he.TryGetValue(ten, out n)) { he[ten] = n = new int[5]; cho[ten] = ""; }
                    xd.TryGetValue("hk", out hk);
                    n[hk == "quat" ? 0 : hk == "mieng" ? 1 : hk == "tuyen" ? 2 : e is Table ? 4 : 3]++;
                    if (hk != "quat") continue;
                    Point3d p = TamHk(e); cho[ten] += string.Format(CultureInfo.InvariantCulture, "@{0:0},{1:0}", p.X, p.Y);
                    double r = 0, c = 0;                                // 0: khối tĩnh người dùng thay vào
                    if (e is BlockReference) using (DynamicBlockReferencePropertyCollection ds = ((BlockReference)e).DynamicBlockReferencePropertyCollection) foreach (DynamicBlockReferenceProperty q in ds) { if (q.PropertyName == "Rong") r = (double)q.Value; else if (q.PropertyName == "Cao") c = (double)q.Value; }
                    co.Add(string.Format(CultureInfo.InvariantCulture, "{0}:{1:0}x{2:0}", ten, r, c));
                }
                tr.Commit();
            }
            string s = "";
            foreach (KeyValuePair<string, int[]> p in he) s += " " + p.Key + "=" + string.Join("/", Array.ConvertAll(p.Value, delegate(int x) { return x.ToString(); })) + cho[p.Key];
            KqHk kq = PhienHutKhoi.Tinh();
            ed.WriteMessage("\n[THU] KIEMHE tong=" + tong + " vung=" + vung + " lop=" + lop + s + string.Format(CultureInfo.InvariantCulture, " phien={0}:{1:0.0}:{2}", PhienHutKhoi.TenHe(), kq.HCan, string.Join(",", TKPCCC.Lenh.TT_HkDsHe().ToArray())) + " quat=" + string.Join(",", co.ToArray()));
        }

        void ChuHk(double x, double y, string chu, double cao)
        {
            DBText t = new DBText(); t.Position = new Point3d(x, y, 0); t.Height = cao; t.TextString = chu; t.Layer = "0";
            Them(t);
        }

        static Polyline KhungHk(double x, double y, double rong, double cao)
        {
            Polyline p = new Polyline();
            p.AddVertexAt(0, new Point2d(x - rong / 2, y - cao / 2), 0, 0, 0); p.AddVertexAt(1, new Point2d(x + rong / 2, y - cao / 2), 0, 0, 0);
            p.AddVertexAt(2, new Point2d(x + rong / 2, y + cao / 2), 0, 0, 0); p.AddVertexAt(3, new Point2d(x - rong / 2, y + cao / 2), 0, 0, 0);
            p.Closed = true;
            return p;
        }

        /// Tuyến ca tầng hầm (CHOT mục 15) dời lên y = 20 m, người dùng tự vẽ trên layer đang khoá: LINE, ARC bo 0,4 m, polyline vẽ lật (Normal −Z) có góc bo; hai miệng polyline, một miệng block lệch điểm chèn.
        void HamHk()
        {
            const double y0 = 20000;
            Layer("HK_KHOA");
            List<Entity> ds = new List<Entity>();
            ds.Add(new Line(new Point3d(0, y0, 0), new Point3d(998, y0, 0)));
            ds.Add(new Arc(new Point3d(998, y0 + 400, 0), 400, 1.5 * Math.PI, 0));
            Polyline lat = new Polyline();
            lat.Normal = new Vector3d(0, 0, -1); // hệ của đối tượng: X đổi dấu, chiều cung đổi dấu
            lat.AddVertexAt(0, new Point2d(-1398, y0 + 400), 0, 0, 0); lat.AddVertexAt(1, new Point2d(-1398, y0 + 2282), Math.Tan(Math.PI / 8), 0, 0);
            lat.AddVertexAt(2, new Point2d(-1798, y0 + 2682), 0, 0, 0); lat.AddVertexAt(3, new Point2d(-10475, y0 + 2682), 0, 0, 0);
            ds.Add(lat);
            ds.Add(KhungHk(0, y0, 400, 200)); ds.Add(KhungHk(3011, y0 + 2682, 400, 200));
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite);
            BlockTableRecord b = new BlockTableRecord(); b.Name = "MIENG_HUT";
            ObjectId idB = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
            Polyline k = KhungHk(5000, 3000, 400, 200); k.Layer = "0";
            b.AppendEntity(k); tr.AddNewlyCreatedDBObject(k, true);
            ds.Add(new BlockReference(new Point3d(8015 - 5000, y0 + 2682 - 3000, 0), idB));
            foreach (Entity e in ds) { e.Layer = "HK_KHOA"; Them(e); }
            LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
            ((LayerTableRecord)tr.GetObject(lt["HK_KHOA"], OpenMode.ForWrite)).IsLocked = true;
            string[] gt = { "HK_Q", "2000", "HK_CO", "400x200", "HK_R", "0,9", "HK_D", "290", "HK_H", "250" };
            for (int i = 0; i < gt.Length; i += 2) NhapHk(gt[i], gt[i + 1]);
        }

        static void NhapHk(string ma, string gt) { ThamSo t = Hk.Tim(PhienHutKhoi.DamBaoThamSo(), ma); t.GiaTri = gt; t.Nguon = NguonSo.Nhap; }

        void DauBaoHk()
        {
            DauTt("DAU_LA", 4500, 22682, "MA_VT", "BC_KHOI");
            Layer("PCCC_BC_KHOI"); ChenKhoi("DAU_TRAN", 6500, 22682).Layer = "PCCC_BC_KHOI";
            BlockReference b = ChenKhoi("MIENG_B", 5500, 22682);
            GhiXd(b, "sodo=hutkhoi", "hk=mieng", "hkten=HK-09", "may=1");
        }

        /// Ghi XData của plugin. Bộ đệm phải Dispose ngay: để .NET tự dọn ở luồng khác thì accoreconsole sập, lúc có lúc không.
        static void GhiXd(Entity e, params string[] cap)
        {
            using (ResultBuffer rb = new ResultBuffer(new TypedValue((int)DxfCode.ExtendedDataRegAppName, APP)))
            {
                foreach (string s in cap) rb.Add(new TypedValue((int)DxfCode.ExtendedDataAsciiString, s));
                e.XData = rb;
            }
        }

        static ObjectId miengHk; static Vector3d hoHk; // miệng HKKEO đã kéo, chỗ HKHO đã dời

        void SuaHk(Editor ed, string ca)
        {
            using (tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                if (ca == "HKHAM") { XoaPhienHk(); HamHk(); }
                else if (ca == "HKDAUBAO") DauBaoHk();
                else if (ca == "HKHAMM")
                {
                    XoaPhienHk(); HamHk();
                    foreach (ObjectId id in ms) ((Entity)tr.GetObject(id, OpenMode.ForWrite, false, true)).TransformBy(Matrix3d.Scaling(0.001, Point3d.Origin));
                    db.Insunits = UnitsValue.Meters;
                }
                else if (ca.StartsWith("HKRONG")) KeoRongHk(double.Parse(ca.Substring(6), CultureInfo.InvariantCulture));
                else if (ca == "HKPHONG") KeoRongHk(double.NaN);
                else if (ca == "HKLA") KhoiTinhHk("HK_CO");
                else if (ca == "HKTRA") GoiLenh("TT_HkTraMau", "HK_CO");
                else if (ca == "HKCU") QuatCuHk();
                else if (ca == "HKFONT")
                    foreach (ObjectId id in ms)
                    {
                        DBText t = tr.GetObject(id, OpenMode.ForRead) as DBText;
                        if (t == null || t.Layer != "0" || (t.TextString != "HẦM XE" && !t.TextString.StartsWith("KHO"))) continue;
                        t.UpgradeOpen(); t.TextString = t.TextString == "HẦM XE" ? "hÇm xe" : "HAØNH LANG";
                    }
                else if (ca == "HKBANG") { foreach (ObjectId id in ms) { Table t = tr.GetObject(id, OpenMode.ForRead) as Table; if (t != null) { t.UpgradeOpen(); t.TransformBy(Matrix3d.Displacement(new Vector3d(1000, -2000, 0))); } } }
                else if (ca == "HKHO") ((Entity)tr.GetObject(miengHk, OpenMode.ForWrite)).TransformBy(Matrix3d.Displacement(hoHk));
                else if (ca == "HKGAN") ((Entity)tr.GetObject(miengHk, OpenMode.ForWrite)).TransformBy(Matrix3d.Displacement(-hoHk));
                else
                {
                    TuyenHk ty = PhienHutKhoi.Tinh().Tuyen;
                    NutHk n = ty.Nut.Find(delegate(NutHk x) { return x.So == 1; }), c = ty.Nut[n.Cha];
                    Point3d p = DiemHk(n.X, n.Y), q = DiemHk(c.X, c.Y);
                    Vector3d u = (p - q).GetNormal();
                    int sua = 0; double gan = double.MaxValue; DBText nhan = null;
                    foreach (ObjectId id in ms)
                    {
                        Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead);
                        Dictionary<string, string> xd = DauHk(e);
                        string hk; xd.TryGetValue("hk", out hk);
                        Polyline pl = e as Polyline; DBText t = e as DBText;
                        if (ca == "HKNHAN")
                        {
                            if (t == null || !xd.ContainsKey("co")) continue;
                            double kc = t.AlignmentPoint.DistanceTo(p + (q - p) * 0.5);
                            if (kc < gan) { gan = kc; nhan = t; }
                        }
                        else if (hk == "mieng" && TamHk(e).DistanceTo(p) < 50) { e.UpgradeOpen(); e.TransformBy(Matrix3d.Displacement(u * 500)); miengHk = id; hoHk = u.RotateBy(Math.PI / 2, Vector3d.ZAxis) * 1500; sua++; }
                        else if (pl != null && hk == "tuyen")
                            foreach (int i in new int[] { 0, pl.NumberOfVertices - 1 })
                                if (pl.GetPoint3dAt(i).DistanceTo(p) < 50) { Point3d r = pl.GetPoint3dAt(i) + u * 500; pl.UpgradeOpen(); pl.SetPointAt(i, new Point2d(r.X, r.Y)); sua++; }
                    }
                    if (nhan != null) { nhan.UpgradeOpen(); nhan.TextString = "600x300"; sua = 2; }
                    if (sua != 2) ed.WriteMessage("\n[THU] LOI " + ca + ": sua " + sua + " doi tuong, mong 2 (HKNHAN: khong thay nhan)");
                }
                tr.Commit();
            }
            if (ca == "HKHAMM") db.UpdateExt(true); // khổ bản vẽ là căn cứ đoán đơn vị (Lenh.KiemDonVi)
            ed.WriteMessage("\n[THU] " + ca + " ok");
        }

        Point3d DiemHk(double x, double y) { return new Point3d((x + PhienHutKhoi.Goc[0]) * 1000, (y + PhienHutKhoi.Goc[1]) * 1000, 0); } // bản vẽ mm

        static Point3d TamHk(Entity e) { BlockReference br = e as BlockReference; if (br != null) return br.Position; Extents3d x = e.GeometricExtents; return x.MinPoint + (x.MaxPoint - x.MinPoint) * 0.5; }

        /// Gọi hàm riêng của Lenh: nút trên trang gọi đúng hàm này.
        static object GoiLenh(string ham, params object[] thamSo)
        {
            try { return typeof(TKPCCC.Lenh).GetMethod(ham, BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, thamSo); }
            catch (TargetInvocationException ex) { throw new System.Exception(ham + ": " + ex.InnerException.Message); }
        }

        /// Vòng 30 × 20 m rộng 2 m cắt 4 mảnh + một mảnh ở giữa (hành lang ngang; nhánh cụt 6 m), chung cạnh: 120 thứ tự đều phải ra một vùng. Gọi thẳng TT_HkGop
        /// vì vẽ tường thì bộ nhận vùng quyết định chỗ cắt: lối 2 m giữa hai góc tường thẳng hàng nó coi là ô cửa, chừa 200 mm bề dày tường, hai mảnh không chạm.
        static void GopHk(Editor ed)
        {
            Type tNen = typeof(TKPCCC.Lenh).GetNestedType("NenKhoi", BindingFlags.NonPublic), tVung = typeof(TKPCCC.Lenh).GetNestedType("TT_VungHk", BindingFlags.NonPublic);
            for (int nhanh = 0; nhanh < 2; nhanh++)
            {
                double[][] manh = { new double[] { 0, 0, 30, 2 }, new double[] { 0, 18, 30, 20 }, new double[] { 0, 2, 2, 18 }, new double[] { 28, 2, 30, 18 }, new double[] { 2, 9, nhanh == 0 ? 28 : 8, 11 } };
                int hong = 0; string vd = "";
                for (int so = 0; so < 120; so++)
                {
                    object nen = Activator.CreateInstance(tNen, true); tNen.GetField("M").SetValue(nen, 0.001);
                    IList cat = (IList)tNen.GetField("DsCat").GetValue(nen), ds = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(tVung));
                    List<double[]> con = new List<double[]>(manh); string thuTu = "";
                    for (int k = so; con.Count > 0; )
                    {
                        int i = k % con.Count; k /= con.Count; double[] h = con[i]; con.RemoveAt(i); thuTu += Array.IndexOf(manh, h);
                        List<Point2d> d = new List<Point2d> { new Point2d(h[0] * 1000, h[1] * 1000), new Point2d(h[2] * 1000, h[1] * 1000), new Point2d(h[2] * 1000, h[3] * 1000), new Point2d(h[0] * 1000, h[3] * 1000) };
                        for (int j = 0; j < 4; j++) cat.Add(new Point2d[] { d[j], d[(j + 1) % 4] });
                        ds.Add(GoiLenh("TT_HkVungMoi", d, 0.001));
                        GoiLenh("TT_HkGop", ed, ds, nen);
                    }
                    double a = (double)tVung.GetMethod("Con").Invoke(ds[0], null); int lo = ((IList)tVung.GetField("Lo").GetValue(ds[0])).Count;
                    if (ds.Count == 1 && lo == 2 - nhanh && Math.Abs(a - (nhanh == 0 ? 236 : 196)) < 0.1) continue;
                    if (hong++ == 0) vd = string.Format(CultureInfo.InvariantCulture, " vd={0}:vung={1},lo={2},a={3:0.00}", thuTu, ds.Count, lo, a);
                }
                ed.WriteMessage("\n[THU] HKGOP nhanh=" + nhanh + " thu_tu=120 hong=" + hong + vd);
            }
        }

        /// Đọc tham số số của block động; dat khác NaN thì đặt trước. Bộ tham số phải Dispose ngay, như TT_HkThamSo.
        static double ThamSoHk13(BlockReference br, string ten, double dat = double.NaN)
        {
            using (DynamicBlockReferencePropertyCollection ds = br.DynamicBlockReferencePropertyCollection)
                foreach (DynamicBlockReferenceProperty p in ds) if (p.PropertyName == ten) { if (!double.IsNaN(dat)) p.Value = dat; return (double)p.Value; }
            throw new System.Exception("block khong co tham so " + ten);
        }

        /// Kéo Rong của HK_ONG ở đoạn mang số 1 (miệng bất lợi), như người dùng kéo chấm trên block; NaN = lệnh SCALE 1,5 lần.
        static string nutKeo;                                       // kéo lần sau vẫn đoạn đó, dù miệng bất lợi đã đổi
        void KeoRongHk(double rong)
        {
            if (nutKeo == null) nutKeo = PhienHutKhoi.Tinh().Tuyen.Nut.FindIndex(delegate(NutHk x) { return x.So == 1; }).ToString();
            foreach (ObjectId id in ms)
            {
                BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                if (br == null) continue;
                Dictionary<string, string> xd = DauHk(br); string k, n;
                if (!xd.TryGetValue("khoi", out k) || k != "HK_ONG" || !xd.TryGetValue("nut", out n) || n != nutKeo) continue;
                br.UpgradeOpen();
                if (double.IsNaN(rong)) br.TransformBy(Matrix3d.Scaling(1.5, br.Position)); else ThamSoHk13(br, "Rong", rong * Math.Abs(br.ScaleFactors.X));
                return;
            }
            throw new System.Exception("khong thay HK_ONG cua doan 1");
        }

        /// Block tĩnh 300 x 500, gốc cách hình 1 m, có chữ; đã có tên đó thì dùng.
        ObjectId KhoiTinhHk(string ten)
        {
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite);
            if (bt.Has(ten)) return bt[ten];
            BlockTableRecord b = new BlockTableRecord(); b.Name = ten;
            ObjectId idB = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
            Polyline pl = KhungHk(1150, 1250, 300, 500); pl.Layer = "0";
            DBText t = new DBText(); t.Position = new Point3d(3000, 3000, 0); t.Height = 100; t.TextString = "CO"; t.Layer = "0";
            foreach (Entity e in new Entity[] { pl, t }) { b.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); }
            return idB;
        }

        /// Thay vai trò bằng KhoiTinhHk: phải ra đúng khung của block mẫu.
        void ThayCoHk(Editor ed, string vaiTro, string ten)
        {
            ObjectId id;
            using (tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite);
                ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                BlockReference br = new BlockReference(Point3d.Origin, KhoiTinhHk(ten)); br.Layer = "0";
                Them(br); id = br.ObjectId;
                tr.Commit();
            }
            using (tr = db.TransactionManager.StartTransaction())
            {
                ed.WriteMessage("\n[THU] HKCAU " + GoiLenh("TT_HkThayBlock", db, tr, id, vaiTro));
                tr.GetObject(id, OpenMode.ForWrite).Erase();
                tr.Commit();
            }
        }

        void QuatCuHk()
        {
            foreach (ObjectId id in ms)
            {
                BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference; string hk;
                if (br == null || !DauHk(br).TryGetValue("hk", out hk) || hk != "quat") continue;
                Circle c = new Circle(br.Position, Vector3d.ZAxis, 300); c.Layer = br.Layer;
                Them(c);
                GhiXd(c, "sodo=hutkhoi", "hk=quat", "hkten=" + PhienHutKhoi.TenHe(), "may=1");
                br.UpgradeOpen(); br.Erase();
                return;
            }
            throw new System.Exception("khong thay block quat");
        }

        void KhoiHk13(Editor ed)
        {
            double m = db.Insunits == UnitsValue.Meters ? 1 : 0.001, dai = 0;
            SortedDictionary<string, int> dem = new SortedDictionary<string, int>(StringComparer.Ordinal);
            Extents3d co = new Extents3d(); bool daCo = false;
            using (tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead))
                {
                    BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference; string k;
                    if (br == null || !DauHk(br).TryGetValue("khoi", out k)) continue;
                    string ten = ((BlockTableRecord)tr.GetObject(br.IsDynamicBlock ? br.DynamicBlockTableRecord : br.BlockTableRecord, OpenMode.ForRead)).Name;
                    int n; dem.TryGetValue(ten, out n); dem[ten] = n + 1;
                    if (k == "HK_ONG") dai += ThamSoHk13(br, "Dai") * m;
                    if (k != "HK_CO") continue;
                    foreach (ObjectId i in (BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead)) // chỉ nét đang hiện
                    {
                        Entity e = (Entity)tr.GetObject(i, OpenMode.ForRead);
                        if (!e.Visible || e is DBText) continue;
                        Extents3d x = e.GeometricExtents; x.TransformBy(br.BlockTransform); if (daCo) co.AddExtents(x); else co = x; daCo = true; // co chỉ xoay bội 90°: khung vẫn sát
                    }
                }
                tr.Commit();
            }
            string s = string.Join(",", new List<string>(dem.Keys).ConvertAll(delegate(string x) { return x + "=" + dem[x]; }).ToArray());
            ed.WriteMessage(string.Format(CultureInfo.InvariantCulture, "\n[THU] HKKHOI {0} dai={1:0.000} co={2:0.000},{3:0.000},{4:0.000},{5:0.000}", s, dai, co.MinPoint.X * m, co.MinPoint.Y * m, co.MaxPoint.X * m, co.MaxPoint.Y * m));
        }

        static Dictionary<string, string> DauHk(Entity e)
        {
            Dictionary<string, string> kv = new Dictionary<string, string>();
            ResultBuffer rb = e.GetXDataForApplication(APP);
            if (rb == null) return kv;
            using (rb) foreach (TypedValue t in rb) { string s = Convert.ToString(t.Value); int i = s.IndexOf('='); if (i > 0) kv[s.Substring(0, i)] = s.Substring(i + 1); }
            return kv;
        }

        /// Đếm theo dấu (nhan: chữ cỡ ống; khoi: block ống, phụ kiện, van, miệng, quạt của plugin); x, y = góc trên trái bảng cao nhất; dai = chiều dài tuyến bất lợi (m); lop = layer của nét, miệng do người dùng vẽ.
        void KiemHk(Editor ed)
        {
            int tuyen = 0, mieng = 0, quat = 0, may = 0, nhan = 0, tay = 0, vung = 0, vong = 0, bang = 0, phu = 0, khoi = 0; double x = double.NaN, y = double.NaN;
            SortedDictionary<string, int> lop = new SortedDictionary<string, int>();
            string chuTay = "";
            using (tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead))
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead);
                    Dictionary<string, string> xd = DauHk(e);
                    string hk;
                    if (e is BlockReference && xd.ContainsKey("khoi")) khoi++;
                    if (xd.TryGetValue("hk", out hk))
                    {
                        if (hk == "tuyen") tuyen++; else if (hk == "mieng") mieng++; else quat++;
                        if (xd.ContainsKey("may")) may++; else lop[e.Layer + ":" + e.ColorIndex + ":" + (((LayerTableRecord)tr.GetObject(e.LayerId, OpenMode.ForRead)).IsLocked ? "khoa" : "mo")] = 1;
                    }
                    if (!xd.ContainsKey("hkphu")) continue;
                    phu++;
                    if (e is DBText && xd.ContainsKey("co")) nhan++;
                    if (xd.ContainsKey("tay")) { tay++; chuTay += "|" + ((DBText)e).TextString.Split(' ')[0]; }
                    if (xd.ContainsKey("vung")) vung++;
                    if (e is Circle && e.ColorIndex == 1) vong++;
                    Table t = e as Table;
                    if (t == null) continue;
                    bang++;
                    if (double.IsNaN(y) || t.Position.Y > y) { x = t.Position.X; y = t.Position.Y; }
                }
                tr.Commit();
            }
            double dai = 0;
            TuyenHk ty = PhienHutKhoi.Tinh().Tuyen;
            if (ty != null) for (int i = 1; i < ty.Nut.Count; i++) if (ty.Nut[i].BatLoi) dai += ty.Nut[i].L;
            ed.WriteMessage(string.Format(CultureInfo.InvariantCulture, "\n[THU] KIEMHK tuyen={0} mieng={1} quat={2} may={3} nhan={4} tay={5} vung={6} vong={7} bang={8} phu={9} khoi={10} x={11:0} y={12:0} dai={13:0.00} chu={14} lop={15}",
                tuyen, mieng, quat, may, nhan, tay, vung, vong, bang, phu, khoi, x, y, dai, chuTay, string.Join(",", new List<string>(lop.Keys).ToArray())));
        }

        void CaAcQuy()
        {
            string[] ma = { "BC_COI_DEN", "BC_NHIET", "BC_KHOI", "BC_NUTAN", "BC_CHI_THI", "BC_TT", "SPR_DAU_DOWN" };
            int[] n = { 28, 59, 23, 3, 11, 1, 5 };
            for (int h = 0; h < ma.Length; h++) for (int i = 0; i < n[h]; i++) ChenKhoi(ma[h], i * 1000, h * 1000);
            DauTt("DAU_BAO_CU", 23000, 2000, "MA_VT", "bc_khoi"); // mã gõ tay chữ thường ở thuộc tính: vẫn là BC_KHOI, đủ 24
            DauTt("THIET_BI_LA", 0, 9000, "MA_VT", "XYZ-01");     // mã ngoài danh mục: không tính, có báo
            ChenKhoi("BC_KHOI", 0, 2000); // copy đè: không đếm
        }

        void CaAcQuyMet()
        {
            TableStyle ts = (TableStyle)tr.GetObject(db.Tablestyle, OpenMode.ForWrite); // lề ô 1,5 đơn vị như bản vẽ tạo từ acadiso.dwt
            foreach (string h in new string[] { "_TITLE", "_HEADER", "_DATA" }) ts.SetMargin(CellMargins.Left | CellMargins.Top | CellMargins.Right | CellMargins.Bottom, 1.5, h);
            for (int i = 0; i < 10; i++) ChenKhoi("BC_NUTAN", i * 0.3, 0); // 10 cái cách nhau 0,3 m
            ChenKhoi("BC_NUTAN", 60, 0);
            DauTt("THIET_BI_LA", 50, 0, "MA_VT", "BC_LA");                 // mã BC_ ngoài danh mục: vẫn là thiết bị báo cháy
            string trong = "BC_NUTAN";                                     // LONG_1 > ... > LONG_5 > BC_NUTAN: quá độ sâu được quét, phải báo
            for (int i = 5; i >= 1; i--)
            {
                BlockTableRecord b = (BlockTableRecord)tr.GetObject(Khoi("LONG_" + i), OpenMode.ForWrite);
                BlockReference br = new BlockReference(Point3d.Origin, Khoi(trong));
                br.Layer = "0";
                b.AppendEntity(br); tr.AddNewlyCreatedDBObject(br, true);
                trong = b.Name;
            }
            ChenKhoi("LONG_1", 40, 0);
        }

        void KiemAcQuy(Editor ed)
        {
            using (tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead))
                {
                    Table t = tr.GetObject(id, OpenMode.ForRead) as Table;
                    if (t == null) continue;
                    ed.WriteMessage(string.Format(CultureInfo.InvariantCulture, "\n[THU] KIEMAQ lop={0} dong={1} x={2:0} tren={3:0} duoi={4:0} cao={5:0.##} le={6:0.##} nen={7} de={8}", t.Layer, t.Rows.Count,
                        t.GeometricExtents.MinPoint.X, t.GeometricExtents.MaxPoint.Y, t.GeometricExtents.MinPoint.Y, t.Cells[2, 0].TextHeight, t.Cells[2, 0].Borders.Left.Margin / t.Cells[2, 0].TextHeight, t.Cells[t.Rows.Count - 1, 0].BackgroundColor, t.Cells[0, 0].TextString));
                }
                tr.Commit();
            }
        }

        // Thay nút "Quét bản vẽ" của hộp thoại: điền cao độ 2 dòng bảng tầng (đã chọn khung bằng PCCC_TT_TANG) + bật TuHopThoai.
        static void HopThoai(Editor ed)
        {
            if (PhienThuyLuc.TangNhap.Count != 2) { ed.WriteMessage("\n[THU] LOI HOPTHOAI: can 2 dong bang tang, co " + PhienThuyLuc.TangNhap.Count); return; }
            PhienThuyLuc.TangNhap[0].CaoSan = 0; PhienThuyLuc.TangNhap[0].CaoOng = 0;
            PhienThuyLuc.TangNhap[1].CaoSan = 3.6; PhienThuyLuc.TangNhap[1].CaoOng = 0;
            PhienThuyLuc.TuHopThoai = true;
            ed.WriteMessage("\n[THU] HOPTHOAI ok");
        }

        // Block + layer "của người dùng" cho PCCC_MAUSODO, thêm vào bản vẽ đang có: block ZZ_VAN (chữ nhật 500 x 200 kín, gốc ở tâm nhưng Origin lệch) đặt trên layer ống PCCC_ONG_DN50 màu 4, nét 50.
        void MauKhoi()
        {
            using (tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite); ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                BlockTableRecord b = new BlockTableRecord(); b.Name = "ZZ_VAN"; b.Origin = new Point3d(1000, 1000, 0); ObjectId id = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
                Polyline p = new Polyline(); double[] xy = { 750, 900, 1250, 900, 1250, 1100, 750, 1100 }; for (int i = 0; i < 4; i++) p.AddVertexAt(i, new Point2d(xy[2 * i], xy[2 * i + 1]), 0, 0, 0);
                p.Closed = true; p.Layer = "0"; b.AppendEntity(p); tr.AddNewlyCreatedDBObject(p, true);
                Layer("PCCC_ONG_DN50"); LayerTableRecord l = (LayerTableRecord)tr.GetObject(((LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead))["PCCC_ONG_DN50"], OpenMode.ForWrite);
                l.Color = Autodesk.AutoCAD.Colors.Color.FromColorIndex(Autodesk.AutoCAD.Colors.ColorMethod.ByAci, 4); l.LineWeight = LineWeight.LineWeight050;
                BlockReference br = new BlockReference(new Point3d(-90000, 0, 0), id); br.Layer = "PCCC_ONG_DN50"; Them(br);
                tr.Commit();
            }
        }

        // File mẫu do bản plugin trước dựng: van khoá, layer đầu phun còn nguyên hình gốc cũ; van cổng, layer tủ người dùng đã sửa. Nạp lại: cái cũ theo gốc mới, cái đã sửa giữ.
        void MauCu(Editor ed)
        {
            string f = Path.Combine(Environment.GetEnvironmentVariable("TKPCCC_MAU_SD"), "MAU_SO_DO.dwg"); int day = 0; Database dangLam = HostApplicationServices.WorkingDatabase;
            foreach (bool sua in new bool[] { true, false })
            {
                if (!sua) Lenh.TT_NapMau();
                using (Database m = new Database(false, true))
                {
                    m.ReadDwgFile(f, FileOpenMode.OpenForReadAndAllShare, true, ""); m.CloseInput(true); HostApplicationServices.WorkingDatabase = m;
                    try
                    {
                        using (Transaction t = m.TransactionManager.StartTransaction())
                        {
                            LayerTable lt = (LayerTable)t.GetObject(m.LayerTableId, OpenMode.ForRead); LayerTableRecord dau = (LayerTableRecord)t.GetObject(lt["PCCC_TT_SD_DAU"], OpenMode.ForWrite); day = (int)dau.LineWeight;
                            if (sua)
                            {
                                BlockTable bt = (BlockTable)t.GetObject(m.BlockTableId, OpenMode.ForRead);
                                foreach (string ten in new string[] { "VAN_KHOA", "VAN_CONG" })
                                {
                                    BlockTableRecord b = (BlockTableRecord)t.GetObject(bt["PCCC_SD_" + ten], OpenMode.ForWrite);
                                    if (ten == "VAN_KHOA")
                                    {
                                        foreach (ObjectId id in b) t.GetObject(id, OpenMode.ForWrite).Erase();
                                        KhoiSd k = new KhoiSd(); NetPhang n = new NetPhang(); n.Dinh.Add(new double[] { 0, 0, 0 }); n.Dinh.Add(new double[] { 1, 0, 0 }); k.Net.Add(n); b.Comments = "VAN KHÓA" + MauSd.DauGoc(k);
                                    }
                                    Line l = new Line(Point3d.Origin, new Point3d(1, 0, 0)); b.AppendEntity(l); t.AddNewlyCreatedDBObject(l, true);
                                }
                                dau.LineWeight = LineWeight.LineWeight013; dau.Description = MauSd.DauGoc("7", 13, "Continuous");
                                ((LayerTableRecord)t.GetObject(lt["PCCC_TT_SD_TU"], OpenMode.ForWrite)).Color = Autodesk.AutoCAD.Colors.Color.FromColorIndex(Autodesk.AutoCAD.Colors.ColorMethod.ByAci, 1);
                            }
                            t.Commit();
                        }
                        if (sua) m.SaveAs(f, DwgVersion.Current);
                    }
                    finally { HostApplicationServices.WorkingDatabase = dangLam; }
                }
            }
            ed.WriteMessage("\n[THU] MAUCU thay=[" + string.Join(",", new List<string>(KyHieuSd.Thay.Keys).ToArray()) + "] dau=" + day + " tu=" + MauSd.LopDoc["PCCC_TT_SD_TU"].Mau);
        }

        // Ký hiệu van giám sát trong bản vẽ: số lần chèn, số đối tượng, bề rộng hình; nét sơ đồ nằm trên layer người dùng / layer gốc; ký hiệu đang bị thay khi vẽ ảnh PNG.
        void KiemMau(Editor ed)
        {
            int chen = 0, ruot = 0, moi = 0, goc = 0; double rong = 0; const string TEN = "PCCC_SD_VAN_GIAM_SAT";
            using (tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead))
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead); BlockReference br = e as BlockReference;
                    if (br != null && !(br is Table) && br.Name == TEN) chen++;
                    ResultBuffer rb = e.GetXDataForApplication(APP); if (rb == null) continue; bool sd = false;
                    using (rb) foreach (TypedValue t in rb.AsArray()) sd |= Convert.ToString(t.Value) == "sodo=bom";
                    if (sd && e.Layer == "PCCC_ONG_DN50") moi++; if (sd && e.Layer == "PCCC_TT_SD_BOM_ONG") goc++;
                }
                if (bt.Has(TEN))
                {
                    Extents3d h = new Extents3d();
                    foreach (ObjectId id in (BlockTableRecord)tr.GetObject(bt[TEN], OpenMode.ForRead)) { ruot++; h.AddExtents(((Entity)tr.GetObject(id, OpenMode.ForRead)).GeometricExtents); }
                    rong = h.MaxPoint.X - h.MinPoint.X;
                }
                tr.Commit();
            }
            List<string> thay = new List<string>(KyHieuSd.Thay.Keys);
            foreach (string k in thay)
            {
                KhoiSd a = KyHieuSd.Goc[k], b = KyHieuSd.Thay[k]; ed.WriteMessage("\n[THU] KHAC " + k + " net=" + a.Net.Count + "/" + b.Net.Count + " chu=" + a.Chu.Count + "/" + b.Chu.Count);
                foreach (KhoiSd c in new KhoiSd[] { a, b })
                    foreach (NetPhang n in c.Net) { string d = ""; foreach (double[] p in n.Dinh) d += p[0].ToString("R", CultureInfo.InvariantCulture) + "," + p[1].ToString("R", CultureInfo.InvariantCulture) + "," + p[2].ToString("R", CultureInfo.InvariantCulture) + " "; ed.WriteMessage("\n[THU] KHAC   " + (c == a ? "goc " : "doc ") + n.Kin + " " + n.To + " " + n.Day + " | " + d); }
            }
            ed.WriteMessage(string.Format(CultureInfo.InvariantCulture, "\n[THU] MAU chen={0} ruot={1} rong={2:F4} layer_moi={3} layer_goc={4} thay=[{5}]", chen, ruot, rong, moi, goc, string.Join(",", thay.ToArray())));
        }

        void KiemSoDo(Editor ed)
        {
            int n = 0, may = 0, tren = 0, bang = 0; double xmin = double.MaxValue;
            string noi = ""; // nét đứt nối tầng / tỉ lệ nét
            using (tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead))
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForRead);
                    ResultBuffer rb = e.GetXDataForApplication(APP);
                    if (rb == null) continue;
                    bool laSoDo = false;
                    foreach (TypedValue t in rb.AsArray()) if (Convert.ToString(t.Value) == "sodo=thuyluc") laSoDo = true;
                    rb.Dispose();
                    if (!laSoDo) continue;
                    n++;
                    Polyline pl = e as Polyline;
                    if (pl != null && pl.Layer == "PCCC_TT_SD_VUNG" && pl.Closed && pl.HasBulges) may++;
                    if (e.Layer == "PCCC_TT_SD_NOI_TANG" && noi == "") noi = " noi_lts=" + e.LinetypeScale.ToString("R", CultureInfo.InvariantCulture);
                    DBText dt = e as DBText;
                    if (dt != null && dt.Layer == "PCCC_TT_SD_TIEU_DE") tren++;
                    if (e is Table) bang++;
                    try { xmin = Math.Min(xmin, e.GeometricExtents.MinPoint.X); } catch (System.Exception) { }
                }
                tr.Commit();
            }
            int hs = 0; // số bảng hồ sơ phiên đang có: sơ đồ phải vẽ đủ
            foreach (string t in TrinhBayTl.BANG_HO_SO) if (PhienThuyLuc.KetQua != null && PhienThuyLuc.KetQua.So.Bang.Exists(delegate(BangKq b) { return b.Ten == t; })) hs++;
            ed.WriteMessage("\n[THU] SODO n=" + n + " xmin=" + xmin.ToString("R", CultureInfo.InvariantCulture) + " may=" + may + " tieu_de=" + tren + " bang=" + bang + " bang_hs=" + hs + noi);
        }

        // ---------------- dựng hình ----------------

        void DamBaoApp()
        {
            RegAppTable rat = (RegAppTable)tr.GetObject(db.RegAppTableId, OpenMode.ForRead);
            if (rat.Has(APP)) return;
            rat.UpgradeOpen();
            RegAppTableRecord a = new RegAppTableRecord(); a.Name = APP;
            rat.Add(a); tr.AddNewlyCreatedDBObject(a, true);
        }

        void Layer(string ten)
        {
            LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
            if (lt.Has(ten)) return;
            lt.UpgradeOpen();
            LayerTableRecord l = new LayerTableRecord(); l.Name = ten;
            lt.Add(l); tr.AddNewlyCreatedDBObject(l, true);
        }

        ObjectId Khoi(string ten)
        {
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            if (bt.Has(ten)) return bt[ten];
            bt.UpgradeOpen();
            BlockTableRecord b = new BlockTableRecord(); b.Name = ten;
            ObjectId id = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
            Circle c = new Circle(Point3d.Origin, Vector3d.ZAxis, 50);
            c.Layer = "0";
            b.AppendEntity(c); tr.AddNewlyCreatedDBObject(c, true);
            return id;
        }

        void Them(Entity e) { ms.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); }

        void Ong(double x1, double y1, double x2, double y2, int dn)
        {
            string l = dn > 0 ? "PCCC_ONG_DN" + dn : "PCCC_ONG";
            Layer(l);
            Polyline p = new Polyline();
            p.AddVertexAt(0, new Point2d(x1, y1), 0, 0, 0); p.AddVertexAt(1, new Point2d(x2, y2), 0, 0, 0);
            p.Layer = l;
            Them(p);
        }

        BlockReference ChenKhoi(string ten, double x, double y)
        {
            BlockReference br = new BlockReference(new Point3d(x, y, 0), Khoi(ten));
            br.Layer = "0";
            Them(br);
            return br;
        }

        void Dau(double x, double y)
        {
            BlockReference br = ChenKhoi("SPR_DAU_DOWN", x, y);
            if (zDau != null) GhiXd(br, "z=" + zDau);
        }
        void Van(double x, double y) { ChenKhoi("SPR_VAN_BD", x, y); }

        void OngDung(double x, double y, string ten, int dn)
        {
            Layer("PCCC_TT_ONGDUNG");
            Circle c = new Circle(new Point3d(x, y, 0), Vector3d.ZAxis, 100);
            c.Layer = "PCCC_TT_ONGDUNG";
            Them(c);
            GhiXd(c, "dn=" + dn);
            DBText t = new DBText();
            t.Position = new Point3d(x + 150, y + 150, 0); t.Height = 200; t.TextString = ten; t.Layer = "PCCC_TT_ONGDUNG";
            Them(t);
        }

        // chuỗi đầu từ (x0,y0) theo (ux,uy): đoạn i dài L[i] (mm) DN dn[i], đầu ở mút xa mỗi đoạn
        void Chuoi(double x0, double y0, double ux, double uy, double[] L, int[] dn)
        {
            double x = x0, y = y0;
            for (int i = 0; i < L.Length; i++)
            {
                double x2 = x + ux * L[i], y2 = y + uy * L[i];
                Ong(x, y, x2, y2, dn[i]); Dau(x2, y2);
                x = x2; y = y2;
            }
        }

        // A = MAU (CaMau.Mau, Thu10_MangOng.TuTs): 8 hàng, ống chính dọc x, nhánh trái −y, phải +y, nguồn (cụm van) tại T hàng cuối
        void CaA()
        {
            double[] lc = { 3550, 4000, 3000, 3000, 3000, 2500, 750 };
            int[] dc = { 125, 125, 125, 125, 100, 100, 100 };
            double x = 0;
            for (int h = 0; h < 8; h++)
            {
                if (h > 0) { Ong(x, 0, x + lc[h - 1], 0, dc[h - 1]); x += lc[h - 1]; }
                Chuoi(x, 0, 0, -1, new double[] { 1200, 2500, 3000 }, new int[] { 40, 40, 32 });
                Chuoi(x, 0, 0, 1, new double[] { 1000, 2000, 2400 }, new int[] { 40, 40, 32 });
            }
            Van(x, 0);
            // ống luồn dây báo cháy (lệnh PCCC_ONG mã ONG_LUON ⇒ layer PCCC_ONG_LUON) cắt 3 nhánh trái: KHÔNG được quét thành ống nước
            Layer("PCCC_ONG_LUON");
            Polyline lu = new Polyline();
            lu.AddVertexAt(0, new Point2d(-500, -500), 0, 0, 0); lu.AddVertexAt(1, new Point2d(10000, -500), 0, 0, 0);
            lu.Layer = "PCCC_ONG_LUON";
            Them(lu);
            // nét trên PCCC_ONG_SPK (layer cũ, không phải PCCC_ONG_DN..): không là ống nước nhưng phải đếm cảnh báo (QUET ong_khac=1); LUON thì không đếm
            Layer("PCCC_ONG_SPK");
            Line spk = new Line(new Point3d(-500, 500, 0), new Point3d(10000, 500, 0));
            spk.Layer = "PCCC_ONG_SPK";
            Them(spk);
        }

        // B: vòng DN100 20 × 10 m, nguồn (cụm van) ở góc (0,0), một hàng 4 đầu DN32 rẽ ở giữa cạnh x = 20 m.
        // B2: + tầng 2 (gốc 100 m, 0) một vòng DN100 nối bằng MỘT ống đứng OD2 ở góc (0, 10 m) — vòng chết. B3: + hàng 3 đầu nối HAI cạnh vòng tại x = 10 m.
        void CaB(bool tang2, bool hangNoi)
        {
            Vong(0);
            Chuoi(20000, 5000, 1, 0, new double[] { 3000, 3000, 3000, 3000 }, new int[] { 32, 32, 32, 32 });
            Van(0, 0);
            if (hangNoi)
            {
                Ong(10000, 0, 10000, 2500, 32); Dau(10000, 2500);
                Ong(10000, 2500, 10000, 5000, 32); Dau(10000, 5000);
                Ong(10000, 5000, 10000, 7500, 32); Dau(10000, 7500);
                Ong(10000, 7500, 10000, 10000, 32);
            }
            if (tang2)
            {
                Vong(100000);
                OngDung(0, 10000, "OD2", 100);
                OngDung(100000, 10000, "OD2", 100);
            }
        }

        void Vong(double x0)
        {
            Ong(x0, 0, x0 + 20000, 0, 100); Ong(x0 + 20000, 0, x0 + 20000, 10000, 100);
            Ong(x0 + 20000, 10000, x0, 10000, 100); Ong(x0, 10000, x0, 0, 100);
        }

        // TT1 (10_THUY_LUC.md mục 7): T tại (x0,0), mỗi nhánh DN25 1,5 m + 3 m (2 đầu), ống chính DN50 10 m tới (x0 + 10 m, 0)
        void Tt1(double x0, bool coVan)
        {
            Chuoi(x0, 0, 0, -1, new double[] { 1500, 3000 }, new int[] { 25, 25 });
            Chuoi(x0, 0, 0, 1, new double[] { 1500, 3000 }, new int[] { 25, 25 });
            Ong(x0, 0, x0 + 10000, 0, 50);
            if (coVan) Van(x0 + 10000, 0);
        }

        // C: TT1 ở tầng 2 (gốc 100 m, 0; sàn +3,6 m), ống đứng OD1 DN50 tại chân ống chính; tầng 1 chỉ có chân ống đứng + cụm van (nguồn)
        // C2: như C, mọi đầu có XData z=0 (so với SÀN) + ca\C2.json TL_Z_THAT "Tuyệt đối" ⇒ cao độ tấm phun vẫn = sàn 3,6 m như C (DauTho.NguonZ "xdata")
        void CaC()
        {
            Tt1(100000, false);
            OngDung(110000, 0, "OD1", 50);
            OngDung(10000, 0, "OD1", 50);
            Van(10000, 0);
        }

        void Chu(double x, double y, string t)
        {
            DBText c = new DBText();
            c.Position = new Point3d(x, y, 0); c.Height = 200; c.TextString = t; c.Layer = "0";
            Them(c);
        }

        // chữ canh phải, đuôi tại (x, y): Position do AutoCAD tính = đầu trái chữ
        void ChuPhai(double x, double y, string t)
        {
            DBText c = new DBText();
            c.Height = 200; c.TextString = t; c.Layer = "0"; c.HorizontalMode = TextHorizontalMode.TextRight; c.AlignmentPoint = new Point3d(x, y, 0);
            Them(c); c.AdjustAlignment(db);
        }

        void DauTt(string ten, double x, double y, string tag, string gt)
        {
            BlockReference br = ChenKhoi(ten, x, y);
            AttributeReference a = new AttributeReference(new Point3d(x + 60, y, 0), gt, tag, db.Textstyle);
            a.Height = 100;
            br.AttributeCollection.AppendAttribute(a); tr.AddNewlyCreatedDBObject(a, true);
        }

        // K (9.3 #9): TT1 bốn đầu — (0,-1500) có nhãn DText "K80" cách 283 mm (nhãn, vẽ ĐẦU TIÊN ⇒ Dau[0]); (0,-4500) block tên "SPRINKLER K115" (tên block);
        // (0,1500), (0,4500) không ghi ⇒ ghi chú chung MText xa "GHI CHÚ: ĐẦU PHUN SPRINKLER K=5,6" + chữ "K2" (tên phòng, không là K) sát đầu (0,4500).
        // Nhánh x = 5000 (C3-4, C3-5): (5000,-1500) thuộc tính K = 80; (5000,-4500) thuộc tính TYPE = K115; (5000,1500) nhãn "K115 68°C" canh phải viết bên trái,
        // điểm chèn chữ gần đầu (2600,1500) hơn — đầu này không ghi K ⇒ ghi chú chung
        void CaK()
        {
            Dau(0, -1500); Chu(200, -1300, "K80");
            ChenKhoi("SPRINKLER K115", 0, -4500);
            Dau(0, 1500); Dau(0, 4500); Chu(150, 4650, "K2");
            Ong(0, 0, 0, -1500, 25); Ong(0, -1500, 0, -4500, 25); Ong(0, 0, 0, 1500, 25); Ong(0, 1500, 0, 4500, 25);
            DauTt("SPRINKLER A1", 5000, -1500, "K", "80"); DauTt("SPRINKLER A2", 5000, -4500, "TYPE", "K115");
            Dau(5000, 1500); Dau(2600, 1500); ChuPhai(4800, 1600, "K115 68%%dC");
            Ong(5000, 0, 5000, -1500, 25); Ong(5000, -1500, 5000, -4500, 25); Ong(5000, 0, 5000, 1500, 25); Ong(5000, 1500, 2600, 1500, 25);
            Ong(0, 0, 10000, 0, 50);
            Van(10000, 0);
            MText m = new MText();
            m.Location = new Point3d(30000, 20000, 0); m.TextHeight = 250; m.Contents = "GHI CHÚ:\\P1. ĐẦU PHUN SPRINKLER K=5,6 68°C"; m.Layer = "0";
            Them(m);
        }

        // KM = K + MText có khung kéo rộng hơn chữ: "K80" chèn (3000,1800), khung 2500 phủ qua đầu (5000,1500) mà chữ thật sát đầu (2600,1500); "K115" khung 6400
        // có mép phải sát đầu (0,4500) mà chữ thật cách 5,7 m. Đầu (2600,4500) thuộc tính K = "5.600" (kiểu Mỹ, đọc ra 5600). Tủ HVT_TU đã mang XData k (bản trước 23/12 ghi K cho mọi block được chọn): vẫn là tủ. Block lạ GHE_NGOI vẽ
        // CUỐI CÙNG ("Select objects: L"), cách ống 0,7 m
        void CaKm()
        {
            NhanM(3000, 1800, 2500, "K80"); NhanM(-6500, 4600, 6400, "K115");
            Ong(2600, 1500, 2600, 4500, 25); DauTt("SPRINKLER A3", 2600, 4500, "K", "5.600");
            GhiXd(ChenKhoi("HVT_TU", 7000, 500), "k=4");
            ChenKhoi("GHE_NGOI", 8000, 700);
        }

        void NhanM(double x, double y, double khung, string t)
        {
            MText m = new MText();
            m.Location = new Point3d(x, y, 0); m.TextHeight = 250; m.Width = khung; m.Contents = t; m.Layer = "0";
            Them(m);
        }

        // ND = bản vẽ kiểu người dùng: block tên vô nghĩa, hình cách điểm chèn hàng trăm mét, chèn xoay + lật; nhánh trên layer DN, ống chính layer 0 cùng màu; đám mây
        // khoanh vùng; tủ kèm vòng tầm phủ 40 m; trục đứng "100"; bảng chú thích là một block chứa block mẫu + chữ; chữ DN là MText khung rộng, xoay, hai dòng
        void CaNd()
        {
            const double X = 500000, Y = 80000;
            Net("0", 240, false, 0, 0, 0, 12000); Net("0", 240, false, 0, 0, -20000, 0);
            ObjectId dau = KhoiVe("ZZ_DAU", new Circle(new Point3d(X, Y, 0), Vector3d.ZAxis, 150), new Line(new Point3d(X - 150, Y, 0), new Point3d(X + 150, Y, 0)), ChuVe("SP", X + 400, Y));
            ObjectId tu = KhoiVe("ZZ_TU", new Line(new Point3d(X - 600, Y - 200, 0), new Point3d(X + 600, Y + 200, 0)), new Circle(new Point3d(X, Y, 0), Vector3d.ZAxis, 40000));
            ObjectId dung = KhoiVe("100", new Circle(new Point3d(X, Y, 0), Vector3d.ZAxis, 78), new Circle(new Point3d(X, Y, 0), Vector3d.ZAxis, 71));
            for (int i = 0; i < 4; i++)
            {
                Net("$.2.9DN25", 240, false, 0, 3000 * i, 9000, 3000 * i);
                for (int k = 1; k <= 3; k++) DatTam(dau, X, Y, 3000 * k, 3000 * i, k == 2 ? -1.5 : 1.5, i * Math.PI / 2);
            }
            Polyline may = Net("$.2.9DN25", 240, true, 2000, -1000, 5000, -1000, 8000, -1000, 8000, 1000, 8000, 4000, 5000, 4000, 2000, 4000, 2000, 1000);
            for (int i = 0; i < may.NumberOfVertices; i++) may.SetBulgeAt(i, 0.5);
            DatTam(tu, X, Y, -10000, 200, 1, 0); DatTam(dung, X, Y, -20000, 0, 1, 0);
            MText m = new MText(); m.Location = new Point3d(-300, 5000, 0); m.TextHeight = 250; m.Width = 9000; m.Rotation = Math.PI / 2; m.Contents = "DN80"; m.Layer = "0"; Them(m);
            m = new MText(); m.Location = new Point3d(1000, 700, 0); m.TextHeight = 250; m.Width = 6000; m.Contents = "L=9m\\PDN25"; m.Layer = "0"; Them(m);
            // mũi chỉ kiểu Leader không còn liên kết với chữ: hai câu chồng nhau; câu cỡ ống đứng xuống dòng; MLeader; chữ không mũi
            ChuM("Trục đứng DN100\\Pkết nối mạch vòng DN125", -18000, 3000); ChuM("DN32", -18000, 2050); MuiVe(-19900, 100, -18000, 2150);
            ChuM("TRỤC ĐỨNG\\PDN65", -14000, -2000); MuiVe(-15000, -200, -14000, -2700);
            ChuM("KẾT NỐI VỀ CỤM BƠM PCCC", -26000, 3000); MuiVe(-20500, 0, -26000, 2600);
            ChuM("PHÒNG BƠM", -30000, -5000); ChuM("CHI TIẾT PHÒNG BƠM", -30000, -7000);
            MLeader ml = new MLeader(); ml.SetDatabaseDefaults(db); ml.ContentType = ContentType.MTextContent;
            MText mt = new MText(); mt.SetDatabaseDefaults(db); mt.TextHeight = 250; mt.Contents = "HỌNG TIẾP NƯỚC"; mt.Location = new Point3d(-3000, -4000, 0); ml.MText = mt;
            int dong = ml.AddLeaderLine(new Point3d(-3000, -4000, 0)); ml.AddFirstVertex(dong, new Point3d(-5000, -1000, 0)); ml.Layer = "0"; Them(ml);
            BlockTableRecord ct = (BlockTableRecord)tr.GetObject(KhoiVe("ZZ_CT", ChuVe("ĐẦU PHUN SPINKLER HƯỚNG LÊN, K = 8.0", 3000, 0), ChuVe("TỦ CHỮA CHÁY", 3000, -2000)), OpenMode.ForWrite);
            foreach (KeyValuePair<ObjectId, double> x in new Dictionary<ObjectId, double> { { dau, 0 }, { tu, -2000 } })
            {
                BlockReference b = new BlockReference(new Point3d(1000 - X, x.Value - Y, 0), x.Key); ct.AppendEntity(b); tr.AddNewlyCreatedDBObject(b, true);
            }
            DatTam(ct.ObjectId, 0, 0, 300000, 300000, 1, 0);
        }

        // NDB = mọi ống trên một layer không ghi cỡ, khung là cả bản vẽ. Nhánh y = 0: ký hiệu lệch một phía (hộp hình lệch điểm chèn 1,15 m), chèn xoay, lật; y = 3000: block tên lạ hình cách điểm chèn
        // hàng trăm mét, kèm vòng bảo vệ R 2,1 m, có nhãn họng nước đặt cạnh; y = 6000: đầu phun theo tên; y = 9000: block của người dùng mang MA_VT, hình ở xa điểm chèn.
        // Ống chính ghi DN100 bằng MLeader, DN65 bằng Leader mà chữ nằm sát nhánh y = 6000.
        // Bảng chú thích ở x = 60000 cũng nằm trong khung, chỉ một dòng nói về tủ, dòng kia là van: block mẫu ZZ_TUB phải thành tủ
        // Ký hiệu ống đứng ở (0, -6000), câu "TRỤC ĐỨNG DN80" viết cạnh nó, không mũi chỉ; ống thoát nước x = -20000 và nét layer PCCC_ONG_SPK x = -25000 không phải ống của mạng
        void CaNdb()
        {
            const double X = 500000, Y = 80000;
            ObjectId[] dau = {
                KhoiVe("DAU PHUN NGANG", new Circle(Point3d.Origin, Vector3d.ZAxis, 100), new Line(Point3d.Origin, new Point3d(300, 2400, 0)), new Line(Point3d.Origin, new Point3d(-300, 2400, 0))),
                KhoiVe("ZZ_VONG", new Circle(new Point3d(X, Y, 0), Vector3d.ZAxis, 150), new Circle(new Point3d(X, Y, 0), Vector3d.ZAxis, 2100)),
                KhoiVe("SPRINKLER X", new Circle(Point3d.Origin, Vector3d.ZAxis, 150)),
                KhoiVe("ZZ_MA", new Circle(new Point3d(X, Y, 0), Vector3d.ZAxis, 200)) };
            Net("ONG", 1, false, 0, -6000, 0, 9000);
            for (int i = 0; i < 4; i++)
            {
                bool xa = i % 2 == 1; Net("ONG", 1, false, 0, 3000 * i, 9000, 3000 * i); ChuM("DN32", 7000, 3000 * i + 400);
                for (int k = 1; k <= 3; k++)
                {
                    BlockReference b = DatTam(dau[i], xa ? X : 0, xa ? Y : 0, 3000 * k, 3000 * i, k == 2 ? -1 : 1, k == 3 ? Math.PI : 0);
                    if (i < 3) continue;
                    AttributeReference a = new AttributeReference(b.Position, "SPR_DAU_UP", "MA_VT", db.Textstyle); a.Height = 100; b.AttributeCollection.AppendAttribute(a); tr.AddNewlyCreatedDBObject(a, true);
                }
            }
            ChuM("HỌNG NƯỚC CHỮA CHÁY VÁCH TƯỜNG", 4000, 3125);
            DatTam(KhoiVe("ZZ_TUB", new Line(new Point3d(-300, -100, 0), new Point3d(300, 100, 0))), 0, 0, 60000, 30000, 1, 0); ChuM("TỦ CHỮA CHÁY VÁCH TƯỜNG", 61000, 30125);
            DatTam(KhoiVe("ZZ_CHAN", new Line(new Point3d(-200, -100, 0), new Point3d(200, 100, 0))), 0, 0, 60000, 28500, 1, 0); ChuM("VAN CHẶN", 61000, 28625);
            ChuM("DN65", 3000, 6650); MuiVe(0, 7500, 2950, 6525);
            Layer("PCCC_TT_ONGDUNG"); Circle truc = new Circle(new Point3d(0, -6000, 0), Vector3d.ZAxis, 100); truc.Layer = "PCCC_TT_ONGDUNG"; Them(truc); ChuM("TRỤC ĐỨNG DN80", 300, -5800);
            Net("ONG THOAT NUOC", 5, false, -20000, 0, -20000, 5000); Net("PCCC_ONG_SPK", 5, false, -25000, 0, -25000, 5000);
            MLeader ml = new MLeader(); ml.SetDatabaseDefaults(db); ml.ContentType = ContentType.MTextContent;
            MText mt = new MText(); mt.SetDatabaseDefaults(db); mt.TextHeight = 250; mt.Contents = "DN100"; mt.Location = new Point3d(-4000, -4000, 0); ml.MText = mt;
            int dong = ml.AddLeaderLine(new Point3d(-4000, -4000, 0)); ml.AddFirstVertex(dong, new Point3d(0, -3000, 0)); ml.Layer = "0"; Them(ml);
        }

        void ChuM(string t, double x, double y) { MText m = new MText(); m.Location = new Point3d(x, y, 0); m.TextHeight = 250; m.Contents = t; m.Layer = "0"; Them(m); }
        void MuiVe(double x, double y, double x2, double y2)
        {
            Leader l = new Leader(); l.SetDatabaseDefaults(db); l.AppendVertex(new Point3d(x, y, 0)); l.AppendVertex(new Point3d(x2 - 800, y2, 0)); l.AppendVertex(new Point3d(x2, y2, 0)); l.Layer = "0"; Them(l);
        }

        Polyline Net(string layer, int mau, bool kin, params double[] xy)
        {
            Layer(layer); Polyline p = new Polyline();
            for (int i = 0; i < xy.Length; i += 2) p.AddVertexAt(i / 2, new Point2d(xy[i], xy[i + 1]), 0, 0, 0);
            p.Closed = kin; p.Layer = layer; p.ColorIndex = mau; Them(p); return p;
        }

        static DBText ChuVe(string t, double x, double y) { DBText c = new DBText(); c.Position = new Point3d(x, y, 0); c.Height = 300; c.TextString = t; return c; }

        ObjectId KhoiVe(string ten, params Entity[] hinh)
        {
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForWrite); BlockTableRecord b = new BlockTableRecord(); b.Name = ten;
            ObjectId id = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
            foreach (Entity e in hinh) { e.Layer = "0"; b.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); }
            return id;
        }

        // chèn sao cho điểm (gx, gy) của định nghĩa rơi đúng (x, y); tl < 0 = lật theo trục x
        BlockReference DatTam(ObjectId khoi, double gx, double gy, double x, double y, double tl, double goc)
        {
            BlockReference b = new BlockReference(Point3d.Origin, khoi); b.ScaleFactors = new Scale3d(tl, Math.Abs(tl), Math.Abs(tl)); b.Rotation = goc; b.Layer = "0";
            Point3d t = new Point3d(gx, gy, 0).TransformBy(b.BlockTransform); b.Position = new Point3d(x - t.X, y - t.Y, 0); Them(b); return b;
        }

        static void InNhanDang(Editor ed)
        {
            DuLieuQuet q = PhienThuyLuc.DuLieu; CultureInfo c = CultureInfo.InvariantCulture; List<string> d = new List<string>();
            foreach (DauTho x in q.Dau) d.Add(string.Format(c, "{0:0.000},{1:0.000},{2}", x.X, x.Y, x.Huong)); d.Sort(StringComparer.Ordinal);
            ed.WriteMessage("\n[THU] ND dau=" + string.Join(";", d.ToArray())); d.Clear();
            foreach (HongTho x in q.Hong) d.Add(string.Format(c, "{0:0.000},{1:0.000}", x.X, x.Y));
            ed.WriteMessage("\n[THU] ND tu=" + string.Join(";", d.ToArray())); d.Clear();
            foreach (OngDungTho x in q.OngDung) d.Add(string.Format(c, "{0:0.000},{1:0.000},{2:0.000},DN{3}", x.X, x.Y, x.R, x.Dn));
            ed.WriteMessage("\n[THU] ND dung=" + string.Join(";", d.ToArray())); d.Clear();
            foreach (ChuTho x in q.Chu) if (x.Loai == "dn") d.Add(string.Format(c, "{0}@{1:0.0},{2:0.0},{3:0.00}", x.Chu, x.X, x.Y, x.Goc));
            ed.WriteMessage("\n[THU] ND chu=" + string.Join(";", d.ToArray())); d.Clear();
            foreach (ChuTho x in q.Chu) if (x.Loai == "bom" || x.Loai == "tiep_nuoc") d.Add(string.Format(c, "{0}@{1:0.0},{2:0.0}", x.Loai, x.X, x.Y));
            d.Sort(StringComparer.Ordinal); ed.WriteMessage("\n[THU] ND nuoc=" + string.Join(";", d.ToArray())); d.Clear();
            foreach (DoanTho x in q.Doan) if (!d.Contains(x.Ky + ":" + x.Dn)) d.Add(x.Ky + ":" + x.Dn);
            ed.WriteMessage("\n[THU] ND ky=" + string.Join(";", d.ToArray()) + " doan=" + q.Doan.Count); d.Clear();
            foreach (UngVien x in q.UngVien) d.Add(x.Khoa + "=" + x.Nhan + (x.DaDung ? "*" : "") + (x.NguoiDung ? "!" : ""));
            string ung = string.Join(";", d.ToArray()); d.Clear();
            foreach (DoanTho x in q.DoanNgoai) d.Add(string.Format(c, "{0}@{1:0.0},{2:0.0}>{3:0.0},{4:0.0}", x.Layer, x.X1, x.Y1, x.X2, x.Y2));
            ed.WriteMessage("\n[THU] ND ung=" + ung + " ngoai=" + string.Join(";", d.ToArray()));
        }

        // D: TT1, ống chính DN50 vẽ CUỐI CÙNG trên layer không DN ("Select objects: L" chọn được) — cụm van vẽ trước
        void CaD()
        {
            Chuoi(0, 0, 0, -1, new double[] { 1500, 3000 }, new int[] { 25, 25 });
            Chuoi(0, 0, 0, 1, new double[] { 1500, 3000 }, new int[] { 25, 25 });
            Van(10000, 0);
            Ong(0, 0, 10000, 0, 0);
        }
    }
}
