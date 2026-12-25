// Phép tính 18 — vẽ lên bản vẽ: thiết bị đề xuất (block thư viện), bản đồ mức âm từng mặt bằng, từng hệ. Vẽ lại thì thay bản cũ. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.AmThanh;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_AT_DAU_DX = "amthanhdx";                            // XData của block do lệnh vẽ chèn cho thiết bị đề xuất

        static ObjectId TT_AtBlock(Database db, string khoa) { ObjectId id; return db.TryGetObjectId(new Handle(Convert.ToInt64(khoa, 16)), out id) && !id.IsErased ? id : ObjectId.Null; }

        /// Số thiết bị đề xuất đã vẽ mà người dùng đã dời, xoay khỏi chỗ đang tính.
        public static int TT_AtDoiCho(Document doc)
        {
            if (doc == null) return 0;                                      // nút Thuyết minh, đã đóng hết bản vẽ
            Database db = doc.Database; double m = HeSoMet(db); int so = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (KeyValuePair<string, NguonAm> d in PhienAmThanh.DaVe)
                {
                    ObjectId id = TT_AtBlock(db, d.Key); BlockReference br = id.IsNull ? null : tr.GetObject(id, OpenMode.ForRead) as BlockReference; MatBangAm mb = PhienAmThanh.Mb[d.Value.Mb];
                    if (br != null && (Math.Abs(br.Position.X * m - mb.GocX - d.Value.X) > 0.001 || Math.Abs(br.Position.Y * m - mb.GocY - d.Value.Y) > 0.001 || Math.Abs(Math.Sin(br.Rotation / 2)) > 1e-4)) so++;
                }
                tr.Commit();
            }
            return so;
        }

        /// Chèn thiết bị đề xuất đang có trong phiên vào daVe (handle ⇒ thiết bị); trả {số chèn, số bản cũ đã xoá, số block có dấu đề xuất không phải của phiên: người dùng chép thêm, giữ nguyên}. Block đã được quét lại thành thiết bị thật thì giữ.
        /// Block có dấu cùng hệ nằm đúng chỗ sắp chèn là bản vẽ lần trước sống lại sau Undo: thay.
        static int[] TT_AtVeDeXuat(Database db, Transaction tr, FileDanhMuc dm, Dictionary<string, NguonAm> daVe)
        {
            double m = HeSoMet(db); int giu = 0; HashSet<string> that = new HashSet<string>(PhienAmThanh.Mb.SelectMany(x => x.Nguon).Where(g => !g.DeXuat).Select(g => g.Khoa));
            List<ObjectId> cu = new List<ObjectId>();
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference; string dau;    // dau: số hiệu lúc vẽ, chữ đầu là hệ (C, L)
                if (br == null || that.Contains(br.Handle.ToString()) || !TT_DocXData(br).TryGetValue(TT_AT_DAU_DX, out dau)) continue;
                if (PhienAmThanh.DaVe.ContainsKey(br.Handle.ToString()) || PhienAmThanh.Mb.Exists(b => b.Nguon.Exists(g => g.DeXuat && dau.StartsWith(g.Nhan.Substring(0, 1), StringComparison.Ordinal) && Math.Abs(br.Position.X * m - b.GocX - g.X) <= 0.01 && Math.Abs(br.Position.Y * m - b.GocY - g.Y) <= 0.01))) cu.Add(id);
                else if (ttAtCua != null && TT_HkTrong(ttAtCua, new Point2d(br.Position.X, br.Position.Y))) giu++;
            }
            TT_XoaMoKhoa(tr, cu);
            int so = 0;
            foreach (MatBangAm mb in PhienAmThanh.Mb)
                foreach (NguonAm g in mb.Nguon.Where(x => x.DeXuat))
                {
                    ObjectId id = ChenThietBi(db, tr, TimMa(dm, g.Ma), new Point3d((mb.GocX + g.X) / m, (mb.GocY + g.Y) / m, 0), 0.001 / m, 0);
                    TT_GhiXData(db, tr, (Entity)tr.GetObject(id, OpenMode.ForWrite), new Dictionary<string, string> { { TT_AT_DAU_DX, g.Nhan } });
                    daVe[id.Handle.ToString()] = g; so++;
                }
            return new int[] { so, cu.Count, giu };
        }

        /// Mỗi mặt bằng, mỗi hệ một bản đồ. Hai bản đồ của cùng mặt bằng nằm chồng nhau nên mỗi hệ một layer, layer của loa đóng băng sẵn. cg: góc trên trái chú giải đầu tiên, các chú giải sau xếp xuống dưới. Trả {số bản đồ, 1 nếu bản đồ loa đang ẩn}.
        static int[] TT_AtVeBanDo(Database db, Transaction tr, KqAmThanh kq, Point2d cg)
        {
            List<BanDoMp> coi = BanDoAt.Tao(kq, HeAm.Coi), loa = BanDoAt.Tao(kq, HeAm.Loa); int so = 0; bool hai = coi.Count > 0 && loa.Count > 0, an = false;
            LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
            foreach (HeAm he in new HeAm[] { HeAm.Coi, HeAm.Loa })
            {
                List<BanDoMp> ds = he == HeAm.Coi ? coi : loa; string ten = he == HeAm.Coi ? "PCCC_TT_AT_COI" : "PCCC_TT_AT_LOA"; 
                bool dong = hai && (lt.Has(ten) ? ((LayerTableRecord)tr.GetObject(lt[ten], OpenMode.ForRead)).IsFrozen : he == HeAm.Loa);   // đã có layer: theo người dùng đang bật, tắt; đọc trước TT_TaoLayer vì hàm đó mở băng
                foreach (BanDoMp b in (he == HeAm.Coi ? loa : coi).Where(x => !ds.Exists(y => y.Mb == x.Mb))) TT_MpXoa(db, tr, TT_AtKhoaBd(db, tr, b.Mb, he)); // hệ này không còn trên mặt bằng đó
                if (ds.Count == 0) continue;
                HashSet<string> khoa = new HashSet<string>();
                foreach (BanDoMp b in ds)
                {
                    KiemEsc();
                    string k = TT_AtKhoaBd(db, tr, b.Mb, he);
                    TT_MpVe(db, tr, b, k, 0.25, cg);
                    cg = new Point2d(cg.X, cg.Y - 0.45 * (b.Thang.Mau.Length + b.GhiChu.Count + 3) / b.Mb.M); // 0,25 m cao chữ, 1,8 lần một dòng, như TT_MpVe
                    khoa.Add(k); so++;
                }
                ObjectId lop = TT_TaoLayer(db, tr, ten, 7, LineWeight.LineWeight018, "Continuous");
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity; string v;
                    if (e != null && TT_DocXData(e).TryGetValue(TT_MP_DAU, out v) && khoa.Contains(v)) { e.UpgradeOpen(); e.LayerId = lop; }
                }
                LayerTableRecord l = (LayerTableRecord)tr.GetObject(lop, OpenMode.ForRead);
                if (dong != l.IsFrozen && lop != db.Clayer) { l.UpgradeOpen(); l.IsFrozen = dong; }
                if (he == HeAm.Loa) an = l.IsFrozen;
            }
            return new int[] { so, an ? 1 : 0 };
        }

        /// Dấu của bản đồ: theo tên tầng. Bản đồ cũ nằm trên chính mặt bằng này thì dùng lại dấu của nó (vẽ thay); mặt bằng khác trùng tên tầng (báo cháy và loa vẽ riêng) thì thêm số, không thay bản đồ của nhau.
        static string TT_AtKhoaBd(Database db, Transaction tr, MatBangMp mb, HeAm he)
        {
            string goc = "18-" + (he == HeAm.Coi ? "COI-" : "LOA-") + (mb.Ten == "" ? "MB" : mb.Ten), k = goc; HashSet<string> da = new HashSet<string>();
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference; Dictionary<string, string> dau = br == null ? null : TT_DocXData(br); string v;
                if (br == null || !dau.TryGetValue(TT_MP_DAU, out v) || dau.ContainsKey(TT_MP_DAU + "cg") || v != goc && !v.StartsWith(goc + "#", StringComparison.Ordinal)) continue;
                Extents3d? h = br.Bounds;                                   // null: người dùng xoá hết ruột bản đồ
                if (!h.HasValue) continue;
                double[] b = HopWcs(h.Value, Matrix3d.Identity);
                if (b[0] < mb.H[2] && b[2] > mb.H[0] && b[1] < mb.H[3] && b[3] > mb.H[1]) return v;
                da.Add(v);
            }
            for (int n = 2; da.Contains(k); n++) k = goc + "#" + n;
            return k;
        }
    }
}
