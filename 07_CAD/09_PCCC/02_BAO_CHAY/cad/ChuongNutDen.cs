// Thao tác spec "chuong_nut_den": nút ấn ở lối ra của tầng, chuông / còi đèn đi cặp nút, chuông trong phòng cách âm và khu ngủ, đèn báo phòng ngoài cửa.
// Luật: 07_CAD/01_TRI_THUC_VE/ve/bao_chay/chuong_nut_den.md; trị số: 03_DU_LIEU/bo_tri_chuong_exit.json; nền chung: 19_TINH_TOAN_PCCC/05_NEN_TANG_TINH/cad/BoTriTuong.cs. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC
{
    public partial class Lenh
    {
        /// BC_TOHOP, BC_TOHOP_DC: một khối thay cả nút, chuông, đèn.
        static bool CnLaToHop(string ma) { return ma.StartsWith("BC_TOHOP", StringComparison.OrdinalIgnoreCase); }
        static bool CnLaNut(string ma) { return ma.StartsWith("BC_NUTAN", StringComparison.OrdinalIgnoreCase) || CnLaToHop(ma); }
        static bool CnDiaChi(string ma) { return ma.EndsWith("_DC", StringComparison.OrdinalIgnoreCase); }
        static bool CnLaChuong(string ma) { return Regex.IsMatch(ma, "^BC_(CHUONG|COI_DEN|TOHOP)", RegexOptions.IgnoreCase); }

        /// hop, loi_ra; ma, ma_chuong, ma_chuong_phong, ma_den, day; chuong_phong, den_phong (bỏ = máy tự quyết). Không có loi_ra: chỉ trả danh sách lối ra, không vẽ.
        static void OpChuongNutDen(GoiSpec g, Dictionary<string, object> o)
        {
            string maN = LayChu(o, "ma", "BC_NUTAN"), maC = LayChu(o, "ma_chuong", "BC_COI_DEN"), day = LayChu(o, "day", "DAY_BC");
            if (CnLaToHop(maC)) maN = maC;
            if (!CnLaNut(maN)) throw new System.Exception("\"ma\" phải là mã nút ấn: BC_NUTAN, BC_NUTAN_DC, hoặc BC_TOHOP, BC_TOHOP_DC (một khối thay cả nút và chuông)");
            if (!CnLaChuong(maC)) throw new System.Exception("\"ma_chuong\" phải là BC_COI_DEN, BC_COI_DEN_DC, BC_CHUONG, BC_CHUONG_DC, BC_TOHOP hoặc BC_TOHOP_DC");
            if (TimMa(g.Dm, day) == null) throw new System.Exception("\"day\": mã dây không có trong danh mục: " + day); // trước khi vẽ: thao tác lỗi thì bản vẽ phải còn nguyên
            List<BtNen> ds = BtQuet(g, o); Dictionary<string, object> kq;
            if (Lay(o, "loi_ra") == null) kq = BtBuoc1(ds);
            else
            {
                BtNhanLoiRa(g, ds, Lay(o, "loi_ra"));
                bool diaChi = CnDiaChi(maN) || ds.Exists(n => n.Mb.Tb.Exists(t => BtDauBao(t.Ma) && CnDiaChi(t.Ma)));
                if (diaChi && maN == "BC_NUTAN" && Lay(o, "ma") == null) maN = "BC_NUTAN_DC";
                BtCo coN = BtLayCo(g, maN), coC = CnLaToHop(maN) ? null : BtLayCo(g, maC);
                List<Point3d[]> tia = new List<Point3d[]>();
                foreach (BtNen n in ds.Where(x => x.Ra.Count > 0))
                {
                    CnNut(n, coN, coC);
                    if (LayCo(o, "chuong_phong", true)) CnChuongPhong(g, n, LayChu(o, "ma_chuong_phong", diaChi ? "BC_CHUONG_DC" : "BC_CHUONG"), Lay(o, "chuong_phong") != null);
                    if (LayCo(o, "den_phong", true)) CnDenPhong(n, BtLayCo(g, LayChu(o, "ma_den", "BC_CHI_THI")), tia, Lay(o, "den_phong") != null);
                }
                kq = BtVe(g, ds);
                if (tia.Count > 0)
                {
                    ObjectId lop = DamBaoLopDay(g.Db, g.Tr, CaiDat.TenLop(day));
                    foreach (Point3d[] t in tia) Them(g, TaoPline(t.ToList(), false, lop));
                    kq["tia"] = tia.Count;
                }
            }
            kq["op"] = "chuong_nut_den"; g.KqDoc.Add(kq);
        }

        static void CnNut(BtNen n, BtCo coN, BtCo coC)
        {
            double cach = BtSo("nut_cach_cua"), gop = BtSo("gop_loi_ra"), trong = BtSo("nut_trong_truoc"), tim = BtSo("tim_cho_trong"), max = BtSo("nut_quang_duong");
            BtCo[] bo = coC == null ? new BtCo[] { coN } : new BtCo[] { coN, coC };
            List<double[]> nut = new List<double[]>(); List<BtLoiRa> da = new List<BtLoiRa>(), hong = new List<BtLoiRa>(); // da: lối ra đã có nút
            Func<BtLoiRa, bool> chung = r => da.Exists(x => x.Trong == r.Trong && TinhToan.DoRoi.TinhDoRoi.Cach(x.P, r.P) < gop);
            foreach (BtLoiRa r in n.Ra)
            {
                CuaMp c = BtCuaRa(r); string noi = r.Noi + " " + n.O(c.X, c.Y);
                if (chung(r)) continue;
                BtDo co = BtCoSan(n, r.Trong, c.X, c.Y, c.Rong / 2 + tim + 0.5, CnLaNut);
                if (co != null)
                {
                    da.Add(r);
                    if (nut.Exists(p => p[0] == co.Fx && p[1] == co.Fy)) continue;
                    n.Them(BtGhi(co, noi, BtCanCu("nut_loi_ra"))); nut.Add(BtDiem(co));
                    CnKemChuong(n, co, coC); continue;
                }
                // Không đủ chỗ cho cả cặp sát cửa thì nút vẫn phải sát cửa, chuông tìm chỗ quanh nút
                List<BtDo> d = BtCanhCua(n, r.Trong, c, cach, trong, bo);
                if (bo.Length > 1 && (d == null || BtToiCua(c, d[0].Fx, d[0].Fy) > BtSo("sat_cua"))) d = BtCanhCua(n, r.Trong, c, cach, trong, coN);
                if (d == null) { hong.Add(r); continue; }
                da.Add(r); nut.Add(BtDiem(d[0])); BtGhi(d[0], noi, BtCanCu("nut_loi_ra")); if (d.Count > 1) BtGhi(d[1], "đi cặp nút", BtCanCu("chuong_cap"));
                d.ForEach(n.Them);
                if (d.Count < bo.Length) CnKemChuong(n, d[0], coC);
            }
            foreach (BtLoiRa r in hong.Where(r => !chung(r))) n.Bao.Add(r.Noi + " " + n.O(r.P[0], r.P[1]) + ": trong " + SoVn.VietGon(tim, 1) + " m hai bên cửa không còn chỗ tường, cột trống cho nút ấn (kính không gắn được), tự đặt bằng thao tác dat");
            foreach (TbMp t in n.Mb.Tb.Where(t => CnLaNut(t.Ma) && t.Phong >= 0)) if (!nut.Exists(p => p[0] == t.Xt && p[1] == t.Yt)) nut.Add(new double[] { t.Xt, t.Yt, t.Phong });

            // Quãng đường tới nút, khoảng cách giữa hai nút
            double lon = BtSo("phong_lon_m2"); Dictionary<BtDo, List<BtDo>> cap = new Dictionary<BtDo, List<BtDo>>();
            List<double[]> can = Enumerable.Range(0, n.Mb.Phong.Count).Where(i => n.Mb.Phong[i].LyDoBo == "" && BtDiDuoc(n.Mb.Phong[i]) && (BtLoiDi(n.Mb.Phong[i]) || n.Mb.Phong[i].A() >= lon)).SelectMany(i => BtMau(n, i)).ToList();
            Func<double[], BtDo> dat = p =>
            {
                double[] q; n.Mb.Phong[(int)p[2]].ToiRanh(p[0], p[1], out q);
                List<BtDo> d = BtCanh(n, (int)p[2], q[0], q[1], q[2], q[3], 0, 0, 0, 0, tim, tim, trong, bo) ?? BtCanh(n, (int)p[2], q[0], q[1], q[2], q[3], 0, 0, 0, 0, tim, tim, trong, coN);
                if (d == null) return null;
                BtGhi(d[0], "để quãng đường tới nút, giữa hai nút không quá " + SoVn.VietGon(max, 1) + " m", BtCanCu("nut_quang_duong"));
                cap[d[0]] = d; return d[0];
            };
            List<double[]> con = BtPhu(n, nut, can, can, max, dat);
            if (con.Count > 0) n.Bao.Add("còn chỗ cách nút ấn quá " + SoVn.VietGon(max, 1) + " m hoặc không có đường đi đọc được, vd " + n.O(con[0][0], con[0][1]) + " (" + n.Mb.Phong[(int)con[0][2]].Ten + "): soát cửa, tự đặt thêm nút");
            double ho = BtChiaKhe(n, nut, can, max, dat);
            if (ho > max + 1e-6 && ho < double.MaxValue) n.Bao.Add("hai nút ấn kề nhau còn cách " + SoVn.VietGon(ho, 1) + " m, quá " + SoVn.VietGon(max, 1) + " m: tự đặt thêm nút ở giữa");
            foreach (BtDo d in n.Dat.ToList())
            {
                List<BtDo> c; if (!cap.TryGetValue(d, out c) || coC == null) continue;
                // Còi tìm chỗ cùng lúc với nút, nhưng nút khác có thể đã chiếm chỗ đó
                if (c.Count > 1 && !n.Chan.Exists(k => BtCham(k, c[1].K, 0.02))) n.Them(BtGhi(c[1], "đi cặp nút", BtCanCu("chuong_cap"))); else CnKemChuong(n, d, coC);
            }
        }

        /// Chuông cạnh một nút đã đứng yên; gần đó có chuông rồi thì thôi.
        static void CnKemChuong(BtNen n, BtDo nut, BtCo coC)
        {
            if (coC == null || CnLaToHop(nut.Ma)) return;
            BtDo co = BtCoSan(n, nut.Phong, nut.X, nut.Y, BtSo("tim_cho_trong") + 0.5, CnLaChuong); // xa bằng chỗ đặt được ở dưới, không thì gọi lại đặt thêm cái nữa
            if (co != null) { n.Them(BtGhi(co, "đi cặp nút", BtCanCu("chuong_cap"))); return; }
            double[] q; n.Mb.Phong[nut.Phong].ToiRanh(nut.Fx, nut.Fy, out q);
            List<BtDo> d = BtCanh(n, nut.Phong, q[0], q[1], q[2], q[3], BT_NUA, 0, 0, coC.A + BT_HO, BtSo("sat_cua"), BtSo("tim_cho_trong"), 0, coC);
            if (d == null) n.Bao.Add("nút ấn " + n.O(nut.X, nut.Y) + ": không còn chỗ tường cho " + coC.Ma); else n.Them(BtGhi(d[0], "đi cặp nút", BtCanCu("chuong_cap")));
        }

        /// Cửa của phòng i ra lối đi: cửa giáp hành lang, sảnh trước, rồi cửa dẫn được ra ngoài, rồi cửa bất kỳ. Ô trống không cánh không tính.
        static CuaMp CnCuaPhong(BtNen n, int i)
        {
            CuaMp cua = n.Mb.Cua.Where(c => c.Loai == LoaiVach.Cua && (c.A == i || c.B == i)).OrderBy(c =>
            {
                int j = c.A == i ? c.B : c.A;
                return j >= 0 && BtLoiDi(n.Mb.Phong[j]) ? 0 : j >= 0 && TT_DrLoiRa(n.Mb, c, i) ? 1 : 2;
            }).ThenBy(c => BtKhongCanh(c)).ThenByDescending(c => Math.Round(c.Rong, 2)).FirstOrDefault();
            if (cua != null && BtKhongCanh(cua)) n.Bao.Add(n.Mb.Phong[i].Ten + ": cửa " + n.O(cua.X, cua.Y) + " đọc thành ô rộng " + SoVn.VietGon(cua.Rong, 1) + " m, không thấy cánh cửa nào trong đó: khoảng cách thiết bị tới cửa đang tính từ mép ô, soát lại chỗ đặt");
            return cua;
        }

        /// Phòng i thông thẳng với hành lang, sảnh: trên ranh có từ 0,9 m (một lối đi) không thấy tường, kính, cửa nào ngăn.
        static bool CnThongLoiDi(BtNen n, int i)
        {
            const double BUOC = 0.25; double ho = 0;
            foreach (double[] e in BtVien(n, i))
                for (double s = BUOC / 2, l = Math.Sqrt((e[2] - e[0]) * (e[2] - e[0]) + (e[3] - e[1]) * (e[3] - e[1])); s < l; s += BUOC)
                {
                    double[] q = BtTaiVien(n, i, (int)e[4], e[5] + s); double x = q[0] - 0.5 * q[2], y = q[1] - 0.5 * q[3]; int j = n.Mb.PhongTai(x, y);
                    if (j >= 0 && j != i && BtLoiDi(n.Mb.Phong[j]) && !n.Mb.Vach.BiChan(q[0] + 0.05 * q[2], q[1] + 0.05 * q[3], x, y)) ho += BUOC;
                }
            return ho >= 0.9;
        }

        static void CnChuongPhong(GoiSpec g, BtNen n, string ma, bool moiPhong)
        {
            BtCo co = null;
            for (int i = 0; i < n.Mb.Phong.Count; i++)
            {
                PhongMp p = n.Mb.Phong[i];
                if (p.LyDoBo != "" || BtLoiDi(p) || BtLaThang(p) || !(moiPhong ? !BtKhopTen(p.Ten, "khong_chuong_ten") : BtCanChuong(p))) continue;
                CuaMp c = CnCuaPhong(n, i); if (c == null) { if (!moiPhong) n.Bao.Add(p.Ten + ": không đọc được cửa nên chưa đặt chuông trong phòng"); continue; }
                TbMp san = n.Mb.Tb.Find(t => t.Phong == i && CnLaChuong(t.Ma)); string lyDo = "trong " + p.Ten;
                if (san != null) { n.Them(BtGhi(BtTuTb(san), lyDo, BtCanCu("chuong_phong_ten"))); continue; }
                if (n.Dat.Exists(d => d.Phong == i && CnLaChuong(d.Ma))) continue; // phòng lớn đã có chuông đi cặp nút
                co = co ?? BtLayCo(g, ma);
                List<BtDo> b = BtCanhCua(n, i, c, BtSo("chuong_phong_cach_cua"), 0, co);
                if (b == null) n.Bao.Add(p.Ten + ": cạnh cửa không còn chỗ tường cho chuông"); else n.Them(BtGhi(b[0], lyDo, BtCanCu("chuong_phong_ten")));
            }
        }

        /// Đèn báo phòng ngoài cửa phòng có đầu báo mà tủ không biết vị trí từng cái: đầu báo thường, kể cả sau module ZM. moi: người gọi đòi đèn cả cho phòng chỉ có đầu báo địa chỉ.
        static void CnDenPhong(BtNen n, BtCo co, List<Point3d[]> tia, bool moi)
        {
            int mien = 0; List<Tuple<PhongMp, CuaMp, int, List<TbMp>>> can = new List<Tuple<PhongMp, CuaMp, int, List<TbMp>>>(); // phòng, cửa, phía ngoài cửa, đầu báo
            for (int i = 0; i < n.Mb.Phong.Count; i++)
            {
                PhongMp p = n.Mb.Phong[i]; List<TbMp> bao = n.Mb.Tb.FindAll(t => t.Phong == i && BtDauBao(t.Ma));
                if (bao.Count == 0 || BtLoiDi(p) || BtLaThang(p)) continue;
                if (!moi) { bao.RemoveAll(t => CnDiaChi(t.Ma)); if (bao.Count == 0) { mien++; continue; } }
                CuaMp c = CnCuaPhong(n, i); int j = c == null ? -1 : c.A == i ? c.B : c.A;
                if (!moi && (j < 0 || !BtLoiDi(n.Mb.Phong[j])) && CnThongLoiDi(n, i)) { n.Bao.Add(p.Ten + ": không đọc thấy tường, cửa ngăn với lối đi nên không đặt đèn báo phòng; thông thật thì từ lối đi nhìn thấy đèn trên đầu báo (TCVN 7568-14:2025 5.8.2.4.3 a), có vách và cửa thì vẽ thêm cửa rồi gọi lại"); continue; }
                if (j < 0) { n.Bao.Add(p.Ten + (c == null ? ": có đầu báo mà không đọc được cửa" : ": cửa mở thẳng ra ngoài nhà") + ", không đặt đèn báo phòng"); continue; }
                can.Add(Tuple.Create(p, c, j, bao));
            }
            // Đèn có sẵn là của cửa gần nó nhất, mỗi phòng một đèn. Đo từ chân đèn trên ranh như lúc đặt, cộng phần điểm chèn lệch giữa ký hiệu
            double lech = Math.Abs(co.X0 + co.X1) / 2 + 0.01, tim = BtSo("tim_cho_trong"); Dictionary<PhongMp, TbMp> san = new Dictionary<PhongMp, TbMp>();
            Func<CuaMp, TbMp, double> toi = (c, t) => { double[] q; n.Mb.Phong[t.Phong].ToiRanh(t.X, t.Y, out q); return BtToiCua(c, q[0], q[1]); };
            foreach (var x in can.SelectMany(r => n.Mb.Tb.Where(t => t.Phong == r.Item3 && t.Ma.StartsWith("BC_CHI_THI", StringComparison.OrdinalIgnoreCase) && !t.Ma.Equals("BC_CHI_THI_NGOAI", StringComparison.OrdinalIgnoreCase)).Select(t => new { P = r.Item1, T = t, D = toi(r.Item2, t) })).Where(x => x.D <= tim + lech).OrderBy(x => x.D))
                if (!san.ContainsKey(x.P) && !san.ContainsValue(x.T)) san[x.P] = x.T;
            foreach (Tuple<PhongMp, CuaMp, int, List<TbMp>> r in can)
            {
                CuaMp c = r.Item2; string noi = "ngoài cửa " + r.Item1.Ten; TbMp co1;
                if (san.TryGetValue(r.Item1, out co1))
                {
                    BtDo d = BtTuTb(co1); double xa = toi(c, co1); if (xa > BtSo("sat_cua") + lech) d.Nhac = "có sẵn, " + noi + " mà cách cửa " + SoVn.VietGon(xa, 2) + " m";
                    n.Them(BtGhi(d, noi, BtCanCu("den_phong_cua"))); continue;
                }
                List<BtDo> b = BtCanhCua(n, r.Item3, c, BtSo("den_phong_cach_cua"), 0, co);
                if (b == null) { n.Bao.Add(r.Item1.Ten + ": ngoài cửa " + n.O(c.X, c.Y) + " trong " + SoVn.VietGon(tim, 1) + " m không còn chỗ tường, cột trống cho đèn báo phòng (kính không gắn được), tự đặt bằng thao tác dat"); continue; }
                n.Them(BtGhi(b[0], noi, BtCanCu("den_phong_cua")));
                double[] w = n.Wcs(b[0].X, b[0].Y);
                tia.AddRange(r.Item4.Select(t => { double[] q = n.Wcs(t.X, t.Y); return new Point3d[] { new Point3d(q[0], q[1], 0), new Point3d(w[0], w[1], 0) }; }));
            }
            if (mien > 0) n.Bao.Add(mien + " phòng chỉ có đầu báo địa chỉ: không đặt đèn báo phòng (TCVN 7568-14:2025 5.8.2.4.3 e), cần thì \"den_phong\":true");
        }
    }
}
