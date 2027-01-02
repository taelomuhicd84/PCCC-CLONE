// Thao tác spec "cum_van": cụm van ở đầu cấp nước một tầng, nhánh họng tiếp nước, đồng hồ áp và van xả khí ở đầu phun xa nhất. Ống đọc và nối bằng hàm của HongNuoc.cs.
// Tính và kiểm hết rồi mới xoá thứ nó vẽ lần trước: có lỗi thì bản vẽ còn nguyên. Trị số: 03_DU_LIEU/bo_tri_chuong_exit.json (cv_*). C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.DoRoi;
using TKPCCC.TinhToan.ThuyLuc;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string CV_DAU = "cum_van", CV_OSY = "SPR_VAN_OSY_DN", CV_BD = "SPR_VAN_BD", CV_FS = "SPR_CTDC", CV_1C = "HVT_VAN_1C", CV_TIEP = "NUOC_TIEP", CV_AP = "DH_AP", CV_XK = "SPR_VAN_XK";
        static readonly string[] CV_MA = new string[] { CV_BD, CV_FS, CV_1C, CV_TIEP, CV_AP, CV_XK }.Concat(new int[] { 50, 65, 80, 100, 125, 150, 200 }.Select(d => CV_OSY + d)).ToArray();

        /// Một ký hiệu trên ống: (Ax, Ay) điểm của ký hiệu nằm trên ống, Lui / Toi: nó chiếm bao nhiêu mét ống trước, sau điểm đó; Phi: góc thêm vào hướng ống; Lat: lật 180 độ được (ký hiệu không có chiều).
        class CvMon { public string Ma; public BtCo Co; public double Ax, Ay, Lui, Toi, Phi, X, Y, Goc; public bool Lat; }
        /// Một đoạn thẳng trên đường từ nguồn vào mạng, theo chiều nước.
        class CvDoan { public HnOng O; public double[] A, B; public double L { get { return TinhDoRoi.Cach(A, B); } } public double[] Tai(double s) { double l = L; return new double[] { A[0] + (B[0] - A[0]) * s / l, A[1] + (B[1] - A[1]) * s / l }; } }
        class CvDuong { public double[] P; public List<CvDoan> Di = new List<CvDoan>(); public List<CvMon> Mon = new List<CvMon>(); public int I; public double S0, S1; }

        static void OpCumVan(GoiSpec g, Dictionary<string, object> o)
        {
            HnPhaiModel(g); BtNapDuLieu(); double[] hop = HopOp(g, o); if (hop == null) throw new System.Exception("cum_van cần \"hop\": khung của một tầng, gồm cả chỗ \"nguon\"");
            if (Lay(o, "nguon") == null) throw new System.Exception("cum_van cần \"nguon\": 1 hoặc 2 điểm đầu ống cấp nước vào tầng, như ở thao tác tuyen; điểm 1 là đường có van báo động");
            List<Point3d> ng = DsP(g, Lay(o, "nguon"), "nguon"); string kieu = LayChu(o, "kieu", "av"); if (ng.Count < 1 || ng.Count > 2) throw new System.Exception("cum_van: \"nguon\" có 1 hoặc 2 điểm");
            if (kieu != "av" && kieu != "fs") throw new System.Exception("cum_van: \"kieu\" là \"av\" (van báo động) hoặc \"fs\" (công tắc dòng chảy)");
            double m = HeSoMet(g.Db), khe = BtSo("cv_khe"); HnMb k = HnGom(g, hop, hop[0] * m, hop[1] * m, CV_DAU); List<string> bao = new List<string>(); List<CvDuong> duong = new List<CvDuong>();
            for (int i = 0; i < ng.Count; i++)
            {
                CvDuong d = CvDi(k, new double[] { ng[i].X * m - k.Gx, ng[i].Y * m - k.Gy }); if (duong.Exists(x => x.Di[0].O == d.Di[0].O && TinhDoRoi.Cach(x.Di[0].A, d.Di[0].A) < HN_CHAM)) throw new System.Exception("cum_van: hai điểm \"nguon\" trúng cùng một đầu ống " + k.O(d.Di[0].A[0], d.Di[0].A[1]));
                duong.Add(d); CvXep(k, d, kieu == "fs" ? new string[] { CV_OSY, CV_FS } : i == 0 ? new string[] { CV_OSY, CV_BD, CV_OSY } : new string[] { CV_OSY, CV_1C }, khe, bao);
            }
            if (ng.Count == 1) bao.Add("chỉ có một đường cấp: cụm thiết bị sprinkler phải có 2 đường cấp (" + BtCanCu("cv_hai_duong") + ")");
            // Họng tiếp nước
            List<double[]> tiep = null; CvMon tn = null, mc = null; int dnTiep = 0;
            if (Lay(o, "tiep_nuoc") == null) bao.Add("chưa có \"tiep_nuoc\": hệ thống phải có họng chờ nối ống mềm của xe chữa cháy (" + BtCanCu("cv_tiep_nuoc") + ")");
            else
            {
                Point3d p = DsP(g, Lay(o, "tiep_nuoc"), "tiep_nuoc")[0]; CvDuong d = duong[duong.Count - 1]; CvDoan s = d.Di[d.I]; dnTiep = s.O.Dn; tn = CvMonOng(g, CV_TIEP); tn.X = p.X * m - k.Gx; tn.Y = p.Y * m - k.Gy;
                BtKhoi h = new BtKhoi { X = tn.X + (tn.Co.X0 + tn.Co.X1) / 2, Y = tn.Y + (tn.Co.Y0 + tn.Co.Y1) / 2, Ux = 1, A = tn.Co.A, B = tn.Co.B, T = CV_TIEP };
                List<HnOng> sau = new List<HnOng>(); double du = s.L - d.S1 - khe; double[] a = s.Tai(Math.Min(s.L, d.S1 + khe)); if (du > 0.1) sau.Add(new HnOng { X1 = a[0], Y1 = a[1], X2 = s.B[0], Y2 = s.B[1], Dn = dnTiep });
                sau.AddRange(d.Di.Skip(d.I + 1).Select(x => x.O)); sau.AddRange(k.Ong.Where(x => x.Dn >= dnTiep && !duong.Exists(y => y.Di.Exists(z => z.O == x))));
                int cat; mc = CvMonOng(g, CV_1C); double can = mc.Lui + mc.Toi + 2 * khe; tiep = HnNoi(k, null, h, sau, x => 0, can, out cat);
                if (tiep == null) throw new System.Exception("cum_van: không nối được \"tiep_nuoc\" " + k.O(tn.X, tn.Y) + " vào ống sau cụm van: cần một đoạn thẳng dài " + SoVn.VietGon(can, 1) + " m cho van một chiều, dời điểm ra xa ống hơn");
                if (cat > 0) bao.Add("nhánh họng tiếp nước " + k.O(tn.X, tn.Y) + " cắt ngang ống khác: bộ tính thủy lực coi chỗ cắt là chỗ nối, dời \"tiep_nuoc\" hoặc sửa tay");
                int j = Enumerable.Range(0, tiep.Count - 1).OrderByDescending(i => Math.Round(TinhDoRoi.Cach(tiep[i], tiep[i + 1]), 2)).First(); CvDoan r = new CvDoan { A = tiep[j], B = tiep[j + 1] }; CvDat(k, mc, r, Math.Min(r.L / 2, 1)); // gần họng, đỡ rơi vào tường ngoài
            }
            List<CvMon> cuoi = new List<CvMon>(); Dictionary<string, object> xa = CvXa(g, o, k, hop, duong, cuoi, bao);
            int thay = HnXoa(g, hop, CV_DAU); List<object> dat = new List<object>(); // từ đây mới động vào bản vẽ
            if (tiep != null) HnVeOng(k, tiep, dnTiep, CV_DAU);
            List<CvMon> tat = duong.SelectMany(d => d.Mon).Concat(cuoi).ToList(); if (tiep != null) { tat.Add(mc); tat.Add(tn); }
            foreach (CvMon x in tat)
            {
                Entity e = (Entity)g.Tr.GetObject(ChenThietBi(g.Db, g.Tr, x.Co.V, k.W(x.X, x.Y), 0.001 / m, x.Goc), OpenMode.ForWrite); g.Ve++; Extents3d? b = HopBao(e); if (b.HasValue) { MoHop(g, b.Value); k.Tb.Add(new HnTb { Ma = x.Ma, X = x.X, Y = x.Y, Goc = x.Goc, K = HnKhoi(b.Value, m, k.Gx, k.Gy) }); }
                TT_GhiXData(g.Db, g.Tr, e, new Dictionary<string, string> { { CV_DAU, "1" } }); dat.Add(new Dictionary<string, object> { { "ma", x.Ma }, { "p", k.Ra(x.X, x.Y) }, { "goc", Math.Round(x.Goc * 180 / Math.PI, 1) } });
            }
            if (tiep != null) HnChuCanh(k, k.Tb[k.Tb.Count - 1].K, "HỌNG TIẾP NƯỚC", DamBaoLayer(g.Db, g.Tr, LAYER_NHAN, 7), CV_DAU, "1"); // bộ tính thủy lực nhận họng tiếp nước bằng chữ này
            bao.Add("nhà có cả sprinkler và họng nước trong nhà phải có họng lấy nước cho xe chữa cháy (" + BtCanCu("cv_lay_nuoc") + "): đặt NUOC_LAY bằng thao tác dat");
            g.KqDoc.Add(new Dictionary<string, object> { { "op", "cum_van" }, { "dat", dat }, { "thay", thay }, { "xa", xa }, { "canh_bao", bao.Distinct().ToList() } });
        }

        static CvMon CvMonOng(GoiSpec g, string ma)
        {
            BtCo c = BtLayCo(g, ma); CvMon x = new CvMon { Ma = ma, Co = c, Lui = -c.X0, Toi = c.X1, Lat = ma.StartsWith(CV_OSY, StringComparison.Ordinal) || ma == CV_FS };
            if (ma == CV_BD) { double[] p = CvChan(g, ma); x.Ax = p[0]; x.Ay = p[1]; x.Lui = 0; x.Toi = c.Y1 - p[1]; x.Phi = -Math.PI / 2; } // ký hiệu vẽ trên ống đứng, nước vào ở chân
            return x;
        }

        /// Chân ký hiệu, m: điểm thấp nhất của nét; nhiều điểm cùng thấp thì lấy giữa.
        static double[] CvChan(GoiSpec g, string ma)
        {
            double tl; List<Point3d> d = new List<Point3d>();
            foreach (ObjectId id in (BlockTableRecord)g.Tr.GetObject(KL_Khoi(g.Db, g.Tr, ma, out tl), OpenMode.ForRead)) { Curve c = g.Tr.GetObject(id, OpenMode.ForRead) as Curve; if (c == null || c.Closed) continue; d.Add(c.StartPoint); d.Add(c.EndPoint); }
            if (d.Count == 0) return new double[] { 0, 0 };
            double y = d.Min(p => p.Y); List<Point3d> t = d.FindAll(p => p.Y < y + 1e-3); return new double[] { (t.Min(p => p.X) + t.Max(p => p.X)) / 2 * 0.001 * tl, y * 0.001 * tl };
        }

        /// Đường nước chảy từ đầu ống gần p nhất vào mạng, tới chỗ rẽ đầu tiên (ống cùng cỡ trở lên nối vào, hoặc hết ống).
        static CvDuong CvDi(HnMb k, double[] p)
        {
            double bat = BtSo("cv_bat"); string noi = k.O(p[0], p[1]);
            var dau = k.Ong.SelectMany(q => new[] { new { O = q, P = new double[] { q.X1, q.Y1 }, D = q.D1 }, new { O = q, P = new double[] { q.X2, q.Y2 }, D = q.D2 } }).Where(x => x.D && TinhDoRoi.Cach(x.P, p) <= bat && !k.Ong.Exists(q => q != x.O && CvCham(q, x.P))).OrderBy(x => TinhDoRoi.Cach(x.P, p)).FirstOrDefault();
            if (dau == null) throw new System.Exception("cum_van: \"nguon\" " + noi + " không trúng đầu ống nào trong " + SoVn.VietGon(bat, 1) + " m: lấy đúng đầu hở của ống cấp nước");
            CvDuong d = new CvDuong { P = p }; HnOng o = dau.O; double[] a = dau.P;
            while (true)
            {
                double[] b = TinhDoRoi.Cach(a, new double[] { o.X1, o.Y1 }) < HN_CHAM ? new double[] { o.X2, o.Y2 } : new double[] { o.X1, o.Y1 }; CvDoan s = new CvDoan { O = o, A = a, B = b }; double l = s.L; d.Di.Add(s);
                double re = k.Ong.Where(q => q != o && q.Dn >= o.Dn && !d.Di.Exists(x => x.O == q)).Select(q => HnGap(a, b, q)).Where(z => z > HN_CHAM && z < l - HN_CHAM).DefaultIfEmpty(double.NaN).Min(); if (!double.IsNaN(re)) { s.B = s.Tai(re); break; }
                List<HnOng> sau = k.Ong.FindAll(q => q != o && CvCham(q, b)); if (sau.Count != 1 || d.Di.Exists(x => x.O == sau[0]) || TinhDoRoi.Cach(b, new double[] { sau[0].X1, sau[0].Y1 }) > HN_CHAM && TinhDoRoi.Cach(b, new double[] { sau[0].X2, sau[0].Y2 }) > HN_CHAM) break;
                o = sau[0]; a = b;
            }
            return d;
        }
        static bool CvCham(HnOng q, double[] p) { return BtToiDoan((q.X1 + q.X2) / 2, (q.Y1 + q.Y2) / 2, (q.X2 - q.X1) / q.L, (q.Y2 - q.Y1) / q.L, q.L / 2, p[0], p[1]) <= HN_CHAM; }

        /// Tìm đoạn thẳng trống đầu tiên đủ dài cho cả cụm, tính chỗ từng van. Van cùng loại người dùng đã đặt trên đường này thì giữ, không đặt thêm.
        static void CvXep(HnMb k, CvDuong d, string[] ma, double khe, List<string> bao)
        {
            List<HnTb> co = k.Tb.FindAll(t => CV_MA.Contains(t.Ma) && d.Di.Exists(s => CvCham(new HnOng { X1 = s.A[0], Y1 = s.A[1], X2 = s.B[0], Y2 = s.B[1] }, new double[] { t.X, t.Y }) || t.Ma == CV_BD && BtCham(t.K, HnKhoi(new HnOng { X1 = s.A[0], Y1 = s.A[1], X2 = s.B[0], Y2 = s.B[1] }), 0))), du = co.ToList();
            List<string> can = new List<string>(); foreach (string x in ma) { HnTb t = du.Find(y => y.Ma.StartsWith(x, StringComparison.Ordinal)); if (t == null) can.Add(x); else du.Remove(t); }
            string dau = k.O(d.Di[0].A[0], d.Di[0].A[1]);
            if (co.Count > 0) bao.Add("đường nguồn " + dau + " đã có " + co.Count + " van đặt tay: máy giữ nguyên, chỉ thêm cái còn thiếu; soát lại thứ tự và cỡ van");
            List<string> truoc = new List<string>(); double dai = 0;
            for (int i = 0; i < d.Di.Count; i++)
            {
                CvDoan s = d.Di[i]; double l = s.L; List<double[]> ban = new List<double[]> { new double[] { l, l } }; // khúc ống đã có thứ khác
                foreach (HnOng q in k.Ong.Where(q => q != s.O)) { double z = HnGap(s.A, s.B, q); if (!double.IsNaN(z)) ban.Add(new double[] { z, z, z > HN_CHAM && z < l - HN_CHAM ? 1 : 0 }); }
                HnOng thang = new HnOng { X1 = s.A[0], Y1 = s.A[1], X2 = s.B[0], Y2 = s.B[1] }; double ux = (s.B[0] - s.A[0]) / l, uy = (s.B[1] - s.A[1]) / l;
                foreach (HnTb t in k.Tb.Where(t => BtCham(t.K, HnKhoi(thang), 0))) { double z = (t.K.X - s.A[0]) * ux + (t.K.Y - s.A[1]) * uy, r = t.K.A * Math.Abs(ux) + t.K.B * Math.Abs(uy); ban.Add(new double[] { z - r, z + r }); }
                List<CvMon> mon = new List<CvMon>(); double tong = khe;
                foreach (string x in can)
                {
                    string t = x == CV_OSY ? x + s.O.Dn : x; if (TimMa(k.G.Dm, t) == null || !CV_MA.Contains(t)) { mon = null; break; }
                    CvMon y = CvMonOng(k.G, t); mon.Add(y); tong += y.Lui + y.Toi + khe;
                }
                if (mon == null) throw new System.Exception("cum_van: không có van OS&Y cỡ DN" + s.O.Dn + " cho ống ở " + k.O(s.A[0], s.A[1]) + " (chỉ có DN50 tới DN200): sửa cỡ ống hoặc đặt van tay");
                double tu = 0;
                foreach (double[] b in ban.OrderBy(b => b[0]))
                {
                    if (b[0] - tu >= tong - 1e-6 || can.Count == 0)
                    {
                        double z = tu + khe; d.I = i; d.S0 = tu; foreach (CvMon y in mon) { CvDat(k, y, s, z + y.Lui); z += y.Lui + y.Toi + khe; }
                        d.S1 = z - khe; d.Mon = mon;
                        for (int j = i; j < d.Di.Count; j++) foreach (HnTb t in co) // cụm van hết ở van cuối cùng, kể cả van đặt tay ở đoạn ống sau
                        {
                            CvDoan r = d.Di[j]; if (!BtCham(t.K, HnKhoi(new HnOng { X1 = r.A[0], Y1 = r.A[1], X2 = r.B[0], Y2 = r.B[1] }), 0)) continue;
                            double rx = (r.B[0] - r.A[0]) / r.L, ry = (r.B[1] - r.A[1]) / r.L, v = Math.Min(r.L, (t.K.X - r.A[0]) * rx + (t.K.Y - r.A[1]) * ry + t.K.A * Math.Abs(rx) + t.K.B * Math.Abs(ry)); if (j > d.I || v > d.S1) { d.I = j; d.S1 = v; }
                        }
                        if (truoc.Count > 0) bao.Add("có ống nối vào trước cụm van ở " + BtGon(truoc) + ": ống tới tủ họng nước phải lấy nước SAU cụm van (" + BtCanCu("hn_ong_min") + ")");
                        return;
                    }
                    if (b.Length > 2 && b[2] > 0) { double[] q = s.Tai(b[0]); truoc.Add(k.O(q[0], q[1])); }
                    dai = Math.Max(dai, b[0] - tu); tu = Math.Max(tu, b[1]);
                }
                if (i == d.Di.Count - 1) throw new System.Exception("cum_van: đường nguồn " + dau + " không có đoạn ống thẳng, trống nào dài " + SoVn.VietGon(tong, 1) + " m cho cụm van (dài nhất " + SoVn.VietGon(dai, 1) + " m): kéo dài ống trước chỗ rẽ rồi gọi lại");
            }
        }

        /// Tính điểm chèn, góc để điểm (Ax, Ay) của ký hiệu nằm trên đoạn s cách đầu z m. Ký hiệu không có chiều thì chọn phía ít đè, ưu tiên chữ đọc được.
        static void CvDat(HnMb k, CvMon x, CvDoan s, double z)
        {
            double[] q = s.Tai(z); double h = Math.Atan2(s.B[1] - s.A[1], s.B[0] - s.A[0]); if (x.Lat && (h > Math.PI / 2 + 0.01 || h <= -Math.PI / 2 + 0.01)) h += h > 0 ? -Math.PI : Math.PI;
            List<BtKhoi> can = k.Chu.Concat(k.Tb.Select(t => t.K)).Concat(k.Ong.Where(o => double.IsNaN(HnGap(s.Tai(Math.Max(0, z - 0.02)), s.Tai(Math.Min(s.L, z + 0.02)), o))).Select(HnKhoi)).ToList();
            double tot = double.MaxValue;
            foreach (double g in x.Lat ? new double[] { h, h + Math.PI } : new double[] { h })
            {
                double a = g + x.Phi, c = Math.Cos(a), n = Math.Sin(a), px = q[0] - c * x.Ax + n * x.Ay, py = q[1] - n * x.Ax - c * x.Ay, mx = (x.Co.X0 + x.Co.X1) / 2, my = (x.Co.Y0 + x.Co.Y1) / 2;
                BtKhoi b = new BtKhoi { X = px + c * mx - n * my, Y = py + n * mx + c * my, Ux = c, Uy = n, A = x.Co.A, B = x.Co.B }; int de = can.Count(y => BtCham(b, y, 0)); if (de >= tot) continue;
                tot = de; x.X = px; x.Y = py; x.Goc = Math.Atan2(n, c);
            }
        }

        /// Đầu phun xa nhất theo đường ống: đồng hồ áp rồi van xả khí trên nhịp ống cuối. Nút cao hơn nó quá 0,3 m thì thêm van xả khí ở nút cao nhất. null = mạng không có đầu phun.
        static Dictionary<string, object> CvXa(GoiSpec g, Dictionary<string, object> o, HnMb k, double[] hop, List<CvDuong> duong, List<CvMon> ra, List<string> bao)
        {
            DuLieuQuet dq = TT_QuetMangOng(g.Db, g.Tr, new List<TangQuet> { new TangQuet { Ten = "", GocX = hop[0], GocY = hop[1], Khung = hop } }, k.M, new Dictionary<string, string>());
            List<double[]> ng = duong.Select(d => new double[] { d.Di[0].A[0], d.Di[0].A[1], 0 }).ToList(); dq.Nguon = ng[0]; dq.NguonThem = ng.Skip(1).ToList();
            MangOng m = DungDoThi.Dung(dq, DauVaoMang.MacDinhQuet()); double[] d1 = m.NutNguon < 0 ? null : VungTinh.KhoangCachDuongOng(m, m.NutNguon); Func<NutMang, bool> toi = n => d1[n.Id] < 1e6; List<NutMang> dau = d1 == null ? new List<NutMang>() : m.Nut.FindAll(n => n.Loai == LoaiNut.DauPhun && toi(n));
            if (dau.Count == 0) { bao.Add("không thấy đầu phun nào nối với \"nguon\" trong \"hop\": chưa đặt đồng hồ áp, van xả khí ở đầu xa nhất"); return null; }
            NutMang x = dau.OrderByDescending(n => Math.Round(d1[n.Id], 3)).First();
            if (Lay(o, "xa") != null)
            {
                Point3d p = DsP(g, Lay(o, "xa"), "xa")[0]; double[] q = { p.X * k.M - k.Gx, p.Y * k.M - k.Gy }; NutMang y = dau.OrderBy(n => TinhDoRoi.Cach(q, new double[] { n.X, n.Y })).First();
                if (TinhDoRoi.Cach(q, new double[] { y.X, y.Y }) > BtSo("cv_bat")) throw new System.Exception("cum_van: \"xa\" " + k.O(q[0], q[1]) + " không trúng đầu phun nào nối với nguồn"); x = y;
            }
            CvDoan s = CvNhip(m, d1, x); if (s == null) { bao.Add("đầu phun " + k.O(x.X, x.Y) + " không có nhịp ống trên mặt bằng: tự đặt đồng hồ áp, van xả khí"); return null; }
            double b = Math.Min(0.6, s.L / 3); CvMon ap = CvDung(g, k, CV_AP, s, b), xk = CvDung(g, k, CV_XK, s, 2 * b); ra.Add(ap); ra.Add(xk);
            NutMang cao = m.Nut.Where(n => toi(n) && (n.Loai == LoaiNut.Thuong || n.Loai == LoaiNut.DauPhun)).OrderByDescending(n => Math.Round(n.Z, 3)).ThenByDescending(n => d1[n.Id]).First();
            if (cao.Z > x.Z + 0.3) { CvDoan c = CvNhip(m, d1, cao); if (c == null) bao.Add("ống cao nhất ở " + k.O(cao.X, cao.Y) + ": tự đặt van xả khí (" + BtCanCu("cv_xa") + ")"); else ra.Add(CvDung(g, k, CV_XK, c, Math.Min(0.3, c.L / 3))); }
            if (dq.Noc.Count == 0) bao.Add("chưa khai đường nóc mái nên máy coi ống cùng một cao độ: van xả khí phải ở điểm cao nhất (" + BtCanCu("cv_xa") + "), soát lại");
            return new Dictionary<string, object> { { "p", k.Ra(x.X, x.Y) }, { "m", Math.Round(d1[x.Id], 1) } };
        }

        /// Nhịp ống từ nút n ngược về nguồn, A ở n; bỏ các khúc ngắn hơn 0,3 m (ống nhánh xuống đầu phun). null = không có.
        static CvDoan CvNhip(MangOng m, double[] d, NutMang n)
        {
            for (int lan = 0; lan < 6; lan++)
            {
                NutMang t = n.Ke.Select(i => m.Doan.Find(x => x.Id == i)).Where(x => x != null && x.Khoa != MangOng.KHOA_NGUON_AO).Select(x => m.Nut.Find(y => y.Id == (x.Tu == n.Id ? x.Toi : x.Tu))).Where(y => d[y.Id] < d[n.Id]).OrderBy(y => d[y.Id]).FirstOrDefault(); if (t == null) return null;
                CvDoan s = new CvDoan { A = new double[] { n.X, n.Y }, B = new double[] { t.X, t.Y } }; if (s.L >= 0.3) return s; n = t;
            }
            return null;
        }

        /// Ký hiệu đứng có chân trên ống (đồng hồ áp, van xả khí) cách đầu đoạn z m.
        static CvMon CvDung(GoiSpec g, HnMb k, string ma, CvDoan s, double z) { double[] p = CvChan(g, ma); CvMon x = new CvMon { Ma = ma, Co = BtLayCo(g, ma), Ax = p[0], Ay = p[1], Lat = true }; CvDat(k, x, s, z); return x; }
    }
}
