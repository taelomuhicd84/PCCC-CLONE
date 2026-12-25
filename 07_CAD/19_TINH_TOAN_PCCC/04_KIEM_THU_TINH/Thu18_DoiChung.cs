// Thu18_DoiChung.cs — chạy MỌI ca của bộ đối chứng độc lập (Python) ca/doi_chung_18.json qua lõi phép tính 18.
// Số chưa làm tròn so bằng đúng sai số ghi trong ca; số đã làm tròn 0,1 dBA của phiên phải bằng đúng số đối chứng làm tròn về phía bất lợi.
// Mọi khoá của "ra" phải được đem so: khoá nào không so tới thì báo LOI. Ca lõi không có hàm: in BO kèm lý do, và kiểm thuyết minh có nhắc.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.AmThanh;

public class Thu18_DoiChung
{
    static ThuKiem k; static Dictionary<string, object> vao, ra; static HashSet<string> daSo; static string ca; static double sai; static int so;

    public static void Chay(ThuKiem kiem)
    {
        k = kiem; int bo = 0;
        object[] ds = DocJson.Mang(DocJson.Doc(Path.Combine(TimDuLieu.ThuMucGoc(), "04_KIEM_THU_TINH", "ca", "doi_chung_18.json")));
        k.So("DC18 số ca trong file", ds.Length, 128, 0);
        foreach (object o in ds)
        {
            Dictionary<string, object> d = DocJson.Obj(o); string ma = DocJson.Chu(d["ma"]);
            vao = DocJson.Obj(d["vao"]); ra = DocJson.Obj(d["ra"]); sai = DocJson.So(d["sai_so"]); daSo = new HashSet<string>(); ca = "DC18 " + ma;
            if (ma == "H08" || ma == "K09")
            {
                // lõi không có hàm: nơi có người đeo thiết bị chống ồn (H08) và thời gian kêu trong 60 s (K09) không đọc được từ bản vẽ, không có ô nhập; thuyết minh phải nhắc người dùng
                bo++; Console.WriteLine("BO    " + ca + ": lõi không có hàm, chỉ nhắc trong thuyết minh");
                KqAmThanh q = Mot(ma == "H08" ? "BC_LOA_HOP" : "BC_CHUONG", 100, 80, false, 2.5, 3, false);
                k.Dung(ca + " thuyết minh có nhắc", q.So.GhiChu.Exists(g => g.Contains(ma == "H08" ? "thiết bị chống ồn" : "trung bình trong 60 s")));
                continue;
            }
            switch (ma[0])
            {
                case 'A': if (ra.ContainsKey("loi")) LoiA(ma); else MotNguon(); break;
                case 'B': DoiMoc(); break;
                case 'C': Loa(); break;
                case 'D': CongNguon(); break;
                case 'E': if (ma == "E07") BaCoi(); else if (ma == "E08" || ma == "E09") CoiHanhLang(); else Vach(); break;
                case 'F': MucTong(); break;
                case 'G': if (ma == "GX4") CoiVaLoa(); else if (ma.StartsWith("G3M")) BaMet(); else Nguong(); break;
                case 'H': if (ma == "H07") OnLonNhat(); else DenChop(); break;
                case 'I': CaoLap(); break;
                case 'K': if (ma == "K07" || ma == "K08") TamXa(); else Phong(); break;
            }
            string[] sot = ra.Keys.Where(x => !daSo.Contains(x)).ToArray();
            k.Dung(ca + " đã so mọi khoá", sot.Length == 0, "chưa so: " + string.Join(", ", sot));
        }
        k.So("DC18 số ca lõi không có hàm", bo, 2, 0);
        Quet(new MatBangAm());
    }

