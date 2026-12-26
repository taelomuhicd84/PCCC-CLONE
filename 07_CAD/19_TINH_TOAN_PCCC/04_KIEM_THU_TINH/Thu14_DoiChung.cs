// Thu14_DoiChung.cs — phép tính 14 so với bộ đối chứng độc lập ca/doi_chung_14.json (Python, người khác viết từ nguyên văn QCVN 06 phụ lục D).
// Số vào, đáp số, sai số đều đọc từ JSON, không gõ lại ở đây. Mỗi ca chạy qua một hệ thật của lõi khi lõi có ô tương ứng; chỗ lõi không có thì in dòng GHI kèm lý do.
using System;
using System.Collections.Generic;
using System.IO;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.TangAp;

public class Thu14_DoiChung
{
    // Lõi không có phép tính của ca này (một phần hay cả ca). Bộ thử bắt danh sách này khớp đúng các ca đã in dòng GHI.
    static readonly string[] KHONG_CO = { "AP-05", "BU-06", "LUC-03", "MAU-I4b", "N2-B4", "NHIET-05" };

    static ThuKiem K; static string Ma; static Dictionary<string, object> Ca;
    static readonly List<string> Ghi = new List<string>(), NheHon = new List<string>();

    public static void Chay(ThuKiem k)
    {
        K = k; Ghi.Clear(); NheHon.Clear(); PhienTangAp.He.Clear(); PhienTangAp.LuuY.Clear(); PhienTangAp.BanVe = "";
        object[] ds = DocJson.Mang(DocJson.Doc(Path.Combine(TimDuLieu.ThuMucGoc(), "04_KIEM_THU_TINH", "ca", "doi_chung_14.json")));
        if (!k.Dung("DC đọc được 72 ca", ds != null && ds.Length == 72)) return;
        List<string> hong = new List<string>();
        foreach (object o in ds)
        {
            Ca = DocJson.Obj(o); Ma = DocJson.Chu(DocJson.Lay(Ca, "ma"));
            int truoc = k.SoLoi;
            if (!Mot()) k.Loi("DC " + Ma, "ca chưa có phép thử");
            if (k.SoLoi > truoc) hong.Add(Ma);
        }
        Ghi.Sort(string.CompareOrdinal);
        k.Chu("DC các ca lõi không có phép tính", string.Join(" ", Ghi.ToArray()), string.Join(" ", KHONG_CO));
        k.Chu("DC các ca lõi kết luận nhẹ hơn, có lý do", string.Join(" ", NheHon.ToArray()), "N2-A2 LUC-04 NHIET-04");
        List<string> khac = new List<string>(Ghi); khac.AddRange(NheHon); khac.AddRange(hong);
        int tron = 0; foreach (object o in ds) if (!khac.Contains(DocJson.Chu(DocJson.Lay(DocJson.Obj(o), "ma")))) tron++;
        Console.WriteLine("DOI CHUNG: " + ds.Length + " ca, khớp trọn " + tron + "; lõi không có phép tính " + Ghi.Count + "; đúng số, kết luận nhẹ hơn " + NheHon.Count + "; lệch: " + (hong.Count == 0 ? "không" : string.Join(", ", hong.ToArray())));
    }

    // ----- đọc ca -----
    static object O(string vaoRa, string ten)
    {
        object x = DocJson.Lay(DocJson.Obj(DocJson.Lay(Ca, vaoRa)), ten);
        Dictionary<string, object> d = DocJson.Obj(x);
        return d == null ? x : DocJson.Lay(d, "gia_tri");
    }
    static double Vao(string ten) { return DocJson.So(O("vao", ten)); }
    static double Ra(string ten) { return DocJson.So(O("ra", ten)); }
    static double[] DsSo(string vaoRa, string ten) { return Array.ConvertAll<object, double>(DocJson.Mang(O(vaoRa, ten)), DocJson.So); }

