using System;
using System.Collections.Generic;
using System.Globalization;

namespace TKPCCC.TinhToan.ThuyLuc
{
    // Mục 4.9: KetQuaMang → SoTinh (bước tính: công thức → ký hiệu + đơn vị → số thay → kết quả → căn cứ; bảng NÚT / ĐOẠN / TỔNG; kiểm K1–K17).
    public static class TrinhBayTl
    {
        /// Bảng vẽ lên bản vẽ theo khuôn hồ sơ nộp thẩm định, đúng thứ tự (tên trong SoTinh.Bang).
        public static readonly string[] BANG_HO_SO = { "TÍNH TOÁN THÔNG SỐ HỆ THỐNG CHỮA CHÁY", "BẢNG TÍNH THỦY LỰC HỆ THỐNG CHỮA CHÁY", "KẾT QUẢ TÍNH TOÁN VÀ CHỌN BƠM", "THỂ TÍCH BỂ NƯỚC CHỮA CHÁY" };

        /// Bơm + bể ghi hồ sơ: số người dùng chọn, không thì quy ước plugin theo hồ sơ mẫu của người dùng — Q làm tròn lên 1 l/s, H lên bội 5 m, bơm bù áp 2 l/s và cao hơn bơm chính 10 m, bể lên 1 m³.
        public static BomChon ChonBom(KetQuaMang kq, DauVaoMang dv)
        {
            BomChon b = new BomChon();
            b.Q = double.IsNaN(dv.QBomChon) ? Math.Ceiling(kq.Qbom - 1e-6) : dv.QBomChon;
            b.H = double.IsNaN(dv.HBomChon) ? 5 * Math.Ceiling(kq.PB_m / 5 - 1e-6) : dv.HBomChon;
            b.QBu = double.IsNaN(dv.QBu) ? 2 : dv.QBu;
            b.HBu = double.IsNaN(dv.HBu) ? b.H + 10 : dv.HBu;
            b.VBe = double.IsNaN(dv.VBeChon) ? Math.Ceiling(kq.WBe - 1e-6) : dv.VBeChon;
            return b;
        }

        /// Đổi KqNut.Nhan, KqDoan.Nhan sang tên theo khuôn hồ sơ (đầu phun 1, 2, 3…; chỗ gom nhánh A, B, C…; về bơm D, E, F…). Gọi ngay sau GiaiMang.Giai.
        public static void DatTenNut(MangOng m, KetQuaMang kq) { }

        const string T = "TCVN 7336:2021 ";
        const string H = "QCVN 10:2025/BCA ";

        public static void DienSo(KetQuaMang kq, MangOng m, DauVaoMang dv, List<ThamSo> ds)
        {
            try { DienSoTrong(kq, m, dv, ds); }
            catch (Exception ex)
            {
                // thiếu file dữ liệu / ngưỡng ⇒ thông báo trong sổ, không ném ra lệnh CAD
                if (kq == null) return;
                if (kq.So == null) kq.So = new SoTinh();
                kq.So.ThemKiem("Lỗi chặn — chưa trình bày được", "đủ dữ liệu thuy_luc_7336.json", ex.Message, false, false, "");
            }
        }

        static void DienSoTrong(KetQuaMang kq, MangOng m, DauVaoMang dv, List<ThamSo> ds)
        {
            if (kq == null) return;
            SoTinh so = new SoTinh();
            so.TieuDe = "Thuyết minh tính toán thủy lực hệ thống chữa cháy sprinkler" + (dv != null && dv.Hong != null ? " + họng nước vách tường" : "");
            so.HangMuc = "10 Thủy lực"; so.CheDo = "Theo bản vẽ";
            if (ds != null) so.DsThamSo = ds;
            kq.So = so;
            if (kq.Loi.Count > 0 || m == null || dv == null)
            {
                foreach (string l in kq.Loi) so.ThemKiem("Lỗi chặn — chưa tính được", "sửa số liệu rồi tính lại", l, false, false, "");
                if (m == null || dv == null) so.ThemKiem("Lỗi chặn — chưa tính được", "có mạng và số liệu vào", "thiếu", false, false, "");
                return;
            }
            Dictionary<int, string> nhan = new Dictionary<int, string>();
            foreach (KqNut kn in kq.Nut) nhan[kn.Nut] = kn.Nhan;

            BuocThongSo(so, kq, m, dv);
            BuocDuongChuDao(so, kq, m, nhan);
            BuocVong(so, kq, nhan);
            BuocHong(so, kq, dv, nhan);
            BuocBom(so, kq, m, dv);
            Kiem(so, kq, m, dv, nhan);
            Bang(so, kq, m, dv, nhan);
            foreach (string s in kq.CanhBao) if (s != dv.NhacNgoai) so.GhiChu.Add(s);      // câu này đã ở K18
            foreach (string s in kq.KhoiBo) so.GhiChu.Add("Bỏ " + s + " (Q = 0).");
            foreach (string s in kq.PhuongAnDauChuDao) so.GhiChu.Add(s);
            so.GhiChu.Add("PB (m) = 100·PB theo quy ước Z = H/100 (" + T + "B.3.9); 1 MPa = 100 m ở cả hai chế độ (người dùng chốt 18/12); lõi web dùng 101,972 ⇒ số mét lệch web ≈ 2 %.");
            so.GhiChu.Add("Sơ đồ không gian vẽ theo trục đo xiên — kiểu chiếu, góc, hệ số, cỡ chữ là quy ước chọn được (CHƯA CÓ NGUYÊN VĂN về hình chiếu).");
        }

        static string V(double x, int n) { return SoVn.Viet(x, n); }
        static string G(double x, int n) { return SoVn.VietGon(x, n); }
        static string NhanCua(Dictionary<int, string> nh, int v) { string s; return v >= 0 && nh.TryGetValue(v, out s) ? s : "—"; }

