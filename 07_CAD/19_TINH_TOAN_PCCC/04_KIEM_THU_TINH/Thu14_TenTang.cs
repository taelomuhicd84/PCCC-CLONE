// Thu14_TenTang.cs — phép tính 14, đọc tầng trong tên mặt bằng (TenTang.cs): bảng đáp án ten_mat_bang_14.tsv do người khác lập, và máy sinh tên (đáp án biết trước, hạt cố định).
using System;
using System.Collections.Generic;
using System.IO;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.TangAp;

public class Thu14_TenTang
{
    public static void Chay(ThuKiem k) { Bang(k); May(k); }

    /// T: phải đúng và im lặng. K: đúng hoặc bật sot; cột sot = 1 thì bắt buộc bật.
    static void Bang(ThuKiem k)
    {
        foreach (string d in File.ReadAllLines(Path.Combine(Environment.GetEnvironmentVariable("TKPCCC_TT_DIR"), "04_KIEM_THU_TINH", "ten_mat_bang_14.tsv")))
        {
            string[] c = d.Split('\t'); if (c.Length < 4) continue;
            bool sot; string t = TangTa.TrongTen(c[1], out sot);
            k.Dung("TA5 tên " + c[0] + " \"" + c[1] + "\"", c[0] == "T" ? t == c[2] && !sot : sot || c[3] != "1" && t == c[2], t + (sot ? "*" : "") + " / " + c[2] + " " + c[3]);
        }
    }

    static Random r;
    static string Mot(params string[] s) { return s[r.Next(s.Length)]; }
    static string Gon(SortedSet<int> d)
    {
        List<string> kq = new List<string>(); List<int> a = new List<int>(d);
        for (int i = 0; i < a.Count; i++)
        {
            int j = i; if (a[i] < 0) { kq.Add("B" + -a[i]); continue; }
            while (j + 1 < a.Count && a[j + 1] == a[j] + 1) j++;
            kq.Add(i == j ? "" + a[i] : a[i] + "-" + a[j]); i = j;
        }
        return string.Join(", ", kq.ToArray());
    }
    /// Dãy tầng tăng dần từ dau, viết sau chữ chu ("TẦNG", "LẦU", "HẦM"); am = -1: hầm.
    static string Day(SortedSet<int> d, string chu, int dau, int max, int am)
    {
        int n = dau + r.Next(4); string s = chu + " " + (am > 0 && r.Next(9) == 0 && n < 10 ? "0" : "") + n; bool cachGach = false, ro = true; d.Add(am * n);
        for (int b = r.Next(4); ; b--)
        {
            if (r.Next(2) == 0 && n < max && (am > 0 || ro))
            {
                int c = n + 1 + r.Next(max - n); string noi = Mot("-", " - ", "–", " – ", "~", "÷", " ĐẾN ", "->", " TỚI ", " ĐẾN " + chu + " ", " - " + chu + " ", "- ", " -");
                s += noi + c; cachGach = noi.StartsWith(" ") && !noi.Contains("Đ") && !noi.Contains("TỚI") && !noi.Contains(chu); for (int i = n; i <= c; i++) d.Add(am * i); n = c;
            }
            if (b <= 0 || n + 2 > max) return s;
            n += am < 0 ? 1 : 1 + r.Next(Math.Min(6, max - n)); d.Add(am * n); string va = cachGach ? Mot(", ", " VÀ ", "; ") : Mot(", ", ",", " VÀ ", " & ", "&", "+", " , ", ", " + chu + " ", " VÀ " + chu + " "); s += va + n; cachGach = false; ro = va.Contains(chu); // "HẦM 1, 2-5": 2-5 có thể là tầng nổi, phải nhắc
        }
    }

