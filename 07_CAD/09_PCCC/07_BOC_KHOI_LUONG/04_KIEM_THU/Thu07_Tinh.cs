// Thử gộp món, quy tắc suy ra, gộp / tách, giữ số gõ tay (KlTinh) và phần dây cộng thêm (KlDay). Số mong đợi tính tay, phép tính ghi cạnh từng ca.
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.KhoiLuong;

namespace TKPCCC.TinhToan
{
    public static class Thu07_Tinh
    {
        static Mon M(string ma, double sl) { return new Mon { Ma = ma, Sl = sl }; }
        static Mon M(string ma, double sl, string khu, string muc) { return new Mon { Ma = ma, Sl = sl, Khu = khu, Muc = muc, Handle = ma + khu, Nguon = "block " + ma }; }
        static NetKl N(string ma, string khu, params double[] p) { return new NetKl { Ma = ma, Khu = khu, P = p }; }
        static DiemKl T(string ma, string khu, double x, double y) { return new DiemKl { Ma = ma, Khu = khu, X = x, Y = y, W = 0.4, H = 0.4 }; }
        static List<Dong> Gop(BoDuLieu d, TuyChonKl tc, List<KhuKl> khu, List<ThemKl> them, List<string> cb, params Mon[] mon) { return KlTinh.Gop(mon.ToList(), them ?? new List<ThemKl>(), khu ?? new List<KhuKl>(), d, tc, cb); }
        static Dong Tim(List<Dong> ds, string ma) { return ds.FirstOrDefault(r => r.Ma == ma && !r.An) ?? new Dong { May = double.NaN }; }
        static double Met(List<ThemKl> t, string ma) { return t.Where(x => x.Ma == ma).Sum(x => x.Met); }

        public static void Chay(ThuKiem k)
        {
            BoDuLieu d = Thu07_DuLieu.Mau("");
            Day(k, d); Ong(k, d); Bom(k, d); BaoChay(k, d); Khu(k, d); Tach(k, d); Tay(k, d); Lan(k, d); ChuaBiet(k, d); DaVe(k, d); GoDe(k, d); CuonVoi(k, d); HaoHut(k, d); Truc(k, d); ThemTay(k, d); DongMat(k, d); CauBao(k, d); CungVung(k);
        }

        /// Ống chưa rõ cỡ, dây chưa rõ loại: mỗi layer một dòng, không hao hụt, không sinh ống luồn hay phụ kiện, không kêu thiếu mã.
        static void ChuaBiet(ThuKiem k, BoDuLieu d)
        {
            List<string> cb = new List<string>();
            Func<string, string, string, double, Mon> la = (ma, muc, lop, sl) => new Mon { Ma = ma, Muc = muc, QuyCach = lop, Sl = sl, Cach = CachKl.Do, Ngo = true };
            List<Dong> ds = Gop(d, new TuyChonKl(), null, null, cb, la(ChuaRo.ONG, "ONG", "fire", 100), la(ChuaRo.ONG, "ONG", "fire", 69.25), la(ChuaRo.ONG, "ONG", "CHUA CHAY", 8), la(ChuaRo.DAY, "BAO_CHAY", "WIRE", 5));
            Dong fire = ds.First(r => r.QuyCach == "fire");
            k.Dung("ba layer ra đúng ba dòng, không dòng suy ra nào", ds.Count == 3, string.Join(" | ", ds.Select(r => r.Ten).ToArray()));
            k.Chu("tên dòng, không lặp tên layer", KlXlsx.TenHang(fire, d), "Ống chữa cháy chưa rõ cỡ (layer fire)");
            k.So("100 + 69,25", fire.Dung, 169.25, 1e-9); k.So("không nhân hao hụt", fire.DatHang, 169.25, 1e-9);
            k.Dung("mục ống, mét, máy đoán; dây ở mục báo cháy", fire.Muc == "ONG" && fire.Dvt == "m" && fire.Ngo && Tim(ds, ChuaRo.DAY).Muc == "BAO_CHAY" && Tim(ds, ChuaRo.DAY).Ten == "Dây chưa rõ loại (layer WIRE)");
            k.Dung("không câu nào kêu thiếu mã", cb.Count == 0, string.Join(" | ", cb.ToArray()));
        }

        static void Day(ThuKiem k, BoDuLieu d)
        {
            TuyChonKl tc = new TuyChonKl { CaoTuyen = 3.2 }; List<string> cb = new List<string>(); List<KhuKl> khong = new List<KhuKl>();
            List<DiemKl> tb = Enumerable.Range(1, 10).Select(i => T("BC_KHOI", "", 5 * i, 0)).ToList();
            tb.Add(T("BC_NUTAN", "", 55, 0)); tb.Add(T("BC_TT", "", 0, 0)); tb.Add(T("SPR_DAU_UP", "", 7, 0));
            List<ThemKl> t = KlDay.Them(new List<NetKl> { N("DAY_BC_10", "", 0, 0, 60, 0) }, tb, khong, d, tc, cb);
            // nút 1 × 2 × (3,2 − 1,4) = 3,60; chừa 11 × 0,15 = 1,65; xuống tủ một lần 3,2 − 1,5 = 1,70; chừa ở tủ 0,15; về tủ 0 vì đã chạm
            k.So("dây 60 m, 10 đầu báo, 1 nút, tủ ở đầu dây: cộng thêm 7,10 m", Met(t, "DAY_BC_10"), 7.10, 1e-9);
            k.Dung("ca 60 m không cảnh báo, không cộng về tủ", cb.Count == 0 && !t.Any(x => x.DienGiai.StartsWith("về tủ")), string.Join(" | ", cb.ToArray()));
            List<Dong> ds = Gop(d, tc, null, t, cb, M("DAY_BC_10", 60), M("BC_KHOI", 10), M("BC_NUTAN", 1), M("BC_TT", 1));
            Dong day = Tim(ds, "DAY_BC_10");
            k.So("máy đo 60", day.May, 60, 1e-9); k.So("dùng 60 + 7,10", day.Dung, 67.10, 1e-9);
            k.So("đặt hàng 67,10 × 1,1", day.DatHang, 73.81, 1e-9);
            k.So("ống luồn suy ra = mét dây, đặt hàng × 1,1 như dây", Tim(ds, "ONG_LUON").DatHang, 73.81, 1e-9);
            k.Dung("dây báo cháy, ống luồn vào mục báo cháy", day.Muc == "BAO_CHAY" && Tim(ds, "ONG_LUON").Muc == "BAO_CHAY" && Tim(ds, "ONG_LUON").Cach == CachKl.SuyRa);
            k.Dung("diễn giải đủ phần", day.DienGiai.Contains("mặt bằng 60,00 m") && day.DienGiai.Contains("xuống 1 Nút ấn báo cháy × 2 × 1,80 m = 3,60 m"), string.Join(" | ", day.DienGiai.ToArray()));

            // Tách vật tư phụ điện: hộp nối 67,1/9 = 7,46 → 8; khớp 67,1 × 1,1/2,92 = 25,28 → 26; kẹp 67,1 × 0,9 = 60,39 → 61
            TuyChonKl tach = new TuyChonKl { CaoTuyen = 3.2 }; tach.Tach.Add("VT_PHU_DIEN");
            ds = Gop(d, tach, null, t, cb, M("DAY_BC_10", 60));
            k.Dung("tách vật tư phụ điện", Tim(ds, "HOP_NOI").May == 8 && Tim(ds, "KHOP_LUON").May == 26 && Tim(ds, "KEP_LUON").May == 61 && double.IsNaN(Tim(ds, "VT_PHU_DIEN").May));

            // Hai tuyến, mỗi tuyến đầu gần tủ cách 12 × 5: 2 × 17 = 34; xuống tủ 2 × 1,7 = 3,4; chừa 2 × 0,15 = 0,3. Chừa đầu ở hai đầu báo 2 × 0,15 = 0,3. Nhánh chữ T không thành tuyến thứ ba.
            tb = new List<DiemKl> { T("BC_TT", "", 0, 0), T("BC_KHOI", "", 40, 5), T("BC_KHOI", "", 40, -5) }; cb.Clear();
            List<NetKl> hai = new List<NetKl> { N("DAY_BC_10", "", 40, 5, 12, 5), N("DAY_BC_10", "", 12, -5, 40, -5), N("DAY_BC_10", "", 20, 5.05, 20, 8) };
            t = KlDay.Them(hai, tb, khong, d, tc, cb);
            k.Dung("không chia khu mà cộng đoạn về tủ: có nhắc chọn Khu", cb.Count(c => c.StartsWith("Không chia khu: ")) == 1, string.Join(" | ", cb.ToArray()));
            k.So("hai tuyến về tủ đi X/Y: 34 m", t.Where(x => x.DienGiai.StartsWith("về tủ")).Sum(x => x.Met), 34, 1e-9);
            k.So("hai tuyến: 34 + 3,4 + 0,3 + 0,3", Met(t, "DAY_BC_10"), 38, 1e-9);
            cb.Clear(); t = KlDay.Them(hai, new List<DiemKl> { tb[0] }, khong, d, tc, cb);
            k.Dung("tuyến không chạm thiết bị nào: không cộng về tủ, một câu", t.Count == 0 && cb.Count == 1 && cb[0].StartsWith("2 tuyến dây không chạm thiết bị nào"), string.Join(" | ", cb.ToArray()));
            // Dây x 100 → 120, khung cộng 20 m là 80 → 140, tủ ở x = 0: mặt bằng khác, chỉ còn chừa đầu báo 0,15
            cb.Clear(); t = KlDay.Them(new List<NetKl> { N("DAY_BC_10", "", 100, 0, 120, 0) }, new List<DiemKl> { tb[0], T("BC_KHOI", "", 110, 0) }, khong, d, tc, cb);
            k.Dung("chưa chia khu, tủ cách cụm dây quá 20 m: không cộng về tủ, nhắc chia Khu", Math.Abs(Met(t, "DAY_BC_10") - 0.15) < 1e-9 && cb.Count == 1 && cb[0].Contains("chia Khu để tính"), string.Join(" | ", cb.ToArray()));
            // Qua khung thiết bị: hai nét hở nhau 0,4 m ở hai mép đầu báo rộng 0,4 là một tuyến ⇒ về tủ một lần 12 + 5 = 17
            t = KlDay.Them(new List<NetKl> { N("DAY_BC_10", "", 12, 5, 19.8, 5), N("DAY_BC_10", "", 20.2, 5, 40, 5) }, new List<DiemKl> { tb[0], T("BC_KHOI", "", 20, 5) }, khong, d, tc, cb);
            k.So("nối qua khung đầu báo: về tủ một lần", t.Where(x => x.DienGiai.StartsWith("về tủ")).Sum(x => x.Met), 17, 1e-9);

            cb.Clear(); t = KlDay.Them(hai, tb, khong, d, new TuyChonKl(), cb);
            k.Dung("thiếu cao tuyến: bỏ đoạn đứng, có nhắc", Math.Abs(Met(t, "DAY_BC_10") - 34.6) < 1e-9 && cb.Any(c => c.Contains("cao tuyến")));
            cb.Clear(); t = KlDay.Them(hai, new List<DiemKl>(), khong, d, tc, cb);
            k.Dung("không thấy tủ: không cộng, có nhắc", t.Count == 0 && cb.Any(c => c.StartsWith("Không thấy")));

            // Mạch vòng hai đầu về tủ: 2 × (1,7 + 0,15) = 3,7
            t = KlDay.Them(new List<NetKl> { N("DAY_LOOP", "", 0, 0, 20, 0, 20, 10, 0, 10, 0, 0) }, tb, khong, d, tc, cb);
            k.So("mạch vòng xuống tủ hai đầu", Met(t, "DAY_LOOP"), 3.7, 1e-9);
            // Tổ hợp: tín hiệu xuống nút 2 × 1,8 + 0,15 = 3,75; nguồn tới chuông 2 × (3,2 − 2,5) + 0,15 = 1,55. Không có tủ nên không có đoạn về tủ.
            cb.Clear();
            t = KlDay.Them(new List<NetKl> { N("DAY_BC_10", "", 0, 0, 9, 0), N("DAY_NGUON_15", "", 0, 0.1, 9, 0.1) }, new List<DiemKl> { T("BC_TOHOP", "", 9, 0) }, khong, d, tc, cb);
            k.So("tổ hợp, dây tín hiệu", Met(t, "DAY_BC_10"), 3.75, 1e-9); k.So("tổ hợp, dây nguồn", Met(t, "DAY_NGUON_15"), 1.55, 1e-9);
            k.Dung("không thấy tủ: dây tín hiệu và dây nguồn chung một câu", cb.Count == 1 && cb[0].EndsWith("của 2 tuyến dây, trong đó 1 tuyến dây nguồn."), string.Join(" | ", cb.ToArray()));

            // Tầng 2 cao 4,2, tủ tầng 1 cao 0: 4,2 + 1,7 + 0,15 = 6,05, chừa một đầu báo 0,15 ⇒ 6,20; không lấy dx giữa hai mặt bằng vẽ cạnh nhau
            List<KhuKl> tang = new List<KhuKl> { new KhuKl { Ten = "T1", CaoSan = 0 }, new KhuKl { Ten = "T2", CaoSan = 4.2 } };
            List<NetKl> tren = new List<NetKl> { N("DAY_BC_10", "T2", 500, 0, 520, 0) }; List<DiemKl> tu1 = new List<DiemKl> { T("BC_TT", "T1", 0, 0), T("BC_KHOI", "T2", 510, 0) };
            t = KlDay.Them(tren, tu1, tang, d, tc, cb);
            k.Dung("đã chia khu: không nhắc chọn Khu", !cb.Any(c => c.StartsWith("Không chia khu: ")));
            k.So("khác tầng cộng chênh cao sàn", Met(t, "DAY_BC_10"), 6.2, 1e-9);
            tang[1].CaoSan = double.NaN; cb.Clear(); t = KlDay.Them(tren, tu1, tang, d, tc, cb);
            k.Dung("thiếu cao sàn: bỏ chênh tầng, có nhắc", Math.Abs(Met(t, "DAY_BC_10") - 2) < 1e-9 && cb.Any(c => c.Contains("cao độ sàn")));
            k.Dung("tắt cộng thêm", KlDay.Them(hai, tb, khong, d, new TuyChonKl { CongThem = false }, cb).Count == 0);
        }

