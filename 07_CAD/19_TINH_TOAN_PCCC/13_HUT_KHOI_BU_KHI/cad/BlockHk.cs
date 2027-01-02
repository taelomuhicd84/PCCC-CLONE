// Phép tính 13 hút khói — thư viện block ống gió: nạp, chèn, đặt tham số block động, đo khung nhìn thấy, thay block của người dùng, trả về mẫu. C# 5.
// Mẫu ONG_GIO.dwg chỉ đọc (sinh bằng 15_THU_VIEN_BLOCK/02_ONG_GIO/nguon/tao_ong_gio.lsp). Của người dùng: ONG_GIO_CUA_TOI.dwg + ong_gio.json {"HK_CO": "tên block"}.
// Block vẽ mm; chèn tỉ lệ f thì tham số chiều dài đọc, đặt theo đơn vị bản vẽ = mm × f (đo 24/12). Lật = tỉ lệ Y âm, không đổi trị tham số.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;

namespace TKPCCC
{
    public partial class Lenh
    {
        const string TT_HK_BIEN_KHOI = "TKPCCC_ONG_GIO_DIR";            // đổi thư mục block của người dùng; bộ thử bắt buộc đặt
        const string TT_HK_FILE_MAU = "ONG_GIO.dwg", TT_HK_FILE_RIENG = "ONG_GIO_CUA_TOI.dwg", TT_HK_FILE_ANH_XA = "ong_gio.json";
        static readonly string[] TT_HK_VAI_TRO = { "HK_ONG", "HK_CO", "HK_TE", "HK_THAP", "HK_CHAC", "HK_CON", "HK_MIENG", "HK_VAN", "HK_QUAT" };

        static string TT_HkThuMucRepo { get { return Path.Combine(Path.GetDirectoryName(ThuMucBlockPccc), "02_ONG_GIO"); } }

        /// Thư mục block của người dùng: biến môi trường, repo, cạnh DLL.
        static string TT_HkThuMucRieng()
        {
            string d = Environment.GetEnvironmentVariable(TT_HK_BIEN_KHOI);
            return !string.IsNullOrEmpty(d) ? d : Directory.Exists(TT_HkThuMucRepo) ? TT_HkThuMucRepo : ThuMuc;
        }

        static void TT_HkNhac(string s) { if (!PhienHutKhoi.LuuY.Contains(s)) PhienHutKhoi.LuuY.Add(s); }

        // ---------- vai trò ⇒ tên block thay ----------

        static Dictionary<string, string> ttHkAnhXa; static string ttHkAnhXaDau; // bản đọc gần nhất của ong_gio.json; dấu = đường dẫn + giờ ghi

        /// File hỏng ⇒ ném lỗi, để lần ghi sau không đè mất.
        static Dictionary<string, string> TT_HkDocAnhXa()
        {
            string f = Path.Combine(TT_HkThuMucRieng(), TT_HK_FILE_ANH_XA);
            Dictionary<string, string> d = File.Exists(f) ? new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(File.ReadAllText(f, Encoding.UTF8)) : null;
            return d ?? new Dictionary<string, string>();
        }

        static Dictionary<string, string> TT_HkAnhXa()
        {
            string f = Path.Combine(TT_HkThuMucRieng(), TT_HK_FILE_ANH_XA), dau = f + "|" + File.GetLastWriteTimeUtc(f).Ticks;
            if (ttHkAnhXa != null && dau == ttHkAnhXaDau) return ttHkAnhXa;
            try { ttHkAnhXa = TT_HkDocAnhXa(); }
            catch (System.Exception ex) { ttHkAnhXa = new Dictionary<string, string>(); TT_HkNhac("Không đọc được " + f + " (" + ex.Message + "): đang dùng block mẫu."); }
            ttHkAnhXaDau = dau;
            return ttHkAnhXa;
        }

        static void TT_HkGhiAnhXa(Dictionary<string, string> d)
        {
            HangDoi.GhiAnToan(Path.Combine(TT_HkThuMucRieng(), TT_HK_FILE_ANH_XA), new JavaScriptSerializer().Serialize(d));
            ttHkAnhXa = null;
        }

        // ---------- nạp ----------

