// Thu19_DocSoDo.cs — phép tính 19: đổi mã chữ TCVN3, VNI sang Unicode (đủ bảng) và đọc sơ đồ một sợi (DocSoDoDien).
// Sơ đồ mẫu: ca\19_so_do_mau.txt (chữ còn nguyên mã font, đã bỏ tên công trình); các biến thể còn lại dựng bằng SoDo().
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.Dien;

public class Thu19_DocSoDo
{
    public static void Chay(ThuKiem k)
    {
        MaChu(k);
        SoDoMau(k);
        ThietBi(k);
        Cap(k);
        CongSuat(k);
        BoCuc(k);
        ChuThua(k);
        BienThe(k);
        KhongPhaiSoDo(k);
        TenTu(k);
        CongSuatKva(k);
        LoKhongDoc(k);
        NhanLech(k);
        ViTriTen(k);
        DungGiuaChung(k);
    }

    // ------------------------------------------------ mã chữ
    static void MaChu(ThuKiem k)
    {
        // bảng TCVN 5712 VN3 theo thứ tự mã tăng dần, "." = mã không dùng
        string a1 = "ĂÂÊÔƠƯĐăâêôơưđ......àảãáạ.ằẳẵắ.......ặầẩẫấậè.ẻẽéẹềểễếệìỉ...ĩíịò.ỏõóọồổỗốộờởỡớợù.ủũúụừửữứựỳỷỹýỵ";
        int dem = 0; List<string> sai = new List<string>();
        for (int i = 0; i < a1.Length; i++)
        {
            if (a1[i] == '.') continue;
            string ma = ((char)(0xA1 + i)).ToString(), mong = a1[i].ToString(); dem++;
            if (ChuVn.VeUnicode("b" + ma, ".VnTime") != "b" + mong) sai.Add(ma + " " + ChuVn.VeUnicode("b" + ma, ".VnTime"));
            if (ChuVn.VeUnicode("b" + ma, ".VnArialH") != "B" + mong.ToUpperInvariant()) sai.Add(ma + " H");
        }
        // 67 chữ thường có dấu và đ, 7 chữ hoa Ă Â Ê Ô Ơ Ư Đ
        k.Dung("DN-MA TCVN3 đủ 74 mã", dem == 74 && sai.Count == 0, dem + ": " + string.Join(", ", sai.ToArray()));

        // VNI dựng từ quy tắc: chữ gốc + dấu mũ / trăng / thanh, độc lập với bảng trong mã
        string[] goc = { "a", "e", "o", "u", "y", "ơ", "ư" }, vni = { "a", "e", "o", "u", "y", "ô", "ö" }, thanh = { "\u0300", "\u0301", "\u0309", "\u0303", "\u0323" }, dau = { "ø", "ù", "û", "õ", "ï" };
        List<string[]> cap = new List<string[]>();
        for (int i = 0; i < goc.Length; i++)
            for (int j = 0; j < 5; j++) if (!(goc[i] == "y" && j == 4)) cap.Add(new string[] { vni[i] + dau[j], goc[i] + thanh[j] });
        foreach (string g in new string[] { "a", "e", "o" })
        {
            string[] mu = { "à", "á", "å", "ã", "ä" };
            cap.Add(new string[] { g + "â", g + "\u0302" });
            for (int j = 0; j < 5; j++) cap.Add(new string[] { g + mu[j], g + "\u0302" + thanh[j] });
        }
        string[] trang = { "è", "é", "ú", "ü", "ë" };
        cap.Add(new string[] { "aê", "ă" });
        for (int j = 0; j < 5; j++) cap.Add(new string[] { "a" + trang[j], "ă" + thanh[j] });
        foreach (string s in new string[] { "ìì", "íí", "æỉ", "óĩ", "òị", "îỵ", "ôơ", "öư", "ñđ" }) cap.Add(new string[] { s.Substring(0, 1), s.Substring(1) });
        sai.Clear();
        foreach (string[] c in cap)
        {
            string mong = c[1].Normalize(NormalizationForm.FormC);
            if (ChuVn.VeUnicode("b" + c[0], "VNI-Helve-Condense") != "b" + mong) sai.Add(mong);
            if (ChuVn.VeUnicode("B" + c[0].ToUpperInvariant(), "VNI-Times") != "B" + mong.ToUpperInvariant()) sai.Add(mong.ToUpperInvariant());
        }
        k.Dung("DN-MA VNI đủ 67 chữ có dấu và đ, thường và hoa", cap.Select(c => c[1].Normalize(NormalizationForm.FormC)).Distinct().Count() == 67 && sai.Count == 0, cap.Count + ": " + string.Join(", ", sai.ToArray()));

        string[] ca = {
            ".VnArialH|c¸p chèng ch¸y|CÁP CHỐNG CHÁY", "VnArialH|Tñ §IÖN KH¤NG|TỦ ĐIỆN KHÔNG", ".VnArial|Tñ ®iÖn|Tủ điện", "vharial.ttf|0,093 kw|0,093 KW",
            ".VnArialH|TỦ TRUNG TÂM|TỦ TRUNG TÂM", ".VnArialH|BÁO CHÁY|BÁO CHÁY", ".VnArialH|TỦ TRUNG TÂM §IÒU KHIÓN X¶ FOAM 1|TỦ TRUNG TÂM ĐIỀU KHIỂN XẢ FOAM 1",
            "VNI-Helve-Condense|CHUÛ ÑAÀU TÖ|CHỦ ĐẦU TƯ", "VNI-Helve-Condense|TEÂN BAÛN VEÕ|TÊN BẢN VẼ", "VNI-Times|TỦ TRUNG TÂM ÑIEÄN|TỦ TRUNG TÂM ĐIỆN", "vni-helve.shx|T.K SÔ BOÄ|T.K SƠ BỘ",
            "Arial|Tủ điện 2,5mm² ±5%|Tủ điện 2,5mm² ±5%",
            // chữ vốn là Unicode đặt font mã cũ: đổi ra chữ thường giữa từ viết hoa, vần không có trong tiếng Việt thì giữ nguyên; × và Ø cạnh chữ số không phải chữ có dấu
            ".VnArial|PHÒNG KHO|PHÒNG KHO", ".VnArial|KHÔNG|KHÔNG", ".VnArialH|PHÒNG KHO|PHÒNG KHO", "VNI-Times|VÒI|VÒI", "VNI-Times|KHÔNG|KHÔNG", ".VnArial|CXV 2×2,5mm²+E2,5mm²|CXV 2×2,5mm²+E2,5mm²", ".VnArialH|èng Ø60|ỐNG Ø60",
            ".VnArial|b×nh ch÷a ch¸y|bình chữa cháy", ".VnArialH|hót khãi|HÚT KHÓI", ".VnArial|cÊp nguån|cấp nguồn", "VNI-Times|ÑÒA CHÆ|ĐỊA CHỈ", "VNI-Times|NHAØ 2|NHÀ 2", "|TĐ-UT|TĐ-UT", "uv-abc.shx|SƠ ĐỒ|SƠ ĐỒ" };
        foreach (string s in ca) { string[] c = s.Split('|'); k.Chu("DN-MA " + c[0] + " " + c[2], ChuVn.VeUnicode(c[1], c[0]), c[2]); }
        k.Chu("DN-MA null", ChuVn.VeUnicode(null, null), "");
        // đọc được theo cả hai bảng mã mà cả dòng không có ký tự nào làm chứng: đổi theo font và báo
        List<string> ngo = new List<string>();
        foreach (string s in new string[] { ".VnArial|không", ".VnArial|kh«ng", ".VnArial|QuËt hót", ".VnArial|cÊp", ".VnArial|KHO 2", ".VnArial|PHÒNG", "VNI-Times|LÒ", "Arial|không" }) ChuVn.VeUnicode(s.Split('|')[1], s.Split('|')[0], ngo);
        k.Chu("DN-MA chữ không chắc bảng mã", string.Join("|", ngo.ToArray()), "không|LÒ");
    }

    // ------------------------------------------------ dựng dữ liệu
    class Bv
    {
        public List<ChuBv> C = new List<ChuBv>(); public List<NetBv> N = new List<NetBv>();
        public void Chu(string s, double x, double y, double goc, double cao) { ChuBv c = new ChuBv(); c.Chu = s; c.X = x; c.Y = y; c.Goc = goc; c.Cao = cao; c.Dai = s.Length * cao * 0.72; C.Add(c); }
        public void Net(double x1, double y1, double x2, double y2) { NetBv n = new NetBv(); n.X1 = x1; n.Y1 = y1; n.X2 = x2; n.Y2 = y2; N.Add(n); }
        /// Quay góc g (độ), phóng tl lần, dời.
        public Bv Doi(double g, double tl, double dx, double dy)
        {
            double c = Math.Cos(g * Math.PI / 180), s = Math.Sin(g * Math.PI / 180); Bv b = new Bv();
            foreach (ChuBv t in C) { ChuBv m = new ChuBv(); m.Chu = t.Chu; m.X = tl * (t.X * c - t.Y * s) + dx; m.Y = tl * (t.X * s + t.Y * c) + dy; m.Goc = (t.Goc + g + 360) % 360; m.Cao = t.Cao * tl; m.Dai = t.Dai * tl; b.C.Add(m); }
            foreach (NetBv n in N) b.Net(tl * (n.X1 * c - n.Y1 * s) + dx, tl * (n.X1 * s + n.Y1 * c) + dy, tl * (n.X2 * c - n.Y2 * s) + dx, tl * (n.X2 * s + n.Y2 * c) + dy);
            return b;
        }
        public Bv Tron(int hat) { Random r = new Random(hat); Bv b = new Bv(); b.C = C.OrderBy(x => r.Next()).ToList(); b.N = N.OrderBy(x => r.Next()).ToList(); return b; }
        public Bv Cong(Bv k) { Bv b = new Bv(); b.C = C.Concat(k.C).ToList(); b.N = N.Concat(k.N).ToList(); return b; }
        public KqDocSoDo Doc() { return DocSoDoDien.Doc(C, N); }
    }

