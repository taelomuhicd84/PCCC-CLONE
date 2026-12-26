// Thu15_ThongGio.cs — phép tính 15 (thông gió tự nhiên): bảng số đối chứng mục 7 của 01_TRI_THUC_TINH/15_THONG_GIO_TU_NHIEN.md, 200 ca từ bản Python viết riêng
// (ca/doi_chung_15.json), chuỗi kích thước cửa, ô sai, câu kiểm, lưu lượng khói yêu cầu, chọn vùng, thuyết minh, JSON có nguyên văn.
using System;
using System.Collections.Generic;
using System.IO;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThongGio;

public class Thu15_ThongGio
{
    const double TOL = 1e-9;

    public static void Chay(ThuKiem k)
    {
        k.NguyenVan("TG-JSON", DocJson.Doc(TimDuLieu.FileDuLieu(PhienThongGio.DU_LIEU)), 9);
        BangSo(k);
        HaiTramCa(k);
        MacDinh(k);
        ChuoiCua(k);
        OSai(k);
        VatChay(k);
        DayKhoi(k);
        CanCuNhap(k);
        A2CanNhapLai(k);
        SoSoLaSoIn(k);
        KhoiPhongHanhLang(k);
        KiemApSuat(k);
        KiemNfpa(k);
        DamChayDai(k);
        ChonVung(k);
        Xuat(k);
        TriThuc(k);
        VeMacDinh();
    }

    // sai số tương đối thật (k.So dùng max(1, |mong|)); null ở JSON = NaN
    static bool Bang(double a, double b, double tol) { return double.IsNaN(a) || double.IsNaN(b) ? double.IsNaN(a) && double.IsNaN(b) : Math.Abs(a - b) <= tol * Math.Abs(b); }
    static void Gan5(ThuKiem k, string ca, double thuc, double mong) { k.Dung(ca + " = " + ThuKiem.In(mong), Bang(thuc, mong, 6e-5), "thuc=" + ThuKiem.In(thuc)); } // bảng ghi 5 chữ số

    static void BangSo(ThuKiem k)
    {
        ApSuatKq a = TinhThongGio.ApSuat(0.85, 1.989, 4.4, 0.5, 573, 313.6, 0.65);
        double[] thuc = { a.Rho0, a.Rho1, a.H1, a.Z0, a.P1, a.P2, a.V1, a.V2, a.M, a.Q1, a.Q2 }, mong = { 1.1256, 0.61603, 3.2991, 3.7991, 16.492, -5.5031, 5.4132, 4.2269, 3.3664, 2.9908, 5.4647 };
        string[] ten = { "ρ0", "ρ1", "H1", "z0", "P1", "P2", "V1", "V2", "m", "Q1", "Q2" };
        for (int i = 0; i < ten.Length; i++) Gan5(k, "TG-A " + ten[i], thuc[i], mong[i]);
        k.So("TG-A z2 = z1 + H", a.Z2, 4.9, TOL);

        NfpaKq b = TinhThongGio.Nfpa204(45, 3000, 11, 3, 283, 0.55, 0.55, 30);
        Gan5(k, "TG-B T0 283 mp", b.Mp, 84.553); Gan5(k, "TG-B T0 283 T", b.T, 841.82); Gan5(k, "TG-B T0 283 Ava", b.Ava, 11.454);
        Gan5(k, "TG-B T0 283 M", b.M, 1.0924); Gan5(k, "TG-B T0 283 Av cần", b.AvCan, 22.749); Gan5(k, "TG-B T0 283 v", b.V, 2.2596);
        b = TinhThongGio.Nfpa204(45, 3000, 11, 3, 313.6, 0.55, 0.55, 30);
        Gan5(k, "TG-B T0 313,6 T", b.T, 872.42); Gan5(k, "TG-B T0 313,6 Ava", b.Ava, 12.495); Gan5(k, "TG-B T0 313,6 M", b.M, 1.1224); Gan5(k, "TG-B T0 313,6 Av cần", b.AvCan, 25.499); Gan5(k, "TG-B T0 313,6 v", b.V, 2.5039);
        b = TinhThongGio.Nfpa204(5, 500, 11, 3, 313.6, 0.55, 0.55, 30);
        Gan5(k, "TG-B L < zs L", b.L, 2.7997); Gan5(k, "TG-B L < zs zv", b.Zv, -0.67578); Gan5(k, "TG-B L < zs mp", b.Mp, 10.845); Gan5(k, "TG-B L < zs ΔT", b.DeltaT, 80.679); Gan5(k, "TG-B L < zs Av cần", b.AvCan, 3.4846);
        b = TinhThongGio.Nfpa204(45, 3000, 11, 3, 313.6, 0.55, 0.55, 12);
        Gan5(k, "TG-B cửa bù nhỏ x", b.X, 1.2884); Gan5(k, "TG-B cửa bù nhỏ v", b.V, 6.2598);
        k.Dung("TG-B cửa bù nhỏ: M, Av cần không có số", double.IsNaN(b.M) && double.IsNaN(b.AvCan));
        // đám cháy dài, hẹp (mục 9.2.3.4, 9.2.3.5): số của bản Python viết riêng; đặt Av cần vào công thức 9.2.4.1 thì ra lại mp
        b = TinhThongGio.Nfpa204(45, 3000, 11, 3, 313.6, 0.55, 0.55, 300, 15);
        Gan5(k, "TG-B Ws 15 kdh", b.Kdh, 7.3681); Gan5(k, "TG-B Ws 15 mp", b.Mp, 622.99); Gan5(k, "TG-B Ws 15 ΔT", b.DeltaT, 75.844); Gan5(k, "TG-B Ws 15 M", b.M, 1.2580); Gan5(k, "TG-B Ws 15 Av cần", b.AvCan, 255.16); Gan5(k, "TG-B Ws 15 v", b.V, 1.8449);
        b = TinhThongGio.Nfpa204(5, 500, 11, 3, 313.6, 0.55, 0.55, 30, 5);
        Gan5(k, "TG-B Ws 5, L < zs: mp", b.Mp, 38.417); Gan5(k, "TG-B Ws 5, L < zs: Av cần", b.AvCan, 25.505);
        b = TinhThongGio.Nfpa204(3, 1000, 11, 8, 313.6, 0.55, 0.55, 30, 2);
        Gan5(k, "TG-B zs = 4Ws: Av cần", b.AvCan, 36.530); k.Dung("TG-B zs = 4Ws: không nhân", b.Kdh == 1 && b.Mp == TinhThongGio.Nfpa204(3, 1000, 11, 8, 313.6, 0.55, 0.55, 30).Mp, ThuKiem.In(b.Kdh));
        b = TinhThongGio.Nfpa204(3, 1000, 11, 9, 313.6, 0.55, 0.55, 30, 2);
        Gan5(k, "TG-B zs > 4Ws: mp không bị bớt", b.Mp, 39.118); k.Dung("TG-B zs > 4Ws: hệ số không dưới 1", b.Kdh == 1, ThuKiem.In(b.Kdh));
        // NFPA 204-2021 phụ lục D, Bảng D.8 (trang PDF 125): Q (MW), H − d (m, từ chân đám cháy), d (m), rồi ΔT, mp, M, Av in trong bảng. q″ = 100 MW/46,8 m², T0 = 294 K, Cd = 0,61, Ai = 1,5·Av
        double[][] d8 = { new double[] { 100, 2.5, 6.1, 557, 62.8, 1.07, 17.6 }, new double[] { 100, 5.5, 3.1, 253, 137.8, 1.11, 53.8 }, new double[] { 100, 6.8, 1.8, 205, 170.4, 1.12, 89.2 },
            new double[] { 86.8, 2.5, 6.1, 531, 57.2, 1.08, 16.1 }, new double[] { 86.8, 5.5, 3.1, 241, 125.9, 1.12, 49.7 }, new double[] { 86.8, 6.8, 1.8, 195, 155.7, 1.13, 82.6 },
            new double[] { 34.4, 2.5, 6.1, 383, 31.4, 1.09, 8.6 }, new double[] { 34.4, 5.5, 3.1, 174, 69, 1.13, 28.3 }, new double[] { 34.4, 6.8, 1.8, 141, 85.3, 1.14, 47.8 } };
        const double Q2 = 100000 / 46.8;
        foreach (double[] c in d8)
        {
            b = TinhThongGio.Nfpa204(c[0] * 1000 / Q2, Q2, c[1] + c[2], c[1], 294, 0.61, 0.61, 1.5 * c[6]);
            k.Dung("TG-B khớp Bảng D.8 của NFPA 204: " + c[0] + " MW, đáy khói " + c[1] + " m", Bang(b.DeltaT, c[3], 0.01) && Bang(b.Mp, c[4], 0.01) && Math.Abs(b.M - c[5]) < 0.01 && Bang(b.AvCan, c[6], 0.01),
                "ΔT " + ThuKiem.In(b.DeltaT) + ", mp " + ThuKiem.In(b.Mp) + ", M " + ThuKiem.In(b.M) + ", Av " + ThuKiem.In(b.AvCan));
        }
    }

