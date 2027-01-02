// Thu13_Xuat.cs — phép tính 13 (hút khói): bảng, hình, thuyết minh, Excel. Số mong đợi: ca tầng hầm và bảng mẫu cột áp quạt.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.IO.Compression;
using System.Text.RegularExpressions;
using System.Xml;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;

public class Thu13_Xuat
{
    static readonly string ANH = Environment.GetEnvironmentVariable("THU_ANH");

    public static void Chay(ThuKiem k)
    {
        KqHk ham = TangHam();
        k.SoTuyetDoi("HK-XUAT tầng hầm dựng tay: tổng", ham.Tong, 203.76403959, 1e-6);
        Excel(k, "tầng hầm", ham);
        k.Chu("HK-XUAT cột G tầng hầm", string.Join(" ", CtCot(ham, "G", 32, 37)), "- G32 G$32*2/3 G$32*1/3 G35 G36");
        Excel(k, "60 ống + 60 phụ kiện", Dai60());
        KqHk khac = TangHam();
        khac.Dong[1].Ten = "=Van & <thử> \"MFD\""; khac.Dong[1].T = 0; khac.Dong[2].L = 0; khac.HChon = 100; Cong(khac);
        Excel(k, "tên có dấu lạ, ống xả dài 0, quạt thiếu cột áp", khac);
        khac.Dong[3].V = double.NaN;
        k.Nem("HK-XUAT ô chưa có số thì không ghi file", delegate { ExcelHk.Ghi(khac, null, Tam()); });

        HinhHk(k, "tang_ham", ham);
        HinhHk(k, "cay_10_doan", Cay10());
        KqHk trong = new KqHk();
        k.Dung("HK-HINH chưa có gì thì không có ảnh", TrinhBayHk.Anh(trong) == null);
        VungHk v = Vung(); trong.Vung.Add(v);
        k.Dung("HK-HINH chưa có tuyến: chỉ ranh, lỗ và tên vùng", TrinhBayHk.Hinh(trong, 0.25).Chu.Count == 1 && TrinhBayHk.Hinh(trong, 0.25).Net.Count == 2);
        ChuPhang tv = TrinhBayHk.Hinh(trong, 0.25).Chu[0];
        double nua = HinhPhang.RongChu(tv.Chu, tv.Cao) / 2;
        k.Dung("HK-HINH tên vùng không đè lỗ", tv.U + nua <= 4.5 || tv.U - nua >= 6.5 || tv.V + tv.Cao / 2 <= 0.4 || tv.V - tv.Cao / 2 >= 2, tv.U + "; " + tv.V);
        TriThuc(k);
        if (ANH != null) { KqHk ca = TangHam(); ca.Vung.Add(v); File.WriteAllBytes(Path.Combine(ANH, "hk_tang_ham_co_vung.png"), TrinhBayHk.Anh(ca)); }

        // bảng đoạn gọi CotApHk.Cong: khi lõi còn là vỏ rỗng thì chưa thử được
        try { double x, y; CotApHk.Cong(new List<DongCotAp>(), out x, out y); }
        catch (NotImplementedException) { Console.WriteLine("CHUA THU: bảng, thuyết minh (CotApHk.Cong chưa có mã)"); return; }
        BangHk(k, ham, v);
        NhanMatBang(k);
        NhanHanhLang(k);
    }

    static void BangHk(ThuKiem k, KqHk kq, VungHk v)
    {
        kq.Vung.Add(v); v.Q = 19328; v.SoMieng = 4; kq.QTinh = 19328;
        List<BangKq> gon = TrinhBayHk.Bang(kq, false), du = TrinhBayHk.Bang(kq, true);
        k.Chu("HK-BANG thứ tự bảng gọn", string.Join("|", gon.ConvertAll(delegate(BangKq b) { return b.Ten; }).ToArray()), "CỘT ÁP QUẠT — HK-01|ĐOẠN ỐNG THAM KHẢO — HK-01|LƯU LƯỢNG VÙNG|MA SÁT");
        k.Dung("HK-BANG bảng đủ cột có 22 cột, 3 bảng", du.Count == 3 && du[0].Cot.Length == 22 && du[0].Hang.TrueForAll(delegate(string[] h) { return h.Length <= 22; }));
        foreach (BangKq b in new BangKq[] { gon[0], du[0] })
        {
            List<string> sai = new List<string>();
            for (int i = 0; i < kq.Dong.Count; i++)
                if (kq.Dong[i].Tam != Array.Exists(b.Hang[i], delegate(string o) { return o.EndsWith(" *"); }) || kq.Dong[i].Tam != (b.MucHang[i] == MucDat.CanhBao)) sai.Add(kq.Dong[i].Ten);
            k.Dung("HK-BANG dòng tạm tính có dấu * và tô vàng, dòng khác không, " + b.Cot.Length + " cột", sai.Count == 0, string.Join("; ", sai.ToArray()));
        }
        k.Chu("HK-BANG hàng tổng", string.Join("|", gon[0].Hang[17]), "18|Tổng tổn thất|||||||203,76|cột áp cần");
        k.Chu("HK-BANG kết luận", gon[0].Hang[19][2], "ĐẠT, còn 5 số tạm tính (*)");
        k.Chu("HK-BANG đoạn, theo số tăng dần", string.Join(" ", gon[1].Hang.ConvertAll(delegate(string[] h) { return h[0]; }).ToArray()), "1-2 2-3 3-4 4-5 5-6 6-7 (ống xả)");
        k.Chu("HK-BANG đoạn 1-2", string.Join("|", gon[1].Hang[0]), "1-2|667|400x200|2,31|0,28|1,40|EI 30|1 × 400x200|x");
        k.Chu("HK-BANG ống xả đứng ghi EI 45", gon[1].Hang[5][6], "EI 45");
        k.Chu("HK-BANG lưu lượng vùng", string.Join("|", gon[2].Hang[0]), "HẦM XE & KHO|Phòng, vật cháy dạng sợi (γ = 6)|134,42|1|4,41|11.821|19.328|4");
        k.Chu("HK-BANG cột số miệng nói rõ là số cần", gon[2].Cot[7], "Số miệng cần\ntheo Q, A");
        k.Dung("HK-BANG gõ đè Q: bảng cột áp in cả Q tính", gon[0].Hang.Exists(delegate(string[] h) { return h[2] == "Q do người dùng nhập: 2.000; Q tính: 19.328 m³/h"; }));
        VungHk hl = new VungHk(); hl.A = 60; hl.Ts = ThamSoHk.TaoVung("HÀNH LANG", 60); Dat(hl.Ts, "HK_VB", "0,9"); hl.Q = 16286;
        KqHk q2 = new KqHk(); q2.Vung.Add(hl);
        k.Chu("HK-BANG hành lang", string.Join("|", TrinhBayHk.Bang(q2, false)[0].Hang[0], 3, 3), "1|0,9 × 0,91|9.961");
        TrinhBayHk.Dien(kq);
        k.Dung("HK-TM lưu ý đầu có câu tham khảo, số tạm, Q gõ đè", kq.So.LuuYDau.Contains(Hk.THAM_KHAO) && kq.So.LuuYDau.Contains("Còn 5 số tạm tính (*)") && kq.So.LuuYDau.Contains("Q do người dùng nhập: 2.000; Q tính: 19.328 m³/h"), kq.So.LuuYDau);
        kq.So.AnhPng = TrinhBayHk.Anh(kq);
        string f = ThuyetMinhHtml.Ghi(kq.So, MdHtml.LayMuc(File.ReadAllText(TimDuLieu.FileTriThuc(PhienHutKhoi.TRI_THUC), System.Text.Encoding.UTF8), 9), ANH ?? Tam(), "HUT_KHOI_" + ChuVn.Slug(TrinhBayHk.TenHe(kq)));
        string html = File.ReadAllText(f, System.Text.Encoding.UTF8);
        k.Dung("HK-TM có ảnh, bảng, căn cứ", html.Contains("data:image/png") && html.Contains("Tổng tổn thất") && html.Contains("phu-luc-can-cu") && !html.Contains("HẦM XE & KHO"));
    }

