// Thu18_SoatLai.cs — phép tính 18, các lỗi lượt review 25/12 (mã 18T-*, 18V-*): nhận loại phòng, số mặc định, số thực dùng trong bảng, phiên giữ số gõ riêng, hai mặt bằng cùng tầng.
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.AmThanh;
using TKPCCC.TinhToan.MoPhong;

public partial class Thu18_AmThanh
{
    static void Soat2(ThuKiem k) { LoaiPhong(k); SoThucDung(k); ChuaKiem(k); MacDinh(k); DiemDo(k); SoHieu(k); NhoSoRieng(k); DaVe(k); HaiMatBang(k); }

    // ---------- lượt soát cuối (mã 18C-*) ----------
    static void Soat3(ThuKiem k) { BuNhau(k); XepNgoai(k); TenNgu(k); DeXuatLai(k); XoaThietBi(k); }

    static PhongAm Bo(string ten, string ly) { PhongAm p = P(ten, 0, 0, 6, 5, 0.5); p.LyDoBo = ly; return p; }
    static KqAmThanh Hai(ThuKiem k, string ca, MatBangAm a, MatBangAm b) { PhienAmThanh.DatQuet("bu" + (++so) + ".dwg", new List<MatBangAm> { a, b }); return Tinh(k, ca); }
    static string Kl(KqAmThanh q) { return q.So.KetLuan().ToString(); }
    static string Ghi(KqAmThanh q, string ten) { PhepKiem p = q.So.Kiem.Find(x => x.Ten.Contains(ten)); return p == null ? "(không có dòng)" : p.Muc + ": " + p.GhiChu; }

    static void BuNhau(ThuKiem k)
    {
        // văn phòng 6 x 5, ồn 55: một chuông 90 dB hoặc một loa 90 dB 1 W là đủ (18V-6), nên KHÔNG ĐẠT ở đây chỉ do thiếu hẳn một hệ
        Func<PhongAm> vp = () => P("Văn phòng", 0, 0, 6, 5, 0.5), hop = () => P("Phòng họp", 0, 0, 6, 5, 0.5); Func<string, NguonAm> chuong = s => Kh("BC_CHUONG", s, 3, 0.1), loa = s => Kh("BC_LOA_TRAN", s, 3, 2.5);
        KqAmThanh q = Hai(k, "18C-5 H", Tang("T2", 0, vp(), chuong("1")), Tang("T2", 60, Bo("Phòng họp", "gạch chéo"), chuong("2"), loa("3"))); k.Chu("18C-5 phòng của mặt bằng có loa bị xếp ngoài: khu thiếu loa KHÔNG ĐẠT", Kl(q), "KhongDat");
        k.Chua("18C-5 nêu mặt bằng có loa mà không phòng nào được kiểm, kèm phòng xếp ngoài", Ghi(q, "Loa: mặt bằng không có phòng nào được kiểm"), "CanhBao: T2 (mặt bằng có còi, chuông, loa): T2 · Phòng họp (gạch chéo)");
        q = Hai(k, "18C-5 I1", Tang("T2", 0, vp(), chuong("1")), new MatBangAm { Ten = "T2", GocX = 60, Nguon = new List<NguonAm> { new NguonAm { Ma = "BC_LOA_TRAN", Khoa = "2", X = 3, Y = 2.5 } } }); k.Dung("18C-5 mặt bằng loa không nhận được phòng nào: KHÔNG ĐẠT, có nói", Kl(q) == "KhongDat" && Ghi(q, "Loa: mặt bằng không có phòng nào được kiểm").Contains("không nhận được phòng nào"), Kl(q) + Ghi(q, "Loa: mặt bằng"));
        q = Hai(k, "18C-5 H2", Tang("T2", 0, vp(), chuong("1")), Tang("T2", 60, hop(), chuong("2"), loa("3"))); k.Chu("18C-2 khu kia đủ hai hệ, khu này quên loa: KHÔNG ĐẠT", Kl(q), "KhongDat");
        PhienAmThanh.Mb[1].Phong[0].Kiem = "Không"; k.Chu("18C-5 người dùng bỏ kiểm hết khu kia: vẫn KHÔNG ĐẠT", Kl(PhienAmThanh.Tinh()), "KhongDat");
        // khu A đủ, khu B trống: đề xuất còi rồi loa, cả hai hệ của khu B đều được thêm
        Hai(k, "18C-2 C", Tang("T2", 0, vp(), chuong("1"), loa("2")), Tang("T2", 60, hop())); KqDeXuatAm c = PhienAmThanh.DeXuat(HeAm.Coi); PhienAmThanh.NhanDeXuat(c); KqDeXuatAm l = PhienAmThanh.DeXuat(HeAm.Loa); PhienAmThanh.NhanDeXuat(l);
        k.Dung("18C-2 đề xuất còi rồi loa: khu trống được thêm cả hai hệ", c.Them.Count == 1 && l.Them.Count == 1 && l.Them[0].Mb == 1 && l.BoKiem.Count == 0, c.Them.Count + " " + l.Them.Count); k.Chu("18C-2 sau đó ĐẠT", Kl(Tinh(k, "18C-2 C2")), "Dat");
        // bù nhau thật: nói rõ mặt bằng nào không kiểm hệ nào, cả ở kết quả đề xuất
        q = Hai(k, "18C-2 bù", Tang("T2", 0, vp(), chuong("1")), Tang("T2", 60, hop(), loa("2"))); k.Dung("18C-2 bù nhau: mỗi mặt bằng một hệ, CẢNH BÁO", Kl(q) == "CanhBao" && q.Phong.Count == 2, Kl(q) + q.Phong.Count);
        k.Chua("18C-2 nêu mặt bằng không kiểm loa", Ghi(q, "Loa: vẽ ở mặt bằng khác"), "CanhBao: Không kiểm loa ở: T2 (mặt bằng chỉ có còi, chuông)"); k.Chu("18C-2 đề xuất loa nêu mặt bằng chưa xét", string.Join("|", PhienAmThanh.DeXuat(HeAm.Loa).BoKiem.ToArray()), "T2 (mặt bằng chỉ có còi, chuông)");
        // 18D-5: hai khu cùng tên tầng cùng thiếu loa: nói có hai mặt bằng
        PhienAmThanh.DatQuet("bu" + (++so) + ".dwg", new List<MatBangAm> { Tang("T2", 0, vp(), chuong("1")), Tang("T2", 60, hop(), loa("2")), Tang("T2", 120, vp(), chuong("3")) }); k.Chua("18D-5 hai mặt bằng cùng tên không kiểm loa: nêu số mặt bằng", Ghi(Tinh(k, "18D-5"), "Loa: vẽ ở mặt bằng khác"), "T2 (2 mặt bằng chỉ có còi, chuông)");
        // 18C-11: có chuông, chỉ là phòng của mặt bằng có chuông bị xếp ngoài
        q = Hai(k, "18C-11", Tang("T2", 0, Bo("Phòng họp", "gạch chéo"), chuong("1")), Tang("T2", 60, vp(), loa("2"))); k.Dung("18C-11 không nói vùng quét chỉ có loa", !q.So.LuuYDau.Contains("chỉ có loa"), q.So.LuuYDau); k.Chua("18C-11 nói có chuông mà phòng bị xếp ngoài", Ghi(q, "Còi, chuông: mặt bằng không có phòng nào được kiểm"), "T2 (mặt bằng chỉ có còi, chuông): T2 · Phòng họp (gạch chéo)");
        Quet(M(new List<PhongAm> { Bo("Phòng họp", "gạch chéo") }, chuong("1"))); string loi = string.Join("|", PhienAmThanh.Tinh().Loi.ToArray()); k.Dung("18C-11 mọi phòng bị xếp ngoài: nêu tên phòng, nói đánh dấu Kiểm", loi.Contains("Phòng họp (gạch chéo)") && loi.Contains("dấu Kiểm"), loi);
    }

