// Bóc hàng loạt bản vẽ mẫu trong MỘT accoreconsole: đọc DWG bằng Database.ReadDwgFile (không mở lên, không lưu), không cần DXF, không cần plugin. C# 5.
// HM_BOC: ds.txt (mỗi dòng mã|tệp gốc trong dự án) -> boc\<mã>.json.gz + anh\<vân tay>.png.  HM_ANH: to.txt (mã|x0|y0|x1|y1|rộng px|file png|sp) -> ảnh một vùng bản vẽ.
// Thư mục làm việc ở biến HM_THU_MUC. boc.ps1 biên dịch, chạy lại khi sập. Chữ VNI, TCVN3 đổi bằng ChuVn.VeUnicode (SoVn.cs).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using Gdi = System.Drawing;

[assembly: CommandClass(typeof(HocMau.Lenh))]
namespace HocMau
{
    public class Lenh
    {
        static readonly string W = Environment.GetEnvironmentVariable("HM_THU_MUC");

        static Dictionary<string, string> Ds() // mã -> tệp gốc, bỏ tệp đã biết là hỏng
        {
            HashSet<string> hong = new HashSet<string>(File.Exists(W + "\\hong.txt") ? File.ReadAllLines(W + "\\hong.txt").Select(s => s.Split('|')[0]) : new string[0]);
            return File.ReadAllLines(W + "\\ds.txt").Select(s => s.Split('|')).Where(p => p.Length == 2 && !hong.Contains(p[0])).ToDictionary(p => p[0], p => p[1]);
        }

        [CommandMethod("HM_BOC")]
        public static void Boc()
        {
            foreach (KeyValuePair<string, string> m in Ds())
            {
                string ma = m.Key, ra = W + "\\boc\\" + ma + ".json.gz";
                if (File.Exists(ra)) continue;
                File.WriteAllText(W + "\\dang.txt", ma);
                Stopwatch dh = Stopwatch.StartNew();
                try
                {
                    string j;
                    long t1, t2;
                    using (BanVe b = new BanVe(m.Value)) { t1 = dh.ElapsedMilliseconds; j = b.Boc(W + "\\anh"); t2 = dh.ElapsedMilliseconds; }
                    using (GZipStream g = new GZipStream(File.Create(ra + ".tam"), CompressionMode.Compress))
                    {
                        byte[] by = Encoding.UTF8.GetBytes(j);
                        g.Write(by, 0, by.Length);
                    }
                    File.Move(ra + ".tam", ra);
                    File.AppendAllText(W + "\\gio.txt", ma + "|" + dh.ElapsedMilliseconds + "|mo " + t1 + "|boc " + (t2 - t1) + "\r\n");
                }
                catch (System.Exception e) { File.AppendAllText(W + "\\hong.txt", ma + "|" + e.GetType().Name + " " + e.Message.Replace("\r\n", " ") + " " + (e.StackTrace ?? "").Split('\n')[0].Trim() + "\r\n"); }
            }
            File.WriteAllText(W + "\\dang.txt", "XONG");
        }

        [CommandMethod("HM_ANH")]
        public static void Anh()
        {
            BanVe b = null; string cu = ""; Dictionary<string, string> goc = Ds();
            try
            {
                foreach (string d in File.ReadAllLines(W + "\\to.txt"))
                {
                    string[] p = d.Split('|');
                    if (p.Length < 8 || File.Exists(p[6]) || !goc.ContainsKey(p[0])) continue;
                    File.WriteAllText(W + "\\dang.txt", p[0]);
                    try
                    {
                        if (p[0] != cu) { if (b != null) b.Dispose(); b = null; cu = ""; b = new BanVe(goc[p[0]]); cu = p[0]; }
                        double[] k = p.Skip(1).Take(4).Select(s => double.Parse(s, CultureInfo.InvariantCulture)).ToArray();
                        b.Anh(k, int.Parse(p[5]), p[6], int.Parse(p[7]));
                    }
                    catch (System.Exception e) { File.AppendAllText(W + "\\hong_anh.txt", d + "|" + e.Message + "\r\n"); }
                }
            }
            finally { if (b != null) b.Dispose(); }
            File.WriteAllText(W + "\\dang.txt", "XONG");
        }
    }

    class Khoi
    {
        public int I, N, NCon, NChu, NChen;
        public string Ten, Van = "", Xref = "";
        public bool Dong, VoDanh, Nang;
        public double W, H, Gx, Gy;
        public ObjectId Id;
        public List<string> The = new List<string>(), Chu = new List<string>(), ThamSo = new List<string>();
        public bool DiVao { get { return NCon > 0 || NChu >= 3 || N > 60; } } // block là cả cụm, cả tờ: đi vào trong; ký hiệu đơn thì thôi
    }

