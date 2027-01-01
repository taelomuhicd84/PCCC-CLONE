// Thao tác spec "chen" và "doc" gi:"thu_vien": chèn mọi block có trong các tệp thư viện bằng tên, liệt kê block để biết có gì mà chèn. C# 5.
// Thư viện chỉ đọc. Block vẽ theo mm; bản vẽ đã có định nghĩa cùng tên thì dùng bản đó (người dùng có thể đã sửa).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;

namespace TKPCCC
{
    public partial class Lenh
    {
        // Thứ tự = ưu tiên khi trùng tên: PCCC_Blocks.dwg trước vì PCCC_DONG.dwg lồng lại chính các block đó.
        static readonly string[] CHEN_TEP = { "PCCC_Blocks.dwg", "PCCC_DONG.dwg", "PCCC_SUU_TAM.dwg", "ONG_GIO.dwg" };

        /// Tệp thư viện đang có trên máy: repo (qua nguon_vat_tu.txt), không có thì cạnh DLL; ONG_GIO.dwg ở 02_ONG_GIO hoặc thư mục dữ liệu tính toán. tu = chỉ một tệp.
        static List<string> Chen_Tep(string tu)
        {
            List<string> kq = new List<string>();
            foreach (string t in CHEN_TEP)
            {
                string f = new[] { Path.Combine(ThuMucBlockPccc, t), Path.Combine(TT_HkThuMucRepo, t), Path.Combine(ThuMuc, t), TimDuLieu.FileDuLieu(t) }.FirstOrDefault(x => x != null && File.Exists(x));
                if (f != null) kq.Add(f);
            }
            if (kq.Count == 0) throw new System.Exception("không thấy tệp thư viện block nào (" + string.Join(", ", CHEN_TEP) + ") ở " + ThuMucBlockPccc);
            if (tu == null) return kq;
            List<string> mot = kq.Where(f => Path.GetFileNameWithoutExtension(f).Equals(Path.GetFileNameWithoutExtension(tu), StringComparison.OrdinalIgnoreCase)).ToList();
            if (mot.Count == 0) throw new System.Exception("\"tu\" = \"" + tu + "\" không có; các tệp đang có: " + string.Join(", ", kq.Select(Path.GetFileName)));
            return mot;
        }

        /// Mở một tệp thư viện để đọc; mọi thay đổi trong viec đều bị bỏ.
        static void Chen_Mo(string tep, Action<Database, Transaction, BlockTable> viec)
        {
            Database dangLam = HostApplicationServices.WorkingDatabase;
            using (Database tv = new Database(false, true))
            {
                tv.ReadDwgFile(tep, FileOpenMode.OpenForReadAndAllShare, true, "");
                HostApplicationServices.WorkingDatabase = tv; // chèn thử trong tv mà không đổi thì eWrongDatabase
                try
                {
                    using (Transaction tr = tv.TransactionManager.StartTransaction())
                        viec(tv, tr, (BlockTable)tr.GetObject(tv.BlockTableId, OpenMode.ForRead));
                }
                finally { HostApplicationServices.WorkingDatabase = dangLam; }
            }
        }

        static bool Chen_LaBlock(BlockTableRecord b)
        {
            return !b.IsLayout && !b.IsAnonymous && !b.Name.StartsWith("*", StringComparison.Ordinal) && !b.IsFromExternalReference && !b.IsFromOverlayReference && !b.IsDependent;
        }

        /// Mã vật tư của block ở một trạng thái, cùng thứ tự với MaKhoi: gán riêng trạng thái > tên là mã > gán theo tên. null = chưa có mã.
        static VatTu Chen_Ma(FileDanhMuc dm, Dictionary<string, string> alias, string ten, string loai)
        {
            string ma;
            if (loai != null && alias.TryGetValue(ten + "|" + loai, out ma)) return TimMa(dm, ma);
            VatTu v = TimMa(dm, ten);
            if (v != null && v.loai == "block") return v;
            return alias.TryGetValue(ten, out ma) ? TimMa(dm, ma) : null;
        }

        // ---------- tham số động ----------

