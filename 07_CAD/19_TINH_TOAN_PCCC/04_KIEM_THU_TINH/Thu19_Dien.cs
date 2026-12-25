// Thu19_Dien.cs — phép tính 19 (sụt áp, thiết bị đóng cắt): bảng trị số, công thức, chín lộ của bảng mẫu gõ đủ và gõ tối thiểu, ngắn mạch, bơm 3 pha, N và PE,
// cây lộ sai, thiếu số liệu, quét lại, file tri thức. Đáp số tính tay ghi phép tính ngay ở ca. Sai số so: 2 số lẻ như bảng mẫu in ra (0,005).
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.Dien;

public class Thu19_Dien
{
    public static void Chay(ThuKiem k)
    {
        k.NguyenVan("DN-JSON", DocJson.Doc(TimDuLieu.FileDuLieu(PhienDien.DU_LIEU)), 14);
        k.CoMien("DN-O", PhienDien.TaoMacDinh());
        Bang(k);
        BangMauDu(k);
        BangMauToiThieu(k);
        NganMach(k);
        Bom(k);
        TuCapBom(k);
        TrungTinhPe(k);
        TungPhepKiem(k);
        CaySai(k);
        ThieuSoLieu(k);
        QuetLai(k);
        TriThuc(k);
        CachXep(k);
        TuGop(k);
        LoiCu(k);
        DoiChung(k);
        ChonDat(k);
        BomNhuCau(k);
        PeDiHo(k);
        KhungLoi(k);
        DoiTenTu(k);
        LoiSoat(k);
        LoiPhien(k);
        LoiIn(k);
        Dot4(k);
        k.Dung("DN-4D câu báo, phép kiểm, thuyết minh không nêu mã DN_…", coMa.Count == 0, coMa.Count + ": " + string.Join(" || ", coMa.GetRange(0, Math.Min(6, coMa.Count)).ToArray()));
    }

    // ----- dụng cụ -----
    /// L("TTBC", "TU", "TĐ-UT", "P", "0,093")
    static LoDien L(string den, params string[] o)
    {
        LoDien l = new LoDien(); l["DEN"] = den;
        for (int i = 0; i + 1 < o.Length; i += 2) l[o[i]] = o[i + 1];
        return l;
    }
    static void Dat(List<ThamSo> ts, string ma, string v) { ThamSo t = PhienDien.Tim(ts, ma); t.GiaTri = v; t.Nguon = NguonSo.Nhap; }
    static List<ThamSo> Ts(params string[] o) { List<ThamSo> ts = PhienDien.TaoMacDinh(); for (int i = 0; i + 1 < o.Length; i += 2) Dat(ts, o[i], o[i + 1]); return ts; }
    static KqDien Tinh(List<LoDien> lo, params string[] ts) { KqDien q = PhienDien.Tinh(lo, Ts(ts), "thu.dwg"); GomMa(q); return q; }
    static readonly List<string> coMa = new List<string>(); // câu cho người dùng còn nêu mã DN_…, gom từ mọi ca
    static void GomMa(KqDien q)
    {
        List<string> c = new List<string>(q.Loi); c.AddRange(q.Thieu); c.AddRange(q.GhiChuBang);
        foreach (LoDien l in q.Lo) { c.AddRange(l.Kq.KhongDat); c.AddRange(l.Kq.CanhBao); c.AddRange(l.Kq.Thieu); }
        if (q.So != null)
        {
            c.AddRange(q.So.GhiChu);
            foreach (PhepKiem p in q.So.Kiem) c.AddRange(new string[] { p.Ten, p.DieuKien, p.GiaTri, p.GhiChu, p.CanCu });
            foreach (BuocTinh b in q.So.Buoc) c.AddRange(new string[] { b.Ten, b.CongThuc, b.KyHieu, b.ThaySo, b.KetQua, b.CanCu });
        }
        foreach (string x in c) if (x != null && x.Contains("DN_") && !coMa.Contains(x)) coMa.Add(x);
    }
    static KqDien Mot(LoDien l, params string[] ts) { return Tinh(new List<LoDien>(new LoDien[] { l }), ts); }
    /// Bảng mẫu ghép Icp của cáp trong ống (B2) với hệ số nhóm của thang cáp: phải gõ rõ hai ô.
    static KqDien TinhMau(List<LoDien> lo, params string[] ts) { List<string> o = new List<string>(new string[] { "DN_CACH", "B2", "DN_NHOM", "THANG" }); o.AddRange(ts); return Tinh(lo, o.ToArray()); }
    static List<LoDien> Ds(params LoDien[] l) { return new List<LoDien>(l); }
    static string GhiChu(KqDien q) { return q.So == null ? "" : string.Join(" | ", q.So.GhiChu.ToArray()); }
    static LoDien Tim(KqDien q, string den) { return q.Lo.Find(delegate(LoDien l) { return l["DEN"] == den; }); }
    static PhepKiem Kiem(KqDien q, string ten) { return q.So == null ? null : q.So.Kiem.Find(delegate(PhepKiem p) { return p.Ten == ten; }); }
    static string Gc(KqDien q, string ten) { PhepKiem p = Kiem(q, ten); return p == null ? "" : p.GhiChu; }
    static string Muc(KqDien q, string ten) { PhepKiem p = Kiem(q, ten); return p == null ? "(không có)" : p.Muc.ToString(); }
    static string Loi(KqDien q) { return string.Join(" | ", q.Loi.ToArray()); }
    static string Thieu(KqDien q) { return string.Join(" | ", q.Thieu.ToArray()); }
    static string Chon(LoDien l, string cot) { List<string> r = new List<string>(); foreach (string m in cot.Split(' ')) r.Add(l.Dung(m)); return string.Join(" ", r.ToArray()); }

    /// Chín lộ của bảng mẫu; du = false: chỉ TU, DEN, P (lộ TĐ-UT để trống P), L.
    static List<LoDien> Mau(bool du)
    {
        // DEN, TU, P, L, AT, S
        string[] d = { "TĐ-UT;Tủ điện tổng;0,507;200;16;4", "TTBC;TĐ-UT;0,093;50;10;2,5", "TTDKXF 1;TĐ-UT;0,062;50;10;2,5", "TTDKXF 2;TĐ-UT;0,066;50;10;2,5", "TTDKXF 3;TĐ-UT;0,063;50;10;2,5",
            "TTDKXF 4;TĐ-UT;0,062;50;10;2,5", "TGDKV;TĐ-UT;0,11;50;10;2,5", "EX;TĐ-UT;0,051;250;10;1,5", "EM;TĐ-KUT;0,24;250;10;1,5" };
        List<LoDien> r = new List<LoDien>();
        foreach (string s in d)
        {
            string[] o = s.Split(';');
            LoDien l = L(o[0], "TU", o[1], "L", o[3]);
            if (du || o[0] != "TĐ-UT") l["P"] = o[2];
            if (du)
            {
                string[] c = { "PHA", "1", "KC", "100", "COS", "0,8", "TB", "MCB", "CUC", "2", "AF", "32", "AT", o[4], "CAP", "CXV-Fr", "LOI", "2C", "S", o[5], "N", o[5], "PE", o[5], "CACH", "B2" };
                for (int i = 0; i < c.Length; i += 2) l[c[i]] = c[i + 1];
            }
            r.Add(l);
        }
        return r;
    }

    // ----- ca -----
    static void Bang(ThuKiem k)
    {
        double[] s = BangDien.CoDay();
        List<string> sai = new List<string>();
        int dem = 0;
        foreach (string cach in new string[] { "B1", "B2", "C", "E", "F", "D" })
            foreach (string cd in new string[] { "XLPE", "PVC" })
                foreach (int ruot in new int[] { 2, 3 })
                {
                    double truoc = 0;
                    foreach (double c in s)
                    {
                        double i = BangDien.Icp(cach, cd, ruot, c);
                        if (double.IsNaN(i)) continue;
                        dem++;
                        if (!(i > truoc)) sai.Add(cach + cd + ruot + " không tăng ở " + c);
                        if (ruot == 3 && !(i < BangDien.Icp(cach, cd, 2, c))) sai.Add(cach + cd + " 3 ruột không nhỏ hơn 2 ruột ở " + c);
                        if (cd == "PVC" && !(i < BangDien.Icp(cach, "XLPE", ruot, c))) sai.Add(cach + ruot + " PVC không nhỏ hơn XLPE ở " + c);
                        truoc = i;
                    }
                }
        k.Dung("DN-B dòng cho phép tăng theo tiết diện, 3 ruột < 2 ruột, PVC < XLPE", sai.Count == 0, string.Join("; ", sai.ToArray()));
        k.Dung("DN-B đủ số trị: B1, B2 12 cỡ, C, E, D 16 cỡ, F 10 cỡ, mỗi cách 4 dãy", dem == 4 * (2 * 12 + 3 * 16 + 10), dem.ToString());
        k.So("DN-B B2 XLPE 2 ruột 4 mm² = 40 (bảng mẫu)", BangDien.Icp("B2", "XLPE", 2, 4), 40, 0);
        k.So("DN-B B2 XLPE 3 ruột 120 mm² = 268", BangDien.Icp("B2", "XLPE", 3, 120), 268, 0);
        k.So("DN-B F bắt đầu từ 25 mm²: XLPE 3 ruột 135", BangDien.Icp("F", "XLPE", 3, 25), 135, 0);
        k.So("DN-B E PVC 3 ruột 2,5 mm² = 25", BangDien.Icp("E", "PVC", 3, 2.5), 25, 0);
        k.So("DN-B D XLPE 3 ruột 300 mm² = 396", BangDien.Icp("D", "XLPE", 3, 300), 396, 0);
        k.Dung("DN-B cỡ ngoài bảng ⇒ NaN", double.IsNaN(BangDien.Icp("B2", "XLPE", 2, 150)) && double.IsNaN(BangDien.Icp("F", "XLPE", 2, 16)) && double.IsNaN(BangDien.Icp("C", "XLPE", 2, 3)) && double.IsNaN(BangDien.R20(3)));
        for (int i = 1; i < s.Length; i++) if (!(BangDien.R20(s[i]) < BangDien.R20(s[i - 1]))) k.Loi("DN-B r20 giảm theo tiết diện", s[i].ToString());
        k.So("DN-B r20 của 1,5 mm² = 12,1", BangDien.R20(1.5), 12.1, 0);
        k.So("DN-B r20 của 300 mm² = 0,0601", BangDien.R20(300), 0.0601, 0);
        string[] nhom = { "THANG", "MANG", "TUONG", "BO" }; double[] k8 = { 0.78, 0.72, 0.71, 0.52 };
        for (int i = 0; i < 4; i++) k.So("DN-B K5 " + nhom[i] + " 8 mạch", BangDien.KNhom(nhom[i], 8), k8[i], 0);
        k.So("DN-B K5 THANG 30 mạch giữ trị của 9", BangDien.KNhom("THANG", 30), 0.78, 0);
        k.So("DN-B K5 BO 10 mạch lấy cột 12", BangDien.KNhom("BO", 10), 0.45, 0);
        k.Dung("DN-B K5 BO trên 20 mạch: ngoài bảng; RIENG = 1", double.IsNaN(BangDien.KNhom("BO", 21)) && BangDien.KNhom("RIENG", 50) == 1);
        k.So("DN-B K6 XLPE 40 °C", BangDien.KNhiet("XLPE", 40), 0.91, 0);
        k.So("DN-B K6 PVC 40 °C", BangDien.KNhiet("PVC", 40), 0.87, 0);
        k.So("DN-B K6 30 °C = 1", BangDien.KNhiet("XLPE", 30), 1, 0);
        k.So("DN-B K6 32 °C lấy cột 35", BangDien.KNhiet("XLPE", 32), 0.96, 0);
        k.So("DN-B K6 XLPE 80 °C, cột cuối", BangDien.KNhiet("XLPE", 80), 0.41, 0);
        k.Dung("DN-B K6 PVC 65 °C: ngoài bảng", double.IsNaN(BangDien.KNhiet("PVC", 65)));
        k.Dung("DN-B uk theo công suất", BangDien.Uk(630) == 4 && BangDien.Uk(1000) == 5 && BangDien.Uk(2500) == 6 && BangDien.Uk(4000) == 7);
        k.So("DN-B x 16 mm²", TinhDien.XCap(16), 0.1, 0);
        k.So("DN-B x 25 mm²", TinhDien.XCap(25), 0.08, 0);
        k.So("DN-B r nóng XLPE = 1,28·r20", TinhDien.RNong(4.61, 90), 4.61 * 1.28, 1e-12);
        k.So("DN-B r nóng PVC 70 °C = 1,2·r20", TinhDien.RNong(4.61, 70), 5.532, 1e-12);
        k.So("DN-B kpar 2 cáp = 2, 4 cáp = 3", TinhDien.KPar(2) + TinhDien.KPar(4), 5, 0);
        k.So("DN-B ksec 150 mm²", BangDien.KSec(150), 0.85, 0);
        k.So("DN-B ngưỡng cắt từ MCCB 1,2·10·AT", TinhDien.NguongTu("MCCB", "C", 100), 1200, 1e-12);
        k.So("DN-B MCCB 16 A: từ cố định 500 A, chắc chắn cắt ở 1,2·500", TinhDien.NguongTu("MCCB", "C", 16), 600, 1e-12);
        k.So("DN-B ACB không có mức 500 A: 12·AT", TinhDien.NguongTu("ACB", "C", 16), 192, 1e-12);
        k.So("DN-B K1 25 °C XLPE = 0,96 (bảng mẫu)", BangDien.KNhietDat("XLPE", 25), 0.96, 0);
        k.So("DN-B K1 25 °C PVC", BangDien.KNhietDat("PVC", 25), 0.95, 0);
        k.So("DN-B K1 20 °C = 1 (bảng gốc 20 °C)", BangDien.KNhietDat("XLPE", 20), 1, 0);
        k.So("DN-B K1 22 °C lấy cột 25; 12 °C lấy cột 15", BangDien.KNhietDat("XLPE", 22) + BangDien.KNhietDat("PVC", 12), 0.96 + 1.05, 1e-12);
        k.So("DN-B K1 80 °C XLPE, cột cuối", BangDien.KNhietDat("XLPE", 80), 0.38, 0);
        k.Dung("DN-B K1 PVC 65 °C: ngoài bảng", double.IsNaN(BangDien.KNhietDat("PVC", 65)));
        k.So("DN-B ngưỡng cắt từ dưới MCCB 8·AT", TinhDien.NguongTuDuoi("MCCB", "C", 100), 800, 1e-12);
        k.Dung("DN-B tên tủ viết khác nhau vẫn là một", BangDien.KhoaTen("TĐ-UT") == "TDUT" && BangDien.KhoaTen("td ut") == "TDUT");
        k.Dung("DN-B tủ nguồn", BangDien.LaNguon("TBA", "X") && BangDien.LaNguon(BangDien.KhoaTen("Trạm biến áp 2500 kVA"), "X") && BangDien.LaNguon("X", "x") && !BangDien.LaNguon("TDKUT", "Tủ điện tổng"));
    }

    /// Số của bảng mẫu: Idm, Itt, Icp, Icp·K, ΔU V, ΔU %, cộng dồn %. Tính tay từ công thức gốc (Idm = P·1000/176; r = 1,28·r20; x = 0,1).
    static void SoMau(ThuKiem k, string ca, KqDien q)
    {
        string[] mong = { "TĐ-UT 2,88 3,46 40 28,39 5,51 2,50 2,50", "TTBC 0,53 0,63 30 21,29 0,40 0,18 2,69", "TTDKXF_1 0,35 0,42 30 21,29 0,27 0,12 2,63", "TTDKXF_2 0,38 0,45 30 21,29 0,29 0,13 2,63",
            "TTDKXF_3 0,36 0,43 30 21,29 0,27 0,12 2,63", "TTDKXF_4 0,35 0,42 30 21,29 0,27 0,12 2,63", "TGDKV 0,63 0,75 30 21,29 0,48 0,22 2,72", "EX 0,29 0,35 22 15,62 1,80 0,82 3,32", "EM 1,36 1,64 22 15,62 8,49 3,86 3,86" };
        k.Dung(ca + " không lỗi, không thiếu, đủ 9 lộ", q.Loi.Count == 0 && q.Thieu.Count == 0 && q.Lo.Count == 9, Loi(q) + Thieu(q));
        for (int i = 0; i < 9 && i < q.Lo.Count; i++)
        {
            KqLo r = q.Lo[i].Kq;
            List<string> s = new List<string>(); s.Add(q.Lo[i]["DEN"].Replace(' ', '_'));
            foreach (double x in new double[] { r.Idm, r.Itt }) s.Add(SoVn.Viet(x, 2));
            s.Add(SoVn.Viet(r.Icp, 0));
            foreach (double x in new double[] { r.IcpK, r.DuV, r.DuPt, r.CongDon }) s.Add(SoVn.Viet(x, 2));
            k.Chu(ca + " " + q.Lo[i]["DEN"], string.Join(" ", s.ToArray()), mong[i]);
        }
    }

