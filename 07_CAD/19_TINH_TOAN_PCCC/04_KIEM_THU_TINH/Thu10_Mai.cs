// Thu10_Mai.cs — mái nhà xưởng (MaiNha), đoạn đứng nối ống khác cao độ (DungDoThi.NoiKhacZ). Đáp số tính tay ghi ngay ở ca.
using System;
using System.Collections.Generic;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class Thu10_Mai
{
    static DuLieuQuet Dq(double caoOng) { DuLieuQuet q = new DuLieuQuet(); TangQuet t = new TangQuet(); t.Ten = "1"; t.CaoSan = 0.5; t.CaoOng = caoOng; q.Tang.Add(t); return q; }
    static DoanTho Ong(DuLieuQuet q, double x1, double y1, double x2, double y2, int dn)
    {
        DoanTho d = new DoanTho(); d.Khoa = "H" + q.Doan.Count + "#0"; d.X1 = x1; d.Y1 = y1; d.X2 = x2; d.Y2 = y2; d.Dn = dn; d.NguonDn = "xdata"; q.Doan.Add(d); return d;
    }
    static DoanTho OngZ(DuLieuQuet q, double x1, double y1, double x2, double y2, int dn, double z) { DoanTho d = Ong(q, x1, y1, x2, y2, dn); d.Z1 = d.Z2 = z; d.NguonZ = "xdata"; return d; }
    static DauTho Dau(DuLieuQuet q, double x, double y) { DauTho d = new DauTho(); d.Handle = "D" + q.Dau.Count; d.X = x; d.Y = y; q.Dau.Add(d); return d; }
    static NocMai Noc(double x1, double y1, double x2, double y2, double zNoc, double zHien, string kieu, double buoc)
    {
        NocMai n = new NocMai(); n.X1 = x1; n.Y1 = y1; n.X2 = x2; n.Y2 = y2; n.ZNoc = zNoc; n.ZHien = zHien; n.Kieu = kieu; n.Buoc = buoc; return n;
    }
    static List<NocMai> Ds(params NocMai[] n) { return new List<NocMai>(n); }
    static DauVaoMang Dv()
    {
        DauVaoMang d = new DauVaoMang(); d.Nhom = "I"; d.I = 0.08; d.Qmin = 1; d.Smin = 9; d.TPhut = 30; d.LMax = 4; d.KMacDinh = 4.2; d.OmegaMax = 12; d.ChenhDau = 0.1; return d;
    }
    static int Nut(MangOng m, double x, double y) { NutMang n = m.Nut.Find(v => Math.Abs(v.X - x) < 1e-6 && Math.Abs(v.Y - y) < 1e-6); return n == null ? -1 : n.Id; }
    static DoanMang Doan(MangOng m, double x1, double y1, double x2, double y2)
    {
        return m.Doan.Find(d => { NutMang a = m.Nut[d.Tu], b = m.Nut[d.Toi]; Func<NutMang, double, double, bool> o = (n, x, y) => Math.Abs(n.X - x) < 1e-6 && Math.Abs(n.Y - y) < 1e-6; return (o(a, x1, y1) && o(b, x2, y2)) || (o(a, x2, y2) && o(b, x1, y1)); });
    }
    static string In(List<double[]> ds) { return ds == null ? "null" : string.Join(" ", ds.ConvertAll(p => "(" + p[0].ToString("0.###") + ";" + p[1].ToString("0.###") + ";" + p[2].ToString("0.###") + ")").ToArray()).Replace(',', '.'); }

    // mọi ống: Duong liền từ nút Tu tới nút Toi, L = độ dài đường, bậc nút khớp
    static string Lien(MangOng m)
    {
        foreach (DoanMang d in m.Doan)
        {
            NutMang a = m.Nut[d.Tu], b = m.Nut[d.Toi]; List<double[]> p = d.Duong ?? new List<double[]> { new double[] { a.X, a.Y, a.Z }, new double[] { b.X, b.Y, b.Z } };
            double[] c = p[p.Count - 1]; double l = 0; for (int i = 1; i < p.Count; i++) l += Math.Sqrt(Math.Pow(p[i][0] - p[i - 1][0], 2) + Math.Pow(p[i][1] - p[i - 1][1], 2) + Math.Pow(p[i][2] - p[i - 1][2], 2));
            if (Math.Abs(p[0][0] - a.X) + Math.Abs(p[0][1] - a.Y) + Math.Abs(p[0][2] - a.Z) + Math.Abs(c[0] - b.X) + Math.Abs(c[1] - b.Y) + Math.Abs(c[2] - b.Z) > 1e-6) return "đứt ở đoạn " + d.Id + " " + In(p);
            if (!d.OngDung && !d.NhanhHong && Math.Abs(l - d.L) > 1e-6) return "L đoạn " + d.Id + " = " + d.L + " khác " + l;
            if (!a.Ke.Contains(d.Id) || !b.Ke.Contains(d.Id)) return "Ke của đoạn " + d.Id;
        }
        return "";
    }

    public static void Chay(ThuKiem k) { MatMai(k); TuNhan(k); Mang(k); Bao(k); KhacZ(k); CotAp(k); CoNhap(k); }

    static void MatMai(ThuKiem k)
    {
        // kèo: nóc x = 10 cao 9 m, hiên cách 10 m cao 6 m ⇒ dốc 0,3
        MaiNha a = new MaiNha(Ds(Noc(10, 0, 10, 20, 9, 6, MaiNha.KEO, 6)), 10);
        k.So("Mai kèo: cao ở nóc", a.Cao(10, 3), 9, 1e-12); k.So("Mai kèo: cách nóc 5 m", a.Cao(5, 3), 7.5, 1e-12); k.So("Mai kèo: hiên bên kia", a.Cao(20, 30), 6, 1e-12); k.So("Mai kèo: ngoài hiên giữ cao hiên", a.Cao(27, 0), 6, 1e-12);
        k.Chu("Mai kèo: ống qua nóc gãy một chỗ", In(a.Duong(0, 0, 20, 0)), "(0;0;6) (10;0;9) (20;0;6)");
        k.Chu("Mai kèo: ống vượt mái hiên", In(a.Duong(5, 0, -4, 0)), "(5;0;7.5) (0;0;6) (-4;0;6)");
        k.Chu("Mai kèo: ống dọc nóc nằm ngang", In(a.Duong(5, 0, 5, 9)), "(5;0;7.5) (5;9;7.5)");
        // giật cấp 4 m, bề rộng 10 m ⇒ 3 cấp 9 / 7,5 / 6, ranh cách nóc 4 và 8 m
        a = new MaiNha(Ds(Noc(10, 0, 10, 20, 9, 6, MaiNha.CAP, 4)), 10);
        k.Chu("Mai giật cấp: hai đoạn đứng ở ranh", In(a.Duong(0, 0, 10, 0)), "(0;0;6) (2;0;6) (2;0;7.5) (6;0;7.5) (6;0;9) (10;0;9)");
        k.So("Mai giật cấp: đúng ranh thuộc cấp phía nóc", a.Cao(6, 0), 9, 1e-12); k.So("Mai giật cấp: quá ranh", a.Cao(5.9, 0), 7.5, 1e-12);
        // hai nóc cùng cao: rãnh ở giữa
        a = new MaiNha(Ds(Noc(10, 0, 10, 20, 9, 6, MaiNha.KEO, 6), Noc(30, 0, 30, 20, 9, 6, MaiNha.KEO, 6)), 10);
        k.Chu("Mai hai nóc: gãy ở nóc, rãnh, nóc", In(a.Duong(0, 0, 40, 0)), "(0;0;6) (10;0;9) (20;0;6) (30;0;9) (40;0;6)");
        // nóc 9 và 12 m, hiên 6 m cách 15 m ⇒ dốc 0,2 và 0,4: 9 − 0,2a = 12 − 0,4(20 − a) ⇒ a = 25/3, z = 22/3
        a = new MaiNha(Ds(Noc(10, 0, 10, 20, 9, 6, MaiNha.KEO, 6), Noc(30, 0, 30, 20, 12, 6, MaiNha.KEO, 6)), 15);
        List<double[]> p = a.Duong(10, 0, 30, 0);
        k.Dung("Mai hai nóc khác cao: rãnh ở chỗ hai mái bằng nhau", p.Count == 3 && Math.Abs(p[1][0] - 55.0 / 3) < 1e-9 && Math.Abs(p[1][2] - 22.0 / 3) < 1e-9, In(p));
    }

    // xưởng rộng 20 m (x 0..20), ống chính DN100 ở x = xc (y 0..18), nhánh DN25 hai bên ở y = 3, 9, 15, đầu phun x = 1, 5, 15, 19; thêm ống chính ở hiên x = 0
    static DuLieuQuet Xuong(double xc, double goc)
    {
        DuLieuQuet q = Dq(5); double c = Math.Cos(goc), s = Math.Sin(goc);
        Action<double, double, double, double, int> o = (x1, y1, x2, y2, dn) => Ong(q, x1 * c - y1 * s, x1 * s + y1 * c, x2 * c - y2 * s, x2 * s + y2 * c, dn);
        o(xc, 0, xc, 18, 100); o(0, 0, 0, 18, 100);
        foreach (double y in new double[] { 3, 9, 15 }) { o(0, y, xc, y, 25); o(xc, y, 20, y, 25); foreach (double x in new double[] { 1, 5, 15, 19 }) Dau(q, x * c - y * s, x * s + y * c); }
        return q;
    }

    static void TuNhan(ThuKiem k)
    {
        double[] n = MaiNha.TuNhan(DungDoThi.Dung(Xuong(11, 0), Dv()), 0);
        k.Dung("Mai tự nhận: nóc = ống chính gần giữa có nhánh hai bên", n != null && Math.Abs(n[0] - 11) < 1e-9 && Math.Abs(n[2] - 11) < 1e-9 && Math.Abs(Math.Abs(n[1] - n[3]) - 12) < 1e-9, n == null ? "null" : string.Join(" ", Array.ConvertAll(n, ThuKiem.In)));
        n = MaiNha.TuNhan(DungDoThi.Dung(Xuong(4, 0), Dv()), 0);
        k.Dung("Mai tự nhận: ống chính lệch hẳn một bên ⇒ giữa bề rộng", n != null && Math.Abs(n[0] - 10) < 1e-9 && Math.Abs(n[2] - 10) < 1e-9, n == null ? "null" : string.Join(" ", Array.ConvertAll(n, ThuKiem.In)));
        double g = 0.7; n = MaiNha.TuNhan(DungDoThi.Dung(Xuong(11, g), Dv()), 0);
        k.Dung("Mai tự nhận: nhà xoay 0,7 rad", n != null && Math.Abs(n[0] * Math.Cos(g) + n[1] * Math.Sin(g) - 11) < 1e-9 && Math.Abs(n[2] * Math.Cos(g) + n[3] * Math.Sin(g) - 11) < 1e-9, n == null ? "null" : string.Join(" ", Array.ConvertAll(n, ThuKiem.In)));
        k.Dung("Mai tự nhận: không có nhánh ⇒ null", MaiNha.TuNhan(DungDoThi.Dung(Dq(5), Dv()), 0) == null);
    }

    // ống đầu hồi DN100 chạy theo chiều dốc (y = 0, x 0..20) + ống nóc DN80 (x = 10) + nhánh DN25 hai bên ở y = 4, 8; đầu phun cách nóc 4 và 8 m ⇒ hiên cách nóc 8 m
    static DuLieuQuet DauHoi(double caoOng)
    {
        DuLieuQuet q = Dq(caoOng); Ong(q, 0, 0, 20, 0, 100); Ong(q, 10, 0, 10, 8, 80);
        foreach (double y in new double[] { 4, 8 }) foreach (double h in new double[] { -1, 1 }) { Ong(q, 10, y, 10 + 8 * h, y, 25); Dau(q, 10 + 4 * h, y); Dau(q, 10 + 8 * h, y); }
        q.Nguon = new double[] { 0, 0, 0 }; return q;
    }

    static void Mang(ThuKiem k)
    {
        DuLieuQuet q = DauHoi(5); q.Noc.Add(Noc(10, 0, 10, 8, 9, 6, MaiNha.KEO, 6)); MangOng m = DungDoThi.Dung(q, Dv());
        k.Chu("Mai kèo trên mạng: đường liền, L theo đường", Lien(m), "");
        k.So("Mai kèo: nút nguồn ở cao hiên (sàn 0,5 + 6)", m.Nut[m.NutNguon].Z, 6.5, 1e-12);
        k.So("Mai kèo: ống đầu hồi nằm ngang, chân ống nóc", m.Nut[Nut(m, 10, 0)].Z, 6.5, 1e-12); k.So("Mai kèo: nút nóc", m.Nut[Nut(m, 10, 4)].Z, 9.5, 1e-12);
        DoanMang d = Doan(m, 10, 0, 10, 4); k.So("Mai kèo: ống nóc có đoạn đứng 3 m ⇒ L = 4 + 3", d.L, 7, 1e-12); k.Dung("Mai kèo: đoạn đứng ở đầu ống nóc", d.Duong != null && d.Duong.Count == 3, In(d.Duong));
        k.So("Mai kèo: nhánh dốc 3/8, L = √(4² + 1,5²)", Doan(m, 10, 4, 14, 4).L, Math.Sqrt(18.25), 1e-12);
        k.So("Mai kèo: đầu phun giữ chênh 0,1 m dưới ống", m.Nut[Nut(m, 14, 4)].ZDau, 0.5 + 7.5 - 0.1, 1e-12); k.So("Mai kèo: đầu ở hiên", m.Nut[Nut(m, 18, 8)].Z, 6.5, 1e-12);
        // đầu phun có cao độ riêng thì đứng yên
        q.Dau[0].Z = 7; q.Dau[0].NguonZ = "xdata"; m = DungDoThi.Dung(q, Dv()); k.So("Mai kèo: đầu có XData z giữ ZDau", m.Nut.Find(n => n.Handle == "D0").ZDau, 7.5, 1e-12);

        // giật cấp 4 m, bề rộng 8 m ⇒ 2 cấp 9 / 6, ranh cách nóc 4 m: đầu phun cách nóc 4 m đứng đúng ranh, thuộc cấp phía nóc
        q = DauHoi(5); q.Noc.Add(Noc(10, 0, 10, 8, 9, 6, MaiNha.CAP, 4)); m = DungDoThi.Dung(q, Dv());
        k.Chu("Mai giật cấp trên mạng: đường liền", Lien(m), "");
        k.So("Mai giật cấp: hai đoạn nhánh cộng một đoạn đứng 3 m", Doan(m, 10, 4, 14, 4).L + Doan(m, 14, 4, 18, 4).L, 11, 1e-12);
        k.So("Mai giật cấp: đầu ở hiên", m.Nut[Nut(m, 18, 4)].Z, 6.5, 1e-12);

        // ống nhánh chạy dọc nóc, cắt ống đầu hồi ở giữa thân ⇒ một đoạn đứng chung DN25 tại chỗ cắt: cách nóc 4 m cao 7,5; ống đầu hồi 6 ⇒ 1,5 m
        q = Dq(5); Ong(q, 0, 0, 20, 0, 100); Ong(q, 6, -4, 6, 4, 25); foreach (double y in new double[] { -4, 4 }) { Dau(q, 6, y); Ong(q, 2, y, 2, y + 0.5, 25); Dau(q, 2, y); }
        q.Noc.Add(Noc(10, -4, 10, 4, 9, 6, MaiNha.KEO, 6)); q.Nguon = new double[] { 0, 0, 0 }; m = DungDoThi.Dung(q, Dv());
        List<NutMang> cho = m.Nut.FindAll(n => Math.Abs(n.X - 6) < 1e-6 && Math.Abs(n.Y) < 1e-6); d = m.Doan.Find(o => cho.Count == 2 && (o.Tu == cho[0].Id && o.Toi == cho[1].Id || o.Tu == cho[1].Id && o.Toi == cho[0].Id));
        k.Dung("Mai: hai nhánh hai bên ống ngang ⇒ chung một đoạn đứng", d != null && d.Dn == 25 && Math.Abs(d.L - 1.5) < 1e-9 && cho[0].Ke.Count == 3 && cho[1].Ke.Count == 3, cho.Count + " nút"); k.Chu("Mai: đoạn đứng chung, đường liền", Lien(m), "");

        // ống nhánh cỡ lớn DN65 có đầu phun gắn thẳng vào ⇒ theo mái, không nằm ngang; ống có z riêng thắng mái
        q = Dq(5); Ong(q, 10, 0, 10, 8, 100); Ong(q, 10, 4, 18, 4, 65); Dau(q, 14, 4); Dau(q, 18, 4); OngZ(q, 10, 8, 18, 8, 25, 4); q.Noc.Add(Noc(10, 0, 10, 8, 9, 6, MaiNha.KEO, 6)); m = DungDoThi.Dung(q, Dv());
        k.So("Mai: nhánh DN65 có đầu phun theo mái", m.Nut[Nut(m, 14, 4)].Z, 8, 1e-12);
        k.So("Mai: ống XData z 4 giữ cao độ", m.Nut[Nut(m, 18, 8)].Z, 4.5, 1e-12); k.So("Mai: nối lên ống nóc bằng đoạn đứng 5 m", Doan(m, 10, 8, 18, 8).L, 13, 1e-12);
        k.Dung("Mai: báo ống có cao độ riêng", m.CanhBao.Exists(c => c.Contains("cao độ riêng"))); k.Chu("Mai: ống z riêng, đường liền", Lien(m), "");

        // tủ họng: nhánh xuống tủ dài thêm đúng độ nâng của ống
        q = DauHoi(5); HongTho t = new HongTho(); t.Handle = "T"; t.X = 20; t.Y = 0.5; q.Hong.Add(t); double l0 = DungDoThi.Dung(q, Dv()).Doan.Find(o => o.NhanhHong).L;
        q.Noc.Add(Noc(10, 0, 10, 8, 9, 6, MaiNha.KEO, 6)); k.So("Mai: nhánh tủ dài thêm 1 m (ống 5 ⇒ 6)", DungDoThi.Dung(q, Dv()).Doan.Find(o => o.NhanhHong).L - l0, 1, 1e-9);
    }

    // số người dùng ghi mà không vào phép tính thì phải có câu báo
    static void Bao(ThuKiem k)
    {
        Func<double, NocMai, string> bao = (caoOng, n) => { DuLieuQuet q = DauHoi(caoOng); q.Noc.Add(n); return string.Join(" | ", DungDoThi.Dung(q, Dv()).CanhBao.FindAll(c => c.Contains("theo mái (") || c.Contains("một cấp")).ToArray()); };
        k.Chu("Mai báo: cao tim ống của tầng khác mái hiên", bao(5, Noc(10, 0, 10, 8, 9, 6, MaiNha.KEO, 6)), "Tầng 1: ống theo mái (nóc 9 m, mái hiên 6 m so với sàn), không dùng cao tim ống 5 m của thẻ Tầng.");
        k.Chu("Mai báo: cao tim ống bằng mái hiên thì không báo", bao(6, Noc(10, 0, 10, 8, 9, 6, MaiNha.KEO, 6)), "");
        k.Chu("Mai báo: giật cấp một cấp (bề rộng 8 m, cấp 8 m)", bao(6, Noc(10, 0, 10, 8, 9, 6, MaiNha.CAP, 8)), "Tầng 1: mái giật cấp chỉ có một cấp (từ nóc tới đầu phun xa nhất 8 m, mỗi cấp 8 m) nên mọi ống ở cao mái hiên 6 m, không dùng cao nóc 9 m: giảm chiều dài cấp hoặc chọn mái theo kèo.");
        k.Chu("Mai báo: giật cấp hai cấp thì không báo", bao(6, Noc(10, 0, 10, 8, 9, 6, MaiNha.CAP, 4)), "");
    }

    // spec chạy ở bản vẽ khác chỉ chặn khi phiên có số người dùng nhập
    static void CoNhap(ThuKiem k)
    {
        DuLieuQuet q = DauHoi(5); q.Nguon = null; q.BanVe = "co_nhap.dwg"; PhienThuyLuc.DatMoi(q); k.Dung("Phiên vừa quét: chưa có số nhập", !PhienThuyLuc.CoNhap(new string[0]));
        ThamSo t = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_NHOM"); t.GiaTri = "2"; t.Nguon = NguonSo.Nhap; k.Dung("Phiên có tham số nhập", PhienThuyLuc.CoNhap(new string[0])); k.Dung("Phiên chỉ có tham số do spec ghi", !PhienThuyLuc.CoNhap(new string[] { "TL_NHOM=2" })); t.GiaTri = ""; t.Nguon = NguonSo.Thieu;
        PhienThuyLuc.SuaK(new List<string> { "D0" }, 4); k.Dung("Phiên có K nhập", PhienThuyLuc.CoNhap(new string[0])); PhienThuyLuc.SuaK(new List<string> { "D0" }, double.NaN);
        PhienThuyLuc.VeBom.Add(new DoanVeBom()); k.Dung("Phiên có bảng về bơm", PhienThuyLuc.CoNhap(new string[0])); PhienThuyLuc.VeBom.Clear(); k.Dung("Phiên bỏ hết số nhập", !PhienThuyLuc.CoNhap(new string[0]));
        PhienThuyLuc.DatNhan("L|X", "ong"); k.Dung("Phiên có nhãn Nhận là", PhienThuyLuc.CoNhap(new string[0])); PhienThuyLuc.DatNhan("L|X", "");
        q.CachVung = "DaGiac"; k.Dung("Phiên có vùng người dùng vẽ", PhienThuyLuc.CoNhap(new string[0])); q.CachVung = "TuDong";
        q.Nguon = new double[] { 1.5, 0, 0 }; k.Dung("Phiên có nguồn người dùng bấm", PhienThuyLuc.CoNhap(new string[] { "nguon=1;0" })); k.Dung("Phiên chỉ có nguồn do spec đặt", !PhienThuyLuc.CoNhap(new string[] { PhienThuyLuc.DauNguon })); q.Nguon = null;
        k.Dung("Phiên về như lúc vừa quét", !PhienThuyLuc.CoNhap(new string[0]));
    }

    static void KhacZ(ThuKiem k)
    {
        foreach (bool dao in new bool[] { false, true })
        {
            string g = dao ? " (vẽ ngược thứ tự)" : ""; Func<DuLieuQuet, MangOng> dung = x => { if (dao) { x.Doan.Reverse(); foreach (DoanTho d in x.Doan) { double a = d.X1, b = d.Y1; d.X1 = d.X2; d.Y1 = d.Y2; d.X2 = a; d.Y2 = b; } } return DungDoThi.Dung(x, Dv()); };
            // tê: ống chính tim 5 m, nhánh XData z 3 m từ giữa thân ⇒ đứng 2 m, L = 4 + 2
            DuLieuQuet q = Dq(5); Ong(q, 0, 0, 10, 0, 50); OngZ(q, 5, 0, 5, 4, 25, 3); Dau(q, 5, 4); q.Nguon = new double[] { 0, 0, 0 }; MangOng m = dung(q);
            k.Dung("Khác z: tê tự nối" + g, m.SoThanhPhanRoi == 0 && m.Nut[Nut(m, 5, 0)].Ke.Count == 3, "rời " + m.SoThanhPhanRoi); k.So("Khác z: tê L = 4 + 2" + g, Doan(m, 5, 0, 5, 4).L, 6, 1e-12);
            k.So("Khác z: nút tê ở cao ống chính" + g, m.Nut[Nut(m, 5, 0)].Z, 5.5, 1e-12); k.So("Khác z: đầu nhánh" + g, m.Nut[Nut(m, 5, 4)].Z, 3.5, 1e-12); k.Chu("Khác z: tê, đường liền" + g, Lien(m), "");
            // ngược lại: ống chính có z riêng 3 m, nhánh theo tầng 5 m
            q = Dq(5); OngZ(q, 0, 0, 10, 0, 50, 3); Ong(q, 5, 0, 5, 4, 25); Dau(q, 5, 4); q.Nguon = new double[] { 0, 0, 0 }; m = dung(q);
            k.Dung("Khác z: nhánh theo tầng, ống chính z riêng" + g, m.SoThanhPhanRoi == 0 && Math.Abs(m.Nut[Nut(m, 5, 0)].Z - 3.5) < 1e-12 && Math.Abs(Doan(m, 5, 0, 5, 4).L - 6) < 1e-12);
            // cút / thẳng: đoạn đứng theo ống nhỏ
            q = Dq(5); Ong(q, 0, 0, 5, 0, 50); OngZ(q, 5, 0, 9, 0, 25, 3); Dau(q, 9, 0); q.Nguon = new double[] { 0, 0, 0 }; m = dung(q);
            k.Dung("Khác z: thẳng hàng tự nối" + g, m.SoThanhPhanRoi == 0 && Math.Abs(Doan(m, 0, 0, 5, 0).L - 5) < 1e-12 && Math.Abs(Doan(m, 5, 0, 9, 0).L - 6) < 1e-12, "rời " + m.SoThanhPhanRoi); k.Chu("Khác z: thẳng, đường liền" + g, Lien(m), "");
            // hai nhánh thấp hai bên cùng một chỗ trên ống chính ⇒ chung một đoạn đứng
            q = Dq(5); Ong(q, 0, 0, 10, 0, 50); OngZ(q, 5, 0, 5, 4, 25, 3); OngZ(q, 5, 0, 5, -4, 25, 3); Dau(q, 5, 4); Dau(q, 5, -4); q.Nguon = new double[] { 0, 0, 0 }; m = dung(q);
            k.Dung("Khác z: hai nhánh chung một đoạn đứng" + g, m.SoThanhPhanRoi == 0 && m.Nut.FindAll(n => n.X == 5 && n.Y == 0).Count == 2 && m.Doan.Exists(d => Math.Abs(d.L - 2) < 1e-12), m.Doan.Count + " đoạn"); k.Chu("Khác z: chung đoạn đứng, đường liền" + g, Lien(m), "");
            // cắt nhau giữa thân ⇒ vượt, không nối
            q = Dq(5); Ong(q, 0, 0, 10, 0, 50); Dau(q, 10, 0); OngZ(q, 5, -4, 5, 4, 25, 3); Dau(q, 5, 4); q.Nguon = new double[] { 0, 0, 0 }; m = dung(q);
            k.Dung("Khác z: cắt nhau giữa thân không nối" + g, m.SoThanhPhanRoi == 1 && Nut(m, 5, 0) < 0, "rời " + m.SoThanhPhanRoi);
            // đầu phun trên ống thấp đã nối: tách ống ở đúng cao độ của ống, không nội suy theo nút tê
            q = Dq(5); Ong(q, 0, 0, 10, 0, 50); OngZ(q, 5, 0, 5, 4, 25, 3); Dau(q, 5, 1); Dau(q, 5, 4); q.Nguon = new double[] { 0, 0, 0 }; m = dung(q);
            k.So("Khác z: đầu phun giữa ống thấp" + g, m.Nut[Nut(m, 5, 1)].ZDau, 3.4, 1e-12); k.Chu("Khác z: tách ống thấp, đường liền" + g, Lien(m), "");
        }
    }

    static KetQuaMang Giai(DuLieuQuet q, out MangOng m)
    {
        DauVaoMang dv = Dv(); dv.CachVung = "DaGiac"; dv.DaGiac = new List<double[]> { new double[] { 13, 3 }, new double[] { 19, 3 }, new double[] { 19, 9 }, new double[] { 13, 9 } };
        m = DungDoThi.Dung(q, dv); return GiaiMang.Giai(m, dv);
    }

    static void CotAp(ThuKiem k)
    {
        // mái phẳng cao 9 m so với tim ống tầng 5 m: chỉ thêm 4 m cột nước (0,04 MPa); ống không dài thêm
        MangOng m, m2; KetQuaMang a = Giai(DauHoi(5), out m); DuLieuQuet q = DauHoi(5); q.Noc.Add(Noc(10, 0, 10, 8, 9, 9, MaiNha.KEO, 6)); KetQuaMang b = Giai(q, out m2);
        k.Dung("Mai cột áp: giải được", a.Loi.Count == 0 && b.Loi.Count == 0, string.Join("; ", a.Loi.ToArray()) + string.Join("; ", b.Loi.ToArray()));
        k.SoTuyetDoi("Mai cột áp: mái phẳng cao thêm 4 m ⇒ PB + 0,04 MPa", b.PB - a.PB, 0.04, 1e-9);
        // kèo 9 / 6: Z = (ZDau đầu chủ đạo − ZBom) / 100 đọc đúng nút trên mái
        // lệnh PCCC_TT_MAI đổi nóc giữa phiên: mạng dựng lại ngay, xoá nóc thì trở về tầng
        q = DauHoi(5); PhienThuyLuc.DatMoi(q); q.Noc.Add(Noc(10, 0, 10, 8, 9, 6, MaiNha.KEO, 6)); PhienThuyLuc.DoiMai(); m = PhienThuyLuc.Mang; double z1 = m.Nut[Nut(m, 10, 4)].Z; q.Noc.Clear(); PhienThuyLuc.DoiMai(); m = PhienThuyLuc.Mang;
        k.Dung("Mai: đổi nóc giữa phiên", Math.Abs(z1 - 9.5) < 1e-12 && Math.Abs(m.Nut[Nut(m, 10, 4)].Z - 5.5) < 1e-12 && PhienThuyLuc.KetQua == null, z1 + " rồi " + m.Nut[Nut(m, 10, 4)].Z);
        q = DauHoi(5); q.Noc.Add(Noc(10, 0, 10, 8, 9, 6, MaiNha.KEO, 6)); b = Giai(q, out m2); NutMang c = m2.Nut[b.DauChuDao]; double mong = 0.5 + 9 - 3 * Math.Abs(c.X - 10) / 8 - 0.1;
        k.SoTuyetDoi("Mai cột áp: kèo, Z của đầu chủ đạo theo mặt mái", b.Z, mong / 100, 1e-12);
    }
}
