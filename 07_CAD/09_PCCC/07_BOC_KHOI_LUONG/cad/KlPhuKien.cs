// Phụ kiện ống nước (co, tê, côn, thập, nút bịt) đếm từ đồ thị ống của bộ quét thủy lực. File thuần .NET.
// Co đếm theo ĐƯỜNG ống giữa hai chỗ rẽ, không theo từng nút: góc bo tròn hay vát (nhiều đỉnh sát nhau, hoặc một cung) là một co.
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

namespace TKPCCC.KhoiLuong
{
    public static class KlPhuKien
    {
        const double THANG = 15, CO_45 = 60, LE_DUOI = 30, LE_TREN = 120; // độ: dưới THANG là thẳng, tới CO_45 là co 45, còn lại co 90; ngoài LE_* là góc lẻ, cần xem
        const double GAN = 0.3;  // m, quy ước: hai chỗ gãy cùng chiều cách nhau dưới mức này là một góc bo hoặc vát
        const string KHONG_DN = "chưa rõ DN";

        class Nhip { public double[] A, H; public double L, Goc; public bool Cong; public int Dn; public string Handle; }  // một cạnh thẳng (H: hướng) hoặc một cung quay Goc độ
        class Gay { public int Truoc, Sau; public double Goc; }                                                            // chỗ đổi hướng giữa nhịp Truoc và nhịp Sau

        /// Mỗi phụ kiện một món. X, Y: m, hệ chung của MangOng (KHÔNG phải WCS); Khu để trống: nơi gọi tra theo Handle.
        public static List<Mon> Dem(MangOng m, List<string> canhBao)
        {
            List<Mon> kq = new List<Mon>(); int le = 0, giao = 0, baPhia = 0;
            List<int>[] ke = new List<int>[m.Nut.Count]; bool[] ao = new bool[m.Nut.Count];
            for (int i = 0; i < ke.Length; i++) ke[i] = new List<int>();
            for (int e = 0; e < m.Doan.Count; e++)
            {
                DoanMang d = m.Doan[e];
                if (d.Khoa == MangOng.KHOA_NGUON_AO) { ao[d.Tu] = ao[d.Toi] = true; continue; }
                if (d.Tu != d.Toi) { ke[d.Tu].Add(e); ke[d.Toi].Add(e); }
            }

            for (int i = 0; i < ke.Length; i++)
            {
                NutMang n = m.Nut[i]; List<int> k = ke[i]; if (k.Count == 0) continue;
                List<int> dn = k.Select(e => m.Doan[e].Dn).ToList(); int lon = dn.Max(); bool thieu = dn.Min() <= 0;
                string hd = k.OrderByDescending(e => m.Doan[e].Dn).Select(e => Handle(m, m.Doan[e])).FirstOrDefault(h => h != "") ?? "";
                Action<string, string, string, bool> them = (ma, qc, nguon, ngo) => kq.Add(new Mon { Ma = ma, QuyCach = qc, Sl = 1, X = n.X, Y = n.Y, Handle = hd, Cach = CachKl.Dem, Nguon = nguon, Ngo = ngo || qc == KHONG_DN });
                List<double[]> h1 = k.Select(e => Huong(m, m.Doan[e], i)).ToList();
                bool thang = false;
                if (k.Count == 1)
                {
                    if (n.Loai == LoaiNut.Thuong && !ao[i] && i != m.NutNguon && !m.NutNguonHong.Contains(i) && !m.TiepNuoc.Contains(i)) them("PK_BIT", Dn(lon, 0), "đầu ống cụt", false);
                }
                else if (k.Count == 2)
                {
                    thang = k.Any(e => LaCong(m, m.Doan[e])) || 180 - Goc(h1[0], h1[1]) < THANG;
                    if (dn[0] != dn[1] && !thieu) them("PK_CON_THU", Dn(lon, dn.Min()), "chỗ đổi cỡ ống", false);
                }
                else if (k.Count == 3)
                {
                    int nhanh = 0; double tot = -1; // nhánh = ống còn lại sau khi lấy cặp thẳng hàng nhất làm thân
                    for (int j = 0; j < 3; j++) { double g = Goc(h1[(j + 1) % 3], h1[(j + 2) % 3]); if (g > tot + 1e-6) { tot = g; nhanh = j; } }
                    int a = dn[(nhanh + 1) % 3], b = dn[(nhanh + 2) % 3], than = Math.Max(a, b); bool vuong = tot < 180 - 45 - 1;
                    if (vuong) baPhia++;
                    if (thieu) them("PK_TE", KHONG_DN, "chỗ ba ống gặp nhau", true);
                    else if (dn[nhanh] == than) them("PK_TE", Dn(than, 0), "chỗ ba ống gặp nhau", vuong);
                    else them("PK_TE_THU", Dn(Math.Max(than, dn[nhanh]), Math.Min(than, dn[nhanh])), "chỗ ba ống gặp nhau", vuong);
                    if (a != b && !thieu) them("PK_CON_THU", Dn(than, Math.Min(a, b)), "thân tê đổi cỡ", false);
                }
                else { giao++; them("PK_THAP", thieu ? KHONG_DN : Dn(lon, dn.Min()), "chỗ " + k.Count + " ống gặp nhau", true); }
                // cỡ lỗ ra đầu phun không có trong mạng nên chỉ ghi cỡ ống
                if (n.Loai == LoaiNut.DauPhun && (thang || k.Count > 2)) them("PK_TE_THU", Dn(lon, 0), "tê ra đầu phun", false);
            }

            bool[] qua = new bool[m.Doan.Count];
            for (int i = 0; i < ke.Length; i++) if (ke[i].Count != 2) foreach (int e in ke[i]) if (!qua[e]) DemCo(m, Duong(m, ke, qua, i, e), kq, ref le);
            foreach (int e in Enumerable.Range(0, qua.Length).Where(x => m.Doan[x].Tu != m.Doan[x].Toi && m.Doan[x].Khoa != MangOng.KHOA_NGUON_AO).OrderBy(x => LaCong(m, m.Doan[x]))) // còn lại: vòng kín không chỗ rẽ
                if (!qua[e]) { List<Nhip> v = Duong(m, ke, qua, m.Doan[e].Tu, e); if (v.Count > 0) v.Add(v[0]); DemCo(m, v, kq, ref le); }

            int bit = kq.Count(x => x.Ma == "PK_BIT"), khongDn = kq.Count(x => x.QuyCach == KHONG_DN);
            if (bit > 0) canhBao.Add(bit + " đầu ống cụt tính là nút bịt: đầu nào do vẽ hở thì nối ống lại rồi bóc lại.");
            if (giao > 0) canhBao.Add(giao + " chỗ từ bốn ống gặp nhau tính là thập: hai ống chỉ vẽ cắt nhau (khác cao độ) thì không có thập, cần xem lại.");
            if (baPhia > 0) canhBao.Add(baPhia + " chỗ ba ống gặp nhau mà không có hai ống thẳng hàng: đang tính một tê, thực tế có thể thêm co.");
            if (le > 0) canhBao.Add(le + " co có góc lẻ (dưới " + LE_DUOI + "° hoặc trên " + LE_TREN + "°): cần xem lại.");
            if (khongDn > 0) canhBao.Add(khongDn + " phụ kiện nằm trên ống chưa rõ DN: để riêng, không cộng vào cỡ nào.");
            return kq;
        }