    // ----- so -----
    static void So(string ten, double thuc) { SoVoi(ten, thuc, Ra(ten)); }
    static void SoVoi(string ten, double thuc, double mong)
    {
        Dictionary<string, object> s = DocJson.Obj(DocJson.Lay(Ca, "sai_so"));
        object tuyet = DocJson.Lay(s, "tuyet_doi");
        double tol = tuyet != null ? DocJson.So(tuyet) : DocJson.So(DocJson.Lay(s, "tuong_doi")) * Math.Abs(mong);
        K.SoTuyetDoi("DC " + Ma + " " + ten, thuc, mong, tol);
    }
    static void KetLuan(KqTa q, string tenKiem) { K.Chu("DC " + Ma + " kết luận", Muc(q, tenKiem), DocJson.Chu(O("ra", "ket_luan"))); }
    /// Đối chứng ghi KHÔNG ĐẠT, lõi chỉ CẢNH BÁO: lý do in ở tên ca.
    static void CanhBao(KqTa q, string tenKiem, string lyDo)
    {
        NheHon.Add(Ma); Console.WriteLine("GHI   DC " + Ma + " lõi CẢNH BÁO, đối chứng KHÔNG ĐẠT: " + lyDo);
        K.Dung("DC " + Ma + " kết luận CẢNH BÁO: " + lyDo, DocJson.Chu(O("ra", "ket_luan")) == "KHÔNG ĐẠT" && Muc(q, tenKiem) == "CẢNH BÁO", Muc(q, tenKiem));
    }
    static string Muc(KqTa q, string ten)
    {
        PhepKiem p = q.So.Kiem.Find(delegate(PhepKiem x) { return x.Ten == ten; });
        return p == null ? "(không có)" : SoTinh.ChuMuc(p.Muc);
    }
    /// Ca hỏng: có lỗi nêu đúng ô, không ra số nào.
    static void Chan(HeTa h, string tenO)
    {
        KqTa q = PhienTangAp.TinhHe(h);
        K.Dung("DC " + Ma + " chặn, nêu ô \"" + tenO + "\"", q.Loi.Exists(delegate(string s) { return s.Contains(tenO); }) && double.IsNaN(q.QA) && double.IsNaN(q.QB) && double.IsNaN(q.QChon) && double.IsNaN(q.QQuat) && double.IsNaN(q.La) && double.IsNaN(q.AVan), string.Join("; ", q.Loi.ToArray()));
    }
    static void KhongCo(string lyDo) { Ghi.Add(Ma); Console.WriteLine("GHI   DC " + Ma + " lõi không có: " + lyDo); }

    // ----- dựng hệ -----
    static string N(double x) { return SoVn.VietGon(x, 12); }
    static HeTa He(LoaiHe loai, params string[] o)
    {
        HeTa h = PhienTangAp.TaoHe(loai, "DC", "");
        Dat(h, o);
        return h;
    }
    static void Dat(HeTa h, params string[] o) { for (int i = 0; i + 1 < o.Length; i += 2) PhienTangAp.Dat(h, o[i], o[i + 1], NguonSo.Nhap); }
    /// Thêm cửa rộng x cao có khe đúng ae: đổi ngược ô khe của cửa chuẩn theo chu vi.
    static CuaTa Cua(HeTa h, string loai, string tang, double rong, double cao, string mo, double ae, int sl)
    {
        CuaTa c = new CuaTa(); c.Ten = "Cửa " + (h.Cua.Count + 1); c.Loai = loai; c.Tang = tang; c.Rong = N(rong); c.Cao = N(cao); c.Mo = mo; c.Sl = sl.ToString();
        h.Cua.Add(c);
        if (loai == CuaTa.THANG_MAY) Dat(h, "TA_KHE_TM", N(ae));
        else Dat(h, mo == "Vào" ? "TA_KHE_VAO" : "TA_KHE_RA", N(ae * CongThucTa.CHU_VI_DON / (2 * (rong + cao))));
        return c;
    }
    static CuaTa CuaS(HeTa h, string loai, string tang, double s, string mo, double ae, int sl) { return Cua(h, loai, tang, s / 2, 2, mo, ae, sl); }
    static KqTa Tinh(HeTa h)
    {
        KqTa q = PhienTangAp.TinhHe(h);
        K.Dung("DC " + Ma + " hệ không lỗi", q.Loi.Count == 0, string.Join("; ", q.Loi.ToArray()));
        return q;
    }
    static BuocTinh Buoc(KqTa q, string dau) { return q.So.Buoc.Find(delegate(BuocTinh b) { return b.Ten.StartsWith(dau, StringComparison.Ordinal); }); }
    static double SoBuoc(KqTa q, string dau) { return SoVn.DocSoNhap(Buoc(q, dau).KetQua); }
    static double Hang(string khoa) { return HangSo.So(PhienTangAp.DU_LIEU, khoa); }
    static HeTa Thang(params string[] o) { HeTa h = He(LoaiHe.BuongThang, o); Cua(h, CuaTa.VAO, "1-10", 0.9, 2.2, "Vào", 0.01, 1); Cua(h, CuaTa.NGOAI, "1", 1.2, 2.2, "Ra", 0.02, 1); return h; }