        static void BuocThongSo(SoTinh so, KetQuaMang kq, MangOng m, DauVaoMang dv)
        {
            string n1 = "1. Thông số thiết kế";
            so.ThemBuoc(n1, "Nhóm nguy cơ, cường độ, lưu lượng, diện tích, thời gian", "tra bảng", "i l/(s·m²); Q_H l/s; S m²; t phút",
                "nhóm " + dv.Nhom + (dv.CaoPhong > 0 ? ", H = " + G(dv.CaoPhong, 2) + " m" : ""),
                "i = " + G(dv.I, 4) + "; Q_H = " + G(dv.Qmin, 2) + "; S = " + G(dv.Smin, 1) + "; t = " + G(dv.TPhut, 0), "", dv.CanCuBang != "" ? dv.CanCuBang : T + "Bảng 1, 2, 3");
            if ((dv.CachVung == "DaGiac" || dv.CachVung == "Chon") && dv.DaGiac != null)
            {
                // Stt = VungTinh.DienTich(đa giác) (mục 4.5) — in đúng công thức đã dùng, thay toạ độ đỉnh (m, hệ chung)
                List<string> dinh = new List<string>();
                foreach (double[] p in dv.DaGiac) dinh.Add("(" + G(p[0], 3) + "; " + G(p[1], 3) + ")");
                so.ThemBuoc(n1, "Diện tích vùng tính (đa giác người dùng)", "Stt = ½·|Σ(x_i·y_{i+1} − x_{i+1}·y_i)|", "x_i, y_i m (đỉnh đa giác); Stt m²",
                    dv.DaGiac.Count + " đỉnh: " + string.Join(", ", dinh.ToArray()), V(kq.Stt, 2), "m²", "KE_HOACH_THUY_LUC mục 4.5; quy tắc người dùng [KBT:11]");
            }
            else
                so.ThemBuoc(n1, "Diện tích vùng tính (hợp ô a_n × a_d)", "Stt = diện tích hợp các ô a_n × a_d tâm tại mỗi đầu hoạt động", "a_n, a_d m; Stt m²",
                    "a_n = " + G(kq.BuocN, 3) + "; a_d = " + G(kq.BuocD, 3) + "; n = " + kq.N, V(kq.Stt, 2), "m²", "quy tắc người dùng [KBT:11, 13]");
            so.ThemBuoc(n1, "Diện tích một đầu", "Ω = Stt/n", "Ω m²", G(kq.Stt, 2) + "/" + kq.N, V(kq.Omega, 3), "m²", "quy tắc người dùng 05/11 [KBT:13, 16] (C07)");
            so.ThemBuoc(n1, "Lưu lượng đầu chủ đạo", double.IsNaN(dv.Q1) ? "q1 = Ω·i" : "q1 nhập (TL_Q1)", "q1 l/s",
                double.IsNaN(dv.Q1) ? G(kq.Omega, 3) + "·" + G(kq.I, 4) : "nhập", V(kq.Q1, 4), "l/s", double.IsNaN(dv.Q1) ? "q1min [KBT:14]" : "người dùng nhập");
            so.ThemBuoc(n1, "Áp đầu chủ đạo", "P1 = (q1/K)²", "K l/(s·MPa^0,5) (= 10 × K của B.2.2)", "(" + G(kq.Q1, 4) + "/" + G(kq.K1, 5) + ")²", V(kq.P1, 5), "MPa",
                T + "B.2.2; K đầu chủ đạo: " + KGhiChu.TenNguon(m.Nut[kq.DauChuDao].NguonK));
            so.ThemBuoc(n1, "Lưu lượng yêu cầu", kq.HeSoCt5 < 1 ? "Q_yc = Q_H·Stt/S (Bảng 1 CT5 — vùng gồm mọi đầu)" : "Q_yc = Q_H", "Q_yc l/s",
                kq.HeSoCt5 < 1 ? G(kq.Qmin, 2) + "·" + G(kq.Stt, 2) + "/" + G(kq.Smin, 1) : G(kq.Qmin, 2), V(kq.Qyc, 3), "l/s", T + "Bảng 1 CT5, Bảng 3 CT4");
        }

        // các đoạn trên đường chủ đạo h* → … (theo nhãn: bắt đầu "1-"), dừng ở đoạn nửa vòng / về bơm
        static void BuocDuongChuDao(SoTinh so, KetQuaMang kq, MangOng m, Dictionary<int, string> nhan)
        {
            string n2 = "2. Đường chủ đạo (đầu chủ đạo → điểm hợp dòng → nguồn)";
            Dictionary<string, KqDoan> theoXa = new Dictionary<string, KqDoan>();
            foreach (KqDoan d in kq.Doan)
            {
                if (d.VeBom || d.NuaVong || string.IsNullOrEmpty(d.Nhan) || d.Nhan.EndsWith("/2")) continue;
                string xa = d.Nhan.Substring(0, d.Nhan.IndexOf('-'));
                if (!theoXa.ContainsKey(xa)) theoXa[xa] = d;
            }
            if (kq.DoiAp > 0)
                so.ThemBuoc(n2, "Dời áp do áp họng lớn hơn tại nút rẽ (mục 4)", "P nút = P nút (sprinkler) + ΔP_họng; lưu lượng đầu giữ nguyên", "P MPa",
                    "ΔP_họng = phần áp họng còn thiếu sau khi giải vùng với Q_sprinkler" + (kq.TuHong >= 0 ? " + QVT" : " (tủ ảo: QVT lấy tại nguồn)") + "; áp các đoạn dưới đây đã cộng ΔP_họng", V(kq.DoiAp, 5), "MPa",
                    T + CC_SO);
            string cur = NhanCua(nhan, kq.DauChuDao);
            int dem = 0;
            KqDoan dd;
            while (theoXa.TryGetValue(cur, out dd) && dem++ < 60)
            {
                string kt = !double.IsNaN(dd.Kt) ? G(dd.Kt, 4) : "";
                string cong = !double.IsNaN(dd.Kt) ? "P_gần = P_xa + Q²·L/(100·K_T) + Δz/100" : "P_gần = P_xa + A·Q²·L/100 + Δz/100";
                string thay = !double.IsNaN(dd.Kt)
                    ? V(dd.PDau, 5) + " + " + G(dd.Q, 4) + "²·" + G(dd.L, 3) + "/(100·" + kt + ") + " + G(dd.DeltaZ * TriSoTl.M_MPA, 3) + "/100"
                    : V(dd.PDau, 5) + " + " + G(dd.A, 7) + "·" + G(dd.Q, 4) + "²·" + G(dd.L, 3) + "/100 + " + G(dd.DeltaZ * TriSoTl.M_MPA, 3) + "/100";
                so.ThemBuoc(n2, "Đoạn " + dd.Nhan + " DN" + dd.Dn, cong, "Q l/s; L m; K_T l⁶/s²; Δz m", thay, V(dd.PCuoi, 5), "MPa", T + "B.2.5, B.2.8 (B.3.11); Z = H/100 (B.3.9)");
                cur = dd.Nhan.Substring(dd.Nhan.IndexOf('-') + 1);
            }
            if (kq.CachGiai == "giai_mang")
                so.ThemBuoc(n2, "Phương pháp", "cân bằng lưu lượng tại mọi nút, áp nút duy nhất; ΔP = Q²·L/(100·K_T); q = K·√(P − P0); Z = H/100", "",
                    "giải mạng GGA (Todini–Pilati), mất cân bằng nút ≤ 1e-6 lần Q nguồn", "Q_CT = " + V(kq.Qct, 3) + " l/s", "", CC_GIAI_MANG);
            else if (!double.IsNaN(kq.SaiSoKiemCheo))
                so.ThemBuoc(n2, "Nhánh bên: đặc tính B (kiểm chéo)", "B = (Σ√B_i)²; Q = √(B·(P − P0)); qua đoạn B' = B/(1 + a·B)", "B l²/(s²·MPa)",
                    "Q_CT(đặc tính) so với Q_CT(giải nút): sai số " + kq.SaiSoKiemCheo.ToString("E2", CultureInfo.InvariantCulture), "Q_CT = " + V(kq.Qct, 3) + " l/s", "", T + "B.2.10.6, B.2.10.9, B.2.10.12, B.2.11.3");
            else if (!double.IsNaN(kq.DoiAp))
                so.ThemBuoc(n2, "Nhánh bên: cân bằng nút", "mỗi nút: Σ Q vào = Σ Q ra + q đầu + QVT (tại nút rẽ họng); q = K·√(P − P0); ΔP = Q²·L/(100·K_T)", "Q l/s",
                    "giải cân bằng nút (đặc tính đóng B không gộp được khi ống trong vùng mang thêm QVT)", "Q_CT = " + V(kq.Qct, 3) + " l/s", "", T + "B.2.2, B.2.5, B.2.8, B.3.8; [KBT:25]");
            else
                so.ThemBuoc(n2, "Nhánh bên khác cao độ", "q = K·√(P − P0), P0 = (z_đầu − z_ống)/100 (dẫn xuất từ B.2.2 + B.2.8)", "", "giải cân bằng nút (đặc tính đóng không gộp được khi P0 khác nhau)",
                    "Q_CT = " + V(kq.Qct, 3) + " l/s", "", T + "B.2.2, B.2.8, B.2.9");
            List<string> qi = new List<string>();
            foreach (KqNut kn in kq.Nut) if (kq.DauHoatDong.Contains(kn.Nut)) qi.Add(V(kn.QDau, 4));
            so.ThemBuoc(n2, "Tổng lưu lượng vùng tính", "Q_CT = Σ q_i", "q_i l/s", "n = " + kq.N + " đầu: " + string.Join(" + ", qi.ToArray()), V(kq.Qct, 4), "l/s", T + "B.3.1, B.3.4");
        }

