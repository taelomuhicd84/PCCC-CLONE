// Hình chi tiết lắp đặt báo cháy, đèn EXIT, đèn sự cố. File THUẦN; bút vẽ, trị số ở ButCt.cs. Ô hình 115 x 124 mm giấy, chữ căn cứ ở đáy ô.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.ChiTiet
{
    public static partial class HinhCt
    {
        const string KC = ButCt.KC, TB = ButCt.TB, PK = ButCt.PK, KT = ButCt.KT, CHU = ButCt.CHU, TRUC = ButCt.TRUC;
        const double SAN = 22; // mặt sàn hoàn thiện của các hình đứng (mm giấy)

        // ---------- đồ vật dùng nhiều lần ----------
        /// Ống luồn dây D20 nổi trên tường, có kẹp.
        static void OngLuon(ButCt b, double d, double[] q, params double[] kep)
        {
            b.Ong(PK, d, q); for (int i = 0; i + 1 < kep.Length; i += 2) b.Hop(PK, kep[i] - d, kep[i + 1] - d * 0.45, kep[i] + d, kep[i + 1] + d * 0.45);
        }
        /// Cửa đi một cánh nhìn thẳng: góc dưới trái (x, y), rộng w, cao h (mm thật).
        static void Cua(ButCt b, double x, double y, double w, double h)
        {
            b.Net(KC, x - 50, y, x - 50, y + h + 50, x + w + 50, y + h + 50, x + w + 50, y); b.Net(KC, x, y, x, y + h, x + w, y + h, x + w, y);
            b.Net(ButCt.TRUC, x + w, y, x, y + h / 2, x + w, y + h); b.Tron(KC, x + 70, y + 1000, 28); b.Net(KC, x + 70, y + 1000, x + 190, y + 1000);
        }
        /// Đầu báo kiểu điểm nhìn cạnh: mép trên đế ở (x, y), k = mm giấy trên mm thật của hệ đang dùng, rộng đế 100.
        static void DauBao(ButCt b, double x, double y)
        {
            b.Hop(TB, x - 52, y - 10, x + 52, y); b.Kin(TB, x - 48, y - 10, x + 48, y - 10, x + 40, y - 30, x - 40, y - 30);
            b.Kin(TB, x - 30, y - 30, x + 30, y - 30, x + 24, y - 47, x - 24, y - 47); for (int i = -2; i <= 2; i++) b.Net(TB, x + i * 11, y - 31, x + i * 9.2, y - 46);
            b.TronTo(TB, x + 34, y - 20, 3.5);
        }
        static void Chuong(ButCt b, double x, double y, double r) { b.Tron(TB, x, y, r); b.Tron(TB, x, y, r * 0.82); b.Tron(TB, x, y, r * 0.25); b.TronTo(TB, x, y, r * 0.09); }
        static void NutAn(ButCt b, double x, double y, double n) { b.Hop(TB, x - n, y - n, x + n, y + n); b.Hop(TB, x - n * 0.8, y - n * 0.8, x + n * 0.8, y + n * 0.8); b.Tron(TB, x, y - n * 0.1, n * 0.45); b.TronTo(TB, x, y - n * 0.1, n * 0.22); }
        static void CoiDen(ButCt b, double x, double y, double n) { b.Hop(TB, x - n * 0.8, y - n, x + n * 0.8, y + n); b.Hop(TB, x - n * 0.6, y + n * 0.1, x + n * 0.6, y + n * 0.8); b.Tron(TB, x, y - n * 0.45, n * 0.38); b.Tron(TB, x, y - n * 0.45, n * 0.2); }
        static void Den(ButCt b, double x, double y, double n) { b.Hop(TB, x - n, y - n * 0.6, x + n, y + n * 0.6); b.Tron(TB, x, y, n * 0.42); double k = n * 0.42 * 0.7071; b.Net(TB, x - k, y - k, x + k, y + k); b.Net(TB, x - k, y + k, x + k, y - k); }

        /// Người chạy của biển thoát nạn: (x, y) chân, cao h (đơn vị hệ đang dùng), huong 1 = chạy sang phải.
        static void NguoiChay(ButCt b, double x, double y, double h, double day, int huong)
        {
            Func<double, double> u = a => x + huong * a * h; b.TronTo(TB, u(0.14), y + 0.88 * h, 0.1 * h);
            b.NetDay(TB, day * 1.5, u(0.08), y + 0.74 * h, u(-0.03), y + 0.44 * h);
            b.NetDay(TB, day, u(-0.03), y + 0.44 * h, u(0.17), y + 0.3 * h, u(0.12), y + 0.03 * h, u(0.22), y + 0.03 * h);
            b.NetDay(TB, day, u(-0.03), y + 0.44 * h, u(-0.1), y + 0.2 * h, u(-0.32), y + 0.16 * h);
            b.NetDay(TB, day, u(0.08), y + 0.7 * h, u(0.27), y + 0.55 * h, u(0.36), y + 0.66 * h); b.NetDay(TB, day, u(0.07), y + 0.7 * h, u(-0.17), y + 0.66 * h, u(-0.24), y + 0.5 * h);
        }
        static void MuiTen(ButCt b, double x, double y, double l, int huong) { b.NetDay(TB, 1.1, x - huong * l / 2, y, x + huong * l * 0.1, y); b.To(TB, x + huong * l / 2, y, x + huong * l * 0.05, y + l * 0.34, x + huong * l * 0.05, y - l * 0.34); }

        // ---------- báo cháy ----------
        static void TuBc(ButCt b, SoCt so)
        {
            double[] dk = so.Day("ct_tu_dk"); double truoc = so.So("ct_tu_truoc") * 1000, s = 1 / 36.0, tran = 2900, d0 = 1150, d1 = 1750;
            b.Dat(37, SAN, s);
            b.San(-1130, 680, -130, 0); b.San(-1130, 680, tran, tran + 130);
            // tủ: khung, mặt điều khiển (màn hình, đèn, phím), cửa dưới có khoá
            b.Hop(TB, -230, d0, 230, d1); b.Hop(TB, -205, d0 + 25, 205, d1 - 25); b.Net(TB, -205, 1420, 205, 1420);
            b.Hop(TB, -165, 1590, 60, 1695); b.Hop(TB, -150, 1605, 45, 1680); for (int i = 0; i < 5; i++) b.TronTo(TB, 100, 1688 - i * 24, 8);
            for (int i = 0; i < 6; i++) for (int j = 0; j < 2; j++) b.Hop(TB, -165 + i * 42, 1460 + j * 48, -135 + i * 42, 1490 + j * 48);
            b.Tron(TB, 160, 1500, 18); b.Net(TB, 160, 1488, 160, 1512); for (int i = 0; i < 4; i++) b.Net(TB, -120, 1230 + i * 30, 120, 1230 + i * 30);
            OngLuon(b, 32, new double[] { -90, d1, -90, tran }, -90, 2050, -90, 2450, -90, 2780); OngLuon(b, 32, new double[] { 70, d1, 70, tran }, 70, 2050, 70, 2450, 70, 2780);
            b.Hop(PK, 380, 1210, 500, 1390); b.Hop(PK, 415, 1260, 465, 1340); b.Net(PK, 440, 1300, 440, 1325); OngLuon(b, 32, new double[] { 380, 1300, 230, 1300 }); OngLuon(b, 32, new double[] { 440, 1390, 440, tran }, 440, 1800, 440, 2450);
            b.Net(PK, -200, d0, -200, 250); b.Net(PK, -270, 250, -130, 250); b.Net(PK, -245, 205, -155, 205); b.Net(PK, -220, 160, -180, 160);
            foreach (double y in new[] { dk[0] * 1000, dk[1] * 1000 }) b.Net(TRUC, -680, y, 330, y);
            b.KtDung(12.5, 0, dk[0] * 1000, -700, "≥ " + ButCt.Mm(dk[0])); b.KtDung(7.5, 0, dk[1] * 1000, -700, "≤ " + ButCt.Mm(dk[1])); b.KtDung(21.5, d1, tran, -230, "≥ " + ButCt.Mm(so.So("ct_tu_tran")) + " (1)");
            b.Dan(-200, 420, 34, 36, "DÂY TIẾP ĐỊA"); b.Dan(-230, 1300, 14.5, 56, "TỦ TRUNG", "TÂM BC"); b.Dan(490, 1215, 33, 45.5, "APTOMAT", "RIÊNG 220 V");
            b.TenHinh(33, "MẶT ĐỨNG");
            // mặt cắt: tường, tủ, khoảng trống trước tủ
            b.Dat(63, SAN, s); b.San(-160, 1640 + 90, -130, 0); b.San(-160, 1640 + 90, tran, tran + 130); b.Tuong(-100, 0, 0, tran, false);
            b.Hop(TB, 0, d0, 120, d1); b.Hop(TB, 120, d0 + 25, 135, d1 - 25); b.Hop(TB, 135, 1590, 145, 1695); foreach (double y in new double[] { 1230, 1670 }) { b.Net(PK, -60, y, 30, y); b.Net(PK, -60, y - 14, -60, y + 14); b.Hop(PK, 20, y - 18, 34, y + 18); }
            OngLuon(b, 32, new double[] { 45, d1, 45, tran }, 45, 2050, 45, 2450, 45, 2780);
            b.Net(TRUC, 120 + truoc, 0, 120 + truoc, 2000, 120, 2000); b.KtNgang(SAN + 850 * s, 120, 120 + truoc, d0, "≥ " + ButCt.Mm(truoc / 1000));
            b.ChuGiay(b.X(120 + truoc / 2), b.Y(1650), "KHOẢNG TRỐNG", ButCt.C, 0); b.ChuGiay(b.X(120 + truoc / 2), b.Y(1650) - 3, "THAO TÁC TRƯỚC TỦ", ButCt.C, 0);
            b.Dan(45, 2600, 74, b.Y(2600) - 4, "ỐNG LUỒN DÂY D20"); b.Dan(140, 1640, 74, b.Y(2110), "PHẦN ĐIỀU KHIỂN"); b.Dan(-60, 1230, 69, b.Y(1150) - 14, "VÍT NỞ"); b.Dan(-50, 420, 69, b.Y(420) + 3, "TƯỜNG XÂY");
            b.TenHinh(87, "MẶT CẮT BÊN");
            b.CanCu("(1) KHI TRẦN BẰNG VẬT LIỆU CHÁY ĐƯỢC.", "TCVN 7568-14:2025, ĐIỀU 5.12.3, 5.12.5, 5.12.7.");
        }

        static void NutChuong(ButCt b, SoCt so)
        {
            double r = so.So("nut_trong_truoc") * 1000, cach = so.So("nut_cach_cua") * 1000, yn = so.Cao("nut") * 1000, yc = so.Cao("chuong") * 1000, tran = Math.Max(2850, yc + 400), sai = so.Day("ct_nut_cao")[1], s = Math.Min(1 / 34.0, 84 / tran);
            b.Dat(40, SAN, s); double xc = cach;
            b.San(-1150, xc + 860, -130, 0); b.Gay(-1150, tran, xc + 860, tran); Cua(b, xc, 0, 800, 2100);
            b.Tron(TRUC, 0, yn, r); NutAn(b, 0, yn, 75);
            if (so.CoiDen) { CoiDen(b, 0, yc, 120); OngLuon(b, 36, new double[] { 0, yc + 120, 0, tran }, 0, tran - 150); OngLuon(b, 36, new double[] { 0, yn + 75, 0, yc - 120 }, 0, yn + 350, 0, yc - 300); }
            else { Chuong(b, 0, yc, 110); Den(b, 330, yc, 110); OngLuon(b, 36, new double[] { 110, yc, 220, yc }); OngLuon(b, 36, new double[] { 0, yc + 110, 0, tran }, 0, tran - 150); OngLuon(b, 36, new double[] { 0, yn + 75, 0, yc - 110 }, 0, yn + 350, 0, yc - 300); }
            b.KtDung(11, 0, yn, -75, ButCt.Mm(yn / 1000) + (Math.Abs(yn / 1000 - so.So("ct_nut_cao")) < 1e-9 ? " ± " + ButCt.Mm(sai) : "")); b.KtDung(11, yn, yc, -110, null); b.KtDung(6, 0, yc, -110, ButCt.Mm(yc / 1000) + " (≥ " + ButCt.Mm(so.So("ct_chuong_min")) + ")");
            b.BanKinh(0, yn, r, 215, "R" + ButCt.Mm(r / 1000), -3.6, 2.2); b.KtNgang(b.Y(yn - r) - 7, 0, xc, yn - 75, null);
            double yt = b.Y(tran);
            if (so.CoiDen) b.Dan(60, yc + 60, 46, yt + 3, "CÒI ĐÈN BÁO CHÁY"); else { b.Dan(-70, yc + 60, 10, yt + 3, "CHUÔNG BÁO CHÁY"); b.Dan(400, yc + 40, 54, yt + 3, "ĐÈN BÁO CHÁY"); }
            b.Dan(18, tran - 260, 45, yt + 8.5, "ỐNG LUỒN DÂY D20"); b.Dan(-75, yn + 40, 16, b.Y(yn + r) + 1, "NÚT ẤN"); b.TenHinh(42, "MẶT ĐỨNG");
            // mặt cắt qua tường tại nút ấn
            b.Dat(90, SAN, s); b.San(-190, 690, -130, 0); b.Tuong(-150, 0, 0, tran, true);
            b.Hop(TB, 0, yn - 75, 55, yn + 75); b.Hop(TB, 55, yn - 40, 75, yn + 25); b.Cung(TRUC, 55, yn, r, -90, 90); b.Net(TRUC, 55, yn - r, 55, yn - 75); b.Net(TRUC, 55, yn + 75, 55, yn + r);
            double n = so.CoiDen ? 120 : 110; b.Hop(TB, 0, yc - n, 30, yc + n); b.Kin(TB, 30, yc - n * 0.9, 95, yc - n * 0.6, 95, yc + n * 0.6, 30, yc + n * 0.9);
            OngLuon(b, 36, new double[] { 20, yn + 75, 20, yc - n }, 20, yn + 350, 20, yc - 300); OngLuon(b, 36, new double[] { 20, yc + n, 20, tran }, 20, tran - 150);
            foreach (double y in new[] { yn + 45, yn - 45, yc + 60, yc - 60 }) b.Net(PK, -70, y, 15, y);
            b.BanKinh(55, yn, r, 0, "R" + ButCt.Mm(r / 1000), 1, 2); b.ChuGiay(101.5, b.Y(yn - r) - 4, "KHÔNG GIAN", ButCt.C, 0); b.ChuGiay(101.5, b.Y(yn - r) - 7, "TRỐNG", ButCt.C, 0);
            b.Dan(-75, tran - 250, 96, yt + 3, "TƯỜNG"); b.TenHinh(97, "MẶT CẮT");
            b.CanCu("TCVN 7568-14:2025, ĐIỀU 5.10.4, 5.11.3.1.2.");
        }

        static void DauBaoCt(ButCt b, SoCt so)
        {
            double[] kh = so.Day("ct_khoi_tran"), nh = so.Day("ct_nhiet_tran"), h = so.Day("ct_khoi_h"), tr = so.Day("ct_db_trong"); double[] kep = so.Day("ct_kep"); double s = 1 / 6.5;
            // dưới sàn bê tông
            b.Dat(57, 112, s); b.San(-300, 300, 0, 28);
            b.Ong(PK, 20, -300, -14, -26, -14); b.Ong(PK, 20, 26, -14, 300, -14); b.Hop(PK, -26, -26, 26, 0); b.Net(PK, -26, -4, 26, -4); DauBao(b, 0, -26);
            foreach (double x in new double[] { -210, -95, 95, 210 }) Kep(b, x, -14);
            b.KtDung(b.X(70), -62, 0, 30, "A");
            b.Dan(-20, -20, 32, 101.3, "HỘP NỐI"); b.Dan(-210, -28, 9, 103.5, "KẸP ỐNG"); b.Dan(-20, -55, 31, 96.5, "ĐẦU BÁO VÀ ĐẾ"); b.Dan(34, -46, 78, 97, "ĐÈN CHỈ THỊ"); b.Dan(160, -14, 88, 104.5, "ỐNG LUỒN DÂY D20"); b.Dan(-250, 14, 20, 119, "SÀN BÊ TÔNG");
            b.ChuGiay(57, 91.5, "LẮP DƯỚI SÀN BÊ TÔNG", 2.1, 0);
            // dưới trần giả
            b.Dat(57, 84, s); b.San(-300, 300, 0, 28);
            b.Ong(PK, 20, -300, -14, -26, -14); b.Ong(PK, 20, 26, -14, 300, -14); b.Hop(PK, -26, -26, 26, 0); b.Net(PK, -26, -4, 26, -4); foreach (double x in new double[] { -95, 95 }) Kep(b, x, -14);
            b.OngMem(PK, 15, 0, -26, 0, -125, 22); b.TranGia(-300, 300, -131); foreach (double x in new double[] { -200, 200 }) { b.Net(PK, x, 0, x, -125); b.Hop(PK, x - 7, -131, x + 7, -119); }
            DauBao(b, 0, -131); b.KtDung(b.X(84), -167, -131, 34, "A");
            b.Dan(-200, -70, 28.5, 76, "TY TREO TRẦN"); b.Dan(-10, -50, 29, 70.5, "ỐNG MỀM D20"); b.Dan(-270, -128, 19, 55.5, "TRẦN GIẢ"); b.Dan(-20, -160, 31, 52, "ĐẦU BÁO VÀ ĐẾ"); b.Dan(20, -20, 72, 74, "HỘP NỐI");
            b.Dan(34, -151, 78, 52, "ĐÈN CHỈ THỊ"); b.ChuGiay(57, 46.5, "LẮP DƯỚI TRẦN GIẢ", 2.1, 0);
            b.Bang(4, 42.5, new double[] { 32, 41, 34 }, 4.5, new[] { "LOẠI ĐẦU BÁO", "CHIỀU CAO TRẦN H (m)", "A (mm)" }, new[] { "KHÓI KIỂU ĐIỂM", "H < " + ButCt.M(h[0]), ButCt.Mm(kh[0]) + " ÷ " + ButCt.Mm(kh[1]) },
                new[] { "KHÓI KIỂU ĐIỂM", ButCt.M(h[0]) + " ≤ H ≤ " + ButCt.M(h[1]), "≤ " + ButCt.Mm(so.So("ct_khoi_tran_cao")) }, new[] { "NHIỆT KIỂU ĐIỂM", "MỌI CHIỀU CAO", ButCt.Mm(nh[0]) + " ÷ " + ButCt.Mm(nh[1]) });
            b.CanCu("A: TỪ BỘ PHẬN CẢM BIẾN ĐẾN TRẦN.", "QUANH ĐẦU BÁO TRỐNG BÁN KÍNH ≥ " + ButCt.Mm(tr[0]) + ", SÂU ≥ " + ButCt.Mm(tr[1]) + ".", "KẸP ỐNG CÁCH HỘP NỐI " + ButCt.Mm(kep[0]) + ", CÁCH NHAU " + ButCt.Mm(kep[1]) + ".", "TCVN 7568-14:2025, ĐIỀU 5.8.2.1.1 d, 5.9.1.1.1, 5.9.2.1.1.");
        }
        /// Kẹp ống dưới sàn: cùm chữ U và vít nở.
        static void Kep(ButCt b, double x, double y) { b.Net(PK, x - 9, 0, x - 9, y, x + 9, y, x + 9, 0).Dinh[1][2] = 1; b.Net(PK, x, 0, x, 18); b.Net(PK, x - 3, 14, x + 3, 14); b.Net(PK, x - 3, 8, x + 3, 8); }

        static void DenPhong(ButCt b, SoCt so)
        {
            double s = 1 / 34.0, max = so.So("ct_chi_thi_max") * 1000, tran = 2900, cua = 2100, xd = so.TrenCua ? 450 : -so.So("den_phong_cach_cua") * 1000, yd = so.TrenCua ? Math.Max(so.Cao("den_phong") * 1000, cua + 50 + 130) : so.Cao("den_phong") * 1000;
            b.Dat(28, SAN, s); b.San(-550, 1150, -130, 0); b.San(-550, 1150, tran, tran + 130); Cua(b, 0, 0, 900, cua);
            Den(b, xd, yd, 110); OngLuon(b, 36, new double[] { xd, yd + 66, xd, tran }, xd, yd + 250, xd, tran - 120);
            b.KtDung(7, 0, yd, xd - 110, ButCt.Mm(yd / 1000) + " (≤ " + ButCt.Mm(max / 1000) + ")"); if (!so.TrenCua) b.KtNgang(b.Y(yd) - 9, xd, 0, yd - 66, null, -1);
            b.Dan(xd + 60, yd - 20, so.TrenCua ? 46 : 33, 117, "ĐÈN BÁO PHÒNG"); b.ChuGiay(b.X(540), b.Y(1050), "CỬA RA VÀO", ButCt.C, 0);
            b.TenHinh(37, "MẶT ĐỨNG (HÀNH LANG)");
            // mặt cắt qua tường ngăn phòng và hành lang
            b.Dat(88, SAN, s); b.San(-780, 780, -130, 0); b.San(-780, 780, tran, tran + 130); b.Tuong(-50, 50, 0, tran, false);
            b.Hop(TB, -95, yd - 66, -50, yd + 66); b.Kin(TB, -95, yd - 40, -130, yd - 25, -130, yd + 25, -95, yd + 40);
            b.Hop(PK, 385, tran - 45, 475, tran); b.Ong(PK, 30, 385, tran - 22, 72, tran - 22, 72, yd, -50, yd); foreach (double y in new double[] { tran - 250, yd + 200 }) b.Hop(PK, 50, y - 16, 95, y + 16);
            b.Dat(b.X(430), b.Y(tran - 45), 1 / 13.0); DauBao(b, 0, 0); b.Dat(88, SAN, s);
            b.Dan(550, tran - 75, 92.2, b.Y(tran) - 12, "ĐẦU BÁO"); b.ChuGiay(b.X(-420), b.Y(1000), "HÀNH LANG", 2.1, 0); b.ChuGiay(b.X(445), b.Y(1000), "TRONG PHÒNG", 2.1, 0);
            b.Dan(72, 2350, 93, b.Y(1800), "DÂY TÍN HIỆU", "TỪ ĐẦU BÁO"); b.Dan(-115, yd - 32, 78, b.Y(yd) - 7, "ĐÈN"); b.TenHinh(88, "MẶT CẮT");
            b.CanCu("ĐÈN ĐẶT LIỀN KỀ CỬA, MỘT ĐÈN DÙNG CHUNG CHO CÁC ĐẦU BÁO TRONG PHÒNG.", "TCVN 7568-14:2025, ĐIỀU 5.8.2.4.3, 5.11.3.2.1.");
        }

        // ---------- đèn ----------
        /// Mặt biển EXIT: tâm (x, y), nửa rộng, nửa cao; huong -1 trái, 1 phải, 0 không mũi tên.
        static void BienExit(ButCt b, double x, double y, double a, double c, int huong, double k)
        {
            b.Hop(TB, x - a, y - c, x + a, y + c); b.Hop(TB, x - a * 0.95, y - c * 0.88, x + a * 0.95, y + c * 0.88);
            NguoiChay(b, x - huong * a * 0.05 - (huong == 0 ? a * 0.55 : 0), y - c * 0.7, c * 1.4, k, huong == 0 ? 1 : huong); if (huong != 0) MuiTen(b, x + huong * a * 0.62, y, a * 0.5, huong);
            b.ChuGiay(b.X(huong == 0 ? x + a * 0.3 : x - huong * a * 0.6), b.Y(y), "EXIT", Math.Min(3.4, Math.Min((b.Y(y + c) - b.Y(y)) * 0.75, 3.4 * (huong == 0 ? 1.15 : 0.55) * (b.X(a) - b.X(0)) / TinhToan.HinhPhang.RongChu("EXIT", 3.4))), 0);
        }
        static void ExitCua(ButCt b, SoCt so)
        {
            double s = 1 / 34.0, tran = 3000, ye = so.Cao("exit") * 1000; double[] q = so.Day("ct_exit_cao"); if (ye - 100 < 2160) throw new Exception("\"so\": exit = " + ButCt.M(ye / 1000) + " m thì biển đè khuôn cửa cao 2,1 m, cần từ 2,26 m");
            b.Dat(30, SAN, s); b.San(-450, 1350, -130, 0); b.San(-450, 1350, tran, tran + 130); Cua(b, 0, 0, 900, 2100);
            BienExit(b, 450, ye, 200, 95, 0, 0.35); OngLuon(b, 36, new double[] { 450, ye + 95, 450, tran - 50 }, 450, ye + 260); b.Hop(PK, 405, tran - 50, 495, tran);
            b.KtDung(9, 0, ye, 250, ButCt.Mm(ye / 1000) + " (" + ButCt.Mm(q[0]) + " ÷ " + ButCt.Mm(q[1]) + ")"); b.Dan(600, ye + 60, 53, 117, "ĐÈN EXIT CÓ ẮC QUY"); b.Dan(430, tran - 25, 38, 112.2 + 2.5, "HỘP NỐI"); b.ChuGiay(b.X(560), b.Y(1050) + 1.5, "LỐI RA", ButCt.C, 0); b.ChuGiay(b.X(560), b.Y(1050) - 1.5, "THOÁT NẠN", ButCt.C, 0);
            b.TenHinh(44, "MẶT ĐỨNG");
            b.Dat(84, SAN, s); b.San(-230, 900, -130, 0); b.San(-230, 900, tran, tran + 130); b.Net(KC, -100, 2100, 100, 2100); b.Tuong(-100, 100, 2100, tran, false); b.Net(KC, -100, 0, -100, 2100); b.Net(KC, 100, 0, 100, 2100); b.Hop(KC, -25, 0, 25, 2080);
            b.Hop(TB, 100, ye - 95, 150, ye + 95); b.Hop(TB, 150, ye - 80, 158, ye + 80); foreach (double y in new[] { ye - 50, ye + 50 }) { b.Net(PK, 30, y, 125, y); b.Net(PK, 30, y - 14, 30, y + 14); } OngLuon(b, 36, new double[] { 122, ye + 95, 122, tran - 50 }, 122, ye + 260); b.Hop(PK, 100, tran - 50, 170, tran);
            b.Dan(122, 2850, 92, b.Y(2780), "ỐNG LUỒN D20"); b.Dan(40, ye - 50, 92, b.Y(1900), "VÍT NỞ"); b.Dan(0, 1300, 92, b.Y(1100), "CÁNH CỬA"); b.Dan(150, ye + 20, 92, b.Y(ye) - 3.5, "ĐÈN EXIT"); b.TenHinh(95, "MẶT CẮT");
            b.CanCu("CỬA CAO HƠN " + ButCt.Mm(q[1]) + " THÌ ĐẶT NGAY TRÊN CỬA. HAI BIỂN CÁCH NHAU ≤ " + ButCt.M(so.So("exit_cach")) + " m.", "TCVN 13456:2022, ĐIỀU 5.2.1, 5.2.6, 5.2.8.");
        }
        static void ExitTran(ButCt b, SoCt so)
        {
            double s = 1 / 9.5; double[] q = so.Day("ct_exit_cao");
            Action<double, bool> treo = delegate(double x, bool canh)
            {
                b.Dat(x, 106, s); double a = canh ? 110 : 250; b.San(-a, a, 0, 60); b.TranGia(-a, a, -150); b.Hop(PK, -35, -40, 35, 0); b.Net(PK, -35, -6, 35, -6);
                foreach (double t in canh ? new double[] { 0 } : new double[] { -140, 140 }) { if (canh) continue; b.Net(PK, t - 2, 0, t - 2, -230); b.Net(PK, t + 2, 0, t + 2, -230); b.Hop(PK, t - 10, -8, t + 10, 0); b.Net(PK, t, 0, t, 32); b.Net(PK, t - 6, 26, t + 6, 26); }
                if (canh) b.Ong(PK, 20, 0, -40, 0, -230); else b.OngMem(PK, 18, 0, -40, 0, -230, 14);
            };
            treo(34, false); BienExit(b, 0, -310, 185, 80, 1, 0.7); b.Dan(-142, -200, 3, 84, "TY TREO"); b.Dan(0, -95, 51, 84, "ỐNG MỀM D20"); b.Dan(-20, -20, 46, 118.5, "HỘP NỐI"); b.Dan(-215, 30, 14, 118.5, "SÀN BÊ TÔNG"); b.Dan(-230, -146, 3, 94.5, "TRẦN GIẢ");
            b.ChuGiay(34, 61.5, "MẶT TRƯỚC", 2.1, 0);
            treo(87, true); b.Hop(TB, -25, -390, 25, -230); b.Net(TB, -18, -390, -18, -230); b.Net(TB, 18, -390, 18, -230); b.Dan(25, -300, 93.5, 69, "BIỂN HAI MẶT"); b.ChuGiay(87, 61.5, "MẶT BÊN", 2.1, 0);
            // kiểu mũi tên
            b.Dat(0, 0, 1); BienExit(b, 24, 49, 15, 6.5, -1, 0.6); BienExit(b, 24 + 33, 49, 15, 6.5, 1, 0.6); b.ChuGiay(24, 39.5, "CHỈ SANG TRÁI", ButCt.C, 0); b.ChuGiay(57, 39.5, "CHỈ SANG PHẢI", ButCt.C, 0);
            // cao lắp đặt
            b.Dat(91, 20, 1 / 110.0); b.San(-1500, 1800, -250, 0); b.Hop(TB, -350, 2200, 350, 2500); b.Net(PK, -200, 2500, -200, 2900); b.Net(PK, 200, 2500, 200, 2900); b.Net(KC, -1500, 2900, 1800, 2900);
            b.KtDung(b.X(-900), 0, 2350, -350, ButCt.Mm(q[0]) + " ÷ " + ButCt.Mm(q[1]));
            b.ChuGiay(33, 26, "CAO LẮP ĐẶT TÍNH TỪ MẶT SÀN", ButCt.C, 0); b.ChuGiay(33, 22.5, "HOÀN THIỆN ĐẾN BIỂN", ButCt.C, 0);
            b.CanCu("KHU KHÔNG ĐƯỢC BẢO VỆ CHỐNG KHÓI: BIỂN THẤP HƠN TRẦN ≥ " + ButCt.Mm(so.So("ct_exit_khoi")) + ".", "HAI BIỂN DỌC ĐƯỜNG THOÁT NẠN CÁCH NHAU ≤ " + ButCt.M(so.So("exit_cach")) + " m.", "TCVN 13456:2022, ĐIỀU 5.2.2, 5.2.6, 5.2.8.");
        }
        static void SuCo(ButCt b, SoCt so)
        {
            double s = 0.1, yd = 66; // đoạn tường giữa đèn và sàn cắt bớt: số cao là số thật, không đo trên hình
            Action<double, double, double> khung = delegate(double x, double x0, double x1)
            {
                b.Dat(x, yd, s); b.San(x0, x1, 460, 500); b.TranGia(x0, x1, 215); b.Dat(x, SAN, s); b.San(x0, x1, -40, 0);
            };
            khung(33, -280, 280); b.Dat(33, yd, s); b.Net(KC, -280, 215, -280, -270); b.Net(KC, 280, 215, 280, -270); b.Gay(-280, -270, 280, -270); b.Dat(33, SAN, s); b.Net(KC, -280, 0, -280, 125); b.Net(KC, 280, 0, 280, 125); b.Gay(-280, 125, 280, 125);
            b.Dat(33, yd, s); b.Hop(TB, -135, -60, 135, 60); b.Hop(TB, -125, -50, 125, 50); for (int i = 0; i < 5; i++) b.Net(TB, -105, -30 + i * 14, -25, -30 + i * 14); b.TronTo(TB, 60, -25, 6); b.TronTo(TB, 85, -25, 6); b.Hop(TB, 50, 5, 100, 30);
            foreach (double x in new double[] { -75, 75 }) { b.Hop(TB, x - 9, 60, x + 9, 74); b.Tron(TB, x, 112, 40); b.Tron(TB, x, 112, 31); b.Tron(TB, x, 112, 11); }
            b.Hop(PK, 180, -40, 240, 40); b.Tron(PK, 210, 0, 22); b.TronTo(PK, 201, 0, 4); b.TronTo(PK, 219, 0, 4); b.Net(PK, 180, -20, 135, -20); OngLuon(b, 20, new double[] { 210, 40, 210, 235 }, 210, 150); b.OngMem(PK, 18, 210, 235, 210, 425, 10); b.Hop(PK, 170, 425, 250, 460); b.Net(PK, 170, 431, 250, 431);
            b.KtGiay(11, SAN, yd - 6, b.X(-135), ButCt.Mm(so.Cao("su_co")), 9);
            b.Dan(-230, 480, 12, 119.5, "SÀN BÊ TÔNG"); b.Dan(180, 445, 38, 105, "HỘP NỐI"); b.Dan(201, 330, 34, 97.5, "ỐNG MỀM D20"); b.Dan(-200, 219, 17, 92, "TRẦN GIẢ"); b.Dan(200, 190, 34, 83, "ỐNG LUỒN D20"); b.Dan(215, -35, 45, 54, "Ổ CẮM"); b.Dan(-60, -55, 29, 49.5, "ĐÈN CÓ ẮC QUY");
            b.TenHinh(33, "MẶT TRƯỚC");
            khung(80, -130, 300); b.Dat(80, yd, s); b.Tuong(-60, 40, -270, 460, false); b.Gay(-60, -270, 40, -270); b.Dat(80, SAN, s); b.Tuong(-60, 40, 0, 125, true);
            b.Dat(80, yd, s); b.Hop(TB, 40, -60, 100, 60); b.Hop(TB, 64, 60, 78, 74); b.Kin(TB, 58, 92, 86, 76, 106, 128, 78, 142); b.Net(TB, 106, 128, 112, 100, 86, 76);
            foreach (double y in new double[] { -38, 38 }) { b.Net(PK, -15, y, 52, y); b.Net(PK, -15, y - 7, -15, y + 7); b.Hop(PK, 40, y - 6, 47, y + 6); } OngLuon(b, 20, new double[] { 51, 150, 51, 235 }, 51, 190); b.OngMem(PK, 18, 51, 235, 51, 425, 6); b.Hop(PK, 40, 425, 90, 460);
            b.Dan(100, 0, 94, yd + 2, "ĐÈN SỰ CỐ"); b.Dan(20, -38, 91, 54, "VÍT NỞ"); b.Dan(20, -170, 91, 45, "TƯỜNG"); b.TenHinh(88, "MẶT BÊN");
            b.CanCu("CAO LẮP ĐẶT LÀ ĐỀ XUẤT CỦA THIẾT KẾ, TIÊU CHUẨN KHÔNG QUY ĐỊNH SỐ NÀY.", "VỊ TRÍ, ĐỘ RỌI: TCVN 13456:2022, ĐIỀU 5.1.1, 5.1.2.");
        }
    }
}