        static void Ong(ThuKiem k, BoDuLieu d)
        {
            TuyChonKl tc = new TuyChonKl { CaoTuyen = 3.2 }; List<string> cb = new List<string>(); List<KhuKl> khong = new List<KhuKl>();
            // Đoạn đứng một tủ 3,2 − 1,25 = 1,95. Tủ ở 0 chạm DN65 và DN50 ⇒ DN50; tủ ở 10 chỉ chạm DN65; tủ ở 50 không ống nào ⇒ DN50. DN50 = 2 × 1,95 = 3,90; DN65 = 1,95
            List<NetKl> ong = new List<NetKl> { N("ONG_DN65", "", 0, 0, 10, 0), N("ONG_DN50", "", 0, 0, 0, 5), N("ONG_DN32", "", 20, 0, 30, 0), N("ONG_DN25", "", 30, 0, 40, 0), N("DAY_BC_10", "", 0, 0, 10, 0) };
            List<DiemKl> tb = new List<DiemKl> { T("HVT_TU", "", 0, 0), T("HVT_TU", "", 10, 0), T("HVT_TU", "", 50, 50), T("SPR_DAU_UP", "", 30, 0), T("SPR_DAU_UP", "", 40, 0) };
            List<ThemKl> t = KlDay.ThemOng(ong, tb, khong, d, tc, cb);
            k.So("ống đứng xuống tủ, cỡ nhỏ nhất chạm tủ hoặc DN50", Met(t, "ONG_DN50"), 3.9, 1e-9); k.So("ống đứng xuống tủ chỉ chạm DN65", Met(t, "ONG_DN65"), 1.95, 1e-9);
            k.Dung("ROI_DAU = 0: không cộng đoạn rơi đầu phun, không cảnh báo", t.All(x => x.Ma == "ONG_DN50" || x.Ma == "ONG_DN65") && cb.Count == 0, string.Join(" | ", cb.ToArray()));
            // Hai đầu phun, một ở chỗ DN32 gặp DN25: đều vào DN25, 2 × 0,5 = 1,0
            BoDuLieu d2 = Thu07_DuLieu.Mau(""); d2.QuyUoc.First(q => q.Ma == "ROI_DAU").Tri = 0.5;
            t = KlDay.ThemOng(ong, tb, khong, d2, tc, cb);
            k.Dung("đoạn rơi đầu phun vào cỡ nhỏ nhất: 1,0 m DN25", Math.Abs(Met(t, "ONG_DN25") - 1) < 1e-9 && Met(t, "ONG_DN32") == 0);
            // ống 10 m DN65 trên bản vẽ, không có nét DN50: 10 + 1,95 = 11,95, đặt hàng × 1,2 = 14,34; dòng DN50 chỉ có phần cộng thêm 3,90
            List<Dong> ds = Gop(d, tc, null, t, cb, M("ONG_DN65", 10));
            k.So("ống đo + đoạn đứng, đặt hàng × 1,2", Tim(ds, "ONG_DN65").DatHang, 14.34, 1e-9);
            k.Dung("cỡ ống không có nét vẫn ra dòng cộng thêm", Tim(ds, "ONG_DN50").May == 0 && Math.Abs(Tim(ds, "ONG_DN50").Them - 3.9) < 1e-9);
            k.So("cáp nguồn đặt hàng 100 × 1,05", Tim(Gop(d, tc, null, null, cb, M("CAP_BOM", 100)), "CAP_BOM").DatHang, 105, 1e-9);

            // Khu có cao tuyến riêng 5 m: 5 − 1,25 = 3,75
            t = KlDay.ThemOng(ong, new List<DiemKl> { T("HVT_TU", "T1", 0, 0) }, new List<KhuKl> { new KhuKl { Ten = "T1", CaoTuyen = 5 } }, d, tc, cb);
            k.So("cao tuyến của khu", Met(t, "ONG_DN50"), 3.75, 1e-9);
            // Thiếu cao tuyến: dây ở T1, ống ở T2, một câu cho cả hai
            List<KhuKl> khu = new List<KhuKl> { new KhuKl { Ten = "T1" }, new KhuKl { Ten = "T2" } }; cb.Clear();
            KlDay.Them(new List<NetKl> { N("DAY_BC_10", "T1", 0, 0, 9, 0) }, new List<DiemKl> { T("BC_NUTAN", "T1", 9, 0), T("BC_TT", "T1", 0, 0) }, khu, d, new TuyChonKl(), cb);
            t = KlDay.ThemOng(ong, new List<DiemKl> { T("HVT_TU", "T2", 0, 0) }, khu, d, new TuyChonKl(), cb);
            k.Dung("thiếu cao tuyến: không cộng, một câu cho cả dây lẫn ống", t.Count == 0 && cb.Count(c => c.Contains("cao tuyến")) == 1 && cb.Any(c => c.StartsWith("Chưa có cao tuyến ở T1; T2:")), string.Join(" | ", cb.ToArray()));
        }