    static void XepNgoai(ThuKiem k)
    {
        // 18C-1: đổi lý do thành giếng thang chỉ khi chữ thật trên bản vẽ nói vậy
        const string G = "Giếng thang, hộp kỹ thuật: không có người";
        foreach (string[] t in new string[][] { new string[] { "Thang máy, buồng thang", "thang máy, buồng thang", "thang máy, buồng thang" }, new string[] { "THANG MÁY", "thang máy, buồng thang", "thang máy, buồng thang" }, new string[] { "THANG MÁY", "ô dấu X", G }, new string[] { "GIẾNG THANG MÁY 1", "", G }, new string[] { "PHÒNG HỌP", "WC", "WC" } })
            k.Chu("18C-1 \"" + t[0] + "\", lý do \"" + t[1] + "\"", PhienAmThanh.LyDoBoCua(t[0], t[1]), t[2]);
        Func<string, string, KqAmThanh> q = delegate(string ten, string ly) { Quet(M(new List<PhongAm> { P("Văn phòng", 10, 0, 6, 5, 0.5), Bo(ten, ly) }, new NguonAm { Ma = "BC_CHUONG", Khoa = "1", X = 13, Y = 0.1, Phong = 0 })); return Tinh(k, "18T-5 " + ten + " " + ly); };
        k.Chu("18C-1 buồng thang không có chữ tên ⇒ CẢNH BÁO", Kl(q("Thang máy, buồng thang", PhienAmThanh.LyDoBoCua("Thang máy, buồng thang", "thang máy, buồng thang"))), "CanhBao");
        foreach (string ly in new string[] { "gạch chéo", "ô dấu X", "ngoài đường trục", "cụm nhỏ tách xa nhà" })
        {
            KqAmThanh r = q("PHÒNG BẢO VỆ", ly); k.Chua("18T-5 phòng có tên bị bỏ vì \"" + ly + "\" ⇒ CẢNH BÁO, nêu tên", Ghi(r, "Phòng chưa kiểm"), "CanhBao: PHÒNG BẢO VỆ (" + ly + ")"); k.Chu("  bảng trên bản vẽ cũng nêu", Soat(r), "Phòng chưa kiểm: PHÒNG BẢO VỆ (" + ly + ").");
            k.Chu("18T-5 vùng không tên bị bỏ vì \"" + ly + "\" ⇒ không nhắc", Kl(q(char.ToUpper(ly[0]) + ly.Substring(1), ly)), "Dat");
        }
        // phòng máy chưa tính được: không được kết luận ĐẠT, thuyết minh phải nêu tên phòng
        q("KHO", "WC"); PhienAmThanh.Mb[0].Phong[1].Kiem = "Không"; k.Chu("18E quét hết mọi phòng", Kl(PhienAmThanh.Tinh()), "Dat");
        PhienAmThanh.LuuY.Add("T1: phòng có tên mà nằm ngoài mọi vùng, máy chưa tính: HẦM XE."); KqAmThanh cu = PhienAmThanh.Tinh(); k.Chua("18E còn phòng chưa tính ⇒ CẢNH BÁO, nêu tên", Kl(cu) + " " + Ghi(cu, "Phần chưa tính của lần quét"), "CanhBao CanhBao: T1: phòng có tên mà nằm ngoài mọi vùng, máy chưa tính: HẦM XE");
        k.Chua("18E đầu thuyết minh nói chưa phủ hết", cu.So.LuuYDau, "chưa phủ hết mặt bằng");
        // tờ in ra không kèm thuyết minh: bảng theo phòng của cả hai hệ phải có dòng Phải soát, quét hết thì không có
        k.Chu("18E bảng trên bản vẽ có dòng Phải soát", Soat(cu), "T1: phòng có tên mà nằm ngoài mọi vùng, máy chưa tính: HẦM XE."); PhienAmThanh.LuuY.Clear(); k.Chu("18E quét hết thì bảng không có dòng đó", Soat(PhienAmThanh.Tinh()), "không");
        Quet(M(new List<PhongAm> { P("Văn phòng", 0, 0, 5, 5, 0.5), Bo("KHO", "WC") }, N("BC_CHUONG", 2.5, 2.5, 0), N("BC_LOA_TRAN", 2.5, 2, 0))); PhienAmThanh.LuuY.Add("T1: phòng có tên mà nằm ngoài mọi vùng, máy chưa tính: HẦM XE.");
        k.Chu("18E có cả còi và loa: cả hai bảng đều nêu đủ", Soat(Tinh(k, "18E hai hệ")), "Phòng chưa kiểm: KHO (WC).+T1: phòng có tên mà nằm ngoài mọi vùng, máy chưa tính: HẦM XE. / Phòng chưa kiểm: KHO (WC).+T1: phòng có tên mà nằm ngoài mọi vùng, máy chưa tính: HẦM XE."); PhienAmThanh.LuuY.Clear();
        k.Chu("18T-5 giếng có tên thật: không nhắc", Kl(q("THANG MÁY", PhienAmThanh.LyDoBoCua("THANG MÁY", "ô dấu X"))), "Dat");
        // 18C-3: "Không" = người dùng đã tự soát, sống qua lần quét lại
        Func<MatBangAm> m = () => { MatBangAm t = Tang("T1", 0, P("Văn phòng", 0, 0, 6, 5, 0.5), Kh("BC_CHUONG", "1", 3, 0.1)); PhongAm w = P("WC", 10, 0, 2, 2, 0.5); w.LyDoBo = "WC"; t.Phong.Add(w); return t; }; string bv = "soat" + (++so) + ".dwg";
        PhienAmThanh.DatQuet(bv, new List<MatBangAm> { m() }); k.Chua("18C-3 câu nhắc nói cách ghi đã tự soát", Ghi(Tinh(k, "18C-3"), "Phòng chưa kiểm"), "đánh dấu rồi bỏ dấu"); PhienAmThanh.Mb[0].Phong[1].Kiem = "Không"; PhienAmThanh.DatQuet(bv, new List<MatBangAm> { m() });
        KqAmThanh s = Tinh(k, "18C-3 quét lại"); k.Chu("18C-3 đã tự soát, quét lại: hết nhắc", Kl(s), "Dat"); k.Dung("18C-3 ghi chú: người dùng đã tự soát", s.So.GhiChu.Exists(x => x.Contains("WC (người dùng đã tự soát)")), string.Join("|", s.So.GhiChu.ToArray()));
        // 18T-10: loa gắn tường kiểm cách trần theo trần mặc định 3 m: 3 − 2,5 = 0,5 ĐẠT; trần thật 2,6: 0,1 < 0,15
        Quet(M(new List<PhongAm> { P("Văn phòng", 0, 0, 6, 5, 0.5) }, N("BC_LOA_HOP", 3, 0.1, 0))); k.Dung("18T-10 loa gắn tường: nhắc cao trần mặc định, nêu số hiệu", Tinh(k, "18T-10 tường").So.LuuYDau.Contains("cách trần theo cao trần mặc định 3 m (quy ước)") && PhienAmThanh.Tinh().So.LuuYDau.Contains("L1 (Văn phòng)"), PhienAmThanh.Tinh().So.LuuYDau);
        PhienAmThanh.Mb[0].Phong[0].CaoTran = "2,6"; k.Dung("18T-10 gõ trần thật 2,6: hết nhắc, KHÔNG ĐẠT", !PhienAmThanh.Tinh().So.LuuYDau.Contains("mặc định") && Kiem(PhienAmThanh.Tinh(), "Loa gắn tường: cách trần") == "KhongDat", PhienAmThanh.Tinh().So.LuuYDau);
    }

