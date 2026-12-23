    // Phần thêm vào cuối lớp Thu10_MangOng (bd.ps1 ghép) để quét mạng ngẫu nhiên; không thuộc bộ thử thường.
    static B MangNhieuTu(int hat, int them)
    {
        B b = MangNgau(hat); if (b.dq.Dau.Count == 0) return null;
        if (them > 0 && b.dq.Hong.Count > 0)
        {
            Random r = new Random(hat + 77777); int k0 = b.dq.Doan.Count;
            for (int t = 0; t < them; t++)
            {
                DoanTho d = b.dq.Doan[r.Next(k0)]; double x1 = d.X1, y1 = d.Y1, x2 = d.X2, y2 = d.Y2, f = 0.15 + 0.7 * r.NextDouble(), l = Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
                TuRv(b, x1 + f * (x2 - x1) - 0.35 * (y2 - y1) / l, y1 + f * (y2 - y1) + 0.35 * (x2 - x1) / l);
            }
        }
        for (int t = 0; t < b.dq.Hong.Count; t++) b.dq.Hong[t].Handle = "TU" + t;
        return b;
    }
    static List<int> CacTu(MangOng m) { List<int> ds = new List<int>(); foreach (NutMang v in m.Nut) if (v.Loai == LoaiNut.Hong) ds.Add(v.Id); return ds; }
    static void ChiTu(MangOng m, List<int> tu, int c) { foreach (int v in tu) m.Nut[v].Loai = v == c ? LoaiNut.Hong : LoaiNut.Thuong; }

    // 1) bất biến + nhiều tủ = max từng tủ; K14 đối chiếu cách tính khác (bỏ từng ống: ống mang nước nếu còn đầu bị cắt khỏi nguồn hoặc nằm trên chu trình có đường tới đầu)
    public static void Quet1(int tu, int den, int them)
    {
        int n = 0, sai = 0, bb = 0, k14s = 0, k14n = 0, nb = 0, nhieu = 0; double xau = 0;
        for (int hat = tu; hat < den; hat++)
            foreach (double pLang in new double[] { 0.6, 0.05 })
                foreach (bool luon in new bool[] { false, true })
                {
                    B b = MangNhieuTu(hat, them); if (b == null) continue;
                    MangOng m; DauVaoMang dv = DvRv(HongRv(pLang), luon); KetQuaMang kq = Tinh(b, dv, out m);
                    string vt = "hat " + hat + " pl " + pLang + " luon " + luon + " ";
                    if (kq.Loi.Count > 0) { if (Loi(kq).Contains("nội bộ")) { nb++; Console.WriteLine("NOI BO " + vt + Loi(kq)); } continue; }
                    n++; string s = SoatTu(kq, m, dv); if (s != "") { bb++; if (bb < 6) Console.WriteLine("BAT BIEN " + vt + s); }
                    List<int> tuM = CacTu(m);
                    // K14 độc lập: nút v "ướt" nếu có đầu phun nào mà mọi / một đường đơn đầu → nguồn đi qua v. Tính bằng luồng 2 đường rời nút? Dùng tiêu chuẩn: thêm cạnh ảo đầu–nguồn, v ướt ⇔ v cùng khối song liên với cạnh ảo nào đó
                    foreach (int[] t in kq.DnTu)
                    {
                        k14n++; int dn = DnDocLap(m, t[0]); if (dn != t[1]) { k14s++; if (k14s < 6) Console.WriteLine("K14 " + vt + m.Nut[t[0]].Handle + " " + t[1] + " / " + dn); }
                    }
                    if (tuM.Count < 2) continue;
                    double mx = 0, qx = 0; foreach (int c in tuM) { ChiTu(m, tuM, c); KetQuaMang k1 = GiaiMang.Giai(m, dv); if (k1.Loi.Count > 0 || k1.TuHong < 0) continue; mx = Math.Max(mx, k1.PB); qx = Math.Max(qx, k1.Qbom); }
                    foreach (int v in tuM) m.Nut[v].Loai = LoaiNut.Hong;
                    if (mx == 0) continue; nhieu++;
                    double e = Math.Max(Math.Abs(kq.PB / mx - 1), Math.Abs(kq.Qbom / qx - 1)); xau = Math.Max(xau, e); if (e > 1e-9) { sai++; if (sai < 6) Console.WriteLine("SAI " + vt + kq.PB + "/" + mx + " " + kq.Qbom + "/" + qx); }
                }
        Console.WriteLine("Quet1 " + tu + "-" + den + " them " + them + ": " + n + " luot; noi bo " + nb + "; bat bien sai " + bb + "; nhieu tu " + nhieu + " sai " + sai + " (lech max " + xau.ToString("E1") + "); K14 " + k14n + " tu, sai " + k14s);
    }

    // DN ống sprinkler tủ c rẽ vào — tính cách khác: nút v ướt ⇔ có 2 đường rời nút v → nguồn và v → một đầu (Menger, luồng cực đại 2 trên đồ thị tách nút); đi BFS từ c tới nút ướt đầu tiên (bỏ c nếu c khô),
    // rồi lấy ống kế trên đường ngắn nhất (theo mét) về nguồn
    static int DnDocLap(MangOng m, int c)
    {
        int src = m.NutNguon; double[] dist = new double[m.Nut.Count]; int[] cha = new int[m.Nut.Count]; for (int i = 0; i < dist.Length; i++) { dist[i] = double.PositiveInfinity; cha[i] = -1; }
        dist[src] = 0; bool[] xong = new bool[dist.Length];
        while (true) { int u = -1; for (int i = 0; i < dist.Length; i++) if (!xong[i] && !double.IsInfinity(dist[i]) && (u < 0 || dist[i] < dist[u])) u = i; if (u < 0) break; xong[u] = true; foreach (int s in m.Nut[u].Ke) { int v = m.Doan[s].Khac(u); double d = dist[u] + m.Doan[s].L; if (d < dist[v] - 1e-12) { dist[v] = d; cha[v] = s; } } }
        for (int v = c; v != src; v = m.Doan[cha[v]].Khac(v)) if (Uot(m, v)) { int nho = int.MaxValue; foreach (DoanMang d in m.Doan) { int u = d.Tu == v ? d.Toi : d.Toi == v ? d.Tu : -1; if (u >= 0 && Math.Abs(dist[u] + d.L - dist[v]) < 1e-9) nho = Math.Min(nho, d.Dn); } return nho; }
        return -1;
    }
    static bool Uot(MangOng m, int v)
    {
        if (m.Nut[v].Loai == LoaiNut.DauPhun) return true;
        int N = m.Nut.Count, S = 2 * N, T = 2 * N + 1; List<int[]> e = new List<int[]>(); List<int>[] ke = new List<int>[2 * N + 2]; for (int i = 0; i < ke.Length; i++) ke[i] = new List<int>();
        Action<int, int, int> them = delegate(int a, int b2, int cap) { ke[a].Add(e.Count); e.Add(new int[] { b2, cap }); ke[b2].Add(e.Count); e.Add(new int[] { a, 0 }); };
        for (int i = 0; i < N; i++) them(2 * i, 2 * i + 1, i == v ? 2 : 1);
        foreach (DoanMang d in m.Doan) { them(2 * d.Tu + 1, 2 * d.Toi, 1); them(2 * d.Toi + 1, 2 * d.Tu, 1); }
        them(2 * m.NutNguon + 1, T, 1); int D = -1; ke = Rong(ke); D = ke.Length - 1;   // D: gom các đầu
        foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun) them(2 * n.Id + 1, D, 1);
        them(D, T, 1);
        int f = 0; while (f < 2) { int[] tr = new int[ke.Length]; for (int i = 0; i < tr.Length; i++) tr[i] = -1; Queue<int> q = new Queue<int>(); q.Enqueue(2 * v); tr[2 * v] = -2; while (q.Count > 0 && tr[T] == -1) { int u = q.Dequeue(); foreach (int id in ke[u]) if (e[id][1] > 0 && tr[e[id][0]] == -1) { tr[e[id][0]] = id; q.Enqueue(e[id][0]); } } if (tr[T] == -1) break; for (int u = T; u != 2 * v; u = e[tr[u] ^ 1][0]) { e[tr[u]][1]--; e[tr[u] ^ 1][1]++; } f++; }
        return f == 2;
    }
    static List<int>[] Rong(List<int>[] k) { List<int>[] r = new List<int>[k.Length + 1]; Array.Copy(k, r, k.Length); r[k.Length] = new List<int>(); return r; }

    // 3) b212 so với giải mạng (số cho mục 8); A-2: Qbom so với riêng phương án chọn
    public static void Quet3(int tu, int den)
    {
        string[] ten = { "khong hong", "hong trong vung", "hong tren truc" }; int[] n = new int[3], th = new int[3], th1 = new int[3]; double[] xau = new double[3]; int qn = 0, ql = 0, ql1 = 0; double qx = 0;
        for (int hat = tu; hat < den; hat++)
            foreach (double pLang in new double[] { double.NaN, 0.6, 0.05 })
            {
                B b = MangNgau(hat); if (b.dq.Dau.Count == 0) continue;
                MangOng m; DauVaoMang dv = DvRv(double.IsNaN(pLang) ? null : HongRv(pLang), false); KetQuaMang kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0 || kq.CachGiai != "b212") continue;
                DauVaoMang d2 = DvRv(double.IsNaN(pLang) ? null : HongRv(pLang), true); MangOng m2; KetQuaMang kg = Tinh(MangNgau(hat), d2, out m2); if (kg.Loi.Count > 0) continue;
                int i = double.IsNaN(pLang) ? 0 : !double.IsNaN(kq.DoiAp) ? 1 : 2; double e = kq.PB / kg.PB - 1; n[i]++; if (e < -1e-9) th[i]++; if (e < -0.01) th1[i]++; xau[i] = Math.Min(xau[i], e);
                qn++; double eq = kq.Qbom / Math.Max(kq.Qct + kq.QVT, kq.Qyc) - 1; if (eq > 1e-9) ql++; if (eq > 0.01) ql1++; qx = Math.Max(qx, eq);
            }
        for (int i = 0; i < 3; i++) Console.WriteLine("Quet3 " + ten[i] + ": " + n[i] + " mang, thap hon giai mang " + (100.0 * th[i] / n[i]).ToString("0.00") + " %, qua 1 % " + (100.0 * th1[i] / n[i]).ToString("0.00") + " %, nang nhat " + (100 * xau[i]).ToString("0.0") + " %");
        Console.WriteLine("Quet3 Qbom > cua rieng phuong an chon: " + ql + "/" + qn + " mang, qua 1 % " + ql1 + ", lon nhat " + (100 * qx).ToString("0.0") + " %");
    }

    static void Xao<T>(List<T> a, Random r) { for (int i = a.Count - 1; i > 0; i--) { int j = r.Next(i + 1); T x = a[i]; a[i] = a[j]; a[j] = x; } }
    // 9) lưới nx × ny (nhịp dx, dy) đủ cạnh, đầu treo ở tập nút con, nguồn qua ống 4 m ở một nút: lật gương 4 kiểu × xuôi / ngược; dn < 0: ống ngang DN80, ống dọc DN50
    static B LuoiVuong(int nx, int ny, int tap, int ng, double sx, double sy, int dn, double dx, double dy)
    {
        B b = new B(); for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++) { if (i + 1 < nx) b.Ong(0, sx * dx * i, sy * dy * j, sx * dx * (i + 1), sy * dy * j, dn > 0 ? dn : 80); if (j + 1 < ny) b.Ong(0, sx * dx * i, sy * dy * j, sx * dx * i, sy * dy * (j + 1), dn > 0 ? dn : 50); }
        for (int v = 0; v < nx * ny; v++) if ((tap >> v & 1) == 1) { double x = sx * dx * (v / ny), y = sy * dy * (v % ny); b.Ong(0, x, y, x + sx * 0.9, y + sy * 1.2, 25); b.Dau(0, x + sx * 0.9, y + sy * 1.2); }
        double x0 = sx * dx * (ng / ny), y0 = sy * dy * (ng % ny); b.Ong(0, x0, y0, x0 - sx * 2.4, y0 - sy * 3.2, 100); b.Nguon(x0 - sx * 2.4, y0 - sy * 3.2, 0); return b;
    }
    public static void Quet9(int nx, int ny, int phan, int dn, double dx, double dy)
    {
        int n = 0, thuTu = 0, d1 = 0, d5 = 0; List<double> lech = new List<double>(); int inRa = 0;
        for (int tap = 1; tap < 1 << (nx * ny); tap++)
            if (phan < 0 || tap % 4 == phan)
            for (int ng = 0; ng < nx * ny; ng++)
            {
                double lo = double.PositiveInfinity, hi = 0, lechTT = 0; bool loi = false; string ct = "";
                foreach (double sx in new double[] { 1, -1 }) foreach (double sy in new double[] { 1, -1 })
                {
                    double p0 = 0;
                    for (int l = 0; l < 2; l++) { B b = LuoiVuong(nx, ny, tap, ng, sx, sy, dn, dx, dy); if (l == 1) VeNguoc(b); MangOng m; KetQuaMang k = Tinh(b, DvRv(null, false), out m); if (k.Loi.Count > 0) { loi = true; continue; } lo = Math.Min(lo, k.PB); hi = Math.Max(hi, k.PB); if (l == 0) { p0 = k.PB; ct += " " + k.PB.ToString("0.0000") + "/" + (k.NutKhoi.Count == 1 ? k.NutKhoi[0][3].ToString() : "?"); } else lechTT = Math.Max(lechTT, Math.Abs(k.PB / p0 - 1)); }
                }
                if (loi) continue; n++; if (lechTT > 1e-9) thuTu++; double e = hi / lo - 1; if (e > 1e-9) { lech.Add(e); if (e > 0.01) d1++; if (e > 0.05) { d5++; if (inRa++ < 4) Console.WriteLine("  tap " + Convert.ToString(tap, 2).PadLeft(nx * ny, '0') + " nguon " + ng + ct); } }
            }
        lech.Sort(); Console.WriteLine("Quet9 " + nx + "x" + ny + " dn " + dn + " " + dx + "x" + dy + ": " + n + " cach dat; doi do thu tu " + thuTu + "; doi do guong " + lech.Count + " (qua 1 % " + d1 + ", qua 5 % " + d5 + (lech.Count == 0 ? "" : ", giua " + (100 * lech[lech.Count / 2]).ToString("0.00") + " %, lon nhat " + (100 * lech[lech.Count - 1]).ToString("0.0") + " %") + ")");
    }
    // 10) phân bố PB(½ Q) / PB(giải mạng) theo loại khối; phần MẤT ÁP = PB − PB khi không mất áp trên trục không tách được nên chỉ so PB
    public static void Quet10(int tu, int den)
    {
        string[] ten = { "chi vong don, x ngoai vung", "co khoi nhieu vong, x ngoai vung", "co khoi x giua vung" }; List<double>[] t = { new List<double>(), new List<double>(), new List<double>() };
        for (int hat = tu; hat < den; hat++)
        {
            B b = MangNgau(hat); if (b.dq.Dau.Count == 0) continue; MangOng m, m2; KetQuaMang k = Tinh(b, DvRv(null, false), out m); if (k.Loi.Count > 0 || k.CachGiai != "b212") continue;
            KetQuaMang g = Tinh(MangNgau(hat), DvRv(null, true), out m2); if (g.Loi.Count > 0) continue; int l = 0; foreach (int[] kv in k.NutKhoi) l = Math.Max(l, kv[3]); t[l].Add(k.PB / g.PB);
        }
        for (int i = 0; i < 3; i++) { List<double> a = t[i]; a.Sort(); if (a.Count == 0) continue; int c15 = 0, c2 = 0; foreach (double v in a) { if (v > 1.5) c15++; if (v > 2) c2++; } Console.WriteLine("Quet10 " + ten[i] + ": " + a.Count + " mang; p10 " + a[a.Count / 10].ToString("0.00") + " giua " + a[a.Count / 2].ToString("0.00") + " p90 " + a[a.Count * 9 / 10].ToString("0.00") + " lon nhat " + a[a.Count - 1].ToString("0.0") + "; > 1,5 lan " + (100.0 * c15 / a.Count).ToString("0") + " %, > 2 lan " + (100.0 * c2 / a.Count).ToString("0") + " %"); }
    }
    // 11) hệ lưới giống thật: hai ống góp DN100 cách 30 m, 8 hàng đầu cách 3 m, mỗi hàng 9 đầu cách 3 m (hàng DN dnH), nguồn ở góc dưới bên trái hoặc giữa ống góp trái; vùng 4 hàng × 4 đầu ở mọi vị trí
    public static void Quet11()
    {
        foreach (int dnH in new int[] { 32, 40, 50 }) foreach (double yN in new double[] { 0, 10.5 })
        {
            List<double> r = new List<double>(); string vd = ""; double xau = 0;
            for (int h0 = 0; h0 <= 4; h0++) for (int c0 = 0; c0 <= 5; c0++)
            {
                KetQuaMang[] k = new KetQuaMang[2];
                for (int l = 0; l < 2; l++)
                {
                    B b = new B(); for (int i = 0; i < 7; i++) { b.Ong(0, 0, 3 * i, 0, 3 * (i + 1), 100); b.Ong(0, 30, 3 * i, 30, 3 * (i + 1), 100); }
                    for (int i = 0; i < 8; i++) { b.Ong(0, 0, 3 * i, 30, 3 * i, dnH); for (int j = 1; j <= 9; j++) b.Dau(0, 3 * j, 3 * i); }
                    b.Ong(0, 0, yN, -5, yN, 100); b.Nguon(-5, yN, 0);
                    DauVaoMang dv = DvRv(null, l == 1); dv.DaGiac = new List<double[]>(); double x1 = 3 * (c0 + 1) - 1, x2 = 3 * (c0 + 4) + 1, y1 = 3 * h0 - 1, y2 = 3 * (h0 + 3) + 1; dv.DaGiac.Add(new double[] { x1, y1 }); dv.DaGiac.Add(new double[] { x2, y1 }); dv.DaGiac.Add(new double[] { x2, y2 }); dv.DaGiac.Add(new double[] { x1, y2 });
                    MangOng m; k[l] = Tinh(b, dv, out m); if (k[l].Loi.Count > 0) { Console.WriteLine(Loi(k[l])); return; }
                }
                double e = k[0].PB / k[1].PB; r.Add(e); if (e > xau) { xau = e; vd = "hang " + h0 + " cot " + c0 + ": " + k[0].PB.ToString("0.000") + " / " + k[1].PB.ToString("0.000") + " MPa, " + k[0].N + " dau, " + k[0].CachGiai; }
            }
            r.Sort(); Console.WriteLine("Quet11 hang DN" + dnH + " nguon y=" + yN + ": nho nhat " + r[0].ToString("0.00") + " giua " + r[r.Count / 2].ToString("0.00") + " lon nhat " + r[r.Count - 1].ToString("0.00") + " (" + vd + ")");
        }
    }

    public static void ThoiGian()
    {
        foreach (int nTu in new int[] { 1, 5, 20 })
            foreach (int ca in new int[] { 0, 1, 2, 3, 4 })
            {
                B b = Luoi40(ca == 1 || ca == 2 || ca == 3, ca >= 2, 7);
                Random r = new Random(5); int k0 = b.dq.Doan.Count;
                for (int t = 0; t < nTu; t++)
                {
                    DoanTho d = b.dq.Doan[r.Next(k0)]; double l = Math.Sqrt((d.X2 - d.X1) * (d.X2 - d.X1) + (d.Y2 - d.Y1) * (d.Y2 - d.Y1)); if (l < 0.5) { t--; continue; }
                    HongTho h = new HongTho(); h.Handle = "TU" + t; h.X = (d.X1 + d.X2) / 2 - 0.2 * (d.Y2 - d.Y1) / l; h.Y = (d.Y1 + d.Y2) / 2 + 0.2 * (d.X2 - d.X1) / l; b.dq.Hong.Add(h);
                }
                DauVaoMang dv = Dv("3", 0.24, 60, 120, Kg(5.6)); dv.CachVung = "TuDong"; dv.Q1 = double.NaN; dv.LuonGiaiMang = ca == 2; dv.Hong = HongRv(0.2);
                Stopwatch sw = Stopwatch.StartNew(); MangOng m = DungDoThi.Dung(b.dq, dv); long t0 = sw.ElapsedMilliseconds; KetQuaMang kq = GiaiMang.Giai(m, dv);
                int thu = 0; foreach (string p in kq.PhuongAnDauChuDao) if (p.StartsWith("Tủ họng bất lợi")) thu = p.Split(new string[] { "PB = " }, StringSplitOptions.None).Length - 1;
                Console.WriteLine(nTu + " tu, ca " + ca + " " + kq.CachGiai + ": dung do thi " + t0 + " ms, giai " + (sw.ElapsedMilliseconds - t0) + " ms, n = " + kq.N + ", PB " + kq.PB.ToString("0.0000") + ", so tu phai giai " + thu + " " + Loi(kq));
            }
    }
    // 12) bom chon theo tu nang nhat (PB_A): lay nuoc o tu khac thi luu luong that Q_B(PB_A) so voi Q_CT cua A (= muc dem kiem K1)
    static double PbI(MangOng m, DauVaoMang dv, double he, out double q) { double i0 = dv.I; double q0 = dv.Q1; if (!double.IsNaN(q0)) dv.Q1 = q0 * he; dv.I = i0 * he; KetQuaMang k = GiaiMang.Giai(m, dv); dv.I = i0; dv.Q1 = q0; q = k.Loi.Count > 0 ? double.NaN : k.Qct; return k.Loi.Count > 0 ? double.NaN : k.PB; }
    public static void Quet12(int tu, int den, int them)
    {
        foreach (bool luon in new bool[] { false, true })
        {
            int n = 0, thieu = 0, thieu1 = 0, tinhThieu = 0; double xau = 1; string vd = ""; List<double> ds = new List<double>(), dt = new List<double>();
            for (int hat = tu; hat < den; hat++)
                foreach (double pLang in new double[] { 0.6, 0.05 })
                {
                    B b = MangNhieuTu(hat, them); if (b == null) continue; MangOng m; DauVaoMang dv = DvRv(HongRv(pLang), luon); KetQuaMang kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0 || kq.TuHong < 0) continue;
                    List<int> tuM = CacTu(m); if (tuM.Count < 2) continue; double pbA = kq.PB, qA = kq.Qct;
                    foreach (int c in tuM)
                    {
                        if (c == kq.TuHong) continue; ChiTu(m, tuM, c); double q1, q; double pb = PbI(m, dv, 1, out q1); if (double.IsNaN(pb)) continue;
                        double lo = 1, hi = 1.05; double ql = q1; int d = 0; while (d++ < 60) { double p = PbI(m, dv, hi, out q); if (double.IsNaN(p)) { hi = double.NaN; break; } if (p > pbA) break; lo = hi; ql = q; hi *= 1.3; }
                        if (double.IsNaN(hi)) continue;
                        for (int t = 0; t < 40; t++) { double mid = (lo + hi) / 2; double p = PbI(m, dv, mid, out q); if (!(p > pbA)) { lo = mid; ql = q; } else hi = mid; }
                        n++; ds.Add(ql / qA); dt.Add(q1 / qA); if (q1 < qA - 1e-9) tinhThieu++; if (ql < qA * (1 - 1e-6)) thieu++; if (ql < qA * 0.99) thieu1++;
                        if (ql / qA < xau) { xau = ql / qA; vd = "hat " + hat + " pl " + pLang + " tu " + m.Nut[c].Handle + "/" + m.Nut[kq.TuHong].Handle + " PB " + pbA.ToString("0.0000") + "/" + pb.ToString("0.0000") + " Q " + ql.ToString("0.000") + "/" + qA.ToString("0.000") + " (tinh " + q1.ToString("0.000") + ")"; }
                    }
                    foreach (int v in tuM) m.Nut[v].Loai = LoaiNut.Hong;
                }
            ds.Sort(); dt.Sort(); if (ds.Count == 0) continue;
            Console.WriteLine("Quet12 " + tu + "-" + den + (luon ? " giai mang" : " b212") + ": " + n + " tu; Q_CT tinh o ap rieng nho hon Q_A " + tinhThieu + " (p10 " + dt[dt.Count / 10].ToString("0.000") + "); LUU LUONG THAT o PB_A nho hon Q_A " + thieu + ", qua 1 % " + thieu1 + "; p1 " + ds[ds.Count / 100].ToString("0.0000") + " p10 " + ds[ds.Count / 10].ToString("0.0000") + " giua " + ds[ds.Count / 2].ToString("0.0000") + "; xau " + vd);
        }
    }
    static string Tom(KetQuaMang k, MangOng m)
    {
        return k.Loi.Count > 0 ? "LOI " + k.Loi[0] : "PB " + k.PB.ToString("0.000000") + " Qbom " + k.Qbom.ToString("0.0000") + " Qct " + k.Qct.ToString("0.0000") + " N " + k.N + " " + k.CachGiai + " chu dao " + (k.DauChuDao >= 0 ? m.Nut[k.DauChuDao].Handle : "-") + " tu " + (k.TuHong >= 0 ? m.Nut[k.TuHong].Handle : "-");
    }
    static string TuH(B b, int tang, double x, double y, string h) { HongTho t = new HongTho(); t.Handle = h; t.Tang = tang; t.X = x; t.Y = y; b.dq.Hong.Add(t); return h; }
    static void Dung1(B b, string ten, double x, double y, int dn, params int[] tang) { foreach (int t in tang) { OngDungTho o = new OngDungTho(); o.Handle = "OD_" + ten + "_" + t; o.Tang = t; o.X = x; o.Y = y; o.Ten = ten; o.Dn = dn; b.dq.OngDung.Add(o); } }
    static double Mm(double x) { return Math.Round(x * 1000) * 0.001; }
    static B LuoiMm(int hat)
    {
        Random r = new Random(hat); B b = new B(); int[] dn = { 32, 40, 50, 65, 80, 100 };
        int nx = r.Next(2, 5), ny = r.Next(2, 5); double bx = Mm(2.4 + 0.05 * r.Next(0, 60)), by = Mm(2.4 + 0.05 * r.Next(0, 60)); double gx = Mm(r.Next(0, 90000) * 0.001), gy = Mm(r.Next(0, 90000) * 0.001);
        int kieuDn = r.Next(0, 3), d0 = dn[r.Next(2, 6)], d1 = dn[r.Next(1, 6)]; double co = 0.7 + 0.3 * r.NextDouble();
        List<int[]> o = new List<int[]>();
        for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++)
        {
            int dx = kieuDn == 0 ? d0 : kieuDn == 1 ? d0 : dn[r.Next(1, 6)], dy = kieuDn == 0 ? d0 : kieuDn == 1 ? d1 : dn[r.Next(1, 6)];
            if (i + 1 < nx && r.NextDouble() < co) o.Add(new int[] { i, j, i + 1, j, dx });
            if (j + 1 < ny && r.NextDouble() < co) o.Add(new int[] { i, j, i, j + 1, dy });
        }
        foreach (int[] e in o) b.Ong(0, Mm(gx + bx * e[0]), Mm(gy + by * e[1]), Mm(gx + bx * e[2]), Mm(gy + by * e[3]), e[4]);
        foreach (int[] e in o) if (r.NextDouble() < 0.3) b.Dau(0, Mm(gx + bx * (e[0] + e[2]) / 2.0), Mm(gy + by * (e[1] + e[3]) / 2.0));
        for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++) if (r.NextDouble() < 0.35)
        { double x = Mm(gx + bx * i), y = Mm(gy + by * j), x2 = Mm(x + (i + 1 < nx ? 0.6 : -0.6)), y2 = Mm(y + (j + 1 < ny ? 0.8 : -0.8)); b.Ong(0, x, y, x2, y2, 25); b.Dau(0, x2, y2); }
        int ni = r.Next(0, nx), nj = r.Next(0, ny); double sx = Mm(gx + bx * ni), sy = Mm(gy + by * nj); b.Ong(0, sx, sy, Mm(sx - 0.9), Mm(sy - 1.1), 100); b.Nguon(Mm(sx - 0.9), Mm(sy - 1.1), 0);
        int nt = r.Next(0, 3); for (int t = 0; t < nt && o.Count > 0; t++) { int[] e = o[r.Next(o.Count)]; double x = gx + bx * (e[0] + e[2]) / 2.0, y = gy + by * (e[1] + e[3]) / 2.0; TuH(b, 0, Mm(x + (e[0] == e[2] ? 0.35 : 0.2)), Mm(y + (e[0] == e[2] ? 0.2 : 0.35)), "TU" + t); }
        for (int i = 0; i < b.dq.Dau.Count; i++) b.dq.Dau[i].Handle = "D" + i;
        return b;
    }
    static void VeKhac(B b, Random r, bool daoChieu, bool xao)
    {
        if (xao) { Xao1(b.dq.Doan, r); Xao1(b.dq.Dau, r); Xao1(b.dq.Hong, r); }
        if (daoChieu) foreach (DoanTho d in b.dq.Doan) if (r.Next(2) == 0) { double t = d.X1; d.X1 = d.X2; d.X2 = t; t = d.Y1; d.Y1 = d.Y2; d.Y2 = t; t = d.Z1; d.Z1 = d.Z2; d.Z2 = t; }
    }
    static double CachOng(DoanTho d, double x, double y) { double dx = d.X2 - d.X1, dy = d.Y2 - d.Y1, L2 = dx * dx + dy * dy, u = L2 > 0 ? Math.Max(0, Math.Min(1, ((x - d.X1) * dx + (y - d.Y1) * dy) / L2)) : 0; return Math.Sqrt(Math.Pow(d.X1 + u * dx - x, 2) + Math.Pow(d.Y1 + u * dy - y, 2)); }
    // cắt khúc: mỗi ống thành 2–4 đoạn cùng DN, mối nối cách mút, đầu phun, tủ, chỗ giao, ống khác ≥ 0,15 m
    static void CatKhuc(B b, Random r)
    {
        List<DoanTho> moi = new List<DoanTho>();
        foreach (DoanTho d in b.dq.Doan)
        {
            double dx = d.X2 - d.X1, dy = d.Y2 - d.Y1, L = Math.Sqrt(dx * dx + dy * dy); List<double> t = new List<double> { 0, L };
            for (int i = r.Next(1, 4); i > 0; i--)
            {
                double x = L * r.NextDouble(); if (dx == 0 || dy == 0) { double a = dx == 0 ? d.Y1 : d.X1, h = dx + dy > 0 ? 1 : -1; x = (Mm(a + h * x) - a) * h; } bool gan = false; foreach (double u in t) gan |= Math.Abs(u - x) < 0.15;
                Action<double, double> xet = delegate(double px, double py) { double doc = ((px - d.X1) * dx + (py - d.Y1) * dy) / L, ngang = ((px - d.X1) * dy - (py - d.Y1) * dx) / L; if (Math.Abs(doc - x) < 0.15 && Math.Abs(ngang) < 1) gan = true; };
                foreach (DauTho h in b.dq.Dau) if (h.Tang == d.Tang) xet(h.X, h.Y); foreach (HongTho h in b.dq.Hong) if (h.Tang == d.Tang) xet(h.X, h.Y); foreach (OngDungTho h in b.dq.OngDung) xet(h.X, h.Y); double mx = d.X1 + dx * x / L, my = d.Y1 + dy * x / L;
                foreach (DoanTho e in b.dq.Doan) if (e != d && e.Tang == d.Tang) { xet(e.X1, e.Y1); xet(e.X2, e.Y2); gan |= CachOng(e, mx, my) < 0.15; }        // mối nối rơi lên ống khác chạy ngang qua sẽ thành chữ T
                if (!gan) { t.Add(x); soMoi++; }
            }
            t.Sort();
            for (int i = 0; i + 1 < t.Count; i++)
            {
                DoanTho e = new DoanTho(); e.Khoa = d.Khoa + "/" + i; e.Tang = d.Tang; e.Dn = d.Dn; e.NguonDn = d.NguonDn; e.KtGhiDe = d.KtGhiDe;
                e.X1 = i == 0 ? d.X1 : moi[moi.Count - 1].X2; e.Y1 = i == 0 ? d.Y1 : moi[moi.Count - 1].Y2; bool cuoi = i + 2 == t.Count; double f = t[i + 1] / L;
                e.X2 = cuoi ? d.X2 : dx == 0 ? d.X1 : dy == 0 ? Mm(d.X1 + dx * f) : d.X1 + dx * f; e.Y2 = cuoi ? d.Y2 : dy == 0 ? d.Y1 : dx == 0 ? Mm(d.Y1 + dy * f) : d.Y1 + dy * f; moi.Add(e);
            }
        }
        b.dq.Doan.Clear(); b.dq.Doan.AddRange(moi);
    }
    static int soMoi, soChong;
    // không so: ống vẽ đè lên nhau (chương trình bỏ một ống và cảnh báo, bỏ ống nào còn theo chỗ nối); hai chỗ rẽ cách nhau dưới dung sai TL_DS_NUT bị gộp nút nên dài ống xê dịch cỡ mm
    static double TongL(MangOng m) { double l = 0; foreach (DoanMang d in m.Doan) l += d.L; return l; }
    static bool Chong(MangOng a, MangOng c) { bool co = CoChu(a.CanhBao, "chồng") || CoChu(c.CanhBao, "chồng") || Math.Abs(TongL(a) - TongL(c)) > 1e-7; if (co) soChong++; return co; }
    static void Xao1<T>(List<T> a, Random r) { for (int i = a.Count - 1; i > 0; i--) { int j = r.Next(i + 1); T x = a[i]; a[i] = a[j]; a[j] = x; } }
    static string Mang3(MangOng m)
    {
        List<string> ds = new List<string>(); Func<int, string> n = delegate(int v) { return m.Nut[v].X.ToString("0.000") + ";" + m.Nut[v].Y.ToString("0.000") + ";" + m.Nut[v].Z.ToString("0.000") + m.Nut[v].Loai + m.Nut[v].Handle; };
        foreach (DoanMang d in m.Doan) { string a = n(d.Tu), c = n(d.Toi); if (string.CompareOrdinal(a, c) > 0) { string x = a; a = c; c = x; } ds.Add(a + "~" + c + "~" + d.Dn + "~" + d.L.ToString("0.000")); }
        ds.Sort(string.CompareOrdinal); return string.Join("|", ds.ToArray());
    }
    // kieu 0: chỉ xáo thứ tự; 1: chỉ đảo chiều; 2: cả hai (chỉ so khi mạng dựng ra Y HỆT: toạ độ mm, DN, L, loại nút); 3: cả hai + cắt khúc ống
    public static void A_VeLai(int tu, int den, int kieu)
    {
        int n = 0, khacMang = 0, sai = 0, sai1 = 0, saiN = 0, inRa = 0; double xau = 0; int[] theo = new int[3], soCa = new int[3];
        for (int hat = tu; hat < den; hat++)
            for (int cach = 0; cach < 3; cach++)       // 0 đa giác ½ Q; 1 giải mạng; 2 tự động ½ Q
            {
                B b = LuoiMm(hat); if (b.dq.Dau.Count == 0) continue; double pl = hat % 2 == 0 ? 0.35 : 0.05;
                Func<DauVaoMang> dv = delegate { DauVaoMang d = DvRv(b.dq.Hong.Count > 0 ? HongRv(pl) : null, cach == 1); if (cach == 2) { d.CachVung = "TuDong"; d.Smin = 8; d.Qmin = 1.2 * (2 + hat % 5); } return d; };
                MangOng m; KetQuaMang k = Tinh(b, dv(), out m); if (k.Loi.Count > 0) continue; string g = Mang3(m);
                for (int l = 0; l < 3; l++)
                {
                    B b2 = LuoiMm(hat); Random rl = new Random(hat * 31 + l); if (kieu == 3) CatKhuc(b2, rl); VeKhac(b2, rl, kieu != 0, kieu != 1); MangOng m2; KetQuaMang k2 = Tinh(b2, dv(), out m2);
                    if (kieu != 3 && Mang3(m2) != g) { khacMang++; continue; } if (kieu == 3 && Chong(m, m2)) continue;
                    n++; soCa[cach]++; if (k2.Loi.Count > 0) { Console.WriteLine("LOI hat " + hat + " cach " + cach + " " + k2.Loi[0]); continue; }
                    double e = Math.Max(Math.Abs(k.PB / k2.PB - 1), Math.Abs(k.Qbom / k2.Qbom - 1)); if (e <= 1e-7 && k.N == k2.N) continue;
                    sai++; theo[cach]++; if (e > 0.01) sai1++; if (k.N != k2.N) saiN++; if (e > xau) xau = e; if (e > 0.02 && inRa++ < 6) Console.WriteLine("hat " + hat + " cach " + cach + " lan " + l + ": " + Tom(k, m) + "\n        " + Tom(k2, m2)); break;
                }
            }
        Console.WriteLine("VeLai " + tu + "-" + den + " kieu " + kieu + ": " + n + " lan so" + (kieu == 3 ? ", " + soMoi + " moi noi them, bo " + soChong + " lan co ong chong / gop nut" : "") + "; mang dung khac " + khacMang + "; PB/Qbom/N doi " + sai + " (da giac " + theo[0] + "/" + soCa[0] + ", giai mang " + theo[1] + "/" + soCa[1] + ", tu dong " + theo[2] + "/" + soCa[2] + "); qua 1 % " + sai1 + "; doi N " + saiN + "; lon nhat " + (100 * xau).ToString("0.0") + " %");
    }
    // lưới đều nx × ny nút (vong: vòng đơn nx × ny ô), mọi cách đặt đầu (bước mau), mọi chỗ cấp nguồn, các vị trí tủ: ống vẽ liền so với mỗi ống hai khúc; lat: so với bản lật gương ba kiểu
    public static void A_DeuNho(bool vong, int nx, int ny, int mau, bool lat)
    {
        int n = 0, doi = 0, N = vong ? 2 * (nx + ny) : nx * ny; double xau = 0; List<string> vd = new List<string>();
        for (int dau = 1; dau < 1 << N; dau += mau) for (int ng = 0; ng < N; ng++) for (int tu = 0; tu < (vong ? 3 : 4); tu++)
        {
            Func<B> dung = delegate { return vong ? VongDeu(nx, ny, dau, ng, tu) : LuoiDeu(nx, ny, dau, ng, tu); }; MangOng m, m2;
            KetQuaMang k = Tinh(dung(), DvRv(tu == 0 ? null : HongRv(0.35), false), out m); if (k.Loi.Count > 0) continue;
            for (int l = 0; l < (lat ? 3 : 1); l++)
            {
                B b2 = dung(); if (lat) Lat(b2, l); else CatDoi(b2); KetQuaMang k2 = Tinh(b2, DvRv(tu == 0 ? null : HongRv(0.35), false), out m2); n++;
                double e = k2.Loi.Count > 0 ? 9 : Math.Max(Math.Abs(k.PB / k2.PB - 1), Math.Abs(k.Qbom / k2.Qbom - 1)); if (e <= 1e-9) continue;
                doi++; xau = Math.Max(xau, e); if (vd.Count < 8) vd.Add(dau + "/" + ng + "/" + tu + (lat ? "/" + l : "") + " " + (100 * e).ToString("0.00") + " %");
            }
        }
        Console.WriteLine((vong ? "Vong don " : "Luoi ") + nx + " x " + ny + ": " + n + (lat ? " luot, lat guong" : " mang, cat khuc") + " lam doi " + doi + ", lon nhat " + (100 * xau).ToString("0.00") + " % " + string.Join("; ", vd.ToArray()));
    }
    // nhà xoay góc bất kỳ, toạ độ WCS mm lớn (goc xa) × 0,001; đầu treo trên ống dài (nút chiếu), chữ T hai phía DN khác nhau
    static B CayMm(int hat, double xoay, double xa)
    {
        Random r = new Random(hat); B b = new B(); double c = Math.Cos(xoay), s = Math.Sin(xoay), gx = xa * (0.3 + r.NextDouble()), gy = xa * (0.3 + r.NextDouble());
        Func<double, double, double[]> q = delegate(double x, double y) { double X = gx + (x * c - y * s) * 1000, Y = gy + (x * s + y * c) * 1000; return new double[] { X * 0.001, Y * 0.001 }; };
        Action<double, double, double, double, int> ong = delegate(double x1, double y1, double x2, double y2, int dn) { double[] a = q(x1, y1), d = q(x2, y2); b.Ong(0, a[0], a[1], d[0], d[1], dn); };
        Action<double, double> dau = delegate(double x, double y) { double[] a = q(x, y); b.Dau(0, a[0], a[1]); };
        int hang = r.Next(2, 6), n1 = r.Next(2, 6), n2 = r.Next(2, 6); double bx = 2.5 + 0.05 * r.Next(0, 25), by = 2.5 + 0.05 * r.Next(0, 25), y0 = 1.25 + 0.05 * r.Next(0, 10);
        int[] dsD = { 25, 32, 40, 50 }; int dl = dsD[r.Next(1, 4)], dp = dsD[r.Next(1, 4)]; bool vong = r.Next(3) == 0, luoi = r.Next(3) == 0;
        double lx = bx * (hang - 1) + 6; ong(0, 0, lx, 0, 80);          // ống chính một nét, nhánh chạm bằng chữ T
        for (int i = 0; i < hang; i++)
        {
            double x = bx * i; ong(x, 0, x, y0 + by * (n1 - 1) + (luoi ? 1 : 0), dl); ong(x, 0, x, -(y0 + by * (n2 - 1)), dp);       // nhánh một nét dài, đầu nằm trên nét
            for (int j = 0; j < n1; j++) dau(x, y0 + by * j); for (int j = 0; j < n2; j++) dau(x, -(y0 + by * j));
        }
        if (luoi) ong(0, y0 + by * (n1 - 1) + 1, bx * (hang - 1), y0 + by * (n1 - 1) + 1, 65);
        if (vong) { ong(0, 0, 0, -30, 80); ong(0, -30, lx, -30, 80); ong(lx, -30, lx, 0, 80); }
        ong(lx, 0, lx + 5, 0, 100); double[] ng = q(lx + 5, 0); b.Nguon(ng[0], ng[1], 0);
        int nt = r.Next(0, 3); for (int t = 0; t < nt; t++) { double[] p = q(bx * r.Next(0, hang) + 0.4, (r.Next(2) == 0 ? 1 : -1) * (y0 * 0.5 + by * r.Next(0, 2))); TuH(b, 0, p[0], p[1], "TU" + t); }
        for (int i = 0; i < b.dq.Dau.Count; i++) b.dq.Dau[i].Handle = "D" + i;
        return b;
    }
    public static void A_Xoay(int tu, int den, int kieu, double xa)
    {
        int n = 0, khacMang = 0, sai = 0, sai1 = 0, saiN = 0, inRa = 0; double xau = 0; int[] theo = new int[3], soCa = new int[3];
        for (int hat = tu; hat < den; hat++)
        {
            double xoay = hat % 3 == 0 ? 0 : new Random(hat + 5).NextDouble() * 1.5;
            for (int cach = 0; cach < 3; cach++)
            {
                B b = CayMm(hat, xoay, xa); double pl = hat % 2 == 0 ? 0.35 : 0.05; List<double[]> dg = null;
                Func<DauVaoMang> dv = delegate { DauVaoMang d = DvRv(b.dq.Hong.Count > 0 ? HongRv(pl) : null, cach == 1); if (cach == 2) { d.CachVung = "TuDong"; d.Smin = 8 * (1 + hat % 7); d.Qmin = 1.2 * (2 + hat % 5); } else d.DaGiac = dg; return d; };
                MangOng m; KetQuaMang k = Tinh(b, dv(), out m); if (k.Loi.Count > 0) { if (Loi(k).Contains("nội bộ")) Console.WriteLine("NOI BO hat " + hat + " cach " + cach + " " + Loi(k)); continue; } string g = Mang3(m);
                for (int l = 0; l < 3; l++)
                {
                    B b2 = CayMm(hat, xoay, xa); VeKhac(b2, new Random(hat * 31 + l), kieu != 0, kieu != 1); MangOng m2; KetQuaMang k2 = Tinh(b2, dv(), out m2);
                    if (Mang3(m2) != g) { khacMang++; continue; }
                    n++; soCa[cach]++; if (k2.Loi.Count > 0) { Console.WriteLine("LOI hat " + hat + " cach " + cach + " " + k2.Loi[0]); continue; }
                    double e = Math.Max(Math.Abs(k.PB / k2.PB - 1), Math.Abs(k.Qbom / k2.Qbom - 1)); if (e <= 1e-7 && k.N == k2.N) continue;
                    sai++; theo[cach]++; if (e > 0.01) sai1++; if (k.N != k2.N) saiN++; if (e > xau) xau = e; if (inRa++ < 6) Console.WriteLine("hat " + hat + " xoay " + xoay.ToString("0.00") + " cach " + cach + " lan " + l + ": " + Tom(k, m) + "\n        " + Tom(k2, m2)); break;
                }
            }
        }
        Console.WriteLine("Xoay " + tu + "-" + den + " kieu " + kieu + " goc xa " + xa + " mm: " + n + " lan so; mang dung khac " + khacMang + "; PB/Qbom/N doi " + sai + " (da giac " + theo[0] + "/" + soCa[0] + ", giai mang " + theo[1] + "/" + soCa[1] + ", tu dong " + theo[2] + "/" + soCa[2] + "); qua 1 % " + sai1 + "; doi N " + saiN + "; lon nhat " + (100 * xau).ToString("0.0") + " %");
    }

    // ===== nhà lật gương / đổi trục: cùng số ống, cùng DN, chỉ khác toạ độ ⇒ PB, Qbom, số đầu phải y nguyên =====
    // cat = true: không lật mà cắt khúc mọi ống (3 lần khác nhau) + xáo thứ tự, đảo chiều
    public static void A_Lat(int tu, int den, int inToiDa, bool cat)
    {
        string[] tenM = { "cay+vong 1 tang", "luoi", "nhieu tang" }; int[,] so = new int[3, 3], doi = new int[3, 3], doi1 = new int[3, 3]; double[,] xau = new double[3, 3]; int inRa = 0;
        for (int hat = tu; hat < den; hat++) for (int loai = 0; loai < 3; loai++) for (int cach = 0; cach < 3; cach++) foreach (bool rieng in loai == 2 ? new bool[] { false, true } : new bool[] { false })
        {
            Func<B> tao = delegate { return loai == 0 ? CayMm(hat, 0, 0) : loai == 1 ? LuoiMm(hat) : MangTang(hat, rieng); }; double pl = hat % 2 == 0 ? 0.35 : 0.05;
            Func<B, DauVaoMang> dv = delegate(B b) { if (loai == 2) return DvNt(hat, cach, rieng, b); DauVaoMang d = DvRv(b.dq.Hong.Count > 0 ? HongRv(pl) : null, cach == 1); if (cach == 2) { d.CachVung = "TuDong"; d.Smin = 8 * (1 + hat % 7); d.Qmin = 1.2 * (2 + hat % 5); } return d; };
            B b0 = tao(); if (b0.dq.Dau.Count == 0 || (rieng && b0.dq.Hong.Count == 0)) continue; DauVaoMang dv0 = dv(b0); if (dv0.CachVung == "DaGiac" && loai == 2) { }
            MangOng m; KetQuaMang k = Tinh(b0, dv0, out m); if (k.Loi.Count > 0) continue;
            for (int l = 0; l < 3; l++)
            {
                B b1 = tao(); DauVaoMang dv1 = dv(b1); if (cat) { Random rl = new Random(hat * 31 + l); CatKhuc(b1, rl); VeKhac(b1, rl, true, true); } else Lat(b1, l); if (!cat && dv1.DaGiac != null) { B tam = new B(); tam.dq.DaGiac = dv1.DaGiac; List<double[]> cu = dv1.DaGiac; dv1.DaGiac = new List<double[]>(); foreach (double[] g in cu) dv1.DaGiac.Add(l == 0 ? new double[] { -g[0], g[1] } : l == 1 ? new double[] { g[0], -g[1] } : new double[] { g[1], g[0] }); }
                MangOng m1; KetQuaMang k1 = Tinh(b1, dv1, out m1); if (cat && Chong(m, m1)) continue; so[loai, cach]++;
                double e = k1.Loi.Count > 0 ? 9 : Math.Max(Math.Abs(k.PB / k1.PB - 1), Math.Abs(k.Qbom / k1.Qbom - 1)); if (e <= 1e-7 && k.N == k1.N) continue;
                doi[loai, cach]++; if (e > 0.01) doi1[loai, cach]++; if (e > xau[loai, cach]) xau[loai, cach] = e;
                if (inRa++ < inToiDa) Console.WriteLine((cach != 2 || cat ? "" : PhanLoai(k, m, k1, m1, l) + " | ") + tenM[loai] + " hat " + hat + " cach " + cach + " rieng " + rieng + " lat " + l + " " + k.CachGiai + ": PB " + k.PB + " / " + k1.PB + " Qbom " + k.Qbom + " / " + k1.Qbom + " N " + k.N + " / " + k1.N + " hong " + k.HongThang + " khoi " + k.SoKhoiVong + (k1.Loi.Count > 0 ? " LOI " + k1.Loi[0] : ""));
            }
        }
        if (cat) Console.WriteLine("moi noi them " + soMoi + ", bo " + soChong + " lan co ong chong / gop nut");
        for (int loai = 0; loai < 3; loai++) for (int cach = 0; cach < 3; cach++) Console.WriteLine((cat ? "Cat khuc " : "Lat ") + tu + "-" + den + " " + tenM[loai] + ", " + (cach == 0 ? "da giac" : cach == 1 ? "giai mang" : "tu dong") + ": doi " + doi[loai, cach] + "/" + so[loai, cach] + ", qua 1 % " + doi1[loai, cach] + ", lon nhat " + (100 * xau[loai, cach]).ToString("0.0") + " %");
    }
    static string PhanLoai(KetQuaMang k, MangOng m, KetQuaMang k1, MangOng m1, int l)
    {
        if (k1.Loi.Count > 0) return "LOI"; Func<int, string> ve = delegate(int v) { double x = m1.Nut[v].X, y = m1.Nut[v].Y; if (l == 0) x = -x; else if (l == 1) y = -y; else { double t = x; x = y; y = t; } return m1.Nut[v].Tang + ":" + x.ToString("0.00") + ";" + y.ToString("0.00"); }, goc = delegate(int v) { return m.Nut[v].Tang + ":" + m.Nut[v].X.ToString("0.00") + ";" + m.Nut[v].Y.ToString("0.00"); };
        List<string> a = new List<string>(), c = new List<string>(); foreach (int v in k.DauHoatDong) a.Add(goc(v)); foreach (int v in k1.DauHoatDong) c.Add(ve(v)); a.Sort(); c.Sort();
        return goc(k.DauChuDao) != ve(k1.DauChuDao) ? "KHAC_H0 " + goc(k.DauChuDao) + " / " + ve(k1.DauChuDao) : string.Join(" ", a.ToArray()) != string.Join(" ", c.ToArray()) ? "KHAC_VUNG" : "CUNG_VUNG";
    }
    // <<< het lat
    // ===== nhiều tầng, 1–2 ống đứng, mỗi tầng một kiểu ống chính, tủ cuối nhánh dài, vòng chỉ có họng, mạch họng riêng, K / cao độ / DN lẫn lộn =====
    static B MangTang(int hat, bool rieng)
    {
        Random r = new Random(hat * 13 + 1); B b = new B(); b.dq.Tang.Clear(); int nT = r.Next(1, 5); double lx = 12 + 3 * r.Next(0, 5), ly = 9 + 3 * r.Next(0, 4); bool hai = r.Next(3) > 0 && nT > 1;
        int[] lon = { 65, 80, 100, 125 }, nho = { 25, 32, 40, 50 }; double[] kk = { double.NaN, 5.6, 8.0, 11.2 }; bool kLan = r.Next(2) == 0;
        for (int t = 0; t < nT; t++) b.Tang(t, "" + (t + 1), 3.6 * t, 3 - 0.25 * r.Next(0, 3));
        List<int> od = new List<int>(); for (int t = 0; t < nT; t++) od.Add(t);
        int soTu = 0;
        for (int t = 0; t < nT; t++)
        {
            int kieu = r.Next(0, 5); int d = lon[r.Next(4)], d2 = lon[r.Next(4)]; List<double[]> chinh = new List<double[]>();
            Action<double, double, double, double, int> ong = delegate(double x1, double y1, double x2, double y2, int dn) { b.Ong(t, x1, y1, x2, y2, dn); chinh.Add(new double[] { x1, y1, x2, y2 }); };
            if (kieu == 0) { ong(0, 0, lx, 0, d); if (r.Next(2) == 0) ong(lx, 0, lx, ly, d2); }
            else if (kieu == 1) { ong(0, 0, lx, 0, d); ong(lx, 0, lx, ly, d2); ong(lx, ly, 0, ly, d); ong(0, ly, 0, 0, d2); }
            else if (kieu == 2) { ong(0, 0, lx, 0, d); ong(lx, 0, lx, ly, d2); ong(lx, ly, 0, ly, d); ong(0, ly, 0, 0, d2); double xm = 3 * r.Next(1, 4); ong(xm, 0, xm, ly, nho[r.Next(1, 4)]); if (r.Next(2) == 0) ong(xm + 3, 0, xm + 3, ly, nho[r.Next(1, 4)]); }
            else if (kieu == 3) { ong(0, 0, 0, ly, d); ong(lx, 0, lx, ly, d2); for (double y = 0; y <= ly + 1e-9; y += 3) { int dn = nho[r.Next(1, 4)]; b.Ong(t, 0, y, lx, y, dn); if (r.Next(3) > 0) for (double x = 1.5; x < lx; x += 3) DauK(b, t, x, y, r, kLan ? kk : null); } }
            else { ong(0, 0, lx / 2 - 0.5, 0, d); ong(lx, 0, lx / 2 + 0.5, 0, d2); if (!hai) ong(lx / 2 - 0.5, 0, lx / 2 + 0.5, 0, d); }
            if (hai && (kieu == 0)) { }
            // nhánh cụt mang đầu
            foreach (double[] o in chinh.ToArray())
            {
                if (r.Next(3) == 0) continue; double L = Math.Abs(o[2] - o[0]) + Math.Abs(o[3] - o[1]), ux = (o[2] - o[0]) / L, uy = (o[3] - o[1]) / L; int n = r.Next(1, 4);
                for (int i = 0; i < n; i++)
                {
                    double f = 1 + 3 * i; if (f > L - 0.5) break; double x = o[0] + ux * f, y = o[1] + uy * f, vx = -uy, vy = ux; if (r.Next(2) == 0) { vx = -vx; vy = -vy; } int m = r.Next(1, 4);
                    double x0 = x, y0 = y; for (int j = 0; j < m; j++) { double l = j == 0 ? 0.8 : 3; double x1 = x0 + vx * l, y1 = y0 + vy * l; b.Ong(t, x0, y0, x1, y1, r.Next(60) == 0 ? 0 : nho[r.Next(0, 3)]); DauK(b, t, x1, y1, r, kLan ? kk : null); x0 = x1; y0 = y1; }
                }
            }
            // tủ
            int nTu = r.Next(0, 3);
            for (int i = 0; i < nTu && chinh.Count > 0; i++)
            {
                double[] o = chinh[r.Next(chinh.Count)]; double f = 0.1 + 0.8 * r.NextDouble(), x = o[0] + f * (o[2] - o[0]), y = o[1] + f * (o[3] - o[1]), L = Math.Abs(o[2] - o[0]) + Math.Abs(o[3] - o[1]), vx = -(o[3] - o[1]) / L, vy = (o[2] - o[0]) / L; string h = "TU" + (soTu++); int k = r.Next(0, 4);
                if (k == 0) TuH(b, t, x + 0.35 * vx, y + 0.35 * vy, h);
                else if (k == 1) { double l = 0.45; b.Ong(t, x, y, x + l * vx, y + l * vy, 50); double ll = 40 + 10 * r.NextDouble(); b.Ong(t, x + l * vx, y + l * vy, x + l * vx, y + l * vy + ll, 50); TuH(b, t, x + l * vx + 0.3, y + l * vy + ll, h); }
                else if (k == 2) { double X = 100 + 20 * soTu, Y = 100; b.Ong(t, x, y, X, Y, 65); b.Ong(t, X, Y, X + 4, Y, 50); b.Ong(t, X + 4, Y, X + 4, Y + 5, 50); b.Ong(t, X + 4, Y + 5, X, Y + 5, 65); b.Ong(t, X, Y + 5, X, Y, 50); TuH(b, t, X + 2 + r.NextDouble(), Y + 5.3, h); if (r.Next(2) == 0) TuH(b, t, X + 4.3, Y + 1, "TU" + (soTu++)); }
                else TuH(b, t, 0.3, -0.35, h);
            }
            if (rieng && r.Next(2) == 0) { double X = -60 - 10 * t, Y = -60; int dr = r.Next(2) == 0 ? 50 : 65; b.Ong(t, X, Y, X + 5 + 20 * r.NextDouble(), Y, dr); DoanTho dd = b.dq.Doan[b.dq.Doan.Count - 1]; TuH(b, t, dd.X2, dd.Y2 + 0.2, "TR" + t); }
        }
        if (nT > 1) { Dung1(b, "OD1", 0, 0, lon[r.Next(1, 4)], od.ToArray()); if (hai) Dung1(b, "OD2", lx, 0, lon[r.Next(1, 4)], od.ToArray()); }
        b.Ong(0, -4, 0, 0, 0, 100); b.Nguon(-4, 0, 0);
        return b;
    }
    static void DauK(B b, int t, double x, double y, Random r, double[] kk) { b.Dau(t, x, y, kk == null ? 0 : r.Next(0, 3)); if (kk != null) { double k = kk[r.Next(kk.Length)]; if (!double.IsNaN(k)) b.dq.Dau[b.dq.Dau.Count - 1].K = Kg(k); } }
    static DauVaoMang DvNt(int hat, int cach, bool rieng, B b)
    {
        Random r = new Random(hat * 7 + 3); HongTl h = b.dq.Hong.Count == 0 ? null : HongRv(new double[] { 0.05, 0.15, 0.35, 0.6 }[r.Next(4)]); if (h != null) h.Rieng = rieng;
        DauVaoMang dv = DvRv(h, cach == 1); dv.ChenhDau = 0.3; if (r.Next(2) == 0) { dv.ZBom = -1.5; dv.ZNuoc = r.Next(-3, 4); dv.SoTruc = 1 + r.Next(2); for (int i = r.Next(3); i > 0; i--) { DoanVeBom vb = new DoanVeBom(); vb.Dn = 100; vb.L = 5 + r.Next(40); vb.CaQ = r.Next(2) == 0; dv.VeBom.Add(vb); } } if (cach == 2) { dv.CachVung = "TuDong"; dv.Smin = 6 + 9 * r.Next(0, 4); dv.Qmin = 1.2 * r.Next(1, 8); if (r.Next(2) == 0) dv.Q1 = double.NaN; }
        else { dv.TangVung = -1; double x = r.Next(-3, 9), y = r.Next(-6, 6), w = 8 + r.Next(0, 10), c = 8 + r.Next(0, 10); dv.TangVung = r.Next(0, b.dq.Tang.Count); dv.DaGiac = new List<double[]> { new double[] { x, y }, new double[] { x + w, y }, new double[] { x + w, y + c }, new double[] { x, y + c } }; }
        return dv;
    }
    static string Soat2(KetQuaMang kq, MangOng m, DauVaoMang dv)
    {
        Dictionary<string, double> can = new Dictionary<string, double>(); Dictionary<string, KqNut> nut = new Dictionary<string, KqNut>(); bool rieng = dv.Hong != null && dv.Hong.Rieng;
        foreach (KqNut n in kq.Nut) { nut[n.Nhan] = n; can[n.Nhan] = -n.QDau - (dv.Hong != null && !rieng && n.Nut == (kq.TuHong >= 0 ? kq.TuHong : m.NutNguon) ? kq.QVT : 0) + (n.Nut == m.NutNguon ? kq.QNguon : 0); }
        foreach (KqDoan d in kq.Doan) { if (d.VeBom) continue; if (!(Math.Abs(d.PCuoi - d.PDau - d.DeltaP - d.DeltaZ) <= 1e-9)) return "ap dong " + d.Nhan; string[] ab = (d.Nhan.EndsWith("/2") ? d.Nhan.Substring(0, d.Nhan.Length - 2) : d.Nhan).Split('-'); if (ab.Length != 2 || !can.ContainsKey(ab[0]) || !can.ContainsKey(ab[1])) return "nhan " + d.Nhan; can[ab[0]] += d.Q; can[ab[1]] -= d.Q; }
        foreach (KeyValuePair<string, double> c in can) if (Math.Abs(c.Value) > 1e-7) return "mat can bang nut " + c.Key + " " + c.Value;
        double doi = double.IsNaN(kq.DoiAp) ? 0 : kq.DoiAp;
        foreach (int h in kq.DauHoatDong) { KqNut n = KN(kq, h); double k = m.Nut[h].K > 0 ? m.Nut[h].K : dv.KMacDinh, p0 = (m.Nut[h].ZDau - m.Nut[h].Z) / 100; if (!(Math.Abs(n.QDau - k * Math.Sqrt(Math.Max(0, n.P - doi - p0))) <= 1e-6) || n.QDau < kq.Q1 - 1e-9) return "dau " + n.Nhan + " q " + n.QDau + " p " + n.P; }
        if (dv.Hong != null && !rieng && (!(kq.ApHong >= kq.PVT - 1e-9) || (kq.HongThang && kq.PHongNutRe >= kq.PSpNutRe && Math.Abs(kq.ApHong - kq.PVT) > 1e-9))) return "ApHong " + kq.ApHong + " PVT " + kq.PVT;
        return HaiDuong(kq, m, dv);
    }
    // D3: mạch họng RIÊNG có vòng chọn tủ theo GIẢI MẠNG, số vào PB_VT là ½ QVT mỗi nửa ⇒ "nhiều tủ = lớn nhất của từng tủ" chỉ còn đúng khi giải mạng; dạng ½ Q: PB_VT phải đủ cho MỌI tủ tính theo giải mạng.
    // Bỏ ống về bơm để phần đổi theo Q_CT không lẫn vào. "bo" = có lượt không giải được
    static string SoatTuRieng(MangOng m, DauVaoMang dv, List<int> tuM)
    {
        List<DoanVeBom> vb = dv.VeBom; dv.VeBom = new List<DoanVeBom>(); KetQuaMang nua = GiaiMang.Giai(m, dv); dv.LuonGiaiMang = true; KetQuaMang that = GiaiMang.Giai(m, dv);
        bool loi = nua.Loi.Count > 0 || that.Loi.Count > 0; double mx = double.NegativeInfinity;
        foreach (int c in tuM) { foreach (int v in tuM) m.Nut[v].Loai = v == c ? LoaiNut.Hong : LoaiNut.Thuong; KetQuaMang k1 = GiaiMang.Giai(m, dv); if (k1.Loi.Count > 0) loi = true; else if (k1.TuHong >= 0) mx = Math.Max(mx, k1.PBVt); }
        foreach (int v in tuM) m.Nut[v].Loai = LoaiNut.Hong; dv.LuonGiaiMang = false; dv.VeBom = vb; if (loi || double.IsNegativeInfinity(mx)) return "bo";
        if (Math.Abs(that.PBVt - mx) > 1e-9) return "giai mang: nhieu tu " + that.PBVt + " / lon nhat tung tu " + mx;
        return nua.PBVt < mx - 1e-9 ? "1/2 QVT: " + nua.PBVt + " < giai mang tung tu " + mx : "";
    }
    public static void A_NhieuTang(int tu, int den, string tep)
    {
        int n = 0, loi = 0, bb = 0, nhieu = 0, saiDg = 0, saiTd = 0, nTd = 0, inRa = 0, thapTd = 0, nRg = 0, saiRg = 0, boRg = 0; double xauTd = 0, tMax = 0; Dictionary<string, int> dem = new Dictionary<string, int>(); System.IO.StreamWriter w = tep == "" ? null : new System.IO.StreamWriter(tep, false, new System.Text.UTF8Encoding(false));
        for (int hat = tu; hat < den; hat++)
            for (int cach = 0; cach < 3; cach++)
                foreach (bool rieng in new bool[] { false, true })
                {
                    B b = MangTang(hat, rieng); if (b.dq.Dau.Count == 0 || (rieng && b.dq.Hong.Count == 0)) continue; DauVaoMang dv = DvNt(hat, cach, rieng, b); MangOng m; System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew(); KetQuaMang k = Tinh(b, dv, out m); tMax = Math.Max(tMax, sw.Elapsed.TotalSeconds);
                    string vt = "hat " + hat + " cach " + cach + " rieng " + rieng; if (w != null) w.WriteLine(vt + " | " + (k.Loi.Count > 0 ? "LOI " + k.Loi[0] : k.PB.ToString("0.000000000") + " " + k.Qbom.ToString("0.0000000") + " " + k.N + " " + k.CachGiai));
                    if (k.Loi.Count > 0) { loi++; string q = k.Loi[0]; if (q.Contains("nội bộ") && inRa++ < 12) Console.WriteLine("NOI BO " + vt + " " + q); q = q.Length > 34 ? q.Substring(0, 34) : q; int c; dem.TryGetValue(q, out c); dem[q] = c + 1; continue; }
                    n++; string s = Soat2(k, m, dv); if (s != "" && bb++ < 6) Console.WriteLine("BAT BIEN " + vt + " " + k.CachGiai + " " + s);
                    if (dv.Hong == null) continue; List<int> tuM = new List<int>(); foreach (NutMang v in m.Nut) if (v.Loai == LoaiNut.Hong) tuM.Add(v.Id); if (tuM.Count < 2) continue;
                    if (rieng && cach != 1) { string e0 = SoatTuRieng(m, dv, tuM); if (e0 == "bo") boRg++; else { nRg++; if (e0 != "" && saiRg++ < 6) Console.WriteLine("TU RIENG " + vt + " " + e0); } continue; }
                    double mx = 0, qx = 0; bool lo1 = false; foreach (int c in tuM) { foreach (int v in tuM) m.Nut[v].Loai = v == c ? LoaiNut.Hong : LoaiNut.Thuong; KetQuaMang k1 = GiaiMang.Giai(m, dv); if (k1.Loi.Count > 0) { lo1 = true; continue; } if (k1.TuHong < 0) continue; mx = Math.Max(mx, k1.PB); qx = Math.Max(qx, k1.Qbom); } foreach (int v in tuM) m.Nut[v].Loai = LoaiNut.Hong;
                    if (mx == 0 || lo1) continue; double e = Math.Max(Math.Abs(k.PB / mx - 1), Math.Abs(k.Qbom / qx - 1));
                    if (cach < 2) { nhieu++; if (e > 1e-9 && saiDg++ < 6) Console.WriteLine("NHIEU TU " + vt + " PB " + k.PB + "/" + mx + " Q " + k.Qbom + "/" + qx); }
                    else { nTd++; double e2 = k.PB / mx - 1, e3 = k.Qbom / qx - 1; if (Math.Max(Math.Abs(e2), Math.Abs(e3)) > 1e-9) saiTd++; if (Math.Min(e2, e3) < -1e-9) { thapTd++; if (Math.Min(e2, e3) < xauTd) { xauTd = Math.Min(e2, e3); Console.WriteLine("TU DONG THAP HON 1 TU " + vt + " PB " + k.PB + "/" + mx + " Q " + k.Qbom + "/" + qx + " N " + k.N); } } }
                }
        if (w != null) w.Close();
        Console.WriteLine("NhieuTang " + tu + "-" + den + ": giai duoc " + n + ", loi " + loi + ", bat bien sai " + bb + "; da giac/giai mang nhieu tu " + nhieu + " sai " + saiDg + "; tu dong nhieu tu " + nTd + " khac max tung tu " + saiTd + ", thap hon " + thapTd + " (nang nhat " + (100 * xauTd).ToString("0.00") + " %); hong rieng 1/2 Q nhieu tu " + nRg + " khong du cho tu nao do " + saiRg + " (bo " + boRg + "); lau nhat " + tMax.ToString("0.00") + " s");
        foreach (KeyValuePair<string, int> p in dem) Console.WriteLine("   loi: " + p.Value + " x " + p.Key);
    }

    // PB theo đường kiểm soát bắt đầu ở nút dau (h* hoặc tủ c*), cộng TỪ BẢNG đã in: dòng ĐOẠN (cây, ½ Q: gặp hai nửa vòng thì lấy nửa mất áp nhiều hơn; bắt đầu giữa nửa vòng thì theo nửa đó) hoặc áp NÚT (giải mạng), cộng 20 % của chính đường đó
    static double PbTuBang(KetQuaMang kq, MangOng m, DauVaoMang dv, int dau, double pDau, double zDau)
    {
        double ma = 0;
        if (kq.CachGiai == "giai_mang") ma = PN(kq, m.NutNguon) - PN(kq, dau) - (m.Nut[dau].Z - m.Nut[m.NutNguon].Z) / 100;
        else
        {
            Dictionary<string, List<KqDoan>> tu = new Dictionary<string, List<KqDoan>>(); foreach (KqDoan d in kq.Doan) { if (d.VeBom) continue; string a = d.Nhan.Split('-')[0]; if (!tu.ContainsKey(a)) tu[a] = new List<KqDoan>(); tu[a].Add(d); }
            Func<KqDoan, string> toi = delegate(KqDoan d) { return d.Nhan.Split('-')[1].Split('/')[0]; };
            string v = KN(kq, dau).Nhan, ng = KN(kq, m.NutNguon).Nhan; int dem = 0, nua = 0, khoi = 0;
            while (v != ng)
            {
                if (dem++ > 5000 || !tu.ContainsKey(v)) return double.NaN; List<KqDoan> ds = tu[v]; KqDoan e = nua > 0 ? ds.Find(delegate(KqDoan d) { return d.DuongVong == nua && d.KhoiVong == khoi; }) : ds.Find(delegate(KqDoan d) { return d.DuongVong == 0; });
                if (nua > 0 && e == null) { nua = 0; continue; }        // tới x của khối
                if (e == null)
                {
                    List<KqDoan> h = ds.FindAll(delegate(KqDoan d) { return d.DuongVong > 0; });
                    if (h.Count == 1) { nua = h[0].DuongVong; khoi = h[0].KhoiVong; e = h[0]; }      // giữa một nửa vòng (tủ rẽ trên nửa vòng)
                    else
                    {
                        double[] s = new double[3]; string x = ""; khoi = h[0].KhoiVong;
                        for (int t = 1; t < 3; t++) { string u = v; int d2 = 0; while (d2++ < 5000 && tu.ContainsKey(u)) { KqDoan f = tu[u].Find(delegate(KqDoan d) { return d.DuongVong == t && d.KhoiVong == khoi; }); if (f == null) break; s[t] += f.DeltaP; u = toi(f); } if (t == 1) x = u; else if (x != u) return double.NaN; }
                        ma += Math.Max(s[1], s[2]); v = x; khoi = 0; continue;
                    }
                }
                ma += e.DeltaP; v = toi(e);
            }
        }
        foreach (KqDoan d in kq.Doan) if (d.VeBom) ma += d.DeltaP;
        return pDau + 1.2 * ma + (zDau - dv.ZBom) / 100 - (dv.ZNuoc - dv.ZBom) / 100;
    }
    static int soHaiDuong = 0, soHongQd = 0, soDao = 0;
    static string HaiDuong(KetQuaMang kq, MangOng m, DauVaoMang dv)
    {
        bool chung = dv.Hong != null && !dv.Hong.Rieng; double sp = PbTuBang(kq, m, dv, kq.DauChuDao, kq.P1, m.Nut[kq.DauChuDao].ZDau), h = double.NaN;
        if (chung) h = kq.TuHong >= 0 ? PbTuBang(kq, m, dv, kq.TuHong, kq.PVT, m.Nut[kq.TuHong].Z) : PbTuBang(kq, m, dv, m.NutNguon, kq.PVT, m.Nut[m.NutNguon].Z);
        if (!(Math.Abs(sp - kq.PBSp) <= 1e-8) || (chung && !(Math.Abs(h - kq.PBHong) <= 1e-8)) || (!chung && !double.IsNaN(kq.PBHong))) return "hai duong: PBSp " + kq.PBSp + " / bang " + sp + ", PBHong " + kq.PBHong + " / bang " + h;
        double mx = h > sp ? h : sp; if (chung) { soHaiDuong++; if (kq.HongThang) soHongQd++; if (kq.HongThang != (kq.PHongNutRe > kq.PSpNutRe)) soDao++; }
        if ((double.IsNaN(kq.PBVt) && Math.Abs(kq.PB - mx) > 1e-8) || (!double.IsNaN(kq.PBVt) && Math.Abs(kq.PB - Math.Max(mx, kq.PBVt)) > 1e-8)) return "PB " + kq.PB + " khac max " + mx;
        return "";
    }
    // 2) TuDong nhiều tủ trên lưới: PB, Qbom = lớn nhất từng tủ (mỗi tủ vùng riêng)
    public static void Quet2(int tu, int den)
    {
        int n = 0, sai = 0, bb = 0, khacN = 0; double xau = 0;
        for (int hat = tu; hat < den; hat++)
            foreach (double pLang in new double[] { 0.6, 0.15, 0.05 })
            {
                B b = MangNhieuTu(hat, 2); if (b == null) continue; Random r = new Random(hat); MangOng m; DauVaoMang dv = DvRv(HongRv(pLang), hat % 3 == 0); dv.CachVung = "TuDong"; dv.Smin = 6 + 5 * r.Next(4); dv.Qmin = 1.2 * (1 + r.Next(1, 6)) + r.NextDouble(); if (r.Next(2) == 0) dv.Q1 = double.NaN;
                KetQuaMang kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) { if (Loi(kq).Contains("nội bộ")) Console.WriteLine("NOI BO " + hat + " " + Loi(kq)); continue; } string s = SoatTu(kq, m, dv); if (s == "") s = HaiDuong(kq, m, dv); if (s != "" && bb++ < 5) Console.WriteLine("BAT BIEN hat " + hat + " pl " + pLang + " " + s);
                double[] t = TungTu(m, dv); if (t == null) continue; n++; if (kq.PhuongAnDauChuDao.Exists(delegate(string x) { return x.Contains(" đầu: PB"); })) khacN++;
                double e = Math.Max(Math.Abs(kq.PB / t[0] - 1), Math.Abs(kq.Qbom / t[1] - 1)); xau = Math.Max(xau, e); if (e > 1e-9 && sai++ < 6) Console.WriteLine("SAI hat " + hat + " pl " + pLang + " " + kq.PB + "/" + t[0] + " " + kq.Qbom + "/" + t[1]);
            }
        Console.WriteLine("Quet2 " + tu + "-" + den + ": " + n + " mang nhieu tu, vung khac so dau " + khacN + ", sai " + sai + " (max " + xau.ToString("E1") + "), bat bien sai " + bb + "; hai duong " + soHaiDuong + ", hong quyet dinh " + soHongQd + ", nut va bom khac duong " + soDao);
    }
    // 14) P lăng tăng dần: PB không giảm, không tăng nhanh hơn P lăng; mọi cách giải, mạch chung / riêng, nhiều tầng / lưới
    public static void Quet14(int tu, int den)
    {
        double[] pl = { 0.01, 0.03, 0.05, 0.08, 0.1, 0.13, 0.16, 0.2, 0.25, 0.3, 0.4, 0.6, 1 }; int n = 0, sai = 0;
        for (int hat = tu; hat < den; hat++)
            for (int cach = 0; cach < 3; cach++)
                for (int kieu = 0; kieu < 3; kieu++)
                {
                    B b = kieu == 2 ? MangNhieuTu(hat, 2) : MangTang(hat, kieu == 1); if (b == null || b.dq.Dau.Count == 0) continue; double truoc = double.NaN, pt = 0;
                    foreach (double p in pl)
                    {
                        MangOng m; DauVaoMang dv; if (kieu < 2) dv = DvNt(hat, cach, kieu == 1, b); else { dv = DvRv(HongRv(p), cach == 1); if (cach == 2) { dv.CachVung = "TuDong"; dv.Smin = 12; dv.Qmin = 5; } }
                        HongTl h = HongRv(p); h.Rieng = kieu == 1; dv.Hong = h; KetQuaMang k = Tinh(kieu == 2 ? MangNhieuTu(hat, 2) : MangTang(hat, kieu == 1), dv, out m); if (k.Loi.Count > 0) break; n++;
                        if (!double.IsNaN(truoc) && !(k.PB >= truoc - 1e-9 && k.PB - truoc <= p - pt + 1e-9) && sai++ < 8) Console.WriteLine("GIAN DOAN hat " + hat + " cach " + cach + " kieu " + kieu + " pl " + pt + " -> " + p + ": " + truoc + " -> " + k.PB);
                        truoc = k.PB; pt = p;
                    }
                }
        Console.WriteLine("Quet14 " + tu + "-" + den + ": " + n + " luot, gian doan " + sai);
    }
    // 15) lưới xoay góc bất kỳ ở toạ độ lớn xa (mm), xáo thứ tự + đảo chiều vẽ
    static void Xoay(B b, double goc, double xa)
    {
        double c = Math.Cos(goc), s = Math.Sin(goc), gx = Math.Round(xa), gy = Math.Round(xa * 0.49);
        Func<double, double, double[]> q = delegate(double x, double y) { return new double[] { (gx + (x * c - y * s) * 1000) * 0.001, (gy + (x * s + y * c) * 1000) * 0.001 }; }; double[] p;
        foreach (DoanTho d in b.dq.Doan) { p = q(d.X1, d.Y1); d.X1 = p[0]; d.Y1 = p[1]; p = q(d.X2, d.Y2); d.X2 = p[0]; d.Y2 = p[1]; } foreach (DauTho d in b.dq.Dau) { p = q(d.X, d.Y); d.X = p[0]; d.Y = p[1]; } foreach (HongTho d in b.dq.Hong) { p = q(d.X, d.Y); d.X = p[0]; d.Y = p[1]; }
        p = q(b.dq.Nguon[0], b.dq.Nguon[1]); b.dq.Nguon[0] = p[0]; b.dq.Nguon[1] = p[1];
    }
    public static void Quet15(int tu, int den, double xa)
    {
        int n = 0, khac = 0, inRa = 0; int[] theo = new int[3], so = new int[3]; double xau = 0;
        for (int hat = tu; hat < den; hat++)
        {
            double goc = hat % 4 == 0 ? 0 : new Random(hat + 5).NextDouble() * 1.5;
            Func<B> dung = delegate { B b = hat % 3 == 0 ? LuoiMm(hat) : hat % 3 == 1 ? MangNhieuTu(hat, 1) : LuoiVuong(2 + hat % 3, 3, new Random(hat).Next(1, 1 << 6), new Random(hat + 1).Next(6), 1, 1, hat % 2 == 0 ? 80 : 50, 6, 6); if (b != null && b.dq.Dau.Count > 0) Xoay(b, goc, xa); return b; };
            for (int cach = 0; cach < 3; cach++)
            {
                B b = dung(); if (b == null || b.dq.Dau.Count == 0) continue; bool hong = b.dq.Hong.Count > 0; double pl = hat % 2 == 0 ? 0.35 : 0.05;
                Func<DauVaoMang> dv = delegate { DauVaoMang d = DvRv(hong ? HongRv(pl) : null, cach == 1); if (cach == 2) { d.CachVung = "TuDong"; d.Smin = 8; d.Qmin = 1.2 * (2 + hat % 5); } return d; };
                MangOng m; KetQuaMang k = Tinh(b, dv(), out m); if (k.Loi.Count > 0) { if (Loi(k).Contains("nội bộ")) Console.WriteLine("NOI BO hat " + hat + " " + Loi(k)); continue; } string g = Mang3(m);
                for (int l = 0; l < 3; l++)
                {
                    B b2 = dung(); VeKhac(b2, new Random(hat * 31 + l), true, true); MangOng m2; KetQuaMang k2 = Tinh(b2, dv(), out m2); if (Mang3(m2) != g) { khac++; continue; }
                    n++; so[cach]++; double e = k2.Loi.Count > 0 ? 9 : Math.Max(Math.Abs(k.PB / k2.PB - 1), Math.Abs(k.Qbom / k2.Qbom - 1)); if (e <= 1e-7 && k.N == k2.N) continue; theo[cach]++; xau = Math.Max(xau, e); if (inRa++ < 8) Console.WriteLine("hat " + hat + " goc " + goc.ToString("0.00") + " cach " + cach + ": " + Tom(k, m) + "\n        " + Tom(k2, m2)); break;
                }
            }
        }
        Console.WriteLine("Quet15 " + tu + "-" + den + " xa " + xa + " mm: " + n + " lan so, mang dung khac " + khac + "; doi: da giac " + theo[0] + "/" + so[0] + ", giai mang " + theo[1] + "/" + so[1] + ", tu dong " + theo[2] + "/" + so[2] + ", lon nhat " + (100 * xau).ToString("0.0") + " %");
    }

    // nhiễu diện tích ở toạ độ lớn
    public static void Quet20()
    {
        foreach (double goc in new double[] { 0, 17, 30 })
        {
        double mn = 9, mx = -9; int nk = 0;
        for (int g = 0; g < 400; g++)
        {
            double c = Math.Cos(goc * Math.PI / 180), s = Math.Sin(goc * Math.PI / 180); B b = new B();
            Func<double, double, double[]> q = delegate(double x, double y) { return new double[] { (1200345678 + 137.0 * g + (x * c - y * s) * 1000) * 0.001, (589123456 + 91.0 * g + (x * s + y * c) * 1000) * 0.001 }; };
            Action<double, double, double, double, int> ong = delegate(double x1, double y1, double x2, double y2, int dn) { double[] a = q(x1, y1), d = q(x2, y2); b.Ong(0, a[0], a[1], d[0], d[1], dn); };
            ong(0, 0, 24, 0, 80); for (int i = 0; i < 4; i++) foreach (double h in new double[] { 1, -1 }) { ong(4 * i, 0, 4 * i, 4.5 * h, 32); foreach (double y in new double[] { 1.5, 4.5 }) { double[] p = q(4 * i, y * h); b.Dau(0, p[0], p[1]); } }
            double[] ng = q(24, 0); b.Nguon(ng[0], ng[1], 0); MangOng m; DauVaoMang dv = DvRv(null, false); dv.CachVung = "TuDong"; dv.Smin = 120; dv.Qmin = 1; KetQuaMang kq = Tinh(b, dv, out m); if (kq.Loi.Count > 0) { Console.WriteLine(Loi(kq)); return; }
            if (kq.N != 10) { nk++; continue; } mn = Math.Min(mn, kq.Stt - 120); mx = Math.Max(mx, kq.Stt - 120);
        }
        Console.WriteLine("goc " + goc + ": n khac 10: " + nk + "; Stt - 120 trong [" + mn.ToString("E2") + "; " + mx.ToString("E2") + "]");
        }
    }

    // 16) họng riêng quyết định cột áp: số đầu, Q_CT, PB_sp phải y như mạng không họng (mọi cách khoanh vùng, nhiều tầng / lưới)
    public static void Quet16(int tu, int den)
    {
        int n = 0, sai = 0, hai = 0, doiPa = 0;
        for (int hat = tu; hat < den; hat++)
            for (int cach = 0; cach < 3; cach++)
                for (int kieu = 0; kieu < 2; kieu++)
                {
                    Func<B> dung = delegate { return kieu == 1 ? MangTang(hat, true) : MangNhieuTu(hat, 2); }; B b = dung(); if (b == null || b.dq.Dau.Count == 0 || b.dq.Hong.Count == 0) continue;
                    KetQuaMang[] kq = new KetQuaMang[2]; MangOng m = null; DauVaoMang dvC = null;
                    for (int i = 0; i < 2; i++) { DauVaoMang dv; if (kieu == 1) dv = DvNt(hat, cach, true, b); else { dv = DvRv(null, cach == 1); if (cach == 2) { dv.CachVung = "TuDong"; dv.Smin = 8 + hat % 9; dv.Qmin = 1.2 * (2 + hat % 5) + 0.17 * (hat % 7); if (hat % 2 == 0) dv.Q1 = double.NaN; } } dv.Hong = i == 0 ? null : HongRv(3); if (i == 1) dv.Hong.Rieng = true; dvC = dv; kq[i] = Tinh(dung(), dv, out m); }
                    if (kq[0].Loi.Count > 0 || kq[1].Loi.Count > 0) continue; n++; if (kq[0].PhuongAnDauChuDao.Exists(delegate(string s) { return s.StartsWith("Nút n"); })) hai++;
                    double them = 0; bool dung1 = true; List<KqDoan>[] vb = { kq[0].Doan.FindAll(delegate(KqDoan d) { return d.VeBom; }), kq[1].Doan.FindAll(delegate(KqDoan d) { return d.VeBom; }) };      // cùng bơm: ống về bơm đánh dấu "cả Q" / "hút" mang thêm QVT
                    for (int i = 0; i < vb[1].Count; i++) { bool ca = kieu == 1 && (dvC.VeBom[i].CaQ || dvC.VeBom[i].Hut); if (Math.Abs(vb[1][i].Q - (ca ? kq[1].Qct + kq[1].QVT : vb[0][i].Q)) > 1e-9) dung1 = false; them += 1.2 * (vb[1][i].DeltaP - vb[0][i].DeltaP); }
                    if (dung1 && Math.Abs(kq[1].PBSp - kq[0].PB - them) <= 1e-12 && kq[1].N == kq[0].N && kq[1].Qct == kq[0].Qct && Math.Abs(kq[1].PB - Math.Max(kq[1].PBSp, kq[1].PBVt)) <= 1e-12) continue; if (kq[1].PB == kq[1].PBVt && kq[1].Qct > kq[0].Qct && kq[1].PBVt > kq[1].PBSp && dvC.VeBom.Exists(delegate(DoanVeBom d) { return d.CaQ || d.Hut; })) { doiPa++; continue; } if (sai++ < 6) Console.WriteLine("SAI hat " + hat + " cach " + cach + " kieu " + kieu + ": " + Tom(kq[1], m) + " PBSp " + kq[1].PBSp + " / " + Tom(kq[0], m));
                }
        Console.WriteLine("Quet16 " + tu + "-" + den + ": " + n + " mang (" + hai + " co hai vi tri nut n), sai " + sai + "; duong hong quyet dinh, ong chung mang Q lon hon nen lay phuong an khac " + doiPa);
    }

    // k19) tỉ số áp sau bơm (PB + P_H) và Q_CT của ½ Q so với giải mạng (số ngưỡng MANG_THIEU, MANG_DU): mạng ngẫu nhiên theo loại khối, rồi mặt bằng giống thật
    static void InK19(string ten, List<double> p, List<double> q)
    {
        if (p.Count == 0) return; p.Sort(); q.Sort(); int n = p.Count; Func<List<double>, double, string> pv = delegate(List<double> a, double t) { return a[Math.Min(n - 1, (int)(t * n))].ToString("0.000"); };
        Func<List<double>, double, bool, string> tl = delegate(List<double> a, double t, bool tren) { return (100.0 * a.FindAll(delegate(double v) { return tren ? v > t : v < t; }).Count / n).ToString("0.0") + " %"; };
        Console.WriteLine(ten + ": " + n + " mang; ap nho nhat " + pv(p, 0) + " giua " + pv(p, 0.5) + " p90 " + pv(p, 0.9) + " p99 " + pv(p, 0.99) + " lon nhat " + p[n - 1].ToString("0.00") + "; < 0,99: " + tl(p, 0.99, false) + ", > 1,2: " + tl(p, 1.2, true) + ", > 1,5: " + tl(p, 1.5, true) + ", > 2: " + tl(p, 2, true) +
            "; Q_CT nho nhat " + pv(q, 0) + " giua " + pv(q, 0.5) + " p99 " + pv(q, 0.99) + ", < 0,99: " + tl(q, 0.99, false));
    }
    public static void K19Ngau(int tu, int den)
    {
        List<double>[] p = { new List<double>(), new List<double>(), new List<double>() }, q = { new List<double>(), new List<double>(), new List<double>() }; int hong = 0;
        for (int hat = tu; hat < den; hat++) foreach (double pl in new double[] { 0, 0.6 })
        {
            B b = MangNgau(hat); if (b.dq.Dau.Count == 0) continue; MangOng m; KetQuaMang k = Tinh(b, DvRv(pl > 0 ? HongRv(pl) : null, false), out m); if (k.Loi.Count > 0 || k.CachGiai != "b212") continue; if (k.LoiMang != "") { hong++; continue; }
            int l = 0; foreach (int[] kv in k.NutKhoi) l = Math.Max(l, kv[3]); p[l].Add((k.PB + k.PH) / (k.PBMang + k.PH)); q[l].Add(k.Qct / k.QctMang);
        }
        InK19("k19 vong don", p[0], q[0]); InK19("k19 nhieu vong, x ngoai vung", p[1], q[1]); InK19("k19 x giua vung", p[2], q[2]); Console.WriteLine("k19 giai mang khong ra: " + hong);
    }
    // vòng chính W × H DN dnV, nhánh DN40/32/25 cách 3 m vào phía trong, mỗi nhánh 3 đầu; cau ống DN dnV nối ngang chia đều; nguồn ở góc hoặc giữa cạnh ngắn; vùng 4 hoặc 6 nhánh ở mọi vị trí dọc cạnh dài
    static B VongThat(double W, double H, int dnV, int cau, bool goc)
    {
        B b = new B(); double y0 = goc ? 0 : H / 2; b.Nguon(-6, y0, 0); b.Ong(0, -6, y0, 0, y0, 100); b.Ong(0, 0, 0, W, 0, dnV); b.Ong(0, 0, H, W, H, dnV); b.Ong(0, W, 0, W, H, dnV); b.Ong(0, 0, y0, 0, H, dnV); if (!goc) b.Ong(0, 0, 0, 0, y0, dnV);
        for (int c = 1; c <= cau; c++) b.Ong(0, W * c / (cau + 1), 0, W * c / (cau + 1), H, dnV);
        for (double x = 1.5; x < W; x += 3) { double x1 = x; for (int c = 1; c <= cau; c++) if (Math.Abs(x - W * c / (cau + 1)) < 0.2) x1 = x + 0.4; b.Chuoi(0, x1, 0, 0, 1, new double[] { 1.5, 3, 3 }, new int[] { 40, 32, 25 }, null); }
        return b;
    }
    public static void K19That()
    {
        foreach (int cau in new int[] { 0, 1, 3 }) foreach (int dnV in new int[] { 65, 80, 100 })
        {
            List<double> p = new List<double>(), q = new List<double>(); double xau = 0; string vd = "";
            foreach (double W in new double[] { 24, 48, 72 }) foreach (double H in new double[] { 12, 24 }) foreach (bool goc in new bool[] { true, false }) foreach (int nh in new int[] { 4, 6 }) for (double x = 0; x + 3 * nh <= W; x += 6)
            {
                DauVaoMang dv = DvRv(null, false); dv.DaGiac = new List<double[]> { new double[] { x, -1 }, new double[] { x + 3 * nh, -1 }, new double[] { x + 3 * nh, 9 }, new double[] { x, 9 } };
                MangOng m; KetQuaMang k = Tinh(VongThat(W, H, dnV, cau, goc), dv, out m); if (k.Loi.Count > 0 || k.CachGiai != "b212") { Console.WriteLine("k19t " + k.CachGiai + " " + Loi(k)); continue; }
                double e = (k.PB + k.PH) / (k.PBMang + k.PH); p.Add(e); q.Add(k.Qct / k.QctMang); if (e > xau) { xau = e; vd = W + "x" + H + (goc ? " goc" : " giua") + " x=" + x + ", " + nh + " nhanh: PB " + k.PB.ToString("0.000") + " / " + k.PBMang.ToString("0.000"); }
            }
            InK19("k19t vong DN" + dnV + ", " + cau + " ong noi ngang", p, q); Console.WriteLine("     nang nhat " + vd);
        }
    }
    // gga) GiaiLuoi trên lưới nhỏ, sức cản từ thường tới cực nhỏ: số lưới không ra, sai số cân bằng nút, sai số cột áp
    public static void QuetGga(int tu, int den, int N, int M)
    {
        foreach (double[] lg in new double[][] { new double[] { -8.57, -5.23 }, new double[] { -10, -4 }, new double[] { -12, -2 }, new double[] { -7, -3 }, new double[] { -9, -8 } }) foreach (int soDau in new int[] { 2, 5 })
        {
            int hong = 0, vong = 0; double cb = 0, nl = 0;
            for (int hat = tu; hat < den; hat++)
            {
                LuoiCon l = LuoiNgau(hat, N, M, soDau * (N / 8), lg[0], lg[1]); double p; KqLuoi k = GiaiLuoi.GiaiTheoQ1(l, 1.2, out p); if (k.Loi != "" || k.SaiSo > GiaiLuoi.SAI_SO_MAX) { hong++; continue; } cb = Math.Max(cb, k.SaiSo); vong = Math.Max(vong, k.SoVong);
                for (int i = 0; i < l.Doan.Count; i++) { int u = l.Doan[i][0], v = l.Doan[i][1]; nl = Math.Max(nl, Math.Abs(k.P[u] - k.P[v] + (l.Z[u] - l.Z[v]) / 100 - l.A[i] * k.Q[i] * Math.Abs(k.Q[i]))); }
            }
            Console.WriteLine("gga lg a " + lg[0] + ".." + lg[1] + ", " + soDau * (N / 8) + " dau: " + (den - tu) + " luoi, khong ra " + hong + ", vong lap max " + vong + ", can bang " + cb.ToString("E1") + ", cot ap " + nl.ToString("E1") + " MPa");
        }
    }
