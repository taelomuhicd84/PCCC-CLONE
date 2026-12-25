// Phép tính 18 — tính mức âm từng phòng, đem so với bộ yêu cầu của từng hệ, ra bảng và thuyết minh. Mọi số in ra là số đã đem so (làm tròn 0,1 dBA về phía bất lợi).
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.TinhToan.AmThanh
{
    public static partial class PhienAmThanh
    {
        class SoLoai
        {
            public LoaiTbAm T; public double Db, R = 1, P = double.NaN, Cao = double.NaN; public List<double> Nac = new List<double>();
            public double Muc(double p) { return T.He == HeAm.Loa ? TinhAmThanh.MucLoa(Db, p) : Db; }      // dB ở cách R
        }
        class SoPhong { public double On, Tran, H; public bool Ngu, Den; }                                  // H: cao điểm đo mức nhỏ nhất
        class NgTinh { public NguonAm G; public SoLoai S; public double X, Y, Z, L, P; }
        class Nen { public double Hdo, Hngu, Tran; public List<string> Loi = new List<string>(); public Dictionary<string, SoLoai> Loai = new Dictionary<string, SoLoai>(); }

        static Nen DocNen()
        {
            Nen c = new Nen();
            c.Hdo = Lay("AT_HDO", true, c.Loi); c.Hngu = Lay("AT_HNGU", true, c.Loi); c.Tran = Lay("AT_TRAN", true, c.Loi);
            foreach (string ma in new string[] { "AT_DL_CUA", "AT_DL_TUONG", "AT_DL_KINH" }) Lay(ma, false, c.Loi);
            return c;
        }

        static SoLoai DocLoai(string ma, Nen c)
        {
            SoLoai s;
            if (c.Loai.TryGetValue(ma, out s)) return s;
            LoaiTbAm t = DamBaoLoai(ma); s = new SoLoai { T = t }; int soLoi = c.Loi.Count; string ten = t.Ten + " (" + t.Ma + ")"; bool loa = t.He == HeAm.Loa;
            s.Db = DocO(t.Db, "dB", 40, 140, ten + (loa ? ", độ nhạy" : ", mức âm"), c.Loi);
            if (!loa) s.R = DocO(t.R, "m", 0.1, 30, ten + ", khoảng cách đo của hãng", c.Loi);
            s.Cao = DocO(t.Cao, "m", 0.3, 50, ten + ", cao lắp", c.Loi);
            if (loa) { s.Nac = DocNac(t.Nac, ten, c.Loi); s.P = DocO(t.CongSuat, "W", 0.1, 1000, ten + ", công suất đang dùng", c.Loi); }
            if (c.Loi.Count == soLoi && (double.IsNaN(s.Db) || double.IsNaN(s.R) || loa && double.IsNaN(s.P) || !t.GanTran && double.IsNaN(s.Cao)))
                c.Loi.Add(ten + ": thiếu " + (loa ? "độ nhạy, công suất đang dùng" : "mức âm, khoảng cách đo") + (t.GanTran ? "" : " hoặc cao lắp") + "; lấy ở catalogue của hãng.");
            c.Loai[ma] = s;
            return s;
        }

        static SoPhong DocPhong(MatBangAm m, int i, Nen c)
        {
            PhongAm p = m.Phong[i]; SoPhong s = new SoPhong { Ngu = LaNgu(p) };
            s.On = DocO(p.OnNen, "dBA", 0, 130, p.Nhan + ", ồn nền", c.Loi);
            if (p.OnNen.Trim().Length == 0) s.On = Lay("AT_ON_" + LoaiCua(p).Ma, true, c.Loi);
            s.Tran = DocO(p.CaoTran, "m", 1.5, 50, p.Nhan + ", cao trần", c.Loi);
            if (p.CaoTran.Trim().Length == 0) s.Tran = c.Tran;
            s.H = s.Ngu ? c.Hngu : c.Hdo;
            s.Den = p.CoDen || m.Nguon.Exists(g => g.Phong == i && DamBaoLoai(g.Ma).Den);
            return s;
        }

        static NgTinh DocNguon(NguonAm g, SoLoai s, double tran, Nen c)
        {
            NgTinh n = new NgTinh { G = g, S = s, X = g.X, Y = g.Y };
            n.Z = DocO(g.Cao, "m", 0.3, 50, g.Nhan + ", cao lắp", c.Loi);
            if (g.Cao.Trim().Length == 0) n.Z = double.IsNaN(s.Cao) ? tran : s.Cao;
            if (n.Z > tran + 1e-9) c.Loi.Add((g.Nhan.Length > 0 ? g.Nhan + ", " : "") + s.T.Ten + ": cao lắp " + V(n.Z) + " m lớn hơn cao trần " + V(tran) + " m" + (g.Phong < 0 ? "" : " của " + Mb[g.Mb].Phong[g.Phong].Nhan) + ".");
            n.P = DocO(g.CongSuat, "W", 0.1, 1000, g.Nhan + ", công suất", c.Loi);
            if (g.CongSuat.Trim().Length == 0) n.P = s.P;
            n.L = c.Loi.Count > 0 ? double.NaN : s.Muc(n.P);
            return n;
        }

        static Func<int, double, double, double> VachCho(MatBangAm m, List<NguonAm> ds, int phong)
        {
            return m.Vach != null ? m.Vach(ds) : (i, x, y) => ds[i].Phong == phong ? 0 : double.PositiveInfinity;
        }

        /// ΣΔL theo ba ô AT_DL_* đang đặt; cho phần quét ráp hàm Vach từ số vách mỗi loại mà tia đi qua.
        public static double DeltaL(int soTuong, int soCua, int soKinh)
        {
            List<string> loi = new List<string>();
            return TinhAmThanh.DeltaL(soTuong, soCua, soKinh, Lay("AT_DL_TUONG", false, loi), Lay("AT_DL_CUA", false, loi), Lay("AT_DL_KINH", false, loi));
        }

        static double MucTu(NgTinh n, double dl, double x, double y, double h)
        {
            return TinhAmThanh.MucTai(n.L, n.S.R, Math.Max(R_MIN, TinhAmThanh.KhoangCach(x - n.X, y - n.Y, h - n.Z)), dl);
        }
        static double MucTaiDiem(List<NgTinh> ng, Func<int, double, double, double> vach, double x, double y, double h)
        {
            double e = 0;
            for (int i = 0; i < ng.Count; i++) { double dl = vach(i, x, y); if (!double.IsPositiveInfinity(dl)) e += TinhAmThanh.NangLuong(MucTu(ng[i], dl, x, y, h)); }
            return TinhAmThanh.MucCua(e);
        }

        /// Hàm mức âm tín hiệu (dBA) của một hệ tại (x, y) trong một phòng, ở đúng cao đo của phòng: cho LuoiDiem.Tinh vẽ bản đồ. −∞ = không nghe. Số liệu còn thiếu ⇒ null.
        public static Func<double, double, double> Truong(HeAm he, int mb, int phong)
        {
            Nen c = DocNen(); MatBangAm m = Mb[mb]; SoPhong s = DocPhong(m, phong, c); List<NgTinh> ng = DocHe(m, he, c);
            if (c.Loi.Count > 0) return null;
            Func<int, double, double, double> v = VachCho(m, ng.Select(n => n.G).ToList(), phong);
            return (x, y) => MucTaiDiem(ng, v, x, y, s.H);
        }
        static List<NgTinh> DocHe(MatBangAm m, HeAm he, Nen c)
        {
            return m.Nguon.Where(g => g.He == he).Select(g => DocNguon(g, DocLoai(g.Ma, c), g.Phong < 0 ? c.Tran : DocPhong(m, g.Phong, c).Tran, c)).ToList();
        }

        static bool Truoc(double x, double y, double x2, double y2) { return Math.Abs(y - y2) > 1e-6 ? y > y2 : x < x2; }

        static KqPhongAm Kiem1(MatBangAm m, int mb, int i, HeAm he, SoPhong s, List<NgTinh> ng, Nen c)
        {
            PhongAm p = m.Phong[i]; LuatAm l = TinhAmThanh.Luat(he, s.Ngu);
            KqPhongAm k = new KqPhongAm { Mb = mb, P = i, He = he, Ten = p.Nhan, LoaiPhong = LoaiCua(p).Ten, Ngu = s.Ngu, On = s.On, Can = TinhAmThanh.Can(l, s.On), TranTh = TinhAmThanh.TranTinHieu(l, s.On),
                SoTb = ng.Count(n => n.G.Phong == i) };
            if (p.Diem.Count == 0) { k.Muc = MucDat.CanhBao; k.LyDo = "phòng nhỏ hơn bước lưới, chưa có điểm đo"; k.Vuot = double.NaN; k.Min = k.MinTong = k.Max = double.NaN; return k; }
            Func<int, double, double, double> v = VachCho(m, ng.Select(n => n.G).ToList(), i);
            double min = double.PositiveInfinity, max = double.NegativeInfinity;
            List<double[]> diem = p.Diem.Concat(ng.Where(n => n.G.Phong == i).Select(n => new double[] { n.X, n.Y })).ToList();
            for (int j = 0; j < diem.Count; j++)
            {
                double x = diem[j][0], y = diem[j][1], a = MucTaiDiem(ng, v, x, y, c.Hdo);
                if (a > max + 1e-9 || (a == max || Math.Abs(a - max) <= 1e-9) && Truoc(x, y, k.XMax, k.YMax)) { max = a; k.XMax = x; k.YMax = y; }
                if (j >= p.Diem.Count) continue;                                                            // chỗ ngay dưới thiết bị chỉ dùng tìm mức lớn nhất
                double b = s.H == c.Hdo ? a : MucTaiDiem(ng, v, x, y, s.H);
                if (b < min - 1e-9 || (b == min || Math.Abs(b - min) <= 1e-9) && Truoc(x, y, k.XMin, k.YMin)) { min = b; k.XMin = x; k.YMin = y; }
            }
            k.Min = TinhAmThanh.Xuong(min); k.MinTong = TinhAmThanh.Xuong(TinhAmThanh.Cong(min, s.On)); k.Vuot = TinhAmThanh.Xuong(k.Min - s.On);
            k.Max = TinhAmThanh.Len(l.Tong ? TinhAmThanh.Cong(max, s.On) : max);
            List<string> ld = new List<string>();
            if (double.IsNegativeInfinity(k.Min)) ld.Add("có chỗ không nghe thấy");
            else
            {
                if (!DuMin(k, l)) ld.Add((l.Tong ? "mức tổng " + V1(k.MinTong) : "mức " + V1(k.Min)) + " < " + V(l.Min));
                if (!DuVuot(k, l)) ld.Add("vượt ồn " + V1(k.Vuot) + " < " + V(l.Vuot));
            }
            if (!DuoiTran(k, l)) ld.Add("lớn nhất " + V1(k.Max) + " > " + V(l.Tran));
            k.Muc = ld.Count == 0 ? MucDat.Dat : MucDat.KhongDat;
            if (BatKha(k)) { ld.Add("ồn nền " + V(s.On) + ": không mức âm nào vừa đủ vừa không quá trần"); if (s.Den && DuoiTran(k, l)) k.Muc = MucDat.CanhBao; }
            k.LyDo = string.Join("; ", ld.ToArray());
            return k;
        }
        static bool DuMin(KqPhongAm k, LuatAm l) { return double.IsNaN(l.Min) || (l.Tong ? k.MinTong : k.Min) >= l.Min - 1e-9; }
        static bool DuVuot(KqPhongAm k, LuatAm l) { return k.Vuot >= l.Vuot - 1e-9; }
        static bool DuoiTran(KqPhongAm k, LuatAm l) { return k.Max <= l.Tran + 1e-9; }
        static bool BatKha(KqPhongAm k) { return k.Can > k.TranTh + 1e-9; }

        static KqLoaAm KiemLoa(NgTinh n, SoPhong s, double tran)
        {
            KqLoaAm k = new KqLoaAm { G = n.G, Pw = n.P, L1 = n.L, On = s == null ? double.NegativeInfinity : s.On, Cao = n.Z };
            k.L3 = TinhAmThanh.MucTai(n.L, n.S.R, H("loa_r"), 0); k.Tong = TinhAmThanh.Xuong(TinhAmThanh.Cong(k.L3, k.On));
            if (!n.S.T.GanTran) k.CachTran = Math.Round(tran - n.Z, 6);
            List<string> ld = new List<string>();
            if (!Du3m(k)) ld.Add("mức tổng ở " + V(H("loa_r")) + " m " + V1(k.Tong) + " < " + V(H("loa_tong")));
            if (!DuCao(k)) ld.Add("cao " + V(k.Cao) + " < " + V(H("loa_cao")) + " m");
            if (!DuCachTran(k)) ld.Add("cách trần " + V(k.CachTran) + " < " + V(H("loa_cach_tran")) + " m");
            k.Muc = ld.Count == 0 ? MucDat.Dat : MucDat.KhongDat; k.LyDo = string.Join("; ", ld.ToArray());
            return k;
        }
        static bool Du3m(KqLoaAm k) { return k.Tong >= H("loa_tong") - 1e-9; }
        static bool DuCao(KqLoaAm k) { return double.IsNaN(k.CachTran) || k.Cao >= H("loa_cao") - 1e-9; }
        static bool DuCachTran(KqLoaAm k) { return double.IsNaN(k.CachTran) || k.CachTran >= H("loa_cach_tran") - 1e-9; }

        /// Tính số liệu của phiên. Loi khác rỗng ⇒ không có số.
        public static KqAmThanh Tinh()
        {
            KqAmThanh kq = new KqAmThanh(); Nen c = DocNen(); DamBaoThamSo();
            kq.G1 = XetG1(kq.Loi, out kq.CauG1);
            if (!Mb.Exists(m => m.Phong.Exists(p => p.DuocKiem))) c.Loi.Add(CauKhongPhong());
            bool coLoa = CoHe(HeAm.Loa), coCoi = CoHe(HeAm.Coi) || !coLoa;                                 // chỉ quét bản vẽ loa: không kiểm hệ còi
            for (int mb = 0; mb < Mb.Count; mb++)
            {
                MatBangAm m = Mb[mb]; Dictionary<int, SoPhong> sp = new Dictionary<int, SoPhong>();
                for (int i = 0; i < m.Phong.Count; i++) if (m.Phong[i].DuocKiem) sp[i] = DocPhong(m, i, c);
                foreach (HeAm he in new HeAm[] { HeAm.Coi, HeAm.Loa })
                {
                    if (!(he == HeAm.Coi ? coCoi : coLoa) || !CanKiem(m, he)) continue;
                    List<NgTinh> ng = DocHe(m, he, c);
                    if (c.Loi.Count > 0) continue;
                    foreach (int i in sp.Keys.OrderBy(j => m.Phong[j].Nhan, StringComparer.Ordinal)) kq.Phong.Add(Kiem1(m, mb, i, he, sp[i], ng, c));
                    if (he == HeAm.Loa) foreach (NgTinh n in ng) { SoPhong s = n.G.Phong < 0 ? null : DocPhong(m, n.G.Phong, c); kq.Loa.Add(KiemLoa(n, s, s == null ? c.Tran : s.Tran)); }
                }
            }
            kq.Loi.AddRange(c.Loi); kq.Loi = kq.Loi.Distinct().ToList();
            if (kq.Loi.Count > 0) { kq.Phong.Clear(); kq.Loa.Clear(); return kq; }
            LapSo(kq, c);
            return kq;
        }
        /// Cùng tầng có mặt bằng báo cháy và mặt bằng loa vẽ riêng, quét chung một cửa sổ: mỗi mặt bằng chỉ kiểm hệ vẽ trên nó.
        /// Chỉ bỏ kiểm khi hai mặt bằng bù nhau (mỗi bên đúng một hệ, xét thiết bị có thật trên bản vẽ) và bên kia còn phòng được kiểm; không thì khu quên vẽ loa ra ĐẠT.
        static bool CanKiem(MatBangAm m, HeAm he)
        {
            return m.Ten.Length == 0 || !ChiCo(m, he == HeAm.Coi ? HeAm.Loa : HeAm.Coi) || !Mb.Exists(x => x != m && x.Ten == m.Ten && ChiCo(x, he) && x.Phong.Exists(p => p.DuocKiem));
        }
        static bool CoThat(MatBangAm m, HeAm he) { return m.Nguon.Exists(g => g.He == he && !g.DeXuat); }
        static bool ChiCo(MatBangAm m, HeAm he) { return CoThat(m, he) && !m.Nguon.Exists(g => g.He != he && !g.DeXuat); }
        /// Tên kèm hệ đang vẽ: hai mặt bằng trùng tên tầng vẫn phân biệt được.
        static string TenMb(MatBangAm m)
        {
            return (m.Ten.Length > 0 ? m.Ten : "Mặt bằng " + (Mb.IndexOf(m) + 1)) + " (mặt bằng " + (ChiCo(m, HeAm.Coi) ? "chỉ có còi, chuông" : ChiCo(m, HeAm.Loa) ? "chỉ có loa" : "có còi, chuông, loa") + ")";
        }
        /// Các mặt bằng không kiểm hệ he vì hệ đó vẽ ở mặt bằng khác cùng tên tầng.
        static List<string> BoKiem(HeAm he) { return Mb.Where(m => m.Phong.Exists(p => p.DuocKiem) && !CanKiem(m, he)).Select(m => TenMb(m)).GroupBy(s => s).Select(g => g.Count() == 1 ? g.Key : g.Key.Replace("(mặt bằng", "(" + g.Count() + " mặt bằng")).ToList(); }

        static string LyDoKhong(PhongAm p) { return p.Nhan + " (" + (p.Kiem != "Không" ? p.LyDoBo : p.LyDoBo.Length > 0 ? "người dùng đã tự soát" : "người dùng bỏ") + ")"; }
        static string CauKhongPhong()
        {
            List<PhongAm> bo = Mb.SelectMany(m => m.Phong).ToList();
            return bo.Count == 0 ? "Chưa có phòng nào để kiểm: quét mặt bằng." : "Không phòng nào được kiểm: " + Ke(bo.Select(p => LyDoKhong(p))) + ". Đánh dấu Kiểm ở thẻ Phòng cho phòng cần tính.";
        }
        public static bool CoHe(HeAm he) { return Mb.Exists(m => m.Nguon.Exists(g => g.He == he)); }

        /// Công trình có thuộc Bảng G.1 (phải có hệ loa) không. Thiếu số để kết luận ⇒ ThieuSo, cau nói thiếu gì.
        static ThuocG1 XetG1(List<string> loi, out string cau)
        {
            int c = Array.IndexOf(CONG_TRINH, Tim(DamBaoThamSo(), "AT_CT_LOAI").GiaTri);
            double tang = Lay("AT_CT_TANG", false, loi), ham = Lay("AT_CT_HAM", false, loi), nguoi = Lay("AT_CT_NGUOI", false, loi), dt = Lay("AT_CT_DT", false, loi), xe = Lay("AT_CT_XE", false, loi), dai = Lay("AT_CT_DAI", false, loi);
            List<string> thieu = new List<string>(); string co = null;
            if ((c == 1 || c == 2) && tang > H("g1_tang")) co = "mục 1: cao " + V(tang) + " tầng, trên " + V(H("g1_tang")) + " tầng";
            else if ((c == 1 || c == 2) && ham >= H("g1_ham")) co = "mục 1: " + V(ham) + " tầng hầm, từ " + V(H("g1_ham")) + " tầng hầm trở lên";
            else if (c == 2 && nguoi >= H("g1_nguoi")) co = "mục 2: " + V(nguoi) + " người trên một tầng, từ " + V(H("g1_nguoi")) + " người trở lên";
            else if (xe >= H("g1_xe")) co = "mục 3: nhà để xe kín " + V(xe) + " m², từ " + V(H("g1_xe")) + " m² trở lên";
            else if (c == 4 && dt >= H("g1_sx_dt") && nguoi >= H("g1_sx_nguoi")) co = "mục 4: nhà sản xuất " + V(dt) + " m², " + V(nguoi) + " người trên một tầng";
            else if (c == 5 && dai >= H("g1_ham_dai")) co = "mục 5: hầm dài " + V(dai) + " m, từ " + V(H("g1_ham_dai")) + " m trở lên";
            else if (c == 6) co = "mục 6: không phụ thuộc quy mô";
            if (co != null) { cau = "Thuộc Bảng G.1 " + co; return ThuocG1.Co; }
            if (c <= 0) thieu.Add("loại công trình");
            if (c == 1 || c == 2) { if (double.IsNaN(tang)) thieu.Add("số tầng nổi"); if (double.IsNaN(ham)) thieu.Add("số tầng hầm"); }
            if (c == 2 && double.IsNaN(nguoi)) thieu.Add("số người trên một tầng");
            if (c == 3 && double.IsNaN(xe)) thieu.Add("diện tích nhà để xe");
            if (c == 4 && !(dt < H("g1_sx_dt")) && !(nguoi < H("g1_sx_nguoi"))) { if (double.IsNaN(dt)) thieu.Add("diện tích sàn nhà sản xuất"); if (double.IsNaN(nguoi)) thieu.Add("số người trên một tầng"); }
            if (c == 5 && double.IsNaN(dai)) thieu.Add("chiều dài hầm");
            cau = thieu.Count > 0 ? "Chưa xét được, thiếu: " + string.Join(", ", thieu.ToArray()) : "Không thuộc Bảng G.1 theo số đã nhập";
            return thieu.Count > 0 ? ThuocG1.ThieuSo : ThuocG1.Khong;
        }

        static string MoTaMuc(LoaiTbAm t, string congSuat) { return t.He == HeAm.Loa ? t.Db + " dB (1 W, 1 m), nấc " + congSuat + " W" : t.Db + " dB ở " + t.R + " m"; }
        static string NguonSoLieu(LoaiTbAm t)
        {
            MauAm m = ThuVien(t.He).Find(x => x.Ma == t.Mau);
            return m != null && t.Db == V(m.Db) && t.R == V(m.R) ? m.Ten + ", " + m.Nguon : "người dùng nhập";
        }

        // ----- thuyết minh -----
        static string TenHe(HeAm he) { return he == HeAm.Coi ? "Còi, chuông" : "Loa"; }

        static void KiemChung(SoTinh so, List<KqPhongAm> ds, string ten, string dk, Func<KqPhongAm, bool> dat, Func<KqPhongAm, double> du, Func<KqPhongAm, double> tri, string canCu)
        {
            if (ds.Count == 0) return;
            List<KqPhongAm> hong = ds.FindAll(k => !dat(k)); KqPhongAm x = ds.OrderBy(du).First();
            PhepKiem q = so.ThemKiem(ten, dk, (ds.Count - hong.Count) + "/" + ds.Count + " phòng đạt; bất lợi nhất " + V1(tri(x)) + (double.IsInfinity(tri(x)) ? "" : " dBA") + " (" + x.Ten + ")", hong.Count == 0, false, canCu);
            if (hong.Count > 0) q.GhiChu = "Không đạt: " + Ke(hong.Select(k => k.Ten)) + ".";
        }

        // Lý do bỏ của bộ nhận vùng là giếng, ngoài nhà: không có người phải nghe. Bỏ vì hình vẽ thì tuỳ: vùng có tên phòng là phòng thật, không tên là ô trống, hình chi tiết
        static readonly System.Text.RegularExpressions.Regex KHONG_NGUOI = new System.Text.RegularExpressions.Regex("không có người|^hộp kỹ thuật|^giếng|ngoài nhà", System.Text.RegularExpressions.RegexOptions.IgnoreCase),
            VI_HINH = new System.Text.RegularExpressions.Regex("dấu X|gạch chéo|ngoài đường trục|cụm nhỏ", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        static void LapSo(KqAmThanh kq, Nen c)
        {
            SoTinh so = kq.So = new SoTinh(); List<string> dau = new List<string>();                        // dau: in đầu thuyết minh, đầu ô tóm tắt
            so.TieuDe = "Thuyết minh mức âm thiết bị báo cháy, loa — " + Tim(Ts, "AT_TEN").GiaTri; so.HangMuc = TEN; so.BanVe = BanVe; so.CheDo = BanVe.Length == 0 ? "Nhập tay" : "Theo bản vẽ"; so.DsThamSo = Ts;
            string bon = V(H("coi_on_den"));
            int dx = ChuaVe(Mb);
            if (dx > 0) dau.Add("Kết quả đã kể " + dx + " thiết bị ĐỀ XUẤT chưa có trên bản vẽ. Chỉ đúng khi các thiết bị này được lắp.");
            foreach (HeAm he in new HeAm[] { HeAm.Coi, HeAm.Loa })
            {
                List<KqPhongAm> ds = kq.Phong.FindAll(k => k.He == he);
                List<string> rieng = BoKiem(he); string tenHe = TenHe(he).ToLowerInvariant();
                if (rieng.Count > 0) so.ThemKiem(TenHe(he) + ": vẽ ở mặt bằng khác cùng tên tầng", "mặt bằng nào cũng được kiểm", "chỉ kiểm ở mặt bằng có vẽ " + tenHe, false, true, "").GhiChu = "Không kiểm " + tenHe + " ở: " + Ke(rieng) + ". Hai mặt bằng cùng tên tầng là hai khu khác nhau thì khu này CHƯA được kiểm " + tenHe + ": quét riêng từng khu.";
                List<MatBangAm> khong = Mb.FindAll(m => CoThat(m, he) && !m.Phong.Exists(p => p.DuocKiem) && (m.Phong.Count == 0 || m.Phong.Exists(p => p.Kiem.Length == 0)));   // người dùng tự bỏ mọi phòng thì không nhắc
                if (khong.Count > 0) so.ThemKiem(TenHe(he) + ": mặt bằng không có phòng nào được kiểm", "có " + tenHe + " thì có phòng được kiểm", khong.Count + " mặt bằng", false, true, "").GhiChu = string.Join("; ", khong.Select(m => TenMb(m) + ": " + (m.Phong.Count == 0 ? "không nhận được phòng nào" : Ke(m.Phong.Select(p => LyDoKhong(p))))).ToArray()) + ". Đánh dấu Kiểm ở thẻ Phòng, hoặc vẽ vùng phòng rồi quét lại. Đã tự soát, không có người phải nghe (mái, sân) thì đánh dấu rồi bỏ dấu.";
                if (ds.Count == 0) continue;
                LuatAm l = TinhAmThanh.Luat(he, false), ln = TinhAmThanh.Luat(he, true); string t = TenHe(he) + ": "; Func<KqPhongAm, LuatAm> lu = k => k.Ngu ? ln : l;
                List<KqPhongAm> do_ = ds.FindAll(k => !double.IsNaN(k.Min)), dbk = do_.FindAll(k => k.Muc == MucDat.CanhBao), xet = do_.FindAll(k => k.Muc != MucDat.CanhBao);
                if (he == HeAm.Coi) KiemChung(so, xet, t + "mức âm ở mọi vị trí", "≥ " + V(l.Min) + " dBA; khu vực ngủ ≥ " + V(ln.Min) + " dBA", k => DuMin(k, lu(k)), k => k.Min - lu(k).Min, k => k.Min, l.CanCu);
                else KiemChung(so, xet.FindAll(k => k.Ngu), t + "mức tổng trong phòng ngủ", "≥ " + V(ln.Min) + " dBA, kể cả ồn nền", k => DuMin(k, ln), k => k.MinTong, k => k.MinTong, l.CanCu);
                KiemChung(so, xet, t + "vượt ồn nền", "≥ " + V(l.Vuot) + " dBA" + (l.Vuot == ln.Vuot ? "" : "; khu vực ngủ ≥ " + V(ln.Vuot) + " dBA"), k => DuVuot(k, lu(k)), k => k.Vuot - lu(k).Vuot, k => k.Vuot, l.CanCu);
                KiemChung(so, do_, t + (l.Tong ? "mức tổng lớn nhất" : "mức âm lớn nhất"), "≤ " + V(l.Tran) + " dBA", k => DuoiTran(k, lu(k)), k => -k.Max, k => k.Max, l.CanCu);
                if (dbk.Count > 0) so.ThemKiem(t + "ồn nền quá lớn", "có mức âm vừa đủ vừa không quá trần", dbk.Count + " phòng không có", false, true, l.CanCu).GhiChu = Ke(dbk.Select(k => k.Ten)) + ": báo cháy ở đây dựa vào đèn chớp.";
                if (do_.Count < ds.Count) so.ThemKiem(t + "phòng chưa có điểm đo", "mọi phòng đều có điểm đo", (ds.Count - do_.Count) + " phòng", false, true, "").GhiChu = Ke(ds.Except(do_).Select(k => k.Ten)) + ": giảm bước lưới rồi quét lại.";
            }
            if (!kq.Phong.Exists(k => k.He == HeAm.Coi))
            {
                so.ThemKiem("Còi, chuông", "mức âm ở mọi vị trí", "không thấy trong vùng quét, chưa kiểm", true, false, TC).Muc = MucDat.ThongTin;
                dau.Add("Vùng quét chỉ có loa: còi, chuông báo cháy CHƯA được kiểm.");
            }
            List<PhongAm> sot = Mb.SelectMany(m => m.Phong).Where(p => p.Kiem.Length == 0 && p.LyDoBo.Length > 0 && (VI_HINH.IsMatch(p.LyDoBo) ? CoTen(p.Ten, p.LyDoBo) : !KHONG_NGUOI.IsMatch(p.LyDoBo))).ToList();
            if (sot.Count > 0) so.ThemKiem("Phòng chưa kiểm", "nghe được ở tất cả các vị trí", sot.Count + " phòng bộ nhận vùng xếp ngoài", false, true, kq.Phong.Exists(k => k.He == HeAm.Coi) ? TC : QC).GhiChu = Ke(sot.Select(p => LyDoKhong(p))) + ". Đánh dấu Kiểm ở thẻ Phòng để tính. Phòng nào đã tự soát thì đánh dấu rồi bỏ dấu ô Kiểm: hết nhắc.";
            List<string> chua = MoPhong.MatBangMp.ChuaTinh(LuuY);
            if (chua.Count > 0)
            {
                so.ThemKiem("Phần chưa tính của lần quét", "đọc chắc và tính hết mọi phòng", chua.Count + " điều phải soát", false, true, "").GhiChu = string.Join(" ", chua.ToArray());
                dau.Add("Lần quét còn " + chua.Count + " điều chưa tính hoặc đọc chưa chắc, ghi ở phép kiểm \"Phần chưa tính của lần quét\": kết quả chưa phủ hết mặt bằng.");
            }
            List<PhongAm> khac = Mb.SelectMany(m => m.Phong).Where(p => p.DuocKiem && (p.Loai + p.Ngu).Length == 0 && LoaiCua(p).Ma == "KHAC").ToList();
            if (khac.Count > 0) dau.Add("Tên không cho biết loại phòng, đang KHÔNG coi là khu vực ngủ; chưa gõ ồn nền thì lấy " + Tim(Ts, "AT_ON_KHAC").GiaTri + " dBA: " + string.Join("; ", khac.Select(p => p.Nhan).ToArray()) + ". Phòng nào có người ngủ thì đổi Loại phòng ở thẻ Phòng, mức cần sẽ cao hơn.");
            if (Tim(Ts, "AT_TRAN").Nguon == NguonSo.MacDinh)
            {
                List<string> tran = Mb.SelectMany(m => m.Phong.Where((p, i) => p.DuocKiem && p.CaoTran.Trim().Length == 0 && m.Nguon.Exists(g => g.Phong == i && g.Cao.Trim().Length == 0 && DamBaoLoai(g.Ma).GanTran && DamBaoLoai(g.Ma).Cao.Trim().Length == 0))).Select(p => p.Nhan).ToList();
                if (tran.Count > 0) dau.Add("Thiết bị gắn trần đang tính ở cao trần mặc định " + V(c.Tran) + " m (quy ước), trần thật cao hơn thì âm yếu hơn số tính: " + Ke(tran) + ". Gõ cao trần thật ở thẻ Phòng, hoặc Cao trần chung ở thẻ Tham số.");
                List<string> loaTuong = kq.Loa.Where(k => !double.IsNaN(k.CachTran) && (k.G.Phong < 0 || Mb[k.G.Mb].Phong[k.G.Phong].CaoTran.Trim().Length == 0)).Select(k => k.G.Nhan + (k.G.Phong < 0 ? "" : " (" + Mb[k.G.Mb].Phong[k.G.Phong].Nhan + ")")).ToList();
                if (loaTuong.Count > 0) dau.Add("Loa gắn tường đang kiểm cách trần theo cao trần mặc định " + V(c.Tran) + " m (quy ước), trần thật thấp hơn thì có thể không đủ " + V(H("loa_cach_tran")) + " m: " + Ke(loaTuong) + ". Gõ cao trần thật ở thẻ Phòng, hoặc Cao trần chung ở thẻ Tham số.");
            }
            so.LuuYDau = string.Join("\n", dau.ToArray());
            if (kq.Loa.Count > 0)
            {
                List<KqLoaAm> la = kq.Loa.FindAll(k => { List<double> nac = c.Loai[k.G.Ma].Nac; return nac.Count > 0 && !nac.Exists(x => Math.Abs(x - k.Pw) <= 1e-6); });
                if (la.Count > 0) so.ThemKiem("Loa: nấc công suất", "đúng một nấc của hãng", la.Count + "/" + kq.Loa.Count + " loa dùng số không có trong các nấc", false, true, "catalogue").GhiChu = Ke(la.Select(k => k.G.Nhan + " " + V(k.Pw) + " W")) + ".";
                KiemLoaChung(so, kq.Loa, "Loa: mức tổng ở cách loa " + V(H("loa_r")) + " m", "≥ " + V(H("loa_tong")) + " dBA, kể cả ồn nền", k => Du3m(k), k => V1(k.Tong) + " dBA", k => k.Tong);
                List<KqLoaAm> tuong = kq.Loa.FindAll(k => !double.IsNaN(k.CachTran));
                KiemLoaChung(so, tuong, "Loa gắn tường: cao đỉnh loa", "≥ " + V(H("loa_cao")) + " m từ sàn", k => DuCao(k), k => V(k.Cao) + " m", k => k.Cao);
                KiemLoaChung(so, tuong, "Loa gắn tường: cách trần", "≥ " + V(H("loa_cach_tran")) + " m", k => DuCachTran(k), k => V(k.CachTran) + " m", k => k.CachTran);
            }
            // đèn chớp: 5.11.3.1.1 và H.4 cùng ngưỡng 95 dBA
            List<string> onTo = new List<string>(), thieuDen = new List<string>(), chiDen = new List<string>();
            foreach (KqPhongAm k in kq.Phong.GroupBy(k => k.Ten).Select(g => g.First()))
                if (k.On > (k.He == HeAm.Loa ? H("loa_on_den") : H("coi_on_den")))
                {
                    onTo.Add(k.Ten);
                    if (!DocPhong(Mb[k.Mb], k.P, c).Den) thieuDen.Add(k.Ten); else if (!Mb[k.Mb].Nguon.Exists(g => g.Phong == k.P && DamBaoLoai(g.Ma).Den)) chiDen.Add(k.Ten);
                }
            if (onTo.Count > 0)
            {
                PhepKiem q = so.ThemKiem("Đèn chớp ở phòng ồn trên " + bon + " dBA", "có thiết bị báo cháy bằng ánh sáng, loại chớp nháy", (onTo.Count - thieuDen.Count) + "/" + onTo.Count + " phòng có", thieuDen.Count == 0, false, "TCVN 7568-14:2025 5.11.3.1.1, 5.11.3.1.2; " + QC);
                if (thieuDen.Count > 0) q.GhiChu = "Chưa có: " + Ke(thieuDen) + ". ";
                if (chiDen.Count > 0) q.GhiChu += "Chỉ có đèn báo cháy (BC_DEN), đối chiếu catalogue, phải là loại chớp nháy: " + Ke(chiDen) + ".";
            }
            PhepKiem g1 = so.ThemKiem("Trang bị hệ thống loa (Bảng G.1)", "công trình thuộc Bảng G.1 phải có loa", CoHe(HeAm.Loa) ? "có loa trong vùng quét" : "không thấy loa", CoHe(HeAm.Loa) || kq.G1 == ThuocG1.Khong, true, "QCVN 10:2025/BCA 2.2.4, Phụ lục G");
            if (!CoHe(HeAm.Loa) || kq.G1 == ThuocG1.Co) g1.GhiChu = kq.CauG1 + ".";
            if (!CoHe(HeAm.Loa) && kq.G1 == ThuocG1.ThieuSo) g1.Muc = MucDat.ThongTin;

            foreach (HeAm he in new HeAm[] { HeAm.Coi, HeAm.Loa }) BuocTinhHe(so, kq, he, c);
            List<string> phaiSoat = new List<string>(chua); if (sot.Count > 0) phaiSoat.Insert(0, "Phòng chưa kiểm: " + Ke(sot.Select(p => LyDoKhong(p))) + ".");
            LapBang(so, kq, phaiSoat);

            so.GhiChu.Add("Hai hệ kiểm riêng, không cộng âm của nhau: còi, chuông theo " + TC + " (so mức âm của thiết bị); loa theo " + QC + " (75, 70 và 120 dBA là mức tổng kể cả ồn nền).");
            so.GhiChu.Add("Chỉ kiểm các vùng phòng nhận được trên bản vẽ: chỗ có người mà bản đồ màu không tô thì chưa kiểm. Điểm đo cách nhau 0,25 m; giữa phòng trên 250 m² thưa hơn, dọc tường vẫn 0,25 m.");
            so.GhiChu.Add("Ồn nền theo loại phòng là quy ước, không phải trị số quy chuẩn; chỗ ồn khác thường thì đo rồi gõ lại.");
            so.GhiChu.Add("Chỉ tính âm truyền thẳng, bỏ qua phản xạ (an toàn cho mức nhỏ nhất, không an toàn cho mức lớn nhất) và bỏ qua hướng của thiết bị (loa có góc phát hẹp thì mức ở rìa thấp hơn số tính).");
            so.GhiChu.Add("Mức lớn nhất tính cho người đứng ngay dưới thiết bị, tai ở cao đo; ghé sát thiết bị hơn thì mức cao hơn số tính.");
            so.GhiChu.Add("Đèn chớp ở đây chỉ xét theo ồn nền. TCVN 7568-14:2025 5.11.3.1.1 còn yêu cầu ở hành lang, lối ra thoát nạn, nơi người khiếm thính thường ở, khu vực hạn chế âm thanh: soát trên bản vẽ.");
            so.GhiChu.Add("Mức " + V(H("coi_min")) + " dBA của còi là trung bình trong 60 s; số của hãng là lúc còi đang kêu. Âm báo có quãng nghỉ dài thì kiểm lại với hãng.");
            List<string> db = Loai.FindAll(t => Mb.Exists(m => m.Nguon.Exists(g => g.Ma == t.Ma)) && ThuVien(t.He).Exists(m => m.Ma == t.Mau && m.DonVi == "dB")).Select(t => t.Mau).Distinct().ToList();
            if (db.Count > 0) so.GhiChu.Add("Hãng ghi dB, không nói có trọng số A hay không (" + string.Join(", ", db.ToArray()) + "): phép tính coi như dBA.");
            if (CoHe(HeAm.Loa)) so.GhiChu.Add("H.4 còn yêu cầu loa phát âm trong dải 200 Hz đến 5 000 Hz và có cảnh báo bằng ánh sáng ở nơi có người đeo thiết bị chống ồn: đối chiếu catalogue, công năng phòng.");
            if (Mb.Exists(m => m.Phong.Exists(p => p.DuocKiem && LoaiCua(p).Ma == "BENH"))) so.GhiChu.Add("Có buồng bệnh: TCVN 7568-14:2025 5.11.2.2 yêu cầu bố trí mức âm để báo cho nhân viên và giảm tối thiểu sự hoảng loạn của người bệnh; plugin không tự kết luận điều này.");
            List<PhongAm> bo = Mb.SelectMany(m => m.Phong).Where(p => !p.DuocKiem).ToList(), go = Mb.SelectMany(m => m.Phong).Where(p => p.DuocKiem && p.DaSua).ToList();
            if (bo.Count > 0) so.GhiChu.Add("Phòng không kiểm: " + string.Join("; ", bo.Select(p => LyDoKhong(p)).ToArray()) + ".");
            if (go.Count > 0) so.GhiChu.Add("Phòng có số người dùng sửa: " + string.Join("; ", go.Select(p => p.Nhan).ToArray()) + ".");
        }

        static void KiemLoaChung(SoTinh so, List<KqLoaAm> ds, string ten, string dk, Func<KqLoaAm, bool> dat, Func<KqLoaAm, string> chu, Func<KqLoaAm, double> tri)
        {
            if (ds.Count == 0) return;
            List<KqLoaAm> hong = ds.FindAll(k => !dat(k)); KqLoaAm x = ds.OrderBy(tri).First();
            PhepKiem q = so.ThemKiem(ten, dk, (ds.Count - hong.Count) + "/" + ds.Count + " loa đạt; nhỏ nhất " + chu(x) + " (" + x.G.Nhan + ")", hong.Count == 0, false, QC);
            if (hong.Count > 0) q.GhiChu = "Không đạt: " + Ke(hong.Select(k => k.G.Nhan)) + ".";
        }

        // Các bước ở điểm bất lợi nhất của phòng bất lợi nhất (có nghe được); mọi phòng khác tính y như vậy, số ở bảng
        static void BuocTinhHe(SoTinh so, KqAmThanh kq, HeAm he, Nen c)
        {
            KqPhongAm k = kq.Phong.Where(x => x.He == he && !double.IsNaN(x.Min) && !double.IsNegativeInfinity(x.Min)).OrderBy(x => x.Min - x.Can).ThenBy(x => x.Ten, StringComparer.Ordinal).FirstOrDefault();
            if (k == null) return;
            MatBangAm m = Mb[k.Mb]; SoPhong s = DocPhong(m, k.P, c); List<NgTinh> ng = DocHe(m, he, c); LuatAm l = TinhAmThanh.Luat(he, k.Ngu); Func<int, double, double, double> v = VachCho(m, ng.Select(n => n.G).ToList(), k.P);
            string nhom = TenHe(he) + " — " + k.Ten + ", điểm bất lợi nhất (" + SoVn.Viet(k.XMin, 2) + "; " + SoVn.Viet(k.YMin, 2) + ") m, cao " + V(s.H) + " m", VL = "định luật nghịch đảo bình phương (nguồn điểm)";
            List<double[]> ds = new List<double[]>();                                                       // {i, r, ΔL, L}
            for (int i = 0; i < ng.Count; i++)
            {
                double dl = v(i, k.XMin, k.YMin);
                if (!double.IsPositiveInfinity(dl)) ds.Add(new double[] { i, Math.Max(R_MIN, TinhAmThanh.KhoangCach(k.XMin - ng[i].X, k.YMin - ng[i].Y, s.H - ng[i].Z)), dl, MucTu(ng[i], dl, k.XMin, k.YMin, s.H) });
            }
            ds = ds.OrderByDescending(d => d[3]).ToList(); NgTinh n1 = ng[(int)ds[0][0]]; double[] d1 = ds[0];
            if (he == HeAm.Loa) so.ThemBuoc(nhom, "Mức âm của " + n1.G.Nhan + " ở 1 m", "L₁ = S + 10·lg P", "S: độ nhạy 1 W ở 1 m, dB; P: nấc công suất, W", V(n1.S.Db) + " + 10·lg " + V(n1.P), SoVn.Viet(n1.L, 2), "dB", "catalogue: " + NguonSoLieu(n1.S.T));
            so.ThemBuoc(nhom, "Khoảng cách tới " + n1.G.Nhan, "r = √(Δx² + Δy² + (h_lắp − h_đo)²)", "m; h_lắp: cao thiết bị; không lấy r nhỏ hơn " + V(R_MIN) + " m (quy ước)", "√(" + SoVn.Viet(Math.Abs(k.XMin - n1.X), 2) + "² + " + SoVn.Viet(Math.Abs(k.YMin - n1.Y), 2) + "² + (" + V(n1.Z) + " − " + V(s.H) + ")²)", SoVn.Viet(d1[1], 3), "m", "cao đo: " + Tim(Ts, k.Ngu ? "AT_HNGU" : "AT_HDO").CanCu);
            so.ThemBuoc(nhom, "Mức âm do " + n1.G.Nhan + " tạo ra", "L = Lref − 20·lg(r / rref) − ΣΔL", "Lref: mức âm ở cách rref; ΣΔL: suy giảm qua vách, dB",
                SoVn.Viet(n1.L, 2) + " − 20·lg(" + SoVn.Viet(d1[1], 3) + " / " + V(n1.S.R) + ") − " + V(d1[2]), SoVn.Viet(d1[3], 2), "dBA", VL + (he == HeAm.Coi ? "; Lref: " + NguonSoLieu(n1.S.T) : ""));
            double tong = MucTaiDiem(ng, v, k.XMin, k.YMin, s.H);
            List<string> sh = ds.Take(6).Select(d => "10^(" + SoVn.Viet(d[3], 2) + "/10)").ToList();
            if (ds.Count > 6) sh.Add("10^(" + SoVn.Viet(TinhAmThanh.Cong(ds.Skip(6).Select(d => d[3]).ToArray()), 2) + "/10)");
            so.ThemBuoc(nhom, "Cộng " + ds.Count + " nguồn" + (ds.Count > 6 ? " (số hạng cuối: " + (ds.Count - 6) + " nguồn còn lại)" : ""), "L = 10·lg Σ 10^(Lᵢ/10)", ds.Count > 6 ? "" : "nguồn: " + string.Join(", ", ds.Select(d => ng[(int)d[0]].G.Nhan).ToArray()),
                "10·lg(" + string.Join(" + ", sh.ToArray()) + ") = " + SoVn.Viet(tong, 2), V1(k.Min) + " (làm tròn xuống)", "dBA", "cộng năng lượng âm");
            so.ThemBuoc(nhom, "Vượt ồn nền", "ΔLn = L − Ln", "Ln: ồn nền của phòng, dBA", V1(k.Min) + " − " + V(k.On), V1(k.Vuot) + " (làm tròn xuống)", "dBA", l.CanCu);
            if (he == HeAm.Loa)
            {
                if (k.Ngu) so.ThemBuoc(nhom, "Mức tổng trong phòng ngủ", "L_tổng = 10·lg(10^(L/10) + 10^(Ln/10))", "dBA", "10·lg(10^(" + SoVn.Viet(tong, 2) + "/10) + 10^(" + V(k.On) + "/10)) = " + SoVn.Viet(TinhAmThanh.Cong(tong, k.On), 2), V1(k.MinTong) + " (làm tròn xuống)", "dBA", QC);
                KqLoaAm q = kq.Loa.OrderBy(x => x.Tong).First(); string r3 = V(H("loa_r"));
                so.ThemBuoc("Loa — mức tổng ở cách loa " + r3 + " m", q.G.Nhan + ", loa bất lợi nhất", "L_tổng = 10·lg(10^((L₁ − 20·lg " + r3 + ")/10) + 10^(Ln/10))", "L₁: mức âm của loa ở 1 m", "L₁ − 20·lg " + r3 + " = " + SoVn.Viet(q.L1, 2) + " − " + SoVn.Viet(20 * Math.Log10(H("loa_r")), 2) + " = " + SoVn.Viet(q.L3, 2)
                    + (double.IsNegativeInfinity(q.On) ? "; loa ngoài mọi phòng: không cộng ồn nền" : "; cộng ồn nền " + V(q.On)), V1(q.Tong) + " (làm tròn xuống)", "dBA", QC);
            }
        }

        static string SoDung(string rieng, string chung, string dv) { string s = rieng.Trim().Length > 0 ? rieng : chung, loi; return s.Trim().Length == 0 ? "" : V(SoVn.DocO(s, dv, out loi)); }

        static void LapBang(SoTinh so, KqAmThanh kq, List<string> phaiSoat)
        {
            BangKq tb = new BangKq { Ten = "THIẾT BỊ", Cot = new string[] { "Mã", "Thiết bị", "Mức âm", "Cao lắp (m)", "Số lượng", "Nguồn số" } };
            foreach (LoaiTbAm t in Loai)                                    // mỗi bộ số THỰC DÙNG một dòng: cái có công suất, cao lắp riêng không nằm chung với cái theo mã
            {
                List<IGrouping<string, NguonAm>> nh = Mb.SelectMany(m => m.Nguon).Where(g => g.Ma == t.Ma).GroupBy(g => (t.He == HeAm.Loa ? SoDung(g.CongSuat, t.CongSuat, "W") : "") + "|" + SoDung(g.Cao, t.Cao, "m")).OrderBy(g => g.Key, StringComparer.Ordinal).ToList();
                foreach (IGrouping<string, NguonAm> g in nh) tb.Them(MucDat.ThongTin, t.Ma, t.Ten, MoTaMuc(t, g.Key.Split('|')[0]), g.Key.EndsWith("|") ? "ở trần" : g.Key.Split('|')[1], g.Count() + (nh.Count > 1 ? ": " + Ke(g.Select(x => x.Nhan)) : ""), NguonSoLieu(t));
            }
            so.Bang.Add(tb);
            foreach (HeAm he in new HeAm[] { HeAm.Coi, HeAm.Loa })
            {
                List<KqPhongAm> ds = kq.Phong.FindAll(k => k.He == he); bool loa = he == HeAm.Loa;
                if (ds.Count == 0) continue;
                List<string> cot = new List<string> { "Phòng", "Loại phòng", "Ồn nền (dBA)", "Số thiết bị", "Tín hiệu nhỏ nhất (dBA)", "Vượt ồn (dBA)" };
                if (loa) cot.Add("Mức tổng nhỏ nhất (dBA)");
                cot.Add(loa ? "Mức tổng lớn nhất (dBA)" : "Tín hiệu lớn nhất (dBA)"); cot.Add("Kết luận");
                BangKq b = new BangKq { Ten = loa ? "MỨC ÂM LOA THEO PHÒNG" : "MỨC ÂM CÒI, CHUÔNG THEO PHÒNG", Cot = cot.ToArray() };
                foreach (KqPhongAm k in ds)
                {
                    List<string> o = new List<string> { k.Ten, k.LoaiPhong + (k.Ngu ? " (khu vực ngủ)" : ""), V(k.On), k.SoTb.ToString(), V1(k.Min), double.IsInfinity(k.Vuot) ? "—" : V1(k.Vuot) };
                    if (loa) o.Add(V1(k.MinTong));
                    o.Add(V1(k.Max)); o.Add(SoTinh.ChuMuc(k.Muc) + (k.LyDo.Length > 0 ? ": " + k.LyDo : ""));
                    b.Them(k.Muc, o.ToArray());
                }
                if (phaiSoat.Count > 0) b.Them(MucDat.CanhBao, "Phải soát", string.Join("\n", phaiSoat.ToArray())); // bản vẽ in ra không kèm thuyết minh: bảng không được trông như đã kiểm hết
                so.Bang.Add(b);
            }
            if (kq.Loa.Count == 0) return;
            BangKq bl = new BangKq { Ten = "KIỂM TỪNG LOA (gộp loa giống nhau)", Cot = new string[] { "Loa", "Số lượng", "Công suất (W)", "Ồn nền (dBA)", "Mức tổng ở " + V(H("loa_r")) + " m (dBA)", "Cao lắp (m)", "Cách trần (m)", "Kết luận" } };
            foreach (IGrouping<string, KqLoaAm> g in kq.Loa.GroupBy(k => k.G.Ma + "|" + V(k.Pw) + "|" + V(k.On) + "|" + V(k.Cao) + "|" + V(k.CachTran)).OrderBy(g => g.Key, StringComparer.Ordinal))
            {
                KqLoaAm k = g.First();
                bl.Them(k.Muc, k.G.Ma + ": " + Ke(g.Select(x => x.G.Nhan)), g.Count().ToString(), V(k.Pw), double.IsNegativeInfinity(k.On) ? "—" : V(k.On), V1(k.Tong), V(k.Cao), V(k.CachTran), SoTinh.ChuMuc(k.Muc) + (k.LyDo.Length > 0 ? ": " + k.LyDo : ""));
            }
            so.Bang.Add(bl);
        }

        // ----- xuất -----
        /// Một dòng JSON (số InvariantCulture) cho bộ thử và cho AI đọc dòng lệnh. null = không nghe thấy hoặc không có số.
        public static string KqJson(KqAmThanh kq)
        {
            Dictionary<string, object> o = new Dictionary<string, object>();
            o["phong"] = kq.Phong.Select(k => (object)new Dictionary<string, object> { { "he", k.He.ToString() }, { "ten", k.Ten }, { "ngu", k.Ngu }, { "so_tb", k.SoTb }, { "on", So3(k.On) }, { "can", So3(k.Can) }, { "min", So3(k.Min) },
                { "min_tong", So3(k.MinTong) }, { "vuot", So3(k.Vuot) }, { "max", So3(k.Max) }, { "muc", k.Muc.ToString() } }).ToArray();
            o["loa_hong"] = kq.Loa.Count(k => k.Muc == MucDat.KhongDat); o["g1"] = kq.G1.ToString();
            o["ket_luan"] = kq.So == null ? null : kq.So.KetLuan().ToString(); o["loi"] = kq.Loi;
            return DocJson.Viet(o);
        }
        static object So3(double x) { return double.IsNaN(x) || double.IsInfinity(x) ? null : (object)Math.Round(x, 3); }

        public static string GhiThuyetMinh(KqAmThanh kq, string thuMuc)
        {
            string md = TimDuLieu.DocChu(TimDuLieu.FileTriThuc(TRI_THUC));
            return ThuyetMinhHtml.Ghi(kq.So, md == null ? null : MdHtml.LayMuc(md, 9), thuMuc, "AM_THANH_BAO_CHAY");
        }
    }
}
