using System; using System.Collections.Generic;
namespace TKPCCC.TinhToan.ThuyLuc
{
    // ===== Dữ liệu thô do TT_QuetMangOng đổ ra. X, Y: m trong HỆ CHUNG = (WCS − gốc tầng) × HeSoMet.
    //       Z: m, NaN = chưa biết; nghĩa theo DauVaoMang.ZThatTuyetDoi (mặc định false = so với SÀN tầng; true = tuyệt đối, chỉ áp cho NguonZ "z") =====
    public class TangQuet { public int Chi; public string Ten = ""; public double GocX, GocY; /* WCS, đơn vị bản vẽ */
        public double[] Khung; /* {xmin,ymin,xmax,ymax} WCS đơn vị bản vẽ; null = cả bản vẽ */ public double CaoSan, CaoOng; /* m */
        public bool GocTuDong { get { return Khung != null && GocX == Khung[0] && GocY == Khung[1]; } } /* gốc để mặc định ở góc khung chọn tay */ }
    public class DoanTho { public string Khoa = ""; /* handle + "#" + chỉ số cạnh */ public int Tang; public double X1, Y1, Z1 = double.NaN, X2, Y2, Z2 = double.NaN;
        public string NguonZ = ""; /* "xdata" | "z" | "" */ public int Dn; public string NguonDn = ""; /* "xdata" "layer" "chu" "nhap" "" */
        public int DnGoc = -1; public string NguonDnGoc = ""; /* DN, nguồn DN của bản vẽ khi Dn đang là số sửa tay; -1 = không sửa (PhienThuyLuc.SuaDn) */
        public double KtGhiDe = double.NaN; public bool BoQua; public string Layer = "";
        public string Ky = ""; /* chữ ký nét "layer|màu|bề rộng" (NhanDang): đoạn không có nhãn DN lấy DN của các đoạn cùng chữ ký; "" = không biết */
        public double LCung = double.NaN; /* m; cạnh cong (bulge / Arc): độ dài cung, NaN = thẳng */ }
    public class DauTho { public string Handle = ""; public int Tang; public double X, Y, Z = double.NaN; public double K = double.NaN; /* dạng lõi */
        public string NguonZ = ""; /* "xdata" | "z" | "" — như DoanTho: ZThatTuyetDoi chỉ áp cho "z" */
        public string NguonK = ""; /* "xdata" "thuoc_tinh" "chu" (nhãn sát đầu) "ten_block" "ghi_chu" (ghi chú chung) "nhap" (thẻ Đầu phun (K)) "" = TL_K */
        public string Ma = ""; public int Huong; /* 0 xuống, 1 lên, 2 ngang */ public string Ten = ""; /* tên block (nhóm của thẻ Đầu phun (K)) */
        public double KGoc = double.NaN; public string NguonKGoc = ""; /* K, NguonK trước khi sửa tay — PhienThuyLuc.SuaK trả lại */ }
    public class HongTho { public string Handle = ""; public int Tang; public double X, Y; public int Dn; /* 0 = theo HongTl.Dn; thẻ Đoạn ống sửa được */
        public int DnGoc = -1; /* như DoanTho.DnGoc */ }
    public class OngDungTho { public string Handle = ""; public int Tang; public double X, Y; public double R; /* m, bán kính ngoài của ký hiệu; 0 = không biết: ống cắt ở mép ký hiệu vẫn nối vào tâm */ public string Ten = ""; public int Dn, DnGoc = -1; /* như DoanTho.DnGoc */ public bool DnXd; /* Dn đọc từ XData của ký hiệu; false = theo chữ */
        public bool MayDoan; /* máy đoán theo vòng tròn nhỏ ở đầu ống; false = chắc chắn: tên block, XData, mũi chỉ "Trục đứng DN…", người dùng nhận */ }
    public class ChuTho { public int Tang; public double X, Y; /* chữ DN: tâm chữ */ public double Goc = double.NaN; /* rad, hướng chữ trong hệ chung; NaN = không biết */ public string Chu = ""; public string Loai = ""; /* "dn" | "ongdung" | "k" (nhãn K) | "k_chung" (ghi chú chung); Tang −1 = ngoài khung tầng */
        public double[] Hop; /* nhãn K: hình bao chữ {x1,y1,x2,y2}, m, hệ chung; null = chỉ biết điểm chèn X, Y */ }
    /// Kiểu nét / tên block trong khung các tầng mà máy đã nhận hoặc còn ngờ: thẻ "Số quét được" hiện để người dùng nhận bằng một lần bấm (PhienThuyLuc.DatNhan) rồi quét lại.
    public class UngVien
    {
        public string Khoa = "";      // khoá của PhienThuyLuc.Nhan: "L:<layer>" cả layer | "M:<layer>|<màu>" nét của layer có màu đó | "K:<tên block>"
        public string Ten = "";       // chữ hiện: tên layer (kèm màu) / tên block
        public string LyDo = "";      // dấu hiệu máy thấy ("tên có DN25", "448 cái nằm trên ống", "chú thích: ĐẦU PHUN SPRINKLER K = 8.0")
        public int So;                // số nét / số block trong khung các tầng
        public string Nhan = "";      // "ong" | "dau" (hướng xuống) | "dau_len" | "dau_ngang" | "tu" | "dung" (ống đứng) | "khong" (bỏ) | "" (chưa nhận)
        public bool DaDung;           // lần quét này đã đọc theo Nhan
        public bool NguoiDung;        // Nhan do người dùng gán
    }
    public class DuLieuQuet
    {
        public List<UngVien> UngVien = new List<UngVien>();
        public string BanVe = ""; public double HeSoMet = 1; public string DonVi = ""; /* câu cho người đọc: "1 đơn vị bản vẽ = 1 mm (INSUNITS = 4)"; quét ghi, UI hiện */
        public List<TangQuet> Tang = new List<TangQuet>();
        public List<DoanTho> Doan = new List<DoanTho>();
        public List<DoanTho> DoanNgoai = new List<DoanTho>(); // nét không thuộc mạng đang tính (hệ khác, kiểu nét người dùng bỏ): để chữ DN của chúng không dính sang ống của mạng
        public List<DoanTho> DoanLa = new List<DoanTho>(); // nét dài tên layer không nói là gì: chữ DN sát chúng vẫn của ống, chỉ báo khi chữ trái với các chữ khác của ống
        public List<DauTho> Dau = new List<DauTho>();
        public List<HongTho> Hong = new List<HongTho>();
        public List<OngDungTho> OngDung = new List<OngDungTho>();
        public List<ChuTho> Chu = new List<ChuTho>();
        public List<NocMai> Noc = new List<NocMai>(); // đường nóc mái (PCCC_TT_MAI): cao độ ống theo mái thay cho CaoOng của tầng
        public double[] Nguon;                 // {x, y, tang} hệ chung; null = tự chọn
        public List<double[]> NguonThem = new List<double[]>(); // {x, y, tang} chỗ nước vào thứ 2, 3… của mạng sprinkler (hai trục cấp từ một ống góp): cùng áp với Nguon
        public double[] NguonHong;             // {x, y, tang} nguồn mạch họng RIÊNG; null = tự chọn (PB tieu-chuan N17)
        public List<double[]> VanMb = new List<double[]>();        // như MangOng.VanMb
        public List<double[]> UngVienNguon = new List<double[]>(); // {x, y, tang[, 1 = SPR_CTDC]}: tâm block cụm van SPR_VAN_BD / công tắc dòng chảy SPR_CTDC (PB day-du G5)
        public string CachVung = "TuDong";     // "TuDong" | "DaGiac" | "Chon"
        public List<double[]> DaGiac;          // {x,y} hệ chung; null khi TuDong
        public int TangVung = -1;
        public List<string> CanhBao = new List<string>();
        public int SoOngTrongBlock, SoXref, SoBoQua, SoMInsert, SoDauTrongBlock, SoCung, SoOngKhac, SoKSai; // SoKSai: đầu phun có K trong XData / thuộc tính mà không dùng được; SoDauTrongBlock: block không phải đầu nhưng chứa đầu phun (CoThietBi) ⇒ "EXPLODE"; SoOngKhac: nét trên layer PCCC_ONG_<khác DN> không coi là ống nước (TT_LaLayerOngKhac)
    }

