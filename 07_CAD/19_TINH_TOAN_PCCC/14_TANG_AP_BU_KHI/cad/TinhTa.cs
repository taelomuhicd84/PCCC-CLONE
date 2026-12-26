// Phép tính 14 tăng áp – bù khí — tính một hệ: đọc bảng cửa, lưu lượng cách A và B, 1,3 m/s, van xả áp, lực mở cửa, nhiệt độ, bù khí. File THUẦN. C# 5.
// Công thức và căn cứ: 01_TRI_THUC_TINH/14_TANG_AP_BU_KHI.md mục 4, 5.
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.TinhToan.HutKhoi;

namespace TKPCCC.TinhToan.TangAp
{
    static class TinhTa
    {
        const string D = "QCVN 06 phụ lục D, ", EN = "tham khảo EN 12101-6", MAU = "bảng tính mẫu", QU = "quy ước plugin";
        const string N1 = "Cửa và khe hở", N2 = "Lưu lượng", N3 = "Van xả áp, cửa";

        static double H(string khoa) { return HangSo.So(PhienTangAp.DU_LIEU, khoa); }
        static double So(KqTa kq, string ma) { return Hk.So(kq.He.Ts, ma); }
        static string V(double x) { return SoVn.VietGon(x, 3); }
        static string V4(double x) { return SoVn.VietGon(x, Math.Abs(x) < 0.01 ? 5 : 4); }
        static double Can(double dp) { return Math.Sqrt(dp); }

        /// nha: tầng của cả nhà (SoDoTa.TangNha), null = chỉ biết tầng của hệ này.
        public static KqTa Tinh(HeTa he, List<string> nha)
        {
            KqTa kq = new KqTa(); kq.He = he; kq.Nha = nha;
            kq.So.TieuDe = "Tăng áp – bù khí — " + he.Ten(); kq.So.HangMuc = PhienTangAp.TEN; kq.So.DsThamSo = he.Ts;
            foreach (ThamSo t in he.Ts)
            {
                string l = t.NgoaiMien();
                if (l.Length > 0) kq.Loi.Add(l + ".");
                else if (t.Nguon == NguonSo.Thieu || (t.GiaTri.Trim().Length == 0 && t.GiaTriMacDinh.Length > 0)) kq.Loi.Add("Thiếu " + t.Ten + (t.DonVi.Length > 0 ? " (" + t.DonVi + ")" : "") + ". " + t.GhiChu + ".");
            }
            if (he.Loai != LoaiHe.BuKhi) DocCua(kq);
            if (kq.Loi.Count > 0) return kq;
            DatTang(kq);
            switch (he.Loai)
            {
                case LoaiHe.BuongThang: BuongThang(kq); break;
                case LoaiHe.GiengThang: GiengThang(kq); break;
                case LoaiHe.KhoangDem: KhoangDem(kq); break;
                default: BuKhi(kq); break;
            }
            if (kq.Loi.Count > 0) return kq;
            if (kq.CoQuat)
            {
                Quat(kq);
                if (he.Loai != LoaiHe.BuKhi) { VanXa(kq); LucMo(kq); }
                if (he.Loai == LoaiHe.BuongThang || he.Loai == LoaiHe.GiengThang) NhietDo(kq);
                OngTa.Tinh(kq);
            }
            ViTri(kq);
            KetQua(kq);
            return kq;
        }

        // ----- đọc bảng cửa -----
        static double DocO(KqTa kq, CuaTa c, string cot, string s, string dv, double min, double max, bool batBuoc, bool nguyen)
        {
            string loi, ten = c.Ten.Trim().Length > 0 ? c.Ten.Trim() : "cửa chưa đặt tên";
            double x = SoVn.DocO(s, dv, out loi);
            if (loi.Length == 0 && double.IsNaN(x)) { if (batBuoc) kq.Loi.Add(ten + ": thiếu " + cot + "."); return double.NaN; }
            if (loi.Length == 0 && !(x >= min && x <= max)) loi = "\"" + s.Trim() + "\" ngoài miền " + V4(min) + " tới " + V4(max) + (dv.Length > 0 ? " " + dv : "");
            if (loi.Length == 0 && nguyen && x != Math.Floor(x)) loi = "\"" + s.Trim() + "\" không phải số nguyên";
            if (loi.Length == 0) return x;
            kq.Loi.Add(ten + ": " + cot + " " + loi + ".");
            return double.NaN;
        }

        static void DocCua(KqTa kq)
        {
            double rongTn = So(kq, "TA_RONGTN"), tay = So(kq, "TA_DTAY");
            List<string> thieuMo = new List<string>(), haiCanh = new List<string>();
            foreach (CuaTa c in kq.He.Cua)
            {
                if (c.Trong()) continue;
                int truoc = kq.Loi.Count;
                CuaSoTa s = new CuaSoTa { Cua = c, Ten = c.Ten.Trim().Length > 0 ? c.Ten.Trim() : "Cửa " + (kq.Cua.Count + 1) };
                string l;
                s.Tang = TangTa.Doc(c.Tang, out l);
                if (l.Length > 0) kq.Loi.Add(s.Ten + ": tầng " + l + ".");
                if (Array.IndexOf(CuaTa.LOAI, c.Loai) < 0) kq.Loi.Add(s.Ten + ": loại cửa \"" + c.Loai + "\" phải là " + string.Join(", ", CuaTa.LOAI) + ".");
                if (c.Mo.Trim().Length > 0 && Array.IndexOf(CuaTa.MO, c.Mo) < 0) kq.Loi.Add(s.Ten + ": chiều mở \"" + c.Mo + "\" phải là Vào hoặc Ra.");
                s.Rong = DocO(kq, c, "rộng", c.Rong, "m", 0.3, 10, true, false); s.Cao = DocO(kq, c, "cao", c.Cao, "m", 0.5, 6, true, false);
                double canh = DocO(kq, c, "số cánh", c.Canh, "", 1, 2, true, true), rc = DocO(kq, c, "rộng cánh lớn", c.RongCanh, "m", 0.3, 10, false, false);
                double sl = DocO(kq, c, "số cửa mỗi tầng", c.Sl, "", 0, 1000, true, true), mo = DocO(kq, c, "số cửa mở", c.SlMo, "", 0, 100000, false, true), sau = DocO(kq, c, "khe nối tiếp", c.KheSau, "m²", 0.0001, 100, false, false);
                if (kq.Loi.Count > truoc) continue;
                s.Canh = (int)canh; s.Sl = (int)sl; s.Mo = double.IsNaN(mo) ? -1 : (int)mo;
                if (s.Sl == 0) continue;
                if (c.Loai == CuaTa.PHU && s.Mo > 0) { kq.Loi.Add(s.Ten + ": số cửa mở của " + CuaTa.PHU.ToLower() + " phải trống hoặc 0, D.11 xét cửa trên lối thoát nạn. Là lối vào thang thì đổi loại cửa."); continue; }
                bool dem = kq.He.Loai == LoaiHe.KhoangDem;                 // khoang đệm: cột này là của một tầng
                int coCua = dem ? s.Sl : s.Tong;
                if (s.Mo > coCua) { kq.Loi.Add(s.Ten + ": số cửa mở " + s.Mo + " lớn hơn số cửa " + coCua + (dem ? " của một tầng" : "") + "."); continue; }
                if (!double.IsNaN(rc) && !(rc <= s.Rong + 1e-9 && rc >= s.Rong / 2 - 1e-9)) { kq.Loi.Add(s.Ten + ": rộng cánh lớn " + V(rc) + " m phải từ nửa bề rộng cửa tới cả bề rộng."); continue; }
                bool tm = c.Loai == CuaTa.THANG_MAY;
                s.RongCanh = s.Canh == 1 || tm ? s.Rong : double.IsNaN(rc) ? s.Rong / 2 : rc;
                if (!tm && s.RongCanh <= tay) { kq.Loi.Add(s.Ten + ": Tay nắm cách mép " + V(tay) + " m phải nhỏ hơn bề rộng cánh " + V(s.RongCanh) + " m."); continue; }
                // D.12 b: cánh lớn đủ lối thoát thì tính một cánh
                bool motCanh = s.Canh == 2 && !tm && !double.IsNaN(rongTn) && s.RongCanh >= rongTn - 1e-9;
                s.SMo = (motCanh ? s.RongCanh : s.Rong) * s.Cao;
                if (s.Canh == 2 && !tm) haiCanh.Add(s.Ten + (motCanh ? ": cánh lớn " + V(s.RongCanh) + " m" : ": cả hai cánh " + V(s.Rong) + " m"));
                Khe(kq, s, tm, thieuMo);
                s.Ae = double.IsNaN(sau) ? s.Khe : Math.Round(CongThucTa.NoiTiep(s.Khe, sau), s.Khe < 0.01 || sau < 0.01 ? 6 : 4);
                if (!double.IsNaN(sau)) s.GhiKhe += "; nối tiếp với " + V4(sau) + " m² ⇒ (1/" + V4(s.Khe) + "² + 1/" + V4(sau) + "²)^(−1/2) = " + V4(s.Ae);
                kq.Cua.Add(s);
            }
            if (kq.Loi.Count > 0) return;
            if (kq.Cua.Count == 0) { kq.Loi.Add("Chưa có cửa: quét mặt bằng hoặc thêm dòng ở bảng cửa."); return; }
            foreach (CuaSoTa s in kq.Cua)
                kq.So.ThemBuoc(N1, "Khe hở một cửa — " + s.Ten, s.Cua.Loai == CuaTa.THANG_MAY ? "Ae = Ae0" : "Ae = Ae0·(chu vi khe / chu vi chuẩn)", "Ae0: khe của cửa chuẩn, m²; Ae0 từ 0,01 m² thì làm tròn 3 số lẻ, nối tiếp 4 số lẻ", s.GhiKhe, V4(s.Ae), "m²", EN + ", Bảng A.3" + (s.Cua.Loai == CuaTa.THANG_MAY ? "" : "; cách nhân chu vi theo " + MAU + " I.4"));
            if (haiCanh.Count > 0)
                kq.So.ThemBuoc(N1, "Diện tích lỗ của cửa hai cánh", "cánh lớn khi đủ rộng cho thoát nạn, không thì cả hai cánh", "", "rộng lối thoát cần: " + (double.IsNaN(rongTn) ? "chưa gõ, tính cả hai cánh" : V(rongTn) + " m"), string.Join("; ", haiCanh.ToArray()), "", D + "D.12 b");
            if (thieuMo.Count > 0) kq.So.GhiChu.Add("Không rõ chiều mở, lấy khe lớn hơn: " + string.Join(", ", thieuMo.ToArray()) + ".");
        }

