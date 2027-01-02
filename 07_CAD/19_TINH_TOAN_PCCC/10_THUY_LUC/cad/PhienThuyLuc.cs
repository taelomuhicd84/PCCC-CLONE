// Phiên thủy lực (THUẦN — không tham chiếu thư viện CAD): dữ liệu quét, mạng, tham số, kết quả, phương án, bảng tầng của hộp thoại.
// Lệnh CAD (LenhThuyLuc.cs, VeSoDoKg.cs) và trang UI (TrangThuyLuc) cùng đọc / ghi; UI nghe DaDoi để làm mới (mục 3.7 KE_HOACH_THUY_LUC).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public static class PhienThuyLuc
    {
        public static string BanVe = "";   // = Document.Name của bản vẽ đã quét (đường dẫn đủ khi DWG đã lưu, "Drawing1.dwg" khi chưa); lưu tên khác ⇒ DoiTen
        // dấu riêng của lần quét, PCCC_TT_THUYLUC đặt cả vào Document.UserData: lưu tên khác vẫn nhận ra bản vẽ của phiên (Lenh.TT_CungBanVe)
        public static string DauBanVe = "";
        public static string ThuMucKq = "";
        public static DuLieuQuet DuLieu; public static MangOng Mang; public static List<ThamSo> DsThamSo;
        public static List<DoanVeBom> VeBom = new List<DoanVeBom>(); public static Dictionary<int, HangB2> HangOng = new Dictionary<int, HangB2>();
        // handle đầu phun ⇒ K dạng lõi sửa ở thẻ Đầu phun (K) (9.3 #9); giữ khi quét lại cùng bản vẽ, PCCC_TT_GHIK ghi vào XData "k" rồi bỏ khỏi đây
        public static Dictionary<string, double> KNhap = new Dictionary<string, double>(StringComparer.Ordinal);
        // DN sửa ở thẻ Đoạn ống ⇒ {DN, số cạnh của đường lúc sửa}; khoá "<handle>#<cạnh>" | "dung:<handle ký hiệu>" | "hong:<handle tủ>"; giữ khi quét lại cùng bản vẽ
        public static Dictionary<string, int[]> DnNhap = new Dictionary<string, int[]>(StringComparer.Ordinal);
        public static DauVaoMang DauVao; public static KetQuaMang KetQua; public static MoHinh3D MoHinh;
        public static List<KetQuaMang> PhuongAn = new List<KetQuaMang>();
        public static event Action DaDoi;
        public static string CauLenh = ""; // câu báo của lệnh CAD chạy gần nhất (đã vẽ gì, vì sao dừng): lệnh ghi rồi gọi BaoDoi, UI hiện ở dòng trạng thái. Phiên đổi vì việc khác ⇒ xoá
        public static bool LenhXong;       // lệnh gần nhất làm xong việc; false = người dùng huỷ, thiếu điều kiện hoặc dừng vì lỗi (CauLenh nói vì sao)
        public static List<TangQuet> TangNhap = new List<TangQuet>();
        public static bool TuHopThoai;
        // "Nhận là" ở thẻ Số quét được: UngVien.Khoa ⇒ UngVien.Nhan; quét đọc bảng này TRƯỚC mọi luật. Của một bản vẽ (tên block vô nghĩa không dùng chung được): quét xong bản vẽ khác ⇒ thay bảng mới
        public static Dictionary<string, string> Nhan = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        /// nhan "" = bỏ gán. Lần quét sau mới có tác dụng.
        public static void DatNhan(string khoa, string nhan) { if (string.IsNullOrEmpty(nhan)) Nhan.Remove(khoa); else Nhan[khoa] = nhan; }
        public static int TangDangChon = -1;

        public const string BIEN_THAM_SO = "TKPCCC_TT_THAMSO";
        static List<string> _canhBaoGhiDe = new List<string>(); // của lần GhiDe gần nhất ⇒ Tinh chép vào DauVao.CanhBaoVao
        const string FILE_TRI_THUC = "10_THUY_LUC.md";

        static void PhatDoi() { CauLenh = ""; BaoDoi(); }

        /// Báo UI làm mới mà giữ CauLenh (lệnh CAD vừa ghi).
        internal static void BaoDoi()
        {
            Action h = DaDoi;
            if (h != null) h();
        }

        /// Chạy việc của một lệnh PCCC_TT_* thủy lực. Việc gọi XongLenh khi xong, ghi CauLenh khi dừng giữa chừng; ném ngoại lệ (huỷ, lỗi) ⇒ câu báo lấy lời của ngoại lệ
        /// rồi ném tiếp cho Lenh.Chay in ra dòng lệnh. Kết thúc cách nào cũng báo UI.
        internal static void ChayLenh(string lenh, Action viec)
        {
            CauLenh = ""; LenhXong = false;
            try { viec(); }
            catch (Exception ex) { LenhXong = false; CauLenh = lenh + ": " + ex.Message.TrimEnd('.') + "."; throw; }
            finally { BaoDoi(); }
        }

        /// Lệnh xong: câu chính đứng trước các lưu ý việc đã ghi vào CauLenh.
        internal static void XongLenh(string cau) { CauLenh = (cau + " " + CauLenh).Trim(); LenhXong = true; }

        /// Dấu của nguồn đang chọn, để biết nguồn do spec đặt hay người dùng bấm; "" = tự chọn.
        public static string DauNguon { get { return DuLieu == null || DuLieu.Nguon == null ? "" : "nguon=" + SoVn.Inv(DuLieu.Nguon[0], 3) + ";" + SoVn.Inv(DuLieu.Nguon[1], 3); } }

        /// Phiên có số người dùng nhập: DatMoi của bản vẽ khác xoá hết các số này. boQua: "mã=giá trị" các tham số và DauNguon do spec ghi, không phải người dùng.
        public static bool CoNhap(ICollection<string> boQua)
        {
            return PhuongAn.Count + VeBom.Count + HangOng.Count + KNhap.Count + DnNhap.Count + Nhan.Count > 0
                || (DuLieu != null && (DuLieu.CachVung != "TuDong" || DuLieu.NguonHong != null || (DuLieu.Nguon != null && !boQua.Contains(DauNguon)))) || (DsThamSo != null && DsThamSo.Exists(t => t.Nguon == NguonSo.Nhap && !boQua.Contains(t.Ma + "=" + t.GiaTri)));
        }

        // ---------------- quét / dựng ----------------

        /// Trước khi quét: lần quét trước (null khi bản vẽ khác) và bảng "Nhận là" cho lần quét này (bản vẽ khác ⇒ bảng trống).
        /// Bảng của phiên chỉ thay ở DatMoi: huỷ hoặc lỗi giữa chừng thì phiên vẫn là của bản vẽ cũ, các nhãn đã gán phải còn.
        public static DuLieuQuet BatDauQuet(bool cungBanVe, out Dictionary<string, string> nhan)
        {
            nhan = cungBanVe ? Nhan : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            return cungBanVe ? DuLieu : null;
        }

        /// Nguồn, vùng của lần quét cu (mét theo hệ số lúc đó) tính lại theo heSo: INSUNITS đổi giữa hai lần quét thì cùng một điểm bấm ra số mét khác.
        /// Hệ số không đổi ⇒ trả chính cu; đổi ⇒ bản mới chỉ có nguồn và vùng.
        public static DuLieuQuet TheoHeSo(DuLieuQuet cu, double heSo)
        {
            if (cu.HeSoMet == heSo) return cu;
            double r = heSo / cu.HeSoMet;
            Converter<double[], double[]> doi = delegate(double[] p)
            {
                if (p == null) return null;
                double[] q = (double[])p.Clone(); q[0] *= r; q[1] *= r; // phần tử thứ ba là chỉ số tầng
                return q;
            };
            DuLieuQuet m = new DuLieuQuet(); m.HeSoMet = heSo;
            m.Nguon = doi(cu.Nguon); m.NguonThem = cu.NguonThem.ConvertAll(doi); m.NguonHong = doi(cu.NguonHong);
            m.CachVung = cu.CachVung; m.DaGiac = cu.DaGiac == null ? null : cu.DaGiac.ConvertAll(doi); m.TangVung = cu.TangVung;
            return m;
        }

        /// Quét lại từ hộp thoại (không hỏi nguồn, vùng): khung và gốc các tầng không đổi thì giữ nguồn, vùng đã chọn. false = phải bỏ (khung đã đổi). Gọi trước DatMoi.
        public static bool GiuNguonVung(DuLieuQuet moi)
        {
            DuLieuQuet cu = DuLieu;
            if (CanQuetLai()) return !MatNguonVung(moi);
            cu = TheoHeSo(cu, moi.HeSoMet);
            moi.Nguon = cu.Nguon; moi.NguonThem = cu.NguonThem; moi.NguonHong = cu.NguonHong;
            moi.CachVung = cu.CachVung; moi.DaGiac = cu.DaGiac; moi.TangVung = cu.TangVung;
            return true;
        }

        /// Nguồn hoặc vùng người dùng đã chọn ở lần quét trước nay thành tự chọn ở moi. Gọi trước DatMoi.
        public static bool MatNguonVung(DuLieuQuet moi)
        {
            return (DuLieu.Nguon != null && moi.Nguon == null) || (DuLieu.NguonHong != null && moi.NguonHong == null) || (DuLieu.CachVung != "TuDong" && moi.CachVung == "TuDong");
        }

        /// nhan: bảng "Nhận là" đã dùng để quét dq (BatDauQuet); null = giữ bảng đang có.
        public static void DatMoi(DuLieuQuet dq, Dictionary<string, string> nhan = null)
        {
            if (dq == null) throw new ArgumentNullException("dq");
            Bang7336.Nap(null); // thiếu thuy_luc_7336.json ⇒ Exception nêu đường dẫn đã tìm (lệnh in ra)
            string cu = BanVe ?? "";
            bool cungBanVe = string.Equals(cu, dq.BanVe ?? "", StringComparison.OrdinalIgnoreCase) && DsThamSo != null;
            if (!cungBanVe) { PhuongAn.Clear(); VeBom = new List<DoanVeBom>(); HangOng = new Dictionary<int, HangB2>(); KNhap = new Dictionary<string, double>(StringComparer.Ordinal); DnNhap = new Dictionary<string, int[]>(StringComparer.Ordinal); }
            foreach (DauTho d in dq.Dau) { double k; if (KNhap.TryGetValue(d.Handle, out k)) DatKNhap(d, k); }
            BoDnLech(dq);
            ApDn(dq);
            BaoTrong(dq);
            BanVe = dq.BanVe ?? "";
            List<ThamSo> moi = ThamSoTl.TaoMacDinh(dq);
            if (cungBanVe) GiuNhap(DsThamSo, moi); // quét lại cùng bản vẽ: giữ ô người dùng đã nhập
            DsThamSo = moi;
            string f = Environment.GetEnvironmentVariable(BIEN_THAM_SO);
            _canhBaoGhiDe = new List<string>();
            if (!string.IsNullOrEmpty(f)) ThamSoTl.GhiDe(DsThamSo, f, VeBom, HangOng, _canhBaoGhiDe);
            ThamSoTl.CapNhatTraBang(DsThamSo);
            DuLieu = dq;
            TangNhap = dq.Tang.ConvertAll<TangQuet>(ChepTang); // chỉ đổi khi quét xong: huỷ hoặc lỗi giữa chừng thì bảng tầng vẫn khớp số liệu cũ
            if (nhan != null) Nhan = nhan;
            DauVao = null; KetQua = null;
            DungLai();
            PhatDoi();
        }

        public static TangQuet ChepTang(TangQuet t)
        {
            TangQuet c = new TangQuet();
            c.Chi = t.Chi; c.Ten = t.Ten; c.GocX = t.GocX; c.GocY = t.GocY; c.CaoSan = t.CaoSan; c.CaoOng = t.CaoOng;
            c.Khung = t.Khung == null ? null : (double[])t.Khung.Clone();
            return c;
        }

        // không nhận được gì thì nói ngay việc phải làm; đứng đầu danh sách vì dòng lệnh chỉ in 12 cảnh báo
        static void BaoTrong(DuLieuQuet dq)
        {
            const string LAM = " mở thẻ Số quét được, cột \"Nhận là\": chọn layer hoặc block đúng rồi bấm Nhận và quét lại.";
            if (dq.Dau.Count == 0)
                dq.CanhBao.Insert(0, dq.Hong.Count > 0 ? "Không nhận được đầu phun nào: chỉ tính họng nước. Bản vẽ có đầu phun thì" + LAM : "Không nhận được đầu phun, tủ họng nào:" + LAM);
            if (dq.Doan.Count == 0) dq.CanhBao.Insert(0, "Không nhận được ống nào:" + LAM);
        }

        /// Bản vẽ của phiên vừa lưu sang tên khác: vẫn phiên đó, chỉ đổi tên hiện và thư mục ghi kết quả.
        public static void DoiTen(string ten, string thuMucKq)
        {
            BanVe = ten; ThuMucKq = thuMucKq;
            if (DuLieu != null) DuLieu.BanVe = ten;
            if (KetQua != null && KetQua.So != null) KetQua.So.BanVe = ten;
        }

        // ô Nguon = Nhap của danh sách cũ chép sang danh sách mới (cùng mã), trừ ô do bản vẽ quyết định (TL_VUNG)
        static void GiuNhap(List<ThamSo> cu, List<ThamSo> moi)
        {
            foreach (ThamSo t in cu)
            {
                if (t == null || t.Nguon != NguonSo.Nhap || t.Ma == "TL_VUNG") continue;
                ThamSo m = ThamSoTl.Tim(moi, t.Ma);
                if (m == null || m.ChiDoc) continue;
                m.GiaTri = t.GiaTri; m.Nguon = NguonSo.Nhap;
            }
        }

        // Dung sai, cách đọc Z, họng (cao van) lấy từ lưới tham số khi đọc được; không thì mặc định quét.
        static DauVaoMang DvQuet()
        {
            DauVaoMang q = DauVaoMang.MacDinhQuet();
            if (DsThamSo == null) return q;
            try
            {
                DauVaoMang d = ThamSoTl.DocVao(DsThamSo, DuLieu, VeBom, HangOng, new List<string>());
                if (d == null) return q;
                q.DsNut = d.DsNut; q.DsDau = d.DsDau; q.DsHong = d.DsHong; q.DsOngDung = d.DsOngDung; q.DsChuDn = d.DsChuDn;
                q.ZThatTuyetDoi = d.ZThatTuyetDoi; q.NoiGiao = d.NoiGiao; q.ChenhDau = d.ChenhDau; q.Hong = d.Hong;
            }
            catch (Exception) { } // tham số chưa đủ (nhóm…) chỉ ảnh hưởng lúc Tính; dựng xem trước dùng mặc định quét
            return q;
        }

        static void DungLai()
        {
            if (DuLieu == null) { Mang = null; MoHinh = null; return; }
            Mang = DungDoThi.Dung(DuLieu, DvQuet());
            MoHinh = MoHinhThuyLuc.Tao(Mang, null, 0);
        }

        // ---------------- tính ----------------

        static string _dauVao = ""; // DauVaoChu của lần Tính gần nhất

        /// Tham số, đoạn về bơm hoặc hàng ống B.2 đã đổi từ lần Tính ra KetQua: kết quả là của số cũ, không lưu phương án, không ghi thuyết minh.
        public static bool ThamSoDoi { get { return KetQua != null && DauVaoChu() != _dauVao; } }

        static string DauVaoChu()
        {
            StringBuilder s = new StringBuilder();
            if (DsThamSo != null) foreach (ThamSo t in DsThamSo) s.Append(t.Ma).Append('=').Append(t.GiaTri).Append('|').Append(t.Nguon).Append('\n');
            foreach (DoanVeBom d in VeBom) s.Append(d.Dn).Append('|').Append(d.L).Append('|').Append(d.CaQ).Append('|').Append(d.Hut).Append('|').Append(d.KtGhiDe).Append('\n');
            foreach (KeyValuePair<int, HangB2> h in HangOng) if (h.Value != null) s.Append(h.Key).Append('|').Append(h.Value.Loai).Append('|').Append(h.Value.Od).Append('|').Append(h.Value.Day).Append('\n');
            return s.ToString();
        }

        public static KetQuaMang Tinh()
        {
            _dauVao = DauVaoChu();
            KetQuaMang kq = new KetQuaMang();
            if (DuLieu == null)
            {
                kq.Loi.Add("Chưa quét bản vẽ: chạy PCCC_TT_THUYLUC (nút Quét bản vẽ) trước.");
                TrinhBayTl.DienSo(kq, null, null, DsThamSo);
                KetQua = kq; PhatDoi();
                return kq;
            }
            List<string> loi = new List<string>();
            if (CanQuetLai()) loi.Add("Bảng tầng đã đổi khung / gốc / số tầng so với lần quét: bấm Quét bản vẽ (quét lại) rồi Tính.");
            DauVaoMang dv = null;
            try { dv = ThamSoTl.DocVao(DsThamSo, DuLieu, VeBom, HangOng, loi); if (dv != null) dv.CanhBaoVao.AddRange(_canhBaoGhiDe); }
            catch (Exception ex) { loi.Add("Đọc tham số lỗi: " + ex.Message); }
            if (dv == null && loi.Count == 0) loi.Add("Không đọc được tham số thủy lực.");
            DauVao = dv;
            if (loi.Count > 0)
            {
                kq.Loi.AddRange(loi);
                if (dv != null) kq.Nhom = dv.Nhom;
                TrinhBayTl.DienSo(kq, Mang, dv, DsThamSo);
            }
            else
            {
                Mang = DungDoThi.Dung(DuLieu, dv);
                kq = GiaiMang.Giai(Mang, dv);
                TrinhBayTl.DatTenNut(Mang, kq); // trước DienSo, mô hình, KqJson: mọi nơi cùng một bộ tên nút
                if (kq.Loi.Count == 0) KiemBomChon(kq, dv);
                kq.Nhom = dv.Nhom;
                TrinhBayTl.DienSo(kq, Mang, dv, DsThamSo);
            }
            if (kq.So == null) { kq.So = new SoTinh(); foreach (string l in kq.Loi) kq.So.ThemKiem("Lỗi chặn — chưa tính được", "sửa số liệu rồi tính lại", l, false, false, ""); }
            kq.So.BanVe = BanVe;
            MoHinh = MoHinhThuyLuc.Tao(Mang, kq, 0);
            try
            {
                PhepChieu pc = PhepChieuSoDo();
                kq.So.AnhPng = VeGdi.Png(SoDoKg.Dung(Mang, kq, dv, pc, DzTang(pc), 0), 2400, 2400);
                kq.So.ChuThichAnh = "Sơ đồ không gian (TCVN 7336:2021 B.1.7) — " + TenKieuSoDo() + " (quy ước chọn được, CHƯA CÓ NGUYÊN VĂN về kiểu hình chiếu); tên nút trùng bảng.";
            }
            catch (Exception ex) { kq.So.GhiChu.Add("Không tạo được ảnh sơ đồ: " + ex.Message); }
            KetQua = kq;
            CapNhatBangPa();
            PhatDoi();
            return kq;
        }

        // bơm / bể người dùng chọn nhỏ hơn kết quả tính ⇒ thêm câu báo (KHÔNG ĐẠT ở K22, K23), không chặn tính
        static void KiemBomChon(KetQuaMang kq, DauVaoMang dv)
        {
            SoChon(kq, "Bơm chọn không đủ: Q", dv.QBomChon, kq.Qbom, 2, "l/s", "TL_BOM_Q");
            SoChon(kq, "Bơm chọn không đủ: H", dv.HBomChon, kq.PB_m, 1, "m", "TL_BOM_H");
            SoChon(kq, "Bể chọn không đủ: V", dv.VBeChon, kq.WBe, 2, "m³", "TL_BE");
        }

        // số cần làm tròn lên như bảng TỔNG: thiếu ít thì hai số in ra vẫn khác nhau
        static void SoChon(KetQuaMang kq, string dau, double chon, double can, int soLe, string dv, string ma)
        {
            if (chon < can - 1e-6) kq.CanhBao.Add(dau + " chọn " + SoVn.VietGon(chon, 4) + " " + dv + " < " + TrinhBayTl.LenSo(can, soLe) + " " + dv + " cần theo tính toán (" + ma + ")");
        }

        /// Số của ô tham số mã ma (ô trống / sai ⇒ giá trị mặc định của ô ⇒ duPhong). Dùng cho tham số sơ đồ.
        internal static double SoThamSo(string ma, double duPhong)
        {
            ThamSo t = ThamSoTl.Tim(DsThamSo, ma);
            if (t == null) return duPhong;
            double x = t.So();
            if (double.IsNaN(x)) x = SoVn.DocSoNhap(t.GiaTriMacDinh);
            return double.IsNaN(x) ? duPhong : x;
        }

        /// Có ghi khu vực tính toán, tên nút lên sơ đồ không gian vẽ trong bản vẽ không (TL_SD_KQ).
        internal static bool SoDoGhiKq() { ThamSo t = ThamSoTl.Tim(DsThamSo, "TL_SD_KQ"); return t != null && t.GiaTri == "Có"; }
        /// "BOP" / "COP" = ghi cao độ cạnh chữ DN của sơ đồ không gian (TL_SD_CAO_DO), "" = không.
        internal static string SoDoCaoDo() { ThamSo t = ThamSoTl.Tim(DsThamSo, "TL_SD_CAO_DO"); return t != null && (t.GiaTri == "BOP" || t.GiaTri == "COP") ? t.GiaTri : ""; }

        /// Cao chữ của sơ đồ ngoài thực, m = cao chữ in × mẫu số tỉ lệ. Tỉ lệ trống ⇒ tỉ lệ nhỏ nhất từ 1:100 mà mạng ống của sơ đồ không gian vừa 600 × 330 mm (tờ A1 còn chỗ cho bảng, khung tên).
        internal static double CaoChuSoDo()
        {
            double cao = SoThamSo("TL_SD_CAO_CHU", 2.5), tiLe = SoThamSo("TL_SD_TI_LE", double.NaN);
            if (!(tiLe > 0))
            {
                tiLe = 100;
                double u0 = double.MaxValue, v0 = double.MaxValue, u1 = double.MinValue, v1 = double.MinValue;
                if (Mang != null)
                {
                    PhepChieu pc = PhepChieuSoDo(); Dictionary<int, double> nang = MoHinhThuyLuc.NangTang(Mang, DzTang(pc));
                    foreach (NutMang n in Mang.Nut) { double u, v; pc.Chieu(n.X, n.Y, n.Z + MoHinhThuyLuc.Nang(nang, n.Tang), out u, out v); u0 = Math.Min(u0, u); u1 = Math.Max(u1, u); v0 = Math.Min(v0, v); v1 = Math.Max(v1, v); }
                }
                foreach (double x in new double[] { 150, 200, 250, 300, 400, 500, 750, 1000 }) if (u1 - u0 > 0.6 * tiLe || v1 - v0 > 0.33 * tiLe) tiLe = x;
            }
            return (cao > 0 ? cao : 2.5) / 1000 * tiLe;
        }

        static bool SoDoXien() { ThamSo t = ThamSoTl.Tim(DsThamSo, "TL_SD_KIEU"); return t != null && t.GiaTri == ThamSoTl.SD_KIEU[1]; }

        /// Chữ chú thích của kiểu sơ đồ đang chọn.
        public static string TenKieuSoDo()
        {
            return SoDoXien() ? "trục đo xiên góc " + SoVn.VietGon(SoThamSo("TL_SD_GOC", 45), 1) + "°, hệ số " + SoVn.VietGon(SoThamSo("TL_SD_HE_SO", 0.5), 2) : "trục đo đều 30°/30°";
        }

        /// Phép chiếu của sơ đồ theo TL_SD_KIEU — chung cho CAD, ảnh thuyết minh và khung xem 3D.
        public static PhepChieu PhepChieuSoDo()
        {
            PhepChieu pc = SoDoXien() ? PhepChieu.TrucDoXien(SoThamSo("TL_SD_GOC", 45), SoThamSo("TL_SD_HE_SO", 0.5)) : PhepChieu.TrucDoDeu();
            double xoay = SoThamSo("TL_SD_XOAY", double.NaN);
            pc.Goc = double.IsNaN(xoay) ? MoHinhThuyLuc.GocXoay(Mang, DuLieu == null ? null : DuLieu.Noc) : xoay * Math.PI / 180;
            return pc;
        }

        /// Khoảng nâng mỗi tầng của sơ đồ: TL_SD_TACH_TANG; trống ⇒ tự (độ cao hình chiếu lớn nhất một tầng + 2 m).
        internal static double DzTang(PhepChieu pc)
        {
            ThamSo t = ThamSoTl.Tim(DsThamSo, "TL_SD_TACH_TANG");
            double x = t == null ? double.NaN : t.So();
            return double.IsNaN(x) || x <= 0 ? MoHinhThuyLuc.DzTangTuDong(Mang, pc) : x;
        }

        // ---------------- sửa không quét lại ----------------

        /// Sửa DN một dòng thẻ Đoạn ống (khoa = DoanMang.Khoa; ống đứng: cả trục). dn = 0 ⇒ bỏ số sửa, trả DN của bản vẽ. Dựng lại mạng, bỏ kết quả cũ.
        public static void SuaDn(string khoa, int dn)
        {
            if (DuLieu == null || string.IsNullOrEmpty(khoa)) return;
            foreach (string k in KhoaDn(khoa))
                if (dn > 0) DnNhap[k] = new int[] { dn, SoCanh(DuLieu, k) }; else DnNhap.Remove(k);
            ApDn(DuLieu);
            KetQua = null;
            DungLai();
            PhatDoi();
        }

        /// Dòng thẻ Đoạn ống đang mang DN sửa tay.
        public static bool DnDaSua(string khoa) { return KhoaDn(khoa).Exists(k => DnNhap.ContainsKey(k)); }

        // khoá dòng thẻ Đoạn ống ⇒ khoá của DnNhap; ống đứng "dung:<tên trục>#<tầng>" ⇒ handle mọi ký hiệu của trục (tên trục không tên "?1" đổi theo lần quét)
        static List<string> KhoaDn(string khoa)
        {
            List<string> ds;
            if (!khoa.StartsWith("dung:", StringComparison.Ordinal)) return new List<string> { khoa };
            return Mang != null && Mang.KyHieuDung.TryGetValue(khoa.Substring(0, khoa.LastIndexOf('#')), out ds) ? ds.ConvertAll(h => "dung:" + h) : new List<string>();
        }

        // số cạnh đã quét của đường mang khoá "<handle>#<cạnh>"; 0 = ống đứng, tủ, hoặc đường không có trong lần quét
        static int SoCanh(DuLieuQuet dq, string khoa)
        {
            string dau = khoa.Substring(0, khoa.LastIndexOf('#') + 1);
            return dau == "" ? 0 : dq.Doan.FindAll(d => d.Khoa.StartsWith(dau, StringComparison.Ordinal)).Count;
        }

        // Polyline đổi số cạnh từ lúc sửa DN ⇒ chỉ số cạnh không còn trỏ đúng đoạn: bỏ DN sửa tay của đường đó và báo.
        // Ống đứng tự nối khoá theo chỉ số tầng ⇒ bảng tầng đổi (số tầng, khung, gốc) thì cũng vậy.
        // shortcut: không so toạ độ; đảo chiều polyline (REVERSE) giữ nguyên số cạnh nên DN sang cạnh đối xứng — thêm so toạ độ khi có người gặp
        static void BoDnLech(DuLieuQuet dq)
        {
            const string TU_NOI = "dung:" + DungDoThi.KHOA_TU_NOI;
            int bo = 0; bool doiTang = CanQuetLai(dq.Tang); List<string> tuNoi = new List<string>();
            foreach (string k in new List<string>(DnNhap.Keys))
            {
                int n = SoCanh(dq, k);
                if (n != 0 && n != DnNhap[k][1]) { DnNhap.Remove(k); bo++; }
                else if (doiTang && k.StartsWith(TU_NOI, StringComparison.Ordinal))
                {
                    int chi = int.Parse(k.Substring(TU_NOI.Length), CultureInfo.InvariantCulture);
                    tuNoi.Add("DN" + DnNhap[k][0] + (chi < DuLieu.Tang.Count ? " (" + DuLieu.Tang[chi].Ten + ")" : "")); DnNhap.Remove(k);
                }
            }
            if (tuNoi.Count > 0) dq.CanhBao.Add("DN sửa tay của ống đứng tự nối đã bỏ vì bảng tầng đổi số tầng, khung hoặc gốc: " + string.Join(", ", tuNoi.ToArray()) + " — kiểm lại DN ống đứng ở thẻ Đoạn ống rồi nhập lại.");
            if (bo > 0) dq.CanhBao.Add(bo + " DN sửa tay ở thẻ Đoạn ống đã bỏ vì polyline đổi số cạnh từ lúc sửa: kiểm lại DN rồi nhập lại.");
        }

        // trả mọi chỗ về DN của bản vẽ rồi ghi lại các DN đang sửa (gọi bao nhiêu lần cũng như một)
        static void ApDn(DuLieuQuet dq)
        {
            int[] v;
            foreach (DoanTho d in dq.Doan)
            {
                if (d.DnGoc >= 0) { d.Dn = d.DnGoc; d.NguonDn = d.NguonDnGoc; d.DnGoc = -1; }
                if (DnNhap.TryGetValue(d.Khoa, out v)) { d.DnGoc = d.Dn; d.NguonDnGoc = d.NguonDn; d.Dn = v[0]; d.NguonDn = "nhap"; }
            }
            foreach (OngDungTho o in dq.OngDung)
            {
                if (o.DnGoc >= 0) { o.Dn = o.DnGoc; o.DnGoc = -1; }
                if (DnNhap.TryGetValue("dung:" + o.Handle, out v)) { o.DnGoc = o.Dn; o.Dn = v[0]; }
            }
            // ống đứng tự nối không có ký hiệu để giữ DN sửa tay: khoá "dung:tự nối <chỉ số tầng>", chuyển cho DungDoThi bằng một chữ riêng loại
            dq.Chu.RemoveAll(x => x.Loai == DungDoThi.CHU_TU_NOI);
            foreach (TangQuet t in dq.Tang)
                if (DnNhap.TryGetValue("dung:" + DungDoThi.KHOA_TU_NOI + t.Chi, out v)) dq.Chu.Add(new ChuTho { Loai = DungDoThi.CHU_TU_NOI, Tang = t.Chi, Chu = "DN" + v[0] });
            foreach (HongTho t in dq.Hong)
            {
                if (t.DnGoc >= 0) { t.Dn = t.DnGoc; t.DnGoc = -1; }
                if (DnNhap.TryGetValue("hong:" + t.Handle, out v)) { t.DnGoc = t.Dn; t.Dn = v[0]; }
            }
        }

        /// PCCC_TT_GAN vừa ghi / xoá dữ liệu gán của các handle: bỏ K, DN đang sửa tay của chúng để lần quét sau lấy đúng số vừa gán. Trả số đối tượng có số bị bỏ.
        public static int BoNhap(ICollection<string> handle, bool k, bool dn)
        {
            HashSet<string> hs = new HashSet<string>(handle, StringComparer.Ordinal), bo = new HashSet<string>(StringComparer.Ordinal);
            if (k) foreach (string h in hs) if (KNhap.Remove(h)) bo.Add(h);
            if (!dn) return bo.Count;
            if (Mang != null) foreach (List<string> truc in Mang.KyHieuDung.Values) if (truc.Exists(h => hs.Contains(h))) hs.UnionWith(truc); // gán một ký hiệu là gán cả trục
            foreach (string kh in new List<string>(DnNhap.Keys))
            {
                int j = kh.LastIndexOf('#');
                string h = j >= 0 ? kh.Substring(0, j) : kh.Substring(kh.IndexOf(':') + 1);
                if (hs.Contains(h)) { DnNhap.Remove(kh); bo.Add(h); }
            }
            return bo.Count;
        }

        /// Sửa K các đầu (handle) ở thẻ Đầu phun (K): k dạng lõi; NaN ⇒ bỏ sửa, trả K đọc từ bản vẽ (KGoc). Dựng lại mạng, bỏ kết quả cũ.
        public static void SuaK(ICollection<string> handle, double k)
        {
            if (DuLieu == null || handle == null || handle.Count == 0) return;
            HashSet<string> hs = new HashSet<string>(handle, StringComparer.Ordinal);
            foreach (DauTho d in DuLieu.Dau)
            {
                if (!hs.Contains(d.Handle)) continue;
                if (!double.IsNaN(k)) { KNhap[d.Handle] = k; DatKNhap(d, k); continue; }
                KNhap.Remove(d.Handle);
                if (d.NguonK == "nhap") { d.K = d.KGoc; d.NguonK = d.NguonKGoc; }
            }
            KetQua = null;
            DungLai();
            PhatDoi();
        }

        static void DatKNhap(DauTho d, double k)
        {
            if (d.NguonK != "nhap") { d.KGoc = d.K; d.NguonKGoc = d.NguonK; }
            d.K = k; d.NguonK = "nhap";
        }

        /// PCCC_TT_GHIK đã ghi XData "k" cho các handle: K thành của bản vẽ (NguonK "xdata"), bỏ khỏi KNhap.
        public static void DaGhiK(ICollection<string> handle)
        {
            if (DuLieu == null || handle == null || handle.Count == 0) return;
            HashSet<string> hs = new HashSet<string>(handle, StringComparer.Ordinal);
            foreach (DauTho d in DuLieu.Dau)
                if (hs.Contains(d.Handle) && d.NguonK == "nhap") { d.NguonK = "xdata"; d.KGoc = d.K; d.NguonKGoc = "xdata"; }
            foreach (string h in hs) KNhap.Remove(h);
            PhatDoi();
        }

        public static void ThemTang()
        {
            TangQuet t = new TangQuet();
            t.Chi = TangNhap.Count; t.Ten = "Tầng " + (TangNhap.Count + 1);
            t.CaoSan = TangNhap.Count == 0 ? 0 : double.NaN;                   // từ tầng 2 bắt buộc nhập
            t.CaoOng = TangNhap.Count == 0 ? double.NaN : TangNhap[TangNhap.Count - 1].CaoOng;
            TangNhap.Add(t);
            PhatDoi();
        }

        public static void XoaTang(int chi)
        {
            if (chi < 0 || chi >= TangNhap.Count) return;
            TangNhap.RemoveAt(chi);
            for (int i = 0; i < TangNhap.Count; i++) TangNhap[i].Chi = i;
            PhatDoi();
        }

        public static void SuaTang(int chi, double caoSan, double caoOng)
        {
            if (chi >= 0 && chi < TangNhap.Count) { TangNhap[chi].CaoSan = caoSan; TangNhap[chi].CaoOng = caoOng; }
            if (DuLieu != null && chi >= 0 && chi < DuLieu.Tang.Count)
            {
                // bảng tầng lệch lần quét (đã xoá / thêm dòng, đổi khung): chỉ số dòng không còn trỏ đúng tầng đã quét ⇒ không ghi DuLieu
                if (!CanQuetLai()) { DuLieu.Tang[chi].CaoSan = caoSan; DuLieu.Tang[chi].CaoOng = caoOng; TrucBomMacDinh(); DungLai(); }
                KetQua = null;
            }
            PhatDoi();
        }

        // cao độ trục bơm mặc định theo sàn thấp nhất hiện có; ô người dùng đã sửa thì giữ số đó, chỉ đổi số trả về khi xoá trống ô
        static void TrucBomMacDinh()
        {
            ThamSo z = ThamSoTl.Tim(DsThamSo, "TL_Z_BOM");
            if (z == null) return;
            z.GiaTriMacDinh = ThamSoTl.Tim(ThamSoTl.TaoMacDinh(DuLieu), "TL_Z_BOM").GiaTriMacDinh;
            if (z.Nguon == NguonSo.MacDinh) z.GiaTri = z.GiaTriMacDinh;
        }

        /// Bảng tầng (TangNhap) không còn khớp lần quét (số tầng, khung, gốc) ⇒ phải quét lại. TangNhap rỗng (chưa dùng bảng) ⇒ false.
        public static bool CanQuetLai() { return CanQuetLai(TangNhap); }

        /// Như trên với bảng tầng vừa nhập ở dòng lệnh, chưa ghi vào TangNhap (người dùng còn có thể huỷ).
        public static bool CanQuetLai(List<TangQuet> tang)
        {
            if (DuLieu == null || tang.Count == 0) return false;
            if (DuLieu.Tang.Count != tang.Count) return true;
            for (int i = 0; i < tang.Count; i++)
            {
                TangQuet a = tang[i], b = DuLieu.Tang[i];
                if (!CungKhung(a.Khung, b.Khung) || Math.Abs(a.GocX - b.GocX) > 1e-6 || Math.Abs(a.GocY - b.GocY) > 1e-6) return true;
            }
            return false;
        }

        /// Bảng tầng đủ để quét (dùng chung cho hộp thoại TrangThuyLuc và lệnh TT_KiemBangTang). "" = đủ; i = tầng thiếu (-1 khi đủ).
        public static string ThieuTang(List<TangQuet> ds, out int i)
        {
            for (i = 0; i < ds.Count; i++)
            {
                TangQuet t = ds[i];
                string ten = "Tầng \"" + (string.IsNullOrEmpty(t.Ten) ? (i + 1).ToString() : t.Ten) + "\"";
                if (double.IsNaN(t.CaoOng)) return ten + " chưa có cao tim ống so với sàn";
                if (double.IsNaN(t.CaoSan)) return ten + " chưa có cao độ sàn";
                if (ds.Count > 1 && t.Khung == null) return ten + " chưa chọn khung: nhiều tầng thì mỗi tầng phải có khung riêng (nút Chọn trên bản vẽ…)";
            }
            i = -1;
            return "";
        }

        static bool CungKhung(double[] a, double[] b)
        {
            if (a == null || b == null) return a == b;
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (Math.Abs(a[i] - b[i]) > 1e-6) return false;
            return true;
        }

        /// PCCC_TT_MAI vừa đổi DuLieu.Noc: dựng lại mạng theo mái mới, bỏ kết quả cũ.
        public static void DoiMai() { KetQua = null; DungLai(); PhatDoi(); }

        /// nguonThem: chỗ nước vào thứ 2, 3… (null = không có); chỉ có nghĩa khi đã chỉ nguồn thứ nhất.
        /// false = đúng các nguồn đang có (Enter giữ nguồn trả lại chính các mảng đó): không đổi gì, kết quả còn nguyên.
        public static bool DatNguon(double[] nguon, double[] nguonHong, List<double[]> nguonThem = null)
        {
            if (DuLieu == null) return false;
            List<double[]> them = nguon == null || nguonThem == null ? new List<double[]>() : nguonThem;
            if (nguon == DuLieu.Nguon && nguonHong == DuLieu.NguonHong && (them == DuLieu.NguonThem || them.Count + DuLieu.NguonThem.Count == 0)) return false;
            DuLieu.Nguon = nguon; DuLieu.NguonHong = nguonHong; DuLieu.NguonThem = them;
            KetQua = null;
            DungLai();
            PhatDoi();
            return true;
        }

        public static void DatVung(string cach, List<double[]> daGiac, int tang)
        {
            if (DuLieu == null) return;
            string c = string.IsNullOrEmpty(cach) ? "TuDong" : cach;
            DuLieu.CachVung = c;
            DuLieu.DaGiac = c == "TuDong" ? null : daGiac;
            DuLieu.TangVung = c == "TuDong" ? -1 : tang;
            ThamSo t = ThamSoTl.Tim(DsThamSo, "TL_VUNG");
            if (t != null) { t.GiaTri = ThamSoTl.TenVung(c); t.Nguon = NguonSo.BanVe; }
            KetQua = null;
            MoHinh = MoHinhThuyLuc.Tao(Mang, null, 0); // khung 3D hết tô đậm phần tính của vùng cũ
            PhatDoi();
        }

        // ---------------- phương án ----------------

        public static void LuuPhuongAn(string ten)
        {
            if (KetQua == null || KetQua.Loi.Count > 0 || ThamSoDoi) return; // chưa có kết quả hợp lệ của tham số đang hiện: không có gì để lưu
            string t = (ten ?? "").Trim();
            if (t == "")
            {
                int k = 1;
                while (TimPa("PA" + k) >= 0) k++;
                t = "PA" + k;
            }
            KetQua.Ten = t;
            int i = TimPa(t);
            if (i >= 0) PhuongAn[i] = KetQua; else PhuongAn.Add(KetQua);
            CapNhatBangPa();
            PhatDoi();
        }

        // bảng PHƯƠNG ÁN trong KetQua.So (thuyết minh HTML, Table CAD của PCCC_TT_SODOKG) lập lại theo PhuongAn hiện có — không giữ bảng chụp lúc Tính
        static void CapNhatBangPa()
        {
            if (KetQua == null || KetQua.So == null) return;
            KetQua.So.Bang.RemoveAll(b => b.Ten == "PHƯƠNG ÁN");
            if (PhuongAn.Count > 0) KetQua.So.Bang.Add(BangPhuongAn());
        }

        static int TimPa(string ten)
        {
            for (int i = 0; i < PhuongAn.Count; i++) if (string.Equals(PhuongAn[i].Ten, ten, StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }

        public static void XoaPhuongAn(string ten)
        {
            int n = PhuongAn.RemoveAll(p => string.Equals(p.Ten, ten, StringComparison.OrdinalIgnoreCase));
            if (n > 0) { CapNhatBangPa(); PhatDoi(); }
        }

        public static BangKq BangPhuongAn()
        {
            BangKq b = new BangKq();
            b.Ten = "PHƯƠNG ÁN";
            b.Cot = new string[] { "Tên", "Nhóm", "Vùng (n; Stt m²)", "Q_CT (l/s)", "Q bơm (l/s)", "PB (MPa)", "PB (m)", "W bể (m³)" };
            double qb = double.NaN, pb = double.NaN, pbm = double.NaN, w = double.NaN;
            foreach (KetQuaMang p in PhuongAn)
            {
                b.Them(MucDat.ThongTin, p.Ten, p.Nhom, p.N + "; " + SoVn.Viet(p.Stt, 1), SoVn.Viet(p.Qct, 2), SoVn.Viet(p.Qbom, 2),
                    SoVn.Viet(p.PB, 3), SoVn.Viet(p.PB_m, 1), SoVn.Viet(p.WBe, 1));
                qb = Lon(qb, p.Qbom); pb = Lon(pb, p.PB); pbm = Lon(pbm, p.PB_m); w = Lon(w, p.WBe);
            }
            b.Them(MucDat.Dat, "Bơm chọn = max", "", "Q theo B.3.8, áp theo B.3.9 của từng phương án", "", SoVn.Viet(qb, 2), SoVn.Viet(pb, 3), SoVn.Viet(pbm, 1), SoVn.Viet(w, 1));
            return b;
        }

        static double Lon(double a, double b)
        {
            if (double.IsNaN(b)) return a;
            return double.IsNaN(a) || b > a ? b : a;
        }

        // ---------------- xuất ----------------

        /// Ghi thuyết minh HTML; chưa có kết quả ⇒ InvalidOperationException nêu việc cần làm (UI / lệnh hiện Message).
        public static string GhiThuyetMinh(string thuMuc)
        {
            if (KetQua == null) throw new InvalidOperationException("Chưa có kết quả: bấm Tính (hoặc chạy PCCC_TT_THUYLUC) trước khi ghi thuyết minh.");
            if (ThamSoDoi) throw new InvalidOperationException("Tham số đã đổi từ lần Tính gần nhất: bấm Tính trước khi ghi thuyết minh.");
            if (KetQua.So == null) { KetQua.So = new SoTinh(); foreach (string l in KetQua.Loi) KetQua.So.GhiChu.Add(l); }
            CapNhatBangPa();
            string md = null;
            string f = TimDuLieu.FileTriThuc(FILE_TRI_THUC);
            if (f != null) md = MdHtml.LayMuc(TimDuLieu.DocChu(f), 9);
            else if (!KetQua.So.GhiChu.Contains("Không tìm thấy " + FILE_TRI_THUC)) KetQua.So.GhiChu.Add("Không tìm thấy " + FILE_TRI_THUC + " — thuyết minh không có phụ lục căn cứ.");
            return ThuyetMinhHtml.Ghi(KetQua.So, md, string.IsNullOrEmpty(thuMuc) ? ThuMucKq : thuMuc, "THUY_LUC");
        }

        public static string DongQuet()
        {
            DuLieuQuet d = DuLieu;
            if (d == null) return "tang=0 doan=0 dau=0 hong=0 ong_dung=0 thieu_dn=0 dau_le=0 roi=0 minsert=0 dau_trong_block=0 ong_khac=0 chi_hong=0 nguon_them=0 nhan=" + Nhan.Count + " " + DemNguonK(null);
            HashSet<string> dung = new HashSet<string>(StringComparer.Ordinal);
            int thieu = 0;
            if (Mang != null)
                foreach (DoanMang m in Mang.Doan)
                {
                    if (m.Dn <= 0) thieu++;
                    if (m.OngDung) { string k = m.Khoa; int h = k.LastIndexOf('#'); dung.Add(h > 0 ? k.Substring(0, h) : k); }
                }
            return "tang=" + d.Tang.Count + " doan=" + d.Doan.Count + " dau=" + d.Dau.Count + " hong=" + d.Hong.Count + " ong_dung=" + dung.Count +
                " thieu_dn=" + thieu + " dau_le=" + (Mang == null ? 0 : Mang.DauLe.Count) + " roi=" + (Mang == null ? 0 : Mang.SoThanhPhanRoi) +
                " minsert=" + d.SoMInsert + " dau_trong_block=" + d.SoDauTrongBlock + " ong_khac=" + d.SoOngKhac +
                " chi_hong=" + (ThamSoTl.ChiHong(d) ? 1 : 0) + " nguon_them=" + d.NguonThem.Count + " nhan=" + Nhan.Count + " " + DemNguonK(d);
        }

        /// "k_xdata=.. k_thuoc_tinh=.. k_chu=.. k_ten_block=.. k_ghi_chu=.. k_nhap=.. k_mac_dinh=.." (số đầu theo nguồn K; dòng QUET + thẻ Số quét được).
        public static string DemNguonK(DuLieuQuet d)
        {
            string[] ma = { "xdata", "thuoc_tinh", "chu", "ten_block", "ghi_chu", "nhap", "" };
            int[] n = new int[ma.Length];
            if (d != null) foreach (DauTho x in d.Dau) { int i = Array.IndexOf(ma, x.NguonK ?? ""); n[i < 0 ? ma.Length - 1 : i]++; }
            StringBuilder s = new StringBuilder();
            for (int i = 0; i < ma.Length; i++) s.Append(i > 0 ? " " : "").Append("k_").Append(ma[i] == "" ? "mac_dinh" : ma[i]).Append('=').Append(n[i]);
            return s.ToString();
        }

        public static string KqJson()
        {
            KetQuaMang k = KetQua;
            StringBuilder s = new StringBuilder("{");
            s.Append("\"loi\":[");
            if (k == null) s.Append(Chuoi("chưa tính"));
            else for (int i = 0; i < k.Loi.Count; i++) { if (i > 0) s.Append(','); s.Append(Chuoi(k.Loi[i])); }
            s.Append(']');
            if (k == null) { s.Append(",\"pa\":").Append(PhuongAn.Count).Append(",\"ket_luan\":\"KHONG_DAT\"}"); return s.ToString(); }
            int dau = 0;
            if (Mang != null) foreach (NutMang n in Mang.Nut) if (n.Loai == LoaiNut.DauPhun) dau++;
            string chuDao = Mang != null && k.DauChuDao >= 0 && k.DauChuDao < Mang.Nut.Count ? Mang.Nut[k.DauChuDao].Nhan : "";
            s.Append(",\"canh_bao\":").Append(k.CanhBao.Count);
            s.Append(",\"chi_hong\":").Append(k.ChiHong ? "true" : "false");
            s.Append(",\"nguon_them\":").Append(DuLieu == null ? 0 : DuLieu.NguonThem.Count);
            s.Append(",\"nhan\":").Append(Nhan.Count);
            s.Append(",\"dau\":").Append(dau);
            s.Append(",\"doan\":").Append(Mang == null ? 0 : Mang.Doan.Count);
            s.Append(",\"hoat_dong\":").Append(k.DauHoatDong.Count);
            s.Append(",\"chu_dao\":").Append(Chuoi(chuDao));
            So(s, "q1", k.Q1); So(s, "p1", k.P1); So(s, "stt", k.Stt); So(s, "qyc", k.Qyc); So(s, "qct", k.Qct);
            So(s, "pnguon", k.PNguon); So(s, "pj", k.PJ); So(s, "pb", k.PB); So(s, "pb_m", k.PB_m); So(s, "qbom", k.Qbom);
            So(s, "be", k.WBe); So(s, "vmax", k.VMax); So(s, "ap_hong", k.ApHong);
            So(s, "h_tinh_max", k.HTinhMax);
            s.Append(",\"vung_chua_thu\":").Append(k.VungChuaThu);
            VungJson(s, "vung_q", k.VungQ); VungJson(s, "vung_gon", k.VungGon);
            s.Append(",\"so_khoi_vong\":").Append(k.SoKhoiVong);
            // khối vòng đã quy (mục 4.3b): n, x theo nhãn nút (như chu_dao), loại 0 vòng đơn | 1 khối nhiều vòng | 2 x giữa vùng; px1/px2 áp cuối hai nửa (null khi loại 2)
            s.Append(",\"khoi\":[");
            for (int i = 0; i < k.NutKhoi.Count; i++)
            {
                int[] kv = k.NutKhoi[i];
                double[] px = i < k.PxKhoi.Count ? k.PxKhoi[i] : new double[] { double.NaN, double.NaN };
                if (i > 0) s.Append(',');
                s.Append("{\"n\":").Append(Chuoi(NhanNut(kv[0]))).Append(",\"x\":").Append(Chuoi(NhanNut(kv[1])))
                 .Append(",\"loai\":").Append(kv[3]).Append(",\"so_doan\":").Append(kv[2]);
                So(s, "px1", px[0]); So(s, "px2", px[1]);
                s.Append('}');
            }
            s.Append(']');
            s.Append(",\"cach_giai\":").Append(Chuoi(k.CachGiai));
            s.Append(",\"pa\":").Append(PhuongAn.Count);
            string kl = "KHONG_DAT";
            if (k.Loi.Count == 0 && k.So != null)
            {
                MucDat m = k.So.KetLuan();
                kl = m == MucDat.KhongDat ? "KHONG_DAT" : m == MucDat.CanhBao ? "CANH_BAO" : "DAT";
            }
            s.Append(",\"ket_luan\":\"").Append(kl).Append("\"}");
            return s.ToString();
        }

        // vùng của phương án khác (VungQ, VungGon): null = không có
        static void VungJson(StringBuilder s, string khoa, KetQuaMang v)
        {
            s.Append(",\"").Append(khoa).Append("\":");
            if (v == null) { s.Append("null"); return; }
            s.Append("{\"hoat_dong\":").Append(v.N);
            So(s, "stt", v.Stt); So(s, "qct", v.Qct); So(s, "pb", v.PB); So(s, "qbom", v.Qbom);
            s.Append('}');
        }

        static string NhanNut(int v) { return Mang != null && v >= 0 && v < Mang.Nut.Count ? Mang.Nut[v].Nhan : ""; }

        static void So(StringBuilder s, string khoa, double x)
        {
            s.Append(",\"").Append(khoa).Append("\":");
            s.Append(double.IsNaN(x) || double.IsInfinity(x) ? "null" : x.ToString("R", CultureInfo.InvariantCulture));
        }

        static string Chuoi(string x)
        {
            StringBuilder s = new StringBuilder("\"");
            foreach (char c in x ?? "")
            {
                if (c == '"') s.Append("\\\"");
                else if (c == '\\') s.Append("\\\\");
                else if (c < ' ') s.Append("\\u").Append(((int)c).ToString("x4"));
                else s.Append(c);
            }
            return s.Append('"').ToString();
        }

        /// Ghi KQ.json (UTF-8 không BOM) vào thư mục kết quả; trả đường dẫn.
        internal static string GhiKqJson(string thuMuc)
        {
            string d = string.IsNullOrEmpty(thuMuc) ? (string.IsNullOrEmpty(ThuMucKq) ? Path.Combine(Path.GetTempPath(), "TKPCCC_TinhToan") : ThuMucKq) : thuMuc;
            Directory.CreateDirectory(d);
            string f = Path.Combine(d, "KQ.json");
            File.WriteAllText(f, KqJson(), new UTF8Encoding(false));
            return f;
        }
    }
}
