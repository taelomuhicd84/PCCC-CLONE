// Thao tác spec "khi_bot": cụm điều khiển xả trên mặt bằng của một phòng chữa cháy khí, sol-khí hoặc một vùng xả bọt đã có PCCC_VUNG. Cặp đầu báo nhiệt + khói hai nhóm, tủ, nút xả, nút tạm dừng,
// chuông, còi đèn, đèn cảnh báo, module về báo cháy; bình sát tường hoặc van giám sát + van tràn sát tường; câu dẫn cho tờ nước, tờ báo cháy chung. Không tính lượng khí, bọt; số bình do người dùng khai.
// Lõi hình học ở KhiBotLoi.cs. Gọi lại thì thay đúng thứ máy đã vẽ cho phòng đó (XData KB_DAU = một điểm trong phòng). C# 5.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.KhiBot;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.DoRoi;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string KB_DAU = "khi_bot", KB_KHOI = "BC_KHOI", KB_NHIET = "BC_NHIET", KB_CUOI = "BC_DTCD", KB_MODULE = "BC_MODULE", KB_CHUONG = "BC_CHUONG", KB_COI = "BC_COI_DEN", KB_TRAN = "SPR_VAN_TRAN", KB_DIEN_TU = "VAN_DIEN_TU";

        class KbKieu { public bool Bot, Treo; public string Tu, Xa, Hoan, Den, Binh, Van, Osy; }

        static KbKieu KbDocKieu(Dictionary<string, object> o)
        {
            string chat = LayChu(o, "chat", ""); if (chat != "khi" && chat != "sol_khi" && chat != "bot") throw new System.Exception("\"chat\" phải là \"khi\", \"sol_khi\" hoặc \"bot\"");
            if (chat != "bot") return new KbKieu { Treo = chat == "sol_khi", Tu = "KHI_TU", Xa = "KHI_NUT_XA", Hoan = "KHI_NUT_HOAN", Den = "KHI_DEN", Binh = chat == "khi" ? "KHI_BINH" : "KHI_TREO" };
            string van = LayChu(o, "kieu_van", "tran"); if (van != "tran" && van != "dien_tu") throw new System.Exception("\"kieu_van\" phải là \"tran\" hoặc \"dien_tu\"");
            return new KbKieu { Bot = true, Tu = "FOAM_TU", Xa = "SPR_NUT_XA", Hoan = "FOAM_NUT_HOAN", Den = "FOAM_DEN", Van = van == "tran" ? KB_TRAN : KB_DIEN_TU, Osy = CV_OSY + (int)LaySo(o, "dn", 0) };
        }

        /// Mã block thao tác có thể chèn: Spec.cs nạp thư viện trước khi mở transaction vẽ.
        static IEnumerable<string> KbMa(Dictionary<string, object> o)
        {
            KbKieu c; try { c = KbDocKieu(o); } catch (System.Exception) { return new string[0]; }
            return new string[] { c.Tu, c.Xa, c.Hoan, c.Den, c.Binh, c.Van, c.Osy, KB_KHOI, KB_NHIET, KB_CUOI, KB_MODULE, KB_CHUONG, KB_COI }.Where(m => m != null);
        }

        static void OpKhiBot(GoiSpec g, Dictionary<string, object> o)
        {
            HnPhaiModel(g); KbKieu c = KbDocKieu(o); double so = LaySo(o, "so_binh", 0), dn = LaySo(o, "dn", 0); double[] hop = HopOp(g, o);
            if (hop == null) throw new System.Exception("cần \"hop\" [x1,y1,x2,y2] quanh mặt bằng"); if (Lay(o, "p") == null) throw new System.Exception("cần \"p\" [x,y]: một điểm trong phòng hoặc vùng xả");
            if (!c.Bot && (so < 1 || so > 60 || so != Math.Floor(so))) throw new System.Exception("cần \"so_binh\" (số nguyên 1 tới 60) lấy từ bảng tính lượng chất chữa cháy: thao tác này không tính số bình");
            if (c.Bot && TimMa(g.Dm, c.Osy) == null) throw new System.Exception("cần \"dn\" của van xả: 50, 65, 80, 100, 125, 150 hoặc 200");
            string tu = LayChu(o, "tu", "ngoai"); if (tu != "ngoai" && tu != "trong") throw new System.Exception("\"tu\" phải là \"ngoai\" hoặc \"trong\"");
            Point3d p = P(g, Lay(o, "p"), "p"); int ve = g.Ve, xoa = g.Xoa; Transaction cha = g.Tr; Autodesk.AutoCAD.Colors.Color mau = g.Db.Cecolor; ObjectId net = g.Db.Celtype;
            using (Transaction tr = g.Db.TransactionManager.StartTransaction()) // lồng trong transaction của gói: lỗi giữa chừng thì cụm cũ còn nguyên
            {
                g.Tr = tr; g.Db.Cecolor = Autodesk.AutoCAD.Colors.Color.FromColorIndex(Autodesk.AutoCAD.Colors.ColorMethod.ByLayer, 256); g.Db.Celtype = g.Db.ByLayerLinetype; // nét mới lấy màu, kiểu nét đang chọn của bản vẽ: cụm này phải theo layer
                try { KbXoa(g, hop, p); g.KqDoc.Add(KbLam(g, o, c, hop, p, tu == "trong")); tr.Commit(); }
                catch (System.Exception) { g.Ve = ve; g.Xoa = xoa; throw; }
                finally { g.Tr = cha; g.Db.Cecolor = mau; g.Db.Celtype = net; }
            }
        }

        /// Xoá thứ máy đã vẽ cho phòng chứa p (kể cả câu dẫn ở tờ khác): dấu là một điểm trong phòng, ghi theo điểm neo của nét nên mặt bằng chép sang chỗ khác vẫn đúng.
        static void KbXoa(GoiSpec g, double[] hop, Point3d p)
        {
            Func<Point2d, double[]> d2 = q => new double[] { q.X, q.Y };
            PhongMp v = TT_MpDocVung(g.Db, hop).Select(d => new PhongMp { Bien = d.Select(d2).ToList() }).Where(x => x.Trong(p.X, p.Y)).OrderBy(x => x.A()).FirstOrDefault(); if (v == null) return;
            List<ObjectId> bo = new List<ObjectId>();
            foreach (ObjectId id in g.Ms)
            {
                Entity e = g.Tr.GetObject(id, OpenMode.ForRead) as Entity; string t; if (e == null || !TT_DocXData(e).TryGetValue(KB_DAU, out t)) continue;
                double[] q = HnDoi(t, HnNeo(e), 1, "R").Split(',').Select(s => double.Parse(s, CultureInfo.InvariantCulture)).ToArray(); if (v.Trong(q[0], q[1])) bo.Add(id);
            }
            TT_XoaMoKhoa(g.Tr, bo); g.Xoa += bo.Count;
        }

        static Dictionary<string, object> KbLam(GoiSpec g, Dictionary<string, object> o, KbKieu c, double[] hop, Point3d p, bool tuTrong)
        {
            double m = HeSoMet(g.Db); BtNen n = null; int i = -1;
            foreach (BtNen x in BtQuet(g, o)) { int j = x.Mb.PhongTai(p.X * m - x.Mb.GocX, p.Y * m - x.Mb.GocY); if (j >= 0) { n = x; i = j; } }
            if (n == null) throw new System.Exception("\"p\" không nằm trong vùng " + LAYER_VUNG + " nào của \"hop\"");
            PhongMp ph = n.Mb.Phong[i]; string ten = LayChu(o, "ten", ph.Ten != "" ? ph.Ten : c.Bot ? "VÙNG XẢ BỌT" : "PHÒNG KHÍ");
            HnMb k = KbGom(g, n.Mb.H, n.Mb.GocX, n.Mb.GocY); k.Vach = n.Mb.Vach; KbKhoiLa(g, n, k); n.Bao.Clear(); // cảnh báo chung của cả tầng (lối đi, phòng không tên) không liên quan phòng này
            string dau = p.X.ToString("R", CultureInfo.InvariantCulture) + "," + p.Y.ToString("R", CultureInfo.InvariantCulture); ObjectId lop = DamBaoLayer(g.Db, g.Tr, LAYER_NHAN, 7);
            double goc = KhiBotLoi.GocChinh(ph.Bien);

            // Cửa của phòng; vùng xả trong gian rộng không có cửa riêng thì lấy cửa gần nhất của tầng
            double[] dCua = Lay(o, "cua") == null ? null : KbDiem(n, P(g, Lay(o, "cua"), "cua")), giua = BtGiua(ph); List<CuaMp> cs = n.Mb.Cua.FindAll(x => x.Loai == LoaiVach.Cua && !n.VachDon.Contains(x));
            CuaMp cua = dCua != null ? cs.OrderBy(x => BtToiCua(x, dCua[0], dCua[1])).FirstOrDefault(x => BtToiCua(x, dCua[0], dCua[1]) <= 2) : CnCuaPhong(n, i);
            if (dCua != null && cua == null) throw new System.Exception("\"cua\" " + n.O(dCua[0], dCua[1]) + ": trong 2 m không đọc được cửa nào");
            if (cua == null && (cua = cs.OrderBy(x => ph.ToiRanh(x.X, x.Y)).FirstOrDefault()) != null) n.Bao.Add(ten + " không có cửa riêng: cụm nút, tủ đặt ở cửa gần nhất " + n.O(cua.X, cua.Y) + ", muốn cửa khác thì khai \"cua\"");
            if (cua == null) throw new System.Exception("không đọc được cửa nào trên mặt bằng này: cụm nút xả phải đặt cạnh cửa, vẽ cửa (thao tác cua) rồi gọi lại");
            string canh = BtNhacCanh(n, cua); if (canh != "") n.Bao.Add(canh);
            bool phiaA = (giua[1] - cua.Y) * cua.Ux - (giua[0] - cua.X) * cua.Uy > 0; int trong = cua.A == i || cua.B == i ? i : phiaA && cua.A >= 0 || cua.B < 0 ? cua.A : cua.B, ngoai = cua.A == trong ? cua.B : cua.A;

            // Đầu báo trước (lưới không đổi chỗ), rồi cụm cạnh cửa, rồi bình hoặc van
            BtCo coN = BtLayCo(g, KB_NHIET), coK = BtLayCo(g, KB_KHOI); List<BtDo> nhiet = new List<BtDo>(), khoi = new List<BtDo>(); KbDauBao(g, o, n, k, i, goc, cua, coN, coK, nhiet, khoi, ten);
            int cho = tuTrong || ngoai < 0 ? trong : ngoai; if (!tuTrong && ngoai < 0) n.Bao.Add("cửa " + n.O(cua.X, cua.Y) + " mở ra chỗ không có vùng: cụm tủ, nút đặt phía trong; muốn đặt ngoài thì vẽ vùng " + LAYER_VUNG + " cho chỗ đó");
            BtDo dTu = KbCanhCua(g, n, cho, cua, c, cho == trong); if (dTu == null && cho != trong && !n.Dat.Exists(d => d.Ma == c.Hoan || d.Ma == c.Xa)) { n.Bao.Add("phía ngoài cửa " + n.O(cua.X, cua.Y) + " không có chỗ tường: cụm tủ, nút đặt phía trong"); dTu = KbCanhCua(g, n, trong, cua, c, true); }
            KbTrenCua(g, n, ngoai, cua, c);
            BtCo coC = BtLayCo(g, KB_CHUONG); double cachC = BtSo("chuong_phong_cach_cua"); List<BtDo> ch = BtCanhCua(n, trong, cua, cachC, 0, coC) ?? KbCanhLong(n, trong, cua, cachC, new BtCo[] { coC }, KB_XA); if (ch != null) n.Them(ch[0]); else n.Bao.Add("trong phòng, cạnh cửa " + n.O(cua.X, cua.Y) + " không còn chỗ tường cho chuông: tự đặt bằng thao tác dat");
            List<BtDo> binh = new List<BtDo>(); KbVan van = null;
            if (!c.Bot) { binh = c.Treo ? KbTreo(n, i, BtLayCo(g, c.Binh), (int)LaySo(o, "so_binh", 0)) : KbDayBinh(n, i, BtLayCo(g, c.Binh), (int)LaySo(o, "so_binh", 0), cua); binh.ForEach(n.Them); if (binh.Count == 0) n.Bao.Add(ten + ": không còn đoạn tường trống cho " + LaySo(o, "so_binh", 0) + " bình, chưa vẽ bình nào"); }
            else if ((van = KbTimVan(g, n, k, i, c, Lay(o, "van") == null ? null : KbDiem(n, P(g, Lay(o, "van"), "van")), dTu)) == null) n.Bao.Add(ten + ": không có đoạn tường trống cho cụm van xả (rộng " + SoVn.VietGon(2 * KB_NUA_VAN, 2) + " m, sâu khoảng 1,7 m): chưa vẽ van, thử khai \"van\" [x,y] ở chỗ khác hoặc vẽ tay");

            // Chèn ký hiệu, rồi dây, rồi chữ: chữ né mọi thứ đã vẽ
            SortedDictionary<string, int> dem = new SortedDictionary<string, int>(StringComparer.Ordinal); List<object> dat = new List<object>();
            foreach (BtDo d in n.Dat.ToList()) KbChen(g, k, n, d, dau, dem, dat);
            if (van != null) KbVeVan(g, k, n, van, (int)LaySo(o, "dn", 0), dau, dem, dat);
            List<HnOng> day = k.Ong.FindAll(x => x.Dn == 0); ObjectId lopDay = DamBaoLopDay(g.Db, g.Tr, CaiDat.TenLop("DAY_BC")); double dai = 0;
            BtKhoi dich = dTu != null ? dTu.K : null;
            if (dich == null) n.Bao.Add("chưa đặt được tủ nên chưa vẽ dây");
            else
            {
                dai += KbNoi(g, k, n, dich, -1, nhiet, goc, day, lopDay, dau, dem, dat); dai += KbNoi(g, k, n, dich, 1, khoi, goc, day, lopDay, dau, dem, dat);
                if (c.Treo) dai += KbNoi(g, k, n, dich, 0, KbThuTu(binh, dich), goc, day, lopDay, dau, null, dat); else if (binh.Count > 0) dai += KbNoi(g, k, n, dich, 0, new List<BtDo> { binh.OrderBy(b => TinhDoRoi.Cach(new double[] { b.X, b.Y }, new double[] { dich.X, dich.Y })).First() }, goc, day, lopDay, dau, null, dat);
                if (van != null) dai += KbNoi(g, k, n, dich, 0, new List<BtDo> { van.Xa }, goc, day, lopDay, dau, null, dat);
            }
            Action<BtKhoi, string> chu = (q, t) => KbChu(k, n, i, q, t, lop, dau);
            if (nhiet.Count > 0) chu(nhiet[0].K, "NHÓM 1: NHIỆT"); if (khoi.Count > 0) chu(khoi[khoi.Count - 1].K, "NHÓM 2: KHÓI");
            BtDo mm = n.Dat.Find(d => d.Ma == KB_MODULE); if (mm != null) chu(mm.K, "VỀ TỦ BÁO CHÁY");
            string loai = LayChu(o, "binh", ""), lit = LaySo(o, "lit", 0) > 0 ? SoVn.VietGon(LaySo(o, "lit", 0), 0) + " LÍT" : "";
            if (binh.Count > 0) chu(KbBao(c.Treo ? new List<BtDo> { binh[0] } : binh), (c.Treo ? binh.Count + " BÌNH SOL-KHÍ" : "CỤM " + binh.Count + " BÌNH KHÍ") + (loai != "" ? "\n" + loai.ToUpper() : ""));
            if (van != null) { chu(van.Xa.K, (c.Van == KB_TRAN ? "VAN XẢ TRÀN DN" : "VAN ĐIỆN TỪ DN") + LaySo(o, "dn", 0) + (ten != "" ? "\n" + ten.ToUpper() : "")); chu(van.Osy[0].K, "VAN GIÁM SÁT"); if (lit != "" || loai != "") chu(van.Osy[1].K, ("BỌT " + loai + "\n" + lit).Trim().ToUpper()); }

            // Câu dẫn cho tờ nước, tờ báo cháy chung
            string to = LayChu(o, "to", ""), cau = "KHU VỰC CHỮA CHÁY " + (c.Bot ? "BỌT FOAM" : c.Treo ? "SOL-KHÍ" : "KHÍ") + ", XEM BẢN VẼ " + (to != "" ? to : "HỆ THỐNG CHỮA CHÁY " + (c.Bot ? "BỌT" : "KHÍ")); int soCau = 0;
            if (Lay(o, "dan") != null) foreach (Point3d q in DsP(g, Lay(o, "dan"), "dan")) { KbCau(g, q, cau, lop, dau); soCau++; }
            else n.Bao.Add("tờ nước và tờ báo cháy chung: ghi câu \"" + cau + "\" trong phòng này bằng \"dan\" [[x,y],...], đừng để phòng trống");
            n.Bao.Add((c.Bot ? "lượng bọt, cỡ van" : "số bình, lượng khí") + " là số người dùng khai, máy không tính"); n.Bao.Add("thời gian trễ xả phải đủ cho người thoát ra (QCVN 10:2025 2.5.3); trước khi xả phải dừng quạt, đóng van gió của phòng; phòng có khí, bụi nổ thì đầu báo, nút, đèn phải là loại chống nổ");
            return new Dictionary<string, object> { { "op", "khi_bot" }, { "phong", ten }, { "cua", n.Ra2(cua.X, cua.Y) }, { "so", dem }, { "dat", dat }, { "day_m", Math.Round(dai, 1) }, { "cau_dan", cau }, { "so_cau_dan", soCau }, { "canh_bao", n.Bao.Distinct().ToList() } };
        }

        /// Thứ đã vẽ trong khung h, kể cả cụm của phòng khác (dây của chúng thành HnOng có Dn = 0).
        static HnMb KbGom(GoiSpec g, double[] h, double gx, double gy)
        {
            HnMb k = HnGom(g, h, gx, gy, "khong_bo_gi"); string lop = CaiDat.TenLop("DAY_BC");
            foreach (Entity e in Loc(g, null, h, null, true))
            {
                Polyline l = e as Polyline; if (l == null || !string.Equals(l.Layer, lop, StringComparison.OrdinalIgnoreCase)) continue;
                for (int j = 0; j + 1 < l.NumberOfVertices; j++) { Point2d a = l.GetPoint2dAt(j), b = l.GetPoint2dAt(j + 1); if (a.GetDistanceTo(b) * k.M > 0.01) k.Ong.Add(new HnOng { X1 = a.X * k.M - gx, Y1 = a.Y * k.M - gy, X2 = b.X * k.M - gx, Y2 = b.Y * k.M - gy }); }
            }
            return k;
        }

        /// Khối nhỏ không có mã (đầu phun, bình chữa cháy, loa của hãng khác): ký hiệu, chữ mới tránh như tránh chữ. Khối chạm ô cửa là chính cái cửa nên bỏ.
        static void KbKhoiLa(GoiSpec g, BtNen n, HnMb k)
        {
            BoiCanh bc = new BoiCanh { Tr = g.Tr, Dm = g.Dm, Alias = DocAlias() };
            foreach (Entity e in Loc(g, null, n.Mb.H))
            {
                BlockReference br = e as BlockReference; Extents3d? x = br == null || br is Table || MaThietBi(br, bc) != null ? null : HopBao(e); if (!x.HasValue) continue; BtKhoi q = HnKhoi(x.Value, k.M, k.Gx, k.Gy); q.T = "ký hiệu có sẵn";
                if (Math.Max(q.A, q.B) > 0.85 || Math.Max(q.A, q.B) < 0.05 || n.Mb.Cua.Exists(c => BtToiCua(c, q.X, q.Y) < q.A + 0.1)) continue; n.Chu.Add(q); k.Chu.Add(q);
            }
        }

        static double[] KbDiem(BtNen n, Point3d p) { return new double[] { p.X * n.Mb.M - n.Mb.GocX, p.Y * n.Mb.M - n.Mb.GocY }; }
        static BtKhoi KbBao(List<BtDo> ds) // hộp bao theo phương của cái đầu
        {
            BtKhoi a = ds[0].K; Func<BtDo, double> u = d => (d.K.X - a.X) * a.Ux + (d.K.Y - a.Y) * a.Uy, v = d => -(d.K.X - a.X) * a.Uy + (d.K.Y - a.Y) * a.Ux; double u0 = ds.Min(u), u1 = ds.Max(u), v0 = ds.Min(v), v1 = ds.Max(v), x = (u0 + u1) / 2, y = (v0 + v1) / 2;
            return new BtKhoi { X = a.X + a.Ux * x - a.Uy * y, Y = a.Y + a.Uy * x + a.Ux * y, Ux = a.Ux, Uy = a.Uy, A = (u1 - u0) / 2 + a.A, B = (v1 - v0) / 2 + a.B };
        }

        // ---------- đầu báo ----------
        static void KbDauBao(GoiSpec g, Dictionary<string, object> o, BtNen n, HnMb k, int i, double goc, CuaMp cua, BtCo coN, BtCo coK, List<BtDo> nhiet, List<BtDo> khoi, string ten)
        {
            PhongMp ph = n.Mb.Phong[i]; double m = n.Mb.M, h = LaySo(o, "h", 0); Dictionary<string, object> tn = TieuChuanRai(KB_NHIET, h), tk = TieuChuanRai(KB_KHOI, h); if (tn == null || tk == null) throw new System.Exception("khoang_cach_rai.json thiếu " + KB_NHIET + " hoặc " + KB_KHOI);
            double rN = D(Lay(tn, "r")), rK = D(Lay(tk, "r")); List<double[]> mau = BtMau(n, i), vN, vK;
            List<TbMp> co = n.Mb.Tb.FindAll(t => t.Phong == i && BtDauBao(t.Ma));
            if (co.Count > 0 && !LayCo(o, "dau_bao", false))
            {
                n.Bao.Add(ten + " đã có " + co.Count + " đầu báo (cái đầu ở " + n.O(co[0].X, co[0].Y) + "): không vẽ thêm đầu báo và dây; muốn vẽ thêm cặp đầu báo riêng của hệ xả thì khai \"dau_bao\":true");
                vN = co.Where(t => t.Ma.StartsWith("BC_NHIET", StringComparison.OrdinalIgnoreCase)).Select(t => new double[] { t.X, t.Y }).ToList(); vK = co.Where(t => t.Ma.StartsWith("BC_KHOI", StringComparison.OrdinalIgnoreCase)).Select(t => new double[] { t.X, t.Y }).ToList();
            }
            else
            {
                double s = D(Lay(tn, "s")), cachN = CachMinRai(tn, 1), cachK = CachMinRai(tk, 1), tuong = LaySo(tn, "tuong", 0); List<Point2d> v = ph.Bien.Select(b => { double[] w = n.Wcs(b[0], b[1]); return new Point2d(w[0], w[1]); }).ToList();
                Func<List<Point2d>, LuoiRai> mot = x => LuoiVung(x, s / m, s / m, 0, 0, -1, -1, 0.05 / m, 0, goc * 180 / Math.PI, false, tuong / m, cachN / m);
                List<double[]> luoi = (goc == 0 ? LuoiTach(v, m, PhuHoc(s / m, s / m, 0, 0, 0, -1, -1, false, tuong / m), mot) : mot(v)).Diem.Select(q => KbDiem(n, q)).ToList();
                // muc 2: trống hẳn; 1: được đè chữ; 0: chỉ tránh cột, tường
                Func<double, double, bool, int, bool> duoc = (x, y, laKhoi, muc) => { BtKhoi q = new BtKhoi { X = x, Y = y, Ux = 1, A = 0.2, B = 0.2 }; return ph.Trong(x, y) && ph.ToiRanh(x, y) >= Math.Min(laKhoi ? cachK : cachN, KB_SAT) - 0.005 && !n.Mb.Vach.TrongTuong(x, y, LoaiVach.TatCa) && !k.Cot.Exists(t => BtCham(q, t, 0.02)) && (muc < 1 || !n.Chan.Exists(t => BtCham(q, t, 0.02))) && (muc < 2 || !k.Chu.Exists(t => BtCham(q, t, 0.02))); };
                for (int j = 0; j < luoi.Count; j++) for (int muc = 2; muc >= 0; muc--) { double[] q = KhiBotLoi.Doi(luoi[j], luoi, s, 0.8, (x, y) => duoc(x, y, false, muc)); if (q != null) { luoi[j] = q; break; } }
                double lech = BtSo("kb_cap"); List<double[]> chat = null;
                for (int muc = 2; muc >= 0 && (chat == null || chat.Exists(q => double.IsNaN(q[2]))); muc--) { int t = muc; List<double[]> x = KhiBotLoi.XepCap(luoi, goc, lech, new double[] { cua.X, cua.Y }, (a, b, laKhoi) => duoc(a, b, laKhoi, t)); if (chat == null) chat = x; else for (int j = 0; j < x.Count; j++) if (double.IsNaN(chat[j][2])) chat[j] = x[j]; }
                Action<BtCo, double, double, List<BtDo>> them = (b, x, y, ds) => { BtDo d = new BtDo { Ma = b.Ma, Co = b, X = x, Y = y, Phong = i, K = new BtKhoi { X = x, Y = y, Ux = 1, A = b.A, B = b.B, T = KB_TRON } }; ds.Add(d); n.Them(d); };
                foreach (double[] q in chat) { them(coN, q[0], q[1], nhiet); if (!double.IsNaN(q[2])) them(coK, q[2], q[3], khoi); else n.Bao.Add(ten + ": cạnh đầu nhiệt " + n.O(q[0], q[1]) + " không có chỗ cho đầu khói, chưa vẽ"); }
                vN = nhiet.Select(d => new double[] { d.X, d.Y }).ToList(); vK = khoi.Select(d => new double[] { d.X, d.Y }).ToList();
            }
            List<double[]> ho = KhiBotLoi.ThieuHaiDau(mau, vN, rN, vK, rK);
            if (ho.Count > 0) n.Bao.Add(ten + ": " + (100 * ho.Count / mau.Count) + "% số điểm soát (vd " + string.Join(", ", ho.Take(3).Select(q => n.O(q[0], q[1]))) + ") chưa nằm trong tầm của cả đầu nhiệt lẫn đầu khói; điều khiển xả cần hai đầu thuộc hai kênh (TCVN 7568-14:2025 5.13.2)");
        }
        const string KB_TRON = "tron"; const double KB_XA = 12 /* m: dò chỗ cho tủ dọc tường xa cửa nhất tới đây */, KB_SAT = 0.5; // m: phòng hẹp vẫn cho đầu báo cách tường tới mức này

        // ---------- cạnh cửa ----------
        /// Nút tạm dừng, nút xả, tủ, module thành một dãy; không đủ tường thì tách đôi, rồi từng cái; tường có nét lạ thì vẫn đặt nhưng nhắc. Trả tủ, null = không đặt được.
        static BtDo KbCanhCua(GoiSpec g, BtNen n, int i, CuaMp cua, KbKieu c, bool bao)
        {
            double muon = BtSo("nut_cach_cua"), trong = BtSo("nut_trong_truoc"); BtCo[] bo = new string[] { c.Hoan, c.Xa, c.Tu, KB_MODULE }.Select(x => BtLayCo(g, x)).ToArray(); List<BtDo> kq = new List<BtDo>();
            foreach (int nhom in new int[] { 4, 2, 1 })
                for (int j = 0; j < 4; j += nhom)
                {
                    BtCo[] x = bo.Skip(j).Take(nhom).ToArray(); if (kq.Exists(d => d.Ma == x[0].Ma)) continue;
                    List<BtDo> d1 = BtCanhCua(n, i, cua, muon, trong, x) ?? KbCanhLong(n, i, cua, muon, x, BtSo("tim_cho_trong")) ?? (nhom == 4 ? null : KbCanhLong(n, i, cua, muon, x, KB_XA)); if (d1 == null) continue; d1.ForEach(n.Them); kq.AddRange(d1);
                }
            if (kq.Count == 0 && !bao) return null;
            foreach (BtCo x in bo.Where(x => !kq.Exists(d => d.Ma == x.Ma))) n.Bao.Add("cạnh cửa " + n.O(cua.X, cua.Y) + " không còn chỗ tường cho " + x.V.ten.ToLower() + ": tự đặt bằng thao tác dat");
            return kq.Find(d => d.Ma == c.Tu);
        }

        /// Như BtCanhCua nhưng nhận cả mặt tường mà bộ đọc nghi có cửa sổ (nét bất kỳ nằm giữa hai mặt tường: đường ranh chống cháy, nét trát cũng ra thế): dãy gần cửa nhất, kèm lời nhắc.
        static List<BtDo> KbCanhLong(BtNen n, int i, CuaMp c, double muon, BtCo[] bo, double xa)
        {
            List<BtDo> tot = null; double diem = double.MaxValue;
            foreach (bool neChu in new bool[] { true, false }) foreach (int phia in new int[] { 1, -1 })
            {
                if (!neChu && tot != null) break; double[] goc = BtLenVien(n, i, c.X + c.Ux * phia * (c.Rong / 2 + 0.08), c.Y + c.Uy * phia * (c.Rong / 2 + 0.08)); Func<double, double> cach = s => { double[] q = BtTaiVien(n, i, (int)goc[0], s); return TinhDoRoi.Cach(q, new double[] { c.X, c.Y }); }; int di = cach(goc[1] + 0.1) >= cach(goc[1] - 0.1) ? 1 : -1;
                for (double t = 0; t <= xa; t += BT_BUOC)
                {
                    double s = goc[1] + di * t, d = Math.Abs(t + 0.08 - muon); List<BtDo> day = new List<BtDo>(); if (d >= diem) continue;
                    foreach (BtCo b in bo)
                    {
                        if (day.Count > 0) s += di * (day[day.Count - 1].Co.A + b.A + BT_HO); double[] q = BtTaiVien(n, i, (int)goc[0], s); BtDo x = day.Count > 0 && q[2] * day[0].Nx + q[3] * day[0].Ny < 0.99 ? null : KbThu(n, i, q, b, true, neChu);
                        if (x == null || xa < KB_XA && !BtThong(n, c.X, c.Y, c.Ux, c.Uy, c.Rong / 2, x)) { day = null; break; } day.Add(x);
                    }
                    if (day == null) continue; d += 0.15 * day.Sum(x => KbNetTuong(n, x)); if (d < diem) { diem = d; tot = day; }
                }
            }
            if (tot == null) return null; double toi = BtToiCua(c, tot[0].Fx, tot[0].Fy);
            tot[0].Nhac = toi > BtSo("tim_cho_trong") ? "cách cửa " + SoVn.VietGon(toi, 1) + " m vì gần hơn không còn chỗ tường trống: soát lại chỗ đặt" : tot.Exists(x => KbNetTuong(n, x) > 2) ? "gắn lên mảng tường có nét lạ trong bề dày (cửa sổ, ranh chống cháy): soát lại chỗ đặt" : ""; return tot;
        }

        /// Gắn b lên tường tại q = {x, y, nx, ny} của ranh phòng. nhe: chỉ đòi có mặt tường phẳng và không đè thứ gì, không xét nét lạ trong bề dày tường.
        static readonly double[] KB_DO = { -1, -0.75, -0.5, -0.25, 0, 0.25, 0.5, 0.75, 1 }; // chỗ dò nét trong bề dày tường, phần của nửa bề rộng
        static BtDo KbThu(BtNen n, int i, double[] q, BtCo b, bool nhe, bool neChu = true)
        {
            double x = q[0] + q[2] * 0.3, y = q[1] + q[3] * 0.3; 
            if (!nhe) // BtThu chỉ dò hai mép và giữa: khối rộng đứng trước cửa sổ nhiều ô lọt qua khe đố cửa
            {
                BtDo r = BtThu(n, i, x, y, q[2], q[3], b, 0.9, 0, true, false); return r != null && KB_DO.Any(a => double.IsNaN(BtMat(n, x - q[3] * a * b.A, y + q[2] * a * b.A, q[2], q[3], 0.9))) ? null : r;
            }
            PhongMp p = n.Mb.Phong[i]; double[] d = new double[] { 0, -b.A, b.A }.Select(s => BtMat(n, x - q[3] * s, y + q[2] * s, q[2], q[3], 0.9, false)).ToArray(); if (d.Any(s => !(Math.Abs(s - d[0]) <= 0.03))) return null;
            BtDo t = BtGan(i, x - q[2] * d[0], y - q[3] * d[0], q[2], q[3], b);
            if (new double[] { -1, 1 }.Any(a => new double[] { 0.05, 2 * b.B }.Any(s => { double u = t.Fx - q[3] * a * (b.A - 0.01) + q[2] * s, v = t.Fy + q[2] * a * (b.A - 0.01) + q[3] * s; return !p.Trong(u, v) || n.Mb.Vach.TrongTuong(u, v, LoaiVach.TatCa); }))) return null;
            return n.Chan.Concat(n.Canh).Concat(neChu ? n.Chu : new List<BtKhoi>()).Any(k => BtCham(t.K, k, 0.02)) || n.Mb.Cua.Exists(c => c.Loai != LoaiVach.Kinh && (c.A == i || c.B == i) && BtCham(t.K, new BtKhoi { X = c.X, Y = c.Y, Ux = c.Ux, Uy = c.Uy, A = c.Rong / 2, B = BT_TRUOC_CUA }, 0)) ? null : t;
        }

        /// Còi đèn và đèn cảnh báo ngoài cửa: cạnh nhau ngay trên ô cửa; vướng cánh mở ra, chữ thì sang cạnh cửa. Cửa chung đã có đèn này thì thôi.
        static void KbTrenCua(GoiSpec g, BtNen n, int ngoai, CuaMp cua, KbKieu c)
        {
            if (n.Mb.Tb.Exists(t => t.Ma == c.Den && BtToiCua(cua, t.X, t.Y) < 1.5)) { n.Bao.Add("cửa " + n.O(cua.X, cua.Y) + " đã có đèn cảnh báo xả: dùng chung, không vẽ thêm"); return; }
            BtCo den = BtLayCo(g, c.Den), coi = BtLayCo(g, KB_COI); BtDo a = BtTrenCua(n, ngoai, cua, den), b = BtTrenCua(n, ngoai, cua, coi); double r = (den.A + coi.A + BT_HO) / 2;
            Action<BtDo, double> doi = (d, x) => { d.X += cua.Ux * x; d.Y += cua.Uy * x; d.K.X += cua.Ux * x; d.K.Y += cua.Uy * x; d.Fx += cua.Ux * x; d.Fy += cua.Uy * x; }; doi(a, -r); doi(b, r);
            Func<BtDo, bool> vuong = d => n.Chan.Concat(n.Canh).Concat(n.Chu).Any(x => BtCham(d.K, x, 0.02)); List<BtDo> ds = new List<BtDo> { a, b };
            if (ngoai >= 0 && ds.Exists(d => vuong(d))) { List<BtDo> x = BtCanhCua(n, ngoai, cua, BtSo("nut_cach_cua"), 0, den, coi); if (x != null) ds = x; }
            foreach (BtDo d in ds) { if (vuong(d)) d.Nhac = "trước cửa vướng cánh, chữ hoặc ký hiệu khác: soát lại chỗ đặt"; n.Them(d); }
        }

        /// Số nét trong bề dày tường sau lưng d: tường đặc hai nét, cửa sổ ba, bốn nét.
        static int KbNetTuong(BtNen n, BtDo d) { return KB_DO.Max(a => { double s = a * d.Co.A, x = d.Fx + d.Nx * 0.03 - d.Ny * s, y = d.Fy + d.Ny * 0.03 + d.Nx * s; return new CoVach[] { n.Net, n.Thuong }.Sum(w => w.Cat(x, y, x - d.Nx * 0.4, y - d.Ny * 0.4, LoaiVach.TatCa | LoaiVach.LoMo).Count); }); }

        // ---------- bình ----------
        /// Dãy bình sát một mặt tường, xa cửa nhất; một hàng không đủ thì hai, ba hàng.
        static List<BtDo> KbDayBinh(BtNen n, int i, BtCo co, int so, CuaMp cua)
        {
            foreach (bool nhe in new bool[] { false, true }) for (int hang = 1; hang <= 3; hang++)
            {
                int cot = (so + hang - 1) / hang; double buoc = 2 * co.A + BT_HO, sau = 2 * co.B + BT_HO, xa = -1; List<BtDo> tot = null;
                foreach (double[] vg in KbVong(n, i))
                    for (double s = 0; s < vg[1]; s += 0.1)
                    {
                        List<BtDo> ds = new List<BtDo>(); double[] q0 = null;
                        for (int j = 0; j < cot && ds != null; j++)
                        {
                            double[] q = BtTaiVien(n, i, (int)vg[0], s + co.A + 0.05 + j * buoc); q0 = q0 ?? q; BtDo d = q[2] * q0[2] + q[3] * q0[3] < 0.99 ? null : KbThu(n, i, q, co, nhe);
                            if (d == null) { ds = null; break; }
                            for (int t = 0; t < hang && ds != null; t++)
                            {
                                if (t * cot + j >= so) continue;
                                BtDo e = BtGan(i, d.Fx + d.Nx * sau * t, d.Fy + d.Ny * sau * t, d.Nx, d.Ny, co); if (t > 0 && (!n.Mb.Phong[i].Trong(e.K.X, e.K.Y) || n.Chan.Concat(n.Chu).Any(x => BtCham(e.K, x, 0.02)) || n.Mb.Vach.TrongTuong(e.K.X, e.K.Y, LoaiVach.TatCa))) ds = null; else ds.Add(e);
                            }
                        }
                        if (ds == null) continue; double r = ds.Min(d => BtToiCua(cua, d.X, d.Y)); if (r > xa + 0.01) { xa = r; tot = ds; }
                    }
                if (tot != null) return tot;
            }
            return new List<BtDo>();
        }

        /// Bình sol-khí chia đều theo tường; chỗ vướng thì xê dịch dọc tường tới nửa bước.
        static List<BtDo> KbTreo(BtNen n, int i, BtCo co, int so)
        {
            double[] vg = KbVong(n, i).OrderByDescending(v => v[1]).First(); List<BtDo> kq = new List<BtDo>(), tot = kq;
            for (int lan = 0; lan < 10; lan++)
            {
                kq = new List<BtDo>(); double buoc = vg[1] / so;
                for (int j = 0; j < so; j++)
                    for (double t = 0; t < buoc / 2; t = t > 0 ? -t : 0.1 - t)
                    {
                        double[] q = BtTaiVien(n, i, (int)vg[0], (j + lan % 5 / 5.0) * buoc + t); BtDo d = KbThu(n, i, q, co, lan >= 5);
                        if (d == null || kq.Exists(x => BtCham(x.K, d.K, 0.05))) continue;
                        d.Goc = Math.Atan2(-d.Ny, -d.Nx) - Math.PI / 2; double cx = (co.X0 + co.X1) / 2; d.X = d.Fx + d.Nx * co.Y1 - Math.Cos(d.Goc) * cx; d.Y = d.Fy + d.Ny * co.Y1 - Math.Sin(d.Goc) * cx; kq.Add(d); break; // giá treo quay vào tường, miệng phun vào phòng
                    }
                if (kq.Count > tot.Count) tot = kq; if (tot.Count == so) break;
            }
            if (tot.Count < so) n.Bao.Add("chỉ còn chỗ tường cho " + tot.Count + " trên " + so + " bình sol-khí"); return tot;
        }

        /// Các vòng ranh của phòng: {số vòng, chu vi}.
        static IEnumerable<double[]> KbVong(BtNen n, int i) { return BtVien(n, i).GroupBy(e => e[4]).Select(x => new double[] { x.Key, x.First()[6] }); }
        static List<BtDo> KbThuTu(List<BtDo> ds, BtKhoi tu) // gần nhất trước
        {
            List<BtDo> con = ds.ToList(), kq = new List<BtDo>(); double[] p = { tu.X, tu.Y };
            while (con.Count > 0) { BtDo d = con.OrderBy(x => TinhDoRoi.Cach(new double[] { x.X, x.Y }, p)).First(); con.Remove(d); kq.Add(d); p = new double[] { d.X, d.Y }; }
            return kq;
        }

        // ---------- cụm van bọt ----------
        class KbVan { public int Phong; public double Fx, Fy, Nx, Ny, Dai; public BtDo Xa; public List<BtDo> Osy = new List<BtDo>(); public List<double[]> Ong = new List<double[]>(); /* đoạn ống {từ, tới} dọc trục, m tính từ mặt tường */ }
        const double KB_NUA_VAN = 0.32;  // m: nửa bề ngang cụm van tính từ trục ống
        const double KB_XUYEN = 0.3;     // m: ống đi xuyên tường ra phía ngoài

        /// Từ tường vào phòng: van khoá giám sát, van xả tràn (hoặc van điện từ), van khoá giám sát. Chỗ: tường ngoài, gần "van" người dùng khai, không khai thì gần tủ nhất.
        static KbVan KbTimVan(GoiSpec g, BtNen n, HnMb k, int i, KbKieu c, double[] muon, BtDo tu)
        {
            BtCo osy = BtLayCo(g, c.Osy), xa = BtLayCo(g, c.Van); bool dung = c.Van == KB_TRAN; double[] chan = dung ? CvChan(g, c.Van) : new double[] { 0, 0 }; double cao = dung ? KbDinhTruc(g, c.Van, chan) - chan[1] : xa.X1 - xa.X0, lo = osy.X1 - osy.X0, dai = 0.15 + lo + 0.05 + cao + 0.05 + lo + 0.25;
            BtCo gop = new BtCo { Ma = c.Van, X0 = -KB_NUA_VAN, X1 = KB_NUA_VAN, Y0 = 0, Y1 = dai }; BtDo tot = null; double diem = double.MaxValue; bool long_ = false;
            foreach (bool nhe in new bool[] { false, true }) foreach (double[] vg in KbVong(n, i))
                for (double s = 0; s < vg[1] && (!nhe || tot == null || long_); s += 0.1)
                {
                    double[] q = BtTaiVien(n, i, (int)vg[0], s); double d = muon != null ? TinhDoRoi.Cach(q, muon) : tu != null ? TinhDoRoi.Cach(q, new double[] { tu.X, tu.Y }) : 0; if (d >= diem) continue;
                    BtDo b = KbThu(n, i, q, gop, nhe); if (b == null) continue; d += 4 * k.Cot.Count(t => BtCham(b.K, t, 0.02)); // HnCot nhận nhầm cả món đồ cỡ cột: chỉ phạt, mặt cột thật thì KbThu đã loại
                    if (muon == null && n.Mb.PhongTai(b.Fx - b.Nx * 0.6, b.Fy - b.Ny * 0.6) >= 0) d += 20; if (nhe) d += 6 * Math.Max(0, KbNetTuong(n, b) - 2); if (d < diem) { diem = d; tot = b; long_ = nhe; }
                }
            if (tot == null || muon != null && TinhDoRoi.Cach(new double[] { tot.Fx, tot.Fy }, muon) > 3) return null; if (long_) n.Bao.Add("cụm van xả " + n.O(tot.Fx, tot.Fy) + " đứng trước mảng tường có nét lạ trong bề dày (có thể là cửa sổ): soát lại, khai \"van\" [x,y] để dời");
            KbVan v = new KbVan { Phong = i, Fx = tot.Fx, Fy = tot.Fy, Nx = tot.Nx, Ny = tot.Ny, Dai = dai }; n.Chan.Add(tot.K); double t0 = 0.15, t1 = t0 + lo + 0.05, t2 = t1 + cao + 0.05;
            double ngang = Math.Atan2(v.Ny, v.Nx); while (ngang > Math.PI / 2 + 0.02) ngang -= Math.PI; while (ngang <= -Math.PI / 2 + 0.02) ngang += Math.PI;
            Func<BtCo, double, BtDo> nam = (b, t) => KbDatVan(b, v, t + lo / 2, ngang, 0, 0); v.Osy.Add(nam(osy, t0)); v.Osy.Add(nam(osy, t2));
            if (!dung) v.Xa = KbDatVan(xa, v, t1 + cao / 2, ngang, 0, 0);
            else { double goc = ngang - Math.PI / 2; bool lat = Math.Cos(goc + Math.PI / 2) * v.Nx + Math.Sin(goc + Math.PI / 2) * v.Ny < 0; if (Math.Cos(goc) < -0.02 || Math.Abs(Math.Cos(goc)) <= 0.02 && Math.Sin(goc) < 0) { goc += Math.PI; lat = !lat; } v.Xa = KbDatVan(xa, v, lat ? t1 + cao : t1, goc, chan[0], chan[1]); }
            v.Ong.Add(new double[] { -KB_XUYEN, t0 }); v.Ong.Add(new double[] { t0 + lo, t1 }); v.Ong.Add(new double[] { t1 + cao, t2 }); v.Ong.Add(new double[] { t2 + lo, dai }); return v;
        }

        /// Ký hiệu có điểm (ax, ay) trong block nằm trên trục ống, cách mặt tường t m.
        static BtDo KbDatVan(BtCo b, KbVan v, double t, double goc, double ax, double ay)
        {
            double u = Math.Cos(goc), w = Math.Sin(goc), x = v.Fx + v.Nx * t - (u * ax - w * ay), y = v.Fy + v.Ny * t - (w * ax + u * ay), cx = (b.X0 + b.X1) / 2, cy = (b.Y0 + b.Y1) / 2;
            return new BtDo { Ma = b.Ma, Co = b, Phong = v.Phong, X = x, Y = y, Goc = goc, K = new BtKhoi { X = x + u * cx - w * cy, Y = y + w * cx + u * cy, Ux = u, Uy = w, A = b.A, B = b.B } };
        }

        /// Đỉnh trên của nét nằm trên trục đứng đi qua chân ký hiệu, m.
        static double KbDinhTruc(GoiSpec g, string ma, double[] chan)
        {
            double tl, kq = chan[1]; foreach (ObjectId id in (BlockTableRecord)g.Tr.GetObject(KL_Khoi(g.Db, g.Tr, ma, out tl), OpenMode.ForRead)) { Curve c = g.Tr.GetObject(id, OpenMode.ForRead) as Curve; if (c == null || c.Closed) continue; foreach (Point3d q in new Point3d[] { c.StartPoint, c.EndPoint }) if (Math.Abs(q.X * 0.001 * tl - chan[0]) < 0.002) kq = Math.Max(kq, q.Y * 0.001 * tl); }
            return kq;
        }

        static void KbVeVan(GoiSpec g, HnMb k, BtNen n, KbVan v, int dn, string dau, SortedDictionary<string, int> dem, List<object> dat)
        {
            ObjectId lop = DamBaoLopDay(g.Db, g.Tr, CaiDat.TenLop("ONG_DN" + dn)); Func<double, Point3d> w = t => k.W(v.Fx + v.Nx * t, v.Fy + v.Ny * t);
            foreach (double[] d in v.Ong) { HnThem(k, TaoPline(new List<Point3d> { w(d[0]), w(d[1]) }, false, lop), KB_DAU, dau); k.Ong.Add(new HnOng { X1 = v.Fx + v.Nx * d[0], Y1 = v.Fy + v.Ny * d[0], X2 = v.Fx + v.Nx * d[1], Y2 = v.Fy + v.Ny * d[1], Dn = dn }); }
            foreach (BtDo d in new BtDo[] { v.Osy[0], v.Xa, v.Osy[1] }) KbChen(g, k, n, d, dau, dem, dat);
        }

        // ---------- chèn, dây, câu dẫn ----------
        static void KbChen(GoiSpec g, HnMb k, BtNen n, BtDo d, string dau, SortedDictionary<string, int> dem, List<object> dat)
        {
            Entity e = (Entity)g.Tr.GetObject(ChenThietBi(g.Db, g.Tr, d.Co.V, k.W(d.X, d.Y), 0.001 / k.M, d.Goc), OpenMode.ForWrite); g.Ve++; Extents3d? x = HopBao(e); if (x.HasValue) MoHop(g, x.Value);
            TT_GhiXData(g.Db, g.Tr, e, new Dictionary<string, string> { { KB_DAU, HnDoi(dau, HnNeo(e), -1, "R") } }); k.Tb.Add(new HnTb { Ma = d.Ma, X = d.X, Y = d.Y, Goc = d.Goc, K = d.K });
            int c; dem.TryGetValue(d.Ma, out c); dem[d.Ma] = c + 1; dat.Add(new Dictionary<string, object> { { "ma", d.Ma }, { "p", n.Ra2(d.X, d.Y) }, { "goc", Math.Round(d.Goc * 180 / Math.PI, 1) } });
        }

        /// Một mạch từ tủ qua các thiết bị ds; lech: dời chỗ ra khỏi tủ dọc tường để ba mạch không chồng nhau. dem khác null thì đặt điện trở cuối. Trả m dây.
        static double KbNoi(GoiSpec g, HnMb k, BtNen n, BtKhoi tu, int lech, List<BtDo> ds, double goc, List<HnOng> day, ObjectId lop, string dau, SortedDictionary<string, int> dem, List<object> dat)
        {
            if (ds.Count == 0) return 0; double dai = 0; BtKhoi ra = new BtKhoi { X = tu.X + tu.Ux * lech * 0.15, Y = tu.Y + tu.Uy * lech * 0.15, Ux = tu.Ux, Uy = tu.Uy, A = Math.Max(0.05, tu.A - Math.Abs(lech) * 0.15), B = tu.B }; List<HnOng> moi = new List<HnOng>();
            int nha = ds[0].Phong, tuO = n.Mb.PhongTai(tu.X, tu.Y); Func<double, double, double> ngoai = (x, y) => { int j = n.Mb.PhongTai(x, y); return j == nha ? 0 : j < 0 || j == tuO ? 1.5 : 0.3; }; // dây đi trong phòng, qua phòng bên cũng được, không chạy dọc mặt ngoài cửa
            Func<BtKhoi, BtKhoi, double[], double[], double> phat = (k1, k2, a, b) =>
            {
                if (TinhDoRoi.Cach(a, b) < 0.01) return 0; HnOng o = new HnOng { X1 = a[0], Y1 = a[1], X2 = b[0], Y2 = b[1] }; BtKhoi q = HnKhoi(o);
                return 1.5 * n.Mb.Vach.Cat(a[0], a[1], b[0], b[1], LoaiVach.Tuong | LoaiVach.Kinh).Count + 3 * k.Cot.Count(t => BtCham(q, t, 0)) + 20 * k.Tb.Count(t => t.K != k1 && t.K != k2 && !(t.K == tu && k1 == ra) && BtCham(q, t.K, 0.03)) + 3 * k.Chu.Count(t => BtCham(q, t, 0.02))
                    + ngoai((a[0] + b[0]) / 2, (a[1] + b[1]) / 2) * o.L + day.Concat(moi).Sum(t => Math.Abs((o.X2 - o.X1) * (t.Y2 - t.Y1) - (o.Y2 - o.Y1) * (t.X2 - t.X1)) < 0.05 * o.L * t.L ? BtCham(q, HnKhoi(t), 0.08) ? 10 : 0 : KhiBotLoi.Cat(a, b, new double[] { t.X1, t.Y1 }, new double[] { t.X2, t.Y2 }) ? 2.0 : 0);
            };
            Action<BtKhoi, BtKhoi> noi = (a, b) =>
            {
                double diem; List<double[]> l = KhiBotLoi.Di(new double[] { a.X, a.Y }, new double[] { b.X, b.Y }, goc, (x, y) => phat(a, b, x, y), out diem); KbCatDau(l, a == ra ? tu : a); l.Reverse(); KbCatDau(l, b); l.Reverse(); if (l.Count < 2 || TinhDoRoi.Cach(l[0], l[l.Count - 1]) < 0.01) return;
                HnThem(k, TaoPline(l.Select(x => k.W(x[0], x[1])).ToList(), false, lop), KB_DAU, dau); for (int j = 0; j + 1 < l.Count; j++) { HnOng x = new HnOng { X1 = l[j][0], Y1 = l[j][1], X2 = l[j + 1][0], Y2 = l[j + 1][1] }; moi.Add(x); k.Ong.Add(x); dai += x.L; }
            };
            BtKhoi truoc = ra; foreach (BtDo d in ds) { noi(truoc, d.K); truoc = d.K; } day.AddRange(moi);
            if (dem == null) return dai;
            // Điện trở cuối ngay sau đầu cuối, ưu tiên đi tiếp dọc hàng
            BtCo r = BtLayCo(g, KB_CUOI); BtDo cuoi = ds[ds.Count - 1], tot = null; double it = double.MaxValue;
            for (int j = 0; j < 4; j++) foreach (double xa in new double[] { 0.6, 0.8 })
                {
                    double f = goc + j * Math.PI / 2, x = cuoi.X + xa * Math.Cos(f), y = cuoi.Y + xa * Math.Sin(f); if (!n.Mb.Phong[cuoi.Phong].Trong(x, y)) continue;
                    double f1 = goc; if (j % 2 == 1) f1 += Math.PI / 2; BtDo d = new BtDo { Ma = r.Ma, Co = r, X = x, Y = y, Goc = f1, K = new BtKhoi { X = x, Y = y, Ux = Math.Cos(f1), Uy = Math.Sin(f1), A = r.A, B = r.B } };
                    double e = xa + (n.Mb.Phong[cuoi.Phong].ToiRanh(x, y) < r.A ? 5 : 0) + 8 * k.Tb.Count(t => BtCham(t.K, d.K, 0.03)) + 4 * k.Chu.Concat(k.Cot).Count(t => BtCham(t, d.K, 0.02)) + 4 * day.Count(t => BtCham(HnKhoi(t), d.K, 0.03)) + phat(cuoi.K, d.K, new double[] { cuoi.X, cuoi.Y }, new double[] { x, y }); if (e < it) { it = e; tot = d; }
                }
            if (tot == null) { n.Bao.Add("sau đầu " + n.O(cuoi.X, cuoi.Y) + " không có chỗ cho điện trở cuối, chưa vẽ"); return dai; }
            KbChen(g, k, n, tot, dau, dem, dat); moi.Clear(); noi(cuoi.K, tot.K); day.AddRange(moi); return dai;
        }

        /// Bỏ phần dây nằm trong ký hiệu q ở đầu l[0].
        static void KbCatDau(List<double[]> l, BtKhoi q)
        {
            Func<double[], double> ngoai = p => { double dx = p[0] - q.X, dy = p[1] - q.Y; return q.T == KB_TRON ? Math.Sqrt(dx * dx + dy * dy) - q.A : Math.Max(Math.Abs(dx * q.Ux + dy * q.Uy) - q.A, Math.Abs(dy * q.Ux - dx * q.Uy) - q.B); };
            while (l.Count > 2 && ngoai(l[1]) <= 0) l.RemoveAt(0); if (ngoai(l[1]) <= 0) { l.RemoveAt(0); return; }
            double a = 0, b = 1; double[] u = l[0], v = l[1]; if (ngoai(u) > 0) return; Func<double, double[]> tai = t => new double[] { u[0] + (v[0] - u[0]) * t, u[1] + (v[1] - u[1]) * t };
            for (int j = 0; j < 30; j++) { double t = (a + b) / 2; if (ngoai(tai(t)) > 0) b = t; else a = t; } l[0] = tai(b);
        }

        /// Chữ một hoặc hai dòng cạnh khối q, xa quá một cỡ chữ thì kéo đường dẫn. Né chữ, ký hiệu, dây, cột, rồi tường, rồi nét nền; ưu tiên nằm trong phòng i.
        static void KbChu(HnMb k, BtNen n, int i, BtKhoi q, string t, ObjectId lop, string dau)
        {
            string[] dong = t.Split('\n'); double f = GocNgang(), u = Math.Cos(f), v = Math.Sin(f), a = dong.Max(x => HnRong(k, x)) / 2, b = k.Cao * (0.7 + 0.85 * (dong.Length - 1)), cu = Math.Abs(q.Ux * u + q.Uy * v), cv = Math.Abs(q.Uy * u - q.Ux * v), hx = q.A * cu + q.B * cv, hy = q.A * cv + q.B * cu, diem = double.MaxValue;
            List<BtKhoi> can = k.Chu.Concat(k.Tb.Select(x => x.K)).Concat(k.Cot).Where(x => x != q).ToList(), ong = k.Ong.ConvertAll<BtKhoi>(HnKhoi); BtKhoi tot = null; HnOng dan = null; PhongMp p = n.Mb.Phong[i]; double h0 = k.Cao * 0.3;
            for (double y = 0; y <= 4; y += 0.25) for (double x = 0; x <= a + hx + 3; x += 0.25) foreach (int sy in new int[] { 1, -1 }) foreach (int sx in new int[] { 1, -1 })
                        {
                            if (y < hy + b + h0 && x < hx + a + h0) continue; double tx = x * sx, ty = y * sy, ho = Math.Max(Math.Max(0, y - hy - b), Math.Max(0, x - hx - a)), d = 0.15 * (x + y) + 0.6 * ho; if (d >= diem) continue;
                            BtKhoi c = new BtKhoi { X = q.X + u * tx - v * ty, Y = q.Y + v * tx + u * ty, Ux = u, Uy = v, A = a, B = b }; d += 3 * can.Count(z => BtCham(c, z, 0.05)) + 1.5 * ong.Count(z => BtCham(c, z, 0.05)); if (d >= diem) continue;
                            Func<CoVach, LoaiVach, int> cat = (w, l) => new double[] { -1, 0, 1 }.Sum(r => w.Cat(c.X - u * a - v * r * b, c.Y - v * a + u * r * b, c.X + u * a - v * r * b, c.Y + v * a + u * r * b, l).Count) + new double[] { -1, -0.3, 0.3, 1 }.Sum(r => w.Cat(c.X + u * a * r + v * b, c.Y + v * a * r - u * b, c.X + u * a * r - v * b, c.Y + v * a * r + u * b, l).Count);
                            d += Math.Min(6, 1.5 * cat(n.Net, LoaiVach.TatCa | LoaiVach.LoMo)) + Math.Min(2, 0.3 * cat(n.Thuong, LoaiVach.TatCa | LoaiVach.LoMo)) + (p.Trong(c.X, c.Y) ? 0 : 0.5) + (n.Mb.Vach.TrongTuong(c.X, c.Y, LoaiVach.TatCa) || n.Mb.Vach.TrongTuong(c.X + u * a, c.Y + v * a, LoaiVach.TatCa) || n.Mb.Vach.TrongTuong(c.X - u * a, c.Y - v * a, LoaiVach.TatCa) ? 2 : 0); if (d >= diem) continue;
                            HnOng l1 = null;
                            if (ho > k.Cao)
                            {
                                double ex = Math.Max(-hx, Math.Min(hx, tx)), ey = Math.Max(-hy, Math.Min(hy, ty)), gx = Math.Max(tx - a, Math.Min(tx + a, ex)), gy = ty + Math.Max(-b, Math.Min(b, ey - ty)); l1 = new HnOng { X1 = q.X + u * ex - v * ey, Y1 = q.Y + v * ex + u * ey, X2 = q.X + u * gx - v * gy, Y2 = q.Y + v * gx + u * gy }; double r = Math.Min(0.5, 0.08 / l1.L);
                                BtKhoi m = HnKhoi(new HnOng { X1 = l1.X1 + (l1.X2 - l1.X1) * r, Y1 = l1.Y1 + (l1.Y2 - l1.Y1) * r, X2 = l1.X2, Y2 = l1.Y2 }); d += 2 * can.Count(z => BtCham(m, z, 0.03));
                            }
                            if (d < diem) { diem = d; tot = c; dan = l1; }
                        }
            k.Chu.Add(tot); HnThem(k, TaoChu(k.G, k.W(tot.X, tot.Y), t, k.Cao / k.M, f * 180 / Math.PI, true, lop), KB_DAU, dau);
            if (dan != null) { HnThem(k, TaoPline(new List<Point3d> { k.W(dan.X1, dan.Y1), k.W(dan.X2, dan.Y2) }, false, lop), KB_DAU, dau); k.Chu.Add(HnKhoi(dan)); }
        }

        /// Câu dẫn ba dòng quanh điểm q (tờ nước, tờ báo cháy chung), dời tới 3 m để khỏi đè chữ, ống, ký hiệu.
        static void KbCau(GoiSpec g, Point3d q, string cau, ObjectId lop, string dau)
        {
            double m = HeSoMet(g.Db), r = 8 / m; HnMb k = KbGom(g, new double[] { q.X - r, q.Y - r, q.X + r, q.Y + r }, 0, 0); List<string> dong = new List<string> { "" };
            foreach (string w in cau.Split(' ')) if (dong[dong.Count - 1].Length + w.Length > 24) dong.Add(w); else dong[dong.Count - 1] = (dong[dong.Count - 1] + " " + w).Trim();
            List<BtKhoi> can = k.Chu.Concat(k.Tb.Select(x => x.K)).Concat(k.Ong.Select(HnKhoi)).Concat(k.Cot).ToList(); double rong = dong.Max(x => HnRong(k, x)) / 2, cao = dong.Count * k.Cao * 0.85, f = GocNgang(); BtKhoi tot = null; double diem = double.MaxValue;
            for (int a = -6; a <= 6; a++) for (int b = -6; b <= 6; b++) { BtKhoi x = new BtKhoi { X = q.X * m + a * 0.5, Y = q.Y * m + b * 0.5, Ux = Math.Cos(f), Uy = Math.Sin(f), A = rong, B = cao }; double d = 0.3 * Math.Sqrt(a * a + b * b) + 3 * can.Count(t => BtCham(x, t, 0.05)); if (d < diem - 1e-9) { diem = d; tot = x; } }
            HnThem(k, TaoChu(g, k.W(tot.X, tot.Y), string.Join("\n", dong), k.Cao / k.M, f * 180 / Math.PI, true, lop), KB_DAU, dau);
        }
    }
}
