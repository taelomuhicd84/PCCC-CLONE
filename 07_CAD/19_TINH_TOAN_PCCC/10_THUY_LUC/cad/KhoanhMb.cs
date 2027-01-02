// Vẽ hình khoanh khu vực tính toán (HinhMatBang.cs) lên mặt bằng đầu phun, cùng lúc với sơ đồ không gian. XData sodo = "mb": quét ống, đếm thiết bị bỏ qua.
using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_DAU_MB = "mb";

        /// Hình khoanh của kết quả trong phiên; null = chưa có kết quả hợp lệ, không có đầu phun hoạt động. caoChu: m.
        static HinhPhang TT_HinhMatBang(Database db, double caoChu)
        {
            KetQuaMang kq = PhienThuyLuc.KetQua; if (kq == null || kq.Loi.Count > 0) return null;
            double k = HeSoMet(db); TangQuet t = kq.DauChuDao < 0 ? null : TT_TangChuDao();
            HinhPhang h = SoDoKg.MatBang(PhienThuyLuc.Mang, kq, caoChu, TT_ChuMatBang(db), GocNgang(), t == null || t.Khung == null ? null : new double[] { (t.Khung[0] - t.GocX) * k, (t.Khung[1] - t.GocY) * k, (t.Khung[2] - t.GocX) * k, (t.Khung[3] - t.GocY) * k }); return h.Net.Count == 0 ? null : h;
        }

        /// Hộp bao (m, trừ gốc tầng) của chữ, kích thước, chữ dẫn có sẵn quanh tầng có đầu phun chủ đạo.
        static List<double[]> TT_ChuMatBang(Database db)
        {
            List<double[]> ra = new List<double[]>(); if (PhienThuyLuc.KetQua.DauChuDao < 0) return ra;
            TangQuet t = TT_TangChuDao(); double k = HeSoMet(db), x1 = double.MaxValue, y1 = double.MaxValue, x2 = double.MinValue, y2 = double.MinValue;
            foreach (NutMang n in PhienThuyLuc.Mang.Nut) if (n.Tang == t.Chi) { x1 = Math.Min(x1, n.X); y1 = Math.Min(y1, n.Y); x2 = Math.Max(x2, n.X); y2 = Math.Max(y2, n.Y); }
            double le = (x2 - x1 + y2 - y1) / 2; // xa hơn thì chữ dẫn không tới
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead, false) as Entity;
                    if (!(e is DBText || e is MText || e is Dimension || e is Leader || e is MLeader || e is BlockReference && e.Layer.StartsWith("PCCC_", StringComparison.Ordinal)) || TT_DocXData(e).ContainsKey("sodo")) continue;
                    try
                    {
                        Extents3d h = e is MText ? GomKl.KL_HopChu(e) : e.GeometricExtents; double[] b = { (h.MinPoint.X - t.GocX) * k, (h.MinPoint.Y - t.GocY) * k, (h.MaxPoint.X - t.GocX) * k, (h.MaxPoint.Y - t.GocY) * k };
                        if (b[0] < x2 + le && b[2] > x1 - le && b[1] < y2 + le && b[3] > y1 - le) ra.Add(b);
                    }
                    catch (Autodesk.AutoCAD.Runtime.Exception) { } // chữ trống: không có hộp bao
                }
                tr.Commit();
            }
            return ra;
        }

        /// Luôn xoá nét khoanh lần trước; h khác null thì vẽ.
        static void TT_KhoanhMatBang(Database db, Transaction tr, HinhPhang h, double caoChu)
        {
            TT_XoaTheoDau(db, tr, "sodo", TT_DAU_MB); if (h == null) return;
            TangQuet t = TT_TangChuDao(); Extents3d hop;
            TT_VeHinhPhang(db, tr, h, new Point3d(t.GocX, t.GocY, 0), caoChu, new Dictionary<string, string> { { "sodo", TT_DAU_MB } }, out hop, new double[2], GocNgang());
        }

        static TangQuet TT_TangChuDao() { NutMang n = PhienThuyLuc.Mang.Nut[PhienThuyLuc.KetQua.DauChuDao]; return PhienThuyLuc.Mang.Tang.Find(t => t.Chi == n.Tang); }

        /// Đầu phun chủ đạo trên mặt bằng, toạ độ bản vẽ; null = hệ chỉ có họng nước.
        static object[] TT_ToaDoChuDao(Database db)
        {
            int i = PhienThuyLuc.KetQua.DauChuDao; if (i < 0 || PhienThuyLuc.KetQua.ChiHong) return null;
            NutMang n = PhienThuyLuc.Mang.Nut[i]; TangQuet t = TT_TangChuDao(); double k = HeSoMet(db);
            return new object[] { Math.Round(n.X / k + t.GocX, 3), Math.Round(n.Y / k + t.GocY, 3) };
        }
    }
}
