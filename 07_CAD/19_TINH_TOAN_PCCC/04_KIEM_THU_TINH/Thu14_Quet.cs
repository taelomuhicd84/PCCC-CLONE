// Thu14_Quet.cs — phép tính 14, phần quét (QuetTa.cs nguyên bản) ngoài AutoCAD: kiểu Autodesk giả đủ để biên dịch, mặt bằng dựng bằng MatBangMp. thu_tinh_toan.ps1 thêm QuetTa.cs vào nguồn khi có file này.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.HutKhoi;
using TKPCCC.TinhToan.MoPhong;
using TKPCCC.TinhToan.TangAp;

namespace Autodesk.AutoCAD.DatabaseServices
{
    public enum OpenMode { ForRead }
    public struct ObjectId { }
    public struct Extents3d { }
    public class DBObject { }
    public class BlockTableRecord : DBObject, IEnumerable { public string Name = ""; public IEnumerator GetEnumerator() { return new object[0].GetEnumerator(); } }
    public class BlockReference : DBObject { public bool Visible = true, IsDynamicBlock = false; public Extents3d GeometricExtents; public ObjectId BlockTableRecord, DynamicBlockTableRecord; public string Layer = ""; public Autodesk.AutoCAD.Geometry.Matrix3d BlockTransform; }
    public class Table : BlockReference { }
    public class Transaction : IDisposable { public DBObject GetObject(ObjectId id, OpenMode m) { return new BlockTableRecord(); } public void Commit() { } public void Dispose() { } }
    public class TransactionManager { public Transaction StartTransaction() { return new Transaction(); } }
    public class Database { public TransactionManager TransactionManager = new TransactionManager(); }
    public static class SymbolUtilityServices { public static ObjectId GetBlockModelSpaceId(Database d) { return new ObjectId(); } }
}
namespace Autodesk.AutoCAD.Geometry
{
    public struct Vector2d { public double X, Y; public Vector2d(double x, double y) { X = x; Y = y; } public Vector2d GetNormal() { double l = Math.Sqrt(X * X + Y * Y); return new Vector2d(X / l, Y / l); } public static Vector2d operator *(Vector2d a, double k) { return new Vector2d(a.X * k, a.Y * k); } }
    public struct Point2d
    {
        public double X, Y; public Point2d(double x, double y) { X = x; Y = y; }
        public double GetDistanceTo(Point2d o) { return Math.Sqrt((X - o.X) * (X - o.X) + (Y - o.Y) * (Y - o.Y)); }
        public static Vector2d operator -(Point2d a, Point2d b) { return new Vector2d(a.X - b.X, a.Y - b.Y); }
        public static Point2d operator +(Point2d a, Vector2d b) { return new Point2d(a.X + b.X, a.Y + b.Y); }
    }
    public struct Vector3d { public double X, Y; public static Vector3d XAxis; public Vector3d TransformBy(Matrix3d m) { return this; } public Vector3d GetNormal() { return this; } }
    public struct Matrix3d { public static Matrix3d Identity; public static Matrix3d operator *(Matrix3d a, Matrix3d b) { return a; } }
}
namespace TKPCCC
{
    public partial class Lenh
    {
        const int SAU_TOI_DA = 5;
        class NenKhoi { public Database Db = new Database(); public Transaction Tr = new Transaction(); public List<Point2d[]> Bac = new List<Point2d[]>(), DuongCua = new List<Point2d[]>(); public List<KeyValuePair<Point2d, string>> Chu = new List<KeyValuePair<Point2d, string>>(); public List<double[]> HopCua = new List<double[]>(); }
        static NenKhoi DungNenKhoi(Database db, Transaction tr, bool xem, double[] khung) { return new NenKhoi(); }
        static double[] HopWcs(Extents3d e, Matrix3d m) { return new double[4]; }
        static void KiemEsc() { }
        const string LAYER_VUNG = "PCCC_VUNG"; static string TT_TaTimTen(Database db, MatBangMp mb) { return ""; } static string ToaDoGon(Point2d p) { return p.X + "," + p.Y; }
        static bool TT_HkTrong(double[] h, Point2d p) { return p.X >= h[0] && p.X <= h[2] && p.Y >= h[1] && p.Y <= h[3]; }

