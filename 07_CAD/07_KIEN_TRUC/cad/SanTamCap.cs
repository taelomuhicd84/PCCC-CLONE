// Người dùng chốt 30/11 22:05 (trường học khung 6, hoc_bao_chay): TAM CẤP ngoài nhà, SÂN TRONG giữa mặt bằng, THANG HỞ của hành lang bên + phòng gầm thang.
// Luật ở 07_CAD/01_TRI_THUC_VE/nhan_dang/cua_thang_khu.md (mục hành lang bên 23/11, tam cấp, sân trong) và phong_vung.md ("Phòng không vuông vức" (3) hốc).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using RX = System.Text.RegularExpressions;

namespace TKPCCC
{
    public partial class Lenh
    {
        /// Ký hiệu đường đi bậc thang: chấm tròn đặc (Dau) + nét thẳng + mũi tên (Mui) + ≥ 2 vạch bậc vuông góc cắt nét đi. Hop: 4 góc dải bậc.
        class BacTam { public Point2d Dau, Mui; public List<Point2d> Hop; public int SoBac; }

        /// Chấm tròn đặc nhỏ (đầu đường đi bậc): polyline 2 đỉnh có cung (bulge ±1) và bề rộng nét > 0 (donut, nửa donut). Ghi tâm
        /// vào n.Cham. shortcut: chấm vẽ hatch SOLID tròn chưa nhận; vòng tròn rỗng nhỏ không phải chấm đặc (bản vẽ thật có ~1000 vòng ≤ 0,1 m nằm trên nét: dựng phòng chậm 0,3–0,5 s).
        static void GomCham(NenVung n, Entity e)
        {
            if (n.Cham == null) return;
            double k = 0.002 / n.Tol; // m trên một đơn vị bản vẽ
            try
            {
                Polyline pl = e as Polyline;
                Point2d c;
                if (pl != null)
                {
                    if (pl.NumberOfVertices != 2) return;
                    Point2d a = pl.GetPoint2dAt(0), b = pl.GetPoint2dAt(1);
                    bool cung = Math.Abs(Math.Abs(pl.GetBulgeAt(0)) - 1) < 0.05 || Math.Abs(Math.Abs(pl.GetBulgeAt(1)) - 1) < 0.05;
                    bool day = pl.GetStartWidthAt(0) > 0 || pl.GetEndWidthAt(0) > 0 || pl.GetStartWidthAt(1) > 0;
                    if (!day) try { day = pl.ConstantWidth > 0; } catch (System.Exception) { } // DONUT: bề rộng chung (mã 43), không ghi theo đỉnh
                    double d = a.GetDistanceTo(b) * k;
                    if (!cung || !day || d < 0.01 || d > 0.3) return;
                    c = new Point2d((a.X + b.X) / 2, (a.Y + b.Y) / 2);
                }
                else return;
                if (!n.Cham.Any(q => q.GetDistanceTo(c) * k <= 0.05)) n.Cham.Add(c);
            }
            catch (System.Exception) { } // đối tượng không có hình học / hộp bao: bỏ
        }

        /// Ký hiệu đường đi bậc (người dùng 30/11 22:05: "có chấm tròn và mũi tên, tức là nó là tam cấp"): nét thẳng 0,3–4 m đi qua một chấm (cách ≤ 0,05 m),
        /// đầu kia là đỉnh mũi tên (≥ 2 nét 0,1–0,6 m chung đỉnh, lệch 20–70° so với nét đi, hai phía); ≥ 2 vạch bậc dài ≥ 0,5 m vuông góc nét đi, cắt nét đi
        /// trong đoạn chấm -> mũi, cách nhau 0,2–0,5 m. Dải bậc trùng hộp thang bộ (ThangBo) là vế thang trong nhà: bỏ qua (thang có luật riêng).
        static List<BacTam> DuongBac(List<Point2d[]> s, List<Point2d> cham, List<Point2d[]> thangBo, double m)
        {
            List<BacTam> kq = new List<BacTam>();
            if (cham.Count == 0) return kq;
            double e = 0.03 / m, r = 4.6 / m, cO = 5 / m;
            // Bản vẽ thật ~1000 vòng nhỏ, 60 nghìn nét: chấm vào lưới ô 5 m, duyệt nét một lượt tìm chấm có nét đi qua (0,3–4,5 m, cách ≤ 0,05 m);
            // chỉ chấm đó mới gom nét quanh (bán kính 4,6 m).
            Dictionary<long, List<int>> luoi = new Dictionary<long, List<int>>();
            Func<double, long> oX = x => (long)Math.Floor(x / cO);
            for (int ic = 0; ic < cham.Count; ic++)
            {
                long k = oX(cham[ic].X) * 1000003L + oX(cham[ic].Y);
                List<int> l;
                if (!luoi.TryGetValue(k, out l)) luoi[k] = l = new List<int>();
                l.Add(ic);
            }
            HashSet<int> coNet = new HashSet<int>();
            foreach (Point2d[] q in s)
            {
                double L = q[0].GetDistanceTo(q[1]) * m;
                if (L < 0.3 || L > 4.5) continue;
                double g5 = 0.05 / m;
                for (long i = oX(Math.Min(q[0].X, q[1].X) - g5); i <= oX(Math.Max(q[0].X, q[1].X) + g5); i++)
                    for (long j = oX(Math.Min(q[0].Y, q[1].Y) - g5); j <= oX(Math.Max(q[0].Y, q[1].Y) + g5); j++)
                    {
                        List<int> l;
                        if (luoi.TryGetValue(i * 1000003L + j, out l)) foreach (int ic in l) if (!coNet.Contains(ic) && CachDoan(q, cham[ic]) * m <= 0.05) coNet.Add(ic);
                    }
            }
            foreach (int ic in coNet.OrderBy(x => x))
            {
                Point2d c = cham[ic];
                List<Point2d[]> gan = s.Where(q => Math.Min(q[0].X, q[1].X) <= c.X + r && Math.Max(q[0].X, q[1].X) >= c.X - r
                    && Math.Min(q[0].Y, q[1].Y) <= c.Y + r && Math.Max(q[0].Y, q[1].Y) >= c.Y - r).ToList();
                foreach (Point2d[] q in gan)
                {
                    double L = q[0].GetDistanceTo(q[1]);
                    if (L * m < 0.3 || L * m > 4.5) continue;
                    if (CachDoan(q, c) * m > 0.05) continue;
                    // mũi tên ở đầu xa chấm hơn
                    Point2d mui = q[0].GetDistanceTo(c) >= q[1].GetDistanceTo(c) ? q[0] : q[1];
                    Vector2d u = mui - c;
                    if (u.Length * m < 0.3) continue;
                    u = u.GetNormal();
                    int trai = 0, phai = 0;
                    foreach (Point2d[] a in gan)
                    {
                        if (a == q) continue;
                        Point2d o = a[0].GetDistanceTo(mui) <= e ? a[1] : a[1].GetDistanceTo(mui) <= e ? a[0] : new Point2d(double.NaN, 0);
                        if (double.IsNaN(o.X)) continue;
                        Vector2d w = o - mui;
                        double La = w.Length * m;
                        if (La < 0.1 || La > 0.6) continue;
                        double cosA = -w.GetNormal().DotProduct(u), goc = Math.Acos(Math.Max(-1, Math.Min(1, cosA))) * 180 / Math.PI;
                        if (goc < 20 || goc > 70) continue;
                        if (u.X * w.Y - u.Y * w.X > 0) trai++; else phai++;
                    }
                    if (trai == 0 || phai == 0) continue;
                    // vạch bậc: vị trí dọc nét đi + khoảng cắt ngang (mặt tường đầu dải cũng vuông góc: chỉ lấy dãy liền cách 0,2–0,5 m dài nhất)
                    Vector2d v = u.GetPerpendicularVector();
                    double t0 = -0.15 / m, t1 = (mui - c).Length + 0.15 / m;
                    List<double[]> vt = new List<double[]>(); // {t, s nhỏ, s lớn}
                    foreach (Point2d[] a in gan)
                    {
                        Vector2d w = a[1] - a[0];
                        double La = w.Length;
                        if (La * m < 0.5 || Math.Abs(w.DotProduct(u)) > 0.03 * La) continue;
                        double ta = (a[0] - c).DotProduct(u), tb = (a[1] - c).DotProduct(u);
                        if (Math.Abs(ta - tb) * m > 0.02 || ta < t0 || ta > t1) continue;
                        double sa = (a[0] - c).DotProduct(v), sb = (a[1] - c).DotProduct(v);
                        if (Math.Min(sa, sb) > e || Math.Max(sa, sb) < -e) continue; // không cắt nét đi
                        double[] co = vt.FirstOrDefault(x => Math.Abs(x[0] - ta) * m <= 0.03);
                        if (co == null) vt.Add(new[] { ta, Math.Min(sa, sb), Math.Max(sa, sb) });
                        else { co[1] = Math.Min(co[1], Math.Min(sa, sb)); co[2] = Math.Max(co[2], Math.Max(sa, sb)); }
                    }
                    vt.Sort((x, y) => x[0].CompareTo(y[0]));
                    int bd = 0, dd = 0;
                    for (int i = 0, j = 0; i < vt.Count; i = j)
                    {
                        for (j = i + 1; j < vt.Count; j++) { double d = (vt[j][0] - vt[j - 1][0]) * m; if (d < 0.2 || d > 0.5) break; }
                        if (j - i > dd) { dd = j - i; bd = i; }
                    }
                    if (dd < 2) continue;
                    List<double[]> day = vt.GetRange(bd, dd);
                    double lo = day.Max(x => x[1]), hi = day.Min(x => x[2]);
                    if (hi - lo < 0.5 / m) continue;
                    double ta0 = day[0][0], ta1 = day[dd - 1][0];
                    List<Point2d> hop = new List<Point2d> { c + u * ta0 + v * lo, c + u * ta1 + v * lo, c + u * ta1 + v * hi, c + u * ta0 + v * hi };
                    Point2d tam = new Point2d(hop.Average(p => p.X), hop.Average(p => p.Y));
                    double nh = 0.1 / m;
                    if (thangBo.Any(h => tam.X >= h[0].X - nh && tam.X <= h[1].X + nh && tam.Y >= h[0].Y - nh && tam.Y <= h[1].Y + nh)) continue;
                    if (kq.Any(b => b.Dau.GetDistanceTo(c) * m <= 0.05)) continue;
                    kq.Add(new BacTam { Dau = c, Mui = mui, Hop = hop, SoBac = dd });
                }
            }
            return kq;
        }

        /// Tam cấp NGOÀI nhà: chấm (đầu thấp của đường đi bậc) không nằm trong phòng nào (người dùng 30/11: "tam cấp là do bậc thang này nó nằm ngoài nhà").
        /// Mặt riêng chứa dải bậc (Rai.cs tamCapV) còn phải HỞ ra ngoài: CanhAo ≥ 0,9 m (review 01/12: tiền sảnh kín có bậc + chấm không phải tam cấp).
        static List<BacTam> TamCapNgoai(List<BacTam> bac, List<List<Point2d>> phong)
        {
            return bac.Where(b => !phong.Any(f => TrongDaGiac(f, b.Dau))).ToList();
        }

        /// Duyệt viền mặt f (xoay CCW) theo điểm mẫu cách ~buoc (m): lam(q, ra, L) với q điểm mẫu, ra pháp tuyến đơn vị hướng ra ngoài f, L độ dài mẫu (đơn vị bản vẽ).
        static void MauVien(List<Point2d> f, double buoc, double m, Action<Point2d, Vector2d, double> lam)
        {
            List<Point2d> v = new List<Point2d>(f);
            if (DienTichDaGiac(v) < 0) v.Reverse();
            double b = buoc / m;
            for (int i = 0; i < v.Count; i++)
            {
                Point2d a = v[i], c = v[(i + 1) % v.Count];
                double L = a.GetDistanceTo(c);
                if (L <= 1e-9) continue;
                Vector2d ra = new Vector2d(c.Y - a.Y, a.X - c.X) / L;
                int so = Math.Max(1, (int)Math.Round(L / b));
                for (int j = 0; j < so; j++) lam(a + (c - a) * ((j + 0.5) / so), ra, L / so);
            }
        }

