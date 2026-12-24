// Vùng loại trừ PCCC_LOAITRU, ống gió, vẽ tạm xem trước PCCC_XEM_TRUOC, dấu soát PCCC_SOAT. Tách từ Rai.cs (26/11/2026: mỗi thư mục số của 07_CAD là một hạng mục tính năng, xem 07_CAD/README.md).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string LAYER_LOAI_TRU = "PCCC_LOAITRU";   // polyline kín: lỗ thang, giếng trời... không rải trong đó
        const string LAYER_XEM_TRUOC = "PCCC_XEM_TRUOC"; // bản vẽ tạm của XemTruoc, không in
        const string LAYER_SOAT = "PCCC_SOAT";           // dấu soát: vòng tròn + số + lý do ở chỗ bước 1 nghi nhận vùng sai, không in

        /// Tách polyline kín layer PCCC_LOAITRU khỏi vùng chọn (không đưa vào dựng phòng); trả đa giác loại trừ, conLai = các id còn lại.
        static List<List<Point2d>> TachLoaiTru(Database db, ObjectId[] ids, out ObjectId[] conLai)
        {
            List<List<Point2d>> kq = new List<List<Point2d>>();
            List<ObjectId> con = new List<ObjectId>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in ids)
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    Polyline pl = e as Polyline;
                    Circle ci = e as Circle;
                    if (e != null && (pl != null || ci != null) && string.Equals(e.Layer, LAYER_LOAI_TRU, StringComparison.OrdinalIgnoreCase))
                    {
                        if (ci != null) kq.Add(DaGiacTron(ci, 72));
                        else if (KinPl(pl)) kq.Add(DinhPl(pl));
                    }
                    else con.Add(id);
                }
                tr.Commit();
            }
            conLai = con.ToArray();
            return kq;
        }

        /// Ống gió (spec addin mẫu "vật cản trần"): polyline kín, vòng tròn trên layer tên có ONG_GIO, ONG-GIO, ONGGIO hoặc DUCT. Tách khỏi vùng chọn
        /// (không đưa vào dựng phòng); trả đa giác ống. shortcut: nhận ống theo tên layer cố định; bản vẽ đặt tên khác thì thêm từ khoá vào DUOI_ONG_GIO.
        static readonly string[] DUOI_ONG_GIO = { "ONG_GIO", "ONG-GIO", "ONGGIO", "DUCT" };
        static List<List<Point2d>> TachOngGio(Database db, ObjectId[] ids, out ObjectId[] conLai)
        {
            List<List<Point2d>> kq = new List<List<Point2d>>();
            List<ObjectId> con = new List<ObjectId>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in ids)
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    Polyline pl = e as Polyline;
                    Circle ci = e as Circle;
                    string lop = e == null ? "" : BoDau(e.Layer).ToUpperInvariant();
                    if ((pl != null || ci != null) && DUOI_ONG_GIO.Any(k => lop.Contains(k)))
                    {
                        if (ci != null) kq.Add(DaGiacTron(ci, 72));
                        else if (KinPl(pl)) kq.Add(DinhPl(pl));
                    }
                    else con.Add(id);
                }
                tr.Commit();
            }
            conLai = con.ToArray();
            return kq;
        }

        /// Điểm p trong đa giác q: dịch theo hướng tới cạnh gần nhất, qua biên thêm "qua". null = đa giác suy biến.
        static Point2d? DichRaNgoai(List<Point2d> q, Point2d p, double qua)
        {
            Point2d? gan = null;
            double dMin = double.MaxValue;
            for (int i = 0; i < q.Count; i++)
            {
                Point2d a = q[i], b = q[(i + 1) % q.Count];
                Vector2d ab = b - a;
                double t = ab.LengthSqrd < 1e-12 ? 0 : Math.Max(0, Math.Min(1, (p - a).DotProduct(ab) / ab.LengthSqrd));
                Point2d c = a + ab * t;
                double dd = c.GetDistanceTo(p);
                if (dd < dMin) { dMin = dd; gan = c; }
            }
            if (!gan.HasValue || dMin < 1e-9) return null;
            Vector2d v = (gan.Value - p).GetNormal();
            return gan.Value + v * qua;
        }

        static ObjectId LopXemTruoc(Database db, Transaction tr)
        {
            ObjectId lop = DamBaoLayer(db, tr, LAYER_XEM_TRUOC, 3);
            ((LayerTableRecord)tr.GetObject(lop, OpenMode.ForWrite)).IsPlottable = false;
            return lop;
        }

        static int VeTam(Transaction tr, BlockTableRecord ms, Entity e, ObjectId lop)
        {
            e.LayerId = lop;
            ms.AppendEntity(e);
            tr.AddNewlyCreatedDBObject(e, true);
            return 1;
        }

        /// Xoá mọi đối tượng layer PCCC_XEM_TRUOC trong không gian đang vẽ; trả số đã xoá.
        static int XoaXemTruoc(Database db, Transaction tr, BlockTableRecord ms)
        {
            LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
            if (!lt.Has(LAYER_XEM_TRUOC)) return 0;
            ObjectId lop = lt[LAYER_XEM_TRUOC];
            int n = 0;
            foreach (ObjectId id in ms)
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e != null && e.LayerId == lop) { e.UpgradeOpen(); e.Erase(); n++; }
            }
            return n;
        }

        // ---------- Dấu soát (kế hoạch duyệt 18/12: người chỉ soát vài chỗ máy nghi sai) ----------

        /// Bỏ dấu soát khỏi các đối tượng chọn: vòng tròn, chữ của nó không phải nét tường, cột, tên phòng, nhãn dầm.
        static ObjectId[] BoDauSoat(Database db, ObjectId[] ids)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
                ObjectId lop = lt.Has(LAYER_SOAT) ? lt[LAYER_SOAT] : ObjectId.Null;
                if (!lop.IsNull) ids = ids.Where(id => { Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity; return e == null || e.LayerId != lop; }).ToArray();
                tr.Commit();
            }
            return ids;
        }

        const double SOAT_R_M = 0.6, SOAT_CHU_M = 0.25;
        const string APP_SOAT = "TKPCCC"; // XData "soat": dấu do máy vẽ; đối tượng khác trên layer PCCC_SOAT là của người dùng, không bao giờ xoá

        static bool LaDauSoat(Entity e)
        {
            using (ResultBuffer rb = e.GetXDataForApplication(APP_SOAT)) return rb != null && rb.AsArray().Any(x => Convert.ToString(x.Value) == "soat");
        }

        /// Chữ của dấu bỏ khoảng trắng, cắt khúc ≤ 80 ký tự (một chuỗi XData tối đa 255 byte): ghi kèm lúc vẽ để biết người dùng đã sửa chữ.
        static IEnumerable<string> KhucChuSoat(MText t)
        {
            string s = Regex.Replace(t.Text, @"\s+", "");
            for (int i = 0; i < s.Length; i += 80) yield return s.Substring(i, Math.Min(80, s.Length - i));
        }

        /// Chữ khác nội dung máy ghi lúc vẽ: thành ghi chú của người dùng.
        static bool DaSuaChuSoat(MText t)
        {
            using (ResultBuffer rb = t.GetXDataForApplication(APP_SOAT)) return string.Concat(rb.AsArray().Skip(2).Select(x => x.Value)) != string.Concat(KhucChuSoat(t)); // 2 = tên ứng dụng, "soat"
        }

        /// Đổi layer dấu soát sang in được / không in bằng transaction riêng; false = không có layer hoặc đã đúng như vậy.
        static bool DatInSoat(Database db, bool co)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
                if (!lt.Has(LAYER_SOAT)) return false;
                LayerTableRecord l = (LayerTableRecord)tr.GetObject(lt[LAYER_SOAT], OpenMode.ForRead);
                if (l.IsPlottable == co) return false;
                l.UpgradeOpen();
                l.IsPlottable = co;
                tr.Commit();
                return true;
            }
        }

        /// Xoá vòng tròn và chữ của dấu soát (chữ người dùng đã sửa thì giữ) có tâm thoả "trong" (điểm đặt chữ cao hơn tâm vòng một chiều cao chữ, xem VeDauSoat).
        static void XoaDauSoat(Database db, Transaction tr, BlockTableRecord ms, Func<Point2d, bool> trong, double m)
        {
            LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
            if (!lt.Has(LAYER_SOAT)) return;
            ObjectId lop = lt[LAYER_SOAT];
            foreach (ObjectId id in ms)
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null || e.LayerId != lop) continue;
                Circle c = e as Circle;
                MText t = e as MText;
                if (c == null && t == null || !LaDauSoat(e) || t != null && DaSuaChuSoat(t)) continue;
                if (trong(c != null ? new Point2d(c.Center.X, c.Center.Y) : new Point2d(t.Location.X, t.Location.Y - SOAT_CHU_M / m))) tr.GetObject(id, OpenMode.ForWrite, false, true).Erase(); // true: cả khi layer bị khoá (LAYISO)
            }
        }

        // Lời ngắn cho kỹ sư theo cụm từ trong dòng can_soat (Rai.cs CanSoat, GhepCum, BoOXChung); gặp cụm đầu tiên thì dùng, không có cụm nào thì giữ nguyên câu.
        static readonly string[][] LY_DO_SOAT = {
            new[] { "chưa đổi", "hai cách nhận vùng ra khác nhau" }, new[] { "hết vùng", "nghi thiếu vùng" }, new[] { "đã bỏ", "ô dấu X: đã bỏ vùng" }, new[] { "chưa trừ", "ô dấu X: chưa trừ khỏi vùng" },
            new[] { "bỏ trống một phần", "vùng có thể thiếu một mảng" }, new[] { " gộp ", "nghi gộp nhiều phòng" }, new[] { " chia ", "nghi chia thừa phòng" }, new[] { "chỉ ", "nghi thiếu phòng" },
            new[] { "coi là mái che", "coi là mái che: chỗ này chưa có vùng" }, new[] { "cùng cỡ sân trong", "coi là sân trong: chỗ này chưa có vùng" }, new[] { "coi là hành lang bên", "hành lang này chưa có vùng" } };

        /// Điểm -> lý do (nhiều lý do: xuống dòng) từ các dòng CanSoat "m²@x,y vì" và TenKhongVung "TÊN@x,y"; hai chỗ cách nhau dưới 1 m là một dấu.
        static List<KeyValuePair<Point2d, string>> GomDauSoat(List<string> canSoat, List<string> tenKhong, double m)
        {
            List<KeyValuePair<Point2d, string>> kq = new List<KeyValuePair<Point2d, string>>();
            Action<Match, string> them = (k, lyDo) =>
            {
                if (!k.Success) return;
                Point2d p = new Point2d(double.Parse(k.Groups[1].Value, CultureInfo.InvariantCulture), double.Parse(k.Groups[2].Value, CultureInfo.InvariantCulture));
                lyDo = lyDo.Length > 60 ? lyDo.Substring(0, 60) : lyDo;
                int i = kq.FindIndex(x => x.Key.GetDistanceTo(p) < 1 / m);
                if (i < 0) kq.Add(new KeyValuePair<Point2d, string>(p, lyDo));
                else if (!kq[i].Value.Split('\n').Contains(lyDo)) kq[i] = new KeyValuePair<Point2d, string>(kq[i].Key, kq[i].Value + "\n" + lyDo);
            };
            foreach (string s in canSoat ?? new List<string>())
            {
                Match k = Regex.Match(s, @"@(-?[\d.]+),(-?[\d.]+)");
                string vi = s.Substring(k.Index + k.Length);
                string[] gon = LY_DO_SOAT.FirstOrDefault(x => vi.Contains(x[0]));
                them(k, gon != null ? gon[1] : vi.Trim());
            }
            foreach (string s in tenKhong ?? new List<string>())
            {
                Match k = Regex.Match(s, @"@(-?[\d.]+),(-?[\d.]+)$"); // chữ tên có thể chứa @: lấy toạ độ ở cuối
                them(k, s.Substring(0, k.Index) + ": chưa có vùng");
            }
            return kq;
        }

        /// Mỗi chỗ một vòng tròn và một MText: số giữa vòng, lý do dưới vòng (chèn dòng trống đẩy xuống khi đè chữ, vòng của dấu khác).
        static void VeDauSoat(Database db, Transaction tr, BlockTableRecord ms, List<KeyValuePair<Point2d, string>> dau, double m)
        {
            if (dau.Count == 0) return;
            ObjectId lop = DamBaoLayer(db, tr, LAYER_SOAT, 30), kieu = DamBaoKieuChu(db, tr);
            LayerTableRecord l = (LayerTableRecord)tr.GetObject(lop, OpenMode.ForWrite);
            l.IsPlottable = false;
            if (l.IsOff) l.IsOff = false; // layer đang ẩn thì dấu mới không ai thấy
            if (l.IsFrozen) l.IsFrozen = false;
            DangKyAppDam(db, tr, APP_SOAT);
            Action<Entity> ve = e =>
            {
                e.ColorIndex = 256; // ByLayer: bản vẽ đặt màu hiện hành đỏ thì dấu trùng màu vùng
                VeTam(tr, ms, e, lop);
                using (ResultBuffer rb = new ResultBuffer(new TypedValue((int)DxfCode.ExtendedDataRegAppName, APP_SOAT), new TypedValue((int)DxfCode.ExtendedDataAsciiString, "soat")))
                {
                    if (e is MText) foreach (string s in KhucChuSoat((MText)e)) rb.Add(new TypedValue((int)DxfCode.ExtendedDataAsciiString, s));
                    e.XData = rb;
                }
            };
            double r = SOAT_R_M / m, h = SOAT_CHU_M / m, dong = h * 5 / 3, rong = 3 / m;
            List<double[]> ban = dau.Select(x => new[] { x.Key.X - r, x.Key.Y - r, x.Key.X + r, x.Key.Y + r }).ToList();
            for (int i = 0; i < dau.Count; i++)
            {
                Point2d c = dau[i].Key;
                double[] dai = dau[i].Value.Split('\n').Select(x => x.Length * 0.75 * h).ToArray(); // ước bề rộng chữ Arial
                double w = Math.Min(rong, dai.Max()) / 2, cao = dai.Sum(x => Math.Ceiling(x / rong)) * dong;
                Func<int, double[]> hop = n => { double tren = c.Y - 2 * dong - n * dong; return new[] { c.X - w, tren - cao, c.X + w, tren }; };
                int lui = 0;
                while (lui < 8 && ban.Any(b => b[0] < hop(lui)[2] && hop(lui)[0] < b[2] && b[1] < hop(lui)[3] && hop(lui)[1] < b[3])) lui++;
                ban.Add(hop(lui));
                ve(new Circle(new Point3d(c.X, c.Y, 0), Vector3d.ZAxis, r));
                MText t = new MText();
                t.TextStyleId = kieu;
                t.TextHeight = h;
                t.Attachment = AttachmentPoint.TopCenter;
                t.Location = new Point3d(c.X, c.Y + h, 0);
                t.Width = rong;
                t.Contents = "{\\H2x;" + (i + 1) + "}\\P\\P" + string.Concat(Enumerable.Repeat("\\P", lui)) + E(dau[i].Value);
                ve(t);
            }
        }

    }
}
