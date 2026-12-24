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
        /// coCuoi: chỗ ống ngoặt lần cuối trước khi tới quạt đặt ở điểm đó, null = không ngoặt.
        public static double[] Chon(HeTd he, List<double[]> truc, Func<double[], double> gia, out string cach, Func<double[], double[]> coCuoi = null)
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

            // Tường đặc trước: trục, quạt đặt giữa ô cửa thì chắn lối thoát, giữa cửa sổ thì không có chỗ gắn
            List<VungTd> giap = he.Vung.FindAll(v => v.GiapNgoai);
            List<double[]> ngoai = giap.SelectMany(v => v.TuongNgoai).ToList();
            double[] kq = ReNhat(ngoai.FindAll(p => p[2] >= 0), gia, kx, ky) ?? ReNhat(ngoai.FindAll(p => p[2] < 0), gia, kx, ky); // hẹp dưới 1 m xét sau: ống có khi phải quay đứng mới lọt
            string nhac = " Ống xả đi ngoài tường này: tự soát cửa sổ, ban công các tầng trên.";
            cach = "Không có trục gần vùng: đặt ở mảng tường ngoài (máy đoán), né ô cửa, cửa sổ, cột, thang ngoài nhà";
            if (kq == null)
            {
                kq = ReNhat(ngoai = Cho(giap, true), gia, kx, ky);
                cach = "Không có trục gần vùng: đặt ở ranh vùng giáp mặt ngoài (máy đoán)";
                nhac = giap.Exists(v => v.ChoNgoai.Count > 0) ? " Không có mảng tường ngoài nào dùng được: chỗ này có thể là ô cửa, cửa sổ, cột hoặc sát thang ngoài nhà, phải dời quạt." : "";
            }
            // Khúc ống cuối chỉ men theo tường: dời quạt tới đúng chỗ ống chạm tường, cùng khúc ranh ⇒ bớt một co sát quạt
            double[] co = kq == null || coCuoi == null ? null : coCuoi(new double[] { kq[0], kq[1] });
            if (co != null && he.Vung.Exists(v => PhanLoaiHk.ToiRanh(v.V, co) <= 0.01) && ngoai.Exists(c => c[0] == kq[0] && c[1] == kq[1] && DungTuyenHk.Cach(c[0], c[1], co[0], co[1]) <= c[2] / 2))
            {
                double h = Math.Round(gia(co), 1);
                if (h < kq[2]) kq = new double[] { co[0], co[1], h };
            }
            if (kq == null)
            {
                kq = ReNhat(Cho(he.Vung, false), gia, kx, ky);
                cach = "Không có trục gần vùng, không có chỗ giáp mặt ngoài dùng được: tạm đặt ở ranh vùng";
                nhac = " Chỗ này có thể là ô cửa: phải dời quạt tới chỗ có trục đứng.";
            }
            if (kq == null) { cach = "Không có chỗ nào đặt quạt mà đi ống được: tự chỉ điểm đặt quạt."; return null; }
            cach += "; chỗ có cột áp cần nhỏ nhất, " + SoVn.Viet(kq[2], 0) + " Pa." + nhac + SUA;
            return new double[] { kq[0], kq[1] };
        }

        /// q nằm trên khúc ranh giáp mặt ngoài: quạt gắn tường chứ không phải trục đứng. Quạt có thể đã dời dọc khúc ranh tới chỗ ống ngoặt.
        public static bool OMatNgoai(HeTd he, double[] q) { return he.Vung.Exists(v => PhanLoaiHk.ToiRanh(v.V, q) <= 0.01 && v.ChoNgoai.Exists(c => DungTuyenHk.Cach(c[0], c[1], q[0], q[1]) <= c[2] / 2 + 1e-6)); }

        /// Bề rộng tường đặc tính đều hai bên q, mm; 0 = q không nằm trên mảng tường ngoài nào đã dò được.
        public static double RongTuong(HeTd he, double[] q)
        {
            double kq = 0;
            foreach (double[] c in he.Vung.SelectMany(v => v.TuongNgoai))
            {
                double a = DungTuyenHk.Cach(q[0], q[1], c[3], c[4]), b = DungTuyenHk.Cach(q[0], q[1], c[5], c[6]);
                if (a + b <= DungTuyenHk.Cach(c[3], c[4], c[5], c[6]) + 0.01) kq = Math.Max(kq, 2000 * Math.Min(a, b));
            }
            return kq;
        }

        /// {x, y, dài} các chỗ thử trên ranh: giữa khúc giáp mặt ngoài đã dò được, không có thì giữa mỗi cạnh.
        static List<double[]> Cho(List<VungTd> vung, bool ngoai)
        {
            List<double[]> kq = new List<double[]>();
            foreach (VungTd v in vung)
            {
                if (ngoai && v.ChoNgoai.Count > 0) { kq.AddRange(v.ChoNgoai); continue; }
                for (int i = 0, j = v.V.Bien.Count - 1; i < v.V.Bien.Count; j = i++)
                {
                    double[] a = v.V.Bien[j], b = v.V.Bien[i];
                    kq.Add(new double[] { (a[0] + b[0]) / 2, (a[1] + b[1]) / 2, DungTuyenHk.Cach(a[0], a[1], b[0], b[1]) });
                }
            }
            return kq;
        }

        /// {x, y, H} của chỗ có H nhỏ nhất, khúc dài thử trước.
        static double[] ReNhat(List<double[]> canh, Func<double[], double> gia, Func<double[], double> kx, Func<double[], double> ky)
        {
            List<double[]> thu = new List<double[]>();
            foreach (double[] c in canh.OrderByDescending(p => Math.Round(p[2], 3)).ThenBy(kx).ThenBy(ky))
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