        class ChenThamSo
        {
            public string Ten, Khoang = ""; public object Tri; public object[] DuocPhep;
            public bool Goc, DoDai, Chu;
            public string So(double v) { return (Goc ? Math.Round(v * 180 / Math.PI, 2) : Math.Round(v, 2)).ToString(CultureInfo.InvariantCulture); }
            public override string ToString()
            {
                if (Chu) return string.Join("|", DuocPhep.Select(x => Convert.ToString(x, CultureInfo.InvariantCulture)));
                string ds = DuocPhep.Length == 0 ? Khoang : string.Join("|", DuocPhep.Select(x => So(D(x))));
                return So(D(Tri)) + (Goc ? "°" : "") + (ds == "" ? "" : " (" + ds + ")");
            }
        }

        /// Trạng thái (cùng tham số với ChungLoai: Visibility, không có thì tham số chữ đầu tiên có danh sách) và các tham số còn lại đặt được. br phải nằm trong bản vẽ.
        static List<ChenThamSo> Chen_ThamSo(BlockReference br, out ChenThamSo trangThai)
        {
            List<ChenThamSo> ds = new List<ChenThamSo>();
            trangThai = null;
            if (!br.IsDynamicBlock) return ds;
            using (DynamicBlockReferencePropertyCollection tap = br.DynamicBlockReferencePropertyCollection)
                foreach (DynamicBlockReferenceProperty p in tap)
                {
                    object v = p.Value;
                    bool chu = v is string;
                    if (p.ReadOnly || !p.Show || !(chu || v is double || v is short || v is int)) continue;
                    object[] cho = p.GetAllowedValues();
                    if (chu && cho.Length == 0) continue;
                    ds.Add(new ChenThamSo { Ten = p.PropertyName, Tri = v, DuocPhep = cho, Chu = chu, Goc = p.UnitsType == DynamicBlockReferencePropertyUnitsType.Angular, DoDai = p.UnitsType == DynamicBlockReferencePropertyUnitsType.Distance });
                }
            trangThai = ds.FirstOrDefault(p => p.Chu && p.Ten.StartsWith("Visibility", StringComparison.OrdinalIgnoreCase)) ?? ds.FirstOrDefault(p => p.Chu);
            ds.Remove(trangThai);
            return ds;
        }

        [System.Runtime.InteropServices.DllImport("accore.dll", CallingConvention = System.Runtime.InteropServices.CallingConvention.Cdecl, EntryPoint = "acdbEntGet")]
        static extern IntPtr acdbEntGet(long[] adsName);

        [System.Runtime.InteropServices.DllImport("acdb24.dll", CallingConvention = System.Runtime.InteropServices.CallingConvention.Cdecl, EntryPoint = "?acdbGetAdsName@@YA?AW4ErrorStatus@Acad@@AEAY01_JVAcDbObjectId@@@Z")]
        static extern int acdbGetAdsName(long[] adsName, ObjectId id);

        static TypedValue[] Chen_EntGet(ObjectId id)
        {
            long[] ten = new long[2];
            if (acdbGetAdsName(ten, id) != 0) return new TypedValue[0];
            IntPtr p = acdbEntGet(ten);
            if (p == IntPtr.Zero) return new TypedValue[0];
            using (ResultBuffer rb = ResultBuffer.Create(p, true)) return rb.AsArray();
        }

        /// Khoảng cho phép (mm, độ) của tham số thẳng và tham số xoay: .NET không đưa min, max ra nên đọc DXF của định nghĩa. shortcut: loại khác (XY, ràng buộc) không ghi khoảng, đặt sai thì "chen" vẫn báo.
        static Dictionary<string, string> Chen_Khoang(Transaction tr, BlockTableRecord b)
        {
            Dictionary<string, string> kq = new Dictionary<string, string>();
            if (b.ExtensionDictionary.IsNull) return kq;
            DBDictionary d = (DBDictionary)tr.GetObject(b.ExtensionDictionary, OpenMode.ForRead);
            if (!d.Contains("ACAD_ENHANCEDBLOCK")) return kq;
            foreach (TypedValue n in Chen_EntGet(d.GetAt("ACAD_ENHANCEDBLOCK")))
            {
                if (n.TypeCode != 360 || !(n.Value is ObjectId)) continue;
                TypedValue[] x = Chen_EntGet((ObjectId)n.Value);
                bool xoay = x.Any(v => v.TypeCode == 100 && v.Value as string == "AcDbBlockRotationParameter");
                int i = Array.FindIndex(x, v => v.TypeCode == 100 && v.Value as string == (xoay ? "AcDbBlockRotationParameter" : "AcDbBlockLinearParameter"));
                if (i < 0) continue;
                Func<int, object> lay = ma => x.Skip(i).Where(v => v.TypeCode == ma).Select(v => v.Value).FirstOrDefault();
                string ten = lay(305) as string;
                int co = Convert.ToInt32(lay(96) ?? 0);
                Func<int, string> so = ma => Math.Round(D(lay(ma) ?? 0) * (xoay ? 180 / Math.PI : 1), 2).ToString(CultureInfo.InvariantCulture);
                if (ten != null && (co & 7) != 0) kq[ten] = ((co & 1) != 0 ? so(141) : "") + ".." + ((co & 2) != 0 ? so(142) : "") + ((co & 4) != 0 ? " bước " + so(143) : "");
            }
            return kq;
        }

