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
            "Arial|Tủ điện 2,5mm² ±5%|Tủ điện 2,5mm² ±5%", "|TĐ-UT|TĐ-UT", "uv-abc.shx|SƠ ĐỒ|SƠ ĐỒ" };
        foreach (string s in ca) { string[] c = s.Split('|'); k.Chu("DN-MA " + c[0] + " " + c[2], ChuVn.VeUnicode(c[1], c[0]), c[2]); }
        k.Chu("DN-MA null", ChuVn.VeUnicode(null, null), "");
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

    static Bv DocMau()
    {
        Bv b = new Bv(); Func<string, double> d = s => double.Parse(s, CultureInfo.InvariantCulture);
        foreach (string s in File.ReadAllLines(Path.Combine(TimDuLieu.ThuMucGoc(), "04_KIEM_THU_TINH", "ca", "19_so_do_mau.txt"), Encoding.UTF8))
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
            "RCBO 1P+N C16 30mA 6kA|MCB 2 - 16 6", "MCB-1P-6A-4,5KA|MCB 1 - 6 4,5", "MCB 3P 0.5A 6 kA|MCB 3 - 0,5 6", "2P;MCB;20A|MCB 2 - 20 -", "ACB 3P 1600A;Icu = 85kA|ACB 3 - 1600 85", "CB 2P 16A|- 2 - 16 -" };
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
            "2x[3x(1Cx240)]+N120+E120|2 1C 240 120 120", "Cu/PVC 2x1Cx2.5+E1x2.5|- 1C 2,5 2,5 2,5", "3Cx25mm2 + 1Cx16mm2 (E)|- 3C 25 0 16", "5x6|- 4C 6 6 6", "3G2,5|- 2C 2,5 2,5 2,5", "Cu/XLPE/PVC-FR 4C-16mm² + E-16mm²|- 4C 16 16 16", "4*10+E10|- 4C 10 10 10" };
        foreach (string s in ca)
        {
            string[] c = s.Split('|'); LoDien l = MotLo("MCCB 3P 100A", c[0], "1 kW");
            k.Chu("DN-CAP " + c[0], string.Join(" ", new string[] { "SOI", "LOI", "S", "N", "PE" }.Select(m => l[m].Length == 0 ? "-" : l[m]).ToArray()), c[1]);
        }
        LoDien x = MotLo("MCB 2P 10A", "Cu/Mica/XLPE/FR-PVC 2x1.5mm2 L=35,5m", "1 kW");
        k.Chu("DN-CAP loại cáp giữ nguyên chữ, chiều dài", x["CAP"] + "|" + x["S"] + "|" + x["L"], "Cu/Mica/XLPE/FR-PVC|1,5|35,5");
        x = MotLo("MCB 2P 10A", "3Cx2,5mm2", "1 kW");
        k.Chu("DN-CAP thiết bị 2 cực, cáp 3 lõi ⇒ 2 lõi + PE", x["LOI"] + " " + x["N"] + " " + x["PE"], "2C 2,5 2,5");
        Bv b = SoDo("TĐ-1", "", "", "", new string[] { "MCB 2P 10A|Cu/XLPE/PVC 2x2,5+E2,5|TTBC|1 kW" }, false); b.Chu("CÁP CHỐNG CHÁY", -2, -45, 90, 2.5);
        k.Chu("DN-CAP dòng 'cáp chống cháy' rời ⇒ vào loại cáp", b.Doc().Lo[0]["CAP"], "Cu/XLPE/PVC chống cháy");
    }

    static void CongSuat(ThuKiem k)
    {
        string[] ca = { "0,093 kW|0,093", "0.093kw|0,093", "Pđ = 37 kW|37", "(15kW)|15", "51W|0,051", "2x18W|0,036", "7.5 KW|7,5", "1.125 kW|1,125", "P: 110kW|110" };
        foreach (string s in ca) { string[] c = s.Split('|'); k.Chu("DN-P " + c[0], MotLo("MCB 2P 10A", "2x2,5", c[0])["P"], c[1]); }
        k.Dung("DN-P 1.125 kW có lưu ý", SoDo("TĐ-1", "", "", "", new string[] { "MCB 2P 10A|2x2,5|TTBC|1.125 kW" }, false).Doc().LuuY.Any(s => s.Contains("1.125")));
        LoDien l = SoDo("TĐ-1", "", "", "", new string[] { "MCB 2P 10A|2x2,5|BƠM BÙ ÁP 1,5kW|" }, false).Doc().Lo[0];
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
        k.Dung("DN-BC trùng tên có lưu ý", q.LuuY.Any(s => s.Contains("TTBC 2")));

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
}
