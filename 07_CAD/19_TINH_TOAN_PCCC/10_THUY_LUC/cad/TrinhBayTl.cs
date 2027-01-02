using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.ThuyLuc
{
    // Mục 4.9: KetQuaMang → SoTinh (bước tính: công thức → ký hiệu + đơn vị → số thay → kết quả → căn cứ; bảng NÚT / ĐOẠN / TỔNG; kiểm K1–K23).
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
            b.CoBu = dv.BomBu == "co" || dv.BomBu != "khong" && !kq.ChiHong; b.DuPhongDien = dv.DuPhongDien; // trạm chỉ cấp họng nước: 2 bơm, không bình tích áp (3/12 sơ đồ mẫu)
            return b;
        }

        // "" = bơm, bể chọn đủ. So với số đầy đủ, in số yêu cầu làm tròn LÊN: nhập đúng số đã in là đủ
        internal static string ThieuBom(BomChon b, KetQuaMang kq)
        {
            return b.Q < kq.Qbom - DS_CHON || b.H < kq.PB_m - DS_CHON ? "KHÔNG ĐỦ: cần Q ≥ " + LenSo(kq.Qbom, 2) + " l/s, H ≥ " + LenSo(kq.PB_m, 1) + " m" : "";
        }
        internal static string ThieuBe(BomChon b, KetQuaMang kq) { return b.VBe < kq.WBe - DS_CHON ? "KHÔNG ĐỦ: cần ≥ " + LenSo(kq.WBe, 2) + " m³" : ""; }
        const double DS_CHON = 1e-6;      // cùng dung sai làm tròn của ChonBom: bơm, bể tự chọn không bị báo thiếu
        internal static string LenSo(double x, int n) { double k = Math.Pow(10, n); return V(Math.Ceiling((x - DS_CHON) * k) / k, n); }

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

            kq.Nut = kq.Nut.OrderBy(delegate(KqNut n) { int i = thuTu.IndexOf(n.Nhan); return i < 0 ? int.MaxValue : i; }).ToList();
            foreach (KqNut n in kq.Nut) if (!ten.ContainsKey(n.Nhan)) ten[n.Nhan] = (++so).ToString();      // sau khi xếp: gọi lại thì cùng thứ tự, cùng số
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
        static readonly string[] KIEM_HONG = { "K5", "K9", "K15", "K16", "K17", "K18", "K22", "K23" };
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
            Kiem(so, kq, m, dv, nhan);
            if (kq.ChiHong) so.Kiem.RemoveAll(delegate(PhepKiem x) { return Array.IndexOf(KIEM_HONG, x.Ten.Split(' ')[0]) < 0; });
            BangHoSo(so, kq, m, dv);
            Bang(so, kq, m, dv, nhan);
            foreach (string s in kq.CanhBao) if (s != dv.NhacNgoai) so.GhiChu.Add(s);      // câu này đã ở K18
            foreach (string s in kq.KhoiBo) so.GhiChu.Add("Bỏ " + s + " (Q = 0).");
            foreach (string s in kq.PhuongAnDauChuDao) so.GhiChu.Add(s);
            so.GhiChu.Add("PB (m) = 100·PB theo quy ước Z = H/100 (" + T + "B.3.9); 1 MPa = 100 m ở cả hai chế độ (người dùng chốt 18/12); lõi web dùng 101,972 ⇒ số mét lệch web ≈ 2 %.");
            so.GhiChu.Add("Kiểu chiếu, góc, hệ số, cỡ chữ của sơ đồ không gian là quy ước chọn được (CHƯA CÓ NGUYÊN VĂN về hình chiếu).");
        }

        static string V(double x, int n) { return SoVn.Viet(x, n); }
        static string G(double x, int n) { return SoVn.VietGon(x, n); }
        static string NhanCua(Dictionary<int, string> nh, int v) { string s; return v >= 0 && nh.TryGetValue(v, out s) ? s : "—"; }

        static string CcBang(DauVaoMang dv) { return dv.CanCuBang != "" ? dv.CanCuBang : T + "Bảng 1, 2, 3"; }
        // hệ số nhân (Phụ lục A CHÚ THÍCH 4, Bảng 2 CHÚ THÍCH 3) ghi sau dấu × ở cuối căn cứ: chỉ nhân vào i và Q, không nhân S
        static string CcS(DauVaoMang dv) { string s = CcBang(dv); int i = s.IndexOf(" × ", StringComparison.Ordinal); return i < 0 ? s : s.Substring(0, i); }
        // người dùng khai diện tích thực nhỏ hơn S (TL_STT_THUC): Q_yc và diện tích vùng tính theo số đó, như GiaiMang
        static bool KhaiThuc(KetQuaMang kq, DauVaoMang dv) { return dv.SttThuc > 0 && dv.SttThuc < kq.Smin; }
        // thời gian tính bể, phút: nhà chỉ có họng nước theo H.2.9, không theo nhóm nguy cơ của sprinkler
        static double TPhutBe(KetQuaMang kq, DauVaoMang dv) { return kq.ChiHong ? 60 * TriSoTl.T_HONG_H : dv.TPhut; }

        static void BuocThongSo(SoTinh so, KetQuaMang kq, MangOng m, DauVaoMang dv)
        {
            string n1 = "1. Thông số thiết kế";
            so.ThemBuoc(n1, "Nhóm nguy cơ, cường độ, lưu lượng, diện tích, thời gian", "tra bảng", "i l/(s·m²); Q_H l/s; S m²; t phút",
                "nhóm " + dv.Nhom + (dv.CaoPhong > 0 ? ", H = " + G(dv.CaoPhong, 2) + " m" : ""),
                "i = " + G(dv.I, 4) + "; Q_H = " + G(dv.Qmin, 2) + "; S = " + G(dv.Smin, 1) + "; t = " + G(dv.TPhut, 0), "", CcBang(dv));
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
            so.ThemBuoc(n1, "Lưu lượng đầu chủ đạo", double.IsNaN(dv.Q1) ? "q1 = Ω·i" : dv.Q1May ? "q1 = K·√Pmin" : "q1 nhập (TL_Q1)", "q1 l/s",
                double.IsNaN(dv.Q1) ? G(kq.Omega, 3) + "·" + G(kq.I, 4) : dv.Q1May ? G(kq.K1, 5) + "·√" + G(dv.PMinHang, 3) : "nhập", V(kq.Q1, 4), "l/s", double.IsNaN(dv.Q1) ? "q1min [KBT:14]" : dv.Q1May ? CcQ1May(dv) : "người dùng nhập");
            so.ThemBuoc(n1, "Áp đầu chủ đạo", "P1 = (q1/K)²", "K l/(s·MPa^0,5) (= 10 × K của B.2.2)", "(" + G(kq.Q1, 4) + "/" + G(kq.K1, 5) + ")²", V(kq.P1, 5), "MPa",
                T + "B.2.2; K đầu chủ đạo: " + KGhiChu.TenNguon(m.Nut[kq.DauChuDao].NguonK));
            bool khai = KhaiThuc(kq, dv);
            so.ThemBuoc(n1, "Lưu lượng yêu cầu", khai ? "Q_yc = Q_H·S_thực/S (Bảng 1 CHÚ THÍCH 5; Bảng 3 CHÚ THÍCH 4 — diện tích thực đã khai)" : kq.HeSoCt5 < 1 ? "Q_yc = Q_H·Stt/S (Bảng 1 CT5 — vùng gồm mọi đầu)" : "Q_yc = Q_H", "Q_yc l/s",
                kq.HeSoCt5 < 1 ? G(kq.Qmin, 2) + "·" + G(khai ? dv.SttThuc : kq.Stt, 2) + "/" + G(kq.Smin, 1) : G(kq.Qmin, 2), V(kq.Qyc, 3), "l/s", T + "Bảng 1 CT5, Bảng 3 CT4");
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
            if (!kq.ChiHong) so.ThemBuoc(n4, "So áp tại nút rẽ", h.Rieng ? "hai mạch không chung ống: so cột áp ở bơm" : "P(j) = max(P_sprinkler; P_họng) — không cộng, không tăng lưu lượng đầu", "P MPa", thay, ketQua, "", T + CC_SO);
            so.ThemBuoc(n4, "Quy ước số tia", "đặt cả n_t tia ở một tủ bất lợi (thiên an toàn)", "", "n_t = " + h.SoTia, "—", "",
                "đơn giản hoá so với " + H + "H.2.11 CT2 (≤ 2 tia mỗi tủ, 2 tia từ 2 tủ)");
        }

        // áp ở bơm dùng để tính áp lớn nhất ở đầu phun, tủ, bộ điều khiển; HTinhMax trống (NaN) ⇒ PB
        static double PTinhMax(KetQuaMang kq) { return double.IsNaN(kq.HTinhMax) ? kq.PB : kq.HTinhMax; }

        // ghi sau mỗi áp lớn nhất: số đó tính theo H của bơm chọn chứ không theo PB; "" khi hai số bằng nhau
        static string TheoHBom(KetQuaMang kq)
        {
            return PTinhMax(kq) > kq.PB + 1e-9 ? " (theo H bơm chọn = " + G(kq.HTinhMax * TriSoTl.M_MPA, 2) + " m, lớn hơn PB = " + V(kq.PB, 4) + " MPa)" : "";
        }

        static string MoTaVung(KetQuaMang v) { return v.N + " đầu phun, Stt = " + V(v.Stt, 2) + " m², Q_CT = " + V(v.Qct, 3) + " l/s"; }

        // bơm lấy Q của một vùng, cột áp của vùng khác (VungQ khác null): nói rõ hai vùng; "" khi cùng một vùng
        static string HaiVung(KetQuaMang kq)
        {
            return kq.VungQ == null ? "" : "lưu lượng bơm lấy theo vùng tính của phương án khác (" + MoTaVung(kq.VungQ) + "), cột áp PB lấy theo vùng " + MoTaVung(kq);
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
            double zNg = m != null && kq.NutNguon >= 0 ? m.Nut[kq.NutNguon].Z : m != null && m.NutNguon >= 0 ? m.Nut[m.NutNguon].Z : m != null && m.NutNguonHong.Count > 0 ? m.Nut[m.NutNguonHong[0]].Z : double.NaN;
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
                so.ThemBuoc(n6, "Áp cần tại nguồn họng — mạch riêng, tủ bất lợi" + (kq.TuHong >= 0 && m.Nut[kq.TuHong].Handle != "" ? " " + m.Nut[kq.TuHong].Handle : ""),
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
            KetQuaMang vq = kq.VungQ ?? kq;      // số thay vào là của chính vùng cho Qbom, không thì phép cộng không ra Qbom
            double qTinh = HongBom.QBomTrong(dv, vq.Qct, vq.Qyc, dv.Hong != null ? vq.QVT : 0, out nh) + dv.QNgoai;
            if (!kq.ChiHong) so.ThemBuoc(n6, "Lưu lượng bơm", "Qbom = max(Q_CT + QVT; Q_yc + QHmin) + Q_thêm + Q_ngoài", "l/s",
                "max(" + V(vq.Qct, 3) + " + " + V(vq.QVT, 3) + "; " + V(vq.Qyc, 3) + " + " + V(qhMin, 3) + ") + " + V(qThem, 3) + " + " + V(dv.QNgoai, 3) +
                " = " + V(qTinh, 3) + " (nhánh thắng: " + nh + ")" + (kq.VungQ != null ? "; " + HaiVung(kq) + " [KBT:58]" : "") +
                (Math.Abs(qTinh - kq.Qbom) > 1e-9 ? "; bơm lấy Qbom lớn hơn của phương án khác (đầu chủ đạo / tủ họng / nút n; nhánh " + kq.NhanhQbom + ", xem ghi chú phương án) [KBT:58]" : ""),
                V(kq.Qbom, 3), "l/s", T + "B.3.8; [KBT:15, 25, 58]; " + H + "H.2.3; Q_ngoài chỉ khi thuộc diện " + CC_NGOAI);
            string n7 = "7. Bể";
            so.ThemBuoc(n7, "Thể tích nước chữa cháy", "W = 3,6·(t/60)·(Qbom − Q_ngoài) + 3,6·t_ngoài·Q_ngoài", "t phút; t_ngoài h; Q l/s",
                "3,6·(" + G(TPhutBe(kq, dv), 0) + "/60)·(" + V(kq.Qbom, 3) + " − " + V(dv.QNgoai, 3) + ") + 3,6·" + G(dv.TNgoaiH, 2) + "·" + V(dv.QNgoai, 3) + (kq.VungQ != null ? "; Qbom của vùng tính " + MoTaVung(kq.VungQ) : ""),
                V(kq.WBe, 2), "m³", T + "B.3.15, B.3.16; " + H + "H.2.9, H.1.3.3");
            string n8 = "8. Áp lớn nhất ở điểm làm việc";
            so.ThemBuoc(n8, "Cận trên áp tại tủ / đầu", "P_max(e) = P_bơm + P_H − (z_e − z_B)/100 (e: " + (kq.ChiHong ? "tủ" : "tủ / đầu") + " thấp nhất nối nguồn)", "P_bơm = max(PB; H bơm chọn/100); P MPa; H, z m",
                "P_bơm = " + (double.IsNaN(kq.HTinhMax) ? "PB" : "max(" + V(kq.PB, 4) + "; " + G(ChonBom(kq, dv).H, 2) + "/100)") + " = " + V(PTinhMax(kq), 4) +
                (double.IsNaN(kq.HTinhMax) ? "" : double.IsNaN(dv.HBomChon) ? " (H plugin chọn ghi hồ sơ)" : " (H người thiết kế chọn)") + "; tủ: " + ThayCanTren(kq, m, dv, LoaiNut.Hong, kq.ApTuMax) + (kq.ChiHong ? "" : "; đầu: " + ThayCanTren(kq, m, dv, LoaiNut.DauPhun, kq.ApDauMax)),
                "tủ: " + V(kq.ApTuMax, 4) + (kq.ChiHong ? "" : "; đầu: " + V(kq.ApDauMax, 4)), "MPa", T + "5.1.4, 5.2.23; " + H + "H.2.6 (áp động, không phải áp thủy tĩnh)");
        }

        // phần tử cho P_max (GiaiMang: z tủ = Z nút, z đầu = ZDau) ⇒ "handle z = …: P_bơm + P_H − (z − z_B)/100"
        static string ThayCanTren(KetQuaMang kq, MangOng m, DauVaoMang dv, LoaiNut loai, double pMax)
        {
            if (m == null || double.IsNaN(pMax)) return "—";
            foreach (NutMang n in m.Nut)
            {
                if (n.Loai != loai) continue;
                double z = loai == LoaiNut.Hong ? n.Z : n.ZDau;
                if (Math.Abs(PTinhMax(kq) + kq.PH - (z - dv.ZBom) / TriSoTl.M_MPA - pMax) > 1e-9) continue;
                return (n.Handle != "" ? n.Handle : "nút " + n.Id) + " z_e = " + G(z, 3) + ": " + V(PTinhMax(kq), 4) + " + " + V(kq.PH, 4) + " − (" + G(z, 3) + " − " + G(dv.ZBom, 3) + ")/100";
            }
            return "—";
        }

        static bool QuaNhanh(KqDoan d) { return !double.IsNaN(d.V) && d.V > (d.Hut ? TriSoTl.V_HUT : TriSoTl.V_MAX) + 1e-12; }

        static void Kiem(SoTinh so, KetQuaMang kq, MangOng m, DauVaoMang dv, Dictionary<int, string> nhan)
        {
            so.ThemKiem("K1 Lưu lượng hệ", "Q_CT ≥ Q_yc", V(kq.Qct, 3) + " ≥ " + V(kq.Qyc, 3), kq.Qct >= kq.Qyc - 1e-9, false, T + "B.3.1");
            so.ThemKiem("K2 Cường độ trung bình vùng tính", "Q_CT/Stt ≥ i", V(kq.Itb, 4) + " ≥ " + V(kq.I, 4), kq.Itb >= kq.I - 1e-12, false, T + "B.1.9 gạch 4");
            bool khai = KhaiThuc(kq, dv); double sCan = khai ? dv.SttThuc : kq.Smin;
            bool du = kq.Stt >= sCan - TriSoTl.HOA, moiDau = !du && GomMoiDau(kq, m);
            so.ThemKiem("K3 Diện tích vùng tính", khai ? "Stt ≥ diện tích thực đã khai (hoặc vùng gồm mọi đầu)" : "Stt ≥ S (hoặc vùng gồm mọi đầu, áp CT5 khi bật)", V(kq.Stt, 2) + " / " + (khai ? V(sCan, 2) + " (diện tích thực, TL_STT_THUC)" : V(sCan, 1)) +
                (moiDau ? (khai ? "; vùng gồm mọi đầu của tầng" : kq.HeSoCt5 < 1 ? "; vùng gồm mọi đầu của tầng ⇒ áp CT5" : "; vùng gồm mọi đầu của tầng; CT5 tắt ⇒ Q_yc = Q_H") : ""),
                du || moiDau || (!khai && kq.HeSoCt5 < 1), false, CcS(dv) + (khai ? "; Bảng 1 CHÚ THÍCH 5; Bảng 3 CHÚ THÍCH 4" : ""));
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
            so.ThemKiem("K6b Áp lớn nhất mọi đầu (cận trên)", "P_max ≤ 1 MPa", (kq.DsDauVuot.Count == 0 ? V(kq.ApDauMax, 3) : "cần giảm áp / chia vùng: " + string.Join("; ", kq.DsDauVuot.ToArray())) + TheoHBom(kq),
                kq.DsDauVuot.Count == 0, true, T + "5.1.4");
            bool k7 = kq.P1 >= dv.PMinHang - 1e-12; double kcd = kq.DauChuDao >= 0 && m.Nut[kq.DauChuDao].K > 0 ? m.Nut[kq.DauChuDao].K : dv.KMacDinh;
            so.ThemKiem("K7 Áp đầu chủ đạo", "P1 ≥ P_min hãng", V(kq.P1, 4) + (k7 ? " ≥ " : " < ") + V(dv.PMinHang, 3) + (k7 ? "" : " MPa: đầu phun có thể không phun đều; theo hãng thì nhập q1 ≥ "
                + V(Math.Ceiling(1000 * kcd * Math.Sqrt(dv.PMinHang)) / 1000, 3) + " l/s ở thẻ Tham số rồi Tính lại"), k7, true, "catalogue — CHƯA CÓ NGUYÊN VĂN");
            so.ThemKiem("K8 Áp bộ điều khiển (" + (dv.ViTriBdk == "nguon" ? "tại điểm nguồn" : "tại trạm bơm") + ")", "≤ 1 MPa (trừ khi thông số kỹ thuật cho phép)",
                V(kq.ApBoDieuKhien, 4) + TheoHBom(kq), kq.ApBoDieuKhien <= TriSoTl.P_BDK_MAX + 1e-12, false, T + "B.3.14");
            HongTl hg = dv.Hong;
            if (hg != null)
            {
                so.ThemKiem("K9 Lăng họng", "q_t ≥ q tối thiểu 1 tia", G(hg.QTia, 2) + " ≥ " + G(hg.QMin1Tia, 2), hg.QTia >= hg.QMin1Tia - 1e-9, true, H + "Bảng H.5/H.6");
                if (!hg.Rieng)
                {
                    bool ok = !(kq.ApHong > TriSoTl.P_HONG_MAX + 1e-12) && kq.DsTuVuot.Count == 0;
                    so.ThemKiem("K10 Áp tại họng khi kết hợp", "≤ 0,4 MPa", "tủ bất lợi " + V(kq.ApHong, 4) + (kq.DsTuVuot.Count > 0 ? "; cần giảm áp: " + string.Join("; ", kq.DsTuVuot.ToArray()) + TheoHBom(kq) : ""),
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
                so.ThemKiem("K17 Áp giữa van và đầu nối họng (cận trên)", "≤ 0,45 MPa", (v17.Count == 0 ? V(kq.ApTuMax, 4) : "giải pháp giảm áp lực dư: " + string.Join("; ", v17.ToArray())) + TheoHBom(kq),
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
            if (kq.VungGon != null)
                so.ThemKiem("K20 Đối chiếu vùng gọn", "các đầu gần nhau nhất quanh một đầu không đòi PB, Qbom lớn hơn vùng lấy theo C07",
                    "vùng gọn (" + MoTaVung(kq.VungGon) + "): PB " + V(kq.VungGon.PB, 4) + " MPa, Qbom " + V(kq.VungGon.Qbom, 3) + " l/s; vùng theo C07: PB " + V(kq.PB, 4) + " MPa, Qbom " + V(kq.Qbom, 3) +
                    " l/s. Chỉ để đối chiếu, PB và Qbom của bơm giữ theo vùng C07; muốn lấy theo vùng gọn thì bấm Vùng…, khoanh các đầu đó bằng đa giác rồi Tính lại",
                    false, true, "cách lấy vùng: C07 [KBT:23, 60]; vùng gọn: quy ước plugin, không phải điều khoản");
            if (kq.VungChuaThu > 0)
                so.ThemKiem("K21 So đủ các vùng tính", "mọi vùng có thể bất lợi nhất đều đã tính và so", "còn " + kq.VungChuaThu +
                    " vùng chưa có kết quả để so (" + (kq.VungLoi > 0 ? kq.VungLoi + " vùng tính lỗi" : "hết giới hạn số vùng hoặc thời gian") + "): PB, Qbom có thể chưa phải lớn nhất. Bấm Vùng…, khoanh vùng bất lợi nhất bằng đa giác rồi Tính lại",
                    false, kq.VungLoi == 0, "bơm lấy số lớn nhất của các phương án [KBT:58]; giới hạn số vùng: quy ước plugin");
            BomChon c = ChonBom(kq, dv);
            if (!double.IsNaN(dv.QBomChon) || !double.IsNaN(dv.HBomChon))
            {
                string thieu = ThieuBom(c, kq);
                so.ThemKiem("K22 Bơm đã chọn", "Q ≥ QB; H ≥ P_B", "Q = " + G(c.Q, 2) + " l/s; H = " + G(c.H, 2) + " m" + (thieu == "" ? "" : ". " + thieu), thieu == "", false, T + "B.3.8, B.3.9");
            }
            if (!double.IsNaN(dv.VBeChon))
            {
                string thieu = ThieuBe(c, kq);
                so.ThemKiem("K23 Bể đã chọn", "V ≥ thể tích nước chữa cháy", "V = " + G(c.VBe, 2) + " m³" + (thieu == "" ? "" : ". " + thieu), thieu == "", false, T + "B.3.15, B.3.16; " + H + "H.2.9, H.1.3.3");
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

        // ===== Bốn bảng hồ sơ (BANG_HO_SO): khuôn tờ TÍNH TOÁN THỦY LỰC người dùng nộp thẩm định =====

        static BangKq BangMoi(SoTinh so, int i, params string[] cot) { BangKq b = new BangKq(); b.Ten = BANG_HO_SO[i]; b.Cot = cot; b.HoSo = true; so.Bang.Add(b); return b; }
        static string CcQ1May(DauVaoMang dv) { return "Áp suất tối thiểu " + SoVn.VietGon(dv.PMinHang, 3) + " MPa của đầu phun (tài liệu kỹ thuật của nhà sản xuất); i·Stt/n nhỏ hơn"; }
        static void Hang(BangKq b, string noiDung, string kyHieu, string giaTri, string donVi, string canCu) { b.Them(MucDat.ThongTin, noiDung, kyHieu, giaTri, donVi, canCu); }

        static void BangHoSo(SoTinh so, KetQuaMang kq, MangOng m, DauVaoMang dv)
        {
            HongTl h = dv.Hong; double qhMin = h != null ? h.SoTia * h.QMin1Tia : 0;
            KetQuaMang vq = kq.VungQ ?? kq;              // vùng cho lưu lượng bơm: Qtt, QBmin, bể lấy số của vùng này
            BangKq t = BangMoi(so, 0, "Nội dung", "Ký hiệu", "Giá trị", "Đơn vị", "Căn cứ");
            if (!kq.ChiHong)
            {
                Hang(t, "Nhóm nguy cơ phát sinh cháy", "", dv.Nhom, "", T + "Phụ lục A");
                Hang(t, "Diện tích tính toán tối thiểu", "S", G(kq.Smin, 2), "m²", CcS(dv));
                Hang(t, "Diện tích vùng tính", "Stt", V(kq.Stt, 2), "m²", "Theo bố trí trên bản vẽ");
                Hang(t, "Cường độ phun tối thiểu", "i", G(kq.I, 3), "l/(s·m²)", CcBang(dv));
                Hang(t, "Số đầu phun hoạt động đồng thời", "n", kq.N.ToString(), "cái", "Theo bố trí trên bản vẽ");
                Hang(t, "Lưu lượng đầu phun chủ đạo", double.IsNaN(dv.Q1) ? "q1 = i·Stt/n" : dv.Q1May ? "q1 = K·√Pmin" : "q1", V(kq.Q1, 3), "l/s", double.IsNaN(dv.Q1) ? "Cường độ phun nhân diện tích một đầu bảo vệ" : dv.Q1May ? CcQ1May(dv) : "Người thiết kế chọn");
                Hang(t, "Hệ số hiệu suất đầu phun", "K", V(kq.K1, 3) + "\n(" + G(kq.K1 / Bang7336.DoiK(1, "gpm"), 2) + " gpm/psi^0,5)", "l/(s·MPa^0,5)", "Tài liệu kỹ thuật của nhà sản xuất");
                Hang(t, "Áp suất tại đầu phun chủ đạo", "P1 = (q1/K)²", V(kq.P1, 5), "MPa", T + "B.2.2");
                Hang(t, "Lưu lượng sprinkler tối thiểu", kq.HeSoCt5 < 1 ? "Qsp = Q·" + G(kq.HeSoCt5, 3) : "Qsp", V(kq.Qyc, 2), "l/s", CcBang(dv) + (kq.HeSoCt5 < 1 ? "; Bảng 1 CHÚ THÍCH 5, Bảng 3 CHÚ THÍCH 4: diện tích bảo vệ nhỏ hơn S" : ""));
            }
            if (h != null)
            {
                Hang(t, "Số tia phun đồng thời × lưu lượng một tia", "n × q", h.SoTia + " × " + G(h.QTia, 2), "l/s", H + "Bảng H.5, H.6, H.7");
                Hang(t, "Lưu lượng họng nước vách tường", "QVT", V(kq.QVT, 2), "l/s", H + "Bảng H.7");
                Hang(t, "Áp suất ở van họng: lăng + cuộn vòi DN" + h.Dn + " dài " + G(h.LVoiThuc, 1) + " m", "P_LP + P_HR", V(h.PLang, 4) + " + " + V(kq.PVT - h.PLang, 4), "MPa", H + "Bảng H.7; TCVN 4513:1988 6.19");
            }
            BangThuyLuc(so, kq, m);

            bool hong = kq.HongThang || kq.ChiHong;      // các số P_DĐ, P_CB, Z của kq là của đường quyết định cột áp
            BangKq r = BangMoi(so, 2, "Nội dung", "Ký hiệu", "Giá trị", "Đơn vị", "Căn cứ");
            Hang(r, "Lưu lượng tính toán" + (h != null && !kq.ChiHong ? " (đầu phun + họng nước)" : "") + (kq.VungQ != null ? ", vùng cần lưu lượng lớn nhất: " + vq.N + " đầu phun" : ""), "Qtt", V((kq.ChiHong ? 0 : vq.Qct) + vq.QVT, 3), "l/s", T + "B.3.1" + (h != null ? ", B.3.8" : ""));
            Hang(r, "Lưu lượng bơm nhỏ nhất", "QBmin", V((kq.ChiHong ? 0 : vq.Qyc) + qhMin, 3), "l/s", (kq.ChiHong ? "" : CcBang(dv) + (h != null ? "; " : "")) + (h != null ? H + "Bảng H.5, H.6" : ""));
            if (dv.QNgoai > 0) Hang(r, "Lưu lượng chữa cháy ngoài nhà chung bơm", "Qnn", V(dv.QNgoai, 2), "l/s", H + "Phụ lục C, H.1.2");
            Hang(r, "Lưu lượng bơm yêu cầu", "QB", V(kq.Qbom, 3), "l/s", (kq.Qbom - dv.QNgoai - (h != null ? h.QThem : 0) > Math.Max((kq.ChiHong ? 0 : vq.Qct) + vq.QVT, (kq.ChiHong ? 0 : vq.Qyc) + qhMin) + 1e-6 ? "Phương án vùng tính khác cần lưu lượng lớn hơn (xem ghi chú)" : "Trị số lớn hơn của Qtt, QBmin") + (h != null && h.QThem > 0 ? ", cộng " + G(h.QThem, 2) + " l/s (H.2.3)" : "") + (dv.QNgoai > 0 ? ", cộng Qnn" : "") + (kq.VungQ != null ? "; " + HaiVung(kq) : ""));
            Hang(r, hong ? "Áp suất ở van họng (lăng + cuộn vòi)" : "Áp suất tại đầu phun chủ đạo", hong ? "P_LP + P_HR" : "P1", V(hong ? kq.PVT : kq.P1, 4), "MPa", hong ? H + "Bảng H.7; TCVN 4513:1988 6.19" : T + "B.2.2");
            Hang(r, "Tổn thất dọc đường", "P_DĐ", V(kq.PDD1 + kq.PDD2, 4), "MPa", T + "B.3.10");
            Hang(r, "Tổn thất cục bộ" + (dv.CucBoChiTiet ? "" : " = 20 % tổn thất dọc đường"), "P_CB", V(kq.PCB, 4), "MPa", T + (dv.CucBoChiTiet ? "B.3.12" : "B.3.13"));
            Hang(r, "Chênh cao " + (hong ? "van họng" : "đầu phun") + " với trục bơm", "Z", V(kq.Z, 4), "MPa", T + "B.3.9");
            if (Math.Abs(kq.PH) > 1e-9) Hang(r, "Áp suất ở cửa vào của bơm", "P_H", V(kq.PH, 4), "MPa", T + "B.3.9");
            double hai = !double.IsNaN(kq.PBHong) ? kq.PBHong : kq.PBVt;       // họng chung mạch | mạch họng riêng cùng bơm
            if (!kq.ChiHong && !double.IsNaN(hai))
            {
                Hang(r, "Cột áp theo đường đầu phun", "P_B1", V(kq.PBSp, 4), "MPa", T + "B.3.9");
                Hang(r, "Cột áp theo đường họng nước", "P_B2", V(hai, 4), "MPa", T + "B.3.9; gồm lăng + cuộn vòi " + V(kq.PVT, 4) + " MPa, tính riêng, không cộng vào đường đầu phun");
            }
            Hang(r, "Cột áp bơm yêu cầu" + (kq.ChiHong || double.IsNaN(hai) ? "" : hai > kq.PBSp ? " (đường họng quyết định)" : " (đường đầu phun quyết định)"), "P_B", V(kq.PB, 4), "MPa", V(kq.PB_m, 1) + " m cột nước");
            BomChon c = ChonBom(kq, dv); string chinh = "Q = " + G(c.Q, 2) + " l/s (" + G(3.6 * c.Q, 2) + " m³/h); H = " + G(c.H, 2) + " m";
            string cc = ThieuBom(c, kq), thieuBe = ThieuBe(c, kq); MucDat du = cc != "" ? MucDat.KhongDat : MucDat.ThongTin;
            if (cc == "") cc = "Q ≥ QB; H ≥ P_B; " + T + "B.3.8, B.3.9";
            r.Them(du, "Chọn máy bơm chữa cháy chính", "01 máy", chinh, "", cc);
            r.Them(du, "Chọn máy bơm chữa cháy dự phòng", "01 máy", chinh, "", "Bằng máy bơm chính");
            if (c.CoBu) Hang(r, "Chọn máy bơm bù áp", "01 máy", "Q = " + G(c.QBu, 2) + " l/s (" + G(3.6 * c.QBu, 2) + " m³/h); H = " + G(c.HBu, 1) + " m", "", "Người thiết kế chọn");

            BangKq v = BangMoi(so, 3, "Nội dung", "Q (l/s)", "t (h)", "V = 3,6·Q·t (m³)", "Căn cứ");
            double qh = h == null ? 0 : (vq.NhanhQbom.Contains("QHmin") ? qhMin : vq.QVT) + h.QThem, gio = TPhutBe(kq, dv) / 60, qsp = kq.Qbom - dv.QNgoai - qh; int muc = 0;
            if (h != null) Hang(v, LaMa(++muc) + ". Họng nước trong nhà", V(kq.ChiHong ? kq.Qbom - dv.QNgoai : qh, 2), G(gio, 2), V(3.6 * (kq.ChiHong ? kq.Qbom - dv.QNgoai : qh) * gio, 2), H + "Bảng H.6, H.2.9" + (kq.ChiHong ? "" : "; " + T + "B.3.16"));
            Hang(v, LaMa(++muc) + ". Chữa cháy ngoài nhà", V(dv.QNgoai, 2), dv.QNgoai > 0 ? G(dv.TNgoaiH, 2) : "", V(3.6 * dv.QNgoai * dv.TNgoaiH, 2), H + (dv.QNgoai > 0 ? "H.1.3.3" : "Phụ lục C: không tính chung bể này"));
            if (!kq.ChiHong) Hang(v, LaMa(++muc) + ". Sprinkler" + (kq.VungQ != null ? " (vùng tính " + vq.N + " đầu phun)" : ""), V(qsp, 2), G(gio, 2), V(3.6 * qsp * gio, 2), T + "Bảng 1, B.3.15");
            Hang(v, "Thể tích nước chữa cháy", "", "", V(kq.WBe, 2), "Tổng các mục trên");
            v.Them(thieuBe != "" ? MucDat.KhongDat : MucDat.ThongTin, "Chọn bể nước chữa cháy", "", "", G(c.VBe, 2), thieuBe);
        }

        // đường chủ đạo từ đầu phun 1 về bơm, mỗi nhánh nhập vào có khối "Cân bằng lưu lượng tại nút"
        static void BangThuyLuc(SoTinh so, KetQuaMang kq, MangOng m)
        {
            BangKq b = BangMoi(so, 1, "Nhánh", "Nút", "Lưu lượng\n(l/s)", "Số đầu\nphun", "DN\n(mm)", "d trong\n(mm)", "Vận tốc\n(m/s)", "Chiều dài\n(m)", "K_T\n(l⁶/s²)", "Áp suất\n(MPa)", "Ghi chú");
            Dictionary<string, KqNut> nut = TheoNhan(kq); string dau = NhanDau(kq);
            if (!nut.ContainsKey(dau)) return;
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
            // đặc tính Bp là của các đầu phun: nước họng rẽ ở phía xa hơn nút đang xét phải trừ ra. reVao: đoạn đưa nước đó vào đường chủ đạo; null = rẽ ngay trên đường này hoặc trên nửa vòng kia
            KqNut nutRe = kq.Nut.Find(delegate(KqNut n) { return n.Nut == kq.NutRe; }); string re = nutRe != null && !kq.ChiHong ? nutRe.Nhan : ""; bool daRe = false;
            KqDoan reVao = re == "" || tren.Contains(re) ? null : ChuoiVeNguon(m, kq, re, tren).LastOrDefault();
            // tên hiện trong bảng: nửa vòng quay lại nút đã qua thì áp ở đó khác lần trước ⇒ thêm dấu '
            List<string> hien = new List<string> { dau }; foreach (KqDoan d in cd) { string t = NutGan(d); while (hien.Contains(t)) t += "'"; hien.Add(t); }
            Func<string, List<KqDoan>> nhap = delegate(string g) { return kq.Doan.FindAll(delegate(KqDoan x) { return !x.VeBom && !LaAo(m, x) && x.DuongVong == 0 && !string.IsNullOrEmpty(x.Nhan) && NutGan(x) == g && !cd.Contains(x); }); };
            // nhập vào bằng ống to như ống chính = phía kia của ống chính, không phải một nhánh
            Func<KqDoan, KqDoan, KqDoan, bool> laNhanh = delegate(KqDoan x, KqDoan truoc, KqDoan sau) { return qua.ContainsKey(x) && !(x.Dn > truoc.Dn && x.Dn >= sau.Dn); };
            Func<int, bool> giuaNua = delegate(int i) { return i + 1 < cd.Count && cd[i].DuongVong > 0 && cd[i + 1].DuongVong == cd[i].DuongVong && cd[i + 1].KhoiVong == cd[i].KhoiVong; };

            List<KqDoan> het = new List<KqDoan>(cd); het.AddRange(kq.Doan.FindAll(delegate(KqDoan d) { return d.VeBom; }));
            int dem = 0, nhanh = 1, cuoiNhanh = -1; bool trongI = !kq.ChiHong; string cot0Truoc = ""; double qTai = kq.ChiHong ? kq.QVT : 0;
            // Áp nút của bộ giải là số lớn hơn trong hai đường. Bảng luôn đi theo đường đầu phun (lưu lượng, Bp mới khớp với áp): bu = phần áp họng nhỉnh hơn, trừ khỏi áp nút.
            // Họng quyết định cột áp thì nút cuối bảng mới lấy số lớn hơn, để áp cuối bảng = P_J đem cộng ra PB.
            // buVong: bu ở đầu khối vòng, dùng cho nửa kia (nửa không có tủ không mang phần nhỉnh hơn của nửa này)
            double bu = !kq.ChiHong && kq.DoiAp > 0 ? kq.DoiAp : 0, buVong = bu; bool daNoiHong = false;
            for (int i = 0; i + 1 < cd.Count; i++) if (!giuaNua(i) && nut[NutGan(cd[i])].Loai != LoaiNut.DauPhun && nhap(NutGan(cd[i])).Exists(delegate(KqDoan x) { return laNhanh(x, cd[i], cd[i + 1]); })) cuoiNhanh = i;
            for (int i = 0; i < het.Count; i++)
            {
                KqDoan d = het[i], e = d; string xa = NutXa(d), xaH = d.VeBom ? xa : hien[i], gc = d.GhiChu; double L = d.L, dp = d.DeltaP, dz = d.DeltaZ; int k;
                if (d.VeBom) dem = kq.N; else if (gom.TryGetValue(xa, out k)) { dem += k; gom.Remove(xa); }
                while (i + 1 < het.Count && !d.VeBom && !het[i + 1].VeBom && CungOng(d, het[i + 1]) && nut[NutXa(het[i + 1])].Loai != LoaiNut.DauPhun)
                {
                    e = het[++i]; L += e.L; dp += e.DeltaP; dz += e.DeltaZ;
                    if (!gc.Contains(e.GhiChu)) gc += (gc == "" ? "" : "; ") + e.GhiChu;
                }
                if (!d.VeBom && (xa == re || reVao != null && xa == NutGan(reVao))) daRe = true;
                string gan = NutGan(e), ganH = e.VeBom ? gan : hien[i + 1], doan = xaH + "-" + ganH; KqDoan sau = i + 1 < het.Count ? het[i + 1] : null;
                bool dauPhun = nut.ContainsKey(xa) && nut[xa].Loai == LoaiNut.DauPhun, ganDau = !d.VeBom && nut[gan].Loai == LoaiNut.DauPhun;
                string cot0 = trongI ? "I" : i <= cuoiNhanh ? LaMa(nhanh + 1) : d.VeBom ? "Về bơm" : "Ống cấp";

                // khối cân bằng tại nút cuối đoạn
                List<string> kh = new List<string>(); if (d == cd[0] && kq.HongThang && !kq.ChiHong && kq.DoiAp > 0) kh.Add("Đường họng nước tính riêng (P_B2 ở bảng BƠM); áp suất dưới đây là của đường đầu phun, nút cuối bảng lấy số lớn hơn của hai đường");
                double pDau = d.PDau - (d.VeBom ? 0 : bu), pCuoi = e.PCuoi - (d.VeBom ? 0 : bu), pg = pCuoi, qg = d.Q; bool cuoiOng = !d.VeBom && (sau == null || sau.VeBom);
                if (d.VeBom) { }
                else if (cuoiOng)
                {
                    double pQd = sau != null ? sau.PDau : kq.PJ;      // áp tại nguồn của đường quyết định
                    if (sau != null && kq.QNguon - d.Q > 1e-6)
                    {
                        string tong = "tổng lưu lượng Q = " + V(kq.QNguon, 3) + " l/s"; double qh = !double.IsNaN(kq.PBHong) && !kq.ChiHong && (kq.TuHong < 0 || kq.NutRe == m.NutNguon) ? kq.QVT : 0;      // họng lấy nước ngay tại nguồn
                        if (qh > 0) { kh.Add("Lưu lượng họng nước vách tường QVT = " + V(qh, 3) + " l/s (" + (kq.TuHong < 0 ? "tủ ảo tại nguồn" : "tủ rẽ tại nguồn") + ")"); if (kq.QNguon - d.Q - qh <= 1e-6) kh.Add(tong.Substring(0, 1).ToUpper() + tong.Substring(1)); }
                        if (kq.QNguon - d.Q - qh > 1e-6) kh.Add((m.Doan.Exists(delegate(DoanMang x) { return x.Khoa == MangOng.KHOA_NGUON_AO; }) ? "Nước vào mạng ở nhiều chỗ từ một ống góp: " : "Nguồn còn cấp đường ống khác của mạng: ") + tong);
                    }
                    if (kq.HongThang && !kq.ChiHong && Math.Abs(pQd - pg) > 1e-6) kh.Add("Đường họng nước quyết định cột áp bơm: từ đây tính theo áp suất của đường họng P" + ganH + " = " + V(pQd, 5) + " MPa");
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
                        double qKia = 0;
                        if (d.DuongVong > 0)
                        {
                            KqDoan kia = kq.Doan.Find(delegate(KqDoan x) { return x.KhoiVong == d.KhoiVong && x.DuongVong == 3 - d.DuongVong && NutGan(x) == gan; });
                            KqDoan sauRe = daRe ? null : kq.Doan.Find(delegate(KqDoan x) { return x.KhoiVong == d.KhoiVong && x.DuongVong == 3 - d.DuongVong && NutXa(x) == re; }); if (sauRe != null) daRe = true;
                            if (kia != null) { qg += kia.Q; kh.Add("Hai nửa vòng gặp nhau: Q = " + V(d.Q, 3) + " + " + V(kia.Q, 3) + " = " + V(qg, 3) + " l/s; lấy nửa có áp suất lớn hơn (nửa kia " + V(kia.PCuoi - buVong, 5) + " MPa" + (sauRe != null ? ", gồm QVT = " + V(kq.QVT, 3) + " l/s họng nước" : "") + ")"); pg = Math.Max(pg, kia.PCuoi - buVong); qKia = kia.Q; }
                        }
                        double qn = 0, qk = 0, qc = 0, qRe = 0; int soDau = 0, dauKia = 0;
                        foreach (KqDoan x in nhap(gan)) if (laNhanh(x, d, sau)) { qn += x.Q; soDau += qua[x]; if (x == reVao) qRe = kq.QVT; } else if (qua.ContainsKey(x)) { qc += x.Q; dauKia += qua[x]; } else qk += x.Q;
                        if (trongI && !ganDau)
                        {
                            if (daRe) qRe = kq.QVT;
                            string qi = "Q" + doan + (qKia > 0 ? " + Q nửa vòng kia" : "") + (qn > 0 ? " + Q phía bên kia (" + soDau + " đầu phun)" : "") + (qRe > 0 ? " − QVT họng nước" : ""); double q = d.Q + qKia + qn - qRe;
                            if (qKia + qn + qRe > 0) qi += " = " + V(d.Q, 3) + (qKia > 0 ? " + " + V(qKia, 3) : "") + (qn > 0 ? " + " + V(qn, 3) : "") + (qRe > 0 ? " − " + V(qRe, 3) : "");
                            kh.Add("Nhánh I: QI = " + qi + " = " + V(q, 3) + " l/s; đặc tính thủy lực Bp1 = QI²/P" + ganH + " = " + So0(q * q / pg));
                        }
                        else if (qn > 0)
                        {
                            nhanh++; string n = LaMa(nhanh); double q = qn - qRe;
                            kh.Add("Nhánh " + n + " (" + soDau + " đầu phun): Q" + n + " = √(Bp" + nhanh + "·P" + ganH + ") = " + V(q, 3) + " l/s; đặc tính thủy lực Bp" + nhanh + " = Q" + n + "²/P" + ganH + " = " + So0(q * q / pg));
                            if (qRe > 0) kh.Add("Lưu lượng họng nước vách tường QVT = " + V(kq.QVT, 3) + " l/s rẽ trên nhánh này, cộng riêng");
                        }
                        if (qc > 0) kh.Add("Nước từ phía kia của ống chính (" + dauKia + " đầu phun): Q = " + V(qc, 3) + " l/s");
                        if (qk > 1e-9) kh.Add(Math.Abs(qk - kq.QVT) < 1e-6 ? "Lưu lượng họng nước vách tường QVT = " + V(qk, 3) + " l/s" : "Nước từ đường ống khác của mạng: Q = " + V(qk, 3) + " l/s");
                        qg += qn + qc + qk;
                        if (kh.Count > 0 && qn + qc + qk > 0 && !(trongI && qc + qk == 0)) kh.Add("Tổng lưu lượng tại nút " + ganH + ": q" + ganH + " = " + V(qg, 3) + " l/s");
                        if (sau.DuongVong > 0) kh.Add("Do mạng vòng nên lưu lượng chia 2: " + V(qg, 3) + "/2 = " + V(sau.Q, 3) + " l/s mỗi nửa vòng" + (hien.Exists(delegate(string t) { return t.EndsWith("'"); }) ? " (dấu ': nút đã qua, áp tính lại theo nửa vòng này)" : ""));
                        else if (qg - sau.Q > 1e-6) kh.Add("Nước chia theo nhiều đường của mạng (cân bằng nút): đường này " + V(sau.Q, 3) + " l/s");
                    }
                }
                if (!d.VeBom && !kq.ChiHong)
                {
                    double pNut = cuoiOng ? e.PCuoi : sau.PDau;
                    if (bu > 0 || pNut - pg > 1e-6)
                    {
                        if (!daNoiHong && !(kq.HongThang && cuoiOng) && (cuoiOng || pNut - pg > bu + 1e-6 || nut[gan].Nut == kq.NutRe))
                        {
                            daNoiHong = true;
                            kh.Add("Đường họng nước cần " + V(pNut, 5) + " MPa ở nút này, so riêng ở bảng BƠM; " + (kq.HongThang ? "các đoạn dưới vẫn tính theo đường đầu phun" : "đường đầu phun quyết định cột áp bơm nên bảng này tính theo đường đầu phun"));
                        }
                        bu = pNut - pg;
                    }
                    if (!giuaNua(i)) buVong = bu;
                }
                if (kh.Count > 0) kh[0] = "Cân bằng lưu lượng tại nút " + ganH + ": áp suất P" + ganH + " = " + V(pg, 5) + " MPa\n" + kh[0];

                string q0 = d.VeBom ? "" : "q" + xaH + " = " + V(dauPhun ? nut[xa].QDau : qTai, 3) + "\n";
                b.Them(QuaNhanh(d) ? MucDat.KhongDat : MucDat.ThongTin, cot0 == cot0Truoc ? "" : cot0, doan, q0 + "Q" + doan + " = " + V(d.Q, 3), kq.ChiHong ? "" : dem.ToString(),
                    d.Dn.ToString(), G(d.D, 1), V(d.V, 3), G(L, 3), !double.IsNaN(d.Kt) ? So0(d.Kt) : "A = " + G(d.A, 7),
                    "P" + xaH + " = " + V(pDau, 5) + "\nP" + doan + " = " + V(dp, 5) + (Math.Abs(dz) > 5e-6 ? "\nΔZ = " + V(dz, 5) : "") + (kh.Count > 0 || sau == null || sau.VeBom && !d.VeBom ? "\nP" + ganH + " = " + V(pCuoi, 5) : ""), gc);
                if (kh.Count > 0) b.Them(MucDat.ThongTin, "", string.Join("\n", kh.ToArray()));
                cot0Truoc = cot0; qTai = qg; if (!d.VeBom && !ganDau) trongI = false;
            }
        }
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
            bt.Them(MucDat.ThongTin, "Lưu lượng bơm", "Qbom", V(kq.Qbom, 3) + " (" + (kq.VungQ ?? kq).NhanhQbom + ")", "l/s", T + "B.3.8" + (kq.VungQ != null ? "; " + HaiVung(kq) : ""));
            if (dv.NhacNgoai != "") bt.Them(MucDat.CanhBao, "— trong đó nước ngoài nhà (xem K18)", "Q_ngoài", V(dv.QNgoai, 3), "l/s", CC_NGOAI);
            bt.Them(MucDat.ThongTin, "Thể tích bể", "W", V(kq.WBe, 2), "m³", T + "B.3.15" + (dv.QNgoai > 0 ? "; " + H + "H.1.3.3, H.1.5.3" : ""));
            bt.Them(kq.Doan.Exists(QuaNhanh) ? MucDat.KhongDat : MucDat.Dat, "Vận tốc lớn nhất", "v_max", V(kq.VMax, 2), "m/s", T + "B.1.9 (ống hút xét riêng: K5)");
            bt.Them(kq.ApBoDieuKhien <= TriSoTl.P_BDK_MAX + 1e-12 ? MucDat.Dat : MucDat.KhongDat, "Áp bộ điều khiển", "P_BĐK", V(kq.ApBoDieuKhien, 4) + (dv.ViTriBdk == "nguon" ? " (tại nguồn)" : " (tại trạm bơm)"), "MPa", T + "B.3.14" + TheoHBom(kq));
            if (dv.Hong != null) bt.Them(MucDat.ThongTin, "Áp tại họng bất lợi", "P_họng", V(kq.ApHong, 4), "MPa", T + "5.2.23");
            bt.Them(MucDat.ThongTin, "Áp lớn nhất tủ / đầu (cận trên)", "P_max", V(kq.ApTuMax, 4) + " / " + V(kq.ApDauMax, 4), "MPa", "mục 4.8" + TheoHBom(kq));
            if (kq.ChiHong) for (int i = bt.Hang.Count - 1; i >= 0; i--) if (Array.IndexOf(TONG_HONG, bt.Hang[i][1]) < 0) { bt.Hang.RemoveAt(i); bt.MucHang.RemoveAt(i); }
            so.Bang.Add(bt);
        }
    }
}