    static void BangMauDu(ThuKiem k)
    {
        KqDien q = TinhMau(Mau(true));
        SoMau(k, "DN-M gõ đủ", q);
        k.So("DN-M K = 0,78·0,91 = 0,7098", q.Lo[0].Kq.K, 0.7098, 1e-12);
        k.SoTuyetDoi("DN-M ΔU lộ TĐ-UT = 2·2,88068·0,2·(5,9008·0,8 + 0,1·0,6)", q.Lo[0].Kq.DuV, 5.508601, 1e-6);
        k.SoTuyetDoi("DN-M ΔU lộ EM", q.Lo[8].Kq.DuV, 8.488909, 1e-6);
        List<string> may = new List<string>(q.Lo[0].Kq.DeXuat.Keys); may.Sort(string.CompareOrdinal);
        k.Chu("DN-M gõ đủ: máy chỉ điền các ô không có trong bảng mẫu", string.Join(" ", may.ToArray()), "ETA LOAI SOI VT");
        k.Chu("DN-M dòng điện ĐẠT", Muc(q, PhienDien.KT_DONG), "Dat");
        k.Chu("DN-M dòng cho phép ĐẠT", Muc(q, PhienDien.KT_CAP), "Dat");
        k.Chu("DN-M sụt áp ĐẠT", Muc(q, PhienDien.KT_SUT_AP), "Dat");
        k.Chua("DN-M sụt áp bất lợi nhất là EM", Kiem(q, PhienDien.KT_SUT_AP).GiaTri, "EM: 3,86 %");
        PhepKiem p = Kiem(q, PhienDien.KT_PHIA_TREN);
        k.Dung("DN-M EM: tủ TĐ-KUT chưa có lộ cấp ⇒ cảnh báo, chỉ nêu EM", p.Muc == MucDat.CanhBao && p.GhiChu.StartsWith("Cảnh báo: EM. ") && !q.Lo[8].Kq.DuPhiaTren && q.Lo[7].Kq.DuPhiaTren, p.GhiChu);
        k.Chu("DN-M chưa biết máy biến áp ⇒ cảnh báo chưa kiểm khả năng cắt", Muc(q, PhienDien.KT_CAT) + Gc(q, PhienDien.KT_CAT).Substring(0, 9), "CanhBaoChưa kiểm");
        k.Chu("DN-M cáp CXV-Fr là chống cháy", Muc(q, PhienDien.KT_CAP_CHAY), "Dat");
        k.Chu("DN-M AT 16 > 10 ⇒ chọn lọc", Muc(q, PhienDien.KT_CHON_LOC), "Dat");
        k.Chu("DN-M tiết diện, N, PE", Muc(q, PhienDien.KT_TIET_DIEN) + Muc(q, PhienDien.KT_TRUNG_TINH), "DatDat");
        k.Dung("DN-M PE 1,5 mm² của EX, EM đủ Bảng 2 nhưng dưới 2,5 ⇒ cảnh báo, chỉ hai lộ đó", Muc(q, PhienDien.KT_PE) == "CanhBao" && Gc(q, PhienDien.KT_PE).StartsWith("Cảnh báo: EX, EM. ") && Gc(q, PhienDien.KT_PE).Contains("chung ống"), Gc(q, PhienDien.KT_PE));
        k.Dung("DN-M B2 đi với THANG ⇒ cảnh báo cách xếp ở cả 9 lộ, ghi cách xếp đã dùng", Muc(q, PhienDien.KT_XEP) == "CanhBao" && Gc(q, PhienDien.KT_XEP).Split(',').Length >= 9 && q.Lo.TrueForAll(delegate(LoDien l) { return l.Kq.Nhom == "THANG"; }), Muc(q, PhienDien.KT_XEP));
        k.Chua("DN-M nhắc năng lượng nhiệt cho qua chưa kiểm", GhiChu(q), "năng lượng nhiệt cho qua (QCVN 12:2014/BXD 2.6.5.4 b, c)");
        k.Dung("DN-M TĐ-UT 4 mm² đạt khi không đi trục đứng", Gc(q, PhienDien.KT_TIET_DIEN).Contains("TĐ-UT") && Gc(q, PhienDien.KT_TIET_DIEN).Contains("trục đứng"), Gc(q, PhienDien.KT_TIET_DIEN));
        k.Chu("DN-M P lộ tổng 0,507 = tổng các lộ", Muc(q, PhienDien.KT_TONG_P), "Dat");
        k.Chu("DN-M không có động cơ ⇒ không kiểm khởi động", Muc(q, PhienDien.KT_KHOI_DONG), "(không có)");
        k.Dung("DN-M thuyết minh có bước tính và hai bảng", q.So.Buoc.Count > 0 && q.So.Bang.Count == 2, q.So.Buoc.Count + " bước, " + q.So.Bang.Count + " bảng");
        string tm = Path.Combine(Path.GetTempPath(), "tkpccc_dn_" + Guid.NewGuid().ToString("N"));
        string html = File.ReadAllText(PhienDien.GhiThuyetMinh(q, tm)); Directory.Delete(tm, true);
        k.Dung("DN-M ghi được thuyết minh, có số 5,51 V và căn cứ mục 9", html.Contains("5,51") && html.Contains("2.1.7"));
        string j = PhienDien.KqJson(q);
        k.Dung("DN-M dòng JSON", j.Contains("\"den\":\"TĐ-UT\"") && j.Contains("\"du_v\":5.5086") && j.Contains("\"ket_luan\":\"CanhBao\"") && j.Contains("\"sba_kva\":null"), j);
    }

    static void BangMauToiThieu(ThuKiem k)
    {
        KqDien q = TinhMau(Mau(false));
        SoMau(k, "DN-T gõ tối thiểu", q);
        string cot = "TB AF AT CUC LOI S N PE SOI CACH LOAI PHA";
        k.Chu("DN-T TĐ-UT: máy chọn", Chon(Tim(q, "TĐ-UT"), cot), "MCB 32 16 2 2C 4 4 4 1 B2 TU 1");
        k.Chu("DN-T TTBC: máy chọn", Chon(Tim(q, "TTBC"), cot), "MCB 32 10 2 2C 2,5 2,5 2,5 1 B2 DIEU_KHIEN 1");
        k.Chu("DN-T EX: máy chọn", Chon(Tim(q, "EX"), cot), "MCB 32 10 2 2C 1,5 1,5 2,5 1 B2 DEN 1");
        k.Chu("DN-T EM: máy chọn", Chon(Tim(q, "EM"), cot), "MCB 32 10 2 2C 1,5 1,5 2,5 1 B2 DEN 1");
        k.Chu("DN-T P lộ tổng = tổng các lộ nhận", Tim(q, "TĐ-UT").Dung("P"), "0,507");
        k.Chu("DN-T ô người dùng để trống vẫn trống", Tim(q, "TĐ-UT")["P"] + Tim(q, "TĐ-UT")["S"], "");
        List<LoDien> lo = Mau(false); lo[7]["P"] = "0,3"; lo[0]["P"] = "0,507";
        k.Chu("DN-T EX 0,3 kW 250 m: 1,5 mm² 2,5 + 4,82 % quá 5 %, máy lên 4 mm² (2,5 + 1,85 = 4,35 %; 2,5 mm²: 5,47 %)", Tim(Tinh(lo), "EX").Dung("S"), "4");
        // mặc định: cáp nhiều ruột trên thang (E), 9 mạch THANG 0,78 · 0,91
        q = Tinh(Mau(false));
        double[] icp = { 49, 36, 36, 36, 36, 36, 36, 26, 26 };
        for (int i = 0; i < 9; i++) k.Dung("DN-T mặc định E + THANG: Icp, K của " + q.Lo[i]["DEN"], q.Lo[i].Kq.Icp == icp[i] && Math.Abs(q.Lo[i].Kq.IcpK - icp[i] * 0.7098) < 1e-9 && q.Lo[i].Kq.Nhom == "THANG", q.Lo[i].Kq.Icp + " " + q.Lo[i].Kq.IcpK);
        k.Chu("DN-T mặc định: dây, thiết bị như bảng mẫu", Chon(Tim(q, "TĐ-UT"), "AT S") + " " + Chon(Tim(q, "TTBC"), "AT S") + " " + Chon(Tim(q, "EX"), "AT S"), "16 4 10 2,5 10 1,5");
        k.Chu("DN-T mặc định: cách xếp hợp, dòng, sụt áp ĐẠT", Muc(q, PhienDien.KT_XEP) + Muc(q, PhienDien.KT_CAP) + Muc(q, PhienDien.KT_SUT_AP) + Muc(q, PhienDien.KT_PE), "DatDatDatDat");
        LoDien d = L("Tủ quạt hút khói sự cố", "P", "1", "L", "10");
        Mot(d);
        k.Chu("DN-T quạt sự cố là động cơ, không phải đèn", d.Dung("LOAI"), "DONG_CO");
        d = L("AT", "TEN", "Loa thông báo sự cố", "P", "1", "L", "10"); Mot(d);
        k.Chu("DN-T loa sự cố không phải đèn", d.Dung("LOAI"), "DIEU_KHIEN");
        d = L("CS1", "TEN", "ĐÈN SỰ CỐ TẦNG 1", "P", "1", "L", "10"); Mot(d);
        k.Chu("DN-T đèn viết hoa", d.Dung("LOAI"), "DEN");
        d = L("Tủ chiếu sáng tầng 1", "P", "1", "L", "10"); Mot(d);
        k.Chu("DN-T tủ chiếu sáng chưa có lộ con không phải mạch đèn 1,5 mm²", d.Dung("LOAI"), "DIEU_KHIEN");
        d = L("T1", "TEN", "Cáp đến tủ", "P", "1", "L", "10"); Mot(d);
        k.Chu("DN-T chữ \"đến\" không phải đèn", d.Dung("LOAI"), "DIEU_KHIEN");
    }

    static void NganMach(ThuKiem k)
    {
        List<LoDien> lo = Mau(true); foreach (LoDien l in lo) l["ICU"] = "16";
        KqDien q = Tinh(lo, "DN_SBA", "2500");
        k.So("DN-N uk tra bảng", q.Uk, 6, 0);
        // Xba = 0,06·399²/2.500.000 = 3,8208 mΩ; 399/√3/Xba
        k.SoTuyetDoi("DN-N Ik nguồn = 60 291 A", q.IkNguon, 60291, 1);
        KqLo ut = Tim(q, "TĐ-UT").Kq, bc = Tim(q, "TTBC").Kq;
        k.SoTuyetDoi("DN-N Ik ở TĐ-UT = 230,36/√(1,844² + 0,04382²) = 124,9 A", ut.IkCuoi, 124.89, 0.01);
        k.SoTuyetDoi("DN-N Ik cuối TTBC = 230,36/√(2,585² + 0,05382²) = 89,1 A", bc.IkCuoi, 89.096, 0.01);
        k.Dung("DN-N đầu lộ con = cuối lộ cấp, đầu lộ tổng = nguồn", bc.IkDau == ut.IkCuoi && ut.IkDau == q.IkNguon);
        PhepKiem p = Kiem(q, PhienDien.KT_CAT);
        k.Dung("DN-N MCB 16 kA ở đầu lộ TĐ-UT < 60,3 kA ⇒ KHÔNG ĐẠT, chỉ lộ đó", p.Muc == MucDat.KhongDat && p.GhiChu.StartsWith("Không đạt: TĐ-UT. Cảnh báo: EM.") && ut.KhongDat.Count == 1, p.GiaTri + p.GhiChu);
        double[] mong = { 65.19, 46.56, 15.04, 19.56 }; string[] den = { "TĐ-UT", "TTBC", "EX", "EM" };
        for (int i = 0; i < 4; i++) k.SoTuyetDoi("DN-N Ik nhỏ nhất " + den[i], Tim(q, den[i]).Kq.IkMin, mong[i], 0.005); // 0,8·220/(0,027·Σ(L/S + L/N)): Σ = 100; 140; 433,3; 333,3
        k.So("DN-N ngưỡng C10 = 100 A", bc.NguongTu, 100, 0);
        k.Chu("DN-N cuối dây dưới ngưỡng ⇒ cảnh báo", Muc(q, PhienDien.KT_CUOI_DAY), "CanhBao");
        k.Dung("DN-N EM chưa nối nguồn: không bịa Ik", double.IsNaN(Tim(q, "EM").Kq.IkDau) && Tim(q, "EM").Kq.CanhBao.Contains("chưa kiểm khả năng cắt: chưa nối tới nguồn"));
        lo[0]["VT"] = "CUOI"; lo.RemoveAt(8);
        q = Tinh(lo, "DN_SBA", "2500");
        k.Chu("DN-N thiết bị đặt cuối dây (trong TĐ-UT): khả năng cắt ĐẠT, cảnh báo chỗ đặt", Muc(q, PhienDien.KT_CAT) + Muc(q, PhienDien.KT_VI_TRI), "DatCanhBao");
        lo[0]["ICU"] = ""; lo[0]["VT"] = "";
        q = Tinh(lo, "DN_SBA", "2500");
        k.Dung("DN-N gõ MCB mà cần 65 kA: MCB chỉ tới 25 kA ⇒ cảnh báo, không ĐẠT", lo[0].Dung("ICU") == "65" && Muc(q, PhienDien.KT_CAT) == "CanhBao" && Gc(q, PhienDien.KT_CAT).Contains("25 kA"), Muc(q, PhienDien.KT_CAT) + Gc(q, PhienDien.KT_CAT));
        lo[0]["ICU"] = "16"; q = Tinh(lo, "DN_SBA", "2500");
        k.Dung("DN-N gõ MCB 16 kA: KHÔNG ĐẠT, ghi chú có 25 kA và ngoại lệ của 2.6.5.4 a", Muc(q, PhienDien.KT_CAT) == "KhongDat" && Gc(q, PhienDien.KT_CAT).Contains("25 kA") && Gc(q, PhienDien.KT_CAT).Contains("phía nguồn đã có thiết bị"), Gc(q, PhienDien.KT_CAT));
        lo[0]["ICU"] = ""; lo[0]["TB"] = "";
        q = Tinh(lo, "DN_SBA", "2500");
        k.Chu("DN-N Icu, thiết bị để trống: 60,3 kA > 25 ⇒ MCCB 65 kA", Chon(lo[0], "TB ICU AT") + Muc(q, PhienDien.KT_CAT), "MCCB 65 16Dat");
        k.So("DN-N MCCB 16 A: ngưỡng 600 A", lo[0].Kq.NguongTu, 600, 1e-12);
        k.Chu("DN-N lộ con ở tủ TĐ-UT (0,12 kA) vẫn MCB", lo[1].Dung("TB"), "MCB");
        k.SoTuyetDoi("DN-N uk gõ 4 % ⇒ 90 437 A", Tinh(lo, "DN_SBA", "2500", "DN_UK", "4").IkNguon, 60291.38 * 1.5, 1);
        lo[0]["ICU"] = "";
        k.Chu("DN-N 10 000 kVA uk 4 %: 362 kA, không cỡ nào đủ ⇒ KHÔNG ĐẠT", Muc(Tinh(lo, "DN_SBA", "10000", "DN_UK", "4"), PhienDien.KT_CAT), "KhongDat");
        k.SoTuyetDoi("DN-N đặc tính B: ngưỡng 5·AT", Tim(Tinh(lo, "DN_DT", "B"), "TTBC").Kq.NguongTu, 50, 1e-9);
    }

    static LoDien LoBom(params string[] o)
    {
        LoDien l = L("Bơm chữa cháy", "PHA", "3", "P", "37", "COS", "0,85", "ETA", "0,9", "L", "60");
        for (int i = 0; i + 1 < o.Length; i += 2) l[o[i]] = o[i + 1];
        return l;
    }

    static void Bom(ThuKiem k)
    {
        LoDien l = LoBom("IST", "6");
        KqDien q = Mot(l);
        k.SoTuyetDoi("DN-P Idm = 37000/(√3·380·0,85·0,9)", l.Kq.Idm, 73.48, 0.005);
        k.SoTuyetDoi("DN-P Itt", l.Kq.Itt, 88.18, 0.005);
        k.Chu("DN-P máy chọn", Chon(l, "AT AF TB CUC LOI S SOI N PE LOAI CACH"), "100 100 MCCB 3 3C 25 1 0 16 DONG_CO E");
        k.SoTuyetDoi("DN-P Icp·K = 127·0,91", l.Kq.IcpK, 115.57, 1e-6);
        k.SoTuyetDoi("DN-P ΔU 25 mm² = √3·73,48·0,06·(0,93056·0,85 + 0,08·0,5268)", l.Kq.DuV, 6.362, 0.0005);
        k.SoTuyetDoi("DN-P ΔU %", l.Kq.DuPt, 1.674, 0.0005);
        k.SoTuyetDoi("DN-P ΔU khởi động", l.Kq.DuKd, 4.831, 0.0005);
        k.Chu("DN-P khởi động: 4,83 % ≤ 15 %, 8·100 > 441 A", Muc(q, PhienDien.KT_KHOI_DONG), "Dat");
        k.Dung("DN-P lưu ý quá tải của động cơ (2.3.8.3)", GhiChu(q).Contains("2.3.8.3"));
        k.Chu("DN-P cáp mặc định chống cháy, dòng cho phép đạt", Muc(q, PhienDien.KT_CAP) + Muc(q, PhienDien.KT_CAP_CHAY), "DatDat");
        k.SoTuyetDoi("DN-P Ik nhỏ nhất, không trung tính = 0,8·380/(0,027·2·60/25)", l.Kq.IkMin, 2345.68, 0.01);
        l = LoBom(); q = Mot(l, "DN_SO_MACH", "8");
        k.Chu("DN-P 8 mạch: 35 mm² (25: 90,1 < 100)", Chon(l, "S SOI N PE"), "35 1 0 16");
        k.SoTuyetDoi("DN-P Icp·K = 158·0,7098", l.Kq.IcpK, 112.148, 0.001);
        k.SoTuyetDoi("DN-P ΔU 35 mm², V", l.Kq.DuV, 4.676, 0.0005);
        k.SoTuyetDoi("DN-P ΔU 35 mm², %", l.Kq.DuPt, 1.230, 0.0006);
        l = LoBom(); q = Mot(l, "DN_CACH", "B2");
        k.Chu("DN-P cách B2: tự ra bó, 1 mạch, 35 mm²", Chon(l, "S CACH") + " " + l.Kq.Nhom + " " + SoVn.Viet(l.Kq.IcpK, 2), "35 B2 BO 116,48");
        l = LoBom("S", "25"); q = Mot(l, "DN_SO_MACH", "8");
        k.Chu("DN-P gõ 25 mm²: 127·0,7098 = 90,1 < 100 ⇒ KHÔNG ĐẠT", Muc(q, PhienDien.KT_CAP), "KhongDat");
        l = LoBom("IST", "9"); q = Mot(l);
        k.Chu("DN-P Ikđ 661 A < 800 A", Muc(q, PhienDien.KT_KHOI_DONG), "Dat");
        l = LoBom("IST", "12"); q = Mot(l);
        k.Chu("DN-P Ikđ 882 A > 800 A ⇒ cảnh báo cắt nhầm", Muc(q, PhienDien.KT_KHOI_DONG), "CanhBao");
        l = LoBom("IST", "6", "L", "250", "S", "25"); q = Mot(l);
        k.Chu("DN-P 250 m: 4,831·250/60 = 20,1 % > 15 % ⇒ KHÔNG ĐẠT", Muc(q, PhienDien.KT_KHOI_DONG), "KhongDat");
        l = LoBom("P", "160", "ETA", "0,93"); q = Mot(l);
        k.SoTuyetDoi("DN-P 160 kW Itt", l.Kq.Itt, 369.02, 0.005);
        k.Chu("DN-P 160 kW, một lộ trên thang: 1 cáp 185 mm² (456·0,91 = 414,96)", Chon(l, "AT TB SOI S PE") + " " + SoVn.Viet(l.Kq.IcpK, 2), "400 MCCB 1 185 95 414,96");
        // B2 + THANG 8 mạch: 1 cáp tối đa 268·0,7098 = 190, 2 cáp 380 < 400, 3 cáp 70 mm²: 194·3·0,7098 = 413,1
        l = LoBom("P", "160", "ETA", "0,93"); q = Mot(l, "DN_CACH", "B2", "DN_NHOM", "THANG", "DN_SO_MACH", "8");
        k.Chu("DN-P 160 kW B2, THANG: 3 cáp 70 mm²", Chon(l, "AT TB SOI S PE"), "400 MCCB 3 70 35");
        k.SoTuyetDoi("DN-P 160 kW Icp·K", l.Kq.IcpK, 413.10, 0.01);
        k.SoTuyetDoi("DN-P 160 kW ΔU chia 3 cáp", l.Kq.DuPt, 0.93556, 0.0001);
        k.SoTuyetDoi("DN-P 160 kW Ik nhỏ nhất: kpar 3 cáp = 8/3", l.Kq.IkMin, 17514.4, 0.1);
        k.Dung("DN-P 3 cáp song song: nhắc 2.6.5.3 b, chưa nhắc thanh dẫn", GhiChu(q).Contains("2.6.5.3 b") && !GhiChu(q).Contains("thanh dẫn"), GhiChu(q));
        l = LoBom("P", "160", "ETA", "0,93"); q = Mot(l, "DN_CACH", "B2", "DN_SO_MACH", "8");
        k.Chu("DN-P 160 kW B2, bó 8 mạch 0,52: 4 cáp 95 mm² (233·4·0,4732)", Chon(l, "SOI S") + " " + SoVn.Viet(l.Kq.IcpK, 2), "4 95 441,02");
        k.Dung("DN-P 4 cáp song song: xét thanh dẫn (2.1.4.5)", GhiChu(q).Contains("thanh dẫn") && GhiChu(q).Contains("2.1.4.5"), GhiChu(q));
        // tự đếm: 1 mạch ⇒ 2 cáp 95; 2 mạch 0,8 ⇒ 3 cáp 70; 3 mạch 0,7 ⇒ 3 cáp 95 (70: 194·3·0,637 = 370,7 < 400); dừng
        l = LoBom("P", "160", "ETA", "0,93"); q = Mot(l, "DN_CACH", "B2");
        k.Chu("DN-P số mạch tự đếm kể cáp song song máy chọn: 3 cáp 95 mm², 233·3·0,7·0,91", Chon(l, "SOI S") + " " + SoVn.Viet(l.Kq.Ki[5], 2) + " " + SoVn.Viet(l.Kq.IcpK, 2), "3 95 0,70 445,26");
        l = LoBom("P", "160", "ETA", "0,93", "SOI", "1"); q = Mot(l, "DN_CACH", "B2", "DN_NHOM", "THANG", "DN_SO_MACH", "8");
        k.Chua("DN-P gõ 1 cáp: không cỡ nào đủ, máy không tự tăng", Thieu(q), "không có cỡ dây nào đủ");
        l = LoBom("CACH", "D", "S", "50"); q = Mot(l, "DN_K1", "0,85", "DN_K4", "0,8");
        k.SoTuyetDoi("DN-P chôn đất: 144·0,85·0,8, K5 = K6 = 1", l.Kq.IcpK, 97.92, 1e-6);
        k.Chu("DN-P chôn đất: không có cách xếp trong không khí", l.Kq.Nhom + Muc(q, PhienDien.KT_XEP), "(không có)");
        l = LoBom("CACH", "D", "S", "50"); q = Mot(l);
        k.SoTuyetDoi("DN-P chôn đất, K1 trống: tra 25 °C XLPE 0,96", l.Kq.IcpK, 138.24, 1e-6);
        k.Chua("DN-P chôn đất PVC 65 °C: thiếu, gõ K1", Thieu(Mot(LoBom("CACH", "D", "S", "50"), "DN_CACH_DIEN", "PVC", "DN_CAP", "Cu/FR", "DN_NHIET_DAT", "65")), "gõ ô Hệ số nhiệt độ đất");
    }

