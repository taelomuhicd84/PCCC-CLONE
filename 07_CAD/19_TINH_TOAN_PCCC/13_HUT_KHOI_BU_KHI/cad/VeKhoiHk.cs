// Phép tính 13 hút khói — vẽ ống, phụ kiện, van bằng block từ tim ống (phần phụ, xoá và vẽ lại mỗi lần); chỉnh cỡ, hướng quạt; đọc lại block ống, miệng, quạt. C# 5.
// Dấu của khối phần phụ: hkphu = tên hệ, khoi = vai trò, nut = đoạn hoặc nút, co = cỡ ống lúc vẽ, tim = khoảng tới giữa đoạn (HK_ONG). Miệng, quạt mang hk như cũ, thêm khoi, co.
using System;
using System.Collections.Generic;
using System.Globalization;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;

namespace TKPCCC
{
    public partial class Lenh
    {
        /// Tuyến đã có cỡ, không lỗi. Không có block mẫu ⇒ báo một câu, chỉ còn tim ống.
        static void TT_HkVeKhoi(Database db, Transaction tr, KqHk kq, double m)
        {
            if (TT_HkBlock(db, tr, "HK_ONG").IsNull) { TT_HkNhac("Không thấy block mẫu ống gió " + TT_HK_FILE_MAU + ": bản vẽ chỉ có tim ống, chưa có hình ống và phụ kiện."); return; }
            string ten = PhienHutKhoi.TenHe();
            List<ObjectId> dsQuat = TT_HkTim(db, tr, ten, delegate(Entity e, Dictionary<string, string> xd) { return TT_HkXd(xd, "hk") == "quat"; });
            string kieu = TT_HkKieuQuat(tr, dsQuat);                    // giữ trạng thái đang chọn ở quạt trên bản vẽ
            Dictionary<string, double[]> daDo = new Dictionary<string, double[]>();
            KhoiHk quat = null;
            DoKhoiHk doKhoi = delegate(string vaiTro, Dictionary<string, double> so, Dictionary<string, string> chon)
            {
                if (vaiTro == "HK_QUAT" && kieu != null) chon["Kieu"] = kieu;
                string khoa = vaiTro + "|" + string.Join("|", new List<double>(so.Values).ConvertAll(delegate(double x) { return SoVn.Inv(x, 1); }).ToArray()) + "|" + string.Join("|", new List<string>(chon.Values).ToArray());
                double[] k;
                if (!daDo.TryGetValue(khoa, out k)) daDo[khoa] = k = TT_HkDoKhoi(db, tr, vaiTro, so, chon);
                return k;
            };
            List<string> hong = new List<string>();
            bool tuong = kieu == "Quat";
            HinhHk ve = kq.Ve = PhienHutKhoi.Tho.Ve = kieu == null ? null : new HinhHk { Truc = !tuong };
            foreach (KhoiHk k in PhuKienHk.Dung(kq.Tuyen, kq.Ts, doKhoi, PhienHutKhoi.LuuY, dsQuat.Count == 0 ? 0 : TT_HkDocTuong(tr, dsQuat[0], m), tuong))
            {
                if (ve != null && k.So.ContainsKey("DaiKhung")) ve.Quat = new double[] { k.X, k.Y, k.Goc, k.So["DaiKhung"] / 2000, k.So["RongKhung"] / 2000 };
                if (ve != null && k.VaiTro == "HK_VAN") ve.Van = new double[] { k.X, k.Y, k.Goc, 0.1, k.So["Rong"] / 2000, kq.Tuyen.Nut[k.Nut].Rong, kq.Tuyen.Nut[k.Nut].Cao };
                if (k.VaiTro == "HK_QUAT") { quat = k; kq.OngDung = PhienHutKhoi.Tho.OngDung = k.So["Rong"] < kq.Tuyen.Nut[0].Rong; PhienHutKhoi.Tho.CoVe = Hk.VietCo(kq.Tuyen.Nut[0].Rong, kq.Tuyen.Nut[0].Cao); continue; }      // quạt đã có trên bản vẽ, chỉ chỉnh lại
                if (k.Lop == Hk.LOP_SOAT) { Point3d p = TT_HkRa(k.X, k.Y, m); hong.Add(ToaDoGon(new Point2d(p.X, p.Y))); }
                Dictionary<string, string> dau = TT_HkDau("hkphu", ten);
                dau["nut"] = k.Nut.ToString(CultureInfo.InvariantCulture);
                if (k.VaiTro == "") foreach (List<double[]> n in k.Net)
                {
                    Polyline pl = new Polyline();
                    foreach (double[] d in n) { Point3d p = TT_HkRa(d[0], d[1], m); pl.AddVertexAt(pl.NumberOfVertices, new Point2d(p.X, p.Y), d[2], 0, 0); }
                    TT_HkThem(db, tr, pl, k.Lop, dau);
                }
                if (k.VaiTro == "") continue;
                if (k.VaiTro == "HK_ONG") { dau["co"] = Hk.VietCo(kq.Tuyen.Nut[k.Nut].Rong, kq.Tuyen.Nut[k.Nut].Cao); dau["tim"] = SoVn.Inv(k.Giua, 3); }
                TT_HkChen(db, tr, k, TT_HkRa(k.X, k.Y, m), k.VaiTro == "HK_VAN" ? Hk.LOP_VAN : k.Lop, dau);
            }
            if (quat != null && kieu != null) quat.Chon["Kieu"] = kieu;  // quạt vẽ dọc ống thì không qua doKhoi
            if (quat != null) TT_HkChinhThietBi(db, tr, ten, quat, m);
            if (hong.Count > 0) TT_HkNhac("Chỗ nối ống chưa có hình khớp ở: " + string.Join("; ", hong.ToArray()) + ".");
            if (tuong && ve.Quat == null)
            {
                NutHk q0 = kq.Tuyen.Nut[0]; Point3d p = TT_HkRa(q0.X, q0.Y, m);
                TT_HkNhac("Quạt ở " + ToaDoGon(new Point2d(p.X, p.Y)) + ": ống trước quạt không có đoạn thẳng nào đủ dài để vẽ quạt, côn, nối mềm nằm dọc ống, chỉ vẽ ký hiệu quạt. Kéo quạt ra xa miệng hút rồi chạy lại.");
            }
            // Ô ký hiệu quạt: quạt đã vẽ dọc ống thì ô này chỉ còn là chỗ cầm để kéo, không in; trục đứng thì nét đỏ
            if (ve != null)
                foreach (ObjectId id in TT_HkTim(db, tr, ten, delegate(Entity e, Dictionary<string, string> xd) { return TT_HkXd(xd, "hk") == "quat"; }))
                    TT_ByLayer((Entity)tr.GetObject(id, OpenMode.ForWrite, false, true), ve.Quat != null ? Hk.LOP_SOAT : ve.Truc ? Hk.LOP_VAN : Hk.LOP_MIENG);
            if (ve != null && ve.Truc && Hk.Tam(kq.Ts, "HK_LX") && Hk.So(kq.Ts, "HK_LX") == 0) TT_HkNhac("Quạt đã chuyển thành trục đứng mà cột áp chưa tính ống đứng: gõ ô Chiều dài không có trên mặt bằng, hoặc chạy lại Tự động từ vùng.");
            foreach (string s in TrinhBayHk.CauOng(kq)) TT_HkNhac(s);
        }