    /// Một tủ, cao chữ 2,5: dây vào (nguồn ghi ở đầu dây), thanh cái, các lộ bước 25. lo[i] = "thiết bị(các dòng cách bởi ;)|cáp|tên(;)|công suất". ngang: nhánh chạy sang phải mà chữ vẫn nằm ngang.
    static Bv SoDo(string tu, string nguon, string tbVao, string capVao, string[] lo, bool ngang)
    {
        Bv b = new Bv(); double x2 = 25 * (lo.Length - 1), buoc = 25;
        Action<double, double, double, double> net = (a, c, d, e) => { if (ngang) b.Net(-c, -a, -e, -d); else b.Net(a, c, d, e); };
        net(-5, 0, x2 + 5, 0);
        if (nguon.Length > 0) { net(x2 / 2, 0, x2 / 2, 20); net(x2 / 2, 27, x2 / 2, 60); }
        if (ngang) { b.Chu(tu, 0, 9, 0, 2.5); b.Chu(nguon, -70, -x2 / 2, 0, 2.5); b.Chu(tbVao, -23, -x2 / 2 + 4, 0, 2.5); b.Chu(capVao, -45, -x2 / 2 - 3, 0, 2.5); }
        else { b.Chu(tu, -5, 5, 0, 2.5); b.Chu(nguon, x2 / 2, 64, 0, 2.5); Xep(b, tbVao, x2 / 2 + 8, 25); b.Chu(capVao, x2 / 2 - 2, 45, 90, 2.5); }
        for (int i = 0; i < lo.Length; i++)
        {
            string[] p = lo[i].Split('|'); double x = i * buoc;
            net(x, 0, x, -7); net(x, -14, x, -70);
            if (ngang) { double y = -x; b.Chu(p[0].Replace(';', ' '), 20, y + 3, 0, 2.5); b.Chu(p[1], 50, y + 3, 0, 2.5); Xep(b, p[2], 90, y + 2 * (p[2].Split(';').Length - 1)); b.Chu(p[3], 125, y, 0, 2.5); }
            else { Xep(b, p[0], x + 8, -6); b.Chu(p[1], x + 2, -45, 90, 2.5); Xep(b, p[2], x, -76); b.Chu(p[3], x, -98, 0, 2.5); }
        }
        b.C.RemoveAll(c => c.Chu.Length == 0);
        return b;
    }
    static void Xep(Bv b, string dong, double x, double y) { foreach (string s in dong.Split(';')) { b.Chu(s, x, y, 0, 2.5); y -= 4; } }

    static readonly string[] BA = { "MCB;2P;10A;16kA|Cu/XLPE/PVC-FR (2Cx2,5mm2)+E-2,5mm2|TTBC;TỦ TRUNG TÂM;BÁO CHÁY|0,093 kW", "MCB;2P;16A;16kA|Cu/XLPE/PVC-FR (2Cx4mm2)+E-4mm2|QH1;QUẠT HÚT KHÓI|1,5 kW",
        "MCCB;3P;100AF/75AT;36kA|Cu/XLPE/PVC-FR 4x25+E16|BƠM CHỮA CHÁY|22 kW" };

    /// Lộ viết gọn để so: "TU>DEN P TB CUC AF/AT ICU LOI SOIxS N PE VT", ô trống in "-".
    static string Gon(LoDien l)
    {
        Func<string, string> o = m => l[m].Length == 0 ? "-" : l[m];
        return o("TU") + ">" + o("DEN") + " " + o("P") + " " + o("TB") + " " + o("CUC") + "P " + o("AF") + "/" + o("AT") + " " + o("ICU") + " " + o("LOI") + " " + o("SOI") + "x" + o("S") + " " + o("N") + " " + o("PE") + " " + o("VT");
    }
    static string Het(KqDocSoDo q) { return string.Join("\n", q.Lo.Select(l => Gon(l)).ToArray()); }
    static string Xep(KqDocSoDo q) { return string.Join("\n", q.Lo.Select(l => Gon(l)).OrderBy(s => s, StringComparer.Ordinal).ToArray()); }

    // ------------------------------------------------ sơ đồ mẫu
    static readonly string[] MAU = { "TBA>TD-UT - MCB 2P -/16 16 2C -x4 4 4 CUOI", "TBA>TỦ ĐIỆN KHÔNG ƯU TIÊN CỦA NHÀ XƯỞNG - ACB 3P -/1600 85 - -x- - - -", "TỦ ĐIỆN KHÔNG ƯU TIÊN CỦA NHÀ XƯỞNG>ĐÈN CHIẾU SÁNG SỰ CỐ 0,24 - -P -/- - - -x- - - -",
        "TD-UT>TTBC 0,093 MCB 2P -/10 16 2C -x2,5 2,5 2,5 -", "TD-UT>TTDKXF1 0,062 MCB 2P -/10 16 2C -x2,5 2,5 2,5 -", "TD-UT>TTDKXF2 0,066 MCB 2P -/10 16 2C -x2,5 2,5 2,5 -", "TD-UT>TTDKXF3 0,063 MCB 2P -/10 16 2C -x2,5 2,5 2,5 -",
        "TD-UT>TTDKXF4 0,062 MCB 2P -/10 16 2C -x2,5 2,5 2,5 -", "TD-UT>TGDKV 0,11 MCB 2P -/10 16 2C -x2,5 2,5 2,5 -", "TD-UT>EX 0,051 MCB 2P -/10 16 2C -x1,5 1,5 0 -" };

    static Bv DocMau() { return DocTep("19_so_do_mau.txt"); }
    static Bv DocTep(string ten)
    {
        Bv b = new Bv(); Func<string, double> d = s => double.Parse(s, CultureInfo.InvariantCulture);
        foreach (string s in File.ReadAllLines(Path.Combine(TimDuLieu.ThuMucGoc(), "04_KIEM_THU_TINH", "ca", ten), Encoding.UTF8))
        {
            string[] t = s.Split('\t');
            if (t[0] == "N") b.Net(d(t[1]), d(t[2]), d(t[3]), d(t[4]));
            else if (t[0] == "C") { ChuBv c = new ChuBv(); c.X = d(t[1]); c.Y = d(t[2]); c.Cao = d(t[3]); c.Goc = d(t[4]); c.Dai = d(t[5]); c.Chu = ChuVn.VeUnicode(t[7], t[6]); b.C.Add(c); }
        }
        return b;
    }

    static void SoDoMau(ThuKiem k)
    {
        Bv m = DocMau(); KqDocSoDo q = m.Doc(); string mong = string.Join("\n", MAU), mongXep = string.Join("\n", MAU.OrderBy(s => s, StringComparer.Ordinal).ToArray());
        k.Chu("DN-MAU mười lộ", Het(q), mong);
        k.So("DN-MAU máy biến áp 2500 kVA", q.SBa, 2500, 0);
        k.Dung("DN-MAU TĐ-BCH chỉ lưu ý", q.LuuY.Count == 1 && q.LuuY[0].Contains("TĐ-BCH"), string.Join(" / ", q.LuuY.ToArray()));
        LoDien x = q.Lo.First(l => l["DEN"] == "TTDKXF1");
        k.Chu("DN-MAU tên nhiều dòng, trộn bảng mã", x["TEN"], "TỦ TRUNG TÂM ĐIỀU KHIỂN XẢ FOAM 1");
        k.Chu("DN-MAU loại cáp", x["CAP"], "CU/CXV-FR");
        k.Chu("DN-MAU phóng to 100 lần, dời xa", Het(m.Doi(0, 100, 5e6, -3e6).Doc()), mong);
        k.Chu("DN-MAU thu nhỏ 1000 lần (bản vẽ theo mét)", Het(m.Doi(0, 0.001, 0, 0).Doc()), mong);
        k.Chu("DN-MAU xáo trộn thứ tự chữ, nét", Het(m.Tron(7).Doc()), mong);
        foreach (int g in new int[] { 90, 180, 270 }) k.Chu("DN-MAU cả tờ xoay " + g + "°", Xep(m.Doi(g, 1, 0, 0).Doc()), mongXep);
    }

    // ------------------------------------------------ chữ thiết bị, cáp, công suất
    static LoDien MotLo(string tb, string cap, string p) { KqDocSoDo q = SoDo("TĐ-1", "", "", "", new string[] { tb + "|" + cap + "|TTBC;TỦ BÁO CHÁY|" + p }, false).Doc(); return q.Lo.Count == 1 ? q.Lo[0] : new LoDien(); }

    static void ThietBi(ThuKiem k)
    {
        string[] ca = { "MCB 2P-10A-16kA|MCB 2 - 10 16", "MCCB 3P 100AF/75AT 36kA|MCCB 3 100 75 36", "MCCB;3P;100AF/75AT;36kA|MCCB 3 100 75 36", "MCCB 3P 75AT/100AF|MCCB 3 100 75 -", "MCCB 4P-100/75A-25kA|MCCB 4 100 75 25",
            "RCBO 1P+N C16 30mA 6kA|MCB 2 - 16 6", "MCB-1P-6A-4,5KA|MCB 1 - 6 4,5", "MCB 3P 0.5A 6 kA|MCB 3 - 0,5 6", "2P;MCB;20A|MCB 2 - 20 -", "ACB 3P 1600A;Icu = 85kA|ACB 3 - 1600 85", "CB 2P 16A|- 2 - 16 -",
            "MCB 2P,C16,6kA|MCB 2 - 16 6", "MCB 2P,16A,6kA|MCB 2 - 16 6", "MCCB 3P AF250 AT200 36kA|MCCB 3 250 200 36", "MCCB 3P AF250/AT200 36kA|MCCB 3 250 200 36", "MCCB 3P 100AF 75AT 36kA|MCCB 3 100 75 36", "MCCB 3P 100 AF 75 AT|MCCB 3 100 75 -",
            "ACB 3P 1.600A 65kA|ACB 3 - 1600 65", "ACB 3P 2.500AF/2.000AT 65kA|ACB 3 2500 2000 65", "ATM 3P 200A 36kA|- 3 - 200 36", "MCB 2P 10A 4,5kA|MCB 2 - 10 4,5",
            "MCCB 3P 100A 36kA CÓ CUỘN CẮT TỪ XA|MCCB 3 - 100 36", "ACB 3P 1600A 85kA CÓ CUỘN CẮT TỪ XA|ACB 3 - 1600 85", "MCCB 3P 100A 36kA SCHNEIDER HOẶC TƯƠNG ĐƯƠNG|MCCB 3 - 100 36",
            // tiêu đề AF/AT đứng chung cho hai số
            "MCCB 3P AF/AT 250/200A 36kA|MCCB 3 250 200 36", "MCCB AF/AT=250/200A 3P 36kA|MCCB 3 250 200 36", "MCCB AT/AF 75/100A 3P 36kA|MCCB 3 100 75 36", "MCCB 3P AF/AT: 250/200 36kA|MCCB 3 250 200 36", "MCCB 3P 250/200A (AF/AT) 36kA|MCCB 3 250 200 36",
            "ACB 3P AF/AT 1.600/1.250 65kA|ACB 3 1600 1250 65", "MCCB 3P 250AF/AT200 36kA|MCCB 3 250 200 36",
            // dấu phẩy sau B, C, D: số thập phân, trừ khi trước nó là một dòng định mức
            "MCB 2P C1,6A 6kA|MCB 2 - 1,6 6", "MCB 1P 20A C 4,5kA|MCB 1 - 20 4,5", "MCB 1P 20A CURVE C 4,5kA|MCB 1 - 20 4,5", "MCB 2P C16,4,5kA|MCB 2 - 16 4,5" };
        foreach (string s in ca)
        {
            string[] c = s.Split('|'); LoDien l = MotLo(c[0], "4x4", "1 kW");
            k.Chu("DN-TB " + c[0], string.Join(" ", new string[] { "TB", "CUC", "AF", "AT", "ICU" }.Select(m => l[m].Length == 0 ? "-" : l[m]).ToArray()), c[1]);
        }
    }