        static void Khe(KqTa kq, CuaSoTa s, bool tm, List<string> thieuMo)
        {
            if (tm) { s.Khe = So(kq, "TA_KHE_TM"); s.GhiKhe = "cửa thang máy, không đổi theo cỡ"; return; }
            double chuan = s.Canh == 2 ? CongThucTa.CHU_VI_DOI : CongThucTa.CHU_VI_DON, chuVi = CongThucTa.ChuVi(s.Rong, s.Cao, s.Canh), goc;
            if (s.Canh == 2) goc = So(kq, "TA_KHE_DOI");
            else if (s.Cua.Mo.Trim().Length == 0) { goc = Math.Max(So(kq, "TA_KHE_VAO"), So(kq, "TA_KHE_RA")); thieuMo.Add(s.Ten); }
            else goc = So(kq, s.Cua.Mo == CuaTa.MO[0] ? "TA_KHE_VAO" : "TA_KHE_RA");
            s.Khe = goc * chuVi / chuan;
            if (goc >= 0.01) s.Khe = CongThucTa.Tron3(s.Khe);           // cửa kín theo catalogue: tròn 3 số lẻ mất tới một phần ba
            s.GhiKhe = V4(goc) + "·" + V(chuVi) + "/" + V(chuan);
        }

        static void DatTang(KqTa kq)
        {
            List<string> d = kq.Tang;
            foreach (CuaSoTa s in kq.Cua) foreach (string t in s.Tang) if (t.Length > 0 && !d.Contains(t)) d.Add(t);
            double go = So(kq, "TA_TANG");
            int coCua = d.Count, n = double.IsNaN(go) ? Math.Max(1, coCua) : (int)go;
            for (int i = 1; d.Count < n; i++) if (!d.Contains(i.ToString())) d.Add(i.ToString());
            TangTa.Xep(d);
            foreach (IGrouping<string, CuaSoTa> g in kq.Cua.Where(delegate(CuaSoTa s) { return s.Cua.ConSot().Length > 0; }).GroupBy(delegate(CuaSoTa s) { return s.Cua.ConSot(); }))
                kq.So.ThemKiem("Số tầng", "tên mặt bằng đọc được hết", g.Key, false, true, D + "D.11").GhiChu = "Tên mặt bằng còn phần máy chưa hiểu, có thể thiếu tầng, thiếu lưu lượng. Sửa cột Tầng của " + string.Join(", ", g.Select(delegate(CuaSoTa s) { return s.Ten; }).ToArray()) + ". Đã đủ tầng thì gõ thêm chữ tầng, vd \"tầng " + g.First().Cua.Tang + "\".";
            Predicate<string> co = delegate(string t) { return kq.Cua.Exists(delegate(CuaSoTa s) { return s.Tang.Contains(t); }); };
            List<string> khongCua = new List<string>();
            foreach (KeyValuePair<string, List<string>> b in kq.He.BuongKhongCua)
                if (b.Key.Length == 0) khongCua.AddRange(b.Value.FindAll(delegate(string t) { return !co(t); }));
                else if (!b.Value.Exists(co)) kq.So.ThemKiem("Số tầng", "tên mặt bằng đọc được hết", b.Key, false, true, D + "D.11").GhiChu = "Mặt bằng này có buồng của hệ, tên còn phần máy chưa hiểu, và máy không đọc được cửa nào ở đó. Thêm đủ các tầng vào cột Tầng của bảng cửa.";
            if (khongCua.Count > 0)
                kq.So.ThemKiem("Số tầng", "tầng có buồng thì có cửa trong bảng cửa", TangTa.Goi(TangTa.Gon(khongCua)) + " chưa có dòng cửa nào", false, true, D + "D.11").GhiChu = "Buồng của hệ có ở các tầng này, hoặc có ở tầng trên và tầng dưới, nhưng máy không đọc được cửa: khí rò ở đó chưa tính, lưu lượng đang thiếu. Thêm các tầng này vào cột Tầng của bảng cửa.";
            if (coCua > n)
                kq.So.ThemKiem("Số tầng", "ô Số tầng khớp bảng cửa", V(go) + " tầng, bảng cửa có " + coCua, false, true, "").GhiChu = "Trục đứng tính theo số tầng của bảng cửa.";
            if ((kq.He.Loai == LoaiHe.BuongThang || kq.He.Loai == LoaiHe.GiengThang) && n > Math.Max(1, coCua))
                kq.So.ThemKiem("Số tầng", "ô Số tầng khớp bảng cửa", n + " tầng, bảng cửa có " + coCua, false, true, D + "D.11").GhiChu = "Khí rò qua cửa các tầng này chưa tính, lưu lượng đang thiếu: " + TangTa.Gon(d.FindAll(delegate(string t) { return !co(t); })) + ". Thêm vào cột Tầng của bảng cửa.";
            if (kq.He.Loai == LoaiHe.BuKhi && double.IsNaN(go) && Hk.Chon(kq.He.Ts, "TA_BUKIEU") != 1 && kq.Nha != null && TangTa.ThuTu(kq.Nha[0]) < 0)
                kq.So.GhiChu.Add("Nhà có tầng hầm. Phép tính 13 không ghi hệ hút khói ở tầng nào, nên máy coi hệ bù khí này ở tầng 1. Hệ cho tầng hầm thì gõ ô Số tầng trục phục vụ bằng số tầng trục đi qua, kể cả tầng hầm.");
            if ((kq.He.Loai == LoaiHe.KhoangDem || kq.He.Loai == LoaiHe.BuKhi) && So(kq, "TA_NTC") > d.Count)
                kq.So.ThemKiem("Số tầng cấp cùng lúc", "không lớn hơn số tầng phục vụ = " + d.Count, V(So(kq, "TA_NTC")) + " tầng", false, true, "").GhiChu = "Đang tính " + d.Count + " tầng: gõ ô Số tầng trục phục vụ hoặc cột Tầng của bảng cửa.";
        }

        // ----- gộp cửa -----
        static double TongKhe(KqTa kq) { double x = 0; foreach (CuaSoTa s in kq.Cua) x += s.Tong * s.Ae; return x; }
        /// Số tầng được cấp khí cùng lúc của khoang đệm, bù khí.
        public static int SoTangCap(KqTa kq) { return Math.Min((int)So(kq, "TA_NTC"), kq.Tang.Count); }
        static bool CoGoMo(KqTa kq) { return kq.Cua.Exists(delegate(CuaSoTa s) { return s.Mo >= 0; }); }