    /// Tủ bơm 3 pha cấp bơm 37 kW: công suất tủ là công suất ĐIỆN 37/0,9 = 41,11 kW; khởi động cộng phần dòng thêm trên đoạn phía trên.
    static void TuCapBom(ThuKiem k)
    {
        List<LoDien> lo = new List<LoDien>();
        lo.Add(LoBom("TU", "TĐ-B", "S", "50", "IST", "6"));
        lo.Add(L("TĐ-B", "S", "70", "L", "40"));
        KqDien q = Tinh(lo, "DN_SBA", "2500");
        LoDien t = Tim(q, "TĐ-B"), b = Tim(q, "Bơm chữa cháy");
        k.Dung("DN-C lộ cấp tủ đứng trước dù gõ sau", q.Lo[0] == t && q.Lo.Count == 2);
        k.Chu("DN-C tủ: 3 pha theo tải, P điện, AT lớn hơn AT bơm", Chon(t, "PHA P AT LOI N PE LOAI TU"), "3 41,111 125 4C 70 35 TU Tủ điện tổng");
        k.SoTuyetDoi("DN-C Idm tủ = Idm bơm: cosφ gộp 0,85, 41111/(√3·380·0,85)", t.Kq.Idm, 73.4846, 0.001);
        k.SoTuyetDoi("DN-C cộng dồn = 0,4471 + 0,9309", b.Kq.CongDon, 1.37800, 0.0001);
        k.SoTuyetDoi("DN-C khởi động = 0,4471 + ΔU(5·Idm) trên đoạn tủ + ΔU(6·Idm) trên đoạn bơm", b.Kq.DuKd, 4.74763, 0.0001);
        k.SoTuyetDoi("DN-C Ik 3 pha tại tủ", t.Kq.IkCuoi, 17976.8, 0.5);
        k.SoTuyetDoi("DN-C Ik 3 pha tại bơm", b.Kq.IkCuoi, 6409.7, 0.5);
        k.SoTuyetDoi("DN-C Ik nhỏ nhất tủ có trung tính = 176/(0,027·(40/70 + 40/70))", t.Kq.IkMin, 5703.70, 0.01);
        k.SoTuyetDoi("DN-C Ik nhỏ nhất bơm = 304/(0,054·(40/70 + 60/50))", b.Kq.IkMin, 3178.02, 0.01);
        lo[1]["P"] = "37";
        k.Chu("DN-C P tủ 37 < 41,11 ⇒ cảnh báo", Muc(Tinh(lo), PhienDien.KT_TONG_P), "CanhBao");
        double khong = Tim(Tinh(lo), "TĐ-B").Kq.CongDon;
        k.SoTuyetDoi("DN-C ΔU0 = 1 % vào mọi lộ", Tim(Tinh(lo, "DN_DU0", "1"), "TĐ-B").Kq.CongDon, khong + 1, 1e-9);
    }

    static void TrungTinhPe(ThuKiem k)
    {
        double[,] m = { { 16, 16, 16 }, { 25, 25, 16 }, { 35, 35, 16 }, { 50, 50, 25 }, { 95, 95, 50 }, { 240, 240, 120 } }; // S; N = S; PE (cỡ chuẩn kế trên): 95/2 = 47,5 → 50
        for (int i = 0; i < m.GetLength(0); i++)
        {
            LoDien l = L("TĐ1", "PHA", "3", "P", "5", "L", "10", "CACH", "C", "S", SoVn.VietGon(m[i, 0], 1)); Mot(l);
            k.Chu("DN-E 3 pha " + m[i, 0] + " mm²: N, PE", Chon(l, "N PE LOI"), m[i, 1] + " " + m[i, 2] + " 4C");
        }
        k.Chu("DN-E 3 pha 50 mm², N 16 < 25 ⇒ KHÔNG ĐẠT", Muc(Mot(L("TĐ1", "PHA", "3", "P", "5", "L", "10", "S", "50", "N", "16")), PhienDien.KT_TRUNG_TINH), "KhongDat");
        KqDien n25 = Mot(L("TĐ1", "PHA", "3", "P", "5", "L", "10", "S", "50", "N", "25"));
        k.Dung("DN-E 3 pha 50 mm², N 25 đủ 50 % và 16 ⇒ cảnh báo, nêu ba điều kiện của 2.1.5.2 c", Muc(n25, PhienDien.KT_TRUNG_TINH) == "CanhBao" && Gc(n25, PhienDien.KT_TRUNG_TINH).Contains("cân bằng") && Gc(n25, PhienDien.KT_TRUNG_TINH).Contains("quá dòng") && Gc(n25, PhienDien.KT_TRUNG_TINH).Contains("16 mm²"), Gc(n25, PhienDien.KT_TRUNG_TINH));
        k.Chu("DN-E 1 pha 25 mm², N 16 ⇒ KHÔNG ĐẠT", Muc(Mot(L("TĐ1", "P", "5", "L", "10", "S", "25", "N", "16")), PhienDien.KT_TRUNG_TINH), "KhongDat");
        k.Chu("DN-E 1 pha không có trung tính ⇒ KHÔNG ĐẠT", Muc(Mot(L("TĐ1", "P", "1", "L", "10", "S", "4", "N", "0")), PhienDien.KT_TRUNG_TINH), "KhongDat");
        k.Chu("DN-E PE 2,5 cho dây 4 ⇒ KHÔNG ĐẠT", Muc(Mot(L("TĐ1", "P", "1", "L", "10", "S", "4", "PE", "2,5")), PhienDien.KT_PE), "KhongDat");
        k.Chu("DN-E PE 1,5 cho dây 2,5 ⇒ KHÔNG ĐẠT, không hạ xuống cảnh báo", Muc(Mot(L("TĐ1", "P", "1", "L", "10", "S", "2,5", "PE", "1,5")), PhienDien.KT_PE), "KhongDat");
        KqDien q = Mot(L("TĐ1", "P", "1", "L", "10", "S", "4", "PE", "0"));
        k.Dung("DN-E PE = 0 ⇒ cảnh báo bản vẽ không ghi", Muc(q, PhienDien.KT_PE) == "CanhBao" && q.Lo[0].Kq.CanhBao.Contains("bản vẽ không ghi dây PE"), Muc(q, PhienDien.KT_PE));
        List<LoDien> lo = new List<LoDien>();
        lo.Add(L("TĐ1", "PHA", "3", "L", "10", "S", "10", "N", "0")); lo.Add(L("EX", "TU", "TĐ1", "P", "0,1", "L", "10"));
        q = Tinh(lo);
        k.Dung("DN-E lộ 3 pha không trung tính mà cấp tải 1 pha ⇒ KHÔNG ĐẠT", Muc(q, PhienDien.KT_TRUNG_TINH) == "KhongDat" && lo[0].Kq.KhongDat.Contains("thiếu dây trung tính cho tải 1 pha"), Muc(q, PhienDien.KT_TRUNG_TINH));
        lo.Add(L("EM", "TU", "TĐ1", "P", "0,1", "L", "10")); lo.Add(L("Quạt", "TU", "TĐ1", "PHA", "3", "P", "1", "L", "10"));
        k.Chua("DN-E nhắc tải 1 pha chia đều ba pha, kèm số lộ 1 pha dưới tủ", GhiChu(Tinh(lo)), "chia đều ba pha: TĐ1 (2 lộ 1 pha).");
        lo = Ds(L("T1", "LOI", "3C", "L", "10"), L("T2", "TU", "T1", "PHA", "3", "L", "10"), L("EX", "TU", "T2", "P", "0,1", "L", "10"));
        q = Tinh(lo);
        k.Chu("DN-E tải 1 pha nằm sau hai tủ: lộ đầu vẫn phải có trung tính", lo[0].Dung("N") + " " + Muc(q, PhienDien.KT_TRUNG_TINH), "4 Dat");
    }

    static void TungPhepKiem(ThuKiem k)
    {
        // 1,8 kW 1 pha: Idm 10,23, Itt 12,27
        k.Chu("DN-K AT 10 < Idm 10,23 ⇒ KHÔNG ĐẠT", Muc(Mot(L("A", "P", "1,8", "L", "10", "AT", "10")), PhienDien.KT_DONG), "KhongDat");
        k.Chu("DN-K Idm 9,09 ≤ AT 10 < Itt 10,91 ⇒ CẢNH BÁO", Muc(Mot(L("A", "P", "1,6", "L", "10", "AT", "10")), PhienDien.KT_DONG), "CanhBao");
        k.Chu("DN-K AF 32 < AT 40 ⇒ KHÔNG ĐẠT", Muc(Mot(L("A", "P", "1", "L", "10", "AT", "40", "AF", "32")), PhienDien.KT_KHUNG) + Muc(Mot(L("A", "P", "1", "L", "10", "AT", "40", "AF", "32")), PhienDien.KT_DONG), "KhongDatDat");
        k.Chu("DN-K AF = AT ĐẠT", Muc(Mot(L("A", "P", "1", "L", "10", "AT", "32", "AF", "32")), PhienDien.KT_KHUNG), "Dat");
        k.Chu("DN-K AT 40 > 36·0,91 = 32,8 (một mạch) ⇒ KHÔNG ĐẠT", Muc(Mot(L("A", "P", "1", "L", "10", "AT", "40", "S", "2,5")), PhienDien.KT_CAP), "KhongDat");
        KqDien q = Mot(L("A", "P", "1", "L", "250", "S", "2,5"));
        k.Chu("DN-K 1 kW 250 m 2,5 mm² = 9,9 % ⇒ KHÔNG ĐẠT", Muc(q, PhienDien.KT_SUT_AP) + q.So.KetLuan(), "KhongDatKhongDat");
        k.Chu("DN-K tủ điều khiển 1,5 mm² < 2,5 ⇒ KHÔNG ĐẠT", Muc(Mot(L("A", "P", "0,1", "L", "10", "S", "1,5")), PhienDien.KT_TIET_DIEN), "KhongDat");
        k.Chu("DN-K đèn 1,5 mm² ĐẠT", Muc(Mot(L("A", "LOAI", "DEN", "P", "0,1", "L", "10", "S", "1,5")), PhienDien.KT_TIET_DIEN), "Dat");
        k.Chu("DN-K cáp thường ⇒ cảnh báo", Muc(Mot(L("A", "P", "0,1", "L", "10", "CAP", "Cu/XLPE/PVC")), PhienDien.KT_CAP_CHAY), "CanhBao");
        k.Chu("DN-K cáp ghi \"chống cháy\"", Muc(Mot(L("A", "P", "0,1", "L", "10", "CAP", "Cáp chống cháy 2C")), PhienDien.KT_CAP_CHAY), "Dat");
        List<LoDien> lo = Mau(true); lo[0]["AT"] = "10";
        q = Tinh(lo);
        k.Dung("DN-K AT hai cấp bằng nhau ⇒ cảnh báo chọn lọc ở 7 lộ con", Muc(q, PhienDien.KT_CHON_LOC) == "CanhBao" && Gc(q, PhienDien.KT_CHON_LOC).Split(',').Length == 7, Gc(q, PhienDien.KT_CHON_LOC));
        k.Dung("DN-K cuối dây: khuyên tiết diện, đặc tính B; RCD chỉ nói cho chạm vỏ", Gc(q, PhienDien.KT_CUOI_DAY).Contains("tăng tiết diện hoặc chọn đặc tính B") && Gc(q, PhienDien.KT_CUOI_DAY).Contains("Chạm vỏ: phải có RCD") && !Gc(q, PhienDien.KT_CUOI_DAY).Contains("thêm RCD"), Gc(q, PhienDien.KT_CUOI_DAY));
        // tên cáp của lộ quyết định cách điện: PVC 2 ruột B2 2,5 mm² = 23 A, K6 0,87, r = 1,2·r20
        LoDien l = L("A", "P", "0,5", "L", "10", "S", "2,5", "CAP", "Cu/PVC/PVC-FR", "CACH", "B2"); Mot(l);
        k.SoTuyetDoi("DN-K cáp Cu/PVC/PVC: 23·0,87", l.Kq.IcpK, 20.01, 1e-9);
        k.SoTuyetDoi("DN-K cáp PVC: r = 1,2·7,41", l.Kq.R, 8.892, 1e-9);
        l = L("A", "P", "0,5", "L", "10", "S", "2,5", "SOI", "2"); Mot(l, "DN_X", "0,2");
        k.SoTuyetDoi("DN-K hai cáp: r chia 2", l.Kq.R, 7.41 * 1.28 / 2, 1e-9);
        k.SoTuyetDoi("DN-K DN_X gõ tay, chia 2", l.Kq.X, 0.1, 1e-9);
        k.SoTuyetDoi("DN-K hai cáp là hai mạch: 2·36·0,87·0,91", l.Kq.IcpK, 57.0024, 1e-9);
        l = L("A", "P", "2", "KC", "50", "L", "10"); Mot(l);
        k.SoTuyetDoi("DN-K hệ số nhu cầu 50 %", l.Kq.Ptt, 1, 1e-12);
    }

    static void LoiCo(ThuKiem k, string ca, KqDien q, string co)
    {
        k.Dung("DN-L " + ca, q.So == null && Loi(q).Contains(co), "loi: " + Loi(q));
    }

    static void CaySai(ThuKiem k)
    {
        LoiCo(k, "vòng kín, kể tên", Tinh(new List<LoDien>(new LoDien[] { L("A", "TU", "C", "P", "1", "L", "1"), L("B", "TU", "A", "P", "1", "L", "1"), L("C", "TU", "B", "P", "1", "L", "1"), L("D", "TU", "C", "P", "1", "L", "1") })), "Vòng kín: ");
        LoiCo(k, "trùng tên, viết khác kiểu", Tinh(new List<LoDien>(new LoDien[] { L("TĐ-1", "P", "1", "L", "1"), L("TD 1", "P", "1", "L", "1") })), "Lộ TD 1, ô Đến: trùng tên");
        LoiCo(k, "Từ trùng Đến", Mot(L("A", "TU", "a", "P", "1", "L", "1")), "Lộ A, ô Từ: trùng với ô Đến");
        LoiCo(k, "thiếu Đến", Mot(L("", "P", "1", "L", "1")), "Lộ thứ 1, ô Đến: thiếu");
        LoiCo(k, "3 pha nhận điện từ 1 pha", Tinh(new List<LoDien>(new LoDien[] { L("T", "PHA", "1", "L", "1"), L("B", "TU", "T", "PHA", "3", "P", "1", "L", "1") })), "Lộ B, ô Pha: lộ 3 pha nhận điện từ lộ 1 pha T");
        LoiCo(k, "3 pha suy từ số cực: nêu đúng ô Pole", Tinh(Ds(L("T", "CUC", "2", "L", "1"), L("B", "TU", "T", "CUC", "3", "P", "1", "L", "1"))), "Lộ B, ô Pole: lộ 3 pha nhận điện từ lộ 1 pha T (xem ô Pole của lộ T)");
        LoiCo(k, "ô Từ trống mà Đến là tủ nguồn", Mot(L("Tủ điện tổng", "P", "1", "L", "1")), "ô Từ: để trống là tủ nguồn (ô Tên tủ nguồn), trùng với ô Đến");
        LoiCo(k, "3 pha mà 2 cực", Mot(L("B", "PHA", "3", "CUC", "2", "P", "1", "L", "1")), "ô Pole");
        LoiCo(k, "L gõ chữ", Mot(L("TTBC", "P", "1", "L", "5x20")), "Lộ TTBC, ô L: \"5x20\" không đọc được");
        LoiCo(k, "L ngoài miền", Mot(L("TTBC", "P", "1", "L", "9000")), "Lộ TTBC, ô L: 9000 ngoài miền [0,1; 5.000]");
        LoiCo(k, "số cực lẻ", Mot(L("A", "P", "1", "L", "1", "CUC", "2,5")), "ô Pole: 2,5 phải là số nguyên");
        LoiCo(k, "giá trị lạ ở ô chọn", Mot(L("A", "P", "1", "L", "1", "CACH", "G")), "ô Cách lắp: \"G\" không có trong danh sách");
        LoiCo(k, "cáp nhôm", Mot(L("A", "P", "1", "L", "1", "CAP", "Al/XLPE/PVC")), "chỉ có ruột đồng");
        LoiCo(k, "tham số ngoài miền", Mot(L("A", "P", "1", "L", "1"), "DN_COS", "2"), "Hệ số công suất mặc định = 2 ngoài miền");
        LoiCo(k, "tham số xoá trắng", Mot(L("A", "P", "1", "L", "1"), "DN_U1", ""), "Thiếu: Điện áp pha.");
        LoDien l = L("A", "P", "1", "L", "1", "PHA", "", "CUC", "3P"); KqDien q = Mot(l);
        k.Chu("DN-L pha suy từ số cực, ô kèm đơn vị đọc được", Loi(q) + l.Dung("PHA"), "3");
        q = Tinh(new List<LoDien>(new LoDien[] { new LoDien(), L("A", "P", "1", "L", "1") }));
        k.Dung("DN-L lộ trống hết bị bỏ qua", q.Loi.Count == 0 && q.Lo.Count == 1, Loi(q));
        q = Tinh(new List<LoDien>());
        k.Dung("DN-L bảng trống: không lỗi, không lộ", q.Loi.Count == 0 && q.Lo.Count == 0 && q.So != null);
    }