    static void Cap(ThuKiem k)
    {
        // cáp | SOI LOI S N PE
        string[] ca = { "(2CX2,5MM2)+e-2,5mm2|- 2C 2,5 2,5 2,5", "4x16+E16|- 4C 16 16 16", "3x(1Cx50)+N25+E25|- 1C 50 25 25", "3(1Cx50)+N25+E25|- 1C 50 25 25", "2x(2.5mm2)|- 2C 2,5 2,5 0", "2x(2,5mm2)|- 2C 2,5 2,5 0",
            "2x(4x95mm2)|2 4C 95 95 0", "Cu/XLPE/PVC 2x(4Cx95)+E95|2 4C 95 95 95", "2x4Cx95+PE50|2 4C 95 95 50", "Cu/XLPE/PVC 3x25+1x16+E16|- 3C 25 16 16", "4x35+1x16|- 4C 35 35 16", "4x(1Cx240)+E120|- 1C 240 240 120",
            "2x[3x(1Cx240)]+N120+E120|2 1C 240 120 120", "Cu/PVC 2x1Cx2.5+E1x2.5|- 1C 2,5 2,5 2,5", "3Cx25mm2 + 1Cx16mm2 (E)|- 3C 25 0 16", "5x6|- 4C 6 6 6", "3G2,5|- 2C 2,5 2,5 2,5", "Cu/XLPE/PVC-FR 4C-16mm² + E-16mm²|- 4C 16 16 16", "4*10+E10|- 4C 10 10 10",
            "Cu/XLPE/PVC-2Cx2,5mm2 + Cu/PVC-1Cx1,5mm2(E)|- 2C 2,5 2,5 1,5", "Cu/XLPE/PVC-2Cx2,5mm2 + Cu/PVC-1Cx2,5mm2(E)|- 2C 2,5 2,5 2,5", "CXV 2x4mm2 + CV-1x2,5mm2 (PE)|- 2C 4 4 2,5", "4C-16 E-16|- 4C 16 16 16", "4x1Cx95mm2+1x1Cx50mm2(E)|- 1C 95 95 50",
            "CXV 3x120+70+E70|- 3C 120 70 70", "Cu/XLPE/PVC 4Cx95mm2 + Cu/PVC 1Cx50mm2|- 4C 95 95 50", "2 sợi CXV 4x95+E50|2 4C 95 95 50", "2x4x(1Cx95)+E95|2 1C 95 95 95", "Cáp 2x2.5|- 2C 2,5 2,5 0",
            // dây N, PE trong ngoặc có hệ số; số cáp đứng trước loại cáp
            "Cu/XLPE/PVC 4x(1Cx95mm2)+1x(1Cx50mm2)E|- 1C 95 95 50", "Cu/XLPE/PVC 3x(1Cx95)+1x(1Cx50)N+1x(1Cx50)E|- 1C 95 50 50", "2x(4Cx185)+2x(1Cx95)E|2 4C 185 185 95", "2xCu/XLPE/PVC 4x95+E50|2 4C 95 95 50", "2x CXV 4x95+E50|2 4C 95 95 50",
            // ống luồn, dây PE, cấp điện áp viết liền với cỡ dây hoặc loại cáp
            "Cu/XLPE/PVC 2x2.5mm2/PVC D20|- 2C 2,5 2,5 0", "Cu/XLPE/PVC 2x2.5mm2-PVC D20|- 2C 2,5 2,5 0", "Cu/XLPE/PVC 2x2.5/PVC D20|- 2C 2,5 2,5 0", "CV 2x1,5mm2/PVC D16|- 2C 1,5 1,5 0", "Cu/PVC 2x1,5mm2+E1,5mm2/PVC D20|- 2C 1,5 1,5 1,5", "Cu/PVC 2x1.5mm2+E1.5mm2/PVC D20|- 2C 1,5 1,5 1,5",
            "0,6/1kV-Cu/XLPE/PVC 4x16+E16|- 4C 16 16 16", "Cu/XLPE/PVC 4x16 + Cu/PVC-E16|- 4C 16 16 16", "Cu/XLPE/PVC 3x50+N25 + Cu/PVC-E25|- 3C 50 25 25", "Cu/XLPE/PVC 4x16mm2 + Cu/PVC/E 16mm2|- 4C 16 16 16", "Cu/XLPE/PE 2x2.5mm2|- 2C 2,5 2,5 0", "CÁP CHỐNG CHÁY FR 2x1C/1.5mm2|- 1C 1,5 1,5 0",
            // số đứng trước loại cáp một lõi là số dây L, N, không phải cáp song song
            "2xCu/PVC 1x2.5mm2+E2.5mm2|- 1C 2,5 2,5 2,5", "4xCu/XLPE/PVC 1x35|- 1C 35 35 0", "2xCu/PVC 1x(1Cx2.5)|- 1C 2,5 2,5 0", "2 sợi CV 1x2.5|- 1C 2,5 2,5 0", "3xCu/XLPE/PVC 1x50+1x25|- 1C 50 25 0", "2xCu/XLPE/PVC 3x(1Cx50)|2 1C 50 0 0", "2C-2.5mm2 CU/PVC/PVC + 1C-2.5mm2 CU/PVC (E)|- 2C 2,5 2,5 2,5", "4C50+1C25E|- 4C 50 50 25" };
        foreach (string s in ca)
        {
            string[] c = s.Split('|'); LoDien l = MotLo("MCCB 3P 100A", c[0], "1 kW");
            k.Chu("DN-CAP " + c[0], string.Join(" ", new string[] { "SOI", "LOI", "S", "N", "PE" }.Select(m => l[m].Length == 0 ? "-" : l[m]).ToArray()), c[1]);
        }
        // không đọc được, hoặc mới đọc được một phần: phải báo; ống, máng, cấp điện áp thì không báo
        foreach (string s in new string[] { "3Cx70+1Cx35+1Cx35", "3 LÕI x 2,5mm2", "2 RUỘT 2,5mm2", "Cu/XLPE/PVC 3 LÕI x 2,5mm2", "Cu/XLPE/PVC 3Cx70mm2+1Cx35mm2+1Cx35mm2", "Cu/PVC 2x1C", "4x(4Cx185)+2x(1Cx95)E" })
        {
            List<string> luuY = SoDo("TĐ-1", "", "", "", new string[] { "MCCB 3P 100A|" + s + "|TTBC|1 kW" }, false).Doc().LuuY;
            k.Dung("DN-CAP đọc không hết có lưu ý: " + s, luuY.Any(t => t.Contains(s)), string.Join(" / ", luuY.ToArray()));
        }
        foreach (string s in new string[] { "Cu/XLPE/PVC 4x16+E16 MÁNG 200x100", "Cu/XLPE/PVC 0,6/1kV 4x16+E16", "Cu/XLPE/PVC 2x2.5mm2/PVC D20", "2C-2.5mm2 CU/PVC/PVC + 1C-2.5mm2 CU/PVC (E)", "4C-95SQMM XLPE/PVC + 1C-50SQMM E", "4C-6mm2+1C-4mm2 E" })
        {
            List<string> luuY = SoDo("TĐ-1", "", "", "", new string[] { "MCCB 3P 100A|" + s + "|TTBC|1 kW" }, false).Doc().LuuY;
            k.Dung("DN-CAP đọc đủ thì không báo: " + s, luuY.Count == 0, string.Join(" / ", luuY.ToArray()));
        }
        foreach (string s in new string[] { "0,6/1kV-Cu/XLPE/PVC 4x16+E16|Cu/XLPE/PVC", "Cu/XLPE/PVC-FR 2x2.5mm2/PVC D20|Cu/XLPE/PVC-FR" }) k.Chu("DN-CAP loại cáp " + s.Split('|')[0], MotLo("MCCB 3P 100A", s.Split('|')[0], "1 kW")["CAP"], s.Split('|')[1]);
        LoDien x = MotLo("MCB 2P 10A", "Cu/Mica/XLPE/FR-PVC 2x1.5mm2 L=35,5m", "1 kW");
        k.Chu("DN-CAP loại cáp giữ nguyên chữ, chiều dài", x["CAP"] + "|" + x["S"] + "|" + x["L"], "Cu/Mica/XLPE/FR-PVC|1,5|35,5");
        x = MotLo("MCB 2P 10A", "3Cx2,5mm2", "1 kW");
        k.Chu("DN-CAP thiết bị 2 cực, cáp 3 lõi ⇒ 2 lõi + PE", x["LOI"] + " " + x["N"] + " " + x["PE"], "2C 2,5 2,5");
        x = MotLo("MCB 2P 10A", "3x(1Cx2,5)", "1 kW");
        k.Chu("DN-CAP thiết bị 2 cực, ba cáp một lõi ⇒ pha, trung tính, PE", x["LOI"] + " " + x["N"] + " " + x["PE"], "1C 2,5 2,5");
        k.Dung("DN-CAP 8 cáp song song có lưu ý", SoDo("TĐ-1", "", "", "", new string[] { "MCCB 3P 1000A|8x(4x95mm2)|TTBC|1 kW" }, false).Doc().LuuY.Any(s => s.Contains("8x(4x95mm2)")));
        foreach (string s in new string[] { "AXV 4x95mm2+E50mm2|AXV", "LV-ABC 4x95mm2|LV-ABC", "AV 4x95mm2|AV", "CÁP NHÔM 4x95mm2|NHÔM", "Al/XLPE/PVC 4x95|Al/XLPE/PVC", "AXLPE/PVC 4x95mm2|AXLPE/PVC", "ALU/XLPE 4x95|ALU/XLPE", "ALUMINIUM 4x95mm2|ALUMINIUM", "CXV/FR NHOM A 4x95mm2|CXV/FR", "NHOM A CXV/FR 4x95mm2|CXV/FR", "2xCu/XLPE/PVC 4x95|Cu/XLPE/PVC" })
            k.Chu("DN-CAP tên loại cáp " + s.Split('|')[0], MotLo("MCCB 3P 200A", s.Split('|')[0], "1 kW")["CAP"], s.Split('|')[1]);
        Bv b = SoDo("TĐ-1", "", "", "", new string[] { "MCB 2P 10A|Cu/XLPE/PVC 2x2,5+E2,5|TTBC|1 kW" }, false); b.Chu("CÁP CHỐNG CHÁY", -2, -45, 90, 2.5);
        k.Chu("DN-CAP dòng 'cáp chống cháy' rời ⇒ vào loại cáp", b.Doc().Lo[0]["CAP"], "Cu/XLPE/PVC chống cháy");
    }

