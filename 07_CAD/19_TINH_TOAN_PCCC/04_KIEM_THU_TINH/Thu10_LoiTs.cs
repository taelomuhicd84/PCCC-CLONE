// Thu10_LoiTs.cs — ca thử W2 (KE_HOACH_THUY_LUC.md mục 7.2): 15 ca vàng lõi TS (T1–T11, C1–C4) + T-PHU, T-R4, bảng tra (B-*), tham số (P-*).
// Số vàng = lõi web 04_BACKEND/shared/src/thuy_luc.ts chạy bằng tsx (ngoài repo) — KHÔNG lấy từ chính mã C# đang thử; bảng tra so với số
// TCVN/QCVN chép tay trong mục 7.2 + nguyên văn file tri thức. Mọi lớp phụ lồng trong Thu10_LoiTs.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public static class Thu10_LoiTs
    {
        const double TOL = 1e-6;

        public static void Chay(ThuKiem k)
        {
            Bang7336.Nap(null);
            Vang(k);
            R4(k);
            BangNap(k); BangTra(k); BangOng(k); BangH7(k); BangK(k);
            ThamSoTlThu(k); ThamSoTsThu(k); TrinhBayThu(k);
        }

        // ---------- so sánh ----------
        static readonly string[] TEN_KQ = { "K", "P1", "QI", "PA", "Bp", "Bc", "Qsp", "Pvung", "QVT", "PVT", "PJ", "PB", "PB_m", "Qbom", "Q150", "HMin150", "HMax0", "bể", "vMax" };
        static void SoKq(ThuKiem k, string ca, TsKetQua r, double[] m)
        {
            double[] t = { r.K, r.P1, r.QI, r.PA, r.Bp, r.Bc, r.Qsp, r.Pvung, r.QVT, r.PVT, r.PJ, r.PB, r.PB_m, r.Qbom, r.Q150M3h, r.HMin150M, r.HMax0M, r.BeM3, r.VMax };
            for (int i = 0; i < t.Length; i++) k.So(ca + " " + TEN_KQ[i], t[i], m[i], TOL);
        }
        static void HangKq(ThuKiem k, string ca, TsKetQua r, double[] qp)
        {
            if (!k.Dung(ca + " số hàng", r.Hang.Count * 2 == qp.Length, "thuc=" + r.Hang.Count + ", mong=" + qp.Length / 2)) return;
            for (int i = 0; i < r.Hang.Count; i++)
            {
                k.So(ca + " hàng " + (i + 1) + " Q", r.Hang[i][0], qp[2 * i], TOL);
                k.So(ca + " hàng " + (i + 1) + " P", r.Hang[i][1], qp[2 * i + 1], TOL);
            }
        }
        static void CbKq(ThuKiem k, string ca, TsKetQua r, string[] cb, bool dat)
        {
            k.Dung(ca + " dat = " + dat, r.Dat == dat);
            DsChu(k, ca + " cảnh báo", r.CanhBao, cb);
        }
        static void DsChu(ThuKiem k, string ca, List<string> thuc, string[] mong)
        {
            if (!k.Dung(ca + " số dòng", thuc.Count == mong.Length, "thuc=" + thuc.Count + " [" + string.Join(" | ", thuc.ToArray()) + "], mong=" + mong.Length)) return;
            for (int i = 0; i < mong.Length; i++) k.Chu(ca + " [" + i + "]", thuc[i], mong[i]);
        }
        static void NdKq(ThuKiem k, string ca, TsNhanDien nd, bool dx, bool mp, string mang, string[] lyDo)
        {
            k.Dung(ca + " nhận diện đối xứng = " + dx, nd.DoiXung == dx);
            k.Dung(ca + " nhận diện một phía = " + mp, nd.MotPhia == mp);
            k.Chu(ca + " nhận diện mạng", nd.Mang, mang);
            DsChu(k, ca + " lý do", nd.LyDo, lyDo);
        }
        static void DayKq(ThuKiem k, string ca, double[] thuc, double[] mong)
        {
            if (!k.Dung(ca + " số phần tử", thuc != null && thuc.Length == mong.Length)) return;
            for (int i = 0; i < mong.Length; i++) k.So(ca + " [" + i + "]", thuc[i], mong[i], TOL);
        }
        static void DoanKq(ThuKiem k, string ca, List<TsDoan> ds, double[] dnLCa)
        {
            if (!k.Dung(ca + " số đoạn", ds != null && ds.Count * 3 == dnLCa.Length)) return;
            for (int i = 0; i < ds.Count; i++)
            {
                k.Dung(ca + " [" + i + "] DN" + dnLCa[3 * i], ds[i].Dn == (int)dnLCa[3 * i]);
                k.So(ca + " [" + i + "] L", ds[i].L, dnLCa[3 * i + 1], TOL);
                k.Dung(ca + " [" + i + "] cả Q", ds[i].Ca == (dnLCa[3 * i + 2] != 0));
            }
        }
        static void DayChon(ThuKiem k, TsChonSoDau c, double[][] m)
        {
            int nChon = c.Chon == null ? int.MaxValue : c.Chon.N;
            bool truocDeuKhongDat = true;
            for (int i = 0; i < m.Length && i < c.PhuongAn.Count; i++)
            {
                TsDongChon p = c.PhuongAn[i]; string ca = "C3 n = " + (int)m[i][0];
                k.Dung(ca + " (n; đủ; lẻ)", p.N == (int)m[i][0] && p.HangDayDu == (int)m[i][1] && p.DauHangCuoi == (int)m[i][2]);
                k.So(ca + " Qsp", p.Qsp, m[i][3], TOL);
                k.Dung(ca + " đạt", p.Dat == (m[i][4] != 0));
                k.So(ca + " PB_m", p.PB_m, m[i][5], TOL);
                k.So(ca + " Qbom", p.Qbom, m[i][6], TOL);
                k.So(ca + " vMax", p.VMax, m[i][7], TOL);
                if (p.N < nChon && p.Dat) truocDeuKhongDat = false;
            }
            k.Dung("C3 mọi n < chọn đều không đạt", truocDeuKhongDat);
        }

        // ---------- dựng biến thể ca mẫu ----------
        static TsSoBo SoBo2()
        {
            TsMatBang mb = new TsMatBang(); mb.Nhom = "2"; mb.CaoPhong = 4; mb.LOngChinhDenBom = 60; mb.ZM = 8;
            return LoiTs.SoBoThuyLuc(mb);
        }
        static TsSoLieu BoDoiXung(TsSoLieu s, bool phaiBangTrai)
        {
            s.DoiXung = null; s.DoiXungChu = null;
            if (phaiBangTrai) { s.NhanhPhai = new List<TsDoan>(); foreach (TsDoan d in s.NhanhTrai) s.NhanhPhai.Add(d.SaoChep()); }
            return s;
        }
        static TsSoLieu Mang(TsSoLieu s, string m) { s.Mang = m; return s; }
        static TsSoLieu KhongPhai(TsSoLieu s, bool motPhia) { s.NhanhPhai = null; s.DoiXung = null; s.DoiXungChu = null; s.MotPhia = motPhia; return s; }
        static TsSoLieu H6(TsSoLieu s, double q) { s.Hong.QTiaH6 = q; return s; }
        static TsSoLieu QMin(TsSoLieu s, double q) { s.QMin = q; return s; }
        static TsSoLieu VtRieng(TsSoLieu s) { s.VtRieng = true; return s; }
        static TsSoLieu KhongOngChinh(TsSoLieu s) { s.OngChinh = new List<TsDoan>(); return s; }
        static List<TsDoan> Bo(List<TsDoan> ds, int bo)
        {
            List<TsDoan> kq = new List<TsDoan>();
            for (int i = bo; i < ds.Count; i++) kq.Add(ds[i].SaoChep());
            return kq;
        }
        static TsSoLieu HangCuoi(TsSoLieu s, int boTrai, int boPhai)
        {
            s.HangCuoi = new TsHang(); s.HangCuoi.Trai = Bo(s.NhanhTrai, boTrai); s.HangCuoi.Phai = Bo(s.NhanhPhai, boPhai);
            return s;
        }
        static TsSoLieu HangRieng(TsSoLieu s, int boTrai, int boPhai)
        {
            TsHang h = new TsHang(); h.ChiSo = 0; h.Trai = Bo(s.NhanhTrai, boTrai); h.Phai = boPhai < 0 ? null : Bo(s.NhanhPhai, boPhai);
            s.HangRieng = new List<TsHang> { h };
            return s;
        }

        // ===== SINH TỰ ĐỘNG từ lõi TS 04_BACKEND/shared/src/thuy_luc.ts (chạy tsx ngoài repo 08/12, 15 chữ số) — KHÔNG sửa tay =====
        // Sửa 18/12 (người dùng chốt 9.3 #4, #5): A1 ca MAU = 0,01108 ⇒ PVT = 0,24571041656 (tsx lõi TS); PB_m, HMin150, HMax0 (cả cột PB_m của C3) = số TS × 100/101,972
        // vì plugin đổi 1 MPa = 100 m (web 101,972 ⇒ số mét plugin thấp hơn web ≈ 1,9 %); các số khác giữ nguyên số TS.
        static void Vang(ThuKiem k)
        {
            k.So("T1 KTuGpm(8)", LoiTs.KTuGpm(8), 6.07844252333367, TOL);
            k.So("T1 KTuGpm(16,8)", LoiTs.KTuGpm(16.8), 12.7647292990007, TOL);
            k.So("T1 KTuGpm(5,6)", LoiTs.KTuGpm(5.6), 4.25490976633357, TOL);
            { TsKetQua r = LoiTs.TinhThuyLuc(CaMau.Mau());
              SoKq(k, "T2 MAU", r, new double[] { 6.07844252333367, 0.224491729936315, 18.1016255930413, 0.292468857759314, 1120.35466483855, 1120.35466483855, 155.522395818068, 0.444462077250268, 5.2, 0.24571041656, 1.12799539354125, 1.45869612626224, 145.869612626224, 160.722395818068, 867.900937417569, 94.8152482070458, 204.217457676714, 578.600624945046, 15.0947881747148 });
              HangKq(k, "T2 MAU", r, new double[] { 18.1016255930413, 0.292468857759314, 36.224488684795, 0.293155530967308, 54.4428745210185, 0.296254028205738, 72.8219524404302, 0.301503189810421, 91.4850780092624, 0.310894636251808, 111.543926104441, 0.359133941717864, 133.207486864833, 0.418894015929166, 155.522395818068, 0.444462077250268 });
              CbKq(k, "T2 MAU", r, new string[] { "Chưa cộng tổn thất cụm van báo động HCB2 (catalogue van, tập huấn C07): ghi P_van", "Vận tốc 15.09 m/s > 10 m/s (B.1.9)", "PB 1.459 MPa > 1 MPa: kiểm áp tại bộ điều khiển (B.3.14)" }, false);
              NdKq(k, "T2 MAU", r.NhanDien, false, false, "vong", new string[] { "đối xứng: theo ô \"Không đối xứng với nhánh phải\"", "mạng: không ghi, mặc định mạch vòng như Excel mẫu" }); }
            { TsKetQua r = LoiTs.TinhThuyLuc(CaMau.Mau());
              DayKq(k, "T2 q nhánh trái", r.QTrai, new double[] { 2.88, 2.97516295698326, 3.12561507011275 }); DayKq(k, "T2 q nhánh phải", r.QPhai, new double[] { 2.88, 2.95637543226233, 3.07729603727154 });
              k.So("T2 P nút trái", r.PNutTrai, 0.292468857759314, TOL); k.So("T2 Q nhánh trái", r.QNhanhTrai, 8.980778027096, TOL);
              k.So("T2 P nút phải", r.PNutPhai, 0.279333151012297, TOL); k.So("T2 Q nhánh phải", r.QNhanhPhai, 8.91367146953387, TOL); }
            { TsKetQua r = LoiTs.TinhThuyLuc(CaMau.KhoLanh());
              SoKq(k, "T3 KHO LẠNH", r, new double[] { 12.752, 0.2097341190065, 32.6229478537821, 0.334777328855526, 3178.99879991535, 3178.99879991535, 65.3636229877083, 0.337197927930592, 0.0, 0.0, 0.440525950979515, 0.593684317374117, 59.3684317374117, 65.3636229877083, 352.963564133625, 38.5894806293177, 83.1158044323764, 235.30904275575, 8.28427475562235 });
              HangKq(k, "T3 KHO LẠNH", r, new double[] { 32.6229478537821, 0.334777328855526, 65.3636229877083, 0.337197927930592 });
              CbKq(k, "T3 KHO LẠNH", r, new string[] { "Chưa cộng tổn thất cụm van báo động HCB2 (catalogue van, tập huấn C07): ghi P_van" }, true);
              NdKq(k, "T3 KHO LẠNH", r.NhanDien, false, false, "vong", new string[] { "đối xứng: theo số liệu ghi", "mạng: không ghi, mặc định mạch vòng như Excel mẫu" }); }
            { ThongSoBang t = LoiTs.ThongSoNhom("3", 8.0); k.So("T4 ThongSoNhom(3; 8) i", t.I, 0.24, TOL); k.So("T4 ThongSoNhom(3; 8) Q", t.Q, 60.0, TOL); k.So("T4 ThongSoNhom(3; 8) S", t.S, 120.0, TOL);
              k.So("T4 ThongSoNhom(3; 8) t", t.TPhut, 60.0, TOL); k.So("T4 ThongSoNhom(3; 8) L", t.LMax, 4.0, TOL); k.Chu("T4 ThongSoNhom(3; 8) nguồn", t.CanCu, "TCVN 7336 Bảng 1"); }
            { ThongSoBang t = LoiTs.ThongSoNhom("3", 10.0); k.So("T4 ThongSoNhom(3; 10) i", t.I, 0.26, TOL); k.So("T4 ThongSoNhom(3; 10) Q", t.Q, 70.0, TOL); k.So("T4 ThongSoNhom(3; 10) S", t.S, 132.0, TOL);
              k.So("T4 ThongSoNhom(3; 10) t", t.TPhut, 60.0, TOL); k.So("T4 ThongSoNhom(3; 10) L", t.LMax, 4.0, TOL); k.Chu("T4 ThongSoNhom(3; 10) nguồn", t.CanCu, "TCVN 7336 Bảng 3"); }
            { ThongSoBang t = LoiTs.ThongSoNhom("2", 14.9); k.So("T4 ThongSoNhom(2; 14.9) i", t.I, 0.16, TOL); k.So("T4 ThongSoNhom(2; 14.9) Q", t.Q, 50.0, TOL); k.So("T4 ThongSoNhom(2; 14.9) S", t.S, 156.0, TOL);
              k.So("T4 ThongSoNhom(2; 14.9) t", t.TPhut, 60.0, TOL); k.So("T4 ThongSoNhom(2; 14.9) L", t.LMax, 4.0, TOL); k.Chu("T4 ThongSoNhom(2; 14.9) nguồn", t.CanCu, "TCVN 7336 Bảng 3"); }
            { ThongSoBang t = LoiTs.ThongSoNhom("4.1", 20.0); k.So("T4 ThongSoNhom(4.1; 20) i", t.I, 0.45, TOL); k.So("T4 ThongSoNhom(4.1; 20) Q", t.Q, 240.0, TOL); k.So("T4 ThongSoNhom(4.1; 20) S", t.S, 270.0, TOL);
              k.So("T4 ThongSoNhom(4.1; 20) t", t.TPhut, 60.0, TOL); k.So("T4 ThongSoNhom(4.1; 20) L", t.LMax, 4.0, TOL); k.Chu("T4 ThongSoNhom(4.1; 20) nguồn", t.CanCu, "TCVN 7336 Bảng 3"); }
            { ThongSoBang t = LoiTs.ThongSoNhom("1", 9.99); k.So("T4 ThongSoNhom(1; 9.99) i", t.I, 0.08, TOL); k.So("T4 ThongSoNhom(1; 9.99) Q", t.Q, 10.0, TOL); k.So("T4 ThongSoNhom(1; 9.99) S", t.S, 60.0, TOL);
              k.So("T4 ThongSoNhom(1; 9.99) t", t.TPhut, 30.0, TOL); k.So("T4 ThongSoNhom(1; 9.99) L", t.LMax, 4.0, TOL); k.Chu("T4 ThongSoNhom(1; 9.99) nguồn", t.CanCu, "TCVN 7336 Bảng 1"); }
            { TsSoLieu s = CaMau.Mau(); s.OngChinh.RemoveRange(2, s.OngChinh.Count - 2); TsKetQua r = LoiTs.TinhThuyLuc(s);
              k.So("T5 Qsp gốc", r.Qsp, 54.4428745210185, TOL); k.Dung("T5 dat gốc = false", r.Dat == false);
              double q = LoiTs.Q1DatQmin(s); k.So("T5 q1DatQmin", q, 3.18, TOL); s.Q1 = q; k.So("T5 Qsp(q1 mới)", LoiTs.TinhThuyLuc(s).Qsp, 60.1140072836246, TOL); }
            { TsMatBang mb = new TsMatBang(); mb.Nhom = "2"; mb.CaoPhong = 4; mb.LOngChinhDenBom = 60; mb.ZM = 8;
              TsSoBo sb = LoiTs.SoBoThuyLuc(mb); TsSoLieu s = sb.SoLieu;
              DoanKq(k, "T6 sơ bộ nhánh trái", s.NhanhTrai, new double[] { 25.0, 3.4, 0.0, 25.0, 3.4, 0.0, 32.0, 1.7, 0.0 }); DoanKq(k, "T6 sơ bộ ống chính", s.OngChinh, new double[] { 65.0, 3.4, 0.0, 80.0, 3.4, 0.0, 100.0, 3.4, 0.0 }); DoanKq(k, "T6 sơ bộ vòng", s.Vong, new double[] { 100.0, 60.0, 1.0 });
              k.So("T6 n", s.N, 24.0, TOL); k.So("T6 q1", s.Q1, 1.387, TOL); k.So("T6 S", s.S, 120.0, TOL); k.Chu("T6 mô tả", s.MoTa, "Sơ bộ: nhóm nguy cơ phát sinh cháy 2 (TCVN 7336 Phụ lục A), phòng cao 4 m; số liệu ước lượng, chờ bản vẽ");
              DsChu(k, "T6 giả định", sb.GiaDinh, new string[] { "TCVN 7336 Bảng 1: i = 0.12 l/s.m2, Qmin = 30 l/s, S = 120 m2, thời gian 60 phút", "Lưới đầu phun 3.4 x 3.4 m (Ω = 11.56 m2, tối đa 4 m), n = max(S/Ω, Qmin/q tb) = 19, bố trí 4 hàng x 6 đầu (đối xứng 3 đầu mỗi nhánh)", "DN không nhỏ hơn Bảng B.3 TCVN 7336 và giữ vận tốc ước lượng <= 6 m/s (nhánh), <= 4 m/s (ống chính); ống thép dẫn khí và nước (Bảng B.2)", "Ống chính từ vùng tính toán về bơm ước 60 m, Z = 8 m", "Sơ bộ: vị trí, chiều dài thật lấy theo bản vẽ khi có" }); DsChu(k, "T6 lỗi bố trí", sb.LoiBoTri, new string[] {  }); }
            { TsKetQua r = SoBo2().KetQua;
              SoKq(k, "T6 sơ bộ kq", r, new double[] { 6.07844252333367, 0.0520676879349747, 10.7538224477876, 0.183334952807969, 630.783685638335, 630.783685638335, 44.5939238353685, 0.210800487939402, 0.0, 0.0, 0.440035997222935, 0.597629659080528, 59.7629659080528, 44.5939238353685, 240.80718871099, 38.8459278402343, 83.6681522712739, 160.538125807327, 5.08289169775702 });
              HangKq(k, "T6 sơ bộ kq", r, new double[] { 10.7538224477876, 0.183334952807969, 21.7284282047457, 0.190940213361374, 33.0626832812574, 0.203659893342721, 44.5939238353685, 0.210800487939402 });
              CbKq(k, "T6 sơ bộ kq", r, new string[] { "Chưa cộng tổn thất cụm van báo động HCB2 (catalogue van, tập huấn C07): ghi P_van" }, true);
              NdKq(k, "T6 sơ bộ kq", r.NhanDien, true, false, "vong", new string[] { "đối xứng: theo ô \"Đối xứng với nhánh phải\"", "mạng: không ghi, mặc định mạch vòng như Excel mẫu" }); }
            { List<TsPhuongAn> pa = LoiTs.ToiUuThuyLuc(SoBo2().SoLieu); k.Dung("T6 tối ưu 4 phương án", pa.Count == 4);
              if (pa.Count > 0) { k.Chu("T6 PA1 mô tả", pa[0].MoTa, "Nâng cả nhánh, ống chính, vòng 1 cấp DN"); k.So("T6 PA1 q1", pa[0].Q1, 1.387, TOL); k.So("T6 PA1 P1", pa[0].P1, 0.0520676879349747, TOL); k.So("T6 PA1 Qsp", pa[0].Qsp, 36.5491142725002, TOL); k.So("T6 PA1 PB", pa[0].PB, 0.234313188020186, TOL); k.So("T6 PA1 Qbom", pa[0].Qbom, 36.5491142725002, TOL); k.So("T6 PA1 bể", pa[0].BeM3, 131.576811381001, TOL); k.So("T6 PA1 vMax", pa[0].VMax, 3.22088318399582, TOL); }
              if (pa.Count > 1) { k.Chu("T6 PA2 mô tả", pa[1].MoTa, "Nâng ống chính và vòng 1 cấp DN"); k.So("T6 PA2 q1", pa[1].Q1, 1.387, TOL); k.So("T6 PA2 P1", pa[1].P1, 0.0520676879349747, TOL); k.So("T6 PA2 Qsp", pa[1].Qsp, 43.6851739437399, TOL); k.So("T6 PA2 PB", pa[1].PB, 0.383985681573163, TOL); k.So("T6 PA2 Qbom", pa[1].Qbom, 43.6851739437399, TOL); k.So("T6 PA2 bể", pa[1].BeM3, 157.266626197464, TOL); k.So("T6 PA2 vMax", pa[1].VMax, 5.08289169775702, TOL); }
              if (pa.Count > 2) { k.Chu("T6 PA3 mô tả", pa[2].MoTa, "Nâng ống nhánh 1 cấp DN"); k.So("T6 PA3 q1", pa[2].Q1, 1.387, TOL); k.So("T6 PA3 P1", pa[2].P1, 0.0520676879349747, TOL); k.So("T6 PA3 Qsp", pa[2].Qsp, 37.6958031425227, TOL); k.So("T6 PA3 PB", pa[2].PB, 0.387869603965129, TOL); k.So("T6 PA3 Qbom", pa[2].Qbom, 37.6958031425227, TOL); k.So("T6 PA3 bể", pa[2].BeM3, 135.704891313082, TOL); k.So("T6 PA3 vMax", pa[2].VMax, 4.27160797718156, TOL); }
              if (pa.Count > 3) { k.Chu("T6 PA4 mô tả", pa[3].MoTa, "Giữ nguyên ống"); k.So("T6 PA4 q1", pa[3].Q1, 1.387, TOL); k.So("T6 PA4 P1", pa[3].P1, 0.0520676879349747, TOL); k.So("T6 PA4 Qsp", pa[3].Qsp, 44.5939238353685, TOL); k.So("T6 PA4 PB", pa[3].PB, 0.597629659080528, TOL); k.So("T6 PA4 Qbom", pa[3].Qbom, 44.5939238353685, TOL); k.So("T6 PA4 bể", pa[3].BeM3, 160.538125807327, TOL); k.So("T6 PA4 vMax", pa[3].VMax, 5.08289169775702, TOL); }
            }
            NdKq(k, "T7 MAU bỏ đối xứng", LoiTs.NhanDienMang(BoDoiXung(CaMau.Mau(), false)), false, false, "vong", new string[] { "không đối xứng: hai nhánh khác số đầu, DN hoặc chiều dài", "mạng: không ghi, mặc định mạch vòng như Excel mẫu" });
            NdKq(k, "T7 MAU bỏ đối xứng + phải = trái", LoiTs.NhanDienMang(BoDoiXung(CaMau.Mau(), true)), true, false, "vong", new string[] { "đối xứng: hai nhánh cùng số đầu, cùng DN và chiều dài", "mạng: không ghi, mặc định mạch vòng như Excel mẫu" });
            k.So("T7 PJ vòng", LoiTs.TinhThuyLuc(CaMau.Mau()).PJ, 1.12799539354125, TOL);
            { TsKetQua r = LoiTs.TinhThuyLuc(Mang(CaMau.Mau(), "cut"));
              SoKq(k, "T7 MAU cụt", r, new double[] { 6.07844252333367, 0.224491729936315, 18.1016255930413, 0.292468857759314, 1120.35466483855, 1120.35466483855, 155.522395818068, 0.444462077250268, 5.2, 0.24571041656, 2.99560817463972, 3.6998314635804, 369.98314635804, 160.722395818068, 867.900937417569, 240.489045132726, 517.976404901255, 578.600624945046, 15.0947881747148 });
              HangKq(k, "T7 MAU cụt", r, new double[] { 18.1016255930413, 0.292468857759314, 36.224488684795, 0.293155530967308, 54.4428745210185, 0.296254028205738, 72.8219524404302, 0.301503189810421, 91.4850780092624, 0.310894636251808, 111.543926104441, 0.359133941717864, 133.207486864833, 0.418894015929166, 155.522395818068, 0.444462077250268 });
              CbKq(k, "T7 MAU cụt", r, new string[] { "Chưa cộng tổn thất cụm van báo động HCB2 (catalogue van, tập huấn C07): ghi P_van", "Vận tốc 15.09 m/s > 10 m/s (B.1.9)", "PB 3.700 MPa > 1 MPa: kiểm áp tại bộ điều khiển (B.3.14)" }, false);
              NdKq(k, "T7 MAU cụt", r.NhanDien, false, false, "cut", new string[] { "đối xứng: theo ô \"Không đối xứng với nhánh phải\"", "mạng: theo số liệu (mạch cụt)" }); }
            k.Dung("T7 PJ cụt > PJ vòng", LoiTs.TinhThuyLuc(Mang(CaMau.Mau(), "cut")).PJ > LoiTs.TinhThuyLuc(CaMau.Mau()).PJ);
            DsChu(k, "T8 kiemBoTri(2; 3; 3)", LoiTs.KiemBoTri("2", 3, 3, double.NaN), new string[] {  });
            DsChu(k, "T8 kiemBoTri(4.1; 3,4; 3,4)", LoiTs.KiemBoTri("4.1", 3.4, 3.4, double.NaN), new string[] { "Ω = 11.56 m2 > 9 m2 cho nhóm 4.1" });
            DsChu(k, "T8 kiemBoTri(2; 1,2; 3)", LoiTs.KiemBoTri("2", 1.2, 3, double.NaN), new string[] { "Khoảng cách đầu phun 1.2 m < 1,5 m (5.2.22)" });
            { TsMatBang mb = new TsMatBang(); mb.Nhom = "4.1"; mb.CaoPhong = 6; mb.LOngChinhDenBom = 50; mb.ZM = 6;
              DsChu(k, "T8 sơ bộ 4.1 lỗi bố trí", LoiTs.SoBoThuyLuc(mb).LoiBoTri, new string[] {  }); }
            { TsKetQua r = LoiTs.TinhThuyLuc(KhongPhai(CaMau.Mau(), false));
              SoKq(k, "T9 hai phía", r, new double[] { 6.07844252333367, 0.224491729936315, 17.961556054192, 0.292468857759314, 1103.08324229645, 1103.08324229645, 154.162453402493, 0.442018325506747, 5.2, 0.24571041656, 1.11403323189916, 1.44194153229173, 144.194153229173, 159.362453402493, 860.557248373461, 93.7261995989624, 201.871814520842, 573.704832248974, 14.9671565280845 });
              HangKq(k, "T9 hai phía", r, new double[] { 17.961556054192, 0.292468857759314, 35.9438605951799, 0.293144945191664, 54.0194913098015, 0.296195620786672, 72.2521263474334, 0.301363458050018, 90.7623137213824, 0.310608504853546, 110.636959398985, 0.358088606248697, 132.081171563468, 0.41688080982724, 154.162453402493, 0.442018325506747 });
              CbKq(k, "T9 hai phía", r, new string[] { "Chưa cộng tổn thất cụm van báo động HCB2 (catalogue van, tập huấn C07): ghi P_van", "Vận tốc 14.97 m/s > 10 m/s (B.1.9)", "PB 1.442 MPa > 1 MPa: kiểm áp tại bộ điều khiển (B.3.14)" }, false);
              NdKq(k, "T9 hai phía", r.NhanDien, true, false, "vong", new string[] { "đối xứng: chỉ có nhánh trái, coi nhánh phải giống hệt", "mạng: không ghi, mặc định mạch vòng như Excel mẫu" }); }
            { TsKetQua r = LoiTs.TinhThuyLuc(KhongPhai(CaMau.Mau(), true));
              SoKq(k, "T9 một phía", r, new double[] { 6.07844252333367, 0.224491729936315, 8.980778027096, 0.292468857759314, 275.770810574111, 275.770810574111, 73.2047269991314, 0.328642305510319, 5.2, 0.24571041656, 0.491306282487065, 0.694669192997215, 69.4669192997215, 78.4047269991314, 423.385525795309, 45.153497544819, 97.2536870196101, 282.257017196873, 7.21662002227883 });
              HangKq(k, "T9 một phía", r, new double[] { 8.980778027096, 0.292468857759314, 17.9641507382096, 0.292637879617401, 26.9592118853846, 0.293399888381852, 35.9739818645765, 0.294687017848466, 45.0237388332033, 0.29697886089072, 54.2497969635784, 0.30866264797153, 63.6847503720842, 0.322798289040644, 73.2047269991314, 0.328642305510319 });
              CbKq(k, "T9 một phía", r, new string[] { "Chưa cộng tổn thất cụm van báo động HCB2 (catalogue van, tập huấn C07): ghi P_van" }, true);
              NdKq(k, "T9 một phía", r.NhanDien, false, true, "vong", new string[] { "nhánh một phía: đầu phun chỉ ở một bên ống phân phối, Q hàng = Q nhánh", "mạng: không ghi, mặc định mạch vòng như Excel mẫu" }); }
            k.So("T9 QI(một) = QI(hai)/2", LoiTs.TinhThuyLuc(KhongPhai(CaMau.Mau(), true)).QI, LoiTs.TinhThuyLuc(KhongPhai(CaMau.Mau(), false)).QI / 2, 5e-7);
            { TsKetQua r = LoiTs.TinhThuyLuc(H6(QMin(CaMau.Mau(), 200), double.NaN));
              SoKq(k, "T10 Qmin 200", r, new double[] { 6.07844252333367, 0.224491729936315, 18.1016255930413, 0.292468857759314, 1120.35466483855, 1120.35466483855, 155.522395818068, 0.444462077250268, 5.2, 0.24571041656, 1.12799539354125, 1.45869612626224, 145.869612626224, 205.0, 1107.0, 94.8152482070458, 204.217457676714, 738.0, 15.0947881747148 });
              HangKq(k, "T10 Qmin 200", r, new double[] { 18.1016255930413, 0.292468857759314, 36.224488684795, 0.293155530967308, 54.4428745210185, 0.296254028205738, 72.8219524404302, 0.301503189810421, 91.4850780092624, 0.310894636251808, 111.543926104441, 0.359133941717864, 133.207486864833, 0.418894015929166, 155.522395818068, 0.444462077250268 });
              CbKq(k, "T10 Qmin 200", r, new string[] { "KHÔNG ĐẠT: Q sprinkler 155.52 < Qmin 200 (B.3.1)", "Chưa cộng tổn thất cụm van báo động HCB2 (catalogue van, tập huấn C07): ghi P_van", "Vận tốc 15.09 m/s > 10 m/s (B.1.9)", "PB 1.459 MPa > 1 MPa: kiểm áp tại bộ điều khiển (B.3.14)" }, false);
              NdKq(k, "T10 Qmin 200", r.NhanDien, false, false, "vong", new string[] { "đối xứng: theo ô \"Không đối xứng với nhánh phải\"", "mạng: không ghi, mặc định mạch vòng như Excel mẫu" }); }
            { TsKetQua r = LoiTs.TinhThuyLuc(H6(QMin(CaMau.Mau(), 200), 5));
              SoKq(k, "T10 Qmin 200 + q_tia_h6 5", r, new double[] { 6.07844252333367, 0.224491729936315, 18.1016255930413, 0.292468857759314, 1120.35466483855, 1120.35466483855, 155.522395818068, 0.444462077250268, 5.2, 0.24571041656, 1.12799539354125, 1.45869612626224, 145.869612626224, 210.0, 1134.0, 94.8152482070458, 204.217457676714, 756.0, 15.0947881747148 });
              HangKq(k, "T10 Qmin 200 + q_tia_h6 5", r, new double[] { 18.1016255930413, 0.292468857759314, 36.224488684795, 0.293155530967308, 54.4428745210185, 0.296254028205738, 72.8219524404302, 0.301503189810421, 91.4850780092624, 0.310894636251808, 111.543926104441, 0.359133941717864, 133.207486864833, 0.418894015929166, 155.522395818068, 0.444462077250268 });
              CbKq(k, "T10 Qmin 200 + q_tia_h6 5", r, new string[] { "KHÔNG ĐẠT: Q sprinkler 155.52 < Qmin 200 (B.3.1)", "Lăng phun 2.6 l/s (Bảng H.7) < tối thiểu 5 l/s/tia (Bảng H.5/H.6): chọn đường kính lăng hoặc chiều cao tia đặc lớn hơn", "Chưa cộng tổn thất cụm van báo động HCB2 (catalogue van, tập huấn C07): ghi P_van", "Vận tốc 15.09 m/s > 10 m/s (B.1.9)", "PB 1.459 MPa > 1 MPa: kiểm áp tại bộ điều khiển (B.3.14)" }, false);
              NdKq(k, "T10 Qmin 200 + q_tia_h6 5", r.NhanDien, false, false, "vong", new string[] { "đối xứng: theo ô \"Không đối xứng với nhánh phải\"", "mạng: không ghi, mặc định mạch vòng như Excel mẫu" }); }
            { TsKetQua r = LoiTs.TinhThuyLuc(H6(CaMau.Mau(), 5));
              SoKq(k, "T10 MAU + q_tia_h6 5", r, new double[] { 6.07844252333367, 0.224491729936315, 18.1016255930413, 0.292468857759314, 1120.35466483855, 1120.35466483855, 155.522395818068, 0.444462077250268, 5.2, 0.24571041656, 1.12799539354125, 1.45869612626224, 145.869612626224, 160.722395818068, 867.900937417569, 94.8152482070458, 204.217457676714, 578.600624945046, 15.0947881747148 });
              HangKq(k, "T10 MAU + q_tia_h6 5", r, new double[] { 18.1016255930413, 0.292468857759314, 36.224488684795, 0.293155530967308, 54.4428745210185, 0.296254028205738, 72.8219524404302, 0.301503189810421, 91.4850780092624, 0.310894636251808, 111.543926104441, 0.359133941717864, 133.207486864833, 0.418894015929166, 155.522395818068, 0.444462077250268 });
              CbKq(k, "T10 MAU + q_tia_h6 5", r, new string[] { "Lăng phun 2.6 l/s (Bảng H.7) < tối thiểu 5 l/s/tia (Bảng H.5/H.6): chọn đường kính lăng hoặc chiều cao tia đặc lớn hơn", "Chưa cộng tổn thất cụm van báo động HCB2 (catalogue van, tập huấn C07): ghi P_van", "Vận tốc 15.09 m/s > 10 m/s (B.1.9)", "PB 1.459 MPa > 1 MPa: kiểm áp tại bộ điều khiển (B.3.14)" }, false);
              NdKq(k, "T10 MAU + q_tia_h6 5", r.NhanDien, false, false, "vong", new string[] { "đối xứng: theo ô \"Không đối xứng với nhánh phải\"", "mạng: không ghi, mặc định mạch vòng như Excel mẫu" }); }
            { TsKetQua r = LoiTs.TinhThuyLuc(VtRieng(CaMau.Mau()));
              SoKq(k, "T11 họng mạch riêng", r, new double[] { 6.07844252333367, 0.224491729936315, 18.1016255930413, 0.292468857759314, 1120.35466483855, 1120.35466483855, 155.522395818068, 0.444462077250268, 5.2, 0.24571041656, 1.08448093162717, 1.40647877196534, 140.647877196533, 160.722395818068, 867.900937417569, 91.4211201777468, 196.907028075147, 578.600624945046, 15.0947881747148 });
              HangKq(k, "T11 họng mạch riêng", r, new double[] { 18.1016255930413, 0.292468857759314, 36.224488684795, 0.293155530967308, 54.4428745210185, 0.296254028205738, 72.8219524404302, 0.301503189810421, 91.4850780092624, 0.310894636251808, 111.543926104441, 0.359133941717864, 133.207486864833, 0.418894015929166, 155.522395818068, 0.444462077250268 });
              CbKq(k, "T11 họng mạch riêng", r, new string[] { "Mạch họng vách tường riêng: kiểm riêng cột áp bơm cho mạch họng (PVT + tổn thất mạch họng + Z)", "Chưa cộng tổn thất cụm van báo động HCB2 (catalogue van, tập huấn C07): ghi P_van", "Vận tốc 15.09 m/s > 10 m/s (B.1.9)", "PB 1.406 MPa > 1 MPa: kiểm áp tại bộ điều khiển (B.3.14)" }, false);
              NdKq(k, "T11 họng mạch riêng", r.NhanDien, false, false, "vong", new string[] { "đối xứng: theo ô \"Không đối xứng với nhánh phải\"", "mạng: không ghi, mặc định mạch vòng như Excel mẫu" }); }
            k.So("C1 GOC", LoiTs.TinhThuyLuc(CaMau.Goc()).Qsp, 23.8020799734681, TOL);
            k.So("C1 GOC + hàng cuối đủ đầu", LoiTs.TinhThuyLuc(HangCuoi(CaMau.Goc(), 0, 0)).Qsp, 23.8020799734681, TOL);
            k.So("C2 một hàng (ống chính rỗng)", LoiTs.TinhThuyLuc(KhongOngChinh(CaMau.Goc())).Qsp, 11.8974806889218, TOL);
            k.So("C2 hàng cuối ít đầu", LoiTs.TinhThuyLuc(HangCuoi(CaMau.Goc(), 2, 1)).Qsp, 19.5818987968079, TOL);
            k.So("C2 hai hàng", LoiTs.TinhThuyLuc(CaMau.Goc()).Qsp, 23.8020799734681, TOL);
            k.Dung("C2 Q(1 hàng) < Q(hàng cuối ít) < Q(2 hàng)", 11.8974806889218 < 19.5818987968079 && 19.5818987968079 < 23.8020799734681);
            { TsChonSoDau c = LoiTs.ChonSoDau(CaMau.Goc(), 8); k.So("C3 ω", c.Omega, 9.0, TOL); k.Dung("C3 n_min = 10", c.NMin == 10); k.So("C3 q1", c.Q1, 1.44, TOL);
              k.Dung("C3 chọn n = 15", c.Chon != null && c.Chon.N == 15); k.Dung("C3 số phương án = 39", c.PhuongAn.Count == 39);
              double[][] m = new double[][] {
                new double[] { 10.0, 1.0, 4.0, 21.6356624125606, 0.0, 35.6955464632824, 30.0, 6.74979420315101 },
                new double[] { 11.0, 1.0, 5.0, 23.1052301136126, 0.0, 36.2092796175329, 30.0, 6.74979420315101 },
                new double[] { 12.0, 2.0, 0.0, 23.8020799734681, 0.0, 36.464680914561, 30.0, 6.74979420315101 },
                new double[] { 13.0, 2.0, 1.0, 26.5148752707284, 0.0, 37.6516128766298, 30.0, 6.74979420315101 },
                new double[] { 14.0, 2.0, 2.0, 29.2318934161091, 0.0, 38.835078344551, 30.0, 6.74979420315101 },
                new double[] { 15.0, 2.0, 3.0, 31.2905649952876, 1.0, 39.8086030609524, 31.2905649952876, 6.74979420315101 },
                new double[] { 16.0, 2.0, 4.0, 33.5635334307022, 1.0, 40.9603953947073, 33.5635334307022, 6.74979420315101 },
                new double[] { 17.0, 2.0, 5.0, 35.0366130181628, 1.0, 41.7499726088748, 35.0366130181628, 6.74979420315101 },
                new double[] { 18.0, 3.0, 0.0, 35.7351281688041, 1.0, 42.1362320105445, 35.7351281688041, 6.74979420315101 },
                new double[] { 19.0, 3.0, 1.0, 38.4624450272665, 1.0, 43.9887471266628, 38.4624450272665, 6.74979420315101 },
                new double[] { 20.0, 3.0, 2.0, 41.1940073387056, 1.0, 45.6888508750679, 41.1940073387056, 6.74979420315101 },
                new double[] { 21.0, 3.0, 3.0, 43.2636989625451, 1.0, 47.0546545509994, 43.2636989625451, 6.74979420315101 },
                new double[] { 22.0, 3.0, 4.0, 45.5488345711625, 1.0, 48.6403858180947, 45.5488345711625, 6.74979420315101 },
                new double[] { 23.0, 3.0, 5.0, 47.0297995362653, 1.0, 49.7116557269548, 47.0297995362653, 6.74979420315101 },
                new double[] { 24.0, 4.0, 0.0, 47.7320538302622, 1.0, 50.231617363548, 47.7320538302622, 6.74979420315101 },
                new double[] { 25.0, 4.0, 1.0, 50.4850889890197, 1.0, 52.8285223935791, 50.4850889890197, 6.74979420315101 },
                new double[] { 26.0, 4.0, 2.0, 53.2424096349121, 1.0, 55.0632496717843, 53.2424096349121, 6.74979420315101 },
                new double[] { 27.0, 4.0, 3.0, 55.3316182248625, 1.0, 56.83560626345, 55.3316182248625, 6.74979420315101 },
                new double[] { 28.0, 4.0, 4.0, 57.6383024128521, 1.0, 58.8716838106123, 57.6383024128521, 6.74979420315101 },
                new double[] { 29.0, 4.0, 5.0, 59.133232715932, 1.0, 60.2356427217847, 59.133232715932, 6.74979420315101 },
                new double[] { 30.0, 5.0, 0.0, 59.8421091912718, 1.0, 60.8946206645636, 59.8421091912718, 6.74979420315101 },
                new double[] { 31.0, 5.0, 1.0, 62.635089420256, 1.0, 64.3284525687112, 62.635089420256, 6.74979420315101 },
                new double[] { 32.0, 5.0, 2.0, 65.4324173165052, 1.0, 67.1275994202711, 65.4324173165052, 6.74979420315101 },
                new double[] { 33.0, 5.0, 3.0, 67.5519392076055, 1.0, 69.329926481007, 67.5519392076055, 6.74979420315101 },
                new double[] { 34.0, 5.0, 4.0, 69.8920921515558, 1.0, 71.8430479466887, 69.8920921515558, 6.74979420315101 },
                new double[] { 35.0, 5.0, 5.0, 71.4087130951458, 1.0, 73.5174703971493, 71.4087130951458, 6.74979420315101 },
                new double[] { 36.0, 6.0, 0.0, 72.1278749896527, 1.0, 74.3240228921703, 72.1278749896527, 6.74979420315101 },
                new double[] { 37.0, 6.0, 1.0, 74.9778883468324, 1.0, 78.7054354080388, 74.9778883468324, 6.74979420315101 },
                new double[] { 38.0, 6.0, 2.0, 77.8323381513772, 1.0, 82.1135813393713, 77.8323381513772, 6.74979420315101 },
                new double[] { 39.0, 6.0, 3.0, 79.9951410376216, 1.0, 84.7807035314828, 79.9951410376216, 6.74979420315101 },
                new double[] { 40.0, 6.0, 4.0, 82.3830803000945, 1.0, 87.8103671284375, 82.3830803000945, 6.74979420315101 },
                new double[] { 41.0, 6.0, 5.0, 83.9306708996105, 1.0, 89.8214390140104, 83.9306708996105, 6.74979420315101 },
                new double[] { 42.0, 7.0, 0.0, 84.6645182015174, 1.0, 90.7881446088667, 84.6645182015174, 6.74979420315101 },
                new double[] { 43.0, 7.0, 1.0, 87.5912936620014, 1.0, 96.250654924674, 87.5912936620014, 6.74979420315101 },
                new double[] { 44.0, 7.0, 2.0, 90.5226250608802, 1.0, 100.330147351241, 90.5226250608802, 6.74979420315101 },
                new double[] { 45.0, 7.0, 3.0, 92.7436807613308, 1.0, 103.510574325914, 92.7436807613308, 6.77714198057966 },
                new double[] { 46.0, 7.0, 4.0, 95.1959366488077, 1.0, 107.111610439579, 95.1959366488077, 6.95633786956872 },
                new double[] { 47.0, 7.0, 5.0, 96.7852099685726, 1.0, 109.495579014653, 96.7852099685726, 7.07247226110437 },
                new double[] { 48.0, 8.0, 0.0, 97.5388226734228, 1.0, 110.639821524844, 97.5388226734228, 7.12754167669379 }
              };
              DayChon(k, c, m); }
            k.So("C4 hàng riêng = hàng I", LoiTs.TinhThuyLuc(HangRieng(CaMau.Goc(), 0, 0)).Qsp, 23.8020799734681, TOL);
            k.So("C4 hàng riêng ít đầu", LoiTs.TinhThuyLuc(HangRieng(CaMau.Goc(), 2, -1)).Qsp, 16.8755709226351, TOL);
            { TsKetQua r = LoiTs.TinhThuyLuc(CaMau.Goc());
              SoKq(k, "GOC", r, new double[] { 6.07844252333367, 0.0561229324840787, 11.8974806889218, 0.209420238363658, 675.9138842038, 675.9138842038, 23.8020799734681, 0.209670917313027, 0.0, 0.0, 0.246559496368688, 0.36464680914561, 36.464680914561, 30.0, 162.0, 23.7020425944647, 51.0505532803853, 108.0, 6.74979420315101 });
              HangKq(k, "GOC", r, new double[] { 11.8974806889218, 0.209420238363658, 23.8020799734681, 0.209670917313027 });
              CbKq(k, "GOC", r, new string[] { "KHÔNG ĐẠT: Q sprinkler 23.80 < Qmin 30 (B.3.1)", "Chưa cộng tổn thất cụm van báo động HCB2 (catalogue van, tập huấn C07): ghi P_van" }, false);
              NdKq(k, "GOC", r.NhanDien, false, false, "vong", new string[] { "không đối xứng: hai nhánh khác số đầu, DN hoặc chiều dài", "mạng: không ghi, mặc định mạch vòng như Excel mẫu" }); }
            k.Dung("T-PHU dnTheoSoDau(1) = 25", LoiTs.DnTheoSoDau(1) == 25);
            k.Dung("T-PHU dnTheoSoDau(2) = 25", LoiTs.DnTheoSoDau(2) == 25);
            k.Dung("T-PHU dnTheoSoDau(3) = 32", LoiTs.DnTheoSoDau(3) == 32);
            k.Dung("T-PHU dnTheoSoDau(4) = 40", LoiTs.DnTheoSoDau(4) == 40);
            k.Dung("T-PHU dnTheoSoDau(5) = 40", LoiTs.DnTheoSoDau(5) == 40);
            k.Dung("T-PHU dnTheoSoDau(6) = 50", LoiTs.DnTheoSoDau(6) == 50);
            k.Dung("T-PHU dnTheoSoDau(10) = 50", LoiTs.DnTheoSoDau(10) == 50);
            k.Dung("T-PHU dnTheoSoDau(11) = 65", LoiTs.DnTheoSoDau(11) == 65);
            k.Dung("T-PHU dnTheoSoDau(20) = 65", LoiTs.DnTheoSoDau(20) == 65);
            k.Dung("T-PHU dnTheoSoDau(21) = 80", LoiTs.DnTheoSoDau(21) == 80);
            k.Dung("T-PHU dnTheoSoDau(36) = 80", LoiTs.DnTheoSoDau(36) == 80);
            k.Dung("T-PHU dnTheoSoDau(37) = 100", LoiTs.DnTheoSoDau(37) == 100);
            k.Dung("T-PHU dnTheoSoDau(75) = 100", LoiTs.DnTheoSoDau(75) == 100);
            k.Dung("T-PHU dnTheoSoDau(76) = 125", LoiTs.DnTheoSoDau(76) == 125);
            k.Dung("T-PHU dnTheoSoDau(140) = 125", LoiTs.DnTheoSoDau(140) == 125);
            k.Dung("T-PHU dnTheoSoDau(141) = 150", LoiTs.DnTheoSoDau(141) == 150);
            k.So("T-PHU vanToc(10; DN100)", LoiTs.VanToc(10, 100), 1.13317866209965, TOL);
            k.So("T-PHU vanToc(1; DN32)", LoiTs.VanToc(1, 32), 0.94531813639953, TOL);
            k.So("T-PHU vanToc(1; DN70 ngoài bảng)", LoiTs.VanToc(1, 70), 0.259844805047992, TOL);
            { TsDoan d = new TsDoan(); d.Dn = 125; d.L = 10; k.So("T-PHU tonThat(60; DN125, 10 m)", LoiTs.TonThat(60, d), 0.0212514757969303, TOL); }
        }
        // ===== HẾT phần sinh tự động =====

        // ---------- T-R4 (SuaR4 = true, mục 4.11) ----------
        static void R4(ThuKiem k)
        {
            // (i) S nhỏ: n < số đầu một hàng ⇒ hàng I là hàng cuối thiếu đầu
            {
                TsSoLieu g = CaMau.Goc(); g.S = 20;
                TsChonSoDau cu = LoiTs.ChonSoDau(g, 8);
                g.SuaR4 = true;
                TsChonSoDau moi = LoiTs.ChonSoDau(g, 8);
                k.Dung("T-R4 (i) n đầu = 3 (< 6 đầu một hàng)", cu.PhuongAn.Count > 0 && moi.PhuongAn.Count > 0 && cu.PhuongAn[0].N == 3 && moi.PhuongAn[0].N == 3);
                // 3 đầu gần nút nhất của GOC: trái đoạn 4 (2,43 m) + phải đoạn 1, 2 (3 + 0,57 m) ⇒ một hàng hai nhánh không đối xứng
                TsSoLieu tay = CaMau.Goc(); tay.NhanhTrai = Bo(tay.NhanhTrai, 3); tay.DoiXung = false; tay.OngChinh = new List<TsDoan>();
                double qTay = LoiTs.TinhThuyLuc(tay).Qsp;
                if (moi.PhuongAn.Count > 0 && cu.PhuongAn.Count > 0)
                {
                    k.So("T-R4 (i) Qsp(n = 3) = hàng 3 đầu gần nút", moi.PhuongAn[0].Qsp, qTay, TOL);
                    k.Dung("T-R4 (i) Qsp(SuaR4) < Qsp(TS)", moi.PhuongAn[0].Qsp < cu.PhuongAn[0].Qsp,
                        "moi=" + moi.PhuongAn[0].Qsp + ", cu=" + cu.PhuongAn[0].Qsp);
                }
            }
            // (ii) KHO LẠNH: d trong theo hàng B.2 khớp KT ghi đè (L4) + vận tốc mọi hàng / nhánh phải đã điều chỉnh (L3)
            {
                TsSoLieu s = CaMau.KhoLanh();
                TsKetQua cu = LoiTs.TinhThuyLuc(s);
                GanD(s.NhanhTrai); GanD(s.NhanhPhai); GanD(s.OngChinh); GanD(s.Vong);
                HangB2 h50 = null;
                foreach (HangB2 h in Bang7336.CacHangB2("han_dien", 50)) if (h.Kt == 110) h50 = h;
                double d50 = h50 == null ? double.NaN : h50.Od - 2 * h50.Day;   // 57 − 2·2,5 = 52 mm
                k.So("T-R4 (ii) d trong DN50 KT 110 = 52", d50, 52, 1e-12);
                s.SuaR4 = true;
                TsKetQua moi = LoiTs.TinhThuyLuc(s);
                double vT = 0;
                for (int r = 0; r < cu.Hang.Count; r++)
                {
                    double sc = Math.Sqrt(cu.Hang[r][1] / cu.PA);
                    double qT = cu.QNhanhTrai * Math.Sqrt(cu.PA / cu.PNutTrai) * sc, qP = cu.QNhanhPhai * Math.Sqrt(cu.PA / cu.PNutPhai) * sc;
                    vT = Math.Max(vT, Math.Max(4 * qT / 1000 / (Math.PI * Math.Pow(d50 / 1000, 2)), 4 * qP / 1000 / (Math.PI * Math.Pow(d50 / 1000, 2))));
                }
                k.So("T-R4 (ii) vMax = nhánh DN50 đã điều chỉnh, d = 52 mm", moi.VMax, vT, TOL);
                k.Dung("T-R4 (ii) vMax > 8,2843 (TS)", moi.VMax > cu.VMax && cu.VMax > 8.284 && cu.VMax < 8.285, "moi=" + moi.VMax + ", cu=" + cu.VMax);
            }
            // (iii) T2, T3: Qsp, PJ không đổi; PB bỏ P_van (CongPVan = false); bể theo Bảng 1 + ngoài nhà 3 h
            // số tay T2 (10_THUY_LUC.md TT4, nhóm 3 t = 60 phút, Qn = 10): Qbơm = 155,522396 + 5,2 + 10; bể = 3,6·160,722396 + 3,6·3·10
            R4iii(k, "T2", CaMau.Mau(), "3", 170.722396, 686.600626);
            R4iii(k, "T3", CaMau.KhoLanh(), "1", double.NaN, double.NaN);
            // (iii-b) cảnh báo Ω > Ω_max: TS giữ chữ "Bảng 1"; SuaR4 ghi đúng nguồn (Ω_max không có trong Bảng 1 TCVN 7336)
            {
                TsSoLieu g = CaMau.Mau(); g.Nhom = "Nhóm 2"; g.STt = 120; g.N = 8;
                string cuCb = string.Join("; ", LoiTs.TinhThuyLuc(g).CanhBao.ToArray());
                g.SuaR4 = true;
                string moiCb = string.Join("; ", LoiTs.TinhThuyLuc(g).CanhBao.ToArray());
                k.Chua("T-R4 (iii-b) TS: Ω 15 > 12 (TCVN 7336 Bảng 1)", cuCb, "m2 > 12 m2 (TCVN 7336 Bảng 1)");
                k.Chua("T-R4 (iii-b) SuaR4: Ω_max CHƯA CÓ NGUYÊN VĂN", moiCb, "m2 > 12 m2 (" + LoiTs.CC_OMEGA + ")");
                k.Dung("T-R4 (iii-b) SuaR4: không trích Bảng 1 cho Ω", !moiCb.Contains("m2 (TCVN 7336 Bảng 1)"), moiCb);
            }
            // (iv) L6
            {
                TsSoLieu s = CaMau.Mau(); s.NhanhPhai = null; s.DoiXungChu = null; s.DoiXung = false;
                string loi = "";
                try { LoiTs.TinhThuyLuc(s); } catch (Exception ex) { loi = ex.Message; }
                k.Chua("T-R4 (iv) L6 không đối xứng thiếu nhánh phải", loi, "thiếu nhánh phải");
            }
            // (v) chọn số đầu Ω theo bố trí
            {
                TsSoLieu g = CaMau.Goc(); g.SuaR4 = true; g.Q1 = double.NaN;
                TsChonSoDau c = LoiTs.ChonSoDau(g, 8);
                k.Chu("T-R4 (v) GOC nguồn Ω", c.NguonOmega, "a_n·a_d");
                k.So("T-R4 (v) GOC Ω = 3·3", c.Omega, 9, TOL); k.So("T-R4 (v) GOC q1 = 9·0,16", c.Q1, 1.44, TOL);
                k.Dung("T-R4 (v) GOC nMin = ⌈90/9⌉ = 10", c.NMin == 10);
                g.STt = 90; g.N = 15;
                c = LoiTs.ChonSoDau(g, 8);
                k.Chu("T-R4 (v) GOC + Stt 90, n 15 nguồn Ω", c.NguonOmega, "Stt/n");
                k.So("T-R4 (v) Ω = 90/15", c.Omega, 6, TOL); k.So("T-R4 (v) q1 = 6·0,16", c.Q1, 0.96, TOL);
            }
            // (vi) không có số liệu bố trí ⇒ Ω_max + cảnh báo "cách cũ"
            {
                TsSoLieu g = CaMau.Goc(); g.SuaR4 = true; g.Q1 = double.NaN; g.N = double.NaN; g.NhanhTrai = Bo(g.NhanhTrai, 3);
                TsChonSoDau c = LoiTs.ChonSoDau(g, 8);
                k.So("T-R4 (vi) Ω = Ω_max nhóm 5 = 9", c.Omega, 9, TOL);
                k.Chua("T-R4 (vi) nguồn Ω", c.NguonOmega, "cách cũ");
                k.Chua("T-R4 (vi) cảnh báo trong mô tả phương án", c.PhuongAn.Count > 0 ? c.PhuongAn[0].SoLieu.MoTa : "", "cách cũ");
                k.Chua("T-R4 (vi) TsChonSoDau.CanhBao", string.Join("; ", c.CanhBao.ToArray()), "cách cũ");
            }
        }
        static void GanD(List<TsDoan> ds)
        {
            if (ds == null) return;
            foreach (TsDoan d in ds)
                foreach (HangB2 h in Bang7336.CacHangB2(null, d.Dn))
                    if (!double.IsNaN(d.Kt) && h.Kt == d.Kt) d.D = h.Od - 2 * h.Day;
        }
        static void R4iii(ThuKiem k, string ten, TsSoLieu s, string nhom, double qbomTay, double beTay)
        {
            s.Nhom = nhom; s.PVan = 0.03; s.QNgoai = 10;
            TsKetQua cu = LoiTs.TinhThuyLuc(s);
            s.SuaR4 = true;
            TsKetQua moi = LoiTs.TinhThuyLuc(s);
            s.CongPVan = true;
            TsKetQua moiVan = LoiTs.TinhThuyLuc(s);
            string ca = "T-R4 (iii) " + ten;
            k.So(ca + " Qsp không đổi", moi.Qsp, cu.Qsp, 1e-12);
            k.So(ca + " PJ không đổi", moi.PJ, cu.PJ, 1e-12);
            k.So(ca + " PB = PB(TS) − P_van", moi.PB, cu.PB - 0.03, 1e-12);
            k.So(ca + " PB (cộng P_van) = PB(TS)", moiVan.PB, cu.PB, 1e-12);
            double t = LoiTs.ThongSoNhom(nhom, double.NaN).TPhut;
            // nhánh Qsp + QVT thắng (Qsp ≫ Qmin): bơm chung = trong nhà + ngoài nhà (B.3.8, QCVN 10 H.1.5.3), bể trong nhà KHÔNG trừ Qngoài
            k.So(ca + " Qbơm = Qsp + QVT + Qngoài", moi.Qbom, moi.Qsp + moi.QVT + 10, 1e-12);
            k.So(ca + " bể = 3,6·(t/60)·(Qsp + QVT) + 10,8·Qngoài", moi.BeM3, 3.6 * (t / 60) * (moi.Qsp + moi.QVT) + 10.8 * 10, 1e-12);
            if (!double.IsNaN(qbomTay)) k.So(ca + " Qbơm = " + qbomTay + " (tính tay)", moi.Qbom, qbomTay, 1e-8);
            if (!double.IsNaN(beTay)) k.So(ca + " bể = " + beTay + " m³ (tính tay)", moi.BeM3, beTay, 1e-8);
            bool coPVan = false;
            foreach (string c in moi.CanhBao) if (c.Contains("ghi P_van")) coPVan = true;
            k.Dung(ca + " không còn cảnh báo \"ghi P_van\"", !coPVan);
            s.PVan = double.NaN; s.SuaR4 = false;
            coPVan = false;
            foreach (string c in LoiTs.TinhThuyLuc(s).CanhBao) if (c.Contains("ghi P_van")) coPVan = true;
            k.Dung(ca + " TS (SuaR4 = false, thiếu P_van) còn cảnh báo \"ghi P_van\"", coPVan);
        }

        // ---------- B-NAP: JSON đủ hàng + nguyên văn ----------
        static void BangNap(ThuKiem k)
        {
            string f = TimDuLieu.FileDuLieu(Bang7336.TEN_FILE);
            if (!k.Dung("B-NAP tìm thấy " + Bang7336.TEN_FILE, f != null)) return;
            Dictionary<string, object> g = DocJson.Obj(DocJson.Doc(f));
            string[] khoa = { "bang1", "bang2", "bang3", "b1", "b2" };
            int[] so = { 8, 15, 20, 10, 34 };
            for (int i = 0; i < khoa.Length; i++)
            {
                object[] m = DocJson.Mang(DocJson.Lay(g, khoa[i]));
                k.Dung("B-NAP " + khoa[i] + " đủ " + so[i] + " hàng", m != null && m.Length == so[i], "thuc=" + (m == null ? -1 : m.Length));
            }
            k.Dung("B-NAP CacHangB2 = 34", Bang7336.CacHangB2(null, 0).Count == 34);
            Dictionary<string, int> md = new Dictionary<string, int>();
            foreach (HangB2 h in Bang7336.CacHangB2(null, 0))
            {
                string kk = h.Loai + "|" + h.Dn;
                if (!md.ContainsKey(kk)) md[kk] = 0;
                if (h.MacDinh) md[kk]++;
            }
            bool motMd = true; string sai = "";
            foreach (KeyValuePair<string, int> kv in md) if (kv.Value != 1) { motMd = false; sai += kv.Key + "=" + kv.Value + " "; }
            k.Dung("B-NAP đúng một mac_dinh mỗi (loại, DN)", motMd, sai);
            // gốc repo = thư mục chứa 01_TRI_THUC (TKPCCC_TT_DIR\..\..)
            string goc19 = TimDuLieu.ThuMucGoc();
            string goc = goc19 == null ? null : Directory.GetParent(Directory.GetParent(goc19).FullName).FullName;
            if (!k.Dung("B-NAP gốc repo có 01_TRI_THUC", goc != null && Directory.Exists(Path.Combine(goc, "01_TRI_THUC")))) return;
            int dem = 0; List<string> loi = new List<string>();
            Dictionary<string, string[]> nho = new Dictionary<string, string[]>();
            DuyetNguyenVan(g, "", goc, nho, ref dem, loi);
            k.Dung("B-NAP mọi nguyen_van có NGUYÊN ở dòng nguon (" + dem + " chuỗi)", loi.Count == 0 && dem > 100,
                loi.Count + " lỗi: " + string.Join(" || ", loi.GetRange(0, Math.Min(5, loi.Count)).ToArray()));
        }
        static void DuyetNguyenVan(object o, string duong, string goc, Dictionary<string, string[]> nho, ref int dem, List<string> loi)
        {
            Dictionary<string, object> d = DocJson.Obj(o);
            if (d != null)
            {
                object nv = DocJson.Lay(d, "nguyen_van");
                string ng = DocJson.Chu(DocJson.Lay(d, "nguon"));
                Match m = Regex.Match(ng, @"^([^:]+\.md):([\d,\-\s]+)\z");
                if (nv != null && m.Success)
                {
                    string file = Path.Combine(goc, m.Groups[1].Value.Replace('/', Path.DirectorySeparatorChar));
                    string[] dong;
                    if (!nho.TryGetValue(file, out dong))
                    {
                        dong = File.Exists(file) ? Regex.Split(File.ReadAllText(file, System.Text.Encoding.UTF8), "\r?\n") : null;
                        nho[file] = dong;
                    }
                    List<string> cho = new List<string>();
                    if (dong != null)
                        foreach (string p in m.Groups[2].Value.Split(','))
                        {
                            string[] ab = p.Trim().Split('-');
                            int a = int.Parse(ab[0]), b = ab.Length > 1 ? int.Parse(ab[1]) : a;
                            for (int x = a; x <= b; x++) if (x >= 1 && x <= dong.Length) cho.Add(dong[x - 1]);
                        }
                    object[] ds = DocJson.Mang(nv);
                    if (ds == null) ds = new object[] { nv };
                    foreach (object s in ds)
                    {
                        dem++;
                        string chu = DocJson.Chu(s);
                        if (!cho.Contains(chu)) loi.Add(duong + " \"" + (chu.Length > 60 ? chu.Substring(0, 60) : chu) + "\" không có ở " + ng);
                    }
                }
                foreach (KeyValuePair<string, object> kv in d) DuyetNguyenVan(kv.Value, duong + "." + kv.Key, goc, nho, ref dem, loi);
                return;
            }
            object[] mg = DocJson.Mang(o);
            if (mg != null) for (int i = 0; i < mg.Length; i++) DuyetNguyenVan(mg[i], duong + "[" + i + "]", goc, nho, ref dem, loi);
        }

        // ---------- B-TRA ----------
        static void BangTra(ThuKiem k)
        {
            k.So("B-TRA (3; rỗng).Q = 60", Bang7336.TraNhom("3", double.NaN, double.NaN).Q, 60, TOL);
            k.So("B-TRA (3; 10).Q = 70 Bảng 3", Bang7336.TraNhom("3", 10, double.NaN).Q, 70, TOL);
            k.So("B-TRA (2; 14,9).I = 0,16", Bang7336.TraNhom("2", 14.9, double.NaN).I, 0.16, TOL);
            ThongSoBang t = Bang7336.TraNhom("4.1", 20, double.NaN);
            k.Dung("B-TRA (4.1; 20) = {0,45; 240; 270}", Math.Abs(t.I - 0.45) < 1e-12 && t.Q == 240 && t.S == 270 && t.Loi == "");
            t = Bang7336.TraNhom("1", 9.99, double.NaN);
            k.Dung("B-TRA (1; 9,99) = Bảng 1 {0,08; 10; 60; 30; 4}", Math.Abs(t.I - 0.08) < 1e-12 && t.Q == 10 && t.S == 60 && t.TPhut == 30 && t.LMax == 4);
            t = Bang7336.TraNhom("5", 4, 3);
            k.Dung("B-TRA (5; 4; 3) = {0,24; 45; 90; 60}", Math.Abs(t.I - 0.24) < 1e-12 && t.Q == 45 && t.S == 90 && t.TPhut == 60 && t.Loi == "");
            t = Bang7336.TraNhom("5", 12, 3);
            k.So("B-TRA (5; 12; 3) HeSo 1,1", t.HeSo, 1.1, 1e-12); k.So("B-TRA (5; 12; 3) i 0,264", t.I, 0.264, 1e-12);
            k.So("B-TRA (5; 12; 3) Q 49,5", t.Q, 49.5, 1e-12); k.Chu("B-TRA (5; 12; 3) Loi rỗng", t.Loi, ""); k.Chua("B-TRA (5; 12; 3) CanhBao CT3", t.CanhBao, "CT3");
            k.So("B-TRA (5; 13; 3) HeSo 1,2", Bang7336.TraNhom("5", 13, 3).HeSo, 1.2, 1e-12);
            k.Dung("B-TRA (7; 4; 2) Loi", Bang7336.TraNhom("7", 4, 2).Loi != "");
            k.Dung("B-TRA (4.2; 4) Loi", Bang7336.TraNhom("4.2", 4, double.NaN).Loi != "");
            k.Chua("B-TRA (1; 21) Loi Bảng 3", Bang7336.TraNhom("1", 21, double.NaN).Loi, "Bảng 3");
            k.Chua("B-TRA (5; 24; 3) Loi ngoài 5.2.2", Bang7336.TraNhom("5", 24, 3).Loi, "5.2.2");
            k.Chua("B-TRA (5; 20,5; 3) Loi ngoài 5.2.2", Bang7336.TraNhom("5", 20.5, 3).Loi, "5.2.2");
            t = Bang7336.TraNhom("5", 20, 3);
            k.Dung("B-TRA (5; 20; 3) cận trên 20 m vẫn tính, HeSo 1,5", t.Loi == "" && Math.Abs(t.HeSo - 1.5) < 1e-12, "Loi=" + t.Loi + " HeSo=" + t.HeSo);
            k.Dung("B-TRA (5; 4; 6) h_x > 5,5 ⇒ Loi", Bang7336.TraNhom("5", 4, 6).Loi != "");
            k.Dung("B-TRA (5; 4; rỗng) thiếu h_x ⇒ Loi", Bang7336.TraNhom("5", 4, double.NaN).Loi != "");
            k.So("B-TRA HeSoPlA(2; > 1400) = 1,5", Bang7336.HeSoPlA("2", "tren_1400"), 1.5, 1e-12);
            k.So("B-TRA HeSoPlA(2; > 2200) = 2,5", Bang7336.HeSoPlA("2", "tren_2200"), 2.5, 1e-12);
            k.So("B-TRA HeSoPlA(1; > 1400) = 1", Bang7336.HeSoPlA("1", "tren_1400"), 1, 1e-12);
        }

        // ---------- B-ONG ----------
        static void BangOng(ThuKiem k)
        {
            HangB2 h = Bang7336.OngMacDinh("han_dien", 100);
            k.Dung("B-ONG hàn điện DN100 mặc định 114×2,8 KT 5872", h != null && h.Od == 114 && h.Day == 2.8 && h.Kt == 5872);
            h = Bang7336.OngMacDinh("khi_nuoc", 50);
            k.Dung("B-ONG khí–nước DN50 KT 135, d 54", h != null && h.Kt == 135 && Math.Abs(h.DTrong() - 54) < 1e-9);
            string cb;
            h = Bang7336.OngTheoDn("khi_nuoc", 200, out cb);
            k.Dung("B-ONG DN200 khí–nước ⇒ hàn điện 219×4,0 ngoài nhà", h != null && h.Loai == "han_dien" && h.Od == 219 && h.Day == 4 && h.NgoaiNha);
            k.Chua("B-ONG DN200 cảnh báo", cb, "DN200");
            h = Bang7336.OngTheoDn("khi_nuoc", 90, out cb);
            k.Dung("B-ONG DN90 khí–nước, không cảnh báo", h != null && h.Loai == "khi_nuoc" && cb == "");
            k.Dung("B-ONG DN400 ⇒ null", Bang7336.OngTheoDn("khi_nuoc", 400, out cb) == null);
            HangB1 b = Bang7336.B1(65);
            k.Dung("B-ONG B1(65) ⇒ hàng DN 70", b != null && b.Dn == 70);
            b = Bang7336.B1(100);
            k.Dung("B-ONG B1(100).A[2] = \"-\"", b != null && double.IsNaN(b.A[2]));
            b = Bang7336.B1(50);
            k.So("B-ONG B1(50).A[0] = 0,01108", b == null ? double.NaN : b.A[0], 0.01108, 1e-12);
            k.Dung("B-ONG DnTheoB3(20) = 65", Bang7336.DnTheoB3(20, false) == 65);
            k.Dung("B-ONG DnTheoB3(21) = 80", Bang7336.DnTheoB3(21, false) == 80);
            k.Dung("B-ONG DnTheoB3(1, từ 0,5 MPa) = 20", Bang7336.DnTheoB3(1, true) == 20);
            k.Dung("B-ONG DnTheoB3(200) = 150", Bang7336.DnTheoB3(200, false) == 150);
            k.So("B-ONG KpVoi(50) = 0,012", Bang7336.KpVoi(50), 0.012, 1e-12);
            k.So("B-ONG KpVoi(65) = 0,00385", Bang7336.KpVoi(65), 0.00385, 1e-12);
            List<int> dn = Bang7336.DsDnKhiNuoc();
            k.Dung("B-ONG DsDnKhiNuoc 15…150 có 90", dn.Count == 12 && dn[0] == 15 && dn[dn.Count - 1] == 150 && dn.Contains(90));
            k.Dung("B-ONG QuyUocQuet(layer_ong_co) có ONG", Array.IndexOf(Bang7336.QuyUocQuet("layer_ong_co"), "ONG") >= 0);
        }

        // ---------- B-H7 ----------
        static void BangH7(ThuKiem k)
        {
            HangH7 h = Bang7336.TraH7(50, 16, 6);
            k.Dung("B-H7 (50; 16; 6) = 2,6 {0,092; 0,096; 0,100}", h != null && h.Q == 2.6 && h.P[0] == 0.092 && h.P[1] == 0.096 && h.P[2] == 0.1);
            h = Bang7336.TraH7(65, 16, 20);
            k.Dung("B-H7 (65; 16; 20) = 5,6 {0,412; 0,424; 0,418}", h != null && h.Q == 5.6 && h.P[0] == 0.412 && h.P[1] == 0.424 && h.P[2] == 0.418);
            k.Dung("B-H7 (50; 19; 14) = null", Bang7336.TraH7(50, 19, 14) == null);
            h = Bang7336.TraH7(50, 16, 7);
            k.Dung("B-H7 (50; 16; 7) ⇒ dòng 8 m", h != null && h.CaoTia == 8);
            string gc;
            h = Bang7336.ChonH7(50, 13, 12, out gc);
            k.Dung("B-H7 ChonH7(50; 13; 12) ⇒ lăng 13, q 2,6, P20 0,210", h != null && h.Lang == 13 && h.Q == 2.6 && h.P[2] == 0.21);
            h = Bang7336.ChonH7(50, 13, 6, out gc);
            k.Dung("B-H7 ChonH7(50; 13; 6) ⇒ lăng 16, q 2,6", h != null && h.Lang == 16 && h.Q == 2.6);
            k.Chua("B-H7 ChonH7(50; 13; 6) ghi chú lăng", gc, "lăng 16");
            k.So("B-H7 CaoTiaMin(công cộng > 50 m) = 16", Bang7336.CaoTiaMin("cong_cong_tren_50"), 16, 1e-12);
            k.So("B-H7 CaoTiaMin(nhà ≤ 50 m) = 6", Bang7336.CaoTiaMin("nha_den_50"), 6, 1e-12);
            List<HangH56> h56 = Bang7336.CacHangH56();
            int nH5 = 0, nH6 = 0, nThem = 0;
            foreach (HangH56 r in h56) { if (r.Bang == "H.5") nH5++; else if (r.Bang == "H.6") nH6++; if (r.QThem > 0) nThem++; }
            k.Dung("B-H7 CacHangH56 có H.5, H.6, dòng H.2.3 (q thêm)", nH5 > 0 && nH6 > 0 && nThem > 0, "H5=" + nH5 + " H6=" + nH6 + " them=" + nThem);
        }

        // ---------- B-K ----------
        static void BangK(ThuKiem k)
        {
            double kGpm = 5.6 * 0.0630902 / Math.Sqrt(0.00689476);   // định nghĩa: gal/min → l/s, psi → MPa
            k.So("B-K DoiK(5,6; gpm) = 4,254910", Bang7336.DoiK(5.6, "gpm"), 4.254910, TOL);
            k.So("B-K DoiK(5,6; gpm) = KTuGpm", Bang7336.DoiK(5.6, "gpm"), LoiTs.KTuGpm(5.6), 1e-12);
            k.So("B-K DoiK(80; lpm_bar) = 4,216370", Bang7336.DoiK(80, "lpm_bar"), 4.216370, TOL);
            k.So("B-K DoiK(0,42; tcvn) = 4,2", Bang7336.DoiK(0.42, "tcvn"), 4.2, 1e-12);
            k.So("B-K DocK(\"5,6gpm\")", Bang7336.DocK("5,6gpm", false), kGpm, 1e-9);
            k.So("B-K DocK(\"K80\", thuộc tính)", Bang7336.DocK("K80", true), Bang7336.DoiK(80, "lpm_bar"), 1e-12);
            k.So("B-K DocK(\"80lpm\")", Bang7336.DocK("80lpm", false), Bang7336.DoiK(80, "lpm_bar"), 1e-12);
            k.So("B-K DocK(\"4,25\")", Bang7336.DocK("4,25", false), 4.25, 1e-12);
            k.So("B-K DocK(\"0,42\", thuộc tính)", Bang7336.DocK("0,42", true), 4.2, 1e-12);
            k.So("B-K DocK(\"5,6\", thuộc tính)", Bang7336.DocK("5,6", true), 4.254910, TOL);
            k.Dung("B-K DocK(\"abc\") = NaN", double.IsNaN(Bang7336.DocK("abc", true)));
        }

        // ---------- P-TL: ThamSoTl ----------
        static readonly string[] MA_TL = { "TL_NHOM", "TL_HE_SO_PLA", "TL_CAO_PHONG", "TL_CAO_XEP", "TL_I", "TL_QMIN", "TL_SMIN", "TL_T", "TL_L_MAX", "TL_CT5",
            "TL_K", "TL_K_DV", "TL_Q1", "TL_CHENH_DAU", "TL_P_MIN_HANG", "TL_OMEGA_MAX", "TL_VUNG", "TL_LOAI_ONG", "TL_PP_TON_THAT", "TL_DO_NHAM", "TL_CUC_BO",
            "TL_PP_VONG", "TL_P_CB1", "TL_P_CB2", "TL_Z_BOM", "TL_Z_NUOC", "TL_NGOAI_DIEN", "TL_Q_NGOAI", "TL_T_NGOAI", "TL_VI_TRI_BDK", "TL_HONG_CO", "TL_HONG_MACH",
            "TL_HONG_SO_TIA", "TL_HONG_Q_MIN", "TL_HONG_Q_THEM", "TL_HONG_LOAI_NHA", "TL_HONG_DN", "TL_HONG_LANG", "TL_HONG_CAO_TIA", "TL_HONG_L_H7",
            "TL_HONG_Q_TIA", "TL_HONG_P_LANG", "TL_HONG_L_VOI", "TL_HONG_KP", "TL_HONG_CACH_VOI", "TL_HONG_CAO_VAN", "TL_HONG_L_NHANH", "TL_HONG_DZ",
            "TL_VE_BOM_SO_TRUC", "TL_Z_THAT", "TL_NOI_GIAO", "TL_DS_NUT", "TL_DS_DAU", "TL_DS_HONG", "TL_DS_ONG_DUNG", "TL_DS_CHU_DN",
            "TL_SD_GOC", "TL_SD_HE_SO", "TL_SD_TI_LE", "TL_SD_CAO_CHU", "TL_SD_TACH_TANG" };
        static void Dat(List<ThamSo> ds, string ma, string gt) { ThamSo t = ThamSoTl.Tim(ds, ma); if (t != null) { t.GiaTri = gt; t.Nguon = NguonSo.Nhap; } }
        static bool CoChua(List<string> ds, string con) { foreach (string s in ds) if (s.Contains(con)) return true; return false; }
        static string Noi(List<string> ds) { return string.Join(" | ", ds.ToArray()); }
        static void ThamSoTlThu(ThuKiem k)
        {
            DuLieuQuet dq = new DuLieuQuet();
            List<ThamSo> ds = ThamSoTl.TaoMacDinh(dq);
            HashSet<string> ma = new HashSet<string>();
            foreach (ThamSo t in ds) ma.Add(t.Ma);
            k.Dung("P-TL mã duy nhất", ma.Count == ds.Count);
            List<string> thieu = new List<string>();
            foreach (string m in MA_TL) if (!ma.Contains(m)) thieu.Add(m);
            k.Dung("P-TL đủ " + MA_TL.Length + " mã TL_* mục 3.9", thieu.Count == 0, "thiếu: " + Noi(thieu));
            List<string> khongMien = new List<string>();
            foreach (ThamSo t in ds) if (t.LuaChon == null && t.Kiem == null && (double.IsNaN(t.Min) || double.IsNaN(t.Max))) khongMien.Add(t.Ma); // TL_K: miền xét sau khi đổi đơn vị (Kiem)
            k.Dung("P-TL mọi ô số có Min/Max hoặc phép kiểm riêng", khongMien.Count == 0, Noi(khongMien));
            // nút ? hiện chính bảng này: cột Miền phải đúng Min … Max của ô, hộp chọn thì không ghi miền số
            Dictionary<string, string> mien = new Dictionary<string, string>();
            foreach (string dong in TimDuLieu.DocChu(TimDuLieu.FileTriThuc("10_THUY_LUC.md")).Split('\n'))
            {
                string[] o = dong.Split('|');
                if (o.Length >= 10 && (o[1].Trim().StartsWith("TL_") || o[1].Trim().StartsWith("TS_")) && !mien.ContainsKey(o[1].Trim())) mien[o[1].Trim()] = o[o.Length - 3].Trim();
            }
            List<string> lechMien = new List<string>(); List<ThamSo> moi = new List<ThamSo>(ds); moi.AddRange(ThamSoTs.TaoMacDinh());
            foreach (ThamSo t in moi)
            {
                string o; if (!mien.TryGetValue(t.Ma, out o)) { lechMien.Add(t.Ma + ": không có trong bảng"); continue; }
                string can = t.Kiem != null ? "1…30 (dạng lõi)" : double.IsNaN(t.Min) ? "" : SoVn.VietGon(t.Min, 3).Replace('-', '−') + "…" + SoVn.VietGon(t.Max, 3).Replace(".", " ");
                if (can == "" ? Regex.IsMatch(o, @"\d…\d") : o.Replace("\u00a0", " ") != can && !(t.LuaChon == null && o.StartsWith(can + " ("))) lechMien.Add(t.Ma + ": bảng \"" + o + "\", mã \"" + can + "\"");
            }
            k.Dung("P-TL P-TS cột Miền của 10_THUY_LUC.md đúng Min … Max trong mã (" + moi.Count + " tham số)", lechMien.Count == 0 && mien.Count > 90, Noi(lechMien));
            k.Chu("P-TL TL_HONG_CAO_VAN mặc định 1,2 (H.2.12)", ThamSoTl.Tim(ds, "TL_HONG_CAO_VAN").GiaTri, "1,2");
            List<string> loi = new List<string>();
            ThamSoTl.DocVao(ds, dq, new List<DoanVeBom>(), new Dictionary<int, HangB2>(), loi);
            k.Dung("P-TL nhóm trống ⇒ lỗi (TL_NHOM)", CoChua(loi, "(TL_NHOM)"), Noi(loi));
            Dat(ds, "TL_NHOM", "2"); ThamSoTl.CapNhatTraBang(ds);
            ThamSo q = ThamSoTl.Tim(ds, "TL_QMIN");
            k.Dung("P-TL nhóm 2 ⇒ TL_QMIN = 30 (Tinh)", q.GiaTri == "30" && q.Nguon == NguonSo.Tinh, "GiaTri=" + q.GiaTri + ", Nguon=" + q.Nguon);
            k.Chu("P-TL nhóm 2 ⇒ TL_OMEGA_MAX = 12", ThamSoTl.Tim(ds, "TL_OMEGA_MAX").GiaTri, "12");
            Dat(ds, "TL_HE_SO_PLA", "> 1400 MJ/m² (×1,5)");
            loi = new List<string>();
            DauVaoMang dv = ThamSoTl.DocVao(ds, dq, new List<DoanVeBom>(), new Dictionary<int, HangB2>(), loi);
            k.Dung("P-TL nhóm 2 đủ số ⇒ không lỗi", loi.Count == 0, Noi(loi));
            k.So("P-TL PL A CT4 ×1,5 ⇒ Qmin 45", dv.Qmin, 45, 1e-12);
            k.So("P-TL PL A CT4 ×1,5 ⇒ i 0,18", dv.I, 0.18, 1e-12);
            k.Chua("P-TL CanCuBang ghi hệ số", dv.CanCuBang, "CHÚ THÍCH 4");
            k.So("P-TL K mặc định 5,6 gpm ⇒ dạng lõi", dv.KMacDinh, 5.6 * 0.0630902 / Math.Sqrt(0.00689476), 1e-9);
            k.Dung("P-TL Z bơm mặc định ⇒ cảnh báo \"cao độ trục bơm\"", CoChua(dv.CanhBaoVao, "cao độ trục bơm"), Noi(dv.CanhBaoVao));
            // 9.3 #12: Q ngoài chỉ cộng khi thuộc diện Phụ lục C QCVN 10:2025/BCA
            k.Chu("P-TL TL_NGOAI_DIEN mặc định Không", ThamSoTl.Tim(ds, "TL_NGOAI_DIEN").GiaTri, "Không");
            Dat(ds, "TL_Q_NGOAI", "10");
            dv = ThamSoTl.DocVao(ds, dq, new List<DoanVeBom>(), new Dictionary<int, HangB2>(), loi = new List<string>());
            k.So("P-TL Q ngoài 10, không thuộc diện ⇒ QNgoai 0", dv.QNgoai, 0, 1e-12);
            k.Dung("P-TL không thuộc diện ⇒ cảnh báo \"KHÔNG cộng\"", CoChua(dv.CanhBaoVao, "KHÔNG cộng"), Noi(dv.CanhBaoVao));
            Dat(ds, "TL_NGOAI_DIEN", "Có");
            dv = ThamSoTl.DocVao(ds, dq, new List<DoanVeBom>(), new Dictionary<int, HangB2>(), loi = new List<string>());
            k.So("P-TL thuộc diện ⇒ QNgoai 10", dv.QNgoai, 10, 1e-12);
            k.Dung("P-TL Q 10 ≤ 20 l/s, t 3 h ⇒ cảnh báo H.1.3.3 (1 h)", CoChua(dv.CanhBaoVao, "H.1.3.3 cho lấy 1 h") && CoChua(dv.CanhBaoVao, "bể trữ 3 h (TL_T_NGOAI)"), Noi(dv.CanhBaoVao));
            k.Dung("P-TL câu K18 nằm đúng một lần trong cảnh báo", dv.CanhBaoVao.FindAll(delegate(string x) { return x == dv.NhacNgoai; }).Count == 1, dv.NhacNgoai);
            Dat(ds, "TL_T_NGOAI", "1");
            dv = ThamSoTl.DocVao(ds, dq, new List<DoanVeBom>(), new Dictionary<int, HangB2>(), loi = new List<string>());
            k.Dung("P-TL t 1 h ⇒ TNgoaiH 1, câu K18 theo t đó", dv.TNgoaiH == 1 && dv.NhacNgoai.Contains("bể trữ 1 h") && !dv.NhacNgoai.Contains("H.1.3.3"), dv.TNgoaiH + ": " + dv.NhacNgoai);
            Dat(ds, "TL_T_NGOAI", "3");
            Dat(ds, "TL_Q_NGOAI", "0");
            dv = ThamSoTl.DocVao(ds, dq, new List<DoanVeBom>(), new Dictionary<int, HangB2>(), loi = new List<string>());
            k.Dung("P-TL thuộc diện, Q 0 ⇒ cảnh báo 2.3.2", CoChua(dv.CanhBaoVao, "(2.3.2)"), Noi(dv.CanhBaoVao));
            Dat(ds, "TL_NGOAI_DIEN", "Không");
            k.Dung("P-TL không họng ⇒ Hong null", dv.Hong == null);
            Dat(ds, "TL_HONG_CO", "Có"); Dat(ds, "TL_HONG_SO_TIA", "2"); Dat(ds, "TL_HONG_DN", "65");
            loi = new List<string>();
            dv = ThamSoTl.DocVao(ds, dq, new List<DoanVeBom>(), new Dictionary<int, HangB2>(), loi);
            k.Dung("P-TL họng DN65 không lỗi", loi.Count == 0 && dv.Hong != null, Noi(loi));
            if (dv.Hong != null)
            {
                k.So("P-TL DN65 ⇒ Kp 0,00385 (vòi 66 mm)", dv.Hong.Kp, 0.00385, 1e-12);
                k.So("P-TL họng tia 12 m lăng 13 DN65 ⇒ q 2,6 (H.7)", dv.Hong.QTia, 2.6, 1e-12);
                k.So("P-TL họng ⇒ P (vòi 20 m) 0,201 (H.7)", dv.Hong.PLang, 0.201, 1e-12);
                k.So("P-TL cao miệng họng 1,2", dv.Hong.CaoVan, 1.2, 1e-12);
                k.Dung("P-TL số tia 2", dv.Hong.SoTia == 2);
            }
            Dat(ds, "TL_CAO_PHONG", "3.200");
            loi = new List<string>();
            ThamSoTl.DocVao(ds, dq, null, null, loi);
            k.Dung("P-TL cao phòng \"3.200\" ⇒ lỗi gợi ý \"3,2?\"", CoChua(loi, "3,2?"), Noi(loi));
            Dat(ds, "TL_CAO_PHONG", "");
            // nhóm 5 thiếu h_x ⇒ lỗi rõ
            Dat(ds, "TL_NHOM", "5");
            loi = new List<string>();
            ThamSoTl.DocVao(ds, dq, null, null, loi);
            k.Dung("P-TL nhóm 5 thiếu h_x ⇒ lỗi Bảng 2", CoChua(loi, "Bảng 2"), Noi(loi));
            // GhiDe (mẫu cú pháp mục 7.5)
            string f = Path.Combine(Path.GetTempPath(), "tkpccc_tt_w2_ghide_" + Guid.NewGuid().ToString("N") + ".json");
            File.WriteAllText(f, "{ \"TL_NHOM\": \"3\", \"TL_Q1\": \"2,88\", \"TL_VE_BOM_SO_TRUC\": \"2\", \"TL_LA\": \"x\"," +
                " \"_ve_bom\": [ { \"dn\": 125, \"l\": 85, \"ca\": false }, { \"dn\": 125, \"l\": 4, \"ca\": true, \"hut\": false } ]," +
                " \"_hang_ong\": { \"125\": \"han_dien|133|3,5\" } }", new System.Text.UTF8Encoding(false));
            try
            {
                List<ThamSo> d2 = ThamSoTl.TaoMacDinh(dq);
                List<DoanVeBom> vb = new List<DoanVeBom>(); Dictionary<int, HangB2> ho = new Dictionary<int, HangB2>();
                List<string> cbGd = new List<string>();
                ThamSoTl.GhiDe(d2, f, vb, ho, cbGd);
                ThamSo tn = ThamSoTl.Tim(d2, "TL_NHOM");
                k.Dung("P-TL GhiDe ⇒ TL_NHOM = 3, Nguon Nhap", tn.GiaTri == "3" && tn.Nguon == NguonSo.Nhap);
                k.Dung("P-TL GhiDe ⇒ về bơm 2 dòng (dòng 2 cả Q)", vb.Count == 2 && vb[0].Dn == 125 && vb[0].L == 85 && !vb[0].CaQ && vb[1].CaQ);
                k.Dung("P-TL GhiDe ⇒ DN125 hàn điện 133×3,5 KT 13190", ho.ContainsKey(125) && ho[125].Kt == 13190 && ho[125].Loai == "han_dien");
                loi = new List<string>();
                dv = ThamSoTl.DocVao(d2, dq, vb, ho, loi);
                k.Dung("P-TL GhiDe ⇒ dv.SoTruc 2, q1 2,88, Qmin 60", dv.SoTruc == 2 && Math.Abs(dv.Q1 - 2.88) < 1e-12 && dv.Qmin == 60, Noi(loi));
                k.Dung("P-TL GhiDe ⇒ dv.VeBom 2 dòng, HangOng[125] giữ", dv.VeBom.Count == 2 && dv.HangOng.ContainsKey(125) && dv.HangOng[125].Kt == 13190);
                k.Dung("P-TL GhiDe khoá lạ ⇒ cảnh báo", CoChua(cbGd, "TL_LA"), Noi(cbGd));
            }
            finally { try { File.Delete(f); } catch (Exception) { } }
            List<ThamSo> d3 = ThamSoTl.TaoMacDinh(dq);
            List<string> cbThieu = new List<string>();
            ThamSoTl.GhiDe(d3, Path.Combine(Path.GetTempPath(), "khong_co_file_nay_" + Guid.NewGuid().ToString("N") + ".json"), null, null, cbThieu);
            k.Dung("P-TL GhiDe file thiếu ⇒ cảnh báo, không ném", CoChua(cbThieu, "không tồn tại"), Noi(cbThieu));
            loi = new List<string>();
            dv = ThamSoTl.DocVao(d3, dq, null, null, loi);
            // DN không có trong Bảng B.2 ⇒ lỗi rõ
            DuLieuQuet dq2 = new DuLieuQuet(); DoanTho dt = new DoanTho(); dt.Dn = 400; dq2.Doan.Add(dt);
            Dat(d3, "TL_NHOM", "1");
            loi = new List<string>();
            ThamSoTl.DocVao(d3, dq2, null, null, loi);
            k.Dung("P-TL DN400 ⇒ lỗi \"không có trong Bảng B.2\"", CoChua(loi, "DN400 không có trong Bảng B.2"), Noi(loi));
        }

        // ---------- P-TS: ThamSoTs ----------
        static void ThamSoTsThu(ThuKiem k)
        {
            List<ThamSo> ds = ThamSoTs.TaoMacDinh();
            HashSet<string> ma = new HashSet<string>();
            foreach (ThamSo t in ds) ma.Add(t.Ma);
            k.Dung("P-TS mã duy nhất", ma.Count == ds.Count);
            Dat(ds, "TS_K", "8"); Dat(ds, "TS_Q1", "2,88"); Dat(ds, "TS_QMIN", "60"); Dat(ds, "TS_Z", "0,15");
            Dat(ds, "TS_DOI_XUNG", "Không đối xứng"); Dat(ds, "TS_SUA_R4", "Không");
            Dat(ds, "TS_HONG_SO_TIA", "2"); Dat(ds, "TS_HONG_Q_TIA", "2,6"); Dat(ds, "TS_HONG_P_LANG", "0,21"); Dat(ds, "TS_HONG_L_VOI", "40");
            Dat(ds, "TS_HONG_KP", "0,012"); Dat(ds, "TS_HONG_L1", "4,2"); Dat(ds, "TS_HONG_DN1", "80"); Dat(ds, "TS_HONG_L2", "20"); Dat(ds, "TS_HONG_DN2", "50");
            Dat(ds, "TS_DO_NHAM", "lớn nhất");
            TsSoLieu m = CaMau.Mau();
            List<string> loi = new List<string>();
            TsSoLieu sl = ThamSoTs.DocVao(ds, m.NhanhTrai, m.NhanhPhai, m.OngChinh, m.Vong, loi);
            k.Dung("P-TS MAU qua lưới không lỗi", loi.Count == 0, Noi(loi));
            k.So("P-TS Qsp = T2 (155,522396)", LoiTs.TinhThuyLuc(sl).Qsp, LoiTs.TinhThuyLuc(CaMau.Mau()).Qsp, 1e-12);
            k.So("P-TS Qsp = vàng TS", LoiTs.TinhThuyLuc(sl).Qsp, 155.522395818068, TOL);
            HangB1 b50 = Bang7336.B1(50), b80 = Bang7336.B1(80);
            k.So("P-TS DN2 50 + lớn nhất ⇒ A2 = B1(50).A[0]", sl.Hong.A2, b50.A[0], 1e-15);
            k.So("P-TS DN1 80 + lớn nhất ⇒ A1 = B1(80).A[0] = 0,001168", sl.Hong.A1, 0.001168, 1e-15);
            k.Dung("P-TS b80 khớp", b80 != null && b80.A[0] == sl.Hong.A1);
            // 9.3 #12: TS_Q_NGOAI chỉ cộng khi TS_NGOAI_DIEN = Có
            Dat(ds, "TS_Q_NGOAI", "10");
            sl = ThamSoTs.DocVao(ds, m.NhanhTrai, m.NhanhPhai, m.OngChinh, m.Vong, loi = new List<string>());
            k.Dung("P-TS Q ngoài 10, không thuộc diện ⇒ QNgoai NaN", double.IsNaN(sl.QNgoai));
            k.Dung("P-TS không thuộc diện ⇒ kq.CanhBao \"KHÔNG cộng\"", CoChua(LoiTs.TinhThuyLuc(sl).CanhBao, "KHÔNG cộng"));
            Dat(ds, "TS_NGOAI_DIEN", "Có");
            sl = ThamSoTs.DocVao(ds, m.NhanhTrai, m.NhanhPhai, m.OngChinh, m.Vong, loi = new List<string>());
            k.So("P-TS thuộc diện ⇒ QNgoai 10", sl.QNgoai, 10, 1e-12);
            k.Dung("P-TS như web: bể trữ nước ngoài nhà 2 h", CoChua(sl.CanhBaoVao, "bể trữ 2 h (tính nhanh: cố định)"), Noi(sl.CanhBaoVao));
            k.Dung("P-TS như web: Q ngoài chỉ ở nhánh Q_min, câu nhắc nói Q bơm có thể THIẾU", CoChua(sl.CanhBaoVao, "Q bơm có thể THIẾU") && !CoChua(sl.CanhBaoVao, "tính vào Q bơm"), Noi(sl.CanhBaoVao));
            Dat(ds, "TS_SUA_R4", "Có");
            sl = ThamSoTs.DocVao(ds, m.NhanhTrai, m.NhanhPhai, m.OngChinh, m.Vong, loi = new List<string>());
            k.Dung("P-TS đã sửa R4: 3 h, nhắc mức 1 h của H.1.3.3", CoChua(sl.CanhBaoVao, "bể trữ 3 h (tính nhanh: cố định)") && CoChua(sl.CanhBaoVao, "H.1.3.3 cho lấy 1 h"), Noi(sl.CanhBaoVao));
            k.Dung("P-TS đã sửa R4: câu nhắc nói Q ngoài tính vào Q bơm", CoChua(sl.CanhBaoVao, "tính vào Q bơm") && !CoChua(sl.CanhBaoVao, "THIẾU"), Noi(sl.CanhBaoVao));
            Dat(ds, "TS_SUA_R4", "Không"); Dat(ds, "TS_Q_NGOAI", "0");
            sl = ThamSoTs.DocVao(ds, m.NhanhTrai, m.NhanhPhai, m.OngChinh, m.Vong, loi = new List<string>());
            k.Dung("P-TS thuộc diện, Q 0 ⇒ nhắc 2.3.2", CoChua(sl.CanhBaoVao, "(2.3.2)"), Noi(sl.CanhBaoVao));
            Dat(ds, "TS_Q_NGOAI", "0"); Dat(ds, "TS_NGOAI_DIEN", "Không");
            // q1 trống ⇒ Ω·i (Stt/n)
            Dat(ds, "TS_Q1", ""); Dat(ds, "TS_IMIN", "0,16"); Dat(ds, "TS_STT", "90"); Dat(ds, "TS_N", "15");
            loi = new List<string>();
            sl = ThamSoTs.DocVao(ds, m.NhanhTrai, m.NhanhPhai, m.OngChinh, m.Vong, loi);
            k.So("P-TS q1 trống ⇒ Stt/n·i = 0,96", sl.Q1, 0.96, 1e-12);
            Dat(ds, "TS_Z", "1.500");
            loi = new List<string>();
            ThamSoTs.DocVao(ds, m.NhanhTrai, m.NhanhPhai, m.OngChinh, m.Vong, loi);
            k.Dung("P-TS Z \"1.500\" ngoài miền ⇒ lỗi gợi ý \"1,5?\"", CoChua(loi, "1,5?"), Noi(loi));
            Dat(ds, "TS_Z", "0,15");
            // đoạn thiếu DN ⇒ lỗi rõ, không ném
            List<TsDoan> tr = new List<TsDoan>(); tr.Add(new TsDoan()); tr[0].L = 3;
            loi = new List<string>();
            ThamSoTs.DocVao(ds, tr, null, m.OngChinh, m.Vong, loi);
            k.Dung("P-TS đoạn thiếu DN ⇒ lỗi \"thiếu DN\"", CoChua(loi, "thiếu DN"), Noi(loi));
            // L4: K_T ghi đè ⇒ D theo hàng B.2 khớp
            TsSoLieu kl = CaMau.KhoLanh();
            loi = new List<string>();
            sl = ThamSoTs.DocVao(ds, kl.NhanhTrai, kl.NhanhPhai, kl.OngChinh, kl.Vong, loi);
            k.So("P-TS L4 KT 110 ⇒ d = 52", sl.NhanhTrai[1].D, 52, 1e-12);
            k.So("P-TS L4 KT 13190 ⇒ d = 126", sl.OngChinh[0].D, 126, 1e-12);
            // GhiRa
            sl.Q1 = 3.18; sl.QMin = 60;
            ThamSoTs.GhiRa(sl, ds);
            ThamSo tq = ThamSoTl.Tim(ds, "TS_Q1");
            k.Dung("P-TS GhiRa q1 = 3,18 (Tinh)", tq.GiaTri == "3,18" && tq.Nguon == NguonSo.Tinh, tq.GiaTri);
            // sơ bộ qua lưới = T6
            List<ThamSo> mb = ThamSoTs.TaoMacDinh();
            Dat(mb, "TS_MB_NHOM", "2"); Dat(mb, "TS_MB_CAO", "4"); Dat(mb, "TS_MB_L_BOM", "60"); Dat(mb, "TS_MB_Z", "8");
            loi = new List<string>();
            TsMatBang m2 = ThamSoTs.DocMatBang(mb, loi);
            k.Dung("P-TS mặt bằng không lỗi", loi.Count == 0, Noi(loi));
            k.So("P-TS sơ bộ Qsp = T6 (44,593924)", LoiTs.SoBoThuyLuc(m2).KetQua.Qsp, 44.5939238353685, TOL);
            Dat(mb, "TS_MB_NHOM", "5");
            loi = new List<string>();
            ThamSoTs.DocMatBang(mb, loi);
            k.Dung("P-TS sơ bộ nhóm 5 ⇒ lỗi rõ", CoChua(loi, "TS_MB_NHOM"), Noi(loi));
        }

        // ---------- P-TB: TrinhBayTs ----------
        static void TrinhBayThu(ThuKiem k)
        {
            TsSoLieu m = CaMau.Mau();
            TsKetQua kq = LoiTs.TinhThuyLuc(m);
            SoTinh so = TrinhBayTs.Tao(m, kq, ThamSoTs.TaoMacDinh());
            k.Dung("P-TB ≥ 10 bước", so.Buoc.Count >= 10, "thuc=" + so.Buoc.Count);
            k.Dung("P-TB bảng hàng 8 dòng", so.Bang.Count > 0 && so.Bang[0].Hang.Count == 8);
            k.Dung("P-TB kết luận KHÔNG ĐẠT (vMax > 10)", so.KetLuan() == MucDat.KhongDat);
            bool duCot = true;
            foreach (BuocTinh b in so.Buoc) if (b.CongThuc == "" || b.ThaySo == "" || b.KetQua == "" || b.CanCu == "") duCot = false;
            k.Dung("P-TB mọi bước đủ công thức, số thay, kết quả, căn cứ", duCot);
            bool coVanToc = false;
            foreach (PhepKiem p in so.Kiem) if (p.CanCu.Contains("B.1.9") && p.Muc == MucDat.KhongDat) coVanToc = true;
            k.Dung("P-TB phép kiểm vận tốc KHÔNG ĐẠT (B.1.9)", coVanToc);
            // thiết kế mục 1.3: ghi chú khác biệt tính nhanh ở MỤC ĐẦU thuyết minh (sau dòng "Chế độ", trước "1. Số liệu vào"), không ở cuối sau Kết luận
            string htm = ThuyetMinhHtml.Tao(so, null);
            int iCd = htm.IndexOf("Chế độ: Tính nhanh", StringComparison.Ordinal), iLy = htm.IndexOf("101,972", StringComparison.Ordinal),
                iSl = htm.IndexOf("1. Số liệu vào", StringComparison.Ordinal);
            k.Dung("P-TB ghi chú khác biệt tính nhanh ở đầu thuyết minh (sau Chế độ, trước 1. Số liệu vào)", iCd >= 0 && iLy > iCd && iLy < iSl,
                "Chế độ@" + iCd + ", 101,972@" + iLy + ", 1. Số liệu vào@" + iSl);
            bool gcCu = false; foreach (string g0 in so.GhiChu) if (g0.Contains("101,972")) gcCu = true;
            k.Dung("P-TB ghi chú khác biệt nằm ở LuuYDau, không ở GhiChu", so.LuuYDau.Contains("101,972") && !gcCu, so.LuuYDau);
            k.Chu("P-TB CheDo giữ \"Tính nhanh\"", so.CheDo, "Tính nhanh");
            foreach (bool sua in new bool[] { false, true })
            {
                TsSoLieu x = CaMau.Mau(); x.SuaR4 = sua; string ly = TrinhBayTs.Tao(x, LoiTs.TinhThuyLuc(x), null).LuuYDau;
                k.Dung("P-TB lưu ý đầu trang đúng chế độ đang tính, SuaR4 " + sua, ly.Contains("Sửa R4 = Có") == sua && ly.Contains("Sửa R4 = Không") == !sua, ly);
            }
            // Sửa R4 = Có: nhánh áp nhỏ in Q, P đã nâng về PA ⇒ từng đoạn ghi hệ số nhân, chia lại cho hệ số thì đoạn đầu ra đúng q1 người dùng nhập. = Không: số chưa nâng, không ghi gì
            foreach (bool sua in new bool[] { false, true })
            {
            TsSoLieu y = CaMau.Mau(); y.SuaR4 = sua; TsKetQua ky = LoiTs.TinhThuyLuc(y); int nang = 0; string q1Lai = "";
            foreach (BuocTinh b in TrinhBayTs.Tao(y, ky, null).Buoc)
            {
                System.Text.RegularExpressions.Match x = System.Text.RegularExpressions.Regex.Match(b.ThaySo, @"^ΔP = ([\d,]+)².*Q đã nhân ([\d,]+) = ");
                if (!x.Success) continue;
                if (nang++ == 0) q1Lai = SoVn.Viet(SoVn.DocSoNhap(x.Groups[1].Value) / SoVn.DocSoNhap(x.Groups[2].Value), 2);
            }
            k.Dung("P-TB nhánh áp nhỏ ghi hệ số nâng ở mọi đoạn đã nâng, chia lại ra q1, SuaR4 " + sua, sua ? nang == (ky.PNutTrai < ky.PNutPhai ? ky.QTrai : ky.QPhai).Length && q1Lai == SoVn.Viet(y.Q1, 2) : nang == 0, nang + " đoạn, q1 " + q1Lai);
            }
            TsSoLieu g = CaMau.Goc(); g.SuaR4 = true; g.Nhom = "Nhóm 5";
            SoTinh s2 = TrinhBayTs.Tao(g, LoiTs.TinhThuyLuc(g), null);
            bool tt = false;
            foreach (PhepKiem p in s2.Kiem) if (p.CanCu.Contains("B.3.13") && p.Muc == MucDat.ThongTin) tt = true;
            k.Dung("P-TB SuaR4 ⇒ dòng thông tin B.3.13 (không cộng P_van)", tt);
            // sửa vòng 1: mọi bước thay SỐ (không để ký hiệu v_max / QBmin / PJ), v_max ghi Q và d của đoạn
            foreach (SoTinh x in new SoTinh[] { so, s2 })
            {
                string bad = "";
                foreach (BuocTinh b in x.Buoc)
                {
                    if (b.ThaySo.Contains("QBmin") || b.ThaySo.Contains("NaN") || b.ThaySo.StartsWith("v_max") || b.CongThuc == "PJ") bad += b.Ten + ": " + b.ThaySo + " | ";
                    if (b.Ten == "Vận tốc lớn nhất" && !b.ThaySo.StartsWith("v = 4·")) bad += b.Ten + ": " + b.ThaySo + " | ";
                }
                k.Dung("P-TB thay số đủ (v_max, Qbơm, PJ) — " + (x == so ? "MAU" : "GOC SuaR4"), bad == "", bad);
            }
            BuocTinh bq = null, bj = null;
            foreach (BuocTinh b in so.Buoc) { if (b.Ten == "Lưu lượng bơm") bq = b; if (b.Ten.StartsWith("Áp cuối đường ống")) bj = b; }
            k.Dung("P-TB Qbơm thay n_t·q_H6 bằng số", bq != null && bq.ThaySo.Contains(SoVn.VietGon(m.Hong.SoTia, 6) + "·"), bq == null ? "" : bq.ThaySo);
            k.Dung("P-TB PJ thay P_vùng + max với PVT", bj != null && bj.ThaySo.Contains(SoVn.Viet(kq.Pvung, 6)) && bj.ThaySo.Contains("max(")
                && bj.ThaySo.Contains(SoVn.Viet(kq.PVT, 6)), bj == null ? "" : bj.ThaySo);
            // 5.1.4 áp TỐI ĐA: Q1 = 6 ⇒ P1 ≈ 0,974 ≤ 1 nhưng các đầu sau (≤ P_vùng) vượt 1 MPa ⇒ KHÔNG ĐẠT
            TsSoLieu m6 = CaMau.Mau(); m6.Q1 = 6;
            TsKetQua kq6 = LoiTs.TinhThuyLuc(m6);
            SoTinh s6 = TrinhBayTs.Tao(m6, kq6, null);
            PhepKiem pd = null;
            foreach (PhepKiem p in s6.Kiem) if (p.CanCu.Contains("5.1.4")) pd = p;
            k.Dung("P-TB Q1 = 6: P1 ≤ 1 < P_vùng", kq6.P1 <= 1 && kq6.Pvung > 1, kq6.P1 + " / " + kq6.Pvung);
            k.Dung("P-TB Q1 = 6: kiểm 5.1.4 theo P_vùng (cận trên) ⇒ CẢNH BÁO như K6b", pd != null && pd.Muc == MucDat.CanhBao && pd.Ten.Contains("cận trên"), pd == null ? "" : pd.Ten + " " + pd.GiaTri);
            // ghép vòng 1: SuaR4 ⇒ thuyết minh Qbơm / bể theo công thức lõi (Q_ngoài cộng NGOÀI max; bể theo Qbơm_trong + t_ng)
            TsSoLieu r = CaMau.Mau(); r.Nhom = "3"; r.QNgoai = 10; r.SuaR4 = true;
            TsKetQua kr = LoiTs.TinhThuyLuc(r);
            SoTinh sr = TrinhBayTs.Tao(r, kr, null);
            BuocTinh rq = null, rb = null;
            foreach (BuocTinh b in sr.Buoc) { if (b.Ten == "Lưu lượng bơm") rq = b; if (b.Ten == "Thể tích bể") rb = b; }
            k.Dung("P-TB SuaR4 Qbơm = max(…) + Q_ngoài", rq != null && rq.CongThuc.Contains(") + Q_ngoài") && rq.ThaySo.EndsWith(") + 10"), rq == null ? "" : rq.CongThuc + " | " + rq.ThaySo);
            k.Dung("P-TB SuaR4 bể thay t, Qbơm_trong, t_ng", rb != null && rb.CongThuc.Contains("Qbơm_trong") && rb.ThaySo.Contains("(60/60)·" + SoVn.Viet(kr.Qbom - 10, 4))
                && rb.ThaySo.EndsWith("·10") && !rb.ThaySo.Contains("NaN"), rb == null ? "" : rb.ThaySo);
            // Ω_max không có trong Bảng 1 TCVN 7336 ⇒ căn cứ phép kiểm = CC_OMEGA ở cả hai chế độ
            foreach (bool sua in new bool[] { false, true })
            {
                TsSoLieu o = CaMau.Mau(); o.Nhom = "Nhóm 2"; o.STt = 120; o.N = 8; o.SuaR4 = sua;
                PhepKiem po = null;
                foreach (PhepKiem p in TrinhBayTs.Tao(o, LoiTs.TinhThuyLuc(o), null).Kiem) if (p.GhiChu != null && p.GhiChu.StartsWith("Ω = Stt/n")) po = p;
                k.Dung("P-TB Ω căn cứ CHƯA CÓ NGUYÊN VĂN (SuaR4 = " + sua + ")", po != null && po.CanCu == LoiTs.CC_OMEGA, po == null ? "không có" : po.CanCu);
            }
        }
    }
}
