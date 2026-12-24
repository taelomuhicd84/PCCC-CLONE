// Thu10_SoDo.cs — sơ đồ không gian dàn trên mặt phẳng (SoDoKg.Dung): nét, chữ DN, tên nút, khu vực tính toán, khung ngoài; bản vẽ thử TỔNG HỢP.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class Thu10_SoDo
{
    public static void Chay(ThuKiem k)
    {
        HaiTang(k);
        TenTrenVong(k);
        ChuaTinh(k);
        ChiCoHong(k);
        TachTang(k);
        HaiChoVao(k);
        TrucTuNoi(k);
        MangLon(k);
    }

    static void Ong(DuLieuQuet q, int t, double x1, double y1, double x2, double y2, int dn)
    {
        DoanTho d = new DoanTho(); d.Khoa = "H" + q.Doan.Count + "#0"; d.Tang = t; d.X1 = x1; d.Y1 = y1; d.X2 = x2; d.Y2 = y2; d.Dn = dn; d.NguonDn = dn > 0 ? "xdata" : ""; q.Doan.Add(d);
    }

    // trục dài theo y từ (x0, 0), nhánh hai bên mỗi 3 m, mỗi bên 3 đầu cách 3 m (DN32 rồi DN25)
    static void Xuong(DuLieuQuet q, int t, double x0, int nhanh, int dnTruc)
    {
        Ong(q, t, x0, 0, x0, nhanh * 3, dnTruc);
        for (int i = 1; i <= nhanh; i++)
            foreach (int b in new int[] { -1, 1 })
            {
                Ong(q, t, x0, i * 3, x0 + b * 3, i * 3, 32); Ong(q, t, x0 + b * 3, i * 3, x0 + b * 9, i * 3, 25);
                for (int j = 1; j <= 3; j++) { DauTho d = new DauTho(); d.Handle = "D" + q.Dau.Count; d.Tang = t; d.X = x0 + b * j * 3; d.Y = i * 3; d.Huong = b > 0 ? 1 : 0; q.Dau.Add(d); }
            }
    }

    static void Tang(DuLieuQuet q, int chi, double san) { TangQuet t = new TangQuet(); t.Chi = chi; t.Ten = "Tầng " + (chi + 1); t.CaoSan = san; t.CaoOng = 3; q.Tang.Add(t); }

    static DauVaoMang Dv()
    {
        DauVaoMang dv = new DauVaoMang(); dv.Nhom = "1"; dv.I = 0.08; dv.Qmin = 10; dv.Smin = 60; dv.TPhut = 60; dv.LMax = 4; dv.KMacDinh = 0.42; dv.QBomChon = 41; dv.HBomChon = 72; dv.VBeChon = 123;
        return dv;
    }

    static DuLieuQuet HaiTangQuet(double dai)
    {
        DuLieuQuet q = new DuLieuQuet(); Tang(q, 0, 0); Tang(q, 1, 4);
        Ong(q, 0, 0, 0, dai, 0, 100); Xuong(q, 1, dai, 8, 80);
        for (int t = 0; t < 2; t++) { OngDungTho o = new OngDungTho(); o.Handle = "R" + t; o.Tang = t; o.X = dai; o.Y = 0; o.Ten = "OD1"; o.Dn = 100; q.OngDung.Add(o); }
        q.Nguon = new double[] { 0, 0, 0 };
        return q;
    }

    static int Dem(HinhPhang h, string lop) { return h.Net.FindAll(n => n.Lop == "PCCC_TT_SD_" + lop).Count; }
    static List<ChuPhang> ChuLop(HinhPhang h, string lop) { return h.Chu.FindAll(t => t.Lop == "PCCC_TT_SD_" + lop); }
    static bool CoChu(HinhPhang h, string con) { return h.Chu.Exists(t => t.Chu.Contains(con)); }

    // mạch vòng, nửa dài đổi cỡ ở góc: chữ cái trên sơ đồ là các nút của đường trong bảng hồ sơ, không phải đường ngắn nhất về nguồn
    static void TenTrenVong(ThuKiem k)
    {
        DuLieuQuet q = new DuLieuQuet(); Tang(q, 0, 0); q.Nguon = new double[] { 0, -10, 0 };
        Ong(q, 0, 0, -10, 0, 0, 100); Ong(q, 0, 0, 0, 0, 24, 100); Ong(q, 0, 0, 0, 40, 0, 80); Ong(q, 0, 40, 0, 40, 24, 65); Ong(q, 0, 40, 24, 0, 24, 65); Ong(q, 0, 0, 24, 0, 48, 80);
        for (int i = 1; i <= 8; i++) for (int b = -1; b <= 1; b += 2)
            {
                Ong(q, 0, 0, 24 + 3 * i, 9 * b, 24 + 3 * i, 32);
                for (int j = 1; j <= 3; j++) { DauTho d = new DauTho(); d.Handle = "D" + q.Dau.Count; d.X = 3 * j * b; d.Y = 24 + 3 * i; q.Dau.Add(d); }
            }
        DauVaoMang dv = Dv(); MangOng m = DungDoThi.Dung(q, dv); KetQuaMang kq = GiaiMang.Giai(m, dv); TrinhBayTl.DatTenNut(m, kq);
        PhepChieu pc = PhepChieu.TrucDoDeu(); HinhPhang h = SoDoKg.Dung(m, kq, dv, pc, MoHinhThuyLuc.DzTangTuDong(m, pc), 0.25);
        List<string> ten = ChuLop(h, "NUT").ConvertAll(t => t.Chu); KqNut goc = kq.Nut.Find(n => n.Nut >= 0 && Math.Abs(m.Nut[n.Nut].X - 40) < 0.01 && Math.Abs(m.Nut[n.Nut].Y) < 0.01);
        k.Dung("SD tên nút theo đường bảng hồ sơ (nửa vòng bất lợi)", kq.Loi.Count == 0 && goc != null && char.IsLetter(goc.Nhan[0]) && ten.Contains(goc.Nhan) && new HashSet<string>(ten).Count == ten.Count, (goc == null ? "?" : goc.Nhan) + " | " + string.Join(" ", ten.ToArray()));
    }

    static void HaiTang(ThuKiem k)
    {
        DauVaoMang dv = Dv(); MangOng m = DungDoThi.Dung(HaiTangQuet(60), dv); KetQuaMang kq = GiaiMang.Giai(m, dv);
        if (!k.Dung("SD hai tầng tính không lỗi", kq.Loi.Count == 0, kq.Loi.Count > 0 ? kq.Loi[0] : "")) return;
        PhepChieu pc = PhepChieu.TrucDoDeu(); double dz = MoHinhThuyLuc.DzTangTuDong(m, pc);
        HinhPhang h = SoDoKg.Dung(m, kq, dv, pc, dz, 0.25);
        LopPhang to = h.Lop["PCCC_TT_SD_ONG_DN80"], nho = h.Lop["PCCC_TT_SD_ONG_DN25"];
        k.Dung("SD ống đỏ, ≥ DN65 nét 0,30, nhánh nét mảnh", to.Mau == 1 && to.Net == 30 && nho.Mau == 1 && nho.Net < 20);
        k.Dung("SD ống đứng nối tầng: phần kéo dài nét đứt", Dem(h, "NOI_TANG") == 2 && h.Lop["PCCC_TT_SD_NOI_TANG"].Dut); // 1 trên mạng + 1 ở bảng ký hiệu
        string de = ""; for (int i = 0; i < h.Chu.Count; i++) for (int j = i + 1; j < h.Chu.Count; j++) if (De(h.Chu[i], h.Chu[j])) de += h.Chu[i].Chu + " / " + h.Chu[j].Chu + "; ";
        k.Dung("SD không hai chữ nào đè nhau (" + h.Chu.Count + " chữ)", de == "", de);
        int dn100 = ChuLop(h, "CHU_DN").FindAll(t => t.Chu == "DN100").Count;
        k.Dung("SD DN100: dãy 60 m lặp chữ, không ghi từng mét", dn100 >= 4 && dn100 <= 12, dn100 + " chữ");
        k.Dung("SD chữ DN đọc xuôi", ChuLop(h, "CHU_DN").TrueForAll(t => t.Goc > -Math.PI / 2 - 1e-9 + 0.04 && t.Goc < Math.PI / 2 + 0.06));

        // tên nút: có đầu chủ đạo, có nguồn, không có đầu của nhánh khác
        HashSet<string> ten = new HashSet<string>(); foreach (ChuPhang t in ChuLop(h, "NUT")) ten.Add(t.Chu);
        string nhNguon = kq.Nut.Find(n => n.Nut == m.NutNguon).Nhan; NutMang cd = m.Nut[kq.DauChuDao]; string la = "";
        foreach (KqNut n in kq.Nut) if (n.Nut >= 0 && m.Nut[n.Nut].Loai == LoaiNut.DauPhun && Math.Abs(m.Nut[n.Nut].Y - cd.Y) > 0.1 && ten.Contains(n.Nhan)) la += n.Nhan + " ";
        k.Dung("SD tên nút chỉ trên đường chủ đạo", ten.Contains(kq.Nut.Find(n => n.Nut == kq.DauChuDao).Nhan) && ten.Contains(nhNguon) && la == "", string.Join(" ", new List<string>(ten).ToArray()) + " | lạ " + la);

        // mây: cung lồi ra ngoài, ôm mọi đầu hoạt động
        NetPhang may = h.Net.Find(n => n.Lop == "PCCC_TT_SD_VUNG"); bool om = may != null && may.Kin && may.Dinh.TrueForAll(d => d[2] > 0);
        double s2 = 0; if (om) for (int i = 0; i < may.Dinh.Count; i++) { double[] a = may.Dinh[i], b = may.Dinh[(i + 1) % may.Dinh.Count]; s2 += a[0] * b[1] - a[1] * b[0]; }
        foreach (int i in kq.DauHoatDong) { NutMang n = m.Nut[i]; double u, v; pc.Chieu(n.X, n.Y, n.Z + dz, out u, out v); om &= om && Trong(may.Dinh, u, v); }
        k.Dung("SD mây khoanh khu vực tính toán ôm mọi đầu hoạt động", om && s2 > 0);
        k.Dung("SD chữ dẫn khu vực, đầu chủ đạo", CoChu(h, "KHU VỰC TÍNH TOÁN THỦY LỰC") && CoChu(h, kq.N + " đầu phun") && CoChu(h, "ĐẦU PHUN CHỦ ĐẠO"));
        k.Dung("SD tiêu đề sprinkler", ChuLop(h, "TIEU_DE").Count == 1 && ChuLop(h, "TIEU_DE")[0].Chu.EndsWith("TỰ ĐỘNG SPRINKLER"));
        k.Dung("SD khung bơm theo ChonBom", CoChu(h, "CHÍNH: Q = 41 l/s; H = 72") && CoChu(h, "BÙ ÁP: Q = 2 l/s; H = 82") && CoChu(h, "V = 123 m³"));
        List<ChuPhang> kh = ChuLop(h, "KY_HIEU");
        k.Dung("SD bảng ký hiệu chỉ gồm thứ có trên sơ đồ, đúng số", kh.Exists(t => t.Chu.EndsWith("HƯỚNG LÊN")) && kh.FindAll(t => t.Chu == "24").Count == 2 && !kh.Exists(t => t.Chu.Contains("TỦ") || t.Chu.Contains("NGANG") || t.Chu.Contains("CHƯA CÓ")));
        k.Dung("SD tên tầng + cao độ", CoChu(h, "TẦNG 2 (+4,000)") && CoChu(h, "TẦNG 1 (+0,000)") && !CoChu(h, "TẦNG TẦNG"));
        k.Dung("SD phòng bơm + bể", CoChu(h, "PHÒNG BƠM") && CoChu(h, "BỂ NƯỚC") && Dem(h, "ONG_VE_BOM") == 1);

        // cạnh ảo của nguồn thêm: không vẽ thành ống, nhưng nguồn thêm vẫn có đường về bơm
        int truoc = 0; foreach (NetPhang n in h.Net) if (n.Lop.StartsWith("PCCC_TT_SD_ONG_DN")) truoc++;
        DoanMang ao = new DoanMang(); ao.Id = m.Doan.Count; ao.Tu = m.NutNguon; ao.Toi = kq.DauChuDao; ao.Dn = 100; ao.L = 0.001; ao.Khoa = MangOng.KHOA_NGUON_AO; m.Doan.Add(ao); m.Nut[ao.Tu].Ke.Add(ao.Id); m.Nut[ao.Toi].Ke.Add(ao.Id);
        HinhPhang h2 = SoDoKg.Dung(m, kq, dv, pc, dz, 0.25); int sau = 0; foreach (NetPhang n in h2.Net) if (n.Lop.StartsWith("PCCC_TT_SD_ONG_DN")) sau++;
        k.Dung("SD cạnh KHOA_NGUON_AO không vẽ", truoc == sau && Dem(h2, "ONG_VE_BOM") == 2, truoc + " / " + sau);
        k.Dung("SD khung 3D cũng không vẽ cạnh ảo", MoHinhThuyLuc.Tao(m, kq, 0).Net.Count == m.Doan.Count - 1 && MoHinhThuyLuc.Tao(m, null, 0).Net.Count == m.Doan.Count - 1);

        using (MemoryStream ms = new MemoryStream(VeGdi.Png(h, 1200, 1200))) using (Bitmap b = new Bitmap(ms))
        {
            int doo = 0, luc = 0; double[] hop = h.Hop();
            for (int y = 0; y < b.Height; y += 2) for (int x = 0; x < b.Width; x += 2) { Color c = b.GetPixel(x, y); if (c.R > 200 && c.G < 90 && c.B < 90) doo++; if (c.G > c.R + 50 && c.G > c.B + 50) luc++; }
            k.Dung("SD ảnh PNG: ống đỏ, chữ lục, vừa khít hình", doo > 200 && luc > 20 && Math.Max(b.Width, b.Height) >= 1199 && Math.Abs((double)(b.Width - 30) / (b.Height - 30) - (hop[2] - hop[0]) / (hop[3] - hop[1])) < 0.02, doo + " " + luc + " " + b.Width + "x" + b.Height);
        }
    }

    static void ChuaTinh(ThuKiem k)
    {
        DuLieuQuet q = HaiTangQuet(20); q.Doan[1].Dn = 0; // trục tầng 2 thiếu DN
        MangOng m = DungDoThi.Dung(q, Dv());
        HinhPhang h = SoDoKg.Dung(m, null, null, PhepChieu.TrucDoXien(45, 0.5), 10, 0);
        k.Dung("SD chưa tính: có ống, không vùng, không tên nút, không khung bơm", Dem(h, "ONG_DN25") > 0 && Dem(h, "VUNG") == 0 && ChuLop(h, "NUT").Count == 0 && ChuLop(h, "THONG_SO_BOM").Count == 0);
        k.Dung("SD ống thiếu DN khác màu + có trong bảng ký hiệu", h.Lop["PCCC_TT_SD_ONG_THIEU_DN"].Mau != 1 && CoChu(h, "CHƯA CÓ ĐƯỜNG KÍNH"));
        k.Dung("SD mạng rỗng ⇒ hình rỗng", SoDoKg.Dung(new MangOng(), null, null, PhepChieu.TrucDoDeu(), 0, 0).Net.Count == 0);
    }

    static void ChiCoHong(ThuKiem k)
    {
        DuLieuQuet q = new DuLieuQuet(); Tang(q, 0, 0); Ong(q, 0, 0, 0, 30, 0, 80);
        HongTho t = new HongTho(); t.Handle = "T1"; t.X = 30; t.Y = 0; t.Dn = 50; q.Hong.Add(t); q.NguonHong = new double[] { 0, 0, 0 };
        HinhPhang h = SoDoKg.Dung(DungDoThi.Dung(q, Dv()), null, null, PhepChieu.TrucDoDeu(), 0, 0);
        double[] b = h.Hop();
        k.Dung("SD chỉ có họng: tiêu đề vách tường, có tủ, số hữu hạn", ChuLop(h, "TIEU_DE").Count == 1 && ChuLop(h, "TIEU_DE")[0].Chu.EndsWith("CHỮA CHÁY VÁCH TƯỜNG") && CoChu(h, "TỦ CHỮA CHÁY") && !CoChu(h, "ĐẦU PHUN") && b[2] - b[0] > 10 && b[2] - b[0] < 1e4);
    }

    // chỗ vào 1 ống DN100 ở (0; 0), chỗ vào 2 ống DN65 ở (30; 20): đoạn về bơm của mỗi chỗ mang cỡ ống của chính nó, mỗi chỗ một cụm van
    static void HaiChoVao(ThuKiem k)
    {
        DuLieuQuet q = new DuLieuQuet(); Tang(q, 0, 0); Ong(q, 0, 0, 0, 30, 0, 100); Ong(q, 0, 30, 0, 30, 20, 65); Ong(q, 0, 15, 0, 15, 6, 32);
        DauTho d = new DauTho(); d.Handle = "D0"; d.X = 15; d.Y = 6; q.Dau.Add(d); q.Nguon = new double[] { 0, 0, 0 }; q.NguonThem.Add(new double[] { 30, 20, 0 });
        MangOng m = DungDoThi.Dung(q, Dv()); PhepChieu pc = PhepChieu.TrucDoDeu(); HinhPhang h = SoDoKg.Dung(m, null, null, pc, 0, 0.25);
        List<NetPhang> ve = h.Net.FindAll(n => n.Lop == "PCCC_TT_SD_ONG_VE_BOM");
        k.Dung("SD hai chỗ nước vào: đoạn về bơm ghi cỡ ống của chỗ đó", ve.Count == 2 && ChuDoc(h, ve[0]) == "DN100" && ChuDoc(h, ve[1]) == "DN65", ve.Count + " đường: " + string.Join(" / ", ve.ConvertAll(n => ChuDoc(h, n)).ToArray()));
        ChuPhang ten = h.Chu.Find(t => t.Chu.StartsWith("NGUỒN CẤP NƯỚC")), so = ten == null ? null : h.Chu.Find(t => t != ten && t.Lop == ten.Lop && Math.Abs(t.V - ten.V) < 1e-9);
        k.Dung("SD hai chỗ nước vào: hai ký hiệu cụm van, bảng ghi 2", Dem(h, "NGUON") == 3 && so != null && so.Chu == "2", Dem(h, "NGUON") + " ký hiệu (gồm 1 ở bảng), bảng ghi " + (so == null ? "?" : so.Chu)); // 2 trên mạng + 1 ở bảng ký hiệu
    }

    // chữ DN nằm dọc đoạn đầu (từ chỗ nước vào ra ngoài mặt bằng) của một đường về bơm; chữ cao 0,25 đặt cách nét 0,85 lần cao
    static string ChuDoc(HinhPhang h, NetPhang n)
    {
        double[] a = n.Dinh[0], b = n.Dinh[1]; double dx = b[0] - a[0], dy = b[1] - a[1], l = Math.Sqrt(dx * dx + dy * dy); string s = "";
        foreach (ChuPhang t in ChuLop(h, "CHU_DN"))
        {
            double doc = ((t.U - a[0]) * dx + (t.V - a[1]) * dy) / l, ngang = Math.Abs((t.U - a[0]) * dy - (t.V - a[1]) * dx) / l;
            if (doc > 0 && doc < l && ngang < 0.25 && !s.Contains(t.Chu)) s += (s == "" ? "" : ",") + t.Chu;
        }
        return s;
    }

    // tầng 2 không vẽ ký hiệu ống đứng ⇒ máy tự nối; tên nội bộ của trục tự nối không phải tên trục trên bản vẽ
    static void TrucTuNoi(ThuKiem k)
    {
        DuLieuQuet q = HaiTangQuet(2); q.OngDung.Clear();
        MangOng m = DungDoThi.Dung(q, Dv()); HinhPhang h = SoDoKg.Dung(m, null, null, PhepChieu.TrucDoDeu(), 10, 0.25);
        k.Dung("SD ống đứng tự nối: không in tên nội bộ lên sơ đồ, khung 3D", m.Doan.Exists(x => x.Khoa.StartsWith("dung:tự nối ")) && !CoChu(h, "tự nối") && !MoHinhThuyLuc.Tao(m, null, 0).Nhan.Exists(n => n.Chu.Contains("tự nối")),
            m.Doan.FindAll(x => x.OngDung).Count + " ống đứng; chữ: " + string.Join(", ", ChuLop(h, "KHAC").ConvertAll(t => t.Chu).ToArray()));
        MangOng g = new MangOng(); NutMang u = new NutMang();
        foreach (string khoa in new string[] { "dung:tự nối Tầng 3#1", "dung:OD1#0" }) { DoanMang x = new DoanMang(); x.Id = g.Doan.Count; x.Khoa = khoa; g.Doan.Add(x); u.Ke.Add(x.Id); }
        k.Chu("SD nút có cả ống tự nối và trục thật: ghi tên trục thật", MoHinhThuyLuc.TenOngDung(g, u), "OD1");
    }

    // hai tầng 60 × 20 m: nâng đủ để không chồng nhau trên hình, nhưng ít hơn cả độ cao hình chiếu
    static void TachTang(ThuKiem k)
    {
        DuLieuQuet q = new DuLieuQuet(); Tang(q, 0, 0); Tang(q, 1, 4);
        for (int t = 0; t < 2; t++) { Ong(q, t, 0, 0, 60, 0, 80); Ong(q, t, 60, 0, 60, 20, 80); Ong(q, t, 60, 20, 0, 20, 80); Ong(q, t, 0, 20, 0, 0, 80); }
        q.Nguon = new double[] { 0, 0, 0 };
        MangOng m = DungDoThi.Dung(q, Dv());
        double dz = MoHinhThuyLuc.DzTangTuDong(m, PhepChieu.TrucDoDeu()); // dải đứng dày nhất của hình bình hành = 20 m, trừ 4 m chênh sàn, + 2 m
        k.SoTuyetDoi("SD nâng tầng tự động vừa đủ hết chồng", dz, 18, 1.5);
    }

    static void MangLon(ThuKiem k)
    {
        DuLieuQuet q = new DuLieuQuet(); Tang(q, 0, 0);
        for (int i = 0; i < 6; i++) { Xuong(q, 0, i * 20, 28, 80); Ong(q, 0, i * 20, 0, i * 20 + 20, 0, 100); }
        q.Nguon = new double[] { 0, 0, 0 };
        MangOng m = DungDoThi.Dung(q, Dv());
        Stopwatch w = Stopwatch.StartNew(); HinhPhang h = SoDoKg.Dung(m, null, null, PhepChieu.TrucDoDeu(), 0, 0.25); w.Stop();
        k.Dung("SD " + q.Dau.Count + " đầu phun dàn ≤ 2 s", q.Dau.Count > 1000 && w.ElapsedMilliseconds < 2000 && h.Chu.Count > 200, w.ElapsedMilliseconds + " ms, " + h.Chu.Count + " chữ");
        Console.WriteLine("SD lon: " + w.ElapsedMilliseconds + " ms, " + h.Net.Count + " net, " + h.Chu.Count + " chu");
    }

    static bool Trong(List<double[]> d, double u, double v)
    {
        bool t = false;
        for (int i = 0, j = d.Count - 1; i < d.Count; j = i++) if ((d[i][1] > v) != (d[j][1] > v) && u < (d[j][0] - d[i][0]) * (v - d[i][1]) / (d[j][1] - d[i][1]) + d[i][0]) t = !t;
        return t;
    }

    // hai ô chữ (thu 5 %) giao nhau: trục tách
    static bool De(ChuPhang a, ChuPhang b)
    {
        double[][] p = Goc4(a), q = Goc4(b);
        foreach (double g in new double[] { a.Goc, a.Goc + Math.PI / 2, b.Goc, b.Goc + Math.PI / 2 })
        {
            double a0 = 1e99, a1 = -1e99, b0 = 1e99, b1 = -1e99, c = Math.Cos(g), s = Math.Sin(g);
            foreach (double[] x in p) { double t = x[0] * c + x[1] * s; a0 = Math.Min(a0, t); a1 = Math.Max(a1, t); }
            foreach (double[] x in q) { double t = x[0] * c + x[1] * s; b0 = Math.Min(b0, t); b1 = Math.Max(b1, t); }
            if (a1 <= b0 || b1 <= a0) return false;
        }
        return true;
    }

    static double[][] Goc4(ChuPhang t)
    {
        double w = HinhPhang.RongChu(t.Chu, t.Cao), c = Math.Cos(t.Goc), s = Math.Sin(t.Goc), x0 = -(t.Can + 1) * w / 2 + 0.025 * w, x1 = x0 + 0.95 * w, y = 0.47 * t.Cao;
        return new double[][] { new double[] { t.U + x0 * c - y * s, t.V + x0 * s + y * c }, new double[] { t.U + x1 * c - y * s, t.V + x1 * s + y * c }, new double[] { t.U + x1 * c + y * s, t.V + x1 * s - y * c }, new double[] { t.U + x0 * c + y * s, t.V + x0 * s - y * c } };
    }
}