    static void ThieuSoLieu(ThuKiem k)
    {
        List<LoDien> lo = Mau(false); lo[1]["L"] = ""; lo[2]["P"] = "";
        KqDien q = Tinh(lo);
        k.Dung("DN-S thiếu L, thiếu P: kể đủ", q.So != null && Thieu(q) == "TTBC: thiếu L | TTDKXF 1: thiếu P", Thieu(q) + Loi(q));
        KqLo bc = Tim(q, "TTBC").Kq;
        k.Dung("DN-S thiếu L: dòng, thiết bị, dây vẫn tính; sụt áp, ngắn mạch thì chưa", Math.Abs(bc.Idm - 0.5284) < 1e-4 && Tim(q, "TTBC").Dung("S") == "2,5" && double.IsNaN(bc.CongDon) && double.IsNaN(bc.IkMin) && bc.Thieu.Count == 1);
        k.Dung("DN-S thiếu P của một lộ con: P tủ chưa có, không coi là 0", double.IsNaN(Tim(q, "TĐ-UT").Kq.Ptt) && Tim(q, "TĐ-UT").Dung("P") == "");
        k.Dung("DN-S lộ khác không bị ảnh hưởng", Math.Abs(Tim(q, "EM").Kq.CongDon - 3.8586) < 1e-4);
        k.Dung("DN-S thiếu số liệu: không ghi bước tính", q.So.Buoc.Count == 0 && q.So.Bang.Count == 0);
        k.Chua("DN-S cỡ dây ngoài bảng", Thieu(Mot(L("A", "P", "1", "L", "1", "S", "3"))), "A: dây pha 3 mm² không phải cỡ chuẩn");
        k.Chua("DN-S 150 mm² không có ở B2", Thieu(Mot(L("A", "P", "1", "L", "1", "S", "150", "CACH", "B2"))), "không có cỡ 150 mm² ở cách lắp B2");
        k.Chua("DN-S PVC 65 °C", Thieu(Mot(L("A", "P", "1", "L", "1"), "DN_CACH_DIEN", "PVC", "DN_CAP", "Cu/FR", "DN_NHIET", "65")), "cách điện PVC không có hệ số ở 65 °C");
        k.Chua("DN-S bó 25 mạch", Thieu(Mot(L("A", "P", "1", "L", "1"), "DN_NHOM", "BO", "DN_SO_MACH", "25")), "bó 25 mạch");
        k.Dung("DN-S thiếu số liệu: có phép kiểm cảnh báo, kết luận chung không phải ĐẠT", Muc(q, PhienDien.KT_DU_SO) == "CanhBao" && Gc(q, PhienDien.KT_DU_SO).Contains("TTBC: thiếu L"), Muc(q, PhienDien.KT_DU_SO));
        k.Chu("DN-S đủ số liệu thì không có dòng đó", Muc(Tinh(Mau(false)), PhienDien.KT_DU_SO), "(không có)");
        k.Chua("DN-S AT 4000 lớn hơn mọi cỡ khung: báo gõ AF, không bỏ qua phép kiểm", Thieu(Mot(L("A", "P", "1", "L", "1", "AT", "4000", "S", "300"))), "AF");
        lo = Ds(L("T", "PHA", "3", "P", "100", "L", "10", "SOI", "1", "CACH", "B2"), L("A", "TU", "T", "PHA", "3", "P", "1", "L", "10"));
        q = Tinh(lo, "DN_SBA", "1000", "DN_SO_MACH", "8");
        k.Dung("DN-S lộ con dưới lộ chưa có dây: không coi đoạn trên dài 0 m", Thieu(q).Contains("T: không có cỡ dây nào đủ") && double.IsNaN(lo[1].Kq.IkCuoi) && double.IsNaN(lo[1].Kq.IkMin) && double.IsNaN(lo[1].Kq.CongDon), Thieu(q) + " " + lo[1].Kq.IkCuoi + " " + lo[1].Kq.IkMin);
        lo = Mau(false); lo[0]["S"] = "1,5"; // TĐ-UT 1,5 mm² đã 6,6 %: lộ con chọn theo dòng, phép kiểm báo sụt áp
        q = Tinh(lo);
        k.Dung("DN-S phía trên đã quá 5 %: lộ con vẫn chọn được dây, sụt áp KHÔNG ĐẠT", q.Thieu.Count == 0 && Muc(q, PhienDien.KT_SUT_AP) == "KhongDat", Thieu(q));
    }

    /// Cách lắp quyết định cách xếp khi DN_NHOM = TU DONG; gõ cặp lệch thì vẫn tính theo ô gõ và cảnh báo.
    static void CachXep(ThuKiem k)
    {
        // 8 mạch: E, F THANG 0,78; C TUONG 0,71; B1, B2 BO 0,52
        string[] cach = { "E THANG 0,78", "F THANG 0,78", "C TUONG 0,71", "B1 BO 0,52", "B2 BO 0,52" };
        foreach (string s in cach)
        {
            string[] c = s.Split(' ');
            LoDien l = L("A", "P", "1", "L", "10", "S", "25", "CACH", c[0]); KqDien q = Mot(l, "DN_SO_MACH", "8");
            k.Chu("DN-X tự động " + c[0], l.Kq.Nhom + " " + SoVn.Viet(l.Kq.Ki[5], 2) + " " + Muc(q, PhienDien.KT_XEP), c[1] + " " + c[2] + " Dat");
        }
        string[] lech = { "B1 THANG", "B2 THANG", "C THANG", "B1 MANG", "B2 MANG", "C MANG", "B1 TUONG", "B2 TUONG", "E TUONG", "F TUONG" };
        string[] hop = { "E MANG", "F MANG", "C BO", "E BO", "F BO", "B1 RIENG", "C RIENG", "E RIENG" };
        foreach (string s in lech) k.Chu("DN-X cặp lệch " + s, Muc(Mot(L("A", "P", "1", "L", "10", "S", "25", "CACH", s.Split(' ')[0]), "DN_NHOM", s.Split(' ')[1]), PhienDien.KT_XEP), "CanhBao");
        foreach (string s in hop) k.Chu("DN-X cặp hợp " + s, Muc(Mot(L("A", "P", "1", "L", "10", "S", "25", "CACH", s.Split(' ')[0]), "DN_NHOM", s.Split(' ')[1]), PhienDien.KT_XEP), "Dat");
        k.Chu("DN-X gõ 1 mạch mà lộ có 3 cáp song song ⇒ cảnh báo", Muc(Mot(L("A", "P", "1", "L", "10", "SOI", "3"), "DN_SO_MACH", "1"), PhienDien.KT_XEP), "CanhBao");
    }

    /// Tủ để trống P, cosφ: gộp từ lộ con; động cơ dự phòng không cộng (TCVN 9206:2012 5.9).
    static void TuGop(ThuKiem k)
    {
        List<LoDien> lo = Ds(L("TĐ-B", "L", "10"), LoBom("TU", "TĐ-B"), L("Quạt", "TU", "TĐ-B", "PHA", "3", "P", "5", "COS", "0,95", "L", "10"));
        KqDien q = Tinh(lo);
        // P = 37/0,9 + 5 = 46,111; Q = 41,111·0,61974 + 5·0,32868 = 27,122; cosφ = 46,111/√(46,111² + 27,122²)
        k.Chu("DN-G P tủ, cosφ gộp", SoVn.Viet(lo[0].Kq.Ptt, 2) + " " + SoVn.Viet(lo[0].Kq.Cos, 4), "46,11 0,8620");
        k.Dung("DN-G không có động cơ dự phòng: không nhắc", !GhiChu(q).Contains("dự phòng"));
        lo[0]["COS"] = "0,9"; Tinh(lo);
        k.SoTuyetDoi("DN-G cosφ gõ tay thì theo ô gõ", lo[0].Kq.Cos, 0.9, 0);
        k.SoTuyetDoi("DN-G tủ chưa có lộ con: DN_COS", Mot(L("TĐ-X", "LOAI", "TU", "P", "1", "L", "1")).Lo[0].Kq.Cos, 0.8, 0);
        lo[0]["COS"] = ""; lo[2]["P"] = ""; lo[0]["P"] = "50"; Tinh(lo);
        k.Dung("DN-G lộ con thiếu P: cosφ, dòng, AT của tủ chưa biết, không lấy tạm", double.IsNaN(lo[0].Kq.Cos) && double.IsNaN(lo[0].Kq.Itt) && Chon(lo[0], "COS AT S") == "  ", lo[0].Kq.Cos + " / " + Chon(lo[0], "COS AT S"));
        lo[0]["COS"] = "0,85"; Tinh(lo);
        k.Dung("DN-G gõ đủ P, cosφ của tủ: có dòng; AT vẫn chờ AT của lộ con (chọn lọc)", lo[0].Kq.Itt > 0 && lo[0].Dung("AT") == "", lo[0].Kq.Itt + " / " + lo[0].Dung("AT"));

        LoDien dp = LoBom("TU", "TĐ-B"); dp["DEN"] = "Bơm 2"; dp["TEN"] = "Bơm chữa cháy dự phòng"; dp["P"] = "45";
        lo = Ds(L("TĐ-B", "L", "10"), LoBom("TU", "TĐ-B"), dp);
        q = Tinh(lo);
        k.Chu("DN-G bơm dự phòng 45/0,9 = 50 lớn hơn bơm chính 41,1: tủ lấy 50 (5.9); AT lớn hơn AT của bơm dự phòng 125", Chon(lo[0], "P AT") + " " + lo[2].Dung("AT"), "50 160 125");
        lo[0]["P"] = "42";
        k.Chu("DN-G công suất lộ tổng so với cùng số đó", Muc(Tinh(lo), PhienDien.KT_TONG_P), "CanhBao");
        lo[0]["P"] = ""; dp["P"] = "37"; q = Tinh(lo);
        k.Chu("DN-G bơm dự phòng bằng bơm chính: không cộng, P = 37/0,9", Chon(lo[0], "P"), "41,111");
        k.Dung("DN-G lưu ý nêu tên lộ dự phòng", GhiChu(q).Contains("không cộng vào công suất tủ cấp điện (TCVN 9206:2012 5.9): Bơm 2."), GhiChu(q));
        dp["P"] = "45";
        lo = Ds(L("TĐ-B", "L", "10"), dp); q = Tinh(lo);
        k.Dung("DN-G tủ chỉ cấp bơm dự phòng: vẫn tính đủ 45/0,9 = 50 kW để chọn dây", lo[0].Dung("P") == "50" && !GhiChu(q).Contains("5.9"), lo[0].Dung("P"));
    }

    /// Hai vế bằng nhau (sai số số thực) coi là đạt.
    static void LoiCu(ThuKiem k)
    {
        // 1 pha 1,76 kW cosφ 0,8: Idm = 1760/176 = 10; IST 5 ⇒ 50 A = ngưỡng dưới 5·10 của C10
        LoDien l = L("Bơm bù", "P", "1,76", "L", "10", "AT", "10", "IST", "5"); KqDien q = Mot(l, "DN_KAT", "1");
        k.Chu("DN-Z bằng nhau là đạt: Itt = AT = 10; Ikđ = 50 = ngưỡng dưới", Muc(q, PhienDien.KT_DONG) + Muc(q, PhienDien.KT_KHOI_DONG), "DatDat");
        l = L("Bơm bù", "P", "1,76", "L", "10", "AT", "10"); q = Mot(l);
        k.Dung("DN-Z Idm = AT = 10 < Itt: cảnh báo, không KHÔNG ĐẠT, câu nói đúng đại lượng", Muc(q, PhienDien.KT_DONG) == "CanhBao" && l.Kq.CanhBao.Contains("dòng tính toán (kể hệ số an toàn) lớn hơn AT"), string.Join(";", l.Kq.CanhBao.ToArray()));
    }

    /// Chỗ lệch tìm được khi so với bản tính độc lập.
    static void DoiChung(ThuKiem k)
    {
        string[] ten = { "EM 4 dự phòng;DEN", "EX-1 tầng 2;DEN", "ex;DEN", "Phòng trẻ em;DIEU_KHIEN", "EMC;DIEU_KHIEN" };
        foreach (string t in ten) { LoDien d = L(t.Split(';')[0], "P", "0,1", "L", "10"); Mot(d); k.Chu("DN-D loại tải của \"" + d["DEN"] + "\"", d.Dung("LOAI"), t.Split(';')[1]); }
        // ksec theo dây pha cho cả vòng (ABB tr. 73): 176·0,9/(0,027·(30/120 + 30/70))
        LoDien l = L("T1", "PHA", "3", "LOAI", "DIEU_KHIEN", "P", "30", "L", "30", "S", "120", "N", "70"); KqDien q = Mot(l);
        k.SoTuyetDoi("DN-D Ik nhỏ nhất, pha 120, trung tính 70", l.Kq.IkMin, 8645.61, 0.01);
        k.Dung("DN-D thuyết minh thay số cùng hệ số ksec của dây pha", q.So.Buoc.Exists(delegate(BuocTinh b) { return b.ThaySo == "30/(120·0,9) + 30/(70·0,9)"; }), "");
        // bơm 1 pha 1,5 kW dưới tủ 3 pha 70 mm² 40 m: dòng thêm 5·8,5227 = 42,614 A đi pha, về trung tính: 2·42,614·0,04·(0,34304·0,35 + 0,08·0,93675)/220 = 0,30218 %
        List<LoDien> hai = Ds(L("T", "PHA", "3", "S", "70", "L", "40", "P", "20"), L("Bơm bù áp", "TU", "T", "PHA", "1", "P", "1,5", "L", "30", "S", "4", "IST", "6")); Tinh(hai);
        l = hai[1];
        k.SoTuyetDoi("DN-D động cơ 1 pha khởi động: đoạn 3 pha phía trên kể cả dây về", l.Kq.DuKd - hai[0].Kq.CongDon - TinhDien.SutAp(6 * l.Kq.Idm, 30, l.Kq.R, l.Kq.X, 0.35, false) / 2.2, 0.30218, 0.00005);
        l = L("A", "TU", "TĐ-X", "P", "1", "L", "20"); Mot(l, "DN_DU0", "1,5");
        k.SoTuyetDoi("DN-D tủ chưa nối nguồn vẫn kể sụt áp có sẵn DN_DU0", l.Kq.CongDon - l.Kq.DuPt, 1.5, 1e-9);
        // 1000 kVA, uk 5 %: 399/√3/(0,05·399²/10⁶) = 28 940 A
        l = L("A", "L", "20"); Mot(l, "DN_SBA", "1000");
        k.Dung("DN-D thiếu P: Ik đầu lộ, Icu vẫn có; số cáp chưa có", Math.Abs(l.Kq.IkDau - 28939.86) < 0.01 && Chon(l, "ICU SOI") == "36 ", l.Kq.IkDau + " / " + Chon(l, "ICU SOI"));
        l = L("A", "P", "5", "L", "4000", "SOI", "1"); q = Mot(l, "DN_SBA", "1000");
        k.Dung("DN-D không có cỡ dây: thiết bị vẫn chọn theo Ik đầu lộ", Thieu(q).Contains("không có cỡ dây") && Chon(l, "TB ICU S") == "MCCB 36 " && l.Kq.NguongTu == 600, Chon(l, "TB ICU S") + " " + l.Kq.NguongTu);
        // bơm 400 kW, B2: 1 mạch ⇒ 5 cáp; 5 mạch ⇒ 6 cáp 120 mm² chỉ 878 A < 1000 ⇒ hết cỡ, đếm là 6 cáp: bó 6 mạch 0,57
        l = LoBom("P", "400", "COS", "0,86", "ETA", "0,94", "L", "45"); q = Mot(l, "DN_CACH", "B2");
        k.Dung("DN-D lộ hết cỡ dây đếm là 6 cáp, báo thiếu", Thieu(q).Contains("không có cỡ dây") && l.Kq.Ki[5] == 0.57, Thieu(q) + " " + l.Kq.Ki[5]);
        l = LoBom("IST", "12", "L", "250", "S", "25"); q = Mot(l);
        k.Dung("DN-D khởi động: vừa quá sụt áp vừa có thể cắt nhầm ⇒ ghi cả hai", Muc(q, PhienDien.KT_KHOI_DONG) == "KhongDat" && l.Kq.KhongDat.Exists(delegate(string c) { return c.StartsWith("sụt áp khi khởi động"); }) && l.Kq.CanhBao.Contains("dòng khởi động có thể làm thiết bị cắt nhầm"), string.Join("; ", l.Kq.CanhBao.ToArray()));
        List<LoDien> lo = Ds(LoBom("IST", "12", "L", ""), L("Bơm bù áp", "PHA", "3", "P", "2", "IST", "2", "L", "10"));
        k.Chu("DN-D thiếu L: vẫn cảnh báo cắt nhầm, lộ đạt đứng sau không che mất", Muc(Tinh(lo), PhienDien.KT_KHOI_DONG), "CanhBao");
    }

