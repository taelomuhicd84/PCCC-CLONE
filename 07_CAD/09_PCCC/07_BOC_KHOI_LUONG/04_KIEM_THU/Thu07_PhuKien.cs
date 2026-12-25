// Thử đếm phụ kiện ống nước trên mạng dựng tay; số mong đợi đếm trên hình ghi cạnh từng ca.
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.KhoiLuong;
using TKPCCC.TinhToan.ThuyLuc;

namespace TKPCCC.TinhToan
{
    public static class Thu07_PhuKien
    {
        class B
        {
            public MangOng M = new MangOng();
            public int N(double x, double y, double z, LoaiNut loai) { M.Nut.Add(new NutMang { Id = M.Nut.Count, X = x, Y = y, Z = z, Loai = loai }); return M.Nut.Count - 1; }
            public int N(double x, double y) { return N(x, y, 3, LoaiNut.Thuong); }
            public DoanMang D(int a, int b, int dn)
            {
                NutMang p = M.Nut[a], q = M.Nut[b];
                DoanMang d = new DoanMang { Id = M.Doan.Count, Tu = a, Toi = b, Dn = dn, Khoa = "A" + M.Doan.Count + "#0", L = Math.Sqrt((p.X - q.X) * (p.X - q.X) + (p.Y - q.Y) * (p.Y - q.Y) + (p.Z - q.Z) * (p.Z - q.Z)) };
                M.Doan.Add(d); p.Ke.Add(d.Id); q.Ke.Add(d.Id); return d;
            }
        }

        static string Gom(List<Mon> ds) { return string.Join(", ", ds.GroupBy(m => m.Ma + " " + m.QuyCach + (m.Ngo ? " ?" : "")).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => g.Key + "=" + g.Sum(m => m.Sl)).ToArray()); }

        /// Một ống DN50 từ nguồn tới tủ đi qua các điểm {x, y, z}; chỉ đếm co.
        static string Ong(params double[][] p)
        {
            B b = new B(); int a = b.N(p[0][0], p[0][1], p[0][2], LoaiNut.Nguon), c = b.N(p[p.Length - 1][0], p[p.Length - 1][1], p[p.Length - 1][2], LoaiNut.Hong);
            DoanMang d = b.D(a, c, 50); d.L = 0; for (int i = 1; i < p.Length; i++) d.L += Math.Sqrt(Enumerable.Range(0, 3).Sum(j => (p[i][j] - p[i - 1][j]) * (p[i][j] - p[i - 1][j])));
            d.Duong = p.ToList(); return Gom(KlPhuKien.Dem(b.M, new List<string>()));
        }
        static double[] P(double x, double y) { return new[] { x, y, 3 }; }