    // ===== Đồ thị =====
    public enum LoaiNut { Thuong, DauPhun, Nguon, Hong, OngDung }
    public class NutMang
    {
        public int Id, Tang; public double X, Y, Z;   // Z: m TUYỆT ĐỐI (= CaoSan + cao so với sàn)
        public LoaiNut Loai;
        public double K = double.NaN;                 // đầu phun, dạng lõi
        public string NguonK = "";                    // như DauTho.NguonK
        public double ZDau = double.NaN;              // cao độ tấm phun (đầu phun) / van (họng), m tuyệt đối
        public bool ZDauRieng;                        // ZDau đọc từ bản vẽ (không phải cao ống ± chênh): mái dời ống thì ZDau đứng yên
        public int Huong;                             // như DauTho.Huong
        public string Handle = "", Nhan = "";         // Nhan: số nút trùng bảng (đặt sau khi giải)
        public List<int> Ke = new List<int>();        // id đoạn kề
    }
    public class DoanMang
    {
        public int Id, Tu, Toi, Dn; public double L;   // L: m, chiều dài 3D thật
        public double KtGhiDe = double.NaN;
        public double ZTu, ZToi; public bool ZRieng;  // m tuyệt đối, cao tim ống ở hai đầu khi dựng phẳng (khác Z của nút ⇒ có đoạn đứng); ZRieng: ống có cao độ riêng, thắng mái
        public bool OngDung, NhanhHong;
        public string Khoa = "", NguonDn = "", Nhan = "";   // Khoa: DoanTho.Khoa | "dung:<tên>#<chỉ số tầng dưới>" | "hong:<handle tủ>" (PB cad N8) — SuaDn dùng
        public List<double[]> Duong;                       // null = thẳng từ nút Tu tới Toi; có ⇒ các đỉnh {x, y, z} m từ Tu tới Toi (ống theo kèo mái gãy ở nóc, ống giật cấp có đoạn đứng)
        public int Khac(int nut) { return nut == Tu ? Toi : Tu; }
    }
    public class MangOng
    {
        public const string KHOA_NGUON_AO = "nguon_ao";      // DoanMang.Khoa của cạnh ảo nối NguonThem vào NutNguon (ống góp: tổn thất ≈ 0) — không vẽ, không in bảng, không hỏi DN
        public List<NutMang> Nut = new List<NutMang>();
        public List<DoanMang> Doan = new List<DoanMang>();
        public List<TangQuet> Tang = new List<TangQuet>();
        public int NutNguon = -1;
        public List<int> NutNguonHong = new List<int>();     // nguồn của mỗi thành phần chỉ có tủ (mạch họng riêng)
        public List<string> CanhBao = new List<string>();
        public List<string> DauLe = new List<string>();      // handle đầu phun không nối ống
        public int SoThanhPhanRoi;                           // thành phần không nối nguồn
        public List<double[]> VanBaoDong = new List<double[]>(); // {x, y, tang}: SPR_VAN_BD trên mặt bằng, chỉ để vẽ cụm van ở sơ đồ không gian
        public List<double[]> VanMb = new List<double[]>(); // {x, y, tang, loại}: 0 van cổng SPR_VAN_OSY_*, 1 van xả khí SPR_VAN_XK, 2 đồng hồ áp DH_AP trên mặt bằng; chỉ để sơ đồ vẽ đúng chỗ đó
        public List<int> TiepNuoc = new List<int>();         // nút đầu ống của họng tiếp nước xe chữa cháy (theo chữ trên bản vẽ)
        public List<int> Xa = new List<int>();               // nút đầu ống xả về hố ga (theo chữ trên bản vẽ)
        public Dictionary<string, List<string>> KyHieuDung = new Dictionary<string, List<string>>(); // "dung:<tên trục>" ⇒ handle các ký hiệu của trục (PhienThuyLuc.SuaDn)
    }

