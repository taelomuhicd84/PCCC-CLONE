// Thu10_NhanDang.cs — nhận ống, đầu phun, tủ, ống đứng trên bản vẽ tổng hợp bắt chước các kiểu vẽ đã gặp (NhanDang.cs). Mỗi ca ứng một luật: gỡ luật đó thì ca hỏng.
using System;
using System.Collections.Generic;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class Thu10_NhanDang
{
    static readonly QuyUocNd QU = new QuyUocNd();

    class B
    {
        public NhanDang Nd = new NhanDang(QU);
        public NetNd Net(string layer, int mau, params double[] xy)
        {
            NetNd n = new NetNd(); n.Layer = layer; n.Mau = mau; n.X = new double[xy.Length / 2]; n.Y = new double[xy.Length / 2];
            for (int i = 0; i < n.X.Length; i++) { n.X[i] = xy[2 * i]; n.Y[i] = xy[2 * i + 1]; }
            Nd.Net.Add(n); return n;
        }
        public KhoiNd Khoi(string ten, double x, double y, double co)
        {
            KhoiNd b = new KhoiNd(); b.Ten = ten; b.X = x; b.Y = y; b.Co = co; Nd.Khoi.Add(b); return b;
        }
        public void Chu(double x, double y, double goc) { Chu(x, y, goc, 0); }
        public void Chu(double x, double y, double goc, int dn) { ChuNd c = new ChuNd(); c.X = x; c.Y = y; c.Goc = goc; c.Dn = dn; Nd.Chu.Add(c); }
        /// ống chính dọc x = 0 dài 20 m, nhanh nhánh ngang 9 m cách 3 m, mỗi nhánh 3 đầu phun
        public B Mang(string lChinh, int mChinh, string lNhanh, int mNhanh, string dau, int nhanh)
        {
            Net(lChinh, mChinh, 0, 0, 0, 20);
            for (int i = 0; i < nhanh; i++)
            {
                Net(lNhanh, mNhanh, 0, 1 + 3 * i, 9, 1 + 3 * i);
                for (int k = 1; k <= 3; k++) Khoi(dau, 3 * k, 1 + 3 * i, 0.4);
            }
            return this;
        }
        public B Chay() { Nd.Chay(); return this; }
        public int Ong { get { return Nd.Net.FindAll(delegate(NetNd n) { return n.Ong; }).Count; } }
        public int Dem(string nhan) { return Nd.Khoi.FindAll(delegate(KhoiNd b) { return b.Nhan == nhan; }).Count; }
    }

    static NetNd May(B b, string layer, int mau)
    {
        double[] xy = new double[24]; for (int i = 0; i < 12; i++) { xy[2 * i] = 5 + 6 * Math.Cos(i * Math.PI / 6); xy[2 * i + 1] = 8 + 6 * Math.Sin(i * Math.PI / 6); }
        NetNd n = b.Net(layer, mau, xy); n.Kin = true; n.Cong = 1; return n;
    }

    public static void Chay(ThuKiem k)
    {
        CoTrongTen(k); LayerDn(k); CungMau(k); LayerKhong(k); VoNghia(k); KhongCoSprinkler(k); TuVaTruc(k); NguoiDung(k); ChuThich(k); UngVien(k); CauChu(k); MuiChi(k); KhoiLa(k);
        PhuKien(k); BoLaBo(k); DamMay(k); TrucDoan(k); VongBao(k); NhanTrenMatBang(k); NhanMuiChi(k); CoCong(k); CapNuoc(k); TrucXa(k); DiemChen(k); TrucChac(k); CoTheoMui(k); SoCoSauLan(k); QuaMang(k);
    }

    static string Cb(B b) { return string.Join(" | ", b.Nd.CanhBao.ToArray()); }
    // có một câu báo chứa đủ các cụm
    static bool Bao(B b, params string[] co) { return b.Nd.CanhBao.Exists(delegate(string s) { foreach (string c in co) if (!s.Contains(c)) return false; return true; }); }
    static UngVien Uv(B b, string khoa) { return b.Nd.UngVien.Find(delegate(UngVien u) { return u.Khoa == khoa; }); }
    static TronNd Tron(B b, double x, double y, double r) { TronNd t = new TronNd(); t.X = x; t.Y = y; t.R = r; b.Nd.Tron.Add(t); return t; }
    static ChuCt ChuMb(string s, double x, double y) { ChuCt c = Chu(s, x, y); c.TrongKhung = true; return c; }

    static void PhuKien(ThuKiem k)
    {
        foreach (string ten in new string[] { "TE", "REDUCER", "CON THU", "HANGER", "TY TREO", "MUI TEN", "FLANGE", "MANG SONG", "COUPLING" })
        {
            B p = new B().Mang("DN80", 1, "DN25", 3, "SPRINKLER", 4); for (int i = 0; i < 12; i++) p.Khoi(ten, 1.5 + 3 * (i % 3), 1 + 3 * (i / 3), 0.2); p.Chay();
            k.Dung("ND14 phụ kiện \"" + ten + "\" lặp 12 lần trên ống: không là đầu phun, không cảnh báo", p.Dem("dau") == 12 && p.Nd.CanhBao.Count == 0, p.Dem("dau") + " đầu; " + Cb(p));
        }
        B b = new B().Mang("DN80", 1, "DN25", 3, "SPRINKLER", 4); for (int i = 0; i < 12; i++) b.Khoi("ZZ9", 1.5 + 3 * (i % 3), 1 + 3 * (i / 3), 0.3); b.Chay();
        k.Dung("ND14 tên lạ khác cỡ đầu phun đã có: vẫn tính, có câu báo đoán kèm tên và số cái", b.Dem("dau") == 24 && Bao(b, "đoán", "ZZ9 (12)") && !Bao(b, "SPRINKLER"), b.Dem("dau") + " đầu; " + Cb(b));
        foreach (string ten in new string[] { "SPK TREO", "ĐẦU TREO" })
        {
            B t = new B().Mang("DN80", 1, "DN25", 3, ten, 4); t.Chu(1, 1.3, 0); t.Chay();
            k.Dung("ND14 đầu phun treo \"" + ten + "\": là đầu phun, có câu báo đoán", t.Dem("dau") == 12 && Bao(t, "đoán", ten + " (12)"), t.Dem("dau") + " đầu; " + Cb(t));
        }
    }

    static void BoLaBo(ThuKiem k)
    {
        // nét trần đi qua tâm đầu phun, ống thật vẽ lệch 0,3 m
        B b = new B(); b.Net("ONG DN80", 1, 0, 0, 0, 20);
        for (int i = 0; i < 4; i++) { b.Net("0", 1, 0, 1 + 3 * i, 9, 1 + 3 * i); b.Net("ONG DN25", 3, 0, 1.3 + 3 * i, 9, 1.3 + 3 * i); for (int j = 1; j <= 3; j++) b.Khoi("SPRINKLER", 3 * j, 1 + 3 * i, 0.4); }
        b.Nd.NguoiDung["M:0|1"] = "khong"; b.Chay(); UngVien u = Uv(b, "M:0|1");
        k.Dung("ND15 người dùng bỏ kiểu nét đi qua tâm đầu phun: không lấy lại làm ống", b.Ong == 5 && b.Nd.Net.TrueForAll(delegate(NetNd n) { return n.Ong == (n.Layer != "0"); }), b.Ong + " ống");
        k.Dung("ND15 … bảng ghi đúng \"bỏ\"", u != null && u.Nhan == "khong" && !u.DaDung && u.NguoiDung);
        B c = new B().Mang("0", 1, "0", 1, "SPRINKLER", 4); NetNd ngat = c.Net("0", 1, 9, 1, 9.1, 1.2); ngat.Cong = 1; c.Chay();
        k.Dung("ND15 ký hiệu ngắt ống đã bỏ: lan theo kiểu nét không lấy lại", c.Ong == 5 && !ngat.Ong && ngat.Bo, c.Ong + " ống");
        B d = new B(); for (int i = 0; i < 5; i++) { d.Net("Ky hieu", 6, 0, 3 * i, 9, 3 * i); for (int j = 0; j < 3; j++) d.Khoi("ZZ1", 1 + 3 * j, 3 * i, 0.4); }
        for (int i = 0; i < 6; i++) d.Chu(1 + i, 0.2, 0); d.Nd.NguoiDung["M:Ky hieu|6"] = "khong"; d.Chay();
        k.Dung("ND15 bỏ kiểu nét có chữ DN sát bên: không nhận theo chữ", d.Ong == 0 && d.Dem("dau") == 0, d.Ong + " ống");
    }

    static void DamMay(ThuKiem k)
    {
        B b = new B().Mang("SCT - AB", 8, "DN25", 3, "SPRINKLER", 4); NetNd may = May(b, "SCT - AB", 8), cung = b.Net("SCT - AB", 8, 0, 20, 0.2, 20.2); cung.Cong = 1;
        b.Nd.NguoiDung["M:SCT - AB|8"] = "ong"; b.Chay();
        k.Dung("ND16 nhận kiểu nét là ống: đám mây cùng kiểu vẫn bỏ", b.Nd.Net[0].Ong && !may.Ong && may.Bo, b.Ong + " ống");
        k.Dung("ND16 … có đếm, có câu báo kèm vị trí", b.Nd.SoHinhBo == 1 && Bao(b, "1 đám mây", "(11; 8)"), Cb(b));
        k.Dung("ND16 … cung ngắn cùng kiểu thì theo người dùng: là ống", cung.Ong);
        B c = new B().Mang("SCT - AB", 8, "DN25", 3, "SPRINKLER", 4); May(c, "SCT - AB", 8); c.Nd.NguoiDung["L:SCT - AB"] = "khong"; c.Chay();
        k.Dung("ND16 bỏ cả layer: không báo đám mây", c.Nd.SoHinhBo == 0 && !Bao(c, "đám mây"), Cb(c));
        B d = new B().Mang("DN80", 1, "DN25", 3, "SPRINKLER", 4); May(d, "DN25", 3); May(d, "GHI CHU", 5); d.Chay();
        k.Dung("ND16 chỉ đếm đám mây cùng kiểu với ống", d.Nd.SoHinhBo == 1 && d.Ong == 5, d.Nd.SoHinhBo + "; " + Cb(d));
    }

    static void TrucDoan(ThuKiem k)
    {
        B b = new B().Mang("DN100", 1, "DN40", 3, "SPRINKLER", 4); TronNd nhanh = Tron(b, 9, 1, 0.1), chinh = Tron(b, 0, 0, 0.1); KhoiNd kh = b.Khoi("ZZ2", 9, 4, 0.3); kh.R = 0.15;
        b.Net("ONG", 5, 30, 0, 40, 0); TronNd chuaRo = Tron(b, 30, 0, 0.1); NetNd xd = b.Net("ONG", 5, 50, 0, 60, 0); xd.Dn = 32; TronNd theoXd = Tron(b, 50, 0, 0.1); b.Chay();
        k.Dung("ND17 vòng tròn, block tròn tên lạ ở cuối nhánh DN40: không là ống đứng", !nhanh.Dung && kh.Nhan == "", nhanh.Dung + " / " + kh.Nhan);
        k.Dung("ND17 vòng tròn ở đầu ống chính DN100, ở đầu ống chưa rõ cỡ: vẫn là ống đứng", chinh.Dung && chuaRo.Dung);
        k.Dung("ND17 cỡ ống theo XData: DN32 thì không", !theoXd.Dung);
        k.Dung("ND17 ống đứng do đoán: có câu báo kèm vị trí", Bao(b, "ống đứng", "đoán", "(0; 0)", "(30; 0)") && !Bao(b, "(9; 1)"), Cb(b));
        // đầu phun tròn ít bản trên nhánh vẽ cắt đoạn, layer không ghi cỡ
        B c = new B().Mang("ONG", 1, "ONG", 1, "SPRINKLER", 4);
        for (int i = 0; i < 3; i++) { c.Net("ONG", 1, 3 * i, 19, 3 * i + 3, 19); c.Khoi("ZZ2", 3 * i + 3, 19, 0.3).R = 0.15; }
        c.Net("ONG", 1, 30, 0, 40, 0); c.Net("ONG", 1, 40, 0, 40, 9); KhoiNd goc = c.Khoi("ZZ7", 40, 0, 0.2); goc.R = 0.1; c.Chay();
        k.Dung("ND17 block tròn có cái nằm giữa hai đoạn ống thẳng hàng: không là ống đứng, có câu báo", c.Dem("dung") == 1 && Bao(c, "ZZ2 (3)", "có thể là đầu phun"), c.Dem("dung") + "; " + Cb(c));
        k.Dung("ND17 block tròn ở góc hai ống: vẫn là ống đứng", goc.Nhan == "dung");
        // cỡ ghi bằng chữ, mọi ống một layer; nhánh y = 7 vẽ ngược và cắt đoạn, chữ chỉ ghi ở đoạn đầu; nhánh y = 10 không ghi cỡ
        B d = new B().Mang("ONG", 1, "ONG", 1, "SPRINKLER", 2); d.Net("ONG", 1, 3, 7, 0, 7); d.Net("ONG", 1, 6, 7, 3, 7); d.Net("ONG", 1, 6, 7, 9, 7); d.Net("ONG", 1, 0, 10, 9, 10);
        d.Chu(-0.3, 9, Math.PI / 2, 100); for (int i = 0; i < 3; i++) d.Chu(1.5, 1.3 + 3 * i, 0, 40); d.Chu(8.8, 1.55, 0, 100); d.Net("ONG", 1, 5, 1.7, 12, 1.7);
        TronNd dau = Tron(d, 0, 0, 0.1), n1 = Tron(d, 9, 1, 0.1), n3 = Tron(d, 9, 7, 0.1), n4 = Tron(d, 9, 10, 0.1); d.Khoi("ZZ2", 9, 4, 0.2).R = 0.1; d.Khoi("ZZ2", 9, 7, 0.2).R = 0.1; d.Chay();
        k.Dung("ND17 cỡ ghi bằng chữ: vòng tròn cuối nhánh DN40, kể cả nhánh cắt đoạn, không là ống đứng", !n1.Dung && !n3.Dung, n1.Dung + " / " + n3.Dung);
        k.Dung("ND17 … đầu ống chính DN100, đầu nhánh không ghi cỡ: vẫn là ống đứng", dau.Dung && n4.Dung);
        k.Dung("ND17 block tròn tên lạ ở cuối hai nhánh nhỏ: chỉ hai cái cũng nêu tên", d.Dem("dung") == 0 && Bao(d, "ZZ2 (2)", "có thể là đầu phun"), d.Dem("dung") + "; " + Cb(d));
        // trục đứng thật đặt giữa ống chính vẽ cắt đoạn
        foreach (string l in new string[] { "DN100", "ONG", "ONG ghi chữ" })
        {
            B e = new B(); string lo = l == "DN100" ? l : "ONG"; e.Net(lo, 1, 0, 0, 0, 10); e.Net(lo, 1, 0, 10, 0, 20); for (int i = 0; i < 4; i++) e.Net(lo, 1, 0, 1 + 3 * i, 9, 1 + 3 * i);
            if (l == "ONG ghi chữ") e.Chu(-0.3, 5, Math.PI / 2, 100); e.Khoi("ZZ7", 0, 10, 0.2).R = 0.1; e.Khoi("SPRINKLER", 3, 1, 0.4); e.Chay();
            if (l != "ONG") k.Dung("ND17 block tròn giữa ống chính cắt đoạn đã rõ DN100 (" + l + "): là ống đứng", e.Dem("dung") == 1, e.Dem("dung") + "; " + Cb(e));
            else k.Dung("ND17 … ống chưa rõ cỡ: không là ống đứng nhưng nêu tên", e.Dem("dung") == 0 && Bao(e, "ZZ7 (1)"), e.Dem("dung") + "; " + Cb(e));
        }
    }

    static void VongBao(ThuKiem k)
    {
        B b = new B().Mang("DN80", 1, "DN25", 3, "SPRINKLER", 4); for (int i = 0; i < 6; i++) { b.Net("DN25", 3, 0, 20 + 3 * i, 9, 20 + 3 * i); for (int j = 1; j <= 3; j++) b.Khoi("ZZ9", 3 * j, 20 + 3 * i, 4.2); }
        for (int i = 0; i < 2; i++) b.Khoi("BAN GHE", 1.5, 1 + 3 * i, 4); for (int i = 0; i < 9; i++) b.Khoi("BAN GHE", 100, 9 * i, 4);
        for (int i = 0; i < 4; i++) { b.Khoi("MAT BANG", 1.5, 1 + 3 * i, 1000); b.Khoi("VAN CHAN", 1.5, 1 + 3 * i, 4.2); } b.Chay();
        k.Dung("ND18 block to tâm nằm trên ống: không tự nhận nhưng nêu tên", b.Dem("dau") == 12 && Bao(b, "ZZ9 (18)", "có thể là đầu phun"), b.Dem("dau") + " đầu; " + Cb(b));
        k.Dung("ND18 … có dòng trong bảng để nhận", Uv(b, "K:ZZ9") != null && Uv(b, "K:ZZ9").So == 18);
        k.Dung("ND18 đồ đạc to vướng vài ống, mặt bằng, van: không nêu, không có dòng", !Bao(b, "BAN GHE") && !Bao(b, "MAT BANG") && !Bao(b, "VAN") && Uv(b, "K:BAN GHE") == null && Uv(b, "K:MAT BANG") == null && Uv(b, "K:VAN CHAN") == null, Cb(b));
        k.Dung("ND18 vòng bảo vệ R 2,1 m quanh hình 0,4 m: không tính vào cỡ block", NhanDang.LaVongBao(2.1, 0, 0.4) && NhanDang.LaVongBao(1, 0.1, 0.3));
        k.Dung("ND18 vòng nhỏ, vòng sát hình, vòng lệch tâm: là hình của block", !NhanDang.LaVongBao(0.9, 0, 0.1) && !NhanDang.LaVongBao(2.1, 0, 1.2) && !NhanDang.LaVongBao(2.1, 1, 0.4));
    }

    static void NhanTrenMatBang(ThuKiem k)
    {
        Func<string, List<MauCt>> moi = delegate(string ten) { List<MauCt> ds = new List<MauCt>(); for (int i = 0; i < 4; i++) for (int j = 1; j <= 3; j++) ds.Add(Mau(ten, 3 * j, 1 + 3 * i)); return ds; };
        const string HONG = "HỌNG NƯỚC CHỮA CHÁY VÁCH TƯỜNG";
        B b = new B().Mang("DN80", 1, "DN25", 3, "ZZ1", 4); b.Nd.DocChuThich(moi("ZZ1"), new List<ChuCt> { ChuMb(HONG, 4, 1) }); b.Chay();
        k.Dung("ND19 nhãn họng nước cạnh đầu phun trên mặt bằng: đầu phun vẫn là đầu phun", b.Dem("dau") == 12 && b.Dem("tu") == 0, b.Dem("dau") + " đầu, " + b.Dem("tu") + " tủ");
        B c = new B().Mang("DN80", 1, "DN25", 3, "SPRINKLER", 4); for (int i = 0; i < 6; i++) c.Khoi("COT1", 20, 5 * i, 0.4);
        c.Nd.DocChuThich(new List<MauCt> { Mau("COT1", 20, 5) }, new List<ChuCt> { ChuMb("ĐẦU PHUN HƯỚNG XUỐNG K=5.6", 21, 5) }); c.Chay();
        k.Dung("ND19 nhãn đầu phun cạnh block lạ trên mặt bằng: không đổi nghĩa block, có câu báo", c.Dem("dau") == 12 && Bao(c, "COT1"), c.Dem("dau") + " đầu; " + Cb(c));
        B r = new B().Mang("DN80", 1, "DN25", 3, "SPRINKLER", 4); r.Khoi("ZZ8", 20, 5, 0.9).TamPhu = true; r.Nd.DocChuThich(new List<MauCt> { Mau("ZZ8", 20, 5) }, new List<ChuCt> { ChuMb(HONG, 21, 5) }); r.Chay();
        k.Dung("ND19 tủ tên lạ, ống chưa chạm, chỉ có một nhãn cạnh: không tính nhưng có câu báo và dòng để nhận", r.Dem("tu") == 0 && Bao(r, "ZZ8 (tủ chữa cháy)") && Uv(r, "K:ZZ8") != null, Cb(r));
        // cùng một nhãn lặp lại thẳng cột (tủ các tầng cùng trục) không phải bảng chú thích; hai dòng khác nhau thẳng cột thì phải
        List<MauCt> m2 = new List<MauCt> { Mau("ZZ5", 98, 50), Mau("ZZ6", 98, 48) };
        B d = new B(); d.Khoi("ZZ5", 1, 1, 0.4); d.Khoi("ZZ6", 2, 1, 0.4); d.Nd.DocChuThich(m2, new List<ChuCt> { ChuMb(HONG, 100, 50), ChuMb(HONG, 100, 48) }); d.Chay();
        k.Dung("ND19 hai nhãn giống hệt nhau: không phải bảng chú thích", d.Dem("tu") == 0);
        B e = new B(); e.Khoi("ZZ5", 1, 1, 0.4); e.Khoi("ZZ6", 2, 1, 0.4); e.Nd.DocChuThich(m2, new List<ChuCt> { ChuMb("ĐẦU PHUN HƯỚNG LÊN K=8.0", 100, 50), ChuMb(HONG, 100, 48) }); e.Chay();
        k.Dung("ND19 bảng chú thích nằm trong khung (khung là cả bản vẽ), hai dòng thẳng cột: đọc được", e.Nd.Khoi[0].Nhan == "dau_len" && e.Nd.Khoi[1].Nhan == "tu", e.Nd.Khoi[0].Nhan + " / " + e.Nd.Khoi[1].Nhan);
        B f = new B(); f.Khoi("ZZ5", 1, 1, 0.4); f.Khoi("ZZ6", 2, 1, 0.4); f.Nd.DocChuThich(m2, new List<ChuCt> { ChuMb("ĐẦU PHUN HƯỚNG LÊN K=8.0", 100, 50), ChuMb(HONG, 103, 48) }); f.Chay();
        k.Dung("ND19 hai nhãn lệch cột: không", f.Nd.Khoi[0].Nhan == "" && f.Nd.Khoi[1].Nhan == "");
        // một tên hai nghĩa
        B g = new B(); g.Khoi("ZZ5", 1, 1, 0.4); List<MauCt> m3 = new List<MauCt> { Mau("ZZ5", 98, 50), Mau("ZZ5", 98, 48) };
        g.Nd.DocChuThich(m3, new List<ChuCt> { Chu("ĐẦU PHUN HƯỚNG LÊN K=8.0", 100, 50), Chu("TỦ CHỮA CHÁY", 100, 48) }); g.Nd.DocChuThich(m3, new List<ChuCt> { Chu("TỦ CHỮA CHÁY", 100, 48) }); g.Chay();
        k.Dung("ND19 bảng chú thích gán một tên vừa là đầu phun vừa là tủ: bỏ, có câu báo", g.Nd.Khoi[0].Nhan == "" && Bao(g, "hai nghĩa", "ZZ5"), g.Nd.Khoi[0].Nhan + "; " + Cb(g));
        // bảng chú thích nằm trong khung: một dòng tủ + dòng van, bình; hai dòng nằm ở hai cột
        foreach (bool haiCot in new bool[] { false, true })
        {
            B v = NhaTu(); List<MauCt> mv = new List<MauCt>(); foreach (KhoiNd x in v.Nd.Khoi) mv.Add(Mau(x.Ten, x.X, x.Y));
            mv.Add(Mau("ZZ8", 60, 10)); mv.Add(haiCot ? Mau("ZZ1", 70, 10) : Mau("VAN CHAN", 60, 8.5));
            v.Nd.DocChuThich(mv, new List<ChuCt> { ChuMb("TỦ CHỮA CHÁY VÁCH TƯỜNG", 61, 10), haiCot ? ChuMb("ĐẦU PHUN HƯỚNG LÊN K=5.6", 71, 10) : ChuMb("VAN CHẶN", 61, 8.5) }); v.Chay();
            k.Dung("ND19 bảng chú thích trong khung, " + (haiCot ? "hai dòng ở hai cột" : "một dòng tủ và một dòng van") + ": đọc được", v.Dem("tu") == 4 && (!haiCot || v.Dem("dau_len") == 8), v.Dem("tu") + " tủ, " + v.Dem("dau_len") + " đầu; " + Cb(v));
        }
        // chữ thẳng cột trên mặt bằng không làm chứng: cạnh cùng một block, chữ cỡ ống, block lệch cột
        foreach (string s in new string[] { "ZZ8|PHÒNG KỸ THUẬT|4", "ZZ5|DN25|4", "ZZ5|PHÒNG KỸ THUẬT|2.5" })
        {
            string[] p = s.Split('|'); B v = NhaTu(); v.Nd.DocChuThich(new List<MauCt> { Mau("ZZ8", 4, 5), Mau(p[0], p[2] == "4" ? 4 : 2.5, 9) }, new List<ChuCt> { ChuMb(HONG, 5, 5), ChuMb(p[1], 5, 9) }); v.Chay();
            k.Dung("ND19 nhãn họng nước thẳng cột với \"" + p[1] + "\" cạnh " + p[0] + " x = " + p[2] + ": không phải bảng chú thích", v.Dem("tu") == 0 && Bao(v, "ZZ8 (tủ chữa cháy)"), v.Dem("tu") + " tủ; " + Cb(v));
            k.Dung("ND19 … không nói ngược là có thể là đầu phun", !Bao(v, "ZZ8 (4)", "có thể là đầu phun"), Cb(v));
        }
        // chú thích trong khung nói tủ mà ống đi xuyên qua tâm ⇒ đầu phun; chú thích ngoài khung thì tin chữ, chỉ báo; ống dừng ở tâm tủ ⇒ tủ
        B tk = new B().Mang("DN80", 1, "DN25", 3, "ZZ1", 4); tk.Nd.DocChuThich(new List<MauCt> { Mau("ZZ1", 98, 50), Mau("ZZ6", 98, 48) }, new List<ChuCt> { ChuMb("TỦ CHỮA CHÁY", 100, 50), ChuMb("ĐẦU PHUN HƯỚNG LÊN", 100, 48) }); tk.Chay();
        k.Dung("ND19 chú thích trong khung ghi tủ, ống đi xuyên tâm: là đầu phun", tk.Dem("dau") + tk.Dem("dau_len") == 12 && tk.Dem("tu") == 0, tk.Dem("dau") + " đầu, " + tk.Dem("tu") + " tủ");
        B h = new B().Mang("DN80", 1, "DN25", 3, "ZZ1", 4); h.Nd.DocChuThich(new List<MauCt> { Mau("ZZ1", 98, 50) }, new List<ChuCt> { Chu("TỦ CHỮA CHÁY", 100, 50) }); h.Chay();
        k.Dung("ND19 chú thích ngoài khung ghi tủ, ống đi xuyên tâm: vẫn là tủ, có câu báo", h.Dem("tu") == 12 && h.Dem("dau") == 0 && Bao(h, "xuyên", "ZZ1 (8)"), h.Dem("dau") + " đầu, " + h.Dem("tu") + " tủ; " + Cb(h));
        B t = new B(); t.Net("DN80", 1, 0, 0, 0, 60); for (int i = 0; i < 12; i++) { t.Net("DN50", 2, 0, 5 * i, 4, 5 * i); t.Khoi("ZZ1", 4, 5 * i, 0.9); }
        t.Nd.DocChuThich(new List<MauCt> { Mau("ZZ1", 98, 50) }, new List<ChuCt> { Chu("TỦ CHỮA CHÁY", 100, 50) }); t.Chay();
        k.Dung("ND19 chú thích ghi tủ, ống nhánh dừng ở tâm tủ: vẫn là tủ", t.Dem("tu") == 12 && t.Dem("dau") == 0 && !Bao(t, "xuyên"), t.Dem("tu") + " tủ, " + t.Dem("dau") + " đầu; " + Cb(t));
    }
    // 4 tủ ZZ8 ở cuối nhánh DN50, 8 đầu phun ZZ1 trên nhánh DN25
    static B NhaTu()
    {
        B b = new B(); b.Net("DN80", 1, 0, 0, 0, 30);
        for (int i = 0; i < 4; i++) { b.Net("DN50", 2, 0, 5 * i, 4, 5 * i); b.Khoi("ZZ8", 4, 5 * i, 0.9); b.Net("DN25", 3, 0, 2 + 5 * i, 9, 2 + 5 * i); for (int j = 1; j <= 2; j++) b.Khoi("ZZ1", 3 * j, 2 + 5 * i, 0.4); }
        return b;
    }

    static DoanTho Doan(DuLieuQuet q, double x1, double y1, double x2, double y2)
    {
        DoanTho d = new DoanTho(); d.Khoa = "H" + q.Doan.Count + "#0"; d.X1 = x1; d.Y1 = y1; d.X2 = x2; d.Y2 = y2; d.Layer = "ONG"; d.Ky = "ONG|1|0"; q.Doan.Add(d); return d;
    }
    static ChuTho ChuDn(double x, double y, double goc, string s) { ChuTho c = new ChuTho(); c.X = x; c.Y = y; c.Goc = goc; c.Chu = s; c.Loai = "dn"; return c; }

    static void NhanMuiChi(ThuKiem k)
    {
        // ống chính x = 0, nhánh y = 4; chữ "DN100" cách nhánh 0,4 m, mũi chỉ vào ống chính
        DuLieuQuet q = new DuLieuQuet(); Doan(q, 0, 0, 0, 20); Doan(q, 0, 4, 9, 4); ChuTho c = ChuDn(1.5, 4.4, 0, "DN100"); q.Chu.Add(c); q.Chu.Add(ChuDn(6, 4.2, 0, "DN32"));
        NhanDang.DatChuDn(q, c, new List<MuiNd> { Mui(0, 0.02, 9, 0) });
        k.Dung("ND20 chữ có mũi chỉ vào ống: dời về đầu mũi, bỏ hướng chữ", q.Chu.Count == 2 && !q.Chu.Contains(c) && q.Chu[1].X == 0.02 && q.Chu[1].Y == 9 && double.IsNaN(q.Chu[1].Goc) && q.Chu[1].Chu == "DN100" && q.Chu[1].Loai == "dn", q.Chu.Count + " chữ, tại " + q.Chu[q.Chu.Count - 1].X);
        q = new DuLieuQuet(); Doan(q, 0, 0, 0, 20); c = ChuDn(1.5, 4.4, 0, "DN100"); q.Chu.Add(c); NhanDang.DatChuDn(q, c, new List<MuiNd> { Mui(0, 0.4, 9, 0), Mui(1, 0, 9, 0) });
        k.Dung("ND20 mũi không chạm ống (cách 0,4 m; tầng khác): giữ vị trí chữ", q.Chu.Count == 1 && q.Chu[0] == c && c.X == 1.5);
        q = new DuLieuQuet(); Doan(q, 0, 0, 0, 20); Doan(q, 5, 0, 5, 20); c = ChuDn(2, 30, 0, "DN100"); q.Chu.Add(c); NhanDang.DatChuDn(q, c, new List<MuiNd> { Mui(0, 0, 9, 0), Mui(0, 5.1, 9, 0), Mui(0, 9, 9, 0) });
        k.Dung("ND20 nhãn nhiều mũi: mỗi mũi chạm ống một chữ", q.Chu.Count == 2 && q.Chu[0].X == 0 && q.Chu[1].X == 5.1, q.Chu.Count.ToString());
    }

    static void CoCong(ThuKiem k)
    {
        // mỗi cỡ một layer: DN100, co cong trên layer DN80, DN80
        B b = new B().Mang("DN80", 2, "DN25", 3, "SPRINKLER", 4); b.Net("DN100", 1, -10.4, -0.4, -0.4, -0.4); NetNd co = b.Net("DN80", 2, -0.4, -0.4, 0, 0); co.Cong = 1;
        NetNd coHo = b.Net("DN80", 2, -10.4, -0.4, -10.8, 0); coHo.Cong = 1; NetNd tuong = b.Net("DN80", 2, 50, 0, 50.4, 0.4); tuong.Cong = 1; b.Net("TUONG", 8, 40, 0, 50, 0); b.Net("TUONG", 8, 50.4, 0.4, 50.4, 9); b.Chay();
        k.Dung("ND21 cung bo góc nối hai ống khác layer: là ống", co.Ong && !co.Bo);
        k.Dung("ND21 cung chỉ nối một ống, cung nối hai nét tường: vẫn bỏ", coHo.Bo && !coHo.Ong && tuong.Bo && !tuong.Ong);
        k.Dung("ND21 câu báo có số hình và vị trí", b.Nd.SoHinhBo == 2 && Bao(b, "2 đám mây", "(-10,4; -0,4)", "(50; 0)"), Cb(b));
    }

    static B NhaCap(string layer)
    {
        B b = new B(); b.Net(layer, 1, 0, 1, 0, 13); for (int i = 0; i < 5; i++) { b.Net("DN32", 5, -4, 1 + 3 * i, 9, 1 + 3 * i); for (int j = 1; j <= 3; j++) b.Khoi("SPRINKLER", 3 * j, 1 + 3 * i, 0.4); }
        return b.Chay();
    }
    static void CapNuoc(ThuKiem k)
    {
        foreach (string l in new string[] { "ONG CAP NUOC CHUA CHAY", "ỐNG CẤP NƯỚC PCCC", "ONG_CAP_NUOC_CHUA_CHAY" }) { B b = NhaCap(l); k.Dung("ND22 layer \"" + l + "\": là ống", b.Ong == 6 && b.Nd.CanhBao.Count == 0, b.Ong + " ống; " + Cb(b)); }
        B vt = NhaCap("ONG CAP NUOC VACH TUONG");
        k.Dung("ND22 \"ONG CAP NUOC VACH TUONG\": tên có TUONG vẫn phải nêu, có dòng để nhận", vt.Ong == 5 && Bao(vt, "ONG CAP NUOC VACH TUONG", "5 cụm") && Uv(vt, "M:ONG CAP NUOC VACH TUONG|1") != null, vt.Ong + " ống; " + Cb(vt));
        B c = NhaCap("ONG CAP NUOC");
        k.Dung("ND22 \"ONG CAP NUOC\" có thể là nước sinh hoạt: không tự nhận, nêu tên khi nối các cụm rời", c.Ong == 5 && Bao(c, "ONG CAP NUOC", "5 cụm"), c.Ong + " ống; " + Cb(c));
        k.Dung("ND22 … có dòng trong bảng để nhận", Uv(c, "M:ONG CAP NUOC|1") != null);
        foreach (string l in new string[] { "ONG CAP NUOC SINH HOAT", "ONG CAP DIEN CHUA CHAY", "ONG CAP TIN HIEU" }) { B b = NhaCap(l); k.Dung("ND22 layer \"" + l + "\": không là ống, không nêu", b.Ong == 5 && b.Nd.CanhBao.Count == 0, b.Ong + " ống; " + Cb(b)); }
    }

    static void TrucXa(ThuKiem k)
    {
        string[] c = { "TRỤC ĐỨNG XẢ DN50", "ỐNG ĐỨNG XẢ KIỂM TRA DN25", "ỐNG ĐỨNG CẤP NƯỚC SINH HOẠT DN50", "ỐNG ĐỨNG CẤP NƯỚC CHỮA CHÁY VÁCH TƯỜNG DN100", "TRỤC ĐỨNG CẤP NƯỚC, XEM CHI TIẾT ỐNG NHÁNH DN50", "TRỤC ĐỨNG DN100, ỐNG XẢ DN50",
            "ỐNG DN65 ĐẤU VÀO TRỤC ĐỨNG CẤP NƯỚC CHỮA CHÁY", "VAN CHẶN DN65 LẮP TRÊN ỐNG ĐỨNG CẤP NƯỚC CHỮA CHÁY", "HỌNG NƯỚC DN50 LẤY TỪ TRỤC CẤP NƯỚC CHỮA CHÁY", "ỐNG ĐỨNG CẤP NƯỚC CHỮA CHÁY, VAN CHẶN DN65",
            "TRỤC ĐỨNG CẤP NƯỚC, ỐNG NGANG DN65", "TRỤC ĐỨNG CẤP CHO TỦ CHỮA CHÁY, HỌNG DN50", "TRỤC ĐỨNG CẤP HỌNG NƯỚC VÁCH TƯỜNG DN100" };
        int[] dn = { 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, 0, 100 };
        for (int i = 0; i < c.Length; i++) k.So("ND23 cỡ ống đứng trong câu \"" + c[i] + "\"", NhanDang.DnTruc(c[i]), dn[i], 0);
        DuLieuQuet q = new DuLieuQuet(); foreach (double x in new double[] { 0, 20, 40, 60 }) { OngDungTho o = new OngDungTho(); o.X = x; q.OngDung.Add(o); }
        Doan(q, -9, 0, 0, 0).Dn = 100; Doan(q, 11, 0, 20, 0).Dn = 100; Doan(q, 20, 0, 20, 9).Dn = 65; Doan(q, 31, 0, 40, 0).Dn = 80; Doan(q, 51, 0, 60, 0);
        NhanDang.GanTruc(q, new List<MuiNd> { Mui(0, 0, 0.3, 50), Mui(0, 20, 0.3, 50), Mui(0, 40, 0.3, 65), Mui(0, 60, 0.3, 50) });
        k.Chu("ND23 … ngoài ra không câu báo nào lạ", KhacMui(q), "");
        k.Dung("ND23 cỡ theo mũi chỉ nhỏ hơn mọi ống nối từ 2 cấp: có câu báo; có ống nối kề cấp, chưa rõ cỡ thì không", q.OngDung[0].Dn == 50 && BaoMui(q).Count == 1 && BaoMui(q)[0].Contains("(0; 0)") && BaoMui(q)[0].Contains("DN50") && BaoMui(q)[0].Contains("DN100"), string.Join(" | ", BaoMui(q).ToArray()));
        // cỡ ống ghi bằng chữ: DN100 dọc ống chính, DN40 dọc nhánh; DN90 cùng cấp DN80
        foreach (int co in new int[] { 50, 80 })
        {
            q = new DuLieuQuet(); OngDungTho o = new OngDungTho(); q.OngDung.Add(o); Doan(q, 0, 0, 0, 20); Doan(q, 0, 1, 9, 1);
            q.Chu.Add(ChuDn(-0.3, 9, Math.PI / 2, "DN100")); q.Chu.Add(ChuDn(0.4, 1.3, 0, "DN40")); NhanDang.GanTruc(q, new List<MuiNd> { Mui(0, 0, 0.3, co) });
            k.Chu("ND23 … ngoài ra không câu báo nào lạ (mũi chỉ DN" + co + ")", KhacMui(q), "");
            k.Dung("ND23 ống ghi cỡ bằng chữ DN100, mũi chỉ DN" + co + (co == 50 ? ": có câu báo" : ": lệch một cấp, không báo"), o.Dn == co && BaoMui(q).Count == (co == 50 ? 1 : 0), string.Join(" | ", BaoMui(q).ToArray()));
        }
    }

    // câu báo cỡ ống đứng theo mũi chỉ nhỏ hơn ống nối, của lúc quét và của lúc dựng đồ thị
    static List<string> BaoMui(DuLieuQuet q)
    {
        List<string> ds = new List<string>(q.CanhBao); ds.AddRange(DungDoThi.Dung(q, DauVaoMang.MacDinhQuet()).CanhBao);
        return ds.FindAll(delegate(string s) { return s.Contains("theo chữ ở mũi chỉ"); });
    }

    // các câu báo còn lại ngoài câu của BaoMui và hai câu có sẵn của ca thử (không khai bảng tầng, chỉ một tầng)
    static string KhacMui(DuLieuQuet q)
    {
        List<string> ds = new List<string>(q.CanhBao); ds.AddRange(DungDoThi.Dung(q, DauVaoMang.MacDinhQuet()).CanhBao);
        ds.RemoveAll(delegate(string s) { return s.Contains("theo chữ ở mũi chỉ") || s.Contains("không có trong bảng tầng") || s.Contains("(mới quét một tầng)"); }); return string.Join(" | ", ds.ToArray());
    }

    static void TrucChac(ThuKiem k)
    {
        // ống chính DN100 bốn đầu mút; "100": tên ống đứng, ZZ4: block tròn tên lạ, ZZ5: người dùng nhận
        B b = new B(); b.Net("DN100", 1, 0, 0, 20, 0); b.Net("DN100", 1, 0, 5, 20, 5); KhoiNd ten = b.Khoi("100", 0, 0, 0.2), la = b.Khoi("ZZ4", 20, 0, 0.2), ng = b.Khoi("ZZ5", 0, 5, 0.2); la.R = ng.R = 0.1; b.Nd.NguoiDung["K:ZZ5"] = "dung"; b.Chay();
        k.Dung("ND25 ống đứng theo tên, do người dùng nhận: chắc chắn; block tròn tên lạ: máy đoán", ten.Nhan == "dung" && !ten.MayDoan && ng.Nhan == "dung" && !ng.MayDoan && la.Nhan == "dung" && la.MayDoan, ten.MayDoan + " / " + ng.MayDoan + " / " + la.MayDoan);
        // vòng tròn đoán: riêng; trùng chỗ ký hiệu chắc chắn thêm trước, thêm sau; có mũi chỉ "Trục đứng DN100"
        DuLieuQuet q = new DuLieuQuet(); NhanDang.ThemDung(q, "a", 0, 0, 0, 0.1, true); NhanDang.ThemDung(q, "b", 0, 5, 0, 0.1, false); NhanDang.ThemDung(q, "c", 0, 5, 0.01, 0.2, true); NhanDang.ThemDung(q, "d", 0, 9, 0, 0.1, true); NhanDang.ThemDung(q, "e", 0, 9, 0, 0.1, false);
        NhanDang.ThemDung(q, "f", 0, 15, 0, 0.1, true); NhanDang.GanTruc(q, new List<MuiNd> { Mui(0, 15, 0.2, 100) }); string s = ""; foreach (OngDungTho o in q.OngDung) s += o.Handle + (o.MayDoan ? "?" : "") + " ";
        k.Chu("ND25 vòng tròn trùng ký hiệu chắc chắn, có mũi chỉ trục đứng ⇒ chắc chắn; còn lại là đoán", s, "a? b d f ");
    }

    static void CoTheoMui(ThuKiem k)
    {
        // mọi ống một layer. Chữ DN100 của ống chính viết cạnh nhánh y = 1 (cách 0,3 m, gần cuối nhánh hơn chữ DN40), mũi chỉ vào ống chính; chữ DN40 của nhánh y = 4 viết cạnh chân ống chính, mũi chỉ vào nhánh
        foreach (string kieu in new string[] { "Leader", "mũi không chạm ống", "MLeader" })
        {
            B b = new B().Mang("ONG", 1, "ONG", 1, "SPRINKLER", 2); b.Chu(3, 1.3, 0, 40); b.Chu(8, 1.3, 0, 100); b.Chu(-0.3, 0.5, Math.PI / 2, 40); b.Chu(-0.3, 15, Math.PI / 2, 100);
            bool cham = kieu != "mũi không chạm ống"; b.Nd.Chu[1].Mui.Add(Mui(0, cham ? 0.02 : 0.5, 9, 0)); b.Nd.Chu[2].Mui.Add(Mui(0, 6, cham ? 4.1 : 6, 0));
            if (kieu == "MLeader") { b.Nd.ChuMl.AddRange(b.Nd.Chu); b.Nd.Chu.Clear(); b.Nd.NguoiDung["L:ONG"] = "ong"; }
            TronNd nhanh = Tron(b, 9, 1, 0.1), chinh = Tron(b, 0, 0, 0.1); b.Chay();
            k.Dung("ND26 cỡ ống có mũi chỉ (" + kieu + ") khi nhận ống đứng: " + (cham ? "đọc ở đầu mũi ⇒ cuối nhánh DN40 không, chân ống chính DN100 có" : "đọc ở nơi viết như cũ"), nhanh.Dung == !cham && chinh.Dung == cham, "cuối nhánh " + nhanh.Dung + ", chân ống chính " + chinh.Dung);
        }
    }

    static void SoCoSauLan(ThuKiem k)
    {
        // chân trục (0; 0) nối quãng 0–2 không ghi cỡ; chữ DN100 ở quãng 2–20 ⇒ quãng 0–2 cỡ DN100 do lan. DN50 kém DN100 ba cấp (65, 80, 100), DN80 kém một cấp
        foreach (int co in new int[] { 50, 80 })
        {
            DuLieuQuet q = new DuLieuQuet(); OngDungTho o = new OngDungTho(); q.OngDung.Add(o); Doan(q, 0, 0, 0, 2); Doan(q, 0, 2, 0, 20); q.Chu.Add(ChuDn(-0.3, 15, Math.PI / 2, "DN100"));
            NhanDang.GanTruc(q, new List<MuiNd> { Mui(0, 0, 0.3, co) }); List<string> ds = BaoMui(q);
            k.Dung("ND27 ống nối vào trục có cỡ DN100 do lan, mũi chỉ DN" + co + (co == 50 ? ": có câu báo kèm toạ độ" : ": lệch một cấp, không báo"), o.Dn == co && (co == 80 ? ds.Count == 0 : ds.Count == 1 && ds[0].Contains("(0; 0)") && ds[0].Contains("DN50") && ds[0].Contains("DN100")), ds.Count + " câu: " + string.Join(" | ", ds.ToArray()));
        }
        // layer DN100, chữ DN80 thắng layer: so mũi DN65 với DN80 (kém một cấp), không so với layer
        DuLieuQuet l = new DuLieuQuet(); l.OngDung.Add(new OngDungTho()); DoanTho d = Doan(l, 0, 0, 0, 20); d.Dn = 100; d.NguonDn = "layer"; l.Chu.Add(ChuDn(-0.3, 9, Math.PI / 2, "DN80")); NhanDang.GanTruc(l, new List<MuiNd> { Mui(0, 0, 0.3, 65) });
        k.Dung("ND27 layer DN100, chữ DN80, mũi chỉ DN65: so với cỡ đã gán (DN80), không báo", l.OngDung[0].Dn == 65 && BaoMui(l).Count == 0, string.Join(" | ", BaoMui(l).ToArray()));
        // người dùng đã sửa tay cỡ trục: số trên trục không còn theo mũi chỉ
        l.Chu[0].Chu = "DN100"; l.OngDung[0].Dn = 50; int truoc = BaoMui(l).Count; l.OngDung[0].DnGoc = 50; l.CanhBao.Clear();
        k.Chu("ND27 cỡ trục sửa tay ⇒ thôi báo", truoc + " / " + BaoMui(l).Count, "1 / 0");
    }

    static void DiemChen(ThuKiem k)
    {
        // ký hiệu lệch một phía: tâm hình cách ống 1,15 m, điểm chèn nằm trên ống
        B b = new B(); b.Net("DN80", 1, 0, 0, 0, 20); for (int i = 0; i < 4; i++) { b.Net("DN25", 3, 0, 1 + 3 * i, 9, 1 + 3 * i); for (int j = 1; j <= 3; j++) { KhoiNd x = b.Khoi("DAU PHUN NGANG", 3 * j, 2.15 + 3 * i, 1.4); x.XChen = 3 * j; x.YChen = 1 + 3 * i; } }
        KhoiNd giua = b.Khoi("SPRINKLER", 1, 4, 0.4), xa = b.Khoi("SPRINKLER", 30, 30, 0.4); giua.XChen = 1; giua.YChen = 4.15; xa.XChen = 30; xa.YChen = 30.2;
        for (int i = 0; i < 12; i++) { KhoiNd x = b.Khoi("ZZ9", 1.5, 0.6 + i, 0.6); x.XChen = 0; x.YChen = 0.6 + i; } b.Chay();
        k.Dung("ND24 tâm hình lệch khỏi ống, điểm chèn nằm trên ống: lấy điểm chèn", b.Nd.Khoi[0].X == 3 && b.Nd.Khoi[0].Y == 1 && b.Nd.Khoi[11].Y == 10, b.Nd.Khoi[0].X + "; " + b.Nd.Khoi[0].Y);
        k.Dung("ND24 tâm hình nằm trên ống, hoặc cả hai đều không: giữ tâm hình", giua.Y == 4 && xa.Y == 30);
        k.Dung("ND24 block chưa biết là gì: không dùng điểm chèn để đoán", b.Dem("dau_ngang") + b.Dem("dau") == 14 && b.Nd.Khoi[14].X == 1.5, b.Dem("dau_ngang") + " / " + b.Dem("dau"));
        // nhánh trên layer không tên: phải tìm ống theo điểm chèn
        B c = new B(); c.Net("DN80", 1, 0, 0, 0, 20); for (int i = 0; i < 4; i++) { c.Net("0", 7, 0, 1 + 3 * i, 9, 1 + 3 * i); for (int j = 1; j <= 3; j++) { KhoiNd x = c.Khoi("DAU PHUN NGANG", 3 * j, 2.15 + 3 * i, 1.4); x.XChen = 3 * j; x.YChen = 1 + 3 * i; } } c.Chay();
        k.Dung("ND24 ký hiệu lệch một phía trên nhánh layer \"0\": nhận nhánh theo điểm chèn, dời đầu phun về ống", c.Ong == 5 && c.Nd.Khoi.TrueForAll(delegate(KhoiNd x) { return x.Y == x.YChen; }), c.Ong + " ống; " + Cb(c));
    }

    static void CoTrongTen(ThuKiem k)
    {
        bool cd, ng;
        string[] l = { "$.2.9DN25", "dn32", "DN 125", "1-DN_40", "PCCC_ONG_DN50", "ONG D100", "ONG D90", "Ø114", "D27", "PHI 168", "DN70", "A|DN65", "0.10-140", "VADN25", "D10", "DN1000", "THEP D1", "TANG 2" };
        int[] dn = { 25, 32, 125, 40, 50, 100, 80, 100, 20, 150, 65, 65, 0, 0, 0, 0, 0, 0 };
        for (int i = 0; i < l.Length; i++) k.So("ND1 DN trong tên layer \"" + l[i] + "\"", NhanDang.DnTuLayer(l[i], out cd, out ng), dn[i], 0);
        NhanDang.DnTuLayer("ONG D27", out cd, out ng); k.Dung("ND1 D27 là đường kính ngoài", ng && !cd);
        NhanDang.DnTuLayer("ONG D100", out cd, out ng); k.Dung("ND1 D100 là DN", !ng);
        string[] c = { "DN25", " Ø50 ", "%%c42", "D27", "D34", "D49", "D60", "D76", "D90", "D114", "D141", "D168", "DN90", "ỐNG CHÍNH DN125", "DN25 L=3", "D10a200", "TRỤC CẤP DN100", "K80", "" };
        int[] d2 = { 25, 50, 32, 20, 25, 40, 50, 65, 80, 100, 125, 150, 90, 125, 0, 0, 0, 0, 0 };
        for (int i = 0; i < c.Length; i++) k.So("ND1 chữ cỡ ống \"" + c[i] + "\"", NhanDang.DnTuChu(c[i], out ng), d2[i], 0);
    }

    static void LayerDn(ThuKiem k)
    {
        // block tên vô nghĩa, layer có DN: 12 đầu phun nằm trên ống; đám mây, ký hiệu ngắt ống, chữ trên cùng layer không là ống
        B b = new B().Mang("$.2.4DN80", 1, "$.2.9DN25", 3, "ZZ1", 4);
        for (int i = 0; i < 12; i++) b.Khoi("VAN CHAN", 1.5, 1 + 3 * (i % 4), 0.2);
        NetNd may = May(b, "$.2.9DN25", 3);
        NetNd ngat = b.Net("$.2.9DN25", 3, 9, 1.0, 9.1, 1.2); ngat.Cong = 1;
        NetNd bo = b.Net("$.2.9DN25", 3, 9, 4, 9.2, 4.2); bo.Cong = 1; b.Net("$.2.9DN25", 3, 9.2, 4.2, 9.2, 6);
        NetNd chu = b.Net("DN25 TEXT", 3, 0, 1, 9, 1);
        b.Chu(1, 1.3, 0);
        b.Chay();
        k.So("ND2 đầu phun nằm trên ống", b.Dem("dau"), 12, 0);
        k.So("ND2 số ống (1 chính + 4 nhánh + cung bo góc + đoạn sau cung)", b.Ong, 7, 0);
        k.Dung("ND2 đám mây khoanh vùng cùng layer: bỏ", !may.Ong && may.Bo);
        k.Dung("ND2 ký hiệu ngắt ống: bỏ; cung bo góc nối hai ống: giữ", !ngat.Ong && bo.Ong);
        k.Dung("ND2 layer chữ có DN: không là ống", !chu.Ong);
        k.Dung("ND2 van lặp 12 lần trên ống: không là đầu phun", b.Nd.Khoi.TrueForAll(delegate(KhoiNd x) { return x.Ten != "VAN CHAN" || x.Nhan == ""; }));
        // chỉ 9 bản hoặc quá to: chưa đủ chắc
        B it = new B().Mang("DN80", 1, "DN25", 3, "ZZ1", 3); it.Chu(1, 1.3, 0); it.Chay();
        k.So("ND2 block lạ 9 bản: chỉ gợi ý", it.Dem("dau"), 0, 0);
        k.Dung("ND2 … có trong danh sách gợi ý", it.Nd.UngVien.Exists(delegate(UngVien u) { return u.Khoa == "K:ZZ1" && !u.DaDung && u.LyDo != ""; }));
        // tâm lệch 0,1 m khỏi ống: không phải đầu phun
        B lech = new B(); lech.Net("DN80", 1, 0, 0, 60, 0); for (int i = 0; i < 20; i++) lech.Khoi("ZZ1", 3 * i, 0.1, 0.4); lech.Chu(1, 0.2, 0); lech.Chay();
        k.So("ND2 tâm cách ống 0,1 m: không là đầu phun", lech.Dem("dau"), 0, 0);
    }

    static void CungMau(ThuKiem k)
    {
        B b = new B().Mang("0", 240, "$.2.8DN32", 240, "ZZ1", 6);
        NetNd xa = b.Net("0", 240, 50, 50, 55, 50), khac = b.Net("0", 5, 9, 0, 9, 20), nen = b.Net("DIM", 240, 0, 1, 0, 19);
        b.Chu(1, 1.3, 0); b.Chay();
        k.Dung("ND3 ống chính layer 0 cùng màu, nối vào nhánh: nhận", b.Nd.Net[0].Ong);
        k.Dung("ND3 cùng màu nhưng rời mạng / khác màu / layer kích thước: không", !xa.Ong && !khac.Ong && !nen.Ong);
        B ng = new B().Mang("0", 1, "$.2.8DN32", 1, "ZZ1", 4); // ký hiệu ngắn cùng màu ở đầu ống chính
        ng.Nd.Net[0].Layer = "DN100"; NetNd kh = ng.Net("0", 1, 0, 0, 0.3, 0); ng.Chu(1, 1.3, 0); ng.Chay();
        k.Dung("ND3 vài nét ngắn cùng màu: không là ống", !kh.Ong);
        B tr = new B().Mang("0", 7, "$.2.8DN32", 7, "ZZ1", 6); tr.Chu(1, 1.3, 0); tr.Chay();
        k.Dung("ND3 màu trắng / xám không nói lên gì: không lan theo màu", !tr.Nd.Net[0].Ong);
        // mạch vòng + hai ống chính layer 0; nhánh chỉ CẮT NGANG ống chính; ống chính thứ hai vẽ hụt / lố mạch vòng 0,15 m
        B c = new B(); NetNd truc = c.Net("0", 240, 9, -3, 9, 33), vong = c.Net("0", 240, 0, 0, 30, 0, 30, 30, 0, 30), c1 = c.Net("0", 240, 8, 0, 8, 30), c2 = c.Net("0", 240, 22, 0.15, 22, 30.15); vong.Kin = true;
        for (int i = 0; i < 9; i++) foreach (int x in new int[] { 8, 22 })
        {
            c.Net("$.2.8DN32", 240, x - 5, 2 + 3 * i, x + 2, 2 + 3 * i); c.Net("$.2.8DN32", 240, x + 2, 2 + 3 * i, x + 5, 2 + 3 * i);
            for (int j = -4; j <= 4; j += 4) c.Khoi("ZZ1", x + j, 2 + 3 * i, 0.4);
        }
        c.Chu(4, 2.2, 0); c.Chay();
        k.Dung("ND3 nhánh cắt ngang ống chính: nhận mạch vòng và ống chính", vong.Ong && c1.Ong);
        k.Dung("ND3 ống chính hở mạch vòng 0,15 m, nối 9 nhánh đang rời: nhận", c2.Ong);
        k.Dung("ND3 nét cùng kiểu kéo dài quá mạng 3 m (trục): không", !truc.Ong);
        // mạng đã liền: phòng vẽ cùng màu, cắt ngang ống nhưng không chạm bằng đầu mút
        B p = new B().Mang("DN100", 1, "$.2.8DN32", 1, "ZZ1", 6); for (int i = 0; i < 5; i++) p.Net("0", 1, 1.5, 3 * i, 8, 3 * i, 8, 3 * i + 2, 1.5, 3 * i + 2).Kin = true;
        p.Net("0", 1, 1.5, 0, 1.5, 20); p.Net("0", 1, 9.1, 0.5, 9.1, 17); p.Chu(1, 1.3, 0); p.Chay();
        k.So("ND3 mạng đã liền, tường cùng màu cắt qua: không nhận thêm", p.Ong, 7, 0);
    }

    static void LayerKhong(ThuKiem k)
    {
        // cả mạng trên layer 0 màu 1, đầu phun nhận theo tên
        B b = new B().Mang("0", 1, "0", 1, "gdss", 4);
        NetNd qua = b.Net("0", 1, 9.4, 1, 12, 1), ghi = b.Net("0", 1, 40, 40, 45, 40), tuong = b.Net("0", 8, -1, 0, -1, 20), truc = b.Net("TRUC", 2, 0, 1, 9, 1);
        b.Chay();
        k.So("ND4 đầu phun theo tên", b.Dem("dau"), 12, 0);
        k.Dung("ND4 nét đi qua tâm đầu phun: ống, kể cả ống chính và đoạn sau ký hiệu van hở 0,4 m", b.Nd.Net[0].Ong && b.Nd.Net[1].Ong && qua.Ong);
        k.Dung("ND4 cùng layer, cùng màu nhưng rời mạng: không", !ghi.Ong);
        k.Dung("ND4 tường, trục đi qua đầu phun: không", !tuong.Ong && !truc.Ong);
    }

    static void VoNghia(ThuKiem k)
    {
        B b = new B().Mang("Ky hieu", 6, "Ky hieu", 6, "ZZ1", 4);
        for (int i = 0; i < 6; i++) b.Chu(1 + i, 1.2, 0);
        B khong = new B().Mang("Ky hieu", 6, "Ky hieu", 6, "ZZ1", 4); // không chữ DN: có thể là đèn trên dây điện
        B vuong = new B().Mang("Ky hieu", 6, "Ky hieu", 6, "ZZ1", 4); for (int i = 0; i < 6; i++) vuong.Chu(3 + i, 1.2, Math.PI / 2);
        b.Chay(); khong.Chay(); vuong.Chay();
        k.Dung("ND5 tên đều vô nghĩa, có chữ DN chạy dọc ống: 5 ống, 12 đầu", b.Ong == 5 && b.Dem("dau") == 12, b.Ong + " / " + b.Dem("dau"));
        k.Dung("ND5 không có chữ DN: 0 ống, 0 đầu, có câu báo", khong.Ong == 0 && khong.Dem("dau") == 0 && khong.Nd.CanhBao.Count == 2, khong.Ong + " / " + khong.Dem("dau"));
        k.Dung("ND5 chữ DN vuông góc với nét: không nhận", vuong.Ong == 0);
    }

    static void KhoiLa(ThuKiem k)
    {
        // hai block đầu phun giống hệt nhau, khác tên: loại thứ hai chỉ 4 cái, nằm trên nhánh cắt ngang ống chính; ZZ3 khác cỡ
        B b = new B().Mang("Ky hieu", 6, "Ky hieu", 6, "ZZ1", 4); for (int i = 0; i < 6; i++) b.Chu(1 + i, 1.2, 0);
        NetNd nhanh = b.Net("Ky hieu", 6, -4, 19, 4, 19); for (int i = 0; i < 4; i++) b.Khoi("ZZ2", -3 + 2 * i, 19, 0.4);
        for (int i = 0; i < 3; i++) b.Khoi("ZZ3", 0, 2.5 + 3 * i, 0.6); b.Chay();
        k.Dung("ND13 nhánh cắt ngang ống chính, mang block cùng cỡ đầu phun: là ống", nhanh.Ong);
        k.Dung("ND13 block ít bản, cùng cỡ đầu phun, đều nằm trên ống: là đầu phun", b.Dem("dau") == 16, b.Dem("dau").ToString());
        k.Dung("ND13 block lạ khác cỡ trên ống: không nhận, có câu báo tên + số cái", b.Nd.CanhBao.Exists(delegate(string s) { return s.Contains("ZZ3 (3)"); }), string.Join(" | ", b.Nd.CanhBao.ToArray()));
        // ống chính trên layer lạ, màu nền: không tự nhận, nhưng phải nói ra
        B c = new B(); c.Net("SCT - AB", 8, 0, 1, 0, 13);
        for (int i = 0; i < 5; i++) { c.Net("$.2.8DN32", 5, -4, 1 + 3 * i, 9, 1 + 3 * i); for (int j = 1; j <= 3; j++) c.Khoi("ZZ1", 3 * j, 1 + 3 * i, 0.4); }
        c.Chu(1, 1.3, 0); c.Chay();
        k.Dung("ND13 nét layer lạ nối 5 cụm ống rời: có câu báo tên layer", c.Nd.CanhBao.Exists(delegate(string s) { return s.Contains("SCT - AB") && s.Contains("5 cụm"); }), string.Join(" | ", c.Nd.CanhBao.ToArray()));
        B d = new B(); for (int j = 0; j < 4; j++) d.Net("0-TRUC", 8, -1 + 4 * j, -5, -1 + 4 * j, 25);
        for (int i = 0; i < 5; i++) { d.Net("$.2.8DN32", 5, -4, 1 + 3 * i, 9, 1 + 3 * i); for (int j = 1; j <= 3; j++) d.Khoi("ZZ1", 3 * j, 1 + 3 * i, 0.4); }
        d.Chu(1, 1.3, 0); d.Chay();
        k.Dung("ND13 lưới trục kéo dài qua các cụm: không báo (chỉ có câu báo 15 đầu phun ZZ1 là do đoán)", d.Nd.CanhBao.Count == 1 && Bao(d, "đoán", "ZZ1 (15)"), string.Join(" | ", d.Nd.CanhBao.ToArray()));
    }

    static void KhongCoSprinkler(ThuKiem k)
    {
        // báo cháy: đầu báo trên dây tín hiệu, có vài nét trên layer DN chép theo bản vẽ mẫu
        B b = new B().Mang("FA-SMOKE", 240, "0", 240, "BC_KHOI", 5); foreach (KhoiNd x in b.Nd.Khoi) x.Ma = "BC_KHOI";
        for (int i = 0; i < 14; i++) b.Khoi("Den bao phong", 3 * (i % 3 + 1), 1 + 3 * (i % 5), 0.6);
        b.Net("$.2.8DN32", 3, 0, 30, 10, 30);
        b.Chay();
        k.Dung("ND6 bản vẽ báo cháy: 0 ống, 0 đầu, 0 tủ, 0 ống đứng", b.Ong == 0 && b.Dem("dau") + b.Dem("tu") + b.Dem("dung") == 0, b.Ong + " ống");
        k.Dung("ND6 câu báo nêu số nét, layer, cách làm", b.Nd.CanhBao.Count == 2 && b.Nd.CanhBao[0].Contains("7 nét trên các layer 0") && b.Nd.CanhBao[0].Contains("Nhận là"), string.Join(" | ", b.Nd.CanhBao.ToArray()));
        k.Dung("ND6 thiết bị của plugin không nằm trong gợi ý", !b.Nd.UngVien.Exists(delegate(UngVien u) { return u.Khoa == "K:BC_KHOI"; }));
        B rong = new B().Chay(); k.Dung("ND6 khung rỗng: báo, không ném", rong.Nd.CanhBao.Count == 2);
        // bản vẽ theo chuẩn plugin không cần chứng cứ nào khác
        B pl = new B(); pl.Net("PCCC_ONG_DN50", 5, 0, 0, 9, 0); pl.Net("PCCC_ONG_LUON", 5, 0, 1, 9, 1); pl.Net("ONG THOAT NUOC DN100", 5, 0, 2, 9, 2); pl.Chay();
        k.Dung("ND6 layer PCCC_ONG_DN50 là ống; ống luồn, thoát nước thì không", pl.Ong == 1 && pl.Nd.Net[0].Ong);
    }

    static void TuVaTruc(ThuKiem k)
    {
        B b = new B(); b.Net("DN65", 4, 0, 0, 20, 0); b.Chu(1, 0.2, 0);
        b.Khoi("ZZ2", 5, 0.3, 0.9).TamPhu = true; b.Khoi("BINH X", 5, 3, 0.4).TamPhu = true; b.Khoi("GFDFGDFG", 9, 5, 1.2); b.Khoi("ZZ3", 9, 9, 1.2).CoTu = true; b.Khoi("MAT BANG", 9, 9, 40).CoTu = true;
        b.Khoi("100", 0, 0, 0.2); b.Khoi("Dam 100x200", 3, 0, 0.2); b.Khoi("A-100", 6, 6, 0.2); b.Khoi("ZZ4", 20, 0, 0.2).R = 0.1; b.Khoi("ZZ5", 10, 0, 0.2).R = 0.1; b.Khoi("NUOC_TRUC_DUNG", 15, 0, 0.4).Ma = "NUOC_TRUC_DUNG";
        TronNd t1 = new TronNd(), t2 = new TronNd(), t3 = new TronNd(); t1.X = 20; t1.R = 0.31; t2.X = 20; t2.Y = 0.1; t2.R = 0.1; t3.X = 20; t3.R = 0.9;
        b.Nd.Tron.Add(t1); b.Nd.Tron.Add(t2); b.Nd.Tron.Add(t3);
        b.Chay();
        k.Dung("ND7 tủ tên vô nghĩa: có vòng tầm phủ và ống chạm; bình chữa cháy có vòng nhưng không ống thì không", b.Nd.Khoi[0].Nhan == "tu" && b.Nd.Khoi[1].Nhan == "");
        k.Dung("ND7 tủ theo tên, theo block con; mặt bằng chứa tủ thì không", b.Nd.Khoi[2].Nhan == "tu" && b.Nd.Khoi[3].Nhan == "tu" && b.Nd.Khoi[4].Nhan == "");
        k.Dung("ND7 \"100\" là ống đứng, \"Dam 100x200\", \"A-100\" thì không", b.Nd.Khoi[5].Nhan == "dung" && b.Nd.Khoi[6].Nhan == "" && b.Nd.Khoi[7].Nhan == "");
        k.Dung("ND7 vòng tròn nhỏ ở đầu ống là ống đứng, ở giữa ống thì không", b.Nd.Khoi[8].Nhan == "dung" && b.Nd.Khoi[9].Nhan == "");
        k.Dung("ND7 block trục ống đứng của thư viện là ống đứng", b.Nd.Khoi[10].Nhan == "dung");
        k.Dung("ND7 vòng tròn rời: tâm ở đầu ống và R ≤ 0,35 m", t1.Dung && !t2.Dung && !t3.Dung);
        // tờ họng nước: ống layer 0, không đầu phun, chỉ có tủ + chữ DN
        B h = new B(); h.Net("0", 1, 0, 0, 30, 0); NetNd tuong = h.Net("0", 8, 0, 0.3, 30, 0.3); h.Khoi("TU CHUA CHAY", 5, 0.4, 0.9); h.Khoi("TU CHUA CHAY", 25, 0.4, 0.9);
        for (int i = 0; i < 5; i++) h.Chu(5 * i, -0.3, 0);
        h.Chay();
        k.Dung("ND7 tờ họng nước không layer DN: ống theo chữ DN + tủ, tường sát tủ thì không", h.Nd.Net[0].Ong && !tuong.Ong && h.Dem("tu") == 2);
    }

    static void NguoiDung(ThuKiem k)
    {
        B b = new B().Mang("0", 7, "0", 7, "ZZ1", 4); b.Net("0", 3, 0, 30, 9, 30); b.Khoi("SPRINKLER", 3, 1, 0.4);
        b.Nd.NguoiDung["M:0|7"] = "ong"; b.Nd.NguoiDung["K:ZZ1"] = "dau_len"; b.Nd.NguoiDung["K:SPRINKLER"] = "khong"; b.Chay();
        k.Dung("ND8 \"Nhận là\" theo layer + màu, theo block", b.Ong == 5 && b.Dem("dau_len") == 12, b.Ong + " / " + b.Dem("dau_len"));
        k.Dung("ND8 \"Bỏ\" thắng luật tên", b.Dem("khong") == 1);
        k.Dung("ND8 danh sách ghi người dùng gán, đã đọc", b.Nd.UngVien.Exists(delegate(UngVien u) { return u.Khoa == "M:0|7" && u.NguoiDung && u.DaDung && u.Nhan == "ong" && u.So == 5; }));
        B c = new B().Mang("PCCC_ONG_DN50", 1, "PCCC_ONG_DN25", 2, "SPR_X", 4); c.Nd.NguoiDung["L:PCCC_ONG_DN25"] = "khong"; c.Chay();
        k.Dung("ND8 bỏ cả layer", c.Ong == 1 && c.Nd.UngVien.Exists(delegate(UngVien u) { return u.Khoa == "M:PCCC_ONG_DN25|2" && u.Nhan == "khong" && !u.DaDung && u.NguoiDung; }));
    }

    static void ChuThich(ThuKiem k)
    {
        k.Chu("ND9 chú thích hướng lên", NhanDang.NhanChuThich("ĐẦU PHUN SPINKLER HƯỚNG LÊN, K = 8.0"), "dau_len");
        k.Chu("ND9 chú thích quay xuống", NhanDang.NhanChuThich("- Đầu phun sprinkler loại quay xuống D20, 68°C"), "dau");
        k.Chu("ND9 chú thích tủ", NhanDang.NhanChuThich("TỦ CHỮA CHÁY VÁCH TƯỜNG 2 CUỘN VÒI"), "tu");
        k.Chu("ND9 \"đầu phun chủ đạo\" không phải chú thích", NhanDang.NhanChuThich("ĐẦU PHUN CHỦ ĐẠO"), "");
        k.Chu("ND9 tên bản vẽ không phải chú thích", NhanDang.NhanChuThich("MẶT BẰNG CHỮA CHÁY SPRINKLER HƯỚNG LÊN"), "");
        B b = new B(); b.Khoi("ZZ1", 3, 0, 0.4); b.Khoi("ZZ2", 6, 0, 0.4); b.Khoi("gdss", 9, 0, 0.4);
        List<MauCt> mau = new List<MauCt>(); List<ChuCt> chu = new List<ChuCt>();
        mau.Add(Mau("ZZ1", 98, 50)); mau.Add(Mau("KHUNG", 99, 50)); mau[1].Co = 30; mau.Add(Mau("ZZ2", 98, 48)); mau.Add(Mau("ZZ3", 60, 50));
        chu.Add(Chu("ĐẦU PHUN HƯỚNG LÊN K=8.0", 100, 50)); chu.Add(Chu("TỦ CHỮA CHÁY", 100, 48));
        b.Nd.DocChuThich(mau, chu); b.Chay();
        k.Dung("ND9 block mẫu cùng hàng, bên trái chữ", b.Nd.Khoi[0].Nhan == "dau_len" && b.Nd.Khoi[1].Nhan == "tu", b.Nd.Khoi[0].Nhan + " / " + b.Nd.Khoi[1].Nhan);
        k.Dung("ND9 cả bản vẽ chỉ có đầu hướng lên: áp cho đầu phun tên không ghi hướng", b.Nd.Khoi[2].Nhan == "dau_len");
        B hai = new B(); hai.Khoi("gdss", 9, 0, 0.4); chu.Add(Chu("ĐẦU PHUN HƯỚNG XUỐNG K=8.0", 100, 46)); hai.Nd.DocChuThich(mau, chu); hai.Chay();
        k.Dung("ND9 chú thích có hai hướng: giữ mặc định", hai.Nd.Khoi[0].Nhan == "dau");
    }
    static MauCt Mau(string ten, double x, double y) { MauCt m = new MauCt(); m.Ten = ten; m.X = x; m.Y = y; m.Co = 0.4; return m; }
    static ChuCt Chu(string s, double x, double y) { ChuCt c = new ChuCt(); c.Chu = s; c.X = x; c.Y = y; c.Cao = 0.3; return c; }

    static void CauChu(ThuKiem k)
    {
        string[] c = { "Trục cấp DN100 \nkết nối mạch vòng DN125", "- 2 Trục đứng DN100 cấp nước Sprinkler + vách tường \n- 1 trục xả DN50", "TRỤC ĐỨNG DN125", "TRỤC ĐỨNG\nDN125", "Ống đứng Ø114", "TRUÏC ÑÖÙNG DN100", "ỐNG TRỤC CHÍNH > DN100",
            "TRỤC ĐỨNG DN32 KẾT NỐI ĐẦU PHUN DƯỚI TRẦN", "ỐNG ĐỨNG THOÁT NƯỚC DN100", "1 trục xả DN50", "ỐNG DN125 KẾT NỐI \nTRẠM BƠM PCCC", "DN100", "TRỤC A", null };
        int[] dn = { 100, 100, 125, 125, 100, 100, 0, 0, 0, 0, 0, 0, 0, 0 };
        for (int i = 0; i < c.Length; i++) k.So("ND11 cỡ ống đứng trong câu \"" + c[i] + "\"", NhanDang.DnTruc(c[i]), dn[i], 0);
        string[] n = { "KẾT NỐI VỀ CỤM BƠM PCCC", "ỐNG DN125 KẾT NỐI \nTRẠM BƠM PCCC", "PHÒNG BƠM", "TRAÏM BÔM CHÖÕA CHAÙY", "Nhà bơm", "HỌNG TIẾP NƯỚC TRẠM BƠM PCCC", "HỌNG LẤY NƯỚC TỪ TRẠM BƠM PCCC", "HỌNG TIẾP NƯỚC \nTỦ VÁCH TƯỜNG", "Họng tiếp + lấy nước\nphoøng bôm PCCC", "TRỤ TIẾP NƯỚC",
            "CHI TIẾT PHÒNG BƠM PCCC", "MẶT BẰNG PHÒNG BƠM", "SƠ ĐỒ NGUYÊN LÝ \nCỤM BƠM CHỮA CHÁY", "GHI CHÚ PHÒNG BƠM:", "TỦ ĐIỀU KHIỂN TRẠM BƠM", "CHI TIẾT\nHỌNG TIẾP NƯỚC PCCC", "PHÒNG BÁO CHÁY", "- Điều chỉnh cập nhật bố trí phòng bơm", "DN100", null,
            "Trạm bơm PCCC đặt tại ngoài nhà, đảm bảo bậc chịu lửa, có lối ra trực tiếp bên ngoài, có đèn chiếu sáng sự cố" };
        string[] loai = { "bom", "bom", "bom", "bom", "bom", "tiep_nuoc", "tiep_nuoc", "tiep_nuoc", "tiep_nuoc", "tiep_nuoc", "", "", "", "", "", "", "", "", "", "", "" };
        for (int i = 0; i < n.Length; i++) k.Chu("ND11 câu chỉ nước \"" + n[i] + "\"", NhanDang.LoaiNuoc(n[i]), loai[i]);
        // hai câu chồng nhau, đuôi mũi chỉ nằm dưới câu trên 0,14 m, trên câu dưới 0,09 m
        double[] tren = { 0, 0.44, 4, 0.74 }, duoi = { 0, -0.09, 4, 0.21 };
        k.Dung("ND11 đuôi mũi chỉ gác dưới chữ: của câu trên", NhanDang.KcDuoi(1, 0.30, tren, 0.3, 0) < 1e-9 && NhanDang.KcDuoi(1, 0.30, duoi, 0.3, 0) > 0.2);
    }

    static void MuiChi(ThuKiem k)
    {
        DuLieuQuet q = new DuLieuQuet();
        foreach (double[] o in new double[][] { new double[] { 0, 0 }, new double[] { 0, 0.22 }, new double[] { 5, 0 }, new double[] { 9, 0 } }) { OngDungTho d = new OngDungTho(); d.X = o[0]; d.Y = o[1]; d.R = 0.1; q.OngDung.Add(d); }
        q.OngDung[3].Dn = 65; // XData của người dùng
        DoanTho s = new DoanTho(); s.X1 = 20; s.X2 = 40; q.Doan.Add(s); s = new DoanTho(); s.Tang = 1; s.X1 = 0; s.Y1 = 5; s.X2 = 40; s.Y2 = 5; q.Doan.Add(s);
        List<MuiNd> m = new List<MuiNd> { Mui(0, 0.02, 0.1, 32), Mui(0, 0, 0.23, 125), Mui(0, 5.3, 0.3, 100), Mui(0, 9, 0.1, 80), Mui(0, 20.1, 0.2, 80), Mui(0, 30, -0.2, 50), Mui(0, 30.1, 0.2, 50), Mui(0, 35, 0.4, 50), Mui(1, 5, 5.1, 40) };
        NhanDang.GanTruc(q, m);
        k.Dung("ND12 hai ký hiệu sát nhau: mỗi ký hiệu một mũi, gần nhất trước", q.OngDung[0].Dn == 32 && q.OngDung[1].Dn == 125, q.OngDung[0].Dn + " / " + q.OngDung[1].Dn);
        k.Dung("ND12 mũi cách tâm ký hiệu 0,42 m: nhận; ký hiệu đã có XData dn: giữ", q.OngDung[2].Dn == 100 && q.OngDung[3].Dn == 65);
        k.So("ND12 mũi chạm ống không ký hiệu: thêm 3 ống đứng; mũi cách ống 0,4 m, mũi thứ hai cùng chỗ: không", q.OngDung.Count, 7, 0);
        if (q.OngDung.Count == 7)
            k.Dung("ND12 đặt ở đầu mút ống gần mũi, không thì chân đường vuông góc; đúng tầng", q.OngDung[4].X == 20 && q.OngDung[4].Dn == 80 && Math.Abs(q.OngDung[5].X - 30) < 1e-9 && q.OngDung[5].Y == 0 && q.OngDung[6].Tang == 1 && q.OngDung[6].Y == 5 && q.OngDung[6].Dn == 40);
    }
    static MuiNd Mui(int tang, double x, double y, int dn) { MuiNd m = new MuiNd(); m.Tang = tang; m.X = x; m.Y = y; m.Dn = dn; m.Handle = "M" + x; return m; }

    static void UngVien(ThuKiem k)
    {
        B b = new B().Mang("DN80", 1, "DN25", 3, "gdss", 4);
        for (int i = 0; i < 60; i++) for (int j = 0; j < 4; j++) b.Khoi("KH" + i, 100 + i, j, 0.5);
        b.Chay();
        k.Dung("ND10 tối đa 30 kiểu, kiểu đã đọc đứng đầu", b.Nd.UngVien.Count == NhanDang.SO_UNG_VIEN && b.Nd.UngVien[0].DaDung && b.Nd.UngVien[1].DaDung && b.Nd.UngVien[2].DaDung && !b.Nd.UngVien[3].DaDung, b.Nd.UngVien.Count.ToString());
        k.Dung("ND10 không cảnh báo khi đã nhận đủ", b.Nd.CanhBao.Count == 0, string.Join(" | ", b.Nd.CanhBao.ToArray()));
    }

    // ===== bản vẽ giả đi hết đường của QuetMangOng sau bước gom: nhận dạng, đổ ống / đầu phun / tủ / ống đứng, ghép chữ, dựng mạng, giải (nhóm 2) =====
    class Nha
    {
        public DuLieuQuet Dq = new DuLieuQuet(); public NhanDang Nd = new NhanDang(QU); public List<KeyValuePair<ChuTho, List<MuiNd>>> ChuMui = new List<KeyValuePair<ChuTho, List<MuiNd>>>();
        public List<MuiNd> Truc = new List<MuiNd>(); public List<ChuTho> Roi = new List<ChuTho>(); public MangOng M; public KetQuaMang Kq; static int lan;
        public Nha(params double[] san) { foreach (double z in san) { TangQuet t = new TangQuet(); t.Chi = Dq.Tang.Count; t.Ten = "T" + (t.Chi + 1); t.CaoSan = z; t.CaoOng = 3; Dq.Tang.Add(t); } Dq.Nguon = new double[] { 0, 0, 0 }; }
        public NetNd Net(int t, string layer, int mau, params double[] xy)
        {
            NetNd n = new NetNd(); n.Tang = t; n.Layer = layer; n.Mau = mau; n.X = new double[xy.Length / 2]; n.Y = new double[xy.Length / 2];
            for (int i = 0; i < n.X.Length; i++) { n.X[i] = xy[2 * i]; n.Y[i] = xy[2 * i + 1]; }
            Nd.Net.Add(n); return n;
        }
        public KhoiNd Khoi(int t, string ten, double x, double y, double co) { KhoiNd b = new KhoiNd(); b.Tang = t; b.Ten = ten; b.X = x; b.Y = y; b.Co = co; Nd.Khoi.Add(b); return b; }
        public ChuTho Chu(int t, double x, double y, double goc, string s)
        {
            bool ng; ChuNd n = new ChuNd(); n.Tang = t; n.X = x; n.Y = y; n.Goc = goc; n.Dn = NhanDang.DnTuChu(s, out ng); Nd.Chu.Add(n);
            ChuTho c = ChuDn(x, y, goc, s); c.Tang = t; Dq.Chu.Add(c); return c;
        }
        /// Câu s viết ở (xc; yc), mũi chỉ vào (x; y).
        public void Mui(int t, string s, double xc, double yc, double x, double y)
        {
            MuiNd m = new MuiNd(); m.Tang = t; m.X = x; m.Y = y; m.Handle = "L" + (Truc.Count + ChuMui.Count); m.Dn = NhanDang.DnTruc(s); m.Chinh = NhanDang.LaTrucChinh(s);
            if (m.Dn > 0) Truc.Add(m); else ChuMui.Add(new KeyValuePair<ChuTho, List<MuiNd>>(Chu(t, xc, yc, 0, s), new List<MuiNd> { m }));
        }
        /// Câu "Trục đứng DN…" không có mũi chỉ; hình bao chữ dài 2 m, cao 0,3 m, góc trái dưới ở (x; y).
        public void ChuRoi(int t, double x, double y, string s) { ChuTho c = ChuDn(x + 1, y + 0.15, 0, s); c.Loai = "truc"; c.Tang = t; c.Hop = new double[] { x, y, x + 2, y + 0.3 }; Roi.Add(c); }
        /// Ống chính (0; 0)–(25; 0), 7 nhánh 4 đầu phun, ký hiệu ống đứng ở (0; 0); layer "ONG" thì ghi DN32 cạnh từng nhánh.
        public Nha Tang(int t, string chinh, string nhanh)
        {
            Net(t, chinh, 1, 0, 0, 25, 0); Khoi(t, "ONG DUNG", 0, 0, 0.2);
            for (int i = 0; i < 7; i++) { double x = 3 + 3.5 * i; Net(t, nhanh, 3, x, 0, x, 11.4); if (nhanh == "ONG") Chu(t, x - 0.3, 5, Math.PI / 2, "DN32"); for (int j = 1; j <= 4; j++) Khoi(t, "SPRINKLER", x, 2.8 * j, 0.3); }
            return this;
        }
        public Nha Chay()
        {
            Nd.Chay(); int h = 0;
            foreach (NetNd n in Nd.Net)
            {
                h++; bool cd, ng; if (!n.Ong) continue;
                for (int i = 0; i + 1 < n.X.Length; i++)
                {
                    DoanTho d = Doan(Dq, n.X[i], n.Y[i], n.X[i + 1], n.Y[i + 1]); d.Tang = n.Tang; d.Khoa = "N" + h + "#" + i; d.Layer = n.Layer; d.Ky = n.Ky; d.Dn = NhanDang.DnTuLayer(n.Layer, out cd, out ng); d.NguonDn = d.Dn > 0 ? "layer" : "";
                }
            }
            foreach (KhoiNd b in Nd.Khoi)
            {
                h++;
                if (b.Nhan.StartsWith("dau", StringComparison.Ordinal)) { DauTho d = new DauTho(); d.Handle = "S" + h; d.Tang = b.Tang; d.X = b.X; d.Y = b.Y; Dq.Dau.Add(d); }
                else if (b.Nhan == "tu") { HongTho d = new HongTho(); d.Handle = "T" + h; d.Tang = b.Tang; d.X = b.X; d.Y = b.Y; Dq.Hong.Add(d); }
                else if (b.Nhan == "dung") NhanDang.ThemDung(Dq, "O" + h, b.Tang, b.X, b.Y, b.R > 0 ? b.R : b.Co <= 2 * NhanDang.R_DUNG_MAX ? b.Co / 2 : 0, b.MayDoan);
            }
            foreach (TronNd c in Nd.Tron) { h++; if (c.Dung) NhanDang.ThemDung(Dq, "V" + h, c.Tang, c.X, c.Y, c.R, true); }
            NhanDang.GhepChuTruc(Dq, ChuMui, Truc, Roi); Dq.DoanNgoai = Nd.NetNgoai(); Dq.DoanLa = Nd.NetLa(); Dq.CanhBao.AddRange(Nd.CanhBao);
            Dq.BanVe = "nha" + (++lan) + ".dwg"; PhienThuyLuc.DnNhap.Clear(); PhienThuyLuc.DsThamSo = null; PhienThuyLuc.DatMoi(Dq); return Giai();
        }
        public Nha Giai()
        {
            foreach (string s in Dq.Hong.Count > 0 ? new string[] { "TL_NHOM|2", "TL_HONG_SO_TIA|1" } : new string[] { "TL_NHOM|2" })
            { ThamSo t = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, s.Split('|')[0]); t.GiaTri = s.Split('|')[1]; t.Nguon = NguonSo.Nhap; ThamSoTl.CapNhatTraBang(PhienThuyLuc.DsThamSo); }
            Kq = PhienThuyLuc.Tinh(); M = PhienThuyLuc.Mang; return this;
        }
        /// "PB | cỡ ống chính (mọi đoạn y = 0) | x của các ống đứng: cỡ".
        public string Ta()
        {
            SortedDictionary<int, bool> chinh = new SortedDictionary<int, bool>(); List<string> dung = new List<string>();
            foreach (DoanMang d in M.Doan)
            {
                NutMang a = M.Nut[d.Tu], b = M.Nut[d.Toi];
                if (d.OngDung) dung.Add(SoVn.VietGon(a.X, 2) + ": " + d.Dn); else if (!d.NhanhHong && Math.Abs(a.Y) < 1e-6 && Math.Abs(b.Y) < 1e-6) chinh[d.Dn] = true;
            }
            dung.Sort(StringComparer.Ordinal); List<string> c = new List<string>(); foreach (int x in chinh.Keys) c.Add(x.ToString());
            return (Kq.Loi.Count > 0 ? "không tính được" : SoVn.VietGon(Kq.PB_m, 1)) + " | " + string.Join(",", c.ToArray()) + " | " + string.Join("; ", dung.ToArray());
        }
        public bool Bao(params string[] co)
        {
            List<string> ds = new List<string>(Dq.CanhBao); ds.AddRange(M.CanhBao);
            return ds.Exists(delegate(string s) { foreach (string c in co) if (!s.Contains(c)) return false; return true; });
        }
        public string Cb() { return string.Join(" | ", Dq.CanhBao.ToArray()) + " | " + string.Join(" | ", M.CanhBao.ToArray()); }
    }

    static void QuaMang(ThuKiem k)
    {
        try { MuiVaoKyHieu(k); TrucChinh(k); DungLech(k); DauExplode(k); TrucHongSat(k); TrucKhongMui(k); NetHeKhac(k); HaiMuiMotHandle(k); NetCanhOng(k); MuiVaoTe(k); OngNuocCanhOng(k); NetLaCanhOng(k); LoiCoTruc(k); }
        finally { PhienThuyLuc.DnNhap.Clear(); PhienThuyLuc.DsThamSo = null; PhienThuyLuc.DuLieu = null; PhienThuyLuc.Mang = null; PhienThuyLuc.MoHinh = null; PhienThuyLuc.KetQua = null; PhienThuyLuc.BanVe = ""; }
    }

    // chữ chỉ ghi "DN…" mà mũi chỉ vào ký hiệu ống đứng: cỡ của trục, không phải của ống chính
    static void MuiVaoKyHieu(ThuKiem k)
    {
        Func<string, double, double, Nha> mot = delegate(string mui, double x, double y) { Nha n = new Nha(0).Tang(0, "ONG", "ONG"); n.Chu(0, 1.5, 0.25, 0, "DN80"); if (mui != "") n.Mui(0, mui, -2, 2, x, y); return n.Chay(); };
        string dung = mot("", 0, 0).Ta();
        k.Dung("ND28 ống chính ghi DN80 bằng chữ: đúng DN80", dung.EndsWith(" | 80 | ", StringComparison.Ordinal), dung);
        k.Chu("ND28 mũi \"DN125\" vào ký hiệu ống đứng ở đầu ống chính: ống chính vẫn DN80", mot("DN125", 0, 0).Ta(), dung);
        k.Chu("ND28 … mũi chạm mép ký hiệu", mot("DN125", -0.07, 0.07).Ta(), dung);
        foreach (string l in new string[] { "ONG", "DN80" })
        {
            Func<string, string> hai = delegate(string mui) { Nha n = new Nha(0, 4); for (int t = 0; t < 2; t++) { n.Tang(t, l, l == "ONG" ? l : "DN32"); if (l == "ONG") n.Chu(t, 1.5, 0.25, 0, "DN80"); n.Mui(t, mui, -2, 2, 0, 0); } return n.Chay().Ta(); };
            string d2 = hai("TRỤC ĐỨNG DN125");
            k.Dung("ND28 hai tầng, câu \"TRỤC ĐỨNG DN125\" (ống chính " + l + "): ống chính DN80, trục DN125", d2.EndsWith(" | 80 | 0: 125", StringComparison.Ordinal), d2);
            k.Chu("ND28 … chữ chỉ ghi \"DN125\": như vậy", hai("DN125"), d2);
        }
        // chữ của ống chính cũng có mũi chỉ, viết xa ống, đọc sau chữ của trục
        Nha sau = new Nha(0).Tang(0, "ONG", "ONG"); sau.Mui(0, "DN125", -2, 2, 0, 0); sau.Mui(0, "DN80", 10, -4, 12, 0); sau.Chay();
        k.Dung("ND28 chữ DN80 của ống chính có mũi, đọc sau chữ của trục: ống chính DN80", sau.Ta() == dung, sau.Ta() + "; " + sau.Cb());
        // ống chính không ghi cỡ ở đâu khác: vẫn lấy cỡ đó như trước, nhưng phải nói ra
        Nha it = new Nha(0).Tang(0, "ONG", "ONG"); it.Mui(0, "DN100", -2, 2, 0, 0); it.Chay();
        k.Dung("ND28 ống chính không ghi cỡ nào khác: tạm lấy cỡ ở mũi, có câu báo kèm toạ độ", it.Ta().EndsWith(" | 100 | ", StringComparison.Ordinal) && it.Bao("DN100", "ký hiệu ống đứng", "(0; 0)"), it.Ta() + "; " + it.Cb());
        // ký hiệu đã có câu "TRỤC ĐỨNG DN100" riêng, mũi "DN80" vào cùng chỗ là cỡ ống chính
        Nha ro = new Nha(0, 4); for (int t = 0; t < 2; t++) { ro.Tang(t, "ONG", "ONG"); ro.Mui(t, "DN80", -2, 2, 0, 0); ro.Mui(t, "TRỤC ĐỨNG DN100", -2, 4, 0, 0); } ro.Chay();
        k.Dung("ND28 ký hiệu đã có câu \"TRỤC ĐỨNG DN100\", mũi \"DN80\" cùng chỗ: ống chính DN80 như trước, có câu báo", ro.Ta().EndsWith(" | 80 | 0: 100", StringComparison.Ordinal) && ro.Bao("DN80", "DN100", "(0; 0)"), ro.Ta() + "; " + ro.Cb());
    }

    // "TRỤC CHÍNH" nói cả ống nằm ngang: mũi vào giữa ống thì là cỡ của ống ấy, không dựng ống đứng
    static void TrucChinh(ThuKiem k)
    {
        Func<int, string, double, string> ta = delegate(int nt, string s, double x) { Nha n = nt == 1 ? new Nha(0) : new Nha(0, 4); for (int t = 0; t < nt; t++) { n.Tang(t, nt == 1 ? "ONG" : "DN80", nt == 1 ? "ONG" : "DN32"); n.Mui(t, s, 14, -2, x, 0); } return n.Chay().Ta(); };
        string mot = ta(1, "ỐNG CHÍNH DN80", 15.6), hai = ta(2, "ỐNG CHÍNH DN80", 15.6);
        k.Dung("ND29 mũi \"ỐNG CHÍNH DN80\" vào giữa ống: DN80, hai tầng chỉ có trục thật", mot.EndsWith(" | 80 | ", StringComparison.Ordinal) && hai.EndsWith(" | 80 | 0: 80", StringComparison.Ordinal), mot + " / " + hai);
        foreach (string s in new string[] { "ỐNG TRỤC CHÍNH DN80", "TRỤC CHÍNH CẤP NƯỚC CHỮA CHÁY DN80" })
        {
            k.Chu("ND29 \"" + s + "\" vào giữa ống, một tầng: là cỡ ống nằm ngang", ta(1, s, 15.6), mot);
            k.Chu("ND29 … hai tầng: không dựng ống đứng giả", ta(2, s, 15.6), hai);
        }
        k.Chu("ND29 \"TRỤC CẤP DN80\" vào giữa ống: vẫn là ống đứng", ta(2, "TRỤC CẤP DN80", 15.6).Split('|')[2], " 0: 80; 15,6: 80");
        k.Chu("ND29 \"TRỤC CHÍNH DN100\" vào ký hiệu ống đứng: cỡ của trục", ta(2, "TRỤC CHÍNH DN100", 0).Split('|')[2], " 0: 100");
        k.Chu("ND29 \"TRỤC CHÍNH DN100\" vào đầu ống không ký hiệu: vẫn là ống đứng", ta(2, "TRỤC CHÍNH DN100", 25).Split('|')[2], " 0: 80; 25: 100");
        // ống chính vẽ cắt từng đoạn, mũi vào đúng chỗ cắt có nhánh rẽ
        DuLieuQuet q = new DuLieuQuet(); Doan(q, 0, 0, 5, 0); Doan(q, 5, 0, 12, 0); Doan(q, 5, 0, 5, 9); MuiNd m = Mui(0, 5.1, 0.1, 80); m.Chinh = true; NhanDang.GanTruc(q, new List<MuiNd> { m });
        k.Dung("ND29 mũi vào chỗ cắt giữa hai đoạn thẳng hàng: là cỡ ống", q.OngDung.Count == 0 && q.Chu.Count == 1 && q.Chu[0].Chu == "DN80" && q.Chu[0].Loai == "dn", q.OngDung.Count + " ống đứng, " + q.Chu.Count + " chữ");
        k.Dung("ND29 nhận câu \"TRỤC CHÍNH\"; có chữ ĐỨNG, CẤP thì không", NhanDang.LaTrucChinh("ỐNG TRỤC CHÍNH DN80") && !NhanDang.LaTrucChinh("TRỤC ĐỨNG CHÍNH DN80") && !NhanDang.LaTrucChinh("TRỤC CHÍNH (ỐNG ĐỨNG) DN80") && !NhanDang.LaTrucChinh("TRỤC CẤP DN80"));
    }

    // ký hiệu ống đứng có hình lệch khỏi điểm chèn
    static void DungLech(ThuKiem k)
    {
        Func<double, string> ta = delegate(double e)
        {
            Nha n = new Nha(0, 4); for (int t = 0; t < 2; t++) { n.Tang(t, "DN100", "DN32"); KhoiNd r = n.Nd.Khoi.FindLast(delegate(KhoiNd b) { return b.Ten == "ONG DUNG"; }); if (e > 0) { r.X = -e; r.Y = e; r.Co = 0.85; } r.XChen = r.YChen = 0; }
            n.Net(0, "DN100", 1, -10, 0, 0, 0); n.Dq.Nguon = null; return n.Chay().Ta();
        };
        string dung = ta(0); k.Dung("ND30 ký hiệu ống đứng đúng tâm: trục DN100 nối hai tầng", dung.EndsWith(" | 100 | 0: 100", StringComparison.Ordinal), dung);
        k.Chu("ND30 tâm hình lệch 0,45 m, điểm chèn ở đầu ống: vẫn nối", ta(0.32), dung);
    }

    // đầu phun đã EXPLODE thành vòng tròn rời
    static void DauExplode(ThuKiem k)
    {
        Func<int, Nha> nha = delegate(int no)
        {
            Nha n = new Nha(0).Tang(0, "DN65", "DN32"); List<KhoiNd> bo = n.Nd.Khoi.FindAll(delegate(KhoiNd b) { return b.Ten == "SPRINKLER" && b.X > 24.5 - 3.5 * no; });
            foreach (KhoiNd b in bo) { n.Nd.Khoi.Remove(b); TronNd t = new TronNd(); t.X = b.X; t.Y = b.Y; t.R = 0.12; n.Nd.Tron.Add(t); } return n.Chay();
        };
        Nha a = nha(2); k.Dung("ND31 8 đầu phun là vòng tròn rời trên ống: không tính, có câu báo số cái và vị trí", a.Dq.Dau.Count == 20 && a.Bao("8 vòng tròn", "đầu phun", "(20,5; 2,8)"), a.Dq.Dau.Count + " đầu; " + a.Cb());
        k.Dung("ND31 đủ 28 đầu là block: không báo", !nha(0).Bao("vòng tròn"), nha(0).Cb());
        // vòng tròn vẽ thêm trên đầu phun đã nhận, vòng tròn ngoài ống, hai vòng tròn lẻ: không báo
        B b1 = new B().Mang("DN80", 1, "DN25", 3, "SPRINKLER", 4); for (int i = 1; i <= 3; i++) { Tron(b1, 3 * i, 1, 0.12); Tron(b1, 3 * i, 2.5, 0.12); } Tron(b1, 1.5, 1, 0.12); Tron(b1, 4.5, 1, 0.12); b1.Chay();
        k.Dung("ND31 vòng tròn trùng đầu phun đã nhận, ngoài ống, hai cái lẻ: không báo", b1.Nd.CanhBao.Count == 0, Cb(b1));
        B b2 = new B().Mang("DN80", 1, "DN25", 3, "SPRINKLER", 4); for (int i = 0; i < 3; i++) { Tron(b2, 1.5 + 3 * i, 1, 0.12); Tron(b2, 1.5 + 3 * i, 1, 0.08); } b2.Chay();
        k.Dung("ND31 ký hiệu hai vòng đồng tâm: đếm một lần", Bao(b2, "3 vòng tròn", "(1,5; 1)"), Cb(b2));
    }

    // trục họng chỉ có mũi chỉ, đứng sát ký hiệu trục sprinkler
    static void TrucHongSat(ThuKiem k)
    {
        Func<double, Nha> nha = delegate(double yh)
        {
            Nha n = new Nha(0, 4); for (int t = 0; t < 2; t++) { n.Tang(t, "DN100", "DN32"); n.Net(t, "DN65", 4, 0.35, yh, 14, yh); n.Khoi(t, "TU CHUA CHAY", 14, yh - 0.5, 0.6); n.Mui(t, "TRỤC ĐỨNG HỌNG NƯỚC DN65", -2, -2, 0.35, yh); } return n.Chay();
        };
        string xa = nha(-0.6).Ta(), sat = nha(-0.3).Ta();
        k.Dung("ND32 mũi vào đầu ống họng cách ký hiệu trục sprinkler 0,69 m: hai trục", xa.EndsWith("| 0,35: 65; 0: 100", StringComparison.Ordinal), xa);
        k.Dung("ND32 … cách 0,46 m: vẫn hai trục, trục sprinkler không thành DN65", sat.EndsWith("| 0,35: 65; 0: 100", StringComparison.Ordinal), sat + ", cách 0,69 m: " + xa);
        // ống cắt ở mép ký hiệu; đoạn ống ngắn nối vào ký hiệu; ống chính chạy qua, nhánh rẽ ngay cạnh: mũi vẫn là của ký hiệu
        foreach (string s in new string[] { "0.1", "0.3", "ngắn", "nhánh" })
        {
            DuLieuQuet q = new DuLieuQuet(); OngDungTho o = new OngDungTho(); o.R = 0.1; q.OngDung.Add(o); double x = 0.4;
            if (s == "ngắn") { Doan(q, 0, 0, 0.4, 0); Doan(q, 0.4, 0, 20, 0); } else if (s == "nhánh") { Doan(q, 0, 0, 20, 0); Doan(q, 0.4, 0, 0.4, 9); } else { x = s == "0.1" ? 0.1 : 0.3; Doan(q, x, 0, 20, 0); }
            NhanDang.GanTruc(q, new List<MuiNd> { Mui(0, x, 0, 100) });
            k.Dung("ND32 mũi vào đầu ống của chính ký hiệu (" + s + "): cỡ của ký hiệu, không thêm trục", q.OngDung.Count == 1 && o.Dn == 100, q.OngDung.Count + " trục, DN" + o.Dn);
        }
    }

    // câu "TRỤC ĐỨNG DN65" viết cạnh ký hiệu, không mũi chỉ
    static void TrucKhongMui(ThuKiem k)
    {
        Func<string, Nha> nha = delegate(string kieu)
        {
            Nha n = new Nha(0, 4); for (int t = 0; t < 2; t++) { n.Tang(t, "DN100", "DN32"); if (kieu == "mũi") n.Mui(t, "TRỤC ĐỨNG DN65", -2, 1, 0, 0); if (kieu == "cạnh") n.ChuRoi(t, -2.5, 0.4, "TRỤC ĐỨNG DN65"); if (kieu == "xa") n.ChuRoi(t, -3.2, 0.4, "TRỤC ĐỨNG DN65"); } return n.Chay();
        };
        string mui = nha("mũi").Ta(), khong = nha("").Ta(); k.Dung("ND33 có mũi: trục DN65; không ghi gì: theo ống DN100", mui.EndsWith("| 0: 65", StringComparison.Ordinal) && khong.EndsWith("| 0: 100", StringComparison.Ordinal), mui + " / " + khong);
        k.Chu("ND33 câu không mũi, hình bao chữ cách ký hiệu 0,64 m: như có mũi", nha("cạnh").Ta(), mui);
        Nha xa = nha("xa"); k.Dung("ND33 … cách 1,26 m: không dùng, có câu báo kèm toạ độ", xa.Ta() == khong && xa.Bao("DN65", "không có mũi chỉ", "(-2,2; 0,55)"), xa.Ta() + "; " + xa.Cb());
        // ký hiệu gần nhất đã có cỡ khác: giữ, có câu báo; hai chữ quanh hai ký hiệu: mỗi chữ một ký hiệu gần nhất, không theo thứ tự vẽ
        foreach (bool dao in new bool[] { false, true })
        {
            Nha n = new Nha(0); foreach (double x in new double[] { 0, 0.9, 9 }) { OngDungTho o = new OngDungTho(); o.X = x; n.Dq.OngDung.Add(o); } n.Dq.OngDung[2].Dn = 125;
            n.ChuRoi(0, 1, 0.2, "TRỤC ĐỨNG DN65"); n.ChuRoi(0, -2.1, 0.2, "TRỤC ĐỨNG DN100"); n.ChuRoi(0, 9, 0.2, "TRỤC ĐỨNG DN80"); if (dao) n.Roi.Reverse();
            NhanDang.GhepChuTruc(n.Dq, n.ChuMui, n.Truc, n.Roi); List<OngDungTho> d = n.Dq.OngDung; string cb = string.Join(" | ", n.Dq.CanhBao.ToArray());
            k.Chu("ND33 mỗi chữ cho ký hiệu gần nhất, ký hiệu đã có cỡ thì giữ" + (dao ? " (đảo thứ tự vẽ)" : ""), d[0].Dn + " " + d[1].Dn + " " + d[2].Dn, "100 65 125");
            k.Dung("ND33 … có câu báo chữ bị bỏ", n.Dq.CanhBao.Count == 1 && cb.Contains("DN80") && cb.Contains("DN125") && cb.Contains("(9; 0)"), cb);
        }
        // "TRỤC CHÍNH DN80" không mũi, viết dọc ống nằm ngang: cỡ của ống ấy
        Nha c = new Nha(0).Tang(0, "ONG", "ONG"); c.ChuRoi(0, 13, 0.2, "TRỤC CHÍNH DN80"); c.Chay();
        k.Dung("ND33 \"TRỤC CHÍNH DN80\" viết dọc ống chính: ống chính DN80", c.Ta().EndsWith(" | 80 | ", StringComparison.Ordinal), c.Ta() + "; " + c.Cb());
    }

    // nét của hệ khác và nét người dùng bỏ phải còn trong số liệu quét để chữ DN của chúng không dính sang ống sprinkler
    static void NetHeKhac(ThuKiem k)
    {
        B b = new B().Mang("ONG CHUA CHAY", 1, "ONG CHUA CHAY", 3, "SPRINKLER", 2); b.Net("ONG THOAT NUOC MUA", 5, -0.9, 0, -0.9, 20).Tang = 1; b.Net("ONG CAP NUOC SINH HOAT", 5, 1, 2, 3, 4, 5, 6); b.Net("NUOC SINH HOAT", 5, 1, 3, 2, 3);
        b.Net("ONG CHUA CHAY", 6, 30, 0, 30, 9); b.Nd.NguoiDung["M:ONG CHUA CHAY|6"] = "khong"; NetNd kin = b.Net("0", 8, 40, 0, 41, 0, 41, 1); kin.Kin = true; b.Nd.NguoiDung["L:0"] = "khong"; // người dùng bỏ
        foreach (string l in new string[] { "TUONG", "0-TRUC", "DIM", "ONG GIO THAI", "ONG LUON DAY DIEN", "XA GO", "LAY LA" }) b.Net(l, 7, 50, 0, 50, 9); NetNd may = May(b, "ONG THOAT NUOC MUA", 5);
        b.Nd.NguoiDung["L:ONG THOAT TRAN"] = "ong"; b.Net("ONG THOAT TRAN", 2, 0, 20, 9, 20); // hệ khác theo tên nhưng người dùng nhận là ống
        NetNd boXd = new NetNd(); boXd.Tang = 2; boXd.Layer = "ONG CHUA CHAY"; boXd.X = new double[] { 60, 61 }; boXd.Y = new double[] { 1, 2 }; b.Nd.NetBo.Add(boXd); b.Chay();
        List<string> ds = new List<string>(); foreach (DoanTho d in b.Nd.NetNgoai()) ds.Add(d.Layer + " t" + d.Tang + " " + d.X1 + "," + d.Y1 + ">" + d.X2 + "," + d.Y2);
        k.Chu("ND34 nét hệ khác, nét người dùng bỏ: đủ cạnh, đúng tầng; tường, trục, ống gió, ống luồn, đám mây, nét đã nhận là ống thì không", string.Join("; ", ds.ToArray()).Replace("-0.9", "-0,9"),
            "ONG THOAT NUOC MUA t1 -0,9,0>-0,9,20; ONG CAP NUOC SINH HOAT t0 1,2>3,4; ONG CAP NUOC SINH HOAT t0 3,4>5,6; NUOC SINH HOAT t0 1,3>2,3; ONG CHUA CHAY t0 30,0>30,9; 0 t0 40,0>41,0; 0 t0 41,0>41,1; 0 t0 41,1>40,0; ONG CHUA CHAY t2 60,1>61,2");
    }

    // ống chính layer chinh, hai chữ DN65 cách tim yc (m)
    static Nha ChinhDn65(string chinh, double yc) { Nha n = new Nha(0).Tang(0, chinh, "ONG"); foreach (double x in new double[] { 1.5, 20 }) n.Chu(0, x, yc, 0, "DN65"); return n; }
    const string DUNG65 = "46,3 | 65 | ";

    // nét chạy dọc sát ống chính mà không phải ống hệ nước khác: không giành chữ DN của ống
    static void NetCanhOng(ThuKiem k)
    {
        foreach (string chinh in new string[] { "ONG", "PCCC_ONG_DN100" })
        {
            k.Chu("ND36 ống chính " + chinh + " chữ DN65, không nét nào bên cạnh", ChinhDn65(chinh, 0.25).Chay().Ta(), DUNG65);
            Nha n = ChinhDn65(chinh, 0.25); foreach (double y in new double[] { 0.057, -0.057 }) n.Net(0, "VIEN", 5, 0, y, 25, y); n.Nd.NguoiDung["M:VIEN|5"] = "khong"; n.Chay();
            k.Dung("ND36 " + chinh + ": viền ống hai nét, người dùng chọn bỏ ⇒ chữ vẫn của ống", n.Ta() == DUNG65 && !n.Bao("hệ khác"), n.Ta() + "; " + n.Cb());
            n = ChinhDn65(chinh, 0.25); n.Net(0, "0", 7, 1.1, 0.13, 1.9, 0.13); n.Net(0, "0", 7, 19.6, 0.13, 20.4, 0.13); n.Nd.NguoiDung["L:0"] = "khong"; k.Chu("ND36 " + chinh + ": gạch chân chữ, người dùng chọn bỏ", n.Chay().Ta(), DUNG65);
            n = ChinhDn65(chinh, 0.25); NetNd xd = n.Net(0, "ONG", 1, 0, 0, 25, 0); n.Nd.Net.Remove(xd); n.Nd.NetBo.Add(xd); k.Chu("ND36 " + chinh + ": nét trùng đã gán XData bỏ", n.Chay().Ta(), DUNG65);
            foreach (string l in new string[] { "MANG CAP", "THANG CAP", "CAP MANG LAN", "XA BTCT", "TT", "TRUC TT", "DIEN NHE", "ONG GIO", "TUONG", "DAM", "TUONG BE NUOC", "NUOC CHUA CHAY", "NUOC CC", "CTN-PCCC" })
            {
                n = ChinhDn65(chinh, 0.3); foreach (double y in new double[] { 0.5, 0.7 }) n.Net(0, l, 5, 0, y, 25, y); n.Chay();
                k.Dung("ND37 " + chinh + ": hai nét layer \"" + l + "\" sát chữ hơn ống ⇒ chữ vẫn của ống, không báo hệ khác", n.Ta() == DUNG65 && !n.Bao("hệ khác"), n.Ta() + "; " + n.Cb());
            }
        }
    }

    // mũi DN100 bắt đúng nút tê (17; 0), ống chính ghi DN100 ở đầu và DN65 ở cuối
    static void MuiVaoTe(ThuKiem k)
    {
        foreach (bool ghi in new bool[] { false, true })
        {
            Nha n = new Nha(0); n.Net(0, "ONG", 1, 0, 0, 25, 0); n.Khoi(0, "ONG DUNG", 0, 0, 0.2); n.Chu(0, 1.5, 0.25, 0, "DN100"); n.Chu(0, 23, 0.25, 0, "DN65");
            for (int i = 0; i < 7; i++) { double x = 3 + 3.5 * i; n.Net(0, "ONG", 3, x, 0, x, 11.4); if (i != 4 || ghi) n.Chu(0, x - 0.3, 5, Math.PI / 2, "DN32"); for (int j = 1; j <= 4; j++) n.Khoi(0, "SPRINKLER", x, 2.8 * j, 0.3); }
            n.Mui(0, "DN100", 15.5, 1.5, 17, 0); n.Chay(); int te = 0; foreach (DoanMang d in n.M.Doan) if (Math.Abs(n.M.Nut[d.Tu].X - 17) < 1e-6 && Math.Abs(n.M.Nut[d.Toi].X - 17) < 1e-6) te = Math.Max(te, d.Dn);
            string pb = n.Ta().Split('|')[0].Trim();
            if (ghi) k.Dung("ND38 mũi DN100 vào nút tê, nhánh ghi DN32 ⇒ chữ của ống chính", te == 32 && pb == "22,7" && !n.Bao("giữa hai ống"), "nhánh DN" + te + ", " + n.Ta() + "; " + n.Cb());
            else k.Dung("ND38 mũi DN100 vào nút tê, nhánh không ghi cỡ ⇒ không dùng chữ, báo toạ độ", te == 32 && pb == "25,2" && n.Bao("giữa hai ống", "DN100 (17; 0)"), "nhánh DN" + te + ", " + n.Ta() + "; " + n.Cb());
        }
    }

    // quet-6 đi hết đường: ống hệ nước khác chạy song song cách ống chính 0,9 m, chữ DN150 của nó cách nó 0,25 m, cách ống chính 0,65 m
    static Nha CoNetSat(string layer, params double[] xChu) { Nha n = new Nha(0).Tang(0, "ONG", "ONG"); n.Chu(0, 1, 0.3, 0, "DN65"); if (layer != "") n.Net(0, layer, 5, 0, -0.9, 25, -0.9); foreach (double x in xChu) n.Chu(0, x, -0.65, 0, "DN150"); return n; }
    static void OngNuocCanhOng(ThuKiem k)
    {
        Nha goc = CoNetSat("").Chay(); k.Chu("ND39 ống chính DN65, không có ống thoát nước", goc.Ta(), DUNG65);
        foreach (string l in new string[] { "ONG THOAT NUOC MUA", "NUOC MUA", "NƯỚC MƯA", "CTN", "CTN-NUOC NONG", "P-DRAIN" })
        {
            Nha n = CoNetSat(l, 12.5).Chay(); k.So("ND39 thêm ống layer \"" + l + "\" có chữ DN150: PB như không có ống ấy", n.Kq.PB_m, goc.Kq.PB_m, 1e-9);
            k.Dung("ND39 … ống chính giữ DN65, báo toạ độ chữ không dùng", n.Ta() == goc.Ta() && n.Bao("hệ khác", "DN150 (12,5; -0,65)"), n.Ta() + "; " + n.Cb());
        }
        // ống chính của chính bản vẽ nằm trên layer "NUOC": nét thừa cùng layer không phải hệ khác
        Func<bool, Nha> cung = delegate(bool thua) { Nha n = new Nha(0).Tang(0, "NUOC", "DN32"); foreach (double x in new double[] { 1.5, 20 }) n.Chu(0, x, 0.3, 0, "DN65"); n.Nd.NguoiDung["M:NUOC|1"] = "ong"; if (thua) n.Net(0, "NUOC", 5, 0, 0.5, 25, 0.5); return n.Chay(); };
        string dung = cung(false).Ta(); k.Dung("ND39 ống chính layer \"NUOC\", người dùng nhận là ống: DN65", dung == DUNG65, dung); k.Chu("ND39 … thêm nét cùng layer khác màu sát chữ: số không đổi", cung(true).Ta(), dung);
    }

    // nét tên lạ hẳn: số không đổi, chữ nghi của nét ấy thì có một câu báo kèm toạ độ
    static void NetLaCanhOng(ThuKiem k)
    {
        const string LA = "nét lạ"; string khong = CoNetSat("", 12.5).Chay().Ta();
        Nha n = CoNetSat("M-01", 12.5).Chay(); k.Dung("ND40 nét layer lạ sát chữ DN150 hơn ống: số như không có nét, một câu báo có toạ độ", n.Ta() == khong && n.M.CanhBao.FindAll(delegate(string s) { return s.Contains(LA) && s.Contains("DN150 (12,5; -0,65)"); }).Count == 1, n.Ta() + " / " + khong + "; " + n.Cb());
        n = CoNetSat("M-01", 9, 16).Chay(); k.Dung("ND40 nét lạ có hai chữ DN150: một câu, nêu cả hai chỗ", n.M.CanhBao.FindAll(delegate(string s) { return s.Contains(LA); }).Count == 1 && n.Bao(LA, "(9; -0,65)", "(16; -0,65)"), n.Cb());
        n = CoNetSat("", 12.5).Chay(); k.Dung("ND40 không có nét lạ: không báo", !n.Bao(LA), n.Cb());
        foreach (string l in new string[] { "TUONG", "MANG CAP", "ONG GIO", "DIEN NHE" }) { n = CoNetSat(l, 12.5).Chay(); k.Dung("ND40 nét layer \"" + l + "\": không phải nét lạ, số không đổi, không báo", n.Ta() == khong && !n.Bao(LA), n.Ta() + "; " + n.Cb()); }
        n = ChinhDn65("ONG", 0.3); n.Net(0, "M-01", 5, 0, 0.5, 25, 0.5); n.Chay(); k.Dung("ND40 chữ sát nét lạ nhưng cùng cỡ với chữ kia của ống: không báo", n.Ta() == DUNG65 && !n.Bao(LA), n.Ta() + "; " + n.Cb());
        n = CoNetSat("", 12.5); n.Net(0, "M-01", 5, 12, -0.7, 13, -0.7); n.Chay(); k.Dung("ND40 nét lạ ngắn 1 m (gạch chân chữ): không báo", n.Ta() == khong && !n.Bao(LA), n.Ta() + "; " + n.Cb());
    }

    // cỡ trục lấy từ chữ ở mũi chỉ hoặc từ chữ không mũi viết cạnh ký hiệu: câu báo đúng cho cả hai
    static void LoiCoTruc(ThuKiem k)
    {
        foreach (bool mui in new bool[] { true, false })
        {
            Nha n = new Nha(0).Tang(0, "DN100", "DN32"); if (mui) n.Mui(0, "TRỤC ĐỨNG DN65", -2, 1, 0, 0); else n.ChuRoi(0, -2.5, 0.4, "TRỤC ĐỨNG DN65"); n.Chay();
            k.Dung("ND41 cỡ trục nhỏ hơn ống nối, chữ " + (mui ? "có mũi chỉ" : "không mũi chỉ") + ": câu báo nói cả hai cách ghi", n.Bao("lấy DN65 theo chữ ở mũi chỉ hoặc chữ viết cạnh ký hiệu", "(0; 0)"), n.Cb());
        }
    }

    static void HaiMuiMotHandle(ThuKiem k)
    {
        Nha n = new Nha(0, 4); for (int t = 0; t < 2; t++) { n.Tang(t, "DN100", "DN32"); n.Nd.Khoi.RemoveAll(delegate(KhoiNd b) { return b.Ten == "ONG DUNG"; }); foreach (double x in new double[] { 0, 25 }) { MuiNd m = Mui(t, x, 0, 100); m.Handle = "ML" + t; n.Truc.Add(m); } } n.Chay();
        List<string> h = new List<string>(); foreach (OngDungTho o in n.Dq.OngDung) h.Add(o.Handle);
        k.Chu("ND35 một MLeader hai mũi vào hai trục không ký hiệu: mỗi trục một handle", string.Join(" ", h.ToArray()), "ML0 ML0/2 ML1 ML1/2");
        k.Chu("ND35 … hai trục DN100", n.Ta().Split('|')[2], " 0: 100; 25: 100");
        PhienThuyLuc.SuaDn(n.M.Doan.Find(delegate(DoanMang d) { return d.OngDung && n.M.Nut[d.Tu].X == 0; }).Khoa, 65); n.Giai();
        k.Chu("ND35 sửa tay DN một trục: trục kia giữ nguyên", n.Ta().Split('|')[2], " 0: 65; 25: 100");
    }
}