    /// Ngắn mạch nhỏ nhất không in ra lớn hơn ngắn mạch lớn nhất; η, Ikđ/Idm, động cơ dự phòng có dưới bảng trên bản vẽ.
    static void LoiIn(ThuKiem k)
    {
        // 400 kVA uk 4 %: Xba = 0,04·399²/400.000 = 15,920 mΩ; R = 0,387·5 = 1,935 mΩ; X = 15,920 + 0,4 = 16,320 mΩ; 399/√3/16,434 mΩ = 14 017 A. ABB: 176/(0,027·10/50) = 32 593 A
        LoDien l = L("T1", "PHA", "3", "LOAI", "DIEU_KHIEN", "P", "50", "L", "5", "S", "50", "N", "50"); KqDien q = Mot(l, "DN_SBA", "400", "DN_UK", "4");
        k.SoTuyetDoi("DN-I dây ngắn: Ik nhỏ nhất lấy bằng Ik lớn nhất cuối lộ", l.Kq.IkMin, 14017, 2);
        BuocTinh b = q.So.Buoc.Find(delegate(BuocTinh x) { return x.Ten.StartsWith("Dòng ngắn mạch nhỏ nhất"); });
        k.Dung("DN-I thuyết minh nói vì sao không lấy số của công thức", b.KyHieu.Contains("bỏ trở kháng máy biến áp") && b.ThaySo.Contains("32.593") && b.KetQua == q.So.Buoc.Find(delegate(BuocTinh x) { return x.Ten.StartsWith("Dòng ngắn mạch lớn nhất"); }).KetQua, b.KyHieu + " | " + b.ThaySo + " | " + b.KetQua);
        Thu19_Xuat.BamLai(k, "DN-I Ik nhỏ nhất bị chặn", q.So);
        l = L("T1", "PHA", "3", "LOAI", "DIEU_KHIEN", "P", "50", "L", "5", "S", "50", "N", "50"); q = Mot(l);
        k.SoTuyetDoi("DN-I chưa biết máy biến áp: giữ số của công thức", l.Kq.IkMin, 32592.6, 0.1);
        // 160 kVA uk 4 %: 100 m 240 mm²: R = 7,54 mΩ; X = 39,80 + 8 = 47,80 mΩ ⇒ 4 760 A < 12·400 = 4 800 A
        l = L("T1", "PHA", "3", "LOAI", "DIEU_KHIEN", "P", "80", "L", "100", "S", "240", "N", "240", "AT", "400"); q = Mot(l, "DN_SBA", "160", "DN_UK", "4");
        k.Dung("DN-I Ik lớn nhất cuối dây dưới ngưỡng cắt tức thời: cảnh báo, không ĐẠT", l.Kq.IkCuoi < 4800 && Muc(q, PhienDien.KT_CUOI_DAY) == "CanhBao", l.Kq.IkCuoi + " " + l.Kq.IkMin + " " + Muc(q, PhienDien.KT_CUOI_DAY));

        string[] o = { "TU", "TĐ-BƠM", "PHA", "3", "COS", "0,86", "L", "20" };
        LoDien b1 = L("BƠM 1", o), b2 = L("BƠM 2", o), bu = L("BƠM BÙ", o);
        b1["P"] = b2["P"] = "132"; b1["ETA"] = b2["ETA"] = "0,94"; b2["TEN"] = "Bơm chữa cháy dự phòng"; bu["P"] = "3"; bu["ETA"] = "0,85"; bu["IST"] = "6";
        q = Tinh(Ds(L("TĐ-BƠM", "PHA", "3", "L", "30"), b1, b2, bu), "DN_SBA", "2500");
        // 132/0,94 + 3/0,85 = 143,955 kW; 132000/(√3·380·0,86·0,94) = 248,09 A
        k.Chu("DN-I tủ bơm", Chon(q.Lo[0], "P") + " " + SoVn.Viet(b1.Kq.Idm, 2), "143,955 248,09");
        foreach (string g in new string[] { Bg(q), GhiChu(q) })
            k.Dung("DN-I bảng, thuyết minh có η, Ikđ/Idm của từng lộ và câu động cơ dự phòng", g.Contains("BƠM 1 (η = 0,94)") && g.Contains("BƠM BÙ (η = 0,85; Ikđ/Idm = 6)") && g.Contains("Ptt/η") && g.Contains("không cộng vào công suất tủ cấp điện (TCVN 9206:2012 5.9): BƠM 2."), g);
        k.Dung("DN-I không gõ η, Ikđ/Idm: không có câu đó", !Bg(Mot(L("A", "P", "1", "L", "1"))).Contains("Ptt/η"));
    }

    static LoDien[] HaiBom200()
    {
        string[] o = { "TEN", "Bơm chữa cháy", "PHA", "3", "P", "200", "COS", "0,85", "ETA", "0,93", "L", "45" };
        return new LoDien[] { L("B1", o), L("B2", o) };
    }

    /// Cáp chôn (cách D): K4 trống thì tra ABB Vol. 2 bảng 11, cột đặt sát nhau, theo số mạch.
    static void ChonDat(ThuKiem k)
    {
        List<string> s = new List<string>();
        for (int i = 1; i <= 7; i++) s.Add(SoVn.VietGon(BangDien.KNhomDat(i), 2));
        k.Chu("DN-4 K4 của 1 đến 7 mạch", string.Join(" ", s.GetRange(0, 6).ToArray()) + " " + double.IsNaN(BangDien.KNhomDat(7)), "1 0,75 0,65 0,6 0,55 0,5 True");
        // Itt = 1,2·200000/(√3·380·0,85·0,93) = 461 ⇒ AT 500. 2 mạch 0,96·0,75: 2 cáp 240 (351·2·0,72 = 505); 4 mạch 0,96·0,6: 3 cáp 185 (304·3·0,576 = 525);
        // 6 mạch 0,96·0,5: 185 còn 437, 3 cáp 240 = 351·3·0,48 = 505,44; vẫn 6 cáp, dừng
        LoDien[] b = HaiBom200(); KqDien q = Tinh(Ds(b), "DN_CACH", "D");
        foreach (LoDien l in b) k.Chu("DN-4 hai bơm 200 kW chôn chung, " + l["DEN"], Chon(l, "AT SOI S") + " " + SoVn.Viet(l.Kq.Ki[4], 2) + " " + SoVn.Viet(l.Kq.IcpK, 2) + " " + Muc(q, PhienDien.KT_CAP), "500 3 240 0,50 505,44 Dat");
        b = HaiBom200(); Tinh(Ds(b), "DN_CACH", "D", "DN_K4", "1");
        k.Chu("DN-4 gõ K4 thì dùng số gõ: 271·2·0,96", Chon(b[0], "SOI S") + " " + SoVn.Viet(b[0].Kq.IcpK, 2), "2 150 520,32");
        LoDien m = LoBom("CACH", "D", "S", "50"); q = Mot(m, "DN_SO_MACH", "7");
        k.Dung("DN-4 trên 6 mạch: ngoài bảng, bảo gõ K4", Thieu(q).Contains("7 mạch") && Thieu(q).Contains("gõ ô Nhóm mạch chôn trong đất") && double.IsNaN(m.Kq.IcpK), Thieu(q));
        k.Dung("DN-4 trên 6 mạch mà đã gõ DN_K4: tính được 144·0,96·0,45", Math.Abs(Mot(LoBom("CACH", "D", "S", "50"), "DN_SO_MACH", "7", "DN_K4", "0,45").Lo[0].Kq.IcpK - 62.208) < 1e-6);
        m = LoBom("CACH", "D", "SOI", "3", "S", "50"); q = Mot(m, "DN_SO_MACH", "1");
        k.Dung("DN-4 gõ 1 mạch mà lộ chôn có 3 cáp ⇒ cảnh báo", Muc(q, PhienDien.KT_XEP) == "CanhBao" && m.Kq.CanhBao.Contains("số cáp song song nhiều hơn số mạch đi chung đã gõ"), Muc(q, PhienDien.KT_XEP));
        m = LoBom("SOI", "3"); Mot(m);
        k.So("DN-4 cáp trong không khí không dùng K4", m.Kq.Ki[4], 1, 0);
        // Cáp chôn và cáp trong không khí đếm riêng. Bơm 200 kW chôn một mình (AT 500): 1 mạch 2×150 (271·2·0,96 = 520) ⇒ 2 mạch, 2×240 = 351·2·0,96·0,75 = 505,44.
        // Hai bơm 132 kW trong ống (AT 315): 2 mạch 2×95 (233·2·0,8·0,91 = 339) ⇒ 4 mạch, 2×120 = 268·2·0,65·0,91 = 317,04
        b = new LoDien[3];
        for (int i = 0; i < 3; i++) b[i] = L("B" + i, "PHA", "3", "P", i == 0 ? "200" : "132", "COS", "0,86", "ETA", "0,94", "L", "45", "CACH", i == 0 ? "D" : "B2");
        q = Tinh(Ds(b));
        k.Chu("DN-4 lộ chôn chỉ đếm cáp chôn", Chon(b[0], "AT SOI S") + " " + SoVn.Viet(b[0].Kq.Ki[4], 2) + " " + SoVn.Viet(b[0].Kq.IcpK, 2) + " " + b[0].Kq.SoMach, "500 2 240 0,75 505,44 2");
        k.Chu("DN-4 lộ trong ống chỉ đếm cáp trong không khí", Chon(b[1], "AT SOI S") + " " + SoVn.Viet(b[1].Kq.Ki[5], 2) + " " + SoVn.Viet(b[1].Kq.IcpK, 2) + " " + b[1].Kq.SoMach, "315 2 120 0,65 317,04 4");
        Tinh(Ds(b), "DN_SO_MACH", "5");
        k.Chu("DN-4 gõ số mạch thì dùng cho cả hai", b[0].Kq.SoMach + " " + b[1].Kq.SoMach + " " + SoVn.Viet(b[0].Kq.Ki[4], 2) + " " + SoVn.Viet(b[1].Kq.Ki[5], 2), "5 5 0,55 0,60");
        // Ba bơm 200 kW chôn: 3 mạch 3×150 (271·3·0,96·0,65 = 507) ⇒ 9 mạch, K4 ngoài bảng: trống dây nhưng vẫn là 3 cáp mỗi lộ
        b = new LoDien[3];
        for (int i = 0; i < 3; i++) b[i] = L("B" + i, "PHA", "3", "P", "200", "COS", "0,86", "ETA", "0,94", "L", "45", "CACH", "D");
        k.Chua("DN-4 lộ chôn ngoài bảng vẫn kể số cáp đã chọn khi đếm mạch", Thieu(Tinh(Ds(b))), "9 mạch, gõ ô Nhóm mạch chôn trong đất");
    }

    /// TCVN 9206:2012 5.10: động cơ chữa cháy lấy hệ số yêu cầu bằng 1.
    static void BomNhuCau(ThuKiem k)
    {
        LoDien l = LoBom("KC", "80"); KqDien q = Mot(l);
        k.Dung("DN-B2 bơm gõ Kc 80 % ⇒ cảnh báo, dẫn 5.10", Muc(q, PhienDien.KT_NHU_CAU) == "CanhBao" && Gc(q, PhienDien.KT_NHU_CAU).StartsWith("Cảnh báo: Bơm chữa cháy.") && Kiem(q, PhienDien.KT_NHU_CAU).CanCu.Contains("5.10") && l.Kq.CanhBao.Exists(delegate(string c) { return c.Contains("100 %"); }), Muc(q, PhienDien.KT_NHU_CAU));
        k.SoTuyetDoi("DN-B2 vẫn tính theo số gõ", l.Kq.Ptt, 29.6, 1e-9);
        k.Chu("DN-B2 Kc trống, Kc 100", Muc(Mot(LoBom()), PhienDien.KT_NHU_CAU) + Muc(Mot(LoBom("KC", "100")), PhienDien.KT_NHU_CAU), "DatDat");
        k.Chu("DN-B2 tên ở ô Tên phụ tải, viết BOM2", Muc(Mot(L("DC1", "TEN", "MÁY BƠM2", "P", "5", "KC", "50", "L", "10")), PhienDien.KT_NHU_CAU), "CanhBao");
        k.Chu("DN-B2 quạt, tủ chưa có lộ con: không xét", Muc(Mot(L("Quạt", "P", "5", "KC", "50", "L", "10")), PhienDien.KT_NHU_CAU) + Muc(Mot(L("Tủ bơm", "LOAI", "TU", "P", "5", "KC", "50", "L", "10")), PhienDien.KT_NHU_CAU), "(không có)(không có)");
    }

    /// QCVN 12 2.2.5.3: PE đi riêng 2,5 mm² có bảo vệ cơ (trong ống, chôn), 4 mm² không có (đi hở).
    static void PeDiHo(ThuKiem k)
    {
        foreach (string s in new string[] { "E 4", "C 4", "B1 2,5", "B2 2,5", "D 2,5" })
        {
            LoDien l = L("A", "P", "1", "L", "10", "CACH", s.Split(' ')[0]); KqDien q = Mot(l);
            k.Chu("DN-E PE máy chọn, dây 2,5 mm², cách " + s.Split(' ')[0], Chon(l, "S PE") + Muc(q, PhienDien.KT_PE), "2,5 " + s.Split(' ')[1] + "Dat");
        }
        LoDien f = L("A", "P", "1", "L", "10", "CACH", "F"); Mot(f);
        k.Chu("DN-E cách F từ 25 mm²: theo Bảng 2", Chon(f, "S PE"), "25 16");
        LoDien g = L("A", "P", "1", "L", "10", "S", "2,5", "PE", "2,5"); KqDien r = Mot(g);
        k.Dung("DN-E gõ PE 2,5 cho cáp trên thang: đủ Bảng 2, dưới 4 ⇒ cảnh báo", Muc(r, PhienDien.KT_PE) == "CanhBao" && g.Kq.CanhBao.Exists(delegate(string c) { return c.StartsWith("dây PE dưới 4 mm²"); }), Muc(r, PhienDien.KT_PE) + string.Join("; ", g.Kq.CanhBao.ToArray()));
        k.Chu("DN-E gõ PE 2,5 cho cáp trong ống ĐẠT", Muc(Mot(L("A", "P", "1", "L", "10", "S", "2,5", "PE", "2,5", "CACH", "B2")), PhienDien.KT_PE), "Dat");
    }

    /// MCCB: cỡ khung từ 100 A; cách B1, F: cáp một lõi.
    static void KhungLoi(ThuKiem k)
    {
        LoDien l = L("A", "P", "1", "L", "10", "TB", "MCCB"); Mot(l);
        k.Chu("DN-K gõ MCCB: AF 100", Chon(l, "AF AT"), "100 10");
        l = L("A", "P", "1", "L", "10"); Mot(l, "DN_SBA", "2500");
        k.Chu("DN-K máy đổi sang MCCB vì ngắn mạch: AF 100", Chon(l, "TB AF AT"), "MCCB 100 10");
        l = L("A", "P", "1", "L", "10", "TB", "MCCB", "AF", "63"); KqDien q = Mot(l);
        k.Chu("DN-K gõ AF thì giữ", Chon(l, "AF") + Muc(q, PhienDien.KT_KHUNG), "63Dat");
        l = LoBom("AT", "125"); Mot(l);
        k.Chu("DN-K MCCB 125 A: AF 125", Chon(l, "TB AF"), "MCCB 125");
        foreach (string s in new string[] { "B1 1C 1C", "F 1C 1C", "B2 2C 3C", "C 2C 3C", "E 2C 3C", "D 2C 3C" })
        {
            string[] o = s.Split(' ');
            LoDien m = L("A", "P", "1", "L", "10", "CACH", o[0]), b = LoBom("CACH", o[0]); Mot(m); Mot(b);
            k.Chu("DN-K lõi máy chọn, cách " + o[0], Chon(m, "LOI") + " " + Chon(b, "LOI") + " " + Chon(b, "N"), o[1] + " " + o[2] + " 0");
        }
        l = L("A", "P", "1", "L", "10", "CACH", "F", "LOI", "2C"); Mot(l);
        k.Chu("DN-K gõ lõi thì giữ", Chon(l, "LOI"), "2C");
        l = L("A", "PHA", "3", "P", "5", "L", "10", "N", "0"); Mot(l);
        k.Chu("DN-K lộ 3 pha gõ không có trung tính: cáp 3 lõi", Chon(l, "LOI"), "3C");
    }

    /// Đổi tên tủ ở ô Đến: các lộ con theo.
    static void DoiTenTu(ThuKiem k)
    {
        PhienDien.Lo.Clear(); PhienDien.Ts.Clear(); PhienDien.BanVe = "";
        PhienDien.DatQuet("a.dwg", Quet(L("TĐ-UT", "TU", "TBA"), L("TTBC", "TU", "TD UT", "P", "0,1"), L("EM", "TU", "TĐ-KUT", "P", "0,2")));
        List<LoDien> lo = PhienDien.Lo;
        PhienDien.DoiDen(lo[0], "TĐ-1");
        k.Chu("DN-Q đổi tên tủ: ô Từ của lộ con theo, lộ khác không", lo[0]["DEN"] + "|" + lo[1]["TU"] + "|" + lo[2]["TU"] + "|" + lo[0]["TU"], "TĐ-1|TĐ-1|TĐ-KUT|TBA");
        k.Dung("DN-Q đổi tên tủ: ghi là ô sửa tay", lo[0].Tay.Contains("DEN") && lo[1].Tay.Contains("TU") && lo[2].Tay.Count == 0);
        PhienDien.DatQuet("a.dwg", Quet(L("TĐ-UT", "TU", "TBA"), L("TTBC", "TU", "TD UT", "P", "0,1")));
        k.Chu("DN-Q quét lại sau khi đổi tên tủ: lộ con vẫn nối", PhienDien.Lo[0]["DEN"] + "|" + PhienDien.Lo[1]["TU"], "TĐ-1|TĐ-1");
        lo = PhienDien.Lo; PhienDien.DoiDen(lo[0], "");
        k.Chu("DN-Q xoá trắng tên tủ: lộ con không thành lộ của tủ nguồn", lo[1]["TU"], "TĐ-1");
        lo.Clear(); lo.AddRange(new LoDien[] { L("T1"), L("T1"), L("A", "TU", "T1"), L("T2") });
        PhienDien.DoiDen(lo[1], "T3");
        k.Chu("DN-Q sửa một trong hai tủ trùng tên: lộ con ở lại với tủ kia", lo[1]["DEN"] + "|" + lo[2]["TU"], "T3|T1");
        PhienDien.DoiDen(lo[0], "T2");
        k.Chu("DN-Q đổi sang tên tủ đang có: không dồn lộ con sang tủ đó", lo[0]["DEN"] + "|" + lo[2]["TU"], "T2|T1");
        lo.Clear(); lo.AddRange(new LoDien[] { L(""), L("B") });
        PhienDien.DoiDen(lo[0], "X");
        k.Chu("DN-Q đặt tên cho lộ mới: lộ để trống ô Từ không bị kéo theo", lo[0]["DEN"] + "|" + lo[1]["TU"], "X|");
        PhienDien.Lo.Clear(); PhienDien.Ts.Clear(); PhienDien.BanVe = ""; PhienDien.LuuY.Clear();
    }

