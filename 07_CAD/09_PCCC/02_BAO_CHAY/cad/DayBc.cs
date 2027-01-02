// PCCC_DAYBC: đi dây báo cháy tự động theo 2 trường phái (người dùng 16/11; bản vẽ mẫu 07_CAD\04_KIEM_THU\file_cad_test\test báo cháy.dwg:
// nửa trái hệ địa chỉ, nửa phải hệ thường; cách đọc mẫu ở 07_CAD/01_TRI_THUC_VE/ve/bao_chay/day_zone.md).
// - Hệ thường: MỘT đường tín hiệu từ tủ qua mọi đầu báo + nút nhấn, chỉ đi vuông góc (zíc zắc theo hàng, không đi xéo), mạch hở không vòng về tủ;
//   thiết bị cuối đường là thiết bị XA TỦ NHẤT (tiết kiệm dây) và gắn điện trở cuối dây. Chuông: một đường nguồn riêng, mạch cụt.
// - Hệ địa chỉ: mạch vòng tủ -> đầu báo / nút nhấn địa chỉ + module (ZM, CM, R2ML, ngoại vi) -> về tủ (dây hồng). Đầu báo, nút nhấn THƯỜNG nối về
//   module ZM gần nhất (mạch hở, điện trở cuối dây ở thiết bị xa ZM nhất); chuông thường nối về module CM, chuông địa chỉ về module nguồn R2ML
//   (tủ -> module -> các chuông, mạch cụt).
// Thao tác spec "day_bc" (OpDayBc) dùng chung lõi VeDayBc với lệnh; mỗi mạch mang một dấu XData để gọi lại thì thay dây cũ.
// Layer dây theo loại thiết bị ở đầu đến của mỗi đoạn: trang Báo cháy chọn, bảng layer ở trang Cài đặt (CaiDat.cs).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

[assembly: CommandClass(typeof(TKPCCC.Lenh.LenhDayBc))]

namespace TKPCCC
{
    public partial class Lenh
    {
        public class LenhDayBc
        {
            [CommandMethod("PCCC_DAYBC")] public void LenhDay() { Chay(DayBcTay); }
        }

        class TbBc
        {
            public Point2d P;
            public string Loai;      // dau_bao, nut_nhan, chuong, zm, cm, r2ml, ngoai_vi, tu
            public bool DiaChi;
            public bool CoChuong;    // tổ hợp nút nhấn + chuông
            public string H;         // handle
            public Extents3d? Hop;   // hộp bao ký hiệu
        }

        /// Chữ nhận dạng block: mã, tên block, chữ thuộc tính, tên block lồng một tầng; bỏ dấu, viết hoa.
        static string ChuNhanBc(BlockReference br, Transaction tr, string ma)
        {
            List<string> s = new List<string> { ma ?? "", TenBlock(br, tr) };
            foreach (ObjectId id in br.AttributeCollection)
            {
                AttributeReference ar = tr.GetObject(id, OpenMode.ForRead) as AttributeReference;
                if (ar != null) s.Add(ar.TextString);
            }
            int dem = 0;
            foreach (ObjectId id in (BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead))
            {
                if (++dem > 200) break;
                BlockReference con = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                if (con != null && !(con is Table)) s.Add(TenBlock(con, tr));
            }
            return BoDau(string.Join(" | ", s)).ToUpperInvariant();
        }

        static double CanhHop(Extents3d x) { return Math.Max(x.MaxPoint.X - x.MinPoint.X, x.MaxPoint.Y - x.MinPoint.Y); }

        /// Cạnh lớn nhất (đơn vị bản vẽ) của các thiết bị báo cháy có mã nằm lồng trong block không mã (phòng mẫu, cụm); 0 = không có.
        static double CanhTbLong(BlockReference br, Matrix3d tf, BoiCanh bc)
        {
            double kq = 0;
            if (!CoThietBi(br.BlockTableRecord, bc)) return 0;
            foreach (ObjectId id in (BlockTableRecord)bc.Tr.GetObject(br.BlockTableRecord, OpenMode.ForRead))
            {
                BlockReference con = bc.Tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                if (con == null || con is Table) continue;
                string ma = MaThietBi(con, bc);
                if (ma == null) { kq = Math.Max(kq, CanhTbLong(con, tf * con.BlockTransform, bc)); continue; }
                Extents3d? x = HopBao(con);
                if (!ma.StartsWith("BC_", StringComparison.Ordinal) || ma == "BC_DTCD" || !x.HasValue) continue;
                Extents3d w = x.Value;
                w.TransformBy(tf);
                kq = Math.Max(kq, CanhHop(w));
            }
            return kq;
        }

        /// Đèn báo phòng: nối với đầu báo bằng nét "tia", không nằm trên dây zone. Xét mã trước chữ, vì tên vật tư có chữ "đầu báo".
        static bool LaDenPhong(string ma) { return ma != null && ma.StartsWith("BC_CHI_THI", StringComparison.Ordinal) && ma != "BC_CHI_THI_NGOAI"; }

        /// Loại thiết bị báo cháy từ mã vật tư, rồi từ chữ của block (bản vẽ người khác vẽ: block "ZM", "RM" có thuộc tính R2ML, "CHUÔNG BÁO CHÁY",
        /// block ẩn danh chứa "NUT NHAN KHAN"). null = không phải thiết bị cần nối dây (điện trở cuối dây, nội thất...).
        /// Khối không mã có cạnh trên 3 m (tên bản vẽ, khung tên, cả mặt bằng) chỉ có chữ giống thiết bị: null, trừ khi caTo.
        static TbBc PhanLoaiBc(BlockReference br, BoiCanh bc, bool caTo = false)
        {
            string ma = (MaThietBi(br, bc) ?? "").ToUpperInvariant();
            Extents3d? hop = HopBao(br);
            // Phòng mẫu có chuông bên trong không phải là một chuông; block chỉ bọc quanh ký hiệu (cỡ ngang ký hiệu) thì vẫn là thiết bị.
            double canhLong = ma == "" ? CanhTbLong(br, br.BlockTransform, bc) : 0;
            if (canhLong > 0 && hop.HasValue && canhLong < 0.25 * CanhHop(hop.Value)) return null;
            if (!caTo && ma == "" && hop.HasValue && CanhHop(hop.Value) * HeSoMet(br.Database) > 3) return null;
            string ten = TenBlock(br, bc.Tr).ToUpperInvariant();
            string s = ChuNhanBc(br, bc.Tr, ma);
            Func<string, bool> co = k => Regex.IsMatch(s, "(^|[^A-Z0-9])" + k + "([^A-Z0-9]|$)");
            if (ma == "BC_DTCD" || ma == "BC_HOP_MODULE" || LaDenPhong(ma) || co("DTCD") || s.Contains("DIEN TRO")) return null;
            TbBc t = new TbBc { H = br.Handle.ToString(), Hop = hop };
            if (ma == "BC_TT" || co("TTBC") || co("FACP") || s.Contains("TRUNG TAM BAO CHAY")) t.Loai = "tu";
            else if (ma == "BC_R2ML" || co("R2ML") || ten == "RM") t.Loai = "r2ml";
            else if (ma == "BC_ZM" || co("ZM")) t.Loai = "zm";
            else if (ma == "BC_CM" || co("CM")) t.Loai = "cm";
            else if (ma == "BC_MODULE" || ma == "BC_IO" || ma == "BC_ISO" || s.Contains("MODULE")) t.Loai = "ngoai_vi";
            else if (ma.StartsWith("BC_TOHOP") || s.Contains("TO HOP")) { t.Loai = "nut_nhan"; t.CoChuong = true; }
            else if (ma.StartsWith("BC_NUTAN") || s.Contains("NUT NHAN") || s.Contains("NUT AN") || co("MCP")) t.Loai = "nut_nhan";
            else if (ma.StartsWith("BC_CHUONG") || ma.StartsWith("BC_COI_DEN") || ma == "BC_DEN" || ma == "BC_CHI_THI_NGOAI" || s.Contains("CHUONG") || co("BELL") || s.Contains("COI DEN")) t.Loai = "chuong";
            else if (ma.StartsWith("BC_KHOI") || ma.StartsWith("BC_NHIET") || ma.StartsWith("BC_LUA") || ma.StartsWith("BC_BEAM") || ma.StartsWith("BC_HON_HOP")
                || ma == "BC_KHI_GAS" || ma == "BC_HUT" || ma == "BC_CAP_NHIET" || s.Contains("DAU BAO")
                || co("SMOKE") || co("HEAT")) t.Loai = "dau_bao";
            else return null;
            t.DiaChi = ma.EndsWith("_DC") || s.Contains("DIA CHI") || co("ADDR") || co("ADDRESSABLE");
            // Điểm nối: điểm chèn; block vẽ xa gốc (gốc block ở chỗ khác, như ZM, CM của bản vẽ mẫu) thì lấy tâm hình.
            Point3d p = br.Position;
            try
            {
                Extents3d x = br.GeometricExtents;
                double r = Math.Max(x.MaxPoint.X - x.MinPoint.X, x.MaxPoint.Y - x.MinPoint.Y) * 0.25;
                if (p.X < x.MinPoint.X - r || p.X > x.MaxPoint.X + r || p.Y < x.MinPoint.Y - r || p.Y > x.MaxPoint.Y + r)
                    p = new Point3d((x.MinPoint.X + x.MaxPoint.X) / 2, (x.MinPoint.Y + x.MaxPoint.Y) / 2, 0);
            }
            catch (Autodesk.AutoCAD.Runtime.Exception) { } // block rỗng: giữ điểm chèn
            t.P = new Point2d(p.X, p.Y);
            return t;
        }