    static void HaiTramCa(ThuKiem k)
    {
        Dictionary<string, object> j = DocJson.Obj(DocJson.Doc(Path.Combine(TimDuLieu.ThuMucGoc(), "04_KIEM_THU_TINH", "ca", "doi_chung_15.json")));
        foreach (string loai in new string[] { "a", "b" })
        {
            object[] ds = DocJson.Mang(j[loai]);
            List<string> sai = new List<string>();
            for (int i = 0; i < ds.Length; i++)
            {
                Dictionary<string, object> ca = DocJson.Obj(ds[i]), ra = DocJson.Obj(ca["ra"]);
                double[] v = Array.ConvertAll<object, double>(DocJson.Mang(ca["vao"]), DocJson.So);
                Dictionary<string, double> t = new Dictionary<string, double>();
                if (loai == "a")
                {
                    ApSuatKq a = TinhThongGio.ApSuat(v[0], v[1], v[2], v[3], v[4], v[5], v[6]);
                    t["r0"] = a.Rho0; t["r1"] = a.Rho1; t["H1"] = a.H1; t["H2"] = a.H2; t["z0"] = a.Z0; t["p1"] = a.P1; t["p2"] = a.P2; t["v1"] = a.V1; t["v2"] = a.V2; t["m1"] = a.M; t["m2"] = a.M2; t["Q1"] = a.Q1; t["Q2"] = a.Q2;
                    t["m_yc"] = DocJson.So(ra["m_yc"]);
                    t["A2_can"] = TinhThongGio.A2Can(v[0], v[2], v[4], v[5], v[6], t["m_yc"]);
                }
                else
                {
                    if (v[5] != 0.5 || v[6] != 1 || v[7] != 0.7) sai.Add("ca " + i + ": K, cp, xc khác JSON");
                    NfpaKq b = TinhThongGio.Nfpa204(v[0], v[1], v[2], v[3], v[4], v[8], v[9], v[10]);
                    t["Q"] = b.Q; t["D"] = b.D; t["Qc"] = b.Qc; t["d"] = b.Dk; t["L"] = b.L; t["z0"] = b.Zv; t["mp"] = b.Mp; t["T"] = b.T; t["dT"] = b.DeltaT; t["r0"] = b.Rho0; t["Ava"] = b.Ava; t["x"] = b.X; t["M"] = b.M; t["Av"] = b.AvCan; t["vbu"] = b.V;
                }
                foreach (KeyValuePair<string, object> p in ra) if (!t.ContainsKey(p.Key) || !Bang(t[p.Key], DocJson.So(p.Value), TOL)) sai.Add("ca " + i + " " + p.Key);
            }
            k.Dung("TG-" + loai.ToUpperInvariant() + " " + ds.Length + " ca khớp bản Python, sai số tương đối 1e-9", ds.Length == 100 && sai.Count == 0, sai.Count + " sai: " + string.Join(", ", sai.GetRange(0, Math.Min(6, sai.Count)).ToArray()));
        }
    }

    // ----- phiên -----
    const int A = PhienThongGio.AP_SUAT, B = PhienThongGio.NFPA;
    static void VeMacDinh()
    {
        PhienThongGio.BanVe = ""; PhienThongGio.Cach = A; PhienThongGio.LuuY.Clear();
        for (int c = A; c <= B; c++) foreach (ThamSo t in PhienThongGio.Ts(c)) PhienThongGio.Sua(t, "");
    }
    static ThamSo O(string ma) { return PhienThongGio.Tim(ma.StartsWith("TGB") ? B : A, ma); }
    static void Sua(params string[] maGiaTri) { for (int i = 0; i + 1 < maGiaTri.Length; i += 2) PhienThongGio.Sua(O(maGiaTri[i]), maGiaTri[i + 1]); }
    static void Chon(string ma, int muc) { Sua(ma, O(ma).LuaChon[muc]); }
    /// Tính lại từ mặc định với các ô đã cho.
    static KqTg Moi(int cach, params string[] maGiaTri) { VeMacDinh(); Sua(maGiaTri); return PhienThongGio.Tinh(cach); }
    static DongTg Dong(KqTg q, string tt) { return q.Dong.Find(delegate(DongTg d) { return d.Tt == tt; }) ?? new DongTg(); }
    static DongTg DongO(KqTg q, string ma) { return q.Dong.Find(delegate(DongTg d) { return d.O != null && d.O.Ma == ma; }); }
    static DongTg Kl(KqTg q) { return q.Dong[q.Dong.Count - 1]; }
    static string Muc(KqTg q, string ten) { PhepKiem p = q.So.Kiem.Find(delegate(PhepKiem x) { return x.Ten == ten; }); return p == null ? "(không có)" : p.Muc.ToString(); }

    static void MacDinh(ThuKiem k)
    {
        VeMacDinh();
        for (int c = A; c <= B; c++)
        {
            string ca = "TG-" + (c == A ? "A" : "B");
            k.CoMien(ca, PhienThongGio.Ts(c));
            KqTg q = PhienThongGio.Tinh(c);
            // số mẫu cách B là của bảng Excel: hai cửa mái 3 × 42 m, mỗi cửa quá 2d²
            k.Chu(ca + " số mẫu tính được", string.Join("; ", q.Loi.ToArray()) + q.KetLuan + "|" + Kl(q).KetLuan + "|" + Kl(q).GiaTri + "|" + Kl(q).Cau, c == A ? "Dat|True|ĐẠT|Mọi điều kiện đều đạt" : "KhongDat|True|KHÔNG ĐẠT|Không đạt dòng 24");
            k.Dung(ca + " chỉ một trong hai kết quả", (q.A != null) == (c == A) && (q.B != null) == (c == B) && q.So != null && q.Hinh != null);
            List<string> tt = new List<string>();
            foreach (DongTg d in q.Dong) if (!d.Nhom && d.Tt.Length > 0) tt.Add(d.Tt);
            string[] mong = new string[c == A ? 23 : 28];
            for (int i = 0; i < mong.Length; i++) mong[i] = (i + 1).ToString();
            k.Chu(ca + " đủ số thứ tự", string.Join(",", tt.ToArray()), string.Join(",", mong));
            k.Dung(ca + " tên khu vực không phải một dòng", DongO(q, c == A ? "TGA_TEN" : "TGB_TEN") == null && q.Ten.Length > 0);
        }
        KqTg a = PhienThongGio.Tinh(A), b = PhienThongGio.Tinh(B);
        k.Chu("TG-A dòng 13", Dong(a, "13").GiaTri + "|" + Dong(a, "13").Cau, "3,80|Đảm bảo z0 = 3,8 ≥ 2 m");
        k.Chu("TG-A dòng 8", Dong(a, "8").Cau, "Đảm bảo A2 = 1,99 ≥ 2,5 % F = 1,91 m²");
        k.Chu("TG-A dòng 21", Dong(a, "21").Cau, "Đảm bảo Q1tt = 2,99 ≥ Q1yc = 0,39 m³/s"); // 0,85·3000/3600·0,61603/1,1256 = 0,3877
        k.Chu("TG-A dòng 22", Dong(a, "22").Cau, "Đảm bảo Q2tt = 5,46 ≥ Q2yc = 0,83 m³/s");
        k.Chu("TG-A dòng 23", Dong(a, "23").GiaTri + "|" + Dong(a, "23").Cau, "4,04|Đảm bảo Q2k = 4,04 ≥ Q2yc = 0,83 m³/s"); // 5,4647·√(2,4/4,4)
        k.Chu("TG-A dòng 19: trung bình qua cửa", Dong(a, "19").GiaTri + "|" + Dong(a, "19").Cau, "5,41|Đảm bảo Cd·V1 = 3,52 ≤ 6 m/s");
        k.Dung("TG-A hai cửa cùng khối lượng", Dong(a, "21").GhiChu.EndsWith("(3,37 kg/s)") && Dong(a, "22").GhiChu.EndsWith("(3,37 kg/s)"));
        k.Chu("TG-A đổi °C ra K như Excel", Dong(a, "2").GhiChu.Substring(0, 8) + Dong(a, "3").GhiChu.Substring(0, 9), "= 573 K;= 313,6 K");
        k.Chu("TG-B dòng 24", Dong(b, "24").Cau, "Đảm bảo Av có = 252 ≥ Av cần = 26,8 m²");
        k.Chu("TG-B một cửa mái không quá 2d², d đo tới tâm cửa", Dong(b, "9").GiaTri + "|" + DongO(b, "TGB_CUA2").Cau, "7,40|KHÔNG ĐẠT: 1 cửa = 126 > 2d² = 109,52 m²"); // d = 11 − 0,6 − 3
        k.Chu("TG-B giới hạn áp dụng của NFPA 204", Dong(b, "5").Cau + "|" + Dong(b, "17").Cau, "Đảm bảo Q = 135.000 ≤ Qmax = 187.061 kW|Đảm bảo T = 599 ≤ 600 °C"); // 12000·3^2,5
        k.Dung("TG-B dòng 16 ghi nhánh công thức", Dong(b, "16").GhiChu.Contains("L ≥ zs") && Dong(b, "16").CanCu == "NFPA 204-2021 mục 9.2.3.7", Dong(b, "16").GhiChu + Dong(b, "16").CanCu);
        k.Dung("TG số mẫu đếm ở kết luận", Kl(a).GhiChu == "còn 6 ô số mẫu chưa sửa" && Kl(b).GhiChu == "còn 10 ô số mẫu chưa sửa", Kl(a).GhiChu + " / " + Kl(b).GhiChu);
        k.Chua("TG số mẫu ghi ở ô", DongO(a, "TGA_CUA1").GhiChu, "số mẫu, sửa theo công trình");
        k.Dung("TG ô có căn cứ không phải số mẫu", DongO(a, "TGA_T0").GhiChu.IndexOf("số mẫu") < 0 && DongO(a, "TGA_K").GhiChu.IndexOf("số mẫu") < 0 && DongO(b, "TGB_CDV").GhiChu.IndexOf("số mẫu") < 0);
        List<string> dai = new List<string>();                          // cột Ghi chú trên trang chừng 42 ký tự một dòng
        foreach (int muc in new int[] { 0, 1, 2 }) foreach (string h in new string[] { "", "2", "13" }) foreach (string x in new string[] { "", "1x4x3" })
        {
            VeMacDinh(); Chon("TGA_QCACH", muc); Chon("TGA_LOAI", muc); Chon("TGA_SPK", 1); Chon("TGA_NHA", 1); Sua("TGA_B", "1,2", "TGA_H", h, "TGA_CUA1", x, "TGA_CD", h.Length > 0 ? "0,6" : "", "TGB_CUA1", x, "TGB_AF", h, "TGB_QM", muc == 2 ? "100" : "", "TGB_WS", x.Length > 0 ? "123,45" : "", "TGB_CUA2", x.Length > 0 ? "2x3,5x40,5" : "");
            foreach (KqTg q in new KqTg[] { PhienThongGio.Tinh(A), PhienThongGio.Tinh(B) })
                foreach (DongTg d in q.Dong) if (!d.KetLuan) foreach (string s in new string[] { d.GhiChu, d.Cau }) if (s.Length > 44 && !dai.Contains(s)) dai.Add(s);
        }
        k.Dung("TG ghi chú, câu kiểm mỗi thứ một dòng chữ", dai.Count == 0, string.Join(" || ", dai.ToArray()));
        a = Moi(A, "TGA_H", "4,4");
        k.Dung("TG gõ lại đúng số mẫu là đã xác nhận", Kl(a).GhiChu == "còn 5 ô số mẫu chưa sửa" && !DongO(a, "TGA_H").GhiChu.Contains("số mẫu"), Kl(a).GhiChu);
    }

