// KieuTs.cs — kiểu dữ liệu chế độ TÍNH NHANH (chép lõi web thuy_luc.ts), hợp đồng mục 3.5 KE_HOACH_THUY_LUC.md.
// CHỈ trường + SaoChep. Đơn vị: Q l/s, P MPa, L m, DN mm, KT l6/s2 (số Bảng B.2 dùng thẳng), K dạng lõi q = K·√P. NaN = chưa có.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public class TsDoan
    {
        public int Dn; public double L; public double Kt = double.NaN; public bool Ca; public string Nut = "";
        public double D = double.NaN; // d trong (mm) khi SuaR4 (L4); NaN = theo ống thép dẫn khí và nước
        public TsDoan SaoChep()
        {
            TsDoan d = new TsDoan();
            d.Dn = Dn; d.L = L; d.Kt = Kt; d.Ca = Ca; d.Nut = Nut; d.D = D;
            return d;
        }
        internal static List<TsDoan> ChepDs(List<TsDoan> ds)
        {
            if (ds == null) return null;
            List<TsDoan> kq = new List<TsDoan>();
            foreach (TsDoan d in ds) kq.Add(d == null ? null : d.SaoChep());
            return kq;
        }
    }

    public class TsHong
    {
        public double SoTia, QTia, QTiaH6 = double.NaN, PLang, LVoi, Kp, L1, A1, L2, A2;
        public TsHong SaoChep()
        {
            TsHong h = new TsHong();
            h.SoTia = SoTia; h.QTia = QTia; h.QTiaH6 = QTiaH6; h.PLang = PLang; h.LVoi = LVoi; h.Kp = Kp;
            h.L1 = L1; h.A1 = A1; h.L2 = L2; h.A2 = A2;
            return h;
        }
    }

    public class TsHang
    {
        public int ChiSo; public List<TsDoan> Trai = new List<TsDoan>(); public List<TsDoan> Phai; /* null = không */
        internal TsHang Chep()
        {
            TsHang h = new TsHang();
            h.ChiSo = ChiSo; h.Trai = TsDoan.ChepDs(Trai) ?? new List<TsDoan>(); h.Phai = TsDoan.ChepDs(Phai);
            return h;
        }
    }

    public class TsSoLieu
    {
        public double K = double.NaN, KGpm = double.NaN, Q1, QMin, Z, PH = double.NaN, QNgoai = double.NaN, PVan = double.NaN;
        public List<TsDoan> NhanhTrai = new List<TsDoan>(), NhanhPhai, OngChinh = new List<TsDoan>(), Vong;  // NhanhPhai, Vong: null = không có
        public TsHong Hong; public TsHang HangCuoi; public List<TsHang> HangRieng;
        public bool VtRieng, MotPhia; public bool? DoiXung; public string DoiXungChu; /* khi nhập dạng chữ */ public string Mang; /* "vong" | "cut" | null */
        public string Nhom = "", MoTa = ""; public double S = double.NaN, STt = double.NaN, N = double.NaN, IMin = double.NaN;
        public bool SuaR4;     // true = sửa L2–L6 + chọn số đầu Ω theo bố trí + bể theo Bảng 1 + không P_van (mục 4.11; UI mặc định true); ca vàng chạy false
        public bool CongPVan;  // chỉ khi SuaR4: true = cộng P_van ngoài 20 %; SuaR4 = false luôn cộng như TS
        public List<string> CanhBaoVao = new List<string>();  // cảnh báo lúc đọc lưới (ThamSoTs.DocVao) — LoiTs chép vào kq.CanhBao
        public TsSoLieu SaoChep()
        {
            TsSoLieu s = new TsSoLieu();
            s.K = K; s.KGpm = KGpm; s.Q1 = Q1; s.QMin = QMin; s.Z = Z; s.PH = PH; s.QNgoai = QNgoai; s.PVan = PVan;
            s.CanhBaoVao = new List<string>(CanhBaoVao);
            s.NhanhTrai = TsDoan.ChepDs(NhanhTrai) ?? new List<TsDoan>();
            s.NhanhPhai = TsDoan.ChepDs(NhanhPhai);
            s.OngChinh = TsDoan.ChepDs(OngChinh) ?? new List<TsDoan>();
            s.Vong = TsDoan.ChepDs(Vong);
            s.Hong = Hong == null ? null : Hong.SaoChep();
            s.HangCuoi = HangCuoi == null ? null : HangCuoi.Chep();
            if (HangRieng != null)
            {
                s.HangRieng = new List<TsHang>();
                foreach (TsHang h in HangRieng) s.HangRieng.Add(h == null ? null : h.Chep());
            }
            s.VtRieng = VtRieng; s.MotPhia = MotPhia; s.DoiXung = DoiXung; s.DoiXungChu = DoiXungChu; s.Mang = Mang;
            s.Nhom = Nhom; s.MoTa = MoTa; s.S = S; s.STt = STt; s.N = N; s.IMin = IMin;
            s.SuaR4 = SuaR4; s.CongPVan = CongPVan;
            return s;
        }
    }

    public class TsNhanDien { public bool DoiXung, MotPhia; public string Mang = "vong"; public List<string> LyDo = new List<string>(); }
    public class TsDongDoan { public string Ten = ""; public int Dn; public double L, Kt, Q, DeltaP, PSau, V; }
    public class TsKetQua
    {
        public double K, P1, QI, PA, Bp, Bc, Qsp, Pvung, QVT, PVT, PJ, PB, PB_m, Qbom, Q150M3h, HMin150M, HMax0M, BeM3, VMax;
        public List<double[]> Hang = new List<double[]>();   // {Q, P}
        public double[] QTrai, QPhai; public double PNutTrai, PNutPhai, QNhanhTrai, QNhanhPhai; // nhánh hàng I (cho thuyết minh)
        public List<TsDongDoan> Doan = new List<TsDongDoan>();
        public bool Dat; public List<string> CanhBao = new List<string>(); public TsNhanDien NhanDien;
    }
    public class TsMatBang
    {
        public string Nhom = ""; public double CaoPhong, KGpm = double.NaN, KhoangCach = double.NaN, LOngChinhDenBom, ZM, PH = double.NaN;
        public int DauMoiNhanh = 3; public TsHong Hong; public bool Vong;
    }
    public class TsSoBo { public TsSoLieu SoLieu; public TsKetQua KetQua; public List<string> LoiBoTri = new List<string>(), GiaDinh = new List<string>(); }
    public class TsPhuongAn { public string MoTa = ""; public double Q1, P1, Qsp, PB, Qbom, BeM3, VMax; public List<string> CanhBao; public TsSoLieu SoLieu; }
    public class TsDongChon { public int N, HangDayDu, DauHangCuoi; public double Qsp, Qbom, PB_m, VMax; public bool Dat; public TsSoLieu SoLieu; }
    public class TsChonSoDau
    {
        public double Omega, Q1; public int NMin; public string NguonOmega = ""; /* "Stt/n" | "a_n·a_d" | "Ω_max (cách cũ)" */
        public TsDongChon Chon; public List<TsDongChon> PhuongAn = new List<TsDongChon>();
        public List<string> CanhBao = new List<string>(); // Ω > Ω_max, tạm Ω_max cách cũ (mục 4.11); cũng ghi vào SoLieu.MoTa mỗi phương án
    }
}