        static void BaoChay(ThuKiem k, BoDuLieu d)
        {
            List<string> cb = new List<string>(); string[] ma = { "BC_TT", "BC_NGUON_PHU", "BC_TRUYEN_TIN" };
            List<Dong> ds = Gop(d, new TuyChonKl(), null, null, cb, M("BC_NHIET_DC", 4));
            k.Dung("có đầu báo, không thấy tủ: suy ra tủ trung tâm, nguồn phụ, truyền tin", ma.All(m => Tim(ds, m).Dung == 1 && Tim(ds, m).Muc == "BAO_CHAY" && Tim(ds, m).Cach == CachKl.SuyRa));
            ds = Gop(d, new TuyChonKl(), null, null, cb, M("BC_BEAM", 4), M("BC_TT", 2));
            k.Dung("đã đếm được tủ thì giữ số đếm", Tim(ds, "BC_TT").Dung == 2 && Tim(ds, "BC_TT").Cach == CachKl.Dem && Tim(ds, "BC_TRUYEN_TIN").Dung == 1);
            ds = Gop(d, new TuyChonKl(), null, null, cb, M("BC_NUTAN", 2));
            k.Dung("không có đầu báo: không suy ra tủ", ma.All(m => double.IsNaN(Tim(ds, m).May)));
        }

        static void Bom(ThuKiem k, BoDuLieu d)
        {
            // n = 2 + 1 = 3 bơm: rọ hút n, y lọc n, khớp mềm 2n, van một chiều n, công tắc áp 3 / cụm, đồng hồ áp 2n, van an toàn 1 / cụm
            List<string> cb = new List<string>();
            List<Dong> ds = Gop(d, new TuyChonKl(), null, null, cb, M("NUOC_BOM_DIEN", 2), M("NUOC_BOM_BU", 1));
            string[] ma = { "RO_HUT", "Y_LOC", "KHOP_MEM", "HVT_VAN_1C", "CT_AP", "DH_AP", "VAN_AN_TOAN" }; double[] so = { 3, 3, 6, 3, 3, 6, 1 };
            for (int i = 0; i < ma.Length; i++) k.So("cụm 2 bơm điện + 1 bù: " + ma[i], Tim(ds, ma[i]).Dung, so[i], 1e-9);
            k.Dung("phụ kiện bơm in ở mục trạm bơm, không ra dòng nào khác", ds.All(r => r.Muc == "TRAM_BOM") && ds.Count == 9, string.Join(",", ds.Select(r => r.Ma).ToArray()));
            k.Dung("soát: thiếu bình tích áp và tủ điều khiển bơm", cb.Count == 2 && cb.All(c => c.Contains("đếm được 0") && c.Contains("là 1")), string.Join(" | ", cb.ToArray()));
            ds = Gop(d, new TuyChonKl(), null, null, cb, M("NUOC_BOM_DIEN", 2), M("NUOC_BOM_BU", 1), M("Y_LOC", 2));
            k.So("đã đếm được y lọc thì không suy ra", Tim(ds, "Y_LOC").Dung, 2, 1e-9);
            ds = Gop(d, new TuyChonKl { SuyRa = false }, null, null, cb, M("NUOC_BOM_DIEN", 2));
            k.Dung("tắt suy ra", ds.Count == 1);
            ds = Gop(d, new TuyChonKl(), null, null, cb, M("NUOC_BOM_DIEN", 2), M("NUOC_TIEP", 1));
            k.Dung("van một chiều: 2 của bơm ở trạm bơm, 1 của họng tiếp nước ở vách tường", ds.First(r => r.Ma == "HVT_VAN_1C" && r.Muc == "TRAM_BOM").May == 2 && ds.First(r => r.Ma == "HVT_VAN_1C" && r.Muc == "VACH_TUONG").May == 1);
        }

        static void Khu(ThuKiem k, BoDuLieu d)
        {
            List<string> cb = new List<string>();
            List<KhuKl> khu = new List<KhuKl> { new KhuKl { Ten = "T1" }, new KhuKl { Ten = "T2-3", SoTang = 2 } };
            List<ThemKl> them = new List<ThemKl> { new ThemKl { Ma = "DAY_BC_10", Khu = "T2-3", Met = 1.5, DienGiai = "chừa đầu" } };
            List<Dong> ds = Gop(d, new TuyChonKl(), khu, them, cb, M("BINH_BOT", 3, "T1", ""), M("BINH_BOT", 2, "T2-3", ""), M("BINH_CO2", 2, "T1", ""), M("BINH_CO2", 1, "T2-3", ""),
                M("DAY_BC_10", 10, "T1", ""), M("DAY_BC_10", 20, "T2-3", ""), M("VAN_CONG", 1, "T1", ""), M("VAN_CONG", 1, "T2-3", ""));
            Dong b = Tim(ds, "BINH_BOT"), ke = Tim(ds, "BINH_KE"), day = Tim(ds, "DAY_BC_10");
            k.Dung("nhân số tầng: 3 + 2 × 2 = 7", b.May == 7 && b.TheoKhu["T1"] == 3 && b.TheoKhu["T2-3"] == 4);
            // kệ = (7 + 4)/2 = 5,5 → 6; khu T1 (3 + 2)/2 = 2,5 → 3; còn lại 3
            k.Dung("kệ đôi làm tròn lên, tổng các khu khớp", ke.May == 6 && ke.TheoKhu["T1"] == 3 && ke.TheoKhu["T2-3"] == 3);
            k.Dung("soát bình CO2 4 so với 7", cb.Any(c => c.Contains("đếm được 4") && c.Contains("là 7")));
            k.Dung("phần thêm cũng nhân số tầng: 1,5 × 2", day.May == 50 && Math.Abs(day.Them - 3) < 1e-9);
            // bước quét không ghi mục cho van: một dòng ở mục mặc định của mã, 1 + 1 × 2 = 3
            k.Dung("van không rõ tuyến vào mục mặc định của mã", ds.Count(r => r.Ma == "VAN_CONG") == 1 && Tim(ds, "VAN_CONG").Muc == "TRAM_BOM" && Tim(ds, "VAN_CONG").May == 3);
            k.Dung("sắp theo thứ tự mục", ds.Select(r => d.Muc.FindIndex(m => m.Ma == r.Muc)).SequenceEqual(ds.Select(r => d.Muc.FindIndex(m => m.Ma == r.Muc)).OrderBy(x => x)));
        }

        static void Tach(ThuKiem k, BoDuLieu d)
        {
            List<string> cb = new List<string>();
            // 5 tủ, 2 van giảm áp: vòi 5, lăng 5, van góc 5; tủ đôi hai cuộn vòi: vòi 5 × 2 = 10, lăng 5, van góc 5 (bảng thật: tủ đôi 6 ⇒ vòi 12, lăng 6, giảm áp 6, van góc 6)
            Mon[] tu = { M("HVT_TU", 5), M("HVT_GIAM_AP", 2) };
            List<Dong> ds = Gop(d, new TuyChonKl(), null, null, cb, tu);
            k.Dung("tủ vách tường tách, dòng tủ vẫn in", Tim(ds, "HVT_VOI").May == 5 && Tim(ds, "HVT_LANG").May == 5 && Tim(ds, "HVT_VAN_GOC").May == 5 && Tim(ds, "HVT_TU").May == 5 && Tim(ds, "HVT_TU").Ten.StartsWith("Vỏ tủ"));
            BoDuLieu d2 = Thu07_DuLieu.Mau(""); d2.QuyUoc.First(q => q.Ma == "SO_HONG_TU").Tri = 2;
            ds = Gop(d2, new TuyChonKl(), null, null, cb, tu);
            k.Dung("tủ đôi: chỉ cuộn vòi nhân hai", Tim(ds, "HVT_VOI").May == 10 && Tim(ds, "HVT_LANG").May == 5 && Tim(ds, "HVT_VAN_GOC").May == 5);
            TuyChonKl gop = new TuyChonKl(); gop.Tach.Add("HVT_TU"); gop.Tach.Add("BC_TOHOP"); gop.Tach.Add("VT_PHU_ONG");
            ds = Gop(d, gop, null, null, cb, tu);
            k.Dung("gộp tủ vách tường: một dòng", ds.Count(r => !r.An) == 1 && Tim(ds, "HVT_TU").Ten.Contains("van, lăng"));

            Mon[] bc = { M("BC_TOHOP", 4), M("BC_NUTAN", 1), M("ONG_DN100", 10, "", "SPRINKLER"), M("PK_CO90", 3, "", "SPRINKLER") };
            ds = Gop(d, new TuyChonKl(), null, null, cb, bc);
            k.Dung("tổ hợp tách: nút 4 + 1, còi đèn 4", Tim(ds, "BC_NUTAN").May == 5 && Tim(ds, "BC_COI_DEN").May == 4 && double.IsNaN(Tim(ds, "BC_TOHOP").May));
            k.Dung("phụ kiện ống in một lô", Tim(ds, "VT_PHU_ONG").May == 1 && ds.First(r => r.Ma == "PK_CO90").An);
            ds = Gop(d, gop, null, null, cb, bc);
            k.Dung("đổi ngược: tổ hợp để nguyên, phụ kiện đếm cái", Tim(ds, "BC_TOHOP").May == 4 && Tim(ds, "BC_NUTAN").May == 1 && Tim(ds, "PK_CO90").May == 3 && double.IsNaN(Tim(ds, "VT_PHU_ONG").May));

            // ống gió 400x200 EI30: 10 m, chu vi 1,2 m ⇒ 12 m2
            Mon[] gio = { new Mon { Ma = "ONG_GIO_HK", QuyCach = "1000x400", Sl = 5, M2 = 14 }, new Mon { Ma = "ONG_GIO_HK", QuyCach = "400x200 EI30", Sl = 10, M2 = 12 } };
            TuyChonKl m2 = new TuyChonKl { OngGioM2 = true }; m2.Tach.Add("ONG_GIO_HK");
            ds = Gop(d, m2, null, null, cb, gio);
            k.Dung("ống gió in theo m2, bọc EI tách riêng", ds[0].QuyCach == "400x200 EI30" && ds[0].May == 12 && ds[0].Dvt == "m2" && Tim(ds, "GIO_BOC_EI").May == 12 && Tim(ds, "GIO_BOC_EI").QuyCach == "EI30");
        }