        // so áp họng – sprinkler: chỉ phần "lấy áp lớn hơn" là điều khoản; B.2.11.3 còn tăng lưu lượng nhánh áp nhỏ hơn, plugin giữ nguyên
        const string CC_SO = "B.2.11.3 (lấy áp lớn hơn); [KBT:25, 41]; giữ nguyên lưu lượng đầu: quy ước plugin, không phải điều khoản";

        const string CC_GIAI_MANG = "phương pháp số, người dùng chọn (TL_PP_VONG) thay cho 50 % lưu lượng mỗi nửa vòng của B.2.12; cùng công thức " + T + "B.2.2, B.2.5, B.3.9";
        internal const string CC_NGOAI = H + "2.3.1, Bảng C.1; cộng đồng thời: suy ra từ B.3.8 và H.1.5.3 (nói về thể tích bể), không có câu riêng cho lưu lượng bơm";

        // dòng nửa vòng sau nút rẽ họng (GiaiMang.Di.HaiNua): mang ½ Q + QVT
        static bool NuaThemQvt(KqDoan d) { return d.DuongVong > 0 && d.GhiChu.Contains("+ QVT"); }

        static void BuocVong(SoTinh so, KetQuaMang kq, Dictionary<int, string> nhan)
        {
            string n3 = "3. Mạng vòng";
            if (kq.CachGiai == "b212")
            {
                const string CC = "TCVN 7336:2021 B.2.12 [C29] — mỗi nửa vòng ½ Q; quy ước nút n [KBT:22]; nửa bất lợi [KBT:57]";
                const string QU = "; khối nhiều vòng / hàng nối hai nhánh / lưới: hai nửa = hai đường rời nút ít sức cản nhất, cung = cây cụt nối các điểm vùng — "
                    + "QUY ƯỚC NGƯỜI DÙNG CHỐT 18/12 (#14), không phải điều khoản riêng";
                if (kq.NutKhoi.Count == 0) so.ThemBuoc(n3, "Mạng cụt trên đường cấp", "khối vòng chỉ mang nước họng (không có đầu vùng tính phía dưới)", "", "—", "—", "", T + "B.2.8–B.2.11");
                for (int i = 0; i < kq.NutKhoi.Count; i++)
                {
                    int[] kv = kq.NutKhoi[i];
                    string tx = NhanCua(nhan, kv[1]);
                    string ten = "Khối vòng " + (i + 1) + ": " + (kv[3] == 0 ? "vòng đơn" : kv[3] == 1 ? "khối nhiều vòng " + kv[2] + " đoạn" : "điểm cấp x giữa vùng tính");
                    if (kv[3] == 2)
                    {
                        so.ThemBuoc(n3, ten, "n = x: mạng cụt hai phía từ x, bỏ khe vòng xa nhất (thường thiên an toàn)", "", "n = x = nút " + tx, "không chia hai nửa", "", CC + QU);
                        continue;
                    }
                    double[] p = new double[3]; bool[] co = new bool[3]; bool themQvt = false;
                    foreach (KqDoan d in kq.Doan)
                    {
                        if (d.KhoiVong == i + 1 && NuaThemQvt(d)) themQvt = true;
                        if (d.KhoiVong != i + 1 || d.DuongVong < 1 || d.DuongVong > 2 || string.IsNullOrEmpty(d.Nhan)) continue;
                        string nh = d.Nhan.EndsWith("/2") ? d.Nhan.Substring(0, d.Nhan.Length - 2) : d.Nhan;
                        if (nh.EndsWith("-" + tx)) { p[d.DuongVong] = d.PCuoi; co[d.DuongVong] = true; }
                    }
                    so.ThemBuoc(n3, ten + ": cung + hai nửa", "mỗi nửa vòng mang ½ Q" + (themQvt ? " (nửa chứa nút rẽ họng: ½ Q + QVT từ nút rẽ tới x)" : "") + "; P_x = max(P_x,1; P_x,2)", "Q l/s; P MPa",
                        "n = nút " + NhanCua(nhan, kv[0]) + ", x = nút " + tx + (co[1] ? "; P_x,1 = " + V(p[1], 5) : "") + (co[2] ? "; P_x,2 = " + V(p[2], 5) : ""),
                        co[1] && co[2] ? V(Math.Max(p[1], p[2]), 5) : "—", "MPa", kv[3] == 0 ? CC : CC + QU);
                }
            }
            else if (kq.CachGiai == "giai_mang")
                so.ThemBuoc(n3, "Mạng vòng / lưới / khối nhiều vòng", "giải mạng (cân bằng nút)", "", "số khối vòng trên đường cấp: " + kq.SoKhoiVong, "phân lưu theo sức cản thật", "",
                    CC_GIAI_MANG);
            else so.ThemBuoc(n3, "Mạng cụt", "không có vòng trên đường cấp", "", "—", "—", "", T + "B.2.8–B.2.11");
        }

