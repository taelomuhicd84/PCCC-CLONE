// Nền chung của phép tính 14, 17, 18 — dọn bản vẽ trước khi nhận vùng: tạm ẩn nét, chữ không phải công trình, đưa tên phòng trong block kiến trúc ra ngoài; xong trả lại như cũ. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.AmThanh;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC
{
    public partial class Lenh
    {
        // Quy ước nhận nền kiến trúc trong block: ở phần giữa block (bỏ LE mỗi phía) có nhiều tường hơn nét vẽ rời, trùm ít nhất PHU số nét rời; block rời từ KHOI m là khối công trình (lõi thang...), nhỏ hơn là ký hiệu; tường hai nét cách nhau DAY_MIN..DAY_MAX m
        const double TT_MP_PHU = 0.8, TT_MP_LE = 0.15, TT_MP_KHOI = 2, TT_MP_DAY_MIN = 0.05, TT_MP_DAY_MAX = 0.45;
        static readonly Regex TT_MP_LOP = new Regex(@"TUONG|WALL|(?<![A-Z])(COT|COLUMN|VACH|CUA|DOOR)(?![A-Z])"); // layer công trình theo tên, đã bỏ dấu
        static readonly Regex TT_MP_LOP_HE = new Regex(@"(?<![A-Z])(ONG|HONG[ _-]?NUOC|CUA[ _-]?GIO|DEN|LOA|CAO[ _-]?DO)(?![A-Z])"); // layer hệ thống có chữ TUONG, CUA, COT trong tên: ống vách tường, đèn gắn tường...
        static readonly Regex TT_MP_CHU_DAY = new Regex(@"\b(ZONE|LOOP) ?\d*\b|\dC? ?[xX] ?\d|MM2|mm2|mm²|^\s*L ?\d|\d ?P[aA]\b"); // ghi dây, zone, kích thước, áp suất: không phải tên phòng
        static readonly Regex TT_MP_DAY = new Regex(@"MM2|mm2|mm²|\dC ?[xX]"), TT_MP_DAY_TOI = new Regex(@"^\W*(CAP|DAY|TUYEN|TU|VE(?! SINH)|DI|DEN|TOI|LEN|XUONG(?= (TANG|PHONG|TRUC|TU)\b))\b"); // chữ ghi dây mà có nhắc tên phòng: "2C x 1.5mm2 VỀ PHÒNG TRỰC"
        static readonly Regex TT_MP_TEN_KT = new Regex(@"^P\s?\.\s?[A-Z]|\b(THANG|DEM|WC|VE SINH)\b");

        /// TT_MpMatBang trên bản vẽ đã dọn. Lỗi giữa chừng thì cả giao dịch bỏ, bản vẽ như trước.
        static MatBangMp TT_MpTang(Document doc, TT_TangHk t, double m, List<string> luuY)
        {
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                List<string> nhac = new List<string>();
                Action tra = TT_MpDon(doc.Database, tr, t.H, m, nhac);
                MatBangMp mb = TT_MpMatBang(doc, t, m, luuY);
                tra();
                tr.Commit();
                foreach (string s in nhac.Select(x => (t.Ten == "" ? "" : t.Ten + ": ") + x)) { mb.LuuY.Add(s); luuY.Add(s); }
                return mb;
            }
        }

        /// Bỏ mã gạch chân, giải font VNI như TT_HkTenPhong. Chữ TCVN3 (.VnTime) thì không giải được.
        static string TT_MpGiai(string s) { s = Regex.Replace(s, "%%[uUoO]", ""); return TT_HK_TCVN3.IsMatch(s) ? s : BoVni(s); }

        /// Chữ một dòng là tên phòng, kể cả khi ghi kèm zone, lộ, kích thước: "ZONE 2: XƯỞNG MAY", "KHO 3x4".
        static bool TT_MpLaTen(string s)
        {
            s = TT_MpGiai(s); string bot = TT_MP_CHU_DAY.Replace(s, " "), kd = ChuVn.BoDau(bot).ToUpperInvariant().Trim(' ', '-', ':', ',', '.', '/', '(', ')');
            if (s.Length > 60 || TT_MP_DAY.IsMatch(s) || bot != s && TT_MP_DAY_TOI.IsMatch(kd) || TT_HK_CHU_THICH.IsMatch(kd)) return false;
            return PhanLoaiHk.Nhom(bot) != NhomHk.ChuaRo || PhienAmThanh.LoaiTheoTen(bot).Ma != "KHAC" || TT_HK_TEN_UU_TIEN.IsMatch(kd) || TT_MP_TEN_KT.IsMatch(kd);
        }

        /// Dòng tên phòng của chữ s, bỏ qua các dòng đầu chỉ ghi zone, kích thước, số phòng; null = không phải tên phòng.
        static string TT_MpTen(string s)
        {
            string d = s.Split('\r', '\n').Select(x => x.Trim()).FirstOrDefault(x => Regex.Matches(ChuVn.BoDau(TT_MP_CHU_DAY.Replace(TT_MpGiai(x), " ")), "[A-Za-z]").Count >= 2);
            return d != null && TT_MpLaTen(d) ? d : null;
        }

        /// Ẩn thứ không phải công trình trong khung h (WCS), chép tên phòng nằm trong block ra model space vì TT_HkTenPhong chỉ đọc chữ rời. Trả hàm trả lại bản vẽ như cũ; nhac: câu nhắc người dùng.
        static Action TT_MpDon(Database db, Transaction tr, double[] h, double m, List<string> nhac)
        {
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForWrite);
            List<Entity> tat = new List<Entity>(), roi = new List<Entity>(); List<DBText> tam = new List<DBText>();
            Dictionary<Entity, double[]> hop = new Dictionary<Entity, double[]>(); HashSet<string> cuFont = new HashSet<string>();
            Action<Entity> an = e => { tr.GetObject(e.ObjectId, OpenMode.ForWrite, false, true); e.Visible = false; tat.Add(e); };
            foreach (ObjectId id in ms)
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null || !e.Visible || e is Dimension || e is Leader || e is Table || e.Layer.StartsWith("PCCC_", StringComparison.OrdinalIgnoreCase) || !GiaoHop(e, h)) continue;
                Extents3d? hb = HopBao(e); if (!hb.HasValue) continue;
                hop[e] = HopWcs(hb.Value, Matrix3d.Identity); roi.Add(e);
            }
            Func<Entity, string> chu = e => { DBText t = e as DBText; MText mt = e as MText; return t != null ? t.TextString : mt != null ? mt.Text : null; };
            Func<double[], double> dt = x => (x[2] - x[0]) * (x[3] - x[1]) * m * m;
            Predicate<string> tcvn3 = s => TT_HK_TCVN3.IsMatch(s) && s.Length <= 60 && s.Count(char.IsLetter) >= 3 && !TT_MP_CHU_DAY.IsMatch(s);
            // Nền là block có nhiều tường nhất, không phải block nhiều nét nhất: khung tên hàng trăm nét mà ruột trống
            BlockReference nen = null; List<Point2d[]> netNen = null; double tuongNen = 0;
            foreach (BlockReference b in roi.OfType<BlockReference>().Where(b => dt(hop[b]) >= 30))
            {
                NenKhoi r = new NenKhoi { Db = db, Tr = tr, M = m, Khung = h };
                DocKhoi(r, (BlockTableRecord)tr.GetObject(b.BlockTableRecord, OpenMode.ForRead), b.BlockTransform, b.Layer, 1);
                List<Point2d[]> d = TT_MpNet(r); double dai = TT_MpDaiTuong(d, hop[b], m);
                if (dai > tuongNen) { nen = b; netNen = d; tuongNen = dai; }
            }
            if (nen != null)
            {
                double[] x = hop[nen]; double noi = 1 / m;
                NenKhoi r = new NenKhoi { Db = db, Tr = tr, M = m };
                foreach (Entity e in roi.Where(e => !LopBoKhoi(r, e.Layer)))
                {
                    Hatch t = e as Hatch; Polyline p = e as Polyline; Line l = e as Line;
                    if (t != null) GomHatchKhoi(r, t, Matrix3d.Identity); else if (p != null) ThemCanhPl(r.Net, p); else if (l != null) r.Net.Add(new Point2d[] { P2K(l.StartPoint, Matrix3d.Identity), P2K(l.EndPoint, Matrix3d.Identity) });
                }
                double tuongNgoai = TT_MpDaiTuong(TT_MpNet(r), x, m);
                x = new double[] { x[0] - noi, x[1] - noi, x[2] + noi, x[3] + noi };
                List<Entity> khac = roi.FindAll(e => e != nen && !(e is BlockReference && dt(hop[e]) >= 0.25 * dt(hop[nen]))); // xref kết cấu, xref kiến trúc chồng nhau: đều là nền
                Predicate<Entity> trong = e => TT_HkTrong(x, new Point2d((hop[e][0] + hop[e][2]) / 2, (hop[e][1] + hop[e][3]) / 2));
                List<Entity> cong = khac.FindAll(e => e is Curve);
                if (tuongNen > tuongNgoai && cong.Count(e => trong(e)) >= TT_MP_PHU * cong.Count)
                {
                    HashSet<Entity> tuong = TT_MpTuongRoi(tr, khac, hop, m, netNen); int bo = 0; Dictionary<string, int> lopBo = new Dictionary<string, int>();
                    foreach (Entity e in khac)
                    {
                        string s = chu(e);
                        if (!trong(e) || tuong.Contains(e) || s != null && (TT_MpTen(s) != null || tcvn3(s) || !double.IsNaN(SoTang(s)))) continue;
                        an(e); bo++; int c; lopBo.TryGetValue(e.Layer, out c); lopBo[e.Layer] = c + 1;
                    }
                    if (bo > 0) nhac.Add("kiến trúc nằm trong block \"" + nen.Name + "\" nên " + bo + " nét, ký hiệu, chữ vẽ rời đè lên (tuyến thoát nạn, dây, ống, thiết bị; nhiều nhất ở layer " + string.Join(", ", lopBo.OrderByDescending(k => k.Value).Take(3).Select(k => k.Key + " " + k.Value))
                        + ") không tính là tường. Tường vẽ thêm bên ngoài block thì vẽ hai nét trên layer có chữ TUONG rồi quét lại.");
                }
            }
            Action<string, Point2d, double> chep = delegate(string s, Point2d p, double cao)
            {
                DBText t = new DBText { TextString = s, Height = cao, Justify = AttachmentPoint.MiddleCenter, AlignmentPoint = new Point3d(p.X, p.Y, 0) };
                t.SetDatabaseDefaults(db); t.Layer = "0"; ms.AppendEntity(t); tr.AddNewlyCreatedDBObject(t, true); t.AdjustAlignment(db); tam.Add(t);
            };
            foreach (Entity e in roi)
            {
                string s = chu(e); if (s == null || !e.Visible) continue;
                string d = TT_MpTen(s);
                if (d == null) { if (tcvn3(s)) cuFont.Add(s.Split('\r', '\n')[0].Trim()); if (TT_MP_CHU_DAY.IsMatch(s)) an(e); continue; }
                if (d == s.Split('\r', '\n')[0].Trim()) continue;       // TT_HkTenPhong chỉ đọc dòng đầu
                an(e); chep(d, new Point2d((hop[e][0] + hop[e][2]) / 2, (hop[e][1] + hop[e][3]) / 2), e is MText ? ((MText)e).TextHeight : ((DBText)e).Height);
            }
            NenKhoi n = new NenKhoi { Db = db, Tr = tr, M = m, Khung = h };
            foreach (BlockReference b in roi.OfType<BlockReference>().Where(b => b.Visible && Math.Max(hop[b][2] - hop[b][0], hop[b][3] - hop[b][1]) * m > 3.5))
                DocKhoi(n, (BlockTableRecord)tr.GetObject(b.BlockTableRecord, OpenMode.ForRead), b.BlockTransform, b.Layer, 1);
            foreach (KeyValuePair<Point2d, string> c in n.Chu)
            {
                string s = TT_MpTen(c.Value);
                if (s != null) chep(TT_MpGiai(s), c.Key, 0.3 / m); else if (tcvn3(c.Value)) cuFont.Add(c.Value.Split('\r', '\n')[0].Trim());
            }
            if (cuFont.Count > 0) nhac.Add("có chữ gõ bằng font cũ (TCVN3), máy không đọc được tên phòng: " + string.Join(", ", cuFont.Take(5)) + (cuFont.Count > 5 ? "..." : "") + ". Phòng có chữ đó đang tính như phòng chưa rõ tên: gõ lại tên ở bảng phòng.");
            return delegate { foreach (DBText t in tam) t.Erase(); foreach (Entity e in tat) e.Visible = true; };
        }

        /// Nét lẻ và cạnh khối cứng đã đọc.
        static List<Point2d[]> TT_MpNet(NenKhoi n)
        {
            List<Point2d[]> kq = new List<Point2d[]>(n.Net);
            foreach (KhoiRan k in n.Khoi) foreach (List<Point2d> v in k.Vong) ThemCanh(kq, v);
            return kq;
        }

        static void ThemCanhPl(List<Point2d[]> ds, Polyline p)
        {
            for (int i = 1; i < p.NumberOfVertices; i++) ds.Add(new Point2d[] { p.GetPoint2dAt(i - 1), p.GetPoint2dAt(i) });
            if (p.Closed && p.NumberOfVertices > 2) ds.Add(new Point2d[] { p.GetPoint2dAt(p.NumberOfVertices - 1), p.GetPoint2dAt(0) });
        }

        /// Tổng chiều dài (m) nét có nét song song cách đúng bề dày tường, ở phần giữa của hộp x: khung tên chỉ có viền và bảng chữ ở mép.
        static double TT_MpDaiTuong(List<Point2d[]> doan, double[] x, double m)
        {
            double a = TT_MP_LE * (x[2] - x[0]), b = TT_MP_LE * (x[3] - x[1]); double[] giua = { x[0] + a, x[1] + b, x[2] - a, x[3] - b };
            List<Point2d[]> ds = doan.FindAll(s => s[0].GetDistanceTo(s[1]) * m >= 0.3 && TT_HkTrong(giua, s[0] + (s[1] - s[0]) * 0.5));
            if (ds.Count < 2) return 0;
            LuoiDoan l = new LuoiDoan(ds, 1 / m); double kq = 0;
            for (int i = 0; i < ds.Count; i++)
            {
                if ((i & 255) == 0) KiemEsc();
                if (SongSong(ds, l, i, TT_MP_DAY_MAX / m, 0.3 / m).Exists(k => Math.Abs(k.Value) * m >= TT_MP_DAY_MIN)) kq += ds[i][0].GetDistanceTo(ds[i][1]) * m;
            }
            return kq;
        }

        /// Trong các đối tượng vẽ rời, cái nào là công trình: khối từ 2 m có nét trên layer công trình, block cửa; trên layer công trình thì hình kín, hatch, nét có nét song song (vẽ rời hay trong block nền) cách đúng bề dày tường.
        /// Tên layer một mình không đủ: người vẽ hay đặt tuyến thoát nạn, mũi tên lên chính layer tường.
        static HashSet<Entity> TT_MpTuongRoi(Transaction tr, List<Entity> ds, Dictionary<Entity, double[]> hop, double m, List<Point2d[]> netNen)
        {
            HashSet<Entity> kq = new HashSet<Entity>(); List<Point2d[]> doan = new List<Point2d[]>(); List<Entity> cua = new List<Entity>();
            NenKhoi n = new NenKhoi { Db = ds.Count == 0 ? null : ds[0].Database, Tr = tr, M = m };
            Predicate<string> lop = s => { s = ChuVn.BoDau(s).ToUpperInvariant(); return TT_MP_LOP.IsMatch(s) && !TT_MP_LOP_HE.IsMatch(s); };
            foreach (Entity e in ds)
            {
                BlockReference b = e as BlockReference; Polyline p = e as Polyline;
                if (b != null)
                {
                    double[] x = hop[e]; List<Entity> ruot = ((BlockTableRecord)tr.GetObject(b.BlockTableRecord, OpenMode.ForRead)).Cast<ObjectId>().Select(i => tr.GetObject(i, OpenMode.ForRead) as Entity).Where(c => c != null).ToList();
                    if (LoaiBlockKhoi(n, b) == 1 || Math.Min(x[2] - x[0], x[3] - x[1]) * m >= TT_MP_KHOI && ruot.Exists(c => lop(c.Layer))
                        || lop(b.Layer) && ruot.Exists(c => c is Hatch || c is Polyline && KinPl((Polyline)c))) kq.Add(e);
                }
                else if (!lop(e.Layer)) continue;
                else if (e is Hatch || e is Arc || p != null && KinPl(p)) kq.Add(e);
                else if (p != null) for (int i = 1; i < p.NumberOfVertices; i++) { doan.Add(new Point2d[] { p.GetPoint2dAt(i - 1), p.GetPoint2dAt(i) }); cua.Add(e); }
                else if (e is Line) { Line l = (Line)e; doan.Add(new Point2d[] { P2K(l.StartPoint, Matrix3d.Identity), P2K(l.EndPoint, Matrix3d.Identity) }); cua.Add(e); }
            }
            if (doan.Count == 0) return kq;
            doan.AddRange(netNen);                                          // nét kia của tường có thể nằm trong block
            LuoiDoan luoi = new LuoiDoan(doan, 1 / m);
            for (int i = 0; i < cua.Count; i++)
                if (doan[i][0].GetDistanceTo(doan[i][1]) > 0 && SongSong(doan, luoi, i, TT_MP_DAY_MAX / m, 0.3 / m).Exists(k => Math.Abs(k.Value) * m >= TT_MP_DAY_MIN)) kq.Add(cua[i]);
            return kq;
        }

        /// Vách trượt, vách kính vẽ một nét trên layer cửa, hai đầu chạm tường mà bộ dựng khối cứng không bắc ô ở đó: thêm vào nk.DsCua, không thì phòng tắm dính vào phòng ngủ.
        static void TT_MpVachMotNet(NenKhoi nk, double[] h)
        {
            double m = nk.M, gan = 0.02 / m; List<Point2d[]> ds = new List<Point2d[]>(); Regex cua = new Regex(@"(?<![A-Z])(CUA|DOOR|KINH|GLASS)(?![A-Z])");
            Action<BlockTableRecord, Matrix3d, int> doc = null;
            doc = (btr, xf, sau) =>
            {
                foreach (ObjectId id in btr)
                {
                    if ((++demKiem & 511) == 0) KiemEsc();
                    Entity e = nk.Tr.GetObject(id, OpenMode.ForRead) as Entity; BlockReference b = e as BlockReference; Line l = e as Line; Polyline p = e as Polyline;
                    if (e == null || !e.Visible || LopBoKhoi(nk, e.Layer) || sau == 0 && !GiaoHop(e, h)) continue;
                    if (b != null) { if (sau < SAU_TOI_DA && !(b is Table) && LoaiBlockKhoi(nk, b) == 0) doc((BlockTableRecord)nk.Tr.GetObject(b.BlockTableRecord, OpenMode.ForRead), xf * b.BlockTransform, sau + 1); continue; }
                    string lop = l == null && p == null ? "" : ChuVn.BoDau(e.Layer).ToUpperInvariant();
                    if (!cua.IsMatch(lop) || TT_MP_LOP_HE.IsMatch(lop)) continue;
                    List<Point2d[]> net = new List<Point2d[]>(); if (l != null) net.Add(new Point2d[] { new Point2d(l.StartPoint.X, l.StartPoint.Y), new Point2d(l.EndPoint.X, l.EndPoint.Y) }); else ThemCanhPl(net, p);
                    ds.AddRange(net.Select(s => s.Select(q => P2K(new Point3d(q.X, q.Y, 0), xf)).ToArray()));
                }
            };
            doc((BlockTableRecord)nk.Tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(nk.Db), OpenMode.ForRead), Matrix3d.Identity, 0);
            Func<Point2d, double, bool> cham = (q, e) => nk.Khoi.Exists(k => k.Chua(q) || GanKhoi(k, q, e)) || nk.Cau.Exists(c => CachVien(c, q) <= e);
            foreach (Point2d[] s in ds)
            {
                Vector2d u = s[1] - s[0]; Point2d g = s[0] + u * 0.5;
                if (u.Length * m < 0.6 || u.Length * m > 6 || !TT_HkTrong(h, g) || !s.All(q => cham(q, 0.06 / m))) continue; // góc tường có khi là ô cầu khép
                if (new double[] { 0.1, 0.3, 0.5, 0.7, 0.9 }.Count(t => { Point2d q = s[0] + u * t; return nk.Khoi.Exists(k => k.Chua(q) || GanKhoi(k, q, 0.1 / m)); }) > 1) continue; // chạy dọc mặt tường; một chỗ thì là tủ, hộp áp vách
                Func<Vector2d, bool> cung = v => Math.Abs(u.X * v.Y - u.Y * v.X) <= 0.1 * u.Length * v.Length;
                if (nk.Cau.Exists(c => cung(c[2] - c[1]) && (TrongDaGiac(c, g) || CachVien(c, g) * m <= 0.3) && TT_HkCuaO(nk, c) == 1) || nk.DsCua.Exists(c => cung(c[1] - c[0]) && CachDoan(c, g) * m <= 0.3)) continue; // chỗ này đã có ô cửa
                Vector2d dai = u.GetNormal() * (0.06 / m); // nét vẽ hụt lớp trát: kéo tới tường cho kín mặt
                nk.DsCua.Add(new Point2d[] { cham(s[0], gan) ? s[0] : s[0] - dai, cham(s[1], gan) ? s[1] : s[1] + dai });
            }
        }

        // ---------- soát vùng máy vừa nhận theo mặt sàn dựng từ tường, cửa ----------

        const double TT_MP_SAN_MIN = 1, TT_MP_SAN_RONG = 0.6, TT_MP_THANG_MAX = 40, TT_MP_WC_MAX = 8; // m², m, m², quy ước: mảnh sàn nhỏ hơn, hẹp hơn thì bỏ qua; mặt có bậc lớn hơn THANG_MAX không phải buồng thang; phòng không chữ lớn hơn WC_MAX không coi là buồng vệ sinh
        static readonly Regex TT_MP_KHU = new Regex(@"\b(THANG|WC|VE SINH|TOILET|GIENG|GEN|HOP|TRUC (KY THUAT|KT)|KY THUAT|THONG TANG)\b");

        static readonly Regex TT_MP_GIENG = new Regex(@"\b(THANG|GIENG)\b");

        class TT_VgMp { public List<Point2d> D; public double A; public string Ly; public List<ObjectId> Id = new List<ObjectId>(); } // Ly: lý do bộ nhận vùng bỏ, null = vùng được tính

        /// Bộ nhận vùng làm cho việc rải đầu báo nên có khi gộp hai phòng qua tường, khoét buồng thang, bỏ hẳn khúc hành lang. Ở đây dựng mặt sàn từ khối cứng + ô cửa rồi so:
        /// vùng đi xuyên tường hay cửa thì tách; mặt chỉ có một vùng nằm trong mà vùng thiếu một phần thì lấy cả mặt; mặt có vế thang là một buồng thang; sàn chưa thuộc vùng nào thì thành vùng mới.
        /// Ghi lại lên layer PCCC_VUNG, PCCC_VUNG_BO để người dùng sửa được và lần quét sau ra y như vậy.
        /// chiThem: vùng có sẵn là của người dùng, không xoá, không thay; chỉ vẽ thêm buồng thang, giếng thang chưa nằm trong vùng nào.
        static void TT_MpTheoMat(Database db, double[] h, double m, string o, List<string> luuY, bool chiThem = false)
        {
            int soCau = luuY.Count;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                NenKhoi nk = DungNenKhoi(db, tr, false, h); TT_MpVachMotNet(nk, h);
                double tol = 0.002 / m, gan = 0.02 / m;
                List<TT_VgMp> vung = TT_MpDocVung(db, tr, h, m), goc = vung.ToList();
                HashSet<KhoiRan> bac = TT_MpBac(nk);
                List<Point2d[]> netBac = TT_MpNetBac(nk, bac);
                List<List<Point2d>> cau = TT_MpCauThat(nk, bac);
                List<Point2d[]> doan = new List<Point2d[]>();
                foreach (KhoiRan k in nk.Khoi) if (!bac.Contains(k)) foreach (List<Point2d> v in k.Vong) ThemCanh(doan, v);
                foreach (List<Point2d> c in cau) ThemCanh(doan, c);
                doan.AddRange(nk.DsCua);
                doan.AddRange(TT_MpKheHo(nk, bac, tol));
                if (doan.Count < 3) return;
                // như MatTrongKhoi, trừ bậc thang và cầu giả tựa vào bậc
                Predicate<List<Point2d>> dac = v => new double[] { 0.001, 0.005 }.Select(d => DiemTrongVong(v, d / m)).All(g => nk.Khoi.Exists(k => !bac.Contains(k) && k.Chua(g)) || cau.Exists(c => TrongDaGiac(c, g)));
                List<TT_VgMp> mat = CacMat(doan, tol, 0, chiDung: true).Select(v => BoThangHang(v, tol)).Where(v => v.Count > 2).Select(v => TT_MpVg(v, m, null))
                    .Where(f => f.A >= TT_MP_SAN_MIN && RongHepNhat(f.D) * m >= TT_MP_SAN_RONG && !dac(f.D)).ToList();
                mat = mat.SelectMany(f => TT_MpCatThang(nk, f, netBac, m, tol)).ToList();
                List<List<Point2d>> mo = cau.FindAll(c => TT_HkCuaO(nk, c) != 1); // ô không chắc có cửa: coi là thông, không tách vùng ở đó
                Func<TT_VgMp, List<Point2d>, bool> ke = (f, c) => CachVong(f.D, c[1] + (c[2] - c[1]) * 0.5) <= gan || CachVong(f.D, c[3] + (c[0] - c[3]) * 0.5) <= gan;
                Func<TT_VgMp, TT_VgMp, double> chung = (a, b) => TT_MpRoi(a.D, b.D) ? 0 : DtChung(a.D, b.D) * m * m;
                Predicate<TT_VgMp> thang = f => f.A <= TT_MP_THANG_MAX && TT_MpThang(nk, f, netBac, m);
                Func<TT_VgMp, List<string>> ten = f => nk.Chu.Where(c => TrongDaGiac(f.D, c.Key)).Select(c => TT_MpTen(c.Value)).Where(s => s != null).Select(s => ChuVn.BoDau(TT_MpGiai(s)).ToUpperInvariant()).Distinct().ToList();
                HashSet<ObjectId> xoa = new HashSet<ObjectId>(); List<TT_VgMp> moi = new List<TT_VgMp>(); List<string> tach = new List<string>(), them = new List<string>();
                Action<TT_VgMp> bo = v => { vung.Remove(v); if (!moi.Remove(v)) xoa.UnionWith(v.Id); };
                Action<TT_VgMp> nap = v => { vung.Add(v); moi.Add(v); };

                Func<TT_VgMp, TT_VgMp, string> ly = (f, v) => thang(f) ? "buồng thang" : v.Ly == "buồng thang" ? null : v.Ly;
                foreach (TT_VgMp v in vung.ToList())
                {
                    KiemEsc();
                    List<TT_VgMp> trong = mat.FindAll(f => chung(f, v) >= 0.5 * f.A);
                    if (trong.Count == 0) continue;
                    int[] nhom = Enumerable.Range(0, trong.Count).ToArray();
                    foreach (List<Point2d> c in mo)
                    {
                        List<int> n = Enumerable.Range(0, trong.Count).Where(i => ke(trong[i], c) && !thang(trong[i])).ToList();
                        foreach (int i in n) { int a = nhom[i], b = nhom[n[0]]; for (int k = 0; k < nhom.Length; k++) if (nhom[k] == a) nhom[k] = b; }
                    }
                    bool lan = mat.Exists(f => !trong.Contains(f) && chung(f, v) >= 1.5 && !mo.Exists(c => ke(f, c) && trong.Exists(t => ke(t, c)))); // lấn sang mặt khác, giữa hai mặt là tường hoặc cửa
                    if (nhom.Distinct().Count() < 2 && !lan) continue;
                    bo(v); tach.Add(ToaDoGon(DiemTrongMat(v.D)));
                    foreach (IGrouping<int, TT_VgMp> g in trong.GroupBy(f => nhom[trong.IndexOf(f)]))
                    {
                        List<TT_VgMp> gf = g.ToList(); List<Point2d> d = gf[0].D; bool gon = true;
                        foreach (List<Point2d> p in gf.Skip(1).Select(f => f.D).Concat(mo.FindAll(c => gf.Count(f => ke(f, c)) > 1)).OrderBy(p => p.Count == 4 ? 0 : 1).ToList())
                        {
                            List<List<Point2d>> hop = BoolVung(d, p, BooleanOperationType.BoolUnite, tol, new HashSet<List<Point2d>>());
                            if (hop != null && hop.Count > 0) d = BoThangHang(hop.OrderByDescending(x => Math.Abs(DienTichDaGiac(x))).First(), tol); else gon = false;
                        }
                        if (gon && gf.TrueForAll(f => DtChung(f.D, d) * m * m >= 0.98 * f.A)) nap(TT_MpVg(d, m, ly(gf[0], v))); else gf.ForEach(f => nap(TT_MpVg(f.D, m, ly(f, v)))); // phép hợp hỏng: để từng mặt một vùng
                    }
                }
                int trut = 0; Func<List<Point2d>, List<List<Point2d>>> hong = c => { trut++; return new List<List<Point2d>>(); }; // phép trừ hỏng: phải nói ra, không bỏ lặng
                foreach (TT_VgMp f in mat)
                {
                    KiemEsc();
                    bool th = thang(f);
                    List<TT_VgMp> trong = vung.FindAll(v => v.A <= 1.05 * f.A && chung(v, f) >= 0.5 * v.A), cham = vung.FindAll(v => chung(v, f) > Math.Min(0.3, 0.02 * f.A));
                    double phu = cham.Sum(v => chung(v, f));
                    if (trong.Count > 0 && cham.Count == trong.Count && (th || trong.Count == 1 && f.A <= 2.5 * trong[0].A || trong.Count > 1 && phu >= 0.6 * f.A && f.A <= TT_MP_THANG_MAX && ten(f).Count < 2)) // giữa các mảnh không có tường, cửa: một phòng
                    {
                        if (trong.Count == 1 && phu >= 0.97 * f.A && (!th || trong[0].Ly != null)) continue;
                        string vi = th ? "buồng thang" : trong.Exists(v => v.Ly == null) ? null : trong[0].Ly;
                        trong.ForEach(v => bo(v)); nap(TT_MpVg(f.D, m, vi));
                        continue;
                    }
                    if (f.A - phu < TT_MP_SAN_MIN) continue;
                    List<List<Point2d>> con = new List<List<Point2d>> { f.D }; HashSet<List<Point2d>> lo = new HashSet<List<Point2d>>();
                    foreach (TT_VgMp v in cham)
                        con = con.SelectMany(c => TT_MpRoi(c, v.D) ? new List<List<Point2d>> { c } : TruVung(c, v.D, tol, lo) ?? hong(c)).Where(c => !lo.Contains(c)).ToList();
                    foreach (List<Point2d> c in con)
                    {
                        TT_VgMp v = TT_MpVg(c, m, null); if (th || thang(v)) v.Ly = "buồng thang";
                        if (v.A < TT_MP_SAN_MIN || RongHepNhat(c) * m < TT_MP_SAN_RONG || 2 * v.A / (ChuVi(c) * m) < TT_MP_SAN_RONG / 2) continue;
                        if (v.Ly == null && f.A <= 6 && !cau.Exists(q => ke(f, q)) && !nk.DsCua.Exists(s => CachVong(f.D, s[0] + (s[1] - s[0]) * 0.5) <= gan)) v.Ly = "hộp kỹ thuật: không thấy cửa vào";
                        nap(v); them.Add(SoVn.VietGon(v.A, 1) + " m² ở " + ToaDoGon(DiemTrongMat(c)));
                    }
                }

                // Lý do bỏ của bộ rải đầu báo không đúng cho ba phép tính: có tên phòng khác, là sảnh, hoặc "WC" đoán theo hình mà không có chữ và lớn hơn một buồng vệ sinh thì vẫn tính
                foreach (TT_VgMp v in vung.Where(x => x.Ly != null && x.Ly != "buồng thang").ToList())
                {
                    List<string> t = ten(v);
                    if (!t.Exists(x => !TT_MP_KHU.IsMatch(x)) && !v.Ly.StartsWith("sảnh") && !(v.Ly.Contains("WC") && t.Count == 0 && v.A > TT_MP_WC_MAX)) continue;
                    bo(v); nap(TT_MpVg(v.D, m, null));
                }
                // Cầu khép là bóng đầu tường nhìn sang tường đối diện, trong ô không có nét nào: hai bên ghép lại thành hình chữ nhật thì là một phòng, một buồng thang bị cắt đôi.
                // Ô hẹp hơn 1,5 m và hẹp hơn hẳn bề ngang phòng: lối thông giữa hai phòng, không ghép
                foreach (List<Point2d> c in cau.FindAll(q => TT_HkCuaO(nk, q) == 0))
                {
                    Point2d p1 = c[1] + (c[2] - c[1]) * 0.5, p2 = c[3] + (c[0] - c[3]) * 0.5; Vector2d u = (c[2] - c[1]).GetNormal(), w = new Vector2d(-u.Y, u.X);
                    Predicate<TT_VgMp> xet = v => v.Ly == null || v.Ly == "buồng thang"; Func<IEnumerable<Point2d>, double[]> khung = q => new double[] { q.Min(x => x.GetAsVector().DotProduct(u)), q.Min(x => x.GetAsVector().DotProduct(w)), q.Max(x => x.GetAsVector().DotProduct(u)), q.Max(x => x.GetAsVector().DotProduct(w)) };
                    Func<Point2d, TT_VgMp, TT_VgMp> tai = (q, tru) => vung.Find(v => v != tru && xet(v) && CachVong(v.D, q) <= gan) ?? vung.Find(v => v != tru && xet(v) && TrongDaGiac(v.D, q)); // ô có khi đã nằm trong một bên
                    TT_VgMp a = tai(p1, null), b = tai(p2, a); if (b == null && a != null) b = tai(p1, a);
                    if (a == null || b == null || ten(a).Concat(ten(b)).Distinct().Count() > 1) continue;
                    List<TT_VgMp> gop = new List<TT_VgMp> { a, b }; double[] k = khung(a.D.Concat(b.D)); bool th = gop.Exists(v => v.Ly != null);
                    if (th) gop.AddRange(vung.Where(v => v != a && v != b && v.Ly != null && xet(v) && v.D.All(q => { double x = q.GetAsVector().DotProduct(u), y = q.GetAsVector().DotProduct(w); return x >= k[0] - gan && x <= k[2] + gan && y >= k[1] - gan && y <= k[3] + gan; })));
                    double tong = gop.Sum(v => v.A), hopA = (k[2] - k[0]) * (k[3] - k[1]) * m * m, o1 = (c[2] - c[1]).Length;
                    if (tong < 0.85 * hopA || !th && o1 * m < 1.5 && o1 < 0.8 * (k[2] - k[0])) continue;
                    if (th && (tong > TT_MP_THANG_MAX || gop.Exists(v => v.Ly == null && (v.A > tong / 2 || ten(v).Count > 0)))) continue; // chiếu nghỉ, chiếu tới: nhỏ hơn phần có bậc, không có tên riêng
                    List<Point2d> d = a.D;
                    foreach (List<Point2d> p in new List<List<Point2d>> { c }.Concat(gop.Skip(1).Select(v => v.D))) { List<List<Point2d>> hop = d == null ? null : BoolVung(d, p, BooleanOperationType.BoolUnite, tol, new HashSet<List<Point2d>>()); d = hop == null || hop.Count == 0 ? null : BoThangHang(hop.OrderByDescending(x => Math.Abs(DienTichDaGiac(x))).First(), tol); }
                    double A = d == null ? 0 : Math.Abs(DienTichDaGiac(d)) * m * m;
                    if (A < 0.98 * tong || A < 0.93 * hopA) continue;
                    gop.ForEach(v => bo(v)); nap(TT_MpVg(d, m, th ? "buồng thang" : null));
                }
                // Bộ rải đầu báo gọi giếng thang máy áp tường ngoài là mái che: ô có tường, cửa quanh cả bốn phía thì không phải mái che
                foreach (TT_VgMp v in vung.Where(x => x.Ly != null && x.Ly.StartsWith("ngoài nhà: mái")).ToList())
                {
                    int co = 0, n = 0;
                    for (int i = 0; i < v.D.Count; i++)
                    {
                        Vector2d s = v.D[(i + 1) % v.D.Count] - v.D[i]; int k = Math.Max(1, (int)(s.Length * m / 0.1));
                        for (int j = 0; j < k; j++, n++) { Point2d q = v.D[i] + s * ((j + 0.5) / k); if (nk.Khoi.Exists(x => GanKhoi(x, q, gan) || x.Chua(q)) || cau.Exists(x => CachVong(x, q) <= gan) || nk.DsCua.Exists(x => CachDoan(x, q) <= gan)) co++; }
                    }
                    if (co < 0.95 * n) continue;
                    bo(v); nap(TT_MpVg(v.D, m, "ô kín bốn phía, chưa rõ công năng"));
                    luuY.Add(o + "ô " + SoVn.VietGon(v.A, 1) + " m² ở " + ToaDoGon(DiemTrongMat(v.D)) + " có tường, cửa cả bốn phía, máy chưa rõ là gì nên chưa tính: giếng thang máy thì ghi chữ THANG MÁY vào ô, là phòng thì đổi ranh sang layer " + LAYER_VUNG + ", rồi chạy lại.");
                }

                if (chiThem)
                {
                    luuY.RemoveRange(soCau, luuY.Count - soCau); xoa.Clear(); tach.Clear(); them.Clear(); trut = 0; List<string> nam = new List<string>();
                    moi = moi.FindAll(v =>
                    {
                        if (v.Ly != "buồng thang" && !ten(v).Exists(s => TT_MP_GIENG.IsMatch(s))) return false;
                        string cho = SoVn.VietGon(v.A, 1) + " m² ở " + ToaDoGon(DiemTrongMat(v.D));
                        if (goc.Sum(g => chung(g, v)) <= 0.05 * v.A) { them.Add(cho); return true; }
                        if (v.Ly == "buồng thang" && goc.Exists(g => g.Ly == null && chung(g, v) >= 0.5 * v.A && g.A > 1.3 * v.A)) nam.Add(cho);
                        return false;
                    });
                    if (them.Count > 0) luuY.Add(o + "vẽ thêm " + them.Count + " buồng thang, giếng thang chưa nằm trong vùng nào: " + string.Join("; ", them.Take(6)) + (them.Count > 6 ? "..." : "") + ". Vùng có sẵn trên layer " + LAYER_VUNG + " giữ nguyên.");
                    if (nam.Count > 0) luuY.Add(o + "chỗ giống buồng thang nằm chung vùng với phòng khác: " + string.Join("; ", nam.Take(6)) + (nam.Count > 6 ? "..." : "") + ". Máy không sửa vùng có sẵn: cần tăng áp buồng đó thì vẽ ranh riêng trên layer " + LAYER_VUNG + " rồi chạy lại.");
                    them.Clear();
                }
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForWrite);
                foreach (ObjectId id in xoa) tr.GetObject(id, OpenMode.ForWrite, false, true).Erase();
                ObjectId lop = DamBaoLayer(db, tr, LAYER_VUNG, MAU_VUNG);
                foreach (TT_VgMp v in moi.FindAll(x => x.Ly == null)) { Polyline pl = PlVung(v.D, lop); ms.AppendEntity(pl); tr.AddNewlyCreatedDBObject(pl, true); VungLenTren(tr, ms, pl); }
                VeVungBo(db, tr, ms, moi.FindAll(x => x.Ly != null).ConvertAll(v => new KeyValuePair<List<Point2d>, string>(v.D, v.Ly)), m);
                tr.Commit();
                Func<List<string>, string> ke6 = l => string.Join("; ", l.Take(6)) + (l.Count > 6 ? "..." : "");
                if (tach.Count > 0) luuY.Add(o + "tách " + tach.Count + " vùng bộ nhận vùng đã gộp qua tường hoặc cửa, ở " + ke6(tach) + ".");
                if (trut > 0) luuY.Add(o + trut + " chỗ sàn chưa thuộc vùng nào mà máy không cắt được ranh: xem chỗ còn trắng trên bản đồ, vẽ polyline kín trên layer " + LAYER_VUNG + ".");
                if (them.Count > 0) luuY.Add(o + "dựng thêm " + them.Count + " vùng ở chỗ sàn bộ nhận vùng bỏ sót: " + ke6(them) + ". Không phải chỗ có người đi thì bỏ ở bảng phòng.");
            }
        }

        static TT_VgMp TT_MpVg(List<Point2d> d, double m, string ly) { return new TT_VgMp { D = d, A = Math.Abs(DienTichDaGiac(d)) * m * m, Ly = ly }; }

        /// Hộp bao hai đa giác không chạm nhau.
        static bool TT_MpRoi(List<Point2d> a, List<Point2d> b)
        {
            return a.Max(q => q.X) <= b.Min(q => q.X) || b.Max(q => q.X) <= a.Min(q => q.X) || a.Max(q => q.Y) <= b.Min(q => q.Y) || b.Max(q => q.Y) <= a.Min(q => q.Y);
        }

        /// Vùng trên PCCC_VUNG và PCCC_VUNG_BO trong khung h, kèm đối tượng vẽ ra nó. Chữ lý do đặt ngay trên điểm trong của ranh, như TT_HkVungBo.
        static List<TT_VgMp> TT_MpDocVung(Database db, Transaction tr, double[] h, double m)
        {
            List<TT_VgMp> kq = new List<TT_VgMp>(); List<MText> chu = new List<MText>();
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead))
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity; if (e == null) continue;
                bool boDi = string.Equals(e.Layer, LAYER_VUNG_BO, StringComparison.OrdinalIgnoreCase); Polyline pl = e as Polyline;
                if (boDi && e is MText) chu.Add((MText)e);
                if (pl == null || !KinPl(pl) || pl.NumberOfVertices < 3 || !boDi && !string.Equals(e.Layer, LAYER_VUNG, StringComparison.OrdinalIgnoreCase)) continue;
                List<Point2d> d = DinhPl(pl);
                if (!TT_HkTrong(h, DiemTrongMat(d))) continue;
                TT_VgMp v = TT_MpVg(d, m, boDi ? "" : null); v.Id.Add(id); kq.Add(v);
            }
            foreach (TT_VgMp v in kq.Where(x => x.Ly != null))
            {
                Point2d p = DiemTrongMat(v.D);
                MText t = chu.Find(c => new Point2d(c.Location.X, c.Location.Y - c.TextHeight).GetDistanceTo(p) * m <= 0.1);
                if (t != null) { v.Ly = t.Text.Trim(); v.Id.Add(t.ObjectId); }
            }
            return kq;
        }

        /// Khe hở vẽ hụt giữa hai khối tường, tới 5 cm: nối đỉnh khối này với khối kia, không thì hai phòng dính nhau qua khe.
        static List<Point2d[]> TT_MpKheHo(NenKhoi nk, HashSet<KhoiRan> bac, double tol)
        {
            double r = 0.05 / nk.M; List<Point2d[]> kq = new List<Point2d[]>();
            foreach (KhoiRan a in nk.Khoi) foreach (KhoiRan b in nk.Khoi)
            {
                if (a == b || bac.Contains(a) || bac.Contains(b) || a.X0 > b.X1 + r || b.X0 > a.X1 + r || a.Y0 > b.Y1 + r || b.Y0 > a.Y1 + r) continue;
                foreach (Point2d p in a.Vong[0]) for (int i = 0, n = b.Vong[0].Count; i < n; i++)
                {
                    Point2d q = b.Vong[0][i]; Vector2d u = b.Vong[0][(i + 1) % n] - q; if (u.Length <= tol) continue;
                    q += u * Math.Max(0, Math.Min(1, (p - q).DotProduct(u) / u.LengthSqrd));
                    double d = p.GetDistanceTo(q); if (d > tol && d <= r) kq.Add(new Point2d[] { p, q });
                }
            }
            return kq;
        }

        /// Vế thang (từ 8 bậc liền nhau) không nằm trong vùng nào, kể cả vùng bỏ: buồng thang không khép được mặt, phải nói ra vì mọi phép tính đều thiếu nó.
        static void TT_MpThangNgoai(NenKhoi nk, List<List<Point2d>> vung, string o, MatBangMp mb)
        {
            List<Point2d> b = nk.Bac.Select(s => s[0] + (s[1] - s[0]) * 0.5).Concat(TT_MpBac(nk).Select(k => new Point2d((k.X0 + k.X1) / 2, (k.Y0 + k.Y1) / 2))).Where(p => !vung.Exists(v => TrongDaGiac(v, p)) && (nk.Khung == null || TT_HkTrong(nk.Khung, p))).ToList();
            List<string> cho = new List<string>();
            while (b.Count > 0)
            {
                List<Point2d> cum = new List<Point2d> { b[0] }; b.RemoveAt(0);
                for (int i = 0; i < cum.Count; i++) { List<Point2d> ke = b.FindAll(p => p.GetDistanceTo(cum[i]) * nk.M <= 0.4); cum.AddRange(ke); b.RemoveAll(ke.Contains); }
                if (cum.Count < 8) continue;
                Point2d giua = new Point2d(cum.Average(p => p.X), cum.Average(p => p.Y)); mb.VeNgoai.Add(new double[] { giua.X * nk.M - mb.GocX, giua.Y * nk.M - mb.GocY });
                cho.Add(cum.Count + " bậc ở " + ToaDoGon(giua));
            }
            if (cho.Count > 0) mb.LuuY.Add(o + "có vế thang nằm ngoài mọi vùng, máy chưa tính thang đó: " + string.Join("; ", cho.Take(6)) + (cho.Count > 6 ? "..." : "") + ". Là buồng thang trong nhà thì vẽ polyline kín quanh buồng trên layer " + LAYER_VUNG + ", ghi chữ BUỒNG THANG vào trong, rồi chạy lại.");
        }

        /// Nét bậc thang: nét rời và cạnh của bậc vẽ bằng ô kín.
        static List<Point2d[]> TT_MpNetBac(NenKhoi nk, HashSet<KhoiRan> bac)
        {
            List<Point2d[]> ds = new List<Point2d[]>(nk.Bac);
            foreach (KhoiRan k in bac) ThemCanh(ds, k.Vong[0]);
            return ds;
        }

        /// Ô giữa hai đầu tường, bỏ ô giả có má là bậc thang hay tay vịn.
        static List<List<Point2d>> TT_MpCauThat(NenKhoi nk, HashSet<KhoiRan> bac)
        {
            double gan = 0.02 / nk.M;
            return nk.Cau.FindAll(c => !bac.Any(k => CachVong(k.Vong[0], c[0]) <= gan && CachVong(k.Vong[0], c[1]) <= gan || CachVong(k.Vong[0], c[2]) <= gan && CachVong(k.Vong[0], c[3]) <= gan));
        }

        /// Bậc thang mà bộ dựng khối cứng đọc thành khối tường: dãy ô chữ nhật bằng nhau (OBac), khối nhỏ nằm trên vế thang.
        /// Khối ở ngay ngoài hai đầu vế, khối kề bậc đã nhận có khi là tường thật: chỉ nhận khi dày đúng bằng bậc (lệch không quá 2 cm), và ghi vào ngo.
        static HashSet<KhoiRan> TT_MpBac(NenKhoi nk, List<KhoiRan> ngo = null)
        {
            HashSet<KhoiRan> kq = OBac(nk); double e = 0.4 / nk.M, gan = 0.02 / nk.M; List<double> buoc = nk.Ve.ConvertAll(v => TT_MpBuocBac(nk, v));
            Action<KhoiRan> doan = k => { kq.Add(k); if (ngo != null) ngo.Add(k); };
            foreach (KhoiRan k in nk.Khoi)
            {
                double x = (k.X0 + k.X1) / 2, y = (k.Y0 + k.Y1) / 2;
                if (Math.Max(k.X1 - k.X0, k.Y1 - k.Y0) * nk.M > 3 || k.Loai == 2 || kq.Contains(k)) continue;
                Func<double[], double, bool> trong = (v, noi) => { double a = x * v[0] + y * v[1], t = y * v[0] - x * v[1]; return a >= v[2] && a <= v[3] && t >= v[4] - noi && t <= v[5] + noi; };
                if (nk.Ve.Exists(v => trong(v, 0))) kq.Add(k);
                else if (Enumerable.Range(0, nk.Ve.Count).Any(i => trong(nk.Ve[i], e) && Math.Abs(TT_MpKeo(k, -nk.Ve[i][1], nk.Ve[i][0]) - buoc[i]) <= gan)) doan(k);
            }
            // bậc cuối vẽ cụt: ô dày như bậc, nằm gọn trong bề ngang bậc, kề ngay bậc đã nhận
            for (bool doi = kq.Count > 0; doi;)
            {
                doi = false;
                foreach (KhoiRan k in nk.Khoi)
                {
                    double r = Math.Min(k.X1 - k.X0, k.Y1 - k.Y0) * nk.M, d = Math.Max(k.X1 - k.X0, k.Y1 - k.Y0) * nk.M;
                    if (kq.Contains(k) || r < 0.199 || r > 0.351 || d < 0.3 || d > 3 || !kq.Any(b => TT_MpNhuBac(k, b, gan) && k.Vong[0].Count(q => CachVong(b.Vong[0], q) <= gan) >= 2)) continue;
                    doan(k); doi = true; break;
                }
            }
            return kq;
        }

        /// Khối k cùng phương, cùng bề dày với bậc b và không thò ra ngoài hai đầu bậc b.
        static bool TT_MpNhuBac(KhoiRan k, KhoiRan b, double gan)
        {
            bool dung = b.X1 - b.X0 < b.Y1 - b.Y0;
            return Math.Abs(dung ? k.X1 - k.X0 - b.X1 + b.X0 : k.Y1 - k.Y0 - b.Y1 + b.Y0) <= gan && (dung ? k.Y0 >= b.Y0 - gan && k.Y1 <= b.Y1 + gan : k.X0 >= b.X0 - gan && k.X1 <= b.X1 + gan);
        }

        /// Bước bậc của vế v: khoảng giữa hai nét bậc kề nhau (số giữa của dãy); NaN = không đọc được.
        static double TT_MpBuocBac(NenKhoi nk, double[] v)
        {
            double e = 0.02 / nk.M;
            List<double> t = nk.Bac.Where(s => Math.Abs((s[1].Y - s[0].Y) * v[0] - (s[1].X - s[0].X) * v[1]) <= e).Select(s => s[0] + (s[1] - s[0]) * 0.5)
                .Where(q => { double a = q.X * v[0] + q.Y * v[1], c = q.Y * v[0] - q.X * v[1]; return a >= v[2] - e && a <= v[3] + e && c >= v[4] - e && c <= v[5] + e; }).Select(q => q.Y * v[0] - q.X * v[1]).OrderBy(c => c).ToList();
            List<double> g = Enumerable.Range(1, Math.Max(0, t.Count - 1)).Select(i => t[i] - t[i - 1]).Where(c => c * nk.M > 0.1).OrderBy(c => c).ToList();
            return g.Count == 0 ? double.NaN : g[g.Count / 2];
        }

        /// Bề dài khối k đo theo phương đơn vị (ux, uy).
        static double TT_MpKeo(KhoiRan k, double ux, double uy) { return k.Vong[0].Max(q => q.X * ux + q.Y * uy) - k.Vong[0].Min(q => q.X * ux + q.Y * uy); }

        /// Mặt có vế thang mà không phải buồng thang (vế thang thông thẳng ra hành lang): cắt theo bậc ngoài cùng nếu phía bên kia bậc là buồng thang.
        static List<TT_VgMp> TT_MpCatThang(NenKhoi nk, TT_VgMp f, List<Point2d[]> bac, double m, double tol)
        {
            List<TT_VgMp> nguyen = new List<TT_VgMp> { f };
            List<Point2d[]> b = bac.FindAll(s => s[0].GetDistanceTo(s[1]) * m >= 0.6 && TrongDaGiac(f.D, s[0] + (s[1] - s[0]) * 0.5));
            if (b.Count < 4 || f.A <= TT_MP_THANG_MAX && TT_MpThang(nk, f, bac, m)) return nguyen;
            double e = 0.1 / m, xa = 1000 / m;
            foreach (Point2d[] s in b)
            {
                Vector2d u = (s[1] - s[0]).GetNormal(), w = new Vector2d(-u.Y, u.X);
                foreach (int phia in new int[] { 1, -1 })
                {
                    if (b.Exists(x => (x[0] + (x[1] - x[0]) * 0.5 - s[0]).DotProduct(w) * phia > e)) continue;
                    Point2d p = s[0] - u * xa, q = s[0] + u * xa;
                    List<Point2d> nua = new List<Point2d> { p, q, q + w * (phia * xa), p + w * (phia * xa) };
                    List<List<Point2d>> ngoai = BoolVung(f.D, nua, BooleanOperationType.BoolIntersect, tol, new HashSet<List<Point2d>>()), trong = BoolVung(f.D, nua, BooleanOperationType.BoolSubtract, tol, new HashSet<List<Point2d>>());
                    if (ngoai == null || trong == null) continue;
                    List<TT_VgMp> manh = ngoai.Concat(trong).Select(d => TT_MpVg(d, m, null)).Where(x => x.A >= TT_MP_SAN_MIN).ToList();
                    if (manh.Count > 1 && Math.Abs(manh.Sum(x => x.A) - f.A) < 1 && manh.Exists(x => x.A <= f.A / 2 && x.A <= TT_MP_THANG_MAX && TT_MpThang(nk, x, bac, m))) return manh; // phần không bậc nhỏ hơn: chiếu nghỉ của chính buồng thang
                }
            }
            return nguyen;
        }

        /// Mặt f là buồng thang: LaBuongThang, hoặc có từ 8 nét bậc choán ít nhất 1/5 mặt (vế vẽ tới đường cắt). Mặt có tên phòng khác thì không.
        static bool TT_MpThang(NenKhoi nk, TT_VgMp f, List<Point2d[]> bac, double m)
        {
            List<Point2d> b = bac.Where(s => TrongDaGiac(f.D, s[0] + (s[1] - s[0]) * 0.5)).SelectMany(s => s).ToList();
            if (b.Count < 8) return false;
            if (nk.Chu.Where(c => TrongDaGiac(f.D, c.Key)).Select(c => TT_MpTen(c.Value)).Any(s => s != null && !Regex.IsMatch(ChuVn.BoDau(TT_MpGiai(s)).ToUpperInvariant(), @"\b(THANG|WC)\b"))) return false;
            return LaBuongThang(f.D, bac, m, false) || b.Count >= 16 && (b.Max(q => q.X) - b.Min(q => q.X)) * (b.Max(q => q.Y) - b.Min(q => q.Y)) * m * m >= 0.2 * f.A;
        }

        /// Vùng f (phòng p) không ghi tên mà chắc là buồng thang: từ 8 bậc (ô kín là một bậc), không có hình hành lang, và bậc choán từ nửa mặt hoặc vùng gọn không quá 25 m².
        static bool TT_MpChacThang(NenKhoi nk, TT_VgMp f, HashSet<KhoiRan> bac, List<Point2d[]> netBac, PhongMp p, double m)
        {
            int net = nk.Bac.Count(s => TrongDaGiac(f.D, s[0] + (s[1] - s[0]) * 0.5)), o = bac.Count(k => TrongDaGiac(f.D, new Point2d((k.X0 + k.X1) / 2, (k.Y0 + k.Y1) / 2)));
            double hop = (f.D.Max(q => q.X) - f.D.Min(q => q.X)) * (f.D.Max(q => q.Y) - f.D.Min(q => q.Y)) * m * m;
            return Math.Max(net, o) >= 8 && !TT_MpDangHanhLang(p) && (LaBuongThang(f.D, netBac, m, true) || f.A <= 25 && f.A >= 0.85 * hop); // có bản vẽ vẽ cả nét lẫn ô kín cho cùng một bậc: không cộng
        }

        /// Hành lang theo hình, kể cả chữ L, U: chỗ rộng nhất không quá 3 m, dài từ ba lần bề rộng. LaHanhLangKhoi (KhoiCung.cs) đo hộp bao nên chỉ nhận hành lang thẳng.
        static bool TT_MpDangHanhLang(PhongMp p)
        {
            double a = p.A(), cv = 0;
            for (int i = 0, j = p.Bien.Count - 1; i < p.Bien.Count; j = i++) cv += Math.Sqrt(Math.Pow(p.Bien[i][0] - p.Bien[j][0], 2) + Math.Pow(p.Bien[i][1] - p.Bien[j][1], 2));
            if (a < 6 || cv * cv < 4 * a * 16 / 3) return false;            // chữ nhật dài gấp ba: chu vi² / (4 × diện tích) = 16/3
            return TT_MpRong(p) <= 3;
        }

        /// Chỗ rộng nhất của phòng, m: đường kính vòng tròn lớn nhất lọt trong ranh, dò lưới 0,2 m.
        static double TT_MpRong(PhongMp p)
        {
            double rong = 0, x0 = p.Bien.Min(q => q[0]), x1 = p.Bien.Max(q => q[0]), y0 = p.Bien.Min(q => q[1]), y1 = p.Bien.Max(q => q[1]);
            for (double x = x0 + 0.1; x < x1; x += 0.2) for (double y = y0 + 0.1; y < y1; y += 0.2) if (p.Trong(x, y)) rong = Math.Max(rong, 2 * p.ToiRanh(x, y));
            return rong;
        }
    }
}
