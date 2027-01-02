// Khoanh khu vực tính toán thủy lực lên mặt bằng đầu phun: đám mây quanh các đầu phun hoạt động, tên nút đường chủ đạo, chữ dẫn đặt ngoài mây. File THUẦN, dùng
// chung đám mây, chữ dẫn, phép né chữ của sơ đồ không gian (SoDoKg.cs); vẽ lên bản vẽ: KhoanhMb.cs.
using System;
using System.Collections.Generic;

namespace TKPCCC.TinhToan.ThuyLuc
{
    public partial class SoDoKg
    {
        readonly double[] tranh; // đỉnh vùng chữ dẫn không được đè {u, v, …}; null = không có

        /// Hình theo toạ độ chung của tầng có đầu phun chủ đạo (m, trừ gốc tầng). Không có đầu phun hoạt động ⇒ hình rỗng. chuCo: hộp {x1, y1, x2, y2} của chữ,
        /// kích thước có sẵn trên mặt bằng, chữ dẫn né các hộp đó. quay (radian): phương ngang màn hình khi khung nhìn đang xoay; hình trả theo hệ đã quay, lúc vẽ phải quay trả lại.
        public static HinhPhang MatBang(MangOng m, KetQuaMang kq, double caoChu, List<double[]> chuCo, double quay = 0)
        {
            return kq.DauHoatDong.Count == 0 || kq.DauChuDao < 0 ? new HinhPhang() : new SoDoKg(m, kq, caoChu, chuCo, quay).h;
        }

        // shortcut: chữ dẫn không né nét tường; cần thì đưa thêm nét nền vào "can"
        SoDoKg(MangOng m, KetQuaMang kq, double caoChu, List<double[]> chuCo, double quay)
        {
            double cq = Math.Cos(quay), sq = Math.Sin(quay); Func<double, double, double[]> Q = (x, y) => D(x * cq + y * sq, y * cq - x * sq);
            foreach (double[] b0 in chuCo) { double[] g1 = Q(b0[0], b0[1]), g2 = Q(b0[2], b0[3]), b = { Math.Min(g1[0], g2[0]), Math.Min(g1[1], g2[1]), Math.Max(g1[0], g2[0]), Math.Max(g1[1], g2[1]) }; can.Add(new double[] { b[0], b[1], b[2], b[3], 2 }); can.Add(new double[] { b[0], b[3], b[2], b[1], 2 }); }
            this.m = m; this.kq = kq; c = caoChu / 1.6; caoDo = ""; // chữ dẫn cao 1,6 c: trên mặt bằng lấy đúng cỡ chữ in
            int tang = m.Nut[kq.DauChuDao].Tang; uv = new double[m.Nut.Count][];
            foreach (NutMang n in m.Nut) if (n.Tang == tang) uv[n.Id] = Q(n.X, n.Y);
            foreach (DoanMang d in m.Doan)
            {
                if (d.Khoa == MangOng.KHOA_NGUON_AO || uv[d.Tu] == null || uv[d.Toi] == null) continue;
                List<double[]> p = new List<double[]>(); p.Add(uv[d.Tu]); if (d.Duong != null) p.AddRange(d.Duong.ConvertAll(x => Q(x[0], x[1]))); p.Add(uv[d.Toi]);
                for (int i = 1; i < p.Count; i++) can.Add(new double[] { p[i - 1][0], p[i - 1][1], p[i][0], p[i][1], 1 });
            }
            double r = Math.Min(3 * c, 0.6 * CachDauNgoai());
            foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun && uv[n.Id] != null) can.Add(new double[] { uv[n.Id][0] - 0.5 * c, uv[n.Id][1], uv[n.Id][0] + 0.5 * c, uv[n.Id][1], 3 });
            tranh = May(r);
            TenNut();
            ChuDan(tranh, ChuKhuVuc());
            ChuDan(uv[kq.DauChuDao], new string[] { "ĐẦU PHUN CHỦ ĐẠO" });
        }

        // khoảng từ bao lồi các đầu hoạt động tới đầu phun ngoài bao gần nhất: mây nới quá khoảng đó thì ôm nhầm đầu không tính
        double CachDauNgoai()
        {
            List<double[]> ds = new List<double[]>(); foreach (int i in kq.DauHoatDong) if (uv[i] != null) ds.Add(uv[i]);
            List<double[]> bao = ds.Count > 2 ? BaoLoi(ds) : ds; if (bao.Count == 0) bao = ds;
            double gan = double.MaxValue;
            foreach (NutMang n in m.Nut)
            {
                if (n.Loai != LoaiNut.DauPhun || uv[n.Id] == null || kq.DauHoatDong.Contains(n.Id) || Trong(bao, uv[n.Id][0], uv[n.Id][1])) continue;
                double nx = uv[n.Id][0], ny = uv[n.Id][1];
                for (int i = 0; i < bao.Count; i++)
                {
                    double[] a = bao[i], b = bao[(i + 1) % bao.Count]; double dx = b[0] - a[0], dy = b[1] - a[1], l2 = dx * dx + dy * dy, t = l2 < 1e-12 ? 0 : Math.Max(0, Math.Min(1, ((nx - a[0]) * dx + (ny - a[1]) * dy) / l2));
                    gan = Math.Min(gan, Dai(uv[n.Id], D(a[0] + t * dx, a[1] + t * dy)));
                }
            }
            return gan;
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
