// Phép tính 13 hút khói — vùng nào phải hút khói: xếp loại theo tên phòng, hình vùng, rồi dò QCVN 06 phụ lục D, D.2 và D.3. File THUẦN. C# 5.
// Ngưỡng của quy chuẩn ở 03_DU_LIEU_TINH/hut_khoi.json; từ khoá tên phòng, ngưỡng hình hành lang, cỡ kho nhỏ là quy ước plugin.
// Thiếu số liệu: điều bắt hút thì nghiêng về CÓ, điều miễn thì nghiêng về KHÔNG MIỄN, cả hai ghi XemLai.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.HutKhoi
{
    public enum NhomHk { ChuaRo, Khong, NgoaiD2, ThongTang, DongNguoi, CoTheDong, HanhLang, Sanh, Gara, Kho, ThuongMai, ThuVien, ThayDo }

    public static class PhanLoaiHk
    {
        const double KHO_NHO = 50;                                      // m², quy ước: mượn "diện tích trên 50 m²" của QCVN 10 (kho trong nhà F1 tới F4)
        const double CHAM = 0.05;                                       // m, quy ước: hai hành lang cách nhau chừng này là chạm
        const int NHA_O = 1, NHA_F4 = 2, NHA_SX_ABC = 4, NHA_SX_DE = 5; // mục của ô HK_NHA
        const int HANG_AB = 0, HANG_KHAC = 3;                           // mục của ô HK_HANG

        class Dong { public Regex Re; public NhomHk Nhom; public string LyDo; }
        static Dong T(NhomHk n, string tu, string lyDo) { return new Dong { Nhom = n, Re = new Regex(@"\b(" + tu + @")\b"), LyDo = lyDo }; }
        /// Dò từ trên xuống, dòng đầu khớp thì dừng. Chữ hoa, không dấu.
        static readonly Dong[] BANG = {
            T(NhomHk.ThongTang, "THONG TANG|ATRIUM", ""),
            T(NhomHk.DongNguoi, "TIEC|SANH CUOI|KARAOKE|PHONG HAT|VIP|BAR|VU TRUONG|HOI TRUONG|KHAN PHONG|RAP CHIEU|RAP HAT|BIEU DIEN", ""),
            T(NhomHk.Khong, "KHOANG DEM|PHONG DEM", "khoang đệm: cấp khí tăng áp, không hút khói"),
            new Dong { Nhom = NhomHk.Khong, Re = new Regex(@"^(?!.*\bSANH\b).*\b(BUONG THANG|CAU THANG|THANG BO|THANG MAY)\b"), LyDo = "buồng thang, thang máy: không hút khói" },
            T(NhomHk.Khong, "TRUC KY THUAT|TRUC KT|TRUC HUT|TRUC GIO|TRUC KHOI|HOP KY THUAT|HOP KT|HOP GEN|GIENG(?! TROI)", "trục, hộp kỹ thuật: không phải gian phòng"),
            T(NhomHk.Khong, "WC|VE SINH|TOILET|PHONG TAM|NHA TAM|GIAT", "khu vệ sinh, giặt không có trong D.2"),
            T(NhomHk.HanhLang, "HANH LANG|CORRIDOR|LOI DI", ""),
            T(NhomHk.Sanh, "SANH|LOBBY", ""),
            T(NhomHk.Gara, "GARA|DE XE|DO XE|GIU XE|BAI XE|HAM XE|NHA XE|PARKING|DUONG DOC|RAM DOC", ""),
            T(NhomHk.Kho, "KHO|XUONG|SAN XUAT|LAP RAP|LUU TRU|HO SO", ""),
            T(NhomHk.CoTheDong, "PHONG HOP|HOI NGHI|NHA HANG|NHA AN|PHONG AN(?! NINH)|CANG TIN|LOP HOC", ""),
            T(NhomHk.ThuongMai, "CUA HANG|SHOP|SIEU THI|BAN HANG|SHOWROOM|TRUNG BAY|THUONG MAI", ""),
            T(NhomHk.ThuVien, "THU VIEN|PHONG DOC|TRIEN LAM|BAO TANG", ""),
            T(NhomHk.ThayDo, "THAY DO|GUI DO|LOCKER", ""),
            T(NhomHk.NgoaiD2, "VAN PHONG|LAM VIEC|GIAM DOC|PHONG NGU|CAN HO|BEP|KY THUAT|PHONG DIEN|BOM|MAY PHAT|PHONG TRUC", "công năng này không có trong D.2") };
        static readonly Regex CHAY_LONG = new Regex(@"\b(XANG|DAU|GAS|SON|HOA CHAT)\b"), SANH_THANG = new Regex(@"\bTHANG\b");

        /// Hoa, bỏ dấu. "Phòng trực", "lưu trú" đổi chữ trước để bỏ dấu xong không lẫn với trục, lưu trữ.
        static string Chuan(string ten)
        {
            return ChuVn.BoDau((ten ?? "").Normalize(NormalizationForm.FormC).ToUpperInvariant().Replace("TRỰC", "TRUC BAN").Replace("LƯU TRÚ", "PHONG NGU"));
        }
        static Dong Do(string ten) { string t = Chuan(ten); return Array.Find(BANG, d => d.Re.IsMatch(t)); }
        public static NhomHk Nhom(string ten) { Dong d = Do(ten); return d == null ? NhomHk.ChuaRo : d.Nhom; }

        /// Mục của ô HK_VLOAI theo nhóm: sảnh thông tầng, sảnh tiệc là phòng (H.3); hành lang nhà ở H.1, còn lại H.2.
        static int Loai(NhomHk n, string ten, List<ThamSo> congTrinh)
        {
            if (n == NhomHk.HanhLang || n == NhomHk.Sanh) return congTrinh != null && Hk.Chon(congTrinh, "HK_NHA") == NHA_O ? Hk.LOAI_HANH_LANG : Hk.LOAI_CONG_CONG;
            return n == NhomHk.Kho && CHAY_LONG.IsMatch(Chuan(ten)) ? 2 : 0;
        }
        public static int LoaiTheoTen(string ten, List<ThamSo> congTrinh) { return Loai(Nhom(ten), ten, congTrinh); }

        /// Ghi số máy chọn vào ô Loại vùng, Có sprinkler của vùng; ô người dùng đã gõ thì giữ. congTrinh null (bấm tay) ⇒ không đụng ô sprinkler.
        internal static void DatO(List<ThamSo> ts, int loai, List<ThamSo> congTrinh)
        {
            Dat(Hk.Tim(ts, "HK_VLOAI"), loai);
            if (congTrinh != null) Dat(Hk.Tim(ts, "HK_VSPK"), Hk.Chon(congTrinh, "HK_CCTD") == 1 ? 1 : 0);
        }
        static void Dat(ThamSo t, int muc)
        {
            t.GiaTriMacDinh = t.LuaChon[muc];
            if (t.Nguon != NguonSo.Nhap) t.GiaTri = t.GiaTriMacDinh;
        }

        /// Ô công trình đã đọc ra, kèm chiều cao ước theo số tầng.
        class Nha
        {
            public int Loai, Tang, Hang, Cao, ThangN;                   // Cao, ThangN: 0 không, 1 có, 2 máy ước nên chưa chắc
            public bool GoTang, GoCao, GoTgtn, Tgtn, Nuoc, Bck; public string CauCao;
        }

        static bool Go(List<ThamSo> ds, string ma) { return Hk.Tim(ds, ma).Nguon == NguonSo.Nhap && !double.IsNaN(Hk.So(ds, ma)); }

        /// Số tầng nhà: ô người dùng gõ; chưa gõ thì lớn nhất trong mặc định, số mặt bằng nổi quét được, số tầng ghi ở mặt bằng.
        public static int SoTang(List<VungTd> vung, List<ThamSo> congTrinh)
        {
            int o = (int)Hk.So(congTrinh, "HK_TANG");
            List<int> noi = vung.Select(v => v.Tang).Where(t => t > 0).Distinct().ToList();
            return Go(congTrinh, "HK_TANG") || noi.Count == 0 ? o : Math.Max(o, Math.Max(noi.Count, noi.Max()));
        }

        static Nha DocNha(List<VungTd> vung, List<ThamSo> ct)
        {
            Nha n = new Nha { Loai = Hk.Chon(ct, "HK_NHA"), Tang = SoTang(vung, ct), Hang = Hk.Chon(ct, "HK_HANG"), GoTang = Go(ct, "HK_TANG"), GoCao = Go(ct, "HK_HPCCC"),
                GoTgtn = !Hk.Tam(ct, "HK_TGTN"), Tgtn = Hk.Chon(ct, "HK_TGTN") == 1, Nuoc = Hk.Chon(ct, "HK_CCTD") == 1, Bck = Hk.Chon(ct, "HK_BCK") == 1 };
            double nguong = So("d2_cao_min"), h = Hk.So(ct, "HK_HPCCC");
            if (n.GoCao) { n.Cao = h > nguong ? 1 : 0; n.CauCao = "cao " + V(h) + " m"; }
            else
            {
                // 01_TRI_THUC/11_KHAO_SAT_BAO_GIA/khao-sat-bao-gia.md: (số tầng - 1) x 3,3 tới 3,8 m + bậu cửa sổ 0,9 tới 1,2 m + chênh nền 0,15 tới 0,45 m
                double thap = (n.Tang - 1) * 3.3 + 1.05, cao = (n.Tang - 1) * 3.8 + 1.65;
                n.Cao = thap > nguong ? 1 : cao > nguong ? 2 : 0;
                n.CauCao = n.Tang + " tầng, ước cao " + SoVn.Viet(thap, 1) + " tới " + SoVn.Viet(cao, 1) + " m";
            }
            int tn = Hk.Chon(ct, "HK_THANGN");
            n.ThangN = tn == 1 ? 1 : tn == 2 ? 0 : n.Cao;
            return n;
        }

        static double So(string khoa) { return HangSo.So(PhienHutKhoi.DU_LIEU, khoa); }
        static string V(double x) { return SoVn.VietGon(x, 2); }

        static void Ghi(VungTd v, bool hut, string dieu, string lyDo, string xemLai)
        {
            v.Hut = hut ? VungTd.CO : VungTd.KHONG; v.Bat = hut;
            v.Dieu = "QCVN 06 " + dieu; v.LyDo = PhienHutKhoi.Cau(lyDo); v.XemLai = PhienHutKhoi.Cau(xemLai);
        }

        /// Ghi Dai, Rong (khi chưa có), Loai, Hut, LyDo, Dieu, XemLai, Bat; đặt ô Loại vùng, Có sprinkler của vùng. Cần v.V.Ts từ ThamSoHk.TaoVung.
        public static void Xet(List<VungTd> vung, List<ThamSo> congTrinh)
        {
            Nha n = DocNha(vung, congTrinh);
            List<NhomHk> nhom = new List<NhomHk>(); List<bool> theoHinh = new List<bool>();
            foreach (VungTd v in vung)
            {
                if (!(v.Dai > 0)) { string khoa; v.Dai = DungTuyenHk.DaiHanhLang(v.V, out khoa); v.Rong = v.V.A / v.Dai; }
                NhomHk g = Nhom(v.Ten);
                bool goLoai = !Hk.Tam(v.V.Ts, "HK_VLOAI"), hinh = g == NhomHk.ChuaRo && !goLoai && GiongHanhLang(v);
                if (hinh || g == NhomHk.ChuaRo && goLoai && v.V.HanhLang()) g = NhomHk.HanhLang;
                v.Loai = goLoai ? Hk.Chon(v.V.Ts, "HK_VLOAI") : Loai(g, v.Ten, congTrinh);
                DatO(v.V.Ts, v.Loai, congTrinh);
                nhom.Add(g); theoHinh.Add(hinh);
            }
            double[] dai = NoiDai(vung, nhom);
            int oHam = Hk.Chon(congTrinh, "HK_HAM");
            for (int i = 0; i < vung.Count; i++)
            {
                VungTd v = vung[i];
                bool ham = oHam == 1 || oHam == 0 && v.Tang < 0;
                if (nhom[i] == NhomHk.HanhLang || nhom[i] == NhomHk.Sanh) HanhLang(v, nhom[i] == NhomHk.Sanh, dai[i], n, ham); else Phong(v, nhom[i], n, ham);
                if (theoHinh[i]) v.XemLai = (v.XemLai + " Tên phòng không cho biết công năng, hình giống hành lang (dài " + V(v.Dai) + " m, rộng " + V(v.Rong) + " m).").Trim();
                if (nhom[i] == NhomHk.ThongTang) v.Bat = false;
                if (v.Bat && (n.Tang == 1 || n.GoTang && v.Tang == n.Tang)) v.LyDo += n.Tang == 1 ? " Nhà một tầng được dùng thoát khói tự nhiên (D.8)." : " Tầng trên cùng được dùng thoát khói tự nhiên nếu có tính toán (D.8).";
                NguoiDung(v);
            }
            // D.3 d xét sau cùng: phòng chính phải đang hút
            foreach (VungTd v in vung)
                if (v.Bat && v.Loai < Hk.LOAI_HANH_LANG && v.V.A <= So("d3_phong_con_max") + 1e-6 && Hk.Chon(v.V.Ts, "HK_VHUT") != 1
                    && vung.Exists(w => w != v && w.Tang == v.Tang && w.Bat && w.Loai < Hk.LOAI_HANH_LANG && w.V.Lo.Exists(l => TrongLo(v.V, l))))
                    Ghi(v, false, "D.3 d", "phòng " + V(v.V.A) + " m² nằm trong phòng chính đã hút khói", "");
        }

        static bool TrongLo(VungHk v, List<double[]> lo) { return DungTuyenHk.TrongDaGiac(lo, v.Bien.Average(p => p[0]), v.Bien.Average(p => p[1])); }

        /// Quy ước: rộng tới 4 m và dài quá ngưỡng D.2 c, hoặc rộng tới 3 m, dài từ 3 lần rộng, từ 6 m² (như bộ nhận vùng). Dai, Rong suy từ chu vi nên phòng nhiều hốc cũng ra
        /// dài và hẹp ⇒ chỗ rộng nhất không được quá 1,5 lần Rong (đường tròn nằm lọt ở ngã tư hành lang là 1,41 lần).
        static bool GiongHanhLang(VungTd v) { return (v.Rong <= 4 && v.Dai > So("d2_hl_dai") + 1e-6 || v.Rong <= 3 && v.Dai >= 3 * v.Rong && v.V.A >= 6) && !CoChoRong(v.V, 1.5 * v.Rong); }

        /// Có đường tròn đường kính d nằm lọt trong vùng (dò lưới 0,25 m).
        static bool CoChoRong(VungHk v, double d)
        {
            double x0 = v.Bien.Min(p => p[0]), x1 = v.Bien.Max(p => p[0]), y0 = v.Bien.Min(p => p[1]), y1 = v.Bien.Max(p => p[1]);
            for (double x = x0 + 0.125; x < x1; x += 0.25)
                for (double y = y0 + 0.125; y < y1; y += 0.25)
                    if (DungTuyenHk.TrongVung(v, x, y) && ToiRanh(v, new double[] { x, y }) > d / 2) return true;
            return false;
        }

        /// Ô Hút khói vùng này thắng máy; Hut, LyDo của máy vẫn giữ để in cả hai.
        static void NguoiDung(VungTd v)
        {
            int c = Hk.Chon(v.V.Ts, "HK_VHUT");
            if (c != 1 && c != 2) return;
            v.Bat = c == 1;
            v.LyDo += c == 1 ? " Người dùng chọn: có hút." : " Người dùng chọn: không hút.";
        }

        /// D.6: chiều dài là tổng các đoạn liên tiếp ⇒ cộng các vùng hành lang chạm nhau cùng tầng.
        static double[] NoiDai(List<VungTd> vung, List<NhomHk> nhom)
        {
            double[] kq = new double[vung.Count];
            bool[] xong = new bool[vung.Count];
            for (int i = 0; i < vung.Count; i++)
            {
                if (xong[i] || nhom[i] != NhomHk.HanhLang) continue;
                List<int> cum = new List<int> { i }; xong[i] = true;
                for (int k = 0; k < cum.Count; k++)
                    for (int j = 0; j < vung.Count; j++)
                        if (!xong[j] && nhom[j] == NhomHk.HanhLang && vung[j].Tang == vung[i].Tang && (Cham(vung[cum[k]].V, vung[j].V) || Cham(vung[j].V, vung[cum[k]].V))) { cum.Add(j); xong[j] = true; }
                double tong = cum.Sum(j => vung[j].Dai);
                foreach (int j in cum) kq[j] = tong;
            }
            return kq;
        }
        /// Có đỉnh của a nằm trên ranh b.
        static bool Cham(VungHk a, VungHk b) { return a.Bien.Exists(p => ToiRanh(b, p) <= CHAM); }
        internal static double ToiRanh(VungHk v, double[] p)
        {
            double d = double.MaxValue, t;
            foreach (List<double[]> r in new List<List<double[]>>(v.Lo) { v.Bien })
                for (int i = 0, j = r.Count - 1; i < r.Count; j = i++) d = Math.Min(d, DungTuyenHk.ToiDoan(p[0], p[1], r[j], r[i], out t));
            return d;
        }

        static void HanhLang(VungTd v, bool sanh, double dai, Nha n, bool ham)
        {
            string ten = sanh ? "sảnh" : "hành lang";
            if (sanh && ham && SANH_THANG.IsMatch(Chuan(v.Ten))) { Ghi(v, false, "D.10 m", "sảnh thang ở tầng hầm là khoang đệm, cấp khí tăng áp chứ không hút khói", "sảnh này có đúng là khoang đệm ngăn cháy không"); return; }
            if (n.Loai < NHA_SX_ABC && n.Cao > 0) { Ghi(v, true, "D.2 a", ten + " của nhà có chiều cao PCCC trên " + V(So("d2_cao_min")) + " m (" + n.CauCao + ")", n.Cao == 2 ? "chiều cao PCCC của nhà" : ""); return; }
            if (!sanh && ham) { Ghi(v, true, "D.2 b", "hành lang ở tầng hầm, nửa hầm", "các phòng mở ra hành lang có người làm việc thường xuyên không"); return; }
            if (n.ThangN > 0) { Ghi(v, true, "D.2 d", ten + " chung của nhà có buồng thang bộ không nhiễm khói", n.ThangN == 2 ? "loại buồng thang, chiều cao PCCC của nhà" : ""); return; }

            string dieu = "D.2 c", vi;
            if (sanh) { dieu = "D.2 a, d"; vi = "sảnh chỉ phải hút khi nhà cao trên " + V(So("d2_cao_min")) + " m hoặc có buồng thang không nhiễm khói (" + n.CauCao + ")"; }
            else if (dai <= So("d2_hl_dai") + 1e-6) vi = "hành lang dài " + V(dai) + " m, không quá " + V(So("d2_hl_dai")) + " m";
            else if (n.Loai == NHA_O || n.Loai == NHA_SX_DE) vi = "loại nhà này không có trong D.2 c (hành lang dài " + V(dai) + " m)";
            else if (n.Tang < So("d2_tang_min")) vi = "nhà " + n.Tang + " tầng, D.2 c chỉ áp từ " + V(So("d2_tang_min")) + " tầng";
            else if (n.Tgtn) vi = "hành lang có thông gió tự nhiên khi cháy (người dùng chọn)";
            else if (n.Loai == NHA_F4 && n.GoTang && n.Tang <= So("d2_f4_tang_max") && (n.Bck || n.Nuoc)) { dieu = "D.2 c, chú thích"; vi = "nhà F4 " + n.Tang + " tầng, có " + (n.Bck ? "đầu báo cháy khói" : "chữa cháy tự động"); }
            else
            {
                Ghi(v, true, dieu, "hành lang dài " + V(dai) + " m, trên " + V(So("d2_hl_dai")) + " m, không có thông gió tự nhiên khi cháy, nhà " + n.Tang + " tầng",
                    v.GiapNgoai && !n.GoTgtn ? "hành lang giáp mặt ngoài: cửa sổ mở đủ theo chú thích 2, 4 của D.2 thì không phải hút" : "");
                return;
            }
            Ghi(v, false, dieu, vi, n.GoTang || n.GoCao ? "" : "số tầng, chiều cao PCCC của nhà (máy đang lấy " + n.Tang + " tầng)");
        }

        static void Phong(VungTd v, NhomHk g, Nha n, bool ham)
        {
            double a = v.V.A, tu = So("d2_phong_min");
            string s = V(a) + " m²", nguong = V(tu) + " m²", dieu = "D.2 g", vi, xem = "";
            bool hut;
            switch (g)
            {
                case NhomHk.Khong: Ghi(v, false, "D.2", Do(v.Ten).LyDo, ""); return;
                case NhomHk.ThongTang:
                    Ghi(v, true, "D.2 e", "sảnh thông tầng phải thoát khói; máy để TẮT, chưa đưa vào tính", "D.2 e: PHẢI hút đồng thời các tầng thông nhau, máy chưa dựng hệ nối nhiều tầng. Chữ thông tầng có thể chỉ là ô trống sàn, lỗ thang"); return;
                case NhomHk.Gara:
                    Ghi(v, true, "D.2 h", "gara, chỗ để xe kín: phải hút, không kể diện tích", !ham && v.GiapNgoai ? "gara nổi giáp mặt ngoài: gara hở thì không phải hút" : ""); return;
                case NhomHk.NgoaiD2: hut = false; vi = Do(v.Ten).LyDo; dieu = "D.2"; break;
                case NhomHk.Kho:
                    dieu = "D.2 f";
                    hut = n.Hang != HANG_KHAC && (n.Loai >= NHA_SX_ABC || a > KHO_NHO + 1e-6);
                    vi = n.Hang == HANG_KHAC ? "kho, xưởng không thuộc hạng A, B, C1 tới C3, cũng không phải C4 trong nhà bậc IV (người dùng chọn)"
                        : hut ? "kho, xưởng " + s + ", D.2 f không có ngưỡng diện tích" : "kho nhỏ " + s + ", không quá " + V(KHO_NHO) + " m² (quy ước plugin)";
                    if (n.Hang != HANG_KHAC) xem = "hạng nguy hiểm cháy, có người làm việc thường xuyên hoặc để hàng trên kệ không";
                    break;
                case NhomHk.DongNguoi: hut = a >= tu - 1e-6; vi = "phòng tập trung đông người " + s + (hut ? ", từ " : ", dưới ") + nguong; break;
                case NhomHk.CoTheDong: hut = a >= tu - 1e-6; vi = "phòng có thể đông người " + s + (hut ? ", từ " : ", dưới ") + nguong; if (hut) xem = "số người: chỉ phải hút khi hơn 1 người trên 1 m² sàn, trừ đồ đạc"; break;
                case NhomHk.ThuongMai: hut = a > tu + 1e-6; vi = "gian thương mại, trưng bày " + s + (hut ? ", trên " : ", không quá ") + nguong; break;
                case NhomHk.ThuVien: hut = a >= tu - 1e-6; vi = "phòng đọc, lưu trữ sách, triển lãm " + s + (hut ? ", từ " : ", dưới ") + nguong; if (hut) xem = "có người làm việc thường xuyên, có chất cháy không"; break;
                case NhomHk.ThayDo: tu = So("d2_thay_do_min"); hut = a >= tu - 1e-6; vi = "phòng thay đồ, gửi đồ " + s + (hut ? ", từ " : ", dưới ") + V(tu) + " m²"; break;
                default: hut = a >= tu - 1e-6; vi = "chưa rõ công năng, phòng " + s + (hut ? ", từ " : ", dưới ") + nguong; if (hut) xem = "công năng của phòng"; break;
            }
            if (hut && g != NhomHk.Kho && v.GiapNgoai) xem += (xem.Length > 0 ? "; " : "") + "phòng giáp mặt ngoài: cửa sổ mở đủ theo chú thích 3, 4 của D.2 thì không phải hút";
            if (hut && n.Nuoc && a <= So("d3_phong_max") + 1e-6 && !(g == NhomHk.Kho && n.Hang == HANG_AB))
            {
                hut = false; dieu = "D.3 a"; xem = "";
                vi += "; miễn vì không quá " + V(So("d3_phong_max")) + " m² và có chữa cháy tự động bằng nước, bọt";
            }
            if (!hut && n.ThangN > 0) vi += ". Phòng mở thẳng vào buồng thang không nhiễm khói thì vẫn phải hút (D.2 g)";
            if (hut && n.Loai == NHA_O && v.Tang == 1) vi += ". Phòng công cộng tầng 1 có lối ra thẳng bên ngoài: xem miễn theo D.3 f";
            Ghi(v, hut, dieu, vi, xem);
        }
    }
}
