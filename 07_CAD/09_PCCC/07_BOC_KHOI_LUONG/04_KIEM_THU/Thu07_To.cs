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

            // một tờ: mặt bằng bên trái, mặt cắt vẽ rời bên phải; ba ký hiệu ngay trên tên MẶT CẮT TRẠM BƠM (rộng 0,6 × 0,8 × 16 = 7,7 m)
            khung = new List<double[]> { A3(0) }; chu = new List<ChuKl> { Chu("MẶT BẰNG TRẠM BƠM", 10, 5), Chu("MẶT CẮT TRẠM BƠM", 33, 5) };
            k.Chu("hình vẽ rời trong tờ mặt bằng", Loc(khung, chu, Tb("a", 8, 9), Tb("b", 10, 9), Tb("c", 12, 9), Tb("d", 31, 8), Tb("e", 33, 9), Tb("f", 35, 8)), "d:MẶT CẮT TRẠM BƠM e:MẶT CẮT TRẠM BƠM f:MẶT CẮT TRẠM BƠM");
            chu.Add(Chu("MẶT BẰNG TẦNG 1", 20, 7, 0.5)); k.Chu("có tên mặt bằng nằm giữa cụm và tên hình: vẫn đếm", Loc(khung, chu, Tb("d", 31, 8), Tb("e", 33, 9), Tb("f", 35, 8)), ""); chu.RemoveAt(2);
            k.Chu("cụm kéo ra khỏi tầm của tên hình: vẫn đếm", Loc(khung, chu, Tb("d", 31, 8), Tb("e", 33, 9), Tb("f", 35, 8), Tb("g", 33, 13), Tb("h", 33, 17)), "");
        }
    }
}
