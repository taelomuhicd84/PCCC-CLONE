// Thu18_AmThanh.cs — phép tính 18 (mức âm còi, chuông, loa): công thức có đáp số tay, ngưỡng đúng chữ TCVN 7568-14 5.11.2.1 và QCVN 10 H.4, hai hệ không trộn,
// đề xuất thiết bị, quét lại giữ số gõ tay, Bảng G.1, JSON có nguyên văn, mọi mã AT_* có dòng trong bảng mục 3 của tri thức.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.AmThanh;

public partial class Thu18_AmThanh
{
    public static void Chay(ThuKiem k)
    {
        k.NguyenVan("AT-JSON", DocJson.Doc(TimDuLieu.FileDuLieu(PhienAmThanh.DU_LIEU)), 20);
        Moi(); k.CoMien("AT-O", PhienAmThanh.TaoMacDinh());
        CongThuc(k); ThuVien(k); PhongTay(k); NguongCoi(k); NguongLoa(k); HaiHe(k); QuaVach(k); PhongNgu(k); DenChop(k); BangG1(k);
        DeXuat(k); DeXuatThuTu(k); DeXuatNgauNhien(k); DeXuatNac(k); QuetLai(k); ONhap(k); InRa(k); SoatLai(k); Soat2(k); Soat3(k); TriThuc(k);
        Moi();
    }

    static int so;
    static void Moi() { PhienAmThanh.DatQuet("trong" + (++so) + ".dwg", new List<MatBangAm>()); }

    /// Phòng chữ nhật, điểm đo ở tâm ô.
    static PhongAm P(string ten, double x0, double y0, double rong, double cao, double buoc)
    {
        PhongAm p = new PhongAm { Ten = ten, Dt = rong * cao, X = x0 + rong / 2, Y = y0 + cao / 2 };
        for (double x = buoc / 2; x < rong; x += buoc) for (double y = buoc / 2; y < cao; y += buoc) p.Diem.Add(new double[] { x0 + x, y0 + y });
        for (double x = 0.5; x < rong; x += 1) { p.Tuong.Add(new double[] { x0 + x, y0 + 0.05 }); p.Tuong.Add(new double[] { x0 + x, y0 + cao - 0.05 }); }
        for (double y = 0.5; y < cao; y += 1) { p.Tuong.Add(new double[] { x0 + 0.05, y0 + y }); p.Tuong.Add(new double[] { x0 + rong - 0.05, y0 + y }); }
        return p;
    }
    static NguonAm N(string ma, double x, double y, int phong) { return new NguonAm { Ma = ma, X = x, Y = y, Phong = phong, Khoa = "H" + x + "_" + y + ma }; }
    static MatBangAm M(List<PhongAm> p, params NguonAm[] n) { return new MatBangAm { Phong = p, Nguon = n.ToList() }; }
    static void Quet(MatBangAm m) { PhienAmThanh.DatQuet("thu" + (++so) + ".dwg", new List<MatBangAm> { m }); }
    static void Ts(string ma, string v) { ThamSo t = PhienAmThanh.Tim(PhienAmThanh.Ts, ma); t.GiaTri = v; t.Nguon = NguonSo.Nhap; }
    static KqAmThanh Tinh(ThuKiem k, string ca) { KqAmThanh q = PhienAmThanh.Tinh(); k.Dung(ca + " tính được", q.Loi.Count == 0, string.Join(" | ", q.Loi.ToArray())); return q; }
    static string Kiem(KqAmThanh q, string ten) { PhepKiem p = q.So.Kiem.Find(x => x.Ten == ten); return p == null ? "(không có)" : p.Muc.ToString(); }

    static void CongThuc(ThuKiem k)
    {
        // 90 dBA ở 1 m, cách 4 m: 90 − 20·lg 4 = 90 − 12,0412 = 77,9588
        k.SoTuyetDoi("AT 90 dBA ở 1 m, cách 4 m = 77,9588", TinhAmThanh.MucTai(90, 1, 4, 0), 77.9588, 1e-4);
        // 85 dB ở 3 m, cách 6 m: 85 − 6,0206; qua cửa 20 dB: 58,9794
        k.SoTuyetDoi("AT số của hãng ở 3 m, qua cửa 20 dB = 58,9794", TinhAmThanh.MucTai(85, 3, 6, 20), 58.9794, 1e-4);
        k.Dung("AT vách chặn hẳn ⇒ −∞", double.IsNegativeInfinity(TinhAmThanh.MucTai(90, 1, 4, double.PositiveInfinity)));
        k.SoTuyetDoi("AT loa 90 dB, 6 W: 90 + 7,7815", TinhAmThanh.MucLoa(90, 6), 97.7815, 1e-4);
        k.SoTuyetDoi("AT hai nguồn bằng nhau +3,0103", TinhAmThanh.Cong(70, 70), 73.0103, 1e-4);
        k.SoTuyetDoi("AT 70 + 60 = 70,4139", TinhAmThanh.Cong(70, 60), 70.4139, 1e-4);
        k.Dung("AT không nguồn nào ⇒ −∞", double.IsNegativeInfinity(TinhAmThanh.Cong()));
        k.So("AT khoảng cách 3-4-12 = 13", TinhAmThanh.KhoangCach(3, 4, 12), 13, 1e-12);
        k.Nem("AT công suất 0 W bị chặn", delegate { TinhAmThanh.MucLoa(90, 0); });
        k.Nem("AT khoảng cách 0 bị chặn", delegate { TinhAmThanh.MucTai(90, 1, 0, 0); });
        k.Nem("AT suy giảm âm bị chặn", delegate { TinhAmThanh.MucTai(90, 1, 2, -3); });
        k.So("AT làm tròn xuống 64,99 ⇒ 64,9", TinhAmThanh.Xuong(64.99), 64.9, 1e-12);
        k.So("AT làm tròn xuống giữ 65 (sai số số thực)", TinhAmThanh.Xuong(65 - 1e-9), 65, 1e-12);
        k.So("AT làm tròn lên 105,01 ⇒ 105,1", TinhAmThanh.Len(105.01), 105.1, 1e-12);
        k.So("AT hai cửa 20 dB = 40", TinhAmThanh.DeltaL(0, 2, 0, double.NaN, 20, double.NaN), 40, 1e-12);
        k.Dung("AT có tường để trống ⇒ chặn hẳn", double.IsPositiveInfinity(TinhAmThanh.DeltaL(1, 1, 0, double.NaN, 20, double.NaN)));
        k.So("AT không vách ⇒ 0", TinhAmThanh.DeltaL(0, 0, 0, double.NaN, double.NaN, double.NaN), 0, 1e-12);
        // mức cần: còi phòng ồn 40 ⇒ 65; ồn 60 ⇒ 70; ngủ ồn 35 ⇒ 75; ngủ ồn 65 ⇒ 80. Loa phòng ồn 40 ⇒ 55 (75 xét ở 3 m); ngủ ồn 35 ⇒ tổng 70: 10·lg(10^7 − 10^3,5) = 69,9986
        k.So("AT cần: còi, ồn 40", TinhAmThanh.Can(TinhAmThanh.Luat(HeAm.Coi, false), 40), 65, 1e-12);
        k.So("AT cần: còi, ồn 60", TinhAmThanh.Can(TinhAmThanh.Luat(HeAm.Coi, false), 60), 70, 1e-12);
        k.So("AT cần: còi, ngủ, ồn 35", TinhAmThanh.Can(TinhAmThanh.Luat(HeAm.Coi, true), 35), 75, 1e-12);
        k.So("AT cần: còi, ngủ, ồn 65", TinhAmThanh.Can(TinhAmThanh.Luat(HeAm.Coi, true), 65), 80, 1e-12);
        k.So("AT cần: loa, ồn 40", TinhAmThanh.Can(TinhAmThanh.Luat(HeAm.Loa, false), 40), 55, 1e-12);
        k.SoTuyetDoi("AT cần: loa, ngủ, ồn 35", TinhAmThanh.Can(TinhAmThanh.Luat(HeAm.Loa, true), 35), 69.9986, 1e-4);
    }