    static void CongSuat(ThuKiem k)
    {
        string[] ca = { "0,093 kW|0,093", "0.093kw|0,093", "Pđ = 37 kW|37", "(15kW)|15", "51W|0,051", "2x18W|0,036", "7.5 KW|7,5", "1.125 kW|1,125", "P: 110kW|110",
            "120x3W|0,36", "100x18W|1,8", "2×22kW|44", "2*22kW|44", "22kW x 2|44", "(2x22)kW|44", "2X22 kW|44", "1 500W|1,5", "P = 1 500 W|1,5", "22kW x 380V|22",
            "1,200W|1,2", "1.200W|1,2", "2x1,500W|3", "1,5W|0,0015", "1,200 kW|1,2" };
        foreach (string s in ca) { string[] c = s.Split('|'); k.Chu("DN-P " + c[0], MotLo("MCB 2P 10A", "2x2,5", c[0])["P"], c[1]); }
        foreach (string s in new string[] { "3x(2x18W)", "22+15kW" }) k.Dung("DN-P " + s + " còn số chưa dùng: có lưu ý", SoDo("TĐ-1", "", "", "", new string[] { "MCB 2P 10A|2x2,5|TTBC|" + s }, false).Doc().LuuY.Any(x => x.Contains(s)));
        k.Dung("DN-P 1.125 kW có lưu ý", SoDo("TĐ-1", "", "", "", new string[] { "MCB 2P 10A|2x2,5|TTBC|1.125 kW" }, false).Doc().LuuY.Any(s => s.Contains("1.125")));
        foreach (string s in new string[] { "1,200W", "1.200W" }) k.Dung("DN-P " + s + " có lưu ý", SoDo("TĐ-1", "", "", "", new string[] { "MCB 2P 10A|2x2,5|TTBC|" + s }, false).Doc().LuuY.Any(x => x.Contains(s) && x.Contains("nghìn")));
        LoDien l = SoDo("TĐ-1", "", "", "", new string[] { "MCB 2P 10A|2x2,5|ĐÈN EXIT 1,200W|" }, false).Doc().Lo[0];
        k.Chu("DN-P công suất W có dấu nghìn chung dòng với tên", l["DEN"] + "|" + l["P"], "ĐÈN EXIT|1,2");
        l = SoDo("TĐ-1", "", "", "", new string[] { "MCB 2P 10A|2x2,5|BƠM BÙ ÁP 1,5kW|" }, false).Doc().Lo[0];
        k.Chu("DN-P tên và công suất chung một dòng", l["DEN"] + "|" + l["P"], "BƠM BÙ ÁP|1,5");
        l = SoDo("TĐ-1", "", "", "", new string[] { "MCB 2P 10A|2x2,5|TTBC: TỦ TRUNG TÂM BÁO CHÁY|1kW" }, false).Doc().Lo[0];
        k.Chu("DN-P mã và tên chung một dòng", l["DEN"] + "|" + l["TEN"], "TTBC|TỦ TRUNG TÂM BÁO CHÁY");
    }

    // ------------------------------------------------ bố cục
    const string BA_MONG = "TĐ-1>TTBC 0,093 MCB 2P -/10 16 2C -x2,5 2,5 2,5 -\nTĐ-1>QH1 1,5 MCB 2P -/16 16 2C -x4 4 4 -\nTĐ-1>BƠM CHỮA CHÁY 22 MCCB 3P 100/75 36 4C -x25 25 16 -";

    static void BoCuc(ThuKiem k)
    {
        const string VAO = "TBA>TĐ-1 - MCCB 3P -/160 36 4C -x50 50 25 CUOI\n";
        Bv doc = SoDo("TĐ-1", "TBA 400kVA", "MCCB 3P 160A 36kA", "4x50+E25", BA, false), nam = SoDo("TĐ-1", "TBA 400kVA", "MCCB 3P 160A 36kA", "4x50+E25", BA, true);
        KqDocSoDo q = doc.Doc();
        k.Chu("DN-BC sơ đồ dọc", Het(q), VAO + BA_MONG); k.So("DN-BC TBA 400kVA một dòng", q.SBa, 400, 0);
        k.Chu("DN-BC sơ đồ nằm ngang, chữ ngang", Xep(nam.Doc()), string.Join("\n", (VAO + BA_MONG).Split('\n').OrderBy(s => s, StringComparer.Ordinal).ToArray()));
        k.Chu("DN-BC nằm ngang, xáo trộn, phóng 100 lần", Xep(nam.Tron(3).Doi(0, 100, 1e5, 1e5).Doc()), Xep(nam.Doc()));
        k.Chu("DN-BC đầu dây vào ghi 'TỪ TỦ ĐIỆN TỔNG'", SoDo("TĐ-1", "TỪ TỦ ĐIỆN TỔNG", "MCCB 3P 160A 36kA", "4x50+E25", BA, false).Doc().Lo[0]["TU"], "TỦ ĐIỆN TỔNG");
        q = SoDo("TỦ ĐIỆN TĐ-1", "", "", "", BA, false).Doc();
        k.Chu("DN-BC mã tủ nằm trong tên tủ", Het(q), BA_MONG);

        string[] hai = { "MCB 2P 10A 6kA|2x1,5|TTBC|0,1 kW", "MCB 2P 10A 6kA|2x1,5|EXIT|0,2 kW" };
        q = SoDo("TĐ-1", "TBA 400kVA", "MCCB 3P 160A 36kA", "4x50+E25", BA, false).Cong(SoDo("TĐ-2", "TBA", "MCB 2P 32A 10kA", "2x10+E10", hai, false).Doi(0, 1, 150, 0)).Doc();
        k.Chu("DN-BC hai tủ trên một bản vẽ, TTBC trùng tên", Het(q), VAO + "TBA>TĐ-2 - MCB 2P -/32 10 2C -x10 10 10 CUOI\n" + BA_MONG + "\nTĐ-2>TTBC 2 0,1 MCB 2P -/10 6 2C -x1,5 1,5 0 -\nTĐ-2>EXIT 0,2 MCB 2P -/10 6 2C -x1,5 1,5 0 -");
        k.Chu("DN-BC lộ bộ đọc thêm số thì ghi tên gốc, lộ khác để trống", string.Join(",", q.Lo.Select(l => l.DenGoc).ToArray()), ",,,,,TTBC,");
        KqDocSoDo that = SoDo("TĐ-1", "", "", "", new string[] { "MCB 2P 10A|2x1,5|QUẠT|0,1 kW", "MCB 2P 10A|2x1,5|QUẠT 2|0,2 kW" }, false).Doc();
        k.Chu("DN-BC tên thật QUẠT 2 không phải số máy thêm", string.Join(",", that.Lo.Select(l => l["DEN"] + "/" + l.DenGoc).ToArray()), "QUẠT/,QUẠT 2/");
        k.Dung("DN-BC trùng tên có lưu ý", q.LuuY.Any(s => s.Contains("TTBC 2")));
        q = SoDo("TĐ-1", "TBA 400kVA", "MCCB 3P 160A 36kA", "4x50+E25", new string[] { "MCB 2P 10A 6kA|2x1,5|DB-1.1|0,1 kW", "MCB 2P 10A 6kA|2x1,5|DB-11|0,2 kW" }, false).Doc();
        k.Chu("DN-BC DB-1.1 và DB-11 là hai tên khác nhau", string.Join(" ", q.Lo.Select(l => l["DEN"]).ToArray()) + " " + q.LuuY.Any(s => s.Contains("trùng")), "TĐ-1 DB-1.1 DB-11 False");

        // tủ TĐ-2 là một lộ của TĐ-1 và có sơ đồ riêng: chỉ một lộ TĐ-1 ⇒ TĐ-2, giữ thiết bị ở tủ cấp
        string[] lo = { BA[0], "MCCB 3P 50A 25kA|4x16+E16|TĐ-2;TỦ ĐIỆN PHÒNG BƠM|" };
        q = SoDo("TĐ-1", "", "", "", lo, false).Cong(SoDo("TĐ-2", "TỪ TỦ TĐ-1", "MCB 3P 40A 10kA", "", hai.Skip(1).ToArray(), false).Doi(0, 1, 150, 0)).Doc();
        k.Chu("DN-BC tủ con có sơ đồ riêng", Xep(q), "TĐ-1>TTBC 0,093 MCB 2P -/10 16 2C -x2,5 2,5 2,5 -\nTĐ-1>TĐ-2 - MCCB 3P -/50 25 4C -x16 16 16 -\nTĐ-2>EXIT 0,2 MCB 2P -/10 6 2C -x1,5 1,5 0 -");

        // chữ thiết bị đặt bên phải dây của mình, sát dây kế bên
        Bv sat = SoDo("TĐ-1", "", "", "", BA, false); foreach (ChuBv c in sat.C) if (c.Y > -25 && c.Y < 0) c.X += 25 - 8 - c.Dai / 2 - 1.5;
        k.Chu("DN-BC chữ thiết bị sát dây kế bên", Het(sat.Doc()), BA_MONG);

        Bv khongNet = SoDo("TĐ-1", "", "", "", BA, false); khongNet.N.Clear(); q = khongNet.Doc();
        k.Chu("DN-BC không có nét: ghép theo cột chữ", Het(q), BA_MONG); k.Dung("DN-BC không có nét: có lưu ý", q.LuuY.Any(s => s.Contains("nét dây")));

        q = SoDo("", "TBA 400kVA", "MCCB 3P 160A 36kA", "", BA, false).Doc();
        k.Dung("DN-BC thanh cái không tên ⇒ tên tạm + lưu ý", q.Lo.Count == 4 && q.Lo[0]["DEN"] == "TỦ ĐIỆN 1" && q.Lo[1]["TU"] == "TỦ ĐIỆN 1" && q.LuuY.Any(s => s.Contains("đặt tạm")), Het(q));
        q = SoDo("", "", "", "", BA, false).Doc();
        k.Dung("DN-BC không biết tủ cấp ⇒ ô Từ trống + lưu ý", q.Lo.Count == 3 && q.Lo.All(l => l["TU"] == "") && q.LuuY.Count >= 3, Het(q));
    }