        /// "Quat" (gắn tường ngoài), "Truc dung", null = không có block quạt.
        static string TT_HkKieuQuat(Transaction tr, List<ObjectId> dsQuat)
        {
            BlockReference br = dsQuat.Count == 0 ? null : tr.GetObject(dsQuat[0], OpenMode.ForRead) as BlockReference;
            return br == null ? null : TT_HkThamSo(br, "Kieu", null, p => Convert.ToString(p.Value));
        }

        /// Quạt: đặt lại cỡ, hướng tại chỗ đang đứng. Miệng, quạt do máy vẽ còn mang block cũ (vừa thay block, trả về mẫu; vòng tròn quạt của bản vẽ cũ) thì đổi hình tại chỗ.
        static void TT_HkChinhThietBi(Database db, Transaction tr, string ten, KhoiHk quat, double m)
        {
            Dictionary<string, ObjectId> block = new Dictionary<string, ObjectId>();
            foreach (string v in new string[] { "HK_QUAT", "HK_MIENG" }) block[v] = TT_HkBlock(db, tr, v);
            foreach (ObjectId id in TT_HkTim(db, tr, ten, delegate(Entity e, Dictionary<string, string> xd) { return xd.ContainsKey("hk") && (xd.ContainsKey("khoi") ? e is BlockReference : TT_HkXd(xd, "hk") == "quat" && e is Circle); }))
            {
                Entity e = (Entity)tr.GetObject(id, OpenMode.ForWrite, false, true);
                Dictionary<string, string> xd = TT_DocXData(e);
                BlockReference br = e as BlockReference;
                bool laQuat = TT_HkXd(xd, "hk") == "quat";
                KhoiHk k = quat;
                if (!laQuat)
                {
                    k = new KhoiHk(); k.VaiTro = "HK_MIENG"; k.Goc = br.Rotation;
                    int r, c;
                    if (!TT_HkCoKhoi(br, xd, m, out r, out c)) continue;
                    k.So["Rong"] = r; k.So["Cao"] = c;
                }
                if (block[k.VaiTro].IsNull) continue;
                double[] p = TT_HkTamKhoi(tr, e, xd, m);                // trước khi xoay: gốc block người dùng có thể nằm ngoài tâm hình
                if (br != null && block[k.VaiTro] == (br.IsDynamicBlock ? br.DynamicBlockTableRecord : br.BlockTableRecord))
                {
                    if (!laQuat) continue;
                    br.Rotation = k.Goc;
                    if (TT_HkDatSo(br, k.So, k.Chon)) continue;
                }
                if (p == null) continue;
                xd["co"] = Hk.VietCo((int)k.So["Rong"], (int)k.So["Cao"]);
                e.Erase();
                TT_HkChen(db, tr, k, new Point3d(p[0] / m, p[1] / m, 0), Hk.LOP_MIENG, xd);
            }
        }