        /// Định nghĩa block của vai trò: block người dùng đã thay, không có thì block mẫu. Null = không có file mẫu. Gọi NGOÀI vòng duyệt ModelSpace.
        static ObjectId TT_HkBlock(Database db, Transaction tr, string vaiTro)
        {
            string ten;
            if (TT_HkAnhXa().TryGetValue(vaiTro, out ten))
            {
                ObjectId id = TT_HkNap(db, tr, Path.Combine(TT_HkThuMucRieng(), TT_HK_FILE_RIENG), ten);
                if (!id.IsNull) return id;
                TT_HkNhac("Không thấy block \"" + ten + "\" thay cho " + vaiTro + " trong " + TT_HK_FILE_RIENG + ": đang dùng block mẫu.");
            }
            return TT_HkMau(db, tr, vaiTro);
        }

        static ObjectId TT_HkMau(Database db, Transaction tr, string vaiTro)
        {
            return TT_HkNap(db, tr, TimDuLieu.FileDuLieu(TT_HK_FILE_MAU) ?? Path.Combine(TT_HkThuMucRepo, TT_HK_FILE_MAU), vaiTro);
        }

        /// Có trong bản vẽ thì dùng (kể cả người dùng đã sửa trong bản vẽ đó); không thì chép cả bộ block của file một lần, trùng tên thì giữ bản của bản vẽ.
        static ObjectId TT_HkNap(Database db, Transaction tr, string file, string ten)
        {
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            if (bt.Has(ten)) return bt[ten];
            if (!File.Exists(file)) return ObjectId.Null;
            try
            {
                using (Database src = new Database(false, true))
                using (ObjectIdCollection ids = new ObjectIdCollection())
                using (IdMapping bang = new IdMapping())
                {
                    src.ReadDwgFile(file, FileOpenMode.OpenForReadAndAllShare, true, "");
                    using (Transaction ts = src.TransactionManager.StartTransaction())
                    {
                        BlockTable bs = (BlockTable)ts.GetObject(src.BlockTableId, OpenMode.ForRead);
                        foreach (string t in TT_HK_VAI_TRO) if (bs.Has(t)) ids.Add(bs[t]);
                        if (bs.Has(ten) && !ids.Contains(bs[ten])) ids.Add(bs[ten]);
                        ts.Commit();
                    }
                    if (ids.Count > 0) src.WblockCloneObjects(ids, db.BlockTableId, bang, DuplicateRecordCloning.Ignore, false);
                }
            }
            catch (System.Exception ex) { TT_HkNhac("Không nạp được " + file + ": " + ex.Message + "."); }
            return bt.Has(ten) ? bt[ten] : ObjectId.Null;
        }

        // ---------- tham số ----------

        /// Kết quả của viec trên tham số ten; block không có tham số đó ⇒ khong. Bộ tham số là bộ nhớ của AutoCAD, dùng xong phải trả ngay: để .NET tự dọn ở luồng khác thì AutoCAD sập, lúc có lúc không.
        static T TT_HkThamSo<T>(BlockReference br, string ten, T khong, Func<DynamicBlockReferenceProperty, T> viec)
        {
            if (br.IsDynamicBlock)
                using (DynamicBlockReferencePropertyCollection ds = br.DynamicBlockReferencePropertyCollection)
                    foreach (DynamicBlockReferenceProperty p in ds) if (p.PropertyName == ten) return viec(p);
            return khong;
        }

        /// Tham số chiều dài đúng như đang thấy trên bản vẽ, mm: người dùng SCALE block thì cỡ đổi theo. m = HeSoMet. Không có ⇒ NaN.
        static double TT_HkDocSo(BlockReference br, string ten, double m)
        {
            return TT_HkThamSo(br, ten, double.NaN, p => p.Value is double ? (double)p.Value * m * 1000 : double.NaN);
        }

        /// br đã nằm trong bản vẽ, mở ForWrite. false = có tham số số không có hoặc không nhận trị; trạng thái nhìn thấy không có thì bỏ qua.
        static bool TT_HkDatSo(BlockReference br, Dictionary<string, double> so, Dictionary<string, string> chon)
        {
            double f = Math.Abs(br.ScaleFactors.X);
            foreach (KeyValuePair<string, string> c in chon)
                TT_HkThamSo(br, c.Key, false, delegate(DynamicBlockReferenceProperty p)
                {
                    if (!p.ReadOnly && Array.Exists(p.GetAllowedValues(), delegate(object o) { return o as string == c.Value; })) p.Value = c.Value;
                    return true;
                });
            for (int luot = 0; ; luot++)                                // cỡ của tê, côn kéo theo nhau: đọc lại, lệch thì đặt lần nữa
            {
                bool lech = false;
                foreach (KeyValuePair<string, double> s in so)
                {
                    bool dat = TT_HkThamSo(br, s.Key, false, delegate(DynamicBlockReferenceProperty p)
                    {
                        if (p.ReadOnly || !(p.Value is double)) return false;
                        if (Math.Abs((double)p.Value / f - s.Value) <= 0.01) return true;
                        if (luot == 2) return false;
                        lech = true;
                        try { p.Value = s.Value * f; return true; } catch (System.Exception) { return false; } // tham số của người dùng có danh sách trị, bước nhảy: coi như không có
                    });
                    if (!dat) return false;
                }
                if (!lech) return true;
            }
        }

