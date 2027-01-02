// ThamSoTl.cs — lưới tham số chế độ THEO BẢN VẼ (mã TL_* mục 3.9 KE_HOACH_THUY_LUC.md) ↔ DauVaoMang; tra lại bảng (mục 4.10) khi đổi
// nhóm / cao / họng; đọc file ghi đè tham số (mục 7.5, biến môi trường TKPCCC_TT_THAMSO). Mọi trị số quy chuẩn qua Bang7336 (JSON nguyên văn).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public static class ThamSoTl
    {
        // ----- lựa chọn (chuỗi hiện trong hộp chọn; file ghi đè dùng đúng chuỗi này) -----
        internal static readonly string[] NHOM = { "1", "2", "3", "4.1", "5", "6", "7" };
        internal static readonly string[] HE_SO_PLA = { "Không", "> 1400 MJ/m² (×1,5)", "> 2200 MJ/m² (×2,5)" };
        static readonly string[] MUC_PLA = { "khong", "tren_1400", "tren_2200" };
        static readonly string[] CO_KHONG = { "Có", "Không" };
        internal static readonly string[] K_DV = { "gpm/psi^0,5", "l/(min·bar^0,5)", "TCVN B.2.2", "l/(s·MPa^0,5)" };
        static readonly string[] K_DV_MA = { "gpm", "lpm_bar", "tcvn", "loi" };
        static readonly string[] VUNG = { "Tự động (bất lợi nhất)", "Đa giác tự bấm", "Đường kín đã chọn" };
        internal static string TenVung(string cach) { return VUNG[cach == "DaGiac" ? 1 : cach == "Chon" ? 2 : 0]; }
        internal static readonly string[] LOAI_ONG = { "Đường ống thép dẫn khí và nước", "Ống thép hàn điện" };
        static readonly string[] LOAI_ONG_MA = { "khi_nuoc", "han_dien" };
        internal static readonly string[] PP_TON_THAT = { "Q²·L/(100·K_T) — Bảng B.2", "A·Q²·L/100 — Bảng B.1" };
        internal static readonly string[] CUC_BO = { "20 % dọc đường (B.3.13)", "Chi tiết (B.3.12)" };
        internal static readonly string[] PP_VONG = { "½ Q mỗi nửa cho mọi cấu hình vòng (B.2.12, quy ước [KBT:22] mở rộng)", "Giải mạng mọi trường hợp (phân lưu thật)" };
        internal static readonly string[] BOM_BU = { "Tự động", "Có", "Không" }, DU_PHONG = { "Động cơ diesel", "Động cơ điện" }, CHO_BE = { "Tự động", "Thấp hơn bơm", "Ngang hoặc cao hơn bơm" },
            HANG_NHA = { "Hạng A, B, C; khu dân cư trên 5 000 người", "Hạng D, E", "Khu dân cư đến 5 000 người; nông nghiệp" }, GIO_PHUC_HOI = { "gio_phuc_hoi_abc", "gio_phuc_hoi_de", "gio_phuc_hoi_dan_cu" };
        internal static readonly string[] VI_TRI_BDK = { "Tại trạm bơm", "Tại điểm nguồn quét" };
        internal static readonly string[] MACH = { "Chung", "Riêng" };
        internal static readonly string[] LOAI_NHA = { "Nhà ở / công cộng / sản xuất ≤ 50 m", "Nhà ở > 50 m", "Công cộng, sản xuất > 50 m", "Hầm đường bộ" };
        static readonly string[] LOAI_NHA_MA = { "nha_den_50", "nha_o_tren_50", "cong_cong_tren_50", "ham_duong_bo" };
        internal static readonly string[] DN_TRAM = { "Tự động", "25", "32", "40", "50", "65", "80", "100", "125", "150", "200" }; // DN người dùng chọn được cho ống phụ trạm bơm
        static readonly string[] DN_HONG = { "50", "65" };
        static readonly string[] LANG = { "13", "16", "19" };
        static readonly string[] L_H7 = { "10", "15", "20" };
        internal static readonly string[] CACH_VOI = { "Cộng toàn bộ (quy tắc người dùng)", "Chỉ phần vượt L_H7 (H.2.7 CT1)" };
        static readonly string[] SO_TRUC = { "1", "2" };
        internal static readonly string[] SD_KIEU = { "Trục đo đều 30°/30°", "Trục đo xiên (góc α, hệ số k)" };
        internal static readonly string[] Z_THAT = { "So với sàn tầng", "Tuyệt đối" };

        const double CAO_TIA_THUONG_DUNG = 12; // lăng 13 mm tia 12 m — thói quen người dùng [KBT:42], không phải điều khoản
        const double Q_MIN_1_TIA = 2.5;        // q tối thiểu 1 tia — quy tắc người dùng 01/11
        const int CAO_TIA_LE = 2;


        public static ThamSo Tim(List<ThamSo> ds, string ma)
        {
            if (ds == null) return null;
            foreach (ThamSo t in ds) if (t != null && t.Ma == ma) return t;
            return null;
        }

        static ThamSo O(List<ThamSo> ds, string ma, string nhom, string ten, string ky, string dv, string gt, NguonSo ng, double min, double max, string canCu, string ghiChu)
        {
            ThamSo t = new ThamSo();
            t.Ma = ma; t.Nhom = nhom; t.Ten = ten; t.KyHieu = ky; t.DonVi = dv; t.GiaTri = gt; t.GiaTriMacDinh = gt; t.Nguon = t.NguonTrong = ng;
            t.Min = min; t.Max = max; t.CanCu = canCu ?? ""; t.GhiChu = ghiChu ?? "";
            ds.Add(t);
            return t;
        }
        static ThamSo C(List<ThamSo> ds, string ma, string nhom, string ten, string[] chon, string gt, NguonSo ng, string canCu, string ghiChu)
        {
            ThamSo t = O(ds, ma, nhom, ten, "", "", gt, ng, double.NaN, double.NaN, canCu, ghiChu);
            t.LuaChon = chon;
            return t;
        }
        static string V(double x) { return SoVn.VietGon(x, 6); }
        /// Bản vẽ chỉ có họng nước: không hỏi nhóm nguy cơ, i, Q, S, K của sprinkler.
        internal static bool ChiHong(DuLieuQuet dq) { return dq != null && dq.Dau.Count == 0 && dq.Hong.Count > 0; }

        // Miền Min/Max (quy ước plugin, mục 3.9)
        const double CAO_MIN = -50, CAO_MAX = 300, H_MIN = 0, H_MAX = 60, L_MIN = 0, L_MAX = 2000, P_MIN = 0, P_MAX = 2.5,
                     Q_MIN = 0, Q_MAX = 500, I_MIN = 0, I_MAX = 1, S_MIN = 0, STT_MIN = 1, S_MAX = 10000, HSO_MIN = 0, HSO_MAX = 10;

        public static List<ThamSo> TaoMacDinh(DuLieuQuet dq)
        {
            List<ThamSo> d = new List<ThamSo>();
            const string TK = "Thiết kế", DP = "Đầu phun", VU = "Vùng", ONG = "Ống", BOM = "Bơm", HO = "Họng", VB = "Về bơm", QU = "Quét", SD = "Sơ đồ";
            const string T7336 = "TCVN 7336:2021 ";
            C(d, "TL_NHOM", TK, "Nhóm nguy cơ phát sinh cháy", NHOM, "", ChiHong(dq) ? NguonSo.MacDinh : NguonSo.Thieu, T7336 + "Phụ lục A",
                "Phòng KHO trong cơ sở nhóm 1 lấy theo nhóm 2 (Phụ lục A CHÚ THÍCH 3)");
            C(d, "TL_HE_SO_PLA", TK, "Tải trọng cháy nhóm 2 (PL A CT4)", HE_SO_PLA, HE_SO_PLA[0], NguonSo.MacDinh, T7336 + "Phụ lục A CHÚ THÍCH 4", "Chỉ áp cho nhóm 2: nhân i, Q");
            O(d, "TL_CAO_PHONG", TK, "Chiều cao phòng", "H", "m", "", NguonSo.MacDinh, H_MIN, H_MAX, T7336 + "Bảng 1 CHÚ THÍCH 4", "Trống = dưới 10 m (Bảng 1)");
            O(d, "TL_CAO_XEP", TK, "Chiều cao xếp hàng", "h_x", "m", "", NguonSo.MacDinh, H_MIN, H_MAX, T7336 + "Bảng 2", "Bắt buộc khi nhóm 5–7");
            O(d, "TL_I", TK, "Cường độ phun tối thiểu", "i", "l/(s·m²)", "", NguonSo.Thieu, I_MIN, I_MAX, T7336 + "Bảng 1/2/3", "");
            O(d, "TL_QMIN", TK, "Lưu lượng tối thiểu", "Q_H", "l/s", "", NguonSo.Thieu, Q_MIN, Q_MAX, T7336 + "Bảng 1/2/3", "");
            O(d, "TL_SMIN", TK, "Diện tích tính toán tối thiểu", "S", "m²", "", NguonSo.Thieu, S_MIN, S_MAX, T7336 + "Bảng 1/3", "");
            O(d, "TL_T", TK, "Thời gian phun tối thiểu", "t", "min", "", NguonSo.Thieu, 0, 600, T7336 + "Bảng 1", "");
            O(d, "TL_L_MAX", TK, "Khoảng cách tối đa giữa các đầu phun", "L_max", "m", "", NguonSo.Thieu, L_MIN, L_MAX, T7336 + "Bảng 1", "");
            C(d, "TL_CT5", TK, "Giảm Q theo Stt/S khi vùng gồm mọi đầu (Bảng 1 CT5)", CO_KHONG, "Có", NguonSo.MacDinh, T7336 + "Bảng 1 CHÚ THÍCH 5", "\"có thể giảm\"");
            O(d, "TL_STT_THUC", TK, "Diện tích thực khu vực được bảo vệ (khi nhỏ hơn S)", "S_tt", "m²", "", NguonSo.MacDinh, STT_MIN, S_MAX, T7336 + "Bảng 1 CHÚ THÍCH 5",
                "Trống = theo vùng tính. Nhỏ hơn S thì được giảm Q theo S_tt/S");
            DauTho dauGc = dq == null ? null : dq.Dau.Find(x => x.NguonK == "ghi_chu"); // KGhiChu.Gan đã xét chú thích chỉ ghi một K
            ThamSo tK = O(d, "TL_K", DP, "K đầu phun không ghi K", "K", "theo TL_K_DV", dauGc == null ? "5,6" : KGhiChu.HienK(dauGc.K, K_DV_MA[0]), dauGc == null ? NguonSo.MacDinh : NguonSo.BanVe, double.NaN, double.NaN, T7336 + "B.2.2 (lấy từ tài liệu kỹ thuật)",
                "Số theo đơn vị TL_K_DV hoặc kèm đơn vị (80lpm). Luôn kiểm catalogue đầu phun (tính nhanh mặc định 8 gpm như web)");
            tK.Kiem = delegate { return KGhiChu.LoiNhap(tK.GiaTri, DvKMa(d), DvKChu(d)); };
            C(d, "TL_K_DV", DP, "Đơn vị K", K_DV, K_DV[0], NguonSo.MacDinh, "định nghĩa đơn vị (q = K·√P)",
                "'TCVN B.2.2' = K theo B.2.2 (q1 = 10·K·√P); 'l/(s·MPa^0,5)' = K dạng q = K·√P = 10 × K của B.2.2 (cùng nhãn đơn vị): K catalogue ghi theo B.2.2 thì chọn 'TCVN B.2.2'");
            O(d, "TL_Q1", DP, "Lưu lượng đầu chủ đạo", "q1", "l/s", "", NguonSo.Tinh, Q_MIN, Q_MAX, "quy tắc người dùng 05/11: q1 = Ω·i", "Trống = Ω·i");
            O(d, "TL_CHENH_DAU", DP, "Độ lớn chênh cao tấm phun – tim ống", "|Δz_đ|", "m", "0", NguonSo.MacDinh, L_MIN, L_MAX, "quy ước plugin", "Dấu theo hướng đầu: xuống −, lên +, ngang 0");
            O(d, "TL_P_MIN_HANG", DP, "Áp tối thiểu theo hãng", "P_min", "MPa", "0,05", NguonSo.MacDinh, P_MIN, P_MAX, "catalogue / tập huấn C07 — CHƯA CÓ NGUYÊN VĂN", "");
            O(d, "TL_OMEGA_MAX", DP, "Diện tích tối đa một đầu", "Ω_max", "m²", "", NguonSo.Tinh, S_MIN, S_MAX, "quy tắc người dùng 05/11, tập huấn C07 — CHƯA CÓ NGUYÊN VĂN TCVN", "12 (nhóm 1–3) / 9 (4.1–7)");
            ThamSo vung = C(d, "TL_VUNG", VU, "Cách chọn vùng tính", VUNG, TenVung(dq == null ? null : dq.CachVung),
                NguonSo.BanVe, "lệnh PCCC_TT_THUYLUC / PCCC_TT_VUNG", "Đổi bằng nút Vùng…");
            vung.ChiDoc = true;
            C(d, "TL_LOAI_ONG", ONG, "Loại ống", LOAI_ONG, LOAI_ONG[0], NguonSo.MacDinh, T7336 + "Bảng B.2", "DN không có ở loại đã chọn ⇒ hàng mặc định loại kia + cảnh báo");
            C(d, "TL_PP_TON_THAT", ONG, "Công thức tổn thất", PP_TON_THAT, PP_TON_THAT[0], NguonSo.MacDinh, T7336 + "B.2.5", "");
            C(d, "TL_DO_NHAM", ONG, "Độ nhám Bảng B.1", ThamSoTs.DO_NHAM, ThamSoTs.DO_NHAM[0], NguonSo.MacDinh, T7336 + "Bảng B.1", "");
            C(d, "TL_CUC_BO", ONG, "Tổn thất cục bộ", CUC_BO, CUC_BO[0], NguonSo.MacDinh, T7336 + "B.3.12, B.3.13", "");
            C(d, "TL_PP_VONG", ONG, "Cách tính mạng vòng", PP_VONG, PP_VONG[0], NguonSo.MacDinh, T7336 + "B.2.12", "");
            O(d, "TL_P_CB1", ONG, "ΣP_CB1 phụ kiện", "ΣP_CB1", "MPa", "", NguonSo.MacDinh, P_MIN, P_MAX, T7336 + "B.3.12", "B.3.12 tính ra m ⇒ nhập m/100");
            O(d, "TL_P_CB2", ONG, "P_CB2 bộ điều khiển", "P_CB2", "MPa", "", NguonSo.MacDinh, P_MIN, P_MAX, T7336 + "B.3.12", "Hệ số catalogue tự quy đổi");
            double zSan = 0; // trạm bơm ở mặt đất hoặc ngầm: chỉ quét tầng trên thì không lấy cốt tầng đó
            if (dq != null) foreach (TangQuet t in dq.Tang) zSan = Math.Min(zSan, t.CaoSan);
            O(d, "TL_Z_BOM", BOM, "Cao độ trục bơm", "z_B", "m", V(zSan), NguonSo.MacDinh, CAO_MIN, CAO_MAX, T7336 + "B.3.9", "Mặc định = ±0.000; đã quét tầng thấp hơn thì lấy sàn thấp nhất");
            O(d, "TL_Z_NUOC", BOM, "Mực nước thấp nhất", "z_n", "m", "", NguonSo.MacDinh, CAO_MIN, CAO_MAX, T7336 + "B.3.9", "Trống = z_B (P_H = 0)");
            C(d, "TL_NGOAI_DIEN", BOM, "Thuộc diện cấp nước chữa cháy ngoài nhà", CO_KHONG, "Không", NguonSo.MacDinh, "QCVN 10:2025/BCA 2.3.1, 2.3.2, Bảng C.1",
                "Có = loại nhà, quy mô có trong Bảng C.1 và không được miễn theo 2.3.2 (trụ / bến lấy nước trong 400 m đủ lưu lượng) ⇒ cộng Q ngoài vào Q bơm");
            O(d, "TL_Q_NGOAI", BOM, "Q ngoài nhà chung bơm", "Q_ngoài", "l/s", "0", NguonSo.MacDinh, Q_MIN, Q_MAX, "QCVN 10:2025/BCA H.1.2 (Bảng H.2–H.4), H.1.5.3; TCVN 7336:2021 B.3.8",
                "Chỉ cộng khi TL_NGOAI_DIEN = Có; cột áp tuyến ngoài nhà không tính");
            O(d, "TL_T_NGOAI", BOM, "Thời gian chữa cháy ngoài nhà", "t_ngoài", "h", V(Bang7336.Nguong("t_ngoai_nha_h")), NguonSo.MacDinh, 0, 72, "QCVN 10:2025 H.1.3.3",
                "Ngoại lệ H.1.3.3: 2 h — bậc I, II, kết cấu và lớp cách nhiệt từ vật liệu không cháy, có khu vực hạng D và E; 1 h — Q ngoài đến 15 l/s (nhà F1–F4), đến 20 l/s (nhà F5), " +
                "hoặc nhà trẻ, F4.1, F4.3 ở nông thôn, bậc I, II không cháy, không quá 3 tầng, đến 500 m²; kho hở chứa vật liệu từ gỗ: không nhỏ hơn 5 h");
            C(d, "TL_VI_TRI_BDK", BOM, "Vị trí bộ điều khiển (kiểm B.3.14)", VI_TRI_BDK, VI_TRI_BDK[0], NguonSo.MacDinh, T7336 + "B.3.14", "Tại trạm bơm: thiên an toàn");
            const string QU_BOM = "quy ước plugin theo hồ sơ mẫu của người dùng";
            O(d, "TL_BOM_Q", BOM, "Q bơm chính chọn", "Q_b", "l/s", "", NguonSo.MacDinh, Q_MIN, Q_MAX, QU_BOM, "Trống = Q tính làm tròn lên 1 l/s");
            O(d, "TL_BOM_H", BOM, "H bơm chính chọn", "H_b", "m", "", NguonSo.MacDinh, 0, CAO_MAX, QU_BOM, "Trống = cột áp tính làm tròn lên bội 5 m");
            O(d, "TL_BU_Q", BOM, "Q bơm bù áp chọn", "Q_bù", "l/s", "", NguonSo.MacDinh, Q_MIN, Q_MAX, QU_BOM, "Trống = 2 l/s");
            O(d, "TL_BU_H", BOM, "H bơm bù áp chọn", "H_bù", "m", "", NguonSo.MacDinh, 0, CAO_MAX, QU_BOM, "Trống = H bơm chính + 10 m");
            O(d, "TL_BE", BOM, "Thể tích bể chọn", "V_bể", "m³", "", NguonSo.MacDinh, S_MIN, S_MAX, QU_BOM, "Trống = thể tích tính làm tròn lên 1 m³");
            C(d, "TL_BOM_BU", BOM, "Có bơm bù áp", BOM_BU, BOM_BU[0], NguonSo.MacDinh, T7336 + "5.7.4; hồ sơ mẫu", "Tự động = hệ có đầu phun thì có, hệ chỉ có họng nước thì trạm 2 bơm");
            C(d, "TL_BOM_DU_PHONG", BOM, "Bơm dự phòng", DU_PHONG, DU_PHONG[0], NguonSo.MacDinh, "QCVN 10:2025/BCA H.3.1, H.3.2", "Động cơ điện thì phải có hai nguồn điện độc lập");
            C(d, "TL_CHO_BE", BOM, "Chỗ đặt bể so với bơm", CHO_BE, CHO_BE[0], NguonSo.MacDinh, "TCVN 4513:1988 7.13", "Tự động = ngang bơm khi TL_Z_NUOC cao hơn TL_Z_BOM; bể ngang bơm thì không rọ hút, không mồi nước");
            C(d, "TL_HANG_NHA", BOM, "Giờ phục hồi bể theo hạng nhà", HANG_NHA, HANG_NHA[0], NguonSo.MacDinh, "QCVN 10:2025/BCA H.1.3.4", "Ra cỡ ống cấp nước vào bể");
            O(d, "TL_GIO_DAU", BOM, "Bồn dầu diesel đủ cho bơm chạy", "t_dầu", "h", "3", NguonSo.MacDinh, 0.5, 72, "đề xuất theo 7/9 công trình mẫu, CHƯA CÓ NGUYÊN VĂN", "Sửa được; ghi vào ghi chú của sơ đồ bơm");
            O(d, "TL_KW_DIESEL", BOM, "Công suất động cơ diesel", "N_d", "kW", "", NguonSo.MacDinh, 1, 1000, "catalogue bơm", "Trống = không ghi số lít dầu lên sơ đồ bơm");
            const string DX_DN = "đề xuất theo tờ mẫu; ";
            C(d, "TL_DN_CAP_BE", BOM, "DN ống cấp nước vào bể", DN_TRAM, DN_TRAM[0], NguonSo.MacDinh, DX_DN + "QCVN 10:2025/BCA H.1.3.4", "Tự động = cỡ nhỏ nhất đủ giờ phục hồi bể ở 2 m/s, không dưới DN40");
            C(d, "TL_DN_TIEP", BOM, "DN ống họng tiếp nước trạm bơm", DN_TRAM, DN_TRAM[0], NguonSo.MacDinh, DX_DN + T7336 + "5.8.11", "Tự động = theo Q bơm ở 7,5 m/s, không dưới DN80");
            C(d, "TL_DN_THU", BOM, "DN đường thử bơm về bể", DN_TRAM, DN_TRAM[0], NguonSo.MacDinh, DX_DN + T7336 + "B.1.9", "Tự động = theo Q bơm ở 5 m/s, không dưới DN50");
            bool coTu = dq != null && dq.Hong.Count > 0;
            C(d, "TL_HONG_CO", HO, "Có họng nước vách tường", CO_KHONG, coTu ? "Có" : "Không", coTu ? NguonSo.BanVe : NguonSo.MacDinh, "QCVN 10:2025 PL H", "Có nếu quét được tủ");
            C(d, "TL_HONG_MACH", HO, "Mạch họng", MACH, MACH[0], NguonSo.MacDinh, "QCVN 10:2025 H.2.15", "");
            O(d, "TL_HONG_SO_TIA", HO, "Số tia", "n_t", "tia", "", coTu ? NguonSo.Thieu : NguonSo.MacDinh, 0, HSO_MAX, "QCVN 10:2025 Bảng H.5/H.6, H.5 CT2, H.2.2, H.2.4", "Nút chọn dòng H.5/H.6");
            O(d, "TL_HONG_Q_MIN", HO, "q tối thiểu 1 tia", "q_min1", "l/s", V(Q_MIN_1_TIA), NguonSo.MacDinh, Q_MIN, Q_MAX, "quy tắc người dùng 01/11", "");
            O(d, "TL_HONG_Q_THEM", HO, "Lưu lượng tăng thêm H.2.3", "Q_thêm", "l/s", "0", NguonSo.MacDinh, Q_MIN, Q_MAX, "QCVN 10:2025 H.2.3", "");
            C(d, "TL_HONG_LOAI_NHA", HO, "Loại nhà theo H.2.7", LOAI_NHA, LOAI_NHA[0], NguonSo.MacDinh, "QCVN 10:2025 H.2.7", "");
            C(d, "TL_HONG_DN", HO, "DN họng", DN_HONG, "50", NguonSo.MacDinh, "QCVN 10:2025 Bảng H.7", "");
            C(d, "TL_HONG_LANG", HO, "Đường kính lăng", LANG, "13", NguonSo.MacDinh, "thói quen người dùng [KBT:42]", "Dòng H.7 \"-\" ⇒ lăng kế lớn hơn");
            O(d, "TL_HONG_CAO_TIA", HO, "Chiều cao tia đặc", "h_tia", "m", "", NguonSo.Tinh, H_MIN, H_MAX, "QCVN 10:2025 H.2.7, Bảng H.7",
                "= max(12 [KBT:42], tối thiểu H.2.7, chiều cao phòng) làm tròn LÊN dòng H.7");
            C(d, "TL_HONG_L_H7", HO, "Cuộn vòi theo H.7", L_H7, "20", NguonSo.MacDinh, "QCVN 10:2025 Bảng H.7", "");
            O(d, "TL_HONG_Q_TIA", HO, "q lăng", "q_tia", "l/s", "", NguonSo.Tinh, Q_MIN, Q_MAX, "QCVN 10:2025 Bảng H.7", "");
            O(d, "TL_HONG_P_LANG", HO, "P tại họng", "P_lăng", "MPa", "", NguonSo.Tinh, P_MIN, P_MAX, "QCVN 10:2025 Bảng H.7", "");
            O(d, "TL_HONG_L_VOI", HO, "Vòi thực", "L_vòi", "m", "", NguonSo.MacDinh, L_MIN, L_MAX, "", "Trống = L_H7");
            O(d, "TL_HONG_KP", HO, "Sức cản vòi", "K_p", "—", "", NguonSo.Tinh, 0, HSO_MAX, "TCVN 4513:1988 6.19", "DN50 ⇒ vòi 50 mm; DN65 ⇒ vòi 66 mm");
            C(d, "TL_HONG_CACH_VOI", HO, "Cách tính tổn thất vòi", CACH_VOI, CACH_VOI[0], NguonSo.MacDinh, "QCVN 10:2025 H.2.7 CHÚ THÍCH 1", "");
            O(d, "TL_HONG_CAO_VAN", HO, "Cao miệng họng so với sàn", "z_van", "m", V(Bang7336.CaoVanH212()), NguonSo.MacDinh, H_MIN, H_MAX, "QCVN 10:2025 H.2.12", "1,20 m ± 0,15 m");
            O(d, "TL_HONG_L_NHANH", HO, "Ống nhánh họng khi KHÔNG có tủ trên bản vẽ", "L_nh", "m", "0", NguonSo.MacDinh, L_MIN, L_MAX, "", "DN = TL_HONG_DN");
            O(d, "TL_HONG_DZ", HO, "Chênh cao họng bất lợi so với nguồn (khi không có tủ)", "Δz_H", "m", "0", NguonSo.MacDinh, CAO_MIN, CAO_MAX, "", "");
            C(d, "TL_VE_BOM_SO_TRUC", VB, "Số trục cấp từ trạm bơm", SO_TRUC, "1", NguonSo.MacDinh, "quy tắc người dùng [KBT:24]", "2 ⇒ dòng không \"cả Q\" mang ½ Q");
            C(d, "TL_Z_THAT", QU, "Z thật trên bản vẽ là", Z_THAT, Z_THAT[0], NguonSo.MacDinh, "quy ước plugin", "");
            C(d, "TL_NOI_GIAO", QU, "Nối hai ống cắt nhau cùng cao độ", CO_KHONG, "Có", NguonSo.MacDinh, "quy ước plugin", "");
            O(d, "TL_DS_NUT", QU, "Dung sai gộp nút", "ds_nút", "m", "0,05", NguonSo.MacDinh, L_MIN, L_MAX, "quy ước plugin", "");
            O(d, "TL_DS_DAU", QU, "Dung sai gắn đầu phun", "ds_đầu", "m", "0,3", NguonSo.MacDinh, L_MIN, L_MAX, "quy ước plugin", "");
            O(d, "TL_DS_HONG", QU, "Dung sai gắn tủ", "ds_tủ", "m", "1", NguonSo.MacDinh, L_MIN, L_MAX, "quy ước plugin", "");
            O(d, "TL_DS_ONG_DUNG", QU, "Dung sai khớp ống đứng", "ds_OĐ", "m", "0,5", NguonSo.MacDinh, L_MIN, L_MAX, "quy ước plugin", "");
            O(d, "TL_DS_CHU_DN", QU, "Dung sai chữ DN", "ds_DN", "m", "0,6", NguonSo.MacDinh, L_MIN, L_MAX, "quy ước plugin", "");
            C(d, "TL_SD_KIEU", SD, "Kiểu sơ đồ không gian", SD_KIEU, SD_KIEU[0], NguonSo.MacDinh, "quy ước chọn được — CHƯA CÓ NGUYÊN VĂN", "Mặc định như hồ sơ mẫu của người dùng");
            O(d, "TL_SD_GOC", SD, "Góc trục y", "α", "°", "45", NguonSo.MacDinh, 0, 90, "quy ước chọn được — CHƯA CÓ NGUYÊN VĂN", "Chỉ dùng cho trục đo xiên");
            O(d, "TL_SD_HE_SO", SD, "Hệ số biến dạng y", "k", "—", "0,5", NguonSo.MacDinh, HSO_MIN, HSO_MAX, "quy ước chọn được — CHƯA CÓ NGUYÊN VĂN", "Chỉ dùng cho trục đo xiên");
            O(d, "TL_SD_TI_LE", SD, "Mẫu số tỉ lệ in", "1:M", "—", "", NguonSo.MacDinh, 1, 10000, "quy ước chọn được", "Trống = tự chọn từ 1:100 trở lên cho sơ đồ không gian vừa tờ A1");
            O(d, "TL_SD_XOAY", SD, "Góc xoay mặt bằng khi dựng", "ψ", "°", "", NguonSo.MacDinh, -360, 360, "quy ước chọn được", "Trống = tự: ống nóc / cạnh dài chạy lên phía phải, nguồn nước ở góc dưới như hồ sơ mẫu");
            C(d, "TL_SD_KQ", SD, "Ghi khu vực tính toán, tên nút lên sơ đồ không gian", CO_KHONG, "Không", NguonSo.MacDinh, "hồ sơ mẫu của người dùng không ghi", "Ảnh trong thuyết minh luôn ghi để đối chiếu bảng tính");
            C(d, "TL_SD_CAO_DO", SD, "Ghi cao độ ống chính cạnh chữ DN trên sơ đồ không gian", new string[] { "Không", "BOP", "COP" }, "Không", NguonSo.MacDinh, "quy ước chọn được", "BOP = đáy ống, COP = tim ống; mét so với sàn tầng, ống nằm ngang từ DN65");
            O(d, "TL_SD_CAO_CHU", SD, "Cao chữ in", "h_chữ", "mm", "2,5", NguonSo.MacDinh, L_MIN, L_MAX, "quy ước chọn được", "");
            O(d, "TL_SD_TACH_TANG", SD, "Khoảng tách tầng thêm", "Δ", "m", "", NguonSo.MacDinh, L_MIN, L_MAX, "quy ước chọn được", "Trống = tự (độ cao hình chiếu lớn nhất một tầng + 2 m)");
            CapNhatTraBang(d);
            return d;
        }

        // ----- đọc ô -----
        static string Chu(List<ThamSo> ds, string ma) { ThamSo t = Tim(ds, ma); return t == null || t.GiaTri == null ? "" : t.GiaTri.Trim(); }
        static double So(List<ThamSo> ds, string ma) { ThamSo t = Tim(ds, ma); return t == null || Chu(ds, ma) == "" ? double.NaN : t.So(); }
        static int Chon(List<ThamSo> ds, string ma, string[] chon) { int i = Array.IndexOf(chon, Chu(ds, ma)); return i < 0 ? 0 : i; }
        /// Đơn vị K đang chọn ở TL_K_DV: mã ("gpm" | "lpm_bar" | "tcvn" | "loi") và nhãn — thẻ Đầu phun (K) đọc / hiện K theo đơn vị này.
        public static string DvKMa(List<ThamSo> ds) { return ds == null ? K_DV_MA[0] : K_DV_MA[Chon(ds, "TL_K_DV", K_DV)]; }
        public static string DvKChu(List<ThamSo> ds) { return ds == null ? K_DV[0] : K_DV[Chon(ds, "TL_K_DV", K_DV)]; }
        static bool DuocTra(ThamSo t) { return t != null && t.Nguon != NguonSo.Nhap && t.Nguon != NguonSo.BanVe; }
        static void DatTinh(ThamSo t, double x, string canCu, string ghiChu)
        {
            if (!DuocTra(t)) return;
            if (double.IsNaN(x)) { t.GiaTri = ""; t.Nguon = NguonSo.Thieu; t.GhiChu = ghiChu ?? ""; return; }
            t.GiaTri = V(x); t.Nguon = NguonSo.Tinh; if (canCu != null) t.CanCu = canCu; t.GhiChu = ghiChu ?? "";
        }

        public static void CapNhatTraBang(List<ThamSo> ds)
        {
            if (ds == null) return;
            string nhom = Chu(ds, "TL_NHOM");
            ThamSo tNhom = Tim(ds, "TL_NHOM");
            if (tNhom != null && tNhom.Nguon != NguonSo.Nhap && tNhom.Nguon != NguonSo.BanVe) tNhom.Nguon = nhom == "" ? tNhom.NguonTrong : NguonSo.Nhap;
            bool kho = nhom == "5" || nhom == "6" || nhom == "7";
            ThamSo xep = Tim(ds, "TL_CAO_XEP");
            if (xep != null && xep.Nguon != NguonSo.Nhap) xep.Nguon = kho && Chu(ds, "TL_CAO_XEP") == "" ? NguonSo.Thieu : NguonSo.MacDinh;
            string[] maBang = { "TL_I", "TL_QMIN", "TL_SMIN", "TL_T", "TL_L_MAX" };
            if (nhom == "")
                foreach (string m in maBang) DatTinh(Tim(ds, m), double.NaN, null, "Chọn nhóm nguy cơ (TL_NHOM)");
            else
            {
                ThongSoBang ts = Bang7336.TraNhom(nhom, So(ds, "TL_CAO_PHONG"), So(ds, "TL_CAO_XEP"));
                string gc = ts.Loi != "" ? ts.Loi : ts.CanhBao;
                double[] x = { ts.I, ts.Q, ts.S, ts.TPhut, ts.LMax };
                if (ts.Loi != "") { x[0] = double.NaN; x[1] = double.NaN; }
                for (int i = 0; i < maBang.Length; i++) DatTinh(Tim(ds, maBang[i]), x[i], ts.CanCu, gc);
            }
            ThamSo om = Tim(ds, "TL_OMEGA_MAX");
            if (DuocTra(om))
            {
                if (nhom == "") { om.GiaTri = ""; om.Nguon = NguonSo.Thieu; }
                else { om.GiaTri = V(LoiTs.OmegaMax(nhom)); om.Nguon = NguonSo.Tinh; }
            }
            bool chiTiet = Chu(ds, "TL_CUC_BO") == CUC_BO[1];
            foreach (string m in new string[] { "TL_P_CB1", "TL_P_CB2" })
            {
                ThamSo t = Tim(ds, m);
                if (t != null && t.Nguon != NguonSo.Nhap) t.Nguon = chiTiet && Chu(ds, m) == "" ? NguonSo.Thieu : NguonSo.MacDinh;
            }
            // ----- họng (H.2.7, H.7, TCVN 4513 6.19) -----
            bool coHong = Chu(ds, "TL_HONG_CO") == "Có";
            ThamSo soTia = Tim(ds, "TL_HONG_SO_TIA");
            if (soTia != null && soTia.Nguon != NguonSo.Nhap) soTia.Nguon = coHong && Chu(ds, "TL_HONG_SO_TIA") == "" ? NguonSo.Thieu : NguonSo.MacDinh;
            int dn = (int)Math.Round(So(ds, "TL_HONG_DN")); if (dn <= 0) dn = 50;
            double caoMin = Bang7336.CaoTiaMin(LOAI_NHA_MA[Chon(ds, "TL_HONG_LOAI_NHA", LOAI_NHA)]);
            ThamSo cao = Tim(ds, "TL_HONG_CAO_TIA");
            double can = CAO_TIA_THUONG_DUNG;
            if (!double.IsNaN(caoMin)) can = Math.Max(can, caoMin);
            double hp = So(ds, "TL_CAO_PHONG"); if (!double.IsNaN(hp)) can = Math.Max(can, hp);
            if (cao != null && cao.Nguon == NguonSo.Nhap && !double.IsNaN(cao.So())) can = cao.So();
            int lang = (int)Math.Round(So(ds, "TL_HONG_LANG")); if (lang <= 0) lang = 13;
            string gh7;
            HangH7 h7 = Bang7336.ChonH7(dn, lang, can, out gh7);
            if (h7 == null) gh7 = "Bảng H.7 QCVN 10:2025 không có dòng DN" + dn + ", tia ≥ " + SoVn.VietGon(can, 2) + " m — nhập q lăng, P họng";
            if (DuocTra(cao)) DatTinh(cao, h7 == null ? double.NaN : h7.CaoTia, "QCVN 10:2025 H.2.7, Bảng H.7", gh7);
            ThamSo tLang = Tim(ds, "TL_HONG_LANG");
            if (h7 != null && h7.Lang != lang && tLang != null && tLang.Nguon == NguonSo.MacDinh) { tLang.GiaTri = h7.Lang.ToString(CultureInfo.InvariantCulture); tLang.GhiChu = gh7; }
            int cot = Chon(ds, "TL_HONG_L_H7", L_H7);
            string nguonH7 = h7 == null ? "" : "QCVN 10:2025 Bảng H.7 (" + h7.Nguon + ")";
            DatTinh(Tim(ds, "TL_HONG_Q_TIA"), h7 == null ? double.NaN : h7.Q, nguonH7, gh7);
            DatTinh(Tim(ds, "TL_HONG_P_LANG"), h7 == null ? double.NaN : h7.P[cot], nguonH7, gh7);
            double kp = Bang7336.KpVoi(dn);
            DatTinh(Tim(ds, "TL_HONG_KP"), kp, "TCVN 4513:1988 6.19", double.IsNaN(kp) ? "Không có K_p cho vòi DN" + dn + " — nhập tay" : "");
            if (!coHong)   // không họng: các ô Tinh/Thiếu của họng không chặn tính
                foreach (ThamSo t in ds) if (t.Ma.StartsWith("TL_HONG_") && t.Nguon == NguonSo.Thieu) t.Nguon = NguonSo.MacDinh;
            if (tNhom != null && tNhom.NguonTrong != NguonSo.Thieu) // chỉ có họng (TaoMacDinh): ô trống của sprinkler không phải "thiếu"
                foreach (ThamSo t in ds) if (!t.Ma.StartsWith("TL_HONG_") && t.Nguon == NguonSo.Thieu) t.Nguon = NguonSo.MacDinh;
        }

        // ----- DocVao -----
        static double Doc(List<ThamSo> ds, string ma, bool batBuoc, List<string> loi)
        {
            ThamSo t = Tim(ds, ma);
            if (t == null) { if (batBuoc) loi.Add("Thiếu: " + ma); return double.NaN; }
            string g = (t.GiaTri ?? "").Trim();
            if (g == "" || t.Nguon == NguonSo.Thieu)
            {
                if (batBuoc) loi.Add("Thiếu: " + t.Ten + " (" + ma + ")" + (string.IsNullOrEmpty(t.GhiChu) || t.Nguon != NguonSo.Thieu ? "" : " — " + t.GhiChu));
                return double.NaN;
            }
            double x = t.So();
            if (double.IsNaN(x) && t.NgoaiMien() == "") loi.Add(t.Ten + " (" + ma + "): \"" + t.GiaTri + "\" không phải số"); // ô đỏ: DocVao đã ghi lý do
            return x;
        }
        static double Doc0(List<ThamSo> ds, string ma, double macDinh, List<string> loi)
        {
            double x = Doc(ds, ma, false, loi);
            return double.IsNaN(x) ? macDinh : x;
        }

        public static DauVaoMang DocVao(List<ThamSo> ds, DuLieuQuet dq, List<DoanVeBom> veBom, Dictionary<int, HangB2> hangOng, List<string> loi)
        {
            if (loi == null) loi = new List<string>();
            DauVaoMang dv = new DauVaoMang();
            if (ds == null) { loi.Add("Chưa có lưới tham số"); return dv; }
            CapNhatTraBang(ds);
            foreach (ThamSo t in ds)
            {
                string nm = t.NgoaiMien();
                if (nm != "") loi.Add(nm + " (" + t.Ma + ")");
            }
            // ----- thiết kế (mục 4.10) -----
            string nhom = Chu(ds, "TL_NHOM"); bool spk = !ChiHong(dq);
            if (nhom == "" && spk) loi.Add("Thiếu: Nhóm nguy cơ phát sinh cháy (TL_NHOM)");
            dv.Nhom = nhom;
            dv.CaoPhong = Doc(ds, "TL_CAO_PHONG", false, loi);
            dv.CaoXep = Doc(ds, "TL_CAO_XEP", false, loi);
            ThongSoBang ts = nhom == "" ? null : Bang7336.TraNhom(nhom, dv.CaoPhong, dv.CaoXep);
            bool loiBang = ts != null && ts.Loi != "";
            ThamSo tI = Tim(ds, "TL_I"), tQ = Tim(ds, "TL_QMIN");
            bool traI = tI != null && tI.Nguon != NguonSo.Nhap, traQ = tQ != null && tQ.Nguon != NguonSo.Nhap;
            if (spk && loiBang && (traI || traQ)) loi.Add(ts.Loi + " (TL_NHOM)");   // một dòng lỗi bảng thay cho "Thiếu i, Q"
            bool tra = spk && nhom != ""; // chưa chọn nhóm: một dòng lỗi "Nhóm nguy cơ" là đủ, các ô tra theo nhóm tự có
            dv.I = Doc(ds, "TL_I", tra && !(loiBang && traI), loi); dv.Qmin = Doc(ds, "TL_QMIN", tra && !(loiBang && traQ), loi); dv.Smin = Doc(ds, "TL_SMIN", tra, loi);
            dv.TPhut = Doc(ds, "TL_T", tra, loi); dv.LMax = Doc(ds, "TL_L_MAX", tra, loi);
            dv.SttThuc = Doc(ds, "TL_STT_THUC", false, loi);
            if (dv.SttThuc >= dv.Smin)
            {
                dv.CanhBaoVao.Add("Diện tích thực khu vực được bảo vệ (TL_STT_THUC) = " + SoVn.VietGon(dv.SttThuc, 2) + " m² không nhỏ hơn S = " + SoVn.VietGon(dv.Smin, 2) + " m²: không áp Bảng 1 CHÚ THÍCH 5");
                dv.SttThuc = double.NaN;
            }
            List<string> canCu = new List<string>();
            if (ts != null && ts.CanCu != "") canCu.Add(ts.CanCu);
            double hs = Bang7336.HeSoPlA(nhom, MUC_PLA[Chon(ds, "TL_HE_SO_PLA", HE_SO_PLA)]);
            if (hs != 1)
            {
                ThamSo ti = Tim(ds, "TL_I"), tq = Tim(ds, "TL_QMIN");
                if (ti != null && ti.Nguon == NguonSo.Tinh) dv.I *= hs;
                if (tq != null && tq.Nguon == NguonSo.Tinh) dv.Qmin *= hs;
                canCu.Add("× " + SoVn.VietGon(hs, 2) + " (TCVN 7336:2021 Phụ lục A CHÚ THÍCH 4)");
            }
            dv.CanCuBang = string.Join(" ", canCu.ToArray());
            if (ts != null && ts.CanhBao != "") dv.CanhBaoVao.Add(ts.CanhBao);
            // ----- đầu phun -----
            dv.KMacDinh = double.IsNaN(Doc(ds, "TL_K", spk, loi)) ? double.NaN : KGhiChu.DocNhap(Chu(ds, "TL_K"), DvKMa(ds)); // ngoài miền: NgoaiMien đã báo
            ThamSo tk = Tim(ds, "TL_K");
            if (tk != null && tk.Nguon != NguonSo.Nhap && (dq == null || dq.Dau.Exists(x => !(x.K > 0)))) // mọi đầu đã có K (bản vẽ / sửa tay) ⇒ không báo
                dv.CanhBaoVao.Add("K đầu phun không ghi K lấy mặc định " + tk.GiaTri + " " + Chu(ds, "TL_K_DV") + " (TCVN 7336:2021 B.2.2: lấy từ tài liệu kỹ thuật) — kiểm catalogue");
            int soDoan = dq == null ? 0 : dq.Dau.FindAll(x => KGhiChu.LaDoan(x.NguonK)).Count;
            if (soDoan > 0)
                dv.CanhBaoVao.Add(soDoan + " đầu phun lấy K đoán từ chữ trên bản vẽ (nhãn sát đầu, tên block, ghi chú chung; TCVN 7336:2021 B.2.2: lấy từ tài liệu kỹ thuật) — kiểm catalogue rồi nhập K ở thẻ Đầu phun (K)");
            dv.Q1 = Doc(ds, "TL_Q1", false, loi); ThamSo tq1 = Tim(ds, "TL_Q1"); dv.Q1May = tq1 != null && tq1.Nguon == NguonSo.MacDinh;
            dv.ChenhDau = Doc0(ds, "TL_CHENH_DAU", 0, loi);
            dv.PMinHang = Doc0(ds, "TL_P_MIN_HANG", dv.PMinHang, loi);
            dv.OmegaMax = Doc(ds, "TL_OMEGA_MAX", tra, loi);
            dv.ApDungCt5 = Chu(ds, "TL_CT5") != "Không";
            // ----- vùng (từ quét) -----
            if (dq != null)
            {
                dv.CachVung = string.IsNullOrEmpty(dq.CachVung) ? "TuDong" : dq.CachVung;
                dv.DaGiac = dq.DaGiac; dv.TangVung = dq.TangVung;
            }
            // ----- ống -----
            dv.LoaiOng = LOAI_ONG_MA[Chon(ds, "TL_LOAI_ONG", LOAI_ONG)];
            dv.DungA = Chu(ds, "TL_PP_TON_THAT") == PP_TON_THAT[1];
            dv.CotNham = Chon(ds, "TL_DO_NHAM", ThamSoTs.DO_NHAM);
            dv.CucBoChiTiet = Chu(ds, "TL_CUC_BO") == CUC_BO[1];
            dv.PCB1 = Doc0(ds, "TL_P_CB1", 0, loi); dv.PCB2 = Doc0(ds, "TL_P_CB2", 0, loi);
            if (dv.CucBoChiTiet) { Doc(ds, "TL_P_CB1", true, loi); Doc(ds, "TL_P_CB2", true, loi); }
            dv.LuonGiaiMang = Chu(ds, "TL_PP_VONG") == PP_VONG[1];
            if (hangOng != null) foreach (KeyValuePair<int, HangB2> kv in hangOng) if (kv.Value != null) dv.HangOng[kv.Key] = kv.Value;
            List<int> dsDn = new List<int>();
            if (dq != null)
            {
                foreach (DoanTho d in dq.Doan) if (!d.BoQua && d.Dn > 0 && !dsDn.Contains(d.Dn)) dsDn.Add(d.Dn);
                foreach (OngDungTho d in dq.OngDung) if (d.Dn > 0 && !dsDn.Contains(d.Dn)) dsDn.Add(d.Dn);
            }
            if (veBom != null) foreach (DoanVeBom d in veBom) if (d.Dn > 0 && !dsDn.Contains(d.Dn)) dsDn.Add(d.Dn);
            dsDn.Sort();
            foreach (int dn in dsDn)
            {
                if (dv.HangOng.ContainsKey(dn)) continue;
                string cb;
                HangB2 h = Bang7336.OngTheoDn(dv.LoaiOng, dn, out cb);
                if (h == null) { loi.Add("DN" + dn + " không có trong Bảng B.2 TCVN 7336:2021 (cả hai loại ống) — sửa DN ở thẻ Đoạn ống / Về bơm"); continue; }
                dv.HangOng[dn] = h;
                if (cb != "") dv.CanhBaoVao.Add(cb);
            }
            // ----- bơm -----
            dv.ZBom = Doc0(ds, "TL_Z_BOM", 0, loi);
            dv.ZNuoc = Doc0(ds, "TL_Z_NUOC", dv.ZBom, loi);
            ThamSo zb = Tim(ds, "TL_Z_BOM"), zn = Tim(ds, "TL_Z_NUOC");
            if ((zb != null && zb.Nguon == NguonSo.MacDinh) || (zn != null && zn.Nguon == NguonSo.MacDinh && Chu(ds, "TL_Z_NUOC") == ""))
                dv.CanhBaoVao.Add("Chưa nhập cao độ trục bơm / mực nước thấp nhất (TL_Z_BOM, TL_Z_NUOC): tạm z_B = " + SoVn.VietGon(dv.ZBom, 3) +
                    " m, z_n = " + SoVn.VietGon(dv.ZNuoc, 3) + " m");
            double qNg = Doc0(ds, "TL_Q_NGOAI", 0, loi); bool dien = Chu(ds, "TL_NGOAI_DIEN") == "Có";
            dv.TNgoaiH = Doc0(ds, "TL_T_NGOAI", Bang7336.Nguong("t_ngoai_nha_h"), loi);
            dv.QNgoai = dien ? qNg : 0;       // 9.3 #12, #17: chỉ cộng khi thuộc diện Phụ lục C (QCVN 10:2025/BCA 2.3.1)
            dv.NhacNgoai = HongBom.NhacNgoai(dien, qNg, dv.TNgoaiH, "TL_NGOAI_DIEN", "TL_T_NGOAI");
            if (dv.NhacNgoai != "") dv.CanhBaoVao.Add(dv.NhacNgoai);
            dv.QBomChon = Doc(ds, "TL_BOM_Q", false, loi); dv.HBomChon = Doc(ds, "TL_BOM_H", false, loi);
            dv.QBu = Doc(ds, "TL_BU_Q", false, loi); dv.HBu = Doc(ds, "TL_BU_H", false, loi); dv.VBeChon = Doc(ds, "TL_BE", false, loi);
            dv.BomBu = new string[] { "", "co", "khong" }[Chon(ds, "TL_BOM_BU", BOM_BU)]; dv.DuPhongDien = Chon(ds, "TL_BOM_DU_PHONG", DU_PHONG) == 1; dv.ChoBe = new string[] { "", "duoi", "ngang" }[Chon(ds, "TL_CHO_BE", CHO_BE)];
            dv.GioPhucHoi = Bang7336.Nguong(GIO_PHUC_HOI[Chon(ds, "TL_HANG_NHA", HANG_NHA)]); dv.GioDau = Doc0(ds, "TL_GIO_DAU", dv.GioDau, loi); dv.KwDiesel = Doc(ds, "TL_KW_DIESEL", false, loi);
            int.TryParse(Chu(ds, "TL_DN_CAP_BE"), out dv.DnCapBe); int.TryParse(Chu(ds, "TL_DN_TIEP"), out dv.DnTiep); int.TryParse(Chu(ds, "TL_DN_THU"), out dv.DnThu); // "Tự động" ra 0
            dv.ViTriBdk = Chu(ds, "TL_VI_TRI_BDK") == VI_TRI_BDK[1] ? "nguon" : "tram_bom";
            dv.SoTruc = Chu(ds, "TL_VE_BOM_SO_TRUC") == "2" ? 2 : 1;
            if (veBom != null) foreach (DoanVeBom d in veBom) if (d != null) dv.VeBom.Add(d);
            for (int i = 0; i < dv.VeBom.Count; i++)
            {
                if (dv.VeBom[i].Dn <= 0) loi.Add("Về bơm dòng " + (i + 1) + ": thiếu DN (TL_VE_BOM)");
                if (!(dv.VeBom[i].L >= 0)) loi.Add("Về bơm dòng " + (i + 1) + ": chiều dài L không hợp lệ (TL_VE_BOM)");
            }
            // ----- quét -----
            dv.ZThatTuyetDoi = Chu(ds, "TL_Z_THAT") == Z_THAT[1];
            dv.NoiGiao = Chu(ds, "TL_NOI_GIAO") != "Không";
            dv.DsNut = Doc0(ds, "TL_DS_NUT", dv.DsNut, loi); dv.DsDau = Doc0(ds, "TL_DS_DAU", dv.DsDau, loi); dv.DsHong = Doc0(ds, "TL_DS_HONG", dv.DsHong, loi);
            dv.DsOngDung = Doc0(ds, "TL_DS_ONG_DUNG", dv.DsOngDung, loi); dv.DsChuDn = Doc0(ds, "TL_DS_CHU_DN", dv.DsChuDn, loi);
            // ----- họng -----
            if (Chu(ds, "TL_HONG_CO") == "Có")
            {
                HongTl h = new HongTl();
                h.Rieng = Chu(ds, "TL_HONG_MACH") == MACH[1];
                double st = Doc(ds, "TL_HONG_SO_TIA", true, loi);
                h.SoTia = double.IsNaN(st) ? 0 : (int)Math.Round(st);
                h.QTia = Doc(ds, "TL_HONG_Q_TIA", true, loi);
                h.QMin1Tia = Doc0(ds, "TL_HONG_Q_MIN", Q_MIN_1_TIA, loi);
                h.QThem = Doc0(ds, "TL_HONG_Q_THEM", 0, loi);
                h.PLang = Doc(ds, "TL_HONG_P_LANG", true, loi);
                h.LVoiH7 = double.Parse(L_H7[Chon(ds, "TL_HONG_L_H7", L_H7)], CultureInfo.InvariantCulture);
                h.LVoiThuc = Doc0(ds, "TL_HONG_L_VOI", h.LVoiH7, loi);
                h.Dn = (int)Math.Round(Doc0(ds, "TL_HONG_DN", 50, loi));
                h.Kp = Doc(ds, "TL_HONG_KP", true, loi);
                h.ChiPhanVuot = Chu(ds, "TL_HONG_CACH_VOI") == CACH_VOI[1];
                h.CaoVan = Doc0(ds, "TL_HONG_CAO_VAN", h.CaoVan, loi);
                h.LNhanh = Doc0(ds, "TL_HONG_L_NHANH", 0, loi);
                h.DzNguon = Doc0(ds, "TL_HONG_DZ", 0, loi);
                h.CaoTia = Doc(ds, "TL_HONG_CAO_TIA", true, loi);
                h.CaoTiaMin = Bang7336.CaoTiaMin(LOAI_NHA_MA[Chon(ds, "TL_HONG_LOAI_NHA", LOAI_NHA)]);
                dv.Hong = h;
                ThamSo tl = Tim(ds, "TL_HONG_Q_TIA");
                if (tl != null && !string.IsNullOrEmpty(tl.GhiChu) && tl.Nguon == NguonSo.Tinh) dv.CanhBaoVao.Add("Họng: " + tl.GhiChu);
            }
            return dv;
        }

        // ----- GhiDe (mục 7.5): { "TL_*": "giá trị VN", "_ve_bom": [ {dn, l, ca, hut, kt} ], "_hang_ong": { "125": "han_dien|133|3,5" } } -----
        // canhBao (null = bỏ): file thiếu / hỏng, khoá lạ, giá trị sai — người gọi chép vào DauVaoMang.CanhBaoVao
        public static void GhiDe(List<ThamSo> ds, string fileJson, List<DoanVeBom> veBom, Dictionary<int, HangB2> hangOng, List<string> canhBao)
        {
            if (ds == null) return;
            List<string> cb = canhBao ?? new List<string>();
            if (string.IsNullOrEmpty(fileJson)) return;
            if (!File.Exists(fileJson)) { cb.Add("File ghi đè tham số không tồn tại: " + fileJson); return; }
            Dictionary<string, object> g;
            try { g = DocJson.Obj(DocJson.Doc(fileJson)); }
            catch (Exception ex) { cb.Add("File ghi đè tham số đọc lỗi (" + fileJson + "): " + ex.Message); return; }
            if (g == null) { cb.Add("File ghi đè tham số không phải object JSON: " + fileJson); return; }
            GhiDe(ds, g, veBom, hangOng, cb);
        }

        public static void GhiDe(List<ThamSo> ds, Dictionary<string, object> g, List<DoanVeBom> veBom, Dictionary<int, HangB2> hangOng, List<string> cb)
        {
            foreach (KeyValuePair<string, object> kv in g)
            {
                if (kv.Key == "_ve_bom")
                {
                    object[] m = DocJson.Mang(kv.Value);
                    if (m == null) { cb.Add("Ghi đè: _ve_bom phải là mảng"); continue; }
                    if (veBom == null) { cb.Add("Ghi đè: _ve_bom bị bỏ qua (không có danh sách về bơm)"); continue; }
                    veBom.Clear();
                    for (int i = 0; i < m.Length; i++)
                    {
                        Dictionary<string, object> d = DocJson.Obj(m[i]);
                        if (d == null) { cb.Add("Ghi đè: _ve_bom[" + i + "] không phải object"); continue; }
                        DoanVeBom v = new DoanVeBom();
                        double dn = DocJson.So(DocJson.Lay(d, "dn"));
                        v.Dn = double.IsNaN(dn) ? 0 : (int)Math.Round(dn);
                        v.L = DocJson.So(DocJson.Lay(d, "l"));
                        v.CaQ = LaDung(DocJson.Lay(d, "ca"));
                        v.Hut = LaDung(DocJson.Lay(d, "hut"));
                        v.KtGhiDe = DocJson.So(DocJson.Lay(d, "kt"));
                        if (v.Dn <= 0 || double.IsNaN(v.L)) cb.Add("Ghi đè: _ve_bom[" + i + "] thiếu dn hoặc l");
                        veBom.Add(v);
                    }
                    continue;
                }
                if (kv.Key == "_hang_ong")
                {
                    Dictionary<string, object> d = DocJson.Obj(kv.Value);
                    if (d == null) { cb.Add("Ghi đè: _hang_ong phải là object"); continue; }
                    foreach (KeyValuePair<string, object> h in d)
                    {
                        int dn;
                        string[] p = DocJson.Chu(h.Value).Split('|');
                        if (!int.TryParse(h.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, out dn) || p.Length != 3)
                        { cb.Add("Ghi đè: _hang_ong \"" + h.Key + "\": \"" + DocJson.Chu(h.Value) + "\" phải dạng \"loai|od|day\""); continue; }
                        double od = SoVn.DocSoNhap(p[1]), day = SoVn.DocSoNhap(p[2]);
                        HangB2 chon = null;
                        foreach (HangB2 r in Bang7336.CacHangB2(p[0].Trim(), dn))
                            if (Math.Abs(r.Od - od) < 1e-9 && Math.Abs(r.Day - day) < 1e-9) { chon = r; break; }
                        if (chon == null) { cb.Add("Ghi đè: Bảng B.2 không có hàng " + h.Key + " = " + DocJson.Chu(h.Value)); continue; }
                        if (hangOng != null) hangOng[dn] = chon; else cb.Add("Ghi đè: _hang_ong bị bỏ qua (không có danh sách hàng ống)");
                    }
                    continue;
                }
                ThamSo t = Tim(ds, kv.Key);
                if (t == null) { cb.Add("Ghi đè: khoá lạ \"" + kv.Key + "\" (bỏ qua)"); continue; }
                string gt;
                if (kv.Value is string) gt = ((string)kv.Value).Trim();
                else if (kv.Value is bool) gt = (bool)kv.Value ? "Có" : "Không";
                else
                {
                    double x = DocJson.So(kv.Value);
                    if (double.IsNaN(x)) { cb.Add("Ghi đè: " + kv.Key + " giá trị không đọc được"); continue; }
                    gt = SoVn.VietGon(x, 10);
                }
                if (t.LuaChon != null && Array.IndexOf(t.LuaChon, gt) < 0)
                { cb.Add("Ghi đè: " + kv.Key + " = \"" + gt + "\" không thuộc lựa chọn (" + string.Join(" | ", t.LuaChon) + ")"); continue; }
                t.GiaTri = gt; t.Nguon = NguonSo.Nhap;
            }
            CapNhatTraBang(ds);
        }
        static bool LaDung(object o)
        {
            if (o is bool) return (bool)o;
            string s = DocJson.Chu(o).Trim().ToLowerInvariant();
            return s == "true" || s == "1" || s == "có" || s == "co";
        }
    }
}
