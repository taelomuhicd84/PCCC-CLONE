using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.ThuyLuc
{
    // Mục 4.9: KetQuaMang → SoTinh (bước tính: công thức → ký hiệu + đơn vị → số thay → kết quả → căn cứ; bảng NÚT / ĐOẠN / TỔNG; kiểm K1–K17).
    public static class TrinhBayTl
    {
        /// Bảng vẽ lên bản vẽ theo khuôn hồ sơ nộp thẩm định, đúng thứ tự (tên trong SoTinh.Bang).
        public static readonly string[] BANG_HO_SO = { "TÍNH TOÁN THÔNG SỐ HỆ THỐNG CHỮA CHÁY", "BẢNG TÍNH THỦY LỰC HỆ THỐNG CHỮA CHÁY", "KẾT QUẢ TÍNH TOÁN VÀ CHỌN BƠM", "THỂ TÍCH BỂ NƯỚC CHỮA CHÁY" };

        /// Bơm + bể ghi hồ sơ: số người dùng chọn, không thì quy ước plugin theo hồ sơ mẫu của người dùng — Q làm tròn lên 1 l/s, H lên bội 5 m, bơm bù áp 2 l/s và cao hơn bơm chính 10 m, bể lên 1 m³ và đủ cho bơm đã chọn hút trong thời gian chữa cháy.
        public static BomChon ChonBom(KetQuaMang kq, DauVaoMang dv)
        {
            BomChon b = new BomChon();
            b.Q = double.IsNaN(dv.QBomChon) ? Math.Ceiling(kq.Qbom - 1e-6) : dv.QBomChon;
            b.H = double.IsNaN(dv.HBomChon) ? 5 * Math.Ceiling(kq.PB_m / 5 - 1e-6) : dv.HBomChon;
            b.QBu = double.IsNaN(dv.QBu) ? 2 : dv.QBu;
            b.HBu = double.IsNaN(dv.HBu) ? b.H + 10 : dv.HBu;
            b.VBe = double.IsNaN(dv.VBeChon) ? Math.Ceiling(kq.WBe + HutThem(kq, dv, b.Q) - 1e-6) : dv.VBeChon;
            return b;
        }

        // m³ bơm chọn Q (l/s) hút nhiều hơn số tính trong thời gian chữa cháy: bể chỉ bằng thể tích tính thì cạn sớm
        static double HutThem(KetQuaMang kq, DauVaoMang dv, double q) { return 3.6 * Math.Max(0, q - kq.Qbom) * (kq.ChiHong ? TriSoTl.T_HONG_H : dv.TPhut / 60); }
        static bool LaMacDinh(SoTinh so, string ma) { return so.DsThamSo.Exists(delegate(ThamSo t) { return t.Ma == ma && t.Nguon == NguonSo.MacDinh; }); }

        /// Đổi KqNut.Nhan, KqDoan.Nhan (và nhãn trên mạng) sang tên theo khuôn hồ sơ: đầu phun trên đường chủ đạo 1, 2, 3…; chỗ lưu lượng hoặc ống đổi A, B, C…; về bơm D, E, F…; nút khác đánh số tiếp.
        /// Xếp lại bảng NÚT, ĐOẠN: đường chủ đạo trước. DienSo tự gọi; gọi trước đó hay gọi lại không đổi gì thêm.
        public static void DatTenNut(MangOng m, KetQuaMang kq)
        {
            if (m == null || kq == null || kq.Loi.Count > 0 || kq.Nut.Count == 0) return;
            Dictionary<string, KqNut> nut = TheoNhan(kq);
            string dau = NhanDau(kq);
            if (!nut.ContainsKey(dau)) return;
            List<KqDoan> cd = ChuoiVeNguon(m, kq, dau, null);
            List<string> thuTu = new List<string> { dau };
            Dictionary<string, string> ten = new Dictionary<string, string>();
            int chu = 0, so = 0;
            for (int i = 0; i < cd.Count; i++)
            {
                string g = NutGan(cd[i]); thuTu.Add(g);
                if (nut[g].Loai != LoaiNut.DauPhun && !ten.ContainsKey(g) && !(i + 1 < cd.Count && CungOng(cd[i], cd[i + 1]))) ten[g] = ChuCai(chu++);
            }
            foreach (string s in thuTu) if (s == dau || nut[s].Loai == LoaiNut.DauPhun) ten[s] = (++so).ToString();
            foreach (KqNut n in kq.Nut) if (!ten.ContainsKey(n.Nhan)) ten[n.Nhan] = (++so).ToString();

            kq.Nut = kq.Nut.OrderBy(delegate(KqNut n) { int i = thuTu.IndexOf(n.Nhan); return i < 0 ? int.MaxValue : i; }).ToList();
            kq.Doan = kq.Doan.OrderBy(delegate(KqDoan d) { int i = cd.IndexOf(d); return i >= 0 ? i : d.VeBom ? int.MaxValue : int.MaxValue - 1; }).ToList();
            foreach (KqNut n in kq.Nut) { n.Nhan = ten[n.Nhan]; if (n.Nut >= 0) m.Nut[n.Nut].Nhan = n.Nhan; }
            string cuoi = ten[thuTu[thuTu.Count - 1]];
            HashSet<int> daDat = new HashSet<int>();
            foreach (KqDoan d in kq.Doan)
            {
                if (d.VeBom) { string s = ChuCai(chu++); d.Nhan = cuoi + "-" + s; cuoi = s; continue; }
                if (string.IsNullOrEmpty(d.Nhan)) continue;
                d.Nhan = ten[NutXa(d)] + "-" + ten[NutGan(d)] + (d.Nhan.EndsWith("/2") ? "/2" : "");
                if (d.Doan >= 0 && daDat.Add(d.Doan)) m.Doan[d.Doan].Nhan = d.Nhan;
            }
            // GiaiMang viết "nút <số>" theo tên cũ trong câu so phương án
            for (int i = 0; i < kq.PhuongAnDauChuDao.Count; i++)
                kq.PhuongAnDauChuDao[i] = Regex.Replace(kq.PhuongAnDauChuDao[i], @"(?<=nút )\d+", delegate(Match x) { string t; return ten.TryGetValue(x.Value, out t) ? t : x.Value; });
        }

        /// Các đoạn từ nút mang nhãn cur về nguồn. Khối vòng: đi trọn nửa cho P_x lớn hơn. dung khác null: dừng khi tới nút trong đó. Cạnh ảo của ống góp không tính.
        public static List<KqDoan> ChuoiVeNguon(MangOng m, KetQuaMang kq, string cur, ICollection<string> dung)
        {
            List<KqDoan> ra = new List<KqDoan>(); int khoi = 0, nua = 0;
            while (ra.Count <= kq.Doan.Count && (dung == null || ra.Count == 0 || !dung.Contains(cur)))
            {
                KqDoan tiep = null, thang = null, nuaMoi = null;
                foreach (KqDoan d in kq.Doan)
                {
                    if (d.VeBom || LaAo(m, d) || string.IsNullOrEmpty(d.Nhan) || NutXa(d) != cur) continue;
                    if (d.DuongVong == 0) { if (thang == null || d.Q > thang.Q) thang = d; continue; }
                    if (d.KhoiVong == khoi && d.DuongVong == nua) tiep = d;
                    double[] p = d.KhoiVong > 0 && d.KhoiVong <= kq.PxKhoi.Count ? kq.PxKhoi[d.KhoiVong - 1] : null;
                    if (d.DuongVong == (p != null && p[1] > p[0] ? 2 : 1)) nuaMoi = d;
                }
                tiep = tiep ?? thang ?? nuaMoi;
                if (tiep == null) break;
                khoi = tiep.KhoiVong; nua = tiep.DuongVong; ra.Add(tiep); cur = NutGan(tiep);
            }
            return ra;
        }

        /// Tên các nút từ đầu chủ đạo về nguồn, đúng đường của bảng hồ sơ.
        internal static List<string> TenDuongChuDao(MangOng m, KetQuaMang kq)
        {
            List<string> ra = new List<string> { NhanDau(kq) };
            foreach (KqDoan d in ChuoiVeNguon(m, kq, ra[0], null)) ra.Add(NutGan(d));
            return ra.Where(delegate(string s) { return s != ""; }).Distinct().ToList();     // nửa vòng quay lại trên cung đã đi: mỗi nút một lần
        }

        static Dictionary<string, KqNut> TheoNhan(KetQuaMang kq) { Dictionary<string, KqNut> d = new Dictionary<string, KqNut>(); foreach (KqNut n in kq.Nut) d[n.Nhan] = n; return d; }
        // nơi bắt đầu đường tính: đầu phun chủ đạo; mạng chỉ có họng: tủ bất lợi
        static string NhanDau(KetQuaMang kq) { int v = kq.ChiHong ? kq.TuHong : kq.DauChuDao; foreach (KqNut n in kq.Nut) if (n.Nut == v) return n.Nhan; return ""; }
        static bool LaAo(MangOng m, KqDoan d) { return d.Doan >= 0 && m.Doan[d.Doan].Khoa == MangOng.KHOA_NGUON_AO; }
        static string NutXa(KqDoan d) { return d.Nhan.Substring(0, d.Nhan.IndexOf('-')); }
        static string NutGan(KqDoan d) { string s = d.Nhan.Substring(d.Nhan.IndexOf('-') + 1); return s.EndsWith("/2") ? s.Substring(0, s.Length - 2) : s; }
        static bool CungOng(KqDoan a, KqDoan b) { return a.Dn == b.Dn && a.D == b.D && a.Kt.Equals(b.Kt) && a.KhoiVong == b.KhoiVong && a.DuongVong == b.DuongVong && Math.Abs(a.Q - b.Q) < 1e-9; }
        static string ChuCai(int i) { return (i < 26 ? "" : ChuCai(i / 26 - 1)) + (char)('A' + i % 26); }
        static string LaMa(int n)
        {
            string[] chu = { "X", "IX", "V", "IV", "I" }; int[] so = { 10, 9, 5, 4, 1 }; string s = "";
            for (int i = 0; i < so.Length; i++) while (n >= so[i]) { s += chu[i]; n -= so[i]; }
            return s;
        }

        // mạng chỉ có họng: các phép kiểm, dòng bảng TỔNG còn nghĩa
        static readonly string[] KIEM_HONG = { "K5", "K9", "K15", "K16", "K17", "K18", "K21", "K22", "K25" };
        static readonly string[] TONG_HONG = { "P_ĐP", "P_DĐ1 / P_DĐ2", "P_CB", "Z / P_H", "PB", "PB (m)", "Qbom", "Q_ngoài", "W", "v_max", "P_họng" };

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
            so.TieuDe = kq.ChiHong ? "Thuyết minh tính toán thủy lực hệ thống họng nước chữa cháy vách tường" : "Thuyết minh tính toán thủy lực hệ thống chữa cháy sprinkler" + (dv != null && dv.Hong != null ? " + họng nước vách tường" : "");
            so.HangMuc = "10 Thủy lực"; so.CheDo = "Theo bản vẽ";
            if (ds != null) so.DsThamSo = ds;
            kq.So = so;
            if (kq.Loi.Count > 0 || m == null || dv == null)
            {
                foreach (string l in kq.Loi) so.ThemKiem("Lỗi chặn — chưa tính được", "sửa số liệu rồi tính lại", l, false, false, "");
                if (m == null || dv == null) so.ThemKiem("Lỗi chặn — chưa tính được", "có mạng và số liệu vào", "thiếu", false, false, "");
                return;
            }
            DatTenNut(m, kq);
            Dictionary<int, string> nhan = new Dictionary<int, string>();
            foreach (KqNut kn in kq.Nut) nhan[kn.Nut] = kn.Nhan;

            if (!kq.ChiHong) BuocThongSo(so, kq, m, dv);
            BuocDuongChuDao(so, kq, m, nhan);
            if (!kq.ChiHong || kq.NutKhoi.Count > 0) BuocVong(so, kq, nhan);
            BuocHong(so, kq, dv, nhan);
            BuocBom(so, kq, m, dv);
            Dictionary<KqDoan, string> tenBang = BangHoSo(so, kq, m, dv);
            Kiem(so, kq, m, dv, nhan, tenBang);
            if (kq.ChiHong) so.Kiem.RemoveAll(delegate(PhepKiem x) { return Array.IndexOf(KIEM_HONG, x.Ten.Split(' ')[0]) < 0; });
            Bang(so, kq, m, dv, nhan);
            foreach (string s in kq.CanhBao) if (s != dv.NhacNgoai) so.GhiChu.Add(s);      // câu này đã ở K18
            foreach (string s in kq.KhoiBo) so.GhiChu.Add("Bỏ " + s + " (Q = 0).");
            foreach (string s in kq.PhuongAnDauChuDao) so.GhiChu.Add(s);
            so.GhiChu.Add("Cột áp bơm tính bằng mét: 1 MPa = 100 m cột nước, cùng quy ước Z = H/100 của " + T + "B.3.9.");
            so.GhiChu.Add("Sơ đồ không gian vẽ không theo tỷ lệ (" + T + "B.1.7).");
            DoiKyHieu(so);
        }

        // một đại lượng một ký hiệu: B trong hồ sơ là tên nút, nên số của bơm mang chữ "bơm" (câu của GiaiMang còn viết PB, Qbom)
        static readonly string[][] KY_HIEU = { new string[] { @"\bPB_sp\b", "P_bơm,sp" }, new string[] { @"\bPB_VT\b", "P_bơm,họng" }, new string[] { @"\bPB\b", "P_bơm" }, new string[] { @"\bQbom\b", "Q_bơm" },
            new string[] { @"\bP_H\b", "P_vào" }, new string[] { @"\bz_B\b", "z_bơm" }, new string[] { @"\bPVT\b", "P_VT" }, new string[] { "vùng tính", "khu vực tính toán" } };
        static string KyHieu(string s) { if (s != null) foreach (string[] x in KY_HIEU) s = Regex.Replace(s, x[0], x[1]); return s; }
        static void DoiKyHieu(SoTinh so)
        {
            foreach (BuocTinh b in so.Buoc) { b.Ten = KyHieu(b.Ten); b.CongThuc = KyHieu(b.CongThuc); b.KyHieu = KyHieu(b.KyHieu); b.ThaySo = KyHieu(b.ThaySo); b.KetQua = KyHieu(b.KetQua); b.CanCu = KyHieu(b.CanCu); }
            foreach (PhepKiem p in so.Kiem) { p.Ten = KyHieu(p.Ten); p.DieuKien = KyHieu(p.DieuKien); p.GiaTri = KyHieu(p.GiaTri); p.CanCu = KyHieu(p.CanCu); }
            foreach (BangKq b in so.Bang) if (b.Ten == "TỔNG") foreach (string[] h in b.Hang) for (int i = 0; i < h.Length; i++) h[i] = KyHieu(h[i]);
            for (int i = 0; i < so.GhiChu.Count; i++) so.GhiChu[i] = KyHieu(so.GhiChu[i]);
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
            string moTa = MoTaNhom(dv.Nhom);
            if (moTa != "") so.ThemBuoc(n1, "Mô tả nhóm nguy cơ phát sinh cháy", "nguyên văn", "", "nhóm " + dv.Nhom, moTa, "", T + "Phụ lục A");
            if ((dv.CachVung == "DaGiac" || dv.CachVung == "Chon") && dv.DaGiac != null)
            {
                // Stt = VungTinh.DienTich(đa giác) (mục 4.5) — in đúng công thức đã dùng, thay toạ độ đỉnh (m, hệ chung)
                List<string> dinh = new List<string>();
                foreach (double[] p in dv.DaGiac) dinh.Add("(" + G(p[0], 3) + "; " + G(p[1], 3) + ")");
                so.ThemBuoc(n1, "Diện tích vùng tính (đa giác vẽ trên bản vẽ)", "Stt = ½·|Σ(x_i·y_{i+1} − x_{i+1}·y_i)|", "x_i, y_i m (đỉnh đa giác); Stt m²",
                    dv.DaGiac.Count + " đỉnh: " + string.Join(", ", dinh.ToArray()), V(kq.Stt, 2), "m²", "quy ước tính [KBT:11]");
            }
            else
                so.ThemBuoc(n1, "Diện tích vùng tính (hợp ô a_n × a_d)", "Stt = diện tích hợp các ô a_n × a_d tâm tại mỗi đầu hoạt động", "a_n, a_d m; Stt m²",
                    "a_n = " + G(kq.BuocN, 3) + "; a_d = " + G(kq.BuocD, 3) + "; n = " + kq.N, V(kq.Stt, 2), "m²", "quy ước tính [KBT:11, 13]");
            so.ThemBuoc(n1, "Diện tích một đầu", "Ω = Stt/n", "Ω m²", G(kq.Stt, 2) + "/" + kq.N, V(kq.Omega, 3), "m²", "quy ước tính [KBT:13, 16]");
            so.ThemBuoc(n1, "Lưu lượng đầu chủ đạo", double.IsNaN(dv.Q1) ? "q1 = Ω·i" : "q1 nhập", "q1 l/s",
                double.IsNaN(dv.Q1) ? G(kq.Omega, 3) + "·" + G(kq.I, 4) : "nhập", V(kq.Q1, 4), "l/s", double.IsNaN(dv.Q1) ? "cường độ phun nhân diện tích một đầu [KBT:14]" : "người thiết kế nhập");
            so.ThemBuoc(n1, "Áp đầu chủ đạo", "P1 = (q1/(10·K))²", "q1 l/s; K l/(s·MPa^0,5)", "(" + G(kq.Q1, 4) + "/(10·" + G(kq.K1 / Bang7336.DoiK(1, "tcvn"), 5) + "))²", V(kq.P1, 5), "MPa",
                T + "B.2.2; K đầu chủ đạo: " + KGhiChu.TenNguon(m.Nut[kq.DauChuDao].NguonK));
            so.ThemBuoc(n1, "Lưu lượng yêu cầu", kq.HeSoCt5 < 1 ? "Q_yc = Q_H·Stt/S (Bảng 1 CHÚ THÍCH 5: vùng tính gồm mọi đầu)" : "Q_yc = Q_H", "Q_yc l/s",
                kq.HeSoCt5 < 1 ? G(kq.Qmin, 2) + "·" + G(kq.Stt, 2) + "/" + G(kq.Smin, 1) : G(kq.Qmin, 2), V(kq.Qyc, 3), "l/s", T + (kq.HeSoCt5 < 1 ? "Bảng 1 CHÚ THÍCH 5, " : "") + "Bảng 1, 2, 3");
        }

        // các đoạn trên đường chủ đạo h* → … (theo nhãn: bắt đầu "1-"), dừng ở đoạn nửa vòng / về bơm
        static void BuocDuongChuDao(SoTinh so, KetQuaMang kq, MangOng m, Dictionary<int, string> nhan)
        {
            string n2 = kq.ChiHong ? "2. Đường ống bất lợi nhất (tủ họng → nguồn)" : "2. Đường chủ đạo (đầu chủ đạo → điểm hợp dòng → nguồn)";
            Dictionary<string, KqDoan> theoXa = new Dictionary<string, KqDoan>();
            foreach (KqDoan d in kq.Doan)
            {
                if (d.VeBom || d.NuaVong || LaAo(m, d) || string.IsNullOrEmpty(d.Nhan) || d.Nhan.EndsWith("/2")) continue;
                string xa = d.Nhan.Substring(0, d.Nhan.IndexOf('-'));
                if (!theoXa.ContainsKey(xa)) theoXa[xa] = d;
            }
            if (kq.DoiAp > 0)
                so.ThemBuoc(n2, "Dời áp do áp họng lớn hơn tại nút rẽ (mục 4)", "P nút = P nút (sprinkler) + ΔP_họng; lưu lượng đầu giữ nguyên", "P MPa",
                    "ΔP_họng = phần áp họng còn thiếu sau khi giải vùng với Q_sprinkler" + (kq.TuHong >= 0 ? " + QVT" : " (tủ ảo: QVT lấy tại nguồn)") + "; áp các đoạn dưới đây đã cộng ΔP_họng", V(kq.DoiAp, 5), "MPa",
                    T + CC_SO);
            string cur = NhanDau(kq);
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
            if (kq.ChiHong) return;
            if (kq.CachGiai == "giai_mang")
                so.ThemBuoc(n2, "Phương pháp", "cân bằng lưu lượng tại mọi nút, áp nút duy nhất; ΔP = Q²·L/(100·K_T); q = 10·K·√(P − P0); Z = H/100", "",
                    "giải mạng GGA (Todini–Pilati), mất cân bằng nút ≤ 1e-6 lần Q nguồn", "Q_CT = " + V(kq.Qct, 3) + " l/s", "", CC_GIAI_MANG);
            else if (!double.IsNaN(kq.SaiSoKiemCheo))
                so.ThemBuoc(n2, "Nhánh bên: đặc tính B (kiểm chéo)", "B = (Σ√B_i)²; Q = √(B·(P − P0)); qua đoạn B' = B/(1 + a·B)", "B l²/(s²·MPa)",
                    "Q_CT(đặc tính) so với Q_CT(giải nút): sai số " + kq.SaiSoKiemCheo.ToString("E2", CultureInfo.InvariantCulture), "Q_CT = " + V(kq.Qct, 3) + " l/s", "", T + "B.2.10.6, B.2.10.9, B.2.10.12, B.2.11.3");
            else if (!double.IsNaN(kq.DoiAp))
                so.ThemBuoc(n2, "Nhánh bên: cân bằng nút", "mỗi nút: Σ Q vào = Σ Q ra + q đầu + QVT (tại nút rẽ họng); q = 10·K·√(P − P0); ΔP = Q²·L/(100·K_T)", "Q l/s",
                    "giải cân bằng nút (đặc tính đóng B không gộp được khi ống trong vùng mang thêm QVT)", "Q_CT = " + V(kq.Qct, 3) + " l/s", "", T + "B.2.2, B.2.5, B.2.8, B.3.8; [KBT:25]");
            else
                so.ThemBuoc(n2, "Nhánh bên khác cao độ", "q = 10·K·√(P − P0), P0 = (z_đầu − z_ống)/100 (dẫn xuất từ B.2.2 + B.2.8)", "", "giải cân bằng nút (đặc tính đóng không gộp được khi P0 khác nhau)",
                    "Q_CT = " + V(kq.Qct, 3) + " l/s", "", T + "B.2.2, B.2.8, B.2.9");
            List<string> qi = new List<string>();
            foreach (KqNut kn in kq.Nut) if (kq.DauHoatDong.Contains(kn.Nut)) qi.Add(V(kn.QDau, 4));
            so.ThemBuoc(n2, "Tổng lưu lượng vùng tính", "Q_CT = Σ q_i", "q_i l/s", "n = " + kq.N + " đầu: " + string.Join(" + ", qi.ToArray()), V(kq.Qct, 4), "l/s", T + "B.3.1, B.3.4");
        }

        // so áp họng – sprinkler: chỉ phần "lấy áp lớn hơn" là điều khoản; B.2.11.3 còn tăng lưu lượng nhánh áp nhỏ hơn, plugin giữ nguyên
        const string CC_SO = "B.2.11.3 (lấy áp lớn hơn); [KBT:25, 41]; giữ nguyên lưu lượng đầu: quy ước tính";

        const string CC_GIAI_MANG = "phương pháp số người thiết kế chọn, thay cho 50 % lưu lượng mỗi nửa vòng của B.2.12; cùng công thức " + T + "B.2.2, B.2.5, B.3.9";
        internal const string CC_NGOAI = H + "2.3.1, Bảng C.1; cộng đồng thời: suy ra từ B.3.8 và H.1.5.3 (nói về thể tích bể), không có câu riêng cho lưu lượng bơm";

        // dòng nửa vòng sau nút rẽ họng (GiaiMang.Di.HaiNua): mang ½ Q + QVT
        static bool NuaThemQvt(KqDoan d) { return d.DuongVong > 0 && d.GhiChu.Contains("+ QVT"); }

        static void BuocVong(SoTinh so, KetQuaMang kq, Dictionary<int, string> nhan)
        {
            string n3 = "3. Mạng vòng";
            if (kq.CachGiai == "b212")
            {
                const string CC = "TCVN 7336:2021 B.2.12 [C29] — mỗi nửa vòng ½ Q; quy ước nút n [KBT:22]; nửa bất lợi [KBT:57]";
                const string QU = "; khối nhiều vòng / hàng nối hai nhánh / lưới: hai nửa = hai đường rời nút ít sức cản nhất, cung = cây cụt nối các điểm lấy nước: quy ước tính";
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
            so.ThemBuoc(n4, "Áp tại tủ", "P_VT = P_H7 + K_p·q_t²·L/100", "P_H7: áp tại họng theo Bảng H.7; L m (" + (h.ChiPhanVuot ? "phần vòi dài hơn Bảng H.7, H.2.7 CHÚ THÍCH 1" : "cả cuộn vòi, dự phòng: quy ước tính") + ")",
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
            if (!kq.ChiHong) so.ThemBuoc(n4, "So áp tại nút rẽ", h.Rieng ? "hai mạch không chung ống: so cột áp ở bơm" : "P(j) = max(P_sprinkler; P_họng) — không cộng, không tăng lưu lượng đầu", "P MPa", thay, ketQua, "", T + CC_SO);
            so.ThemBuoc(n4, "Quy ước số tia", "đặt cả n_t tia ở một tủ bất lợi (thiên an toàn)", "", "n_t = " + h.SoTia, "—", "",
                "đơn giản hoá so với " + H + "H.2.11 CHÚ THÍCH 2 (≤ 2 tia mỗi tủ, 2 tia từ 2 tủ)");
        }

        static double ZNguon(MangOng m) { return m.NutNguon >= 0 ? m.Nut[m.NutNguon].Z : m.NutNguonHong.Count > 0 ? m.Nut[m.NutNguonHong[0]].Z : double.NaN; }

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
            bool hong = kq.HongThang || kq.ChiHong;
            string duong = hong ? "đường họng" : "đường đầu phun";
            so.ThemBuoc(n5, "Áp cuối đường ống", "P_J = P_nguồn + Σ ΔP_Bi (đoạn về bơm, số trục cấp " + dv.SoTruc + ")", "P MPa",
                V(pNg, 5) + (dpB.Count > 0 ? " + " + string.Join(" + ", dpB.ToArray()) : "") +
                (kq.PNguon - pNg > 1e-9 ? " (P_nguồn của " + duong + ", đường quyết định cột áp ở mục 6; áp nút nguồn " + V(kq.PNguon, 5) + " là của đường kia)" : ""), V(kq.PJ, 5), "MPa", T + "B.2.5; [KBT:24]");
            string n6 = "6. Bơm";
            if (!double.IsNaN(kq.PBHong))
                so.ThemBuoc(n6, "So cột áp hai đường", "PB = max(đường đầu phun; đường họng), mỗi đường = P_ĐP + P_DĐ + P_CB + Z − P_H, P_CB lấy theo tổn thất dọc đường của chính nó", "P_ĐP: P1 | P_VT; MPa",
                    kq.ThayPBHai, "PB = " + V(kq.PB, 4) + " MPa — " + duong + " quyết định (số của đường này ở các bước dưới)", "", "[KBT:41]; " + T + "B.3.9, B.3.13");
            double zDp = dv.ZBom + kq.Z * TriSoTl.M_MPA;   // = cao độ điểm quyết định GiaiMang dùng cho Z (đầu chủ đạo: tấm phun; họng: van tủ c*)
            double zNg = ZNguon(m);
            double pDp = hong ? kq.PVT : kq.P1;
            // đồng nhất thức GiaiMang (PB = P_J + P_CB + (z_nguồn − z_B)/100 − P_H, kiểm ≤ 1e-9) ⇒ P_DĐ1 + P_DĐ2 = P_J − P_ĐP − (z_ĐP − z_nguồn)/100
            so.ThemBuoc(n6, "Tổn thất dọc đường", "P_DĐ1 + P_DĐ2 = P_J − P_ĐP − (z_ĐP − z_nguồn)/100 (chuỗi kiểm soát; P_DĐ1 ngang gồm Σ ΔP_Bi về bơm, P_DĐ2 đứng)", "P MPa; z m",
                V(kq.PJ, 5) + " − " + V(pDp, 5) + " − (" + G(zDp, 3) + " − " + G(zNg, 3) + ")/100 = " + V(kq.PDD1 + kq.PDD2, 5) +
                (dpB.Count > 0 ? "; Σ ΔP_Bi = " + string.Join(" + ", dpB.ToArray()) : ""),
                "P_DĐ1 = " + V(kq.PDD1, 5) + "; P_DĐ2 = " + V(kq.PDD2, 5), "MPa", T + "B.3.9, B.3.10");
            so.ThemBuoc(n6, "Tổn thất cục bộ", dv.CucBoChiTiet ? "P_CB = ΣP_CB1 + P_CB2" : "P_CB = 20 %·(P_DĐ1 + P_DĐ2)", "P_CB, P_DĐ MPa",
                dv.CucBoChiTiet ? G(dv.PCB1, 4) + " + " + G(dv.PCB2, 4) : "0,2·(" + G(kq.PDD1, 5) + " + " + G(kq.PDD2, 5) + ")", V(kq.PCB, 5), "MPa",
                dv.CucBoChiTiet ? T + "B.3.12" : T + "B.3.13");
            so.ThemBuoc(n6, "Chênh cao", "Z = (z_ĐP − z_B)/100; P_H = (z_n − z_B)/100", "z m",
                "z_ĐP = " + G(zDp, 3) + " (" + (hong ? "van tủ họng quyết định" : "tấm phun đầu chủ đạo") + "); z_B = " + G(dv.ZBom, 3) + "; z_n = " + G(dv.ZNuoc, 3) +
                ": Z = (" + G(zDp, 3) + " − " + G(dv.ZBom, 3) + ")/100; P_H = (" + G(dv.ZNuoc, 3) + " − " + G(dv.ZBom, 3) + ")/100",
                "Z = " + V(kq.Z, 5) + "; P_H = " + V(kq.PH, 5), "MPa", T + "B.3.9");
            bool coVt = !double.IsNaN(kq.PBVt) && !kq.ChiHong;
            double pbSp = pDp + kq.PDD1 + kq.PDD2 + kq.PCB + kq.Z - kq.PH;   // = kq.PB trước khi so PB_VT (GiaiMang.HoanTat)
            so.ThemBuoc(n6, "Áp bơm", (coVt ? "PB_sp" : "PB") + " = P_ĐP + P_DĐ1 + P_DĐ2 + P_CB + Z − P_H", "MPa",
                G(pDp, 5) + " + " + G(kq.PDD1, 5) + " + " + G(kq.PDD2, 5) + " + " + G(kq.PCB, 5) + " + " + G(kq.Z, 5) + " − " + G(kq.PH, 5),
                coVt ? V(pbSp, 4) : V(kq.PB, 4) + " (" + V(kq.PB_m, 2) + " m)", "MPa", T + "B.3.9");
            if (coVt)
                so.ThemBuoc(n6, "Áp cần tại nguồn họng — mạch riêng, tủ bất lợi" + (kq.TuHong >= 0 ? " ở " + TenTang(m, m.Nut[kq.TuHong].Tang) : ""),
                    "R_c* = P_VT + Σ a·Q² (tủ → nguồn họng) + (z_tủ − z_nguồn họng)/100", "MPa; z m", kq.ThayRc, V(kq.Rc, 5), "MPa",
                    T + "B.2.5, " + (kq.ThayRc.Contains("½ QVT") ? "B.2.12 [KBT:22], " : "") + "B.3.9" + (kq.ThayRc.Contains("(giải mạng)") ? "; " + CC_GIAI_MANG : ""));
            if (coVt)
                so.ThemBuoc(n6, "Áp bơm — mạch họng riêng", "PB_VT = R_c* + ΣΔP_Bi + P_CB + (z_nguồn họng − z_B)/100 − P_H; PB = max(PB_sp; PB_VT)", "MPa; z m; ΔP_Bi theo QVT (2 trục: ½ QVT), ống 'cả Q' / 'hút' theo Q cả hai mạch + Q_ngoài",
                    "PB_VT = " + kq.ThayPBVt + " = " + V(kq.PBVt, 4) + "; PB = max(" + V(pbSp, 4) + "; " + V(kq.PBVt, 4) + ")",
                    V(kq.PB, 4) + " (" + V(kq.PB_m, 2) + " m)", "MPa", T + "B.3.8, B.3.9");
            double qhMin = dv.Hong != null ? dv.Hong.SoTia * dv.Hong.QMin1Tia : 0, qThem = dv.Hong != null ? dv.Hong.QThem : 0;
            string nh;
            if (kq.ChiHong)
                so.ThemBuoc(n6, "Lưu lượng bơm", "Qbom = max(QVT; QHmin) + Q_thêm + Q_ngoài", "l/s", "max(" + V(kq.QVT, 3) + "; " + V(qhMin, 3) + ") + " + V(qThem, 3) + " + " + V(dv.QNgoai, 3), V(kq.Qbom, 3), "l/s", H + "H.2.3, Bảng H.5, H.6");
            double qTinh = HongBom.QBomTrong(dv, kq.Qct, kq.Qyc, dv.Hong != null ? kq.QVT : 0, out nh) + dv.QNgoai;
            if (!kq.ChiHong) so.ThemBuoc(n6, "Lưu lượng bơm", "Qbom = max(Q_CT + QVT; Q_yc + QHmin) + Q_thêm + Q_ngoài", "l/s",
                "max(" + V(kq.Qct, 3) + " + " + V(kq.QVT, 3) + "; " + V(kq.Qyc, 3) + " + " + V(qhMin, 3) + ") + " + V(qThem, 3) + " + " + V(dv.QNgoai, 3) +
                " = " + V(qTinh, 3) + " (nhánh thắng: " + nh + ")" +
                (Math.Abs(qTinh - kq.Qbom) > 1e-9 ? "; bơm lấy Qbom của khu vực khác, lớn hơn: " + (kq.VungQ != null ? MoTaVung(kq.VungQ, m, dv) : "nhánh " + kq.NhanhQbom + ", xem ghi chú phương án") + " [KBT:58]" : ""),
                V(kq.Qbom, 3), "l/s", T + "B.3.8; [KBT:15, 25, 58]; " + H + "H.2.3; Q_ngoài chỉ khi thuộc diện " + CC_NGOAI);
            string n7 = "7. Bể";
            so.ThemBuoc(n7, "Thể tích nước chữa cháy", "W = 3,6·(t/60)·(Qbom − Q_ngoài) + 3,6·t_ngoài·Q_ngoài", "t phút; t_ngoài h; Q l/s",
                "3,6·(" + G(dv.TPhut, 0) + "/60)·(" + V(kq.Qbom, 3) + " − " + V(dv.QNgoai, 3) + ") + 3,6·" + G(dv.TNgoaiH, 2) + "·" + V(dv.QNgoai, 3),
                V(kq.WBe, 2), "m³", T + "B.3.15, B.3.16; " + H + "H.2.9, H.1.3.3");
            string n8 = "8. Áp lớn nhất ở điểm làm việc";
            so.ThemBuoc(n8, "Cận trên áp tại tủ / đầu", "P_max(e) = " + (kq.HTinhMax > kq.PB + 1e-9 ? "H_chọn/100" : "PB") + " + P_H − (z_e − z_B)/100 (e: " + (kq.ChiHong ? "tủ" : "tủ / đầu") + " thấp nhất nối nguồn)", "P MPa; z m",
                "tủ: " + ThayCanTren(kq, m, dv, LoaiNut.Hong, kq.ApTuMax) + (kq.ChiHong ? "" : "; đầu: " + ThayCanTren(kq, m, dv, LoaiNut.DauPhun, kq.ApDauMax)),
                "tủ: " + V(kq.ApTuMax, 4) + (kq.ChiHong ? "" : "; đầu: " + V(kq.ApDauMax, 4)), "MPa", T + "5.1.4, 5.2.23; " + H + "H.2.6 (áp động, không phải áp thủy tĩnh)");
        }

        // phần tử cho P_max (GiaiMang: z tủ = Z nút, z đầu = ZDau) ⇒ "tầng …, z_e = …: PB + P_H − (z − z_B)/100"
        static string ThayCanTren(KetQuaMang kq, MangOng m, DauVaoMang dv, LoaiNut loai, double pMax)
        {
            if (m == null || double.IsNaN(pMax)) return "—";
            foreach (NutMang n in m.Nut)
            {
                if (n.Loai != loai) continue;
                double z = loai == LoaiNut.Hong ? n.Z : n.ZDau, pb = kq.HTinhMax > kq.PB ? kq.HTinhMax : kq.PB;
                if (Math.Abs(pb + kq.PH - (z - dv.ZBom) / TriSoTl.M_MPA - pMax) > 1e-9) continue;
                return TenTang(m, n.Tang) + ", z_e = " + G(z, 3) + ": " + V(pb, 4) + " + " + V(kq.PH, 4) + " − (" + G(z, 3) + " − " + G(dv.ZBom, 3) + ")/100";
            }
            return "—";
        }

        static bool QuaNhanh(KqDoan d) { return !double.IsNaN(d.V) && d.V > (d.Hut ? TriSoTl.V_HUT : TriSoTl.V_MAX) + 1e-12; }

        static void Kiem(SoTinh so, KetQuaMang kq, MangOng m, DauVaoMang dv, Dictionary<int, string> nhan, Dictionary<KqDoan, string> tenBang)
        {
            BomChon c = ChonBom(kq, dv); bool k1 = kq.Qct >= kq.Qyc - 1e-9, k2 = kq.Itb >= kq.I - 1e-12, k4 = kq.Omega <= dv.OmegaMax + TriSoTl.HOA;
            so.ThemKiem("K1 Lưu lượng hệ", "Q_CT ≥ Q_yc", So2(kq.Qct, kq.Qyc, k1, true, 3) + " l/s" + (double.IsNaN(kq.QctMang) ? "" : " (theo giải mạng " + V(kq.QctMang, 3) + ")")
                + (k1 ? "" : "; tăng lưu lượng đầu chủ đạo q1 (đang " + V(kq.Q1, 3) + " l/s) ở thẻ Tham số rồi Tính lại"), k1, false, T + "B.3.1");
            so.ThemKiem("K2 Cường độ trung bình khu vực tính toán", "Q_CT/Stt ≥ i", So2(kq.Itb, kq.I, k2, true, 4) + " l/(s·m²)", k2, false, T + "B.1.9 gạch 4");
            bool du = kq.Stt >= kq.Smin - TriSoTl.HOA, moiDau = !du && GomMoiDau(kq, m);
            so.ThemKiem("K3 Diện tích khu vực tính toán", "Stt ≥ S, hoặc khu vực gồm mọi đầu phun của tầng", So2(kq.Stt, kq.Smin, du, true, 2) + " m²" +
                (moiDau ? "; đã gồm mọi đầu phun của tầng" : "") + (kq.HeSoCt5 < 1 ? "; lưu lượng yêu cầu giảm theo Stt/S" : moiDau ? "; không giảm lưu lượng yêu cầu" : ""),
                du || moiDau || kq.HeSoCt5 < 1, false, T + "Bảng 1, CHÚ THÍCH 5");
            so.ThemKiem("K4 Diện tích một đầu", "Ω = Stt/n ≤ Ω_max", So2(kq.Omega, dv.OmegaMax, k4, false, 3) + " m²", k4, true, "Quy ước tính");
            // tên đoạn theo bảng thủy lực; đoạn không nằm trên đường chủ đạo chỉ có ở Phụ lục C
            List<string> vVuot = kq.Doan.Where(QuaNhanh).OrderByDescending(delegate(KqDoan d) { return d.V; }).Select(delegate(KqDoan d)
            {
                string ten; if (!tenBang.TryGetValue(d, out ten)) ten = d.Nhan + " của Phụ lục C";
                return ten + " (DN" + d.Dn + (d.Doan >= 0 ? ", " + TenTang(m, m.Nut[m.Doan[d.Doan].Tu].Tang) : "") + "): " + V(d.V, 2) + " m/s";
            }).Distinct().ToList();
            bool coHut = dv.VeBom.Exists(delegate(DoanVeBom x) { return x.Hut; }); int dnHut = coHut ? 0 : SoLieuBom.DnNho(c.Q, TriSoTl.V_HUT, dv);
            so.ThemKiem("K5 Vận tốc", "v ≤ " + G(TriSoTl.V_MAX, 1) + " m/s" + (coHut ? "; ống hút ≤ " + G(TriSoTl.V_HUT, 1) + " m/s" : ""),
                (vVuot.Count == 0 ? "lớn nhất " + V(kq.VMax, 2) + " m/s" : string.Join("; ", vVuot.Take(5).ToArray()) + (vVuot.Count > 5 ? "; và " + (vVuot.Count - 5) + " đoạn nữa" : ""))
                + (dnHut > 0 ? "; ống hút chưa nhập, cần từ DN" + dnHut + " để v ≤ " + G(TriSoTl.V_HUT, 1) + " m/s" : ""), vVuot.Count == 0, false, T + "B.1.9 gạch 2");
            List<string> pVuot = new List<string>(); bool kMd = false; int kDoan = 0;
            string theoH = kq.HTinhMax > kq.PB + 1e-9 ? " (theo cột áp bơm chọn H = " + G(c.H, 1) + " m)" : "";   // HTinhMax NaN: chưa tính theo bơm chọn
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
            so.ThemKiem("K6b Áp lớn nhất mọi đầu (cận trên)", "P_max ≤ 1 MPa", (kq.DsDauVuot.Count == 0 ? So2(kq.ApDauMax, TriSoTl.P_DAU_MAX, true, false, 3) + " MPa" : Vuot(kq.DsDauVuot, m, "đầu phun") + ": cần giảm áp hoặc chia vùng áp") + theoH,
                kq.DsDauVuot.Count == 0, true, T + "5.1.4");
            bool k7 = kq.P1 >= dv.PMinHang - 1e-12; double kcd = kq.DauChuDao >= 0 && m.Nut[kq.DauChuDao].K > 0 ? m.Nut[kq.DauChuDao].K : dv.KMacDinh;
            so.ThemKiem("K7 Áp đầu chủ đạo", "P1 ≥ áp tối thiểu của nhà sản xuất", So2(kq.P1, dv.PMinHang, k7, true, 4) + " MPa" + (k7 ? "" : ": đầu phun có thể không phun đều; nhập q1 ≥ "
                + V(Math.Ceiling(1000 * kcd * Math.Sqrt(dv.PMinHang)) / 1000, 3) + " l/s ở thẻ Tham số rồi Tính lại"), k7, false, T + "B.1.9 gạch 4; tài liệu kỹ thuật của nhà sản xuất");
            so.ThemKiem("K8 Áp bộ điều khiển (" + (dv.ViTriBdk == "nguon" ? "tại điểm nguồn" : "tại trạm bơm") + ")", "≤ 1 MPa (trừ khi thông số kỹ thuật cho phép)",
                So2(kq.ApBoDieuKhien, TriSoTl.P_BDK_MAX, kq.ApBoDieuKhien <= TriSoTl.P_BDK_MAX + 1e-12, false, 4) + " MPa" + theoH, kq.ApBoDieuKhien <= TriSoTl.P_BDK_MAX + 1e-12, false, T + "B.3.14");
            HongTl hg = dv.Hong;
            if (hg != null)
            {
                bool k9 = hg.QTia >= hg.QMin1Tia - 1e-9;
                so.ThemKiem("K9 Lăng họng", "q_t ≥ q tối thiểu 1 tia", So2(hg.QTia, hg.QMin1Tia, k9, true, 2) + " l/s", k9, true, H + "Bảng H.5/H.6");
                if (!hg.Rieng)
                {
                    bool ok = !(kq.ApHong > TriSoTl.P_HONG_MAX + 1e-12) && kq.DsTuVuot.Count == 0;
                    so.ThemKiem("K10 Áp tại họng khi kết hợp", "≤ 0,4 MPa", "tủ bất lợi " + V(kq.ApHong, 4) + " MPa" + (kq.DsTuVuot.Count > 0 ? "; " + Vuot(kq.DsTuVuot, m, "tủ") + ": cần giảm áp" : "") + theoH,
                        ok, true, T + "5.2.23");
                    if (kq.DnTu.Count > 0)
                    {
                        List<string> nho = new List<string>(); int dn = int.MaxValue;
                        foreach (int[] t in kq.DnTu) { dn = Math.Min(dn, t[1]); if (t[1] < TriSoTl.DN_HONG_MIN) nho.Add("tủ ở " + TenTang(m, m.Nut[t[0]].Tang) + ": DN" + t[1]); }
                        so.ThemKiem("K14 DN ống sprinkler tại chỗ rẽ họng", "mọi tủ ≥ DN65", nho.Count == 0 ? "DN" + dn : string.Join("; ", nho.Distinct().ToArray()), nho.Count == 0, true, H + "H.2.15");
                    }
                }
                double caoCan = Math.Max(hg.CaoTiaMin, double.IsNaN(dv.CaoPhong) ? 0 : dv.CaoPhong);
                bool tiaDu = hg.CaoTia >= caoCan - 1e-9, dnDu = !(hg.Dn == 50 && hg.QTia > TriSoTl.Q_HONG_DN50 + 1e-9), coCao = !double.IsNaN(dv.CaoPhong);
                so.ThemKiem("K15 Tia đặc họng", "cao tia ≥ mức H.2.7 và ≥ chiều cao phòng; DN50 chỉ tới " + G(TriSoTl.Q_HONG_DN50, 1) + " l/s", So2(hg.CaoTia, caoCan, tiaDu, true, 1) + " m; DN" + hg.Dn + ", q = " + G(hg.QTia, 2) + " l/s"
                    + (coCao ? "" : "; chưa nhập chiều cao phòng"), tiaDu && dnDu && coCao, true, H + "H.2.7, CHÚ THÍCH 2");
                PhepKiem k16 = so.ThemKiem("K16 Số tia ở một tủ", "≤ " + TriSoTl.SO_TIA_TU_MAX, hg.SoTia < 2 ? hg.SoTia.ToString()
                    : "giả thiết tính: " + hg.SoTia + " tia dồn vào tủ bất lợi (an toàn); bố trí thật theo H.2.11, nhà sản xuất và nhà công cộng: 2 tia từ 2 tủ khác nhau", hg.SoTia <= TriSoTl.SO_TIA_TU_MAX, true, H + "H.2.11");
                if (k16.Muc == MucDat.Dat && hg.SoTia > 1) k16.Muc = MucDat.ThongTin;
                List<string> v17 = new List<string>();
                foreach (string s in kq.DsTuVuot) { double p = SoSau(s); if (p > TriSoTl.P_HONG_H26 + 1e-12) v17.Add(s); }
                so.ThemKiem("K17 Áp giữa van và đầu nối họng (cận trên)", "≤ 0,45 MPa", (v17.Count == 0 ? double.IsNaN(kq.ApTuMax) ? "không có tủ trên bản vẽ" : V(kq.ApTuMax, 4) + " MPa" : Vuot(v17, m, "tủ") + ": cần giải pháp giảm áp lực dư") + theoH,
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
                    kq.LoiMang != "" ? "không đối chiếu được: " + kq.LoiMang : "PB " + V(kq.PB, 4) + " / giải mạng " + V(kq.PBMang, 4) + " MPa" + (kq.TuMang != "" ? " (ở tủ khác tủ bất lợi đã chọn)" : "") + ", áp sau bơm gấp " + G(ap / apMang, 3) + " lần; Q_CT " + V(kq.Qct, 3) + " / " + V(kq.QctMang, 3) + " l/s" +
                    (thieu ? " — THẤP hơn giải mạng, bơm có thể thiếu" : thua ? " — cao hơn nhiều (½ Q đi trọn nửa vòng dài, hoặc dồn qua ít ống của hệ lưới)" : "") + (thieu || thua ? " ⇒ chọn \"" + ThamSoTl.PP_VONG[1] + "\"" : ""),
                    !thieu && !thua, true, "chia ½ Q: " + T + "B.2.12 [KBT:22]; ngưỡng so sánh: quy ước tính");
                if (kq.LoiMang != "") k19.Muc = MucDat.ThongTin;
            }
            // đầu phun hoạt động thấp nhất so với sàn tầng của nó
            double caoDau = kq.DauHoatDong.Count == 0 ? double.NaN : kq.DauHoatDong.Min(delegate(int v) { NutMang n = m.Nut[v]; TangQuet t = m.Tang.Find(delegate(TangQuet x) { return x.Chi == n.Tang; }); return (double.IsNaN(n.ZDau) ? n.Z : n.ZDau) - (t == null ? 0 : t.CaoSan); });
            double hoTran = dv.CaoPhong - caoDau, hoMax = Bang7336.Nguong("kc_tran_max"); bool k23 = hoTran >= -TriSoTl.HOA && hoTran <= hoMax + TriSoTl.HOA;
            so.ThemKiem("K23 Chiều cao phòng, cao độ đầu phun", "đầu phun cách trần không quá " + G(hoMax, 2) + " m", double.IsNaN(dv.CaoPhong) ? "chưa nhập chiều cao phòng: đang lấy i, Q của phòng cao dưới 10 m"
                : "phòng cao " + G(dv.CaoPhong, 2) + " m, đầu phun cao " + G(caoDau, 2) + " m so với sàn: " + (hoTran < 0 ? "cao hơn trần " : "cách trần ") + G(Math.Abs(hoTran), 2) + " m" + (k23 ? "" : "; xem lại cao độ ống, chiều cao phòng"),
                k23, true, T + "5.2.12; Bảng 1 CHÚ THÍCH 4");
            bool duQ = c.Q >= kq.Qbom - 1e-6, duH = c.H >= kq.PB_m - 1e-6, duV = c.VBe >= kq.WBe - 1e-6;
            bool duHut = c.VBe >= kq.WBe + HutThem(kq, dv, c.Q) - 1e-6;
            PhepKiem k21 = so.ThemKiem("K21 Bơm, bể đã chọn", "không nhỏ hơn số tính", "Q = " + So2(c.Q, kq.Qbom, duQ, true, 2) + " l/s; H = " + So2(c.H, kq.PB_m, duH, true, 1) + " m; bể " + So2(c.VBe, kq.WBe, duV, true, 2) + " m³"
                + (duHut ? "" : "; bơm chọn hút cạn bể trước hết thời gian chữa cháy, cần " + V(kq.WBe + HutThem(kq, dv, c.Q), 2) + " m³") + (duQ && duH && duV && duHut ? "" : "; chọn lại ở thẻ Tham số"), duQ && duH && duV, false, T + "B.3.8, B.3.9, B.3.15");
            if (k21.Muc == MucDat.Dat && !duHut) k21.Muc = MucDat.CanhBao;
            int soDuong = Math.Max(dv.SoTruc, 1 + m.Doan.Count(delegate(DoanMang x) { return x.Khoa == MangOng.KHOA_NGUON_AO; })), duongMin = (int)Bang7336.Nguong("so_duong_cap_min");
            so.ThemKiem("K24 Đường cấp cho cụm van sprinkler", "có " + duongMin + " đường cấp", soDuong + (soDuong >= duongMin ? " đường cấp" : " đường cấp trên bản vẽ và số liệu nhập: thêm đường cấp thứ hai, hoặc nối từ cụm van bên cạnh"), soDuong >= duongMin, true, T + "5.2.24");
            List<string> xacNhan = new List<string>();
            if (hg == null && !kq.ChiHong && LaMacDinh(so, "TL_HONG_CO")) xacNhan.Add("họng nước trong nhà KHÔNG tính vì không thấy tủ trên bản vẽ: xác nhận công trình không thuộc Phụ lục B");
            if (dv.NhacNgoai == "" && !(dv.QNgoai > 0) && LaMacDinh(so, "TL_NGOAI_DIEN")) xacNhan.Add("nước chữa cháy ngoài nhà KHÔNG tính: xác nhận công trình không thuộc Bảng C.1, hoặc được miễn theo 2.3.2, hoặc có nguồn riêng");
            if (xacNhan.Count > 0) so.ThemKiem("K25 Phần nước chưa tính", "người thiết kế xác nhận", string.Join("; ", xacNhan.ToArray()) + " (đúng thì chọn lại \"Không\" ở thẻ Tham số)", false, true, H + "2.3.1, 2.3.2, 2.4.1");
            if (kq.VungGon != null)
            {
                // khu vực gọn nằm trọn một nửa vòng: chia ½ Q cho áp cao giả ⇒ có giải mạng thì xét theo số nhỏ hơn
                KetQuaMang gon = kq.VungGon; bool theoMang = gon.LoiMang == "" && gon.PBMang < gon.PB - 1e-9;
                double hGon = theoMang ? TriSoTl.M_MPA * gon.PBMang : gon.PB_m; bool duGon = c.H >= hGon - 1e-6;
                PhepKiem k20 = so.ThemKiem("K20 Đối chiếu khu vực gọn quanh một đầu phun", "cột áp bơm đã chọn đủ cho các đầu phun gần nhau nhất", "khu vực gọn " + MoTaVung(gon, m, dv) + "; cần Q = " + V(gon.Qbom, 2) + " l/s, H = " + V(hGon, 1)
                    + " m" + (theoMang ? " theo giải mạng (chia ½ Q mỗi nửa vòng: " + V(gon.PB_m, 1) + " m)" : "") + "; bơm chọn Q = " + G(c.Q, 2) + " l/s, H = " + G(c.H, 1) + " m" + (duGon ? "" : " KHÔNG đủ cột áp: nên chọn bơm theo khu vực gọn"), duGon, true, "Đối chiếu, quy ước tính");
                if (duGon) k20.Muc = MucDat.ThongTin;
            }
            if (kq.VungChuaThu > 0)
                so.ThemKiem("K26 Tìm khu vực tính toán bất lợi nhất", "đã thử hết các khu vực", "còn " + kq.VungChuaThu + " khu vực chưa thử: lưu lượng, cột áp thật có thể lớn hơn số ở đây, chưa dùng để chọn bơm; đóng bớt chương trình khác rồi Tính lại", false, false, T + "B.1.9");
            double dung = ZNguon(m) - dv.ZBom;
            so.ThemKiem("K22 Đường ống từ cụm van về bơm", "đã nhập chiều dài, đường kính", dv.VeBom.Count > 0 ? OngVeBom(dv)
                : "chưa nhập: P_bơm CHƯA gồm tổn thất đoạn này" + (dung > 0.5 ? " (ít nhất " + G(dung, 2) + " m ống đứng)" : "") + "; nhập ở thẻ Về bơm rồi Tính lại", dv.VeBom.Count > 0, true, T + "B.1.9 gạch 7, B.3.10");
            List<string> kc = VungTinh.KiemKhoangCach(m, kq.DauHoatDong, dv.LMax, delegate(int v) { return "nút " + NhanCua(nhan, v); });
            so.ThemKiem("K13 Khoảng cách giữa các đầu", "≤ L_max = " + G(dv.LMax, 1) + " m và ≥ 1,5 m", kc.Count == 0 ? "đạt" : string.Join("; ", kc.ToArray()), kc.Count == 0, false, T + "Bảng 1, 5.2.22");
        }

        // "16 đầu phun ở tầng 1, Stt = 98,20 m²: đầu phun 52,900 + họng 5,200 l/s" — khu vực v (KetQuaMang.VungQ, VungGon) lấy lưu lượng từ đâu
        static string MoTaVung(KetQuaMang v, MangOng m, DauVaoMang dv)
        {
            bool min = v.NhanhQbom.Contains("QHmin"); HongTl h = dv.Hong;
            return v.N + " đầu phun" + (v.DauChuDao >= 0 ? " ở " + TenTang(m, m.Nut[v.DauChuDao].Tang) : "") + ", Stt = " + V(v.Stt, 2) + " m²: đầu phun " + V(min ? v.Qyc : v.Qct, 3)
                + (h != null ? " + họng " + V(min ? h.SoTia * h.QMin1Tia : v.QVT, 3) : "") + " l/s" + (min ? " (mức tối thiểu)" : "");
        }

        static string CaoDo(double z) { return (Math.Abs(z) < 0.005 ? "±" : z > 0 ? "+" : "−") + V(Math.Abs(z), 2); }

        static string OngVeBom(DauVaoMang dv)
        {
            return "ΣL = " + G(dv.VeBom.Sum(delegate(DoanVeBom v) { return v.L; }), 2) + " m; DN" + string.Join(", DN", dv.VeBom.Select(delegate(DoanVeBom v) { return v.Dn.ToString(); }).Distinct().ToArray());
        }

        // "3 đầu phun vượt, lớn nhất 1,653 MPa ở tầng 2" từ danh sách "handle: P MPa" của GiaiMang
        static string Vuot(List<string> ds, MangOng m, string loai)
        {
            string max = ds.OrderByDescending(SoSau).First(), h = max.Substring(0, max.LastIndexOf(": ")); NutMang n = m.Nut.Find(delegate(NutMang x) { return x.Handle == h || h == "nút " + x.Id; });
            return ds.Count + " " + loai + " vượt, lớn nhất " + V(SoSau(max), 3) + " MPa" + (n == null ? "" : " ở " + TenTang(m, n.Tang));
        }
        internal static string TenTang(MangOng m, int chi)
        {
            TangQuet t = m.Tang.Find(delegate(TangQuet x) { return x.Chi == chi; }); string s = t == null ? (chi + 1).ToString() : t.Ten;
            return s.StartsWith("tầng", StringComparison.OrdinalIgnoreCase) ? s : "tầng " + s;
        }
        // "0,3 ≤ 0,4", dấu theo đúng kết quả; canMin: a phải ≥ b
        static string So2(double a, double b, bool dat, bool canMin, int so) { return V(a, so) + (dat ? canMin ? " ≥ " : " ≤ " : canMin ? " < " : " > ") + G(b, so); }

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

        // ===== Bốn bảng hồ sơ (BANG_HO_SO): khuôn tờ TÍNH TOÁN THỦY LỰC người dùng nộp thẩm định =====

        static BangKq BangMoi(SoTinh so, int i, params string[] cot) { BangKq b = new BangKq(); b.Ten = BANG_HO_SO[i]; b.Cot = cot; b.HoSo = true; so.Bang.Add(b); return b; }
        static void Hang(BangKq b, string noiDung, string kyHieu, string giaTri, string donVi, string canCu) { b.Them(MucDat.ThongTin, noiDung, kyHieu, giaTri, donVi, canCu); }

        const string DIEN_TAY = "………………";

        // {giá trị, căn cứ} của một số tra bảng: "0,24 × 1,2 = 0,288" khi có hệ số (canCu ghi "× 1,2"); khác số tra được = người thiết kế nhập
        static string[] SoBang(double x, double tra, double heSo, string bang, string canCu)
        {
            double goc = tra / heSo, r = x / goc;
            if (Math.Abs(r - 1) < 1e-9) return new string[] { G(x, 4), T + bang };
            if (canCu.Contains("× " + G(r, 2) + " (")) return new string[] { G(goc, 4) + " × " + G(r, 2) + " = " + G(x, 4), T + bang + (heSo != 1 ? " CHÚ THÍCH 3" : "; Phụ lục A CHÚ THÍCH 4") };
            return new string[] { G(x, 4), "Người thiết kế chọn" + (double.IsNaN(tra) ? "" : " (" + bang + ": " + G(tra, 4) + ")") };
        }

        static string CanCuK(SoTinh so, string nguonK)
        {
            if (KGhiChu.LaDoan(nguonK)) return "Theo " + KGhiChu.TenNguon(nguonK) + " trên bản vẽ; đối chiếu tài liệu kỹ thuật đầu phun";
            if (nguonK == "xdata" || nguonK == "thuoc_tinh") return "Ghi ở ký hiệu đầu phun trên bản vẽ";
            return nguonK == "nhap" || so.DsThamSo.Exists(delegate(ThamSo t) { return t.Ma == "TL_K" && t.Nguon == NguonSo.Nhap; }) ? "Người thiết kế nhập theo tài liệu kỹ thuật" : "Số mặc định; đối chiếu tài liệu kỹ thuật đầu phun";
        }

        static Dictionary<string, string> _moTaNhom;
        /// Nguyên văn mô tả nhóm nguy cơ, TCVN 7336:2021 Phụ lục A (JSON "phu_luc_a"); "" = không có.
        internal static string MoTaNhom(string nhom)
        {
            if (_moTaNhom == null)
            {
                Bang7336.Nguong("v_max");       // nạp file trước khi hỏi FileDaNap
                Dictionary<string, string> d = new Dictionary<string, string>();
                foreach (object x in DocJson.Mang(DocJson.Lay(DocJson.Obj(DocJson.Doc(Bang7336.FileDaNap())), "phu_luc_a")) ?? new object[0])
                {
                    Dictionary<string, object> r = DocJson.Obj(x);
                    d[DocJson.Chu(DocJson.Lay(r, "nhom"))] = DocJson.Chu(DocJson.Lay(r, "nguyen_van")).Split('|')[2].Trim().Replace("<br>", "\n");
                }
                _moTaNhom = d;
            }
            string s; return _moTaNhom.TryGetValue(Bang7336.MaNhom(nhom), out s) ? s : "";
        }

        /// Trả tên hiện trong bảng thủy lực của từng đoạn (BangThuyLuc).
        static Dictionary<KqDoan, string> BangHoSo(SoTinh so, KetQuaMang kq, MangOng m, DauVaoMang dv)
        {
            HongTl h = dv.Hong; double qhMin = h != null ? h.SoTia * h.QMin1Tia : 0; string ccQ = "";
            BangKq t = BangMoi(so, 0, "Nội dung", "Ký hiệu", "Giá trị", "Đơn vị", "Căn cứ");
            if (!kq.ChiHong)
            {
                ThongSoBang ts = Bang7336.TraNhom(dv.Nhom, dv.CaoPhong, dv.CaoXep); string moTa = MoTaNhom(dv.Nhom), nguonBang = dv.CanCuBang != "" ? dv.CanCuBang : ts.CanCu;
                string bangS = nguonBang.Contains("Bảng 3") ? "Bảng 3" : "Bảng 1", bangIQ = nguonBang.Contains("Bảng 2") ? "Bảng 2" : bangS;
                Hang(t, "Công năng, hàng hoá; hạng nguy hiểm cháy; bậc chịu lửa", "", DIEN_TAY, "", "Người thiết kế điền");
                Hang(t, "Nhóm nguy cơ phát sinh cháy", "", dv.Nhom, "", T + "Phụ lục A" + (moTa == "" ? "" : moTa.Length <= 220 ? ": " + moTa : ": đối chiếu công năng với danh sách nhóm " + dv.Nhom));
                Hang(t, "Chiều cao phòng", "H", double.IsNaN(dv.CaoPhong) ? "chưa nhập" : G(dv.CaoPhong, 2), "m", double.IsNaN(dv.CaoPhong) ? "Đang lấy i, Q của phòng cao dưới 10 m (" + T + "Bảng 1 CHÚ THÍCH 4)" : "Theo thiết kế kiến trúc");
                if (!double.IsNaN(dv.CaoXep)) Hang(t, "Chiều cao xếp hàng", "h_x", G(dv.CaoXep, 2), "m", "Theo thiết kế; tra " + T + "Bảng 2");
                Hang(t, "Loại hệ sprinkler (ướt hoặc khô)", "", DIEN_TAY, "", T + "B.1.3");
                Hang(t, "Nhiệt độ tác động danh định của đầu phun", "", DIEN_TAY, "°C", T + "B.1.4");
                if (dv.CaoPhong > Bang7336.Nguong("cao_phong_phan_ung")) Hang(t, "Chỉ số thời gian phản ứng nhiệt của đầu phun", "", "nhỏ hơn " + G(Bang7336.Nguong("chi_so_phan_ung_max"), 0), "(m·s)^0,5", T + "5.2.19: phòng cao hơn " + G(Bang7336.Nguong("cao_phong_phan_ung"), 0) + " m");
                string[] o = SoBang(kq.Smin, ts.S, 1, bangS, ""); Hang(t, "Diện tích tính toán tối thiểu", "S", o[0], "m²", o[1]);
                Hang(t, "Diện tích khu vực tính toán", "Stt", V(kq.Stt, 2), "m²", "Theo bố trí trên bản vẽ");
                o = SoBang(kq.I, ts.I, ts.HeSo, bangIQ, nguonBang); Hang(t, "Cường độ phun tối thiểu", "i", o[0], "l/(s·m²)", o[1]);
                Hang(t, "Số đầu phun tối thiểu", "n ≥ S/Ω", Math.Ceiling(kq.Smin / kq.Omega - 1e-6).ToString("0"), "cái", T + "B.3.2");
                Hang(t, "Số đầu phun hoạt động đồng thời", "n", kq.N.ToString(), "cái", "Theo bố trí trên bản vẽ, đủ S và đủ lưu lượng tối thiểu");
                o = SoBang(dv.LMax, ts.LMax, 1, "Bảng 1", ""); Hang(t, "Khoảng cách tối đa giữa các đầu phun", "L_max", o[0], "m", o[1]);
                o = SoBang(dv.TPhut, ts.TPhut, 1, "Bảng 1", ""); Hang(t, "Thời gian phun tối thiểu", "t", o[0], "phút", o[1]);
                Hang(t, "Lưu lượng đầu phun chủ đạo", double.IsNaN(dv.Q1) ? "q1 = i·Stt/n" : "q1", V(kq.Q1, 3), "l/s", double.IsNaN(dv.Q1) ? "Cường độ phun nhân diện tích một đầu bảo vệ" : "Người thiết kế chọn");
                Hang(t, "Hệ số hiệu suất đầu phun", "K", V(kq.K1 / Bang7336.DoiK(1, "tcvn"), 4) + "\n(" + G(kq.K1 / Bang7336.DoiK(1, "gpm"), 2) + " gpm/psi^0,5)", "l/(s·MPa^0,5)", CanCuK(so, m.Nut[kq.DauChuDao].NguonK));
                Hang(t, "Áp suất tại đầu phun chủ đạo", "P1 = (q1/(10·K))²", V(kq.P1, 5), "MPa", T + "B.2.2");
                o = SoBang(kq.Qmin, ts.Q, ts.HeSo, bangIQ, nguonBang); ccQ = o[1] + (kq.HeSoCt5 < 1 ? "; Bảng 1 CHÚ THÍCH 5: diện tích bảo vệ nhỏ hơn S" : "");
                Hang(t, "Lưu lượng sprinkler tối thiểu", kq.HeSoCt5 < 1 ? "Q_yc = Q·" + G(kq.HeSoCt5, 3) : "Q_yc", kq.HeSoCt5 < 1 ? V(kq.Qyc, 2) : o[0], "l/s", ccQ);
            }
            if (h != null)
            {
                Hang(t, "Số tia phun đồng thời × lưu lượng một tia", "n × q", h.SoTia + " × " + G(h.QTia, 2), "l/s", H + "Bảng H.5, H.6, H.7");
                Hang(t, "Lưu lượng họng nước vách tường", "QVT", V(kq.QVT, 2), "l/s", H + "Bảng H.7");
                Hang(t, "Áp suất tại van họng: theo Bảng H.7 (đã gồm cuộn vòi) + dự phòng tổn thất vòi DN" + h.Dn + " dài " + G(h.LVoiThuc, 1) + " m", "P_VT = P_H7 + P_vòi", V(h.PLang, 4) + " + " + V(kq.PVT - h.PLang, 4), "MPa", H + "Bảng H.7; TCVN 4513:1988 6.19");
            }
            Dictionary<KqDoan, string> tenBang = BangThuyLuc(so, kq, m);

            bool hong = kq.HongThang || kq.ChiHong;      // các số P_DĐ, P_CB, Z của kq là của đường quyết định cột áp
            BangKq r = BangMoi(so, 2, "Nội dung", "Ký hiệu", "Giá trị", "Đơn vị", "Căn cứ");
            Hang(r, "Lưu lượng tính toán" + (h != null && !kq.ChiHong ? " (đầu phun + họng nước)" : ""), kq.ChiHong ? "QVT" : h != null ? "Q_CT + QVT" : "Q_CT", V((kq.ChiHong ? 0 : kq.Qct) + kq.QVT, 3), "l/s", T + "B.3.1" + (h != null ? ", B.3.8" : ""));
            Hang(r, "Lưu lượng bơm nhỏ nhất", "Q_bơm,min", V((kq.ChiHong ? 0 : kq.Qyc) + qhMin, 3), "l/s", (kq.ChiHong ? "" : ccQ + (h != null ? "; " : "")) + (h != null ? H + "Bảng H.5, H.6" : ""));
            if (dv.QNgoai > 0) Hang(r, "Lưu lượng chữa cháy ngoài nhà chung bơm", "Q_ngoài", V(dv.QNgoai, 2), "l/s", H + "Phụ lục C, H.1.2");
            Hang(r, "Lưu lượng bơm yêu cầu", "Q_bơm", V(kq.Qbom, 3), "l/s", (kq.Qbom - dv.QNgoai - (h != null ? h.QThem : 0) > Math.Max((kq.ChiHong ? 0 : kq.Qct) + kq.QVT, (kq.ChiHong ? 0 : kq.Qyc) + qhMin) + 1e-6 ? "Khu vực khác cần lưu lượng lớn hơn" + (kq.VungQ != null ? ": " + MoTaVung(kq.VungQ, m, dv) : " (xem ghi chú)") : "Trị số lớn hơn của hai lưu lượng trên") + (h != null && h.QThem > 0 ? ", cộng " + G(h.QThem, 2) + " l/s (H.2.3)" : "") + (dv.QNgoai > 0 ? ", cộng Q_ngoài" : ""));
            Hang(r, hong ? "Áp suất tại van họng" : "Áp suất tại đầu phun chủ đạo", hong ? "P_VT" : "P1", V(hong ? kq.PVT : kq.P1, 4), "MPa", hong ? H + "Bảng H.7; TCVN 4513:1988 6.19" : T + "B.2.2");
            Hang(r, "Tổn thất dọc đường", "P_DĐ", V(kq.PDD1 + kq.PDD2, 4), "MPa", T + "B.3.10");
            Hang(r, "Đường ống từ cụm van về bơm", "", dv.VeBom.Count > 0 ? OngVeBom(dv) : "chưa nhập", "", dv.VeBom.Count > 0 ? "Đã gồm trong P_DĐ; " + T + "B.1.9" : "P_DĐ CHƯA gồm đoạn này (" + T + "B.1.9)");
            Hang(r, "Tổn thất cục bộ" + (dv.CucBoChiTiet ? "" : " = 20 % tổn thất dọc đường"), "P_CB", V(kq.PCB, 4), "MPa", T + (dv.CucBoChiTiet ? "B.3.12" : "B.3.13"));
            Hang(r, "Chênh cao " + (hong ? "van họng" : "đầu phun") + " (" + CaoDo(dv.ZBom + kq.Z * TriSoTl.M_MPA) + ") với trục bơm (" + CaoDo(dv.ZBom) + ")", "Z", V(kq.Z, 4), "MPa", T + "B.3.9");
            if (Math.Abs(kq.PH) > 1e-9) Hang(r, "Áp suất ở cửa vào của bơm", "P_vào", V(kq.PH, 4), "MPa", T + "B.3.9");
            double hai = !double.IsNaN(kq.PBHong) ? kq.PBHong : kq.PBVt;       // họng chung mạch | mạch họng riêng cùng bơm
            if (!kq.ChiHong && !double.IsNaN(hai))
            {
                Hang(r, "Cột áp theo đường đầu phun", "P_bơm,sp", V(kq.PBSp, 4), "MPa", T + "B.3.9");
                Hang(r, "Cột áp theo đường họng nước", "P_bơm,họng", V(hai, 4), "MPa", T + "B.3.9; gồm áp suất tại van họng " + V(kq.PVT, 4) + " MPa, tính riêng, không cộng vào đường đầu phun");
            }
            Hang(r, "Cột áp bơm yêu cầu" + (kq.ChiHong || double.IsNaN(hai) ? "" : hai > kq.PBSp ? " (đường họng quyết định)" : " (đường đầu phun quyết định)"), "P_bơm", V(kq.PB, 4), "MPa", V(kq.PB_m, 1) + " m cột nước");
            BomChon c = ChonBom(kq, dv); string chinh = "Q = " + G(c.Q, 2) + " l/s (" + G(3.6 * c.Q, 2) + " m³/h); H = " + G(c.H, 1) + " m";
            MucDat du = c.Q < kq.Qbom - 1e-6 || c.H < kq.PB_m - 1e-6 ? MucDat.KhongDat : MucDat.ThongTin;
            string cc = du == MucDat.ThongTin ? "Q ≥ Q_bơm; H ≥ P_bơm; " + T + "B.3.8, B.3.9" : "KHÔNG ĐỦ: cần Q ≥ " + V(kq.Qbom, 2) + " l/s, H ≥ " + V(kq.PB_m, 1) + " m";
            // tên, loại máy như bảng của sơ đồ nguyên lý (HinhBom.Bang)
            r.Them(du, "Chọn máy bơm chữa cháy chính EP-01, động cơ điện", "01 máy", chinh, "", cc);
            r.Them(du, "Chọn máy bơm chữa cháy dự phòng DP-01, động cơ diesel", "01 máy", chinh, "", "Lưu lượng, áp không nhỏ hơn bơm chính: " + H + "H.3.1; " + T + "5.8.2");
            Hang(r, "Chọn máy bơm bù áp JP-01", "01 máy", "Q = " + G(c.QBu, 2) + " l/s (" + G(3.6 * c.QBu, 2) + " m³/h); H = " + G(c.HBu, 1) + " m", "", "Người thiết kế chọn Q, H; kèm bình tích áp ít nhất 40 lít: " + T + "5.7.4");
            Hang(r, "Công suất động cơ bơm chính / dự phòng / bù áp", "", DIEN_TAY, "kW", "Theo tài liệu kỹ thuật của bơm");
            Hang(r, "Đường ống hút của trạm bơm", "", "ít nhất 02 ống", "", H + "H.3.1");
            Hang(r, "Nguồn điện cho bơm", "", "02 nguồn độc lập", "", H + "H.3.2: được dùng 01 nguồn khi bơm dự phòng là động cơ đốt trong");

            BangKq v = BangMoi(so, 3, "Nội dung", "Q (l/s)", "t (h)", "V = 3,6·Q·t (m³)", "Căn cứ");
            double qh = h == null ? 0 : (kq.NhanhQbom.Contains("QHmin") ? qhMin : kq.QVT) + h.QThem, gio = dv.TPhut / 60, qsp = kq.Qbom - dv.QNgoai - qh; int muc = 0;
            if (h != null) Hang(v, LaMa(++muc) + ". Họng nước trong nhà", V(kq.ChiHong ? kq.Qbom - dv.QNgoai : qh, 2), G(gio, 2), V(3.6 * (kq.ChiHong ? kq.Qbom - dv.QNgoai : qh) * gio, 2), H + "Bảng H.6, H.2.9" + (kq.ChiHong ? "" : "; " + T + "B.3.16"));
            else Hang(v, LaMa(++muc) + ". Họng nước trong nhà", "0,00", "", "0,00", H + (LaMacDinh(so, "TL_HONG_CO") ? "2.4.1, Phụ lục B: người thiết kế cần xác nhận không thuộc diện" : "2.4.1, Phụ lục B: không tính"));
            Hang(v, LaMa(++muc) + ". Chữa cháy ngoài nhà", V(dv.QNgoai, 2), dv.QNgoai > 0 ? G(dv.TNgoaiH, 2) : "", V(3.6 * dv.QNgoai * dv.TNgoaiH, 2), H + (dv.QNgoai > 0 ? "H.1.3.3" : LaMacDinh(so, "TL_NGOAI_DIEN") ? "2.3.1, Bảng C.1: người thiết kế cần xác nhận không thuộc diện" : "Phụ lục C: không tính chung bể này"));
            if (!kq.ChiHong) Hang(v, LaMa(++muc) + ". Sprinkler", V(qsp, 2), G(gio, 2), V(3.6 * qsp * gio, 2), T + "Bảng 1, B.3.15");
            Hang(v, "Thể tích nước chữa cháy", "", "", V(kq.WBe, 2), "Tổng các mục trên");
            double them = HutThem(kq, dv, c.Q), motBe = Bang7336.Nguong("v_mot_be_max"), tAbc = Bang7336.Nguong("t_phuc_hoi_abc_h"), tDe = Bang7336.Nguong("t_phuc_hoi_de_h");
            if (them > 0.005) Hang(v, "Bơm chọn " + G(c.Q, 2) + " l/s hút nhiều hơn số tính", V(c.Q - kq.Qbom, 2), G(kq.ChiHong ? TriSoTl.T_HONG_H : gio, 2), V(them, 2), "Để bể không cạn trước hết thời gian chữa cháy");
            v.Them(c.VBe < kq.WBe - 1e-6 ? MucDat.KhongDat : MucDat.ThongTin, "Chọn bể nước chữa cháy", "", "", G(c.VBe, 2), (c.VBe < kq.WBe - 1e-6 ? "KHÔNG ĐỦ: cần ≥ " + V(kq.WBe, 2) + " m³; " : "")
                + T + "5.7.13: " + (c.VBe <= motBe ? "đến " + G(motBe, 0) + " m³ được dùng một bể" : "ít nhất 2 bể, mỗi bể 50 % lượng nước"));
            foreach (double tb in new double[] { tAbc, tDe })
                Hang(v, "Nước cấp bù cho bể, hạng " + (tb == tAbc ? "A, B, C" : "D, E") + ": ≥ " + V(c.VBe / tb, 2) + " m³/h", V(c.VBe / tb / 3.6, 2), G(tb, 0), G(c.VBe, 2), H + "H.1.3.4: phục hồi trong " + G(tb, 0) + " h");
            return tenBang;
        }

        // đường chủ đạo từ đầu phun 1 về bơm, mỗi nhánh nhập vào có khối "Cân bằng lưu lượng tại nút"
        static Dictionary<KqDoan, string> BangThuyLuc(SoTinh so, KetQuaMang kq, MangOng m)
        {
            Dictionary<KqDoan, string> tenBang = new Dictionary<KqDoan, string>();
            BangKq b = BangMoi(so, 1, "Nhánh", "Nút", "Lưu lượng\n(l/s)", "Số đầu\nphun", "DN\n(mm)", "d trong\n(mm)", "Vận tốc\n(m/s)", "Chiều dài\n(m)", "K_T\n(l⁶/s²)", "Áp suất\n(MPa)", "Ghi chú");
            Dictionary<string, KqNut> nut = TheoNhan(kq); string dau = NhanDau(kq);
            if (!nut.ContainsKey(dau)) return tenBang;
            List<KqDoan> cd = ChuoiVeNguon(m, kq, dau, null);
            HashSet<string> tren = new HashSet<string> { dau }; foreach (KqDoan d in cd) if (d.DuongVong == 0) tren.Add(NutGan(d)); // nửa vòng đi ngược lại trên cung đã tính: nước của cung đã gom về nút n
            // số đầu phun gom về từng nút của đường chủ đạo, và qua từng đoạn nhập vào đường đó
            Dictionary<string, int> gom = new Dictionary<string, int>(); Dictionary<KqDoan, int> qua = new Dictionary<KqDoan, int>();
            foreach (KqNut n in kq.Nut)
            {
                if (!kq.DauHoatDong.Contains(n.Nut)) continue;
                string s = n.Nhan; int k;
                if (!tren.Contains(s))
                {
                    List<KqDoan> c = ChuoiVeNguon(m, kq, s, tren); if (c.Count == 0) continue;
                    KqDoan vao = c[c.Count - 1]; s = NutGan(vao); qua.TryGetValue(vao, out k); qua[vao] = k + 1;
                }
                gom.TryGetValue(s, out k); gom[s] = k + 1;
            }
            // tên hiện trong bảng: nửa vòng quay lại nút đã qua thì áp ở đó khác lần trước ⇒ thêm dấu '
            List<string> hien = new List<string> { dau }; foreach (KqDoan d in cd) { string t = NutGan(d); while (hien.Contains(t)) t += "'"; hien.Add(t); }
            Func<string, List<KqDoan>> nhap = delegate(string g) { return kq.Doan.FindAll(delegate(KqDoan x) { return !x.VeBom && !LaAo(m, x) && x.DuongVong == 0 && !string.IsNullOrEmpty(x.Nhan) && NutGan(x) == g && !cd.Contains(x); }); };
            // nhập vào bằng ống to như ống chính = phía kia của ống chính, không phải một nhánh
            Func<KqDoan, KqDoan, KqDoan, bool> laNhanh = delegate(KqDoan x, KqDoan truoc, KqDoan sau) { return qua.ContainsKey(x) && !(x.Dn > truoc.Dn && x.Dn >= sau.Dn); };
            Func<int, bool> giuaNua = delegate(int i) { return i + 1 < cd.Count && cd[i].DuongVong > 0 && cd[i + 1].DuongVong == cd[i].DuongVong && cd[i + 1].KhoiVong == cd[i].KhoiVong; };

            List<KqDoan> het = new List<KqDoan>(cd); het.AddRange(kq.Doan.FindAll(delegate(KqDoan d) { return d.VeBom; }));
            int dem = 0, nhanh = 1, cuoiNhanh = -1; bool trongI = !kq.ChiHong; string cot0Truoc = ""; double qTai = kq.ChiHong ? kq.QVT : 0;
            for (int i = 0; i + 1 < cd.Count; i++) if (!giuaNua(i) && nut[NutGan(cd[i])].Loai != LoaiNut.DauPhun && nhap(NutGan(cd[i])).Exists(delegate(KqDoan x) { return laNhanh(x, cd[i], cd[i + 1]); })) cuoiNhanh = i;
            for (int i = 0; i < het.Count; i++)
            {
                KqDoan d = het[i], e = d; string xa = NutXa(d), xaH = d.VeBom ? xa : hien[i], gc = d.GhiChu; int i0 = i; double L = d.L, dp = d.DeltaP, dz = d.DeltaZ; int k;
                if (d.VeBom) dem = kq.N; else if (gom.TryGetValue(xa, out k)) { dem += k; gom.Remove(xa); }
                while (i + 1 < het.Count && !d.VeBom && !het[i + 1].VeBom && CungOng(d, het[i + 1]) && nut[NutXa(het[i + 1])].Loai != LoaiNut.DauPhun)
                {
                    e = het[++i]; L += e.L; dp += e.DeltaP; dz += e.DeltaZ;
                    if (!gc.Contains(e.GhiChu)) gc += (gc == "" ? "" : "; ") + e.GhiChu;
                }
                string gan = NutGan(e), ganH = e.VeBom ? gan : hien[i + 1], doan = xaH + "-" + ganH; KqDoan sau = i + 1 < het.Count ? het[i + 1] : null;
                for (int j = i0; j <= i; j++) tenBang[het[j]] = doan;
                bool dauPhun = nut.ContainsKey(xa) && nut[xa].Loai == LoaiNut.DauPhun, ganDau = !d.VeBom && nut[gan].Loai == LoaiNut.DauPhun;
                string cot0 = trongI ? "I" : i <= cuoiNhanh ? LaMa(nhanh + 1) : d.VeBom ? "Về bơm" : "Ống cấp";

                // khối cân bằng tại nút cuối đoạn
                List<string> kh = new List<string>(); double pg = e.PCuoi, qg = d.Q;
                if (d.VeBom) { }
                else if (sau == null || sau.VeBom)
                {
                    if (kq.QNguon - d.Q > 1e-6) kh.Add("Các đường cấp còn lại mang " + V(kq.QNguon - d.Q, 3) + " l/s, nhập vào ống góp tại trạm bơm: tổng lưu lượng Q = " + V(d.Q, 3) + " + " + V(kq.QNguon - d.Q, 3) + " = " + V(kq.QNguon, 3) + " l/s");
                    if (sau != null && sau.PDau < pg - 1e-6) kh.Add("Đường họng nước quyết định cột áp bơm: từ đây tính theo áp suất của đường họng P" + ganH + " = " + V(sau.PDau, 5) + " MPa");
                }
                else
                {
                    if (ganDau) qg += nut[gan].QDau;
                    if (giuaNua(i))
                    {
                        if (sau.Q - d.Q > 1e-6) { qg = sau.Q; kh.Add("Lưu lượng họng nước vách tường QVT = " + V(sau.Q - d.Q, 3) + " l/s nhập vào nửa vòng này"); }
                    }
                    else
                    {
                        if (d.DuongVong > 0)
                        {
                            KqDoan kia = kq.Doan.Find(delegate(KqDoan x) { return x.KhoiVong == d.KhoiVong && x.DuongVong == 3 - d.DuongVong && NutGan(x) == gan; });
                            if (kia != null) { qg += kia.Q; kh.Add("Hai nửa vòng gặp nhau: Q = " + V(d.Q, 3) + " + " + V(kia.Q, 3) + " = " + V(qg, 3) + " l/s; lấy nửa có áp suất lớn hơn (nửa kia " + V(kia.PCuoi, 5) + " MPa)"); }
                        }
                        double qn = 0, qk = 0, qc = 0; int soDau = 0, dauKia = 0; List<string> cn = new List<string>(), cc = new List<string>();   // cn, cc: chỗ xem từng đoạn của nước nhập vào
                        foreach (KqDoan x in nhap(gan)) if (laNhanh(x, d, sau)) { qn += x.Q; soDau += qua[x]; cn.Add(x.Nhan); } else if (qua.ContainsKey(x)) { qc += x.Q; dauKia += qua[x]; cc.Add(x.Nhan); } else qk += x.Q;
                        if (trongI && !ganDau)
                        {
                            string qi = "Q" + doan + (qn > 0 ? " + Q phía bên kia (" + soDau + " đầu phun; " + XemC(cn) + ") = " + V(d.Q, 3) + " + " + V(qn, 3) : ""); double q = d.Q + qn;
                            kh.Add("Nhánh I: QI = " + qi + " = " + V(q, 3) + " l/s; đặc tính thủy lực Bp1 = QI²/P" + ganH + " = " + So0(q * q / pg));
                        }
                        else if (qn > 0)
                        {
                            nhanh++; string n = LaMa(nhanh);
                            kh.Add("Nhánh " + n + " (" + soDau + " đầu phun; " + XemC(cn) + "): Q" + n + " = √(Bp" + nhanh + "·P" + ganH + ") = " + V(qn, 3) + " l/s; đặc tính thủy lực Bp" + nhanh + " = Q" + n + "²/P" + ganH + " = " + So0(qn * qn / pg));
                        }
                        if (qc > 0) kh.Add("Nước từ phía kia của ống chính (" + dauKia + " đầu phun; " + XemC(cc) + "): Q = " + V(qc, 3) + " l/s");
                        if (qk > 1e-9) kh.Add(Math.Abs(qk - kq.QVT) < 1e-6 ? "Lưu lượng họng nước vách tường QVT = " + V(qk, 3) + " l/s" : "Nước từ đường ống khác của mạng: Q = " + V(qk, 3) + " l/s");
                        qg += qn + qc + qk;
                        if (kh.Count > 0 && qn + qc + qk > 0 && !(trongI && qc + qk == 0)) kh.Add("Tổng lưu lượng tại nút " + ganH + ": q" + ganH + " = " + V(qg, 3) + " l/s");
                        if (sau.DuongVong > 0) kh.Add("Do mạng vòng nên lưu lượng chia 2: " + V(qg, 3) + "/2 = " + V(sau.Q, 3) + " l/s mỗi nửa vòng" + DAU_PHAY);
                        else if (qg - sau.Q > 1e-6) kh.Add("Nước chia theo nhiều đường của mạng (cân bằng nút): đường này " + V(sau.Q, 3) + " l/s");
                    }
                    if (sau.PDau - pg > 1e-6) { kh.Add("Lấy áp suất lớn hơn: đường đầu phun " + V(pg, 5) + ", đường họng nước " + V(sau.PDau, 5) + " MPa (" + T + "B.2.11.3)"); pg = sau.PDau; }
                }
                if (kh.Count > 0) kh[0] = "Cân bằng lưu lượng tại nút " + ganH + ": áp suất P" + ganH + " = " + V(pg, 5) + " MPa\n" + kh[0];

                string q0 = d.VeBom ? "" : "q" + xaH + " = " + V(dauPhun ? nut[xa].QDau : qTai, 3) + "\n";
                b.Them(QuaNhanh(d) ? MucDat.KhongDat : MucDat.ThongTin, cot0 == cot0Truoc ? "" : cot0, doan, q0 + "Q" + doan + " = " + V(d.Q, 3), kq.ChiHong ? "" : dem.ToString(),
                    d.Dn.ToString(), G(d.D, 1), V(d.V, 3), G(L, 3), !double.IsNaN(d.Kt) ? G(d.Kt, 4) : "A = " + G(d.A, 7),
                    "P" + xaH + " = " + V(d.PDau, 5) + "\nP" + doan + " = " + V(dp, 5) + (Math.Abs(dz) > 5e-6 ? "\nΔZ = " + V(dz, 5) : "") + (kh.Count > 0 || sau == null || sau.VeBom && !d.VeBom ? "\nP" + ganH + " = " + V(e.PCuoi, 5) : ""), gc);
                if (kh.Count > 0) b.Them(MucDat.ThongTin, "", string.Join("\n", kh.ToArray()));
                cot0Truoc = cot0; qTai = qg; if (!d.VeBom && !ganDau) trongI = false;
            }
            // gộp ống cùng cỡ có thể làm mất nút có dấu ' ⇒ chỉ giải thích khi bảng thật có
            if (!b.Hang.Exists(delegate(string[] h) { return h.Length > 2 && h[1].Contains("'"); })) foreach (string[] h in b.Hang) for (int i = 0; i < h.Length; i++) h[i] = h[i].Replace(DAU_PHAY, "");
            return tenBang;
        }
        const string DAU_PHAY = " (dấu ': nút đã qua, áp tính lại theo nửa vòng này)";
        static string XemC(List<string> doan) { return "xem Phụ lục C, đoạn " + string.Join(", ", doan.ToArray()); }
        // 3 số lẻ, không dấu tách nghìn: "13530,000"
        static string So0(double x) { return V(x, 3).Replace(".", ""); }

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
                if (LaAo(m, d)) continue;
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
            bt.Them(MucDat.ThongTin, "Áp tại điểm quyết định", "P_ĐP", V(kq.HongThang || kq.ChiHong ? kq.PVT : kq.P1, 5), "MPa", kq.HongThang || kq.ChiHong ? "họng" : "đầu chủ đạo");
            bt.Them(MucDat.ThongTin, "Tổn thất dọc đường ngang / đứng", "P_DĐ1 / P_DĐ2", V(kq.PDD1, 5) + " / " + V(kq.PDD2, 5), "MPa", T + "B.3.9");
            bt.Them(MucDat.ThongTin, "Tổn thất cục bộ", "P_CB", V(kq.PCB, 5), "MPa", dv.CucBoChiTiet ? T + "B.3.12" : T + "B.3.13");
            bt.Them(MucDat.ThongTin, "Chênh cao / áp đầu vào bơm", "Z / P_H", V(kq.Z, 5) + " / " + V(kq.PH, 5), "MPa", T + "B.3.9");
            if (!double.IsNaN(kq.PBVt)) bt.Them(MucDat.ThongTin, "Áp bơm từng mạch: sprinkler (các dòng trên) / họng riêng", "PB_sp / PB_VT", V(kq.PBSp, 4) + " / " + V(kq.PBVt, 4), "MPa", "PB = số lớn hơn; mục 6 thuyết minh");
            bt.Them(MucDat.ThongTin, "Áp bơm", "PB", V(kq.PB, 4), "MPa", T + "B.3.9");
            bt.Them(MucDat.ThongTin, "Áp bơm (cột nước)", "PB (m)", V(kq.PB_m, 2), "m", "100·PB");
            bt.Them(MucDat.ThongTin, "Lưu lượng bơm", "Qbom", V(kq.Qbom, 3) + " (" + kq.NhanhQbom + ")", "l/s", T + "B.3.8");
            if (dv.NhacNgoai != "") bt.Them(MucDat.CanhBao, "— trong đó nước ngoài nhà (xem K18)", "Q_ngoài", V(dv.QNgoai, 3), "l/s", CC_NGOAI);
            bt.Them(MucDat.ThongTin, "Thể tích bể", "W", V(kq.WBe, 2), "m³", T + "B.3.15" + (dv.QNgoai > 0 ? "; " + H + "H.1.3.3, H.1.5.3" : ""));
            bt.Them(kq.Doan.Exists(QuaNhanh) ? MucDat.KhongDat : MucDat.Dat, "Vận tốc lớn nhất", "v_max", V(kq.VMax, 2), "m/s", T + "B.1.9 (ống hút xét riêng: K5)");
            bt.Them(kq.ApBoDieuKhien <= TriSoTl.P_BDK_MAX + 1e-12 ? MucDat.Dat : MucDat.KhongDat, "Áp bộ điều khiển", "P_BĐK", V(kq.ApBoDieuKhien, 4) + (dv.ViTriBdk == "nguon" ? " (tại nguồn)" : " (tại trạm bơm)"), "MPa", T + "B.3.14");
            if (dv.Hong != null) bt.Them(MucDat.ThongTin, "Áp tại họng bất lợi", "P_họng", V(kq.ApHong, 4), "MPa", T + "5.2.23");
            bt.Them(MucDat.ThongTin, "Áp lớn nhất tủ / đầu (cận trên)", "P_max", V(kq.ApTuMax, 4) + " / " + V(kq.ApDauMax, 4), "MPa", T + "5.1.4, 5.2.23");
            if (kq.ChiHong) for (int i = bt.Hang.Count - 1; i >= 0; i--) if (Array.IndexOf(TONG_HONG, bt.Hang[i][1]) < 0) { bt.Hang.RemoveAt(i); bt.MucHang.RemoveAt(i); }
            so.Bang.Add(bt);
        }
    }
}
