// Đường đi giữa lối đi (không ôm tường) trên lưới của BtDuong, để vẽ tuyến thoát nạn: QCVN 06:2022/BXD 3.3.2 đo dọc theo tâm đường thoát nạn. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.Geometry; // không dùng kiểu nào: bộ thử thuần bỏ qua tệp có chữ này
using TKPCCC.TinhToan.Binh;
using TKPCCC.TinhToan.DoRoi;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC
{
    public partial class Lenh
    {
        partial class BtDuong
        {
            double[] thoang; // m từ giữa ô tới chỗ chắn gần nhất, đo gần đúng theo tám hướng
            void DungThoang()
            {
                if (phong == null) Dung(); thoang = new double[phong.Length]; double c = o * Math.Sqrt(2);
                for (int k = 0; k < phong.Length; k++) thoang[k] = phong[k] < 0 ? 0 : (mo[k] & 3) != 3 || (mo[k - 1] & 1) == 0 || (mo[k - nx] & 2) == 0 ? o / 2 : 1e9;
                foreach (int huong in new int[] { 1, -1 })
                    for (int i = nx + 1; i < phong.Length - nx - 1; i++)
                    {
                        int k = huong > 0 ? i : phong.Length - 1 - i;
                        thoang[k] = Math.Min(thoang[k], Math.Min(Math.Min(thoang[k - huong], thoang[k - huong * nx]) + o, Math.Min(thoang[k - huong * nx - 1], thoang[k - huong * nx + 1]) + c));
                    }
            }

            /// Đường từ p tới nguồn s (lối ra) đi giữa lối đi, đã nắn thành ít đoạn thẳng; null = không có đường. Luật xuyên phòng như Loang.
            public List<double[]> Tam(double[] s, double[] p)
            {
                const double XA = 1.2, PHAT_SAT = 3; // m: cách tường từ thế trở lên thì không phải né; càng sát tường càng đắt, sát hẳn thì gấp 4
                if (thoang == null) DungThoang();
                Func<double[], int> oCua = q => { double[] g = mb.Phong[(int)q[2]].KeoVao(q[0], q[1], 0.1); return Quanh(g[0], g[1], 1.2).Where(k => phong[k] == (int)q[2] && !Tuong(g[0], g[1], X(k), Y(k)) && !Don(g[0], g[1], X(k), Y(k))).DefaultIfEmpty(OTrong((int)q[2], g[0], g[1])).First(); };
                int dau = oCua(s), cuoi = oCua(p); if (dau < 0 || cuoi < 0) return null;
                Dictionary<int, double> d = new Dictionary<int, double> { { dau, 0 } }; Dictionary<int, int> tu = new Dictionary<int, int>(); HashSet<int> xong = new HashSet<int>(); int i0 = (int)s[2];
                SortedSet<Tuple<double, int>> dong = new SortedSet<Tuple<double, int>> { Tuple.Create(0.0, dau) };
                while (dong.Count > 0 && !xong.Contains(cuoi))
                {
                    Tuple<double, int> n0 = dong.Min; dong.Remove(n0); int k = n0.Item2; if (!xong.Add(k)) continue; if ((xong.Count & 4095) == 0) KiemEsc();
                    Action<int, double> sang = (j, them) =>
                    {
                        double v = n0.Item1 + Cach(k, j) * (1 + PHAT_SAT * Math.Max(0, 1 - Math.Min(thoang[k], thoang[j]) / XA)) + them, cu;
                        if (xong.Contains(j) || d.TryGetValue(j, out cu) && cu <= v) return; d[j] = v; tu[j] = k; dong.Add(Tuple.Create(v, j));
                    };
                    bool ph = (mo[k] & 1) != 0, tr = (mo[k - 1] & 1) != 0, len = (mo[k] & 2) != 0, xuong = (mo[k - nx] & 2) != 0;
                    if (ph) sang(k + 1, 0); if (tr) sang(k - 1, 0); if (len) sang(k + nx, 0); if (xuong) sang(k - nx, 0);
                    if (ph && len && (mo[k + 1] & 2) != 0 && (mo[k + nx] & 1) != 0) sang(k + nx + 1, 0); if (tr && len && (mo[k - 1] & 2) != 0 && (mo[k + nx - 1] & 1) != 0) sang(k + nx - 1, 0);
                    if (ph && xuong && (mo[k + 1 - nx] & 2) != 0 && (mo[k - nx] & 1) != 0) sang(k - nx + 1, 0); if (tr && xuong && (mo[k - 1 - nx] & 2) != 0 && (mo[k - nx - 1] & 1) != 0) sang(k - nx - 1, 0);
                    List<int> ben; if (noi.TryGetValue(k, out ben)) foreach (int j in ben) sang(j, phong[j] != phong[k] && phong[k] != i0 && !loiDi[phong[k]] ? PHAT : 0);
                }
                if (!xong.Contains(cuoi)) return null;
                List<double[]> t = new List<double[]> { new double[] { p[0], p[1] } }; for (int k = cuoi; ; k = tu[k]) { t.Add(new double[] { X(k), Y(k) }); if (k == dau) break; } t.Add(new double[] { s[0], s[1] });
                List<double[]> kq = new List<double[]> { t[0] }; Gon(t, 0, t.Count - 1, kq); 
                // m trống từ (x, y) theo hướng (dx, dy): tới tường, kính, nét đơn hay ranh phòng; quá 4 m thì thôi
                Func<double, double, double, double, double> ho = (x, y, dx, dy) =>
                {
                    int i = PhongTai(x, y); double a = 0, b = 4; if (i < 0) return b; Func<double, bool> chan = m => Tuong(x, y, x + dx * m, y + dy * m) || Don(x, y, x + dx * m, y + dy * m);
                    if (!chan(b)) return b; while (b - a > 0.01) { double m = (a + b) / 2; if (chan(m)) b = m; else a = m; } return b;
                };
                return TinhBinh.CanGiua(TinhBinh.Nan(kq, Thang), 4, ho, Thang);
            }

            /// Bớt điểm: đoạn a-b lệch đường gốc dưới 0,3 m mà đi thẳng được thì giữ hai đầu. Thêm vào kq các điểm sau a, tới b.
            void Gon(List<double[]> t, int a, int b, List<double[]> kq)
            {
                int xa = -1; double m = 0, l = Math.Max(1e-9, TinhDoRoi.Cach(t[a], t[b])), ux = (t[b][0] - t[a][0]) / l, uy = (t[b][1] - t[a][1]) / l;
                for (int i = a + 1; i < b; i++) { double e = BtToiDoan((t[a][0] + t[b][0]) / 2, (t[a][1] + t[b][1]) / 2, ux, uy, l / 2, t[i][0], t[i][1]); if (e > m) { m = e; xa = i; } }
                if (b - a < 2 || m <= 0.3 && Thang(t[a], t[b])) { kq.Add(t[b]); return; }
                if (m <= 0.3) xa = (a + b) / 2; Gon(t, a, xa, kq); Gon(t, xa, b, kq);
            }
        }
    }
}