        /// Nét tường (them.Doan) giao hộp bao của f nới nh (đơn vị bản vẽ): lọc trước khi dò từng điểm mẫu.
        static List<Point2d[]> DoanQuanh(List<Point2d> f, List<Point2d[]> doan, double nh)
        {
            double x0 = f.Min(p => p.X) - nh, y0 = f.Min(p => p.Y) - nh, x1 = f.Max(p => p.X) + nh, y1 = f.Max(p => p.Y) + nh;
            return doan.Where(q => Math.Max(q[0].X, q[1].X) >= x0 && Math.Min(q[0].X, q[1].X) <= x1 && Math.Max(q[0].Y, q[1].Y) >= y0 && Math.Min(q[0].Y, q[1].Y) <= y1).ToList();
        }

        static List<Point2d[]> DoanQuanh(List<Point2d> f, LuoiDoan luoi, List<Point2d[]> doan, double nh)
        {
            return DoanQuanh(f, luoi.Tim(f.Min(p => p.X) - nh, f.Min(p => p.Y) - nh, f.Max(p => p.X) + nh, f.Max(p => p.Y) + nh).Select(i => doan[i]).ToList(), nh);
        }

        /// Review 01/12 (GIAN PHÒNG: ranh phòng là tường / vách / cửa): độ dài (m) phần viền f là CẠNH ẢO — không nằm trên nét tường (them.Doan; khối cứng: CanhKhoi; ≤ 0,03 m),
        /// không trong hộp ký hiệu cửa (nới 0,15 m) — mà dat(q, o) đúng (q điểm mẫu 0,1 m trên viền, o = q dịch ra ngoài f 0,6 m).
        /// Dùng cho: thang HỞ ra hành lang bên (ThangHo), tam cấp hở ra ngoài nhà (Rai.cs tamCapV).
        static double CanhAo(List<Point2d> f, NhanThem them, double m, Func<Point2d, Point2d, bool> dat)
        {
            List<Point2d[]> tuong = DoanQuanh(f, nenKhoiRai != null ? CanhKhoi(nenKhoiRai, false) : them.Doan, 0.7 / m), cua = DoanQuanh(f, them.Cua, 0.7 / m);
            double e = 0.03 / m, nc = 0.15 / m, ra6 = 0.6 / m, kq = 0;
            MauVien(f, 0.1, m, (q, ra, L) =>
            {
                if (tuong.Any(s => CachDoan(s, q) <= e)) return;
                if (cua.Any(h => q.X >= Math.Min(h[0].X, h[1].X) - nc && q.X <= Math.Max(h[0].X, h[1].X) + nc && q.Y >= Math.Min(h[0].Y, h[1].Y) - nc && q.Y <= Math.Max(h[0].Y, h[1].Y) + nc)) return;
                if (dat(q, q + ra * ra6)) kq += L;
            });
            return kq * m;
        }

        const string SOAT_HL_BEN = " cạnh hành lang bên, lô gia: ở ngoài trời thì xoá vùng";

        /// Sửa vòng 1 (soát 01/12 S8, S9, S10, C5; luật 23/11 "phần nở rộng của chính hành lang đó cũng bỏ" + NGUYÊN TẮC GIAN PHÒNG 01/12): mặt còn lại
        /// không chữ tên (TenPhong, TenChu), không chứa hộp thang bộ (luật thang riêng), ≤ 250 m² (trần ứng viên hành lang bên), nối với hành lang bên đã
        /// bỏ qua CẠNH ẢO ≥ 0,9 m (không tường / vách, không hộp cửa: CanhAo; 0,9 m = bề rộng một lối đi) là CÙNG KHOẢNG với hành lang bên: bỏ theo.
        /// Chỉ bỏ mặt HẸP như hành lang (rộng TB 2A/P ≤ 3,2 m: trần bề rộng ứng viên hành lang bên 3 m + sai số nét) nằm TRÊN ĐƯỜNG hành lang: thông với
        /// hành lang bên ở ≥ 2 PHÍA (hướng ra của cạnh ảo lệch > 30°; ô góc nối hai dải: khung 6 4,9 / 4,84 / 4,1; ô giữa hai cột trước tam cấp 33,62
        /// rộng TB 2,73), hoặc chính nó là dải (dài ≥ 4 lần rộng: dải 73,6 nối tiếp qua dải dầm 0,42 m). Mặt rộng hơn là SẢNH / khoảng có tường bao GIỮ
        /// vùng dù thông hai phía (khung 6 T1 sảnh 51,35 rộng TB 3,57 mở 7,4 m hai đầu; 77,14 góc tây nam sân rộng TB 3,77, phần dưới tường 3 phía có
        /// cửa lớp: luật 26/11 (1) sảnh thông hành lang là vùng riêng + C5 chờ người dùng chốt). Hốc chỉ thông MỘT phía GIỮ. Cửa phòng mở vào không
        /// giữ mặt hẹp (hành lang bên cũng có). Lặp tới khi không thêm.
        static List<List<Point2d>> NoHanhLangBen(List<List<Point2d>> vung, List<List<Point2d>> hlBen, List<List<Point2d>> phong, List<Point2d[]> lanCan, NhanThem them, double m, List<string> soat)
        {
            List<List<Point2d>> bo = new List<List<Point2d>>(), nguon = new List<List<Point2d>>(hlBen), nghi = new List<List<Point2d>>();
            for (bool doi = true; doi; )
            {
                doi = false;
                foreach (List<Point2d> f in vung)
                {
                    double a = Math.Abs(DienTichDaGiac(f)) * m * m;
                    if (nguon.Contains(f) || a > 250) continue;
                    if (them.TenPhong.Any(p => TrongDaGiac(f, p)) || them.TenChu.Any(p => TrongDaGiac(f, p))) continue;
                    if (them.ThangBo.Any(h => TrongDaGiac(f, new Point2d((h[0].X + h[1].X) / 2, (h[0].Y + h[1].Y) / 2)))) continue;
                    double p0 = 0;
                    for (int i = 0; i < f.Count; i++) p0 += f[i].GetDistanceTo(f[(i + 1) % f.Count]) * m;
                    if (p0 <= 0 || 2 * a / p0 > 3.2) continue;
                    bool dai = TiLeDai(f) >= 4;
                    // Điểm thử 0,6 m và 1,2 m ngoài cạnh: giữa hai mặt hành lang hay có dải dầm 0,4–0,6 m (khe khép hai bên dầm). Đếm theo HƯỚNG ra của cạnh
                    // (mỗi mẫu 0,1 m): hai mặt chồng nhau cùng một phía không thành "hai phía".
                    double nh = 1.5 / m, x0 = f.Min(p => p.X) - nh, y0 = f.Min(p => p.Y) - nh, x1 = f.Max(p => p.X) + nh, y1 = f.Max(p => p.Y) + nh;
                    List<List<Point2d>> gan = nguon.Where(g => g.Max(p => p.X) >= x0 && g.Min(p => p.X) <= x1 && g.Max(p => p.Y) >= y0 && g.Min(p => p.Y) <= y1).ToList();
                    if (gan.Count == 0) continue;
                    List<Vector2d> huong = new List<Vector2d>(); List<int> soMau = new List<int>();
                    CanhAo(f, them, m, (q, o) =>
                    {
                        if (!gan.Any(g => TrongDaGiac(g, o) || TrongDaGiac(g, q + (o - q) * 2))) return false;
                        Vector2d r = (o - q).GetNormal();
                        int k = huong.FindIndex(h => h.DotProduct(r) >= 0.87);
                        if (k < 0) { huong.Add(r); soMau.Add(1); } else soMau[k]++;
                        return true;
                    });
                    int ke = soMau.Count(n => n * 0.1 >= 0.9);
                    if (ke == 0 || (ke < 2 && !dai)) continue;
                    if (dai)
                    {
                        // 27/12: hành lang trong nhà cũng là dải dài và cũng thông với lô gia, ban công đã bỏ. Chỉ là phần nối của hành lang bên khi mép dọc có lan can, hoặc nhìn ra ngoài và nối ở
                        // đầu dải (lô gia mở vào cạnh dài thì không). Hai mép dọc đều là phòng: giữ, không cần soát; còn lại không chắc: ghi can_soat.
                        // Đo hai lần: d kể cả mặt đã bỏ (phòng nông bị coi nhầm là hành lang bên vẫn chắn ngoài trời, xét bỏ thì phải chắc), chac chỉ kể phòng còn lại (im lặng cũng phải chắc).
                        MepDai d = KhungDai(f), chac = KhungDai(f);
                        DoMepDai(d, f, phong, lanCan, m);
                        DoMepDai(chac, f, phong.Except(nguon).ToList(), lanCan, m);
                        if (!d.CoLanCan(0) && !d.CoLanCan(1))
                        {
                            bool dau = ke >= 2 || huong.Where((h, i) => soMau[i] * 0.1 >= 0.9).Any(h => Math.Abs(h.DotProduct(d.U)) >= 0.87);
                            if (!dau || !d.NhinRa(0) && !d.NhinRa(1))
                            {
                                if ((ke >= 2 || chac.Trong.Min() < 0.6 * (d.U1 - d.U0)) && !nghi.Contains(f)) nghi.Add(f);
                                continue;
                            }
                            soat.Add(ChoSoat(f, m) + " bỏ theo hành lang bên: là hành lang trong nhà thì bấm vùng");
                        }
                    }
                    bo.Add(f); nguon.Add(f); doi = true;
                }
            }
            soat.AddRange(nghi.Except(bo).Select(f => ChoSoat(f, m) + SOAT_HL_BEN));
            return bo;
        }

