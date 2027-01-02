// Ca thử thuần của tờ chi tiết. Đặt CT_PNG=<thư mục> thì xuất ảnh từng hình, từng tờ để nhìn bằng mắt.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using TKPCCC.ChiTiet;

namespace TKPCCC.TinhToan
{
    public class Thu08_ChiTiet
    {
        static Dictionary<string, object> dl;
        static double[] Day(string khoa) { object v = ((Dictionary<string, object>)dl[khoa])["tri"]; IList l = v as IList; return l == null ? new[] { Convert.ToDouble(v) } : l.Cast<object>().Select(Convert.ToDouble).ToArray(); }
        static SoCt So(params object[] doi)
        {
            Dictionary<string, double> d = new Dictionary<string, double>(); for (int i = 0; i + 1 < doi.Length; i += 2) d[(string)doi[i]] = Convert.ToDouble(doi[i + 1]);
            return new SoCt(Day, ((IList)((Dictionary<string, object>)dl["ct_treo"])["tri"]).Cast<IList>().Select(x => x.Cast<object>().Select(Convert.ToDouble).ToArray()).ToArray(), d);
        }
        static string Loi(Action a) { try { a(); return ""; } catch (Exception e) { return e.Message; } }
        static ButCt Ve(string ma, SoCt so) { ButCt b = new ButCt(); b.Goc(0, 0); BoCucCt.TimHinh(ma).Ve(b, so); return b; }
        static bool CoChu(HinhPhang h, string chu) { return h.Chu.Any(c => c.Chu == chu); }

