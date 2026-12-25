// Thử nhận tờ, hình không phải mặt bằng (KlTo). Toạ độ mét; tờ A3 tỉ lệ 1:100 là 42 × 29,7 m. Tên trong ca thử là tên chung, không lấy của hồ sơ nào.
using System;
using System.Collections.Generic;
using System.Linq;
using TKPCCC.KhoiLuong;

namespace TKPCCC.TinhToan
{
    public static class Thu07_To
    {
        // chữ cao c, tâm ở x, y
        static ChuKl Chu(string s, double x, double y, double c = 0.8, string khoi = "") { return new ChuKl { Chu = s, X = x, Y = y, W = 0.6 * c * s.Length, H = c, Khoi = khoi }; }
        static DiemKl Tb(string h, double x, double y) { return new DiemKl { Handle = h, Ma = "BC_KHOI", X = x, Y = y, W = 0.6, H = 0.6 }; }
        static double[] A3(double x) { return new[] { x, 0, x + 42, 29.7 }; }
        static string Loc(List<double[]> khung, List<ChuKl> chu, params DiemKl[] mon) { return string.Join(" ", KlTo.Loc(khung, chu, mon.ToList()).OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => p.Key + ":" + p.Value.Ten).ToArray()); }
        /// Tên các tờ, hình máy còn nghi nên vẫn đếm (câu "Vẫn đếm trên … tờ")
        static string Nghi(List<double[]> khung, List<ChuKl> chu, params DiemKl[] mon) { List<ToKl> n = new List<ToKl>(); KlTo.Loc(khung, chu, mon.ToList(), n); return string.Join("; ", n.Select(t => t.Ten).ToArray()); }
        static string Loai(string ten, params ChuKl[] them) { return KlTo.Tim(new List<double[]> { A3(0) }, new[] { Chu(ten, 30, 3) }.Concat(them).ToList()).Select(t => t.Loai.ToString()).FirstOrDefault() ?? "khong co to"; }