        /// Bỏ vùng NGOÀI NHÀ (24/12, đối chiếu bản vẽ đã thẩm duyệt): hiên trước bậc tam cấp (luật L7a), mái che, mái đua áp mặt ngoài tường, ban công và lô gia (LaLoGia). Chỉ xét mặt ≤ 30 m² không tên phòng.
        /// Gọi sau khi khoét ô X: hiên Hoàng Văn Thụ dính sân có dấu X thành một mặt. mat: các mặt đã dựng, để biết bên kia tường có phòng (cả phòng không vùng như WC). oTrong: ô X lớn không có thang đã bỏ.
        static List<List<Point2d>> BoNgoaiNha(List<List<Point2d>> vung, List<List<Point2d>> mat, NhanThem them, List<List<Point2d>> oTrong, double m, TuyChonRai tuy, List<string> soat)
        {
            GhiDong ed = tuy.Ed;
            bool dac;
            List<List<Point2d>> phong = PhongThat(mat, m), hien = new List<List<Point2d>>(), mai = new List<List<Point2d>>(), lo = new List<List<Point2d>>();
            // Tầng nhiều phòng (Tân Hoàng Anh tầng 2: 621 vùng, 8.624 mặt): điểm trong và hộp bao của mỗi mặt tính một lần, nét tra theo lưới; mặt cách hộp f quá 1 m không giáp f.
            List<Point2d[]> nen = them.Doan.Concat(them.NetPhu).ToList();
            LuoiDoan luoi = new LuoiDoan(nen, 2 / m);
            var ke = vung.Concat(phong).Select(g => new { G = g, Tam = DiemTrongMat(g), X0 = g.Min(p => p.X), Y0 = g.Min(p => p.Y), X1 = g.Max(p => p.X), Y1 = g.Max(p => p.Y) }).ToList();
            Func<List<Point2d>, Point2d, Func<List<Point2d>, Point2d, bool>, List<List<Point2d>>> quanh = (f, tam, nhan) =>
            {
                double x0 = f.Min(p => p.X) - 1 / m, y0 = f.Min(p => p.Y) - 1 / m, x1 = f.Max(p => p.X) + 1 / m, y1 = f.Max(p => p.Y) + 1 / m;
                return ke.Where(k => k.X1 >= x0 && k.X0 <= x1 && k.Y1 >= y0 && k.Y0 <= y1 && k.G != f && !TrongDaGiac(k.G, tam) && !TrongDaGiac(f, k.Tam) && nhan(k.G, k.Tam)).Select(k => k.G).ToList();
            };
            foreach (List<Point2d> f in vung)
            {
                bool lon = Math.Abs(DienTichDaGiac(f)) * m * m > 30; // sân thượng, mái lớn: chỉ nhắc, không bỏ
                if (them.TenPhong.Any(p => TrongDaGiac(f, p)) || them.TenHop.Any(h => them.TenThuoc(h.Key, f))) continue;
                KiemEsc();
                List<List<Point2d>> khac = quanh(f, DiemTrongMat(f), (g, c) => true);
                List<Point2d[]> net = DoanQuanh(f, luoi, nen, 5 / m);
                if (!lon && LaHienTamCap(f, vung, khac, net, them, m)) hien.Add(f);
                else if (!lon && LaMaiChe(f, khac, net, them, m, out dac)) mai.Add(f);
                else
                {
                    int lg = LaLoGia(f, khac, net, them, oTrong, m);
                    if (lg == 2 && !lon) lo.Add(f);
                    else if (lg > 0) soat.Add(Math.Round(Math.Abs(DienTichDaGiac(f)) * m * m, 1).ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(DiemTrongMat(f)) + " nghi là ban công, lô gia ngoài nhà: vẫn giữ vùng");
                }
            }
            // nhà mà mái che áp vào không được là một mặt cũng đang bị xét bỏ (hai phòng cạnh nhau coi lẫn nhau là "nhà"), cũng không phải khoảng trống giữa hai khối nhà
            // (viền quá nửa là cầu khép, không nét, không cửa)
            List<List<Point2d>> xet = mai.ToList();
            mai = mai.Where(f =>
            {
                bool hai;
                if (!LaMaiChe(f, quanh(f, DiemTrongMat(f), (g, c) => !xet.Any(x => TrongDaGiac(x, c)) && 2 * CanhAo(g, them, m, (q, o) => true) <= g.Select((p, i) => p.GetDistanceTo(g[(i + 1) % g.Count])).Sum() * m),
                    DoanQuanh(f, luoi, nen, 5 / m), them, m, out hai)) return false;
                // phần lớn các phía ngoài có hai lớp nét, có thể là tường thật (bếp sau, nhà xe, ki-ốt đầu hồi): vẫn bỏ, nhưng báo để người dùng xem
                if (hai) soat.Add(Math.Round(Math.Abs(DienTichDaGiac(f)) * m * m, 1).ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(DiemTrongMat(f)) + " coi là mái che ngoài nhà nên bỏ");
                return true;
            }).ToList();
            Action<List<List<Point2d>>, string> ghi = (ds, vi) =>
            {
                if (ds.Count > 0) ed.WriteMessage("\n[TKPCCC] bo_ngoai_nha=" + ds.Count + " m2=" + string.Join(",", ds.Select(f => Math.Round(Math.Abs(DienTichDaGiac(f)) * m * m, 1).ToString(CultureInfo.InvariantCulture)))
                    + TaiMat(ds) + " (" + vi + ": không vùng; cần rải thì bấm điểm trong ô đó).");
                GhiBo(tuy, ds, "ngoài nhà: " + vi.Split(',', ':')[0]);
            };
            ghi(hien, "hiên trước bậc tam cấp, cả một phía là bậc dẫn lên nhà");
            ghi(mai, "mái che, mái đua áp mặt ngoài tường: chỉ một phía giáp nhà, không cửa, không ô mở, không tên phòng");
            ghi(lo, "ban công, lô gia: phía ngoài chỉ có lan can / tường thấp hoặc ô trống dấu X, cửa sổ / vách kính của nhà nhìn ra");
            return vung.Where(f => !hien.Contains(f) && !mai.Contains(f) && !lo.Contains(f)).ToList();
        }

        /// Hiên: một cạnh ≥ 1 m không cửa mà ngay bên kia là ≥ 4 nét bậc song song cách đều 0,2–0,4 m, mỗi nét phủ ≥ 0,7 bề ngang mặt, sau bậc cuối là một vùng khác (sảnh trong nhà).
        /// Cầu thang trong nhà không khớp: vế nằm trong hộp thang bộ, sau bậc cuối là tường / chiếu nghỉ; sảnh trong nhà còn giáp phòng khác (≥ 0,9 m viền).
        /// Giữ vùng: mặt có chữ SẢNH; mặt sâu quá 1,8 m (tính từ bậc) mà phía ngoài là tường hoặc khung cửa, hay có chữ tên: phòng thật của nhà lệch tầng, không phải chiếu trước bậc.
        /// Chiếu hẹp thì không xét chữ tên: hiên Hoàng Văn Thụ 1,53 m có chữ ký hiệu của cửa ra đường nằm trong mặt.
        static bool LaHienTamCap(List<Point2d> f, List<List<Point2d>> vung, List<List<Point2d>> khac, List<Point2d[]> net, NhanThem them, double m)
        {
            if (them.Sanh.Any(p => TrongDaGiac(f, p))) return false;
            List<Point2d> v = new List<Point2d>(f);
            if (DienTichDaGiac(v) < 0) v.Reverse();
            double nc = 0.15 / m;
            for (int i = 0; i < v.Count; i++)
            {
                Point2d a = v[i];
                double L = a.GetDistanceTo(v[(i + 1) % v.Count]);
                if (L * m < 1) continue;
                Vector2d u = (v[(i + 1) % v.Count] - a) / L, ra = new Vector2d(u.Y, -u.X);
                double s0 = v.Min(p => (p - a).DotProduct(u)), s1 = v.Max(p => (p - a).DotProduct(u));
                List<double> t = new List<double>(); // khoảng cách (m) từ cạnh ra từng nét bậc
                foreach (double x in net.Where(q => Math.Abs((q[1] - q[0]).DotProduct(ra)) * m <= 0.01
                        && Math.Min(s1, Math.Max((q[0] - a).DotProduct(u), (q[1] - a).DotProduct(u))) - Math.Max(s0, Math.Min((q[0] - a).DotProduct(u), (q[1] - a).DotProduct(u))) >= 0.7 * (s1 - s0))
                    .Select(q => (q[0] - a).DotProduct(ra) * m).Where(x => x >= -0.05 && x <= 4).OrderBy(x => x))
                    if (t.Count == 0 || x - t[t.Count - 1] > 0.03) t.Add(x);
                if (t.Count < 4 || t[0] > 0.4) continue;
                double buoc = t[1] - t[0];
                int n = 1;
                while (n < t.Count && buoc >= 0.2 && buoc <= 0.4 && Math.Abs(t[n] - t[n - 1] - buoc) <= 0.03) n++;
                if (n < 4) continue;
                Func<double, double, Point2d> diem = (s, r) => a + u * s + ra * (r / m);
                Point2d giua = diem((s0 + s1) / 2, (t[0] + t[n - 1]) / 2);
                if (them.ThangBo.Any(h => giua.X >= h[0].X && giua.X <= h[1].X && giua.Y >= h[0].Y && giua.Y <= h[1].Y)) continue;
                if (them.Cua.Any(h => Enumerable.Range(0, 20).Select(j => a + u * (L * (j + 0.5) / 20)).Any(q => q.X >= Math.Min(h[0].X, h[1].X) - nc && q.X <= Math.Max(h[0].X, h[1].X) + nc
                    && q.Y >= Math.Min(h[0].Y, h[1].Y) - nc && q.Y <= Math.Max(h[0].Y, h[1].Y) + nc))) continue;
                List<Point2d> sau = Enumerable.Range(0, 20).Select(j => diem(s0 + (s1 - s0) * (j + 0.5) / 20, t[n - 1] + 0.3)).ToList();
                if (!vung.Any(g => g != f && sau.Count(p => TrongDaGiac(g, p)) >= 10)) continue;
                double giap = 0;
                MauVien(f, 0.1, m, (q, r, l) => { if (r.DotProduct(ra) < 0.9 && khac.Any(g => TrongDaGiac(g, q + r * (0.35 / m)) || TrongDaGiac(g, q + r * (0.6 / m)))) giap += l * m; });
                if (giap >= 0.9) continue;
                if (v.Max(p => (a - p).DotProduct(ra)) * m <= 1.8) return true;
                double tuong = 0, ngoai = 0;
                MauVien(f, 0.1, m, (q, r, l) => { if (r.DotProduct(ra) < -0.87) { ngoai += l; if (LopNet(net, q, r, m) >= 2) tuong += l; } });
                if (tuong < 0.5 * ngoai && !them.TenChu.Any(p => TrongDaGiac(f, p))) return true;
            }
            return false;
        }

        const double O_X_LON_M2 = 60; // ô dấu X từ cỡ này là gian phòng: xét có mái, bỏ thì ghi dấu soát; nhỏ hơn thường là giếng trời, hộp gen, ô thang

