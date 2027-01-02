// Phép tính 13 hút khói — ghi bản vẽ: dấu XData, xoá theo dấu, tuyến + miệng + quạt máy đề xuất, phần phụ (ranh vùng, nhãn, số nút, vòng lỗi, bảng). C# 5.
// Ống, phụ kiện, van bằng block: VeKhoiHk.cs. Khoá hk = hình học người dùng được kéo sửa (không xoá khi vẽ lại); hkphu = phần phụ, xoá và vẽ lại mỗi lần.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;

namespace TKPCCC
{
    public partial class Lenh
    {
        const double TT_HK_R_QUAT = 0.3, TT_HK_R_LOI = 0.5; // m, quy ước: nửa cạnh quạt lúc chưa có cỡ ống, vòng khoanh lỗi
        /// Chỗ bảng lúc tuyến có lỗi (bảng tạm không vẽ), để sửa xong bảng về đúng chỗ. Khoá: dấu bản vẽ + tên hệ.
        static readonly Dictionary<string, Point3d> ttHkChoBang = new Dictionary<string, Point3d>();
        static string TT_HkKhoaBang(string ten) { return PhienHutKhoi.DauBanVe + "|" + ten; }

        /// khoa = "hk" hoặc "hkphu"; giaTri: loại hình ("tuyen"...) hoặc tên hệ.
        static Dictionary<string, string> TT_HkDau(string khoa, string giaTri)
        {
            Dictionary<string, string> d = new Dictionary<string, string>();
            d["sodo"] = "hutkhoi"; d[khoa] = giaTri;
            if (khoa == "hk") { d["hkten"] = PhienHutKhoi.TenHe(); d["may"] = "1"; }
            return d;
        }

