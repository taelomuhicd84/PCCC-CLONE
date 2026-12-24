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
        public void Chu(double x, double y, double goc) { ChuNd c = new ChuNd(); c.X = x; c.Y = y; c.Goc = goc; Nd.Chu.Add(c); }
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
        CoTrongTen(k); LayerDn(k); CungMau(k); LayerKhong(k); VoNghia(k); KhongCoSprinkler(k); TuVaTruc(k); NguoiDung(k); ChuThich(k); UngVien(k); CauChu(k); MuiChi(k); KhoiLa(k); SaiDonVi(k);
    }

    // bản vẽ mm mà đơn vị ghi là mét: nét dài gấp 1 000 lần ⇒ dừng với câu nói rõ đơn vị, không dựng lưới tới hết bộ nhớ
    static void SaiDonVi(ThuKiem k)
    {
        B b = new B(); for (int i = 0; i < 1000; i++) b.Net("0", 7, 0, 10 * i, 4000, 10 * i);
        string loi = ""; try { b.Chay(); } catch (InvalidOperationException ex) { loi = ex.Message; }
        k.Dung("ND nét dài bất thường ⇒ câu lỗi nói đơn vị bản vẽ", loi.Contains("INSUNITS"), loi);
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
        k.Dung("ND13 lưới trục kéo dài qua các cụm: không báo", d.Nd.CanhBao.Count == 0, string.Join(" | ", d.Nd.CanhBao.ToArray()));
    }

    static void KhongCoSprinkler(ThuKiem k)
    {
        // báo cháy: đầu báo trên dây tín hiệu, có vài nét trên layer DN chép theo bản vẽ mẫu
        B b = new B().Mang("FA-SMOKE", 240, "0", 240, "BC_KHOI", 5); foreach (KhoiNd x in b.Nd.Khoi) x.Ma = "BC_KHOI";
        for (int i = 0; i < 14; i++) b.Khoi("Den bao phong", 3 * (i % 3 + 1), 1 + 3 * (i % 5), 0.6);
        b.Net("$.2.8DN32", 3, 0, 30, 10, 30);
        b.Chay();
        k.Dung("ND6 bản vẽ báo cháy: 0 ống, 0 đầu, 0 tủ, 0 ống đứng", b.Ong == 0 && b.Dem("dau") + b.Dem("tu") + b.Dem("dung") == 0, b.Ong + " ống");
        k.Dung("ND6 câu báo nêu số nét, layer, cách làm", b.Nd.CanhBao.Count == 2 && b.Nd.CanhBao[0].Contains("7 nét trên các layer 0") && b.Nd.CanhBao.TrueForAll(c => c.Contains("bấm nút Nhận và quét lại")), string.Join(" | ", b.Nd.CanhBao.ToArray()));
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
        b.Khoi("100", 0, 0, 0.2); b.Khoi("Dam 100x200", 3, 0, 0.2); b.Khoi("A-100", 6, 6, 0.2); b.Khoi("ZZ4", 20, 0, 0.2).R = 0.1; b.Khoi("ZZ5", 10, 0, 0.2).R = 0.1;
        TronNd t1 = new TronNd(), t2 = new TronNd(), t3 = new TronNd(); t1.X = 20; t1.R = 0.31; t2.X = 20; t2.Y = 0.1; t2.R = 0.1; t3.X = 20; t3.R = 0.9;
        b.Nd.Tron.Add(t1); b.Nd.Tron.Add(t2); b.Nd.Tron.Add(t3);
        b.Chay();
        k.Dung("ND7 tủ tên vô nghĩa: có vòng tầm phủ và ống chạm; bình chữa cháy có vòng nhưng không ống thì không", b.Nd.Khoi[0].Nhan == "tu" && b.Nd.Khoi[1].Nhan == "");
        k.Dung("ND7 tủ theo tên, theo block con; mặt bằng chứa tủ thì không", b.Nd.Khoi[2].Nhan == "tu" && b.Nd.Khoi[3].Nhan == "tu" && b.Nd.Khoi[4].Nhan == "");
        k.Dung("ND7 \"100\" là ống đứng, \"Dam 100x200\", \"A-100\" thì không", b.Nd.Khoi[5].Nhan == "dung" && b.Nd.Khoi[6].Nhan == "" && b.Nd.Khoi[7].Nhan == "");
        k.Dung("ND7 vòng tròn nhỏ ở đầu ống là ống đứng, ở giữa ống thì không", b.Nd.Khoi[8].Nhan == "dung" && b.Nd.Khoi[9].Nhan == "");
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
}
