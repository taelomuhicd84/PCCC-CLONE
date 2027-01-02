// Phép tính 14 tăng áp – bù khí — trục đứng, nhánh, miệng cấp, quạt. File THUẦN. C# 5.
// Ma sát, áp động, 10 % an toàn: CotApHk.Cong; chọn cỡ: CotApHk.ChonCo; co, côn quạt: BangCoHk (phép tính 13).
// Không dùng CotApHk.Tinh: hàm đó đi theo cây ống HÚT trên mặt bằng, chỗ rẽ tính theo bảng dòng NHẬP; ở đây dòng CHIA (BangCoHk.ChiaRe, ChiaThang). Không dùng PhuKienHk.Dung: hàm đó ra khối vẽ mặt bằng, không ra tổn thất.
using System;
using System.Collections.Generic;
using TKPCCC.TinhToan.HutKhoi;

namespace TKPCCC.TinhToan.TangAp
{
    static class OngTa
    {
        const double H_BOI = 50, RW_CO = 1;                             // Pa; bán kính tim / bề rộng co: quy ước, như phép tính 13
        const int CAO_MIENG = 1000;                                     // mm, quy ước: cạnh lớn nhất của miệng ở hồ sơ mẫu
        const string QU = "quy ước plugin", MAU13 = "như phép tính 13, bảng mẫu cột áp quạt", TAM = "TẠM TÍNH";

        static string V(double x) { return SoVn.VietGon(x, 3); }
        static double So(KqTa kq, string ma) { return Hk.So(kq.He.Ts, ma); }
        static double VanToc(double q, int rong, int cao) { return q / 3600 / (rong * cao * 1e-6); }

        /// Cần kq.QQuat, kq.Tang. Ghi cỡ ống, miệng, bảng cột áp, H, công suất, bước tính, phép kiểm.
        public static void Tinh(KqTa kq)
        {
            LoaiHe loai = kq.He.Loai;
            bool duoi = Hk.Chon(kq.He.Ts, "TA_QUAT") == 1;
            List<string> xa = new List<string>(kq.Tang);                // tầng gần quạt trước
            if (!duoi) xa.Reverse();
            if (loai == LoaiHe.GiengThang) xa.RemoveRange(1, xa.Count - 1);     // giếng tự dẫn khí: một chỗ cấp ở đầu gần quạt
            int n = xa.Count, mo = loai == LoaiHe.KhoangDem || loai == LoaiHe.BuKhi ? TinhTa.SoTangCap(kq) : n;
            kq.TangMieng = xa;
            double qTang = kq.QQuat / mo, q = kq.QQuat;
            for (int i = 0; i < n; i++)
            {
                bool m = i >= n - mo;                                   // tầng cấp cùng lúc xa quạt nhất là bất lợi nhất
                kq.Mo.Add(m); kq.QTruc.Add(q);
                if (m) q -= qTang;
            }
            kq.MiengTang = (int)So(kq, "TA_NMT");
            kq.QMieng = qTang / kq.MiengTang;

            double vMax = So(kq, "TA_VO"), vm = So(kq, "TA_VM");
            bool tay = Hk.DocCo(Hk.Chu(kq.He.Ts, "TA_CO"), out kq.Rong, out kq.Cao), tayMieng = Hk.DocCo(Hk.Chu(kq.He.Ts, "TA_MIENG"), out kq.RongMieng, out kq.CaoMieng);
            if (!tay) CotApHk.ChonCo(kq.QQuat, vMax, (int)So(kq, "TA_CAO"), 0, 0, out kq.Rong, out kq.Cao);
            if (!tayMieng) CotApHk.ChonCo(kq.QMieng, vm, CAO_MIENG, 0, 0, out kq.RongMieng, out kq.CaoMieng);
            CoNhanh(kq.He, qTang, kq.CaoMieng, Math.Min(kq.RongMieng, Math.Max(kq.Rong, kq.Cao)), out kq.RongNhanh, out kq.CaoNhanh);
            kq.VTruc = CongThucTa.Hien(VanToc(kq.QQuat, kq.Rong, kq.Cao), vMax, false, 2); kq.VMieng = CongThucTa.Hien(VanToc(kq.QMieng, kq.RongMieng, kq.CaoMieng), vm, false, 2);

            kq.Dong = DungDong(kq, qTang);
            CotApHk.Cong(kq.Dong, out kq.AnToan, out kq.Tong);
            double du = loai == LoaiHe.BuKhi ? 0 : HangSo.So(PhienTangAp.DU_LIEU, "dp_max"), hGo = So(kq, "TA_H");
            kq.HCan = CongThucTa.LenTren(kq.Tong + du, 1);              // làm tròn lên: gõ đúng số này là đạt
            kq.HChon = double.IsNaN(hGo) ? Math.Ceiling(kq.HCan / H_BOI - 1e-9) * H_BOI : hGo;
            kq.Kw = kq.QQuat * kq.HChon / (3.6e6 * So(kq, "TA_ETA"));
            Ghi(kq, tay, tayMieng, qTang, du, hGo);
        }