    static void ThuVien(ThuKiem k)
    {
        List<MauAm> ds = PhienAmThanh.ThuVien(HeAm.Coi).Concat(PhienAmThanh.ThuVien(HeAm.Loa)).ToList();
        k.Dung("AT thư viện: mẫu nào cũng có số, khoảng cách, nguồn http", ds.Count >= 15 && ds.TrueForAll(m => m.Db > 40 && m.R > 0 && m.Nguon.StartsWith("http")), ds.Count.ToString());
        k.Dung("AT thư viện: loa nào cũng có nấc công suất", PhienAmThanh.ThuVien(HeAm.Loa).TrueForAll(m => m.Nac != null && m.Nac.Length > 0));
        foreach (string ma in PhienAmThanh.MaQuet()) { LoaiTbAm t = PhienAmThanh.DamBaoLoai(ma); k.Dung("AT mã " + ma + " có mẫu lấy sẵn", t != null && t.Db.Length > 0 && t.Mau.Length > 0); }
        k.Dung("AT mã lạ ⇒ null", PhienAmThanh.DamBaoLoai("SPR_DAU_UP") == null);
        string[][] ten = { new string[] { "PHÒNG NGỦ 2", "NGU" }, new string[] { "P. Ngủ master", "NGU" }, new string[] { "Văn phòng", "VP" }, new string[] { "Hành lang", "VP" }, new string[] { "Phòng hát VIP 3", "NHAC" }, new string[] { "Kho lưu trữ", "KHO" },
            new string[] { "Phòng lưu trú", "NGU" }, new string[] { "Phòng trực", "VP" }, new string[] { "Phòng máy tính", "KHAC" }, new string[] { "Phòng máy phát điện", "MAY" }, new string[] { "Khu để xe", "XE" }, new string[] { "Xưởng may", "SX" },
            new string[] { "Buồng bệnh", "BENH" }, new string[] { "Lớp học 1A", "HOC" }, new string[] { "", "KHAC" }, new string[] { "ABC", "KHAC" } };
        foreach (string[] t in ten) k.Chu("AT loại phòng \"" + t[0] + "\"", PhienAmThanh.LoaiTheoTen(t[0]).Ma, t[1]);
    }

    /// Văn phòng 10 × 8 m, ồn 55, một chuông 90 dB ở 1 m, cao 2,5 m, giữa phòng; đo cao 1,5 m.
    static void PhongTay(ThuKiem k)
    {
        Quet(M(new List<PhongAm> { P("Văn phòng", 0, 0, 10, 8, 0.5) }, N("BC_CHUONG", 5, 4, 0)));
        KqAmThanh q = Tinh(k, "AT-TAY"); KqPhongAm p = q.Phong[0];
        // điểm góc (0,25; 0,25): r² = 4,75² + 3,75² + 1² = 37,625; L = 90 − 10·lg 37,625 = 74,2452 ⇒ 74,2; vượt 55: 19,2; ngay dưới chuông r = 1 ⇒ 90
        k.So("AT-TAY nhỏ nhất 74,2", p.Min, 74.2, 1e-9); k.So("AT-TAY vượt ồn 19,2", p.Vuot, 19.2, 1e-9); k.So("AT-TAY lớn nhất 90", p.Max, 90, 1e-9);
        k.Chu("AT-TAY ĐẠT", p.Muc.ToString(), "Dat"); k.Dung("AT-TAY một chuông, chỉ kiểm hệ còi", p.SoTb == 1 && q.Phong.Count == 1);
        Func<double, double, double> f = PhienAmThanh.Truong(HeAm.Coi, 0, 0);
        k.SoTuyetDoi("AT-TAY trường tại góc = 74,2452", f(0.25, 0.25), 74.2452, 1e-4);
        // cách 0 m: tai không gần hơn 0,5 m ⇒ 90 + 6,0206
        Ts("AT_HDO", "2,5"); k.SoTuyetDoi("AT-TAY sát thiết bị tính ở 0,5 m", PhienAmThanh.Truong(HeAm.Coi, 0, 0)(5, 4), 96.0206, 1e-4);
    }

    // Phòng chỉ có một điểm đo, thiết bị ngay trên điểm đo đúng 1 m ⇒ mức âm tại điểm = số ở 1 m của thiết bị
    static KqAmThanh MotDiem(ThuKiem k, string ma, string db, string on, bool ngu)
    {
        PhongAm p = new PhongAm { Ten = "Phòng thử", Dt = 1 }; p.Diem.Add(new double[] { 0, 0 }); Quet(M(new List<PhongAm> { p }, N(ma, 0, 0, 0)));
        LoaiTbAm t = PhienAmThanh.DamBaoLoai(ma); t.Db = db; if (t.He == HeAm.Loa) { t.Nac = "1"; t.CongSuat = "1"; } else t.R = "1"; t.Cao = "2,5"; t.Gan = "Tường";
        p.OnNen = on; p.Ngu = ngu ? "Có" : "Không"; Ts("AT_HNGU", "1,5"); return Tinh(k, "AT " + ma + " " + db + " ồn " + on + (ngu ? " ngủ" : ""));
    }
    static void Nguong(ThuKiem k, string ma, string db, string on, bool ngu, string muc, string chua)
    {
        KqAmThanh q = MotDiem(k, ma, db, on, ngu); KqPhongAm p = q.Phong[0]; string ca = "AT " + ma + " " + db + ", ồn " + on + (ngu ? ", ngủ" : "") + " ⇒ " + muc;
        k.Chu(ca, p.Muc.ToString(), muc); if (chua.Length > 0) k.Chua(ca + ", lý do", p.LyDo, chua);
    }

    static void NguongCoi(ThuKiem k)
    {
        Nguong(k, "BC_CHUONG", "65", "55", false, "Dat", ""); Nguong(k, "BC_CHUONG", "64,99", "40", false, "KhongDat", "mức 64,9 < 65");
        Nguong(k, "BC_CHUONG", "66", "56,1", false, "KhongDat", "vượt ồn 9,9 < 10");
        // 64,9 dBA cộng ồn 54,9 ra mức tổng 65,3: vẫn KHÔNG ĐẠT vì 5.11.2.1 nói mức của tín hiệu
        Nguong(k, "BC_CHUONG", "64,9", "54,9", false, "KhongDat", "mức 64,9 < 65");
        Nguong(k, "BC_CHUONG", "105", "60", false, "Dat", ""); Nguong(k, "BC_CHUONG", "105,01", "60", false, "KhongDat", "lớn nhất 105,1 > 105");
        Nguong(k, "BC_CHUONG", "75", "60", true, "Dat", ""); Nguong(k, "BC_CHUONG", "74,99", "35", true, "KhongDat", "mức 74,9 < 75"); Nguong(k, "BC_CHUONG", "76", "61,1", true, "KhongDat", "vượt ồn 14,9 < 15");
    }