        /// Người dùng 27/12 "Có rải": gian xưởng 425 m² có dấu X, phía trên là mái (hồ sơ duyệt đặt 16 đầu báo; căn góc chung cư 104 m²: 3 đầu). Dấu X của sân, giếng trời vẽ y như vậy nên phân theo thứ bao quanh ô,
        /// đo dọc viền f: ô có mái là gian trong nhà, bốn phía kín, có tường ngoài nhà. "" = có mái; khác "" = lý do chưa chắc có mái.
        /// - Viền kín: phần trống, một nét, lan can ≤ 15 %, cộng vách mỏng dưới 80 mm ≤ 25 % (sảnh nhìn xuống qua lan can thì chưa chắc phía trên là mái hay còn tầng).
        /// - Tường ngoài nhà (bên kia 3 m không phòng, không tường; hè, rãnh, lam vẽ nét mảnh thì kệ) từ 1/5 chu vi: sân trong, lỗ sàn giữa nhà bốn bề là phòng. Phòng xét mọi mặt đã dựng, kể cả ngoài khung quét.
        ///   Phía có tường chạy ra xa hơn 3 m mà không có mặt kín (dãy phòng hở mặt xa): chưa rõ, không tính là ngoài nhà.
        /// - Phòng quanh ô không lấy sáng từ ô: cửa sổ nhìn vào ô chiếm 1/4 phần giáp phòng, hoặc có ở hai phía nhà, là sân, giếng trời. Cửa sổ ba nét đều, vẽ đè lên tường: GiapMo.
        /// - Tường ngoài phải là tường nhà chứ không phải tường rào, tường chắn mái: có cửa sổ ra ngoài (cửa cuốn, cổng không phải; tường đặc còn nhiều hơn cửa sổ), hoặc ô kẹp giữa phòng ở hai phía đối nhau, không cửa sổ nào nhìn vào ô (hành lang quanh sân, dài từ 5 lần rộng, không phải phòng; văn phòng trong xưởng trên 300 m² có cửa sổ trên vách ngăn 100 mm thì được).
        /// shortcut: gian một phía giáp nhà mà ba tường ngoài không cửa sổ vẽ y hệt sân sau có tường rào: không vùng, có dấu soát để người xem bấm.
        static string ChuaRoMai(List<Point2d> f, List<List<Point2d>> mat, NhanThem them, NenKhoi n, double m)
        {
            string chu = them.ChuTho.Where(c => TrongDaGiac(f, c.Key) && LaChuHoTroi(c.Value)).Select(c => c.Value).FirstOrDefault();
            if (chu != null) return "có chữ " + RX.Regex.Replace(chu, @"\s+", " ").Trim();
            // lọc quanh ô một lần rồi mới đo từng điểm mẫu
            double x0 = f.Min(p => p.X), y0 = f.Min(p => p.Y), x1 = f.Max(p => p.X), y1 = f.Max(p => p.Y);
            Func<List<Point2d>, bool> gan = g => g.Max(p => p.X) >= x0 - 1 / m && g.Min(p => p.X) <= x1 + 1 / m && g.Max(p => p.Y) >= y0 - 1 / m && g.Min(p => p.Y) <= y1 + 1 / m;
            List<Point2d[]> net = DoanQuanh(f, them.Doan.Concat(them.NetPhu).ToList(), 5 / m), het = net.Concat(DoanQuanh(f, them.NetLopBo, 5 / m)).ToList(), lan = DoanQuanh(f, them.LanCan.Concat(them.LanCanHinh).ToList(), 1 / m);
            List<Point2d[]> canh = new List<Point2d[]>(), netMo = n == null ? het : DoanQuanh(f, n.Net, 5 / m);
            if (n != null) foreach (KhoiRan k in n.KhoiO(x0 - 5 / m, y0 - 5 / m, x1 + 5 / m, y1 + 5 / m).Where(k => !k.Mong)) foreach (List<Point2d> vk in k.Vong) ThemCanh(canh, vk);
            int soNet = netMo.Count;
            netMo = netMo.Concat(canh).ToList();
            LuoiDoan luoiMo = new LuoiDoan(netMo, 1 / m);
            List<Point2d[]> cua = them.Cua.Where(h => CuaCham(f, h, 0.3 / m)).ToList();
            Point2d tf = DiemTrongMat(f);
            double dtF = Math.Abs(DienTichDaGiac(f)) * m * m;
            if (n != null && n.Mat.Any(g => NuaTrong(g, f) && Math.Abs(DienTichDaGiac(g)) * m * m >= 0.3 * dtF && Math.Abs(DienTichDaGiac(g)) * m * m < 0.7 * dtF)) return "dấu X phủ nhiều phòng"; // vách chia ô thành hai gian
            List<List<Point2d>> khac = (n == null ? mat : n.Mat).Where(g => gan(g) && PhongThat(new List<List<Point2d>> { g }, m).Count > 0 && !TrongDaGiac(g, tf) && !TrongDaGiac(f, DiemTrongMat(g))).ToList();
            List<List<Point2d>> dai5 = khac.Where(g => { double p = Enumerable.Range(0, g.Count).Sum(i => g[i].GetDistanceTo(g[(i + 1) % g.Count])); return Math.Abs(DienTichDaGiac(g)) < p * p * 5 / 144; }).ToList(); // chữ nhật cùng diện tích, chu vi dài từ 5 lần rộng
            List<List<Point2d>> kinh = n == null ? khac : n.Cau.Where(c => gan(c) && c.Any(p => TrongDaGiac(f, p) || CachVien(f, p) <= 1 / m) && (n.Kinh.Contains(c) || LaCuaSo(n, c))).ToList();
            List<Vector2d> huong = new List<Vector2d>();
            List<double[]> mau = new List<double[]>(); // {dài, hở, vách mỏng, tường ngoài, cửa sổ ngoài, giáp phòng, cửa sổ nhìn vào ô, tường chạy ra xa, giáp phòng không phải hành lang, cửa sổ nhìn vào ô trừ cửa sổ trên vách ngăn 100 mm của gian xưởng trên 300 m²}
            MauVien(f, 0.25, m, (q, ra, l) =>
            {
                l *= m;
                Func<List<Point2d[]>, double, double, List<double>> cat = (ds, a, b) => ds.Where(s => CatNhau(q + ra * (a / m), q + ra * (b / m), s)).Select(s => (s[0] - q).DotProduct(ra) * m).OrderBy(d => d).ToList();
                // dải tường: các nét cách nhau dưới 0,4 m, dò từ trong ra vì viền mặt có khi nằm ở nét xa của khung cửa sổ
                List<double> d0 = cat(het, -0.3, 0.6);
                d0 = d0.Where((d, i) => i == 0 || d - d0[i - 1] > 0.02).ToList();
                int het0 = Enumerable.Range(1, Math.Max(0, d0.Count - 1)).FirstOrDefault(i => d0[i] - d0[i - 1] > 0.4);
                if (het0 > 0) d0 = d0.Take(het0).ToList();
                double xa = d0.Count == 0 ? 0 : d0[d0.Count - 1], day = d0.Count == 0 ? 0 : xa - d0[0];
                List<Point2d> buoc = Enumerable.Range(-10, 31).Select(i => q + ra * (0.03 * i / m)).ToList();
                bool khoi = false, mong = false, so = d0.Count >= 3 && d0.Where((d, i) => i > 0 && d - d0[i - 1] < 0.08).Any();
                if (n != null)
                {
                    foreach (Point2d p in buoc) foreach (KhoiRan k in n.KhoiO(p).Where(k => k.Chua(p))) { if (k.Mong) mong = true; else khoi = true; }
                    so = so && !khoi || buoc.Any(p => kinh.Any(c => TrongDaGiac(c, p))); // nét lớp trát, cột trong tường đặc cũng ra ba nét sát nhau
                }
                List<Point2d> ben = Enumerable.Range(1, 5).Select(i => khac.FirstOrDefault(g => TrongDaGiac(g, q + ra * ((xa + 0.15 * i) / m)))).FirstOrDefault(g => g != null);
                bool phong = ben != null;
                double rong = day; // bề dày theo nét, chưa nới tới mặt phòng bên kia
                // như sân trong: cửa sổ ba nét đều (0/100/200), cửa sổ vẽ đè lên tường liền thì khối cứng thấy là tường đặc
                bool cuaSo = d0.Count >= 3 && new[] { ben, new List<Point2d>() }.Any(g => g != null && GiapMo(g, new List<KeyValuePair<Point2d, Vector2d>> { new KeyValuePair<Point2d, Vector2d>(q + ra * (Math.Max(-0.3, Math.Min(0, d0[0])) / m), ra / m) }, netMo, soNet, luoiMo, m) == 0); // mặt phòng bên kia có khi lấn vào khung cửa sổ tới nét kính: đo lại không trừ nó
                so = so || cuaSo;
                if (d0.Count > 0 && phong) day = Math.Max(day, Enumerable.Range(1, 40).Select(i => d0[0] + 0.02 * i).FirstOrDefault(z => khac.Any(g => TrongDaGiac(g, q + ra * (z / m)))) - d0[0]); // cách cũ dựng tường chung bằng một nét: bề dày là khoảng cách tới mặt phòng bên kia
                bool cuaRa = cuaSo || so && day >= 0.15; // khung dày bằng tường nhà; cửa cuốn, cổng vẽ nép một bên tường thì mỏng hơn
                // lan can hai nét cách tới 100 mm khối cứng thấy là tường: theo nét lan can đã nhận, hoặc vách hai nét không ô mở ngăn với dải hành lang
                bool laLan = (!khoi || rong <= 0.101) && cat(lan, -0.1, 0.3).Count > 0 || !so && d0.Count == 2 && rong <= 0.101 && dai5.Contains(ben), coCua = cua.Any(h => buoc.Any(p => p.X >= h[0].X && p.X <= h[1].X && p.Y >= h[0].Y && p.Y <= h[1].Y));
                bool dac = !laLan && (khoi || so || day >= 0.08 || coCua), vach = !dac && !laLan && (mong || day > 0);
                bool ngoai = !phong && cat(n == null ? net : canh, xa + 0.25, 3).Count == 0, raXa = !phong && n != null && n.KhoiO(q + ra * ((xa + 3) / m)).Any(k => !k.Mong && k.Chua(q + ra * ((xa + 3) / m)));
                huong.Add(ra);
                mau.Add(new[] { l, dac || vach ? 0 : l, vach ? l : 0, ngoai && dac && !cuaRa ? l : 0, ngoai && dac && cuaRa ? l : 0, phong ? l : 0, phong && so ? l : 0, raXa ? l : 0, phong && !dai5.Contains(ben) ? l : 0, phong && so && (rong > 0.101 || dtF <= 300) ? l : 0 });
            });
            // một phía = các mẫu lệch hướng ≤ 30°, nhà vẽ xoay cũng vậy
            Func<int, int, double> phia = (i, k) => Enumerable.Range(0, mau.Count).Where(j => huong[j].DotProduct(huong[i]) >= 0.87).Sum(j => mau[j][k]);
            foreach (int i in Enumerable.Range(0, mau.Count).Where(i => phia(i, 7) > 0).ToList()) mau[i][3] = mau[i][4] = 0;
            Func<int, double> tong = k => mau.Sum(x => x[k]);
            double P = tong(0);
            List<int> giap = Enumerable.Range(0, mau.Count).Where(i => phia(i, 5) >= 0.5 * phia(i, 0)).ToList(), kep = giap.Where(i => phia(i, 8) >= 0.5 * phia(i, 0)).ToList(), nhin = giap.Where(i => phia(i, 6) >= 0.15 * phia(i, 0)).ToList();
            Func<double, string> pt = x => Math.Round(100 * x / P).ToString(CultureInfo.InvariantCulture) + "%";
            string so0 = " (hở " + pt(tong(1)) + " vách mỏng " + pt(tong(2)) + " tường ngoài " + pt(tong(3)) + " cửa sổ ngoài " + pt(tong(4)) + " giáp phòng " + pt(tong(5)) + " cửa sổ vào ô " + pt(tong(6)) + ")";
            if (tong(1) > 0.15 * P || tong(1) + tong(2) > 0.25 * P) return "viền chưa kín" + so0;
            if (tong(3) + tong(4) < 0.2 * P) return "ít tường ngoài nhà" + so0;
            if (tong(6) >= 0.25 * tong(5) && tong(6) >= 0.6 || nhin.Any(i => nhin.Any(j => huong[i].DotProduct(huong[j]) < 0.87))) return "phòng quanh ô có cửa sổ nhìn vào" + so0;
            if (!(tong(4) >= 1 && tong(3) >= tong(4)) && !(tong(9) == 0 && kep.Any(i => kep.Any(j => huong[i].DotProduct(huong[j]) <= -0.87)))) return "tường ngoài không cửa sổ, chưa phân biệt được với tường rào" + so0;
            return "";
        }

        /// Chữ trong ô dấu X nói ô hở trời. THÔNG TẦNG thì không: gian cao dưới mái cũng ghi như vậy. LỘ THIÊN, NGOÀI TRỜI, VƯỜN trọn từ. SÂN KHẤU là trong nhà; SÀN bỏ dấu cũng ra SAN nên xét chữ còn dấu.
        static bool LaChuHoTroi(string s)
        {
            string t = ChuanTen(s);
            return LoaiKhuTen(t) == "sân" || RX.Regex.IsMatch(t, "GIENGTROI|HOTROI|LAYSANG|LANCAN|^O?HO$|^MAI") || RX.Regex.IsMatch(BoDau(BoVni(s)), @"(?<!\p{L})(lo\s+thien|ngoai\s+troi|vuon)(?!\p{L})", RX.RegexOptions.IgnoreCase) || RX.Regex.IsMatch(BoVni(s).Normalize(System.Text.NormalizationForm.FormC).ToLowerInvariant(), @"(?<!\p{L})sân(?!\p{L}|\s+khấu)");
        }

        /// Ô dấu X lớn -> viền theo tường: mặt kín nhỏ nhất chứa tâm ô khi mặt và các ô X trong nó (gian có cột giữa vẽ hai dấu X) cỡ như nhau (0,7–1,3), dấu X vẽ lệch vẫn ra đúng gian; không có thì chính ô.
        /// Phần mặt ngoài các ô X còn lọt ô vuông 1,2 m là hành lang, sàn lửng sau lan can: hành lang là vùng riêng, xét trên chính ô.
        static List<Point2d> VienOX(List<Point2d> o, List<List<Point2d>> xs, List<List<Point2d>> mat, double m)
        {
            Func<List<Point2d>, double> dt = g => Math.Abs(DienTichDaGiac(g));
            List<Point2d> f = mat.Where(g => TrongDaGiac(g, TamO(o)) && dt(g) >= 0.5 * dt(o)).OrderBy(dt).FirstOrDefault();
            if (f == null) return o;
            xs = xs.Where(x => TrongDaGiac(f, TamO(x))).ToList();
            double a = xs.GroupBy(x => ToaDoGon(TamO(x))).Sum(g => g.Max(x => DtChung(f, x)));
            return a >= 0.7 * dt(f) && a >= 0.7 * dt(o) && !LotOVuong(f, xs, 1.2 / m) ? f : o;
        }

        /// Số lớp nét song song viền trong bề dày tường, đi từ điểm q trên viền ra ngoài 0,45 m: 1 = mép sàn, 2 = tường, từ 3 = khung cửa trượt / cửa cuốn / cửa sổ.
        static int LopNet(List<Point2d[]> net, Point2d q, Vector2d ra, double m)
        {
            Point2d x = q - ra * (0.03 / m), y = q + ra * (0.45 / m);
            int so = 0;
            double truoc = double.MinValue;
            foreach (double d in net.Where(s => CatNhau(x, y, s)).Select(s => (s[0] - q).DotProduct(ra) * m).OrderBy(d => d))
                if (d - truoc > 0.02) { so++; truoc = d; }
            return so;
        }

        /// Đoạn x–y cắt hẳn đoạn s.
        static bool CatNhau(Point2d x, Point2d y, Point2d[] s)
        {
            Func<Point2d, Point2d, Point2d, double> xg = (o, p, w) => (p.X - o.X) * (w.Y - o.Y) - (p.Y - o.Y) * (w.X - o.X);
            return xg(x, y, s[0]) * xg(x, y, s[1]) < 0 && xg(s[0], s[1], x) * xg(s[0], s[1], y) < 0;
        }