    // ===== Đầu vào bộ giải (ThamSoTl.DocVao điền) =====
    public class HangB2 { public string Loai = ""; /* "han_dien" | "khi_nuoc" */ public int Dn; public double Od, Day, Kt; public bool NgoaiNha, MacDinh;
        public string Nguon = ""; public double DTrong() { return Od - 2 * Day; } }
    public class DoanVeBom { public int Dn; public double L; public bool CaQ; /* đoạn ống góp sát bơm: luôn cả Q */ public bool Hut; public double KtGhiDe = double.NaN; }
    public class HongTl
    {
        public bool Rieng; public int SoTia; public double QTia, QMin1Tia = 2.5, PLang, LVoiH7 = 20, LVoiThuc = 20;
        public double Kp = double.NaN;                 // NaN ⇒ Bang7336.KpVoi(Dn): DN50 ⇒ 0,012; DN65 (vòi 66 mm) ⇒ 0,00385 (TCVN 4513 6.19) — PB tieu-chuan N4
        public bool ChiPhanVuot;                       // false = cộng toàn bộ L·q²·Kp (quy tắc người dùng); true = chỉ phần vượt L_H7 (H.2.7 CT1)
        public int Dn = 50; public double CaoVan = 1.20, LNhanh, DzNguon; // CaoVan: QCVN 10 H.2.12 "1,20 m ± 0,15 m" (PB tieu-chuan N2)
        public double CaoTia, CaoTiaMin;               // m: chiều cao tia đặc đã chọn (dòng H.7) · tối thiểu H.2.7 theo loại nhà (kiểm K15)
        public double QThem;                           // l/s cộng thêm H.2.3 (chỉ vào Q bơm + bể, không vào ống)
    }
    public class DauVaoMang
    {
        public string Nhom = ""; public double CaoPhong = double.NaN, CaoXep = double.NaN;
        public double I, Qmin, Smin, TPhut, LMax; public string CanCuBang = "";   // ThamSoTl điền (đã gồm hệ số CT3 Bảng 2 / CT4 PL A); GiaiMang KHÔNG tra lại
        public double KMacDinh;                        // dạng lõi
        public double Q1 = double.NaN;                 // NaN = tự động Ω·i
        public bool Q1May;                             // Q1 do máy nâng cho đủ áp tối thiểu PMinHang, không phải người dùng nhập
        public double PMinHang = 0.05, OmegaMax = 12;
        public bool ApDungCt5 = true;                  // Bảng 1 CT5 "có thể giảm" ⇒ tùy chọn (PB tieu-chuan G4)
        public double SttThuc = double.NaN;            // TL_STT_THUC, m²: diện tích thực được bảo vệ (khu vực nhỏ hơn S) người dùng khai ⇒ Bảng 1 CT5 giảm Q theo SttThuc/S; NaN = theo vùng tính
        public string CachVung = "TuDong"; public List<double[]> DaGiac; public int TangVung = -1;
        public string LoaiOng = "khi_nuoc";
        public Dictionary<int, HangB2> HangOng = new Dictionary<int, HangB2>(); // DN ⇒ hàng B.2 người dùng chọn; thiếu ⇒ Bang7336.OngTheoDn
        public bool DungA; public int CotNham;          // B.1: 0 lớn nhất, 1 vừa, 2 nhỏ nhất
        public bool CucBoChiTiet; public double PCB1, PCB2;
        public double ZBom, ZNuoc;
        public double ChenhDau;                        // ĐỘ LỚN |Δz| tấm phun – tim ống (m); dấu theo Huong: xuống −, lên +, ngang 0 (PB tieu-chuan N18)
        public bool ZThatTuyetDoi;                     // Z thật (NguonZ "z", Position.Z) là cao độ tuyệt đối, không cộng CaoSan (PB cad N7)
        public bool NoiGiao = true;                    // hai ống cắt nhau cùng cao độ ⇒ nối tại giao (PB cad N6)
        public bool LuonGiaiMang;                      // TL_PP_VONG: true ⇒ mọi khối vòng giải mạng toàn cục; false (mặc định) ⇒ mọi cấu hình vòng ½ Q mỗi nửa (B.2.12 mở rộng, mục 4.3b)
        public HongTl Hong;                            // null = không họng
        public double QNgoai, TNgoaiH = 3; public string NhacNgoai = "";   // NhacNgoai: câu cảnh báo K18 (HongBom.NhacNgoai)
        public int SoTruc = 1;                         // số trục cấp từ trạm bơm: 1 ⇒ mọi dòng VeBom cả Q; 2 ⇒ dòng không CaQ mang ½ Q [KBT:24] (PB tieu-chuan N6)
        public string ViTriBdk = "tram_bom";           // "tram_bom" | "nguon": nơi đặt bộ điều khiển cho K8 (PB tieu-chuan C4)
        public List<DoanVeBom> VeBom = new List<DoanVeBom>();
        public double QBomChon = double.NaN, HBomChon = double.NaN, QBu = double.NaN, HBu = double.NaN, VBeChon = double.NaN; // TL_BOM_Q, TL_BOM_H, TL_BU_Q, TL_BU_H, TL_BE: số người dùng chọn (l/s, m, m³); NaN = TrinhBayTl.ChonBom tự chọn
        public string BomBu = "", ChoBe = "";          // TL_BOM_BU: "" tự động (hệ chỉ có họng nước thì không bơm bù áp) | "co" | "khong"; TL_CHO_BE: "" theo ZNuoc, ZBom | "duoi" | "ngang"
        public bool DuPhongDien;                       // TL_BOM_DU_PHONG: bơm dự phòng động cơ điện, không thì diesel
        public double GioPhucHoi = double.NaN;         // giờ phục hồi bể cho phép theo TL_HANG_NHA (QCVN 10:2025/BCA H.1.3.4); NaN = 24 h
        public int DnCapBe, DnTiep, DnThu;             // TL_DN_CAP_BE, TL_DN_TIEP, TL_DN_THU: cỡ người dùng chọn cho ống cấp bể, họng tiếp nước, đường thử bơm; 0 = máy chọn
        public double GioDau = 3, KwDiesel = double.NaN; // TL_GIO_DAU: giờ chạy bồn dầu phải đủ, ĐỀ XUẤT (7/9 công trình mẫu); TL_KW_DIESEL: công suất động cơ, NaN = chưa chọn máy
        public double DsNut = 0.05, DsDau = 0.30, DsHong = 1.0, DsOngDung = 0.5, DsChuDn = 0.6;
        public List<string> CanhBaoVao = new List<string>(); // ThamSoTl.DocVao: ô mặc định cần lưu ý (Z bơm chưa nhập, hệ số CT3…) ⇒ GiaiMang chép vào kq.CanhBao
        public static DauVaoMang MacDinhQuet() { return new DauVaoMang(); } // chỉ dung sai, cho DungDoThi lúc vừa quét
    }