    static bool Mot()
    {
        double c = CongThucTa.C; HeTa h; KqTa q; CuaTa u; double[] a; double x;
        switch (Ma)
        {
            // --- rò khe ---
            case "RO-01": So("Q", CongThucTa.Khe(c, Vao("Ae"), Vao("dP"))); return true;
            case "RO-02":
                a = DsSo("vao", "A"); h = He(LoaiHe.KhoangDem, "TA_DP", N(Vao("dP")));
                CuaS(h, CuaTa.VAO, "", 1.6, "Vào", a[0], 1); CuaS(h, CuaTa.VAO, "", 1.6, "Ra", a[1], 1); CuaS(h, CuaTa.THANG_MAY, "", 2, "", a[2], 1);
                q = Tinh(h); So("Ae", q.Dem[0].Ae); So("Q", q.Dem[0].QDong); return true;
            case "RO-03":
                a = DsSo("vao", "A"); x = CongThucTa.NoiTiep(a[0], a[1]); So("Ae", x); So("Q", CongThucTa.Khe(c, x, Vao("dP")));
                h = He(LoaiHe.BuongThang); CuaS(h, CuaTa.VAO, "1", 1.6, "Vào", a[0], 1).KheSau = N(a[1]);
                K.So("DC RO-03 bảng cửa ghi Ae nối tiếp làm tròn 4 số lẻ", Tinh(h).Cua[0].Ae, Math.Round(Ra("Ae"), 4), 1e-12); return true;
            case "RO-04":
                a = DsSo("vao", "A_song_song"); x = CongThucTa.NoiTiep(a[0] + a[1], Vao("A_noi_tiep")); So("Ae", x); So("Q", CongThucTa.Khe(c, x, Vao("dP"))); return true;
            case "RO-05": h = He(LoaiHe.BuongThang); CuaS(h, CuaTa.VAO, "1", 1.6, "Vào", DsSo("vao", "A")[0], 1); So("Ae", Tinh(h).Cua[0].Ae); return true;
            case "RO-06": a = DsSo("vao", "A"); h = He(LoaiHe.BuongThang); CuaS(h, CuaTa.VAO, "1", 1.6, "Vào", a[0], 1).KheSau = N(a[1]); Chan(h, "khe nối tiếp"); return true;
            case "RO-07": h = Thang(); Dat(h, "TA_KHE_VAO", N(Vao("Ae"))); Chan(h, "Một cánh, mở vào vùng tăng áp"); return true;
            case "RO-08": Chan(Thang("TA_DP", N(Vao("dP"))), "Áp dư khi cửa đóng"); return true;
            case "RO-09": Chan(Thang("TA_DP", ""), "Áp dư khi cửa đóng"); return true;

            // --- bảng tính mẫu ---
            case "MAU-I4": case "MAU-I4b":
                h = He(LoaiHe.BuongThang, "TA_V", N(Vao("v")), "TA_DP", N(Vao("dP")));
                u = Cua(h, CuaTa.VAO, "1-" + N(Vao("n1") + Vao("n2")), Vao("rong"), Vao("cao"), "Vào", 0.01, 1); u.SlMo = N(Vao("n1")); Dat(h, "TA_KHE_VAO", N(Vao("Ae0")));
                q = Tinh(h); So("Q_mo", SoBuoc(q, "Cách A — khí qua cửa mở"));
                if (Ma == "MAU-I4") { So("Ae", q.Cua[0].Ae); So("Q_dong", SoBuoc(q, "Cách A — khí rò")); So("Q", q.QA); return true; }
                KhongCo("lõi theo MAU-I4, làm tròn Ae 3 số lẻ trước khi nhân, đúng ô của bảng mẫu; ở đây chỉ so công thức chưa làm tròn");
                x = Vao("Ae0") * CongThucTa.ChuVi(Vao("rong"), Vao("cao"), 1) / CongThucTa.CHU_VI_DON; So("Ae", x);
                So("Q_dong", CongThucTa.Khe(c, Vao("n2") * Hang("he_so_dong") * x, Vao("dP")));
                K.So("DC MAU-I4b làm tròn ra đúng Ae lõi dùng", CongThucTa.Tron3(x), q.Cua[0].Ae, 1e-12);
                K.Chua("DC MAU-I4b thuyết minh ghi rõ có làm tròn", Buoc(q, "Khe hở một cửa").KyHieu, "làm tròn 3 số lẻ"); return true;
            case "MAU-I1":
                h = He(LoaiHe.GiengThang, "TA_V", N(Vao("v")), "TA_DP", N(Vao("dP"))); CuaS(h, CuaTa.THANG_MAY, "1-" + N(Vao("n_mo") + Vao("n_dong")), Vao("S"), "", Vao("Ae"), 1);
                q = Tinh(h); So("Q_mo", SoBuoc(q, "Cách A — khí qua cửa mở")); So("Q_dong", SoBuoc(q, "Cách A — khí rò")); So("Q", q.QA); return true;
            case "MAU-I2": case "MAU-I3": case "MAU-I2x":
                double[] n = DsSo("vao", "n"); a = DsSo("vao", "S"); h = He(LoaiHe.KhoangDem, "TA_DP", N(Vao("dP")));
                CuaS(h, CuaTa.VAO, "", 1.6, "Vào", a[0], (int)n[0]); CuaS(h, CuaTa.VAO, "", 1.6, "Ra", a[1], (int)n[1]); if (n.Length > 2) CuaS(h, CuaTa.THANG_MAY, "", 2, "", a[2], (int)n[2]);
                So("Q", Tinh(h).QA); return true;

            // --- buồng thang, giếng thang, khoang đệm ---
            case "N2-B1": case "N2-B2": case "N2-B3": case "N2-B4":
                double[] dong1 = DsSo("vao", "khe_dong_TH1"), dong2 = DsSo("vao", "khe_dong_TH2"), mo = DsSo("vao", Ma == "N2-B4" ? "A_noi_tiep_tang_chay" : "A_mo_tang_chay");
                int soMo = Ma == "N2-B4" ? 1 : mo.Length;
                h = He(LoaiHe.BuongThang, "TA_TCHAY", "1", "TA_CACH", ThamSoTa.CACH[1]);
                CuaS(h, CuaTa.VAO, "1", mo[0], "Vào", dong2[0], soMo); CuaS(h, CuaTa.VAO, "2-" + (dong2.Length - soMo + 1), mo[0], "Vào", dong2[0], 1);
                CuaS(h, CuaTa.NGOAI, "1", DsSo("vao", "A_mo_ra_ngoai")[0], "Ra", dong1[dong1.Length - 1], 1);
                q = Tinh(h); So("Q", q.QB); SoVoi("Q dùng", q.QChon, Ra("Q"));
                K.Chu("DC " + Ma + " Q2", Buoc(q, "Cách B — trường hợp 2").KetQua, SoVn.VietGon(Ra("Q2"), 3));
                if (Ma == "N2-B4")
                {
                    KhongCo("hai cửa mở nối tiếp trên đường vào thang; lõi lấy một lỗ cửa thang (Q1 lớn hơn, an toàn), Q cuối không đổi vì trường hợp 2 quyết định");
                    x = CongThucTa.NoiTiep(mo[0], mo[1]); So("A_mo", x); double tong = 0; foreach (double d in dong1) tong += d; So("Q1", CongThucTa.Khe(c, x + tong, Vao("dP")));
                }
                else K.Chu("DC " + Ma + " Q1", Buoc(q, "Cách B — trường hợp 1").KetQua, SoVn.VietGon(Ra("Q1"), 3));
                if (O("ra", "quyet_dinh") != null) K.Chu("DC " + Ma + " trường hợp quyết định", SoBuoc(q, "Cách B — trường hợp 1") > SoBuoc(q, "Cách B — trường hợp 2") ? "TH1" : "TH2", DocJson.Chu(O("ra", "quyet_dinh")));
                return true;
            case "N2-A1": case "N2-A3":
                h = He(LoaiHe.BuongThang, "TA_V", N(Vao("v")), "TA_DP", N(Vao("dP"))); CuaS(h, CuaTa.VAO, "1-" + N(Vao("n1") + Vao("n2")), Vao("S"), "Vào", Vao("Ae"), 1).SlMo = N(Vao("n1"));
                q = Tinh(h); So("Q", q.QA); if (Ma == "N2-A3") return true;
                K.Chu("DC N2-A1 Q_mo", Buoc(q, "Cách A — khí qua cửa mở").KetQua, SoVn.VietGon(Ra("Q_mo"), 3)); K.Chu("DC N2-A1 Q_dong", Buoc(q, "Cách A — khí rò").KetQua, SoVn.VietGon(Ra("Q_dong"), 3)); return true;
            case "N2-A2":
                So("dP", CongThucTa.ApDu(Vao("v") * 1.98, 1.98)); So("v_o_20Pa", CongThucTa.Khe(c, 1, Hang("dp_min")));
                CanhBao(Tinh(Thang("TA_CACH", ThamSoTa.CACH[0])), "Áp dư khi cửa mở", "chỉ khi chọn tay cách A của hồ sơ mẫu, QCVN không cho công thức; mặc định là cách B, giữ đủ 20 Pa"); return true;
            case "N2-H1": h = Thang(); h.Cua[0].Rong = N(DsSo("vao", "A_mo_tang_chay")[0]); Chan(h, "Cửa 1: rộng"); return true;
            case "N2-H2": h = Thang(); h.Cua[0].SlMo = N(Vao("n1")); Chan(h, "Cửa 1: số cửa mở"); return true;
            case "TM-B1":
                h = He(LoaiHe.GiengThang, "TA_CACH", ThamSoTa.CACH[1]); CuaS(h, CuaTa.THANG_MAY, "1-" + N(1 + Vao("n_dong")), Vao("A_mo"), "", Vao("Ae"), 1);
                So("Q", Tinh(h).QB); So("Q_mo", CongThucTa.Khe(c, Vao("A_mo"), Vao("dP"))); So("Q_dong", CongThucTa.Khe(c, Vao("n_dong") * Vao("Ae"), Vao("dP"))); return true;
            case "KD-B1":
                h = He(LoaiHe.KhoangDem); CuaS(h, CuaTa.VAO, "", Vao("S"), "Vào", 0.01, 1).SlMo = "1"; CuaS(h, CuaTa.VAO, "", 1.6, "Ra", Vao("Ae_dong"), 1);
                q = Tinh(h); So("Q", q.Q13); SoVoi("Q dùng", q.QChon, Ra("Q")); So("Q_mo", Hang("v_dem") * q.Dem[0].SMo); So("Q_ro", CongThucTa.Khe(c, q.Dem[0].AeConLai, Vao("dP"))); return true;
            case "KD-B2":
                a = DsSo("vao", "A");
                for (int i = 0; i < 2; i++)
                {
                    h = He(LoaiHe.KhoangDem, "TA_DP", N(DsSo("vao", "dP")[i])); CuaS(h, CuaTa.VAO, "", 1.6, "Vào", a[0], 1); CuaS(h, CuaTa.VAO, "", 1.6, "Ra", a[1], 1);
                    SoVoi("Q ở " + N(DsSo("vao", "dP")[i]) + " Pa", Tinh(h).Dem[0].QDong, DsSo("ra", "Q")[i]);
                }
                return true;
            case "V13-01": case "V13-02": case "V13-03": case "V13-04":
                h = He(LoaiHe.KhoangDem, "TA_RO", "0", "TA_Q", N(Vao("Q") * 3600)); CuaS(h, CuaTa.VAO, "", Vao("S"), "Vào", 0.01, 1);
                if (Vao("Q_ro") > 0) CuaS(h, CuaTa.THANG_MAY, "", 2, "", Vao("Q_ro") / CongThucTa.Khe(c, 1, Hang("dp_min")), 1);
                q = Tinh(h); So("v", q.VMo); KetLuan(q, "Vận tốc qua cửa mở"); return true;
            case "V13-05": h = He(LoaiHe.KhoangDem); CuaS(h, CuaTa.VAO, "", 2, "Vào", 0.01, 1).Rong = ""; Chan(h, "Cửa 1: thiếu rộng"); return true;
            case "CUA2-01": case "CUA2-02": case "CUA2-03":
                h = He(LoaiHe.BuongThang, "TA_RONGTN", N(Vao("A_can") / Vao("cao"))); u = Cua(h, CuaTa.VAO, "1", Vao("rong_lon") + Vao("rong_nho"), Vao("cao"), "Ra", 0.02, 1); u.Canh = "2"; u.RongCanh = N(Vao("rong_lon"));
                So("S", Tinh(h).Cua[0].SMo); return true;

            // --- áp dư ---
            case "AP-01": case "AP-02": case "AP-03": case "AP-04": KetLuan(Tinh(Thang("TA_DP", N(Vao("dP")), "TA_CACH", ThamSoTa.CACH[0])), "Áp dư tính toán khi cửa đóng"); return true;
            case "AP-05":
                KhongCo("áp âm của hành lang đang hút khói; lõi chỉ nêu yêu cầu D.12 d cho kỹ sư kiểm");
                foreach (HeTa y in new HeTa[] { Thang(), He(LoaiHe.KhoangDem) })
                {
                    if (y.Loai == LoaiHe.KhoangDem) CuaS(y, CuaTa.VAO, "", 2, "Vào", 0.01, 1);
                    K.Chu("DC AP-05 " + y.Loai + " nêu D.12 d, không tự kết luận", Muc(Tinh(y), "Áp dư trên cửa thoát nạn khi hút khói chạy đồng thời"), "Thông tin");
                }
                return true;

            // --- quạt, van xả, lực mở cửa ---
            case "QUAT-01": case "QUAT-02":
                q = Tinh(He(LoaiHe.BuKhi, "TA_TK", "20", "TA_LH", N(Vao("Q") * 3600), "TA_RO", N(Vao("r")))); So("Q_quat", q.QTinh * 3600);
                K.So("DC " + Ma + " quạt làm tròn lên 1 m³/h", q.QQuat, Math.Ceiling(Ra("Q_quat")), 1e-12); return true;
            case "QUAT-03": Chan(Thang("TA_RO", N(Vao("r"))), "Rò qua thành ống"); return true;
            case "VAN-01": case "VAN-02": case "VAN-03":
                So("A_van", CongThucTa.VanXa(Vao("Q_vao"), Vao("Ae_dong"), Vao("dP"))); So("Q_thua", Math.Max(0, Vao("Q_vao") - CongThucTa.Khe(c, Vao("Ae_dong"), Vao("dP"))));
                h = He(LoaiHe.BuongThang, "TA_RO", "0", "TA_Q", N(Vao("Q_vao") * 3600)); CuaS(h, CuaTa.THANG_MAY, "1", 2, "", Vao("Ae_dong"), 1);
                K.So("DC " + Ma + " van của hệ, làm tròn lên 0,001 m²", Tinh(h).AVan, Math.Ceiling(Ra("A_van") * 1000) / 1000, 1e-9); return true;
            case "VAN-04": h = Thang(); Dat(h, "TA_KHE_VAO", ""); Chan(h, "Một cánh, mở vào vùng tăng áp"); return true;
            case "LUC-01": case "LUC-02": case "LUC-03": case "LUC-04":
                x = CongThucTa.LucMo(Vao("Fdc"), Vao("dP"), Vao("W"), Vao("H"), Vao("d")); So("F", x);
                SoVoi("lực ở dP_max", CongThucTa.LucMo(Vao("Fdc"), Ra("dP_max"), Vao("W"), Vao("H"), Vao("d")), Hang("luc_max"));
                if (Ma == "LUC-02" || Ma == "LUC-03")
                {
                    if (Ma == "LUC-03") KhongCo("áp dư khác 50 Pa ở phép kiểm lực; lõi luôn xét 50 Pa của D.12 a");
                    K.Chu("DC " + Ma + " kết luận (tay nắm 0,5 m ngoài miền ô, so bằng hàm)", CongThucTa.LenTren(x, 1) <= Hang("luc_max") + 1e-9 ? "ĐẠT" : "KHÔNG ĐẠT", DocJson.Chu(O("ra", "ket_luan"))); return true;
                }
                h = He(LoaiHe.KhoangDem, "TA_FDC", N(Vao("Fdc")), "TA_DTAY", N(Vao("d"))); Cua(h, CuaTa.VAO, "", Vao("W"), Vao("H"), "Vào", 0.01, 1); q = Tinh(h);
                if (Ma == "LUC-01") KetLuan(q, "Lực mở cửa"); else CanhBao(q, "Lực mở cửa", "100 N là của EN 12101-6, chỉ tham khảo; D.1.6 chỉ nêu định tính"); return true;
            case "LUC-05": h = He(LoaiHe.KhoangDem, "TA_DTAY", N(Vao("d"))); Cua(h, CuaTa.VAO, "", Vao("W"), Vao("H"), "Vào", 0.01, 1); Chan(h, "Tay nắm"); return true;

            // --- nhiệt độ: đối chứng đặt mốc ở chân thang, lõi ở giữa trục ⇒ đổi mốc ---
            case "NHIET-01": case "NHIET-02": case "NHIET-03": case "NHIET-04":
                a = DsSo("vao", "h"); double cao = a[a.Length - 1], buoc = a.Length > 2 ? a[1] : 20, dro = (CongThucTa.Ro(Vao("t_ngoai")) - CongThucTa.Ro(Vao("t_trong"))) * CongThucTa.G;
                int tang = (int)Math.Round(cao / buoc) + 1; double[] p = DsSo("ra", "p");
                h = He(LoaiHe.BuongThang, "TA_HT", N(buoc), "TA_TNGOAI", N(Vao("t_ngoai")), "TA_TTRONG", N(Vao("t_trong")), "TA_DP", N(Vao("p0") + dro * cao / 2), "TA_CACH", ThamSoTa.CACH[0]); CuaS(h, CuaTa.VAO, "1-" + tang, 2, "Vào", 0.01, 1);
                q = Tinh(h); SoVoi("áp nhỏ nhất", q.PMin, Math.Min(p[0], p[p.Length - 1])); SoVoi("áp lớn nhất", q.PMax, Math.Max(p[0], p[p.Length - 1]));
                BangKq b = q.So.Bang.Find(delegate(BangKq y) { return y.Ten.StartsWith("ÁP DƯ TỪNG TẦNG"); });
                for (int i = 0; i < a.Length; i++) K.Chu("DC " + Ma + " bảng, cao " + N(a[i]) + " m", b.Hang[tang - 1 - (int)Math.Round(a[i] / buoc)][2], SoVn.VietGon(p[i], 1));
                if (Ma == "NHIET-04") CanhBao(q, "Áp dư các tầng khi xét nhiệt độ", "D.11 so áp với gian phòng lân cận, nhiệt độ ngoài trời chỉ là ước tính"); else KetLuan(q, "Áp dư các tầng khi xét nhiệt độ");
                return true;
            case "NHIET-05":
                KhongCo("chiều cao thang lớn nhất; so ngược: trục cao đúng H, áp giữa trục 35 Pa phải ra đúng 20 và 50 Pa");
                h = He(LoaiHe.BuongThang, "TA_HT", N(Ra("H") / 10), "TA_TNGOAI", N(Vao("t_ngoai")), "TA_TTRONG", N(Vao("t_trong")), "TA_DP", "35", "TA_CACH", ThamSoTa.CACH[0]); CuaS(h, CuaTa.VAO, "1-11", 2, "Vào", 0.01, 1);
                q = Tinh(h); SoVoi("chân", q.PMin, 20); SoVoi("đỉnh", q.PMax, 50); K.Chu("DC NHIET-05 vừa đạt", Muc(q, "Áp dư các tầng khi xét nhiệt độ"), "ĐẠT"); return true;
            case "NHIET-06":
                foreach (string t in new string[] { "", "10" })
                {
                    q = Tinh(Thang("TA_DP", N(Vao("p0")), "TA_TNGOAI", t));
                    K.Dung("DC NHIET-06 nhiệt độ ngoài \"" + t + "\": không xét, có ghi", double.IsNaN(q.PMin) && q.So.GhiChu.Exists(delegate(string g) { return g.StartsWith("Không xét chênh áp theo tầng do nhiệt độ"); }));
                }
                return true;

            // --- bù khí ---
            case "BU-01": case "BU-02":
                h = He(LoaiHe.BuKhi, "TA_LH", N(Vao("G_khoi") / CongThucTa.Ro(300)), "TA_TK", "300", "TA_TKK", N(Vao("t")), "TA_TILE", N(Vao("r")));
                q = Tinh(h); SoVoi("G_khoi", q.Gk, Vao("G_khoi")); So("ro", CongThucTa.Ro(Vao("t"))); So("La", q.La); So("Ga", q.La * CongThucTa.Ro(Vao("t"))); So("A_min", q.La / 3600 / Hang("v_bu"));
                K.So("DC " + Ma + " lỗ làm tròn lên 0,001 m²", q.ALo, Math.Ceiling(Ra("A_min") * 1000) / 1000, 1e-9); return true;
            case "BU-03": case "BU-04": case "BU-05":
                q = Tinh(He(LoaiHe.BuKhi, "TA_TK", "20", "TA_LH", N(Vao("La")), "TA_BUKIEU", ThamSoTa.BU[1], "TA_ALO", N(Vao("A")), "TA_NGUOI", (bool)O("vao", "nguoi_thoat_qua") ? "Có" : "Không"));
                So("v", q.La / 3600 / Vao("A"));
                if (Ma != "BU-05") { KetLuan(q, "Vận tốc qua lỗ bù"); return true; }
                K.Chu("DC BU-05 không áp dụng 6 m/s: nêu thông tin, không ghi ĐẠT", DocJson.Chu(O("ra", "ket_luan")) + " / " + Muc(q, "Vận tốc qua lỗ bù"), "KHÔNG ÁP DỤNG / Thông tin"); return true;
            case "BU-06":
                KhongCo("diện tích phần lỗ dưới lớp khói từ rộng và cao; người dùng gõ thẳng diện tích thông khí, lõi nhắc chỉ kể phần đó");
                q = Tinh(He(LoaiHe.BuKhi, "TA_LH", "20.000", "TA_BUKIEU", ThamSoTa.BU[1], "TA_ALO", N(Ra("A")), "TA_YK", N(Vao("z_khoi")), "TA_YLO", N(Vao("mep_tren"))));
                K.Chu("DC BU-06 lỗ tự nhiên ló lên lớp khói: CẢNH BÁO, không cấm", Muc(q, "Mép trên lỗ, miệng bù nằm dưới lớp khói"), "CẢNH BÁO");
                q = Tinh(He(LoaiHe.BuKhi, "TA_LH", "20.000", "TA_YK", N(Vao("z_khoi")), "TA_YLO", N(Vao("mep_tren"))));
                K.Chu("DC BU-06 miệng thổi của quạt cao hơn đáy lớp khói", Muc(q, "Mép trên lỗ, miệng bù nằm dưới lớp khói"), "KHÔNG ĐẠT"); return true;
            case "BU-07": Chan(He(LoaiHe.BuKhi, "TA_LH", N(Vao("G_khoi"))), "Lưu lượng khói hút"); Chan(He(LoaiHe.BuKhi), "Lưu lượng khói hút"); return true;
            case "BU-08": Chan(He(LoaiHe.BuKhi, "TA_LH", "20.000", "TA_TKK", N(Vao("t"))), "Nhiệt độ không khí ngoài"); Chan(He(LoaiHe.BuKhi, "TA_LH", "20.000", "TA_TK", N(Vao("t"))), "Nhiệt độ khói"); return true;
            case "CACH-01": case "CACH-02":
                K.So("DC " + Ma + " ngưỡng", Hang("cach_dung"), Vao("nguong"), 1e-12);
                KetLuan(Tinh(He(LoaiHe.BuKhi, "TA_LH", "20.000", "TA_YLO", "0,9", "TA_YHUT", N(0.9 + Vao("khoang_cach")))), "Miệng bù cách miệng hút khói theo phương đứng"); return true;
            case "CACH-03": case "CACH-04":
                K.So("DC " + Ma + " ngưỡng", Hang("cach_xa"), Vao("nguong"), 1e-12); KetLuan(Tinh(Thang("TA_KCLAY", N(Vao("khoang_cach")))), "Cửa lấy gió cách cửa xả khói"); return true;

            // --- ống ---
            case "ONG-01":
                a = DsSo("vao", "Q");
                h = He(LoaiHe.BuongThang, "TA_Q", N(a[0]), "TA_CO", N(Vao("rong")) + "x" + N(Vao("cao")), "TA_HT", N(DsSo("vao", "L")[0]), "TA_NHAM", N(Vao("nham")), "TA_DPM", N(Vao("dP_mieng")), "TA_DPL", "0", "TA_LNH", "0", "TA_LX", "0", "TA_NCO", "0", "TA_CRE", "0");
                CuaS(h, CuaTa.VAO, "1-3", 2, "Vào", 0.01, 1); q = Tinh(h);
                List<DongCotAp> truc = q.Dong.FindAll(delegate(DongCotAp d) { return d.Ten.StartsWith("Trục đứng"); }); truc.Reverse();    // lõi ghi từ miệng xa về quạt
                double ms = 0, con = 0; foreach (DongCotAp d in truc) ms += d.U; foreach (DongCotAp d in q.Dong) if (d.Loai == LoaiDong.PhuKien) con += d.U;
                K.Dung("DC ONG-01 trục ba đoạn", truc.Count == 3); SoVoi("ρ", Hk.RO_KHI, Vao("ro")); So("Dh", truc[0].Dh); So("tong_ma_sat", ms); So("H", ms + q.Dong[0].U + Hang("dp_max"));
                for (int i = 0; i < 3; i++) { SoVoi("V" + i, truc[i].V, DsSo("ra", "V")[i]); SoVoi("Re" + i, truc[i].Re, DsSo("ra", "Re")[i]); SoVoi("f" + i, truc[i].F, DsSo("ra", "f")[i]); SoVoi("ma sát " + i, truc[i].U, DsSo("ra", "ma_sat")[i]); }
                K.SoTuyetDoi("DC ONG-01 H cần của hệ = H_an_toan_10 + 1,1·côn quạt, làm tròn lên 0,1", q.HCan, Math.Ceiling((Ra("H_an_toan_10") + 1.1 * con) * 10) / 10, 1e-9); return true;
            case "ONG-02": Chan(Thang("TA_CO", N(Vao("rong")) + "x"), "Cỡ trục đứng"); return true;
        }
        return false;
    }
}