        static void Tay(ThuKiem k, BoDuLieu d)
        {
            List<string> cb = new List<string>(); TuyChonKl tc = new TuyChonKl { SuyRa = false };
            List<Dong> cu = Gop(d, tc, null, null, cb, M("BC_KHOI", 10), M("BC_NHIET", 4), M("DAY_BC_10", 60), M("DAY_BC_10_FR", 5));
            Tim(cu, "BC_KHOI").Chot = 12; Tim(cu, "BC_KHOI").GhiChu = "thêm phòng kho"; Tim(cu, "BC_NHIET").Chot = 3; Tim(cu, "DAY_BC_10").HaoHut = 5;
            cu.Add(new Dong { Muc = "BAO_CHAY", Ma = "BC_AC_QUY", Ten = "Ắc quy", Dvt = "bình", Chot = 2, Cach = CachKl.Tay });
            BoDuLieu d2 = Thu07_DuLieu.Mau(""); d2.QuyUoc.First(q => q.Ma == "HH_DAY").Tri = 3; // đổi quy ước giữa hai lần bóc
            List<Dong> moi = Gop(d2, tc, null, null, cb, M("BC_KHOI", 11), M("DAY_BC_10", 70), M("DAY_BC_10_FR", 5));
            KlTinh.GiuSuaTay(moi, cu);
            Dong kh = Tim(moi, "BC_KHOI"), nh = Tim(moi, "BC_NHIET");
            k.Dung("giữ số gõ đè, ghi chú", kh.May == 11 && kh.Dung == 12 && kh.GhiChu == "thêm phòng kho");
            k.Dung("hao hụt sửa tay giữ 5, không sửa thì theo quy ước mới 3", Tim(moi, "DAY_BC_10").HaoHut == 5 && Tim(moi, "DAY_BC_10_FR").HaoHut == 3);
            k.Dung("dòng mất món mà có số gõ: giữ, máy 0, ghi chú", nh.May == 0 && nh.Dung == 3 && nh.GhiChu.Contains("không còn thấy"));
            k.Dung("dòng thêm tay còn", Tim(moi, "BC_AC_QUY").Dung == 2);
            List<Dong> lai = Gop(d, tc, null, null, cb, M("BC_NHIET", 6)); KlTinh.GiuSuaTay(lai, moi);
            k.Dung("món có lại: bỏ câu ghi chú, vẫn giữ số gõ", Tim(lai, "BC_NHIET").May == 6 && Tim(lai, "BC_NHIET").Dung == 3 && Tim(lai, "BC_NHIET").GhiChu == "" && Tim(lai, "BC_KHOI").Dung == 12);
        }

        static double Tong(List<Dong> ds, string dau) { return ds.Where(r => !r.An && r.Ma.StartsWith(dau, StringComparison.Ordinal)).Sum(r => r.Dung); }
        static string Cau(List<string> cb) { return string.Join(" | ", cb.ToArray()); }

        /// Món đã có trên bản vẽ ở mục nào cũng tính. Mon không ghi Muc, đúng như bước quét trả về.
        static void DaVe(ThuKiem k, BoDuLieu d)
        {
            List<string> cb = new List<string>(); TuyChonKl tc = new TuyChonKl();
            // dây 100 + 40, ống luồn đã vẽ 140: không suy ra mét nào
            Mon[] du = { M("DAY_BC_10", 100), M("DAY_DEN_15", 40), M("ONG_LUON_D20", 140) };
            List<Dong> ds = Gop(d, tc, null, null, cb, du);
            k.So("ống luồn vẽ đủ 140 cho dây 100 + 40: tổng 140", Tong(ds, "ONG_LUON"), 140, 1e-9);
            k.Dung("có câu nhắc đã trừ, mỗi mục một câu", cb.Count(c => c.Contains("bản vẽ đã có, trừ ") && c.Contains("không suy ra thêm")) == 2, Cau(cb));
            // tách phụ kiện: khớp 140 × 1,1 / 2,92 = 52,7 → 53; kẹp 140 × 0,9 = 126; hộp nối 140 / 9 = 15,6 → 16
            TuyChonKl tach = new TuyChonKl(); tach.Tach.Add("VT_PHU_DIEN"); ds = Gop(d, tach, null, null, cb, du);
            k.Dung("phụ kiện ống luồn theo 140 m: khớp 53, kẹp 126, hộp nối 16", Tong(ds, "KHOP_LUON") == 53 && Tong(ds, "KEP_LUON") == 126 && Tong(ds, "HOP_NOI") == 16);
            // dây 100, đã vẽ 95: thêm 5
            cb.Clear(); ds = Gop(d, tc, null, null, cb, M("DAY_BC_10", 100), M("ONG_LUON_D20", 95));
            k.Dung("dây 100, ống luồn vẽ 95: suy ra thêm 5 ở mục báo cháy, có nhắc", Math.Abs(Tim(ds, "ONG_LUON").May - 5) < 1e-9 && Tim(ds, "ONG_LUON").Muc == "BAO_CHAY" && cb.Any(c => c.Contains("trừ 95,00 m") && c.Contains("thêm 5,00 m")), Cau(cb));
            // T1 dây 60 vẽ 60, T2 dây 40 vẽ 10: thiếu 30, cả 30 ở T2
            List<KhuKl> khu = new List<KhuKl> { new KhuKl { Ten = "T1" }, new KhuKl { Ten = "T2" } };
            ds = Gop(d, tc, khu, null, cb, M("DAY_BC_10", 60, "T1", ""), M("DAY_BC_10", 40, "T2", ""), M("ONG_LUON_D20", 60, "T1", ""), M("ONG_LUON_D20", 10, "T2", ""));
            Dong luon = Tim(ds, "ONG_LUON"); double t1; luon.TheoKhu.TryGetValue("T1", out t1);
            k.Dung("phần ống luồn thiếu chia đúng khu: T1 0, T2 30", Math.Abs(luon.May - 30) < 1e-9 && t1 == 0 && Math.Abs(luon.TheoKhu["T2"] - 30) < 1e-9);
            // người dùng tự thêm 80 m ống luồn ở đúng mục báo cháy: đã quyết, không suy ra thêm 20
            List<Dong> cu = new List<Dong> { new Dong { Muc = "BAO_CHAY", Ma = "ONG_LUON_D25", Ten = "Ống luồn", Dvt = "m", Chot = 80, Cach = CachKl.Tay } };
            ds = KlTinh.Gop(new List<Mon> { M("DAY_BC_10", 100) }, new List<ThemKl>(), new List<KhuKl>(), d, tc, cb, cu);
            k.So("ống luồn người dùng tự thêm ở cùng mục: giữ 80", Tong(ds, "ONG_LUON"), 80, 1e-9);
            // máng cáp không phải ống luồn: vẫn suy ra 100 m, không sinh khớp, kẹp, hộp nối cho máng
            ds = Gop(d, tc, null, null, cb, M("DAY_BC_10", 100), M("MANG_CAP", 50)); k.So("máng cáp không trừ vào ống luồn", Tim(ds, "ONG_LUON").May, 100, 1e-9);
            ds = Gop(d, tach, null, null, cb, M("MANG_CAP", 100));
            k.Dung("chỉ có máng cáp: không khớp, kẹp, hộp nối ống luồn", ds.Count == 1, string.Join(",", ds.Select(r => r.Ma).ToArray()));

            // 3 bơm + 2 họng tiếp nước, đã vẽ 5 van một chiều: 5, đủ nên không nhắc; vẽ 4: vẫn 4, nhắc theo quy tắc là 3 + 2 = 5
            Func<double, List<Dong>> van = delegate(double n) { cb.Clear(); return Gop(d, tc, null, null, cb, M("NUOC_BOM_DIEN", 3), M("NUOC_TIEP", 2), M("HVT_VAN_1C", n)); };
            k.So("5 van một chiều đã vẽ: tổng 5", Tong(van(5), "HVT_VAN_1C"), 5, 1e-9);
            k.Dung("đủ số thì chỉ ghi ở diễn giải", !cb.Any(c => c.StartsWith("Van một chiều")) && Tim(van(5), "HVT_VAN_1C").DienGiai.Any(s => s.Contains("là 5")), Cau(cb));
            k.So("4 van đã vẽ: tổng 4", Tong(van(4), "HVT_VAN_1C"), 4, 1e-9);
            k.Dung("ít hơn quy tắc: một câu nhắc 4 so với 5", cb.Count(c => c.StartsWith("Van một chiều: bản vẽ đếm được 4,") && c.Contains("là 5")) == 1, Cau(cb));
        }

