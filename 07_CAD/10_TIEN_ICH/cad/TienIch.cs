// Tiện ích chỉnh sửa, kiểm tra nhanh (phân hệ Tiện ích của palette, ý lấy từ addin mẫu 14/11; danh sách việc 07_CAD/00_QUAN_LY_DU_AN/viec/viec_video_addin.md):
// PCCC_TRUNG (CKC) · PCCC_LOPCHUAN (CKL, APL) · PCCC_DANHSO (AN) · PCCC_XOAY (MR) · PCCC_TYLE (SCB) · PCCC_DOIBLOCK (SB) · PCCC_CANDIM (AD) · PCCC_DOIDN (DN).
// Thiết bị = block có mã vật tư (MaThietBi), như bóc khối lượng. Mỗi lệnh in một dòng "[TKPCCC] PCCC_X ..." để test/chay_thu.ps1 đọc.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace TKPCCC
{
    public partial class Lenh
    {
        [CommandMethod("PCCC_TRUNG")] public void LenhTrung() { Chay(KiemTrung); }
        [CommandMethod("PCCC_LOPCHUAN")] public void LenhLopChuan() { Chay(LopChuan); }
        [CommandMethod("PCCC_DANHSO")] public void LenhDanhSo() { Chay(DanhSo); }
        [CommandMethod("PCCC_XOAY")] public void LenhXoay() { Chay(delegate { DoiTungBlock(true); }); }
        [CommandMethod("PCCC_TYLE")] public void LenhTyLe() { Chay(delegate { DoiTungBlock(false); }); }
        [CommandMethod("PCCC_DOIBLOCK")] public void LenhDoiBlock() { Chay(DoiBlock); }
        [CommandMethod("PCCC_CANDIM")] public void LenhCanDim() { Chay(CanDim); }
        [CommandMethod("PCCC_DOIDN")] public void LenhDoiDn() { Chay(DoiDn); }
        [CommandMethod("PCCC_KT")] public void LenhKt() { Chay(KiemTraPhu); }

        const string LAYER_KIEM_MU = "PCCC_KIEM_MU"; // đánh dấu vùng mù của PCCC_KT, mỗi lần chạy vẽ lại
        /// Tóm tắt lần PCCC_KT gần nhất (trang Báo cháy hiện ở chân sau khi lệnh xong); "" = chưa chạy hoặc lần đó không có phòng.
        public static string KetQuaKtCuoi = "";

        /// PCKT / CKO (spec addin mẫu): vùng mù trong các phòng PCCC_VUNG. Lưới mẫu 0,5 m trong phòng (bỏ vùng PCCC_LOAITRU); điểm mẫu xa mọi thiết bị hơn R
        /// của thiết bị đó (r trong khoang_cach_rai.json, mã không có r thì không tính) là điểm mù. Báo % mù từng phòng, khoanh điểm mù (thưa 1 m) trên PCCC_KIEM_MU.
        static void KiemTraPhu()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            double m = HeSoMet(db), b = 0.5 / m;
            SelectionFilter loc = new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "LWPOLYLINE,CIRCLE,INSERT") });
            PromptSelectionOptions o = new PromptSelectionOptions();
            o.MessageForAdding = "\nChọn vùng kiểm (phòng PCCC_VUNG + thiết bị; Enter = cả bản vẽ): ";
            PromptSelectionResult r = ed.GetSelection(o, loc);
            if (r.Status == PromptStatus.Cancel) return; // Esc = thoát, chỉ Enter mới kiểm cả bản vẽ
            if (r.Status != PromptStatus.OK) r = ed.SelectAll(loc);
            if (r.Status != PromptStatus.OK) return;
            int tongDiem = 0, tongMu = 0, soPhong = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BoiCanh bc = new BoiCanh { Tr = tr, Dm = DocDanhMuc(), Alias = DocAlias() };
                List<List<Point2d>> phong = new List<List<Point2d>>(), loaiTru = new List<List<Point2d>>();
                List<Point2d> tb = new List<Point2d>();
                List<double> rr = new List<double>();
                Dictionary<string, double> rMa = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
                foreach (ObjectId id in r.Value.GetObjectIds())
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    Polyline pl = e as Polyline;
                    BlockReference br = e as BlockReference;
                    Circle ci = e as Circle;
                    List<Point2d> dg = KinPl(pl) ? DinhPl(pl) : ci != null ? DaGiacTron(ci, 72) : null;
                    if (dg != null)
                    {
                        if (string.Equals(e.Layer, LAYER_VUNG, StringComparison.OrdinalIgnoreCase)) phong.Add(dg);
                        else if (string.Equals(e.Layer, LAYER_LOAI_TRU, StringComparison.OrdinalIgnoreCase)) loaiTru.Add(dg);
                    }
                    else if (br != null && !(br is Table))
                    {
                        string ma = MaThietBi(br, bc);
                        if (ma == null) continue;
                        double ri;
                        if (!rMa.TryGetValue(ma, out ri))
                        {
                            Dictionary<string, object> tc = TieuChuanRai(ma, 0);
                            rMa[ma] = ri = tc == null ? 0 : LaySo(tc, "r", 0) / m;
                        }
                        if (ri > 0) { tb.Add(new Point2d(br.Position.X, br.Position.Y)); rr.Add(ri); }
                    }
                }
                if (phong.Count == 0) { tr.Commit(); KetQuaKtCuoi = "Kiểm vùng mù: vùng chọn chưa có phòng PCCC_VUNG"; ed.WriteMessage("\n[TKPCCC] PCCC_KT: vùng chọn không có phòng (polyline kín layer " + LAYER_VUNG + "): chạy PCCC_RAI hoặc vẽ vùng trước."); return; }
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                ObjectId lop = DamBaoLayer(db, tr, LAYER_KIEM_MU, 1);
                ((LayerTableRecord)tr.GetObject(lop, OpenMode.ForWrite)).IsPlottable = false;
                foreach (ObjectId id in ms)
                {
                    Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (e != null && e.LayerId == lop) { e.UpgradeOpen(); e.Erase(); }
                }
                foreach (List<Point2d> q in phong)
                {
                    soPhong++;
                KiemEsc();
                    double x0 = q.Min(p => p.X), x1 = q.Max(p => p.X), y0 = q.Min(p => p.Y), y1 = q.Max(p => p.Y);
                    int diem = 0, mu = 0;
                // Chỉ thiết bị trong phòng (review 15/11): thiết bị phòng bên cạnh không phủ xuyên tường.
                List<int> trong = Enumerable.Range(0, tb.Count).Where(k => TrongDaGiac(q, tb[k])).ToList();
                    for (int i = 0; x0 + (i + 0.5) * b < x1; i++)
                        for (int j = 0; y0 + (j + 0.5) * b < y1; j++)
                        {
                            Point2d p = new Point2d(x0 + (i + 0.5) * b, y0 + (j + 0.5) * b);
                            if (!TrongDaGiac(q, p) || loaiTru.Any(t => TrongDaGiac(t, p))) continue;
                            diem++;
                            bool phu = false;
                            for (int k = 0; k < trong.Count && !phu; k++) phu = p.GetDistanceTo(tb[trong[k]]) <= rr[trong[k]] + 1e-9;
                            if (phu) continue;
                            mu++;
                            if (i % 2 == 0 && j % 2 == 0)
                            {
                                Circle c = new Circle(new Point3d(p.X, p.Y, 0), Vector3d.ZAxis, b / 2);
                                c.LayerId = lop;
                                ms.AppendEntity(c);
                                tr.AddNewlyCreatedDBObject(c, true);
                            }
                        }
                    tongDiem += diem; tongMu += mu;
                    ed.WriteMessage("\n[TKPCCC] PCCC_KT phòng " + soPhong + ": m2=" + Math.Round(diem * b * b * m * m, 1).ToString(CultureInfo.InvariantCulture)
                        + " thiết bị=" + trong.Count + " mù=" + PhanTram(mu, diem) + "%");
                }
                tr.Commit();
            }
            KetQuaKtCuoi = "Kiểm vùng mù: " + soPhong + " phòng · mù " + PhanTram(tongMu, tongDiem) + " %" + (tongMu > 0 ? " · cảnh báo: khoanh đỏ PCCC_KIEM_MU" : " · phủ kín");
            ed.WriteMessage("\n[TKPCCC] PCCC_KT phong=" + soPhong + " mu=" + PhanTram(tongMu, tongDiem) + "% diem_mu=" + tongMu
                + (tongMu > 0 ? " (khoanh đỏ trên " + LAYER_KIEM_MU + ", không in; rải bù bằng PCCC_DAT hoặc giảm k)" : " (phủ kín)"));
        }

        [CommandMethod("PCCC_TACHVUNG")] public void LenhTachVung() { Chay(TachVung); }
        [CommandMethod("PCCC_KHUVUC")] public void LenhKhuVuc() { Chay(KhuVuc); }
        const string LAYER_TEN_VUNG = "PCCC_VUNG_TEN";

        /// Vòng tròn thành đa giác n cạnh (vùng rải, vùng loại trừ, kiểm vùng mù dùng chung).
        static List<Point2d> DaGiacTron(Circle c, int n)
        {
            List<Point2d> d = new List<Point2d>();
            for (int i = 0; i < n; i++) d.Add(new Point2d(c.Center.X + c.Radius * Math.Cos(2 * Math.PI * i / n), c.Center.Y + c.Radius * Math.Sin(2 * Math.PI * i / n)));
            return d;
        }

        /// Cắt đa giác bằng nửa mặt phẳng phía trái đường a→b (Sutherland–Hodgman một cạnh cắt).
        /// shortcut: phòng lõm bị đường cắt chia thành 2 mảnh cùng một phía thì ra một đa giác có cầu nối dày 0; khi cần thì tách thành nhiều đa giác.
        static List<Point2d> CatNua(List<Point2d> d, Point2d a, Point2d b)
        {
            Func<Point2d, double> f = p => (b.X - a.X) * (p.Y - a.Y) - (b.Y - a.Y) * (p.X - a.X);
            List<Point2d> kq = new List<Point2d>();
            for (int i = 0; i < d.Count; i++)
            {
                Point2d p = d[i], q = d[(i + 1) % d.Count];
                double fp = f(p), fq = f(q);
                if (fp >= 0) kq.Add(p);
                if ((fp > 0 && fq < 0) || (fp < 0 && fq > 0)) kq.Add(p + (q - p) * (fp / (fp - fq)));
            }
            return kq;
        }

        /// Hai đoạn cắt hay chạm nhau ở chỗ cách viền d quá tol (chỗ chạm sát viền là hai dây cắt cùng tới một điểm của ranh).
        static bool DoanChamNhau(Point2d[] s, Point2d[] t, bool noiTiep, List<Point2d> d, double tol)
        {
            List<Point2d> cho = new List<Point2d> { s[0] + (s[1] - s[0]) * 0.5, t[0] + (t[1] - t[0]) * 0.5 };
            if (!noiTiep) // hai đoạn nối tiếp chung một đầu: chỉ xét nét gập lại đè lên chính nó
            {
                Vector2d r = s[1] - s[0], v = t[1] - t[0], w = t[0] - s[0];
                double cr = r.X * v.Y - r.Y * v.X;
                if (Math.Abs(cr) > 1e-12 * r.Length * v.Length) cho.Add(s[0] + r * ((w.X * v.Y - w.Y * v.X) / cr));
                cho.AddRange(s);
                cho.AddRange(t);
            }
            return cho.Any(p => CachDoan(s, p) <= tol && CachDoan(t, p) <= tol && CachVien(d, p) > 2 * tol);
        }

        /// Chỉ số đỉnh trên viền g (ngược chiều kim đồng hồ) nơi dây cắt có đầu p, đi tiếp tới "toi"; chưa có đỉnh thì chèn vào cạnh.
        /// Vùng vòng có đỉnh, cạnh nối lỗ trùng toạ độ: lấy bản mà phía trong vùng chứa dây.
        static int ChoTrenVien(List<Point2d> g, Point2d p, Point2d toi, double tol)
        {
            Func<Vector2d, Vector2d, double> quay = (a, b) => { double x = Math.Atan2(a.X * b.Y - a.Y * b.X, a.DotProduct(b)); return x < 0 ? x + 2 * Math.PI : x; };
            int n = g.Count, kq = -1;
            bool chen = false;
            Point2d cho = p;
            double gan = double.MaxValue, hon = 0;
            // lấy chỗ gần p nhất, cùng chỗ thì lấy bản mà dây nằm sâu phía trong nhất (le = góc từ dây tới cạnh viền gần hơn)
            Action<int, Point2d, double, bool> xet = (i, q, le, moi) =>
            {
                double xa = q.GetDistanceTo(p);
                if (le <= 0 || xa > gan + tol / 1000 || (xa >= gan - tol / 1000 && le <= hon)) return;
                gan = xa; hon = le; kq = i; cho = q; chen = moi;
            };
            for (int i = 0; i < n; i++)
            {
                Point2d a = g[i], b = g[(i + 1) % n], q = DiemGan(new[] { a, b }, p);
                if (a.GetDistanceTo(p) <= tol)
                {
                    int sau = (i + 1) % n, truoc = (i - 1 + n) % n;
                    while (sau != i && g[sau].GetDistanceTo(a) < 1e-9) sau = (sau + 1) % n;
                    while (truoc != i && g[truoc].GetDistanceTo(a) < 1e-9) truoc = (truoc - 1 + n) % n;
                    double goc = quay(g[sau] - a, toi - a), mo = quay(g[sau] - a, g[truoc] - a);
                    xet(i, a, Math.Min(goc, (mo < 1e-9 ? 2 * Math.PI : mo) - goc), false);
                }
                if (q.GetDistanceTo(p) <= tol && q.GetDistanceTo(a) > tol / 1000 && q.GetDistanceTo(b) > tol / 1000)
                {
                    double goc = quay(b - a, toi - q);
                    xet(i + 1, q, Math.Min(goc, Math.PI - goc), true);
                }
            }
            if (kq < 0) throw new System.Exception("không tìm được chỗ nét cắt gặp ranh vùng, không tách được");
            if (chen) g.Insert(kq, cho);
            return kq;
        }

        /// Vùng g chỉ dính nhau tại điểm p (hai mảnh nối bằng cạnh dày 0, do CatNua để lại): trả hai mảnh, null nếu không phải.
        static List<Point2d>[] TachChoThat(List<Point2d> g, Point2d p, double sai, double dtMin)
        {
            g = g.ToList();
            for (int i = 0; i < g.Count; i++)
            {
                Point2d a = g[i], b = g[(i + 1) % g.Count], q = DiemGan(new[] { a, b }, p);
                if (q.GetDistanceTo(p) <= sai && q.GetDistanceTo(a) > sai && q.GetDistanceTo(b) > sai) g.Insert(++i, q);
            }
            List<int> tai = Enumerable.Range(0, g.Count).Where(i => g[i].GetDistanceTo(p) <= sai).ToList();
            foreach (int i in tai)
                foreach (int j in tai.Where(x => x > i))
                {
                    List<Point2d> x = g.GetRange(i, j - i), y = g.Skip(j).Concat(g.Take(i)).ToList();
                    if (x.Count >= 3 && y.Count >= 3 && DienTichDaGiac(x) >= dtMin && DienTichDaGiac(y) >= dtMin) return new[] { BoThangHang(x, sai), BoThangHang(y, sai) };
                }
            return null;
        }

        /// Ghép hai phần có cạnh kề nhau, cách nhau không quá khe, ở đoạn không có nét cắt đi qua; khe khép lại. null = không kề. dai = bề dài đoạn kề dài nhất.
        static List<Point2d> GhepPhan(List<Point2d> a, List<Point2d> b, double khe, List<Point2d> net, double tol, out double dai)
        {
            dai = 0;
            int ia = 0, ib = 0;
            Point2d[] dau = null, cuoi = null; // {điểm trên a, điểm trên b} ở hai đầu đoạn kề
            for (int i = 0; i < a.Count; i++)
                for (int j = 0; j < b.Count; j++)
                {
                    Point2d p = a[i], r = b[j], s = b[(j + 1) % b.Count];
                    Vector2d u = a[(i + 1) % a.Count] - p;
                    double L = u.Length;
                    if (L < 1e-9) continue;
                    u = u / L;
                    double ts = (s - p).DotProduct(u), tr = (r - p).DotProduct(u), t0 = Math.Max(0, ts), t1 = Math.Min(L, tr);
                    if (t1 - t0 <= tol || t1 - t0 <= dai) continue; // cạnh của b đi ngược chiều cạnh của a: ts < tr
                    Func<double, Point2d> ta = x => p + u * x, tb = x => s + (r - s) * ((x - ts) / (tr - ts));
                    Func<double, double> ho = x => { Vector2d w = tb(x) - p; return u.Y * w.X - u.X * w.Y; }; // dương: b nằm phía ngoài a
                    if (Math.Min(ho(t0), ho(t1)) < -tol || Math.Max(ho(t0), ho(t1)) > khe + tol / 10) continue;
                    List<double> moc = new List<double> { t0, t1 };
                    for (int k = 0; k + 1 < net.Count; k++)
                    {
                        Vector2d w = net[k] - p, v = net[k + 1] - net[k];
                        double cr = u.X * v.Y - u.Y * v.X;
                        moc.Add(w.DotProduct(u));
                        moc.Add((net[k + 1] - p).DotProduct(u));
                        if (Math.Abs(cr) > 1e-12 * v.Length) moc.Add((w.X * v.Y - w.Y * v.X) / cr);
                    }
                    moc = moc.Where(x => x >= t0 && x <= t1).OrderBy(x => x).ToList();
                    double dauKe = t0; // đầu đoạn kề liền mạch đang xét
                    for (int k = 0; k + 1 < moc.Count; k++)
                    {
                        double g = (moc[k] + moc[k + 1]) / 2, h = Math.Max(0, ho(g));
                        Point2d ga = ta(g), gb = tb(g);
                        if (moc[k + 1] - moc[k] > tol && Enumerable.Range(0, net.Count - 1).Any(x => CachDoan(new[] { net[x], net[x + 1] }, ga) + CachDoan(new[] { net[x], net[x + 1] }, gb) <= h + 2 * tol))
                        {
                            dauKe = moc[k + 1]; // nét cắt chạy dọc khe
                            continue;
                        }
                        double d = moc[k + 1] - dauKe;
                        if (d <= dai || d <= Math.Max(tol, 4 * khe)) continue; // chạm nhau vài mm ở miệng khe chưa phải là liền
                        dai = d; ia = i; ib = j;
                        // đầu khe trùng đầu cạnh của cả hai phần thì nối thẳng hai đỉnh, không để lại khấc
                        dau = dauKe - t0 <= tol && p.GetDistanceTo(s) <= 2 * khe + tol ? new Point2d[0] : new[] { ta(dauKe), tb(dauKe) };
                        cuoi = t1 - moc[k + 1] <= tol && ta(L).GetDistanceTo(r) <= 2 * khe + tol ? new Point2d[0] : new[] { ta(moc[k + 1]), tb(moc[k + 1]) };
                    }
                }
            if (dau == null) return null;
            List<Point2d> kq = a.Skip(ia + 1).Concat(a.Take(ia + 1)).Concat(dau).Concat(b.Skip(ib + 1)).Concat(b.Take(ib + 1)).Concat(cuoi.Reverse()).ToList();
            double them = DienTichDaGiac(kq) - DienTichDaGiac(a) - DienTichDaGiac(b); // phần khe khép lại
            return them < -2 * tol * dai || them > (khe + tol) * (dai + 4 * khe + tol) ? null : BoThangHang(kq, tol / 1000);
        }

        /// Tách đa giác d theo đường gấp khúc net thành 2 phần trở lên (phần bên trái nét đứng trước); tổng diện tích giữ nguyên (cộng khe nối lỗ khép lại).
        /// Hai phần chỉ ngăn nhau bởi cạnh nối lỗ của vùng vòng (trùng nhau, hoặc khe không quá "khe") là một phần.
        /// Nét có đầu dừng trong vùng, nét tự cắt thì báo lỗi; phần nhỏ hơn dtMin nhập vào phần kề. Trả 1 phần = nét không cắt qua vùng.
        static List<List<Point2d>> TachDaGiac(List<Point2d> d, List<Point2d> net, double khe, double tol, double dtMin)
        {
            d = d.ToList();
            if (DienTichDaGiac(d) < 0) d.Reverse();
            // Mỗi đoạn nét đi trong vùng từ ranh tới ranh là một dây cắt.
            List<List<Point2d>> cacDay = new List<List<Point2d>>();
            List<Point2d> day = null, cham = new List<Point2d>(); // cham: các điểm nét gặp viền
            Action<Point2d> dung = q => { throw new System.Exception("nét cắt dừng giữa vùng tại [" + Lt(q.X).ToString(CultureInfo.InvariantCulture) + "," + Lt(q.Y).ToString(CultureInfo.InvariantCulture)
                + "]: kéo hai đầu nét tới ranh hoặc vượt ra ngoài vùng"); };
            for (int k = 0; k + 1 < net.Count; k++)
            {
                Point2d a = net[k];
                Vector2d v = net[k + 1] - a;
                double dai = v.Length;
                if (dai <= tol) continue;
                v = v / dai;
                List<double> moc = new List<double> { 0, dai };
                for (int i = 0; i < d.Count; i++)
                {
                    Vector2d w = d[i] - a, s = d[(i + 1) % d.Count] - d[i];
                    double doc = w.DotProduct(v), cr = v.X * s.Y - v.Y * s.X;
                    if (Math.Abs(v.X * w.Y - v.Y * w.X) <= tol && doc > 0 && doc < dai) moc.Add(doc); // đỉnh vùng nằm trên nét
                    if (Math.Abs(cr) <= 1e-12 * s.Length) continue;
                    double u = (w.X * s.Y - w.Y * s.X) / cr, z = (w.X * v.Y - w.Y * v.X) / cr;
                    if (z >= 0 && z <= 1 && u > 0 && u < dai) moc.Add(u);
                }
                moc.Sort();
                cham.AddRange(moc.Select(x => a + v * x));
                for (int j = 0; j + 1 < moc.Count; j++)
                {
                    if (moc[j + 1] - moc[j] <= tol) continue;
                    Point2d p = a + v * moc[j], q = a + v * moc[j + 1], giua = a + v * ((moc[j] + moc[j + 1]) / 2);
                    if (day == null)
                    {
                        if (!TrongDaGiac(d, giua) || CachVien(d, giua) <= tol) continue;
                        if (CachVien(d, p) > 2 * tol) dung(p);
                        day = new List<Point2d> { p };
                    }
                    day.Add(q);
                    if (CachVien(d, q) <= 2 * tol) { cacDay.Add(day); day = null; }
                }
            }
            if (day != null) dung(day[day.Count - 1]);
            var doan = cacDay.SelectMany((c, i) => Enumerable.Range(0, c.Count - 1).Select(j => new { i, j, s = new[] { c[j], c[j + 1] } })).ToList();
            for (int x = 0; x < doan.Count; x++)
                for (int y = x + 1; y < doan.Count; y++)
                    if (DoanChamNhau(doan[x].s, doan[y].s, doan[x].i == doan[y].i && doan[y].j == doan[x].j + 1, d, tol)) throw new System.Exception("nét cắt tự cắt nhau, không tách được");

            // Các dây không cắt nhau nên mỗi dây nằm trọn trong một phần, cắt phần đó làm đôi.
            List<List<Point2d>> kq = new List<List<Point2d>> { d };
            foreach (List<Point2d> c in cacDay)
            {
                double dai = Enumerable.Range(0, c.Count - 1).Sum(i => c[i].GetDistanceTo(c[i + 1]));
                Point2d giua = c[0] + (c[1] - c[0]) * 0.5;
                int o = kq.FindIndex(x => TrongDaGiac(x, giua));
                if (o < 0) throw new System.Exception("nét cắt đi sát ranh hoặc sát chính nó, không tách được");
                List<Point2d> g = kq[o].ToList();
                int ia = ChoTrenVien(g, c[0], c[1], 2 * tol), n = g.Count, ib = ChoTrenVien(g, c[c.Count - 1], c[c.Count - 2], 2 * tol);
                if (g.Count > n && ib <= ia) ia++;
                if (ia == ib && dai <= 4 * tol) continue;
                if (ia == ib) throw new System.Exception("nét cắt tự cắt nhau, không tách được");
                List<Point2d> trong = c.Skip(1).Take(c.Count - 2).ToList(), trai = new List<Point2d>(), phai = new List<Point2d>();
                for (int i = ib; ; i = (i + 1) % g.Count) { trai.Add(g[i]); if (i == ia) break; }
                for (int i = ia; ; i = (i + 1) % g.Count) { phai.Add(g[i]); if (i == ib) break; }
                trai.AddRange(trong);
                trong.Reverse();
                phai.AddRange(trong);
                double nho = Math.Min(DienTichDaGiac(trai), DienTichDaGiac(phai));
                if (nho < -tol * dai) throw new System.Exception("nét cắt gặp ranh vùng ở chỗ không rõ phía trong, không tách được");
                if (nho <= tol * tol) continue; // dây trùng cạnh vùng trong sai số
                kq[o] = trai;
                kq.Insert(o + 1, phai);
            }
            foreach (Point2d p in cham)
                for (int o = 0; o < kq.Count; o++)
                {
                    List<Point2d>[] hai = TachChoThat(kq[o], p, tol / 1000, tol * tol);
                    if (hai == null) continue;
                    kq[o] = hai[0];
                    kq.Insert(o + 1, hai[1]);
                    o--;
                }

            double tong = DienTichDaGiac(d), dt = 0;
            Action<int, int, List<Point2d>> ghep = (i, j, g) =>
            {
                tong += DienTichDaGiac(g) - DienTichDaGiac(kq[i]) - DienTichDaGiac(kq[j]);
                kq[Math.Min(i, j)] = g;
                kq.RemoveAt(Math.Max(i, j));
            };
            for (int i = 0; i < kq.Count; i++)
                for (int j = i + 1; j < kq.Count; j++)
                {
                    List<Point2d> g = GhepPhan(kq[i], kq[j], khe, net, tol, out dt);
                    if (g == null) continue;
                    ghep(i, j, g);
                    i = -1;
                    break;
                }
            for (int i = 0; i < kq.Count; i++)
            {
                if (DienTichDaGiac(kq[i]) >= dtMin) continue;
                double hon = 0;
                int ke = -1;
                List<Point2d> tot = null;
                for (int j = 0; j < kq.Count; j++)
                {
                    List<Point2d> g = j == i ? null : GhepPhan(kq[i], kq[j], 0, new List<Point2d> { net[0] }, tol, out dt);
                    if (g != null && dt > hon) { hon = dt; ke = j; tot = g; }
                }
                if (tot == null) continue;
                ghep(i, ke, tot);
                i = -1;
            }
            if (cacDay.Count > 0 && kq.Count < 2) throw new System.Exception("nét cắt chưa chia được vùng: vùng vòng quanh lỗ phải cắt đứt ở hai chỗ, phần cắt ra phải từ 0,01 m² trở lên");
            if (kq.Any(x => DienTichDaGiac(x) <= 0) || Math.Abs(kq.Sum(x => DienTichDaGiac(x)) - tong) > 1e-6 * tong) throw new System.Exception("tổng diện tích các phần không bằng vùng cũ, không tách");
            return kq;
        }

        /// Lõi chung của PCCC_TACHVUNG và thao tác "tach_vung": các phần của vùng pl theo nét net (chưa sửa bản vẽ). m = hệ số ra mét; khe nối lỗ 5 mm như NoiLo.
        static List<List<Point2d>> TachVungLoi(Polyline pl, List<Point2d> net, double m)
        {
            if (!KinPl(pl)) throw new System.Exception("vùng phải là polyline kín");
            List<List<Point2d>> phan = TachDaGiac(DinhPl(pl), net, 0.005 / m, 0.001 / m, 0.01 / m / m);
            if (phan.Count < 2) throw new System.Exception("đường tách không cắt qua vùng");
            return phan;
        }

        /// TZ: tách một vùng PCCC_VUNG (polyline kín) bằng đường qua 2 điểm (kéo dài hết vùng) thành 2 vùng, vùng lõm có thể nhiều hơn (giữ layer), xoá vùng cũ.
        static void TachVung()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            PromptSelectionOptions o = new PromptSelectionOptions();
            o.MessageForAdding = "\nChọn vùng cần tách (polyline kín): ";
            o.SingleOnly = true;
            PromptSelectionResult r = ed.GetSelection(o, new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "LWPOLYLINE") }));
            if (r.Status != PromptStatus.OK) return;
            PromptPointResult p1 = ed.GetPoint("\nĐiểm thứ nhất của đường tách: ");
            if (p1.Status != PromptStatus.OK) return;
            PromptPointOptions o2 = new PromptPointOptions("\nĐiểm thứ hai: ");
            o2.BasePoint = p1.Value; o2.UseBasePoint = true;
            PromptPointResult p2 = ed.GetPoint(o2);
            if (p2.Status != PromptStatus.OK) return;
            Matrix3d ucs = ed.CurrentUserCoordinateSystem;
            Point3d a3 = p1.Value.TransformBy(ucs), b3 = p2.Value.TransformBy(ucs);
            Point2d a = new Point2d(a3.X, a3.Y), b = new Point2d(b3.X, b3.Y);
            double m = HeSoMet(db);
            if (a.GetDistanceTo(b) < 1e-9) throw new System.Exception("hai điểm của đường tách trùng nhau");
            List<double> dt = new List<double>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                Polyline pl = (Polyline)tr.GetObject(r.Value.GetObjectIds()[0], OpenMode.ForRead);
                Vector2d keo = (b - a).GetNormal() * (DinhPl(pl).Max(x => x.GetDistanceTo(a)) + a.GetDistanceTo(b));
                List<List<Point2d>> phan = TachVungLoi(pl, new List<Point2d> { a - keo, b + keo }, m);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                ObjectId lop = pl.LayerId;
                pl.UpgradeOpen();
                pl.Erase();
                foreach (List<Point2d> x in phan)
                {
                    Polyline moi = PlVung(x, lop);
                    ms.AppendEntity(moi);
                    tr.AddNewlyCreatedDBObject(moi, true);
                    dt.Add(Math.Round(DienTichDaGiac(x) * m * m, 2));
                }
                tr.Commit();
            }
            ed.WriteMessage("\n[TKPCCC] PCCC_TACHVUNG vung=" + dt.Count + " m2=" + string.Join("+", dt.Select(x => x.ToString(CultureInfo.InvariantCulture))));
        }

        /// Các đối tượng theo "h" của thao tác, phải là polyline kín và có đủ trong bản vẽ.
        static List<Polyline> PlKinTheoHandle(GoiSpec g, string op, HashSet<string> h)
        {
            if (h.Count == 0) throw new System.Exception(op + ": \"h\" đang rỗng");
            List<Polyline> ds = Loc(g, null, null, h).OfType<Polyline>().Where(KinPl).ToList();
            List<string> thieu = h.Where(x => !ds.Any(p => p.Handle.ToString() == x)).ToList();
            if (thieu.Count > 0) throw new System.Exception(op + ": handle " + string.Join(", ", thieu) + " không phải polyline kín có trong bản vẽ (lấy handle bằng doc gi:\"vung\")");
            return ds;
        }

        /// Thao tác "tach_vung": vùng theo "h" (một handle) hoặc "p" (điểm trong vùng PCCC_VUNG); "qua" [[x,y],...] nét cắt, hai đầu phải tới ranh vùng hoặc vượt ra ngoài.
        static void OpTachVung(GoiSpec g, Dictionary<string, object> o)
        {
            HashSet<string> h = HandleOp(o);
            if ((h == null) == (Lay(o, "p") == null)) throw new System.Exception("tach_vung cần \"h\" (handle vùng) hoặc \"p\" [x,y] (điểm trong vùng), chỉ một trong hai");
            if (h != null && h.Count != 1) throw new System.Exception("tach_vung: \"h\" là đúng một handle, mỗi vùng một thao tác");
            List<Point2d> net = DsP(g, Lay(o, "qua"), "qua").Select(x => new Point2d(x.X, x.Y)).ToList();
            if (net.Count < 2) throw new System.Exception("tach_vung: \"qua\" cần ít nhất 2 điểm [[x1,y1],[x2,y2]]");
            Polyline pl;
            if (h != null) pl = PlKinTheoHandle(g, "tach_vung", h)[0];
            else
            {
                Point3d p = P(g, Lay(o, "p"), "p");
                pl = Loc(g, LAYER_VUNG, null).OfType<Polyline>().Where(x => KinPl(x) && TrongDaGiac(DinhPl(x), new Point2d(p.X, p.Y))).OrderBy(x => x.Area).FirstOrDefault();
                if (pl == null) throw new System.Exception("tach_vung: điểm \"p\" không nằm trong vùng " + LAYER_VUNG + " nào");
            }
            double m = HeSoMet(g.Db), cu = pl.Area;
            // shortcut: DinhPl coi cung là đoạn thẳng nên vùng có cạnh cong sẽ hụt diện tích; gặp thật thì giữ bulge khi tách.
            if (Math.Abs(Math.Abs(DienTichDaGiac(DinhPl(pl))) - cu) * m * m > 0.01) throw new System.Exception("tach_vung: vùng có cạnh cong, tách sẽ sai diện tích; vẽ lại ranh bằng đoạn thẳng rồi tách");
            List<List<Point2d>> phan = TachVungLoi(pl, net, m);
            ObjectId lop = pl.LayerId;
            pl.UpgradeOpen();
            pl.Erase();
            g.Xoa++;
            List<object> ds = new List<object>();
            foreach (List<Point2d> x in phan)
            {
                Polyline moi = PlVung(x, lop);
                Them(g, moi);
                ds.Add(new Dictionary<string, object> { { "h", moi.Handle.ToString() }, { "m2", Math.Round(moi.Area * m * m, 2) } });
            }
            g.KqDoc.Add(new Dictionary<string, object> { { "gi", "tach_vung" }, { "n", ds.Count }, { "m2_cu", Math.Round(cu * m * m, 2) }, { "ds", ds } });
        }

        /// MZ: đặt tên vùng (bấm điểm trong vùng PCCC_VUNG, gõ tên: ghi chữ "Tên / m²" ở giữa vùng, layer PCCC_VUNG_TEN), Enter = xong, rồi in danh sách vùng.
        static void KhuVuc()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            double m = HeSoMet(db), cao = LaySo(NhomKyHieu("chu"), "cao", 250) * 0.001 / m;
            List<List<Point2d>> vung = new List<List<Point2d>>();
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead))
                {
                    Polyline pl = tr.GetObject(id, OpenMode.ForRead) as Polyline;
                    if (KinPl(pl) && string.Equals(pl.Layer, LAYER_VUNG, StringComparison.OrdinalIgnoreCase)) vung.Add(DinhPl(pl));
                }
                tr.Commit();
            }
            if (vung.Count == 0) { ed.WriteMessage("\n[TKPCCC] PCCC_KHUVUC: bản vẽ chưa có vùng (polyline kín layer " + LAYER_VUNG + ")."); return; }
            int daDat = 0;
            while (true)
            {
                PromptPointOptions po = new PromptPointOptions("\nBấm điểm trong vùng cần đặt tên, Enter = xong: ");
                po.AllowNone = true;
                PromptPointResult pr = ed.GetPoint(po);
                if (pr.Status != PromptStatus.OK) break;
                Point3d q = pr.Value.TransformBy(ed.CurrentUserCoordinateSystem);
                List<Point2d> v = vung.Where(x => TrongDaGiac(x, new Point2d(q.X, q.Y))).OrderBy(x => DienTichDaGiac(x)).FirstOrDefault();
                if (v == null) { ed.WriteMessage("\nĐiểm không nằm trong vùng nào."); continue; }
                PromptStringOptions so = new PromptStringOptions("\nTên vùng (vd Kho A, Văn phòng 1): ");
                so.AllowSpaces = true;
                PromptResult sr = ed.GetString(so);
                if (sr.Status != PromptStatus.OK || sr.StringResult.Trim() == "") continue;
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    BlockTableRecord ms = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                    MText t = new MText();
                    t.Contents = sr.StringResult.Trim().Replace("\\", "\\\\") + "\\P" + Math.Round(DienTichDaGiac(v) * m * m, 1).ToString(CultureInfo.InvariantCulture) + " m²";
                    t.TextHeight = cao;
                    t.Attachment = AttachmentPoint.MiddleCenter;
                    t.Location = new Point3d(q.X, q.Y, 0); // chữ đặt tại điểm bấm: người dùng chọn chỗ trống trong phòng
                    t.LayerId = DamBaoLayer(db, tr, LAYER_TEN_VUNG, 7);
                    ms.AppendEntity(t);
                    tr.AddNewlyCreatedDBObject(t, true);
                    tr.Commit();
                }
                daDat++;
            }
            double tong = vung.Sum(x => DienTichDaGiac(x)) * m * m;
            ed.WriteMessage("\n[TKPCCC] PCCC_KHUVUC vung=" + vung.Count + " dat_ten=" + daDat + " tong_m2=" + Math.Round(tong, 1).ToString(CultureInfo.InvariantCulture));
        }

        [CommandMethod("PCCC_DIENTICH")] public void LenhDienTich() { Chay(DienTichPhong); }
        const string LAYER_DIEN_TICH = "PCCC_DIEN_TICH";

        /// DT "Diện tích phòng" (người dùng 30/11: "khi mà vùng tính toán diện tích thì 1 vùng thôi"): bấm điểm trong phòng (lặp, Enter = xong).
        /// Tính diện tích: ranh là mặt kín nhỏ nhất quanh điểm dựng từ nét tường (VungTaiDiem): ô cửa giữa hai má tường thẳng hàng
        /// (≤ 3 m) là ranh; vách lửng / khe hở không cánh KHÔNG khép (khác PCCC_RAI; người dùng 02/12: "Mặc định gộp đi") nên một phòng. Vẽ ranh trên layer PCCC_DIEN_TICH (không phải
        /// PCCC_VUNG) + chữ "xx,xx m²" ở trong phòng; dòng lệnh in diện tích từng phòng và tổng. Từ khoá Vung: ranh vùng rải theo khối cứng (VungKhoiGon) như PCCC_RAI (cach_vung = tu: điểm khối cứng không ra vùng thì lấy cách cũ), trừ khi cài đặt cach_vung = cu.
        static void DienTichPhong()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            KiemDonVi(doc);
            double m = HeSoMet(db), cao = LaySo(NhomKyHieu("chu"), "cao", 250) * 0.001 / m;
            Func<double, string> chu = a => Math.Round(a, 2).ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',');
            List<double> ds = new List<double>();
            bool vung = false; // từ khoá Vung (nút SP palette, mốc A 18/12): ranh lên PCCC_VUNG, không chữ m²; thay _.BOUNDARY gốc (treo, không huỷ được)
            while (true)
            {
                bool hoiVung = ds.Count == 0 && !vung;
                PromptPointOptions po = new PromptPointOptions(hoiVung ? "\nBấm điểm trong phòng cần tính diện tích" // AutoCAD tự nối " [Vung]: "
                    : ds.Count == 0 ? "\nBấm điểm trong phòng cần vẽ vùng: " : "\nBấm điểm trong phòng tiếp theo, Enter = xong: ");
                if (hoiVung) po.Keywords.Add("Vung");
                po.AllowNone = true;
                PromptPointResult pr = ed.GetPoint(po);
                if (pr.Status == PromptStatus.Keyword) { vung = true; continue; }
                if (pr.Status != PromptStatus.OK) break;
                Point3d q = pr.Value.TransformBy(ed.CurrentUserCoordinateSystem);
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    string lyDo;
                    double leM = 0;
                    int khep, nhap;
                    Point2d p = new Point2d(q.X, q.Y);
                    NenKhoi nk = CachVung() == "cu" || !vung ? null : NenKhoiQuanhDiem(db, tr, false, new List<Point3d> { q }, out leM);
                    List<Point2d> d = nk == null ? VungTaiDiem(db, tr, p, HO_CUA_M / m, out lyDo) : VungKhoiGon(nk, leM, p, out khep, out nhap, out lyDo);
                    if (d == null && nk != null && CachVung() == "tu")
                    {
                        string lyDoCu;
                        d = VungTaiDiem(db, tr, p, HO_CUA_M / m, out lyDoCu);
                        if (d != null) { nk = null; ed.WriteMessage("\n[TKPCCC] PCCC_DIENTICH: khối cứng không ra vùng ở điểm này (" + lyDo + "): lấy cách cũ."); }
                    }
                    if (d == null) { ed.WriteMessage("\n[TKPCCC] PCCC_DIENTICH: " + lyDo + "."); tr.Commit(); continue; }
                    if (nk != null && leM >= 240 && nk.NgoaiKhung > 0 && !MatTrongKhungCo(nk, p, VungKhoiTaiDiem(nk, p, out lyDo)))
                        ed.WriteMessage("\n[TKPCCC] CẢNH BÁO: phòng mở ra khoảng trống, bản vẽ còn nét cách điểm bấm hơn 240 m chưa đọc: soát lại ranh vùng vừa vẽ.");
                    double a = Math.Abs(DienTichDaGiac(d)) * m * m;
                    BlockTableRecord ms = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                    ObjectId lop = vung ? DamBaoLayer(db, tr, LAYER_VUNG, MAU_VUNG) : DamBaoLayer(db, tr, LAYER_DIEN_TICH, 3);
                    Polyline pl = PlVung(d, lop);
                    ms.AppendEntity(pl);
                    tr.AddNewlyCreatedDBObject(pl, true);
                    if (vung) { tr.Commit(); ds.Add(a); ed.WriteMessage("\n[TKPCCC] PCCC_DIENTICH vùng " + ds.Count + " (" + LAYER_VUNG + "): " + chu(a) + " m²"); continue; }
                    Point2d c = DiemTrongMat(d);
                    MText t = new MText();
                    t.Contents = chu(a) + " m²";
                    t.TextHeight = cao;
                    t.Attachment = AttachmentPoint.MiddleCenter;
                    t.Location = new Point3d(c.X, c.Y, 0);
                    t.LayerId = lop;
                    ms.AppendEntity(t);
                    tr.AddNewlyCreatedDBObject(t, true);
                    tr.Commit();
                    ds.Add(a);
                    ed.WriteMessage("\n[TKPCCC] PCCC_DIENTICH phòng " + ds.Count + ": " + chu(a) + " m²");
                }
            }
            if (ds.Count > 0)
                ed.WriteMessage("\n[TKPCCC] PCCC_DIENTICH phong=" + ds.Count + " m2=" + string.Join("+", ds.Select(x => Math.Round(x, 2).ToString(CultureInfo.InvariantCulture)))
                    + " tong=" + Math.Round(ds.Sum(), 2).ToString(CultureInfo.InvariantCulture) + " (tổng " + chu(ds.Sum()) + " m², layer " + (vung ? LAYER_VUNG : LAYER_DIEN_TICH) + ")");
        }

        static string PhanTram(int a, int b) { return (b == 0 ? 0 : Math.Round(100.0 * a / b, 1)).ToString(CultureInfo.InvariantCulture); }

        const string LAYER_KIEM = "PCCC_KIEM"; // vòng đánh dấu lỗi kiểm tra, không in

        /// Chọn block (lọc INSERT). caBanVe: Enter = mọi block trong không gian hiện hành. Trả id các block là thiết bị kèm mã.
        static List<KeyValuePair<ObjectId, string>> ChonThietBi(Editor ed, Transaction tr, BoiCanh bc, string loiNhac, bool caBanVe)
        {
            SelectionFilter loc = new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "INSERT") });
            PromptSelectionOptions o = new PromptSelectionOptions();
            o.MessageForAdding = "\n" + loiNhac + (caBanVe ? " (Enter = cả bản vẽ)" : "") + ": ";
            PromptSelectionResult r = ed.GetSelection(o, loc);
            if (r.Status != PromptStatus.OK && r.Status != PromptStatus.Cancel && caBanVe) r = ed.SelectAll(loc); // Esc = thoát
            List<KeyValuePair<ObjectId, string>> kq = new List<KeyValuePair<ObjectId, string>>();
            if (r.Status != PromptStatus.OK) return kq;
            foreach (ObjectId id in r.Value.GetObjectIds())
            {
                BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                if (br == null || br is Table) continue;
                string ma = MaThietBi(br, bc);
                if (ma != null) kq.Add(new KeyValuePair<ObjectId, string>(id, ma));
            }
            return kq;
        }

        static void VongKiem(Database db, Transaction tr, Point3d p, double r)
        {
            ObjectId lop = DamBaoLayer(db, tr, LAYER_KIEM, 1);
            ((LayerTableRecord)tr.GetObject(lop, OpenMode.ForWrite)).IsPlottable = false;
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
            Circle c = new Circle(new Point3d(p.X, p.Y, 0), Vector3d.ZAxis, r);
            c.LayerId = lop;
            ms.AppendEntity(c);
            tr.AddNewlyCreatedDBObject(c, true);
        }

        /// CKC: hai thiết bị cùng mã đặt trùng điểm (cách nhau ≤ 10 mm): khoanh đỏ trên PCCC_KIEM, đếm số bản thừa.
        static void KiemTrung()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            double m = HeSoMet(db), tol = 0.01 / m;
            int thua = 0, cum = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BoiCanh bc = new BoiCanh { Tr = tr, Dm = DocDanhMuc(), Alias = DocAlias() };
                List<KeyValuePair<ObjectId, string>> ds = ChonThietBi(doc.Editor, tr, bc, "Chọn vùng kiểm thiết bị trùng", true);
                foreach (IGrouping<string, KeyValuePair<ObjectId, string>> g in ds.GroupBy(x => x.Value))
                {
                    List<Point3d> ps = g.Select(x => ((BlockReference)tr.GetObject(x.Key, OpenMode.ForRead)).Position).ToList();
                    bool[] da = new bool[ps.Count];
                    for (int i = 0; i < ps.Count; i++)
                    {
                        if (da[i]) continue;
                        int n = 0;
                        for (int j = i + 1; j < ps.Count; j++)
                            if (!da[j] && ps[i].DistanceTo(ps[j]) <= tol) { da[j] = true; n++; }
                        if (n == 0) continue;
                        thua += n; cum++;
                        VongKiem(db, tr, ps[i], 0.5 / m);
                    }
                }
                tr.Commit();
            }
            doc.Editor.WriteMessage("\n[TKPCCC] PCCC_TRUNG trung=" + cum + " thua=" + thua
                + (cum > 0 ? " (khoanh đỏ trên layer " + LAYER_KIEM + ", không in; xoá bản thừa rồi xoá vòng)" : " (không có thiết bị trùng)"));
        }

        /// CKL + APL: thiết bị không nằm trên layer chuẩn PCCC_<hệ> (như PCCC_DAT, PCCC_RAI đặt). Co = chuyển về layer chuẩn.
        static void LopChuan()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            int sai = 0, sua = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                FileDanhMuc dm = DocDanhMuc();
                BoiCanh bc = new BoiCanh { Tr = tr, Dm = dm, Alias = DocAlias() };
                List<KeyValuePair<ObjectId, string>> ds = ChonThietBi(ed, tr, bc, "Chọn vùng kiểm layer thiết bị", true);
                List<KeyValuePair<ObjectId, string>> loi = new List<KeyValuePair<ObjectId, string>>();
                foreach (KeyValuePair<ObjectId, string> x in ds)
                {
                    VatTu v = TimMa(dm, x.Value);
                    if (v == null) continue;
                    string lop = ((BlockReference)tr.GetObject(x.Key, OpenMode.ForRead)).Layer, dung = CaiDat.TenLop(v.he);
                    if (!string.Equals(lop, dung, StringComparison.OrdinalIgnoreCase) && !string.Equals(lop, TIEN_TO_LAYER + v.he, StringComparison.OrdinalIgnoreCase)) // bản vẽ có từ trước khi đổi tên layer vẫn đúng
                        loi.Add(new KeyValuePair<ObjectId, string>(x.Key, dung));
                }
                sai = loi.Count;
                if (sai > 0)
                {
                    PromptKeywordOptions k = new PromptKeywordOptions("\n" + sai + " thiết bị sai layer. Chuyển về layer chuẩn PCCC_<hệ>?");
                    k.Keywords.Add("Co"); k.Keywords.Add("Khong");
                    k.Keywords.Default = "Khong";
                    k.AllowNone = true;
                    PromptResult kr = ed.GetKeywords(k);
                    bool doi = kr.Status == PromptStatus.OK && kr.StringResult == "Co";
                    foreach (KeyValuePair<ObjectId, string> x in loi)
                    {
                        BlockReference br = (BlockReference)tr.GetObject(x.Key, OpenMode.ForRead);
                        if (doi)
                        {
                            ObjectId lop = DamBaoLopDay(db, tr, x.Value);
                            br.UpgradeOpen();
                            br.LayerId = lop;
                            sua++;
                        }
                        else VongKiem(db, tr, br.Position, 0.5 / HeSoMet(db));
                    }
                }
                tr.Commit();
            }
            ed.WriteMessage("\n[TKPCCC] PCCC_LOPCHUAN sai=" + sai + " sua=" + sua + (sai > sua ? " (chưa sửa: khoanh đỏ trên " + LAYER_KIEM + ")" : ""));
        }

        /// AN: đánh số thiết bị đã chọn: tiền tố + số tăng dần, thứ tự theo hàng (XY: hàng trên xuống, trong hàng trái sang phải) hoặc theo cột (YX).
        /// Chữ đặt lệch lên phải điểm chèn, layer PCCC_SO.
        static void DanhSo()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            double m = HeSoMet(db), cao = LaySo(NhomKyHieu("chu"), "cao", 250) * 0.001 / m;
            int n = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BoiCanh bc = new BoiCanh { Tr = tr, Dm = DocDanhMuc(), Alias = DocAlias() };
                List<KeyValuePair<ObjectId, string>> ds = ChonThietBi(ed, tr, bc, "Chọn thiết bị cần đánh số", false);
                if (ds.Count == 0) { tr.Commit(); return; }
                PromptStringOptions to = new PromptStringOptions("\nTiền tố (vd S1-, Enter = không có): ");
                to.AllowSpaces = false;
                PromptResult tr1 = ed.GetString(to);
                if (tr1.Status != PromptStatus.OK) return;
                PromptIntegerOptions so = new PromptIntegerOptions("\nSố bắt đầu: ");
                so.DefaultValue = 1; so.UseDefaultValue = true; so.AllowNegative = false;
                PromptIntegerResult sr = ed.GetInteger(so);
                if (sr.Status != PromptStatus.OK) return;
                PromptKeywordOptions th = new PromptKeywordOptions("\nThứ tự đánh số");
                th.Keywords.Add("XY"); th.Keywords.Add("YX");
                th.Keywords.Default = "XY";
                th.AllowNone = true;
                PromptResult thr = ed.GetKeywords(th);
                if (thr.Status == PromptStatus.Cancel) return;
                bool theoCot = thr.StringResult == "YX";

                List<Point3d> ps = ds.Select(x => ((BlockReference)tr.GetObject(x.Key, OpenMode.ForRead)).Position).ToList();
                double sai = 0.3 / m; // cùng hàng (cột) khi lệch ≤ 0,3 m
                List<Point3d> thuTu = new List<Point3d>();
                if (theoCot) foreach (List<Point3d> c in Gom(ps, p => p.X, sai)) thuTu.AddRange(c.OrderByDescending(p => p.Y));
                else foreach (List<Point3d> h in Gom(ps, p => -p.Y, sai)) thuTu.AddRange(h.OrderBy(p => p.X));
                ObjectId lop = DamBaoLayer(db, tr, TIEN_TO_LAYER + "SO", 7);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                foreach (Point3d p in thuTu)
                {
                    DBText t = new DBText();
                    t.TextString = tr1.StringResult + (sr.Value + n);
                    t.Height = cao;
                    t.Position = new Point3d(p.X + cao, p.Y + cao, 0);
                    t.LayerId = lop;
                    ms.AppendEntity(t);
                    tr.AddNewlyCreatedDBObject(t, true);
                    n++;
                }
                tr.Commit();
            }
            ed.WriteMessage("\n[TKPCCC] PCCC_DANHSO n=" + n);
        }

        /// MR / SCB: xoay thêm một góc (độ) hoặc nhân tỉ lệ cho TỪNG block quanh điểm chèn của chính nó (không văng vị trí).
        static void DoiTungBlock(bool xoay)
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            PromptSelectionOptions o = new PromptSelectionOptions();
            o.MessageForAdding = "\nChọn các block: ";
            PromptSelectionResult r = ed.GetSelection(o, new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "INSERT") }));
            if (r.Status != PromptStatus.OK) return;
            PromptDoubleOptions so = new PromptDoubleOptions(xoay ? "\nGóc xoay thêm (độ, ngược chiều kim đồng hồ): " : "\nHệ số tỉ lệ (vd 2 = gấp đôi, 0,5 = một nửa): ");
            so.AllowZero = xoay; so.AllowNegative = xoay;
            PromptDoubleResult sr = ed.GetDouble(so);
            if (sr.Status != PromptStatus.OK) return;
            int n = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in r.Value.GetObjectIds())
                {
                    BlockReference br = tr.GetObject(id, OpenMode.ForWrite) as BlockReference;
                    if (br == null || br is Table) continue;
                    Matrix3d bd = xoay ? Matrix3d.Rotation(sr.Value * Math.PI / 180, Vector3d.ZAxis, br.Position) : Matrix3d.Scaling(sr.Value, br.Position);
                    br.TransformBy(bd); // biến đổi cả attribute đi kèm
                    n++;
                }
                tr.Commit();
            }
            ed.WriteMessage("\n[TKPCCC] " + (xoay ? "PCCC_XOAY n=" + n + " goc=" : "PCCC_TYLE n=" + n + " he_so=") + sr.Value.ToString(CultureInfo.InvariantCulture));
        }

        /// SB: thay block đã chọn bằng block của mã vật tư khác, giữ điểm chèn, góc, tỉ lệ, layer; attribute MA_VT (nếu có) ghi mã mới.
        static void DoiBlock()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            PromptSelectionOptions o = new PromptSelectionOptions();
            o.MessageForAdding = "\nChọn các block cần thay: ";
            PromptSelectionResult r = ed.GetSelection(o, new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "INSERT") }));
            if (r.Status != PromptStatus.OK) return;
            FileDanhMuc dm = DocDanhMuc();
            VatTu v = HoiMa(ed, dm, "block", "Mã thiết bị thay vào");
            if (v == null) return;
            bool co;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                co = ((BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead)).Has(v.ma);
                tr.Commit();
            }
            if (!co) NapVaoBanVe(doc, dm);
            int n = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                double tl;
                ObjectId moi = KL_Khoi(db, tr, v.ma, out tl);
                if (moi.IsNull) throw new System.Exception("Thư viện không có block " + v.ma);
                foreach (ObjectId id in r.Value.GetObjectIds())
                {
                    BlockReference br = tr.GetObject(id, OpenMode.ForWrite) as BlockReference;
                    if (br == null || br is Table || br.BlockTableRecord == moi) continue;
                    br.BlockTableRecord = moi;
                    Scale3d s = br.ScaleFactors;
                    if (tl != 1) br.ScaleFactors = new Scale3d(s.X * tl, s.Y * tl, s.Z * tl); // block của người dùng: to bằng block mẫu
                    foreach (ObjectId aid in br.AttributeCollection)
                    {
                        AttributeReference ar = tr.GetObject(aid, OpenMode.ForWrite) as AttributeReference;
                        if (ar != null && ar.Tag.ToUpperInvariant() == TAG_MA) ar.TextString = v.ma;
                    }
                    n++;
                }
                tr.Commit();
            }
            ed.WriteMessage("\n[TKPCCC] PCCC_DOIBLOCK n=" + n + " " + v.ma);
        }

        /// AD: dóng đường kích thước của các dim đã chọn về cùng một mốc (bấm điểm đường dim đi qua).
        static void CanDim()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            PromptSelectionOptions o = new PromptSelectionOptions();
            o.MessageForAdding = "\nChọn các kích thước cần dóng hàng: ";
            PromptSelectionResult r = ed.GetSelection(o, new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "DIMENSION") }));
            if (r.Status != PromptStatus.OK) return;
            PromptPointResult pr = ed.GetPoint("\nBấm điểm đường kích thước đi qua: ");
            if (pr.Status != PromptStatus.OK) return;
            Point3d q = pr.Value.TransformBy(ed.CurrentUserCoordinateSystem);
            int n = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in r.Value.GetObjectIds())
                {
                    Dimension d = tr.GetObject(id, OpenMode.ForWrite) as Dimension;
                    RotatedDimension rd = d as RotatedDimension;
                    AlignedDimension ad = d as AlignedDimension;
                    if (rd != null) rd.DimLinePoint = q;
                    else if (ad != null) ad.DimLinePoint = q;
                    else continue;
                    n++;
                }
                tr.Commit();
            }
            ed.WriteMessage("\n[TKPCCC] PCCC_CANDIM n=" + n);
        }

        /// DN: chuyển đoạn ống (line, polyline) đã chọn sang layer của mã ống mới (PCCC_<mã> hoặc tên người dùng đổi), như PCCC_ONG vẽ.
        /// shortcut: chưa sửa chữ nhãn DN cạnh ống (nhãn của tuyen "nhan"); khi cần thì tìm chữ trên PCCC_NHAN gần đoạn ống.
        static void DoiDn()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            PromptSelectionOptions o = new PromptSelectionOptions();
            o.MessageForAdding = "\nChọn các đoạn ống cần đổi cỡ: ";
            PromptSelectionResult r = ed.GetSelection(o, new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "LINE,LWPOLYLINE,POLYLINE,ARC") }));
            if (r.Status != PromptStatus.OK) return;
            VatTu v = HoiMa(ed, DocDanhMuc(), "tuyen", "Mã ống mới (vd ONG_DN65)");
            if (v == null) return;
            int n = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                ObjectId lop = DamBaoLopDay(db, tr, CaiDat.TenLop(v.ma));
                foreach (ObjectId id in r.Value.GetObjectIds())
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForWrite);
                    e.LayerId = lop;
                    n++;
                }
                tr.Commit();
            }
            ed.WriteMessage("\n[TKPCCC] PCCC_DOIDN n=" + n + " " + v.ma);
        }

        [CommandMethod("PCCC_THOATNAN")] public void LenhThoatNan() { Chay(ThoatNan); }

        const string LAYER_THOAT_NAN = "PCCC_THOAT_NAN";

        /// PCCC_THOATNAN: hatch gạch chéo ANSI31 (vạch cách 0,6 m) trong các polyline kín đã chọn = ĐƯỜNG THOÁT NẠN, như mặt bằng chữa cháy của bộ bản vẽ mẫu
        /// (07_CAD/01_TRI_THUC_VE/mau/hoc-ban-ve-mau-dwg.md mục 4). Layer PCCC_*: NhanVung không coi hatch này là công trình hiện hữu.
        static void ThoatNan()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            PromptSelectionOptions so = new PromptSelectionOptions();
            so.MessageForAdding = "\nChọn polyline kín vùng đường thoát nạn: ";
            PromptSelectionResult r = ed.GetSelection(so, new SelectionFilter(new TypedValue[] { new TypedValue((int)DxfCode.Start, "LWPOLYLINE") }));
            if (r.Status != PromptStatus.OK) return;
            double m = HeSoMet(db), m2 = 0;
            int n = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
                ObjectId lop = DamBaoLayer(db, tr, LAYER_THOAT_NAN, 8);
                foreach (ObjectId id in r.Value.GetObjectIds())
                {
                    Polyline pl = tr.GetObject(id, OpenMode.ForRead) as Polyline;
                    if (pl == null || !pl.Closed || pl.NumberOfVertices < 3) continue;
                    m2 += ToThoatNan(db, tr, ms, lop, pl, m);
                    n++;
                }
                tr.Commit();
            }
            ed.WriteMessage("\n[TKPCCC] PCCC_THOATNAN vung=" + n + " m2=" + Math.Round(m2, 2).ToString(CultureInfo.InvariantCulture)
                + (n == 0 ? " (không có polyline kín nào)" : " trên layer " + LAYER_THOAT_NAN));
        }

        /// Lõi chung của PCCC_THOATNAN và thao tác "thoat_nan": tô ANSI31 trong một polyline kín, trả m².
        static double ToThoatNan(Database db, Transaction tr, BlockTableRecord ms, ObjectId lop, Polyline pl, double m)
        {
            Hatch h = new Hatch();
            h.SetDatabaseDefaults(db);
            h.LayerId = lop;
            ms.AppendEntity(h);
            tr.AddNewlyCreatedDBObject(h, true);
            h.PatternScale = 0.6 / m / (db.Measurement == MeasurementValue.Metric ? 3.175 : 0.125); // vạch ANSI31 ở tỉ lệ 1: acadiso.pat cách 3,175 đơn vị, acad.pat (MEASUREMENT 0) cách 0,125
            h.SetHatchPattern(HatchPatternType.PreDefined, "ANSI31");
            h.Associative = false;
            using (ObjectIdCollection bien = new ObjectIdCollection { pl.ObjectId }) h.AppendLoop(HatchLoopTypes.Outermost, bien);
            h.EvaluateHatch(true);
            return Math.Abs(pl.Area) * m * m;
        }

        /// Thao tác "thoat_nan": tô đường thoát nạn trong polyline kín theo "h" hoặc "l" (lọc thêm bằng "hop"), hoặc "p" [[x,y],...] = vẽ đa giác mới rồi tô.
        static void OpThoatNan(GoiSpec g, Dictionary<string, object> o)
        {
            HashSet<string> h = HandleOp(o);
            string l = LayChu(o, "l", null);
            if ((h != null ? 1 : 0) + (l != null ? 1 : 0) + (Lay(o, "p") != null ? 1 : 0) != 1)
                throw new System.Exception("thoat_nan cần đúng một trong: \"h\" [handle], \"l\" (layer có polyline kín), \"p\" [[x,y],...] (đa giác mới)");
            List<Polyline> ds;
            if (h != null) ds = PlKinTheoHandle(g, "thoat_nan", h);
            else if (l != null) ds = Loc(g, l, HopOp(g, o)).OfType<Polyline>().Where(KinPl).ToList();
            else
            {
                List<Point2d> d = DsP(g, Lay(o, "p"), "p").Select(x => new Point2d(x.X, x.Y)).ToList();
                if (d.Count > 1 && d[0].GetDistanceTo(d[d.Count - 1]) < 1e-9) d.RemoveAt(d.Count - 1);
                if (d.Count > 3 && TuCat(d, 1e-6)) throw new System.Exception("thoat_nan: đa giác \"p\" tự cắt nhau, xếp lại các đỉnh theo vòng quanh");
                if (d.Count < 3 || Math.Abs(DienTichDaGiac(d)) < 1e-9) throw new System.Exception("thoat_nan: \"p\" cần ít nhất 3 điểm không thẳng hàng");
                Polyline moi = PlVung(d, DamBaoLayer(g.Db, g.Tr, LAYER_THOAT_NAN, 8));
                Them(g, moi);
                ds = new List<Polyline> { moi };
            }
            if (ds.Count == 0) throw new System.Exception("thoat_nan: layer \"" + l + "\" không có polyline kín nào" + (Lay(o, "hop") == null ? "" : " nằm trọn trong \"hop\""));
            ObjectId lop = DamBaoLayer(g.Db, g.Tr, LAYER_THOAT_NAN, 8);
            double m = HeSoMet(g.Db), m2 = 0;
            foreach (Polyline pl in ds)
            {
                m2 += ToThoatNan(g.Db, g.Tr, g.Ms, lop, pl, m);
                g.Ve++;
                MoHop(g, pl.GeometricExtents);
            }
            g.KqDoc.Add(new Dictionary<string, object> { { "gi", "thoat_nan" }, { "n", ds.Count }, { "m2", Math.Round(m2, 2) } });
        }
    }
}