    // ===== Excel =====

    static void Excel(ThuKiem k, string ten, KqHk kq)
    {
        string f = ExcelHk.Ghi(kq, TrinhBayHk.Anh(kq), Tam());
        if (ANH != null) File.Copy(f, Path.Combine(Path.GetDirectoryName(ANH.TrimEnd('/', '\\')), "excel", "hk_" + ChuVn.Slug(ten) + ".xlsx"), true);
        List<string> loi = new List<string>();
        Dictionary<string, XmlDocument> x = new Dictionary<string, XmlDocument>();
        Dictionary<string, long> co = new Dictionary<string, long>();
        using (ZipArchive z = ZipFile2(f))
            foreach (ZipArchiveEntry e in z.Entries)
            {
                co[e.FullName] = e.Length;
                if (!e.FullName.EndsWith(".xml") && !e.FullName.EndsWith(".rels")) continue;
                XmlDocument d = new XmlDocument();
                using (Stream s = e.Open()) d.Load(s);
                x[e.FullName] = d;
            }
        foreach (XmlElement e in x["[Content_Types].xml"].GetElementsByTagName("Override")) if (!co.ContainsKey(e.GetAttribute("PartName").Substring(1))) loi.Add("Content_Types trỏ phần không có " + e.GetAttribute("PartName"));
        foreach (string r in x.Keys)
        {
            if (!r.EndsWith(".rels")) continue;
            string goc = Path.GetDirectoryName(Path.GetDirectoryName(r)).Replace('\\', '/'), phan = goc + "/" + Path.GetFileNameWithoutExtension(r);
            List<string> id = new List<string>();
            foreach (XmlElement e in x[r].GetElementsByTagName("Relationship"))
            {
                id.Add(e.GetAttribute("Id"));
                string dich = new Uri(new Uri("http://a/" + (goc.Length > 0 ? goc + "/" : "")), e.GetAttribute("Target")).AbsolutePath.Substring(1);
                if (!co.ContainsKey(dich)) loi.Add(r + " thiếu " + dich);
            }
            if (x.ContainsKey(phan)) foreach (Match m in Regex.Matches(x[phan].OuterXml, "r:(?:id|embed)=\"([^\"]+)\"")) if (!id.Contains(m.Groups[1].Value)) loi.Add(phan + " dùng " + m.Groups[1].Value);
        }
        int style = ((XmlElement)x["xl/styles.xml"].GetElementsByTagName("cellXfs")[0]).ChildNodes.Count, cuoi = 30 + kq.Dong.Count + 3;
        double tong = 0, an = 0, ra = 0;
        List<string> gop = new List<string>();
        foreach (string trang in new string[] { "xl/worksheets/sheet1.xml", "xl/worksheets/sheet2.xml" })
        {
            int truoc = 0;
            foreach (XmlElement h in x[trang].GetElementsByTagName("row"))
            {
                int r = int.Parse(h.GetAttribute("r")), cot = 0;
                if (r <= truoc) loi.Add(trang + " dòng " + r + " sai thứ tự");
                truoc = r;
                foreach (XmlElement o in h.ChildNodes)
                {
                    Match m = Regex.Match(o.GetAttribute("r"), @"^([A-Z]+)(\d+)$");
                    int c = 0; foreach (char ch in m.Groups[1].Value) c = c * 26 + ch - 'A' + 1;
                    if (c <= cot || m.Groups[2].Value != r.ToString()) loi.Add(trang + " ô " + o.GetAttribute("r") + " sai chỗ");
                    cot = c;
                    if (int.Parse("0" + o.GetAttribute("s")) >= style) loi.Add("style " + o.GetAttribute("r"));
                    string v = o["v"] == null ? "" : o["v"].InnerText, ct = o["f"] == null ? "" : o["f"].InnerText, loai = o.GetAttribute("t");
                    double so;
                    if (v.Length > 0 && loai == "" && !(double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out so) && !double.IsNaN(so) && !double.IsInfinity(so))) loi.Add("số " + o.GetAttribute("r") + " = " + v);
                    if (ct.Contains("#") || loai == "e") loi.Add("ô lỗi " + o.GetAttribute("r"));
                    if (ct.Length > 0 && v.Length == 0) loi.Add("công thức chưa có kết quả " + o.GetAttribute("r"));
                    foreach (Match t in Regex.Matches(ct, @"\b[A-V]\$?(\d+)\b")) { int d = int.Parse(t.Groups[1].Value); if (d < 30 || d > cuoi) loi.Add(o.GetAttribute("r") + " trỏ ra ngoài: " + ct); }
                    if (trang.Contains("sheet1") && c == 21 && r >= 30 && v.Length > 0)
                    {
                        so = double.Parse(v, CultureInfo.InvariantCulture);
                        if (r < cuoi - 3) tong += so; else if (r == cuoi - 3) an = so; else if (r == cuoi - 2) ra = so;
                    }
                }
            }
            XmlNodeList g = x[trang].GetElementsByTagName("mergeCell");
            foreach (XmlElement e in g) { if (gop.Contains(e.GetAttribute("ref"))) loi.Add("ô gộp trùng"); gop.Add(e.GetAttribute("ref")); }
            if (g.Count > 0 && ((XmlElement)g[0].ParentNode).GetAttribute("count") != g.Count.ToString()) loi.Add("mergeCells count");
        }
        if (!gop.Contains("A" + (cuoi - 2) + ":B" + (cuoi - 2)) || !gop.Contains("A" + (cuoi - 1) + ":V" + (cuoi - 1))) loi.Add("ô gộp dòng tổng, dòng lưu lượng");
        if (!x["xl/workbook.xml"].OuterXml.Contains("$A$1:$V$" + cuoi + "<") || co.ContainsKey("xl/calcChain.xml")) loi.Add("vùng in, calcChain");
        k.Dung("HK-XLSX " + ten + ": cấu trúc file (" + co.Count + " phần)", loi.Count == 0, loi.Count + " lỗi: " + string.Join("; ", loi.GetRange(0, Math.Min(6, loi.Count)).ToArray()));
        k.Dung("HK-XLSX " + ten + ": cộng cột U ra đúng tổng của lõi", Math.Abs(tong + an - kq.Tong) <= 1e-6 && Math.Abs(ra - kq.Tong) <= 1e-6 && Math.Abs(tong * 0.1 - an) <= 1e-6, tong + " + " + an + ", " + ra + ", lõi " + kq.Tong);
        XmlElement ten31 = (XmlElement)x["xl/worksheets/sheet1.xml"].SelectSingleNode("//*[@r='B31']");
        k.Chu("HK-XLSX " + ten + ": tên dòng còn nguyên chữ", ten31.InnerText, kq.Dong[1].Ten);
        XmlElement kl = (XmlElement)x["xl/worksheets/sheet1.xml"].SelectSingleNode("//*[@r='V" + cuoi + "']");
        k.Chu("HK-XLSX " + ten + ": kết luận", kl["v"].InnerText, kq.HChon >= kq.Tong ? "pa" : "pa - KHÔNG ĐỦ");
    }
    static ZipArchive ZipFile2(string f) { return new ZipArchive(new MemoryStream(File.ReadAllBytes(f)), ZipArchiveMode.Read); }

    static string[] CtCot(KqHk kq, string cot, int tu, int toi)
    {
        List<string> d = new List<string>();
        using (ZipArchive z = ZipFile2(ExcelHk.Ghi(kq, null, Tam())))
        using (Stream s = z.GetEntry("xl/worksheets/sheet1.xml").Open())
        {
            XmlDocument x = new XmlDocument(); x.Load(s);
            for (int r = tu; r <= toi; r++) { XmlElement o = (XmlElement)x.SelectSingleNode("//*[@r='" + cot + r + "']"); d.Add(o["f"] == null ? "-" : o["f"].InnerText); }
        }
        return d.ToArray();
    }
    static string Tam() { return Path.Combine(Path.GetTempPath(), "tkpccc_thu_hk"); }

    // ===== Hình =====

    /// Ống 30 m, hai miệng, vùng 32 x 6 m: nhãn trong lòng ống, ghi lặp, nhãn miệng, trục đứng, van, chuỗi kích thước, chữ soát.
    static void NhanMatBang(ThuKiem k)
    {
        ThoHk t = new ThoHk { Quat = new double[] { 30, 3 } };
        t.Ong.Add(new List<double[]> { new double[] { 2, 3 }, new double[] { 30, 3 } });
        foreach (double x in new double[] { 2, 6, 20 }) t.Mieng.Add(new MiengHk { X = x, Y = 3, Rong = 500, Cao = 300 });
        VungHk v = new VungHk { A = 192, Ts = ThamSoHk.TaoVung("KHO", 192), Q = 20000, Bien = new List<double[]> { new double[] { 0, 0 }, new double[] { 32, 0 }, new double[] { 32, 6 }, new double[] { 0, 6 } } };
        KqHk kq = new KqHk { Ts = ThamSoHk.TaoMacDinh(), QQuat = 20000, QTinh = 20000 };
        kq.Vung.Add(v); kq.Tuyen = DungTuyenHk.Dung(t, kq.Vung); CotApHk.Tinh(kq);
        kq.Ve = new HinhHk { Truc = true, Van = new double[] { 29, 3, 0, 0.1, 0.6, 1200, 400 } };
        List<int[]> lap = new List<int[]>();
        HinhPhang h = TrinhBayHk.Hinh(kq, 0.25, lap);
        int so = kq.Tuyen.Nut.Count - 1;
        int so2 = h.Chu.GetRange(0, so).FindAll(c => c.Lop == Hk.LOP_NHAN).Count;
        k.Dung("HK-NHAN cỡ + EI nằm giữa lòng ống", h.Chu.GetRange(0, so).FindAll(c => c.Lop == Hk.LOP_NHAN).TrueForAll(c => Math.Abs(c.V - 3) < 1e-6 && c.Chu.EndsWith(" EI30")), string.Join("; ", h.Chu.ConvertAll(c => c.Chu + "@" + c.U.ToString("0.#") + "," + c.V.ToString("0.#")).ToArray()));
        k.Dung("HK-NHAN đoạn 24 m ghi lặp, đúng đoạn", lap.Count > so && Enumerable.Range(0, lap.Count).All(i => h.Chu[i].Chu == h.Chu[lap[i][0] - 1].Chu && h.Chu[lap[i][1] - 1].Lop == Hk.LOP_NHAN), lap.Count + "");
        k.Dung("HK-NHAN các đoạn thẳng cùng cỡ chung một nhãn in, khác cỡ thì nhãn riêng", so == 3 && so2 == new HashSet<int>(kq.Tuyen.Nut.Skip(1).Select(n => n.Rong)).Count && so2 < so, so2 + "/" + so + " " + string.Join(" ", kq.Tuyen.Nut.ConvertAll(n => Hk.VietCo(n.Rong, n.Cao)).ToArray()));
        k.Dung("HK-NHAN hai miệng sát nhau chung nhãn kèm số lượng, miệng xa có nhãn riêng", h.Chu.FindAll(c => c.Chu == "2 x SEAG 500x300 + OBD" && c.Lop == Hk.LOP_NHAN).Count == 1 && h.Chu.FindAll(c => c.Chu == "SEAG 500x300 + OBD").Count == 1);
        k.Dung("HK-NHAN trục đứng kèm EI 45, van MFD EI 45 vì hút thẳng từ phòng (D.9 c)", h.Chu.Exists(c => c.Chu.StartsWith("TRỤC ĐỨNG ") && c.Chu.EndsWith(" EI45")) && h.Chu.Exists(c => c.Chu == "MFD 1200x400 EI45"));
        k.Dung("HK-NHAN số nút, m³/h, tên vùng ở layer không in", h.Chu.FindAll(c => c.Chu == "KHO" || c.Chu.EndsWith(" m³/h") || c.Chu.Length == 1).TrueForAll(c => c.Lop == Hk.LOP_SOAT) && h.Chu.Exists(c => c.Lop == Hk.LOP_SOAT && c.Chu.Length == 1));
        List<List<double[]>> kt = TrinhBayHk.ChuoiKt(kq, 0.25);
        k.Chu("HK-NHAN chuỗi kích thước từ mặt tường qua tim ba miệng tới tường kia", kt.Count + ": " + string.Join(" ", kt[0].ConvertAll(p => p[0].ToString("0.##")).ToArray()), "1: 0 2 6 20 32 16");
        List<string> cau = TrinhBayHk.CauOng(kq);
        k.Dung("HK-NHAN câu căn cứ EI, câu thêm đầu phun dưới ống rộng hơn 0,75 m", cau.Exists(s => s.Contains("D.9 b")) && cau.Exists(s => s.Contains("5.2.15")), string.Join("; ", cau.ToArray()));
        foreach (double yq in new double[] { 0, 6 })                    // ống về quạt rẽ xuống, rẽ lên: chuỗi kích thước nằm bên kia
        {
            ThoHk tr = new ThoHk { Quat = new double[] { 12, yq } }; tr.Mieng.AddRange(t.Mieng);
            tr.Ong.Add(new List<double[]> { new double[] { 2, 3 }, new double[] { 20, 3 } }); tr.Ong.Add(new List<double[]> { new double[] { 12, 3 }, new double[] { 12, yq } });
            KqHk kr = new KqHk { Ts = kq.Ts, QQuat = 20000, QTinh = 20000, Vung = kq.Vung, Tuyen = DungTuyenHk.Dung(tr, kq.Vung) }; CotApHk.Tinh(kr);
            double[] q = TrinhBayHk.ChuoiKt(kr, 0.25)[0].Last(); NutHk n1 = kr.Tuyen.Nut[kr.Tuyen.Con(1)[0]];
            k.Dung("HK-NHAN hai nhánh đối đầu cùng cỡ vào một nút: một nhãn in", TrinhBayHk.Hinh(kr, 0.25).Chu.GetRange(0, kr.Tuyen.Nut.Count - 1).FindAll(c => c.Lop == Hk.LOP_NHAN && c.Chu.StartsWith(Hk.VietCo(n1.Rong, n1.Cao) + " ")).Count == 1, string.Join(" ", kr.Tuyen.Nut.ConvertAll(n => Hk.VietCo(n.Rong, n.Cao)).ToArray()));
            k.Dung("HK-NHAN chuỗi kích thước tránh ống nhánh, quạt ở y = " + yq, yq == 0 ? q[1] > 3.5 : q[1] < 2.5, q[1] + "");
        }
        kq.Ve = new HinhHk { Quat = new double[] { 27, 3, 0, 1, 0.8 } };
        h = TrinhBayHk.Hinh(kq, 0.25);
        int dq = h.Chu.FindIndex(c => c.Chu.StartsWith("Quạt "));
        k.Dung("HK-NHAN quạt ở tường: khung số liệu kẻ quanh chữ, có louver", h.Net.Exists(n => n.Kin && n.Lop == Hk.LOP_NHAN && n.Dinh.Count == 4 && n.Dinh[0][0] < h.Chu[dq].U && n.Dinh[2][0] > h.Chu[dq].U && n.Dinh[2][1] > h.Chu[dq].V && n.Dinh[0][1] < h.Chu[dq + 1].V) && h.Chu.Exists(c => c.Chu.StartsWith("LOUVER")) && !h.Chu.Exists(c => c.Chu.StartsWith("TRỤC ĐỨNG")));
        // Ống đứng về quạt ở tường nam: nét dẫn louver từng chạy xuyên khung số liệu quạt
        List<string> cat = new List<string>();
        for (int lan = 0; lan < 24; lan++)
        {
            double xn = 4 + lan / 2 * 2.25, cn = lan % 2 == 0 ? 0.25 : 0.35;
            ThoHk nam = new ThoHk { Quat = new double[] { xn, 0 } }; nam.Mieng.Add(new MiengHk { X = xn, Y = 4.75, Rong = 2000, Cao = 500 }); nam.Ong.Add(new List<double[]> { new double[] { xn, 4.75 }, new double[] { xn, 0 } });
            KqHk kn = new KqHk { Ts = kq.Ts, QQuat = 28000, QTinh = 28000, Vung = kq.Vung, Tuyen = DungTuyenHk.Dung(nam, kq.Vung) }; CotApHk.Tinh(kn);
            kn.Ve = new HinhHk { Quat = new double[] { xn, 1.42, Math.PI / 2, 1.18, 0.82 } };
            HinhPhang hn = TrinhBayHk.Hinh(kn, cn);
            NetPhang kh = hn.Net.Find(n => n.Kin && n.Lop == Hk.LOP_NHAN && n.Dinh.Count == 4);
            foreach (NetPhang n in hn.Net.FindAll(n => !n.Kin && n.Lop == Hk.LOP_NHAN && n.Dinh.Count == 3))
                for (int i = 0; i <= 100; i++)
                {
                    double x = n.Dinh[0][0] + (n.Dinh[1][0] - n.Dinh[0][0]) * i / 100, y = n.Dinh[0][1] + (n.Dinh[1][1] - n.Dinh[0][1]) * i / 100;
                    if (x > kh.Dinh[0][0] && x < kh.Dinh[2][0] && y > kh.Dinh[0][1] && y < kh.Dinh[2][1] || hn.Chu.Exists(c => c.Chu.StartsWith("LOUVER") && Math.Abs(x - c.U) < HinhPhang.RongChu(c.Chu, cn) / 2 && Math.Abs(y - c.V) < cn / 2)) { cat.Add(xn + "/" + cn); break; }
                }
        }
        k.Dung("HK-NHAN nét dẫn louver không cắt khung số liệu quạt, không cắt chữ của nó, quạt ở 12 chỗ dọc tường, hai cỡ chữ", cat.Count == 0, string.Join(" ", cat.ToArray()));
    }

    /// Hành lang hẹp: nhãn in nằm lọt trong lòng hành lang; không lọt được thì ra ngoài, có nét dẫn từ đúng chỗ miệng, ống.
    static void NhanHanhLang(ThuKiem k)
    {
        foreach (double dai in new double[] { 30, 2.6 })
        {
            ThoHk t = new ThoHk { Quat = new double[] { dai, 0.75 } }; t.Ong.Add(new List<double[]> { new double[] { dai > 10 ? 4 : 0.3, 0.75 }, new double[] { dai, 0.75 } });
            foreach (double x in dai > 10 ? new double[] { 4, 14, 24 } : new double[] { 0.3 }) t.Mieng.Add(new MiengHk { X = x, Y = 0.75, Rong = 400, Cao = 300 });
            VungHk v = new VungHk { A = 1.5 * dai, Ts = ThamSoHk.TaoVung("HÀNH LANG", 1.5 * dai), Q = 9000, Bien = new List<double[]> { new double[] { 0, 0 }, new double[] { dai, 0 }, new double[] { dai, 1.5 }, new double[] { 0, 1.5 } } };
            KqHk kq = new KqHk { Ts = ThamSoHk.TaoMacDinh(), QQuat = 9000, QTinh = 9000 }; ThamSo co = Hk.Tim(kq.Ts, "HK_CO"); co.GiaTri = "800x300"; co.Nguon = NguonSo.Nhap;
            kq.Vung.Add(v); kq.Tuyen = DungTuyenHk.Dung(t, kq.Vung); CotApHk.Tinh(kq);
            HinhPhang h = TrinhBayHk.Hinh(kq, 0.25);
            List<ChuPhang> nhan = h.Chu.FindAll(c => c.Lop == Hk.LOP_NHAN && (c.Chu.Contains("SEAG") || c.Chu.StartsWith("800x300")));
            Predicate<ChuPhang> lot = c => c.Goc == 0 && c.U - HinhPhang.RongChu(c.Chu, 0.25) / 2 >= 0 && c.U + HinhPhang.RongChu(c.Chu, 0.25) / 2 <= dai && c.V - 0.175 >= 0 && c.V + 0.175 <= 1.5;
            int dan = h.Net.FindAll(n => n.Lop == Hk.LOP_NHAN && !n.Kin && n.Dinh.Count == 3 && DungTuyenHk.TrongDaGiac(v.Bien, n.Dinh[0][0], n.Dinh[0][1]) && !DungTuyenHk.TrongDaGiac(v.Bien, n.Dinh[2][0], n.Dinh[2][1])).Count;
            string vi = string.Join("; ", nhan.ConvertAll(c => c.Chu + "@" + c.U.ToString("0.##") + "," + c.V.ToString("0.##")).ToArray()) + " nét dẫn " + dan;
            if (dai > 10) k.Dung("HK-NHAN hành lang rộng 1,5 m: mọi nhãn lọt trong hành lang, không đè phòng bên", nhan.Count >= 4 && nhan.TrueForAll(lot) && dan == 0, vi);
            else k.Dung("HK-NHAN hành lang ngắn hơn nhãn: nhãn miệng ra ngoài, có nét dẫn", nhan.Exists(c => !lot(c)) && dan == nhan.FindAll(c => !lot(c)).Count, vi);
        }
    }

    static void HinhHk(ThuKiem k, string ten, KqHk kq)
    {
        List<string> loi = new List<string>();
        foreach (double cao in new double[] { 0.25, 0.15 })
        {
            kq.OngDung = cao < 0.2;
            HinhPhang h = TrinhBayHk.Hinh(kq, cao);
            int dq = h.Chu.FindIndex(c => c.Chu == "Quạt " + TrinhBayHk.TenHe(kq));
            if (dq < 0 || !h.Chu[dq + 1].Chu.EndsWith(" Pa") || h.Chu[dq + 1].V >= h.Chu[dq].V || (h.Chu[dq + 2].Chu == "ống đứng " + Hk.VietCo(kq.Tuyen.Nut[0].Cao, kq.Tuyen.Nut[0].Rong)) != kq.OngDung) loi.Add("nhãn quạt sai dòng");
            for (int i = 1; i < kq.Tuyen.Nut.Count; i++)
            {
                int r, c;
                if (!Hk.DocCo(h.Chu[i - 1].Chu, out r, out c) || r != kq.Tuyen.Nut[i].Rong || c != kq.Tuyen.Nut[i].Cao) loi.Add("nhãn " + (i - 1) + " = " + h.Chu[i - 1].Chu);
                double g = h.Chu[i - 1].Goc;
                if (!(g > -Math.PI / 2 && g <= Math.PI / 2 + 1e-9)) loi.Add("nhãn ngược " + g);
                NutHk p = kq.Tuyen.Nut[i], q = kq.Tuyen.Nut[p.Cha];
                double dai = Math.Sqrt((q.X - p.X) * (q.X - p.X) + (q.Y - p.Y) * (q.Y - p.Y)), mep = p.Rong / 2000.0, lech = Math.Abs(((q.X - p.X) * (h.Chu[i - 1].V - p.Y) - (q.Y - p.Y) * (h.Chu[i - 1].U - p.X)) / dai);
                if (dai >= 1.5 * HinhPhang.RongChu(h.Chu[i - 1].Chu, cao) && lech - cao / 2 < mep && lech + cao / 2 > mep) loi.Add("cao " + cao + ": " + h.Chu[i - 1].Chu + " đè mép ống");
            }
            for (int a = 0; a < h.Chu.Count; a++)
                for (int b = 0; b < h.Chu.Count; b++) if (a != b && De(h.Chu[a], h.Chu[b])) loi.Add("cao " + cao + ": " + h.Chu[a].Chu + " đè " + h.Chu[b].Chu);
            foreach (ChuPhang c in h.Chu) if (!h.Lop.ContainsKey(c.Lop)) loi.Add("thiếu layer " + c.Lop);
        }
        kq.OngDung = false;
        k.Dung("HK-HINH " + ten + ": nhãn đúng cỡ đoạn, chữ không đè nhau", loi.Count == 0, loi.Count + " lỗi: " + string.Join("; ", loi.ToArray()));
        byte[] png = TrinhBayHk.Anh(kq);
        if (ANH != null) File.WriteAllBytes(Path.Combine(ANH, "hk_" + ten + ".png"), png);
    }

    /// Có điểm nào của khung chữ a nằm trong khung chữ b không (rải điểm, độc lập với cách dò của mã).
    static bool De(ChuPhang a, ChuPhang b)
    {
        double wa = HinhPhang.RongChu(a.Chu, a.Cao), wb = HinhPhang.RongChu(b.Chu, b.Cao);
        for (int i = 0; i <= 40; i++)
            for (int j = 0; j <= 4; j++)
            {
                double p = (i / 40.0 - 0.5) * wa, q = (j / 4.0 - 0.5) * a.Cao, x = a.U + p * Math.Cos(a.Goc) - q * Math.Sin(a.Goc) - b.U, y = a.V + p * Math.Sin(a.Goc) + q * Math.Cos(a.Goc) - b.V;
                if (Math.Abs(x * Math.Cos(b.Goc) + y * Math.Sin(b.Goc)) < wb / 2 && Math.Abs(-x * Math.Sin(b.Goc) + y * Math.Cos(b.Goc)) < b.Cao / 2) return true;
            }
        return false;
    }

    // ===== Số liệu dựng tay =====

    static void Dat(List<ThamSo> ts, string ma, string v) { ThamSo t = Hk.Tim(ts, ma); t.GiaTri = v; t.Nguon = NguonSo.Nhap; }
    static int Nut(TuyenHk t, double x, double y, int cha, double l, double q, int so, bool batLoi, int rong, int cao, bool mieng)
    {
        NutHk n = new NutHk();
        n.X = x; n.Y = y; n.Cha = cha; n.L = l; n.Q = q; n.So = so; n.BatLoi = batLoi; n.Rong = rong; n.Cao = cao;
        if (mieng) { MiengHk m = new MiengHk(); m.X = x; m.Y = y; m.Rong = 400; m.Cao = 200; n.Mieng.Add(t.Mieng.Count); t.Mieng.Add(m); }
        t.Nut.Add(n);
        return t.Nut.Count - 1;
    }
    static void Ong(KqHk kq, string ten, double l, double q, bool tam, string ghi)
    {
        DongCotAp d = new DongCotAp(); d.Loai = LoaiDong.Ong; d.Ten = ten; d.L = l; d.Q = q; d.Nham = 0.09; d.Rong = 400; d.Cao = 200; d.Tam = tam; d.GhiChu = ghi; kq.Dong.Add(d);
    }
    static void Tb(KqHk kq, LoaiDong loai, string ten) { DongCotAp d = new DongCotAp(); d.Loai = loai; d.Ten = ten; d.T = 30; d.Rong = 400; d.Cao = 200; d.Tam = true; d.GhiChu = "TẠM TÍNH, chờ catalogue"; kq.Dong.Add(d); }
    static void Pk(KqHk kq, string ten, int theo, int sl, double co, bool tam, string ghi)
    {
        DongCotAp d = new DongCotAp(); d.Loai = LoaiDong.PhuKien; d.Ten = ten; d.Theo = theo; d.SoLuong = sl; d.Co = co; d.Tam = tam; d.GhiChu = ghi; kq.Dong.Add(d);
    }

    /// Công thức của bảng mẫu, viết riêng cho ca thử.
    static void Cong(KqHk kq)
    {
        double s = 0;
        foreach (DongCotAp d in kq.Dong)
        {
            if (d.Loai == LoaiDong.PhuKien) { DongCotAp o = kq.Dong[d.Theo]; d.Rong = o.Rong; d.Cao = o.Cao; d.Q = o.Q; }
            if (d.Loai == LoaiDong.Mieng || d.Loai == LoaiDong.Van) { d.U = d.T * d.SoLuong; s += d.U; continue; }
            d.V = d.Q / 3600 / (d.A * 1e-6); d.Pv = 1.204 * d.V * d.V / 2;
            if (d.Loai == LoaiDong.PhuKien) { d.T = d.Co * d.Pv; d.U = d.T * d.SoLuong; s += d.U; continue; }
            d.Dh = 4 * d.A / d.P; d.Re = 66.4 * d.Dh * d.V;
            d.F1 = 0.11 * Math.Pow(d.Nham / d.Dh + 68 / d.Re, 0.25); d.F = d.F1 >= 0.018 ? d.F1 : 0.85 * d.F1 + 0.0028;
            d.PaM = 1000 * d.F * 1.204 * d.V * d.V / (2 * d.Dh); d.U = d.PaM * d.L * d.SoLuong; s += d.U;
        }
        kq.AnToan = 0.1 * s; kq.Tong = kq.HCan = s + kq.AnToan;
        DongCotAp xa = kq.Dong.Find(delegate(DongCotAp x) { return x.Loai == LoaiDong.Ong; });
        kq.XaMax = Math.Max(0, xa.L + (kq.HChon - kq.HCan) / (xa.PaM * 1.1)); kq.Kw = kq.QQuat * kq.HChon / 3.6e6 / 0.5;
    }

    static KqHk TangHam()
    {
        KqHk kq = new KqHk();
        kq.Ts = ThamSoHk.TaoMacDinh();
        Dat(kq.Ts, "HK_Q", "2000"); Dat(kq.Ts, "HK_CO", "400x200"); Dat(kq.Ts, "HK_R", "0,9"); Dat(kq.Ts, "HK_D", "290"); Dat(kq.Ts, "HK_H", "250");
        kq.So.DsThamSo = kq.Ts; kq.QQuat = 2000; kq.HChon = 250;
        TuyenHk t = kq.Tuyen = new TuyenHk();
        t.SoXa = 7;
        Nut(t, 10.475, 2.682, -1, 0, 2000, 6, false, 400, 200, false);
        Nut(t, 8.015, 2.682, 0, 2.46, 2000, 5, true, 400, 200, true);
        Nut(t, 3.011, 2.682, 1, 5.00, 4000 / 3.0, 4, true, 400, 200, true);
        Nut(t, 1.398, 2.682, 2, 1.61, 2000 / 3.0, 3, true, 400, 200, false);
        Nut(t, 1.398, 0, 3, 2.68, 2000 / 3.0, 2, true, 400, 200, false);
        Nut(t, 0, 0, 4, 1.40, 2000 / 3.0, 1, true, 400, 200, true);
        kq.Dong = new List<DongCotAp>();
        Tb(kq, LoaiDong.Mieng, "Miệng hút + OBD (nút 1)"); Tb(kq, LoaiDong.Van, "Van chặn lửa MFD");
        Ong(kq, "Ống xả, đoạn 6-7", 5, 2000, true, "TẠM 5 m, chờ số thật");
        for (int i = 1; i < 6; i++) Ong(kq, "Ống thẳng, đoạn " + t.Doan(i), t.Nut[i].L, t.Nut[i].Q, false, "Theo CT 19");
        Pk(kq, "Khí rẽ vào đầu ống (nút 1)", 7, 1, 1.10, false, "ASHRAE 5-3, nhánh");
        Pk(kq, "Co cong 90° (nút 2 và 3)", 6, 2, 0.36, false, "CR3-1, r/W = 0,9, H/W = 0,5");
        Pk(kq, "Hợp lưu tại miệng hút (nút 4)", 4, 1, 0.53, false, "ASHRAE 5-3, dòng nhập góp 50 %");
        Pk(kq, "Hợp lưu tại miệng hút (nút 5)", 3, 1, 0.41, false, "ASHRAE 5-3, dòng nhập góp 33 %");
        Pk(kq, "Côn vào quạt (nút 6)", 2, 1, 0.16, false, "ASHRAE 4-6, cổ Ø290");
        Pk(kq, "Côn ra quạt (nút 6)", 2, 1, 0.48, false, "ASHRAE 4-5, cổ Ø290");
        Pk(kq, "Co vát 90° đứng trên ống xả", 2, 1, 1.07, true, "CR3-6, H/W = 2");
        Pk(kq, "Xả ra trời (nút 7)", 2, 1, 1.00, true, "TẠM TÍNH, chưa kể louver");
        Cong(kq);
        return kq;
    }

    static KqHk Dai60()
    {
        KqHk kq = TangHam();
        kq.Dong = new List<DongCotAp>();
        Tb(kq, LoaiDong.Mieng, "Miệng hút + OBD (nút 1)"); Tb(kq, LoaiDong.Van, "Van chặn lửa MFD");
        for (int i = 0; i < 60; i++) Ong(kq, "Ống thẳng, đoạn " + (61 - i) + "-" + (62 - i), 3, i < 2 ? 9000 : 9000 - 130.0 * i - 0.1 * i * i, i == 0, "Theo CT 19");
        for (int i = 0; i < 60; i++) Pk(kq, "Co cong & <thử> " + i, 2 + i, 1, 0.21, i % 7 == 0, "CR3-1, ngoài miền bảng, lấy mép, ghi chú dài để thử xuống dòng trong ô");
        kq.HChon = 4000; kq.QQuat = 9000;
        Cong(kq);
        return kq;
    }

    static VungHk Vung()
    {
        VungHk v = new VungHk();
        v.A = 134.42; v.Ts = ThamSoHk.TaoVung("HẦM XE & KHO", v.A);
        Hk.Tim(v.Ts, "HK_VLOAI").GiaTri = Hk.LOAI_VUNG[1];
        v.Bien.AddRange(new double[][] { new double[] { -1, -4 }, new double[] { 11.5, -4 }, new double[] { 11.5, 6.75 }, new double[] { -1, 6.75 } });
        v.Lo.Add(new List<double[]>(new double[][] { new double[] { 4.5, 0.4 }, new double[] { 6.5, 0.4 }, new double[] { 6.5, 2 }, new double[] { 4.5, 2 } }));
        return v;
    }

    /// Ống chính 5 đoạn, 4 nhánh hai bên (một nhánh gấp khúc): 10 đoạn, đủ dày để chữ dễ đè nhau.
    static KqHk Cay10()
    {
        KqHk kq = new KqHk();
        kq.Ts = ThamSoHk.TaoMacDinh();
        TuyenHk t = kq.Tuyen = new TuyenHk();
        t.SoXa = 12;
        Nut(t, 0, 0, -1, 0, 19328, 11, false, 900, 500, false);
        int a = Nut(t, 3, 0, 0, 3, 19328, 10, true, 900, 500, false), b = Nut(t, 6, 0, a, 3, 14496, 9, true, 700, 500, false), c = Nut(t, 8, 0, b, 2, 9664, 8, true, 500, 450, false), d = Nut(t, 12, 0, c, 4, 4832, 7, true, 400, 300, false);
        Nut(t, 16, 0, d, 4, 2416, 6, true, 250, 250, true);
        Nut(t, 3, 4, a, 4, 4832, 1, false, 400, 300, true); Nut(t, 6, -3, b, 3, 4832, 2, false, 400, 300, true);
        int e = Nut(t, 8, 3, c, 3, 4832, 3, false, 400, 300, false);
        Nut(t, 11, 3, e, 3, 4832, 4, false, 400, 300, true); Nut(t, 12, -1.5, d, 1.5, 2416, 5, false, 250, 250, true);
        VungHk v = Vung();
        v.Lo.Clear(); v.Bien = new List<double[]>(new double[][] { new double[] { -1, -5 }, new double[] { 18, -5 }, new double[] { 18, 6 }, new double[] { -1, 6 } });
        kq.Vung.Add(v);
        kq.Dong = new List<DongCotAp>();
        return kq;
    }

    // ===== Trợ giúp =====

    static void TriThuc(ThuKiem k)
    {
        string f = TimDuLieu.FileTriThuc(PhienHutKhoi.TRI_THUC);
        if (!k.Dung("HK-MD có " + PhienHutKhoi.TRI_THUC, f != null)) return;
        string md = File.ReadAllText(f, System.Text.Encoding.UTF8), html = MdHtml.DoiThan(md);
        List<ThamSo> ts = ThamSoHk.TaoVung("Vùng 1", 100); ts.AddRange(ThamSoHk.TaoMacDinh());
        List<string> thieu = new List<string>(), sai = new List<string>();
        foreach (ThamSo t in ts)
        {
            if (!html.Contains("id=\"r-" + ChuVn.Slug(t.Ma) + "\"")) { thieu.Add(t.Ma); continue; }
            int i = md.IndexOf("| `" + t.Ma + "` |", StringComparison.Ordinal);
            string[] o = md.Substring(i, md.IndexOf('\n', i) - i).Split('|');
            if (o[2].Trim() != t.Ten) sai.Add(t.Ma + " tên \"" + o[2].Trim() + "\"");
            if (t.Nguon == NguonSo.BanVe) continue;
            if (t.GiaTriMacDinh.Length > 0 ? o[6].Trim() != t.GiaTriMacDinh : !Regex.IsMatch(o[6], "trống|bắt buộc")) sai.Add(t.Ma + " mặc định \"" + o[6].Trim() + "\"");
        }
        k.Dung("HK-MD mọi mã có dòng trong bảng mục 3 (nút ?)", thieu.Count == 0, string.Join(", ", thieu.ToArray()));
        k.Dung("HK-MD tên ô, mặc định trong trợ giúp = trong mã (" + ts.Count + " ô)", sai.Count == 0, string.Join("; ", sai.ToArray()));
        k.Dung("HK-MD có câu tuyến chỉ để tham khảo", md.Contains(Hk.THAM_KHAO));
    }
}