    static void ChuoiCua(ThuKiem k)
    {
        string[] dung = { "2x1,3x1,8", "2 × 1,3 × 1,8", "1.3x1.8", "1 × 1,3 × 1,8", "1,3 × 1,8", "1 × 1,3 × 1,8", " 3 X 4 * 2.5 ", "3 × 4 × 2,5", "2x1,3mx1,8m", "2 × 1,3 × 1,8", "10x0.5x0.05", "10 × 0,5 × 0,05" };
        for (int i = 0; i < dung.Length; i += 2)
        {
            VeMacDinh(); Sua("TGA_CUA2", dung[i]);
            k.Chu("TG cửa \"" + dung[i] + "\"", O("TGA_CUA2").GiaTri + O("TGA_CUA2").NgoaiMien(), dung[i + 1]);
        }
        string[] sai = { "1,3", "2x", "2x1,3x1,8x4", "axb", "2,5x1x1", "0x1x1", "-1x1x1", "1x-1x1", "1300x1800", "1x1.300x1.800", "2x1,3 1,8", "2x0x1" };
        foreach (string s in sai)
        {
            VeMacDinh(); Sua("TGA_CUA2", s);
            k.Dung("TG cửa sai \"" + s + "\" giữ nguyên chữ, có lý do", O("TGA_CUA2").GiaTri == s && O("TGA_CUA2").NgoaiMien().Length > 0);
        }
        double[] c;
        k.Chua("TG gõ mm thì gợi ý mét", PhienThongGio.DocCua("1300x1800", out c), "có phải 1,3?");
        KqTg q = Moi(A, "TGA_CUA2", "2x1,3x1,8");
        k.So("TG hai cửa: A2 = 2·1,3·1,8·0,85", q.A.A2, 3.978, TOL);
        k.Dung("TG số cửa, cỡ cửa cho hình", q.A.N2 == 2 && q.A.Rong2 == 1.3 && q.A.Cao2 == 1.8 && q.A.N1 == 1);
        q = Moi(A, "TGA_CUA1", "1x2,2");
        k.Dung("TG z1 chưa gõ thì theo cửa bù khí sát sàn", q.Loi.Count == 0 && O("TGA_Z1").GiaTri == "1,1" && q.A.Z1 == 1.1 && DongO(q, "TGA_Z1").GhiChu == "số mẫu; cửa sát sàn: nửa chiều cao cửa", string.Join("; ", q.Loi.ToArray()) + DongO(q, "TGA_Z1").GhiChu);
        Sua("TGA_Z1", "1,5", "TGA_CUA1", "1x1x1"); k.Chu("TG z1 gõ tay không bị cửa thay", O("TGA_Z1").GiaTri, "1,5");
        Sua("TGA_Z1", ""); k.Chu("TG xoá trống z1 về nửa chiều cao cửa đang nhập", O("TGA_Z1").GiaTri, "0,5");
        Sua("TGA_CUA1", "1x2,2"); Sua("TGA_CUA1", ""); k.Chu("TG xoá trống cửa bù khí thì z1 về theo cửa mặc định", O("TGA_Z1").GiaTri, "0,5");
        q = Moi(A, "TGA_CUA1", "2x2x0,08");
        k.Dung("TG cửa bù khí thấp 0,08 m: z1 tự điền không ngoài miền", q.Loi.Count == 0 && O("TGA_Z1").GiaTri == "0,04", string.Join("; ", q.Loi.ToArray()));
        q = Moi(A, "TGA_H", "2,6", "TGA_CUA1", "1x1x2,2");
        k.Chu("TG H gõ tay, z1 tự theo cửa: nhắc đo lại H", DongO(q, "TGA_H").GhiChu, "tính từ z1 = 1,1 m; đổi cửa thì đo lại");
        Sua("TGA_Z1", "1,1"); k.Chu("TG z1 cũng gõ tay thì không nhắc", DongO(PhienThongGio.Tinh(A), "TGA_H").GhiChu, "");
    }

    /// Mỗi ô nhập một giá trị sai: tờ tính vẫn đủ dòng như lúc đúng, ô tính in "–", có lý do ở đúng ô.
    static void OSai(ThuKiem k)
    {
        List<string> loi = new List<string>();
        int n = 0;
        for (int cachQ = 0; cachQ < 5; cachQ++)                         // 0..2: ba cách lấy lưu lượng khói; 3: hành lang nhà công cộng; 4: NFPA
        {
            int c = cachQ == 4 ? B : A;
            Action dat = delegate { VeMacDinh(); if (c == A) { Chon("TGA_QCACH", Math.Min(cachQ, 2)); if (cachQ >= 2) Sua("TGA_B", "1,2"); if (cachQ == 3) Chon("TGA_NHA", 1); } };
            dat();
            KqTg dung = PhienThongGio.Tinh(c);
            foreach (DongTg o in dung.Dong)
            {
                if (o.O == null || o.O.LuaChon != null) continue;
                foreach (string s in new string[] { "abc", "-99999" })
                {
                    dat(); Sua(o.O.Ma, s); n++;
                    KqTg q = PhienThongGio.Tinh(c);
                    string ca = o.O.Ma + "=" + s;
                    if (q.Dong.Count != dung.Dong.Count) loi.Add(ca + " mất dòng");
                    if (q.Loi.Count == 0 || q.A != null || q.B != null || q.So != null || q.Hinh != null || q.KetLuan != MucDat.ThongTin) loi.Add(ca + " vẫn ra số");
                    if (q.Loi.Count > 0 && q.Loi[0].IndexOf(o.O.Ten, StringComparison.Ordinal) != 0) loi.Add(ca + " lỗi không nêu tên ô: " + q.Loi[0]);
                    foreach (DongTg d in q.Dong)
                    {
                        if (d.O != null ? (d.Loi.Length > 0) != (d.O.Ma == o.O.Ma) : d.Loi.Length > 0) loi.Add(ca + " lý do sai ô: " + d.Ten);
                        if (d.O == null && !d.Nhom && d.CongThuc.Length > 0 && (d.GiaTri != "–" || d.ThaySo.Length > 0)) loi.Add(ca + " ô tính còn số: " + d.Ten);
                        if (d.Cau.Length > 0) loi.Add(ca + " còn câu kiểm: " + d.Cau);
                    }
                    if (PhienThongGio.Bang(q).Hang.Count != dung.Dong.Count || DocJson.Obj(DocJson.DocChuoi(PhienThongGio.KqJson(q))) == null) loi.Add(ca + " bảng, JSON hỏng");
                }
            }
        }
        k.Dung("TG ô sai không mất dòng nào (" + n + " ca)", n > 60 && loi.Count == 0, loi.Count + ": " + string.Join(" || ", loi.GetRange(0, Math.Min(5, loi.Count)).ToArray()));

        VeMacDinh(); Chon("TGA_QCACH", 2);
        KqTg h = PhienThongGio.Tinh(A);
        k.Dung("TG hành lang chưa gõ rộng cửa", h.Loi.Count == 1 && DongO(h, "TGA_B").Loi == "chưa nhập" && h.Loi[0] == "Rộng cánh cửa lớn nhất: chưa nhập.", string.Join("; ", h.Loi.ToArray()));
        string[] cheo = { "TGA_T1", "50", "TGA_T0", "55", "TGA_T1", "",   "TGA_CUA1", "1x1x2,2", "TGA_Z1", "0,5", "TGA_Z1", "z1 = 1,1 m",   "TGB_AF", "50", "TGB_S", "40", "TGB_AF", "",   "TGB_ZS", "11", "", "", "TGB_ZS", "",   "TGB_HV", "8", "", "", "TGB_HV", "",   "TGB_ZS", "10,7", "TGB_HV", "0,3", "TGB_HV", "" }; // 11 − 10,7 của máy lớn hơn 0,3 một chút
        for (int i = 0; i < cheo.Length; i += 6)                        // ô, giá trị, ô thứ hai, giá trị, ô phải báo, chữ phải có
        {
            VeMacDinh(); Sua(cheo[i], cheo[i + 1]); if (cheo[i + 2].Length > 0) Sua(cheo[i + 2], cheo[i + 3]);
            KqTg q = PhienThongGio.Tinh(cheo[i].StartsWith("TGB") ? B : A);
            k.Dung("TG hai ô mâu thuẫn, báo ở " + cheo[i + 4], q.Loi.Count == 1 && DongO(q, cheo[i + 4]).Loi.Length > 0 && q.Loi[0].Contains(cheo[i + 5]), string.Join("; ", q.Loi.ToArray()));
        }
        k.Nem("TG có lỗi thì không ghi thuyết minh", delegate { PhienThongGio.GhiThuyetMinh(h); });
    }