    static void TenNgu(ThuKiem k)
    {
        foreach (string t in new string[] { "P. BỆNH 3", "P.BỆNH NHÂN", "PHÒNG BỆNH", "P. TRỌ 3", "P.TRỌ 05", "DÃY TRỌ", "NHÀ TRỌ", "NHÀ NGHỈ", "PHÒNG NHÀ NGHỈ 3", "P. NGHỈ", "P.NGHỈ TRƯA", "PHÒNG NGHỈ CÔNG NHÂN", "KTX NAM", "KÝ TÚC XÁ", "PHÒNG TWIN 301", "PHÒNG HAI GIƯỜNG", "PHÒNG MỘT GIƯỜNG", "PHÒNG 01 GIƯỜNG LỚN", "PHÒNG NGỦ CÓ KHO", "PHONG NGU 2", "PHÒNG NGU\u0309 5" })
            k.Dung("18T-9 \"" + t + "\" là khu vực ngủ", PhienAmThanh.LoaiTheoTen(t).Ngu, PhienAmThanh.LoaiTheoTen(t).Ma);
        foreach (string[] t in new string[][] { new string[] { "PHÒNG HỌC NGOẠI NGỮ", "HOC" }, new string[] { "TRUNG TÂM NGOẠI NGỮ", "KHAC" }, new string[] { "PHONG HOC NGOAI NGU", "HOC" }, new string[] { "PHÒNG NGÔN NGỮ TRỊ LIỆU", "KHAC" }, new string[] { "KHO CÁ NGỪ", "KHO" }, new string[] { "KHU SƠ CHẾ CÁ NGỪ", "KHAC" }, new string[] { "KHU LẮP RÁP GIƯỜNG TẦNG", "SX" },
            new string[] { "SHOWROOM GIƯỜNG ĐÔI", "BAN" }, new string[] { "TRƯNG BÀY GIƯỜNG ĐƠN", "BAN" }, new string[] { "KHO 2 GIƯỜNG", "KHO" }, new string[] { "KHO KTX", "KHO" }, new string[] { "SẢN XUẤT GIƯỜNG ĐÔI", "SX" }, new string[] { "PHÒNG MASTER CONTROL", "KHAC" }, new string[] { "PHÒNG Ô ZÔN", "KHAC" }, new string[] { "P. TRỢ LÝ", "KHAC" }, new string[] { "PHÒNG HỘI NGHỊ", "DONG" } })
            k.Chu("18C-4/10 \"" + t[0] + "\" không là khu vực ngủ", PhienAmThanh.LoaiTheoTen(t[0]).Ma, t[1]);
        // 18D-1: tên ghép có chỗ ngủ thì theo chỗ ngủ (cần 75), dù có chữ kho, showroom
        foreach (string t in new string[] { "KHO + PHÒNG NGỦ", "KHO + P.NGỦ", "PHÒNG NGỦ (PHÍA TRÊN SHOWROOM)", "SHOWROOM + CĂN HỘ", "KHO - KTX", "KHO/CĂN HỘ", "PHÒNG NGỦ CẠNH PHÒNG QUẠT", "PHÒNG NGỦ CÔNG NHÂN SẢN XUẤT", "KTX CÔNG NHÂN XƯỞNG SẢN XUẤT", "PHÒNG NGHỈ CA SẢN XUẤT", "PHÒNG TRỰC ĐÊM", "P. TRỰC BAN ĐÊM", "PHÒNG ĐIỀU TRỊ TÍCH CỰC" })
            k.Dung("18D-1 \"" + t + "\" là khu vực ngủ", PhienAmThanh.LoaiTheoTen(t).Ngu, PhienAmThanh.LoaiTheoTen(t).Ma);
        // 18D-3: phòng máy của nhà có người ngủ vẫn là phòng máy (ồn 85), không thành phòng ngủ (ồn 35)
        foreach (string t in new string[] { "PHÒNG BƠM KTX", "PHÒNG MÁY PHÁT KTX", "PHÒNG BƠM NHÀ NGHỈ", "PHÒNG QUẠT TĂNG ÁP KTX", "TRẠM BƠM KTX", "PHÒNG MÁY NÉN KHÍ TWIN", "PHÒNG BƠM KHÁCH SẠN", "PHÒNG BƠM CĂN HỘ", "PHÒNG BƠM - KHÁCH SẠN", "PHÒNG MÁY PHÁT NHÀ DƯỠNG LÃO", "PHÒNG QUẠT KHU NỘI TRÚ", "PHÒNG BƠM" })
            k.Chu("18D-3 \"" + t + "\" là phòng máy", PhienAmThanh.LoaiTheoTen(t).Ma, "MAY");
        // phòng "Phòng khác": kê tên ở đầu thuyết minh, không mất khi gõ ồn nền rồi quét lại
        Func<MatBangAm> m = () => Tang("T1", 0, P("DELUXE 301", 0, 0, 6, 5, 0.5), Kh("BC_CHUONG", "1", 3, 0.1)); string bv = "khac" + (++so) + ".dwg"; PhienAmThanh.DatQuet(bv, new List<MatBangAm> { m() });
        k.Dung("18T-9 đầu thuyết minh kê phòng chưa rõ loại, nói phải làm gì", Tinh(k, "18T-9 khác").So.LuuYDau.Contains("55 dBA: DELUXE 301. Phòng nào có người ngủ thì đổi Loại phòng"), PhienAmThanh.Tinh().So.LuuYDau);
        PhienAmThanh.Mb[0].Phong[0].OnNen = "35"; PhienAmThanh.DatQuet(bv, new List<MatBangAm> { m() }); k.Chua("18T-9 gõ ồn nền rồi quét lại: vẫn còn", Tinh(k, "18T-9 gõ ồn").So.LuuYDau, "DELUXE 301. Phòng nào có người ngủ");
        PhienAmThanh.Mb[0].Phong[0].Loai = "NGU"; k.Dung("18T-9 đổi loại phòng rồi: hết nhắc", !PhienAmThanh.Tinh().So.LuuYDau.Contains("DELUXE"));
    }

