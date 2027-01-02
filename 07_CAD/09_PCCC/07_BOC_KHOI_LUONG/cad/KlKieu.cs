// Kiểu dữ liệu chung của hạng mục bóc khối lượng: phần quét đổ Mon vào, KlTinh gộp thành Dong, cửa sổ và Excel chỉ đọc Dong.
// File thuần .NET: không được nhắc tới thư viện của AutoCAD để thu_kl_thuan.ps1 biên dịch được ngoài AutoCAD. Thiết kế: ../THIET_KE.md.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.KhoiLuong
{
    /// Số của một dòng ở đâu ra. Thứ tự là độ tin: gộp hai cách khác nhau thì giữ cách kém tin hơn.
    public enum CachKl { Dem = 0, Do = 1, OngGio = 2, SuyRa = 3, Tay = 4 }

    // ===== Món đọc từ bản vẽ =====

    /// Một món trên bản vẽ, chưa gộp. Mỗi đối tượng (hoặc mỗi bản lặp của MINSERT gộp lại) một món.
    public class Mon
    {
        public string Ma = "";       // mã trong vat_tu.json
        public string Muc = "";      // mục in ra (khoá MucKl); "" = mục của mã
        public string QuyCach = "";  // "400x200 EI30", trạng thái block động; ống nước để "" vì DN nằm trong mã
        public double Sl;            // theo đơn vị của mã: cái, hoặc mét thật (đã nhân hệ số đơn vị)
        public double M2;            // ống gió: diện tích vỏ, m²; 0 = không áp dụng
        public double X, Y;          // điểm đại diện, toạ độ WCS của bản vẽ
        public string Khu = "";      // tên khu; "" = không chia khu
        public string Handle = "";   // đối tượng NGOÀI CÙNG trong model, để tô sáng
        public CachKl Cach;
        public string Nguon = "";    // câu ngắn cho cột "Cách lấy": "layer $.2.9DN25", "block A$C0A1B2C3D (gán tay)"
        public bool Ngo;             // máy đoán, cần người xem
    }

    /// Nét đo được mét nhưng chưa biết cỡ ống, loại dây: mỗi layer một dòng, QuyCach = tên layer. Hai mã này cố ý KHÔNG có trong vat_tu.json nên không hao hụt, không vào quy tắc suy ra, không gửi web.
    public static class ChuaRo
    {
        public const string ONG = "ONG_CHUA_RO", DAY = "DAY_CHUA_RO";
        public static bool La(string ma) { return ma == ONG || ma == DAY; }
        public static string Ten(string ma, string lop) { return (ma == ONG ? "Ống chữa cháy chưa rõ cỡ" : "Dây chưa rõ loại") + " (layer " + lop + ")"; }
    }

    /// Khu (tầng) người dùng chọn. Số bằng NaN = chưa biết: phần cộng thêm cần số đó thì bỏ qua và nhắc, không tự đoán.
    public class KhuKl
    {
        public string Ten = "";
        public string Handle = "";                 // đường bao
        public int SoTang = 1;                     // số tầng giống nhau: nhân mọi món của khu
        public double CaoSan = double.NaN;         // m, cao độ sàn
        public double CaoTuyen = double.NaN;       // m, dây / ống đi cách sàn bao nhiêu

        /// Cao độ sàn (san) hoặc khoảng dây, ống cách sàn người dùng gõ, theo m, đọc như chữ cao độ trên bản vẽ: "+3.600" là 3,6. Trả "" hoặc câu lỗi; "3600" là gõ nhầm theo mm.
        public static string DocCao(string chu, bool san, out double x)
        {
            x = TKPCCC.TinhToan.SoVn.DocSoCote(chu.Replace('\u2212', '-'));
            if (double.IsNaN(x)) return "\"" + chu + "\" không đọc được, chỗ này chỉ nhận một số theo m";
            if (san ? Math.Abs(x) >= 1000 : x <= 0 || x >= 100) return "\"" + chu + "\" chưa đúng: " + (san ? "cao độ sàn ghi theo m" : "dây, ống cách sàn ghi theo m, lớn hơn 0 và nhỏ hơn 100") + ", vd 3,6";
            return "";
        }
    }

    /// Layer có nét ống, dây, ống gió nhưng chưa gán mã, hoặc máy đoán. Khoá: "tên|màu|kiểu nét" như bản vẽ ghi.
    public class LopLa
    {
        public string Lop = "", KieuNet = "";
        public int Mau;                            // số ACI của nét; 256 = theo layer
        public int SoNet; public double Met;
        public string Ma = ""; public bool DaGan;  // Ma đang dùng để đếm; DaGan = người dùng (hoặc bảng layer mẫu) đã gán, false = máy đoán hoặc bỏ
        public GoiY GoiY = new GoiY();
        public List<string> Handle = new List<string>();
        public string Khoa { get { return Lop + "|" + Mau + "|" + KieuNet; } }
    }

    /// Block có trong bản vẽ, chưa gán mã hoặc máy đoán.
    public class BlockLa
    {
        public string Ten = "", TrangThai = "";    // TrangThai: Visibility của block động, "" = block thường
        public string VanTay = "";                 // chữ trong block + số đối tượng: cùng tên mà khác vân tay là block khác
        public int So;
        public string Ma = ""; public bool DaGan;
        public GoiY GoiY = new GoiY();
        public List<string> Chu = new List<string>();    // chữ nằm trong block
        public List<string> Handle = new List<string>();
        public string Khoa { get { return Ten + "|" + TrangThai; } }
    }

    /// Gợi ý mã. Chac: 1 = người dùng / từ điển chắc, từ 0,8 thì tự nhận khi bóc, dưới 0,8 chỉ gợi ý.
    public class GoiY
    {
        public const double NGUONG = 0.8;
        public string Ma = "", LyDo = "";
        public double Chac;
        public string Kem = "";                    // mã thứ hai nằm chung một ký hiệu (bình bột + bình CO2): nhận Ma thì đếm luôn Kem
        public string Loai = "";                   // "ong" "day" "ong_gio" "thiet_bi" "bo" "linh_tinh" "" (không biết)
    }

    // ===== Dòng khối lượng =====

    public class Dong
    {
        public string Muc = "", Ma = "", QuyCach = "", Ten = "", Dvt = "";
        public Dictionary<string, double> TheoKhu = new Dictionary<string, double>();  // tên khu → số máy của khu (đã nhân số tầng)
        public double May;                          // số máy đo / đếm, tổng các khu
        public double Them;                         // phần máy cộng thêm: đoạn đứng, chừa đầu dây, về tủ
        public double M2;
        public double Chot = double.NaN;            // người dùng gõ đè; NaN = dùng số máy
        public double ChotCu = double.NaN; public string ChotCuDvt = "";   // số gõ khi dòng còn ở đơn vị khác (ống gió m ↔ m2): đơn vị trở lại thì áp lại
        public double HaoHut, HaoHutMay;            // %; HaoHutMay = số máy đặt
        public bool SuaHh;                          // người dùng đã tự gõ hao hụt cho dòng này, kể cả khi số gõ trùng số máy: đổi bộ hao hụt thì giữ
        public bool HhRieng { get { return SuaHh || HaoHut != HaoHutMay; } }
        public CachKl Cach;
        public List<string> DienGiai = new List<string>();   // mỗi câu một phần của con số: "mặt bằng 60,00 m", "xuống 10 thiết bị × 2 × 1,80 m = 36,00 m"
        public List<string> Handle = new List<string>();
        public string GhiChu = "";
        public bool Ngo;
        public bool An;                             // dòng bị gộp vào dòng khác (bật tách thì hiện)
        public bool Mat;                            // dòng chỉ còn vì có số gõ tay, lần bóc này không có món; câu trong Ghi chú chỉ để người đọc, sửa được

        public string Khoa { get { return Muc + "\t" + Ma + "\t" + QuyCach; } }
        /// Bản chép rời: tính lại trên bản chép thì dòng của lần bóc trước không bị đổi theo.
        public Dong Chep()
        {
            Dong r = (Dong)MemberwiseClone();
            r.TheoKhu = new Dictionary<string, double>(TheoKhu); r.DienGiai = new List<string>(DienGiai); r.Handle = new List<string>(Handle);
            return r;
        }
        public bool DemCai { get { return Dvt != "m" && Dvt != "m2" && Dvt != "kg"; } }
        /// Khối lượng đo dùng để in: số gõ đè, không có thì máy + cộng thêm.
        public double Dung { get { return double.IsNaN(Chot) ? May + Them : Chot; } }
        /// Khối lượng đặt hàng: cộng hao hụt; hàng đếm cái thì làm tròn lên (trừ sai số dấu phẩy động).
        public double DatHang
        {
            get
            {
                double x = Dung * (1 + HaoHut / 100);
                return DemCai ? Math.Ceiling(x - 1e-6) : x;
            }
        }
    }

    /// Lựa chọn của một lần bóc.
    public class TuyChonKl
    {
        public bool MayDoan = true;                 // dùng gợi ý chắc của máy cho layer, block chưa gán
        public bool BoBangKyHieu = true;            // bỏ bảng ký hiệu và dải nét mẫu layer
        public bool KeLayerTat = false;             // kể cả đối tượng trên layer tắt, đóng băng
        public bool CongThem = true;                // đoạn đứng, chừa đầu, về tủ
        public bool SuyRa = true;                   // quy tắc suy ra (vòi, lăng, phụ kiện bơm, quạt…)
        public bool OngGioM2 = false;               // in ống gió theo m² thay cho mét
        public HashSet<string> Tach = new HashSet<string>(StringComparer.OrdinalIgnoreCase);  // mã gộp đang bật tách ngược với mặc định (khoá GopTach.MaGop)
        public double CaoTuyen = double.NaN;        // m, cao tuyến chung khi khu không khai
    }

    /// Phiên bóc của một bản vẽ. Cửa sổ, Excel, bảng trên bản vẽ cùng đọc chỗ này; bóc lại thì KlTinh.GiuSuaTay chép số gõ tay sang.
    public class PhienKl
    {
        public string BanVe = "", DuongDan = "", DuAn = "", Luc = "", DonVi = "";
        public double HeSoMet = 0.001;
        public TuyChonKl TuyChon = new TuyChonKl();
        public List<KhuKl> Khu = new List<KhuKl>();
        public List<Mon> Mon = new List<Mon>();
        public List<Dong> Dong = new List<Dong>();
        public List<LopLa> Lop = new List<LopLa>();
        public List<BlockLa> Block = new List<BlockLa>();
        public List<string> CanhBao = new List<string>();
        public string FileCat = "";                 // lần xuất Excel vừa rồi: file cũ người dùng đã sửa được cất sang đây; "" = không phải cất
        /// Tên các cột khu theo thứ tự người dùng chọn; không chia khu thì một cột "CÔNG TRÌNH" (form 13_HSNT cần ít nhất một cột).
        public List<string> CotKhu()
        {
            List<string> t = Khu.Select(k => k.Ten).ToList();
            foreach (Dong d in Dong) foreach (string k in d.TheoKhu.Keys) if (k != "" && !t.Contains(k)) t.Add(k);
            return t.Count > 0 ? t : new List<string> { "CÔNG TRÌNH" };
        }
    }

    // ===== Dữ liệu: vat_tu.json + khoi_luong.json + mau_cua_toi.json =====

    public class VatTuKl
    {
        public string Ma = "", Ten = "", Dvt = "", He = "", Loai = "", KyHieu = "";
        public string Muc = "KHAC", DoBang = "dem_block", DvtPhu = "";
        public string Nhom = "";                    // "day_tin_hieu" "day_nguon" "cap" "ong_luon" "ong_thep" "ong_nhua" "ong_gio" "ong_khi" "mang_cap" "day_tiep_dia" "" — chọn hao hụt và quy tắc
        public string MucIn = "";                   // "theo_tuyen" = in vào mục của tuyến nó nằm trên; "" = Muc; còn lại là mã một mục cố định ("BAO_CHAY", "LOA", "DEN", "TRAM_BOM", "KHOI")
        public bool? ChongChay;                     // dây: true chống cháy, false thường, null không áp dụng
    }
    public class MucKl { public string Ma = "", Ten = "", Hsnt = ""; }
    public class QuyUocKl
    {
        public string Ma = "", Ten = "", Dvt = "", Nguon = "";
        public double Goc, Tri;                     // Goc = số của file, Tri = số đang dùng (người dùng sửa)
        public bool CoNguon;                        // false = "quy ước", không có căn cứ
        public double DinhMuc = double.NaN;         // hao hụt: số theo định mức, bộ thứ hai bên cạnh Goc; NaN = quy ước không có hai bộ
        public string NguonDm = "";
    }
    /// Quy tắc suy ra: số = CoThi (khi có nguồn nào > 0) + Σ hệ số × số nguồn × quy ước Nhan ÷ quy ước Chia; hệ số âm thì trừ thẳng, không nhân quy ước. Kết quả âm lấy 0.
    /// Hàng đếm cái làm tròn lên. Hai quy tắc cùng Ra thì cộng lại. Nguồn lấy số ĐO / ĐẾM (Dung), không lấy dòng do quy tắc khác sinh ra, trừ nhom:ong_luon.
    public class QuyTacKl
    {
        public string Ma = "", Ra = "", DienGiai = "", CanCu = "";
        public Dictionary<string, double> Tu = new Dictionary<string, double>();   // mã nguồn → hệ số; "nhom:<nhóm>" = mọi mã của nhóm
        public string TuMuc = "";                   // chỉ lấy nguồn của mục này; "" = mọi mục, "=" = từng mục riêng (ống luồn theo hệ)
        public string MucRa = "";                   // mục của dòng ra; "" = mục của mã ra, "=" = cùng mục với nguồn
        public double CoThi; public string Nhan = "", Chia = "";
        public string Thay = "";                    // đã có mã này (hoặc "nhom:…") trên bản vẽ, ở mục nào cũng tính: hàng đếm cái thì thôi, hàng mét thì trừ phần đã đo; "" = Ra
        public string Chu = "";                     // chỉ lấy nguồn mà quy cách có chữ này ("OBD")
        public string CanCo = "";                   // bản vẽ phải có mã này (hoặc "nhom:…") thì mới áp
        public bool Soat;                           // không ra dòng, chỉ so số đếm với số suy ra rồi cảnh báo khi lệch
        public bool Bat = true;
    }
    public class GopTachKl { public string MaGop = "", LyDo = ""; public List<string> MaTach = new List<string>(); public bool MacDinhTach, BoGop; /* BoGop: tách thì bỏ hẳn dòng gộp */ }
    /// Một dòng layer mẫu. Ma: mã tuyến / ống gió, hoặc "he:<hệ>" cho layer ký hiệu thiết bị. Ten là tên đang dùng; BoTen: bộ → "tên|màu|kiểu nét"
    /// ("$." = bộ layer mẫu của người dùng, có ở 21/30 bản vẽ thật) để đổi cả bộ một lần.
    public class LopMauKl
    {
        public string Ma = "", Ten = "", KieuNet = "Continuous", Nhom = "", GhiChu = "";
        public string Mau = "7";
        public Dictionary<string, string> BoTen = new Dictionary<string, string>();
    }
    /// Block ống gió người dùng: tham số nào là dài, rộng; cao đọc ở đâu.
    public class BlockGioKl { public string Ten = "", Ma = "", Kieu = "ONG", Dai = "", Rong = "", Cao = "chu", Mau = ""; /* Mau: "HK_TE"… = đọc như block mẫu đó, bỏ qua dai, rong, cao, kieu */ public double DaiCoDinh; /* mm, block không có tham số dài */ }

    // ===== Hình học thuần cho dây, ống gió, bảng ký hiệu. Toạ độ và cỡ đều bằng MÉT, trừ chỗ ghi khác =====

    public class NetKl { public string Ma = "", Handle = "", Khu = "", Lop = ""; public double[] P = new double[0]; /* x0,y0,x1,y1… */ public double Dai; }
    public class DiemKl { public string Ma = "", Handle = "", Khu = "", Ten = ""; public double X, Y, W, H; /* tâm, bề rộng, bề cao khung */ }
    /// X, Y là TÂM khung chữ, W, H là khung (KlLoaiTru dò hàng, cột của bảng ký hiệu theo đó).
    public class ChuKl { public string Chu = ""; public double X, Y, W, H; public string Khoi = ""; /* handle block ngoài cùng chứa chữ, "" = chữ nằm thẳng trong Model */ }
    /// Một tờ (khung tên) hay một hình riêng trên bản vẽ. KhongRo = không đọc được tiêu đề: vẫn đếm như mặt bằng.
    public enum LoaiTo { KhongRo, MatBang, KhongDem }
    public class ToKl { public double X0, Y0, X1, Y1; public string Ten = ""; public LoaiTo Loai; }
    /// Cụm thiết bị cùng mã lặp lại nguyên bố cục ở nhiều chỗ. Cho: tên chỗ ("" = không có tiêu đề) → {x, y} giữa cụm.
    public class LapKl { public string Ma = ""; public int So; public List<KeyValuePair<string, double[]>> Cho = new List<KeyValuePair<string, double[]>>(); }
    /// Phần cộng thêm cho một mã dây / ống của một khu.
    public class ThemKl { public string Ma = "", Muc = "", Khu = "", DienGiai = ""; public double Met; }

    public enum KieuGio { Ong, Co, Te, Thap, Chac, Con, Van, Mieng, Quat, NoiMem }
    /// Khối ống gió. Cỡ mm: 1 = phía vào, 2 = phía ra (côn) hoặc nhánh (tê), 3 = nhánh thứ hai (tê: phía ra thẳng), 4 = phía ra thẳng của thập (0 = như phía vào). H = 0 là ống tròn đường kính W.
    public class KhoiGio
    {
        public KieuGio Kieu; public string VaiTro = "", He = "", Ei = "", Handle = "", Khu = "";
        public int W1, H1, W2, H2, W3, H3, W4, H4;
        public double Dai, GocDo = 90, BanKinh;     // m; độ; m (co: bán kính trong)
        public double X, Y; public bool ThieuCo;    // ThieuCo: không đọc được đủ cỡ, m² là ước
        public double MatBang, Vach; public string Kem = ""; // phụ kiện dựng từ nét: diện tích mặt bằng mm², dài vách mm, 0 = theo hình block mẫu; Kem: món đi kèm ghi vào quy cách miệng ("OBD")
    }

    // ===== Hợp đồng giữa các file (chữ ký phải giữ đúng) =====
    // KlDuLieu.cs   BoDuLieu.Doc(fVatTu, fKhoiLuong, fRieng), LuuRieng(), Tim(ma), Tri(maQuyUoc), TenMuc(ma), ThuocNhom(ma, "nhom:…" | mã), ThemBlockGio(g) /* chưa ghi file, người gọi gọi LuuRieng() */.
    //                 Hao hụt hai bộ: BO_BANG, BO_DINH_MUC, BO_SUA; string BoHaoHut { get; } = bộ đang dùng; void DatBoHaoHut(bo) chỉ đổi Tri, người gọi gọi LuuRieng(); static string TenBoHaoHut(bo).
    //                 LopMau lúc Doc là bản gốc trong khoi_luong.json; LopKl.cs chồng bảng lop_day của CaiDat lên.
    // KlNhanDang.cs public class NhanDangKl { NhanDangKl(BoDuLieu d); GoiY Lop(string lop, int mau, string kieuNet); GoiY Block(string ten, string trangThai, IList<string> chu, int soDoiTuong);
    //                 GoiY TenThietBi(string chu); int Dn(string chu); bool CoGio(string chu, out int rong, out int cao, out string ei);
    //                 string HeGio(string chu, out string loai); }  CoGio đúng cả với nhãn miệng gió, van: lấy cỡ cho ống thì lọc loai == "ong"
    //                 string LoaiTheoChu(string tho, DiemKl k, List<ChuKl> chu) /* bơm, quạt chưa rõ loại: mã theo chữ cạnh ký hiệu */
    // KlTinh.cs     public static class KlTinh { List<Dong> Gop(List<Mon> mon, List<ThemKl> them, List<KhuKl> khu, BoDuLieu d, TuyChonKl tc, List<string> canhBao, List<Dong> cu = null); void GiuSuaTay(List<Dong> moi, List<Dong> cu); }
    //                 cu = các dòng của lần tính trước: số gõ tay được ghép TRƯỚC khi suy ra nên vòi, lăng, ống luồn… theo số mới; Gop đã tự gọi GiuSuaTay, gọi thêm lần nữa không đổi gì.
    //                 Dictionary<string, object> VietDong(Dong x), Dong DocDong(o) /* dòng cất trong bản vẽ */; bool CungVung(List<Mon> a, List<double[]> khungA, List<Mon> b, List<double[]> khungB) /* hai lần bóc cùng một vùng */.
    // KlDay.cs      public static class KlDay { List<ThemKl> Them(List<NetKl> net, List<DiemKl> tb, List<KhuKl> khu, BoDuLieu d, TuyChonKl tc, List<string> canhBao);
    //                 List<ThemKl> ThemOng(List<NetKl> ong, List<DiemKl> tb, List<KhuKl> khu, BoDuLieu d, TuyChonKl tc, List<string> canhBao); }
    //                 ThemOng: đoạn đứng xuống tủ họng, đoạn rơi xuống đầu phun; tự lọc ống thép và thiết bị nên đưa cùng hai danh sách với Them. Nối hai kết quả rồi mới gọi Gop.
    // KlOngGio.cs   public static class KlOngGio { double ChuVi(int w, int h); double M2(KhoiGio k); List<Mon> RaMon(IEnumerable<KhoiGio> ds, BoDuLieu d, List<string> canhBao); }
    // KlPhuKien.cs  public static class KlPhuKien { List<Mon> Dem(TKPCCC.TinhToan.MangOng m, List<string> canhBao); }
    // KlLoaiTru.cs  public static class KlLoaiTru, trả Handle các thứ cần bỏ: HashSet<string> BangKyHieu(List<DiemKl> kyHieu, List<ChuKl> chu, NhanDangKl nd); HashSet<string> NetMauLayer(List<NetKl> net);
    //                 HashSet<string> KhungBang(List<NetKl> net, List<DiemKl> kyHieu, List<ChuKl> chu, NhanDangKl nd); HashSet<string> HangMau(List<DiemKl> kh, Func<double[], HashSet<string>, bool> coVat) /* dãy ký hiệu mẫu không tiêu đề */;
    //                 void NetLap(List<NetKl> ong, HashSet<string> trung, HashSet<string> roi) /* điền vào hai tập: trùng khít; mảnh chép rời */; List<LapKl> BanChep(List<DiemKl> kh, List<ChuKl> chu, HashSet<string> daBo) /* chỉ để nhắc */;
    //                 nhận theo chỗ nằm: HashSet<string> TrenOng(List<DiemKl> kh, List<NetKl> ong); HashSet<string> DauTrenOng(List<DiemKl> kh, List<NetKl> ong, List<ChuKl> chu) /* ký hiệu tròn là đầu phun */; string OngDuoi(DiemKl k, List<NetKl> ong) /* mã ống dưới van */;
    //                 Dictionary<string, int> OngChinh(List<NetKl> net, List<NetKl> ong) /* layer → số đầu ống nhánh đấu vào */; List<DiemKl> NgoaiOng(List<DiemKl> dau, List<NetKl> ong); Dictionary<NetKl, HashSet<DiemKl>> DauTrenNet(IEnumerable<NetKl> net, List<DiemKl> dau);
    //                 Dictionary<string, List<NetKl>> OngTheoDau(Dictionary<string, List<NetKl>> nhom, List<DiemKl> dau, Dictionary<string, TheoDauKl> chiTiet = null) /* nhóm "layer|màu|kiểu nét" → các nét là ống; chiTiet: số mét từng phần để viết câu báo */; List<NetKl> CoChuCo(List<NetKl> con, List<NetKl> ong, List<ChuKl> chuCo) /* nét có chữ cỡ ống đặt dọc thân, có ống đấu vào */
    // KlTo.cs       public static class KlTo { List<ToKl> Tim(List<double[]> khung, List<ChuKl> chu); Dictionary<string, ToKl> Loc(List<double[]> khung, List<ChuKl> chu, List<DiemKl> mon, List<ToKl> nghi = null) /* Handle → tờ, hình không đếm; nghi: tờ còn nghi, vẫn đếm */;
    //                 bool LaMatBang(string chu); string Tang(string ten) /* tầng, nhà ghi trong tên mặt bằng, "" = không ghi */; }
    // KlOngGioNet.cs public static class KlOngGioNet { KqOngNet Ghep(List<NetKl> net, List<ChuCoGio> chu, double chuCach, List<double[]> ngat, List<double[]> boChu, List<double[]> daCo, ICollection<string> lopTin = null) /* lopTin: layer người dùng đã gán ống gió */;
    //                 HoSoGio HoSo(IEnumerable<string> chu, IEnumerable<string> lop, IEnumerable<ChuCoGio> co); string He(string lop, ChuCoGio c, HoSoGio h); bool LaPccc(string he); double ChongDau(double[] a, double[] b) /* mét hai ống cùng tim chồng nhau */;
    //                 bool Khop(int mm, double w); ChuCoGio TimChu(List<ChuCoGio> chu, double[] tim, double w, double cach); }
    // KlXlsx.cs     public static class KlXlsx { byte[] Tao(PhienKl p, BoDuLieu d); string TenHang(Dong x, BoDuLieu d); /* tên in: quy cách, (CHỐNG CHÁY) / (KHÔNG chống cháy) */ }
    // QuetKl.cs     partial class Lenh: static PhienKl KL_Quet(Document doc, IEnumerable<ObjectId> ids, List<Khu> khu, TuyChonKl tc);
    // LenhKl.cs     partial class Lenh, public static cho cửa sổ (ngữ cảnh ứng dụng, tự khoá bản vẽ, trả "" hoặc câu lỗi):
    //                 PhienKl KL_Phien(); string KL_BocLai(); void KL_TinhLai(); string KL_XuatExcel(out string file); int KL_ChonVaPhong(List<string> handle); BoDuLieu KL_DuLieu();
    //                 bool KL_PhienCu() /* bảng gán, layer đã đổi từ lúc quét */; void KL_DanhDauCu(); void KL_TinhMoi(); string KL_LuuSua() /* cất phần gõ tay vào NOD của bản vẽ */; Dong KL_DongTay(string ma);
    //                 string KL_GanBlock(BlockLa b, string ma); string KL_GanLop(LopLa l, string ma); string KL_GuiWeb(out string nhac); string KL_GoiWeb(out string nhac) /* gói JSON; nhac = các dòng không gửi được vì không có mã, "" = gửi đủ */; string KL_AnhBlock(BlockLa b) /* đường dẫn PNG, "" = không vẽ được */;
    //                 Block, layer người dùng bảo đừng đếm: DaGan = true và Ma = "".
    // MauKl.cs      List<string[]> KL_DsMauBlock() /* {mã, tên, hệ, tên block đang dùng, "mau" | "cua_toi", file ảnh} */; string KL_DoiTenBlock(string ma, string ten); string KL_TraMau(string ma);
    //                 string KL_ThayBanVe(string ma, out string bao) /* bao: đã đổi mấy cái, bỏ qua mấy cái */; static string KL_ThayBlock(Database, Transaction, ObjectId br, string ma, bool giua) /* giua: dời gốc về giữa hình */; static string KL_TenKhoi(string ma);
    // LopKl.cs      List<LopMauKl> KL_DsLopMau(); string KL_LuuLopMau(List<LopMauKl> ds); string KL_DoiTenLop(string ma, string ten); string KL_TaoLop(); string KL_BoTen(string bo);
}