    // ----- đọc ca, so -----
    static double S(string khoa) { return DocJson.So(DocJson.Lay(vao, khoa)); }
    static bool B(string khoa) { return object.Equals(DocJson.Lay(vao, khoa), true); }
    static double[] Day(string khoa) { return DocJson.Mang(DocJson.Lay(vao, khoa)).Select(x => DocJson.So(x)).ToArray(); }
    static HeAm He() { return DocJson.Chu(vao["he"]) == "loa" ? HeAm.Loa : HeAm.Coi; }
    static bool Gan(double a, double b) { return Math.Abs(a - b) <= sai; }
    /// Số đối chứng null = không có tín hiệu ⇒ lõi phải ra −∞.
    static void R(string khoa, double thuc)
    {
        daSo.Add(khoa); double mong = DocJson.So(ra[khoa]);
        if (double.IsNaN(mong)) k.Dung(ca + " " + khoa + " không có tín hiệu", double.IsNegativeInfinity(thuc), ThuKiem.In(thuc)); else k.SoTuyetDoi(ca + " " + khoa, thuc, mong, sai);
    }
    static void Co(string khoa, bool thuc) { daSo.Add(khoa); k.Dung(ca + " " + khoa, object.Equals(ra[khoa], thuc), "lõi " + thuc); }
    static void Nem(Action f) { daSo.Add("loi"); k.Nem(ca + " hàm lõi chặn: " + ra["loi"], f); }
    static void PhienChan(KqAmThanh q, string chua) { daSo.Add("loi"); k.Dung(ca + " phiên chặn: " + ra["loi"], q.So == null && q.Phong.Count == 0 && q.Loi.Exists(l => l.Contains(chua)), string.Join(" | ", q.Loi.ToArray())); }
    static string Kiem(KqAmThanh q, string ten) { PhepKiem p = q.So.Kiem.Find(x => x.Ten == ten); return p == null ? "(không có)" : p.Muc.ToString(); }
    static bool DatKiem(KqAmThanh q, string ten) { string m = Kiem(q, ten); k.Dung(ca + " có phép kiểm \"" + ten + "\"", m == "Dat" || m == "KhongDat", m); return m == "Dat"; }

    // ----- dựng phiên -----
    static string V(double x) { return double.IsNaN(x) ? "" : x.ToString("R", CultureInfo.InvariantCulture).Replace('.', ','); }
    static void Ts(string ma, double x) { ThamSo t = PhienAmThanh.Tim(PhienAmThanh.Ts, ma); t.GiaTri = V(x); t.Nguon = NguonSo.Nhap; }
    static void Quet(MatBangAm m) { PhienAmThanh.DatQuet("doichung" + (++so) + ".dwg", new List<MatBangAm> { m }); }
    static void DatLoai(string ma, double db, double r, double cao, bool tran)
    {
        LoaiTbAm t = PhienAmThanh.DamBaoLoai(ma); t.Db = V(db); t.Cao = V(cao); t.Gan = tran ? "Trần" : "Tường";
        if (t.He == HeAm.Loa) { t.Nac = "1"; t.CongSuat = "1"; } else t.R = V(r);      // loa 1 W: mức ở 1 m = độ nhạy
    }
    /// Phòng một điểm đo, thiết bị ngay trên điểm đo đúng 1 m ⇒ mức tín hiệu tại điểm = số ở 1 m.
    static KqAmThanh Mot(string ma, double db, double on, bool ngu, double cao, double tran, bool ganTran)
    {
        PhongAm p = new PhongAm { Ten = "Phòng thử", Dt = 1, Ngu = ngu ? "Có" : "Không", OnNen = V(on) }; p.Diem.Add(new double[] { 0, 0 });
        Quet(new MatBangAm { Phong = new List<PhongAm> { p }, Nguon = new List<NguonAm> { new NguonAm { Ma = ma, Khoa = "1", Phong = 0 } } });
        DatLoai(ma, db, 1, cao, ganTran); Ts("AT_TRAN", tran); Ts("AT_HNGU", 1.5); if (double.IsNaN(on)) Ts("AT_ON_KHAC", double.NaN);
        return PhienAmThanh.Tinh();
    }
    static double Truong(HeAm he, double x, double y) { return PhienAmThanh.Truong(he, 0, 0)(x, y); }