        static string Chen_Ke(IEnumerable<string> ds) { string s = string.Join(", ", ds); return s == "" ? "không có" : s; }

        /// Đặt trạng thái rồi các tham số (mm, độ); sai thì ném lỗi kèm trị hợp lệ. Tham số kéo theo nhau nên đặt tới 3 lượt rồi đọc lại.
        static void Chen_Dat(BlockReference br, double f, string tt, Dictionary<string, object> so, Dictionary<string, string> khoang)
        {
            ChenThamSo loai;
            List<ChenThamSo> ds = Chen_ThamSo(br, out loai);
            List<KeyValuePair<ChenThamSo, object>> dat = new List<KeyValuePair<ChenThamSo, object>>();
            if (tt != null)
            {
                object v = loai == null ? null : loai.DuocPhep.FirstOrDefault(x => BoDau(x as string) == BoDau(tt));
                if (v == null) throw new System.Exception("trạng thái \"" + tt + "\" không có; hợp lệ: " + (loai == null ? "block này không có trạng thái" : loai.ToString()));
                dat.Add(new KeyValuePair<ChenThamSo, object>(loai, v));
            }
            foreach (KeyValuePair<string, object> s in so)
            {
                ChenThamSo p = ds.FirstOrDefault(x => x.Ten.Equals(s.Key, StringComparison.OrdinalIgnoreCase));
                if (p == null) throw new System.Exception("tham số \"" + s.Key + "\" không có; hợp lệ: " + Chen_Ke(ds.Select(x => x.Ten)));
                object v;
                if (p.Chu) v = p.DuocPhep.FirstOrDefault(x => BoDau(x as string) == BoDau(Convert.ToString(s.Value, CultureInfo.InvariantCulture)));
                else
                {
                    double d;
                    try { d = D(s.Value); } catch (System.Exception) { throw new System.Exception("tham số \"" + p.Ten + "\" phải là số"); }
                    v = p.Goc ? d * Math.PI / 180 : p.DoDai ? d * f : d;
                }
                if (v == null) throw new System.Exception("tham số \"" + p.Ten + "\" không nhận \"" + s.Value + "\"; hợp lệ: " + p);
                dat.Add(new KeyValuePair<ChenThamSo, object>(p, v));
            }
            ChenThamSo sai = null;
            for (int luot = 0; luot < 4; luot++)
            {
                sai = null;
                foreach (KeyValuePair<ChenThamSo, object> c in dat)
                {
                    object v = c.Value;
                    bool dung = TT_HkThamSo(br, c.Key.Ten, false, delegate(DynamicBlockReferenceProperty p)
                    {
                        if (c.Key.Chu ? v.Equals(p.Value) : Math.Abs(D(p.Value) - D(v)) <= (c.Key.DoDai ? 0.01 * f : 1e-6)) return true;
                        try { p.Value = Convert.ChangeType(v, p.Value.GetType(), CultureInfo.InvariantCulture); } catch (System.Exception) { }
                        return false;
                    });
                    if (!dung && sai == null) sai = c.Key;
                }
                if (sai == null) return;
            }
            string k;
            sai.Tri = sai.DoDai ? D(sai.Tri) / f : sai.Tri;
            if (sai.DoDai) sai.DuocPhep = sai.DuocPhep.Select(x => (object)(D(x) / f)).ToArray();
            if (khoang.TryGetValue(sai.Ten, out k)) sai.Khoang = k;
            throw new System.Exception("tham số \"" + sai.Ten + "\" không nhận trị này; mặc định (khoảng cho phép): " + sai);
        }