        /// Đặt số cửa mở của cách A cho buồng thang, giếng thang: hàng gõ theo số gõ, hàng trống máy chọn.
        /// tang: tầng phải có cửa vào đang mở; null = tầng nào cũng được.
        static void DatMo(KqTa kq, string canCu, string tang, Func<CuaSoTa, int> may)
        {
            bool cachB = Hk.Chon(kq.He.Ts, "TA_CACH") == 1;
            if (cachB && kq.Cua.Exists(delegate(CuaSoTa s) { return s.Mo >= 0 && s.Cua.Loai != CuaTa.PHU; }))
                kq.So.GhiChu.Add("Cột Số cửa mở chỉ dùng cho cách A. Cách B luôn mở cửa theo đúng các trường hợp của D.11, số đã gõ không đổi lưu lượng đang dùng.");
            foreach (CuaSoTa s in kq.Cua) if (s.Mo < 0) s.Mo = may(s);
            List<string> dong = new List<string>();
            foreach (CuaSoTa s in kq.Cua) if (s.Cua.Loai == CuaTa.NGOAI && s.Mo == 0) dong.Add(s.Ten);
            bool khong = !kq.Cua.Exists(delegate(CuaSoTa s) { return s.Mo > 0; });
            bool vao = kq.Cua.Exists(delegate(CuaSoTa s) { return s.Mo > 0 && s.Cua.Loai != CuaTa.NGOAI && s.Cua.Loai != CuaTa.PHU && (tang == null || s.Tang.Contains(tang)); });
            if (!vao) dong.Insert(0, "cửa vào ở " + (tang == null ? "mọi tầng" : TangTa.Ten(tang).ToLower()));
            if (!cachB && (khong || dong.Count > 0))
                kq.So.ThemKiem("Cửa mở ở cách A", "cửa vào ở tầng cháy (giếng thang: tầng dừng chính) và cửa ra ngoài trời đều mở", khong ? "không cửa nào mở" : "đang đóng: " + string.Join(", ", dong.ToArray()), false, true, canCu).GhiChu = "Lưu lượng cách A thiếu phần khí qua cửa mở: xoá trống cột Số cửa mở để máy chọn.";
        }

        // Cách A của trục thang: Q = Σ n_mở·v·S + Σ n_đóng·1,5·Ae·0,83·√ΔP
        static void CachA(KqTa kq, string mucMau)
        {
            double v = So(kq, "TA_V"), dp = So(kq, "TA_DP"), k = H("he_so_dong"), c = CongThucTa.C, qMo = 0, ae = 0;
            List<string> a = new List<string>(), b = new List<string>();
            foreach (CuaSoTa s in kq.Cua)
            {
                int dong = s.Tong - s.Mo;
                if (s.Mo > 0) { qMo += s.Mo * v * s.SMo; a.Add(s.Mo + "·" + V(v) + "·" + V4(s.SMo)); }
                if (dong > 0) { ae += dong * s.Ae; b.Add(dong + "·" + V4(s.Ae)); }
            }
            double qDong = CongThucTa.Khe(c, k * ae, dp);
            kq.So.ThemBuoc(N2, "Cách A — khí qua cửa mở", "Q1 = Σ n_mở·v·S", "v: vận tốc qua cửa mở, m/s; S: diện tích lỗ cửa, m²", a.Count == 0 ? "không có cửa mở" : string.Join(" + ", a.ToArray()), V(qMo), "m³/s", MAU + " " + mucMau);
            kq.So.ThemBuoc(N2, "Cách A — khí rò qua cửa đóng", "Q2 = Σ n_đóng·" + V(k) + "·Ae·" + V(c) + "·√ΔP", "ΔP: áp dư khi cửa đóng, Pa", V(k) + "·" + V(c) + "·√" + V(dp) + "·(" + (b.Count == 0 ? "0" : string.Join(" + ", b.ToArray())) + ")", V(qDong), "m³/s", MAU + " " + mucMau + "; " + EN);
            kq.QA = qMo + qDong;
            kq.So.ThemBuoc(N2, "Cách A — lưu lượng", "Q = Q1 + Q2", "", V(qMo) + " + " + V(qDong), V(kq.QA), "m³/s", MAU + " " + mucMau);
        }

        // Cách B: áp dư 20 Pa khi các cửa aMo đang mở, mọi cửa khác đóng.
        static double CachB(KqTa kq, string ten, double sMo, double aeMo, string canCu)
        {
            double pMin = H("dp_min"), c = CongThucTa.C, con = TongKhe(kq) - aeMo, q = CongThucTa.Khe(c, sMo + con, pMin);
            kq.So.ThemBuoc(N2, "Cách B — " + ten, "Q = " + V(c) + "·(S_mở + ΣAe cửa đóng)·√" + V(pMin), "S_mở: tổng diện tích lỗ cửa đang mở, m²", V(c) + "·(" + V4(sMo) + " + " + V4(con) + ")·√" + V(pMin), V(q), "m³/s", canCu + "; công thức " + EN);
            return q;
        }

        /// Một trường hợp mở cửa của D.11 (tang: null = mọi tầng): lỗ mở và khe của từng tầng, cho phép kiểm theo nhiệt độ.
        static void GhiMo(KqTa kq, string ten, string tang, Predicate<CuaSoTa> mo)
        {
            double[] a = new double[kq.Tang.Count];
            foreach (CuaSoTa s in kq.Cua) foreach (string t in s.Tang) a[Math.Max(0, kq.Tang.IndexOf(t))] += s.Sl * (mo(s) && (tang == null || t == tang) ? s.SMo : s.Ae);
            kq.MoCua.Add(new KeyValuePair<string, double[]>(ten, a));
        }

        // ----- từng loại hệ -----
        static void BuongThang(KqTa kq)
        {
            // tầng cháy: gõ, hoặc tầng có cửa vào rộng nhất
            string go = Hk.Chu(kq.He.Ts, "TA_TCHAY"), chay = null, loi;
            double sMax = 0, aeMo = 0;
            List<string> ds = new List<string>();
            foreach (CuaSoTa s in kq.Cua) if (s.Cua.Loai != CuaTa.NGOAI && s.Cua.Loai != CuaTa.PHU) foreach (string t in s.Tang) if (!ds.Contains(t)) ds.Add(t);
            TangTa.Xep(ds);
            if (ds.Count == 0) { kq.Loi.Add("Buồng thang chưa có cửa vào từ các tầng: thêm dòng loại \"" + CuaTa.VAO + "\"."); return; }
            if (go.Length > 0)
            {
                List<string> g = TangTa.Doc(go, out loi);
                if (!ds.Contains(g[0])) { kq.Loi.Add("Tầng cháy \"" + go + "\" không có trong cột Tầng của bảng cửa."); return; }
                ds = g;
            }
            foreach (string t in ds)
            {
                double s1 = 0, a1 = 0;
                foreach (CuaSoTa s in kq.Cua) if (s.Cua.Loai != CuaTa.NGOAI && s.Cua.Loai != CuaTa.PHU && s.Tang.Contains(t)) { s1 += s.Sl * s.SMo; a1 += s.Sl * s.Ae; }
                if (chay == null || s1 - a1 > sMax - aeMo + 1e-9) { chay = t; sMax = s1; aeMo = a1; }   // hai tầng bằng lỗ cửa: cửa kín hơn thì cần nhiều khí hơn
            }
            double sNgoai = 0, aeNgoai = 0;
            foreach (CuaSoTa s in kq.Cua) if (s.Cua.Loai == CuaTa.NGOAI) { sNgoai += s.Tong * s.SMo; aeNgoai += s.Tong * s.Ae; }

            foreach (string t in ds) GhiMo(kq, "cửa " + TangTa.Ten(t).ToLower() + " mở", t, delegate(CuaSoTa s) { return s.Cua.Loai != CuaTa.NGOAI && s.Cua.Loai != CuaTa.PHU; });
            if (sNgoai > 0) GhiMo(kq, "cửa ra ngoài trời mở", null, delegate(CuaSoTa s) { return s.Cua.Loai == CuaTa.NGOAI; });

            bool may = !CoGoMo(kq) && Hk.Chon(kq.He.Ts, "TA_CACH") == 0;
            DatMo(kq, D + "D.11 b", go.Length > 0 ? chay : null, delegate(CuaSoTa s) { return s.Cua.Loai == CuaTa.NGOAI ? s.Tong : s.Cua.Loai != CuaTa.PHU && s.Tang.Contains(chay) ? s.Sl : 0; });
            if (may) kq.So.GhiChu.Add("Cách A, cửa mở do máy chọn: mọi cửa vào ở " + TangTa.Ten(chay).ToLower() + (sNgoai > 0 ? " và cửa ra ngoài trời" : "") + ". Muốn khác thì gõ cột Số cửa mở.");
            CachA(kq, "I.4");
            double q1 = CachB(kq, "trường hợp 1, cửa " + TangTa.Ten(chay).ToLower() + " mở", sMax, aeMo, D + "D.11 b, ý 1"), q2 = 0;
            if (sNgoai > 0) q2 = CachB(kq, "trường hợp 2, cửa ra ngoài trời mở", sNgoai, aeNgoai, D + "D.11 b, ý 2");
            else kq.So.ThemKiem("Cửa ra ngoài trời", "có ít nhất một cửa", "không có trong bảng cửa", false, true, D + "D.11 b, ý 2").GhiChu = "Chưa tính trường hợp 2 của D.11 b: thêm dòng loại \"" + CuaTa.NGOAI + "\" nếu buồng thang có cửa ra ngoài.";
            kq.QB = Math.Max(q1, q2);
            kq.So.ThemBuoc(N2, "Cách B — lưu lượng", "Q = max(Q trường hợp 1; Q trường hợp 2)", "", V(q1) + "; " + (sNgoai > 0 ? V(q2) : "không có"), V(kq.QB), "m³/s", D + "D.11 b");
            kq.QChon = CachChon(kq);
        }

