// Thu17_DoiChung.cs — phép tính 17: chạy mọi ca của bộ đối chứng Python độc lập (ca/doi_chung_17.json) qua lõi. Mỗi số so theo sai số ghi trong ca, kết luận phải trùng hẳn.
// Ca có "doi_luat": đáp án sửa theo điều khoản đối chiếu được ngày 25/12/2026, lý do ghi ngay trong ca.
// Ca có "phan_xu": hai bên lệch, đã mở lại nguyên văn, lấy kết luận ở đó. Ca lõi không có hàm tương ứng nằm ở KHONG_HAM, in ra từng dòng.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.DoRoi;

public class Thu17_DoiChung
{
    static readonly Dictionary<string, string> KHONG_HAM = new Dictionary<string, string> {
        { "C_H_DAI_AM", "lõi không nhận chiều dài: lấy từ ranh phòng nên không âm được" },
        { "F_13_KHONG_NGUOI", "lõi không biết phòng có người làm việc hay không: coi như có (dư an toàn), người dùng chọn Không cần" },
        { "F_13_CO_DUONG", "lõi không nhận đường thoát nạn bên trong gian phòng: xét cả phòng (dư an toàn)" } };

    static readonly Dictionary<string, string> O_LOI = new Dictionary<string, string> { { "quang_thong_lm", "quang thông Φ" }, { "I0_cd", "cường độ I0" }, { "goc_chum_beta_do", "góc chùm β" }, { "bang_cd", "bảng cường độ" },
        { "cao_den_m", "cao lắp" }, { "he_so_MF", "DR_MF" }, { "rong_m", "bề rộng" }, { "cao_bien_m", "DR_BIEN_H" }, { "kieu_chieu", "DR_BIEN_Z" } };

    public static void Chay(ThuKiem k)
    {
        object[] ds = DocJson.Mang(DocJson.Lay(DocJson.Obj(DocJson.Doc(Path.Combine(TimDuLieu.ThuMucGoc(), "04_KIEM_THU_TINH", "ca", "doi_chung_17.json"))), "ca"));
        int khong = 0, phan = 0;
        foreach (object o in ds)
        {
            Dictionary<string, object> c = DocJson.Obj(o), ra = Phang(DocJson.Obj(c["ra"])), sai = DocJson.Obj(c["sai_so"]), px = DocJson.Obj(DocJson.Lay(c, "phan_xu"));
            string ma = DocJson.Chu(c["ma"]), lech = "";
            if (KHONG_HAM.ContainsKey(ma)) { khong++; Console.WriteLine("KHONG CO HAM  DC17 " + ma + ": " + KHONG_HAM[ma]); continue; }
            if (px != null) { phan++; foreach (string x in ra.Keys.Where(x => x.StartsWith("ket_luan") || x == "o_bao_loi").ToList()) ra.Remove(x); foreach (KeyValuePair<string, object> p in Phang(new Dictionary<string, object> { { "ket_luan", px["ket_luan"] } })) ra[p.Key] = p.Value; }
            Dictionary<string, object> co;
            try { co = Tinh(ma, DocJson.Obj(c["vao"]), DocJson.Chu(DocJson.Lay(ra, "o_bao_loi"))); }
            catch (Exception ex) { k.Loi("DC17 " + ma, ex.ToString()); continue; }
            foreach (KeyValuePair<string, object> p in ra)
            {
                object t; if (!co.TryGetValue(p.Key, out t)) { lech += " | " + p.Key + ": lõi không trả số này"; continue; }
                if (p.Value is string) { if (!Equals(p.Value, t)) lech += " | " + p.Key + ": lõi " + t + ", đối chứng " + p.Value; continue; }
                double a = Convert.ToDouble(t), b = p.Value == null ? double.NaN : DocJson.So(p.Value); if (double.IsInfinity(a)) a = double.NaN; // JSON của lõi ghi null cho cả hai
                double tol = sai.ContainsKey("tuyet_doi") ? DocJson.So(sai["tuyet_doi"]) : DocJson.So(sai["tuong_doi"]) * Math.Abs(b);
                if (!(double.IsNaN(a) && double.IsNaN(b)) && !(Math.Abs(a - b) <= tol)) lech += " | " + p.Key + ": lõi " + ThuKiem.In(a) + ", đối chứng " + ThuKiem.In(b);
            }
            k.Dung("DC17 " + ma + (px != null ? " (đã phân xử)" : ""), lech == "", lech);
        }
        k.Dung("DC17 đủ 120 ca: " + (ds.Length - khong) + " ca chạy qua lõi, " + khong + " ca lõi không có hàm, " + phan + " ca đã phân xử", ds.Length == 120 && khong == KHONG_HAM.Count);
    }