    // ------------------------------------------------ chữ không liên quan
    static void ChuThua(ThuKiem k)
    {
        string[] thua = { "GHI CHÚ: CÁP CẤP NGUỒN DÙNG LOẠI CU/MICA/XLPE 2Cx1,5MM2", "CÁP CHỐNG CHÁY CHO TOÀN BỘ HỆ THỐNG BÁO CHÁY ĐI TRONG ỐNG PVC D20", "TỔNG CÔNG SUẤT ĐẶT 25 kW", "PHÒNG BẢO VỆ", "SẢNH TẦNG 1", "KHO 2", "TRỤC 10A",
            "MẶT CẮT 1-1", "TL 1/100", "D100", "CHỦ ĐẦU TƯ", "GIÁM ĐỐC", "SƠ ĐỒ NGUYÊN LÝ TỦ ĐIỆN", "BẢN VẼ EL-02", "600x400", "+3.500", "TIÊU CHUẨN TCVN 9206:2012", "12/2026" };
        Bv b = SoDo("TĐ-1", "", "", "", BA, false), chu = new Bv();
        for (int i = 0; i < thua.Length; i++) { chu.Chu(thua[i], 160, 40 - 8 * i, 0, 2.5); chu.Net(120, 36 - 8 * i, 200, 36 - 8 * i); }
        chu.Net(120, 40, 120, -110); chu.Net(200, 40, 200, -110); chu.Net(140, 40, 140, -110);
        k.Chu("DN-THUA khung tên, ghi chú, tên phòng cạnh sơ đồ", Het(b.Cong(chu).Doc()), BA_MONG);
        k.Dung("DN-THUA chỉ có chữ thường: không lộ nào, có lưu ý", chu.Doc().Lo.Count == 0 && chu.Doc().LuuY.Count > 0, Het(chu.Doc()));
        chu.N.Clear();
        k.Dung("DN-THUA không nét, chỉ ghi chú: không lộ nào", chu.Doc().Lo.Count == 0, Het(chu.Doc()));
        // mặt bằng: tường, tên phòng, công suất máy lạnh, không thiết bị, không cáp
        Bv mb = new Bv(); mb.Net(0, 0, 100, 0); mb.Net(0, -50, 100, -50); foreach (double x in new double[] { 0, 50, 100 }) mb.Net(x, 0, x, -50);
        mb.Chu("PHÒNG HỌP", 25, -25, 0, 2.5); mb.Chu("2,5 kW", 25, -30, 0, 2.5); mb.Chu("KHO", 75, -25, 0, 2.5);
        k.Dung("DN-THUA mặt bằng có công suất máy lạnh", mb.Doc().Lo.Count == 0, Het(mb.Doc()));
        k.Dung("DN-THUA bản vẽ trống", new Bv().Doc().Lo.Count == 0 && new Bv().Doc().LuuY.Count == 1);
        KqDocSoDo q = SoDo("TĐ-1", "", "", "", new string[] { BA[0], "MCB 2P 10A||DỰ PHÒNG|" }, false).Doc();
        k.Dung("DN-THUA lộ dự phòng chỉ lưu ý", q.Lo.Count == 1 && q.LuuY.Any(s => s.Contains("DỰ PHÒNG")), Het(q));
        b = SoDo("TĐ-1", "", "", "", BA, false); b.Chu("MÁY PHÁT ĐIỆN", 100, 60, 0, 2.5); b.Chu("500kVA", 100, 56, 0, 2.5);
        k.Dung("DN-THUA máy phát không phải máy biến áp", double.IsNaN(b.Doc().SBa));
    }