        static MatBangMp QMb(string ten, string chu, int soTang, double gx) { return new MatBangMp { Ten = ten, Chu = chu, SoTang = soTang, GocX = gx, GocY = 0, M = 1, H = new double[] { gx - 1, -1, gx + 30, 20 } }; }
        static int QPh(MatBangMp m, string ten, double x0, double y0, double x1, double y1, string bo)
        {
            m.Phong.Add(new PhongMp { Ten = ten, LyDoBo = bo, HanhLang = ten.StartsWith("Hành lang"), Bien = new List<double[]> { new double[] { x0, y0 }, new double[] { x1, y0 }, new double[] { x1, y1 }, new double[] { x0, y1 } } });
            return m.Phong.Count - 1;
        }
        static void QCua(MatBangMp m, int a, int b, double x, double y, double rong, bool doc, int mo) { m.Cua.Add(new CuaMp { Loai = LoaiVach.Cua, A = a, B = b, X = x, Y = y, Rong = rong, Ux = doc ? 0 : 1, Uy = doc ? 1 : 0, Canh = mo < 0 ? double.NaN : rong, MoVe = mo < 0 ? -2 : mo }); }
        /// Một tầng: thang bộ, sảnh trước giếng (tên truyền vào), giếng thang máy chỉ mở ra sảnh, hành lang, phòng họp.
        static MatBangMp QTang(string ten, string chu, int so, double gx, string sanh)
        {
            MatBangMp m = QMb(ten, chu, so, gx);
            int t = QPh(m, "BUỒNG THANG BỘ", 0, 0, 3, 5.2, "buồng thang"), s = QPh(m, sanh, 3.2, 0, 6.2, 3, ""), h = QPh(m, "Hành lang", 3.2, 3.2, 14, 5.2, ""), p = QPh(m, "PHÒNG HỌP", 8.6, 0, 14, 3, ""), g = QPh(m, "THANG MÁY", 6.4, 0, 8.4, 3, "giếng thang máy");
            QCua(m, t, h, 3.1, 4.2, 1, true, t); QCua(m, s, h, 4.7, 3.1, 1.2, false, s); QCua(m, p, h, 11, 3.1, 1, false, p); QCua(m, g, s, 6.3, 1.5, 1.1, true, -9);
            return m;
        }
        static void QXoa() { ttTaBam.Clear(); ttTaNho.Clear(); PhienTangAp.He.Clear(); PhienTangAp.LuuY.Clear(); PhienTangAp.BanVe = ""; }
        static List<string> qKe, qLuuY;
        static List<HeTa> QChay(params MatBangMp[] ds)
        {
            qKe = new List<string>(); qLuuY = new List<string>();
            return TT_TaLap(TT_TaDoc(new Database(), ds.ToList(), qLuuY), qKe);
        }
        static string QMoTa(List<HeTa> he) { return string.Join("; ", he.Select(h => h.Loai + " " + h.Ten() + " [" + (h.Loai == LoaiHe.KhoangDem ? Hk.Chu(h.Ts, "TA_KIEU") : "") + "] " + string.Join(",", h.Cua.Select(c => c.Tang).Distinct()))) + " | " + string.Join(" / ", qKe) + " | " + string.Join(" / ", qLuuY); }
        static bool QCo(List<HeTa> he, LoaiHe loai, string diem, string tang)
        {
            return he.Exists(h => h.Loai == loai && h.Cua.Exists(c => c.Tang == tang) && (diem == "" || Hk.Chu(h.Ts, "TA_KIEU") == ThamSoTa.KIEU.First(x => x.Diem == diem).Ten));
        }