        public const int DET_NHANH = 3, CAO_NHANH = 600;                // đề xuất: nhánh, MFD tới 3:1; cao được tới CAO_NHANH hoặc cao miệng cấp
        /// Cỡ nhánh, MFD: cao theo ô Cao ống nhánh lớn nhất; dẹt quá 3:1, hoặc rộng hơn rongMax (mặt trục, miệng) mà ô đó chưa gõ tay thì nâng cao dần.
        public static void CoNhanh(HeTa he, double q, int caoMieng, int rongMax, out int rong, out int cao)
        {
            double v = Hk.So(he.Ts, "TA_VO"); CotApHk.ChonCo(q, v, (int)Hk.So(he.Ts, "TA_CAONH"), 0, 0, out rong, out cao);
            if (Hk.Tim(he.Ts, "TA_CAONH").Nguon == NguonSo.Nhap) return;
            for (int h = cao + 50; (rong > DET_NHANH * cao || rong > rongMax) && h <= Math.Max(CAO_NHANH, caoMieng); h += 50) CotApHk.ChonCo(q, v, h, 0, 0, out rong, out cao);
        }

        static DongCotAp Them(List<DongCotAp> ds, LoaiDong loai, string ten, string ghi, int soLuong)
        {
            DongCotAp d = new DongCotAp { Loai = loai, Ten = ten, GhiChu = ghi, SoLuong = soLuong };
            ds.Add(d);
            return d;
        }
        static string GhiTam(KqTa kq, string ma, string khac) { return Hk.Tam(kq.He.Ts, ma) ? TAM : khac; }