        static void BuocHong(SoTinh so, KetQuaMang kq, DauVaoMang dv, Dictionary<int, string> nhan)
        {
            HongTl h = dv.Hong;
            if (h == null) return;
            string n4 = "4. Họng nước vách tường";
            double kp = double.IsNaN(h.Kp) ? Bang7336.KpVoi(h.Dn) : h.Kp;
            so.ThemBuoc(n4, "Lưu lượng họng", "QVT = n_t·q_t", "n_t tia; q_t l/s", h.SoTia + "·" + G(h.QTia, 3), V(kq.QVT, 3), "l/s", H + "Bảng H.5/H.6, H.7");
            so.ThemBuoc(n4, "Áp tại tủ", "PVT = P_lăng + K_p·q_t²·L/100", "K_p; L m (" + (h.ChiPhanVuot ? "phần vượt L_H7, H.2.7 CT1" : "toàn bộ vòi, quy tắc người dùng") + ")",
                G(h.PLang, 3) + " + " + G(kp, 5) + "·" + G(h.QTia, 3) + "²·" + G(HongBom.LTinh(h), 2) + "/100", V(kq.PVT, 5), "MPa", H + "Bảng H.7; TCVN 4513:1988 6.19");
            string viTri = "tủ " + NhanCua(nhan, kq.TuHong) + " rẽ tại nút " + NhanCua(nhan, kq.NutRe) + (kq.TuHong < 0 && !h.Rieng ? " (tủ ảo tại nguồn)" : "");
            // tủ rẽ trong vùng sprinkler (dưới E): QVT đi trong bài giải của vùng (GiaiMang.GiaiCay); rẽ trên nửa vòng (dưới E hoặc trên trục): QVT chỉ đi nửa đó
            bool trenNua = kq.Doan.Exists(NuaThemQvt);
            if (trenNua) viTri += " (trên nửa vòng: nửa này mang ½ Q_sprinkler tới nút rẽ, ½ Q_sprinkler + QVT từ nút rẽ tới nút x cuối nửa vòng, nửa kia ½ Q_sprinkler; từ x về nguồn ống mang Q_sprinkler + QVT)";
            else if (!double.IsNaN(kq.DoiAp) && kq.CachGiai != "giai_mang") viTri += " (trong vùng sprinkler: từ nút rẽ về nguồn ống mang thêm QVT" + (kq.SoKhoiVong > 0 ? "; ống qua vòng thì mỗi nửa mang một nửa" : "") + ")";
            string thay, ketQua;
            if (!double.IsNaN(kq.PSpNutRe) && !double.IsNaN(kq.PHongNutRe))
            {
                double nhanh = kq.PHongNutRe - kq.PVT;   // Σ(a·QVT² + dz) nhánh c* → j
                thay = viTri + "; P_sprinkler(j) = " + V(kq.PSpNutRe, 5) + "; P_họng(j) = P_VT + Σ ΔP(c*→j) ± Δz = " + V(kq.PVT, 5) +
                    (nhanh < 0 ? " − " : " + ") + V(Math.Abs(nhanh), 5) + " = " + V(kq.PHongNutRe, 5);
                ketQua = "P(j) = max(" + V(kq.PSpNutRe, 5) + "; " + V(kq.PHongNutRe, 5) + ") = " + V(Math.Max(kq.PSpNutRe, kq.PHongNutRe), 5) + " MPa; đường nào quyết định cột áp bơm: so ở mục 6" +
                    (kq.DoiAp > 0 ? "; mọi áp nút vùng tính dời đều +" + V(kq.DoiAp, 5) + " MPa, lưu lượng đầu giữ nguyên" : "");
            }
            else
            {
                thay = "P_VT tại tủ = " + V(kq.PVT, 5);
                ketQua = "mạch họng riêng, không có nút rẽ: so PB_VT với PB_sp ở mục 6";
            }
            so.ThemBuoc(n4, "So áp tại nút rẽ", h.Rieng ? "hai mạch không chung ống: so cột áp ở bơm" : "P(j) = max(P_sprinkler; P_họng) — không cộng, không tăng lưu lượng đầu", "P MPa", thay, ketQua, "", T + CC_SO);
            so.ThemBuoc(n4, "Quy ước số tia", "đặt cả n_t tia ở một tủ bất lợi (thiên an toàn)", "", "n_t = " + h.SoTia, "—", "",
                "đơn giản hoá so với " + H + "H.2.11 CT2 (≤ 2 tia mỗi tủ, 2 tia từ 2 tủ)");
        }