    /// {"ket_luan": {"5.1.4": "DAT"}} -> "ket_luan.5.1.4"; {"cac_E_lux": [a, b]} -> "cac_E_lux.0", "cac_E_lux.1".
    static Dictionary<string, object> Phang(Dictionary<string, object> d)
    {
        Dictionary<string, object> r = new Dictionary<string, object>();
        foreach (KeyValuePair<string, object> p in d)
        {
            Dictionary<string, object> con = DocJson.Obj(p.Value); object[] m = p.Value is string ? null : DocJson.Mang(p.Value);
            if (con != null) foreach (KeyValuePair<string, object> q in con) r[p.Key + "." + q.Key] = q.Value;
            else if (m != null) for (int i = 0; i < m.Length; i++) r[p.Key + "." + i] = m[i];
            else r[p.Key] = p.Value;
        }
        return r;
    }

    // ----- dựng số liệu -----
    static double[] D(double x, double y) { return new double[] { x, y }; }
    static List<double[]> Hcn(double x0, double y0, double x1, double y1) { return new List<double[]> { D(x0, y0), D(x1, y0), D(x1, y1), D(x0, y1) }; }
    static double So(Dictionary<string, object> d, string k) { object o = DocJson.Lay(d, k); return o == null ? double.NaN : DocJson.So(o); }
    static List<double[]> Diem(object o) { return DocJson.Mang(o).Select(p => DocJson.Mang(p).Select(x => DocJson.So(x)).ToArray()).ToList(); }
    static string Chu(double x) { return double.IsNaN(x) ? "" : SoVn.VietGon(x, 12); }
    static double Hs(string k) { return HangSo.So(PhienDoRoi.DU_LIEU, k); }

    static PhongDr P(string ten, List<double[]> bien, double b)
    {
        PhongDr p = new PhongDr { Ten = ten, Bien = bien };
        for (double x = bien.Min(q => q[0]) + b / 2; x < bien.Max(q => q[0]); x += b)
            for (double y = bien.Min(q => q[1]) + b / 2; y < bien.Max(q => q[1]); y += b)
                if (TimDuong.Trong(new List<List<double[]>> { bien }, D(x, y))) p.Luoi.Add(new double[] { x, y, Ranh(bien, x, y) });
        return p;
    }
    static double Ranh(List<double[]> v, double x, double y)
    {
        double m = double.MaxValue;
        for (int i = 0, j = v.Count - 1; i < v.Count; j = i++)
        {
            double dx = v[i][0] - v[j][0], dy = v[i][1] - v[j][1], t = Math.Max(0, Math.Min(1, ((x - v[j][0]) * dx + (y - v[j][1]) * dy) / (dx * dx + dy * dy)));
            m = Math.Min(m, TinhDoRoi.Cach(D(x, y), D(v[j][0] + t * dx, v[j][1] + t * dy)));
        }
        return m;
    }

    static LoaiDen Loai(Dictionary<string, object> d)
    {
        object b = DocJson.Lay(d, "bang_cd");
        return new LoaiDen { Phi = Chu(So(d, "quang_thong_lm")), Beta = Chu(So(d, "goc_chum_beta_do")), I0 = Chu(So(d, "I0_cd")), Cao = Chu(So(d, "cao_den_m")),
            Bang = b == null ? "" : string.Join("; ", Diem(b).Select(p => Chu(p[0]) + ":" + Chu(p[1])).ToArray()) };
    }
    static List<Dictionary<string, object>> CacDen(Dictionary<string, object> v) { object o = DocJson.Lay(v, "den"); return o == null ? new List<Dictionary<string, object>>() : DocJson.Mang(o).Select(x => DocJson.Obj(x)).ToList(); }

