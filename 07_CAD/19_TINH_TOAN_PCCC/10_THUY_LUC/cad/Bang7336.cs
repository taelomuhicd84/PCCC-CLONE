// Bang7336.cs — bảng tra TCVN 7336:2021 (Bảng 1, 2, 3, B.1, B.2, B.3) + QCVN 10:2025 PL H (H.5, H.6, H.7, H.2.7, H.2.12) + TCVN 4513 6.19 (Kp vòi).
// MỌI trị số đọc từ 03_DU_LIEU_TINH/thuy_luc_7336.json (W6 chép nguyên văn từ 01_TRI_THUC/08_CHUA_CHAY_NUOC/, mỗi dòng có nguon + nguyen_van).
// Hợp đồng mục 3.5, thuật toán mục 4.10 KE_HOACH_THUY_LUC.md. HangB2 khai ở MangOng.cs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public class HangB1 { public int Dn; public double DTinh; public double[] A = new double[3]; /* lớn, vừa, nhỏ; NaN = "-" */ public string Nguon = ""; }
    public class HangH7 { public int DnHong, Lang; public double CaoTia, Q; public double[] P = new double[3]; /* vòi 10/15/20 m */ public string Nguon = ""; }
    public class HangH56 { public string Bang = "", DoiTuong = "", DieuKien = "", Nguon = ""; public int SoTia; public double Q, QThem; }
    public class ThongSoBang
    {
        public double I = double.NaN, Q = double.NaN, S = double.NaN, TPhut = double.NaN, LMax = double.NaN;
        public string CanCu = ""; public string Loi = "";
        public double HeSo = 1; public string CanhBao = "";
    }

    public static class Bang7336
    {
        public const string TEN_FILE = "thuy_luc_7336.json";

        class B1Nhom { public string Nhom = ""; public double I, Q, S, T, L; public bool TheoBang2; public string TGhiChu = "", Nguon = ""; }
        class B2Kho { public string Nhom = ""; public double CaoXepDen, I, Q; public string Nguon = ""; }
        class B3Cao { public string Nhom = ""; public double CaoTu, CaoDen, I, Q, S; public string Nguon = ""; }
        class B3So { public int Dn, DnBang; public double SoDau; /* NaN = "Trên …" */ }
        class H27 { public string LoaiNha = ""; public double CaoTiaMin; }
        class KpV { public int DnHong; public double Kp; }
        class PlA { public string Nhom = "", Muc = ""; public double HeSo; }

        static string _file;
        static List<B1Nhom> _bang1; static List<B2Kho> _bang2; static List<B3Cao> _bang3;
        static List<HangB1> _b1; static List<HangB2> _b2; static List<B3So> _b3Den05, _b3Tu05;
        static List<HangH56> _h56; static List<HangH7> _h7; static List<H27> _h27; static List<KpV> _kp; static List<PlA> _pla;
        static double _ct3Tang = double.NaN, _ct3TuCao = double.NaN;
        static double _caoVan = double.NaN;
        static double _galMin, _psiMpa, _barMpa, _tcvnNhan;
        static Dictionary<string, object> _quet;
        static Dictionary<string, double> _nguong = new Dictionary<string, double>();
        static readonly object _khoa = new object();

        // ===== Nạp =====
        public static void Nap(string file)
        {
            lock (_khoa)
            {
                string f = file;
                if (string.IsNullOrEmpty(f))
                {
                    f = TimDuLieu.FileDuLieu(TEN_FILE);
                    if (f == null)
                    {
                        string goc = TimDuLieu.ThuMucGoc();
                        throw new Exception("Không tìm thấy " + TEN_FILE + ": đã tìm " +
                            (goc == null ? "(không thấy thư mục 19_TINH_TOAN_PCCC; đặt biến môi trường " + TimDuLieu.BIEN_GOC + ")"
                                         : Path.Combine(Path.Combine(goc, "03_DU_LIEU_TINH"), TEN_FILE)));
                    }
                }
                if (!File.Exists(f)) throw new Exception("Không tìm thấy " + TEN_FILE + ": " + f);
                Dictionary<string, object> g = DocJson.Obj(DocJson.Doc(f));
                if (g == null) throw new Exception(f + ": không phải object JSON");
                DocTatCa(g, f);
                _file = f;
            }
        }

        static void DamBao() { if (_file == null) Nap(null); }

        static object[] MangBatBuoc(Dictionary<string, object> g, string khoa, string f)
        {
            object[] m = DocJson.Mang(DocJson.Lay(g, khoa));
            if (m == null) throw new Exception(f + ": thiếu khoá \"" + khoa + "\" (mảng)");
            return m;
        }
        static Dictionary<string, object> DongCoNguon(object o, string khoa, int i, string f)
        {
            Dictionary<string, object> d = DocJson.Obj(o);
            string vt = khoa + (i >= 0 ? "[" + i + "]" : "");
            if (d == null) throw new Exception(f + ": " + vt + " không phải object");
            if (DocJson.Chu(DocJson.Lay(d, "nguon")).Trim() == "") throw new Exception(f + ": " + vt + " thiếu \"nguon\"");
            if (DocJson.Lay(d, "nguyen_van") == null) throw new Exception(f + ": " + vt + " thiếu \"nguyen_van\"");
            return d;
        }
        static double So(Dictionary<string, object> d, string k) { return DocJson.So(DocJson.Lay(d, k)); }
        static string Chu(Dictionary<string, object> d, string k) { return DocJson.Chu(DocJson.Lay(d, k)); }
        static int Nguyen(Dictionary<string, object> d, string k) { double x = So(d, k); return double.IsNaN(x) ? 0 : (int)Math.Round(x); }
        static bool Co(Dictionary<string, object> d, string k) { object o = DocJson.Lay(d, k); return o is bool && (bool)o; }

        static void DocTatCa(Dictionary<string, object> g, string f)
        {
            List<B1Nhom> bang1 = new List<B1Nhom>();
            object[] m = MangBatBuoc(g, "bang1", f);
            for (int i = 0; i < m.Length; i++)
            {
                Dictionary<string, object> d = DongCoNguon(m[i], "bang1", i, f);
                B1Nhom r = new B1Nhom();
                r.Nhom = MaNhom(Chu(d, "nhom")); r.I = So(d, "i"); r.Q = So(d, "q"); r.S = So(d, "s"); r.T = So(d, "t_phut"); r.L = So(d, "l_max");
                r.TheoBang2 = Co(d, "theo_bang_2"); r.TGhiChu = Chu(d, "t_ghi_chu"); r.Nguon = Chu(d, "nguon");
                bang1.Add(r);
            }
            List<B2Kho> bang2 = new List<B2Kho>();
            m = MangBatBuoc(g, "bang2", f);
            for (int i = 0; i < m.Length; i++)
            {
                Dictionary<string, object> d = DongCoNguon(m[i], "bang2", i, f);
                B2Kho r = new B2Kho();
                r.Nhom = MaNhom(Chu(d, "nhom")); r.CaoXepDen = So(d, "cao_xep_den"); r.I = So(d, "i"); r.Q = So(d, "q"); r.Nguon = Chu(d, "nguon");
                bang2.Add(r);
            }
            bang2.Sort(delegate(B2Kho a, B2Kho b) { return a.CaoXepDen.CompareTo(b.CaoXepDen); });
            List<B3Cao> bang3 = new List<B3Cao>();
            m = MangBatBuoc(g, "bang3", f);
            for (int i = 0; i < m.Length; i++)
            {
                Dictionary<string, object> d = DongCoNguon(m[i], "bang3", i, f);
                B3Cao r = new B3Cao();
                r.Nhom = MaNhom(Chu(d, "nhom")); r.CaoTu = So(d, "cao_tu"); r.CaoDen = So(d, "cao_den"); r.I = So(d, "i"); r.Q = So(d, "q"); r.S = So(d, "s");
                r.Nguon = Chu(d, "nguon");
                bang3.Add(r);
            }
            bang3.Sort(delegate(B3Cao a, B3Cao b) { return a.CaoDen.CompareTo(b.CaoDen); });
            List<HangB1> b1 = new List<HangB1>();
            m = MangBatBuoc(g, "b1", f);
            for (int i = 0; i < m.Length; i++)
            {
                Dictionary<string, object> d = DongCoNguon(m[i], "b1", i, f);
                HangB1 r = new HangB1();
                r.Dn = Nguyen(d, "dn"); r.DTinh = So(d, "d_tinh"); r.Nguon = Chu(d, "nguon");
                object[] a = DocJson.Mang(DocJson.Lay(d, "a"));
                if (a == null || a.Length != 3) throw new Exception(f + ": b1[" + i + "].a phải là mảng 3 số (null = \"-\")");
                for (int j = 0; j < 3; j++) r.A[j] = DocJson.So(a[j]);
                b1.Add(r);
            }
            List<HangB2> b2 = new List<HangB2>();
            m = MangBatBuoc(g, "b2", f);
            for (int i = 0; i < m.Length; i++)
            {
                Dictionary<string, object> d = DongCoNguon(m[i], "b2", i, f);
                HangB2 r = new HangB2();
                r.Loai = Chu(d, "loai"); r.Dn = Nguyen(d, "dn"); r.Od = So(d, "od"); r.Day = So(d, "day"); r.Kt = So(d, "kt");
                r.NgoaiNha = Co(d, "ngoai_nha"); r.MacDinh = Co(d, "mac_dinh"); r.Nguon = Chu(d, "nguon");
                b2.Add(r);
            }
            Dictionary<string, object> b3 = DongCoNguon(DocJson.Lay(g, "b3"), "b3", -1, f);
            List<B3So> den05 = DocB3(b3, "den_05", f), tu05 = DocB3(b3, "tu_05", f);

            List<HangH56> h56 = new List<HangH56>();
            m = MangBatBuoc(g, "h5", f);
            for (int i = 0; i < m.Length; i++)
            {
                Dictionary<string, object> d = DongCoNguon(m[i], "h5", i, f);
                HangH56 r = new HangH56();
                r.Bang = "H.5"; r.DoiTuong = Chu(d, "doi_tuong"); r.DieuKien = Chu(d, "dieu_kien"); r.SoTia = Nguyen(d, "so_tia"); r.Q = So(d, "q");
                r.QThem = 0; r.Nguon = Chu(d, "nguon");
                h56.Add(r);
            }
            m = MangBatBuoc(g, "h6", f);
            for (int i = 0; i < m.Length; i++)
            {
                Dictionary<string, object> d = DongCoNguon(m[i], "h6", i, f);
                HangH56 r = new HangH56();
                r.Bang = "H.6";
                r.DoiTuong = "Bậc chịu lửa " + Chu(d, "bac_chiu_lua") + " · hạng " + Chu(d, "hang") + " · cấp kết cấu " + Chu(d, "cap_ket_cau");
                r.DieuKien = "khối tích " + Chu(d, "khoi_tich") + " nghìn m³";
                r.SoTia = Nguyen(d, "so_tia"); r.Q = So(d, "q"); r.QThem = 0; r.Nguon = Chu(d, "nguon");
                h56.Add(r);
            }
            object[] mt = DocJson.Mang(DocJson.Lay(g, "h5_them"));
            if (mt != null)
                for (int i = 0; i < mt.Length; i++)
                {
                    Dictionary<string, object> d = DongCoNguon(mt[i], "h5_them", i, f);
                    HangH56 r = new HangH56();
                    r.DoiTuong = Chu(d, "doi_tuong"); r.DieuKien = Chu(d, "dieu_kien");
                    r.Bang = Chu(d, "bang");
                    if (r.Bang == "")
                    {
                        Match mb = Regex.Match(r.DoiTuong, @"H\.\d+(\.\d+)*");
                        r.Bang = mb.Success ? mb.Value : "H.5";
                    }
                    r.SoTia = Nguyen(d, "so_tia"); r.Q = So(d, "q");
                    double qt = So(d, "q_them"); r.QThem = double.IsNaN(qt) ? 0 : qt;
                    if (double.IsNaN(r.Q)) r.Q = 0;
                    r.Nguon = Chu(d, "nguon");
                    h56.Add(r);
                }
            List<HangH7> h7 = new List<HangH7>();
            m = MangBatBuoc(g, "h7", f);
            for (int i = 0; i < m.Length; i++)
            {
                Dictionary<string, object> d = DongCoNguon(m[i], "h7", i, f);
                HangH7 r = new HangH7();
                r.DnHong = Nguyen(d, "dn_hong"); r.Lang = Nguyen(d, "lang"); r.CaoTia = So(d, "cao_tia"); r.Q = So(d, "q"); r.Nguon = Chu(d, "nguon");
                object[] p = DocJson.Mang(DocJson.Lay(d, "p"));
                if (p == null || p.Length != 3) throw new Exception(f + ": h7[" + i + "].p phải là mảng 3 số (vòi 10/15/20 m)");
                for (int j = 0; j < 3; j++) r.P[j] = DocJson.So(p[j]);
                h7.Add(r);
            }
            List<H27> h27 = new List<H27>();
            m = MangBatBuoc(g, "h27", f);
            for (int i = 0; i < m.Length; i++)
            {
                Dictionary<string, object> d = DongCoNguon(m[i], "h27", i, f);
                H27 r = new H27(); r.LoaiNha = Chu(d, "loai_nha"); r.CaoTiaMin = So(d, "cao_tia_min"); h27.Add(r);
            }
            double caoVan = So(DongCoNguon(DocJson.Lay(g, "h212_cao_van"), "h212_cao_van", -1, f), "gia_tri");
            List<KpV> kp = new List<KpV>();
            m = MangBatBuoc(g, "kp_voi", f);
            for (int i = 0; i < m.Length; i++)
            {
                Dictionary<string, object> d = DongCoNguon(m[i], "kp_voi", i, f);
                KpV r = new KpV(); r.DnHong = Nguyen(d, "dn_hong"); r.Kp = So(d, "kp"); kp.Add(r);
            }
            Dictionary<string, object> ct3 = DongCoNguon(DocJson.Lay(g, "bang2_ct3"), "bang2_ct3", -1, f);
            List<PlA> pla = new List<PlA>();
            m = MangBatBuoc(g, "pla_ct4", f);
            for (int i = 0; i < m.Length; i++)
            {
                Dictionary<string, object> d = DongCoNguon(m[i], "pla_ct4", i, f);
                PlA r = new PlA(); r.Nhom = MaNhom(Chu(d, "nhom")); r.Muc = Chu(d, "muc"); r.HeSo = So(d, "he_so"); pla.Add(r);
            }
            Dictionary<string, object> k = DocJson.Obj(DocJson.Lay(g, "k_dau_phun"));
            if (k == null) throw new Exception(f + ": thiếu khoá \"k_dau_phun\"");
            double gal = So(k, "gal_min_l_s"), psi = So(k, "psi_mpa"), bar = So(k, "bar_mpa"), tcvn = So(k, "tcvn_nhan");
            if (!(gal > 0 && psi > 0 && bar > 0 && tcvn > 0)) throw new Exception(f + ": k_dau_phun thiếu gal_min_l_s / psi_mpa / bar_mpa / tcvn_nhan");

            // gán sau khi đọc trọn (lỗi giữa chừng không để bảng nửa cũ nửa mới)
            _bang1 = bang1; _bang2 = bang2; _bang3 = bang3; _b1 = b1; _b2 = b2; _b3Den05 = den05; _b3Tu05 = tu05;
            _h56 = h56; _h7 = h7; _h27 = h27; _kp = kp; _pla = pla;
            _ct3Tang = So(ct3, "tang_moi_2m"); _ct3TuCao = So(ct3, "tu_cao");
            _caoVan = caoVan;
            _galMin = gal; _psiMpa = psi; _barMpa = bar; _tcvnNhan = tcvn;
            _quet = DocJson.Obj(DocJson.Lay(g, "quet")) ?? new Dictionary<string, object>();
            Dictionary<string, double> ng = new Dictionary<string, double>();
            Dictionary<string, object> dng = DocJson.Obj(DocJson.Lay(g, "nguong"));
            if (dng != null)
                foreach (KeyValuePair<string, object> kv in dng)
                {
                    Dictionary<string, object> d = DongCoNguon(kv.Value, "nguong." + kv.Key, -1, f);
                    ng[kv.Key] = So(d, "gia_tri");
                }
            _nguong = ng;
        }

        static List<B3So> DocB3(Dictionary<string, object> b3, string khoa, string f)
        {
            object[] m = DocJson.Mang(DocJson.Lay(b3, khoa));
            if (m == null) throw new Exception(f + ": b3." + khoa + " thiếu");
            List<B3So> ds = new List<B3So>();
            for (int i = 0; i < m.Length; i++)
            {
                Dictionary<string, object> d = DocJson.Obj(m[i]);
                if (d == null) throw new Exception(f + ": b3." + khoa + "[" + i + "] không phải object");
                B3So r = new B3So(); r.Dn = Nguyen(d, "dn"); r.DnBang = Nguyen(d, "dn_bang"); if (r.DnBang == 0) r.DnBang = r.Dn;
                r.SoDau = So(d, "so_dau");
                ds.Add(r);
            }
            ds.Sort(delegate(B3So a, B3So b) { return a.Dn.CompareTo(b.Dn); });
            return ds;
        }

        // "Nhóm 4.1", "4,1", "nhom 5" ⇒ "4.1", "5"; không có số ⇒ chuỗi đã trim
        internal static string MaNhom(string nhom)
        {
            if (nhom == null) return "";
            Match m = Regex.Match(nhom, @"\d+(?:[.,]\d+)?");
            return m.Success ? m.Value.Replace(',', '.') : nhom.Trim();
        }
        static string Dai(double a, double b) { return SoVn.VietGon(a, 2) + "–" + SoVn.VietGon(b, 2); }

        // ===== Bảng 1 / 2 / 3 (mục 4.10) =====
        public static ThongSoBang TraNhom(string nhom, double caoPhong, double caoXep)
        {
            DamBao();
            ThongSoBang ts = new ThongSoBang();
            string ma = MaNhom(nhom);
            B1Nhom b1 = null;
            foreach (B1Nhom r in _bang1) if (r.Nhom == ma) { b1 = r; break; }
            if (ma == "") { ts.Loi = "Chưa chọn nhóm nguy cơ phát sinh cháy (TCVN 7336:2021 Phụ lục A)"; return ts; }
            if (b1 == null) { ts.Loi = "Nhóm " + ma + " không có trong Bảng 1 TCVN 7336:2021"; return ts; }
            ts.S = b1.S; ts.TPhut = b1.T; ts.LMax = b1.L;
            if (b1.TheoBang2)
            {
                ts.CanCu = "TCVN 7336:2021 Bảng 1 (S, t, L)";
                if (double.IsNaN(b1.T)) ts.CanhBao = "Nhóm " + ma + ": thời gian phun Bảng 1 ghi \"" + b1.TGhiChu + "\" (áp dụng cho bọt) — nhập t";
                List<B2Kho> ds = new List<B2Kho>();
                foreach (B2Kho r in _bang2) if (r.Nhom == ma) ds.Add(r);
                if (double.IsNaN(caoXep)) { ts.Loi = "Thiếu chiều cao xếp hàng h_x (Bảng 2 TCVN 7336:2021) cho nhóm " + ma; return ts; }
                B2Kho hang = null;
                foreach (B2Kho r in ds) if (caoXep <= r.CaoXepDen + 1e-9) { hang = r; break; }
                if (hang == null)
                {
                    ts.Loi = "Chiều cao xếp hàng " + SoVn.VietGon(caoXep, 2) + " m vượt Bảng 2 (CHÚ THÍCH 5 Bảng 2 TCVN 7336:2021: cần thử nghiệm) — nhập tay i, Q";
                    return ts;
                }
                if (double.IsNaN(hang.I) || double.IsNaN(hang.Q))
                {
                    ts.Loi = "Nhóm " + ma + ": Bảng 2 TCVN 7336:2021 không có trị số chữa cháy bằng nước (\"-\") — nhập tay i, Q";
                    return ts;
                }
                // 5.2.2: đầu phun chỉ cho phòng cao không quá 20 m = cao độ cuối Bảng 3 (Bảng 1 CT4 "từ 10 đến 20 m … theo các bảng 2, 3")
                double caoMaxB3 = double.NaN;
                foreach (B3Cao r in _bang3) if (double.IsNaN(caoMaxB3) || r.CaoDen > caoMaxB3) caoMaxB3 = r.CaoDen;
                if (!double.IsNaN(caoPhong) && !double.IsNaN(caoMaxB3) && caoPhong > caoMaxB3 + 1e-9)
                {
                    ts.Loi = "Phòng cao " + SoVn.VietGon(caoPhong, 2) + " m > " + SoVn.VietGon(caoMaxB3, 2) +
                             " m: ngoài phạm vi 5.2.2 TCVN 7336:2021 — nhập tay i, Q";
                    return ts;
                }
                ts.I = hang.I; ts.Q = hang.Q;
                ts.CanCu = "TCVN 7336:2021 Bảng 1 (S, t, L) + Bảng 2 (h_x đến " + SoVn.VietGon(hang.CaoXepDen, 2) + " m)";
                if (!double.IsNaN(caoPhong) && caoPhong > _ct3TuCao)
                {
                    ts.HeSo = 1 + _ct3Tang * Math.Ceiling((caoPhong - _ct3TuCao) / 2 - 1e-9);
                    ts.I = hang.I * ts.HeSo; ts.Q = hang.Q * ts.HeSo;
                    ts.CanCu += " × " + SoVn.VietGon(ts.HeSo, 2) + " (CHÚ THÍCH 3 Bảng 2)";
                    string cb = "CT3 Bảng 2: phòng cao " + SoVn.VietGon(caoPhong, 2) + " m ⇒ i, Q × " + SoVn.VietGon(ts.HeSo, 2) +
                                " (phần lẻ 2 m làm tròn LÊN, chờ người dùng chốt)";
                    ts.CanhBao = ts.CanhBao == "" ? cb : ts.CanhBao + "; " + cb;
                }
                return ts;
            }
            if (double.IsNaN(b1.I) || double.IsNaN(b1.Q))
            {
                ts.Loi = "Nhóm " + ma + " chỉ có trị số dung dịch chất tạo bọt (Bảng 1 TCVN 7336:2021): ngoài đợt 1";
                return ts;
            }
            double caoTuB3 = double.NaN; // Bảng 1 CT4: dưới cao độ đầu Bảng 3 (10 m) ⇒ Bảng 1
            foreach (B3Cao r in _bang3) if (double.IsNaN(caoTuB3) || r.CaoTu < caoTuB3) caoTuB3 = r.CaoTu;
            if (double.IsNaN(caoPhong) || double.IsNaN(caoTuB3) || caoPhong < caoTuB3)
            {
                ts.I = b1.I; ts.Q = b1.Q; ts.CanCu = "TCVN 7336:2021 Bảng 1";
                return ts;
            }
            B3Cao h3 = null; double caoMax = double.NaN;
            foreach (B3Cao r in _bang3)
                if (r.Nhom == ma)
                {
                    caoMax = r.CaoDen;
                    if (h3 == null && caoPhong <= r.CaoDen + 1e-9) h3 = r;
                }
            if (h3 == null)
            {
                ts.Loi = double.IsNaN(caoMax) ? "Nhóm " + ma + " không có trong Bảng 3 TCVN 7336:2021 — nhập tay i, Q, S"
                    : "Phòng cao " + SoVn.VietGon(caoPhong, 2) + " m > " + SoVn.VietGon(caoMax, 2) + " m: ngoài Bảng 3 TCVN 7336:2021 — nhập tay i, Q, S";
                return ts;
            }
            ts.I = h3.I; ts.Q = h3.Q; ts.S = h3.S;
            ts.CanCu = "TCVN 7336:2021 Bảng 3 (dải " + Dai(h3.CaoTu, h3.CaoDen) + " m) + Bảng 1 CHÚ THÍCH 4 (t, L Bảng 1)";
            return ts;
        }

        // ===== Bảng B.2 =====
        public static List<HangB2> CacHangB2(string loai, int dn)
        {
            DamBao();
            List<HangB2> ds = new List<HangB2>();
            foreach (HangB2 r in _b2)
                if ((string.IsNullOrEmpty(loai) || r.Loai == loai) && (dn <= 0 || r.Dn == dn)) ds.Add(ChepB2(r));
            return ds;
        }
        static HangB2 ChepB2(HangB2 r)
        {
            HangB2 h = new HangB2();
            h.Loai = r.Loai; h.Dn = r.Dn; h.Od = r.Od; h.Day = r.Day; h.Kt = r.Kt; h.NgoaiNha = r.NgoaiNha; h.MacDinh = r.MacDinh; h.Nguon = r.Nguon;
            return h;
        }
        public static HangB2 OngMacDinh(string loai, int dn)
        {
            DamBao();
            foreach (HangB2 r in _b2) if (r.Loai == loai && r.Dn == dn && r.MacDinh) return ChepB2(r);
            return null;
        }
        internal static string TenLoaiOng(string loai)
        {
            return loai == "han_dien" ? "ống thép hàn điện" : loai == "khi_nuoc" ? "ống thép dẫn khí và nước" : loai;
        }
        internal static string MoTaOng(HangB2 h)
        {
            return TenLoaiOng(h.Loai) + " " + SoVn.VietGon(h.Od, 1) + "×" + SoVn.Viet(h.Day, 1) + (h.NgoaiNha ? "*" : "");
        }
        public static HangB2 OngTheoDn(string loai, int dn, out string canhBao)
        {
            canhBao = "";
            HangB2 h = OngMacDinh(loai, dn);
            if (h == null)
            {
                string khac = loai == "han_dien" ? "khi_nuoc" : "han_dien";
                h = OngMacDinh(khac, dn);
                if (h == null) return null;
                canhBao = "DN" + dn + ": Bảng B.2 không có ở loại " + TenLoaiOng(loai) + " ⇒ dùng hàng " + MoTaOng(h) + (h.NgoaiNha ? " (ống mạng ngoài nhà)" : "");
            }
            else if (h.NgoaiNha)
                canhBao = "DN" + dn + ": hàng " + MoTaOng(h) + " là ống mạng ngoài nhà (dấu * Bảng B.2)";
            return h;
        }

        // ===== Bảng B.1 =====
        public static HangB1 B1(int dn)
        {
            DamBao();
            HangB1 h = TimB1(dn);
            if (h == null && dn == 65) h = TimB1(70); // DN65 ⇒ hàng DN 70 của Bảng B.1
            return h;
        }
        static HangB1 TimB1(int dn)
        {
            foreach (HangB1 r in _b1)
                if (r.Dn == dn)
                {
                    HangB1 h = new HangB1(); h.Dn = r.Dn; h.DTinh = r.DTinh; h.Nguon = r.Nguon; h.A = (double[])r.A.Clone();
                    return h;
                }
            return null;
        }

        // ===== Bảng B.3 =====
        public static int DnTheoB3(int soDau, bool apTu05)
        {
            DamBao();
            List<B3So> ds = apTu05 ? _b3Tu05 : _b3Den05;
            B3So cuoi = null;
            foreach (B3So r in ds)
            {
                if (double.IsNaN(r.SoDau)) { cuoi = r; continue; } // "Trên …" (DN lớn nhất)
                if (soDau <= r.SoDau + 1e-9) return r.Dn;
            }
            if (cuoi != null) return cuoi.Dn;
            return ds.Count > 0 ? ds[ds.Count - 1].Dn : 0;
        }

        // ===== Bảng H.7 =====
        static List<double> CaoTiaCo(int dnHong)
        {
            List<double> c = new List<double>();
            foreach (HangH7 r in _h7) if (r.DnHong == dnHong && !c.Contains(r.CaoTia)) c.Add(r.CaoTia);
            c.Sort();
            return c;
        }
        static HangH7 TimH7(int dnHong, int lang, double cao)
        {
            foreach (HangH7 r in _h7)
                if (r.DnHong == dnHong && r.Lang == lang && Math.Abs(r.CaoTia - cao) < 1e-9)
                {
                    HangH7 h = new HangH7(); h.DnHong = r.DnHong; h.Lang = r.Lang; h.CaoTia = r.CaoTia; h.Q = r.Q; h.P = (double[])r.P.Clone(); h.Nguon = r.Nguon;
                    return h;
                }
            return null;
        }
        static double DongCao(int dnHong, double caoTia)
        {
            foreach (double c in CaoTiaCo(dnHong)) if (c >= caoTia - 1e-9) return c;
            return double.NaN;
        }
        public static HangH7 TraH7(int dnHong, int lang, double caoTia)
        {
            DamBao();
            double c = DongCao(dnHong, caoTia);
            return double.IsNaN(c) ? null : TimH7(dnHong, lang, c);
        }
        public static HangH7 ChonH7(int dnHong, int langUuTien, double caoTiaCan, out string ghiChu)
        {
            DamBao();
            ghiChu = "";
            double c = DongCao(dnHong, caoTiaCan);
            if (double.IsNaN(c)) return null;
            List<string> gc = new List<string>();
            if (c > caoTiaCan + 1e-9)
                gc.Add("chiều cao tia cần " + SoVn.VietGon(caoTiaCan, 2) + " m nằm giữa hai dòng Bảng H.7 ⇒ lấy dòng " + SoVn.VietGon(c, 2) + " m");
            List<int> lang = new List<int>();
            foreach (HangH7 r in _h7) if (r.DnHong == dnHong && !lang.Contains(r.Lang)) lang.Add(r.Lang);
            lang.Sort();
            HangH7 h = TimH7(dnHong, langUuTien, c);
            if (h == null)
                foreach (int l in lang)
                {
                    if (l <= langUuTien) continue;
                    h = TimH7(dnHong, l, c);
                    if (h != null)
                    {
                        gc.Add("lăng " + langUuTien + " mm không có ở dòng " + SoVn.VietGon(c, 2) + " m (Bảng H.7 \"-\") ⇒ lăng " + l + " mm");
                        break;
                    }
                }
            ghiChu = string.Join("; ", gc.ToArray());
            return h;
        }
        public static double CaoTiaMin(string loaiNha)
        {
            DamBao();
            foreach (H27 r in _h27) if (r.LoaiNha == loaiNha) return r.CaoTiaMin;
            return double.NaN;
        }
        public static double KpVoi(int dnHong)
        {
            DamBao();
            foreach (KpV r in _kp) if (r.DnHong == dnHong) return r.Kp;
            return double.NaN;
        }
        public static double HeSoPlA(string nhom, string muc)
        {
            DamBao();
            string ma = MaNhom(nhom);
            if (string.IsNullOrEmpty(muc) || muc == "khong") return 1;
            foreach (PlA r in _pla) if (r.Nhom == ma && r.Muc == muc) return r.HeSo;
            return 1;
        }
        public static List<HangH56> CacHangH56()
        {
            DamBao();
            List<HangH56> ds = new List<HangH56>();
            foreach (HangH56 r in _h56)
            {
                HangH56 h = new HangH56();
                h.Bang = r.Bang; h.DoiTuong = r.DoiTuong; h.DieuKien = r.DieuKien; h.Nguon = r.Nguon; h.SoTia = r.SoTia; h.Q = r.Q; h.QThem = r.QThem;
                ds.Add(h);
            }
            return ds;
        }

        // ===== K đầu phun (định nghĩa đơn vị, JSON "k_dau_phun") =====
        public static double DoiK(double k, string donVi)
        {
            DamBao();
            switch (donVi)
            {
                case "gpm": return k * _galMin / Math.Sqrt(_psiMpa);
                case "lpm_bar": return k / 60 / Math.Sqrt(_barMpa);
                case "tcvn": return k * _tcvnNhan;
                case "loi": return k;
            }
            return double.NaN;
        }
        /// Chữ ghi K ⇒ K dạng lõi l/(s·MPa^0,5); không đọc được ⇒ NaN. Đơn vị nhận: gpm · lpm, l/min, l/(min·bar^0,5), lít/phút · TCVN · l/(s·MPa^0,5).
        /// Chữ lạ trước số ("SPK-01") ⇒ NaN. Số < 2 kèm đơn vị l/(s·MPa^0,5) là K của B.2.2 (0,42): cùng nhãn đơn vị với dạng lõi, dạng lõi nhỏ vậy thì không có đầu phun.
        /// laThuocTinh (thuộc tính block, nhãn trên bản vẽ): đơn vị trống hoặc lạ ⇒ đoán theo độ lớn. Gõ tay: đơn vị lạ ⇒ NaN;
        /// không đơn vị thì "K80" đọc như nhãn "K80" (đoán theo độ lớn), số trần là dạng lõi.
        public static double DocK(string chu, bool laThuocTinh)
        {
            string s = ChuVn.BoDau(chu).ToLowerInvariant();
            Match m = Regex.Match(s, @"\d[\d.,]*");
            if (!m.Success) return double.NaN;
            double x = SoVn.DocSoNhap(m.Value);
            if (double.IsNaN(x) || x <= 0) return double.NaN;
            string truoc = Regex.Replace(s.Substring(0, m.Index), @"\s", ""), duoi = Regex.Replace(s.Substring(m.Index + m.Length), @"\s", "").TrimStart('(');
            bool coK = Regex.IsMatch(truoc, @"^(hesok|k([-_]?factor)?)(dauphun)?[-=:.]*$");
            if (truoc != "" && !coK) return double.NaN;
            string dv;
            if (duoi.StartsWith("gpm")) dv = "gpm";
            else if (Regex.IsMatch(duoi, @"^(lpm|l(it)?/\(?(min|(phut|ph|p)(?![a-z])))")) dv = "lpm_bar";
            else if (!laThuocTinh && Regex.IsMatch(duoi, @"^tcvn(b\.?2\.?2|7336.*)?$")) dv = "tcvn"; // "K=5.6 TCVN 6305" là tên tiêu chuẩn, không phải đơn vị
            else if (Regex.IsMatch(duoi, @"^l(it)?/\(?s.*mpa")) dv = x < 2 ? "tcvn" : "loi";
            else if (laThuocTinh || (coK && duoi == "")) dv = x < 2 ? "tcvn" : x < 30 ? "gpm" : "lpm_bar"; // < 2 TCVN B.2.2; 2…< 30 gpm; ≥ 30 l/(min·bar^0,5)
            else if (duoi == "") dv = "loi";
            else return double.NaN;
            return DoiK(x, dv);
        }

        public static List<int> DsDnKhiNuoc()
        {
            DamBao();
            List<int> ds = new List<int>();
            foreach (HangB2 r in _b2) if (r.Loai == "khi_nuoc" && !ds.Contains(r.Dn)) ds.Add(r.Dn);
            ds.Sort();
            return ds;
        }
        public static string[] QuyUocQuet(string khoa)
        {
            DamBao();
            object[] m = DocJson.Mang(DocJson.Lay(_quet, khoa));
            if (m == null) return new string[0];
            string[] kq = new string[m.Length];
            for (int i = 0; i < m.Length; i++) kq[i] = DocJson.Chu(m[i]);
            return kq;
        }

        // QCVN 10:2025 H.2.12 "1,20 m ± 0,15 m" (JSON "h212_cao_van.gia_tri") — mặc định TL_HONG_CAO_VAN
        internal static double CaoVanH212() { DamBao(); return _caoVan; }

        // Ngưỡng quy chuẩn (JSON "nguong": v_max, p_dau_max, p_bdk_max, cuc_bo_ti_le, kc_dau_min, t_ngoai_nha_h…), mỗi khoá có nguon + nguyen_van.
        internal static double Nguong(string khoa)
        {
            DamBao();
            double x;
            if (!_nguong.TryGetValue(khoa, out x) || double.IsNaN(x))
                throw new Exception(TEN_FILE + ": thiếu ngưỡng \"nguong." + khoa + ".gia_tri\" (" + (_file ?? "") + ")");
            return x;
        }

        // Dùng cho LoiTs (bể theo Bảng 1 khi SuaR4) và test: đường dẫn file đã nạp.
        internal static string FileDaNap() { return _file; }
    }
}