    static void DeXuatLai(ThuKiem k)
    {
        // 18C-6: gõ số cho thiết bị đề xuất rồi bấm Đề xuất lần nữa
        Quet(Tang("T1", 0, P("Văn phòng", 0, 0, 6, 5, 0.5))); Action<HeAm> dx = he => PhienAmThanh.NhanDeXuat(PhienAmThanh.DeXuat(he)); dx(HeAm.Coi); dx(HeAm.Loa); Func<HeAm, NguonAm> g = he => PhienAmThanh.Mb[0].Nguon.Find(x => x.He == he && x.DeXuat);
        dx(HeAm.Loa); k.Dung("18C-6 không gõ gì: không nhắc", !Ly().Contains("không giữ được"), Ly()); string nac = g(HeAm.Loa).CongSuat;
        g(HeAm.Coi).Cao = "2,8"; g(HeAm.Loa).CongSuat = "6"; dx(HeAm.Coi); dx(HeAm.Loa); k.Chu("18C-6 đề xuất lại: giữ cao, công suất đã gõ", nac + "|" + g(HeAm.Coi).Cao + "|" + g(HeAm.Loa).CongSuat, "1|2,8|6"); k.Dung("18C-6 giữ được thì không nhắc", !Ly().Contains("không giữ được"), Ly());
        dx(HeAm.Loa); k.Chu("18C-6 bấm lần ba vẫn giữ", g(HeAm.Loa).CongSuat, "6");
        Ts("AT_DX_COI", "BC_COI_DEN"); dx(HeAm.Coi); k.Chua("18C-6 đổi mã: nói số nào không giữ được", Ly(), "không giữ được: C1 (Văn phòng), cao lắp 2,8"); dx(HeAm.Coi); k.Dung("18C-6 bấm lần nữa: câu cũ hết", !Ly().Contains("không giữ được"), Ly());
    }

    static void XoaThietBi(ThuKiem k)
    {
        // 18C-9: loa A1 có cao riêng bị xoá khỏi bản vẽ
        Func<bool, MatBangAm> m = du => du ? Tang("T1", 0, P("Văn phòng", 0, 0, 6, 5, 0.5), Kh("BC_LOA_HOP", "A1", 3, 0.1), Kh("BC_LOA_HOP", "A2", 5, 0.1)) : Tang("T1", 0, P("Văn phòng", 0, 0, 6, 5, 0.5), Kh("BC_LOA_HOP", "A2", 5, 0.1)); string bv = "xoa" + (++so) + ".dwg";
        PhienAmThanh.DatQuet(bv, new List<MatBangAm> { m(true) }, x => true); PhienAmThanh.Mb[0].Nguon[0].Cao = "2,4"; PhienAmThanh.DatQuet(bv, new List<MatBangAm> { m(false) }, x => x != "A1"); k.Dung("18C-9 đã xoá trên bản vẽ: nhắc bỏ số, không nói còn nhớ", Ly().Contains("1 thiết bị có số riêng đã bị xoá khỏi bản vẽ, plugin bỏ luôn số đó: L1, cao lắp 2,4 m.") && !Ly().Contains("vẫn được nhớ"), Ly());
        PhienAmThanh.DatQuet(bv, new List<MatBangAm> { m(false) }, x => x != "A1"); k.Dung("18C-9 quét lần nữa: hết nhắc", !Ly().Contains("đã bị xoá"), Ly());
        PhienAmThanh.DatQuet(bv, new List<MatBangAm> { m(true) }, x => true); PhienAmThanh.Mb[0].Nguon[0].Cao = "2,4"; PhienAmThanh.DatQuet(bv, new List<MatBangAm> { m(false) }, x => true); k.Chua("18C-9 còn trên bản vẽ, ngoài vùng quét: vẫn nhớ", Ly(), "vẫn được nhớ");
    }

