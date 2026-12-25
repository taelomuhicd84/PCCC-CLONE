// Phép tính 17 — nối kết quả độ rọi với nền mô phỏng: bản đồ màu từng mặt bằng (vẽ lên bản vẽ, ảnh trong thuyết minh). File THUẦN. C# 5.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using TKPCCC.TinhToan.MoPhong;

namespace TKPCCC.TinhToan.DoRoi
{
    public static class BanDoDr
    {
        const int ANH_MAX = 6; // shortcut: SoTinh chỉ giữ một ảnh nên các mặt bằng xếp chồng vào một PNG, quá 6 thì bỏ bớt (tốn RAM); SoTinh nhận nhiều ảnh thì gỡ
        class Muc { public PhongDr P; public MatBangMp Mb; public PhongMp Q; }
        static readonly List<Muc> ds = new List<Muc>();

        public static void Xoa() { ds.Clear(); }

        /// Lệnh quét gọi cho từng phòng: phòng của phiên ứng với mặt bằng, phòng nào của nền mô phỏng.
        public static void Nap(PhongDr p, MatBangMp mb, PhongMp q) { ds.Add(new Muc { P = p, Mb = mb, Q = q }); }

        /// Mỗi mặt bằng có phòng phải xét một bản đồ, theo thứ tự quét. Chưa tính được, hoặc phòng không từ lần quét này ⇒ danh sách rỗng.
        public static List<BanDoMp> Tao(KqDoRoi kq)
        {
            List<BanDoMp> ra = new List<BanDoMp>();
            if (kq.So == null) return ra;
            foreach (IGrouping<MatBangMp, Muc> g in ds.Where(m => kq.Phong.Exists(r => r.P == m.P)).GroupBy(m => m.Mb))
            {
                double dat = g.Max(m => PhienDoRoi.NguongMau(m.P)), thap = g.Min(m => PhienDoRoi.NguongMau(m.P));
                BanDoMp bd = new BanDoMp { Ten = "ĐỘ RỌI ĐÈN SỰ CỐ" + (g.Key.Ten == "" ? "" : ", TẦNG " + g.Key.Ten), Mb = g.Key, Thang = new ThangMau(PhienDoRoi.NGUONG_MAU, thap, "lux") };
                int them = 0;
                foreach (Muc m in g)
                {
                    KqPhongDr r = kq.Phong.Find(x => x.P == m.P);
                    KqPhongMp k = new KqPhongMp { Luoi = new LuoiDiem(m.Q, PhienDoRoi.BuocLuoi(), g.Key.Vach), Nhan = r.P.Ten + "\n" + SoTinh.ChuMuc(r.Muc) };
                    k.Gia = k.Luoi.Tinh(PhienDoRoi.HamDoRoi(m.P));
                    bd.Kq.Add(k);
                    foreach (TbDr d in m.P.Den.Where(d => d.TrongPhong)) bd.Tb.Add(new TbMp { Ten = "Đèn sự cố trên bản vẽ", X = d.X, Y = d.Y, Mau = Color.FromArgb(20, 60, 170) });
                    foreach (double[] d in m.P.DeXuat) { bd.Tb.Add(new TbMp { Ten = "Đèn đề xuất thêm", X = d[0], Y = d[1], Kieu = 1, Mau = Color.FromArgb(170, 0, 150) }); them++; }
                    foreach (TbDr d in m.P.BienBao.Where(d => d.TrongPhong)) bd.Tb.Add(new TbMp { Ten = "Biển exit, chỉ hướng", X = d.X, Y = d.Y, Kieu = 2, Mau = Color.FromArgb(0, 120, 60) });
                    double[] xau = r.XauNhat();
                    if (xau != null) bd.Tb.Add(new TbMp { Ten = "Điểm tối nhất của phòng, lux", Nhan = SoVn.VietGon(r.Xet.Min, 2), X = xau[0], Y = xau[1], Kieu = 3, Mau = Color.DarkRed });
                }
                bd.GhiChu.Add("Độ rọi trên sàn, chỉ ánh sáng chiếu thẳng từ đèn. Màu đỏ tới cam: dưới " + SoVn.VietGon(thap, 2) + " lux.");
                bd.GhiChu.Add("Điểm tối nhất không xét chỗ sát mép: ngoài dải giữa hành lang, trong 0,5 m quanh khoảng trống.");
                if (dat > thap) bd.GhiChu.Add("Chỗ đặt phương tiện PCCC phải từ " + SoVn.VietGon(dat, 2) + " lux.");
                if (them > 0) bd.GhiChu.Add("Đã kể " + them + " đèn đề xuất.");
                ra.Add(bd);
            }
            return ra;
        }

        /// Ảnh bản đồ cho thuyết minh: gọi trước PhienDoRoi.GhiThuyetMinh.
        public static void GanAnh(KqDoRoi kq)
        {
            List<BanDoMp> bd = Tao(kq);
            if (bd.Count == 0) return;
            kq.So.TenAnh = "BẢN ĐỒ ĐỘ RỌI";
            kq.So.ChuThichAnh = "Bản đồ độ rọi trên sàn, lux. Dấu X: điểm tối nhất của từng phòng, số cạnh dấu là độ rọi tại đó." + (bd.Count > ANH_MAX ? " Hình chỉ in " + ANH_MAX + " mặt bằng đầu trong " + bd.Count + "; các mặt bằng còn lại vẽ bằng lệnh PCCC_TT_DOROI_VE." : "");
            kq.So.AnhPng = Chong(bd.Take(ANH_MAX).Select(b => AnhMoPhong.Png(b)).ToList());
        }

        /// Các ảnh cùng bề rộng xếp từ trên xuống thành một ảnh.
        static byte[] Chong(List<byte[]> anh)
        {
            if (anh.Count == 1) return anh[0];
            List<Image> a = anh.ConvertAll(b => Image.FromStream(new MemoryStream(b)));
            try
            {
                using (Bitmap t = new Bitmap(a.Max(x => x.Width), a.Sum(x => x.Height), PixelFormat.Format24bppRgb)) using (Graphics g = Graphics.FromImage(t)) using (MemoryStream ms = new MemoryStream())
                {
                    int y = 0;
                    g.Clear(Color.White);
                    foreach (Image x in a) { g.DrawImage(x, 0, y, x.Width, x.Height); y += x.Height; }
                    t.Save(ms, ImageFormat.Png); return ms.ToArray();
                }
            }
            finally { foreach (Image x in a) x.Dispose(); }
        }
    }
}