        static void BuocBom(SoTinh so, KetQuaMang kq, MangOng m, DauVaoMang dv)
        {
            string n5 = "5. Đường về bơm";
            foreach (KqDoan d in kq.Doan)
            {
                if (!d.VeBom) continue;
                string thay = !double.IsNaN(d.Kt) ? V(d.PDau, 5) + " + " + G(d.Q, 4) + "²·" + G(d.L, 3) + "/(100·" + G(d.Kt, 4) + ")"
                                                   : V(d.PDau, 5) + " + " + G(d.A, 7) + "·" + G(d.Q, 4) + "²·" + G(d.L, 3) + "/100";
                so.ThemBuoc(n5, "Đoạn " + d.Nhan + " DN" + d.Dn + " (" + d.GhiChu + ")", "P += Q²·L/(100·K_T)", "Q l/s; L m", thay, V(d.PCuoi, 5), "MPa", d.CanCu);
            }
            List<string> dpB = new List<string>(); double pNg = kq.PJ;      // áp tại nguồn của đường quyết định cột áp (≤ áp nút nguồn = lớn hơn trong hai đường)
            foreach (KqDoan d in kq.Doan) if (d.VeBom) { dpB.Add(V(d.DeltaP, 5)); pNg -= d.DeltaP; }
            string duong = kq.HongThang ? "đường họng" : "đường đầu phun";
            so.ThemBuoc(n5, "Áp cuối đường ống", "P_J = P_nguồn + Σ ΔP_Bi (đoạn về bơm, số trục cấp " + dv.SoTruc + ")", "P MPa",
                V(pNg, 5) + (dpB.Count > 0 ? " + " + string.Join(" + ", dpB.ToArray()) : "") +
                (kq.PNguon - pNg > 1e-9 ? " (P_nguồn của " + duong + ", đường quyết định cột áp ở mục 6; áp nút nguồn " + V(kq.PNguon, 5) + " là của đường kia)" : ""), V(kq.PJ, 5), "MPa", T + "B.2.5; [KBT:24]");
            string n6 = "6. Bơm";
            if (!double.IsNaN(kq.PBHong))
                so.ThemBuoc(n6, "So cột áp hai đường", "PB = max(đường đầu phun; đường họng), mỗi đường = P_ĐP + P_DĐ + P_CB + Z − P_H, P_CB lấy theo tổn thất dọc đường của chính nó", "P_ĐP: P1 | P_VT; MPa",
                    kq.ThayPBHai, "PB = " + V(kq.PB, 4) + " MPa — " + duong + " quyết định (số của đường này ở các bước dưới)", "", "[KBT:41]; " + T + "B.3.9, B.3.13");
            double zDp = dv.ZBom + kq.Z * TriSoTl.M_MPA;   // = cao độ điểm quyết định GiaiMang dùng cho Z (đầu chủ đạo: tấm phun; họng: van tủ c*)
            double zNg = m != null && m.NutNguon >= 0 ? m.Nut[m.NutNguon].Z : double.NaN;
            double pDp = kq.HongThang ? kq.PVT : kq.P1;
            // đồng nhất thức GiaiMang (PB = P_J + P_CB + (z_nguồn − z_B)/100 − P_H, kiểm ≤ 1e-9) ⇒ P_DĐ1 + P_DĐ2 = P_J − P_ĐP − (z_ĐP − z_nguồn)/100
            so.ThemBuoc(n6, "Tổn thất dọc đường", "P_DĐ1 + P_DĐ2 = P_J − P_ĐP − (z_ĐP − z_nguồn)/100 (chuỗi kiểm soát; P_DĐ1 ngang gồm Σ ΔP_Bi về bơm, P_DĐ2 đứng)", "P MPa; z m",
                V(kq.PJ, 5) + " − " + V(pDp, 5) + " − (" + G(zDp, 3) + " − " + G(zNg, 3) + ")/100 = " + V(kq.PDD1 + kq.PDD2, 5) +
                (dpB.Count > 0 ? "; Σ ΔP_Bi = " + string.Join(" + ", dpB.ToArray()) : ""),
                "P_DĐ1 = " + V(kq.PDD1, 5) + "; P_DĐ2 = " + V(kq.PDD2, 5), "MPa", T + "B.3.9, B.3.10");
            so.ThemBuoc(n6, "Tổn thất cục bộ", dv.CucBoChiTiet ? "P_CB = ΣP_CB1 + P_CB2" : "P_CB = 20 %·(P_DĐ1 + P_DĐ2)", "P_CB, P_DĐ MPa",
                dv.CucBoChiTiet ? G(dv.PCB1, 4) + " + " + G(dv.PCB2, 4) : "0,2·(" + G(kq.PDD1, 5) + " + " + G(kq.PDD2, 5) + ")", V(kq.PCB, 5), "MPa",
                dv.CucBoChiTiet ? T + "B.3.12" : T + "B.3.13");
            so.ThemBuoc(n6, "Chênh cao", "Z = (z_ĐP − z_B)/100; P_H = (z_n − z_B)/100", "z m",
                "z_ĐP = " + G(zDp, 3) + " (" + (kq.HongThang ? "van tủ họng quyết định" : "tấm phun đầu chủ đạo") + "); z_B = " + G(dv.ZBom, 3) + "; z_n = " + G(dv.ZNuoc, 3) +
                ": Z = (" + G(zDp, 3) + " − " + G(dv.ZBom, 3) + ")/100; P_H = (" + G(dv.ZNuoc, 3) + " − " + G(dv.ZBom, 3) + ")/100",
                "Z = " + V(kq.Z, 5) + "; P_H = " + V(kq.PH, 5), "MPa", T + "B.3.9");
            bool coVt = !double.IsNaN(kq.PBVt);
            double pbSp = pDp + kq.PDD1 + kq.PDD2 + kq.PCB + kq.Z - kq.PH;   // = kq.PB trước khi so PB_VT (GiaiMang.HoanTat)
            so.ThemBuoc(n6, "Áp bơm", (coVt ? "PB_sp" : "PB") + " = P_ĐP + P_DĐ1 + P_DĐ2 + P_CB + Z − P_H", "MPa",
                G(pDp, 5) + " + " + G(kq.PDD1, 5) + " + " + G(kq.PDD2, 5) + " + " + G(kq.PCB, 5) + " + " + G(kq.Z, 5) + " − " + G(kq.PH, 5),
                coVt ? V(pbSp, 4) : V(kq.PB, 4) + " (" + V(kq.PB_m, 2) + " m)", "MPa", T + "B.3.9");
            if (coVt)
                so.ThemBuoc(n6, "Áp cần tại nguồn họng — mạch riêng, tủ bất lợi" + (kq.TuHong >= 0 && m.Nut[kq.TuHong].Handle != "" ? " " + m.Nut[kq.TuHong].Handle : ""),
                    "R_c* = P_VT + Σ a·Q² (tủ → nguồn họng) + (z_tủ − z_nguồn họng)/100", "MPa; z m", kq.ThayRc, V(kq.Rc, 5), "MPa",
                    T + "B.2.5, " + (kq.ThayRc.Contains("½ QVT") ? "B.2.12 [KBT:22], " : "") + "B.3.9" + (kq.ThayRc.Contains("(giải mạng)") ? "; " + CC_GIAI_MANG : ""));
            if (coVt)
                so.ThemBuoc(n6, "Áp bơm — mạch họng riêng", "PB_VT = R_c* + ΣΔP_Bi + P_CB + (z_nguồn họng − z_B)/100 − P_H; PB = max(PB_sp; PB_VT)", "MPa; z m; ΔP_Bi theo QVT (2 trục: ½ QVT), ống 'cả Q' / 'hút' theo Q cả hai mạch + Q_ngoài",
                    "PB_VT = " + kq.ThayPBVt + " = " + V(kq.PBVt, 4) + "; PB = max(" + V(pbSp, 4) + "; " + V(kq.PBVt, 4) + ")",
                    V(kq.PB, 4) + " (" + V(kq.PB_m, 2) + " m)", "MPa", T + "B.3.8, B.3.9");
            double qhMin = dv.Hong != null ? dv.Hong.SoTia * dv.Hong.QMin1Tia : 0, qThem = dv.Hong != null ? dv.Hong.QThem : 0;
            string nh;
            double qTinh = HongBom.QBomTrong(dv, kq.Qct, kq.Qyc, dv.Hong != null ? kq.QVT : 0, out nh) + dv.QNgoai;
            so.ThemBuoc(n6, "Lưu lượng bơm", "Qbom = max(Q_CT + QVT; Q_yc + QHmin) + Q_thêm + Q_ngoài", "l/s",
                "max(" + V(kq.Qct, 3) + " + " + V(kq.QVT, 3) + "; " + V(kq.Qyc, 3) + " + " + V(qhMin, 3) + ") + " + V(qThem, 3) + " + " + V(dv.QNgoai, 3) +
                " = " + V(qTinh, 3) + " (nhánh thắng: " + nh + ")" +
                (Math.Abs(qTinh - kq.Qbom) > 1e-9 ? "; bơm lấy Qbom lớn hơn của phương án khác (đầu chủ đạo / tủ họng / nút n; nhánh " + kq.NhanhQbom + ", xem ghi chú phương án) [KBT:58]" : ""),
                V(kq.Qbom, 3), "l/s", T + "B.3.8; [KBT:15, 25, 58]; " + H + "H.2.3; Q_ngoài chỉ khi thuộc diện " + CC_NGOAI);
            string n7 = "7. Bể";
            so.ThemBuoc(n7, "Thể tích nước chữa cháy", "W = 3,6·(t/60)·(Qbom − Q_ngoài) + 3,6·t_ngoài·Q_ngoài", "t phút; t_ngoài h; Q l/s",
                "3,6·(" + G(dv.TPhut, 0) + "/60)·(" + V(kq.Qbom, 3) + " − " + V(dv.QNgoai, 3) + ") + 3,6·" + G(dv.TNgoaiH, 2) + "·" + V(dv.QNgoai, 3),
                V(kq.WBe, 2), "m³", T + "B.3.15, B.3.16; " + H + "H.2.9, H.1.3.3");
            string n8 = "8. Áp lớn nhất ở điểm làm việc";
            so.ThemBuoc(n8, "Cận trên áp tại tủ / đầu", "P_max(e) = PB + P_H − (z_e − z_B)/100 (e: tủ / đầu thấp nhất nối nguồn)", "P MPa; z m",
                "tủ: " + ThayCanTren(kq, m, dv, LoaiNut.Hong, kq.ApTuMax) + "; đầu: " + ThayCanTren(kq, m, dv, LoaiNut.DauPhun, kq.ApDauMax),
                "tủ: " + V(kq.ApTuMax, 4) + "; đầu: " + V(kq.ApDauMax, 4), "MPa", T + "5.1.4, 5.2.23; " + H + "H.2.6 (áp động, không phải áp thủy tĩnh)");
        }

