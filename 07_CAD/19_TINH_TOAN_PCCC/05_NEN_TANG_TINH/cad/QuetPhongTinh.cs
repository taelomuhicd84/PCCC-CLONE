// Nền chung của phép tính 14, 17, 18 — đọc mặt bằng: cửa sổ quét ⇒ từng tầng (MatBangMp): phòng, tường, cửa, kính; thiết bị theo mã vật tư. C# 5.
// Nhận vùng, tách tầng, tên phòng, ô cửa đều gọi hàm có sẵn (NhanVung.cs, KhoiCung.cs, TuDongHk.cs, QuetHk.cs).
using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC
{
    public partial class Lenh
    {
        const double TT_MP_TUA = 0.15, TT_MP_HO_NHAC = 1, TT_MP_CUA_MIN = 0.3; // m, quy ước: ô hẹp hơn CUA_MIN không phải cửa; ranh cách nét tường trong thế là tựa vào tường; phòng hở nhiều hơn thế thì nhắc

        /// h: cửa sổ {x0, y0, x1, y1}, WCS, đơn vị bản vẽ. Mỗi mặt bằng có tên tầng một phần tử; tầng nào hỏng thì ghi luuY và bỏ qua, hỏng hết thì ném lỗi.
        /// Tầng chưa có vùng trên layer PCCC_VUNG thì máy tự nhận và VẼ vùng ở đó như PCCC_TT_HK_TUDONG.
        static List<MatBangMp> TT_MpQuet(Document doc, double[] h, List<string> luuY)
        {
            TT_CanModel(doc.Editor);
            KiemDonVi(doc);
            double m = HeSoMet(doc.Database);
            if ((h[2] - h[0]) * m < 1 || (h[3] - h[1]) * m < 1) throw new System.Exception("cửa sổ quét nhỏ hơn 1 m: bấm hai góc quanh cả mặt bằng");
            List<MatBangMp> kq = new List<MatBangMp>(); List<string> hong = new List<string>();
            int han = hanChot;                                          // spec có hạn chung; lệnh gõ tay đặt hạn từng tầng, như TT_HkCaLuot
            foreach (TT_TangHk t in TT_HkTachTang(doc.Database, h, m))
            {
                try
                {
                    if (han == 0) hanChot = (Environment.TickCount + HAN_SPEC_S * 1000) | 1;
                    kq.Add(TT_MpTang(doc, t, m, luuY));
                }
                catch (System.Exception ex)
                {
                    if (TT_HkPhaiDung(ex, han)) throw;
                    hong.Add((t.Ten == "" ? "Cửa sổ quét" : t.Ten) + ": " + ex.Message);
                }
                finally { hanChot = han; }
            }
            if (kq.Count == 0) throw new System.Exception(string.Join("; ", hong));
            luuY.AddRange(hong.Select(s => s + ". Tầng này chưa tính."));
            return kq;
        }

        static MatBangMp TT_MpMatBang(Document doc, TT_TangHk t, double m, List<string> luuY)
        {
            Database db = doc.Database;
            string o = t.Ten == "" ? "" : t.Ten + ": ";
            double[] g = { t.H[0] * m, t.H[1] * m };
            MatBangMp mb = new MatBangMp { Ten = t.Ten, Chu = t.Chu, SoTang = t.SoTang, GocX = g[0], GocY = g[1], M = m, H = t.H };
            Func<List<List<Point2d>>> docVung = () => VungCoSan(db).Where(d => d.Count > 2 && TT_HkTrong(t.H, DiemTrongMat(d))).ToList();
            List<List<Point2d>> co = docVung();
            if (co.Count == 0)
            {
                string ho = TT_HkNhanVung(doc.Editor, db, t.H, m);
                TT_MpTheoMat(db, t.H, m, o, mb.LuuY);                       // LocNetMp.cs
                co = docVung();
                if (co.Count == 0) throw new System.Exception("bộ nhận vùng không ra gian phòng nào: vẽ polyline kín quanh từng phòng trên layer " + LAYER_VUNG + " rồi chạy lại");
                mb.LuuY.Add(o + "máy tự nhận " + co.Count + " vùng, vẽ trên layer " + LAYER_VUNG + ": soát ranh vùng trước khi dùng kết quả.");
                if (ho != "") mb.LuuY.Add(o + "có tên trên bản vẽ mà không nhận ra vùng: " + ho + ". Cần tính thì vẽ polyline kín trên layer " + LAYER_VUNG + " rồi chạy lại.");
            }
            else mb.LuuY.Add(o + "dùng " + co.Count + " vùng có sẵn trên layer " + LAYER_VUNG + ", máy không tự nhận thêm vùng.");

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                NenKhoi nk = DungNenKhoi(db, tr, false, t.H);
                List<Point2d[]> cat = new List<Point2d[]>(nk.DsCat);    // TT_HkGopHanhLang ghi thêm vào DsCat
                List<TT_VungHk> ds = new List<TT_VungHk>();
                foreach (List<Point2d> d in co)
                {
                    TT_VungHk v = TT_HkVungMoi(d, m);
                    if (v.A >= 0.01 && !ds.Exists(c => TT_HkTrung(v, c))) ds.Add(v);
                }
                List<string> ngo, qua = new List<string>();
                TT_HkGopHanhLang(db, tr, ds, nk, ThamSoHk.TaoCongTrinh(), m, qua, out ngo);
                int chinh = ds.Count; List<string> lyDo = new List<string>();
                foreach (KeyValuePair<List<Point2d>, string> b in TT_HkVungBo(db, tr, t.H, m)) // buồng thang, thang máy, WC, hộp kỹ thuật
                {
                    Point2d p = DiemTrongMat(b.Key);
                    if (ds.Exists(v => TrongDaGiac(v.D, p) && !v.Lo.Exists(l => TrongDaGiac(l.D, p)))) continue;
                    ds.Add(TT_HkVungMoi(b.Key, m)); lyDo.Add(b.Value == "" ? "bộ nhận vùng bỏ" : b.Value);
                }
                string[] ten = TT_HkTenPhong(db, tr, ds, m);
                int[] tt = Enumerable.Range(0, ds.Count).OrderByDescending(i => ds[i].A).ToArray(); // lớn trước: lỗ của lỗ không bị trừ hai lần
                int chong = 0;
                for (int a = 0; a < tt.Length; a++)
                    for (int b = a + 1; b < tt.Length; b++)
                    {
                        TT_VungHk lon = ds[tt[a]], nho = ds[tt[b]];
                        int qh = TT_HkQuanHe(nho, lon, 0.005 / m);
                        Point2d p = DiemTrongMat(nho.D);
                        if (qh == 3) chong++;
                        else if (qh == 1 && !lon.Lo.Exists(l => TrongDaGiac(l.D, p))) lon.Lo.Add(nho);
                    }
                if (chong > 0) mb.LuuY.Add(o + chong + " cặp vùng chồng một phần lên nhau: thiết bị ở chỗ chồng chỉ tính cho một phòng, sửa ranh trên layer " + LAYER_VUNG + ".");
                for (int i = 0; i < ds.Count; i++)
                {
                    PhongMp p = new PhongMp { Ten = ten[i], LyDoBo = i < chinh ? "" : lyDo[i - chinh], Bien = TT_HkCucBo(ds[i].D, g, m) };
                    if (p.LyDoBo != "" && TT_HK_KHONG_TEN.IsMatch(p.Ten)) p.Ten = char.ToUpper(p.LyDoBo[0]) + p.LyDoBo.Substring(1);
                    foreach (TT_VungHk l in ds[i].Lo) p.Lo.Add(TT_HkCucBo(l.D, g, m));
                    NhomHk n = PhanLoaiHk.Nhom(p.Ten);
                    p.HanhLang = p.LyDoBo == "" && (n == NhomHk.HanhLang || ds[i].Manh.Count > 0 || n == NhomHk.ChuaRo && (LaHanhLangKhoi(nk, ds[i].D) || TT_MpDangHanhLang(p)));
                    if (p.HanhLang && TT_HK_KHONG_TEN.IsMatch(p.Ten)) p.Ten = "Hành lang " + p.Ten.Substring(5);
                    mb.Phong.Add(p);
                }
                TT_MpVach(nk, cat, mb, g, o);
                tr.Commit();
            }
            if (t.SoTang > 1) mb.LuuY.Add(o + "mặt bằng \"" + t.Chu + "\" dùng cho " + t.SoTang + " tầng: kết quả là của MỘT tầng.");
            luuY.AddRange(mb.LuuY);
            return mb;
        }

        /// Tường, cột từ khối cứng; ô giữa hai đầu tường xếp thành cửa, kính hay ô trống; đo chỗ ranh phòng không tựa vào đâu.
        static void TT_MpVach(NenKhoi nk, List<Point2d[]> cat, MatBangMp mb, double[] g, string o)
        {
            double m = nk.M; List<Vach> ds = new List<Vach>(), mo = new List<Vach>();
            foreach (KhoiRan k in nk.Khoi) ds.Add(new Vach { Loai = LoaiVach.Tuong, Kin = true, Vong = k.Vong.ConvertAll(v => TT_HkCucBo(v, g, m)) });
            foreach (List<Point2d> q in nk.Cau)
            {
                KiemEsc();
                if (q.Count != 4) continue;
                int c = TT_HkCuaO(nk, q);
                LoaiVach loai = c == 0 ? LoaiVach.LoMo : q[1].GetDistanceTo(q[2]) * m < TT_MP_CUA_MIN ? LoaiVach.Tuong : LaCuaSo(nk, q) ? LoaiVach.Kinh : LoaiVach.Cua; // ô ngắn có nét ngang: góc tường, không phải cửa
                (c == 0 ? mo : ds).Add(new Vach { Loai = loai, Kin = true, Vong = new List<List<double[]>> { TT_HkCucBo(q, g, m) } });
                TT_MpCua(nk, mb, loai, q[1] + (q[0] - q[1]) * 0.5, q[2] + (q[3] - q[2]) * 0.5, q[1].GetDistanceTo(q[2]) * m, c != 2, g);
            }
            foreach (Point2d[] s in nk.DsCua)
            {
                ds.Add(new Vach { Loai = LoaiVach.Cua, Vong = new List<List<double[]>> { TT_HkCucBo(s.ToList(), g, m) } });
                TT_MpCua(nk, mb, LoaiVach.Cua, s[0], s[1], s[0].GetDistanceTo(s[1]) * m, true, g);
            }
            // Nét tường vẽ suốt qua ô cửa: bộ nhận vùng thấy tường đặc, chỉ còn ký hiệu cánh. Ghi vào danh sách cửa (phép tính 14 cần), còn tia vẫn tính như qua tường
            int suot = 0;
            foreach (Point2d[] s in TT_MpGhepCanh(nk)) if (TT_MpCua(nk, mb, LoaiVach.Cua, s[0], s[1], s[0].GetDistanceTo(s[1]) * m, true, g)) suot++;
            if (suot > 0) mb.LuuY.Add(o + suot + " cửa có nét tường vẽ suốt qua ô: đã đếm là cửa, nhưng ánh sáng và âm qua đó đang tính như qua tường.");
            mb.Vach = new CoVach(ds);
            int chuaChac = mb.Cua.Count(c => !c.Chac);
            if (chuaChac > 0) mb.LuuY.Add(o + chuaChac + " ô có nét chắn ngang mà không chắc là cửa, đang coi là cửa đóng.");

            mo.AddRange(cat.Select(s => new Vach { Loai = LoaiVach.LoMo, Vong = new List<List<double[]>> { TT_HkCucBo(s.ToList(), g, m) } }));
            CoVach tua = new CoVach(ds.Concat(mo).ToList());
            foreach (PhongMp p in mb.Phong.Where(x => x.LyDoBo == ""))
            {
                foreach (List<double[]> v in new List<List<double[]>>(p.Lo) { p.Bien })
                    for (int i = 0, j = v.Count - 1; i < v.Count; j = i++)
                    {
                        double dx = v[i][0] - v[j][0], dy = v[i][1] - v[j][1], dai = Math.Sqrt(dx * dx + dy * dy); int n = (int)Math.Ceiling(dai / 0.25);
                        for (int k = 0; k < n; k++) if (!tua.Gan(v[j][0] + dx * (k + 0.5) / n, v[j][1] + dy * (k + 0.5) / n, TT_MP_TUA)) p.RanhHo += dai / n;
                    }
            }
            List<PhongMp> hoTen = mb.Phong.FindAll(p => p.RanhHo > TT_MP_HO_NHAC);
            if (hoTen.Count > 0) mb.LuuY.Add(o + "ranh phòng không tựa vào tường nào đọc được, ánh sáng và âm đi xuyên qua chỗ đó: " + string.Join("; ", hoTen.Take(6).Select(p => p.Ten + " " + SoVn.VietGon(p.RanhHo, 1) + " m")) + (hoTen.Count > 6 ? "..." : "") + ".");
        }

        /// Đường cửa đóng của từng cánh ⇒ từng cửa: hai cánh thẳng hàng chạm nhau là một cửa, đường ngưỡng song song cách không quá 0,3 m là của cùng cánh.
        static List<Point2d[]> TT_MpGhepCanh(NenKhoi nk)
        {
            List<Point2d[]> kq = nk.DuongCua.Where(s => s[0].GetDistanceTo(s[1]) > 0).Select(s => new Point2d[] { s[0], s[1] }).ToList();
            for (int i = 0; i < kq.Count; i++)
                for (int j = i + 1; j < kq.Count; j++)
                {
                    Point2d o = kq[i][0]; Vector2d u = (kq[i][1] - o).GetNormal(), v = (kq[j][1] - kq[j][0]).GetNormal(), a = kq[j][0] - o, b = kq[j][1] - o;
                    double dai = kq[i][0].GetDistanceTo(kq[i][1]), t0 = Math.Min(a.DotProduct(u), b.DotProduct(u)), t1 = Math.Max(a.DotProduct(u), b.DotProduct(u));
                    if (Math.Abs(u.X * v.Y - u.Y * v.X) > 0.035 || Math.Abs(a.X * u.Y - a.Y * u.X) * nk.M > 0.3 || t0 > dai + 0.05 / nk.M || t1 < -0.05 / nk.M) continue;
                    kq[i] = new Point2d[] { o + u * Math.Min(0, t0), o + u * Math.Max(dai, t1) };
                    kq.RemoveAt(j); j = i;
                }
            return kq;
        }

        /// Ghi một ô a–b (hai đầu, giữa bề dày tường) vào mb.Cua: phòng hai bên, cánh, chiều mở. false: hai bên là cùng một phòng, hoặc ô đã ghi.
        static bool TT_MpCua(NenKhoi nk, MatBangMp mb, LoaiVach loai, Point2d a, Point2d b, double rong, bool chac, double[] g)
        {
            double m = nk.M, dai = a.GetDistanceTo(b);
            if (dai * m < TT_MP_CUA_MIN) return false;
            Vector2d u = (b - a) / dai, w = new Vector2d(-u.Y, u.X); Point2d c = a + (b - a) * 0.5;
            Func<double, int> ben = s =>
            {
                foreach (double xa in new double[] { 0.15, 0.3, 0.6 }) { Point2d p = c + w * (s * xa / m); int i = mb.PhongTai(p.X * m - g[0], p.Y * m - g[1]); if (i >= 0) return i; }
                return -1;
            };
            CuaMp k = new CuaMp { Loai = loai, X = c.X * m - g[0], Y = c.Y * m - g[1], Rong = rong, Ux = u.X, Uy = u.Y, A = ben(1), B = ben(-1), Chac = chac };
            if (k.A == k.B || mb.Cua.Exists(x => x.A + x.B == k.A + k.B && Math.Abs((k.X - x.X) * x.Ux + (k.Y - x.Y) * x.Uy) < Math.Max(x.Rong, k.Rong) / 2 && Math.Abs((k.X - x.X) * x.Uy - (k.Y - x.Y) * x.Ux) < 0.35)) return false; // cánh nằm trong ô đã ghi
            if (loai == LoaiVach.Cua)
            {
                // Cung quét của cánh nằm về phía mở: tâm hộp ký hiệu cửa lệch khỏi đường ô về phía nào
                HashSet<int> phia = new HashSet<int>(); double canh = double.NaN;
                for (int j = 0; j < nk.HopCua.Count; j++)
                {
                    double[] h = nk.HopCua[j]; Vector2d hc, v = new Point2d((h[0] + h[2]) / 2, (h[1] + h[3]) / 2) - c;
                    if (nk.HuongCua.TryGetValue(j, out hc) && Math.Abs(hc.X * u.Y - hc.Y * u.X) > 0.34) continue; // cửa của tường vuông góc
                    double d = v.DotProduct(w) * m;
                    if (Math.Abs(v.DotProduct(u)) > dai / 2 || Math.Abs(d) > 1.2) continue;
                    phia.Add(Math.Abs(d) < 0.15 ? 0 : Math.Sign(d));
                    double r = Math.Min(h[2] - h[0], h[3] - h[1]) * m; if (!(canh >= r)) canh = r;
                }
                if (phia.Count == 1 && !phia.Contains(0)) k.MoVe = phia.Contains(1) ? k.A : k.B;
                foreach (Point2d[] s in nk.DuongCua)
                {
                    Vector2d d = s[1] - s[0], v = s[0] + d * 0.5 - c;
                    if (Math.Abs(d.X * u.Y - d.Y * u.X) > 0.34 * d.Length || Math.Abs(v.DotProduct(u)) > dai / 2 || Math.Abs(v.DotProduct(w)) * m > 0.4) continue;
                    if (!(k.Canh >= d.Length * m)) k.Canh = d.Length * m;
                }
                if (double.IsNaN(k.Canh)) k.Canh = Math.Min(canh, k.Rong); // cung cánh vẽ rời: cạnh ngắn của hộp cung là bán kính quét
            }
            mb.Cua.Add(k);
            return true;
        }

        // ---------- thiết bị ----------

        /// Thiết bị có mã thoả laMa trong cửa sổ của từng mặt bằng, thêm vào mb.Tb (xoá danh sách cũ), đã gán phòng. Cách nhận mã như PCCC_BOC: thuộc tính MA_VT, tên block, block đã gán bằng PCCC_GAN, kể cả block lồng.
        static void TT_MpThietBi(Document doc, List<MatBangMp> ds, Func<string, bool> laMa, List<string> luuY)
        {
            Database db = doc.Database; double m = HeSoMet(db);
            foreach (MatBangMp mb in ds) mb.Tb.Clear();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BoiCanh bc = new BoiCanh { Tr = tr, Dm = DocDanhMuc(), Alias = DocAlias(), Khu = new List<Khu>(), HeSo = m, Kq = new KetQua() };
                HashSet<string> daCo = new HashSet<string>();
                Action<string, Point2d> them = delegate(string ma, Point2d p)
                {
                    MatBangMp mb = laMa(ma) ? ds.Find(x => TT_HkTrong(x.H, p)) : null;
                    if (mb == null || !daCo.Add(ma + "|" + Math.Round(p.X * m, 3) + "|" + Math.Round(p.Y * m, 3))) return; // bản copy đè
                    VatTu v = TimMa(bc.Dm, ma);
                    TbMp t = new TbMp { Ma = ma, Ten = v == null ? "" : v.ten, X = p.X * m - mb.GocX, Y = p.Y * m - mb.GocY };
                    mb.GanPhong(t); mb.Tb.Add(t);
                };
                int dem = 0;
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    if (++dem % 500 == 0) KiemEsc();
                    BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                    if (br != null) TT_MpGomTb(br, Matrix3d.Identity, 0, bc, them);
                }
                tr.Commit();
            }
            foreach (MatBangMp mb in ds)
            {
                string o = mb.Ten == "" ? "" : mb.Ten + ": ";
                mb.Tb = mb.Tb.OrderBy(t => t.Phong < 0 ? int.MaxValue : t.Phong).ThenByDescending(t => Math.Round(t.Y, 1)).ThenBy(t => t.X).ToList();
                int ngoai = mb.Tb.Count(t => t.Phong < 0), ngo = mb.Tb.Count(t => t.Ngo);
                if (ngoai > 0) luuY.Add(o + ngoai + " thiết bị nằm ngoài mọi phòng.");
                if (ngo > 0) luuY.Add(o + ngo + " thiết bị nằm giữa tường hai phòng, máy đang tính cho phòng gần hơn: dời hẳn sang mặt tường của phòng cần đặt.");
            }
        }

        static void TT_MpGomTb(BlockReference br, Matrix3d tf, int sau, BoiCanh bc, Action<string, Point2d> them)
        {
            if (!br.Visible || br is Table || br.Layer.StartsWith(LAYER_SO_DO, StringComparison.OrdinalIgnoreCase)) return; // như Duyet (BocKhoiLuong.cs)
            BlockTableRecord btr = (BlockTableRecord)bc.Tr.GetObject(br.BlockTableRecord, OpenMode.ForRead);
            if (btr.IsFromExternalReference || btr.IsDependent || btr.Name.StartsWith(KyHieuSd.TIEN_TO_BLOCK, StringComparison.OrdinalIgnoreCase)) return;
            string ma = MaThietBi(br, bc);
            if (ma == null)
            {
                if (sau >= SAU_TOI_DA || !CoThietBi(br.BlockTableRecord, bc)) return;
                foreach (ObjectId id in btr) { BlockReference con = bc.Tr.GetObject(id, OpenMode.ForRead) as BlockReference; if (con != null) TT_MpGomTb(con, tf * br.BlockTransform, sau + 1, bc, them); }
                return;
            }
            Point2d p = P2K(br.Position, tf);
            try
            {
                double[] h = HopWcs(br.GeometricExtents, tf);           // block của người khác: điểm chèn có khi nằm xa hình vẽ
                if (!TT_HkTrong(h, p)) p = new Point2d((h[0] + h[2]) / 2, (h[1] + h[3]) / 2);
            }
            catch (System.Exception) { } // block rỗng: không có hộp bao
            MInsertBlock mi = br as MInsertBlock;
            for (int r = 0; r < (mi == null ? 1 : mi.Rows); r++)
                for (int c = 0; c < (mi == null ? 1 : mi.Columns); c++)
                {
                    Vector3d d = mi == null ? new Vector3d() : new Vector3d(c * mi.ColumnSpacing, r * mi.RowSpacing, 0).RotateBy(br.Rotation, Vector3d.ZAxis).TransformBy(tf);
                    them(ma, new Point2d(p.X + d.X, p.Y + d.Y));
                }
        }
    }
}