    static MatBangAm Tang(string ten, double gx, PhongAm p, params NguonAm[] n) { MatBangAm m = M(new List<PhongAm> { p }, n); m.Ten = ten; m.GocX = gx; return m; }
    static NguonAm Kh(string ma, string khoa, double x, double y) { return new NguonAm { Ma = ma, Khoa = khoa, X = x, Y = y, Phong = 0 }; }
    static string Ly() { return string.Join("\n", PhienAmThanh.LuuY.ToArray()); }
    static string Soat(KqAmThanh q) { return string.Join(" / ", q.So.Bang.Where(b => b.Ten.Contains("THEO PHÒNG")).Select(b => { string[] h = b.Hang.Find(x => x[0] == "Phải soát"); return h == null ? "không" : h[1].Replace("\n", "+"); }).ToArray()); }
    static string Hang(KqAmThanh q, int bang) { return string.Join(" / ", q.So.Bang[bang].Hang.Select(h => string.Join("|", h.Take(5).ToArray())).ToArray()); }

    static void LoaiPhong(ThuKiem k)
    {
        // 18T-8, 18T-9: xét nhầm ngưỡng 65 thay vì 75 của khu vực ngủ (5.11.2.1)
        foreach (string t in new string[] { "PHÒNG NGỦ VIP", "NGỦ VIP 2", "KHÁCH SẠN VIP", "PHÒNG NGỦ CLUB", "PHÒNG Ở", "PHÒNG 2 GIƯỜNG", "BEDROOM 1", "MASTER BEDROOM", "SUITE", "2PN", "CĂN 3PN", "PHÒNG TÂN HÔN", "NHÀ TRỌ", "PHÒNG TRỌ 3" }) k.Chu("18T-8/9 \"" + t + "\" là khu vực ngủ", PhienAmThanh.LoaiTheoTen(t).Ma, "NGU");
        foreach (string t in new string[] { "PHÒNG BỆNH VIP", "NỘI TRÚ VIP", "PHÒNG LƯU BỆNH NHÂN" }) k.Chu("18T-8/9 \"" + t + "\" là buồng bệnh", PhienAmThanh.LoaiTheoTen(t).Ma, "BENH");
        // chữ VIP, BAR đứng một mình vẫn là phòng nhạc: bắt gõ ồn nền, không lấy 35 hay 55
        foreach (string t in new string[] { "VIP 3", "BAR KHÁCH SẠN", "KARAOKE KHÁCH SẠN", "LOUNGE", "PHÒNG HÁT 2" }) k.Chu("18T-8 \"" + t + "\" vẫn là phòng nhạc", PhienAmThanh.LoaiTheoTen(t).Ma, "NHAC");
        foreach (string t in new string[] { "PHÒNG Ô TÔ", "PHÒNG TRỢ LÝ", "KHO GIƯỜNG" }) k.Dung("18T-9 \"" + t + "\" không là khu vực ngủ", !PhienAmThanh.LoaiTheoTen(t).Ngu, PhienAmThanh.LoaiTheoTen(t).Ma);
        // chuông 90 dB cao 2,5 ở (6; 0,1), phòng 12 x 8: hai tên cho cùng mức, cùng ngưỡng, cùng KHÔNG ĐẠT
        Quet(M(new List<PhongAm> { P("PHÒNG NGỦ", 0, 0, 12, 8, 0.25), P("PHÒNG NGỦ VIP", 20, 0, 12, 8, 0.25) }, N("BC_CHUONG", 6, 0.1, 0), N("BC_CHUONG", 26, 0.1, 1))); KqAmThanh q = PhienAmThanh.Tinh();
        k.Dung("18T-8 phòng ngủ VIP xét như phòng ngủ: cần 75, KHÔNG ĐẠT", q.Phong.Count == 2 && q.Phong[0].Min == q.Phong[1].Min && q.Phong.TrueForAll(p => p.Muc == MucDat.KhongDat && p.LyDo.Contains("< 75")), string.Join("|", q.Loi.Concat(q.Phong.Select(p => p.Ten + " " + p.LyDo)).ToArray()));
        Quet(M(new List<PhongAm> { P("ABC", 0, 0, 4, 4, 1) }, N("BC_CHUONG", 2, 2, 0))); k.Chua("18T-9 phòng chưa rõ loại: nói không coi là khu vực ngủ", Tinh(k, "18T-9").So.LuuYDau, "KHÔNG coi là khu vực ngủ");
        Quet(M(new List<PhongAm> { P("Phòng hát 1", 0, 0, 4, 4, 1) }, N("BC_CHUONG", 2, 2, 0))); string l = string.Join("|", PhienAmThanh.Tinh().Loi.ToArray()); k.Dung("Thiếu ồn nền karaoke: nói thiếu gì, gõ ở đâu", l.Contains("Thiếu ồn nền (dBA)") && l.Contains("thẻ Phòng"), l);
    }

    static void SoThucDung(ThuKiem k)
    {
        // 18T-1, 18V-4: bảng THIẾT BỊ phải in số đem tính của từng cái
        Quet(M(new List<PhongAm> { P("Văn phòng", 0, 0, 10, 8, 0.5) }, N("BC_CHUONG", 2, 4, 0), N("BC_CHUONG", 8, 4, 0), N("BC_LOA_TRAN", 3, 3, 0), N("BC_LOA_TRAN", 7, 5, 0))); Ts("AT_TRAN", "5");
        k.Chu("18T-1 chưa gõ riêng: mỗi mã một dòng", Hang(Tinh(k, "18T-1"), 0), "BC_CHUONG|Chuông báo cháy|90 dB ở 1 m|2,5|2 / BC_LOA_TRAN|Loa âm trần thông báo, hướng dẫn thoát nạn|90 dB (1 W, 1 m), nấc 1 W|ở trần|2");
        PhienAmThanh.Mb[0].Nguon[0].Cao = "4"; PhienAmThanh.Mb[0].Nguon[3].CongSuat = "6"; string h = Hang(Tinh(k, "18T-1 gõ riêng"), 0);
        k.Dung("18T-1 cái gõ riêng thành dòng riêng, có số hiệu", h.Contains("|2,5|1: C2") && h.Contains("|4|1: C1") && h.Contains("nấc 1 W|ở trần|1: L2") && h.Contains("nấc 6 W|ở trần|1: L1"), h);
        // 18T-6: công suất không có trong các nấc
        k.Chu("18T-6 nấc có thật: không nhắc", Kiem(PhienAmThanh.Tinh(), "Loa: nấc công suất"), "(không có)"); PhienAmThanh.Mb[0].Nguon[3].CongSuat = "30"; k.Chu("18T-6 gõ 30 W khi hãng có 1; 3; 6 ⇒ CẢNH BÁO", Kiem(PhienAmThanh.Tinh(), "Loa: nấc công suất"), "CanhBao");
    }