    static void NguongLoa(ThuKiem k)
    {
        // phòng thường: 60 dBA ở ồn 45 là đủ vượt 15, còn 75 dBA xét ở cách loa 3 m
        Nguong(k, "BC_LOA_HOP", "60", "45", false, "Dat", ""); Nguong(k, "BC_LOA_HOP", "59,99", "45", false, "KhongDat", "vượt ồn 14,9 < 15");
        // trần 120 là mức tổng: 119,95 cộng ồn 104 = 10·lg(10^11,995 + 10^10,4) = 120,058 ⇒ 120,1
        Nguong(k, "BC_LOA_HOP", "119,95", "104", false, "KhongDat", "lớn nhất 120,1 > 120"); Nguong(k, "BC_LOA_HOP", "119,95", "60", false, "Dat", "");
        // ngủ: 69,99 cộng ồn 50 = 70,033 ⇒ tổng 70 đạt; với ồn 20 tổng 69,99 ⇒ 69,9 không đạt
        Nguong(k, "BC_LOA_HOP", "69,99", "50", true, "Dat", ""); Nguong(k, "BC_LOA_HOP", "69,99", "20", true, "KhongDat", "mức tổng 69,9 < 70");
        // cách 3 m giảm 9,5424: 84,5424 ⇒ 75; 82 dB ở phòng ồn 72: loa còn 72,4576, tổng 10·lg(10^7,24576 + 10^7,2) = 75,245
        string t3 = "Loa: mức tổng ở cách loa 3 m";
        KqAmThanh q = MotDiem(k, "BC_LOA_HOP", "84,5425", "0", false); k.So("AT loa 3 m vừa đủ 75", q.Loa[0].Tong, 75, 1e-9); k.Chu("AT loa 3 m vừa đủ ⇒ ĐẠT", Kiem(q, t3), "Dat");
        q = MotDiem(k, "BC_LOA_HOP", "84,5", "0", false); k.Chu("AT loa 3 m thiếu ⇒ KHÔNG ĐẠT", Kiem(q, t3), "KhongDat");
        q = MotDiem(k, "BC_LOA_HOP", "82", "72", false); k.So("AT loa 3 m kể cả ồn nền", q.Loa[0].Tong, 75.2, 1e-9); k.Chu("AT loa 3 m kể cả ồn nền ⇒ ĐẠT", Kiem(q, t3), "Dat");
        foreach (string[] c in new string[][] { new string[] { "2,3", "2,45", "Dat", "Dat" }, new string[] { "2,29", "3", "KhongDat", "Dat" }, new string[] { "2,31", "2,45", "Dat", "KhongDat" } })
        {
            MotDiem(k, "BC_LOA_HOP", "90", "40", false); PhienAmThanh.DamBaoLoai("BC_LOA_HOP").Cao = c[0]; Ts("AT_TRAN", c[1]); q = Tinh(k, "AT loa tường cao " + c[0] + " trần " + c[1]);
            k.Chu("AT loa tường cao " + c[0] + ": cao đỉnh", Kiem(q, "Loa gắn tường: cao đỉnh loa"), c[2]); k.Chu("AT loa tường cao " + c[0] + " trần " + c[1] + ": cách trần", Kiem(q, "Loa gắn tường: cách trần"), c[3]);
        }
        Quet(M(new List<PhongAm> { P("Văn phòng", 0, 0, 6, 6, 0.5) }, N("BC_LOA_TRAN", 3, 3, 0))); q = Tinh(k, "AT loa trần");
        k.Chu("AT loa trần không xét cách trần", Kiem(q, "Loa gắn tường: cách trần"), "(không có)"); k.So("AT loa trần cao bằng trần", q.Loa[0].Cao, 3, 1e-12);
    }

    static void HaiHe(ThuKiem k)
    {
        Quet(M(new List<PhongAm> { P("Văn phòng", 0, 0, 10, 8, 0.5) }, N("BC_CHUONG", 5, 4, 0), N("BC_LOA_TRAN", 2, 2, 0)));
        KqAmThanh q = Tinh(k, "AT hai hệ");
        k.Dung("AT hai hệ: mỗi phòng hai dòng", q.Phong.Count == 2 && q.Phong[0].He == HeAm.Coi && q.Phong[1].He == HeAm.Loa);
        k.So("AT hai hệ: còi không cộng loa", q.Phong[0].Min, 74.2, 1e-9); k.Dung("AT hai hệ: đếm riêng", q.Phong[0].SoTb == 1 && q.Phong[1].SoTb == 1);
        Quet(M(new List<PhongAm> { P("Văn phòng", 0, 0, 10, 8, 0.5) }, N("BC_LOA_TRAN", 5, 4, 0))); q = Tinh(k, "AT chỉ có loa");
        k.Dung("AT chỉ có loa: không kiểm hệ còi", q.Phong.TrueForAll(p => p.He == HeAm.Loa));
        Quet(M(new List<PhongAm> { P("Văn phòng", 0, 0, 10, 8, 0.5) })); q = Tinh(k, "AT không thiết bị");
        k.Chu("AT không thiết bị ⇒ KHÔNG ĐẠT, có chỗ không nghe thấy", q.Phong[0].Muc + "|" + q.Phong[0].LyDo, "KhongDat|có chỗ không nghe thấy");
    }

    static void QuaVach(ThuKiem k)
    {
        Func<MatBangAm> hai = () => M(new List<PhongAm> { P("Văn phòng A", 0, 0, 4, 4, 0.5), P("Văn phòng B", 4, 0, 4, 4, 0.5) }, N("BC_COI_DEN", 2, 2, 0));
        Quet(hai()); KqAmThanh q = Tinh(k, "AT vách mặc định");
        k.Dung("AT mặc định phòng bên không nghe", q.Phong[0].Muc == MucDat.Dat && double.IsNegativeInfinity(q.Phong[1].Min));
        MatBangAm m = hai(); int goi = 0; m.Vach = ds => { goi++; return (i, x, y) => (ds[i].X < 4) == (x < 4) ? 0 : PhienAmThanh.DeltaL(0, 1, 0); };
        Quet(m); q = Tinh(k, "AT cửa để trống"); k.Dung("AT ô ΔL cửa để trống ⇒ chặn hẳn", double.IsNegativeInfinity(q.Phong[1].Min) && goi > 0);
        Ts("AT_DL_CUA", "20"); q = Tinh(k, "AT cửa 20 dB");
        // điểm xa nhất phòng B (7,75; 0,25): r² = 5,75² + 1,75² + 1 = 37,125 ⇒ 90 − 15,6967 − 20 = 54,3033
        k.So("AT qua cửa 20 dB: 54,3", q.Phong[1].Min, 54.3, 1e-9);
    }

    static void PhongNgu(ThuKiem k)
    {
        Quet(M(new List<PhongAm> { P("Phòng ngủ 1", 0, 0, 4, 4, 0.5) }, N("BC_CHUONG", 2, 2, 0))); KqAmThanh q = Tinh(k, "AT phòng ngủ");
        // đo cao 0,7: r² = 1,75² + 1,75² + 1,8² = 9,365 ⇒ 90 − 9,7151 = 80,2849; mức lớn nhất vẫn đo ở 1,5 m ⇒ 90
        k.Dung("AT phòng ngủ nhận theo tên", q.Phong[0].Ngu); k.So("AT phòng ngủ đo ở 0,7 m", q.Phong[0].Min, 80.2, 1e-9); k.So("AT phòng ngủ lớn nhất ở 1,5 m", q.Phong[0].Max, 90, 1e-9);
    }

    static void DenChop(ThuKiem k)
    {
        const string DEN = "Đèn chớp ở phòng ồn trên 95 dBA";
        KqAmThanh q = MotDiem(k, "BC_CHUONG", "105", "95", false); k.Chu("AT ồn đúng 95: chưa đòi đèn", Kiem(q, DEN), "(không có)"); k.Chu("AT ồn 95, 105 dBA ⇒ ĐẠT", q.Phong[0].Muc.ToString(), "Dat");
        q = MotDiem(k, "BC_CHUONG", "105", "96", false); k.Chu("AT ồn 96 không đèn ⇒ KHÔNG ĐẠT", Kiem(q, DEN), "KhongDat"); k.Chu("AT ồn 96: không mức nào đạt", q.Phong[0].Muc.ToString(), "KhongDat");
        q = MotDiem(k, "BC_COI_DEN", "105", "96", false); k.Chu("AT ồn 96 có còi đèn", Kiem(q, DEN), "Dat"); k.Chu("AT ồn 96 có đèn chớp ⇒ CẢNH BÁO, dựa vào đèn", q.Phong[0].Muc.ToString(), "CanhBao");
    }