    class Net { public List<Point3d[]> P; public bool To; public Gdi.Color Mau; }
    class ChuVe { public Point3d P; public double Cao, Goc; public string T; public int Ngang, Dung; public Gdi.Color Mau; }

    class BanVe : IDisposable
    {
        const int NET_MAX = 1500, CO_ANH = 160, DEM_MAX = 400000, GHI_MAX = 60000;
        readonly Database db; readonly Database cu; readonly Transaction tr;
        readonly Dictionary<ObjectId, Khoi> khoi = new Dictionary<ObjectId, Khoi>();
        readonly Dictionary<ObjectId, string> font = new Dictionary<ObjectId, string>();
        readonly Dictionary<string, int> lop = new Dictionary<string, int>();
        readonly Dictionary<string, Gdi.Color> mauLop = new Dictionary<string, Gdi.Color>();
        readonly Dictionary<int, SortedDictionary<string, double>> tkLop = new Dictionary<int, SortedDictionary<string, double>>();
        readonly SortedDictionary<string, int> loai = new SortedDictionary<string, int>(StringComparer.Ordinal);
        readonly StringBuilder chen = new StringBuilder(), chu = new StringBuilder(), khung = new StringBuilder();
        int dem, nChen, nChu, nKhung;

        // Không mở tệp gốc: đọc qua MỘT bản chép tạm, đọc xong xoá (chép cả bộ thì Google Drive phải chứa hai lần).
        public BanVe(string goc)
        {
            string f = Path.Combine(Path.GetTempPath(), "hocmau_tam.dwg");
            File.Copy(goc, f, true);
            cu = HostApplicationServices.WorkingDatabase;
            db = new Database(false, true);
            try
            {
                db.ReadDwgFile(f, FileOpenMode.OpenForReadAndAllShare, true, "");
                db.CloseInput(true);
                HostApplicationServices.WorkingDatabase = db;
                tr = db.TransactionManager.StartOpenCloseTransaction();
            }
            catch { HostApplicationServices.WorkingDatabase = cu; db.Dispose(); throw; }
            finally { try { File.Delete(f); } catch (IOException) { } }
        }

        public void Dispose()
        {
            HostApplicationServices.WorkingDatabase = cu;
            tr.Dispose();
            db.Dispose();
        }

        T Mo<T>(ObjectId id) where T : DBObject { return id.IsNull ? null : tr.GetObject(id, OpenMode.ForRead, false, true) as T; }

        // ---------- HM_BOC ----------

        public string Boc(string tmAnh)
        {
            BlockTable bt = Mo<BlockTable>(db.BlockTableId);
            List<BlockTableRecord> trang = new List<BlockTableRecord>();
            foreach (ObjectId id in bt)
            {
                BlockTableRecord b = Mo<BlockTableRecord>(id);
                if (b.IsLayout) trang.Add(b);
                else if (!Regex.IsMatch(b.Name, @"^\*[DX]")) DocKhoi(b, tmAnh);
            }
            List<string> ten = new List<string>();
            foreach (BlockTableRecord b in trang.OrderBy(t => t.ObjectId == bt[BlockTableRecord.ModelSpace] ? 0 : 1))
            {
                Di(b, Matrix3d.Identity, 0, ten.Count);
                Layout lo = Mo<Layout>(b.LayoutId);
                ten.Add(lo == null ? b.Name : lo.LayoutName);
            }
            foreach (Khoi k in khoi.Values.Where(k => k.Dong)) DocDong(k);
            StringBuilder s = new StringBuilder("{");
            s.Append("\"dv\":").Append((int)db.Insunits).Append(",\"trang\":[").Append(string.Join(",", ten.Select(C))).Append("],\"dem\":").Append(dem);
            s.Append(",\"loai\":{").Append(string.Join(",", loai.Select(p => C(p.Key) + ":" + p.Value))).Append("},\"lop\":[");
            List<string> ds = new List<string>();
            LayerTable lt = Mo<LayerTable>(db.LayerTableId);
            foreach (KeyValuePair<string, int> p in lop.OrderBy(p => p.Value))
            {
                string mau = "0", net = "", day = "0", co = "";
                if (lt.Has(p.Key))
                {
                    LayerTableRecord l = Mo<LayerTableRecord>(lt[p.Key]);
                    LinetypeTableRecord n = Mo<LinetypeTableRecord>(l.LinetypeObjectId);
                    mau = l.Color.IsByAci ? l.Color.ColorIndex.ToString() : C("#" + (l.Color.ColorValue.ToArgb() & 0xFFFFFF).ToString("X6"));
                    net = n == null ? "" : n.Name; day = ((int)l.LineWeight).ToString(); co = (l.IsOff ? "T" : "") + (l.IsFrozen ? "D" : "") + (l.IsPlottable ? "" : "K");
                }
                SortedDictionary<string, double> tk;
                string t = tkLop.TryGetValue(p.Value, out tk) ? string.Join(",", tk.Select(q => C(q.Key) + ":" + So(q.Value))) : "";
                ds.Add("[" + C(p.Key) + "," + mau + "," + C(net) + "," + day + "," + C(co) + ",{" + t + "}]");
            }
            s.Append(string.Join(",", ds)).Append("],\"khoi\":[");
            s.Append(string.Join(",", khoi.Values.OrderBy(k => k.I).Select(k => "[" + string.Join(",", new[] { C(k.Ten), (k.Dong ? 1 : 0) + (k.VoDanh ? 2 : 0) + (k.Nang ? 4 : 0) + "", k.N + "", k.NChen + "",
                So(k.W), So(k.H), So(k.Gx), So(k.Gy), C(k.Van), Ds(k.The), Ds(k.Chu), Ds(k.ThamSo), C(k.Xref) }) + "]")));
            s.Append("],\"chen\":[").Append(chen).Append("],\"chu\":[").Append(chu).Append("],\"khung\":[").Append(khung).Append("]}");
            return s.ToString();
        }