    static string Bg(KqDien q) { return string.Join(" | ", XuatDien.Bang(q).GhiChu.ToArray()); }
    static string O(KqDien q, int hang, int cot) { return XuatDien.Bang(q).O.Find(delegate(ODn o) { return o.Hang == 4 + hang && o.Cot == cot; }).Chu; } // hàng 0 = lộ đầu; cột 35: kết luận dòng, 40: kết luận sụt áp

    /// Ca của lần soát lỗi: ô nhập có thật trên hồ sơ mà trước đây ra ĐẠT hoặc sai số không báo.
    static void LoiSoat(ThuKiem k)
    {
        // cách điện theo tên cáp: DN_CAP khi ô trống. PVC 3 ruột E 35 mm²: 126·0,87 = 109,62 A
        LoDien l = LoBom(); KqDien q = Mot(l, "DN_CAP", "Cu/PVC/PVC-FR");
        k.Chu("DN-R ô Loại cáp trống: cách điện theo tên DN_CAP", Chon(l, "S") + " " + SoVn.Viet(l.Kq.IcpK, 2) + " " + Muc(q, PhienDien.KT_CAP), "35 109,62 Dat");
        l = LoBom(); q = Mot(l, "DN_CACH_DIEN", "PVC");
        k.Dung("DN-R DN_CAP là XLPE mà DN_CACH_DIEN gõ PVC: theo tên cáp, có nhắc cả dưới bảng", Chon(l, "S") == "25" && GhiChu(q).Contains("ô Cách điện mặc định ghi PVC") && Bg(q).Contains("ô Cách điện mặc định ghi PVC"), Chon(l, "S") + Bg(q));
        // 3,5 kW: Idm 19,89, Itt 23,86; PVC 2 ruột B1 2,5 mm² 24·0,87 = 20,88 < 25
        foreach (string t in new string[] { "CV", "CV-FR", "CV/FR", "VV", "Cu/PVC", "cvv" })
        {
            l = L("TTBC", "P", "3,5", "L", "10", "AT", "25", "S", "2,5", "LOI", "1C", "CACH", "B1", "CAP", t); q = Mot(l);
            k.Chu("DN-R cáp " + t + " là PVC", SoVn.Viet(l.Kq.IcpK, 2) + " " + Muc(q, PhienDien.KT_CAP), "20,88 KhongDat");
        }
        foreach (string t in new string[] { "CXV", "CXV-Fr", "Cu/Mica/XLPE/PVC", "Cu/EPR/PVC-FR" }) { l = L("TTBC", "P", "1", "L", "10", "S", "2,5", "CAP", t); q = Mot(l); k.Chu("DN-R cáp " + t + " là XLPE", SoVn.Viet(l.Kq.IcpK, 2) + " " + Muc(q, PhienDien.KT_CAP), "32,76 Dat"); }
        l = L("TTBC", "P", "1", "L", "10", "S", "2,5", "CAP", "Cáp chống cháy 2C"); q = Mot(l);
        k.Dung("DN-R tên cáp không cho biết cách điện: tính theo DN_CACH_DIEN, cảnh báo", SoVn.Viet(l.Kq.IcpK, 2) == "32,76" && Muc(q, PhienDien.KT_CAP) == "CanhBao" && O(q, 0, 35) == "CẢNH BÁO" && Bg(q).Contains("tên cáp không cho biết cách điện"), Muc(q, PhienDien.KT_CAP) + O(q, 0, 35));

        foreach (string t in new string[] { "AVV-FR", "Cáp nhôm AXV/FR", "0,6/1kV Al/XLPE", "LV-ABC 4x50", "AV 1x50", "cap nhom" }) LoiCo(k, "cáp nhôm " + t, Mot(L("A", "P", "1", "L", "1", "CAP", t)), "ô Loại cáp: bảng dòng cho phép chỉ có ruột đồng");
        LoiCo(k, "cáp nhôm ở DN_CAP", Mot(L("A", "P", "1", "L", "1"), "DN_CAP", "Al/XLPE/PVC-FR"), "Loại cáp mặc định: bảng dòng cho phép chỉ có ruột đồng");
        k.Chu("DN-R nhóm A chống cháy không phải nhôm", Loi(Mot(L("A", "P", "1", "L", "1", "CAP", "Cu/XLPE/PVC-FR nhóm A"))) + Loi(Mot(L("A", "P", "1", "L", "1", "CAP", "CXV HALOGEN"))), "");

        // tủ cấp bơm dự phòng 37 kW và bơm bù áp 1,5 kW: lấy 37/0,9 = 41,111; Idm 73,48; 50 mm² r 0,49536: √3·73,4846·0,4·(0,49536·0,85 + 0,08·0,52678) = 23,582 V = 6,206 %
        List<LoDien> lo = Ds(L("TĐ-BƠM 2", "PHA", "3", "L", "400", "S", "50"), LoBom("TU", "TĐ-BƠM 2", "TEN", "Bơm chữa cháy dự phòng", "L", "10"), L("Bơm bù áp", "TU", "TĐ-BƠM 2", "PHA", "3", "P", "1,5", "ETA", "0,8", "L", "10"));
        q = Tinh(lo);
        k.Chu("DN-R động cơ dự phòng lớn hơn tải thường: tủ tính theo nó", Chon(lo[0], "P") + " " + SoVn.Viet(lo[0].Kq.Idm, 2) + " " + SoVn.Viet(lo[0].Kq.CongDon, 3) + " " + Muc(q, PhienDien.KT_SUT_AP), "41,111 73,48 6,206 KhongDat");
        k.Dung("DN-R có nói tủ lấy theo động cơ dự phòng, thuyết minh và bảng", GhiChu(q).Contains("động cơ dự phòng lớn nhất") && Bg(q).Contains("động cơ dự phòng lớn nhất") && q.So.Buoc.Exists(delegate(BuocTinh b) { return b.Nhom.EndsWith("TĐ-BƠM 2") && b.ThaySo == "(37/0,9)·100/100" && b.KyHieu.Contains("dự phòng lớn nhất"); }), GhiChu(q));
        TKPCCC.TinhToan.Thu19_Xuat.BamLai(k, "DN-R tủ theo bơm dự phòng", q.So);

        // 0,5 kW 1 pha: 500/176 = 2,841 A; 2·2,841·0,3·(9,4848·0,8 + 0,06) = 13,036 V = 5,926 %
        l = L("TTBC", "P", "0,5", "L", "300", "LOI", "3C", "S", "2,5"); q = Mot(l);
        k.Chu("DN-R cáp 3 lõi không ghi pha, cực, không phải động cơ: 1 pha", Chon(l, "PHA LOI") + " " + SoVn.Viet(l.Kq.Idm, 2) + " " + SoVn.Viet(l.Kq.DuPt, 2) + " " + Muc(q, PhienDien.KT_SUT_AP), "1 3C 2,84 5,93 KhongDat");
        k.Dung("DN-R cáp 3 lõi: có nhắc đang tính 1 pha", GhiChu(q).Contains("Cáp 3 lõi") && Bg(q).Contains("Cáp 3 lõi"), GhiChu(q));
        l = LoBom("PHA", "", "LOI", "3C"); q = Mot(l); k.Dung("DN-R động cơ 3 lõi vẫn 3 pha", l.Dung("PHA") == "3" && !GhiChu(q).Contains("Cáp 3 lõi"), l.Dung("PHA"));

        // tủ 3 pha chỉ cấp một tải 1 pha 5 kW: Idm 5000/176 = 28,41; 10 mm²: 2·28,409·0,15·(2,3424·0,8 + 0,06) = 16,482 V = 7,492 %; TTBC 6 mm² 2,490 %
        lo = Ds(L("TĐ-T1", "PHA", "3", "L", "150", "S", "10"), L("TTBC", "TU", "TĐ-T1", "PHA", "1", "P", "5", "L", "30", "S", "6")); q = Tinh(lo);
        k.Chu("DN-R tủ 3 pha một tải 1 pha: dòng, sụt áp theo 1 pha", SoVn.Viet(lo[0].Kq.Idm, 2) + " " + SoVn.Viet(lo[0].Kq.DuPt, 2) + " " + SoVn.Viet(lo[1].Kq.CongDon, 2) + " " + Muc(q, PhienDien.KT_SUT_AP), "28,41 7,49 9,98 KhongDat");
        k.Dung("DN-R tủ một tải 1 pha: có nhắc, không nói chia đều ba pha", Bg(q).Contains("chỉ cấp một tải 1 pha") && !GhiChu(q).Contains("chia đều ba pha"), Bg(q));
        TKPCCC.TinhToan.Thu19_Xuat.BamLai(k, "DN-R tủ một tải 1 pha", q.So);
        lo[0]["P"] = "20"; q = Tinh(lo); k.SoTuyetDoi("DN-R gõ P tủ lớn hơn tải đó: còn tải khác, vẫn 3 pha", lo[0].Kq.U, 380, 0); lo[0]["P"] = "";
        lo.Add(L("EX", "TU", "TĐ-T1", "P", "1", "L", "30")); q = Tinh(lo); k.Dung("DN-R tủ hai tải 1 pha: câu chia đều ba pha in cả dưới bảng", lo[0].Kq.U == 380 && Bg(q).Contains("chia đều ba pha: TĐ-T1 (2 lộ 1 pha)"), Bg(q));

        // tủ cấp hai bơm 37 kW, Kc 50 ở lộ tủ
        lo = Ds(L("TĐ-BƠM", "PHA", "3", "L", "150", "KC", "50"), LoBom("TU", "TĐ-BƠM"), LoBom("TU", "TĐ-BƠM")); lo[2]["DEN"] = "Bơm 2"; q = Tinh(lo);
        k.Dung("DN-R tủ cấp bơm gõ Kc 50 ⇒ cảnh báo, chỉ nêu tủ", Muc(q, PhienDien.KT_NHU_CAU) == "CanhBao" && Gc(q, PhienDien.KT_NHU_CAU).StartsWith("Cảnh báo: TĐ-BƠM. "), Gc(q, PhienDien.KT_NHU_CAU));
        lo[0]["KC"] = "100"; k.Chu("DN-R Kc 100: ĐẠT, AT 200, 95 mm²", Muc(Tinh(lo), PhienDien.KT_NHU_CAU) + " " + Chon(lo[0], "AT S"), "Dat 200 95");

        l = L("TĐ1", "PHA", "3", "P", "200", "L", "20", "SOI", "2", "LOI", "4C", "S", "240", "N", "240", "PE", "120"); q = Mot(l);
        k.Dung("DN-R 2x(4x240)+E120: PE gõ là của cả lộ hay mỗi cáp chưa rõ ⇒ cảnh báo; N nằm trong cáp thì không", Muc(q, PhienDien.KT_PE) == "CanhBao" && Muc(q, PhienDien.KT_TRUNG_TINH) == "Dat" && l.Kq.CanhBao.Exists(delegate(string c) { return c.StartsWith("dây PE") && c.Contains("mỗi cáp"); }), Muc(q, PhienDien.KT_PE) + Muc(q, PhienDien.KT_TRUNG_TINH));
        k.Chu("DN-R một cáp, hoặc PE máy chọn: không cảnh báo", Muc(Mot(L("TĐ1", "PHA", "3", "P", "100", "L", "20", "S", "240", "PE", "120")), PhienDien.KT_PE) + Muc(Mot(L("TĐ1", "PHA", "3", "P", "200", "L", "20", "SOI", "2", "S", "240")), PhienDien.KT_PE), "DatDat");
        l = L("TĐ1", "PHA", "3", "P", "100", "L", "20", "SOI", "3", "LOI", "1C", "S", "50", "N", "50", "AT", "250", "CACH", "F"); q = Mot(l, "DN_SO_MACH", "1");
        k.Dung("DN-R cáp một lõi gõ Số cáp 3: có thể là số sợi ba pha ⇒ cảnh báo dòng cho phép, trung tính", Muc(q, PhienDien.KT_CAP) == "CanhBao" && O(q, 0, 35) == "CẢNH BÁO" && Muc(q, PhienDien.KT_TRUNG_TINH) == "CanhBao", Muc(q, PhienDien.KT_CAP) + O(q, 0, 35) + Muc(q, PhienDien.KT_TRUNG_TINH));

        l = LoBom("P", "160", "ETA", "0,93", "L", "250"); q = Mot(l);
        k.Dung("DN-R động cơ thiếu Ikđ/Idm: cảnh báo chưa kiểm khởi động, có dưới bảng", Muc(q, PhienDien.KT_KHOI_DONG) == "CanhBao" && Bg(q).Contains("chưa kiểm lúc khởi động") && double.IsNaN(l.Kq.DuKd), Muc(q, PhienDien.KT_KHOI_DONG));

        // 4C 25 mm² B1 3 ruột 117·0,91 = 106,47; cáp nhiều lõi trong ống là B2: 105·0,91 = 95,55 < 100
        l = L("TĐ1", "PHA", "3", "P", "40", "L", "10", "LOI", "4C", "S", "25", "AT", "100", "CACH", "B1"); q = Mot(l);
        k.Dung("DN-R cáp nhiều lõi với B1 ⇒ cảnh báo", Muc(q, PhienDien.KT_XEP) == "CanhBao" && O(q, 0, 35) == "CẢNH BÁO" && Gc(q, PhienDien.KT_XEP).Contains("B2"), Muc(q, PhienDien.KT_XEP) + O(q, 0, 35));
        k.Chu("DN-R 3C với F; 1C với B1; 4C với B2", Muc(Mot(LoBom("LOI", "3C", "CACH", "F")), PhienDien.KT_XEP) + Muc(Mot(LoBom("LOI", "1C", "CACH", "B1")), PhienDien.KT_XEP) + Muc(Mot(LoBom("LOI", "4C", "CACH", "B2")), PhienDien.KT_XEP), "CanhBaoDatDat");

        // 37 kW, 25 mm², 300 m: 1,674·300/60 = 8,37 %
        l = LoBom("S", "25", "L", "300"); q = Mot(l, "DN_DU_MAX", "10"); PhepKiem ap = Kiem(q, PhienDien.KT_SUT_AP);
        k.Dung("DN-R ngưỡng gõ 10 %, sụt áp 8,37 %: cảnh báo vượt 5 % của QCVN 12, căn cứ không ghi là quy chuẩn", ap.Muc == MucDat.CanhBao && !ap.CanCu.StartsWith("QCVN") && O(q, 0, 40) == "CẢNH BÁO" && Bg(q).Contains("5 % của QCVN 12:2014/BXD 2.1.7") && !q.So.Buoc.Exists(delegate(BuocTinh b) { return b.Ten == "Sụt áp cộng dồn" && b.CanCu.StartsWith("QCVN"); }), ap.Muc + ap.CanCu + O(q, 0, 40));
        k.Chu("DN-R ngưỡng gõ 10 %, sụt áp 1,67 %: đạt cả 5 %", Muc(Mot(LoBom("S", "25"), "DN_DU_MAX", "10"), PhienDien.KT_SUT_AP) + O(Mot(LoBom("S", "25"), "DN_DU_MAX", "10"), 0, 40), "DatĐẠT");
        k.Chu("DN-R quá cả ngưỡng gõ: KHÔNG ĐẠT", Muc(Mot(LoBom("S", "25", "L", "400"), "DN_DU_MAX", "10"), PhienDien.KT_SUT_AP), "KhongDat");

        foreach (string t in new string[] { "DB-1.1;DB-11", "T1.1;T11", "TĐ-1.2;TĐ-12", "L1/2;L12", "CH1.11;CH11.1", "EX1 2;EX12" }) k.Dung("DN-R tên khác nhau: " + t, BangDien.KhoaTen(t.Split(';')[0]) != BangDien.KhoaTen(t.Split(';')[1]));
        foreach (string t in new string[] { "TĐ-1.2;td 1-2", "DB-CH.;DBCH", "T-1;T1", "1.A;1A" }) k.Dung("DN-R vẫn là một tên: " + t, BangDien.KhoaTen(t.Split(';')[0]) == BangDien.KhoaTen(t.Split(';')[1]));
        k.Chu("DN-R hai tủ DB-1.1, DB-11 tính được", Loi(Tinh(Ds(L("DB-1.1", "P", "1", "L", "1"), L("DB-11", "P", "1", "L", "1")))), "");
    }

    static void PhienMoi() { PhienDien.Lo.Clear(); PhienDien.Ts.Clear(); PhienDien.BanVe = ""; PhienDien.LuuY.Clear(); }
    static LoDien LoPhien(string den) { return PhienDien.Lo.Find(delegate(LoDien l) { return l["DEN"] == den; }); }
    static LoDien CuaTu(string tu, string den) { return PhienDien.Lo.Find(delegate(LoDien l) { return l["TU"] == tu && l["DEN"].StartsWith(den); }); }
    static void Go(LoDien l, string ma, string v) { l[ma] = v; l.Tay.Add(ma); }

