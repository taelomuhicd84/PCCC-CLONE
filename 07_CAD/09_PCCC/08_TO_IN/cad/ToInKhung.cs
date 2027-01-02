// Thao tác "to_in", phần vẽ tờ: khung tên dựng theo mẫu 02_004 (khổ A3, mm giấy, ô đổi được), bìa hồ sơ, bìa hệ, danh mục bản vẽ. Số đo: 07_CAD/01_TRI_THUC_VE/ve/to-in.md.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.ToIn;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TI_LOP = "PCCC_TO", TI_LOP_TEN = "PCCC_TO_TEN", TI_KHUNG = "TKPCCC_KHUNG_A3";
        const double TI_A3R = 420, TI_A3C = 297;
        static readonly double[] TI_O_VE = { 16, 9, 364, 288 }; // ô đặt hình trong khung máy dựng, mm trên A3
        const double TI_DAI_DUOI = 0.25;                         // dải dưới chừa cho tên hình, bảng, ghi chú

        /// Một chữ của khung tên: thẻ thuộc tính, tâm (hoặc mép trái) chữ của dòng đầu, cao, bề rộng ô, số dòng tối đa.
        class TI_O { public string The, Nhan; public double X, Y, Cao, Rong; public int Dong = 1; public bool Trai; }
        static readonly TI_O[] TI_CAC_O = {
            new TI_O { The = "CHUDAUTU", Nhan = "Chủ đầu tư", X = 388.8, Y = 257, Cao = 1.9, Rong = 39, Dong = 4 },
            new TI_O { The = "DONVI", Nhan = "Đơn vị thiết kế", X = 388.8, Y = 204.5, Cao = 1.9, Rong = 39, Dong = 3 },
            new TI_O { The = "GIAMDOC", Nhan = "Giám đốc", X = 388.8, Y = 139, Cao = 1.8, Rong = 39 },
            new TI_O { The = "CHUTRI", Nhan = "Chủ trì và thiết kế", X = 388.8, Y = 115.5, Cao = 1.8, Rong = 39 },
            new TI_O { The = "THEHIEN", Nhan = "Thể hiện", X = 388.8, Y = 93, Cao = 1.8, Rong = 39 },
            new TI_O { The = "DUAN", Nhan = "Tên dự án", X = 388.8, Y = 80, Cao = 1.9, Rong = 39, Dong = 4 },
            new TI_O { The = "DIACHI", Nhan = "Địa chỉ", X = 369.5, Y = 63.5, Cao = 1.8, Rong = 39, Dong = 3, Trai = true },
            new TI_O { The = "TENBV", Nhan = "Tên bản vẽ", X = 388.8, Y = 44.5, Cao = 1.9, Rong = 39, Dong = 3 },
            new TI_O { The = "TYLE", Nhan = "Tỉ lệ", X = 388.8, Y = 31, Cao = 1.8, Rong = 39 },
            new TI_O { The = "HANGMUC", Nhan = "Hạng mục", X = 388.8, Y = 20, Cao = 1.9, Rong = 39 },
            new TI_O { The = "SOHIEU", Nhan = "Kí hiệu bản vẽ", X = 378.4, Y = 10, Cao = 2.2, Rong = 19 },
            new TI_O { The = "NGAY", Nhan = "Ngày hoàn thành", X = 399.3, Y = 10, Cao = 1.8, Rong = 19 } };
        static readonly string[] TI_MUC_DICH = { "THÔNG TIN / FOR INFORMATION", "DỰ TOÁN / FOR ESTIMATE", "CHẤP THUẬN / FOR APPROVAL", "ĐẤU THẦU / FOR TENDER", "ĐIỀU CHỈNH / FOR RESUBMISSION" };
        /// Thẻ của khung người dùng tự đưa (thẻ bỏ dấu cách, gạch) ứng với ô nào; đếm trên 29 khung có thuộc tính.
        static readonly string[,] TI_THE_KHAC = { { "^(SOHIEU|SOBV|SOBANVE|KYHIEU|KIHIEU|KHBV)", "SOHIEU" }, { "^(TENBV|TENBANVE|BANVE)", "TENBV" }, { "^HANGMUC", "HANGMUC" }, { "^(TYLE|TILE|SCALE|TL$)", "TYLE" }, { "^(NGAY|DATE)", "NGAY" },
            { "^(DUAN|CONGTRINH|TENDUAN|TENCONGTRINH|TENCT)", "DUAN" }, { "^(DIACHI|DIADIEM)", "DIACHI" }, { "^(CHUDAUTU|CDT)", "CHUDAUTU" }, { "^(DONVI|TUVAN)", "DONVI" }, { "^GIAMDOC", "GIAMDOC" }, { "^CHUTRI", "CHUTRI" }, { "^THEHIEN", "THEHIEN" } };

        /// Khung của một lượt: khối, cỡ tờ và ô vẽ (mm giấy của khổ đang dùng), hệ số đưa đơn vị khối về mm giấy.
        class TI_Khung { public ObjectId Khoi; public double Rong, Cao, K = 1, Kho = 1; public double[] O; public bool MayDung; public Point3d Goc = Point3d.Origin; }

        static Polyline TI_Net(ObjectId lop, bool kin, double day, params double[] p)
        {
            Polyline l = new Polyline();
            for (int i = 0; i + 1 < p.Length; i += 2) l.AddVertexAt(i / 2, new Point2d(p[i], p[i + 1]), 0, day, day);
            l.Closed = kin; l.LayerId = lop; l.ColorIndex = 256;
            return l;
        }
        static Polyline TI_Hop(ObjectId lop, double x0, double y0, double x1, double y1, double day = 0) { return TI_Net(lop, true, day, x0, y0, x1, y0, x1, y1, x0, y1); }

        /// Chữ một dòng; rong > 0 thì ép hẹp cho lọt (bề rộng đo trên chữ thật).
        static DBText TI_Chu(Database db, Transaction tr, ObjectId lop, string s, double x, double y, double cao, bool trai, double rong)
        {
            DBText t = new DBText { TextStyleId = DamBaoKieuChu(db, tr), Height = cao, TextString = s, LayerId = lop, Position = new Point3d(x, y, 0), ColorIndex = 256 };
            if (!trai) { t.Justify = AttachmentPoint.MiddleCenter; t.AlignmentPoint = new Point3d(x, y, 0); }
            t.AdjustAlignment(db);
            double w = TI_RongChu(t); if (rong > 0 && w > rong) { t.WidthFactor = Math.Max(0.6, rong / w); t.AdjustAlignment(db); }
            return t;
        }
        static double TI_RongChu(DBText t) { Extents3d? x = t.TextString.Trim() == "" ? null : HopBao(t); return x.HasValue ? x.Value.MaxPoint.X - x.Value.MinPoint.X : 0; }

        /// Khối khung tên A3, vẽ đúng mm giấy; bản vẽ đã có khối cùng tên (người dùng đã sửa, dán logo) thì dùng nguyên.
        static ObjectId TI_DungKhung(Database db, Transaction tr)
        {
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            if (bt.Has(TI_KHUNG)) return bt[TI_KHUNG];
            ObjectId lop = ((LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead))["0"], kieu = DamBaoKieuChu(db, tr);
            bt.UpgradeOpen();
            BlockTableRecord b = new BlockTableRecord { Name = TI_KHUNG };
            ObjectId id = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
            Action<Entity> them = e => { b.AppendEntity(e); tr.AddNewlyCreatedDBObject(e, true); };
            Action<double, double, double, double> ke = (x0, y0, x1, y1) => them(TI_Net(lop, false, 0, x0, y0, x1, y1));
            Action<string, double, double, double, bool> chu = (s, x, yc, cao, trai) => them(TI_Chu(db, tr, lop, s, x, yc, cao, trai, trai ? 36 : 40));
            them(TI_Hop(lop, 0, 0, TI_A3R, TI_A3C)); them(TI_Hop(lop, 13.7, 7, 411, 290.5, 0.35)); ke(367, 7, 367, 290.5);
            double[] y = { 290, 270, 216.5, 135, 89.5, 54, 28.5, 17, 7.5 }; // mép các ô từ trên xuống: 20, 53, 81, 45, 35, 25, 11, 9 mm, hở 0,5
            for (int i = 0; i + 1 < y.Length; i++) them(TI_Hop(lop, 368, y[i + 1] + (i + 2 < y.Length ? 0.5 : 0), 410, y[i]));
            chu("MỤC ĐÍCH PHÁT HÀNH / ISSUED FOR", 389, 287.5, 1.8, false); ke(368, 285, 410, 285);
            for (int i = 0; i < 5; i++)
            {
                double yd = 285 - 2.9 * (i + 1); if (i < 4) ke(368, yd, 410, yd);
                them(TI_Hop(lop, 369.6, yd + 0.7, 371.1, yd + 2.2)); chu(TI_MUC_DICH[i], 373.5, yd + 0.55, 1.8, true);
            }
            ke(372.7, 285, 372.7, 270.5);
            chu("CHỦ ĐẦU TƯ", 389, 265.5, 2.3, false); ke(368, 261, 410, 261); ke(368, 240, 410, 240);
            chu("ĐƠN VỊ TƯ VẤN THIẾT KẾ", 389, 212.3, 2.1, false); ke(368, 208.5, 410, 208.5); ke(368, 172, 410, 172); chu("GIÁM ĐỐC", 389, 169, 1.8, false);
            chu("CHỦ TRÌ & THIẾT KẾ:", 369.5, 130.5, 1.8, true); ke(368, 112, 410, 112); chu("THỂ HIỆN:", 369.5, 108, 1.8, true);
            chu("TÊN DỰ ÁN", 369.5, 85.5, 1.9, true); chu("TÊN BẢN VẼ", 369.5, 50, 1.9, true); chu("HẠNG MỤC", 369.5, 24.5, 1.9, true);
            ke(389, 7.5, 389, 17); chu("KÍ HIỆU.BV", 378.4, 14.6, 1.8, false); them(TI_Chu(db, tr, lop, "NGÀY HOÀN THÀNH", 399.4, 14.6, 1.8, false, 19));
            Action<string, string, double, double, double, bool> the = (ten, nhan, x, yc, cao, trai) =>
            {
                AttributeDefinition a = new AttributeDefinition { Tag = ten, Prompt = nhan, TextString = "", TextStyleId = kieu, Height = cao, LayerId = lop, Position = new Point3d(x, yc, 0), ColorIndex = 256 };
                if (!trai) { a.Justify = AttachmentPoint.MiddleCenter; a.AlignmentPoint = new Point3d(x, yc, 0); }
                a.AdjustAlignment(db); them(a);
            };
            for (int i = 0; i < 5; i++) the("MUCDICH" + (i + 1), TI_MUC_DICH[i] + " (X = chọn)", 370.35, 285 - 2.9 * (i + 1) + 1.45, 1.3, false);
            foreach (TI_O o in TI_CAC_O) for (int i = 0; i < o.Dong; i++) the(i == 0 ? o.The : o.The + "_" + (i + 1), o.Nhan + (i == 0 ? "" : ", dòng " + (i + 1)), o.X, o.Y - i * 1.75 * o.Cao, o.Cao, o.Trai);
            return id;
        }

        /// Khung theo ô "khung" (tên khối của người dùng có sẵn trong bản vẽ; kèm "o_ve" [x0,y0,x1,y1] theo đơn vị của khối) hoặc khung máy dựng; khổ "kho": A3, A2, A1.
        static TI_Khung TI_ChonKhung(GoiSpec g, string ten, string kho, double[] oVe)
        {
            int c = Array.IndexOf(new[] { "A3", "A2", "A1" }, (kho ?? "A3").Trim().ToUpperInvariant()); if (c < 0) throw new System.Exception("\"kho\" là \"A3\", \"A2\" hoặc \"A1\"");
            TI_Khung k = new TI_Khung { Kho = Math.Pow(2, c / 2.0) }; k.Rong = TI_A3R * k.Kho; k.Cao = TI_A3C * k.Kho;
            BlockTable bt = (BlockTable)g.Tr.GetObject(g.Db.BlockTableId, OpenMode.ForRead);
            if (string.IsNullOrEmpty(ten) || ten == TI_KHUNG) { k.MayDung = true; k.K = k.Kho; k.O = TI_O_VE.Select(v => v * k.Kho).ToArray(); k.Khoi = TI_DungKhung(g.Db, g.Tr); return k; }
            if (!bt.Has(ten)) throw new System.Exception("khung: bản vẽ không có khối \"" + ten + "\"");
            k.Khoi = bt[ten]; Extents3d? h = null;
            foreach (ObjectId id in (BlockTableRecord)g.Tr.GetObject(k.Khoi, OpenMode.ForRead))
            {
                Entity e = g.Tr.GetObject(id, OpenMode.ForRead) as Entity; Extents3d? x = e == null || e is AttributeDefinition ? null : HopBao(e);
                if (x.HasValue) { Extents3d y = x.Value; if (h.HasValue) y.AddExtents(h.Value); h = y; }
            }
            if (!h.HasValue || h.Value.MaxPoint.X - h.Value.MinPoint.X <= 0) throw new System.Exception("khung: khối \"" + ten + "\" trống");
            double x0 = h.Value.MinPoint.X, y0 = h.Value.MinPoint.Y, w = h.Value.MaxPoint.X - x0, cao = h.Value.MaxPoint.Y - y0; k.K = k.Rong / w; k.Cao = cao * k.K; k.Goc = new Point3d(x0, y0, 0);
            k.O = oVe != null ? new[] { (oVe[0] - x0) * k.K, (oVe[1] - y0) * k.K, (oVe[2] - x0) * k.K, (oVe[3] - y0) * k.K } : new[] { 0.04 * k.Rong, 0.03 * k.Cao, 0.845 * k.Rong, 0.97 * k.Cao };
            return k;
        }

        static string TI_TheChuan(string the)
        {
            string s = Regex.Replace((the ?? "").ToUpperInvariant(), "[^A-Z0-9]", "");
            for (int i = 0; i < TI_THE_KHAC.GetLength(0); i++) if (Regex.IsMatch(s, TI_THE_KHAC[i, 0])) return TI_THE_KHAC[i, 1];
            return s;
        }

        /// Chèn khung tại góc dưới trái p (u = số đơn vị bản vẽ của 1 mm giấy), điền thẻ theo dl; tràn ô thì ghi vào bao.
        static BlockReference TI_ChenKhung(GoiSpec g, TI_Khung k, Point3d p, double u, Dictionary<string, string> dl, ObjectId lop, string to, List<string> bao)
        {
            double s = k.K * u; BlockReference br = new BlockReference(new Point3d(p.X - k.Goc.X * s, p.Y - k.Goc.Y * s, 0), k.Khoi) { ScaleFactors = new Scale3d(s), LayerId = lop };
            Them(g, br);
            Dictionary<string, string> the = new Dictionary<string, string>(dl); Dictionary<string, double> hep = new Dictionary<string, double>(), ha = new Dictionary<string, double>();
            if (k.MayDung)
                foreach (TI_O o in TI_CAC_O)
                {
                    string v; if (!dl.TryGetValue(o.The, out v) || v == "") continue;
                    double ep; bool tran; List<string> d = LoiTo.Ngat(v, o.Rong, o.Cao, o.Dong, out ep, out tran);
                    if (tran) bao.Add("Tờ " + to + ": ô " + o.Nhan + " dài quá khung (\"" + v + "\"): rút ngắn.");
                    for (int i = 0; i < d.Count; i++) { string ten = i == 0 ? o.The : o.The + "_" + (i + 1); the[ten] = d[i]; hep[ten] = ep; ha[ten] = o.The == "TENBV" ? (o.Dong - d.Count) * 0.875 * o.Cao * s : 0; }
                }
            foreach (ObjectId id in (BlockTableRecord)g.Tr.GetObject(k.Khoi, OpenMode.ForRead))
            {
                AttributeDefinition ad = id.ObjectClass.DxfName == "ATTDEF" ? g.Tr.GetObject(id, OpenMode.ForRead) as AttributeDefinition : null;
                if (ad == null || ad.Constant) continue;
                AttributeReference ar = new AttributeReference(); ar.SetAttributeFromBlock(ad, br.BlockTransform);
                string ten = k.MayDung ? ad.Tag : TI_TheChuan(ad.Tag), v; double ep;
                ar.TextString = the.TryGetValue(ten, out v) && (k.MayDung || v != "") ? v : k.MayDung ? "" : ad.TextString;
                if (hep.TryGetValue(ten, out ep)) ar.WidthFactor = ep;
                br.AttributeCollection.AppendAttribute(ar); g.Tr.AddNewlyCreatedDBObject(ar, true);
                if (ar.TextString != "") ar.AdjustAlignment(g.Db);
                double dy; if (ha.TryGetValue(ten, out dy) && dy > 0) ar.TransformBy(Matrix3d.Displacement(new Vector3d(0, -dy, 0)));
                TI_O o = k.MayDung ? TI_CAC_O.FirstOrDefault(x => ten == x.The || ten.StartsWith(x.The + "_")) : null; // đo lại trên chữ thật: ước bề rộng có thể thiếu
                double w = o == null ? 0 : TI_RongChu(ar); if (o != null && w > o.Rong * s * 1.01) { ar.WidthFactor = Math.Max(0.6, ar.WidthFactor * o.Rong * s / w); ar.AdjustAlignment(g.Db); }
            }
            return br;
        }

        /// Giá trị khung tên của tờ cũ, để lần gọi lại khỏi khai "cong_trinh".
        static Dictionary<string, string> TI_DocKhung(Transaction tr, BlockReference br)
        {
            SortedDictionary<string, string> d = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (ObjectId id in br.AttributeCollection)
            {
                AttributeReference a = tr.GetObject(id, OpenMode.ForRead) as AttributeReference; if (a == null || a.TextString.Trim() == "") continue;
                string t = Regex.Replace(a.Tag, @"_\d$", ""); t = Regex.IsMatch(t, @"^MUCDICH\d$") ? t : TI_TheChuan(t); d[t] = (d.ContainsKey(t) ? d[t] + " " : "") + a.TextString.Trim();
            }
            return new Dictionary<string, string>(d);
        }

        /// Bìa hồ sơ (không cột khung tên), theo % chiều cao tờ như mục 4 của bài học. u: đơn vị bản vẽ của 1 mm giấy A3 (đã nhân khổ).
        static List<Entity> TI_Bia(GoiSpec g, Point3d p, double u, string hoSo, string hangMuc, Dictionary<string, string> dl, ObjectId lop, ObjectId lopTen)
        {
            List<Entity> kq = new List<Entity>(); Func<string, string> lay = k => { string v; return dl.TryGetValue(k, out v) ? v.ToUpper(CultureInfo.GetCultureInfo("vi-VN")) : ""; };
            Action<Entity> them = e => { Them(g, e); kq.Add(e); };
            Func<string, double, double, double, double, ObjectId, double> dong = (s, phanTram, cao, xc, rong, l) =>
            {
                double ep; bool tran; double y = TI_A3C * (1 - phanTram / 100); // trả % của dòng kế
                foreach (string d in LoiTo.Ngat(s, rong, cao, 3, out ep, out tran)) { them(TI_Chu(g.Db, g.Tr, l, d, p.X + xc * u, p.Y + y * u, cao * u, false, rong * u)); y -= 1.9 * cao; }
                return 100 * (1 - y / TI_A3C);
            };
            them(TI_Hop(lop, p.X, p.Y, p.X + TI_A3R * u, p.Y + TI_A3C * u)); them(TI_Hop(lop, p.X + 13.7 * u, p.Y + 7 * u, p.X + 411 * u, p.Y + 290.5 * u, 0.7 * u)); them(TI_Hop(lop, p.X + 16 * u, p.Y + 9.3 * u, p.X + 408.7 * u, p.Y + 288.2 * u));
            double g0 = 212.35; // giữa hai mép trong
            dong("CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM", 9, 5, g0, 380, lop); dong("Độc lập - Tự do - Hạnh phúc", 12.5, 4.5, g0, 380, lop); them(TI_Net(lop, false, 0, p.X + (g0 - 38) * u, p.Y + TI_A3C * 0.855 * u, p.X + (g0 + 38) * u, p.Y + TI_A3C * 0.855 * u));
            dong(hoSo, 26, 10, g0, 370, lopTen);
            double yd = 41;
            foreach (string[] x in new[] { new[] { "CÔNG TRÌNH", lay("DUAN") }, new[] { "HẠNG MỤC", hangMuc }, new[] { "ĐỊA ĐIỂM", lay("DIACHI") }, new[] { "CHỦ ĐẦU TƯ", lay("CHUDAUTU") } })
                if (x[1] != "") yd = Math.Max(yd + 5.5, dong(x[0] + ": " + x[1], yd, 5, g0, 350, lop) + 1.5);
            dong("CHỦ ĐẦU TƯ", 70, 4.5, 115, 150, lop); dong("ĐƠN VỊ TƯ VẤN THIẾT KẾ", 70, 4.5, 310, 150, lop);
            dong(lay("CHUDAUTU"), 73.5, 3.5, 115, 150, lop); dong(lay("DONVI"), 73.5, 3.5, 310, 150, lop); dong(lay("GIAMDOC"), 89, 3.5, 310, 150, lop);
            dong(lay("NGAY"), 94, 4, g0, 200, lop);
            return kq;
        }

        static List<Entity> TI_BiaHe(GoiSpec g, Point3d p, double u, HeTo he, ObjectId lop, ObjectId lopTen)
        {
            List<Entity> kq = new List<Entity> { TI_Hop(lop, p.X, p.Y, p.X + TI_A3R * u, p.Y + TI_A3C * u), TI_Hop(lop, p.X + 13.7 * u, p.Y + 7 * u, p.X + 411 * u, p.Y + 290.5 * u, 0.7 * u),
                TI_Chu(g.Db, g.Tr, lopTen, "HẠNG MỤC: " + he.Ten, p.X + 212.35 * u, p.Y + TI_A3C * 0.49 * u, 10.5 * u, false, 370 * u) };
            foreach (Entity e in kq) Them(g, e);
            return kq;
        }

        /// Danh mục bản vẽ: hàng nhóm theo hệ; hơn DM_HANG hàng thì sang bảng bên cạnh. hang: {stt, số hiệu, tên, tỉ lệ} hoặc {số La Mã, tên hệ}.
        const int TI_DM_HANG = 42;
        static List<Entity> TI_DanhMuc(GoiSpec g, Point3d p, double u, List<string[]> hang, ObjectId lop, ObjectId lopTen, List<string> bao)
        {
            List<Entity> kq = new List<Entity>(); Action<Entity> them = e => { Them(g, e); kq.Add(e); };
            them(TI_Hop(lop, p.X, p.Y, p.X + TI_A3R * u, p.Y + TI_A3C * u)); them(TI_Hop(lop, p.X + 13.7 * u, p.Y + 7 * u, p.X + 411 * u, p.Y + 290.5 * u, 0.35 * u));
            them(TI_Chu(g.Db, g.Tr, lopTen, "DANH MỤC BẢN VẼ", p.X + 212.35 * u, p.Y + 278 * u, 6 * u, false, 0));
            int soBang = (hang.Count + TI_DM_HANG - 1) / TI_DM_HANG; double[] cot = soBang < 2 ? new double[] { 14, 34, 180, 24 } : soBang == 2 ? new double[] { 11, 24, 134, 18 } : new double[] { 8, 20, 82, 14 };
            double rong = cot.Sum(), buoc = soBang < 2 ? 0 : (394 - soBang * rong) / (soBang - 1) + rong, x0 = 212.35 - (rong + buoc * (soBang - 1)) / 2, cao = soBang < 3 ? 2.2 : 1.9, dongCao = hang.Count <= 24 ? 8 : 5.8;
            if (soBang > 3) bao.Add("Danh mục " + hang.Count + " hàng, dài quá một tờ: tách bớt hệ.");
            for (int b = 0; b < Math.Min(3, soBang); b++)
            {
                List<string[]> h = hang.Skip(b * TI_DM_HANG).Take(TI_DM_HANG).ToList(); h.Insert(0, new[] { "STT", "SỐ HIỆU", "TÊN BẢN VẼ", "TỈ LỆ" });
                double xb = x0 + b * buoc, y = 268; List<double> nhom = new List<double>();
                foreach (string[] o in h)
                {
                    them(TI_Net(lop, false, 0, p.X + xb * u, p.Y + y * u, p.X + (xb + rong) * u, p.Y + y * u));
                    double x = xb; bool dau = o == h[0];
                    for (int c = 0; c < o.Length; c++)
                    {
                        double w = o.Length == 2 && c == 1 ? rong - cot[0] : cot[c]; bool trai = !dau && (c == 2 || o.Length == 2 && c == 1);
                        them(TI_Chu(g.Db, g.Tr, o.Length == 2 ? lopTen : lop, o[c], p.X + (trai ? x + 1.5 : x + w / 2) * u, p.Y + (y - dongCao / 2 - (trai ? cao / 2 : 0)) * u, cao * u, trai, (w - 2) * u));
                        x += w;
                        if (o.Length == 4 || c == 0) { if (c < o.Length - 1) them(TI_Net(lop, false, 0, p.X + x * u, p.Y + y * u, p.X + x * u, p.Y + (y - dongCao) * u)); }
                    }
                    y -= dongCao;
                }
                them(TI_Hop(lop, p.X + xb * u, p.Y + y * u, p.X + (xb + rong) * u, p.Y + 268 * u));
            }
            return kq;
        }
    }
}