        static string So(double x) { return double.IsNaN(x) || double.IsInfinity(x) ? "0" : x.ToString("0.####", CultureInfo.InvariantCulture); }
        static string Ds(List<string> d) { return "[" + string.Join(",", d.Select(C)) + "]"; }
        static string C(string s)
        {
            StringBuilder b = new StringBuilder("\"");
            foreach (char c in s ?? "")
                if (c == '"' || c == '\\') b.Append('\\').Append(c);
                else if (c < 32 || char.IsSurrogate(c)) b.Append(' ');
                else b.Append(c);
            return b.Append('"').ToString();
        }

        Khoi DocKhoi(BlockTableRecord b, string tmAnh)
        {
            Khoi k;
            if (khoi.TryGetValue(b.ObjectId, out k)) return k;
            k = new Khoi { I = khoi.Count, Id = b.ObjectId, Ten = b.Name, Dong = b.IsDynamicBlock, VoDanh = b.IsAnonymous };
            khoi[b.ObjectId] = k;
            if (b.IsFromExternalReference || b.IsFromOverlayReference) { k.Xref = b.PathName ?? "?"; return k; }
            foreach (ObjectId id in b)
            {
                k.N++;
                if (k.N > 20000) { k.Nang = true; return k; }
                string l = id.ObjectClass.DxfName ?? "";
                if (l == "INSERT") k.NCon++;
                else if (l == "ATTDEF")
                {
                    AttributeDefinition a = Mo<AttributeDefinition>(id);
                    if (a != null && k.The.Count < 20) k.The.Add(a.Tag + "=" + Cat(ChuCua(a), 40));
                }
                else if (l == "TEXT" || l == "MTEXT")
                {
                    k.NChu++;
                    if (k.Chu.Count < 12) k.Chu.Add(Cat(ChuCua(Mo<Entity>(id)), 60));
                }
            }
            List<Net> net = new List<Net>(); List<ChuVe> cv = new List<ChuVe>();
            k.Nang = !Gom(b, Matrix3d.Identity, 0, Gdi.Color.Black, null, net, cv, null);
            if (k.Nang) return k;
            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            foreach (Point3d p in net.SelectMany(n => n.P).SelectMany(v => v)) { x0 = Math.Min(x0, p.X); y0 = Math.Min(y0, p.Y); x1 = Math.Max(x1, p.X); y1 = Math.Max(y1, p.Y); }
            if (x1 < x0) return k; // chỉ có chữ hoặc rỗng
            k.W = x1 - x0; k.H = y1 - y0; k.Gx = b.Origin.X - x0; k.Gy = b.Origin.Y - y0;
            double co = Math.Max(k.W, k.H);
            if (!(co > 1e-9) || co > 1e9) return k;
            k.Van = Van(net, cv, x0, y0, co);
            string f = tmAnh + "\\" + k.Van + ".png";
            if (!File.Exists(f)) VeAnh(net, cv, x0, y0, x1, y1, CO_ANH, CO_ANH, 6, f);
            return k;
        }

