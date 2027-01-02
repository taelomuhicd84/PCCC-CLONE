// Phép tính 13 hút khói — lưu lượng, cỡ từng đoạn ống, tuyến bất lợi nhất, bảng cột áp, H, công suất. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class CotApHk
    {
        internal const double HE_SO_RE = 66.4;      // Re = 66,4·Dh·V với Dh mm, V m/s (bảng mẫu cột áp quạt)
        const int CANH_MIN = 200, BUOC = 50;        // mm, quy ước
        const double RONG_CAO_MAX = 4;              // quy ước
        const double DET_MIN = 2, DET_MAX = 3;      // rộng / cao của ống máy chọn: đề xuất, rút từ bộ bản vẽ mẫu (trị giữa 2,0), không phải quy chuẩn
        static readonly int[] NANG_CAO = { 600, 700 };                  // mm, quy ước: ống quá dẹt thì thử nâng cao lên các mức này
        static readonly int[] NANG_CAO_KHO = { 600, 700, 800, 1000, 1200, 1500 };   // mm, quy ước: kho, xưởng không có trần giả nên còn chỗ cho ống cao hơn
        const int MIENG_MOT_NAC = 2;                                    // cứ hai miệng đổi một nấc cỡ: đề xuất, rút từ bộ bản vẽ mẫu
        const double THANG_MAX = 45, CO_MIN = 5;    // độ, quy ước: dưới 45° là đi thẳng; dưới 5° không tính co
        const double H_BOI = 50;                    // Pa, quy ước
        const string MAU = "bảng mẫu cột áp quạt", QU = "quy ước plugin", TAM = "TẠM TÍNH, chờ catalogue", NHAP = "theo số nhập";

        /// Một cách đi từ miệng hút về quạt trong một kịch bản bật vùng.
        internal class UngVien { public double[] QMieng, Q; public int Nut, Mieng; public double Tong, Dai; public DongCotAp Xa; }

        static double So(KqHk kq, string ma) { return Hk.So(kq.Ts, ma); }
        static int Nguyen(KqHk kq, string ma) { return (int)Math.Ceiling(So(kq, ma) - 1e-9); }   // gõ 0,5 co vẫn là một co
        static string V(double x) { return SoVn.VietGon(x, 3); }
        static double VanToc(double q, double rong, double cao) { return q / 3600 / (rong * cao * 1e-6); }

        /// Cần kq.Tuyen không có Loi và kq.QQuat > 0. Ghi Nut.Q/Rong/Cao/So/BatLoi, Tuyen.SoXa, kq.Dong, AnToan, Tong, HCan, HChon, XaMax, Kw, bước tính, phép kiểm K7 tới K13, kq.Loi.
        public static void Tinh(KqHk kq)
        {
            List<UngVien> ds = XetTuyen(kq);
            if (kq.Loi.Count > 0) return;
            double max = 0;
            foreach (UngVien x in ds) max = Math.Max(max, x.Tong);
            UngVien u = null;   // hơn nhau tới 0,01 Pa coi như bằng: lấy đường dài hơn, rồi miệng ở nút đứng trước
            foreach (UngVien x in ds) if (x.Tong >= max - 0.01 && (u == null || x.Dai > u.Dai + 1e-6)) u = x;

            List<NutHk> nut = kq.Tuyen.Nut;
            foreach (NutHk x in nut) { x.So = 0; x.BatLoi = false; }
            int so = 0;
            for (int i = u.Nut; i >= 0; i = nut[i].Cha) { nut[i].So = ++so; nut[i].BatLoi = true; }
            kq.Tuyen.SoXa = ++so;
            foreach (NutHk x in nut) if (x.So == 0) x.So = ++so;

            kq.Dong = DungDong(kq, u);
            Cong(kq.Dong, out kq.AnToan, out kq.Tong);
            kq.HCan = kq.Tong;
            double hGo = So(kq, "HK_H");
            kq.HChon = double.IsNaN(hGo) ? Math.Ceiling(kq.HCan / H_BOI - 1e-9) * H_BOI : hGo;
            UngVien het = u;    // tuyến hết cột áp trước khi ống xả dài thêm: vùng khác có Q lớn hơn thì H của nó tăng nhanh hơn
            foreach (UngVien x in ds) if (x.QMieng != u.QMieng && XaDai(kq, x) < XaDai(kq, het)) het = x;
            kq.XaMax = Math.Max(0, XaDai(kq, het));
            kq.Kw = kq.QQuat * kq.HChon / (3.6e6 * So(kq, "HK_ETA"));
            GhiBuoc(kq, u, het);
            GhiKiem(kq, ds, hGo);
        }

        static double XaDai(KqHk kq, UngVien u) { return u.Xa.L + (kq.HChon - u.Tong) / (u.Xa.PaM * (1 + Hk.AN_TOAN)); }

        /// Lưu lượng từng kịch bản, cỡ từng đoạn, rồi tổng cột áp từ mọi miệng đang mở.
        internal static List<UngVien> XetTuyen(KqHk kq)
        {
            List<UngVien> ds = new List<UngVien>();
            List<double[]> kichBan = KichBan(kq);
            if (kq.Loi.Count > 0) return ds;
            List<NutHk> nut = kq.Tuyen.Nut;
            foreach (NutHk x in nut) x.Q = 0;
            foreach (double[] qm in kichBan)
            {
                double[] q = new double[nut.Count];
                for (int i = nut.Count - 1; i >= 0; i--)
                {
                    foreach (int z in nut[i].Mieng) q[i] += qm[z];
                    if (i > 0) q[nut[i].Cha] += q[i];
                    nut[i].Q = Math.Max(nut[i].Q, q[i]);
                }
                for (int i = 0; i < nut.Count; i++)
                    foreach (int z in nut[i].Mieng)
                    {
                        if (qm[z] <= 0) continue;
                        UngVien u = new UngVien();
                        u.QMieng = qm; u.Q = q; u.Nut = i; u.Mieng = z;
                        for (int x = i; x > 0; x = nut[x].Cha) u.Dai += nut[x].L;
                        ds.Add(u);
                    }
            }
            DatCo(kq);
            double anToan;
            foreach (UngVien u in ds)
            {
                List<DongCotAp> dong = DungDong(kq, u);
                Cong(dong, out anToan, out u.Tong);
                u.Xa = dong.Find(delegate(DongCotAp d) { return d.Loai == LoaiDong.Ong; });   // dòng ống đầu tiên là ống xả
            }
            return ds;
        }

        // Lưu lượng từng miệng, m³/h: "Cộng" một kịch bản; "Lớn nhất" mỗi vùng một kịch bản.
        static List<double[]> KichBan(KqHk kq)
        {
            List<MiengHk> mieng = kq.Tuyen.Mieng;
            List<double[]> kb = new List<double[]>();
            if (mieng.Count == 0) { kq.Loi.Add("Tuyến chưa có miệng hút."); return kb; }
            if (kq.Vung.Count == 0) { kb.Add(mieng.ConvertAll(delegate(MiengHk m) { return kq.QQuat / mieng.Count; }).ToArray()); return kb; }
            bool cong = Hk.Chon(kq.Ts, "HK_GOP") != 1;
            if (cong) kb.Add(new double[mieng.Count]);
            for (int v = 0; v < kq.Vung.Count; v++)
            {
                int n = SoMieng(kq, v);
                if (n == 0) { kq.Loi.Add("Vùng " + kq.Vung[v].Ten() + " chưa có miệng hút."); continue; }
                if (!cong) kb.Add(new double[mieng.Count]);
                for (int z = 0; z < mieng.Count; z++)
                    if (mieng[z].Vung == v) kb[kb.Count - 1][z] = kq.Vung[v].Q * kq.QQuat / kq.QKhoi() / n;
            }
            return kb;
        }
        static int SoMieng(KqHk kq, int vung) { return kq.Tuyen.Mieng.FindAll(delegate(MiengHk m) { return m.Vung == vung; }).Count; }

        // Cỡ từ lá về quạt: nhãn sửa tay > một cỡ cho cả tuyến > máy chọn, không nhỏ hơn cỡ các đoạn đổ vào.
        static void DatCo(KqHk kq)
        {
            List<NutHk> nut = kq.Tuyen.Nut;
            int rongCo, caoCo;
            bool motCo = Hk.DocCo(Hk.Chu(kq.Ts, "HK_CO"), out rongCo, out caoCo);
            double qMax = nut.Count > 1 ? nut.Skip(1).Max(x => x.Q) : kq.QQuat;
            int cao0 = Nguyen(kq, "HK_CAO"), caoMax = motCo ? cao0 : CaoMax(kq.Ts, qMax, kq.Vung), caoHe = CaoDet(qMax, So(kq, "HK_V"), caoMax);
            if (caoHe > cao0) kq.Tuyen.LuuY.Add("ống cao " + cao0 + " mm thì rộng quá " + V(RONG_CAO_MAX) + " lần cao, máy nâng cao ống lên " + caoHe + " mm: máy không đọc được chiều cao trần, soát khoảng trống " + (LaKho(kq.Vung) ? "dưới dầm mái, đường cầu trục" : "trên trần") + ", không đủ thì gõ ô Cao ống lớn nhất");
            double[] q = QTheoNac(kq.Tuyen);
            for (int i = nut.Count - 1; i >= 0; i--)
            {
                NutHk x = nut[i];
                if (x.CoTay && i > 0) continue;
                List<int> con = kq.Tuyen.Con(i);
                bool theoOng = i == 0 && con.Count == 1 && x.Mieng.Count == 0;  // ống xả theo đoạn vào quạt, kể cả cỡ sửa tay ở nhãn
                if (i == 0 && kq.Tuyen.Truc && !motCo) { ChonTruc(kq.QQuat, So(kq, "HK_V"), out x.Rong, out x.Cao); continue; }
                if (motCo && !theoOng) { x.Rong = rongCo; x.Cao = caoCo; continue; }
                int rong = 0, cao = 0;
                foreach (int c in con) { rong = Math.Max(rong, nut[c].Rong); cao = Math.Max(cao, nut[c].Cao); }
                if (!theoOng) ChonDet(i == 0 ? kq.QQuat : q[i], So(kq, "HK_V"), caoHe, rong, cao, out rong, out cao);
                x.Rong = rong; x.Cao = cao;
            }
        }

        /// Lưu lượng để chọn cỡ từng đoạn: trên một dãy không rẽ nhánh, MIENG_MOT_NAC miệng liền nhau chung một nấc, lấy lưu lượng lớn nhất trong nấc.
        static double[] QTheoNac(TuyenHk t)
        {
            int n = t.Nut.Count; int[] day = new int[n], dem = new int[n], vung = new int[n]; double[] q = new double[n];
            Dictionary<long, double> lon = new Dictionary<long, double>();
            Func<int, long> nac = i => (long)day[i] * n + (Math.Max(dem[i], 1) - 1) / MIENG_MOT_NAC;
            for (int i = n - 1; i > 0; i--)
            {
                List<int> con = t.Con(i); bool co = t.Nut[i].Mieng.Count > 0; int c = con.Count == 1 ? con[0] : -1;
                vung[i] = co ? t.Mieng[t.Nut[i].Mieng[0]].Vung : c >= 0 ? vung[c] : -1;
                if (c >= 0 && vung[i] != vung[c]) c = -1;               // sang miệng của vùng khác thì lưu lượng một miệng đổi hẳn: nấc mới
                day[i] = c >= 0 ? day[c] : i; dem[i] = (c >= 0 ? dem[c] : 0) + (co ? 1 : 0);
                double x; lon.TryGetValue(nac(i), out x);
                lon[nac(i)] = Math.Max(x, t.Nut[i].Q);
            }
            for (int i = 1; i < n; i++) q[i] = lon[nac(i)];
            return q;
        }

        /// Trục đứng không bị trần giới hạn: gần vuông, rộng ≥ cao, bước 50 mm.
        internal static void ChonTruc(double q, double vMax, out int rong, out int cao)
        {
            cao = Math.Max(CANH_MIN, (int)(Math.Sqrt(q / 3600 / vMax) * 1000 / BUOC + 1e-9) * BUOC);
            rong = Math.Max(cao, Rong(q, vMax, cao));
        }

        /// Mọi vùng của hệ là kho, xưởng: PhanLoaiHk.DatO đã đặt sẵn số m² một miệng cho các vùng đó.
        static bool LaKho(List<VungHk> vung)
        {
            return vung.Count > 0 && vung.TrueForAll(delegate(VungHk v) { ThamSo am = v.Ts.Find(x => x.Ma == "HK_VAM"); return am != null && am.GiaTriMacDinh.Length > 0; });
        }

        /// Trần của cao ống: ô Cao ống lớn nhất; chưa gõ mà ống rộng quá RONG_CAO_MAX lần cao thì nâng theo NANG_CAO, kho và xưởng theo NANG_CAO_KHO.
        internal static int CaoMax(List<ThamSo> ts, double q, List<VungHk> vung)
        {
            int cao = (int)Math.Ceiling(Hk.So(ts, "HK_CAO") - 1e-9);
            if (Hk.Tam(ts, "HK_CAO")) foreach (int c in LaKho(vung) ? NANG_CAO_KHO : NANG_CAO) if (c > cao && Rong(q, Hk.So(ts, "HK_V"), cao) > RONG_CAO_MAX * cao) cao = c;
            return cao;
        }

        /// Cao chung của cả tuyến, theo lưu lượng q của đoạn lớn nhất: thấp nhất mà đoạn đó không rộng quá DET_MAX lần cao, không quá caoMax.
        public static int CaoDet(double q, double vMax, int caoMax)
        {
            int cao = CANH_MIN;
            while (cao + BUOC <= caoMax && Rong(q, vMax, cao) > DET_MAX * cao) cao += BUOC;
            return cao;
        }

        /// Giữ cao của tuyến, chỉ đổi rộng; rộng từ DET_MIN lần cao, không nhỏ hơn rongMin, caoMin.
        public static void ChonDet(double q, double vMax, int caoHe, int rongMin, int caoMin, out int rong, out int cao)
        {
            cao = Math.Max(caoHe, caoMin);
            rong = Math.Max(rongMin, Math.Max((int)(DET_MIN * caoHe), Rong(q, vMax, cao)));
        }

        static int Rong(double q, double vMax, int cao) { return (int)Math.Ceiling(q / (3600 * vMax * cao / 1000) * 1000 / BUOC - 1e-9) * BUOC; }

        /// Cỡ miệng, ống tăng áp (phép 14): cao lớn nhất mà rộng ≥ cao, bước 50 mm, cạnh nhỏ nhất 200 mm; không nhỏ hơn rongMin, caoMin.
        public static void ChonCo(double q, double vMax, int caoMax, int rongMin, int caoMin, out int rong, out int cao)
        {
            int rMin = Math.Max(CANH_MIN, rongMin), cMin = Math.Max(CANH_MIN, caoMin);
            for (cao = Math.Max(caoMax, cMin); ; cao = Math.Max(cMin, cao - BUOC))
            {
                rong = Math.Max(rMin, Rong(q, vMax, cao));
                if (rong >= cao) return;
                if (cao == cMin) { rong = cao; return; }
            }
        }

        static DongCotAp Them(List<DongCotAp> ds, LoaiDong loai, string ten, string ghi, bool tam, int soLuong)
        {
            DongCotAp d = new DongCotAp();
            d.Loai = loai; d.Ten = ten; d.GhiChu = ghi; d.Tam = tam; d.SoLuong = soLuong;
            ds.Add(d);
            return d;
        }
        static DongCotAp PhuKien(List<DongCotAp> ds, string ten, double co, int theo, string ghi)
        {
            DongCotAp d = Them(ds, LoaiDong.PhuKien, ten, ghi, false, 1);
            d.Co = co; d.Theo = theo;
            return d;
        }

        /// Mọi dòng của bảng cột áp cho một tuyến; tên dòng lấy số nút hiện có (lúc còn xét tuyến thì chưa đánh số).
        static List<DongCotAp> DungDong(KqHk kq, UngVien u)
        {
            TuyenHk t = kq.Tuyen; List<NutHk> nut = t.Nut;
            List<DongCotAp> ds = new List<DongCotAp>();
            string ghi;
            MiengHk m = t.Mieng[u.Mieng];
            bool tam = Hk.Tam(kq.Ts, "HK_DPM");
            DongCotAp d = Them(ds, LoaiDong.Mieng, "Miệng hút + OBD (nút " + nut[u.Nut].So + ")", tam ? TAM : NHAP, tam, 1);
            d.Rong = m.Rong; d.Cao = m.Cao; d.T = So(kq, "HK_DPM");
            if (Nguyen(kq, "HK_NVAN") > 0)
            {
                tam = Hk.Tam(kq.Ts, "HK_DPV");
                d = Them(ds, LoaiDong.Van, "Van chặn lửa MFD", tam ? TAM : NHAP, tam, Nguyen(kq, "HK_NVAN"));
                NutHk v = nut[t.Truc && nut.Count > 1 ? t.Con(0)[0] : 0]; // van nằm ở ống ngang sát trục, không theo cỡ trục
                d.Rong = v.Rong; d.Cao = v.Cao; d.T = So(kq, "HK_DPV");
            }

            List<int> duong = new List<int>();   // từ miệng về quạt
            for (int x = u.Nut; x >= 0; x = nut[x].Cha) duong.Add(x);
            int[] dong = new int[nut.Count];     // chỉ số dòng ống của từng nút trên tuyến
            for (int k = duong.Count - 1; k >= 0; k--)
            {
                int x = duong[k];
                dong[x] = ds.Count;
                double l = x == 0 ? Hk.Tron2(So(kq, "HK_LX")) : nut[x].L;
                tam = x == 0 && l > 0 && Hk.Tam(kq.Ts, "HK_LX");
                d = Them(ds, LoaiDong.Ong, (x == 0 ? "Ống xả, đoạn " : "Ống thẳng, đoạn ") + t.Doan(x),
                    x > 0 ? "Theo CT 19" + (nut[x].CoTay ? ", cỡ sửa tay" : "") : tam ? "TẠM " + V(l) + " m, chờ số thật" : Hk.Tam(kq.Ts, "HK_LX") ? "Xả thẳng qua tường, không có ống ngoài mặt bằng" : NHAP, tam, 1);
                d.Rong = nut[x].Rong; d.Cao = nut[x].Cao; d.L = l; d.Q = u.Q[x]; d.Nham = So(kq, "HK_NHAM");
            }

            if (u.Nut > 0)
            {
                double am = m.Rong > 0 && m.Cao > 0 ? Math.Min(1, (double)m.Rong * m.Cao / DienTich(nut[u.Nut])) : 1;
                double c = BangCoHk.HopLuuRe(u.QMieng[u.Mieng] / u.Q[u.Nut], am, out ghi);
                PhuKien(ds, "Khí rẽ vào đầu ống (nút " + nut[u.Nut].So + ")", c, dong[u.Nut], ghi);
            }
            Dictionary<string, DongCotAp> daCo = new Dictionary<string, DongCotAp>();   // co giống nhau gộp một dòng
            for (int k = 0; k + 2 < duong.Count; k++)
            {
                int x = duong[k], j = duong[k + 1];
                string tai = " (nút " + nut[j].So + ")";
                double goc = t.GocRe(x), qNhap = u.Q[j] - u.Q[x];
                List<int> khac = t.Con(j).FindAll(delegate(int y) { return y != x; });
                // hai nhánh cùng góc thì không nhánh nào là thẳng: kết quả không phụ thuộc thứ tự vẽ
                bool thang = khac.Count == 0 || goc < THANG_MAX && khac.TrueForAll(delegate(int y) { return t.GocRe(y) > goc + 1e-6; });
                if (!thang)
                {
                    double ab = DienTich(nut[x]) / DienTich(nut[j]), qb = u.Q[x] / u.Q[j];
                    // ER5-4 chỉ đúng cho hai nhánh như nhau, mỗi bên nửa dòng
                    bool en = Hk.Chon(kq.Ts, "HK_CHAC") == 1 && khac.Count == 1 && nut[j].Mieng.Count == 0 && Math.Abs(t.GocRe(khac[0]) - goc) < 1 && DienTich(nut[khac[0]]) == DienTich(nut[x]) && Math.Abs(qb - 0.5) < 0.02;
                    double c = en ? BangCoHk.NhapDuoiEn(ab, out ghi) : BangCoHk.NhapRe(qb, ab, out ghi);
                    PhuKien(ds, (en ? "Nhánh rẽ, chạc đuôi én" : "Nhánh rẽ nhập ống chính") + tai, c, dong[x], ghi + (en ? "" : ", gần đúng"));
                    continue;
                }
                if (goc >= CO_MIN)
                {
                    double rW = So(kq, "HK_R"), hW = (double)nut[x].Cao / nut[x].Rong;
                    int canh = Math.Abs(goc - 90) < 0.5 ? Hk.Chon(kq.Ts, "HK_CANH") : 0;   // bảng cánh hướng chỉ có góc 90°
                    double c = rW > 0 ? BangCoHk.CoCong(rW, hW, goc, out ghi) : canh > 0 ? BangCoHk.CoVuong(canh, hW, out ghi) : BangCoHk.CoVat(goc, hW, out ghi);
                    string ten = (rW > 0 ? "Co cong " : "Co vát ") + SoVn.Viet(goc, 0) + "°";
                    string khoa = ten + "|" + nut[x].Rong + "|" + nut[x].Cao + "|" + SoVn.Inv(u.Q[x], 6) + "|" + c;
                    if (daCo.TryGetValue(khoa, out d)) { d.SoLuong++; d.Ten = d.Ten.Replace(" và ", ", ").TrimEnd(')') + " và " + nut[j].So + ")"; }
                    else daCo[khoa] = PhuKien(ds, ten + tai, c, dong[x], ghi);
                }
                if (nut[x].Rong != nut[j].Rong || nut[x].Cao != nut[j].Cao)
                {
                    double c = BangCoHk.DoiCo(DienTich(nut[x]), DienTich(nut[j]), out ghi, nut[x].Rong == nut[j].Rong || nut[x].Cao == nut[j].Cao);
                    PhuKien(ds, "Đổi cỡ " + Hk.VietCo(nut[x].Rong, nut[x].Cao) + " → " + Hk.VietCo(nut[j].Rong, nut[j].Cao) + tai, c, dong[x], ghi);
                }
                if (qNhap > 1e-6)
                {
                    bool ong = khac.Exists(delegate(int y) { return u.Q[y] > 0; });
                    double c = ong ? BangCoHk.NhapThang(u.Q[x] / u.Q[j], out ghi) : BangCoHk.HopLuuThang(qNhap / u.Q[j], out ghi);
                    PhuKien(ds, (ong ? "Hợp lưu nhánh" : "Hợp lưu tại miệng hút") + tai, c, dong[j], ghi);
                }
            }

            int xa = dong[0], rong = nut[0].Rong, cao = nut[0].Cao;
            string quat = " (nút " + nut[0].So + ")";
            double coQuat = So(kq, "HK_D"), h;
            tam = Hk.Tam(kq.Ts, "HK_D");
            h = BangCoHk.ConVao(rong, cao, u.Q[0], coQuat, out ghi);
            PhuKien(ds, "Côn vào quạt" + quat, h, xa, ghi + (tam ? ", TẠM" : "")).Tam = tam;
            h = BangCoHk.ConRa(rong, cao, coQuat, out ghi);
            PhuKien(ds, "Côn ra quạt" + quat, h, xa, ghi + (tam ? ", TẠM" : "")).Tam = tam;
            if (Nguyen(kq, "HK_NCX") > 0)
            {
                tam = Hk.Tam(kq.Ts, "HK_NCX");
                double rX = So(kq, "HK_RX"), hX = (double)rong / cao;
                h = rX > 0 ? BangCoHk.CoCong(rX, hX, 90, out ghi) : BangCoHk.CoVuong(Hk.Chon(kq.Ts, "HK_CANH"), hX, out ghi);
                d = PhuKien(ds, (rX > 0 ? "Co cong" : "Co vát") + " 90° đứng trên ống xả", h, xa, ghi + (tam ? ", TẠM" : ""));
                d.SoLuong = Nguyen(kq, "HK_NCX"); d.Tam = tam;
            }
            ThemPhuKien(ds, Hk.Chu(kq.Ts, "HK_PK"), rong, cao, u.Q[0], xa);
            double louver = So(kq, "HK_DPL");
            tam = Hk.Tam(kq.Ts, "HK_CX");
            h = Hk.Tron2(So(kq, "HK_CX"));
            PhuKien(ds, "Xả ra trời (nút " + t.SoXa + ")", h, xa, tam ? "TẠM TÍNH" + (louver > 0 ? "" : ", chưa kể louver") : h == 1 ? "ASHRAE 2-1" : NHAP).Tam = tam;
            if (louver > 0)
            {
                d = Them(ds, LoaiDong.Van, "Louver, tiêu âm", NHAP, false, 1);
                d.Rong = rong; d.Cao = cao; d.T = louver;
            }
            return ds;
        }
        /// Phụ kiện người dùng khai ở ô "Phụ kiện thêm", theo áp động ống dòng thứ theo. Chữ sai đã bị phép kiểm của ô chặn trước.
        internal static void ThemPhuKien(List<DongCotAp> ds, string chu, int rong, int cao, double q, int theo)
        {
            string loi;
            foreach (DongCotAp d in BangCoHk.PhuKienThem(chu, (double)cao / rong, HE_SO_RE * 2.0 * rong * cao / (rong + cao) * VanToc(q, rong, cao), out loi)) { d.Theo = theo; ds.Add(d); }
        }
        static double DienTich(NutHk x) { return (double)x.Rong * x.Cao; }

        /// Cột tính của từng dòng, an toàn, tổng (y công thức Excel mẫu).
        public static void Cong(List<DongCotAp> ds, out double anToan, out double tong)
        {
            foreach (DongCotAp d in ds)
            {
                if (d.Loai != LoaiDong.Ong) continue;
                d.V = VanToc(d.Q, d.Rong, d.Cao);
                d.Dh = 4 * d.A / d.P;
                d.Re = HE_SO_RE * d.Dh * d.V;
                d.F1 = 0.11 * Math.Pow(d.Nham / d.Dh + 68 / d.Re, 0.25);
                d.F = d.F1 >= 0.018 ? d.F1 : 0.85 * d.F1 + 0.0028;
                d.Pv = Hk.RO_KHI * d.V * d.V / 2;
                d.PaM = 1000 * d.F / d.Dh * d.Pv;
                d.U = d.PaM * d.L * d.SoLuong;
            }
            double cong = 0;
            foreach (DongCotAp d in ds)
            {
                if (d.Loai == LoaiDong.PhuKien)
                {
                    DongCotAp o = ds[d.Theo];
                    d.Rong = o.Rong; d.Cao = o.Cao; d.Q = o.Q; d.V = o.V; d.Pv = o.Pv;
                    d.T = d.Co * d.Pv;
                }
                if (d.Loai != LoaiDong.Ong) d.U = d.T * d.SoLuong;
                cong += d.U;
            }
            anToan = Hk.AN_TOAN * cong;
            tong = cong + anToan;
        }

        static void GhiBuoc(KqHk kq, UngVien u, UngVien het)
        {
            const string N = "Cột áp quạt";
            SoTinh so = kq.So;
            NutHk dau = kq.Tuyen.Nut[u.Nut];
            double q = u.QMieng[u.Mieng];
            int soMieng = kq.Vung.Count == 0 ? kq.Tuyen.Mieng.Count : SoMieng(kq, kq.Tuyen.Mieng[u.Mieng].Vung);
            so.ThemBuoc(N, "Lưu lượng miệng hút bất lợi nhất (nút 1)", kq.Vung.Count == 0 ? "q = Q / số miệng" : "q = Q vùng / số miệng của vùng", "Q: lưu lượng quạt đang dùng, chia theo tỉ lệ Q tính của từng vùng, m³/h",
                SoVn.Viet(q * soMieng, 1) + " / " + soMieng, SoVn.Viet(q, 1), "m³/h", QU);

            DongCotAp o = kq.Dong.FindLast(delegate(DongCotAp d) { return d.Loai == LoaiDong.Ong; });   // đoạn ngay sau miệng bất lợi
            double qn = QTheoNac(kq.Tuyen)[u.Nut];
            if (!dau.CoTay && Hk.Chu(kq.Ts, "HK_CO").Length == 0)
                so.ThemBuoc(N, "Cỡ ống, đoạn " + kq.Tuyen.Doan(u.Nut), "rộng ≥ Q nấc / (3.600·V·cao) và rộng ≥ " + V(DET_MIN) + "·cao", "Q nấc: " + MIENG_MOT_NAC + " miệng liền nhau chung một cỡ, lấy lưu lượng lớn nhất trong nấc; V: vận tốc lớn nhất trong ống, m/s; làm tròn lên 50 mm, cạnh nhỏ nhất 200 mm, không nhỏ hơn cỡ đoạn đổ vào",
                    SoVn.Viet(qn, 1) + " / (3.600·" + V(So(kq, "HK_V")) + "·" + V(o.Cao / 1000.0) + ") = " + SoVn.Viet(qn / (3600 * So(kq, "HK_V") * o.Cao / 1000) * 1000, 0) + " mm; " + V(DET_MIN) + "·" + o.Cao + " = " + V(DET_MIN * o.Cao) + " mm", Hk.VietCo(o.Rong, o.Cao), "mm", QU);
            so.ThemBuoc(N, "Vận tốc, đoạn " + kq.Tuyen.Doan(u.Nut), "V = Q / (3.600·A)", "A: tiết diện ống, m²", SoVn.Viet(o.Q, 1) + " / (3.600·" + SoVn.VietGon(o.A * 1e-6, 4) + ")", SoVn.Viet(o.V, 3), "m/s", MAU);
            so.ThemBuoc(N, "Đường kính tương đương, số Reynolds", "Dh = 4A / P; Re = 66,4·Dh·V", "A: mm²; P: chu vi trong, mm", "4·" + V(o.A) + " / " + V(o.P) + "; 66,4·" + V(o.Dh) + "·" + SoVn.Viet(o.V, 3),
                "Dh = " + SoVn.Viet(o.Dh, 1) + " mm; Re = " + SoVn.Viet(o.Re, 0), "", MAU);
            so.ThemBuoc(N, "Hệ số ma sát", "f' = 0,11·(ε/Dh + 68/Re)^0,25; f = f' khi f' ≥ 0,018, nhỏ hơn thì f = 0,85·f' + 0,0028", "ε: độ nhám, mm",
                "0,11·(" + V(o.Nham) + "/" + SoVn.Viet(o.Dh, 1) + " + 68/" + SoVn.Viet(o.Re, 0) + ")^0,25 = " + SoVn.Viet(o.F1, 5), SoVn.Viet(o.F, 5), "", MAU + ", công thức 21");
            so.ThemBuoc(N, "Tổn thất ma sát, đoạn " + kq.Tuyen.Doan(u.Nut), "ΔP = 1.000·f·L·ρ·V² / (2·Dh)", "ρ = " + V(Hk.RO_KHI) + " kg/m³; L: m",
                "1.000·" + SoVn.Viet(o.F, 5) + "·" + SoVn.Viet(o.L, 2) + "·" + V(Hk.RO_KHI) + "·" + SoVn.Viet(o.V, 3) + "² / (2·" + SoVn.Viet(o.Dh, 1) + ")", SoVn.Viet(o.U, 2), "Pa", MAU + ", công thức 19");
            DongCotAp p = kq.Dong.Find(delegate(DongCotAp d) { return d.Loai == LoaiDong.PhuKien; });
            so.ThemBuoc(N, "Tổn thất phụ kiện, " + p.Ten, "ΔP = Co·ρ·V²/2·n", "Co: hệ số tổn thất cục bộ; n: số cái", V(p.Co) + "·" + SoVn.Viet(p.Pv, 3) + (p.SoLuong > 1 ? "·" + p.SoLuong : ""), SoVn.Viet(p.U, 2), "Pa", p.GhiChu);

            double thietBi = 0, ong = 0, phu = 0;
            foreach (DongCotAp d in kq.Dong) if (d.Loai == LoaiDong.Ong) ong += d.U; else if (d.Loai == LoaiDong.PhuKien) phu += d.U; else thietBi += d.U;
            so.ThemBuoc(N, "Tổng tổn thất tuyến bất lợi nhất", "ΣΔP = thiết bị + ống + phụ kiện", "từng dòng xem bảng cột áp", SoVn.Viet(thietBi, 2) + " + " + SoVn.Viet(ong, 2) + " + " + SoVn.Viet(phu, 2), SoVn.Viet(kq.Tong - kq.AnToan, 2), "Pa", MAU);
            so.ThemBuoc(N, "Cột áp cần", "H = ΣΔP + " + V(Hk.AN_TOAN * 100) + " %", "", SoVn.Viet(kq.Tong - kq.AnToan, 2) + " + " + SoVn.Viet(kq.AnToan, 2), SoVn.Viet(kq.HCan, 2), "Pa", MAU);
            so.ThemBuoc(N, "Ống xả dài nhất với cột áp đang chọn", "L = L xả + (H chọn − H cần) / (R·" + V(1 + Hk.AN_TOAN) + ")", "R: tổn thất ma sát 1 m ống xả, Pa/m" + (het == u ? "" : "; H cần, R tính khi chỉ hút vùng " + kq.Vung[kq.Tuyen.Mieng[het.Mieng].Vung].Ten()),
                V(het.Xa.L) + " + (" + V(kq.HChon) + " − " + SoVn.Viet(het.Tong, 2) + ") / (" + SoVn.Viet(het.Xa.PaM, 3) + "·" + V(1 + Hk.AN_TOAN) + ")", SoVn.Viet(kq.XaIn(), 1), "m", "số co giữ nguyên; làm tròn xuống");
            so.ThemBuoc(N, "Công suất động cơ (tham khảo)", "N = Q·H / (3,6·10⁶·η)", "η: hiệu suất chung", V(kq.QQuat) + "·" + V(kq.HChon) + " / (3,6·10⁶·" + V(So(kq, "HK_ETA")) + ")", SoVn.Viet(kq.Kw, 2), "kW", QU);
        }

        static void GhiKiem(KqHk kq, List<UngVien> ds, double hGo)
        {
            const string D = "QCVN 06 phụ lục D, ";
            TuyenHk t = kq.Tuyen; List<NutHk> nut = t.Nut; SoTinh so = kq.So;
            double aMax = HangSo.So(PhienHutKhoi.DU_LIEU, "mieng_dien_tich_max");
            for (int v = 0; v < kq.Vung.Count; v++)
            {
                if (kq.Vung[v].HanhLang()) { KiemHanhLang(kq, v); continue; }
                double a = kq.Vung[v].A / SoMieng(kq, v);
                so.ThemKiem("Diện tích một miệng hút — " + kq.Vung[v].Ten(), "A vùng / số miệng ≤ " + V(aMax) + " m²", SoVn.VietGon(a, 1) + " m²", a <= aMax + 1e-9, true, D + "D.7");
            }

            int nhanh = 0, det = 0;
            List<string> nho = new List<string>();
            bool coTay = false;
            for (int i = 0; i < nut.Count; i++)
            {
                if (VanToc(nut[i].Q, nut[i].Rong, nut[i].Cao) > VanToc(nut[nhanh].Q, nut[nhanh].Rong, nut[nhanh].Cao) + 1e-9) nhanh = i;
                if ((double)nut[i].Rong / nut[i].Cao > (double)nut[det].Rong / nut[det].Cao + 1e-9) det = i;
                coTay |= nut[i].CoTay;
                if (i > 0 && DienTich(nut[nut[i].Cha]) < DienTich(nut[i])) nho.Add(t.Doan(nut[i].Cha));
            }
            double vOng = VanToc(nut[nhanh].Q, nut[nhanh].Rong, nut[nhanh].Cao), vMax = So(kq, "HK_V");
            so.ThemKiem("Vận tốc trong ống", "V ≤ " + V(vMax) + " m/s", SoVn.Viet(vOng, 2) + " m/s, đoạn " + t.Doan(nhanh), vOng <= vMax + 1e-6, true, QU);

            UngVien x = null;   // miệng rõ cỡ có vận tốc lớn nhất
            foreach (UngVien u in ds) if (VMieng(t, u) > (x == null ? 0 : VMieng(t, x))) x = u;
            if (x != null)
            {
                double vm = So(kq, "HK_VM");
                PhepKiem p = so.ThemKiem("Vận tốc qua miệng hút", "V ≤ " + V(vm) + " m/s", SoVn.Viet(VMieng(t, x), 2) + " m/s, nút " + nut[x.Nut].So, VMieng(t, x) <= vm + 1e-6, true, QU);
                if (p.Muc != MucDat.Dat) p.GhiChu = "Tăng cỡ hoặc số miệng.";
            }
            double tiSo = (double)nut[det].Rong / nut[det].Cao;
            PhepKiem k = so.ThemKiem("Tỉ lệ cạnh ống", "rộng / cao ≤ " + V(RONG_CAO_MAX), SoVn.VietGon(tiSo, 2) + ", đoạn " + t.Doan(det), tiSo <= RONG_CAO_MAX + 1e-9, true, QU);
            if (k.Muc != MucDat.Dat) k.GhiChu = "Hai cách: tăng ô Cao ống lớn nhất, hoặc tách thêm quạt (chia vùng thành nhiều hệ).";
            if (coTay)
                so.ThemKiem("Cỡ ống về phía quạt", "không nhỏ lại", nho.Count == 0 ? "không nhỏ lại" : "nhỏ lại ở đoạn " + string.Join(", ", nho.ToArray()), nho.Count == 0, true, QU);
            int vao = t.Con(0).Count;
            k = so.ThemKiem("Ống vào quạt", "một ống", vao + " ống", vao < 2, true, QU);
            if (k.Muc != MucDat.Dat) k.GhiChu = "Chưa kể tổn thất hộp góp.";

            bool chua = double.IsNaN(hGo);
            string can = SoVn.Viet(Math.Ceiling(kq.HCan * 10 - 1e-6) / 10, 1);   // làm tròn lên: gõ đúng số này là đạt
            k = so.ThemKiem("Cột áp quạt", "H chọn ≥ H cần = " + can + " Pa", chua ? "chưa chọn quạt: cần ≥ " + can + " Pa, gợi ý " + V(kq.HChon) + " Pa" : V(hGo) + " Pa", hGo >= kq.HCan - 1e-6, false, MAU);
            if (chua) k.Muc = MucDat.ThongTin;
        }
        // D.7 là điều của gian phòng; hành lang kiểm theo chiều dài.
        static void KiemHanhLang(KqHk kq, int v)
        {
            string khoa, ten = kq.Vung[v].Ten();
            double dai = DungTuyenHk.DaiHanhLang(kq.Vung[v], out khoa), mot = dai / SoMieng(kq, v), max = HangSo.So(PhienHutKhoi.DU_LIEU, khoa), doan = HangSo.So(PhienHutKhoi.DU_LIEU, "hl_doan_max");
            PhepKiem k = kq.So.ThemKiem("Chiều dài hành lang một miệng hút — " + ten, "L / số miệng ≤ " + V(max) + " m (" + (khoa == "hl_mieng_vong" ? "vòng khép kín" : khoa == "hl_mieng_gap" ? "gấp khúc" : "thẳng") + ")", SoVn.VietGon(mot, 1) + " m", mot <= max + 1e-6, true, "QCVN 06 phụ lục D, D.6");
            if (k.Muc != MucDat.Dat) k.GhiChu = "Cần ít nhất " + Math.Ceiling(dai / max - 1e-6) + " miệng hút.";
            k = kq.So.ThemKiem("Chiều dài đoạn hành lang — " + ten, "L ≤ " + V(doan) + " m", SoVn.VietGon(dai, 1) + " m", dai <= doan + 1e-6, true, "QCVN 06 phụ lục D, D.4 a");
            if (k.Muc != MucDat.Dat) k.GhiChu = "Tính lưu lượng cho từng đoạn không quá " + V(doan) + " m.";
        }
        static double VMieng(TuyenHk t, UngVien u)
        {
            MiengHk m = t.Mieng[u.Mieng];
            return m.Rong > 0 && m.Cao > 0 ? VanToc(u.QMieng[u.Mieng], m.Rong, m.Cao) : 0;
        }
    }
}
