using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThuyLuc
{
    // Mục 4.7–4.8: họng nước vách tường, P_H, tổn thất cục bộ, Q bơm, thể tích bể.
    public static class HongBom
    {
        // P_lăng + K_p·q_t²·L_tính/100 (MPa; h = Kp·q²·l (m) theo TCVN 4513 6.19, /100 đổi m → MPa)
        public static double PvtTaiTu(HongTl h)
        {
            if (h == null) return double.NaN;
            double kp = double.IsNaN(h.Kp) ? Bang7336.KpVoi(h.Dn) : h.Kp;
            return h.PLang + kp * h.QTia * h.QTia * LTinh(h) / TriSoTl.M_MPA;
        }

        // L tính tổn thất vòi: mặc định cộng toàn bộ vòi (quy tắc người dùng); tùy chọn chỉ phần vượt L_H7 (QCVN 10 H.2.7 CT1)
        internal static double LTinh(HongTl h) { return h.ChiPhanVuot ? Math.Max(0, h.LVoiThuc - h.LVoiH7) : h.LVoiThuc; }

        // P_H = (z_nước − z_bơm)/100 — áp đầu vào bơm (B.3.9)
        public static double PH(DauVaoMang dv) { return (dv.ZNuoc - dv.ZBom) / TriSoTl.M_MPA; }

        // B.3.13: 20 % tổn thất dọc đường (gồm cả bộ điều khiển) | B.3.12 chi tiết: ΣP_CB1 + P_CB2
        public static double CucBo(DauVaoMang dv, double sumDocDuong)
        {
            return dv.CucBoChiTiet ? dv.PCB1 + dv.PCB2 : TriSoTl.CUC_BO * sumDocDuong;
        }

        // max(Q_CT + QVT, Q_yc + SoTia·QMin1Tia) + QThem — B.3.8 + quy tắc người dùng QBmin [KBT:15, 25]; H.2.3 QThem
        public static double QBomTrong(DauVaoMang dv, double qct, double qyc, double qvt, out string nhanh)
        {
            double qhMin = dv.Hong != null ? dv.Hong.SoTia * dv.Hong.QMin1Tia : 0;
            double a = qct + qvt, b = qyc + qhMin;
            nhanh = a >= b ? "Q_CT + QVT" : "Q_yc + QHmin";
            return Math.Max(a, b) + (dv.Hong != null ? dv.Hong.QThem : 0);
        }

        // Nước chữa cháy ngoài nhà (9.3 #12, #17: chỉ tính khi thuộc diện Phụ lục C): câu CẢNH BÁO dùng chung hai chế độ; "" = không có gì phải xem
        internal static string NhacNgoai(bool thuocDien, double q, double tH, string maDien, string maT, string congVao = "tính vào Q bơm")
        {
            string sq = SoVn.VietGon(q, 3) + " l/s";
            if (!thuocDien) return q > 0 ? "Q ngoài nhà " + sq + " KHÔNG cộng vào Q bơm: " + maDien + " = Không (QCVN 10:2025/BCA 2.3.1, Bảng C.1)" : "";
            if (!(q > 0)) return "Thuộc diện cấp nước chữa cháy ngoài nhà (QCVN 10:2025/BCA 2.3.1, Bảng C.1) nhưng Q ngoài = 0: chung bơm thì nhập Q theo H.1.2 (Bảng H.2–H.4); " +
                "được miễn nếu trụ / bến lấy nước trong 400 m đủ lưu lượng (2.3.2)";
            double t1 = Bang7336.Nguong("t_ngoai_1h"), t3 = Bang7336.Nguong("t_ngoai_nha_h"), q4 = Bang7336.Nguong("q_ngoai_1h_f1_f4"), q5 = Bang7336.Nguong("q_ngoai_1h_f5");
            string s = "Q ngoài nhà " + sq + " " + congVao + ", bể trữ " + SoVn.VietGon(tH, 2) + " h (" + maT + "); cột áp tuyến ngoài nhà CHƯA tính, kiểm riêng", h1 = SoVn.VietGon(t1, 2) + " h", h3 = SoVn.VietGon(t3, 2) + " h";
            if (tH < t1) s += ". H.1.3.3 không có mức nào dưới " + h1;
            else if (tH < t3) s += q > q4 ? ". Dưới " + h3 + " chỉ khi thuộc ngoại lệ H.1.3.3" : "";
            else if (q <= q5) s += ". H.1.3.3 cho lấy " + h1 + " khi Q theo Bảng H.2–H.4 đến " + SoVn.VietGon(q4, 1) + " l/s (nhà F1–F4) hoặc đến " + SoVn.VietGon(q5, 1) + " l/s (nhà F5)";
            return s;
        }

        // tPhut: thời gian chữa cháy của hệ thống (TL_T), chỉ có họng nước thì 1 h (QCVN 10 H.2.9). m³ = 3,6·(tPhut/60)·qBomTrong + 3,6·TNgoaiH·QNgoai (B.3.15, B.3.16, QCVN 10 H.2.9, H.1.3.3); 3,6 = đổi l/s·h → m³
        public static double TheTichBe(DauVaoMang dv, double qBomTrong, double tPhut)
        {
            return 3.6 * (tPhut / 60.0) * qBomTrong + 3.6 * dv.TNgoaiH * dv.QNgoai;
        }
    }

    // Trị số giới hạn quy chuẩn dùng trong mã thủy lực: ĐỌC từ thuy_luc_7336.json khoá "nguong" (mỗi khoá có nguon + nguyen_van, W6)
    // qua Bang7336.Nguong — không viết cứng trong mã. Thiếu khoá ⇒ Exception nêu file (GiaiMang chép vào kq.Loi).
    internal static class TriSoTl
    {
        public const double M_MPA = 100;        // đổi m cột nước → MPa trong công thức "Z = H/100" (B.3.9, tcvn-7336-2021-thuy-luc.md:834) — hệ số công thức, không phải ngưỡng
        public static double V_MAX { get { return Bang7336.Nguong("v_max"); } }                       // B.1.9 :543
        public static double V_HUT { get { return Bang7336.Nguong("v_max_hut"); } }                   // B.1.9 :543 ống hút
        public static double P_DAU_MAX { get { return Bang7336.Nguong("p_dau_max"); } }               // 5.1.4 :244
        public static double P_BDK_MAX { get { return Bang7336.Nguong("p_bdk_max"); } }               // B.3.14 :874
        public static double P_HONG_MAX { get { return Bang7336.Nguong("p_hong_ket_hop_max"); } }     // 5.2.23 :360
        public static double KC_MIN { get { return Bang7336.Nguong("kc_dau_min"); } }                 // 5.2.22 :358
        public static double CUC_BO { get { return Bang7336.Nguong("cuc_bo_ti_le"); } }               // B.3.13 :872
        public static double P_HONG_H26 { get { return Bang7336.Nguong("p_van_hong_max"); } }         // QCVN 10 H.2.6 PLH:213
        public static int SO_TIA_TU_MAX { get { return (int)Math.Round(Bang7336.Nguong("so_tia_tu_max")); } }        // H.2.11 CT2 PLH:229
        public static int DN_XA_MIN { get { return (int)Math.Round(Bang7336.Nguong("dn_xa_min")); } }               // 5.5.6 :420
        public static int DN_HONG_MIN { get { return (int)Math.Round(Bang7336.Nguong("dn_hong_chung_min")); } }      // H.2.15 PLH:234
        public static double Q_HONG_DN50 { get { return Bang7336.Nguong("q_tia_dn50_max"); } }        // H.2.7 CT2 PLH:220
        public static double T_HONG_H { get { return Bang7336.Nguong("t_hong_rieng_h"); } }           // QCVN 10 H.2.9: nhà chỉ có họng nước
        // quy ước plugin (không phải quy chuẩn)
        public const double TI_LE_DUNG = 0.7;   // đoạn |Δz| ≥ 0,7·L coi là đứng (PDĐ2)
        public const double BUOC_MAC_DINH = 3;  // a_n, a_d khi không đo được (mục 4.5)
        public const double MANG_THIEU = 0.01, MANG_DU = 1.5;   // K19, quy ước plugin: thấp hơn giải mạng quá 1 % ⇒ bơm có thể thiếu; áp sau bơm cao hơn quá 1,5 lần ⇒ nên giải mạng
        public const double HOA = 1e-6;         // m, m²: hai chiều dài / diện tích tính từ toạ độ lệch nhau không quá mức này là bằng nhau (nhiễu số thực ở toạ độ VN2000 ≈ 1e-9)
    }
}