    // ----- A: một nguồn -----
    static void MotNguon()
    {
        double r = S("r_m");
        if (vao.ContainsKey("ngang_m"))
        {
            r = TinhAmThanh.KhoangCach(S("ngang_m"), 0, S("h_lap_m") - S("h_do_m")); R("r_m", r);
            Mot("BC_CHUONG", S("Lref_dBA"), 40, false, S("h_lap_m"), 3, false); Ts("AT_HDO", S("h_do_m")); k.SoTuyetDoi(ca + " qua phiên", Truong(HeAm.Coi, S("ngang_m"), 0), DocJson.So(ra["L_dBA"]), sai);
        }
        R("L_dBA", TinhAmThanh.MucTai(S("Lref_dBA"), S("rref_m"), r, 0));
    }
    static void LoiA(string ma)
    {
        if (ma == "A13") { PhienChan(Mot("BC_CHUONG", double.NaN, 40, false, 2.5, 3, false), "thiếu mức âm"); return; }
        if (ma == "A15") { PhienChan(Mot("BC_CHUONG", S("Lref_dBA"), 40, false, double.NaN, 3, false), "cao lắp"); return; }
        double r = ma == "A14" ? TinhAmThanh.KhoangCach(S("ngang_m"), 0, S("h_lap_m") - S("h_do_m")) : S("r_m"); Nem(() => TinhAmThanh.MucTai(S("Lref_dBA"), S("rref_m"), r, 0));
        if (ma != "A14") return;
        // khác đề nghị của đối chứng: phiên không chặn cả bản vẽ vì một điểm đo trùng chỗ thiết bị, mà lấy r = 0,5 m (quy ước, ghi ở tri thức bước 2) ⇒ 95 + 6,0206
        Mot("BC_CHUONG", S("Lref_dBA"), 40, false, S("h_lap_m"), 3, false); k.SoTuyetDoi(ca + " phiên lấy r = 0,5 m", Truong(HeAm.Coi, 0, 0), 101.0206, 1e-4);
    }

    // ----- B, C, D, E, F -----
    static void DoiMoc()
    {
        if (!ra.ContainsKey("loi")) { R("L_1m_dBA", TinhAmThanh.MucTai(S("L_dBA"), S("rref_m"), 1, 0)); return; }
        Mot("BC_CHUONG", S("L_dBA"), 40, false, 2.5, 3, false); PhienAmThanh.DamBaoLoai("BC_CHUONG").R = V(S("rref_m")); PhienChan(PhienAmThanh.Tinh(), "khoảng cách đo");
    }
    static void Loa()
    {
        double s = S("L_1W_1m_dBA"), p = S("P_W");
        if (!ra.ContainsKey("loi")) { double l1 = TinhAmThanh.MucLoa(s, p); R("L_1m_dBA", l1); R("L_dBA", TinhAmThanh.MucTai(l1, 1, S("r_m"), 0)); return; }
        Mot("BC_LOA_HOP", s, 40, false, 2.5, 3, false); PhienAmThanh.DamBaoLoai("BC_LOA_HOP").CongSuat = V(p); PhienChan(PhienAmThanh.Tinh(), double.IsNaN(p) || double.IsNaN(s) ? "thiếu độ nhạy" : "công suất đang dùng");
        if (!double.IsNaN(s)) Nem(() => TinhAmThanh.MucLoa(s, p));
    }
    static void CongNguon() { double l = TinhAmThanh.Cong(Day("Li_dBA")); if (ra.ContainsKey("co_tin_hieu")) Co("co_tin_hieu", !double.IsNegativeInfinity(l)); R("L_dBA", l); }