    static int dem;
    static void Dat(string ma, string v) { ThamSo t = PhienDoRoi.Tim(PhienDoRoi.DamBaoThamSo(), ma); t.GiaTri = v; t.Nguon = NguonSo.Nhap; }

    /// Phiên mới: mọi đèn của ca cùng một loại, lấy số của đèn đầu.
    static KqDoRoi Phien(PhongDr p, Dictionary<string, object> v)
    {
        List<Dictionary<string, object>> den = CacDen(v);
        foreach (Dictionary<string, object> d in den) p.Den.Add(new TbDr { X = double.IsNaN(So(d, "x_m")) ? 0 : So(d, "x_m"), Y = double.IsNaN(So(d, "y_m")) ? 0 : So(d, "y_m") });
        PhienDoRoi.DatQuet("dc_" + (dem++) + ".dwg", new List<PhongDr> { p }, null);
        LoaiDen l = den.Count > 0 ? Loai(den[0]) : v.ContainsKey("cao_den_m") ? Loai(v) : new LoaiDen { I0 = "50", Beta = "120" }, q = PhienDoRoi.Den[0];
        if (v.ContainsKey("cao_den_m") && l.I0 == "") { l.I0 = "50"; l.Beta = "120"; }
        q.Phi = l.Phi; q.Beta = l.Beta; q.I0 = l.I0; q.Bang = l.Bang; q.Cao = l.Cao;
        if (v.ContainsKey("he_so_MF")) Dat("DR_MF", Chu(So(v, "he_so_MF")));
        return PhienDoRoi.Tinh();
    }
    static PhepKiem Kiem(KqDoRoi q, string duoi) { return q.So.Kiem.Find(p => p.Ten.Contains(duoi)); }
    static string Muc(PhepKiem p) { return p == null ? "KHONG_XAC_DINH" : p.Muc == MucDat.Dat ? "DAT" : p.Muc == MucDat.KhongDat ? "KHONG_DAT" : p.GiaTri == "chưa nhập" ? "KHONG_XAC_DINH" : "CANH_BAO"; }

    static bool Cat(double[] a, double[] b, double[] c, double[] d)
    {
        Func<double[], double[], double[], double> s = (p, q, r) => (q[0] - p[0]) * (r[1] - p[1]) - (q[1] - p[1]) * (r[0] - p[0]);
        return s(a, b, c) * s(a, b, d) < 0 && s(c, d, a) * s(c, d, b) < 0;
    }

