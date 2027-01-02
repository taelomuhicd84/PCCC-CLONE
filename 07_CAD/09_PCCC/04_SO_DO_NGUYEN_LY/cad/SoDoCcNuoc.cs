// Thao tác spec "so_do" hệ "spr": sơ đồ nguyên lý chữa cháy bằng nước trọn bộ (trạm bơm + trục + từng tầng). Hình dựng ở
// 19_TINH_TOAN_PCCC/10_THUY_LUC/cad/HinhTang.cs; file này đọc spec, đếm mặt bằng từng tầng, lấy số liệu bơm, kiểm hết rồi mới vẽ.
// Cách vẽ, nguồn: 07_CAD/01_TRI_THUC_VE/ve/so-do-nguyen-ly.md.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string CC_DAU_PHUN = "SPR_DAU_", CC_OSY = "SPR_VAN_OSY_", CC_TU = "HVT_TU", CC_DRENCHER = "SPR_DRENCHER", CC_ONG = "ONG_DN";
        static readonly string[] CC_CHUA_VE = { CC_DRENCHER, "SPR_VAN_TRAN", "NUOC_TRU" };
        static readonly string[] CC_DAU = { "SPR_DAU_UP", "SPR_DAU_DOWN", "SPR_DAU_SIDE" };

        static void SoDoCcNuoc(GoiSpec g, Dictionary<string, object> o, List<TangSoDo> tang, double k, double h, double cao, Point3d p0)
        {
            BtNapDuLieu(); // trị số quy chuẩn: 03_DU_LIEU/bo_tri_chuong_exit.json
            List<string> bao = new List<string>();
            SoDoCc s = new SoDoCc(); s.DnTreo = (int)BtSo("hn_ong_min"); s.Buoc = Math.Max(h, 12 * cao) / (cao / KyHieuSd.CHU);

            // --- số lượng từng tầng ---
            List<Khu> khu = new List<Khu>();
            List<List<string>> khuTang = tang.Select(t => CcHop(g, t, khu)).ToList();
            CcKiemDe(g, khu);
            KetQua dem = khu.Count == 0 ? null : DemTrongVung(g.Db, g.Tr, g.Ms.Cast<ObjectId>(), g.Dm, khu);
            Dictionary<string, double> tong = new Dictionary<string, double>(), chuaVe = new Dictionary<string, double>();
            List<string> thieu = new List<string>(), trong = new List<string>();
            bool giamAp = false, ctdc = true;
            for (int i = 0; i < tang.Count; i++)
            {
                TangSoDo t = tang[i]; bool tuHop = khuTang[i].Count > 0;
                Dictionary<string, double> sl = tuHop ? CcGop(khuTang[i].Select(x => dem.TheoKhu.ContainsKey(x) ? dem.TheoKhu[x] : new Dictionary<string, double>())) : CcDem(g, t);
                Func<string, double> n = ma => sl.ContainsKey(ma) ? sl[ma] : 0;
                TangCc c = new TangCc(); c.Ten = t.Ten; c.Cot = t.Cot; s.Tang.Add(c);
                c.Len = CcSo(n("SPR_DAU_UP")); c.Xuong = CcSo(n("SPR_DAU_DOWN")); c.Ngang = CcSo(n("SPR_DAU_SIDE")); c.Tu = CcSo(n(CC_TU)); c.Bd = CcSo(n("SPR_VAN_BD")); c.Fs = CcSo(n("SPR_CTDC"));
                c.Osy = CcSo(sl.Where(x => x.Key.StartsWith(CC_OSY)).Sum(x => x.Value)); c.Xk = CcSo(n("SPR_VAN_XK")); c.DhAp = CcSo(n("DH_AP")); c.Tiep = CcSo(n("NUOC_TIEP"));
                foreach (string ma in CC_DAU.Concat(new string[] { CC_DRENCHER })) if (n(ma) > 0) Cong(tong, ma, n(ma));
                foreach (string ma in CC_CHUA_VE) if (n(ma) > 0) Cong(chuaVe, ma, n(ma));
                giamAp |= n("HVT_GIAM_AP") > 0;
                if (c.Dau > 0 && n("SPR_CTDC") == 0) ctdc = false;

                // cỡ mạch vòng: ống từ DN65 dài nhất, không có thì cỡ lớn nhất
                List<KeyValuePair<int, double>> ong = sl.Where(x => x.Key.StartsWith(CC_ONG) && x.Value > 0).Select(x => new KeyValuePair<int, double>(CcDn(x.Key), x.Value)).ToList();
                List<KeyValuePair<int, double>> lon = ong.Where(x => x.Key >= BtSo("hn_ong_min")).ToList();
                c.DnVong = lon.Count > 0 ? lon.OrderByDescending(x => x.Value).First().Key : ong.Count > 0 ? ong.Max(x => x.Key) : 0;

                if (tuHop && c.Dau + c.Tu == 0) trong.Add(t.Ten);
                List<string> th = new List<string>();
                if (c.Dau > 0 && c.DnVong == 0) th.Add("ống (cỡ vòng ghi DN?)");
                if (tuHop && c.Dau > 0 && !sl.Any(x => x.Key.StartsWith(CC_OSY) || x.Key == "SPR_VAN_BUOM_TH")) th.Add("van giám sát");
                if (tuHop && c.Dau > 0 && n("SPR_CTDC") == 0 && c.Bd == 0) th.Add("công tắc dòng chảy hoặc van báo động");
                if (th.Count > 0) thieu.Add(t.Ten + ": " + string.Join(", ", th));
            }
            Dictionary<string, double> ngoai; string chuNgoai = "";
            if (dem != null && dem.TheoKhu.TryGetValue(KHU_NGOAI, out ngoai)) chuNgoai = string.Join(",", CC_DAU.Concat(new string[] { CC_TU, "SPR_VAN_BD" }).Where(m => ngoai.ContainsKey(m)).Select(m => " " + So(ngoai[m]) + " " + m));
            int dau = s.Tang.Sum(t => t.Dau), tu = s.Tang.Sum(t => t.Tu);
            if (dau + tu == 0) throw new System.Exception("không tầng nào có đầu phun (SPR_DAU_*) hay tủ (HVT_TU): kiểm \"hop\", \"dem\"" + (chuNgoai != "" ? "; ngoài mọi khung tầng có" + chuNgoai : "") + CcChuaVe(g, chuaVe));
            if (trong.Count > 0) bao.Add("Khung không có đầu phun, tủ nào: " + string.Join(", ", trong) + " (chỉ vẽ vạch tầng).");
            if (chuNgoai != "") bao.Add("Ngoài mọi khung tầng còn" + chuNgoai + ", không tính vào sơ đồ: nếu không phải ký hiệu của bảng chú thích, mặt bằng khác thì sửa \"hop\".");
            if (tu > 0 && dem != null && !dem.Tong.ContainsKey("NUOC_TIEP")) thieu.Add("cả bản vẽ: họng tiếp nước NUOC_TIEP");
            if (thieu.Count > 0) bao.Add("Mặt bằng chưa có, sơ đồ vẫn vẽ: " + string.Join("; ", thieu) + ".");
            if (chuaVe.Count > 0) bao.Add("Sơ đồ chưa vẽ" + CcChuaVe(g, chuaVe) + ": bổ sung tay.");

            // --- trạm bơm, trục ---
            string nguon; SoLieuBom bom = CcBom(g, o, dau > 0, out nguon);
            s.Truc = CcTruc(g, o, bom, bao);
            if (nguon == "phien" && !CcTrongPhien(khu.Select(CcHopKhu))) bao.Add("Số liệu bơm" + (Lay(o, "truc") == null ? ", trục cấp" : "") + " lấy của so_do_chua_chay tính ở khung khác (Q " + So(bom.Bom.Q) + " l/s, H " + So(bom.Bom.H) + " m, bể " + So(bom.Bom.VBe) + " m³): không chung trạm bơm thì ghi \"bom\", \"truc\".");
            string xa = LayChu(o, "xa", "ONG_DN50").ToUpperInvariant();
            if (xa != "" && (TimMa(g.Dm, xa) == null || !xa.StartsWith(CC_ONG))) throw new System.Exception("\"xa\": " + xa + " không phải mã ống ONG_DN...");
            s.DnXa = xa == "" ? 0 : CcDn(xa);
            if (dau > 0 && !s.BdTang) s.BdTram = Math.Min(s.Truc.Length, s.Tang.Max(t => t.Bd));
            if (bom != null) { s.DatTruc(bom); s.Bom = bom; bao.Add(string.Join(" ", bom.Nhac(dau > 0).ToArray())); }
            else bao.Add("Không có số liệu bơm: không vẽ trạm bơm. Chạy so_do_chua_chay trên bản vẽ này trước, hoặc ghi \"bom\":{\"q\":l/s,\"h\":m,\"be\":m³}.");
            s.GiamAp = giamAp || bom != null && SoLieuBom.CanGiamAp(bom.Bom.H);
            if (bom != null && tu > 0 && dau > 0 && bom.Ra.Exists(r => r.Ten.StartsWith("Ra họng nước"))) bao.Add("Phiên tính khai họng nước mạch riêng: trạm bơm có tuyến ra đó, tủ trên sơ đồ vẫn vẽ vào trục chung, sửa tay.");

            // --- cảnh báo theo tiêu chuẩn ---
            int cum = s.BdTang ? s.Tang.Max(t => t.Dau) : dau; double gioiHan = BtSo(ctdc ? "cc_cum_ctdc" : "cc_cum");
            int vanMb = s.Tang.Sum(t => t.Dau > 0 ? t.Bd : 0); List<string> lech = new List<string>();
            foreach (TangCc t in s.Tang) if (t.Dau > 0 && (s.BdTang ? t.Bd > s.Truc.Length : vanMb > 0 && vanMb != s.BdTram)) lech.Add(t.Ten + ": " + t.Bd);
            if (lech.Count > 0) bao.Add("Số van báo động trên mặt bằng (" + string.Join(", ", lech) + ") khác sơ đồ: " + (s.BdTang ? "mỗi tầng vẽ tối đa một van một trục" : "chưa đủ van ở mọi tầng có đầu phun nên vẽ " + s.BdTram + " van ở trạm bơm") + ". Kiểm lại mặt bằng hoặc sửa tay.");
            int vanCum = s.BdTang ? s.Tang.Where(t => t.Dau == cum).Min(t => t.Bd) : vanMb;
            if (cum > gioiHan && vanCum > 1) bao.Add(cum + " đầu phun, " + vanCum + " van báo động: kiểm từng cụm không quá " + gioiHan + " (" + BtCanCu("cc_cum") + ").");
            else if (cum > gioiHan) bao.Add("Một cụm van báo động đang cấp " + cum + " đầu phun, quá " + gioiHan + " (" + BtCanCu("cc_cum") + (ctdc ? ", đã có công tắc dòng chảy" : ", chưa đủ công tắc dòng chảy") + "): chia thêm cụm, mỗi cụm một so_do.");
            if (dau > 0 && s.Truc.Length == 1) bao.Add("Hệ đầu phun vẽ một trục cấp: TCVN 7336:2021 5.2.24 yêu cầu hai đường cấp, ghi \"truc\" hai mã ống.");
            if (s.Tang.Count(t => t.Tu > 0) >= BtSo("cc_tang_vung")) bao.Add("Nhà từ " + BtSo("cc_tang_vung") + " tầng: họng chờ tiếp nước chia vùng theo chiều cao, mỗi vùng không quá 50 m (" + BtCanCu("cc_tang_vung") + "), sơ đồ vẽ một vùng.");

            List<string> cut = s.Tang.Where(t => s.TuMotNhanh(t) > BtSo("cc_tu_nhanh")).Select(t => t.Ten + ": " + s.TuMotNhanh(t)).ToList();
            if (cut.Count > 0) bao.Add("Số tủ trên một nhánh cụt quá " + BtSo("cc_tu_nhanh") + " (" + BtCanCu("cc_tu_nhanh") + "): " + string.Join(", ", cut) + ". Chia nhánh hoặc nối vòng có van khoá phân đoạn, sơ đồ chỉ vẽ một van.");
            if (dau == 0 && s.Truc.Length == 2 && !s.Tang.Exists(s.HaiNhanh)) bao.Add("Hai trục mà mỗi tầng chỉ một tủ: trục 1 không cấp tủ nào, ghi \"truc\" một mã ống hoặc kiểm số tủ.");

            // --- vẽ ---
            TT_NapMau();
            HinhPhang hinh = HinhBom.Phang(s);
            double tl = cao / KyHieuSd.CHU, tx = p0.X - HinhBom.GocX * tl, ty = p0.Y - HinhBom.GocY * tl;
            double mm = HeSoMet(g.Db) * 1000;
            string khoa = Math.Round(p0.X * mm).ToString("0", CultureInfo.InvariantCulture) + ";" + Math.Round(p0.Y * mm).ToString("0", CultureInfo.InvariantCulture);
            double[] hb = hinh.Hop(), hv = { hb[0] * tl + tx, hb[1] * tl + ty, hb[2] * tl + tx, hb[3] * tl + ty };
            foreach (Khu q in khu)
            {
                double[] x = CcHopKhu(q); if (!CcCat(hv, x)) continue;
                double px = khu.Max(a => CcHopKhu(a)[2]) + p0.X - hv[0] + 20 * cao;
                throw new System.Exception("sơ đồ (" + CcChuHop(g, hv) + ") đè khung tầng (" + CcChuHop(g, x) + "): đặt \"p\" ở [" + CcTron(px - g.Gx) + "," + CcTron(p0.Y - g.Gy) + "]");
            }
            double[] dm = CcDeSoDo(g, hv, khoa);
            if (dm != null) throw new System.Exception("sơ đồ (" + CcChuHop(g, hv) + ") đè sơ đồ, bảng tính đã vẽ (" + CcChuHop(g, dm) + "): đặt \"p\" ở [" + CcTron(dm[2] + p0.X - hv[0] + 20 * cao - g.Gx) + "," + CcTron(p0.Y - g.Gy) + "]");
            int de = CcDemDe(g, hv, khoa); if (de > 0) bao.Add("Sơ đồ (" + CcChuHop(g, hv) + ") đè lên " + de + " đối tượng có sẵn: đổi \"p\".");
            TT_ChepMau(g.Db, hinh);
            hinh.PhongTo(tl * HeSoMet(g.Db));
            Dictionary<string, string> dauX = new Dictionary<string, string> { { "sodo", "phang" }, { "phang", khoa } };
            using (Transaction tr = g.Db.TransactionManager.StartTransaction())
            {
                TT_DamBaoApp(g.Db, tr);
                g.Xoa += TT_XoaTheoDau(g.Db, tr, "phang", khoa);
                if (nguon == "phien") g.Xoa += TT_XoaTheoDau(g.Db, tr, "sodo", "bom"); // hình này đã gồm trạm bơm, bảng bơm của so_do_chua_chay: giữ một
                Extents3d hop; double m = tl * HeSoMet(g.Db);
                g.Ve += TT_VeHinhPhang(g.Db, tr, hinh, p0, cao, dauX, out hop, new double[] { HinhBom.GocX * m, HinhBom.GocY * m });
                MoHop(g, hop);
                tr.Commit();
            }
            if (g.DauSpr == null) g.DauSpr = new Dictionary<string, double>();
            foreach (KeyValuePair<string, double> x in tong) Cong(g.DauSpr, x.Key, x.Value);
            Dictionary<string, object> kq = new Dictionary<string, object> { { "op", "so_do" }, { "he", "spr" }, { "dau", dau }, { "tu", tu }, { "cum", cum }, { "bom", nguon } };
            if (nguon == "phien") { kq["q_ls"] = Math.Round(bom.Bom.Q, 2); kq["h_m"] = Math.Round(bom.Bom.H, 2); kq["be_m3"] = Math.Round(bom.Bom.VBe, 1); }
            if (bom != null) kq["tram"] = TT_TramBom(bom);
            if (bao.Count > 0) kq["canh_bao"] = bao;
            g.KqDoc.Add(kq);
        }

        static int CcSo(double x) { return (int)Math.Round(x); }
        static int CcDn(string ma) { int dn; int.TryParse(ma.Substring(CC_ONG.Length), out dn); return dn; }
        static string CcTron(double x) { return Math.Round(x, 2).ToString(CultureInfo.InvariantCulture); }
        static string CcChuaVe(GoiSpec g, Dictionary<string, double> d) { return string.Join(",", d.Select(x => " " + TimMa(g.Dm, x.Key).ten + " (" + x.Key + "): " + So(x.Value))); }

        // ---------- khung tầng ----------

        /// Các khung ("hop": một hộp hoặc mảng hộp) của một tầng: tên khu trong khu, khung trùng khung đã có thì dùng lại.
        static List<string> CcHop(GoiSpec g, TangSoDo t, List<Khu> khu)
        {
            List<string> ten = new List<string>(); object v = Lay(t.T, "hop"); if (v == null) return ten;
            if (Lay(t.T, "dem") != null) throw new System.Exception(t.Ten + ": ghi \"hop\" hoặc \"dem\", không ghi cả hai");
            IList ds = v as IList;
            if (ds == null || ds.Count == 0) throw new System.Exception(t.Ten + ": \"hop\" phải là [x1,y1,x2,y2] hoặc mảng các hộp như thế");
            foreach (object x in ds[0] is IList ? ds : new List<object> { v })
            {
                double[] h;
                try { h = HopOp(g, new Dictionary<string, object> { { "hop", x } }); } catch (System.Exception ex) { throw new System.Exception(t.Ten + ": " + ex.Message); }
                if (h == null || h[2] - h[0] <= 0 || h[3] - h[1] <= 0) throw new System.Exception(t.Ten + ": \"hop\" rỗng");
                Khu k = khu.Find(q => CcHopKhu(q).SequenceEqual(h));
                if (k == null) { k = new Khu { Ten = khu.Count.ToString(), Dinh = new List<Point2d> { new Point2d(h[0], h[1]), new Point2d(h[2], h[1]), new Point2d(h[2], h[3]), new Point2d(h[0], h[3]) } }; khu.Add(k); }
                if (!ten.Contains(k.Ten)) ten.Add(k.Ten);
            }
            return ten;
        }

        static double[] CcHopKhu(Khu k) { return new double[] { k.Dinh[0].X, k.Dinh[0].Y, k.Dinh[2].X, k.Dinh[2].Y }; }
        static bool CcCat(double[] a, double[] b) { return a[0] < b[2] && b[0] < a[2] && a[1] < b[3] && b[1] < a[3]; }
        static string CcChuHop(GoiSpec g, double[] h) { return string.Join(",", new string[] { CcTron(h[0] - g.Gx), CcTron(h[1] - g.Gy), CcTron(h[2] - g.Gx), CcTron(h[3] - g.Gy) }); }

        /// Hộp của mọi hình sơ đồ, bảng tính máy đã vẽ nếu có nét nào chạm hv; null = trống. Không kể nét khoanh trên mặt bằng và bản cũ cùng chỗ (khoa) sắp bị thay.
        static double[] CcDeSoDo(GoiSpec g, double[] hv, string khoa)
        {
            double[] ra = null; bool cham = false;
            foreach (ObjectId id in g.Ms)
            {
                Entity e = g.Tr.GetObject(id, OpenMode.ForRead) as Entity; if (e == null) continue;
                Dictionary<string, string> xd = TT_DocXData(e); string s, k; if (!xd.TryGetValue("sodo", out s) || s == TT_DAU_MB || xd.TryGetValue("phang", out k) && k == khoa && !TT_LaBanChep(e, xd)) continue;
                Extents3d? x = HopBao(e); if (!x.HasValue) continue;
                double[] h = { x.Value.MinPoint.X, x.Value.MinPoint.Y, x.Value.MaxPoint.X, x.Value.MaxPoint.Y }; cham |= CcCat(hv, h);
                ra = ra == null ? h : new double[] { Math.Min(ra[0], h[0]), Math.Min(ra[1], h[1]), Math.Max(ra[2], h[2]), Math.Max(ra[3], h[3]) };
            }
            return cham ? ra : null;
        }

        /// Số đối tượng có sẵn chạm hộp h, trừ hình cũ cùng khoá (sắp thay) và khung bao trọn hộp (khung tên).
        static int CcDemDe(GoiSpec g, double[] h, string khoa)
        {
            int n = 0;
            foreach (ObjectId id in g.Ms)
            {
                Entity e = g.Tr.GetObject(id, OpenMode.ForRead) as Entity; string v; double[] x; if (e == null) continue; Dictionary<string, string> xd = TT_DocXData(e);
                try { Extents3d b = e.GeometricExtents; x = new double[] { b.MinPoint.X, b.MinPoint.Y, b.MaxPoint.X, b.MaxPoint.Y }; } catch (System.Exception) { continue; } // đường vô hạn, chữ trống
                if (CcCat(h, x) && !(x[0] <= h[0] && x[1] <= h[1] && x[2] >= h[2] && x[3] >= h[3]) && !(xd.TryGetValue("phang", out v) && v == khoa && !TT_LaBanChep(e, xd))) n++;
            }
            return n;
        }

        /// Khung khác nhau mà đè nhau: đầu phun ở phần chung không biết của tầng nào.
        static void CcKiemDe(GoiSpec g, List<Khu> khu)
        {
            for (int i = 0; i < khu.Count; i++) for (int j = 0; j < i; j++)
                if (CcCat(CcHopKhu(khu[i]), CcHopKhu(khu[j]))) throw new System.Exception("hai khung tầng đè nhau: (" + CcChuHop(g, CcHopKhu(khu[j])) + ") và (" + CcChuHop(g, CcHopKhu(khu[i])) + "), sửa \"hop\"");
        }

        // ---------- số lượng ----------

        /// Nhiều tờ của một tầng: đầu phun cộng; tủ, van, ống vẽ lại trên mỗi tờ nên lấy số lớn nhất.
        static Dictionary<string, double> CcGop(IEnumerable<Dictionary<string, double>> to)
        {
            Dictionary<string, double> kq = new Dictionary<string, double>();
            foreach (Dictionary<string, double> d in to)
                foreach (KeyValuePair<string, double> x in d)
                    if (x.Key.StartsWith(CC_DAU_PHUN) || x.Key == CC_DRENCHER) Cong(kq, x.Key, x.Value);
                    else kq[x.Key] = Math.Max(kq.ContainsKey(x.Key) ? kq[x.Key] : 0, x.Value);
            return kq;
        }

        /// "dem" {mã: số} chép từ kết quả đếm của mặt bằng; mã hệ khác không dùng tới.
        static Dictionary<string, double> CcDem(GoiSpec g, TangSoDo t)
        {
            Dictionary<string, double> kq = new Dictionary<string, double>(); object o = Lay(t.T, "dem"); if (o == null) return kq;
            Dictionary<string, object> dem = o as Dictionary<string, object>;
            if (dem == null) throw new System.Exception(t.Ten + ": \"dem\" phải là {mã: số}");
            foreach (KeyValuePair<string, object> kv in dem)
            {
                VatTu v = TimMa(g.Dm, kv.Key);
                if (v == null) throw new System.Exception(t.Ten + ": mã không có trong danh mục: " + kv.Key);
                double sl = D(kv.Value, kv.Key);
                if (sl <= 0) throw new System.Exception(t.Ten + ": " + kv.Key + " phải > 0");
                Cong(kq, v.ma, sl);
            }
            return kq;
        }

        // ---------- bơm, trục ----------

        /// Số liệu trạm bơm: "bom" của spec, không có thì phiên thủy lực của chính bản vẽ này; null = không có.
        static SoLieuBom CcBom(GoiSpec g, Dictionary<string, object> o, bool coDau, out string nguon)
        {
            object v = Lay(o, "bom"); nguon = "khong";
            if (v != null)
            {
                Dictionary<string, object> b = v as Dictionary<string, object>; DauVaoMang dv = new DauVaoMang(); nguon = "spec";
                if (b == null) throw new System.Exception("\"bom\" phải là {\"q\": l/s, \"h\": m, \"be\": m³}");
                dv.QBomChon = LaySo(b, "q", 0); dv.HBomChon = LaySo(b, "h", 0); dv.VBeChon = LaySo(b, "be", 0);
                if (dv.QBomChon <= 0 || dv.HBomChon <= 0 || dv.VBeChon < 0) throw new System.Exception("\"bom\": \"q\" (l/s), \"h\" (m) phải > 0, \"be\" (m³) không âm");
                string dp = LayChu(b, "du_phong", "diesel").ToLowerInvariant(), cho = LayChu(b, "cho_be", "duoi").ToLowerInvariant(), hang = LayChu(b, "hang", "").ToUpperInvariant();
                if (dp != "diesel" && dp != "dien") throw new System.Exception("\"bom\": \"du_phong\" là \"diesel\" hoặc \"dien\"");
                if (cho != "duoi" && cho != "ngang") throw new System.Exception("\"bom\": \"cho_be\" là \"duoi\" (bể thấp hơn bơm) hoặc \"ngang\" (bể ngang, cao hơn bơm)");
                string gio = hang == "" || hang == "A" || hang == "B" || hang == "C" ? "gio_phuc_hoi_abc" : hang == "D" || hang == "E" ? "gio_phuc_hoi_de" : hang == "DAN_CU" ? "gio_phuc_hoi_dan_cu" : null;
                if (gio == null) throw new System.Exception("\"bom\": \"hang\" là \"A\"..\"E\", hoặc \"dan_cu\" (khu dân cư đến 5 000 người, nông nghiệp)");
                dv.DuPhongDien = dp == "dien"; dv.ChoBe = cho; dv.GioPhucHoi = Bang7336.Nguong(gio); dv.GioDau = LaySo(b, "gio_dau", dv.GioDau); dv.KwDiesel = LaySo(b, "kw", double.NaN);
                if (!(dv.GioDau > 0) || dv.KwDiesel <= 0) throw new System.Exception("\"bom\": \"gio_dau\" (giờ), \"kw\" (công suất động cơ diesel) phải > 0");
                dv.QBu = LaySo(b, "q_bu", double.NaN); dv.HBu = LaySo(b, "h_bu", double.NaN); if (dv.QBu <= 0 || dv.HBu <= 0) throw new System.Exception("\"bom\": \"q_bu\" (l/s), \"h_bu\" (m) phải > 0");
                dv.DnCapBe = CcDnTram(b, "dn_cap_be"); dv.DnTiep = CcDnTram(b, "dn_tiep"); dv.DnThu = CcDnTram(b, "dn_thu");
                if (Lay(b, "bu") != null) dv.BomBu = LayCo(b, "bu", true) ? "co" : "khong";
                KetQuaMang kq = new KetQuaMang(); kq.ChiHong = !coDau; // hệ chỉ có họng nước: trạm 2 bơm
                return SoLieuBom.Tu(new MangOng(), kq, dv);
            }
            if (!TT_CungBanVe(g.Doc) || PhienThuyLuc.Mang == null || PhienThuyLuc.DauVao == null || PhienThuyLuc.KetQua == null || PhienThuyLuc.KetQua.Loi.Count > 0) return null;
            nguon = "phien"; return SoLieuBom.Tu(PhienThuyLuc.Mang, PhienThuyLuc.KetQua, PhienThuyLuc.DauVao);
        }

        static int CcDnTram(Dictionary<string, object> b, string khoa)
        {
            double dn = LaySo(b, khoa, 0);
            if (Lay(b, khoa) != null && Array.IndexOf(ThamSoTl.DN_TRAM, dn.ToString(CultureInfo.InvariantCulture)) < 0) throw new System.Exception("\"bom\": \"" + khoa + "\" là một trong các DN " + string.Join(", ", ThamSoTl.DN_TRAM.Skip(1)));
            return (int)dn;
        }

        /// Khung đã tính của phiên thủy lực chạm ít nhất một khung trong hop; phiên tính cả bản vẽ hoặc không có khung để so thì coi là có.
        static bool CcTrongPhien(IEnumerable<double[]> hop) { List<double[]> h = hop.ToList(); return h.Count == 0 || PhienThuyLuc.DuLieu.Tang.Exists(t => t.Khung == null || h.Exists(x => CcCat(x, t.Khung))); }

        /// DN từng trục cấp: "truc", không có thì các tuyến ra trục đã biết cỡ của phiên, không nữa thì một trục DN100 kèm cảnh báo.
        static int[] CcTruc(GoiSpec g, Dictionary<string, object> o, SoLieuBom bom, List<string> bao)
        {
            object ot = Lay(o, "truc"); List<int> dn = new List<int>();
            if (ot != null)
                foreach (object x in DS(ot, "truc"))
                {
                    string ma = Convert.ToString(x, CultureInfo.InvariantCulture).ToUpperInvariant(); VatTu ong = TimMa(g.Dm, ma);
                    if (ong == null || ong.loai != "tuyen" || !ma.StartsWith(CC_ONG)) throw new System.Exception("\"truc\": " + ma + " không phải mã ống ONG_DN...");
                    if (TimMa(g.Dm, CC_OSY + ma.Substring(4)) == null) throw new System.Exception("danh mục không có van OS&Y cho trục " + ma + " (có SPR_VAN_OSY_DN50..DN200)");
                    dn.Add(CcDn(ma));
                }
            else if (bom != null) dn = bom.Ra.Where(r => r.Truc && !r.TuChon).Select(r => r.Dn).ToList();
            if (ot != null && dn.Count == 0) throw new System.Exception("\"truc\" rỗng");
            if (dn.Count > 2) throw new System.Exception((ot != null ? "\"truc\" có " : "phiên tính có ") + dn.Count + " trục cấp, sơ đồ vẽ nhiều nhất 2: ghi \"truc\" một hoặc hai mã ống, cụm khác vẽ bằng so_do riêng");
            if (dn.Count == 0) { dn.Add(100); bao.Add("Chưa biết cỡ trục cấp: vẽ một trục DN100, ghi \"truc\" cho đúng."); }
            return dn.ToArray();
        }
    }
}