        static double Mh(Point2d a, Point2d b) { return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y); }

        /// Thứ tự rắn bò qua lưới (theo hàng Y hoặc cột X, bắt đầu hàng đầu hay hàng cuối, chiều đầu tiên): cách ngắn nhất tính từ "dau" (Manhattan).
        static List<Point2d> RanBoBc(List<Point2d> ps, Point2d dau, double eps)
        {
            List<Point2d> tot = new List<Point2d>(ps);
            double dTot = double.MaxValue;
            if (ps.Count < 2) return tot;
            foreach (bool theoY in new[] { true, false })
            {
                Func<Point2d, double> khoa = q => theoY ? q.Y : q.X, doc = q => theoY ? q.X : q.Y;
                List<List<Point2d>> hang = new List<List<Point2d>>();
                double dauHang = double.MinValue;
                foreach (Point2d q in ps.OrderBy(khoa))
                {
                    if (hang.Count == 0 || khoa(q) - dauHang > eps) { hang.Add(new List<Point2d>()); dauHang = khoa(q); }
                    hang[hang.Count - 1].Add(q);
                }
                foreach (bool tuDau in new[] { true, false })
                    foreach (bool tang in new[] { true, false })
                    {
                        List<Point2d> ds = new List<Point2d>();
                        bool c = tang;
                        foreach (List<Point2d> h in tuDau ? hang : Enumerable.Reverse(hang))
                        {
                            ds.AddRange(c ? h.OrderBy(doc) : h.OrderByDescending(doc));
                            c = !c;
                        }
                        double d = Mh(dau, ds[0]);
                        for (int i = 0; i + 1 < ds.Count; i++) d += Mh(ds[i], ds[i + 1]);
                        if (d < dTot - 1e-9) { dTot = d; tot = ds; }
                    }
            }
            return tot;
        }

        /// Chèn q vào chuỗi n (giữ n[0]; giữ n[cuối] khi coDinhCuoi, không thì được nối thêm vào cuối) ở chỗ tăng chiều dài ít nhất.
        static void ChenRe(List<Point2d> n, Point2d q, bool coDinhCuoi)
        {
            int tot = n.Count;
            double dTot = coDinhCuoi ? double.MaxValue : Mh(n[n.Count - 1], q);
            for (int i = 1; i < n.Count; i++)
            {
                double d = Mh(n[i - 1], q) + Mh(q, n[i]) - Mh(n[i - 1], n[i]);
                if (d < dTot) { dTot = d; tot = i; }
            }
            n.Insert(tot, q);
        }

        /// 2-opt: đảo đoạn giữa khi làm chuỗi ngắn đi (Manhattan = chiều dài dây vuông góc). Giữ n[0]; giữ n[cuối] khi coDinhCuoi.
        static void HaiOpt(List<Point2d> n, bool coDinhCuoi)
        {
            for (int vong = 0; vong < 60; vong++)
            {
                bool doi = false;
                for (int i = 0; i < n.Count - 2; i++)
                    for (int k = i + 2; k < n.Count; k++)
                    {
                        bool cuoi = k == n.Count - 1;
                        if (cuoi && coDinhCuoi) continue;
                        double truoc = Mh(n[i], n[i + 1]) + (cuoi ? 0 : Mh(n[k], n[k + 1])), sau = Mh(n[i], n[k]) + (cuoi ? 0 : Mh(n[i + 1], n[k + 1]));
                        if (sau < truoc - 1e-6 * (truoc + 1)) { n.Reverse(i + 1, k - i); doi = true; }
                    }
                if (!doi) break;
            }
        }

        /// Chuỗi điểm dừng từ "dau" qua mọi thiết bị: rắn bò theo lưới các thiết bị "luoi", thiết bị khác (nút nhấn, module) chèn vào chỗ tốn
        /// ít dây nhất, rồi 2-opt. cuoi: điểm cuối cố định (= dau: mạch vòng; thiết bị xa tủ nhất: hệ thường); null = cuối tự do. Trả cả dau, cuoi.
        static List<Point2d> ChuoiDung(Point2d dau, Point2d? cuoi, List<Point2d> luoi, List<Point2d> khac, double eps)
        {
            List<Point2d> n = new List<Point2d> { dau };
            n.AddRange(RanBoBc(luoi, dau, eps));
            if (cuoi.HasValue) n.Add(cuoi.Value);
            foreach (Point2d q in khac.OrderBy(q => Mh(dau, q))) ChenRe(n, q, cuoi.HasValue);
            HaiOpt(n, cuoi.HasValue);
            return n;
        }

        /// Dây chuông kiểu xương cá (người dùng 16/11: "nối 1 đường mạch cụt, xương cá là được"): từ gốc, mỗi lần nối chuông gần cây nhất vào
        /// điểm gần nhất của cây bằng nhánh vuông góc (rẽ vuông góc với đoạn cây chỗ rẽ). Trả các nhánh (mỗi nhánh một polyline), đã né theo luoi:
        /// cây giữ đường đã né, nên nhánh sau luôn rẽ từ điểm có dây thật.
        static List<List<Point2d>> CayXuongCa(Point2d goc, List<Point2d> diem, double nho, LuoiDay luoi)
        {
            List<Point2d[]> cay = new List<Point2d[]>();
            List<List<Point2d>> kq = new List<List<Point2d>>();
            List<Point2d> con = new List<Point2d>(diem);
            while (con.Count > 0)
            {
                Point2d tot = con[0], q = goc;
                Point2d[] tren = null;
                double dTot = double.MaxValue;
                foreach (Point2d b in con)
                {
                    if (Mh(goc, b) < dTot) { dTot = Mh(goc, b); tot = b; q = goc; tren = null; }
                    foreach (Point2d[] s in cay)
                    {
                        Point2d c = DiemTren(s, b);
                        if (Mh(c, b) < dTot - 1e-9) { dTot = Mh(c, b); tot = b; q = c; tren = s; }
                    }
                }
                con.Remove(tot);
                List<Point2d> nhanh = new List<Point2d> { q };
                if (Math.Abs(q.X - tot.X) > nho && Math.Abs(q.Y - tot.Y) > nho)
                {
                    bool ngang = tren != null && Math.Abs(tren[0].X - tren[1].X) >= Math.Abs(tren[0].Y - tren[1].Y); // rẽ khỏi đoạn ngang thì đi đứng trước
                    nhanh.Add(tren == null || ngang ? new Point2d(q.X, tot.Y) : new Point2d(tot.X, q.Y));
                }
                nhanh.Add(tot);
                nhanh = NeLoi(luoi, nhanh);
                // Đường né đi lại trên dây đã có: bỏ phần trùng, rẽ từ góc cuối còn nằm trên cây.
                int k = nhanh.Count - 2;
                while (k > 0 && !cay.Any(s => DiemTren(s, nhanh[k]).GetDistanceTo(nhanh[k]) <= 1e-6)) k--;
                nhanh.RemoveRange(0, k);
                for (int i = 0; i + 1 < nhanh.Count; i++) cay.Add(new[] { nhanh[i], nhanh[i + 1] });
                kq.Add(nhanh);
            }
            return kq;
        }

        /// Điểm trên đoạn dây s gần q theo phương của đoạn.
        static Point2d DiemTren(Point2d[] s, Point2d q)
        {
            Vector2d v = s[1] - s[0];
            bool ngang = Math.Abs(v.X) >= Math.Abs(v.Y);
            double d = ngang ? v.X : v.Y;
            return d == 0 ? s[0] : s[0] + v * Math.Max(0, Math.Min(1, (ngang ? q.X - s[0].X : q.Y - s[0].Y) / d));
        }

        /// Đoạn vuông góc giữa các điểm dừng (người dùng 16/11: chỉ đi zíc zắc, không đi xéo): hai điểm lệch cả X lẫn Y thì gãy một góc;
        /// chọn góc để không quay ngược đoạn trước và để đoạn vào điểm sau thẳng hàng với đoạn ra kế tiếp. Lệch ít (≤ eps) cũng gãy, đoạn ngắn nằm dưới
        /// ký hiệu thiết bị; lệch ≤ nho (1 mm) mới coi là thẳng. Trả mỗi đoạn một danh sách điểm.
        static List<List<Point2d>> DoanVuong(List<Point2d> n, double eps, double nho)
        {
            List<List<Point2d>> kq = new List<List<Point2d>>();
            Vector2d truoc = new Vector2d(0, 0);
            for (int i = 0; i + 1 < n.Count; i++)
            {
                Point2d a = n[i], b = n[i + 1];
                List<Point2d> d = new List<Point2d> { a };
                if (Math.Abs(a.X - b.X) > nho && Math.Abs(a.Y - b.Y) > nho)
                {
                    Point2d g1 = new Point2d(a.X, b.Y), g2 = new Point2d(b.X, a.Y);
                    bool itX = Math.Abs(a.X - b.X) <= eps, itY = Math.Abs(a.Y - b.Y) <= eps;
                    Point2d? c = i + 2 < n.Count ? n[i + 2] : (Point2d?)null;
                    Func<Point2d, double> phat = g =>
                    {
                        Vector2d v1 = g - a, v2 = b - g;
                        double p = 0;
                        double dt = truoc.Length > 0 && v1.Length > 0 ? truoc.GetNormal().DotProduct(v1.GetNormal()) : 0;
                        if (dt < -0.5) p += 1; else if (dt > 0.5) p -= 0.25; // quay ngược / đi thẳng tiếp
                        if (c.HasValue)
                        {
                            Vector2d v3 = c.Value - b;
                            bool thang = Math.Abs(v3.X) <= eps || Math.Abs(v3.Y) <= eps;
                            if (thang && v3.Length > eps && v2.Length > 0)
                            {
                                double cs = v2.GetNormal().DotProduct(v3.GetNormal());
                                if (cs < -0.5) p += 1; else if (cs > 0.5) p -= 0.5;
                            }
                        }
                        return p;
                    };
                    // Đoạn ngắn ở đầu a; riêng a là tủ, điểm dây đi về (i = 0) thì ở đầu b.
                    d.Add((itX || itY ? itY == (i > 0) : phat(g1) <= phat(g2)) ? g1 : g2);
                }
                d.Add(b);
                Vector2d cuoi = d[d.Count - 1] - d[d.Count - 2];
                if (cuoi.Length > 0) truoc = cuoi;
                kq.Add(d);
            }
            return kq;
        }

