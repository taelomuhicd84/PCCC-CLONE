// Hình chi tiết lắp đặt chữa cháy bằng nước và cách chia tờ. File THUẦN; bút vẽ, trị số ở ButCt.cs. Ô hình 115 x 124 mm giấy.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.ChiTiet
{
    public static partial class HinhCt
    {
        public const double RONG = 115, CAO = 124, DAI = 11; // ô hình, dải tên dưới đáy ô (mm giấy)
        public static readonly HinhMot[] DS = {
            Mot("TU_BC", "BC", "CHI TIẾT LẮP ĐẶT TỦ TRUNG TÂM BÁO CHÁY", TuBc), Mot("NUT_CHUONG", "BC", "CHI TIẾT LẮP ĐẶT NÚT ẤN, CHUÔNG, ĐÈN BÁO CHÁY", NutChuong),
            Mot("DAU_BAO", "BC", "CHI TIẾT LẮP ĐẶT ĐẦU BÁO CHÁY", DauBaoCt), Mot("DEN_PHONG", "BC", "CHI TIẾT LẮP ĐẶT ĐÈN BÁO PHÒNG", DenPhong),
            Mot("TU_CC", "CC", "CHI TIẾT LẮP ĐẶT TỦ CHỮA CHÁY TRONG NHÀ", TuCc), Mot("DAU_PHUN", "CC", "CHI TIẾT LẮP ĐẶT ĐẦU PHUN SPRINKLER", DauPhun), Mot("TREO_ONG", "CC", "CHI TIẾT TREO, ĐỠ ỐNG CHỮA CHÁY", TreoOng),
            Mot("XUYEN_SAN", "CC", "CHI TIẾT ỐNG XUYÊN SÀN", XuyenSan), Mot("XUYEN_TUONG", "CC", "CHI TIẾT ỐNG XUYÊN TƯỜNG", XuyenTuong), Mot("HONG_TIEP", "CC", "CHI TIẾT LẮP ĐẶT HỌNG TIẾP NƯỚC XE CHỮA CHÁY", HongTiep),
            Mot("EXIT_CUA", "DEN", "CHI TIẾT LẮP ĐẶT ĐÈN EXIT TRÊN CỬA", ExitCua), Mot("EXIT_TRAN", "DEN", "CHI TIẾT LẮP ĐẶT ĐÈN EXIT CHỈ HƯỚNG TREO TRẦN", ExitTran), Mot("SU_CO", "DEN", "CHI TIẾT LẮP ĐẶT ĐÈN CHIẾU SÁNG SỰ CỐ", SuCo) };
        static HinhMot Mot(string ma, string he, string ten, Action<ButCt, SoCt> ve) { HinhMot h = new HinhMot(); h.Ma = ma; h.He = he; h.Ten = ten; h.Ve = ve; return h; }

        // ---------- đồ vật ----------
        const double OD50 = 60, OD32 = 42, OD100 = 114; // đường kính ngoài ống thép (mm), chỉ để dựng hình
        /// Đầu cắt của ống tròn: nét lượn chữ S, ngang (ống đứng) hoặc đứng (ống ngang).
        static void CatOng(ButCt b, double x, double y, double d, bool ongDung)
        {
            if (ongDung) { b.Net(TB, x - d / 2, y, x, y, x + d / 2, y).Dinh[0][2] = 0.5; b.H.Net[b.H.Net.Count - 1].Dinh[1][2] = -0.5; }
            else { b.Net(TB, x, y - d / 2, x, y, x, y + d / 2).Dinh[0][2] = 0.5; b.H.Net[b.H.Net.Count - 1].Dinh[1][2] = -0.5; }
        }
        /// Cặp mặt bích trên ống đứng tại (x, y).
        static void Bich(ButCt b, double x, double y, double d) { foreach (int k in new[] { -1, 1 }) b.Hop(TB, x - d * 0.95, y + (k > 0 ? 3 : -19), x + d * 0.95, y + (k > 0 ? 19 : -3)); foreach (int k in new[] { -1, 1 }) b.Hop(PK, x + k * d * 0.75 - 7, y - 28, x + k * d * 0.75 + 7, y + 28); }
        static void Lang(ButCt b, double x, double y, double h) { b.Kin(TB, x - h * 0.14, y, x + h * 0.14, y, x + h * 0.14, y + h * 0.1, x - h * 0.14, y + h * 0.1); b.Kin(TB, x - h * 0.1, y + h * 0.1, x + h * 0.1, y + h * 0.1, x + h * 0.045, y + h * 0.85, x - h * 0.045, y + h * 0.85); b.Hop(TB, x - h * 0.06, y + h * 0.85, x + h * 0.06, y + h); b.Net(TB, x - h * 0.08, y + h * 0.35, x + h * 0.08, y + h * 0.35); }
        static void CuonVoi(ButCt b, double x, double y, double r) { for (int i = 0; i < 7; i++) b.Tron(TB, x, y, r * (1 - i * 0.11)); b.Tron(TB, x, y, r * 0.14); }

        static void TuCc(ButCt b, SoCt so)
        {
            double[] co = so.Day(so.Cuon == 2 ? "ct_tu_cc2" : "ct_tu_cc1"); double w = co[0] * 1000, h = co[1] * 1000, d = co[2] * 1000, hong = so.Cao("hong") * 1000, sai = so.Day("ct_hong_cao")[1], s = 1 / (so.Cuon == 2 ? 25.0 : 18.0);
            double dinh = hong + 150, day = dinh - h, tren = dinh + 9 / s; // miệng họng cách đỉnh tủ 150
            double x1 = so.Cuon == 2 ? 29 : 27, x2 = so.Cuon == 2 ? 66 : 62, x3 = so.Cuon == 2 ? 99.5 : 93;
            b.Dat(0, SAN, s); b.San(5 / s, 110 / s, -3.5 / s, 0);
            // mặt ngoài: cửa kính
            b.Dat(x1, SAN, s); double a = w / 2; b.Hop(TB, -a, day, a, dinh); b.Hop(TB, -a + 20, day + 20, a - 20, dinh - 20); b.Hop(TB, -a + 70, day + 70, a - 70, dinh - 70); b.Hop(TB, -a + 30, day + h / 2 - 35, -a + 52, day + h / 2 + 35);
            foreach (double y in new[] { day + h * 0.2, day + h * 0.8 }) b.Hop(TB, a - 12, y - 25, a, y + 25); b.Net(GACHK, -a + 110, day + h * 0.28, -a + 190, day + h * 0.4); b.Net(GACHK, -a + 130, day + h * 0.26, -a + 220, day + h * 0.395); b.ChuGiay(b.X(0), b.Y(day + h * 0.62), "TỦ PCCC", 2, 0);
            b.KtNgang(b.Y(dinh) + 4.5, -a, a, dinh, null); b.KtDung(x1 - a * s - 9.5, day, dinh, -a, null); b.KtDung(x1 - a * s - 9.5, 0, day, -a, null);
            // mặt trong: van góc, cuộn vòi, lăng; trục đứng cấp từ trên xuống bên phải
            b.Dat(x2, SAN, s); b.Hop(TB, -a, day, a, dinh); b.Hop(TB, -a + 20, day + 20, a - 20, dinh - 20); double xo = a + 90, xv = a - 120;
            b.Ong(TB, OD50, xo, tren, xo, hong, xv + 35, hong); CatOng(b, xo, tren, OD50, true); b.Hop(TB, a - 45, hong - 40, a - 20, hong + 40);
            b.Hop(TB, xv - 32, hong - 38, xv + 35, hong + 38); b.Net(TB, xv, hong + 38, xv, hong + 78); b.Hop(TB, xv - 40, hong + 78, xv + 40, hong + 92); b.Kin(TB, xv - 32, hong - 30, xv - 32, hong + 30, xv - 62, hong + 38, xv - 62, hong - 38); b.Net(TB, xv - 72, hong - 38, xv - 72, hong + 38); b.Net(TB, xv - 62, hong + 38, xv - 72, hong + 38); b.Net(TB, xv - 62, hong - 38, xv - 72, hong - 38);
            double rv = so.Cuon == 2 ? 165 : 115; double xc = -a + 40 + rv, yc = so.Cuon == 2 ? day + h * 0.55 : day + 50 + rv; CuonVoi(b, xc, yc, rv); if (so.Cuon == 2) CuonVoi(b, xc + 2 * rv + 30, yc - 140, rv);
            Lang(b, so.Cuon == 2 ? -a + 110 : a - 62, day + 24, so.Cuon == 2 ? 240 : 230);
            b.KtNgang(b.Y(dinh) + 4.5, -a, a, dinh, null); b.KtDung(x2 + a * s + (so.Cuon == 2 ? 9 : 11.5), 0, hong, xv + 35, ButCt.Mm(hong / 1000) + " ± " + ButCt.Mm(sai)); b.ChuGiay(b.X(xo) + OD50 * s / 2 + 0.5, b.Y(tren) - 3, "DN50", ButCt.C, -1);
            b.So(-a + 2, day + 60, x2 - a * s - 3.6, b.Y(day) - 1, 1); b.So(xv, hong + 90, b.X(xv) + 2.5, b.Y(dinh) + 11, 2); b.So(xc - rv * 0.5, yc + rv * 0.6, x2 - a * s - 3.6, b.Y(yc) + 6, 3); b.So(so.Cuon == 2 ? -a + 110 : a - 62, day + 60, b.X(so.Cuon == 2 ? -a + 110 : a - 62) - 2, b.Y(day) - 5, 4);
            // mặt bên: tủ treo trên tường
            b.Dat(x3, SAN, s); b.Tuong(-5 / s, 0, 0, tren, true); b.Hop(TB, 0, day, d, dinh); b.Net(TB, d - 18, day, d - 18, dinh); foreach (double y in new[] { day + 80, dinh - 80 }) { b.Net(PK, -50, y, 30, y); b.Net(PK, -50, y - 12, -50, y + 12); b.Hop(PK, 20, y - 14, 32, y + 14); }
            b.KtNgang(b.Y(dinh) + 4.5, 0, d, dinh, null); b.So(25, dinh - 80, x3 + 5, b.Y(day) - 5, 5);
            string[] ten = { "VỎ TỦ THÉP SƠN ĐỎ, CỬA KÍNH", "VAN GÓC DN50, KHỚP NỐI", (so.Cuon == 2 ? "HAI CUỘN" : "CUỘN") + " VÒI DN50 DÀI " + ButCt.M(so.So("hn_cuon_dai")) + " m", "LĂNG PHUN DN50", "VÍT NỞ BẮT TỦ VÀO TƯỜNG" };
            double xl = 20; for (int i = 0; i < 5; i++) { double y = (so.Cuon == 2 ? 118 : SAN + 21) - i * 4.2; b.VongSo(xl, y, i + 1); b.ChuGiay(xl + 3, y, ten[i], ButCt.C, -1); }
            b.TenHinh(x1, "MẶT NGOÀI"); b.TenHinh(x2, "MẶT TRONG"); b.TenHinh(x3 + 2, "MẶT BÊN");
            b.CanCu("SỐ CAO ĐO ĐẾN MIỆNG HỌNG: QCVN 10:2025/BCA, ĐIỀU H.2.12.", "CỠ TỦ THEO THIẾT BỊ CHỌN MUA.");
        }
        const string GACHK = ButCt.GACH;

        /// Đầu phun: ren trên ở (x, y); huong 1 = hướng lên, -1 = xuống. Cao toàn bộ 58, tâm phần tử nhạy nhiệt cách ren 32.
        static void DauPhunSpr(ButCt b, double x, double y, int k)
        {
            b.Hop(TB, x - 11, Math.Min(y, y + k * 10), x + 11, Math.Max(y, y + k * 10)); b.Hop(TB, x - 15, Math.Min(y + k * 10, y + k * 16), x + 15, Math.Max(y + k * 10, y + k * 16));
            b.Net(TB, x - 11, y + k * 16, x - 15, y + k * 30, x - 4, y + k * 50); b.Net(TB, x + 11, y + k * 16, x + 15, y + k * 30, x + 4, y + k * 50); b.HopTo(TB, x - 2.6, Math.Min(y + k * 18, y + k * 47), x + 2.6, Math.Max(y + k * 18, y + k * 47));
            b.Hop(TB, x - 6, Math.Min(y + k * 47, y + k * 52), x + 6, Math.Max(y + k * 47, y + k * 52)); b.Hop(TB, x - 22, Math.Min(y + k * 52, y + k * 55), x + 22, Math.Max(y + k * 52, y + k * 55));
        }
        /// Tê ren trên ống ngang tại x, nhánh hướng lên / xuống.
        static void TeRen(ButCt b, double x, double y, double d, int k)
        {
            b.Hop(TB, x - 34, y - d / 2 - 4, x + 34, y + d / 2 + 4); b.Hop(TB, x - 38, y - d / 2 - 7, x - 30, y + d / 2 + 7); b.Hop(TB, x + 30, y - d / 2 - 7, x + 38, y + d / 2 + 7); double a = y + k * (d / 2 + 4); b.Hop(TB, x - 20, Math.Min(a, a + k * 12), x + 20, Math.Max(a, a + k * 12));
        }
        /// Đai treo ống ngang nhìn cạnh: ty từ sàn xuống đai ôm ống.
        static void TyTreo(ButCt b, double x, double yOng, double d, double ySan)
        {
            b.Net(PK, x - 3, yOng + d / 2, x - 3, ySan); b.Net(PK, x + 3, yOng + d / 2, x + 3, ySan); b.Hop(PK, x - 11, yOng - d / 2 - 3, x + 11, yOng + d / 2 + 3); b.Hop(PK, x - 8, yOng + d / 2 + 3, x + 8, yOng + d / 2 + 10); b.Hop(PK, x - 8, ySan - 6, x + 8, ySan); b.Net(PK, x - 3, ySan, x - 5, ySan + 24, x + 5, ySan + 24, x + 3, ySan);
        }
        static void DauPhun(ButCt b, SoCt so)
        {
            double[] tr = so.Day("ct_dp_tran"); double dai1 = so.So("ct_dai_cuoi_25") * 1000, dai2 = so.So("ct_dai_cuoi") * 1000; bool hai = so.Len && so.Xuong; double s = 1 / 5.0;
            if (so.Len)
            {
                double y = hai ? 114 : 88; b.Dat(57, y, s); b.San(-250, 250, 0, 30); double yo = -150; b.Ong(TB, OD32, -250, yo, 120, yo); CatOng(b, -250, yo, OD32, false); b.Hop(TB, 120, yo - 27, 138, yo + 27);
                TeRen(b, 70, yo, OD32, 1); b.Kin(TB, 50, yo + 37, 90, yo + 37, 83, yo + 47, 57, yo + 47); DauPhunSpr(b, 70, yo + 47, 1); TyTreo(b, -150, yo, OD32, 0);
                b.Net(TRUC, 45, yo + 79, 215, yo + 79); b.KtDung(b.X(175), yo + 79, 0, 75, null, 0); ThayChu(b, ButCt.Mm(tr[0]) + " ÷ " + ButCt.Mm(tr[1]), 2.4);
                b.KtNgang(b.Y(yo) - 10, -150, 70, yo - 30, "≤ " + ButCt.Mm(dai1 / 1000) + " (DN25), ≤ " + ButCt.Mm(dai2 / 1000) + " (TRÊN DN25)");
                b.Dan(-235, 5, 12, y - 6, "SÀN, MÁI"); b.Dan(-147, -60, 30, y - 13, "TY REN"); b.Dan(-225, yo + 15, 8.5, b.Y(yo) + 8, "ỐNG NHÁNH"); b.Dan(-161, yo - 20, 11, b.Y(yo) - 8.5, "ĐAI TREO"); b.Dan(55, yo + 92, 58, y - 6, "ĐẦU PHUN"); b.Dan(82, yo + 42, 85, b.Y(yo) + 1.5, "CÔN THU"); b.Dan(88, yo - 22, 80, b.Y(yo) - 9.5, "TÊ REN");
                b.ChuGiay(57, b.Y(yo) - 13.7, "ĐẦU PHUN HƯỚNG LÊN", 2.1, 0);
            }
            if (so.Xuong)
            {
                double y = hai ? 57 : 92; b.Dat(57, y, s); b.San(-250, 250, 0, 30); double yo = -50; b.Ong(TB, OD32, -250, yo, 120, yo); CatOng(b, -250, yo, OD32, false); b.Hop(TB, 120, yo - 27, 138, yo + 27);
                TeRen(b, 70, yo, OD32, -1); b.Ong(TB, 27, 70, yo - 37, 70, yo - 85); b.Kin(TB, 52, yo - 85, 88, yo - 85, 83, yo - 97, 57, yo - 97); double yt = yo - 100; b.TranGia(-250, 52, yt); b.TranGia(88, 250, yt); b.Kin(TB, 42, yt - 3, 98, yt - 3, 90, yt - 9, 50, yt - 9); DauPhunSpr(b, 70, yt + 3, -1); TyTreo(b, -150, yo, OD32, 0);
                b.Net(TRUC, 45, yt - 29, 95, yt - 29);
                b.Dan(-210, 15, 16, y + 8.6, "SÀN BÊ TÔNG"); b.Dan(-225, yo - 15, 13, b.Y(yo) - 9, "ỐNG NHÁNH"); b.Dan(-142, yo - 20, 36, b.Y(yo) - 12.5, "ĐAI TREO"); b.Dan(-225, yt, 13, b.Y(yt) - 7, "TRẦN GIẢ"); b.Dan(95, yt - 6, 82, b.Y(yt) - 8, "NẮP CHỤP"); b.Dan(56, yt - 30, 50, b.Y(yt) - 10.5, "ĐẦU PHUN"); b.Dan(82, yo - 60, 82, b.Y(yo) - 11, "ỐNG DN25, CÔN THU");
                b.ChuGiay(57, b.Y(yt) - 17, "ĐẦU PHUN HƯỚNG XUỐNG QUA TRẦN GIẢ", 2.1, 0);
            }
            b.CanCu("TÂM PHẦN TỬ NHẠY NHIỆT CÁCH TRẦN " + ButCt.Mm(tr[0]) + " ÷ " + ButCt.Mm(tr[1]) + "; TRẦN CÓ PHẦN NHÔ: ≤ " + ButCt.Mm(so.So("ct_dp_nho")) + ".", "TCVN 7336:2021, ĐIỀU 5.2.12, 5.2.14, 5.5.22.");
        }
        /// Thay chữ kích thước vừa vẽ, để nằm ngang bên phải đường kích thước (khoảng đo ngắn hơn chữ).
        static void ThayChu(ButCt b, string chu, double cach) { TinhToan.ChuPhang t = b.H.Chu[b.H.Chu.Count - 1]; t.Chu = chu; t.Goc = 0; t.Can = -1; t.U += 0.6 + ButCt.C / 2 + cach - 1.2; }

        static void TreoOng(ButCt b, SoCt so)
        {
            // a: ty treo dưới sàn bê tông (nhìn đầu ống)
            double s = 1 / 4.2; b.Dat(21, 108, s); b.San(-62, 62, 0, 32); b.Net(PK, -4, 22, -4, -80); b.Net(PK, 4, 22, 4, -80); b.Kin(PK, -4, 0, -8, 24, 8, 24, 4, 0); b.Hop(PK, -11, -7, 11, 0); for (int i = 0; i < 9; i++) b.Net(PK, -4, -12 - i * 7.5, 4, -9 - i * 7.5);
            CumTreo(b, 0, -140, 44); b.Dan(4, -40, 27, 101, "TY REN"); b.Dan(-7, 14, 9, 118.5, "TẮC KÊ ĐẠN"); b.ChuGiay(21, 53.5, "DƯỚI SÀN BÊ TÔNG", ButCt.C, 0);
            b.Dan(30, -172, 29, 62, "ỐNG THÉP"); b.Dan(-48, -135, 3, 84, "CÙM", "TREO");
            // b: kẹp xà gồ
            b.Dat(57, 108, s); double[] z = { -22, 26, -22, 32, 26, 32 }; b.Net(KC, -22, 24, -22, 34, 22, 34, 22, -24, 40, -24, 40, -14); b.Net(KC, -18, 24, -18, 30, 18, 30, 18, -28, 44, -28, 44, -14); b.Net(KC, -70, 36, 70, 36); b.Net(KC, -70, 39, 70, 39);
            b.Net(PK, 50, -14, 50, -36, 8, -36, 8, -18, 18, -18); b.Net(PK, 54, -14, 54, -41, 3, -41, 3, -14, 18, -14); b.Hop(PK, 24, -56, 36, -28); b.Hop(PK, 20, -49, 40, -41); b.Net(PK, 26, -49, 26, -80); b.Net(PK, 34, -49, 34, -80); for (int i = 0; i < 4; i++) b.Net(PK, 26, -58 - i * 6, 34, -55 - i * 6);
            CumTreo(b, 30, -140, 44); b.Dan(-20, 27, 42, 106, "XÀ GỒ"); b.Dan(3, -38, 45, 94, "KẸP", "XÀ GỒ"); b.Dan(-50, 38, 46, 119.5, "MÁI TÔN"); b.ChuGiay(62, 53.5, "DƯỚI XÀ GỒ THÉP", ButCt.C, 0);
            // c: giá thép góc trên tường
            b.Dat(83.5, 78, s); b.Tuong(-26, 0, -70, 130, true); b.Gay(-26, -70, 0, -70); b.Net(KC, 0, 40, 104, 40, 104, 33, 7, 33, 7, -45, 0, -45); b.Net(KC, 7, -38, 90, 33); b.Net(KC, 7, -28, 78, 33);
            b.Tron(TB, 54, 86, 44); b.Tron(TB, 54, 86, 39); b.Net(PK, 4, 24, 4, 86, 104, 86, 104, 24).Dinh[1][2] = -1; b.Net(PK, 10, 24, 10, 86, 98, 86, 98, 24).Dinh[1][2] = -1; foreach (double x in new double[] { 7, 101 }) b.Hop(PK, x - 7, 25, x + 7, 33);
            foreach (double y in new double[] { 12, -30 }) { b.Net(PK, -20, y, 16, y); b.Net(PK, -20, y - 4, -20, y + 4); b.Hop(PK, 7, y - 5, 13, y + 5); }
            b.Dan(85, 118, 102, 112, "ỐNG", "THÉP"); b.Dan(20, 118, 88, 118.5, "CÙM CHỮ U"); b.Dan(60, 18, 99, 72, "THÉP GÓC"); b.Dan(13, -30, 92, 63, "VÍT NỞ"); b.ChuGiay(94, 53.5, "TRÊN TƯỜNG, CỘT", ButCt.C, 0);
            string[][] treo = so.Treo();
            b.Bang(4, 49, new double[] { 33 }.Concat(treo.Select(t => 74.0 / treo.Length)).ToArray(), 5, new[] { new[] { "ỐNG" }.Concat(treo.Select(t => t[0])).ToArray(), new[] { "GIÁ TREO CÁCH NHAU (m)" }.Concat(treo.Select(t => t[1])).ToArray(), new[] { "TY REN" }.Concat(treo.Select(t => t[2])).ToArray() });
            double[] d1 = so.Day("ct_dai_50"), d2 = so.Day("ct_dai"); b.ChuGiay(4, 30, "KHOẢNG CÁCH, CỠ TY TRONG BẢNG LÀ TRỊ SỐ THIẾT KẾ CHỌN.", ButCt.C, -1); b.ChuGiay(4, 26.6, "GIỚI HẠN CỦA TIÊU CHUẨN: ≤ " + ButCt.M(d1[0]) + " m ĐẾN DN50, ≤ " + ButCt.M(d2[0]) + " m TRÊN DN50.", ButCt.C, -1);
            b.ChuGiay(4, 23.2, "GIÁ ĐỠ GẮN THẲNG VÀO KẾT CẤU NHÀ, KHÔNG DÙNG ỐNG ĐỠ BỘ PHẬN KHÁC.", ButCt.C, -1); b.ChuGiay(4, 19.8, "MẶT NGOÀI ỐNG CÁCH TƯỜNG ≥ " + ButCt.Mm(so.So("ct_ong_tuong")) + ".", ButCt.C, -1); b.ChuGiay(4, 16.4, "ỐNG, GIÁ TREO SƠN CHỐNG GỈ; ỐNG SƠN ĐỎ, ĐÁNH SỐ THEO HỆ.", ButCt.C, -1);
            b.CanCu("TCVN 7336:2021, ĐIỀU 5.5.15, 5.5.18, 5.5.19, 5.5.21, 5.5.22.");
        }
        /// Cùm treo giọt nước ôm ống tròn: tâm ống (x, y), bán kính r.
        static void CumTreo(ButCt b, double x, double y, double r)
        {
            b.Tron(TB, x, y, r); b.Tron(TB, x, y, r - 5); b.Net(TRUC, x - r - 12, y, x + r + 12, y); double k = r + 4, c = k * 0.8, n = k * 0.6;
            b.Net(PK, x - 12, y + 56, x - c, y + n, x + c, y + n, x + 12, y + 56).Dinh[1][2] = Math.Tan((Math.PI + 2 * Math.Atan2(n, c)) / 4); b.Net(PK, x - 12, y + 62, x - 12, y + 56); b.Net(PK, x + 12, y + 62, x + 12, y + 56); b.Net(PK, x - 12, y + 62, x + 12, y + 62); b.Hop(PK, x - 9, y + 62, x + 9, y + 69);
        }

        /// Phần chung của hai hình xuyên kết cấu: mặt cắt dọc ống và hình nhìn theo trục ống.
        static void Xuyen(ButCt b, SoCt so, bool san)
        {
            double tho = so.So("ct_ong_long") * 1000, s = san ? 1 / 5.2 : 1 / 5.8, r = OD100 / 2, q = 84, day = san ? 120 : 200, L = san ? 195 : 170; string kc = san ? "bt" : "gach", ten = san ? "SÀN" : "TƯỜNG";
            // mọi nét viết cho ống đứng (trục y), ống ngang thì đổi trục
            b.Dat(san ? 40 : 37, 75, s);
            Func<double[], double[]> t = p => { if (san) return p; double[] k = new double[p.Length]; for (int i = 0; i < p.Length; i += 2) { k[i] = p[i + 1]; k[i + 1] = p[i]; } return k; };
            Action<string, double, double, double, double> hop = (l, x0, y0, x1, y1) => { double[] k = t(new[] { x0, y0, x1, y1 }); b.Hop(l, Math.Min(k[0], k[2]), Math.Min(k[1], k[3]), Math.Max(k[0], k[2]), Math.Max(k[1], k[3])); };
            Action<string, double, double, double, double> gach = (l, x0, y0, x1, y1) => { double[] k = t(new[] { x0, y0, x1, y1 }); b.Gach(l, Math.Min(k[0], k[2]), Math.Min(k[1], k[3]), Math.Max(k[0], k[2]), Math.Max(k[1], k[3])); };
            double m = day / 2, rong = 165;
            foreach (int k in new[] { -1, 1 })
            {
                double a = k * (q + 5), c = k * rong; b.Net(KC, t(new[] { a, -m, c, -m })); b.Net(KC, t(new[] { a, m, c, m })); gach(kc, Math.Min(a, c), -m, Math.Max(a, c), m); double[] g = t(new[] { c, -m, c, m }); b.Gay(g[0], g[1], g[2], g[3]);
                hop(PK, k > 0 ? q : -q - 5, -m - tho, k > 0 ? q + 5 : -q, m + tho); gach("chen", k > 0 ? r : -q, -m - tho, k > 0 ? q : -r, m + tho); b.Net(TB, t(new double[] { k * r, -L, k * r, L })); b.Net(TB, t(new double[] { k * (r - 5), -L, k * (r - 5), L }));
                b.Net(KC, t(new double[] { k * r, k * (m + tho), k * q, k * (m + tho) })); b.Net(KC, t(new double[] { k * r, -k * (m + tho), k * q, -k * (m + tho) }));
            }
            b.Net(TRUC, t(new double[] { 0, -L - 15, 0, L + 15 })); foreach (int k in new[] { -1, 1 }) { double[] c = t(new double[] { 0, k * L }); CatOng(b, c[0], c[1], OD100, san); }
            if (san)
            {
                b.KtDung(4.5, -m, m, -rong, "DÀY SÀN"); b.KtDung(18.5, m, m + tho, -q - 5, null); b.KtDung(18.5, -m - tho, -m, -q - 5, null);
                b.Dan(56, 170, 58, 112, "ỐNG CHỮA CHÁY"); b.Dan(70, 85, 62, 100, "CHÈN VẬT LIỆU CHỐNG CHÁY"); b.Dan(87, -95, 60, 46, "ỐNG LỒNG BẰNG THÉP"); b.Dan(115, -40, 64, 52.5, "SÀN NGĂN CHÁY");
                b.ChuGiay(40, 29.5, "MẶT CẮT", 2.1, 0);
            }
            else
            {
                b.KtNgang(108, -m, m, rong, "DÀY TƯỜNG"); b.KtNgang(41, m, m + tho, -q - 5, null); b.KtNgang(41, -m - tho, -m, -q - 5, null);
                b.Dan(-160, 57, 3, 92, "ỐNG", "CHỮA CHÁY"); b.Dan(125, 70, 56, 97, "CHÈN VẬT LIỆU CHỐNG CHÁY"); b.Dan(140, -87, 65, 50, "ỐNG LỒNG BẰNG THÉP"); b.Dan(-60, 150, 3, 102, "TƯỜNG", "NGĂN CHÁY");
                b.ChuGiay(37, 29.5, "MẶT CẮT", 2.1, 0);
            }
            b.Dat(93.5, 75, 1 / 7.7); double e = 140; b.Net(KC, -e, -e, e, -e, e, e, -e, e, -e, -e); b.Gay(-e, -e, -e, e); b.Gay(e, -e, e, e); b.Tron(PK, 0, 0, q + 5); b.Tron(PK, 0, 0, q); b.Tron(TB, 0, 0, r); b.Tron(TB, 0, 0, r - 5); b.Net(TRUC, -r - 50, 0, r + 50, 0); b.Net(TRUC, 0, -r - 50, 0, r + 50);
            for (int i = 0; i < 36; i++) { double g = i * Math.PI / 18, c = Math.Cos(g), n = Math.Sin(g); b.Net(GACHK, r * c, r * n, q * Math.Cos(g + 0.12), q * Math.Sin(g + 0.12)); b.Net(GACHK, r * c, r * n, q * Math.Cos(g - 0.12), q * Math.Sin(g - 0.12)); }
            b.ChuGiay(93.5, 29.5, san ? "NHÌN TỪ TRÊN" : "NHÌN THẲNG", 2.1, 0);
            b.ChuGiay(4, 23, "CHÈN KÍN SUỐT CHIỀU DÀY " + ten + "; VẬT LIỆU CHÈN BẢO ĐẢM GIỚI HẠN", ButCt.C, -1); b.ChuGiay(4, 19.6, "CHỊU LỬA CỦA " + ten + " NGĂN CHÁY MÀ ỐNG ĐI QUA.", ButCt.C, -1); b.ChuGiay(4, 15, "KHÔNG ĐẶT MỐI NỐI ỐNG TRONG ĐOẠN XUYÊN " + ten + " (ĐỀ XUẤT).", ButCt.C, -1); b.ChuGiay(4, 11.6, "ỐNG LỒNG THÒ MỖI PHÍA " + ButCt.Mm(tho / 1000) + " (ĐỀ XUẤT).", ButCt.C, -1);
            b.CanCu("TCVN 7336:2021, ĐIỀU 5.5.25.");
        }
        static void XuyenSan(ButCt b, SoCt so) { Xuyen(b, so, true); }
        static void XuyenTuong(ButCt b, SoCt so) { Xuyen(b, so, false); }

        static void HongTiep(ButCt b, SoCt so)
        {
            double yt = so.Cao("tiep") * 1000, s = 74 / yt, sai = so.Day("ct_tiep_cao")[1], r = OD100 / 2, van = yt - 520; double[] dn = so.Day("ct_tiep_dn");
            // mặt đứng
            b.Dat(36, SAN + 7, s); b.San(-430, 430, -60, 0, -r, r); Be(b, -200, 200, r);
            b.Ong(TB, OD100, 0, -250, 0, van - 130); b.Net(TB, -r, van + 130, -r, yt - 105); b.Net(TB, r, van + 130, r, yt - 105); CatOng(b, 0, -250, OD100, true); b.Net(TRUC, 0, -270, 0, yt + 170);
            VanMotChieu(b, 0, van); b.Tron(TB, 0, yt, 105 + 20); b.Hop(TB, -r - 20, yt - 125 - 8, r + 20, yt - 112);
            foreach (int k in new[] { -1, 1 }) { b.Tron(TB, k * 62, yt, 46); b.Tron(TB, k * 62, yt, 33); b.TronTo(TB, k * 62, yt, 6); b.Net(TB, k * 62 - 46, yt, k * 62 - 54, yt + 14); b.Net(TB, k * 62 + 46, yt, k * 62 + 54, yt + 14); }
            b.Ong(TB, 30, r, van + 230, 190, van + 230, 190, van + 130); b.Kin(TB, 100, van + 205, 100, van + 255, 150, van + 205, 150, van + 255); b.Net(TB, 125, van + 230, 125, van + 285); b.Net(TB, 105, van + 285, 145, van + 285);
            b.KtDung(9, 0, yt, -125, ButCt.Mm(yt / 1000) + " ± " + ButCt.Mm(sai));
            double top = b.Y(yt + 125); b.Dan(40, yt + 35, 40, top + 6, "HAI CỬA DN" + dn[1].ToString("0") + " CÓ NẮP"); b.Dan(125, van + 285, 47, b.Y(van + 285) + 4, "VAN XẢ DN25"); b.Dan(95, van - 20, 45, b.Y(van) - 4, "VAN MỘT CHIỀU"); b.Dan(r, 250, 42, b.Y(330), "ỐNG TỪ DN" + dn[0].ToString("0")); b.Dan(-120, -150, 12, 14, "BỆ BÊ TÔNG");
            b.Dan(-380, -30, 17, 36, "MẶT SÂN");
            b.ChuGiay(44, 10.2, "MẶT ĐỨNG", 2.1, 0);
            // mặt bên: tựa vào tường ngoài
            b.Dat(91, SAN + 7, s); b.San(-330, 330, -60, 0, -r, r); b.Tuong(-280, -170, 0, yt + 230, true); Be(b, -130, 150, r);
            b.Ong(TB, OD100, 0, -250, 0, van - 130); b.Net(TB, -r, van + 130, -r, yt - 105); b.Net(TB, r, van + 130, r, yt - 105); CatOng(b, 0, -250, OD100, true); VanMotChieu(b, 0, van);
            b.Hop(TB, -r - 20, yt - 133, r + 20, yt - 112); b.Kin(TB, -r - 8, yt - 112, r + 8, yt - 112, r + 8, yt + 70, r - 20, yt + 105, -r + 20, yt + 105, -r - 8, yt + 70); b.Hop(TB, r + 8, yt - 46, r + 60, yt + 46); b.Hop(TB, r + 60, yt - 54, r + 78, yt + 54); b.Net(TB, r + 78, yt - 40, r + 100, yt - 25, r + 100, yt + 25, r + 78, yt + 40);
            b.Hop(PK, -170, 620, -r, 650); b.Hop(PK, -r - 8, 590, r + 8, 680); b.Net(PK, -240, 635, -170, 635); b.Net(PK, -240, 625, -240, 645);
            b.Dan(-225, yt + 200, 84, top + 7, "TƯỜNG NGOÀI NHÀ"); b.Dan(r + 90, yt + 20, 101, top + 1, "KHỚP", "NỐI"); b.Dan(40, 675, 99, b.Y(700), "ĐAI GIỮ"); b.ChuGiay(91, 10.2, "MẶT BÊN", 2.1, 0);
            b.CanCu("ÍT NHẤT HAI KHỚP NỐI. CÓ VAN MỘT CHIỀU, THỂ HIỆN TRẠNG THÁI ĐÓNG, MỞ.", "TCVN 7336:2021, ĐIỀU 5.8.11, 5.8.12; QCVN 10:2025/BCA, ĐIỀU H.2.13.");
        }
        /// Bệ bê tông dưới mặt sân, chừa chỗ ống xuyên.
        static void Be(ButCt b, double x0, double x1, double r) { foreach (double[] k in new[] { new[] { x0, -r }, new[] { r, x1 } }) { double ngoai = k[0] == x0 ? x0 : x1; b.Net(KC, ngoai, 0, ngoai, -190, k[0] == x0 ? -r : r, -190); b.Gach("bt", k[0], -190, k[1], -60); } }
        /// Van một chiều thân cầu hai mặt bích trên ống đứng, tim (x, y), cao 260.
        static void VanMotChieu(ButCt b, double x, double y)
        {
            Bich(b, x, y - 120, OD100); Bich(b, x, y + 120, OD100); b.Tron(TB, x, y, 88); b.Tron(TB, x, y, 60); b.Net(TB, x, y - 50, x, y + 20); b.To(TB, x, y + 52, x - 20, y + 14, x + 20, y + 14);
        }
    }
}
