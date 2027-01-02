// Thao tác spec "to_in": từ bản vẽ đã có thiết bị ra bộ tờ nộp được: mỗi tầng mỗi hệ một tờ, kèm bìa, bìa hệ, danh mục. Đầu vào: 07_CAD/01_TRI_THUC_VE/TU_VUNG.md; cách bày: ve/to-in.md.
// Nền kiến trúc chép vào MỘT khối mỗi tầng, mỗi hệ chèn một lần; thiết bị của hệ CHUYỂN (giữ nguyên handle, XData) sang tờ của nó nên khối lượng không đếm lặp.
// An toàn: mọi việc trong một transaction con, lỗi hoặc số thiết bị trước và sau khác nhau thì bỏ hết; gọi lại thì đưa thiết bị về bản gốc theo đúng vị trí khối nền, xoá tờ cũ, dựng lại.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.KhoiLuong;
using TKPCCC.TinhToan;
using TKPCCC.ToIn;

namespace TKPCCC
{
    public partial class Lenh
    {
        // Dấu riêng của to_in, không ghi chung app TKPCCC_TT: thiết bị chuyển đi vẫn giữ nguyên dấu của thao tác đã vẽ nó.
        // loai: "khung" | "nen" | "hinh" (máy vẽ, gọi lại thì xoá) | "chuyen" (thiết bị của người dùng đã dời) | "rieng" (nét người dùng vẽ thêm trên tờ)
        const string TI_APP = "TKPCCC_TO", TI_NEN = "TKPCCC_NEN_";
        const double TI_HO_GOM = 0.5; // m, hai nét cách nhau dưới mức này là cùng một mặt bằng; 1 m thì kéo cả bảng, ghi chú, khung tên cũ vào hình

        class TI_Vat { public Entity E; public double[] H; public Dictionary<string, string> D; public string He, Ma; public bool KhungCu; }
        class TI_Tang { public string Ten; public double[] Hop, Hinh; public bool Khai; public List<TI_Vat> Nen = new List<TI_Vat>(); public Dictionary<string, List<TI_Vat>> He = new Dictionary<string, List<TI_Vat>>(); public int TyLe; public ObjectId Khoi; }
        /// Một tờ: mặt bằng của một tầng (T) hoặc hình chép nguyên (T null: sơ đồ, chi tiết).
        class TI_To
        {
            public HeTo He; public TI_Tang T; public string Ten, So; public double[] Hop, Hinh; public List<TI_Vat> Vat = new List<TI_Vat>(); public int TyLe; public double CaoBang; public double[] Bang; public Point3d P;
            public string Khoa { get { return He.Ma + "|" + Ten; } }
        }

        static Dictionary<string, string> TI_Doc(Entity e)
        {
            using (ResultBuffer rb = e.GetXDataForApplication(TI_APP))
            {
                if (rb == null) return null;
                Dictionary<string, string> kv = new Dictionary<string, string>();
                foreach (TypedValue t in rb.AsArray()) { string s = t.TypeCode == (short)DxfCode.ExtendedDataAsciiString ? Convert.ToString(t.Value) : ""; int i = s.IndexOf('='); if (i > 0) kv[s.Substring(0, i)] = s.Substring(i + 1); }
                return kv;
            }
        }
        /// Ghi dấu kèm handle (bản người dùng COPY ra có handle khác nên không bị coi là của máy). kv rỗng: gỡ dấu.
        static void TI_Ghi(Entity e, params string[] kv)
        {
            using (ResultBuffer rb = new ResultBuffer(new TypedValue((short)DxfCode.ExtendedDataRegAppName, TI_APP)))
            {
                for (int i = 0; i + 1 < kv.Length; i += 2) { string s = kv[i] + "=" + kv[i + 1]; rb.Add(new TypedValue((short)DxfCode.ExtendedDataAsciiString, s.Length > 250 ? s.Substring(0, 250) : s)); }
                if (kv.Length > 0) rb.Add(new TypedValue((short)DxfCode.ExtendedDataAsciiString, "h=" + e.Handle));
                e.XData = rb;
            }
        }
        static string TI_Lay(Dictionary<string, string> d, string k) { string v; return d != null && d.TryGetValue(k, out v) ? v : ""; }
        static bool TI_CuaMay(TI_Vat v) { string l = TI_Lay(v.D, "loai"); return (l == "khung" || l == "nen" || l == "hinh") && TI_Lay(v.D, "h") == v.E.Handle.ToString(); }
        static string TI_So(double x) { return x.ToString("R", CultureInfo.InvariantCulture); }
        static double TI_DocSo(string s) { double x; return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out x) ? x : 0; }
        static double[] TI_HopCua(Entity e) { Extents3d? x = e is MText ? GomKl.KL_HopChu(e) : HopBao(e); return x.HasValue ? new[] { x.Value.MinPoint.X, x.Value.MinPoint.Y, x.Value.MaxPoint.X, x.Value.MaxPoint.Y } : null; }
        /// Mở ghi cả khi layer bị khoá.
        static Entity TI_Mo(Transaction tr, Entity e) { return (Entity)tr.GetObject(e.ObjectId, OpenMode.ForWrite, false, true); }
        static void TI_Doi(Transaction tr, TI_Vat v, Matrix3d m) { TI_Mo(tr, v.E).TransformBy(m); v.H = TI_HopCua(v.E); }

        static List<TI_Vat> TI_Quet(GoiSpec g)
        {
            List<TI_Vat> ds = new List<TI_Vat>();
            foreach (ObjectId id in g.Ms) { Entity e = g.Tr.GetObject(id, OpenMode.ForRead) as Entity; if (e != null) ds.Add(new TI_Vat { E = e, H = TI_HopCua(e), D = TI_Doc(e) }); }
            double m = HeSoMet(g.Db); foreach (TI_Vat v in ds) v.KhungCu = v.H != null && TI_LaKhungCu(g, v, m);
            return ds;
        }

        static void OpToIn(GoiSpec g, Dictionary<string, object> o)
        {
            if (g.Db.CurrentSpaceId != SymbolUtilityServices.GetBlockModelSpaceId(g.Db)) throw new System.Exception("to_in chạy trong Model: chuyển về thẻ Model rồi gọi lại");
            Transaction cu = g.Tr; int ve = g.Ve, xoa = g.Xoa; Extents3d? hop = g.Hop;
            using (Transaction tr = g.Db.TransactionManager.StartTransaction())
            {
                g.Tr = tr;
                try
                {
                    RegAppTable rat = (RegAppTable)tr.GetObject(g.Db.RegAppTableId, OpenMode.ForRead);
                    if (!rat.Has(TI_APP)) { rat.UpgradeOpen(); RegAppTableRecord r = new RegAppTableRecord { Name = TI_APP }; rat.Add(r); tr.AddNewlyCreatedDBObject(r, true); }
                    Dictionary<string, object> kq = TI_Chay(g, o);
                    tr.Commit(); g.KqDoc.Add(kq);
                }
                catch (System.Exception) { g.Ve = ve; g.Xoa = xoa; g.Hop = hop; throw; } // tr bỏ: bản vẽ y như trước
                finally { g.Tr = cu; }
            }
        }