        // ---------- chen ----------

        static string Chen_TenTron(string s) { return new string(BoDau(s).Where(char.IsLetterOrDigit).ToArray()); }

        /// Số phép sửa chữ giữa hai tên, để gợi ý tên gần giống.
        static int Chen_Lech(string a, string b)
        {
            int[] d = Enumerable.Range(0, b.Length + 1).ToArray();
            for (int i = 1; i <= a.Length; i++)
            {
                int cheo = d[0]; d[0] = i;
                for (int j = 1; j <= b.Length; j++) { int cu = d[j]; d[j] = Math.Min(Math.Min(d[j], d[j - 1]) + 1, cheo + (a[i - 1] == b[j - 1] ? 0 : 1)); cheo = cu; }
            }
            return d[b.Length];
        }

        /// Định nghĩa block: có sẵn trong bản vẽ thì dùng, không thì chép từ tệp thư viện đầu tiên có tên đó.
        static ObjectId Chen_Khoi(Database db, Transaction tr, string ten, string tu, out string tep)
        {
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            List<string> ds = Chen_Tep(tu);
            tep = null;
            if (bt.Has(ten) && Chen_LaBlock((BlockTableRecord)tr.GetObject(bt[ten], OpenMode.ForRead))) return bt[ten];
            HashSet<string> co = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string f in ds)
            {
                bool thay = false;
                Chen_Mo(f, delegate(Database tv, Transaction tt, BlockTable bs)
                {
                    foreach (ObjectId id in bs)
                    {
                        BlockTableRecord b = (BlockTableRecord)tt.GetObject(id, OpenMode.ForRead);
                        if (!Chen_LaBlock(b)) continue;
                        co.Add(b.Name);
                        if (!b.Name.Equals(ten, StringComparison.OrdinalIgnoreCase)) continue;
                        thay = true;
                        using (ObjectIdCollection ids = new ObjectIdCollection(new[] { id }))
                        using (IdMapping bang = new IdMapping())
                            tv.WblockCloneObjects(ids, db.BlockTableId, bang, DuplicateRecordCloning.Ignore, false);
                        return;
                    }
                });
                if (thay && bt.Has(ten)) { tep = Path.GetFileName(f); return bt[ten]; }
            }
            string q = Chen_TenTron(ten);
            throw new System.Exception("không có block \"" + ten + "\" trong " + string.Join(", ", ds.Select(Path.GetFileName)) + "; gần giống: "
                + Chen_Ke(co.OrderBy(x => q != "" && Chen_TenTron(x).Contains(q) ? 0 : 1).ThenBy(x => Chen_Lech(Chen_TenTron(x), q)).ThenBy(x => x).Take(8)) + " (xem hết: doc gi:\"thu_vien\")");
        }

        static Dictionary<string, object> Chen_Nhom(Dictionary<string, object> o, string khoa, string mau)
        {
            object v = Lay(o, khoa);
            Dictionary<string, object> d = v as Dictionary<string, object>;
            if (v != null && d == null) throw new System.Exception("\"" + khoa + "\" phải là " + mau);
            return d ?? new Dictionary<string, object>();
        }