        /// Số người dùng gõ: không bị giấu khi gộp, trở lại khi đơn vị trở lại, đi theo khi tách tổ hợp.
        /// Dòng thêm tay đứng riêng, cộng vào số máy đo; ghi chú, hao hụt riêng còn khi món vắng rồi có lại; gõ giảm ống luồn thì tổng đúng số gõ.
        static void ThemTay(ThuKiem k, BoDuLieu d)
        {
            List<string> cb = new List<string>(); TuyChonKl tc = new TuyChonKl { SuyRa = false }; BoDuLieu dung = d;
            Func<List<Dong>, Mon[], List<Dong>> lai = (truoc, m) => { cb.Clear(); return KlTinh.Gop(m.ToList(), new List<ThemKl>(), new List<KhuKl>(), dung, tc, cb, truoc); };
            List<Dong> v1 = lai(null, new[] { M("ONG_DN50", 40) }); Dong o50 = Tim(v1, "ONG_DN50"); o50.GhiChu = "theo hiện trạng"; o50.HaoHut = 5;
            v1.Add(new Dong { Muc = o50.Muc, Ma = "ONG_DN80", Ten = "Ống DN80", Dvt = "m", Chot = 30, Cach = CachKl.Tay });
            List<Dong> v2 = lai(v1, new[] { M("ONG_DN80", 50) });
            k.Dung("máy đo 50, thêm tay 30: hai dòng, tổng 80, có câu nhắc", v2.Count(r => r.Ma == "ONG_DN80") == 2 && Tong(v2, "ONG_DN80") == 80 && cb.Any(c => c.Contains("50,00 + 30,00 m")), Cau(cb));
            k.Dung("món vắng mà có ghi chú, hao hụt riêng: không thành dòng trên bảng", v2.All(r => r.Ma != "ONG_DN50" || r.An));
            List<Dong> v3 = lai(lai(v2, new[] { M("ONG_DN80", 50) }), new[] { M("ONG_DN50", 40) });
            k.Dung("món có lại sau hai lần vắng: ghi chú, hao hụt 5 trở lại (40 × 1,05 = 42); thêm tay còn 30", Tim(v3, "ONG_DN50").GhiChu == "theo hiện trạng" && Math.Abs(Tim(v3, "ONG_DN50").DatHang - 42) < 1e-9 && Tong(v3, "ONG_DN80") == 30);
            Dong x = Tim(v3, "ONG_DN50"); x.HaoHut = x.HaoHutMay; x.SuaHh = true; double go = x.HaoHut;
            dung = Thu07_DuLieu.Mau(""); dung.QuyUoc.First(q => q.Ma == "HH_ONG").Tri = go + 7;
            x = Tim(lai(v3, new[] { M("ONG_DN50", 40) }), "ONG_DN50"); k.Dung("hao hụt gõ trùng số máy, đổi quy ước: vẫn số đã gõ", x.HaoHut == go && x.HaoHutMay == go + 7);
            dung = d; tc = new TuyChonKl(); Mon[] luon = { M("DAY_BC_10", 100), M("DAY_NGUON_15", 40), M("ONG_LUON_D20", 140) };
            foreach (double so in new[] { 100.0, 0, 160 }) { List<Dong> a = lai(null, luon); Tim(a, "ONG_LUON_D20").Chot = so; k.So("ống luồn vẽ 140 m, gõ " + so + ": tổng đúng số gõ", Tong(lai(a, luon), "ONG_LUON"), so, 1e-9); }
        }

        /// Qua phần cất trong bản vẽ: ghi JSON, đọc lại như lúc mở bản vẽ. banTruoc: bản plugin trước chưa cất "mat".
        static List<Dong> MoLai(IEnumerable<Dong> ds, bool banTruoc = false)
        {
            System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            return ds.Select(x => KlTinh.DocDong((Dictionary<string, object>)js.DeserializeObject(js.Serialize(KlTinh.VietDong(x).Where(o => !banTruoc || o.Key != "mat").ToDictionary(o => o.Key, o => o.Value))))).ToList();
        }
        static string So3(List<Dong> ds, params string[] ma) { return string.Join(" ", ma.Select(m => Tim(ds, m).Dung.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)).ToArray()); }