        // ---------- khung nhìn thấy ----------

        /// Khung {x0, y0, x1, y1} của nét đang hiện, toạ độ trong định nghĩa; GeometricExtents của block tính cả nét ẩn nên phải duyệt. Không kể chữ. Rỗng ⇒ null.
        static double[] TT_HkKhung(Transaction tr, ObjectId btr)
        {
            double[] k = null;
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(btr, OpenMode.ForRead))
            {
                Entity e = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (e == null || !e.Visible || e is DBText || e is MText) continue;
                Extents3d x;
                try { x = e.GeometricExtents; } catch (System.Exception) { continue; }
                if (k == null) k = new double[] { x.MinPoint.X, x.MinPoint.Y, x.MaxPoint.X, x.MaxPoint.Y };
                else { k[0] = Math.Min(k[0], x.MinPoint.X); k[1] = Math.Min(k[1], x.MinPoint.Y); k[2] = Math.Max(k[2], x.MaxPoint.X); k[3] = Math.Max(k[3], x.MaxPoint.Y); }
            }
            return k;
        }

        /// Chèn thử tỉ lệ 1, đặt tham số, đo khung (mm), xoá. Thiếu tham số ⇒ null.
        static double[] TT_HkDoThu(Database db, Transaction tr, ObjectId block, Dictionary<string, double> so, Dictionary<string, string> chon)
        {
            BlockReference br = new BlockReference(Point3d.Origin, block);
            TT_HkThem(db, tr, br, "0", new Dictionary<string, string>());
            double[] k = TT_HkDatSo(br, so, chon) ? TT_HkKhung(tr, br.BlockTableRecord) : null;
            br.Erase();
            return k;
        }

        /// DoKhoiHk: chỉ đo block người dùng thay mà có đủ tham số; block mẫu và block co giãn theo khung mẫu ⇒ null (dùng chân của mẫu).
        static double[] TT_HkDoKhoi(Database db, Transaction tr, string vaiTro, Dictionary<string, double> so, Dictionary<string, string> chon)
        {
            if (!TT_HkAnhXa().ContainsKey(vaiTro)) return null;
            ObjectId id = TT_HkBlock(db, tr, vaiTro);
            ObjectId mau = TT_HkMau(db, tr, vaiTro);
            if (id.IsNull || id == mau) return null;
            return TT_HkDoThu(db, tr, id, so, chon) ?? (so.ContainsKey("RongN") && !mau.IsNull ? TT_HkDoThu(db, tr, mau, so, chon) : null); // nhánh rộng: giữ block của người dùng, không dựng phụ kiện vát lớn
        }

        // ---------- chèn ----------

