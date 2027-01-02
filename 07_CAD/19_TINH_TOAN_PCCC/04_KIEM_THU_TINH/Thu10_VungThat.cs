// Thu10_VungThat.cs — vùng tính và bộ giải trên các kiểu bố trí gặp ở bản vẽ thật (dựng tổng hợp, mạng dựng thẳng, không qua DungDoThi).
using System;
using System.Collections.Generic;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class Thu10_VungThat
{
    public static void Chay(ThuKiem k) { BuocNhanh(k); PhongSoLe(k); PhongHanhLang(k); OngNganSoLe(k); K13OngNgan(k); HongQuyetDinh(k); K13KhiHoa(k); BatLoi(k); LuoiVong(k); TuCungDuong(k); DienTichThuc(k); ChiHong(k); NguonAo(k); Nghen(k); VungQ(k); VungGon(k); HTinhMax(k); }

    // mạng dựng thẳng: toạ độ xoay goc quanh gốc
    class M
    {
        public MangOng m = new MangOng(); double c, s, lat;
        public M(double goc = 0, bool lat = false) { c = Math.Cos(goc); s = Math.Sin(goc); this.lat = lat ? -1 : 1; Tang(0); }
        public void Tang(double san) { TangQuet t = new TangQuet(); t.Chi = m.Tang.Count; t.Ten = "Tầng " + (t.Chi + 1); t.CaoSan = san; m.Tang.Add(t); }
        public int Nut(double x, double y, double z = 0, LoaiNut loai = LoaiNut.Thuong)
        {
            x *= lat; NutMang n = new NutMang(); n.Id = m.Nut.Count; n.Tang = m.Tang.Count - 1; n.X = x * c - y * s; n.Y = x * s + y * c; n.Z = z; n.Loai = loai;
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
        GiaiMang.VungMax = 0; try { pbA = GiaiMang.Giai(b.m, dv).PB; } finally { GiaiMang.VungMax = 120; }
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
        // 6 tủ chung mạch: PB cuối phải là PB của đủ mọi tủ
        M t = HaiPhia(); for (int i = 0; i < 6; i++) { NutMang c = t.m.Nut.Find(delegate(NutMang n) { return n.Loai == LoaiNut.Thuong && n.Handle == "" && n.Ke.Count == 3 && !n.Ke.Exists(delegate(int s) { return t.m.Doan[s].NhanhHong; }); }); if (c == null) break; int h = t.Nut(c.X, -1 - i, 1.2, LoaiNut.Hong); t.Ong(c.Id, h, 50).NhanhHong = true; }
        DauVaoMang dt = Dv(60, 5); dt.Hong = Hong(false); kq = GiaiMang.Giai(t.m, dt); int soTu = t.m.Nut.FindAll(delegate(NutMang n) { return n.Loai == LoaiNut.Hong; }).Count;
        foreach (NutMang n in t.m.Nut) if (n.Loai == LoaiNut.DauPhun && !kq.DauHoatDong.Contains(n.Id)) n.Loai = LoaiNut.Thuong;      // chỉ còn các đầu của vùng đã chọn
        dt.CachVung = "DaGiac"; dt.DaGiac = new List<double[]> { new double[] { -99, -99 }, new double[] { 99, -99 }, new double[] { 99, 99 }, new double[] { -99, 99 } }; dt.Q1 = kq.Q1; KetQuaMang kt = GiaiMang.Giai(t.m, dt);
        k.Dung("vùng (c) nhiều tủ: PB như giải đủ mọi tủ của vùng đó", kq.Loi.Count == 0 && soTu >= 5 && kt.N == kq.N && Math.Abs(kt.PB - kq.PB) < 1e-9 && kt.TuHong == kq.TuHong, Loi(kq) + " " + soTu + " tủ, " + kq.N + "/" + kt.N + " đầu, " + kq.PB + " / " + kt.PB);
        GiaiMang.VungMax = 1; try { kq = GiaiMang.Giai(b.m, Dv(60, 5)); } finally { GiaiMang.VungMax = 120; }
        // 32 đầu, (a) và (b) cùng một đầu ⇒ 31 vùng ứng viên của (c)
        k.Dung("chưa thử: 31 ứng viên, giới hạn 1 vùng ⇒ 30, không vùng lỗi", kq.VungChuaThu == 30 && kq.VungLoi == 0, kq.VungChuaThu + ", lỗi " + kq.VungLoi);
        GiaiMang.VungMax = 0; try { kq = GiaiMang.Giai(b.m, Dv(60, 5)); } finally { GiaiMang.VungMax = 120; } k.Dung("chưa thử: giới hạn 0 vùng ⇒ 31", kq.VungChuaThu == 31, kq.VungChuaThu + "");
        kq = GiaiMang.Giai(b.m, Dv(60, 5)); k.Dung("chưa thử: giải hết ⇒ 0", kq.VungChuaThu == 0, kq.VungChuaThu + "");
        GiaiMang.VungMax = 1; try { kq = GiaiMang.Giai(b.m, Dv(60, 5)); } finally { GiaiMang.VungMax = 120; }
        k.Dung("vùng (c): bị cắt bởi giới hạn thì cảnh báo", Co(kq.CanhBao, "chỉ giải đủ 1 vùng"), string.Join(" | ", kq.CanhBao.ToArray()));
        foreach (DoanMang d in b.m.Doan) if (d.Dn == 25 && b.m.Nut[d.Toi].Y > 10) d.Dn = 0;
        kq = GiaiMang.Giai(b.m, Dv(60, 5));
        // vùng lấy từ 16 đầu phía trái đều chứa đầu cuối nhánh của mình (ống chưa có DN); phía phải 16 đầu giải được
        k.Dung("chưa thử: vùng không giải được cũng tính là chưa có kết quả", kq.VungChuaThu == 16 && kq.VungLoi == 16, kq.VungChuaThu + ", lỗi " + kq.VungLoi);
        k.Dung("vùng (c): vùng không giải được thì báo, không bỏ im lặng", kq.Loi.Count == 0 && Co(kq.CanhBao, "vùng không giải được"), Loi(kq) + " / " + string.Join(" | ", kq.CanhBao.ToArray()));
    }

    // lưới: ống chính, ống góp dọc x, nhánh nối hai ống; nhánh bước 3 m, đầu bước 3 m
    static void Luoi(M b, int ng, int hang, int cot, int dn, int gop, int phia, double z = 0)
    {
        int a = ng, t = -1;
        for (int i = 0; i < hang; i++)
        {
            int c = b.Nut(3 * i, 0, z), g = b.Nut(3 * i, phia * 3 * cot, z); b.Ong(a, c, 100); a = c; double[] dau = new double[cot]; for (int j = 0; j < cot; j++) dau[j] = 1.5 + 3 * j;
            b.Ong(b.Nhanh(c, 3 * i, 0, 0, phia, dau, dn, z), g, dn); if (t >= 0) b.Ong(t, g, gop); t = g;
        }
    }
    // PB lớn nhất khi lấy vùng N đầu theo C07 từ LẦN LƯỢT mọi đầu (có hoành độ từ x0 trở đi), mỗi vùng giải riêng: không qua bước chọn vùng của bộ giải
    static double NangNhat(M b, DauVaoMang dv, KetQuaMang kq, double x0 = -999, bool mang = false) // mang: quy ước ½Q đã bị giải mạng bác ⇒ vùng nào giải mạng ra áp cao hơn bơm, hoặc nặng hơn vùng đã chọn ở cả hai cách, mới là thiếu
    {
        List<int> dau = b.Dau(); double lon = 0, q1 = dv.Q1; dv.Q1 = kq.Q1; dv.CachVung = "DaGiac"; dv.DaGiac = new List<double[]> { new double[] { -999, -999 }, new double[] { 999, -999 }, new double[] { 999, 999 }, new double[] { -999, 999 } };
        foreach (int h in dau.FindAll(delegate(int d) { return b.m.Nut[d].X > x0; }))
        {
            HashSet<int> vung = new HashSet<int>(VungTinh.ThuTuC07(b.m, h, dau, b.m.NutNguon).GetRange(0, kq.N));
            foreach (int d in dau) b.m.Nut[d].Loai = vung.Contains(d) ? LoaiNut.DauPhun : LoaiNut.Thuong;
            KetQuaMang r = GiaiMang.Giai(b.m, dv); lon = Math.Max(lon, mang && !double.IsNaN(r.PBMang) ? Math.Max(r.PBMang, Math.Min(r.PB, r.PBMang / kq.PBMang * kq.PB)) : r.PB);
        }
        foreach (int d in dau) b.m.Nut[d].Loai = LoaiNut.DauPhun;
        dv.Q1 = q1; dv.CachVung = "TuDong"; dv.DaGiac = null; return lon;
    }
    static void LuoiVong(ThuKiem k)
    {
        // vòng DN80 16 × 12 m, 5 cột nhánh cụt DN32, 50 đầu: vùng nặng nhất theo ½Q không hơn khi giải mạng, vùng nặng kế tiếp thì hơn ở cả hai cách: không được bỏ
        for (int vao = 0; vao < 5; vao++)
        {
            M b = new M(); b.m.NutNguon = b.Nut(3 * vao, -30, 0, LoaiNut.Nguon); int[] d = new int[5], t = new int[5]; double[] d1 = { 1.5 };
            for (int i = 0; i < 5; i++) { d[i] = b.Nut(3 * i, 0); t[i] = b.Nut(3 * i, 12); if (i > 0) { b.Ong(d[i - 1], d[i], 80); b.Ong(t[i - 1], t[i], 80); } }
            foreach (int p in new int[] { 0, 4 }) { int x = p == 0 ? -2 : 14, e = b.Nut(x, 0), f = b.Nut(x, 12); b.Ong(d[p], e, 80); b.Ong(e, f, 80); b.Ong(f, t[p], 80); }
            b.Ong(b.m.NutNguon, d[vao], 100);
            for (int i = 0; i < 5; i++) { b.Nhanh(d[i], 3 * i, 0, 0, -1, D4, 32); b.Nhanh(d[i], 3 * i, 0, 0, 1, d1, 32); b.Nhanh(t[i], 3 * i, 12, 0, -1, d1, 32); b.Nhanh(t[i], 3 * i, 12, 0, 1, D4, 32); }
            DauVaoMang dv = Dv(90, 5); KetQuaMang kq = GiaiMang.Giai(b.m, dv); double lon = NangNhat(b, dv, kq, -999, true); string pa = string.Join(" | ", kq.PhuongAnDauChuDao.ToArray());
            k.Dung("vùng (c): vòng 50 đầu, nguồn ở nhánh " + vao + ": không vùng nào nặng hơn ở cả hai cách, bơm đủ áp mọi vùng theo giải mạng", kq.Loi.Count == 0 && kq.CachGiai == "b212" && lon > 0 && kq.PB >= lon * (1 - 1e-6), Loi(kq) + " " + kq.PB + " / " + lon + " " + pa);
        }
        // nhánh của lưới được cấp từ hai phía: đầu bất lợi nhất ở giữa nhánh, không phải đầu mút của cây đường ngắn nhất
        foreach (bool gm in new bool[] { false, true }) foreach (int[] c in new int[][] { new int[] { 12, 8, 40, 80 }, new int[] { 12, 8, 32, 80 }, new int[] { 10, 10, 32, 100 } })
        {
            string g = " lưới " + c[0] + " nhánh DN" + c[2] + " × " + c[1] + " đầu, ống góp DN" + c[3] + (gm ? ", giải mạng" : ", ½ Q"); M b = new M(); b.m.NutNguon = b.Nut(-5, 0, 0, LoaiNut.Nguon); Luoi(b, b.m.NutNguon, c[0], c[1], c[2], c[3], 1);
            DauVaoMang dv = Dv(60, 5); dv.LuonGiaiMang = gm; KetQuaMang kq = GiaiMang.Giai(b.m, dv); bool bac = kq.PhuongAnDauChuDao.Exists(delegate(string s) { return s.Contains("giải mạng thật thì"); }); double lon = NangNhat(b, dv, kq, -999, bac), pb = kq.PB;
            k.Dung("vùng (c): không vùng nào nặng hơn," + g, kq.Loi.Count == 0 && lon > 0 && pb >= lon * (1 - 1e-6) && kq.VungChuaThu == 0, Loi(kq) + " " + pb + " / " + lon + (bac ? " cả hai cách" : "") + ", chưa thử " + kq.VungChuaThu);
        }
        {
            // 800 đầu, giải mạng chỉ thử được vài chục vùng: vẫn phải tìm ra đầu nặng ở giữa nhánh (đầu mút thấp hơn gần nửa), và nói rõ là chưa thử hết. Nhánh xa nhất của lưới đều là nhánh nặng nhất
            M b = new M(); b.m.NutNguon = b.Nut(-5, 0, 0, LoaiNut.Nguon); Luoi(b, b.m.NutNguon, 40, 20, 25, 80, 1); DauVaoMang dv = Dv(60, 5); dv.LuonGiaiMang = true;
            KetQuaMang kq = GiaiMang.Giai(b.m, dv); double lon = NangNhat(b, dv, kq, 113);
            k.Dung("vùng (c): lưới 800 đầu, bị cắt số vùng vẫn tìm ra đầu giữa nhánh", kq.Loi.Count == 0 && lon > 0 && kq.PB >= lon * 0.995 && kq.VungChuaThu > 700 && Co(kq.CanhBao, "chỉ giải đủ"), Loi(kq) + " " + kq.PB + " / " + lon + ", chưa thử " + kq.VungChuaThu);
        }
        // tầng dưới là lưới lớn (áp ước lượng cao hơn thật nhiều), tầng trên 24 đầu trên ống nhỏ, có hoặc không có ống chính khép vòng: lưới không được chiếm hết lượt thử của tầng trên
        foreach (bool gm in new bool[] { false, true }) foreach (bool vong in new bool[] { false, true })
        {
            string g = (vong ? " ống chính khép vòng" : " mạng cụt") + (gm ? ", giải mạng" : ", ½ Q"); M b = new M(); int ng = b.Nut(-5, 0, 0, LoaiNut.Nguon); b.m.NutNguon = ng; Luoi(b, ng, 40, 20, 32, 80, 1); Luoi(b, ng, 40, 20, 32, 80, -1);
            List<int> luoi = b.Dau(); b.Tang(60); int a = b.Nut(-5, 0, 60), dau = a; b.Ong(ng, a, 65);
            for (int i = 0; i < 6; i++) { int c = b.Nut(3 * i, 0, 60); b.Ong(a, c, 65); a = c; b.Nhanh(c, 3 * i, 0, 0, 1, D4, i == 3 ? 25 : 32, 60); }
            if (vong) { int c = b.Nut(15, -3, 60), d = b.Nut(-5, -3, 60); b.Ong(a, c, 65); b.Ong(c, d, 65); b.Ong(d, dau, 65); }
            DauVaoMang dv = Dv(60, 5); dv.LuonGiaiMang = gm; KetQuaMang kq = GiaiMang.Giai(b.m, dv); foreach (int h in luoi) b.m.Nut[h].Loai = LoaiNut.Thuong; KetQuaMang tren = GiaiMang.Giai(b.m, dv);
            k.Dung("vùng (c): lưới lớn ở tầng dưới, tầng trên" + g + ": PB không thấp hơn khi chỉ có tầng trên", kq.Loi.Count == 0 && tren.Loi.Count == 0 && kq.PB >= tren.PB - 1e-9 && kq.VungChuaThu > 0 && Co(kq.CanhBao, "chỉ giải đủ"), Loi(kq) + Loi(tren) + " " + kq.PB + " / " + tren.PB + ", chưa thử " + kq.VungChuaThu);
        }
    }

    // chung mạch ba tủ trở lên: ít lượt giải thì thử đủ, nhiều thì lượt đầu mỗi vùng chỉ thử vài tủ; kết quả đều phải bằng thử đủ mọi tủ
    static KetQuaMang DuTu(MangOng m, DauVaoMang dv) { GiaiMang.TuThu = 999; try { return GiaiMang.Giai(m, dv); } finally { GiaiMang.TuThu = 2; } }
    static void TuCungDuong(ThuKiem k)
    {
        // 10 cụm 9 đầu (30 đầu cuối nhánh) trên ống chính DN100, ống cấp cụm DN40; một tủ rẽ ở chân cụm đầu (đi chung ống DN40 với cụm đó), hai nhánh DN50 riêng dài 45 m ở cuối ống chính, mỗi nhánh 1 hoặc 6 tủ
        foreach (int moi in new int[] { 1, 6 })
        {
            string g = (2 * moi + 1) + " tủ chung mạch: "; M b = new M(); int a = b.Nut(0, 0, 0, LoaiNut.Nguon); b.m.NutNguon = a;
            for (int c = 0; c < 10; c++)
            {
                double x = 20 * c + 10, y = c == 0 ? 10 : 12; int p = b.Nut(x, 0), e = b.Nut(x, y); b.Ong(a, p, 100); a = p; b.Ong(p, e, 40);
                if (c == 0) b.Ong(e, b.Nut(9, y, 1.2, LoaiNut.Hong), 50).NhanhHong = true;
                for (int i = 0; i < 3; i++) { if (i > 0) { int n = b.Nut(x, y + 3 * i); b.Ong(e, n, 40); e = n; } b.Nhanh(e, x, y + 3 * i, 1, 0, new double[] { 1.5, 4.5, 7.5 }, 32); }
            }
            foreach (int h in new int[] { 1, -1 }) { int u = b.Nut(190, 45 * h); b.Ong(a, u, 50).NhanhHong = true; for (int i = 0; i < moi; i++) b.Ong(u, b.Nut(191 + i, 45 * h, 1.2, LoaiNut.Hong), 50).NhanhHong = true; }
            DauVaoMang dv = Dv(60, 5); dv.Hong = Hong(false); KetQuaMang kq = GiaiMang.Giai(b.m, dv), du = DuTu(b.m, dv);
            k.Dung(g + "vùng đi chung ống nhỏ với tủ của nó, PB như thử đủ mọi tủ", kq.Loi.Count == 0 && Math.Abs(kq.PB - du.PB) < 1e-9 && kq.TuHong == du.TuHong, Loi(kq) + " " + kq.PB + " / " + du.PB);
            k.So(g + "Qbom như thử đủ mọi tủ", kq.Qbom, du.Qbom, 1e-9);
        }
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

    // Hai lược quay mặt vào nhau, lưới đầu 3 × 3 m: ống chính x = 0 và x = 12, mỗi bên 4 nhánh y = 0, 3, 6, 9, đầu cách ống chính 1,5 và 4,5 m. Gặp nhau ở J(6; −3) → nguồn (6; −9).
    // Mọi ống coi như không tổn thất (K_T = 1e13), trừ J → nguồn (6 m, K_T 100 ⇒ A = 6e-4) và ống J → lược trái (6 m, K_T ktTrai). kDau(x, y): K từng đầu. dao: dựng theo thứ tự ngược
    static M HaiLuoc(Func<double, double, double> kDau, double ktTrai = 1e13, double goc = 0, bool lat = false, bool dao = false)
    {
        M b = new M(goc, lat); int ng = b.Nut(6, -9, 0, LoaiNut.Nguon), j = b.Nut(6, -3); b.m.NutNguon = ng; b.Ong(ng, j, 100).KtGhiDe = 100;
        foreach (int phia in dao ? new int[] { 1, 0 } : new int[] { 0, 1 })
        {
            double x = 12 * phia, u = 1 - 2 * phia; int a = b.Nut(x, -3); b.Ong(j, a, 100).KtGhiDe = phia == 0 ? ktTrai : 1e13; int[] c = new int[4];
            for (int i = 0; i < 4; i++) { c[i] = b.Nut(x, 3 * i); b.Ong(i == 0 ? a : c[i - 1], c[i], 100).KtGhiDe = 1e13; }
            for (int i = 0; i < 4; i++)
            {
                int t = c[dao ? 3 - i : i]; double y = 3 * (dao ? 3 - i : i);
                foreach (double l in new double[] { 1.5, 4.5 }) { double kd = kDau(x + u * l, y); if (!(kd > 0)) continue; int h = b.Nut(x + u * l, y, 0, LoaiNut.DauPhun); b.m.Nut[h].K = kd; b.Ong(t, h, 100).KtGhiDe = 1e13; t = h; }
            }
        }
        return b;
    }
    const double Q1L = 9 * 0.12, AN = 6e-4;      // q1 = Ω·i = 3 × 3 × 0,12; A của ống J → nguồn
    static int SoTrai(M b, KetQuaMang kq) { return kq.DauHoatDong.FindAll(delegate(int h) { return b.m.Nut[h].X < 6; }).Count; }
    static bool CungTap(KetQuaMang a, KetQuaMang b) { return new HashSet<int>(a.DauHoatDong).SetEquals(b.DauHoatDong); }

    // PB lớn nhất ở lược trái (ống cấp mất áp nhiều), Q lớn nhất ở lược phải (đầu K to cạnh đầu K nhỏ nên phun nhiều hơn)
    static void VungQ(ThuKiem k)
    {
        M b = HaiLuoc(delegate(double x, double y) { return x > 9 ? 8 : 4; }, 20); KetQuaMang kq = GiaiMang.Giai(b.m, Dv(36, 4)); double p1 = Q1L * Q1L / 16;
        if (!k.Dung("vùng cho Q: có, khác vùng cho PB", kq.Loi.Count == 0 && kq.VungQ != null, Loi(kq))) return;
        // trái: 4 đầu K4, Q = 4·q1, A trái = 6/(100 × 20) = 3e-3; phải: lấy từ đầu K8 sát ống chính: đầu K4 cuối nhánh, rồi 2 đầu K8 sát ống chính của nhánh kề ⇒ Q = 3·(2·q1) + q1
        k.So("vùng cho Q: PB của vùng trái, tính tay", kq.PB, p1 + 1.2 * (AN + 3e-3) * 16 * Q1L * Q1L, 1e-6); k.So("vùng cho Q: Q_CT của vùng trái", kq.Qct, 4 * Q1L, 1e-6); k.So("vùng cho Q: Qbom = 7·q1", kq.Qbom, 7 * Q1L, 1e-6);
        k.Dung("vùng cho Q: PB trái, Q phải, mỗi vùng 4 đầu", kq.N == 4 && SoTrai(b, kq) == 4 && kq.VungQ.N == 4 && SoTrai(b, kq.VungQ) == 0, kq.N + "/" + SoTrai(b, kq) + " " + kq.VungQ.N + "/" + SoTrai(b, kq.VungQ));
        k.So("vùng cho Q: Q của nó là Qbom", kq.VungQ.Qct, kq.Qbom, 1e-12); k.So("vùng cho Q: PB của nó, tính tay", kq.VungQ.PB, p1 + 1.2 * AN * 49 * Q1L * Q1L, 1e-6);
        k.Dung("vùng cho Q: không trỏ tiếp, có khoanh để vẽ", kq.VungQ.VungQ == null && kq.VungQ.DaGiacVung.Count >= 3);
        // vùng gọn ghép hai lược chỉ được Q ≈ 4,5 l/s, PB thấp hơn vì ống trái mang ít hơn ⇒ không đòi hơn
        k.Dung("vùng gọn: không vùng nào đòi hơn ⇒ null", kq.VungGon == null, kq.VungGon == null ? "" : kq.VungGon.PB + " " + kq.VungGon.Qbom);
        b = HaiLuoc(delegate(double x, double y) { return 4; }); kq = GiaiMang.Giai(b.m, Dv(36, 4));
        k.Dung("hai lược như nhau: vùng khác tập đầu nhưng Q bằng nhau ⇒ VungQ null; VungGon null", kq.Loi.Count == 0 && kq.VungQ == null && kq.VungGon == null, Loi(kq)); k.So("hai lược như nhau: Qbom = 4·q1", kq.Qbom, 4 * Q1L, 1e-6);
    }

    static void VungGon(ThuKiem k)
    {
        // trái K4, phải K8. C07 không bao giờ ghép hai lược: Q = 4·q1. Vùng gọn quanh đầu (4,5; 9): 3 đầu trái + đầu (7,5; 9) bên phải phun 2·q1
        foreach (double goc in new double[] { 0, 0.3, 1.5708, 2.9 }) foreach (bool lat in new bool[] { false, true })
        {
            string g = " (xoay " + goc + (lat ? ", lật" : "") + ")"; M b = HaiLuoc(delegate(double x, double y) { return x < 6 ? 4 : 8; }, 1e13, goc, lat, lat); KetQuaMang kq = GiaiMang.Giai(b.m, Dv(36, 4)); double p1 = Q1L * Q1L / 16;
            if (!k.Dung("vùng gọn: có" + g, kq.Loi.Count == 0 && kq.VungGon != null, Loi(kq))) continue;
            k.So("vùng gọn: PB của bơm vẫn theo C07" + g, kq.PB, p1 + 1.2 * AN * 16 * Q1L * Q1L, 1e-6); k.So("vùng gọn: Qbom của bơm vẫn theo C07" + g, kq.Qbom, 4 * Q1L, 1e-6);
            k.So("vùng gọn: Qbom = 3·q1 + 2·q1" + g, kq.VungGon.Qbom, 5 * Q1L, 1e-6); k.So("vùng gọn: PB tính tay" + g, kq.VungGon.PB, p1 + 1.2 * AN * 25 * Q1L * Q1L, 1e-6);
            k.Dung("vùng gọn: 4 đầu, 3 đầu K4 + 1 đầu K8" + g, kq.VungGon.N == 4 && kq.VungGon.DauHoatDong.FindAll(delegate(int h) { return b.m.Nut[h].K == 4; }).Count == 3 && kq.VungGon.Stt >= 36 - 1e-6 && kq.VungGon.DaGiacVung.Count >= 3, kq.VungGon.N + "");
        }
        // vùng 2 đầu, bên phải nhánh y = 3 K8, bên trái thiếu đầu (4,5; 6): mọi cặp K4 cùng PB, cùng Q = 2·q1. Gọn: đầu K4 cạnh nhánh K8 ghép với đầu K8 ⇒ q1 + 2·q1; chỉ các đầu gốc ở gần nguồn, xếp sau, cho ra số này nên phải lấy hết các vùng bằng PB
        foreach (bool dao in new bool[] { false, true })
        {
            KetQuaMang kh = GiaiMang.Giai(HaiLuoc(delegate(double x, double y) { return x == 4.5 && y == 6 ? 0 : x > 6 && y == 3 ? 8 : 4; }, 1e13, 0, false, dao).m, Dv(18, 2));
            k.Dung("vùng gọn: nhiều vùng bằng PB, dựng " + (dao ? "ngược" : "xuôi") + ": Qbom = 3·q1, của bơm 2·q1", kh.Loi.Count == 0 && kh.VungGon != null && Math.Abs(kh.VungGon.Qbom - 3 * Q1L) < 1e-6 && Math.Abs(kh.Qbom - 2 * Q1L) < 1e-6, Loi(kh) + " " + kh.Qbom + " / " + (kh.VungGon == null ? "null" : kh.VungGon.Qbom + ""));
        }
        // hơn hai tủ chung mạch (3 tủ: thử đủ; 33 tủ: lượt đầu thử vài tủ). PVT > p1 nên đường họng quyết định. Tủ trái ngay ống chính trái, ống J → trái A = 6/(100 × 200) = 3e-4; các tủ phải có nhánh riêng A = 3,5e-4:
        // chỉ có QVT thì tủ phải nặng hơn, thêm nước đầu phun thì tủ trái nặng hơn. C07: 4 đầu trái. Gọn: 3 đầu trái + 1 đầu phải;
        // ống J → trái mang 3·q1 + QVT nên áp tại J là p1 + A·(3·q1 + QVT)², đầu phải (K8) phun theo áp đó
        foreach (int soPhai in new int[] { 2, 32 })
        {
            string g = " (" + (soPhai + 1) + " tủ)"; M b = HaiLuoc(delegate(double x, double y) { return x < 6 ? 4 : 8; }, 200);
            Func<double, double, NutMang> tai = delegate(double x, double y) { return b.m.Nut.Find(delegate(NutMang n) { return Math.Abs(n.X - x) + Math.Abs(n.Y - y) < 1e-6; }); };
            int trai = b.Nut(-1, 9, 0, LoaiNut.Hong); DoanMang o = b.Ong(tai(0, 9).Id, trai, 50); o.KtGhiDe = 1e13; o.NhanhHong = true;
            for (int i = 0; i < soPhai; i++) { o = b.Ong(tai(12, 0).Id, b.Nut(15.5, 0, 0, LoaiNut.Hong), 50); o.KtGhiDe = 100; o.NhanhHong = true; }
            DauVaoMang dh = Dv(36, 4); dh.Hong = Hong(false); double pvt = HongBom.PvtTaiTu(dh.Hong), v = 5.2, q = Q1L, dTrai = 3e-4 * (3 * q + v) * (3 * q + v), qGon = 3 * q + 8 * Math.Sqrt(q * q / 16 + dTrai) + v; KetQuaMang kq = GiaiMang.Giai(b.m, dh);
            if (!k.Dung("vùng gọn, nhiều tủ: có" + g, kq.Loi.Count == 0 && kq.VungGon != null, Loi(kq) + " " + kq.PB + " " + kq.Qbom)) continue;
            k.So("vùng gọn, nhiều tủ: PB của bơm theo C07" + g, kq.PB, pvt + 1.2 * (3e-4 + AN) * (4 * q + v) * (4 * q + v), 1e-6); k.So("vùng gọn, nhiều tủ: Qbom của bơm = 4·q1 + QVT" + g, kq.Qbom, 4 * q + v, 1e-6);
            k.So("vùng gọn, nhiều tủ: PB tính tay" + g, kq.VungGon.PB, pvt + 1.2 * (dTrai + AN * qGon * qGon), 1e-6); k.So("vùng gọn, nhiều tủ: Qbom tính tay" + g, kq.VungGon.Qbom, qGon, 1e-6);
            k.Dung("vùng gọn, nhiều tủ: cả hai vùng lấy tủ trái" + g, kq.TuHong == trai && kq.VungGon.TuHong == trai, kq.TuHong + " " + kq.VungGon.TuHong);
        }
        // hết giờ ngay từ đầu: 16 đầu, trừ đầu của (a) ⇒ còn vùng chưa thử, không đối chiếu vùng gọn mà nói rõ
        GiaiMang.VungMs = -1; KetQuaMang kg; try { kg = GiaiMang.Giai(HaiLuoc(delegate(double x, double y) { return x < 6 ? 4 : 8; }).m, Dv(36, 4)); } finally { GiaiMang.VungMs = 10000; }
        k.Dung("vùng gọn: hết giờ thì báo chưa đối chiếu", kg.Loi.Count == 0 && kg.VungGon == null && kg.VungChuaThu > 0 && Co(kg.CanhBao, "Chưa đối chiếu vùng gọn"), Loi(kg) + " " + kg.VungChuaThu);
        // đa giác người dùng khoanh: không đối chiếu
        M bd = HaiLuoc(delegate(double x, double y) { return x < 6 ? 4 : 8; }); DauVaoMang dv = Dv(36, 4); dv.CachVung = "DaGiac"; dv.DaGiac = new List<double[]> { new double[] { 1, 4 }, new double[] { 5, 4 }, new double[] { 5, 10 }, new double[] { 1, 10 } };
        KetQuaMang kd = GiaiMang.Giai(bd.m, dv); k.Dung("vùng đa giác: VungQ, VungGon null, không có vùng chưa thử", kd.Loi.Count == 0 && kd.N == 4 && kd.VungQ == null && kd.VungGon == null && kd.VungChuaThu == 0, Loi(kd));

        // K ngẫu nhiên, thiếu đầu, ống có tổn thất (hạt lẻ: không tổn thất ⇒ nhiều vùng bằng PB nhau): xoay, lật, đảo thứ tự dựng ⇒ mọi số y nguyên
        int coQ = 0, coGon = 0; string lech = "";
        for (int hat = 0; hat < 60 && lech == ""; hat++)
        {
            Random r = new Random(hat); Dictionary<string, double> kd2 = new Dictionary<string, double>(); double[] ks = { 0, 4, 4, 6, 8, 8 };
            foreach (double x in new double[] { 1.5, 4.5, 7.5, 10.5 }) for (int i = 0; i < 4; i++) kd2[x + " " + 3 * i] = ks[r.Next(6)];
            double kt = r.Next(2) == 0 ? 40 : 1e9, s = 9 * r.Next(3, 7) - 1; double[] moc = null;
            for (int l = 0; l < 8 && lech == ""; l++)
            {
                M b = HaiLuoc(delegate(double x, double y) { return kd2[x + " " + y]; }, kt, new double[] { 0, 0.3, 1.5707963, 2.9 }[l / 2], l % 2 == 1, (l & 2) != 0); if (hat % 2 == 0) foreach (DoanMang d in b.m.Doan) if (d.KtGhiDe == 1e13) { d.KtGhiDe = double.NaN; d.Dn = d.L > 3.1 ? 65 : 32; }
                KetQuaMang kq = GiaiMang.Giai(b.m, Dv(s, 4)), q = kq.VungQ, v = kq.VungGon; if (kq.Loi.Count > 0) { lech = Loi(kq); break; }
                double[] so = { kq.PB, kq.Qbom, q == null ? 0 : q.PB, q == null ? 0 : q.Qbom, v == null ? 0 : v.PB, v == null ? 0 : v.Qbom, kq.VungChuaThu };
                if (q != null && (q.VungQ != null || CungTap(q, kq) || Math.Abs(q.Qbom - kq.Qbom) > 1e-9 || q.PB > kq.PB + 1e-9 || !(kq.Qct < kq.Qbom - 1e-9))) lech = "VungQ sai nghĩa";
                if (v != null && !(v.PB > kq.PB || v.Qbom > kq.Qbom)) lech = "VungGon không đòi hơn";
                if (l == 0) { moc = so; if (q != null) coQ++; if (v != null) coGon++; }
                for (int i = 0; i < so.Length; i++) if (!(Math.Abs(so[i] - moc[i]) <= 1e-8)) lech = "số thứ " + i + ": " + so[i] + " / " + moc[i];
                if (lech != "") lech = "hạt " + hat + " hướng " + l + ": " + lech;
            }
        }
        k.Dung("60 nhà ngẫu nhiên × 8 hướng: PB, Qbom, VungQ, VungGon như nhau", lech == "" && coQ > 10 && coGon > 10 && coGon < 60, lech + " có VungQ " + coQ + ", có VungGon " + coGon);
    }

    // H bơm chọn 15 m (làm tròn lên bội 5 m) lớn hơn cột áp tính 10,63 m ⇒ áp lớn nhất tính theo 15 m
    static void HTinhMax(ThuKiem k)
    {
        M b = HaiLuoc(delegate(double x, double y) { return 4; }); DauVaoMang dv = Dv(36, 4); dv.ZBom = -1; dv.ZNuoc = -2;      // P_H = −0,01; đầu phun cao hơn bơm 1 m
        KetQuaMang kq = GiaiMang.Giai(b.m, dv); double pNg = Q1L * Q1L / 16 + AN * 16 * Q1L * Q1L, pb = Q1L * Q1L / 16 + 1.2 * AN * 16 * Q1L * Q1L + 0.02;
        k.So("H tính áp lớn nhất: PB giữ nguyên", kq.PB, pb, 1e-6); k.So("H tính áp lớn nhất: 15 m", kq.HTinhMax, 0.15, 1e-12);
        k.So("H tính áp lớn nhất: bộ điều khiển tại trạm bơm = 0,15 − 0,01", kq.ApBoDieuKhien, 0.14, 1e-12); k.So("H tính áp lớn nhất: đầu phun = 0,15 − 0,01 − 0,01", kq.ApDauMax, 0.13, 1e-12);
        dv.ViTriBdk = "nguon"; k.So("H tính áp lớn nhất: bộ điều khiển tại nguồn = P nguồn + (0,15 − PB)", GiaiMang.Giai(b.m, dv).ApBoDieuKhien, pNg + 0.15 - pb, 1e-6);
        dv.HBomChon = 5; kq = GiaiMang.Giai(b.m, dv); k.Dung("H bơm người dùng nhập thấp hơn cần: lấy PB", kq.HTinhMax == kq.PB, kq.HTinhMax + ""); k.So("… bộ điều khiển tại nguồn = P nguồn", kq.ApBoDieuKhien, kq.PNguon, 1e-12);
        dv.HBomChon = 102; kq = GiaiMang.Giai(b.m, dv); k.Dung("H bơm nhập 102 m: đầu đúng 1,00 MPa, không vượt", Math.Abs(kq.ApDauMax - 1) < 1e-12 && kq.DsDauVuot.Count == 0, kq.ApDauMax + " " + kq.DsDauVuot.Count);
        dv.HBomChon = 104; kq = GiaiMang.Giai(b.m, dv); k.Dung("H bơm nhập 104 m: 1,02 MPa, cả 16 đầu vượt", Math.Abs(kq.ApDauMax - 1.02) < 1e-12 && kq.DsDauVuot.Count == 16, kq.ApDauMax + " " + kq.DsDauVuot.Count);
        // tủ ở 0 m, nước và bơm ở −10 m, H 55 m ⇒ đúng 0,45 MPa (cộng số thực ra 0,45000000000000007)
        M t = new M(); int ng = t.Nut(0, 0, 0, LoaiNut.Nguon); t.Ong(ng, t.Nut(10, 0, 0, LoaiNut.Hong), 80); t.m.NutNguonHong.Add(ng); DauVaoMang dt = new DauVaoMang(); dt.Hong = Hong(true); dt.ZBom = dt.ZNuoc = -10;
        foreach (double h in new double[] { 55, 56 }) { dt.HBomChon = h; kq = GiaiMang.Giai(t.m, dt); k.Dung("H bơm " + h + " m, tủ " + (h - 10) + " m: " + (h > 55 ? "vượt" : "không vượt") + " 0,45 MPa", kq.Loi.Count == 0 && Math.Abs(kq.ApTuMax - (h - 10) / 100) < 1e-12 && kq.DsTuVuot.Count == (h > 55 ? 1 : 0), Loi(kq) + " " + kq.ApTuMax + " " + kq.DsTuVuot.Count); }
        // họng riêng quyết định PB, bộ điều khiển tại nguồn sprinkler: đi từ bơm về = H + P_H − 1 m − cục bộ − ống về bơm
        M b2 = HaiPhia(); b2.m.NutNguonHong.Add(MachHong(b2, 50, false)); DauVaoMang d2 = Dv(60, 5); d2.Hong = Hong(true); d2.Hong.PLang = 0.8; d2.ZBom = -1; d2.ZNuoc = -2; d2.ViTriBdk = "nguon"; d2.VeBom.Add(new DoanVeBom { Dn = 80, L = 5 });
        kq = GiaiMang.Giai(b2.m, d2); double ve = 0; foreach (KqDoan d in kq.Doan) if (d.VeBom) ve += d.DeltaP;
        k.Dung("họng riêng quyết định PB", kq.Loi.Count == 0 && kq.PBVt > kq.PBSp && kq.PB == kq.PBVt, Loi(kq)); k.So("họng riêng: áp bộ điều khiển tại nguồn sprinkler, đi từ bơm về", kq.ApBoDieuKhien, Math.Ceiling(20 * kq.PBVt - 1e-6) / 20 - 0.01 - 0.01 - kq.PCB - ve, 1e-9);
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
            // P_H = −0,01; van cao hơn bơm 2,2 m
            double hTinh = Math.Max(kq.PB, Math.Ceiling(20 * kq.PB - 1e-6) / 20); k.So("chỉ họng: H tính áp lớn nhất = H bơm làm tròn lên 5 m" + g, kq.HTinhMax, hTinh, 1e-12); k.So("chỉ họng: áp lớn nhất tại tủ" + g, kq.ApTuMax, hTinh - 0.01 - 0.022, 1e-12);
            k.Dung("chỉ họng: không có vùng nào để so" + g, kq.VungQ == null && kq.VungGon == null && kq.VungChuaThu == 0);
            k.So("chỉ họng: Qbom = QVT" + g, kq.Qbom, 5.2, 1e-12); k.So("chỉ họng: bể 1 h (H.2.9)" + g, kq.WBe, 5.2 * 3.6, 1e-12); k.So("chỉ họng: áp tại van = PVT" + g, kq.ApHong, pvt, 1e-12);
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
                if (ca > 0) { int n2 = b.Nut(-20, 15); b.Ong(n2, c[5], 65); ao = b.Ong(n1, n2, ca == 1 ? 1 : 150); ao.L = 0.001; if (ca == 1) { ao.Khoa = MangOng.KHOA_NGUON_AO; ao.KtGhiDe = 1e13; } }
                DauVaoMang dv = Dv(100, 10); dv.LuonGiaiMang = gm; dv.DungA = b1; dv.LoaiOng = "han_dien"; KetQuaMang kq = GiaiMang.Giai(b.m, dv); pb[ca] = kq.PB;
                if (ca == 1) k.Dung("nguồn thứ hai: cạnh ảo không vào bảng đoạn, không vượt vận tốc" + g, kq.Loi.Count == 0 && !kq.Doan.Exists(delegate(KqDoan d) { return d.Doan == ao.Id; }) && kq.VMax < 20 && !Co(kq.CanhBao, "DN1"), Loi(kq) + " v " + kq.VMax);
            }
            k.Dung("nguồn thứ hai: PB thấp hơn một nguồn" + g, pb[1] > 0 && pb[1] < pb[0], pb[1] + " / " + pb[0]); k.So("nguồn thứ hai: như ống góp thật rất to" + g, pb[1], pb[2], 1e-4);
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

    // Hành lang dọc x, mỗi phòng một đầu, phòng cùng phía cách nhau 4 m, phía dưới lệch phía trên s: nhánh cạnh nhau là hai nhánh CÙNG phía ⇒ a_d = 4 với mọi s, mọi chiều dài nhánh, kể cả nhánh không quá 1 m (CapKe dễ nhầm với ống ngắn arm-over).
    // xien: ống chính chéo so với phương vuông góc của nhánh. sanh: thêm 2 nhánh × 2 đầu bước 4 m ⇒ a_n = 4
    static M HanhLang(double goc, int soPhong, double s, double tren, double duoi, double xien = 0, bool sanh = false)
    {
        M b = new M(goc); int t = b.Nut(0, 0);
        if (sanh) for (int i = 0; i < 2; i++) { int e = b.Nut(-4 - 4 * i, 0); b.Ong(i == 0 ? t : e - 3, e, 80); b.Nhanh(e, -4 - 4 * i, 0, 0, 1, new double[] { 2, 6 }); }
        for (int i = 0; i < soPhong; i++) for (int p = 0; p < 2; p++)
        {
            double x = 10 + 4 * i + s * p, y = x * Math.Tan(xien);
            int e = p == 1 && s == 0 ? t : b.Nut(x, y); if (e != t) b.Ong(t, e, 65); t = e; b.Nhanh(e, x, y, 0, p == 0 ? 1 : -1, new double[] { p == 0 ? tren : duoi });
        }
        return b;
    }
    static void PhongSoLe(ThuKiem k)
    {
        foreach (double goc in new double[] { 0, 0.5236, 1.5708, 2.9 })
        {
            string cb; M b;
            foreach (double s in new double[] { 0, 0.3, 1, 2, 3 }) foreach (double[] l in new double[][] { new double[] { 0.6, 0.6 }, new double[] { 0.8, 2 }, new double[] { 1, 1 }, new double[] { 1.2, 1.2 }, new double[] { 1.05, 1.05 }, new double[] { 1.1, 2 }, new double[] { 1.5, 1.5 }, new double[] { 3, 3 } })
            {
                string g = " so le " + s + ", nhánh " + l[0] + " / " + l[1] + " (xoay " + goc + ")"; b = HanhLang(goc, 10, s, l[0], l[1]);
                k.So("a_d: phòng hai bên hành lang" + g, VungTinh.BuocDau(b.m, b.Dau())[1], 4, 1e-9);
                List<string> kc = VungTinh.KiemKhoangCach(b.m, b.Dau(), 4); k.Dung("K13: phòng hai bên hành lang không phải hai nhánh kề" + g, kc.Count == 0, string.Join(" | ", kc.ToArray()));
            }
            foreach (double x in new double[] { 0.1745, -0.1745 }) { b = HanhLang(goc, 10, 1, 1.2, 1.2, x); k.So("a_d: phòng so le 1 m, ống chính chéo " + x + " (xoay " + goc + ")", VungTinh.BuocDau(b.m, b.Dau())[1], 4, 1e-9); }
            b = HanhLang(goc, 10, 1, 1.8, 1.8, 0, true); double[] bd = VungTinh.BuocDau(b.m, b.Dau()); k.So("a_n: sảnh bước 4 m (xoay " + goc + ")", bd[0], 4, 1e-9); k.So("a_d: a_n = 4, phòng so le 1 m, nhánh 1,8 m (xoay " + goc + ")", bd[1], 4, 1e-9);
            b = HanhLang(goc, 1, 1, 1.2, 1.2); k.Dung("a_d: chỉ hai phòng đối diện so le ⇒ tạm 3 m, có cảnh báo (xoay " + goc + ")", VungTinh.BuocDau(b.m, b.Dau(), out cb)[1] == 3 && cb.Contains("a_d"), cb);

            // hai ống chính cách nhau 4 m, nhánh 1 đầu của hai ống xen kẽ, quay mặt vào nhau: x = 0, 3, 6… là các nhánh cạnh nhau thật ⇒ a_d = 3
            b = new M(goc); int[] t = { b.Nut(-1, 0), b.Nut(-1, 4) }; b.Ong(t[0], t[1], 80);
            for (int i = 0; i < 10; i++) { int p = i % 2, e = b.Nut(3 * i, 4 * p); b.Ong(t[p], e, 65); t[p] = e; b.Nhanh(e, 3 * i, 4 * p, 0, 1 - 2 * p, new double[] { 1.2 }); }
            k.So("a_d: nhánh 1 đầu từ hai ống chính xen kẽ trong một phòng (xoay " + goc + ")", VungTinh.BuocDau(b.m, b.Dau())[1], 3, 1e-9);
        }
    }

    static string Bd(double[] b) { return SoVn.Viet(b[0], 4) + " × " + SoVn.Viet(b[1], 4); }
    // Phòng cách nhau 4 m, thêm đầu phun của hành lang nằm ngay trên ống chính ở giữa hai tê: đầu đó không phải một nhánh, a_d vẫn 4
    static void PhongHanhLang(ThuKiem k)
    {
        foreach (double goc in new double[] { 0, 0.5236, 1.5708, 2.9 })
        {
            foreach (bool motPhia in new bool[] { false, true }) foreach (double s in motPhia ? new double[] { 0 } : new double[] { 0, 1, 2 }) foreach (double l in new double[] { 0.6, 1.2, 2, 2.5, 3 })
            {
                M b = new M(goc); int t = b.Nut(0, 0, 0, LoaiNut.Nguon); b.m.NutNguon = t; double[] ds = s == 0 ? new double[] { 0, 2 } : s == 2 ? new double[] { 0, 1, 2 } : new double[] { 0, s, (4 + s) / 2 };
                for (int i = 0; i < 12; i++) foreach (double d in ds)
                {
                    bool dau = d == ds[ds.Length - 1] && s != 2 || s == 2 && d == 1; double x = 10 + 4 * i + d; int e = b.Nut(x, 0, 0, dau ? LoaiNut.DauPhun : LoaiNut.Thuong); b.Ong(t, e, 65); t = e; if (dau) continue;
                    if (d == 0) b.Nhanh(e, x, 0, 0, 1, new double[] { l }); if (d == s && !motPhia) b.Nhanh(e, x, 0, 0, -1, new double[] { l });
                }
                string g = (motPhia ? ", phòng một phía" : ", so le " + s) + ", nhánh " + l + " (xoay " + goc + ")", cb; double[] bd = VungTinh.BuocDau(b.m, b.Dau(), out cb);
                k.So("a_d: đầu hành lang trên ống chính" + g, bd[1], 4, 1e-9); List<string> kc = VungTinh.KiemKhoangCach(b.m, b.Dau(), 4); k.Dung("K13: đầu hành lang trên ống chính" + g, kc.Count == 0, string.Join(" | ", kc.ToArray()));
                if (l <= 1 && (motPhia || s > 0)) k.Dung("nhánh ≤ 1 m cạnh đầu hành lang: có câu báo kèm toạ độ" + g, cb.Contains("ống ngắn") && cb.Contains("; "), cb);
                if (goc != 0 || l != 2 || s != 0 || motPhia) continue;
                // tính tay: Ω = 60/6 = 10 ⇒ q1 = 1,2 l/s
                KetQuaMang kq = GiaiMang.Giai(b.m, Dv(60, 5)); k.Dung("đầu hành lang trên ống chính: vùng 60 m² có 6 đầu, q1 = 1,2 l/s", kq.Loi.Count == 0 && kq.N == 6 && Math.Abs(kq.Q1 - 1.2) < 1e-9, Loi(kq) + " n " + kq.N + ", q1 " + kq.Q1 + ", PB " + kq.PB);
            }
        }
        // K13 chỉ xét vùng tính: nhánh 0,8 / 2 m so le 2 m, phòng cùng phía cách đúng 4 m
        foreach (double s in new double[] { 60, 120, 240 })
        {
            M b = HanhLang(0, 12, 2, 0.8, 2); b.m.Nut[0].Loai = LoaiNut.Nguon; b.m.NutNguon = 0; KetQuaMang kq = GiaiMang.Giai(b.m, Dv(s, 5)); List<string> kc = kq.Loi.Count > 0 ? new List<string>() : VungTinh.KiemKhoangCach(b.m, kq.DauHoatDong, 4);
            k.Dung("K13: nhánh 0,8 / 2 m so le 2 m, vùng " + s + " m²", kq.Loi.Count == 0 && kc.Count == 0, Loi(kq) + string.Join(" | ", kc.ToArray()));
        }
    }

    // Ống ngắn ≤ 1 m rẽ hai phía một ống: nhánh thật có đầu so le (arm-over) hay phòng hai bên hành lang?
    static void OngNganSoLe(ThuKiem k)
    {
        foreach (double goc in new double[] { 0, 0.5236, 1.5708, 2.9 })
        {
            // 4 nhánh song song cách 3 m, mỗi nhánh 6 đầu bước b, ống ngắn so le hai phía: vẫn là nhánh thật ⇒ a_n = khoảng hai đầu kề, a_d = 3; ống nhánh to hơn ống ngắn 2 cấp cũng vậy
            foreach (double buoc in new double[] { 3, 2 }) foreach (int dn in new int[] { 32, 50 }) foreach (int nhanh in new int[] { 4, 1 })
            {
                M b = new M(goc); double[] ys = new double[nhanh]; for (int i = 0; i < nhanh; i++) ys[i] = 3 * i; List<int> c = b.Chinh(0, ys); string cb;
                for (int i = 0; i < nhanh; i++) for (int j = 0, a = c[i]; j < 6; j++) { double x = 1.5 + buoc * j; int e = b.Nut(x, 3 * i); b.Ong(a, e, dn); a = e; b.Nhanh(e, x, 3 * i, 0, j % 2 == 0 ? 1 : -1, new double[] { 0.4 }); }
                string g = " bước " + buoc + ", DN" + dn + ", " + nhanh + " nhánh (xoay " + goc + ")"; double[] bd = VungTinh.BuocDau(b.m, b.Dau(), out cb);
                if (nhanh > 1) { k.So("ống ngắn so le trên nhánh thật: a_n" + g, bd[0], Math.Sqrt(buoc * buoc + 0.64), 1e-9); k.Dung("ống ngắn so le trên nhánh thật: a_n đo đủ, không tạm" + g, !cb.Contains("Không đo được"), cb); }
                else k.Dung("ống ngắn so le, một nhánh đứng riêng: có câu báo kèm toạ độ" + g, cb.Contains("ống ngắn") && cb.Contains("; "), cb);
            }
            // hai phòng đối diện chung một tê, một nhánh không quá 1 m: khoảng qua ống chính dưới 3 m không được làm a_n; từ 3 m trở lên thì giữ
            foreach (double[] l in new double[][] { new double[] { 0.5, 2 }, new double[] { 0.8, 2 }, new double[] { 1.3, 1 }, new double[] { 1, 2.5 } })
            {
                string cb; M b = HanhLang(goc, 10, 0, l[0], l[1]); double[] bd = VungTinh.BuocDau(b.m, b.Dau(), out cb); double d = l[0] + l[1];
                k.Dung("phòng đối diện chung tê, nhánh " + l[0] + " / " + l[1] + " (xoay " + goc + "): a_n " + (d < 3 ? "tạm 3 m, có câu báo" : "= " + d), Math.Abs(bd[0] - Math.Max(3, d)) < 1e-9 && Math.Abs(bd[1] - 4) < 1e-9 && (d >= 3 || cb.Contains("a_n") && cb.Contains("ống ngắn")), Bd(bd) + " " + cb);
            }
            // chỉ hai phòng đối diện so le: a_n, a_d đều tạm, có câu báo
            foreach (double l in new double[] { 0.6, 1 }) { string cb; M b = HanhLang(goc, 1, 1, l, l); double[] bd = VungTinh.BuocDau(b.m, b.Dau(), out cb); k.Dung("hai phòng đối diện so le, nhánh " + l + " m: tạm 3 × 3 m, có câu báo (xoay " + goc + ")", bd[0] == 3 && bd[1] == 3 && cb.Contains("a_n, a_d") && cb.Contains("ống ngắn"), Bd(bd) + " " + cb); }
        }
        {
            // câu báo phải tới kq.CanhBao, toạ độ hai đầu của cặp đầu tiên; PB như nhánh so le 0 (cùng Ω)
            M b = HanhLang(0, 12, 1, 0.8, 0.8); b.m.Nut[0].Loai = LoaiNut.Nguon; b.m.NutNguon = 0; KetQuaMang kq = GiaiMang.Giai(b.m, Dv(60, 5));
            k.Dung("phòng nhánh 0,8 m so le 1 m: a_d = 4, câu báo vào kq.CanhBao kèm toạ độ", kq.Loi.Count == 0 && Math.Abs(kq.BuocD - 4) < 1e-9 && kq.BuocN == 3 && kq.CanhBao.Exists(delegate(string s) { return s.Contains("ống ngắn") && s.Contains("; 0,8)") && s.Contains("; -0,8)"); }), Loi(kq) + kq.BuocN + " × " + kq.BuocD + " PB " + kq.PB + " " + string.Join(" | ", kq.CanhBao.ToArray()));
        }
    }

    // hang nhánh dọc x cách nhau ad, mỗi nhánh soDau đầu bước an trên ống ngắn tay (soLe: đổi phía từng đầu)
    static M NhanhOngNgan(double goc, int hang, double ad, int soDau, double an, double tay, bool soLe)
    {
        M b = new M(goc); int c = b.Nut(0, -5, 0, LoaiNut.Nguon); b.m.NutNguon = c;
        for (int i = 0; i < hang; i++)
        {
            int e = b.Nut(0, ad * i), a = e; b.Ong(c, e, 80); c = e;
            for (int j = 0; j < soDau; j++) { double x = 1.5 + an * j; int r = b.Nut(x, ad * i); b.Ong(a, r, 32); a = r; b.Nhanh(r, x, ad * i, 0, soLe && j % 2 == 1 ? -1 : 1, new double[] { tay }); }
        }
        return b;
    }
    // Nhánh chỉ góp một đầu vào vùng tính vẫn là một nhánh: khoảng tới nhánh kề phải vào a_d và K13
    static void K13OngNgan(ThuKiem k)
    {
        foreach (double goc in new double[] { 0, 0.5236, 1.5708, 2.9 })
        {
            string g = " (xoay " + goc + ")";
            // vùng 60 m²: 4 đầu của một nhánh, 1 đầu của nhánh kia trên ống ngắn 0,4 m
            M b = NhanhOngNgan(goc, 2, 4.5, 4, 3, 0.4, false); DauVaoMang dv = Dv(60, 5); KetQuaMang kq = GiaiMang.Giai(b.m, dv); PhepKiem p = null;
            if (kq.Loi.Count == 0) { TrinhBayTl.DatTenNut(b.m, kq); TrinhBayTl.DienSo(kq, b.m, dv, null); p = kq.So.Kiem.Find(delegate(PhepKiem x) { return x.Ten.StartsWith("K13 "); }); }
            k.Dung("K13: hai nhánh cách 4,5 m, nhánh thứ hai góp một đầu trên ống ngắn 0,4 m ⇒ KHÔNG ĐẠT" + g, kq.N == 5 && p != null && p.Muc == MucDat.KhongDat && p.GiaTri.Contains("(giữa hai nhánh): 4,5 m"), Loi(kq) + " n " + kq.N + (p == null ? "" : ", " + p.Muc + " " + p.GiaTri));

            // đa giác trùm đầu thứ ba của mỗi nhánh trong 8 nhánh, đầu nằm ngay trên ống: hai đầu kề ở ngoài vùng
            M v = new M(goc); double[] ys = new double[8]; for (int i = 0; i < 8; i++) ys[i] = 4.5 * i; List<int> c = v.Chinh(0, ys); for (int i = 0; i < 8; i++) v.Nhanh(c[i], 0, ys[i], 1, 0, new double[] { 1.5, 4.5, 7.5, 10.5, 13.5 });
            v.m.Nut[0].Loai = LoaiNut.Nguon; v.m.NutNguon = 0; dv = Dv(60, 5); dv.CachVung = "DaGiac"; dv.Q1 = 1.2; dv.DaGiac = new List<double[]>();
            foreach (double[] q in new double[][] { new double[] { 6.5, -1 }, new double[] { 8.5, -1 }, new double[] { 8.5, 33 }, new double[] { 6.5, 33 } }) dv.DaGiac.Add(new double[] { q[0] * Math.Cos(goc) - q[1] * Math.Sin(goc), q[0] * Math.Sin(goc) + q[1] * Math.Cos(goc) });
            kq = GiaiMang.Giai(v.m, dv); List<string> kc = kq.Loi.Count > 0 ? new List<string>() : VungTinh.KiemKhoangCach(v.m, kq.DauHoatDong, 4);
            k.Dung("đa giác trùm một đầu giữa mỗi nhánh, 8 nhánh cách 4,5 m: a_d = 4,5 m, K13 báo đủ 7 khe" + g, kq.N == 8 && Math.Abs(kq.BuocD - 4.5) < 1e-9 && kc.Count == 7, Loi(kq) + " n " + kq.N + ", a_d " + kq.BuocD + ", K13 " + string.Join(" | ", kc.ToArray()));

            // một nhánh đứng riêng, hai đầu so le cách hơn 3 m: số tạm 3 m nhỏ hơn số đo ⇒ giữ số đo, có câu báo
            foreach (double tay in new double[] { 0.4, 0.9 })
            {
                double do_ = Math.Sqrt(3.6 * 3.6 + 4 * tay * tay); b = NhanhOngNgan(goc, 1, 3, 2, 3.6, tay, true); kq = GiaiMang.Giai(b.m, Dv(60, 5));
                k.Dung("một nhánh, hai đầu so le trên ống ngắn " + tay + " m, cách hơn 3 m: a_n giữ số đo, có câu báo" + g, kq.Loi.Count == 0 && Math.Abs(kq.BuocN - do_) < 1e-9 && kq.CanhBao.Exists(delegate(string s) { return s.Contains("ống ngắn") && s.Contains("cùng một nhánh") && s.Contains("; "); }), Loi(kq) + " a_n " + kq.BuocN + " " + string.Join(" | ", kq.CanhBao.ToArray()));
            }
        }
    }

    // Đường họng quyết định cột áp ⇒ nhiều vùng bằng PB, chỉ khác PB_sp
    static void HongQuyetDinh(ThuKiem k)
    {
        Func<M, KetQuaMang> giai = null; Func<double, DauVaoMang> vao = delegate(double s) { DauVaoMang d = Dv(s, 1); d.Hong = Hong(false); return d; };
        // trái: 4 đầu K4, ống cấp mất áp nhiều hơn ⇒ PB_sp lớn hơn; phải: nhánh y = 3 K lớn hơn, còn lại K4. Mọi vùng C07 2 đầu cho Q = 2·q1 ⇒ cùng PB. Vùng gọn K4 + K lớn chỉ lấy được từ đầu bên phải ⇒ (1 + K/4)·q1 + QVT.
        // Bên trái một đầu K lớn hơn một phần tỉ: PB trái nhỉnh hơn cỡ 1e-11, dưới mức coi là bằng nhau, để thứ tự xếp không do nhiễu số thực
        giai = delegate(M b) { int j = b.m.Nut.Find(delegate(NutMang n) { return n.Ke.Count == 3; }).Id; DoanMang o = b.Ong(j, b.Nut(6, -2.5, 0, LoaiNut.Hong), 50); o.KtGhiDe = 1e13; o.NhanhHong = true; return GiaiMang.Giai(b.m, vao(18)); };
        KetQuaMang kq;
        foreach (double kd in new double[] { 5, 6, 7, 8, 9, 10, 12 })
        {
            double q = (1 + kd / 4) * Q1L + 5.2; kq = giai(HaiLuoc(delegate(double x, double y) { return x < 2 ? (y > 5 ? 4 : 0) : x < 6 ? (y > 5 ? 4 * (1 + 1e-9) : 0) : y == 3 ? kd : 4; }, 20));
            k.Dung("họng quyết định: vùng gọn đòi hơn ở phía PB_sp nhỏ vẫn được báo (K " + kd + ")", kq.Loi.Count == 0 && kq.HongThang && Math.Abs(kq.Qbom - 2 * Q1L - 5.2) < 1e-6 && kq.VungGon != null && Math.Abs(kq.VungGon.Qbom - q) < 1e-6, Loi(kq) + " " + kq.HongThang + " Qbom " + kq.Qbom + " / " + (kq.VungGon == null ? "null" : kq.VungGon.Qbom + "") + ", đúng " + q);
        }

        // hai lược giống nhau, ống trái mất áp nhiều hơn: PB bằng nhau tới nhiễu số thực ⇒ vùng chọn phải là vùng PB_sp lớn (trái) ở mọi góc
        string lech = ""; double sp = 0;
        for (int g = 0; g < 40 && lech == ""; g++)
        {
            M b = HaiLuoc(delegate(double x, double y) { return 4; }, 20, 0.1571 * g, g % 2 == 1, g % 3 == 1); foreach (DoanMang d in b.m.Doan) if (d.KtGhiDe == 1e13) { d.KtGhiDe = double.NaN; d.Dn = 50; }
            b.m.Doan.Find(delegate(DoanMang d) { return d.KtGhiDe == 100; }).KtGhiDe = 20; int j = b.m.Nut.Find(delegate(NutMang n) { return n.Ke.Count == 3; }).Id; DoanMang o = b.Ong(j, b.Nut(6, -2.5, 0, LoaiNut.Hong), 50); o.KtGhiDe = 1e13; o.NhanhHong = true;
            kq = GiaiMang.Giai(b.m, vao(36)); if (kq.Loi.Count > 0 || !kq.HongThang) { lech = "góc " + g + ": " + Loi(kq) + kq.HongThang; break; }
            if (g == 0) sp = kq.PBSp; else if (Math.Abs(kq.PBSp - sp) > 1e-8) lech = "góc " + g + ": PB_sp " + kq.PBSp + " / " + sp + ", PB " + kq.PB;
        }
        k.Dung("họng quyết định: xoay, lật, đảo thứ tự dựng không đổi vùng chọn (PB_sp)", lech == "", lech);
    }

    // Hai cách lấy đầu cuối của vùng cho PB, PB_sp bằng hệt: giữ cách có K13 xấu hơn, không theo thứ tự nút.
    // Ống chính dọc x = 0, đầu hai phía ±1,5; hàng y = 3 thiếu đầu trái ⇒ lấy đầu trái ở hàng dưới thì hở 6 m
    static void K13KhiHoa(ThuKiem k)
    {
        foreach (bool lat in new bool[] { false, true }) foreach (bool dao in new bool[] { false, true })
        {
            M b = new M(0, lat); int a = b.Nut(0, -5, 0, LoaiNut.Nguon); b.m.NutNguon = a;
            for (int i = 0; i < 5; i++)
            {
                int c = b.Nut(0, 3.2 * i); b.Ong(a, c, 80); a = c;
                foreach (int p in dao ? new int[] { 1, -1 } : new int[] { -1, 1 }) if (i != 3 || p > 0) b.Nhanh(c, 0, 3.2 * i, p, 0, new double[] { 1.5, 4.5 });
            }
            string g = (lat ? ", lật" : "") + (dao ? ", đảo thứ tự" : ""), tat = ""; int xau = 0;
            foreach (double s in new double[] { 20, 30, 40, 50, 60, 70, 80, 90 }) { KetQuaMang kq = GiaiMang.Giai(b.m, Dv(s, 1)); int n = kq.Loi.Count > 0 ? -1 : VungTinh.KiemKhoangCach(b.m, kq.DauHoatDong, 4).Count; tat += n + " "; xau += n; }
            k.Chu("K13 khi hai cách lấy hoà nhau" + g, tat, K13Moc ?? (K13Moc = tat));
        }
    }
    static string K13Moc;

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

            // hành lang 30 phòng mỗi phòng một đầu, cách nhau 4 m; sảnh nhỏ 2 nhánh × 2 đầu không được quyết định bước của cả tầng
            foreach (bool quay in new bool[] { false, true }) foreach (double s in new double[] { 3, 2.5 })
            {
                b = new M(goc); int t = b.Nut(0, 0), c0 = t; string gs = ", sảnh bước " + s + " m" + (quay ? " quay ngang" : "") + g;
                for (int i = 0; i < 2; i++)
                {
                    int e = quay ? b.Nut(0, 6 + s * i) : b.Nut(2 + s * i, 0); b.Ong(c0, e, 80); c0 = e; if (!quay) t = e;
                    if (quay) b.Nhanh(e, 0, 6 + s * i, -1, 0, new double[] { 1.5, 1.5 + s }); else b.Nhanh(e, 2 + s * i, 0, 0, 1, new double[] { 1.5, 1.5 + s });
                }
                for (int i = 0; i < 15; i++) { int e = b.Nut(10 + 4 * i, 0); b.Ong(t, e, 65); t = e; foreach (int p in new int[] { 1, -1 }) b.Nhanh(e, 10 + 4 * i, 0, 0, p, new double[] { 1.2 }); }
                bd = VungTinh.BuocDau(b.m, b.Dau(), out cb); k.So("a_d: hành lang phòng một đầu" + gs, bd[1], 4, 1e-9);
                k.Dung("a_n: chỉ đo được ở 4 trong 34 đầu thì cảnh báo" + gs, Math.Abs(bd[0] - s) < 1e-9 && cb.Contains("a_n") && cb.Contains("4/34"), bd[0] + " " + cb);
            }

            // cũng hành lang đó, đầu phun không nằm thẳng cuối nhánh: hướng nhánh vẫn là hướng đoạn dài vào phòng
            for (int kieu = 0; kieu < 5; kieu++) foreach (bool sanh in new bool[] { false, true }) foreach (int phia in new int[] { 1, 2 })
            {
                string gs = new string[] { "quặt ngang 0,5 m", "ống đứng 0,3 m", "quặt ngang rồi ống đứng", "quặt ngang, nhánh chia hai đoạn ngắn hơn đoạn quặt", "đuôi dư 0,3 m quặt ngang sau đầu" }[kieu] + (sanh ? ", có sảnh quay ngang" : "") + (phia == 1 ? ", phòng một phía" : "") + g;
                b = new M(goc); int t = b.Nut(0, 0); if (sanh) for (int i = 0; i < 2; i++) { int e = b.Nut(0, 6 + 3 * i); b.Ong(t, e, 80); b.Nhanh(e, 0, 6 + 3 * i, -1, 0, new double[] { 1.5, 4.5 }); }
                for (int i = 0; i < 15; i++)
                {
                    double x = 10 + 4 * i; int e = b.Nut(x, 0); b.Ong(t, e, 65); t = e;
                    for (int p = 1; p >= 3 - 2 * phia; p -= 2)
                    {
                        int n = e; if (kieu == 3) { n = b.Nut(x, 0.4 * p); b.Ong(e, n, 25); int n2 = b.Nut(x, 0.8 * p); b.Ong(n, n2, 25); n = n2; }
                        int kh = b.Nut(x, 1.2 * p, 0, kieu == 4 ? LoaiNut.DauPhun : LoaiNut.Thuong); b.Ong(n, kh, 25); if (kieu == 1) { b.Ong(kh, b.Nut(x, 1.2 * p, -0.3, LoaiNut.DauPhun), 25); continue; }
                        if (kieu == 4) { b.Ong(kh, b.Nut(x + 0.3, 1.2 * p), 25); continue; }
                        int dc = b.Nut(x + 0.5, 1.2 * p, 0, kieu == 2 ? LoaiNut.Thuong : LoaiNut.DauPhun); b.Ong(kh, dc, 25); if (kieu == 2) b.Ong(dc, b.Nut(x + 0.5, 1.2 * p, -0.3, LoaiNut.DauPhun), 25);
                    }
                }
                k.So("a_d: hành lang phòng một đầu, " + gs, VungTinh.BuocDau(b.m, b.Dau(), out cb)[1], 4, 1e-9);
            }
        }
    }
}