        static void GiengThang(KqTa kq)
        {
            string go = Hk.Chu(kq.He.Ts, "TA_TCHINH"), loi, chinh;
            List<string> g = TangTa.Doc(go, out loi), co = new List<string>();
            foreach (CuaSoTa s in kq.Cua) if (s.Cua.Loai != CuaTa.PHU) foreach (string t in s.Tang) if (!co.Contains(t)) co.Add(t);
            TangTa.Xep(co);
            if (co.Count == 0) { kq.Loi.Add("Giếng thang chưa có cửa tầng: thêm dòng loại \"" + CuaTa.THANG_MAY + "\"."); return; }
            chinh = g[0];
            if (Hk.Tim(kq.He.Ts, "TA_TCHINH").Nguon != NguonSo.Nhap && co.Contains(TangTa.TRET) && chinh != TangTa.TRET)
            {
                chinh = TangTa.TRET;                                    // nhà có trệt thì "1" là lầu 1
                kq.So.GhiChu.Add("Bảng cửa có tầng trệt: máy lấy tầng trệt làm tầng dừng chính. Muốn khác thì gõ ô Tầng dừng chính.");
            }
            if (!co.Contains(chinh))
            {
                if (Hk.Tim(kq.He.Ts, "TA_TCHINH").Nguon == NguonSo.Nhap) { kq.Loi.Add("Tầng dừng chính \"" + go + "\" không có trong cột Tầng của bảng cửa."); return; }
                chinh = co[0];
                kq.So.GhiChu.Add(chinh.Length == 0 ? "Bảng cửa không ghi tầng: máy coi mọi cửa đều ở tầng dừng chính và đang mở. Gõ cột Tầng để tách." : "Bảng cửa không có tầng " + go + ": máy lấy " + TangTa.Ten(chinh).ToLower() + " làm tầng dừng chính.");
            }
            double sMo = 0, aeMo = 0;
            foreach (CuaSoTa s in kq.Cua) if (s.Cua.Loai != CuaTa.PHU && s.Tang.Contains(chinh)) { sMo += s.Sl * s.SMo; aeMo += s.Sl * s.Ae; }
            DatMo(kq, D + "D.11 a", chinh, delegate(CuaSoTa s) { return s.Cua.Loai != CuaTa.PHU && s.Tang.Contains(chinh) ? s.Sl : 0; });
            GhiMo(kq, "cửa " + TangTa.Ten(chinh).ToLower() + " mở", chinh, delegate(CuaSoTa s) { return s.Cua.Loai != CuaTa.PHU; });
            CachA(kq, "I.1");
            kq.QB = CachB(kq, "cửa tầng dừng chính mở, các cửa khác đóng", sMo, aeMo, D + "D.11 a, D.12 c");
            kq.QChon = CachChon(kq);
        }

        static double CachChon(KqTa kq) { return Hk.Chon(kq.He.Ts, "TA_CACH") == 1 ? kq.QB : kq.QA; }
        public static KieuDem Kieu(KqTa kq) { return ThamSoTa.KIEU[Hk.Chon(kq.He.Ts, "TA_KIEU")]; }

        static void KhoangDem(KqTa kq)
        {
            double dp = So(kq, "TA_DP"), pMin = H("dp_min"), v13 = H("v_dem"), c = CongThucTa.C;
            bool doi = Kieu(kq).V13, cachB = Hk.Chon(kq.He.Ts, "TA_CACH") == 1, go = CoGoMo(kq);
            List<string> khoa = new List<string>();
            foreach (CuaSoTa s in kq.Cua) foreach (string t in s.Tang) if (!khoa.Contains(t)) khoa.Add(t);
            TangTa.Xep(khoa);
            foreach (string t in khoa)
            {
                TangDem d = new TangDem(); d.Khoa = t;
                double sMo = 0, aeMo = 0;
                CuaSoTa nhat = null;                                    // cửa mở máy chọn: rộng nhất, bằng nhau thì cửa kín hơn (phần rò còn lại lớn hơn)
                foreach (CuaSoTa s in kq.Cua)
                {
                    if (!s.Tang.Contains(t)) continue;
                    d.Ae += s.Sl * s.Ae;
                    if (go && s.Mo > 0) { sMo += s.Mo * s.SMo; aeMo += s.Mo * s.Ae; }
                    if (s.Cua.ThoatNan && (nhat == null || s.SMo > nhat.SMo + 1e-9 || (s.SMo > nhat.SMo - 1e-9 && s.Ae < nhat.Ae))) nhat = s;
                }
                if (!go && nhat != null) { sMo = nhat.SMo; aeMo = nhat.Ae; }
                d.SMo = sMo; d.AeConLai = d.Ae - aeMo;
                d.QA = CongThucTa.Khe(CongThucTa.C_DEM, d.Ae, dp);
                d.QDong = CongThucTa.Khe(c, d.Ae, dp);
                if (sMo > 0) d.Q13 = v13 * sMo + CongThucTa.Khe(c, d.AeConLai, pMin);
                kq.Dem.Add(d);
            }
            foreach (CuaSoTa s in kq.Cua) s.Mo = go ? Math.Max(0, s.Mo) : 0;
            int n = SoTangCap(kq);                                      // trục chia đều cho n tầng ⇒ mỗi tầng phải đủ như tầng cần nhiều nhất
            Func<TangDem, double> qA = delegate(TangDem d) { return d.QA; }, qB = delegate(TangDem d) { return doi && d.Q13 > d.QDong ? d.Q13 : d.QDong; }, q13 = delegate(TangDem d) { return double.IsNaN(d.Q13) ? 0 : d.Q13; },
                chon = delegate(TangDem d) { return Math.Max(cachB ? d.QDong : d.QA, doi ? q13(d) : 0); };
            kq.QA = n * qA(Lon(kq.Dem, qA));
            kq.QB = n * qB(Lon(kq.Dem, qB));
            if (kq.Dem.Exists(delegate(TangDem d) { return !double.IsNaN(d.Q13); })) kq.Q13 = n * q13(Lon(kq.Dem, q13));
            kq.QChon = n * chon(Lon(kq.Dem, chon));

            TangDem x = Lon(kq.Dem, qA);
            string nhan = n > 1 ? n + "·" : "", o = khoa.Count > 1 ? ", " + TangTa.Ten(x.Khoa).ToLower() : "";
            List<string> so = new List<string>();
            foreach (CuaSoTa s in kq.Cua) if (s.Tang.Contains(x.Khoa)) so.Add(s.Sl + "·" + V4(s.Ae));
            kq.So.ThemBuoc(N2, "Cách A — khí rò qua mọi cửa đóng" + o, "Q = " + (n > 1 ? "số tầng cấp cùng lúc·" : "") + "Σ nᵢ·" + V(CongThucTa.C_DEM) + "·Aeᵢ·√ΔP", "ΔP: áp dư khi cửa đóng, Pa", nhan + V(CongThucTa.C_DEM) + "·√" + V(dp) + "·(" + string.Join(" + ", so.ToArray()) + ")", V(kq.QA), "m³/s", MAU + " I.2, I.3");
            kq.So.ThemBuoc(N2, "Cách B — cửa đóng" + o, "Q = " + V(c) + "·ΣAe·√ΔP", "", V(c) + "·" + V4(x.Ae) + "·√" + V(dp), V(x.QDong), "m³/s", D + "D.11 c; công thức " + EN);
            if (!double.IsNaN(kq.Q13))
            {
                x = Lon(kq.Dem, q13);
                o = khoa.Count > 1 ? ", " + TangTa.Ten(x.Khoa).ToLower() : "";
                kq.So.ThemBuoc(N2, "Cửa mở, " + V(v13) + " m/s qua lỗ cửa" + o, "Q = " + V(v13) + "·S_mở + " + V(c) + "·ΣAe còn lại·√" + V(pMin), "S_mở: " + (go ? "các cửa gõ là đang mở" : "cửa rộng nhất, máy chọn") + ", m²",
                    V(v13) + "·" + V4(x.SMo) + " + " + V(c) + "·" + V4(x.AeConLai) + "·√" + V(pMin), V(x.Q13), "m³/s", D + "D.11, đoạn sau điểm c" + (doi ? "" : "; loại khoang đệm này không bị đòi, chỉ để tham khảo"));
            }
            kq.So.ThemBuoc(N2, "Cách B — lưu lượng", (n > 1 ? "Q = số tầng cấp cùng lúc·" : "Q = ") + (doi ? "max(Q cửa đóng; Q theo " + V(v13) + " m/s)" : "Q cửa đóng"), n > 1 ? "lấy tầng cần nhiều nhất vì trục chia đều" : "", nhan + V(kq.QB / n), V(kq.QB), "m³/s", D + "D.11");
            if (doi && kq.QChon > (cachB ? 0 : kq.QA) + 1e-9 && !cachB)
                kq.So.GhiChu.Add("Cách A chỉ ra " + V(kq.QA) + " m³/s, chưa đủ " + V(v13) + " m/s qua cửa mở mà D.11 đòi: lưu lượng dùng để chọn quạt nâng lên " + V(kq.QChon) + " m³/s.");
            if (doi && double.IsNaN(kq.Q13))
                kq.So.ThemKiem("Vận tốc qua cửa mở", "v ≥ " + V(v13) + " m/s", go ? "cột Số cửa mở đều là 0" : "không có cửa đi trong bảng cửa", false, true, D + "D.11").GhiChu = "Thêm cửa vào khoang đệm để kiểm.";
        }
        static TangDem Lon(List<TangDem> ds, Func<TangDem, double> q) { TangDem k = ds[0]; foreach (TangDem d in ds) if (q(d) > q(k) + 1e-12) k = d; return k; }

