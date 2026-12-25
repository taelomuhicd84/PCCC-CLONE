// Phép tính 17 — đọc mặt bằng thành PhongDr: phòng, lưới điểm, đèn sự cố, biển exit, phương tiện PCCC, lối ra; dò block nghi là đèn mà chưa gán mã. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.DoRoi;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC
{
    public partial class Lenh
    {
        const double TT_DR_XA = 30, TT_DR_CO = 5; // m, quy ước: xa hơn XA thì đèn phòng khác góp không đáng kể; ký hiệu đèn trên bản vẽ không rộng quá CO

        static bool TT_DrLaDen(string ma) { return ma.StartsWith("DEN_SUCO", StringComparison.OrdinalIgnoreCase); }
        static bool TT_DrLaBien(string ma) { return ma.StartsWith("DEN_EXIT", StringComparison.OrdinalIgnoreCase); }
        /// Phương tiện PCCC phải được chiếu sáng (5.1.6): tủ trung tâm, nút ấn, họng nước, bình chữa cháy.
        static bool TT_DrLaPhuongTien(string ma)
        {
            string s = ma.ToUpperInvariant();
            return s == "BC_TT" || s.StartsWith("BC_NUTAN") || s == "BC_TOHOP" || s == "HVT_TU" || s.StartsWith("BINH_");
        }

        /// Phòng chưa có tên ("Vùng 5", "Hành lang 11", "Sảnh thang máy"): lấy chữ tên phòng nằm trong block kiến trúc, vì TT_HkTenPhong chỉ đọc chữ rời.
        /// shortcut: dựng nền khối lần hai chỉ để lấy chữ; TT_MpQuet đọc được chữ trong block thì bỏ hàm này.
        static void TT_DrTen(Database db, List<MatBangMp> ds)
        {
            foreach (MatBangMp mb in ds)
            {
                List<PhongMp> chua = mb.Phong.FindAll(p => Regex.IsMatch(p.Ten, @"^(Vùng|Hành lang) \d+$") || p.LyDoBo != "" && p.Ten.Equals(p.LyDoBo, StringComparison.OrdinalIgnoreCase));
                if (chua.Count == 0) continue;
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    foreach (KeyValuePair<Point2d, string> c in DungNenKhoi(db, tr, false, mb.H).Chu)
                    {
                        string s = c.Value.Split('\r', '\n')[0].Trim(), kd = ChuVn.BoDau(s).ToUpperInvariant();
                        if (!Regex.IsMatch(kd, @"^P\s?\.\s?[A-Z]") && !TT_HK_TEN_UU_TIEN.IsMatch(kd) || TT_HK_CHU_THICH.IsMatch(kd)) continue;
                        double x = c.Key.X * mb.M - mb.GocX, y = c.Key.Y * mb.M - mb.GocY;
                        PhongMp q = chua.Find(p => p.Trong(x, y));
                        if (q == null) continue;
                        NhomHk n = PhanLoaiHk.Nhom(s);
                        q.Ten = s; q.LyDoBo = ""; q.HanhLang = n == NhomHk.HanhLang || q.HanhLang && n == NhomHk.Sanh; chua.Remove(q);
                    }
                    tr.Commit();
                }
            }
        }

        static List<PhongDr> TT_DrPhong(List<MatBangMp> ds, double buoc)
        {
            List<PhongDr> kq = new List<PhongDr>();
            BanDoDr.Xoa();
            foreach (MatBangMp mb0 in ds)
            {
                MatBangMp mb = mb0;
                for (int i = 0; i < mb.Phong.Count; i++)
                {
                    KiemEsc();
                    PhongMp q = mb.Phong[i]; LuoiDiem l = new LuoiDiem(q, buoc, mb.Vach);
                    PhongDr p = new PhongDr { Ten = q.Ten, Tang = mb.Ten, LyDoBo = q.LyDoBo, HanhLang = q.HanhLang, GocX = mb.GocX, GocY = mb.GocY, Bien = q.Bien, Lo = q.Lo, Thay = (ax, ay, bx, by) => !mb.Vach.BiChan(ax, ay, bx, by) };
                    for (int k = 0; k < l.Trong.Length; k++) if (l.Trong[k]) p.Luoi.Add(new double[] { l.X(k), l.Y(k), l.Cach[k] });
                    foreach (TbMp t in mb.Tb)
                    {
                        bool trong = t.Phong == i;
                        if (TT_DrLaPhuongTien(t.Ma)) { if (trong) p.PhuongTien.Add(new double[] { t.Xt, t.Yt }); continue; }
                        if (!trong && !TT_DrThay(p, t.Xt, t.Yt)) continue;
                        (TT_DrLaDen(t.Ma) ? p.Den : p.BienBao).Add(new TbDr { Ma = t.Ma, X = t.Xt, Y = t.Yt, TrongPhong = trong });
                    }
                    foreach (CuaMp c in mb.Cua) if (TT_DrLoiRa(mb, c, i)) p.CuaRa.Add(new double[] { c.X, c.Y });
                    kq.Add(p); BanDoDr.Nap(p, mb, q);
                }
            }
            return kq;
        }

        /// Đèn, biển của phòng khác có nhìn thấy chỗ nào trong phòng p không (qua ô trống). Thử nhiều nhất 200 điểm lưới.
        static bool TT_DrThay(PhongDr p, double x, double y)
        {
            int nhay = p.Luoi.Count / 200 + 1;
            for (int k = 0; k < p.Luoi.Count; k += nhay)
            {
                double dx = p.Luoi[k][0] - x, dy = p.Luoi[k][1] - y;
                if (dx * dx + dy * dy < TT_DR_XA * TT_DR_XA && p.Thay(x, y, p.Luoi[k][0], p.Luoi[k][1])) return true;
            }
            return false;
        }

        /// Cửa c có phải lối ra của phòng i: từ phía bên kia, không quay lại phòng i, đi tới được ngoài nhà, hành lang, sảnh hoặc buồng thang. Cửa vào WC riêng, kho trong phòng thì không.
        static bool TT_DrLoiRa(MatBangMp mb, CuaMp c, int i)
        {
            if (c.Loai != LoaiVach.Cua && c.Loai != LoaiVach.LoMo || c.A != i && c.B != i) return false;
            HashSet<int> da = new HashSet<int> { i }; Queue<int> q = new Queue<int>(); q.Enqueue(c.A == i ? c.B : c.A);
            while (q.Count > 0)
            {
                int j = q.Dequeue();
                if (j < 0) return true;
                if (!da.Add(j)) continue;
                PhongMp p = mb.Phong[j]; string t = " " + ChuVn.BoDau(p.Ten + " " + p.LyDoBo).ToLowerInvariant() + " ";
                if (p.HanhLang || Regex.IsMatch(t, @"\b(sanh|thang bo|cau thang|buong thang|hanh lang|loi thoat|loi di)\b")) return true;
                foreach (CuaMp d in mb.Cua)
                    if ((d.A == j || d.B == j) && d.Loai != LoaiVach.Kinh) q.Enqueue(d.A == j ? d.B : d.A);
            }
            return false;
        }

        /// Block trong cửa sổ h (WCS, đơn vị bản vẽ) có tên, layer hoặc chữ bên trong gợi đèn sự cố, biển exit mà chưa mang mã vật tư: mỗi tên block một dòng, kèm mã nên gán.
        static List<string> TT_DrNghi(Database db, double[] h)
        {
            Dictionary<string, int> dem = new Dictionary<string, int>(); Dictionary<string, string> loai = new Dictionary<string, string>();
            Dictionary<ObjectId, string> chu = new Dictionary<ObjectId, string>(); double m = HeSoMet(db);
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BoiCanh bc = new BoiCanh { Tr = tr, Dm = DocDanhMuc(), Alias = DocAlias(), Khu = new List<Khu>(), HeSo = m, Kq = new KetQua() };
                Action<BlockReference, Matrix3d, int> xet = null;
                xet = delegate(BlockReference br, Matrix3d tf, int sau)
                {
                    KiemEsc();
                    if (!br.Visible || br is Table || br.Layer.StartsWith(LAYER_SO_DO, StringComparison.OrdinalIgnoreCase)) return;
                    BlockTableRecord btr = (BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead);
                    if (btr.IsFromExternalReference || btr.IsDependent || MaThietBi(br, bc) != null) return;
                    double[] hop; try { hop = HopWcs(br.GeometricExtents, tf); } catch (System.Exception) { return; } // block rỗng
                    if (hop[2] < h[0] || hop[0] > h[2] || hop[3] < h[1] || hop[1] > h[3]) return;
                    if (Math.Max(hop[2] - hop[0], hop[3] - hop[1]) * m <= TT_DR_CO)
                    {
                        string ma = TT_DrDoan(TenBlock(br, tr) + " " + br.Layer + " " + TT_DrChu(tr, br.BlockTableRecord, chu, 0));
                        if (ma != null) { string k = "\"" + TenBlock(br, tr) + "\", layer \"" + br.Layer + "\""; int n; dem.TryGetValue(k, out n); dem[k] = n + 1; loai[k] = ma; return; }
                    }
                    if (sau < SAU_TOI_DA) foreach (ObjectId id in btr) { BlockReference con = tr.GetObject(id, OpenMode.ForRead) as BlockReference; if (con != null) xet(con, tf * br.BlockTransform, sau + 1); }
                };
                foreach (ObjectId id in (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead)) { BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference; if (br != null) xet(br, Matrix3d.Identity, 0); }
                tr.Commit();
            }
            return dem.OrderByDescending(d => d.Value).Select(d => d.Value + " block " + d.Key + ": có thể là " + loai[d.Key]).ToList();
        }

        /// Chữ trong ruột block, kể cả block con.
        static string TT_DrChu(Transaction tr, ObjectId id, Dictionary<ObjectId, string> nho, int sau)
        {
            string s; if (nho.TryGetValue(id, out s)) return s;
            s = "";
            foreach (ObjectId c in (BlockTableRecord)tr.GetObject(id, OpenMode.ForRead))
            {
                DBObject o = tr.GetObject(c, OpenMode.ForRead); DBText t = o as DBText; MText mt = o as MText; BlockReference br = o as BlockReference;
                if (t != null) s += " " + t.TextString; else if (mt != null) s += " " + mt.Text; else if (br != null && sau < 3) s += " " + TT_DrChu(tr, br.BlockTableRecord, nho, sau + 1);
            }
            return nho[id] = s;
        }

        /// Mã vật tư mà tên, layer, chữ của block gợi ra; null = không giống đèn. Sơ đồ, mũi tên hướng thoát nạn không phải đèn.
        static string TT_DrDoan(string s)
        {
            string t = " " + Regex.Replace(ChuVn.BoDau(s).ToLowerInvariant(), "[^a-z0-9]+", " ") + " ";
            if (Regex.IsMatch(t, " (so do|sdtn|cua|door) ")) return null;
            if (Regex.IsMatch(t, " (exit|loi ra|den chi dan|den thoat|den huong)")) return "DEN_EXIT";
            return Regex.IsMatch(t, " (emergency|em|den su co|den sc|den khan cap|chieu sang su co|suco) ") ? "DEN_SUCO" : null;
        }
    }
}