        /// Món đã mất (hoặc vắng một lượt) mà người dùng có gõ số, hao hụt, ghi chú: không phần nào được mất im lặng.
        static void DongMat(ThuKiem k, BoDuLieu d)
        {
            List<string> cb = new List<string>(); TuyChonKl tc = new TuyChonKl(); BoDuLieu dung = d, dm = Thu07_DuLieu.Mau(""); dm.DatBoHaoHut(BoDuLieu.BO_DINH_MUC);
            Func<List<Dong>, Mon[], List<Dong>> lai = (truoc, m) => { cb.Clear(); return KlTinh.Gop(m.ToList(), new List<ThemKl>(), new List<KhuKl>(), dung, tc, cb, truoc); };
            Mon[] khoi = { M("BC_KHOI", 2) }; string[] tu = { "HVT_TU", "HVT_VOI", "HVT_LANG", "HVT_VAN_GOC" };

            // 3 tủ gõ 5, tủ bị xoá trên bản vẽ: mỗi tủ 1 vòi, 1 lăng, 1 van góc ⇒ đều 5, dù người dùng viết gì vào ghi chú
            List<Dong> a = lai(null, new[] { M("HVT_TU", 3), khoi[0] }); Tim(a, "HVT_TU").Chot = 5; a = lai(a, khoi);
            k.Chu("tủ mất mà gõ 5: tủ, vòi, lăng, van góc đều 5", So3(a, tu), "5 5 5 5");
            List<Dong> cat = MoLai(a.Where(x => x.Ma == "HVT_TU" && !x.An), true); // bản trước cất chưa có dấu riêng, chỉ có câu trong ghi chú
            k.Chu("  mở bản vẽ cất bằng bản trước: vẫn 5 5 5 5", So3(lai(cat, khoi), tu), "5 5 5 5");
            foreach (string ghi in new[] { "tủ dự phòng", "" })
            {
                Tim(a, "HVT_TU").GhiChu = ghi; List<Dong> mo = lai(MoLai(a.Where(x => x.Ma == "HVT_TU" && !x.An)), khoi), b = lai(a, khoi), c = lai(b, khoi);
                k.Chu("  sửa ghi chú thành \"" + ghi + "\", tính lại hai lần, lưu rồi mở lại: vẫn đủ", So3(b, tu) + " | " + So3(c, tu) + " | " + So3(mo, tu), "5 5 5 5 | 5 5 5 5 | 5 5 5 5");
                k.Dung("  ghi chú của người dùng còn, câu của máy có lại", Tim(c, "HVT_TU").GhiChu.StartsWith(ghi) && Tim(c, "HVT_TU").GhiChu.Contains("không còn thấy"), Tim(c, "HVT_TU").GhiChu);
            }
            a = lai(null, new[] { M("NUOC_BOM_DIEN", 2), khoi[0] }); Tim(a, "NUOC_BOM_DIEN").Chot = 3; a = lai(a, khoi); Tim(a, "NUOC_BOM_DIEN").GhiChu = ""; // mỗi bơm 1 van một chiều, 1 y lọc, 1 rọ hút
            k.Chu("3 bơm gõ tay, bơm mất, xoá trống ghi chú: van một chiều, y lọc, rọ hút vẫn 3", So3(lai(a, khoi), "NUOC_BOM_DIEN", "HVT_VAN_1C", "Y_LOC", "RO_HUT"), "3 3 3 3");
            TuyChonKl tach = new TuyChonKl(); tach.Tach.Add("VT_PHU_DIEN"); Mon[] day = { M("DAY_BC_10", 60) };
            tc = tach; a = lai(null, day); Tim(a, "HOP_NOI").Chot = 20; tc = new TuyChonKl(); a = lai(a, day); Tim(a, "HOP_NOI").GhiChu = "đếm tại chỗ"; a = lai(lai(a, day), day);
            k.Dung("hộp nối gõ 20 lúc tách, gộp lại, sửa ghi chú: còn 20, ghi chú nói đang gộp chứ không nói mất", Tim(a, "HOP_NOI").Dung == 20 && Tim(a, "HOP_NOI").GhiChu.StartsWith("đếm tại chỗ") && Tim(a, "HOP_NOI").GhiChu.Contains("đang gộp") && !Tim(a, "HOP_NOI").GhiChu.Contains("không còn thấy"), Tim(a, "HOP_NOI").GhiChu);

            // hao hụt ống thép 20 %, định mức 0,5 %
            Func<List<Dong>, string, double> dat = (ds, ma) => Math.Round(Tim(ds, ma).DatHang, 6); Mon[] o50 = { M("ONG_DN50", 40), M("ONG_DN100", 10) }, o100 = { M("ONG_DN100", 10) };
            a = lai(null, o50); Tim(a, "ONG_DN50").Chot = 40; a = lai(a, o100); dung = dm;
            k.So("ống mất giữ 40 m, đổi sang định mức: 40 × 1,005 = 40,2", dat(lai(a, o100), "ONG_DN50"), 40.2, 1e-9);
            dung = d; a = lai(null, o50); Dong x50 = Tim(a, "ONG_DN50"); x50.Chot = 40; x50.HaoHut = 20; x50.SuaHh = true; a = lai(a, o100); dung = dm;
            k.So("  tự gõ hao hụt 20 đúng bằng số máy rồi ống mất, đổi định mức: vẫn 40 × 1,2 = 48", dat(lai(lai(a, o100), o100), "ONG_DN50"), 48, 1e-9);
            dung = d; a = lai(null, o50); Tim(a, "ONG_DN50").SuaHh = true; a = lai(a, o100); dung = dm;
            k.So("  không gõ số, chỉ gõ hao hụt 20, ống vắng một lượt rồi có lại: 40 × 1,2 = 48", dat(lai(lai(a, o100), o50), "ONG_DN50"), 48, 1e-9);
            dung = d; Dong t80 = new Dong { Muc = Tim(a, "ONG_DN100").Muc, Ma = "ONG_DN80", Ten = "Ống DN80", Dvt = "m", Chot = 30, HaoHut = 20, HaoHutMay = 20, Cach = CachKl.Tay }; a = lai(null, o100); a.Add(t80); dung = dm;
            k.So("ống thêm tay 30 m theo số máy, đổi định mức: 30 × 1,005 = 30,15", dat(lai(a, o100), "ONG_DN80"), 30.15, 1e-9);
            t80.SuaHh = true; k.So("  tự gõ hao hụt 20 đúng bằng số máy, lưu, mở lại, đổi định mức: vẫn 30 × 1,2 = 36", dat(lai(lai(MoLai(a), o100), o100), "ONG_DN80"), 36, 1e-9);

            // ống gió máy đo 10 m, vỏ 12 m2: gõ 50 m, sang m2, ống vắng một lượt, có lại, về m: vẫn 50 m
            dung = d; TuyChonKl theoM = new TuyChonKl(), m2 = new TuyChonKl { OngGioM2 = true }; Mon[] gio = { new Mon { Ma = "ONG_GIO_HK", QuyCach = "400x200", Sl = 10, M2 = 12 } }, het = new Mon[0];
            tc = theoM; a = lai(null, gio); Tim(a, "ONG_GIO_HK").Chot = 50; tc = m2; a = lai(a, gio); List<Dong> vang = lai(MoLai(lai(a, het)), het), co = lai(vang, gio);
            k.Dung("vắng một lượt rồi có lại ở m2: máy 12, còn câu số gõ cũ 50 m", vang.All(x => x.An) && Tim(co, "ONG_GIO_HK").Dung == 12 && Tim(co, "ONG_GIO_HK").GhiChu.Contains("50 m chưa áp"), Tim(co, "ONG_GIO_HK").GhiChu);
            tc = theoM; k.So("  về m: lại 50 m", Tim(lai(co, gio), "ONG_GIO_HK").Dung, 50, 1e-9);
            Tim(a, "ONG_GIO_HK").Chot = 15; tc = m2; co = lai(lai(a, het), gio); tc = theoM; k.So("  gõ thêm 15 m2 rồi ống mất, có lại: m2 còn 15, m còn 50", Tim(co, "ONG_GIO_HK").Dung * 1000 + Tim(lai(co, gio), "ONG_GIO_HK").Dung, 15050, 1e-9);

            // dòng thêm tay mã tủ: tên người dùng gõ còn nguyên; chưa đổi tên thì theo tách / gộp như dòng máy
            Mon[] tu4 = { M("HVT_TU", 4) }; tc = new TuyChonKl(); TuyChonKl gopTu = new TuyChonKl(); gopTu.Tach.Add("HVT_TU"); a = lai(null, tu4);
            a.Add(new Dong { Muc = Tim(a, "HVT_TU").Muc, Ma = "HVT_TU", Ten = "Tủ chữa cháy ngoài nhà", Dvt = "bộ", Chot = 2, Cach = CachKl.Tay });
            Func<List<Dong>, string> ten = ds => string.Join(" | ", ds.Where(x => x.Ma == "HVT_TU").OrderBy(x => x.Cach).Select(x => x.Ten).ToArray()); string dmTu = d.Tim("HVT_TU").Ten;
            a = lai(a, tu4); k.Chu("tên gõ cho dòng thêm tay mã tủ: tính lại vẫn giữ", ten(a), "Vỏ tủ họng nước vách tường | Tủ chữa cháy ngoài nhà");
            tc = gopTu; k.Chu("  bỏ tách: vẫn giữ", ten(lai(a, tu4)), dmTu + " | Tủ chữa cháy ngoài nhà");
            tc = new TuyChonKl(); a[a.FindIndex(x => x.Cach == CachKl.Tay)].Ten = dmTu; a = lai(a, tu4); k.Chu("  còn tên danh mục: đổi theo dòng máy", ten(a), "Vỏ tủ họng nước vách tường | Vỏ tủ họng nước vách tường");
            tc = gopTu; k.Chu("  rồi bỏ tách: về tên danh mục", ten(lai(a, tu4)), dmTu + " | " + dmTu);
        }

        /// Câu báo nói đúng số nào của máy, số nào của người dùng, đơn vị nào.
        static void CauBao(ThuKiem k, BoDuLieu d)
        {
            List<string> cb = new List<string>(); TuyChonKl tc = new TuyChonKl(); Func<string, double, Dong> tay = (ma, so) => new Dong { Muc = d.Tim(ma).Muc, Ma = ma, Ten = d.Tim(ma).Ten, Dvt = "m", Chot = so, Cach = CachKl.Tay };
            Func<List<Dong>, Mon[], List<Dong>> lai = (truoc, m) => { cb.Clear(); return KlTinh.Gop(m.ToList(), new List<ThemKl>(), new List<KhuKl>(), d, tc, cb, truoc); };
            // dây 100 m, thêm tay 30 m ống luồn: suy ra thêm 70
            List<Dong> a = lai(new List<Dong> { tay("ONG_LUON_D25", 30) }, new[] { M("DAY_BC_10", 100) });
            k.Dung("ống luồn thêm tay 30 m: câu báo nói bạn thêm, không nói bản vẽ đã có", Tong(a, "ONG_LUON") == 100 && cb.Any(c => c.Contains("bạn đã thêm tay, trừ 30,00 m") && c.Contains("thêm 70,00 m")) && !cb.Any(c => c.Contains("bản vẽ đã có")), Cau(cb));
            // vẽ 20 m, thêm tay 30 m: suy ra thêm 50
            Mon[] ve = { M("DAY_BC_10", 100), M("ONG_LUON_D20", 20) }; a = lai(new List<Dong> { tay("ONG_LUON_D25", 30) }, ve);
            k.Dung("vẽ 20 m và thêm tay 30 m: ghi riêng từng phần, còn 50", Tong(a, "ONG_LUON") == 100 && cb.Any(c => c.Contains(d.Tim("ONG_LUON_D20").Ten + ": bản vẽ đã có, trừ 20,00 m; " + d.Tim("ONG_LUON_D25").Ten + ": bạn đã thêm tay, trừ 30,00 m") && c.Contains("thêm 50,00 m")), Cau(cb));
            // vẽ 20 m, gõ đè 45: suy ra thêm 55
            a = lai(null, ve); Tim(a, "ONG_LUON_D20").Chot = 45; a = lai(a, ve);
            k.Dung("vẽ 20 m gõ đè 45: câu báo nói số bạn gõ, còn 55", Tong(a, "ONG_LUON") == 100 && cb.Any(c => c.Contains("bạn đã gõ số, trừ 45,00 m") && c.Contains("thêm 55,00 m")) && !cb.Any(c => c.Contains("bản vẽ đã có")), Cau(cb));

            // ống gió máy 12 m2, dòng thêm tay 30 m cùng quy cách
            Mon[] gio = { new Mon { Ma = "ONG_GIO_HK", QuyCach = "400x200", Sl = 10, M2 = 12 } }; tc = new TuyChonKl { OngGioM2 = true }; a = lai(null, gio); Dong t = tay("ONG_GIO_HK", 30); t.QuyCach = "400x200"; a.Add(t); lai(a, gio);
            k.Dung("máy theo m2, thêm tay theo m: ghi đơn vị từng số, không cộng chung", cb.Count(c => c.StartsWith("Đang cộng cả") && c.Contains("12,00 m2") && c.Contains("30,00 m") && !c.Contains("12,00 + 30,00")) == 1, Cau(cb));
            tc = new TuyChonKl(); lai(a, gio); k.Dung("  cùng theo m: 10,00 + 30,00 m", cb.Any(c => c.Contains("10,00 + 30,00 m")), Cau(cb));
        }