        // phần tử cho P_max (GiaiMang: z tủ = Z nút, z đầu = ZDau) ⇒ "handle z = …: PB + P_H − (z − z_B)/100"
        static string ThayCanTren(KetQuaMang kq, MangOng m, DauVaoMang dv, LoaiNut loai, double pMax)
        {
            if (m == null || double.IsNaN(pMax)) return "—";
            foreach (NutMang n in m.Nut)
            {
                if (n.Loai != loai) continue;
                double z = loai == LoaiNut.Hong ? n.Z : n.ZDau;
                if (Math.Abs(kq.PB + kq.PH - (z - dv.ZBom) / TriSoTl.M_MPA - pMax) > 1e-9) continue;
                return (n.Handle != "" ? n.Handle : "nút " + n.Id) + " z_e = " + G(z, 3) + ": " + V(kq.PB, 4) + " + " + V(kq.PH, 4) + " − (" + G(z, 3) + " − " + G(dv.ZBom, 3) + ")/100";
            }
            return "—";
        }

        static bool QuaNhanh(KqDoan d) { return !double.IsNaN(d.V) && d.V > (d.Hut ? TriSoTl.V_HUT : TriSoTl.V_MAX) + 1e-12; }

        static void Kiem(SoTinh so, KetQuaMang kq, MangOng m, DauVaoMang dv, Dictionary<int, string> nhan)
        {
            so.ThemKiem("K1 Lưu lượng hệ", "Q_CT ≥ Q_yc", V(kq.Qct, 3) + " ≥ " + V(kq.Qyc, 3), kq.Qct >= kq.Qyc - 1e-9, false, T + "B.3.1");
            so.ThemKiem("K2 Cường độ trung bình vùng tính", "Q_CT/Stt ≥ i", V(kq.Itb, 4) + " ≥ " + V(kq.I, 4), kq.Itb >= kq.I - 1e-12, false, T + "B.1.9 gạch 4");
            bool du = kq.Stt >= kq.Smin - TriSoTl.HOA, moiDau = !du && GomMoiDau(kq, m);
            so.ThemKiem("K3 Diện tích vùng tính", "Stt ≥ S (hoặc vùng gồm mọi đầu, áp CT5 khi bật)", V(kq.Stt, 2) + " / " + V(kq.Smin, 1) +
                (moiDau ? (kq.HeSoCt5 < 1 ? "; vùng gồm mọi đầu của tầng ⇒ áp CT5" : "; vùng gồm mọi đầu của tầng; CT5 tắt ⇒ Q_yc = Q_H") : ""),
                du || moiDau || kq.HeSoCt5 < 1, false, T + "Bảng 1");
            so.ThemKiem("K4 Diện tích một đầu", "Ω = Stt/n ≤ Ω_max", V(kq.Omega, 3) + " ≤ " + V(dv.OmegaMax, 1), kq.Omega <= dv.OmegaMax + TriSoTl.HOA, true, "quy tắc người dùng 05/11 (C07) — CHƯA CÓ NGUYÊN VĂN TCVN");
            List<string> vVuot = kq.Doan.FindAll(QuaNhanh).ConvertAll(delegate(KqDoan d) { return d.Nhan + ": " + G(d.V, 2) + " m/s"; });
            so.ThemKiem("K5 Vận tốc", "v ≤ 10 m/s; ống hút ≤ 2,8 m/s", vVuot.Count == 0 ? "v_max = " + V(kq.VMax, 2) + " m/s" : string.Join("; ", vVuot.ToArray()), vVuot.Count == 0, false, T + "B.1.9 gạch 2");
            List<string> pVuot = new List<string>(); bool kMd = false; int kDoan = 0;
            // họng quyết định cột áp (chung mạch hay mạch riêng cùng bơm) ⇒ áp đầu tăng thêm phần chênh hai đường, q giữ nguyên; không thấp hơn áp đã ghi ở bảng NÚT (DoiAp)
            double doi = Math.Max(kq.DoiAp > 0 ? kq.DoiAp : 0, kq.PB - kq.PBSp);
            foreach (int h in kq.DauHoatDong)
            {
                double k = m.Nut[h].K > 0 ? m.Nut[h].K : dv.KMacDinh;
                if (!(m.Nut[h].K > 0)) kMd = true;
                else if (KGhiChu.LaDoan(m.Nut[h].NguonK)) kDoan++;
                foreach (KqNut kn in kq.Nut)
                    if (kn.Nut == h) { double p = (kn.QDau / k) * (kn.QDau / k) + doi; if (p > TriSoTl.P_DAU_MAX) pVuot.Add(kn.Nhan + ": " + G(p, 3) + " MPa"); }
            }
            so.ThemKiem("K6 Áp đầu hoạt động", "P ≤ 1 MPa", pVuot.Count == 0 ? "đạt" : string.Join("; ", pVuot.ToArray()), pVuot.Count == 0, false, T + "5.1.4");
            so.ThemKiem("K6b Áp lớn nhất mọi đầu (cận trên)", "P_max ≤ 1 MPa", kq.DsDauVuot.Count == 0 ? V(kq.ApDauMax, 3) : "cần giảm áp / chia vùng: " + string.Join("; ", kq.DsDauVuot.ToArray()),
                kq.DsDauVuot.Count == 0, true, T + "5.1.4");
            so.ThemKiem("K7 Áp đầu chủ đạo", "P1 ≥ P_min hãng", V(kq.P1, 4) + " ≥ " + V(dv.PMinHang, 3), kq.P1 >= dv.PMinHang - 1e-12, true, "catalogue — CHƯA CÓ NGUYÊN VĂN");
            so.ThemKiem("K8 Áp bộ điều khiển (" + (dv.ViTriBdk == "nguon" ? "tại điểm nguồn" : "tại trạm bơm") + ")", "≤ 1 MPa (trừ khi thông số kỹ thuật cho phép)",
                V(kq.ApBoDieuKhien, 4), kq.ApBoDieuKhien <= TriSoTl.P_BDK_MAX + 1e-12, false, T + "B.3.14");
            HongTl hg = dv.Hong;
            if (hg != null)
            {
                so.ThemKiem("K9 Lăng họng", "q_t ≥ q tối thiểu 1 tia", G(hg.QTia, 2) + " ≥ " + G(hg.QMin1Tia, 2), hg.QTia >= hg.QMin1Tia - 1e-9, true, H + "Bảng H.5/H.6");
                if (!hg.Rieng)
                {
                    bool ok = !(kq.ApHong > TriSoTl.P_HONG_MAX + 1e-12) && kq.DsTuVuot.Count == 0;
                    so.ThemKiem("K10 Áp tại họng khi kết hợp", "≤ 0,4 MPa", "tủ bất lợi " + V(kq.ApHong, 4) + (kq.DsTuVuot.Count > 0 ? "; cần giảm áp: " + string.Join("; ", kq.DsTuVuot.ToArray()) : ""),
                        ok, true, T + "5.2.23");
                    if (kq.DnTu.Count > 0)
                    {
                        List<string> nho = new List<string>(); int dn = int.MaxValue;
                        foreach (int[] t in kq.DnTu) { dn = Math.Min(dn, t[1]); if (t[1] < TriSoTl.DN_HONG_MIN) nho.Add((m.Nut[t[0]].Handle != "" ? m.Nut[t[0]].Handle : "nút " + t[0]) + ": DN" + t[1]); }
                        so.ThemKiem("K14 DN ống sprinkler tại chỗ rẽ họng", "mọi tủ ≥ DN65", nho.Count == 0 ? "DN" + dn : string.Join("; ", nho.ToArray()), nho.Count == 0, true, H + "H.2.15");
                    }
                }
                double caoCan = Math.Max(hg.CaoTiaMin, double.IsNaN(dv.CaoPhong) ? 0 : dv.CaoPhong);
                bool k15 = hg.CaoTia >= caoCan - 1e-9 && !(hg.Dn == 50 && hg.QTia > TriSoTl.Q_HONG_DN50 + 1e-9);
                so.ThemKiem("K15 Tia đặc họng", "chiều cao tia ≥ max(H.2.7, cao phòng); DN50 chỉ tới 4 l/s", G(hg.CaoTia, 1) + " m ≥ " + G(caoCan, 1) + " m; DN" + hg.Dn + ", q = " + G(hg.QTia, 2),
                    k15, true, H + "H.2.7, CT2");
                so.ThemKiem("K16 Số tia ở một tủ", "≤ 2", hg.SoTia + (hg.SoTia > TriSoTl.SO_TIA_TU_MAX ? " — đã quy ước đặt n tia ở một tủ (thiên an toàn)" : ""), hg.SoTia <= TriSoTl.SO_TIA_TU_MAX, true, H + "H.2.11 CT2");
                List<string> v17 = new List<string>();
                foreach (string s in kq.DsTuVuot) { double p = SoSau(s); if (p > TriSoTl.P_HONG_H26 + 1e-12) v17.Add(s); }
                so.ThemKiem("K17 Áp giữa van và đầu nối họng (cận trên)", "≤ 0,45 MPa", v17.Count == 0 ? V(kq.ApTuMax, 4) : "giải pháp giảm áp lực dư: " + string.Join("; ", v17.ToArray()),
                    v17.Count == 0 && !(kq.ApTuMax > TriSoTl.P_HONG_H26 + 1e-12), true, H + "H.2.6 câu cuối (không kiểm áp thủy tĩnh)");
            }
            so.ThemKiem("K11 K đầu phun", "mọi đầu có K theo catalogue", kMd || kDoan > 0
                    ? (kMd ? "có đầu dùng K mặc định " + G(dv.KMacDinh, 4) : "") + (kMd && kDoan > 0 ? "; " : "")
                        + (kDoan > 0 ? kDoan + " đầu trong vùng tính lấy K đoán từ chữ trên bản vẽ (nhãn sát đầu, tên block, ghi chú chung)" : "") + ": kiểm catalogue rồi nhập K ở thẻ Đầu phun (K)"
                    : "đạt", !kMd && kDoan == 0, true, T + "B.2.2 \"lấy từ tài liệu kỹ thuật\"");
            double mn = double.MaxValue;
            foreach (KqNut kn in kq.Nut) if (kq.DauHoatDong.Contains(kn.Nut)) mn = Math.Min(mn, kn.QDau / kq.Q1);
            PhepKiem k12 = so.ThemKiem("K12 Đầu chủ đạo đúng", "min q_i/q1 = 1", G(mn, 9) + " (nút " + NhanCua(nhan, kq.DauChuDao) + ")", Math.Abs(mn - 1) <= 1e-9, true, T + "B.3.4");
            k12.Muc = MucDat.ThongTin;
            if (dv.NhacNgoai != "") so.ThemKiem("K18 Nước chữa cháy ngoài nhà", "thuộc diện Bảng C.1 ⇒ tính vào Q bơm, bể", dv.NhacNgoai, false, true, H + "2.3.1, 2.3.2, H.1.3.3, H.1.5.3");
            if (kq.LoiMang != "" || !double.IsNaN(kq.PBMang))
            {
                double apMang = kq.PBMang + kq.PH, ap = kq.PB + kq.PH;      // áp sau bơm: luôn dương, không phụ thuộc mực nước bể
                bool thieu = ap < (1 - TriSoTl.MANG_THIEU) * apMang || kq.Qct < (1 - TriSoTl.MANG_THIEU) * kq.QctMang, thua = ap > TriSoTl.MANG_DU * apMang;
                PhepKiem k19 = so.ThemKiem("K19 Đối chiếu ½ Q mỗi nửa vòng với giải mạng", "áp sau bơm (PB + P_H), Q_CT không thấp hơn quá " + G(100 * TriSoTl.MANG_THIEU, 0) + " %; áp sau bơm không cao hơn quá " + G(TriSoTl.MANG_DU, 1) + " lần",
                    kq.LoiMang != "" ? "không đối chiếu được: " + kq.LoiMang : "PB " + V(kq.PB, 4) + " / giải mạng " + V(kq.PBMang, 4) + " MPa" + (kq.TuMang != "" ? " ở tủ " + kq.TuMang : "") + ", áp sau bơm gấp " + G(ap / apMang, 3) + " lần; Q_CT " + V(kq.Qct, 3) + " / " + V(kq.QctMang, 3) + " l/s" +
                    (thieu ? " — THẤP hơn giải mạng, bơm có thể thiếu" : thua ? " — cao hơn nhiều (½ Q đi trọn nửa vòng dài, hoặc dồn qua ít ống của hệ lưới)" : "") + (thieu || thua ? " ⇒ chọn \"" + ThamSoTl.PP_VONG[1] + "\" (TL_PP_VONG)" : ""),
                    !thieu && !thua, true, "½ Q: quy ước người dùng chốt 18/12 [KBT:22]; ngưỡng: quy ước plugin");
                if (kq.LoiMang != "") k19.Muc = MucDat.ThongTin;
            }
            List<string> kc = VungTinh.KiemKhoangCach(m, kq.DauHoatDong, dv.LMax);
            so.ThemKiem("K13 Khoảng cách giữa các đầu", "≤ L_max = " + G(dv.LMax, 1) + " m và ≥ 1,5 m", kc.Count == 0 ? "đạt" : string.Join("; ", kc.ToArray()), kc.Count == 0, false, T + "Bảng 1, 5.2.22");
        }