    /// Quét lại, đổi tên: số đo tay không được sang lộ khác, lộ con không được mất tủ.
    static void LoiPhien(ThuKiem k)
    {
        // hai tủ đều có EX, bản đọc sơ đồ thêm số cho EX thứ hai; vẽ lại đổi thứ tự hai tủ
        KqDocSoDo xuoi = Quet(L("TĐ-T2", "TU", "TBA"), L("TĐ-T3", "TU", "TBA"), L("EX", "TU", "TĐ-T2", "P", "1,2"), DaSo("EX 2", "TU", "TĐ-T3", "P", "0,1"));
        PhienMoi(); PhienDien.DatQuet("a.dwg", xuoi); PhienDien.DatChieuDai("EX", 160, false); PhienDien.DatChieuDai("EX 2", 15, false);
        PhienDien.DatQuet("a.dwg", Quet(L("TĐ-T3", "TU", "TBA"), L("TĐ-T2", "TU", "TBA"), L("EX", "TU", "TĐ-T3", "P", "0,1"), DaSo("EX 2", "TU", "TĐ-T2", "P", "1,2")));
        k.Chu("DN-R đổi thứ tự hai tủ: chiều dài đi theo tủ", CuaTu("TĐ-T2", "EX")["L"] + " " + CuaTu("TĐ-T3", "EX")["L"] + " " + PhienDien.Lo.Count, "160 15 4");
        PhienMoi(); PhienDien.DatQuet("a.dwg", Quet(L("TĐ-T2", "TU", "TBA"), L("TĐ-T3", "TU", "TBA"), L("EX", "TU", "TĐ-T2", "P", "1,2"), DaSo("EX 2", "TU", "TĐ-T3", "P", "0,1")));
        PhienDien.DoiDen(LoPhien("EX"), "EX-T2");
        PhienDien.DatQuet("a.dwg", Quet(L("TĐ-T3", "TU", "TBA"), L("TĐ-T2", "TU", "TBA"), L("EX", "TU", "TĐ-T3", "P", "0,1"), DaSo("EX 2", "TU", "TĐ-T2", "P", "1,2")));
        k.Dung("DN-R đổi tên tay EX thành EX-T2 rồi quét lại: không sinh lộ đôi", PhienDien.Lo.Count == 4 && LoPhien("EX-T2")["P"] == "1,2" && LoPhien("EX")["P"] == "0,1", PhienDien.Lo.Count + LuuY());
        // tên gốc không duy nhất: không khớp theo riêng ô Đến
        PhienMoi(); PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", "TĐ-T2"), DaSo("EX 2", "TU", "TĐ-T3"))); PhienDien.DatChieuDai("EX", 160, false);
        PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", "TĐ-T9")));
        k.Dung("DN-R EX có ở hai tủ, lần sau chỉ còn EX của tủ thứ ba: không chép chiều dài sang", CuaTu("TĐ-T9", "EX")["L"] == "" && CuaTu("TĐ-T2", "EX")["L"] == "160", LuuY());
        PhienMoi(); PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", "T"), DaSo("EX 2", "TU", "T"))); PhienDien.DatChieuDai("EX", 10, false); PhienDien.DatChieuDai("EX 2", 20, false);
        PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", "T"), DaSo("EX 2", "TU", "T"), DaSo("EX 3", "TU", "T")));
        k.Dung("DN-R trong một tủ có thêm lộ cùng tên: lưu ý xem lại L, nêu tên", LuuY().Contains("xem lại L") && LuuY().Contains("EX, EX 2, EX 3"), LuuY());
        PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", "T"), DaSo("EX 2", "TU", "T"), DaSo("EX 3", "TU", "T"))); k.Chu("DN-R số lộ cùng tên không đổi: không nhắc", LuuY(), "");

        // ô Từ trống là tủ nguồn; đổi tên tủ nguồn thì lộ con theo
        PhienMoi(); PhienDien.Lo.AddRange(new LoDien[] { L("Tủ điện tổng", "TU", "TBA", "PHA", "3", "P", "20", "L", "80"), L("BƠM", "PHA", "3", "P", "11", "L", "80", "S", "6"), L("QUẠT", "PHA", "3", "P", "7,5", "L", "80", "S", "6") });
        Dat(PhienDien.DamBaoThamSo(), "DN_SBA", "400"); KqDien q = PhienDien.Tinh(); double truoc = LoPhien("BƠM").Kq.CongDon; string mucTruoc = Muc(q, PhienDien.KT_SUT_AP);
        PhienDien.DoiDen(PhienDien.Lo[0], "MSB"); q = PhienDien.Tinh();
        k.Dung("DN-R đổi tên tủ nguồn: lộ để trống ô Từ vẫn sau tủ đó, 5,13 % KHÔNG ĐẠT", SoVn.Viet(truoc, 2) == "5,13" && mucTruoc == "KhongDat" && Math.Abs(LoPhien("BƠM").Kq.CongDon - truoc) < 1e-9 && LoPhien("BƠM")["TU"] == "MSB" && LoPhien("BƠM").Tay.Contains("TU"), truoc + " → " + LoPhien("BƠM").Kq.CongDon + " " + LoPhien("BƠM")["TU"]);
        PhienDien.DoiDen(PhienDien.Lo[0], ""); PhienDien.DoiDen(PhienDien.Lo[0], "TĐ-A");
        k.Chu("DN-R xoá trắng tên tủ rồi gõ tên mới: lộ con theo", LoPhien("BƠM")["TU"] + " " + LoPhien("QUẠT")["TU"], "TĐ-A TĐ-A");

        // sơ đồ không ghi tủ cấp
        PhienMoi(); PhienDien.DatQuet("a.dwg", Quet(L("TĐ-1", "PHA", "1"), L("TTBC", "TU", "TĐ-1", "P", "0,1"))); PhienDien.DatChieuDai("TĐ-1", 20, false); PhienDien.DatChieuDai("TTBC", 20, false); q = PhienDien.Tinh();
        k.Dung("DN-R quét về không có tủ cấp: chưa nối nguồn, cảnh báo ở lộ đó và lộ con", !PhienDien.Lo[0].Kq.DuPhiaTren && !PhienDien.Lo[1].Kq.DuPhiaTren && Muc(q, PhienDien.KT_PHIA_TREN) == "CanhBao" && double.IsNaN(PhienDien.Lo[0].Kq.IkDau) && Gc(q, PhienDien.KT_PHIA_TREN).Contains("gõ ô Từ") && Bg(q).Contains("gõ ô Từ"), Gc(q, PhienDien.KT_PHIA_TREN));
        k.Dung("DN-R thuyết minh nói sơ đồ không ghi tủ cấp, không ghi là Tủ điện tổng", q.So.Buoc.Exists(delegate(BuocTinh b) { return b.KyHieu.Contains("CHƯA kể") && b.KyHieu.Contains("ô Từ"); }) && !q.So.Buoc.Exists(delegate(BuocTinh b) { return b.Nhom.Contains("Tủ điện tổng"); }));
        Thu19_Xuat.BamLai(k, "DN-R không rõ tủ cấp", q.So);
        Go(PhienDien.Lo[0], "TU", "Tủ điện tổng"); q = PhienDien.Tinh();
        k.Dung("DN-R gõ ô Từ thì hết cảnh báo", Muc(q, PhienDien.KT_PHIA_TREN) == "Dat" && !double.IsNaN(PhienDien.Lo[0].Kq.IkDau), Muc(q, PhienDien.KT_PHIA_TREN));
        PhienMoi(); LoDien them = L("TTBC", "P", "0,1", "L", "20"); them.ThemTay = true; PhienDien.Lo.Add(them); k.Chu("DN-R lộ thêm tay để trống ô Từ: tủ nguồn", Muc(PhienDien.Tinh(), PhienDien.KT_PHIA_TREN), "Dat");

        // đổi tên tủ bằng tay, bản vẽ thêm lộ dưới tên cũ
        PhienMoi(); PhienDien.DatQuet("a.dwg", Quet(L("TĐ-UT", "TU", "TBA", "PHA", "3"), L("QUẠT", "TU", "TĐ-UT", "PHA", "3", "P", "5,8"))); PhienDien.DoiDen(LoPhien("TĐ-UT"), "TĐ-1");
        PhienDien.DatQuet("a.dwg", Quet(L("TĐ-UT", "TU", "TBA", "PHA", "3"), L("QUẠT", "TU", "TĐ-UT", "PHA", "3", "P", "5,8"), L("BƠM", "TU", "TĐ-UT", "PHA", "3", "P", "22")));
        PhienDien.Tinh(); k.Chu("DN-R lộ mới dưới tên tủ cũ: về tủ đã đổi tên, P 27,8", LoPhien("BƠM")["TU"] + " " + LoPhien("TĐ-1").Dung("P"), "TĐ-1 27,8");
        PhienDien.DatQuet("a.dwg", Quet(L("QUẠT", "TU", "TĐ-UT", "PHA", "3", "P", "5,8"), L("BƠM", "TU", "TĐ-UT", "PHA", "3", "P", "22")));
        k.Dung("DN-R lộ cấp tủ không có trong vùng quét, được giữ: lộ con vẫn theo tên mới", LoPhien("TĐ-1") != null && LoPhien("BƠM")["TU"] == "TĐ-1", LoPhien("BƠM")["TU"]);

        // cộng chiều dài khi ô L không đọc được
        PhienMoi(); PhienDien.Lo.Add(L("A", "P", "1"));
        foreach (string s in new string[] { "0,05 km", "khoảng 50" }) { PhienDien.Lo[0]["L"] = s; bool duoc = PhienDien.DatChieuDai("A", 12.5, true); k.Dung("DN-R cộng vào ô L \"" + s + "\": không ghi, báo sửa", !duoc && PhienDien.Lo[0]["L"] == s && LuuY().Contains("ô L"), PhienDien.Lo[0]["L"] + LuuY()); }
        PhienDien.Lo[0]["L"] = "50 m"; k.Dung("DN-R 50 m + 12,5", PhienDien.DatChieuDai("A", 12.5, true) && PhienDien.Lo[0]["L"] == "62,5", PhienDien.Lo[0]["L"]);
        PhienDien.Lo[0]["L"] = "khoảng 50"; k.Dung("DN-R thay số thì ghi được", PhienDien.DatChieuDai("A", 12.5, false) && PhienDien.Lo[0]["L"] == "12,5", PhienDien.Lo[0]["L"]);

        // bản vẽ chuyển lộ sang tủ khác, chiều dài gõ tay là của tuyến cũ
        PhienMoi(); PhienDien.DatQuet("a.dwg", Quet(L("TTBC", "TU", "TĐ-1", "P", "0,1"), L("TT 2", "TU", "TĐ-1", "P", "0,1"))); PhienDien.DatChieuDai("TTBC", 50, false);
        PhienDien.DatQuet("a.dwg", Quet(L("TTBC", "TU", "TĐ-2", "P", "0,1"), L("TT 2", "TU", "TĐ-2", "P", "0,1")));
        k.Dung("DN-R đổi tủ cấp, giữ L gõ tay: lưu ý tên lộ, tủ cũ, tủ mới, số đo", PhienDien.Lo[0]["L"] == "50" && PhienDien.LuuY.Exists(delegate(string s) { return s.Contains("TTBC") && s.Contains("TĐ-1") && s.Contains("TĐ-2") && s.Contains("50"); }) && !LuuY().Contains("TT 2"), LuuY());
        PhienMoi(); PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", "T1", "P", "0,1"))); PhienDien.DatChieuDai("EX", 30, false); PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", "T2", "P", "0,1")));
        k.Dung("DN-R quét vùng T1 rồi vùng T2: EX của T2 mang L của T1 thì phải nói", LuuY().Contains("EX") && LuuY().Contains("T1") && LuuY().Contains("30"), LuuY());

        // lộ không còn trên bản vẽ
        PhienMoi(); PhienDien.DatQuet("a.dwg", Quet(L("TĐ", "TU", "TBA", "PHA", "3"), L("QUẠT CŨ", "TU", "TĐ", "PHA", "3", "P", "11"), L("QUẠT", "TU", "TĐ", "PHA", "3", "P", "5"))); PhienDien.DatChieuDai("QUẠT CŨ", 30, false);
        PhienDien.DatQuet("a.dwg", Quet(L("TĐ", "TU", "TBA", "PHA", "3"), L("QUẠT", "TU", "TĐ", "PHA", "3", "P", "5"))); PhienDien.DatChieuDai("TĐ", 30, false); PhienDien.DatChieuDai("QUẠT", 30, false); q = PhienDien.Tinh();
        k.Dung("DN-R lộ giữ lại vì gõ tay: thuyết minh và bảng nói không có trong vùng vừa quét", GhiChu(q).Contains("Lộ không có trong vùng vừa quét, giữ theo số gõ tay: QUẠT CŨ.") && Bg(q).Contains("Lộ không có trong vùng vừa quét, giữ theo số gõ tay: QUẠT CŨ."), GhiChu(q));
        PhienDien.DatQuet("a.dwg", Quet(L("TĐ", "TU", "TBA", "PHA", "3"), L("QUẠT CŨ", "TU", "TĐ", "PHA", "3", "P", "11"), L("QUẠT", "TU", "TĐ", "PHA", "3", "P", "5"))); k.Dung("DN-R lộ có lại trên bản vẽ: hết câu đó", !GhiChu(PhienDien.Tinh()).Contains("không có trong vùng vừa quét"));

        // lộ giữ lại trùng tên lộ vừa đọc: đổi tên kèm tủ cũ, bảng vẫn ra kết quả
        KqDocSoDo mot = Quet(L("TĐ-T1", "TU", "TBA"), L("TĐ-T2", "TU", "TBA"), L("EX", "TU", "TĐ-T1", "P", "0,1"), DaSo("EX 2", "TU", "TĐ-T2", "P", "0,2"));
        PhienMoi(); PhienDien.DatQuet("a.dwg", mot); PhienDien.DatChieuDai("EX", 160, false); PhienDien.DatChieuDai("EX 2", 15, false);
        PhienDien.DatQuet("a.dwg", Quet(L("TĐ-T2", "TU", "TBA"), L("EX", "TU", "TĐ-T2", "P", "0,2"))); q = PhienDien.Tinh();
        k.Dung("DN-R bỏ tủ TĐ-T1 đã đo EX: vẫn ra bảng, EX cũ mang tên tủ cũ, chiều dài đúng chủ", Loi(q) == "" && q.So != null && LoPhien("EX")["L"] == "15" && LoPhien("EX (TĐ-T1)")["L"] == "160" && LuuY().Contains("EX (TĐ-T1)") && Bg(q).Contains("EX (TĐ-T1)"), Loi(q) + LuuY());
        PhienDien.DatQuet("a.dwg", Quet(L("TĐ-T1", "TU", "TBA"), L("TĐ-T2", "TU", "TBA"), L("EX", "TU", "TĐ-T1", "P", "0,1"), DaSo("EX 2", "TU", "TĐ-T2", "P", "0,2"))); q = PhienDien.Tinh();
        k.Dung("DN-R TĐ-T1 có lại: về đúng lộ, không sinh lộ đôi", Loi(q) == "" && PhienDien.Lo.Count == 4 && CuaTu("TĐ-T1", "EX")["L"] == "160" && CuaTu("TĐ-T2", "EX")["L"] == "15" && !GhiChu(q).Contains("không có trong vùng vừa quét"), Loi(q) + PhienDien.Lo.Count);
        PhienMoi();
        for (int lan = 0; lan < 4; lan++) // quét tầng 1, 2, 1, 2, mỗi tầng hai EX, đo hết sau hai lần đầu
        {
            string tu = lan % 2 == 0 ? "TĐ-T1" : "TĐ-T2";
            PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", tu, "P", "0,1"), DaSo("EX 2", "TU", tu, "P", "0,1"))); q = PhienDien.Tinh();
            if (lan < 2) { PhienDien.DatChieuDai("EX", 10 * lan + 11, false); PhienDien.DatChieuDai("EX 2", 10 * lan + 12, false); }
            k.Dung("DN-R quét từng tầng, mỗi tầng hai EX, lần " + (lan + 1) + ": ra bảng", Loi(q) == "" && PhienDien.Lo.Count == (lan == 0 ? 2 : 4), Loi(q) + PhienDien.Lo.Count);
        }
        string dai = ""; foreach (string tu in new string[] { "TĐ-T1", "TĐ-T2" }) foreach (string ex in new string[] { "EX", "EX 2" }) dai += PhienDien.Lo.Find(delegate(LoDien x) { return x["TU"] == tu && x.DenQuet == ex; })["L"] + " ";
        k.Chu("DN-R bốn lần quét: chiều dài đúng chủ", dai, "11 12 21 22 ");
        // tủ giữ lại trùng tên: lộ con giữ lại đi theo nó, lộ con không sửa tay vẫn bỏ
        PhienMoi(); PhienDien.DatQuet("a.dwg", Quet(L("TĐ", "TU", "A"), DaSo("TĐ 2", "TU", "B"), L("X", "TU", "TĐ", "P", "1"), L("Y", "TU", "TĐ", "P", "1"))); PhienDien.DatChieuDai("TĐ", 30, false); PhienDien.DatChieuDai("Y", 9, false);
        PhienDien.DatQuet("a.dwg", Quet(L("TĐ", "TU", "B"), L("Z", "TU", "TĐ", "P", "1"))); q = PhienDien.Tinh();
        k.Dung("DN-R tủ giữ lại đổi tên: lộ con của nó theo, lộ con của tủ vừa đọc thì không, lộ không sửa tay vẫn bỏ", Loi(q) == "" && LoPhien("Y")["TU"] == "TĐ (A)" && LoPhien("Z")["TU"] == "TĐ" && LoPhien("X") == null && LuuY().Contains("đã bỏ lộ: X."), Loi(q) + LuuY());
        PhienMoi(); them = L("EX", "TU", "TĐ-T1", "P", "0,1", "L", "7"); them.ThemTay = true; PhienDien.Lo.Add(them);
        PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", "TĐ-T2", "P", "0,1"), DaSo("EX 2", "TU", "TĐ-T3", "P", "0,1"))); q = PhienDien.Tinh();
        k.Dung("DN-R lộ thêm tay trùng tên lộ vừa đọc: cũng đổi tên, có lưu ý", Loi(q) == "" && LoPhien("EX (TĐ-T1)") == them && LuuY().Contains("EX (TĐ-T1)"), Loi(q) + LuuY());
        PhienMoi();
    }

    /// Lộ bộ đọc sơ đồ đã thêm số vì trùng tên: DaSo("EX 2") là lộ EX thứ hai trên bản vẽ.
    static LoDien DaSo(string den, params string[] o) { LoDien l = L(den, o); l.DenGoc = den.Substring(0, den.LastIndexOf(' ')); return l; }

    /// Đợt soát 4.
    static void Dot4(ThuKiem k)
    {
        // tên thật trên bản vẽ có số: QUẠT, QUẠT 2, QUẠT 3 không phải số do máy thêm
        PhienMoi(); PhienDien.DatQuet("a.dwg", Quet(L("QUẠT", "TU", "TĐ-1", "P", "0,1"), L("QUẠT 2", "TU", "TĐ-1", "P", "1,2"), L("QUẠT 3", "TU", "TĐ-1", "P", "0,3")));
        PhienDien.DatChieuDai("QUẠT", 10, false); PhienDien.DatChieuDai("QUẠT 2", 160, false); PhienDien.DatChieuDai("QUẠT 3", 30, false);
        PhienDien.DatQuet("a.dwg", Quet(L("QUẠT", "TU", "TĐ-1", "P", "0,1"), L("QUẠT 3", "TU", "TĐ-1", "P", "0,3"), L("QUẠT 2", "TU", "TĐ-1", "P", "1,2")));
        k.Chu("DN-4D a: đổi chỗ QUẠT 2, QUẠT 3, chiều dài theo tên", LoPhien("QUẠT")["L"] + " " + LoPhien("QUẠT 2")["L"] + " " + LoPhien("QUẠT 3")["L"] + LuuY(), "10 160 30");
        PhienMoi(); PhienDien.DatQuet("a.dwg", Quet(L("QUẠT", "TU", "TĐ-1", "P", "1"), L("QUẠT 1", "TU", "TĐ-2", "P", "1"), L("QUẠT 2", "TU", "TĐ-2", "P", "1"))); PhienDien.DatChieuDai("QUẠT 1", 11, false); PhienDien.DatChieuDai("QUẠT 2", 22, false);
        PhienDien.DatQuet("a.dwg", Quet(L("QUẠT 1", "TU", "TĐ-2", "P", "1"), L("QUẠT 2", "TU", "TĐ-2", "P", "1"))); KqDien q = PhienDien.Tinh();
        k.Dung("DN-4D b: bỏ QUẠT của TĐ-1, QUẠT 2 giữ L, không thành hai dòng", Loi(q) == "" && PhienDien.Lo.Count == 2 && LoPhien("QUẠT 1")["L"] == "11" && LoPhien("QUẠT 2")["L"] == "22", Loi(q) + PhienDien.Lo.Count + LuuY());
        PhienMoi(); PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", "T1", "P", "1"), L("EX 2", "TU", "T2", "P", "1"), L("EX 3", "TU", "T3", "P", "1"))); PhienDien.DatChieuDai("EX 3", 77, false);
        PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", "T1", "P", "1"), L("EX 3", "TU", "T3", "P", "1"))); q = PhienDien.Tinh();
        k.Dung("DN-4D c: bỏ T2, EX 3 giữ 77 m", Loi(q) == "" && PhienDien.Lo.Count == 2 && LoPhien("EX 3")["L"] == "77", Loi(q) + PhienDien.Lo.Count + LuuY());

        // số lộ cùng tên: bản vẽ không đổi thì chỉ nhắc một lần, kể cả khi còn lộ giữ lại
        PhienMoi(); PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", "T"), DaSo("EX 2", "TU", "T"))); PhienDien.DatChieuDai("EX", 10, false); PhienDien.DatChieuDai("EX 2", 20, false);
        PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", "T"))); k.Chua("DN-4D bớt một EX: nhắc 2 thành 1", LuuY(), "đổi từ 2 thành 1");
        PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", "T"))); k.Dung("DN-4D quét lại, bản vẽ như cũ: không nhắc nữa", !LuuY().Contains("đổi từ"), LuuY());
        PhienDien.DatQuet("a.dwg", Quet(L("X", "TU", "T2"))); PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", "T"))); k.Dung("DN-4D quét vùng khác rồi quét lại vùng đó: không nhắc", !LuuY().Contains("đổi từ"), LuuY());
        PhienDien.DatQuet("a.dwg", Quet(L("X", "TU", "T2"))); PhienDien.DatQuet("a.dwg", Quet(L("EX", "TU", "T"), DaSo("EX 2", "TU", "T"), DaSo("EX 3", "TU", "T"))); k.Chua("DN-4D qua vùng khác, quay lại thấy thêm EX: vẫn nhắc", LuuY(), "đổi từ 1 thành 3");

        // vùng quét không có chữ kVA
        KqDocSoDo khong = Quet(L("A", "TU", "TBA", "P", "1")); khong.SBa = double.NaN;
        PhienMoi(); PhienDien.DatQuet("a.dwg", khong); k.Chu("DN-4D chưa từng có kVA: không nhắc", LuuY(), "");
        PhienDien.DatQuet("a.dwg", Quet(L("A", "TU", "TBA", "P", "1"))); PhienDien.DatQuet("a.dwg", khong);
        k.Dung("DN-4D không thấy chữ kVA: giữ số lần quét trước, có lưu ý nêu số", PhienDien.Tim(PhienDien.Ts, "DN_SBA").GiaTri == "2.500" && LuuY().Contains("2.500 kVA"), LuuY());
        Dat(PhienDien.Ts, "DN_SBA", "1000"); PhienDien.DatQuet("a.dwg", khong); k.Chu("DN-4D kVA gõ tay: không nhắc", LuuY(), ""); PhienMoi();

        foreach (string t in new string[] { "ALU/XLPE/PVC", "Aluminium/XLPE", "ALUMINUM", "AXLPE/PVC", "CXV nhôm A", "cáp nhom 4x95" }) LoiCo(k, "cáp nhôm " + t, Mot(L("A", "P", "1", "L", "1", "CAP", t)), "chỉ có ruột đồng");
        foreach (string t in new string[] { "CXV/FR CHONG CHAY NHOM A", "CXV-FR nhom B", "CXV-FR (NHOM C)", "Cu/MICA/XLPE" }) k.Chu("DN-4D không phải cáp nhôm: " + t, Loi(Mot(L("A", "P", "1", "L", "1", "CAP", t))), "");
        foreach (string t in new string[] { "Cu/XLPE halogen free;CanhBao", "LSZH halogen-free;CanhBao", "CXV-FRLS;Dat", "CXV/FR halogen free;Dat", "CXV-Fr;Dat" }) k.Chu("DN-4D cáp chống cháy: " + t.Split(';')[0], Muc(Mot(L("BƠM", "P", "1", "L", "1", "CAP", t.Split(';')[0])), PhienDien.KT_CAP_CHAY), t.Split(';')[1]);
        q = Mot(L("A", "P", "0,5", "L", "20", "S", "4", "PE", "4", "CAP", "Cu/FR"), "DN_SBA", "400");
        k.Dung("DN-4D câu cảnh báo có chữ XLPE không làm bước Chọn dây PE thành CẢNH BÁO", q.So.Buoc.Exists(delegate(BuocTinh b) { return b.Ten == "Chọn dây PE" && b.Muc == MucDat.Dat; }) && Muc(q, PhienDien.KT_PE) == "Dat");

        // không cỡ dây nào đủ: B2 lớn nhất 120 mm², 6 cáp không chịu nổi 1600 A dù L = 0,1 m
        string thieu = Thieu(TinhMau(Ds(L("TĐ", "PHA", "3", "LOAI", "TU", "P", "600", "L", "0,1", "AT", "1600"))));
        k.Dung("DN-4D thiếu cỡ dây vì dòng điện: không nói sụt áp, chỉ lối ra", thieu.Contains("AT 1.600 A") && !thieu.Contains("sụt áp") && thieu.Contains("Cách lắp") && thieu.Contains("Số cáp") && thieu.Contains("Dây pha"), thieu);
        thieu = Thieu(Mot(L("TTBC", "P", "30", "L", "5000"))); k.Dung("DN-4D thiếu cỡ dây vì sụt áp: có nói", thieu.Contains("sụt áp cộng dồn ≤ 5 %") && thieu.Contains("Số cáp"), thieu);

        // số in ra cạnh ngưỡng. 1,5 mm² B2: 22·0,7098 = 15,6 A < 16
        LoDien l = L("A", "P", "0,5", "L", "10", "S", "1,5", "AT", "16", "LOAI", "DEN"); q = TinhMau(Ds(l), "DN_SO_MACH", "8");
        k.Chu("DN-4D Icp·K 15,6 A với AT 16 A: không in 16", O(q, 0, 33) + " " + O(q, 0, 35), "15,6 KHÔNG ĐẠT");
        l = LoBom("S", "25"); Mot(l); l = LoBom("S", "25", "L", (60 * 5.003 / l.Kq.CongDon).ToString("0.####", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',')); q = Mot(l);
        k.Dung("DN-4D sụt áp 5,003 %: phép kiểm không in 5,00 %", Muc(q, PhienDien.KT_SUT_AP) == "KhongDat" && Kiem(q, PhienDien.KT_SUT_AP).GiaTri.EndsWith(": 5,003 %"), Kiem(q, PhienDien.KT_SUT_AP).GiaTri);
        l = L("A", "P", "1", "L", "10", "S", "1,5", "CACH", "B1", "CAP", "Cu/PVC-FR", "LOAI", "DEN"); q = Mot(l); k.Chu("DN-4D Icp 17,5 in đủ số lẻ", O(q, 0, 24), "17,5");
        // tủ gộp hai động cơ 132 kW, η 0,9125: 132/0,9125·2 = 289,315
        List<LoDien> lo = Ds(L("TĐ", "PHA", "3", "L", "20"), L("BƠM 1", "TU", "TĐ", "PHA", "3", "P", "132", "ETA", "0,9125", "L", "30"), L("BƠM 2", "TU", "TĐ", "PHA", "3", "P", "132", "ETA", "0,9125", "L", "30")); q = Tinh(lo);
        k.Dung("DN-4D η in đủ số", q.So.Buoc.Exists(delegate(BuocTinh b) { return b.ThaySo == "(132/0,9125 + 132/0,9125)·100/100" && b.KetQua == "289,315"; })); Thu19_Xuat.BamLai(k, "DN-4D tủ hai động cơ", q.So);
        Thu19_Xuat.BamLai(k, "DN-4D P 0,09355 kW", Mot(L("A", "P", "0,09355", "L", "10")).So);

        // không trung tính: chặn bằng ngắn mạch hai pha. Như ca DN-I: Ik 3 pha 14 017 A; √3/2·14 017 = 12 139 A; ABB: 304/(0,054·5/50) = 56 296 A
        l = LoBom("L", "5", "S", "50"); q = Mot(l, "DN_SBA", "400", "DN_UK", "4"); BuocTinh bm = q.So.Buoc.Find(delegate(BuocTinh x) { return x.Ten.StartsWith("Dòng ngắn mạch nhỏ nhất"); });
        k.SoTuyetDoi("DN-4D Ik nhỏ nhất không trung tính ≤ ngắn mạch hai pha", l.Kq.IkMin, 12139, 2);
        k.Dung("DN-4D bước tính nói ngắn mạch hai pha", bm.KyHieu.Contains("hai pha") && bm.ThaySo.EndsWith("= 56.296; lấy √3/2·14.017"), bm.KyHieu + " | " + bm.ThaySo);

        // tải 1 pha nằm sau tủ con
        lo = Ds(L("TĐT", "PHA", "3", "L", "150", "S", "16"), L("TĐ-T1", "TU", "TĐT", "PHA", "3", "L", "50", "S", "25"), L("TĐ-T2", "TU", "TĐT", "PHA", "3", "L", "50", "S", "25"), L("A", "TU", "TĐ-T1", "PHA", "1", "P", "5", "L", "20"), L("B", "TU", "TĐ-T2", "PHA", "1", "P", "5", "L", "20"));
        k.Chua("DN-4D hai tủ con, mỗi tủ một tải 1 pha", GhiChu(Tinh(lo)), "chia đều ba pha: TĐT (2 lộ 1 pha).");
        lo.RemoveAt(2); lo[3]["TU"] = "TĐ-T1"; k.Chua("DN-4D hai tải 1 pha sau một tủ con: nhắc cả hai tủ", GhiChu(Tinh(lo)), "chia đều ba pha: TĐT (2 lộ 1 pha), TĐ-T1 (2 lộ 1 pha).");
        k.Dung("DN-4D gợi ý ô Từ: lộ gõ tay, lộ quét về", CotLo.Tim("TU").GoiY.Contains("gõ tay") && CotLo.Tim("TU").GoiY.Contains("chưa rõ tủ cấp"), CotLo.Tim("TU").GoiY);
    }

    static KqDocSoDo Quet(params LoDien[] lo) { KqDocSoDo q = new KqDocSoDo(); q.Lo.AddRange(lo); q.SBa = 2500; return q; }
    static string LuuY() { return string.Join(" | ", PhienDien.LuuY.ToArray()); }

    static void QuetLai(ThuKiem k)
    {
        PhienDien.Lo.Clear(); PhienDien.Ts.Clear(); PhienDien.BanVe = "";
        LoDien tay = L("Lộ thêm", "P", "1", "L", "5"); tay.ThemTay = true;
        PhienDien.Lo.Add(tay);
        PhienDien.DatQuet("a.dwg", Quet(L("TTBC", "TU", "TĐ-UT", "P", "0,093", "AT", "10"), L("EX", "TU", "TĐ-UT", "P", "0,051"), L("EM", "TU", "TĐ-UT", "P", "0,24")));
        k.Dung("DN-Q quét lần đầu giữ lộ thêm tay", PhienDien.Lo.Count == 4 && PhienDien.Lo[3] == tay && PhienDien.LuuY.Count == 0, LuuY());
        ThamSo s = PhienDien.Tim(PhienDien.Ts, "DN_SBA");
        k.Dung("DN-Q máy biến áp lấy từ sơ đồ", s.GiaTri == "2.500" && s.Nguon == NguonSo.BanVe && s.So() == 2500, s.GiaTri);
        k.Dung("DN-Q ghi chiều dài, tên viết khác kiểu", PhienDien.DatChieuDai("ttbc", 50, false) && PhienDien.DatChieuDai("TTBC", 12.5, true) && PhienDien.Lo[0]["L"] == "62,5" && PhienDien.Lo[0].Tay.Contains("L"), PhienDien.Lo[0]["L"]);
        k.Dung("DN-Q chiều dài trên 1000 m đọc lại đúng", PhienDien.DatChieuDai("EX", 1234, false) && Math.Abs(SoVn.DocSoNhap(PhienDien.Lo[1]["L"]) - 1234) < 1e-9, PhienDien.Lo[1]["L"]);
        k.Dung("DN-Q không có lộ đó", !PhienDien.DatChieuDai("XYZ", 1, false) && !PhienDien.DatChieuDai("", 1, false));
        PhienDien.Lo[0]["P"] = "0,1"; PhienDien.Lo[0].Tay.Add("P");
        PhienDien.Lo[1]["DEN"] = "EX-1"; PhienDien.Lo[1].Tay.Add("DEN");
        s.GiaTri = "1000"; s.Nguon = NguonSo.Nhap;
        PhienDien.DatQuet("A.DWG", Quet(L("TTBC", "TU", "TD UT", "P", "0,095", "AT", "16")));
        k.Dung("DN-Q quét lại: ô sửa tay giữ, ô khác theo bản vẽ", PhienDien.Lo[0]["P"] == "0,1" && PhienDien.Lo[0]["L"] == "62,5" && PhienDien.Lo[0]["AT"] == "16" && LuuY().Contains("TTBC: giữ ô sửa tay P = 0,1 (bản vẽ 0,095)."), LuuY());
        k.Dung("DN-Q lộ có ô sửa tay mà bản vẽ không còn: giữ, báo; lộ không sửa: bỏ, báo", PhienDien.Lo.Count == 3 && PhienDien.Lo[1]["DEN"] == "EX-1" && LuuY().Contains("EX-1: không có trong vùng vừa quét") && LuuY().Contains("đã bỏ lộ: EM."), LuuY());
        k.Chu("DN-Q công suất máy biến áp gõ tay không bị đè", s.GiaTri, "1000");
        PhienDien.DatQuet("a.dwg", Quet(L("TTBC", "TU", "TĐ-UT", "P", "0,093"), L("EX", "TU", "TĐ-UT", "P", "0,051")));
        k.Dung("DN-Q đổi tên lộ bằng tay rồi quét lại: không sinh lộ thứ hai", PhienDien.Lo.Count == 3 && PhienDien.Lo[1]["DEN"] == "EX-1" && PhienDien.Lo[1]["P"] == "0,051", PhienDien.Lo.Count.ToString());
        KqDien q = PhienDien.Tinh();
        k.Dung("DN-Q thuyết minh kể ô sửa tay, lộ thêm tay", q.So != null && q.So.GhiChu.Exists(delegate(string g) { return g.Contains("TTBC (P = 0,1)"); }) && q.So.GhiChu.Exists(delegate(string g) { return g.Contains("Lộ thêm tay, không có trên sơ đồ: Lộ thêm"); }), Loi(q));
        PhienDien.Lo.Clear(); PhienDien.DatQuet("a.dwg", Quet(L("A", "TU", "T", "P", "1"))); // A bị đổi tên tay thành B, bản vẽ mới có thêm một lộ B thật đứng trước
        PhienDien.Lo[0]["DEN"] = "B"; PhienDien.Lo[0].Tay.Add("DEN"); PhienDien.DatChieuDai("B", 77, false);
        PhienDien.DatQuet("a.dwg", Quet(L("B", "TU", "T", "P", "2"), L("A", "TU", "T", "P", "1")));
        k.Dung("DN-Q ô sửa tay về đúng lộ gốc, không sang lộ mới trùng tên", PhienDien.Lo.Count == 2 && PhienDien.Lo[0]["L"] == "" && PhienDien.Lo[1]["L"] == "77", PhienDien.Lo[0]["L"] + "/" + PhienDien.Lo[1]["L"]);
        PhienDien.Lo.Clear(); PhienDien.DatQuet("a.dwg", Quet(L("A", "TU", "TỦ ĐIỆN 1", "P", "1"))); PhienDien.DatChieuDai("A", 33, false);
        PhienDien.DatQuet("a.dwg", Quet(L("A", "TU", "TĐ-UT", "P", "1")));
        k.Dung("DN-Q bản vẽ đổi tên tủ: chiều dài đã đo theo lộ cùng ô Đến, không sinh hai lộ", PhienDien.Lo.Count == 1 && PhienDien.Lo[0]["L"] == "33" && PhienDien.Lo[0]["TU"] == "TĐ-UT", PhienDien.Lo.Count + " " + LuuY());
        PhienDien.Lo.Clear(); LoDien t0 = L("A", "P", "9", "L", "5"); t0.ThemTay = true; PhienDien.Lo.Add(t0);
        PhienDien.DatQuet("a.dwg", Quet(L("A", "TU", "TĐ-UT", "P", "1")));
        k.Dung("DN-Q lộ gõ tay không ghi tủ cấp, bản vẽ có lộ cùng tên: gộp, giữ ô gõ", PhienDien.Lo.Count == 1 && PhienDien.Lo[0]["P"] == "9" && PhienDien.Lo[0]["TU"] == "TĐ-UT", PhienDien.Lo.Count.ToString());
        PhienDien.DatQuet("b.dwg", Quet(L("X", "P", "1")));
        k.Dung("DN-Q bản vẽ khác: bỏ hết số cũ, có báo", PhienDien.Lo.Count == 1 && LuuY().Contains("Đã bỏ số liệu gõ tay của ") && PhienDien.Tim(PhienDien.Ts, "DN_SBA").GiaTri == "2.500", LuuY());
        PhienDien.Lo.Clear(); PhienDien.Ts.Clear(); PhienDien.BanVe = ""; PhienDien.LuuY.Clear();
    }

    /// Đích của nút ?: mọi ô DN_*, mọi cột bảng lộ có dòng ở mục 3 của file tri thức; mặc định ghi trong đó đúng mặc định trong mã.
    static void TriThuc(ThuKiem k)
    {
        string f = TimDuLieu.FileTriThuc(PhienDien.TRI_THUC);
        if (!k.Dung("DN-MD có " + PhienDien.TRI_THUC, f != null)) return;
        string md = File.ReadAllText(f, System.Text.Encoding.UTF8), html = MdHtml.DoiThan(md);
        List<string> thieu = new List<string>();
        foreach (ThamSo t in PhienDien.TaoMacDinh()) thieu.Add(t.Ma);
        foreach (CotLo c in CotLo.Ds) thieu.Add(c.Ma);
        thieu.RemoveAll(delegate(string m) { return html.Contains("id=\"r-" + ChuVn.Slug(m) + "\""); });
        k.Dung("DN-MD mọi mã có dòng trong bảng mục 3 (nút ?)", thieu.Count == 0, string.Join(", ", thieu.ToArray()));
        foreach (ThamSo t in PhienDien.TaoMacDinh())
        {
            Match m = Regex.Match(md, @"\| `" + t.Ma + @"` \|([^\r\n]*)");
            if (t.GiaTriMacDinh.Length == 0 || !m.Success) continue;
            k.Chu("DN-MD mặc định " + t.Ma + " trong trợ giúp = trong mã", m.Groups[1].Value.Split('|')[4].Trim(), t.GiaTriMacDinh);
        }
    }
}