        public static void ThuQuetTa(ThuKiem k)
        {
            Func<string, MatBangMp[]> nha = s => new MatBangMp[] { QTang("HAM1", "MẶT BẰNG TẦNG HẦM 1", 1, 0, s), QTang("T1", "MẶT BẰNG TẦNG 1", 1, 40, s), QTang("T2", "MẶT BẰNG TẦNG 2-10", 9, 80, s) };
            // sảnh thang máy: tầng hầm bắt buộc tăng áp (D.10 m), tầng nổi thì không; giếng tầng nổi không có khoang đệm nên còn phải cấp (D.10 a)
            QXoa(); List<HeTa> he = QChay(nha("SẢNH THANG MÁY"));
            k.Dung("TA-Q sảnh hầm một hệ D.10 m, không lan lên tầng nổi", QCo(he, LoaiHe.KhoangDem, "m", "B1") && he.Count(h => h.Loai == LoaiHe.KhoangDem) == 1 && !he.Exists(h => h.Loai == LoaiHe.KhoangDem && h.Cua.Exists(c => c.Tang.Contains("1-10"))), QMoTa(he));
            k.Dung("  giếng còn hệ riêng, kể tên tầng chưa có khoang đệm", he.Exists(h => h.Loai == LoaiHe.GiengThang) && qKe.Exists(s => s.StartsWith("Giếng thang máy") && s.Contains("1-10")), QMoTa(he));
            ttTaBam.Add(new TT_BamTa { X = 84.7, Y = 1.5 }); he = QChay(nha("SẢNH THANG MÁY"));
            k.Dung("  bấm bỏ sảnh tầng nổi: sảnh hầm còn", QCo(he, LoaiHe.KhoangDem, "m", "B1"), QMoTa(he));
            QXoa(); ttTaBam.Add(new TT_BamTa { X = 4.7, Y = 1.5 }); ttTaBam.Add(new TT_BamTa { X = 4.7, Y = 1.5, Loai = LoaiHe.KhoangDem }); he = QChay(nha("SẢNH THANG MÁY"));
            k.Dung("  bấm bỏ rồi thêm lại ở hầm: không lan lên tầng nổi", QCo(he, LoaiHe.KhoangDem, "m", "B1") && he.Count(h => h.Loai == LoaiHe.KhoangDem) == 1, QMoTa(he));
            QXoa(); MatBangMp[] a3 = nha("SẢNH"); a3[0].Phong[1].Ten = "SẢNH THANG MÁY"; he = QChay(a3);
            k.Dung("TA-Q chỉ hầm có sảnh tăng áp: giếng còn hệ", he.Exists(h => h.Loai == LoaiHe.GiengThang), QMoTa(he));
            QXoa(); he = QChay(QTang("T1", "MẶT BẰNG TẦNG 1", 1, 0, "KHOANG ĐỆM"), QTang("T2", "MẶT BẰNG TẦNG 2-10", 9, 40, "KHOANG ĐỆM"));
            k.Dung("TA-Q mọi tầng có khoang đệm: giếng không lập hệ (D.10 a)", !he.Exists(h => h.Loai == LoaiHe.GiengThang) && QCo(he, LoaiHe.KhoangDem, "b", "1-10"), QMoTa(he));

            QXoa(); MatBangMp chung = QTang("T1", "MẶT BẰNG TẦNG 1", 1, 0, "KHOANG ĐỆM"); QCua(chung, 0, 1, 3.1, 1.5, 0.9, true, 1); he = QChay(chung);
            k.Dung("TA-Q khoang đệm vừa trước thang máy vừa vào buồng thang: loại gộp, có 1,3 m/s (D.11), van theo thang máy chữa cháy", QCo(he, LoaiHe.KhoangDem, "b, h", "1") && ThamSoTa.KIEU.First(x => x.Diem == "b, h").V13 && ThamSoTa.KIEU.First(x => x.Diem == "b, h").EiVan == "ei_van_ccc", QMoTa(he));

            // một tầng vẽ hai lần trong một cửa sổ
            QXoa(); string bao = "";
            try { QChay(QTang("T1", "MẶT BẰNG TẦNG 1, BẢN A", 1, 0, "SẢNH"), QTang("T1", "MẶT BẰNG TẦNG 1, BẢN B", 1, 40, "SẢNH")); } catch (Exception ex) { bao = ex.Message; }
            k.Dung("TA-Q hai mặt bằng cùng tầng: dừng, nêu tên cả hai", bao.Contains("cùng tầng 1") && bao.Contains("BẢN A") && bao.Contains("BẢN B"), bao);

            // tên mặt bằng ⇒ cột Tầng
            string[,] ten = { { "MẶT BẰNG TẦNG 2-10", "2-10" }, { "MẶT BẰNG TẦNG 2 ĐẾN TẦNG 10", "2-10" }, { "MẶT BẰNG TẦNG 2 ĐẾN 10", "2-10" }, { "MẶT BẰNG TẦNG 2 - TẦNG 10", "2-10" }, { "MẶT BẰNG TẦNG 2÷10", "2-10" }, { "MẶT BẰNG TẦNG 3, 5, 7-10", "3, 5, 7-10" }, { "MẶT BẰNG TẦNG 3 VÀ 4", "3-4" },
                { "MẶT BẰNG TẦNG ĐIỂN HÌNH (2-10)", "2-10" }, { "MẶT BẰNG TẦNG ĐIỂN HÌNH TỪ TẦNG 2 ĐẾN TẦNG 10", "2-10" }, { "MẶT BẰNG LẦU 2 ĐẾN LẦU 5", "2-5" }, { "MẶT BẰNG TẦNG 2-12A", "2-12, 12A" }, { "MẶT BẰNG TẦNG 02-10", "2-10" }, { "MẶT BẰNG TẦNG 2 -> 10", "2-10" },
                { "MẶT BẰNG TẦNG HẦM 2-4", "B4, B3, B2" }, { "MẶT BẰNG TẦNG HẦM B2, B3", "B3, B2" }, { "MẶT BẰNG TẦNG 2-10 TL 1/100", "2-10" }, { "MẶT BẰNG TẦNG 5 1/100", "5" } };
            for (int i = 0; i < ten.GetLength(0); i++)
            {
                int dau, cuoi, n = TachHeHk.DayTang(ten[i, 0], out dau, out cuoi); List<string> lu = new List<string>(); string l;
                string t = TT_TaTenTang(new MatBangMp { Ten = ten[i, 0].Contains("HẦM") ? "HAM2" : "T" + Math.Max(1, dau), Chu = ten[i, 0], SoTang = Math.Max(1, n) }, lu);
                k.Dung("TA-Q tên \"" + ten[i, 0] + "\"", string.Join(" ", TangTa.Doc(t, out l)) == string.Join(" ", TangTa.Doc(ten[i, 1], out l)) && lu.Count == 0, t + " | " + string.Join(" / ", lu));
            }
            { List<string> lu = new List<string>(); string t = TT_TaTenTang(new MatBangMp { Ten = "T2", Chu = "MẶT BẰNG TẦNG 2 ĐẾN TẦNG MÁI", SoTang = 1 }, lu); k.Dung("TA-Q tên đọc được một phần: có nhắc", lu.Count == 1, t); }

            // nhãn áp dư 20-50PA mới là vùng tăng áp; 400-500PA là cột áp quạt
            QXoa(); MatBangMp q1 = QTang("T1", "MẶT BẰNG TẦNG 1", 1, 0, "SẢNH"); int fan = QPh(q1, "QUẠT HÚT KHÓI 25000M3/H, 400-500PA", 14.2, 0, 17, 3, ""); QCua(q1, fan, 2, 14.1, 4, 0.9, true, fan); he = QChay(q1);
            k.Dung("TA-Q nhãn quạt 400-500PA: thang vẫn thành hệ, phòng quạt thì không", he.Exists(h => h.Loai == LoaiHe.BuongThang) && !he.Exists(h => h.Loai == LoaiHe.KhoangDem), QMoTa(he));
            // nhãn áp dư trong vùng 100 m²: vùng gộp, không phải khoang đệm
            foreach (double rong in new double[] { 3, 20 })
            {
                QXoa(); MatBangMp q3 = QTang("T1", "MẶT BẰNG TẦNG 1", 1, 0, "SẢNH"); int ap = QPh(q3, "20PA~50PA", 14.2, 0, 14.2 + rong, 5, ""); QCua(q3, ap, 2, 14.1, 4, 0.9, true, ap); he = QChay(q3);
                k.Dung("TA-Q nhãn 20-50PA trong vùng " + 5 * rong + " m²", he.Exists(h => h.Loai == LoaiHe.KhoangDem) == (rong < 10) && qLuuY.Exists(x => x.Contains("gộp cả khoang đệm")) == (rong > 10), QMoTa(he));
            }
            // giếng 26 m²
            QXoa(); MatBangMp q2 = QTang("T1", "MẶT BẰNG TẦNG 1", 1, 0, "SẢNH"); int cum = QPh(q2, "THANG MÁY", 14.2, 0, 19.2, 5.2, ""); QCua(q2, cum, 2, 14.1, 4, 1.1, true, -9); QChay(q2);
            k.Dung("TA-Q ô thang máy 26 m²: kể ra, mời bấm", qKe.Exists(s => s.Contains("ô thang máy từ 25 m²") && s.Contains("bấm vào trong buồng")), string.Join(" / ", qKe));
            // buồng máy trên mái không phải tầng giếng
            QXoa(); MatBangMp mai = QMb("MAI", "MẶT BẰNG MÁI", 1, 80); int kt = QPh(mai, "KỸ THUẬT THANG MÁY", 6.4, 0, 8.4, 3, ""), ms = QPh(mai, "MÁI", 3.2, 3.2, 14, 5.2, ""), mt = QPh(mai, "BUỒNG THANG BỘ", 0, 0, 3, 5.2, "buồng thang"); QCua(mai, kt, ms, 7, 3.1, 0.9, false, kt); QCua(mai, mt, ms, 3.1, 4.2, 1, true, ms);
            he = QChay(QTang("T1", "MẶT BẰNG TẦNG 1", 1, 0, "SẢNH"), QTang("T2", "MẶT BẰNG TẦNG 2-10", 9, 40, "SẢNH"), mai);
            k.Dung("TA-Q phòng kỹ thuật thang máy ở mái không vào giếng", he.Exists(h => h.Loai == LoaiHe.GiengThang) && !he.Exists(h => h.Loai == LoaiHe.GiengThang && h.Cua.Exists(c => c.Tang.Contains("MÁI"))), QMoTa(he));
            // bấm một giếng chỉ thêm giếng đó
            Func<string, string, int, double, MatBangMp> doi = (tn, c, so, gx) => { MatBangMp m = QTang(tn, c, so, gx, "KHOANG ĐỆM"); int s2 = QPh(m, "KHOANG ĐỆM 2", 14.2, 0, 17.2, 3, ""), g2 = QPh(m, "THANG MÁY 2", 17.4, 0, 19.4, 3, "giếng thang máy"); QCua(m, s2, 2, 14.1, 4, 1.2, true, s2); QCua(m, g2, s2, 17.3, 1.5, 1.1, true, -9); return m; };
            QXoa(); ttTaBam.Add(new TT_BamTa { X = 7.4, Y = 1.5, Loai = LoaiHe.GiengThang }); he = QChay(doi("T1", "MẶT BẰNG TẦNG 1", 1, 0), doi("T2", "MẶT BẰNG TẦNG 2-10", 9, 40));
            k.Dung("TA-Q bấm một giếng: chỉ giếng đó thành hệ", he.Count(h => h.Loai == LoaiHe.GiengThang) == 1, QMoTa(he));
            // xoá hệ trên trang rồi quét lại: hệ về, có báo
            QXoa(); MatBangMp[] n2 = { QTang("T1", "MẶT BẰNG TẦNG 1", 1, 0, "SẢNH"), QTang("T2", "MẶT BẰNG TẦNG 2-10", 9, 40, "SẢNH") };
            PhienTangAp.DatQuet("a.dwg", QChay(n2)); PhienTangAp.He.RemoveAll(h => h.Loai == LoaiHe.BuongThang); PhienTangAp.DatQuet("a.dwg", QChay(n2));
            k.Dung("TA-Q hệ đã xoá về lại: có báo", PhienTangAp.LuuY.Exists(s => s.Contains("đã xoá được thêm lại")), string.Join(" / ", PhienTangAp.LuuY));
            // sang bản vẽ khác: không lấy tên hệ của bản vẽ trước
            PhienTangAp.Dat(PhienTangAp.He[0], "TA_TEN", "THANG NHÀ KIA", NguonSo.Nhap); FieldInfo cung = typeof(Lenh).GetField("ttTaCung", BindingFlags.NonPublic | BindingFlags.Static);
            if (cung != null) cung.SetValue(null, false);
            ttTaNho.Clear(); QChay(n2); he = QChay(n2); if (cung != null) cung.SetValue(null, true); // lần hai: sau một lần bấm trong cùng lệnh
            k.Dung("TA-Q bản vẽ khác: tên hệ không lấy từ bản vẽ trước", !he.Exists(h => h.Ten() == "THANG NHÀ KIA"), QMoTa(he));
            QXoa();
        }
    }
}
public class Thu14_Quet { public static void Chay(ThuKiem k) { TKPCCC.Lenh.ThuQuetTa(k); } }
