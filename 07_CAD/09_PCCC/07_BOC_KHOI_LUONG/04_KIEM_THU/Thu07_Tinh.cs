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
            Day(k, d); Bom(k, d); Khu(k, d); Tach(k, d); Tay(k, d);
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
            k.So("đặt hàng 67,10 × 1,01", day.DatHang, 67.771, 1e-9);
            k.So("ống luồn suy ra = mét dây, đặt hàng × 1,02", Tim(ds, "ONG_LUON").DatHang, 68.442, 1e-9);
            k.Dung("dây báo cháy, ống luồn vào mục báo cháy", day.Muc == "BAO_CHAY" && Tim(ds, "ONG_LUON").Muc == "BAO_CHAY" && Tim(ds, "ONG_LUON").Cach == CachKl.SuyRa);
            k.Dung("diễn giải đủ phần", day.DienGiai.Contains("mặt bằng 60,00 m") && day.DienGiai.Contains("xuống 1 Nút ấn báo cháy × 2 × 1,80 m = 3,60 m"), string.Join(" | ", day.DienGiai.ToArray()));

            // Tách vật tư phụ điện: hộp nối 67,1/9 = 7,46 → 8; khớp 67,1 × 1,1/2,92 = 25,28 → 26; kẹp 67,1 × 0,9 = 60,39 → 61
            TuyChonKl tach = new TuyChonKl { CaoTuyen = 3.2 }; tach.Tach.Add("VT_PHU_DIEN");
            ds = Gop(d, tach, null, t, cb, M("DAY_BC_10", 60));
            k.Dung("tách vật tư phụ điện", Tim(ds, "HOP_NOI").May == 8 && Tim(ds, "KHOP_LUON").May == 26 && Tim(ds, "KEP_LUON").May == 61 && double.IsNaN(Tim(ds, "VT_PHU_DIEN").May));

            // Hai tuyến, mỗi tuyến đầu gần tủ cách 12 × 5: 2 × 17 = 34; xuống tủ 2 × 1,7 = 3,4; chừa 2 × 0,15 = 0,3. Nhánh chữ T không thành tuyến thứ ba.
            tb = new List<DiemKl> { T("BC_TT", "", 0, 0) }; cb.Clear();
            List<NetKl> hai = new List<NetKl> { N("DAY_BC_10", "", 40, 5, 12, 5), N("DAY_BC_10", "", 12, -5, 40, -5), N("DAY_BC_10", "", 20, 5.05, 20, 8) };
            t = KlDay.Them(hai, tb, khong, d, tc, cb);
            k.Dung("không chia khu mà cộng đoạn về tủ: có nhắc chọn Khu", cb.Count(c => c.StartsWith("Không chia khu: ")) == 1, string.Join(" | ", cb.ToArray()));
            k.So("hai tuyến về tủ đi X/Y: 34 m", t.Where(x => x.DienGiai.StartsWith("về tủ")).Sum(x => x.Met), 34, 1e-9);
            k.So("hai tuyến: 34 + 3,4 + 0,3", Met(t, "DAY_BC_10"), 37.7, 1e-9);
            // Qua khung thiết bị: hai nét hở nhau 0,4 m ở hai mép đầu báo rộng 0,4 là một tuyến ⇒ về tủ một lần 12 + 5 = 17
            t = KlDay.Them(new List<NetKl> { N("DAY_BC_10", "", 12, 5, 19.8, 5), N("DAY_BC_10", "", 20.2, 5, 40, 5) }, new List<DiemKl> { tb[0], T("BC_KHOI", "", 20, 5) }, khong, d, tc, cb);
            k.So("nối qua khung đầu báo: về tủ một lần", t.Where(x => x.DienGiai.StartsWith("về tủ")).Sum(x => x.Met), 17, 1e-9);

            cb.Clear(); t = KlDay.Them(hai, tb, khong, d, new TuyChonKl(), cb);
            k.Dung("thiếu cao tuyến: bỏ đoạn đứng, có nhắc", Math.Abs(Met(t, "DAY_BC_10") - 34.3) < 1e-9 && cb.Any(c => c.Contains("cao tuyến")));
            cb.Clear(); t = KlDay.Them(hai, new List<DiemKl>(), khong, d, tc, cb);
            k.Dung("không thấy tủ: không cộng, có nhắc", t.Count == 0 && cb.Any(c => c.StartsWith("Không thấy")));

            // Mạch vòng hai đầu về tủ: 2 × (1,7 + 0,15) = 3,7
            t = KlDay.Them(new List<NetKl> { N("DAY_LOOP", "", 0, 0, 20, 0, 20, 10, 0, 10, 0, 0) }, tb, khong, d, tc, cb);
            k.So("mạch vòng xuống tủ hai đầu", Met(t, "DAY_LOOP"), 3.7, 1e-9);
            // Tổ hợp: tín hiệu xuống nút 2 × 1,8 + 0,15 = 3,75; nguồn tới chuông 2 × (3,2 − 2,5) + 0,15 = 1,55. Không có tủ nên không có đoạn về tủ.
            t = KlDay.Them(new List<NetKl> { N("DAY_BC_10", "", 0, 0, 9, 0), N("DAY_NGUON_15", "", 0, 0.1, 9, 0.1) }, new List<DiemKl> { T("BC_TOHOP", "", 9, 0) }, khong, d, tc, cb);
            k.So("tổ hợp, dây tín hiệu", Met(t, "DAY_BC_10"), 3.75, 1e-9); k.So("tổ hợp, dây nguồn", Met(t, "DAY_NGUON_15"), 1.55, 1e-9);

            // Tầng 2 cao 4,2, tủ tầng 1 cao 0: 4,2 + 1,7 + 0,15 = 6,05; không lấy dx giữa hai mặt bằng vẽ cạnh nhau
            List<KhuKl> tang = new List<KhuKl> { new KhuKl { Ten = "T1", CaoSan = 0 }, new KhuKl { Ten = "T2", CaoSan = 4.2 } };
            List<NetKl> tren = new List<NetKl> { N("DAY_BC_10", "T2", 500, 0, 520, 0) }; List<DiemKl> tu1 = new List<DiemKl> { T("BC_TT", "T1", 0, 0) };
            t = KlDay.Them(tren, tu1, tang, d, tc, cb);
            k.Dung("đã chia khu: không nhắc chọn Khu", !cb.Any(c => c.StartsWith("Không chia khu: ")));
            k.So("khác tầng cộng chênh cao sàn", Met(t, "DAY_BC_10"), 6.05, 1e-9);
            tang[1].CaoSan = double.NaN; cb.Clear(); t = KlDay.Them(tren, tu1, tang, d, tc, cb);
            k.Dung("thiếu cao sàn: bỏ chênh tầng, có nhắc", Math.Abs(Met(t, "DAY_BC_10") - 1.85) < 1e-9 && cb.Any(c => c.Contains("cao độ sàn")));
            k.Dung("tắt cộng thêm", KlDay.Them(hai, tb, khong, d, new TuyChonKl { CongThem = false }, cb).Count == 0);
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
        }

        static void Khu(ThuKiem k, BoDuLieu d)
        {
            List<string> cb = new List<string>();
            List<KhuKl> khu = new List<KhuKl> { new KhuKl { Ten = "T1" }, new KhuKl { Ten = "T2-3", SoTang = 2 } };
            List<ThemKl> them = new List<ThemKl> { new ThemKl { Ma = "DAY_BC_10", Khu = "T2-3", Met = 1.5, DienGiai = "chừa đầu" } };
            List<Dong> ds = Gop(d, new TuyChonKl(), khu, them, cb, M("BINH_BOT", 3, "T1", ""), M("BINH_BOT", 2, "T2-3", ""), M("BINH_CO2", 2, "T1", ""), M("BINH_CO2", 1, "T2-3", ""),
                M("DAY_BC_10", 10, "T1", ""), M("DAY_BC_10", 20, "T2-3", ""), M("VAN_CONG", 1, "T1", "SPRINKLER"), M("VAN_CONG", 1, "T1", ""));
            Dong b = Tim(ds, "BINH_BOT"), ke = Tim(ds, "BINH_KE"), day = Tim(ds, "DAY_BC_10");
            k.Dung("nhân số tầng: 3 + 2 × 2 = 7", b.May == 7 && b.TheoKhu["T1"] == 3 && b.TheoKhu["T2-3"] == 4);
            // kệ = (7 + 4)/2 = 5,5 → 6; khu T1 (3 + 2)/2 = 2,5 → 3; còn lại 3
            k.Dung("kệ đôi làm tròn lên, tổng các khu khớp", ke.May == 6 && ke.TheoKhu["T1"] == 3 && ke.TheoKhu["T2-3"] == 3);
            k.Dung("soát bình CO2 4 so với 7", cb.Any(c => c.Contains("đếm được 4") && c.Contains("là 7")));
            k.Dung("phần thêm cũng nhân số tầng: 1,5 × 2", day.May == 50 && Math.Abs(day.Them - 3) < 1e-9);
            k.Dung("van theo mục của tuyến", ds.Count(r => r.Ma == "VAN_CONG") == 2 && ds.Any(r => r.Ma == "VAN_CONG" && r.Muc == "SPRINKLER") && ds.Any(r => r.Ma == "VAN_CONG" && r.Muc == "TRAM_BOM"));
            k.Dung("sắp theo thứ tự mục", ds.Select(r => d.Muc.FindIndex(m => m.Ma == r.Muc)).SequenceEqual(ds.Select(r => d.Muc.FindIndex(m => m.Ma == r.Muc)).OrderBy(x => x)));
        }

        static void Tach(ThuKiem k, BoDuLieu d)
        {
            List<string> cb = new List<string>();
            // 5 tủ, 2 van giảm áp: vòi 5, lăng 5, van góc 5 − 2 = 3; hai họng mỗi tủ: vòi 10, van góc 5 × 2 − 2 = 8
            Mon[] tu = { M("HVT_TU", 5), M("HVT_GIAM_AP", 2) };
            List<Dong> ds = Gop(d, new TuyChonKl(), null, null, cb, tu);
            k.Dung("tủ vách tường tách, dòng tủ vẫn in", Tim(ds, "HVT_VOI").May == 5 && Tim(ds, "HVT_LANG").May == 5 && Tim(ds, "HVT_VAN_GOC").May == 3 && Tim(ds, "HVT_TU").May == 5 && Tim(ds, "HVT_TU").Ten.StartsWith("Vỏ tủ"));
            BoDuLieu d2 = Thu07_DuLieu.Mau(""); d2.QuyUoc.First(q => q.Ma == "SO_HONG_TU").Tri = 2;
            ds = Gop(d2, new TuyChonKl(), null, null, cb, tu);
            k.Dung("hai họng mỗi tủ, trừ thẳng van giảm áp", Tim(ds, "HVT_VOI").May == 10 && Tim(ds, "HVT_VAN_GOC").May == 8);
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
    }
}