        static void BuKhi(KqTa kq)
        {
            if (kq.He.Lech13.Length > 0) kq.So.ThemKiem("Lưu lượng khói hút khớp phép tính 13", "đúng số đang có của hệ " + kq.He.He13, kq.He.Lech13, false, true, D + "D.14.5").GhiChu = "Số đang dùng lấy từ trước: bấm Lấy từ hút khói, hoặc gõ lại lưu lượng.";
            double lk = So(kq, "TA_LH"), tk = So(kq, "TA_TK"), ta = So(kq, "TA_TKK"), tl = So(kq, "TA_TILE"), rk = CongThucTa.Ro(tk), ra = CongThucTa.Ro(ta), vMax = H("v_bu");
            kq.Gk = lk * rk; kq.La = tl / 100 * kq.Gk / ra;
            kq.So.ThemBuoc(N2, "Khối lượng riêng của khói, của không khí", "ρ = 353/(273 + t)", "t: °C", "353/(273 + " + V(tk) + "); 353/(273 + " + V(ta) + ")", "khói " + SoVn.VietGon(rk, 5) + "; không khí " + SoVn.VietGon(ra, 5), "kg/m³", "khí lý tưởng ở áp suất khí quyển");
            kq.So.ThemBuoc(N2, "Khối lượng khói hút", "Gk = Lk·ρk", "Lk: lưu lượng khói hút, m³/h", V(lk) + "·" + SoVn.VietGon(rk, 5), SoVn.Viet(kq.Gk, 1), "kg/h", D + "D.14.5");
            kq.So.ThemBuoc(N2, "Không khí bù", "La = tỉ lệ·Gk/ρa", "", V(tl / 100) + "·" + SoVn.Viet(kq.Gk, 1) + "/" + SoVn.VietGon(ra, 5), SoVn.Viet(kq.La, 1), "m³/h", D + "D.1.6, D.14.5; tỉ lệ: " + (Hk.Tam(kq.He.Ts, "TA_TILE") ? QU : "theo số nhập"));
            kq.ALo = CongThucTa.LenTren(kq.La / (3600 * vMax), 3);
            kq.So.ThemBuoc(N2, "Diện tích lỗ nếu bù tự nhiên", "A = La/(3.600·" + V(vMax) + ")", "diện tích thông khí, nằm dưới lớp khói", SoVn.Viet(kq.La, 1) + "/(3.600·" + V(vMax) + ")", V(kq.ALo), "m²", D + "D.14.5 a");
            kq.QChon = kq.QA = kq.QB = kq.La / 3600;
            kq.CoQuat = Hk.Chon(kq.He.Ts, "TA_BUKIEU") != 1;
            if (kq.CoQuat) return;
            double a = So(kq, "TA_ALO");
            bool nguoi = Hk.Chon(kq.He.Ts, "TA_NGUOI") == 0;
            PhepKiem k;
            if (!nguoi)
            {
                k = kq.So.ThemKiem("Vận tốc qua lỗ bù", "không áp dụng " + V(vMax) + " m/s: người không thoát qua lỗ", double.IsNaN(a) ? "chưa nhập diện tích" : V(Math.Round(kq.La / 3600 / a, 2)) + " m/s", true, true, D + "D.14.5 a");
                k.Muc = MucDat.ThongTin; return;
            }
            if (double.IsNaN(a)) { k = kq.So.ThemKiem("Diện tích lỗ bù", "A ≥ " + V(kq.ALo) + " m²", "chưa nhập", true, true, D + "D.14.5 a"); k.Muc = MucDat.ThongTin; k.GhiChu = "Chọn lỗ có diện tích thông khí từ " + V(kq.ALo) + " m²."; return; }
            double v = CongThucTa.Hien(kq.La / 3600 / a, vMax, false, 2);
            kq.So.ThemKiem("Vận tốc qua lỗ bù", "v ≤ " + V(vMax) + " m/s", V(v) + " m/s", v <= vMax + 1e-9, false, D + "D.14.5 a");
        }

        // ----- sau khi có lưu lượng -----
        static void Quat(KqTa kq)
        {
            double du = So(kq, "TA_DUPHONG"), ro = So(kq, "TA_RO"), go = So(kq, "TA_Q");
            kq.QTinh = kq.QChon * (1 + (du + ro) / 100);
            double can = CongThucTa.LenTren(kq.QTinh * 3600, 0);
            kq.QQuat = double.IsNaN(go) ? can : go;
            kq.QVung = kq.QQuat / 3600 / (1 + ro / 100);
            kq.So.ThemBuoc(N2, "Lưu lượng quạt", "Q quạt = Q·(1 + dự phòng + rò ống)·3.600", "Q: " + (kq.He.Loai == LoaiHe.BuKhi ? "lưu lượng bù, m³/s" : "cách đang chọn, m³/s"), SoVn.VietGon(kq.QChon, 5) + "·(1 + " + V(du / 100) + " + " + V(ro / 100) + ")·3.600", V(can), "m³/h", EN + ", 15.2.12 (rò ống); làm tròn lên 1 m³/h");
            if (double.IsNaN(go)) return;
            kq.So.ThemBuoc(N2, "Lưu lượng quạt do người dùng nhập", "", "", "số tính: " + V(can) + " m³/h", V(go), "m³/h", "người dùng nhập");
            kq.So.ThemKiem("Lưu lượng quạt", "Q đang dùng ≥ Q tính = " + V(can) + " m³/h", V(go) + " m³/h", go >= can - 1e-9, false, kq.He.Loai == LoaiHe.BuKhi ? D + "D.14.5" : D + "D.11");
        }

        static string OTang(List<TangDem> ds) { return ds[0].Khoa.Length == 0 ? "" : " ở tầng " + TangTa.Gon(ds.ConvertAll<string>(delegate(TangDem d) { return d.Khoa; })); }
        /// "37,8 tới 50 Pa"; hai số như nhau thì một số.
        static string GhiAp(double thap, double cao, double pMin, double pMax)
        {
            string s1 = V(CongThucTa.Hien(thap, pMin, true, 1)), s2 = V(CongThucTa.Hien(cao, pMax, false, 1));
            return cao - thap < 0.05 ? cao > pMax ? s2 : s1 : s1 + " tới " + s2;
        }