    /// Cụm bơm + bể đem ghi hồ sơ (bảng CHỌN BƠM, khung THÔNG SỐ CỤM BƠM của sơ đồ, sơ đồ nguyên lý).
    public class BomChon { public double Q, H, QBu, HBu, VBe; /* l/s, m, m³ */ public bool CoBu = true, DuPhongDien; /* có bơm bù áp; bơm dự phòng động cơ điện */ }

    // ===== Kết quả =====
    public class KqNut { public int Nut; public string Nhan = ""; public LoaiNut Loai; public double Z, P, QDau, QBen; /* QBen: Q nhánh bên vào nút */
        public string CanCu = "", GhiChu = ""; }
    public class KqDoan { public int Doan = -1; /* -1 = đoạn về bơm */ public string Nhan = ""; public int Dn; public double D, L, Kt = double.NaN, A = double.NaN,
        Q, V, DeltaP, DeltaZ, PDau, PCuoi; /* PDau: phía xa nguồn; ΔZ = (z_xa − z_gần)/100 MPa */ public bool NuaVong, Dung, VeBom, Hut;
        public int DuongVong; /* 0 = không; 1 | 2 = đường thứ mấy của khối vòng (mỗi đường ½ Q); một đoạn có thể có 2 dòng: dòng cung cụt + dòng đường 2 */
        public int KhoiVong; /* 0 = không; dòng nửa vòng thuộc khối thứ mấy (KetQuaMang.NutKhoi[KhoiVong − 1]) — thuyết minh nhóm theo khối */
        public string CanCu = "", GhiChu = ""; }
    public class KetQuaMang
    {
        public string Ten = "", Nhom = "";                      // tên phương án (PhienThuyLuc.LuuPhuongAn), nhóm đã dùng
        public List<string> Loi = new List<string>();          // lỗi chặn: còn lỗi thì các số dưới không dùng
        public List<string> CanhBao = new List<string>();
        public bool ChiHong;                                    // mạng không có đầu phun: chỉ tính họng nước (PB = PBVt, Qbom = QVT + ngoài nhà); các số sprinkler để NaN / 0
        public int DauChuDao = -1; public double Q1, P1, K1;
        public List<int> DauHoatDong = new List<int>(); public List<double[]> DaGiacVung = new List<double[]>(); /* {x,y,z} để VẼ (bao lồi) */
        public double Stt, Omega, Smin, I, Qmin, HeSoCt5 = 1, Qyc, Qct, Itb, BuocN, BuocD; public int N; /* BuocN/BuocD: a_n, a_d (m) của Stt */
        public int NutE = -1, NutM = -1, NutS = -1;             // gốc phần sprinkler; nút n (đầu cung phía vùng, = m khi nối 1 điểm); nút ra của khối vòng vùng
        public int SoKhoiVong; public List<string> KhoiBo = new List<string>(); // số khối vòng trên đường cấp; mô tả khối vòng đã bỏ (Q = 0)
        public string CachGiai = "";                            // "cay" | "b212" | "giai_mang" (mục 4.3) — thuyết minh ghi điều khoản theo dạng
        public List<int[]> NutKhoi = new List<int[]>();         // b212: mỗi khối vòng đã quy {n, x, số đoạn khối, loại 0 vòng đơn | 1 khối nhiều vòng | 2 x giữa vùng (n = x)} (mục 4.3b)
        public List<double[]> PxKhoi = new List<double[]>();    // song song NutKhoi: {P_x,1; P_x,2} áp cuối hai nửa (MPa); NaN khi loại 2 (không hai nửa)
        public double SaiSoKiemCheo = double.NaN;               // |Q_CT(GGA) − Q_CT(đặc tính đóng)|/Q_CT khi kiểm chéo được (cây / B.2.12, cùng P0)
        public double PNguon, QNguon, PJ;                       // PJ: áp cuối đường ống về bơm, CHƯA cục bộ, CHƯA Z_bơm, CHƯA P_H (so với lõi TS)
        public double PDD1, PDD2, PCB, Z, PH, PB, PB_m, QVT, PVT, Qbom, WBe, VMax;
        public KetQuaMang VungQ;                                // vùng cho Qbom lớn nhất khi KHÁC vùng cho PB lớn nhất (bơm lấy Q của vùng này); null = cùng một vùng
        public KetQuaMang VungGon;                              // vùng gồm các đầu GẦN NHAU nhất quanh một đầu, đòi PB hoặc Qbom lớn hơn vùng lấy theo C07: chỉ để đối chiếu (K20); null = không có
        public int VungChuaThu;                                 // số vùng ứng viên chưa có kết quả (chưa giải + giải lỗi): > 0 ⇒ phép kiểm K21
        public int VungLoi;                                     // trong đó số vùng giải lỗi: > 0 ⇒ K21 KHÔNG ĐẠT; chỉ hết giới hạn ⇒ CẢNH BÁO (người dùng chốt 24/12)
        public double HTinhMax = double.NaN;                    // MPa: áp ở bơm dùng để tính áp lớn nhất tại đầu phun / tủ / bộ điều khiển = max(PB; H bơm chọn / 100)
        public string NhanhQbom = "";                           // "Q_CT + QVT" | "Q_yc + QHmin" (nhánh thắng của max, PB tieu-chuan N5)
        public double ApBoDieuKhien = double.NaN, ApHong = double.NaN;
        public double ApTuMax = double.NaN, ApDauMax = double.NaN;  // cận trên áp tĩnh-động ở điểm làm việc của MỌI tủ / MỌI đầu quét được (4.8)
        public List<string> DsTuVuot = new List<string>(), DsDauVuot = new List<string>(); // "handle: P MPa" — K10, K17 / K6b
        public int TuHong = -1, NutRe = -1;                     // tủ họng bất lợi, nút rẽ họng
        public int NutNguon = -1;                               // nguồn đã giải của đường quyết định khi khác MangOng.NutNguon: chỉ có họng ⇒ nguồn của mạch chứa TuHong; -1 = MangOng.NutNguon
        public List<int[]> DnTu = new List<int[]>();            // họng chung mạch, MỌI tủ nối nguồn: {nút tủ, DN ống sprinkler tủ rẽ vào (ống từ chỗ rẽ về nguồn)} — K14; tủ nối thẳng nguồn không ghi
        public bool HongThang;                                  // đường họng quyết định cột áp bơm (PBHong > PBSp); PDD1, PDD2, PCB, Z, PJ là của đường quyết định
        public double PBSp = double.NaN, PBHong = double.NaN; public string ThayPBHai = ""; // PB theo đường đầu phun / đường họng, mỗi đường cộng cục bộ của chính nó [KBT:41]; PBHong = NaN khi không có họng chung mạch
        public double PBMang = double.NaN, PBSpMang = double.NaN, QctMang = double.NaN; public string TuMang = ""; public string LoiMang = ""; // b212: cùng vùng tính bằng giải mạng để đối chiếu (K19): PB lớn nhất qua mọi tủ chung mạch, TuMang = tủ cho PB đó nếu khác tủ đã chọn; Q_CT ở tủ đã chọn
        public double Rc = double.NaN; public string ThayRc = ""; // mạch họng riêng: áp cần tại nguồn họng của tủ bất lợi + số thay vào
        public double PBVt = double.NaN; public string ThayPBVt = ""; // mạch họng riêng: PB_VT + chuỗi số thay vào (GiaiMang.HoanTat); NaN = không có
        public double PSpNutRe = double.NaN, PHongNutRe = double.NaN; // MPa, hai vế đem so tại nút rẽ j (tủ ảo: j = nguồn): P_sprinkler(j) trước khi so,
                                                                // P_họng(j) = PVT + Σ(a·QVT² + dz) nhánh c*→j; P(j) = max. NaN = không so (không họng / họng riêng)
        public double DoiAp = double.NaN;                       // MPa: họng rẽ TRONG phần giải mạng (dưới E, hoặc giai_mang) ⇒ mọi áp nút của phần đó đã dời đều thêm lượng này
                                                                // (0 = sprinkler quyết định), lưu lượng đầu giữ nguyên; NaN = họng rẽ trên trục / không họng
        public List<KqNut> Nut = new List<KqNut>();             // chỉ phần tính, thứ tự tính (mục 4.9)
        public List<KqDoan> Doan = new List<KqDoan>();
        public List<string> PhuongAnDauChuDao = new List<string>(); // so sánh ứng viên (mục 4.6)
        public SoTinh So;                                       // TrinhBayTl.DienSo điền
    }
}