        /// Món trong một block lớn cùng mang handle của block đó: vùng khác nhau chỉ thấy ở chỗ đứng.
        static void CungVung(ThuKiem k)
        {
            Func<string, double[], List<Mon>> mon = (h, x) => x.Select((v, i) => new Mon { Ma = "BC_KHOI", Sl = 1, Handle = h == "" ? "H" + v : h, X = v, Y = 5000 }).ToList();
            List<double[]> p1 = new List<double[]> { new double[] { 0, 0, 20000, 10000 } }, p1b = new List<double[]> { new double[] { -50, -20, 20050, 10050 } }, p2 = new List<double[]> { new double[] { 50000, 0, 90000, 10000 } };
            double[] hai = { 5000, 9000 }, nam = { 55000, 60000, 65000, 70000, 75000 };
            Func<List<Mon>, List<double[]>, List<Mon>, List<double[]>, bool> cung = (a, ka, b, kb) => KlTinh.CungVung(a, ka, b, kb);
            k.Dung("block lớn: vùng 2 cái sang vùng 5 cái là vùng khác", !cung(mon("NEN", hai), p1, mon("NEN", nam), p2));
            k.Dung("  bấm lại hai góc lệch 50 mm: cùng vùng", cung(mon("NEN", hai), p1, mon("NEN", hai), p1b) && cung(mon("", hai), p1, mon("", hai), p1b));
            k.Dung("  không có block lớn: vẫn phân biệt", !cung(mon("", hai), p1, mon("", nam), p2));
            k.Dung("  hai vùng rời nhau cùng không còn món nào: khác", !cung(new List<Mon>(), p1, new List<Mon>(), p2) && cung(new List<Mon>(), p1, new List<Mon>(), p1b));
            // phụ kiện suy từ mạng ống: X, Y theo gốc riêng của mạng, đổi theo lượt quét
            Func<double, List<Mon>> pk = x => new List<Mon> { new Mon { Ma = "ONG_DN50", Handle = "A1", X = 5000 }, new Mon { Ma = "PK_BIT", Handle = "A1", X = x, Nguon = "đầu ống cụt" } };
            k.Dung("  phụ kiện ống lệch gốc: không tính là vùng khác", cung(pk(0), p1, pk(1234), p1b));
            k.Dung("  chọn từng đối tượng, không có khung: so theo món", cung(mon("", hai), null, mon("", hai), p1) && !cung(mon("NEN", hai), null, mon("NEN", nam), null));
        }

        static void GoDe(ThuKiem k, BoDuLieu d)
        {
            List<string> cb = new List<string>(); TuyChonKl tc = new TuyChonKl(), tach = new TuyChonKl(); tach.Tach.Add("VT_PHU_DIEN");
            List<ThemKl> khong = new List<ThemKl>(); List<KhuKl> khu0 = new List<KhuKl>();
            Func<List<Mon>, TuyChonKl, List<Dong>, List<Dong>> lai = (m, t, truoc) => KlTinh.Gop(m, khong, khu0, d, t, cb, truoc);
            List<Mon> mon = new List<Mon> { M("BC_KHOI", 10), M("DAY_BC_10", 60), M("ONG_DN100", 50) };
            List<Dong> cu = lai(mon, tc, null);
            foreach (string ma in new[] { "BC_AC_QUY", "PK_BICH", "HOP_NOI" }) cu.Add(new Dong { Muc = d.Tim(ma).Muc, Ma = ma, Ten = d.Tim(ma).Ten, Dvt = d.Tim(ma).Dvt, Chot = 12, Cach = CachKl.Tay });
            List<Dong> moi = lai(mon, tc, cu), lan3 = lai(mon, tc, moi);
            k.Dung("dòng thêm tay ắc quy, mặt bích, hộp nối vẫn hiện, không câu đã gồm", new[] { "BC_AC_QUY", "PK_BICH", "HOP_NOI" }.All(m => Tim(moi, m).Dung == 12) && !moi.Any(r => r.DienGiai.Any(s => s.StartsWith("đã gồm"))));
            k.Chu("dòng thêm tay: tính lại không đổi", Anh(lan3), Anh(moi));
            // đang tách gõ hộp nối 20, gộp lại: còn 20, không nói bản vẽ mất món; tách lại: hết câu
            cu = lai(mon, tach, null); Tim(cu, "HOP_NOI").Chot = 20;
            moi = lai(mon, tc, cu); Dong hop = Tim(moi, "HOP_NOI");
            k.Dung("gộp lại: hộp nối gõ 20 còn, ghi chú đúng lý do", hop.Dung == 20 && !hop.GhiChu.Contains("không còn thấy") && hop.GhiChu.Contains("đang gộp"), hop.GhiChu);
            Dong hop2 = Tim(lai(mon, tc, moi), "HOP_NOI"); k.Dung("gộp rồi tính lại: vẫn 20, cùng ghi chú", hop2.Dung == 20 && hop2.GhiChu == hop.GhiChu, hop2.GhiChu);
            hop = Tim(lai(mon, tach, moi), "HOP_NOI"); k.Dung("tách lại: 20, máy 60 / 9 → 7, hết ghi chú", hop.Dung == 20 && hop.May == 7 && hop.GhiChu == "", hop.May + " " + hop.GhiChu);

            // ống gió 400x200 máy đo 10 m, vỏ 12 m2; gõ 50 m, sang m2 rồi gõ 15 m2, về m, lại sang m2
            List<Mon> gio = new List<Mon> { new Mon { Ma = "ONG_GIO_HK", QuyCach = "400x200", Sl = 10, M2 = 12 } }; TuyChonKl m2 = new TuyChonKl { OngGioM2 = true };
            cu = lai(gio, tc, null); Tim(cu, "ONG_GIO_HK").Chot = 50;
            List<Dong> v = lai(gio, m2, lai(gio, m2, cu)); Dong g = Tim(v, "ONG_GIO_HK");
            k.Dung("sang m2: số máy 12, nhắc số gõ 50 m", g.Dung == 12 && g.GhiChu.Contains("50 m chưa áp"), g.GhiChu);
            Dong ve = Tim(lai(gio, tc, v), "ONG_GIO_HK"); k.Dung("về m: lại 50, hết ghi chú", ve.Dung == 50 && ve.GhiChu == "", ve.Dung + " " + ve.GhiChu);
            g.Chot = 15; List<Dong> v2 = lai(gio, tc, v); k.So("mỗi đơn vị nhớ số riêng: m là 50", Tim(v2, "ONG_GIO_HK").Dung, 50, 1e-9);
            k.So("m2 là 15", Tim(lai(gio, m2, v2), "ONG_GIO_HK").Dung, 15, 1e-9);

            // tổ hợp để gộp: máy 3, gõ 5; bật tách ra 5 nút, 5 còi đèn; gộp lại vẫn 5
            TuyChonKl gop = new TuyChonKl(); gop.Tach.Add("BC_TOHOP"); mon = new List<Mon> { M("BC_TOHOP", 3) };
            cu = lai(mon, gop, null); Tim(cu, "BC_TOHOP").Chot = 5; moi = lai(mon, tc, cu);
            k.Dung("gõ 5 tổ hợp rồi tách: nút 5, còi đèn 5", Tim(moi, "BC_NUTAN").Dung == 5 && Tim(moi, "BC_COI_DEN").Dung == 5 && double.IsNaN(Tim(moi, "BC_TOHOP").May));
            k.So("gộp lại: tổ hợp 5", Tim(lai(mon, gop, moi), "BC_TOHOP").Dung, 5, 1e-9);

            // bọc EI khi chỉ có ống tăng áp 16 m2, BOC_EI_HS = 1
            TuyChonKl boc = new TuyChonKl(); boc.Tach.Add("ONG_GIO_HK");
            foreach (string ma in new[] { "ONG_GIO_TA", "ONG_GIO_BK" })
                k.So("tách bọc EI chỉ có " + ma, Tim(lai(new List<Mon> { new Mon { Ma = ma, QuyCach = "500x300 EI60", Sl = 10, M2 = 16 } }, boc, null), "GIO_BOC_EI").May, 16, 1e-9);
        }

        static void CuonVoi(ThuKiem k, BoDuLieu d)
        {
            List<string> cb = new List<string>(); TuyChonKl tc = new TuyChonKl();
            Mon doi = M("HVT_TU", 18); doi.QuyCach = "TỦ 2 CUỘN VÒI";
            // 109 × 1 + 18 × 2 = 145 cuộn; lăng 109 + 18 = 127
            List<Dong> ds = Gop(d, tc, null, null, cb, M("HVT_TU", 109), doi);
            k.Dung("109 tủ một cuộn + 18 tủ hai cuộn: 145 cuộn, 127 lăng", Tim(ds, "HVT_VOI").May == 145 && Tim(ds, "HVT_LANG").May == 127);
            k.Dung("diễn giải ghi riêng tủ hai cuộn", Tim(ds, "HVT_VOI").DienGiai.Any(s => s.Contains("[TỦ 2 CUỘN VÒI] 18 × 1 × 2")), Cau(Tim(ds, "HVT_VOI").DienGiai));
            // 18 tủ, ghi "02 cuộn": 36; "12 cuộn" không phải số cuộn của một tủ: theo quy ước 1 ⇒ 18
            foreach (string qc in new[] { "TỦ 02 CUỘN VÒI", "02 cuộn vòi D50", "TỦ 12 CUỘN" }) { Mon x = M("HVT_TU", 18); x.QuyCach = qc; k.So("18 tủ \"" + qc + "\"", Tim(Gop(d, tc, null, null, cb, x), "HVT_VOI").May, qc.Contains("12") ? 18 : 36, 1e-9); }
            // quy ước 2 cuộn: tủ không ghi 109 × 2, tủ ghi 1 cuộn 10 × 1 ⇒ 228
            BoDuLieu d2 = Thu07_DuLieu.Mau(""); d2.QuyUoc.First(q => q.Ma == "SO_HONG_TU").Tri = 2; Mon don = M("HVT_TU", 10); don.QuyCach = "1 cuộn vòi";
            k.So("số ghi ở trạng thái thắng quy ước", Tim(Gop(d2, tc, null, null, cb, M("HVT_TU", 109), don), "HVT_VOI").May, 228, 1e-9);
        }

