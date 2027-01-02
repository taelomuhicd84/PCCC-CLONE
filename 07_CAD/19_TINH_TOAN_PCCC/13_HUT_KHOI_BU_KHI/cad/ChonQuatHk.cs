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
        const double XA_TUONG = 0.5;                                    // m: quạt kéo tay lệch khỏi mặt tường trong chừng này (cả bề dày tường) vẫn là gắn ở mảng đó
        const double BOC = 200;                                         // mm: dời quạt thì hai bên ống còn chừa tổng cộng chừng này cho lớp bọc
        const string SUA = " Máy tự chọn: muốn chỗ khác thì kéo quạt rồi chạy lại Tự động từ vùng.";
        internal const string NHAC_TRUC = " Cần xem lại: trục này có dành cho hút khói, còn trống không.",
            NHAC_TUONG = " Ống xả ra ở tường này: tự soát ban công, mái che phía trên, chiếu nghỉ thang ngoài nhà."; // quạt người dùng kéo tới thì lượt tự động cũng nhắc
        const double BUOC_CHO = 0.25, KHUC_CHO = 8, DAI_THEM = 1.5;     // m, m: dò chỗ đặt cửa xả dọc tường, chia khúc dài; ống dài hơn tuyến ngắn nhất quá chừng này lần thì thôi

        /// truc: chỗ đặt trục, hộp kỹ thuật. gia: H cần (Pa) khi đặt quạt ở điểm đó, NaN = không đi ống được. Không có chỗ nào ⇒ null. cach: câu giải thích để in.
        /// coCuoi: {x, y, bề rộng ống mm} chỗ ống ngoặt lần cuối trước khi tới quạt đặt ở điểm đó, null = không ngoặt.
        /// oCua: {xa, ya, xb, yb, nx, ny} ô cửa, cửa sổ đã nhận ra ở mặt ngoài của tầng, (nx; ny) hướng ra ngoài. ong: {bề rộng mm, tổng dài m} của tuyến vừa tính bằng gia. Có cả hai thì tìm chỗ cửa xả cách mọi ô cửa theo D.9 d trước.
        public static double[] Chon(HeTd he, List<double[]> truc, Func<double[], double> gia, out string cach, Func<double[], double[]> coCuoi = null, List<double[]> oCua = null, Func<double[]> ong = null)
        {
            double x0 = he.Vung.Min(v => v.V.Bien.Min(p => p[0])), y0 = he.Vung.Min(v => v.V.Bien.Min(p => p[1]));
            // Toạ độ trong khung vùng, tới mm: bằng điểm thì xếp theo đây, không theo thứ tự vẽ
            Func<double[], double> kx = p => Math.Round(p[0] - x0, 3), ky = p => Math.Round(p[1] - y0, 3);

            foreach (double[] p in truc.Where(p => Toi(he, p) <= GAN_TRUC).OrderBy(p => Math.Round(Toi(he, p), 3)).ThenBy(kx).ThenBy(ky).Take(MAX_THU))
            {
                if (double.IsNaN(gia(p))) continue;
                cach = "Đặt ở trục, hộp kỹ thuật gần vùng nhất, cách " + SoVn.Viet(Toi(he, p), 1) + " m." + NHAC_TRUC + SUA;
                return p;
            }

            // Tường đặc trước: trục, quạt đặt giữa ô cửa thì chắn lối thoát, giữa cửa sổ thì không có chỗ gắn
            List<VungTd> giap = he.Vung.FindAll(v => v.GiapNgoai);
            List<double[]> ngoai = giap.SelectMany(v => v.TuongNgoai).ToList();
            double[] kq = ReNhat(ngoai.FindAll(p => p[2] >= 0), gia, kx, ky) ?? ReNhat(ngoai.FindAll(p => p[2] < 0), gia, kx, ky); // hẹp dưới 1 m xét sau: ống có khi phải quay đứng mới lọt
            string nhac = NHAC_TUONG, vi = "có cột áp cần nhỏ nhất, "; bool ne = true;
            if (kq != null && oCua != null && oCua.Count > 0 && ong != null)
            {
                gia(new double[] { kq[0], kq[1] });
                double[] o0 = ong(); double can = HangSo.So(PhienHutKhoi.DU_LIEU, "xa_cach_o_cua_min");
                Func<double[], double> ngan = p => { double h = gia(p); return ong()[1] <= DAI_THEM * o0[1] + 1e-6 ? h : double.NaN; };
                List<List<double[]>> day = ChoXa(he, giap, o0[0] + BOC, oCua);
                // Khúc tường mà cửa xả cách mọi ô cửa đủ xa; không có thì chỗ xa ô cửa nhất
                List<double[]> dat = new List<double[]>();
                foreach (List<double[]> d in day)
                    for (int i = 0, j; i < d.Count; i = Math.Max(j, i + 1))
                    {
                        for (j = i; j < d.Count && d[j][2] >= can && DungTuyenHk.Cach(d[i][0], d[i][1], d[j][0], d[j][1]) <= KHUC_CHO; j++) { }
                        if (j > i) dat.Add(new double[] { (d[i][0] + d[j - 1][0]) / 2, (d[i][1] + d[j - 1][1]) / 2, DungTuyenHk.Cach(d[i][0], d[i][1], d[j - 1][0], d[j - 1][1]), d[i][3], d[i][4], d[i][5], d[i][6] });
                    }
                double[] xa = ReNhat(dat, ngan, kx, ky);
                ne = xa != null;
                if (ne) ngoai = dat;
                else
                {
                    List<double[]> thu = new List<double[]>();
                    foreach (double[] d in day.SelectMany(d => d).OrderByDescending(d => Math.Round(d[2], 1)).ThenBy(kx).ThenBy(ky))
                        if (thu.Count < MAX_THU && thu.TrueForAll(p => DungTuyenHk.Cach(p[0], p[1], d[0], d[1]) >= CACH)) thu.Add(new double[] { d[0], d[1], 0, d[3], d[4], d[5], d[6] });
                    foreach (double[] d in thu) { double h = Math.Round(ngan(d), 1); if (!double.IsNaN(h)) { xa = new double[] { d[0], d[1], h }; ngoai = thu; vi = "xa ô cửa nhất, cột áp cần "; break; } }
                }
                kq = xa ?? kq;
            }
            cach = "Không có trục gần vùng: đặt ở mảng tường ngoài (máy đoán), né " + (ne ? "ô cửa, cửa sổ máy nhận ra, " : "") + "cột, thang ngoài nhà";
            if (kq == null)
            {
                kq = ReNhat(ngoai = Cho(giap, true), gia, kx, ky);
                cach = "Không có trục gần vùng: đặt ở ranh vùng giáp mặt ngoài (máy đoán)";
                nhac = giap.Exists(v => v.ChoNgoai.Count > 0) ? " Không có mảng tường ngoài nào dùng được: chỗ này có thể là ô cửa, cửa sổ, cột hoặc sát thang ngoài nhà, phải dời quạt." : "";
            }
            // Khúc ống cuối chỉ men theo tường: dời quạt tới đúng chỗ ống chạm tường, cùng khúc ranh, ống còn lọt mảng tường ⇒ bớt một co sát quạt
            double[] co = kq == null || coCuoi == null ? null : coCuoi(new double[] { kq[0], kq[1] });
            double[] mang = co == null ? null : Mang(he, co);
            if (co != null && (mang == null || RongTuong(mang, co) >= co[2] + BOC) && he.Vung.Exists(v => PhanLoaiHk.ToiRanh(v.V, co) <= 0.01) && ngoai.Exists(c => c[0] == kq[0] && c[1] == kq[1] && DungTuyenHk.Cach(c[0], c[1], co[0], co[1]) <= c[2] / 2))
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
            cach += "; lúc máy chọn, chỗ này " + vi + SoVn.Viet(kq[2], 0) + " Pa." + nhac + SUA;
            return new double[] { kq[0], kq[1] };
        }

        /// Dọc từng mảng tường ngoài lọt cửa xả rộng rong mm: {x, y, khoảng cách từ mép tới ô cửa gần nhất, hai đầu mảng}.
        static List<List<double[]>> ChoXa(HeTd he, List<VungTd> giap, double rong, List<double[]> oCua)
        {
            List<List<double[]>> kq = new List<List<double[]>>();
            foreach (double[] c in giap.SelectMany(v => v.TuongNgoai).GroupBy(t => Math.Round(t[3], 3) + ";" + Math.Round(t[4], 3) + ";" + Math.Round(t[5], 3) + ";" + Math.Round(t[6], 3)).Select(k => k.First()))
            {
                double[] mang = { c[3], c[4], c[5], c[6] }; double dai = DungTuyenHk.Cach(c[3], c[4], c[5], c[6]), ho = dai - rong / 1000;
                if (ho < 0) continue;
                int n = (int)Math.Ceiling(ho / BUOC_CHO - 1e-9);
                kq.Add(Enumerable.Range(0, n + 1).Select(i =>
                {
                    double t = (rong / 2000 + (n == 0 ? ho / 2 : ho * i / n)) / dai; double[] q = { c[3] + (c[5] - c[3]) * t, c[4] + (c[6] - c[4]) * t };
                    return new double[] { q[0], q[1], CachCua(he, mang, q, rong - BOC, oCua), c[3], c[4], c[5], c[6] };
                }).ToList());
            }
            return kq;
        }

        /// Khoảng cách trên mặt bằng, m, từ mép cửa xả rộng rong mm ở q tới mép ô cửa gần nhất; cùng mặt tường thì đo dọc tường. Ô cửa ở mặt nhà đối lưng thì bỏ qua. Không có ô nào: dương vô cùng.
        public static double CachCua(HeTd he, double[] mang, double[] q, double rong, List<double[]> oCua)
        {
            double dai = DungTuyenHk.Cach(mang[0], mang[1], mang[2], mang[3]), ux = (mang[2] - mang[0]) / dai, uy = (mang[3] - mang[1]) / dai, nx = -uy, ny = ux, nua = rong / 2000, tot = double.PositiveInfinity, t;
            if (he.Vung.Exists(v => DungTuyenHk.TrongVung(v.V, q[0] + 0.3 * nx, q[1] + 0.3 * ny))) { nx = -nx; ny = -ny; }
            double[] a = { q[0] - ux * nua, q[1] - uy * nua }, b = { q[0] + ux * nua, q[1] + uy * nua };
            foreach (double[] c in oCua)
            {
                double huong = c[4] * nx + c[5] * ny, mx = (c[0] + c[2]) / 2 - q[0], my = (c[1] + c[3]) / 2 - q[1], truoc = mx * nx + my * ny;
                if (huong < -0.5 && truoc < 0) continue;                // mặt sau nhà
                double u1 = (c[0] - q[0]) * ux + (c[1] - q[1]) * uy, u2 = (c[2] - q[0]) * ux + (c[3] - q[1]) * uy;
                double d = huong > 0.9 && Math.Abs(truoc) <= XA_TUONG ? Math.Max(0, Math.Max(Math.Min(u1, u2) - nua, -nua - Math.Max(u1, u2)))
                    : new double[] { DungTuyenHk.ToiDoan(a[0], a[1], c, new double[] { c[2], c[3] }, out t), DungTuyenHk.ToiDoan(b[0], b[1], c, new double[] { c[2], c[3] }, out t), DungTuyenHk.ToiDoan(c[0], c[1], a, b, out t), DungTuyenHk.ToiDoan(c[2], c[3], a, b, out t) }.Min();
                tot = Math.Min(tot, d);
            }
            return tot;
        }

        /// Đối chiếu cửa xả ở tường ngoài với QCVN 06 D.9 d. rong: mm; v: vận tốc xả, m/s. "" = quạt không gắn ở mảng tường đã dò.
        public static string CauXa(HeTd he, double[] q, double rong, double v, List<double[]> oCua)
        {
            double[] mang = Mang(he, q);
            if (mang == null) return "";
            double d = CachCua(he, mang, q, rong, oCua), can = HangSo.So(PhienHutKhoi.DU_LIEU, "xa_cach_o_cua_min"), vMin = HangSo.So(PhienHutKhoi.DU_LIEU, "xa_van_toc_gan_min");
            string chua = " Máy chưa kiểm phương đứng (ô cửa tầng trên, tầng dưới), cửa xả cách mặt đất hơn " + SoVn.VietGon(HangSo.So(PhienHutKhoi.DU_LIEU, "xa_cach_dat_min"), 1) + " m, và cửa sổ chỉ vẽ nét mà máy không nhận ra.";
            string kc = "mép louver cách mép ô cửa gần nhất " + SoVn.Viet(Math.Floor(d * 100) / 100, 2) + " m", doi = "từ " + SoVn.VietGon(can, 1) + " m";
            if (double.IsInfinity(d)) return "Cửa xả ở tường ngoài (QCVN 06, D.9 d): máy không nhận ra ô cửa nào ở mặt ngoài tầng này, cần cách ô cửa " + doi + "." + chua;
            if (d >= can) return "Cửa xả ở tường ngoài: " + kc + ", đạt mức " + doi + " theo phương ngang (QCVN 06, D.9 d)." + chua;
            if (v >= vMin) return "Cửa xả ở tường ngoài: " + kc + ", dưới " + SoVn.VietGon(can, 1) + " m nhưng vận tốc xả " + SoVn.Viet(v, 1) + " m/s, từ " + SoVn.VietGon(vMin, 0) + " m/s nên được đặt gần hơn (QCVN 06, D.9 d)." + chua;
            return "KHÔNG ĐẠT QCVN 06, D.9 d: " + kc + ", phải " + doi + "; chỉ được gần hơn khi vận tốc xả từ " + SoVn.VietGon(vMin, 0) + " m/s, đang khoảng " + SoVn.Viet(v, 1) + " m/s. Hai lối ra: đưa ống xả lên quá mái, hoặc dùng quạt gắn mái." + chua;
        }

        /// q nằm trên khúc ranh giáp mặt ngoài: quạt gắn tường chứ không phải trục đứng. Quạt có thể đã dời dọc khúc ranh tới chỗ ống ngoặt.
        public static bool OMatNgoai(HeTd he, double[] q) { return he.Vung.Exists(v => PhanLoaiHk.ToiRanh(v.V, q) <= 0.01 && v.ChoNgoai.Exists(c => DungTuyenHk.Cach(c[0], c[1], q[0], q[1]) <= c[2] / 2 + 1e-6)); }

        /// {xa, ya, xb, yb} hai đầu mảng tường ngoài đặc mà quạt ở q gắn vào, sát q nhất; null = không có mảng nào đã dò được.
        public static double[] Mang(HeTd he, double[] q)
        {
            return he.Vung.SelectMany(v => v.TuongNgoai).Select(c => new double[] { c[3], c[4], c[5], c[6] }).Where(c => RongTuong(c, q) > 0).OrderBy(c => Math.Round(Chieu(c, q)[1], 2)).ThenByDescending(c => RongTuong(c, q)).FirstOrDefault();
        }

        /// Bề rộng mảng tường tính đều hai bên q, mm; 0 = q không ở mảng đó.
        public static double RongTuong(double[] mang, double[] q)
        {
            double[] c = Chieu(mang, q);
            return c[1] <= XA_TUONG && c[0] > 0 && c[0] < c[2] ? 2000 * Math.Min(c[0], c[2] - c[0]) : 0;
        }

        /// {dọc theo mảng, lệch ngang, dài mảng} của q, m.
        static double[] Chieu(double[] mang, double[] q)
        {
            double x = mang[2] - mang[0], y = mang[3] - mang[1], dai = Math.Sqrt(x * x + y * y), u = q[0] - mang[0], v = q[1] - mang[1];
            return new double[] { (u * x + v * y) / dai, Math.Abs(u * y - v * x) / dai, dai };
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

        /// Véc tơ đơn vị chạy dọc ranh vùng gần p nhất.
        public static double[] DocRanh(HeTd he, double[] p)
        {
            const double E = 0.01;
            double x = Toi(he, new double[] { p[0] + E, p[1] }) - Toi(he, new double[] { p[0] - E, p[1] }), y = Toi(he, new double[] { p[0], p[1] + E }) - Toi(he, new double[] { p[0], p[1] - E }), l = Math.Sqrt(x * x + y * y);
            return l < 1e-9 ? new double[] { 1, 0 } : new double[] { -y / l, x / l };
        }

        static double Toi(HeTd he, double[] p) { return he.Vung.Min(v => DungTuyenHk.TrongVung(v.V, p[0], p[1]) ? 0 : PhanLoaiHk.ToiRanh(v.V, p)); }
    }
}
