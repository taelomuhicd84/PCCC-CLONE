// TrinhBayTs.cs — kết quả chế độ TÍNH NHANH (TsKetQua) → SoTinh: mỗi bước "công thức → ký hiệu + đơn vị → số thay vào → kết quả → căn cứ",
// bảng hàng / đoạn, phép kiểm (cảnh báo lõi TS → PhepKiem). Số hiện kiểu VN (SoVn).
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public static class TrinhBayTs
    {
        const string T = "TCVN 7336:2021 ";
        static string V(double x, int le) { return SoVn.Viet(x, le); }
        static string G(double x) { return SoVn.VietGon(x, 6); }

        public const string KHAC_WEB = "đổi 1 MPa = 100 m như chế độ bản vẽ (web dùng 101,972 ⇒ PB (m), H bơm lệch web ≈ 2 %); Q ngoài nhà chỉ tính khi thuộc diện (TS_NGOAI_DIEN = Có; web luôn cộng)";
        public const string R4_BAT = "Sửa R4 = Có (mặc định): số đầu chọn theo Ω của bố trí, chỉ cộng P_van khi TS_CONG_P_VAN = Có, Q ngoài nhà cộng đủ vào Q bơm, bể theo t Bảng 1 + ngoài nhà 3 h, vận tốc xét mọi nhánh";
        public const string R4_TAT = "Sửa R4 = Không (y web): số đầu chọn theo Ω = 12/9 cố định, cộng P_van, Q ngoài nhà chỉ ở nhánh Q_min, bể 60 phút + ngoài nhà 2 h, vận tốc bỏ nhánh phải";
        public const string CC_LUU_Y = "Khác chế độ bản vẽ: cục bộ 20 % trên (PJ − P1) — căn cứ B.3.13, B.3.15 TCVN 7336:2021, H.1.3.3 QCVN 10:2025.";

        public static SoTinh Tao(TsSoLieu sl, TsKetQua kq, List<ThamSo> ds)
        {
            SoTinh so = new SoTinh();
            so.TieuDe = "Thuyết minh tính toán thủy lực sprinkler (TCVN 7336:2021 Phụ lục B) — chế độ tính nhanh";
            so.HangMuc = "10 Thủy lực"; so.CheDo = "Tính nhanh"; so.BanVe = "";
            if (ds != null) so.DsThamSo.AddRange(ds);
            if (sl == null || kq == null) { so.GhiChu.Add("Chưa có kết quả tính."); return so; }
            bool sua = sl.SuaR4;
            so.LuuYDau = "Tính nhanh theo thuật toán lõi web (Excel mẫu MAU_THUY_LUC_7336.xlsx). Khác web: " + KHAC_WEB + ". " + (sua ? R4_BAT : R4_TAT) + ". " + CC_LUU_Y;
            if (!string.IsNullOrEmpty(sl.MoTa)) so.GhiChu.Add(sl.MoTa);
            if (kq.NhanDien != null) so.GhiChu.Add("Nhận diện: " + string.Join("; ", kq.NhanDien.LyDo.ToArray()));

            // 1. K, P1
            const string N1 = "1. Đầu phun chủ đạo";
            if (!double.IsNaN(sl.K))
                so.ThemBuoc(N1, "Hệ số K (dạng q = K·√P)", "K", "K — l/(s·MPa^0,5)", G(sl.K), V(kq.K, 6), "l/(s·MPa^0,5)", T + "B.2.2 (q = 10·K·√P, K của B.2.2 = K/10)");
            else
                so.ThemBuoc(N1, "Đổi K từ gpm/psi^0,5", "K = K_gpm·0,0630902/√0,00689476", "K_gpm — gpm/psi^0,5; 1 gal/min = 0,0630902 l/s; 1 psi = 0,00689476 MPa",
                    "K = " + G(sl.KGpm) + "·0,0630902/√0,00689476", V(kq.K, 6), "l/(s·MPa^0,5)", "định nghĩa đơn vị; " + T + "B.2.2");
            so.ThemBuoc(N1, "Áp đầu chủ đạo", "P1 = (q1/K)²", "q1 — l/s; K — l/(s·MPa^0,5); P1 — MPa",
                "P1 = (" + G(sl.Q1) + "/" + V(kq.K, 6) + ")²", V(kq.P1, 6), "MPa", T + "B.2.2");

            // 2. nhánh hàng I
            const string N2 = "2. Nhánh hàng I (tính ngược từ đầu xa)";
            int nTrai = kq.QTrai == null ? 0 : kq.QTrai.Length;
            bool khongDx = kq.NhanDien != null && !kq.NhanDien.DoiXung && !kq.NhanDien.MotPhia && kq.QPhai != null;
            foreach (TsDongDoan d in kq.Doan)
            {
                if (!d.Ten.StartsWith("trái") && !d.Ten.StartsWith("phải")) continue;
                double tang = khongDx && sua ? Math.Sqrt(kq.PA / (d.Ten.StartsWith("trái") ? kq.PNutTrai : kq.PNutPhai)) : 1;      // Sửa R4 = Có: lõi trả Q, P của nhánh áp nhỏ SAU khi nâng về PA; = Không: số chưa nâng, như web
                so.ThemBuoc(N2, "Đoạn " + d.Ten + " DN" + d.Dn, "ΔP = Q²·L/(100·K_T); P_sau = P_trước + ΔP", "Q — l/s; L — m; K_T — l⁶/s² (Bảng B.2); ΔP — MPa",
                    "ΔP = " + V(d.Q, 4) + "²·" + G(d.L) + "/(100·" + G(d.Kt) + ")" + (tang > 1 + 1e-9 ? "; Q đã nhân " + V(tang, 4) + " = √(PA/P nút nhánh), P nhân bình phương số đó: xem bước điều chỉnh về áp lớn hơn" : ""),
                    "ΔP = " + V(d.DeltaP, 6) + "; P = " + V(d.PSau, 6), "MPa", T + "B.2.5, B.2.8" + (tang > 1 + 1e-9 ? ", B.2.11.3" : ""));
            }
            if (nTrai > 0)
                so.ThemBuoc(N2, "Lưu lượng từng đầu nhánh trái", "q_i = K·√P_i", "P_i — MPa", "q = " + DayVn(kq.QTrai, 4),
                    "Q_nhánh = " + V(kq.QNhanhTrai, 4) + "; P_nút = " + V(kq.PNutTrai, 6), "l/s; MPa", T + "B.2.2, B.2.9, B.2.10.1");
            if (khongDx)
            {
                so.ThemBuoc(N2, "Lưu lượng từng đầu nhánh phải", "q_i = K·√P_i", "P_i — MPa", "q = " + DayVn(kq.QPhai, 4),
                    "Q_nhánh = " + V(kq.QNhanhPhai, 4) + "; P_nút = " + V(kq.PNutPhai, 6), "l/s; MPa", T + "B.2.2, B.2.10.1");
                so.ThemBuoc(N2, "Hàng I hai nhánh không đối xứng (điều chỉnh về áp lớn hơn)", "PA = max(P'a, P\"a); QI = Q'·√(PA/P'a) + Q\"·√(PA/P\"a)", "P — MPa; Q — l/s",
                    "QI = " + V(kq.QNhanhTrai, 4) + "·√(" + V(kq.PA, 6) + "/" + V(kq.PNutTrai, 6) + ") + " + V(kq.QNhanhPhai, 4) + "·√(" + V(kq.PA, 6) + "/" + V(kq.PNutPhai, 6) + ")",
                    "QI = " + V(kq.QI, 4) + "; PA = " + V(kq.PA, 6), "l/s; MPa", T + "B.2.11.3");
            }
            else if (kq.NhanDien != null && kq.NhanDien.MotPhia)
                so.ThemBuoc(N2, "Hàng I một phía", "QI = Q_nhánh", "l/s", "QI = " + V(kq.QNhanhTrai, 4), V(kq.QI, 4), "l/s", T + "B.2.10");
            else
                so.ThemBuoc(N2, "Hàng I đối xứng", "QI = 2·Q_nhánh", "l/s", "QI = 2·" + V(kq.QNhanhTrai, 4), V(kq.QI, 4), "l/s", T + "B.2.10.6");
            so.ThemBuoc(N2, "Đặc tính hàng", "Bp = QI²/PA", "Bp — l²/(s²·MPa)", "Bp = " + V(kq.QI, 4) + "²/" + V(kq.PA, 6), V(kq.Bp, 4), "l²/(s²·MPa)", T + "B.2.10.9");

            // 3. ống chính, các hàng
            const string N3 = "3. Ống phân phối — các hàng";
            List<TsDongDoan> oc = Loc(kq.Doan, "ống chính");
            for (int i = 0; i < oc.Count && i + 1 < kq.Hang.Count; i++)
            {
                TsDongDoan d = oc[i];
                double qHang = kq.Hang[i + 1][0] - kq.Hang[i][0];
                so.ThemBuoc(N3, "Hàng " + (i + 2) + " (đoạn " + d.Ten + " DN" + d.Dn + ")",
                    "P_{i+1} = P_i + Q_i²·L/(100·K_T); Q_hàng = √(Bp·P_{i+1}); Q_{i+1} = Q_i + Q_hàng", "Q — l/s; P — MPa",
                    "P = " + V(kq.Hang[i][1], 6) + " + " + V(kq.Hang[i][0], 4) + "²·" + G(d.L) + "/(100·" + G(d.Kt) + "); Q_hàng = " + V(qHang, 4),
                    "P = " + V(kq.Hang[i + 1][1], 6) + "; Q = " + V(kq.Hang[i + 1][0], 4), "MPa; l/s", T + "B.2.10.10–B.2.10.13");
            }
            so.ThemBuoc(N3, "Lưu lượng sprinkler vùng tính", "Qsp = Q hàng cuối", "l/s", "Qsp = " + V(kq.Qsp, 4), V(kq.Qsp, 4), "l/s", T + "B.3.1");

            // 4. họng
            const string N4 = "4. Họng nước vách tường";
            if (sl.Hong != null)
            {
                TsHong h = LoiTs.HongMacDinh(sl.Hong, double.NaN);
                so.ThemBuoc(N4, "Lưu lượng họng", "QVT = n_t·q_tia", "n_t — tia; q_tia — l/s (Bảng H.7)", "QVT = " + G(h.SoTia) + "·" + G(h.QTia), V(kq.QVT, 3), "l/s", "QCVN 10:2025 Bảng H.5/H.6, H.7");
                so.ThemBuoc(N4, "Áp yêu cầu tại họng", "PVT = P_lăng + (L_vòi·q²·K_p + (A1·L1 + A2·L2)·q²)/100", "P — MPa; L — m; K_p (TCVN 4513 6.19); A — s²/l⁶ (Bảng B.1)",
                    "PVT = " + G(h.PLang) + " + (" + G(h.LVoi) + "·" + G(h.QTia) + "²·" + G(h.Kp) + " + (" + G(h.A1) + "·" + G(h.L1) + " + " + G(h.A2) + "·" + G(h.L2) + ")·" + G(h.QTia) + "²)/100",
                    V(kq.PVT, 6), "MPa", "QCVN 10:2025 Bảng H.7; TCVN 4513:1988 6.19; " + T + "Bảng B.1");
            }
            // 5. vòng / ống về bơm
            const string N5 = "5. Ống từ vùng tính về bơm";
            foreach (TsDongDoan d in Loc(kq.Doan, "vòng"))
                so.ThemBuoc(N5, "Đoạn " + d.Ten + " DN" + d.Dn, "ΔP = Q²·L/(100·K_T) (Q = cả lưu lượng hoặc ½ mỗi nửa vòng)", "Q — l/s; L — m; K_T — l⁶/s²",
                    "ΔP = " + V(d.Q, 4) + "²·" + G(d.L) + "/(100·" + G(d.Kt) + ")", "ΔP = " + V(d.DeltaP, 6) + "; P = " + V(d.PSau, 6), "MPa", T + "B.2.12, B.2.5");
            // PJ theo đúng trình tự lõi (LoiTs.TinhThuyLuc): cộng ΔP từng đoạn vòng; họng chung (không VtRieng) lấy max với PVT ở đoạn vòng đầu
            // (không có vòng: max ngay tại vùng tính)
            bool maxVt = sl.Hong != null && !sl.VtRieng;
            List<TsDongDoan> dsVong = Loc(kq.Doan, "vòng");
            string tsPj = V(kq.Pvung, 6);
            if (dsVong.Count == 0 && maxVt) tsPj = "max(" + tsPj + "; " + V(kq.PVT, 6) + ")";
            for (int i = 0; i < dsVong.Count; i++)
            {
                tsPj += " + " + V(dsVong[i].DeltaP, 6);
                if (i == 0 && maxVt) tsPj = "max(" + tsPj + "; " + V(kq.PVT, 6) + ")";
            }
            so.ThemBuoc(N5, "Áp cuối đường ống (họng song song: lấy max)",
                maxVt ? "PJ = max(P_vùng + ΔP_vòng 1; PVT) + Σ ΔP_vòng còn lại (không có vòng: PJ = max(P_vùng; PVT))" : "PJ = P_vùng + Σ ΔP_vòng",
                "P_vùng — áp nút hàng cuối, MPa; ΔP_vòng — MPa; PVT — áp yêu cầu tại họng, MPa", "PJ = " + tsPj, V(kq.PJ, 6), "MPa", T + "B.2.12; quy tắc người dùng [KBT:41]");

            // 6. bơm, bể, vận tốc
            const string N6 = "6. Bơm, bể, vận tốc";
            double pVan = sua ? (sl.CongPVan && !double.IsNaN(sl.PVan) ? sl.PVan : 0) : (double.IsNaN(sl.PVan) ? 0 : sl.PVan);
            double ph = double.IsNaN(sl.PH) ? 0 : sl.PH;
            so.ThemBuoc(N6, "Cột áp bơm", "PB = PJ + 0,2·(PJ − P1) + P_van + Z − P_H", "P — MPa; Z = H/100 — MPa; PB (m) = 100·PB (1 MPa = 100 m)",
                "PB = " + V(kq.PJ, 6) + " + 0,2·(" + V(kq.PJ, 6) + " − " + V(kq.P1, 6) + ") + " + G(pVan) + " + " + G(sl.Z) + " − " + G(ph),
                V(kq.PB, 6) + " (= " + V(kq.PB_m, 3) + " m)", "MPa", T + "B.3.9, B.3.13" + (sua ? "" : "; P_van theo tập huấn C07"));
            double qn = double.IsNaN(sl.QNgoai) ? 0 : sl.QNgoai;
            string tsH6 = "0";
            if (sl.Hong != null) tsH6 = G(sl.Hong.SoTia) + "·" + G(double.IsNaN(sl.Hong.QTiaH6) ? LoiTs.Q_TIA_H6_MD : sl.Hong.QTiaH6);
            // SuaR4: bơm chung = bơm trong nhà + Q_ngoài (B.3.8, QCVN 10 H.1.5.3), bể theo Qbơm_trong (= LoiTs.TinhThuyLuc)
            if (sua)
            {
                double qTrong = kq.Qbom - qn, tPhut = LoiTs.TPhutNhom(sl.Nhom);
                if (double.IsNaN(tPhut)) tPhut = LoiTs.T_PHUT_MD;
                so.ThemBuoc(N6, "Lưu lượng bơm", "Qbơm = max(Qsp + QVT; Q_min + n_t·q_H6) + Q_ngoài", "n_t — tia; q_H6 — l/s/tia (Bảng H.5/H.6); Q — l/s",
                    "Qbơm = max(" + V(kq.Qsp, 4) + " + " + V(kq.QVT, 3) + "; " + G(sl.QMin) + " + " + tsH6 + ") + " + G(qn), V(kq.Qbom, 4), "l/s", T + "B.3.8; quy tắc người dùng QBmin [KBT:15]; Q_ngoài chỉ khi thuộc diện " + TrinhBayTl.CC_NGOAI);
                so.ThemBuoc(N6, "Thể tích bể", "W = 3,6·(t/60)·Qbơm_trong + 3,6·t_ng·Q_ngoài", "Q — l/s; t — phút (Bảng 1); t_ng — h; W — m³",
                    "W = 3,6·(" + G(tPhut) + "/60)·" + V(qTrong, 4) + " + 3,6·" + G(LoiTs.T_NGOAI_H) + "·" + G(qn), V(kq.BeM3, 2), "m³", T + "B.3.15, B.3.16; QCVN 10:2025 H.1.3.3");
            }
            else
            {
                so.ThemBuoc(N6, "Lưu lượng bơm", "Qbơm = max(Qsp + QVT; Q_min + n_t·q_H6 + Q_ngoài)", "n_t — tia; q_H6 — l/s/tia (Bảng H.5/H.6); Q — l/s",
                    "Qbơm = max(" + V(kq.Qsp, 4) + " + " + V(kq.QVT, 3) + "; " + G(sl.QMin) + " + " + tsH6 + " + " + G(qn) + ")", V(kq.Qbom, 4), "l/s", T + "B.3.8; quy tắc người dùng QBmin [KBT:15]; Q_ngoài chỉ khi thuộc diện QCVN 10:2025/BCA 2.3.1, Bảng C.1");
                so.ThemBuoc(N6, "Thể tích bể", "W = 3,6·Qbơm + 3,6·2·Q_ngoài (Excel mẫu)", "Q — l/s; W — m³",
                    "W = 3,6·" + V(kq.Qbom, 4) + " + 3,6·2·" + G(qn), V(kq.BeM3, 2), "m³", "lõi web (Excel mẫu)");
            }
            so.ThemBuoc(N6, "Vận tốc lớn nhất", "v = 4·Q/(π·d²)", "Q — m³/s; d — m (đường kính trong Bảng B.2)", ThaySoVMax(sl, kq), V(kq.VMax, 3), "m/s", T + "B.1.9");
            so.ThemBuoc(N6, "Điểm kiểm đường đặc tính bơm (tham khảo)", "Q150 = 1,5·Qbơm; H(Q150) ≥ 0,65·H; H(0) ≤ 1,4·H", "m³/h; H = PB (m) = 100·PB (1 MPa = 100 m)",
                "Q150 = " + V(kq.Q150M3h, 2) + " m³/h; H = " + V(kq.PB_m, 2) + " m",
                "H ≥ " + V(kq.HMin150M, 2) + " m (" + V(kq.HMin150M / TriSoTl.M_MPA, 4) + " MPa); H(0) ≤ " + V(kq.HMax0M, 2) + " m (" + V(kq.HMax0M / TriSoTl.M_MPA, 4) + " MPa)", "m", "tập huấn C07 — CHƯA CÓ NGUYÊN VĂN văn bản");

            // bảng hàng + đoạn
            BangKq bh = new BangKq(); bh.Ten = "Bảng hàng (nút ống phân phối)"; bh.Cot = new string[] { "Hàng", "Q (l/s)", "P (MPa)" };
            for (int i = 0; i < kq.Hang.Count; i++) bh.Them(MucDat.ThongTin, (i + 1).ToString(), V(kq.Hang[i][0], 4), V(kq.Hang[i][1], 6));
            so.Bang.Add(bh);
            double vMax = Bang7336.Nguong("v_max");
            BangKq bd = new BangKq(); bd.Ten = "Bảng đoạn ống"; bd.Cot = new string[] { "Đoạn", "DN", "L (m)", "K_T", "Q (l/s)", "ΔP (MPa)", "P sau (MPa)", "v (m/s)" };
            foreach (TsDongDoan d in kq.Doan)
                bd.Them(d.V > vMax ? MucDat.KhongDat : MucDat.Dat, d.Ten, d.Dn.ToString(), G(d.L), G(d.Kt), V(d.Q, 4), V(d.DeltaP, 6), V(d.PSau, 6), V(d.V, 3));
            so.Bang.Add(bd);

            // phép kiểm
            so.ThemKiem("Lưu lượng sprinkler", "Qsp ≥ Q_min", V(kq.Qsp, 3) + " / " + G(sl.QMin) + " l/s", kq.Qsp >= sl.QMin, false, T + "B.3.1");
            so.ThemKiem("Vận tốc", "v ≤ " + G(vMax) + " m/s", V(kq.VMax, 3) + " m/s", kq.VMax <= vMax, false, T + "B.1.9");
            double pBdk = Bang7336.Nguong("p_bdk_max"), pDau = Bang7336.Nguong("p_dau_max");
            so.ThemKiem("Áp tại bộ điều khiển (≈ PB)", "PB ≤ " + G(pBdk) + " MPa", V(kq.PB, 3) + " MPa", kq.PB <= pBdk, true, T + "B.3.14");
            // 5.1.4 giới hạn áp TỐI ĐA của đầu: P1 là áp THẤP nhất vùng ⇒ kiểm cận trên P_vùng (áp nút hàng cuối ≥ mọi đầu trong vùng)
            so.ThemKiem("Áp lớn nhất đầu trong vùng (cận trên)", "P_vùng ≤ " + G(pDau) + " MPa", V(kq.Pvung, 3) + " MPa", kq.Pvung <= pDau, true, T + "5.1.4");   // cận trên (chưa phải áp đầu thật) ⇒ CẢNH BÁO, như K6b chế độ bản vẽ (LUAT.md)
            foreach (string c in kq.CanhBao)
            {
                if (c.StartsWith("KHÔNG ĐẠT: Q sprinkler") || c.StartsWith("Vận tốc ") || c.StartsWith("PB ") || (c.StartsWith("P1 ") && c.Contains("> 1 MPa"))) continue;
                PhepKiem pk = so.ThemKiem("Cảnh báo lõi", "", "", false, true, "");
                pk.GhiChu = c;
                if (c.Contains("ghi P_van")) pk.CanCu = "tập huấn C07";
                if (c.StartsWith("Ω = Stt/n")) pk.CanCu = LoiTs.CC_OMEGA; // Ω_max 12/9 không có trong Bảng 1 TCVN 7336
            }
            if (sua && !sl.CongPVan)
            {
                PhepKiem tt = so.ThemKiem("Tổn thất cụm van", "B.3.13: 20 % dọc đường gồm cả tổn thất trong bộ điều khiển", "không cộng P_van", true, false, T + "B.3.13");
                tt.Muc = MucDat.ThongTin;
            }
            return so;
        }

        // Đoạn đạt v_max của lõi: tìm trong bảng đoạn; chế độ sửa (L3) còn xét nhánh hàng I cấp ở áp nút hàng r (Q × √(P_r/PA), hàng không
        // có số liệu riêng). d trong suy từ v, Q của đoạn (= đúng d lõi đã dùng). Không tìm được (nhánh hàng riêng): ghi rõ.
        static string ThaySoVMax(TsSoLieu sl, TsKetQua kq)
        {
            double tol = 1e-9 * Math.Max(1, kq.VMax);
            foreach (TsDongDoan d in kq.Doan)
                if (Math.Abs(d.V - kq.VMax) <= tol) return ThaySoV(d.Q, d.V, d.Ten + " DN" + d.Dn);
            if (sl.SuaR4)
            {
                HashSet<int> rieng = new HashSet<int>();
                if (sl.HangRieng != null) foreach (TsHang h in sl.HangRieng) if (h != null) rieng.Add(h.ChiSo + 1);
                if (sl.HangCuoi != null) rieng.Add(kq.Hang.Count - 1);
                for (int r = 1; r < kq.Hang.Count; r++)
                {
                    if (rieng.Contains(r)) continue;
                    double f = Math.Sqrt(kq.Hang[r][1] / kq.PA);
                    foreach (TsDongDoan d in kq.Doan)
                        if ((d.Ten.StartsWith("trái") || d.Ten.StartsWith("phải")) && Math.Abs(d.V * f - kq.VMax) <= tol)
                            return ThaySoV(d.Q * f, d.V * f, "nhánh hàng " + (r + 1) + ", đoạn " + d.Ten + " DN" + d.Dn + ": Q = " + V(d.Q, 4) + "·√(" + V(kq.Hang[r][1], 6) + "/" + V(kq.PA, 6) + ")");
                }
            }
            return "v_max ở nhánh hàng có số liệu riêng (hàng cuối / hàng riêng) — lõi chưa trả Q, d của đoạn này; xem bảng đoạn ống";
        }
        static string ThaySoV(double q, double v, string doan)
        {
            double d = Math.Sqrt(4 * q / 1000 / (Math.PI * v));   // m
            return "v = 4·" + G(q / 1000) + "/(π·" + G(d) + "²) (" + doan + ")";
        }

        static List<TsDongDoan> Loc(List<TsDongDoan> ds, string dau)
        {
            List<TsDongDoan> kq = new List<TsDongDoan>();
            foreach (TsDongDoan d in ds) if (d.Ten.StartsWith(dau)) kq.Add(d);
            return kq;
        }
        static string DayVn(double[] x, int le)
        {
            string[] s = new string[x.Length];
            for (int i = 0; i < x.Length; i++) s[i] = SoVn.Viet(x[i], le);
            return string.Join(" / ", s);
        }
    }
}
