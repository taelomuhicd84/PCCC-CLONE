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
            Func<BtLoiRa, bool> chung = r => da.Exists(x => x.Trong == r.Trong && TinhToan.DoRoi.TinhDoRoi.Cach(x.P, r.P) < gop && n.Duong.Tu(BtDiemTuong(n, r.Trong, x.P[0], x.P[1]))(BtDiemTuong(n, r.Trong, r.P[0], r.P[1])) < 2 * gop); // hai bên một vách thì mỗi lối ra một nút
            foreach (BtLoiRa r in n.Ra)
            {
                CuaMp c = BtCuaRa(r); string noi = r.Noi + " " + n.O(c.X, c.Y);
                if (chung(r)) continue;
                string canh = BtNhacCanh(n, r.C); if (canh != "") n.Bao.Add(r.Noi + ": " + canh + (c == r.C ? "" : " (đang lấy cửa rộng " + SoVn.VietGon(c.Rong, 1) + " m ở " + n.O(c.X, c.Y) + ")"));
                BtDo co = BtCoSan(n, r.Trong, c.X, c.Y, c.Rong / 2 + tim + 0.5, CnLaNut), chuong = BtCoSan(n, r.Trong, c.X, c.Y, c.Rong / 2 + tim + 0.5, CnLaChuong);
                if (co != null)
                {
                    da.Add(r); double[] q = BtDiemTuong(n, co.Phong, co.X, co.Y);
                    if (nut.Exists(p => p[0] == q[0] && p[1] == q[1])) continue;
                    n.Them(BtGhi(CnNhacXa(co, CnToi(n, c, co.X, co.Y, co.Phong), coN, noi + " mà cách cửa"), noi, BtCanCu("nut_loi_ra"))); nut.Add(q);
                    CnKemChuong(n, co, coC); continue;
                }
                // Cửa có chuông rồi thì chỉ thêm nút. Không đủ chỗ cho cả cặp sát cửa thì nút vẫn phải sát cửa, chuông tìm chỗ quanh nút
                List<BtDo> d = chuong != null ? null : BtCanhCua(n, r.Trong, c, cach, trong, bo);
                if ((bo.Length > 1 || chuong != null) && (d == null || BtToiCua(c, d[0].Fx, d[0].Fy) > BtSo("sat_cua"))) d = BtCanhCua(n, r.Trong, c, cach, trong, coN);
                if (d == null) { hong.Add(r); continue; }
                da.Add(r); nut.Add(BtDiem(d[0])); BtGhi(d[0], noi, BtCanCu("nut_loi_ra")); if (d.Count > 1) BtGhi(d[1], "đi cặp nút", BtCanCu("chuong_cap"));
                d.ForEach(n.Them);
                if (d.Count < bo.Length) CnKemChuong(n, d[0], coC, chuong);
            }
            foreach (BtLoiRa r in hong.Where(r => !chung(r))) n.Bao.Add(r.Noi + " " + n.O(r.P[0], r.P[1]) + ": trong " + SoVn.VietGon(tim, 1) + " m hai bên cửa không còn chỗ tường, cột trống cho nút ấn (kính không gắn được), tự đặt bằng thao tác dat");
            foreach (TbMp t in n.Mb.Tb.Where(t => CnLaNut(t.Ma) && t.Phong >= 0)) { double[] q = BtDiemTuong(n, t.Phong, t.X, t.Y); if (!nut.Exists(p => p[0] == q[0] && p[1] == q[1])) nut.Add(q); }

            // Quãng đường tới nút, khoảng cách giữa hai nút
            double lon = BtSo("phong_lon_m2"); Dictionary<BtDo, List<BtDo>> cap = new Dictionary<BtDo, List<BtDo>>();
            List<double[]> can = Enumerable.Range(0, n.Mb.Phong.Count).Where(i => BtLoiDi(n.Mb.Phong[i]) || n.Mb.Phong[i].LyDoBo == "" && BtDiDuoc(n.Mb.Phong[i]) && n.Mb.Phong[i].A() >= lon).SelectMany(i => BtMau(n, i)).ToList();
            // Khu trong phòng không có đường ra (phòng kính, ô thông tầng vẽ một nét) trong khi phần còn lại của phòng thì có: không đặt, chỉ báo
            List<Func<double[], double>> tuRa = n.Ra.Select(r => n.Duong.Tu(r.P)).ToList(); List<double[]> kin = can.Where(p => !BtLoiDi(n.Mb.Phong[(int)p[2]])).GroupBy(p => p[2]).SelectMany(x => { List<double[]> k = x.Where(p => tuRa.All(f => f(p) == double.MaxValue)).ToList(); return k.Count < x.Count() ? k : new List<double[]>(); }).ToList();
            Func<double[], BtDo> dat = p =>
            {
                double[] q; n.Mb.Phong[(int)p[2]].ToiRanh(p[0], p[1], out q);
                List<BtDo> d = BtCanh(n, (int)p[2], q[0], q[1], q[2], q[3], 0, 0, 0, 0, tim, tim, trong, bo) ?? BtCanh(n, (int)p[2], q[0], q[1], q[2], q[3], 0, 0, 0, 0, tim, tim, trong, coN);
                if (d == null) return null;
                BtGhi(d[0], "để quãng đường tới nút, giữa hai nút không quá " + SoVn.VietGon(max, 1) + " m", BtCanCu("nut_quang_duong"));
                cap[d[0]] = d; return d[0];
            };
            List<double[]> con = BtPhu(n, nut, can.Except(kin).ToList(), max, gop, dat); con.AddRange(kin.Where(p => nut.All(q => n.Duong.Tu(q)(p) > max + 1e-6)));
            if (con.Count > 0)
            {
                List<Func<double[], double>> tu = nut.Select(n.Duong.Tu).ToList(); var xa = con.Select(p => new { P = p, D = tu.Select(f => f(p)).DefaultIfEmpty(double.MaxValue).Min() }).OrderByDescending(x => x.D).First();
                n.Bao.Add("còn chỗ cách nút ấn quá " + SoVn.VietGon(max, 1) + " m hoặc không có đường đi đọc được, vd " + n.O(xa.P[0], xa.P[1]) + " (" + n.Mb.Phong[(int)xa.P[2]].Ten + (xa.D < double.MaxValue ? ", cách " + SoVn.VietGon(xa.D, 1) + " m" : ", không có đường tới nút nào") + "): soát cửa, tự đặt thêm nút");
            }
            double ho = BtChiaKhe(n, nut, can, max, dat);
            if (ho > max + 1e-6 && ho < double.MaxValue) n.Bao.Add("hai nút ấn kề nhau còn cách " + SoVn.VietGon(ho, 1) + " m, quá " + SoVn.VietGon(max, 1) + " m: tự đặt thêm nút ở giữa");
            foreach (BtDo d in n.Dat.ToList())
            {
                List<BtDo> c; if (!cap.TryGetValue(d, out c) || coC == null) continue;
                // Còi tìm chỗ cùng lúc với nút, nhưng nút khác có thể đã chiếm chỗ đó
                if (c.Count > 1 && !n.Chan.Exists(k => BtCham(k, c[1].K, 0.02))) n.Them(BtGhi(c[1], "đi cặp nút", BtCanCu("chuong_cap"))); else CnKemChuong(n, d, coC);
            }
        }

        /// Chuông cạnh một nút đã đứng yên; gần đó (co: ở chính cửa đó) có chuông rồi thì thôi.
        static void CnKemChuong(BtNen n, BtDo nut, BtCo coC, BtDo co = null)
        {
            if (coC == null || CnLaToHop(nut.Ma)) return;
            co = co ?? BtCoSan(n, nut.Phong, nut.X, nut.Y, BtSo("tim_cho_trong") + 0.5, CnLaChuong); // xa bằng chỗ đặt được ở dưới, không thì gọi lại đặt thêm cái nữa
            double[] q; n.Mb.Phong[nut.Phong].ToiRanh(nut.Fx, nut.Fy, out q);
            if (co != null)
            {
                double[] p; n.Mb.Phong[co.Phong].ToiRanh(co.X, co.Y, out p);
                n.Them(BtGhi(CnNhacXa(co, BtToiDoan(q[0], q[1], q[2], q[3], BT_NUA, p[0], p[1]), coC, "đi cặp nút " + n.O(nut.X, nut.Y) + " mà cách nút"), "đi cặp nút", BtCanCu("chuong_cap"))); return;
            }
            List<BtDo> d = BtCanh(n, nut.Phong, q[0], q[1], q[2], q[3], BT_NUA, 0, 0, coC.A + BT_HO, BtSo("sat_cua"), BtSo("tim_cho_trong"), 0, coC);
            if (d == null) n.Bao.Add("nút ấn " + n.O(nut.X, nut.Y) + ": không còn chỗ tường cho " + coC.Ma); else n.Them(BtGhi(d[0], "đi cặp nút", BtCanCu("chuong_cap")));
        }

        /// Cửa của phòng i ra lối đi: cửa giáp hành lang, sảnh trước, rồi cửa dẫn được ra ngoài, rồi cửa bất kỳ; cùng hạng thì ô thấy cánh trước (tấm kính, cửa sổ một nét cũng đọc ra ô cửa), rồi ô rộng. Ô trống không tính.
        static CuaMp CnCuaPhong(BtNen n, int i)
        {
            return n.Mb.Cua.Where(c => c.Loai == LoaiVach.Cua && (c.A == i || c.B == i)).OrderBy(c =>
            {
                int j = c.A == i ? c.B : c.A;
                return j >= 0 && BtLoiDi(n.Mb.Phong[j]) ? 0 : j >= 0 && TT_DrLoiRa(n.Mb, c, i) ? 1 : 2;
            }).ThenBy(c => c.La.Count == 0).ThenByDescending(c => Math.Round(c.Rong, 2)).FirstOrDefault();
        }

        /// Nhắc khi chưa chắc cửa c là cửa của phòng i ra lối đi: ô không thấy cánh, hoặc cửa chỉ dẫn sang phòng khác mà phòng có ranh giáp lối đi (cửa thật có khi nằm trong ô đọc thành kính).
        /// false = cửa ra lối đi nhiều phần ở chỗ khác: có ô kính, ô trống ra lối đi, hoặc phòng bên kia cũng chỉ đọc được đúng cửa này để ra mà phòng còn cửa khác.
        static bool CnNhacCua(BtNen n, int i, CuaMp c)
        {
            string ten = n.Mb.Phong[i].Ten, canh = BtNhacCanh(n, c); if (canh != "") n.Bao.Add(ten + ": " + canh);
            Func<CuaMp, int> ben = k => k.A == i ? k.B : k.A; int j = ben(c);
            if (j < 0 || BtLoiDi(n.Mb.Phong[j])) return true;
            bool giap = CnGiapLoiDi(n, i, false) >= CN_LOI_DI, vong = CnCuaPhong(n, j) == c && (giap || n.Mb.Cua.Exists(k => k != c && k.Loai == LoaiVach.Cua && (k.A == i || k.B == i)));
            if (!giap && !vong) return true;
            CuaMp o = !giap ? null : n.Mb.Cua.Where(k => k.Loai != LoaiVach.Cua && (k.A == i || k.B == i) && ben(k) >= 0 && BtLoiDi(n.Mb.Phong[ben(k)])).OrderByDescending(k => k.Rong).FirstOrDefault();
            n.Bao.Add(ten + (giap ? ": giáp lối đi mà không đọc được cửa nào ra đó" : ": không biết cửa nào ra lối đi") + ", chỉ thấy cửa " + n.O(c.X, c.Y) + " sang " + n.Mb.Phong[j].Ten
                + (o == null ? "" : "; " + (o.Loai == LoaiVach.Kinh ? "ô kính " : "ô trống ") + n.O(o.X, o.Y) + " ra lối đi cách đó " + SoVn.VietGon(BtToiCua(o, c.X, c.Y), 1) + " m, cửa thật có thể ở đấy") + ": soát lại chỗ đặt");
            return o == null && !vong;
        }

        const double CN_LOI_DI = 0.9; // m: bề rộng một lối đi

        /// Số m ranh phòng i có hành lang, sảnh ngay bên kia; thong: chỉ tính chỗ không thấy tường, kính, cửa nào ngăn.
        static double CnGiapLoiDi(BtNen n, int i, bool thong)
        {
            const double BUOC = 0.25; double ho = 0;
            foreach (double[] e in BtVien(n, i))
                for (double s = BUOC / 2, l = Math.Sqrt((e[2] - e[0]) * (e[2] - e[0]) + (e[3] - e[1]) * (e[3] - e[1])); s < l; s += BUOC)
                {
                    double[] q = BtTaiVien(n, i, (int)e[4], e[5] + s); double x = q[0] - 0.5 * q[2], y = q[1] - 0.5 * q[3]; int j = n.Mb.PhongTai(x, y);
                    if (j >= 0 && j != i && BtLoiDi(n.Mb.Phong[j]) && !(thong && n.Mb.Vach.BiChan(q[0] + 0.05 * q[2], q[1] + 0.05 * q[3], x, y))) ho += BUOC;
                }
            return ho;
        }

        /// Từ cửa c tới chân thiết bị ở (x, y) trong phòng i, m: đo trên ranh như lúc đặt.
        static double CnToi(BtNen n, CuaMp c, double x, double y, int i) { double[] q; n.Mb.Phong[i].ToiRanh(x, y, out q); return BtToiCua(c, q[0], q[1]); }

        /// Thiết bị có sẵn d ở cách noi (cửa, nút) xa m: quá sat_cua thì nhắc như lúc mới đặt. co: ký hiệu cùng loại, trừ phần điểm chèn lệch giữa hình.
        static BtDo CnNhacXa(BtDo d, double xa, BtCo co, string noi) { if (xa > BtSo("sat_cua") + CnLech(co)) d.Nhac = "có sẵn, " + noi + " " + SoVn.VietGon(xa, 2) + " m"; return d; }
        static double CnLech(BtCo co) { return Math.Abs(co.X0 + co.X1) / 2 + 0.01; }

        static void CnChuongPhong(GoiSpec g, BtNen n, string ma, bool moiPhong)
        {
            BtCo co = null;
            for (int i = 0; i < n.Mb.Phong.Count; i++)
            {
                PhongMp p = n.Mb.Phong[i];
                if (p.LyDoBo != "" || BtLoiDi(p) || BtLaThang(p) || !(moiPhong ? !BtKhopTen(p.Ten, "khong_chuong_ten") : BtCanChuong(p))) continue;
                CuaMp c = CnCuaPhong(n, i); if (c == null) { if (!moiPhong) n.Bao.Add(p.Ten + ": không đọc được cửa nên chưa đặt chuông trong phòng"); continue; }
                if (n.Dat.Exists(d => d.Phong == i && CnLaChuong(d.Ma))) continue; // phòng lớn đã có chuông đi cặp nút
                TbMp san = n.Mb.Tb.Find(t => t.Phong == i && CnLaChuong(t.Ma)); string lyDo = "trong " + p.Ten; CnNhacCua(n, i, c); co = co ?? BtLayCo(g, ma);
                if (san != null) { n.Them(BtGhi(CnNhacXa(BtTuTb(san), CnToi(n, c, san.X, san.Y, i), co, lyDo + " mà cách cửa"), lyDo, BtCanCu("chuong_phong_ten"))); continue; }
                List<BtDo> b = BtCanhCua(n, i, c, BtSo("chuong_phong_cach_cua"), 0, co);
                if (b == null) n.Bao.Add(p.Ten + ": cạnh cửa không còn chỗ tường cho chuông"); else n.Them(BtGhi(b[0], lyDo, BtCanCu("chuong_phong_ten")));
            }
        }

        /// Đèn báo phòng ngoài cửa phòng có đầu báo mà tủ không biết vị trí từng cái: đầu báo thường, kể cả sau module ZM. moi: người gọi đòi đèn cả cho phòng chỉ có đầu báo địa chỉ.
        static void CnDenPhong(BtNen n, BtCo co, List<Point3d[]> tia, bool moi)
        {
            int mien = 0; List<Tuple<PhongMp, CuaMp, int, List<TbMp>>> can = new List<Tuple<PhongMp, CuaMp, int, List<TbMp>>>(), giu = new List<Tuple<PhongMp, CuaMp, int, List<TbMp>>>(); // phòng, cửa, phía ngoài cửa, đầu báo; giu: phòng được miễn, chỉ để nhận đèn có sẵn ở cửa nó
            for (int i = 0; i < n.Mb.Phong.Count; i++)
            {
                PhongMp p = n.Mb.Phong[i]; List<TbMp> bao = n.Mb.Tb.FindAll(t => t.Phong == i && BtDauBao(t.Ma));
                if (bao.Count == 0 || BtLoiDi(p) || BtLaThang(p)) continue;
                CuaMp c = CnCuaPhong(n, i); int j = c == null ? -1 : c.A == i ? c.B : c.A;
                if (!moi) { bao.RemoveAll(t => CnDiaChi(t.Ma)); if (bao.Count == 0) { mien++; if (j >= 0) giu.Add(Tuple.Create(p, c, j, bao)); continue; } }
                if (!moi && (j < 0 || !BtLoiDi(n.Mb.Phong[j])) && CnGiapLoiDi(n, i, true) >= CN_LOI_DI) { n.Bao.Add(p.Ten + ": không đọc thấy tường, cửa ngăn với lối đi nên không đặt đèn báo phòng; thông thật thì từ lối đi nhìn thấy đèn trên đầu báo (TCVN 7568-14:2025 5.8.2.4.3 a), có vách và cửa thì vẽ thêm cửa rồi gọi lại"); continue; }
                if (j < 0) { n.Bao.Add(p.Ten + (c == null ? ": có đầu báo mà không đọc được cửa" : ": cửa mở thẳng ra ngoài nhà") + ", không đặt đèn báo phòng"); continue; }
                if (CnNhacCua(n, i, c)) can.Add(Tuple.Create(p, c, j, bao)); else n.Bao.Add(p.Ten + ": không chắc cửa ra lối đi nên không đặt đèn báo phòng, tự đặt bằng thao tác dat");
            }
            // Đèn có sẵn là của cửa gần nó nhất, mỗi phòng một đèn. Đo từ chân đèn trên ranh như lúc đặt, cộng phần điểm chèn lệch giữa ký hiệu
            double tim = BtSo("tim_cho_trong"); Dictionary<PhongMp, TbMp> san = new Dictionary<PhongMp, TbMp>();
            foreach (var x in can.Concat(giu).SelectMany(r => n.Mb.Tb.Where(t => t.Phong == r.Item3 && t.Ma.StartsWith("BC_CHI_THI", StringComparison.OrdinalIgnoreCase) && !t.Ma.Equals("BC_CHI_THI_NGOAI", StringComparison.OrdinalIgnoreCase)).Select(t => new { P = r.Item1, T = t, D = CnToi(n, r.Item2, t.X, t.Y, t.Phong) })).Where(x => x.D <= tim + CnLech(co)).OrderBy(x => x.D))
                if (!san.ContainsKey(x.P) && !san.ContainsValue(x.T)) san[x.P] = x.T;
            foreach (Tuple<PhongMp, CuaMp, int, List<TbMp>> r in can)
            {
                CuaMp c = r.Item2; string noi = "ngoài cửa " + r.Item1.Ten; TbMp co1;
                if (san.TryGetValue(r.Item1, out co1))
                {
                    n.Them(BtGhi(CnNhacXa(BtTuTb(co1), CnToi(n, c, co1.X, co1.Y, co1.Phong), co, noi + " mà cách cửa"), noi, BtCanCu("den_phong_cua"))); continue;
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