    static void BangG1(ThuKiem k)
    {
        string[] ct = PhienAmThanh.CONG_TRINH;
        Action<string, int, string, ThuocG1> xet = delegate(string ca, int c, string so_, ThuocG1 mong)
        {
            Quet(M(new List<PhongAm> { P("Văn phòng", 0, 0, 4, 4, 1) }, N("BC_CHUONG", 2, 2, 0))); Ts("AT_CT_LOAI", ct[c]);
            foreach (string s in so_.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) Ts("AT_CT_" + s.Split('=')[0], s.Split('=')[1]);
            KqAmThanh q = Tinh(k, "AT-G1 " + ca); k.Chu("AT-G1 " + ca, q.G1.ToString(), mong.ToString());
            k.Chu("AT-G1 " + ca + ": mức", Kiem(q, "Trang bị hệ thống loa (Bảng G.1)"), mong == ThuocG1.Co ? "CanhBao" : mong == ThuocG1.Khong ? "Dat" : "ThongTin");
        };
        xet("chung cư 11 tầng", 1, "TANG=11", ThuocG1.Co); xet("chung cư 10 tầng, 1 hầm", 1, "TANG=10 HAM=1", ThuocG1.Khong); xet("chung cư 5 tầng, 2 hầm", 1, "TANG=5 HAM=2", ThuocG1.Co);
        xet("chung cư 10 tầng, thiếu số hầm", 1, "TANG=10", ThuocG1.ThieuSo); xet("karaoke 50 người", 2, "NGUOI=50", ThuocG1.Co); xet("karaoke 49 người", 2, "NGUOI=49 TANG=3 HAM=0", ThuocG1.Khong);
        xet("karaoke 11 tầng, 10 người: theo mục 1", 2, "NGUOI=10 TANG=11", ThuocG1.Co); xet("để xe 18 000 m²", 3, "XE=18000", ThuocG1.Co); xet("để xe 17 999 m²", 3, "XE=17999", ThuocG1.Khong);
        xet("chung cư có hầm xe 18 000 m²", 1, "TANG=5 HAM=1 XE=18000", ThuocG1.Co); xet("sản xuất 18 000 m², 300 người", 4, "DT=18000 NGUOI=300", ThuocG1.Co); xet("sản xuất 18 000 m², 299 người", 4, "DT=18000 NGUOI=299", ThuocG1.Khong);
        xet("sản xuất 5 000 m², thiếu số người", 4, "DT=5000", ThuocG1.Khong); xet("sản xuất 20 000 m², thiếu số người", 4, "DT=20000", ThuocG1.ThieuSo); xet("hầm 500 m", 5, "DAI=500", ThuocG1.Co); xet("nhà ga", 6, "", ThuocG1.Co); xet("chưa chọn", 0, "", ThuocG1.ThieuSo);
        Quet(M(new List<PhongAm> { P("Văn phòng", 0, 0, 4, 4, 1) }, N("BC_LOA_TRAN", 2, 2, 0))); Ts("AT_CT_LOAI", ct[6]); k.Chu("AT-G1 có loa ⇒ ĐẠT", Kiem(Tinh(k, "AT-G1 có loa"), "Trang bị hệ thống loa (Bảng G.1)"), "Dat");
        Quet(M(new List<PhongAm> { P("Phòng hát 1", 0, 0, 4, 4, 1) })); k.Chu("AT-G1 tự chọn theo phòng hát", PhienAmThanh.Tim(PhienAmThanh.Ts, "AT_CT_LOAI").GiaTri, ct[2]);
    }

    static void DeXuat(ThuKiem k)
    {
        // xưởng 30 × 20 ồn 80 ⇒ cần 90 dBA khắp nơi; chuông 101 dB: một cái với tới 10^(11/20) = 3,55 m (3D) ⇒ phải nhiều cái
        Quet(M(new List<PhongAm> { P("Kho hàng", 0, 0, 30, 20, 0.5) })); KqDeXuatAm d = PhienAmThanh.DeXuat(HeAm.Coi);
        k.Dung("AT-DX kho 30 × 20: có đề xuất, không lỗi", d.Loi.Count == 0 && d.Them.Count > 0 && d.KhongDat.Count == 0, string.Join("|", d.Loi.Concat(d.KhongDat).ToArray()));
        // còi 90 dB, cần 65: bán kính 10^(25/20) = 17,8 m; nửa đường chéo phòng 18 m gắn tường ⇒ một cái không đủ, hai cái đủ
        k.So("AT-DX kho 30 × 20: 2 chuông gắn tường", d.Them.Count, 2, 0); k.Dung("AT-DX chỗ đặt nằm trong danh sách chỗ gắn tường", d.Them.TrueForAll(g => PhienAmThanh.Mb[0].Phong[0].Tuong.Exists(t => t[0] == g.X && t[1] == g.Y)));
        k.Dung("AT-DX chưa nhận thì phiên không đổi", PhienAmThanh.Mb[0].Nguon.Count == 0);
        PhienAmThanh.NhanDeXuat(d); KqAmThanh q = Tinh(k, "AT-DX nhận"); k.Chu("AT-DX nhận xong ĐẠT", q.Phong[0].Muc.ToString(), "Dat"); k.Dung("AT-DX lưu ý đầu còn chưa vẽ", q.So.LuuYDau.Contains("2 thiết bị ĐỀ XUẤT chưa có trên bản vẽ"));
        KqDeXuatAm d2 = PhienAmThanh.DeXuat(HeAm.Coi); k.Dung("AT-DX tính lại thay đề xuất cũ, không cộng dồn", d2.Them.Count == 2 && PhienAmThanh.Mb[0].Nguon.Count == 2); PhienAmThanh.NhanDeXuat(d2); k.Dung("AT-DX nhận lần hai vẫn 2", PhienAmThanh.Mb[0].Nguon.Count == 2);
        // không cái nào thừa
        foreach (NguonAm g in PhienAmThanh.Mb[0].Nguon.ToList()) { PhienAmThanh.Mb[0].Nguon.Remove(g); k.Dung("AT-DX bỏ " + g.Nhan + " thì thiếu", PhienAmThanh.Tinh().Phong[0].Muc == MucDat.KhongDat); PhienAmThanh.Mb[0].Nguon.Add(g); }

        Quet(M(new List<PhongAm> { P("Xưởng cơ khí", 0, 0, 30, 20, 0.5) })); PhienAmThanh.DamBaoLoai("BC_CHUONG").Db = "101"; d = PhienAmThanh.DeXuat(HeAm.Coi);
        if (k.Dung("AT-DX xưởng ồn 80: đủ và gồm nhiều cái", d.KhongDat.Count == 0 && d.Them.Count > 4, string.Join("|", d.KhongDat.ToArray()))) { PhienAmThanh.NhanDeXuat(d); q = Tinh(k, "AT-DX xưởng"); k.Dung("AT-DX xưởng ĐẠT, không quá 105", q.Phong[0].Muc == MucDat.Dat && q.Phong[0].Max <= 105, q.Phong[0].LyDo); }
        // chuông 90 dB cao 2,5 m: ngay dưới chỉ 90 dBA mà cần 90 khắp 600 m² ⇒ dừng có giới hạn, nói rõ
        PhienAmThanh.DamBaoLoai("BC_CHUONG").Db = "85"; d = PhienAmThanh.DeXuat(HeAm.Coi); k.Dung("AT-DX không đạt được thì nói rõ, không đề xuất dở", d.Them.Count == 0 && d.KhongDat.Count == 1 && d.KhongDat[0].Contains("% điểm chưa đủ 90,0 dBA"), string.Join("|", d.KhongDat.ToArray()));
        PhienAmThanh.Mb[0].Phong[0].OnNen = "97"; d = PhienAmThanh.DeXuat(HeAm.Coi); k.Dung("AT-DX ồn 97: dùng đèn chớp", d.Them.Count == 0 && d.KhongDat[0].Contains("đèn chớp"));
        // trần: thiết bị 112 dB ở 1 m thì ngay dưới vượt 105
        Quet(M(new List<PhongAm> { P("Kho nhỏ", 0, 0, 4, 4, 0.5) })); PhienAmThanh.DamBaoLoai("BC_CHUONG").Db = "112"; d = PhienAmThanh.DeXuat(HeAm.Coi); k.Dung("AT-DX không vượt trần 105", d.Them.Count == 0 && d.KhongDat[0].Contains("vượt trần"), string.Join("|", d.KhongDat.ToArray()));
        Quet(M(new List<PhongAm> { P("Kho nhỏ", 0, 0, 4, 4, 0.5) }, N("BC_CHUONG", 2, 2, 0))); PhienAmThanh.DamBaoLoai("BC_CHUONG").Db = "112"; d = PhienAmThanh.DeXuat(HeAm.Coi); k.Dung("AT-DX có sẵn đã vượt trần", d.Them.Count == 0 && d.KhongDat[0].Contains("có sẵn đã vượt trần"));
        // hai cái 104 dB sát nhau thì cộng lại quá 105: phải chọn chỗ khác chứ không bỏ cuộc
        PhongAm nho = P("Phòng nhỏ", 0, 0, 2, 3, 0.5); nho.Tuong.Clear(); nho.OnNen = "88"; Quet(M(new List<PhongAm> { nho })); PhienAmThanh.DamBaoLoai("BC_CHUONG").Db = "104"; d = PhienAmThanh.DeXuat(HeAm.Coi); PhienAmThanh.NhanDeXuat(d);
        k.Dung("AT-DX tránh chỗ vượt trần: 2 cái, ĐẠT", d.Them.Count == 2 && Tinh(k, "AT-DX tránh chỗ vượt trần").Phong[0].Muc == MucDat.Dat, string.Join("|", d.KhongDat.ToArray()));
        // hội trường 30 × 20 ồn 65: 4 loa, mỗi loa một phần tư phòng (không chụm)
        Quet(M(new List<PhongAm> { P("Hội trường", 0, 0, 30, 20, 0.5) })); PhienAmThanh.Mb[0].Phong[0].OnNen = "65"; d = PhienAmThanh.DeXuat(HeAm.Loa);
        k.Dung("AT-DX hội trường: 4 loa, mỗi góc phần tư một loa", d.Them.Count == 4 && d.Them.Select(g => (g.X < 15) + "" + (g.Y < 10)).Distinct().Count() == 4, Ta(d));
        // hành lang 60 × 2 ồn 60: 3 chuông giãn đều (mỗi cái lo khoảng 10 m mỗi bên) ⇒ nhỏ nhất quanh 90 − 20·lg 10 = 70, giãn xong hơn 71,5
        Quet(M(new List<PhongAm> { P("Hành lang", 0, 0, 60, 2, 0.5) })); PhienAmThanh.Mb[0].Phong[0].OnNen = "60"; d = PhienAmThanh.DeXuat(HeAm.Coi); PhienAmThanh.NhanDeXuat(d); q = Tinh(k, "AT-DX hành lang");
        k.Dung("AT-DX hành lang: 3 chuông giãn đều", d.Them.Count == 3 && q.Phong[0].Min >= 71.5, Ta(d) + " " + q.Phong[0].Min);
        Quet(M(new List<PhongAm> { P("Văn phòng", 0, 0, 6, 6, 0.5) }, N("BC_CHUONG", 3, 3, 0))); d = PhienAmThanh.DeXuat(HeAm.Coi); k.Dung("AT-DX phòng đã đạt: không thêm gì", d.Them.Count == 0 && d.KhongDat.Count == 0 && d.TomTat.Count == 0);
    }