        /// Ban công, lô gia (L7 (b), (c); 24/12, căn hộ mẫu). Trả 2 = ngoài nhà, bỏ vùng; 1 = nghi, chỉ báo soát; 0 = không phải.
        /// Trọn một phía ngoài (≥ 1 m) là lan can / tường thấp: nét nằm trong 0,25 m, để trống trong khi tường quanh mặt tô hatch, không khung cửa, ngoài nó 5 m không còn nét nào (bậc tam cấp, nhà khác thì còn);
        /// hoặc phía đó mở thẳng ra ô X không vùng (oTrong). Bỏ khi có cửa sổ, vách kính nhìn vào nhà (≥ 0,6 m); phía ô X thì còn phải không có cửa có cánh (sảnh lửng nhìn xuống sảnh thông tầng có lối vào).
        /// Không phải lan can: mẫu nằm trong ô cửa có cánh (hành lang trong nhà có cửa thoát ở đầu hồi), khung kính từ 3 nét trên layer bất kỳ. Phía mở ra ô X thì lan can có tay vịn cũng vẽ từ 3 nét: không xét khung kính.
        /// Không dựa vào tên layer: xref tên có chữ TUONG làm mọi layer của nó, cả NET THAY, thành layer tường. Bản vẽ không hatch tường thì không so được: không xét.
        /// shortcut: phòng không tên có mặt kính hai nét không nằm trên layer cửa, lại có cửa sổ nhìn vào nhà thì bị bỏ nhầm (có dòng in); gặp thật thì truyền layer của nét vào đây. Lan can ngoài trời vẽ từ 3 nét như khung kính thì giữ vùng.
        static int LaLoGia(List<Point2d> f, List<List<Point2d>> khac, List<Point2d[]> net, NhanThem them, List<List<Point2d>> oTrong, double m)
        {
            if (them.TenChu.Any(p => TrongDaGiac(f, p))) return 0;
            double nh = 0.5 / m, nc = 0.15 / m, x0 = f.Min(p => p.X) - nh, y0 = f.Min(p => p.Y) - nh, x1 = f.Max(p => p.X) + nh, y1 = f.Max(p => p.Y) + nh;
            List<List<Point2d>> hat = them.HatchVong.Where(h => h.Max(p => p.X) >= x0 && h.Min(p => p.X) <= x1 && h.Max(p => p.Y) >= y0 && h.Min(p => p.Y) <= y1).ToList();
            if (hat.Count == 0) return 0;
            List<List<Point2d>> nha = khac.Where(g => !oTrong.Any(o => TrongDaGiac(o, DiemTrongMat(g)))).ToList();
            List<Point2d[]> bo = DoanQuanh(f, them.NetLopBo, nh), caHai = net.Concat(bo).ToList(), cua = them.Cua.Where(h => CuaCham(f, h, 0.3 / m)).ToList();
            Func<Point2d, bool> trongCua = q => cua.Any(h => q.X >= Math.Min(h[0].X, h[1].X) - nc && q.X <= Math.Max(h[0].X, h[1].X) + nc && q.Y >= Math.Min(h[0].Y, h[1].Y) - nc && q.Y <= Math.Max(h[0].Y, h[1].Y) + nc);
            List<Vector2d> huong = new List<Vector2d>();
            List<double[]> mau = new List<double[]>(); // từng mẫu của phía ngoài (m): dài, phần là lan can, phần mở ra ô X, phần còn nét khác ở 0,25–5 m ngoài lan can
            double hatch = 0, tuong = 0, kinhNha = 0, ho = 0;
            MauVien(f, 0.1, m, (q, ra, l) =>
            {
                l *= m;
                Func<List<Point2d[]>, double, double, List<double>> lop = (ds, a, c) => ds.Where(s => CatNhau(q + ra * (a / m), q + ra * (c / m), s)).Select(s => (s[0] - q).DotProduct(ra) * m).OrderBy(d => d).ToList();
                List<double> d0 = lop(net, -0.03, 0.45);
                bool coHatch = Enumerable.Range(1, 8).Any(i => hat.Any(h => TrongDaGiac(h, q + ra * (0.03 * i / m)))), laCua = LopNet(bo, q, ra, m) >= 2, x = oTrong.Any(o => TrongDaGiac(o, q + ra * (0.05 / m)) || TrongDaGiac(o, q + ra * (0.35 / m))); // ô X vẽ từ mép trong hoặc từ sau lan can
                // khung kính như GiapMo: ≥ 3 nét, có hai nét cách < 80 mm; dò cả phía trong vì viền mặt có khi nằm ở nét xa của khung
                List<double> k = lop(caHai, -0.25, 0.3);
                k = k.Where((d, i) => i == 0 || d - k[i - 1] > 0.005).ToList();
                bool kinh = k.Count >= 3 && k.Where((d, i) => i > 0 && d - k[i - 1] < 0.08).Any();
                if (coHatch) hatch += hat.Any(h => VongDaiTuong(h, m) && Enumerable.Range(1, 8).Any(i => TrongDaGiac(h, q + ra * (0.03 * i / m)))) ? l : 0; // hatch gạch lát phòng kề không phải tường
                else if (!laCua && !x && LopNet(net, q, ra, m) == 2) tuong += l; // tường hai nét để trống; lan can có tay vịn vẽ từ 3 nét
                if (nha.Any(g => TrongDaGiac(g, q + ra * (0.35 / m)) || TrongDaGiac(g, q + ra * (0.6 / m))))
                {
                    if (coHatch) return;
                    if (kinh) kinhNha += l;
                    else if (d0.Count == 0 && !trongCua(q)) ho += l;
                    return;
                }
                bool lan = !coHatch && !laCua && (x || !kinh) && !trongCua(q) && !trongCua(q + ra * nc) && (x || d0.Count == 0 || d0[d0.Count - 1] <= 0.25); // không nét: mép hở, hoặc tường thấp vẽ polyline kín trên layer thường (lượt chỉ-tường không đọc)
                huong.Add(ra);
                mau.Add(new[] { l, lan ? l : 0, lan && x ? l : 0, lan && !x && lop(net, 0.25, 5).Count > 0 ? l : 0 });
            });
            if (hatch < 1 || hatch < 0.5 * tuong || ho > 0.3 || mau.Count == 0) return 0;
            // phía có lan can dài nhất: các mẫu lệch hướng ≤ 30° (lan can cong tính một phía)
            Func<int, int, double> tong = (i, k) => Enumerable.Range(0, mau.Count).Where(j => huong[j].DotProduct(huong[i]) >= 0.87).Sum(j => mau[j][k]);
            int b = Enumerable.Range(0, mau.Count).OrderByDescending(i => tong(i, 1)).First();
            double dai = tong(b, 1), raX = tong(b, 2);
            // mọi phía ngoài đều là tường thấp, mép ô X: sân thượng, sàn mái; ngoài lan can còn nét của nhà dưới nên không xét 5 m, chỉ nhắc (27/12)
            if (mau.Sum(x => x[1]) >= Math.Max(1, 0.9 * mau.Sum(x => x[0])) && (dai < 0.9 * tong(b, 0) || tong(b, 3) > 0.1 * dai)) return 1;
            if (dai < 1 || dai < 0.9 * tong(b, 0) || tong(b, 3) > 0.1 * dai) return 0;
            return kinhNha >= 0.6 && (raX <= 0.3 || cua.Count == 0) ? 2 : 1;
        }

        /// Mái che: đúng một phía giáp phòng (≥ 1/2 phía đó), phía ấy không có ô mở; không cửa có cánh nào chạm mặt; phía đối diện nhà không cửa / cửa sổ, nhìn ra 0,6–5 m không gặp
        /// nét nào (ngoài trời); không phía ngoài nào hở một phần (cả phía để hở vẫn là mái: khoảng giữa hai mái).
        /// Giữ vùng (L7 (a), (c)): sâu quá 2,5 m tính từ nhà; phía không giáp nhà có khung cửa trượt / cửa cuốn / cửa sổ từ 0,6 m. Khung ở phía giáp nhà không tính: mái Tân Tường Khang áp ngay cửa sổ của xưởng.
        /// shortcut: buồng sâu dưới 2,5 m áp ngoài tường, không tên, chỉ vào nhà bằng cửa trượt (vẽ như cửa sổ) vẫn bị bỏ; gặp thật thì phân biệt cửa trượt với cửa sổ.
        static bool LaMaiChe(List<Point2d> f, List<List<Point2d>> khac, List<Point2d[]> net, NhanThem them, double m, out bool haiLop)
        {
            haiLop = false; // quá nửa chiều dài các phía không giáp nhà có ≥ 2 lớp nét
            if (them.TenChu.Any(p => TrongDaGiac(f, p))) return false;
            List<Point2d[]> cua = them.Cua.Where(h => CuaCham(f, h, 0.3 / m)).ToList();
            if (cua.Any(h => Math.Min(Math.Abs(h[1].X - h[0].X), Math.Abs(h[1].Y - h[0].Y)) * m >= 0.4)) return false;
            List<Vector2d> huong = new List<Vector2d>();
            List<double[]> so = new List<double[]>(); // từng phía (m): dài, giáp phòng, hở không nét, có cửa, giáp phòng ngay sau một bề dày tường (≤ 0,45 m như LopNet; xa hơn là hai nhà cách nhau một khe)
            double nc = 0.3 / m;
            MauVien(f, 0.1, m, (q, ra, l) =>
            {
                int k = huong.FindIndex(h => h.DotProduct(ra) >= 0.87);
                if (k < 0) { k = huong.Count; huong.Add(ra); so.Add(new double[5]); }
                so[k][0] += l * m;
                if (khac.Any(g => TrongDaGiac(g, q + ra * (0.35 / m)) || TrongDaGiac(g, q + ra * (0.6 / m)))) so[k][1] += l * m;
                if (khac.Any(g => TrongDaGiac(g, q + ra * (0.45 / m)))) so[k][4] += l * m;
                if (cua.Any(h => q.X >= Math.Min(h[0].X, h[1].X) - nc && q.X <= Math.Max(h[0].X, h[1].X) + nc && q.Y >= Math.Min(h[0].Y, h[1].Y) - nc && q.Y <= Math.Max(h[0].Y, h[1].Y) + nc)) so[k][3] += l * m;
                else if (!net.Any(s => CachDoan(s, q) <= 0.03 / m)) so[k][2] += l * m;
            });
            List<int> giap = Enumerable.Range(0, so.Count).Where(i => so[i][1] >= 0.3).ToList();
            if (giap.Count != 1) return false;
            int nha = giap[0];
            if (so[nha][4] < 0.5 * so[nha][0] || so[nha][2] > 0.3) return false;
            if (Enumerable.Range(0, so.Count).Any(i => i != nha && (so[i][3] > 0 && huong[i].DotProduct(huong[nha]) < -0.5 || so[i][2] > 0.3 && so[i][2] < 0.9 * so[i][0]))) return false;
            if ((f.Max(p => p.GetAsVector().DotProduct(huong[nha])) - f.Min(p => p.GetAsVector().DotProduct(huong[nha]))) * m > 2.5) return false;
            double khung = 0, ngoai = 0, day = 0;
            List<Point2d[]> netCua = net.Concat(DoanQuanh(f, them.NetLopBo, 0.5 / m)).ToList(); // chỉ để báo: mặt cửa cuốn vẽ trên layer CUA nằm ở NetLopBo
            MauVien(f, 0.1, m, (q, ra, l) =>
            {
                if (ra.DotProduct(huong[nha]) >= 0.87) return;
                ngoai += l * m;
                if (LopNet(net, q, ra, m) >= 3) khung += l * m;
                if (LopNet(netCua, q, ra, m) >= 2) day += l * m;
            });
            if (khung >= 0.6) return false;
            haiLop = day > 0.5 * ngoai;
            int gap = 0, tong = 0;
            MauVien(f, 0.5, m, (q, ra, l) =>
            {
                if (ra.DotProduct(huong[nha]) > -0.87) return;
                tong++;
                Point2d x = q + ra * (0.6 / m), y = q + ra * (5 / m);
                if (net.Any(s => CatNhau(x, y, s))) gap++;
            });
            return tong > 0 && gap <= 0.1 * tong;
        }