        static void VanXa(KqTa kq)
        {
            double pMin = H("dp_min"), pMax = H("dp_max"), dp = So(kq, "TA_DP"), av = So(kq, "TA_AVAN");
            bool dem = kq.He.Loai == LoaiHe.KhoangDem, cachB = Hk.Chon(kq.He.Ts, "TA_CACH") == 1;
            if (dem || !cachB) kq.So.ThemKiem("Áp dư tính toán khi cửa đóng", V(pMin) + " ≤ ΔP ≤ " + V(pMax) + " Pa", V(dp) + " Pa", dp >= pMin - 1e-9 && dp <= pMax + 1e-9, false, D + "D.11, D.12 a");
            if (!dem)
            {
                // áp dư thật khi cửa mở, trường hợp xấu nhất của cách B: P = (Q/(C·ΣA))², tương đương so Q với QB
                double a = kq.QB / (CongThucTa.C * Can(pMin));
                kq.PMo = CongThucTa.ApDu(kq.QVung, a);
                string pIn = V(CongThucTa.Hien(kq.PMo, pMin, true, 1));
                kq.So.ThemBuoc(N3, "Áp dư còn lại khi cửa mở", "P = [Q/(" + V(CongThucTa.C) + "·ΣA)]²", "Q: lưu lượng tới vùng, đã trừ rò ống, m³/s; ΣA: lỗ cửa mở + khe cửa đóng ở trường hợp xấu nhất của cách B, m²", "[" + V(kq.QVung) + "/(" + V(CongThucTa.C) + "·" + V4(a) + ")]²", pIn, "Pa", D + "D.11; công thức " + EN);
                PhepKiem m = kq.So.ThemKiem("Áp dư khi cửa mở", "P ≥ " + V(pMin) + " Pa", pIn + " Pa", kq.PMo >= pMin - 1e-9, true, D + (kq.He.Loai == LoaiHe.BuongThang ? "D.11 b" : "D.11 a"));
                double pTren = CongThucTa.ApDu(kq.QVung, a + (double.IsNaN(av) ? 0 : av));   // van chọn cũng mở khi áp lên cao
                if (pTren > pMax + 1e-9) kq.So.ThemKiem("Áp dư khi cửa mở, cận trên", "P ≤ " + V(pMax) + " Pa", V(CongThucTa.Hien(pTren, pMax, false, 1)) + " Pa", false, true, D + "D.12 a").GhiChu = "Quạt lớn hơn mức cần khi cửa mở: soát " + (cachB ? "ô Lưu lượng quạt gõ đè, ô Dự phòng" : "cột Số cửa mở, ô Lưu lượng quạt gõ đè") + ", hoặc chọn van xả áp.";
                if (m.Muc != MucDat.Dat) m.GhiChu = cachB ? "Lưu lượng quạt gõ tay nhỏ hơn mức giữ " + V(pMin) + " Pa: tới vùng cần " + V(kq.QB) + " m³/s." : "Cách A giữ vận tốc qua cửa, không giữ áp. Theo sát chữ D.11 thì chọn cách B: " + V(kq.QB) + " m³/s.";
            }
            else if (Kieu(kq).V13 && !double.IsNaN(kq.Q13))
            {
                double v13 = H("v_dem");
                TangDem x = null; double vx = 0;
                int n = SoTangCap(kq);
                foreach (TangDem d in kq.Dem)
                {
                    if (double.IsNaN(d.Q13)) continue;
                    double v = (kq.QVung / n - CongThucTa.Khe(CongThucTa.C, d.AeConLai, pMin)) / d.SMo;
                    if (x == null || v < vx) { x = d; vx = v; }
                }
                kq.VMo = vx;
                string vIn = V(CongThucTa.Hien(vx, v13, true, 2));
                kq.So.ThemBuoc(N3, "Vận tốc qua lỗ cửa mở", "v = (Q − " + V(CongThucTa.C) + "·ΣAe còn lại·√" + V(pMin) + ")/S_mở", "Q: lưu lượng tới một tầng, đã trừ rò ống, m³/s", "(" + V(kq.QVung / n) + " − " + V(CongThucTa.C) + "·" + V4(x.AeConLai) + "·√" + V(pMin) + ")/" + V4(x.SMo), vIn, "m/s", D + "D.11");
                kq.So.ThemKiem("Vận tốc qua cửa mở", "v ≥ " + V(v13) + " m/s", vIn + " m/s", kq.VMo >= v13 - 1e-9, false, D + "D.11, đoạn sau điểm c").GhiChu = "Chưa kể tác động của hệ hút khói chạy đồng thời.";
            }

            // mọi cửa đóng, xét từng tầng khoang đệm. Áp cao nhất: ống không rò, cả lưu lượng quạt tới vùng; áp thấp nhất: ống rò đúng mức dự tính, van mở hết
            double chia = dem ? SoTangCap(kq) : 1, q = kq.QQuat / 3600 / chia, qThap = kq.QVung / chia;
            List<TangDem> vung = dem ? kq.Dem : new List<TangDem> { new TangDem { Ae = TongKhe(kq) } }, vuot = new List<TangDem>(), tut = new List<TangDem>(), hut = new List<TangDem>();
            TangDem kin = vung[0];
            BangKq bang = new BangKq { Ten = "TỪNG TẦNG — " + kq.Ten(), Cot = new string[] { "Tầng", "ΣAe (m²)", "Cách A (m³/s)", "Cửa đóng, cách B (m³/s)", "S mở (m²)", "Theo " + V(H("v_dem")) + " m/s (m³/s)", "Van xả áp cần (m²)", "Áp khi mọi cửa đóng (Pa)" } };
            kq.AVan = 0; kq.PDong = double.MinValue; kq.PDongThap = double.MaxValue;
            for (int i = vung.Count - 1; i >= 0; i--)
            {
                TangDem d = vung[i];
                d.AVan = CongThucTa.LenTren(CongThucTa.VanXa(q, d.Ae, pMax), 3);
                double chon = double.IsNaN(av) ? d.AVan : av, cao = CongThucTa.ApDu(q, d.Ae + chon), thap = CongThucTa.ApDu(qThap, d.Ae + chon);
                if (cao > pMax + 1e-9) vuot.Insert(0, d);
                if (thap < pMin - 1e-9) (chon > d.AVan ? tut : hut).Insert(0, d);
                if (d.Ae < kin.Ae) kin = d;
                kq.AVan = Math.Max(kq.AVan, d.AVan); kq.PDong = Math.Max(kq.PDong, cao); kq.PDongThap = Math.Min(kq.PDongThap, thap);
                bang.Them(MucDat.ThongTin, TangTa.Ten(d.Khoa), V4(d.Ae), V(d.QA), V(d.QDong), V4(d.SMo), V(d.Q13), d.AVan > 0 ? V(d.AVan) : "không cần", GhiAp(thap, cao, pMin, pMax));
            }
            if (dem && vung.Count > 1) kq.So.Bang.Add(bang);
            string c = V(CongThucTa.C), can = kq.GhiVan();
            kq.So.ThemBuoc(N3, "Van xả áp" + (dem ? " của một khoang đệm" + (vung.Count > 1 ? ", " + TangTa.Ten(kin.Khoa).ToLower() : "") : ""), "Av = (Q − " + c + "·ΣAe·√" + V(pMax) + ")/(" + c + "·√" + V(pMax) + ")", "Q: cả lưu lượng quạt, m³/s (coi ống không rò); ΣAe: khe khi mọi cửa đóng, m²",
                "(" + V(q) + " − " + c + "·" + V4(kin.Ae) + "·√" + V(pMax) + ")/(" + c + "·√" + V(pMax) + ")", (kin.AVan > 0 ? V(kin.AVan) : "0 (không cần van)") + (can.Contains(";") ? " m²; từng tầng: " + can : ""), can.Contains(";") ? "" : "m²", D + "D.12 a, d; công thức " + EN);
            PhepKiem k;
            bool deXuat = double.IsNaN(av) && kq.AVan > 0;
            if (deXuat)
            {
                kq.PDong = pMax;                                        // van đề xuất giữ đúng mức này
                k = kq.So.ThemKiem("Van xả áp", "Av ≥ " + KqTa.VanM2(can) + (can.Contains(";") ? " (ở " + V(pMax) + " Pa)" : " ở " + V(pMax) + " Pa"), "đề xuất, chưa chọn van", true, true, D + "D.12 a, d");
                k.Muc = MucDat.ThongTin; k.GhiChu = "Không có van thì áp dư khi mọi cửa đóng vượt " + V(pMax) + " Pa. Khi cửa mở, máy tính với van đã khép: chọn van tự khép khi áp tụt (đối trọng, lò xo).";
            }
            if (!deXuat || hut.Count > 0)
            {
                k = kq.So.ThemKiem("Áp dư khi mọi cửa đóng", V(pMin) + " ≤ P ≤ " + V(pMax) + " Pa", GhiAp(kq.PDongThap, kq.PDong, pMin, pMax) + " Pa" + (deXuat ? " với van đề xuất" : double.IsNaN(av) ? "" : " với van " + V4(av) + " m²"),
                    vuot.Count + hut.Count + tut.Count == 0, vuot.Count + hut.Count == 0, D + "D.11, D.12 a");
                List<string> ghi = new List<string>();
                if (vuot.Count > 0) ghi.Add("Vượt " + V(pMax) + " Pa" + OTang(vuot) + ": cần van " + KqTa.VanM2(KqTa.GhiVan(vuot)) + ".");
                if (tut.Count > 0) ghi.Add("Dưới " + V(pMin) + " Pa" + OTang(tut) + " khi van mở hết. Van lớn quá: " + (tut.Exists(delegate(TangDem d) { return d.AVan > 0; }) ? "cần " + KqTa.VanM2(KqTa.GhiVan(tut)) + ". Chọn van tự khép khi áp tụt (đối trọng, lò xo), hoặc chọn cỡ nhỏ hơn" : "không cần van. Chọn van tự khép khi áp tụt (đối trọng, lò xo), hoặc không lắp van") + (dem ? " cho tầng đó." : "."));
                if (hut.Count > 0) ghi.Add("Dưới " + V(pMin) + " Pa" + OTang(hut) + " dù van không lớn hơn mức cần: tăng lưu lượng quạt, giảm rò ống, hoặc dùng cửa kín hơn.");
                k.GhiChu = string.Join(" ", ghi.ToArray());
            }
            if (kq.He.Loai == LoaiHe.GiengThang) return;                // cửa thang máy không phải lối thoát nạn
            k = kq.So.ThemKiem("Áp dư trên cửa thoát nạn khi hút khói chạy đồng thời", "≤ " + V(pMax) + " Pa", "kỹ sư kiểm", true, true, D + "D.12 d");
            k.Muc = MucDat.ThongTin; k.GhiChu = "Áp dư ở trên phải cộng thêm độ âm của hành lang đang hút khói; máy chưa tính phần này.";
        }

