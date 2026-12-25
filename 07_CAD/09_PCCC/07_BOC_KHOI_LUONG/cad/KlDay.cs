// Phần dây không vẽ trên mặt bằng: đoạn xuống thiết bị, chừa đầu dây, đoạn từ cuối tuyến về tủ, chênh cao giữa tầng. Toạ độ bằng mét.
// Số trả về tính cho MỘT tầng; KlTinh.Gop nhân số tầng của khu. Thiếu số thì bỏ phần đó và nhắc, không đoán. File thuần .NET.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.KhoiLuong
{
    public static class KlDay
    {
        const string VE_TU = "về tủ theo X/Y";
        const double SAI = 0.1; // m: hở tới đây vẫn coi là chạm (dây hồ sơ mẫu dừng cách điểm chèn ký hiệu 0,10 m)

        public static List<ThemKl> Them(List<NetKl> net, List<DiemKl> tb, List<KhuKl> khu, BoDuLieu d, TuyChonKl tc, List<string> canhBao)
        {
            List<ThemKl> ra = new List<ThemKl>();
            if (!tc.CongThem) return ra;
            List<Net> day = net.Where(n => n.P.Length >= 4 && d.Tim(n.Ma) != null).Select(n => new Net(n, d.Tim(n.Ma))).Where(n => n.TinHieu || n.V.Nhom == "day_nguon").ToList();
            if (day.Count == 0) return ra;
            Func<string, KhuKl> timKhu = ten => khu.FirstOrDefault(k => k.Ten == ten) ?? new KhuKl { Ten = ten };
            Func<string, double> caoTuyen = ten => { double c = timKhu(ten).CaoTuyen; return double.IsNaN(c) ? tc.CaoTuyen : c; };
            HashSet<string> thieuTuyen = new HashSet<string>();

            // (a), (b): từng thiết bị nối dây
            List<Noi> noi = new List<Noi>(); int khongDay = 0;
            List<DiemKl> noiDay = tb.Where(t => { VatTuKl v = d.Tim(t.Ma); return v != null && (v.Muc == "BAO_CHAY" || v.Muc == "LOA" || v.Muc == "DEN") && !LaTu(t); }).ToList();
            foreach (DiemKl t in noiDay)
            {
                List<Net> cua = DayCua(t, d.Tim(t.Ma).Muc, day);
                if (cua.Count == 0 && day.Any(n => n.N.Khu == t.Khu && Hop(n, d.Tim(t.Ma).Muc))) khongDay++;
                foreach (Net n in cua) noi.Add(new Noi { T = t, Day = n });
            }
            if (khongDay > 0) canhBao.Add(khongDay + " thiết bị không có nét dây chạm vào: chưa cộng đoạn xuống và chừa đầu dây cho chúng.");
            double lan = d.Tri("LEN_XUONG_TB"), chua = d.Tri("CHUA_DAU_TB");
            foreach (var g in noi.GroupBy(x => new { x.T.Khu, x.Day.V.Ma }))
            {
                double tuyen = caoTuyen(g.Key.Khu);
                foreach (var m in g.GroupBy(x => x.T.Ma))
                {
                    if (TrenTran(m.Key)) continue;
                    string qu = MaCao(m.Key, g.First().Day.TinHieu, d), ten = d.Tim(m.Key).Ten;
                    if (qu == "") canhBao.Add(DauKhu(g.Key.Khu) + ten + ": chưa có quy ước cao lắp, chưa cộng đoạn xuống " + m.Count() + " cái.");
                    else if (double.IsNaN(tuyen)) thieuTuyen.Add(g.Key.Khu);
                    else
                    {
                        double cao = Math.Abs(tuyen - d.Tri(qu));
                        Ghi(ra, g.Key.Ma, g.Key.Khu, m.Count() * lan * cao, "xuống " + m.Count() + " " + ten + " × " + KlTinh.Gon(lan) + " × " + KlTinh.So(cao) + " m");
                    }
                }
                Ghi(ra, g.Key.Ma, g.Key.Khu, g.Count() * chua, "chừa đầu " + g.Count() + " thiết bị × " + KlTinh.So(chua) + " m");
            }

            // (c), (d): từng mạch về tủ. Dây nguồn chuông chỉ cộng đoạn xuống tủ khi đã vẽ tới tủ.
            VeTu(day.Where(n => n.TinHieu && n.V.MucIn != "LOA").ToList(), "BC_TT", true, tb, noiDay, timKhu, caoTuyen, d, chua, thieuTuyen, ra, canhBao);
            VeTu(day.Where(n => n.TinHieu && n.V.MucIn == "LOA").ToList(), "LOA_TU", true, tb, noiDay, timKhu, caoTuyen, d, chua, thieuTuyen, ra, canhBao);
            VeTu(day.Where(n => !n.TinHieu && n.V.MucIn == "BAO_CHAY").ToList(), "BC_TT", false, tb, noiDay, timKhu, caoTuyen, d, chua, thieuTuyen, ra, canhBao);
            foreach (string k in thieuTuyen) canhBao.Add(DauKhu(k) + "chưa có cao tuyến dây: chưa cộng đoạn xuống thiết bị và xuống tủ.");
            return ra;
        }

        class Net
        {
            public NetKl N; public VatTuKl V; public bool TinHieu; public double X0 = double.MaxValue, Y0 = double.MaxValue, X1 = double.MinValue, Y1 = double.MinValue;
            public Net(NetKl n, VatTuKl v)
            {
                N = n; V = v; TinHieu = v.Nhom == "day_tin_hieu";
                for (int i = 0; i + 1 < n.P.Length; i += 2) { X0 = Math.Min(X0, n.P[i]); X1 = Math.Max(X1, n.P[i]); Y0 = Math.Min(Y0, n.P[i + 1]); Y1 = Math.Max(Y1, n.P[i + 1]); }
            }
            public double[][] Mut { get { double[] p = N.P; int k = p.Length / 2 * 2; return new[] { new[] { p[0], p[1] }, new[] { p[k - 2], p[k - 1] } }; } }
        }
        class Noi { public DiemKl T; public Net Day; }

        static string DauKhu(string k) { return k == "" ? "" : k + ": "; }
        static void Ghi(List<ThemKl> ra, string ma, string khu, double met, string cau) { if (met > 1e-9) ra.Add(new ThemKl { Ma = ma, Khu = khu, Met = met, DienGiai = cau + " = " + KlTinh.So(met) + " m" }); }
        static bool LaTu(DiemKl t) { return t.Ma == "BC_TT" || t.Ma == "LOA_TU"; }

        /// Lắp ngang cao tuyến dây: không có đoạn xuống.
        static bool TrenTran(string ma)
        {
            return ma.StartsWith("BC_KHOI", StringComparison.Ordinal) || ma.StartsWith("BC_NHIET", StringComparison.Ordinal)
                || new[] { "BC_HON_HOP", "BC_LOA_TRAN", "BC_CHI_THI_HL", "BC_MODULE", "BC_ZM", "BC_CM", "BC_R2ML", "BC_ISO", "BC_DTCD" }.Contains(ma);
        }

        static bool HoChuong(string ma) { return ma == "BC_CHUONG" || ma == "BC_CHUONG_DC" || ma == "BC_COI_DEN" || ma == "BC_DEN"; }

        /// Mã quy ước cao lắp: CAO_<mã>, không có thì theo họ thiết bị. "" = chưa có quy ước (vd đèn tầm thấp, loa nén, đầu báo tia chiếu).
        static string MaCao(string ma, bool tinHieu, BoDuLieu d)
        {
            if (d.QuyUoc.Any(q => q.Ma == "CAO_" + ma)) return "CAO_" + ma;
            if (ma == "BC_TOHOP") return tinHieu ? "CAO_BC_NUTAN" : "CAO_BC_CHUONG"; // dây tín hiệu xuống nút ấn, dây nguồn tới chuông
            if (ma == "BC_NUTAN_DC") return "CAO_BC_NUTAN";
            if (HoChuong(ma)) return "CAO_BC_CHUONG";
            return ma.StartsWith("DEN_", StringComparison.Ordinal) && ma != "DEN_EXIT_THAP" ? "CAO_DEN" : "";
        }

        /// Dây này có thể nối vào thiết bị của mục đó (dây báo cháy đi ngang qua đèn exit thì không phải dây của đèn).
        static bool Hop(Net n, string muc) { return n.V.MucIn == muc || n.V.MucIn == "theo_tuyen" || (muc == "DEN" && !n.TinHieu); }

        /// Nét dây của một thiết bị: nét chạm khung, gần tâm nhất. Tổ hợp lấy cả dây tín hiệu lẫn dây nguồn; thiết bị khác lấy một loại.
        static List<Net> DayCua(DiemKl t, string muc, List<Net> day)
        {
            List<Net> cham = day.Where(n => Hop(n, muc) && ChamKhung(n, t)).OrderBy(n => CachNet(t.X, t.Y, n)).ToList();
            Net th = cham.FirstOrDefault(n => n.TinHieu), ng = cham.FirstOrDefault(n => !n.TinHieu);
            if (t.Ma == "BC_TOHOP") return new[] { th, ng }.Where(n => n != null).ToList();
            Net chon = HoChuong(t.Ma) || muc == "DEN" ? ng ?? th : th ?? ng;
            return chon == null ? new List<Net>() : new List<Net> { chon };
        }

        static void VeTu(List<Net> day, string maTu, bool cong, List<DiemKl> tb, List<DiemKl> noiDay, Func<string, KhuKl> timKhu, Func<string, double> caoTuyen, BoDuLieu d, double chua,
            HashSet<string> thieuTuyen, List<ThemKl> ra, List<string> canhBao)
        {
            if (day.Count == 0) return;
            List<DiemKl> tu = tb.Where(t => t.Ma == maTu).ToList();
            string tenTu = d.Tim(maTu).Ten, qu = "CAO_" + maTu; bool coCao = d.QuyUoc.Any(q => q.Ma == qu);
            int[] cha = Enumerable.Range(0, day.Count).ToArray();
            Func<int, int> goc = null; goc = i => cha[i] == i ? i : cha[i] = goc(cha[i]);
            for (int i = 0; i < day.Count; i++) for (int j = 0; j < i; j++) if (goc(i) != goc(j) && LienNhau(day[i], day[j])) cha[goc(i)] = goc(j);
            bool[] chamTb = new bool[day.Count];
            foreach (DiemKl t in noiDay)
            {
                int dau = -1;
                for (int i = 0; i < day.Count; i++) if (ChamKhung(day[i], t)) { chamTb[i] = true; if (dau < 0) dau = i; else cha[goc(i)] = goc(dau); }
            }
            List<ThemKl> ve = new List<ThemKl>(); int khongTu = 0, roi = 0; bool thieuCao = false; SortedSet<string> thieuSan = new SortedSet<string>(), khacTang = new SortedSet<string>();
            foreach (IGrouping<int, int> g in Enumerable.Range(0, day.Count).GroupBy(i => goc(i)))
            {
                List<Net> mach = g.Select(i => day[i]).ToList(); Net cuoi; int soDau = 1; double ngang = 0, dung = 0;
                DiemKl den = tu.FirstOrDefault(t => mach.Any(n => ChamKhung(n, t)));
                if (den != null)
                {
                    cuoi = mach.First(n => ChamKhung(n, den));
                    soDau = Math.Max(1, mach.Sum(n => n.Mut.Count(p => TrongKhung(p[0], p[1], den)))); // mạch vòng về tủ hai đầu
                }
                else
                {
                    if (!cong || tu.Count == 0) { khongTu++; continue; }
                    // Khác khu là hai mặt bằng vẽ cạnh nhau, dx dy giữa chúng vô nghĩa: chỉ so trong cùng khu.
                    var gan = (from n in mach from p in n.Mut from t in tu where t.Khu == n.N.Khu select new { N = n, T = t, L = Math.Abs(p[0] - t.X) + Math.Abs(p[1] - t.Y) }).OrderBy(x => x.L).FirstOrDefault();
                    if (gan != null) { cuoi = gan.N; den = gan.T; ngang = gan.L; }
                    else
                    {
                        cuoi = mach[0];
                        double san = timKhu(cuoi.N.Khu).CaoSan;
                        den = tu.OrderBy(t => { double c = Math.Abs(timKhu(t.Khu).CaoSan - san); return double.IsNaN(c) ? double.MaxValue : c; }).First();
                        dung = Math.Abs(timKhu(den.Khu).CaoSan - san);
                        khacTang.Add(cuoi.N.Khu);
                        if (double.IsNaN(dung)) { dung = 0; thieuSan.Add(cuoi.N.Khu); }
                    }
                    if (!g.Any(i => chamTb[i])) roi++;
                }
                string ma = cuoi.V.Ma, k = cuoi.N.Khu;
                if (ngang > 0) ve.Add(new ThemKl { Ma = ma, Khu = k, Met = ngang, DienGiai = VE_TU });
                if (dung > 0) ve.Add(new ThemKl { Ma = ma, Khu = k, Met = dung, DienGiai = "chênh cao sàn tới tầng có tủ" });
                double tuyen = caoTuyen(den.Khu);
                if (!coCao) thieuCao = true;
                else if (double.IsNaN(tuyen)) thieuTuyen.Add(den.Khu);
                else for (int i = 0; i < soDau; i++) ve.Add(new ThemKl { Ma = ma, Khu = k, Met = Math.Abs(tuyen - d.Tri(qu)), DienGiai = "xuống tủ" });
                for (int i = 0; i < soDau; i++) ve.Add(new ThemKl { Ma = ma, Khu = k, Met = chua, DienGiai = "chừa đầu ở tủ" });
            }
            foreach (var g in ve.GroupBy(x => new { x.Ma, x.Khu, x.DienGiai }))
                Ghi(ra, g.Key.Ma, g.Key.Khu, g.Sum(x => x.Met), g.Key.DienGiai + ", " + g.Count() + " đầu dây" + (g.Count() <= 6 ? ": " + string.Join(" + ", g.Select(x => KlTinh.So(x.Met)).ToArray()) : ""));
            double thang = ve.Where(x => x.Khu == "" && x.DienGiai == VE_TU).Sum(x => x.Met);
            if (thang > 0) canhBao.Add("Không chia khu: " + KlTinh.So(thang) + " m đoạn về " + tenTu + " đo thẳng trên cả bản vẽ. Bản vẽ có nhiều mặt bằng đặt cạnh nhau thì số này thừa: bóc lại, chọn Khu.");
            if (khongTu > 0) canhBao.Add((tu.Count == 0 ? "Không thấy " + tenTu + " trên bản vẽ" : "Dây nguồn chưa vẽ tới " + tenTu) + ": chưa cộng đoạn về tủ của " + khongTu + " tuyến dây" + (cong ? "" : " nguồn") + ".");
            if (thieuCao) canhBao.Add(tenTu + ": chưa có quy ước cao lắp, chưa cộng đoạn xuống tủ.");
            if (roi > 0) canhBao.Add(roi + " tuyến dây không chạm thiết bị nào mà vẫn cộng đoạn về tủ: nét có thể bị đứt, nối lại hoặc sửa số cộng thêm.");
            foreach (string k in khacTang) canhBao.Add(DauKhu(k) + "tủ ở tầng khác, đoạn ngang tới trục kỹ thuật và từ trục tới tủ chưa cộng.");
            foreach (string k in thieuSan) canhBao.Add(DauKhu(k) + "thiếu cao độ sàn của khu này hoặc khu có tủ: chưa cộng đoạn trục giữa tầng.");
            foreach (string k in khacTang) if (timKhu(k).SoTang > 1) canhBao.Add(DauKhu(k) + "gồm " + timKhu(k).SoTang + " tầng giống nhau, đoạn trục tính theo một cao sàn rồi nhân số tầng.");
        }

        // ---------- hình học ----------
        static bool LienNhau(Net a, Net b)
        {
            if (a.X0 > b.X1 + SAI || b.X0 > a.X1 + SAI || a.Y0 > b.Y1 + SAI || b.Y0 > a.Y1 + SAI) return false;
            return a.Mut.Any(p => CachNet(p[0], p[1], b) <= SAI) || b.Mut.Any(p => CachNet(p[0], p[1], a) <= SAI); // đầu chạm đầu, hoặc rẽ chữ T
        }

        static double CachNet(double x, double y, Net n)
        {
            double r = double.MaxValue; double[] p = n.N.P;
            for (int i = 0; i + 3 < p.Length; i += 2)
            {
                double dx = p[i + 2] - p[i], dy = p[i + 3] - p[i + 1], l2 = dx * dx + dy * dy, t = l2 > 0 ? Math.Max(0, Math.Min(1, ((x - p[i]) * dx + (y - p[i + 1]) * dy) / l2)) : 0;
                double ex = p[i] + t * dx - x, ey = p[i + 1] + t * dy - y;
                r = Math.Min(r, Math.Sqrt(ex * ex + ey * ey));
            }
            return r;
        }

        static bool TrongKhung(double x, double y, DiemKl t) { return Math.Abs(x - t.X) <= t.W / 2 + SAI && Math.Abs(y - t.Y) <= t.H / 2 + SAI; }

        /// Nét đi vào khung thiết bị (nới SAI): cắt đoạn thẳng theo hộp.
        static bool ChamKhung(Net n, DiemKl t)
        {
            double x0 = t.X - t.W / 2 - SAI, x1 = t.X + t.W / 2 + SAI, y0 = t.Y - t.H / 2 - SAI, y1 = t.Y + t.H / 2 + SAI;
            if (n.X0 > x1 || n.X1 < x0 || n.Y0 > y1 || n.Y1 < y0) return false;
            double[] p = n.N.P;
            for (int i = 0; i + 3 < p.Length; i += 2)
            {
                double a = 0, b = 1;
                if (Cat(p[i], p[i + 2] - p[i], x0, x1, ref a, ref b) && Cat(p[i + 1], p[i + 3] - p[i + 1], y0, y1, ref a, ref b)) return true;
            }
            return false;
        }

        static bool Cat(double p, double dp, double min, double max, ref double a, ref double b)
        {
            if (Math.Abs(dp) < 1e-12) return p >= min && p <= max;
            double u = (min - p) / dp, v = (max - p) / dp;
            a = Math.Max(a, Math.Min(u, v)); b = Math.Min(b, Math.Max(u, v));
            return a <= b;
        }
    }
}
