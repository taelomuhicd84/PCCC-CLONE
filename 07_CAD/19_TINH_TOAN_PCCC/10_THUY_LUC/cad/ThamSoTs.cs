// ThamSoTs.cs — lưới tham số chế độ TÍNH NHANH (mã TS_* mục 3.9 KE_HOACH_THUY_LUC.md) ↔ TsSoLieu / TsMatBang.
// Số người dùng gõ kiểu VN ("3,5"); ô ngoài miền Min/Max ⇒ lỗi kèm gợi ý; ô bắt buộc trống ⇒ "Thiếu: <Tên> (<Mã>)".
// A ống nhánh họng KHÔNG cho gõ: tra Bảng B.1 theo DN + độ nhám (PB tieu-chuan N11).
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public static class ThamSoTs
    {
        static readonly string[] CO_KHONG = { "Không", "Có" };
        static readonly string[] NHOM = { "1", "2", "3", "4.1", "5", "6", "7" };
        static readonly string[] NHOM_MB = { "1", "2", "3", "4.1" };          // sơ bộ = F1 lõi TS (chỉ Bảng 1 / 3)
        internal static readonly string[] DO_NHAM = { "lớn nhất", "vừa", "nhỏ nhất" };   // 3 cột A của Bảng B.1
        static readonly string[] DOI_XUNG = { "Tự nhận", "Đối xứng", "Không đối xứng" };
        static readonly string[] MANG = { "Vòng (½ Q mỗi nửa, B.2.12)", "Cụt (cả Q)" };
        static readonly string[] K_DV = { "gpm/psi^0,5", "l/(s·MPa^0,5)" };

        static ThamSo O(List<ThamSo> ds, string ma, string nhom, string ten, string ky, string dv, string gt, NguonSo ng, double min, double max, string canCu, string ghiChu)
        {
            ThamSo t = new ThamSo();
            t.Ma = ma; t.Nhom = nhom; t.Ten = ten; t.KyHieu = ky; t.DonVi = dv; t.GiaTri = gt; t.GiaTriMacDinh = gt; t.Nguon = t.NguonTrong = ng;
            t.Min = min; t.Max = max; t.CanCu = canCu ?? ""; t.GhiChu = ghiChu ?? "";
            ds.Add(t);
            return t;
        }
        static ThamSo C(List<ThamSo> ds, string ma, string nhom, string ten, string[] chon, string gt, string canCu, string ghiChu)
        {
            ThamSo t = O(ds, ma, nhom, ten, "", "", gt, NguonSo.MacDinh, double.NaN, double.NaN, canCu, ghiChu);
            t.LuaChon = chon;
            return t;
        }

        public static List<ThamSo> TaoMacDinh()
        {
            List<ThamSo> d = new List<ThamSo>();
            const string TK = "Thiết kế", DP = "Đầu phun", BO = "Bơm, bể", HO = "Họng", MB = "Sơ bộ (mặt bằng)";
            ThamSo tK = O(d, "TS_K", DP, "Hệ số K đầu phun", "K", "theo TS_K_DV", "5,6", NguonSo.MacDinh, double.NaN, double.NaN, "TCVN 7336:2021 B.2.2 (K lấy từ tài liệu kỹ thuật)", "Mặc định 5,6 gpm/psi^0,5 như chế độ Theo bản vẽ; kiểm catalogue đầu phun. Gõ kèm đơn vị được (80lpm). K theo B.2.2 (q1 = 10·K·√P) thì nhập 10 × K với đơn vị l/(s·MPa^0,5)");
            tK.Kiem = delegate { return KGhiChu.LoiNhap(tK.GiaTri, DvK(d), Chu(d, "TS_K_DV")); };
            C(d, "TS_K_DV", DP, "Đơn vị K", K_DV, K_DV[0], "định nghĩa đơn vị (q = K·√P)", "l/(s·MPa^0,5) ở đây là K dạng q = K·√P = 10 × K của TCVN 7336:2021 B.2.2 (q1 = 10·K·√P, cùng nhãn đơn vị): K catalogue ghi theo B.2.2 thì nhân 10 trước khi nhập");
            O(d, "TS_Q1", DP, "Lưu lượng đầu chủ đạo", "q1", "l/s", "", NguonSo.Tinh, 0, 500, "quy tắc người dùng 05/11: q1 = Ω·i", "Trống = Ω·i_min (Ω = Stt/n hoặc a_n·a_d)");
            O(d, "TS_QMIN", TK, "Lưu lượng tối thiểu Q_H", "Q_min", "l/s", "", NguonSo.Thieu, 0, 500, "TCVN 7336:2021 Bảng 1/2/3, B.3.1", "Trống + chọn nhóm 1–4.1 ⇒ tra Bảng 1 (phòng < 10 m)");
            O(d, "TS_Z", BO, "Chênh cao đầu chủ đạo – trục bơm Z = H/100", "Z (MPa)", "MPa", "", NguonSo.Thieu, -2.5, 2.5, "TCVN 7336:2021 B.3.9", "Gõ theo MPa: cao 15 m thì gõ 0,15");
            O(d, "TS_PH", BO, "Áp đầu vào bơm", "P_H", "MPa", "", NguonSo.MacDinh, -2.5, 2.5, "TCVN 7336:2021 B.3.9", "Trống = 0");
            C(d, "TS_NGOAI_DIEN", BO, "Thuộc diện cấp nước chữa cháy ngoài nhà", CO_KHONG, "Không", "QCVN 10:2025/BCA 2.3.1, 2.3.2, Bảng C.1",
                "Có = loại nhà, quy mô có trong Bảng C.1 và không được miễn theo 2.3.2 (trụ / bến lấy nước trong 400 m đủ lưu lượng) ⇒ cộng Q ngoài vào Q bơm");
            O(d, "TS_Q_NGOAI", BO, "Lưu lượng chữa cháy ngoài nhà chung bơm", "Q_ngoài", "l/s", "0", NguonSo.MacDinh, 0, 500, "QCVN 10:2025/BCA H.1.2 (Bảng H.2–H.4), H.1.5.3; TCVN 7336:2021 B.3.8",
                "Chỉ cộng khi TS_NGOAI_DIEN = Có");
            O(d, "TS_P_VAN", BO, "Tổn thất cụm van báo động HCB2", "P_van", "MPa", "", NguonSo.MacDinh, 0, 2.5, "tập huấn C07 (catalogue van) — CHƯA CÓ NGUYÊN VĂN", "Khi Sửa R4: B.3.13 đã gồm tổn thất bộ điều khiển trong 20 %");
            C(d, "TS_CONG_P_VAN", BO, "Cộng P_van ngoài 20 % (chỉ khi Sửa R4)", CO_KHONG, "Không", "TCVN 7336:2021 B.3.13", "");
            ThamSo nh = C(d, "TS_NHOM", TK, "Nhóm nguy cơ phát sinh cháy", NHOM, "", "TCVN 7336:2021 Phụ lục A", "Phòng KHO trong cơ sở nhóm 1 lấy theo nhóm 2 (PL A CT3)");
            nh.Nguon = NguonSo.Thieu;
            O(d, "TS_S", TK, "Diện tích tính toán tối thiểu", "S", "m²", "", NguonSo.MacDinh, 0, 10000, "TCVN 7336:2021 Bảng 1", "Trống + nhóm 1–4.1 ⇒ Bảng 1");
            O(d, "TS_STT", TK, "Diện tích bảo vệ thực tế", "S_tt", "m²", "", NguonSo.MacDinh, 0, 10000, "TCVN 7336:2021 Bảng 1 CT5", "Trống = S");
            O(d, "TS_N", TK, "Số đầu phun vùng tính", "n", "đầu", "", NguonSo.MacDinh, 0, 10000, "quy tắc người dùng 05/11", "");
            O(d, "TS_IMIN", TK, "Cường độ phun tối thiểu", "i_min", "l/(s·m²)", "", NguonSo.MacDinh, 0, 1, "TCVN 7336:2021 Bảng 1", "Trống + nhóm 1–4.1 ⇒ Bảng 1");
            C(d, "TS_DOI_XUNG", TK, "Hai nhánh hàng I", DOI_XUNG, DOI_XUNG[0], "TCVN 7336:2021 B.2.10 / B.2.11", "Tự nhận: nhánh phải trống hoặc giống trái ⇒ đối xứng");
            C(d, "TS_MOT_PHIA", TK, "Đầu phun chỉ một phía ống phân phối", CO_KHONG, "Không", "TCVN 7336:2021 B.2.10", "");
            C(d, "TS_MANG", TK, "Ống từ vùng tính về bơm", MANG, MANG[0], "TCVN 7336:2021 B.2.12", "");
            C(d, "TS_VT_RIENG", HO, "Họng vách tường mạch riêng", CO_KHONG, "Không", "Excel mẫu H181", "");
            C(d, "TS_SUA_R4", TK, "Sửa R4 (L2–L6, Ω theo bố trí, bể Bảng 1, không P_van)", CO_KHONG, "Có", "KE_HOACH_THUY_LUC.md mục 4.11", "Tắt = như web (Excel mẫu), trừ đổi MPa ra m và Q ngoài nhà");
            ThamSoTl.ChiNhanNguyen(O(d, "TS_HONG_SO_TIA", HO, "Số tia", "n_t", "tia", "", NguonSo.MacDinh, 0, 10, "QCVN 10:2025 Bảng H.5/H.6", "Trống = không có họng"));
            O(d, "TS_HONG_Q_TIA", HO, "Lưu lượng 1 lăng (Bảng H.7)", "q_tia", "l/s", "", NguonSo.MacDinh, 0, 500, "QCVN 10:2025 Bảng H.7", "");
            O(d, "TS_HONG_Q_TIA_H6", HO, "Lưu lượng tối thiểu 1 tia (Bảng H.5/H.6)", "q_H6", "l/s", "2,5", NguonSo.MacDinh, 0, 500, "QCVN 10:2025 Bảng H.5/H.6; quy tắc người dùng 01/11", "");
            O(d, "TS_HONG_P_LANG", HO, "Áp tại họng (Bảng H.7)", "P_lăng", "MPa", "", NguonSo.MacDinh, 0, 2.5, "QCVN 10:2025 Bảng H.7", "");
            O(d, "TS_HONG_L_VOI", HO, "Chiều dài cuộn vòi", "L_vòi", "m", "20", NguonSo.MacDinh, 0, 2000, "quy tắc người dùng 29/10", "");
            O(d, "TS_HONG_KP", HO, "Sức cản vòi", "K_p", "—", "", NguonSo.MacDinh, 0, 10, "TCVN 4513:1988 6.19", "Trống = vòi DN50 (0,012)");
            O(d, "TS_HONG_L1", HO, "Ống nhánh họng 1 — dài", "L_1", "m", "0", NguonSo.MacDinh, 0, 2000, "", "");
            O(d, "TS_HONG_DN1", HO, "Ống nhánh họng 1 — DN (A tra Bảng B.1)", "DN_1", "mm", "", NguonSo.MacDinh, 15, 350, "TCVN 7336:2021 Bảng B.1", "");
            O(d, "TS_HONG_L2", HO, "Ống nhánh họng 2 — dài", "L_2", "m", "0", NguonSo.MacDinh, 0, 2000, "", "");
            O(d, "TS_HONG_DN2", HO, "Ống nhánh họng 2 — DN (A tra Bảng B.1)", "DN_2", "mm", "", NguonSo.MacDinh, 15, 350, "TCVN 7336:2021 Bảng B.1", "");
            C(d, "TS_DO_NHAM", HO, "Độ nhám ống (cột A Bảng B.1)", DO_NHAM, DO_NHAM[0], "TCVN 7336:2021 Bảng B.1", "");
            ThamSo mbN = C(d, "TS_MB_NHOM", MB, "Nhóm nguy cơ (sơ bộ)", NHOM_MB, "", "TCVN 7336:2021 Phụ lục A", ""); mbN.Nguon = NguonSo.Thieu;
            O(d, "TS_MB_CAO", MB, "Chiều cao phòng", "H", "m", "", NguonSo.Thieu, 0, 60, "TCVN 7336:2021 Bảng 1 CT4, Bảng 3", "");
            ThamSo tKMb = O(d, "TS_MB_K", MB, "K đầu phun", "K", "gpm/psi^0,5", "5,6", NguonSo.MacDinh, double.NaN, double.NaN, "TCVN 7336:2021 B.2.2 (K lấy từ tài liệu kỹ thuật)", "Gõ kèm đơn vị được (80lpm)");
            tKMb.Kiem = delegate { return KGhiChu.LoiNhap(tKMb.GiaTri, "gpm", tKMb.DonVi); };
            O(d, "TS_MB_KC", MB, "Khoảng cách đầu phun", "a", "m", "", NguonSo.MacDinh, 0, 2000, "TCVN 7336:2021 Bảng 1", "Trống = min(L_max, ⌊√Ω_max·10⌋/10)");
            O(d, "TS_MB_DAU_NHANH", MB, "Số đầu mỗi nhánh", "m", "đầu", "3", NguonSo.MacDinh, 1, 100, "như web", "");
            O(d, "TS_MB_L_BOM", MB, "Chiều dài ống chính về bơm", "L", "m", "", NguonSo.Thieu, 0, 2000, "", "");
            O(d, "TS_MB_Z", MB, "Chênh cao đầu chủ đạo – trục bơm", "Z", "m", "", NguonSo.Thieu, -50, 300, "TCVN 7336:2021 B.3.9", "");
            O(d, "TS_MB_PH", MB, "Áp đầu vào bơm", "P_H", "MPa", "", NguonSo.MacDinh, -2.5, 2.5, "", "Trống = 0");
            C(d, "TS_MB_VONG", MB, "Ống về bơm mạch vòng", CO_KHONG, "Không", "TCVN 7336:2021 B.2.12", "");
            return d;
        }

        // ---------- đọc ô ----------
        internal static string Chu(List<ThamSo> ds, string ma) { ThamSo t = ThamSoTl.Tim(ds, ma); return t == null || t.GiaTri == null ? "" : t.GiaTri.Trim(); }
        static string DvK(List<ThamSo> ds) { return Chu(ds, "TS_K_DV") == K_DV[1] ? "loi" : "gpm"; }
        static double SoTuy(List<ThamSo> ds, string ma, List<string> loi)
        {
            ThamSo t = ThamSoTl.Tim(ds, ma);
            if (t == null || string.IsNullOrEmpty(t.GiaTri) || t.GiaTri.Trim() == "") return double.NaN;
            string nm = t.NgoaiMien();
            if (nm != "") { loi.Add(nm + (t.Kiem != null ? "" : t.DonVi == "MPa" ? " (ô này theo MPa: 15 m = 0,15 MPa)" : " (đơn vị " + t.DonVi + ")") + " (" + ma + ")"); return double.NaN; }
            double x = t.So();
            if (double.IsNaN(x)) loi.Add(t.Ten + " (" + ma + "): \"" + t.GiaTri + "\" không phải số");
            return x;
        }
        static double SoCan(List<ThamSo> ds, string ma, List<string> loi)
        {
            ThamSo t = ThamSoTl.Tim(ds, ma);
            double x = SoTuy(ds, ma, loi);
            if (double.IsNaN(x) && t != null && (t.GiaTri ?? "").Trim() == "") loi.Add("Thiếu: " + t.Ten + " (" + ma + ")");
            return x;
        }
        static bool Co(List<ThamSo> ds, string ma) { return Chu(ds, ma) == "Có"; }

        /// Câu của lõi tính viết số có dấu chấm thập phân, plugin đọc "2.033" là 2 033 ⇒ đổi sang dấu phẩy; số điều (5.1.4, B.3.14) và nhóm 4.1 giữ nguyên.
        public static string SoKieuVn(string s) { return Regex.Replace(s ?? "", @"(?<![\w.]|[Nn]hóm )(\d+)\.(\d+)(?!\.?\d)", "$1,$2"); }

        static List<TsDoan> ChepDoan(List<TsDoan> ds, string ten, List<string> loi)
        {
            if (ds == null) return null;
            List<TsDoan> kq = new List<TsDoan>();
            for (int i = 0; i < ds.Count; i++)
            {
                TsDoan d = ds[i];
                if (d == null) continue;
                if (d.Dn <= 0) { loi.Add(ten + " dòng " + (i + 1) + ": thiếu DN"); continue; }
                if (!(d.L > 0)) { loi.Add(ten + " dòng " + (i + 1) + ": chiều dài L phải > 0"); continue; }
                TsDoan x = d.SaoChep();
                if (double.IsNaN(x.Kt))
                {
                    if (Bang7336.OngMacDinh("khi_nuoc", x.Dn) == null)
                        loi.Add(ten + " dòng " + (i + 1) + ": DN" + x.Dn + " không có trong Bảng B.2 (ống thép dẫn khí và nước) — ghi K_T");
                }
                else if (double.IsNaN(x.D))
                    foreach (HangB2 h in Bang7336.CacHangB2(null, x.Dn))   // L4: d trong theo hàng B.2 khớp K_T ghi đè
                        if (Math.Abs(h.Kt - x.Kt) < 1e-9 * Math.Max(1, h.Kt)) { x.D = h.DTrong(); break; }
                kq.Add(x);
            }
            return kq;
        }

        public static TsSoLieu DocVao(List<ThamSo> ds, List<TsDoan> trai, List<TsDoan> phai, List<TsDoan> chinh, List<TsDoan> vong, List<string> loi)
        {
            if (loi == null) loi = new List<string>();
            TsSoLieu s = new TsSoLieu();
            double k = SoCan(ds, "TS_K", loi);
            if (DvK(ds) == "gpm" && KGhiChu.LaSoTran(Chu(ds, "TS_K"))) s.KGpm = k; else if (!double.IsNaN(k)) s.K = KGhiChu.DocNhap(Chu(ds, "TS_K"), DvK(ds));
            ThamSo tk = ThamSoTl.Tim(ds, "TS_K");
            if (tk != null && tk.Nguon == NguonSo.MacDinh) s.CanhBaoVao.Add("K đầu phun đang là số mặc định " + tk.GiaTri + " " + Chu(ds, "TS_K_DV") + ": kiểm catalogue đầu phun rồi nhập K (TCVN 7336:2021 B.2.2)");
            s.SuaR4 = Co(ds, "TS_SUA_R4");
            s.CongPVan = Co(ds, "TS_CONG_P_VAN");
            string nhom = Chu(ds, "TS_NHOM");
            s.Nhom = nhom == "" ? "" : "Nhóm " + nhom;
            ThongSoBang ts = null;
            if (nhom != "")
            {
                ts = Bang7336.TraNhom(nhom, double.NaN, double.NaN);
                if (ts.Loi != "" || double.IsNaN(ts.I)) ts = null;   // nhóm 5–7, 4.2: nhập tay Q_min, S, i
            }
            s.QMin = SoTuy(ds, "TS_QMIN", loi);
            if (double.IsNaN(s.QMin) && ts != null) s.QMin = ts.Q;
            if (double.IsNaN(s.QMin) && Chu(ds, "TS_QMIN") == "") loi.Add("Thiếu: Lưu lượng tối thiểu Q_H (TS_QMIN)");
            s.Z = SoCan(ds, "TS_Z", loi);
            s.PH = SoTuy(ds, "TS_PH", loi);
            s.QNgoai = SoTuy(ds, "TS_Q_NGOAI", loi);
            bool dien = Co(ds, "TS_NGOAI_DIEN");   // 9.3 #12: chỉ cộng khi thuộc diện
            string nhac = HongBom.NhacNgoai(dien, s.QNgoai, s.SuaR4 ? LoiTs.T_NGOAI_H : LoiTs.T_NGOAI_H_TS, "TS_NGOAI_DIEN", "tính nhanh: cố định",
                s.SuaR4 ? "tính vào Q bơm" : "chỉ cộng vào nhánh Q_min của Q bơm như Excel mẫu (TS_SUA_R4 = Không), Q bơm có thể THIẾU");
            if (nhac != "") s.CanhBaoVao.Add(nhac);
            if (!dien && s.QNgoai > 0) s.QNgoai = double.NaN;   // NaN ⇒ GhiRa giữ số người dùng nhập trên lưới
            s.PVan = SoTuy(ds, "TS_P_VAN", loi);
            s.S = SoTuy(ds, "TS_S", loi); if (double.IsNaN(s.S) && ts != null && Chu(ds, "TS_S") == "") s.S = ts.S;
            s.STt = SoTuy(ds, "TS_STT", loi);
            s.N = SoTuy(ds, "TS_N", loi);
            s.IMin = SoTuy(ds, "TS_IMIN", loi); if (double.IsNaN(s.IMin) && ts != null && Chu(ds, "TS_IMIN") == "") s.IMin = ts.I;
            string dx = Chu(ds, "TS_DOI_XUNG");
            if (dx == DOI_XUNG[1]) s.DoiXung = true; else if (dx == DOI_XUNG[2]) s.DoiXung = false;
            s.MotPhia = Co(ds, "TS_MOT_PHIA");
            s.Mang = Chu(ds, "TS_MANG") == MANG[1] ? "cut" : "vong";
            s.VtRieng = Co(ds, "TS_VT_RIENG");

            s.NhanhTrai = ChepDoan(trai, "Nhánh trái", loi) ?? new List<TsDoan>();
            List<TsDoan> p = ChepDoan(phai, "Nhánh phải", loi);
            s.NhanhPhai = p == null || p.Count == 0 ? null : p;
            s.OngChinh = ChepDoan(chinh, "Ống chính", loi) ?? new List<TsDoan>();
            List<TsDoan> v = ChepDoan(vong, "Vòng / ống về bơm", loi);
            s.Vong = v == null || v.Count == 0 ? null : v;
            if (s.NhanhTrai.Count == 0) loi.Add("Thiếu: nhánh trái (lưới TS_DOAN_TRAI)");
            if (s.DoiXung == false && !s.MotPhia && s.NhanhPhai == null) loi.Add("Chọn \"Không đối xứng\" nhưng thiếu nhánh phải (lưới TS_DOAN_PHAI)");

            // q1: trống ⇒ Ω·i_min (Ω = Stt/n, hoặc a_n·a_d từ đoạn nhánh trái 1 × ống chính 1)
            s.Q1 = SoTuy(ds, "TS_Q1", loi);
            if (double.IsNaN(s.Q1) && Chu(ds, "TS_Q1") == "")
            {
                double om = double.NaN;
                if (s.STt > 0 && s.N > 0) om = s.STt / s.N;
                else if (s.NhanhTrai.Count >= 2 && s.OngChinh.Count >= 1) om = s.NhanhTrai[0].L * s.OngChinh[0].L;
                if (om > 0 && s.IMin > 0) s.Q1 = om * s.IMin;
                else loi.Add("Thiếu: Lưu lượng đầu chủ đạo (TS_Q1) — hoặc nhập i_min và Stt, n / đủ đoạn để tính Ω·i");
            }

            double soTia = SoTuy(ds, "TS_HONG_SO_TIA", loi);
            if (soTia > 0)
            {
                TsHong h = new TsHong();
                h.SoTia = soTia;
                h.QTia = SoCan(ds, "TS_HONG_Q_TIA", loi);
                h.QTiaH6 = SoTuy(ds, "TS_HONG_Q_TIA_H6", loi);
                h.PLang = SoCan(ds, "TS_HONG_P_LANG", loi);
                h.LVoi = Z(SoTuy(ds, "TS_HONG_L_VOI", loi));
                h.Kp = Z(SoTuy(ds, "TS_HONG_KP", loi));
                int cot = Array.IndexOf(DO_NHAM, Chu(ds, "TS_DO_NHAM")); if (cot < 0) cot = 0;
                h.L1 = Z(SoTuy(ds, "TS_HONG_L1", loi)); h.A1 = ATra(ds, "TS_HONG_DN1", cot, h.L1, loi);
                h.L2 = Z(SoTuy(ds, "TS_HONG_L2", loi)); h.A2 = ATra(ds, "TS_HONG_DN2", cot, h.L2, loi);
                s.Hong = h;
            }
            return s;
        }
        static double Z(double x) { return double.IsNaN(x) ? 0 : x; }
        static double ATra(List<ThamSo> ds, string ma, int cot, double l, List<string> loi)
        {
            double dn = SoTuy(ds, ma, loi);
            if (double.IsNaN(dn)) { if (l > 0) loi.Add("Thiếu: DN ống nhánh họng (" + ma + ") để tra A Bảng B.1"); return 0; }
            HangB1 b = Bang7336.B1((int)Math.Round(dn));
            if (b == null || double.IsNaN(b.A[cot]))
            {
                loi.Add("Bảng B.1 TCVN 7336:2021 không có A cho DN" + (int)Math.Round(dn) + " (độ nhám " + DO_NHAM[cot] + ") — " + ma);
                return 0;
            }
            return b.A[cot];
        }

        public static TsMatBang DocMatBang(List<ThamSo> ds, List<string> loi)
        {
            if (loi == null) loi = new List<string>();
            TsMatBang m = new TsMatBang();
            m.Nhom = Chu(ds, "TS_MB_NHOM");
            if (m.Nhom == "") loi.Add("Thiếu: Nhóm nguy cơ (sơ bộ) (TS_MB_NHOM)");
            else if (Array.IndexOf(NHOM_MB, m.Nhom) < 0) loi.Add("Sơ bộ chỉ có nhóm 1, 2, 3, 4.1 (Bảng 1 / 3 TCVN 7336:2021) (TS_MB_NHOM)");
            m.CaoPhong = SoCan(ds, "TS_MB_CAO", loi);
            m.KGpm = SoTuy(ds, "TS_MB_K", loi);
            if (!double.IsNaN(m.KGpm) && !KGhiChu.LaSoTran(Chu(ds, "TS_MB_K"))) m.KGpm = KGhiChu.DocNhap(Chu(ds, "TS_MB_K"), "gpm") / Bang7336.DoiK(1, "gpm");
            m.KhoangCach = SoTuy(ds, "TS_MB_KC", loi);
            double dm = SoTuy(ds, "TS_MB_DAU_NHANH", loi);
            m.DauMoiNhanh = double.IsNaN(dm) ? 3 : (int)Math.Round(dm);
            m.LOngChinhDenBom = SoCan(ds, "TS_MB_L_BOM", loi);
            m.ZM = SoCan(ds, "TS_MB_Z", loi);
            m.PH = SoTuy(ds, "TS_MB_PH", loi);
            m.Vong = Co(ds, "TS_MB_VONG");
            return m;
        }

        // Sau "q1 đạt Qmin" / "Sơ bộ" / "Chọn số đầu": đưa số về lưới (ô đổi ⇒ Nguon Tinh). Lưới đoạn UI lấy thẳng từ sl.
        public static void GhiRa(TsSoLieu sl, List<ThamSo> ds)
        {
            if (sl == null || ds == null) return;
            if (!double.IsNaN(sl.K)) { Dat(ds, "TS_K", sl.K, 6); DatChu(ds, "TS_K_DV", K_DV[1]); }
            else if (!double.IsNaN(sl.KGpm)) { Dat(ds, "TS_K", sl.KGpm, 6); DatChu(ds, "TS_K_DV", K_DV[0]); }
            Dat(ds, "TS_Q1", sl.Q1, 3); Dat(ds, "TS_QMIN", sl.QMin, 3); Dat(ds, "TS_Z", sl.Z, 4); Dat(ds, "TS_PH", sl.PH, 4);
            Dat(ds, "TS_Q_NGOAI", sl.QNgoai, 3); Dat(ds, "TS_P_VAN", sl.PVan, 4);
            Dat(ds, "TS_S", sl.S, 2); Dat(ds, "TS_STT", sl.STt, 2); Dat(ds, "TS_N", sl.N, 0); Dat(ds, "TS_IMIN", sl.IMin, 4);
            string ma = Bang7336.MaNhom(sl.Nhom);
            if (Array.IndexOf(NHOM, ma) >= 0) DatChu(ds, "TS_NHOM", ma);
            DatChu(ds, "TS_DOI_XUNG", sl.DoiXung.HasValue ? (sl.DoiXung.Value ? DOI_XUNG[1] : DOI_XUNG[2])
                : sl.DoiXungChu != null ? (System.Text.RegularExpressions.Regex.IsMatch(sl.DoiXungChu.Trim(), "^đối xứng", System.Text.RegularExpressions.RegexOptions.IgnoreCase) ? DOI_XUNG[1] : DOI_XUNG[2])
                : DOI_XUNG[0]);
            DatChu(ds, "TS_MOT_PHIA", sl.MotPhia ? "Có" : "Không");
            DatChu(ds, "TS_MANG", sl.Mang == "cut" ? MANG[1] : MANG[0]);
            DatChu(ds, "TS_VT_RIENG", sl.VtRieng ? "Có" : "Không");
            if (sl.Hong != null)
            {
                Dat(ds, "TS_HONG_SO_TIA", sl.Hong.SoTia, 0); Dat(ds, "TS_HONG_Q_TIA", sl.Hong.QTia, 3); Dat(ds, "TS_HONG_Q_TIA_H6", sl.Hong.QTiaH6, 3);
                Dat(ds, "TS_HONG_P_LANG", sl.Hong.PLang, 4); Dat(ds, "TS_HONG_L_VOI", sl.Hong.LVoi, 2); Dat(ds, "TS_HONG_KP", sl.Hong.Kp, 6);
                Dat(ds, "TS_HONG_L1", sl.Hong.L1, 2); Dat(ds, "TS_HONG_L2", sl.Hong.L2, 2);
            }
        }
        static void Dat(List<ThamSo> ds, string ma, double x, int le)
        {
            ThamSo t = ThamSoTl.Tim(ds, ma);
            if (t == null || double.IsNaN(x)) return;
            string gt = SoVn.VietGon(x, le);
            if (gt == (t.GiaTri ?? "").Trim()) return;
            t.GiaTri = gt; t.Nguon = NguonSo.Tinh;
        }
        static void DatChu(List<ThamSo> ds, string ma, string gt)
        {
            ThamSo t = ThamSoTl.Tim(ds, ma);
            if (t == null || gt == (t.GiaTri ?? "")) return;
            t.GiaTri = gt; t.Nguon = NguonSo.Tinh;
        }
    }
}