    static void VatChay(ThuKiem k)
    {
        VeMacDinh();
        string[] t = { "300", "450", "600" };
        for (int i = 2; i >= 0; i--) { Chon("TGA_LOAI", i); k.Chu("TG vật cháy " + i + " điền T1", O("TGA_T1").GiaTri, t[i]); }
        Chon("TGA_LOAI", 1); Sua("TGA_T1", "500");
        KqTg q = PhienThongGio.Tinh(A);
        k.Dung("TG gõ đè T1", q.A.T1 == 773 && DongO(q, "TGA_LOAI").GhiChu.Contains("theo bảng là 450 °C"));
        Chon("TGA_LOAI", 1); k.Chu("TG chọn lại đúng mục đang chọn không mất T1 gõ tay", O("TGA_T1").GiaTri, "500");
        Sua("TGA_T1", ""); k.Chu("TG xoá trống T1 về số theo vật cháy", O("TGA_T1").GiaTri, "450");
        Sua("TGA_LOAI", "không có mục này"); k.Dung("TG mục lạ bị bỏ qua", O("TGA_LOAI").GiaTri == O("TGA_LOAI").LuaChon[1]);
    }

    /// Dòng 23: khói chỉ đẩy trên đoạn từ đáy lớp khói Y lên z2.
    static void DayKhoi(ThuKiem k)
    {
        Action phong = delegate { VeMacDinh(); Chon("TGA_QCACH", 1); Chon("TGA_LOAI", 1); Sua("TGA_S", "70", "TGA_Y", "2,5"); };
        phong();
        KqTg q = PhienThongGio.Tinh(A);
        // T1 723 K: r = (723/313,6)·(0,85/1,989)² = 0,42105; H2k = 2,4·r/(1 + r) = 0,71111; Q2k = 0,65·1,989·√(2·9,81·0,71111·(723/313,6 − 1)) = 5,5179
        k.Dung("TG phòng F 70, vật rắn: Q2tt đủ mà Q2k thiếu", Dong(q, "22").Muc == MucDat.Dat && Dong(q, "23").Muc == MucDat.KhongDat && q.KetLuan == MucDat.KhongDat, Dong(q, "22").Cau + " / " + Dong(q, "23").Cau);
        k.Chu("TG phòng F 70: câu dòng 23, cách sửa", Dong(q, "23").Cau + "|" + Dong(q, "23").GhiChu, "KHÔNG ĐẠT: Q2k = 5,52 < Q2yc = 5,85 m³/s|cần A2 ≥ 2,52 m²");
        k.Chu("TG phòng F 70: kết luận", Kl(q).Cau, "Không đạt dòng 23");
        k.Dung("TG dòng 23 là dòng cuối trước kết luận", q.Dong[q.Dong.Count - 2] == Dong(q, "23"));
        k.Dung("TG công thức dòng 23 thay số đủ", Dong(q, "23").CongThuc.Contains("H2k = (z2 − Y)·r/(1 + r)") && Dong(q, "23").ThaySo.Contains("4,9 − 2,5") && Dong(q, "23").CanCu.Contains("D.8, D.14.5 a"), Dong(q, "23").ThaySo);
        Sua("TGA_CUA2", "1x1x2,96");                                    // A2 = 2,96·0,85 = 2,516
        k.Chu("TG phòng F 70: tăng A2 tới số nêu thì đạt", Dong(PhienThongGio.Tinh(A), "23").Muc.ToString(), "Dat");

        q = Moi(A, "TGA_CUA1", "1x1x2,2", "TGA_H", "2,2", "TGA_Y", "3,3"); // z2 = 1,1 + 2,2, máy cộng ra 3,3000000000000003
        k.Dung("TG z2 bằng Y, máy lệch số lẻ thứ 16: vẫn là không cao hơn", q.A.Q2k == 0 && Dong(q, "23").GhiChu == "cửa thoát phải cao hơn đáy khói", Dong(q, "23").GhiChu);
        q = Moi(A, "TGA_H", "2");                                       // z2 = 2,5 = Y
        k.Chu("TG cửa thoát không cao hơn đáy khói", Dong(q, "23").GiaTri + "|" + Dong(q, "23").Cau + "|" + Dong(q, "23").GhiChu, "0,00|KHÔNG ĐẠT: Q2k = 0 < Q2yc = 0,83 m³/s|cửa thoát phải cao hơn đáy khói");
        k.Dung("TG z2 ≤ Y: Q2k là 0, không phải NaN", q.A.Q2k == 0 && DocJson.Obj(DocJson.DocChuoi(PhienThongGio.KqJson(q)))["Q2k"] != null);
        q = Moi(A, "TGA_CUA1", "1x1x0,8", "TGA_Z1", "2,9");             // mép dưới 2,5 = Y
        k.Chu("TG cửa bù khí nằm hết trên đáy khói", Dong(q, "23").GiaTri + "|" + Dong(q, "23").GhiChu, "0,00|cửa bù khí phải nằm dưới đáy khói");
        q = Moi(A, "TGA_CUA1", "1x1x2", "TGA_Z1", "2");                 // cửa từ 1 tới 3 m, dưới Y = 2,5 là ba phần tư
        k.So("TG chỉ tính phần cửa bù khí dưới đáy khói", q.A.A1k, 1.7 * 0.75, TOL);
        k.So("TG Q2k theo phần cửa đó", q.A.Q2k, TinhThongGio.ApSuat(1.275, 1.989, 6.4 - 2.5, 2.5, 573, 313.6, 0.65).Q2, TOL);
        k.Chua("TG ghi rõ chỉ tính phần cửa dưới Y", Dong(q, "23").GhiChu, "phần dưới Y");
        q = Moi(A, "TGA_CUA1", "1x1x2", "TGA_Z1", "2", "TGA_Q", "25.000"); // A2 cần tính theo A1k: nhập lại thì vừa đủ
        double can = SoVn.DocSoNhap(Dong(q, "23").GhiChu.Substring("cần A2 ≥ ".Length));
        Sua("TGA_K", "1", "TGA_CUA1", "1x0,85x2", "TGA_CUA2", "1x" + SoVn.VietGon(can, 2) + "x1");
        q = PhienThongGio.Tinh(A); bool du = Dong(q, "23").Muc == MucDat.Dat;
        Sua("TGA_CUA2", "1x" + SoVn.VietGon(can - 0.02, 2) + "x1");
        k.Dung("TG A2 cần theo phần cửa dưới Y", du && Dong(PhienThongGio.Tinh(A), "23").Muc == MucDat.KhongDat, ThuKiem.In(can) + " " + Dong(q, "23").Cau);
        q = Moi(A, "TGA_Y", "1,5");
        k.Chu("TG gõ số cũng có ô Y, kiểm 2 m", DongO(q, "TGA_Y") == null ? "" : DongO(q, "TGA_Y").Cau, "KHÔNG ĐẠT: Y = 1,5 < 2 m");
        phong(); Sua("TGA_Y", "1,5");
        q = PhienThongGio.Tinh(A);
        k.Dung("TG phòng: Y dưới 2 m chỉ báo một chỗ", DongO(q, "TGA_Y").Muc == MucDat.KhongDat && Dong(q, "18").Cau == "", Dong(q, "18").Cau);
        VeMacDinh(); Chon("TGA_QCACH", 2); Sua("TGA_B", "0,9", "TGA_Y", "4");
        q = PhienThongGio.Tinh(A);
        k.Dung("TG hành lang: đáy khói 2 m, không theo ô Y đang ẩn", q.A.Y == 2 && DongO(q, "TGA_Y") == null, ThuKiem.In(q.A.Y));
        k.So("TG hành lang Q2k", q.A.Q2k, TinhThongGio.ApSuat(0.85, 1.989, 2.9, 2, 573, 313.6, 0.65).Q2, TOL);
    }

    /// Hệ số gõ khác số của nguồn thì không được mang tên nguồn, ở tờ tính lẫn bảng số liệu vào của thuyết minh.
    static void CanCuNhap(ThuKiem k)
    {
        string[] o = { "TGA_T1", "200", "300,0", "TGA_K", "0,7", "0,850", "TGA_CD", "0,6", "0,650", "TGB_CDV", "0,6", "0,550", "TGB_CDI", "0,5", "0,550" };
        for (int i = 0; i < o.Length; i += 3)                           // ô, số khác nguồn, số của nguồn viết cách khác
        {
            int c = o[i].StartsWith("TGB") ? B : A; string ma = o[i], n = "người dùng nhập";
            Func<KqTg, string> cc = delegate(KqTg x) { return DongO(x, ma).GhiChu + "|" + DongO(x, ma).CanCu + "|" + x.So.DsThamSo.Find(delegate(ThamSo t) { return t.Ma == ma; }).CanCu; };
            string cu = cc(Moi(c));
            k.Chu("TG " + ma + " gõ số khác nguồn", cc(Moi(c, ma, o[i + 1])), (ma == "TGA_T1" ? "= 473 K; " : "") + n + "|" + n + "|" + n);
            k.Dung("TG " + ma + " gõ lại số của nguồn thì căn cứ cũ trở lại", cc(Moi(c, ma, o[i + 2])) == cu && !cu.Contains(n), cu);
        }
        VeMacDinh(); Chon("TGA_LOAI", 1);
        k.Chu("TG đổi vật cháy: T1 vẫn là số của H.3", DongO(PhienThongGio.Tinh(A), "TGA_T1").GhiChu, "= 723 K; TCVN 5687:2024 H.3");
    }

