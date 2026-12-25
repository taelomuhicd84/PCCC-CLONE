// Phép tính 17 — phiên độ rọi đèn sự cố, biển exit: phòng quét được + thông số đèn ⇒ độ rọi từng phòng, phép kiểm TCVN 13456, đề xuất thêm đèn, thuyết minh.
// Công thức, căn cứ: 01_TRI_THUC_TINH/17_DO_ROI_SU_CO.md; trị số TCVN: 03_DU_LIEU_TINH/do_roi.json. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.DoRoi
{
    /// Đèn sự cố hoặc biển báo trên mặt bằng, m.
    public class TbDr
    {
        public string Ma = "DEN_SUCO";
        public double X, Y;                      // chỗ đem tính: đã kéo khỏi mặt tường vào trong phòng
        public double Cao = double.NaN;          // cao so với sàn, m; NaN = theo loại đèn
        public bool TrongPhong = true;           // false: thuộc phòng khác nhưng có thể chiếu tới, nhìn thấy từ phòng này
    }

    /// Một phòng quét được. Mọi toạ độ: m, cùng một gốc trong phòng đó.
    public class PhongDr
    {
        // ----- phần quét nạp -----
        public string Ten = "", Tang = "", LyDoBo = ""; // LyDoBo: bộ nhận vùng xếp ngoài (giếng thang, WC...)
        public double GocX, GocY;                       // cộng vào thì ra toạ độ WCS (m): nhận lại phòng ở lần quét sau
        public bool HanhLang;
        public List<double[]> Bien = new List<double[]>();             // {x, y}, không lặp đỉnh đầu
        public List<List<double[]>> Lo = new List<List<double[]>>();
        public List<double[]> Luoi = new List<double[]>();             // {x, y, cách ranh}: tâm các ô lưới nằm trong phòng
        public List<TbDr> Den = new List<TbDr>(), BienBao = new List<TbDr>();
        public List<double[]> PhuongTien = new List<double[]>();       // {x, y}: tủ trung tâm, nút ấn, phương tiện chữa cháy
        public List<double[]> CuaRa = new List<double[]>();            // {x, y}: lối ra của phòng
        public List<double[]> ViTri;                                   // {x, y}: chỗ được phép đặt thêm đèn; null = tim đường hoặc điểm lưới cách ranh từ 0,5 m
        public Func<double, double, double, double, bool> Thay;        // (ax, ay, bx, by): hai điểm có thấy nhau không; null = không có vách
        // ----- người dùng sửa -----
        public LoaiPhong? LoaiTay;                                     // null = theo máy
        public string RongTay = "";                                    // bề rộng đường thoát nạn (m); trống = đo từ bản vẽ
        // ----- máy tính -----
        public LoaiPhong LoaiMay; public string Dieu = "", LyDo = ""; public bool ChuaRo; // ChuaRo: chưa đủ số liệu để kết luận phòng phải có đèn
        public bool LyDoGhep;                                          // lý do bỏ gộp hai loại chỗ ("thang máy, buồng thang"), tên phòng không nói rõ: có thể là giếng, không có người đi
        public double XaNhat = double.NaN;                             // m, điểm xa nhất tới lối ra gần nhất
        public List<NhanhTim> Tim = new List<NhanhTim>();
        public List<double[]> DeXuat = new List<double[]>();           // {x, y}: đèn đề xuất, chưa có trên bản vẽ
        public string DeXuatLoi = "";                                  // vì sao thêm đèn vẫn chưa đạt
        public LoaiPhong Loai { get { return LoaiTay ?? LoaiMay; } }
        public bool ChuaChon { get { return LyDoGhep && LoaiTay == null; } } // phải chờ người dùng chọn loại, kể cả chọn trùng loại máy đoán
        public string TenLoai { get { return ChuaChon ? PhanLoaiPhong.CHUA_RO : PhanLoaiPhong.TEN[(int)Loai]; } }
        public double RongMay { get { return Tim.Count == 0 ? double.NaN : Math.Round(Tim.Max(t => t.Rong), 2); } }
        public string TenDu { get { return (Tang.Length > 0 ? Tang + " · " : "") + (Ten.Trim().Length > 0 ? Ten.Trim() : "(không tên)"); } }
    }

    /// Một loại đèn (một dòng lưới); giữ CHỮ như người dùng gõ. Có Bang thì dùng Bang; không thì I0; không nữa thì Phi. I0, Phi cần thêm Beta.
    public class LoaiDen
    {
        public string Ma = "DEN_SUCO", Ten = "Đèn chiếu sáng sự cố";
        public string Phi = "", Beta = "", I0 = "", Bang = ""; // lm, độ, cd, "góc:cd; góc:cd"; đều ở chế độ sự cố, theo catalogue
        public string Cao = PhienDoRoi.CAO_QUY_UOC;            // m
        public string[] O() { return new string[] { Ma, Ten, Phi, Beta, I0, Bang, Cao }; }
    }

    public class KqPhongDr
    {
        public PhongDr P; public string Ten; public KqXet Xet; public BaiDen Bai;
        public double[] E;                       // độ rọi tại từng điểm của Bai.Diem
        public double TbLoi = double.NaN;        // khoảng trống: trung bình các điểm lõi
        public double Rong = double.NaN;         // bề rộng đường thoát nạn đem tính
        public double Nhin = double.NaN; public int KhongThay; // xa nhất tới biển gần nhất nhìn thấy (m); số điểm không thấy biển nào
        public double CachBien;                  // khoảng hở lớn nhất giữa các biển trong phòng, m
        public MucDat Muc;
        public double[] XauNhat() { return Xet.IMin < 0 ? null : new double[] { Bai.Diem[Xet.IMin].X, Bai.Diem[Xet.IMin].Y }; }
    }

    public class KqDoRoi
    {
        public List<string> Loi = new List<string>(); // khác rỗng ⇒ không có số
        public List<KqPhongDr> Phong = new List<KqPhongDr>(); // chỉ các phòng phải xét
        public SoTinh So;
    }

    public static class PhienDoRoi
    {
        public const string DU_LIEU = "do_roi.json", TRI_THUC = "17_DO_ROI_SU_CO.md", TEN = "17 · Độ rọi đèn sự cố, exit";
        public const string CAO_QUY_UOC = "2,5"; // m, quy ước của plugin
        public const string KHOA = "dr_den_";    // khoá CaiDat + mã đèn + "_phi" / "_beta" / "_i0" / "_bang": thông số đã gõ, nhớ cho lần sau
        public static readonly string[] MA_LUOI = { "DR_DEN", "DR_DEN_PHI", "DR_DEN_BETA", "DR_DEN_I0", "DR_DEN_BANG", "DR_DEN_CAO", "DR_PHONG", "DR_PHONG_LOAI", "DR_PHONG_RONG" }; // neo nút ? của hai lưới
        public static readonly double[] NGUONG_MAU = { 0.2, 0.5, 1, 2, 5, 10 }; // bậc thang màu bản đồ; ngưỡng đạt lấy ở NguongMau(phòng)
        const string TC = "TCVN 13456:2022 ", VL = "Vật lý: nghịch đảo bình phương, cosin; ", CHUA = "CHƯA CÓ NGUYÊN VĂN", BAN_CHEP = " (theo bản chép, chưa đối chiếu bản chính thức)";
        const double CAO_MIN = 0.5, CAO_MAX = 30; // m, miền cao lắp đèn nhận được
        const int THEM_MAX = 200;                // đèn đề xuất nhiều nhất cho một phòng
        const double DU = 1.1;                   // quy ước: đèn đề xuất phải dư 10 % trên ngưỡng, vì chỗ khuất hẹp giữa các điểm tính có thể thấp hơn số in ra
        const double BIEN_CUA = 2;               // m, quy ước: biển cách cửa thang trong thế là biển của cửa đó, dù gắn phía hành lang
        /// Câu lúc quét nói có chỗ chưa tính hoặc đọc chưa chắc (nền chung và LenhDr.cs viết): còn câu nào thì không được kết luận ĐẠT. Chỉ kể câu người dùng sửa được: kiến trúc nằm trong block, cửa chưa chắc (đang coi là đóng, thiên an toàn) thì chỉ ghi ở lưu ý.
        static readonly Regex CHUA_TINH = new Regex(@"(chưa|không) tính\b(?! là tường)|chưa thuộc vùng nào|dựng thêm|nằm ngoài mọi phòng|không tựa vào tường|đã trừ \d+ buồng", RegexOptions.IgnoreCase);

        // ----- phiên (một bản vẽ một lúc) -----
        public static readonly List<PhongDr> Phong = new List<PhongDr>();
        public static readonly List<LoaiDen> Den = new List<LoaiDen>();
        public static List<ThamSo> Ts = new List<ThamSo>();
        public static string BanVe = "", DauBanVe = "", ThuMucKq = null;
        public static readonly List<string> LuuY = new List<string>(); // việc plugin tự làm: câu của lần đề xuất gần nhất ở đầu, rồi tới câu của lần quét
        public static readonly List<string> LuuYDx = new List<string>(); // phần của lần đề xuất trong LuuY; đề xuất lại, bỏ đề xuất chỉ thay phần này

        public static List<ThamSo> DamBaoThamSo() { if (Ts.Count == 0) Ts = TaoMacDinh(); return Ts; }

        /// Số liệu đang giữ quét từ bản vẽ khác.
        public static bool KhacBanVe(string banVe) { return BanVe.Length > 0 && !string.Equals(BanVe, banVe ?? "", StringComparison.OrdinalIgnoreCase); }

        /// Kết quả một lần quét, thay hết phòng cũ. loaiDen: các mã đèn có trên bản vẽ, kèm thông số nhớ từ lần trước nếu có (null = tự lập từ các phòng).
        /// Cùng bản vẽ: loại phòng, bề rộng sửa tay theo phòng cũ sang phòng mới chứa nó; thông số đèn, tham số giữ nguyên. Bản vẽ khác: bỏ hết số cũ.
        public static void DatQuet(string banVe, List<PhongDr> quet, List<LoaiDen> loaiDen)
        {
            LuuY.Clear(); LuuYDx.Clear();
            if (KhacBanVe(banVe))
            {
                if (Phong.Exists(SuaTay) || Den.Exists(DaGo) || Ts.Exists(t => t.Nguon == NguonSo.Nhap)) LuuY.Add("Đã bỏ số liệu gõ tay của " + Path.GetFileName(BanVe) + ": thông số đèn, loại phòng, bề rộng, tham số.");
                Phong.Clear(); Den.Clear(); Ts.Clear();
            }
            int trungDen = 0, trungBien = 0, saiCao = 0;
            foreach (PhongDr p in quet)
            {
                foreach (TbDr d in p.Den) if (!double.IsNaN(d.Cao) && !(d.Cao >= CAO_MIN && d.Cao <= CAO_MAX)) { d.Cao = double.NaN; saiCao++; }
                trungDen += BoTrung(p.Den); trungBien += BoTrung(p.BienBao);
                p.Tim = TimDuong.Tim(p.Bien, p.Lo);
                PhanLoaiPhong.Xet(p);
            }
            if (trungDen + trungBien > 0) LuuY.Add("Đã bỏ " + trungDen + " đèn, " + trungBien + " biển vẽ chồng lên cái khác cùng loại (cách nhau dưới 5 cm): mỗi chỗ chỉ đếm một.");
            if (saiCao > 0) LuuY.Add(saiCao + " đèn có cao độ trên bản vẽ ngoài khoảng " + V(CAO_MIN) + " – " + V(CAO_MAX) + " m: đang lấy cao lắp ở lưới đèn.");
            // Số sửa tay: phòng mới nào chứa điểm giữa của phòng cũ thì nhận
            foreach (PhongDr cu in Phong.Where(SuaTay).OrderByDescending(c => c.Luoi.Count))
            {
                double[] g = Giua(cu);
                PhongDr m = quet.Find(p => p.Tang == cu.Tang && Chua(p, g[0] + cu.GocX - p.GocX, g[1] + cu.GocY - p.GocY));
                if (m == null) { LuuY.Add(cu.TenDu + ": không còn trong vùng quét, đã bỏ " + MoTaTay(cu) + "."); continue; }
                if (SuaTay(m)) { LuuY.Add(cu.TenDu + ": nay chung phòng với " + m.TenDu + ", đã bỏ " + MoTaTay(cu) + "."); continue; }
                m.LoaiTay = cu.LoaiTay; m.RongTay = cu.RongTay;
            }
            int soDx = Phong.Sum(p => p.DeXuat.Count);
            if (soDx > 0) LuuY.Add("Đã bỏ " + soDx + " đèn đề xuất của lần tính trước: đèn nào đã vẽ thì nay đếm theo bản vẽ.");
            Phong.Clear(); Phong.AddRange(quet);

            List<LoaiDen> moi = new List<LoaiDen>(loaiDen ?? new List<LoaiDen>());
            foreach (string ma in quet.SelectMany(p => p.Den).Select(d => d.Ma))
                if (!moi.Exists(d => CungMa(d.Ma, ma))) moi.Add(CungMa(ma, "DEN_SUCO") ? new LoaiDen() : new LoaiDen { Ma = ma, Ten = ma });
            if (moi.Count == 0) moi.Add(new LoaiDen()); // chưa có đèn nào: vẫn cần một loại để đề xuất
            List<string> nho = new List<string>();
            foreach (LoaiDen d in moi)
            {
                LoaiDen cu = Den.Find(x => CungMa(x.Ma, d.Ma));
                if (cu == null) { if (DaGo(d)) nho.Add(d.Ten); continue; }
                d.Ten = cu.Ten; d.Phi = cu.Phi; d.Beta = cu.Beta; d.I0 = cu.I0; d.Bang = cu.Bang; d.Cao = cu.Cao;
            }
            foreach (LoaiDen cu in Den) if (DaGo(cu) && !moi.Exists(d => CungMa(d.Ma, cu.Ma))) LuuY.Add("Không còn đèn " + cu.Ten + " trong vùng quét, đã bỏ thông số của nó.");
            if (nho.Count > 0) LuuY.Add("Thông số đèn lấy theo lần gõ trước (nhớ theo mã), khác hãng thì gõ lại: " + string.Join(", ", nho.ToArray()) + ".");
            Den.Clear(); // dòng đầu là loại dùng cho đèn đề xuất
            Den.AddRange(moi.OrderBy(d => CungMa(d.Ma, "DEN_SUCO") ? 0 : 1).ThenBy(d => d.Ma, StringComparer.OrdinalIgnoreCase));
            PinTheoMau();

            int soMay = quet.Count(p => p.Loai != LoaiPhong.KhongCan);
            LuuY.Add("Quét " + quet.Count + " phòng, " + soMay + " phòng phải xét. Loại phòng do máy chọn theo tên, hình dạng và khoảng cách tới lối ra (5.1.1): soát cột Loại.");
            List<string> ro = quet.Where(p => p.ChuaRo && p.LoaiTay == null).Select(p => p.TenDu).ToList();
            if (ro.Count > 0) LuuY.Add("Chưa rõ có phải lắp đèn không (chỉ cảnh báo, lý do ghi ở cột xếp loại): " + string.Join(", ", ro.ToArray()) + ".");
            BanVe = banVe ?? "";
        }

        /// Thời gian sáng chưa gõ tay thì theo pin ngắn nhất của các mẫu đèn đang có; không mẫu nào có số thì để trống.
        public static void PinTheoMau()
        {
            ThamSo t = Tim(DamBaoThamSo(), "DR_PIN"); if (t.Nguon == NguonSo.Nhap) return;
            double pin = ThuVienDen.PinNganNhat(Den); t.GiaTri = double.IsNaN(pin) ? "" : SoVn.VietGon(pin, 0); t.Nguon = double.IsNaN(pin) ? NguonSo.MacDinh : NguonSo.Tinh;
        }

        /// Bỏ block vẽ chồng (chép hai lần), nếu không độ rọi bị cộng đôi. Trả số cái đã bỏ.
        static int BoTrung(List<TbDr> ds)
        {
            int n = ds.Count;
            for (int i = n - 1; i > 0; i--)
            {
                TbDr a = ds[i];
                if (ds.FindIndex(0, i, b => CungMa(a.Ma, b.Ma) && a.TrongPhong == b.TrongPhong && a.Cao.Equals(b.Cao) && Math.Abs(a.X - b.X) < 0.05 && Math.Abs(a.Y - b.Y) < 0.05) >= 0) ds.RemoveAt(i);
            }
            return n - ds.Count;
        }

        static bool CungMa(string a, string b) { return string.Equals(a, b, StringComparison.OrdinalIgnoreCase); }
        static bool SuaTay(PhongDr p) { return p.LoaiTay != null || p.RongTay.Trim().Length > 0; }
        static bool DaGo(LoaiDen d) { return (d.Phi + d.Beta + d.I0 + d.Bang).Trim().Length > 0 || d.Cao.Trim() != CAO_QUY_UOC; }
        static string MoTaTay(PhongDr p)
        {
            return (p.LoaiTay != null ? "loại sửa tay \"" + PhanLoaiPhong.TEN[(int)p.LoaiTay.Value] + "\"" : "") + (p.LoaiTay != null && p.RongTay.Trim().Length > 0 ? ", " : "") + (p.RongTay.Trim().Length > 0 ? "bề rộng sửa tay " + p.RongTay.Trim() + " m" : "");
        }

        static bool Chua(PhongDr p, double x, double y) { return TimDuong.Trong(new List<List<double[]>>(p.Lo) { p.Bien }, new double[] { x, y }); }

        /// Điểm trong phòng xa ranh nhất: đứng yên khi quét lại, luôn nằm trong phòng.
        static double[] Giua(PhongDr p)
        {
            double[] g = null;
            foreach (double[] d in p.Luoi) if (g == null || d[2] > g[2] + 1e-6 || Math.Abs(d[2] - g[2]) <= 1e-6 && TinhDoRoi.SoDiem(d, g) < 0) g = d;
            return g ?? (p.Bien.Count > 0 ? p.Bien[0] : new double[] { 0, 0 });
        }

        // ----- tham số -----
        static double H(string khoa) { return HangSo.So(DU_LIEU, khoa); }
        static string V(double x) { return SoVn.VietGon(x, 4); }

        static ThamSo O(List<ThamSo> ds, string ma, string nhom, string ten, string ky, string dv, string gt, double min, double max, string canCu, string ghiChu)
        {
            ThamSo t = new ThamSo { Ma = ma, Nhom = nhom, Ten = ten, KyHieu = ky, DonVi = dv, GiaTri = gt, GiaTriMacDinh = gt, Nguon = NguonSo.MacDinh, NguonTrong = gt.Length > 0 ? NguonSo.Thieu : NguonSo.MacDinh, Min = min, Max = max, CanCu = canCu, GhiChu = ghiChu };
            ds.Add(t); return t;
        }

        public static List<ThamSo> TaoMacDinh()
        {
            List<ThamSo> d = new List<ThamSo>();
            const string T = "Tính độ rọi", D = "Đèn đã chọn", B = "Biển exit, chỉ hướng";
            O(d, "DR_MF", T, "Hệ số duy trì", "MF", "", "0,8", 0.1, 1, "quy ước, chưa tra được trị số trong TCVN 13456", "Bụi bẩn, đèn già làm giảm ánh sáng. Có số của hãng thì sửa; 1 = không xét");
            O(d, "DR_BUOC", T, "Bước điểm tính", "", "m", "0,25", 0.1, 1, "quy ước", "Khoảng cách các điểm tính trên sàn; đổi xong phải quét lại để lưới theo bước mới");
            string dai = "chia dải rộng không quá " + V(H("rong_max")) + " m";
            O(d, "DR_RONG_HON", T, "Đường thoát nạn rộng hơn " + V(H("rong_max")) + " m", "", "", dai, double.NaN, double.NaN, TC + "5.1.2, chú thích" + BAN_CHEP, "Chia dải: mỗi dải phải đạt như một đường riêng, chặt hơn. Như khoảng trống: chỉ đòi " + V(H("e_trong")) + " lux").LuaChon = new string[] { dai, "xét như khoảng trống" };
            O(d, "DR_PIN", D, "Thời gian sáng khi mất điện", "t", "min", "", 1, 1440, TC + "4.5", "Theo catalogue. Ít nhất " + V(H("pin_min")) + " min");
            string trong = V(H("z_trong")) + " (chiếu sáng từ bên trong)";
            O(d, "DR_BIEN_Z", B, "Hằng số Z của biển", "Z", "", trong, double.NaN, double.NaN, TC + "5.2.7", "Biển hộp đèn: chiếu sáng từ bên trong").LuaChon = new string[] { trong, V(H("z_ngoai")) + " (chiếu sáng từ bên ngoài)" };
            O(d, "DR_BIEN_H", B, "Bề cao biển đã chọn", "h_biển", "mm", "", 10, 2000, TC + "5.2.7", "Trống = chỉ in trị số cần");
            O(d, "DR_BIEN_CAO", B, "Cao độ lắp biển", "", "m", "", 0, 20, TC + "5.2.8", "Từ mặt sàn. Trống = chỉ in trị số cần");
            return d;
        }

        public static ThamSo Tim(List<ThamSo> ds, string ma) { return ds.Find(t => t.Ma == ma); }

        /// Bước lưới (m) phần quét dùng để lập PhongDr.Luoi. Ô gõ sai ⇒ trị số mặc định.
        public static double BuocLuoi() { ThamSo t = Tim(DamBaoThamSo(), "DR_BUOC"); return t.NgoaiMien().Length == 0 && t.So() > 0 ? t.So() : SoVn.DocSoNhap(t.GiaTriMacDinh); }

        /// Độ rọi phải có (lux) của phòng, để chọn ngưỡng đạt của bản đồ màu.
        public static double NguongMau(PhongDr p) { return p.Loai == LoaiPhong.PhuongTien ? H("e_phuong_tien") : H("e_trong"); }

        static double Lay(string ma, bool batBuoc, List<string> loi)
        {
            ThamSo t = Tim(DamBaoThamSo(), ma); string n = t.NgoaiMien();
            if (n.Length > 0) { loi.Add(n + " (" + ma + ")."); return double.NaN; }
            if (batBuoc && double.IsNaN(t.So())) loi.Add("Thiếu: " + t.Ten + " (" + ma + ").");
            return t.So();
        }

        /// Đọc một ô số của lưới đèn, lưới phòng: "" khi đọc được hoặc trống (x = NaN), ngược lại lý do. Dùng để tô đỏ ô.
        public static string DocO(string s, string donVi, double min, double max, out double x)
        {
            string loi; x = SoVn.DocO(s, donVi, out loi);
            if (loi.Length == 0 && !double.IsNaN(x) && !(x >= min && x <= max)) loi = "\"" + s.Trim() + "\" ngoài miền [" + V(min) + "; " + V(max) + "]" + (donVi.Length > 0 ? " " + donVi : "");
            if (loi.Length > 0) x = double.NaN;
            return loi;
        }
        public static string DocPhi(string s, out double x) { return DocO(s, "lm", 1, 100000, out x); }
        public static string DocBeta(string s, out double x) { return DocO(s, "°", 5, 170, out x); }
        public static string DocI0(string s, out double x) { return DocO(s, "cd", 0.1, 100000, out x); }
        public static string DocCao(string s, out double x) { return DocO(s, "m", CAO_MIN, CAO_MAX, out x); }
        public static string DocRong(string s, out double x) { return DocO(s, "m", 0.5, 50, out x); }

        /// Quang học và cao lắp của một loại đèn; lỗi ghi vào loi, trả null.
        public static QuangDen Doc(LoaiDen d, out double cao, List<string> loi)
        {
            double phi, beta, i0; int n = loi.Count; string l, ten = d.Ten.Trim().Length > 0 ? d.Ten.Trim() : d.Ma;
            if ((l = DocCao(d.Cao, out cao)).Length > 0 || double.IsNaN(cao)) loi.Add(ten + ": cao lắp " + (l.Length > 0 ? l : "còn trống") + ".");
            if (d.Bang.Trim().Length > 0)
            {
                QuangDen q = QuangDen.TuBang(d.Bang, out l);
                if (l.Length > 0) loi.Add(ten + ": bảng cường độ " + l + ".");
                return loi.Count > n ? null : q;
            }
            if ((l = DocPhi(d.Phi, out phi)).Length > 0) loi.Add(ten + ": quang thông Φ " + l + ".");
            if ((l = DocBeta(d.Beta, out beta)).Length > 0) loi.Add(ten + ": góc chùm β " + l + ".");
            if ((l = DocI0(d.I0, out i0)).Length > 0) loi.Add(ten + ": cường độ I0 " + l + ".");
            if (loi.Count == n && (double.IsNaN(beta) || double.IsNaN(phi) && double.IsNaN(i0)))
                loi.Add(ten + ": thiếu " + (double.IsNaN(beta) ? "góc chùm β" : "") + (double.IsNaN(beta) && double.IsNaN(phi) && double.IsNaN(i0) ? " và " : "") + (double.IsNaN(phi) && double.IsNaN(i0) ? "quang thông Φ hoặc cường độ I0" : "") + ", lấy ở catalogue, chế độ sự cố (hoặc nhập bảng cường độ theo góc).");
            return loi.Count > n ? null : double.IsNaN(i0) ? QuangDen.TuQuangThong(phi, beta) : QuangDen.TuCuongDo(i0, beta);
        }

        /// Giới hạn cường độ (cd) của Bảng 1 (5.1.5) theo cao lắp H (m).
        public static double GioiHanLoa(double cao)
        {
            object[] h = DocJson.Mang(DocJson.Lay(DocJson.Obj(DocJson.Lay(DocJson.Obj(DocJson.Doc(TimDuLieu.FileDuLieu(DU_LIEU))), "bang_1")), "hang"));
            foreach (object o in h) { object[] c = DocJson.Mang(o); if (c[0] == null || cao < DocJson.So(c[0]) - 1e-9) return DocJson.So(c[1]); }
            throw new InvalidDataException("File " + DU_LIEU + ": bang_1 thiếu hàng cuối.");
        }

        // ----- tính -----
        class SoLieu { public double Mf, Buoc; public Dictionary<string, QuangDen> Q = new Dictionary<string, QuangDen>(StringComparer.OrdinalIgnoreCase); public Dictionary<string, double> Cao = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase); }

        static SoLieu DocSoLieu(List<string> loi)
        {
            SoLieu s = new SoLieu { Mf = Lay("DR_MF", true, loi), Buoc = Lay("DR_BUOC", true, loi) };
            foreach (LoaiDen d in Den) { double cao; s.Q[d.Ma] = Doc(d, out cao, loi); s.Cao[d.Ma] = cao; }
            foreach (PhongDr p in Phong)
            {
                double r; string l = DocRong(p.RongTay, out r);
                if (l.Length > 0) loi.Add(p.TenDu + ": bề rộng " + l + ".");
            }
            if (Phong.Count == 0) { loi.Clear(); loi.Add("Chưa có phòng nào: quét mặt bằng trước."); }
            return s;
        }

        static List<DenTinh> DenCo(PhongDr p, SoLieu s) { return p.Den.Select(d => new DenTinh { X = d.X, Y = d.Y, H = double.IsNaN(d.Cao) ? s.Cao[d.Ma] : d.Cao, Q = s.Q[d.Ma] }).OrderBy(d => d.X).ThenBy(d => d.Y).ThenBy(d => d.H).ToList(); }
        static DenTinh DenThem(double[] v, SoLieu s) { return new DenTinh { X = v[0], Y = v[1], H = s.Cao[Den[0].Ma], Q = s.Q[Den[0].Ma] }; }
        static List<DenTinh> DenHet(PhongDr p, SoLieu s) { return DenCo(p, s).Concat(p.DeXuat.Select(v => DenThem(v, s))).ToList(); }
        static bool Thay(PhongDr p, double ax, double ay, double bx, double by) { return p.Thay == null || p.Thay(ax, ay, bx, by); }
        static double E(PhongDr p, List<DenTinh> den, double mf, double x, double y) { return TinhDoRoi.Tong(den, mf, (i, a, b) => Thay(p, den[i].X, den[i].Y, a, b), x, y); }

        /// Hàm độ rọi (lux) tại điểm (x, y) của một phòng, kể cả đèn đề xuất: đưa vào LuoiDiem.Tinh để vẽ bản đồ màu. Số liệu chưa đủ ⇒ null.
        public static Func<double, double, double> HamDoRoi(PhongDr p)
        {
            List<string> loi = new List<string>(); SoLieu s = DocSoLieu(loi);
            if (loi.Count > 0) return null;
            List<DenTinh> den = DenHet(p, s);
            return (x, y) => E(p, den, s.Mf, x, y);
        }

        /// Điểm nằm trong phòng và không nằm trong thân cột, tường: từ đó thấy được điểm lưới gần nhất (bộ quét chỉ lấy điểm lưới ngoài tường).
        static bool DiDuoc(PhongDr p, double x, double y)
        {
            if (!Chua(p, x, y)) return false;
            if (p.Thay == null || p.Luoi.Count == 0) return true;
            double[] g = null; double m = double.MaxValue;
            foreach (double[] d in p.Luoi) { double c = (d[0] - x) * (d[0] - x) + (d[1] - y) * (d[1] - y); if (c < m) { m = c; g = d; } }
            return m < 1e-12 || p.Thay(x, y, g[0], g[1]);
        }

        /// Số dải khi chia đường rộng w (m) thành các dải bằng nhau không quá 2 m; 1 = đường xét thẳng theo 5.1.2.
        static int SoDai(double w) { double m = H("rong_max"); return w > m + 0.005 ? (int)Math.Ceiling((w - 0.005) / m) : 1; }

        /// Bề rộng mỗi dải đem tính. Gõ rộng hơn số đo: các dải vẫn phải nằm trong nhánh.
        static double RongDai(PhongDr p, double rong) { int n = SoDai(rong); return n > 1 ? Math.Min(rong, p.RongMay) / n : rong; }

        /// Các điểm phải xét của một phòng theo loại. rong: bề rộng đường thoát nạn đem tính. ghiChu: khác rỗng khi phải xét khác luật thường. ngo: số chưa đủ để kết luận, chỉ được cảnh báo.
        static BaiDen LapBai(PhongDr p, double buoc, out double rong, out string ghiChu, out bool ngo)
        {
            BaiDen b = new BaiDen(); ghiChu = ""; ngo = false; double go; DocRong(p.RongTay, out go);
            rong = p.Loai != LoaiPhong.DuongThoatNan ? double.NaN : double.IsNaN(go) ? p.RongMay : go;
            if (p.Loai == LoaiPhong.KhongCan) return b;
            if (p.Loai == LoaiPhong.PhuongTien) { foreach (double[] t in p.PhuongTien) b.Diem.Add(new DiemXet { X = t[0], Y = t[1], Can = H("e_phuong_tien") }); }
            else
            {
                b.TySoMax = H("ty_so_max"); ThamSo c = Tim(DamBaoThamSo(), "DR_RONG_HON"); int soDai = SoDai(rong); // 5.1.2 cho đường rộng hơn 2 m hai cách, mặc định cách chặt hơn
                bool chonTrong = soDai > 1 && c.GiaTri == c.LuaChon[1], nhuTrong = chonTrong && p.Tim.TrueForAll(t => SoDai(t.Rong) > 1); // nhánh không quá 2 m thì bắt buộc theo 5.1.2
                if (!double.IsNaN(go) && Math.Abs(go - p.RongMay) > 0.005) ghiChu = "Bề rộng gõ tay " + V(go) + " m, số đo trên bản vẽ " + V(p.RongMay) + " m: số dải (" + soDai + ") theo số gõ, các dải nằm trong phần đo được.";
                if (soDai > 1)
                    ghiChu += (ghiChu.Length > 0 ? " " : "") + "Đường rộng " + V(rong) + " m, lớn hơn " + V(H("rong_max")) + " m: đã xét như " + (nhuTrong ? "khoảng trống, không đòi trung bình dọc tim" : soDai + " dải rộng " + V(Math.Round(RongDai(p, rong), 2)) + " m, mỗi dải là một đường, số in ra là của dải thấp nhất")
                        + (chonTrong && !nhuTrong ? "; không xét như khoảng trống được vì có nhánh rộng không quá " + V(H("rong_max")) + " m" : "") + ". Chú thích của 5.1.2 cho chọn cách xét" + BAN_CHEP + ".";
                if (p.Loai == LoaiPhong.DuongThoatNan && p.Tim.Count > 0 && !nhuTrong)
                {
                    b.CanTb = H("e_tim"); double can = H("e_tim") * H("ty_le_e_dai");
                    foreach (NhanhTim t in p.Tim)
                    {
                        int n = Math.Max(1, (int)Math.Ceiling(t.Dai / buoc - 1e-6)); double ux = (t.X1 - t.X0) / t.Dai, uy = (t.Y1 - t.Y0) / t.Dai, w = double.IsNaN(go) ? t.Rong : go; int m = SoDai(w);
                        if (m > 1) w = Math.Min(w, t.Rong); // gõ rộng hơn số đo: các dải vẫn phải nằm trong nhánh
                        double nua = w / m * H("ty_le_dai") / 2;
                        for (int j = 0; j < m; j++)
                        {
                            int dai = m == 1 ? 0 : b.SoDai++; double lech = (j + 0.5 - m / 2.0) * w / m; // tim của dải cách trục đường
                            for (int i = 0; i < n; i++)
                                foreach (double k in new double[] { 0, -1, -0.5, 0.5, 1 }) // tim, rồi hai mép và giữa mỗi nửa của dải giữa
                                {
                                    double l = (i + 0.5) * t.Dai / n, v = lech + k * nua, x = t.X0 + l * ux - v * uy, y = t.Y0 + l * uy + v * ux;
                                    if (DiDuoc(p, x, y)) b.Diem.Add(new DiemXet { X = x, Y = y, Can = can, Tim = k == 0, Deu = k == 0, Dai = dai });
                                }
                            // Hai đầu đường (lùi vào 1 cm cho khỏi chạm tường): chỗ tối nhất hay nằm ở đây. Không vào trung bình, vì trung bình lấy điểm giữa các đoạn đều nhau
                            foreach (double l in new double[] { 0.01, t.Dai - 0.01 })
                                foreach (double k in new double[] { 0, -1, -0.5, 0.5, 1 })
                                {
                                    double v = lech + k * nua, x = t.X0 + l * ux - v * uy, y = t.Y0 + l * uy + v * ux;
                                    if (DiDuoc(p, x, y)) b.Diem.Add(new DiemXet { X = x, Y = y, Can = can, Deu = k == 0, Dai = dai });
                                }
                        }
                    }
                    double vien = H("vien_bo"); // sàn ngoài mọi nhánh (sảnh bên, đoạn rẽ ngắn): không có tim để chấm, xét như khoảng trống
                    foreach (double[] d in p.Luoi.FindAll(d => d[2] >= vien - 1e-9).Concat(TimDuong.VienLoi(p.Bien, p.Lo, vien, buoc)))
                        if (!TimDuong.TrongNhanh(p.Tim, d, t => SoDai(double.IsNaN(go) ? t.Rong : go) > 1) && DiDuoc(p, d[0], d[1])) b.Diem.Add(new DiemXet { X = d[0], Y = d[1], Can = H("e_trong"), Deu = true, Phinh = true });
                }
                else
                {
                    if (p.Loai == LoaiPhong.DuongThoatNan && !nhuTrong) { ngo = true; ghiChu = "Không dựng được tim đường: đang xét mọi điểm như khoảng trống, chưa kiểm được mức trung bình dọc tim của 5.1.2."; }
                    List<double[]> loi = p.Luoi.FindAll(d => d[2] >= H("vien_bo") - 1e-9);
                    if (loi.Count == 0) { ngo = true; loi = p.Luoi; ghiChu += (ghiChu.Length > 0 ? " " : "") + "Phòng hẹp, bỏ viền " + V(H("vien_bo")) + " m thì không còn điểm nào: đang xét cả phòng, đạt hay không cũng chỉ cảnh báo."; }
                    else foreach (double[] d in TimDuong.VienLoi(p.Bien, p.Lo, H("vien_bo"), buoc)) if (DiDuoc(p, d[0], d[1])) b.Diem.Add(new DiemXet { X = d[0], Y = d[1], Can = H("e_trong"), Deu = true, Mep = true });
                    foreach (double[] d in loi) b.Diem.Add(new DiemXet { X = d[0], Y = d[1], Can = H("e_trong"), Deu = true });
                }
            }
            b.Diem = b.Diem.OrderBy(d => d.X).ThenBy(d => d.Y).ToList();
            return b;
        }

        /// Tính số liệu của phiên, kể cả đèn đề xuất đang có.
        public static KqDoRoi Tinh()
        {
            KqDoRoi kq = new KqDoRoi(); SoLieu s = DocSoLieu(kq.Loi);
            double pin = Lay("DR_PIN", false, kq.Loi), z = Lay("DR_BIEN_Z", true, kq.Loi), hBien = Lay("DR_BIEN_H", false, kq.Loi), caoBien = Lay("DR_BIEN_CAO", false, kq.Loi);
            if (kq.Loi.Count > 0) return kq;
            SoTinh so = kq.So = new SoTinh();
            so.TieuDe = "Thuyết minh tính độ rọi đèn sự cố, biển chỉ dẫn thoát nạn"; so.HangMuc = TEN; so.BanVe = BanVe; so.CheDo = BanVe.Length == 0 ? "Nhập tay" : "Theo bản vẽ"; so.DsThamSo = DamBaoThamSo();
            BangKq bPh = new BangKq { Ten = "ĐỘ RỌI TỪNG PHÒNG", Cot = new string[] { "Phòng", "Loại", "Rộng (m)", "Đèn có", "Đèn thêm", "TB dọc tim (lux)", "Nhỏ nhất (lux)", "Lớn / nhỏ", "Kết luận" } };
            BangKq bBien = new BangKq { Ten = "BIỂN CHỈ DẪN", Cot = new string[] { "Phòng", "Số biển", "Nhìn xa nhất L (m)", "Bề cao cần (mm)", "Hai biển cách nhau (m)" } };
            VietDen(so, s);
            foreach (PhongDr p in Phong)
            {
                if (p.Loai == LoaiPhong.KhongCan) continue;
                kq.Phong.Add(TinhPhong(p, s, so, bPh, Phong.Count(q => q.TenDu == p.TenDu) > 1 ? p.TenDu + " #" + (Phong.IndexOf(p) + 1) : p.TenDu));
            }
            if (kq.Phong.Count == 0) so.ThemKiem("Phòng phải xét", "có ít nhất một phòng", "không có", false, true, TC + "5.1.1").GhiChu = "Không phòng nào được xếp loại phải có đèn: soát cột Loại.";
            VietBien(kq, so, bBien, z, hBien, caoBien);
            // Số không do người dùng gõ là pin của mẫu ĐÈN đã chọn, chưa nói gì về biển
            ThamSo tPin = Tim(DamBaoThamSo(), "DR_PIN"); bool theoMau = !double.IsNaN(pin) && tPin.Nguon != NguonSo.Nhap, thieuBien = theoMau && Phong.Exists(p => p.BienBao.Count > 0);
            List<string> chuaPin = theoMau ? Den.Where(d => { MauDen m = ThuVienDen.Tim(d); return m == null || double.IsNaN(m.Pin); }).Select(d => "đèn " + d.Ten).ToList() : new List<string>(); // đèn gõ tay: pin của mẫu khác không nói thay
            if (chuaPin.Count == Den.Count) chuaPin.Clear(); // không đèn nào theo mẫu
            if (thieuBien) chuaPin.Add("biển");
            string mauPin = string.Join(", ", Den.Select(ThuVienDen.Tim).Where(m => m != null && !double.IsNaN(m.Pin)).Select(m => m.Ten).Distinct().ToArray());
            tPin.CanCu = (theoMau && mauPin.Length > 0 ? "số của hãng, mẫu " + mauPin + "; mức phải đạt: " : "") + TC + "4.5";
            PhepKiem k = so.ThemKiem("Thời gian sáng khi mất điện", "t ≥ " + V(H("pin_min")) + " min", double.IsNaN(pin) ? "chưa nhập" : V(pin) + " min", pin >= H("pin_min") - 1e-9 && chuaPin.Count == 0, !(pin < H("pin_min") - 1e-9), TC + "4.5");
            if (chuaPin.Count > 0) k.GhiChu = "Mới có pin của mẫu đèn, chưa có pin của " + string.Join(", ", chuaPin.ToArray()) + ": hỏi hãng rồi gõ số nhỏ nhất vào ô \"Thời gian sáng khi mất điện\" (bằng nhau thì gõ thêm \",0\", vd \"180,0\").";
            if (double.IsNaN(pin)) k.GhiChu = "Chọn đèn và biển có pin từ " + V(H("pin_min")) + " min rồi nhập vào ô \"Thời gian sáng khi mất điện\".";
            List<string> quet = LuuY.Except(LuuYDx).ToList(), sot = quet.FindAll(CHUA_TINH.IsMatch);
            if (sot.Count > 0)
            {
                so.ThemKiem("Phần chưa tính của lần quét", "đọc chắc và tính hết mọi phòng, mọi đèn", sot.Count + " điều phải soát", false, true, "").GhiChu = string.Join(" ", sot.ToArray());
                bPh.Them(MucDat.CanhBao, "Phải soát", string.Join("\n", sot.ToArray()));
            }
            so.Bang.Add(bPh); if (bBien.Hang.Count > 0) so.Bang.Add(bBien);

            int them = Phong.Sum(p => p.DeXuat.Count);
            if (them > 0) so.LuuYDau = "Kết quả đã kể " + them + " đèn ĐỀ XUẤT chưa có trên bản vẽ. Chỉ đúng khi các đèn này được lắp.";
            if (sot.Count > 0) so.LuuYDau += (them > 0 ? " " : "") + "Lần quét còn " + sot.Count + " điều chưa tính hoặc đọc chưa chắc, ghi ở phép kiểm \"Phần chưa tính của lần quét\": kết quả chưa phủ hết mặt bằng.";
            so.GhiChu.Add("Chỉ tính ánh sáng chiếu thẳng từ đèn tới sàn, không kể phản xạ từ trần, tường (thiên an toàn). Đèn coi như chiếu thẳng xuống, sáng đều quanh trục đứng; tường và cửa coi như cao tới trần, cửa đóng. Ô trống không cánh coi như mở tới trần: sau ô trống thực tế tối hơn số tính vì có phần tường trên ô.");
            so.GhiChu.Add("Hệ số duy trì, bước điểm tính" + (Den.Exists(d => d.Cao.Trim() == CAO_QUY_UOC) ? ", cao lắp " + CAO_QUY_UOC + " m" : "") + " là quy ước của plugin, không phải trị số tiêu chuẩn: sửa theo thực tế.");
            so.GhiChu.Add("Quang thông, cường độ, góc chùm của đèn là số người dùng nhập theo catalogue ở chế độ sự cố; đổi hãng thì tính lại.");
            so.GhiChu.Add("Độ rọi đủ chưa thay cho vị trí bắt buộc ở 5.1.1: cầu thang, chỗ chuyển hướng, nút giao hành lang, chỗ đổi cao độ, cửa thoát nạn phải có đèn. Soát trên bản vẽ.");
            if (Phong.Exists(p => p.Loai != LoaiPhong.KhongCan && p.Dieu == "5.1.1 a")) so.GhiChu.Add("Buồng thang tính như sàn phẳng ở cao độ tầng: chiếu nghỉ và bậc thang phải soát riêng.");
            List<string> tay = Phong.Where(SuaTay).Select(p => p.TenDu + ": " + MoTaTay(p) + " (máy: " + PhanLoaiPhong.TEN[(int)p.LoaiMay] + (double.IsNaN(p.RongMay) ? "" : ", rộng " + V(p.RongMay) + " m") + ")").ToList();
            if (tay.Count > 0) so.GhiChu.Add("Sửa tay khác số máy đọc: " + string.Join("; ", tay.ToArray()) + ".");
            List<string> bo = Phong.Where(p => p.Loai == LoaiPhong.KhongCan).Select(p => p.TenDu + (p.LoaiTay != null ? " (người dùng chọn)" : p.LyDo.Length > 0 ? " (" + p.LyDo + ")" : "")).ToList();
            if (bo.Count > 0) so.GhiChu.Add("Không xét " + bo.Count + " phòng: " + string.Join("; ", bo.ToArray()) + ".");
            so.GhiChu.AddRange(quet.Except(sot).Select(c => "Lúc quét: " + c));
            return kq;
        }

        static void VietDen(SoTinh so, SoLieu s)
        {
            const string N = "Cường độ sáng của đèn";
            foreach (LoaiDen d in Den)
            {
                QuangDen q = s.Q[d.Ma]; double cao = s.Cao[d.Ma], phi, beta; DocPhi(d.Phi, out phi); DocBeta(d.Beta, out beta);
                if (q.Cach == QuangDen.CachI.Bang)
                    so.ThemBuoc(N, d.Ten, "I(θ) nội suy thẳng theo bảng của hãng", "θ: góc từ phương thẳng đứng, độ; I: cd", d.Bang.Trim(), "I(0) = " + V(q.I0), "cd", "catalogue hãng");
                else
                {
                    so.ThemBuoc(N, d.Ten + ": số mũ phân bố", "I(θ) = I0·cos^m θ, m = −ln 2 / ln cos(β/2)", "β: góc chùm, tại đó I còn một nửa, độ", "−ln 2 / ln cos(" + V(beta / 2) + "°)", V(q.M), "", "Vật lý: mô hình cos mũ m");
                    if (q.Cach == QuangDen.CachI.QuangThong)
                        so.ThemBuoc(N, d.Ten + ": cường độ ngay dưới đèn", "I0 = (m + 1)·Φ / (2π)", "Φ: quang thông chế độ sự cố, lm", "(" + V(q.M) + " + 1)·" + V(phi) + " / (2π)", V(q.I0), "cd", "Vật lý: Φ = ∫ I dΩ trên nửa cầu dưới");
                    else so.ThemBuoc(N, d.Ten + ": cường độ ngay dưới đèn", "I0", "cd", "theo catalogue", V(q.I0), "cd", "catalogue hãng");
                }
                MauDen mau = ThuVienDen.Tim(d);
                if (mau != null && mau.HaiDau) so.ThemKiem("Mô hình đèn: " + d.Ten, "một chùm sáng chiếu thẳng xuống", "đèn hai đầu", false, true, "catalogue hãng").GhiChu = "Đèn hai đầu chiếu lệch về hai phía, phép tính đang coi là một chùm đều quanh trục đứng: độ rọi chỉ để tham khảo, soát lại bằng phần mềm của hãng.";
                if (q.ThieuGoc) so.ThemKiem("Bảng cường độ: " + d.Ten, "có số tới 90°", "tới " + V(q.GocCuoi) + "°", false, true, "catalogue hãng").GhiChu = "Ngoài " + V(q.GocCuoi) + "° đang coi như không có sáng, độ rọi ở xa và phép kiểm lóa chưa đủ số: bổ sung bảng của hãng.";
                // Sàn ngang chỉ xét góc 60° – 90°, thang bộ và đường dốc xét mọi góc: mỗi bên một phép kiểm, theo đèn thấp nhất của bên đó
                double im = TinhDoRoi.Len(q.IMax(0, 90), 1), i69 = TinhDoRoi.Len(q.IMax(H("loa_goc_tu"), 90), 1); string goc = V(H("loa_goc_tu")) + "° đến 90°";
                Func<bool, List<double>> cacCao = c => Phong.Where(p => PhanLoaiPhong.Doc(p) == c).SelectMany(p => p.Den.Where(t => t.TrongPhong && CungMa(t.Ma, d.Ma)).Select(t => double.IsNaN(t.Cao) ? cao : t.Cao).Concat(p.DeXuat.Where(v => d == Den[0]).Select(v => cao))).ToList();
                List<double> ngang = cacCao(false), doc = cacCao(true);
                if (ngang.Count + doc.Count == 0) ngang.Add(cao); // chưa có đèn nào: soát trước mẫu đèn
                foreach (List<double> caos in new List<double>[] { ngang, doc })
                {
                    if (caos.Count == 0) continue;
                    bool moi = caos == doc; double h = caos.Min(), gh = GioiHanLoa(h), i = moi ? im : i69; bool dat = i <= gh + 1e-9;
                    PhepKiem k = so.ThemKiem("Lóa: " + d.Ten + (moi ? ", ở cầu thang bộ, đường dốc" : ""), "I ở " + (moi ? "mọi góc" : "góc " + goc) + " ≤ " + V(gh) + " cd (cao lắp " + V(h) + " m)", "lớn nhất " + V(i) + " cd", dat && !q.ThieuGoc, dat, TC + "5.1.5, Bảng 1; góc đo từ phương thẳng đứng hướng xuống" + BAN_CHEP);
                    k.GhiChu = (dat && q.ThieuGoc ? "Bảng cường độ dừng ở " + V(q.GocCuoi) + "°: chưa đủ số để nói đạt. " : "") + (!moi && dat && im > gh + 1e-9 ? "Góc nhỏ hơn " + V(H("loa_goc_tu")) + "° đèn này tới " + V(im) + " cd: không lắp ở cầu thang bộ, đường dốc, vì ở đó phải xét mọi góc." : "");
                }
            }
        }

        static KqPhongDr TinhPhong(PhongDr p, SoLieu s, SoTinh so, BangKq bang, string ten)
        {
            KqPhongDr r = new KqPhongDr { P = p, Ten = ten }; string gc; bool ngo; int dau = so.Kiem.Count;
            r.Bai = LapBai(p, s.Buoc, out r.Rong, out gc, out ngo);
            List<DenTinh> den = DenHet(p, s);
            r.E = r.Bai.Diem.Select(d => E(p, den, s.Mf, d.X, d.Y)).ToArray();
            KqXet x = r.Xet = r.Bai.Xet(r.E);
            bool cb = p.ChuaRo && p.LoaiTay == null; int soDai = SoDai(r.Rong), phinh = r.Bai.Diem.Count(d => d.Phinh);
            int co = p.Den.Count(d => d.TrongPhong), them = p.DeXuat.Count;
            string nhom = "Độ rọi trên sàn", loaiTen = p.TenLoai, dieu = p.LoaiTay != null || p.Dieu.Length == 0 ? "5.1.1" : p.Dieu;

            PhepKiem k = so.ThemKiem(ten + ": có đèn sự cố", "có đèn trong phòng", co + " đèn" + (them > 0 ? " + " + them + " đèn đề xuất" : ""), co + them > 0, cb, TC + dieu);
            k.GhiChu = !cb && p.LoaiTay != null ? "Loại phòng do người dùng chọn." : p.LyDo.Length > 0 ? "Căn cứ xếp loại: " + p.LyDo + "." : "";
            if (r.Bai.Diem.Count == 0) so.ThemKiem(ten + ": điểm tính", "có điểm để tính", "không có", false, true, "").GhiChu = p.Loai == LoaiPhong.PhuongTien ? "Không đọc được phương tiện PCCC nào trong phòng này: soát cột Loại." : "Không lập được điểm tính trong phòng này: soát ranh phòng.";
            else
            {
                DiemXet xau = r.Bai.Diem[x.IMin];
                VietDiem(so, nhom, ten + ": điểm thấp nhất", p, den, s.Mf, xau, r.E[x.IMin], p.Loai == LoaiPhong.PhuongTien ? "5.1.6" : x.SoTim > 0 && !xau.Phinh ? "5.1.2" : "5.1.3");
                if (x.SoTim > 0)
                {
                    double tong = 0; int n = 0; for (int i = 0; i < r.E.Length; i++) if (r.Bai.Diem[i].Tim && r.Bai.Diem[i].Dai == x.DaiXau) { tong += r.E[i]; n++; }
                    double nhoTim = TinhDoRoi.Xuong(x.EMin, 2);
                    so.ThemBuoc(nhom, ten + ": trung bình dọc tim" + (soDai > 1 ? ", dải thấp nhất" : ""), "E_tb = ΣE / n", "n: số điểm trên tim, cách nhau không quá " + V(s.Buoc) + " m", V(tong) + " / " + n + " = " + V(tong / n) + ", làm tròn xuống", V(x.Tb), "lux", TC + "5.1.2");
                    so.ThemKiem(ten + ": trung bình dọc tim", "E_tb ≥ " + V(H("e_tim")) + " lux", V(x.Tb) + " lux; nhỏ nhất dọc tim " + V(nhoTim) + " lux", x.DatTb, cb, TC + "5.1.2").GhiChu = gc
                        + (nhoTim < H("e_tim") - 1e-9 ? (gc.Length > 0 ? " " : "") + "Kết luận theo chữ của điều khoản là trung bình; hình A.2 (tham khảo) ghi dọc tim không nhỏ hơn " + V(H("e_tim")) + " lux" + BAN_CHEP + "." : "");
                    so.ThemKiem(ten + ": dải giữa rộng " + V(RongDai(p, r.Rong) * H("ty_le_dai")) + " m" + (soDai > 1 ? " của mỗi dải" : "") + (phinh > 0 ? " và phần phình ra" : ""), "mọi điểm ≥ " + V(xau.Can) + " lux", "nhỏ nhất " + V(x.Min) + " lux", x.DatMin, cb, TC + "5.1.2" + (phinh > 0 ? ", 5.1.3" : "")).GhiChu = gc
                        + (phinh > 0 ? (gc.Length > 0 ? " " : "") + "Kể cả " + phinh + " điểm ở phần đường phình ra ngoài các nhánh (sảnh bên, đoạn rẽ ngắn), cách ranh từ " + V(H("vien_bo")) + " m, xét như khoảng trống." : "");
                }
                else if (p.Loai == LoaiPhong.PhuongTien)
                    so.ThemKiem(ten + ": sàn chỗ đặt phương tiện PCCC", "≥ " + V(H("e_phuong_tien")) + " lux", "nhỏ nhất " + V(x.Min) + " lux (" + r.E.Length + " chỗ)", x.DatMin, cb, TC + "5.1.6");
                else
                {
                    double[] eLoi = r.E.Where((e, i) => !r.Bai.Diem[i].Mep).ToArray(); r.TbLoi = TinhDoRoi.Xuong(eLoi.Average(), 2);
                    so.ThemBuoc(nhom, ten + ": trung bình vùng lõi", "E_tb = ΣE / n", r.E.Length == p.Luoi.Count ? "n: số điểm lưới của cả phòng" : "n: số điểm lưới cách ranh từ " + V(H("vien_bo")) + " m", V(eLoi.Sum()) + " / " + eLoi.Length + " = " + V(eLoi.Average()) + ", làm tròn xuống", V(r.TbLoi), "lux", TC + "5.1.3");
                    // Trung bình chỉ in: mọi điểm từ 0,5 lux thì trung bình cũng từ 0,5 lux
                    so.ThemKiem(ten + ": mọi điểm vùng lõi", "mọi điểm ≥ " + V(H("e_trong")) + " lux", "nhỏ nhất " + V(x.Min) + " lux", x.DatMin && !ngo, cb || ngo, TC + "5.1.3, hình A.3" + BAN_CHEP + ". Chữ điều khoản nhắc cả \"trung bình\" lẫn \"mọi điểm\": so trị nhỏ nhất, cách an toàn hơn").GhiChu
                        = gc + (x.DatMin ? "" : (gc.Length > 0 ? " " : "") + x.SoThieu + " / " + r.E.Length + " điểm dưới ngưỡng.");
                }
                if (!double.IsNaN(x.TySo))
                {
                    string ts = double.IsInfinity(x.TySo) ? "không xác định, có chỗ 0 lux" : V(x.TySo);
                    so.ThemBuoc(nhom, ten + ": độ đồng đều", "E_max / E_min", x.TyPhinh ? "phần đường phình ra, xét riêng như khoảng trống, lux" : x.SoTim > 0 ? "dọc tim đường, lux" : "trong vùng lõi, lux", V(x.EMax) + " / " + V(x.EMin), ts, "", TC + "5.1.4");
                    so.ThemKiem(ten + ": lớn nhất / nhỏ nhất", "≤ " + V(H("ty_so_max")), ts, x.DatTySo, cb || ngo, TC + "5.1.4");
                }
            }
            if (p.DeXuatLoi.Length > 0) so.ThemKiem(ten + ": đề xuất đèn", "thêm đèn tới khi đạt", "chưa đạt", false, true, "").GhiChu = p.DeXuatLoi + ".";
            for (int i = dau; i < so.Kiem.Count; i++) if (so.Kiem[i].Muc > r.Muc) r.Muc = so.Kiem[i].Muc;
            bang.Them(r.Muc, ten, loaiTen, double.IsNaN(r.Rong) ? "" : V(r.Rong) + (soDai == 1 ? "" : x.SoTim > 0 ? " (" + soDai + " dải)" : ngo ? "" : " (như khoảng trống)"), co.ToString(), them.ToString(), double.IsNaN(x.Tb) ? double.IsNaN(r.TbLoi) ? "" : V(r.TbLoi) + " (lõi)" : V(x.Tb), double.IsNaN(x.Min) ? "" : V(x.Min),
                double.IsNaN(x.TySo) ? "" : double.IsInfinity(x.TySo) ? "có chỗ 0 lux" : V(x.TySo), SoTinh.ChuMuc(r.Muc));
            return r;
        }

        /// Phép cộng độ rọi tại một điểm: ba đèn góp nhiều nhất in đủ số, phần còn lại in tổng.
        static void VietDiem(SoTinh so, string nhom, string ten, PhongDr p, List<DenTinh> den, double mf, DiemXet d, double e, string dieu)
        {
            List<string> o = new List<string>(); double con = e; int n = 0, thay = 0;
            foreach (DenTinh t in den.Where(t => Thay(p, t.X, t.Y, d.X, d.Y)).OrderByDescending(t => TinhDoRoi.E(t.Q, t.H, d.X - t.X, d.Y - t.Y, mf)))
            {
                double g = TinhDoRoi.E(t.Q, t.H, d.X - t.X, d.Y - t.Y, mf), d2 = t.H * t.H + (d.X - t.X) * (d.X - t.X) + (d.Y - t.Y) * (d.Y - t.Y), c = t.H / Math.Sqrt(d2);
                thay++; if (n >= 3 || g <= 0) continue;
                n++; con -= g; o.Add(V(t.Q.I(c)) + "·" + V(c) + "·" + V(mf) + "/" + V(d2));
            }
            if (thay > n && con > 5e-5) o.Add(V(con) + " (" + (thay - n) + " đèn khác)");
            so.ThemBuoc(nhom, ten, "E = Σ I(θ)·cos θ·MF / D²", "D² = H² + d² (m²); cos θ = H/D; chỉ đèn nhìn thấy điểm đó", (o.Count == 0 ? "không đèn nào chiếu tới" : string.Join(" + ", o.ToArray()) + " = " + V(e)) + "; làm tròn xuống", V(TinhDoRoi.Xuong(e, 2)), "lux", VL + TC + dieu);
        }

        static void VietBien(KqDoRoi kq, SoTinh so, BangKq bang, double z, double hBien, double caoBien)
        {
            so.GhiChu.Add("Nơi khói có thể tụ lại: biển nên lắp thấp hơn trần từ " + V(H("bien_duoi_tran")) + " m (" + TC + "5.2.8); không dùng biển chiếu sáng từ bên ngoài ở đó" + BAN_CHEP + "." + (z == H("z_ngoai") ? " Đang chọn biển chiếu sáng từ bên ngoài: soát chỗ lắp." : ""));
            KqPhongDr xaNhat = null, hoNhat = null; List<string> thieu = new List<string>(), nenCo = new List<string>(), khuat = new List<string>(), thang = new List<string>(), xaBien = new List<string>();
            foreach (PhongDr p in Phong)
            {
                KqPhongDr r = kq.Phong.Find(q => q.P == p); bool duong = p.Loai == LoaiPhong.DuongThoatNan;
                List<TbDr> trong = p.BienBao.FindAll(b => b.TrongPhong);
                if (trong.Count == 0 && duong) thieu.Add(p.TenDu);
                if (p.Dieu == "5.1.1 a" && p.Loai != LoaiPhong.KhongCan) { if (trong.Count == 0 && !BienCanhCua(p)) thang.Add(p.TenDu); }
                else if (trong.Count < p.CuaRa.Count && !duong && p.CuaRa.Count >= 2 && p.LyDoBo.Length == 0) nenCo.Add(p.TenDu + " (" + trong.Count + " / " + p.CuaRa.Count + ")");
                if (p.BienBao.Count == 0 || trong.Count == 0 && !duong) continue;
                if (r == null) r = new KqPhongDr { P = p, Ten = p.TenDu };
                double l = 0; List<double[]> diem = p.Luoi.Count > 0 ? p.Luoi : p.Bien;
                foreach (double[] d in diem)
                {
                    double gan = double.MaxValue;
                    foreach (TbDr b in p.BienBao) { double c = TinhDoRoi.Cach(new double[] { b.X, b.Y }, d); if (c < gan && Thay(p, b.X, b.Y, d[0], d[1])) gan = c; }
                    if (gan == double.MaxValue) r.KhongThay++; else l = Math.Max(l, gan);
                }
                r.Nhin = r.KhongThay == diem.Count ? double.NaN : TinhDoRoi.Len(l, 2);
                int[] doan; r.CachBien = TinhDoRoi.Len(TinhDoRoi.KhoangCachBien(trong.Select(b => new double[] { b.X, b.Y }).ToList(), out doan, g => TimDuong.QuangDuong(p.Bien, p.Lo, new List<double[]> { g })), 2);
                double xa = duong && trong.Count > 0 ? TinhDoRoi.Len(diem.Max(TimDuong.QuangDuong(p.Bien, p.Lo, trong.Select(b => new double[] { b.X, b.Y }).ToList())), 2) : 0; bool quaXa = xa > H("bien_cach_max") + 1e-9;
                if (quaXa) xaBien.Add(V(xa) + " m (" + r.Ten + ")");
                if (r.KhongThay > 0) khuat.Add(r.Ten + " (" + r.KhongThay + " / " + diem.Count + " điểm)");
                if (!double.IsNaN(r.Nhin) && (xaNhat == null || r.Nhin > xaNhat.Nhin)) xaNhat = r;
                if (trong.Count > 1 && (hoNhat == null || r.CachBien > hoNhat.CachBien)) hoNhat = r;
                bang.Them(r.CachBien > H("bien_cach_max") + 1e-9 ? MucDat.KhongDat : r.KhongThay > 0 || quaXa ? MucDat.CanhBao : MucDat.ThongTin, r.Ten, trong.Count.ToString(), double.IsNaN(r.Nhin) ? "không thấy" : V(r.Nhin), double.IsNaN(r.Nhin) ? "" : V(CanBien(r.Nhin, z)), trong.Count > 1 ? V(r.CachBien) : "");
            }
            if (thieu.Count > 0) so.ThemKiem("Biển trên đường thoát nạn", "có biển chỉ dẫn", "chưa có: " + string.Join("; ", thieu.ToArray()), false, false, TC + "5.2.1");
            if (thang.Count > 0) so.ThemKiem("Biển ở lối vào thang bộ", "có biển chỉ dẫn ở mọi lối ra vào", "không thấy: " + string.Join("; ", thang.ToArray()), false, true, TC + "5.2.1").GhiChu = "Trong thang và trong " + V(BIEN_CUA) + " m quanh cửa thang không có biển nào.";
            if (nenCo.Count > 0) so.ThemKiem("Biển ở lối ra của phòng có từ 2 lối ra", "mỗi lối ra một biển chỉ dẫn", "số biển / số lối ra: " + string.Join("; ", nenCo.ToArray()), false, true, TC + "5.2.1").GhiChu = "Có trường hợp được miễn, câu dẫn " + CHUA + ": soát tay.";
            if (bang.Hang.Count == 0) return;
            PhepKiem k;
            if (xaNhat != null)
            {
                double can = CanBien(xaNhat.Nhin, z);
                so.ThemBuoc("Biển chỉ dẫn", "Bề cao nhỏ nhất của biển (" + xaNhat.Ten + ")", "h = L / Z", "L: từ điểm xa nhất tới biển gần nhất nhìn thấy, m; Z: hằng số", V(xaNhat.Nhin) + " / " + V(z) + " = " + V(TinhDoRoi.CaoBien(xaNhat.Nhin, z)) + " m, làm tròn lên", V(can), "mm", TC + "5.2.7");
                k = so.ThemKiem("Bề cao biển", "h_biển ≥ " + V(can) + " mm", double.IsNaN(hBien) ? "chưa nhập" : V(hBien) + " mm", hBien >= can - 1e-9, false, TC + "5.2.7");
                if (double.IsNaN(hBien)) { k.Muc = MucDat.ThongTin; k.GhiChu = "Chọn biển cao ≥ " + V(can) + " mm."; }
            }
            if (hoNhat != null)
                so.ThemKiem("Khoảng cách giữa hai biển (" + hoNhat.Ten + ")", "≤ " + V(H("bien_cach_max")) + " m", V(hoNhat.CachBien) + " m", hoNhat.CachBien <= H("bien_cach_max") + 1e-9, false, TC + "5.2.6").GhiChu = "Đo theo lối đi ngắn nhất giữa hai biển kề nhau trong cùng phòng (5.2.6 không nói cách đo).";
            if (xaBien.Count > 0) so.ThemKiem("Khoảng cách tới biển gần nhất trên đường thoát nạn", "≤ " + V(H("bien_cach_max")) + " m", string.Join("; ", xaBien.ToArray()), false, true, TC + "5.2.6").GhiChu = "5.2.6 chỉ nói khoảng cách giữa hai biển; đi xa hơn thế mà chưa gặp biển nào thì đoạn đó thiếu biển.";
            double a = H("bien_cao_min"), b2 = H("bien_cao_max");
            k = so.ThemKiem("Cao độ lắp biển", "từ " + V(a) + " m đến " + V(b2) + " m", double.IsNaN(caoBien) ? "chưa nhập" : V(caoBien) + " m", caoBien >= a - 1e-9 && caoBien <= b2 + 1e-9, caoBien > b2, TC + "5.2.8");
            if (double.IsNaN(caoBien)) { k.Muc = MucDat.ThongTin; k.GhiChu = "Lắp biển trong khoảng này, hoặc ngay trên cửa nếu cửa cao hơn " + V(b2) + " m."; }
            else if (caoBien > b2) k.GhiChu = "Chỉ được khi lắp ngay trên cửa cao hơn " + V(b2) + " m.";
            if (khuat.Count > 0) so.ThemKiem("Tầm nhìn tới biển", "mọi chỗ thấy ít nhất một biển", "không thấy: " + string.Join("; ", khuat.ToArray()), false, true, TC + "5.2.2").GhiChu = "Chỗ bị che khuất phải có thêm biển chỉ hướng.";
        }

        /// Có biển ở gần một cửa của phòng p, kể cả biển của phòng bên cạnh (gắn phía hành lang).
        static bool BienCanhCua(PhongDr p)
        {
            return Phong.Exists(q => q.Tang == p.Tang && q.BienBao.Exists(b => b.TrongPhong && p.CuaRa.Exists(c => TinhDoRoi.Cach(c, new double[] { b.X + q.GocX - p.GocX, b.Y + q.GocY - p.GocY }) <= BIEN_CUA)));
        }

        static double CanBien(double l, double z) { return TinhDoRoi.Len(TinhDoRoi.CaoBien(l, z) * 1000, 0); }

        // ----- đề xuất -----
        /// Tính lại đèn đề xuất cho mọi phòng (bỏ đề xuất cũ). Mỗi phòng chỉ dựa vào đèn có trên bản vẽ nên không phụ thuộc thứ tự phòng. Trả lỗi số liệu; rỗng = đã chạy, đọc PhongDr.DeXuat, DeXuatLoi, LuuY.
        public static List<string> DeXuat()
        {
            List<string> loi = new List<string>(); SoLieu s = DocSoLieu(loi);
            if (loi.Count > 0) return loi;
            BoDeXuat(); int them = 0, phong = 0; List<string> khong = new List<string>(), gop = new List<string>(), som = new List<string>();
            foreach (PhongDr p in Phong)
            {
                if (p.Loai == LoaiPhong.KhongCan) continue;
                double rong; string gc; bool ngo; BaiDen b = LapBai(p, s.Buoc, out rong, out gc, out ngo);
                if (b.Diem.Count == 0) { p.DeXuatLoi = "không lập được điểm tính trong phòng"; khong.Add(p.TenDu); continue; }
                b.PhaiCoDen = !p.Den.Exists(d => d.TrongPhong);
                List<DenTinh> co = DenCo(p, s); double[] e0 = b.Diem.Select(d => E(p, co, s.Mf, d.X, d.Y)).ToArray();
                bool du = !b.Xet(e0).Dat;
                if (p.ChuaChon)
                {
                    if (du || b.PhaiCoDen) { p.DeXuatLoi = "chưa biết là giếng, ô kỹ thuật hay chỗ người đi nên máy không đặt đèn: chọn Loại phòng rồi đề xuất lại"; gop.Add(p.TenDu); }
                    continue;
                }
                if (du) foreach (DiemXet d in b.Diem) d.Can *= DU;
                List<double[]> vt = (p.ViTri ?? ViTriMacDinh(p, b, s.Buoc)).Select(v => new double[] { v[0], v[1] }).ToList();
                Func<KqDeXuat> tim = () => DeXuatDen.Tim(b, e0, vt, delegate(int i, double x, double y)
                {
                    DenTinh d = DenThem(vt[i], s);
                    return Thay(p, d.X, d.Y, x, y) ? TinhDoRoi.E(d.Q, d.H, x - d.X, y - d.Y, s.Mf) : 0;
                }, THEM_MAX);
                KqDeXuat k = tim(); if (!k.Dat && du) { foreach (DiemXet d in b.Diem) d.Can /= DU; k = tim(); } // không dư nổi thì lấy đúng ngưỡng
                p.DeXuat = k.Chon.Select(i => vt[i]).OrderBy(v => v[0]).ThenBy(v => v[1]).ToList(); p.DeXuatLoi = k.LyDo;
                if (p.DeXuat.Count > 0) { them += p.DeXuat.Count; phong++; }
                if (!k.Dat) khong.Add(p.TenDu + " (" + k.LyDo + ")"); else if (k.DungSom) som.Add(p.TenDu);
            }
            LuuYDx.Add(them > 0 ? "Đề xuất thêm " + them + " đèn ở " + phong + " phòng: soát vị trí rồi hãy vẽ." : khong.Count + gop.Count > 0 ? "Không đề xuất được đèn nào." : "Đèn đang có đã đủ, không phải thêm.");
            if (khong.Count > 0) LuuYDx.Add("Thêm đèn vẫn chưa đạt: " + string.Join("; ", khong.ToArray()) + ".");
            if (gop.Count > 0) LuuYDx.Add("Chưa biết là giếng, ô kỹ thuật hay chỗ người đi, máy không đặt đèn: " + string.Join("; ", gop.ToArray()) + ". Chọn Loại phòng rồi đề xuất lại.");
            if (som.Count > 0) LuuYDx.Add("Phòng lớn, máy dừng sớm, số đèn có thể bớt thêm được: " + string.Join("; ", som.ToArray()) + ".");
            LuuY.InsertRange(0, LuuYDx);
            return loi;
        }

        /// Bỏ mọi đèn đề xuất và câu báo của lần đề xuất; cảnh báo của lần quét giữ nguyên.
        public static void BoDeXuat() { LuuY.RemoveAll(LuuYDx.Contains); LuuYDx.Clear(); foreach (PhongDr p in Phong) { p.DeXuat = new List<double[]>(); p.DeXuatLoi = ""; } }

        static List<double[]> ViTriMacDinh(PhongDr p, BaiDen b, double buoc)
        {
            List<double[]> tim = b.Diem.Where(d => d.Tim).Select(d => new double[] { d.X, d.Y }).ToList();
            if (b.SoDai > 1) // đường chia dải: thêm chỗ trên trục đường, một đèn ở giữa sáng đều hai bên
                foreach (NhanhTim t in p.Tim)
                {
                    int n = Math.Max(1, (int)Math.Ceiling(t.Dai / buoc - 1e-6));
                    for (int i = 0; i < n; i++)
                    {
                        double k = (i + 0.5) / n; double[] v = { t.X0 + k * (t.X1 - t.X0), t.Y0 + k * (t.Y1 - t.Y0) };
                        if (DiDuoc(p, v[0], v[1]) && !tim.Exists(c => TinhDoRoi.Cach(c, v) < 1e-3)) tim.Add(v);
                    }
                }
            if (tim.Count > 0) return tim.Concat(b.Diem.Where(d => d.Phinh).Select(d => new double[] { d.X, d.Y })).ToList();
            List<double[]> xa = p.Luoi.FindAll(d => d[2] >= 0.5 - 1e-9);
            return xa.Count > 0 ? xa : p.Luoi;
        }

        // ----- xuất -----
        /// Một dòng JSON (số InvariantCulture) cho bộ thử và cho AI đọc dòng lệnh.
        public static string KqJson(KqDoRoi kq)
        {
            Dictionary<string, object> o = new Dictionary<string, object>();
            o["phong"] = kq.Phong.Select(r => new Dictionary<string, object> { { "ten", r.Ten }, { "loai", r.P.Loai.ToString() }, { "rong", So(r.Rong) }, { "den", r.P.Den.Count(d => d.TrongPhong) }, { "them", r.P.DeXuat.Count },
                { "e_tb", So(double.IsNaN(r.Xet.Tb) ? r.TbLoi : r.Xet.Tb) }, { "e_min", So(r.Xet.Min) }, { "ty_so", So(r.Xet.TySo) }, { "muc", r.Muc.ToString() } }).ToList();
            o["ket_luan"] = kq.So == null ? null : kq.So.KetLuan().ToString(); o["loi"] = kq.Loi;
            return DocJson.Viet(o);
        }
        static object So(double x) { return double.IsNaN(x) || double.IsInfinity(x) ? null : (object)Math.Round(x, 4); }

        /// Ghi thuyết minh HTML, trả đường dẫn. Muốn có bản đồ màu: gán kq.So.AnhPng, kq.So.ChuThichAnh trước khi gọi.
        public static string GhiThuyetMinh(KqDoRoi kq, string thuMuc)
        {
            string md = TimDuLieu.DocChu(TimDuLieu.FileTriThuc(TRI_THUC));
            return ThuyetMinhHtml.Ghi(kq.So, md == null ? null : MdHtml.LayMuc(md, 9), thuMuc, "DO_ROI_SU_CO");
        }
    }
}