        static void OpChen(GoiSpec g, Dictionary<string, object> o)
        {
            string ten = LayChu(o, "ten", "").Trim(), tt = LayChu(o, "trang_thai", null), tep;
            if (ten == "") throw new System.Exception("chen: thiếu \"ten\" (tên block, xem doc gi:\"thu_vien\")");
            double tl = LaySo(o, "tl", 1), goc = LaySo(o, "goc", 0) * Math.PI / 180, f = tl * 0.001 / HeSoMet(g.Db);
            if (!(tl > 0)) throw new System.Exception("chen: \"tl\" phải > 0 (lật gương dùng \"lat\":true)");
            List<Point3d> ps = DsP(g, Lay(o, "p"), "p");
            if (ps.Count == 0) throw new System.Exception("chen: \"p\" chưa có điểm nào");
            Dictionary<string, object> so = Chen_Nhom(o, "so", "{tên tham số: trị}"), chu = Chen_Nhom(o, "tt", "{TAG: chữ}");
            Dictionary<string, string> alias = DocAlias();
            List<Extents3d> hop = new List<Extents3d>();
            VatTu v;
            string lop;
            // Transaction lồng: lỗi ở điểm nào, kể cả sau khi đã nạp định nghĩa, thì bỏ hết, không chèn nửa vời.
            using (Transaction tr = g.Db.TransactionManager.StartTransaction())
            {
                ObjectId bid = Chen_Khoi(g.Db, tr, ten, LayChu(o, "tu", null), out tep);
                BlockTableRecord def = (BlockTableRecord)tr.GetObject(bid, OpenMode.ForRead);
                ten = def.Name;
                List<AttributeDefinition> ads = def.Cast<ObjectId>().Select(x => tr.GetObject(x, OpenMode.ForRead) as AttributeDefinition).Where(a => a != null && !a.Constant).ToList();
                foreach (string k in chu.Keys)
                    if (!ads.Any(a => a.Tag.Equals(k, StringComparison.OrdinalIgnoreCase))) throw new System.Exception("TAG \"" + k + "\" không có; hợp lệ: " + Chen_Ke(ads.Select(a => a.Tag).Distinct()));
                Dictionary<string, string> khoang = so.Count == 0 ? null : Chen_Khoang(tr, def);
                bool maTheoLoai = alias.Keys.Any(k => k.StartsWith(ten + "|", StringComparison.OrdinalIgnoreCase));
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(g.Db.CurrentSpaceId, OpenMode.ForWrite);
                v = null; lop = null;
                ObjectId lopRieng = ObjectId.Null;
                if (Lay(o, "l") != null)
                {
                    Transaction ngoai = g.Tr;
                    g.Tr = tr; // LayerOp đọc g.Tr, mà transaction ngoài không dùng được khi đang mở transaction lồng
                    try { lopRieng = LayerOp(g, o); } finally { g.Tr = ngoai; }
                }
                foreach (Point3d p in ps)
                {
                    KiemEsc();
                    BlockReference br = new BlockReference(p, bid);
                    br.ScaleFactors = new Scale3d(f, LayCo(o, "lat", false) ? -f : f, f);
                    br.Rotation = goc;
                    ms.AppendEntity(br);
                    tr.AddNewlyCreatedDBObject(br, true);
                    // thuộc tính gắn trước khi đặt tham số để AutoCAD dời, ẩn chúng theo trạng thái như lệnh INSERT
                    v = Chen_Ma(g.Dm, alias, ten, null);
                    foreach (AttributeDefinition ad in ads)
                    {
                        AttributeReference ar = new AttributeReference();
                        ar.SetAttributeFromBlock(ad, br.BlockTransform);
                        string k = chu.Keys.FirstOrDefault(x => x.Equals(ad.Tag, StringComparison.OrdinalIgnoreCase));
                        if (k != null) ar.TextString = Convert.ToString(chu[k], CultureInfo.InvariantCulture);
                        // mã theo trạng thái thì để trống MA_VT: người dùng đổi trạng thái trên bản vẽ là mã đổi theo
                        else if (v != null && !maTheoLoai && ad.Tag.Equals(TAG_MA, StringComparison.OrdinalIgnoreCase)) ar.TextString = v.ma;
                        br.AttributeCollection.AppendAttribute(ar);
                        tr.AddNewlyCreatedDBObject(ar, true);
                    }
                    if (tt != null || so.Count > 0) Chen_Dat(br, f, tt, so, khoang);
                    v = Chen_Ma(g.Dm, alias, ten, ChungLoai(br));
                    br.LayerId = !lopRieng.IsNull ? lopRieng : v != null ? DamBaoLopDay(g.Db, tr, CaiDat.TenLop(v.he)) : g.Db.LayerZero;
                    lop = br.Layer;
                    hop.Add(HopBao(br) ?? new Extents3d(p, p));
                }
                tr.Commit();
            }
            g.Ve += ps.Count;
            foreach (Extents3d x in hop) MoHop(g, x);
            Dictionary<string, object> kq = new Dictionary<string, object> { { "gi", "chen" }, { "ten", ten }, { "n", ps.Count }, { "l", lop }, { "tep", tep ?? "bản vẽ" } };
            if (v != null) kq["ma"] = v.ma;
            g.KqDoc.Add(kq);
        }

        // ---------- doc gi:"thu_vien" ----------

