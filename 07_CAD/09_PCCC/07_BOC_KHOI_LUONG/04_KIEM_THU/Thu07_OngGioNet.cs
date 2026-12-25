// Thử ghép ống gió vẽ hai nét và xét hệ của ống. Bản vẽ trong ca thử là hình bịa, toạ độ mét; số mong đợi tính tay, phép tính ghi cạnh từng ca.
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.KhoiLuong;

namespace TKPCCC.TinhToan
{
    public static class Thu07_OngGioNet
    {
        static int so;
        static NetKl N(params double[] p) { return new NetKl { Lop = "DUCT", Handle = "N" + ++so, P = p }; }
        static NetKl Hop(double x0, double y0, double x1, double y1) { return N(x0, y0, x1, y0, x1, y1, x0, y1, x0, y0); }
        static ChuCoGio C(double x, double y, int r, int c, string he) { return new ChuCoGio { X = x, Y = y, R = r, C = c, He = he }; }
        static KqOngNet Ghep(List<NetKl> net, params ChuCoGio[] chu) { return KlOngGioNet.Ghep(net, chu.ToList(), 2, new List<double[]>(), new List<double[]>(), new List<double[]>()); }
        static string Ke(KqOngNet kq) { return string.Join(" ", kq.Ong.Select(o => (o.Co == null ? Math.Round(o.RongVe * 1000) + "x?" : o.Co.R + "x" + o.Co.C) + ":" + Math.Round(o.Dai, 2).ToString(System.Globalization.CultureInfo.InvariantCulture)).OrderBy(s => s, StringComparer.Ordinal).ToArray()); }

