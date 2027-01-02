// Vòng bán kính bảo vệ (PCCC_VUNGBV). Tách từ Lenh.cs (26/11/2026: mỗi thư mục số của 07_CAD là một hạng mục tính năng, xem 07_CAD/README.md).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Web.Script.Serialization;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TKPCCC.TinhToan;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application; // Core: chạy được cả trong accoreconsole (không giao diện)

namespace TKPCCC
{
    public partial class Lenh
    {
        static void VungBaoVe()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            FileDanhMuc dm = DocDanhMuc();
            VatTu v = HoiMa(ed, dm, "block", "Mã thiết bị cần vẽ vùng bảo vệ (vd BC_KHOI, SPR_DAU_DOWN)");
            if (v == null) return;
            // Plugin không tra tiêu chuẩn: bán kính do người thiết kế nhập theo TCVN đang áp dụng.
            PromptDoubleOptions ro = new PromptDoubleOptions("\nBán kính bảo vệ R (m) theo tiêu chuẩn áp dụng: ");
            ro.AllowNegative = false; ro.AllowZero = false;
            PromptDoubleResult rr = ed.GetDouble(ro);
            if (rr.Status != PromptStatus.OK) return;
            string tenLop;
            int so, xoa, le;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                so = VongBaoVe(db, tr, ms, dm, v, rr.Value, null, out tenLop, out xoa, out le).Count;
                tr.Commit();
            }
            ed.WriteMessage("\nĐã vẽ " + so + " vùng bảo vệ R = " + rr.Value + " m trên layer " + tenLop + (v.he == "HVT" ? " (nét đứt, in được)" : " (không in)")
                + (xoa > 0 ? ", thay " + xoa + " vòng cũ" : "") + "."
                + (le > 0 && so > 1 ? " Có " + le + " thiết bị đứng lẻ (cách thiết bị gần nhất > 2R) — kiểm tra khoảng hở." : ""));
        }

        /// Lõi chung của PCCC_VUNGBV và thao tác "vong_bv": vẽ vòng bán kính rM (mét) quanh mọi thiết bị mã v, thay vòng cũ của loại đó.
        /// hop: chỉ thiết bị và vòng cũ có tâm trong hộp. le = số thiết bị không có thiết bị cùng loại nào trong phạm vi 2R (vùng bảo vệ không chạm nhau).
        /// shortcut: chỉ xét block đặt trực tiếp trong ms; thiết bị nằm trong block lồng thì phải duyệt như Duyet (BocKhoiLuong.cs).
        static List<Circle> VongBaoVe(Database db, Transaction tr, BlockTableRecord ms, FileDanhMuc dm, VatTu v, double rM, double[] hop, out string tenLop, out int xoa, out int le)
        {
            double r = rM / HeSoMet(db), tol = 0.001 / HeSoMet(db);
            tenLop = "PCCC_VUNGBV_" + v.ma; // mỗi loại 1 layer: chạy lại chỉ thay vòng của loại đó
            BoiCanh bc = new BoiCanh();
            bc.Dm = dm; bc.Alias = DocAlias(); bc.Tr = tr;
            Func<Point3d, bool> trong = p => hop == null || (p.X >= hop[0] && p.Y >= hop[1] && p.X <= hop[2] && p.Y <= hop[3]);
            ObjectId lop = DamBaoLayer(db, tr, tenLop, 8);
            LayerTableRecord lr = (LayerTableRecord)tr.GetObject(lop, OpenMode.ForWrite);
            // Tủ họng vách tường: bộ bản vẽ mẫu IN vòng bán kính bảo vệ bằng nét đứt (hoc-ban-ve-mau-dwg.md mục 4); loại khác chỉ để kiểm, không in.
            bool inVong = v.he == "HVT";
            lr.IsPlottable = inVong;
            if (inVong)
            {
                LinetypeTable lt = (LinetypeTable)tr.GetObject(db.LinetypeTableId, OpenMode.ForRead);
                if (!lt.Has("DASHED")) foreach (string f in new[] { "acadiso.lin", "acad.lin" }) { try { db.LoadLineTypeFile("DASHED", f); break; } catch (System.Exception) { } }
                if (lt.Has("DASHED")) lr.LinetypeObjectId = lt["DASHED"];
            }
            List<Point3d> tam = new List<Point3d>();
            HashSet<string> daCo = new HashSet<string>(); // bản copy đè cùng điểm chỉ vẽ 1 vòng
            xoa = 0;
            foreach (ObjectId id in ms.Cast<ObjectId>().ToList())
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                BlockReference br = e as BlockReference;
                // ký hiệu trên sơ đồ nguyên lý (SoDo.cs) không phải thiết bị, như "dem"
                if (br != null && !br.Layer.StartsWith(LAYER_SO_DO, StringComparison.OrdinalIgnoreCase) && MaThietBi(br, bc) == v.ma)
                {
                    if (daCo.Add(Math.Round(br.Position.X / tol) + "|" + Math.Round(br.Position.Y / tol))) tam.Add(br.Position);
                }
                else if (e != null && e.LayerId == lop && (e is Circle && trong(((Circle)e).Center) || VbTam(e, trong))) { e.UpgradeOpen(); e.Erase(); xoa++; }
            }
            List<Circle> vong = new List<Circle>();
            le = 0;
            foreach (Point3d p in tam.Where(trong))
            {
                Circle c = new Circle(p, Vector3d.ZAxis, r);
                c.LayerId = lop;
                ms.AppendEntity(c); tr.AddNewlyCreatedDBObject(c, true);
                vong.Add(c);
                if (tam.Count(q => q != p && p.DistanceTo(q) <= 2 * r) == 0) le++; // so với cả thiết bị ngoài hộp
            }
            return vong;
        }

        const string VB_DAU = "vong_bv"; // khoá XData của cung, bán kính, chữ R; giá trị là tâm vòng, ghi theo HnNeo
        static bool VbTam(Entity e, Func<Point3d, bool> trong)
        {
            string v; if (!TT_DocXData(e).TryGetValue(VB_DAU, out v)) return false; v = HnDoi(v, HnNeo(e), 1, "R");
            string[] p = v.Split(','); double x, y; return p.Length == 2 && double.TryParse(p[0], NumberStyles.Float, CultureInfo.InvariantCulture, out x) && double.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out y) && trong(new Point3d(x, y, 0));
        }

        /// Vòng tủ họng nước theo số cuộn vòi: chỉ giữ cung trong nhà (trong PCCC_VUNG hoặc cách vùng không quá 0,6 m), kẻ một bán kính, ghi R. Trả false khi tầng chưa có vùng (giữ nguyên vòng).
        static bool VbCatTheoNha(GoiSpec g, BlockTableRecord ms, List<Circle> vong, double rM, double[] hop, List<string> bao)
        {
            int phuHet = 0;
            List<List<Point2d>> vung = TT_MpDocVung(g.Db, hop, true); double m = HeSoMet(g.Db), cao = LaySo(NhomKyHieu("chu"), "cao", 250) * 0.001 / m; string chu = "R = " + SoVn.VietGon(rM, 1) + " m";
            List<BtKhoi> tranh = ms.Cast<ObjectId>().Select(id => g.Tr.GetObject(id, OpenMode.ForRead) as Entity).Where(e => (e is DBText || e is MText || e is Dimension || e is BlockReference && !(e is Table)) && TrongHop(e, hop)).Select(e => e is Dimension ? HnChuKt((Dimension)e) : HopBao(e)).Where(x => x.HasValue).Select(x => HnKhoi(x.Value, 1, 0, 0)).Where(x => x.A < 2 / m && x.B < 2 / m).ToList(); // khối lớn hơn 4 m là nền, không phải ký hiệu
            foreach (Circle c in vong)
            {
                Point3d t = c.Center; double r = c.Radius; int n = (int)Math.Ceiling(2 * Math.PI * rM / 0.1); string tam = t.X.ToString("R", CultureInfo.InvariantCulture) + "," + t.Y.ToString("R", CultureInfo.InvariantCulture);
                Func<double, Point2d> tai = a => new Point2d(t.X + r * Math.Cos(a), t.Y + r * Math.Sin(a)); Func<int, double> goc = i => 2 * Math.PI * i / n;
                bool[] giu = Enumerable.Range(0, n).Select(i => vung.Count == 0 || vung.Exists(v => VbTrong(v, tai(goc(i)), 0.6 / m))).ToArray();
                Action<Entity> them = e => { e.LayerId = c.LayerId; ms.AppendEntity(e); g.Tr.AddNewlyCreatedDBObject(e, true); TT_GhiXData(g.Db, g.Tr, e, new Dictionary<string, string> { { VB_DAU, HnDoi(tam, HnNeo(e), -1, "R") } }); g.Ve++; MoHop(g, e.GeometricExtents); };
                // Bán kính: đầu ngoài ở trên cung còn giữ, không có thì trong nhà; chữ đè ít nhất; gần 45 độ nhất
                double rong = 0.75 * cao * chu.Length, da = -1, dl = r; BtKhoi kc = null; int de = int.MaxValue;
                if (!giu.Any(x => x)) phuHet++; // cả nhà nằm trong tầm, không còn cung nào: khỏi kẻ bán kính
                else
                {
                    foreach (int i in Enumerable.Range(0, 24).Select(x => (x + 3) % 24))
                    {
                        double a = 2 * Math.PI * i / 24, h = GocDoc(a); Point2d p = tai(a); int ngoai = vung.Count == 0 ? 0 : vung.Exists(v => TrongDaGiac(v, p) && VbTrong(v, new Point2d(t.X, t.Y), 0.6 / m)) ? 0 : vung.Exists(v => TrongDaGiac(v, p)) ? 50 : 1000; if (i % 6 == 0) ngoai += 20; // phương ngang, đứng trùng nhánh ống vào tủ: bán kính xám che mất ống
                        double l = r; if (ngoai >= 1000) { for (l = 0; l + 0.1 / m < r && vung.Exists(v => VbTrong(v, new Point2d(t.X + (l + 0.1 / m) * Math.Cos(a), t.Y + (l + 0.1 / m) * Math.Sin(a)), 0.6 / m)); ) l += 0.1 / m; ngoai += (int)((r - l) * m * 10); } // cung nằm ngoài nhà: kẻ tới mép nhà thì dừng, lấy hướng dài nhất
                        BtKhoi net = new BtKhoi { X = t.X + l / 2 * Math.Cos(a), Y = t.Y + l / 2 * Math.Sin(a), Ux = Math.Cos(a), Uy = Math.Sin(a), A = l / 2, B = 0 }; int duoi = tranh.Count(x => BtCham(net, x, 0));
                        foreach (double s in new double[] { 0.5, 0.35, 0.65, 0.8 })
                        {
                            BtKhoi q = new BtKhoi { X = t.X + l * s * Math.Cos(a) - Math.Sin(h) * cao * 0.9, Y = t.Y + l * s * Math.Sin(a) + Math.Cos(h) * cao * 0.9, Ux = Math.Cos(h), Uy = Math.Sin(h), A = rong / 2, B = cao / 2 };
                            int d = ngoai + (vung.Count == 0 || vung.Exists(v => TrongDaGiac(v, new Point2d(q.X, q.Y))) ? 0 : 100) + duoi + 5 * tranh.Count(x => BtCham(q, x, 0)); if (d < de) { de = d; da = a; dl = l; kc = q; }
                        }
                    }
                    them(new Line(t, new Point3d(t.X + dl * Math.Cos(da), t.Y + dl * Math.Sin(da), 0))); tranh.Add(kc);
                    them(TaoChu(g, new Point3d(kc.X, kc.Y, 0), chu, cao, Math.Atan2(kc.Uy, kc.Ux) * 180 / Math.PI, true, c.LayerId));
                }
                if (giu.All(x => x)) { g.Ve++; MoHop(g, c.GeometricExtents); continue; }
                int dau = Array.IndexOf(giu, false); // đi một vòng từ chỗ đã cắt để cung qua góc 0 không bị chẻ đôi
                for (int i = 1; i <= n; i++)
                {
                    if (!giu[(dau + i) % n]) continue; int j = i; while (giu[(dau + j + 1) % n]) j++;
                    if ((j - i) * 2 * Math.PI * rM / n >= 0.5) them(new Arc(t, r, goc((dau + i) % n), goc((dau + j) % n))); i = j;
                }
                c.Erase();
            }
            if (phuHet > 0) bao.Add(phuHet + " tủ phủ hết mặt bằng trong " + chu + ": không có cung nào để vẽ");
            return vung.Count > 0;
        }
        static bool VbTrong(List<Point2d> v, Point2d p, double ho)
        {
            if (TrongDaGiac(v, p)) return true;
            for (int i = 0; i < v.Count; i++) { Point2d a = v[i], b = v[(i + 1) % v.Count]; double l = a.GetDistanceTo(b); if (l > 1e-9 && BtToiDoan((a.X + b.X) / 2, (a.Y + b.Y) / 2, (b.X - a.X) / l, (b.Y - a.Y) / l, l / 2, p.X, p.Y) <= ho) return true; }
            return false;
        }

        /// Thao tác "vong_bv": ma (mã thiết bị), r (mét, theo tiêu chuẩn đang áp dụng) hoặc cuon (1 | 2 cuộn vòi của tủ họng nước, hop là một tầng), hop (bỏ = cả Model). Luôn vẽ ở Model như PCCC_VUNGBV.
        static void OpVongBv(GoiSpec g, Dictionary<string, object> o)
        {
            string ma = LayChu(o, "ma", "");
            VatTu v = TimMa(g.Dm, ma);
            if (v == null || v.loai != "block") throw new System.Exception("vong_bv: mã thiết bị không có trong danh mục: \"" + ma + "\" (ma là mã block, vd HVT_TU, BC_KHOI)");
            bool theoCuon = Lay(o, "cuon") != null;
            if (theoCuon && Lay(o, "r") != null) throw new System.Exception("vong_bv: chỉ dùng một trong hai \"r\" (mét) hoặc \"cuon\" (số cuộn vòi)");
            if (theoCuon && v.ma != HN_TU) throw new System.Exception("vong_bv: \"cuon\" chỉ dùng cho tủ họng nước " + HN_TU);
            if (theoCuon && Lay(o, "hop") == null) throw new System.Exception("vong_bv: có \"cuon\" thì phải có \"hop\" là khung của một tầng, để cắt vòng theo nhà");
            if (theoCuon) BtNapDuLieu();
            double r = theoCuon ? HnCuon(o, 1) * BtSo("hn_cuon_dai") : LaySo(o, "r", 0);
            if (r <= 0) throw new System.Exception("vong_bv cần \"r\" > 0: bán kính bảo vệ theo MÉT, lấy theo tiêu chuẩn đang áp dụng");
            if (r > 100) throw new System.Exception("vong_bv: \"r\" = " + r.ToString(CultureInfo.InvariantCulture) + " m là quá lớn; \"r\" tính theo MÉT, không theo đơn vị bản vẽ (26 m thì ghi 26)");
            BlockTableRecord ms = (BlockTableRecord)g.Tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(g.Db), OpenMode.ForWrite);
            string lop;
            int xoa, le;
            List<Circle> vong = VongBaoVe(g.Db, g.Tr, ms, g.Dm, v, r, HopOp(g, o), out lop, out xoa, out le);
            g.Xoa += xoa;
            if (vong.Count == 0) throw new System.Exception("vong_bv: không có thiết bị " + v.ma + " nào " + (Lay(o, "hop") == null ? "trong Model" : "có điểm chèn trong \"hop\"") + " (chỉ xét block đặt trực tiếp, không xét thiết bị nằm trong block khác)" + (xoa > 0 ? " (đã xoá " + xoa + " vòng cũ)" : ""));
            Dictionary<string, object> kq = new Dictionary<string, object> { { "gi", "vong_bv" }, { "n", vong.Count }, { "l", lop }, { "thay", xoa }, { "le", le } };
            if (theoCuon) { List<string> bao = new List<string>(); kq["r"] = r; if (!VbCatTheoNha(g, ms, vong, r, HopOp(g, o), bao)) bao.Add("trong \"hop\" chưa có " + LAYER_VUNG + " nên vòng vẽ nguyên, không cắt theo nhà: nhận vùng (rai_phong chi_vung) rồi gọi lại"); if (bao.Count > 0) kq["canh_bao"] = bao; }
            else foreach (Circle c in vong) { g.Ve++; MoHop(g, c.GeometricExtents); }
            g.KqDoc.Add(kq);
        }
    }
}