    static void ChuaKiem(ThuKiem k)
    {
        // 18T-3: chỉ quét thấy loa
        Quet(M(new List<PhongAm> { P("Văn phòng", 0, 0, 5, 5, 0.5) }, N("BC_LOA_TRAN", 2.5, 2.5, 0))); KqAmThanh q = Tinh(k, "18T-3"); k.Dung("18T-3 chỉ có loa: nói còi, chuông chưa kiểm", Kiem(q, "Còi, chuông") == "ThongTin" && q.So.LuuYDau.Contains("CHƯA được kiểm"), q.So.LuuYDau);
        // 18T-5: WC bị xếp ngoài thì kết luận chung không được là ĐẠT trơn; giếng thang máy thì không có người
        Func<string, string> kl = delegate(string bo) { PhongAm wc = P("WC", 10, 0, 2, 2, 0.5); wc.LyDoBo = bo; Quet(M(new List<PhongAm> { P("Văn phòng", 0, 0, 5, 5, 0.5), wc }, N("BC_CHUONG", 2.5, 2.5, 0))); return Tinh(k, "18T-5 " + bo).So.KetLuan().ToString(); };
        k.Chu("18T-5 có WC chưa kiểm ⇒ CẢNH BÁO", kl("WC"), "CanhBao"); k.Chua("18T-5 nêu tên phòng", PhienAmThanh.Tinh().So.Kiem.Find(x => x.Ten == "Phòng chưa kiểm") == null ? "" : PhienAmThanh.Tinh().So.Kiem.Find(x => x.Ten == "Phòng chưa kiểm").GhiChu, "WC (WC)");
        PhienAmThanh.Mb[0].Phong[1].Kiem = "Không"; k.Chu("18T-5 người dùng tự bỏ ⇒ ĐẠT", PhienAmThanh.Tinh().So.KetLuan().ToString(), "Dat"); k.Chu("18T-5 giếng: không có người ⇒ ĐẠT", kl("Giếng thang, hộp kỹ thuật: không có người"), "Dat");
        // 18T-7: ồn 96, chỉ có BC_DEN
        Quet(M(new List<PhongAm> { P("Phòng máy", 0, 0, 4, 4, 1) }, N("BC_CHUONG", 2, 2, 0))); PhienAmThanh.Mb[0].Phong[0].OnNen = "96"; PhienAmThanh.Mb[0].Phong[0].CoDen = true; q = Tinh(k, "18T-7"); k.Chua("18T-7 chỉ có BC_DEN: nhắc đối chiếu đèn chớp nháy", q.So.Kiem.Find(x => x.Ten.StartsWith("Đèn chớp")).GhiChu, "chớp nháy: Phòng máy");
    }

    static void MacDinh(ThuKiem k)
    {
        // 18T-4: nút ấn ở (1,4 ± 0,2) m (5.10.4). Mẫu 101 dB: r = 0,5 (quy ước) ⇒ 101 + 6,02 = 107,1 > 105
        Quet(M(new List<PhongAm> { P("Hành lang", 0, 0, 10, 2, 0.5) }, N("BC_TOHOP", 5, 1, 0))); LoaiTbAm t = PhienAmThanh.DamBaoLoai("BC_TOHOP"); k.Chu("18T-4 tổ hợp có nút ấn: cao 1,4 m", t.Cao, "1,4");
        t.Db = "101"; KqPhongAm p = Tinh(k, "18T-4").Phong[0]; k.Dung("18T-4 tổ hợp 101 dB: lớn nhất 107,1 KHÔNG ĐẠT", p.Max == 107.1 && p.Muc == MucDat.KhongDat, p.Max + p.LyDo); k.Chu("18T-4 chuông vẫn 2,5 m", PhienAmThanh.DamBaoLoai("BC_CHUONG").Cao, "2,5");
        // K1: mã hệ địa chỉ quét được và lấy cùng mẫu, cao lắp, đèn chớp như mã thường
        Quet(M(new List<PhongAm> { P("Hành lang", 0, 0, 10, 2, 0.5) }));
        foreach (string ma in new string[] { "BC_CHUONG", "BC_COI_DEN", "BC_TOHOP" })
        {
            LoaiTbAm a = PhienAmThanh.DamBaoLoai(ma), b = PhienAmThanh.DamBaoLoai(ma + "_DC"); k.Dung("K1 " + ma + "_DC có trong mã quét", PhienAmThanh.MaQuet().Contains(ma + "_DC"));
            k.Chu("K1 " + ma + "_DC như " + ma, b == null ? "không có" : b.Mau + "|" + b.Db + "|" + b.Cao + "|" + b.Den, a.Mau + "|" + a.Db + "|" + a.Cao + "|" + a.Den);
        }
        // 18T-13: đổi mẫu gắn tường sang gắn trần thì tính ở cao trần
        Quet(M(new List<PhongAm> { P("Sảnh", 0, 0, 10, 10, 0.5) }, N("BC_LOA_HOP", 5, 5, 0))); Ts("AT_TRAN", "9"); t = PhienAmThanh.DamBaoLoai("BC_LOA_HOP"); PhienAmThanh.DatMau(t, "PC-658R"); k.So("18T-13 loa đổi sang mẫu gắn trần: tính ở trần 9 m", Tinh(k, "18T-13").Loa[0].Cao, 9, 1e-9);
        PhienAmThanh.DatMau(t, "BS-678"); k.Chu("18T-13 đổi lại mẫu gắn tường: về 2,5 m", t.Cao, "2,5"); t.Cao = "2,8"; PhienAmThanh.DatMau(t, "BS-1030B"); k.Chu("18T-13 đổi mẫu cùng chỗ gắn: giữ số gõ", t.Cao, "2,8");
        // 18T-10: thiết bị gắn trần mà cao trần còn là mặc định
        Quet(M(new List<PhongAm> { P("Kho", 0, 0, 10, 10, 0.5) }, N("BC_LOA_TRAN", 5, 5, 0))); k.Chua("18T-10 nhắc cao trần mặc định, nêu phòng", Tinh(k, "18T-10").So.LuuYDau, "cao trần mặc định 3 m (quy ước), trần thật cao hơn thì âm yếu hơn số tính: Kho.");
        PhienAmThanh.Mb[0].Phong[0].CaoTran = "9"; k.Dung("18T-10 gõ cao trần rồi: hết nhắc", !PhienAmThanh.Tinh().So.LuuYDau.Contains("cao trần mặc định"));
        // 18T-11: phòng không đọc được tường
        PhongAm r = P("Kho", 0, 0, 12, 12, 0.5); r.Tuong.Clear(); Quet(M(new List<PhongAm> { r })); k.Chua("18T-11 không đọc được tường: nhắc dời", string.Join("|", PhienAmThanh.DeXuat(HeAm.Coi).TomTat.ToArray()), "không đọc được tường");
    }

