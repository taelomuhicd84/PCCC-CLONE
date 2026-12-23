// Thu10_VungThat.cs — vùng tính và bộ giải trên các kiểu bố trí gặp ở bản vẽ thật (dựng tổng hợp, mạng dựng thẳng, không qua DungDoThi).
using System;
using System.Collections.Generic;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class Thu10_VungThat
{
    public static void Chay(ThuKiem k) { BuocNhanh(k); }

    // mạng dựng thẳng: toạ độ xoay goc quanh gốc
    class M
    {
        public MangOng m = new MangOng(); double c, s;
        public M(double goc = 0) { c = Math.Cos(goc); s = Math.Sin(goc); Tang(0); }
        public void Tang(double san) { TangQuet t = new TangQuet(); t.Chi = m.Tang.Count; t.Ten = "Tầng " + (t.Chi + 1); t.CaoSan = san; m.Tang.Add(t); }
        public int Nut(double x, double y, double z = 0, LoaiNut loai = LoaiNut.Thuong)
        {
            NutMang n = new NutMang(); n.Id = m.Nut.Count; n.Tang = m.Tang.Count - 1; n.X = x * c - y * s; n.Y = x * s + y * c; n.Z = z; n.Loai = loai;
            if (loai != LoaiNut.Thuong) { n.ZDau = z; n.Handle = "N" + n.Id; }
            m.Nut.Add(n); return n.Id;
        }
        public DoanMang Ong(int a, int b, int dn)
        {
            DoanMang d = new DoanMang(); d.Id = m.Doan.Count; d.Tu = a; d.Toi = b; d.Dn = dn; d.Khoa = "D" + d.Id + "#0"; NutMang p = m.Nut[a], q = m.Nut[b];
            d.L = Math.Sqrt((p.X - q.X) * (p.X - q.X) + (p.Y - q.Y) * (p.Y - q.Y) + (p.Z - q.Z) * (p.Z - q.Z));
            m.Doan.Add(d); m.Nut[a].Ke.Add(d.Id); m.Nut[b].Ke.Add(d.Id); return d;
        }
        // nhánh từ nút a: đầu phun tại a + dau[i] theo phương (ux, uy) trong hệ chưa xoay
        public int Nhanh(int a, double x, double y, double ux, double uy, double[] dau, int dn = 25, double z = 0)
        {
            foreach (double t in dau) { int b = Nut(x + ux * t, y + uy * t, z, LoaiNut.DauPhun); Ong(a, b, dn); a = b; }
            return a;
        }
        // ống chính dọc y (doc) hoặc dọc x tại các mốc ys, trả nút từng mốc
        public List<int> Chinh(double x, double[] ys, int dn = 80, bool doc = true)
        {
            List<int> kq = new List<int>();
            foreach (double y in ys) { kq.Add(doc ? Nut(x, y) : Nut(y, x)); if (kq.Count > 1) Ong(kq[kq.Count - 2], kq[kq.Count - 1], dn); }
            return kq;
        }
        public List<int> Dau() { List<int> kq = new List<int>(); foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun) kq.Add(n.Id); return kq; }
    }

    static readonly double[] D4 = { 1.5, 4.5, 7.5, 10.5 };

    // a_d = bước giữa hai nhánh NẰM CẠNH NHAU; chiếu chung mọi nhánh thì ra nhỏ hơn thật ⇒ Ω, q1, PB thấp: không an toàn
    static void BuocNhanh(ThuKiem k)
    {
        foreach (double goc in new double[] { 0, 0.5236, 1.5708, 2.9 })
        {
            string g = " (xoay " + goc + ")"; List<int> c; M b;
            b = new M(goc); c = b.Chinh(0, new double[] { 0, 1.5, 3, 4.5, 6, 7.5, 9 });
            for (int i = 0; i < c.Count; i++) b.Nhanh(c[i], 0, 1.5 * i, 1, 0, i % 2 == 0 ? D4 : new double[] { 2 });
            k.So("a_d: nhánh cụt 1 đầu xen giữa hai nhánh" + g, VungTinh.BuocDau(b.m, b.Dau())[1], 3, 1e-9);

            b = new M(goc); c = b.Chinh(0, new double[] { 0, 1.2, 3, 4.2, 6, 7.2, 9, 10.2 });
            for (int i = 0; i < c.Count; i++) b.Nhanh(c[i], 0, 3 * (i / 2) + (i % 2 == 0 ? 0 : 1.2), i % 2 == 0 ? 1 : -1, 0, D4);
            k.So("a_d: nhánh hai phía ống chính đặt lệch 1,2 m" + g, VungTinh.BuocDau(b.m, b.Dau())[1], 3, 1e-9);

            b = new M(goc); c = b.Chinh(0, new double[] { 0, 3.5, 7 });
            for (int i = 0; i < 3; i++) { int e = b.Nhanh(c[i], 0, 3.5 * i, 1, 0, D4); int r = b.Nut(16, 3.5 * i + 1); b.Ong(e, r, 25); b.Nhanh(r, 16, 3.5 * i + 1, 1, 0, D4); }
            k.So("a_d: hai dãy nhánh nối tiếp dọc trục, lệch 1 m" + g, VungTinh.BuocDau(b.m, b.Dau())[1], 3.5, 1e-9);

            b = new M(goc); c = b.Chinh(0, new double[] { 0, 3.2, 6.4, 9.6 });
            for (int i = 0; i < 4; i++) b.Nhanh(c[i], 0, 3.2 * i, 1, 0, D4);
            List<int> c2 = b.Chinh(-1, new double[] { -2, -5.2, -8.4, -11.6 }, 80, false); b.Ong(c[0], c2[0], 80);
            for (int i = 0; i < 4; i++) b.Nhanh(c2[i], -2 - 3.2 * i, -1, 0, -1, i % 2 == 0 ? new double[] { 1.5, 4.5 } : new double[] { 1.5, 4.5, 7.5 });
            k.So("a_d: hai cụm nhánh khác phương" + g, VungTinh.BuocDau(b.m, b.Dau())[1], 3.2, 1e-9);

            b = new M(goc); c = b.Chinh(0, new double[] { 0, 3, 12, 15, 24, 27 });
            for (int i = 0; i < 6; i++) b.Nhanh(c[i], 0, new double[] { 0, 3, 12, 15, 24, 27 }[i], 1, 0, D4);
            k.So("a_d: phòng hai nhánh, phòng cách phòng 9 m" + g, VungTinh.BuocDau(b.m, b.Dau())[1], 3, 1e-9);

            b = new M(goc); c = new List<int>(); int tr = b.Nut(0, -2);
            for (int i = 0; i < 4; i++) { int h = b.Nut(0, 3.4 * i, 0, LoaiNut.DauPhun); b.Ong(tr, h, 80); tr = h; b.Nhanh(h, 0, 3.4 * i, 1, 0, new double[] { 3, 6, 9 }); }
            k.So("a_d: ống chính cũng mang đầu phun" + g, VungTinh.BuocDau(b.m, b.Dau())[1], 3.4, 1e-9);

            string cb; b = new M(goc); c = b.Chinh(0, new double[] { 0, 9 }); b.Nhanh(c[0], 0, 0, 1, 0, D4); b.Nhanh(c[1], 0, 9, 1, 0, D4);
            k.Dung("a_d: chỉ còn hai phòng một nhánh cách 9 m ⇒ tạm 3 m, có cảnh báo" + g, VungTinh.BuocDau(b.m, b.Dau(), out cb)[1] == 3 && cb.Contains("a_d"), cb);

            b = new M(goc); c = b.Chinh(0, new double[] { 0, 3.3, 6.6 });
            for (int i = 0; i < 3; i++) b.Nhanh(c[i], 0, 3.3 * i, 1, 0, new double[] { 2 });
            double[] bd = VungTinh.BuocDau(b.m, b.Dau(), out cb);
            k.So("a_d: toàn nhánh 1 đầu thì đo giữa các nhánh 1 đầu" + g, bd[1], 3.3, 1e-9); k.Chua("a_n không đo được: có cảnh báo" + g, cb, "a_n");
        }
    }
}
