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
        k.NguyenVan("DN-JSON", DocJson.Doc(TimDuLieu.FileDuLieu(PhienDien.DU_LIEU)), 11);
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
    static KqDien Tinh(List<LoDien> lo, params string[] ts) { return PhienDien.Tinh(lo, Ts(ts), "thu.dwg"); }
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
        k.Chua("DN-P chôn đất PVC 65 °C: thiếu, gõ K1", Thieu(Mot(LoBom("CACH", "D", "S", "50"), "DN_CACH_DIEN", "PVC", "DN_CAP", "Cu/FR", "DN_NHIET_DAT", "65")), "DN_K1");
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
        LoiCo(k, "ô Từ trống mà Đến là tủ nguồn", Mot(L("Tủ điện tổng", "P", "1", "L", "1")), "ô Từ: để trống là tủ nguồn (DN_NGUON), trùng với ô Đến");
        LoiCo(k, "3 pha mà 2 cực", Mot(L("B", "PHA", "3", "CUC", "2", "P", "1", "L", "1")), "ô Pole");
        LoiCo(k, "L gõ chữ", Mot(L("TTBC", "P", "1", "L", "5x20")), "Lộ TTBC, ô L: \"5x20\" không đọc được");
        LoiCo(k, "L ngoài miền", Mot(L("TTBC", "P", "1", "L", "9000")), "Lộ TTBC, ô L: 9000 ngoài miền [0,1; 5.000]");
        LoiCo(k, "số cực lẻ", Mot(L("A", "P", "1", "L", "1", "CUC", "2,5")), "ô Pole: 2,5 phải là số nguyên");
        LoiCo(k, "giá trị lạ ở ô chọn", Mot(L("A", "P", "1", "L", "1", "CACH", "G")), "ô Cách lắp: \"G\" không có trong danh sách");
        LoiCo(k, "cáp nhôm", Mot(L("A", "P", "1", "L", "1", "CAP", "Al/XLPE/PVC")), "chỉ có ruột đồng");
        LoiCo(k, "tham số ngoài miền", Mot(L("A", "P", "1", "L", "1"), "DN_COS", "2"), "(DN_COS)");
        LoiCo(k, "tham số xoá trắng", Mot(L("A", "P", "1", "L", "1"), "DN_U1", ""), "Thiếu: Điện áp pha (DN_U1)");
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
        k.Chua("DN-S PVC 65 °C", Thieu(Mot(L("A", "P", "1", "L", "1"), "DN_CACH_DIEN", "PVC", "DN_NHIET", "65")), "cách điện PVC không có hệ số ở 65 °C");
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
        k.Chu("DN-G bơm dự phòng không cộng: P = 37/0,9; AT vẫn lớn hơn AT của bơm dự phòng 125", Chon(lo[0], "P AT") + " " + lo[2].Dung("AT"), "41,111 160 125");
        k.Dung("DN-G lưu ý nêu tên lộ dự phòng", GhiChu(q).Contains("dự phòng") && GhiChu(q).Contains("Bơm 2") && GhiChu(q).Contains("5.9") && lo[2].Kq.DuPhong && !lo[1].Kq.DuPhong, GhiChu(q));
        lo[0]["P"] = "42";
        k.Chu("DN-G công suất lộ tổng so với cùng tổng đó", Muc(Tinh(lo), PhienDien.KT_TONG_P), "Dat");
        lo = Ds(L("TĐ-B", "L", "10"), dp); q = Tinh(lo);
        k.Dung("DN-G tủ chỉ cấp bơm dự phòng: vẫn tính đủ 45/0,9 = 50 kW để chọn dây", lo[0].Dung("P") == "50" && !dp.Kq.DuPhong && !GhiChu(q).Contains("5.9"), lo[0].Dung("P"));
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
        k.Dung("DN-Q lộ có ô sửa tay mà bản vẽ không còn: giữ, báo; lộ không sửa: bỏ, báo", PhienDien.Lo.Count == 3 && PhienDien.Lo[1]["DEN"] == "EX-1" && LuuY().Contains("EX-1: bản vẽ không còn lộ này") && LuuY().Contains("đã bỏ lộ: EM."), LuuY());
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