        /// Mảnh g nằm phía BÊN KIA nét lan can so với sân (review 01/12 mục 10): đoạn từ điểm trong g tới điểm gần nhất trên viền sân cắt một nét lan can.
        static bool QuaLanCan(List<Point2d> g, List<Point2d> san, List<Point2d[]> lanCan)
        {
            Point2d p = DiemTrongMat(g), c = san[0];
            double best = double.MaxValue;
            for (int i = 0; i < san.Count; i++)
            {
                Point2d a = san[i], b = san[(i + 1) % san.Count];
                Vector2d ab = b - a;
                double t = ab.LengthSqrd <= 1e-18 ? 0 : Math.Max(0, Math.Min(1, (p - a).DotProduct(ab) / ab.LengthSqrd));
                Point2d q = a + ab * t;
                double d = p.GetDistanceTo(q);
                if (d < best) { best = d; c = q; }
            }
            Func<Point2d, Point2d, Point2d, double> x = (o, u, w) => (u.X - o.X) * (w.Y - o.Y) - (u.Y - o.Y) * (w.X - o.X);
            return lanCan.Any(s => x(p, c, s[0]) * x(p, c, s[1]) < 0 && x(s[0], s[1], p) * x(s[0], s[1], c) < 0);
        }

        /// Hộp ký hiệu cửa h chạm f: một góc / tâm hộp trong f hoặc cách viền f ≤ d, hoặc một đỉnh f nằm trong hộp (cửa mở RA ngoài: hộp nằm phía bên kia tường).
        static bool CuaCham(List<Point2d> f, Point2d[] h, double d)
        {
            double x0 = Math.Min(h[0].X, h[1].X), x1 = Math.Max(h[0].X, h[1].X), y0 = Math.Min(h[0].Y, h[1].Y), y1 = Math.Max(h[0].Y, h[1].Y);
            Point2d[] g = { new Point2d(x0, y0), new Point2d(x1, y0), new Point2d(x1, y1), new Point2d(x0, y1), new Point2d((x0 + x1) / 2, (y0 + y1) / 2) };
            return g.Any(p => TrongDaGiac(f, p) || CachVien(f, p) <= d) || f.Any(p => p.X >= x0 && p.X <= x1 && p.Y >= y0 && p.Y <= y1);
        }

        /// Phần diện tích của f nằm trong dải bậc (lưới điểm 0,2 m trên hộp bao dải bậc).
        static double PhanTrongBac(List<Point2d> f, BacTam b, double m)
        {
            double x0 = b.Hop.Min(p => p.X), y0 = b.Hop.Min(p => p.Y), x1 = b.Hop.Max(p => p.X), y1 = b.Hop.Max(p => p.Y), d = 0.2 / m;
            int trong = 0, chung = 0;
            for (double x = x0 + d / 2; x < x1; x += d)
                for (double y = y0 + d / 2; y < y1; y += d)
                {
                    Point2d p = new Point2d(x, y);
                    if (!TrongDaGiac(b.Hop, p)) continue;
                    trong++;
                    if (TrongDaGiac(f, p)) chung++;
                }
            return trong == 0 ? 0 : chung * d * d;
        }

        /// Tâm NHÌN THẤY (ước) của MText theo khung chữ (điểm bám + bề rộng khung) + căn đoạn \pxqc / \pxqr trong nội dung. Không gọi GeometricExtents,
        /// ActualWidth (dàn chữ, chậm trên bản vẽ nghìn chữ): bề rộng chữ ước 0,7 x cao x số ký tự. KHO 10,57 m² khung 6: điểm chèn ở mép trái khung 8,8 m (giữa thang), chữ căn giữa nằm trong kho.
        static Point2d TamMText(MText mt)
        {
            Point3d l = mt.Location;
            try
            {
                double w = mt.Width;
                if (w <= 0 || Math.Cos(mt.Rotation) < 0.9999) return new Point2d(l.X, l.Y);
                string nd = mt.Contents ?? "";
                double h = mt.TextHeight, aw = Math.Min(w, 0.7 * h * Math.Min(nd.Length, 40));
                int a = (int)mt.Attachment; // 1..9: hàng Top / Middle / Bottom, cột Left / Center / Right
                int cot = (a - 1) % 3, hang = (a - 1) / 3;
                double x0 = cot == 0 ? l.X : cot == 1 ? l.X - w / 2 : l.X - w;
                double x = nd.Contains("\\pxqc") ? x0 + w / 2 : nd.Contains("\\pxqr") ? x0 + w - aw / 2 : cot == 1 ? x0 + w / 2 : cot == 2 ? x0 + w - aw / 2 : x0 + aw / 2;
                double y = hang == 0 ? l.Y - h / 2 : hang == 1 ? l.Y : l.Y + h / 2;
                return new Point2d(x, y);
            }
            catch (System.Exception) { return new Point2d(l.X, l.Y); }
        }

        /// Cạnh khối cứng làm "tường" thay them.Doan khi rải theo khối cứng: Doan là nét của cách cũ, có cả đường trục, nét dầm, băm sân trường Nguyễn Huệ T2 thành ô vụn nên không
        /// nhận ra sân. dung: cả mọi cầu (dựng mặt); không thì chỉ cầu có vẽ cửa sổ / cửa, cầu ô trống là cạnh hở.
        static List<Point2d[]> CanhKhoi(NenKhoi n, bool dung)
        {
            if (!dung && n.NetTuong != null) return n.NetTuong;
            List<Point2d[]> kq = new List<Point2d[]>();
            foreach (KhoiRan k in n.Khoi) foreach (List<Point2d> v in k.Vong) ThemCanh(kq, v);
            foreach (List<Point2d> c in n.Cau) if (dung || LaCuaSo(n, c) || CoCuaO(n, c)) ThemCanh(kq, c);
            if (dung) { kq.AddRange(n.DsCua); kq.AddRange(n.RanhThang); kq.AddRange(n.RanhBac); }
            else n.NetTuong = kq;
            return kq;
        }

        /// Dựng lại mặt f trong hộp của nó bằng tường (them.Doan; khối cứng: CanhKhoi) + các nét thêm; trả các phòng thật có tâm trong f (rỗng khi không tách được ≥ 2 mặt).
        static List<List<Point2d>> DungLaiMat(List<Point2d> f, NhanThem them, List<Point2d[]> them2, double m, double rongMin)
        {
            double tol = 0.002 / m, nh = 0.3 / m;
            double x0 = f.Min(p => p.X) - nh, y0 = f.Min(p => p.Y) - nh, x1 = f.Max(p => p.X) + nh, y1 = f.Max(p => p.Y) + nh;
            Func<Point2d[], bool> trong = q => Math.Max(q[0].X, q[1].X) >= x0 && Math.Min(q[0].X, q[1].X) <= x1 && Math.Max(q[0].Y, q[1].Y) >= y0 && Math.Min(q[0].Y, q[1].Y) <= y1;
            List<Point2d[]> net = (nenKhoiRai != null ? CanhKhoi(nenKhoiRai, true) : them.Doan).Where(trong).Concat(them2.Where(trong)).ToList();
            List<List<Point2d>> mat = CacMat(net, tol, HO_CUA_M / m, them.Cua, HO_CUA_MAX_M / m, chiDung: nenKhoiRai != null).Select(v => BoThangHang(v, tol)).ToList();
            List<List<Point2d>> con = PhongThat(mat, m, 1, rongMin).Where(g => TrongDaGiac(f, DiemTrongMat(g))).ToList();
            return con.Count >= 2 ? con : new List<List<Point2d>>();
        }

        /// Điểm mẫu mỗi 0,5 m trên viền mặt + hướng ra ngoài dài 1 m.
        static List<KeyValuePair<Point2d, Vector2d>> MauVien(List<Point2d> mat, double m)
        {
            List<KeyValuePair<Point2d, Vector2d>> kq = new List<KeyValuePair<Point2d, Vector2d>>();
            List<Point2d> v = new List<Point2d>(mat);
            if (DienTichDaGiac(v) < 0) v.Reverse();
            for (int i = 0; i < v.Count; i++)
            {
                Point2d a = v[i], c = v[(i + 1) % v.Count];
                double L = a.GetDistanceTo(c);
                if (L <= 1e-9) continue;
                Vector2d ra = new Vector2d(c.Y - a.Y, a.X - c.X) / L / m; // CCW: ngoài ở bên phải cạnh
                int so = Math.Max(1, (int)(L * m / 0.5));
                for (int j = 0; j < so; j++) kq.Add(new KeyValuePair<Point2d, Vector2d>(a + (c - a) * ((j + 0.5) / so), ra));
            }
            return kq;
        }

        /// Số mẫu viền sân mà dải g thật sự MỞ ra sân. Mẫu có ≥ 3 vị trí nét dài ≥ 0,5 m song song viền, dày ≤ 0,35 m = cửa sổ / vách kính, khi có hai nét cách < 80 mm (cánh, kính) và
        /// hai mặt ngoài phẳng với một đầu tường / cột cách ≤ 4 m: lan can trường Nguyễn Huệ T2 cũng vẽ 3–5 nét, chỗ 0/100/200 giữa hai trụ phẳng mặt, chỗ 0/40/70/120 không tựa trụ nào.
        /// Tường đặc và lan can xây cùng hai nét, không phân biệt được, nên cả cạnh thẳng hàng với một cửa sổ mới là tường nhà: hành lang TRONG nhà nhìn ra giếng trời vẫn có vùng.
        /// 3 nét đều (0/100/200), khung RECTANG + nét kính: không có hai nét sát nhau, nhận khi hai bên ô là mảng tường phẳng mặt dài ≥ 0,6 m (trụ lan can, cột hành lang ngắn hơn).
        /// net: soNet nét đầu là nét thật, còn lại là cạnh khối cứng (tường, khung RECTANG không nằm trong NenKhoi.Net).
        static int GiapMo(List<Point2d> g, List<KeyValuePair<Point2d, Vector2d>> mau, List<Point2d[]> net, int soNet, LuoiDoan luoi, double m)
        {
            List<KeyValuePair<Point2d, Vector2d>> kinh = mau.Where(s =>
            {
                Point2d q = s.Key;
                Vector2d ra = s.Value, doc = new Vector2d(-ra.Y, ra.X); // 1 m vuông góc / dọc viền
                List<double> vt = new List<double>(), vtKhoi = new List<double>(); // vị trí nét thật; thêm cả cạnh khối
                List<double[]> doan = new List<double[]>(); // mọi nét song song viền trong bề dày: {d, từ, đến dọc viền}
                List<double[]> dau = new List<double[]>(); // nét vuông góc viền (đầu tường): {d nhỏ, d lớn}
                Point2d a0 = q - doc * 5 - ra * 0.2, a1 = q + doc * 5 + ra; // 0,2 m phía sân: cách cũ có khi lấy nét kính phía trong làm viền sân
                foreach (int i in luoi.Tim(Math.Min(a0.X, a1.X), Math.Min(a0.Y, a1.Y), Math.Max(a0.X, a1.X), Math.Max(a0.Y, a1.Y)))
                {
                    Vector2d a = net[i][0] - q, b = net[i][1] - q;
                    double da = a.DotProduct(ra) * m * m, db = b.DotProduct(ra) * m * m, ta = a.DotProduct(doc) * m * m, tb = b.DotProduct(doc) * m * m;
                    if (i < soNet && Math.Abs(ta - tb) <= 0.01) dau.Add(new[] { Math.Min(da, db), Math.Max(da, db) });
                    double d = (da + db) / 2;
                    if (Math.Abs(da - db) > 0.035 * Math.Abs(ta - tb)) continue;
                    if (d >= -0.21 && d <= 0.36) doan.Add(new[] { d, Math.Min(ta, tb), Math.Max(ta, tb) });
                    if (ta * tb > 0 || Math.Abs(ta - tb) < 0.5) continue;
                    if (d >= (nenKhoiRai == null ? -0.2 : -0.01) && d <= 0.35 && (nenKhoiRai == null || !TrongDaGiac(g, q + ra * (d - 0.01))))
                    {
                        if (i < soNet && !vt.Any(x => Math.Abs(x - d) <= 0.005)) vt.Add(d);
                        if (!vtKhoi.Any(x => Math.Abs(x - d) <= 0.005)) vtKhoi.Add(d);
                    }
                }
                if (vtKhoi.Count >= 3)
                {
                    double e0 = vtKhoi.Min(), e1 = vtKhoi.Max();
                    Func<double, double, bool> co = (d, t) => doan.Any(x => Math.Abs(x[0] - d) <= 0.005 && x[1] <= t && x[2] >= t);
                    Func<double, bool> trongO = t => doan.Any(x => x[0] > e0 + 0.01 && x[0] < e1 - 0.01 && x[1] <= t && x[2] >= t);
                    Func<int, bool> tuong = h => // đi dọc viền ra khỏi ô (hở ≤ 0,2 m ở khung), rồi 0,6 m chỉ có hai mặt tường
                    {
                        int i = 1;
                        while (i <= 40 && trongO(h * i * 0.1)) i++;
                        return i <= 40 && Enumerable.Range(i, 3).Any(i0 => Enumerable.Range(i0, 6).All(j => !trongO(h * j * 0.1) && co(e0, h * j * 0.1) && co(e1, h * j * 0.1)));
                    };
                    if (tuong(1) && tuong(-1)) return true;
                }
                if (vt.Count < 3) return false;
                vt.Sort();
                double d0 = vt[0], d1 = vt[vt.Count - 1];
                if (!Enumerable.Range(1, vt.Count - 1).Any(i => vt[i] - vt[i - 1] < KC_DAY_MIN_M - 0.001)) return false;
                if (nenKhoiRai == null) return dau.Any(x => Math.Abs(x[0] - d0) <= 0.01 && Math.Abs(x[1] - d1) <= 0.01);
                List<KhoiRan> gan = nenKhoiRai.KhoiO(Math.Min(a0.X, a1.X), Math.Min(a0.Y, a1.Y), Math.Max(a0.X, a1.X), Math.Max(a0.Y, a1.Y)).Where(k => k.X0 <= Math.Max(a0.X, a1.X) && k.X1 >= Math.Min(a0.X, a1.X) && k.Y0 <= Math.Max(a0.Y, a1.Y) && k.Y1 >= Math.Min(a0.Y, a1.Y)).ToList();
                Func<double, double, Point2d> o = (d, t) => q + ra * d + doc * t;
                // trên chính mẫu mà đặc (polyline / hatch tường, trừ cặp nét cánh cửa "2net") = lan can xây có vẽ thêm nét, không phải cửa sổ
                if (Enumerable.Range(1, vt.Count - 1).Any(i => gan.Any(k => k.Nguon != "2net" && k.Chua(o((vt[i - 1] + vt[i]) / 2, 0))))) return false;
                return Enumerable.Range(-40, 81).Select(i => i * 0.1).Any(t => gan.Any(k => k.Chua(o(d0 + 0.01, t)) && k.Chua(o(d1 - 0.01, t))) && !gan.Any(k => k.Chua(o(d0 - 0.02, t)) || k.Chua(o(d1 + 0.02, t))));
            }).ToList();
            return mau.Count(s => !kinh.Any(k => k.Value.DotProduct(s.Value) * m * m > 0.999 && Math.Abs((s.Key - k.Key).DotProduct(s.Value)) * m * m <= 0.3));
        }