    /// Q2k thiếu: A2 cần trong câu ghi chú đem nhập lại thì đạt, bớt 0,02 m² thì không đạt.
    static void A2CanNhapLai(ThuKiem k)
    {
        List<string> loi = new List<string>();
        int n = 0;
        foreach (string h in new string[] { "2,5", "4,4", "9" }) foreach (string q0 in new string[] { "20.000", "21.777", "26.000", "31.234" }) foreach (string cd in new string[] { "0,65", "1" })
        {
            string[] o = { "TGA_K", "1", "TGA_CUA1", "2x1x1", "TGA_CUA2", "1x1x0,6", "TGA_H", h, "TGA_Q", q0, "TGA_CD", cd, "TGA_Y", "2" };
            KqTg q = Moi(A, o);
            string cau = Dong(q, "23").GhiChu;
            int i = cau.IndexOf("cần A2 ≥ ", StringComparison.Ordinal);
            if (i < 0) { if (double.IsNaN(q.A.A2Can) != cau.Contains("phải tăng cửa bù khí hoặc khoảng cách H")) loi.Add("thiếu lời chỉ dẫn: " + cau); continue; }
            n++;
            double a2 = SoVn.DocSoNhap(cau.Substring(i + "cần A2 ≥ ".Length));
            // cửa 1 m × (A2 cần) m, k = 1 ⇒ A2 đúng bằng số trong câu; cao tới đâu cũng chỉ xét phép kiểm lưu lượng
            Sua("TGA_CUA2", "1x" + SoVn.VietGon(a2, 3) + "x1");
            if (Dong(PhienThongGio.Tinh(A), "23").Muc != MucDat.Dat) loi.Add(h + "/" + q0 + "/" + cd + ": A2 = " + a2 + " vẫn thiếu");
            Sua("TGA_CUA2", "1x" + SoVn.VietGon(a2 - 0.02, 3) + "x1");
            if (Dong(PhienThongGio.Tinh(A), "23").Muc != MucDat.KhongDat) loi.Add(h + "/" + q0 + "/" + cd + ": A2 cần nêu dư");
        }
        k.Dung("TG A2 cần nhập lại thì đạt (" + n + " ca)", n >= 8 && loi.Count == 0, n + " ca; " + string.Join(" || ", loi.ToArray()));
        KqTg x = Moi(A, "TGA_Q", "100.000");
        k.Dung("TG cửa bù khí quá nhỏ: tăng A2 không đủ", double.IsNaN(x.A.A2Can) && Dong(x, "23").GhiChu.EndsWith("phải tăng cửa bù khí hoặc khoảng cách H"), Dong(x, "23").Cau);
    }

    static void SoSoLaSoIn(ThuKiem k)
    {
        // V1 tỉ lệ √H: H = 4,4·(6,002/3,518592)² = 12,8029 ⇒ Cd·V1 = 6,002 m/s: in 2 số lẻ là "6,00 > 6"
        KqTg q = Moi(A, "TGA_H", "12,8029");
        k.Chu("TG sát ngưỡng thì in thêm số lẻ", Dong(q, "19").Cau, "KHÔNG ĐẠT: Cd·V1 = 6,002 > 6 m/s");
        q = Moi(B, "TGB_ZS", "2");
        k.Chu("TG bằng đúng ngưỡng là đạt", DongO(q, "TGB_ZS").Cau, "Đảm bảo zs = 2 ≥ 2 m");
        q = Moi(B, "TGB_KC", "41,6");                                   // 4·(11 − 0,6) = 41,6
        k.Chu("TG S = 4Hv là đạt", DongO(q, "TGB_KC").Muc.ToString(), "Dat");
        q = Moi(B, "TGB_KC", "41,601");
        k.Chu("TG S hơn 4Hv 1 mm là không đạt", DongO(q, "TGB_KC").Cau, "KHÔNG ĐẠT: S = 41,601 > 4Hv = 41,6 m");
        List<string> loi = new List<string>();                          // mọi câu không đạt: hai số in ra phải khác nhau
        for (int i = 0; i < 400; i++)
        {
            q = Moi(A, "TGA_H", SoVn.VietGon(12.78 + i * 0.0001, 4), "TGA_Q", "20.000", "TGA_CUA2", "1x1,3x" + SoVn.VietGon(1.5 + i * 0.001, 3));
            foreach (DongTg d in q.Dong)
            {
                if (d.Muc < MucDat.CanhBao || d.KetLuan) continue;
                System.Text.RegularExpressions.MatchCollection m = System.Text.RegularExpressions.Regex.Matches(d.Cau, @"(?<=[=<>] )\d[\d.,]*");
                if (m.Count < 2 || m[0].Value == m[m.Count - 1].Value) loi.Add(d.Cau);
            }
        }
        k.Dung("TG không câu nào in hai số giống nhau mà không đạt", loi.Count == 0, loi.Count + ": " + string.Join(" || ", loi.GetRange(0, Math.Min(3, loi.Count)).ToArray()));
    }

    static void KhoiPhongHanhLang(ThuKiem k)
    {
        // phòng 100 m², cháy rắn, Y 2,5: Pf = 0,38·10 = 3,8 lấy 4; G = 678,8·4·2,5^1,5 = 10732,77 kg/h; L = G·9,81/5 = 21057,7 ⇒ 21058 m³/h
        VeMacDinh(); Chon("TGA_QCACH", 1); Chon("TGA_LOAI", 1); Sua("TGA_S", "100");
        KqTg q = PhienThongGio.Tinh(A);
        k.So("TG Q2yc phòng", q.A.Q2yc, 21058 / 3600.0, TOL);
        k.Chua("TG Q2yc phòng ghi m³/h", Dong(q, "18").GhiChu, "= 21.058 m³/h; TCVN 5687 H.2");
        k.So("TG Q1yc theo khối lượng", q.A.Q1yc, 0.85 * 21058 / 3600 * 313.6 / 723, TOL); // ρ1/ρ0 = T0/T1
        k.Dung("TG phòng chỉ hiện dòng của phòng", DongO(q, "TGA_Y") != null && DongO(q, "TGA_SPK") != null && DongO(q, "TGA_Q") == null && DongO(q, "TGA_B") == null);
        k.Dung("TG phòng: ô gõ số không tính là số mẫu", Kl(q).GhiChu == "còn 4 ô số mẫu chưa sửa", Kl(q).GhiChu);
        // cùng phòng: sợi γ 6, lỏng khí γ 4 ⇒ L = 10732,77·9,81/γ = 17548,1 và 26322,1
        Chon("TGA_LOAI", 0); k.So("TG Q2yc phòng cháy sợi", PhienThongGio.Tinh(A).A.Q2yc, 17548 / 3600.0, TOL);
        Chon("TGA_LOAI", 2); k.So("TG Q2yc phòng cháy lỏng, khí", PhienThongGio.Tinh(A).A.Q2yc, 26322 / 3600.0, TOL);
        Chon("TGA_LOAI", 1);
        // sprinkler: Pf = 12, L = 63173,09 ⇒ 63173; hút tự nhiên Ks = 1,2 ⇒ 75807,6
        Chon("TGA_SPK", 1);
        q = PhienThongGio.Tinh(A);
        k.So("TG Q2yc phòng có sprinkler, Ks 1,2", q.A.Q2yc, 75807.6 / 3600, TOL);
        k.Chua("TG ghi Ks", Dong(q, "18").GhiChu, "Ks = 1,2");
        k.Dung("TG thuyết minh có bước Ks, không còn chữ hút bằng quạt", q.So.Buoc.Exists(delegate(BuocTinh b) { return b.CongThuc == "Q = L·Ks"; }) && !q.So.Buoc.Exists(delegate(BuocTinh b) { return b.KyHieu.Contains("quạt"); }));
        Sua("TGA_Y", "5");
        q = PhienThongGio.Tinh(A);
        k.Dung("TG Y ngoài phạm vi hiện ở dòng 18", Dong(q, "18").Muc == MucDat.KhongDat && Dong(q, "18").Cau == "KHÔNG ĐẠT: cần Y ≤ 4 m, đang 5 m" && q.KetLuan == MucDat.KhongDat && Kl(q).Cau.StartsWith("Không đạt dòng 8, 18"), Dong(q, "18").Cau + " / " + Kl(q).Cau);
        Sua("TGA_Y", "", "TGA_T1", "500");
        k.Chu("TG phòng: T1 gõ cao hơn bảng H.3 thì cảnh báo Q2yc thiếu", Dong(PhienThongGio.Tinh(A), "18").Cau, "CẢNH BÁO: cần T1 ≤ 450 °C, đang 500 °C");
        Sua("TGA_T1", "400"); k.Chu("TG phòng: T1 gõ thấp hơn bảng thì không", Dong(PhienThongGio.Tinh(A), "18").Cau, "");
        Sua("TGA_T1", "", "TGA_S", "3.500");
        q = PhienThongGio.Tinh(A);
        k.Dung("TG phòng quá 3.000 m² cảnh báo ở dòng 18", Dong(q, "18").Muc == MucDat.CanhBao, Dong(q, "18").Cau);

        // hành lang công cộng: G = 4300·1,2·0,8·2,1^1,5 = 12562,28; L = G·9,81/6 = 20539,3 ⇒ 20539
        VeMacDinh(); Chon("TGA_QCACH", 2); Chon("TGA_NHA", 1); Sua("TGA_B", "1,2");
        q = PhienThongGio.Tinh(A);
        k.So("TG Q2yc hành lang nhà công cộng", q.A.Q2yc, 20539 / 3600.0, TOL);
        k.Dung("TG hành lang nhà công cộng hiện Kd", DongO(q, "TGA_KD") != null && DongO(q, "TGA_Y") == null && Dong(q, "18").Cau == "", Dong(q, "18").Cau);
        Chon("TGA_KD", 1); k.So("TG Kd = 0,8", PhienThongGio.Tinh(A).A.Q2yc, 16431 / 3600.0, TOL); // 20539,3·0,8 = 16431,5 (16431,47)
        // nhà ở, B = 1,05: n nội suy 0,76; G = 3420·1,05·0,76·2,1^1,5; L = 13579,2 ⇒ 13579
        Chon("TGA_NHA", 0); Sua("TGA_B", "1,2", "TGA_HC", "2,4");      // G tỉ lệ cao cửa mũ 1,5
        double cao = PhienThongGio.Tinh(A).A.Q2yc; Sua("TGA_HC", "");
        k.Dung("TG cao cửa hành lang vào lưu lượng", Bang(cao / PhienThongGio.Tinh(A).A.Q2yc, Math.Pow(2.4 / 2.1, 1.5), 1e-4), ThuKiem.In(cao));
        Sua("TGA_B", "1,05");
        q = PhienThongGio.Tinh(A);
        k.So("TG Q2yc hành lang nhà ở", q.A.Q2yc, 13579 / 3600.0, TOL);
        k.Dung("TG nhà ở không hiện Kd", DongO(q, "TGA_KD") == null);
        PhienThongGio.Sua(O("TGA_TEN"), "Phòng họp có sprinkler");      // tên không được làm lõi 13 đổi loại vùng
        k.So("TG tên khu vực không đổi lưu lượng", PhienThongGio.Tinh(A).A.Q2yc, 13579 / 3600.0, TOL);
        Chon("TGA_LOAI", 1);
        q = PhienThongGio.Tinh(A);
        Sua("TGA_B", "2,6");
        k.Chu("TG hai cảnh báo chung một chữ CẢNH BÁO", Dong(PhienThongGio.Tinh(A), "18").Cau, "CẢNH BÁO: cần B từ 0,6 tới 2,4 m, đang 2,6 m; cần T1 ≤ 300 °C, đang 450 °C");
        k.Dung("TG khói hành lang nóng hơn 300 °C thì cảnh báo", Dong(q, "18").Muc == MucDat.CanhBao && q.KetLuan != MucDat.Dat, Dong(q, "18").Cau);
    }

