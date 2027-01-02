// Gộp món đọc từ bản vẽ thành dòng khối lượng: nhân số tầng, phần cộng thêm, hao hụt, quy tắc suy ra, gộp / tách; giữ số gõ tay khi bóc lại.
// File thuần .NET, thử bằng 04_KIEM_THU/thu_kl_thuan.ps1.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace TKPCCC.KhoiLuong
{
    public static class KlTinh
    {
        const string MAT = "không còn thấy trên bản vẽ, giữ số gõ tay", VO_TU = "Vỏ tủ họng nước vách tường", DA_GOM = "đã gồm ",
            DANG_GOP = "gõ lúc tách riêng, nay đang gộp vào một dòng khác: giữ số gõ tay, xem có trùng không", DA_CO = "đã có số này, không suy ra thêm: ";
        static readonly Regex RE_KHAC_DVT = new Regex(@"(; )?số gõ tay cũ [\d.,]+ \S+ chưa áp vì dòng đã đổi sang \S+"), RE_SO_CUON = new Regex(@"(?<!\d)0?([1-9]) ?CUON\b");

        /// cu: các dòng của lần tính trước. Số gõ tay được ghép trước khi suy ra, nên sửa số tủ thì vòi, lăng, van góc theo; sửa mét dây thì ống luồn theo.
        public static List<Dong> Gop(List<Mon> mon, List<ThemKl> them, List<KhuKl> khu, BoDuLieu d, TuyChonKl tc, List<string> canhBao, List<Dong> cu = null)
        {
            List<Dong> ds = new LanGop(mon, them, khu, d, tc, canhBao, cu ?? new List<Dong>()).Chay();
            if (cu != null)
            {
                GiuSuaTay(ds, cu);
                // món vắng mặt ở vùng này mà có ghi chú, hao hụt riêng, số gõ ở đơn vị khác: giữ ẩn, bóc lại vùng có nó thì áp lại
                HashSet<string> co = new HashSet<string>(ds.Where(x => x.Cach != CachKl.Tay).Select(x => x.Khoa));
                foreach (Dong c in cu.Where(x => x.Cach != CachKl.Tay && !co.Contains(x.Khoa) && (x.HhRieng || !double.IsNaN(x.ChotCu) || GhiChuSach(x) != "")))
                    ds.Add(new Dong { Muc = c.Muc, Ma = c.Ma, QuyCach = c.QuyCach, Ten = c.Ten, Dvt = c.Dvt, HaoHut = c.HaoHut, HaoHutMay = c.HaoHutMay, SuaHh = c.SuaHh, ChotCu = c.ChotCu, ChotCuDvt = c.ChotCuDvt, GhiChu = GhiChuSach(c), Cach = c.Cach, An = true });
                // dòng con vắng vì đang gộp, không phải vì bản vẽ mất món
                foreach (Dong r in ds.Where(x => x.Mat && d.GopTach.Any(g => g.MacDinhTach == tc.Tach.Contains(g.MaGop) && g.MaTach.Contains(x.Ma) && ds.Any(c => c.Ma == g.MaGop)))) r.GhiChu = r.GhiChu.Replace(MAT, DANG_GOP);
                // dòng chép nguyên từ lần trước: đổi bộ hao hụt thì số máy của nó cũng đổi, số người dùng sửa riêng thì giữ
                foreach (Dong r in ds.Where(x => (x.Cach == CachKl.Tay || x.Mat) && d.Tim(x.Ma) != null))
                {
                    double h = HaoHut(d, d.Tim(r.Ma));
                    if (r.HhRieng) r.SuaHh = true; else r.HaoHut = h;
                    r.HaoHutMay = h;
                }
            }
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

        /// Quy ước hao hụt của một mã; "" = chưa có quy ước, để 0 và nhắc (NhacHaoHut).
        static string MaHaoHut(VatTuKl v)
        {
            switch (v == null ? "" : v.Nhom)
            {
                case "day_tin_hieu": case "day_nguon": return "HH_DAY";
                case "cap": return "HH_CAP";
                case "ong_thep": case "ong_khi": return "HH_ONG"; // ong_khi: ống thép nhưng không vào quy tắc của ống nước
                case "ong_nhua": return "HH_ONG_NHUA";
                case "day_tiep_dia": return "HH_TIEP_DIA";
                case "ong_luon": return v.Ma == "ONG_LUON_KL" ? "HH_LUON_KL" : "HH_LUON_NHUA";
                case "ong_gio": return "HH_TON";
                default: return "";
            }
        }
        static double HaoHut(BoDuLieu d, VatTuKl v) { string q = MaHaoHut(v); return q == "" ? 0 : d.Tri(q); }

        class LanGop
        {
            readonly List<Mon> mon; readonly List<ThemKl> them; readonly List<KhuKl> khu; readonly BoDuLieu d; readonly TuyChonKl tc; readonly List<string> canhBao; readonly List<Dong> cu;
            readonly List<Dong> dong = new List<Dong>();
            readonly Dictionary<string, Dong> theoKhoa = new Dictionary<string, Dong>();
            readonly Dictionary<Dong, Dictionary<string, double>> themKhu = new Dictionary<Dong, Dictionary<string, double>>();
            readonly HashSet<Dong> suyRa = new HashSet<Dong>();
            readonly Dictionary<string, int> soTang = new Dictionary<string, int>();
            readonly List<BoQua> boQua = new List<BoQua>();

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
                NhacTayTrung(); NhacBoQua(); NhacHaoHut(); if (tc.CongThem) NhacTruc();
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
                GiuSuaTay(dong, cu.Where(c => c.Cach == CachKl.Tay || theoKhoa.ContainsKey(c.Khoa) || (c.Cach != CachKl.SuyRa && (c.May + c.Them > 0 || c.Mat))).ToList());
                foreach (Dong r in dong.Where(x => !themKhu.ContainsKey(x)))
                {
                    themKhu[r] = new Dictionary<string, double>();
                    // dòng chép từ lần trước còn mang dấu của bước gộp / tách lần đó
                    r.An = false; r.DienGiai.RemoveAll(s => s.StartsWith(DA_GOM, StringComparison.Ordinal) || s.StartsWith(DA_CO, StringComparison.Ordinal));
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

            /// Mỗi tổ hợp thành một nút ấn + một còi đèn, cộng vào số đếm rời; dòng tổ hợp không in nữa. Số gõ đè của dòng tổ hợp thay cho số đếm.
            void TachToHop()
            {
                GopTachKl g = d.GopTach.FirstOrDefault(x => x.MaGop == "BC_TOHOP");
                if (g == null || !DangTach(g)) return;
                foreach (Dong cha in dong.Where(r => r.Ma == g.MaGop).ToList())
                {
                    cha.An = true;
                    Dong go = cu.FirstOrDefault(c => c.Khoa == cha.Khoa && c.Cach != CachKl.Tay && !double.IsNaN(c.Chot));
                    double so = go != null ? go.Chot : cha.May;
                    foreach (string ma in g.MaTach)
                    {
                        Dong r = Lay(MucIn(d, ma, cha.Muc), ma, "");
                        if (go == null) foreach (KeyValuePair<string, double> p in cha.TheoKhu) Cong(r.TheoKhu, p.Key, p.Value);
                        else if (cha.TheoKhu.Count == 1) Cong(r.TheoKhu, cha.TheoKhu.Keys.First(), so); // nhiều khu: không biết số gõ của khu nào, Excel để ở cột CÔNG TRÌNH
                        r.May += so; r.Ngo |= cha.Ngo; if (cha.Cach > r.Cach) r.Cach = cha.Cach;
                        r.Handle.AddRange(cha.Handle);
                        r.DienGiai.Add("tách từ " + Gon(so) + " " + cha.Dvt + " " + cha.Ten + (go != null ? " (gõ tay, máy đếm " + Gon(cha.May) + ")" : ""));
                    }
                }
            }

            class Phan { public Dong R; public double Hs, Nhan = double.NaN; } // Nhan: số ghi ngay trong quy cách của dòng nguồn ("TỦ 2 CUỘN VÒI"), thay cho quy ước
            class BoQua { public string Thay, DienGiai; public double So; public List<Dong> DaCo; }

            static double SoCuon(QuyTacKl q, Dong r)
            {
                Match m = q.Nhan == "SO_HONG_TU" ? RE_SO_CUON.Match(TKPCCC.TinhToan.ChuVn.BoDau(r.QuyCach.Normalize(NormalizationForm.FormC).ToUpperInvariant())) : Match.Empty;
                return m.Success ? int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) : double.NaN;
            }

            void QuyTac(QuyTacKl q)
            {
                List<Dong> goc = dong.Where(r => !suyRa.Contains(r) && (r.Dung > 0 || !double.IsNaN(r.Chot))).ToList(); // gõ 0 cũng là người dùng đã quyết: không suy ra lại
                List<Dong> do_ = goc.Where(r => r.Dung > 0).ToList();
                if (q.CanCo != "" && !do_.Any(r => d.ThuocNhom(r.Ma, q.CanCo))) return;
                List<Phan> nguon = (from t in q.Tu
                                    from r in dong
                                    where d.ThuocNhom(r.Ma, t.Key) && r.Dung > 0 && (!suyRa.Contains(r) || t.Key == "nhom:ong_luon") && (q.TuMuc == "" || q.TuMuc == "=" || r.Muc == q.TuMuc) && r.QuyCach.Contains(q.Chu)
                                    select new Phan { R = r, Hs = t.Value, Nhan = SoCuon(q, r) }).ToList();
                if (q.Soat) { Soat(q, nguon, do_); return; }
                VatTuKl v = d.Tim(q.Ra);
                bool cai = new Dong { Dvt = v == null ? "" : v.Dvt }.DemCai;
                string thay = q.Thay == "" ? q.Ra : q.Thay;
                // Món đã có trên bản vẽ nằm ở mục nào cũng tính: bước quét không biết van, ống luồn thuộc hệ nào nên để ở mục mặc định của mã.
                List<Dong> daCo = goc.Where(r => d.ThuocNhom(r.Ma, thay)).ToList();
                List<IGrouping<string, Phan>> nhom = nguon.GroupBy(p => q.TuMuc == "=" ? p.R.Muc : "").ToList();
                // gõ ít hơn số đã vẽ là muốn ít đi: không suy ra bù phần chênh. Trừ số vẽ trước, rồi số gõ đè, rồi dòng thêm tay; câu báo ghi riêng từng phần
                var conLai = daCo.Where(r => !GoTay(r) || !nhom.Any(g => g.Key == r.Muc)).GroupBy(r => r.Cach == CachKl.Tay ? 2 : GoTay(r) ? 1 : 0).OrderBy(n => n.Key).ToList();
                double[] con = conLai.Select(n => n.Sum(r => Math.Max(r.Dung, r.May + r.Them))).ToArray();
                foreach (IGrouping<string, Phan> g in nhom)
                {
                    string muc = q.MucRa == "" ? MucIn(d, q.Ra, "") : q.MucRa == "=" ? g.First().R.Muc : q.MucRa;
                    double tong = Math.Max(0, Tinh(q, g, null));
                    if (cai) tong = Math.Ceiling(tong - 1e-6);
                    if (tong <= 0) continue;
                    // Hàng đếm cái: có một cái là lấy số đếm. Hàng đo mét: chỉ trừ phần đã vẽ, trừ khi người dùng đã tự quyết số của đúng mục này.
                    List<Dong> chan = daCo.Where(r => cai ? r.Muc == muc || q.TuMuc != "=" || r.Cach != CachKl.Tay : r.Muc == muc && GoTay(r)).ToList();
                    if (chan.Count > 0) { boQua.Add(new BoQua { Thay = thay, DienGiai = q.DienGiai, So = tong, DaCo = chan }); continue; }
                    double tru = 0; List<string> phan = new List<string>();
                    for (int i = 0; i < con.Length && !cai; i++)
                    {
                        double x = Math.Min(con[i], tong - tru);
                        if (x <= 0) continue;
                        con[i] -= x; tru += x;
                        phan.Add(string.Join(", ", conLai[i].Select(r => r.Ten).Distinct().ToArray()) + ": " + new[] { "bản vẽ đã có", "bạn đã gõ số", "bạn đã thêm tay" }[conLai[i].Key] + ", trừ " + So(x) + " " + v.Dvt);
                    }
                    if (tru > 0)
                    {
                        tong -= tru;
                        canhBao.Add(string.Join("; ", phan.ToArray()) + " vào số suy ra của mục " + d.TenMuc(muc) + (tong > 1e-6 ? ", còn suy ra thêm " + So(tong) + " " + v.Dvt + "." : ", không suy ra thêm."));
                        if (tong <= 1e-6) continue;
                    }
                    Dong ra = Lay(muc, q.Ra, "");
                    suyRa.Add(ra); ra.Cach = CachKl.SuyRa; ra.May += tong; ra.Ngo |= g.Any(p => p.R.Ngo);
                    Dong go = cu.FirstOrDefault(c => c.Khoa == ra.Khoa && c.Dvt == ra.Dvt && c.Cach != CachKl.Tay && !double.IsNaN(c.Chot));
                    if (go != null) ra.Chot = go.Chot; // ống luồn gõ đè thì hộp nối, khớp, kẹp theo số gõ
                    ra.Handle.AddRange(g.SelectMany(p => p.R.Handle));
                    ChiaKhu(q, g, ra, tong, cai, tru > 0 ? daCo : new List<Dong>());
                    ra.DienGiai.Add("suy ra từ " + CongThuc(q, g) + (tru > 0 ? " − " + So(tru) + " đã có" : "") + " = " + (cai ? Gon(tong) : So(tong)) + " " + ra.Dvt + " (" + q.DienGiai + "; căn cứ: " + q.CanCu + ")");
                }
            }

            static bool GoTay(Dong r) { return r.Cach == CachKl.Tay || !double.IsNaN(r.Chot); }

            /// Quy tắc bị bỏ vì đã có số: ghi vào diễn giải của dòng đó; bản vẽ đếm ít hơn tổng các quy tắc cùng ra món ấy thì nhắc.
            void NhacBoQua()
            {
                foreach (IGrouping<string, BoQua> g in boQua.GroupBy(b => b.Thay))
                {
                    List<Dong> co = g.SelectMany(b => b.DaCo).Distinct().ToList();
                    double dem = co.Sum(r => r.Dung), suy = g.Sum(b => b.So);
                    string theo = "theo quy tắc \"" + string.Join("\", \"", g.Select(b => b.DienGiai).Distinct().ToArray()) + "\" là " + Gon(suy);
                    co[0].DienGiai.Add(DA_CO + theo);
                    if (dem < suy - 1e-6 && !co.Any(GoTay)) canhBao.Add(co[0].Ten + ": bản vẽ đếm được " + Gon(dem) + ", " + theo + ". Đang lấy số đếm, không suy ra thêm: xem bản vẽ có thiếu ký hiệu không.");
                }
            }

            /// Dòng thêm tay luôn là dòng riêng, cộng vào số máy đo cùng mã (ống trục đứng, phần không vẽ): nhắc để người dùng xoá khi hai số là một.
            void NhacTayTrung()
            {
                List<string> s = new List<string>();
                foreach (Dong t in dong.Where(r => r.Cach == CachKl.Tay && r.Dung > 0))
                {
                    foreach (var g in dong.Where(r => r.Cach != CachKl.Tay && r.Ma == t.Ma && r.QuyCach == t.QuyCach).GroupBy(r => r.Dvt))
                    {
                        double may = g.Sum(r => r.Dung); Func<Dong, double, string> viet = (r, x) => r.DemCai ? Gon(x) : So(x);
                        if (may > 0) s.Add(t.Ten + " " + viet(g.First(), may) + (g.Key == t.Dvt ? " + " : " " + g.Key + " và ") + viet(t, t.Dung) + " " + t.Dvt);
                    }
                }
                if (s.Count > 0) canhBao.Add("Đang cộng cả số máy đo và dòng bạn thêm tay: " + string.Join("; ", s.ToArray()) + ". Hai số là cùng một chỗ trên công trình thì xoá dòng thêm tay.");
            }

            /// Hàng mét chưa có số hao hụt: bộ của người dùng có số mà định mức không có, hoặc không bộ nào có. Số 0 của tôn ống gió là số thật.
            void NhacHaoHut()
            {
                List<string> thieu = new List<string>();
                foreach (Dong r in dong.Where(x => x.Dvt == "m" && !x.An && x.Dung > 0))
                {
                    VatTuKl v = d.Tim(r.Ma); string ma = MaHaoHut(v);
                    if (v == null || v.Loai != "tuyen") continue;
                    QuyUocKl q = d.QuyUoc.FirstOrDefault(x => x.Ma == ma);
                    if ((q == null || (q.Tri == 0 && q.DinhMuc == 0 && q.Goc != 0)) && !thieu.Contains(r.Ten)) thieu.Add(r.Ten);
                }
                if (thieu.Count > 0) canhBao.Add("Chưa có quy ước hao hụt cho " + string.Join(", ", thieu.ToArray()) + ": đang để 0 %, sửa ở thẻ Quy ước hoặc cột Hao hụt.");
            }

            /// Trục đứng không vẽ trên mặt bằng, máy không biết có mấy trục: chỉ nhắc.
            void NhacTruc()
            {
                HashSet<string> coOng = new HashSet<string>(mon.Where(m => m.Khu != "" && m.Sl > 0 && (m.Ma == ChuaRo.ONG || d.ThuocNhom(m.Ma, "nhom:ong_thep"))).Select(m => m.Khu));
                if (coOng.Count < 2) return;
                List<double> san = khu.Where(k => coOng.Contains(k.Ten) && !double.IsNaN(k.CaoSan)).Select(k => k.CaoSan).ToList();
                double chenh = san.Count > 1 ? san.Max() - san.Min() : 0;
                canhBao.Add("Ống chữa cháy có ở " + coOng.Count + " khu: chưa cộng ống trục đứng giữa các tầng" + (chenh > 0 ? ", chênh cao sàn lớn nhất " + So(chenh) + " m" : "") + ". Bấm nút Thêm dòng ở thẻ Khối lượng, chọn đúng cỡ ống, gõ số trục × chiều cao: dòng đó cộng thêm vào số đo.");
            }

            /// khu = null: cả công trình. CoThi tính một lần cho cả nhóm nguồn, ChiaKhu tự đặt nó vào khu đầu tiên có nguồn.
            double Tinh(QuyTacKl q, IEnumerable<Phan> g, string k)
            {
                double chia = q.Chia != "" ? d.Tri(q.Chia) : 1, hs = (q.Nhan != "" ? d.Tri(q.Nhan) : 1) / chia, t = k == null && g.Any() ? q.CoThi : 0;
                if (double.IsInfinity(hs) || double.IsNaN(hs)) { canhBao.Add("Quy ước " + q.Chia + " đang bằng 0: bỏ quy tắc " + q.Ma + "."); return 0; }
                foreach (Phan p in g) { double s = k == null ? p.R.Dung : TheoKhu(p.R, k); t += p.Hs * s * (p.Hs <= 0 ? 1 : double.IsNaN(p.Nhan) ? hs : p.Nhan / chia); }
                return t;
            }

            double TheoKhu(Dong r, string k) { double a, b; r.TheoKhu.TryGetValue(k, out a); themKhu[r].TryGetValue(k, out b); return a + b; }

            /// Chia số suy ra về từng khu sao cho tổng các khu đúng bằng tổng đã làm tròn (làm tròn theo số cộng dồn).
            /// tru: các dòng đã vẽ được trừ khỏi số suy ra; khi đó chia theo phần còn thiếu của từng khu.
            void ChiaKhu(QuyTacKl q, IEnumerable<Phan> g, Dong ra, double tong, bool cai, List<Dong> tru)
            {
                List<string> ks = khu.Select(x => x.Ten).Concat(g.SelectMany(p => p.R.TheoKhu.Keys.Concat(themKhu[p.R].Keys))).Distinct().Where(k => g.Any(p => TheoKhu(p.R, k) > 0)).ToList();
                if (ks.Count > 1 && g.Any(p => p.Hs != 0 && !double.IsNaN(p.R.Chot))) return; // số gõ đè không biết của khu nào: Excel để ở cột CÔNG TRÌNH
                if (ks.Count > 1 && tru.Count > 0)
                {
                    if (tru.Any(r => !double.IsNaN(r.Chot))) return;
                    Dictionary<string, double> thieu = ks.ToDictionary(k => k, k => Math.Max(0, Tinh(q, g, k) - tru.Sum(r => TheoKhu(r, k)))); double tongThieu = thieu.Values.Sum();
                    if (tongThieu > 0) foreach (KeyValuePair<string, double> p in thieu) if (p.Value > 0) Cong(ra.TheoKhu, p.Key, tong * p.Value / tongThieu);
                    return;
                }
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
                Func<Phan, string> duoi = p => (q.Nhan != "" ? " × " + Gon(double.IsNaN(p.Nhan) ? d.Tri(q.Nhan) : p.Nhan) : "") + (q.Chia != "" ? " ÷ " + Gon(d.Tri(q.Chia)) : "");
                return string.Join(" + ", g.Select(p => p.R.Ten + (double.IsNaN(p.Nhan) ? "" : " [" + p.R.QuyCach + "]") + " " + (p.R.DemCai ? Gon(p.R.Dung) : So(p.R.Dung)) + (double.IsNaN(p.R.Chot) ? "" : " (gõ tay)") + (p.Hs == 0 ? "" : " × " + Gon(p.Hs) + (p.Hs > 0 ? duoi(p) : ""))).ToArray());
            }

            void Soat(QuyTacKl q, List<Phan> nguon, List<Dong> do_)
            {
                double dem = do_.Where(r => d.ThuocNhom(r.Ma, q.Ra)).Sum(r => r.Dung), suy = Math.Ceiling(Math.Max(0, Tinh(q, nguon, null)) - 1e-6);
                VatTuKl v = d.Tim(q.Ra);
                if (Math.Abs(dem - suy) > 1e-6) canhBao.Add((v == null ? q.Ra : v.Ten) + ": đếm được " + Gon(dem) + ", theo quy tắc \"" + q.DienGiai + "\" là " + Gon(suy) + " (căn cứ: " + q.CanCu + "). Xem lại bản vẽ.");
            }

            void GopTach(GopTachKl g)
            {
                if (g.MaTach.Contains("GIO_BOC_EI") && DangTach(g)) { BocEi(); return; } // tính cho mọi ống có ghi EI, kể cả khi không có ống hút khói
                List<Dong> cha = dong.Where(r => r.Ma == g.MaGop).ToList(), con = dong.Where(r => g.MaTach.Contains(r.Ma) && r.Dung > 0).ToList();
                if (cha.Count == 0 || g.MaGop == "BC_TOHOP") return; // tổ hợp: TachToHop đã làm; để gộp thì nút ấn, còi đèn đếm rời vẫn in riêng
                if (!DangTach(g))
                {
                    foreach (Dong c in con.Where(x => !GoTay(x))) // số người dùng gõ không bao giờ bị giấu
                    {
                        c.An = true;
                        (cha.FirstOrDefault(r => r.Muc == c.Muc) ?? cha[0]).DienGiai.Add(DA_GOM + c.Ten + " " + (c.DemCai ? Gon(c.Dung) : So(c.Dung)) + " " + c.Dvt);
                    }
                    return;
                }
                if (g.BoGop) { foreach (Dong r in cha) r.An = !GoTay(r) && con.Any(c => c.Muc == r.Muc); return; }
                if (g.MaGop == "HVT_TU") { VatTuKl v = d.Tim(g.MaGop); if (con.Count > 0) foreach (Dong r in cha.Where(x => v == null || x.Ten == v.Ten)) r.Ten = VO_TU; return; } // tên người dùng gõ cho dòng thêm tay thì giữ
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

        /// Ghi chú người dùng gõ, bỏ các câu máy nối vào.
        static string GhiChuSach(Dong c) { return RE_KHAC_DVT.Replace(c.GhiChu.Replace("; " + MAT, "").Replace(MAT, "").Replace("; " + DANG_GOP, "").Replace(DANG_GOP, ""), ""); }

        /// Chép số người dùng gõ từ lần bóc trước sang. Dòng thêm tay luôn đứng riêng, kể cả khi máy đo được cùng mã; dòng có số gõ đè mà bản vẽ không còn món thì vẫn giữ. Gọi lại với cùng cu thì không đổi gì.
        public static void GiuSuaTay(List<Dong> moi, List<Dong> cu)
        {
            Dictionary<string, Dong> may = new Dictionary<string, Dong>();
            List<Dong> daGiu = moi.Where(r => r.Cach == CachKl.Tay || r.Mat).ToList(); // lần gọi trước đã chen
            foreach (Dong r in moi.Except(daGiu)) may[r.Khoa] = r;
            HashSet<Dong> daChep = new HashSet<Dong>();
            foreach (Dong c in cu)
            {
                bool tay = c.Cach == CachKl.Tay;
                string ghiChu = GhiChuSach(c);
                Dong r = daGiu.FirstOrDefault(x => x.Khoa == c.Khoa && (x.Cach == CachKl.Tay) == tay);
                if (r != null) { daGiu.Remove(r); continue; }
                if (tay) { Chen(moi, c.Chep()); continue; }
                if (!may.TryGetValue(c.Khoa, out r) || !daChep.Add(r))
                {
                    if (!double.IsNaN(c.Chot))
                    {
                        Dong m = new Dong { Muc = c.Muc, Ma = c.Ma, QuyCach = c.QuyCach, Ten = c.Ten, Dvt = c.Dvt, Chot = c.Chot, HaoHut = c.HaoHut, HaoHutMay = c.HaoHutMay, SuaHh = c.SuaHh, ChotCu = c.ChotCu, ChotCuDvt = c.ChotCuDvt, Cach = c.Cach, Ngo = true, Mat = true, GhiChu = Noi(ghiChu, MAT) };
                        m.DienGiai.Add("số gõ tay " + Gon(c.Chot) + " " + c.Dvt + "; lần bóc trước máy ra " + Gon(c.May + c.Them));
                        Chen(moi, m);
                    }
                    continue;
                }
                r.GhiChu = ghiChu;
                double chot = c.Chot;
                if (c.Dvt == r.Dvt)
                {
                    if (!double.IsNaN(chot)) r.Chot = chot;
                    r.ChotCu = c.ChotCu; r.ChotCuDvt = c.ChotCuDvt;
                }
                else
                {
                    if (c.ChotCuDvt == r.Dvt) r.Chot = c.ChotCu;
                    bool co = !double.IsNaN(chot) || c.ChotCuDvt == r.Dvt;
                    r.ChotCu = co ? chot : c.ChotCu; r.ChotCuDvt = double.IsNaN(r.ChotCu) ? "" : co ? c.Dvt : c.ChotCuDvt;
                }
                if (!double.IsNaN(r.ChotCu) && double.IsNaN(r.Chot)) r.GhiChu = Noi(ghiChu, "số gõ tay cũ " + Gon(r.ChotCu) + " " + r.ChotCuDvt + " chưa áp vì dòng đã đổi sang " + r.Dvt);
                if (c.HhRieng) { r.HaoHut = c.HaoHut; r.SuaHh = true; }
            }
        }

        /// Một dòng người dùng đã sửa, dạng cất trong bản vẽ (KL_VietSua) và đọc lại.
        public static Dictionary<string, object> VietDong(Dong x)
        {
            Dictionary<string, object> o = new Dictionary<string, object> { { "muc", x.Muc }, { "ma", x.Ma }, { "qc", x.QuyCach }, { "ten", x.Ten }, { "dvt", x.Dvt }, { "cach", (int)x.Cach }, { "may", x.May + x.Them }, { "hh", x.HaoHut }, { "hh_may", x.HaoHutMay }, { "ghi", x.GhiChu } };
            if (!double.IsNaN(x.Chot)) o["chot"] = x.Chot; // JSON không có NaN
            if (!double.IsNaN(x.ChotCu)) o["chot_cu"] = x.ChotCu;
            if (x.ChotCuDvt != "") o["chot_cu_dvt"] = x.ChotCuDvt;
            if (x.SuaHh) o["sua_hh"] = true;
            if (x.Mat) o["mat"] = true;
            return o;
        }

        public static Dong DocDong(Dictionary<string, object> o)
        {
            Func<string, object> lay = k => { object v; return o.TryGetValue(k, out v) ? v : null; };
            Func<string, string> chu = k => Convert.ToString(lay(k) ?? "", CultureInfo.InvariantCulture);
            Func<string, double, double> so = (k, md) => lay(k) == null ? md : Convert.ToDouble(lay(k), CultureInfo.InvariantCulture);
            string ghi = chu("ghi"); // bản trước chưa cất "mat": nhận theo câu máy đã nối vào ghi chú
            return new Dong { Muc = chu("muc"), Ma = chu("ma"), QuyCach = chu("qc"), Ten = chu("ten"), Dvt = chu("dvt"), Cach = (CachKl)(int)so("cach", 0), May = so("may", 0), HaoHut = so("hh", 0), HaoHutMay = so("hh_may", 0),
                SuaHh = true.Equals(lay("sua_hh")), Mat = true.Equals(lay("mat")) || ghi.Contains(MAT) || ghi.Contains(DANG_GOP), GhiChu = ghi, Chot = so("chot", double.NaN), ChotCu = so("chot_cu", double.NaN), ChotCuDvt = chu("chot_cu_dvt") };
        }

        /// Hai lần bóc có cùng một vùng không: bấm lại hai góc không bao giờ trùng khít nên so các món bắt được: đối tượng ngoài cùng + chỗ đứng (cả mặt bằng trong một block lớn thì mọi món chung handle).
        /// Hai vùng rời hẳn nhau thì luôn khác, kể cả khi cùng không có món nào. khung null = cả bản vẽ hoặc chọn từng đối tượng.
        public static bool CungVung(List<Mon> a, List<double[]> khungA, List<Mon> b, List<double[]> khungB)
        {
            if (khungA != null && khungB != null && !khungA.Any(p => khungB.Any(q => p[0] <= q[2] && q[0] <= p[2] && p[1] <= q[3] && q[1] <= p[3]))) return false;
            // phụ kiện suy từ mạng ống mang toạ độ theo gốc riêng của mạng, ống sinh ra nó đã so rồi
            Func<Mon, string> dau = m => m.Ma.StartsWith("PK_", StringComparison.Ordinal) && !m.Nguon.StartsWith("block ", StringComparison.Ordinal) ? m.Handle
                : m.Handle + "|" + m.X.ToString("G9", CultureInfo.InvariantCulture) + "|" + m.Y.ToString("G9", CultureInfo.InvariantCulture);
            return new HashSet<string>(a.Select(dau)).SetEquals(b.Select(dau));
        }

        static string Noi(string a, string b) { return a == "" ? b : a + "; " + b; }
        static void Chen(List<Dong> ds, Dong r) { int i = ds.FindLastIndex(x => x.Muc == r.Muc); ds.Insert(i < 0 ? ds.Count : i + 1, r); }
    }
}