        /// Người dùng chốt 30/11 22:05 (câu A, khung 6 tầng 2: mặt 3352 m² không chữ giữa mặt bằng): SÂN TRONG (sân lộ thiên giữa mặt bằng) không vùng,
        /// plugin tự nhận dù người dùng không đánh X / không ghi chữ SÂN. Ứng viên: mặt ≥ 200 m², không chữ tên phòng / căn / sảnh. Là sân khi ≥ 50 % chu vi
        /// (điểm mẫu 0,5 m, thử ra ngoài 0,6 m) giáp dải hành lang (rộng TB 2A/P ≤ 3,2 m), ≤ 30 % giáp phòng khác, và không có ký hiệu cửa nào trên chu vi
        /// (≤ 0,5 m) hay trong mặt: sảnh lớn tường kín có cửa, xưởng / kho một gian (bao quanh là ngoài nhà, không phải hành lang) không bắt.
        /// Mặt sân dính liền hành lang quanh sân (khung 6: lan can 4 nét polyline "LAN CAN MOI A B" không chạm tường ở đầu nên LanCan không nhận, hành lang
        /// phía nam 2,9 m + sảnh thang góc tây nam chung một mặt 3333 m² với sân): dựng lại mặt bằng tường + nét lan can (nét thường ≥ 2 m có nét song song
        /// cách 20–300 mm phủ ≥ 80 %, không cần chạm tường); mặt lớn nhất là sân để xét, các mảnh còn lại là vùng như mọi mặt (hành lang bên xét sau).
        /// Không dùng mọi nét thường: bảng "DIỆN TÍCH", đường dẫn ghi chú trong sân cắt vụn sân.
        static List<List<Point2d>> SanTrong(List<List<Point2d>> vung, List<List<Point2d>> phong, NhanThem them, double m, List<string> ghi, List<Point2d[]> lanCanSan, bool go, List<List<Point2d>> sauLanCan, List<string> soat, Func<Point2d, bool> trongChon, HashSet<List<Point2d>> coMai)
        {
            List<List<Point2d>> san = new List<List<Point2d>>(), sanNhan = new List<List<Point2d>>(); // sanNhan: mặt sân chính, không kể mảnh lộ thiên kề
            Func<List<Point2d>, double> dt = f => Math.Abs(DienTichDaGiac(f)) * m * m;
            Func<List<Point2d>, double> rongTb = f => { double p = 0; for (int i = 0; i < f.Count; i++) p += f[i].GetDistanceTo(f[(i + 1) % f.Count]) * m; return p > 0 ? 2 * dt(f) / p : 0; };
            // thử ra ngoài 0,6 / 1 / 1,5 m: giữa mép sân và hành lang có dải lan can + bồn hoa 0,6–0,7 m (khung 6)
            Func<KeyValuePair<Point2d, Vector2d>, List<List<Point2d>>, List<Point2d>> keNgoai = (s, ke) => new[] { 0.6, 1.0, 1.5 }.Select(d => ke.FirstOrDefault(z => TrongDaGiac(z, s.Key + s.Value * d))).FirstOrDefault(z => z != null);
            List<Point2d> ten = them.TenPhong.Concat(them.TenCan).Concat(them.Sanh).ToList();
            foreach (List<Point2d> f in vung.ToList())
            {
                if (dt(f) < 200 || coMai.Any(o => NuaTrong(f, o))) continue; // ô dấu X coi là có mái: không phải sân, hành lang quanh nó trong nhà
                if (ten.Any(p => TrongDaGiac(f, p)))
                {
                    if (go) ghi.Add("GO_SAN m2=" + Math.Round(dt(f), 1) + " ten=" + ten.Count(p => TrongDaGiac(f, p)));
                    continue;
                }
                double x0 = f.Min(p => p.X), y0 = f.Min(p => p.Y), x1 = f.Max(p => p.X), y1 = f.Max(p => p.Y);
                List<Point2d[]> dai = them.NetPhu.Where(q => q[0].GetDistanceTo(q[1]) * m >= 2 && Math.Max(q[0].X, q[1].X) >= x0 && Math.Min(q[0].X, q[1].X) <= x1
                    && Math.Max(q[0].Y, q[1].Y) >= y0 && Math.Min(q[0].Y, q[1].Y) <= y1).ToList();
                List<Point2d[]> lc = dai.Where(q =>
                {
                    double L = q[0].GetDistanceTo(q[1]);
                    Vector2d u = (q[1] - q[0]) / L;
                    return dai.Any(t =>
                    {
                        if (t == q) return false;
                        double Lt = t[0].GetDistanceTo(t[1]);
                        Vector2d w = (t[1] - t[0]) / Lt;
                        double cach = Math.Abs(u.X * (t[0].Y - q[0].Y) - u.Y * (t[0].X - q[0].X)) * m;
                        if (Math.Abs(u.X * w.Y - u.Y * w.X) > 0.02 || cach < 0.02 || cach > 0.3) return false;
                        double a0 = (t[0] - q[0]).DotProduct(u), a1 = (t[1] - q[0]).DotProduct(u);
                        return Math.Min(L, Math.Max(a0, a1)) - Math.Max(0, Math.Min(a0, a1)) >= 0.8 * Math.Min(L, Lt);
                    });
                }).ToList();
                List<List<Point2d>> con = lc.Count > 0 ? DungLaiMat(f, them, lc, m, 1) : new List<List<Point2d>>();
                List<Point2d> chinh = con.Count >= 2 ? con.OrderByDescending(dt).First() : f;
                if (dt(chinh) < 200) chinh = f;
                List<List<Point2d>> manh = chinh == f ? new List<List<Point2d>>() : con.Where(g => g != chinh).ToList();
                List<List<Point2d>> ke = phong.Where(g => g != f).Concat(manh).ToList();
                int tong = 0, hl = 0, ph = 0;
                Dictionary<List<Point2d>, List<KeyValuePair<Point2d, Vector2d>>> giap = new Dictionary<List<Point2d>, List<KeyValuePair<Point2d, Vector2d>>>(); // dải hành lang -> mẫu (0,5 m) viền sân giáp nó + hướng ra 1 m
                foreach (KeyValuePair<Point2d, Vector2d> s in MauVien(chinh, m))
                {
                    tong++;
                    List<Point2d> g = keNgoai(s, ke);
                    if (g == null) continue;
                    if (rongTb(g) > 3.2) { ph++; continue; }
                    hl++;
                    if (!giap.ContainsKey(g)) giap[g] = new List<KeyValuePair<Point2d, Vector2d>>();
                    giap[g].Add(s);
                }
                // Review 01/12 (CHẶN): cửa mở RA hành lang có hộp nằm phía bên kia tường, tâm hộp cách mặt > 0,5 m: đếm theo HỘP chạm dải 0,6 m quanh mặt.
                // Chữ tên bất kỳ (TenChu: "HỘI TRƯỜNG"...) KHÔNG dùng để loại sân: khung 6 sân thật chứa 54 chữ (bảng diện tích, ghi chú). Tường hai nét
                // cũng không phân biệt được: lan can 2 nét nằm trong them.Doan như tường (E70 sân: 100 % viền trên nét). Hội trường / sảnh kín có cửa: nhờ đếm cửa.
                int cua = them.Cua.Count(h => CuaCham(chinh, h, 0.6 / m));
                double tHl = tong == 0 ? 0 : (double)hl / tong, tPh = tong == 0 ? 0 : (double)ph / tong;
                bool la = tHl >= 0.5 && tPh <= 0.3 && cua == 0;
                if (go) ghi.Add("GO_SAN m2=" + Math.Round(dt(f), 1) + " lan_can=" + lc.Count + " chinh=" + Math.Round(dt(chinh), 1) + " manh=" + string.Join("+", manh.Select(g => Math.Round(dt(g), 1))) + " hl=" + Math.Round(tHl, 2) + " phong=" + Math.Round(tPh, 2) + " cua=" + cua + " la=" + la);
                if (!la) continue;
                // Mảnh không cửa, không chữ tên, kề sân (≥ 2 đỉnh cách viền sân ≤ 1 m) nằm phía sân của lan can (khung 6: dải 3 m dấu X "dầm facade" giữa
                // hàng bồn hoa và lan can, 72,76 m²): phần lộ thiên của sân, bỏ theo sân. Mảnh có cửa (hành lang trước phòng) vẫn là vùng.
                // Review 01/12 (mục 10): mảnh phía NHÀ của lan can (hành lang / sảnh không cửa) không phải phần lộ thiên (QuaLanCan): giữ, hành lang bên xét sau;
                // rải sprinkler thì vẫn có vùng.
                Func<List<Point2d>, bool> coCua = g => them.Cua.Any(h => { Point2d c = new Point2d((h[0].X + h[1].X) / 2, (h[0].Y + h[1].Y) / 2); return TrongDaGiac(g, c) || CachVien(g, c) <= 0.5 / m; });
                List<List<Point2d>> lo = manh.Where(g => !coCua(g) && !them.TenTam.Concat(ten).Any(p => TrongDaGiac(g, p)) && g.Count(p => CachVien(chinh, p) <= 1 / m) >= 2
                    && !QuaLanCan(g, chinh, lc)).ToList();
                // mảnh không cửa phía nhà của lan can = dải mở ra sân qua lan can: Rai.cs coi là hành lang bên khi rải báo cháy (khung 6: 11,47 m² giữa
                // lan can và hàng cửa lớp, cắt khỏi hành lang bởi hình một đồ vật, HanhLangBen không nhận vì không dài).
                sauLanCan.AddRange(manh.Where(g => !lo.Contains(g) && !coCua(g) && QuaLanCan(g, chinh, lc)));
                manh = manh.Where(g => !lo.Contains(g)).ToList();
                // Người dùng 30/11: "khi nó là sân thì các hành lang sẽ là hành lang bên". HanhLangBen đo bề rộng bằng hộp bao nên bỏ sót dải chữ L, dải dính khoang thang
                // (trường Nguyễn Huệ T2: 2,3 m x 48 m + thang TH2): dải hẹp quy về chữ nhật cùng diện tích, chu vi dài ≥ 4 lần rộng, ≥ 1/2 chiều dài MỞ ra sân (GiapMo), không chữ tên.
                List<Point2d[]> net = nenKhoiRai != null ? new List<Point2d[]>(nenKhoiRai.Net) : them.Doan.Concat(them.NetPhu).Concat(them.NetLopBo).ToList(); // NetLopBo: cửa sổ trên layer CUA
                int soNet = net.Count;
                if (nenKhoiRai != null) foreach (KhoiRan k in nenKhoiRai.Khoi) foreach (List<Point2d> vk in k.Vong) ThemCanh(net, vk);
                LuoiDoan luoi = new LuoiDoan(net, 1 / m);
                List<Point2d> tenDai = ten.Concat(them.TenChu.Where(p => !them.ChuHanhLang.Contains(p) && !them.ChuLaKhu.Contains(p))).ToList(); // THƯ VIỆN, CĂNG TIN chỉ có ở TenChu
                sauLanCan.AddRange(giap.Keys.Where(g =>
                {
                    double nua = dt(g) / rongTb(g), w = (nua - Math.Sqrt(Math.Max(0, nua * nua - 4 * dt(g)))) / 2;
                    return dt(g) <= 250 && nua - w >= 4 * w && !lo.Contains(g) && !sauLanCan.Contains(g) && !tenDai.Any(p => TrongDaGiac(g, p))
                        && GiapMo(g, giap[g], net, soNet, luoi, m) * 0.5 >= 0.5 * nua;
                }).ToList());
                lanCanSan.AddRange(lc);
                san.Add(chinh);
                san.AddRange(lo);
                ghi.Add(Math.Round(dt(chinh) + lo.Sum(dt), 1).ToString(System.Globalization.CultureInfo.InvariantCulture) + (manh.Count > 0 ? "(tach " + string.Join("+", manh.Select(g => Math.Round(dt(g), 1).ToString(System.Globalization.CultureInfo.InvariantCulture))) + ")" : ""));
                int i0 = vung.IndexOf(f);
                vung.RemoveAt(i0);
                vung.InsertRange(i0, manh);
                int j0 = phong.IndexOf(f);
                if (j0 >= 0) { phong.RemoveAt(j0); phong.InsertRange(j0, manh); }
                sanNhan.Add(chinh);
            }
            // 24/12 (trường hai tầng vẽ cạnh nhau, sân 2.900 m²): tầng khác có một phía mở nên hành lang chỉ giáp 22 % chu vi. Mặt ≥ 200 m² không cửa có hộp bao cùng cỡ
            // (lệch ≤ 5 % mỗi phương) với sân đã nhận, giáp dải hành lang ở ≥ 10 % chu vi (kho cạnh sân cùng cỡ: 0 %), là cùng sân đó. Không có hành lang bao quanh làm chứng nên chữ
            // tên BẤT KỲ (TenTam: HỘI TRƯỜNG không vào TenPhong) cũng giữ vùng, trừ khi trong mặt có nhãn SÂN ... (cả mã VNI "SAÂN CHAØO CÔØ", kèm 49 chữ bảng diện tích); SÂN KHẤU không phải sân.
            Func<List<Point2d>, Func<Point2d, double>, double> be = (f, truc) => f.Max(truc) - f.Min(truc);
            Func<double, double, bool> cungCo = (a, c) => Math.Abs(a - c) <= 0.05 * Math.Max(a, c);
            foreach (List<Point2d> f in vung.ToList())
            {
                List<Point2d> goc = dt(f) < 200 || coMai.Any(o => NuaTrong(f, o)) ? null : sanNhan.FirstOrDefault(s => cungCo(be(f, p => p.X), be(s, p => p.X)) && cungCo(be(f, p => p.Y), be(s, p => p.Y)));
                if (goc == null) continue;
                List<List<Point2d>> khac = phong.Where(g => g != f).ToList();
                List<List<Point2d>> giapF = MauVien(f, m).Select(q => keNgoai(q, khac)).ToList();
                if (giapF.Count(g => g != null && rongTb(g) <= 3.2) < 0.1 * giapF.Count) continue;
                bool coSan = them.ChuTho.Any(c => RX.Regex.IsMatch(c.Value, @"^\s*SA?ÂN(?!\p{L}|\s*KH)", RX.RegexOptions.IgnoreCase) && TrongDaGiac(f, c.Key));
                int chu = (coSan ? ten : them.TenTam.Concat(ten)).Count(p => TrongDaGiac(f, p)), cua = them.Cua.Count(h => CuaCham(f, h, 0.6 / m));
                if (go) ghi.Add("GO_SAN m2=" + Math.Round(dt(f), 1) + " trung_hop chu=" + chu + " cua=" + cua);
                if (chu > 0 || cua > 0) continue;
                san.Add(f);
                if (trongChon(DiemTrongMat(f))) // tầng trên chỉ để đọc: dấu soát vẽ sang đó không ai dọn
                    soat.Add(Math.Round(dt(f), 1).ToString(CultureInfo.InvariantCulture) + "@" + ToaDoGon(DiemTrongMat(f)) + " cùng cỡ sân trong nên coi là sân của tầng khác");
                ghi.Add(Math.Round(dt(f), 1).ToString(CultureInfo.InvariantCulture) + "(hộp bao trùng sân @" + ToaDoGon(DiemTrongMat(goc)) + " = cùng sân ở tầng khác)");
                vung.Remove(f);
                phong.Remove(f);
            }
            return san;
        }