    static void KiemApSuat(ThuKiem k)
    {
        KqTg q = Moi(A, "TGA_S", "80");                                 // 2,5 % · 80 = 2 > 1,989
        k.Chu("TG A2 thiếu 2,5 % sàn", Dong(q, "8").Cau, "KHÔNG ĐẠT: A2 = 1,99 < 2,5 % F = 2 m²");
        q = Moi(A, "TGA_H", "2");                                       // mép dưới cửa thoát 2,5 − 0,9 = 1,6 m; z0 = 0,5 + 2·0,7498 = 2,0 (1,9996)
        k.Dung("TG mép dưới cửa thoát dưới 2,2 m", DongO(q, "TGA_CUA2").Muc == MucDat.KhongDat && Muc(q, "Mép dưới cửa thoát khói") == "KhongDat", DongO(q, "TGA_CUA2").Cau);
        k.Dung("TG z0 dưới 2 m, in đủ số lẻ", Dong(q, "13").Muc == MucDat.KhongDat && Dong(q, "13").GiaTri == "1,9996" && Dong(q, "13").Cau.StartsWith("KHÔNG ĐẠT: z0 = 1,9996 < 2 m"), Dong(q, "13").Cau);
        k.Dung("TG z0 không dẫn D.8", !q.So.Kiem.Exists(delegate(PhepKiem x) { return x.Ten == "Cao độ mặt phẳng cân bằng" && x.CanCu.Contains("D.8"); }));
        k.Dung("TG mép dưới cửa thoát thấp hơn z0: cảnh báo hai chiều", Dong(q, "14").Muc == MucDat.CanhBao && Dong(q, "14").GhiChu.Contains("hai chiều"), Dong(q, "14").Cau);
        k.Chu("TG kết luận kể dòng", Kl(q).GiaTri + "|" + Kl(q).Cau, "KHÔNG ĐẠT|Không đạt dòng 8, 13, 23; cảnh báo dòng 14");
        q = Moi(A, "TGA_CUA1", "2x1x3", "TGA_Z1", "1,5");
        k.Dung("TG mép trên cửa bù cao hơn z0: cảnh báo", DongO(q, "TGA_Z1").Muc == MucDat.CanhBao && DongO(q, "TGA_Z1").Cau.Contains("mép trên cửa = 3 > z0 = "), DongO(q, "TGA_Z1").Cau);
        k.Chu("TG V1 6,32 nhưng trung bình qua cửa 4,11 m/s là đạt", Dong(Moi(A, "TGA_H", "6"), "19").Cau, "Đảm bảo Cd·V1 = 4,11 ≤ 6 m/s");
        q = Moi(A, "TGA_H", "13");
        k.Dung("TG Cd·V1 quá 6 m/s", Dong(q, "19").Muc == MucDat.KhongDat);
        Chon("TGA_THOAT", 1);
        q = PhienThongGio.Tinh(A);
        k.Dung("TG không có người thoát nạn: không áp 6 m/s", Dong(q, "19").Cau == "" && Muc(q, "Vận tốc qua cửa bù khí") == "(không có)" && q.KetLuan == MucDat.Dat);
        q = Moi(A, "TGA_CD", "1", "TGA_T0", "40.6");
        k.So("TG Cd = 1: Q2 = A2·V2", q.A.Q2, 1.989 * q.A.V2, TOL);
    }

    static void KiemNfpa(ThuKiem k)
    {
        KqTg q = Moi(B, "TGB_CUA1", "3x4x4");                           // zs = 3: chỉ tính 3·4·3
        k.Dung("TG cửa bù khí chỉ tính phần dưới đáy lớp khói", q.B.Ai == 36 && q.B.Cao1 == 4 && Dong(q, "19").GhiChu.Contains("cao 3 m"), Dong(q, "19").GhiChu);
        q = Moi(B, "TGB_CUA2", "2x10x20");                              // 200 > 2·7,4²
        k.Dung("TG cửa mái quá 2d²: không đạt, có lời chỉ dẫn, Av có vẫn là diện tích thật", q.B.AvCo == 400 && DongO(q, "TGB_CUA2").Cau == "KHÔNG ĐẠT: 1 cửa = 200 > 2d² = 109,52 m²" && DongO(q, "TGB_CUA2").GhiChu.EndsWith("chia nhỏ cửa, tăng số cửa"), DongO(q, "TGB_CUA2").Cau + DongO(q, "TGB_CUA2").GhiChu);
        k.Dung("TG phép kiểm một cửa dẫn mục 5.4.1.1, 5.4.1.2", q.So.Kiem.Exists(delegate(PhepKiem x) { return x.Ten == "Diện tích một cửa thoát khói" && x.CanCu == "NFPA 204-2021 mục 5.4.1.1, 5.4.1.2"; }));
        q = Moi(B, "TGB_CUA2", "2x5,476x20", "TGB_CDI", "0,55");        // 5,476·20 = 109,52
        k.Dung("TG cửa mái bằng đúng 2d² là đạt, cả tờ đạt", DongO(q, "TGB_CUA2").Muc == MucDat.Dat && q.KetLuan == MucDat.Dat, DongO(q, "TGB_CUA2").Cau + Kl(q).Cau);
        q = Moi(B, "TGB_T0", "41,2");                                   // 41,2 + 0,5·18,776/(0,0056·3) = 600,02
        k.Dung("TG khói trên 600 °C: NFPA 204 không áp dụng", Dong(q, "17").GiaTri + "|" + Dong(q, "17").Cau == "600,02|KHÔNG ĐẠT: T = 600,02 > 600 °C" && Dong(q, "17").GhiChu.StartsWith("NFPA 204 không áp dụng"), Dong(q, "17").GiaTri + "|" + Dong(q, "17").Cau + Dong(q, "17").GhiChu);
        q = Moi(B, "TGB_ZS", "2,6");                                    // 12000·2,6^2,5 = 130802
        k.Dung("TG đám cháy quá sức thoát khói: NFPA 204 không áp dụng", Dong(q, "5").Cau == "KHÔNG ĐẠT: Q = 135.000 > Qmax = 130.802 kW" && Dong(q, "5").GhiChu.StartsWith("NFPA 204 không áp dụng"), Dong(q, "5").Cau + Dong(q, "5").GhiChu);
        q = Moi(B, "TGB_CUA2", "1x3x3", "TGB_KC", "999", "TGB_R", "30");
        k.Dung("TG một cửa mái: không kiểm khoảng cách", Muc(q, "Khoảng cách hai cửa thoát khói") == "(không có)" && DongO(q, "TGB_KC").Cau == "");
        k.Chu("TG r quá 2,8Hv", DongO(q, "TGB_R").Cau, "KHÔNG ĐẠT: r = 30 > 2,8Hv = 29,12 m");
        k.Dung("TG thiếu cửa mái", Dong(q, "24").Cau == "KHÔNG ĐẠT: Av có = 9 < Av cần = 26,8 m²", Dong(q, "24").Cau);
        q = Moi(B, "TGB_CUA1", "1x4x3");                                // Ai = 12
        k.Dung("TG cửa bù khí quá nhỏ: M, Av cần in –", Dong(q, "22").GiaTri == "–" && Dong(q, "23").GiaTri == "–" && Dong(q, "22").Cau == "KHÔNG ĐẠT: cửa bù khí quá nhỏ" && Dong(q, "22").GhiChu == "tăng cửa thoát khói cũng không đủ" && Dong(q, "24").Cau == "" && Dong(q, "20").Muc == MucDat.KhongDat && q.KetLuan == MucDat.KhongDat, Dong(q, "22").Cau);
        q = Moi(B, "TGB_AF", "5", "TGB_QM", "500", "TGB_CUA2", "4x3x21");
        k.Dung("TG ΔT dưới 110 K chỉ cảnh báo", Dong(q, "18").Cau == "CẢNH BÁO: ΔT = 81 < 110 K" && q.KetLuan == MucDat.CanhBao && Dong(q, "16").GhiChu.StartsWith("L < zs") && Dong(q, "16").CanCu == "NFPA 204-2021 mục 9.2.3.6", Dong(q, "18").Cau + Dong(q, "16").CanCu);
        // cửa thoát thấp hơn nóc 1 m: lực đẩy chỉ trên 6 − 1 − 3 = 2 m
        q = Moi(B, "TGB_H", "6", "TGB_ZS", "3", "TGB_HV", "1", "TGB_AF", "9", "TGB_QM", "1.000", "TGB_CUA1", "3x3x2,5", "TGB_CUA2", "2x2x2,5", "TGB_KC", "10", "TGB_R", "10");
        k.Chu("TG lực đẩy, d tính tới tâm cửa thoát", Dong(q, "24").Cau + "|" + Dong(q, "9").GiaTri + "|" + Dong(q, "26").GiaTri, "KHÔNG ĐẠT: Av có = 10 < Av cần = 11,24 m²|2,00|5,00");
        k.Dung("TG H của kết quả là tới nóc, d tới tâm cửa", q.B.H == 6 && q.B.Dk == 2 && Dong(q, "9").ThaySo == "6 − 1 − 3" && Dong(q, "21").ThaySo.Contains("9,81·2·"), Dong(q, "9").ThaySo + "; " + Dong(q, "21").ThaySo);
        q = Moi(B, "TGB_CDI", "0,6", "TGB_CDV", "0,5");
        k.So("TG hệ số cửa thoát, cửa bù khí không lẫn nhau", q.B.AvCan, TinhThongGio.Nfpa204(45, 3000, 10.4, 3, 313.6, 0.5, 0.6, 30).AvCan, TOL);
        q = Moi(B, "TGB_CUA1", "2x3x2");
        k.Dung("TG NFPA v quá 6 m/s", Dong(q, "20").Muc == MucDat.KhongDat, Dong(q, "20").Cau);
        Chon("TGB_THOAT", 1); k.Dung("TG NFPA không có người thoát nạn: không áp 6 m/s", Dong(PhienThongGio.Tinh(B), "20").Cau == "");
        q = Moi(B, "TGB_ZS", "1,5");
        k.Chu("TG đáy lớp khói dưới 2 m", DongO(q, "TGB_ZS").Muc.ToString(), "KhongDat");
        foreach (double hv in new double[] { 0.6, 0, 5 }) HinhNfpa(k, hv);
        // 0,042·√135.000 = 15,432
        q = Moi(B);
        string[] y = { "rèm chặn khói hoặc tường bao|đáy lớp khói|9.2.2.2|20 % Hv|7.3.1|8Hv|7.4.1|30 % Hv|1Hv|7.4.2", "một tờ tính|chỉ đếm cửa thoát trong khu vực đó|9.1.4, 9.2.5.1", "0,042·√Q = 15,43 m|8.2.3|khối bên cạnh", "1 m/s|6.6.3|3 lần|6.7|9.2.5.4" };
        for (int i = 0; i < y.Length; i++)
        {
            string g = i < q.So.GhiChu.Count ? q.So.GhiChu[i] : ""; List<string> thieu = new List<string>();
            foreach (string s in y[i].Split('|')) if (!g.Contains(s)) thieu.Add(s);
            k.Dung("TG thuyết minh NFPA, ghi chú " + (i + 1), q.So.GhiChu.Count == 5 && thieu.Count == 0, "thiếu " + string.Join(", ", thieu.ToArray()) + ": " + g);
        }
        k.Chu("TG bảng nói phạm vi, tên phép kiểm r", q.Dong[0].Ten + "|" + DongO(q, "TGB_R").Ten + "|" + Muc(q, "Từ điểm tường xa nhất tới tâm cửa thoát gần nhất"), "Nhà một tầng, không sprinkler; đám cháy thiết kế|Từ điểm tường xa nhất tới tâm cửa thoát gần nhất (r)|Dat");
    }

