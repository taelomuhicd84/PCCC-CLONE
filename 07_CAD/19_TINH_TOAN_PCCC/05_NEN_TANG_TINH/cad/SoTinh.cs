// Khung tính toán PCCC — sổ bước tính dùng chung mọi hạng mục (tham số, bước, phép kiểm, bảng kết quả). File THUẦN.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan
{
    public enum NguonSo { BanVe, Nhap, MacDinh, Tinh, Thieu }   // màu ô: xanh / trắng / xám / xám nhạt / cam
    public enum MucDat { ThongTin, Dat, CanhBao, KhongDat }

    public class ThamSo
    {
        public string Ma;            // khoá duy nhất, = cột Mã bảng mục 3 của file tri thức ⇒ neo nút ?
        public string Nhom, Ten, KyHieu, DonVi;
        public string GiaTri = "";   // chuỗi hiện / nhập (kiểu VN)
        public string GiaTriMacDinh = "";
        public NguonSo Nguon;
        public NguonSo NguonTrong = NguonSo.Thieu;          // nguồn khi xoá trống ô không có trị số mặc định: Thieu = bắt buộc nhập; MacDinh / Tinh = để trống được
        public string CanCu = "";
        public string GhiChu = "";   // tooltip
        public string[] LuaChon;     // null = ô tự do; khác null = hộp chọn
        public bool ChiDoc;
        public double Min = double.NaN, Max = double.NaN;   // miền hợp lệ (NaN = không kiểm)
        public Func<string> Kiem;                           // kiểm riêng thay Min / Max (K đầu phun: số kèm đơn vị, miền xét sau khi đổi đơn vị); "" = hợp lệ

        /// Hộp chọn, ô có Kiem riêng: số đầu tiên; ô thường: cả ô phải là một số (SoVn.DocO). Không đọc được ⇒ NaN.
        public double So() { string loi; return LuaChon != null || Kiem != null ? SoVn.DocSoNhap(GiaTri) : SoVn.DocO(GiaTri, DonVi, out loi); }
        public string Neo() { return "r-" + ChuVn.Slug(Ma); }

        /// "" nếu ô trống / hộp chọn / không có miền / trong miền. Ngoài miền: "Tên = 3.200 ngoài miền [-50; 300] — có phải 3,2?"
        /// (gợi ý khi x/1000 nằm trong miền: bắt lỗi gõ "3.200" mà docSoVN đọc là 3200).
        public string NgoaiMien()
        {
            if (string.IsNullOrEmpty(GiaTri) || GiaTri.Trim().Length == 0 || LuaChon != null) return "";
            if (Kiem != null) return Kiem();
            if (double.IsNaN(Min) && double.IsNaN(Max)) return "";
            string ten = string.IsNullOrEmpty(Ten) ? (Ma ?? "") : Ten, loi;
            double x = SoVn.DocO(GiaTri, DonVi, out loi);
            if (loi.Length > 0) return ten + ": " + loi;
            if (TrongMien(x)) return "";
            string t = ten + " = " + GiaTri + " ngoài miền [" + (double.IsNaN(Min) ? "-∞" : SoVn.VietGon(Min, 6)) + "; "
                + (double.IsNaN(Max) ? "+∞" : SoVn.VietGon(Max, 6)) + "]";
            if (GiaTri.IndexOf('.') >= 0 && TrongMien(x / 1000)) t +=" — có phải " + SoVn.VietGon(x / 1000, 6) + "?";
            return t;
        }

        bool TrongMien(double x)
        {
            return (double.IsNaN(Min) || x >= Min) && (double.IsNaN(Max) || x <= Max);
        }
    }

    public class BuocTinh { public string Nhom, Ten, CongThuc, KyHieu, ThaySo, KetQua, DonVi, CanCu; public MucDat Muc; }
    public class PhepKiem { public string Ten, DieuKien, GiaTri, CanCu, GhiChu; public MucDat Muc; }

    public class BangKq
    {
        public string Ten; public string[] Cot;
        public bool HoSo;       // bảng theo khuôn hồ sơ nộp: ô đầu trống = gộp với ô trên; thuyết minh xếp theo thứ tự hồ sơ
        public List<string[]> Hang = new List<string[]>();     // hàng ít ô hơn số cột: ô cuối trải hết các cột còn lại
        public List<MucDat> MucHang = new List<MucDat>();
        /// Ô bảng hồ sơ canh giữa: số, ký hiệu; cột đầu có chữ dài và cột cuối (căn cứ, ghi chú) canh trái. dai = số chữ của dòng dài nhất.
        public bool CanGiua(int cot, int soCot, int dai) { return HoSo && (cot == 0 ? dai <= 10 : cot < soCot - 1 && dai <= 36); }
        public void Them(MucDat muc, params string[] o) { Hang.Add(o); MucHang.Add(muc); }
    }

    public class SoTinh
    {
        public string TieuDe, HangMuc, BanVe, CheDo;     // CheDo: "Theo bản vẽ" | "Tính nhanh"
        public string LuuYDau = "";                     // khối lưu ý in ở ĐẦU thuyết minh (sau dòng Chế độ); "" = không in
        public DateTime Luc = DateTime.Now;
        public List<ThamSo> DsThamSo = new List<ThamSo>();
        public List<BuocTinh> Buoc = new List<BuocTinh>();
        public List<PhepKiem> Kiem = new List<PhepKiem>();
        public List<BangKq> Bang = new List<BangKq>();
        public List<string> GhiChu = new List<string>();
        public byte[] AnhPng, AnhPhong; /* AnhPhong: phần cần đọc chữ nhỏ, phóng to; null = không cần */ public string ChuThichAnh;

        public BuocTinh ThemBuoc(string nhom, string ten, string congThuc, string kyHieu, string thaySo, string ketQua, string donVi, string canCu)
        {
            BuocTinh b = new BuocTinh();
            b.Nhom = nhom ?? ""; b.Ten = ten ?? ""; b.CongThuc = congThuc ?? ""; b.KyHieu = kyHieu ?? ""; b.ThaySo = thaySo ?? "";
            b.KetQua = ketQua ?? ""; b.DonVi = donVi ?? ""; b.CanCu = canCu ?? ""; b.Muc = MucDat.ThongTin;
            Buoc.Add(b);
            return b;
        }

        /// dat ⇒ Dat; không đạt ⇒ CanhBao (chiCanhBao) hoặc KhongDat.
        public PhepKiem ThemKiem(string ten, string dieuKien, string giaTri, bool dat, bool chiCanhBao, string canCu)
        {
            PhepKiem k = new PhepKiem();
            k.Ten = ten ?? ""; k.DieuKien = dieuKien ?? ""; k.GiaTri = giaTri ?? ""; k.CanCu = canCu ?? ""; k.GhiChu = "";
            k.Muc = dat ? MucDat.Dat : (chiCanhBao ? MucDat.CanhBao : MucDat.KhongDat);
            Kiem.Add(k);
            return k;
        }

        /// KhongDat nếu có phép kiểm KhongDat; CanhBao nếu có; còn lại Dat.
        public MucDat KetLuan()
        {
            bool canhBao = false;
            foreach (PhepKiem k in Kiem)
            {
                if (k.Muc == MucDat.KhongDat) return MucDat.KhongDat;
                if (k.Muc == MucDat.CanhBao) canhBao = true;
            }
            return canhBao ? MucDat.CanhBao : MucDat.Dat;
        }

        /// Chữ hiện cho người dùng của một mức (bảng, thuyết minh, UI dùng chung).
        public static string ChuMuc(MucDat m)
        {
            switch (m)
            {
                case MucDat.Dat: return "ĐẠT";
                case MucDat.CanhBao: return "CẢNH BÁO";
                case MucDat.KhongDat: return "KHÔNG ĐẠT";
                default: return "Thông tin";
            }
        }
    }
}
