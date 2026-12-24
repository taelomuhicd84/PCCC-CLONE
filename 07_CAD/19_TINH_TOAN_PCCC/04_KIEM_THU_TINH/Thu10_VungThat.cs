// Thu10_VungThat.cs — vùng tính và bộ giải trên các kiểu bố trí gặp ở bản vẽ thật (dựng tổng hợp, mạng dựng thẳng, không qua DungDoThi).
using System;
using System.Collections.Generic;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class Thu10_VungThat
{
    public static void Chay(ThuKiem k) { BuocNhanh(k); BatLoi(k); DienTichThuc(k); BomChonDu(k); VungGon(k); HongNang(k); ChiHong(k); NguonAo(k); Nghen(k); }

    // mạng dựng thẳng: toạ độ xoay goc quanh gốc
    class M
    {
        public MangOng m = new MangOng(); double c, s;
        public M(double goc = 0) { c = Math.Cos(goc); s = Math.Sin(goc); Tang(0); }
        public void Tang(double san) { TangQuet t = new TangQuet(); t.Chi = m.Tang.Count; t.Ten = "Tầng " + (t.Chi + 1); t.CaoSan = san; m.Tang.Add(t); }
        public int Nut(double x, double y, double z = 0, LoaiNut loai = LoaiNut.Thuong)
        {
            NutMang n = new NutMang(); n.Id = m.Nut.Count; n.Tang = m.Tang.Count - 1; n.X = x * c - y * s; n.Y = x * s + y * c; n.Z = z; n.Loai = loai;
            if (loai != LoaiNut.Thuong) { n.ZDau = z; n.Handle = "N" + n.Id; }
            m.Nut.Add(n); return n.Id;
        }
        public DoanMang Ong(int a, int b, int dn)
        {
            DoanMang d = new DoanMang(); d.Id = m.Doan.Count; d.Tu = a; d.Toi = b; d.Dn = dn; d.Khoa = "D" + d.Id + "#0"; NutMang p = m.Nut[a], q = m.Nut[b];
            d.L = Math.Sqrt((p.X - q.X) * (p.X - q.X) + (p.Y - q.Y) * (p.Y - q.Y) + (p.Z - q.Z) * (p.Z - q.Z));
            m.Doan.Add(d); m.Nut[a].Ke.Add(d.Id); m.Nut[b].Ke.Add(d.Id); return d;
        }
        // nhánh từ nút a: đầu phun tại a + dau[i] theo phương (ux, uy) trong hệ chưa xoay
        public int Nhanh(int a, double x, double y, double ux, double uy, double[] dau, int dn = 25, double z = 0)
        {
            foreach (double t in dau) { int b = Nut(x + ux * t, y + uy * t, z, LoaiNut.DauPhun); Ong(a, b, dn); a = b; }
            return a;
        }
        // ống chính dọc y (doc) hoặc dọc x tại các mốc ys, trả nút từng mốc
        public List<int> Chinh(double x, double[] ys, int dn = 80, bool doc = true)
        {
            List<int> kq = new List<int>();
            foreach (double y in ys) { kq.Add(doc ? Nut(x, y) : Nut(y, x)); if (kq.Count > 1) Ong(kq[kq.Count - 2], kq[kq.Count - 1], dn); }
            return kq;
        }
        public List<int> Dau() { List<int> kq = new List<int>(); foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun) kq.Add(n.Id); return kq; }
    }

    static readonly double[] D4 = { 1.5, 4.5, 7.5, 10.5 };

    static DauVaoMang Dv(double s, double qmin)
    {
        DauVaoMang dv = new DauVaoMang(); dv.Nhom = "2"; dv.I = 0.12; dv.Qmin = qmin; dv.Smin = s; dv.TPhut = 60; dv.LMax = 4; dv.KMacDinh = 6; return dv;
    }
    static string Loi(KetQuaMang kq) { return string.Join(" | ", kq.Loi.ToArray()); }
    static bool Co(List<string> ds, string chu) { return ds.Exists(delegate(string s) { return s.Contains(chu); }); }

    // hai dãy 4 nhánh hai phía nguồn: phía phải xa hơn 6 m, ống to; phía trái ống nhỏ
    static M HaiPhia()
    {
        M b = new M(); int ng = b.Nut(0, 0, 0, LoaiNut.Nguon); b.m.NutNguon = ng;
        foreach (int h in new int[] { 1, -1 })
        {
            int a = ng; double x = h > 0 ? 16 : 10;
            for (int i = 0; i < 4; i++) { int c = b.Nut(h * (x + 3 * i), 0); b.Ong(a, c, h > 0 ? 100 : 50); a = c; b.Nhanh(c, h * (x + 3 * i), 0, 0, 1, D4, h > 0 ? 50 : 25); }
        }
        return b;
    }

    // (a) đầu xa nhất ở phía ống to; vùng bất lợi thật ở phía ống nhỏ ⇒ PB phải theo (c)
    static void BatLoi(ThuKiem k)
    {
        M b = HaiPhia(); DauVaoMang dv = Dv(60, 5); KetQuaMang kq = GiaiMang.Giai(b.m, dv); double pbA;
        int ms = GiaiMang.VungMs; KetQuaMang ka; GiaiMang.VungMs = -1; try { ka = GiaiMang.Giai(b.m, dv); pbA = ka.PB; } finally { GiaiMang.VungMs = ms; }
        k.Dung("vùng (c): bị cắt vì quá giờ thì ghi số vùng chưa thử, cảnh báo", ka.VungChuaThu > 0 && Co(ka.CanhBao, "còn " + ka.VungChuaThu + " trong " + ka.VungChuaThu + " vùng chưa tính") && kq.VungChuaThu == 0, ka.VungChuaThu + " " + string.Join(" | ", ka.CanhBao.ToArray()));
        k.Dung("vùng (c): đầu bất lợi ở phía ống nhỏ, PB lớn hơn vùng đầu xa nhất", kq.Loi.Count == 0 && b.m.Nut[kq.DauChuDao].X < 0 && kq.PB > 1.5 * pbA, Loi(kq) + " " + kq.PB + " / " + pbA);
        foreach (string s in new string[] { "(a) đầu xa nhất", "(b) đầu cao nhất", "(c) đầu bất lợi nhất" }) k.Dung("vùng (c): phương án ghi đủ " + s, Co(kq.PhuongAnDauChuDao, s));
        double lon = 0;      // mọi vùng 2 nhánh kề × 4 đầu đều không được nặng hơn
        dv.CachVung = "DaGiac";
        foreach (int h in new int[] { 1, -1 }) for (int i = 0; i < 3; i++)
        {
            double x1 = h * ((h > 0 ? 16 : 10) + 3 * i - 1.5), x2 = x1 + h * 6; dv.DaGiac = new List<double[]> { new double[] { x1, 0 }, new double[] { x2, 0 }, new double[] { x2, 12 }, new double[] { x1, 12 } };
            lon = Math.Max(lon, GiaiMang.Giai(b.m, dv).PB);
        }
        k.Dung("vùng (c): không thấp hơn vùng đa giác bước đều nào", lon > 0 && kq.PB >= lon * 0.995, kq.PB + " / " + lon);
        // 6 tủ chung mạch (lượt đầu mỗi vùng chỉ thử 2 tủ): PB cuối vẫn phải là PB của đủ mọi tủ
        M t = HaiPhia(); for (int i = 0; i < 6; i++) { NutMang c = t.m.Nut.Find(delegate(NutMang n) { return n.Loai == LoaiNut.Thuong && n.Handle == "" && n.Ke.Count == 3 && !n.Ke.Exists(delegate(int s) { return t.m.Doan[s].NhanhHong; }); }); if (c == null) break; int h = t.Nut(c.X, -1 - i, 1.2, LoaiNut.Hong); t.Ong(c.Id, h, 50).NhanhHong = true; }
        DauVaoMang dt = Dv(60, 5); dt.Hong = Hong(false); kq = GiaiMang.Giai(t.m, dt); int soTu = t.m.Nut.FindAll(delegate(NutMang n) { return n.Loai == LoaiNut.Hong; }).Count;
        foreach (NutMang n in t.m.Nut) if (n.Loai == LoaiNut.DauPhun && !kq.DauHoatDong.Contains(n.Id)) n.Loai = LoaiNut.Thuong;      // chỉ còn các đầu của vùng đã chọn
        dt.CachVung = "DaGiac"; dt.DaGiac = new List<double[]> { new double[] { -99, -99 }, new double[] { 99, -99 }, new double[] { 99, 99 }, new double[] { -99, 99 } }; dt.Q1 = kq.Q1; KetQuaMang kt = GiaiMang.Giai(t.m, dt);
        k.Dung("vùng (c) nhiều tủ: PB như giải đủ mọi tủ của vùng đó", kq.Loi.Count == 0 && soTu >= 5 && kt.N == kq.N && Math.Abs(kt.PB - kq.PB) < 1e-9 && kt.TuHong == kq.TuHong, Loi(kq) + " " + soTu + " tủ, " + kq.N + "/" + kt.N + " đầu, " + kq.PB + " / " + kt.PB);
        M x = new M(); int d0 = x.Nut(0, 0, 0, LoaiNut.Nguon); x.m.NutNguon = d0;
        for (int i = 0; i < 130; i++) { int c = x.Nut(3 * i + 3, 0); x.Ong(d0, c, 150); d0 = c; x.Nhanh(c, 3 * i + 3, 0, 0, 1, new double[] { 1.5, 4.5, 7.5 }, 50); }
        k.Dung("vùng (c): mạng hơn 120 nhánh vẫn thử hết", (kq = GiaiMang.Giai(x.m, Dv(36, 5))).Loi.Count == 0 && kq.VungChuaThu == 0 && kq.PhuongAnDauChuDao.Exists(delegate(string s) { return s.Contains("giải đủ 129 vùng"); }), Loi(kq) + string.Join(" | ", kq.PhuongAnDauChuDao.ToArray()));
        // phải: 8 nhánh ống nhỏ, hai tủ nặng nhất khi chỉ có QVT; trái: ống cấp nhỏ có tủ riêng ⇒ cặp (vùng trái, tủ trái) mới quyết định PB, dù vùng trái nhẹ hơn khi xét với tủ phải
        M y = new M(); int g0 = y.Nut(0, 0, 0, LoaiNut.Nguon), ap = g0, at = y.Nut(-35, 0); y.m.NutNguon = g0; y.Ong(g0, at, 50);
        for (int i = 0; i < 8; i++) { int c = y.Nut(50 + 3 * i, 0); y.Ong(ap, c, 150); ap = c; y.Nhanh(c, 50 + 3 * i, 0, 0, 1, D4, 25); }
        for (int i = 0; i < 2; i++) y.Ong(ap, y.Nut(131, -3 * i, 0, LoaiNut.Hong), 50).NhanhHong = true;
        y.Ong(at, y.Nut(-35, -2, 0, LoaiNut.Hong), 50).NhanhHong = true;
        for (int i = 0; i < 4; i++) { y.Nhanh(at, -35 - 3 * i, 0, 0, 1, D4, 50); if (i < 3) { int c = y.Nut(-38 - 3 * i, 0); y.Ong(at, c, 100); at = c; } }
        dt = Dv(60, 5); dt.Hong = Hong(false); kq = GiaiMang.Giai(y.m, dt); int tuThu = GiaiMang.TuThu; GiaiMang.TuThu = 999; try { kt = GiaiMang.Giai(y.m, dt); } finally { GiaiMang.TuThu = tuThu; }
        k.Dung("vùng (c) nhiều tủ: thử đủ mọi cặp vùng × tủ", kq.Loi.Count == 0 && kq.HongThang && y.m.Nut[kq.DauChuDao].X < 0 && y.m.Nut[kq.TuHong].X < 0 && Math.Abs(kq.PB - kt.PB) < 1e-9 && Math.Abs(kq.Qbom - kt.Qbom) < 1e-9, Loi(kq) + " " + kq.PB + " / " + kt.PB + "; Q " + kq.Qbom + " / " + kt.Qbom);
        // bơm lấy Q của vùng khác: phải chỉ ra được vùng đó, và dòng so phương án in Q của chính vùng mình
        KetQuaMang vq = kq.VungQ; string dc = kq.PhuongAnDauChuDao.Find(delegate(string s) { return s.StartsWith("(c)"); }) ?? "";
        k.Dung("Q bơm lấy ở vùng khác: VungQ là vùng đó, số của chính nó", vq != null && vq.VungQ == null && vq.PB < kq.PB && vq.Qbom == kq.Qbom && Math.Abs(vq.Qct + vq.QVT - vq.Qbom) < 1e-9 && kq.Qct + kq.QVT < kq.Qbom - 1, vq == null ? "null" : vq.Qct + " + " + vq.QVT + " / " + vq.Qbom + " / " + kq.Qct);
        k.Dung("Q bơm lấy ở vùng khác: dòng (c) in Q của chính vùng (c)", dc.Contains("Qbom = " + SoVn.Viet(kq.Qct + kq.QVT, 3) + " l/s") && vq != null && Co(kq.PhuongAnDauChuDao, "Qbom lớn nhất ở vùng " + vq.N + " đầu"), string.Join(" | ", kq.PhuongAnDauChuDao.ToArray()));
        foreach (DoanMang d in b.m.Doan) if (d.Dn == 25 && b.m.Nut[d.Toi].Y > 10) d.Dn = 0;
        kq = GiaiMang.Giai(b.m, Dv(60, 5));
        k.Dung("vùng (c): vùng không giải được thì báo, không bỏ im lặng", kq.Loi.Count == 0 && Co(kq.CanhBao, "vùng không giải được"), Loi(kq) + " / " + string.Join(" | ", kq.CanhBao.ToArray()));
    }

    // nguồn → 20 m ống cấp → 4 nhánh; đoạn giữa (dài l0, tâm (10; 0)) cỡ dnGiua, nhánh đầu cỡ dnNhanh
    static KetQuaMang CoGiua(double l0, int dnGiua, int dnNhanh)
    {
        M b = new M(); int ng = b.Nut(0, 0, 0, LoaiNut.Nguon), a = b.Nut(10 - l0 / 2, 0), c = b.Nut(10 + l0 / 2, 0), d = b.Nut(20, 0); b.m.NutNguon = ng;
        b.Ong(ng, a, 100); b.Ong(a, c, dnGiua); b.Ong(c, d, 100);
        for (int i = 0; i < 4; i++) { if (i > 0) { int e = b.Nut(20 + 3 * i, 0); b.Ong(d, e, 100); d = e; } b.Nhanh(d, 20 + 3 * i, 0, 0, 1, D4, i == 3 ? dnNhanh : 50); }
        return GiaiMang.Giai(b.m, Dv(60, 5));
    }
    static void Nghen(ThuKiem k)
    {
        Func<KetQuaMang, List<string>> loc = delegate(KetQuaMang r) { return r.CanhBao.FindAll(delegate(string s) { return s.StartsWith("Ống nghẽn"); }); };
        KetQuaMang kq = CoGiua(6, 100, 50); k.Dung("ống nghẽn: đường cấp đều cỡ thì không báo", kq.Loi.Count == 0 && loc(kq).Count == 0, Loi(kq) + string.Join(" | ", loc(kq).ToArray()));
        kq = CoGiua(6, 50, 50); List<string> ds = loc(kq); KqDoan g = kq.Doan.Find(delegate(KqDoan x) { return x.Doan == 1; });
        k.Dung("ống nghẽn: DN50 kẹp giữa DN100, dưới 10 m/s: một dòng đủ cỡ, toạ độ, tầng, vận tốc", kq.Loi.Count == 0 && ds.Count == 1 && g.V < 10 && ds[0].Contains(": DN50 tại (10; 0) Tầng 1, v = " + SoVn.VietGon(g.V, 2) + " m/s, phía sau có ống DN100."), Loi(kq) + string.Join(" | ", ds.ToArray()));
        kq = CoGiua(0.05, 50, 50); k.Dung("ống nghẽn: đoạn nhỏ rất ngắn, mất áp không đáng kể thì không báo", kq.Loi.Count == 0 && loc(kq).Count == 0, Loi(kq) + string.Join(" | ", loc(kq).ToArray()));
        kq = CoGiua(6, 80, 50); k.Dung("ống nghẽn: nhỏ hơn một cấp thì không báo", kq.Loi.Count == 0 && loc(kq).Count == 0, Loi(kq) + string.Join(" | ", loc(kq).ToArray()));
        kq = CoGiua(6, 100, 20); ds = loc(kq);
        k.Dung("ống nghẽn: nhánh quá 10 m/s vẫn báo dù phía sau không có ống to hơn", kq.Loi.Count == 0 && kq.VMax > 10 && ds.Count == 1 && ds[0].Contains("DN20 tại (29; 0,75) Tầng 1, v = " + SoVn.VietGon(kq.VMax, 2) + " m/s") && !ds[0].Contains("phía sau"), Loi(kq) + " v_max " + kq.VMax + " " + string.Join(" | ", ds.ToArray()));
    }

    static double A(int dn, double l) { string cb; return l / (100 * Bang7336.OngTheoDn("khi_nuoc", dn, out cb).Kt); }
    static HongTl Hong(bool rieng) { HongTl h = new HongTl(); h.Rieng = rieng; h.SoTia = 2; h.QTia = 2.6; h.PLang = 0.21; return h; }
    // mạch họng: nguồn (0, y0) → 40 m DN80 → (vòng 20 × 10 m DN65) → hai tủ, van cao 1,2 m
    static int MachHong(M b, double y0, bool vong)
    {
        int ng = b.Nut(0, y0, 0, LoaiNut.Nguon), a = b.Nut(40, y0), c = b.Nut(60, y0), t1 = b.Nut(60, y0, 1.2, LoaiNut.Hong), t0 = b.Nut(40, y0, 1.2, LoaiNut.Hong);
        b.Ong(ng, a, 80); b.Ong(a, c, 65); b.Ong(c, t1, 50); b.Ong(a, t0, 50);
        if (vong) { int d = b.Nut(40, y0 + 10), e = b.Nut(60, y0 + 10); b.Ong(a, d, 65); b.Ong(d, e, 65); b.Ong(e, c, 65); }
        return ng;
    }

    // bản vẽ chỉ có họng nước: PB, Qbom, bể tính đủ, không đòi nhóm nguy cơ, i, S, K
    static void ChiHong(ThuKiem k)
    {
        foreach (bool vong in new bool[] { false, true }) foreach (bool rieng in new bool[] { false, true }) foreach (bool gm in new bool[] { false, true })
        {
            string g = (vong ? " vòng" : " cây") + (rieng ? ", riêng" : ", chung") + (gm ? ", giải mạng" : "");
            M b = new M(); int ng = MachHong(b, 0, vong); b.m.NutNguonHong.Add(ng);
            DauVaoMang dv = new DauVaoMang(); dv.Hong = Hong(rieng); dv.LuonGiaiMang = gm; dv.ZBom = -1; dv.ZNuoc = -2;
            dv.VeBom.Add(new DoanVeBom { Dn = 80, L = 5, CaQ = true });
            KetQuaMang kq = GiaiMang.Giai(b.m, dv);
            if (!k.Dung("chỉ họng: giải được" + g, kq.Loi.Count == 0 && kq.ChiHong && kq.TuHong >= 0 && b.m.Nut[kq.TuHong].X == 60, Loi(kq))) continue;
            double q2 = 5.2 * 5.2, pvt = HongBom.PvtTaiTu(dv.Hong), ma = q2 * (A(80, 45) + A(50, 1.2) + (vong ? A(65, 40) / 4 : A(65, 20)));      // vòng: ½ QVT, nửa dài 40 m
            if (!vong || !gm) k.So("chỉ họng: PB = PVT + 1,2·ΣΔP + Z − P_H" + g, kq.PB, pvt + 1.2 * ma + 2.2 / 100 + 0.01, 1e-9);
            else k.Dung("chỉ họng: giải mạng không quá số ½ Q" + g, kq.PB < pvt + 1.2 * ma + 2.2 / 100 + 0.01 && kq.PB > pvt, kq.PB + "");
            k.Dung("chỉ họng: PB = PB_VT, không có số sprinkler" + g, kq.PB == kq.PBVt && double.IsNaN(kq.PBSp) && kq.Qct == 0 && kq.N == 0 && kq.DauChuDao < 0, kq.PB + " / " + kq.PBVt);
            k.So("chỉ họng: Qbom = QVT" + g, kq.Qbom, 5.2, 1e-12); k.So("chỉ họng: bể 1 h (H.2.9)" + g, kq.WBe, 5.2 * 3.6, 1e-12); k.So("chỉ họng: áp tại van = PVT + phần bơm chọn dư" + g, kq.ApHong, pvt + kq.HTinhMax - kq.PB, 1e-12);
            double qMax = 0; foreach (KqDoan d in kq.Doan) qMax = Math.Max(qMax, d.Q);
            k.Dung("chỉ họng: bảng đoạn đủ đường tủ → bơm" + g, kq.Doan.Count == (vong ? 7 : 4) && Math.Abs(qMax - 5.2) < 1e-9 && kq.Doan.TrueForAll(delegate(KqDoan d) { return d.Nhan != ""; }), kq.Doan.Count + " đoạn, Q " + qMax);
            // cùng mạch họng đó đặt cạnh một mạng sprinkler, khai mạch riêng: PB_VT phải trùng
            M b2 = HaiPhia(); b2.m.NutNguonHong.Add(MachHong(b2, 50, vong)); DauVaoMang d2 = Dv(60, 5); d2.Hong = Hong(true); d2.LuonGiaiMang = gm; d2.ZBom = -1; d2.ZNuoc = -2; d2.VeBom.Add(new DoanVeBom { Dn = 80, L = 5 });
            KetQuaMang k2 = GiaiMang.Giai(b2.m, d2); k.So("chỉ họng = PB_VT của mạch họng riêng bên cạnh sprinkler" + g, kq.PB, k2.PBVt, 1e-9);
        }
        M x = new M(); x.m.NutNguonHong.Add(MachHong(x, 0, false));
        k.Dung("chỉ họng: chưa bật họng thì nhắc TL_HONG_CO", Loi(GiaiMang.Giai(x.m, new DauVaoMang())).Contains("TL_HONG_CO"));
        x.m.NutNguonHong.Clear(); DauVaoMang dx = new DauVaoMang(); dx.Hong = Hong(true);
        k.Dung("chỉ họng: không có nguồn thì báo chọn nguồn", Loi(GiaiMang.Giai(x.m, dx)).Contains("nguồn"));
    }

    // hai trục cấp từ một ống góp: cạnh ảo không tổn thất, không vào bảng, DN của nó không được tra
    static void NguonAo(ThuKiem k)
    {
        foreach (bool gm in new bool[] { false, true }) foreach (bool b1 in new bool[] { false, true })
        {
            string g = (gm ? " giải mạng" : " ½ Q") + (b1 ? ", Bảng B.1" : ""); double[] pb = new double[3];
            for (int ca = 0; ca < 3; ca++)      // 0 một nguồn · 1 hai nguồn nối cạnh ảo · 2 hai nguồn nối bằng ống góp thật rất to, ngắn
            {
                M b = new M(); List<int> c = b.Chinh(0, new double[] { 0, 3, 6, 9, 12, 15 }, 65); for (int i = 1; i < 5; i++) b.Nhanh(c[i], 0, 3 * i, 1, 0, D4, 40);
                int n1 = b.Nut(-20, 0, 0, LoaiNut.Nguon); b.Ong(n1, c[0], 65); b.m.NutNguon = n1; DoanMang ao = null;
                if (ca > 0) { int n2 = b.Nut(-20, 15); b.Ong(n2, c[5], 65); ao = b.Ong(n1, n2, ca == 1 ? 1 : 150); ao.L = 0.001; if (ca == 1) { ao.Khoa = MangOng.KHOA_NGUON_AO; ao.KtGhiDe = 1e9; } }
                DauVaoMang dv = Dv(100, 10); dv.LuonGiaiMang = gm; dv.DungA = b1; dv.LoaiOng = "han_dien"; KetQuaMang kq = GiaiMang.Giai(b.m, dv); pb[ca] = kq.PB;
                if (ca == 1) k.Dung("nguồn thứ hai: cạnh ảo không vào bảng đoạn, không vượt vận tốc" + g, kq.Loi.Count == 0 && !kq.Doan.Exists(delegate(KqDoan d) { return d.Doan == ao.Id; }) && kq.VMax < 20 && !Co(kq.CanhBao, "DN1"), Loi(kq) + " v " + kq.VMax);
            }
            k.Dung("nguồn thứ hai: PB thấp hơn một nguồn" + g, pb[1] > 0 && pb[1] < pb[0], pb[1] + " / " + pb[0]); k.So("nguồn thứ hai: như ống góp thật rất to" + g, pb[1], pb[2], 1e-4);
        }
    }

    // nguồn → 20 m DN100 → tủ rẽ → 10 m → 4 nhánh; họng cần áp cao hơn đầu phun ở nút rẽ
    static M CayCoTu(double lTu)
    {
        M b = new M(); int ng = b.Nut(0, 0, 0, LoaiNut.Nguon), j = b.Nut(20, 0), d = b.Nut(30, 0); b.m.NutNguon = ng; b.Ong(ng, j, 100); b.Ong(j, d, 100);
        if (lTu > 0) b.Ong(j, b.Nut(20, -lTu, 0, LoaiNut.Hong), 50);
        for (int i = 0; i < 4; i++) { if (i > 0) { int e = b.Nut(30 + 3 * i, 0); b.Ong(d, e, 100); d = e; } b.Nhanh(d, 30 + 3 * i, 0, 0, 1, D4, 40); }
        return b;
    }
    static void HongNang(ThuKiem k)
    {
        foreach (double lTu in new double[] { 5, 0 })      // 0: tủ ảo tại nguồn
        {
            string g = lTu > 0 ? "" : " (tủ ảo)"; DauVaoMang dv = Dv(60, 5); dv.Hong = Hong(false); dv.ZBom = -1; dv.VeBom.Add(new DoanVeBom { Dn = 100, L = 30 });
            KetQuaMang kq = GiaiMang.Giai(CayCoTu(lTu).m, dv); string s = kq.CanhBao.Find(delegate(string x) { return x.StartsWith("Họng nước cần áp cao hơn"); }) ?? "";
            if (!k.Dung("họng quyết định áp ở nút chung: giải được, có cảnh báo" + g, kq.Loi.Count == 0 && kq.PHongNutRe > kq.PSpNutRe && s != "", Loi(kq) + " " + kq.PSpNutRe + " / " + kq.PHongNutRe)) continue;
            // cùng vùng, tăng q1 tới khi áp đường đầu phun tại nút rẽ bằng áp đường họng: đó là lúc mọi đầu xả theo áp thật
            double lo = kq.Q1, hi = 10 * kq.Q1; KetQuaMang t = null; M b = CayCoTu(lTu); foreach (NutMang n in b.m.Nut) if (n.Loai == LoaiNut.DauPhun && !kq.DauHoatDong.Contains(n.Id)) n.Loai = LoaiNut.Thuong;
            dv.CachVung = "DaGiac"; dv.DaGiac = new List<double[]> { new double[] { -99, -99 }, new double[] { 99, -99 }, new double[] { 99, 99 }, new double[] { -99, 99 } };
            for (int i = 0; i < 60; i++) { dv.Q1 = (lo + hi) / 2; t = GiaiMang.Giai(b.m, dv); if (t.PSpNutRe > t.PHongNutRe) hi = dv.Q1; else lo = dv.Q1; }
            k.Dung("họng quyết định áp ở nút chung: Q, PB ước tính đúng khi đầu phun xả theo áp thật" + g, t.Loi.Count == 0 && s.Contains("Q = " + SoVn.Viet(t.Qct + 5.2, 1) + " l/s, PB = " + SoVn.Viet(t.PBHong, 3) + " MPa") && s.Contains("= " + SoVn.Viet(Math.Sqrt(kq.PHongNutRe / kq.PSpNutRe), 2) + " lần"), Loi(t) + " " + (t.Qct + 5.2) + " " + t.PB + " — " + s);
            dv.CachVung = "TuDong"; dv.Q1 = double.NaN; dv.QBomChon = 200; dv.HBomChon = 150;
            k.Dung("họng quyết định áp ở nút chung: bơm chọn đủ cả phần xả thêm thì không báo" + g, !Co(GiaiMang.Giai(CayCoTu(lTu).m, dv).CanhBao, "Họng nước cần áp cao hơn"));
        }
    }

    // vòng DN50 40 × 24 m, nhánh hai cạnh dài quay vào giữa: vùng C07 nằm một phía, vùng các đầu gần nhau nhất vắt sang cả hai phía
    static void VungGon(ThuKiem k)
    {
        M b = new M(); int ng = b.Nut(-20, 12, 0, LoaiNut.Nguon), tr = b.Nut(0, 12); b.m.NutNguon = ng; b.Ong(ng, tr, 100); int[] cuoi = new int[2];
        for (int p = 0; p < 2; p++)
        {
            int a = tr; for (int i = 0; i < 13; i++) { int c = b.Nut(3 * i, 24 * p); b.Ong(a, c, 50); a = c; b.Nhanh(c, 3 * i, 24 * p, 0, p == 0 ? 1 : -1, D4, 32); }
            cuoi[p] = a;
        }
        b.Ong(cuoi[0], cuoi[1], 50);
        DauVaoMang dv = Dv(60, 5); KetQuaMang kq = GiaiMang.Giai(b.m, dv), g = kq.VungGon;
        if (!k.Dung("vùng gọn: có, đòi hơn vùng C07 quá 1 %", kq.Loi.Count == 0 && g != null && (g.PB > 1.01 * kq.PB || g.Qbom > 1.01 * kq.Qbom), Loi(kq) + " " + kq.PB + " / " + (g == null ? "null" : g.PB + ""))) return;
        double x1 = 1e9, x2 = -1e9, y1 = 1e9, y2 = -1e9; foreach (int h in g.DauHoatDong) { NutMang n = b.m.Nut[h]; x1 = Math.Min(x1, n.X); x2 = Math.Max(x2, n.X); y1 = Math.Min(y1, n.Y); y2 = Math.Max(y2, n.Y); }
        k.Dung("vùng gọn: đủ S, đủ Q, các đầu nằm sát nhau", g.Stt >= 60 - 1e-6 && g.Qct >= g.Qyc && x2 - x1 <= 9.1 && y2 - y1 <= 12.1, g.N + " đầu " + (x2 - x1) + " × " + (y2 - y1));
        k.Dung("vùng gọn: có số giải mạng đối chiếu", g.CachGiai != "b212" || g.PBMang > 0 && g.LoiMang == "", g.CachGiai + " " + g.PBMang + g.LoiMang);
        foreach (NutMang n in b.m.Nut) if (n.Loai == LoaiNut.DauPhun && !g.DauHoatDong.Contains(n.Id)) n.Loai = LoaiNut.Thuong;
        dv.CachVung = "DaGiac"; dv.DaGiac = new List<double[]> { new double[] { -99, -99 }, new double[] { 99, -99 }, new double[] { 99, 99 }, new double[] { -99, 99 } }; dv.Q1 = g.Q1;
        KetQuaMang t = GiaiMang.Giai(b.m, dv); k.So("vùng gọn: PB như khoanh tay đúng các đầu đó", t.PB, g.PB, 1e-9); k.Dung("vùng khoanh tay: không đối chiếu vùng gọn", t.VungGon == null);
        k.Dung("vùng gọn: không hơn thì để trống", GiaiMang.Giai(HaiPhia().m, Dv(60, 5)).VungGon == null);
    }

    // áp so với ngưỡng theo cột áp bơm chọn, không theo PB vừa đủ; Q thêm của họng đi qua ống chung về bơm
    static void BomChonDu(ThuKiem k)
    {
        foreach (bool rieng in new bool[] { false, true })
        {
            string g = rieng ? " (họng riêng)" : " (chung)"; KetQuaMang[] r = new KetQuaMang[3]; DauVaoMang dv = null; double zTu = 0;
            for (int i = 0; i < 3; i++)      // 0: H tự làm tròn · 1: H = 85 m · 2: H thấp hơn cần
            {
                M b = HaiPhia(); int c = b.Nut(16, -1, 1.2, LoaiNut.Hong), a = b.m.Nut.FindIndex(delegate(NutMang n) { return n.X == 16 && n.Y == 0; }); b.Ong(a, c, 50); zTu = 1.2;
                dv = Dv(60, 5); dv.Hong = Hong(rieng); dv.ViTriBdk = "nguon"; dv.ZBom = -2; dv.ZNuoc = -3; if (i > 0) dv.HBomChon = i == 1 ? 85 : 5; r[i] = GiaiMang.Giai(b.m, dv);
            }
            if (!k.Dung("bơm chọn dư: giải được" + g, r[0].Loi.Count + r[1].Loi.Count + r[2].Loi.Count == 0, Loi(r[0]))) continue;
            k.So("bơm chọn dư: H tự làm tròn lên bội 5 m" + g, r[0].HTinhMax, 0.05 * Math.Ceiling(r[0].PB / 0.05 - 1e-6), 1e-12); k.So("bơm chọn dư: H người dùng chọn" + g, r[1].HTinhMax, 0.85, 1e-12); k.So("bơm chọn dư: H thiếu thì theo PB" + g, r[2].HTinhMax, r[2].PB, 1e-12);
            k.So("bơm chọn dư: áp lớn nhất tại tủ" + g, r[1].ApTuMax, 0.85 - 0.01 - (zTu + 2) / 100, 1e-12); k.So("bơm chọn dư: áp lớn nhất tại đầu phun" + g, r[1].ApDauMax, 0.85 - 0.01 - 0.02, 1e-12);
            k.Dung("bơm chọn dư: 0,85 MPa thì tủ phải vào danh sách cần giảm áp" + g, r[1].DsTuVuot.Count == 1, r[1].DsTuVuot.Count + "");
            k.So("bơm chọn dư: áp tại van tủ tăng đúng phần dư" + g, r[1].ApHong - r[2].ApHong, 0.85 - r[2].PB, 1e-12);
            // không có đường ống về bơm: áp ở nguồn = áp sau bơm trừ cục bộ và chênh cao
            k.So("bơm chọn dư: áp ở bộ điều khiển đặt tại nguồn" + g, r[1].ApBoDieuKhien, r[1].PNguon + 0.85 - (rieng ? r[1].PBSp : r[1].PB), 1e-12);
            k.Dung("bơm chọn dư: PB, bảng NÚT không đổi" + g, r[1].PB == r[2].PB && r[1].Nut.Count == r[2].Nut.Count && r[1].Nut.TrueForAll(delegate(KqNut n) { return n.P == r[2].Nut.Find(delegate(KqNut x) { return x.Nhan == n.Nhan; }).P; }));

            double[] pb = new double[2]; double q = 0;
            for (int i = 0; i < 2; i++)
            {
                M b = HaiPhia(); DauVaoMang dt = Dv(60, 5); dt.Hong = Hong(rieng); dt.Hong.QThem = 5 * i; dt.VeBom.Add(new DoanVeBom { Dn = 100, L = 30, CaQ = true }); dt.VeBom.Add(new DoanVeBom { Dn = 100, L = 30 });
                KetQuaMang kq = GiaiMang.Giai(b.m, dt); pb[i] = kq.PB; q = kq.Qct + 5.2; List<KqDoan> vb = kq.Doan.FindAll(delegate(KqDoan d) { return d.VeBom; });
                k.Dung("Q thêm của họng: chỉ vào ống cả Q" + g, kq.Loi.Count == 0 && Math.Abs(vb[0].Q - q - 5 * i) < 1e-9 && Math.Abs(vb[1].Q - (rieng ? q - 5.2 : q)) < 1e-9, Loi(kq) + " " + vb[0].Q + " " + vb[1].Q);
            }
            k.So("Q thêm của họng: PB tăng đúng phần ma sát của ống cả Q" + g, pb[1] - pb[0], 1.2 * A(100, 30) * ((q + 5) * (q + 5) - q * q), 1e-9);
        }
    }

    // Bảng 1 CT5: khu vực được bảo vệ nhỏ hơn S, người dùng khai diện tích thực
    static void DienTichThuc(ThuKiem k)
    {
        foreach (bool dg in new bool[] { false, true })
        {
            M b = HaiPhia(); DauVaoMang dv = Dv(120, 30); dv.SttThuc = 45.5; string g = dg ? " (đa giác)" : " (tự động)";
            if (dg) { dv.CachVung = "DaGiac"; dv.DaGiac = new List<double[]> { new double[] { 14, 0 }, new double[] { 26.5, 0 }, new double[] { 26.5, 12 }, new double[] { 14, 12 } }; }
            KetQuaMang kq = GiaiMang.Giai(b.m, dv);
            k.So("Stt thực 45,5 m²: Q yêu cầu = 30 × 45,5/120" + g, kq.Qyc, 11.375, 1e-12); k.So("Stt thực: hệ số" + g, kq.HeSoCt5, 45.5 / 120, 1e-12);
            k.Dung("Stt thực: ghi căn cứ CT5" + g, kq.Loi.Count == 0 && Co(kq.CanhBao, "CHÚ THÍCH 5"), Loi(kq));
            if (!dg) k.Dung("Stt thực: đủ 45,5 m² và đủ Q, không ép tới S", kq.Stt >= 45.5 - 1e-6 && kq.Stt < 100 && kq.Qct >= kq.Qyc, kq.Stt + " m², " + kq.Qct);
            dv.SttThuc = 130; kq = GiaiMang.Giai(b.m, dv); k.Dung("Stt thực ≥ S: không giảm" + g, kq.HeSoCt5 == 1 && kq.Qyc == 30, kq.HeSoCt5 + "");
        }
    }

    // a_d = bước giữa hai nhánh NẰM CẠNH NHAU; chiếu chung mọi nhánh thì ra nhỏ hơn thật ⇒ Ω, q1, PB thấp: không an toàn
    static void BuocNhanh(ThuKiem k)
    {
        foreach (double goc in new double[] { 0, 0.5236, 1.5708, 2.9 })
        {
            string g = " (xoay " + goc + ")"; List<int> c; M b;
            b = new M(goc); c = b.Chinh(0, new double[] { 0, 1.5, 3, 4.5, 6, 7.5, 9 });
            for (int i = 0; i < c.Count; i++) b.Nhanh(c[i], 0, 1.5 * i, 1, 0, i % 2 == 0 ? D4 : new double[] { 2 });
            k.So("a_d: nhánh cụt 1 đầu xen giữa hai nhánh" + g, VungTinh.BuocDau(b.m, b.Dau())[1], 3, 1e-9);

            b = new M(goc); c = b.Chinh(0, new double[] { 0, 1.2, 3, 4.2, 6, 7.2, 9, 10.2 });
            for (int i = 0; i < c.Count; i++) b.Nhanh(c[i], 0, 3 * (i / 2) + (i % 2 == 0 ? 0 : 1.2), i % 2 == 0 ? 1 : -1, 0, D4);
            k.So("a_d: nhánh hai phía ống chính đặt lệch 1,2 m" + g, VungTinh.BuocDau(b.m, b.Dau())[1], 3, 1e-9);

            b = new M(goc); c = b.Chinh(0, new double[] { 0, 3.5, 7 });
            for (int i = 0; i < 3; i++) { int e = b.Nhanh(c[i], 0, 3.5 * i, 1, 0, D4); int r = b.Nut(16, 3.5 * i + 1); b.Ong(e, r, 25); b.Nhanh(r, 16, 3.5 * i + 1, 1, 0, D4); }
            k.So("a_d: hai dãy nhánh nối tiếp dọc trục, lệch 1 m" + g, VungTinh.BuocDau(b.m, b.Dau())[1], 3.5, 1e-9);

            b = new M(goc); c = b.Chinh(0, new double[] { 0, 3.2, 6.4, 9.6 });
            for (int i = 0; i < 4; i++) b.Nhanh(c[i], 0, 3.2 * i, 1, 0, D4);
            List<int> c2 = b.Chinh(-1, new double[] { -2, -5.2, -8.4, -11.6 }, 80, false); b.Ong(c[0], c2[0], 80);
            for (int i = 0; i < 4; i++) b.Nhanh(c2[i], -2 - 3.2 * i, -1, 0, -1, i % 2 == 0 ? new double[] { 1.5, 4.5 } : new double[] { 1.5, 4.5, 7.5 });
            k.So("a_d: hai cụm nhánh khác phương" + g, VungTinh.BuocDau(b.m, b.Dau())[1], 3.2, 1e-9);

            b = new M(goc); c = b.Chinh(0, new double[] { 0, 3, 12, 15, 24, 27 });
            for (int i = 0; i < 6; i++) b.Nhanh(c[i], 0, new double[] { 0, 3, 12, 15, 24, 27 }[i], 1, 0, D4);
            k.So("a_d: phòng hai nhánh, phòng cách phòng 9 m" + g, VungTinh.BuocDau(b.m, b.Dau())[1], 3, 1e-9);

            b = new M(goc); c = new List<int>(); int tr = b.Nut(0, -2);
            for (int i = 0; i < 4; i++) { int h = b.Nut(0, 3.4 * i, 0, LoaiNut.DauPhun); b.Ong(tr, h, 80); tr = h; b.Nhanh(h, 0, 3.4 * i, 1, 0, new double[] { 3, 6, 9 }); }
            k.So("a_d: ống chính cũng mang đầu phun" + g, VungTinh.BuocDau(b.m, b.Dau())[1], 3.4, 1e-9);

            string cb; b = new M(goc); c = b.Chinh(0, new double[] { 0, 9 }); b.Nhanh(c[0], 0, 0, 1, 0, D4); b.Nhanh(c[1], 0, 9, 1, 0, D4);
            k.Dung("a_d: chỉ còn hai phòng một nhánh cách 9 m ⇒ tạm 3 m, có cảnh báo" + g, VungTinh.BuocDau(b.m, b.Dau(), out cb)[1] == 3 && cb.Contains("a_d"), cb);

            b = new M(goc); c = b.Chinh(0, new double[] { 0, 3.3, 6.6 });
            for (int i = 0; i < 3; i++) b.Nhanh(c[i], 0, 3.3 * i, 1, 0, new double[] { 2 });
            double[] bd = VungTinh.BuocDau(b.m, b.Dau(), out cb);
            k.So("a_d: toàn nhánh 1 đầu thì đo giữa các nhánh 1 đầu" + g, bd[1], 3.3, 1e-9); k.Chua("a_n không đo được: có cảnh báo" + g, cb, "a_n");
        }
    }
}