        /// Layer dây, ống, thiết bị theo bảng ở trang Cài đặt (màu, kiểu nét), rồi layer mẫu của bóc khối lượng; tên không có ở đâu thì màu 7. Layer đã có trong bản vẽ thì giữ nguyên.
        static ObjectId DamBaoLopDay(Database db, Transaction tr, string ten)
        {
            LayerTable lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
            if (lt.Has(ten)) return lt[ten];
            string[] r = CaiDat.LopDay().FirstOrDefault(x => string.Equals(x[0], ten, StringComparison.OrdinalIgnoreCase)) ?? KL_DongLopMau(ten);
            short mau;
            if (r == null || !short.TryParse(r[1], out mau) || mau < 1 || mau > 255) mau = 7;
            ObjectId id = DamBaoLayer(db, tr, ten, mau);
            int dn, io = ten.IndexOf("ONG_DN", StringComparison.OrdinalIgnoreCase); // ống nước nét đậm hơn nền, ống chính đậm hơn nhánh (sơ đồ cũng chia ở DN65)
            if (io >= 0 && int.TryParse(ten.Substring(io + 6), out dn)) ((LayerTableRecord)tr.GetObject(id, OpenMode.ForWrite)).LineWeight = dn >= 65 ? LineWeight.LineWeight070 : LineWeight.LineWeight050;
            if (r != null && r[2] != "" && !r[2].Equals("Continuous", StringComparison.OrdinalIgnoreCase))
            {
                LinetypeTable t = (LinetypeTable)tr.GetObject(db.LinetypeTableId, OpenMode.ForRead);
                if (!t.Has(r[2]))
                    foreach (string f in new[] { "acadiso.lin", "acad.lin" })
                    {
                        try { db.LoadLineTypeFile(r[2], f); break; }
                        catch (System.Exception) { }
                    }
                if (t.Has(r[2])) ((LayerTableRecord)tr.GetObject(id, OpenMode.ForWrite)).LinetypeObjectId = t[r[2]];
            }
            return id;
        }

