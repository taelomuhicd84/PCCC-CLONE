// Phép tính 13 hút khói — lưu lượng khói từng vùng và của quạt (TCVN 5687:2024 phụ lục H). File THUẦN. C# 5.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class LuuLuongHk
    {
        const double Q_MOT_MIENG = 5000;   // m³/h, quy ước: chưa có nguyên văn
        const double G_TRONG = 9.81;       // m/s²
        const string H = "TCVN 5687:2024 phụ lục H, ", D = "QCVN 06 phụ lục D, ";

        static double So(string khoa) { return HangSo.So(PhienHutKhoi.DU_LIEU, khoa); }
        static string V(double x) { return SoVn.VietGon(x, 3); }

        /// Đọc kq.Vung, kq.Ts; ghi v.Q, v.SoBe, v.SoMieng, kq.QTinh, kq.QQuat, bước tính, phép kiểm K1 tới K6, kq.Loi.
        public static void Tinh(KqHk kq)
        {
            double qGo = Hk.So(kq.Ts, "HK_Q");
            bool goDe = !double.IsNaN(qGo);
            if (kq.Vung.Count == 0 && !goDe) { kq.Loi.Add("Chưa có vùng hút khói: bấm Tự động từ vùng (bản vẽ đã có hệ máy vẽ tự động, tên dạng HK-T1-HL, cũng bấm nút này để mở lại), hoặc gõ đúng Tên hệ rồi bấm Quét mặt bằng, hoặc gõ lưu lượng quạt."); return; }

            double tong = 0, lonNhat = 0;
            int hanhLang = 0;
            foreach (VungHk v in kq.Vung)
            {
                if (v.HanhLang()) { hanhLang++; HanhLang(kq, v); } else Phong(kq, v, goDe);
                if (double.IsNaN(v.Q)) continue;
                double n = Hk.So(v.Ts, "HK_VN"), am = v.HanhLang() ? double.NaN : Hk.So(v.Ts, "HK_VAM");
                v.SoMieng = !double.IsNaN(n) ? (int)n
                    : !double.IsNaN(am) ? Math.Max(1, (int)Math.Ceiling(v.A / am - 1e-9))
                    : Math.Max(1, Math.Max((int)Math.Ceiling(v.A / So("mieng_dien_tich_max") - 1e-9), (int)Math.Ceiling(v.Q / Q_MOT_MIENG - 1e-9)));
                tong += v.Q; lonNhat = Math.Max(lonNhat, v.Q);
            }
            if (kq.Loi.Count > 0) return;

            bool cong = Hk.Chon(kq.Ts, "HK_GOP") != 1;
            double ro = Hk.So(kq.Ts, "HK_QRO");
            if (!(ro > 0)) ro = 0;
            if (kq.Vung.Count > 0) { kq.QRo = ro; kq.QTinh = (cong ? tong : lonNhat) + ro; }
            kq.QQuat = goDe ? qGo : kq.QTinh;
            const string N = "Lưu lượng quạt";
            if (kq.Vung.Count > 0)
                kq.So.ThemBuoc(N, "Q quạt" + (goDe ? " tính" : ""), (kq.Vung.Count == 1 ? "Q = L của vùng" : cong ? "Q = ΣL" : "Q = max(L)") + (ro > 0 ? " + Qr" : ""), "L: lưu lượng khói từng vùng, m³/h" + (ro > 0 ? "; Qr: khí rò qua van khói đóng, người dùng nhập" : ""),
                    string.Join(kq.Vung.Count == 1 || cong ? " + " : "; ", kq.Vung.ConvertAll(delegate(VungHk v) { return V(v.Q); }).ToArray()) + (ro > 0 ? "; Qr = " + V(ro) : ""), V(kq.QTinh), "m³/h", kq.Vung.Count == 1 ? "" : "cách hiểu " + D + "D.7");
            if (goDe)
                kq.So.ThemBuoc(N, "Q do người dùng nhập", "", "", "Q tính: " + (kq.Vung.Count == 0 ? "không có, chưa quét vùng" : V(kq.QTinh) + " m³/h"), V(qGo), "m³/h", "người dùng nhập");

            if (goDe && kq.Vung.Count > 0)
                kq.So.ThemKiem("Lưu lượng quạt", "Q đang dùng ≥ Q tính = " + V(kq.QTinh) + " m³/h", V(qGo) + " m³/h", qGo >= kq.QTinh - 1e-6, true, H + "H.1, H.2");
            if (kq.Vung.Count > 1)
                kq.So.ThemKiem("Hành lang tách riêng với phòng", "một hệ chỉ hút phòng hoặc chỉ hút hành lang", hanhLang + " hành lang, " + (kq.Vung.Count - hanhLang) + " phòng",
                    hanhLang == 0 || hanhLang == kq.Vung.Count, true, D + "D.5");
        }

        static void Phong(KqHk kq, VungHk v, bool goDe)
        {
            string ten = v.Ten(), nhom = "Lưu lượng khói — " + ten;
            double y = Hk.So(v.Ts, "HK_VY");
            if (double.IsNaN(y) || !(v.A > 0)) { kq.Loi.Add(ten + ": thiếu " + (v.A > 0 ? "Cao từ sàn tới mép dưới lớp khói." : "Diện tích.")); return; }
            double be = So("be_khoi_max"), heSo = So("phong_he_so"), ks = So("ks_quat");
            int n = v.SoBe = Math.Max(1, (int)Math.Ceiling(v.A / be - 1e-9));
            double a = v.A / n;
            bool spk = Hk.Chon(v.Ts, "HK_VSPK") == 1;
            double pf = spk ? So("pf_sprinkler") : Math.Min(So("pf_max"), Math.Max(So("pf_min"), So("pf_he_so") * Math.Sqrt(a)));
            double g = heSo * pf * Math.Pow(y, 1.5) * ks;

            if (n > 1) kq.So.ThemBuoc(nhom, "Số bể khói", "n = ⌈A / " + V(be) + "⌉; Ab = A / n", "A: diện tích vùng; Ab: diện tích một bể, m²", "⌈" + V(v.A) + " / " + V(be) + "⌉; Ab = " + V(a) + " m²", V(n), "bể", H + "H.2");
            kq.So.ThemBuoc(nhom, "Chu vi đám cháy giai đoạn đầu", spk ? "Pf = " + V(pf) + " m" : V(So("pf_min")) + " ≤ Pf = " + V(So("pf_he_so")) + "·√A ≤ " + V(So("pf_max")), "A: diện tích phòng hoặc một bể khói, m²",
                spk ? "phòng có sprinkler" : V(So("pf_he_so")) + "·√" + V(a), V(pf), "m",
                H + (spk ? "H.2" : "công thức H.4") + ". Công thức đã kể diện tích trong Pf: không nhân thêm A/1.600. 1.600 m² là ngưỡng chia bể khói.");
            kq.So.ThemBuoc(nhom, n > 1 ? "Khối lượng khói một bể" : "Khối lượng khói", "G = " + V(heSo) + "·Pf·Y^1,5·Ks", "Y: cao từ sàn tới mép dưới lớp khói, m; Ks = " + V(ks) + " vì hút bằng quạt",
                V(heSo) + "·" + V(pf) + "·" + V(y) + "^1,5·" + V(ks), SoVn.VietGon(g, 1), "kg/h", H + "công thức H.3");
            string[] khoa = { "gamma_ran", "gamma_soi", "gamma_long_khi" };   // theo thứ tự Hk.LOAI_VUNG
            TheTich(kq, v, nhom, g, So(khoa[Hk.Chon(v.Ts, "HK_VLOAI")]), n);

            kq.So.ThemKiem("Mép dưới lớp khói — " + ten, "Y ≥ " + V(So("y_min")) + " m", V(y) + " m", y >= So("y_min") - 1e-9, false, D + "D.1.2");
            bool trong = y <= So("y_max") + 1e-9;
            PhepKiem k = kq.So.ThemKiem("Phạm vi công thức — " + ten, "Y ≤ " + V(So("y_max")) + " m", V(y) + " m", trong, goDe, H + "H.2, H.3");
            if (!trong) k.GhiChu = "Ngoài phạm vi công thức (H.3): phải tính theo mục H.3 của phụ lục, bản này chưa tính.";
            kq.So.ThemKiem("Diện tích vùng khói — " + ten, "A ≤ " + V(So("vung_khoi_max")) + " m²", V(v.A) + " m²", v.A <= So("vung_khoi_max") + 1e-9, true, D + "D.4 b, D.7");
        }

        static void HanhLang(KqHk kq, VungHk v)
        {
            string ten = v.Ten(), nhom = "Lưu lượng khói — " + ten;
            double b = Hk.So(v.Ts, "HK_VB"), h = Hk.So(v.Ts, "HK_VH");
            if (double.IsNaN(b) || double.IsNaN(h)) { kq.Loi.Add(ten + ": thiếu " + (double.IsNaN(b) ? "Rộng cánh cửa lớn nhất." : "Cao cửa.")); return; }
            bool congCong = Hk.Chon(v.Ts, "HK_VLOAI") == Hk.LOAI_CONG_CONG, ngoai;
            double n = BangCoHk.Tra("H1", congCong ? 1 : 0, b, out ngoai), heSo = So(congCong ? "hl_cong_cong" : "hl_nha_o");
            double hTinh = Math.Min(So("hl_h_max"), Math.Max(So("hl_h_min"), h)), kd = congCong && Hk.Chon(v.Ts, "HK_VKD") == 1 ? So("hl_kd_it") : 1;
            double g = heSo * b * n * Math.Pow(hTinh, 1.5) * kd;

            kq.So.ThemBuoc(nhom, "Hệ số n theo rộng cánh cửa", "n tra Bảng H.1, nội suy theo B", "B: rộng cánh cửa lớn nhất từ hành lang ra cầu thang hoặc ra ngoài, m", "B = " + V(b) + " m", SoVn.VietGon(n, 4), "", H + "Bảng H.1");
            kq.So.ThemBuoc(nhom, "Khối lượng khói", "G = " + V(heSo) + "·B·n·H^1,5" + (congCong ? "·Kd" : ""),
                "H: cao cửa, lấy trong khoảng " + V(So("hl_h_min")) + " tới " + V(So("hl_h_max")) + " m" + (congCong ? "; Kd theo số người thoát qua một cửa" : ""),
                V(heSo) + "·" + V(b) + "·" + SoVn.VietGon(n, 4) + "·" + V(hTinh) + "^1,5" + (congCong ? "·" + V(kd) : ""), SoVn.VietGon(g, 1), "kg/h", H + (congCong ? "công thức H.2" : "công thức H.1"));
            TheTich(kq, v, nhom, g, So("gamma_hanh_lang"), 1);

            double[] cot = BangCoHk.Lay("H1").Cot;
            PhepKiem k = kq.So.ThemKiem("Rộng cánh cửa — " + ten, "B từ " + V(cot[0]) + " tới " + V(cot[cot.Length - 1]) + " m", V(b) + " m", !ngoai, true, H + "Bảng H.1");
            if (ngoai) k.GhiChu = "Ngoài Bảng H.1: n lấy ở mép bảng.";
        }

        static void TheTich(KqHk kq, VungHk v, string nhom, double g, double gamma, int n)
        {
            double ro = gamma / G_TRONG, l = n * g / ro;
            v.Q = Math.Round(l, MidpointRounding.AwayFromZero);
            kq.So.ThemBuoc(nhom, "Khối lượng riêng của khói", "ρ = γ / " + V(G_TRONG), "γ: trọng lượng riêng của khói, N/m³", V(gamma) + " / " + V(G_TRONG), SoVn.VietGon(ro, 5), "kg/m³", H + "H.3 (trị số γ)");
            kq.So.ThemBuoc(nhom, "Lưu lượng khói", n > 1 ? "L = n·G / ρ" : "L = G / ρ", "", (n > 1 ? n + "·" : "") + SoVn.VietGon(g, 1) + " / " + SoVn.VietGon(ro, 5), V(v.Q), "m³/h", H + "H.3 (trị số γ)");
        }
    }
}