    static DongTg DongKdh(KqTg q) { return q.Dong.Find(delegate(DongTg d) { return d.Ten.EndsWith("(kdh)"); }); }
    /// Ô Ws: trống là đám cháy gọn; gõ thì thêm dòng kdh, mp nhân kdh.
    static void DamChayDai(ThuKiem k)
    {
        KqTg q = Moi(B); DongTg o = DongO(q, "TGB_WS"); double gon = q.B.Mp; int dong = q.Dong.Count;
        k.Dung("TG Ws trống: không lỗi, không nhân, không thêm dòng", q.Loi.Count == 0 && o.Loi == "" && o.GhiChu == "trống: đám cháy gọn, không nhân khói" && q.B.Kdh == 1 && double.IsNaN(q.B.Ws) && DongKdh(q) == null && Dong(q, "16").ThaySo.StartsWith("0,0056·"), o.Loi + o.GhiChu + Dong(q, "16").ThaySo);
        k.Dung("TG Ws trống: bảng in gạch, ô trên trang vẫn trống", PhienThongGio.Bang(q).Hang[q.Dong.IndexOf(o)][2] == "–" && o.O.GiaTri == "", PhienThongGio.Bang(q).Hang[q.Dong.IndexOf(o)][2]);
        q = Moi(B, "TGB_WS", "15", "TGB_CUA1", "20x5x3");              // kdh = (4·15/3)^(2/3) = 20^(2/3)
        DongTg h = DongKdh(q);
        k.Dung("TG Ws 15: thêm đúng một dòng kdh, ngay sau zs", h != null && q.Dong.Count == dong + 1 && q.Dong.IndexOf(h) == q.Dong.IndexOf(Dong(q, "8")) + 1, q.Dong.Count + " / " + dong);
        if (h == null) return;
        k.Chu("TG Ws 15: dòng kdh", h.GiaTri + "|" + h.ThaySo + "|" + h.CanCu, "7,37|(4·15/3)^(2/3)|NFPA 204-2021 mục 9.2.3.4, 9.2.3.5");
        k.So("TG Ws 15: mp gấp 20^(2/3) lần", q.B.Mp / gon, Math.Pow(20, 2.0 / 3), TOL);
        k.Chu("TG Ws 15: dòng mp ghi kdh", Dong(q, "16").GiaTri + "|" + Dong(q, "16").GhiChu + "|" + Dong(q, "16").ThaySo + "|" + Dong(q, "16").CanCu, "622,99|L ≥ zs: mp = kdh·0,0056·Qc·zs/L|7,3681·0,0056·94.500·3/18,7765|NFPA 204-2021 mục 9.2.3.7, 9.2.3.5");
        k.Chu("TG Ws 15: ô nói bề rộng đám cháy", DongO(q, "TGB_WS").GhiChu, "đám cháy dài, hẹp, rộng Af/Ws = 3 m");
        k.Dung("TG Ws 15: số cửa mẫu đang đạt thành thiếu", Dong(q, "24").Muc == MucDat.KhongDat && q.B.AvCan > 250, Dong(q, "24").Cau);
        int buoc = q.So.Buoc.FindIndex(delegate(BuocTinh x) { return x.Ten == h.Ten; });
        k.Dung("TG Ws 15: thuyết minh có bước kdh, đứng trước mp", buoc >= 0 && buoc < q.So.Buoc.FindIndex(delegate(BuocTinh x) { return x.Ten.EndsWith("(mp)"); }), buoc.ToString());
        k.So("TG Ws 15: JSON có Ws", DocJson.So(DocJson.Obj(DocJson.DocChuoi(PhienThongGio.KqJson(q)))["Ws"]), 15, TOL);
        Sua("TGB_WS", ""); q = PhienThongGio.Tinh(B);
        k.Dung("TG xoá trống Ws: về đám cháy gọn", q.B.Mp == gon && DongKdh(q) == null && q.Loi.Count == 0, ThuKiem.In(q.B.Mp));
        q = Moi(B, "TGB_AF", "3", "TGB_ZS", "8", "TGB_WS", "2");
        k.Dung("TG zs = 4Ws: có dòng kdh = 1, không nhân", DongKdh(q) != null && DongKdh(q).GiaTri == "1,00" && DongKdh(q).ThaySo == "8 ≥ 4·2" && q.B.Mp == Moi(B, "TGB_AF", "3", "TGB_ZS", "8").B.Mp, DongKdh(q) == null ? "" : DongKdh(q).ThaySo);
        foreach (string[] c in new string[][] { new string[] { "6,7", "nhỏ hơn √Af = 6,7082 m" }, new string[] { "0", "ngoài miền" }, new string[] { "15x3", "không đọc được" }, new string[] { "15.000", "có phải 15" } })
        {
            q = Moi(B, "TGB_WS", c[0]);
            k.Dung("TG Ws \"" + c[0] + "\": ô sai, chưa tính, không nói là trống", q.B == null && q.Loi.Count == 1 && !DongO(q, "TGB_WS").GhiChu.StartsWith("trống") && DongO(q, "TGB_WS").Loi.Contains(c[1]) && Dong(q, "16").GiaTri == "–", DongO(q, "TGB_WS").Loi);
        }
        DongTg n = Dong(Moi(B, "TGB_AF", "5", "TGB_QM", "500", "TGB_WS", "5"), "16");
        k.Chu("TG Ws 5, L < zs: dòng mp ghi kdh", n.GhiChu + "|" + n.CongThuc + "|" + n.ThaySo + "|" + n.CanCu, "L < zs: cột khói trên ngọn lửa, nhân kdh|L < zs: mp = kdh·0,071·Qc^(1/3)·(zs − zv)^(5/3)·[1 + 0,027·Qc^(2/3)·(zs − zv)^(−5/3)]|3,5422·0,071·1.750^(1/3)·3,6758^(5/3)·[1 + 0,027·1.750^(2/3)·3,6758^(−5/3)]|NFPA 204-2021 mục 9.2.3.6, 9.2.3.5");
        q = Moi(B, "TGB_WS", "6,7082");
        k.Dung("TG Ws gõ đúng số √Af vừa in: nhận", q.B != null && q.Loi.Count == 0, DongO(q, "TGB_WS").Loi);
        q = Moi(B, "TGB_AF", "1,96", "TGB_WS", "1,4");                  // 1,4² của máy hụt 1,96 ở số lẻ cuối
        k.Dung("TG Ws bằng đúng √Af là đọc được", q.Loi.Count == 0, string.Join("; ", q.Loi.ToArray()));
    }