    static string Ta(KqDeXuatAm d) { return string.Join(" ", d.Them.Select(g => Math.Round(g.X, 3) + ";" + Math.Round(g.Y, 3) + ";" + g.CongSuat).OrderBy(s => s, StringComparer.Ordinal).ToArray()) + "#" + string.Join("|", d.KhongDat.OrderBy(s => s, StringComparer.Ordinal).ToArray()); }

    /// Xáo thứ tự phòng, điểm, chỗ đặt, thiết bị: đề xuất y nguyên. Có âm lọt qua cửa để các phòng ảnh hưởng nhau.
    static void DeXuatThuTu(ThuKiem k)
    {
        Random r = new Random(18); string goc = null, hong = "";
        for (int lan = 0; lan < 6; lan++)
        {
            List<PhongAm> ph = new List<PhongAm> { P("Hội trường", 0, 0, 24, 18, 1), P("Hành lang", 24, 0, 3, 40, 1), P("Phòng ngủ", 0, 18, 8, 6, 1), P("Phòng ngủ", 8, 18, 8, 6, 1), P("Phòng máy phát", 27, 0, 12, 10, 1) };
            List<double[]> tb = new List<double[]> { new double[] { 25, 39 }, new double[] { 1, 1 } };
            if (lan > 0) { ph = ph.OrderBy(x => r.Next()).ToList(); tb = tb.OrderBy(x => r.Next()).ToList(); foreach (PhongAm p in ph) { p.Diem = p.Diem.OrderBy(x => r.Next()).ToList(); p.Tuong = p.Tuong.OrderBy(x => r.Next()).ToList(); } }
            Func<double, double, int> o = (x, y) => ph.FindIndex(p => Math.Abs(x - p.X) <= (p.Ten == "Hành lang" ? 1.5 : p.Ten == "Hội trường" ? 12 : p.Ten == "Phòng ngủ" ? 4 : 6) && Math.Abs(y - p.Y) <= (p.Ten == "Hành lang" ? 20 : p.Ten == "Hội trường" ? 9 : p.Ten == "Phòng ngủ" ? 3 : 5));
            MatBangAm m = M(ph, tb.Select(t => N("BC_CHUONG", t[0], t[1], o(t[0], t[1]))).ToArray()); m.Vach = ds => (i, x, y) => ds[i].Phong == o(x, y) ? 0 : 20;
            Quet(m); KqDeXuatAm d = PhienAmThanh.DeXuat(HeAm.Coi); string t2 = Ta(d);
            if (goc == null) { goc = t2; k.Dung("AT-TT ca gốc có thêm thiết bị", d.Them.Count > 1, t2); } else if (t2 != goc) hong = t2;
        }
        k.Dung("AT-TT xáo 5 lần, đề xuất không đổi", hong == "", hong + " khác " + goc);
    }

    /// 60 mặt bằng ngẫu nhiên (hai phòng, âm lọt qua cửa, thiết bị có sẵn): phòng nào không bị báo thì nhận đề xuất xong phải ĐẠT, không cái nào thừa.
    static void DeXuatNgauNhien(ThuKiem k)
    {
        Random r = new Random(2512); int them = 0, bao = 0; List<string> hong = new List<string>();
        for (int lan = 0; lan < 60; lan++)
        {
            HeAm he = lan % 2 == 0 ? HeAm.Coi : HeAm.Loa; double w1 = 4 + r.Next(18), w2 = 3 + r.Next(10), cao = 4 + r.Next(14);
            List<NguonAm> n = new List<NguonAm>(); if (r.Next(2) == 0) n.Add(N(he == HeAm.Coi ? "BC_COI_DEN" : "BC_LOA_TRAN", 1 + r.Next((int)w1 - 1), 1 + r.Next((int)cao - 1), 0));
            MatBangAm m = M(new List<PhongAm> { P("Phòng A", 0, 0, w1, cao, 1), P("Phòng B", w1, 0, w2, cao, 1) }, n.ToArray()); m.Vach = ds => (i, x, y) => ds[i].Phong == (x < w1 ? 0 : 1) ? 0 : 25; Quet(m);
            m.Phong[0].OnNen = (40 + r.Next(54)).ToString(); m.Phong[1].OnNen = (40 + r.Next(50)).ToString(); if (r.Next(3) == 0) m.Phong[1].Ngu = "Có";
            foreach (string ma in new string[] { "BC_CHUONG", "BC_COI_DEN" }) PhienAmThanh.DamBaoLoai(ma).Db = (92 + r.Next(13)).ToString(); PhienAmThanh.DamBaoLoai("BC_LOA_TRAN").Db = (84 + r.Next(12)).ToString();
            KqDeXuatAm d = PhienAmThanh.DeXuat(he); PhienAmThanh.NhanDeXuat(d); KqAmThanh q = PhienAmThanh.Tinh(); them += d.Them.Count; bao += d.KhongDat.Count;
            foreach (KqPhongAm p in q.Phong.FindAll(x => x.He == he)) if ((p.Muc == MucDat.Dat) == d.KhongDat.Exists(t => t.StartsWith(p.Ten + ":"))) hong.Add("lần " + lan + " " + p.Ten + " " + p.Muc + " " + p.LyDo);
            if (d.KhongDat.Count > 0) continue;
            foreach (NguonAm g in d.Them) { m.Nguon.Remove(g); m.Vach = ds => (i, x, y) => ds[i].Phong == (x < w1 ? 0 : 1) ? 0 : double.PositiveInfinity; if (n.Count == 0 && PhienAmThanh.Tinh().Phong.FindAll(x => x.He == he).TrueForAll(x => x.Muc == MucDat.Dat)) hong.Add("lần " + lan + " thừa " + g.X + ";" + g.Y); m.Nguon.Add(g); }
        }
        k.Dung("AT-NN 60 mặt bằng: báo đúng phòng không đạt, không có cái thừa (thêm " + them + ", báo " + bao + ")", hong.Count == 0 && them > 60 && bao > 5, string.Join(" || ", hong.Take(6).ToArray()));
    }