        /// Vân tay hình: không theo cỡ vẽ, điểm chèn, tên, layer, màu. Khác nhau chút ít thì ra vân tay khác: gộp tiếp bằng so ảnh (gom.py).
        static string Van(List<Net> net, List<ChuVe> cv, double x0, double y0, double co)
        {
            Func<Point3d, string> q = p => (int)Math.Round((p.X - x0) / co * 32) + "," + (int)Math.Round((p.Y - y0) / co * 32);
            List<string> d = new List<string>();
            foreach (Net n in net) foreach (Point3d[] v in n.P) d.Add((n.To ? "T" : "N") + Math.Min(v.Length, 9) + ":" + q(v[0]) + ":" + q(v[v.Length / 2]) + ":" + q(v[v.Length - 1]));
            foreach (ChuVe c in cv) d.Add("C" + c.T.ToUpperInvariant());
            d.Sort(StringComparer.Ordinal);
            using (SHA1 b = SHA1.Create()) return BitConverter.ToString(b.ComputeHash(Encoding.UTF8.GetBytes(string.Join(";", d))), 0, 8).Replace("-", "");
        }

        int Lop(string ten)
        {
            int i;
            if (!lop.TryGetValue(ten, out i)) lop[ten] = i = lop.Count;
            return i;
        }

        void TkLop(int l, string k, double v)
        {
            SortedDictionary<string, double> t;
            if (!tkLop.TryGetValue(l, out t)) tkLop[l] = t = new SortedDictionary<string, double>(StringComparer.Ordinal);
            double c; t.TryGetValue(k, out c); t[k] = c + v;
        }

        /// Đi qua mọi đối tượng của một trang; block là cả cụm thì đi vào trong để lấy ký hiệu, chữ, khung nằm bên trong (toạ độ bản vẽ).
        void Di(BlockTableRecord b, Matrix3d m, int sau, int sp)
        {
            foreach (ObjectId id in b)
            {
                if (++dem > DEM_MAX && sau > 0) return; // quá trần: đối tượng nằm thẳng trên trang vẫn đọc đủ
                Entity e;
                try { e = Mo<Entity>(id); } catch (Autodesk.AutoCAD.Runtime.Exception) { continue; }
                if (e == null || !e.Visible) continue;
                string l = id.ObjectClass.DxfName ?? "?";
                int n; loai.TryGetValue(l, out n); loai[l] = n + 1;
                int lo = Lop(e.Layer);
                TkLop(lo, l, 1);
                try
                {
                    BlockReference br = e as BlockReference;
                    Curve c = e as Curve;
                    if (br != null) Chen(br, m, sau, sp, lo);
                    else if (e is DBText || e is MText) GhiChu(e, m, lo, sp);
                    else if (e is MLeader) { MLeader ml = (MLeader)e; if (ml.ContentType == ContentType.MTextContent && ml.MText != null) GhiChu(ml.MText, m, lo, sp); }
                    else if (c != null && !(c is Xline) && !(c is Ray))
                    {
                        TkLop(lo, "dai", c.GetDistanceAtParameter(c.EndParam) * m.GetScale());
                        Polyline pl = c as Polyline;
                        if (pl != null && pl.NumberOfVertices >= 4 && pl.NumberOfVertices <= 5 && !pl.HasBulges && nKhung < 3000) GhiKhung(pl, m, sp);
                    }
                }
                catch (Autodesk.AutoCAD.Runtime.Exception) { } // đối tượng hỏng, proxy: bỏ qua, chỉ tính số lượng
            }
        }

        void Chen(BlockReference br, Matrix3d m, int sau, int sp, int lo)
        {
            BlockTableRecord hinh = Mo<BlockTableRecord>(br.BlockTableRecord);
            Khoi kh, goc;
            if (!khoi.TryGetValue(br.BlockTableRecord, out kh)) return; // *D, *X
            goc = br.IsDynamicBlock && khoi.TryGetValue(br.DynamicBlockTableRecord, out goc) ? goc : kh;
            goc.NChen++; if (kh != goc) kh.NChen++;
            Matrix3d mm = m * br.BlockTransform;
            if (nChen < GHI_MAX)
            {
                Point3d p = br.Position.TransformBy(m);
                Vector3d vx = Vector3d.XAxis.TransformBy(mm), vy = Vector3d.YAxis.TransformBy(mm);
                double sy = vy.Length * (vx.X * vy.Y - vx.Y * vy.X < 0 ? -1 : 1);
                List<string> a = new List<string>();
                foreach (ObjectId id in br.AttributeCollection)
                {
                    AttributeReference at = Mo<AttributeReference>(id);
                    if (at != null && a.Count < 8 && ChuCua(at) != "") a.Add(at.Tag + "=" + Cat(ChuCua(at), 40));
                }
                if (nChen++ > 0) chen.Append(',');
                chen.Append('[').Append(goc.I).Append(',').Append(So(p.X)).Append(',').Append(So(p.Y)).Append(',').Append(So(vx.Length)).Append(',').Append(So(sy)).Append(',')
                    .Append(So(Math.Atan2(vx.Y, vx.X) * 180 / Math.PI)).Append(',').Append(lo).Append(',').Append(sp).Append(',').Append(sau).Append(',').Append(kh == goc ? -1 : kh.I);
                if (a.Count > 0) chen.Append(',').Append(C(string.Join(";", a)));
                chen.Append(']');
            }
            if (sau < 5 && kh.Xref == "" && kh.DiVao && kh.NChen <= 50) Di(hinh, mm, sau + 1, sp); // chèn quá 50 lần là ký hiệu có block con, không phải cụm hay tờ
        }