        /// Đối tượng ModelSpace có dấu hk hoặc hkphu của hệ ten thoả dk.
        static List<ObjectId> TT_HkTim(Database db, Transaction tr, string ten, Func<Entity, Dictionary<string, string>, bool> dk)
        {
            List<ObjectId> ds = new List<ObjectId>();
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null) continue;
                Dictionary<string, string> xd = TT_DocXData(e);
                if ((TT_HkXd(xd, "hkten") == ten || TT_HkXd(xd, "hkphu") == ten) && dk(e, xd)) ds.Add(id);
            }
            return ds;
        }

        static int TT_HkXoa(Transaction tr, List<ObjectId> ds)
        {
            foreach (ObjectId id in ds) tr.GetObject(id, OpenMode.ForWrite, false, true).Erase(); // true: cả khi layer bị khoá
            return ds.Count;
        }

        /// Gỡ dấu của hệ khỏi đối tượng, giữ hình và mọi khoá khác.
        static void TT_HkGoDau(Database db, Transaction tr, ObjectId id)
        {
            Entity e = (Entity)tr.GetObject(id, OpenMode.ForWrite, false, true);
            Dictionary<string, string> xd = TT_DocXData(e);
            foreach (string k in new string[] { "sodo", "hk", "hkten", "may" }) xd.Remove(k);
            TT_GhiXData(db, tr, e, xd);
        }

        /// Xoá phần phụ của hệ. caVung = false: chừa ranh, tên vùng; giuTay: chừa nhãn cỡ, ống HK_ONG người dùng đã sửa. gocBang = góc trên trái của bảng cao nhất trước khi xoá.
        static int TT_HkXoaPhu(Database db, Transaction tr, string ten, bool caVung, bool giuTay, out Point3d? gocBang)
        {
            Point3d? g = null; double m = HeSoMet(db);
            List<ObjectId> ds = TT_HkTim(db, tr, ten, delegate(Entity e, Dictionary<string, string> xd)
            {
                if (!xd.ContainsKey("hkphu") || (!caVung && xd.ContainsKey("vung"))) return false;
                int r, c; bool docDuoc;
                if (giuTay && (TT_HkNhanTay(e, xd, out r, out c, out docDuoc) || TT_HkOngTay(e, xd, m) != null)) return false;
                Table t = e as Table;
                if (t != null && (g == null || t.Position.Y > g.Value.Y)) g = t.Position;
                return true;
            });
            Point3d cu;
            if (g == null && ttHkChoBang.TryGetValue(TT_HkKhoaBang(ten), out cu)) g = cu;
            gocBang = g;
            return TT_HkXoa(tr, ds);
        }

        static void TT_HkThem(Database db, Transaction tr, Entity e, string lop, Dictionary<string, string> dau)
        {
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForWrite);
            TT_ByLayer(e, lop);
            ms.AppendEntity(e);
            tr.AddNewlyCreatedDBObject(e, true);
            DBText t = e as DBText;
            if (t != null) try { t.AdjustAlignment(db); } catch (System.Exception) { }
            TT_GhiXData(db, tr, e, dau);
        }

        static void TT_HkLop(Database db, Transaction tr)
        {
            foreach (ObjectId id in new ObjectId[] { TT_DamBaoLayerSoDo(db, tr, Hk.LOP_TUYEN, 30, LineWeight.LineWeight018, "CENTER"), TT_DamBaoLayerSoDo(db, tr, Hk.LOP_VUNG, 2, LineWeight.ByLineWeightDefault, "Continuous"), TT_DamBaoLayerSoDo(db, tr, Hk.LOP_SOAT, 8, LineWeight.ByLineWeightDefault, "Continuous") })
                ((LayerTableRecord)tr.GetObject(id, OpenMode.ForWrite)).IsPlottable = false;
            TT_DamBaoLayerSoDo(db, tr, Hk.LOP_MIENG, 4, LineWeight.LineWeight035, "Continuous");
            TT_DamBaoLayerSoDo(db, tr, Hk.LOP_NHAN, 7, LineWeight.ByLineWeightDefault, "Continuous");
            TT_DamBaoLayerSoDo(db, tr, Hk.LOP_ONG, 6, LineWeight.LineWeight035, "Continuous");
            TT_DamBaoLayerSoDo(db, tr, Hk.LOP_VAN, 1, LineWeight.LineWeight035, "Continuous");
        }

        /// Điểm cục bộ (m) ⇒ WCS, đơn vị bản vẽ.
        static Point3d TT_HkRa(double x, double y, double m) { return new Point3d((x + PhienHutKhoi.Goc[0]) / m, (y + PhienHutKhoi.Goc[1]) / m, 0); }

        /// Thay quạt của hệ. p: WCS, đơn vị bản vẽ. kieu: "Truc dung" hoặc "Quat" (quạt đặt ở tường ngoài). Cỡ, hướng theo ống xả đặt lại ở TT_HkVeKhoi. Không có block mẫu ⇒ vòng tròn.
        static void TT_HkVeQuat(Database db, Transaction tr, Point3d p, double m, string kieu = "Truc dung")
        {
            TT_HkXoa(tr, TT_HkTim(db, tr, PhienHutKhoi.TenHe(), delegate(Entity e, Dictionary<string, string> xd) { return TT_HkXd(xd, "hk") == "quat"; }));
            TT_HkLop(db, tr);
            KhoiHk k = new KhoiHk();
            k.VaiTro = "HK_QUAT"; k.So["Rong"] = k.So["Cao"] = 2000 * TT_HK_R_QUAT; k.Chon["Kieu"] = kieu;
            p = new Point3d(p.X, p.Y, 0);
            if (TT_HkChen(db, tr, k, p, Hk.LOP_MIENG, TT_HkDau("hk", "quat")) == null)
                TT_HkThem(db, tr, new Circle(p, Vector3d.ZAxis, TT_HK_R_QUAT / m), Hk.LOP_MIENG, TT_HkDau("hk", "quat"));
        }

        /// Ghi hai đầu mảng tường ngoài (cục bộ, m; null = không rõ) vào quạt của hệ, theo WCS: lệnh sau đo lại được chỗ trống hai bên khi quạt đã kéo dọc tường.
        static void TT_HkGhiTuong(Database db, Transaction tr, double[] mang)
        {
            foreach (ObjectId id in TT_HkTim(db, tr, PhienHutKhoi.TenHe(), delegate(Entity e, Dictionary<string, string> xd) { return TT_HkXd(xd, "hk") == "quat"; }))
            {
                Entity e = (Entity)tr.GetObject(id, OpenMode.ForWrite, false, true);
                Dictionary<string, string> xd = TT_DocXData(e);
                xd.Remove("tuong");
                if (mang != null) xd["tuong"] = string.Join(";", mang.Select((x, i) => SoVn.Inv(x + PhienHutKhoi.Goc[i % 2], 3)));
                TT_GhiXData(db, tr, e, xd);
            }
        }

        /// Bề rộng mảng tường tính đều hai bên quạt, mm; 0 = không rõ. Quạt đã kéo khỏi mảng đó thì nhắc.
        static double TT_HkDocTuong(Transaction tr, ObjectId quat, double m)
        {
            Entity e = (Entity)tr.GetObject(quat, OpenMode.ForRead);
            Dictionary<string, string> xd = TT_DocXData(e);
            double[] q = TT_HkTamKhoi(tr, e, xd, m), mang = new double[4];
            string[] c = TT_HkXd(xd, "tuong").Split(';');
            for (int i = 0; i < 4; i++) if (c.Length != 4 || !double.TryParse(c[i], NumberStyles.Float, CultureInfo.InvariantCulture, out mang[i])) return 0;
            double kq = ChonQuatHk.RongTuong(mang, q);
            if (kq == 0) TT_HkNhac("Quạt đã kéo khỏi mảng tường máy đo lúc chạy tự động: chỗ mới chưa kiểm cột, ô cửa, cửa sổ, bề rộng tường. Chạy lại Tự động từ vùng để máy kiểm.");
            return kq;
        }

        /// Vẽ tuyến máy đề xuất: tim ống, miệng HK_MIENG, cạnh rộng dọc theo ống (không có block mẫu ⇒ khung chữ nhật).
        static void TT_HkVeTuyen(Database db, Transaction tr, ThoHk tho, double m)
        {
            TT_HkLop(db, tr);
            foreach (List<double[]> o in tho.Ong)
            {
                List<Point3d> ps = new List<Point3d>();
                foreach (double[] p in o) ps.Add(TT_HkRa(p[0], p[1], m));
                if (ps.Count > 1) TT_HkThem(db, tr, TaoPline(ps, false, db.LayerZero), Hk.LOP_TUYEN, TT_HkDau("hk", "tuyen"));
            }
            foreach (MiengHk g in tho.Mieng)
            {
                Vector2d u = Vector2d.XAxis; double gan = double.MaxValue;
                Point2d t = new Point2d(g.X, g.Y);
                foreach (List<double[]> o in tho.Ong)
                    for (int i = 0; i + 1 < o.Count; i++)
                    {
                        Point2d a = new Point2d(o[i][0], o[i][1]), b = new Point2d(o[i + 1][0], o[i + 1][1]);
                        double c = CachDoan(new Point2d[] { a, b }, t);
                        if (c >= gan - 1e-9 || a.GetDistanceTo(b) < 1e-9) continue;
                        gan = c; u = (b - a).GetNormal();
                    }
                KhoiHk mk = new KhoiHk();
                mk.VaiTro = "HK_MIENG"; mk.Goc = u.Angle; mk.So["Rong"] = g.Rong; mk.So["Cao"] = g.Cao;
                Dictionary<string, string> dau = TT_HkDau("hk", "mieng");
                dau["co"] = Hk.VietCo(g.Rong, g.Cao);
                if (TT_HkChen(db, tr, mk, TT_HkRa(g.X, g.Y, m), Hk.LOP_MIENG, dau) != null) continue;
                Vector2d v = new Vector2d(-u.Y, u.X);
                List<Point3d> ps = new List<Point3d>();
                foreach (double[] k in new double[][] { new double[] { -1, -1 }, new double[] { 1, -1 }, new double[] { 1, 1 }, new double[] { -1, 1 } })
                {
                    Point2d q = t + u * (k[0] * g.Rong / 2000.0) + v * (k[1] * g.Cao / 2000.0);
                    ps.Add(TT_HkRa(q.X, q.Y, m));
                }
                TT_HkThem(db, tr, TaoPline(ps, true, db.LayerZero), Hk.LOP_MIENG, TT_HkDau("hk", "mieng"));
            }
        }

        static double TT_HkCaoChu() // m
        {
            ThamSo t = Hk.Tim(PhienHutKhoi.DamBaoThamSo(), "HK_TL");
            return 0.0025 * (t != null && t.NgoaiMien().Length == 0 && t.So() > 0 ? t.So() : 100);
        }

        /// Chỉ thay ranh và tên vùng, giữ nhãn cùng bảng đang có.
        static void TT_HkVeVung(Database db, Transaction tr, double m)
        {
            TT_HkXoa(tr, TT_HkTim(db, tr, PhienHutKhoi.TenHe(), delegate(Entity e, Dictionary<string, string> xd) { return xd.ContainsKey("vung"); }));
            TT_HkVeHinh(db, tr, TT_HkChiVung(), m);
        }

        static KqHk TT_HkChiVung()
        {
            KqHk kq = new KqHk();
            kq.Vung = PhienHutKhoi.Vung; kq.Ts = PhienHutKhoi.DamBaoThamSo();
            return kq;
        }

        /// Vẽ hình mặt bằng tại toạ độ thật, trừ tim ống, miệng, quạt (đã có trên bản vẽ). Trả {số nhãn cỡ, số vòng nút}.
        static int[] TT_HkVeHinh(Database db, Transaction tr, KqHk kq, double m)
        {
            TT_HkLop(db, tr);
            if (PhienHutKhoi.Goc == null) return new int[2];
            ObjectId kieu = DamBaoKieuChu(db, tr);
            string ten = PhienHutKhoi.TenHe();
            List<int[]> lap = new List<int[]>();
            HinhPhang h = TrinhBayHk.Hinh(kq, TT_HkCaoChu(), lap);
            int soNhan = kq.Tuyen == null ? 0 : kq.Tuyen.Nut.Count - 1, nut = 0;
            foreach (NetPhang n in h.Net)
            {
                if ((n.Lop != Hk.LOP_VUNG && n.Lop != Hk.LOP_NHAN && n.Lop != Hk.LOP_SOAT) || n.Dinh.Count < 2) continue;
                Dictionary<string, string> dau = TT_HkDau("hkphu", ten);
                if (n.Lop == Hk.LOP_VUNG)
                {
                    VungHk v = kq.Vung.Find(delegate(VungHk x) { return TT_HkCoDinh(x.Bien, n.Dinh[0]) || x.Lo.Exists(delegate(List<double[]> l) { return TT_HkCoDinh(l, n.Dinh[0]); }); });
                    dau["vung"] = v == null ? "" : v.Ten();
                }
                else if (n.Lop == Hk.LOP_SOAT && n.Dinh[0].Length > 2) nut++; // vòng số nút
                Polyline pl = new Polyline();
                for (int i = 0; i < n.Dinh.Count; i++)
                {
                    Point3d p = TT_HkRa(n.Dinh[i][0], n.Dinh[i][1], m);
                    pl.AddVertexAt(i, new Point2d(p.X, p.Y), n.Dinh[i].Length > 2 ? n.Dinh[i][2] : 0, 0, 0);
                }
                pl.Closed = n.Kin;
                TT_HkThem(db, tr, pl, n.Lop, dau);
            }
            for (int i = 0; i < h.Chu.Count; i++)
            {
                ChuPhang c = h.Chu[i];
                Dictionary<string, string> dau = TT_HkDau("hkphu", ten);
                if (i < lap.Count) // nhãn cỡ ống
                {
                    int doan = lap[i][0];
                    NutHk n = kq.Tuyen.Nut[doan], ch = kq.Tuyen.Nut[n.Cha];
                    dau["co"] = Hk.VietCo(n.Rong, n.Cao);
                    double dx = (n.X + ch.X) / 2 - c.U, dy = (n.Y + ch.Y) / 2 - c.V, cs = Math.Cos(c.Goc), sn = Math.Sin(c.Goc);
                    dau["tim"] = SoVn.Inv(dx * cs + dy * sn, 3) + ";" + SoVn.Inv(dy * cs - dx * sn, 3); // từ chữ tới giữa đoạn ống, theo hướng chữ, m: chữ nằm xa tim (tỉ lệ in nhỏ) vẫn biết của đoạn nào
                    double lech = Math.Atan2(ch.Y - n.Y, ch.X - n.X) - c.Goc;
                    if (Math.Abs(Math.Sin(lech)) > 0.035) dau["lech"] = SoVn.Inv(lech, 4); // nhãn dẫn ra ngoài nằm ngang, không theo ống: rad, từ chữ tới đoạn ống
                    dau["nut"] = doan.ToString(); dau["khuc"] = lap[i][1].ToString();
                    if (n.CoTay) dau["tay"] = "1";
                }
                else if (c.Lop == Hk.LOP_SOAT)
                {
                    VungHk v = kq.Vung.Find(delegate(VungHk x) { return x.Ten().Length > 0 && c.Chu.StartsWith(x.Ten(), StringComparison.Ordinal); });
                    if (v != null) dau["vung"] = v.Ten();
                }
                Point3d p = TT_HkRa(c.U, c.V, m);
                TT_HkThem(db, tr, TT_Chu(p.X, p.Y, c.Chu, c.Cao / m, c.Goc, Hk.LOP_NHAN, kieu, c.Can < 0 ? TextHorizontalMode.TextLeft : c.Can > 0 ? TextHorizontalMode.TextRight : TextHorizontalMode.TextCenter, TextVerticalMode.TextVerticalMid),
                    c.Lop, dau);
            }
            if (kq.Tuyen != null && kq.Dong != null)
                foreach (List<double[]> k in TrinhBayHk.ChuoiKt(kq, TT_HkCaoChu()))
                    for (int i = 0; i + 2 < k.Count; i++)
                    {
                        Point3d a = TT_HkRa(k[i][0], k[i][1], m), b = TT_HkRa(k[i + 1][0], k[i + 1][1], m), q = TT_HkRa(k[k.Count - 1][0], k[k.Count - 1][1], m);
                        AlignedDimension d = KtDocXuoi(new AlignedDimension(a, b, q, "", DamBaoKieuKt(db, tr)));
                        d.Dimscale = TT_HkCaoChu() / m / 2.5;
                        d.Dimlfac = 1000 * m;                           // bản vẽ mét: kiểu kích thước không có số lẻ, in mm như bản vẽ mm
                        TT_HkThem(db, tr, d, Hk.LOP_NHAN, TT_HkDau("hkphu", ten));
                        d.RecomputeDimensionBlock(true);                // chưa có khối thì không đo được khung: chữ đặt sau sẽ đè lên kích thước
                    }
            return new int[] { soNhan, nut };
        }

        static bool TT_HkCoDinh(List<double[]> d, double[] p) { return d.Exists(delegate(double[] q) { return Math.Abs(q[0] - p[0]) < 1e-6 && Math.Abs(q[1] - p[1]) < 1e-6; }); }

        /// Vẽ phần phụ (đã xoá bản cũ). Chưa ra bảng cột áp ⇒ chỉ ranh vùng và vòng lỗi, không có ống và phụ kiện. Trả {nhãn, vòng nút, bảng}.
        static int[] TT_HkVePhu(Database db, Transaction tr, KqHk kq, Point3d? gocBang)
        {
            double m = HeSoMet(db), cao = TT_HkCaoChu() / m;
            string ten = PhienHutKhoi.TenHe(), khoa = TT_HkKhoaBang(ten);
            bool du = kq.Dong != null && kq.Tuyen != null && kq.Tuyen.Loi.Count == 0;
            if (du) { TT_HkLop(db, tr); TT_HkVeKhoi(db, tr, kq, m); }   // trước nhãn: nhãn quạt ghi cả việc ống phải quay đứng
            int[] so = TT_HkVeHinh(db, tr, du ? kq : TT_HkChiVung(), m);
            int bang = 0;
            if (du)
            {
                ttHkChoBang.Remove(khoa);
                List<BangKq> ds = TrinhBayHk.Bang(kq, false);
                if (gocBang != null) bang = TT_VeCacBang(db, tr, ds.GetRange(0, Math.Min(2, ds.Count)), gocBang.Value, cao, "PCCC_TT_BANG", TT_HkDau("hkphu", ten));
            }
            else
            {
                if (gocBang != null) ttHkChoBang[khoa] = gocBang.Value;
                ObjectId kieu = DamBaoKieuChu(db, tr);
                for (int i = 0; kq.Tuyen != null && i < kq.Tuyen.Loi.Count; i++)
                {
                    LoiHk l = kq.Tuyen.Loi[i];
                    Point3d p = TT_HkRa(l.X, l.Y, m);
                    Circle c = new Circle(p, Vector3d.ZAxis, TT_HK_R_LOI / m);
                    TT_HkThem(db, tr, c, Hk.LOP_NHAN, TT_HkDau("hkphu", ten));
                    c.ColorIndex = 1;
                    DBText t = TT_Chu(p.X + (TT_HK_R_LOI + 0.1) / m, p.Y, "LỖI " + (i + 1) + ": " + l.Chu, cao, 0, Hk.LOP_NHAN, kieu, TextHorizontalMode.TextLeft, TextVerticalMode.TextVerticalMid);
                    TT_HkThem(db, tr, t, Hk.LOP_NHAN, TT_HkDau("hkphu", ten));
                    t.ColorIndex = 1;
                }
            }
            return new int[] { so[0], so[1], bang };
        }
    }
}
