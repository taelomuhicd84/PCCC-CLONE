// Thu10_CaMau.cs — số liệu ca mẫu dùng chung cho Thu10_LoiTs và Thu10_MangOng (khảo sát F mục 2.1).
// MAU = Excel mẫu 8 hàng (04_BACKEND/shared/test/thuy_luc.test.ts:5–12); GOC = kho nhóm 5 (chon_so_dau.test.ts:4–10);
// KHO LẠNH PCCC-18 (thuy_luc.test.ts:28–34). Mỗi lần gọi trả bản MỚI (test sửa thoải mái).
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public static class CaMau
    {
        static TsDoan D(int dn, double l) { TsDoan d = new TsDoan(); d.Dn = dn; d.L = l; return d; }
        static TsDoan D(int dn, double l, bool ca) { TsDoan d = D(dn, l); d.Ca = ca; return d; }
        static TsDoan Dk(int dn, double l, double kt) { TsDoan d = D(dn, l); d.Kt = kt; return d; }

        public static TsSoLieu Mau()
        {
            TsSoLieu s = new TsSoLieu();
            s.KGpm = 8; s.Q1 = 2.88; s.QMin = 60; s.Z = 0.15; s.DoiXungChu = "Không đối xứng với nhánh phải";
            s.NhanhTrai = new List<TsDoan> { D(32, 3), D(40, 2.5), D(40, 1.2) };
            s.NhanhPhai = new List<TsDoan> { D(32, 2.4), D(40, 2), D(40, 1) };
            s.OngChinh = new List<TsDoan> { D(125, 3.55), D(125, 4), D(125, 3), D(125, 3), D(100, 3), D(100, 2.5), D(100, 0.75) };
            TsHong h = new TsHong();
            h.SoTia = 2; h.QTia = 2.6; h.PLang = 0.21; h.LVoi = 40; h.Kp = 0.012; h.L1 = 4.2; h.A1 = 0.01108; h.L2 = 20; h.A2 = 8.623e-5; // A1 = Bảng B.1 DN50 (mẫu cũ 0,001108 gõ thiếu số 0 — người dùng chốt 18/12)
            s.Hong = h;
            s.Vong = new List<TsDoan> { D(125, 85), D(125, 44.3), D(125, 34), D(125, 4, true) };
            return s;
        }

        public static TsSoLieu Goc()
        {
            TsSoLieu s = new TsSoLieu();
            s.Nhom = "Nhóm 5"; s.S = 90; s.IMin = 0.16; s.N = 10; s.KGpm = 8; s.Q1 = 1.44; s.QMin = 30; s.Z = 0.08;
            s.NhanhTrai = new List<TsDoan> { D(25, 3), D(32, 3), D(32, 3), D(32, 2.43) };
            s.NhanhPhai = new List<TsDoan> { D(25, 3), D(25, 0.57) };
            s.OngChinh = new List<TsDoan> { D(125, 3) };
            s.Vong = new List<TsDoan> { D(125, 77.2), D(125, 91, true) };
            return s;
        }

        public static TsSoLieu KhoLanh()
        {
            TsSoLieu s = new TsSoLieu();
            s.K = 12.752; s.Q1 = 5.84; s.QMin = 58.45; s.Z = 0.067; s.PH = -0.04; s.DoiXung = false;
            s.NhanhTrai = new List<TsDoan> { Dk(40, 3, 28.7), Dk(50, 3, 110), Dk(50, 1.5, 110) };
            s.NhanhPhai = new List<TsDoan> { Dk(40, 3, 28.7), Dk(50, 1.5, 110) };
            s.OngChinh = new List<TsDoan> { Dk(125, 3, 13190) };
            s.Vong = new List<TsDoan>();
            double[] l = { 65.25, 26.3, 15, 5.8, 7, 4.15, 4.1 };
            foreach (double x in l) s.Vong.Add(Dk(125, x, 13190));
            return s;
        }
    }
}