        static string Dn(int lon, int nho) { return lon <= 0 ? KHONG_DN : nho > 0 && nho != lon ? "DN" + lon + "x" + nho : "DN" + lon; }

        // "2A3#1" ⇒ 2A3; "hong:<handle tủ>" ⇒ handle tủ; "dung:<trục>#0" ⇒ ký hiệu đầu của trục; trục máy tự nối không có handle ⇒ ""
        static string Handle(MangOng m, DoanMang d)
        {
            string h = d.Khoa; List<string> kh; int t = h.LastIndexOf('#');
            if (h.StartsWith("hong:", StringComparison.Ordinal)) h = h.Substring(5);
            else if (t >= 0) h = h.StartsWith("dung:", StringComparison.Ordinal) ? h.Substring(0, t) : h.Substring(0, h.IndexOf('#'));
            if (h.StartsWith("dung:", StringComparison.Ordinal)) h = m.KyHieuDung.TryGetValue(h, out kh) && kh.Count > 0 ? kh[0] : "";
            return h.All(Uri.IsHexDigit) ? h : "";
        }

        // ---------- hình học ----------
        static double[] Diem(NutMang n) { return new[] { n.X, n.Y, n.Z }; }
        static double Kc(double[] a, double[] b) { return Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1]) + (a[2] - b[2]) * (a[2] - b[2])); }
        static double Goc(double[] a, double[] b) { return Math.Acos(Math.Max(-1, Math.Min(1, a[0] * b[0] + a[1] * b[1] + a[2] * b[2]))) * 180 / Math.PI; }

        // các đỉnh của đoạn, đi từ nút tu. Ống đứng coi là thẳng đứng (hai ký hiệu trục ở hai tầng vẽ lệch nhau không phải là co), nhánh tủ coi là đi ngang.
        static List<double[]> Dinh(MangOng m, DoanMang d, int tu)
        {
            double[] a = Diem(m.Nut[tu]), b = Diem(m.Nut[d.Khac(tu)]);
            if (d.OngDung && Math.Abs(a[2] - b[2]) > 1e-6) return new List<double[]> { a, new[] { a[0], a[1], b[2] } };
            if (d.NhanhHong) return new List<double[]> { a, Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1])) > 0.05 ? new[] { b[0], b[1], a[2] } : new[] { a[0], a[1], b[2] } };
            if (d.Duong == null || d.Duong.Count < 2) return new List<double[]> { a, b };
            List<double[]> p = new List<double[]>(d.Duong); if (tu != d.Tu) p.Reverse();
            return p;
        }

        // phần dài hơn đường gấp khúc: MangOng không ghi cạnh cong, chỉ có L là độ dài cung
        static double Du(MangOng m, DoanMang d)
        {
            if (d.OngDung || d.NhanhHong) return 0;
            List<double[]> p = Dinh(m, d, d.Tu); double l = 0; for (int i = 1; i < p.Count; i++) l += Kc(p[i - 1], p[i]);
            return d.L - l;
        }
        static bool LaCong(MangOng m, DoanMang d) { return Du(m, d) > 0.001; }

        static List<Nhip> CacNhip(MangOng m, DoanMang d, int tu)
        {
            List<Nhip> ds = new List<Nhip>(); List<double[]> p = Dinh(m, d, tu); string h = Handle(m, d);
            for (int i = 1; i < p.Count; i++)
            {
                double l = Kc(p[i - 1], p[i]); if (l < 1e-6) continue;
                ds.Add(new Nhip { A = p[i - 1], H = new[] { (p[i][0] - p[i - 1][0]) / l, (p[i][1] - p[i - 1][1]) / l, (p[i][2] - p[i - 1][2]) / l }, L = l, Dn = d.Dn, Handle = h });
            }
            if (ds.Count > 0 && LaCong(m, d)) { Nhip c = ds.OrderByDescending(x => x.L).First(); c.Cong = true; c.Goc = GocCung((c.L + Du(m, d)) / c.L); }
            return ds;
        }

        // góc quay (độ) của cung có độ dài / dây cung = tl: (g/2) / sin(g/2) = tl, tăng theo g nên chia đôi khoảng
        static double GocCung(double tl)
        {
            double a = 0, b = Math.PI; // nửa góc
            for (int i = 0; i < 60; i++) { double g = (a + b) / 2; if (g / Math.Sin(g) < tl) a = g; else b = g; }
            return (a + b) * 180 / Math.PI;
        }

        // hướng ống rời nút
        static double[] Huong(MangOng m, DoanMang d, int nut) { List<Nhip> t = CacNhip(m, d, nut); return t.Count > 0 ? t[0].H : new double[] { 0, 0, 0 }; }

        // đi từ nút qua các nút hai ống cho tới chỗ rẽ hoặc đầu cụt
        static List<Nhip> Duong(MangOng m, List<int>[] ke, bool[] qua, int nut, int e)
        {
            List<Nhip> ds = new List<Nhip>();
            while (e >= 0 && !qua[e])
            {
                qua[e] = true; ds.AddRange(CacNhip(m, m.Doan[e], nut));
                nut = m.Doan[e].Khac(nut); e = ke[nut].Count == 2 ? (ke[nut][0] == e ? ke[nut][1] : ke[nut][0]) : -1;
            }
            return ds;
        }

        static void DemCo(MangOng m, List<Nhip> t, List<Mon> kq, ref int le)
        {
            List<Gay> g = new List<Gay>();
            for (int i = 0; i < t.Count; i++)
            {
                // cung nửa vòng nhỏ là ký hiệu ống vượt nhau, không phải co
                if (t[i].Cong) { if (t[i].Goc < 150 || t[i].L > 0.5) g.Add(new Gay { Truoc = i - 1, Sau = i + 1, Goc = t[i].Goc }); }
                else if (i + 1 < t.Count && !t[i + 1].Cong) { double x = Goc(t[i].H, t[i + 1].H); if (x > 0.5) g.Add(new Gay { Truoc = i, Sau = i + 1, Goc = x }); } // sát cung: ống tiếp tuyến
            }
            for (int i = 0; i < g.Count; i++)
            {
                int dau = i; double tong = g[i].Goc;
                while (i + 1 < g.Count && MotGoc(t, g[dau], g[i], g[i + 1], tong + g[i + 1].Goc)) tong += g[++i].Goc;
                if (tong < THANG) continue;
                bool ngo = tong < LE_DUOI || tong > LE_TREN; if (ngo) le++;
                int a = Math.Max(g[dau].Truoc, 0), b = Math.Min(g[i].Sau, t.Count - 1), dn = 0; for (int s = a; s <= b; s++) dn = Math.Max(dn, t[s].Dn);
                Nhip cho = t[Math.Min(g[dau].Truoc + 1, t.Count - 1)];
                kq.Add(new Mon { Ma = tong < CO_45 ? "PK_CO45" : "PK_CO90", QuyCach = Dn(dn, 0), Sl = 1, X = cho.A[0], Y = cho.A[1], Handle = cho.Handle, Cach = CachKl.Dem, Nguon = "chỗ ống đổi hướng " + Math.Round(tong) + "°", Ngo = ngo || dn <= 0 });
            }
        }

        // gộp thêm chỗ gãy moi: sát nhau, và ống trước, ống sau lệch đúng tổng các góc (cùng chiều quay, không phải hai co ngược chiều)
        static bool MotGoc(List<Nhip> t, Gay dau, Gay cuoi, Gay moi, double tong)
        {
            double cach = 0; for (int s = cuoi.Sau; s <= moi.Truoc; s++) cach += t[s].L;
            return cach <= GAN && tong <= 100 && dau.Truoc >= 0 && moi.Sau < t.Count && !t[dau.Truoc].Cong && !t[moi.Sau].Cong && Math.Abs(Goc(t[dau.Truoc].H, t[moi.Sau].H) - tong) <= 10;
        }
    }
}