        void GhiChu(Entity e, Matrix3d m, int lo, int sp)
        {
            string t = Cat(ChuCua(e), 400);
            if (t == "" || nChu >= GHI_MAX) return;
            MText mt = e as MText; DBText dt = e as DBText;
            double k = Vector3d.YAxis.TransformBy(m).Length, goc = mt != null ? mt.Rotation : dt.Rotation;
            Point3d p;
            try { Extents3d x = e.GeometricExtents; p = new Point3d(x.MinPoint.X, (x.MinPoint.Y + x.MaxPoint.Y) / 2, 0); } // mép trái, giữa dòng: để ghép với ký hiệu cùng hàng
            catch (Autodesk.AutoCAD.Runtime.Exception) { p = mt != null ? mt.Location : dt.Position; }
            p = p.TransformBy(m);
            if (nChu++ > 0) chu.Append(',');
            chu.Append('[').Append(So(p.X)).Append(',').Append(So(p.Y)).Append(',').Append(So((mt != null ? mt.TextHeight : dt.Height) * k)).Append(',').Append(So(goc * 180 / Math.PI)).Append(',')
                .Append(lo).Append(',').Append(sp).Append(',').Append(C(t)).Append(']');
        }

        void GhiKhung(Polyline pl, Matrix3d m, int sp)
        {
            Point3d[] p = Enumerable.Range(0, pl.NumberOfVertices).Select(i => pl.GetPoint3dAt(i).TransformBy(m)).ToArray();
            if (p.Length == 5 ? p[0].DistanceTo(p[4]) > 1e-3 * p[0].DistanceTo(p[2]) : !pl.Closed) return;
            double x0 = p.Min(q => q.X), y0 = p.Min(q => q.Y), x1 = p.Max(q => q.X), y1 = p.Max(q => q.Y), s = 1e-3 * Math.Max(x1 - x0, y1 - y0);
            if (Math.Min(x1 - x0, y1 - y0) < 50 * s || p.Any(q => Math.Min(q.X - x0, x1 - q.X) > s || Math.Min(q.Y - y0, y1 - q.Y) > s)) return;
            if (nKhung++ > 0) khung.Append(',');
            khung.Append('[').Append(So(x0)).Append(',').Append(So(y0)).Append(',').Append(So(x1)).Append(',').Append(So(y1)).Append(',').Append(sp).Append(']');
        }

        /// Trạng thái nhìn thấy và tên tham số của block động, đọc từ một lượt chèn (không có lượt chèn nào thì để trống).
        void DocDong(Khoi k)
        {
            try
            {
                BlockTableRecord b = Mo<BlockTableRecord>(k.Id);
                ObjectIdCollection ds = b.GetBlockReferenceIds(true, false);
                BlockReference br = ds.Count > 0 ? Mo<BlockReference>(ds[0]) : null;
                if (br == null)
                    foreach (ObjectId v in b.GetAnonymousBlockIds())
                    {
                        BlockTableRecord an = Mo<BlockTableRecord>(v);
                        ObjectIdCollection d2 = an == null ? null : an.GetBlockReferenceIds(true, false);
                        if (d2 != null && d2.Count > 0) { br = Mo<BlockReference>(d2[0]); break; }
                    }
                if (br == null) return;
                foreach (DynamicBlockReferenceProperty p in br.DynamicBlockReferencePropertyCollection)
                {
                    if (k.ThamSo.Count >= 20 || p.PropertyName == "Origin") continue;
                    object[] v = p.GetAllowedValues();
                    k.ThamSo.Add(p.PropertyName + (v.Length > 0 ? "=" + string.Join("/", v.Take(24).Select(o => Cat(Convert.ToString(o, CultureInfo.InvariantCulture), 30))) : ""));
                }
            }
            catch (Autodesk.AutoCAD.Runtime.Exception) { }
        }

        // ---------- Chữ ----------

        static string Cat(string s, int n) { s = Regex.Replace(s, @"\s+", " ").Trim(); return s.Length > n ? s.Substring(0, n) : s; }

