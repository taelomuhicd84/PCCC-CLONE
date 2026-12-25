// Ca do lượt soát cuối tìm ra: ống theo đầu phun lẫn với tường, bảng kẻ trên layer ống, tờ sơ đồ và tờ mặt bằng tên lạ, chữ DN của ống lạ bên cạnh. Toạ độ mét.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TKPCCC.KhoiLuong;
using TKPCCC.TinhToan.ThuyLuc;

namespace TKPCCC.TinhToan
{
    public static class Thu07_CaSoat
    {
        static ChuKl Chu(string s, double x, double y, double c = 0.8, string khoi = "") { return new ChuKl { Chu = s, X = x, Y = y, W = 0.6 * c * s.Length, H = c, Khoi = khoi }; }
        // mép trái ở x
        static ChuKl ChuT(string s, double x, double y, double c = 0.25) { ChuKl k = Chu(s, x, y, c); k.X += k.W / 2; return k; }
        static DiemKl Tb(string h, double x, double y, string ma = "BC_KHOI") { return new DiemKl { Handle = h, Ma = ma, X = x, Y = y, W = 0.6, H = 0.6 }; }
        static NetKl Net(string h, double x0, double y0, double x1, double y1, string lop = "0") { return new NetKl { Handle = h, Lop = lop, P = new[] { x0, y0, x1, y1 }, Dai = Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)) }; }
        static double[] A3(double x) { return new[] { x, 0, x + 42, 29.7 }; }
        static string Loc(List<double[]> khung, List<ChuKl> chu, params DiemKl[] mon) { return string.Join(" ", KlTo.Loc(khung, chu, mon.ToList()).OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => p.Key + ":" + p.Value.Ten).ToArray()); }
        static string Met(Dictionary<string, List<NetKl>> kq) { return string.Join("; ", kq.OrderBy(x => x.Key, StringComparer.Ordinal).Select(x => x.Key + "=" + Math.Round(x.Value.Sum(n => n.Dai), 2)).ToArray()); }

        public static void Chay(ThuKiem k)
        {
            Ong(k); Bang(k); To(k); Ten(k); Gio(k);
        }

        static void Ong(ThuKiem k)
        {
            // A. 8 nhánh, mỗi nhánh 6 đầu phun ở x = 3 6 9 12 15 18; ống chính x = 0. Mỗi cỡ một màu, đổi cỡ đúng chỗ đầu phun:
            // DN25 x 12–18 (6 m), DN32 x 9–12 (3 m), DN40 x 3–9 (6 m), DN50 x 0–3 (3 m, một đầu phun). Đúng: 48 + 24 + 48 = 120 m (DN50 một đầu phun: mã cũ cũng không nhận)
            Dictionary<string, List<NetKl>> mau = new Dictionary<string, List<NetKl>> { { "0|1", new List<NetKl>() }, { "0|2", new List<NetKl>() }, { "0|3", new List<NetKl>() }, { "0|4", new List<NetKl>() } };
            List<DiemKl> dau = new List<DiemKl>();
            for (int i = 0; i < 8; i++)
            {
                double y = 3 * i;
                mau["0|1"].Add(Net("a" + i, 12, y, 18, y)); mau["0|2"].Add(Net("b" + i, 9, y, 12, y)); mau["0|3"].Add(Net("c" + i, 3, y, 9, y)); mau["0|4"].Add(Net("d" + i, 0, y, 3, y));
                for (int j = 1; j <= 6; j++) dau.Add(Tb("p" + i + j, 3 * j, y, "SPR_DAU_DOWN"));
            }
            k.Chu("A ống tô màu theo cỡ, đổi cỡ đúng đầu phun", Met(KlLoaiTru.OngTheoDau(mau, dau)), "0|1=48; 0|2=24; 0|3=48");
            // A2: mỗi đoạn giữa hai đầu phun là một nét riêng, năm cỡ
            Dictionary<string, List<NetKl>> m2 = new Dictionary<string, List<NetKl>>();
            string[] co = { "25", "25", "32", "40", "40", "50", "50", "50", "65" }; // đoạn đầu phun 10–9, 9–8, …, 2–1
            List<DiemKl> d2 = new List<DiemKl>();
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 9; j++) { string key = "SP" + co[j]; if (!m2.ContainsKey(key)) m2[key] = new List<NetKl>(); m2[key].Add(Net("n" + i + "_" + j, 30 - 3 * j, 3 * i, 27 - 3 * j, 3 * i, key)); }
                for (int j = 0; j < 10; j++) d2.Add(Tb("q" + i + "_" + j, 30 - 3 * j, 3 * i, "SPR_DAU_DOWN"));
            }
            k.Chu("A2 mười đầu phun một nhánh, mỗi cỡ một layer lạ, từng đoạn 3 m", Met(KlLoaiTru.OngTheoDau(m2, d2)), "SP25=36; SP32=18; SP40=36; SP50=54; SP65=18");

            // B. nhà 60 × 40 m, mọi nét cùng layer cùng màu: 10 nhánh 55 m có 18 đầu phun, ống chính 36 m, ống cấp 5 m dừng ở mép tường; tường bao 200 m, 5 vách ngang 40 m = 200 m. Đúng 550 + 36 + 5 = 591
            List<NetKl> nha = Enumerable.Range(0, 10).Select(i => Net("nh" + i, 5, 2 + 4 * i, 60 - 0.5, 2 + 4 * i)).ToList(); // 54,5 m
            List<DiemKl> d3 = Enumerable.Range(0, 180).Select(i => Tb("r" + i, 6 + 3 * (i % 18), 2 + 4 * (i / 18), "SPR_DAU_DOWN")).ToList();
            nha.Add(Net("chinh", 5, 2, 5, 38)); nha.Add(Net("cap", 5, 20.5, 0, 20.5));
            double dung = nha.Sum(n => n.Dai);
            nha.Add(Net("t1", 0, 0, 60, 0)); nha.Add(Net("t2", 60, 0, 60, 40)); nha.Add(Net("t3", 60, 40, 0, 40)); nha.Add(Net("t4", 0, 40, 0, 0));
            for (int i = 1; i <= 5; i++) nha.Add(Net("v" + i, 10.3 * i, 0, 10.3 * i, 40));
            k.So("B nhà 60 × 40 m, tường ngắn hơn ống, cùng layer", KlLoaiTru.OngTheoDau(new Dictionary<string, List<NetKl>> { { "0", nha } }, d3)["0"].Sum(n => n.Dai), dung, 0);
            nha.RemoveAll(n => n.Handle == "cap"); dung -= 5;
            nha.Add(Net("ngan", 20, 2.015, 20, 0)); // đầu tường cách tim nhánh 15 mm
            k.So("B2 không có ống cấp, một đầu vách cách tim nhánh 15 mm", KlLoaiTru.OngTheoDau(new Dictionary<string, List<NetKl>> { { "0", nha } }, d3)["0"].Sum(n => n.Dai), dung, 0);

            // C. ống cấp thật dài hơn phần có đầu phun: khu nhỏ ba nhánh 10 m, ống chính 6 m, ống cấp từ trạm bơm 20 + 25 m, không có tường nào. Đúng 30 + 6 + 45 = 81
            List<NetKl> nho = Enumerable.Range(0, 3).Select(i => Net("nh" + i, 0, 3 * i, 10, 3 * i)).Concat(new[] { Net("chinh", 0, 0, 0, 6), Net("cap1", 0, 6, 0, 26), Net("cap2", 0, 26, -25, 26) }).ToList();
            List<DiemKl> d4 = Enumerable.Range(0, 12).Select(i => Tb("s" + i, 1 + 2.5 * (i % 4), 3 * (i / 4), "SPR_DAU_DOWN")).ToList();
            k.So("C ống cấp 45 m, phần có đầu phun 30 m, layer chỉ có ống", KlLoaiTru.OngTheoDau(new Dictionary<string, List<NetKl>> { { "0", nho } }, d4)["0"].Sum(n => n.Dai), 81, 0);
            // C2. hai cụm ba nhánh 10 m, ống chính 6 m mỗi cụm, nối nhau bằng tuyến gấp khúc hai nét 40 + 30 m. Đúng 60 + 12 + 70 = 142
            List<NetKl> hai = new List<NetKl>(); List<DiemKl> d5 = new List<DiemKl>();
            foreach (int c in new[] { 0, 1 }) { double x = 40 * c, y = 36 * c; for (int i = 0; i < 3; i++) { hai.Add(Net("n" + c + i, x, y + 3 * i, x + 10, y + 3 * i)); for (int j = 0; j < 4; j++) d5.Add(Tb("t" + c + i + j, x + 1 + 2.5 * j, y + 3 * i, "SPR_DAU_DOWN")); } hai.Add(Net("ch" + c, x, y, x, y + 6)); }
            hai.Add(Net("noi1", 0, 6, 0, 36)); hai.Add(Net("noi2", 0, 36, 40, 36));
            k.So("C2 tuyến nối hai cụm gồm hai nét: nối hai ống đã nhận", KlLoaiTru.OngTheoDau(new Dictionary<string, List<NetKl>> { { "0", hai } }, d5)["0"].Sum(n => n.Dai), 142, 0);
        }

        static void Bang(ThuKiem k)
        {
            NhanDangKl nd = Thu07_NhanDang.Mau(); List<DiemKl> ko = new List<DiemKl>();
            // D. bảng tính thủy lực chỉ kẻ khung, hàng tiêu đề và cột: 30 m rộng, tiêu đề cao 1 m, thân 8 m có 10 dòng chữ không kẻ ngang; 7 nét đứng. Đúng: bỏ 3 + 7 = 10 nét
            List<NetKl> b = new[] { 0.0, 8, 9 }.Select(y => Net("n" + y, 0, y, 30, y, "ONG")).Concat(Enumerable.Range(0, 7).Select(i => Net("d" + i, 5 * i, 0, 5 * i, 9, "ONG"))).ToList();
            List<ChuKl> chu = Enumerable.Range(0, 66).Select(i => ChuT(i >= 60 ? "Lưu lượng" : i % 6 == 1 ? "DN100" : "1,25", 5 * (i % 6) + 1, i >= 60 ? 8.5 : 0.4 + 0.75 * (i / 6))).ToList();
            k.So("D bảng tính chỉ kẻ khung, tiêu đề và cột: bỏ đủ 10 nét", KlLoaiTru.KhungBang(b, ko, chu, nd).Count, 10, 0);
            // D2. bảng có hai hàng tiêu đề 0,8 m, ba hàng khu, mỗi hàng khu gộp 5 dòng chữ cao 3,5 m
            b = new[] { 0.0, 3.5, 7, 10.5, 11.3, 12.1 }.Select(y => Net("n" + y, 0, y, 30, y, "ONG")).Concat(Enumerable.Range(0, 7).Select(i => Net("d" + i, 5 * i, 0, 5 * i, 12.1, "ONG"))).ToList();
            chu = Enumerable.Range(0, 90).Select(i => ChuT(i % 6 == 1 ? "DN100" : "1,25", 5 * (i % 6) + 1, 0.35 + 0.7 * (i / 6))).Concat(Enumerable.Range(0, 12).Select(i => ChuT("Lưu lượng", 5 * (i % 6) + 1, 10.9 + 0.8 * (i / 6)))).ToList();
            k.So("D2 bảng tính, mỗi khu một hàng gộp năm dòng: bỏ đủ 13 nét", KlLoaiTru.KhungBang(b, ko, chu, nd).Count, 13, 0);
        }

        static void To(ThuKiem k)
        {
            List<double[]> hai = new List<double[]> { A3(0), A3(45) }; DiemKl a = Tb("a", 55, 20), b = Tb("b", 10, 15);
            // E. tờ 2: bốn mặt bằng nhỏ 2 × 2 ghi tên TẦNG 1..4 (chữ 0,6 m), cột phải có sơ đồ nguyên lý (tên 0,5 m, nhãn tầng 0,3 m). Tờ 1 mặt bằng. Đúng: không bỏ đầu báo a trên mặt bằng tầng 3
            List<ChuKl> chu = new List<ChuKl> { Chu("MẶT BẰNG TẦNG HẦM", 30, 3), Chu("TẦNG 1", 52, 3, 0.6), Chu("TẦNG 2", 66, 3, 0.6), Chu("TẦNG 3", 52, 16, 0.6), Chu("TẦNG 4", 66, 16, 0.6), Chu("SƠ ĐỒ NGUYÊN LÝ", 80, 3, 0.5) };
            chu.AddRange(Enumerable.Range(1, 4).Select(i => Chu("TẦNG " + i, 76, 2 + 5 * i, 0.3)));
            k.Chu("E tờ có bốn mặt bằng TẦNG 1–4 và sơ đồ ở cột phải: vẫn đếm", Loc(hai, chu, a, b), "");
            // E2. một mặt bằng tên HỆ THỐNG BÁO CHÁY TẦNG 3 (0,8 m), cột phải có sơ đồ nguyên lý 4 tầng
            chu = new List<ChuKl> { Chu("MẶT BẰNG TẦNG HẦM", 30, 3), Chu("HỆ THỐNG BÁO CHÁY TẦNG 3", 58, 3), Chu("SƠ ĐỒ NGUYÊN LÝ", 80, 8, 0.5) }; chu.AddRange(Enumerable.Range(1, 4).Select(i => Chu("TẦNG " + i, 76, 6 + 5 * i, 0.3)));
            k.Chu("E2 mặt bằng HỆ THỐNG BÁO CHÁY TẦNG 3 có sơ đồ trục đứng ở cột phải: vẫn đếm", Loc(hai, chu, a, b), "");
            // F. tờ mặt bằng tên lạ, cột phải có hình nhỏ
            foreach (string ten in new[] { "SƠ ĐỒ KẾT NỐI ĐẦU BÁO", "SƠ ĐỒ LẮP ĐẶT TỦ BÁO CHÁY", "SƠ ĐỒ KHỐI HỆ THỐNG", "SƠ ĐỒ NGUYÊN LÝ" })
                foreach (string to in new[] { "PHƯƠNG ÁN BÁO CHÁY KHO THÀNH PHẨM", "BẢN VẼ HOÀN CÔNG HỆ THỐNG BÁO CHÁY", "TẦNG 2 - BÁO CHÁY" })
                    k.Chu("F tờ " + to + " có hình nhỏ " + ten, Loc(hai, new List<ChuKl> { Chu("MẶT BẰNG TẦNG 1", 30, 3), Chu(to, 60, 3), Chu(ten, 81, 18, 0.35) }, a, b), "");
            // G. sơ đồ trục đứng ghi SÀN TẦNG 1..4 (0,5 m), tên tờ trong khung tên 0,4 m. Đúng: bỏ
            foreach (string san in new[] { "TẦNG ", "SÀN TẦNG ", "CỐT SÀN TẦNG " })
            {
                chu = new List<ChuKl> { Chu("MẶT BẰNG TẦNG 1", 30, 3), Chu("SƠ ĐỒ NGUYÊN LÝ HỆ THỐNG BÁO CHÁY", 80, 1.5, 0.4) }; chu.AddRange(Enumerable.Range(1, 4).Select(i => Chu(san + i, 50, 6 * i, 0.5)));
                k.Chu("G sơ đồ trục đứng, nhãn " + san + "n", Loc(hai, chu, a, b), "a:SƠ ĐỒ NGUYÊN LÝ HỆ THỐNG BÁO CHÁY");
            }
            // G2. sơ đồ trục đứng, cột phải có nhãn máy ghi một tên tầng, tên công ty chữ to gấp đôi tên tờ: vẫn là sơ đồ
            foreach (string s in new[] { "QUẠT HÚT KHÓI ( TẦNG HẦM)", "BƠM CHỮA CHÁY ĐẶT TẠI TẦNG HẦM", "ỐNG TỪ TẦNG 1 LÊN", "TỦ TRUNG TÂM BÁO CHÁY", "CÔNG TY TNHH PHÒNG CHÁY CHỮA CHÁY A", "PHÒNG CHÁY CHỮA CHÁY A" })
            {
                chu = new List<ChuKl> { Chu("MẶT BẰNG TẦNG 1", 30, 3), Chu("SƠ ĐỒ NGUYÊN LÝ HỆ THỐNG CHỮA CHÁY", 80, 1.5, 0.4), Chu(s, 80, 15, 0.9) }; chu.AddRange(Enumerable.Range(1, 4).Select(i => Chu("TẦNG " + i, 50, 6 * i, 0.3)));
                k.Chu("G2 sơ đồ có nhãn " + s, Loc(hai, chu, a, b), "a:SƠ ĐỒ NGUYÊN LÝ HỆ THỐNG CHỮA CHÁY");
            }
            chu = new List<ChuKl> { Chu("MẶT BẰNG TẦNG 1", 30, 3), Chu("CHI TIẾT BẢNG SƠ ĐỒ THOÁT NẠN", 80, 14, 0.4), Chu("CHIẾU SÁNG PHƯƠNG TIỆN PCCC", 65, 3) };
            k.Chu("G3 tờ chi tiết có hình chiếu sáng phương tiện PCCC: bỏ", Loc(hai, chu, a, b), "a:CHI TIẾT BẢNG SƠ ĐỒ THOÁT NẠN");
            // G4. ba chi tiết máy bơm xếp hàng, chép thành một block rộng 60 m, tên mỗi hình rộng 7,6 m nằm ngay dưới; đặt ngoài mọi tờ
            Func<double, ChuKl> ten4 = x => { ChuKl c = Chu("CHI TIẾT LẮP ĐẶT MÁY BƠM CHỮA CHÁY " + (char)('A' + (int)(x / 20)), 100 + x, 4, 1.4, "9A"); c.W = 7.6; return c; };
            DiemKl[] bom = { Tb("9A#1", 96, 11, "KHOP_MEM"), Tb("9A#2", 108, 13, "KHOP_MEM"), Tb("9A#3", 120, 10, "KHOP_MEM"), Tb("9A#4", 142, 10, "KHOP_MEM"), Tb("9A#5", 148, 14, "HVT_VAN_1C"), b };
            k.Chu("G4 block ba chi tiết máy bơm: bỏ cả năm ký hiệu", KlTo.Loc(new List<double[]> { A3(0) }, new List<ChuKl> { Chu("MẶT BẰNG TẦNG 1", 30, 3), ten4(5), ten4(25), ten4(45) }, bom.ToList()).Count.ToString(), "5");
            // cả tầng chép thành block, ba chú dẫn CHI TIẾT ở một góc: vẫn đếm
            k.Chu("G4 block mặt bằng 60 m có ba chi tiết ở một góc: vẫn đếm", Loc(new List<double[]> { A3(0) }, new List<ChuKl> { Chu("MẶT BẰNG TẦNG 1", 30, 3), ten4(1), ten4(9.5), ten4(18) }, bom.Concat(new[] { Tb("9A#6", 155, 30) }).ToArray()), "");
            // H2. ô 18 × 4 m tên CHÚ THÍCH: … trong có hai hình chi tiết, không phải căn phòng
            chu = new List<ChuKl> { Chu("MẶT BẰNG TẦNG 1", 30, 3), Chu("CHÚ THÍCH: CÁC GIÁ TRỊ SO VỚI DỮ LIỆU ĐÈN", 60, 14.3, 0.3), Chu("CHI TIẾT ĐÈN EXIT", 54, 10.5, 0.15), Chu("CHI TIẾT ĐÈN EXIT TẦM THẤP", 63, 10.5, 0.15) };
            k.Chu("H2 ô chú thích có hai hình chi tiết: bỏ", Loc(new List<double[]> { A3(0), new[] { 50.0, 10, 68, 14 } }, chu, Tb("x", 55, 12, "DEN_EXIT"), b), "x:CHÚ THÍCH: CÁC GIÁ TRỊ SO VỚI DỮ LIỆU ĐÈN");
            // I. tên vẽ trên mặt bằng
            foreach (string s in new[] { "SƠ ĐỒ BÁO CHÁY SÀN 2", "SƠ ĐỒ BÁO CHÁY BLOCK A", "SƠ ĐỒ CHỮA CHÁY TÒA A1", "SƠ ĐỒ CHỮA CHÁY TỔNG THỂ", "SƠ ĐỒ BÁO CHÁY KHU A", "SƠ ĐỒ KHỐI VĂN PHÒNG TẦNG 2", "SƠ ĐỒ KHỐI LỚP HỌC", "SƠ ĐỒ BỐ TRÍ ĐẦU BÁO" })
                k.Chu("I tờ " + s, Loc(hai, new List<ChuKl> { Chu("MẶT BẰNG TẦNG 1", 30, 3), Chu(s, 70, 3) }, a, b), "");
            // H. phòng 12 × 9 m có câu ghi chú, ba đầu báo thẳng cột, mỗi cái một nhãn địa chỉ thẳng mép trái
            List<double[]> phong = new List<double[]> { A3(0), new[] { 5.0, 10, 17, 19 } }; DiemKl[] ba = { Tb("1", 8, 12), Tb("2", 8, 14.5), Tb("3", 8, 17) };
            chu = new List<ChuKl> { Chu("MẶT BẰNG TẦNG 1", 30, 3), Chu("GHI CHÚ: PHÒNG CÓ TRẦN GIẢ", 11, 18.3, 0.25), ChuT("L1-01", 8.5, 12.4), ChuT("L1-02", 8.5, 14.9), ChuT("L1-03", 8.5, 17.4) };
            k.Chu("H phòng có câu ghi chú, ba đầu báo có nhãn địa chỉ thẳng cột: vẫn đếm", Loc(phong, chu, ba), "");
            // K. tờ mặt bằng chỉ có ống, chi tiết trụ có ba ký hiệu
            chu = new List<ChuKl> { Chu("MẶT BẰNG BÁO CHÁY TẦNG 1", 30, 3), Chu("MẶT BẰNG TUYẾN ỐNG CẤP NƯỚC", 58, 3, 0.6), Chu("CHI TIẾT LẮP ĐẶT TRỤ", 79, 4, 0.5) };
            DiemKl[] tru = { Tb("x1", 77, 7), Tb("x2", 79, 8), Tb("x3", 81, 7), new DiemKl { Handle = "o1", X = 55, Y = 15 }, b };
            k.Chu("K tờ mặt bằng chỉ có ống, chi tiết có ba ký hiệu: bỏ ba ký hiệu", Loc(hai, chu, tru), "x1:CHI TIẾT LẮP ĐẶT TRỤ x2:CHI TIẾT LẮP ĐẶT TRỤ x3:CHI TIẾT LẮP ĐẶT TRỤ");
            // M. tờ chi tiết phòng bơm (tên tờ nằm ngoài block) dán một block chép cả mặt bằng tầng 1; trong block có chữ trùng tên tờ. Đúng: bỏ ký hiệu của block nằm trong tờ, mặt bằng thật (c) vẫn đếm
            foreach (string trong in new[] { "CHI TIẾT LẮP ĐẶT PHÒNG BƠM", "CHI TIẾT PHÒNG BƠM" })
            {
                chu = new List<ChuKl> { Chu("CHI TIẾT LẮP ĐẶT PHÒNG BƠM", 30, 3), Chu(trong, 20, 8, 0.5, "5F"), Chu("MẶT BẰNG CHỮA CHÁY TẦNG 1", 20, -20, 0.8, "5F"), Chu("MẶT BẰNG CHỮA CHÁY TẦNG 1", 75, 3) };
                k.Chu("M block chép mặt bằng dán trong tờ chi tiết, chữ trong block " + trong, Loc(hai, chu, Tb("5F#1", 10, 15, "NUOC_BOM_DIESEL"), Tb("5F#2", 20, 15, "NUOC_TU_DK"), Tb("c", 55, 15)), "5F#1:CHI TIẾT LẮP ĐẶT PHÒNG BƠM 5F#2:CHI TIẾT LẮP ĐẶT PHÒNG BƠM");
            }
            // N. ống layer DN50 dài 30 m (y = 0), cách 1,1 m là ống DN80 vẽ trên layer lạ mà máy chưa nhận; ba chữ DN80 cách ống DN80 0,35 m, cách ống DN50 0,75 m. Đúng: ống DN50 vẫn DN50
            Func<string> co = () =>
            {
                DuLieuQuet dq = new DuLieuQuet(); dq.Tang.Add(new TangQuet { Ten = "Bản vẽ" });
                dq.Doan.Add(new DoanTho { Khoa = "A#0", X2 = 30, Dn = 50, NguonDn = "layer", Layer = "DN50", Ky = "DN50|1|0" });
                DoanTho la = new DoanTho { Khoa = "B#0", Y1 = 1.1, X2 = 30, Y2 = 1.1, Layer = "NET THAY", Ky = "NET THAY|1|0" };
                dq.DoanNgoai.Add(la); // bỏ hẳn nét này khỏi dữ liệu quét thì chữ DN80 nhảy sang ống DN50
                foreach (double x in new[] { 5.0, 15, 25 }) dq.Chu.Add(new ChuTho { X = x, Y = 0.75, Goc = 0, Chu = "DN80", Loai = "dn" });
                return string.Join(" ", DungDoThi.Dung(dq, DauVaoMang.MacDinhQuet()).Doan.Where(d => d.Khoa.StartsWith("A#")).GroupBy(d => d.Dn).OrderBy(g => g.Key).Select(g => "DN" + g.Key + "=" + Math.Round(g.Sum(d => d.L), 2)).ToArray());
            };
            k.Chu("N ống DN50, chữ DN80 của ống lạ bên cạnh", co(), "DN50=30");
        }

        static void Ten(ThuKiem k)
        {
            NhanDangKl n = new NhanDangKl(Thu07_DuLieu.Mau(""));
            Func<string, string> l = t => { GoiY g = n.Lop(t, 7, ""); return g.Loai + "/" + g.Ma; };

            // A: tên có cả công dụng và DN, ống chữa cháy thật
            foreach (string t in new[] { "ỐNG CẤP NƯỚC VÁCH TƯỜNG DN65", "ỐNG CẤP NƯỚC ĐẦU PHUN DN25" })
                k.Chu("A " + t, l(t), "ong/ONG_DN" + t.Substring(t.IndexOf("DN") + 2));
            // không ghi chữa cháy thì có thể là nước sinh hoạt: không cộng nhưng phải nói lý do
            foreach (string t in new[] { "ỐNG CẤP NƯỚC TRỤC ĐỨNG DN100", "ỐNG TRỤC CẤP NƯỚC DN100", "ỐNG CẤP NƯỚC TRỤC CHÍNH DN100" })
                k.Dung("A " + t + ": không cộng, có lý do", l(t) == "/" && n.Lop(t, 7, "").LyDo != "");
            // B: chữ chỉ chỗ, tên tỉnh hoặc PHÒNG VÀ CHỮA CHÁY, đứng cùng PCCC
            foreach (string t in new[] { "HỆ THỐNG PHÒNG VÀ CHỮA CHÁY", "PHÒNG VÀ CHỮA CHÁY", "PHÒNG & CHỮA CHÁY", "PHONG VA CHUA CHAY", "NHÀ XE - CHỮA CHÁY", "NHÀ ĐỂ XE - PCCC", "TẦNG HẦM XE - CHỮA CHÁY", "KHU VỰC 1 - CHỮA CHÁY", "THANG BỘ - PCCC", "TRẠM BIẾN ÁP - CHỮA CHÁY", "HẢI PHÒNG - PCCC" })
                k.Chu("B " + t, l(t), "ong/");
            // C: tăng áp mái
            foreach (string t in new[] { "TĂNG ÁP MÁI", "TĂNG ÁP - MÁI" }) k.Chu("C " + t, l(t), "ong_gio/ONG_GIO_TA");
            // D: ống nước đẩy của bơm tăng áp
            foreach (string t in new[] { "ỐNG CHỮA CHÁY TĂNG ÁP DN65", "ỐNG NƯỚC TĂNG ÁP DN50", "ỐNG TĂNG ÁP DN100" }) k.Chu("D " + t, l(t), "ong/ONG_DN" + t.Substring(t.IndexOf("DN") + 2));
            // E: nét vẽ tủ, ký hiệu, chữ chỉ chỗ không phải ống
            foreach (string t in new[] { "TỦ HỌNG NƯỚC VÁCH TƯỜNG", "HỘP HỌNG NƯỚC VÁCH TƯỜNG", "KH HỌNG NƯỚC VÁCH TƯỜNG" }) k.Dung("E " + t + " không phải ống: ra " + l(t), !l(t).StartsWith("ong/"));
            // G: nhãn cỡ ống gió kèm cao độ, lưu lượng: cỡ 800x400
            foreach (string t in new[] { "800x400 CỐT ĐÁY +2.800", "800x400 (CỐT +2.800)", "800x400 TÂM ỐNG +3.200", "800x400 CAO ĐỘ ĐÁY +2.800", "800x400 H=2800", "800x400 H+2800", "800x400 12000m3/h", "800x400 12000m3/h i=1Pa/m" })
            { int r, c; string ei; k.Chu("G " + t, n.CoGio(t, out r, out c, out ei) ? r + "x" + c : "-", "800x400"); }
        }

        static int so;
        static NetKl N(params double[] p) { return new NetKl { Lop = "DUCT", Handle = "S" + ++so, P = p }; }
        static List<NetKl> HaiMep(double x0, double x1, double y0, double w) { return new List<NetKl> { N(x0, y0, x1, y0), N(x0, y0 + w, x1, y0 + w) }; }
        static string Ke(KqOngNet kq)
        {
            Func<OngNet, string> t = o => (o.Co == null ? Math.Round(o.RongVe * 1000) + "x?" : o.Co.R + "x" + o.Co.C) + ":" + Math.Round(o.Dai, 2).ToString(CultureInfo.InvariantCulture);
            return string.Join(" ", kq.Ong.Select(t).OrderBy(s => s, StringComparer.Ordinal).ToArray()) + "|" + string.Join(" ", kq.KhongRo.Select(t).OrderBy(s => s, StringComparer.Ordinal).ToArray());
        }
        static KqOngNet Ghep(List<NetKl> net, string[] tin, double[][] luu, params ChuCoGio[] chu) { return KlOngGioNet.Ghep(net, chu.ToList(), 2, new List<double[]>(), luu.ToList(), new List<double[]>(), tin); }
        static ChuCoGio C(double x, double y, int r, int c) { return new ChuCoGio { X = x, Y = y, R = r, C = c, He = "", W = 1.5, H = 0.2 }; }

        static void Gio(ThuKiem k)
        {
            // V: một ống 600 dài 10 m, bích ngang cách nhau 1,2 m, không có chữ cỡ, chữ "3000 m3/h" ghi cạnh ống (cách mép 0,15 m) hoặc trong lòng: đúng 10 m
            Func<double, double, double, double, List<NetKl>> bich = (x0, x1, y0, w) => { List<NetKl> r = HaiMep(x0, x1, y0, w); for (double x = x0 + 1.2; x < x1 - 0.1; x += 1.2) r.Add(N(x, y0, x, y0 + w)); return r; };
            k.Chu("V1 layer đã gán, có bích, chữ lưu lượng cạnh ống", Ke(Ghep(bich(0, 10, 0, 0.6), new[] { "DUCT" }, new[] { new[] { 5, -0.15 } })), "600x?:10|");
            k.Chu("V1b như V1, không bích", Ke(Ghep(HaiMep(0, 10, 0, 0.6), new[] { "DUCT" }, new[] { new[] { 5, -0.15 } })), "600x?:10|");
            k.Chu("V1c như V1, không chữ lưu lượng", Ke(Ghep(bich(0, 10, 0, 0.6), new[] { "DUCT" }, new double[0][])), "600x?:10|");
            k.Chu("V2 layer đã gán, có bích, chữ lưu lượng trong lòng", Ke(Ghep(bich(0, 10, 0, 0.6), new[] { "DUCT" }, new[] { new[] { 5, 0.3 } })), "600x?:10|");
            k.Chu("V2b như V2, không bích", Ke(Ghep(HaiMep(0, 10, 0, 0.6), new[] { "DUCT" }, new[] { new[] { 5, 0.3 } })), "600x?:10|");
            // V3: trục 800x400 có chữ, nhánh 400 dài 6 m có bích chỉ ghi lưu lượng, layer máy tự nhận (chưa gán): 10 m, nhánh kéo tới tim trục 6 + 0,4 = 6,4 m
            k.Chu("V3 nhánh chỉ ghi lưu lượng, layer chưa gán", Ke(Ghep(bich(0, 10, 0, 0.8).Concat(new[] { N(3, 0.8, 3, 6.8), N(3.4, 0.8, 3.4, 6.8), N(3, 2, 3.4, 2), N(3, 3.2, 3.4, 3.2), N(3, 4.4, 3.4, 4.4), N(3, 5.6, 3.4, 5.6), N(3, 6.8, 3.4, 6.8) }).ToList(), new string[0], new[] { new[] { 3.7, 5 } }, C(8, 0.4, 800, 400))), "400x?:6.4 800x400:10|");
        }
    }
}
