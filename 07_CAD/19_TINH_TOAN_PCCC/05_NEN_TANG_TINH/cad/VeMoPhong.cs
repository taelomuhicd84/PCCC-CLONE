// Nền chung của phép tính 17, 18 — vẽ bản đồ mô phỏng (BanDoMp) lên bản vẽ: mảng màu dưới cùng, đường đồng mức, dấu điểm xấu nhất, chú giải. Vẽ lại cùng khoá thì thay bản cũ. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.MoPhong;
using Gdi = System.Drawing;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_MP_DAU = "mophong", TT_MP_LOP_MAU = "PCCC_TT_MP_MAU", TT_MP_LOP_NET = "PCCC_TT_MP_NET";

        /// khoa: dấu của bản đồ này, vd "17-T3"; vẽ lại cùng khoá thì xoá bản cũ, chú giải ở nguyên chỗ (kể cả chỗ người dùng đã dời). caoChu: m trên mặt bằng.
        /// gocChuGiai: góc trên trái chú giải, WCS, đơn vị bản vẽ; null = dưới mặt bằng. Trả số đối tượng trên model space.
        static int TT_MpVe(Database db, Transaction tr, BanDoMp bd, string khoa, double caoChu = 0.25, Point2d? gocChuGiai = null)
        {
            MatBangMp mb = bd.Mb; double m = mb.M, cao = caoChu / m, net = 0.02 / m;
            Func<double, double, Point2d> P = (x, y) => new Point2d((x + mb.GocX) / m, (y + mb.GocY) / m);
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
            Point2d? cgCu = null;
            foreach (ObjectId id in ms)
            {
                BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                string v;
                if (br != null && TT_DocXData(br).TryGetValue(TT_MP_DAU + "cg", out v) && v == khoa) cgCu = new Point2d(br.Position.X, br.Position.Y);
            }
            TT_XoaTheoDau(db, tr, TT_MP_DAU, khoa);
            ObjectId lopMau = TT_TaoLayer(db, tr, TT_MP_LOP_MAU, 8, LineWeight.LineWeight000, "Continuous"), lopNet = TT_TaoLayer(db, tr, TT_MP_LOP_NET, 7, LineWeight.LineWeight018, "Continuous"), kieu = DamBaoKieuChu(db, tr);
            Dictionary<string, string> dau = new Dictionary<string, string> { { TT_MP_DAU, khoa } };
            int so = 0;
            Action<BlockTableRecord, Entity, ObjectId, Gdi.Color> them = delegate(BlockTableRecord vao, Entity e, ObjectId lop, Gdi.Color mau)
            {
                e.LayerId = lop;
                if (!mau.IsEmpty) e.Color = Color.FromRgb(mau.R, mau.G, mau.B);
                vao.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true);
                if (vao == ms) { TT_GhiXData(db, tr, e, dau); so++; }
            };
            Action<BlockTableRecord, Point2d, Point2d, Gdi.Color> o4 = (vao, a, b, mau) => them(vao, new Solid(new Point3d(a.X, a.Y, 0), new Point3d(b.X, a.Y, 0), new Point3d(a.X, b.Y, 0), new Point3d(b.X, b.Y, 0)), lopMau, mau);
            Action<BlockTableRecord, string, Point2d, double, bool, Gdi.Color> chu = delegate(BlockTableRecord vao, string s, Point2d p, double c, bool giua, Gdi.Color mau)
            {
                DBText t = new DBText { TextStyleId = kieu, Height = c, TextString = s, Position = new Point3d(p.X, p.Y, 0), Justify = giua ? AttachmentPoint.MiddleCenter : AttachmentPoint.MiddleLeft, AlignmentPoint = new Point3d(p.X, p.Y, 0) };
                t.SetDatabaseDefaults(db); t.TextStyleId = kieu; t.Height = c;
                them(vao, t, lopNet, mau); if (mau.IsEmpty) t.ColorIndex = 7; t.AdjustAlignment(db); // màu 7: trắng trên nền đen, đen trên nền trắng; không theo màu hiện hành
            };
            Action<BlockTableRecord, IList<Point2d>, double, Gdi.Color> duong = delegate(BlockTableRecord vao, IList<Point2d> d, double rong, Gdi.Color mau)
            {
                bool kin = d.Count > 3 && d[0].IsEqualTo(d[d.Count - 1]);
                Polyline pl = new Polyline();
                for (int i = 0; i < d.Count - (kin ? 1 : 0); i++) pl.AddVertexAt(i, d[i], 0, rong, rong);
                pl.Closed = kin;
                them(vao, pl, lopNet, mau);
            };

            // Mảng màu: một block để cả bản đồ là một đối tượng, đẩy xuống dưới nét kiến trúc
            Point2d goc = P(0, 0);
            BlockTableRecord nen = TT_MpBlock(db, tr, bt, "TT_MP_" + khoa);
            foreach (KqPhongMp k in bd.Kq)
            {
                KiemEsc();
                foreach (OMau x in k.Luoi.MangMau(k.Gia, bd.Thang)) o4(nen, new Point2d(x.X0 / m, x.Y0 / m), new Point2d(x.X1 / m, x.Y1 / m), bd.Thang.Mau[x.Bac]);
            }
            BlockReference brNen = new BlockReference(new Point3d(goc.X, goc.Y, 0), nen.ObjectId);
            them(ms, brNen, lopMau, Gdi.Color.Empty);
            using (ObjectIdCollection day = new ObjectIdCollection(new ObjectId[] { brNen.ObjectId })) ((DrawOrderTable)tr.GetObject(ms.DrawOrderTableId, OpenMode.ForWrite)).MoveToBottom(day);

            Gdi.Color xam = Gdi.Color.FromArgb(50, 50, 50); List<Point2d> daSo = new List<Point2d>();
            foreach (KqPhongMp k in bd.Kq)
                foreach (double muc in bd.Thang.Nguong)
                    foreach (List<double[]> d in k.Luoi.DongMuc(k.Gia, muc))
                    {
                        duong(ms, d.ConvertAll(q => P(q[0], q[1])), net, xam);
                        double dai = 0; for (int i = 1; i < d.Count; i++) dai += Math.Abs(d[i][0] - d[i - 1][0]) + Math.Abs(d[i][1] - d[i - 1][1]);
                        Point2d giua = P(d[d.Count / 2][0], d[d.Count / 2][1]);
                        if (dai < 8 * caoChu || daSo.Exists(p => p.GetDistanceTo(giua) < 2 * cao)) continue; // các đường mức sát nhau: số sau đè số trước
                        daSo.Add(giua); chu(ms, SoVn.VietGon(muc, 3), giua, 0.8 * cao, true, xam);
                    }
            foreach (TbMp t in bd.Tb)
            {
                Point2d p = P(t.X, t.Y); double r = 0.6 * cao;
                if (t.Kieu == 3) foreach (int s in new int[] { 1, -1 }) duong(ms, new Point2d[] { new Point2d(p.X - r, p.Y - s * r), new Point2d(p.X + r, p.Y + s * r) }, 2 * net, t.Mau);
                if (t.Nhan != "") chu(ms, t.Nhan, new Point2d(p.X, p.Y + 1.6 * cao), cao, true, t.Mau);
            }

            // Chú giải: một block, người dùng dời được, vẽ lại vẫn ở chỗ đã dời
            BlockTableRecord cg = TT_MpBlock(db, tr, bt, "TT_MP_CG_" + khoa);
            double yc = 0;
            Action<string, double> dong = delegate(string s, double lech) { chu(cg, s, new Point2d(lech, yc), cao, false, Gdi.Color.Empty); yc -= 1.8 * cao; };
            if (bd.Ten != "") dong(bd.Ten, 0);
            for (int i = 0; i < bd.Thang.Mau.Length; i++) { o4(cg, new Point2d(0, yc - 0.6 * cao), new Point2d(2 * cao, yc + 0.6 * cao), bd.Thang.Mau[i]); dong(bd.Thang.Ten(i), 2.6 * cao); }
            foreach (string s in bd.GhiChu) dong(s, 0);
            double[] h = bd.Hop();
            Point2d pc = cgCu ?? gocChuGiai ?? P(h[0], h[1] - 2);
            BlockReference brCg = new BlockReference(new Point3d(pc.X, pc.Y, 0), cg.ObjectId);
            them(ms, brCg, lopNet, Gdi.Color.Empty);
            TT_GhiXData(db, tr, brCg, new Dictionary<string, string> { { TT_MP_DAU, khoa }, { TT_MP_DAU + "cg", khoa } });
            return so;
        }

        /// Xoá bản đồ trên model space, trả số đối tượng đã xoá.
        static int TT_MpXoa(Database db, Transaction tr, string khoa) { return TT_XoaTheoDau(db, tr, TT_MP_DAU, khoa); }

        /// Định nghĩa block tên đó, rỗng: đã có thì xoá ruột dùng lại, không để rác sau mỗi lần vẽ.
        static BlockTableRecord TT_MpBlock(Database db, Transaction tr, BlockTable bt, string ten)
        {
            foreach (char c in "<>/\\\":;?*|,=`") ten = ten.Replace(c, '_');
            if (bt.Has(ten))
            {
                BlockTableRecord cu = (BlockTableRecord)tr.GetObject(bt[ten], OpenMode.ForWrite);
                foreach (ObjectId id in cu.Cast<ObjectId>().ToList()) tr.GetObject(id, OpenMode.ForWrite).Erase();
                return cu;
            }
            if (!bt.IsWriteEnabled) bt.UpgradeOpen();
            BlockTableRecord b = new BlockTableRecord { Name = ten };
            bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
            return b;
        }
    }
}