        string ChuCua(Entity e)
        {
            MText mt = e as MText; DBText dt = e as DBText;
            if (mt == null && dt == null) return "";
            ObjectId kieu = mt != null ? mt.TextStyleId : dt.TextStyleId;
            string f;
            if (!font.TryGetValue(kieu, out f))
            {
                TextStyleTableRecord s = Mo<TextStyleTableRecord>(kieu);
                f = s == null ? "" : string.IsNullOrEmpty(s.Font.TypeFace) ? Path.GetFileName(s.FileName ?? "") : s.Font.TypeFace;
                font[kieu] = f;
            }
            if (mt != null)
            {
                Match r = Regex.Match(mt.Contents, @"\\[fF]([^|;]+)");
                return TKPCCC.TinhToan.ChuVn.VeUnicode(mt.Text, r.Success ? r.Groups[1].Value : f);
            }
            string t = Regex.Replace(Regex.Replace(dt.TextString ?? "", "%%[uUoOkK]", ""), "%%[cC]", "Ø").Replace("%%d", "°").Replace("%%D", "°").Replace("%%p", "±").Replace("%%P", "±");
            return TKPCCC.TinhToan.ChuVn.VeUnicode(t, f);
        }

        // ---------- Vẽ ảnh ----------

        /// Gom nét theo thứ tự vẽ. false = quá nhiều nét (khung == null). khung: chỉ lấy đối tượng chạm vùng {x0,y0,x1,y1}.
        bool Gom(BlockTableRecord b, Matrix3d m, int sau, Gdi.Color mauCha, Gdi.Color? lopCha, List<Net> net, List<ChuVe> cv, double[] vung)
        {
            if (b == null) return true; // lượt chèn trỏ tới khối đã mất
            foreach (ObjectId id in b)
            {
                if (vung == null && net.Count + cv.Count > NET_MAX) return false;
                Entity e;
                try { e = Mo<Entity>(id); } catch (Autodesk.AutoCAD.Runtime.Exception) { continue; }
                if (e == null || !e.Visible) continue;
                AttributeDefinition ad = e as AttributeDefinition;
                if (ad != null && (ad.Invisible || sau > 0)) continue; // block con: thuộc tính vẽ theo lượt chèn
                if (vung != null)
                {
                    LayerTableRecord lt = Mo<LayerTableRecord>(e.LayerId);
                    if (lt.IsOff || lt.IsFrozen) continue;
                    try
                    {
                        Extents3d x = e.GeometricExtents; x.TransformBy(m);
                        if (x.MaxPoint.X < vung[0] || x.MinPoint.X > vung[2] || x.MaxPoint.Y < vung[1] || x.MinPoint.Y > vung[3]) continue;
                    }
                    catch (Autodesk.AutoCAD.Runtime.Exception) { }
                }
                Gdi.Color mau = Mau(e, mauCha, lopCha);
                try
                {
                    Curve c = e as Curve; BlockReference br = e as BlockReference; Solid so = e as Solid; Hatch ha = e as Hatch;
                    if (c is Xline || c is Ray) continue;
                    if (c != null) net.Add(new Net { P = new List<Point3d[]> { LayDiem(c).Select(p => p.TransformBy(m)).ToArray() }, Mau = mau });
                    else if (so != null) net.Add(new Net { P = new List<Point3d[]> { new short[] { 0, 1, 3, 2 }.Select(i => so.GetPointAt(i).TransformBy(m)).ToArray() }, Mau = mau, To = true });
                    else if (ha != null) GomHatch(ha, m, mau, net);
                    else if (br != null && sau < 6)
                    {
                        BlockTableRecord con = Mo<BlockTableRecord>(br.BlockTableRecord);
                        Gdi.Color lp = e.Layer == "0" && lopCha.HasValue ? lopCha.Value : MauLop(e.Layer);
                        if (!Gom(con, m * br.BlockTransform, sau + 1, mau, lp, net, cv, vung)) return false;
                        foreach (ObjectId a in br.AttributeCollection)
                        {
                            AttributeReference at = Mo<AttributeReference>(a);
                            if (at != null && !at.Invisible && at.Visible) ThemChu(at, m, Mau(at, mau, lp), cv);
                        }
                    }
                    else if (e is DBText || e is MText) ThemChu(e, m, mau, cv);
                    else if (vung != null && e is Dimension) { BlockTableRecord d = Mo<BlockTableRecord>(((Dimension)e).DimBlockId); if (d != null) Gom(d, m, sau + 1, mau, lopCha, net, cv, vung); }
                    else if (vung != null && e is MLeader)
                    {
                        using (DBObjectCollection o = new DBObjectCollection())
                        {
                            e.Explode(o);
                            foreach (DBObject x in o)
                            {
                                Curve xc = x as Curve;
                                if (xc != null) net.Add(new Net { P = new List<Point3d[]> { LayDiem(xc).Select(p => p.TransformBy(m)).ToArray() }, Mau = mau });
                                else if (x is MText) ThemChu((MText)x, m, mau, cv);
                                x.Dispose();
                            }
                        }
                    }
                }
                catch (Autodesk.AutoCAD.Runtime.Exception) { } // nét lạ: bỏ qua, ảnh chỉ để nhìn
            }
            return true;
        }