        static Dictionary<string, object> TI_Chay(GoiSpec g, Dictionary<string, object> o)
        {
            List<string> bao = new List<string>(); double m = HeSoMet(g.Db), mm = 0.001 / m;
            bool traVe = LayCo(o, "tra_ve", false);
            List<TI_Vat> vat = TI_Quet(g); HashSet<ObjectId> cuaNguoi = new HashSet<ObjectId>(vat.Where(v => !TI_CuaMay(v)).Select(v => v.E.ObjectId));
            KetQua truoc = DemTrongVung(g.Db, g.Tr, vat.Select(v => v.E.ObjectId), g.Dm);

            // --- 1. tờ cũ: đưa thiết bị về bản gốc, xoá cái máy vẽ ---
            List<TI_Vat> khungCu = vat.Where(v => TI_CuaMay(v) && TI_Lay(v.D, "loai") == "khung").ToList(); TI_Vat biaCu = khungCu.Find(v => TI_Lay(v.D, "khoa") == "bia");
            TI_Vat mauCu = khungCu.Find(v => v.E is BlockReference); Dictionary<string, string> ctCu = mauCu == null ? new Dictionary<string, string>() : TI_DocKhung(g.Tr, (BlockReference)mauCu.E);
            List<double[]> bietCho = khungCu.Where(v => v.H != null).Select(v => v.H).ToList();
            int veTruoc = TI_TraVe(g, vat, khungCu, bao);
            List<Dictionary<string, string>> cu = khungCu.Select(v => v.D).ToList();
            double[] choCu = biaCu == null ? null : biaCu.H;
            foreach (TI_Vat v in vat.Where(TI_CuaMay)) { TI_Mo(g.Tr, v.E).Erase(); g.Xoa++; }
            vat.RemoveAll(v => v.E.IsErased); TI_DonKhoi(g);
            Dictionary<string, object> kq = new Dictionary<string, object> { { "op", "to_in" } };
            if (traVe)
            {
                if (khungCu.Count == 0) throw new System.Exception("to_in tra_ve: bản vẽ chưa có tờ nào do to_in dựng");
                TI_SoDem(g, truoc, cuaNguoi, kq, bao); kq["tra_ve"] = veTruoc; if (bao.Count > 0) kq["canh_bao"] = bao; return kq;
            }

            o = TI_NhoKhai(o, biaCu);

            // --- 2. hệ của từng nét; tầng; hình đưa thẳng vào tờ ---
            TI_PhanHe(g, vat, bao);
            List<TI_To> hinh = TI_DocHinh(g, o, cu); List<TI_Tang> tang = TI_DocTang(g, o, cu, vat, m, bao);
            if (tang.Count + hinh.Count == 0) throw new System.Exception("to_in: không tìm được mặt bằng nào có thiết bị; khai \"hop\" [[x1,y1,x2,y2],...] quanh từng mặt bằng và \"ten\" [tên tầng,...]");
            HashSet<Entity> daLay = new HashSet<Entity>();
            foreach (TI_To h in hinh) { h.Vat = vat.Where(v => v.H != null && LoiTo.Trong(v.H, h.Hop) >= 0.5 && !LoiTo.Trum(v.H, h.Hop) && daLay.Add(v.E)).ToList(); if (h.Vat.Count == 0) throw new System.Exception("to_in: hình \"" + h.Ten + "\" không có nét nào trong hộp"); h.Hinh = TI_HopChung(h.Vat, h.Hop); }
            foreach (TI_Tang t in tang) TI_LayTang(g, t, vat.Where(v => !daLay.Contains(v.E)).ToList(), m, bao);

            // --- 3. danh sách tờ ---
            List<HeTo> he = TI_DocHe(o, tang, hinh); Dictionary<string, object> dau = Lay(o, "dau_so") as Dictionary<string, object> ?? new Dictionary<string, object>(); bool soDoTruoc = LayCo(o, "so_do_truoc", false);
            List<List<TI_To>> bo = new List<List<TI_To>>();
            foreach (HeTo h in he)
            {
                List<TI_To> mb = tang.Where(t => t.He.ContainsKey(h.Ma) && t.He[h.Ma].Exists(v => v.Ma != null)).Select(t => new TI_To { He = h, T = t, Ten = "MẶT BẰNG " + h.Mb + " " + t.Ten, Hop = t.Hop, Vat = t.He[h.Ma], Hinh = t.Hinh, TyLe = t.TyLe }).ToList(),
                    hh = hinh.Where(x => x.He == h).ToList();
                List<TI_To> ds = soDoTruoc ? hh.Concat(mb).ToList() : mb.Concat(hh).ToList();
                if (ds.Count == 0) { bao.Add("Hệ " + h.Ma + " không có thiết bị ở tầng nào: không lập tờ."); continue; }
                string ma = LayChu(dau, h.Ma, h.Ma); for (int i = 0; i < ds.Count; i++) ds[i].So = LoiTo.SoHieu(ma, i + 1);
                bo.Add(ds);
            }
            if (bo.Count == 0) throw new System.Exception("to_in: không hệ nào có thiết bị trong các mặt bằng đã nhận");
            List<TI_To> to = bo.SelectMany(x => x).ToList();
            List<string> trung = LoiTo.Trung(to.Select(t => t.So)); if (trung.Count > 0) throw new System.Exception("to_in: trùng số tờ " + string.Join(", ", trung) + ": sửa \"dau_so\"");
            trung = LoiTo.Trung(to.Select(t => t.Khoa)); if (trung.Count > 0) throw new System.Exception("to_in: trùng tên tờ \"" + string.Join("\", \"", trung) + "\": khai \"ten\" cho từng mặt bằng");
            TI_BaoNgoai(vat, to, bao);

            // --- 4. khung, tỉ lệ, chỗ bảng ký hiệu ---
            IList ov = Lay(o, "o_ve") as IList; if (ov != null && ov.Count != 4) throw new System.Exception("\"o_ve\" phải là [x0,y0,x1,y1]");
            TI_Khung k = TI_ChonKhung(g, LayChu(o, "khung", null), LayChu(o, "kho", "A3"), ov == null ? null : ov.Cast<object>().Select(x => D(x, "o_ve")).ToArray());
            foreach (TI_Tang t in tang) if (to.Exists(x => x.T == t)) TI_ChonTyLe(g, k, to.FindAll(x => x.T == t), mm, bao);
            foreach (TI_To t in to.Where(x => x.T == null)) t.TyLe = LoiTo.TyLe((t.Hinh[2] - t.Hinh[0]) / mm, (t.Hinh[3] - t.Hinh[1]) / mm, k.O[2] - k.O[0], (k.O[3] - k.O[1]) * (TI_CoTen(t) ? 1 : 0.9));
            TI_To qua = to.Find(t => t.TyLe == 0); if (qua != null) throw new System.Exception("to_in: " + qua.Ten + " rộng quá, không tỉ lệ nào lọt tờ: xem lại \"hop\"");
            int lon = to.Where(t => t.T != null).Select(t => t.TyLe).DefaultIfEmpty(0).Max(); if (lon > 200 && k.Kho < 1.9) bao.Add("Mặt bằng lớn nhất phải in 1/" + lon + ": nên dùng khổ lớn hơn (\"kho\":\"" + (k.Kho < 1.2 ? "A2" : "A1") + "\").");

            // --- 5. chỗ đặt cả bộ ---
            bool biaHe = LayCo(o, "bia_he", true); int tlBia = to.Max(t => t.TyLe);
            List<List<double[]>> co = new List<List<double[]>> { new List<double[]> { new[] { TI_A3R * k.Kho * tlBia * mm, TI_A3C * k.Kho * tlBia * mm }, new[] { TI_A3R * k.Kho * tlBia * mm, TI_A3C * k.Kho * tlBia * mm } } };
            foreach (List<TI_To> ds in bo) co.Add((biaHe ? new[] { new[] { TI_A3R * k.Kho * ds[0].TyLe * mm, TI_A3C * k.Kho * ds[0].TyLe * mm } } : new double[0][]).Concat(ds.Select(t => new[] { k.Rong * t.TyLe * mm, k.Cao * t.TyLe * mm })).ToList());
            List<List<double[]>> cho = LoiTo.Xep(co); HashSet<Entity> dichuyen = new HashSet<Entity>(to.SelectMany(t => t.Vat).Select(v => v.E));
            Point3d p0 = TI_ChonCho(g, o, vat.Where(v => !dichuyen.Contains(v.E)).ToList(), co, cho, choCu, bietCho, mm, bao);

            // --- 6. vẽ ---
            ObjectId lop = DamBaoLayer(g.Db, g.Tr, TI_LOP, 7), lopTen = DamBaoLayer(g.Db, g.Tr, TI_LOP_TEN, 1), lop0 = ((LayerTable)g.Tr.GetObject(g.Db.LayerTableId, OpenMode.ForRead))["0"];
            Dictionary<string, string> ct = TI_CongTrinh(o, ctCu, bao);
            foreach (TI_Tang t in tang.Where(t => to.Exists(x => x.T == t))) t.Khoi = TI_TaoNen(g, t);
            List<ObjectId> nen = new List<ObjectId>(); Func<int, int, Point3d> cho3 = (i, j) => new Point3d(p0.X + cho[i][j][0], p0.Y + cho[i][j][1], 0);
            double ub = k.Kho * tlBia * mm; List<string[]> dm = new List<string[]>(); int stt = 0;
            for (int i = 0; i < bo.Count; i++)
            {
                if (bo.Count > 1) dm.Add(new[] { new[] { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X" }[i], bo[i][0].He.Ten });
                foreach (TI_To t in bo[i]) dm.Add(new[] { (++stt).ToString(), t.So, t.Ten, t.T == null ? "–" : "1/" + t.TyLe });
            }
            TI_DanhDau(TI_Bia(g, cho3(0, 0), ub, LayChu(o, "ho_so", "HỒ SƠ THIẾT KẾ PHÒNG CHÁY VÀ CHỮA CHÁY"), LayChu(o, "hang_muc", bo.Count > 1 ? "PHÒNG CHÁY CHỮA CHÁY" : bo[0][0].He.Ten), ct, lop, lopTen), "bia", k, TI_GhiKhai(o));
            TI_DanhDau(TI_DanhMuc(g, cho3(0, 1), ub, dm, lop, lopTen, bao), "danh_muc", k);
            for (int i = 0; i < bo.Count; i++)
            {
                if (biaHe) TI_DanhDau(TI_BiaHe(g, cho3(i + 1, 0), k.Kho * bo[i][0].TyLe * mm, bo[i][0].He, lop, lopTen), "bia_" + bo[i][0].He.Ma, k);
                for (int j = 0; j < bo[i].Count; j++) { bo[i][j].P = cho3(i + 1, j + (biaHe ? 1 : 0)); TI_VeTo(g, k, bo[i][j], ct, mm, lop, lopTen, lop0, nen, bao); }
            }
            if (nen.Count > 0) using (ObjectIdCollection ids = new ObjectIdCollection(nen.ToArray())) ((DrawOrderTable)g.Tr.GetObject(g.Ms.DrawOrderTableId, OpenMode.ForWrite)).MoveToBottom(ids); // nền nằm dưới thiết bị

            // --- 7. tự soát ---
            TI_SoDem(g, truoc, cuaNguoi, kq, bao); TI_SoatTo(g, to, k, m, mm, bao);
            kq["so_to"] = to.Count; kq["goc_bo"] = new[] { Lt(p0.X - g.Gx), Lt(p0.Y - g.Gy) };
            kq["to"] = to.Select(t => new Dictionary<string, object> { { "so", t.So }, { "ten", t.Ten }, { "tl", t.TyLe }, { "hop", new[] { Lt(t.P.X - g.Gx), Lt(t.P.Y - g.Gy), Lt(t.P.X - g.Gx + k.Rong * t.TyLe * mm), Lt(t.P.Y - g.Gy + k.Cao * t.TyLe * mm) } } }).ToList();
            if (bao.Count > 0) kq["canh_bao"] = bao.Distinct().ToList();
            return kq;
        }

        // ---------- tờ cũ ----------

        /// Đưa mọi thứ của người dùng đang nằm trên tờ cũ về bản gốc. Mốc là khối nền (người dùng có dời, xoay cả tờ vẫn về đúng chỗ); hình không có nền thì theo khung.
        static int TI_TraVe(GoiSpec g, List<TI_Vat> vat, List<TI_Vat> khung, List<string> bao)
        {
            int n = 0, them = 0; HashSet<TI_Vat> xong = new HashSet<TI_Vat>();
            List<TI_Vat> nenCu = vat.Where(v => TI_CuaMay(v) && TI_Lay(v.D, "loai") == "nen").ToList();
            foreach (string khoa in nenCu.Concat(khung).Select(v => TI_Lay(v.D, "khoa")).Distinct().Where(x => x.Contains("|")).ToList())
            {
                TI_Vat nen = nenCu.Find(v => TI_Lay(v.D, "khoa") == khoa), kh = khung.Find(v => TI_Lay(v.D, "khoa") == khoa); double[] vung = null;
                foreach (TI_Vat v in new[] { nen, kh }) if (v != null && v.H != null) vung = vung == null ? v.H : LoiTo.Hop(vung, v.H);
                Matrix3d ve;
                if (nen != null) ve = ((BlockReference)nen.E).BlockTransform.Inverse();
                else { Point3d p = ((BlockReference)kh.E).Position; ve = Matrix3d.Displacement(new Vector3d(TI_DocSo(TI_Lay(kh.D, "x")) - p.X, TI_DocSo(TI_Lay(kh.D, "y")) - p.Y, 0)); }
                foreach (TI_Vat v in vat)
                {
                    if (TI_CuaMay(v) || xong.Contains(v) || v.H == null || vung == null || !LoiTo.Cham(new[] { (v.H[0] + v.H[2]) / 2, (v.H[1] + v.H[3]) / 2, (v.H[0] + v.H[2]) / 2, (v.H[1] + v.H[3]) / 2 }, vung)) continue;
                    bool cuaTo = TI_Lay(v.D, "loai") != ""; TI_Doi(g.Tr, v, ve); xong.Add(v); n++;
                    if (cuaTo && TI_Lay(v.D, "loai") == "chuyen") { TI_Ghi(v.E); v.D = null; } else { if (!cuaTo) them++; TI_Ghi(v.E, "loai", "rieng", "khoa", khoa); v.D = TI_Doc(v.E); }
                }
            }
            if (them > 0) bao.Add(them + " nét anh vẽ thêm trên tờ cũ: giữ nguyên, đi theo tờ của nó.");
            int roi = 0, mat = 0;
            foreach (TI_Vat v in vat.Where(v => TI_Lay(v.D, "loai") == "chuyen" && !xong.Contains(v)))
            {
                string khoa = TI_Lay(v.D, "khoa");
                if (!khung.Concat(nenCu).Any(x => TI_Lay(x.D, "khoa") == khoa) && TI_Lay(v.D, "h") == v.E.Handle.ToString()) { TI_Doi(g.Tr, v, Matrix3d.Displacement(new Vector3d(-TI_DocSo(TI_Lay(v.D, "dx")), -TI_DocSo(TI_Lay(v.D, "dy")), 0))); mat++; } // người dùng đã xoá khung và nền: về theo quãng đã dời
                else roi++;
                TI_Mo(g.Tr, v.E); TI_Ghi(v.E); v.D = null;
            }
            if (mat > 0) bao.Add(mat + " thiết bị của tờ đã mất khung, nền: đưa về theo quãng dời lúc lập tờ.");
            if (roi > 0) bao.Add(roi + " thiết bị anh đã kéo ra ngoài tờ: để nguyên chỗ.");
            return n + mat;
        }

        /// Xoá khối nền không còn ai chèn.
        static void TI_DonKhoi(GoiSpec g)
        {
            foreach (ObjectId id in (BlockTable)g.Tr.GetObject(g.Db.BlockTableId, OpenMode.ForRead))
            {
                BlockTableRecord b = (BlockTableRecord)g.Tr.GetObject(id, OpenMode.ForRead); if (!b.Name.StartsWith(TI_NEN, StringComparison.Ordinal)) continue;
                using (ObjectIdCollection r = b.GetBlockReferenceIds(true, true)) if (r.Count == 0) { b.UpgradeOpen(); b.Erase(); }
            }
        }

        // ---------- phân hệ ----------

        /// He, Ma của từng nét: thiết bị, ống, dây theo đúng cách đếm của PCCC_BOC; chữ, nhãn theo layer; kích thước định vị theo thiết bị ở đầu đường gióng.
        static void TI_PhanHe(GoiSpec g, List<TI_Vat> vat, List<string> bao)
        {
            BoiCanh bc = new BoiCanh { Tr = g.Tr, Dm = g.Dm, Alias = DocAlias(), Khu = new List<Khu>(), HeSo = HeSoMet(g.Db) };
            Dictionary<string, int> la = new Dictionary<string, int>(), nhieu = new Dictionary<string, int>(); Dictionary<ObjectId, bool> in_ = new Dictionary<ObjectId, bool>();
            foreach (TI_Vat v in vat)
            {
                bc.Kq = new KetQua(); Duyet(v.E, Matrix3d.Identity, 0, 1, bc);
                List<string> ma = bc.Kq.Tong.Keys.Concat(bc.Kq.ChuThich).ToList(), he = ma.Select(x => { VatTu t = TimMa(g.Dm, x); return LoiTo.CuaMa(x, t == null ? null : t.he); }).Distinct().ToList();
                if (ma.Count > 0)
                {
                    if (he.Count == 1 && he[0] != null) { v.He = he[0]; v.Ma = ma[0]; }
                    else { string t = he.Count > 1 ? "khối \"" + (v.E is BlockReference ? TenBlock((BlockReference)v.E, g.Tr) : v.E.Layer) + "\" chứa thiết bị nhiều hệ" : "mã " + ma[0]; Cong1(nhieu, t); v.He = LoiTo.BO; }
                    continue;
                }
                bool inDuoc; if (!in_.TryGetValue(v.E.LayerId, out inDuoc)) { LayerTableRecord l = (LayerTableRecord)g.Tr.GetObject(v.E.LayerId, OpenMode.ForRead); in_[v.E.LayerId] = inDuoc = l.IsPlottable && !l.IsFrozen && !l.IsOff; }
                string goc = CaiDat.MaLop(v.E.Layer); v.He = !inDuoc ? LoiTo.BO : TT_DocXData(v.E).ContainsKey("bang_dp") ? LoiTo.BO : LoiTo.CuaLop(goc == null ? v.E.Layer : "PCCC_" + CaiDat.BoHe(goc));
                if (v.He == null) { Cong1(la, v.E.Layer); v.He = LoiTo.BO; }
            }
            double sai = 0.03 / HeSoMet(g.Db); Dictionary<long, string> cho = new Dictionary<long, string>(); Func<double, double, long> o = (x, y) => (long)Math.Floor(x / sai) * 73856093L ^ (long)Math.Floor(y / sai) * 19349663L;
            foreach (TI_Vat v in vat) { BlockReference b = v.Ma == null ? null : v.E as BlockReference; if (b != null) for (int i = -1; i < 2; i++) for (int j = -1; j < 2; j++) cho[o(b.Position.X + i * sai, b.Position.Y + j * sai)] = v.He; }
            foreach (TI_Vat v in vat.Where(x => x.He == LoiTo.NEN && x.E is Dimension && x.E.Layer.StartsWith("PCCC_", StringComparison.OrdinalIgnoreCase)))
            {
                AlignedDimension a = v.E as AlignedDimension; RotatedDimension r = v.E as RotatedDimension; string h;
                foreach (Point3d p in a != null ? new[] { a.XLine1Point, a.XLine2Point } : r != null ? new[] { r.XLine1Point, r.XLine2Point } : new Point3d[0]) if (cho.TryGetValue(o(p.X, p.Y), out h)) { v.He = h; break; }
            }
            if (la.Count > 0) bao.Add("Chưa biết layer thuộc hệ nào, để lại bản gốc: " + string.Join(", ", la.Select(x => x.Key + " (" + x.Value + ")")) + ".");
            if (nhieu.Count > 0) bao.Add("Không xếp được vào một hệ, để lại bản gốc: " + string.Join(", ", nhieu.Select(x => x.Key + " (" + x.Value + ")")) + ".");
        }
        static void Cong1(Dictionary<string, int> d, string k) { int n; d.TryGetValue(k, out n); d[k] = n + 1; }

        // ---------- đầu vào ----------

        static readonly string[] TI_NHO = { "he", "kho", "khung", "o_ve", "dau_so", "ho_so", "hang_muc", "bia_he", "so_do_truoc" };
        /// Ô đã khai lần trước, cất trong dấu của tờ bìa, để gọi lại không tham số ra đúng bộ tờ cũ. Chuỗi dài cắt khúc vì một dòng XData chỉ chứa 255 byte.
        static string[] TI_GhiKhai(Dictionary<string, object> o)
        {
            string s = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(TI_NHO.Where(k => Lay(o, k) != null).ToDictionary(k => k, k => Lay(o, k))); List<string> kq = new List<string>();
            for (int i = 0; i * 80 < s.Length; i++) { kq.Add("khai" + i); kq.Add(s.Substring(i * 80, Math.Min(80, s.Length - i * 80))); }
            return kq.ToArray();
        }
        static Dictionary<string, object> TI_NhoKhai(Dictionary<string, object> o, TI_Vat bia)
        {
            string s = ""; for (int i = 0; bia != null && bia.D.ContainsKey("khai" + i); i++) s += bia.D["khai" + i];
            Dictionary<string, object> cu = s == "" ? null : new System.Web.Script.Serialization.JavaScriptSerializer().DeserializeObject(s) as Dictionary<string, object>, kq = new Dictionary<string, object>(o);
            if (cu != null) foreach (string k in cu.Keys) if (!kq.ContainsKey(k)) kq[k] = cu[k];
            return kq;
        }

        /// Chữ của một nét theo Unicode; "" = không phải chữ. Font mã cũ (VNI, TCVN3) đổi theo kiểu chữ, kiểu không nói thì thử cả hai khi chữ có vẻ là tên mặt bằng.
        static string TI_ChuCua(GoiSpec g, Entity e)
        {
            DBText t = e as DBText; MText m = e as MText; if (t == null && m == null) return "";
            string s = t != null ? t.TextString : m.Text; if (!s.Any(c => c > 127) || !double.IsNaN(SoTang(s))) return s;
            TextStyleTableRecord k = (TextStyleTableRecord)g.Tr.GetObject(t != null ? t.TextStyleId : m.TextStyleId, OpenMode.ForRead); string u = ChuVn.VeUnicode(s, string.IsNullOrEmpty(k.Font.TypeFace) ? k.FileName : k.Font.TypeFace);
            return new[] { u, ChuVn.VeUnicode(s, "VNI-Times"), ChuVn.VeUnicode(s, ".VnTime") }.FirstOrDefault(x => !double.IsNaN(SoTang(x))) ?? u;
        }
        static double[] TI_DocHop(GoiSpec g, object v, string ten) { return HopOp(g, new Dictionary<string, object> { { "hop", v } }); }
        static string TI_GhiHop(double[] h) { return string.Join(";", h.Select(TI_So)); }

        static List<HeTo> TI_DocHe(Dictionary<string, object> o, List<TI_Tang> tang, List<TI_To> hinh)
        {
            if (Lay(o, "he") == null) return LoiTo.HE.Where(h => tang.Exists(t => t.He.ContainsKey(h.Ma) && t.He[h.Ma].Exists(v => v.Ma != null)) || hinh.Exists(x => x.He == h)).ToList();
            return DS(Lay(o, "he"), "he").Cast<object>().Select(x => TI_TimHe(Convert.ToString(x, CultureInfo.InvariantCulture))).Distinct().ToList();
        }
        static HeTo TI_TimHe(string ma) { HeTo h = LoiTo.He(ma); if (h == null) throw new System.Exception("to_in: không có hệ \"" + ma + "\"; dùng " + string.Join(", ", LoiTo.HE.Select(x => x.Ma))); return h; }

        /// "hinh": sơ đồ, chi tiết đã vẽ sẵn, mỗi hình một tờ. Bỏ: lấy lại của lần trước.
        static List<TI_To> TI_DocHinh(GoiSpec g, Dictionary<string, object> o, List<Dictionary<string, string>> cu)
        {
            List<TI_To> kq = new List<TI_To>();
            if (Lay(o, "hinh") == null)
                foreach (Dictionary<string, string> d in cu.Where(x => TI_Lay(x, "kieu") == "hinh")) kq.Add(new TI_To { He = TI_TimHe(TI_Lay(d, "khoa").Split('|')[0]), Ten = TI_Lay(d, "khoa").Split('|')[1], Hop = TI_Lay(d, "hop").Split(';').Select(TI_DocSo).ToArray() });
            else
                foreach (object x in DS(Lay(o, "hinh"), "hinh"))
                {
                    Dictionary<string, object> d = x as Dictionary<string, object>; string ten = d == null ? "" : LayChu(d, "ten", "").Trim().ToUpper(CultureInfo.GetCultureInfo("vi-VN"));
                    if (ten == "" || Lay(d, "hop") == null) throw new System.Exception("to_in: mỗi phần tử \"hinh\" phải là {\"he\",\"ten\",\"hop\":[x1,y1,x2,y2]}");
                    kq.Add(new TI_To { He = TI_TimHe(LayChu(d, "he", "")), Ten = ten.Replace("|", "/"), Hop = TI_DocHop(g, Lay(d, "hop"), "hop") });
                }
            return kq;
        }

        static List<TI_Tang> TI_DocTang(GoiSpec g, Dictionary<string, object> o, List<Dictionary<string, string>> cu, List<TI_Vat> vat, double m, List<string> bao)
        {
            List<TI_Tang> kq = new List<TI_Tang>(); IList hop = Lay(o, "hop") as IList, ten = Lay(o, "ten") as IList;
            if (Lay(o, "hop") != null && (hop == null || hop.Count == 0)) throw new System.Exception("\"hop\" phải là [x1,y1,x2,y2] hoặc mảng các hộp đó");
            List<Dictionary<string, string>> khaiCu = cu.Where(d => TI_Lay(d, "khai") == "1").GroupBy(d => TI_Lay(d, "hop")).Select(x => x.First()).ToList();
            if (hop != null) foreach (object h in hop[0] is IList ? hop : new object[] { hop }) kq.Add(new TI_Tang { Hop = TI_DocHop(g, h, "hop"), Khai = true });
            else if (khaiCu.Count > 0 && ten == null) { foreach (Dictionary<string, string> d in khaiCu) kq.Add(new TI_Tang { Hop = TI_Lay(d, "hop").Split(';').Select(TI_DocSo).ToArray(), Ten = TI_Lay(d, "tang"), Khai = true }); return kq; }
            List<TenMatBang> mb = DocTenMatBang(g.Db);
            foreach (TI_Vat v in vat.Where(x => x.H != null && (x.E is DBText || x.E is MText) && !mb.Exists(q => LoiTo.Trong(new[] { q.P.X, q.P.Y, q.P.X, q.P.Y }, x.H) > 0))) // tên gõ font mã cũ (VNI, TCVN3)
            { string c = TI_ChuCua(g, v.E); double so1 = SoTang(c); if (!double.IsNaN(so1)) mb.Add(new TenMatBang { P = new Point2d((v.H[0] + v.H[2]) / 2, (v.H[1] + v.H[3]) / 2), So = so1, Chu = Regex.Replace(c, @"\s+", " ").Trim(), Loai = LoaiMatBang(c), Kieu = "TEXT" }); }
            if (kq.Count == 0)
            {
                // mỗi cụm thiết bị nới ra mọi nét gần nó là một mặt bằng; khung tờ cũ (chữ nhật đúng tỉ lệ khổ giấy, khối trùm) không nối hai mặt bằng
                // hai tờ kề nhau hay dính nhau qua nét dài, nền trùm: mỗi mặt bằng chỉ nới trong ô đất của tên nó
                List<double[]> net = vat.Where(v => v.H != null && v.He != LoiTo.BO && !v.KhungCu).Select(v => v.H).ToList();
                List<double[]> ten0 = mb.Select(q => new[] { q.P.X, q.P.Y, q.So, vat.Where(v => v.H != null && !(v.E is BlockReference) && LoiTo.Trong(new[] { q.P.X, q.P.Y, q.P.X, q.P.Y }, v.H) > 0 && TI_ChuCua(g, v.E) != "").Select(v => v.H[3] - v.H[1]).DefaultIfEmpty(0).Max() }).ToList();
                List<int> chinh = LoiTo.TenChinh(ten0, 60 / m); mb = chinh.Select(i => mb[i]).ToList(); ten0 = chinh.Select(i => ten0[i]).ToList();
                List<double[]> o3 = Enumerable.Range(0, mb.Count).Select(i => LoiTo.ODat(ten0, i, TEN_XA_M / m)).ToList();
                foreach (TI_Vat v in vat.Where(x => x.Ma != null && x.H != null))
                {
                    if (kq.Exists(t => LoiTo.Trong(v.H, t.Hop) > 0)) continue;
                    double[] dat = Enumerable.Range(0, mb.Count).Where(i => LoiTo.Trong(v.H, o3[i]) >= 0.5).OrderBy(i => v.H[1] - ten0[i][1]).Select(i => o3[i]).FirstOrDefault();
                    double[] h = LoiTo.Gom(dat == null ? net.Where(e => (e[2] - e[0]) * m < 100 && (e[3] - e[1]) * m < 100).ToList() : net.Where(e => LoiTo.Trong(e, dat) >= 0.5).ToList(), v.H, TI_HO_GOM / m), r = { h[0] - 0.01 / m, h[1] - 0.01 / m, h[2] + 0.01 / m, h[3] + 0.01 / m };
                    TI_Tang canh = dat == null ? null : kq.Find(t => LoiTo.Trong(t.Hop, dat) >= 0.5 && LoiTo.Cham(t.Hop, new[] { r[0] - 10 / m, r[1] - 10 / m, r[2] + 10 / m, r[3] + 10 / m })); // nhà phụ, sân cạnh nhà chính: cùng một mặt bằng
                    if (canh != null) { canh.Hop = LoiTo.Hop(canh.Hop, r); continue; }
                    if (kq.Count >= 60) throw new System.Exception("to_in: thiết bị nằm rời quá 60 chỗ: khai \"hop\""); kq.Add(new TI_Tang { Hop = r });
                }
            }
            if (ten != null && ten.Count != kq.Count) throw new System.Exception("to_in: \"ten\" có " + ten.Count + " tên, mặt bằng có " + kq.Count);
            List<double[]> khung = kq.Select(t => t.Hop).ToList(); Dictionary<TI_Tang, double> so = new Dictionary<TI_Tang, double>();
            for (int i = 0; i < kq.Count; i++)
            {
                TI_Tang t = kq[i]; double giua = (t.Hop[0] + t.Hop[2]) / 2;
                TenMatBang x = TenCuaKhung(t.Hop, khung, mb, m).OrderBy(q => q.Kieu == "INSERT" ? 1 : 0).ThenBy(q => q.P.Y > t.Hop[3] ? 1 : 0).ThenBy(q => Math.Abs(q.P.X - giua)).FirstOrDefault();
                so[t] = x == null ? 500 + i : x.So; t.Ten = ten != null ? Convert.ToString(ten[i], CultureInfo.InvariantCulture).Trim().ToUpper(CultureInfo.GetCultureInfo("vi-VN")) : x == null ? "" : LoiTo.TenTang(x.Chu);
            }
            foreach (TI_Tang t in kq.Where(t => t.Ten == "").ToList())
            {
                if (t.Khai) throw new System.Exception("to_in: mặt bằng ở " + CcChuHop(g, t.Hop) + " không đọc được tên tầng: khai \"ten\"");
                bao.Add("Thiết bị ở " + CcChuHop(g, t.Hop) + " không có tên MẶT BẰNG ... TẦNG gần đó: để nguyên, chưa vào tờ nào. Khai \"hop\", \"ten\"."); kq.Remove(t);
            }
            return ten != null ? kq : kq.OrderBy(t => so[t]).ToList(); // người dùng khai tên thì giữ thứ tự khai
        }

        /// Khung tờ cũ: chữ nhật kín đúng tỉ lệ khổ giấy, hoặc khối có viền chạm đủ bốn mép mà giữa trống. Khối kiến trúc cả tầng cũng hay có tỉ lệ đó.
        static bool TI_LaKhungCu(GoiSpec g, TI_Vat v, double m)
        {
            double w = (v.H[2] - v.H[0]) * m, h = (v.H[3] - v.H[1]) * m, t = h > 0 ? w / h : 0; if (Math.Min(w, h) < 10 || t < 1.34 || t > 1.49) return false;
            Polyline p = v.E as Polyline; if (p != null) return p.NumberOfVertices <= 5;
            return v.E is BlockReference && TI_VienTrong(g, ((BlockReference)v.E).BlockTableRecord, 0);
        }
        static bool TI_VienTrong(GoiSpec g, ObjectId khoi, int sau)
        {
            List<TI_Vat> con = ((BlockTableRecord)g.Tr.GetObject(khoi, OpenMode.ForRead)).Cast<ObjectId>().Select(id => g.Tr.GetObject(id, OpenMode.ForRead) as Entity).Where(e => e != null && !(e is AttributeDefinition)).Select(e => new TI_Vat { E = e, H = TI_HopCua(e) }).Where(x => x.H != null).ToList();
            if (con.Count == 0 || sau > 4) return false;
            double[] c = con.Select(x => x.H).Aggregate(LoiTo.Hop); double w = c[2] - c[0], h = c[3] - c[1], s = 0.02 * w; Func<TI_Vat, bool> ngang = x => x.H[2] - x.H[0] >= 0.96 * w, doc = x => x.H[3] - x.H[1] >= 0.96 * h;
            TI_Vat ruot = con.Find(x => x.E is BlockReference && ngang(x) && doc(x)); if (ruot != null) return TI_VienTrong(g, ((BlockReference)ruot.E).BlockTableRecord, sau + 1);
            List<TI_Vat> net = con.Where(x => x.E is Line || x.E is Polyline && ((Polyline)x.E).NumberOfVertices <= 5).ToList();
            bool vien = net.Exists(x => ngang(x) && doc(x)) || net.Count(x => ngang(x) && (x.H[1] - c[1] < s || c[3] - x.H[3] < s)) >= 2 && net.Count(x => doc(x) && (x.H[0] - c[0] < s || c[2] - x.H[2] < s)) >= 2;
            return vien && con.Count(x => !(ngang(x) && doc(x)) && Math.Abs(x.H[0] + x.H[2] - c[0] - c[2]) < 0.5 * w && Math.Abs(x.H[1] + x.H[3] - c[1] - c[3]) < 0.5 * h) <= 3;
        }

        /// Nét của một tầng: nền (bỏ tên hình cũ, tỉ lệ cũ, gạch chân tên) và nét từng hệ; nét riêng của tờ cũ về đúng tờ.
        static void TI_LayTang(GoiSpec g, TI_Tang t, List<TI_Vat> vat, double m, List<string> bao)
        {
            List<TI_Vat> trong = vat.Where(v => v.H != null && TI_Lay(v.D, "loai") == "" && LoiTo.Trong(v.H, t.Hop) >= 0.5 && !LoiTo.Trum(v.H, t.Hop)).ToList();
            TI_Vat to = vat.Find(v => v.H != null && v.He == LoiTo.NEN && v.E is BlockReference && LoiTo.Trum(v.H, t.Hop) && !v.KhungCu); if (to != null) bao.Add(t.Ten + ": nền nằm trong khối \"" + ((BlockReference)to.E).Name + "\" lớn hơn mặt bằng, chưa chép được: bung khối đó hoặc khai \"hop\" trùm cả khối.");
            List<TI_Vat> ten = trong.Where(v => v.He == LoiTo.NEN && !double.IsNaN(SoTang(TI_ChuCua(g, v.E)))).ToList();
            Func<TI_Vat, bool> phu = v => ten.Exists(x =>
            {
                double c = x.H[3] - x.H[1], r = x.H[2] - x.H[0]; string s = TI_ChuCua(g, v.E);
                bool duoi = v.H[1] >= x.H[1] - 2.5 * c && v.H[3] <= x.H[3] + 0.5 * c && v.H[0] < x.H[2] + r * 0.3 && v.H[2] > x.H[0] - r * 0.3;
                return v == x || duoi && (s != "" ? LoiTo.LaTyLe(s) : v.H[3] - v.H[1] < 0.2 * c && v.H[2] - v.H[0] > 0.5 * r && v.H[2] - v.H[0] < 1.5 * r);
            });
            TI_Vat cu = trong.Find(v => v.KhungCu && v.He == LoiTo.NEN); if (cu != null) bao.Add(t.Ten + ": không chép khung tờ cũ" + (cu.E is BlockReference ? " (khối \"" + ((BlockReference)cu.E).Name + "\")" : "") + " sang tờ mới.");
            foreach (TI_Vat v in trong)
            {
                if (v.He == LoiTo.BO || v.KhungCu) continue;
                if (v.He == LoiTo.NEN) { if (ten.Count == 0 || !phu(v)) t.Nen.Add(v); continue; }
                if (!t.He.ContainsKey(v.He)) t.He[v.He] = new List<TI_Vat>(); t.He[v.He].Add(v);
            }
            foreach (HeTo h in LoiTo.HE)
            {
                List<TI_Vat> r = vat.Where(v => TI_Lay(v.D, "loai") == "rieng" && TI_Lay(v.D, "khoa") == h.Ma + "|MẶT BẰNG " + h.Mb + " " + t.Ten).ToList(); if (r.Count == 0) continue;
                if (!t.He.ContainsKey(h.Ma)) t.He[h.Ma] = new List<TI_Vat>(); t.He[h.Ma].AddRange(r);
            }
            if (t.Nen.Count == 0) bao.Add(t.Ten + ": không có nét nền kiến trúc trong hộp.");
            else if (t.Nen.Count < 30 && !t.Nen.Exists(v => v.E is BlockReference && (v.H[2] - v.H[0]) * m > 5)) bao.Add(t.Ten + ": nền chỉ có " + t.Nen.Count + " nét, có thể kiến trúc nằm trong khối lớn hoặc ngoài hộp: nhìn lại tờ.");
            t.Hinh = TI_HopChung(t.Nen.Concat(t.He.Values.SelectMany(x => x).Where(v => TI_Lay(v.D, "loai") == "")).ToList(), t.Hop);
        }
        static double[] TI_HopChung(List<TI_Vat> ds, double[] hop)
        {
            double[] k = null; foreach (TI_Vat v in ds) if (v.H != null) k = k == null ? v.H : LoiTo.Hop(k, v.H);
            return k ?? hop;
        }

        /// Thiết bị có mã mà không vào tờ nào: báo, kèm chỗ.
        static void TI_BaoNgoai(List<TI_Vat> vat, List<TI_To> to, List<string> bao)
        {
            HashSet<Entity> co = new HashSet<Entity>(to.SelectMany(t => t.Vat).Select(v => v.E)); List<TI_Vat> sot = vat.Where(v => v.Ma != null && !co.Contains(v.E)).ToList();
            if (sot.Count > 0) bao.Add(sot.Count + " thiết bị, tuyến chưa vào tờ nào, để nguyên chỗ cũ: " + string.Join(", ", sot.GroupBy(v => v.Ma).Take(6).Select(x => x.Key + " (" + x.Count() + ")")) + (sot[0].H == null ? "" : ", cái đầu ở " + Math.Round(sot[0].H[0]) + "," + Math.Round(sot[0].H[1])) + ".");
        }

        static Dictionary<string, string> TI_CongTrinh(Dictionary<string, object> o, Dictionary<string, string> cu, List<string> bao)
        {
            Dictionary<string, object> c = Lay(o, "cong_trinh") as Dictionary<string, object>; if (Lay(o, "cong_trinh") != null && c == null) throw new System.Exception("\"cong_trinh\" phải là {\"ten\",\"dia_chi\",\"chu_dau_tu\",\"don_vi\",\"giam_doc\",\"chu_tri\",\"the_hien\",\"ngay\"}");
            Dictionary<string, string> kq = new Dictionary<string, string>(); List<string> thieu = new List<string>(); c = c ?? new Dictionary<string, object>();
            foreach (string[] x in new[] { new[] { "ten", "DUAN" }, new[] { "dia_chi", "DIACHI" }, new[] { "chu_dau_tu", "CHUDAUTU" }, new[] { "don_vi", "DONVI" }, new[] { "giam_doc", "GIAMDOC" }, new[] { "chu_tri", "CHUTRI" }, new[] { "the_hien", "THEHIEN" }, new[] { "ngay", "NGAY" } })
            { string v = LayChu(c, x[0], null) ?? TI_Lay(cu, x[1]); kq[x[1]] = v; if (v == "") thieu.Add(x[0]); }
            string md = LayChu(c, "muc_dich", null); for (int i = 1; i <= 5; i++) kq["MUCDICH" + i] = md != null ? (md == i.ToString() ? "X" : "") : TI_Lay(cu, "MUCDICH" + i);
            if (!Enumerable.Range(1, 5).Any(i => kq["MUCDICH" + i] != "")) kq["MUCDICH3"] = "X"; // mẫu 02_004 đánh dấu CHẤP THUẬN
            if (thieu.Count > 0) bao.Add("Khung tên còn trống, chưa khai trong \"cong_trinh\": " + string.Join(", ", thieu) + ".");
            return kq;
        }

        // ---------- tỉ lệ, bảng ký hiệu ----------

        static bool TI_CoTen(TI_To t) { string s = BoDau(t.Ten).ToUpperInvariant(); return t.Vat.Exists(v => { string c = v.E is MText ? ((MText)v.E).Text : v.E is DBText ? ((DBText)v.E).TextString : null; return c != null && Regex.Replace(BoDau(c).ToUpperInvariant(), @"\s+", " ").Trim() == s; }); }

        static List<string> TI_MaCua(GoiSpec g, TI_To t, out Dictionary<string, double> sl)
        {
            KetQua k = DemTrongVung(g.Db, g.Tr, t.Vat.Select(v => v.E.ObjectId), g.Dm); sl = k.Tong; return MaDaDem(k, g.Dm).Concat(k.ChuThich.OrderBy(x => x)).ToList();
        }

        /// Chỗ hình trên tờ (mm giấy): giữa ngang, nằm trong phần trên dải dưới; tên hình ngay dưới hình.
        static double[] TI_ChoHinh(TI_Khung k, double[] h, double u, double duoi)
        {
            double w = (h[2] - h[0]) / u, c = (h[3] - h[1]) / u, y0 = k.O[1] + duoi * (k.O[3] - k.O[1]), x = (k.O[0] + k.O[2] - w) / 2, y = (y0 + k.O[3] - c) / 2;
            return new[] { x, y, x + w, y + c };
        }
        static double[] TI_ChoTen(TI_Khung k, double[] cho, string ten)
        {
            double cao = 4 * k.Kho, r = Math.Min(LoiTo.Rong(ten) * cao, k.O[2] - k.O[0]), xc = (cho[0] + cho[2]) / 2, y = cho[1] - 9 * k.Kho; return new[] { xc - r / 2, y - 3.5 * k.Kho, xc + r / 2, y + 2.5 * k.Kho };
        }

        /// Một tỉ lệ cho mọi hệ của tầng: nhỏ nhất lọt hình; bảng ký hiệu không còn góc trống thì hạ chữ bảng 2,0 xuống 1,8 mm, vẫn không thì lên tỉ lệ kế (tối đa hai nấc).
        static void TI_ChonTyLe(GoiSpec g, TI_Khung k, List<TI_To> to, double mm, List<string> bao)
        {
            TI_Tang t = to[0].T; double w = k.O[2] - k.O[0], h = (k.O[3] - k.O[1]) * (1 - TI_DAI_DUOI); int dau = LoiTo.TyLe((t.Hinh[2] - t.Hinh[0]) / mm, (t.Hinh[3] - t.Hinh[1]) / mm, w, h); if (dau == 0) return;
            Dictionary<TI_To, double[]> co = new Dictionary<TI_To, double[]>();
            foreach (TI_To x in to)
            {
                Dictionary<string, double> sl; List<string> ma = TI_MaCua(g, x, out sl);
                Table b = DungBang(g.Db, g.Tr, true, ma, g.Dm, Point3d.Origin, 1, DamBaoLayer(g.Db, g.Tr, LAYER_BANG, 3), sl); try { co[x] = new[] { b.Width, b.Height }; } finally { b.Dispose(); }
            }
            int i0 = Array.IndexOf(LoiTo.TY_LE, dau); List<double[]> net = t.Nen.SelectMany(TI_Doan).ToList();
            for (int i = i0; i <= Math.Min(i0 + 2, LoiTo.TY_LE.Length - 1); i++)
                foreach (double cao in new[] { 2.0, 1.8 })
                {
                    double u = LoiTo.TY_LE[i] * mm; double[] cho = TI_ChoHinh(k, t.Hinh, u, TI_DAI_DUOI); Func<double[], double[]> sang = d => new[] { cho[0] + (d[0] - t.Hinh[0]) / u, cho[1] + (d[1] - t.Hinh[1]) / u, cho[0] + (d[2] - t.Hinh[0]) / u, cho[1] + (d[3] - t.Hinh[1]) / u };
                    List<double[]> can = net.Select(sang).ToList(); bool du = true;
                    foreach (TI_To x in to)
                    {
                        List<double[]> c = can.Concat(x.Vat.Where(v => v.H != null).SelectMany(TI_Doan).Select(sang)).ToList(); c.Add(TI_ChoTen(k, cho, x.Ten));
                        x.CaoBang = cao * k.Kho; x.Bang = LoiTo.GocTrong(k.O, co[x][0] * x.CaoBang, co[x][1] * x.CaoBang, 2 * k.Kho, c); if (x.Bang == null) du = false;
                    }
                    if (du) { t.TyLe = LoiTo.TY_LE[i]; foreach (TI_To x in to) x.TyLe = t.TyLe; return; }
                }
            // không tỉ lệ nào đủ chỗ cho mọi bảng: giữ tỉ lệ đầu, tờ nào còn góc thì có bảng
            t.TyLe = dau; double u0 = dau * mm; double[] c0 = TI_ChoHinh(k, t.Hinh, u0, TI_DAI_DUOI);
            foreach (TI_To x in to)
            {
                List<double[]> c = t.Nen.Concat(x.Vat.Where(v => v.H != null)).SelectMany(TI_Doan).Select(d => new[] { c0[0] + (d[0] - t.Hinh[0]) / u0, c0[1] + (d[1] - t.Hinh[1]) / u0, c0[0] + (d[2] - t.Hinh[0]) / u0, c0[1] + (d[3] - t.Hinh[1]) / u0 }).ToList(); c.Add(TI_ChoTen(k, c0, x.Ten));
                x.TyLe = dau; x.CaoBang = 1.8 * k.Kho; x.Bang = LoiTo.GocTrong(k.O, co[x][0] * x.CaoBang, co[x][1] * x.CaoBang, 2 * k.Kho, c);
                if (x.Bang == null) bao.Add("Tờ " + x.So + ": không còn góc trống cho bảng ký hiệu, chưa vẽ bảng.");
            }
        }
        /// Hộp của từng đoạn polyline, nét khác thì hộp bao: nhà chữ L vẫn còn góc trống.
        static IEnumerable<double[]> TI_Doan(TI_Vat v)
        {
            Polyline p = v.E as Polyline; if (p == null || p.NumberOfVertices < 3) return new[] { v.H };
            List<double[]> ds = new List<double[]>();
            for (int i = 0; i + (p.Closed ? 0 : 1) < p.NumberOfVertices; i++) { Point2d a = p.GetPoint2dAt(i), b = p.GetPoint2dAt((i + 1) % p.NumberOfVertices); ds.Add(new[] { Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y) }); }
            return ds;
        }

        // ---------- chỗ đặt cả bộ ----------

        /// p trả về: góc dưới trái tờ bìa. Khai "p" (góc trên trái cả bộ) mà đè nét có sẵn thì báo lỗi kèm chỗ trống; không khai thì chỗ cũ, chỗ cũ vướng hoặc chưa có thì bên phải mọi nét.
        static Point3d TI_ChonCho(GoiSpec g, Dictionary<string, object> o, List<TI_Vat> con, List<List<double[]>> co, List<List<double[]>> cho, double[] choCu, List<double[]> khungCu, double mm, List<string> bao)
        {
            double cao0 = co[0][0][1]; List<double[]> h = con.Where(v => v.H != null && !khungCu.Exists(k => LoiTo.Trong(v.H, k) > 0.5)).Select(v => v.H).ToList();
            Func<double, double, int> de = (x, y) => h.Count(b => Enumerable.Range(0, cho.Count).Any(i => Enumerable.Range(0, cho[i].Count).Any(j => LoiTo.Cham(b, new[] { x + cho[i][j][0], y + cho[i][j][1], x + cho[i][j][0] + co[i][j][0], y + cho[i][j][1] + co[i][j][1] }))));
            Point3d phai = h.Count == 0 ? new Point3d(0, 0, 0) : new Point3d(h.Max(b => b[2]) + co[0][0][0] * 0.5, h.Max(b => b[3]) - cao0, 0);
            if (Lay(o, "p") != null)
            {
                Point3d p = P(g, Lay(o, "p"), "p"); p = new Point3d(p.X, p.Y - cao0, 0); int n = de(p.X, p.Y);
                if (n > 0) throw new System.Exception("to_in: bộ tờ đặt ở \"p\" đè " + n + " nét có sẵn; chỗ trống: \"p\":[" + Math.Ceiling(phai.X - g.Gx) + "," + Math.Ceiling(phai.Y + cao0 - g.Gy) + "]");
                return p;
            }
            if (choCu != null) { Point3d p = new Point3d(choCu[0], choCu[3] - cao0, 0); if (de(p.X, p.Y) == 0) return p; bao.Add("Chỗ bộ tờ cũ nay vướng nét khác: bộ mới đặt bên phải bản vẽ."); }
            return phai;
        }

        // ---------- vẽ ----------

        static void TI_DanhDau(List<Entity> ds, string khoa, TI_Khung k, params string[] them) { for (int i = 0; i < ds.Count; i++) TI_Ghi(ds[i], new[] { "loai", i == 0 ? "khung" : "hinh", "khoa", khoa }.Concat(i == 0 ? them : new string[0]).ToArray()); }

        /// Khối nền của tầng: chép nguyên nét theo đúng thứ tự vẽ, giữ toạ độ thật (chèn ở v = dời đi v).
        static ObjectId TI_TaoNen(GoiSpec g, TI_Tang t)
        {
            BlockTable bt = (BlockTable)g.Tr.GetObject(g.Db.BlockTableId, OpenMode.ForWrite); int n = 1; while (bt.Has(TI_NEN + n)) n++;
            BlockTableRecord b = new BlockTableRecord { Name = TI_NEN + n }; ObjectId id = bt.Add(b); g.Tr.AddNewlyCreatedDBObject(b, true); if (t.Nen.Count == 0) return id;
            HashSet<ObjectId> can = new HashSet<ObjectId>(t.Nen.Select(v => v.E.ObjectId)); List<ObjectId> thuTu = new List<ObjectId>();
            using (ObjectIdCollection ds = ((DrawOrderTable)g.Tr.GetObject(g.Ms.DrawOrderTableId, OpenMode.ForRead)).GetFullDrawOrder(0)) foreach (ObjectId x in ds) if (can.Remove(x)) thuTu.Add(x);
            thuTu.AddRange(can);
            using (ObjectIdCollection ds = new ObjectIdCollection(thuTu.ToArray())) using (IdMapping map = new IdMapping()) g.Db.DeepCloneObjects(ds, id, map, false);
            return id;
        }

        static void TI_VeTo(GoiSpec g, TI_Khung k, TI_To t, Dictionary<string, string> ct, double mm, ObjectId lop, ObjectId lopTen, ObjectId lop0, List<ObjectId> nen, List<string> bao)
        {
            double u = t.TyLe * mm; bool coTen = t.T == null && TI_CoTen(t); double[] cho = TI_ChoHinh(k, t.Hinh, u, t.T != null ? TI_DAI_DUOI : coTen ? 0 : 0.1);
            Vector3d doi = new Vector3d(t.P.X + cho[0] * u - t.Hinh[0], t.P.Y + cho[1] * u - t.Hinh[1], 0);
            Dictionary<string, string> dl = new Dictionary<string, string>(ct); dl["TENBV"] = t.Ten; dl["HANGMUC"] = t.He.Ten; dl["SOHIEU"] = t.So; dl["TYLE"] = t.T == null ? "" : "TỈ LỆ: 1/" + t.TyLe; if (!k.MayDung && t.T != null) dl["TYLE"] = "1/" + t.TyLe;
            BlockReference kh = TI_ChenKhung(g, k, t.P, u, dl, lop, t.So, bao);
            TI_Ghi(kh, "loai", "khung", "khoa", t.Khoa, "kieu", t.T == null ? "hinh" : "mb", "x", TI_So(kh.Position.X - doi.X), "y", TI_So(kh.Position.Y - doi.Y), "hop", TI_GhiHop(t.Hop), "tang", t.T == null ? "" : t.T.Ten, "khai", t.T != null && t.T.Khai ? "1" : "");
            if (t.T != null)
            {
                BlockReference b = new BlockReference(Point3d.Origin + doi, t.T.Khoi) { LayerId = lop0, ColorIndex = 256 }; Them(g, b); nen.Add(b.ObjectId); TI_Ghi(b, "loai", "nen", "khoa", t.Khoa);
            }
            Matrix3d m = Matrix3d.Displacement(doi);
            foreach (TI_Vat v in t.Vat)
            {
                bool rieng = TI_Lay(v.D, "loai") == "rieng"; TI_Doi(g.Tr, v, m);
                TI_Ghi(v.E, "loai", rieng ? "rieng" : "chuyen", "khoa", t.Khoa, "dx", TI_So(doi.X), "dy", TI_So(doi.Y));
            }
            List<Entity> ve = new List<Entity>();
            if (!coTen)
            {
                double xc = t.P.X + (cho[0] + cho[2]) / 2 * u, y = t.P.Y + (cho[1] - 9 * k.Kho) * u; DBText c = TI_Chu(g.Db, g.Tr, lopTen, t.Ten, xc, y, 4 * k.Kho * u, false, (k.O[2] - k.O[0]) * u); Them(g, c); ve.Add(c);
                double r = TI_RongChu(c) / 2, yd = y - 3.3 * k.Kho * u; Polyline l = TI_Net(lopTen, false, 0.35 * k.Kho * u, xc - r, yd, xc + r, yd); Them(g, l); ve.Add(l);
            }
            if (t.Bang != null)
            {
                Dictionary<string, double> sl; List<string> ma = TI_MaCua(g, t, out sl);
                Table b = DungBang(g.Db, g.Tr, true, ma, g.Dm, new Point3d(t.P.X + t.Bang[0] * u, t.P.Y + t.Bang[3] * u, 0), t.CaoBang * u, DamBaoLayer(g.Db, g.Tr, LAYER_BANG, 3), sl); Them(g, b); ve.Add(b);
            }
            foreach (Entity e in ve) TI_Ghi(e, "loai", "hinh", "khoa", t.Khoa);
        }

        // ---------- tự soát ----------

        /// Thiết bị, tuyến đếm trước và sau phải bằng nhau từng mã, không nét nào của người dùng bị mất; khác thì ném lỗi, cả lượt bị bỏ.
        static void TI_SoDem(GoiSpec g, KetQua truoc, HashSet<ObjectId> cuaNguoi, Dictionary<string, object> kq, List<string> bao)
        {
            KetQua sau = DemTrongVung(g.Db, g.Tr, g.Ms.Cast<ObjectId>(), g.Dm);
            List<string> lech = truoc.Tong.Keys.Union(sau.Tong.Keys).Where(ma => { double a, b; truoc.Tong.TryGetValue(ma, out a); sau.Tong.TryGetValue(ma, out b); return Math.Abs(a - b) > 1e-6 * Math.Max(1, Math.Abs(a)); }).ToList();
            if (sau.Trung != truoc.Trung) // thiết bị vẽ lại ở bản gốc trùng đúng chỗ thiết bị trên tờ: bóc khối lượng gộp thành một nên từng mã lệch, chỉ so tổng
            {
                Func<KetQua, double> tong = x => x.Tong.Where(p => { VatTu v = TimMa(g.Dm, p.Key); return v == null || v.loai != "tuyen"; }).Sum(p => p.Value) + x.Trung; if (Math.Abs(tong(sau) - tong(truoc)) < 1e-6) lech.Clear();
                if (sau.Trung > truoc.Trung) bao.Add((sau.Trung - truoc.Trung) + " thiết bị vẽ lại ở bản gốc nằm trùng đúng chỗ thiết bị của tờ cũ: xoá bớt một bộ. Lần sau gọi \"tra_ve\":true trước khi rải lại.");
            }
            if (lech.Count > 0) throw new System.Exception("to_in: số đếm trước và sau khác nhau (" + string.Join(", ", lech.Take(5)) + "): đã bỏ cả lượt, bản vẽ giữ nguyên");
            int mat = cuaNguoi.Count(id => id.IsErased); if (mat > 0) throw new System.Exception("to_in: " + mat + " nét của người dùng bị mất: đã bỏ cả lượt, bản vẽ giữ nguyên");
            kq["thiet_bi"] = Math.Round(sau.Tong.Where(p => { VatTu v = TimMa(g.Dm, p.Key); return v == null || v.loai != "tuyen"; }).Sum(p => p.Value)); kq["net_nguoi_dung"] = cuaNguoi.Count;
        }

        /// Đọc lại từng tờ mặt bằng bằng bộ nhận tờ của bóc khối lượng: tờ nào bị coi là không đếm thì báo.
        static void TI_SoatTo(GoiSpec g, List<TI_To> to, TI_Khung k, double m, double mm, List<string> bao)
        {
            foreach (TI_To t in to.Where(x => x.T != null))
            {
                double u = t.TyLe * mm * m, x0 = t.P.X * m, y0 = t.P.Y * m; double[] cho = TI_ChoHinh(k, t.Hinh, t.TyLe * mm, TI_DAI_DUOI);
                ChuKl ten = new ChuKl { Chu = t.Ten, X = x0 + (cho[0] + cho[2]) / 2 * u, Y = y0 + (cho[1] - 9 * k.Kho) * u, W = LoiTo.Rong(t.Ten) * 4 * k.Kho * u, H = 4 * k.Kho * u };
                List<ToKl> q = KlTo.Tim(new List<double[]> { new[] { x0, y0, x0 + k.Rong * u, y0 + k.Cao * u } }, new List<ChuKl> { ten });
                if (k.Cao * u >= 10 && (q.Count != 1 || q[0].Loai != LoaiTo.MatBang)) bao.Add("Tờ " + t.So + ": bóc khối lượng không nhận ra là mặt bằng, kiểm lại tên.");
            }
        }
    }
}
