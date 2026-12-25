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

        /// Chèn thiết bị đề xuất đang có trong phiên; trả {số chèn, số bản cũ đã xoá}. Block đã được quét lại thành thiết bị thật thì giữ.
        static int[] TT_AtVeDeXuat(Database db, Transaction tr, FileDanhMuc dm)
        {
            double m = HeSoMet(db); HashSet<string> that = new HashSet<string>(PhienAmThanh.Mb.SelectMany(x => x.Nguon).Where(g => !g.DeXuat).Select(g => g.Khoa));
            List<ObjectId> cu = new List<ObjectId>();
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                if (br == null || that.Contains(br.Handle.ToString()) || !TT_DocXData(br).ContainsKey(TT_AT_DAU_DX)) continue;
                if (ttAtCua != null && TT_HkTrong(ttAtCua, new Point2d(br.Position.X, br.Position.Y))) cu.Add(id); // ngoài cửa sổ quét: thiết bị của mặt bằng khác, không đụng
            }
            TT_XoaMoKhoa(tr, cu);
            int so = 0;
            foreach (MatBangAm mb in PhienAmThanh.Mb)
                foreach (NguonAm g in mb.Nguon.Where(x => x.DeXuat))
                {
                    ObjectId id = ChenThietBi(db, tr, TimMa(dm, g.Ma), new Point3d((mb.GocX + g.X) / m, (mb.GocY + g.Y) / m, 0), 0.001 / m, 0);
                    TT_GhiXData(db, tr, (Entity)tr.GetObject(id, OpenMode.ForWrite), new Dictionary<string, string> { { TT_AT_DAU_DX, g.Nhan } });
                    so++;
                }
            return new int[] { so, cu.Count };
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
                foreach (BanDoMp b in (he == HeAm.Coi ? loa : coi).Where(x => !ds.Exists(y => y.Mb == x.Mb))) TT_MpXoa(db, tr, TT_AtKhoaBd(b.Mb, he)); // hệ này không còn trên mặt bằng đó
                if (ds.Count == 0) continue;
                HashSet<string> khoa = new HashSet<string>();
                foreach (BanDoMp b in ds)
                {
                    KiemEsc();
                    string k = TT_AtKhoaBd(b.Mb, he);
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

        /// Dấu của bản đồ: theo tên tầng; mặt bằng không tên thì theo tâm khu phòng (tròn 5 m), để quét lại bằng cửa sổ khác vẫn thay đúng bản cũ.
        static string TT_AtKhoaBd(MatBangMp mb, HeAm he)
        {
            string t = mb.Ten;
            if (t == "")
            {
                List<double[]> d = mb.Phong.SelectMany(p => p.Bien).ToList();
                t = "MB" + Math.Round((mb.GocX + (d.Min(p => p[0]) + d.Max(p => p[0])) / 2) / 5) + "_" + Math.Round((mb.GocY + (d.Min(p => p[1]) + d.Max(p => p[1])) / 2) / 5);
            }
            return "18-" + (he == HeAm.Coi ? "COI-" : "LOA-") + t;
        }
    }
}
