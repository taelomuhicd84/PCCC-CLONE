// Phép tính 18 — bản đồ mức âm của từng mặt bằng, từng hệ: một dữ liệu cho hình trên bản vẽ (TT_MpVe), ảnh trên trang và ảnh trong thuyết minh. File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC.TinhToan.AmThanh
{
    public static class BanDoAt
    {
        static readonly List<MatBangMp> mbs = new List<MatBangMp>();        // cùng thứ tự mặt bằng, phòng với PhienAmThanh.Mb

        /// Lệnh quét gọi ngay sau PhienAmThanh.DatQuet.
        public static void Nap(List<MatBangMp> ds) { mbs.Clear(); mbs.AddRange(ds); }

        /// Lưới điểm đo của một phòng, dùng chung cho phép kiểm (DiemDo) và bản đồ: ô 0,25 m; phòng trên 250 m² thì nới ra cho còn khoảng 4 000 điểm.
        /// Vùng vẽ theo tim tường thì có điểm nằm trong bề dày cửa sổ, vách kính: không phải chỗ người đứng, bỏ.
        public static LuoiDiem Luoi(PhongMp p, CoVach vach)
        {
            LuoiDiem l = new LuoiDiem(p, Math.Max(BUOC, Math.Sqrt(p.A() / 4000)), vach);
            for (int k = 0; k < l.Trong.Length; k++) if (l.Trong[k] && vach != null && vach.TrongTuong(l.X(k), l.Y(k), LoaiVach.Kinh)) { l.Trong[k] = false; l.Cach[k] = 0; }
            return l;
        }
        const double BUOC = 0.25;                                           // m

        /// Điểm đo đem kiểm: tâm ô lưới; lưới đã nới thì thêm một hàng dọc ranh như lưới 0,25 m, vì góc và mép tường là chỗ âm yếu nhất.
        public static List<double[]> DiemDo(PhongMp p, CoVach vach)
        {
            LuoiDiem l = Luoi(p, vach); List<double[]> d = Enumerable.Range(0, l.Trong.Length).Where(k => l.Trong[k]).Select(k => new double[] { l.X(k), l.Y(k) }).ToList();
            if (l.Buoc <= BUOC + 1e-9) return d;
            foreach (List<double[]> v in new List<List<double[]>>(p.Lo) { p.Bien })
                for (int i = 0, j = v.Count - 1; i < v.Count; j = i++)
                {
                    double dx = v[i][0] - v[j][0], dy = v[i][1] - v[j][1], dai = Math.Sqrt(dx * dx + dy * dy); int n = (int)Math.Ceiling(dai / BUOC);
                    for (int k = 0; k < n; k++)
                        foreach (int s in new int[] { 1, -1 })
                        {
                            double x = v[j][0] + dx * (k + 0.5) / n - s * dy / dai * BUOC / 2, y = v[j][1] + dy * (k + 0.5) / n + s * dx / dai * BUOC / 2;
                            if (p.Trong(x, y) && (vach == null || !vach.TrongTuong(x, y, LoaiVach.Tuong | LoaiVach.Kinh))) { d.Add(new double[] { x, y }); break; }
                        }
                }
            return d;
        }

        /// Mỗi mặt bằng có phòng được kiểm của hệ he một bản đồ. Số liệu còn thiếu ⇒ danh sách rỗng.
        public static List<BanDoMp> Tao(KqAmThanh kq, HeAm he)
        {
            List<BanDoMp> ra = new List<BanDoMp>();
            if (kq.Loi.Count > 0 || mbs.Count != PhienAmThanh.Mb.Count) return ra;
            for (int i = 0; i < mbs.Count; i++) { BanDoMp b = MotMatBang(kq, he, i); if (b != null) ra.Add(b); }
            return ra;
        }

        static BanDoMp MotMatBang(KqAmThanh kq, HeAm he, int i)
        {
            MatBangMp mb = mbs[i]; List<KqPhongAm> ph = kq.Phong.FindAll(k => k.Mb == i && k.He == he && !double.IsNaN(k.Min));
            if (ph.Count == 0) return null;
            // Các phòng cần cùng một mức: tô theo dBA. Khác nhau: tô theo mức DƯ (tín hiệu trừ mức phải có), để đỏ luôn là thiếu.
            double can = TinhAmThanh.Len(ph[0].Can); bool chung = ph.TrueForAll(k => TinhAmThanh.Len(k.Can) == can && k.TranTh == ph[0].TranTh);
            double goc = chung ? can : 0, tran = chung ? ph[0].TranTh : double.NaN; bool coTran = TinhAmThanh.Xuong(tran) > can;
            List<double> ng = new List<double> { goc - 10, goc - 5, goc, goc + 5, goc + 10, goc + 20 };
            if (coTran) { ng.RemoveAll(x => x >= TinhAmThanh.Xuong(tran)); ng.Add(TinhAmThanh.Xuong(tran)); }
            BanDoMp b = new BanDoMp { Mb = mb, Thang = new ThangMau(ng.ToArray(), goc, chung ? "dBA" : "dBA so với mức cần", coTran ? TinhAmThanh.Xuong(tran) : double.NaN) };
            b.Ten = (he == HeAm.Coi ? "MỨC ÂM CÒI, CHUÔNG BÁO CHÁY" : "MỨC ÂM LOA THÔNG BÁO") + (mb.Ten == "" ? "" : ", " + mb.Ten);

            int ngu = 0;
            foreach (KqPhongAm k in ph)
            {
                Func<double, double, double> f = PhienAmThanh.Truong(he, i, k.P); double tru = chung ? 0 : TinhAmThanh.Len(k.Can);
                if (f == null) return null;
                KqPhongMp q = new KqPhongMp { Luoi = Luoi(mb.Phong[k.P], mb.Vach) };
                q.Gia = q.Luoi.Tinh((x, y) => f(x, y) - tru);
                bool im = q.Gia.All(v => !(v > double.NegativeInfinity));   // cả phòng không nghe thấy: không có chỗ nào là chỗ yếu nhất
                // Hành lang hẹp: nhãn một dòng mới nằm gọn trong lòng, nhiều dòng thì tràn ra ngoài khung ảnh
                string noi = q.Luoi.Cach.Where((c, n) => q.Luoi.Trong[n]).DefaultIfEmpty(0).Max() < 0.9 ? ", " : "\n";
                q.Nhan = PhienAmThanh.Mb[i].Phong[k.P].Nhan + noi + (chung ? "" : "cần " + V(TinhAmThanh.Len(k.Can)) + ", ") + (im ? "không nghe thấy" : double.IsNegativeInfinity(k.Min) ? "có chỗ không nghe" : "nhỏ nhất " + V(k.Min)) + noi + SoTinh.ChuMuc(k.Muc);
                b.Kq.Add(q); if (k.Ngu) ngu++;
                double xm = k.XMin, ym = k.YMin, xa = -1;                   // nhiều chỗ cùng không nghe: đánh dấu chỗ thoáng nhất, nhãn không lòi ra mép
                if (double.IsNegativeInfinity(k.Min)) for (int n = 0; n < q.Gia.Length; n++) if (q.Luoi.Trong[n] && double.IsNegativeInfinity(q.Gia[n]) && q.Luoi.Cach[n] > xa) { xa = q.Luoi.Cach[n]; xm = q.Luoi.X(n); ym = q.Luoi.Y(n); }
                if (!im)
                    b.Tb.Add(new TbMp { Ten = "Chỗ âm nhỏ nhất của phòng (dBA)", Nhan = V(k.Min), X = xm, Y = ym, Kieu = 3, Mau = Color.DarkRed });
            }
            foreach (NguonAm g in PhienAmThanh.Mb[i].Nguon.Where(x => x.He == he).OrderBy(x => x.DeXuat))
            {
                KqLoaAm l = kq.Loa.Find(x => x.G == g);
                b.Tb.Add(new TbMp { Ma = g.Ma, Ten = PhienAmThanh.DamBaoLoai(g.Ma).Ten + (g.DeXuat ? ", đề xuất thêm" : ""), Nhan = g.Nhan + (l == null ? "" : " · " + V(l.Pw) + " W"),
                    X = g.X, Y = g.Y, Xt = g.X, Yt = g.Y, Phong = g.Phong, Kieu = g.DeXuat ? 2 : he == HeAm.Loa ? 1 : 0, Mau = g.DeXuat ? Color.FromArgb(200, 0, 160) : Color.FromArgb(20, 40, 160) });
            }
            b.GhiChu.Add(chung ? "Mức tín hiệu phải có ở mọi điểm: " + V(can) + " dBA. Vàng, xanh: đủ. Đỏ, cam: thiếu." + (coTran ? " Tím: quá mức cho phép." : "")
                : "Mỗi phòng có ồn nền riêng nên mức cần khác nhau: màu là tín hiệu trừ mức cần của phòng đó. Từ 0 trở lên là đủ.");
            b.GhiChu.Add("Tín hiệu tới thẳng từ thiết bị, chưa cộng ồn nền, không kể phản xạ; mọi cửa coi như đóng" + (ngu > 0 ? "; phòng ngủ đo ngang người nằm." : "."));
            return b;
        }
        static string V(double x) { return double.IsNegativeInfinity(x) ? "không nghe" : SoVn.VietGon(x, 1); }

        /// Ghép mọi bản đồ của hai hệ thành ảnh của thuyết minh, trên xuống dưới. Gọi trước PhienAmThanh.GhiThuyetMinh.
        public static void GanAnh(KqAmThanh kq)
        {
            if (kq.So == null) return;
            List<BanDoMp> ds = new HeAm[] { HeAm.Coi, HeAm.Loa }.SelectMany(h => Tao(kq, h)).ToList();
            if (ds.Count == 0) return;
            kq.So.AnhPng = Ghep(ds); kq.So.TenAnh = "BẢN ĐỒ MỨC ÂM";
            kq.So.ChuThichAnh = "Bản đồ mức âm theo từng mặt bằng, từng hệ. Dấu X là chỗ âm nhỏ nhất của phòng, đúng số đem so trong bảng kết quả.";
        }

        static byte[] Ghep(List<BanDoMp> ds)
        {
            int rong = ds.Count <= 4 ? 1600 : 1100;                         // nhiều tầng: ảnh nhỏ lại cho file thuyết minh không quá nặng
            List<byte[]> png = ds.ConvertAll(b => AnhMoPhong.Png(b, rong));
            if (png.Count == 1) return png[0];
            List<Size> co = png.ConvertAll(p => { using (MemoryStream m = new MemoryStream(p)) using (Image a = Image.FromStream(m)) return a.Size; });
            using (Bitmap bmp = new Bitmap(rong, co.Sum(c => c.Height), PixelFormat.Format24bppRgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                    for (int i = 0, y = 0; i < png.Count; y += co[i++].Height)
                        using (MemoryStream m = new MemoryStream(png[i])) using (Image a = Image.FromStream(m)) g.DrawImage(a, 0, y, co[i].Width, co[i].Height);
                using (MemoryStream ms = new MemoryStream()) { bmp.Save(ms, ImageFormat.Png); return ms.ToArray(); }
            }
        }
    }
}
