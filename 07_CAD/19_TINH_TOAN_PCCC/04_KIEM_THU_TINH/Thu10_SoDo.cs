// Thu10_SoDo.cs — sơ đồ không gian dàn trên mặt phẳng (SoDoKg.Dung): nét, chữ DN, tên nút, khu vực tính toán, khung ngoài; bản vẽ thử TỔNG HỢP.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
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
        HaiMach(k);
        TuSatNhau(k);
        ViTriVe(k);
        TrucTuNoi(k);
        MangLon(k);
        MaiKeoCap(k);
        XoayTang(k);
        HaiKhungMotTang(k);
        XaVaTiep(k);
        MayVuong(k);
    }

    // ống xả ở cuối mạng và họng tiếp nước vẽ sẵn trên mặt bằng, nhận bằng chữ: không lẫn nhau, sơ đồ vẽ đúng chỗ; không vẽ sẵn thì ống xả rẽ ở phía mạng của cụm van (TCVN 7336:2021 5.5.7)
    static void XaVaTiep(ThuKiem k)
    {
        k.Dung("SD chữ chỉ ống xả", NhanDang.LoaiNuoc("DN50 XẢ VỀ HỐ GA") == "xa" && NhanDang.LoaiNuoc("VAN XẢ KHÍ") == "" && NhanDang.LoaiNuoc("HỌNG TIẾP NƯỚC") == "tiep_nuoc");
        DuLieuQuet q = new DuLieuQuet(); Tang(q, 0, 0); Xuong(q, 0, 0, 6, 80); Ong(q, 0, 0, 18, 0, 20, 50); Ong(q, 0, 0, 1, -3, 1, 80); q.Nguon = new double[] { 0, 0, 0 };
        q.Chu.Add(new ChuTho { X = 1, Y = 21, Chu = "XẢ VỀ HỐ GA", Loai = "xa" }); q.Chu.Add(new ChuTho { X = -4, Y = 2, Chu = "HỌNG TIẾP NƯỚC", Loai = "tiep_nuoc" });
        MangOng m = DungDoThi.Dung(q, Dv()); NutMang x = NutTai(m, 0, 20, 0), t = NutTai(m, -3, 1, 0); PhepChieu pc = PhepChieu.TrucDoDeu(); double u, v;
        k.Dung("SD nhận ống xả và họng tiếp nước bằng chữ", x != null && t != null && m.Xa.Count == 1 && m.Xa[0] == x.Id && m.TiepNuoc.Count == 1 && m.TiepNuoc[0] == t.Id, string.Join(" ", m.Xa) + " | " + string.Join(" ", m.TiepNuoc));
        HinhPhang h = SoDoKg.Dung(m, null, null, pc, 0, 0.25); pc.Chieu(0, 20, 3, out u, out v); k.Dung("SD ống xả vẽ tiếp từ đầu ống ở cuối mạng", TuNut(h, u, v) && CoChu(h, "XẢ VỀ HỐ GA"));
        q.Doan.RemoveAll(d => d.Dn == 50); q.Chu.RemoveAt(0); m = DungDoThi.Dung(q, Dv()); DauVaoMang bd = Dv(); bd.ViTriBdk = "nguon"; h = SoDoKg.Dung(m, null, bd, pc, 0, 0.25);
        pc.Chieu(0, 0, 3, out u, out v); KhoiPhang van = h.Khoi.Find(y => y.Ten == "VAN_BAO_DONG" && Math.Abs(y.U - u) < 5); ChuPhang c = h.Chu.Find(y => y.Chu.Contains("XẢ VỀ HỐ GA"));
        k.Dung("SD không có ống xả trên mặt bằng: rẽ trên cụm van, phía mạng", c != null && van != null && h.Net.Exists(n => n.Dinh.Count >= 2 && Math.Abs(n.Dinh[0][0] - van.U) < 0.1 && n.Dinh[0][1] > van.V && Math.Abs(n.Dinh[1][1] - n.Dinh[0][1]) < 1e-6 && Math.Abs(n.Dinh[1][0] - van.U) > 0.5), van == null ? "không có van" : "van " + van.U + " " + van.V);
    }

    // mây trên mặt bằng: cạnh vuông góc, ôm đúng các đầu hoạt động, không lấy đầu không tính
    static void MayVuong(ThuKiem k)
    {
        DuLieuQuet q = new DuLieuQuet(); Tang(q, 0, 0); Xuong(q, 0, 0, 6, 80); q.Nguon = new double[] { 0, 0, 0 };
        foreach (DoanTho d in q.Doan) if (d.Y1 == 15 && d.Y2 == 15 && d.X2 > 0) { d.Y1 += 0.2; d.Y2 += 0.2; } foreach (DauTho d in q.Dau) if (d.Y == 15 && d.X > 0) d.Y += 0.2; // hàng 5 nửa phải lệch 0,2 m vẫn là một hàng
        MangOng m = DungDoThi.Dung(q, Dv()); KetQuaMang kq = new KetQuaMang();
        foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun && (n.Y > 14 || n.Y > 11 && n.X < 0)) kq.DauHoatDong.Add(n.Id); // hàng 5, 6 đủ; hàng 4 nửa trái
        kq.N = kq.DauHoatDong.Count; kq.DauChuDao = m.Nut.Find(n => n.Loai == LoaiNut.DauPhun && n.Y > 17 && n.X > 8).Id; HinhPhang h = SoDoKg.MatBang(m, kq, 0.25, new List<double[]>());
        NetPhang may = h.Net.Find(n => n.Lop == "PCCC_TT_SD_VUNG" && n.Kin); string sai = may == null ? "không có mây" : "";
        if (may != null)
        {
            foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun && Trong(may.Dinh, n.X, n.Y) != kq.DauHoatDong.Contains(n.Id)) sai += n.X + "," + n.Y + " ";
            foreach (NutMang n in m.Nut) if (kq.DauHoatDong.Contains(n.Id)) for (int i = 0; i < may.Dinh.Count; i++)
                    {
                        double[] a = may.Dinh[i], b = may.Dinh[(i + 1) % may.Dinh.Count]; // cạnh song song trục
                        double dx = Math.Max(0, Math.Abs(n.X - (a[0] + b[0]) / 2) - Math.Abs(a[0] - b[0]) / 2), dy = Math.Max(0, Math.Abs(n.Y - (a[1] + b[1]) / 2) - Math.Abs(a[1] - b[1]) / 2); if (dx + dy < 0.3) sai += "sát đầu " + n.X + "," + n.Y + " ";
                    }
            for (int i = 0; i < may.Dinh.Count; i++) { double[] a = may.Dinh[i], b = may.Dinh[(i + 1) % may.Dinh.Count]; if (Math.Min(Math.Abs(a[0] - b[0]), Math.Abs(a[1] - b[1])) > 1e-6) sai += "xiên " + i + " "; }
        }
        k.Dung("SD mây mặt bằng vuông góc, đúng " + kq.N + " đầu hoạt động", kq.N == 15 && sai == "", sai);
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
    static int DemKhoi(HinhPhang h, string ten) { return h.Khoi.FindAll(x => x.Ten == ten).Count; }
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
        k.Dung("SD khung bơm theo ChonBom", CoChu(h, "ĐỘNG CƠ ĐIỆN, LƯU LƯỢNG: Q = 41 l/s; H = 72 m.c.n") && CoChu(h, "ĐỘNG CƠ DIESEL, LƯU LƯỢNG: Q = 41 l/s; H = 72 m.c.n") && CoChu(h, "BÙ ÁP, LƯU LƯỢNG: Q = 2 l/s; H = 82 m.c.n") && CoChu(h, "BỂ NƯỚC PCCC: V = 123 m³"));
        List<ChuPhang> kh = ChuLop(h, "KY_HIEU");
        k.Dung("SD bảng ký hiệu chỉ gồm thứ có trên sơ đồ, không cột số lượng", kh.Exists(t => t.Chu.Contains("HƯỚNG LÊN")) && kh.Exists(t => t.Chu.Contains("HƯỚNG XUỐNG")) && !kh.Exists(t => t.Chu.Contains("TỦ") || t.Chu.Contains("NGANG") || t.Chu.Contains("CHƯA CÓ") || t.Chu == "24"), string.Join(" | ", kh.ConvertAll(t => t.Chu).ToArray()));
        k.Dung("SD ký hiệu là block: đủ đầu phun (+ 1 ở bảng), van xả khí ở điểm cao, không tủ", DemKhoi(h, "DAU_LEN") == 25 && DemKhoi(h, "DAU_XUONG") == 25 && DemKhoi(h, "VAN_XA_KHI") == 2 && DemKhoi(h, "TU_1") == 0 && !CoChu(h, "CHI TIẾT C"));
        k.Dung("SD ống liền: mỗi nhánh 9 m một nét DN25, nét to có bề rộng", Dem(h, "ONG_DN25") == 16 && h.Net.Find(n => n.Lop == "PCCC_TT_SD_ONG_DN80").Day > h.Net.Find(n => n.Lop == "PCCC_TT_SD_ONG_DN25").Day, Dem(h, "ONG_DN25") + " nét DN25");
        k.Dung("SD tên tầng + cao độ", CoChu(h, "TẦNG 2 (+4,000)") && CoChu(h, "TẦNG 1 (+0,000)") && !CoChu(h, "TẦNG TẦNG"));
        k.Dung("SD phòng bơm + bể", CoChu(h, "PHÒNG BƠM PCCC") && CoChu(h, "BỂ NƯỚC NGẦM PCCC 123 m³") && DemKhoi(h, "VAN_GIAM_SAT") == 2 && DemKhoi(h, "CONG_TAC_DONG") == 2 && DemKhoi(h, "HONG_LAY") == 2 && CoChu(h, "XẢ VỀ HỐ GA"));
        DauVaoMang bd = Dv(); bd.ViTriBdk = "nguon"; HinhPhang hb = SoDoKg.Dung(m, kq, bd, pc, dz, 0.25, false);
        k.Dung("SD van báo động ở nguồn, tắt phần ghi kết quả", DemKhoi(hb, "VAN_BAO_DONG") == 2 && DemKhoi(hb, "CONG_TAC_DONG") == 0 && Dem(hb, "VUNG") == 0 && ChuLop(hb, "NUT").Count == 0 && ChuLop(hb, "THONG_SO_BOM").Count == 5);

        // cạnh ảo của nguồn thêm: không vẽ thành ống, nhưng nguồn thêm vẫn có đường về bơm
        int truoc = 0; foreach (NetPhang n in h.Net) if (n.Lop.StartsWith("PCCC_TT_SD_ONG_DN")) truoc++;
        DoanMang ao = new DoanMang(); ao.Id = m.Doan.Count; ao.Tu = m.NutNguon; ao.Toi = kq.DauChuDao; ao.Dn = 100; ao.L = 0.001; ao.Khoa = MangOng.KHOA_NGUON_AO; m.Doan.Add(ao); m.Nut[ao.Tu].Ke.Add(ao.Id); m.Nut[ao.Toi].Ke.Add(ao.Id);
        HinhPhang h2 = SoDoKg.Dung(m, kq, dv, pc, dz, 0.25); int sau = 0; foreach (NetPhang n in h2.Net) if (n.Lop.StartsWith("PCCC_TT_SD_ONG_DN")) sau++;
        k.Dung("SD cạnh KHOA_NGUON_AO không vẽ", truoc == sau && DemKhoi(h2, "VAN_GIAM_SAT") == 3, truoc + " / " + sau);
        NutMang ng = m.Nut[m.NutNguon]; m.VanBaoDong.Add(new double[] { ng.X + 0.5, ng.Y, ng.Tang }); HinhPhang h3 = SoDoKg.Dung(m, kq, bd, pc, dz, 0.25, false);
        k.Dung("SD hai đường cấp, một SPR_VAN_BD trên mặt bằng: một van báo động, đường kia van một chiều", DemKhoi(hb, "VAN_1_CHIEU") + 1 == DemKhoi(h3, "VAN_1_CHIEU") && DemKhoi(h3, "VAN_BAO_DONG") == 2 && DemKhoi(h3, "VAN_GIAM_SAT") == 3, DemKhoi(h3, "VAN_1_CHIEU") + " " + DemKhoi(h3, "VAN_BAO_DONG") + " " + DemKhoi(h3, "VAN_GIAM_SAT"));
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
        k.Dung("SD chỉ có họng: tiêu đề vách tường, có tủ, số hữu hạn", ChuLop(h, "TIEU_DE").Count == 1 && ChuLop(h, "TIEU_DE")[0].Chu.EndsWith("CHỮA CHÁY VÁCH TƯỜNG") && CoChu(h, "TỦ CHỮA CHÁY") && !CoChu(h, "ĐẦU PHUN") && DemKhoi(h, "TU_1") == 3 && DemKhoi(h, "VAN_GIAM_AP") == 3 && DemKhoi(h, "HONG_TIEP_TU") == 2 && DemKhoi(h, "VAN_XA_KHI") == 0 && CoChu(h, "CHI TIẾT C") && CoChu(h, "BOP: 1,200 m") && b[2] - b[0] > 10 && b[2] - b[0] < 1e4);
    }

    // chỗ vào 1 ống DN100 ở (0; 0), chỗ vào 2 ống DN65 ở (30; 20): đoạn về bơm của mỗi chỗ mang cỡ ống của chính nó, mỗi chỗ một cụm van
    static void HaiChoVao(ThuKiem k)
    {
        DuLieuQuet q = new DuLieuQuet(); Tang(q, 0, 0); Ong(q, 0, 0, 0, 30, 0, 100); Ong(q, 0, 30, 0, 30, 20, 65); Ong(q, 0, 15, 0, 15, 6, 32);
        DauTho d = new DauTho(); d.Handle = "D0"; d.X = 15; d.Y = 6; q.Dau.Add(d); q.Nguon = new double[] { 0, 0, 0 }; q.NguonThem.Add(new double[] { 30, 20, 0 });
        MangOng m = DungDoThi.Dung(q, Dv()); PhepChieu pc = PhepChieu.TrucDoDeu(); HinhPhang h = SoDoKg.Dung(m, null, null, pc, 0, 0.25);
        string dn = ""; foreach (double[] g in new double[][] { q.Nguon, q.NguonThem[0] }) { double u, v; pc.Chieu(g[0], g[1], 3, out u, out v); NetPhang n = h.Net.Find(x => x.Lop == "PCCC_TT_SD_ONG_VE_BOM" && Math.Abs(x.Dinh[0][0] - u) < 1e-6 && Math.Abs(x.Dinh[0][1] - v) < 1e-6); dn += (n == null ? "?" : n.Day.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)) + " "; }
        string chu = DnVeBom(h, pc, NutTai(m, 0, 0, 0)) + " " + DnVeBom(h, pc, NutTai(m, 30, 20, 0));
        k.Dung("SD hai chỗ nước vào: mỗi chỗ một đường về bơm đúng cỡ + cụm van", dn == "0.10 0.10 " && DemKhoi(h, "VAN_GIAM_SAT") == 3 && DemKhoi(h, "CONG_TAC_DONG") == 3 && chu == "DN100 DN65", dn + "| " + chu);
    }

    static NutMang NutTai(MangOng m, double x, double y, int tang) { return m.Nut.Find(n => n.Tang == tang && n.Loai != LoaiNut.DauPhun && n.Loai != LoaiNut.Hong && Math.Abs(n.X - x) < 1e-6 && Math.Abs(n.Y - y) < 1e-6); }

    // chữ DN ghi cho khúc về phòng bơm của chỗ nước vào n (cách tim ống đúng 0,85 cao chữ 0,25; chữ của ống song song bên cạnh có thể gần hơn): nét từ nút ra ngoài mặt bằng, xuống trục đứng, rồi khúc cuối tới phòng bơm (dz = 0)
    static string DnVeBom(HinhPhang h, PhepChieu pc, NutMang n)
    {
        double u, v; pc.Chieu(n.X, n.Y, n.Z, out u, out v); List<NetPhang> ong = h.Net.FindAll(x => x.Lop == "PCCC_TT_SD_ONG_VE_BOM" && !x.Kin);
        NetPhang ra = ong.Find(x => x.Dinh.Count == 2 && Math.Abs(x.Dinh[0][0] - u) < 1e-6 && Math.Abs(x.Dinh[0][1] - v) < 1e-6); if (ra == null) return "?";
        double[] o = ra.Dinh[1];
        NetPhang ve = ong.Find(x => Math.Abs(x.Dinh[0][0] - o[0]) < 1e-6 && x.Dinh[0][1] < o[1] - 1e-6 && Math.Abs(x.Dinh[1][0] - o[0]) > 1e-6 && Math.Abs(x.Dinh[1][1] - x.Dinh[0][1]) > 1e-6); if (ve == null) return "?";
        double[] a = ve.Dinh[ve.Dinh.Count - 2], b = ve.Dinh[ve.Dinh.Count - 1]; string chu = "";
        foreach (ChuPhang c in ChuLop(h, "CHU_DN"))
        {
            double dx = b[0] - a[0], dy = b[1] - a[1], t = Math.Max(0, Math.Min(1, ((c.U - a[0]) * dx + (c.V - a[1]) * dy) / (dx * dx + dy * dy))), d = Math.Sqrt(Math.Pow(c.U - a[0] - t * dx, 2) + Math.Pow(c.V - a[1] - t * dy, 2));
            if (Math.Abs(d - 0.85 * 0.25) < 1e-6) chu += c.Chu;
        }
        return chu;
    }

    // kết quả tính dựng tay: chỉ các số sơ đồ đọc; veBom = DN dòng Về bơm duy nhất
    static KetQuaMang KqTay(DauVaoMang dv, int veBom)
    {
        DoanVeBom v = new DoanVeBom(); v.Dn = veBom; dv.VeBom.Add(v);
        KetQuaMang kq = new KetQuaMang(); kq.Qbom = kq.QNguon = 40; kq.QVT = 5; kq.PB_m = 60; kq.WBe = 100; KqDoan d = new KqDoan(); d.VeBom = true; d.Dn = veBom; kq.Doan.Add(d);
        return kq;
    }

    // mạng sprinkler ống DN100 (y = 0) và mạch họng riêng ống DN65 (y = 20), mỗi mạng một nguồn ở x = 0, một đầu ống hở ở x = 30
    static DuLieuQuet HaiMachQuet(bool coTu)
    {
        DuLieuQuet q = new DuLieuQuet(); Tang(q, 0, 0); Ong(q, 0, 0, 0, 30, 0, 100); Ong(q, 0, 15, 0, 15, 6, 32); q.Nguon = new double[] { 0, 0, 0 };
        DauTho d = new DauTho(); d.Handle = "D0"; d.X = 15; d.Y = 6; q.Dau.Add(d);
        if (!coTu) return q;
        Ong(q, 0, 0, 20, 30, 20, 65); HongTho t = new HongTho(); t.Handle = "T0"; t.X = 15; t.Y = 20; t.Dn = 50; q.Hong.Add(t); q.NguonHong = new double[] { 0, 20, 0 };
        return q;
    }

    // xưởng 36 × 20 m, hai nguồn, cặp tủ hai bên ống chính (lệch 1,2 m) và tủ sát trục cấp: không ống nào xuyên hình tủ, hình tủ không đè nhau.
    // Trên mặt bằng van xả khí và đồng hồ áp cách nhau 0,26 m: trên sơ đồ hai ký hiệu không đè nhau
    static void TuSatNhau(ThuKiem k)
    {
        DuLieuQuet q = new DuLieuQuet(); Tang(q, 0, 0); double[,] vong = { { 0, 0, 36, 0 }, { 36, 0, 36, 20 }, { 36, 20, 0, 20 }, { 0, 20, 0, 0 } }; for (int i = 0; i < 4; i++) Ong(q, 0, vong[i, 0], vong[i, 1], vong[i, 2], vong[i, 3], 125);
        for (int i = 1; i < 12; i++) { Ong(q, 0, 3 * i, 0, 3 * i, 8, 25); Ong(q, 0, 3 * i, 20, 3 * i, 12, 25); foreach (double y in new double[] { 2, 5, 8, 12, 15, 18 }) { DauTho d = new DauTho(); d.Handle = "D" + q.Dau.Count; d.X = 3 * i; d.Y = y; d.Huong = 1; q.Dau.Add(d); } }
        q.Nguon = new double[] { 10, 0, 0 }; q.NguonThem.Add(new double[] { 11.5, 0, 0 });
        foreach (double x in new double[] { 2, 7, 10.5, 13, 20, 31 }) foreach (int b in new int[] { 1, -1 }) foreach (double y in new double[] { 0, 20 })
        {
            HongTho t = new HongTho(); t.Handle = "T" + q.Hong.Count; t.X = x; t.Y = y + 0.6 * b; t.Dn = 50; q.Hong.Add(t); Ong(q, 0, x, y, x, t.Y, 50);
        }
        MangOng m = DungDoThi.Dung(q, Dv()); m.VanMb.Add(new double[] { 33, 7.5, 0, 1 }); m.VanMb.Add(new double[] { 33, 7.24, 0, 2 }); HinhPhang h = SoDoKg.Dung(m, null, null, PhepChieu.TrucDoDeu(), 0, 0.25);
        List<double[]> tu = h.Khoi.FindAll(x => x.Ten == "TU_1").ConvertAll(HopKh); string xuyen = "", de = "";
        for (int i = 0; i < tu.Count; i++)
        {
            double e = 0.04 * (tu[i][2] - tu[i][0]), a = tu[i][0] + e, b = tu[i][1] + e, c = tu[i][2] - e, f = tu[i][3] - e;
            foreach (NetPhang n in h.Net.FindAll(x => x.Lop.Contains("_ONG_"))) for (int j = 1; j < n.Dinh.Count; j++) for (int g = 0; g <= 400; g++)
            { double u = n.Dinh[j - 1][0] + (n.Dinh[j][0] - n.Dinh[j - 1][0]) * g / 400, v = n.Dinh[j - 1][1] + (n.Dinh[j][1] - n.Dinh[j - 1][1]) * g / 400; if (u > a && u < c && v > b && v < f) { xuyen += i + ":" + n.Lop.Substring(13) + " "; break; } }
            for (int j = 0; j < i; j++) if (GiaoHop(tu[i], tu[j], e)) de += i + "-" + j + " ";
        }
        k.Dung("SD cặp tủ, tủ sát trục cấp: không ống nào xuyên hình tủ, tủ không đè nhau", tu.Count >= 25 && xuyen == "" && de == "", tu.Count + " tủ; xuyên " + xuyen + "; đè " + de);
        List<KhoiPhang> xk = h.Khoi.FindAll(x => x.Ten == "VAN_XA_KHI"), dh = h.Khoi.FindAll(x => x.Ten == "DONG_HO");
        k.Dung("SD van xả khí, đồng hồ áp sát nhau trên mặt bằng: ký hiệu không đè nhau", xk.Count == 2 && dh.Count == 2 && !GiaoHop(HopKh(xk[0]), HopKh(dh[0]), 0.01), xk.Count + " " + dh.Count);
        string t2 = Environment.GetEnvironmentVariable("HINHTANG_PNG"); if (!string.IsNullOrEmpty(t2)) System.IO.File.WriteAllBytes(System.IO.Path.Combine(t2, "tu_sat_nhau.png"), VeGdi.Png(h, 3000, 2400));
    }
    static double[] HopKh(KhoiPhang x) { double[] b = KyHieuSd.Lay(x.Ten).Hop, p = KyHieuSd.Dat(x, b[0], b[1]), q = KyHieuSd.Dat(x, b[2], b[3]); return new double[] { Math.Min(p[0], q[0]), Math.Min(p[1], q[1]), Math.Max(p[0], q[0]), Math.Max(p[1], q[1]) }; }
    static bool GiaoHop(double[] a, double[] b, double e) { return a[0] + e < b[2] && b[0] + e < a[2] && a[1] + e < b[3] && b[1] + e < a[3]; }

    static void HaiMach(ThuKiem k)
    {
        PhepChieu pc = PhepChieu.TrucDoDeu(); MangOng m = DungDoThi.Dung(HaiMachQuet(true), Dv()); NutMang ns = NutTai(m, 0, 0, 0), nh = NutTai(m, 0, 20, 0), ts = NutTai(m, 30, 0, 0), th = NutTai(m, 30, 20, 0);
        if (!k.Dung("SD hai mạch: mỗi mạch một nguồn, hai đầu ống hở", ns != null && nh != null && ts != null && th != null && m.NutNguon == ns.Id && m.NutNguonHong.Contains(nh.Id))) return;

        // họng tiếp nước: mỗi nút một họng, tên theo mạng chứa nút
        m.TiepNuoc.Clear(); m.TiepNuoc.Add(ts.Id); m.TiepNuoc.Add(th.Id); HinhPhang h = SoDoKg.Dung(m, null, null, pc, 0, 0.25);
        DuLieuQuet qs = HaiMachQuet(false); Ong(qs, 0, 0, -0.4, 30, -0.4, 65); HongTho ta = new HongTho(); ta.Handle = "T0"; ta.X = 10; ta.Y = -0.4; ta.Dn = 50; qs.Hong.Add(ta); qs.NguonHong = new double[] { 0, -0.4, 0 };
        MangOng sat = DungDoThi.Dung(qs, Dv()); sat.TiepNuoc.Clear(); sat.TiepNuoc.Add(NutTai(sat, 30, 0, 0).Id); sat.TiepNuoc.Add(NutTai(sat, 30, -0.4, 0).Id);
        List<KhoiPhang> tn = SoDoKg.Dung(sat, null, null, pc, 0, 0.25).Khoi.FindAll(x => x.Ten == "HONG_TIEP_TU");
        k.Dung("SD hai họng tiếp nước cách nhau 0,4 m: ký hiệu không đè nhau", tn.Count == 3 && tn.TrueForAll(x => tn.TrueForAll(y => x == y || Math.Abs(x.U - y.U) + Math.Abs(x.V - y.V) > 0.25 * 4)), string.Join(" ", tn.ConvertAll(x => x.U.ToString("0.##") + ";" + x.V.ToString("0.##")).ToArray()));
        k.Dung("SD hai họng tiếp nước: vẽ đủ, đúng tên từng mạng", DemKhoi(h, "HONG_TIEP_TU") == 3 && h.Chu.FindAll(t => t.Chu == "SPRINKLER").Count == 1 && h.Chu.FindAll(t => t.Chu == "TỦ VÁCH TƯỜNG").Count == 1, DemKhoi(h, "HONG_TIEP_TU") + "");
        MangOng ms = DungDoThi.Dung(HaiMachQuet(false), Dv()); ms.TiepNuoc.Clear(); HinhPhang h0 = SoDoKg.Dung(ms, null, null, pc, 0, 0.25); ms.TiepNuoc.Add(NutTai(ms, 30, 0, 0).Id); HinhPhang h1 = SoDoKg.Dung(ms, null, null, pc, 0, 0.25);
        k.Dung("SD nhà chỉ có sprinkler: có chữ thì vẽ họng tiếp nước, không có thì thôi", DemKhoi(h0, "HONG_TIEP_TU") == 0 && DemKhoi(h1, "HONG_TIEP_TU") == 2 && CoChu(h1, "SPRINKLER") && !CoChu(h1, "TỦ VÁCH TƯỜNG"), DemKhoi(h0, "HONG_TIEP_TU") + " " + DemKhoi(h1, "HONG_TIEP_TU"));
        m.TiepNuoc.Clear(); h = SoDoKg.Dung(m, null, null, pc, 0, 0.25); double u, v; pc.Chieu(30, 20, th.Z, out u, out v);
        k.Dung("SD không có chữ họng tiếp nước: đặt trên mạng có tủ, không trên ống sprinkler", DemKhoi(h, "HONG_TIEP_TU") == 2 && CoChu(h, "TỦ VÁCH TƯỜNG") && TuNut(h, u, v), DemKhoi(h, "HONG_TIEP_TU") + "");
        m.Doan[th.Ke[0]].Dn = 0; m.TiepNuoc.Add(th.Id); h = SoDoKg.Dung(m, null, null, pc, 0, 0.25); m.Doan[th.Ke[0]].Dn = 65;
        k.Dung("SD ống họng tiếp nước chưa có cỡ: không in DN0", DemKhoi(h, "HONG_TIEP_TU") == 2 && !h.Chu.Exists(t => t.Chu == "DN0"));
        m.TiepNuoc.Clear();

        // cỡ đường về bơm: một số cho cả hai sơ đồ; dòng Về bơm là ống của mạng sprinkler, không của mạch họng riêng
        DauVaoMang dv = Dv(); dv.Hong = new HongTl(); dv.Hong.Rieng = true; KetQuaMang kq = KqTay(dv, 150); h = SoDoKg.Dung(m, kq, dv, pc, 0, 0.25, false);
        string kg = DnVeBom(h, pc, ns) + " " + DnVeBom(h, pc, nh), nl = string.Join(" ", SoLieuBom.Tu(m, kq, dv).Ra.ConvertAll(r => "DN" + r.Dn).ToArray());
        k.Dung("SD cỡ đường về bơm từng mạch: Về bơm DN150, họng riêng DN65, khớp sơ đồ nguyên lý", kg == "DN150 DN65" && nl == kg, kg + " | " + nl);
        dv = Dv(); kq = KqTay(dv, 125); h = SoDoKg.Dung(ms, kq, dv, pc, 0, 0.25, false); kg = DnVeBom(h, pc, NutTai(ms, 0, 0, 0)); nl = "DN" + SoLieuBom.Tu(ms, kq, dv).Ra[0].Dn;
        k.Dung("SD một trục, Về bơm DN125 lớn hơn ống sát nguồn DN100: hai sơ đồ cùng DN125", kg == "DN125" && nl == kg, kg + " | " + nl);

        // van báo động tại nguồn: chỉ trục sprinkler, trạm bơm không vẽ nữa (1 trên sơ đồ + 1 ở bảng ký hiệu)
        dv = Dv(); dv.Hong = new HongTl(); dv.Hong.Rieng = true; dv.ViTriBdk = "nguon"; kq = KqTay(dv, 150); h = SoDoKg.Dung(m, kq, dv, pc, 0, 0.25, false); SoLieuBom sb = SoLieuBom.Tu(m, kq, dv);
        k.Dung("SD van báo động tại nguồn: chỉ ở trục sprinkler, sơ đồ nguyên lý chỉ có van cổng", DemKhoi(h, "VAN_BAO_DONG") == 2 && DemKhoi(h, "CONG_TAC_DONG") == 2 && sb.Ra.Count == 2 && !sb.Ra.Exists(r => r.BaoDong), DemKhoi(h, "VAN_BAO_DONG") + " " + DemKhoi(h, "CONG_TAC_DONG"));

        // van giảm áp: bơm H = 40 m thì không, trừ khi bộ giải báo có tủ vượt áp (tủ thấp hơn bơm)
        dv = Dv(); dv.HBomChon = 40; kq = KqTay(dv, 150); int g0 = DemKhoi(SoDoKg.Dung(m, kq, dv, pc, 0, 0.25, false), "VAN_GIAM_AP"); kq.DsTuVuot.Add("T0: 0,4400 MPa"); int g1 = DemKhoi(SoDoKg.Dung(m, kq, dv, pc, 0, 0.25, false), "VAN_GIAM_AP");
        k.Dung("SD bơm H = 40 m, có tủ vượt áp: vẽ van giảm áp", g0 == 0 && g1 == 3, g0 + " " + g1);
    }

    // có nét ONG_VE_BOM đi qua đỉnh (u, v)
    static bool TuNut(HinhPhang h, double u, double v) { return h.Net.Exists(x => x.Lop == "PCCC_TT_SD_ONG_VE_BOM" && x.Dinh.Exists(d => Math.Abs(d[0] - u) < 1e-6 && Math.Abs(d[1] - v) < 1e-6)); }

    static void ViTriVe(ThuKiem k)
    {
        PhepChieu pc = PhepChieu.TrucDoDeu(); double u, v;
        // đỉnh trục tầng 2 không nối ống, thẳng trên nguồn tầng 1: không phải ống xả cặn
        DuLieuQuet q = HaiMachQuet(false); Tang(q, 1, 4); for (int t = 0; t < 2; t++) { OngDungTho o = new OngDungTho(); o.Handle = "R" + t; o.Tang = t; o.X = 0; o.Y = 0; o.Ten = "OD1"; o.Dn = 100; q.OngDung.Add(o); }
        MangOng m = DungDoThi.Dung(q, Dv()); NutMang dinh = NutTai(m, 0, 0, 1);
        if (k.Dung("SD đỉnh trục tầng trên là đầu ống cụt", dinh != null && dinh.Ke.Count == 1 && m.NutNguon >= 0 && m.Nut[m.NutNguon].Tang == 0, m.Nut.Count + " nút"))
        {
            HinhPhang x = SoDoKg.Dung(m, null, null, pc, 0, 0.25); pc.Chieu(0, 0, dinh.Z, out u, out v);
            k.Dung("SD ống xả cặn ở chân trục, không ở đỉnh trục tầng trên", !TuNut(x, u, v) && CoChu(x, "XẢ VỀ HỐ GA"));
        }

        // ống ngầm −0,8 m, van tủ +1,2 m: tủ, van giảm áp ở trên ống, ống dừng ở mép dưới tủ
        q = new DuLieuQuet(); Tang(q, 0, 0); q.Tang[0].CaoOng = -0.8; Ong(q, 0, 0, 0, 30, 0, 80); HongTho tu = new HongTho(); tu.Handle = "T1"; tu.X = 30; tu.Dn = 50; q.Hong.Add(tu); q.NguonHong = new double[] { 0, 0, 0 };
        HinhPhang h = SoDoKg.Dung(DungDoThi.Dung(q, Dv()), null, null, pc, 0, 0.25); pc.Chieu(30, 0, -0.8, out u, out v);
        KhoiPhang kt = h.Khoi.Find(x => x.Ten == "TU_1" && Math.Abs(x.U - u) < 1e-6), kv = h.Khoi.Find(x => x.Ten == "VAN_GIAM_AP" && Math.Abs(x.U - u) < 1e-6); double day = kt == null ? 0 : KyHieuSd.Dat(kt, 0, KyHieuSd.Lay("TU_1").Hop[1])[1];
        k.Dung("SD ống cấp họng đi ngầm: tủ + van giảm áp ở trên ống", kt != null && kv != null && kv.V > v && day > kv.V && h.Net.Exists(x => x.Lop == "PCCC_TT_SD_ONG_DN50" && x.Dinh.Exists(d => Math.Abs(d[0] - u) < 1e-6 && Math.Abs(d[1] - day) < 1e-6)), v + " " + (kv == null ? 0 : kv.V) + " " + day);

        // ống chính dốc xuống xa nguồn 0,02 m mỗi tê 3 m: van xả khí ở chỗ cao, không trôi theo dốc xuống cuối ống
        q = new DuLieuQuet(); Tang(q, 0, 0); q.Nguon = new double[] { 0, 0, 0 }; Ong(q, 0, 0, 0, 60, 0, 80);
        for (int i = 1; i <= 20; i++) { Ong(q, 0, 3 * i, 0, 3 * i, 3, 25); DauTho d = new DauTho(); d.Handle = "D" + i; d.X = 3 * i; d.Y = 3; q.Dau.Add(d); }
        m = DungDoThi.Dung(q, Dv()); foreach (NutMang n in m.Nut) n.Z = 3 - 0.02 * n.X / 3;
        KhoiPhang xa = SoDoKg.Dung(m, null, null, pc, 0, 0.25).Khoi.Find(x => x.Ten == "VAN_XA_KHI"); NutMang cho = m.Nut.Find(n => { double a, b; pc.Chieu(n.X, n.Y, n.Z, out a, out b); return n.Y == 0 && Math.Abs(a - xa.U) < 1e-6 && Math.Abs(b - xa.V) < 1e-6; });
        k.Dung("SD ống chính có dốc: van xả khí cách điểm cao nhất ≤ 0,05 m", cho != null && cho.Z > 3 - 0.02 - 0.05, cho == null ? "?" : "x = " + cho.X + ", z = " + cho.Z);
    }

    // nhà xưởng 30 × 12 m, ống nóc y = 6, nhánh hai bên; ống đầu hồi từ nguồn lên nóc: kèo mái thì nhánh gãy ở nóc, giật cấp thì có bậc đứng, ống đầu hồi có đoạn đứng
    static void MaiKeoCap(ThuKiem k)
    {
        foreach (string kieu in new string[] { MaiNha.KEO, MaiNha.CAP })
        {
            DuLieuQuet q = new DuLieuQuet(); Tang(q, 0, 0); q.Nguon = new double[] { 0, 0, 0 }; Ong(q, 0, 0, 0, 0, 6, 100); Ong(q, 0, 0, 6, 30, 6, 100);
            for (int i = 0; i < 9; i++) { double x = 3 + 3 * i; Ong(q, 0, x, 0, x, 12, 32); foreach (double y in new double[] { 0, 3, 9, 12 }) { DauTho d = new DauTho(); d.Handle = "D" + q.Dau.Count; d.X = x; d.Y = y; d.Huong = 1; q.Dau.Add(d); } }
            NocMai n = new NocMai(); n.Y1 = n.Y2 = 6; n.X2 = 30; n.ZNoc = 6; n.ZHien = 4; n.Buoc = 3; n.Kieu = kieu; q.Noc.Add(n);
            MangOng m = DungDoThi.Dung(q, Dv()); HinhPhang h = SoDoKg.Dung(m, null, null, PhepChieu.TrucDoDeu(), 0, 0.25);
            List<NetPhang> nhanh = h.Net.FindAll(x => x.Lop == "PCCC_TT_SD_ONG_DN32"), chinh = h.Net.FindAll(x => x.Lop == "PCCC_TT_SD_ONG_DN100"); int dung = 0, dinh = 0;
            foreach (NetPhang x in nhanh) { dinh += x.Dinh.Count; for (int i = 1; i < x.Dinh.Count; i++) if (Math.Abs(x.Dinh[i][0] - x.Dinh[i - 1][0]) < 1e-6) dung++; }
            bool dauHoi = chinh.Exists(x => { for (int i = 1; i < x.Dinh.Count; i++) if (Math.Abs(x.Dinh[i][0] - x.Dinh[i - 1][0]) < 1e-6 && Math.Abs(x.Dinh[i][1] - x.Dinh[i - 1][1]) > 1.9) return true; return false; });
            k.Dung("SD mái " + kieu + ": 9 nhánh liền nét, " + (kieu == MaiNha.CAP ? "mỗi nhánh 2 bậc đứng" : "gãy ở nóc, không bậc") + ", ống đầu hồi có đoạn đứng", nhanh.Count == 9 && dung == (kieu == MaiNha.CAP ? 18 : 0) && dinh == (kieu == MaiNha.CAP ? 54 : 27) && dauHoi, nhanh.Count + " nét, " + dung + " bậc, " + dinh + " đỉnh, " + dauHoi);
            k.Dung("SD mái " + kieu + ": khung 3D theo cùng đường ống", MoHinhThuyLuc.Tao(m, null, 0).Net.Exists(x => Math.Abs(x.Z1 - x.Z2) > 0.1 && (kieu == MaiNha.CAP) == (x.X1 == x.X2 && x.Y1 == x.Y2) ));
        }
    }

    // mặt bằng đầu phun và mặt bằng tủ của một tầng vẽ hai chỗ (gốc lệch 3,3; −1,7 m): tự khớp theo ống chính, nhập một tầng, ống trùng không tính hai lần
    static void HaiKhungMotTang(ThuKiem k)
    {
        DuLieuQuet q = new DuLieuQuet(); Tang(q, 0, 0); Tang(q, 1, 0); q.Tang[1].Ten = "Tủ"; q.Tang[1].Khung = new double[] { 0, 0, 1, 1 }; Xuong(q, 0, 0, 6, 80); Ong(q, 0, 0, 0, 25, 0, 100); q.Nguon = new double[] { 0, 0, 0 };
        Ong(q, 1, 3.3, -1.7, 3.3, 16.3, 80); Ong(q, 1, 3.3, -1.7, 28.3, -1.7, 100);
        foreach (double x in new double[] { 13.3, 28.3 }) { HongTho t = new HongTho(); t.Handle = "T" + x; t.Tang = 1; t.X = x; t.Y = -1.7; t.Dn = 50; q.Hong.Add(t); }
        MangOng m = DungDoThi.Dung(q, Dv()); double dai = 0; foreach (DoanMang d in m.Doan) if (!d.NhanhHong) dai += d.L; int hong = m.Nut.FindAll(n => n.Loai == LoaiNut.Hong && n.Tang == 0).Count;
        k.Dung("SD hai khung một tầng: khớp ống chính, nhập chung, không đếm ống hai lần", hong == 2 && Math.Abs(dai - (18 + 25 + 6 * 18)) < 0.01 && m.Nut.TrueForAll(n => n.Tang == 0) && m.CanhBao.Exists(s => s.Contains("dời tờ này (-3,3; 1,7) m")), hong + " tủ, " + dai + " m ống; " + string.Join(" | ", m.CanhBao.ToArray()));
        q.Tang[1].Khung = null; MangOng m2 = DungDoThi.Dung(q, Dv()); HinhPhang h = SoDoKg.Dung(m, null, null, PhepChieu.TrucDoDeu(), 10, 0.25);
        k.Dung("SD hai khung một tầng: gốc người dùng chọn thì không tự dời, sơ đồ không ghi tên tầng, đủ tủ + đầu phun", !m2.CanhBao.Exists(s => s.Contains("dời tờ này")) && ChuLop(h, "NHAN").Count == 0 && DemKhoi(h, "TU_1") == 4 && DemKhoi(h, "DAU_LEN") == 19);
    }

    // mặt bằng nghiêng 20°, nguồn ở góc xa: xoay cho ống chạy theo trục hình, cạnh dài lên phía phải, nguồn ở góc dưới; hai khung cùng cao sàn không nâng tầng
    static void XoayTang(ThuKiem k)
    {
        DuLieuQuet q = new DuLieuQuet(); Tang(q, 0, 0); double g = 20 * Math.PI / 180, c = Math.Cos(g), s = Math.Sin(g); q.Nguon = new double[] { 40 * c - 12 * s, 40 * s + 12 * c, 0 };
        Ong(q, 0, 0, 0, 40 * c, 40 * s, 80); Ong(q, 0, 0, 0, -12 * s, 12 * c, 80); Ong(q, 0, 40 * c, 40 * s, 40 * c - 12 * s, 40 * s + 12 * c, 65); DauTho d = new DauTho(); d.Handle = "D0"; d.X = -12 * s; d.Y = 12 * c; q.Dau.Add(d);
        MangOng m = DungDoThi.Dung(q, Dv()); PhepChieu pc = PhepChieu.TrucDoDeu(); pc.Goc = MoHinhThuyLuc.GocXoay(m, null); double u, v, vn = 1e9, vi = 1e9; string la = "";
        foreach (NutMang n in m.Nut) { pc.Chieu(n.X, n.Y, n.Z, out u, out v); vi = Math.Min(vi, v); if (n.Id == m.NutNguon) vn = v; }
        HinhPhang h = SoDoKg.Dung(m, null, null, pc, 0, 0.25);
        foreach (NetPhang n in h.Net) if (n.Lop.StartsWith("PCCC_TT_SD_ONG_DN")) for (int i = 1; i < n.Dinh.Count; i++) { double a = Math.Abs(Math.Atan((n.Dinh[i][1] - n.Dinh[i - 1][1]) / (n.Dinh[i][0] - n.Dinh[i - 1][0]))) * 180 / Math.PI; if (Math.Abs(a - 30) > 0.5) la += SoVn.VietGon(a, 1) + " "; }
        k.Dung("SD tự xoay: ống nghiêng 20° về đúng 30° trên hình, nguồn ở góc dưới", la == "" && vn < vi + 1e-6 && DemKhoi(h, "HONG_LAY") == 2, SoVn.VietGon(pc.Goc * 180 / Math.PI, 1) + "° | " + la + "| " + vn + " / " + vi);
        DuLieuQuet q2 = HaiTangQuet(20); q2.Tang[1].CaoSan = 0; MangOng m2 = DungDoThi.Dung(q2, Dv());
        k.Dung("SD hai khung cùng cao sàn là một tầng: không nâng", MoHinhThuyLuc.NangTang(m2, 10)[1] == 0 && MoHinhThuyLuc.NangTang(DungDoThi.Dung(HaiTangQuet(20), Dv()), 10)[1] == 10);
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