        public static void Chay(ThuKiem k)
        {
            dl = (Dictionary<string, object>)new JavaScriptSerializer().DeserializeObject(File.ReadAllText(Path.Combine(Environment.GetEnvironmentVariable("TKPCCC_CT_GOC"), "03_DU_LIEU", "bo_tri_chuong_exit.json"), Encoding.UTF8));
            string png = Environment.GetEnvironmentVariable("CT_PNG");

            // mỗi hình, mỗi biến thể: trong ô, chữ đủ cao, chữ không đè chữ, không bị nét cắt
            List<KeyValuePair<string, ButCt>> ds = HinhCt.DS.Select(h => new KeyValuePair<string, ButCt>(h.Ma, Ve(h.Ma, So()))).ToList();
            SoCt s2 = So(); s2.Cuon = 2; ds.Add(new KeyValuePair<string, ButCt>("TU_CC_2", Ve("TU_CC", s2)));
            SoCt s3 = So(); s3.CoiDen = true; ds.Add(new KeyValuePair<string, ButCt>("NUT_CHUONG_coi", Ve("NUT_CHUONG", s3)));
            SoCt s4 = So(); s4.TrenCua = true; ds.Add(new KeyValuePair<string, ButCt>("DEN_PHONG_tren", Ve("DEN_PHONG", s4)));
            SoCt s5 = So(); s5.Xuong = false; ds.Add(new KeyValuePair<string, ButCt>("DAU_PHUN_len", Ve("DAU_PHUN", s5)));
            SoCt s6 = So(); s6.Len = false; ds.Add(new KeyValuePair<string, ButCt>("DAU_PHUN_xuong", Ve("DAU_PHUN", s6)));
            foreach (KeyValuePair<string, ButCt> p in ds)
            {
                List<string> x = Xau(p.Value.H); k.Dung(p.Key + ": gọn trong ô, chữ không đè chữ, không đè nét", x.Count == 0, x.Count + ": " + string.Join("; ", x.Take(40)));
                if (png != null) File.WriteAllBytes(Path.Combine(png, p.Key + ".png"), VeGdi.Png(p.Value.H, 1500, 1700));
            }
            // biên trên, dưới của số cao đổi được vẫn gọn
            foreach (object[] v in new[] { new object[] { "NUT_CHUONG", "nut", 1.2, "chuong", 3.5 }, new object[] { "NUT_CHUONG", "nut", 1.6, "chuong", 2.0 }, new object[] { "TU_CC", "hong", 1.35 }, new object[] { "TU_CC", "hong", 1.05 }, new object[] { "HONG_TIEP", "tiep", 1.5 }, new object[] { "HONG_TIEP", "tiep", 1.2 }, new object[] { "EXIT_CUA", "exit", 2.7 }, new object[] { "DEN_PHONG", "den_phong", 2.4 } })
            { List<string> x = Xau(Ve((string)v[0], So(v.Skip(1).ToArray())).H); k.Dung(string.Join(" ", v) + ": vẫn gọn", x.Count == 0, string.Join("; ", x.Take(9))); }

            // số trên hình đúng trị số nguyên văn, tổng chuỗi khớp, đổi số cao thì hình đổi theo
            HinhPhang nut = Ve("NUT_CHUONG", So()).H, nut2 = Ve("NUT_CHUONG", So("nut", 1.5)).H, tu = Ve("TU_BC", So()).H;
            k.Dung("nút 1400 ± 200, tới chuông 1000, chuông 2400 (≥ 2000), R600, cách cửa 500", CoChu(nut, "1400 ± 200") && CoChu(nut, "1000") && CoChu(nut, "2400 (≥ 2000)") && CoChu(nut, "R600") && CoChu(nut, "500"), string.Join("|", nut.Chu.Select(c => c.Chu)));
            k.Dung("nút đổi 1,5 m: ghi 1500, tới chuông tự còn 900", CoChu(nut2, "1500") && CoChu(nut2, "900") && !CoChu(nut2, "1400 ± 200"));
            k.Dung("tủ trung tâm: 750, 1850, 1500, 1000", CoChu(tu, "≥ 750") && CoChu(tu, "≤ 1850") && CoChu(tu, "≥ 1500") && CoChu(tu, "≥ 1000 (1)"));
            k.Dung("đầu báo: 25 ÷ 300, ≤ 600, 15 ÷ 100", new[] { "25 ÷ 300", "≤ 600", "15 ÷ 100" }.All(c => CoChu(Ve("DAU_BAO", So()).H, c)));
            k.Dung("tủ nước một cuộn: 750 + 600 = 1350, miệng họng 1200 ± 150", new[] { "750", "600", "1200 ± 150", "400", "200" }.All(c => CoChu(Ve("TU_CC", So()).H, c)) && CoChu(Ve("TU_CC", s2).H, "350") && CoChu(Ve("TU_CC", s2).H, "1000"));
            k.Dung("họng tiếp nước 1350 ± 150, DN65, từ DN80", new[] { "1350 ± 150", "HAI CỬA DN65 CÓ NẮP", "ỐNG TỪ DN80" }.All(c => CoChu(Ve("HONG_TIEP", So()).H, c)));
            k.Dung("đầu phun 80 ÷ 300, đai cuối 900 và 1200", CoChu(Ve("DAU_PHUN", So()).H, "80 ÷ 300") && CoChu(Ve("DAU_PHUN", So()).H, "≤ 900 (DN25), ≤ 1200 (TRÊN DN25)"));
            k.Dung("chỉ có đầu phun lên thì không vẽ loại xuống", !CoChu(Ve("DAU_PHUN", s5).H, "ĐẦU PHUN HƯỚNG XUỐNG QUA TRẦN GIẢ") && !CoChu(Ve("DAU_PHUN", s6).H, "ĐẦU PHUN HƯỚNG LÊN"));
            k.Dung("bảng giá treo nằm trong giới hạn tiêu chuẩn", ((IList)((Dictionary<string, object>)dl["ct_treo"])["tri"]).Cast<IList>().All(r => Convert.ToDouble(r[2]) <= (Convert.ToDouble(r[1]) <= 50 ? Day("ct_dai_50")[0] : Day("ct_dai")[0])));

            // ngoài khoảng tiêu chuẩn thì báo kèm điều khoản, không vẽ
            foreach (object[] v in new[] { new object[] { "nut", 1.7, "5.10.4" }, new object[] { "chuong", 1.9, "5.11.3.1.2" }, new object[] { "den_phong", 2.5, "5.11.3.2.1" }, new object[] { "exit", 2.8, "5.2.8" }, new object[] { "hong", 1.4, "H.2.12" }, new object[] { "tiep", 1.1, "5.8.11" } })
                k.Chua("số cao ngoài khoảng: " + v[0] + " " + v[1], Loi(delegate { So(v[0], v[1]); }), (string)v[2]);
            k.Chua("ô số cao lạ", Loi(delegate { So("cua", 1); }), "không có ô");
            k.Chua("EXIT đè khuôn cửa", Loi(delegate { Ve("EXIT_CUA", So("exit", 2.1)); }), "khuôn cửa");

            // chọn hình theo thiết bị
            List<string> bao = new List<string>(); Func<string[], string> chon = m => { bao.Clear(); return string.Join(",", BoCucCt.Chon(m, bao).Select(h => h.Ma)); };
            k.Chu("chọn: báo cháy địa chỉ", chon(new[] { "BC_TT", "BC_KHOI_DC", "BC_TOHOP_DC", "BC_CHI_THI" }), "TU_BC,NUT_CHUONG,DAU_BAO,DEN_PHONG"); k.Dung("báo cháy không nhắc họng tiếp nước", bao.Count == 0);
            k.Chu("chọn: chỉ đầu báo", chon(new[] { "BC_NHIET", "BC_CHI_THI_NGOAI", "BC_BEAM" }), "DAU_BAO");
            k.Chu("chọn: sprinkler có ống", chon(new[] { "SPR_DAU_UP", "ONG_DN50" }), "DAU_PHUN,TREO_ONG,XUYEN_SAN,XUYEN_TUONG,HONG_TIEP"); k.Dung("nhắc chưa thấy họng tiếp nước", bao.Count == 1 && bao[0].Contains("NUOC_TIEP"));
            k.Chu("chọn: đủ họng tiếp nước thì không nhắc", chon(new[] { "HVT_TU", "ONG_DN50", "NUOC_TIEP" }) + bao.Count, "TU_CC,TREO_ONG,XUYEN_SAN,XUYEN_TUONG,HONG_TIEP0");
            k.Chu("chọn: đèn", chon(new[] { "DEN_EXIT_HUONG", "DEN_SUCO" }), "EXIT_TRAN,SU_CO"); chon(new[] { "SPR_DAU_SIDE" }); k.Dung("đầu phun gắn tường: nói chưa có hình", bao.Any(b => b.Contains("SPR_DAU_SIDE")));

            // chia tờ
            List<ToCt> to7 = BoCucCt.Chia(BoCucCt.HE[1], HinhCt.DS.Take(7).ToList()), to3 = BoCucCt.Chia(BoCucCt.HE[2], HinhCt.DS.Take(3).ToList());
            k.Dung("7 hình ra 2 tờ, 3 hình một tờ 2 x 2", to7.Count == 2 && to7[1].Ten.EndsWith("(2/2)") && to7[0].Cot == 3 && to3.Count == 1 && to3[0].Cot == 2 && !to3[0].Ten.Contains("("));
            foreach (string[] he in BoCucCt.HE)
                for (int n = 1; n <= HinhCt.DS.Count(h => h.He == he[0]); n++)
                {
                    HinhPhang h = BoCucCt.VeTo(BoCucCt.Chia(he, HinhCt.DS.Where(x => x.He == he[0]).Take(n).ToList())[0], So(), true); double[] o = h.Hop(); List<string> xau = XauChu(h);
                    k.Dung("tờ " + he[0] + " " + n + " hình: đúng khổ, chữ sạch", Math.Abs(o[0]) + Math.Abs(o[1]) + Math.Abs(o[2] - 345) + Math.Abs(o[3] - (n < 3 ? 135 : 270)) < 1e-6 && xau.Count == 0, string.Join(" ", o) + " " + string.Join("; ", xau.Take(5)));
                }
            if (png != null) foreach (string[] he in BoCucCt.HE) File.WriteAllBytes(Path.Combine(png, "to_" + he[0] + ".png"), VeGdi.Png(BoCucCt.VeTo(BoCucCt.Chia(he, HinhCt.DS.Where(h => h.He == he[0]).ToList())[0], So(), true), 3400, 2700));
        }

