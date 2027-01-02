// Thử m² ống gió và đổi khối ống gió ra món. Số mong đợi tính tay từ hình block mẫu, phép tính ghi cạnh từng ca (mm, chia 1e6 ra m²).
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.KhoiLuong;

namespace TKPCCC.TinhToan
{
    public static class Thu07_OngGio
    {
        static KhoiGio K(KieuGio kieu, int w1, int h1, int w2, int h2) { return new KhoiGio { Kieu = kieu, W1 = w1, H1 = h1, W2 = w2, H2 = h2, He = "hut", Handle = "1A" }; }

        public static void Chay(ThuKiem k)
        {
            k.So("chu vi 400x200 = 2 × 600", KlOngGio.ChuVi(400, 200), 1200, 1e-9);
            k.So("chu vi tròn D300 = 300π", KlOngGio.ChuVi(300, 0), 942.4778, 1e-6);

            KhoiGio o = K(KieuGio.Ong, 400, 200, 0, 0); o.Dai = 2.5;
            k.So("ống 400x200 dài 2,5 m: 1,2 × 2,5", KlOngGio.M2(o), 3.0, 1e-9);
            KhoiGio t = K(KieuGio.Ong, 300, 0, 0, 0); t.Dai = 2;
            k.So("ống tròn D300 dài 2 m: 0,3π × 2", KlOngGio.M2(t), 1.884956, 1e-6);

            // co 400x200, bán kính tim 400: cung 90° dài 400 × π/2 = 628,319; × 1200 = 753982
            KhoiGio c = K(KieuGio.Co, 400, 200, 0, 0); c.VaiTro = "HK_CO|Cong 90";
            k.So("co cong 90", KlOngGio.M2(c), 0.753982, 1e-6);
            c.BanKinh = 0.4; // tim 400 + 200 = 600: 600 × π/2 = 942,478; × 1200 = 1130973
            k.So("co cong 90 bán kính trong 0,4 m", KlOngGio.M2(c), 1.130973, 1e-6);
            c.BanKinh = 0; c.VaiTro = "HK_CO|Cong 45"; // nửa của co 90
            k.So("co cong 45", KlOngGio.M2(c), 0.376991, 1e-6);
            c.VaiTro = "HK_CO|Vat 90"; // mặt bằng vuông 400 × 400, vách 2 × 400: 2 × 160000 + 200 × 800 = 480000
            k.So("co vát 90", KlOngGio.M2(c), 0.48, 1e-9);
            c.VaiTro = "HK_CO|Vat 45"; // chân 400 × tan 22,5° = 165,685; mặt bằng 2 × 165,685 × 400 = 132548; vách 4 × 165,685 = 662,742: 265097 + 132548 = 397645
            k.So("co vát 45", KlOngGio.M2(c), 0.397645, 1e-6);

            // côn 400x300 ra 600x300 dài 300: (400 + 600) × 300 + (300 + 300) × √(300² + 100²) = 300000 + 600 × 316,228 = 489737
            KhoiGio n = K(KieuGio.Con, 400, 300, 600, 300); n.Dai = 0.3;
            k.So("côn 400x300 - 600x300", KlOngGio.M2(n), 0.489737, 1e-6);
            // tê vào 400, ra 600, nhánh 300, cao 300. Mặt bằng: nửa dưới 500 × (400 + 600) / 4 = 125000; nửa trên 100 × 200 + 300 × 450 + 100 × 300 + 5000 = 190000; hai mặt 630000.
            // Vách: √(500² + 100²) = 509,902; 100 + (450 - 200) + 50 + 141,421 = 541,421; cộng 1051,323 × 300 = 315397. Tổng 945397
            KhoiGio te = K(KieuGio.Te, 400, 300, 300, 300); te.W3 = 600; te.H3 = 300;
            k.So("tê 400 ra 600 nhánh 300", KlOngGio.M2(te), 0.945397, 1e-6);
            // thập thân 400, hai nhánh 300, cao 300. Mỗi nửa: 100 × 200 + 300 × 350 + 100 × 200 + 5000 = 150000; vách 100 + 150 + 50 + 141,421 = 441,421.
            // 2 × (2 × 150000 + 300 × 441,421) = 864853
            k.So("thập 400 nhánh 300", KlOngGio.M2(K(KieuGio.Thap, 400, 300, 300, 300)), 0.864853, 1e-6);
            // thân 400 ra 600: mỗi nửa mặt bằng 100 × 200 + 300 × (300 + 150) + 100 × 300 + 5000 = 190000; vách 100 + (100 + 150) + 50 + 141,421 = 541,421. 2 × (380000 + 300 × 541,421) = 1084853
            KhoiGio th = K(KieuGio.Thap, 400, 300, 300, 300); th.W4 = 600; th.H4 = 300;
            k.So("thập 400 ra 600 nhánh 300", KlOngGio.M2(th), 1.084853, 1e-6);
            // chạc chung 600, nhánh 400, cao 300. Mặt bằng 400 × 900 + 2 × (100 × 300 + 5000 + 50 × 300) = 460000; vách 900 + 2 × (50 + 141,421 + 50) = 1382,843: 920000 + 414853
            k.So("chạc 600 nhánh 400", KlOngGio.M2(K(KieuGio.Chac, 600, 300, 400, 300)), 1.334853, 1e-6);
            // khối dựng từ nét: 2 x mặt bằng + cao x vách. Chạc 600 nhánh 500 vát 125, cao 300: 2 x 595625 + 300 x 1503,553 = 1642316
            KhoiGio net = K(KieuGio.Chac, 600, 300, 500, 300); net.MatBang = 595625; net.Vach = 1503.553;
            k.So("chạc vát lớn theo mặt bằng, vách ghi sẵn", KlOngGio.M2(net), 1.642316, 1e-6);
            k.So("van không có m²", KlOngGio.M2(K(KieuGio.Van, 400, 200, 0, 0)), 0, 1e-9);

            BoDuLieu d = Thu07_DuLieu.Mau(""); List<string> cb = new List<string>();
            Func<KieuGio, string, string, string> ma = delegate(KieuGio kieu, string he, string vai)
            {
                KhoiGio x = K(kieu, 400, 200, 300, 200); x.Dai = 1; x.He = he; x.VaiTro = vai;
                List<Mon> r = KlOngGio.RaMon(new[] { x }, d, cb); return r.Count == 1 ? r[0].Ma : "";
            };
            string[] he3 = { "hut", "bu", "tang_ap" };
            k.Chu("mã ống, miệng, quạt theo hệ", string.Join(" ", new[] { KieuGio.Ong, KieuGio.Mieng, KieuGio.Quat }.SelectMany(g => he3.Select(h => ma(g, h, ""))).ToArray()),
                "ONG_GIO_HK ONG_GIO_BK ONG_GIO_TA MIENG_HUT MIENG_BU MIENG_CAP QUAT_HUT_KHOI QUAT_BU_KHI QUAT_TANG_AP");
            k.Chu("mã van theo vai trò", string.Join(" ", new[] { "HK_VAN|MFD", "HK_VAN|OBD", "HK_VAN|VCD", "FD", "1C", "VAN_XA_AP", "TIEU_AM" }.Select(v => ma(KieuGio.Van, "hut", v)).ToArray()),
                "VAN_MFD VAN_OBD VAN_VCD VAN_FD VAN_GIO_1C VAN_XA_AP TIEU_AM");
            k.Chu("mã phụ kiện", string.Join(" ", new[] { KieuGio.Co, KieuGio.Te, KieuGio.Thap, KieuGio.Chac, KieuGio.Con, KieuGio.NoiMem }.Select(g => ma(g, "hut", "")).ToArray()), "GIO_CO GIO_TE GIO_THAP GIO_CHAC GIO_CON NOI_MEM_GIO");
            k.Dung("mọi mã trả ra có trong danh mục", new[] { "NOI_MEM_GIO", "GIO_CHAC", "MIENG_BU", "QUAT_BU_KHI", "ONG_GIO_TA" }.All(x => d.Tim(x) != null));
            // miệng có chữ OBD: suy ra OBD; miệng khác thì không; bản vẽ đã có van OBD vẽ riêng thì theo số đếm
            KhoiGio mi = K(KieuGio.Mieng, 500, 300, 0, 0), lv = K(KieuGio.Mieng, 600, 300, 0, 0); mi.Kem = "OBD"; lv.VaiTro = "LOUVER";
            List<Mon> mk = KlOngGio.RaMon(new[] { mi, mi, K(KieuGio.Mieng, 400, 300, 0, 0), lv }, d, cb);
            k.Chu("miệng + OBD, louver: mã và quy cách", string.Join(" | ", mk.Select(x => x.Ma + " " + x.QuyCach).ToArray()), "MIENG_HUT 500x300 + OBD | MIENG_HUT 500x300 + OBD | MIENG_HUT 400x300 | LOUVER 600x300");
            Func<List<Mon>, double> obd = ds => KlTinh.Gop(ds, new List<ThemKl>(), new List<KhuKl>(), d, new TuyChonKl(), new List<string>()).Where(r => r.Ma == "VAN_OBD").Sum(r => r.Dung);
            k.So("hai miệng có chữ OBD ra hai OBD", obd(mk), 2, 0);
            k.So("đã vẽ riêng một OBD thì lấy số đếm", obd(mk.Concat(new[] { new Mon { Ma = "VAN_OBD", Sl = 1 } }).ToList()), 1, 0);
            k.Dung("đủ cỡ, đủ hệ: không cảnh báo", cb.Count == 0, string.Join(" / ", cb.ToArray()));

            o.Ei = "EI30"; o.X = 5; o.Khu = "Tầng 1"; Mon m = KlOngGio.RaMon(new[] { o }, d, cb)[0];
            k.Dung("ống ra mét, m², EI", m.QuyCach == "400x200 EI30" && m.Sl == 2.5 && Math.Abs(m.M2 - 3) < 1e-9 && m.Cach == CachKl.OngGio && m.X == 5 && m.Khu == "Tầng 1" && m.Handle == "1A" && !m.Ngo, m.QuyCach);
            KhoiGio nguoc = K(KieuGio.Con, 600, 300, 400, 300); nguoc.Dai = 0.3;
            k.Chu("quy cách phụ kiện", string.Join(" | ", KlOngGio.RaMon(new[] { t, n, nguoc, te, c, th }, d, cb).Select(x => x.QuyCach).ToArray()),
                "D300 | 600x300-400x300 | 600x300-400x300 | 400x300-300x300-600x300 | 400x200 góc 45° | 400x300-300x300 ra 600x300");
            k.Dung("vẫn không cảnh báo", cb.Count == 0);

            KhoiGio thieu = K(KieuGio.Ong, 400, 0, 0, 0); thieu.Dai = 3; thieu.ThieuCo = true;
            m = KlOngGio.RaMon(new[] { thieu }, d, cb)[0];
            k.Dung("thiếu cao: giữ mét, không bịa m², cờ ngờ, có câu báo", m.QuyCach == "400x?" && m.Sl == 3 && m.M2 == 0 && m.Ngo && cb.Count == 1 && cb[0].Contains("1A"), m.QuyCach + " " + m.M2);
            cb.Clear(); KhoiGio la = K(KieuGio.Van, 400, 200, 0, 0); la.VaiTro = "HK_VAN";
            k.Dung("van không rõ loại: không đếm nhưng có câu báo", KlOngGio.RaMon(new[] { la }, d, cb).Count == 0 && cb.Count == 1 && cb[0].Contains("HK_VAN"));
            cb.Clear(); m = KlOngGio.RaMon(new[] { new KhoiGioDo { Kieu = KieuGio.Ong, W1 = 600, H1 = 300, Dai = 2, He = "bu", Ngo = true, Nguon = "ống hai nét, layer DUCT" } }, d, cb)[0];
            k.Dung("ống hai nét: cờ ngờ, ghi nguồn, không cảnh báo", m.Ma == "ONG_GIO_BK" && m.QuyCach == "600x300" && m.Ngo && m.Nguon == "ống hai nét, layer DUCT" && cb.Count == 0, m.Nguon);
            o.He = "";
            k.Dung("không rõ hệ: tạm hút khói, cờ ngờ", KlOngGio.RaMon(new[] { o }, d, cb)[0].Ngo && cb.Count == 1);
        }
    }
}
