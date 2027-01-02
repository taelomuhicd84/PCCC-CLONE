// Khoanh khu vực tính toán thủy lực lên mặt bằng đầu phun: đám mây quanh các đầu phun hoạt động, tên nút đường chủ đạo, chữ dẫn đặt ngoài mây. File THUẦN, dùng
// chung đám mây, chữ dẫn, phép né chữ của sơ đồ không gian (SoDoKg.cs); vẽ lên bản vẽ: KhoanhMb.cs.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public partial class SoDoKg
    {
        readonly double[] khungMb; // khung người dùng quét: ra ngoài là khung tên, hình khác
        readonly double[] nha; // hộp bao đầu phun của tầng nới ra tường ngoài {u1, v1, u2, v2}; null = không phải mặt bằng
        readonly double[] tranh; // đỉnh vùng chữ dẫn không được đè {u, v, …}; null = không có

        /// Hình theo toạ độ chung của tầng có đầu phun chủ đạo (m, trừ gốc tầng). Không có đầu phun hoạt động ⇒ hình rỗng. chuCo: hộp {x1, y1, x2, y2} của chữ,
        /// kích thước có sẵn trên mặt bằng, chữ dẫn né các hộp đó. quay (radian): phương ngang màn hình khi khung nhìn đang xoay; hình trả theo hệ đã quay, lúc vẽ phải quay trả lại.
        public static HinhPhang MatBang(MangOng m, KetQuaMang kq, double caoChu, List<double[]> chuCo, double quay = 0, double[] khung = null)
        {
            return kq.DauHoatDong.Count == 0 || kq.DauChuDao < 0 ? new HinhPhang() : new SoDoKg(m, kq, caoChu, chuCo, quay, khung).h;
        }

        // shortcut: chữ dẫn không né nét tường; cần thì đưa thêm nét nền vào "can"
        SoDoKg(MangOng m, KetQuaMang kq, double caoChu, List<double[]> chuCo, double quay, double[] khung)
        {
            double cq = Math.Cos(quay), sq = Math.Sin(quay); Func<double, double, double[]> Q = (x, y) => D(x * cq + y * sq, y * cq - x * sq);
            if (khung != null) { double[] g1 = Q(khung[0], khung[1]), g2 = Q(khung[2], khung[3]); khungMb = new double[] { Math.Min(g1[0], g2[0]), Math.Min(g1[1], g2[1]), Math.Max(g1[0], g2[0]), Math.Max(g1[1], g2[1]) }; }
            c = caoChu / 1.6; foreach (double[] b0 in chuCo) { double[] g1 = Q(b0[0], b0[1]), g2 = Q(b0[2], b0[3]), b = { Math.Min(g1[0], g2[0]), Math.Min(g1[1], g2[1]), Math.Max(g1[0], g2[0]), Math.Max(g1[1], g2[1]) }; can.Add(new double[] { b[0], b[1], b[2], b[3], 2 }); can.Add(new double[] { b[0], b[3], b[2], b[1], 2 }); if (b[3] - b[1] < 3 * c) can.Add(new double[] { b[0], (b[1] + b[3]) / 2, b[2], (b[1] + b[3]) / 2, 2 }); }
            this.m = m; this.kq = kq; caoDo = ""; // chữ dẫn cao 1,6 c: trên mặt bằng lấy đúng cỡ chữ in
            int tang = m.Nut[kq.DauChuDao].Tang; uv = new double[m.Nut.Count][];
            foreach (NutMang n in m.Nut) if (n.Tang == tang) uv[n.Id] = Q(n.X, n.Y);
            foreach (DoanMang d in m.Doan)
            {
                if (d.Khoa == MangOng.KHOA_NGUON_AO || uv[d.Tu] == null || uv[d.Toi] == null) continue;
                List<double[]> p = new List<double[]>(); p.Add(uv[d.Tu]); if (d.Duong != null) p.AddRange(d.Duong.ConvertAll(x => Q(x[0], x[1]))); p.Add(uv[d.Toi]);
                for (int i = 1; i < p.Count; i++) can.Add(new double[] { p[i - 1][0], p[i - 1][1], p[i][0], p[i][1], 1 });
            }
            foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun && uv[n.Id] != null) 
                {
                    double[] p = uv[n.Id]; foreach (int z in new int[] { -1, 1 }) can.Add(new double[] { p[0] - c, p[1] - z * c, p[0] + c, p[1] + z * c, 3 });
                    nha = nha == null ? new double[] { p[0], p[1], p[0], p[1] } : new double[] { Math.Min(nha[0], p[0]), Math.Min(nha[1], p[1]), Math.Max(nha[2], p[0]), Math.Max(nha[3], p[1]) };
                }
            if (nha != null) { const double TUONG = 2; nha[0] -= TUONG; nha[1] -= TUONG; nha[2] += TUONG; nha[3] += TUONG; } // đầu phun cách tường không quá nửa bước, cộng bề dày tường
            tranh = MayVuong(3 * c);
            TenNut();
            ChuDan(tranh, ChuKhuVuc());
            ChuDan(uv[kq.DauChuDao], new string[] { "ĐẦU PHUN CHỦ ĐẠO" });
        }

        /// Mây viền vuông góc quanh đúng các đầu hoạt động, như hồ sơ mẫu: chia ô theo hàng, cột đầu phun (ranh ở giữa hai hàng), ô có đầu hoạt động thì lấy, khoảng trống
        /// giữa hai ô đã lấy trên một hàng, một cột thì lấp, hai ô chạm góc thì nối; ô có đầu không tính không bao giờ lấy. r: nới ra ngoài đầu ngoài cùng. Trả đỉnh cung của viền dài nhất.
        double[] MayVuong(double r)
        {
            List<double[]> co = new List<double[]>(), khac = new List<double[]>();
            foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun && uv[n.Id] != null) (kq.DauHoatDong.Contains(n.Id) ? co : khac).Add(uv[n.Id]);
            double[][] vach = { VachO(co, khac, 0, r), VachO(co, khac, 1, r) }; int nx = vach[0].Length - 1, ny = vach[1].Length - 1; int[,] o = new int[nx + 2, ny + 2]; // viền ngoài luôn 0
            Func<double[], int[]> oCua = p => new int[] { Array.FindLastIndex(vach[0], x => x <= p[0]) + 1, Array.FindLastIndex(vach[1], x => x <= p[1]) + 1 };
            foreach (double[] p in khac) { int[] q = oCua(p); if (q[0] >= 1 && q[0] <= nx && q[1] >= 1 && q[1] <= ny) o[q[0], q[1]] = -1; }
            foreach (double[] p in co) { int[] q = oCua(p); o[q[0], q[1]] = 1; }
            Func<int, int, int> lay = (i, j) => o[i, j] == 1 ? 1 : 0;
            for (bool doi = true; doi; )
            {
                doi = false;
                for (int truc = 0; truc < 2; truc++) for (int a = 1; a <= (truc == 0 ? ny : nx); a++) for (int b = 1, truoc = 0; b <= (truc == 0 ? nx : ny); b++)
                        {
                            int q = truc == 0 ? o[b, a] : o[a, b]; if (q == -1) truoc = 0; if (q != 1) continue;
                            for (int z = truoc + 1; truoc > 0 && z < b; z++) { doi = true; if (truc == 0) o[z, a] = 1; else o[a, z] = 1; }
                            truoc = b;
                        }
                for (int i = 1; i < nx; i++) for (int j = 1; j < ny; j++)
                    {
                        int a = lay(i, j), b = lay(i + 1, j), a1 = lay(i, j + 1), b1 = lay(i + 1, j + 1); if (a != b1 || b != a1 || a == b) continue;
                        int[][] q = a == 1 ? new int[][] { new int[] { i + 1, j }, new int[] { i, j + 1 } } : new int[][] { new int[] { i, j }, new int[] { i + 1, j + 1 } };
                        foreach (int[] z in q) if (o[z[0], z[1]] == 0) { o[z[0], z[1]] = 1; doi = true; break; }
                    }
            }
            // cạnh viền đi ngược chiều kim đồng hồ quanh ô đã lấy: {từ, tới} theo chỉ số mắt lưới
            Dictionary<string, List<int[]>> di = new Dictionary<string, List<int[]>>(); Action<int, int, int, int> canh = (a, b, x, y) => { string k = a + "|" + b; if (!di.ContainsKey(k)) di[k] = new List<int[]>(); di[k].Add(new int[] { a, b, x, y }); };
            for (int i = 1; i <= nx; i++) for (int j = 1; j <= ny; j++)
                {
                    if (o[i, j] != 1) continue;
                    if (lay(i, j - 1) == 0) canh(i - 1, j - 1, i, j - 1); if (lay(i + 1, j) == 0) canh(i, j - 1, i, j); if (lay(i, j + 1) == 0) canh(i, j, i - 1, j); if (lay(i - 1, j) == 0) canh(i - 1, j, i - 1, j - 1);
                }
            double[] tot = new double[0]; double daiNhat = 0;
            while (di.Count > 0)
            {
                List<double[]> bao = new List<double[]>(); int[] e = di.First().Value[0]; int a = e[0], b = e[1];
                while (true)
                {
                    List<int[]> l = di[e[0] + "|" + e[1]]; l.Remove(e); if (l.Count == 0) di.Remove(e[0] + "|" + e[1]); bao.Add(D(vach[0][e[0]], vach[1][e[1]])); if (e[2] == a && e[3] == b) break;
                    int hx = e[2] - e[0], hy = e[3] - e[1]; e = di[e[2] + "|" + e[3]].OrderBy(x => hx * (x[3] - x[1]) - hy * (x[2] - x[0])).Last(); // hai ô chạm góc: rẽ trái, giữ hai vòng rời
                }
                for (int i = bao.Count - 1; i >= 0; i--) { double[] t = bao[(i + bao.Count - 1) % bao.Count], s = bao[(i + 1) % bao.Count]; if (Math.Abs((bao[i][0] - t[0]) * (s[1] - bao[i][1]) - (bao[i][1] - t[1]) * (s[0] - bao[i][0])) < 1e-9) bao.RemoveAt(i); }
                double dai = 0; for (int i = 0; i < bao.Count; i++) dai += Dai(bao[i], bao[(i + 1) % bao.Count]);
                List<double[]> dc = new List<double[]>(); // mỗi cạnh chia đều riêng: góc vẫn vuông
                for (int i = 0; i < bao.Count; i++) { double[] t = bao[i], s = bao[(i + 1) % bao.Count]; int so = Math.Max(1, (int)Math.Round(Dai(t, s) / (3.5 * c))); for (int j = 0; j < so; j++) dc.Add(D(t[0] + (s[0] - t[0]) * j / so, t[1] + (s[1] - t[1]) * j / so)); }
                double[] d = VienMay(dc); if (dai > daiNhat) { daiNhat = dai; tot = d; }
            }
            return tot;
        }

        // ranh các ô theo một trục: giữa hai hàng đầu phun kề nhau (lệch nhau dưới 0,6 m coi là một hàng), hai mép nới tối đa r và không quá nửa đường tới hàng đầu không tính kế bên
        static double[] VachO(List<double[]> co, List<double[]> khac, int truc, double r)
        {
            List<double[]> hang = new List<double[]>(); // {đầu hàng, cuối hàng, có đầu hoạt động}
            foreach (double[] x in co.Select(p => D(p[truc], 1)).Concat(khac.Select(p => D(p[truc], 0))).OrderBy(x => x[0]))
            {
                double[] g = hang.LastOrDefault(); if (g == null || x[0] - g[0] > 0.6) hang.Add(new double[] { x[0], x[0], x[1] }); else { g[1] = x[0]; g[2] = Math.Max(g[2], x[1]); }
            }
            int a = hang.FindIndex(g => g[2] > 0), b = hang.FindLastIndex(g => g[2] > 0); List<double> t = new List<double>();
            t.Add(hang[a][0] - (a > 0 ? Math.Min(r, (hang[a][0] - hang[a - 1][1]) / 2) : r)); for (int i = a; i < b; i++) t.Add((hang[i][1] + hang[i + 1][0]) / 2);
            t.Add(hang[b][1] + (b + 1 < hang.Count ? Math.Min(r, (hang[b + 1][0] - hang[b][1]) / 2) : r)); return t.ToArray();
        }

        static bool Trong(List<double[]> bao, double x, double y)
        {
            bool r = false;
            for (int i = 0, j = bao.Count - 1; i < bao.Count; j = i++)
                if ((bao[i][1] > y) != (bao[j][1] > y) && x < (bao[j][0] - bao[i][0]) * (y - bao[i][1]) / (bao[j][1] - bao[i][1]) + bao[i][0]) r = !r;
            return r;
        }

        // ô chữ w × ho tâm (u; v) đè lên vùng: góc hoặc tâm ô nằm trong vùng, hay đỉnh vùng nằm trong ô
        static bool ChamVung(double[] vung, double u, double v, double w, double ho)
        {
            List<double[]> b = new List<double[]>(); for (int i = 0; i < vung.Length; i += 2) b.Add(D(vung[i], vung[i + 1]));
            for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) if (Trong(b, u + i * w / 2, v + j * ho / 2)) return true;
            return b.Exists(p => Math.Abs(p[0] - u) < w / 2 && Math.Abs(p[1] - v) < ho / 2);
        }
    }
}
