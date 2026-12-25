// Thử nhận theo hình học: bảng ký hiệu, dải nét mẫu layer, nét ống vẽ lặp, đầu phun nằm trên ống. Toạ độ mét.
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.KhoiLuong;

namespace TKPCCC.TinhToan
{
    public static class Thu07_LoaiTru
    {
        static DiemKl Kh(string h, double x, double y) { return new DiemKl { Handle = h, X = x, Y = y, W = 0.6, H = 0.6 }; }
        // chữ cao 0,25 m, mép trái ở x
        static ChuKl Chu(string s, double x, double y) { double w = 0.2 * s.Length; return new ChuKl { Chu = s, X = x + w / 2, Y = y, W = w, H = 0.25 }; }
        static NetKl Net(string h, string lop, double x0, double y0, double x1, double y1) { return new NetKl { Handle = h, Lop = lop, P = new[] { x0, y0, x1, y1 }, Dai = Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)) }; }
        static NetKl Chu4(string h, double x0, double y0, double x1, double y1) { return new NetKl { Handle = h, Lop = "FF", P = new[] { x0, y0, x1, y0, x1, y1, x0, y1, x0, y0 }, Dai = 2 * (x1 - x0 + y1 - y0) }; }
        static NetKl On(string h, string ma, double x0, double y0, double x1, double y1) { NetKl n = Net(h, "$." + ma, x0, y0, x1, y1); n.Ma = "ONG_" + ma; return n; }
        static string Gop(IEnumerable<string> s) { return string.Join(" ", s.OrderBy(x => x, StringComparer.Ordinal).ToArray()); }

        public static void Chay(ThuKiem k)
        {
            NhanDangKl nd = Thu07_NhanDang.Mau();
            string[] ten = { "ĐẦU BÁO CHÁY KHÓI", "ĐẦU BÁO NHIỆT", "NÚT ẤN BÁO CHÁY", "KÝ HIỆU LẠ" };
            List<DiemKl> kh = new List<DiemKl>(); List<ChuKl> chu = new List<ChuKl>();
            // bảng bốn hàng cách 1,5 m, hai cột ký hiệu (mặt bằng x = 0, mặt cắt x = 1,5), tên ở x = 2,5; hàng cuối máy không biết tên vẫn thuộc bảng
            for (int i = 0; i < 4; i++) { kh.Add(Kh("a" + i, 0, -1.5 * i)); kh.Add(Kh("b" + i, 1.5, -1.5 * i)); chu.Add(Chu(ten[i], 2.5, -1.5 * i)); }
            // mặt bằng: ba đầu báo thẳng cột không có chữ; ba miệng gió thẳng cột có nhãn cỡ; một nút ấn có nhãn lẻ
            for (int i = 0; i < 3; i++)
            {
                kh.Add(Kh("d" + i, 30, 5 * i)); kh.Add(Kh("m" + i, 50, 3 * i)); chu.Add(Chu(new[] { "SEAG 400x400", "SAG 600x400", "SEAG 300x300" }[i], 50.5, 3 * i));
            }
            kh.Add(Kh("n", 70, 0)); chu.Add(Chu("NÚT ẤN BÁO CHÁY", 70.5, 0));
            k.Chu("bảng ký hiệu: đủ 8 ký hiệu của bảng, không đụng mặt bằng", Gop(KlLoaiTru.BangKyHieu(kh, chu, nd)), "a0 a1 a2 a3 b0 b1 b2 b3");
            // đoạn ghi chú cao 6 m (12 dòng) bên phải mặt bằng không kéo tầm tìm ra xa
            string dai1 = string.Join(" ", Enumerable.Repeat("ĐẦU BÁO NHIỆT LẮP", 20).ToArray()); chu.Add(new ChuKl { Chu = dai1, X = 40, Y = 5, W = 7, H = 6 });
            k.Chu("có thêm đoạn ghi chú nhiều dòng", Gop(KlLoaiTru.BangKyHieu(kh, chu, nd)), "a0 a1 a2 a3 b0 b1 b2 b3");
            k.Chu("hai hàng chưa thành bảng", Gop(KlLoaiTru.BangKyHieu(kh.Take(4).ToList(), chu.Take(2).ToList(), nd)), "");
            // bảng phần lớn hàng vẽ bằng nét rời: chỉ hộp họng là block; năm chữ thẳng mép x = 82,5 cách 1,5 m, tiêu đề GHI CHÚ ngay trên
            List<DiemKl> kh1 = new List<DiemKl> { Kh("g", 81, -1.5) };
            List<ChuKl> cot = new[] { "MÁY BƠM PCCC", "HỘP CHỮA CHÁY VÁCH TƯỜNG", "ĐẦU BÁO NHIỆT", "NÚT ẤN BÁO CHÁY" }.Select((s, i) => Chu(s, 82.5, -1.5 * i)).ToList();
            k.Chu("một ký hiệu cạnh cột tên thiết bị, không có tiêu đề: có thể là nhãn thật, giữ", Gop(KlLoaiTru.BangKyHieu(kh1, cot, nd)), "");
            k.Chu("có tiêu đề GHI CHÚ ngay trên cột: là bảng ký hiệu", Gop(KlLoaiTru.BangKyHieu(kh1, cot.Concat(new[] { Chu("GHI CHÚ", 82.5, 1.5) }).ToList(), nd)), "g");
            k.Chu("tiêu đề ở xa phía trên 20 m: giữ", Gop(KlLoaiTru.BangKyHieu(kh1, cot.Concat(new[] { Chu("GHI CHÚ", 82.5, 20) }).ToList(), nd)), "");
            k.Chu("dưới tiêu đề chỉ có một tên thiết bị và câu thường: giữ", Gop(KlLoaiTru.BangKyHieu(kh1, new List<ChuKl> { Chu("GHI CHÚ", 82.5, 0), cot[1], Chu("LẮP CAO 1,25 M", 82.5, -3), Chu("XEM BẢN VẼ KHÁC", 82.5, -4.5) }, nd)), "");
            k.Chu("bản vẽ không có chữ", Gop(KlLoaiTru.BangKyHieu(kh, new List<ChuKl>(), nd)), "");

            // (a) năm nét 10 m cách đều 1 m, năm layer
            List<NetKl> net = Enumerable.Range(0, 5).Select(i => Net("u" + i, "L" + i, 0, i, 10, i)).ToList();
            k.Chu("nét mẫu ngắn cách đều", Gop(KlLoaiTru.NetMauLayer(net)), "u0 u1 u2 u3 u4");
            k.Chu("bốn nét thì chưa", Gop(KlLoaiTru.NetMauLayer(net.Take(4).ToList())), "");
            k.Chu("năm nhánh cùng một layer là ống thật", Gop(KlLoaiTru.NetMauLayer(Enumerable.Range(0, 5).Select(i => Net("v" + i, "ONG", 0, 3 * i, 10, 3 * i)).ToList())), "");
            // (b) dải thật: dài 380, 399, 454, 525, 597 m, lồng nhau (tâm x = 0), cách 80, 70, 60, 30 m; kèm một ống 60 m và năm tuyến 60 m trong xưởng
            double[] dai = { 380, 399, 454, 525, 597 }, y = { 0, -80, -150, -210, -240 };
            net = Enumerable.Range(0, 5).Select(i => Net("w" + i, "L" + i, -dai[i] / 2, y[i], dai[i] / 2, y[i])).ToList();
            net.Add(Net("ong", "L0", 1000, 0, 1060, 0));
            net.Add(Net("gio", "GIO", -300, -700, 300, -700)); net.Add(Net("la", "0", -30, 200, 30, 200));   // ống gió của bộ mẫu cách 460 m; ống thật 60 m trên layer 0
            for (int i = 0; i < 5; i++) net.Add(Net("x" + i, "L" + i, 1000, 100 + 7 * i * i, 1060 + 5 * i, 100 + 7 * i * i));
            k.Chu("nét mẫu dài của bộ layer người dùng", Gop(KlLoaiTru.NetMauLayer(net)), "gio w0 w1 w2 w3 w4");

            // ----- khung bảng kẻ nhờ layer ống: 20 × 3 m, bốn nét ngang, hai cạnh, ba vách giữa chỉ cao 2 m; bốn cột nên cần từ bốn chữ -----
            List<NetKl> bang = new List<NetKl>();
            foreach (double yy in new[] { 0.0, 1, 2, 3 }) bang.Add(Net("h" + yy, "FF", 0, yy, 20, yy));
            bang.Add(Net("c0", "FF", 0, 3, 0, 0)); bang.Add(Net("c1", "FF", 20, 0, 20, 3)); foreach (double xx in new[] { 5.0, 10, 15 }) bang.Add(Net("v" + xx, "FF", xx, 0, xx, 2));
            bang.Add(Net("ngoai", "FF", 20, 1, 30, 1));
            List<ChuKl> o4 = new[] { "Khu vực", "Diện tích", "Số bình", "Ghi chú" }.Select((s, i) => Chu(s, 1 + 5 * i, 1.5)).ToList(); List<DiemKl> koKh = new List<DiemKl>();
            k.Chu("khung bảng: chín nét, ống nối ra ngoài thì giữ", Gop(KlLoaiTru.KhungBang(bang, koKh, o4, nd)), "c0 c1 h0 h1 h2 h3 v10 v15 v5");
            k.Chu("ba chữ cho bốn cột: chưa chắc là bảng", Gop(KlLoaiTru.KhungBang(bang, koKh, o4.Take(3).ToList(), nd)), "");
            k.Chu("mạng ô lưới ghi cỡ ống: giữ", Gop(KlLoaiTru.KhungBang(bang, koKh, Enumerable.Range(0, 8).Select(i => Chu("DN25", 1 + 2 * i, 1.5)).ToList(), nd)), "");
            k.Chu("có đầu phun nằm trên nét: là ống", Gop(KlLoaiTru.KhungBang(bang, new List<DiemKl> { Kh("p", 7, 1) }, o4, nd)), "");

            // mạch vòng ngoài nhà 90 × 60 m ô 30 × 30 m, tên nhà cao 1 m ở giữa ô: ống thật, dù layer ghi cỡ hay không
            List<ChuKl> sauNha = Enumerable.Range(0, 6).Select(i => new ChuKl { Chu = "NHÀ KHO " + (i + 1), X = 15 + 30 * (i % 3), Y = 15 + 30 * (i / 3), W = 6, H = 1 }).ToList();
            foreach (string maLop in new[] { "", "ONG_DN150" })
            {
                List<NetKl> vong = Enumerable.Range(0, 3).Select(i => Net("n" + i, "ONG", 0, 30 * i, 90, 30 * i)).Concat(Enumerable.Range(0, 4).Select(i => Net("d" + i, "ONG", 30 * i, 0, 30 * i, 60))).ToList();
                foreach (NetKl n in vong) n.Ma = maLop;
                k.Chu("mạch vòng ô lưới quanh sáu nhà kho: giữ " + maLop, Gop(KlLoaiTru.KhungBang(vong, koKh, sauNha, nd)), "");
                foreach (NetKl n in bang) n.Ma = maLop;
                k.Chu("khung bảng trên layer có ghi cỡ ống: giữ " + maLop, Gop(KlLoaiTru.KhungBang(bang, koKh, o4, nd)), maLop == "" ? "c0 c1 h0 h1 h2 h3 v10 v15 v5" : "");
            }
            // bảng ký hiệu mỗi hàng một hình chữ nhật kín 20 × 1,5 m xếp chồng (lệch nhau 2 mm), một vách đứng, một nét mẫu ống trong ô; ống thật ở ngoài
            List<NetKl> chong = Enumerable.Range(0, 4).Select(i => Chu4("o" + i, 100, 1.5 * i + 0.002 * (i % 2), 120, 1.5 * i + 1.5)).ToList();
            chong.Add(Net("vach", "FF", 105, 0, 105, 6)); chong.Add(Net("mau", "FF", 101, 0.7, 104, 0.7)); chong.Add(Net("ngoai", "FF", 118, 3, 130, 3));
            List<ChuKl> hangChu = Enumerable.Range(0, 4).Select(i => Chu("Van chặn mặt bích", 107, 0.7 + 1.5 * i)).ToList();
            k.Chu("bảng ký hiệu bằng chữ nhật xếp chồng", Gop(KlLoaiTru.KhungBang(chong, koKh, hangChu, nd)), "mau o0 o1 o2 o3 vach");
            k.Chu("hai chữ nhật chồng nhau thì chưa phải bảng", Gop(KlLoaiTru.KhungBang(chong.Where(n => n.Handle != "o2" && n.Handle != "o3").ToList(), koKh, hangChu, nd)), "");
            k.Chu("chữ nhật có đầu phun trên cạnh: là ống", Gop(KlLoaiTru.KhungBang(chong, new List<DiemKl> { Kh("p", 110, 1.5) }, hangChu, nd)), "");

            // ----- ống chính trên layer lạ: vòng 10 × 40 m, tám nhánh DN32 dài 2 m đấu vào; tường cũng bị tám nhánh chạm nhưng chỉ ở một nét 40 m trong 240 m -----
            List<NetKl> nhanh = Enumerable.Range(0, 8).Select(i => On("nh" + i, "DN32", 10, 2 + 4 * i, 12, 2 + 4 * i)).ToList();
            List<NetKl> la = new List<NetKl> { new NetKl { Handle = "vong", Lop = "fire", P = new double[] { 0, 0, 10, 0, 10, 40, 0, 40, 0, 0 }, Dai = 100 }, Net("t0", "TG", 12, 0, 12, 40), Net("t1", "TG", 60, 0, 260, 0) };
            k.Chu("vòng ống chính nhận theo nhánh, tường thì không", string.Join(" ", KlLoaiTru.OngChinh(la, nhanh).Select(p => p.Key + "=" + p.Value).ToArray()), "fire=8");
            k.So("bảy nhánh: chưa đủ", KlLoaiTru.OngChinh(la, nhanh.Take(7).ToList()).Count, 0, 0);
            k.Chu("ký hiệu nằm trên ống", Gop(KlLoaiTru.TrenOng(new List<DiemKl> { Kh("tren", 11, 2.2), Kh("canh", 11, 4) }, nhanh)), "tren"); // cỡ 0,6 ⇒ cách tim tối đa 0,3

            // ----- ống vẽ lẫn trên layer cột: ba nhánh 10 m cách 3 m, mỗi nhánh bốn đầu phun; ống chính 6 m đấu đầu ba nhánh, nối tiếp 20 m; cùng nhóm nét còn cột vuông, đường dẫn chữ xiên chạm ống, tường không chạm. Trục nhà đi qua hai đầu phun của hai nhánh -----
            Dictionary<string, List<NetKl>> nen = new Dictionary<string, List<NetKl>>();
            nen["COT|1"] = Enumerable.Range(0, 3).Select(i => Net("nh" + i, "COT", 0, 3 * i, 10, 3 * i)).Concat(new[] { Net("chinh", "COT", 0, 0, 0, 6), Net("noi", "COT", 0, 6, 0, 26), Net("dan", "COT", 5, 3, 6, 4.5), Net("tuong", "COT", -5, -1, 15, -1), Chu4("cot", 9.9, 5.9, 10.5, 6.5) }).ToList();
            nen["TRUC|8"] = new List<NetKl> { Net("truc", "TRUC", 4.5, -10, 4.5, 40), Net("truc2", "TRUC", 7.5, -10, 7.5, 40) };
            List<DiemKl> dauCot = Enumerable.Range(0, 12).Select(i => Kh("p" + i, 1.5 + 3 * (i % 4) - (i % 4 == 3 ? 1 : 0), 3 * (i / 4) + 0.03)).ToList();
            Func<List<DiemKl>, string> theoDau = ds => string.Join(" ", KlLoaiTru.OngTheoDau(nen, ds).Select(x => x.Key + ":" + Gop(new HashSet<string>(x.Value.Select(n => n.Handle)))).ToArray());
            k.Chu("ống trên layer cột nhận theo đầu phun, lan theo đầu ống", theoDau(dauCot), "COT|1:chinh nh0 nh1 nh2 noi");
            k.Chu("hai nhánh có đầu phun: chưa đủ", theoDau(dauCot.Take(8).ToList()), "");
            k.Chu("đầu phun lệch tim 0,1 m: không phải ống", theoDau(dauCot.Select(d => Kh(d.Handle, d.X, d.Y + 0.1)).ToList()), "");
            k.Chu("đầu phun chưa nằm trên ống đã biết", string.Join(" ", KlLoaiTru.NgoaiOng(dauCot, new List<NetKl> { On("biet", "DN25", 0, 3, 10, 3), On("biet2", "DN25", 0, 6, 10, 6) }).Select(d => d.Handle).ToArray()), "p0 p1 p2 p3");

            // ----- ống vẽ lặp: tám nhánh cách 3 m, mỗi nhánh mảnh DN32 dài 5 m nối tiếp mảnh DN40 dài 2,6 m; bên phải 100 m có tám mảnh DN40 chép rời; n0 vẽ hai lần, một lần ngược chiều -----
            List<NetKl> mang = new List<NetKl>();
            for (int i = 0; i < 8; i++) { mang.Add(On("n" + i, "DN32", 3 * i, 0, 3 * i, 5)); mang.Add(On("t" + i, "DN40", 3 * i, 5, 3 * i, 7.6)); mang.Add(On("r" + i, "DN40", 100 + 3 * i, 5, 100 + 3 * i, 7.6)); }
            mang.Add(On("n0b", "DN32", 0, 5, 0, 0));
            HashSet<string> trung = new HashSet<string>(), roi = new HashSet<string>();
            KlLoaiTru.NetLap(mang, trung, roi);
            k.Chu("nét trùng khít, kể cả vẽ ngược chiều", Gop(trung), "n0b");
            k.Chu("tám mảnh chép rời không nối ống nào", Gop(roi), "r0 r1 r2 r3 r4 r5 r6 r7");
            // tầng điển hình: chép đủ cả DN32 thì là ống thật
            for (int i = 0; i < 8; i++) mang.Add(On("s" + i, "DN32", 100 + 3 * i, 0, 100 + 3 * i, 5));
            trung.Clear(); roi.Clear(); KlLoaiTru.NetLap(mang, trung, roi);
            k.Chu("tầng điển hình chép đủ mạng: giữ hết", Gop(roi), "");

            // ----- đầu phun trên ống: nhánh dài 30 m, đầu cách 3 m (cỡ 0,4 m): 10 cái, 7 cái đúng tim, 3 cái lệch 1 m = 70 % -----
            List<NetKl> ong = new List<NetKl> { On("o", "DN25", 0, 0, 30, 0), On("o2", "DN65", 0, 50, 300, 50) };
            Func<string, int, double, double, double, List<DiemKl>> day = (nhom, n, buoc, y0, lech) => Enumerable.Range(0, n).Select(i => new DiemKl { Ten = nhom, Handle = nhom + i, X = 1 + buoc * i, Y = y0 + (i < n - 3 ? 0 : lech), W = 0.4, H = 0.4 }).ToList();
            List<ChuKl> khong = new List<ChuKl>();
            k.So("10 ký hiệu, 7 cái trên ống: nhận cả 10", KlLoaiTru.DauTrenOng(day("a", 10, 3, 0, 1), ong, khong).Count, 10, 0);
            k.So("9 ký hiệu, 6 cái trên ống (67 %): không", KlLoaiTru.DauTrenOng(day("a", 9, 3, 0, 1), ong, khong).Count, 0, 0);
            k.So("7 cái đều trên ống: chưa đủ tám", KlLoaiTru.DauTrenOng(day("a", 7, 3, 0, 0), ong, khong).Count, 0, 0);
            k.So("lệch tim 0,15 m, cỡ 0,4 m (nửa cỡ 0,2): nhận", KlLoaiTru.DauTrenOng(day("a", 8, 3, 0.15, 0), ong, khong).Count, 8, 0);
            k.So("lệch tim 0,25 m: không", KlLoaiTru.DauTrenOng(day("a", 8, 3, 0.25, 0), ong, khong).Count, 0, 0);
            k.So("chấm tròn 0,09 m chỗ ống lên xuống: không", KlLoaiTru.DauTrenOng(day("c", 10, 3, 0, 0).Select(x => { x.W = x.H = 0.09; return x; }).ToList(), ong, khong).Count, 0, 0);
            k.So("10 van trên trục, cách nhau 30 m: không", KlLoaiTru.DauTrenOng(day("v", 10, 30, 50, 0), ong, khong).Count, 0, 0);
            k.So("vòng số thứ tự có chữ ở giữa: không", KlLoaiTru.DauTrenOng(day("s", 10, 3, 0, 0), ong, Enumerable.Range(0, 10).Select(i => new ChuKl { Chu = "" + i, X = 1 + 3 * i, Y = 0, W = 0.1, H = 0.2 }).ToList()).Count, 0, 0);
            k.So("hai vòng tròn đồng tâm mỗi đầu: 8 đầu chứ không 16", KlLoaiTru.DauTrenOng(day("R200", 8, 3, 0, 0).Concat(day("R100", 8, 3, 0, 0)).ToList(), ong, khong).Count, 8, 0);

            // ----- dãy ký hiệu mẫu không tiêu đề: năm mã, mỗi mã một cái, cách nhau 1 m, lệch hàng 0,2 m; đầu phun ở cách 30 m -----
            string[] ma = { "BC_NHIET", "BC_CHI_THI", "BC_COI_DEN", "BC_NUTAN", "DEN_EXIT" };
            Func<string, string, double, double, DiemKl> tb = (h, m, x, yy) => new DiemKl { Handle = h, Ma = m, X = x, Y = yy, W = 0.6, H = 0.6 };
            List<DiemKl> nam = ma.Select((m, i) => tb("q" + i, m, i, i % 2 * 0.2)).Concat(Enumerable.Range(0, 6).Select(i => tb("p" + i, "SPR_DAU_DOWN", 34 + 4 * i, 0))).ToList();
            k.Chu("dãy năm ký hiệu mẫu, quanh nó trống", Gop(KlLoaiTru.HangMau(nam, (h, m) => false)), "q0 q1 q2 q3 q4");
            k.Chu("phòng trực thật: cùng dãy đó mà quanh nó có tường, vẫn đếm", Gop(KlLoaiTru.HangMau(nam, (h, m) => true)), "");
            k.Chu("nút ấn còn một cái ở nơi khác: dãy vẫn đủ bốn mã một cái", Gop(KlLoaiTru.HangMau(nam.Concat(new[] { tb("z", "BC_NHIET", 60, 0) }).ToList(), (h, m) => false)), "");
            k.Chu("ba ký hiệu thì chưa", Gop(KlLoaiTru.HangMau(nam.Where(d => d.Handle != "q0" && d.Handle != "q4").ToList(), (h, m) => false)), "");

            // ----- mặt bằng chép: 6 đèn không đều ở nhà A, chép sang phải 50 m, một cái dời đi 3 m: trùng 5/6 = 83 % -----
            double[] px = { 0, 3, 7, 12, 12, 18 }, py = { 0, 4, 1, 6, 0, 5 };
            List<DiemKl> den = Enumerable.Range(0, 6).Select(i => tb("e" + i, "DEN_SUCO", px[i], py[i])).ToList();
            Func<double, double, List<DiemKl>> chep = (dx, lech) => den.Select((d, i) => tb(d.Handle + "c" + dx, d.Ma, d.X + dx + (i == 5 ? lech : 0), d.Y)).ToList();
            Func<List<LapKl>, string> viet = l => string.Join(" / ", l.Select(x => x.Ma + " " + x.So + " " + string.Join("|", x.Cho.Select(c => c.Key).ToArray())).ToArray());
            List<ChuKl> t1 = new List<ChuKl> { Chu("MẶT BẰNG BÁO CHÁY TẦNG 1", 5, -4), Chu("MẶT BẰNG ĐÈN TẦNG 1", 55, -4) }, t2 = new List<ChuKl> { t1[0], Chu("MẶT BẰNG BÁO CHÁY TẦNG 2", 55, -4) };
            List<DiemKl> haiCho = den.Concat(chep(50, 3)).ToList(); HashSet<string> chuaBo = new HashSet<string>();
            k.Chu("chép cùng tầng: nhắc", viet(KlLoaiTru.BanChep(haiCho, t1, chuaBo)), "DEN_SUCO 5 MẶT BẰNG BÁO CHÁY TẦNG 1|MẶT BẰNG ĐÈN TẦNG 1");
            k.Chu("hai tầng giống nhau thật: không nhắc", viet(KlLoaiTru.BanChep(haiCho, t2, chuaBo)), "");
            k.Chu("không tiêu đề, ba chỗ: một câu", viet(KlLoaiTru.BanChep(haiCho.Concat(chep(100, 0)).ToList(), new List<ChuKl>(), chuaBo)), "DEN_SUCO 5 ||");
            k.Chu("bố cục khác nhau: không nhắc", viet(KlLoaiTru.BanChep(den.Concat(Enumerable.Range(0, 6).Select(i => tb("f" + i, "DEN_SUCO", 50 + py[i] * 2, px[i]))).ToList(), t1, chuaBo)), "");
            // mặt bằng dán thêm một bản phóng 2 lần: ký hiệu cũng to gấp đôi. Công trình khác có bước gấp đôi mà ký hiệu cùng cỡ thì không phải bản chép
            Func<double, List<DiemKl>> phong = co => den.Concat(den.Select(d => new DiemKl { Handle = "s" + d.Handle, Ten = d.Ten, Ma = d.Ma, X = 200 + (co < 1 ? co : 2) * d.X, Y = (co < 1 ? co : 2) * d.Y, W = co * d.W, H = co * d.H })).ToList();
            Func<string, double, ChuKl> tenMb = (s, x) => new ChuKl { Chu = s, X = x, Y = -2, W = 5, H = 0.5 };
            k.Chu("dán lại ở tỉ lệ khác: nhắc", viet(KlLoaiTru.BanChep(phong(2), new List<ChuKl>(), chuaBo)), "DEN_SUCO 6 |cỡ vẽ gấp 2 lần chỗ đầu");
            k.Chu("dán lại nhỏ còn một nửa, có tên", viet(KlLoaiTru.BanChep(phong(0.5), new List<ChuKl> { tenMb("MẶT BẰNG TẦNG 1", 0), tenMb("MẶT BẰNG TẦNG 1", 200) }, chuaBo)), "DEN_SUCO 6 MẶT BẰNG TẦNG 1|MẶT BẰNG TẦNG 1, cỡ vẽ gấp 0,5 lần chỗ đầu");
            k.Chu("bước gấp đôi, ký hiệu cùng cỡ: không nhắc", viet(KlLoaiTru.BanChep(phong(1), new List<ChuKl>(), chuaBo)), "");
            k.Chu("bản sao của hình trên sơ đồ đã bỏ", viet(KlLoaiTru.BanChep(haiCho, new List<ChuKl>(), new HashSet<string>(den.Select(d => d.Handle)))), "DEN_SUCO 5 sơ đồ, chi tiết đã bỏ|");

            // ----- bản vẽ lớn không được treo (cách thử mọi cặp mất nhiều phút): 20.000 nhánh hở cùng hình; 30 ống chính, mỗi ống 100 nhánh, chép riêng nhánh sang phải 1 km; hai nhà kho, mỗi nhà 1.000 đầu phun -----
            System.Diagnostics.Stopwatch dongHo = System.Diagnostics.Stopwatch.StartNew();
            trung.Clear(); roi.Clear(); KlLoaiTru.NetLap(Enumerable.Range(0, 20000).Select(i => On("l" + i, "DN25", 5 * (i % 200), 5 * (i / 200), 5 * (i % 200) + 2.7, 5 * (i / 200))).ToList(), trung, roi);
            k.So("20.000 nhánh hở, không nhánh nào nối ống: giữ hết", trung.Count + roi.Count, 0, 0);
            Func<string, double, IEnumerable<NetKl>> nhanhLon = (h, x0) => Enumerable.Range(0, 3000).Select(i => On(h + i, "DN25", x0 + 3 * (i % 100), 10 * (i / 100), x0 + 3 * (i % 100), 10 * (i / 100) + 2.7));
            KlLoaiTru.NetLap(nhanhLon("m", 0).Concat(nhanhLon("c", 1000)).Concat(Enumerable.Range(0, 30).Select(i => On("chinh" + i, "DN100", 0, 10 * i, 300, 10 * i))).ToList(), trung, roi);
            k.So("3.000 nhánh chép rời khỏi ống chính: bỏ đúng 3.000", roi.Count(h => h.StartsWith("c", StringComparison.Ordinal)), 3000, 0);
            k.So("không bỏ nhánh nào của bản gốc", roi.Count + trung.Count, 3000, 0);
            Func<string, double, double, double, IEnumerable<DiemKl>> kho = (h, x0, bx, by) => Enumerable.Range(0, 1000).Select(i => tb(h + i, "SPR_DAU_DOWN", x0 + bx * (i % 20), by * (i / 20)));
            k.Chu("hai kho 1.000 đầu phun khác bước: không nhắc", viet(KlLoaiTru.BanChep(kho("a", 0, 3, 3).Concat(kho("b", 500, 3.2, 2.9)).ToList(), new List<ChuKl>(), chuaBo)), "");
            k.Chu("hai kho cùng bước: nhắc đủ số", viet(KlLoaiTru.BanChep(kho("a", 0, 3, 3).Concat(kho("b", 500, 3, 3)).ToList(), new List<ChuKl>(), chuaBo)), "SPR_DAU_DOWN 1000 |");
            k.Dung("năm phép trên xong trong 20 giây", dongHo.Elapsed.TotalSeconds < 20, dongHo.Elapsed.TotalSeconds + " s");

            // ----- van chưa rõ cỡ, bơm, quạt chưa rõ loại -----
            k.Chu("van nằm trên ống DN100, cách ống DN25 1 m", KlLoaiTru.OngDuoi(tb("v", "", 5, 0.1), new List<NetKl> { On("o1", "DN25", 0, 1.1, 10, 1.1), On("o2", "DN100", 0, 0, 10, 0) }), "ONG_DN100");
            k.Chu("van đứng rời", KlLoaiTru.OngDuoi(tb("v", "", 5, 2), new List<NetKl> { On("o2", "DN100", 0, 0, 10, 0) }), "");
            Func<string, string, string> loai = (tho, s) => nd.LoaiTheoChu(tho, tb("b", "", 0, 0), new List<ChuKl> { Chu(s, 0.8, 0), Chu("JP-01 PAF-01", 9, 0) });
            k.Chu("loại bơm, quạt theo chữ cạnh", string.Join(" ", new[] { loai("NUOC_BOM_?", "EP-01"), loai("NUOC_BOM_?", "BƠM DIESEL"), loai("NUOC_BOM_?", "BƠM BÙ ÁP"), loai("QUAT_?", "SEF-02"), loai("QUAT_?", "QUẠT TĂNG ÁP"), loai("QUAT_?", "FAF-1") }),
                "NUOC_BOM_DIEN NUOC_BOM_DIESEL NUOC_BOM_BU QUAT_HUT_KHOI QUAT_TANG_AP QUAT_BU_KHI");
            k.Chu("chữ không nói loại", loai("NUOC_BOM_?", "CÁP ĐIỆN 3x2.5"), "");
        }
    }
}