    static void DiemDo(ThuKiem k)
    {
        // 18T-14: phòng 6 x 5 vẽ theo tim tường, cửa sổ dày 0,2 nằm giữa ranh y = 0, từ x = 2 đến 4: hàng điểm y = 0,0625.. nằm trong bề dày kính
        PhongMp p = new PhongMp { Ten = "P", Bien = new List<double[]> { new double[] { 0, 0 }, new double[] { 6, 0 }, new double[] { 6, 5.1 }, new double[] { 0, 5.1 } } };
        Vach kinh = new Vach(LoaiVach.Kinh, true, new double[] { 2, -0.1 }, new double[] { 4, -0.1 }, new double[] { 4, 0.1 }, new double[] { 2, 0.1 }); CoVach co = new CoVach(new List<Vach> { kinh });
        List<double[]> d = BanDoAt.DiemDo(p, co); k.Dung("18T-14 không có điểm đo trong bề dày cửa sổ", d.Count > 400 && !d.Exists(q => q[0] > 2 && q[0] < 4 && q[1] < 0.1), d.Count + " " + d.Count(q => q[0] > 2 && q[0] < 4 && q[1] < 0.1));
        // 18T-15: xưởng 100 x 60: góc và mép tường phải có điểm đo như lưới 0,25 m
        p = new PhongMp { Ten = "X", Bien = new List<double[]> { new double[] { 0, 0 }, new double[] { 100, 0 }, new double[] { 100, 60 }, new double[] { 0, 60 } } }; d = BanDoAt.DiemDo(p, new CoVach(new List<Vach>()));
        k.Dung("18T-15 phòng 6 000 m²: có điểm đo ở bốn góc", new double[] { 0.125, 99.875 }.All(x => new double[] { 0.125, 59.875 }.All(y => d.Exists(q => Math.Abs(q[0] - x) < 1e-9 && Math.Abs(q[1] - y) < 1e-9))), d.Count.ToString()); k.Dung("18T-15 số điểm vẫn vừa phải", d.Count > 4000 && d.Count < 6000, d.Count.ToString());
    }

    static void SoHieu(ThuKiem k)
    {
        // 18T-12: L1 (2,5; 8), L2 (7,5; 2) nấc 1 W; thêm loa ở phòng B thì L1, L2 vẫn là hai loa đó
        Quet(M(new List<PhongAm> { P("Kho A", 0, 0, 10, 10, 0.5), P("Kho B", 20, 5, 10, 10, 0.5) }, N("BC_LOA_TRAN", 2.5, 8, 0), N("BC_LOA_TRAN", 7.5, 2, 0))); PhienAmThanh.Mb[0].Nguon[0].CongSuat = "3"; PhienAmThanh.Mb[0].Phong[0].OnNen = "64";
        KqDeXuatAm d = PhienAmThanh.DeXuat(HeAm.Loa); PhienAmThanh.NhanDeXuat(d); k.Dung("18T-12 số hiệu loa có sẵn không đổi sau đề xuất", d.Them.Count > 0 && PhienAmThanh.Mb[0].Nguon[0].Nhan == "L1" && PhienAmThanh.Mb[0].Nguon[1].Nhan == "L2", string.Join(" ", PhienAmThanh.Mb[0].Nguon.Select(g => g.Nhan).ToArray()));
        // 18V-1: đang kể thiết bị chưa vẽ
        k.Chua("18V-1 lưu ý đầu: kết quả kể cả đề xuất chưa vẽ", Tinh(k, "18V-1").So.LuuYDau, d.Them.Count + " thiết bị ĐỀ XUẤT chưa có trên bản vẽ");
    }