        static void LucMo(KqTa kq)
        {
            double p = H("dp_max"), max = H("luc_max"), d = So(kq, "TA_DTAY"), fdc = So(kq, "TA_FDC"), f0 = 0;
            CuaSoTa x = null;
            foreach (CuaSoTa s in kq.Cua)
            {
                if (s.Cua.Loai == CuaTa.THANG_MAY || s.Cua.Mo == CuaTa.MO[1]) continue;     // mở ra khỏi vùng tăng áp thì áp dư đẩy giúp
                double f = CongThucTa.LucMo(0, p, s.RongCanh, s.Cao, d);
                if (x == null || f > f0) { x = s; f0 = f; }
            }
            if (x == null) return;
            double tong = CongThucTa.LenTren(f0 + (double.IsNaN(fdc) ? 0 : fdc), 1);
            kq.So.ThemBuoc(N3, "Lực mở cửa — " + x.Ten, "F = Fdc + ΔP·D·W/[2·(W − d)]", "D = W·cao: diện tích cánh, m²; W: rộng cánh; d: tay nắm cách mép, m; ΔP = " + V(p) + " Pa",
                (double.IsNaN(fdc) ? "" : V(fdc) + " + ") + V(p) + "·" + V4(x.RongCanh * x.Cao) + "·" + V(x.RongCanh) + "/[2·(" + V(x.RongCanh) + " − " + V(d) + ")]", V(tong), "N", EN + ", công thức A.26");
            PhepKiem k = kq.So.ThemKiem("Lực mở cửa", "F ≤ " + V(max) + " N", V(tong) + " N" + (double.IsNaN(fdc) ? ", chưa kể tay co" : ""), tong <= max + 1e-9, true, D + "D.1.6 (định tính); " + max + " N: " + EN);
            if (double.IsNaN(fdc) && tong <= max) { k.Muc = MucDat.ThongTin; k.GhiChu = "Tay co thuỷ lực được tới " + V(Math.Floor((max - tong) * 10) / 10) + " N."; }
        }

        static void NhietDo(KqTa kq)
        {
            double tn = So(kq, "TA_TNGOAI"), tt = So(kq, "TA_TTRONG");
            if (double.IsNaN(tn) || double.IsNaN(tt))
            {
                kq.So.GhiChu.Add("Không xét chênh áp theo tầng do nhiệt độ" + (double.IsNaN(tn) && double.IsNaN(tt) ? ": chưa gõ nhiệt độ." : ": mới gõ một trong hai nhiệt độ."));
                return;
            }
            double h = So(kq, "TA_HT"), pMin = H("dp_min"), pMax = H("dp_max"), g1 = (CongThucTa.Ro(tn) - CongThucTa.Ro(tt)) * CongThucTa.G;
            int n = kq.Tang.Count;
            double lech = Math.Abs(g1) * h * (n - 1) / 2;               // từ giữa trục tới hai đầu, Pa
            Func<double, string> hien = delegate(double p) { return V(CongThucTa.Hien(p, p < (pMin + pMax) / 2 ? pMin : pMax, p < (pMin + pMax) / 2, 1)); };
            Func<double, MucDat> muc = delegate(double p) { return p >= pMin - 1e-9 && p <= pMax + 1e-9 ? MucDat.Dat : MucDat.CanhBao; };
            kq.So.ThemBuoc(N3, "Chênh áp do nhiệt độ trên một mét cao", "Δp = (ρn − ρt)·g", "ρ = 353/(273 + t), kg/m³; g = " + V(CongThucTa.G) + " m/s²", "(" + SoVn.VietGon(CongThucTa.Ro(tn), 5) + " − " + SoVn.VietGon(CongThucTa.Ro(tt), 5) + ")·" + V(CongThucTa.G), V(g1), "Pa/m", "vật lý; khi cửa đóng, đặt áp dư ở giữa chiều cao trục là " + QU);
            if (Hk.Chon(kq.He.Ts, "TA_CACH") == 0)
            {
                double dp = So(kq, "TA_DP");
                kq.PMin = dp - lech; kq.PMax = dp + lech;
                BangKq a = new BangKq { Ten = "ÁP DƯ TỪNG TẦNG KHI CỬA ĐÓNG — " + kq.Ten(), Cot = new string[] { "Tầng", "Cao so với giữa trục (m)", "Áp dư (Pa)" } };
                for (int i = n - 1; i >= 0; i--) { double z = (i - (n - 1) / 2.0) * h, p = dp + g1 * z; a.Them(muc(p), TangTa.Ten(kq.Tang[i]), V(z), hien(p)); }
                kq.So.Bang.Add(a);
                kq.So.ThemKiem("Áp dư các tầng khi xét nhiệt độ", V(pMin) + " tới " + V(pMax) + " Pa", hien(kq.PMin) + " tới " + hien(kq.PMax) + " Pa", kq.PMin >= pMin - 1e-9 && kq.PMax <= pMax + 1e-9, true, D + "D.12 a").GhiChu = "Ngoài khoảng thì chia trục thành nhiều vùng cấp hoặc cấp nhiều điểm có van chỉnh.";
            }
            // Cửa mở: phần lớn khí ra ở một tầng, đặt áp ở giữa trục thì tầng xa cửa đó bị tính cao hơn thật ⇒ giải cân bằng từng tầng, lấy trường hợp có tầng thấp nhất.
            KeyValuePair<string, double[]> xau = kq.MoCua[0];
            double p1 = 0, thapMo = double.MaxValue;
            foreach (KeyValuePair<string, double[]> m in kq.MoCua)
            {
                double p0 = CongThucTa.CanBang(kq.QVung, m.Value, g1 * h), x = p0 + Math.Min(0, g1 * h * (n - 1));
                if (x < thapMo - 1e-9) { thapMo = x; p1 = p0; xau = m; }
            }
            BangKq b = new BangKq { Ten = "ÁP DƯ TỪNG TẦNG KHI " + xau.Key.ToUpper() + " — " + kq.Ten(), Cot = new string[] { "Tầng", "Cao so với tầng dưới cùng (m)", "Lỗ mở và khe (m²)", "Áp dư (Pa)" } };
            for (int i = n - 1; i >= 0; i--) { double p = p1 + g1 * h * i; b.Them(muc(p), TangTa.Ten(kq.Tang[i]), V(h * i), V4(xau.Value[i]), hien(p)); }
            kq.So.Bang.Add(b);
            string oThap = TangTa.Ten(kq.Tang[g1 < 0 ? n - 1 : 0]).ToLower();
            kq.So.ThemBuoc(N3, "Áp dư từng tầng khi " + xau.Key + ", xét nhiệt độ", V(CongThucTa.C) + "·Σ Aᵢ·√Pᵢ = Q; Pᵢ = P₁ + Δp·zᵢ", "Q: lưu lượng tới vùng, m³/s; Aᵢ: lỗ mở và khe của tầng i, m²; P₁: áp dư tầng dưới cùng; zᵢ: cao so với tầng dưới cùng, m. Giải lặp; Aᵢ, Pᵢ ghi ở bảng áp dư từng tầng, cộng lại phải ra Q",
                "Q = " + V(kq.QVung) + "; Δp = " + V(g1), oThap + " thấp nhất: " + hien(thapMo), "Pa", "cân bằng lưu lượng; công thức " + EN);
            kq.So.ThemKiem("Áp dư các tầng khi cửa mở, xét nhiệt độ", "P ≥ " + V(pMin) + " Pa", "thấp nhất " + hien(thapMo) + " Pa ở " + oThap + ", khi " + xau.Key, thapMo >= pMin - 1e-9, true, D + (kq.He.Loai == LoaiHe.BuongThang ? "D.11 b" : "D.11 a")).GhiChu = "Dưới " + V(pMin) + " Pa thì tăng ô Dự phòng, hoặc chia trục thành nhiều vùng cấp.";
            double thap = kq.PDongThap - lech, cao = kq.PDong + lech;   // khi mọi cửa đóng quạt đẩy áp lên PDong, cao hơn áp thiết kế; ống rò đủ mức dự tính thì còn PDongThap
            kq.So.ThemKiem("Áp dư các tầng khi mọi cửa đóng, xét nhiệt độ", V(pMin) + " tới " + V(pMax) + " Pa", hien(thap) + " tới " + hien(cao) + " Pa", thap >= pMin - 1e-9 && cao <= pMax + 1e-9, true, D + "D.12 a").GhiChu = "Giữa trục " + GhiAp(kq.PDongThap, kq.PDong, pMin, pMax) + " Pa." + (cao > pMax + 1e-9 ? " Vượt " + V(pMax) + " Pa: chọn van xả áp lớn hơn để giữa trục còn khoảng " + V(Math.Max(pMin, pMax - lech)) + " Pa, hoặc chia trục thành nhiều vùng cấp." : "")
                + (thap < pMin - 1e-9 ? " Dưới " + V(pMin) + " Pa: chọn van tự khép khi áp tụt hoặc van nhỏ hơn, tăng lưu lượng quạt, hoặc chia trục thành nhiều vùng cấp." : "");
        }