        /// Khối có cả VaiTro và Net: định nghĩa tĩnh k.Ten dựng từ Net (mm, hệ trục của khối), đã có trong bản vẽ thì dùng lại. Dấu so = k.So, co = cỡ: phép bóc khối lượng đọc thay tham số block động.
        static BlockReference TT_HkChenNet(Database db, Transaction tr, KhoiHk k, Point3d p, string lop, Dictionary<string, string> dau)
        {
            BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead); ObjectId id;
            if (bt.Has(k.Ten)) id = bt[k.Ten];
            else
            {
                BlockTableRecord b = new BlockTableRecord { Name = k.Ten };
                tr.GetObject(db.BlockTableId, OpenMode.ForWrite);
                id = bt.Add(b); tr.AddNewlyCreatedDBObject(b, true);
                double c = 1000 * Math.Cos(k.Goc), s = 1000 * Math.Sin(k.Goc), l = k.Lat ? -1 : 1;
                foreach (List<double[]> n in k.Net)
                {
                    Polyline pl = new Polyline();
                    foreach (double[] d in n) { double x = d[0] - k.X, y = d[1] - k.Y; pl.AddVertexAt(pl.NumberOfVertices, new Point2d(x * c + y * s, l * (y * c - x * s)), l * d[2], 0, 0); }
                    pl.LayerId = db.LayerZero; b.AppendEntity(pl); tr.AddNewlyCreatedDBObject(pl, true);
                }
            }
            double f = 0.001 / HeSoMet(db);
            BlockReference br = new BlockReference(p, id);
            br.ScaleFactors = new Scale3d(f, k.Lat ? -f : f, f); br.Rotation = k.Goc;
            dau["khoi"] = k.VaiTro; dau["so"] = string.Join(",", new List<string>(k.So.Keys).ConvertAll(x => x + "=" + SoVn.Inv(k.So[x], 1)).ToArray());
            if (k.So.ContainsKey("Cao")) dau["co"] = Hk.VietCo((int)k.So["Rong"], (int)k.So["Cao"]);
            TT_HkThem(db, tr, br, lop, dau);
            return br;
        }

        /// Chèn khối tại p (WCS, đơn vị bản vẽ), ghi dấu khoi = vai trò. Khối có Net thì theo TT_HkChenNet. Block thiếu tham số thì co giãn X, Y cho khít khung của mẫu. Không có block ⇒ null.
        static BlockReference TT_HkChen(Database db, Transaction tr, KhoiHk k, Point3d p, string lop, Dictionary<string, string> dau)
        {
            if (k.Net.Count > 0) return TT_HkChenNet(db, tr, k, p, lop, dau);
            ObjectId id = TT_HkBlock(db, tr, k.VaiTro), mau = TT_HkMau(db, tr, k.VaiTro);
            if (id.IsNull) return null;
            double f = 0.001 / HeSoMet(db), lat = k.Lat ? -1 : 1;
            BlockReference br = new BlockReference(p, id);
            br.ScaleFactors = new Scale3d(f, lat * f, f); br.Rotation = k.Goc;
            dau["khoi"] = k.VaiTro; dau.Remove("tam"); dau.Remove("tl");
            TT_HkThem(db, tr, br, lop, dau);
            if (TT_HkDatSo(br, k.So, k.Chon)) return br;

            double[] a = TT_HkKhung(tr, br.BlockTableRecord), b = mau.IsNull || mau == id ? null : TT_HkDoThu(db, tr, mau, k.So, k.Chon);
            Point3d tam = Point3d.Origin;
            if (b == null) TT_HkNhac(mau.IsNull ? "Không thấy block mẫu " + TT_HK_FILE_MAU + ": block thay cho " + k.VaiTro + " không co giãn theo cỡ ống được." : "Block " + k.VaiTro + " trong bản vẽ không phải block mẫu của plugin, hình không theo cỡ ống: đổi tên block đó bằng RENAME rồi vẽ lại. Muốn dùng hình của bạn thì bấm Thay block.");
            else if (a != null)
            {
                double sx = a[2] - a[0] > 1e-6 ? (b[2] - b[0]) / (a[2] - a[0]) : 1, sy = a[3] - a[1] > 1e-6 ? (b[3] - b[1]) / (a[3] - a[1]) : 1;
                if (((BlockTableRecord)tr.GetObject(id, OpenMode.ForRead)).BlockScaling == BlockScaling.Uniform) sx = sy = Math.Min(sx, sy);
                br.ScaleFactors = new Scale3d(f * sx, lat * f * sy, f);
                tam = new Point3d((a[0] + a[2]) / 2, (a[1] + a[3]) / 2, 0);
                br.Position += p + new Vector3d(f * (b[0] + b[2]) / 2, lat * f * (b[1] + b[3]) / 2, 0).RotateBy(k.Goc, Vector3d.ZAxis) - tam.TransformBy(br.BlockTransform);
            }
            dau["tam"] = SoVn.Inv(tam.X, 3) + ";" + SoVn.Inv(tam.Y, 3); // gốc block người dùng ở đâu cũng được: tâm hình mới là vị trí
            dau["tl"] = Math.Abs(br.ScaleFactors.X).ToString("R", CultureInfo.InvariantCulture) + ";" + Math.Abs(br.ScaleFactors.Y).ToString("R", CultureInfo.InvariantCulture); // tỉ lệ lúc vẽ: khác đi là người dùng đã SCALE
            TT_GhiXData(db, tr, br, dau);
            return br;
        }

        // ---------- thay block, trả về mẫu ----------

        /// Lấy block br trên bản vẽ làm block của vai trò: chép định nghĩa vào ONG_GIO_CUA_TOI.dwg, ghi ong_gio.json. Trả câu báo; hình đổi ở lần vẽ lại kế tiếp.
        static string TT_HkThayBlock(Database db, Transaction tr, ObjectId br, string vaiTro)
        {
            if (Array.IndexOf(TT_HK_VAI_TRO, vaiTro) < 0) throw new System.Exception("không có vai trò " + vaiTro);
            BlockReference r = tr.GetObject(br, OpenMode.ForRead) as BlockReference;
            if (r == null || r is Table) throw new System.Exception("đối tượng vừa chọn không phải block");
            ObjectId nguon = r.IsDynamicBlock ? r.DynamicBlockTableRecord : r.BlockTableRecord;
            BlockTableRecord b = (BlockTableRecord)tr.GetObject(nguon, OpenMode.ForRead);
            if (b.IsFromExternalReference || b.IsFromOverlayReference || b.IsLayout || b.Name.StartsWith("*", StringComparison.Ordinal)) throw new System.Exception("block này là Xref hoặc block không tên, không dùng được");
            if (Array.Exists(TT_HK_VAI_TRO, delegate(string t) { return t.Equals(b.Name, StringComparison.OrdinalIgnoreCase); }))
                throw new System.Exception("block \"" + b.Name + "\" trùng tên block mẫu: đổi tên bằng RENAME rồi chọn lại");
            if (TT_HkKhung(tr, r.BlockTableRecord) == null) throw new System.Exception("block \"" + b.Name + "\" không có nét nào");

            Dictionary<string, string> anhXa = TT_HkDocAnhXa();         // file hỏng thì dừng trước khi đổi gì
            foreach (KeyValuePair<string, string> a in anhXa)
                if (a.Key != vaiTro && a.Value.Equals(b.Name, StringComparison.OrdinalIgnoreCase)) throw new System.Exception("block \"" + b.Name + "\" trùng tên block đang thay cho " + a.Key + ": đổi tên bằng RENAME rồi chọn lại");
            string thuMuc = TT_HkThuMucRieng(), f = Path.Combine(thuMuc, TT_HK_FILE_RIENG), tam = Path.Combine(thuMuc, "ONG_GIO_CUA_TOI_tam.dwg");
            Directory.CreateDirectory(thuMuc);
            bool co = File.Exists(f);
            if (co)
                try { using (new FileStream(f, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { } }
                catch (IOException) { throw new System.Exception("file " + f + " đang mở ở nơi khác: đóng lại rồi thay"); }
            using (Database tv = new Database(!co, true))
            using (ObjectIdCollection ids = new ObjectIdCollection(new ObjectId[] { nguon }))
            using (IdMapping bang = new IdMapping())
            {
                if (co) { tv.ReadDwgFile(f, FileOpenMode.OpenForReadAndAllShare, true, ""); tv.CloseInput(true); }
                db.WblockCloneObjects(ids, tv.BlockTableId, bang, DuplicateRecordCloning.Replace, false);
                tv.SaveAs(tam, DwgVersion.Current);                     // lưu ra file tạm rồi mới thế chỗ: hỏng giữa chừng thì thư viện cũ còn nguyên
            }
            if (co) File.Replace(tam, f, null); else File.Move(tam, f);
            anhXa[vaiTro] = b.Name;
            TT_HkGhiAnhXa(anhXa);

            List<string> thieu = new List<string>();
            ObjectId mau = TT_HkMau(db, tr, vaiTro);
            if (!mau.IsNull)
            {
                BlockReference t = new BlockReference(Point3d.Origin, mau);
                TT_HkThem(db, tr, t, "0", new Dictionary<string, string>());
                using (DynamicBlockReferencePropertyCollection ds = t.DynamicBlockReferencePropertyCollection)
                    foreach (DynamicBlockReferenceProperty p in ds)
                        if (p.PropertyName != "Origin" && !TT_HkThamSo(r, p.PropertyName, false, x => true)) thieu.Add(p.PropertyName);
                t.Erase();
            }
            return "Đã lấy block \"" + b.Name + "\" thay " + vaiTro + "." + (thieu.Count == 0 ? "" : " Block thiếu tham số " + string.Join(", ", thieu.ToArray()) + ": thiếu cỡ thì máy co giãn cho khít khung block mẫu.");
        }

        /// Bỏ block đã thay, lần vẽ lại kế tiếp dùng block mẫu. Định nghĩa trong ONG_GIO_CUA_TOI.dwg vẫn còn.
        static void TT_HkTraMau(string vaiTro)
        {
            Dictionary<string, string> d = TT_HkDocAnhXa();
            if (d.Remove(vaiTro)) TT_HkGhiAnhXa(d);
        }
    }
}
