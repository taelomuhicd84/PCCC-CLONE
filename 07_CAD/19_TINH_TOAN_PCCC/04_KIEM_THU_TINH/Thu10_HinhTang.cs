// Thu10_HinhTang.cs — sơ đồ nguyên lý chữa cháy nước phân tầng (HinhTang.cs, thuần): mọi tổ hợp số trục, van báo động, cỡ vòng, tủ, giảm áp, trạm bơm, hướng đầu phun
// đều không có ký hiệu, chữ, ống đè nhau. Đặt biến HINHTANG_PNG = thư mục ⇒ ghi ảnh vài ca để xem bằng mắt.
using System;
using System.Collections.Generic;
using System.Drawing;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class Thu10_HinhTang
{
    public static void Chay(ThuKiem k)
    {
        int so = 0; SortedDictionary<string, int> sai = new SortedDictionary<string, int>();
        foreach (int n in new int[] { 1, 2 }) foreach (int bd in new int[] { 0, 1, 2 }) foreach (int dn in new int[] { 0, 50, 100 }) foreach (int tu in new int[] { 0, 1, 2, 9 }) foreach (int fs in new int[] { 0, 1 })
            foreach (bool ga in new bool[] { false, true }) foreach (int them in new int[] { -1, 0, 2 }) foreach (int kieu in new int[] { 0, 1, 2, 3, 4, 7 }) for (int mot = 0; mot < (n == 2 && bd == 0 ? 2 : 1); mot++)
            {
                if (bd > n || kieu + tu == 0 || fs > 0 && bd == 0) continue;
                SoDoCc s = new SoDoCc(); s.BdTram = mot; s.Truc = n == 1 ? new int[] { 150 } : new int[] { 150, 125 }; s.GiamAp = ga; if (them >= 0) s.Bom = Bom(n, bd == 0 && kieu > 0, them);
                if (mot == 1 && them >= 0) { s.Bom.Ra[1].BaoDong = false; s.Bom.Ra[1].MotChieu = true; }
                for (int i = 0; i < 2; i++) s.Tang.Add(Tang("TẦNG " + (i + 1), i * 4200, (kieu & 1) > 0 ? 1200 : 0, (kieu & 2) > 0 ? 300 : 0, (kieu & 4) > 0 ? 7 : 0, tu, dn, bd));
                foreach (TangCc q in s.Tang) q.Fs = fs;
                s.Tang.Add(Tang("TẦNG KỸ THUẬT MÁI", 8400, 0, 0, 0, 0, 0, 0)); so++;
                Kiem(HinhBom.Phang(s), sai);
            }
        string ds = ""; foreach (KeyValuePair<string, int> q in sai) ds += q.Value + " lần " + q.Key + "; ";
        k.Dung("HT " + so + " tổ hợp: ký hiệu, chữ, ống không đè nhau", so > 1000 && ds == "", ds);

        SoDoCc a = new SoDoCc(); a.Truc = new int[] { 100, 100 }; a.Bom = Bom(2, true, 0);
        a.Tang.Add(Tang("TẦNG 1", 0, 12, 3, 0, 5, 80, 0)); a.Tang.Add(Tang("TẦNG 2", 4200, 0, 0, 0, 1, 0, 0)); a.Tang.Add(Tang("MÁI", 8400, 0, 0, 0, 0, 0, 0));
        HinhPhang h = Anh("hai_tang", a);
        // kể cả một ký hiệu trong bảng ký hiệu
        k.Chu("HT đủ ký hiệu: 2 công tắc dòng chảy, 4 đầu lên, 3 đầu xuống, 3 + 1 tủ, 2 van xả khí trục + 1 ở ống góp trạm bơm, 2 van báo động", Dem(h, "CONG_TAC_DONG", "DAU_LEN", "DAU_XUONG", "TU_1", "VAN_XA_KHI", "VAN_BAO_DONG"), "3 5 4 5 4 3");
        // mặt bằng có họng tiếp nước vào vòng, van xả khí, đồng hồ áp ở cuối vòng, van cổng thứ hai sau van báo động: hình vẽ đúng chỗ đó
        KhoiPhang xa = h.Khoi.Find(q => q.Ten == "VAN_KHOA" && Math.Abs(q.V - HinhBom.GocY - 9) < 1e-6); int gs = h.Khoi.FindAll(q => q.Ten == "VAN_GIAM_SAT").Count;
        a.Tang[0].Bd = 2; a.Tang[0].Osy = 4; a.Tang[0].Xk = a.Tang[0].DhAp = a.Tang[0].Tiep = 1; a.Bom = Bom(2, false, 0); HinhPhang mb = Anh("theo_mat_bang", a); SortedDictionary<string, int> de = new SortedDictionary<string, int>(); Kiem(mb, de);
        k.Dung("HT ống xả ở cuối vòng (5.5.7)", xa != null && xa.U > 390);
        k.Dung("HT theo mặt bằng: họng tiếp nước vào vòng, một van xả khí, đồng hồ áp, thêm hai van cổng sau van báo động, không đè", de.Count == 0 && mb.Khoi.FindAll(q => q.Ten == "VAN_GIAM_SAT").Count == gs + 2 && mb.Khoi.Exists(q => q.Ten == "HONG_TIEP_TU" && q.U > HinhBom.GocX + 32) && mb.Khoi.Exists(q => q.Ten == "VAN_XA_KHI" && q.U > 390) && mb.Khoi.Exists(q => q.Ten == "DONG_HO" && q.U > 390), string.Join("; ", new List<string>(de.Keys)) + " " + mb.Khoi.FindAll(q => q.Ten == "VAN_GIAM_SAT").Count + " " + gs);
        a.Tang[0].Bd = a.Tang[0].Osy = a.Tang[0].Xk = a.Tang[0].DhAp = a.Tang[0].Tiep = 0;
        k.Dung("HT cao độ, số lượng, họng tiếp nước", Co(h, "±0.000") && Co(h, "+4.200") && Co(h, "ĐẦU PHUN HƯỚNG LÊN: 12") && Co(h, "TỦ CHỮA CHÁY: 5") && Co(h, "HỌNG TIẾP NƯỚC CHO XE CHỮA CHÁY"));
        a.Tang[0].Bd = 2; a.Bom = Bom(2, false, 0); h = Anh("van_bao_dong_tang", a);
        k.Chu("HT mọi tầng có đầu phun có van báo động: vẽ ở tầng, không công tắc dòng chảy", Dem(h, "CONG_TAC_DONG", "VAN_BAO_DONG"), "0 3");
        a.Tang[0].Fs = 1; h = Anh("van_bao_dong_cong_tac", a);
        k.Chu("HT tầng có cả van báo động và công tắc dòng chảy: vẽ cả hai", Dem(h, "CONG_TAC_DONG", "VAN_BAO_DONG"), "3 3"); a.Tang[0].Fs = 0;
        a.Tang[0].DnVong = 50; h = HinhBom.Phang(a); int treo50 = TuTreo(h); a.Tang[0].DnVong = 65; h = HinhBom.Phang(a);
        k.Dung("HT tủ treo dưới vòng từ DN65, vòng nhỏ hơn thì lấy nước từ trục (H.2.15)", treo50 == 0 && TuTreo(h) == 3, treo50 + " " + TuTreo(h));
        a.Bom = null; a.Tang[0].Bd = 0; a.BdTram = 1; h = Anh("khong_bom", a);
        k.Dung("HT không có trạm bơm: chân trục ghi TỪ TRẠM BƠM, trục hai van một chiều", Co(h, "TỪ TRẠM BƠM") && !Co(h, "BỂ NƯỚC NGẦM PCCC") && Dem(h, "VAN_BAO_DONG") == "2", Dem(h, "VAN_BAO_DONG"));
        a.Tang.RemoveAt(0); a.Truc = new int[] { 65 }; h = Anh("chi_tu", a);
        k.Chu("HT chỉ có tủ: không vòng, không xả, không van báo động", Dem(h, "VAN_BAO_DONG", "CONG_TAC_DONG", "TU_1") + (Co(h, "DN50 XẢ VỀ HỐ GA GẦN NHẤT") ? " xả" : ""), "0 0 2");

        // H.2.11: nhà chỉ có tủ, hai trục: tủ chia cho cả hai, hai trục lên cùng tầng cao nhất; H.2.17: số tủ một nhánh cụt
        SoDoCc c = new SoDoCc(); c.Truc = new int[] { 80, 80 }; c.Bom = Bom(2, false, 0);
        c.Tang.Add(Tang("TẦNG 1", 0, 0, 0, 0, 3, 0, 0)); c.Tang.Add(Tang("TẦNG 2", 4200, 0, 0, 0, 2, 0, 0)); h = Anh("chi_tu_hai_truc", c);
        List<KhoiPhang> xk = h.Khoi.FindAll(q => q.Ten == "VAN_XA_KHI" && q.U > HinhBom.GocX - 1); int vanTang = h.Khoi.FindAll(q => q.Ten == "VAN_KHOA" && q.V > HinhBom.GocY).Count;
        k.Dung("HT chỉ có tủ, hai trục: mỗi tầng hai nhánh có van khoá, hai trục cùng lên tầng trên", vanTang == 4 && xk.Count == 3 && xk[0].V == xk[1].V && xk[0].V > HinhBom.GocY + c.Buoc, vanTang + " " + xk.Count + " " + xk[0].V + " " + xk[1].V);
        // mặt bằng có van xả khí ở cuối vòng thì trục 2 hết ở cạnh dưới vòng: cạnh trên không còn gì để vượt
        SoDoCc mt = new SoDoCc(); mt.Truc = new int[] { 100, 100 }; mt.Tang.Add(Tang("TẦNG 1", 0, 12, 3, 0, 3, 80, 0)); int cau = Cau(HinhBom.Phang(mt)); mt.Tang[0].Xk = 1;
        k.Chu("HT nhánh chỉ vẽ cầu vượt ở chỗ có trục đi qua", cau + " " + Cau(Anh("mot_tang_van_xa_khi", mt)), "1 0");
        TangCc nhieu = Tang("T", 0, 0, 0, 0, 12, 0, 0), treo = Tang("T", 0, 9, 0, 0, 12, 65, 0);
        k.Chu("HT số tủ trên một nhánh cụt: hai trục chia đôi, treo dưới vòng thì không có nhánh cụt", c.TuMotNhanh(nhieu) + " " + c.TuMotNhanh(treo), "6 0");
    }

    static HinhPhang Anh(string ten, SoDoCc s)
    {
        HinhPhang h = HinhBom.Phang(s); string t = Environment.GetEnvironmentVariable("HINHTANG_PNG");
        if (!string.IsNullOrEmpty(t)) System.IO.File.WriteAllBytes(System.IO.Path.Combine(t, ten + ".png"), VeGdi.Png(h, 3000, 3000));
        return h;
    }
    static int Cau(HinhPhang h) { int so = 0; foreach (NetPhang n in h.Net) so += n.Dinh.FindAll(d => d[2] != 0).Count; return so; }
    static int TuTreo(HinhPhang h) { return h.Khoi.FindAll(q => q.Ten == "TU_1" && Math.Abs(q.V - HinhBom.GocY - 9) < 1e-6).Count; }
    static string Dem(HinhPhang h, params string[] ten) { return string.Join(" ", Array.ConvertAll(ten, t => h.Khoi.FindAll(q => q.Ten == t).Count.ToString())); }
    static bool Co(HinhPhang h, string chu) { return h.Chu.Exists(c => c.Chu == chu); }

    static TangCc Tang(string ten, double cot, int len, int xuong, int ngang, int tu, int dn, int bd)
    {
        TangCc t = new TangCc(); t.Ten = ten; t.Cot = cot; t.Len = len; t.Xuong = xuong; t.Ngang = ngang; t.Tu = tu; t.DnVong = dn; t.Bd = bd; return t;
    }
    static SoLieuBom Bom(int n, bool bd, int them)
    {
        SoLieuBom s = new SoLieuBom(); s.Bom = new BomChon(); s.Bom.Q = 20; s.Bom.H = 65; s.Bom.QBu = 2; s.Bom.HBu = 75; s.Bom.VBe = 72; s.DnHut = 150; s.DnDay = 100; s.DnGop = 150; s.DnBu = 50; s.HutTuChon = true;
        string[] ten = { "Trục 1", "Trục 2", "Ra họng nước chữa cháy trong nhà", "Ra hệ thống chữa cháy ngoài nhà" };
        for (int i = 0; i < n + them; i++) { RaBom r = new RaBom(); r.Ten = ten[i < n ? i : i - n + 2]; r.Dn = 100; r.BaoDong = bd && i < n; s.Ra.Add(r); }
        return s;
    }

    static void Sai(SortedDictionary<string, int> d, string s) { int c; d.TryGetValue(s, out c); d[s] = c + 1; }
    static void Kiem(HinhPhang h, SortedDictionary<string, int> sai)
    {
        List<RectangleF> kh = h.Khoi.ConvertAll<RectangleF>(x => HopKhoi(x, false)), ch = h.Chu.ConvertAll<RectangleF>(HopChu);
        for (int i = 0; i < kh.Count; i++) for (int j = 0; j < i; j++) if (kh[i].IntersectsWith(kh[j])) Sai(sai, h.Khoi[i].Ten + " đè " + h.Khoi[j].Ten);
        for (int i = 0; i < ch.Count; i++)
        {
            for (int j = 0; j < i; j++) if (ch[i].IntersectsWith(ch[j])) Sai(sai, "'" + h.Chu[i].Chu + "' đè '" + h.Chu[j].Chu + "'");
            for (int j = 0; j < kh.Count; j++) if (ch[i].IntersectsWith(kh[j])) Sai(sai, "'" + h.Chu[i].Chu + "' đè " + h.Khoi[j].Ten);
            foreach (NetPhang n in h.Net) if (!(n.Lop.Contains("_BOM_") && h.Chu[i].Lop.Contains("_BOM_")) && CatNet(ch[i], n)) Sai(sai, "'" + h.Chu[i].Chu + "' đè nét " + n.Lop);
        }
        for (int j = 0; j < kh.Count; j++)
        {
            RectangleF r = HopKhoi(h.Khoi[j], true); r.Inflate(-0.25f, -0.25f);
            foreach (NetPhang n in h.Net) if (!(n.Lop.Contains("_BOM_") && h.Khoi[j].Lop.Contains("_BOM_")) && CatNet(r, n)) Sai(sai, h.Khoi[j].Ten + " bị nét đè " + n.Lop); // trạm bơm đã soát ở Thu10_HinhBom
        }
        List<double[]> ong = new List<double[]>(); // ống cắt ống phải có nét cầu
        foreach (NetPhang n in h.Net) if (n.Lop.StartsWith("PCCC_TT_SD_ONG_")) for (int i = 0; i + 1 < n.Dinh.Count; i++) if (n.Dinh[i][2] == 0) ong.Add(new double[] { n.Dinh[i][0], n.Dinh[i][1], n.Dinh[i + 1][0], n.Dinh[i + 1][1] });
        for (int i = 0; i < ong.Count; i++) for (int j = 0; j < i; j++)
            if (Phia(ong[i], ong[j][0], ong[j][1]) * Phia(ong[i], ong[j][2], ong[j][3]) < -1e-9 && Phia(ong[j], ong[i][0], ong[i][1]) * Phia(ong[j], ong[i][2], ong[i][3]) < -1e-9) Sai(sai, "ống cắt ống không có nét cầu");
    }

    static RectangleF HopKhoi(KhoiPhang k, bool than) // than: van báo động chỉ tính tới mặt bích trên, ống phụ cao hơn nằm cạnh ống chính
    {
        double[] b = (double[])KyHieuSd.Lay(k.Ten).Hop.Clone(); if (than && k.Ten == "VAN_BAO_DONG") b[3] = 9.714; double[] p = KyHieuSd.Dat(k, b[0], b[1]), q = KyHieuSd.Dat(k, b[2], b[3]);
        return RectangleF.FromLTRB((float)Math.Min(p[0], q[0]), (float)Math.Min(p[1], q[1]), (float)Math.Max(p[0], q[0]), (float)Math.Max(p[1], q[1]));
    }
    static RectangleF HopChu(ChuPhang c)
    {
        double w = HinhPhang.RongChu(c.Chu, c.Cao), h = c.Cao;
        return Math.Abs(Math.Sin(c.Goc)) > 0.5 ? new RectangleF((float)(c.U - h / 2), (float)(c.V - w / 2), (float)h, (float)w) : new RectangleF((float)(c.U - (c.Can + 1) * w / 2), (float)(c.V - h / 2), (float)w, (float)h);
    }
    static double Phia(double[] a, double x, double y) { return (a[2] - a[0]) * (y - a[1]) - (a[3] - a[1]) * (x - a[0]); }
    static bool CatNet(RectangleF r, NetPhang n)
    {
        List<double[]> d = KyHieuSd.Duong(n);
        for (int i = 0; i < d.Count - (n.Kin ? 0 : 1); i++) if (Cat(r, d[i], d[(i + 1) % d.Count])) return true;
        return false;
    }
    static bool Cat(RectangleF r, double[] a, double[] b)
    {
        double t0 = 0, t1 = 1, dx = b[0] - a[0], dy = b[1] - a[1]; double[] p = { -dx, dx, -dy, dy }, q = { a[0] - r.Left, r.Right - a[0], a[1] - r.Top, r.Bottom - a[1] };
        for (int i = 0; i < 4; i++)
            if (Math.Abs(p[i]) < 1e-12) { if (q[i] <= 0) return false; }
            else if (p[i] < 0) t0 = Math.Max(t0, q[i] / p[i]); else t1 = Math.Min(t1, q[i] / p[i]);
        return t1 - t0 > 1e-9;
    }
}