    // ------------------------------------------------ các cách trình bày khác (đáp án ghi tay)
    static void Khung(Bv b, double x1, double y1, double x2, double y2) { b.Net(x1, y1, x2, y1); b.Net(x2, y1, x2, y2); b.Net(x2, y2, x1, y2); b.Net(x1, y2, x1, y1); }
    /// Nét đứt đã bị phá thành từng khúc 3, hở 1,5.
    static void NetDut(Bv b, double x1, double y1, double x2, double y2)
    {
        double l = Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1)), ux = (x2 - x1) / l, uy = (y2 - y1) / l;
        for (double t = 0; t < l; t += 4.5) { double e = Math.Min(l, t + 3); b.Net(x1 + ux * t, y1 + uy * t, x1 + ux * e, y1 + uy * e); }
    }
    static void KhungDut(Bv b, double x1, double y1, double x2, double y2) { NetDut(b, x1, y1, x2, y1); NetDut(b, x2, y1, x2, y2); NetDut(b, x2, y2, x1, y2); NetDut(b, x1, y2, x1, y1); }
    /// Chữ căn trái tại x.
    static void Trai(Bv b, string s, double x, double y) { b.Chu(s, x + s.Length * 0.9, y, 0, 2.5); }
    static void DungTay(ThuKiem k, string ten, Bv b, params string[] mong)
    {
        string m = string.Join("\n", mong.OrderBy(s => s, StringComparer.Ordinal).ToArray());
        k.Chu("DN-BT " + ten, Xep(b.Doc()), m); k.Chu("DN-BT " + ten + ", xáo trộn, xoay 90°, phóng 40 lần", Xep(b.Tron(11).Doi(90, 40, -7e4, 2e5).Doc()), m);
    }

    static void BienThe(ThuKiem k)
    {
        // sơ đồ thật thứ hai: cáp ghi trên đường gióng ngang cắt nhiều dây, gạch chéo ở dây nào là của dây đó; cỡ dây lạ 8 mm²
        KqDocSoDo q = DocTep("19_so_do_giong_cap.txt").Doc();
        k.Chu("DN-GIONG tủ tổng và tủ tầng", Xep(q), string.Join("\n", new string[] {
            "ĐỒNG HỒ ĐIỆN - 01>MSB-1 - MCB 3P -/80 10 4C -x16 16 16 CUOI", "MSB-1>DB-1 - MCB 2P -/32 6 1C -x6 6 6 -", "MSB-1>DB-L - MCB 2P -/40 6 1C -x8 8 8 -", "MSB-1>DB-2 - MCB 2P -/40 6 1C -x8 8 8 -",
            "MSB-1>DB-3 - MCB 2P -/40 6 1C -x8 8 8 -", "MSB-1>DB-4 - MCB 2P -/40 6 1C -x8 8 8 -", "MSB-1>DB-5 - MCB 2P -/40 6 1C -x8 8 8 -", "MSB-1>DB-ELV - MCB 2P -/16 6 1C -x2,5 2,5 2,5 -", "MSB-1>DB-FA - MCB 2P -/16 6 1C -x2,5 2,5 2,5 -",
            "MSB-1>DB-SH - MCB 2P -/16 6 1C -x2,5 2,5 2,5 -", "MSB-1>DB-PCCC - MCB 3P -/50 6 1C -x6 6 6 -", "MSB-1>NGUỒN THANG MÁY - MCB 3P -/50 6 - -x- - - -",
            "DB-1>DB-CH1.1 - MCB 2P -/25 6 1C -x4 4 4 -", "DB-1>DB-CH1.2 - MCB 2P -/25 6 1C -x4 4 4 -", "DB-1>DB-1/L1 - MCB 1P -/10 6 1C -x1,5 1,5 0 -", "DB-1>DB-1/L2 - MCB 1P -/10 6 1C -x1,5 1,5 0 -", "DB-1>DB-1/CT1 - MCB 1P -/10 6 1C -x1,5 1,5 0 -",
            "DB-1>DB-1/S1 - MCB 2P -/20 - 1C -x2,5 2,5 2,5 -", "DB-1>DB-1/S2 - MCB 2P -/20 - 1C -x2,5 2,5 2,5 -", "DB-1>DB-1/P2 - MCB 1P -/10 6 1C -x2,5 2,5 2,5 -" }.OrderBy(s => s, StringComparer.Ordinal).ToArray()));
        k.Chu("DN-GIONG loại cáp của lộ báo cháy, tên nằm trên mã", q.Lo.Where(l => l["DEN"] == "DB-FA").Select(l => l["CAP"] + "|" + l["TEN"]).FirstOrDefault(), "CU/FR/XLPE/PVC|BÁO CHÁY");
        k.Dung("DN-GIONG lưu ý lộ dự phòng, cỡ dây lạ, thiết bị đầu vào", q.LuuY.Any(s => s.Contains("dự phòng")) && q.LuuY.Any(s => s.Contains("DB-3") && s.Contains("8 mm²")) && q.LuuY.Any(s => s.Contains("DB-1") && s.Contains("đầu vào")), string.Join(" / ", q.LuuY.ToArray()));

        // đường gióng không gạch chéo: một dây thì chắc, nhiều dây thì bỏ và báo
        Bv b = SoDo("TĐ-1", "", "", "", new string[] { "MCB 2P 10A||L1|1 kW", "MCB 2P 16A||L2|2 kW", "MCB 2P 20A||L3|3 kW" }, false);
        Trai(b, "2x1,5mm2+E1,5mm2", -45, -38); b.Net(-45, -40, 0, -40); Trai(b, "2x4mm2+E4mm2", -45, -52); b.Net(-45, -54, 50, -54);
        DungTay(k, "đường gióng không gạch chéo", b, "TĐ-1>L1 1 MCB 2P -/10 - 2C -x1,5 1,5 1,5 -", "TĐ-1>L2 2 MCB 2P -/16 - - -x- - - -", "TĐ-1>L3 3 MCB 2P -/20 - - -x- - - -");
        k.Dung("DN-BT đường gióng cắt nhiều dây có lưu ý", b.Doc().LuuY.Any(s => s.Contains("gạch chéo") && s.Contains("2x4mm2")));

        // lộ ngang từ thanh cái dọc, hàng dày 6 (các dòng tên sát nhau), tên một dòng "mã - tên", cáp trên dây
        b = new Bv(); string[] ma = { "TTBC - TỦ TRUNG TÂM BÁO CHÁY|0,3 kW|10|2x1,5+E1,5", "QHK1 - QUẠT HÚT KHÓI TẦNG HẦM|5,5 kW|20|4x4+E4", "QTA1 - QUẠT TĂNG ÁP THANG BỘ|7,5 kW|25|4x6+E6", "EXIT - ĐÈN CHỈ DẪN THOÁT NẠN|0,1 kW|6|2x1,5+E1,5" };
        b.Net(0, 4, 0, -22); b.Net(-70, -9, 0, -9); Trai(b, "TBA 250kVA", -90, -9); Trai(b, "TĐ-PCCC", -6, 8); Trai(b, "MCCB 3P-63A-25kA", -30, -6); Trai(b, "4x16+E16", -60, -6);
        for (int i = 0; i < 4; i++) { string[] p = ma[i].Split('|'); double y = -6 * i; b.Net(0, y, 12, y); b.Net(18, y, 100, y); Trai(b, "MCB " + (i == 1 || i == 2 ? 3 : 2) + "P-" + p[2] + "A-10kA", 8, y + 2); Trai(b, p[3], 60, y + 2); Trai(b, p[0], 102, y); Trai(b, p[1], 170, y); }
        DungTay(k, "thanh cái dọc, hàng dày", b, "TBA>TĐ-PCCC - MCCB 3P -/63 25 4C -x16 16 16 CUOI", "TĐ-PCCC>TTBC 0,3 MCB 2P -/10 10 2C -x1,5 1,5 1,5 -", "TĐ-PCCC>QHK1 5,5 MCB 3P -/20 10 4C -x4 4 4 -", "TĐ-PCCC>QTA1 7,5 MCB 3P -/25 10 4C -x6 6 6 -", "TĐ-PCCC>EXIT 0,1 MCB 2P -/6 10 2C -x1,5 1,5 1,5 -");

        // tủ trong khung nét đứt đã phá khối
        b = SoDo("", "TBA 400kVA", "MCCB 3P 160A 36kA", "4x50+E25", BA, false); b.Chu("TỦ ĐIỆN TĐ-1", -8, 34, 0, 2.5); KhungDut(b, -20, 38, 75, -24);
        DungTay(k, "tủ trong khung nét đứt", b, ("TBA>TĐ-1 - MCCB 3P -/160 36 4C -x50 50 25 CUOI\n" + BA_MONG).Split('\n'));

        // hai nguồn qua ATS: lộ vào là nhánh máy biến áp, thiết bị ở đầu dây; nhánh máy phát chỉ lưu ý
        b = SoDo("TĐ-1", "", "", "", BA, false); b.Net(25, 0, 25, 30); Khung(b, 5, 30, 45, 38); b.Chu("ATS 4P 160A", 25, 34, 0, 2.5);
        foreach (int x in new int[] { 10, 40 }) { b.Net(x, 38, x, 85); b.Net(x, 92, x, 100); }
        b.Chu("TBA 400kVA", 6, 104, 0, 2.5); b.Chu("MÁY PHÁT ĐIỆN", 44, 104, 0, 2.5); Xep(b, "MCCB;3P;160A;36kA", 18, 94); Xep(b, "MCCB;3P;125A;25kA", 48, 94); b.Chu("4x50+E25", 8, 60, 90, 2.5); b.Chu("4x35+E16", 38, 60, 90, 2.5);
        DungTay(k, "hai nguồn qua ATS", b, ("TBA>TĐ-1 - MCCB 3P -/160 36 4C -x50 50 25 -\n" + BA_MONG).Split('\n'));
        q = b.Doc(); k.Dung("DN-BT ATS: thiết bị nhánh máy phát chỉ lưu ý, công suất máy biến áp đúng", q.SBa == 400 && q.LuuY.Any(s => s.Contains("125A")), string.Join(" / ", q.LuuY.ToArray()));

        // tên lộ và công suất viết dọc, dây cách nhau 12
        b = new Bv(); string[] doc = { "TTBC;TỦ TRUNG TÂM BÁO CHÁY;0,3 kW", "QH1;QUẠT HÚT KHÓI;1,5 kW", "ĐÈN SỰ CỐ;0,2 kW", "BƠM CHỮA CHÁY DỰ PHÒNG;22 kW" }; b.Net(-5, 0, 45, 0); b.Chu("TĐ-1", -5, 5, 0, 2.5);
        for (int i = 0; i < 4; i++)
        {
            double x = 12 * i; b.Net(x, 0, x, -6); b.Net(x, -12, x, -60); b.Chu("MCB 2P-" + (10 + i) + "A-6kA", x - 2.5, -20, 90, 2.5); b.Chu("2x2,5+E2,5", x - 2.5, -46, 90, 2.5);
            string[] d = doc[i].Split(';'); for (int j = 0; j < d.Length; j++) b.Chu(d[j], x + 3.5 * (j - (d.Length - 1) / 2.0), -62 - d[j].Length * 0.9, 90, 2.5);
        }
        DungTay(k, "tên, thiết bị, công suất viết dọc", b, "TĐ-1>TTBC 0,3 MCB 2P -/10 6 2C -x2,5 2,5 2,5 -", "TĐ-1>QH1 1,5 MCB 2P -/11 6 2C -x2,5 2,5 2,5 -", "TĐ-1>ĐÈN SỰ CỐ 0,2 MCB 2P -/12 6 2C -x2,5 2,5 2,5 -", "TĐ-1>BƠM CHỮA CHÁY DỰ PHÒNG 22 MCB 2P -/13 6 2C -x2,5 2,5 2,5 -");

        // bảng phụ tải kẻ ô dưới sơ đồ: công suất chỉ ghi số, có cả hàng công suất tính toán
        b = new Bv(); string[] hang = { "MẠCH|L1|L2|L3", "TÊN PHỤ TẢI|TỦ BÁO CHÁY|QUẠT HÚT|BƠM BÙ ÁP", "CÔNG SUẤT ĐẶT (kW)|0,093|1.125|2,2", "CÔNG SUẤT TÍNH TOÁN (kW)|0,08|0,9|1,8", "CÁP|2x1,5+E1,5|2x2,5+E2,5|4x4+E4" };
        b.Net(-5, 0, 55, 0); b.Chu("TĐ-1", -5, 5, 0, 2.5);
        for (int i = 0; i < 3; i++) { double x = 25 * i; b.Net(x, 0, x, -7); b.Net(x, -14, x, -50); Xep(b, i == 2 ? "MCB;3P;16A;10kA" : "MCB;2P;10A;6kA", x + 8, -6); }
        for (int r = 0; r <= hang.Length; r++) b.Net(-62.5, -50 - 8 * r, 62.5, -50 - 8 * r);
        foreach (double x in new double[] { -62.5, -12.5, 12.5, 37.5, 62.5 }) b.Net(x, -50, x, -50 - 8 * hang.Length);
        for (int r = 0; r < hang.Length; r++) { string[] o = hang[r].Split('|'); b.Chu(o[0], -37.5, -54 - 8 * r, 0, 2.5); for (int i = 1; i < 4; i++) b.Chu(o[i], 25 * (i - 1), -54 - 8 * r, 0, 2.5); }
        DungTay(k, "bảng phụ tải dưới sơ đồ", b, "TĐ-1>L1 0,093 MCB 2P -/10 6 2C -x1,5 1,5 1,5 -", "TĐ-1>L2 1,125 MCB 2P -/10 6 2C -x2,5 2,5 2,5 -", "TĐ-1>L3 2,2 MCB 3P -/16 10 4C -x4 4 4 -");
        k.Chu("DN-BT bảng phụ tải: tên ở hàng dưới", string.Join("|", b.Doc().Lo.Select(l => l["TEN"]).ToArray()), "TỦ BÁO CHÁY|QUẠT HÚT|BƠM BÙ ÁP");

        // hai tủ đặt sát nhau, chữ thiết bị bên trái dây; tủ thứ hai thiết bị vào ở đầu dây
        string[] ba2 = { "MCB;2P;6A;6kA|2x1,5+E1,5|EX1;ĐÈN EXIT|0,1 kW", "MCB;2P;20A;6kA|2x4+E4|EM1;ĐÈN SỰ CỐ|0,4 kW" };
        Bv t1 = SoDo("TĐ-1", "TBA 400kVA", "MCCB;3P;160A;36kA", "4x50+E25", BA, false), t2 = SoDo("TĐ-2", "TỪ TỦ TĐ-1", "MCB;2P;32A;10kA", "2x10+E10", ba2, false);
        foreach (Bv t in new Bv[] { t1, t2 }) foreach (ChuBv c in t.C) if (c.Y < 0 && c.Y > -25) c.X -= 14;
        DungTay(k, "hai tủ sát nhau, thiết bị bên trái dây", t1.Cong(t2.Doi(0, 1, 78, 0)), ("TBA>TĐ-1 - MCCB 3P -/160 36 4C -x50 50 25 CUOI\n" + BA_MONG + "\nTĐ-1>TĐ-2 - MCB 2P -/32 10 2C -x10 10 10 CUOI\nTĐ-2>EX1 0,1 MCB 2P -/6 6 2C -x1,5 1,5 1,5 -\nTĐ-2>EM1 0,4 MCB 2P -/20 6 2C -x4 4 4 -").Split('\n'));

        // công suất viết dọc trên dây, trên hoặc dưới chữ cáp; nhãn thiết bị một dòng
        b = SoDo("TĐ-1", "", "", "", new string[] { "MCB 2P-10A-6kA||TTBC|", "MCB 2P-16A-6kA||QH1|" }, false);
        b.Chu("P=0,3kW", -2, -28, 90, 2.5); b.Chu("2x1,5+E1,5", -2, -50, 90, 2.5); b.Chu("P=1,5kW", 23, -60, 90, 2.5); b.Chu("2x2,5+E2,5", 23, -35, 90, 2.5);
        DungTay(k, "công suất trên, dưới cáp", b, "TĐ-1>TTBC 0,3 MCB 2P -/10 6 2C -x1,5 1,5 1,5 -", "TĐ-1>QH1 1,5 MCB 2P -/16 6 2C -x2,5 2,5 2,5 -");

        // thanh cái vẽ hai nét, thiết bị hai dòng, công suất HP
        b = SoDo("TĐ-1", "TBA 400kVA", "MCCB 3P;160A 36kA", "4x50+E25", new string[] { "MCB 2P;10A 6kA|2x2,5+E2,5|BƠM BÙ ÁP|2 HP", "MCB 3P;32A 10kA|4x6+E6|QUẠT TĂNG ÁP|7,5kW/10HP - 380V" }, false); foreach (NetBv n in b.N) if (n.Y1 == 0 && n.Y2 == -7) n.Y1 = -1.5; b.Net(-5, -1.5, 30, -1.5);
        DungTay(k, "thanh cái hai nét, công suất HP", b, "TBA>TĐ-1 - MCCB 3P -/160 36 4C -x50 50 25 CUOI", "TĐ-1>BƠM BÙ ÁP 1,492 MCB 2P -/10 6 2C -x2,5 2,5 2,5 -", "TĐ-1>QUẠT TĂNG ÁP 7,5 MCB 3P -/32 10 4C -x6 6 6 -");
        k.Dung("DN-BT HP có lưu ý", b.Doc().LuuY.Any(s => s.Contains("2 HP") && s.Contains("1,492")));

        // hai sơ đồ cùng ghi một tên tủ, đầu dây để trống tên tủ cấp
        q = SoDo("Tủ điện DB-CH..", "TỪ TỦ DB.....", "MCB 2P 25A 6kA", "2x6+E6", ba2, false).Cong(SoDo("Tủ điện DB-CH..", "TỪ TỦ DB.....", "MCB 2P 32A 6kA", "2x10+E10", ba2, false).Doi(0, 1, 150, 0)).Doc();
        k.Chu("DN-BT hai tủ trùng tên: lộ con theo đúng tủ", string.Join("|", q.Lo.Select(l => l["TU"] + ">" + l["DEN"]).ToArray()), ">DB-CH|>DB-CH 2|DB-CH>EX1|DB-CH>EM1|DB-CH 2>EX1 2|DB-CH 2>EM1 2");
        k.Dung("DN-BT tủ cấp để trống có lưu ý", q.LuuY.Any(s => s.Contains("để trống")) && q.LuuY.Any(s => s.Contains("DB-CH 2")));

        // dây cách nhau 14, tên dài hơn bước dây nên đặt so le; nhánh chống sét lan truyền không phải phụ tải
        b = new Bv(); b.Net(-5, 0, 61, 0); b.Chu("TĐ-1", -5, 5, 0, 2.5); string[] le = { "TỦ TRUNG TÂM BÁO CHÁY", "QUẠT HÚT KHÓI HẦM", "QUẠT TĂNG ÁP THANG", "BƠM CHỮA CHÁY CHÍNH", "SPD 40kA" };
        for (int i = 0; i < 5; i++) { double x = 14 * i; b.Net(x, 0, x, -7); b.Net(x, -14, x, -60 - 5 * (i % 2)); Xep(b, "MCB;2P;" + (10 + i) + "A;6kA", x + 5.5, -6); b.Chu("2x2,5+E2,5", x - 2, -40, 90, 2.5); b.Chu(le[i], x, -63 - 5 * (i % 2), 0, 2.5); if (i < 4) b.Chu((i + 1) + " kW", x, -73, 0, 2.5); }
        DungTay(k, "tên đặt so le", b, "TĐ-1>TỦ TRUNG TÂM BÁO CHÁY 1 MCB 2P -/10 6 2C -x2,5 2,5 2,5 -", "TĐ-1>QUẠT HÚT KHÓI HẦM 2 MCB 2P -/11 6 2C -x2,5 2,5 2,5 -", "TĐ-1>QUẠT TĂNG ÁP THANG 3 MCB 2P -/12 6 2C -x2,5 2,5 2,5 -", "TĐ-1>BƠM CHỮA CHÁY CHÍNH 4 MCB 2P -/13 6 2C -x2,5 2,5 2,5 -");
        k.Dung("DN-BT nhánh SPD chỉ lưu ý", b.Doc().LuuY.Any(s => s.Contains("14A")));

        // dây không có tên phụ tải: thiết bị của nó không gán sang lộ kế bên
        b = SoDo("TĐ-1", "", "", "", new string[] { "MCB 2P 10A|2x1,5|L1|1 kW", "MCB 2P 63A|2x16||", "||L3|2 kW" }, false);
        DungTay(k, "dây không tên", b, "TĐ-1>L1 1 MCB 2P -/10 - 2C -x1,5 1,5 0 -", "TĐ-1>L3 2 - -P -/- - - -x- - - -");
        k.Dung("DN-BT dây không tên có lưu ý", b.Doc().LuuY.Any(s => s.Contains("63A")));
    }

    // ------------------------------------------------ bản vẽ khác có chữ giống điện: không được sinh lộ
    static void KhongPhaiSoDo(ThuKiem k)
    {
        Action<string, Bv> khong = (ten, x) => { KqDocSoDo r = x.Doc(); k.Dung("DN-KHONG " + ten, r.Lo.Count == 0 && r.LuuY.Count > 0, Het(r)); };
        // sơ đồ cấp nước: cỡ ống theo A của Nhật, côn thu 200/100A, công suất bơm
        Bv b = new Bv(); b.Net(-5, 0, 80, 0); b.Chu("ỐNG GÓP 200A", 20, 4, 0, 2.5); string[] bom = { "BƠM ĐIỆN CHỮA CHÁY|37 kW|200/100A", "BƠM DIESEL|50HP|GV 150A", "BƠM BÙ ÁP|2,2 kW|50/40A" };
        for (int i = 0; i < 3; i++) { string[] p = bom[i].Split('|'); double x = 35 * i; b.Net(x, 0, x, -50); b.Chu(p[2], x + 8, -20, 0, 2.5); b.Chu("100A", x + 5, -30, 0, 2.5); b.Chu(p[0], x, -54, 0, 2.5); b.Chu("Q=30 l/s, H=60m", x, -58, 0, 2.5); b.Chu(p[1], x, -62, 0, 2.5); }
        khong("sơ đồ cấp nước", b);
        // sơ đồ báo cháy: trục đứng ghi cỡ dây, tên tầng, tủ báo cháy
        b = new Bv(); b.Net(-5, 0, 80, 0); b.Chu("TỦ TRUNG TÂM BÁO CHÁY", 30, 5, 0, 2.5);
        for (int i = 0; i < 3; i++) { double x = 30 * i; b.Net(x, 0, x, -60); b.Chu("Cu/PVC 2x1,5mm2", x - 2, -30, 90, 2.5); b.Chu("TẦNG " + (i + 1), x, -64, 0, 2.5); }
        khong("sơ đồ báo cháy", b);
        // bảng ký hiệu đèn có công suất
        b = new Bv(); string[] den = { "ĐÈN LED ÂM TRẦN 9W", "ĐÈN SỰ CỐ 2x3W", "ĐÈN EXIT 3W" }; foreach (double x in new double[] { 0, 15, 70 }) b.Net(x, 0, x, -30);
        for (int i = 0; i < 4; i++) b.Net(0, -10 * i, 70, -10 * i); for (int i = 0; i < 3; i++) { b.Chu(den[i], 42, -5 - 10 * i, 0, 2.5); b.Net(7, -3 - 10 * i, 7, -14 - 10 * i); }
        khong("bảng ký hiệu đèn", b);
        // sơ đồ khối nguồn điện: chỉ tên tủ, "MCCB (1)", bảng chế độ đóng mở
        b = new Bv(); b.Net(0, 0, 0, -60); for (int i = 0; i < 4; i++) { b.Net(0, -20 * i, 80, -20 * i); b.Chu("TỦ ĐIỆN SỐ " + (i + 1), 50, 3 - 20 * i, 0, 2.5); } b.Chu("MCCB (3)", 8, -10, 0, 2.5); b.Chu("MCCB (4)", 8, -30, 0, 2.5);
        for (int i = 0; i < 4; i++) { b.Net(100, -10 * i, 160, -10 * i); b.Net(100 + 20 * i, 0, 100 + 20 * i, -30); } for (int i = 0; i < 3; i++) { b.Chu("MCCB (" + (i + 1) + ")", 110 + 20 * i, -5, 0, 2.5); b.Chu("ĐÓNG", 110 + 20 * i, -15, 0, 2.5); b.Chu("MỞ", 110 + 20 * i, -25, 0, 2.5); } b.Chu("CHẾ ĐỘ HOẠT ĐỘNG CỦA CÁC MCCB", 130, 6, 0, 2.5);
        khong("sơ đồ khối không trị số", b);
        // bảng tính sụt áp (hàng tiêu đề công suất, cột số), không có dây
        b = new Bv(); for (int i = 0; i < 6; i++) b.Net(0, -8 * i, 120, -8 * i); foreach (double x in new double[] { 0, 30, 60, 90, 120 }) b.Net(x, 0, x, -40);
        string[] td = { "ĐẾN", "CÔNG SUẤT (kW)", "MCB (A)", "CÁP" }; for (int i = 0; i < 4; i++) b.Chu(td[i], 15 + 30 * i, -4, 0, 2.5);
        for (int i = 1; i < 5; i++) { b.Chu("TĐ-" + i, 15, -4 - 8 * i, 0, 2.5); b.Chu("1," + i, 45, -4 - 8 * i, 0, 2.5); b.Chu("MCB 2P 10A", 75, -4 - 8 * i, 0, 2.5); b.Chu("2x2,5+E2,5", 105, -4 - 8 * i, 0, 2.5); }
        khong("bảng tính, không phải sơ đồ", b);
    }

    // ------------------------------------------------ soát lại 25/12: chỗ đọc sai mà không báo
    /// MSB-1 (TBA 400 kVA) cấp một lộ thường và một tủ có thanh cái riêng ở dưới; thiết bị của lộ vào nằm sát MSB-1.
    static Bv TuCon(string ten)
    {
        Bv b = new Bv(); b.Net(-5, 0, 80, 0); b.Chu("MSB-1", -5, 5, 0, 2.5); b.Net(37, 0, 37, 60); b.Chu("TBA 400kVA", 37, 64, 0, 2.5);
        b.Net(0, 0, 0, -7); b.Net(0, -14, 0, -70); Xep(b, "MCB;2P;10A;16kA", 8, -6); b.Chu("2x2,5+E2,5", -2, -45, 90, 2.5); b.Chu("TTBC", 0, -76, 0, 2.5); b.Chu("0,1 kW", 0, -98, 0, 2.5);
        b.Net(75, 0, 75, -7); b.Net(75, -14, 75, -120); Xep(b, "MCCB;3P;100A;36kA", 83, -6); b.Chu("CXV 4x25+E16", 73, -45, 90, 2.5); b.Net(60, -120, 135, -120); if (ten.Length > 0) b.Chu(ten, 60 - ten.Length * 0.9, -115, 0, 2.5);
        string[] con = { "BƠM CHỮA CHÁY|22 kW", "BƠM BÙ ÁP|2,2 kW", "QUẠT TĂNG ÁP|7,5 kW" };
        for (int i = 0; i < 3; i++) { double x = 65 + 32 * i; b.Net(x, -120, x, -127); b.Net(x, -134, x, -190); Xep(b, "MCCB;3P;50A;36kA", x + 8, -126); b.Chu("4x16+E16", x - 2, -165, 90, 2.5); b.Chu(con[i].Split('|')[0], x, -196, 0, 2.5); b.Chu(con[i].Split('|')[1], x, -200, 0, 2.5); }
        return b;
    }

    static void TenTu(ThuKiem k)
    {
        foreach (string s in new string[] { "TỦ PCCC|TỦ PCCC", "TỦ TĐ-1|TĐ-1", "TỦ MSB|MSB", "TỦ HẠ THẾ|TỦ HẠ THẾ", "TỦ TẦNG 1|TỦ TẦNG 1", "TỦ ATS|TỦ ATS", "EDB-1|EDB-1", "PDB-1|PDB-1", "TPP-1|TPP-1", "TĐ-1|TĐ-1", "|TỦ ĐIỆN 1" })
        {
            string[] c = s.Split('|'); KqDocSoDo q = TuCon(c[0]).Doc();
            k.Dung("DN-TU tủ con \"" + c[0] + "\": giữ lộ vào, ba lộ của nó", q.Lo.Any(l => Gon(l).StartsWith("MSB-1>" + c[1] + " - MCCB 3P -/100 36 4C -x25 25 16")) && q.Lo.Count(l => l["TU"] == c[1]) == 3 && q.Lo.Count == 6 && (c[0].Length > 0 || q.LuuY.Any(x => x.Contains("đặt tạm"))), Het(q));
        }
    }

    static void CongSuatKva(ThuKiem k)
    {
        KqDocSoDo q = SoDo("TỦ ĐIỆN TỔNG", "", "", "", new string[] { "MCCB 3P 400A 10kA|4x240+E120|TỦ BƠM;Stt=250kVA|", BA[1] }, false).Doc();
        k.Dung("DN-KVA công suất tính toán của tủ không phải máy biến áp", double.IsNaN(q.SBa) && q.Lo.Count == 2 && q.Lo[0]["DEN"] == "TỦ BƠM" && q.LuuY.Any(s => s.Contains("Stt=250kVA")), q.SBa + " " + Het(q) + " / " + string.Join(" / ", q.LuuY.ToArray()));
        k.Dung("DN-KVA trạm bơm không phải trạm biến áp", double.IsNaN(SoDo("TỦ ĐIỆN TỔNG", "", "", "", new string[] { "MCCB 3P 400A 10kA|4x240+E120|TRẠM BƠM;250kVA|", BA[1] }, false).Doc().SBa));
        foreach (string t in new string[] { "THANG MÁY PCCC;15kVA", "THANG MÁY PCCC 15kVA", "BỘ LƯU ĐIỆN UPS 10kVA" })
        {
            q = SoDo("TĐ-1", "TBA 400kVA", "MCCB 3P 160A 36kA", "4x50+E25", new string[] { "MCB 3P 32A 10kA|4x6+E6|" + t + "|", BA[1] }, false).Doc();
            k.Dung("DN-KVA tải ghi kVA giữ tên lộ: " + t, q.SBa == 400 && q.Lo.Count == 3 && q.Lo.Any(l => l["DEN"].StartsWith(t.Substring(0, 8)) && l["AT"] == "32") && q.LuuY.Any(s => s.Contains("kVA")), q.SBa + " " + Het(q));
        }
        // công suất tính toán, đặt, yêu cầu của tủ ghi sát nửa trên dây vào
        foreach (string t in new string[] { "Stt=50kVA", "Sđ = 50 kVA", "Syc: 50kVA" })
            foreach (string nguon in new string[] { "TỪ TỦ ĐIỆN TỔNG", "TBA" })
            {
                Bv b = SoDo("TĐ-1", nguon, "MCCB 3P 100A 6kA", "4x35", BA, false); b.Chu(t, 22, 50, 90, 2.5); KqDocSoDo r = b.Doc();
                k.Dung("DN-KVA " + t + " cạnh dây vào, nguồn " + nguon, double.IsNaN(r.SBa) && r.Lo.Count == 4 && r.Lo[0]["TU"] == (nguon == "TBA" ? "TBA" : "TỦ ĐIỆN TỔNG") && r.LuuY.Any(s => s.Contains(t)), r.SBa + " " + Het(r) + " / " + string.Join(" / ", r.LuuY.ToArray()));
            }
        // kVA không có chữ máy biến áp mà vẫn được lấy: phải báo để người dùng xem lại
        foreach (string t in new string[] { "S=50kVA", "Std=50kVA", "50kVA" })
        {
            Bv b = SoDo("TĐ-1", "TỪ TỦ ĐIỆN TỔNG", "MCCB 3P 100A 6kA", "4x35", BA, false); b.Chu(t, 22, 50, 90, 2.5); KqDocSoDo r = b.Doc();
            k.Dung("DN-KVA " + t + " được lấy làm máy biến áp thì có lưu ý", r.SBa == 50 && r.LuuY.Any(s => s.Contains("\"" + t + "\"") && s.Contains("ô Công suất máy biến áp")), r.SBa + " / " + string.Join(" / ", r.LuuY.ToArray()));
        }
        k.Dung("DN-KVA có chữ TBA thì không báo", !SoDo("TĐ-1", "TBA 400kVA", "MCCB 3P 160A 36kA", "4x50+E25", BA, false).Doc().LuuY.Any(s => s.Contains("kVA")));
        q = SoDo("TĐ-1", "TBA Stt=300kVA", "MCCB 3P 160A 36kA", "4x50+E25", BA, false).Doc();
        k.Dung("DN-KVA TBA chỉ ghi công suất tính toán", double.IsNaN(q.SBa) && q.Lo.Count == 4 && q.Lo[0]["TU"] == "TBA" && q.LuuY.Any(s => s.Contains("Stt=300kVA")), q.SBa + " " + Het(q));
        k.So("DN-KVA Sđm là công suất máy biến áp", SoDo("TĐ-1", "Sđm=1000kVA", "MCCB 3P 160A 36kA", "4x50+E25", BA, false).Doc().SBa, 1000, 0);
        q = SoDo("TĐ-1", "22/0,4kV-1000kVA", "MCCB 3P 160A 36kA", "4x50+E25", BA, false).Doc();
        k.Dung("DN-KVA số kVA ở đầu dây nguồn, không có chữ TBA", q.SBa == 1000 && q.Lo.Count == 4 && q.Lo[0]["TU"] == "TBA", q.SBa + " " + Het(q));
    }

    static void LoKhongDoc(ThuKiem k)
    {
        foreach (string s in new string[] { "ATM 3P 200A 36kA|2x4x(1Cx95)+E95|(2x22)kW", "MCB 2P||", "3xMCB 1P 10A 6kA||", "MCB 2P,16A,6kA||", "|Cáp 2x2.5|", "||", "MC 3P 25A 6kA||" })
        {
            string[] c = s.Split('|'); KqDocSoDo q = SoDo("TĐ-1", "", "", "", new string[] { BA[0], c[0] + "|" + c[1] + "|QUẠT TĂNG ÁP|" + c[2], BA[2] }, false).Doc();
            k.Dung("DN-MAT lộ khó đọc không mất im lặng: " + s, q.Lo.Any(l => l["DEN"] == "QUẠT TĂNG ÁP") || q.LuuY.Any(x => x.Contains("QUẠT TĂNG ÁP")), Het(q));
        }
        k.Dung("DN-MAT chữ giống thiết bị cạnh dây có lưu ý", SoDo("TĐ-1", "", "", "", new string[] { BA[0], "MC 3P 25A 6kA|2x4|QUẠT TĂNG ÁP|1 kW" }, false).Doc().LuuY.Any(s => s.Contains("MC 3P 25A 6kA")));
        k.Dung("DN-MAT chỉ ghi \"16A\" cạnh dây có lưu ý", SoDo("TĐ-1", "", "", "", new string[] { BA[0], "16A|2x4|QUẠT TĂNG ÁP|1 kW" }, false).Doc().LuuY.Any(s => s.Contains("\"16A\"")));
    }

    static void NhanLech(ThuKiem k)
    {
        // nhãn bên phải dây, mép phải gần dây kế hơn mép trái gần dây của mình, lộ ngoài cùng không nhãn
        Bv b = new Bv(); b.Net(-5, 0, 90, 0); b.Chu("TĐ-1", -5, 5, 0, 2.5); string[] lo = { "CCH|MCB 3P-6A-15kA", "BMN|MCB 3P-10A-18kA", "QHK2|" };
        for (int i = 0; i < 3; i++) { double x = 41.7 * i; string[] p = lo[i].Split('|'); b.Net(x, 0, x, -7); b.Net(x, -14, x, -60); if (p[1].Length > 0) Trai(b, p[1], x + 10, -10); b.Chu(p[0], x, -64, 0, 2.5); b.Chu((i + 1) + " kW", x, -68, 0, 2.5); }
        k.Chu("DN-NHAN lệch về dây kế, lộ cuối không nhãn", Het(b.Doc()), "TĐ-1>CCH 1 MCB 3P -/6 15 - -x- - - -\nTĐ-1>BMN 2 MCB 3P -/10 18 - -x- - - -\nTĐ-1>QHK2 3 - -P -/- - - -x- - - -");
        // hai nhãn dài bằng nhau, nằm giữa hai dây: không có gì để phân biệt thì phải báo
        foreach (ChuBv c in b.C) if (c.Chu.StartsWith("MCB")) { c.X = (c.X < 40 ? 0 : 41.7) + 21.5; c.Dai = 24; }
        k.Dung("DN-NHAN nằm giữa hai dây, không phân biệt được: có lưu ý", b.Doc().LuuY.Any(s => s.Contains("MCB 3P-6A-15kA")), string.Join(" / ", b.Doc().LuuY.ToArray()));

        // dây vào hạ xuống đúng cột nhãn thiết bị của một lộ
        b = new Bv(); b.Net(-5, 0, 125, 0); b.Chu("TĐ-1", -5, 5, 0, 2.5); b.Net(60, 0, 60, 20); b.Net(60, 27, 60, 60); b.Chu("TBA 400kVA", 60, 64, 0, 2.5); Trai(b, "MCCB 3P-250A-36kA", 63, 24);
        for (int i = 0; i < 4; i++) { double x = 40 * i; b.Net(x, 0, x, -4); b.Net(x, -11, x, -60); Trai(b, "MCCB 3P-" + (100 + 25 * i) + "A-6kA", x + 6.5, -5); b.Chu("QTA" + (i + 1), x, -64, 0, 2.5); b.Chu("5 kW", x, -68, 0, 2.5); }
        KqDocSoDo q = b.Doc();
        k.Chu("DN-NHAN dưới dây vào vẫn là của lộ", string.Join(" ", q.Lo.Select(l => l["DEN"] + "=" + l["AT"]).ToArray()), "TĐ-1=250 QTA1=100 QTA2=125 QTA3=150 QTA4=175");
    }

    static void ViTriTen(ThuKiem k)
    {
        // tên tủ dưới đầu trái thanh cái: ngang chỗ dây đầu bị ngắt ở thiết bị, không phải tủ nằm giữa dây
        List<string> sai = new List<string>();
        for (double x = -14; x <= -6; x += 1) for (double y = -10; y <= -3; y += 1)
            foreach (bool ngang in new bool[] { false, true })
            {
                Bv b = SoDo("", "", "", "", BA, ngang); if (ngang) b.Chu("TĐ-1", -y + 3, -x, 0, 2.5); else b.Chu("TĐ-1", x, y, 0, 2.5);
                KqDocSoDo q = b.Doc(); if (Xep(q) != string.Join("\n", BA_MONG.Split('\n').OrderBy(s => s, StringComparer.Ordinal).ToArray())) sai.Add(x + ";" + y + (ngang ? " ngang" : ""));
            }
        k.Dung("DN-TEN tên tủ dưới đầu thanh cái, 144 vị trí", sai.Count == 0, sai.Count + ": " + string.Join(", ", sai.ToArray()));

        // sơ đồ ngang, mã trên dây, tên dưới dây
        Bv n = new Bv(); n.Net(0, 5, 0, -30); n.Chu("TĐ-1", 0, 9, 0, 2.5); string[] lo = { "BMN|BƠM MÀNG NGĂN CHÁY", "QHK1|QUẠT HÚT KHÓI", "TTBC|TỦ TRUNG TÂM BÁO CHÁY" };
        for (int i = 0; i < 3; i++) { double y = -12.6 * i; string[] p = lo[i].Split('|'); n.Net(0, y, 12, y); n.Net(19, y, 90, y); Trai(n, "MCB 3P-" + (10 + i) + "A-6kA", 8, y + 3); Trai(n, p[0], 92, y + 2); Trai(n, p[1], 92, y - 2); Trai(n, (i + 1) + " kW", 150, y); }
        k.Chu("DN-TEN mã và tên kẹp hai bên một dây", string.Join("\n", n.Doc().Lo.OrderBy(l => l["AT"]).Select(l => l["DEN"] + "|" + l["TEN"] + "|" + l["AT"]).ToArray()), "BMN|BƠM MÀNG NGĂN CHÁY|10\nQHK1|QUẠT HÚT KHÓI|11\nTTBC|TỦ TRUNG TÂM BÁO CHÁY|12");
    }

    static void DungGiuaChung(ThuKiem k)
    {
        // Esc: các vòng ghép nét phải gọi lại nơi kiểm Esc, và để lỗi của nó đi ra
        Bv b = SoDo("TĐ-1", "", "", "", BA, false); Random r = new Random(5);
        for (int i = 0; i < 1500; i++) { double x = r.NextDouble() * 4000 + 200, y = r.NextDouble() * 4000, d = 5 + r.NextDouble() * 60; if (i % 2 == 0) b.Net(x, y, x + d, y); else b.Net(x, y, x, y - d); }
        int dem = 0; DocSoDoDien.Doc(b.C, b.N, delegate { dem++; });
        k.Dung("DN-ESC có chỗ dừng trong lúc ghép nét", dem >= 1500, dem.ToString());
        k.Nem("DN-ESC dừng được giữa chừng", delegate { int n = 0; DocSoDoDien.Doc(b.C, b.N, delegate { if (++n > 700) throw new InvalidOperationException("Esc"); }); });
    }
}
