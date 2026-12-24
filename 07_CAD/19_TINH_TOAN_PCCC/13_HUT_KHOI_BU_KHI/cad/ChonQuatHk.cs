// Phép tính 13 hút khói — máy chọn chỗ đặt quạt hoặc trục hút khói của một hệ. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.TinhToan.HutKhoi
{
    public static class ChonQuatHk
    {
        // Quy ước của plugin
        const double GAN_TRUC = 15, CACH = 3;                           // m: trục xa vùng hơn thì bỏ; hai chỗ thử cách nhau
        const int MAX_THU = 12;
        const string SUA = " Máy tự chọn: kéo quạt trên bản vẽ rồi quét lại được.";

        /// truc: chỗ đặt trục, hộp kỹ thuật. gia: H cần (Pa) khi đặt quạt ở điểm đó, NaN = không đi ống được. Không có chỗ nào ⇒ null. cach: câu giải thích để in.
        public static double[] Chon(HeTd he, List<double[]> truc, Func<double[], double> gia, out string cach)
        {
            double x0 = he.Vung.Min(v => v.V.Bien.Min(p => p[0])), y0 = he.Vung.Min(v => v.V.Bien.Min(p => p[1]));
            // Toạ độ trong khung vùng, tới mm: bằng điểm thì xếp theo đây, không theo thứ tự vẽ
            Func<double[], double> kx = p => Math.Round(p[0] - x0, 3), ky = p => Math.Round(p[1] - y0, 3);

            foreach (double[] p in truc.Where(p => Toi(he, p) <= GAN_TRUC).OrderBy(p => Math.Round(Toi(he, p), 3)).ThenBy(kx).ThenBy(ky).Take(MAX_THU))
            {
                if (double.IsNaN(gia(p))) continue;
                cach = "Đặt ở trục, hộp kỹ thuật gần vùng nhất, cách " + SoVn.Viet(Toi(he, p), 1) + " m. Cần xem lại: trục này có dành cho hút khói, còn trống không." + SUA;
                return p;
            }

            double[] kq = ReNhat(he.Vung.FindAll(v => v.GiapNgoai), gia, kx, ky);
            cach = "Không có trục gần vùng: đặt ở ranh vùng giáp mặt ngoài (máy đoán)";
            if (kq == null)
            {
                kq = ReNhat(he.Vung, gia, kx, ky);
                cach = "Không có trục gần vùng, không có chỗ giáp mặt ngoài dùng được: tạm đặt ở ranh vùng, cần xem lại vì chỗ này phải có trục đứng";
            }
            if (kq == null) { cach = "Không có chỗ nào đặt quạt mà đi ống được: tự chỉ điểm đặt quạt."; return null; }
            cach += "; chỗ có cột áp cần nhỏ nhất, " + SoVn.Viet(kq[2], 0) + " Pa." + SUA;
            return new double[] { kq[0], kq[1] };
        }

        /// {x, y, H} của chỗ có H nhỏ nhất trong các điểm giữa cạnh ranh, cạnh dài thử trước.
        static double[] ReNhat(List<VungTd> vung, Func<double[], double> gia, Func<double[], double> kx, Func<double[], double> ky)
        {
            List<double[]> canh = new List<double[]>(), thu = new List<double[]>();    // {x, y, dài}
            foreach (VungTd v in vung)
                for (int i = 0, j = v.V.Bien.Count - 1; i < v.V.Bien.Count; j = i++)
                {
                    double[] a = v.V.Bien[j], b = v.V.Bien[i];
                    canh.Add(new double[] { (a[0] + b[0]) / 2, (a[1] + b[1]) / 2, Math.Round(DungTuyenHk.Cach(a[0], a[1], b[0], b[1]), 3) });
                }
            foreach (double[] c in canh.OrderByDescending(p => p[2]).ThenBy(kx).ThenBy(ky))
                if (thu.Count < MAX_THU && thu.TrueForAll(p => DungTuyenHk.Cach(p[0], p[1], c[0], c[1]) >= CACH - 1e-6)) thu.Add(c);
            double[] kq = null;
            foreach (double[] c in thu.OrderBy(kx).ThenBy(ky))
            {
                double h = Math.Round(gia(new double[] { c[0], c[1] }), 1);
                if (!double.IsNaN(h) && (kq == null || h < kq[2])) kq = new double[] { c[0], c[1], h };
            }
            return kq;
        }

        static double Toi(HeTd he, double[] p) { return he.Vung.Min(v => DungTuyenHk.TrongVung(v.V, p[0], p[1]) ? 0 : PhanLoaiHk.ToiRanh(v.V, p)); }
    }
}
