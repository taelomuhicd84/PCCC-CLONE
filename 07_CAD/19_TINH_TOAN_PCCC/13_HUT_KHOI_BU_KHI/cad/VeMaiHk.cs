// Quạt hút khói gắn mái trên mặt bằng: chọn phòng theo ô HK_KIEU, vẽ quạt, vòng phạm vi, nhãn, tủ, cáp, kích thước. Phép tính thuần ở QuatMaiHk.cs; TT_HkCaLuot gọi. C# 5.
// Mọi hình mang dấu XData "hkmai" = tên hệ (không mang "sodo", để bóc khối lượng đếm quạt, tủ theo mã, cáp theo layer). Quạt còn mang ten, q, h, tang để sơ đồ nguyên lý đọc lại.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.TangAp;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_HK_TEN_MAI = "SEF ", TT_HK_LOP_VONG = "PCCC_TT_HK_VONG", TT_HK_MA_MAI = "QUAT_MAI";
        const double TT_HK_MAI_QUAT = 0.008, TT_HK_MAI_LAN = 0.0008;    // m trên giấy: cạnh ký hiệu quạt, khoảng cách hai cáp song song
        static readonly Regex TT_HK_TREN_MAI = new Regex(@"NOC[ _-]?GIO|MANG[ _-]?(NUOC|THU|XOI)|GUTTER|VENTILATOR");
        static readonly Regex TT_HK_KY_HIEU_CUA = new Regex(@"^D[A-Z]{0,2}[ .-]?\d{1,2}[A-Z]?$");
        static readonly string[] TT_HK_LAY_GIO = { "QUAT_BU_KHI", "QUAT_TANG_AP", "LOUVER" };

        class TT_MaiHk { public VungTd Vung; public string Ten = ""; public double Q; public List<QuatMai> Quat = new List<QuatMai>(); }

        /// Phòng nào gắn quạt mái và chỗ từng quạt. Chọn Tự chọn mà không rải được thì trả về đi ống; chọn Mái mà không rải được thì báo, không vẽ.
        static List<TT_MaiHk> TT_HkXetMai(Database db, List<VungTd> chia, List<ThamSo> ct, List<TT_TangHk> khung, TT_NenHk nen, double[] h, Dictionary<string, string> ghiDe, List<TomTatHe> he, List<string> luuY, double m)
        {
            List<TT_MaiHk> kq = new List<TT_MaiHk>();
            List<double[]> ne = null, lay = null; int tren = -1;
            HashSet<string> daNhac = new HashSet<string>();
            foreach (VungTd v in chia.Where(x => x.Bat))
            {
                if (tren < 0) tren = TT_HkTangTren(db, ct, khung);
                string cau; bool la = QuatMaiHk.LaMai(v, ct, tren, out cau);
                if (cau != "" && daNhac.Add(Regex.Replace(cau, @" K\d+:", ":"))) luuY.Add(Regex.Replace(cau, @" K\d+:", ":"));
                if (!la) continue;
                if (ne == null) TT_HkVatMai(db, h, m, out ne, out lay);
                List<ThamSo> ts = ThamSoHk.TaoMacDinh(); TT_HkApGhiDe(ts, ghiDe);
                KqHk k = new KqHk { Ts = ts }; k.Vung.Add(v.V); LuuLuongHk.Tinh(k);
                string loi = k.Loi.Count > 0 ? k.Loi[0] : double.IsNaN(v.V.Q) ? "chưa tính được lưu lượng" : "";
                List<double[]> d = loi != "" ? new List<double[]>() : QuatMaiHk.Rai(v.V, v.V.Q, nen.Cot, ne, lay, out loi);
                if (loi != "")
                {
                    double[] t = TrinhBayHk.ChoTrongVung(v.V)[0]; string cho = " ở " + ToaDoGon(new Point2d(t[0] / m + h[0], t[1] / m + h[1]));
                    if (Hk.Chon(ct, "HK_KIEU") == QuatMaiHk.MAI) he.Add(TT_HkHong(TT_HK_TEN_MAI + v.Ten, 1, TT_HK_CHUA_LAM, "chưa đặt được quạt mái cho " + v.Ten + cho + ": " + loi + ". Chọn Ống ở ô Kiểu hút khói, hoặc tự đặt"));
                    else luuY.Add(v.Ten + cho + ": không gắn quạt mái được (" + loi + "), máy đi ống.");
                    continue;
                }
                double hq = Hk.Tam(ts, "HK_H") ? QuatMaiHk.H_MAI : Hk.So(ts, "HK_H"), q = QuatMaiHk.QMotQuat(v.V.Q, d.Count);
                TT_MaiHk n = new TT_MaiHk { Vung = v, Q = v.V.Q };
                foreach (double[] p in d) n.Quat.Add(new QuatMai { X = p[0], Y = p[1], Q = q, H = hq });
                kq.Add(n);
            }
            if (kq.Count == 0) return kq;
            bool nhieuTang = kq.Select(x => x.Vung.Tang).Distinct().Count() > 1;
            foreach (IGrouping<string, TT_MaiHk> n in kq.GroupBy(x => "SEF" + (nhieuTang ? "-T" + x.Vung.Tang : "") + (x.Vung.Khoi > 0 ? "-K" + x.Vung.Khoi : "")))
            {
                int so = 0, phong = 0;
                foreach (TT_MaiHk x in n)
                {
                    x.Ten = n.Count() == 1 ? n.Key : n.Key + "-P" + (++phong);
                    foreach (QuatMai q in x.Quat) q.Ten = n.Key + "-" + (++so).ToString("00");
                }
            }
            if (Hk.Chon(ct, "HK_KIEU") == QuatMaiHk.TU_CHON) luuY.Add("Máy chọn quạt gắn mái cho kho, xưởng ở tầng trên cùng (đề xuất theo mẫu 07_107): muốn đi ống thì chọn Ống ở ô Kiểu hút khói.");
            luuY.Add("Quạt mái: mỗi quạt tới " + SoVn.Viet(QuatMaiHk.Dt(), 0) + " m² (QCVN 06, D.7), vòng bán kính " + SoVn.Viet(QuatMaiHk.BanKinh(), 2) + " m phủ kín vùng. Mức " + SoVn.Viet(QuatMaiHk.Q_MAX, 0) + " m³/h một quạt, " + SoVn.Viet(QuatMaiHk.H_MAI, 0)
                + " Pa, chịu nhiệt ghi trên nhãn là đề xuất theo hồ sơ mẫu, không phải quy chuẩn: đối chiếu nhiệt độ khí tính toán và hạng của phòng (D.9 a), xà gồ, tải trọng mái.");
            luuY.Add(ne.Count > 0 ? "Quạt mái đã tránh " + ne.Count + " vật đọc được trên mái (nóc gió, máng nước)." : "Bản vẽ không có layer nóc gió, máng nước nên quạt mái chỉ né trục cột: đối chiếu mặt bằng mái trước khi chốt chỗ.");
            luuY.Add(lay.Count > 0 ? "Quạt mái đã cách " + lay.Count + " chỗ lấy gió đọc được từ 5 m (QCVN 06, D.9 d, D.13 c)." : "Chưa thấy miệng lấy gió nào trên bản vẽ: khi thêm phải cách miệng thải của quạt mái từ 5 m (QCVN 06, D.9 d, D.13 c).");
            if (nen.Cot.Count == 0) luuY.Add("Không đọc được cột: quạt mái chia đều theo phòng, tự dời vào giữa ô kèo.");
            if (ghiDe.ContainsKey("HK_Q")) luuY.Add("Ô Lưu lượng quạt gõ đè không dùng cho quạt mái: lưu lượng mỗi quạt lấy theo từng vùng.");
            return kq;
        }

        /// Số tầng nhà khi đã chắc: người dùng gõ; chọn Mái thì chỉ tính tầng có trong cửa sổ; còn lại theo tên mặt bằng khi bản vẽ có cả mặt bằng mái. 0 = chưa biết.
        static int TT_HkTangTren(Database db, List<ThamSo> ct, List<TT_TangHk> khung)
        {
            if (!Hk.Tam(ct, "HK_TANG")) return (int)Hk.So(ct, "HK_TANG");
            List<int> noi = khung.Where(t => t.Ten != "" && t.Ten != "MAI" && !t.KhongSo).Select(t => Math.Max(t.So, t.Cuoi)).Where(s => s > 0).ToList();
            bool mai = khung.Exists(t => t.Ten == "MAI");
            if (Hk.Chon(ct, "HK_KIEU") == QuatMaiHk.MAI) return noi.Count > 1 || mai && noi.Count > 0 ? noi.Max() : 0;
            List<TenMatBang> ten = DocTenMatBang(db);
            List<double> so = ten.Select(t => t.So).Where(s => s > 0 && s < 1000).ToList();
            if (!mai && !ten.Exists(t => t.So >= 1000)) return 0;
            return so.Count == 0 ? 1 : Math.Max((int)Math.Ceiling(so.Max()), noi.DefaultIfEmpty(1).Max());
        }

        /// ne: hộp nóc gió, máng nước, đã nới nửa cạnh quạt; lay: quạt, cửa lấy gió có mã. m cục bộ của lượt.
        static void TT_HkVatMai(Database db, double[] h, double m, out List<double[]> ne, out List<double[]> lay)
        {
            ne = new List<double[]>(); lay = new List<double[]>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity; BlockReference br = e as BlockReference;
                    if (e == null || e is DBText || e is MText || e is Dimension) continue;
                    string ten = br == null || br is Table ? "" : TenBlock(br, tr), ma = ten;
                    if (br != null) foreach (ObjectId a in br.AttributeCollection) { AttributeReference r = tr.GetObject(a, OpenMode.ForRead) as AttributeReference; if (r != null && r.Tag.ToUpperInvariant() == TAG_MA) ma = r.TextString; }
                    bool gio = TT_HK_LAY_GIO.Contains(ma);
                    if (!gio && !TT_HK_TREN_MAI.IsMatch(BoDau(e.Layer + " " + ten).ToUpperInvariant())) continue;
                    Extents3d x; try { x = e.GeometricExtents; } catch (System.Exception) { continue; }
                    if (!TT_HkTrong(h, new Point2d((x.MinPoint.X + x.MaxPoint.X) / 2, (x.MinPoint.Y + x.MaxPoint.Y) / 2))) continue;
                    if (gio) { lay.Add(new double[] { (br.Position.X - h[0]) * m, (br.Position.Y - h[1]) * m }); continue; }
                    double rong = (x.MaxPoint.X - x.MinPoint.X) * m, cao = (x.MaxPoint.Y - x.MinPoint.Y) * m;
                    if (Math.Min(rong, cao) > 12) continue;             // khung bao cả mái, không phải một dải
                    ne.Add(new double[] { (x.MinPoint.X - h[0]) * m - 1, (x.MinPoint.Y - h[1]) * m - 1, (x.MaxPoint.X - h[0]) * m + 1, (x.MaxPoint.Y - h[1]) * m + 1 });
                }
                tr.Commit();
            }
        }

        /// Hệ đi ống cũ có hình nằm trong phòng nay gắn quạt mái.
        static bool TT_HkTrongMai(Database db, string ten, List<TT_MaiHk> mai, double[] g, double m)
        {
            if (mai.Count == 0) return false;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                List<double[]> hop = TT_HkHopBao(tr, TT_HkTim(db, tr, ten, (e, xd) => TT_HkXd(xd, "hk") == "mieng"));
                tr.Commit();
                return hop.Exists(b => mai.Exists(n => DungTuyenHk.TrongDaGiac(n.Vung.V.Bien, (b[0] + b[2]) / 2 * m - g[0], (b[1] + b[3]) / 2 * m - g[1])));
            }
        }

        static double TT_HkMaiNua() { return Math.Max(1.2, TT_HK_MAI_QUAT * TT_HkCaoChu() / 0.0025) / 2; }

        static void TT_HkMaiThem(Database db, Transaction tr, Entity e, string lop, string he) { TT_HkThem(db, tr, e, lop, new Dictionary<string, string> { { "hkmai", he } }); }

        /// Xoá hình quạt mái của lượt trước trong cửa sổ rồi vẽ lại. conTangHong: có mặt bằng chưa xét được thì giữ hình cũ nằm ngoài các vùng vừa xét.
        static void TT_HkVeMai(Database db, List<TT_MaiHk> mai, List<VungTd> vung, Dictionary<int, string> tenTang, TT_NenHk nen, double[] h, double[] g, Dictionary<string, string> ghiDe, bool conTangHong, List<TomTatHe> he, List<string> luuY, double m)
        {
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead);
                foreach (ObjectId id in ms)
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (e == null || !TT_DocXData(e).ContainsKey("hkmai")) continue;
                    Point2d p = TT_HkMaiCho(e);
                    if (!TT_HkTrong(h, p) || conTangHong && !vung.Exists(v => DungTuyenHk.TrongDaGiac(v.V.Bien, p.X * m - g[0], p.Y * m - g[1]))) continue;
                    ((Entity)tr.GetObject(id, OpenMode.ForWrite, false, true)).Erase();
                }
                if (mai.Count == 0) { tr.Commit(); return; }

                PhienHutKhoi.DatVung(PhienHutKhoi.BanVe, mai.ConvertAll(x => x.Vung.V), g); // đặt gốc cục bộ cho TT_HkRa
                PhienHutKhoi.Ts = ThamSoHk.TaoMacDinh(); TT_HkApGhiDe(PhienHutKhoi.Ts, ghiDe);
                FileDanhMuc dm = DocDanhMuc(); DamBaoThuVien(dm); BtNapDuLieu();
                TT_HkLop(db, tr);
                TT_DamBaoLayerSoDo(db, tr, TT_HK_LOP_VONG, 8, LineWeight.LineWeight013, "Continuous");
                int tu = 0;
                int[] cum = CumPhong(mai.ConvertAll(x => x.Vung.V.Bien.ConvertAll(p => new Point2d(p[0], p[1]))), 1);
                foreach (IGrouping<string, int> c in Enumerable.Range(0, mai.Count).GroupBy(i => mai[i].Vung.Tang + "|" + cum[i])) TT_HkVeCumMai(db, tr, dm, c.Select(i => mai[i]).ToList(), tenTang, nen, ref tu, luuY, m);
                double eta = Hk.So(PhienHutKhoi.Ts, "HK_ETA");
                foreach (TT_MaiHk x in mai)
                    he.Add(new TomTatHe { Ten = x.Ten, SoVung = 1, SoMieng = x.Quat.Count, SoQuat = x.Quat.Count, QQuat = x.Quat[0].Q, Q = x.Quat.Sum(q => q.Q), H = x.Quat[0].H, Kw = x.Quat.Sum(q => q.Q * q.H) / 3.6e6 / eta, Co = "quạt mái, không ống",
                        KetLuan = x.Quat.Count + " quạt mái x " + SoVn.Viet(x.Quat[0].Q, 0) + " m³/h", CanhBao = new List<string> { x.Vung.Ten + ": cần " + SoVn.Viet(x.Q, 0) + " m³/h, " + SoVn.Viet(x.Vung.V.A, 0) + " m²." } });
                luuY.Add("Quạt mái: " + mai.Sum(x => x.Quat.Count) + " quạt, tổng " + SoVn.Viet(mai.Sum(x => x.Quat.Sum(q => q.Q)), 0) + " m³/h, " + tu + " tủ; mỗi quạt một cáp chống cháy riêng về tủ, không có van MFD." + (mai.Exists(x => x.Vung.Khoi > 0) ? " Vùng khói chia giả định nên mọi quạt của phòng chạy cùng lúc (D.7): nguồn điện tính cho tất cả." : ""));
                PhienHutKhoi.Vung.Clear(); PhienHutKhoi.HeVung = "";
                tr.Commit();
            }
        }

        /// Chỗ của một hình quạt mái, để biết nó thuộc cửa sổ nào.
        static Point2d TT_HkMaiCho(Entity e)
        {
            Circle c = e as Circle; Arc a = e as Arc; BlockReference b = e as BlockReference; Polyline p = e as Polyline;
            if (c != null || a != null || b != null) { Point3d q = c != null ? c.Center : a != null ? a.Center : b.Position; return new Point2d(q.X, q.Y); }
            if (p != null) return p.GetPoint2dAt(0);
            RotatedDimension k = e as RotatedDimension; MText t = e as MText;   // kích thước vừa vẽ trong cùng lượt chưa có hộp bao
            if (k != null || t != null) { Point3d q = k != null ? k.XLine1Point : t.Location; return new Point2d(q.X, q.Y); }
            Extents3d x = e.GeometricExtents; return new Point2d((x.MinPoint.X + x.MaxPoint.X) / 2, (x.MinPoint.Y + x.MaxPoint.Y) / 2);
        }

        /// Hộp {x0, y0, x1, y1} (m cục bộ) của quạt, tủ, khung nhãn, từng đoạn cáp quạt mái đã vẽ trong cửa sổ.
        static List<double[]> TT_HkHopMai(Database db, Transaction tr, double[] h, double m)
        {
            List<double[]> kq = new List<double[]>();
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity; Polyline p = e as Polyline;
                if (p == null && !(e is BlockReference) || !TT_DocXData(e).ContainsKey("hkmai") || !TT_HkTrong(h, TT_HkMaiCho(e))) continue;
                List<Extents3d> ds = new List<Extents3d>();
                if (p == null || p.Closed) ds.Add(e.GeometricExtents); else for (int i = 0; i + 1 < p.NumberOfVertices; i++) { Extents3d x = new Extents3d(p.GetPoint3dAt(i), p.GetPoint3dAt(i)); x.AddPoint(p.GetPoint3dAt(i + 1)); ds.Add(x); }
                foreach (Extents3d x in ds) kq.Add(new double[] { x.MinPoint.X * m - PhienHutKhoi.Goc[0], x.MinPoint.Y * m - PhienHutKhoi.Goc[1], x.MaxPoint.X * m - PhienHutKhoi.Goc[0], x.MaxPoint.Y * m - PhienHutKhoi.Goc[1] });
            }
            return kq;
        }

        /// Một cụm phòng liền nhau: quạt, vòng, nhãn, kích thước; cứ tới MAX_TU quạt một tủ.
        static void TT_HkVeCumMai(Database db, Transaction tr, FileDanhMuc dm, List<TT_MaiHk> ds, Dictionary<int, string> tenTang, TT_NenHk nen, ref int soTu, List<string> luuY, double m)
        {
            double cao = 0.8 * TT_HkCaoChu(), nua = TT_HkMaiNua(), r = QuatMaiHk.BanKinh(), lan = Math.Max(0.1, TT_HK_MAI_LAN * TT_HkCaoChu() / 0.0025);
            List<double[]> bien = ds[0].Vung.V.Bien; double g = VungKhoiHk.Phuong(bien);
            List<QuatMai> quat = ds.SelectMany(x => x.Quat).ToList();
            List<double[]> moi = ds.SelectMany(x => x.Vung.V.Bien).ToList();
            double[] trucX = QuatMaiHk.Truc(moi, nen.Cot, g, 0), trucY = QuatMaiHk.Truc(moi, nen.Cot, g, 1);
            Func<double, double, double[]> vaoNha = (x, y) => VungKhoiHk.Quay(new double[] { x, y }, -g);
            Func<double, double, Point3d> ra = (x, y) => { double[] p = VungKhoiHk.Quay(new double[] { x, y }, g); return TT_HkRa(p[0], p[1], m); }; // hệ trục nhà ⇒ WCS
            List<double[]> tam = quat.ConvertAll(q => vaoNha(q.X, q.Y)), khungQuat = tam.ConvertAll(p => new double[] { p[0] - nua, p[1] - nua, p[0] + nua, p[1] + nua });
            List<double[]> cua = new List<double[]>(nen.Cua);           // cửa cuốn, cửa lùa không đọc ra nét thì theo ký hiệu D1, DC2
            List<double[]> chu = TT_HkChuCo(tr, SymbolUtilityServices.GetBlockModelSpaceId(db), Matrix3d.Identity, 0, new double[] { moi.Min(p => p[0]), moi.Min(p => p[1]), moi.Max(p => p[0]), moi.Max(p => p[1]) }, g, m, cua);
            ObjectId kieu = DamBaoKieuChu(db, tr);
            List<double[]> nhaMoi = moi.ConvertAll(p => vaoNha(p[0], p[1])), vach = new List<double[]>();   // dải tường bốn phía: nhãn không nằm vắt qua
            double tx0 = nhaMoi.Min(p => p[0]), ty0 = nhaMoi.Min(p => p[1]), tx1 = nhaMoi.Max(p => p[0]), ty1 = nhaMoi.Max(p => p[1]);
            foreach (double x in new double[] { tx0, tx1 }) vach.Add(new double[] { x - 0.3, ty0, x + 0.3, ty1 });
            foreach (double y in new double[] { ty0, ty1 }) vach.Add(new double[] { tx0, y - 0.3, tx1, y + 0.3 });

            // nhãn
            string nhiet = ((string)BtTri("gio_chiu_nhiet")).Replace("/2 GIỜ", "/2H");
            Func<QuatMai, string[]> dong = q => new string[] { q.Ten, SoVn.Viet(q.Q, 0) + " m³/h", SoVn.Viet(q.H, 0) + " Pa", nhiet };
            List<double[]> nhan = new List<double[]>();
            for (int i = 0; i < quat.Count; i++)
            {
                string[] d = dong(quat[i]);
                double rong = d.Max(s => HinhPhang.RongChu(s, cao)) + cao, daiCao = (1.5 * d.Length + 0.5) * cao;
                double[] b = quat[i].Nhan = QuatMaiHk.ChoNhan(tam[i][0], tam[i][1], nua, rong, daiCao, khungQuat.Concat(nhan).Concat(chu).Concat(vach).ToList(), tam, r, trucX, trucY);
                nhan.Add(b);
            }

            // tủ, cáp
            List<List<Point2d>> phong = ds.ConvertAll(x => x.Vung.V.Bien.ConvertAll(p => { Point3d q = TT_HkRa(p[0], p[1], m); return new Point2d(q.X, q.Y); }));
            List<QuatMai> xep = ds.OrderBy(x => x.Vung.V.Bien.Average(p => p[0] * Math.Cos(g) + p[1] * Math.Sin(g))).SelectMany(x => x.Quat).ToList();
            int tuCan = (int)Math.Ceiling(quat.Count / (double)QuatMaiHk.MAX_TU);
            List<double[]> tuong = ds.SelectMany(x => x.Vung.TuongNgoai).ToList(), net = new List<double[]>();
            LuoiDay luoi = Math.Abs(g) < 0.002 ? TaoLuoiDay(phong, quat.ConvertAll(q => { Point3d p = TT_HkRa(q.X, q.Y, m); return new Point2d(p.X, p.Y); }), m) : null;
            string lopCap = CaiDat.TenLop("CAP_QUAT");
            List<KeyValuePair<TuMai, List<QuatMai>>> cacTu = new List<KeyValuePair<TuMai, List<QuatMai>>>();
            foreach (List<QuatMai> n in TT_HkChiaTu(ds, xep, tuCan))
            {
                double rong = Math.Max(0.005 * TT_HkCaoChu() / 0.0025, (n.Count + 1) * lan), sau = rong * 0.8;
                List<double[]> hopQ = khungQuat.Concat(nhan).ToList();
                TuMai t = null;
                foreach (List<double[]> o in new List<double[]>[] { hopQ.Concat(chu).ToList(), hopQ }) // không chen được giữa chữ có sẵn thì chỉ né quạt, nhãn
                    if (t == null) t = QuatMaiHk.DiDay(n, nua, g, o, ds.ConvertAll(x => x.Vung.V.Bien), tuong, cua, trucX, trucY, lan, rong, sau);
                if (t == null)
                {
                    luuY.Add("Chưa đặt được tủ điều khiển và cáp cho " + n.Count + " quạt " + n[0].Ten + " tới " + n[n.Count - 1].Ten + " quanh " + ToaDoGon(new Point2d(TT_HkRa(n[0].X, n[0].Y, m).X, TT_HkRa(n[0].X, n[0].Y, m).Y)) + ": không mảng tường ngoài đặc nào đủ rộng " + SoVn.Viet(rong, 1) + " m mà bó cáp không đụng quạt, nhãn. Tự đặt tủ rồi đi cáp bằng PCCC_DAY_BC hoặc thao tác ong mã CAP_QUAT.");
                    continue;
                }
                soTu++;
                cacTu.Add(new KeyValuePair<TuMai, List<QuatMai>>(t, n));
                for (int i = 0; i < n.Count; i++)
                {
                    List<Point2d> day = t.Day[i].ConvertAll(p => { Point3d q = TT_HkRa(p[0], p[1], m); return new Point2d(q.X, q.Y); });
                    List<ObjectId> veDay = new List<ObjectId>(); int xeo = 0;
                    if (Math.Abs(g) < 0.002) VeChuoiDay(db, tr, (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForWrite), day, k => lopCap, null, 0, ref xeo, luoi, veDay);
                    else { Polyline pl = TaoPline(day.ConvertAll(p => new Point3d(p.X, p.Y, 0)), false, DamBaoLopDay(db, tr, lopCap)); TT_HkMaiThem(db, tr, pl, lopCap, n[i].Ten); } // nhà xoay: VeChuoiDay chỉ gãy góc theo X, Y
                    foreach (ObjectId id in veDay) TT_GhiXData(db, tr, (Entity)tr.GetObject(id, OpenMode.ForWrite), new Dictionary<string, string> { { "hkmai", n[i].Ten } });
                    List<double[]> dn = t.Day[i].ConvertAll(p => vaoNha(p[0], p[1]));
                    for (int k = 0; k + 1 < dn.Count; k++) net.Add(new double[] { Math.Min(dn[k][0], dn[k + 1][0]), Math.Min(dn[k][1], dn[k + 1][1]), Math.Max(dn[k][0], dn[k + 1][0]), Math.Max(dn[k][1], dn[k + 1][1]) });
                }
            }

            // quạt, vòng, khung nhãn
            VatTu vt = TimMa(dm, TT_HK_MA_MAI);
            if (vt == null) throw new System.Exception("danh mục vật tư thiếu mã " + TT_HK_MA_MAI);
            List<double[]> cat = khungQuat.Concat(nhan).ToList();
            foreach (TT_MaiHk x in ds)
                foreach (QuatMai q in x.Quat)
                {
                    int i = quat.IndexOf(q); Point3d p = TT_HkRa(q.X, q.Y, m); string tt;
                    ObjectId id = ChenThietBi(db, tr, vt, p, 2 * nua / m / 320, g); // hình mẫu QUAT_MAI rộng 320
                    TT_GhiXData(db, tr, (Entity)tr.GetObject(id, OpenMode.ForWrite), new Dictionary<string, string> { { "hkmai", x.Ten }, { "ten", q.Ten }, { "q", SoVn.Inv(q.Q, 0) }, { "pa", SoVn.Inv(q.H, 0) }, { "tang", tenTang.TryGetValue(x.Vung.Tang, out tt) ? tt : "" } });
                    List<double[]> khuc = QuatMaiHk.Khuc(tam[i][0], tam[i][1], r, cat);
                    if (khuc.Count == 0) TT_HkMaiThem(db, tr, new Circle(p, Vector3d.ZAxis, r / m), TT_HK_LOP_VONG, x.Ten);
                    else foreach (double[] k in khuc) TT_HkMaiThem(db, tr, new Arc(p, r / m, k[0] + g, k[1] + g), TT_HK_LOP_VONG, x.Ten);
                    TT_HkVeNhanMai(db, tr, q.Nhan, dong(q), cao, g, ra, kieu, x.Ten, m);
                    double[] b = q.Nhan; double nx = Math.Max(b[0], Math.Min(tam[i][0], b[2])), ny = Math.Max(b[1], Math.Min(tam[i][1], b[3])), xa = DungTuyenHk.Cach(nx, ny, tam[i][0], tam[i][1]);
                    if (xa > 2.2 * nua) TT_HkMaiThem(db, tr, new Line(ra(tam[i][0] + (nx - tam[i][0]) * nua / xa, tam[i][1] + (ny - tam[i][1]) * nua / xa), ra(nx, ny)), Hk.LOP_NHAN, x.Ten);
                }

            // tủ và nhãn tủ
            int stt = soTu - cacTu.Count;
            foreach (KeyValuePair<TuMai, List<QuatMai>> c in cacTu)
            {
                TuMai t = c.Key; string ten = "TĐ-SEF-" + (++stt).ToString("00"); double sau = t.Rong * 0.8;
                double cx = t.X - Math.Sin(t.Goc) * sau / 2, cy = t.Y + Math.Cos(t.Goc) * sau / 2, goc = Math.IEEERemainder(t.Goc, Math.PI); // chữ không lộn ngược
                ObjectId id = ChenThietBi(db, tr, TimMa(dm, "TU_QUAT"), TT_HkRa(cx, cy, m), t.Rong / m / 500, goc);
                TT_GhiXData(db, tr, (Entity)tr.GetObject(id, OpenMode.ForWrite), new Dictionary<string, string> { { "hkmai", ten } });
                string[] d = { ten, "TỦ ĐIỀU KHIỂN", "QUẠT HÚT KHÓI", c.Value.Count + " cáp chống cháy" };
                double[] tn = vaoNha(cx, cy); double rong = d.Max(s => HinhPhang.RongChu(s, cao)) + cao;
                double[] b = QuatMaiHk.ChoNhan(tn[0], tn[1], t.Rong / 2, rong, (1.5 * d.Length + 0.5) * cao, khungQuat.Concat(nhan).Concat(chu).Concat(net).Concat(vach).ToList(), tam, r, trucX, trucY);
                TT_HkVeNhanMai(db, tr, b, d, cao, g, ra, kieu, ten, m);
                nhan.Add(b);
            }
            if (Math.Abs(g) < 0.002) TT_HkKtMai(db, tr, moi, tam, khungQuat.Concat(nhan).Concat(chu).Concat(cacTu.ConvertAll(c => { double[] p = vaoNha(c.Key.X, c.Key.Y); return new double[] { p[0] - c.Key.Rong, p[1] - c.Key.Rong, p[0] + c.Key.Rong, p[1] + c.Key.Rong }; })).ToList(), ds[0].Ten, m);
            else luuY.Add("Nhà xoay " + SoVn.Viet(g * 180 / Math.PI, 1) + "°: máy chưa ghi kích thước quạt mái.");
        }

        /// Chia quạt cho các tủ theo từng vùng khói liền nhau dọc nhà; một vùng không bị chia cho hai tủ khi vẫn đủ chỗ.
        static List<List<QuatMai>> TT_HkChiaTu(List<TT_MaiHk> ds, List<QuatMai> xep, int tuCan)
        {
            List<List<QuatMai>> kq = new List<List<QuatMai>>();
            double deu = xep.Count / (double)tuCan;
            foreach (List<QuatMai> n in ds.OrderBy(x => x.Quat.Min(q => xep.IndexOf(q))).Select(x => x.Quat))
                if (kq.Count == 0 || kq[kq.Count - 1].Count + n.Count > QuatMaiHk.MAX_TU || kq[kq.Count - 1].Count >= deu - 0.5) kq.Add(new List<QuatMai>(n)); else kq[kq.Count - 1].AddRange(n);
            return kq.SelectMany(n => Enumerable.Range(0, (n.Count + QuatMaiHk.MAX_TU - 1) / QuatMaiHk.MAX_TU).Select(i => n.Skip(i * QuatMaiHk.MAX_TU).Take(QuatMaiHk.MAX_TU).ToList())).ToList();
        }

        static void TT_HkVeNhanMai(Database db, Transaction tr, double[] b, string[] dong, double cao, double g, Func<double, double, Point3d> ra, ObjectId kieu, string he, double m)
        {
            Polyline kh = TaoPline(new List<Point3d> { ra(b[0], b[1]), ra(b[2], b[1]), ra(b[2], b[3]), ra(b[0], b[3]) }, true, db.LayerZero);
            TT_HkMaiThem(db, tr, kh, Hk.LOP_NHAN, he);
            for (int i = 0; i < dong.Length; i++)
            {
                Point3d p = ra((b[0] + b[2]) / 2, b[3] - (1 + 1.5 * i) * cao);
                TT_HkMaiThem(db, tr, TT_Chu(p.X, p.Y, dong[i], cao / m, g, Hk.LOP_NHAN, kieu, TextHorizontalMode.TextCenter, TextVerticalMode.TextVerticalMid), Hk.LOP_NHAN, he);
            }
        }

        /// Khung chữ, block nhỏ có sẵn trong phòng và 12 m quanh phòng, trong hệ trục của nhà; cả chữ nằm trong block mặt bằng. cua: chỗ có ký hiệu cửa {x, y, nửa rộng}, m cục bộ.
        static List<double[]> TT_HkChuCo(Transaction tr, ObjectId khoi, Matrix3d tf, int sau, double[] k, double g, double m, List<double[]> cua)
        {
            List<double[]> kq = new List<double[]>();
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(khoi, OpenMode.ForRead))
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity; BlockReference br = e as BlockReference;
                Dimension kt = e as Dimension;
                if (!(e is DBText || e is MText || kt != null || br != null && !(e is Table)) || e is AttributeDefinition) continue;
                Extents3d x; try { if (kt != null) { double r = kt.Dimtxt * Math.Max(1e-6, kt.Dimscale > 0 ? kt.Dimscale : 1); x = new Extents3d(kt.TextPosition - new Vector3d(2 * r, 2 * r, 0), kt.TextPosition + new Vector3d(2 * r, 2 * r, 0)); } else x = e.GeometricExtents; x.TransformBy(tf); } catch (System.Exception) { continue; }
                double[] b = { x.MinPoint.X * m - PhienHutKhoi.Goc[0], x.MinPoint.Y * m - PhienHutKhoi.Goc[1], x.MaxPoint.X * m - PhienHutKhoi.Goc[0], x.MaxPoint.Y * m - PhienHutKhoi.Goc[1] };
                if (b[2] < k[0] - 12 || b[0] > k[2] + 12 || b[3] < k[1] - 12 || b[1] > k[3] + 12) continue;
                string chu = e is DBText ? ((DBText)e).TextString : e is MText ? ((MText)e).Text : "";
                if (br != null)
                {
                    foreach (ObjectId a in br.AttributeCollection) { AttributeReference r = tr.GetObject(a, OpenMode.ForRead) as AttributeReference; if (r != null && TT_HK_KY_HIEU_CUA.IsMatch(BoDau(r.TextString).Trim().ToUpperInvariant())) chu = r.TextString; }
                    if (Math.Max(b[2] - b[0], b[3] - b[1]) > 8)         // cả mặt bằng, lưới trục: xem bên trong
                    {
                        if (sau < 4) kq.AddRange(TT_HkChuCo(tr, br.BlockTableRecord, tf * br.BlockTransform, sau + 1, k, g, m, cua));
                        continue;
                    }
                }
                if (TT_HK_KY_HIEU_CUA.IsMatch(BoDau(chu).Trim().ToUpperInvariant())) cua.Add(new double[] { (b[0] + b[2]) / 2, (b[1] + b[3]) / 2, 2.5 });
                List<double[]> q = new List<double[]> { new double[] { b[0], b[1] }, new double[] { b[2], b[1] }, new double[] { b[2], b[3] }, new double[] { b[0], b[3] } }.ConvertAll(p => VungKhoiHk.Quay(p, -g));
                kq.Add(new double[] { q.Min(p => p[0]), q.Min(p => p[1]), q.Max(p => p[0]), q.Max(p => p[1]) });
            }
            return kq;
        }

        /// Một chuỗi kích thước ngang, một chuỗi đứng: tường, tim các quạt, tường; đặt trong nhà gần tường, ở chỗ ít đè hop (chữ, quạt, nhãn, tủ) nhất.
        static void TT_HkKtMai(Database db, Transaction tr, List<double[]> bien, List<double[]> tam, List<double[]> hop, string he, double m)
        {
            double tl = TT_HkCaoChu() / 0.0025, cach = 0.004 * tl;
            ObjectId kieu = DamBaoKieuKt(db, tr), lop = DamBaoLayer(db, tr, CaiDat.DimLop(), 8);
            for (int d = 0; d < 2; d++)
            {
                int k = d; double lo = bien.Min(p => p[k]), hi = bien.Max(p => p[k]), duoi = bien.Min(p => p[1 - k]), tren = bien.Max(p => p[1 - k]);
                List<double> moc = new List<double> { lo };
                foreach (double x in tam.Select(p => p[k]).OrderBy(x => x)) if (x - moc[moc.Count - 1] > 0.5) moc.Add(x);
                moc.Add(hi);
                double y = new double[] { 1, 1.5, 2, 3, 4 }.SelectMany(t => new double[] { tren - t * cach, duoi + t * cach }).OrderBy(v => hop.Where(b => b[1 - k] < v + 0.6 * cach && b[3 - k] > v - 0.2 * cach && b[2 + k] > lo && b[k] < hi)
                    .Sum(b => Enumerable.Range(1, moc.Count - 1).Any(i => b[k] < (moc[i - 1] + moc[i]) / 2 + cach && b[2 + k] > (moc[i - 1] + moc[i]) / 2 - cach) ? 5 : 1)).First();   // đè chữ số nặng hơn đường kích thước đi ngang
                foreach (RotatedDimension x in ChuoiKt(moc.ConvertAll(a => k == 0 ? TT_HkRa(a, y, m) : TT_HkRa(y, a, m)), k == 0, k == 0 ? TT_HkRa(lo, y, m) : TT_HkRa(y, lo, m), kieu))
                {
                    x.SetDatabaseDefaults(db); x.DimensionStyle = kieu; x.Dimtix = true; x.Dimscale = 0.8 * TT_HkCaoChu() / m / 2.5; x.LayerId = lop;
                    BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForWrite);
                    ms.AppendEntity(x); tr.AddNewlyCreatedDBObject(x, true);
                    TT_GhiXData(db, tr, x, new Dictionary<string, string> { { "hkmai", he } });
                }
            }
        }

        /// Quạt mái đã vẽ trên bản vẽ, mỗi hệ một phần tử "quat" của so_do he:"gio".
        static List<Dictionary<string, object>> TT_HkMaiSoDo(Database db, Transaction tr)
        {
            List<Dictionary<string, string>> quat = new List<Dictionary<string, string>>();
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead))
            {
                BlockReference b = tr.GetObject(id, OpenMode.ForRead) as BlockReference; if (b == null) continue;
                Dictionary<string, string> xd = TT_DocXData(b); if (xd.ContainsKey("hkmai") && xd.ContainsKey("q")) quat.Add(xd);
            }
            return quat.GroupBy(x => x["hkmai"]).OrderBy(n => n.Key, StringComparer.Ordinal).Select(n =>
            {
                bool sot; string t = TangTa.TrongTen("HK-" + TT_HkXd(n.First(), "tang"), out sot);
                Dictionary<string, object> d = new Dictionary<string, object> { { "loai", "mai" }, { "ten", n.Key }, { "sl", n.Count() }, { "q", double.Parse(n.First()["q"], System.Globalization.CultureInfo.InvariantCulture) }, { "pa", double.Parse(n.First()["pa"], System.Globalization.CultureInfo.InvariantCulture) } };
                if (t != "") d["tang"] = new List<object> { t };
                return d;
            }).ToList();
        }
    }
}