        static IEnumerable<Point3d> LayDiem(Curve c)
        {
            Polyline pl = c as Polyline;
            if (c is Line) return new[] { c.StartPoint, c.EndPoint };
            if (pl != null && !pl.HasBulges)
            {
                List<Point3d> d = Enumerable.Range(0, pl.NumberOfVertices).Select(i => pl.GetPoint3dAt(i)).ToList();
                if (pl.Closed) d.Add(d[0]);
                if (d.Count < 2) d.Add(d[0]);
                return d;
            }
            int n = pl != null ? Math.Min(600, 8 * Math.Max(1, pl.NumberOfVertices - (pl.Closed ? 0 : 1))) : 32;
            double t0 = c.StartParam, t1 = c.EndParam;
            return Enumerable.Range(0, n + 1).Select(i => c.GetPointAtParameter(t0 + (t1 - t0) * i / n)).ToArray();
        }

        static void GomHatch(Hatch ha, Matrix3d m, Gdi.Color mau, List<Net> net)
        {
            List<Point3d[]> vong = new List<Point3d[]>();
            for (int i = 0; i < ha.NumberOfLoops; i++)
            {
                HatchLoop lp = ha.GetLoopAt(i);
                List<Point2d> p = new List<Point2d>();
                if (lp.IsPolyline) foreach (BulgeVertex v in lp.Polyline) p.Add(v.Vertex);
                else foreach (Curve2d c in lp.Curves) p.AddRange(c.GetSamplePoints(c is LineSegment2d ? 2 : 24));
                if (p.Count > 1) vong.Add(p.Select(q => new Point3d(q.X, q.Y, 0).TransformBy(m)).ToArray());
            }
            bool dac = ha.PatternType == HatchPatternType.PreDefined && string.Equals(ha.PatternName, "SOLID", StringComparison.OrdinalIgnoreCase);
            if (vong.Count > 0) net.Add(new Net { P = vong, Mau = mau, To = dac });
        }

        void ThemChu(Entity e, Matrix3d m, Gdi.Color mau, List<ChuVe> cv)
        {
            string t = ChuCua(e);
            AttributeDefinition ad = e as AttributeDefinition;
            if (t == "" && ad != null) t = ad.Tag;
            if (t == "") return;
            MText mt = e as MText; DBText dt = e as DBText;
            Vector3d vy = Vector3d.YAxis.TransformBy(m), vx = Vector3d.XAxis.TransformBy(m);
            int a = mt != null ? (int)mt.Attachment - 1 : 6, ng = a % 3, du = a / 3;
            Point3d p = mt != null ? mt.Location : dt.Position;
            if (dt != null && dt.Justify != AttachmentPoint.BaseLeft && dt.Justify != AttachmentPoint.BaseAlign && dt.Justify != AttachmentPoint.BaseFit)
            {
                p = dt.AlignmentPoint;
                string j = dt.Justify.ToString();
                ng = j.EndsWith("Center") || j.EndsWith("Mid") ? 1 : j.EndsWith("Right") ? 2 : 0;
                du = j.StartsWith("Top") ? 0 : j.StartsWith("Middle") ? 1 : 2;
            }
            cv.Add(new ChuVe { P = p.TransformBy(m), Cao = (mt != null ? mt.TextHeight : dt.Height) * vy.Length, Goc = (mt != null ? mt.Rotation : dt.Rotation) + Math.Atan2(vx.Y, vx.X), T = t, Ngang = ng, Dung = du, Mau = mau });
        }

        Gdi.Color MauLop(string l)
        {
            Gdi.Color c;
            if (mauLop.TryGetValue(l, out c)) return c;
            LayerTable lt = Mo<LayerTable>(db.LayerTableId);
            return mauLop[l] = lt.Has(l) ? Rgb(Mo<LayerTableRecord>(lt[l]).Color) : Gdi.Color.Black;
        }

        static Gdi.Color Rgb(Autodesk.AutoCAD.Colors.Color c)
        {
            if (c.IsByAci && (c.ColorIndex == 7 || c.ColorIndex == 255)) return Gdi.Color.Black;
            Gdi.Color v = c.IsByAci || c.IsByColor ? Gdi.Color.FromArgb(255, c.ColorValue) : Gdi.Color.Black;
            double s = 0.3 * v.R + 0.59 * v.G + 0.11 * v.B, k = s > 150 ? 150 / s : 1; // nền trắng: vàng, cyan làm tối cho thấy nét
            return Gdi.Color.FromArgb((int)(v.R * k), (int)(v.G * k), (int)(v.B * k));
        }