        /// Trang Cài đặt (TKPCCC.UI): layer của bản vẽ đang mở { tên, màu ACI, kiểu nét } để thêm vào bảng layer dây.
        public static List<string[]> DsLopBanVe()
        {
            List<string[]> kq = new List<string[]>();
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            if (doc == null) return kq;
            using (doc.LockDocument())
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (LayerTable)tr.GetObject(doc.Database.LayerTableId, OpenMode.ForRead))
                {
                    LayerTableRecord l = (LayerTableRecord)tr.GetObject(id, OpenMode.ForRead);
                    if (l.IsDependent) continue; // layer của XREF
                    string net = ((LinetypeTableRecord)tr.GetObject(l.LinetypeObjectId, OpenMode.ForRead)).Name;
                    kq.Add(new[] { l.Name, l.Color.IsByAci ? l.Color.ColorIndex.ToString(CultureInfo.InvariantCulture) : "7", net });
                }
                tr.Commit();
            }
            return kq.OrderBy(x => x[0]).ToList();
        }

        /// Trang Cài đặt: tên các kiểu kích thước (DimStyle) của bản vẽ đang mở.
        /// Khung TRẠNG THÁI của palette: số polyline kín trong model space trên PCCC_VUNG và PCCC_LOAITRU { vùng, loại trừ }. Không có bản vẽ: { 0, 0 }.
        public static int[] DemVung()
        {
            int[] kq = new int[2];
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            if (doc == null) return kq;
            using (doc.LockDocument())
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(doc.Database), OpenMode.ForRead);
                foreach (ObjectId id in ms)
                {
                    if (id.ObjectClass.DxfName != "LWPOLYLINE") continue;
                    Polyline pl = (Polyline)tr.GetObject(id, OpenMode.ForRead);
                    if (!KinPl(pl)) continue;
                    if (string.Equals(pl.Layer, LAYER_VUNG, StringComparison.OrdinalIgnoreCase)) kq[0]++;
                    else if (string.Equals(pl.Layer, LAYER_LOAI_TRU, StringComparison.OrdinalIgnoreCase)) kq[1]++;
                }
                tr.Commit();
            }
            return kq;
        }

        public static List<string> DsKieuDim()
        {
            List<string> kq = new List<string>();
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            if (doc == null) return kq;
            using (doc.LockDocument())
            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in (DimStyleTable)tr.GetObject(doc.Database.DimStyleTableId, OpenMode.ForRead))
                {
                    DimStyleTableRecord s = (DimStyleTableRecord)tr.GetObject(id, OpenMode.ForRead);
                    if (!s.IsDependent) kq.Add(s.Name);
                }
                tr.Commit();
            }
            return kq.OrderBy(x => x).ToList();
        }

        /// Vai trò dây của thiết bị (khoá CaiDat.VAI_TRO).
        static string VaiTro(TbBc t, bool heDiaChi)
        {
            if (t.Loai == "dau_bao") return heDiaChi && t.DiaChi ? "dau_bao_dc" : "dau_bao_thuong";
            if (t.Loai == "nut_nhan") return heDiaChi && t.DiaChi ? "nut_nhan_dc" : "nut_nhan_thuong";
            if (t.Loai == "chuong") return "chuong";
            return t.Loai; // zm, cm, r2ml, ngoai_vi
        }

        /// Lưới ô vuông trên hợp các vùng PCCC_VUNG (lỗi 5 KOCHAM 16/11: dây từ sảnh lên dải văn phòng cắt ngang lõi thang máy).
        /// Ô đi được: trong một vùng, hoặc cách hai vùng ≤ Noi (qua tường giữa hai vùng kề nhau), hoặc cách một điểm dừng ≤ 1 m (tủ trong hộp kỹ thuật).
        class LuoiDay
        {
            public double X0, Y0, O, Noi;
            public int Nx, Ny;
            public bool[] Di, Sat; // Sat: ô cách mép vùng ≤ 0,4 m (dây đi vòng tránh bám nét tường)
            public List<List<Point2d>> Vung;
            public List<double[]> Hb; // hộp bao từng vùng nới thêm Noi: ngoài hộp thì cách vùng > Noi, khỏi xét đỉnh
            public List<Point2d> Dung;
            public List<string> Canh; // = KqDayBc.Canh
            public int Ne; // số đoạn đã đi vòng
            public int Ngoai; // số đoạn ra ngoài vùng mà không tìm được đường vòng
        }

        // shortcut: lưới ô 0,25 m tối đa 600 nghìn ô (mặt bằng ~190 x 190 m); lớn hơn thì không né, vẽ gãy góc như cũ.
        static LuoiDay TaoLuoiDay(List<List<Point2d>> vung, List<Point2d> dung, double m)
        {
            // Chỉ vùng gần các điểm dừng (≤ 10 m): bản vẽ nhiều tầng không dựng lưới cả bản vẽ.
            double cach = 10 / m, ax = dung.Min(p => p.X) - cach, ay = dung.Min(p => p.Y) - cach, bx = dung.Max(p => p.X) + cach, by = dung.Max(p => p.Y) + cach;
            vung = vung.Where(z => z.Max(p => p.X) >= ax && z.Min(p => p.X) <= bx && z.Max(p => p.Y) >= ay && z.Min(p => p.Y) <= by).ToList();
            if (vung.Count == 0) return null;
            LuoiDay g = new LuoiDay { O = 0.25 / m, Noi = 0.5 / m, Vung = vung, Dung = dung };
            g.Hb = vung.Select(z => new[] { z.Min(p => p.X) - g.Noi, z.Min(p => p.Y) - g.Noi, z.Max(p => p.X) + g.Noi, z.Max(p => p.Y) + g.Noi }).ToList();
            IEnumerable<Point2d> tat = vung.SelectMany(z => z).Concat(dung);
            g.X0 = tat.Min(p => p.X) - 1 / m; g.Y0 = tat.Min(p => p.Y) - 1 / m;
            g.Nx = (int)((tat.Max(p => p.X) + 1 / m - g.X0) / g.O) + 1; g.Ny = (int)((tat.Max(p => p.Y) + 1 / m - g.Y0) / g.O) + 1;
            if ((long)g.Nx * g.Ny > 600000) return null;
            g.Di = new bool[g.Nx * g.Ny];
            g.Sat = new bool[g.Nx * g.Ny];
            for (int j = 0; j < g.Ny; j++)
            {
                KiemEsc();
                for (int i = 0; i < g.Nx; i++)
                {
                    Point2d p = new Point2d(g.X0 + i * g.O, g.Y0 + j * g.O);
                    g.Di[j * g.Nx + i] = DiDuoc(g, p);
                    g.Sat[j * g.Nx + i] = g.Di[j * g.Nx + i] && VungGan(g, p).Any(z => CachVien(z, p) <= 0.4 / m);
                }
            }
            return g;
        }

        static IEnumerable<List<Point2d>> VungGan(LuoiDay g, Point2d p)
        {
            for (int i = 0; i < g.Vung.Count; i++)
            {
                double[] b = g.Hb[i];
                if (p.X >= b[0] && p.X <= b[2] && p.Y >= b[1] && p.Y <= b[3]) yield return g.Vung[i];
            }
        }

        static bool DiDuoc(LuoiDay g, Point2d p)
        {
            // Qua tường chỉ ở khe giữa HAI vùng (sát mép một vùng thôi là trong tường lõi thang, không đi).
            int gan = 0;
            foreach (List<Point2d> z in VungGan(g, p))
            {
                if (TrongDaGiac(z, p)) return true;
                if (CachVien(z, p) <= g.Noi && ++gan >= 2) return true;
            }
            foreach (Point2d q in g.Dung) if (q.GetDistanceTo(p) <= 4 * g.O) return true;
            return false;
        }

        static bool DoanDiDuoc(LuoiDay g, List<Point2d> d)
        {
            for (int k = 0; k + 1 < d.Count; k++)
            {
                int so = (int)Math.Ceiling(d[k].GetDistanceTo(d[k + 1]) / (g.O / 2));
                for (int i = 0; i <= so; i++) if (!DiDuoc(g, d[k] + (d[k + 1] - d[k]) * ((double)i / Math.Max(so, 1)))) return false;
            }
            return true;
        }

        /// Đoạn gãy góc a -> b ra ngoài vùng: thử góc gãy kia, rồi đường vuông góc ngắn nhất trên lưới (Dijkstra, mỗi lần rẽ phạt 8 ô = 2 m;
        /// ô sát mép vùng ≤ 0,4 m phạt thêm 4 lần: người dùng 16/11, dây vòng qua lõi thang chạy trùng nét tường, nhìn không thấy).
        /// Không tìm được thì giữ đoạn cũ.
        static List<Point2d> NeLoi(LuoiDay g, List<Point2d> d)
        {
            if (g == null || DoanDiDuoc(g, d)) return d;
            Point2d a = d[0], b = d[d.Count - 1];
            foreach (Point2d c in new[] { new Point2d(a.X, b.Y), new Point2d(b.X, a.Y) })
            {
                List<Point2d> t = new List<Point2d> { a, c, b };
                if (DoanDiDuoc(g, t)) { g.Ne++; return t; }
            }
            Func<Point2d, int> o = p => Math.Min(g.Ny - 1, Math.Max(0, (int)Math.Round((p.Y - g.Y0) / g.O))) * g.Nx
                + Math.Min(g.Nx - 1, Math.Max(0, (int)Math.Round((p.X - g.X0) / g.O)));
            int n = g.Nx * g.Ny, s0 = o(a), s1 = o(b);
            int[] dx = { 1, 0, -1, 0 }, dy = { 0, 1, 0, -1 };
            int[] kc = Enumerable.Repeat(int.MaxValue, 4 * n).ToArray(), truoc = new int[4 * n];
            SortedSet<long> hang = new SortedSet<long>();
            for (int h = 0; h < 4; h++) { kc[4 * s0 + h] = 0; truoc[4 * s0 + h] = -1; hang.Add(4 * s0 + h); }
            int cuoi = -1;
            while (hang.Count > 0)
            {
                long k = hang.Min;
                hang.Remove(k);
                int st = (int)(k % (4 * n)), c = (int)(k / (4 * n));
                if (c > kc[st]) continue;
                int o0 = st / 4, h0 = st % 4;
                if (o0 == s1) { cuoi = st; break; }
                int x = o0 % g.Nx, y = o0 / g.Nx;
                for (int h = 0; h < 4; h++)
                {
                    if (h == (h0 + 2) % 4) continue;
                    int x2 = x + dx[h], y2 = y + dy[h];
                    if (x2 < 0 || y2 < 0 || x2 >= g.Nx || y2 >= g.Ny || !g.Di[y2 * g.Nx + x2]) continue;
                    int st2 = 4 * (y2 * g.Nx + x2) + h, c2 = c + 1 + (h == h0 || truoc[st] == -1 ? 0 : 8) + (g.Sat[y2 * g.Nx + x2] ? 4 : 0);
                    if (c2 >= kc[st2]) continue;
                    kc[st2] = c2; truoc[st2] = st;
                    hang.Add((long)c2 * 4 * n + st2);
                }
            }
            if (cuoi < 0) { g.Ngoai++; return d; }
            List<Point2d> o2 = new List<Point2d>();
            for (int st = cuoi; st >= 0; st = truoc[st])
            {
                Point2d p = new Point2d(g.X0 + (st / 4) % g.Nx * g.O, g.Y0 + (st / 4) / g.Nx * g.O);
                if (o2.Count >= 2 && (Math.Abs(o2[o2.Count - 2].X - p.X) < 1e-9 && Math.Abs(o2[o2.Count - 1].X - p.X) < 1e-9
                    || Math.Abs(o2[o2.Count - 2].Y - p.Y) < 1e-9 && Math.Abs(o2[o2.Count - 1].Y - p.Y) < 1e-9)) o2[o2.Count - 1] = p;
                else o2.Add(p);
            }
            o2.Reverse();
            if (o2.Count < 3) { g.Ngoai++; return d; } // cùng hàng / cột ô: đoạn gãy góc thường đã là tốt nhất
            // Ô đầu, ô cuối về đúng a, b: dời đoạn đầu (cuối) cho thẳng hàng với a (b).
            Func<Point2d, Point2d, Point2d, Point2d> doi = (moc, q, ke) => Math.Abs(q.Y - ke.Y) < 1e-9 ? new Point2d(ke.X, moc.Y) : new Point2d(moc.X, ke.Y);
            o2[1] = doi(a, o2[0], o2[1]);
            o2[o2.Count - 2] = doi(b, o2[o2.Count - 1], o2[o2.Count - 2]);
            o2[0] = a; o2[o2.Count - 1] = b;
            g.Ne++;
            return o2;
        }

        /// Vẽ một chuỗi dây qua các điểm dừng n (đã có cả đầu, cuối). lop(i) = layer của đoạn i (n[i] -> n[i+1]). Đoạn liền nhau cùng layer gộp một polyline.
        /// dtcd != null: kéo dây thêm 0,5 m ở mút cuối, đặt điện trở cuối dây (có luoi: đi thẳng mà ra ngoài vùng thì rẽ trái, phải). Trả chiều dài (đơn vị bản vẽ), đếm đoạn xéo vào xeo.
        /// luoi != null: đoạn ra ngoài các vùng PCCC_VUNG thì đi vòng trong vùng (NeLoi). moi: nhận các đối tượng vừa thêm.
        static double VeChuoiDay(Database db, Transaction tr, BlockTableRecord ms, List<Point2d> n, Func<int, string> lop, VatTu dtcd, double eps, ref int xeo, LuoiDay luoi, List<ObjectId> moi)
        {
            if (n.Count < 2) return 0;
            KiemEsc();
            double m = HeSoMet(db), nho = 0.001 / m, dai = 0;
            List<List<Point2d>> doan = DoanVuong(n, eps, nho).Select(d => NeLoi(luoi, d)).ToList();
            if (dtcd != null)
            {
                List<Point2d> c = doan[doan.Count - 1];
                Vector2d h = c[c.Count - 1] - c[c.Count - 2];
                Vector2d u = (h.Length > 1e-9 ? h.GetNormal() : Vector2d.XAxis) * (0.5 / m);
                Point2d cu = c[c.Count - 1], mut = cu + u;
                if (luoi != null)
                {
                    // Nằm trong vùng, không đè lên thiết bị khác hay dây vừa đến.
                    Func<Vector2d, bool> duoc = v => new[] { cu + v / 2, cu + v }.All(q => luoi.Vung.Any(z => TrongDaGiac(z, q)))
                        && !luoi.Dung.Any(q => q.GetDistanceTo(cu) > nho && q.GetDistanceTo(cu + v) < 0.3 / m)
                        && Enumerable.Range(0, c.Count - 1).All(i => DiemTren(new[] { c[i], c[i + 1] }, cu + v).GetDistanceTo(cu + v) >= 0.3 / m);
                    Vector2d[] huong = new[] { u, new Vector2d(-u.Y, u.X), new Vector2d(u.Y, -u.X) }.Where(duoc).Take(1).ToArray();
                    if (huong.Length > 0) mut = cu + huong[0];
                    else luoi.Canh.Add("điện trở cuối dây ở (" + SoVN(mut.X, "0.##") + ", " + SoVN(mut.Y, "0.##") + ") nằm ngoài PCCC_VUNG hoặc đè thiết bị khác: dời tay");
                }
                c.Add(mut);
                moi.Add(ChenThietBi(db, tr, dtcd, new Point3d(mut.X, mut.Y, 0), 0.001 / m, 0));
            }
            int i0 = 0;
            while (i0 < doan.Count)
            {
                string l = lop(i0);
                List<Point3d> ps = new List<Point3d>();
                int i = i0;
                for (; i < doan.Count && lop(i) == l; i++)
                    foreach (Point2d q in doan[i])
                        if (ps.Count == 0 || new Point2d(ps[ps.Count - 1].X, ps[ps.Count - 1].Y).GetDistanceTo(q) > 1e-9) ps.Add(new Point3d(q.X, q.Y, 0));
                if (ps.Count >= 2)
                {
                    for (int k = 0; k + 1 < ps.Count; k++)
                        if (Math.Abs(ps[k].X - ps[k + 1].X) > nho && Math.Abs(ps[k].Y - ps[k + 1].Y) > nho) xeo++;
                    Polyline pl = TaoPline(ps, false, DamBaoLopDay(db, tr, l));
                    ms.AppendEntity(pl);
                    tr.AddNewlyCreatedDBObject(pl, true);
                    moi.Add(pl.ObjectId);
                    dai += pl.Length;
                }
                i0 = i;
            }
            return dai;
        }

        /// Gán mỗi thiết bị cho module gần nhất (Manhattan).
        static Dictionary<TbBc, List<TbBc>> GanModule(List<TbBc> ds, List<TbBc> mod)
        {
            Dictionary<TbBc, List<TbBc>> kq = mod.ToDictionary(x => x, x => new List<TbBc>());
            foreach (TbBc t in ds) kq[mod.OrderBy(x => Mh(x.P, t.P)).First()].Add(t);
            return kq;
        }

        static void DayBcTay()
        {
            Document doc = AcApp.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            KiemDonVi(doc);
            FileDanhMuc dm = DocDanhMuc();
            PromptKeywordOptions ko = new PromptKeywordOptions("\nHệ báo cháy");
            ko.Keywords.Add("Thuong"); ko.Keywords.Add("DiaChi");
            ko.Keywords.Default = CaiDat.Doc("he_bc", "Thuong") == "DiaChi" ? "DiaChi" : "Thuong";
            ko.AllowNone = true;
            PromptResult kr = ed.GetKeywords(ko);
            if (kr.Status == PromptStatus.Cancel) return;
            bool diaChi = (kr.Status == PromptStatus.OK && kr.StringResult != "" ? kr.StringResult : ko.Keywords.Default) == "DiaChi";
            CaiDat.Luu("he_bc", diaChi ? "DiaChi" : "Thuong");
            PromptSelectionOptions so = new PromptSelectionOptions();
            so.MessageForAdding = "\nQuét chọn thiết bị báo cháy của một zone (đầu báo, nút nhấn, chuông" + (diaChi ? ", module ZM, CM, R2ML" : "") + "; có tủ TTBC thì chọn luôn): ";
            PromptSelectionResult sr = ed.GetSelection(so, new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "INSERT") }));
            if (sr.Status != PromptStatus.OK) return;

            List<TbBc> ds = new List<TbBc>();
            int trongBlock = 0, khoiTo = 0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BoiCanh bc = new BoiCanh { Tr = tr, Dm = dm, Alias = DocAlias() };
                foreach (ObjectId id in sr.Value.GetObjectIds())
                {
                    BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                    if (br == null || br is Table) continue;
                    TbBc t = PhanLoaiBc(br, bc);
                    if (t != null) ds.Add(t);
                    else if (MaThietBi(br, bc) == null && CanhTbLong(br, br.BlockTransform, bc) > 0) trongBlock++;
                    else if (MaThietBi(br, bc) == null && PhanLoaiBc(br, bc, true) != null) khoiTo++;
                }
                tr.Commit();
            }
            TbBc tu = ds.FirstOrDefault(t => t.Loai == "tu");
            ds.RemoveAll(t => t.Loai == "tu");
            if (ds.Count == 0) throw new System.Exception("vùng chọn không có thiết bị báo cháy nào (đầu báo, nút nhấn, chuông, module)");
            Point2d T;
            if (tu != null) T = tu.P;
            else
            {
                PromptPointResult pr = ed.GetPoint("\nBấm vị trí tủ TTBC (hoặc điểm dây đi về tủ): ");
                if (pr.Status != PromptStatus.OK) return;
                Point3d q = pr.Value.TransformBy(ed.CurrentUserCoordinateSystem);
                T = new Point2d(q.X, q.Y);
            }

            VatTu dtcd = TimMa(dm, "BC_DTCD");
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                bool co = ((BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead)).Has("BC_DTCD");
                tr.Commit();
                if (!co) NapVaoBanVe(doc, dm);
            }

            KqDayBc kq;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                kq = VeDayBc(db, tr, dtcd, ds, T, diaChi, null);
                tr.Commit();
            }
            List<string> bao = new List<string>();
            if (kq.Bo.Count > 0) bao.Add("bo_module=" + kq.Bo.Count + " (hệ thường không nối module)");
            if (trongBlock > 0) bao.Add("trong_block=" + trongBlock + " (thiết bị nằm trong block, chưa nối dây: EXPLODE block rồi chạy lại)");
            if (khoiTo > 0) bao.Add("khoi_to=" + khoiTo + " (khối không mã trên 3 m có chữ giống thiết bị, chưa nối dây)");
            MachBc vong = kq.Mach.FirstOrDefault(x => x.Loai == "vong");
            if (vong != null) bao.Add("vong=" + vong.So + " m_vong=" + Math.Round(vong.M, 2).ToString(CultureInfo.InvariantCulture));
            Func<string, double> met = loai => Math.Round(kq.Mach.Where(x => x.Loai == loai).Sum(x => x.M), 2);
            ed.WriteMessage("\n[TKPCCC] PCCC_DAYBC he=" + (diaChi ? "dia_chi" : "thuong") + " tin_hieu=" + ds.Count(LaTinHieu)
                + " m=" + met("tin_hieu").ToString(CultureInfo.InvariantCulture) + " dtcd=" + kq.Mach.Count(x => x.Dtcd)
                + " chuong=" + ds.Count(LaChuong) + " m_chuong=" + met("chuong").ToString(CultureInfo.InvariantCulture)
                + (bao.Count > 0 ? " " + string.Join(" ", bao) : "") + " xeo=" + kq.Xeo + (kq.Luoi != null ? " ne_loi=" + kq.Luoi.Ne : "") + (tu != null ? " (tủ: block BC_TT trong vùng chọn)" : "")
                + (kq.Canh.Count > 0 ? " canh_bao=" + string.Join("; ", kq.Canh) : ""));
        }

        const string DAU_DAY_BC = "day_bc"; // khoá XData trên dây và điện trở cuối: các nét cùng một mạch mang cùng một trị "lượt vẽ.số mạch"

        const string DAU_TIA = "day_tia";   // khoá XData trên nét đầu báo -> đèn báo phòng ("tuyen" kiểu "tia"): không phải dây zone

        /// Đỉnh dây có nối thiết bị của mạch (chỉ số ghi trong XData lúc vẽ); góc gãy tình cờ rơi vào thiết bị của mạch khác thì không tính.
        /// Người dùng đã thêm bớt đỉnh (sua = true): mọi đỉnh.
        static List<Point2d> DiemNoi(Polyline pl, Dictionary<string, string> xd, out bool sua)
        {
            List<Point2d> p = DinhPl(pl);
            string s;
            sua = !xd.TryGetValue(DAU_DAY_BC + "_n", out s) || s != p.Count.ToString(CultureInfo.InvariantCulture);
            if (sua) return p;
            List<Point2d> kq = new List<Point2d>();
            for (int i = 0; xd.TryGetValue(DAU_DAY_BC + "_" + i, out s); i++) kq.AddRange(s.Split(',').Where(x => x != "").Select(x => p[int.Parse(x, CultureInfo.InvariantCulture)]));
            return kq;
        }

        class MachBc
        {
            public string Ten, Loai; // tin_hieu (mạch hở), vong (mạch vòng địa chỉ), chuong (mạch cụt)
            public int So, Module;   // thiết bị trên mạch (mạch vòng: kể cả module); module trên mạch
            public double M;         // m
            public bool Dtcd;
            public string HModule;   // handle module mà mạch nhánh nối về
        }

        class KqDayBc
        {
            public List<MachBc> Mach = new List<MachBc>();
            public List<TbBc> Bo = new List<TbBc>(); // module trong vùng chọn mà hệ thường không nối
            public List<ObjectId> Moi = new List<ObjectId>();
            public LuoiDay Luoi;
            public int Xeo;
            public List<string> Canh = new List<string>();
        }

        static bool LaTinHieu(TbBc t) { return t.Loai == "dau_bao" || t.Loai == "nut_nhan"; }
        static bool LaChuong(TbBc t) { return t.Loai == "chuong" || t.CoChuong; }

        /// Lõi chung của lệnh PCCC_DAYBC và thao tác "day_bc": tính và vẽ dây cho các thiết bị ds (không gồm tủ) về điểm T. Thiếu module thì ném lỗi trước khi vẽ.
        /// tenZone: ghi vào dấu (null = không ghi).
        static KqDayBc VeDayBc(Database db, Transaction tr, VatTu dtcd, List<TbBc> ds, Point2d T, bool diaChi, string tenZone)
        {
            double m = HeSoMet(db), eps = 0.3 / m;
            KqDayBc kq = new KqDayBc { Luoi = TaoLuoiDay(VungCoSan(db), ds.Select(t => t.P).Concat(new[] { T }).ToList(), m) };
            if (kq.Luoi != null) kq.Luoi.Canh = kq.Canh;
            List<TbBc> tinHieu = ds.Where(LaTinHieu).ToList(), chuong = ds.Where(LaChuong).ToList();
            // Thiết bị tại một điểm dừng (để chọn layer đoạn); điểm trùng thì lấy thiết bị đầu.
            Func<List<TbBc>, Point2d, TbBc> tai = (nhom, q) => nhom.FirstOrDefault(t => t.P == q);
            BlockTableRecord ms = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
            string luot = Guid.NewGuid().ToString("N").Substring(0, 12);
            // Ghi một mạch nối các thiết bị tb: ve trả chiều dài (đơn vị bản vẽ) và các đối tượng đã thêm.
            Action<MachBc, IEnumerable<TbBc>, Func<List<ObjectId>, double>> ghi = (x, tb, ve) =>
            {
                List<ObjectId> moi = new List<ObjectId>();
                x.M = ve(moi) * m;
                string dau = luot + "." + kq.Mach.Count;
                foreach (ObjectId id in moi)
                {
                    Entity e = (Entity)tr.GetObject(id, OpenMode.ForWrite, false, true);
                    Dictionary<string, string> xd = new Dictionary<string, string> { { DAU_DAY_BC, dau } };
                    if (tenZone != null) xd[DAU_DAY_BC + "_ten"] = tenZone;
                    if (e is Polyline)
                    {
                        List<Point2d> p = DinhPl((Polyline)e);
                        List<int> noi = Enumerable.Range(0, p.Count).Where(i => tb.Any(t => t.P.GetDistanceTo(p[i]) <= 0.001 / m)).ToList();
                        xd[DAU_DAY_BC + "_n"] = p.Count.ToString(CultureInfo.InvariantCulture);
                        for (int i = 0; i < noi.Count; i += 40) xd[DAU_DAY_BC + "_" + i / 40] = string.Join(",", noi.Skip(i).Take(40)); // một chuỗi XData tối đa 255 ký tự
                    }
                    TT_GhiXData(db, tr, e, xd);
                }
                kq.Moi.AddRange(moi);
                kq.Mach.Add(x);
            };
            // Mạch hở tín hiệu từ "goc" (mod = null: tủ) qua nhóm, gắn điện trở cuối dây. Hệ thường: thiết bị cuối là thiết bị xa tủ nhất (người dùng 16/11:
            // điện trở cuối dây đặt ở điểm xa tủ nhất cho tiết kiệm dây); nhóm về ZM thì cuối tự do (đường ngắn nhất).
            Action<string, TbBc, List<TbBc>> machHo = (ten, mod, nhom) =>
            {
                if (nhom.Count == 0) return;
                Point2d goc = mod != null ? mod.P : T;
                TbBc xa = mod == null ? nhom.OrderByDescending(t => Mh(goc, t.P)).First() : null;
                List<Point2d> n = ChuoiDung(goc, xa != null ? xa.P : (Point2d?)null,
                    nhom.Where(t => t.Loai == "dau_bao" && t != xa).Select(t => t.P).ToList(),
                    nhom.Where(t => t.Loai != "dau_bao" && t != xa).Select(t => t.P).ToList(), eps);
                ghi(new MachBc { Ten = ten, Loai = "tin_hieu", So = nhom.Count, Dtcd = true, HModule = mod == null ? null : mod.H }, nhom,
                    moi => VeChuoiDay(db, tr, ms, n, i => CaiDat.DayVaiTro(VaiTro(tai(nhom, n[i + 1]), false)), dtcd, eps, ref kq.Xeo, kq.Luoi, moi));
            };
            List<List<Point2d>> nguon = null; // cây nguồn 24 V chung: tủ -> các module có chuông, rẽ T, mỗi nhánh kết thúc ở một module
            // Dây chuông mạch cụt kiểu xương cá: tủ -> (module) rồi cây nhánh vuông góc tới các chuông.
            Action<string, TbBc, List<TbBc>> dayChuong = (ten, mod, nhom) =>
            {
                if (nhom.Count == 0) return;
                string l = CaiDat.DayVaiTro("chuong");
                ghi(new MachBc { Ten = ten, Loai = "chuong", So = nhom.Count, HModule = mod == null ? null : mod.H }, mod == null ? nhom : nhom.Concat(new[] { mod }), moi =>
                {
                    double dai = mod == null ? 0 : VeChuoiDay(db, tr, ms, nguon.First(x => x[x.Count - 1] == mod.P), i => l, null, eps, ref kq.Xeo, null, moi);
                    foreach (List<Point2d> nhanh in CayXuongCa(mod != null ? mod.P : T, nhom.Select(t => t.P).ToList(), 0.001 / m, kq.Luoi))
                        dai += VeChuoiDay(db, tr, ms, nhanh, i => l, null, eps, ref kq.Xeo, null, moi);
                    return dai;
                });
            };

            if (!diaChi)
            {
                kq.Bo = ds.Where(t => !LaTinHieu(t) && t.Loai != "chuong").ToList();
                machHo("TIN_HIEU", null, tinHieu);
                dayChuong("CHUONG", null, chuong);
                return kq;
            }
            List<TbBc> vong = ds.Where(t => LaTinHieu(t) && t.DiaChi || t.Loai == "zm" || t.Loai == "cm" || t.Loai == "r2ml" || t.Loai == "ngoai_vi").ToList();
            List<TbBc> thuong = tinHieu.Where(t => !t.DiaChi).ToList();
            List<TbBc> zm = ds.Where(t => t.Loai == "zm").ToList(), cm = ds.Where(t => t.Loai == "cm").ToList(), r2 = ds.Where(t => t.Loai == "r2ml").ToList();
            List<TbBc> chThuong = chuong.Where(t => !t.DiaChi).ToList(), chDc = chuong.Where(t => t.DiaChi).ToList();
            if (thuong.Count > 0 && zm.Count == 0)
                throw new System.Exception(thuong.Count + " đầu báo / nút nhấn thường cần module ZM: đặt ZM (mã BC_ZM) rồi chọn lại, hoặc dùng thiết bị địa chỉ (BC_KHOI_DC, BC_NUTAN_DC)");
            if (chThuong.Count > 0 && cm.Count == 0)
                throw new System.Exception(chThuong.Count + " chuông thường cần module CM: đặt CM (mã BC_CM) rồi chọn lại");
            if (chDc.Count > 0 && r2.Count == 0)
                throw new System.Exception(chDc.Count + " chuông địa chỉ cần module nguồn R2ML: đặt R2ML (mã BC_R2ML) rồi chọn lại");
            if (vong.Count == 0) throw new System.Exception("hệ địa chỉ không có thiết bị nào trên mạch vòng (đầu báo, nút nhấn địa chỉ, module)");
            // Mạch vòng: tủ -> thiết bị địa chỉ + module -> về tủ; đoạn về tủ theo layer thiết bị cuối.
            List<Point2d> v = ChuoiDung(T, T, vong.Where(t => t.Loai == "dau_bao").Select(t => t.P).ToList(),
                vong.Where(t => t.Loai != "dau_bao").Select(t => t.P).ToList(), eps);
            ghi(new MachBc { Ten = "VONG", Loai = "vong", So = vong.Count, Module = vong.Count(t => !LaTinHieu(t)) }, vong,
                moi => VeChuoiDay(db, tr, ms, v, i => CaiDat.DayVaiTro(VaiTro(tai(vong, i + 1 < v.Count - 1 ? v[i + 1] : v[i]) ?? vong[0], true)), null, eps, ref kq.Xeo, kq.Luoi, moi));
            int k = 0;
            double tran = zm.Count > 0 ? TranZm(kq.Canh) : 0;
            foreach (KeyValuePair<TbBc, List<TbBc>> x in GanModule(thuong, zm))
            {
                machHo("ZM" + ++k, x.Key, x.Value);
                // Chỉ báo, không tự chia lại: chia zone theo khu là việc của người thiết kế.
                int dauBao = x.Value.Count(t => t.Loai == "dau_bao");
                if (x.Value.Count == 0) kq.Canh.Add("ZM" + k + " (handle " + x.Key.H + ") không có đầu báo, nút ấn thường nào về: dời ZM về gần khu của nó rồi gọi lại");
                else if (dauBao > tran) kq.Canh.Add("ZM" + k + " (handle " + x.Key.H + ") có " + dauBao + " đầu báo, quá " + SoVN(tran, "0.##") + ": thêm ZM, hoặc dời từng ZM về gần khu của nó rồi gọi lại");
            }
            Dictionary<TbBc, List<TbBc>> nhomCm = GanModule(chThuong, cm), nhomR2 = GanModule(chDc, r2);
            nguon = CayXuongCa(T, nhomCm.Concat(nhomR2).Where(x => x.Value.Count > 0).Select(x => x.Key.P).ToList(), 0.001 / m, kq.Luoi);
            k = 0;
            foreach (KeyValuePair<TbBc, List<TbBc>> x in nhomCm) dayChuong("CM" + ++k, x.Key, x.Value);
            k = 0;
            foreach (KeyValuePair<TbBc, List<TbBc>> x in nhomR2) dayChuong("R2ML" + ++k, x.Key, x.Value);
            return kq;
        }

        /// Số đầu báo thường tối đa một ZM (so_do_dia_chi.json, cùng trị với so_do bc_dc). Thiếu tệp thì không kiểm.
        static double TranZm(List<string> canh)
        {
            string tep = Path.Combine(ThuMuc, "so_do_dia_chi.json");
            if (!File.Exists(tep)) return double.MaxValue;
            try { return D(((Dictionary<string, object>)((Dictionary<string, object>)new JavaScriptSerializer().DeserializeObject(File.ReadAllText(tep)))["toi_da_zm"])["gia_tri"]); }
            catch (System.Exception ex) { canh.Add("không đọc được toi_da_zm của so_do_dia_chi.json nên chưa kiểm số đầu báo một ZM: " + ex.Message); return double.MaxValue; }
        }

        // ---------- Thao tác spec "day_bc" ----------

        /// Một nét có dấu DAU_DAY_BC (dây, điện trở cuối) và các điểm nó nối thiết bị.
        class NetCu
        {
            public Entity E;
            public string Dau, Ten; // Dau = "lượt.số mạch"
            public List<Point2d> Noi = new List<Point2d>();
            public bool Sua;
            public string Luot { get { return Dau.Split('.')[0]; } }
        }

        static bool TrongHopBc(Extents3d? x, Point2d p, double tol)
        {
            return x.HasValue && p.X >= x.Value.MinPoint.X - tol && p.X <= x.Value.MaxPoint.X + tol && p.Y >= x.Value.MinPoint.Y - tol && p.Y <= x.Value.MaxPoint.Y + tol;
        }

        /// Dây cũ phải xoá trước khi nối lại các thiết bị ds (chỉ đọc; chạy trước khi mở transaction lồng).
        /// - Mạch có dấu (lệnh hoặc thao tác đã vẽ) còn chạm thiết bị được chọn: xoá trọn mạch kể cả điện trở cuối.
        /// - Mạch có dấu mà mọi chỗ nối không còn thiết bị (đã dời, đã xoá), nằm ở vùng này: cùng lượt vẽ với mạch trên hoặc cùng "ten" zone thì xoá; không thì báo handle
        ///   ở canh, như mạch chỉ còn một phần thiết bị mà vùng chọn không chạm tới.
        /// - Dây, điện trở không có dấu (vẽ tay, ong, tuyen, PCCC_DAY): không tự xoá, ném lỗi kèm handle để không chồng dây. Nét đầu báo ra đèn báo phòng thì bỏ qua.
        /// Chép mặt bằng sang tầng khác thì dấu cũng được chép: một mạch là các nét cùng dấu VÀ chạm nhau, không đụng tầng kia.
        static List<NetCu> DayBcCu(GoiSpec g, BoiCanh bc, List<TbBc> ds, Lazy<List<TbBc>> tatTb, Point2d T, string ten, List<string> canh)
        {
            double m = HeSoMet(g.Db), tol = 0.001 / m;
            HashSet<string> lop = new HashSet<string>(CaiDat.VAI_TRO.Select(v => CaiDat.DayVaiTro(v[0]))
                .Concat(g.Dm.vat_tu.Where(v => v.loai == "tuyen" && v.ma.StartsWith("DAY_", StringComparison.Ordinal)).Select(v => CaiDat.TenLop(v.ma))), StringComparer.OrdinalIgnoreCase);
            Lazy<List<Extents3d?>> den = new Lazy<List<Extents3d?>>(() => Loc(g, null, null).OfType<BlockReference>()
                .Where(b => !(b is Table)).Where(b => LaDenPhong(MaThietBi(b, bc))).Select(b => HopBao(b)).ToList());
            Func<Point2d, bool> canhTb = p => ds.Any(t => Math.Abs(t.P.GetDistanceTo(p) - 0.5 / m) <= tol); // chỗ VeChuoiDay, PCCC_DAY đặt điện trở cuối dây
            List<NetCu> cu = new List<NetCu>();
            List<string> tay = new List<string>();
            foreach (ObjectId id in g.Ms)
            {
                Entity e = g.Tr.GetObject(id, OpenMode.ForRead) as Entity;
                Polyline pl = e as Polyline;
                BlockReference br = e is Table ? null : e as BlockReference;
                if (pl == null && br == null && !(e is Line)) continue;
                Dictionary<string, string> xd = TT_DocXData(e);
                NetCu n = new NetCu { E = e };
                if (xd.TryGetValue(DAU_DAY_BC, out n.Dau))
                {
                    xd.TryGetValue(DAU_DAY_BC + "_ten", out n.Ten);
                    if (pl != null) n.Noi = DiemNoi(pl, xd, out n.Sua);
                    cu.Add(n);
                }
                else if (br != null) { if (canhTb(new Point2d(br.Position.X, br.Position.Y)) && MaThietBi(br, bc) == "BC_DTCD") tay.Add(e.Handle.ToString()); }
                else if (lop.Contains(e.Layer) && !xd.ContainsKey(DAU_TIA))
                {
                    // Vẽ tay: đỉnh ở tâm thiết bị, hoặc đầu nét dừng ở mép ký hiệu.
                    List<Point2d> mep = MutNet(e).Select(p => new Point2d(p.X, p.Y)).ToList(), dinh = pl != null ? DinhPl(pl) : mep;
                    int cham = ds.Count(t => dinh.Any(p => t.P.GetDistanceTo(p) <= tol) || mep.Any(p => TrongHopBc(t.Hop, p, tol)));
                    if (cham > 1 || cham == 1 && !den.Value.Any(x => mep.Any(p => TrongHopBc(x, p, tol)))) tay.Add(e.Handle.ToString());
                }
            }
            if (tay.Count > 0)
                throw new System.Exception("day_bc: thiết bị đã có " + tay.Count + " dây, điện trở cuối không do day_bc vẽ (handle " + string.Join(", ", tay.Take(20)) + (tay.Count > 20 ? ", ..." : "")
                    + "), vẽ thêm là chồng dây: xoá bằng {\"op\":\"xoa\",\"h\":[...]} rồi gọi lại, hoặc chọn thiết bị bằng \"h\" để bỏ các thiết bị đã nối. Nét ra đèn báo phòng thì đừng xoá: đặt đèn BC_CHI_THI ở đầu nét, hoặc vẽ bằng tuyen \"tia\"");

            Func<Point3d, Entity, bool> tren = (p, e) => (e is Curve ? ((Curve)e).GetClosestPointTo(p, false) : ((BlockReference)e).Position).DistanceTo(p) <= tol;
            List<List<NetCu>> xoa = new List<List<NetCu>>(), con = new List<List<NetCu>>();
            while (cu.Count > 0)
            {
                List<NetCu> x = new List<NetCu> { cu[0] };
                cu.RemoveAt(0);
                for (int i = 0; i < x.Count; i++) // x dài thêm trong lúc duyệt: lan hết mạch
                    foreach (NetCu y in cu.Where(y => y.Dau == x[i].Dau && (MutNet(y.E).Any(p => tren(p, x[i].E)) || MutNet(x[i].E).Any(p => tren(p, y.E)))).ToList())
                    {
                        cu.Remove(y);
                        x.Add(y);
                    }
                bool cham = x.Any(y => y.Noi.Any(p => ds.Any(t => t.P.GetDistanceTo(p) <= tol)))
                    || x.All(y => y.E is BlockReference) && MutNet(x[0].E).Any(p => canhTb(new Point2d(p.X, p.Y))); // điện trở còn lại sau khi dây bị xoá tay
                (cham ? xoa : con).Add(x);
            }
            HashSet<string> luot = new HashSet<string>(xoa.Select(x => x[0].Luot));
            Extents3d vung = new Extents3d(new Point3d(T.X, T.Y, 0), new Point3d(T.X, T.Y, 0));
            foreach (TbBc t in ds) vung.AddPoint(new Point3d(t.P.X, t.P.Y, 0));
            foreach (NetCu y in xoa.SelectMany(x => x)) { Extents3d? h = HopBao(y.E); if (h.HasValue) vung.AddExtents(h.Value); }
            double[] o = { vung.MinPoint.X, vung.MinPoint.Y, vung.MaxPoint.X, vung.MaxPoint.Y };
            List<string> hong = new List<string>();
            foreach (List<NetCu> x in con)
            {
                bool gan = x.Any(y => GiaoHop(y.E, o)), cungTen = ten != null && x[0].Ten == ten;
                if (!gan && !cungTen) continue;
                List<Point2d> noi = x.SelectMany(y => y.Noi).ToList();
                int du = noi.Count(p => tatTb.Value.Any(t => t.P.GetDistanceTo(p) <= tol));
                if (du > 0 && (du == noi.Count || x.Any(y => y.Sua))) continue;
                if (du == 0 && gan && (cungTen || luot.Contains(x[0].Luot))) xoa.Add(x);
                else hong.AddRange(x.Select(y => y.E.Handle.ToString()));
            }
            if (hong.Count > 0)
                canh.Add("dây báo cháy cũ còn nối tới chỗ không còn thiết bị (handle " + string.Join(", ", hong.Take(20)) + (hong.Count > 20 ? ", ..." : "") + "): soát lại, thừa thì xoá bằng {\"op\":\"xoa\",\"h\":[...]}");
            return xoa.SelectMany(x => x).ToList();
        }

        /// Hai đầu dây; điện trở cuối: điểm chèn.
        static Point3d[] MutNet(Entity e) { Curve c = e as Curve; return c != null ? new[] { c.StartPoint, c.EndPoint } : new[] { ((BlockReference)e).Position }; }

        /// {"op":"day_bc","hop"|"h"|"l":..., "tu":[x,y], "he":"thuong"|"dia_chi", "ten":"ZONE 1"}: như lệnh PCCC_DAYBC cho MỘT zone. Bỏ "tu": lấy block BC_TT trong vùng chọn;
        /// bỏ "he": hệ dùng lần trước của lệnh (trang Báo cháy). Gọi lại thì thay dây cũ. Lỗi giữa chừng thì bản vẽ giữ nguyên.
        static void OpDayBc(GoiSpec g, Dictionary<string, object> o)
        {
            string l = LayChu(o, "l", null);
            double[] hop = HopOp(g, o);
            HashSet<string> h = HandleOp(o);
            if (l == null && hop == null && h == null) throw new System.Exception("day_bc cần \"hop\" [x1,y1,x2,y2], \"h\" [handle] hoặc \"l\" (layer, cho phép đuôi *) để chọn thiết bị của một zone");
            string he = LayChu(o, "he", CaiDat.Doc("he_bc", "Thuong") == "DiaChi" ? "dia_chi" : "thuong");
            if (he != "thuong" && he != "dia_chi") throw new System.Exception("day_bc: \"he\" phải là \"thuong\" hoặc \"dia_chi\", không phải \"" + he + "\"");

            List<object> khongNoi = new List<object>();
            Action<string, string> bo = (ma, lyDo) => khongNoi.Add(new Dictionary<string, object> { { "h", ma }, { "ly_do", lyDo } });
            BoiCanh bc = new BoiCanh { Tr = g.Tr, Dm = g.Dm, Alias = DocAlias() };
            List<Entity> chon = Loc(g, l, hop, h);
            List<TbBc> ds = new List<TbBc>();
            foreach (Entity e in chon)
            {
                BlockReference br = e is Table ? null : e as BlockReference;
                TbBc t = br == null ? null : PhanLoaiBc(br, bc);
                LayerTableRecord lp = (LayerTableRecord)g.Tr.GetObject(e.LayerId, OpenMode.ForRead);
                if (t != null && h == null && (lp.IsFrozen || lp.IsOff)) { bo(t.H, "layer " + lp.Name + " đang tắt hoặc đóng băng: muốn nối thì bật layer, hoặc chọn bằng \"h\""); continue; }
                if (t != null) { ds.Add(t); continue; }
                string ma = br == null ? null : MaThietBi(br, bc);
                if (br != null && ma == null && CanhTbLong(br, br.BlockTransform, bc) > 0)
                    bo(e.Handle.ToString(), "thiết bị báo cháy nằm trong block " + TenBlock(br, g.Tr) + ": EXPLODE block (XREF thì BIND trước) rồi gọi lại");
                else if (br != null && ma == null && PhanLoaiBc(br, bc, true) != null)
                    bo(e.Handle.ToString(), "khối không mã trên 3 m, chỉ có chữ giống thiết bị (" + TenBlock(br, g.Tr) + "), chưa nối: đúng là thiết bị thì gán mã, chứa thiết bị bên trong thì EXPLODE");
                else if (ma != "BC_DTCD" && (h != null || ma != null && ma.StartsWith("BC_", StringComparison.Ordinal) && !LaDenPhong(ma)))
                    bo(e.Handle.ToString(), br == null ? "không phải block thiết bị" : "plugin chưa nối dây cho loại này: " + (ma ?? TenBlock(br, g.Tr)));
            }
            // Ký hiệu bị mép hộp cắt mà điểm nối nằm trong hộp; điểm nối ở ngoài là thiết bị của zone bên, không báo.
            if (hop != null && h == null)
                foreach (BlockReference br in Loc(g, l, hop, null, true).Except(chon).OfType<BlockReference>().Where(b => !(b is Table)))
                {
                    TbBc t = PhanLoaiBc(br, bc);
                    if (t != null && t.Loai != "tu" && t.P.X >= hop[0] && t.P.X <= hop[2] && t.P.Y >= hop[1] && t.P.Y <= hop[3])
                        bo(t.H, "ký hiệu cắt mép \"hop\", chưa nối: nới \"hop\" cho trùm cả ký hiệu, hoặc chọn bằng \"h\"");
                }
            if (h != null)
                foreach (string x in h.Where(x => !chon.Any(e => e.Handle.ToString() == x))) bo(x, "không thấy đối tượng này trong không gian đang vẽ (hoặc nằm ngoài \"hop\", \"l\")");
            List<TbBc> tu = ds.Where(t => t.Loai == "tu").ToList();
            ds.RemoveAll(t => t.Loai == "tu");
            if (ds.Count == 0) throw new System.Exception("vùng chọn không có thiết bị báo cháy nào (đầu báo, nút nhấn, chuông, module)");
            bool coTu = Lay(o, "tu") != null;
            if (!coTu && tu.Count == 0) throw new System.Exception("day_bc cần \"tu\" [x,y] (vị trí tủ hoặc điểm dây đi về tủ), vì vùng chọn không có tủ BC_TT");
            Point3d q = coTu ? P(g, o["tu"], "tu") : Point3d.Origin;
            if (!coTu) foreach (TbBc t in tu.Skip(1)) bo(t.H, "vùng chọn có " + tu.Count + " tủ, dây về tủ " + tu[0].H + "; muốn về tủ khác thì ghi \"tu\" [x,y]");

            Point2d T = coTu ? new Point2d(q.X, q.Y) : tu[0].P;
            string ten = LayChu(o, "ten", null);
            List<string> canh = new List<string>();
            // Mọi thiết bị của bản vẽ (trừ tủ): chỉ quét khi có dây cũ.
            Lazy<List<TbBc>> tatTb = new Lazy<List<TbBc>>(() => Loc(g, null, null).OfType<BlockReference>().Where(b => !(b is Table)).Select(b => PhanLoaiBc(b, bc))
                .Where(t => t != null && t.Loai != "tu").ToList());
            KqDayBc kq;
            List<NetCu> xoa = DayBcCu(g, bc, ds, tatTb, T, ten, canh);
            using (Transaction tr = g.Db.TransactionManager.StartTransaction()) // lồng trong transaction của gói: lỗi thì trả lại cả dây cũ
            {
                foreach (NetCu y in xoa) ((Entity)tr.GetObject(y.E.ObjectId, OpenMode.ForWrite, false, true)).Erase();
                kq = VeDayBc(g.Db, tr, TimMa(g.Dm, "BC_DTCD"), ds, T, he == "dia_chi", ten);
                tr.Commit();
            }
            g.Xoa += xoa.Count;
            g.Ve += kq.Moi.Count;
            foreach (ObjectId id in kq.Moi) { Extents3d? x = HopBao((Entity)g.Tr.GetObject(id, OpenMode.ForRead)); if (x.HasValue) MoHop(g, x.Value); }
            foreach (TbBc t in kq.Bo) bo(t.H, "hệ thường không nối module");
            if (xoa.Count > 0)
            {
                double tol = 0.001 / HeSoMet(g.Db);
                foreach (TbBc t in tatTb.Value)
                    if (!ds.Any(d => d.H == t.H) && xoa.Any(y => y.Noi.Any(p => p.GetDistanceTo(t.P) <= tol)))
                        bo(t.H, "ngoài vùng chọn, mất dây vì mạch cũ đi qua nó đã bị thay: gọi lại với vùng chọn gồm cả thiết bị này");
            }

            if (kq.Luoi == null) canh.Add("không có PCCC_VUNG quanh thiết bị (hoặc mặt bằng quá rộng) nên dây đi thẳng, không né lõi thang, WC; có vùng thì dây chỉ né chỗ ngoài vùng, tường giữa hai phòng kề nhau vẫn đi xuyên");
            else if (kq.Luoi.Ngoai > 0) canh.Add(kq.Luoi.Ngoai + " đoạn dây ra ngoài PCCC_VUNG, không có đường vòng");
            if (kq.Xeo > 0) canh.Add(kq.Xeo + " đoạn xéo");
            canh.AddRange(kq.Canh);
            Dictionary<string, object> r = new Dictionary<string, object> { { "ten", ten ?? "ZONE " + (g.KqDayBc.Count + 1) }, { "he", he } };
            r["mach"] = kq.Mach.Select(x =>
            {
                Dictionary<string, object> d = new Dictionary<string, object> { { "ten", x.Ten }, { "loai", x.Loai }, { "so", x.So }, { "m", Math.Round(x.M, 2) }, { "module", x.Module }, { "dtcd", x.Dtcd } };
                if (x.HModule != null) d["h_module"] = x.HModule;
                return d;
            }).ToList();
            r["m"] = Math.Round(kq.Mach.Sum(x => x.M), 2);
            if (kq.Luoi != null) r["ne_loi"] = kq.Luoi.Ne;
            r["khong_noi"] = khongNoi;
            if (canh.Count > 0) r["canh_bao"] = string.Join("; ", canh);
            g.KqDayBc.Add(r);
        }
    }
}
