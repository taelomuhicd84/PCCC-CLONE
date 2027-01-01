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
        const string CN_TOHOP = "BC_TOHOP";

        static bool CnLaNut(string ma) { return ma.StartsWith("BC_NUTAN", StringComparison.OrdinalIgnoreCase) || ma.Equals(CN_TOHOP, StringComparison.OrdinalIgnoreCase); }
        static bool CnLaChuong(string ma) { return Regex.IsMatch(ma, "^BC_(CHUONG|COI_DEN|TOHOP)", RegexOptions.IgnoreCase); }

        /// hop, loi_ra; ma, ma_chuong, ma_chuong_phong, ma_den, day; chuong_phong, den_phong (bỏ = máy tự quyết). Không có loi_ra: chỉ trả danh sách lối ra, không vẽ.
        static void OpChuongNutDen(GoiSpec g, Dictionary<string, object> o)
        {
            string maN = LayChu(o, "ma", "BC_NUTAN"), maC = LayChu(o, "ma_chuong", "BC_COI_DEN");
            if (maC.Equals(CN_TOHOP, StringComparison.OrdinalIgnoreCase)) maN = CN_TOHOP;
            if (!CnLaNut(maN)) throw new System.Exception("\"ma\" phải là mã nút ấn: BC_NUTAN, BC_NUTAN_DC hoặc BC_TOHOP (một khối thay cả nút và chuông)");
            if (!CnLaChuong(maC)) throw new System.Exception("\"ma_chuong\" phải là BC_COI_DEN, BC_CHUONG, BC_CHUONG_DC hoặc BC_TOHOP");
            List<BtNen> ds = BtQuet(g, o); Dictionary<string, object> kq;
            if (Lay(o, "loi_ra") == null) kq = BtBuoc1(ds);
            else
            {
                BtNhanLoiRa(g, ds, Lay(o, "loi_ra"));
                bool diaChi = maN.EndsWith("_DC", StringComparison.OrdinalIgnoreCase) || ds.Exists(n => n.Mb.Tb.Exists(t => BtDauBao(t.Ma) && t.Ma.EndsWith("_DC", StringComparison.OrdinalIgnoreCase)));
                BtCo coN = BtLayCo(g, maN), coC = maN.Equals(CN_TOHOP, StringComparison.OrdinalIgnoreCase) ? null : BtLayCo(g, maC);
                List<Point3d[]> tia = new List<Point3d[]>();
                foreach (BtNen n in ds.Where(x => x.Ra.Count > 0))
                {
                    CnNut(n, coN, coC);
                    if (LayCo(o, "chuong_phong", true)) CnChuongPhong(g, n, LayChu(o, "ma_chuong_phong", diaChi ? "BC_CHUONG_DC" : "BC_CHUONG"), Lay(o, "chuong_phong") != null);
                    if (LayCo(o, "den_phong", !diaChi)) CnDenPhong(n, BtLayCo(g, LayChu(o, "ma_den", "BC_CHI_THI")), tia);
                    else if (diaChi && Lay(o, "den_phong") == null) n.Bao.Add("hệ địa chỉ: không đặt đèn báo phòng (TCVN 7568-14:2025 5.8.2.4.3 e), cần thì \"den_phong\":true");
                }
                kq = BtVe(g, ds);
                string day = LayChu(o, "day", "DAY_BC"); if (TimMa(g.Dm, day) == null) throw new System.Exception("\"day\": mã dây không có trong danh mục: " + day);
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
            List<double[]> nut = new List<double[]>(); List<BtLoiRa> da = new List<BtLoiRa>();
            foreach (BtLoiRa r in n.Ra)
            {
                string noi = r.Noi + " " + n.O(r.C.X, r.C.Y);
                if (da.Exists(x => x.Trong == r.Trong && TinhToan.DoRoi.TinhDoRoi.Cach(x.P, r.P) < gop)) continue;
                da.Add(r);
                BtDo co = BtCoSan(n, r.Trong, r.C.X, r.C.Y, r.C.Rong / 2 + tim + 0.5, CnLaNut);
                if (co != null)
                {
                    if (nut.Exists(p => p[0] == co.Fx && p[1] == co.Fy)) continue;
                    n.Them(BtGhi(co, noi, BtCanCu("nut_loi_ra"))); nut.Add(BtDiem(co));
                    CnKemChuong(n, co, coC); continue;
                }
                List<BtDo> d = BtCanhCua(n, r.Trong, r.C, cach, trong, bo) ?? BtCanhCua(n, r.Trong, r.C, cach, trong, coN);
                if (d == null) { n.Bao.Add(noi + ": hai bên cửa không còn chỗ tường trống cho nút ấn, tự đặt bằng thao tác dat"); continue; }
                if (d.Count < bo.Length) n.Bao.Add(noi + ": có chỗ cho nút nhưng không còn chỗ cho " + coC.Ma);
                nut.Add(BtDiem(d[0])); BtGhi(d[0], noi, BtCanCu("nut_loi_ra")); if (d.Count > 1) BtGhi(d[1], "đi cặp nút", BtCanCu("chuong_cap"));
                d.ForEach(n.Them);
            }
            foreach (TbMp t in n.Mb.Tb.Where(t => CnLaNut(t.Ma) && t.Phong >= 0)) if (!nut.Exists(p => p[0] == t.Xt && p[1] == t.Yt)) nut.Add(new double[] { t.Xt, t.Yt, t.Phong });

            // Quãng đường tới nút, khoảng cách giữa hai nút
            double lon = BtSo("phong_lon_m2"); Dictionary<BtDo, List<BtDo>> cap = new Dictionary<BtDo, List<BtDo>>();
            List<double[]> can = Enumerable.Range(0, n.Mb.Phong.Count).Where(i => n.Mb.Phong[i].LyDoBo == "" && BtDiDuoc(n.Mb.Phong[i]) && (BtLoiDi(n.Mb.Phong[i]) || n.Mb.Phong[i].A() >= lon)).SelectMany(i => BtMau(n, i)).ToList();
            Func<double[], BtDo> dat = p =>
            {
                double[] q; n.Mb.Phong[(int)p[2]].ToiRanh(p[0], p[1], out q);
                List<BtDo> d = BtCanh(n, (int)p[2], q[0], q[1], q[2], q[3], 0, 0, 0, 0, tim, trong, bo) ?? BtCanh(n, (int)p[2], q[0], q[1], q[2], q[3], 0, 0, 0, 0, tim, trong, coN);
                if (d == null) return null;
                BtGhi(d[0], "để quãng đường tới nút, giữa hai nút không quá " + SoVn.VietGon(max, 1) + " m", BtCanCu("nut_quang_duong"));
                cap[d[0]] = d; return d[0];
            };
            List<double[]> con = BtPhu(n, nut, can, can, max, dat);
            if (con.Count > 0) n.Bao.Add("còn chỗ cách nút ấn quá " + SoVn.VietGon(max, 1) + " m hoặc không có đường đi đọc được, vd " + n.O(con[0][0], con[0][1]) + " (" + n.Mb.Phong[(int)con[0][2]].Ten + "): soát cửa, tự đặt thêm nút");
            double ho = BtChiaKhe(n, nut, can, max, dat);
            if (ho == double.MaxValue) n.Bao.Add("có nút ấn không tìm được đường đi tới nút khác: chưa kiểm được khoảng cách giữa các nút");
            else if (ho > max + 1e-6) n.Bao.Add("hai nút ấn kề nhau còn cách " + SoVn.VietGon(ho, 1) + " m, quá " + SoVn.VietGon(max, 1) + " m: tự đặt thêm nút ở giữa");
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
            if (coC == null || nut.Ma.Equals(CN_TOHOP, StringComparison.OrdinalIgnoreCase)) return;
            BtDo co = BtCoSan(n, nut.Phong, nut.X, nut.Y, 1.5, CnLaChuong);
            if (co != null) { n.Them(BtGhi(co, "đi cặp nút", BtCanCu("chuong_cap"))); return; }
            double[] q; n.Mb.Phong[nut.Phong].ToiRanh(nut.Fx, nut.Fy, out q);
            List<BtDo> d = BtCanh(n, nut.Phong, q[0], q[1], q[2], q[3], nut.CoSan ? BT_NUA : nut.Co.A, 0, 0, coC.A + BT_HO, BtSo("tim_cho_trong"), 0, coC);
            if (d == null) n.Bao.Add("nút ấn " + n.O(nut.X, nut.Y) + ": không còn chỗ tường cho " + coC.Ma); else n.Them(BtGhi(d[0], "đi cặp nút", BtCanCu("chuong_cap")));
        }

        /// Cửa của phòng i ra lối đi: cửa giáp hành lang, sảnh trước, rồi cửa dẫn được ra ngoài, rồi cửa bất kỳ. Ô trống không cánh không tính.
        static CuaMp CnCuaPhong(BtNen n, int i)
        {
            return n.Mb.Cua.Where(c => c.Loai == LoaiVach.Cua && (c.A == i || c.B == i)).OrderBy(c =>
            {
                int j = c.A == i ? c.B : c.A;
                return j >= 0 && BtLoiDi(n.Mb.Phong[j]) ? 0 : j >= 0 && TT_DrLoiRa(n.Mb, c, i) ? 1 : 2;
            }).ThenByDescending(c => Math.Round(c.Rong, 2)).FirstOrDefault();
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

        static void CnDenPhong(BtNen n, BtCo co, List<Point3d[]> tia)
        {
            List<TbMp> daDung = new List<TbMp>();
            for (int i = 0; i < n.Mb.Phong.Count; i++)
            {
                PhongMp p = n.Mb.Phong[i]; List<TbMp> bao = n.Mb.Tb.FindAll(t => t.Phong == i && BtDauBao(t.Ma));
                if (bao.Count == 0 || BtLoiDi(p) || BtLaThang(p)) continue;
                CuaMp c = CnCuaPhong(n, i); int j = c == null ? -1 : c.A == i ? c.B : c.A;
                if (j < 0) { n.Bao.Add(p.Ten + (c == null ? ": có đầu báo mà không đọc được cửa" : ": cửa mở thẳng ra ngoài nhà") + ", không đặt đèn báo phòng"); continue; }
                TbMp san = n.Mb.Tb.Where(t => t.Phong == j && t.Ma.StartsWith("BC_CHI_THI", StringComparison.OrdinalIgnoreCase) && !daDung.Contains(t) && BtToiCua(c, t.Xt, t.Yt) <= 1).OrderBy(t => BtToiCua(c, t.Xt, t.Yt)).FirstOrDefault();
                if (san != null) { daDung.Add(san); n.Them(BtGhi(BtTuTb(san), "ngoài cửa " + p.Ten, BtCanCu("den_phong_cua"))); continue; }
                List<BtDo> b = BtCanhCua(n, j, c, BtSo("den_phong_cach_cua"), 0, co);
                if (b == null) { n.Bao.Add(p.Ten + ": ngoài cửa không còn chỗ tường cho đèn báo phòng"); continue; }
                n.Them(BtGhi(b[0], "ngoài cửa " + p.Ten, BtCanCu("den_phong_cua")));
                double[] w = n.Wcs(b[0].X, b[0].Y);
                tia.AddRange(bao.Select(t => { double[] q = n.Wcs(t.X, t.Y); return new Point3d[] { new Point3d(q[0], q[1], 0), new Point3d(w[0], w[1], 0) }; }));
            }
        }
    }
}