        Gdi.Color Mau(Entity e, Gdi.Color cha, Gdi.Color? lopCha)
        {
            if (e.Color.IsByBlock) return cha;
            if (e.Color.IsByLayer) return e.Layer == "0" && lopCha.HasValue ? lopCha.Value : MauLop(e.Layer);
            return Rgb(e.Color);
        }

        public void Anh(double[] k, int rong, string file, int sp)
        {
            BlockTable bt = Mo<BlockTable>(db.BlockTableId);
            List<BlockTableRecord> trang = new List<BlockTableRecord>();
            foreach (ObjectId id in bt) { BlockTableRecord b = Mo<BlockTableRecord>(id); if (b.IsLayout) trang.Add(b); }
            List<Net> net = new List<Net>(); List<ChuVe> cv = new List<ChuVe>();
            Gom(trang.OrderBy(t => t.ObjectId == bt[BlockTableRecord.ModelSpace] ? 0 : 1).ElementAt(sp), Matrix3d.Identity, 0, Gdi.Color.Black, null, net, cv, k);
            VeAnh(net, cv, k[0], k[1], k[2], k[3], rong, Math.Max(40, (int)(rong * (k[3] - k[1]) / (k[2] - k[0]))), 0, file);
        }

        static void VeAnh(List<Net> net, List<ChuVe> cv, double x0, double y0, double x1, double y1, int w, int h, int le, string file)
        {
            using (Gdi.Bitmap bmp = new Gdi.Bitmap(w, h))
            using (Gdi.Graphics g = Gdi.Graphics.FromImage(bmp))
            {
                g.Clear(Gdi.Color.White);
                g.SmoothingMode = Gdi.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = Gdi.Text.TextRenderingHint.AntiAlias;
                double k = Math.Min((w - 2 * le) / Math.Max(x1 - x0, 1e-9), (h - 2 * le) / Math.Max(y1 - y0, 1e-9)), ox = (w - (x1 - x0) * k) / 2, oy = (h - (y1 - y0) * k) / 2;
                Func<Point3d, Gdi.PointF> doi = p => new Gdi.PointF((float)Math.Max(-2e5, Math.Min(2e5, ox + (p.X - x0) * k)), (float)Math.Max(-2e5, Math.Min(2e5, h - oy - (p.Y - y0) * k)));
                foreach (Net n in net)
                    try
                    {
                        if (n.To)
                            using (Gdi.Drawing2D.GraphicsPath gp = new Gdi.Drawing2D.GraphicsPath(Gdi.Drawing2D.FillMode.Alternate))
                            using (Gdi.SolidBrush bt = new Gdi.SolidBrush(n.Mau))
                            {
                                foreach (Point3d[] v in n.P) if (v.Length > 2) gp.AddPolygon(v.Select(doi).ToArray());
                                g.FillPath(bt, gp);
                            }
                        else
                            using (Gdi.Pen but = new Gdi.Pen(n.Mau, 1.3f)) foreach (Point3d[] v in n.P) g.DrawLines(but, v.Select(doi).ToArray());
                    }
                    catch (System.Exception) { } // GDI chê toạ độ quá lớn
                foreach (ChuVe c in cv)
                {
                    float cao = (float)(c.Cao * k * 1.35);
                    if (cao < 3 || cao > 4 * h) continue;
                    using (Gdi.Font f = new Gdi.Font("Arial", cao, Gdi.GraphicsUnit.Pixel))
                    using (Gdi.StringFormat sf = new Gdi.StringFormat(Gdi.StringFormat.GenericTypographic))
                    using (Gdi.SolidBrush bc = new Gdi.SolidBrush(c.Mau))
                    {
                        sf.Alignment = (Gdi.StringAlignment)c.Ngang; sf.LineAlignment = (Gdi.StringAlignment)c.Dung;
                        Gdi.PointF p = doi(c.P);
                        Gdi.Drawing2D.GraphicsState s = g.Save();
                        g.TranslateTransform(p.X, p.Y); g.RotateTransform((float)(-c.Goc * 180 / Math.PI));
                        g.DrawString(c.T, f, bc, 0, c.Dung == 2 ? 0.212f * cao : c.Dung == 0 ? -0.19f * cao : 0, sf); // CAD canh theo chân và đỉnh chữ hoa, GDI canh theo cả ô dòng
                        g.Restore(s);
                    }
                }
                bmp.Save(file, Gdi.Imaging.ImageFormat.Png);
            }
        }
    }
}