        const double HE = 0.15;
        /// Các chỗ xấu của một hình: ra ngoài ô, chữ nhỏ, chữ đè chữ, nét chạy qua chữ.
        static List<string> Xau(HinhPhang h)
        {
            List<string> kq = XauChu(h); double[] o = h.Hop();
            if (o[0] < 1 || o[1] < 0.8 || o[2] > BoCucCt.RONG - 1 || o[3] > BoCucCt.CAO - BoCucCt.DAI - 0.8) kq.Add("ra ngoài ô [" + string.Join(" ", o.Select(v => v.ToString("0.0"))) + "]");
            return kq;
        }
        static List<string> XauChu(HinhPhang h)
        {
            List<string> kq = new List<string>();
            List<double[]> hop = h.Chu.Select(HopChu).ToList();
            for (int i = 0; i < hop.Count; i++)
            {
                if (h.Chu[i].Cao < 1.79) kq.Add("chữ nhỏ \"" + h.Chu[i].Chu + "\" " + h.Chu[i].Cao.ToString("0.00"));
                for (int j = 0; j < i; j++) if (hop[i][0] < hop[j][2] - HE && hop[j][0] < hop[i][2] - HE && hop[i][1] < hop[j][3] - HE && hop[j][1] < hop[i][3] - HE) kq.Add("\"" + h.Chu[i].Chu + "\" đè \"" + h.Chu[j].Chu + "\"");
                double[] t = { hop[i][0] + HE, hop[i][1] + HE, hop[i][2] - HE, hop[i][3] - HE };
                NetPhang n = h.Net.FirstOrDefault(x => Cat(x, t)); if (n != null) kq.Add("\"" + h.Chu[i].Chu + "\" (" + t[0].ToString("0") + "," + t[1].ToString("0") + ") bị nét " + n.Lop.Substring(13) + " cắt");
            }
            return kq;
        }
        static double[] HopChu(ChuPhang c)
        {
            double r = HinhPhang.RongChu(c.Chu, c.Cao), a = -(c.Can + 1) * r / 2, d = c.Cao / 2; if (Math.Abs(c.Goc) > 0.1) return new[] { c.U - d, c.V + a, c.U + d, c.V + a + r }; return new[] { c.U + a, c.V - d, c.U + a + r, c.V + d };
        }
        static bool Cat(NetPhang n, double[] b)
        {
            List<double[]> d = KyHieuSd.Duong(n); int m = n.Kin ? d.Count : d.Count - 1;
            for (int i = 0; i < m; i++)
            {
                double[] p = d[i], q = d[(i + 1) % d.Count]; double t0 = 0, t1 = 1, dx = q[0] - p[0], dy = q[1] - p[1]; bool ngoai = false;
                foreach (double[] e in new[] { new[] { -dx, p[0] - b[0] }, new[] { dx, b[2] - p[0] }, new[] { -dy, p[1] - b[1] }, new[] { dy, b[3] - p[1] } })
                {
                    if (Math.Abs(e[0]) < 1e-12) { if (e[1] < 0) { ngoai = true; break; } continue; }
                    double r = e[1] / e[0]; if (e[0] < 0) t0 = Math.Max(t0, r); else t1 = Math.Min(t1, r);
                }
                if (!ngoai && t0 < t1) return true;
            }
            return false;
        }
    }
}
