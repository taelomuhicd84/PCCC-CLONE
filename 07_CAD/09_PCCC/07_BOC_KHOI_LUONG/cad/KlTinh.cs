// Gộp món đọc từ bản vẽ thành dòng khối lượng: nhân số tầng, phần cộng thêm, hao hụt, quy tắc suy ra, gộp / tách; giữ số gõ tay khi bóc lại.
// File thuần .NET, thử bằng 04_KIEM_THU/thu_kl_thuan.ps1.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace TKPCCC.KhoiLuong
{
    public static class KlTinh
    {
        const string MAT = "không còn thấy trên bản vẽ, giữ số gõ tay", TAY_MAY = "dòng thêm tay nay máy đọc được trên bản vẽ, giữ số gõ tay", VO_TU = "Vỏ tủ họng nước vách tường", DA_GOM = "đã gồm ";

        /// cu: các dòng của lần tính trước. Số gõ tay được ghép trước khi suy ra, nên sửa số tủ thì vòi, lăng, van góc theo; sửa mét dây thì ống luồn theo.
        public static List<Dong> Gop(List<Mon> mon, List<ThemKl> them, List<KhuKl> khu, BoDuLieu d, TuyChonKl tc, List<string> canhBao, List<Dong> cu = null)
        {
            List<Dong> ds = new LanGop(mon, them, khu, d, tc, canhBao, cu ?? new List<Dong>()).Chay();
            if (cu != null) GiuSuaTay(ds, cu);
            return ds;
        }

        /// 1234.5 → "1.234,50"
        internal static string So(double x) { return x.ToString("N2", VN); }
        /// 3 → "3", 2.5 → "2,5"
        internal static string Gon(double x) { return x.ToString("#,##0.####", VN); }
        static readonly NumberFormatInfo VN = new NumberFormatInfo { NumberDecimalSeparator = ",", NumberGroupSeparator = "." };

        /// Mục in của một mã: tuyến quyết định khi muc_in là "theo_tuyen", muc_in khác thì là mục cố định ("BAO_CHAY" cho dây báo cháy).
        static string MucIn(BoDuLieu d, string ma, string mucMon)
        {
            VatTuKl v = d.Tim(ma);
            if (v == null) return string.IsNullOrEmpty(mucMon) ? "KHAC" : mucMon;
            if (v.MucIn == "theo_tuyen") return string.IsNullOrEmpty(mucMon) ? v.Muc : mucMon;
            return v.MucIn != "" ? v.MucIn : v.Muc;
        }

        static double HaoHut(BoDuLieu d, VatTuKl v)
        {
            if (v == null) return 0;
            switch (v.Nhom)
            {
                case "day_tin_hieu": case "day_nguon": return d.Tri("HH_DAY");
                case "cap": return d.Tri("HH_CAP");
                case "ong_thep": return d.Tri("HH_ONG");
                case "ong_luon": return v.Ma == "MANG_CAP" ? 0 : d.Tri(v.Ma == "ONG_LUON_KL" ? "HH_LUON_KL" : "HH_LUON_NHUA"); // máng cáp: chưa có định mức
                case "ong_gio": return d.Tri("HH_TON");
                default: return 0;
            }
        }

        class LanGop
        {
            readonly List<Mon> mon; readonly List<ThemKl> them; readonly List<KhuKl> khu; readonly BoDuLieu d; readonly TuyChonKl tc; readonly List<string> canhBao; readonly List<Dong> cu;
            readonly List<Dong> dong = new List<Dong>();
            readonly Dictionary<string, Dong> theoKhoa = new Dictionary<string, Dong>();
            readonly Dictionary<Dong, Dictionary<string, double>> themKhu = new Dictionary<Dong, Dictionary<string, double>>();
            readonly HashSet<Dong> suyRa = new HashSet<Dong>();
            readonly Dictionary<string, int> soTang = new Dictionary<string, int>();

            public LanGop(List<Mon> mon, List<ThemKl> them, List<KhuKl> khu, BoDuLieu d, TuyChonKl tc, List<string> canhBao, List<Dong> cu)
            {
                this.mon = mon; this.them = them; this.khu = khu; this.d = d; this.tc = tc; this.canhBao = canhBao; this.cu = cu;
                foreach (KhuKl k in khu) soTang[k.Ten] = Math.Max(1, k.SoTang);
            }

            public List<Dong> Chay()
            {
                GopMon();
                if (tc.CongThem) foreach (ThemKl t in them) CongThem(t);
                TachToHop();
                GhepSoGo();
                if (tc.SuyRa) foreach (QuyTacKl q in d.QuyTac.OrderBy(q => q.Tu.ContainsKey("nhom:ong_luon") ? 1 : 0).ToList()) if (q.Bat || EpBat(q)) QuyTac(q);
                foreach (GopTachKl g in d.GopTach) GopTach(g);
                foreach (Dong r in dong) r.Handle = r.Handle.Distinct().ToList();
                Dictionary<string, int> tMuc = new Dictionary<string, int>(), tMa = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                foreach (MucKl m in d.Muc) tMuc[m.Ma] = tMuc.Count;
                foreach (string m in d.VatTu.Keys) tMa[m] = tMa.Count;
                return dong.OrderBy(r => tMuc.ContainsKey(r.Muc) ? tMuc[r.Muc] : int.MaxValue).ThenBy(r => tMa.ContainsKey(r.Ma) ? tMa[r.Ma] : int.MaxValue)
                    .ThenBy(r => Regex.Replace(r.QuyCach, @"\d+", m => m.Value.PadLeft(6, '0')), StringComparer.Ordinal).ToList(); // 400x200 trước 1000x400
            }

            /// Ghép số gõ tay của các dòng đo, đếm và dòng thêm tay. Dòng suy ra, dòng tách để gõ số chưa có ở bước này: QuyTac và GiuSuaTay cuối Gop lo.
            void GhepSoGo()
            {
                GiuSuaTay(dong, cu.Where(c => c.Cach == CachKl.Tay || theoKhoa.ContainsKey(c.Khoa) || (c.Cach != CachKl.SuyRa && (c.May + c.Them > 0 || c.GhiChu.Contains(MAT)))).ToList());
                foreach (Dong r in dong.Where(x => !themKhu.ContainsKey(x)))
                {
                    themKhu[r] = new Dictionary<string, double>();
                    // dòng chép từ lần trước còn mang dấu của bước gộp / tách lần đó
                    r.An = false; r.DienGiai.RemoveAll(s => s.StartsWith(DA_GOM, StringComparison.Ordinal));
                    if (r.Ten == VO_TU && d.Tim(r.Ma) != null) r.Ten = d.Tim(r.Ma).Ten;
                }
            }

            int Tang(string k) { int n; return soTang.TryGetValue(k, out n) ? n : 1; }
            static string DauKhu(string k) { return k == "" ? "" : k + ": "; }
            bool LaM2(string ma) { VatTuKl v = d.Tim(ma); return tc.OngGioM2 && v != null && v.Nhom == "ong_gio"; }

            Dong Lay(string muc, string ma, string quyCach)
            {
                VatTuKl v = d.Tim(ma);
                if (v != null) ma = v.Ma;
                Dong r; string khoa = new Dong { Muc = muc, Ma = ma, QuyCach = quyCach }.Khoa;
                if (theoKhoa.TryGetValue(khoa, out r)) return r;
                r = new Dong { Muc = muc, Ma = ma, QuyCach = quyCach, Ten = v != null ? v.Ten : ma, Dvt = v == null ? "" : LaM2(ma) ? "m2" : v.Dvt, HaoHut = HaoHut(d, v) };
                r.HaoHutMay = r.HaoHut;
                if (ChuaRo.La(ma)) { r.Ten = ChuaRo.Ten(ma, quyCach); r.Dvt = "m"; }
                else if (v == null) canhBao.Add("Mã " + ma + " không có trong danh mục vật tư: dòng này chưa có tên, đơn vị.");
                theoKhoa[khoa] = r; dong.Add(r); themKhu[r] = new Dictionary<string, double>();
                return r;
            }

            static void Cong(Dictionary<string, double> t, string k, double x) { double c; t.TryGetValue(k, out c); t[k] = c + x; }

            void GopMon()
            {
                foreach (var g in mon.GroupBy(m => new { Muc = MucIn(d, m.Ma, m.Muc), Ma = m.Ma.ToUpperInvariant(), m.QuyCach }).ToList())
                {
                    Dong r = Lay(g.Key.Muc, g.First().Ma, g.Key.QuyCach);
                    bool m2 = LaM2(r.Ma);
                    foreach (var kg in g.GroupBy(m => m.Khu))
                    {
                        int n = Tang(kg.Key); double sl = kg.Sum(m => m2 ? m.M2 : m.Sl), tong = sl * n;
                        Cong(r.TheoKhu, kg.Key, tong); r.May += tong; r.M2 += kg.Sum(m => m.M2) * n;
                        string so = r.DemCai ? Gon(sl) : So(sl);
                        r.DienGiai.Add(DauKhu(kg.Key) + (r.Dvt == "m" ? "mặt bằng " : r.Dvt == "m2" ? "diện tích " : "đếm ") + so + " " + r.Dvt
                            + (n > 1 ? " × " + n + " tầng = " + (r.DemCai ? Gon(tong) : So(tong)) + " " + r.Dvt : ""));
                    }
                    if (m2)
                    {
                        int thieu = g.Count(m => m.M2 <= 0 && m.Sl > 0);
                        if (thieu > 0) canhBao.Add(r.Ten + " " + r.QuyCach + ": " + thieu + " đoạn chưa có diện tích, chưa vào số m2.");
                    }
                    else if (r.M2 > 0) r.DienGiai.Add("diện tích vỏ " + So(r.M2) + " m2");
                    List<string> nguon = g.Select(m => m.Nguon).Where(s => s != "").Distinct().ToList();
                    if (nguon.Count > 0) r.DienGiai.Add("từ " + string.Join(", ", nguon.Take(4).ToArray()) + (nguon.Count > 4 ? " và " + (nguon.Count - 4) + " nguồn khác" : ""));
                    r.Handle.AddRange(g.Select(m => m.Handle).Where(h => h != ""));
                    r.Cach = g.Max(m => m.Cach); r.Ngo = g.Any(m => m.Ngo);
                }
            }

            void CongThem(ThemKl t)
            {
                string muc = MucIn(d, t.Ma, t.Muc);
                // Dây có quy cách riêng hoặc theo mục của tuyến: phần thêm đi vào dòng đang có của mã đó, không đẻ dòng mới.
                Dong r = dong.Where(x => string.Equals(x.Ma, t.Ma, StringComparison.OrdinalIgnoreCase) && (t.Muc == "" || x.Muc == muc))
                    .OrderByDescending(x => x.Muc == muc).ThenByDescending(x => x.QuyCach == "").ThenByDescending(x => x.May).FirstOrDefault() ?? Lay(muc, t.Ma, "");
                if (r.May == 0) r.Cach = CachKl.Do; // bản vẽ không có nét của cỡ này, dòng chỉ có phần cộng thêm
                int n = Tang(t.Khu);
                r.Them += t.Met * n; Cong(themKhu[r], t.Khu, t.Met * n);
                r.DienGiai.Add(DauKhu(t.Khu) + t.DienGiai + (n > 1 ? " × " + n + " tầng = " + So(t.Met * n) + " m" : ""));
            }

            bool DangTach(GopTachKl g) { return g.MacDinhTach != tc.Tach.Contains(g.MaGop); }
            /// Người dùng bật tách một nhóm mặc định gộp thì quy tắc sinh dòng con phải chạy, dù quy tắc mặc định tắt.
            bool EpBat(QuyTacKl q) { return d.GopTach.Any(g => !g.MacDinhTach && DangTach(g) && g.MaTach.Contains(q.Ra)); }

            /// Mỗi tổ hợp thành một nút ấn + một còi đèn, cộng vào số đếm rời; dòng tổ hợp không in nữa.
            void TachToHop()
            {
                GopTachKl g = d.GopTach.FirstOrDefault(x => x.MaGop == "BC_TOHOP");
                if (g == null || !DangTach(g)) return;
                foreach (Dong cha in dong.Where(r => r.Ma == g.MaGop).ToList())
                {
                    cha.An = true;
                    foreach (string ma in g.MaTach)
                    {
                        Dong r = Lay(MucIn(d, ma, cha.Muc), ma, "");
                        foreach (KeyValuePair<string, double> p in cha.TheoKhu) Cong(r.TheoKhu, p.Key, p.Value);
                        r.May += cha.May; r.Ngo |= cha.Ngo; if (cha.Cach > r.Cach) r.Cach = cha.Cach;
                        r.Handle.AddRange(cha.Handle);
                        r.DienGiai.Add("tách từ " + Gon(cha.May) + " " + cha.Dvt + " " + cha.Ten);
                    }
                }
            }

            class Phan { public Dong R; public double Hs; }

            void QuyTac(QuyTacKl q)
            {
                List<Dong> goc = dong.Where(r => !suyRa.Contains(r) && (r.Dung > 0 || !double.IsNaN(r.Chot))).ToList(); // gõ 0 cũng là người dùng đã quyết: không suy ra lại
                List<Dong> do_ = goc.Where(r => r.Dung > 0).ToList();
                if (q.CanCo != "" && !do_.Any(r => d.ThuocNhom(r.Ma, q.CanCo))) return;
                List<Phan> nguon = (from t in q.Tu
                                    from r in dong
                                    where d.ThuocNhom(r.Ma, t.Key) && r.Dung > 0 && (!suyRa.Contains(r) || t.Key == "nhom:ong_luon") && (q.TuMuc == "" || q.TuMuc == "=" || r.Muc == q.TuMuc)
                                    select new Phan { R = r, Hs = t.Value }).ToList();
                if (q.Soat) { Soat(q, nguon, do_); return; }
                foreach (IGrouping<string, Phan> g in nguon.GroupBy(p => q.TuMuc == "=" ? p.R.Muc : "").ToList())
                {
                    string muc = q.MucRa == "" ? MucIn(d, q.Ra, "") : q.MucRa == "=" ? g.First().R.Muc : q.MucRa, thay = q.Thay == "" ? q.Ra : q.Thay;
                    List<Dong> daCo = goc.Where(r => d.ThuocNhom(r.Ma, thay)).ToList();
                    if (daCo.Any(r => r.Muc == muc)) continue;
                    double tong = Math.Max(0, Tinh(q, g, null));
                    VatTuKl v = d.Tim(q.Ra);
                    bool cai = new Dong { Dvt = v == null ? "" : v.Dvt }.DemCai;
                    if (cai) tong = Math.Ceiling(tong - 1e-6);
                    if (tong <= 0) continue;
                    if (q.TuMuc != "=" && daCo.Any(r => r.Dung > 0))
                        canhBao.Add(daCo[0].Ten + ": đã đếm " + Gon(daCo.Sum(r => r.Dung)) + " ở mục " + d.TenMuc(daCo[0].Muc) + ", quy tắc vẫn suy ra thêm " + Gon(tong) + " ở mục " + d.TenMuc(muc) + ": xem có trùng không.");
                    Dong ra = Lay(muc, q.Ra, "");
                    suyRa.Add(ra); ra.Cach = CachKl.SuyRa; ra.May += tong; ra.Ngo |= g.Any(p => p.R.Ngo);
                    Dong go = cu.FirstOrDefault(c => c.Khoa == ra.Khoa && c.Dvt == ra.Dvt && c.Cach != CachKl.Tay && !double.IsNaN(c.Chot));
                    if (go != null) ra.Chot = go.Chot; // ống luồn gõ đè thì hộp nối, khớp, kẹp theo số gõ
                    ra.Handle.AddRange(g.SelectMany(p => p.R.Handle));
                    ChiaKhu(q, g, ra, tong, cai);
                    ra.DienGiai.Add("suy ra từ " + CongThuc(q, g) + " = " + (cai ? Gon(tong) : So(tong)) + " " + ra.Dvt + " (" + q.DienGiai + "; căn cứ: " + q.CanCu + ")");
                }
            }

            /// khu = null: cả công trình. CoThi tính một lần cho cả nhóm nguồn, ChiaKhu tự đặt nó vào khu đầu tiên có nguồn.
            double Tinh(QuyTacKl q, IEnumerable<Phan> g, string k)
            {
                double hs = (q.Nhan != "" ? d.Tri(q.Nhan) : 1) / (q.Chia != "" ? d.Tri(q.Chia) : 1), t = k == null && g.Any() ? q.CoThi : 0;
                if (double.IsInfinity(hs) || double.IsNaN(hs)) { canhBao.Add("Quy ước " + q.Chia + " đang bằng 0: bỏ quy tắc " + q.Ma + "."); return 0; }
                foreach (Phan p in g) { double s = k == null ? p.R.Dung : TheoKhu(p.R, k); t += p.Hs * s * (p.Hs > 0 ? hs : 1); }
                return t;
            }

            double TheoKhu(Dong r, string k) { double a, b; r.TheoKhu.TryGetValue(k, out a); themKhu[r].TryGetValue(k, out b); return a + b; }

            /// Chia số suy ra về từng khu sao cho tổng các khu đúng bằng tổng đã làm tròn (làm tròn theo số cộng dồn).
            void ChiaKhu(QuyTacKl q, IEnumerable<Phan> g, Dong ra, double tong, bool cai)
            {
                List<string> ks = khu.Select(x => x.Ten).Concat(g.SelectMany(p => p.R.TheoKhu.Keys.Concat(themKhu[p.R].Keys))).Distinct().Where(k => g.Any(p => TheoKhu(p.R, k) > 0)).ToList();
                if (ks.Count > 1 && g.Any(p => p.Hs != 0 && !double.IsNaN(p.R.Chot))) return; // số gõ đè không biết của khu nào: Excel để ở cột CÔNG TRÌNH
                double don = q.CoThi, truoc = 0;
                for (int i = 0; i < ks.Count; i++)
                {
                    don += Tinh(q, g, ks[i]);
                    double den = i == ks.Count - 1 ? tong : Math.Min(tong, Math.Max(truoc, cai ? Math.Ceiling(don - 1e-6) : don));
                    if (den > truoc) Cong(ra.TheoKhu, ks[i], den - truoc);
                    truoc = den;
                }
            }

            string CongThuc(QuyTacKl q, IEnumerable<Phan> g)
            {
                string duoi = (q.Nhan != "" ? " × " + Gon(d.Tri(q.Nhan)) : "") + (q.Chia != "" ? " ÷ " + Gon(d.Tri(q.Chia)) : "");
                return string.Join(" + ", g.Select(p => p.R.Ten + " " + (p.R.DemCai ? Gon(p.R.Dung) : So(p.R.Dung)) + (double.IsNaN(p.R.Chot) ? "" : " (gõ tay)") + (p.Hs == 0 ? "" : " × " + Gon(p.Hs) + (p.Hs > 0 ? duoi : ""))).ToArray());
            }

            void Soat(QuyTacKl q, List<Phan> nguon, List<Dong> do_)
            {
                double dem = do_.Where(r => d.ThuocNhom(r.Ma, q.Ra)).Sum(r => r.Dung), suy = Math.Ceiling(Math.Max(0, Tinh(q, nguon, null)) - 1e-6);
                VatTuKl v = d.Tim(q.Ra);
                if (Math.Abs(dem - suy) > 1e-6) canhBao.Add((v == null ? q.Ra : v.Ten) + ": đếm được " + Gon(dem) + ", theo quy tắc \"" + q.DienGiai + "\" là " + Gon(suy) + " (căn cứ: " + q.CanCu + "). Xem lại bản vẽ.");
            }

            void GopTach(GopTachKl g)
            {
                List<Dong> cha = dong.Where(r => r.Ma == g.MaGop).ToList(), con = dong.Where(r => g.MaTach.Contains(r.Ma) && r.Dung > 0).ToList();
                if (cha.Count == 0 || g.MaGop == "BC_TOHOP") return; // tổ hợp: TachToHop đã làm; để gộp thì nút ấn, còi đèn đếm rời vẫn in riêng
                if (!DangTach(g))
                {
                    foreach (Dong c in con)
                    {
                        c.An = true;
                        (cha.FirstOrDefault(r => r.Muc == c.Muc) ?? cha[0]).DienGiai.Add(DA_GOM + c.Ten + " " + (c.DemCai ? Gon(c.Dung) : So(c.Dung)) + " " + c.Dvt);
                    }
                    return;
                }
                if (g.BoGop) { foreach (Dong r in cha) r.An = con.Any(c => c.Muc == r.Muc); return; }
                if (g.MaGop == "HVT_TU") { if (con.Count > 0) foreach (Dong r in cha) r.Ten = VO_TU; return; }
                if (g.MaTach.Contains("GIO_BOC_EI")) { BocEi(); return; }
                foreach (string ma in g.MaTach.Where(m => !con.Any(c => c.Ma == m)))
                    Lay(MucIn(d, ma, cha[0].Muc), ma, "").DienGiai.Add("tách từ " + cha[0].Ten + ": bản vẽ không có số này, gõ ở cột Dùng");
            }

            /// Bọc chống cháy = diện tích vỏ ống gió và phụ kiện có ghi EI × quy ước BOC_EI_HS, mỗi mức EI một dòng.
            void BocEi()
            {
                double hs = d.Tri("BOC_EI_HS");
                foreach (var g in mon.Where(m => m.M2 > 0).Select(m => new { M = m, Ei = Regex.Match(m.QuyCach, @"EI\s*(\d+)", RegexOptions.IgnoreCase) }).Where(x => x.Ei.Success).GroupBy(x => "EI" + x.Ei.Groups[1].Value).ToList())
                {
                    Dong r = Lay(MucIn(d, "GIO_BOC_EI", ""), "GIO_BOC_EI", g.Key);
                    double tho = 0;
                    foreach (var x in g) { double m2 = x.M.M2 * Tang(x.M.Khu); tho += m2; Cong(r.TheoKhu, x.M.Khu, m2 * hs); }
                    r.May += tho * hs; r.Cach = CachKl.SuyRa; r.Ngo |= g.Any(x => x.M.Ngo);
                    r.Handle.AddRange(g.Select(x => x.M.Handle).Where(h => h != ""));
                    r.DienGiai.Add("suy ra từ diện tích ống và phụ kiện " + g.Key + " " + So(tho) + " m2 × " + Gon(hs) + " = " + So(tho * hs) + " m2");
                }
            }
        }

        /// Chép số người dùng gõ từ lần bóc trước sang. Dòng thêm tay và dòng có số gõ đè mà bản vẽ không còn món thì vẫn giữ. Gọi lại với cùng cu thì không đổi gì.
        public static void GiuSuaTay(List<Dong> moi, List<Dong> cu)
        {
            Dictionary<string, Dong> may = new Dictionary<string, Dong>();
            List<Dong> daGiu = moi.Where(r => r.Cach == CachKl.Tay || r.GhiChu.Contains(MAT)).ToList(); // lần gọi trước đã chen
            foreach (Dong r in moi.Except(daGiu)) may[r.Khoa] = r;
            HashSet<Dong> daChep = new HashSet<Dong>();
            foreach (Dong c in cu)
            {
                bool tay = c.Cach == CachKl.Tay;
                string ghiChu = c.GhiChu.Replace("; " + MAT, "").Replace(MAT, "");
                Dong r = daGiu.FirstOrDefault(x => x.Khoa == c.Khoa && (x.Cach == CachKl.Tay) == tay);
                if (r != null) { daGiu.Remove(r); continue; }
                if (!may.TryGetValue(c.Khoa, out r) || !daChep.Add(r))
                {
                    if (tay) Chen(moi, c.Chep());
                    else if (!double.IsNaN(c.Chot))
                    {
                        Dong m = new Dong { Muc = c.Muc, Ma = c.Ma, QuyCach = c.QuyCach, Ten = c.Ten, Dvt = c.Dvt, Chot = c.Chot, HaoHut = c.HaoHut, HaoHutMay = c.HaoHutMay, Cach = c.Cach, Ngo = true, GhiChu = Noi(ghiChu, MAT) };
                        m.DienGiai.Add("số gõ tay " + Gon(c.Chot) + " " + c.Dvt + "; lần bóc trước máy ra " + Gon(c.May + c.Them));
                        Chen(moi, m);
                    }
                    continue;
                }
                r.GhiChu = ghiChu;
                double chot = tay ? c.Dung : c.Chot;
                if (!double.IsNaN(chot))
                {
                    if (c.Dvt == r.Dvt) r.Chot = chot;
                    else r.GhiChu = Noi(ghiChu, "số gõ tay cũ " + Gon(chot) + " " + c.Dvt + " chưa áp vì dòng đã đổi sang " + r.Dvt);
                    if (tay && !r.DienGiai.Contains(TAY_MAY)) r.DienGiai.Add(TAY_MAY);
                }
                if (c.HaoHut != c.HaoHutMay) r.HaoHut = c.HaoHut;
            }
        }

        static string Noi(string a, string b) { return a == "" ? b : a + "; " + b; }
        static void Chen(List<Dong> ds, Dong r) { int i = ds.FindLastIndex(x => x.Muc == r.Muc); ds.Insert(i < 0 ? ds.Count : i + 1, r); }
    }
}