    static void DeXuatNac(ThuKiem k)
    {
        // hội trường 12 × 12 ồn 55 ⇒ cần 70; loa trần 90 dB cao 3 m giữa phòng, góc r² = 5,75²·2 + 1,5² = 68,375 ⇒ −18,349; 1 W: 71,65 đạt. Nâng ồn lên 60 ⇒ cần 75: 3 W = 76,42 đạt
        Quet(M(new List<PhongAm> { P("Hội trường", 0, 0, 12, 12, 0.5) }, N("BC_LOA_TRAN", 6, 6, 0))); PhienAmThanh.Mb[0].Phong[0].OnNen = "60"; KqDeXuatAm d = PhienAmThanh.DeXuat(HeAm.Loa);
        k.Dung("AT-NAC nâng 1 W lên 3 W, không thêm loa", d.Them.Count == 0 && d.DoiNac.Count == 1 && d.DoiNac[0].Cu == 1 && d.DoiNac[0].Moi == 3, d.DoiNac.Count + " " + string.Join("|", d.TomTat.Concat(d.KhongDat).Concat(d.Loi).ToArray()));
        k.Dung("AT-NAC chưa nhận: loa còn nấc cũ", PhienAmThanh.Mb[0].Nguon[0].CongSuat == ""); PhienAmThanh.NhanDeXuat(d); k.Chu("AT-NAC nhận xong ĐẠT", Tinh(k, "AT-NAC").Phong[0].Muc.ToString(), "Dat");
        // ồn 66 ⇒ cần 81: 6 W = 79,43 không đủ ⇒ phải thêm loa
        PhienAmThanh.Mb[0].Phong[0].OnNen = "66"; d = PhienAmThanh.DeXuat(HeAm.Loa); k.Dung("AT-NAC hết nấc thì thêm loa có nấc", d.Them.Count > 0 && d.Them.TrueForAll(g => g.CongSuat.Length > 0) && d.KhongDat.Count == 0, string.Join("|", d.KhongDat.ToArray()));
        PhienAmThanh.NhanDeXuat(d); KqAmThanh q = Tinh(k, "AT-NAC thêm loa"); k.Dung("AT-NAC thêm loa xong ĐẠT cả hai kiểm", q.Phong[0].Muc == MucDat.Dat && q.Loa.TrueForAll(l => l.Muc == MucDat.Dat), q.Phong[0].LyDo);
        // loa có sẵn 82 dB, nấc 1 và 6 W, phòng yên tĩnh: 1 W ở 3 m chỉ 72,46 ⇒ nâng lên 6 W (80,24)
        Quet(M(new List<PhongAm> { P("Phòng khách", 0, 0, 4, 4, 0.5) }, N("BC_LOA_TRAN", 2, 2, 0))); LoaiTbAm t = PhienAmThanh.DamBaoLoai("BC_LOA_TRAN"); t.Db = "82"; t.Nac = "1; 6"; d = PhienAmThanh.DeXuat(HeAm.Loa);
        k.Dung("AT-NAC nâng nấc cho đủ 75 dBA ở 3 m", d.DoiNac.Count == 1 && d.DoiNac[0].Moi == 6 && d.Them.Count == 0);
        // loa tường cao 2,9 dưới trần 3 m: cách trần 0,1 ⇒ không đề xuất chỗ sai H.4
        Quet(M(new List<PhongAm> { P("Phòng khách", 0, 0, 4, 4, 0.5) })); Ts("AT_DX_LOA", "BC_LOA_HOP"); PhienAmThanh.DamBaoLoai("BC_LOA_HOP").Cao = "2,9"; d = PhienAmThanh.DeXuat(HeAm.Loa); k.Dung("AT-NAC loa tường sát trần: báo, không đề xuất", d.Them.Count == 0 && d.KhongDat.Count == 1 && d.KhongDat[0].Contains("cách trần"));
        PhienAmThanh.DamBaoLoai("BC_LOA_HOP").Cao = "2,5"; d = PhienAmThanh.DeXuat(HeAm.Loa); k.Dung("AT-NAC phòng nhỏ: một loa, nấc nhỏ nhất", d.Them.Count == 1 && d.Them[0].CongSuat == "0,8", Ta(d));
    }