        // vùng gồm mọi đầu phun nối nguồn của tầng đầu chủ đạo (cùng điều kiện "H.Count ≥ soUvTang" của GiaiMang.GiaiMotTu)
        static bool GomMoiDau(KetQuaMang kq, MangOng m)
        {
            if (m == null || kq.DauChuDao < 0 || m.NutNguon < 0) return false;
            bool[] noi = new bool[m.Nut.Count];
            Queue<int> q = new Queue<int>(); noi[m.NutNguon] = true; q.Enqueue(m.NutNguon);
            while (q.Count > 0) { int u = q.Dequeue(); foreach (int s in m.Nut[u].Ke) { int v = m.Doan[s].Khac(u); if (!noi[v]) { noi[v] = true; q.Enqueue(v); } } }
            int tang = m.Nut[kq.DauChuDao].Tang, so = 0;
            foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun && noi[n.Id] && n.Tang == tang) so++;
            return kq.N >= so;
        }

        static double SoSau(string s)
        {
            int i = s.LastIndexOf(": ");
            if (i < 0) return double.NaN;
            return SoVn.DocSoNhap(s.Substring(i + 2).Replace(" MPa", "").Trim());
        }

        static string TenLoai(LoaiNut l)
        {
            switch (l)
            {
                case LoaiNut.DauPhun: return "đầu phun";
                case LoaiNut.Nguon: return "nguồn";
                case LoaiNut.Hong: return "tủ họng";
                case LoaiNut.OngDung: return "ống đứng";
                default: return "nút";
            }
        }

