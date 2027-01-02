// Phép tính 18 — phiên: phòng + thiết bị quét được, thư viện, ồn nền, tham số AT_* ⇒ mức âm từng phòng của hai hệ (còi chuông; loa), phép kiểm, thuyết minh.
// Hai hệ kiểm riêng, không cộng âm của nhau. Công thức, căn cứ: 01_TRI_THUC_TINH/18_AM_THANH_BAO_CHAY.md. Đề xuất thiết bị: DeXuatAmThanh.cs. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.AmThanh
{
    /// Một dòng bảng thiết bị (một mã block); giữ CHỮ như người dùng gõ, đọc số lúc tính.
    public class LoaiTbAm
    {
        public string Ma = "", Ten = ""; public HeAm He; public bool Den;   // Den: có đèn chớp (chỉ còi đèn; đèn của tổ hợp nút ấn là đèn chỉ thị)
        public string Mau = "";                                             // khoá thư viện đang lấy; số khác thư viện thì thuyết minh ghi "người dùng nhập"
        public string Db = "", R = "";                                      // còi, chuông: mức âm (dB) ở cách R (m); loa: độ nhạy 1 W ở 1 m (dB)
        public string Nac = "", CongSuat = "";                              // loa: các nấc công suất "1; 3; 6" (W), nấc đang dùng (W)
        public string Cao = "";                                             // m từ sàn tới đỉnh thiết bị gắn tường; gắn trần để trống = cao trần của phòng
        public string Gan = "Tường";                                        // "Tường" | "Trần"
        public bool GanTran { get { return Gan == "Trần"; } }
    }

    /// Một thiết bị trên mặt bằng. Lệnh quét điền Ma, Khoa, X, Y, Phong; số còn lại phiên tự điền hoặc người dùng gõ.
    public class NguonAm
    {
        public string Ma = "", Khoa = "";       // Khoa: handle của block, để nhận lại ở lần quét sau; thiết bị đề xuất = ""
        public double X, Y;                     // m, gốc cục bộ của mặt bằng, chỗ đem tính (đã kéo khỏi mặt tường vào trong phòng)
        public int Phong = -1;                  // chỉ số trong MatBangAm.Phong; -1 = ngoài mọi phòng
        public string Cao = "", CongSuat = "";  // gõ riêng cho cái này; "" = theo loại
        public string CsDx = "";                // công suất do đề xuất đặt; CongSuat khác nó = người dùng gõ
        public string Nhan = "";                // C1, L1...: phiên đánh số
        public int Mb; public HeAm He;          // phiên điền
        public bool DeXuat;                     // plugin đề xuất, chưa có trên bản vẽ
    }

    public class PhongAm
    {
        public string Ten = "", LyDoBo = "";                    // LyDoBo khác rỗng: bộ nhận vùng xếp ngoài, không kiểm trừ khi Kiem = "Có"
        public double Dt, X, Y;                                 // m²; tâm phòng (m, gốc cục bộ): nhận lại phòng ở lần quét sau
        public List<double[]> Diem = new List<double[]>();      // {x, y} mọi điểm đo trong phòng (tâm ô của LuoiDiem)
        public List<double[]> Tuong = new List<double[]>();     // {x, y} chỗ gắn tường được, đã cách mặt tường; trống = đề xuất dùng Diem
        public bool CoDen;                                      // có đèn chớp báo cháy khác trong phòng (BC_DEN); còi đèn thì phiên tự biết
        // người dùng sửa; "" = theo tên phòng, theo tham số chung
        public string Loai = "", OnNen = "", Ngu = "", CaoTran = "", Kiem = "";     // Loai: mã loại phòng; Ngu, Kiem: "" | "Có" | "Không"
        public string Nhan = "";                                // tên không trùng, phiên đặt
        public bool DaSua { get { return (Loai + OnNen + Ngu + CaoTran + Kiem).Length > 0; } }
        public bool DuocKiem { get { return Kiem == "Có" || Kiem != "Không" && LyDoBo.Length == 0; } }
    }

    public class MatBangAm
    {
        public string Ten = ""; public double GocX, GocY;       // m, cộng vào toạ độ cục bộ thì ra WCS
        public List<PhongAm> Phong = new List<PhongAm>();
        public List<NguonAm> Nguon = new List<NguonAm>();
        /// Nhận danh sách nguồn ds, trả hàm (i, x, y) ⇒ tổng ΔL vách (dB) giữa ds[i] và điểm; +∞ = chặn hẳn. MỌI CỬA COI NHƯ ĐÓNG (5.11.2.1, khu vực ngủ).
        /// null ⇒ không truyền sang phòng khác, trong phòng không có vách.
        public Func<List<NguonAm>, Func<int, double, double, double>> Vach;
    }

    public class LoaiPhongAm { public string Ma, Ten, Goc; public double On; public bool Ngu; public Regex Re, Tru; }      // Tru: tên khớp thì không thuộc loại này dù khớp Re

    public class MauAm { public string Ma, Hang, Loai, DonVi, Gan, Nguon, GhiChu; public HeAm He; public double Db, R; public double[] Nac; public string Ten { get { return Hang + " " + Ma; } } }

    /// Kết quả một phòng, một hệ. Các số đã làm tròn 0,1 dBA về phía bất lợi: chính số này đem so và in ra. −∞ = không nghe thấy.
    public class KqPhongAm
    {
        public int Mb, P, SoTb; public HeAm He; public string Ten = "", LoaiPhong = ""; public bool Ngu;
        public double On, Can, TranTh;                          // ồn nền; mức tín hiệu phải có ở mọi điểm; mức tín hiệu lớn nhất được phép
        public double Min = double.NegativeInfinity, MinTong, Vuot, Max;    // tín hiệu nhỏ nhất, mức tổng ở điểm đó, Min − On; Max: còi = tín hiệu, loa = mức tổng
        public double XMin, YMin, XMax, YMax;
        public MucDat Muc; public string LyDo = "";
    }

    /// Kiểm từng loa (H.4): mức tổng ở cách loa 3 m, cao lắp, cách trần.
    public class KqLoaAm { public NguonAm G; public double Pw, L1, L3, Tong, On, Cao, CachTran = double.NaN; public MucDat Muc; public string LyDo = ""; }

    public enum ThuocG1 { Khong, Co, ThieuSo }

    public class KqAmThanh
    {
        public List<string> Loi = new List<string>();           // khác rỗng ⇒ không có số
        public List<KqPhongAm> Phong = new List<KqPhongAm>();
        public List<KqLoaAm> Loa = new List<KqLoaAm>();
        public ThuocG1 G1; public string CauG1 = "";
        public SoTinh So;
    }

    public static partial class PhienAmThanh
    {
        public const string DU_LIEU = TinhAmThanh.DU_LIEU, TRI_THUC = "18_AM_THANH_BAO_CHAY.md", TEN = "18 · Âm thanh còi, chuông, loa";
        /// Neo nút ? của bảng thiết bị, bảng phòng.
        public static readonly string[] MA_LUOI = { "AT_TB", "AT_TB_DB", "AT_TB_R", "AT_TB_NAC", "AT_TB_P", "AT_TB_CAO", "AT_TB_GAN", "AT_PHONG", "AT_PHONG_LOAI", "AT_PHONG_ON", "AT_PHONG_NGU", "AT_PHONG_TRAN", "AT_PHONG_KIEM" };
        public static readonly string[] CONG_TRINH = { "(chưa chọn)", "Chung cư, nhà và công trình công cộng", "Karaoke, vũ trường, nhà hát, rạp chiếu phim, bệnh viện, nhà dưỡng lão", "Nhà để xe ô tô, xe máy dạng kín",
            "Nhà sản xuất", "Hầm giao thông đường bộ", "Nhà ga hành khách, đề-pô", "Loại khác" };
        const string TC = "TCVN 7568-14:2025 5.11.2.1", QC = "QCVN 10:2025/BCA H.4", QU = "quy ước";
        const double R_MIN = 0.5;               // m, quy ước: tai người không ở gần thiết bị hơn mức này; cũng chặn 20·lg(r) chạy tới vô cực
        const double GAN_LAI = 0.3, PHONG_LAI = 1;  // m, quy ước: thiết bị đề xuất, phòng của lần quét trước lệch không quá mức này là một

        // ----- phiên (một bản vẽ một lúc) -----
        public static readonly List<MatBangAm> Mb = new List<MatBangAm>();
        public static readonly List<LoaiTbAm> Loai = new List<LoaiTbAm>();
        public static List<ThamSo> Ts = new List<ThamSo>();
        public static string BanVe = "", DauBanVe = "", ThuMucKq = null;        // DauBanVe: dấu của lần quét, lệnh đặt cả vào Document.UserData
        public static readonly List<string> LuuY = new List<string>();          // việc plugin tự làm ở lần quét gần nhất
        public static readonly List<string> CanGan = new List<string>();        // lệnh quét điền: chưa thấy thiết bị nào, block nghi chưa có mã. Phải làm trước khi tin kết quả nên trang in lên đầu
        /// Thiết bị đề xuất đã chèn vào bản vẽ mà chưa quét lại: handle của block ⇒ thiết bị. Lệnh vẽ ghi, DatQuet xoá.
        public static readonly Dictionary<string, NguonAm> DaVe = new Dictionary<string, NguonAm>();
        class PhongNho { public double X, Y; public PhongAm P; }
        static readonly List<PhongNho> phongNho = new List<PhongNho>();         // phòng đã sửa tay nhưng không có trong vùng quét gần nhất
        static readonly Dictionary<string, NguonAm> tbNho = new Dictionary<string, NguonAm>();     // "mã|handle" ⇒ thiết bị có cao lắp, công suất riêng nhưng không có trong vùng quét gần nhất

        // ----- dữ liệu JSON -----
        static List<LoaiPhongAm> loaiPhong; static List<MauAm> thuVien; static Dictionary<string, object> json;
        static void DocDuLieu()
        {
            if (json != null) return;
            Dictionary<string, object> o = DocJson.Obj(DocJson.Doc(TimDuLieu.FileDuLieu(DU_LIEU) ?? DU_LIEU));
            List<LoaiPhongAm> lp = new List<LoaiPhongAm>(); List<MauAm> tv = new List<MauAm>();
            foreach (object x in DocJson.Mang(DocJson.Lay(o, "loai_phong")))
            {
                Dictionary<string, object> d = DocJson.Obj(x); string tk = DocJson.Chu(DocJson.Lay(d, "tu_khoa")), tru = DocJson.Chu(DocJson.Lay(d, "tru"));
                lp.Add(new LoaiPhongAm { Ma = DocJson.Chu(DocJson.Lay(d, "ma")), Ten = DocJson.Chu(DocJson.Lay(d, "ten")), Goc = DocJson.Chu(DocJson.Lay(d, "goc")), On = DocJson.So(DocJson.Lay(d, "on")),
                    Ngu = object.Equals(DocJson.Lay(d, "ngu"), true), Re = tk.Length == 0 ? null : new Regex(@"\b(" + tk + @")\b"), Tru = string.IsNullOrEmpty(tru) ? null : new Regex(@"\b(" + tru + @")\b") });
            }
            foreach (object x in DocJson.Mang(DocJson.Lay(o, "thu_vien")))
            {
                Dictionary<string, object> d = DocJson.Obj(x); object[] nac = DocJson.Mang(DocJson.Lay(d, "nac"));
                tv.Add(new MauAm { Ma = DocJson.Chu(DocJson.Lay(d, "ma")), Hang = DocJson.Chu(DocJson.Lay(d, "hang")), Loai = DocJson.Chu(DocJson.Lay(d, "loai")), DonVi = DocJson.Chu(DocJson.Lay(d, "don_vi")),
                    Gan = DocJson.Chu(DocJson.Lay(d, "gan")), Nguon = DocJson.Chu(DocJson.Lay(d, "nguon")), GhiChu = DocJson.Chu(DocJson.Lay(d, "ghi_chu")), He = DocJson.Chu(DocJson.Lay(d, "he")) == "LOA" ? HeAm.Loa : HeAm.Coi,
                    Db = DocJson.So(DocJson.Lay(d, "db")), R = DocJson.So(DocJson.Lay(d, "r")), Nac = nac == null ? null : nac.Select(n => DocJson.So(n)).ToArray() });
            }
            loaiPhong = lp; thuVien = tv; json = o;
        }
        public static List<LoaiPhongAm> DsLoaiPhong() { DocDuLieu(); return loaiPhong; }
        /// Mẫu thiết bị có số của hãng (cho hộp chọn).
        public static List<MauAm> ThuVien(HeAm he) { DocDuLieu(); return thuVien.FindAll(m => m.He == he); }
        /// Các mã block phép tính này nhận (lệnh quét lọc theo danh sách này).
        public static List<string> MaQuet() { DocDuLieu(); return DocJson.Mang(DocJson.Lay(json, "ma_thiet_bi")).Select(x => DocJson.Chu(DocJson.Lay(DocJson.Obj(x), "ma"))).ToList(); }

        /// Loại phòng theo tên: dòng đầu trong bảng khớp từ khoá; không khớp ⇒ KHAC.
        public static LoaiPhongAm LoaiTheoTen(string ten)
        {
            // "trực", "lưu trú", "trọ", "ngũ", "ngữ", "ngừ" đổi chữ trước khi bỏ dấu để không lẫn với trục, lưu trữ, trợ, ngủ
            string t = (ten ?? "").Normalize(System.Text.NormalizationForm.FormC).ToUpperInvariant().Replace("TRỰC", "TRUC BAN").Replace("LƯU TRÚ", "PHONG NGU").Replace("NGŨ", "NAM");
            t = ChuVn.BoDau(Regex.Replace(Regex.Replace(t, @"\bTRỌ\b", "PHONG NGU"), @"\bNG[ƯỪỨỬỮỰ]\b", "NGUW"));
            List<LoaiPhongAm> ds = DsLoaiPhong();
            return ds.Find(l => l.Re != null && l.Re.IsMatch(t) && !(l.Tru != null && l.Tru.IsMatch(t))) ?? ds.Find(l => l.Re == null);
        }
        static readonly Regex GIENG = new Regex(@"^(GIENG )?THANG MAY\b|^GIENG\b|^HOP (KY THUAT|KT)\b|^HOP GEN\b|^TRUC KY THUAT\b");
        /// Tên là chữ thật trên bản vẽ. Vùng không có chữ thì nền chung (QuetPhongTinh.cs) lấy chính lý do bỏ làm tên.
        static bool CoTen(string ten, string lyDo) { return ten.Trim().Length > 0 && !string.Equals(ten.Trim(), lyDo, StringComparison.OrdinalIgnoreCase); }
        /// Lý do bỏ của một vùng: tên thật là giếng thang, hộp kỹ thuật thì không có người phải nghe. Lý do có buồng thang thì giữ: buồng thang có người đi.
        public static string LyDoBoCua(string ten, string lyDo) { return !lyDo.Contains("buồng thang") && CoTen(ten, lyDo) && GIENG.IsMatch(ChuVn.BoDau(ten).ToUpperInvariant()) ? "Giếng thang, hộp kỹ thuật: không có người" : lyDo; }
        public static LoaiPhongAm LoaiCua(PhongAm p) { return DsLoaiPhong().Find(l => l.Ma == p.Loai) ?? LoaiTheoTen(p.Ten); }
        public static bool LaNgu(PhongAm p) { return p.Ngu.Length > 0 ? p.Ngu == "Có" : LoaiCua(p).Ngu; }

        /// Chép số của một mẫu thư viện vào dòng thiết bị (chọn ở hộp chọn). Nấc công suất lấy nấc nhỏ nhất: đề xuất sẽ nâng khi thiếu.
        public static void DatMau(LoaiTbAm t, string maMau)
        {
            DocDuLieu();
            MauAm m = thuVien.Find(x => x.Ma == maMau && x.He == t.He);
            if (m == null) return;
            t.Mau = m.Ma; t.Db = V(m.Db); t.R = V(m.R); DatGan(t, m.Gan);
            t.Nac = m.Nac == null ? "" : string.Join("; ", m.Nac.Select(x => V(x)).ToArray()); t.CongSuat = m.Nac == null ? "" : V(m.Nac.Min());
        }

        /// Đổi chỗ gắn thì cao lắp về mặc định của chỗ gắn mới, không thì loa trần vẫn bị tính ở cao của loa tường.
        public static void DatGan(LoaiTbAm t, string gan)
        {
            if (t.Gan == gan) return;
            t.Gan = gan; t.Cao = CaoMacDinh(t);
        }

        /// Dòng bảng thiết bị của một mã, chưa có thì tạo theo mẫu lấy sẵn trong JSON. Mã lạ ⇒ null.
        public static LoaiTbAm DamBaoLoai(string ma)
        {
            LoaiTbAm t = Loai.Find(x => string.Equals(x.Ma, ma, StringComparison.OrdinalIgnoreCase));
            if (t == null && (t = TaoLoai(ma)) != null) Loai.Add(t);
            return t;
        }
        static LoaiTbAm TaoLoai(string ma)
        {
            DocDuLieu();
            foreach (object x in DocJson.Mang(DocJson.Lay(json, "ma_thiet_bi")))
            {
                Dictionary<string, object> d = DocJson.Obj(x); string m = DocJson.Chu(DocJson.Lay(d, "ma"));
                if (!string.Equals(m, ma, StringComparison.OrdinalIgnoreCase)) continue;
                LoaiTbAm t = new LoaiTbAm { Ma = m, Ten = DocJson.Chu(DocJson.Lay(d, "ten")), He = m.StartsWith("BC_LOA_", StringComparison.Ordinal) ? HeAm.Loa : HeAm.Coi, Den = m.StartsWith("BC_COI_DEN", StringComparison.Ordinal) };
                DatMau(t, DocJson.Chu(DocJson.Lay(d, "mau")));
                t.Cao = CaoMacDinh(t);
                return t;
            }
            return null;
        }
        const double CAO_TUONG = 2.5;           // m, quy ước: đỉnh thiết bị gắn tường, đủ 2,3 m của H.4
        /// Gắn trần: trống = cao trần của phòng. Gắn tường: mã có "cao_lap" trong JSON (tổ hợp có nút ấn) thì theo hằng số đó.
        static string CaoMacDinh(LoaiTbAm t)
        {
            if (t.GanTran) return "";
            string k = DocJson.Chu(DocJson.Lay(DocJson.Obj(DocJson.Mang(DocJson.Lay(json, "ma_thiet_bi")).First(x => DocJson.Chu(DocJson.Lay(DocJson.Obj(x), "ma")) == t.Ma)), "cao_lap"));
            return V(string.IsNullOrEmpty(k) ? CAO_TUONG : H(k));
        }
        static bool DaSua(LoaiTbAm t)
        {
            Func<LoaiTbAm, string> so = x => string.Join("|", new string[] { x.Mau, x.Db, x.R, x.Nac, x.CongSuat, x.Cao, x.Gan });
            return so(t) != so(TaoLoai(t.Ma));
        }
        static bool CoSoRieng(NguonAm g) { return (g.Cao + g.CongSuat).Trim().Length > 0; }
        static string KeSoRieng(NguonAm g) { return (g.Cao.Trim().Length > 0 ? ", cao lắp " + g.Cao.Trim() + " m" : "") + (g.CongSuat.Trim().Length > 0 && g.CongSuat != g.CsDx ? ", công suất " + g.CongSuat.Trim() + " W" : ""); }
        /// Số thiết bị đề xuất chưa có trên bản vẽ.
        static int ChuaVe(IEnumerable<MatBangAm> ds) { return ds.Sum(m => m.Nguon.Count(g => g.DeXuat && !DaVe.ContainsValue(g))); }

        // ----- quét -----
        /// Kết quả một lần quét (toạ độ m, gốc cục bộ của từng mặt bằng). Giữ số người dùng sửa tay của cùng bản vẽ: bảng thiết bị, tham số, ô riêng của thiết bị (theo Khoa, nhớ cả khi quét mặt bằng khác) và của phòng (theo tâm, diện tích).
        /// Bản vẽ khác lần trước ⇒ bỏ hết số cũ. Thiết bị đề xuất chưa vẽ thì bỏ; đã vẽ thì nhận lại theo handle, theo chỗ. Việc plugin tự làm: LuuY.
        /// con: block có Khoa đó còn trên bản vẽ không; null = coi như còn.
        public static void DatQuet(string banVe, List<MatBangAm> quet, Func<string, bool> con = null)
        {
            LuuY.Clear(); CanGan.Clear();
            if (KhacBanVe(banVe))
            {
                if (Ts.Exists(t => t.Nguon == NguonSo.Nhap) || phongNho.Count > 0 || tbNho.Count > 0 || Loai.Exists(DaSua) || Mb.Exists(m => m.Phong.Exists(p => p.DaSua) || m.Nguon.Exists(g => !g.DeXuat && CoSoRieng(g)))) LuuY.Add("Đã bỏ số liệu gõ tay của " + Path.GetFileName(BanVe) + ".");
                Mb.Clear(); Loai.Clear(); Ts.Clear(); phongNho.Clear(); tbNho.Clear(); DaVe.Clear();
            }
            DamBaoThamSo();
            List<MatBangAm> cu = Mb.ToList();
            foreach (MatBangAm m in cu) foreach (PhongAm p in m.Phong) if (p.DaSua) phongNho.Add(new PhongNho { X = m.GocX + p.X, Y = m.GocY + p.Y, P = p });
            foreach (KeyValuePair<string, NguonAm> t in cu.SelectMany(m => m.Nguon).Where(g => g.Khoa.Length > 0).Select(g => new KeyValuePair<string, NguonAm>(g.Khoa, g)).Concat(DaVe))
                if (CoSoRieng(t.Value)) tbNho[t.Value.Ma + "|" + t.Key] = t.Value;
            List<string> maMoi = new List<string>(), maLa = new List<string>(); int nhanLai = 0, ngoai = 0;
            for (int i = 0; i < quet.Count; i++)
            {
                MatBangAm m = quet[i];
                foreach (NguonAm g in m.Nguon)
                {
                    bool co = Loai.Exists(x => string.Equals(x.Ma, g.Ma, StringComparison.OrdinalIgnoreCase)); LoaiTbAm t = DamBaoLoai(g.Ma);
                    if (t == null) { if (!maLa.Contains(g.Ma)) maLa.Add(g.Ma); continue; }
                    if (!co) maMoi.Add(t.Ma);
                    g.Ma = t.Ma; g.He = t.He; g.Mb = i; g.DeXuat = false; if (g.Phong < 0) ngoai++;
                    NguonAm c; string kh = g.Ma + "|" + g.Khoa;
                    if (tbNho.TryGetValue(kh, out c)) tbNho.Remove(kh);
                    else c = cu.SelectMany(mc => mc.Nguon.Where(x => x.Khoa.Length == 0 && x.Ma == g.Ma && Math.Abs(mc.GocX + x.X - m.GocX - g.X) <= GAN_LAI && Math.Abs(mc.GocY + x.Y - m.GocY - g.Y) <= GAN_LAI)).FirstOrDefault();
                    if (c == null) continue;
                    if (c.Cao.Length > 0) g.Cao = c.Cao;
                    if (c.CongSuat.Length > 0) g.CongSuat = c.CongSuat;
                    if (c.DeXuat && !DaVe.ContainsValue(c)) nhanLai++;
                }
                m.Nguon.RemoveAll(g => Loai.Find(x => x.Ma == g.Ma) == null);
                foreach (PhongAm p in m.Phong)
                {
                    PhongNho n = phongNho.Where(x => Xa(x, m, p) <= PHONG_LAI && Math.Abs(x.P.Dt - p.Dt) <= 0.2 * Math.Max(x.P.Dt, p.Dt)).OrderBy(x => Xa(x, m, p)).FirstOrDefault();
                    if (n == null) continue;
                    p.Loai = n.P.Loai; p.OnNen = n.P.OnNen; p.Ngu = n.P.Ngu; p.CaoTran = n.P.CaoTran; p.Kiem = n.P.Kiem; phongNho.Remove(n);
                }
            }
            int boDx = ChuaVe(cu) - nhanLai; DaVe.Clear();
            Mb.Clear(); Mb.AddRange(quet); BanVe = banVe ?? "";
            DatNhan(); TuChonCongTrinh();

            List<PhongAm> ph = Mb.SelectMany(m => m.Phong).ToList();
            foreach (string ma in maMoi)
            {
                LoaiTbAm t = DamBaoLoai(ma); MauAm k = thuVien.Find(x => x.Ma == t.Mau && x.He == t.He);
                LuuY.Add(t.Ma + ": lấy sẵn mẫu " + k.Ten + ", " + MoTaMuc(t, t.CongSuat) + " (số của hãng). Dùng hãng khác thì chọn lại mẫu hoặc gõ số của hãng.");
            }
            if (maLa.Count > 0) LuuY.Add("Mã không phải thiết bị âm thanh, đã bỏ: " + string.Join(", ", maLa.ToArray()) + ".");
            if (ngoai > 0) LuuY.Add(ngoai + " thiết bị ngoài các phòng nhận được: vẫn tính âm của chúng, nhưng không phòng nào đếm chúng.");
            KePhong(ph.FindAll(p => !p.DuocKiem && p.Kiem.Length == 0), "Không kiểm (bộ nhận vùng xếp ngoài)");
            if (boDx > 0) LuuY.Add("Đã bỏ " + boDx + " thiết bị đề xuất chưa vẽ lên bản vẽ.");
            if (phongNho.Count > 0) LuuY.Add("Số gõ tay của " + phongNho.Count + " phòng không có trong vùng quét này vẫn được nhớ, quét lại tới phòng đó thì dùng: " + Ke(phongNho.Select(n => n.P.Nhan)) + ".");
            List<KeyValuePair<string, NguonAm>> mat = tbNho.Where(t => con != null && !con(t.Key.Substring(t.Key.IndexOf('|') + 1))).ToList();
            foreach (KeyValuePair<string, NguonAm> t in mat) tbNho.Remove(t.Key);
            if (mat.Count > 0) LuuY.Add(mat.Count + " thiết bị có số riêng đã bị xoá khỏi bản vẽ, plugin bỏ luôn số đó: " + Ke(mat.Select(t => t.Value.Nhan + KeSoRieng(t.Value))) + ".");
            if (tbNho.Count > 0) LuuY.Add("Cao lắp, công suất riêng của " + tbNho.Count + " thiết bị không có trong vùng quét này vẫn được nhớ, quét lại tới thiết bị đó thì dùng.");
        }
        static double Xa(PhongNho n, MatBangAm m, PhongAm p) { return TinhAmThanh.KhoangCach(n.X - m.GocX - p.X, n.Y - m.GocY - p.Y, 0); }
        static void KePhong(List<PhongAm> ds, string cau) { if (ds.Count > 0) LuuY.Add(cau + ": " + Ke(ds.Select(p => p.Nhan)) + "."); }
        internal static string Ke(IEnumerable<string> ten)
        {
            string[] d = ten.ToArray();
            return string.Join("; ", d.Take(8).ToArray()) + (d.Length > 8 ? "; và " + (d.Length - 8) + " mục khác" : "");
        }

        public static bool KhacBanVe(string banVe) { return BanVe.Length > 0 && !string.Equals(BanVe, banVe ?? "", StringComparison.OrdinalIgnoreCase); }

        // Thứ tự theo chỗ trên bản vẽ (trên xuống, trái sang), không theo thứ tự quét
        static IEnumerable<T> TheoCho<T>(IEnumerable<T> ds, Func<T, double> x, Func<T, double> y) { return ds.OrderBy(t => -Math.Round(y(t), 3)).ThenBy(t => Math.Round(x(t), 3)); }

        /// Đặt tên phòng không trùng và số hiệu thiết bị (C1, L1...). Thiết bị có sẵn đánh số trước: thêm đề xuất thì số hiệu của chúng không đổi.
        static void DatNhan()
        {
            HashSet<string> da = new HashSet<string>(); int[] so = { 0, 0 };
            foreach (MatBangAm m in Mb)
            {
                foreach (PhongAm p in TheoCho(m.Phong, q => q.X, q => q.Y))
                {
                    string t = (Mb.Count > 1 && m.Ten.Length > 0 ? m.Ten + " · " : "") + (p.Ten.Trim().Length > 0 ? Regex.Replace(p.Ten.Trim(), @"\s+", " ") : "Phòng chưa có tên");
                    p.Nhan = t; for (int n = 2; !da.Add(p.Nhan); n++) p.Nhan = t + " (" + n + ")";
                }
            }
            foreach (bool dx in new bool[] { false, true })
                foreach (MatBangAm m in Mb)
                    foreach (NguonAm g in TheoCho(m.Nguon.Where(q => q.DeXuat == dx), q => q.X, q => q.Y)) g.Nhan = (g.He == HeAm.Coi ? "C" : "L") + ++so[(int)g.He];
        }

        static void TuChonCongTrinh()
        {
            ThamSo t = Tim(Ts, "AT_CT_LOAI");
            if (t.Nguon == NguonSo.Nhap) return;
            PhongAm p = Mb.SelectMany(m => m.Phong).FirstOrDefault(x => x.DuocKiem && (LoaiCua(x).Ma == "NHAC" || LoaiCua(x).Ma == "BENH"));
            t.GiaTri = CONG_TRINH[p == null ? 0 : 2];
            if (p != null) LuuY.Add("Loại công trình (Bảng G.1 QCVN 10) lấy theo phòng \"" + p.Nhan + "\": " + t.GiaTri + ".");
        }

        // ----- tham số -----
        public static List<ThamSo> DamBaoThamSo() { if (Ts.Count == 0) Ts = TaoMacDinh(); return Ts; }
        static ThamSo O(List<ThamSo> ds, string ma, string nhom, string ten, string ky, string dv, string gt, double min, double max, string canCu, string ghiChu)
        {
            ThamSo t = new ThamSo { Ma = ma, Nhom = nhom, Ten = ten, KyHieu = ky, DonVi = dv, GiaTri = gt, GiaTriMacDinh = gt, Min = min, Max = max, CanCu = canCu, GhiChu = ghiChu };
            t.Nguon = t.NguonTrong = NguonSo.MacDinh; ds.Add(t); return t;
        }
        static double H(string khoa) { return HangSo.So(DU_LIEU, khoa); }
        internal static string V(double x) { return double.IsNegativeInfinity(x) ? "không nghe" : SoVn.VietGon(x, 3); }
        static string V1(double x) { return double.IsNegativeInfinity(x) ? "không nghe" : SoVn.Viet(x, 1); }

        public static List<ThamSo> TaoMacDinh()
        {
            List<ThamSo> d = new List<ThamSo>();
            const string CH = "Chung", DL = "Suy giảm qua vách (trống = chặn hẳn)", DX = "Thiết bị dùng để đề xuất", CT = "Công trình (Bảng G.1: có phải trang bị loa)", ON = "Ồn nền theo loại phòng (quy ước, sửa được)";
            O(d, "AT_TEN", CH, "Tên bảng", "", "", "Mức âm báo cháy", double.NaN, double.NaN, "", "In ở tiêu đề bảng; mỗi tên một bảng trên bản vẽ");
            O(d, "AT_HDO", CH, "Cao điểm đo", "h_đo", "m", V(H("h_do")), 0, 3, QC + " (loa); còi: " + QU, "TCVN 7568-14 không nêu cao đo của còi: dùng chung số của QCVN 10");
            O(d, "AT_HNGU", CH, "Cao điểm đo ở phòng ngủ", "h_ngủ", "m", "0,7", 0, 3, QU, QC + ": đo ngang đầu người đang ngủ, không cho trị số. 0,7 m là quy ước (nằm giường)");
            O(d, "AT_TRAN", CH, "Cao trần chung", "H", "m", "3", 1.5, 50, QU, "Phòng nào khác thì gõ ở bảng phòng");
            O(d, "AT_DL_CUA", DL, "Cửa đóng", "ΔL_cửa", "dB", "", 0, 80, "chưa có nguyên văn trị số", "Trống = chặn hẳn, mỗi phòng tự đạt. Gõ số thì chỉ chỗ nhìn thẳng qua ô cửa có thêm âm; muốn tính âm từ hành lang cho cả phòng phải gõ cả ô Tường. Số tham khảo của hướng dẫn hãng (Cooper, theo BS 5839-1:2002): cửa thường khoảng 20 dB(A), cửa chống cháy khoảng 30 dB(A)");
            O(d, "AT_DL_TUONG", DL, "Tường, vách đặc", "ΔL_tường", "dB", "", 0, 120, "chưa có nguyên văn trị số", "Trống = chặn hẳn: chỗ khuất sau tường không nghe thiết bị ngoài phòng");
            O(d, "AT_DL_KINH", DL, "Vách kính, cửa sổ", "ΔL_kính", "dB", "", 0, 120, "chưa có nguyên văn trị số", "Trống = chặn hẳn");
            O(d, "AT_DX_COI", DX, "Hệ còi, chuông", "", "", "BC_CHUONG", double.NaN, double.NaN, "", "Mã thiết bị thêm vào chỗ thiếu").LuaChon = new string[] { "BC_CHUONG", "BC_COI_DEN", "BC_CHUONG_DC", "BC_TOHOP" };
            O(d, "AT_DX_LOA", DX, "Hệ loa", "", "", "BC_LOA_TRAN", double.NaN, double.NaN, "", "Mã thiết bị thêm vào chỗ thiếu").LuaChon = new string[] { "BC_LOA_TRAN", "BC_LOA_HOP", "BC_LOA_NEN" };
            const string G1 = "QCVN 10:2025/BCA Phụ lục G, Bảng G.1";
            O(d, "AT_CT_LOAI", CT, "Loại công trình", "", "", CONG_TRINH[0], double.NaN, double.NaN, G1, "Có phòng karaoke, buồng bệnh thì plugin tự chọn").LuaChon = CONG_TRINH;
            O(d, "AT_CT_TANG", CT, "Số tầng nổi", "", "tầng", "", 0, 200, G1, "");
            O(d, "AT_CT_HAM", CT, "Số tầng hầm", "", "tầng", "", 0, 20, G1, "");
            O(d, "AT_CT_NGUOI", CT, "Số người trên một tầng (tầng đông nhất)", "", "người", "", 0, 100000, G1, "Karaoke, nhà hát, bệnh viện...; nhà sản xuất");
            O(d, "AT_CT_DT", CT, "Tổng diện tích sàn nhà sản xuất", "", "m²", "", 0, 1e7, G1, "");
            O(d, "AT_CT_XE", CT, "Tổng diện tích sàn nhà để xe dạng kín", "", "m²", "", 0, 1e7, G1, "Kể cả nhà để xe trong nhà có chức năng khác. Trống = không có");
            O(d, "AT_CT_DAI", CT, "Chiều dài hầm đường bộ", "", "m", "", 0, 1e5, G1, "");
            foreach (LoaiPhongAm l in DsLoaiPhong())
            {
                ThamSo t = O(d, "AT_ON_" + l.Ma, ON, l.Ten, "Ln", "dBA", V(l.On).Replace("—", ""), 0, 130, double.IsNaN(l.On) ? "chưa có nguồn, phải nhập" : QU + ", tham khảo NFPA 72:2002 Bảng A.7.4.2", "Dòng bảng gốc: " + l.Goc);
                if (double.IsNaN(l.On)) t.Nguon = t.NguonTrong = NguonSo.Thieu;
            }
            return d;
        }
        public static ThamSo Tim(List<ThamSo> ds, string ma) { return ds.Find(t => t.Ma == ma); }

        static double Lay(string ma, bool batBuoc, List<string> loi)
        {
            ThamSo t = Tim(DamBaoThamSo(), ma); string n = t.NgoaiMien();
            if (n.Length > 0) { loi.Add(n + " (" + ma + ")."); return double.NaN; }
            double x = t.So();
            if (double.IsNaN(x) && batBuoc) loi.Add(ma.StartsWith("AT_ON_", StringComparison.Ordinal) ? "Thiếu ồn nền (dBA) của loại phòng \"" + t.Ten + "\": gõ ở nhóm Ồn nền của thẻ Tham số, hoặc gõ riêng từng phòng ở cột Ồn nền của thẻ Phòng (" + ma + ")." : "Thiếu: " + t.Ten + " (" + ma + ").");
            return x;
        }

        // ô của bảng thiết bị, bảng phòng: một số kiểu VN trong miền; trống ⇒ NaN
        static double DocO(string s, string dv, double min, double max, string ten, List<string> loi)
        {
            string l; double x = SoVn.DocO(s, dv, out l);
            if (l.Length == 0 && !double.IsNaN(x) && !(x >= min && x <= max)) l = "\"" + s.Trim() + "\" ngoài miền " + V(min) + " – " + V(max) + " " + dv;
            if (l.Length == 0) return x;
            loi.Add(ten + ": " + l + "."); return double.NaN;
        }
        /// "1; 3; 6" ⇒ các nấc tăng dần, W. Có ô không đọc được ⇒ báo vào loi.
        public static List<double> DocNac(string s, string ten, List<string> loi)
        {
            return (s ?? "").Split(';').Where(x => x.Trim().Length > 0).Select(x => DocO(x, "W", 0.1, 1000, ten + ", nấc công suất", loi)).Where(x => !double.IsNaN(x)).Distinct().OrderBy(x => x).ToList();
        }
    }
}
