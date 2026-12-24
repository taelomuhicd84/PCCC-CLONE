// Ký hiệu thiết bị của sơ đồ chữa cháy: hình lấy từ 03_DU_LIEU_TINH/ky_hieu_sodo.json (mm in khi chữ cao 2,5; gốc = điểm nối ống). CAD chèn thành BLOCK
// "PCCC_SD_<khoá>", ảnh PNG vẽ cùng hình. File THUẦN.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan
{
    public class KhoiSd
    {
        public string Ten = "", Nghia = "";           // Nghia: tên trong bảng ký hiệu
        public short Mau = 7;                         // màu layer mẫu của ký hiệu
        public double Nua;                            // nửa chiều dài trên ống (ống ngắt ở hai mép); 0 = ống chạy suốt
        public List<NetPhang> Net = new List<NetPhang>(); // Lop = "" (theo block)
        public List<ChuPhang> Chu = new List<ChuPhang>();
        public double[] Hop = new double[4];          // {xmin, ymin, xmax, ymax} mm
    }

    public static class KyHieuSd
    {
        public const double CHU = 2.5;                // cao chữ (mm) ứng với hình gốc: tỉ lệ chèn = cao chữ đang dùng / CHU
        public const string TEN_FILE = "ky_hieu_sodo.json", TIEN_TO_BLOCK = "PCCC_SD_";
        static Dictionary<string, KhoiSd> goc;
        /// Hình người dùng thay trong file mẫu DWG (MauSoDo.cs nạp): đè hình gốc cùng khoá.
        public static readonly Dictionary<string, KhoiSd> Thay = new Dictionary<string, KhoiSd>();

        public static Dictionary<string, KhoiSd> Goc
        {
            get
            {
                if (goc != null) return goc;
                string f = TimDuLieu.FileDuLieu(TEN_FILE);
                if (f == null) throw new Exception("không thấy " + TEN_FILE + " (" + TimDuLieu.MoTaCachTim() + ")");
                Dictionary<string, KhoiSd> ds = new Dictionary<string, KhoiSd>();
                foreach (KeyValuePair<string, object> p in DocJson.Obj(DocJson.Lay(DocJson.Obj(DocJson.Doc(f)), "khoi"))) ds[p.Key] = Doc(p.Key, DocJson.Obj(p.Value));
                return goc = ds;
            }
        }

        public static KhoiSd Lay(string ten)
        {
            KhoiSd k;
            if (Thay.TryGetValue(ten, out k) || Goc.TryGetValue(ten, out k)) return k;
            throw new ArgumentException("ký hiệu lạ: " + ten);
        }

        static KhoiSd Doc(string ten, Dictionary<string, object> d)
        {
            KhoiSd k = new KhoiSd(); k.Ten = ten; k.Nghia = DocJson.Chu(DocJson.Lay(d, "nghia")); k.Mau = (short)DocJson.So(DocJson.Lay(d, "mau"));
            double nua = DocJson.So(DocJson.Lay(d, "nua")); k.Nua = double.IsNaN(nua) ? 0 : nua;
            foreach (object o in DocJson.Mang(DocJson.Lay(d, "net")))
            {
                Dictionary<string, object> n = DocJson.Obj(o); object[] p = DocJson.Mang(DocJson.Lay(n, "p"));
                NetPhang r = new NetPhang(); r.Kin = DocJson.Lay(n, "k") != null; r.To = DocJson.Lay(n, "t") != null;
                double day = DocJson.So(DocJson.Lay(n, "d")); r.Day = double.IsNaN(day) ? 0 : day;
                for (int i = 0; i + 2 < p.Length; i += 3) r.Dinh.Add(new double[] { DocJson.So(p[i]), DocJson.So(p[i + 1]), DocJson.So(p[i + 2]) });
                k.Net.Add(r);
            }
            object chu = DocJson.Lay(d, "chu");
            if (chu != null)
                foreach (object o in DocJson.Mang(chu))
                {
                    Dictionary<string, object> c = DocJson.Obj(o); ChuPhang t = new ChuPhang();
                    t.Chu = DocJson.Chu(DocJson.Lay(c, "c")); t.U = DocJson.So(DocJson.Lay(c, "x")); t.V = DocJson.So(DocJson.Lay(c, "y")); t.Cao = DocJson.So(DocJson.Lay(c, "h"));
                    k.Chu.Add(t);
                }
            TinhHop(k);
            return k;
        }

        /// Hộp bao theo đỉnh và cung của nét (chữ nằm trong nét, không tính).
        public static void TinhHop(KhoiSd k)
        {
            double[] h = { double.MaxValue, double.MaxValue, double.MinValue, double.MinValue };
            foreach (NetPhang n in k.Net) foreach (double[] p in Duong(n)) { h[0] = Math.Min(h[0], p[0]); h[1] = Math.Min(h[1], p[1]); h[2] = Math.Max(h[2], p[0]); h[3] = Math.Max(h[3], p[1]); }
            k.Hop = h[0] > h[2] ? new double[4] : h;
        }

        /// Nét thành chuỗi đỉnh thẳng {u, v}: cung (bulge) chia 8. Không lặp lại đỉnh đầu của nét kín.
        public static List<double[]> Duong(NetPhang n)
        {
            List<double[]> ds = new List<double[]>(); int m = n.Dinh.Count;
            for (int i = 0; i < m; i++)
            {
                double[] p = n.Dinh[i], q = n.Dinh[(i + 1) % m];
                ds.Add(new double[] { p[0], p[1] });
                if (p.Length < 3 || p[2] == 0 || (i == m - 1 && !n.Kin)) continue;
                double a = 4 * Math.Atan(p[2]), du = q[0] - p[0], dv = q[1] - p[1], k = 0.5 / Math.Tan(a / 2); // tâm cung = trung điểm dây + k·pháp tuyến trái
                double u0 = (p[0] + q[0]) / 2 - k * dv, v0 = (p[1] + q[1]) / 2 + k * du;
                for (int j = 1; j < 8; j++)
                {
                    double t = a * j / 8, x = p[0] - u0, y = p[1] - v0;
                    ds.Add(new double[] { u0 + x * Math.Cos(t) - y * Math.Sin(t), v0 + x * Math.Sin(t) + y * Math.Cos(t) });
                }
            }
            return ds;
        }

        /// Điểm (x, y) mm của ký hiệu sang hệ của hình: lật trái–phải, quay, nhân tỉ lệ, dời.
        public static double[] Dat(KhoiPhang k, double x, double y)
        {
            if (k.Lat) x = -x;
            double c = Math.Cos(k.Goc), s = Math.Sin(k.Goc);
            return new double[] { k.U + k.TiLe * (x * c - y * s), k.V + k.TiLe * (x * s + y * c) };
        }
    }
}