    static void QuetLai(ThuKiem k)
    {
        Func<MatBangAm> quet = () => new MatBangAm { GocX = 100, GocY = 50, Phong = new List<PhongAm> { P("Văn phòng", 0, 0, 6, 6, 1), P("Văn phòng", 6, 0, 6, 6, 1), P("ABC", 12, 0, 6, 6, 1) }, Nguon = new List<NguonAm> { N("BC_CHUONG", 3, 3, 0), N("SPR_DAU_UP", 1, 1, 0), N("BC_CHUONG", 40, 3, -1) } };
        Moi(); string bv = "quetlai.dwg"; PhienAmThanh.DatQuet(bv, new List<MatBangAm> { quet() }); string ly = string.Join("\n", PhienAmThanh.LuuY.ToArray());
        k.Chua("AT-QL báo mẫu lấy sẵn", ly, "BC_CHUONG: lấy sẵn mẫu Horing Lih NQ618, 90 dB ở 1 m"); k.Chua("AT-QL báo mã lạ", ly, "SPR_DAU_UP"); k.Chua("AT-QL báo thiết bị ngoài phòng", ly, "1 thiết bị ngoài các phòng nhận được"); k.Chua("AT-QL báo phòng chưa rõ loại", Tinh(k, "AT-QL").So.LuuYDau, "lấy 55 dBA: ABC");
        k.Dung("AT-QL tên phòng không trùng", PhienAmThanh.Mb[0].Phong.Select(p => p.Nhan).Distinct().Count() == 3 && PhienAmThanh.Mb[0].Phong[1].Nhan == "Văn phòng (2)");
        PhienAmThanh.Mb[0].Phong[1].OnNen = "62"; PhienAmThanh.Mb[0].Nguon[0].Cao = "2,2"; PhienAmThanh.DamBaoLoai("BC_CHUONG").Db = "93"; Ts("AT_TRAN", "3,5");
        MatBangAm m = quet(); m.Phong.Reverse(); foreach (NguonAm g in m.Nguon) if (g.Phong >= 0) g.Phong = 2 - g.Phong; m.GocX = 90; foreach (PhongAm p in m.Phong) { p.X += 10; foreach (double[] t in p.Diem) t[0] += 10; } foreach (NguonAm g in m.Nguon) g.X += 10; // gốc cục bộ đổi
        PhienAmThanh.DatQuet(bv, new List<MatBangAm> { m });
        k.Dung("AT-QL giữ ồn nền phòng sửa tay, theo chỗ", m.Phong[1].OnNen == "62" && m.Phong[0].OnNen == "" && m.Phong[2].OnNen == "", string.Join("|", m.Phong.Select(p => p.OnNen).ToArray()));
        k.Chu("AT-QL giữ cao lắp của thiết bị", m.Nguon[0].Cao, "2,2"); k.Chu("AT-QL giữ bảng thiết bị", PhienAmThanh.DamBaoLoai("BC_CHUONG").Db, "93"); k.Chu("AT-QL giữ tham số", PhienAmThanh.Tim(PhienAmThanh.Ts, "AT_TRAN").GiaTri, "3,5");
        // quét vùng khác (không có phòng đã sửa) rồi quét lại cả tầng: vẫn nhớ
        MatBangAm it = quet(); it.Phong.RemoveAt(1); PhienAmThanh.DatQuet(bv, new List<MatBangAm> { it }); k.Chua("AT-QL báo phòng đã sửa ngoài vùng quét", string.Join("\n", PhienAmThanh.LuuY.ToArray()), "vẫn được nhớ");
        m = quet(); PhienAmThanh.DatQuet(bv, new List<MatBangAm> { m }); k.Chu("AT-QL quét lại cả tầng: nhớ ồn nền", m.Phong[1].OnNen, "62");
        m.Phong[1].OnNen = ""; m = quet(); PhienAmThanh.DatQuet(bv, new List<MatBangAm> { m }); k.Chu("AT-QL người dùng xoá số gõ tay thì không sống lại", m.Phong[1].OnNen, "");
        // đề xuất đã vẽ thì nhận lại nấc theo chỗ, chưa vẽ thì bỏ và báo
        Ts("AT_DX_LOA", "BC_LOA_TRAN"); KqDeXuatAm d = PhienAmThanh.DeXuat(HeAm.Loa); PhienAmThanh.NhanDeXuat(d); k.Dung("AT-QL có đề xuất loa cho 3 phòng", d.Them.Count >= 3, Ta(d)); NguonAm v = d.Them[0]; v.CongSuat = "3";
        m = quet(); m.Nguon.Add(new NguonAm { Ma = "BC_LOA_TRAN", Khoa = "MOI", X = v.X + 0.05, Y = v.Y, Phong = v.Phong }); PhienAmThanh.DatQuet(bv, new List<MatBangAm> { m });
        k.Dung("AT-QL loa đề xuất đã vẽ giữ nấc", m.Nguon.Find(g => g.Khoa == "MOI").CongSuat == "3" && !m.Nguon.Find(g => g.Khoa == "MOI").DeXuat); k.Chua("AT-QL đề xuất chưa vẽ bị bỏ, có báo", string.Join("\n", PhienAmThanh.LuuY.ToArray()), "Đã bỏ " + (d.Them.Count - 1) + " thiết bị đề xuất chưa vẽ");
        m = quet(); PhienAmThanh.DatQuet("khac.dwg", new List<MatBangAm> { m }); k.Dung("AT-QL bản vẽ khác: bỏ số cũ", m.Phong[1].OnNen == "" && PhienAmThanh.DamBaoLoai("BC_CHUONG").Db == "90" && PhienAmThanh.Tim(PhienAmThanh.Ts, "AT_TRAN").GiaTri == "3"); k.Chua("AT-QL bản vẽ khác: có báo", string.Join("\n", PhienAmThanh.LuuY.ToArray()), "Đã bỏ số liệu gõ tay của quetlai.dwg");
        m = quet(); m.Phong[2].LyDoBo = "giếng thang"; PhienAmThanh.DatQuet("khac.dwg", new List<MatBangAm> { m }); KqAmThanh q = Tinh(k, "AT-QL phòng bỏ"); k.Dung("AT-QL phòng xếp ngoài không kiểm, có kể tên", q.Phong.Count == 2 && q.So.GhiChu.Exists(g => g.Contains("ABC (giếng thang)")));
        m.Phong[2].Kiem = "Có"; k.Dung("AT-QL người dùng bật kiểm lại", Tinh(k, "AT-QL bật").Phong.Count == 3);
    }

    static void ONhap(ThuKiem k)
    {
        Action<string, string, Action> loi = delegate(string ca, string mong, Action sua) { Quet(M(new List<PhongAm> { P("Văn phòng", 0, 0, 6, 6, 1) }, N("BC_CHUONG", 3, 3, 0))); sua(); KqAmThanh q = PhienAmThanh.Tinh(); k.Dung("AT-LOI " + ca, q.So == null && q.Phong.Count == 0 && q.Loi.Exists(l => l.Contains(mong)), string.Join("|", q.Loi.ToArray())); };
        LoaiTbAm t = null; Action<Action<LoaiTbAm>> tb = null; tb = f => { t = PhienAmThanh.DamBaoLoai("BC_CHUONG"); f(t); };
        loi("mức âm trống", "thiếu mức âm", () => tb(x => x.Db = "")); loi("mức âm hai số", "không đọc được", () => tb(x => x.Db = "90 đến 102")); loi("mức âm 900", "ngoài miền", () => tb(x => x.Db = "900")); loi("khoảng cách 0", "ngoài miền", () => tb(x => x.R = "0")); loi("khoảng cách âm", "ngoài miền", () => tb(x => x.R = "-1"));
        loi("cao lắp trống", "cao lắp", () => tb(x => x.Cao = "")); loi("cao hơn trần", "lớn hơn cao trần", () => tb(x => x.Cao = "3,2")); loi("ồn nền phòng gõ sai", "Văn phòng, ồn nền", () => PhienAmThanh.Mb[0].Phong[0].OnNen = "to"); loi("ô ΔL cửa âm", "Cửa đóng", () => Ts("AT_DL_CUA", "-5"));
        Quet(M(new List<PhongAm> { P("Phòng hát 1", 0, 0, 6, 6, 1) }, N("BC_CHUONG", 3, 3, 0))); KqAmThanh q2 = PhienAmThanh.Tinh(); k.Dung("AT-LOI karaoke: bắt nhập ồn nền", q2.So == null && q2.Loi.Exists(l => l.Contains("AT_ON_NHAC")), string.Join("|", q2.Loi.ToArray())); k.Dung("AT-LOI đề xuất cũng chặn", PhienAmThanh.DeXuat(HeAm.Coi).Loi.Count > 0);
        Ts("AT_ON_NHAC", "60"); Tinh(k, "AT-LOI karaoke nhập ồn 60"); Moi(); k.Dung("AT-LOI chưa quét", PhienAmThanh.Tinh().Loi.Exists(l => l.Contains("Chưa có phòng")));
        PhongAm p = new PhongAm { Ten = "Hốc", Dt = 0.1 }; Quet(M(new List<PhongAm> { p })); q2 = Tinh(k, "AT phòng không có điểm đo"); k.Chu("AT phòng không có điểm đo ⇒ CẢNH BÁO, không coi là đạt", q2.Phong[0].Muc.ToString(), "CanhBao"); k.Dung("AT phòng không có điểm đo: có phép kiểm riêng", q2.So.Kiem.Exists(x => x.Ten == "Còi, chuông: phòng chưa có điểm đo"));
    }