    // vách thứ nhất đếm vào ô cửa, vách thứ hai vào ô tường: hai ΔL khác nhau cộng dồn qua đúng hàm của lõi
    static double DL(object ds) { double[] d = DocJson.Mang(ds).Select(x => DocJson.So(x)).ToArray(); return TinhAmThanh.DeltaL(d.Length > 1 ? 1 : 0, d.Length > 0 ? 1 : 0, 0, d.Length > 1 ? d[1] : double.NaN, d.Length > 0 ? d[0] : double.NaN, double.NaN); }
    static void Vach()
    {
        if (ra.ContainsKey("loi"))
        {
            Nem(() => TinhAmThanh.MucTai(S("Lref_dBA"), S("rref_m"), S("r_m"), DL(vao["dL_dB"])));
            Mot("BC_CHUONG", 90, 40, false, 2.5, 3, false); Ts("AT_DL_CUA", Day("dL_dB")[0]); PhienChan(PhienAmThanh.Tinh(), "Cửa đóng"); return;
        }
        double l = TinhAmThanh.MucTai(S("Lref_dBA"), S("rref_m"), S("r_m"), DL(vao["dL_dB"])); Co("co_tin_hieu", !double.IsNegativeInfinity(l)); R("L_dBA", l);
    }
    static void BaCoi()
    {
        double[] l = DocJson.Mang(vao["nguon"]).Select(o => DocJson.Obj(o)).Select(n => TinhAmThanh.MucTai(DocJson.So(n["Lref_dBA"]), S("rref_m"), DocJson.So(n["r_m"]), DL(n["dL_dB"]))).ToArray();
        R("L1_dBA", l[0]); k.Dung(ca + " còi sau vách chặn hẳn không góp", double.IsNegativeInfinity(l[1])); R("L3_dBA", l[2]); R("L_dBA", TinhAmThanh.Cong(l));
    }
    /// Phòng ngủ một điểm đo, còi ở hành lang (Phong = −1) cách r, giữa hai bên một cửa đóng.
    static void CoiHanhLang()
    {
        double dl = Day("dL_dB")[0]; PhongAm p = new PhongAm { Ten = "Phòng ngủ", Dt = 1, OnNen = V(S("L_on_dBA")) }; p.Diem.Add(new double[] { 0, 0 });
        Quet(new MatBangAm { Phong = new List<PhongAm> { p }, Nguon = new List<NguonAm> { new NguonAm { Ma = "BC_CHUONG", Khoa = "1", X = S("r_m") } }, Vach = ds => (i, x, y) => PhienAmThanh.DeltaL(0, 1, 0) });
        DatLoai("BC_CHUONG", S("Lref_dBA"), S("rref_m"), 2.5, false); Ts("AT_HDO", 2.5); Ts("AT_HNGU", 2.5); Ts("AT_DL_CUA", dl);
        KqAmThanh q = PhienAmThanh.Tinh(); double l = Truong(HeAm.Coi, 0, 0); k.Dung(ca + " là khu vực ngủ", q.Phong[0].Ngu);
        if (ra.ContainsKey("co_tin_hieu")) Co("co_tin_hieu", !double.IsNegativeInfinity(l)); else SoMuc(q, l, S("L_on_dBA"));
        Co("dat", q.Phong[0].Muc == MucDat.Dat);
    }
    static void MucTong()
    {
        double l = S("L_tin_hieu_dBA"), on = S("L_on_dBA");
        if (ra.ContainsKey("loi")) { PhienChan(Mot("BC_CHUONG", l, on, false, 2.5, 3, false), double.IsNaN(on) ? "Thiếu ồn nền (dBA) của loại phòng \"Phòng khác" : "ồn nền"); return; }
        R("L_tong_dBA", TinhAmThanh.Cong(l, on));
    }

    // ----- G: ngưỡng -----
    static void SoMuc(KqAmThanh q, double l, double on)
    {
        KqPhongAm p = q.Phong[0]; double vuot = l - on, tong = TinhAmThanh.Cong(l, on); string he = p.He == HeAm.Loa ? "Loa: " : "Còi, chuông: ";
        if (ra.ContainsKey("L_dBA")) R("L_dBA", l);
        R("vuot_on_dB", vuot); R("L_tong_dBA", tong);
        k.So(ca + " vượt ồn in ra = làm tròn xuống", p.Vuot, TinhAmThanh.Xuong(DocJson.So(ra["vuot_on_dB"])), 1e-9); k.So(ca + " mức tổng in ra = làm tròn xuống", p.MinTong, TinhAmThanh.Xuong(DocJson.So(ra["L_tong_dBA"])), 1e-9);
        if (ra.ContainsKey("dat_toi_thieu")) Co("dat_toi_thieu", DatKiem(q, p.He == HeAm.Loa ? "Loa: mức tổng trong phòng ngủ" : "Còi, chuông: mức âm ở mọi vị trí"));
        Co("dat_vuot_on", DatKiem(q, he + "vượt ồn nền")); Co("dat_toi_da", DatKiem(q, he + (p.He == HeAm.Loa ? "mức tổng lớn nhất" : "mức âm lớn nhất")));
    }
    static void Nguong()
    {
        HeAm he = He(); KqAmThanh q = Mot(he == HeAm.Loa ? "BC_LOA_HOP" : "BC_CHUONG", S("L_tin_hieu_dBA"), S("L_on_dBA"), B("ngu"), 2.5, 3, false);
        SoMuc(q, Truong(he, 0, 0), S("L_on_dBA")); Co("dat", q.Phong[0].Muc == MucDat.Dat);
    }
    static void CoiVaLoa()
    {
        Mot("BC_CHUONG", S("L_coi_dBA"), S("L_on_dBA"), B("ngu"), 2.5, 3, false); MatBangAm m = PhienAmThanh.Mb[0]; m.Nguon.Add(new NguonAm { Ma = "BC_LOA_HOP", Khoa = "2", Phong = 0 }); m.Phong[0].OnNen = V(S("L_on_dBA")); Quet(m);
        DatLoai("BC_CHUONG", S("L_coi_dBA"), 1, 2.5, false); DatLoai("BC_LOA_HOP", S("L_loa_dBA"), 1, 2.5, false); KqAmThanh q = PhienAmThanh.Tinh();
        Co("coi_dat", q.Phong.Find(p => p.He == HeAm.Coi).Muc == MucDat.Dat); Co("loa_dat", q.Phong.Find(p => p.He == HeAm.Loa).Muc == MucDat.Dat);
    }
    static void BaMet()
    {
        KqAmThanh q = Mot("BC_LOA_HOP", S("L_1m_dBA"), S("L_on_dBA"), false, 2.5, 3, false); KqLoaAm l = q.Loa[0];
        R("L_3m_dBA", l.L3); R("L_tong_3m_dBA", TinhAmThanh.Cong(l.L3, l.On)); k.So(ca + " mức tổng in ra = làm tròn xuống", l.Tong, TinhAmThanh.Xuong(DocJson.So(ra["L_tong_3m_dBA"])), 1e-9); Co("dat_3m", DatKiem(q, "Loa: mức tổng ở cách loa 3 m"));
    }