    /// Số mẫu H 11, zs 3: d, hv vẽ đúng tỉ lệ, tới tâm cửa thật H − hv; hv = 0 thì không có kích thước hv.
    static void HinhNfpa(ThuKiem k, double hv)
    {
        HinhPhang h = Moi(B, "TGB_HV", SoVn.VietGon(hv, 2)).Hinh;
        double tam = 11 - hv; string dHv = "hv = " + SoVn.Viet(hv, 2) + " m", loi = "";
        if (!h.Chu.Exists(delegate(ChuPhang t) { return t.Chu == "d = " + SoVn.Viet(tam - 3, 2) + " m"; })) loi += " thiếu chữ d;";
        if (h.Chu.Exists(delegate(ChuPhang t) { return t.Chu.StartsWith("hv"); }) != (hv > 0) || hv > 0 && !h.Chu.Exists(delegate(ChuPhang t) { return t.Chu == dHv; })) loi += " chữ hv;";
        if (!NetKt(h, 3, tam)) loi += " nét d;";
        if (NetKt(h, tam, 11) != (hv > 0)) loi += " nét hv;";
        if (!h.Net.Exists(delegate(NetPhang n) { return n.Lop == "PCCC_TT_TG_TRUC" && Math.Abs(n.Dinh[0][1] - tam) < 1e-9; })) loi += " trục tâm cửa;";
        k.Dung("TG hình NFPA hv = " + SoVn.VietGon(hv, 2) + ": d, hv đúng tỉ lệ", loi == "", loi);
    }
    /// Có nét kích thước đứng từ v1 tới v2 (thừa 0,4 cao chữ mỗi đầu).
    static bool NetKt(HinhPhang h, double v1, double v2)
    {
        double e = 0.4 * h.Chu[0].Cao;
        return h.Net.Exists(delegate(NetPhang n) { return n.Lop == "PCCC_TT_TG_KT" && n.Dinh[0][0] == n.Dinh[1][0] && Math.Abs(n.Dinh[0][1] - v1 + e) < 1e-9 && Math.Abs(n.Dinh[1][1] - v2 - e) < 1e-9; });
    }

    static void ChonVung(ThuKiem k)
    {
        VeMacDinh();
        Sua("TGA_H", "5"); Sua("TGB_H", "12");
        PhienThongGio.Cach = A; PhienThongGio.DatVung(@"C:\a\mot.dwg", "Sảnh A", 123.456);
        k.Dung("TG chọn vùng: tên, diện tích, giữ ô khác", O("TGA_S").GiaTri == "123,46" && O("TGA_S").Nguon == NguonSo.BanVe && O("TGA_TEN").GiaTri == "Sảnh A" && O("TGA_H").GiaTri == "5" && O("TGB_S").GiaTri == "3.600" && PhienThongGio.LuuY.Count == 0);
        KqTg q = PhienThongGio.Tinh(A);
        k.Dung("TG vùng đo trên bản vẽ không phải số mẫu", DongO(q, "TGA_S").GhiChu == "đo trên bản vẽ" && q.Ten == "Sảnh A" && q.So.CheDo == "Theo bản vẽ");
        PhienThongGio.Cach = B; PhienThongGio.DatVung(@"c:\A\MOT.dwg", "Xưởng", 1500);
        k.Dung("TG chọn vùng cho thẻ NFPA, cùng bản vẽ", O("TGB_S").GiaTri == "1.500" && O("TGB_TEN").GiaTri == "Xưởng" && O("TGA_TEN").GiaTri == "Sảnh A" && O("TGB_H").GiaTri == "12");
        Sua("TGB_S", "1.400"); PhienThongGio.DatVung(@"C:\a\mot.dwg", "", 1500);
        k.Dung("TG số gõ tay bị thay thì báo; vùng không tên giữ tên cũ", PhienThongGio.LuuY.Count == 1 && PhienThongGio.LuuY[0].Contains("1.400") && O("TGB_TEN").GiaTri == "Xưởng", string.Join("; ", PhienThongGio.LuuY.ToArray()));
        k.Dung("TG nhận ra bản vẽ khác", PhienThongGio.KhacBanVe(@"C:\a\hai.dwg") && !PhienThongGio.KhacBanVe(@"C:\A\mot.dwg"));
        PhienThongGio.DatVung(@"C:\a\hai.dwg", "Kho", 900);
        k.Dung("TG bản vẽ khác: mọi ô về mặc định, có báo", O("TGA_H").GiaTri == "4,4" && O("TGA_TEN").GiaTri == "Sảnh thông tầng" && O("TGB_H").GiaTri == "11" && O("TGB_S").GiaTri == "900" && PhienThongGio.LuuY.Count == 1 && PhienThongGio.LuuY[0].Contains("mot.dwg"), string.Join("; ", PhienThongGio.LuuY.ToArray()));
    }

    static void Xuat(ThuKiem k)
    {
        string tam = Path.Combine(Path.GetTempPath(), "tg15_" + Guid.NewGuid().ToString("N").Substring(0, 8));
        PhienThongGio.ThuMucKq = tam;
        try
        {
            KqTg q = Moi(A, "TGA_H", "5");
            BangKq b = PhienThongGio.Bang(q);
            k.Dung("TG bảng: đủ dòng, 5 cột, dòng nhóm trải ngang", b.Hang.Count == q.Dong.Count && b.Cot.Length == 5 && b.Hang[0].Length == 2 && b.Hang[1].Length == 5 && b.Ten.Contains("BẰNG ÁP SUẤT") && b.Ten.EndsWith(q.Ten), b.Ten);
            k.Chu("TG bảng: ghi chú, câu kiểm hai dòng", b.Hang[q.Dong.IndexOf(Dong(q, "19"))][4], "V1 = √(2·P1/ρ0); Q1tt/A1 = Cd·V1\n" + Dong(q, "19").Cau);
            string f = PhienThongGio.GhiThuyetMinh(q), h = File.ReadAllText(f);
            k.Dung("TG thuyết minh ghi đúng thư mục", f.StartsWith(tam) && Path.GetFileName(f).StartsWith("THONG_GIO_AP_SUAT_"), f);
            k.Chua("TG thuyết minh kể ô số mẫu", h, "Còn 5 ô đang là số mẫu, chưa sửa theo công trình: Cửa bù khí: số × rộng × cao;");
            k.Dung("TG thuyết minh A: có căn cứ, lưu ý chưa xét, không có câu NFPA", h.Contains("Phụ lục — Căn cứ") && h.Contains("Chưa xét: gió") && !h.Contains(PhienThongGio.LUU_Y_NFPA));
            Dictionary<string, object> j = DocJson.Obj(DocJson.DocChuoi(PhienThongGio.KqJson(q)));
            k.Dung("TG JSON một dòng, có số", PhienThongGio.KqJson(q).IndexOf('\n') < 0 && Math.Abs(DocJson.So(j["Q2"]) - q.A.Q2) < 1e-6 && DocJson.Chu(j["ket_luan"]) == q.KetLuan.ToString());
            q = Moi(B);
            h = File.ReadAllText(PhienThongGio.GhiThuyetMinh(q));
            k.Dung("TG thuyết minh B: ghi chú việc phải kiểm riêng, căn cứ trỏ trang", h.Contains("rèm chặn khói") && h.Contains("trang PDF 31") && !h.Contains("CHƯA CÓ NGUYÊN VĂN"));
            string h5 = File.ReadAllText(PhienThongGio.GhiThuyetMinh(Moi(B, "TGB_WS", "15")));
            k.Dung("TG thuyết minh đám cháy dài có số thay vào; Ws trống thì không nằm trong số liệu vào", h5.Contains("(4·15/3)^(2/3)") && h5.Contains("TGB_WS") && !h.Contains("TGB_WS"));
            k.Dung("TG thuyết minh B in câu NFPA ở đầu", h.IndexOf(PhienThongGio.LUU_Y_NFPA) > 0 && h.IndexOf(PhienThongGio.LUU_Y_NFPA) < h.IndexOf("id=\"so-lieu-vao\""));
        }
        finally { PhienThongGio.ThuMucKq = null; if (Directory.Exists(tam)) Directory.Delete(tam, true); }
    }

    static void TriThuc(ThuKiem k)
    {
        VeMacDinh();
        string f = TimDuLieu.FileTriThuc(PhienThongGio.TRI_THUC);
        if (!k.Dung("TG-MD có " + PhienThongGio.TRI_THUC, f != null)) return;
        string md = File.ReadAllText(f, System.Text.Encoding.UTF8), html = MdHtml.DoiThan(md);
        k.Chua("TG-MD in câu phạm vi NFPA 204", md, PhienThongGio.LUU_Y_NFPA);
        List<string> thieu = new List<string>();
        foreach (KeyValuePair<string, object> p in DocJson.Obj(DocJson.Obj(DocJson.Doc(TimDuLieu.FileDuLieu(PhienThongGio.DU_LIEU)))["hang_so"]))
            if (p.Key.StartsWith("nf_") && (!DocJson.Chu(DocJson.Obj(p.Value)["nguon"]).Contains("trang PDF ") || DocJson.Chu(DocJson.Obj(p.Value)["nguyen_van"]).Contains("CHƯA CÓ"))) thieu.Add(p.Key);
        k.Dung("TG trị số NFPA 204 đều có số trang, nguyên văn", thieu.Count == 0, string.Join(", ", thieu.ToArray()));
        List<string> loi = new List<string>();
        for (int c = A; c <= B; c++)
            foreach (ThamSo t in PhienThongGio.Ts(c))
            {
                int i = md.IndexOf("| `" + t.Ma + "` |", StringComparison.Ordinal);
                if (i < 0 || !html.Contains("id=\"" + t.Neo() + "\"")) { loi.Add(t.Ma + " không có dòng"); continue; }
                string[] o = md.Substring(i, md.IndexOf('\n', i) - i).Split('|');
                if (o[6].Trim() != t.GiaTriMacDinh) loi.Add(t.Ma + " mặc định " + o[6].Trim() + " khác mã " + t.GiaTriMacDinh);
            }
        k.Dung("TG-MD mọi ô có dòng ở mục 3, mặc định khớp mã", loi.Count == 0, string.Join("; ", loi.ToArray()));
    }
}