        static List<DongCotAp> DungDong(KqTa kq, double qTang)
        {
            List<DongCotAp> ds = new List<DongCotAp>();
            List<ThamSo> ts = kq.He.Ts;
            string ghi;
            int nVan = (int)So(kq, "TA_NVAN");
            DongCotAp d = Them(ds, LoaiDong.Mieng, "Miệng cấp + OBD, " + TangTa.Ten(kq.TangMieng[kq.TangMieng.Count - 1]).ToLower(), GhiTam(kq, "TA_DPM", "theo số nhập"), 1);
            d.Rong = kq.RongMieng; d.Cao = kq.CaoMieng; d.T = So(kq, "TA_DPM"); d.Tam = Hk.Tam(ts, "TA_DPM");
            if (nVan > 0)
            {
                d = Them(ds, LoaiDong.Van, "Van ngăn cháy", GhiTam(kq, "TA_DPV", "theo số nhập"), nVan);
                d.Rong = kq.RongNhanh; d.Cao = kq.CaoNhanh; d.T = So(kq, "TA_DPV"); d.Tam = Hk.Tam(ts, "TA_DPV");
            }
            int nhanh = ds.Count;
            Ong(kq, ds, "Ống nhánh", kq.RongNhanh, kq.CaoNhanh, So(kq, "TA_LNH"), qTang, GhiTam(kq, "TA_LNH", "theo số nhập")).Tam = Hk.Tam(ts, "TA_LNH");
            // trục: từ miệng xa nhất ngược về quạt, gộp các tầng cùng lưu lượng
            double cao = So(kq, "TA_HT");
            int cuoi = -1;
            List<KeyValuePair<int, double>> chia = new List<KeyValuePair<int, double>>();   // dòng trục, Qs/Qc
            for (int i = kq.QTruc.Count - 1; i >= 0; )
            {
                int j = i;
                while (j > 0 && Math.Abs(kq.QTruc[j - 1] - kq.QTruc[i]) <= 1e-6) j--;
                int soTang = Xa(kq, i) - (j == 0 ? 0 : Xa(kq, j - 1));   // kể cả tầng trục chỉ đi qua, như trên sơ đồ
                Ong(kq, ds, "Trục đứng, " + soTang + " tầng", kq.Rong, kq.Cao, soTang * cao, kq.QTruc[i], soTang + " x " + V(cao) + " m");
                if (cuoi < 0) cuoi = ds.Count - 1;
                if (j > 0) chia.Add(new KeyValuePair<int, double>(ds.Count - 1, kq.QTruc[i] / kq.QTruc[j - 1]));    // đi thẳng qua tầng đang cấp ở phía trên dòng khí
                i = j - 1;
            }
            int ngoai = ds.Count;
            Ong(kq, ds, "Ống ngoài trục đứng", kq.Rong, kq.Cao, So(kq, "TA_LX"), kq.QQuat, GhiTam(kq, "TA_LX", "theo số nhập")).Tam = Hk.Tam(ts, "TA_LX");

            double cRe = So(kq, "TA_CRE"), ab = (double)kq.RongNhanh * kq.CaoNhanh / ((double)kq.Rong * kq.Cao), c;
            if (!double.IsNaN(cRe)) PhuKien(ds, "Rẽ từ trục vào nhánh", cRe, cuoi, "theo số nhập, áp động trục", 1);   // gõ đè: chỉ một số cho cả chỗ rẽ, như trước
            else
            {
                bool cong = Hk.Chon(ts, "TA_KRE") == 1;
                c = BangCoHk.ChiaRe(cong, qTang / kq.QTruc[kq.QTruc.Count - 1], ab, out ghi);
                PhuKien(ds, "Rẽ từ trục vào nhánh", c, nhanh, ghi, 1);
                foreach (KeyValuePair<int, double> x in chia)
                {
                    c = BangCoHk.ChiaThang(cong, x.Value, ab, out ghi);
                    if (c > 0) PhuKien(ds, "Trục đi thẳng qua chỗ rẽ", c, x.Key, ghi, 1);
                }
            }
            int nCo = (int)So(kq, "TA_NCO");
            if (nCo > 0) { c = BangCoHk.CoCong(RW_CO, (double)kq.Rong / kq.Cao, 90, out ghi); PhuKien(ds, "Co cong 90° ngoài trục", c, ngoai, ghi, nCo).Tam = Hk.Tam(ts, "TA_NCO"); }
            double cv = BangCoHk.ConVao(kq.Rong, kq.Cao, kq.QQuat, double.NaN, out ghi);
            PhuKien(ds, "Côn vào quạt", cv, ngoai, ghi, 1);
            cv = BangCoHk.ConRa(kq.Rong, kq.Cao, double.NaN, out ghi);
            PhuKien(ds, "Côn ra quạt", cv, ngoai, ghi, 1);
            CotApHk.ThemPhuKien(ds, Hk.Chu(ts, "TA_PK"), kq.Rong, kq.Cao, kq.QQuat, ngoai);
            if (So(kq, "TA_DPL") > 0)
            {
                d = Them(ds, LoaiDong.Van, "Louver lấy gió", GhiTam(kq, "TA_DPL", "theo số nhập"), 1);
                d.Rong = kq.Rong; d.Cao = kq.Cao; d.T = So(kq, "TA_DPL"); d.Tam = Hk.Tam(ts, "TA_DPL");
            }
            return ds;
        }
        static List<string> Nha(KqTa kq) { return kq.Nha ?? kq.Tang; }
        /// Số tầng trục đi qua từ phía quạt tới hết tầng của miệng i.
        static int Xa(KqTa kq, int i)
        {
            int k = Nha(kq).IndexOf(kq.TangMieng[i]);
            return Hk.Chon(kq.He.Ts, "TA_QUAT") == 1 ? k + 1 : Nha(kq).Count - k;
        }
        static DongCotAp Ong(KqTa kq, List<DongCotAp> ds, string ten, int rong, int cao, double l, double q, string ghi)
        {
            DongCotAp d = Them(ds, LoaiDong.Ong, ten, ghi, 1);
            d.Rong = rong; d.Cao = cao; d.L = l; d.Q = q; d.Nham = So(kq, "TA_NHAM");
            return d;
        }
        static DongCotAp PhuKien(List<DongCotAp> ds, string ten, double co, int theo, string ghi, int soLuong)
        {
            DongCotAp d = Them(ds, LoaiDong.PhuKien, ten, ghi, soLuong);
            d.Co = co; d.Theo = theo;
            return d;
        }

