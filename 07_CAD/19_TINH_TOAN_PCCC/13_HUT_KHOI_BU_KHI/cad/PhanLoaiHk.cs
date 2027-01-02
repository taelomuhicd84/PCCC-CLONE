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
        const double KHO_MOT_MIENG = 600;                               // m² một miệng ở kho, xưởng: đề xuất từ bộ bản vẽ mẫu (465 tới 790), không phải quy chuẩn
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
            T(NhomHk.Gara, @"GA[ -]?RA(GE)?|(DE|DO|DAU|GIU|BAI|HAM|NHA|KHU|KHU VUC) (XE|O[ -]?TO)|^XE (MAY|O[ -]?TO|DAP)|PARKING|DUONG DOC|RAM DOC|DOC (LEN|XUONG|HAM)|DUONG XUONG (TANG )?HAM", ""),
            T(NhomHk.Kho, "KHO|XUONG|SAN XUAT|LAP RAP|LUU TRU|HO SO", ""),
            T(NhomHk.CoTheDong, "PHONG HOP|HOI NGHI|NHA HANG|NHA AN|PHONG AN(?! NINH)|CANG TIN|LOP HOC", ""),
            T(NhomHk.ThuongMai, "CUA HANG|SHOP|SIEU THI|BAN HANG|SHOWROOM|TRUNG BAY|THUONG MAI", ""),
            T(NhomHk.ThuVien, "THU VIEN|PHONG DOC|TRIEN LAM|BAO TANG", ""),
            T(NhomHk.ThayDo, "THAY DO|GUI DO|LOCKER", ""),
            T(NhomHk.NgoaiD2, "VAN PHONG|LAM VIEC|GIAM DOC|PHONG NGU|CAN HO|BEP|KY THUAT|PHONG DIEN|BOM|MAY PHAT|PHONG TRUC", "công năng này không có trong D.2"),
            T(NhomHk.Gara, @"TANG HAM|^HAM( B?\d+)?( K\d+)?$", "tên phòng chỉ ghi tầng hầm: có phải chỗ để xe không") };
        static readonly Regex CHAY_LONG = new Regex(@"\b(XANG|DAU|GAS|SON|HOA CHAT)\b"), SANH_THANG = new Regex(@"\bTHANG\b"), HL_BEN = new Regex(@"\bHANH LANG BEN\b(?! (TRAI|PHAI|TRONG|CANH))");
        /// Chữ gõ bằng font TCVN3 (.VnTime): ký tự Latin-1 mà Unicode tiếng Việt và VNI không dùng. Chừa ² ³ ° ± · º « ».
        public static readonly Regex TCVN3 = new Regex("[\u00A1-\u00AA\u00AC-\u00AF\u00B5\u00B6\u00B8\u00B9\u00BC-\u00BF\u00C7\u00DF\u00E7\u00FE]");
        /// Phòng khác nhóm nguy hiểm cháy theo công năng (D.1.6), chỉ tên biết chắc: {đuôi tên hệ, từ khoá}.
        static readonly string[][] CONG_NANG = { new string[] { "KG", "KARAOKE|PHONG HAT|VU TRUONG|HOI TRUONG|KHAN PHONG|RAP CHIEU|RAP HAT" }, new string[] { "TM", "SIEU THI|CUA HANG|SHOP|SHOWROOM|BAN HANG|THUONG MAI" },
            new string[] { "AN", "NHA HANG|NHA AN|PHONG AN(?! NINH)|CANG TIN" }, new string[] { "HOC", "LOP HOC|PHONG HOC" }, new string[] { "TL", "TRIEN LAM|BAO TANG" } };

        /// Hoa, bỏ dấu. "Phòng trực", "lưu trú" đổi chữ trước để bỏ dấu xong không lẫn với trục, lưu trữ.
        internal static string Chuan(string ten)
        {
            return ChuVn.BoDau((ten ?? "").Normalize(NormalizationForm.FormC).ToUpperInvariant().Replace("TRỰC", "TRUC BAN").Replace("LƯU TRÚ", "PHONG NGU"));
        }
        static Dong Do(string ten) { string t = Chuan(ten); return Array.Find(BANG, d => d.Re.IsMatch(t)); }
        public static NhomHk Nhom(string ten) { Dong d = Do(ten); return d == null ? NhomHk.ChuaRo : d.Nhom; }
        /// Đuôi tên hệ theo công năng của phòng; tên không cho biết chắc ⇒ "".
        public static string CongNang(string ten) { string t = Chuan(ten); string[] c = Array.Find(CONG_NANG, x => Regex.IsMatch(t, @"\b(" + x[1] + @")\b")); return c == null ? "" : c[0]; }
        /// Chữ này trong vùng có thể dẫn tới yêu cầu hút khói: công năng có trong D.2. WC, trục, văn phòng, chữ lạ thì không.
        public static bool DangXet(string ten) { Dong d = Do(ten); return d != null && d.LyDo.Length == 0; }

        /// Mục của ô HK_VLOAI theo nhóm: sảnh thông tầng, sảnh tiệc là phòng (H.3); hành lang nhà ở H.1, còn lại H.2.
        static int Loai(NhomHk n, string ten, List<ThamSo> congTrinh)
        {
            if (n == NhomHk.HanhLang || n == NhomHk.Sanh) return congTrinh != null && Hk.Chon(congTrinh, "HK_NHA") == NHA_O ? Hk.LOAI_HANH_LANG : Hk.LOAI_CONG_CONG;
            return n == NhomHk.Kho && CHAY_LONG.IsMatch(Chuan(ten)) ? 2 : 0;
        }
        public static int LoaiTheoTen(string ten, List<ThamSo> congTrinh) { return Loai(Nhom(ten), ten, congTrinh); }

        /// Ghi số máy chọn vào ô Loại vùng, Có sprinkler của vùng; ô người dùng đã gõ thì giữ. congTrinh null (bấm tay) ⇒ không đụng ô sprinkler. phun: có đầu phun trong vùng.
        internal static void DatO(List<ThamSo> ts, int loai, List<ThamSo> congTrinh, bool phun = false)
        {
            NhomHk n = Nhom(Hk.Chu(ts, "HK_VTEN")); int nha = congTrinh == null ? -1 : Hk.Chon(congTrinh, "HK_NHA");
            ThamSo am = Hk.Tim(ts, "HK_VAM");
            am.GiaTriMacDinh = loai < Hk.LOAI_HANH_LANG && (n == NhomHk.Kho || n == NhomHk.ChuaRo && (nha == NHA_SX_ABC || nha == NHA_SX_DE)) ? V(KHO_MOT_MIENG) : "";
            if (am.Nguon != NguonSo.Nhap) am.GiaTri = am.GiaTriMacDinh;
            Dat(Hk.Tim(ts, "HK_VLOAI"), loai);
            if (congTrinh != null) Dat(Hk.Tim(ts, "HK_VSPK"), Co(congTrinh, "HK_CCTD", phun) ? 1 : 0);
        }
        /// Hộp chọn "Theo bản vẽ / có / Không": mục 0 thì theo thiết bị đọc được.
        static bool Co(List<ThamSo> congTrinh, string ma, bool banVe) { int c = Hk.Chon(congTrinh, ma); return c == 1 || c == 0 && banVe; }
        static void Dat(ThamSo t, int muc)
        {
            t.GiaTriMacDinh = t.LuaChon[muc];
            if (t.Nguon != NguonSo.Nhap) t.GiaTri = t.GiaTriMacDinh;
        }

        /// Ô công trình đã đọc ra, kèm chiều cao ước theo số tầng.
        class Nha
        {
            public int Loai, Tang, Hang, Cao, ThangN;                   // Cao, ThangN: 0 không, 1 có, 2 máy ước nên chưa chắc
            public bool GoTang, GoCao, GoTgtn, Tgtn, GoHang; public string CauCao, XemThang = "loại buồng thang, chiều cao PCCC của nhà";
        }

        static bool Go(List<ThamSo> ds, string ma) { return Hk.Tim(ds, ma).Nguon == NguonSo.Nhap && !double.IsNaN(Hk.So(ds, ma)); }

        /// Số tầng nhà: ô người dùng gõ; chưa gõ thì lớn nhất trong mặc định, số mặt bằng nổi quét được, số tầng ghi ở mặt bằng.
        public static int SoTang(List<VungTd> vung, List<ThamSo> congTrinh)
        {
            int o = (int)Hk.So(congTrinh, "HK_TANG");
            List<int> noi = vung.Select(v => Math.Max(v.Tang, v.TangCuoi)).Where(t => t > 0).Distinct().ToList();
            return Go(congTrinh, "HK_TANG") || noi.Count == 0 ? o : Math.Max(o, Math.Max(noi.Count, noi.Max()));
        }

        static Nha DocNha(List<VungTd> vung, List<ThamSo> ct)
        {
            Nha n = new Nha { Loai = Hk.Chon(ct, "HK_NHA"), Tang = SoTang(vung, ct), Hang = Hk.Chon(ct, "HK_HANG"), GoTang = Go(ct, "HK_TANG"), GoCao = Go(ct, "HK_HPCCC"),
                GoTgtn = !Hk.Tam(ct, "HK_TGTN"), Tgtn = Hk.Chon(ct, "HK_TGTN") == 1, GoHang = !Hk.Tam(ct, "HK_HANG") };
            double nguong = So("d2_cao_min"), h = Hk.So(ct, "HK_HPCCC");
            if (n.GoCao) { n.Cao = h > nguong ? 1 : 0; n.CauCao = "cao " + V(h) + " m"; }
            else
            {
                // 01_TRI_THUC/11_KHAO_SAT_BAO_GIA/khao-sat-bao-gia.md: (số tầng - 1) x 3,3 tới 3,8 m + bậu cửa sổ 0,9 tới 1,2 m + chênh nền 0,15 tới 0,45 m. Người dùng gõ cao tầng thì theo số đó
                bool goNt = Go(ct, "HK_NT_CAO"); double nt = Hk.So(ct, "HK_NT_CAO");
                double thap = (n.Tang - 1) * (goNt ? nt : 3.3) + 1.05, cao = (n.Tang - 1) * (goNt ? nt : 3.8) + 1.65;
                n.Cao = thap > nguong ? 1 : cao > nguong ? 2 : 0;
                n.CauCao = n.Tang + " tầng, ước cao " + SoVn.Viet(thap, 1) + " tới " + SoVn.Viet(cao, 1) + " m";
            }
            int tn = Hk.Chon(ct, "HK_THANGN");
            n.ThangN = tn == 1 ? 1 : tn == 2 ? 0 : n.Cao;
            if (tn == 0 && n.Loai == NHA_SX_ABC && n.Hang == HANG_AB && n.Tang > 1) { n.ThangN = 2; n.XemThang = "loại buồng thang: nhà F5 hạng A, B phải có loại không nhiễm khói (QCVN 06, 3.4.13)"; }
            return n;
        }

        static double So(string khoa) { return HangSo.So(PhienHutKhoi.DU_LIEU, khoa); }
        static string V(double x) { return SoVn.VietGon(x, 2); }

        static void Ghi(VungTd v, bool hut, string dieu, string lyDo, string xemLai)
        {
            v.Hut = hut ? VungTd.CO : VungTd.KHONG; v.Bat = hut; v.Ngan = "";
            v.Dieu = "QCVN 06 " + dieu; v.LyDo = PhienHutKhoi.Cau(lyDo); v.XemLai = PhienHutKhoi.Cau(xemLai);
        }

        /// Ghi Dai, Rong (khi chưa có), Loai, Hut, LyDo, Dieu, XemLai, Bat; đặt ô Loại vùng, Có sprinkler của vùng. Cần v.V.Ts từ ThamSoHk.TaoVung.
        public static void Xet(List<VungTd> vung, List<ThamSo> congTrinh)
        {
            Nha n = DocNha(vung, congTrinh);
            foreach (VungTd v in vung) ChonTen(v, congTrinh, n, vung);
            Xet(vung, congTrinh, n, vung);
        }

        /// Vùng có nhiều chữ tên phòng: xét từng chữ, lấy chữ dẫn tới yêu cầu nặng nhất; các chữ còn lại để ở TenKhac cho XemLai kể ra. Chữ cùng công năng thì bỏ bớt. Người dùng đã gõ tên thì theo họ.
        static void ChonTen(VungTd v, List<ThamSo> congTrinh, Nha n, List<VungTd> caNha)
        {
            ThamSo o = Hk.Tim(v.V.Ts, "HK_VTEN");
            if (o.Nguon == NguonSo.Nhap) v.TenKhac.Clear();
            if (v.TenKhac.Count == 0) return;
            List<string> ds = new List<string>(); HashSet<string> khoa = new HashSet<string>();
            foreach (string s in new string[] { v.Ten }.Concat(v.TenKhac)) { string t = Chuan(s); if (khoa.Add(Nhom(s) + "|" + CHAY_LONG.IsMatch(t) + SANH_THANG.IsMatch(t) + HL_BEN.IsMatch(t))) ds.Add(s); }
            int nang = -1; string ten = v.Ten;
            foreach (string s in ds)
            {
                v.Ten = s; Xet(new List<VungTd> { v }, congTrinh, n, caNha);
                NhomHk g = Nhom(s);
                // Đều CÓ: hành lang đúng hình hành lang trước, rồi phòng (Q theo diện tích), rồi sảnh, hành lang rộng, sau cùng thông tầng vì để TẮT. Đều KHÔNG: hành lang trước, còn cộng dài với đoạn bên cạnh
                int d = v.Hut != VungTd.CO ? (g == NhomHk.HanhLang ? 1 : 0) : g == NhomHk.ThongTang ? 2 : g == NhomHk.HanhLang && GiongHanhLang(v) ? 5 : g == NhomHk.HanhLang || g == NhomHk.Sanh ? 3 : 4;
                if (d > nang) { nang = d; ten = s; }
            }
            ds.Remove(ten);
            v.Ten = ten; v.TenKhac = ds;
            o.GiaTri = o.GiaTriMacDinh = ten;
        }

        /// caNha: mọi vùng, để biết tầng có thiết bị gì.
        static void Xet(List<VungTd> vung, List<ThamSo> congTrinh, Nha n, List<VungTd> caNha)
        {
            List<NhomHk> nhom = new List<NhomHk>(); List<bool> theoHinh = new List<bool>();
            foreach (VungTd v in vung)
            {
                if (!(v.Dai > 0)) { string khoa; v.Dai = DungTuyenHk.DaiHanhLang(v.V, out khoa); v.Rong = v.V.A / v.Dai; }
                NhomHk g = Nhom(v.Ten);
                bool goLoai = !Hk.Tam(v.V.Ts, "HK_VLOAI"), hinh = g == NhomHk.ChuaRo && !goLoai && GiongHanhLang(v);
                if (hinh || g == NhomHk.ChuaRo && goLoai && v.V.HanhLang()) g = NhomHk.HanhLang;
                v.Loai = goLoai ? Hk.Chon(v.V.Ts, "HK_VLOAI") : Loai(g, v.Ten, congTrinh);
                DatO(v.V.Ts, v.Loai, congTrinh, v.Phun);
                nhom.Add(g); theoHinh.Add(hinh);
            }
            double[] dai = NoiDai(vung, nhom);
            int oHam = Hk.Chon(congTrinh, "HK_HAM");
            for (int i = 0; i < vung.Count; i++)
            {
                VungTd v = vung[i];
                bool ham = oHam == 1 || oHam == 0 && v.Tang < 0;
                if (nhom[i] == NhomHk.HanhLang || nhom[i] == NhomHk.Sanh)
                    HanhLang(v, nhom[i] == NhomHk.Sanh, dai[i], n, ham, Co(congTrinh, "HK_BCK", caNha.Exists(w => w.Tang == v.Tang && w.BaoKhoi)), Co(congTrinh, "HK_CCTD", caNha.Exists(w => w.Tang == v.Tang && w.Phun)));
                else Phong(v, nhom[i], n, ham, Co(congTrinh, "HK_CCTD", v.Phun));
                if (theoHinh[i]) v.XemLai = (v.XemLai + " Tên phòng không cho biết công năng, hình giống hành lang (dài " + V(v.Dai) + " m, rộng " + V(v.Rong) + " m).").Trim();
                if (v.TenKhac.Count > 0) v.XemLai = (v.XemLai + " Trong vùng còn chữ: " + string.Join(", ", v.TenKhac) + ". Đúng là phòng riêng thì vẽ ranh tách ra.").Trim();
                if (TCVN3.IsMatch(v.Ten)) v.XemLai = (v.XemLai + " Tên vùng gõ bằng font cũ (TCVN3), máy không đọc được.").Trim();
                if (nhom[i] == NhomHk.ThongTang) v.Bat = false;
                if (v.Bat && !ham && (n.Tang == 1 || n.GoTang && v.Tang == n.Tang)) v.LyDo += n.Tang == 1 ? " Nhà một tầng được dùng thoát khói tự nhiên (D.8)." : " Tầng trên cùng được dùng thoát khói tự nhiên nếu có tính toán (D.8).";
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

        /// bck, nuoc: tầng này có đầu báo khói, chữa cháy tự động.
        static void HanhLang(VungTd v, bool sanh, double dai, Nha n, bool ham, bool bck, bool nuoc)
        {
            string ten = sanh ? "sảnh" : "hành lang";
            if (sanh && ham && SANH_THANG.IsMatch(Chuan(v.Ten))) { Ghi(v, false, "D.10 m", "sảnh thang ở tầng hầm là khoang đệm, cấp khí tăng áp chứ không hút khói", "sảnh này có đúng là khoang đệm ngăn cháy không"); return; }
            if (!sanh && !ham && HL_BEN.IsMatch(Chuan(v.Ten))) { Ghi(v, false, "D.2 a, d", "hành lang bên được trừ", "có đúng là hành lang bên, hở ra ngoài không"); return; }
            if (n.Loai < NHA_SX_ABC && n.Cao > 0) { Ghi(v, true, "D.2 a", ten + " của nhà có chiều cao PCCC trên " + V(So("d2_cao_min")) + " m (" + n.CauCao + ")", n.Cao == 2 ? "chiều cao PCCC của nhà" : ""); return; }
            if (!sanh && ham) { Ghi(v, true, "D.2 b", "hành lang ở tầng hầm, nửa hầm", "các phòng mở ra hành lang có người làm việc thường xuyên không"); return; }
            if (n.ThangN > 0) { Ghi(v, true, "D.2 d", ten + " chung của nhà có buồng thang bộ không nhiễm khói", n.ThangN == 2 ? n.XemThang : ""); return; }

            string dieu = "D.2 c", vi; bool f4 = n.Loai == NHA_F4 && n.Tang <= So("d2_f4_tang_max") && (bck || nuoc);
            if (sanh) { dieu = "D.2 a, d"; vi = "sảnh chỉ phải hút khi nhà cao trên " + V(So("d2_cao_min")) + " m hoặc có buồng thang không nhiễm khói (" + n.CauCao + ")"; }
            else if (dai <= So("d2_hl_dai") + 1e-6) vi = "hành lang dài " + V(dai) + " m, không quá " + V(So("d2_hl_dai")) + " m; nhà " + n.CauCao;
            else if (n.Loai == NHA_O || n.Loai == NHA_SX_DE) vi = "loại nhà này không có trong D.2 c (hành lang dài " + V(dai) + " m)";
            else if (n.Tang < So("d2_tang_min")) vi = "nhà " + n.Tang + " tầng, D.2 c chỉ áp từ " + V(So("d2_tang_min")) + " tầng";
            else if (n.Tgtn) vi = "hành lang có thông gió tự nhiên khi cháy (người dùng chọn)";
            else if (f4 && n.GoTang) { dieu = "D.2 c, chú thích"; vi = "nhà F4 " + n.Tang + " tầng, có " + (bck ? "đầu báo cháy khói" : "chữa cháy tự động"); }
            else
            {
                Ghi(v, true, dieu, "hành lang dài " + V(dai) + " m, trên " + V(So("d2_hl_dai")) + " m, không có thông gió tự nhiên khi cháy, nhà " + n.Tang + " tầng",
                    string.Join("; ", new string[] { v.GiapNgoai && !n.GoTgtn ? "hành lang giáp mặt ngoài: cửa sổ mở đủ theo chú thích 2, 4 của D.2 thì không phải hút" : "",
                        f4 ? "số tầng của nhà: gõ vào ô Số tầng, nhà F4 tới " + V(So("d2_f4_tang_max")) + " tầng có " + (bck ? "đầu báo cháy khói" : "chữa cháy tự động") + " thì không phải hút (chú thích D.2 c)" : "" }.Where(s => s.Length > 0)));
                return;
            }
            Ghi(v, false, dieu, vi, n.GoTang || n.GoCao ? "" : "số tầng, chiều cao PCCC của nhà (máy đang lấy " + n.Tang + " tầng)");
            if (!sanh && dai <= So("d2_hl_dai") + 1e-6) v.Ngan = "DÀI " + V(dai) + " m ≤ " + V(So("d2_hl_dai")) + " m";
        }

        /// nuoc: vùng này có chữa cháy tự động.
        static void Phong(VungTd v, NhomHk g, Nha n, bool ham, bool nuoc)
        {
            double a = v.V.A, tu = So("d2_phong_min");
            string s = V(a) + " m²", nguong = V(tu) + " m²", dieu = "D.2 g", vi, xem = "";
            bool hut, ab = (g == NhomHk.Kho || g == NhomHk.ChuaRo) && (n.Hang == HANG_AB || CHAY_LONG.IsMatch(Chuan(v.Ten))); // ab: có thể là gian hạng A, B
            switch (g)
            {
                case NhomHk.Khong: Ghi(v, false, "D.2", Do(v.Ten).LyDo, ""); return;
                case NhomHk.ThongTang:
                    Ghi(v, true, "D.2 e", "sảnh thông tầng phải thoát khói; máy để TẮT, chưa đưa vào tính", "D.2 e: PHẢI hút đồng thời các tầng thông nhau, máy chưa dựng hệ nối nhiều tầng. Chữ thông tầng có thể chỉ là ô trống sàn, lỗ thang"); return;
                case NhomHk.Gara:
                    Ghi(v, true, "D.2 h", "gara, chỗ để xe kín: phải hút, không kể diện tích", string.Join("; ", new string[] { Do(v.Ten).LyDo, !ham && v.GiapNgoai ? "gara nổi giáp mặt ngoài: gara hở thì không phải hút" : "" }.Where(x => x.Length > 0))); return;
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
                default: hut = a >= tu - 1e-6; vi = "chưa rõ công năng, phòng " + s + (hut ? ", từ " : ", dưới ") + nguong;
                    xem = "công năng của phòng" + (!hut && n.Loai >= NHA_SX_ABC ? ": gian sản xuất, kho thì D.2 f không có ngưỡng diện tích" : ""); break;
            }
            bool nho = hut && nuoc && a <= So("d3_phong_max") + 1e-6;
            if (nho && ab && g == NhomHk.ChuaRo) xem += "; hạng nguy hiểm cháy: hạng A, B không được miễn theo D.3 a";
            if (hut && g != NhomHk.Kho && v.GiapNgoai) xem += (xem.Length > 0 ? "; " : "") + "phòng giáp mặt ngoài: cửa sổ mở đủ theo chú thích 3, 4 của D.2 thì không phải hút";
            if (nho && !ab)
            {
                hut = false; dieu = "D.3 a";
                if (g == NhomHk.Kho) xem = n.GoHang ? "" : "hạng nguy hiểm cháy: hạng A, B thì không được miễn"; else xem = g == NhomHk.ChuaRo ? "công năng của phòng" : "";
                vi += "; miễn vì không quá " + V(So("d3_phong_max")) + " m² và có chữa cháy tự động bằng nước, bọt";
            }
            if (!hut && n.ThangN > 0) vi += ". Phòng mở thẳng vào buồng thang không nhiễm khói thì vẫn phải hút (D.2 g)";
            if (hut && n.Loai == NHA_O && v.Tang == 1) vi += ". Phòng công cộng tầng 1 có lối ra thẳng bên ngoài: xem miễn theo D.3 f";
            Ghi(v, hut, dieu, vi, xem);
            if (!hut) v.Ngan = dieu == "D.3 a" ? s + " ≤ " + V(So("d3_phong_max")) + " m², CÓ SPRINKLER" : dieu == "D.2 g" && a < tu ? s + " < " + V(tu) + " m²" : s;
        }
    }
}