    // ----- H: đèn chớp, ồn lớn nhất -----
    static bool KhaThi(HeAm he, bool ngu, double on) { LuatAm l = TinhAmThanh.Luat(he, ngu); return TinhAmThanh.Can(l, on) <= TinhAmThanh.TranTinHieu(l, on) + 1e-9; }
    static void DenChop()
    {
        HeAm he = He(); double on = S("L_on_dBA"); KqAmThanh q = Mot(he == HeAm.Loa ? "BC_LOA_HOP" : "BC_CHUONG", 100, on, B("ngu"), 2.5, 3, false);
        Co("can_den_chop", Kiem(q, "Đèn chớp ở phòng ồn trên 95 dBA") != "(không có)"); Co("co_muc_thoa", KhaThi(he, B("ngu"), on));
        k.Dung(ca + " phiên nói đúng còn mức thoả hay không", q.Phong[0].LyDo.Contains("không mức âm nào vừa đủ") != KhaThi(he, B("ngu"), on), q.Phong[0].LyDo);
    }
    static double ChiaDoi(double a, double b, Func<double, bool> dat) { for (int i = 0; i < 200; i++) { double g = (a + b) / 2; if (dat(g)) a = g; else b = g; } return a; }
    static void OnLonNhat()
    {
        R("coi_thuong_dBA", ChiaDoi(0, 130, on => KhaThi(HeAm.Coi, false, on))); R("coi_ngu_dBA", ChiaDoi(0, 130, on => KhaThi(HeAm.Coi, true, on)));
        R("loa_dBA", ChiaDoi(0, 130, on => KhaThi(HeAm.Loa, false, on))); k.SoTuyetDoi(ca + " loa phòng ngủ", ChiaDoi(0, 130, on => KhaThi(HeAm.Loa, true, on)), DocJson.So(ra["loa_dBA"]), sai);
    }

    // ----- I: chỗ gắn loa -----
    static void CaoLap()
    {
        bool tuong = B("gan_tuong"); KqAmThanh q = Mot("BC_LOA_HOP", 100, 40, false, S("h_dinh_m"), S("h_tran_m"), !tuong);
        if (ra.ContainsKey("loi")) { PhienChan(q, double.IsNaN(S("h_tran_m")) ? "Thiếu: Cao trần chung" : S("h_dinh_m") > 0 ? "lớn hơn cao trần" : "cao lắp"); return; }
        KqLoaAm l = q.Loa[0]; Co("ap_dung", !double.IsNaN(l.CachTran));
        if (!tuong) { k.Chu(ca + " không có phép kiểm chỗ gắn", Kiem(q, "Loa gắn tường: cao đỉnh loa") + Kiem(q, "Loa gắn tường: cách trần"), "(không có)(không có)"); return; }
        R("cach_tran_m", l.CachTran); Co("dat_cao", DatKiem(q, "Loa gắn tường: cao đỉnh loa")); Co("dat_cach_tran", DatKiem(q, "Loa gắn tường: cách trần")); Co("dat", l.Muc == MucDat.Dat);
    }