        public static void Chay(ThuKiem k)
        {
            // Trục chính theo x: nguồn 0 - tê thu 10 - thập 20 - côn 30 - tê đều 40 - đầu phun 50 - gãy 45° ở 55 - họng tiếp nước.
            B b = new B(); List<string> cb = new List<string>();
            int n0 = b.N(0, 0, 3, LoaiNut.Nguon), n1 = b.N(10, 0), n2 = b.N(10, 5), n3 = b.N(15, 5), n4 = b.N(20, 0), n5 = b.N(20, 5, 3, LoaiNut.Hong), n6 = b.N(20, -5, 3, LoaiNut.DauPhun);
            int n7 = b.N(30, 0), n8 = b.N(40, 0), n9 = b.N(50, 0, 3, LoaiNut.DauPhun), n10 = b.N(55, 0), n11 = b.N(58, 3), n12 = b.N(40, 5), n13 = b.N(40.3, 5, 7, LoaiNut.OngDung);
            int n14 = b.N(0, 20), n15 = b.N(5, 20);
            b.D(n0, n1, 100); b.D(n1, n4, 100); b.D(n1, n2, 50); b.D(n2, n3, 50);
            b.D(n4, n5, 100); b.D(n4, n6, 100); b.D(n4, n7, 100); b.D(n7, n8, 80);
            b.D(n8, n9, 80); b.D(n9, n10, 80); b.D(n10, n11, 80); b.D(n8, n12, 80);
            DoanMang dung = b.D(n12, n13, 80); dung.OngDung = true; dung.Khoa = "dung:T1#0"; dung.L = 4.3; b.M.KyHieuDung["dung:T1"] = new List<string> { "C9" }; // ký hiệu trục hai tầng vẽ lệch 0,3 m
            b.D(n0, n14, 100).Khoa = MangOng.KHOA_NGUON_AO; b.D(n14, n15, 25);
            b.M.NutNguon = n0; b.M.TiepNuoc.Add(n11);
            List<Mon> kq = KlPhuKien.Dem(b.M, cb);
            // co 90: (10,5) DN50 và chân ống đứng DN80; bịt: (15,5) DN50, (5,20) DN25; nguồn, nguồn phụ, tủ, đầu phun cuối, họng tiếp nước, đỉnh ống đứng không bịt
            k.Chu("mạng đủ loại phụ kiện", Gom(kq), "PK_BIT DN25=1, PK_BIT DN50=1, PK_CO45 DN80=1, PK_CO90 DN50=1, PK_CO90 DN80=1, PK_CON_THU DN100x80=1, PK_TE DN80=1, PK_TE_THU DN100x50=1, PK_TE_THU DN80=1, PK_THAP DN100 ?=1");
            Mon co = kq.First(m => m.Ma == "PK_CO90" && m.QuyCach == "DN50"), te = kq.First(m => m.QuyCach == "DN100x50");
            k.Dung("chỗ và handle", Math.Abs(co.X - 10) < 1e-9 && Math.Abs(co.Y - 5) < 1e-9 && (co.Handle == "A2" || co.Handle == "A3") && (te.Handle == "A0" || te.Handle == "A1"), co.X + ";" + co.Y + " " + co.Handle + " " + te.Handle);
            k.Dung("câu báo thập và nút bịt", cb.Count == 2 && cb.Any(c => c.StartsWith("2 đầu ống cụt")) && cb.Any(c => c.StartsWith("1 chỗ từ bốn ống")), string.Join(" / ", cb.ToArray()));

            // góc bo: một cung bán kính 1 m giữa hai ống (dài π/2, dây √2); rồi cung đó chẻ đôi
            b = new B(); n0 = b.N(0, 0, 3, LoaiNut.Nguon); n1 = b.N(9, 0); n2 = b.N(10, 1); n3 = b.N(10, 9, 3, LoaiNut.Hong);
            b.D(n0, n1, 50); b.D(n1, n2, 50).L = Math.PI / 2; b.D(n2, n3, 50);
            k.Chu("co bo tròn bằng một cung", Gom(KlPhuKien.Dem(b.M, cb)), "PK_CO90 DN50=1");
            b = new B(); n0 = b.N(0, 0, 3, LoaiNut.Nguon); n1 = b.N(9, 0); n4 = b.N(9 + Math.Sqrt(0.5), 1 - Math.Sqrt(0.5)); n2 = b.N(10, 1); n3 = b.N(10, 9, 3, LoaiNut.Hong);
            b.D(n0, n1, 50); b.D(n1, n4, 50).L = Math.PI / 4; b.D(n4, n2, 50).L = Math.PI / 4; b.D(n2, n3, 50);
            k.Chu("co bo tròn bằng hai cung 45", Gom(KlPhuKien.Dem(b.M, cb)), "PK_CO90 DN50=1");
            b = new B(); n0 = b.N(0, 0, 3, LoaiNut.Nguon); n1 = b.N(5, 0); n2 = b.N(5.2, 0); n3 = b.N(9, 0, 3, LoaiNut.Hong);
            b.D(n0, n1, 50); b.D(n1, n2, 50).L = 0.1 * Math.PI; b.D(n2, n3, 50);
            k.Chu("nửa vòng vượt ống không phải co", Gom(KlPhuKien.Dem(b.M, cb)), "");

            List<double[]> bo = new List<double[]> { P(0, 0) }; // bo bán kính 0,5 m bằng 8 cạnh thẳng, mỗi đỉnh gãy khoảng 11°
            for (int i = 0; i <= 8; i++) bo.Add(P(9.5 + 0.5 * Math.Sin(i * Math.PI / 16), 0.5 - 0.5 * Math.Cos(i * Math.PI / 16)));
            bo.Add(P(10, 9));
            k.Chu("co bo tròn bằng nhiều cạnh", Ong(bo.ToArray()), "PK_CO90 DN50=1");
            k.Chu("góc vát 0,2 × 0,2 là một co 90", Ong(P(0, 0), P(9.8, 0), P(10, 0.2), P(10, 9)), "PK_CO90 DN50=1");
            k.Chu("hai chỗ gãy 45 cách 1,41 m là hai co 45", Ong(P(0, 0), P(9, 0), P(10, 1), P(10, 9)), "PK_CO45 DN50=2");
            k.Chu("lệch ống bằng hai co 45 ngược chiều", Ong(P(0, 0), P(5, 0), P(5.2, 0.2), P(9, 0.2)), "PK_CO45 DN50=2");
            k.Chu("quay đầu bằng hai co 90 sát nhau", Ong(P(0, 0), P(5, 0), P(5, 0.2), P(0, 0.2)), "PK_CO90 DN50=2");
            k.Chu("ống giật cấp: hai co đứng", Ong(new double[] { 0, 0, 3 }, new double[] { 5, 0, 3 }, new double[] { 5, 0, 4 }, new double[] { 10, 0, 4 }), "PK_CO90 DN50=2");
            k.Chu("gãy 5,7° coi là thẳng", Ong(P(0, 0), P(5, 0), P(10, 0.5)), "");

            b = new B(); n0 = b.N(0, 0); n1 = b.N(5, 0); n2 = b.N(5, 5); n3 = b.N(0, 5); b.D(n0, n1, 65); b.D(n1, n2, 65); b.D(n2, n3, 65); b.D(n3, n0, 65);
            k.Chu("vòng kín không chỗ rẽ: bốn góc", Gom(KlPhuKien.Dem(b.M, cb)), "PK_CO90 DN65=4");
            cb.Clear(); b = new B(); n0 = b.N(0, 0, 3, LoaiNut.Nguon); n1 = b.N(5, 0); n2 = b.N(5, 5, 3, LoaiNut.Hong); n3 = b.N(5, 0, 6, LoaiNut.OngDung); b.D(n0, n1, 100); b.D(n1, n2, 100); b.D(n1, n3, 100);
            k.Chu("ba ống vuông góc từng đôi: tê cần xem", Gom(KlPhuKien.Dem(b.M, cb)), "PK_TE DN100 ?=1");
            b = new B(); n0 = b.N(0, 0, 3, LoaiNut.Nguon); n1 = b.N(5, 0); n2 = b.N(5, 5); b.D(n0, n1, 0); b.D(n1, n2, 0); cb.Clear();
            k.Chu("ống chưa rõ DN để riêng", Gom(KlPhuKien.Dem(b.M, cb)), "PK_BIT chưa rõ DN ?=1, PK_CO90 chưa rõ DN ?=1");
            k.Dung("mạng rỗng không lỗi", KlPhuKien.Dem(new MangOng(), cb).Count == 0);
        }
    }
}