        // ---------- đọc lại ----------

        /// Tâm miệng, quạt (m, WCS). Block của plugin: điểm chèn, hoặc tâm hình ghi trong dấu "tam" khi gốc block lệch; khung block gồm cả nét ẩn nên không dùng.
        static double[] TT_HkTamKhoi(Transaction tr, Entity e, Dictionary<string, string> xd, double m)
        {
            BlockReference br = e as BlockReference;
            if (br == null || (!xd.ContainsKey("khoi") && Array.IndexOf(TT_HK_VAI_TRO, TenBlock(br, tr)) < 0)) return TT_HkTam(e, m);
            string[] t = TT_HkXd(xd, "tam").Split(';'); double x = 0, y = 0;
            if (t.Length == 2) { double.TryParse(t[0], NumberStyles.Float, CultureInfo.InvariantCulture, out x); double.TryParse(t[1], NumberStyles.Float, CultureInfo.InvariantCulture, out y); }
            Point3d p = new Point3d(x, y, 0).TransformBy(br.BlockTransform);
            return new double[] { p.X * m, p.Y * m };
        }

        /// Cỡ miệng: tham số Rong, Cao của block, không có (hoặc block đã co giãn cho khít) thì cỡ lúc vẽ nhân mức người dùng SCALE từ lúc đó.
        static bool TT_HkCoKhoi(BlockReference br, Dictionary<string, string> xd, double m, out int rong, out int cao)
        {
            double r = TT_HkDocSo(br, "Rong", m), c = TT_HkDocSo(br, "Cao", m);
            if (xd.ContainsKey("tam") || double.IsNaN(r) || double.IsNaN(c))
            {
                if (!Hk.DocCo(TT_HkXd(xd, "co"), out rong, out cao)) return false;
                string[] t = TT_HkXd(xd, "tl").Split(';');
                if (t.Length != 2 || !double.TryParse(t[0], NumberStyles.Float, CultureInfo.InvariantCulture, out r) || !double.TryParse(t[1], NumberStyles.Float, CultureInfo.InvariantCulture, out c)) return true;
                r = rong * Math.Abs(br.ScaleFactors.X) / r; c = cao * Math.Abs(br.ScaleFactors.Y) / c;
            }
            rong = (int)Math.Round(r); cao = (int)Math.Round(c);
            return true;
        }

        /// HK_ONG mà người dùng đã kéo Rong khác lúc vẽ ⇒ cỡ sửa tay, đặt ở giữa đoạn tim (m, WCS); còn lại, kể cả block đã co giãn cho khít ⇒ null. Cao giữ nguyên.
        static NhanHk TT_HkOngTay(Entity e, Dictionary<string, string> xd, double m)
        {
            BlockReference br = e as BlockReference;
            NhanHk n = new NhanHk();
            if (br == null || TT_HkXd(xd, "khoi") != "HK_ONG" || xd.ContainsKey("tam") || !Hk.DocCo(TT_HkXd(xd, "co"), out n.Rong, out n.Cao)) return null;
            double r = TT_HkDocSo(br, "Rong", m), giua;
            if (!double.TryParse(TT_HkXd(xd, "tim"), NumberStyles.Float, CultureInfo.InvariantCulture, out giua)) giua = TT_HkDocSo(br, "Dai", m) / 2000; // ống của bản vẽ cũ không có dấu này
            if (double.IsNaN(r) || double.IsNaN(giua) || Math.Abs(r - n.Rong) < 1) return null;
            n.Rong = (int)Math.Round(r); n.Goc = br.Rotation;
            Point3d p = br.Position + Vector3d.XAxis.TransformBy(br.BlockTransform).GetNormal() * (giua / m);
            n.X = p.X * m; n.Y = p.Y * m;
            return n;
        }
    }
}
