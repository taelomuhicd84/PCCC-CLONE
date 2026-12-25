// Thử loại trừ: bảng ký hiệu, dải nét mẫu layer. Toạ độ mét.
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
        }
    }
}
