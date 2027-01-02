// Thao tác spec "cum_van": cụm van ở đầu cấp nước một tầng, nhánh họng tiếp nước, ống xả ở nút ống chính xa nhất, đồng hồ áp và van xả khí ở đầu phun chủ đạo (chưa tính thủy lực thì ở đầu phun xa nhất; so_do_chua_chay tính xong thì dời về đúng đầu chủ đạo). Ống đọc và nối bằng hàm của HongNuoc.cs.
// Tính và kiểm hết rồi mới xoá thứ nó vẽ lần trước: có lỗi thì bản vẽ còn nguyên. Trị số: 03_DU_LIEU/bo_tri_chuong_exit.json (cv_*). C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.DoRoi;
using TKPCCC.TinhToan.MoPhong;
using TKPCCC.TinhToan.ThuyLuc;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string CV_DAU = "cum_van", CV_OSY = "SPR_VAN_OSY_DN", CV_BD = "SPR_VAN_BD", CV_FS = "SPR_CTDC", CV_1C = "HVT_VAN_1C", CV_TIEP = "NUOC_TIEP", CV_AP = "DH_AP", CV_XK = "SPR_VAN_XK", CV_CHAN = "HVT_VAN_CHAN", CV_O_DAU = "xa"; // CV_O_DAU: trị XData của thứ đặt theo đầu phun chủ đạo
        static readonly string[] CV_MA = new string[] { CV_BD, CV_FS, CV_1C, CV_TIEP, CV_AP, CV_XK }.Concat(new int[] { 50, 65, 80, 100, 125, 150, 200 }.Select(d => CV_OSY + d)).ToArray();

        /// Một ký hiệu trên ống: (Ax, Ay) điểm của ký hiệu nằm trên ống, Lui / Toi: nó chiếm bao nhiêu mét ống trước, sau điểm đó; Phi: góc thêm vào hướng ống; Lat: lật 180 độ được (ký hiệu không có chiều).
        class CvMon { public string Ma; public BtCo Co; public double Ax, Ay, Lui, Toi, Phi, X, Y, Goc; public bool Lat; public BtKhoi K; }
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
                int cat; mc = CvMonOng(g, CV_1C); double can = mc.Lui + mc.Toi + 2 * khe; tiep = HnNoi(k, null, h, sau, x => 0, null, can, out cat);
                if (tiep == null) throw new System.Exception("cum_van: không nối được \"tiep_nuoc\" " + k.O(tn.X, tn.Y) + " vào ống sau cụm van: cần một đoạn thẳng dài " + SoVn.VietGon(can, 1) + " m cho van một chiều, dời điểm ra xa ống hơn");
                if (cat > 0) bao.Add("nhánh họng tiếp nước " + k.O(tn.X, tn.Y) + " cắt ngang ống khác: bộ tính thủy lực coi chỗ cắt là chỗ nối, dời \"tiep_nuoc\" hoặc sửa tay");
                int j = Enumerable.Range(0, tiep.Count - 1).OrderByDescending(i => Math.Round(TinhDoRoi.Cach(tiep[i], tiep[i + 1]), 2)).First(); CvDoan r = new CvDoan { A = tiep[j], B = tiep[j + 1] }; CvDat(k, mc, r, Math.Min(r.L / 2, 1)); // gần họng, đỡ rơi vào tường ngoài
            }
            List<CvMon> cuoi = new List<CvMon>(), van = new List<CvMon>(); CvDoan xc = null; Dictionary<string, object> xa = CvXa(g, o, k, hop, duong, cuoi, bao, out xc, van);
            int thay = HnXoa(g, hop, CV_DAU); List<object> dat = new List<object>(); // từ đây mới động vào bản vẽ
            if (tiep != null && !HnVeOng(k, tiep, dnTiep, CV_DAU)) bao.Add("nhánh họng tiếp nước " + k.O(tn.X, tn.Y) + " không có chỗ ghi cỡ: tự ghi DN" + dnTiep);
            ObjectId lop = DamBaoLayer(g.Db, g.Tr, LAYER_NHAN, 7);
            if (xc != null) HnThem(k, TaoPline(new List<Point3d> { k.W(xc.A[0], xc.A[1]), k.W(xc.B[0], xc.B[1]) }, false, DamBaoLopDay(g.Db, g.Tr, CaiDat.TenLop("ONG_DN" + xc.O.Dn))), CV_DAU, "1");
            List<CvMon> tat = duong.SelectMany(d => d.Mon).Concat(van).ToList(); if (tiep != null) { tat.Add(mc); tat.Add(tn); }
            BtKhoi kTiep = CvChen(g, k, tat, "1", dat); CvChen(g, k, cuoi, CV_O_DAU, dat);
            List<BtKhoi> may = CvMay(k, duong, lop); CvCho(g, k, hop, duong, bao);
            if (tiep != null) HnChuCanh(k, kTiep, "HỌNG TIẾP NƯỚC", lop, CV_DAU, "1"); // bộ tính thủy lực nhận họng tiếp nước bằng chữ này
            if (xc != null) CvNgat(k, xc.B, xc.A, "DN" + xc.O.Dn + " XẢ VỀ HỐ GA", lop); // và ống xả bằng chữ này
            for (int i = 0; i < duong.Count; i++) CvNgat(k, duong[i].Di[0].A, duong[i].Di[0].B, i == 0 || TinhDoRoi.Cach(duong[0].Di[0].A, duong[i].Di[0].A) > 5 ? "KẾT NỐI CỤM BƠM PCCC" : "", lop);
            foreach (BtKhoi b in may) HnChuXa(k, b, "CỤM VAN PCCC", lop, 0, CV_DAU, "1");
            CvChuDau(k, lop);
            bao.Add("nhà có cả sprinkler và họng nước trong nhà phải có họng lấy nước cho xe chữa cháy (" + BtCanCu("cv_lay_nuoc") + "): đặt NUOC_LAY bằng thao tác dat");
            g.KqDoc.Add(new Dictionary<string, object> { { "op", "cum_van" }, { "dat", dat }, { "thay", thay }, { "xa", xa }, { "ong_xa", xc == null ? null : k.Ra(xc.A[0], xc.A[1]) }, { "canh_bao", bao.Distinct().ToList() } });
        }

        /// Mây khoanh cụm van, trả hộp từng mây để ghi chữ; hai đường ở gần nhau thì một mây.
        static List<BtKhoi> CvMay(HnMb k, List<CvDuong> duong, ObjectId lop)
        {
            List<double[]> may = new List<double[]>();
            foreach (CvDuong d in duong.Where(d => d.Mon.Count > 0))
            {
                double[] b = { d.Mon.Min(x => x.K.X - BtNua(x.K, true)) - 0.3, d.Mon.Min(x => x.K.Y - BtNua(x.K, false)) - 0.3, d.Mon.Max(x => x.K.X + BtNua(x.K, true)) + 0.3, d.Mon.Max(x => x.K.Y + BtNua(x.K, false)) + 0.3 };
                double[] gan = may.Find(x => x[0] < b[2] + 1.5 && x[2] > b[0] - 1.5 && x[1] < b[3] + 1.5 && x[3] > b[1] - 1.5); if (gan == null) may.Add(b); else { gan[0] = Math.Min(gan[0], b[0]); gan[1] = Math.Min(gan[1], b[1]); gan[2] = Math.Max(gan[2], b[2]); gan[3] = Math.Max(gan[3], b[3]); }
            }
            foreach (double[] b in may)
            {
                double[][] g = { new double[] { b[0], b[1] }, new double[] { b[2], b[1] }, new double[] { b[2], b[3] }, new double[] { b[0], b[3] } }; Polyline p = new Polyline();
                for (int i = 0; i < 4; i++)
                {
                    double[] a = g[i], e = g[(i + 1) % 4]; double l = TinhDoRoi.Cach(a, e); int n = Math.Max(1, (int)Math.Round(l / 0.4));
                    for (int j = 0; j < n; j++) { Point3d q = k.W(a[0] + (e[0] - a[0]) * j / n, a[1] + (e[1] - a[1]) * j / n); p.AddVertexAt(p.NumberOfVertices, new Point2d(q.X, q.Y), 0.5, 0, 0); }
                    k.Chu.Add(HnKhoi(new HnOng { X1 = a[0], Y1 = a[1], X2 = e[0], Y2 = e[1] }));
                }
                p.Closed = true; p.LayerId = lop; HnThem(k, p, CV_DAU, "1");
            }
            return may.ConvertAll(b => new BtKhoi { X = (b[0] + b[2]) / 2, Y = (b[1] + b[3]) / 2, Ux = 1, A = (b[2] - b[0]) / 2, B = (b[3] - b[1]) / 2 });
        }
        static double BtNua(BtKhoi k, bool ngang) { return ngang ? k.A * Math.Abs(k.Ux) + k.B * Math.Abs(k.Uy) : k.A * Math.Abs(k.Uy) + k.B * Math.Abs(k.Ux); }

        /// Nhắc điều kiện đặt bộ điều khiển: cụm van trong vùng bảo vệ (PCCC_VUNG) và cụm van ngoài mọi vùng. Chưa vẽ vùng nào thì không biết trong hay ngoài: không nhắc.
        static void CvCho(GoiSpec g, HnMb k, double[] hop, List<CvDuong> duong, List<string> bao)
        {
            List<List<double[]>> vung = TT_MpDocVung(g.Db, hop).Select(v => v.Select(p => new double[] { p.X, p.Y }).ToList()).ToList();
            Func<CvMon, bool> trong = y => { Point3d p = k.W(y.X, y.Y); return vung.Exists(v => PhongMp.TrongDaGiac(v, p.X, p.Y)); };
            CvMon x = duong.SelectMany(d => d.Mon).FirstOrDefault(trong), z = duong.Where(d => d.Mon.Count > 0 && !d.Mon.Exists(y => trong(y))).Select(d => d.Mon[0]).FirstOrDefault();
            if (x != null) bao.Add("cụm van " + k.O(x.X, x.Y) + " nằm trong khu được bảo vệ: phải có tường, vách EI 45, cửa EI 30 bao quanh hoặc đặt trong tủ bảo vệ cách chất cháy từ 2 m, và lối tới để bảo dưỡng (" + BtCanCu("cv_cho") + "); không có thì dời \"nguon\" vào trạm bơm hoặc phòng trực điều khiển chống cháy");
            if (z != null && vung.Count > 0) bao.Add("cụm van " + k.O(z.X, z.Y) + " nằm ngoài mọi vùng PCCC_VUNG: chỉ được đặt trong trạm bơm, phòng trực điều khiển chống cháy hoặc khu được bảo vệ, nhiệt độ từ 5 độ C, dễ tới để bảo dưỡng; ngoài khu được bảo vệ thì phải ngăn bằng kính hoặc lưới bảo vệ (" + BtCanCu("cv_cho_ngoai") + ")");
        }

        /// Chèn ký hiệu, ghi dấu. Trả khối của cái cuối.
        static BtKhoi CvChen(GoiSpec g, HnMb k, List<CvMon> ds, string dau, List<object> dat)
        {
            BtKhoi cuoi = null;
            foreach (CvMon x in ds)
            {
                Entity e = (Entity)g.Tr.GetObject(ChenThietBi(g.Db, g.Tr, x.Co.V, k.W(x.X, x.Y), 0.001 / k.M, x.Goc), OpenMode.ForWrite); g.Ve++; Extents3d? b = HopBao(e); if (b.HasValue) { MoHop(g, b.Value); k.Tb.Add(new HnTb { Ma = x.Ma, X = x.X, Y = x.Y, Goc = x.Goc, K = cuoi = HnKhoi(b.Value, k.M, k.Gx, k.Gy) }); }
                Dictionary<string, string> kv = new Dictionary<string, string> { { CV_DAU, dau } }; HnGhiNeo(k, e, kv); TT_GhiXData(g.Db, g.Tr, e, kv); dat.Add(new Dictionary<string, object> { { "ma", x.Ma }, { "p", k.Ra(x.X, x.Y) }, { "goc", Math.Round(x.Goc * 180 / Math.PI, 1) } });
            }
            return cuoi;
        }

        /// Tên đồng hồ áp, van xả khí vừa đặt cạnh đầu phun chủ đạo.
        static void CvChuDau(HnMb k, ObjectId lop)
        {
            foreach (HnTb t in k.Tb.Where(t => (t.Ma == CV_AP || t.Ma == CV_XK) && !k.CoChu.Contains(t)).ToList()) { k.CoChu.Add(t); HnChuXa(k, t.K, t.Ma == CV_AP ? "ĐỒNG HỒ ÁP" : "VAN XẢ KHÍ", lop, 0, CV_DAU, CV_O_DAU); }
        }

        /// Dấu ngắt ống ở p (ống đi từ q tới p rồi ra ngoài phạm vi mặt bằng), kèm chữ đi tiếp về đâu.
        static void CvNgat(HnMb k, double[] p, double[] q, string chu, ObjectId lop)
        {
            double l = TinhDoRoi.Cach(p, q), ux = (p[0] - q[0]) / l, uy = (p[1] - q[1]) / l; double[,] z = { { -0.3, 0 }, { -0.08, 0 }, { -0.03, 0.15 }, { 0.03, -0.15 }, { 0.08, 0 }, { 0.3, 0 } };
            HnThem(k, TaoPline(Enumerable.Range(0, 6).Select(i => k.W(p[0] - uy * z[i, 0] + ux * z[i, 1], p[1] + ux * z[i, 0] + uy * z[i, 1])).ToList(), false, lop), CV_DAU, "1");
            BtKhoi b = new BtKhoi { X = p[0], Y = p[1], Ux = ux, Uy = uy, A = 0.15, B = 0.3 }; k.Chu.Add(b); if (chu != "") HnChuCanh(k, b, chu, lop, CV_DAU, "1");
        }

        /// Tính thủy lực xong: dời đồng hồ áp, van xả khí cum_van đã đặt về đầu phun chủ đạo (TCVN 7336:2021 5.5.8). Chưa chạy cum_van, hoặc người dùng chỉ rõ "xa" thì thôi.
        static void CvTheoChuDao(GoiSpec g, List<string> bao)
        {
            KetQuaMang kq = PhienThuyLuc.KetQua; MangOng m = PhienThuyLuc.Mang; if (kq == null || kq.Loi.Count > 0 || kq.ChiHong || kq.DauChuDao < 0) return;
            NutMang x = m.Nut[kq.DauChuDao]; TangQuet t = TT_TangChuDao(); double he = HeSoMet(g.Db); double[] d1 = VungTinh.KhoangCachDuongOng(m, m.NutNguon); if (d1[x.Id] >= 1e6 || CvNhip(m, d1, x) == null || HnXoa(g, t.Khung, CV_DAU, v => v == CV_O_DAU) == 0) return;
            BtNapDuLieu(); HnMb k = HnGom(g, t.Khung, t.GocX * he, t.GocY * he, ""); k.CoChu.UnionWith(k.Tb); List<CvMon> ra = new List<CvMon>();
            HinhPhang may = TT_HinhMatBang(g.Db, PhienThuyLuc.CaoChuSoDo()); double f = GocNgang(), u = Math.Cos(f), v1 = Math.Sin(f); // chữ tránh cả mây khu vực tính toán sắp vẽ
            if (may != null) foreach (NetPhang n in may.Net) if (n.Kin && !n.To) for (int i = 0; i < n.Dinh.Count; i++) { double[] p = n.Dinh[i], q = n.Dinh[(i + 1) % n.Dinh.Count]; HnOng o = new HnOng { X1 = p[0] * u - p[1] * v1, Y1 = p[0] * v1 + p[1] * u, X2 = q[0] * u - q[1] * v1, Y2 = q[0] * v1 + q[1] * u }; if (o.L > 1e-6) { BtKhoi b = HnKhoi(o); b.B = 0.12; k.Chu.Add(b); } }
            CvCuoi(g, k, m, d1, x, t.Chi, ra, bao); List<double[]> mb = PhienThuyLuc.DuLieu.VanMb; mb.RemoveAll(y => y[3] > 0 && (int)y[2] == t.Chi); mb.AddRange(ra.Select(y => new double[] { y.X, y.Y, t.Chi, y.Ma == CV_XK ? 1 : 2 })); CvChen(g, k, ra, CV_O_DAU, new List<object>()); CvChuDau(k, DamBaoLayer(g.Db, g.Tr, LAYER_NHAN, 7));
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
                        double z = tu + khe; d.I = i; d.S0 = tu; foreach (CvMon y in mon) { CvDat(k, y, s, z + y.Lui); k.Chu.Add(y.K); z += y.Lui + y.Toi + khe; }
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
        static int CvDat(HnMb k, CvMon x, CvDoan s, double z)
        {
            double[] q = s.Tai(z); double h = Math.Atan2(s.B[1] - s.A[1], s.B[0] - s.A[0]); if (x.Lat) h = GocDoc(h);
            List<BtKhoi> can = k.Chu.Concat(k.Tb.Select(t => t.K)).Concat(k.Ong.Where(o => double.IsNaN(HnGap(s.Tai(Math.Max(0, z - 0.02)), s.Tai(Math.Min(s.L, z + 0.02)), o))).Select(HnKhoi)).ToList();
            int tot = int.MaxValue;
            foreach (double g in x.Lat ? new double[] { h, h + Math.PI } : new double[] { h })
            {
                double a = g + x.Phi, c = Math.Cos(a), n = Math.Sin(a), px = q[0] - c * x.Ax + n * x.Ay, py = q[1] - n * x.Ax - c * x.Ay, mx = (x.Co.X0 + x.Co.X1) / 2, my = (x.Co.Y0 + x.Co.Y1) / 2;
                BtKhoi b = new BtKhoi { X = px + c * mx - n * my, Y = py + n * mx + c * my, Ux = c, Uy = n, A = x.Co.A, B = x.Co.B }; int de = can.Concat(k.Chu).Count(y => BtCham(b, y, 0)); if (de >= tot) continue; // đè chữ nặng gấp đôi chạm ống
                tot = de; x.X = px; x.Y = py; x.Goc = Math.Atan2(n, c); x.K = b;
            }
            return tot;
        }

        /// Đầu phun xa nhất theo đường ống (hoặc "xa") để đặt đồng hồ áp, van xả khí; ống xả của mạng. null = mạng không có đầu phun.
        static Dictionary<string, object> CvXa(GoiSpec g, Dictionary<string, object> o, HnMb k, double[] hop, List<CvDuong> duong, List<CvMon> ra, List<string> bao, out CvDoan xc, List<CvMon> van)
        {
            xc = null; DuLieuQuet dq = TT_QuetMangOng(g.Db, g.Tr, new List<TangQuet> { new TangQuet { Ten = "", GocX = hop[0], GocY = hop[1], Khung = hop } }, k.M, new Dictionary<string, string>());
            List<double[]> ng = duong.Select(d => new double[] { d.Di[0].A[0], d.Di[0].A[1], 0 }).ToList(); dq.Nguon = ng[0]; dq.NguonThem = ng.Skip(1).ToList();
            MangOng m = DungDoThi.Dung(dq, DauVaoMang.MacDinhQuet()); double[] d1 = m.NutNguon < 0 ? null : VungTinh.KhoangCachDuongOng(m, m.NutNguon); Func<NutMang, bool> toi = n => d1[n.Id] < 1e6; List<NutMang> dau = d1 == null ? new List<NutMang>() : m.Nut.FindAll(n => n.Loai == LoaiNut.DauPhun && toi(n));
            if (dau.Count == 0) { bao.Add("không thấy đầu phun nào nối với \"nguon\" trong \"hop\": chưa đặt đồng hồ áp, van xả khí ở đầu xa nhất"); return null; }
            NutMang x = dau.OrderByDescending(n => Math.Round(d1[n.Id], 3)).First();
            if (Lay(o, "xa") != null)
            {
                Point3d p = DsP(g, Lay(o, "xa"), "xa")[0]; double[] q = { p.X * k.M - k.Gx, p.Y * k.M - k.Gy }; NutMang y = dau.OrderBy(n => TinhDoRoi.Cach(q, new double[] { n.X, n.Y })).First();
                if (TinhDoRoi.Cach(q, new double[] { y.X, y.Y }) > BtSo("cv_bat")) throw new System.Exception("cum_van: \"xa\" " + k.O(q[0], q[1]) + " không trúng đầu phun nào nối với nguồn"); x = y;
            }
            CvCuoi(g, k, m, d1, x, 0, ra, bao); xc = CvOngXa(g, k, m, d1, duong, van); if (xc == null) bao.Add("không có ống chính nào sau cụm van để rẽ ống xả: tự vẽ ống xả ở chỗ xa và thấp nhất (" + BtCanCu("cv_xa_can") + ")");
            if (dq.Noc.Count == 0) bao.Add("chưa khai đường nóc mái nên máy coi ống cùng một cao độ: van xả khí phải ở điểm cao nhất (" + BtCanCu("cv_xa") + "), soát lại");
            return new Dictionary<string, object> { { "p", k.Ra(x.X, x.Y) }, { "m", Math.Round(d1[x.Id], 1) } };
        }

        /// Đồng hồ áp rồi van xả khí trên nhịp ống dẫn tới đầu phun x. Nút cùng tầng cao hơn nó quá 0,3 m thì thêm van xả khí ở nút cao nhất.
        static void CvCuoi(GoiSpec g, HnMb k, MangOng m, double[] d1, NutMang x, int tang, List<CvMon> ra, List<string> bao)
        {
            CvDoan s = CvNhip(m, d1, x); if (s == null) { bao.Add("đầu phun " + k.O(x.X, x.Y) + " không có nhịp ống trên mặt bằng: tự đặt đồng hồ áp, van xả khí"); return; }
            double b = Math.Min(0.6, s.L / 3); CvMon ap = CvDung(g, k, CV_AP, s, b), xk = CvDung(g, k, CV_XK, s, 2 * b); ra.Add(ap); ra.Add(xk);
            NutMang cao = m.Nut.Where(n => d1[n.Id] < 1e6 && n.Tang == tang && (n.Loai == LoaiNut.Thuong || n.Loai == LoaiNut.DauPhun)).OrderByDescending(n => Math.Round(n.Z, 3)).ThenByDescending(n => d1[n.Id]).First();
            if (cao.Z > x.Z + 0.3) { CvDoan c = CvNhip(m, d1, cao); if (c == null) bao.Add("ống cao nhất ở " + k.O(cao.X, cao.Y) + ": tự đặt van xả khí (" + BtCanCu("cv_xa") + ")"); else ra.Add(CvDung(g, k, CV_XK, c, Math.Min(0.3, c.L / 3))); }
        }

        /// Ống xả rẽ từ chỗ ống chính xa cụm van nhất (TCVN 7336:2021 5.5.6, 5.5.7), ra phía ít đè thứ khác, trên đó một van chặn. Chỗ rẽ cũ của chính nó không tính là nút. null = không có ống chính.
        static CvDoan CvOngXa(GoiSpec g, HnMb k, MangOng m, double[] d1, List<CvDuong> duong, List<CvMon> van)
        {
            int dn = (int)BtSo("cv_xa_can"), to = duong.Min(d => d.Di[0].O.Dn); double khe = BtSo("cv_khe"); List<HnOng> ong = k.Ong.FindAll(q => q.Dn >= to && !duong.Exists(d => d.Di.Exists(s => s.O == q))); if (ong.Count == 0) return null;
            Func<double[], double> xa = p => m.Nut.Where(n => d1[n.Id] < 1e6 && Math.Abs(n.X - p[0]) < 0.1 && Math.Abs(n.Y - p[1]) < 0.1).Select(n => d1[n.Id]).DefaultIfEmpty(-1).Min();
            double[] tot = ong.SelectMany(q => k.Ong.Where(y => y != q).Select(y => HnGap(new double[] { q.X1, q.Y1 }, new double[] { q.X2, q.Y2 }, y)).Where(z => !double.IsNaN(z)).Concat(new double[] { 0, q.L }).Select(z => new double[] { q.X1 + (q.X2 - q.X1) * z / q.L, q.Y1 + (q.Y2 - q.Y1) * z / q.L })).OrderByDescending(p => Math.Round(xa(p), 2)).First();
            CvMon v = CvMonOng(g, CV_CHAN); v.Lat = true; double dai = v.Lui + v.Toi + 2 * khe + 0.3, it = double.MaxValue; CvDoan ra = null; double[] giua = { ong.Average(q => (q.X1 + q.X2) / 2), ong.Average(q => (q.Y1 + q.Y2) / 2) };
            foreach (HnOng q in ong.Where(q => CvCham(q, tot)))
                foreach (double doi in new double[] { 0, 0.5, -0.5, 1, -1, 1.5, -1.5, 2, -2, 3, -3 })
                    foreach (int phia in new int[] { 1, -1 })
                    {
                        double ux = (q.X2 - q.X1) / q.L, uy = (q.Y2 - q.Y1) / q.L, s = (tot[0] - q.X1) * ux + (tot[1] - q.Y1) * uy + doi; if (s < 0 || s > q.L) continue;
                        double[] a = { q.X1 + ux * s, q.Y1 + uy * s }, b = { a[0] - uy * phia * dai, a[1] + ux * phia * dai }, c = { a[0] - uy * phia * 0.06, a[1] + ux * phia * 0.06 };
                        BtKhoi o = HnKhoi(new HnOng { X1 = c[0], Y1 = c[1], X2 = b[0], Y2 = b[1] }); o.B = 0.3; // ống, van, dấu ngắt
                        double de = 0.3 * Math.Abs(doi) + 50 * k.Ong.Count(y => y != q && !double.IsNaN(HnGap(c, b, y))) + 3 * k.Chu.Concat(k.Tb.Select(y => y.K)).Concat(k.Cot).Count(y => BtCham(o, y, 0)) + (TinhDoRoi.Cach(b, giua) < TinhDoRoi.Cach(a, giua) ? 1 : 0);
                        if (de < it - 1e-9) { it = de; ra = new CvDoan { A = a, B = b, O = new HnOng { X1 = a[0], Y1 = a[1], X2 = b[0], Y2 = b[1], Dn = dn, Net = "xa" } }; }
                    }
            if (ra == null) return null;
            CvDat(k, v, ra, khe + v.Lui); van.Add(v); k.Ong.Add(ra.O); return ra;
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

        /// Ký hiệu đứng có chân trên ống (đồng hồ áp, van xả khí) cách đầu đoạn khoảng z m, dời dọc ống tới chỗ ít đè chữ, ký hiệu nhất.
        static CvMon CvDung(GoiSpec g, HnMb k, string ma, CvDoan s, double z) { double[] p = CvChan(g, ma); CvMon x = new CvMon { Ma = ma, Co = BtLayCo(g, ma), Ax = p[0], Ay = p[1], Lat = true }; CvDat(k, x, s, Enumerable.Range(0, 1 + (int)(Math.Max(0, s.L - 0.5) / 0.1)).Select(i => 0.25 + 0.1 * i).Concat(new double[] { z }).OrderBy(t => Math.Abs(t - z)).OrderBy(t => CvDat(k, x, s, t)).First()); k.Chu.Add(x.K); return x; }
    }
}