        /// Người dùng 23/11 + chốt 30/11 22:05: buồng thang HỞ dính hành lang bên (thang + chiếu nghỉ + đoạn hành lang trước thang một mặt) không vùng;
        /// phòng nhỏ dưới gầm thang có chữ tên + tường / cửa riêng (KHO 10,57 m², P. THIẾT BỊ) là vùng riêng. Mặt ≤ 80 m² chứa tâm hộp thang bộ, kề dải
        /// hành lang bên vừa bỏ (≥ 2 đỉnh cách ≤ 0,3 m): dựng lại bằng tường + cạnh hộp thang; mảnh có chữ tên (không chứa hộp thang, ≥ 2 m², nhỏ hơn mặt
        /// ít nhất 2 m²) giữ làm vùng, phần còn lại bỏ. Không tách được phòng có tên thì bỏ cả mặt (thang hở + hành lang). Mặt phải HỞ ra dải hành lang bên
        /// (CanhAo ≥ 0,6 m, review 01/12): phòng tường kín có cửa không phải thang hở.
        static List<List<Point2d>> ThangHo(List<List<Point2d>> vung, List<List<Point2d>> hlBen, NhanThem them, double m, List<string> boGhi, List<string> giuGhi, List<List<Point2d>> giuMat)
        {
            Func<List<Point2d>, double> dt = f => Math.Abs(DienTichDaGiac(f)) * m * m;
            Func<Point2d[], Point2d> tamH = h => new Point2d((h[0].X + h[1].X) / 2, (h[0].Y + h[1].Y) / 2);
            double g3 = (nenKhoiRai != null ? 0.4 : 0.3) / m; // khối cứng: hai mặt cách nhau cả bề dày cầu (nắp dày tới 0,4 m)
            Func<List<Point2d>, List<Point2d>, bool> ke = (a, b) => a.Count(p => CachVien(b, p) <= g3) + b.Count(p => CachVien(a, p) <= g3) >= 2;
            List<Point2d> ten = them.TenTam;
            List<List<Point2d>> kq = new List<List<Point2d>>();
            double g05 = 0.05 / m;
            // Khối cứng: đường cắt zigzag chẻ khoang thang thành hai mặt; mặt có hộp thang xét trước, bỏ rồi thì chiếu nghỉ kề nó cũng là của thang hở (trường Nguyễn Huệ T2: 5,2 m²)
            if (nenKhoiRai != null) { hlBen = new List<List<Point2d>>(hlBen); vung = vung.OrderBy(f => them.ThangBo.Any(h => TrongDaGiac(f, tamH(h))) ? 0 : 1).ToList(); }
            foreach (List<Point2d> f in vung)
            {
                List<Point2d[]> thang = them.ThangBo.Where(h => TrongDaGiac(f, tamH(h))).ToList();
                if (dt(f) > 80 || !hlBen.Any(h => ke(f, h))) { kq.Add(f); continue; }
                // Review 01/12 (CHẶN): chỉ thang HỞ của hành lang bên — mặt và dải hành lang bên chung một đoạn ≥ 0,6 m KHÔNG có tường / vách, không hộp cửa
                // (cạnh ảo). Phòng kín (tường + cửa ra hành lang bên) có thang bên trong: giữ, L7 khoét thang như mọi phòng.
                // Khối cứng: hai mặt không chung cạnh, thử điểm 0,6 m ngoài cạnh.
                List<List<Point2d>> hlKe = hlBen.Where(h => ke(f, h)).ToList();
                if (CanhAo(f, them, m, (q, o) => hlKe.Any(h => CachVien(h, q) <= g05 || (nenKhoiRai != null && TrongDaGiac(h, o)))) < 0.6) { kq.Add(f); continue; }
                if (thang.Count == 0)
                {
                    // chiếu nghỉ / sảnh thang hở tách khỏi vế thang (khung 6 góc tây nam sân: 15,36 m² cạnh vế thang, mở ra hành lang bên): mặt ≤ 30 m²
                    // không chữ tên, không ký hiệu cửa, sát hộp thang bộ (≤ 0,6 m) -> bỏ theo thang hở
                    double x0 = f.Min(p => p.X), y0 = f.Min(p => p.Y), x1 = f.Max(p => p.X), y1 = f.Max(p => p.Y), g6 = 0.6 / m;
                    bool satThang = them.ThangBo.Any(h => h[0].X <= x1 + g6 && h[1].X >= x0 - g6 && h[0].Y <= y1 + g6 && h[1].Y >= y0 - g6);
                    bool coCua = them.Cua.Any(h => { Point2d c = tamH(h); return TrongDaGiac(f, c) || CachVien(f, c) <= 0.5 / m; });
                    if (dt(f) <= 30 && satThang && !coCua && !ten.Any(p => TrongDaGiac(f, p))) boGhi.Add(Math.Round(dt(f), 1).ToString(System.Globalization.CultureInfo.InvariantCulture));
                    else kq.Add(f);
                    continue;
                }
                List<Point2d[]> canh = new List<Point2d[]>();
                foreach (Point2d[] h in thang)
                {
                    Point2d a = h[0], b = new Point2d(h[1].X, h[0].Y), c = h[1], d = new Point2d(h[0].X, h[1].Y);
                    canh.Add(new[] { a, b }); canh.Add(new[] { b, c }); canh.Add(new[] { c, d }); canh.Add(new[] { d, a });
                }
                List<List<Point2d>> con = DungLaiMat(f, them, canh, m, 0.8);
                List<List<Point2d>> giu = con.Where(g => dt(g) >= 2 && dt(g) <= dt(f) - 2 && ten.Any(p => TrongDaGiac(g, p))
                    && !thang.Any(h => TrongDaGiac(g, tamH(h)))).ToList();
                kq.AddRange(giu);
                giuMat.AddRange(giu);
                if (nenKhoiRai != null) hlBen.Add(f);
                boGhi.Add(Math.Round(dt(f) - giu.Sum(dt), 1).ToString(System.Globalization.CultureInfo.InvariantCulture));
                giuGhi.AddRange(giu.Select(g => Math.Round(dt(g), 2).ToString(System.Globalization.CultureInfo.InvariantCulture)));
            }
            return kq;
        }
    }
}