        public static void Chay(ThuKiem k)
        {
            foreach (string s in new[] { "SƠ ĐỒ NGUYÊN LÝ HỆ THỐNG BÁO CHÁY", "SO DO NGUYEN LI", "%%USÔ ÑOÀ NGUYEÂN LYÙ", "SƠ ĐỒ KHÔNG GIAN", "FIRE ALARM RISER DIAGRAM", "CHI TIẾT LẮP ĐẶT 01", "MẶT CẮT A-A", "GHI CHÚ CHUNG", "THUYẾT MINH", "DANH MỤC BẢN VẼ", "BẢNG KÝ HIỆU" })
                k.Chu("tờ " + s, Loai(s), "KhongDem");
            foreach (string s in new[] { "MẶT BẰNG BÁO CHÁY TẦNG 1", "MAËT BAÈNG TAÀNG 1", "GROUND FLOOR PLAN" }) k.Chu("tờ " + s, Loai(s, Chu("CHI TIẾT A", 30, 5), Chu("SƠ ĐỒ NGUYÊN LÝ", 5, 20)), "MatBang");
            k.Chu("chi tiết nằm giữa tờ không có tên tờ: không rõ, vẫn đếm", KlTo.Tim(new List<double[]> { A3(0) }, new List<ChuKl> { Chu("CHI TIẾT A", 8, 20) })[0].Loai.ToString(), "KhongRo");
            k.Chu("có ghi chú nhưng tên tờ là TẦNG 2 - BÁO CHÁY: không rõ, vẫn đếm", Loai("GHI CHÚ", Chu("TẦNG 2 - BÁO CHÁY", 30, 8, 1.2)), "KhongRo");
            k.Chu("có ghi chú nhưng tên tờ là HỆ THỐNG BÁO CHÁY: không rõ, vẫn đếm", Loai("GHI CHÚ", Chu("HỆ THỐNG BÁO CHÁY NHÀ XƯỞNG", 30, 8, 1.2)), "KhongRo");
            k.Chu("sơ đồ ghi tên ba tầng chữ to: vẫn là sơ đồ", Loai("SƠ ĐỒ NGUYÊN LÝ", Chu("TẦNG 1", 3, 8), Chu("TẦNG 2", 3, 14), Chu("TẦNG 3", 3, 20)), "KhongDem");
            foreach (string s in new[] { "SƠ ĐỒ BỐ TRÍ THIẾT BỊ PCCC TẦNG 1", "SƠ ĐỒ ĐI DÂY BÁO CHÁY TẦNG 3", "SƠ ĐỒ TUYẾN ỐNG TẦNG 2", "SƠ ĐỒ PHÂN VÙNG BÁO CHÁY TẦNG 1", "SƠ ĐỒ TỔNG THỂ", "SƠ ĐỒ HỆ THỐNG BÁO CHÁY TẦNG 2" })
                k.Chu("tờ " + s + ": vẽ trên mặt bằng, vẫn đếm", Loai(s) == "KhongDem" ? "bo" : "dem", "dem");
            foreach (string s in new[] { "SƠ ĐỒ ĐƠN TUYẾN TỦ BƠM", "SƠ ĐỒ TRỤC ĐỨNG CẤP NƯỚC", "SƠ ĐỒ HỆ THỐNG CHỮA CHÁY", " ĐIỀU CHỈNH SƠ ĐỒ NGUYÊN LÝ HỆ THỐNG BÁO CHÁY", "TÍNH TOÁN THỦY LỰC HỆ THỐNG CHỮA CHÁY" }) k.Chu("tờ " + s, Loai(s), "KhongDem");
            k.Chu("KÍ HIỆU.BV là ô số hiệu của khung tên", Loai("KHO A - PHƯƠNG ÁN CHỮA CHÁY", Chu("KÍ HIỆU.BV", 40, 1.2, 0.16)), "khong co to");
            k.Chu("có ghi chú nhỏ hơn tên tờ lạ: vẫn đếm", Loai("KHO A - PHƯƠNG ÁN SPRINKLER", Chu("GHI CHÚ:", 38, 25, 0.5)), "KhongRo");
            k.Chu("mặt cắt có nhãn quạt chữ to ghi tên tầng, nằm giữa hình", Loai("MẶT CẮT LẮP ĐẶT HỆ THỐNG BÙ KHÍ", Chu("QUẠT BÙ KHÍ TẦNG HẦM", 20, 18, 1.6)), "KhongDem");
            // nét bao nhà 60 × 42 m có chữ CHI TIẾT A nhỏ bên trong; tên mặt bằng ghi dưới nét 5 m. Tên đó nằm trong tờ khác thì là của tờ khác
            List<ChuKl> nha = new List<ChuKl> { Chu("MẶT BẰNG BÁO CHÁY NHÀ KHO", 90, 5), Chu("CHI TIẾT A", 110, 15, 0.4) };
            k.Chu("nét bao nhà không phải khung tờ", Loc(new List<double[]> { new[] { 60.0, 10, 120, 52 } }, nha, Tb("a", 70, 30)), "");
            k.Chu("tờ chi tiết nằm trên tờ mặt bằng", Loc(new List<double[]> { new[] { 60.0, 10, 120, 52 }, new[] { 60.0, -33, 120, 9 } }, nha, Tb("a", 70, 30), Tb("b", 70, -20)), "a:CHI TIẾT A");
            k.Chu("SƠ ĐỒ CHỈ DẪN là nhãn thiết bị, không phải tên tờ", Loai("SƠ ĐỒ CHỈ DẪN THOÁT NẠN"), "khong co to");

            // hai tờ cạnh nhau, có khung gom cả hai (90 × 63 m, cũng tỉ lệ √2), viền trong của tờ, và nét bao nhà 20 × 14 m trong mặt bằng có chữ MẶT CẮT A-A
            List<double[]> khung = new List<double[]> { new[] { -1.0, -1, 89, 62.6 }, A3(0), new[] { 0.5, 0.5, 41.5, 29.2 }, A3(45), new[] { 50.0, 8, 70, 22 } };
            List<ChuKl> chu = new List<ChuKl> { Chu("SƠ ĐỒ NGUYÊN LÝ", 30, 3), Chu("MẶT BẰNG TẦNG 1", 75, 3), Chu("MẶT CẮT A-A", 60, 9, 0.3) };
            k.Chu("chỉ bỏ ký hiệu trên tờ sơ đồ", Loc(khung, chu, Tb("a", 10, 15), Tb("b", 55, 15), Tb("c", 60, 10), Tb("d", 120, 15)), "a:SƠ ĐỒ NGUYÊN LÝ");
            k.Chu("không có khung: vẫn đếm hết", Loc(new List<double[]>(), chu, Tb("a", 10, 15), Tb("b", 55, 15)), "");
            k.Chu("có khung, không có tiêu đề: vẫn đếm hết", Loc(khung, new List<ChuKl>(), Tb("a", 10, 15), Tb("b", 55, 15)), "");

            // bản vẽ không khung tờ: ô 9 × 5 m có tên chi tiết ngay dưới (cách mép 0,9 m); thiết bị thật ở bên cạnh
            khung = new List<double[]> { new[] { 0.0, 5, 9, 10 } }; chu = new List<ChuKl> { Chu("CHI TIẾT HÚT KHÓI", 4.5, 4, 0.5) };
            k.Chu("ô hình chi tiết: tên ngay dưới ô", Loc(khung, chu, Tb("a", 5, 7), Tb("b", 23, 7)), "a:CHI TIẾT HÚT KHÓI");
            k.Chu("tên cách ô 4 m: không phải của ô", Loc(khung, new List<ChuKl> { Chu("CHI TIẾT HÚT KHÓI", 4.5, 1, 0.5) }, Tb("a", 5, 7)), "");

            // hình dán thành một block 3F: tên rộng 7,2 m, hình rộng 10 m; cả tầng dán thành block 4F rộng 40 m có chi tiết nhỏ ở góc
            chu = new List<ChuKl> { Chu("CHI TIẾT LẮP TỦ", 5, 0, 0.8, "3F"), Chu("CHI TIẾT LẮP TỦ", 105, 0, 0.8, "4F") };
            k.Chu("block hình chi tiết bị bỏ, block cả tầng vẫn đếm", Loc(new List<double[]>(), chu, Tb("3F#1", 0, 3), Tb("3F#2", 10, 5), Tb("4F#3", 100, 3), Tb("4F#4", 140, 20)), "3F#1:CHI TIẾT LẮP TỦ 3F#2:CHI TIẾT LẮP TỦ");

            // mặt bằng dán thành block có tên riêng, không khung, nằm đè một phần lên tờ chi tiết: ký hiệu của nó vẫn đếm. Tờ hay ô chi tiết nằm ngay trong block đó thì vẫn bỏ
            chu = new List<ChuKl> { Chu("CHI TIẾT LẮP ĐẶT ĐÈN", 30, 3), Chu("MẶT BẰNG TẦNG TRỆT", 60, 12, 0.8, "5F") };
            k.Chu("mặt bằng dán đè lên tờ chi tiết", Loc(new List<double[]> { A3(0) }, chu, Tb("5F#1", 25, 20), Tb("5F#2", 60, 20), Tb("a", 10, 20)), "a:CHI TIẾT LẮP ĐẶT ĐÈN");
            // đoạn mặt bằng trích đặt gọn trong tờ chi tiết (tên mặt bằng của block nằm ngoài tờ): là hình của tờ đó, không đếm
            k.Chu("đoạn mặt bằng trích trong tờ chi tiết", Loc(new List<double[]> { A3(0) }, new List<ChuKl> { Chu("CHI TIẾT PHÒNG BƠM", 30, 3), Chu("MẶT BẰNG TẦNG 1", 200, 12, 0.8, "6F") }, Tb("6F#1", 25, 20), Tb("6F#2", 30, 20), Tb("b", 100, 20)), "6F#1:CHI TIẾT PHÒNG BƠM 6F#2:CHI TIẾT PHÒNG BƠM");
            chu.Add(Chu("CHI TIẾT A", 74, 17, 0.8, "5F"));
            k.Chu("ô chi tiết trong block mặt bằng", Loc(new List<double[]> { new double[] { 70, 18, 78, 24 } }, chu, Tb("5F#2", 60, 20), Tb("5F#3", 74, 20)), "5F#3:CHI TIẾT A");
            chu = new List<ChuKl> { Chu("CHI TIẾT LẮP ĐẶT ĐÈN", 30, 3, 0.8, "6F"), Chu("MẶT BẰNG TẦNG TRỆT", 75, 3, 0.8, "6F") };
            k.Chu("block chứa cả tờ chi tiết", Loc(new List<double[]> { A3(0), A3(45) }, chu, Tb("6F#1", 25, 20), Tb("6F#2", 70, 20)), "6F#1:CHI TIẾT LẮP ĐẶT ĐÈN");

            // một tờ: mặt bằng bên trái, mặt cắt vẽ rời bên phải; ba ký hiệu ngay trên tên MẶT CẮT TRẠM BƠM (rộng 0,6 × 0,8 × 16 = 7,7 m)
            khung = new List<double[]> { A3(0) }; chu = new List<ChuKl> { Chu("MẶT BẰNG TRẠM BƠM", 10, 5), Chu("MẶT CẮT TRẠM BƠM", 33, 5) };
            k.Chu("hình vẽ rời trong tờ mặt bằng", Loc(khung, chu, Tb("a", 8, 9), Tb("b", 10, 9), Tb("c", 12, 9), Tb("d", 31, 8), Tb("e", 33, 9), Tb("f", 35, 8)), "d:MẶT CẮT TRẠM BƠM e:MẶT CẮT TRẠM BƠM f:MẶT CẮT TRẠM BƠM");
            chu.Add(Chu("MẶT BẰNG TẦNG 1", 20, 7, 0.5)); k.Chu("có tên mặt bằng nằm giữa cụm và tên hình: vẫn đếm", Loc(khung, chu, Tb("d", 31, 8), Tb("e", 33, 9), Tb("f", 35, 8)), ""); chu.RemoveAt(2);
            k.Chu("cụm ba thiết bị giữa mặt bằng, tên chi tiết ghi ngay dưới: vẫn đếm", Loc(khung, chu, Tb("a", 8, 9), Tb("b", 10, 20), Tb("c", 40, 9), Tb("d", 31, 11), Tb("e", 33, 12), Tb("f", 35, 11)), "");
            List<ChuKl> hep = new List<ChuKl> { chu[0], Chu("CHI TIẾT LẮP ĐẶT TỔ HỢP CHUÔNG ĐÈN", 28, 5) }; // tên rộng 0,6 × 0,8 × 34 = 16 m, cụm rộng 4 m
            k.Chu("cụm hẹp hơn hẳn tên hình: vẫn đếm", Loc(khung, hep, Tb("a", 8, 9), Tb("d", 26, 8), Tb("e", 28, 9), Tb("f", 30, 8)), "");
            DiemKl[] hai = { Tb("d", 21, 8), Tb("e", 22, 9), Tb("f", 23, 8), Tb("g", 33, 8), Tb("h", 34, 9), Tb("i", 35, 8) }; // hai cụm rộng 2 m, cách nhau 10 m, gộp lại rộng 14 m
            string tenHep = ":" + hep[1].Chu;
            k.Chu("hai cụm hẹp dưới cùng một tên hình: xét chung", Loc(khung, hep, hai.Concat(new[] { Tb("a", 8, 9) }).ToArray()), string.Join(" ", hai.Select(m => m.Handle + tenHep).ToArray()));
            k.Chu("thiết bị lẻ nằm giữa hai cụm thuộc luôn hình đó", Loc(khung, hep, hai.Concat(new[] { Tb("j", 28, 8.5), Tb("a", 8, 9) }).ToArray()), string.Join(" ", hai.Select(m => m.Handle + tenHep).ToArray()) + " j" + tenHep);
            k.Chu("hai cụm nằm giữa mặt bằng: vẫn đếm", Loc(khung, hep, hai.Concat(new[] { Tb("a", 8, 7), Tb("b", 41, 20) }).ToArray()), "");
            List<double[]> phong = new List<double[]> { A3(0), new[] { 20.0, 22, 26, 26 } };
            k.Chu("phòng có câu ghi chú ở trên không phải bảng ghi chú", Loc(phong, new List<ChuKl> { chu[0], Chu("GHI CHÚ: TRẦN GIẢ", 23, 26.3, 0.2) }, Tb("a", 23, 24)), "");
            k.Chu("ô trống chữ dưới tiêu đề GHI CHÚ: vẫn đếm", Loc(phong, new List<ChuKl> { chu[0], Chu("GHI CHÚ", 23, 26.3, 0.4) }, Tb("a", 23, 24)), "");
            k.Chu("bảng ghi chú có hai dòng chữ", Loc(phong, new List<ChuKl> { chu[0], Chu("GHI CHÚ", 23, 26.3, 0.4), Chu("DÒNG MỘT", 23, 25, 0.2), Chu("DÒNG HAI", 23, 23, 0.2) }, Tb("a", 23, 24)), "a:GHI CHÚ");
            k.Chu("cả tờ chỉ có một câu ghi chú: không đủ để bỏ tờ", Loai("GHI CHÚ: ĐẦU BÁO GẮN DƯỚI TRẦN"), "KhongRo");
            List<ToKl> nghi = new List<ToKl>(); KlTo.Loc(khung, new List<ChuKl> { Chu("CHI TIẾT", 30, 3), Chu("TẦNG 2 - BÁO CHÁY", 30, 8, 1.2) }, new List<DiemKl>(), nghi);
            k.Chu("tờ còn nghi mà vẫn đếm thì kể ra", string.Join(" ", nghi.Select(t => t.Ten).ToArray()), "CHI TIẾT");
            k.Chu("cụm kéo ra khỏi tầm của tên hình: vẫn đếm", Loc(khung, chu, Tb("d", 31, 8), Tb("e", 33, 9), Tb("f", 35, 8), Tb("g", 33, 13), Tb("h", 33, 17)), "");

            // ----- tên sơ đồ: chắc chắn là sơ đồ thì bỏ, tên SƠ ĐỒ khác thì vẫn đếm và phải nhắc -----
            foreach (string s in new[] { "SƠ ĐỒ KHỐI HỆ THỐNG BÁO CHÁY", "SO DO KHOI HE THONG BAO CHAY", "SÔ ÑOÀ KHOÁI HEÄ THOÁNG BAÙO CHAÙY", "SƠ ĐỒ ĐỨNG HỆ THỐNG CHỮA CHÁY", "SÔ ÑOÀ ÑÖÙNG HEÄ THOÁNG CHÖÕA CHAÙY", "SƠ ĐỒ KẾT NỐI HỆ THỐNG BÁO CHÁY", "SƠ ĐỒ ỐNG ĐỨNG CHỮA CHÁY", "SƠ ĐỒ THẲNG ĐỨNG BÁO CHÁY", "SƠ ĐỒ BÁO CHÁY TỰ ĐỘNG", "SÔ ÑOÀ BAÙO CHAÙY TÖÏ ÑOÄNG", "SƠ ĐỒ CHỮA CHÁY VÁCH TƯỜNG", "SƠ ĐỒ CÔNG NGHỆ TRẠM BƠM", "SƠ ĐỒ LẮP ĐẶT TỦ TRUNG TÂM" })
                k.Chu("tờ " + s, Loai(s), "KhongDem");
            List<double[]> mot = new List<double[]> { A3(0) }; DiemKl a1 = Tb("a", 10, 15);
            foreach (string s in new[] { "SƠ ĐỒ BỐ TRÍ THIẾT BỊ PCCC TẦNG 1", "SÔ ÑOÀ ÑI DAÂY BAÙO CHAÙY", "SƠ ĐỒ TUYẾN ỐNG", "SƠ ĐỒ HỆ THỐNG BÁO CHÁY TẦNG 2", "SƠ ĐỒ BÁO CHÁY TẦNG 2", "SƠ ĐỒ CHỮA CHÁY NHÀ XƯỞNG", "SƠ ĐỒ KHỐI NHÀ A", "SƠ ĐỒ KHỐI B", "SƠ ĐỒ LẮP ĐẶT ĐẦU BÁO", "TẦNG 1 - SƠ ĐỒ ĐI DÂY" })
            {
                k.Chu("tờ " + s + ": vẫn đếm", Loc(mot, new List<ChuKl> { Chu(s, 30, 3) }, a1), "");
                k.Chu("tờ " + s + ": có nhắc", Nghi(mot, new List<ChuKl> { Chu(s, 30, 3) }, a1), s);
            }
            chu = new List<ChuKl> { Chu("SƠ ĐỒ NGUYÊN LÝ", 8, 20) };
            k.Chu("tên sơ đồ nằm giữa tờ, tờ không có tên khác: vẫn đếm và nhắc", Loc(mot, chu, a1) + Nghi(mot, chu, a1), "SƠ ĐỒ NGUYÊN LÝ");
            chu = new List<ChuKl> { Chu("SƠ ĐỒ ĐI DÂY BÁO CHÁY", 25, 3), Chu("CHI TIẾT A", 36, 20, 0.5) }; // tên tờ cao 0,8 m, tên chi tiết 0,5 m
            k.Chu("tờ sơ đồ đi dây có chi tiết nhỏ ở cột phải: vẫn đếm và nhắc", Loc(mot, chu, a1) + Nghi(mot, chu, a1), "SƠ ĐỒ ĐI DÂY BÁO CHÁY");
            chu = new List<ChuKl> { Chu("SƠ ĐỒ ĐI DÂY BÁO CHÁY", 25, 3), Chu("GHI CHÚ", 36, 20) };
            k.Chu("tờ sơ đồ đi dây có ghi chú chữ to bằng tên tờ: vẫn đếm và nhắc", Loc(mot, chu, a1) + Nghi(mot, chu, a1), "SƠ ĐỒ ĐI DÂY BÁO CHÁY");
            chu = new List<ChuKl> { Chu("CHI TIẾT LẮP ĐẶT", 30, 3), Chu("SƠ ĐỒ ĐI DÂY", 10, 5, 0.5) };
            k.Chu("tờ chi tiết có một hình nhỏ tên SƠ ĐỒ ĐI DÂY: vẫn là tờ chi tiết", Loc(mot, chu, a1), "a:CHI TIẾT LẮP ĐẶT");
            chu = new List<ChuKl> { Chu("MẶT BẰNG TẦNG 1", 30, 3), Chu("SƠ ĐỒ ĐI DÂY", 10, 5) };
            k.Chu("tờ có tên mặt bằng: không nhắc", Nghi(mot, chu, a1), "");

            // ----- sơ đồ trục đứng: tên tầng xếp theo chiều cao cả tờ, chỉ tầng dưới nằm ở chỗ tên tờ (dải dưới 0,25 × 29,7 = 7,4 m) -----
            k.Chu("sơ đồ 4 tầng, tên tầng ở y = 5 11 17 23", Loai("SƠ ĐỒ NGUYÊN LÝ", Chu("TẦNG 1", 3, 5), Chu("TẦNG 2", 3, 11), Chu("TẦNG 3", 3, 17), Chu("TẦNG 4", 3, 23)), "KhongDem");
            k.Chu("sơ đồ có LẦU, MÁI", Loai("SƠ ĐỒ NGUYÊN LÝ", Chu("TRỆT", 3, 5), Chu("LẦU 1", 3, 11), Chu("LẦU 2", 3, 17), Chu("MÁI", 3, 23)), "KhongDem");
            k.Chu("sơ đồ 4 tầng, chữ tầng 0,5 m to hơn tên tờ 0,4 m", KlTo.Tim(mot, new List<ChuKl> { Chu("SO DO NGUYEN LY HE THONG BAO CHAY", 30, 1.7, 0.4), Chu("TANG 1", 3, 6, 0.5), Chu("TANG 2", 3, 12, 0.5), Chu("TANG 3", 3, 18, 0.5), Chu("TANG MAI", 3, 24, 0.5) })[0].Loai.ToString(), "KhongDem");
            k.Chu("bốn mặt bằng nhỏ xếp 2 × 2, mỗi hàng hai tên tầng: chỉ hai hàng, không phải trục đứng", Loai("SƠ ĐỒ NGUYÊN LÝ", Chu("TẦNG 1", 5, 6), Chu("TẦNG 2", 18, 6), Chu("TẦNG 3", 5, 18), Chu("TẦNG 4", 18, 18)), "KhongRo");
            k.Chu("nhãn thiết bị có chữ TẦNG không phải tên tầng", Loai("SƠ ĐỒ NGUYÊN LÝ", Chu("TẦNG 1", 3, 5), Chu("QUẠT TẦNG 2", 15, 12), Chu("TỦ TẦNG 3", 15, 20)), "KhongRo");

            // ----- phòng có câu ghi chú, ký hiệu phòng: không phải bảng -----
            phong = new List<double[]> { A3(0), new[] { 20.0, 22, 26, 26 } }; ChuKl mb = Chu("MẶT BẰNG TẦNG 1", 10, 5); DiemKl[] bao = { Tb("1A", 22, 24), Tb("1B", 24, 24) };
            k.Chu("phòng có câu ghi chú ở trên, hai đầu báo có chữ S trong ký hiệu", Loc(phong, new List<ChuKl> { mb, Chu("GHI CHÚ: TRẦN GIẢ", 23, 26.3, 0.2), Chu("S", 22, 24, 0.2, "1A"), Chu("S", 24, 24, 0.2, "1B") }, bao), "");
            k.Chu("tiêu đề GHI CHÚ, dưới nó chỉ có chữ của hai ký hiệu", Loc(phong, new List<ChuKl> { mb, Chu("GHI CHÚ", 23, 26.3, 0.4), Chu("S", 22, 24, 0.2, "2F"), Chu("S", 24, 24, 0.2, "2F") }, Tb("2F#1", 22, 24), Tb("2F#2", 24, 24)), "");
            foreach (string s in new[] { "GHI CHÚ: TRẦN GIẢ", "KÝ HIỆU CỬA: D1", "KÝ HIỆU PHÒNG P.101", "DANH MỤC HÀNG HOÁ" })
            {
                // tên phòng, diện tích thẳng mép trái x = 22 (tâm = 22 + nửa bề rộng 0,6 × 0,25 × số chữ / 2): mới hai dòng, chưa phải bảng
                chu = new List<ChuKl> { mb, Chu(s, 23, 25.5, 0.2), Chu("PHÒNG HỌP", 22.675, 24.6, 0.25), Chu("S=24M2", 22.45, 23, 0.25) };
                k.Chu("phòng có tên, diện tích và chữ " + s, Loc(phong, chu, bao), "");
                k.Chu("phòng có tên, diện tích và chữ " + s + ": có nhắc", Nghi(phong, chu, bao), s);
            }
            chu = new List<ChuKl> { mb, Chu("GHI CHÚ: ĐẦU BÁO KHÓI", 23, 25.5, 0.2), Chu("DÒNG MỘT", 22.6, 24.6, 0.2), Chu("DÒNG THỨ HAI", 22.84, 24, 0.2), Chu("DÒNG BA", 22.54, 23.4, 0.2) }; // mép trái 22,12
            k.Chu("câu ghi chú có ba dòng chữ thẳng mép trái ở dưới: là bảng", Loc(phong, chu, bao), "1A:GHI CHÚ: ĐẦU BÁO KHÓI 1B:GHI CHÚ: ĐẦU BÁO KHÓI");
            chu = new List<ChuKl> { mb, Chu("BẢNG KÝ HIỆU", 23, 25.5, 0.3), Chu("ĐẦU BÁO KHÓI", 24, 24.6, 0.2), Chu("NÚT ẤN", 24, 23.4, 0.2) };
            k.Chu("bảng ký hiệu trong góc mặt bằng, chữ canh giữa: vẫn là bảng", Loc(phong, chu, bao), "1A:BẢNG KÝ HIỆU 1B:BẢNG KÝ HIỆU");

            // ----- tờ mặt bằng: sáu đầu báo nằm trọn trên tên một chi tiết (rộng 0,6 × 0,6 × 28 = 10 m), tờ không còn ký hiệu nào khác -----
            chu = new List<ChuKl> { Chu("MẶT BẰNG BÁO CHÁY TRẠM BƠM", 34, 2, 0.5), Chu("CHI TIẾT LẮP ĐẶT ĐẦU BÁO KHÓI", 14, 4, 0.6) };
            DiemKl[] sau = { Tb("a", 9, 10), Tb("b", 13, 10), Tb("c", 17, 10), Tb("d", 9, 13), Tb("e", 13, 13), Tb("f", 17, 13) };
            k.Chu("bỏ thì tờ mặt bằng không còn ký hiệu nào: vẫn đếm", Loc(mot, chu, sau), "");
            k.Chu("bỏ thì tờ mặt bằng không còn ký hiệu nào: có nhắc", Nghi(mot, chu, sau), "CHI TIẾT LẮP ĐẶT ĐẦU BÁO KHÓI");

            // ----- tên MẶT BẰNG ngay trên tờ sơ đồ là của tờ khổ kéo dài 63 × 29,7 m (tỉ lệ 2,1, không nhận là tờ) -----
            List<double[]> dai = new List<double[]> { A3(0), new[] { 0.0, 34.7, 63, 64.4 } };
            foreach (string s in new[] { "SƠ ĐỒ NGUYÊN LÝ HỆ THỐNG BÁO CHÁY", "CHI TIẾT LẮP ĐẶT" })
                k.Chu("tờ " + s + " ngay dưới tờ mặt bằng khổ kéo dài", Loc(dai, new List<ChuKl> { Chu(s, 20, 2.5), Chu("MẶT BẰNG BÁO CHÁY TẦNG 1", 20, 37.5) }, Tb("a", 10, 15), Tb("b", 20, 45)), "a:" + s);
            nha = new List<ChuKl> { Chu("MẶT BẰNG BÁO CHÁY NHÀ KHO", 90, 5), Chu("SƠ ĐỒ NGUYÊN LÝ TỦ BƠM", 110, 15, 0.4) }; phong = new List<double[]> { new[] { 60.0, 10, 120, 52 } };
            k.Chu("nét bao nhà có sơ đồ nhỏ ở góc, tên mặt bằng ghi dưới nét: vẫn đếm và nhắc", Loc(phong, nha, Tb("a", 70, 30)) + Nghi(phong, nha, Tb("a", 70, 30)), "SƠ ĐỒ NGUYÊN LÝ TỦ BƠM");

            // ----- block mặt bằng 5F có chi tiết trùng tên với tờ chi tiết bên ngoài mà nó đè lên -----
            chu = new List<ChuKl> { Chu("CHI TIẾT LẮP ĐẶT", 30, 3), Chu("MẶT BẰNG TẦNG TRỆT", 60, 12, 0.8, "5F"), Chu("CHI TIẾT LẮP ĐẶT", 90, 12, 0.8, "5F") };
            k.Chu("chi tiết trong block trùng tên với tờ bên ngoài", Loc(mot, chu, Tb("5F#1", 25, 20), Tb("5F#2", 60, 20), Tb("a", 10, 20)), "a:CHI TIẾT LẮP ĐẶT");
        }
    }
}