        static void Ghi(KqTa kq, bool tay, bool tayMieng, double qTang, double du, double hGo)
        {
            const string N = "Ống, miệng, quạt", MAY = "máy tự chọn cỡ theo mức này nên không tính là một phép kiểm";
            SoTinh so = kq.So;
            double vo = So(kq, "TA_VO"), vm = So(kq, "TA_VM");
            so.ThemBuoc(N, "Cỡ trục đứng", tay ? "theo số nhập" : "rộng ≥ Q / (3.600·V·cao)", "một cỡ cho cả trục; làm tròn lên 50 mm, cạnh nhỏ nhất 200 mm",
                tay ? "" : V(kq.QQuat) + " / (3.600·" + V(vo) + "·" + V(kq.Cao / 1000.0) + ") = " + SoVn.Viet(kq.QQuat / (3.6 * vo * kq.Cao) * 1000, 0) + " mm", Hk.VietCo(kq.Rong, kq.Cao), "mm", tay ? "người dùng nhập" : QU);
            so.ThemBuoc(N, "Vận tốc trong trục", "V = Q / (3.600·A)", "Q: m³/h; A: tiết diện, m²", V(kq.QQuat) + " / (3.600·" + SoVn.VietGon(kq.Rong * kq.Cao * 1e-6, 4) + ")", SoVn.Viet(kq.VTruc, 2), "m/s", "");
            so.ThemBuoc(N, "Lưu lượng một miệng cấp", "q = Q / (số tầng cấp cùng lúc · số miệng mỗi tầng)", "", V(kq.QQuat) + " / (" + kq.Mo.FindAll(delegate(bool m) { return m; }).Count + "·" + kq.MiengTang + ")", V(kq.QMieng), "m³/h", "chia đều, " + QU);
            so.ThemBuoc(N, "Vận tốc qua miệng cấp " + Hk.VietCo(kq.RongMieng, kq.CaoMieng), "V = q / (3.600·A)", "A: cả diện tích miệng, m²", V(kq.QMieng) + " / (3.600·" + SoVn.VietGon(kq.RongMieng * kq.CaoMieng * 1e-6, 4) + ")", SoVn.Viet(kq.VMieng, 2), "m/s", tayMieng ? "người dùng nhập" : "cỡ do máy chọn, " + QU);
            DongCotAp o = kq.Dong.Find(delegate(DongCotAp d) { return d.Loai == LoaiDong.Ong && d.Ten.StartsWith("Ống ngoài", StringComparison.Ordinal); });
            so.ThemBuoc(N, "Hệ số ma sát, " + o.Ten.ToLower(), "f' = 0,11·(ε/Dh + 68/Re)^0,25; f = f' khi f' ≥ 0,018, nhỏ hơn thì f = 0,85·f' + 0,0028", "Dh = 4A/P, mm; Re = 66,4·Dh·V; ε: độ nhám, mm",
                "Dh = " + SoVn.Viet(o.Dh, 1) + "; Re = " + SoVn.Viet(o.Re, 0) + "; f' = " + SoVn.Viet(o.F1, 5), SoVn.Viet(o.F, 5), "", MAU13);
            so.ThemBuoc(N, "Tổn thất ma sát, " + o.Ten.ToLower(), "ΔP = 1.000·f·L·ρ·V² / (2·Dh)", "ρ = " + V(Hk.RO_KHI) + " kg/m³; L: m; các đoạn khác xem bảng cột áp",
                "1.000·" + SoVn.Viet(o.F, 5) + "·" + V(o.L) + "·" + V(Hk.RO_KHI) + "·" + SoVn.Viet(o.V, 3) + "² / (2·" + SoVn.Viet(o.Dh, 1) + ")", SoVn.Viet(o.U, 2), "Pa", MAU13);
            double ong = 0, phu = 0, tb = 0;
            foreach (DongCotAp d in kq.Dong) if (d.Loai == LoaiDong.Ong) ong += d.U; else if (d.Loai == LoaiDong.PhuKien) phu += d.U; else tb += d.U;
            so.ThemBuoc(N, "Tổng tổn thất tuyến xa nhất", "ΣΔP = trục, nhánh, ống ngoài + phụ kiện + miệng, van, louver", "", SoVn.Viet(ong, 2) + " + " + SoVn.Viet(phu, 2) + " + " + SoVn.Viet(tb, 2), SoVn.Viet(kq.Tong - kq.AnToan, 2), "Pa", MAU13);
            so.ThemBuoc(N, "Cột áp cần", "H = ΣΔP + " + V(Hk.AN_TOAN * 100) + " %" + (du > 0 ? " + áp dư" : ""), du > 0 ? "áp dư lớn nhất trong vùng tăng áp, Pa" : "", SoVn.Viet(kq.Tong - kq.AnToan, 2) + " + " + SoVn.Viet(kq.AnToan, 2) + (du > 0 ? " + " + V(du) : ""), V(kq.HCan), "Pa", MAU13 + (du > 0 ? "; QCVN 06 phụ lục D, D.12 a" : ""));
            so.ThemBuoc(N, "Công suất động cơ (tham khảo)", "N = Q·H / (3,6·10⁶·η)", "η: hiệu suất chung", V(kq.QQuat) + "·" + V(kq.HChon) + " / (3,6·10⁶·" + V(So(kq, "TA_ETA")) + ")", SoVn.Viet(kq.Kw, 2), "kW", QU);

            PhepKiem k = so.ThemKiem("Vận tốc trong trục đứng", "V ≤ " + V(vo) + " m/s", SoVn.Viet(kq.VTruc, 2) + " m/s", kq.VTruc <= vo + 1e-9, true, QU);
            if (!tay && k.Muc == MucDat.Dat) { k.Muc = MucDat.ThongTin; k.GhiChu = MAY; }
            k = so.ThemKiem("Vận tốc qua miệng cấp", "V ≤ " + V(vm) + " m/s", SoVn.Viet(kq.VMieng, 2) + " m/s", kq.VMieng <= vm + 1e-9, true, QU);
            if (!tayMieng && k.Muc == MucDat.Dat) { k.Muc = MucDat.ThongTin; k.GhiChu = MAY; }
            // quạt trên mái mà chưa biết phía trên còn mấy tầng: cột áp có thể thiếu nhiều
            bool chuaGhi = double.IsNaN(So(kq, "TA_TANG")) && (kq.Nha == null || kq.Nha.Count <= kq.Tang.Count) && !kq.Cua.Exists(delegate(CuaSoTa c) { return c.Tang.Exists(delegate(string t) { return t.Length > 0; }); });
            if (Hk.Chon(kq.He.Ts, "TA_QUAT") != 1 && (chuaGhi || TangTa.ThuTu(Nha(kq)[Nha(kq).Count - 1]) < 0))
                so.ThemKiem("Số tầng trục đi qua", "biết đủ các tầng từ hệ lên mái", chuaGhi ? "chưa ghi tầng nào, đang tính " + Nha(kq).Count + " tầng" : "chỉ thấy tầng hầm", false, true, QU).GhiChu = "Trục, cột áp quạt đang tính ngắn hơn thật: gõ ô Số tầng trục phục vụ, thêm hệ ở các tầng trên, hoặc chọn quạt Dưới cùng.";
            bool chua = double.IsNaN(hGo);
            k = so.ThemKiem("Cột áp quạt", "H chọn ≥ H cần = " + V(kq.HCan) + " Pa", chua ? "chưa chọn quạt: gợi ý " + V(kq.HChon) + " Pa" : V(hGo) + " Pa", hGo >= kq.HCan - 1e-9, false, MAU13);
            if (chua) k.Muc = MucDat.ThongTin;

            BangKq b = new BangKq { Ten = "CỘT ÁP — " + kq.Ten(), Cot = new string[] { "Đoạn, thiết bị", "Cỡ (mm)", "Q (m³/h)", "V (m/s)", "L (m) / Co", "Số lượng", "Tổn thất (Pa)", "Ghi chú" } };
            foreach (DongCotAp d in kq.Dong)
                b.Them(d.Tam ? MucDat.CanhBao : MucDat.ThongTin, d.Ten, Hk.VietCo(d.Rong, d.Cao), double.IsNaN(d.Q) ? "" : SoVn.Viet(d.Q, 0), double.IsNaN(d.V) ? "" : SoVn.Viet(d.V, 2),
                    d.Loai == LoaiDong.Ong ? V(d.L) : d.Loai == LoaiDong.PhuKien ? V(d.Co) : "", d.SoLuong.ToString(), SoVn.Viet(d.U, 2), d.GhiChu);
            b.Them(MucDat.ThongTin, "An toàn " + V(Hk.AN_TOAN * 100) + " %", "", "", "", "", "", SoVn.Viet(kq.AnToan, 2), "");
            if (du > 0) b.Them(MucDat.ThongTin, "Áp dư vùng tăng áp", "", "", "", "", "", SoVn.Viet(du, 2), "D.12 a");
            b.Them(MucDat.ThongTin, "CỘT ÁP CẦN", "", "", "", "", "", V(kq.HCan), "làm tròn lên 0,1 Pa");
            so.Bang.Add(b);
        }
    }
}
