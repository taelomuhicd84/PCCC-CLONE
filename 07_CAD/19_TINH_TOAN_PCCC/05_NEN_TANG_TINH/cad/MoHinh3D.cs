// Khung tính toán PCCC — mô hình 3D chung (toạ độ m, Z hướng lên) cho sơ đồ trục đo trên CAD, khung xem 3D và ảnh PNG thuyết minh.
// Lop = TÊN LAYER ĐỦ (CAD dùng thẳng; GDI bỏ qua). File THUẦN.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan
{
    public class Net3 { public double X1, Y1, Z1, X2, Y2, Z2; public string Lop = ""; public short Mau = 7; public bool Dam; public string Nhan = ""; /* chữ vẽ ("DN50") */
        public string Ma = ""; /* khoá nối dòng bảng (nhãn đoạn "1-2"); "" = không nối */ }
    public class KyHieu3 { public double X, Y, Z; public string Loai = ""; /* "DAU_XUONG" "DAU_LEN" "DAU_NGANG" "NGUON" "HONG" "ONGDUNG" */ public string Lop = ""; public short Mau = 7; public bool Dam; }
    public class Nhan3 { public double X, Y, Z; public string Chu = ""; public string Lop = ""; public short Mau = 7; public bool KhungTron; /* vòng tròn quanh số nút */ }
    public class VungDaGiac3 { public List<double[]> Dinh = new List<double[]>(); /* {x,y,z} */ public string Lop = ""; public short Mau = 2; public string Nhan = ""; }

    public class MoHinh3D
    {
        public List<Net3> Net = new List<Net3>();
        public List<KyHieu3> KyHieu = new List<KyHieu3>();
        public List<Nhan3> Nhan = new List<Nhan3>();
        public List<VungDaGiac3> Vung = new List<VungDaGiac3>();

        /// {xmin,ymin,zmin,xmax,ymax,zmax}; rỗng ⇒ {0,0,0,0,0,0}.
        public double[] HopBao()
        {
            double[] h = { double.MaxValue, double.MaxValue, double.MaxValue, double.MinValue, double.MinValue, double.MinValue };
            bool co = false;
            foreach (Net3 n in Net) { Gop(h, n.X1, n.Y1, n.Z1); Gop(h, n.X2, n.Y2, n.Z2); co = true; }
            foreach (KyHieu3 k in KyHieu) { Gop(h, k.X, k.Y, k.Z); co = true; }
            foreach (Nhan3 t in Nhan) { Gop(h, t.X, t.Y, t.Z); co = true; }
            foreach (VungDaGiac3 v in Vung)
                foreach (double[] d in v.Dinh)
                    if (d != null && d.Length >= 3) { Gop(h, d[0], d[1], d[2]); co = true; }
            return co ? h : new double[6];
        }

        static void Gop(double[] h, double x, double y, double z)
        {
            if (x < h[0]) h[0] = x; if (y < h[1]) h[1] = y; if (z < h[2]) h[2] = z;
            if (x > h[3]) h[3] = x; if (y > h[4]) h[4] = y; if (z > h[5]) h[5] = z;
        }

        /// Nét của ký hiệu trong mặt phẳng chiếu (u ngang, v hướng lên), cỡ s, gốc (u, v): danh sách {u1,v1,u2,v2}.
        /// DAU_XUONG 5 nét (học 20_): chân (u,v)→(u,v−0,36s); tam giác đỉnh dưới (u±0,3s, v−0,36s)→(u, v−0,8s); thanh tấm định hướng
        /// (u−0,4s, v−0,9s)→(u+0,4s, v−0,9s). DAU_LEN lật dấu v; DAU_NGANG quay 90°. NGUON tam giác 3 nét; HONG chữ nhật + chữ thập; ONGDUNG hình thoi.
        public static List<double[]> NetKyHieu(string loai, double u, double v, double s)
        {
            List<double[]> ds = new List<double[]>();
            switch (loai ?? "")
            {
                case "DAU_XUONG":
                case "DAU_LEN":
                case "DAU_NGANG":
                    double[][] dau = {
                        new double[] { 0, 0, 0, -0.36 },
                        new double[] { -0.3, -0.36, 0.3, -0.36 },
                        new double[] { -0.3, -0.36, 0, -0.8 },
                        new double[] { 0.3, -0.36, 0, -0.8 },
                        new double[] { -0.4, -0.9, 0.4, -0.9 } };
                    foreach (double[] d in dau)
                    {
                        double a1 = d[0], b1 = d[1], a2 = d[2], b2 = d[3];
                        if (loai == "DAU_LEN") { b1 = -b1; b2 = -b2; }
                        else if (loai == "DAU_NGANG") { double t = a1; a1 = -b1; b1 = t; t = a2; a2 = -b2; b2 = t; } // quay +90°: (a,b) → (−b, a)
                        ds.Add(new double[] { u + a1 * s, v + b1 * s, u + a2 * s, v + b2 * s });
                    }
                    break;
                case "NGUON":
                    Da(ds, u, v, s, new double[] { 0, 0.5, -0.45, -0.4, 0.45, -0.4 });
                    break;
                case "HONG":
                    Da(ds, u, v, s, new double[] { -0.5, -0.35, 0.5, -0.35, 0.5, 0.35, -0.5, 0.35 });
                    ds.Add(new double[] { u - 0.5 * s, v, u + 0.5 * s, v });
                    ds.Add(new double[] { u, v - 0.35 * s, u, v + 0.35 * s });
                    break;
                case "ONGDUNG":
                    Da(ds, u, v, s, new double[] { 0, 0.5, 0.5, 0, 0, -0.5, -0.5, 0 });
                    break;
                default: // loại lạ: dấu cộng nhỏ để vẫn thấy vị trí
                    ds.Add(new double[] { u - 0.3 * s, v, u + 0.3 * s, v });
                    ds.Add(new double[] { u, v - 0.3 * s, u, v + 0.3 * s });
                    break;
            }
            return ds;
        }

        // Đa giác kín từ các đỉnh tương đối {a0,b0,a1,b1,...} (đơn vị s).
        static void Da(List<double[]> ds, double u, double v, double s, double[] d)
        {
            int n = d.Length / 2;
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                ds.Add(new double[] { u + d[2 * i] * s, v + d[2 * i + 1] * s, u + d[2 * j] * s, v + d[2 * j + 1] * s });
            }
        }
    }

    // ===== Hình phẳng đã dàn xong: CAD và ảnh PNG cùng vẽ từ đây nên luôn giống nhau. Toạ độ m, v hướng lên. =====
    public class LopPhang { public short Mau = 7; public int Net; /* 1/100 mm; 0 = mặc định */ public bool Dut; }
    public class NetPhang { public List<double[]> Dinh = new List<double[]>(); /* {u, v, bulge} */ public bool Kin, To; /* To: tô đặc */ public double Day; /* bề rộng nét, đơn vị của hình; 0 = nét mảnh theo LopPhang.Net */ public string Lop = ""; }
    public class KhoiPhang { public string Ten = "", Lop = ""; /* Ten: khoá KyHieuSd */ public double U, V, TiLe = 1, Goc; /* rad */ public bool Lat; /* lật trái–phải trước khi quay */ }
    public class ChuPhang { public double U, V, Cao, Goc; /* V: giữa chiều cao chữ hoa; Goc rad */ public int Can; /* -1 trái, 0 giữa, 1 phải */ public string Chu = "", Lop = ""; }

    public class HinhPhang
    {
        public Dictionary<string, LopPhang> Lop = new Dictionary<string, LopPhang>(); // khoá = TÊN LAYER ĐỦ
        public List<NetPhang> Net = new List<NetPhang>();
        public List<ChuPhang> Chu = new List<ChuPhang>();
        public List<KhoiPhang> Khoi = new List<KhoiPhang>();

        /// Bề rộng chữ Arial theo cao chữ hoa (ước lượng đủ để dàn trang).
        public static double RongChu(string chu, double cao)
        {
            double r = 0;
            foreach (char k in chu) r += k == ' ' || k == ',' || k == '.' || k == ':' || k == ';' || k == '(' || k == ')' || k == 'I' ? 0.42 : char.IsDigit(k) ? 0.78 : char.IsUpper(k) ? 0.98 : 0.78;
            return r * cao;
        }

        /// Nhân mọi kích thước với k (hình dàn theo mm in ⇒ m thật).
        public void PhongTo(double k)
        {
            foreach (NetPhang n in Net) { n.Day *= k; foreach (double[] d in n.Dinh) { d[0] *= k; d[1] *= k; } }
            foreach (KhoiPhang q in Khoi) { q.U *= k; q.V *= k; q.TiLe *= k; }
            foreach (ChuPhang c in Chu) { c.U *= k; c.V *= k; c.Cao *= k; }
        }

        /// {umin, vmin, umax, vmax}, kể cả chữ; rỗng ⇒ 0.
        public double[] Hop()
        {
            double[] h = { double.MaxValue, double.MaxValue, double.MinValue, double.MinValue };
            foreach (NetPhang n in Net) foreach (double[] d in n.Dinh) Gop(h, d[0], d[1], n.Day / 2);
            foreach (KhoiPhang k in Khoi)
            {
                double[] b = KyHieuSd.Lay(k.Ten).Hop;
                for (int i = 0; i < 4; i++) { double[] p = KyHieuSd.Dat(k, b[i % 2 == 0 ? 0 : 2], b[i < 2 ? 1 : 3]); Gop(h, p[0], p[1], 0); }
            }
            foreach (ChuPhang t in Chu)
            {
                double w = RongChu(t.Chu, t.Cao), c = Math.Cos(t.Goc), s = Math.Sin(t.Goc), a = -(t.Can + 1) * w / 2;
                Gop(h, t.U + a * c, t.V + a * s, t.Cao / 2); Gop(h, t.U + (a + w) * c, t.V + (a + w) * s, t.Cao / 2);
            }
            return h[0] > h[2] ? new double[4] : h;
        }

        static void Gop(double[] h, double u, double v, double r)
        {
            h[0] = Math.Min(h[0], u - r); h[1] = Math.Min(h[1], v - r); h[2] = Math.Max(h[2], u + r); h[3] = Math.Max(h[3], v + r);
        }
    }

    public class PhepChieu
    {
        public double[] M = new double[9]; // hàng 0: u, hàng 1: v, hàng 2: độ sâu (lớn = xa người xem)
        public double TiLe = 1, DichU, DichV; // áp SAU chiếu
        public double Goc;                    // rad: xoay mặt bằng TRƯỚC khi chiếu — hướng trên mặt bằng của trục x' trên hình; 0 = trục x

        /// Toạ độ mặt bằng ⇒ toạ độ đã xoay (x', y').
        public void Quay(double x, double y, out double xq, out double yq) { double c = Math.Cos(Goc), s = Math.Sin(Goc); xq = x * c + y * s; yq = y * c - x * s; }

        /// Trục đo xiên: u = x + k·y·cos α; v = z + k·y·sin α; sâu = y.
        public static PhepChieu TrucDoXien(double gocDo, double heSoY)
        {
            double a = gocDo * Math.PI / 180, k = heSoY;
            PhepChieu p = new PhepChieu();
            p.M = new double[] { 1, k * Math.Cos(a), 0, 0, k * Math.Sin(a), 1, 0, 1, 0 };
            return p;
        }

        /// Trục đo đều (30°/30°, tỉ lệ 1:1 cả ba trục): u = (x − y)·cos 30°; v = (x + y)·sin 30° + z — kiểu sơ đồ không gian trong hồ sơ người dùng nộp.
        public static PhepChieu TrucDoDeu()
        {
            PhepChieu p = new PhepChieu(); double c = Math.Cos(Math.PI / 6);
            p.M = new double[] { c, -c, 0, 0.5, 0.5, 1, 0.5, 0.5, -1 };
            return p;
        }

        /// Trực giao: xoay quanh Z góc yaw ψ (x' = x cos ψ − y sin ψ, y' = x sin ψ + y cos ψ), rồi nghiêng pitch θ (0 = nhìn ngang, 90 = nhìn từ trên):
        /// u = x'; v = y'·sin θ + z·cos θ; sâu = y'·cos θ − z·sin θ.
        public static PhepChieu Xoay(double yawDo, double pitchDo)
        {
            double y = yawDo * Math.PI / 180, t = pitchDo * Math.PI / 180;
            double cy = Math.Cos(y), sy = Math.Sin(y), ct = Math.Cos(t), st = Math.Sin(t);
            PhepChieu p = new PhepChieu();
            p.M = new double[] { cy, -sy, 0, sy * st, cy * st, ct, sy * ct, cy * ct, -st };
            return p;
        }

        /// Đã nhân TiLe + cộng Dich.
        public void Chieu(double x, double y, double z, out double u, out double v)
        {
            if (Goc != 0) Quay(x, y, out x, out y);
            u = (M[0] * x + M[1] * y + M[2] * z) * TiLe + DichU;
            v = (M[3] * x + M[4] * y + M[5] * z) * TiLe + DichV;
        }

        public double DoSau(double x, double y, double z) { if (Goc != 0) Quay(x, y, out x, out y); return M[6] * x + M[7] * y + M[8] * z; }
    }
}