    static void InRa(ThuKiem k)
    {
        Quet(M(new List<PhongAm> { P("Văn phòng", 0, 0, 10, 8, 0.5), P("Phòng ngủ", 10, 0, 4, 4, 0.5) }, N("BC_CHUONG", 5, 4, 0), N("BC_CHUONG", 12, 2, 1), N("BC_LOA_TRAN", 5, 4, 0), N("BC_LOA_TRAN", 12, 2, 1)));
        KqAmThanh q = Tinh(k, "AT-IN");
        k.Chu("AT-IN bốn bảng", string.Join("|", q.So.Bang.Select(b => b.Ten).ToArray()), "THIẾT BỊ|MỨC ÂM CÒI, CHUÔNG THEO PHÒNG|MỨC ÂM LOA THEO PHÒNG|KIỂM TỪNG LOA (gộp loa giống nhau)");
        k.Dung("AT-IN hàng nào cũng đủ ô", q.So.Bang.TrueForAll(b => b.Hang.TrueForAll(h => h.Length == b.Cot.Length)));
        k.Chu("AT-IN dòng phòng, hệ còi", string.Join("|", q.So.Bang[1].Hang.Find(h => h[0] == "Văn phòng")), "Văn phòng|Văn phòng, hành lang, phụ trợ|55|1|74,2|19,2|90,0|ĐẠT");
        // loa 90 dB, 1 W, cao 3 m: góc r² = 4,75² + 3,75² + 1,5² = 38,875 ⇒ 74,1033; tổng với ồn 55: 74,1564 ⇒ 74,1; ngay dưới r = 1,5: 86,4782, tổng 86,4813 ⇒ 86,5
        k.Chu("AT-IN dòng phòng, hệ loa", string.Join("|", q.So.Bang[2].Hang.Find(h => h[0] == "Văn phòng")), "Văn phòng|Văn phòng, hành lang, phụ trợ|55|1|74,1|19,1|74,1|86,5|ĐẠT");
        BuocTinh c = q.So.Buoc.Find(b => b.Ten == "Khoảng cách tới C1"); k.Dung("AT-IN bước khoảng cách: phòng bất lợi nhất là phòng ngủ", q.So.Buoc[0].Nhom.Contains("Phòng ngủ"), q.So.Buoc[0].Nhom);
        // phòng ngủ: r² = 1,75² + 1,75² + 1,8² = 9,365
        k.Chu("AT-IN thay số khoảng cách", q.So.Buoc[0].ThaySo + " = " + q.So.Buoc[0].KetQua, "√(1,75² + 1,75² + (2,5 − 0,7)²) = 3,060"); k.Chu("AT-IN thay số mức âm", q.So.Buoc[1].ThaySo + " = " + q.So.Buoc[1].KetQua, "90,00 − 20·lg(3,060 / 1) − 0 = 80,28");
        string html = ThuyetMinhHtml.Tao(q.So, null); foreach (string s in new string[] { "TCVN 7568-14:2025 5.11.2.1", "QCVN 10:2025/BCA H.4", "quy ước", "horinglih.com", "làm tròn xuống" }) k.Chua("AT-IN thuyết minh có " + s, html, s);
        k.Dung("AT-IN không in NaN, vô cực", !html.Contains("NaN") && !html.Contains("∞ dBA") && !html.Contains("Infinity"));
        string j = PhienAmThanh.KqJson(q); Dictionary<string, object> o = DocJson.Obj(DocJson.DocChuoi(j)); k.Dung("AT-IN JSON đọc lại được, 4 dòng phòng", DocJson.Mang(DocJson.Lay(o, "phong")).Length == 4);
        k.Chu("AT-IN kết luận", q.So.KetLuan().ToString(), "Dat");
    }

    /// Lỗi thấy khi đọc soát lõi (25/12): chữ in ra trái với số, căn cứ sai, tên trùng.
    static void SoatLai(ThuKiem k)
    {
        // ồn 55,54 cần 65,54; còi 65,5 chỉ vượt 9,96: in "10,0 < 10" là tự mâu thuẫn, phải in 9,9
        Nguong(k, "BC_CHUONG", "65,5", "55,54", false, "KhongDat", "vượt ồn 9,9 < 10");
        // cao đo 0,7 m của phòng ngủ là quy ước, không được ghi căn cứ là H.4; sát thiết bị hơn 0,5 m thì phải nói đã lấy 0,5
        Quet(M(new List<PhongAm> { P("Phòng ngủ", 0, 0, 4, 4, 0.5) }, N("BC_CHUONG", 2, 2, 0))); BuocTinh b = Tinh(k, "AT-SL căn cứ cao đo").So.Buoc[0];
        k.Chu("AT-SL căn cứ cao đo phòng ngủ", b.CanCu, "cao đo: quy ước"); k.Chua("AT-SL khoảng cách có nói mức 0,5 m", b.KyHieu, "không lấy r nhỏ hơn 0,5 m");
        // ồn 125 quá cả trần 120: câu báo phải có số của trần
        Quet(M(new List<PhongAm> { P("Kho nhỏ", 0, 0, 4, 4, 0.5) })); PhienAmThanh.Mb[0].Phong[0].OnNen = "125"; KqDeXuatAm d = PhienAmThanh.DeXuat(HeAm.Loa);
        k.Chu("AT-SL ồn quá trần của loa", string.Join("|", d.KhongDat.ToArray()), "Kho nhỏ: ồn nền 125 dBA thì tín hiệu cần 140,0 dBA mà trần 120 dBA kể cả ồn nền: không mức âm nào đạt, dùng đèn chớp");
        // một phòng trần thấp hơn cao lắp: phải nói phòng nào
        Quet(M(new List<PhongAm> { P("Kho A", 0, 0, 4, 4, 1), P("Gầm thang", 4, 0, 2, 2, 1) })); PhienAmThanh.Mb[0].Phong[1].CaoTran = "2,2"; d = PhienAmThanh.DeXuat(HeAm.Coi); k.Dung("AT-SL cao lắp hơn trần: nêu tên phòng", d.Loi.Count == 1 && d.Loi[0].Contains("Gầm thang"), string.Join("|", d.Loi.ToArray()));
        // phòng tên sẵn "Kho (2)" cạnh hai phòng "Kho": ba tên vẫn khác nhau
        Quet(M(new List<PhongAm> { P("Kho", 0, 0, 4, 4, 1), P("Kho", 4, 0, 4, 4, 1), P("Kho (2)", 8, 0, 4, 4, 1) })); k.Chu("AT-SL tên phòng không trùng", string.Join("|", PhienAmThanh.Mb[0].Phong.Select(p => p.Nhan).ToArray()), "Kho|Kho (2)|Kho (2) (2)");
        // điều kiện 5.11.3.1.1 mà phép tính không xét thì thuyết minh phải nói
        k.Dung("AT-SL nhắc chỗ khác phải có đèn chớp", Tinh(k, "AT-SL ghi chú").So.GhiChu.Exists(g => g.Contains("hành lang, lối ra thoát nạn") && g.Contains("người khiếm thính")));
    }

    static void TriThuc(ThuKiem k)
    {
        string md = TimDuLieu.DocChu(TimDuLieu.FileTriThuc(PhienAmThanh.TRI_THUC));
        if (!k.Dung("AT-TT có file tri thức", md != null)) return;
        string bang = MdHtml.LayMuc(md, 3); Moi();
        List<string> thieu = PhienAmThanh.TaoMacDinh().Select(t => t.Ma).Concat(PhienAmThanh.MA_LUOI).Where(m => !bang.Contains("| `" + m + "`")).ToList();
        k.Dung("AT-TT mọi mã có dòng trong bảng mục 3", thieu.Count == 0, string.Join(", ", thieu.ToArray()));
        foreach (string s in new string[] { "5.11.2.1", "H.4", "Bảng G.1", "quy ước", "CHƯA CÓ NGUYÊN VĂN" }) k.Chua("AT-TT tri thức có " + s, md, s);
        foreach (Dictionary<string, object> h in DocJson.Obj(DocJson.Lay(DocJson.Obj(DocJson.Doc(TimDuLieu.FileDuLieu(PhienAmThanh.DU_LIEU))), "hang_so")).Values.Select(x => DocJson.Obj(x)).GroupBy(x => DocJson.Chu(x["nguon"])).Select(g => g.First()))
            k.Dung("AT-TT mục 9 trích nguyên văn " + DocJson.Chu(h["nguon"]), MdHtml.LayMuc(md, 9).Contains(DocJson.Chu(h["nguyen_van"]).TrimStart('-', ' ')));
    }
}