        public static void Chay(ThuKiem k)
        {
            // hai mép 6 m cách 0,6 m, bích ngang ở 1,11; 2,22; 3,33; 4,44; 5,55 m: một ống 6 m, bích không thành ống ngang
            List<NetKl> n = new List<NetKl> { N(0, 0, 6, 0), N(0, 0.6, 6, 0.6) };
            for (int i = 1; i <= 5; i++) n.Add(N(1.11 * i, 0, 1.11 * i, 0.6));
            k.Chu("hai mép + bích", Ke(Ghep(n, C(3, 1, 600, 300, ""))), "600x300:6");
            k.Dung("bích nằm trong ống, không báo là nét chưa rõ", Ghep(n, C(3, 1, 600, 300, "")).Dung.Count == 7);
            k.Chu("chữ 300x600 mà vẽ rộng 600", Ke(Ghep(n, C(3, 1, 300, 600, ""))), "300x600:6");
            k.Chu("không có chữ, rộng tròn 600: nhận, thiếu cao", Ke(Ghep(n)), "600x?:6");
            n.Add(N(-0.2, 0.3, 6.2, 0.3)); // nét tim không chia ống làm hai ống 300
            k.Chu("có nét tim", Ke(Ghep(n, C(3, 1, 600, 300, ""))), "600x300:6");

            // nhãn ống ghi luôn lưu lượng, nằm trong lòng ống 10 × 0,8 m: vẫn là ống; dòng bảng thông số quạt 6 × 1 m không có cỡ ống thì không đếm nhưng phải báo; khung 2 × 1 m quanh thông số quạt thì bỏ
            Func<List<NetKl>, double, double, ChuCoGio[], KqOngNet> coQuat = (net, x, y, co) => KlOngGioNet.Ghep(net, co.ToList(), 2, new List<double[]>(), new List<double[]> { new[] { x, y } }, new List<double[]>());
            k.Chu("nhãn ống có cả m3/h", Ke(coQuat(new List<NetKl> { N(0, 0, 10, 0), N(0, 0.8, 10, 0.8) }, 5, 0.4, new[] { C(5, 0.4, 800, 400, "") })), "800x400:10");
            KqOngNet bangQuat = coQuat(new List<NetKl> { Hop(0, 0, 6, 1) }, 3, 0.5, new ChuCoGio[0]);
            k.Dung("dòng bảng thông số quạt: không đếm, có báo", bangQuat.Ong.Count == 0 && bangQuat.KhongRo.Count == 1);
            bangQuat = coQuat(new List<NetKl> { Hop(0, 0, 2, 1) }, 1, 0.5, new ChuCoGio[0]);
            k.Dung("khung nhỏ quanh thông số quạt: bỏ, không báo", bangQuat.Ong.Count == 0 && bangQuat.KhongRo.Count == 0);
            // ống hai nét đứng bắt chéo qua ống block nằm ngang rộng 1 m: là hai ống; nằm trùng ống block thì là một
            Func<double[], KqOngNet> coBlock = b => KlOngGioNet.Ghep(new List<NetKl> { N(4.8, -5, 4.8, 5), N(5.2, -5, 5.2, 5) }, new List<ChuCoGio> { C(5, 3, 400, 300, "") }, 2, new List<double[]>(), new List<double[]>(), new List<double[]> { b });
            k.Chu("ống hai nét bắt chéo ống block", Ke(coBlock(new double[] { 0, 0, 10, 0, 1 })), "400x300:10");
            k.Chu("ống hai nét trùng ống block", Ke(coBlock(new double[] { 5, -5, 5, 5, 0.4 })), "");
            // tường buồng thang, băng tải: cả layer không có chữ cỡ nào thì không đếm, chỉ báo; người dùng đã gán layer là ống gió thì đếm
            Func<string[], KqOngNet> layerLa = tin => KlOngGioNet.Ghep(new List<NetKl> { N(0, 0, 20, 0), N(0, 0.6, 20, 0.6) }, new List<ChuCoGio>(), 2, new List<double[]>(), new List<double[]>(), new List<double[]>(), tin);
            k.Dung("layer không có chữ cỡ ống: không đếm, có báo 20 m", layerLa(new string[0]).Ong.Count == 0 && layerLa(new string[0]).KhongRo.Sum(o => o.Dai) == 20);
            k.Chu("layer đã gán là ống gió: đếm", Ke(layerLa(new[] { "DUCT" })), "600x?:20");

            KqOngNet le = Ghep(new List<NetKl> { N(0, 0, 6, 0), N(0, 0.617, 6, 0.617) }, C(3, 1, 400, 200, ""));
            k.Chu("rộng 617 không khớp chữ, không tròn 50: không đếm", Ke(le), "");
            k.So("rộng lẻ thì báo 6 m", le.KhongRo.Sum(o => o.Dai), 6, 1e-6);
            k.Dung("một mép thì không thành ống", Ghep(new List<NetKl> { N(0, 0, 6, 0) }).Ong.Count == 0);

            // vỏ bọc 50 mm quanh ống 700: lấy vòng trong; hai ống song song cách nhau 0,5 m (0,4 m giữa hai vỏ): khoảng hở không phải ống
            n = new List<NetKl> { Hop(0, 0, 5, 0.7), Hop(0, -0.05, 5, 0.75), Hop(0, 1.2, 5, 1.9), Hop(0, 1.15, 5, 1.95) };
            k.Chu("vỏ bọc, hai ống song song", Ke(Ghep(n, C(2, 0.3, 700, 300, ""), C(2, 1.5, 700, 300, ""))), "700x300:5 700x300:5");

            // cút: ống ngang tim y = 0,3 từ x = 0 tới 4; ống đứng tim x = 5 từ y = 1,3 tới 4,3; thân cút là một tứ giác.
            // Giao tim (5; 0,3): ngang 4 + 1 = 5 m; đứng 3 + 1 = 4 m
            n = new List<NetKl> { Hop(0, 0, 4, 0.6), Hop(4.7, 1.3, 5.3, 4.3), N(4, 0, 5.3, 1.3, 4.7, 1.3, 4, 0.6, 4, 0) };
            k.Chu("cút tính tới giao tim", Ke(Ghep(n, C(2, 0.3, 600, 300, ""))), "600x300:4 600x300:5");

            // né: tim y = 0,3 tới x = 3; đoạn chéo 45° đi (3; 0,3) tới (4,4; 1,7); tim y = 1,7 từ 4,4 tới 6,4. Tổng 3 + 1,4 × √2 + 2 = 6,98 m
            n = new List<NetKl> { Hop(0, 0, 3, 0.6), Hop(4.4, 1.4, 6.4, 2), N(3, 0, 3.6121, 0.4879, 4.2121, 1.0879, 4.4, 1.4), N(3, 0.6, 3.1879, 0.9121, 3.7879, 1.5121, 4.4, 2) };
            k.So("ống né, đoạn chéo không tính hai lần", Ghep(n, C(2, 0.3, 600, 300, ""), C(5, 1.7, 600, 300, "")).Ong.Sum(o => o.Dai), 5 + 1.4 * Math.Sqrt(2), 0.001);

            // côn 600 về 400 dài 0,5 m: ống 600 dài 3 m nhận thêm côn = 3,5; ống 400 dài 2 m
            n = new List<NetKl> { Hop(0, 0, 3, 0.6), N(3, 0, 3.5, 0.1), N(3, 0.6, 3.5, 0.5), Hop(3.5, 0.1, 5.5, 0.5) };
            k.Chu("côn cộng vào ống lớn", Ke(Ghep(n, C(1, 0.3, 600, 300, ""), C(4.5, 0.3, 400, 300, ""))), "400x300:2 600x300:3.5");
            // khoảng hở 1 m không có nét (chỗ đặt quạt): không nối
            n = new List<NetKl> { Hop(0, 0, 3, 0.6), Hop(4, 0, 6, 0.6) };
            k.Chu("chỗ đặt quạt không phải ống", Ke(Ghep(n, C(1, 0.3, 600, 300, ""))), "600x300:2 600x300:3");

            // quạt 0,436 × 0,672 (khung trong 0,4 × 0,636) giữa hai côn 0,3 m, hở 0,022 m, có nét nối bên hông: quạt không thành ống, côn cộng vào ống: 3 + 0,3 và 2 + 0,3
            n = new List<NetKl> { Hop(0, 0, 3, 0.6), N(3, 0, 3.3, 0.08, 3.3, 0.52, 3, 0.6), Hop(3.322, -0.036, 3.758, 0.636), Hop(3.34, -0.018, 3.74, 0.618), N(4.08, 0, 3.78, 0.08, 3.78, 0.52, 4.08, 0.6), Hop(4.08, 0, 6.08, 0.6) };
            k.Chu("quạt giữa hai côn không phải ống", Ke(Ghep(n, C(1, 0.3, 600, 300, ""))), "600x300:2.3 600x300:3.3");

            // tê: ống chính 600 dài 6 m, mép trên hở từ 2 tới 2,4; nhánh 400 từ y = 0,6 lên 2,6: 2 + 0,3 tới tim ống chính = 2,3
            n = new List<NetKl> { N(0, 0, 6, 0), N(0, 0.6, 2, 0.6, 2, 2.6), N(2.4, 2.6, 2.4, 0.6, 6, 0.6) };
            KqOngNet te = Ghep(n, C(1, 0.3, 600, 300, ""), C(2.6, 2, 400, 300, ""), C(5, 0.3, 600, 300, ""));
            k.So("tê: ống chính đủ 6 m qua chỗ hở", te.Ong.Where(o => o.Co.R == 600).Sum(o => o.Dai), 6, 1e-6);
            k.So("tê: nhánh tới tim ống chính 2,3 m", te.Ong.Where(o => o.Co.R == 400).Sum(o => o.Dai), 2.3, 1e-6);

            // hộp có hai nét chéo là trục đứng; khung quanh chữ "3 KW" là bảng quạt; ống giữa hai dấu ngắt là mẫu; ống đã đếm bằng block thì thôi
            List<NetKl> hop = new List<NetKl> { Hop(0, 0, 1.2, 0.6), N(0, 0, 1.2, 0.6), N(0, 0.6, 1.2, 0) }, ong = new List<NetKl> { Hop(0, 0, 2, 0.6) };
            List<ChuCoGio> chu = new List<ChuCoGio> { C(1, 1, 600, 300, "") }; List<double[]> khong = new List<double[]>();
            k.Dung("trục đứng không phải ống", Ghep(hop, chu[0]).Ong.Count == 0);
            k.Dung("khung bảng quạt", KlOngGioNet.Ghep(ong, chu, 2, khong, new List<double[]> { new[] { 1, 0.3 } }, khong).Ong.Count == 0);
            KqOngNet mau = KlOngGioNet.Ghep(ong, chu, 2, new List<double[]> { new[] { 0.0, 0 }, new[] { 2.0, 0 } }, khong, khong);
            k.Dung("ống mẫu giữa hai dấu ngắt", mau.Ong.Count == 0 && Math.Abs(mau.KyHieu - 2) < 1e-6);
            k.Dung("không đếm hai lần với block", KlOngGioNet.Ghep(ong, chu, 2, khong, khong, new List<double[]> { new[] { 0, 0.3, 2, 0.3, 0.6 } }).Ong.Count == 0);

            // ống 0 tới 4,5 và 4 tới 7: chồng 0,5; lệch tim 0,1 hoặc nằm trọn trong nhau thì không trừ
            k.So("hai block ống chồng đầu", KlOngGioNet.ChongDau(new[] { 0, 0, 4.5, 0 }, new[] { 7.0, 0, 4, 0 }), 0.5, 1e-9);
            k.Dung("lệch tim, nằm trọn: không trừ", KlOngGioNet.ChongDau(new[] { 0, 0, 4.5, 0 }, new[] { 7, 0.1, 4, 0.1 }) == 0 && KlOngGioNet.ChongDau(new[] { 0, 0, 4.5, 0 }, new[] { 1.0, 0, 2, 0 }) == 0);

            // hệ: chữ cạnh ống > tên layer > hồ sơ
            HoSoGio hk = KlOngGioNet.HoSo(new[] { "MAT BANG HUT KHOI", "CAP GIO BU HUT KHOI TANG HAM" }, new[] { "DUCT" }, chu), dh = KlOngGioNet.HoSo(new[] { "MAT BANG HUT KHOI" }, new[] { "AIR DUCT RETURN" }, chu), tr = KlOngGioNet.HoSo(new[] { "MAT BANG" }, new[] { "DUCT" }, chu);
            ChuCoGio ei = C(0, 0, 600, 250, "thai"); ei.Ei = "EI60";
            string[][] ca = {
                new[] { "SEAD > layer thải", KlOngGioNet.He("M-E-DUCT-50", C(0, 0, 1, 1, "hut_khoi"), tr), "hut" }, new[] { "PAD", KlOngGioNet.He("M-O-DUCT-50", C(0, 0, 1, 1, "tang_ap"), tr), "tang_ap" },
                new[] { "EAD không EI là gió thải", KlOngGioNet.He("M-E-DUCT-50", C(0, 0, 1, 1, "thai"), hk), "thai" }, new[] { "EAD có EI là hút khói", KlOngGioNet.He("AC-EXHAUST", ei, tr), "hut" },
                new[] { "OAD, hồ sơ có bù khói", KlOngGioNet.He("M-O-DUCT-50", C(0, 0, 1, 1, "cap_bu"), hk), "bu" }, new[] { "OAD, hồ sơ không có bù khói", KlOngGioNet.He("M-O-DUCT-50", C(0, 0, 1, 1, "cap_bu"), tr), "tuoi" },
                new[] { "layer M-PRES-DUCT", KlOngGioNet.He("M-PRES-DUCT", null, tr), "tang_ap" }, new[] { "layer thải, hồ sơ hút khói", KlOngGioNet.He("MVAC-EXH DUCT", null, hk), "hut" }, new[] { "layer thải, hồ sơ khác", KlOngGioNet.He("MVAC-EXH DUCT", null, tr), "thai" },
                new[] { "ống hồi", KlOngGioNet.He("AIR DUCT RETURN", null, dh), "dieu_hoa" }, new[] { "ống cấp cạnh ống hồi", KlOngGioNet.He("AIR DUCT SUPPLY", null, dh), "dieu_hoa" },
                new[] { "một loại duct, hồ sơ hút khói", KlOngGioNet.He("DUCT", null, hk), "hut" }, new[] { "một loại duct, không rõ hồ sơ", KlOngGioNet.He("DUCT", null, tr), "" } };
            foreach (string[] c in ca) k.Chu("hệ: " + c[0], c[1], c[2]);
        }
    }
}