        /// Mỗi block một dòng vào ds (tối đa DOC_TOI_DA), phần dư chỉ ghi tên vào conTen. Trả tổng số block khớp.
        static int DocThuVien(GoiSpec g, Dictionary<string, object> o, List<object> ds, List<string> conTen)
        {
            string[] tu = BoDau(LayChu(o, "t", "")).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            Dictionary<string, string> alias = DocAlias();
            HashSet<string> daCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase); // tên ở các tệp trước
            int n = 0;
            string chon = LayChu(o, "tu", null);
            if (chon != null) chon = Chen_Tep(chon)[0];
            foreach (string f in Chen_Tep(null)) // chọn một tệp vẫn đọc các tệp trước nó để biết tên nào đã có
            {
                Chen_Mo(f, delegate(Database tv, Transaction tr, BlockTable bt)
                {
                    BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                    HashSet<string> con = new HashSet<string>(StringComparer.OrdinalIgnoreCase); // block nằm trong block khác của tệp này
                    List<BlockTableRecord> khoi = bt.Cast<ObjectId>().Select(x => (BlockTableRecord)tr.GetObject(x, OpenMode.ForRead)).Where(Chen_LaBlock).OrderBy(b => b.Name).ToList();
                    foreach (BlockTableRecord b in khoi)
                        foreach (ObjectId id in b)
                        {
                            BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                            if (br != null) con.Add(TenBlock(br, tr));
                        }
                    if (chon == null || chon == f) foreach (BlockTableRecord b in khoi)
                    {
                        KiemEsc();
                        if (con.Contains(b.Name) && daCo.Contains(b.Name)) continue; // PCCC_DONG.dwg lồng lại block của PCCC_Blocks.dwg
                        BlockReference br = new BlockReference(Point3d.Origin, b.ObjectId);
                        ms.AppendEntity(br);
                        tr.AddNewlyCreatedDBObject(br, true);
                        ChenThamSo loai;
                        List<ChenThamSo> so = Chen_ThamSo(br, out loai);
                        string[] tt = loai == null ? new string[0] : loai.DuocPhep.Select(x => (string)x).ToArray();
                        VatTu chung = Chen_Ma(g.Dm, alias, b.Name, null);
                        VatTu[] ma = tt.Select(x => Chen_Ma(g.Dm, alias, b.Name, x)).ToArray();
                        string tim = BoDau(b.Name + " " + b.Comments + " " + string.Join(" ", tt) + " " + string.Join(" ", ma.Concat(new[] { chung }).Where(x => x != null).Select(x => x.ma + " " + x.ten)));
                        if (!tu.All(tim.Contains)) continue;
                        if (++n > DOC_TOI_DA) { conTen.Add(b.Name); continue; }
                        Dictionary<string, object> r = new Dictionary<string, object> { { "ten", b.Name }, { "tep", Path.GetFileNameWithoutExtension(f) } };
                        double[] k = TT_HkKhung(tr, br.BlockTableRecord);
                        if (k != null) r["co"] = new[] { Lt(k[2] - k[0]), Lt(k[3] - k[1]) };
                        bool rieng = ma.Any(x => x != chung);
                        if (chung != null && !rieng) r["ma"] = chung.ma;
                        if (rieng) r["trang_thai"] = Enumerable.Range(0, tt.Length).ToDictionary(i => tt[i], i => (object)(ma[i] == null ? "" : ma[i].ma));
                        else if (tt.Length > 0) r["trang_thai"] = tt;
                        if (so.Count > 0)
                        {
                            Dictionary<string, string> khoang = Chen_Khoang(tr, b);
                            string c;
                            foreach (ChenThamSo p in so) if (khoang.TryGetValue(p.Ten, out c)) p.Khoang = c;
                            r["so"] = so.GroupBy(p => p.Ten).ToDictionary(p => p.Key, p => (object)p.First().ToString());
                        }
                        string[] tag = b.Cast<ObjectId>().Select(x => tr.GetObject(x, OpenMode.ForRead) as AttributeDefinition).Where(a => a != null && !a.Constant && a.Tag.ToUpperInvariant() != TAG_MA).Select(a => a.Tag).Distinct().ToArray();
                        if (tag.Length > 0) r["tt"] = tag;
                        ds.Add(r);
                    }
                    daCo.UnionWith(khoi.Select(b => b.Name));
                });
                if (f == chon) break;
            }
            return n;
        }
    }
}