        static void HaoHut(ThuKiem k, BoDuLieu d)
        {
            List<string> cb = new List<string>(); TuyChonKl tc = new TuyChonKl(); string[] ma = { "KHI_DAN", "ONG_HDPE_D110", "ONG_HDPE_D160", "SET_DAY", "DAY_TIEP_DIA" };
            Mon[] mon = ma.Select(m => M(m, 100)).ToArray(); List<Dong> ds = Gop(d, tc, null, null, cb, mon);
            k.Chu("bảng của bạn, 100 m mỗi thứ: ống 120, dây 110", string.Join(" ", ma.Select(m => Tim(ds, m).DatHang.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)).ToArray()), "120 120 120 110 110");
            k.Dung("ống dẫn khí không sinh phụ kiện ống nước; đủ quy ước thì không nhắc", ds.Count == 5 && !cb.Any(c => c.Contains("quy ước hao hụt")), Cau(cb));
            BoDuLieu dm = Thu07_DuLieu.Mau(""); dm.DatBoHaoHut(BoDuLieu.BO_DINH_MUC); cb.Clear(); ds = Gop(dm, tc, null, null, cb, mon);
            k.Chu("định mức: ống thép dẫn khí 100,5, thứ chưa có định mức để 100", string.Join(" ", ma.Select(m => Tim(ds, m).DatHang.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)).ToArray()), "100.5 100 100 100 100");
            k.Dung("một câu kể đủ bốn thứ chưa có định mức", cb.Count(c => c.StartsWith("Chưa có quy ước hao hụt cho ")) == 1 && ma.Skip(1).All(m => cb.Any(c => c.StartsWith("Chưa có quy ước") && c.Contains(d.Tim(m).Ten))) && !cb.Any(c => c.Contains(d.Tim("KHI_DAN").Ten)), Cau(cb));
        }

        static void Truc(ThuKiem k, BoDuLieu d)
        {
            const string CAU = "chưa cộng ống trục đứng giữa các tầng"; List<string> cb = new List<string>(); TuyChonKl tc = new TuyChonKl();
            List<KhuKl> khu = Enumerable.Range(0, 5).Select(i => new KhuKl { Ten = "Tầng " + (i + 1), CaoSan = 3.6 * i }).ToList();
            Mon[] ong = khu.Select(x => M("ONG_DN100", 10, x.Ten, "")).ToArray();
            Gop(d, tc, khu, null, cb, ong); // 4 × 3,6 = 14,4
            k.Dung("5 tầng có ống: một câu, chênh 14,40 m", cb.Count(c => c.Contains(CAU) && c.Contains("14,40 m") && c.Contains("Thêm dòng")) == 1, Cau(cb));
            foreach (KhuKl x in khu) x.CaoSan = double.NaN; cb.Clear(); Gop(d, tc, khu, null, cb, ong);
            k.Dung("chưa nhập cao sàn: vẫn nhắc, không bịa số chênh", cb.Count(c => c.Contains(CAU) && !c.Contains("chênh")) == 1, Cau(cb));
            cb.Clear(); Gop(d, tc, khu, null, cb, ong[0], M("BC_KHOI", 3, "Tầng 2", "")); k.Dung("một khu có ống: không nhắc trục", !cb.Any(c => c.Contains(CAU)), Cau(cb));
        }

        static string Anh(List<Dong> ds) { return string.Join("\n", ds.Select(r => r.Khoa + "|" + r.May + "|" + r.Dung + "|" + r.HaoHut + "|" + r.An + "|" + r.Ten + "|" + r.GhiChu + "|" + string.Join(";", r.DienGiai.ToArray())).ToArray()); }

        /// Số gõ đè lan sang dòng suy ra; tính lại nhiều lần vẫn ra y như nhau.
        static void Lan(ThuKiem k, BoDuLieu d)
        {
            List<string> cb = new List<string>(); TuyChonKl tc = new TuyChonKl(); List<ThemKl> khong = new List<ThemKl>(); List<KhuKl> khu0 = new List<KhuKl>();
            List<Mon> mon = new List<Mon> { M("HVT_TU", 3), M("DAY_BC_10", 60), M("BINH_BOT", 4), M("BC_NHIET", 6), M("Y_LOC", 2) };
            List<Dong> cu = KlTinh.Gop(mon, khong, khu0, d, tc, cb);
            Tim(cu, "HVT_TU").Chot = 5; Tim(cu, "DAY_BC_10").Chot = 100; Tim(cu, "HVT_LANG").Chot = 9; Tim(cu, "BC_NHIET").Chot = 7; Tim(cu, "Y_LOC").Chot = 0;
            cu.Add(new Dong { Muc = "TRAM_BOM", Ma = "NUOC_BOM_DIEN", Ten = "Bơm của tôi", Dvt = "bộ", Chot = 2, Cach = CachKl.Tay });
            mon.RemoveAll(m => m.Ma == "BC_NHIET");
            List<Dong> moi = KlTinh.Gop(mon, khong, khu0, d, tc, cb, cu);
            k.Dung("gõ 5 tủ (máy 3): vòi 5, van góc 5, lăng giữ số gõ 9", Tim(moi, "HVT_TU").May == 3 && Tim(moi, "HVT_VOI").Dung == 5 && Tim(moi, "HVT_VAN_GOC").Dung == 5 && Tim(moi, "HVT_LANG").May == 5 && Tim(moi, "HVT_LANG").Dung == 9);
            k.So("gõ 100 m dây: ống luồn đặt hàng 100 × 1,1", Tim(moi, "ONG_LUON").DatHang, 110, 1e-9);
            k.Dung("bơm thêm tay 2 bộ: rọ hút 2; y lọc gõ 0 thì không suy ra lại", Tim(moi, "RO_HUT").Dung == 2 && Tim(moi, "Y_LOC").Dung == 0 && Tim(moi, "Y_LOC").May == 2);
            k.Dung("đầu báo mất trên bản vẽ mà có số gõ: vẫn suy ra tủ trung tâm", Tim(moi, "BC_NHIET").Dung == 7 && Tim(moi, "BC_NHIET").GhiChu.Contains("không còn thấy") && Tim(moi, "BC_TT").Dung == 1);
            string a = Anh(moi); KlTinh.GiuSuaTay(moi, cu);
            k.Chu("gọi GiuSuaTay thêm lần nữa: không đổi gì", Anh(moi), a);
            List<Dong> lai = KlTinh.Gop(mon, khong, khu0, d, tc, cb, moi), lan3 = KlTinh.Gop(mon, khong, khu0, d, tc, cb, lai);
            k.Chu("tính lại hai lần: y như nhau", Anh(lan3), Anh(lai));
            k.Dung("dòng thêm tay không nhân đôi, không đụng dòng cũ", lan3.Count(r => r.Ma == "NUOC_BOM_DIEN") == 1 && !cu.Contains(lan3.First(r => r.Ma == "NUOC_BOM_DIEN")));
            Tim(lan3, "HVT_TU").Chot = double.NaN;
            k.So("bỏ số gõ: vòi về số máy 3", Tim(KlTinh.Gop(mon, khong, khu0, d, tc, cb, lan3), "HVT_VOI").Dung, 3, 1e-9);

            // Ống luồn gõ 50: hộp nối 50 / 9 = 5,56 → 6
            TuyChonKl tach = new TuyChonKl(); tach.Tach.Add("VT_PHU_DIEN");
            cu = Gop(d, tach, null, null, cb, M("DAY_BC_10", 60)); Tim(cu, "ONG_LUON").Chot = 50;
            moi = KlTinh.Gop(new List<Mon> { M("DAY_BC_10", 60) }, khong, khu0, d, tach, cb, cu);
            k.Dung("gõ đè dòng ống luồn suy ra: hộp nối theo", Tim(moi, "ONG_LUON").May == 60 && Tim(moi, "ONG_LUON").Dung == 50 && Tim(moi, "HOP_NOI").Dung == 6);

            // Hai khu 3 + 2 tủ, gõ 8: vòi 8, không biết của khu nào nên không chia
            mon = new List<Mon> { M("HVT_TU", 3, "T1", ""), M("HVT_TU", 2, "T2", "") }; List<KhuKl> khu = new List<KhuKl> { new KhuKl { Ten = "T1" }, new KhuKl { Ten = "T2" } };
            cu = KlTinh.Gop(mon, khong, khu, d, tc, cb); Tim(cu, "HVT_TU").Chot = 8;
            moi = KlTinh.Gop(mon, khong, khu, d, tc, cb, cu);
            k.Dung("hai khu, gõ đè tổng: vòi 8, không chia khu", Tim(cu, "HVT_VOI").TheoKhu["T1"] == 3 && Tim(moi, "HVT_VOI").Dung == 8 && Tim(moi, "HVT_VOI").TheoKhu.Count == 0);
        }
    }
}