        // Yêu cầu vị trí, cấp chịu lửa: máy không thấy trên bản vẽ nên chỉ nêu, có số gõ mới kết luận.
        static void ViTri(KqTa kq)
        {
            double xa = H("cach_xa"), kc = So(kq, "TA_KCLAY");
            if (kq.CoQuat) Nhac(kq, "Cửa lấy gió cách cửa xả khói", "≥ " + V(xa) + " m", kc, kc >= xa - 1e-9, D + "D.13 c");
            if (kq.He.Loai == LoaiHe.BuKhi)
            {
                double yk = So(kq, "TA_YK"), lo = So(kq, "TA_YLO"), hut = So(kq, "TA_YHUT"), dung = H("cach_dung"), cach = hut - lo;
                PhepKiem m = Nhac(kq, "Mép trên lỗ, miệng bù nằm dưới lớp khói", double.IsNaN(yk) ? "≤ cao mép dưới lớp khói" : "≤ " + V(yk) + " m", double.IsNaN(yk) ? double.NaN : lo, lo <= yk + 1e-9, D + "D.10 i, D.14.5 a");
                if (!kq.CoQuat && m.Muc == MucDat.KhongDat) { m.Muc = MucDat.CanhBao; m.GhiChu = "Ô Diện tích thông khí chỉ được kể phần lỗ nằm dưới lớp khói."; }
                Nhac(kq, "Miệng bù cách miệng hút khói theo phương đứng", "≥ " + V(dung) + " m", cach, cach >= dung - 1e-9, D + "D.13 f");
            }
            if (!kq.CoQuat) return;
            KieuDem k = kq.He.Loai == LoaiHe.KhoangDem ? Kieu(kq) : null;
            string ong = EiOng(kq) + (k != null && k.EiOng == "ei_ong_ccc" ? "" : " trong khoang cháy phục vụ" + (kq.He.Loai == LoaiHe.BuKhi ? " (gara kín EI " + V(H("ei_ong_n")) + ")" : "") + ", EI " + V(H("ei_ong_ngoai")) + " khi nằm ngoài");
            PhepKiem p = kq.So.ThemKiem("Giới hạn chịu lửa của ống, kênh cấp khí", ong + "; độ kín cấp B", "kỹ sư kiểm", true, true, D + "D.13 b");
            p.Muc = MucDat.ThongTin; p.GhiChu = "Ống nằm trong giếng kỹ thuật ngăn cháy tương đương thì không yêu cầu.";
            if (k == null && kq.He.Loai != LoaiHe.BuKhi) return;
            p = kq.So.ThemKiem("Van ngăn cháy thường đóng trên nhánh", "EI " + V(H(k == null ? "ei_van_khac" : k.EiVan)), "kỹ sư kiểm", true, true, D + "D.13 d, e");
            p.Muc = MucDat.ThongTin; if (k != null) p.GhiChu = "Hệ chỉ phục vụ một khoang đệm thì không cần van.";
        }
        /// Cấp chịu lửa tối thiểu của ống trong khoang cháy phục vụ, D.13 b.
        public static string EiOng(KqTa kq) { return "EI " + V(H(kq.He.Loai == LoaiHe.KhoangDem ? Kieu(kq).EiOng : "ei_ong_trong")); }
        static PhepKiem Nhac(KqTa kq, string ten, string dieuKien, double x, bool dat, string canCu)
        {
            PhepKiem k = kq.So.ThemKiem(ten, dieuKien, double.IsNaN(x) ? "chưa nhập" : V(x) + " m", dat, false, canCu);
            if (double.IsNaN(x)) { k.Muc = MucDat.ThongTin; k.GhiChu = "Kỹ sư kiểm trên bản vẽ."; }
            return k;
        }

        /// Kết luận của hệ; chưa phép kiểm nào có số ⇒ ThongTin, không ghi ĐẠT.
        public static MucDat KetLuan(KqTa kq) { return kq.So.Kiem.Exists(delegate(PhepKiem p) { return p.Muc != MucDat.ThongTin; }) ? kq.So.KetLuan() : MucDat.ThongTin; }

        /// Bảng cửa và bảng kết quả của hệ, đặt trước các bảng chi tiết.
        static void KetQua(KqTa kq)
        {
            bool bu = kq.He.Loai == LoaiHe.BuKhi;
            int cho = 0;
            if (!bu)
            {
                BangKq c = new BangKq { Ten = "CỬA — " + kq.Ten(), Cot = new string[] { "Cửa", "Loại", "Tầng", "Rộng x cao (m)", "Số cánh", "Mở", "Số cửa", kq.He.Loai == LoaiHe.KhoangDem ? "Đang mở (số gõ)" : "Đang mở (cách A)", "S lỗ (m²)", "Ae (m²)" } };
                foreach (CuaSoTa s in kq.Cua)
                    c.Them(MucDat.ThongTin, s.Ten, s.Cua.Loai, s.Cua.Tang.Trim().Length == 0 ? "—" : s.Cua.Tang.Trim(), V(s.Rong) + " x " + V(s.Cao), s.Canh.ToString(), s.Cua.Mo.Trim().Length == 0 ? "—" : s.Cua.Mo, V(s.Tong), V(s.Mo), V4(s.SMo), V4(s.Ae));
                kq.So.Bang.Insert(cho++, c);
            }
            BangKq b = new BangKq { Ten = "KẾT QUẢ — " + kq.Ten(), Cot = new string[] { "Đại lượng", "Giá trị", "Đơn vị", "Ghi chú" } };
            int cach = bu ? -1 : Hk.Chon(kq.He.Ts, "TA_CACH");
            if (bu)
            {
                b.Them(MucDat.ThongTin, "Khối lượng khói hút", SoVn.Viet(kq.Gk, 1), "kg/h", "");
                b.Them(MucDat.ThongTin, "Không khí bù", SoVn.Viet(kq.La, 1), "m³/h", "");
                b.Them(MucDat.ThongTin, "Diện tích lỗ nếu bù tự nhiên", V(kq.ALo), "m²", "v ≤ " + V(H("v_bu")) + " m/s, D.14.5 a");
            }
            else
            {
                b.Them(MucDat.ThongTin, "Lưu lượng cách A", V(kq.QA), "m³/s", (cach == 0 ? "đang chọn; " : "") + "vận tốc + khe hở, bảng tính mẫu");
                b.Them(MucDat.ThongTin, "Lưu lượng cách B", V(kq.QB), "m³/s", (cach == 1 ? "đang chọn; " : "") + "theo chữ D.11");
                if (!double.IsNaN(kq.Q13)) b.Them(MucDat.ThongTin, "Lưu lượng theo 1,3 m/s qua cửa mở", V(kq.Q13), "m³/s", Kieu(kq).V13 ? "D.11 đòi: Q dùng không nhỏ hơn" : "D.11 không đòi, tham khảo");
            }
            if (kq.CoQuat)
            {
                b.Them(MucDat.ThongTin, "Lưu lượng quạt", V(kq.QQuat), "m³/h", double.IsNaN(So(kq, "TA_Q")) ? "đã cộng dự phòng, rò ống" : "người dùng nhập");
                b.Them(MucDat.ThongTin, "Cột áp quạt", V(kq.HChon), "Pa", "cần " + V(kq.HCan) + " Pa" + (kq.Dong.Exists(delegate(DongCotAp d) { return d.Tam; }) ? ", còn số tạm tính" : ""));
                b.Them(MucDat.ThongTin, "Trục đứng", Hk.VietCo(kq.Rong, kq.Cao), "mm", SoVn.Viet(kq.VTruc, 2) + " m/s");
                b.Them(MucDat.ThongTin, "Miệng cấp", Hk.VietCo(kq.RongMieng, kq.CaoMieng), "mm", V(kq.MiengTang) + " cái mỗi tầng, " + V(kq.TangMieng.Count) + " tầng; " + SoVn.Viet(kq.QMieng, 0) + " m³/h, " + SoVn.Viet(kq.VMieng, 2) + " m/s");
                if (!bu) b.Them(MucDat.ThongTin, "Van xả áp cần", kq.GhiVan(), kq.AVan > 0 && !kq.GhiVan().Contains("m²") ? "m²" : "", "giữ " + V(H("dp_max")) + " Pa khi mọi cửa đóng" + (double.IsNaN(So(kq, "TA_AVAN")) ? "" : "; đang chọn " + V4(So(kq, "TA_AVAN")) + " m²"));
            }
            MucDat kl = KetLuan(kq);
            List<string> vi = new List<string>();
            foreach (PhepKiem p in kq.So.Kiem) if (p.Muc == kl && kl > MucDat.Dat) vi.Add(p.Ten);
            b.Them(kl, "Kết luận", SoTinh.ChuMuc(kl), "", kl == MucDat.ThongTin ? "chưa có số để kiểm" : (vi.Count == 0 ? "các phép kiểm đã nhập số đều đạt" : string.Join("; ", vi.ToArray())) + (!bu && kq.AVan > 0 && double.IsNaN(So(kq, "TA_AVAN")) ? "; tính với van xả áp đề xuất" : ""));
            kq.So.Bang.Insert(cho, b);
        }
    }
}