        static void Bang(SoTinh so, KetQuaMang kq, MangOng m, DauVaoMang dv, Dictionary<int, string> nhan)
        {
            BangKq bn = new BangKq();
            bn.Ten = "NÚT";
            bn.Cot = new string[] { "Nút", "Loại", "z (m)", "P (MPa)", "q đầu (l/s)", "Q nhánh bên vào (l/s)", "Căn cứ" };
            foreach (KqNut n in kq.Nut)
            {
                MucDat mu = MucDat.ThongTin;
                if (n.Loai == LoaiNut.DauPhun && kq.DauHoatDong.Contains(n.Nut)) mu = MucDat.Dat;
                bn.Them(mu, n.Nhan, TenLoai(n.Loai), V(n.Z, 3), V(n.P, 5), n.QDau > 0 ? V(n.QDau, 4) : "", n.QBen > 0 ? V(n.QBen, 3) : "", n.CanCu);
            }
            so.Bang.Add(bn);

            BangKq bd = new BangKq();
            bd.Ten = "ĐOẠN";
            bd.Cot = new string[] { "Đoạn", "DN", "d (mm)", "L (m)", "K_T hoặc A", "Q (l/s)", "v (m/s)", "ΔP (MPa)", "Δz/100 (MPa)", "P xa → P gần (MPa)", "Ghi chú" };
            foreach (KqDoan d in kq.Doan)
            {
                bd.Them(QuaNhanh(d) ? MucDat.KhongDat : MucDat.Dat, d.Nhan, d.Dn.ToString(), V(d.D, 1), V(d.L, 2), !double.IsNaN(d.Kt) ? G(d.Kt, 4) : "A = " + G(d.A, 7), V(d.Q, 4), V(d.V, 2),
                    V(d.DeltaP, 5), V(d.DeltaZ, 4), V(d.PDau, 5) + " → " + V(d.PCuoi, 5), d.GhiChu);
            }
            so.Bang.Add(bd);

            BangKq bt = new BangKq();
            bt.Ten = "TỔNG";
            bt.Cot = new string[] { "Đại lượng", "Ký hiệu", "Giá trị", "Đơn vị", "Căn cứ" };
            bt.Them(kq.Qct >= kq.Qyc - 1e-9 ? MucDat.Dat : MucDat.KhongDat, "Lưu lượng yêu cầu", "Q_yc", V(kq.Qyc, 3), "l/s", T + "Bảng 1/2/3");
            bt.Them(kq.Qct >= kq.Qyc - 1e-9 ? MucDat.Dat : MucDat.KhongDat, "Lưu lượng tính toán", "Q_CT", V(kq.Qct, 3), "l/s", T + "B.3.1");
            bt.Them(MucDat.ThongTin, "Diện tích vùng tính", "Stt", V(kq.Stt, 2), "m²", "[KBT:11]");
            bt.Them(MucDat.ThongTin, "Số đầu hoạt động", "n", kq.N.ToString(), "đầu", "");
            bt.Them(kq.Omega <= dv.OmegaMax + TriSoTl.HOA ? MucDat.Dat : MucDat.CanhBao, "Diện tích một đầu", "Ω", V(kq.Omega, 3), "m²", "[KBT:13]");
            bt.Them(MucDat.ThongTin, "Lưu lượng đầu chủ đạo", "q1", V(kq.Q1, 4), "l/s", T + "B.2.2");
            bt.Them(kq.Itb >= kq.I - 1e-12 ? MucDat.Dat : MucDat.KhongDat, "Cường độ trung bình", "i_tb", V(kq.Itb, 4), "l/(s·m²)", T + "B.1.9");
            bt.Them(MucDat.ThongTin, "Áp tại điểm quyết định", "P_ĐP", V(kq.HongThang ? kq.PVT : kq.P1, 5), "MPa", kq.HongThang ? "họng" : "đầu chủ đạo");
            bt.Them(MucDat.ThongTin, "Tổn thất dọc đường ngang / đứng", "P_DĐ1 / P_DĐ2", V(kq.PDD1, 5) + " / " + V(kq.PDD2, 5), "MPa", T + "B.3.9");
            bt.Them(MucDat.ThongTin, "Tổn thất cục bộ", "P_CB", V(kq.PCB, 5), "MPa", dv.CucBoChiTiet ? T + "B.3.12" : T + "B.3.13");
            bt.Them(MucDat.ThongTin, "Chênh cao / áp đầu vào bơm", "Z / P_H", V(kq.Z, 5) + " / " + V(kq.PH, 5), "MPa", T + "B.3.9");
            if (!double.IsNaN(kq.PBVt)) bt.Them(MucDat.ThongTin, "Áp bơm từng mạch: sprinkler (các dòng trên) / họng riêng", "PB_sp / PB_VT", V(kq.PBSp, 4) + " / " + V(kq.PBVt, 4), "MPa", "PB = số lớn hơn; mục 6 thuyết minh");
            bt.Them(kq.ApBoDieuKhien <= TriSoTl.P_BDK_MAX + 1e-12 ? MucDat.Dat : MucDat.KhongDat, "Áp bơm", "PB", V(kq.PB, 4), "MPa", T + "B.3.9");
            bt.Them(MucDat.ThongTin, "Áp bơm (cột nước)", "PB (m)", V(kq.PB_m, 2), "m", "100·PB");
            bt.Them(MucDat.ThongTin, "Lưu lượng bơm", "Qbom", V(kq.Qbom, 3) + " (" + kq.NhanhQbom + ")", "l/s", T + "B.3.8");
            if (dv.NhacNgoai != "") bt.Them(MucDat.CanhBao, "— trong đó nước ngoài nhà (xem K18)", "Q_ngoài", V(dv.QNgoai, 3), "l/s", CC_NGOAI);
            bt.Them(MucDat.ThongTin, "Thể tích bể", "W", V(kq.WBe, 2), "m³", T + "B.3.15" + (dv.QNgoai > 0 ? "; " + H + "H.1.3.3, H.1.5.3" : ""));
            bt.Them(kq.Doan.Exists(QuaNhanh) ? MucDat.KhongDat : MucDat.Dat, "Vận tốc lớn nhất", "v_max", V(kq.VMax, 2), "m/s", T + "B.1.9 (ống hút xét riêng: K5)");
            bt.Them(kq.ApBoDieuKhien <= TriSoTl.P_BDK_MAX + 1e-12 ? MucDat.Dat : MucDat.KhongDat, "Áp bộ điều khiển", "P_BĐK", V(kq.ApBoDieuKhien, 4) + (dv.ViTriBdk == "nguon" ? " (tại nguồn)" : " (tại trạm bơm)"), "MPa", T + "B.3.14");
            if (dv.Hong != null) bt.Them(MucDat.ThongTin, "Áp tại họng bất lợi", "P_họng", V(kq.ApHong, 4), "MPa", T + "5.2.23");
            bt.Them(MucDat.ThongTin, "Áp lớn nhất tủ / đầu (cận trên)", "P_max", V(kq.ApTuMax, 4) + " / " + V(kq.ApDauMax, 4), "MPa", "mục 4.8");
            so.Bang.Add(bt);
        }
    }
}