    // ----- K: cả phòng -----
    static void Phong()
    {
        HeAm he = He(); double on = S("L_on_dBA"); string ma = he == HeAm.Loa ? "BC_LOA_HOP" : "BC_CHUONG"; bool ngu = B("ngu");
        double[][] ng = Diem(vao["nguon_x_y_L1m"]), d = Diem(vao["diem_x_y"]); k.Dung(ca + " các nguồn cùng mức", ng.All(n => n[2] == ng[0][2]));
        // nguồn khai Phong = −1 và không vách: lõi chỉ xét đúng các điểm của ca; khai Phong = 0 thì lõi xét thêm chỗ ngay dưới từng thiết bị
        KqAmThanh trong = null, q = null;
        foreach (int phong in new int[] { 0, -1 })
        {
            PhongAm p = new PhongAm { Ten = "Phòng thử", Dt = 1, Ngu = ngu ? "Có" : "Không", OnNen = V(on), Diem = d.ToList() }; int stt = 0;
            Quet(new MatBangAm { Phong = new List<PhongAm> { p }, Nguon = ng.Select(n => new NguonAm { Ma = ma, Khoa = "" + (++stt), X = n[0], Y = n[1], Phong = phong }).ToList(), Vach = ds => (i, x, y) => 0 });
            DatLoai(ma, ng[0][2], 1, S("h_lap_m"), false); Ts("AT_HDO", S("h_do_m")); Ts("AT_HNGU", S("h_do_m")); q = PhienAmThanh.Tinh(); if (phong == 0) trong = q;
        }
        double[] l = d.Select(x => Truong(he, x[0], x[1])).ToArray(), mong = DocJson.Mang(ra["L_dBA"]).Select(x => DocJson.So(x)).ToArray(); daSo.Add("L_dBA");
        for (int i = 0; i < mong.Length; i++) k.SoTuyetDoi(ca + " L_dBA[" + i + "]", l[i], mong[i], sai);
        KqPhongAm kq = q.Phong[0]; double min = DocJson.So(ra["nho_nhat_dBA"]), max = DocJson.So(ra["lon_nhat_dBA"]);
        R("nho_nhat_dBA", Truong(he, kq.XMin, kq.YMin)); R("lon_nhat_dBA", Truong(he, kq.XMax, kq.YMax));          // nhiều điểm bằng nhau thì lõi lấy điểm trên cùng bên trái, đối chứng lấy điểm đầu danh sách: so mức
        double[] a = DocJson.Mang(ra["diem_nho_nhat"]).Select(x => DocJson.So(x)).ToArray(), b = DocJson.Mang(ra["diem_lon_nhat"]).Select(x => DocJson.So(x)).ToArray(); daSo.Add("diem_nho_nhat"); daSo.Add("diem_lon_nhat");
        k.Dung(ca + " điểm nhỏ nhất, lớn nhất cùng mức với đối chứng", Gan(Truong(he, a[0], a[1]), min) && Gan(Truong(he, b[0], b[1]), max));
        k.So(ca + " nhỏ nhất in ra", kq.Min, TinhAmThanh.Xuong(min), 1e-9); k.So(ca + " lớn nhất in ra", kq.Max, TinhAmThanh.Len(he == HeAm.Loa ? TinhAmThanh.Cong(max, on) : max), 1e-9);
        LuatAm luat = TinhAmThanh.Luat(he, ngu); double can = TinhAmThanh.Can(luat, on), tran = TinhAmThanh.TranTinHieu(luat, on); bool[] tung = DocJson.Mang(ra["dat_tung_diem"]).Select(x => object.Equals(x, true)).ToArray(); daSo.Add("dat_tung_diem");
        k.Dung(ca + " đạt từng điểm", l.Select(x => x >= can - 1e-9 && x <= tran + 1e-9).SequenceEqual(tung)); Co("dat", kq.Muc == MucDat.Dat);
        k.Dung(ca + " tính cả chỗ dưới thiết bị: nhỏ nhất không đổi, lớn nhất không giảm", trong.Phong[0].Min == kq.Min && trong.Phong[0].Max >= kq.Max);
    }
    static double[][] Diem(object o) { return DocJson.Mang(o).Select(x => DocJson.Mang(x).Select(y => DocJson.So(y)).ToArray()).ToArray(); }

    /// Tầm xa: chỗ xa nhất mức còi còn đủ mức phải có, dò bằng chính hàm mức âm của lõi.
    static void TamXa()
    {
        double can = TinhAmThanh.Can(TinhAmThanh.Luat(HeAm.Coi, false), S("L_on_dBA")); Func<double, bool> du = r => TinhAmThanh.MucTai(S("Lref_dBA"), S("rref_m"), r, 0) >= can;
        R("r_max_m", ChiaDoi(0.1, 1000, du)); R("ngang_max_m", ChiaDoi(0, 1000, x => du(TinhAmThanh.KhoangCach(x, 0, S("h_lap_m") - S("h_do_m")))));
    }
}