    static void NhoSoRieng(ThuKiem k)
    {
        // 18V-2 a: loa L1 gõ 0,8 W, cao 2 m; quét T2 rồi quét lại T1: vẫn 0,8 W, cao 2 < 2,3 nên vẫn KHÔNG ĐẠT
        Func<MatBangAm> t1 = () => Tang("T1", 0, P("Văn phòng", 0, 0, 6, 5, 0.5), Kh("BC_LOA_HOP", "B1", 3, 0.1)), t2 = () => Tang("T2", 60, P("Văn phòng", 0, 0, 6, 5, 0.5), Kh("BC_LOA_HOP", "B2", 3, 0.1)); string bv = "nho" + (++so) + ".dwg";
        Action<MatBangAm> quet = m => PhienAmThanh.DatQuet(bv, new List<MatBangAm> { m });
        quet(t1()); PhienAmThanh.Mb[0].Nguon[0].CongSuat = "0,8"; PhienAmThanh.Mb[0].Nguon[0].Cao = "2"; quet(t2()); k.Chua("18V-2 quét tầng khác: nói còn nhớ", Ly(), "riêng của 1 thiết bị không có trong vùng quét này vẫn được nhớ"); quet(t1()); NguonAm g = PhienAmThanh.Mb[0].Nguon[0];
        k.Chu("18V-2 quét T1, T2, T1: còn công suất, cao lắp riêng", g.CongSuat + "|" + g.Cao, "0,8|2"); k.Chu("18V-2 vẫn KHÔNG ĐẠT", Tinh(k, "18V-2").So.KetLuan().ToString(), "KhongDat"); k.Dung("18V-2 hết nhắc", !Ly().Contains("vẫn được nhớ"));
        g.CongSuat = g.Cao = ""; quet(t2()); quet(t1()); g = PhienAmThanh.Mb[0].Nguon[0]; k.Chu("18V-2 người dùng xoá thì không sống lại", g.CongSuat + "|" + g.Cao, "|");
        // 18V-8: chỉ sửa dB của thiết bị, hoặc chỉ gõ cao riêng, rồi sang bản vẽ khác: phải nói đã bỏ
        Quet(t1()); PhienAmThanh.DamBaoLoai("BC_LOA_HOP").Db = "80"; Quet(t1()); k.Chua("18V-8 bỏ số sửa ở bảng thiết bị: có báo", Ly(), "Đã bỏ số liệu gõ tay của"); PhienAmThanh.Mb[0].Nguon[0].Cao = "2,4"; Quet(t1()); k.Chua("18V-8 bỏ cao lắp riêng: có báo", Ly(), "Đã bỏ số liệu gõ tay của"); Quet(t1()); k.Dung("18V-8 không sửa gì: không báo", !Ly().Contains("Đã bỏ số liệu"));
    }

    static void DaVe(ThuKiem k)
    {
        // 18V-3: đề xuất đã vẽ thì không còn là "chưa vẽ"; dời 0,7 m rồi quét lại vẫn nhận ra theo handle, giữ số gõ
        Func<MatBangAm> t1 = () => Tang("T1", 0, P("Văn phòng", 0, 0, 6, 5, 0.5)); string bv = "dave" + (++so) + ".dwg"; Action<MatBangAm> quet = m => PhienAmThanh.DatQuet(bv, new List<MatBangAm> { m });
        quet(t1()); PhienAmThanh.NhanDeXuat(PhienAmThanh.DeXuat(HeAm.Coi)); NguonAm g = PhienAmThanh.Mb[0].Nguon[0]; PhienAmThanh.DaVe["7A"] = g; k.Dung("18V-3 vẽ rồi: thuyết minh hết nói 'chưa có trên bản vẽ'", !PhienAmThanh.Tinh().So.LuuYDau.Contains("chưa có trên bản vẽ") && !PhienAmThanh.Tinh().So.GhiChu.Exists(x => x.Contains("chưa có trên bản vẽ")));
        g.Cao = "2,8"; MatBangAm m2 = t1(); m2.Nguon.Add(Kh("BC_CHUONG", "7A", g.X + 0.7, g.Y)); quet(m2); k.Chu("18V-2 c thiết bị đề xuất đã vẽ, dời 0,7 m: giữ cao gõ riêng", m2.Nguon[0].Cao, "2,8"); k.Dung("18V-3 quét lại sau khi dời: không báo đã bỏ", !Ly().Contains("Đã bỏ"), Ly());
        quet(t1()); PhienAmThanh.NhanDeXuat(PhienAmThanh.DeXuat(HeAm.Coi)); PhienAmThanh.DaVe["7B"] = PhienAmThanh.Mb[0].Nguon[0]; quet(Tang("T2", 60, P("Văn phòng", 0, 0, 6, 5, 0.5))); k.Dung("18V-3 vẽ T1 rồi quét T2: không báo đã bỏ", !Ly().Contains("Đã bỏ"), Ly());
        // đề xuất, quét lại khi chưa vẽ: có báo; bấm Đề xuất lần nữa thì câu đó hết đúng
        PhienAmThanh.NhanDeXuat(PhienAmThanh.DeXuat(HeAm.Coi)); quet(t1()); k.Chua("18V-3 chưa vẽ mà quét lại: vẫn báo đã bỏ", Ly(), "Đã bỏ 1 thiết bị đề xuất chưa vẽ"); PhienAmThanh.NhanDeXuat(PhienAmThanh.DeXuat(HeAm.Coi)); k.Dung("18V-1 đề xuất lại: hết câu đã bỏ của lần quét", !Ly().Contains("Đã bỏ"));
    }

    static void HaiMatBang(ThuKiem k)
    {
        // 18V-6: mặt bằng báo cháy và mặt bằng loa của cùng tầng 2 trong một cửa sổ
        Func<string, List<MatBangAm>> hai = t => new List<MatBangAm> { Tang("T2", 0, P("Văn phòng", 0, 0, 6, 5, 0.5), Kh("BC_CHUONG", "A1", 3, 0.1)), Tang(t, 60, P("Văn phòng", 0, 0, 6, 5, 0.5), Kh("BC_LOA_HOP", "B1", 3, 0.1)) };
        Action<string> quet = delegate(string t) { PhienAmThanh.DatQuet("hai" + (++so) + ".dwg", hai(t)); PhienAmThanh.DamBaoLoai("BC_LOA_HOP").CongSuat = "6"; };
        quet("T2"); KqAmThanh q = Tinh(k, "18V-6"); k.Dung("18V-6 mỗi mặt bằng chỉ kiểm hệ vẽ trên nó", q.Phong.Count == 2 && q.Phong.TrueForAll(p => p.Muc == MucDat.Dat), string.Join("|", q.Phong.Select(p => p.He + " " + p.Mb + " " + p.LyDo).ToArray())); k.Chu("18V-6 kết luận nhắc quét riêng", q.So.KetLuan().ToString(), "CanhBao");
        k.Dung("18V-6 đề xuất không thêm hệ kia vào mặt bằng này", PhienAmThanh.DeXuat(HeAm.Coi).Them.Count + PhienAmThanh.DeXuat(HeAm.Loa).Them.Count == 0);
        quet("T3"); q = Tinh(k, "18V-6 hai tầng"); k.Dung("18V-6 hai tầng khác nhau: vẫn kiểm đủ hai hệ", q.Phong.Count == 4 && q.So.KetLuan() == MucDat.KhongDat, q.Phong.Count.ToString());
    }
}
