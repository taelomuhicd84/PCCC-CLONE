    public static void RvK2(int tu, int den)
    {
        int n = 0, khac = 0, lat = 0, cayVong = 0, cayQua = 0, cay = 0; double xau = 0, xauC = 0; string vd = "", vl = "", vc = "";
        for (int hat = tu; hat < den; hat++)
        {
            Func<int, KetQuaMang> giai = delegate(int luon) { DauVaoMang dv = DvX(hat, true, luon); MangOng m; return Tinh(RiengV(hat), dv, out m); }; KetQuaMang a = giai(0), g = giai(1); if (a.Loi.Count + g.Loi.Count > 0) continue;
            bool vongRieng = (a.ThayRc ?? "").Contains("½ QVT");
            if (a.CachGiai == "cay") { cay++; if (vongRieng) { cayVong++; double t = (a.PB + a.PH) / (g.PB + g.PH); if (t > 1.5) cayQua++; if (t > xauC) { xauC = t; vc = "hat " + hat + " PB " + F4(a.PB) + " / giai mang " + F4(g.PB); } } continue; }
            if (a.LoiMang != "") continue; n++; double e = Math.Abs(a.PBMang / g.PB - 1); if (e > 1e-9) { khac++; if (e > xau) { xau = e; vd = "hat " + hat + ": K19 in giai mang " + F4(a.PBMang) + ", chon giai mang ra " + F4(g.PB) + " (PB 1/2Q " + F4(a.PB) + ")"; } }
            Func<double, int> kl = delegate(double pm) { double ap = a.PB + a.PH, am = pm + a.PH; return ap < 0.99 * am || a.Qct < 0.99 * a.QctMang ? -1 : ap > 1.5 * am ? 1 : 0; }; if (kl(a.PBMang) != kl(g.PB)) { lat++; if (vl == "") vl = "hat " + hat + ": ket luan K19 " + kl(a.PBMang) + ", dung phai " + kl(g.PB) + " (PB " + F4(a.PB) + ", in " + F4(a.PBMang) + ", that " + F4(g.PB) + ", PH " + F4(a.PH) + ")"; }
        }
        Console.WriteLine("RvK2 hong rieng, sprinkler vong: " + n + " mang, so 'giai mang' K19 khac so giai mang that " + khac + ", lon nhat " + (100 * xau).ToString("0.0") + " % (" + vd + "); ket luan K19 doi " + lat + " " + vl); Console.WriteLine("  sprinkler cay " + cay + ", vong hong rieng dung 1/2 QVT " + cayVong + " (khong co K19), cao hon 1,5 lan " + cayQua + ", lon nhat " + xauC.ToString("0.00") + " " + vc);
    }