    static void May(ThuKiem k)
    {
        r = new Random(20261225); List<string> sai = new List<string>(); int im = 0;
        string[] truoc = { "", "", "BÁO CHÁY ", "CHỮA CHÁY ", "TĂNG ÁP ", "HỆ THỐNG TĂNG ÁP HÚT KHÓI ", "M&E ", "M.E.P ", "P.C.C.C ", "KHỐI A ", "KHỐI A - ", "KHỐI 1, 2 - ", "TOÀ S1.02 ", "THÁP B, ", "KHU A - ", "THOÁT NẠN ", "CĂN HỘ ", "ĐÈN SỰ CỐ, ĐÈN EXIT ", "TRUNG TÂM THƯƠNG MẠI ", "TRỤC 1-10 " };
        string[] sau = { "", "", " TL 1/100", " (TỈ LỆ 1:100)", " 1/200", " M&E", " - M/E", " (M.E.P)", " P.C.C.C", " KHỐI A", " - KHỐI A, B", " THÁP A VÀ B", " KHỐI 1 VÀ 2", " KHU B", " TOÀ S1.02", " TRỤC 1-9/A-F", " (TRỤC A-F)", " (+3.600)", " (+3,600)", " (±0,000)", " (CAO ĐỘ +7,2)", " CỐT +7.200", " (+10,80)", " - THƯƠNG MẠI", " (850 M2)", " (S=1.200 M2)", " CAO 3,6M", " - PCCC-12", " (KT.05)", " TA-03", " BÁO CHÁY", " TĂNG ÁP", " - HÚT KHÓI", " - CĂN HỘ A1, A2", " (KT.05) TL 1/50", " PHÒNG CHÁY CHỮA CHÁY", " PHẦN 1", " (PHẦN 2)", " HIỆN TRẠNG", " ĐƠN NGUYÊN 2", " SAU CẢI TẠO" };
        string[] kho = { " (3,60)", " -4,10", " (5-9)", " - 45 CĂN", " - 20 GIƯỜNG", " (12 PHÒNG)", " TRỪ TẦNG 7", " (LẦU 1)", " 2026", " - 12/2026", " - 01", ", B2", " - H1", " ĐIỂN HÌNH", " TƯƠNG TỰ", " (45 CĂN HỘ)", " + 3,4", " - 3,60", " KHỐI A, 40 KHỐI B", " (1/2)", " VÀ TẦNG LÁNH NẠN 40", " - MÁI", " M", " - 3 LÀN XE", " (T3-T40)", " NHÀ 5 TẦNG", " 3,60", " [40-41]", " x 19", " CĂN HỘ", " ĐẦU BÁO CHÁY" };
        string[] nhac = { " (KHÔNG CÓ TẦNG 7)", " KHÔNG GỒM TẦNG 7", " TRỞ LÊN", " (T.41-T.43)", " (T.03-T.43)", " TRỤC A-D, 41 TRỤC E-H", " KHỐI 1, 41 KHỐI 2", ", TẦNG 41-43B", ", TẦNG-41" }; // còn tầng chưa đọc: bắt buộc nhắc
        string[] rieng = { "TẦNG TRỆT", "TẦNG TRỆT", "TẦNG LỬNG", "LỬNG", "TẦNG KỸ THUẬT", "KỸ THUẬT", "SÂN THƯỢNG", "SÂN THƯỢNG", "TẦNG TUM", "TUM", "TẦNG MÁI", "MÁI", "TẦNG ÁP MÁI", "ÁP MÁI", "TẦNG BÁN HẦM", "BÁN HẦM", "TẦNG HẦM", "B1" };
        for (int n = 0; n < 20000; n++)
        {
            SortedSet<int> d = new SortedSet<int>(); string s, dung = null; int kieu = r.Next(11); bool coKho = r.Next(4) == 0, coNhac = !coKho && r.Next(12) == 0;
            if (kieu == 0) { int i = r.Next(rieng.Length / 2) * 2; s = rieng[i]; dung = rieng[i + 1]; }
            else if (kieu <= 2) { s = Day(d, Mot("HẦM", "TẦNG HẦM", "HẦM SỐ", "TẦNG HẦM SỐ"), 1, 6, -1); if (r.Next(2) == 0) s += Mot(", ", " VÀ ") + Day(d, "TẦNG", 1, 30, 1); }
            else if (kieu == 3) { d.Add(-1 - r.Next(4)); s = Mot("TẦNG B", "HẦM B", "TẦNG HẦM B", "TẦNG HẦM B.", "HẦM B-", "TẦNG HẦM H.", "HẦM THỨ ") + -d.Min; }
            else if (kieu == 10) { int x = 1 + r.Next(9), y = x + 1 + r.Next(20); for (int i = x; i <= y; i++) d.Add(i); string t0 = Mot("", "T", "TẦNG "), n0 = Mot("-", " - ", " ĐẾN ", "÷") + t0 + y; s = "TẦNG ĐIỂN HÌNH " + (r.Next(2) == 0 ? "(" + t0 + x + n0 + ")" : Mot("", "TỪ ", "- ") + t0 + x + n0); }
            else s = Day(d, Mot("TẦNG", "TẦNG", "LẦU"), 1, 35, 1);
            if (dung == null) dung = Gon(d);
            string a = Mot(truoc), b = coKho ? Mot(kho) : coNhac ? Mot(nhac) : Mot(sau); if ((b == ", B2" || b == " - H1") && dung[0] == 'B') b = ""; string ten = (r.Next(8) == 0 ? "TA-01 " : "") + "MẶT BẰNG " + a + s + b;
            if (r.Next(5) == 0) ten = ten.Replace(" ", "  ");
            int kc = r.Next(4); if (kc == 0) ten = ten.ToLowerInvariant();
            else if (kc == 1 && !(a.StartsWith("TĂNG ÁP") && s == "MÁI")) ten = ChuVn.BoDau(ten);
            bool sot; string t = TangTa.TrongTen(ten, out sot);
            if (coNhac ? sot : coKho ? t == dung || sot : t == dung && !sot) { if (!sot) im++; } else sai.Add("\"" + ten + "\" ra " + t + (sot ? "*" : "") + ", đúng " + dung);
        }
        k.Dung("TA5 máy sinh 20.000 tên: tên thường gặp đúng và im lặng, tên khó đúng hoặc nhắc", sai.Count == 0, sai.Count + " sai: " + string.Join(" | ", sai.GetRange(0, Math.Min(10, sai.Count)).ToArray()));
        k.Dung("  đa số im lặng", im > 13000, im + "");
        // từ ghép bừa: không sập, chữ trả về ô Tầng đọc lại được y nguyên
        string[] tu = { "TẦNG", "LẦU", "HẦM", "MÁI", "TUM", "LỬNG", "TRỆT", "KỸ THUẬT", "SÂN THƯỢNG", "B1", "T5", "H2", "1", "2", "05", "12A", "20", "3,60", "+3.600", "1/100", "-", ",", "(", ")", "/", ".", "VÀ", "ĐẾN", "KHỐI", "TRỤC", "A", "TƯƠNG TỰ", "ĐIỂN HÌNH", "CĂN", "M2", "...", "TỜ", "2026", "±", ":" };
        string hong = "";
        for (int n = 0; n < 5000 && hong == ""; n++)
        {
            string ten = ""; for (int i = r.Next(1, 9); i > 0; i--) ten += Mot(tu) + Mot(" ", " ", "");
            try { bool sot; string l, t = TangTa.TrongTen(ten, out sot); if (t != "" && !sot && (TangTa.Gon(TangTa.Doc(t, out l)) != t || l != "")) hong = ten + " ra " + t; } catch (Exception ex) { hong = ten + ": " + ex.Message; }
        }
        k.Dung("  5.000 tên ghép bừa: không sập, chữ trả về đọc lại được", hong == "", hong);
    }
}