    static Dictionary<string, object> Tinh(string ma, Dictionary<string, object> v, string oLoi)
    {
        Dictionary<string, object> r = new Dictionary<string, object>(); KqDoRoi q; PhongDr p; int[] doan;
        if (oLoi.Length > 0) // số hỏng: phải chặn tính và nêu đúng ô
        {
            p = P(ma[0] == 'C' ? "HÀNH LANG" : "GARA", Hcn(-3, -0.8, 3, 0.8), 0.25); if (ma[0] == 'C') p.RongTay = "x"; p.BienBao.Add(new TbDr());
            Phien(p, v);
            if (ma[0] == 'C') PhienDoRoi.Phong[0].RongTay = Chu(So(v, "rong_m"));
            if (v.ContainsKey("cao_bien_m")) Dat("DR_BIEN_H", Chu(So(v, "cao_bien_m") * 1000));
            if (v.ContainsKey("kieu_chieu") && v["kieu_chieu"] == null) Dat("DR_BIEN_Z", "");
            q = PhienDoRoi.Tinh();
            r["ket_luan"] = q.Loi.Count > 0 && q.So == null && q.Phong.Count == 0 ? "CHAN" : "vẫn tính";
            r["o_bao_loi"] = q.Loi.Count == 1 && q.Loi[0].Contains(O_LOI[oLoi]) ? oLoi : string.Join(" ", q.Loi.ToArray());
            return r;
        }
        switch (ma.Split('_')[0] + "_" + ma.Split('_')[1])
        {
            case "A_M": { double b = So(v, "goc_chum_beta_do"); r["m"] = QuangDen.SoMu(b); r["I_tai_nua_goc_chia_I0"] = QuangDen.TuCuongDo(70, b).I(Math.Cos(b / 2 * Math.PI / 180)) / 70; return r; }
            case "A_PHI": r["I0_cd"] = QuangDen.TuQuangThong(So(v, "quang_thong_lm"), So(v, "goc_chum_beta_do")).I0; return r;
            case "B_5LUX":
            {
                bool duong = (bool)v["tren_duong_thoat_nan"]; p = P(duong ? "HÀNH LANG" : "KHO", Hcn(-2, -0.8, 2, 0.8), 0.25); p.PhuongTien.Add(D(0, 0));
                q = Phien(p, v); PhepKiem k = Kiem(q, "phương tiện PCCC"); r["ket_luan.5.1.6"] = k == null ? "KHONG_AP_DUNG" : Muc(k);
                if (!duong) r["E_lux"] = q.Phong[0].E[0];
                return r;
            }
            case "C_NGUONG":
            {
                BaiDen b = new BaiDen { CanTb = Hs("e_tim") }; b.Diem.Add(new DiemXet { Tim = true }); b.Diem.Add(new DiemXet { Can = Hs("e_tim") * Hs("ty_le_e_dai") });
                KqXet x = b.Xet(new double[] { So(v, "E_tb_tim_lux"), So(v, "E_nho_dai_giua_lux") });
                r["ket_luan.5.1.2_trung_binh_tim"] = x.DatTb ? "DAT" : "KHONG_DAT"; r["ket_luan.5.1.2_dai_giua"] = x.DatMin ? "DAT" : "KHONG_DAT"; return r;
            }
            case "C_H": if (!v.ContainsKey("den"))
                {
                    q = Phien(new PhongDr { Ten = "HÀNH LANG" }, v); r["ket_luan"] = Muc(Kiem(q, "điểm tính")); if (q.Phong[0].E.Length > 0) r["ket_luan"] = "vẫn ra số"; return r;
                }
                break;
            case "D_TS": if (v.ContainsKey("E_lon_lux"))
                {
                    BaiDen b = new BaiDen { TySoMax = Hs("ty_so_max") }; b.Diem.Add(new DiemXet { Deu = true }); b.Diem.Add(new DiemXet { Deu = true });
                    KqXet x = b.Xet(new double[] { So(v, "E_lon_lux"), So(v, "E_nho_lux") });
                    r["ti_so_lon_nho"] = x.EMax / x.EMin; r["ket_luan.5.1.4"] = double.IsNaN(x.TySo) ? "KHONG_XAC_DINH" : x.DatTySo ? "DAT" : "KHONG_DAT"; return r;
                }
                break;
            case "E_BAC": r["gioi_han_cd"] = PhienDoRoi.GioiHanLoa(So(v, "cao_den_m")); return r;
            case "E_CHOI":
            {
                double cao; QuangDen g = PhienDoRoi.Doc(Loai(v), out cao, new List<string>()); r["I_lon_60_90_cd"] = g.IMax(60, 90); r["I_lon_moi_goc_cd"] = g.IMax(0, 90); r["gioi_han_cd"] = PhienDoRoi.GioiHanLoa(cao);
                r["ket_luan.5.1.5"] = Muc(Kiem(Phien(P("GARA", Hcn(0, 0, 4, 4), 0.5), v), "Lóa")); return r;
            }
            case "F_L": { double z = Hs(DocJson.Chu(v["kieu_chieu"]) == "chieu_trong" ? "z_trong" : "z_ngoai"); r["Z"] = z; r["L_max_m"] = So(v, "cao_bien_m") / TinhDoRoi.CaoBien(1, z); return r; }
            case "F_HMIN": r["h_min_m"] = TinhDoRoi.CaoBien(So(v, "khoang_quan_sat_m"), Hs(DocJson.Chu(v["kieu_chieu"]) == "chieu_trong" ? "z_trong" : "z_ngoai")); return r;
            case "F_NHIN": case "F_H": case "F_CAO": case "F_PIN":
            {
                double l = double.IsNaN(So(v, "khoang_quan_sat_m")) ? 20 : So(v, "khoang_quan_sat_m");
                p = new PhongDr { Ten = "HÀNH LANG", Bien = Hcn(-1, -0.8, l + 1, 0.8), Luoi = new List<double[]> { new double[] { l, 0, 0.8 } } }; p.BienBao.Add(new TbDr());
                Phien(p, new Dictionary<string, object>()); r["L_max_m"] = So(v, "cao_bien_m") / TinhDoRoi.CaoBien(1, Hs("z_trong"));
                if (v.ContainsKey("cao_bien_m")) Dat("DR_BIEN_H", Chu(So(v, "cao_bien_m") * 1000));
                if (v.ContainsKey("cao_lap_bien_m")) Dat("DR_BIEN_CAO", Chu(So(v, "cao_lap_bien_m")));
                if (v.ContainsKey("thoi_gian_phut")) Dat("DR_PIN", Chu(So(v, "thoi_gian_phut")));
                q = PhienDoRoi.Tinh(); r["ket_luan"] = r["ket_luan.5.2.7"] = Muc(Kiem(q, "Bề cao biển")); r["ket_luan.4.5"] = Muc(Kiem(q, "Thời gian sáng"));
                PhepKiem c = Kiem(q, "Cao độ lắp biển"); r["ket_luan.5.2.8"] = Muc(c) == "CANH_BAO" && !c.GhiChu.Contains("ngay trên cửa cao hơn 2,7 m") ? "cảnh báo thiếu điều kiện cửa" : Muc(c);
                return r;
            }
            case "F_25":
            {
                List<double[]> bien, b;
                if (v.ContainsKey("tuyen_m"))
                {
                    List<double[]> t = Diem(v["tuyen_m"]); b = new List<double[]> { t[0], t[2] };
                    Func<double, List<double[]>> l = w => new List<double[]> { D(0, -w), D(18 + w, -w), D(18 + w, 10), D(18 - w, 10), D(18 - w, w), D(0, w) };
                    bien = l(0.8); r["doc_tuyen_m"] = TimDuong.QuangDuong(l(1e-5), null, new List<double[]> { b[0] })(b[1]); r["chim_bay_m"] = TinhDoRoi.KhoangCachBien(b, out doan);
                }
                else { b = DocJson.Mang(v["vi_tri_bien_doc_tuyen_m"]).Select(x => D(DocJson.So(x), 0)).ToList(); bien = Hcn(-1, -0.8, b.Max(x => x[0]) + 1, 0.8); r["khoang_lon_nhat_m"] = b.Count < 2 ? double.NaN : TinhDoRoi.KhoangCachBien(b, out doan); }
                p = P("HÀNH LANG", bien, 0.5); foreach (double[] x in b) p.BienBao.Add(new TbDr { X = x[0], Y = x[1] });
                r["ket_luan.5.2.6"] = Muc(Kiem(Phien(p, v), "Khoảng cách giữa hai biển")); r["ket_luan.trung_vi_tri"] = PhienDoRoi.LuuY.Exists(x => x.Contains("1 biển vẽ chồng")) ? "CANH_BAO" : "không báo"; return r;
            }
            case "F_13":
            {
                double xa = So(v, "xa_nhat_toi_loi_ra_m");
                List<double[]> bien = v.ContainsKey("da_giac_m") ? Diem(v["da_giac_m"]) : v.ContainsKey("phong_m") ? Hcn(0, 0, DocJson.So(DocJson.Mang(v["phong_m"])[0]), DocJson.So(DocJson.Mang(v["phong_m"])[1])) : Hcn(0, 0, Math.Sqrt(xa * xa - 25), 5);
                p = P("VĂN PHÒNG", bien, 0.25); p.CuaRa = v.ContainsKey("loi_ra_m") ? Diem(v["loi_ra_m"]) : new List<double[]> { D(0, 0) }; PhanLoaiPhong.Xet(p);
                r["xa_nhat_m"] = r["xa_nhat_duong_di_m"] = p.XaNhat; r["xa_nhat_chim_bay_m"] = p.CuaRa.Count == 0 ? double.NaN : bien.Max(d => p.CuaRa.Min(c => TinhDoRoi.Cach(c, d)));
                r["ket_luan.5.1.1f"] = p.ChuaRo ? "KHONG_XAC_DINH" : p.LoaiMay == LoaiPhong.KhoangTrong ? "PHAI_CO_DEN" : "KHONG_BAT_BUOC"; return r;
            }
        }
        // Độ rọi tại điểm, có tường chắn
        if (v.ContainsKey("diem_m") || v.ContainsKey("cac_diem_m"))
        {
            List<DenTinh> den = CacDen(v).Select(delegate(Dictionary<string, object> d) { double cao; QuangDen g = PhienDoRoi.Doc(Loai(d), out cao, new List<string>()); return new DenTinh { X = So(d, "x_m"), Y = So(d, "y_m"), H = cao, Q = g }; }).ToList();
            List<double[][]> tuong = new List<double[][]>();
            if (v.ContainsKey("tuong_m")) foreach (object t in DocJson.Mang(v["tuong_m"])) tuong.Add(Diem(t).ToArray());
            if (v.ContainsKey("da_giac_m")) { List<double[]> g = Diem(v["da_giac_m"]); for (int i = 0; i < g.Count; i++) tuong.Add(new double[][] { g[i], g[(i + 1) % g.Count] }); }
            Func<double[], double> e = x => TinhDoRoi.Tong(den, So(v, "he_so_MF"), (i, a, b) => !tuong.Exists(t => Cat(D(den[i].X, den[i].Y), D(a, b), t[0], t[1])), x[0], x[1]);
            if (v.ContainsKey("cac_diem_m")) { List<double[]> m = Diem(v["cac_diem_m"]); for (int i = 0; i < m.Count; i++) r["cac_E_lux." + i] = e(m[i]); return r; }
            double[] dd = DocJson.Mang(v["diem_m"]).Select(x => DocJson.So(x)).ToArray(); double xa = TinhDoRoi.Cach(dd, D(den[0].X, den[0].Y));
            r["E_lux"] = e(dd); r["I_theta_cd"] = den[0].Q.I(den[0].H / Math.Sqrt(xa * xa + den[0].H * den[0].H));
            if (den[0].Q.ThieuGoc) r["ket_luan"] = Muc(Kiem(Phien(P("GARA", Hcn(0, 0, 8, 8), 0.5), v), "Bảng cường độ"));
            return r;
        }
        // Cả phòng qua phiên: hành lang (nhóm C, D_TS_HINH) hoặc khoảng trống (nhóm D)
        bool hl = v.ContainsKey("rong_m"); double buoc = hl ? 0.25 : 0.1;
        List<double[]> ranh = hl ? Hcn(0, -So(v, "rong_m") / 2, So(v, "dai_m"), So(v, "rong_m") / 2) : v.ContainsKey("da_giac_m") ? Diem(v["da_giac_m"]) : Hcn(0, 0, DocJson.So(DocJson.Mang(v["phong_m"])[0]), DocJson.So(DocJson.Mang(v["phong_m"])[1]));
        p = P(hl ? "HÀNH LANG" : "GARA", ranh, buoc); q = Phien(p, v); KqPhongDr o = q.Phong[0]; KqXet kx = o.Xet;
        r["ti_so_lon_nho"] = kx.EMax / kx.EMin; r["ket_luan.5.1.4"] = Muc(Kiem(q, "lớn nhất / nhỏ nhất"));
        if (hl)
        {
            r["E_tb_tim_lux"] = o.E.Where((e, i) => o.Bai.Diem[i].Tim).Average(); r["E_nho_tim_lux"] = kx.EMin; r["E_lon_tim_lux"] = kx.EMax; r["E_nho_dai_giua_lux"] = o.E[kx.IMin];
            r["ket_luan.5.1.2_trung_binh_tim"] = Muc(Kiem(q, "trung bình dọc tim")); r["ket_luan.5.1.2_dai_giua"] = Muc(Kiem(q, "dải giữa")); return r;
        }
        PhepKiem mn = Kiem(q, "mọi điểm vùng lõi"); bool het = mn.GhiChu.Contains("không còn điểm nào");
        r["dien_tich_loi_m2"] = het ? 0 : o.Bai.Diem.Count(d => !d.Mep) * buoc * buoc; r["E_nho_loi_lux"] = o.E[kx.IMin]; r["E_lon_loi_lux"] = kx.EMax; r["E_tb_loi_lux"] = o.E.Where((e, i) => !o.Bai.Diem[i].Mep).Average();
        r["ket_luan.5.1.3"] = het && Muc(mn) == "CANH_BAO" ? "KHONG_XAC_DINH" : Muc(mn); return r;
    }
}
