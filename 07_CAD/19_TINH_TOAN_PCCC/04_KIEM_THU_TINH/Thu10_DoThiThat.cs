// Thu10_DoThiThat.cs — DungDoThi trên các kiểu vẽ gặp ở bản vẽ thật (bản vẽ tổng hợp): chữ DN song song / khác layer / lan theo chữ ký nét,
// ống vẽ hở ở đầu phun, van, ống đứng, ghép nhóm trục đứng lệch chung, hai tờ của một tầng, hai trục cấp, mạng chỉ có họng, mạng vòng kín.
using System;
using System.Collections.Generic;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class Thu10_DoThiThat
{
    public static void Chay(ThuKiem k)
    {
        ChuDn(k); LanDn(k); LayerVaChu(k); NoiHo(k); OngVuot(k); TrucDung(k); HaiTo(k); Nguon(k); NguonChu(k); TangRoi(k);
    }

    class B
    {
        public DuLieuQuet dq = new DuLieuQuet(); int dem;
        public B(params double[] caoSan) { if (caoSan.Length == 0) caoSan = new double[] { 0 }; foreach (double z in caoSan) Tang(z); }
        void Tang(double z) { TangQuet t = new TangQuet(); t.Chi = dq.Tang.Count; t.Ten = "Tầng " + (t.Chi + 1); t.CaoSan = z; t.CaoOng = 2.5; dq.Tang.Add(t); }
        public DoanTho Ong(int tang, double x1, double y1, double x2, double y2, int dnLayer, string ky)
        {
            DoanTho d = new DoanTho(); d.Khoa = "H" + (++dem) + "#0"; d.Tang = tang; d.X1 = x1; d.Y1 = y1; d.X2 = x2; d.Y2 = y2;
            d.Dn = dnLayer; d.NguonDn = dnLayer > 0 ? "layer" : ""; d.Ky = ky; d.Layer = ky; dq.Doan.Add(d); return d;
        }
        public DoanTho Ong(double x1, double y1, double x2, double y2, int dnLayer) { return Ong(0, x1, y1, x2, y2, dnLayer, "ong" + dnLayer + "|1|0"); }
        public void Chu(int tang, double x, double y, double goc, int dn) { ChuTho c = new ChuTho(); c.Loai = "dn"; c.Tang = tang; c.X = x; c.Y = y; c.Goc = goc; c.Chu = "DN" + dn; dq.Chu.Add(c); }
        public void Chu(double x, double y, double goc, int dn) { Chu(0, x, y, goc, dn); }
        public void Dau(int tang, double x, double y) { DauTho d = new DauTho(); d.Handle = "D" + (++dem); d.Tang = tang; d.X = x; d.Y = y; dq.Dau.Add(d); }
        public void Dau(double x, double y) { Dau(0, x, y); }
        public void Tu(int tang, double x, double y) { HongTho h = new HongTho(); h.Handle = "T" + (++dem); h.Tang = tang; h.X = x; h.Y = y; dq.Hong.Add(h); }
        public void Dung(int tang, double x, double y, double r) { OngDungTho o = new OngDungTho(); o.Handle = "O" + (++dem); o.Tang = tang; o.X = x; o.Y = y; o.R = r; dq.OngDung.Add(o); }
        public MangOng Mang() { return DungDoThi.Dung(dq, DauVaoMang.MacDinhQuet()); }
    }

    const double DOC = Math.PI / 2;
    static bool Co(MangOng m, string s) { return m.CanhBao.Exists(delegate(string c) { return c.Contains(s); }); }
    static string Cb(MangOng m) { return string.Join(" | ", m.CanhBao.ToArray()); }
    // DN đoạn chứa điểm (x, y); −1 = không có đoạn
    static int Dn(MangOng m, int tang, double x, double y)
    {
        foreach (DoanMang d in m.Doan)
        {
            NutMang a = m.Nut[d.Tu], b = m.Nut[d.Toi];
            if (d.OngDung || a.Tang != tang || b.Tang != tang) continue;
            double l = Kc(a.X, a.Y, b.X, b.Y);
            if (Math.Abs(Kc(a.X, a.Y, x, y) + Kc(b.X, b.Y, x, y) - l) < 1e-6) return d.Dn;
        }
        return -1;
    }
    static int Dn(MangOng m, double x, double y) { return Dn(m, 0, x, y); }
    static double Kc(double x1, double y1, double x2, double y2) { return Math.Sqrt((x1 - x2) * (x1 - x2) + (y1 - y2) * (y1 - y2)); }
    static int SoTp(MangOng m, LoaiNut loai)      // số nút loại đó nối tới nguồn (NutNguon, thiếu thì nguồn họng đầu tiên)
    {
        int g = m.NutNguon >= 0 ? m.NutNguon : m.NutNguonHong.Count > 0 ? m.NutNguonHong[0] : -1; if (g < 0) return 0;
        HashSet<int> da = new HashSet<int> { g }; Stack<int> st = new Stack<int>(); st.Push(g); int n = 0;
        while (st.Count > 0) { int u = st.Pop(); if (m.Nut[u].Loai == loai) n++; foreach (int s in m.Nut[u].Ke) { int v = m.Doan[s].Khac(u); if (da.Add(v)) st.Push(v); } }
        return n;
    }

    static void ChuDn(ThuKiem k)
    {
        // chữ đứng cách ống chính nằm ngang 0,25 m, cách nhánh đứng của nó 0,3 m ⇒ của nhánh
        B b = new B(); b.Ong(0, 0, 10, 0, 0); b.Ong(5, 0, 5, 6, 0); b.Chu(5.3, 0.25, DOC, 25); b.Chu(1, 0.3, 0, 80);
        MangOng m = b.Mang();
        k.Dung("DT chữ DN gán cho ống song song, không cho ống gần nhất", Dn(m, 5, 3) == 25 && Dn(m, 2, 0) == 80, Dn(m, 5, 3) + "/" + Dn(m, 2, 0));
        b = new B(); b.Ong(0, 0, 10, 0, 0); b.Chu(5, 0.9, 0, 50); m = b.Mang();
        k.Dung("DT chữ cách 0,9 m, một ống song song duy nhất ⇒ vẫn nhận", Dn(m, 5, 0) == 50, Dn(m, 5, 0).ToString());
        b.Ong(0, 1.8, 10, 1.8, 0); m = b.Mang();
        k.Dung("DT chữ cách 0,9 m giữa hai ống song song ⇒ không đoán", Dn(m, 5, 0) == 0 && Dn(m, 5, 1.8) == 0, Dn(m, 5, 0) + "/" + Dn(m, 5, 1.8));
        // chữ nằm ngang DN50 đặt cạnh nhánh đứng DN50, gần ống chính layer DN100 hơn: khớp cỡ nhánh ⇒ là chữ của nhánh
        b = new B(); b.Ong(0, 0, 10, 0, 100); b.Ong(5, 0, 5, 6, 50); b.Chu(5.5, 0.3, 0, 50); b.Chu(4.5, 0.3, 0, 50); m = b.Mang();
        k.Dung("DT chữ khớp cỡ layer ống kề ⇒ không đổi ống chính", Dn(m, 2, 0) == 100 && Dn(m, 7, 0) == 100, Dn(m, 2, 0) + "/" + Dn(m, 7, 0));
        // chữ DN40 của các nhánh đặt sát ống vòng DN125 (cách nhánh tới 1,2 m)
        b = new B(); b.Ong(0, 0, 30, 0, 125); b.Chu(3, 0.4, 0, 125); for (int i = 0; i < 4; i++) { b.Ong(6 + 6 * i, 1, 6 + 6 * i, 4, 40); b.Chu(4.9 + 6 * i, 0.2, double.NaN, 40); } m = b.Mang();
        k.Dung("DT chữ của nhánh đặt sát ống vòng ⇒ ống vòng giữ cỡ", Dn(m, 15, 0) == 125 && Dn(m, 6, 2) == 40, Dn(m, 15, 0) + "/" + Dn(m, 6, 2));
        // chữ DN32 nằm giữa ống chính chưa biết cỡ (0,3 m) và nhánh layer DN32 song song (0,4 m) ⇒ của nhánh
        b = new B(); b.Ong(0, 0, 20, 0, 0); b.Ong(2, 0.7, 8, 0.7, 32); b.Chu(5, 0.3, 0, 32); b.Chu(15, 0.3, 0, 125); m = b.Mang();
        k.Dung("DT chữ khớp cỡ layer thắng ống chưa biết cỡ", Dn(m, 5, 0) == 125 && Dn(m, 5, 0.7) == 32, Dn(m, 5, 0) + "/" + Dn(m, 5, 0.7));
        b = new B(); b.Ong(0, 0, 10, 0, 0); b.Dau(10, 0); b.Chu(5, 0.3, double.NaN, 40); m = b.Mang();
        k.Dung("DT chữ không biết hướng ⇒ ống gần nhất như cũ", Dn(m, 5, 0) == 40);
    }

    static void LanDn(ThuKiem k)
    {
        // một chữ DN80 trên ống chính 30 m có 3 nhánh và 1 đầu phun; ống nối tiếp layer DN50 không bị lan
        B b = new B(); b.Ong(0, 0, 0, 30, 0, 0, "chinh"); b.Chu(2, 0.3, 0, 80); b.Ong(0, 30, 0, 40, 0, 50, "nho"); b.Dau(25, 0);
        foreach (int x in new int[] { 5, 12, 20 }) { b.Ong(0, x, 0, x, 4, 25, "nhanh"); b.Dau(x, 4); }
        MangOng m = b.Mang();
        k.Dung("DT chữ lan qua nhánh rẽ và đầu phun, dừng khi đổi chữ ký nét", Dn(m, 28, 0) == 80 && Dn(m, 15, 0) == 80 && Dn(m, 35, 0) == 50, Dn(m, 15, 0) + "/" + Dn(m, 28, 0) + "/" + Dn(m, 35, 0));
        // rẽ DN100 lớn hơn chữ DN50 ⇒ dừng: bên kia chữ khác cỡ layer giữ nguyên
        b = new B(); b.Ong(0, 0, 0, 20, 0, 65, "a"); b.Chu(15, 0.3, 0, 50); DoanTho r = b.Ong(0, 10, 0, 10, 5, 100, "b"); r.NguonDn = "xdata"; m = b.Mang();
        k.Dung("DT lan dừng ở nút rẽ lớn hơn", Dn(m, 15, 0) == 50 && Dn(m, 5, 0) == 65, Dn(m, 15, 0) + "/" + Dn(m, 5, 0));
        // hai chữ trên một dãy: mỗi chữ lan phần gần nó
        b = new B(); b.Ong(0, 0, 0, 40, 0, 0, "a"); foreach (int x in new int[] { 10, 20, 30 }) b.Ong(0, x, 0, x, 4, 25, "n"); b.Chu(5, 0.3, 0, 50); b.Chu(35, 0.3, 0, 32); m = b.Mang();
        k.Dung("DT hai chữ trên một dãy ⇒ gặp nhau ở giữa", Dn(m, 15, 0) == 50 && Dn(m, 25, 0) == 32, Dn(m, 15, 0) + "/" + Dn(m, 25, 0));
        // ống rẽ không chữ, không layer: cỡ của đa số tuyệt đối cùng chữ ký; chữ ký hoà ⇒ vẫn thiếu DN
        b = new B(); b.Ong(0, 0, 0, 30, 0, 0, "0|1|50"); b.Chu(2, 0.3, 0, 100);
        for (int i = 0; i < 3; i++) { b.Ong(0, 5 + 5 * i, 0, 5 + 5 * i, 4, 0, "0|1|0"); if (i < 2) b.Chu(5.3 + 5 * i, 2, DOC, 50); }
        m = b.Mang();
        k.Dung("DT nhánh không chữ ⇒ cỡ đa số cùng chữ ký nét", Dn(m, 15, 2) == 50 && Co(m, "cùng kiểu nét"), Dn(m, 15, 2) + " " + Cb(m));
        b.dq.Chu[b.dq.Chu.Count - 1].Chu = "DN32"; m = b.Mang();
        k.Dung("DT không có đa số tuyệt đối ⇒ thiếu DN, không đoán", Dn(m, 15, 2) == 0, Dn(m, 15, 2).ToString());
        // ống chính một polyline hai cạnh DN100, giữa hai chỗ rẽ có chữ DN50 của nhánh đặt sát hơn ống chính
        b = new B(); b.Ong(0, 0, 0, 20, 0, 0, "v").Khoa = "P#0"; b.Ong(0, 20, 0, 20, 20, 0, "v").Khoa = "P#1"; foreach (int x in new int[] { 6, 12 }) { b.Ong(0, x, 0, x, 4, 25, "n"); b.Dau(x, 4); } b.Ong(0, 20, 4, 24, 4, 25, "n"); b.Dau(24, 4);
        b.Chu(3, 0.3, 0, 100); b.Chu(9, 0.3, 0, 50); b.Chu(20.3, 15, DOC, 100); m = b.Mang();
        k.Dung("DT chữ nhỏ kẹp giữa hai quãng lớn trên một polyline ⇒ bỏ chữ, báo có toạ độ", Dn(m, 3, 0) == 100 && Dn(m, 9, 0) == 100 && Dn(m, 16, 0) == 100 && Dn(m, 20, 2) == 100 && Co(m, "DN50 (9; 0,3)"), Dn(m, 9, 0) + "/" + Dn(m, 16, 0) + " " + Cb(m));
        b.dq.Chu[1].Chu = "DN80"; m = b.Mang();
        k.Dung("DT quãng giữa nhỏ hơn một cấp ⇒ theo chữ", Dn(m, 9, 0) == 80 && Dn(m, 3, 0) == 100, Dn(m, 9, 0).ToString());
        b.dq.Chu[1].Chu = "DN50"; b.dq.Chu[2].Chu = "DN32"; m = b.Mang();
        k.Dung("DT cỡ nhỏ dần theo dòng chảy ⇒ theo chữ", Dn(m, 9, 0) == 50 && Dn(m, 20, 15) == 32, Dn(m, 9, 0) + "/" + Dn(m, 20, 15));
        // quãng thiếu cỡ: cạnh cùng polyline (xa, có chữ) trước, ống khác cùng nét đâm thẳng vào (gần, có chữ) sau
        b = new B(); b.Ong(0, 0, 0, 20, 0, 0, "v").Khoa = "P#0"; b.Ong(0, 20, 0, 20, 20, 0, "v").Khoa = "P#1"; b.Ong(0, 20, 0, 24, 0, 0, "v"); foreach (int x in new int[] { 4, 8, 12, 16 }) { b.Ong(0, x, 0, x, 4, 25, "n"); b.Dau(x, 4); }
        b.Chu(20.3, 15, DOC, 100); b.Chu(22, 0.3, 0, 50); m = b.Mang();
        k.Dung("DT quãng thiếu cỡ lấy cỡ cạnh cùng polyline trước", Dn(m, 2, 0) == 100 && Dn(m, 18, 0) == 100 && Dn(m, 22, 0) == 50, Dn(m, 2, 0) + "/" + Dn(m, 18, 0) + "/" + Dn(m, 22, 0));
    }

    static void LayerVaChu(ThuKiem k)
    {
        B b = new B(); b.Ong(0, 0, 30, 0, 100); b.Chu(15, 0.35, 0, 80); MangOng m = b.Mang();
        k.Dung("DT layer DN100, chữ DN80 (kề cỡ) ⇒ theo chữ, cảnh báo cặp", Dn(m, 5, 0) == 80 && Co(m, "layer DN100 / chữ DN80: 1 đoạn"), Dn(m, 5, 0) + " " + Cb(m));
        b = new B(); b.Ong(0, 0, 30, 0, 125); b.Chu(15, 0.35, 0, 25); m = b.Mang();
        k.Dung("DT một chữ lẻ DN25 trên layer DN125 ⇒ giữ layer, cảnh báo", Dn(m, 5, 0) == 125 && Co(m, "giữ theo layer"), Dn(m, 5, 0) + " " + Cb(m));
        b.Chu(25, 0.35, 0, 32); m = b.Mang();
        k.Dung("DT hai chữ cùng nói layer sai ⇒ theo chữ", Dn(m, 15, 0) == 25 || Dn(m, 15, 0) == 32, Dn(m, 15, 0) + " " + Cb(m));
        b = new B(); b.Ong(0, 0, 30, 0, 125); b.Chu(3, 0.35, 0, 125); b.Chu(8, 0.35, 0, 125); b.Chu(15, 0.35, 0, 25); b.Chu(25, 0.35, 0, 25); m = b.Mang();
        k.Dung("DT chữ khác xa không nhiều hơn chữ hợp layer ⇒ giữ layer", Dn(m, 15, 0) == 125, Dn(m, 15, 0).ToString());
        b = new B(); DoanTho d = b.Ong(0, 0, 30, 0, 65); d.NguonDn = "nhap"; b.Chu(15, 0.35, 0, 50); m = b.Mang();
        k.Dung("DT DN sửa tay thắng chữ", Dn(m, 5, 0) == 65);
    }

    static void NoiHo(ThuKiem k)
    {
        // ống cắt ở mép hai bên ký hiệu đầu phun (±0,15 m)
        B b = new B(); b.Ong(0, 0, 4.85, 0, 25); b.Ong(5.15, 0, 10, 0, 25); b.Dau(5, 0); b.Dau(10, 0); MangOng m = b.Mang();
        k.Dung("DT ống cắt hai bên ký hiệu đầu ⇒ nối vào tâm", SoTp(m, LoaiNut.DauPhun) == 2 && m.DauLe.Count == 0 && Co(m, "kéo tới tâm"), SoTp(m, LoaiNut.DauPhun) + " " + Cb(m));
        b = new B(); b.Ong(0, 0, 4.85, 0, 25); b.Ong(5.15, 0, 10, 0, 25); b.Dau(10, 0); b.Dung(0, 5, 0, 0.12); b.dq.Nguon = new double[] { 0, 0, 0 }; m = b.Mang();
        k.Dung("DT ống cắt ở mép ký hiệu ống đứng (R) ⇒ nối vào tâm", SoTp(m, LoaiNut.DauPhun) == 1, Cb(m));
        // đứt 0,3 m tại van, hụt 0,15 m tới thân ống
        b = new B(); b.Ong(0, 0, 4, 0, 50); b.Ong(4.3, 0, 7.85, 0, 50); b.Ong(8, -5, 8, 5, 50); b.Dau(8, 5); b.dq.Nguon = new double[] { 0, 0, 0 }; m = b.Mang();
        k.Dung("DT đứt 0,3 m thẳng hàng + hụt 0,15 m tới thân ống ⇒ nối, báo 2 chỗ có toạ độ", SoTp(m, LoaiNut.DauPhun) == 1 && Co(m, "Tự nối 2 chỗ") && Co(m, "(7,85; 0)"), Cb(m));
        b = new B(); b.Ong(0, 0, 4, 0, 50); b.Ong(4.6, 0, 8, 0, 50); b.Ong(0, 3, 4, 3, 50); b.Ong(4.3, 3.1, 8, 3.1, 50); b.Ong(4.3, 6, 4.3, 9, 50); b.Ong(0, 6, 4, 6, 50); b.Dau(8, 0); m = b.Mang();
        k.Dung("DT đứt 0,6 m / lệch ngang 0,1 m / vuông góc không chạm ⇒ không tự nối", !Co(m, "Tự nối") && m.Doan.Count == 6, m.Doan.Count + " " + Cb(m));
        // chọn nhầm layer kiến trúc là ống: 40 000 nét rời, 80 000 đầu hở; hai nét đầu hàng đứt 0,3 m vẫn phải nối
        b = new B(); for (int i = 0; i < 40000; i++) { double x = 2 * (i % 200), y = 2 * (i / 200); b.Ong(x - (i == 1 ? 0.7 : 0), y, x + 1, y, 25); }
        System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); m = b.Mang(); w.Stop(); Console.WriteLine("DT 40000 net roi: " + w.ElapsedMilliseconds + " ms");
        k.Dung("DT 40 000 nét rời dựng ≤ 5 s, chỗ đứt vẫn nối", w.ElapsedMilliseconds < 5000 && Co(m, "Tự nối 1 chỗ") && m.Doan.Count == 40000, w.ElapsedMilliseconds + " ms " + m.Doan.Count + " " + Cb(m));
    }

    static void OngVuot(ThuKiem k)
    {
        // nhánh DN25 cấp từ ống chính x = 0, đi ngang trên hai ống cấp DN80 x = 1; 1,25 ⇒ chỉ nối ở đầu mút
        B b = new B(); b.Ong(0, -5, 0, 5, 80); b.Ong(1, -5, 1, 5, 80); b.Ong(1.25, -5, 1.25, 5, 80); b.Ong(0, 5, 1.25, 5, 80); DoanTho n = b.Ong(4, 0, 0, 0, 25); b.Dau(4, 0); b.dq.Nguon = new double[] { 1, -5, 0 };
        MangOng m = b.Mang();
        k.Dung("DT nhánh nhỏ đã cấp từ đầu mút vượt ống lớn ⇒ không nối tại chỗ cắt, một dòng báo", !m.Nut.Exists(delegate(NutMang p) { return p.Y == 0 && p.X > 0.5 && p.X < 2; }) && m.Nut.Exists(delegate(NutMang p) { return p.X == 0 && p.Y == 0 && p.Ke.Count == 3; })
            && SoTp(m, LoaiNut.DauPhun) == 1 && m.CanhBao.FindAll(delegate(string c) { return c.Contains("vượt qua ống lớn"); }).Count == 1 && Co(m, "(1; 0), (1,25; 0)"), Cb(m));
        n.X2 = -0.5; m = b.Mang();      // đầu mút không nằm trên ống lớn nào ⇒ nối mọi chỗ cắt như cũ
        k.Dung("DT nhánh cắt ngang, chưa có chỗ cấp ở đầu mút ⇒ vẫn nối", m.Nut.FindAll(delegate(NutMang p) { return p.Y == 0 && p.Ke.Count == 4; }).Count == 3 && !Co(m, "vượt qua"), Cb(m));
        n.X2 = 0; n.Dn = 65; m = b.Mang();
        k.Dung("DT hai ống lệch một cấp cỡ ⇒ vẫn nối tại chỗ cắt", m.Nut.FindAll(delegate(NutMang p) { return p.Y == 0 && p.Ke.Count == 4; }).Count == 2, Cb(m));
        // nhánh gấp khúc: cạnh kia của cùng nét chạm ống chính
        b = new B(); b.Ong(0, -5, 0, 5, 80); b.Ong(0, 3, 9, 3, 80); n = b.Ong(0, 0, 4, 0, 25); n.Khoa = "P#0"; n = b.Ong(4, 0, 4, 6, 25); n.Khoa = "P#1"; b.Dau(4, 6); b.dq.Nguon = new double[] { 0, -5, 0 }; m = b.Mang();
        k.Dung("DT nhánh gấp khúc đã cấp ở cạnh trước ⇒ không nối chỗ vượt", !m.Nut.Exists(delegate(NutMang p) { return p.X == 4 && p.Y == 3; }) && SoTp(m, LoaiNut.DauPhun) == 1, Cb(m));
        // nhánh DN25 vẽ đè lên một quãng ống chính DN100 (tờ họng chồng lên tờ sprinkler), nhánh vẽ trước hay sau đều vậy
        foreach (bool truoc in new bool[] { true, false })
        {
            b = new B(); if (!truoc) b.Ong(0, 0, 10, 0, 100); b.Ong(4, 0.02, 6, 0.02, 25); if (truoc) b.Ong(0, 0, 10, 0, 100); b.Ong(4, 0.02, 4, 3, 25); b.Ong(6, 0.02, 6, 3, 25); b.Dau(4, 3); b.Dau(6, 3); m = b.Mang();
            k.Dung("DT ống nhỏ vẽ đè ống lớn ⇒ giữ ống lớn" + (truoc ? "" : " (vẽ sau)"), m.Doan.Count == 5 && m.Doan.FindAll(delegate(DoanMang d) { return d.Dn == 100; }).Count == 3 && Co(m, "vẽ chồng"), Dn(m, 5, 0.02) + " " + Cb(m));
        }
    }

    static string So(double x) { return Math.Round(x, 2).ToString(System.Globalization.CultureInfo.InvariantCulture); }
    static List<string> CapDung(MangOng m)     // "x,y>x,y" của mọi đoạn đứng
    {
        List<string> ds = new List<string>();
        foreach (DoanMang d in m.Doan) if (d.OngDung) { NutMang a = m.Nut[d.Tu], b = m.Nut[d.Toi]; if (a.Tang > b.Tang) { NutMang t = a; a = b; b = t; } ds.Add(So(a.Y) + ">" + So(b.Y)); }
        ds.Sort(StringComparer.Ordinal); return ds;
    }

    static void TrucDung(ThuKiem k)
    {
        // phòng bơm: 2 trục lớn cách nhau 0,23 m + trục xả nhỏ; tầng trên lệch chung 0,39 m; hai trục khác của nhà không lệch
        B b = new B(0, 3); double[] y = { 0.38, 0.15, -0.07 };
        for (int t = 0; t < 2; t++)
        {
            for (int i = 0; i < 3; i++) { double yy = y[i] + 0.39 * t; b.Ong(t, 20, yy, 26, yy, i < 2 ? 125 : 32, "p" + i); b.Dung(t, 20, yy, i < 2 ? 0.09 : 0.055); }
            foreach (int x in new int[] { 0, 8, 16 }) { double yy = -6 + (x == 16 ? 0.07 * t : 0); b.Ong(t, x, -9, x, yy, 100, "c"); b.Dung(t, x, yy, 0.09); }
        }
        MangOng m = b.Mang(); string cap = string.Join(" ", CapDung(m).ToArray());
        k.Dung("DT nhóm trục lệch chung ⇒ ghép đúng từng trục", cap == string.Join(" ", new string[] { "-0.07>0.32", "-6>-5.93", "-6>-6", "-6>-6", "0.15>0.54", "0.38>0.77" }), cap);
        // trục lớn tầng dưới, tầng trên chỉ còn ống xả nhỏ sát đó ⇒ không ghép
        b = new B(0, 3); b.Ong(0, 0, 0, 5, 0, 125, "a"); b.Ong(1, 0, 0.1, 5, 0.1, 32, "b"); b.Dung(0, 5, 0, 0.09); b.Dung(1, 5, 0.1, 0.05); m = b.Mang();
        k.Dung("DT không ghép trục lớn với ống xả nhỏ", CapDung(m).Count == 0, string.Join(" ", CapDung(m).ToArray()));
        // ký hiệu trục xả không chạm ống nào, cạnh ống của trục khác 0,2 m ⇒ không bám nhầm
        b = new B(0, 3); for (int t = 0; t < 2; t++) { b.Ong(t, 0, 0, 5, 0, 100, "a"); b.Dung(t, 5, 0, 0.09); b.Dung(t, 5, 0.2, 0.05); } b.Ong(1, 5, 0.2, 9, 0.2, 32, "x"); m = b.Mang();
        k.Dung("DT ký hiệu không chạm ống ⇒ không bám ống của trục kề", string.Join(" ", CapDung(m).ToArray()) == "0.2>0.2 0>0", string.Join(" ", CapDung(m).ToArray()));
        // cùng một chữ tên cho hai trục (chữ ghi loại trục) ⇒ vẫn là hai trục
        b = new B(0, 3); for (int t = 0; t < 2; t++) foreach (int x in new int[] { 0, 8 }) { b.Ong(t, x, -9, x, -6, 80, "c"); b.Dung(t, x, -6, 0.09); b.dq.OngDung[b.dq.OngDung.Count - 1].Ten = "Trục cấp DN100"; }
        m = b.Mang(); bool dn = m.Doan.TrueForAll(delegate(DoanMang d) { return !d.OngDung || d.Dn == 100; });
        k.Dung("DT hai trục cùng tên ⇒ hai đoạn đứng, DN đọc từ tên, khoá riêng", CapDung(m).Count == 2 && dn && m.KyHieuDung.Count == 2, CapDung(m).Count + " " + dn + " " + m.KyHieuDung.Count);
        // chân ống theo layer DN80, đỉnh có chữ DN125 ⇒ trục theo chữ
        b = new B(0, 3); b.Ong(0, 0, 0, 5, 0, 80, "a"); b.Ong(1, 0, 0, 5, 0, 100, "b"); b.Chu(1, 2, 0.3, 0, 125); b.Dung(0, 5, 0, 0.09); b.Dung(1, 5, 0, 0.09); m = b.Mang();
        DoanMang dd = m.Doan.Find(delegate(DoanMang d) { return d.OngDung; });
        k.Dung("DT DN trục: ống nối có chữ thắng ống chỉ có layer", dd != null && dd.Dn == 125, dd == null ? "-" : dd.Dn.ToString());
    }

    static void HaiTo(ThuKiem k)
    {
        // tờ 1: vòng sprinkler; tờ 2 cùng cao độ: vẽ lại vòng lệch 0,3 m + nhánh tủ rẽ từ vòng + ống kéo dài thêm + nhánh cắt ngang ống nhánh sprinkler
        B b = new B(3, 3);
        b.Ong(0, 0, 0, 20, 0, 100, "v"); b.Ong(0, 20, 0, 20, 10, 100, "v"); b.Ong(0, 20, 10, 0, 10, 100, "v"); b.Ong(0, 0, 10, 0, 0, 100, "v"); b.Ong(0, -5, 0, 0, 0, 100, "v");
        b.Ong(0, 10, 0, 10, 6, 25, "n"); b.Dau(10, 3); b.Dau(10, 6);
        b.Ong(1, 0.3, 0.3, 20.3, 0.3, 100, "h"); b.Ong(1, 20.3, 0.3, 20.3, 10.3, 100, "h"); b.Ong(1, 20.3, 10.3, 0.3, 10.3, 100, "h"); b.Ong(1, 0.3, 10.3, 0.3, 0.3, 100, "h");
        b.Ong(1, 20.3, 5, 25, 5, 50, "t"); b.Tu(1, 25.2, 5); b.Ong(1, 20.3, 0.3, 28, 0.3, 100, "h"); b.Tu(1, 28, 0.6); b.Ong(1, 5, 0.3, 5, 4, 50, "t"); b.Ong(1, 5, 4, 15, 4, 50, "t"); b.Tu(1, 15, 4.2);
        MangOng m = b.Mang(); double l100 = 0; foreach (DoanMang d in m.Doan) if (d.Dn == 100) l100 += d.L;
        k.Dung("DT hai tờ một tầng ⇒ một mạng, 3 tủ + 2 đầu nối nguồn", SoTp(m, LoaiNut.Hong) == 3 && SoTp(m, LoaiNut.DauPhun) == 2 && m.NutNguonHong.Count == 0, SoTp(m, LoaiNut.Hong) + "/" + SoTp(m, LoaiNut.DauPhun) + " " + Cb(m));
        k.So("DT ống vẽ lại gộp về nét tờ có đầu phun (vòng 60 + cấp 5 + kéo dài 8)", l100, 65 + Math.Sqrt(64.09), 1e-6);
        k.Dung("DT ống hai tờ cắt ngang ⇒ không nối", !m.Nut.Exists(delegate(NutMang n) { return Kc(n.X, n.Y, 10, 4) < 1e-6; }));
        k.Dung("DT gộp tờ có cảnh báo", Co(m, "coi là một tầng"), Cb(m));
        k.Dung("DT gộp tờ không sửa dữ liệu quét", b.dq.Doan.Count == 14 && b.dq.Doan[13].Tang == 1 && b.dq.Hong[0].Tang == 1);
        // tờ 2 vẽ lại ống tờ 1 (lệch 0) và còn một ống riêng đi song song cách 0,33 m ⇒ ống riêng giữ nguyên
        B c = new B(0, 0); c.Ong(0, 0, 0, 20, 0, 80, "a"); c.Dau(20, 0); c.Ong(1, 0, 0, 20, 0, 80, "a"); c.Ong(1, 0, 0.33, 20, 0.33, 125, "b"); MangOng mc = c.Mang();
        k.Dung("DT ống riêng của tờ 2 chạy sát ống tờ 1 ⇒ không gộp", Dn(mc, 10, 0.33) == 125 && Dn(mc, 10, 0) == 80, Dn(mc, 10, 0.33) + " " + Cb(mc));
        // ống chính DN100 của tờ họng chạy sát nhánh DN25 tờ sprinkler: khác cỡ xa ⇒ không phải ống vẽ lại
        c = new B(0, 0); c.Ong(0, 0, 0, 5, 0, 80, "a"); c.Ong(0, 5, 0, 5, 4, 25, "n"); c.Dau(5, 4); c.Ong(1, 0, 0, 5, 0, 80, "a"); c.Ong(1, 5.02, 0, 5.02, 9, 100, "h"); c.Tu(1, 5, 9); mc = c.Mang();
        k.Dung("DT ống họng lớn đè nhánh nhỏ tờ kia ⇒ giữ ống lớn", SoTp(mc, LoaiNut.Hong) == 1 && SoTp(mc, LoaiNut.DauPhun) == 1 && !mc.Doan.Exists(delegate(DoanMang d) { return d.Dn == 25 && d.L > 0.1; }), Cb(mc));
        // vòng họng rẽ ra từ giữa ống chính của tờ họng, vẽ lại ống tờ sprinkler nhưng dài hơn 0,4 m ở phía chỗ rẽ ⇒ chỗ rẽ vẫn nối
        c = new B(0, 0); c.Ong(0, 0.4, 0, 9, 0, 80, "a"); c.Ong(0, 9, 0, 9, 4, 25, "n"); c.Dau(9, 4); c.Ong(1, 0, 0, 9, 0, 80, "a"); c.Ong(1, 0, -5, 0, 5, 80, "h"); c.Tu(1, 0, 5.5); mc = c.Mang();
        k.Dung("DT ống vẽ lại dài hơn ≤ 0,45 m mà rẽ từ ống khác ⇒ giữ mẩu nối", SoTp(mc, LoaiNut.Hong) == 1 && SoTp(mc, LoaiNut.DauPhun) == 1 && mc.NutNguonHong.Count == 0, SoTp(mc, LoaiNut.Hong) + "/" + SoTp(mc, LoaiNut.DauPhun) + " " + Cb(mc));
        b.dq.Tang[1].CaoSan = 6; m = b.Mang();
        k.Dung("DT khác cao sàn ⇒ hai tầng riêng", SoTp(m, LoaiNut.Hong) == 0 && !Co(m, "coi là một tầng"), Cb(m));
    }

    static B HaiTruc(double r)     // ống chính 20 m hai đầu hở, 3 nhánh; r > 0: hai đầu có ký hiệu ống đứng
    {
        B b = new B(); b.Ong(0, 0, 20, 0, 80); foreach (int x in new int[] { 5, 10, 15 }) { b.Ong(x, 0, x, 4, 25); b.Dau(x, 4); }
        if (r > 0) { b.Dung(0, 0.3, 0, r); b.Dung(0, 19.7, 0, r); b.Ong(0.2, -1, 0.2, 1, 25); b.Ong(19.8, -1, 19.8, 1, 25); foreach (double x in new double[] { 0.2, 19.8 }) { b.Dau(x, 1); b.Dau(x, -1); } }     // ống nhánh cắt ngang giữa đầu hở và chân trục
        return b;
    }

    static void Nguon(ThuKiem k)
    {
        MangOng m = HaiTruc(0.09).Mang(); DoanMang ao = m.Doan.Find(delegate(DoanMang d) { return d.Khoa == MangOng.KHOA_NGUON_AO; });
        k.Dung("DT hai đầu hở như nhau có ký hiệu ống đứng ⇒ hai trục cấp, nối bằng cạnh ảo", m.NutNguon >= 0 && ao != null && ao.Dn > 0 && ao.L <= 0.001 && ao.KtGhiDe >= 1e6
            && Math.Abs(m.Nut[ao.Tu].X - m.Nut[ao.Toi].X) == 20 && Co(m, "hai trục cấp"), Cb(m));
        m = HaiTruc(0).Mang();
        k.Dung("DT hai đầu hở không ký hiệu ⇒ vẫn một nguồn + cảnh báo chọn lại", !m.Doan.Exists(delegate(DoanMang d) { return d.Khoa == MangOng.KHOA_NGUON_AO; }) && Co(m, "như nhau"), Cb(m));
        B b = HaiTruc(0); b.dq.Nguon = new double[] { 0, 0, 0 }; b.dq.NguonThem.Add(new double[] { 20.1, 0, 0 }); b.dq.NguonThem.Add(new double[] { 50, 0, 0 }); m = b.Mang();
        ao = m.Doan.Find(delegate(DoanMang d) { return d.Khoa == MangOng.KHOA_NGUON_AO; });
        k.Dung("DT NguonThem ⇒ cạnh ảo từ NutNguon; điểm không chạm ống ⇒ báo", ao != null && ao.Khac(m.NutNguon) >= 0 && m.Nut[ao.Khac(m.NutNguon)].X == 20 && Co(m, "nguồn thêm"), Cb(m));
        // chỉ có họng: không chọn nguồn sprinkler, mạch họng nhận nguồn (kể cả nguồn bấm bằng nút Nguồn…)
        b = new B(); b.Ong(0, 0, 20, 0, 65); b.Tu(0, 20, 0.5); b.Tu(0, 10, 0.5); m = b.Mang();
        k.Dung("DT mạng chỉ có họng ⇒ nguồn ở mạch họng", m.NutNguon < 0 && m.NutNguonHong.Count == 1 && SoTp(m, LoaiNut.Hong) == 2, m.NutNguon + "/" + m.NutNguonHong.Count);
        b.dq.Nguon = new double[] { 5, 0, 0 }; m = b.Mang();
        k.Dung("DT mạng chỉ có họng, bấm Nguồn… ⇒ là nguồn mạch họng", m.NutNguon < 0 && m.NutNguonHong.Count == 1 && m.Nut[m.NutNguonHong[0]].X == 5, m.NutNguon + "/" + m.NutNguonHong.Count);
        // vòng kín, mọi đầu ống đều là đầu phun; có mẩu ống rời không đầu phun
        b = new B(); b.Ong(0, 0, 10, 0, 100); b.Ong(10, 0, 10, 10, 100); b.Ong(10, 10, 0, 10, 100); b.Ong(0, 10, 0, 0, 100); b.Ong(5, 0, 5, 4, 25); b.Dau(5, 4); b.Ong(30, 0, 35, 0, 150); m = b.Mang();
        k.Dung("DT mạng kín ⇒ không nguồn, báo mạng kín + nút Nguồn", m.NutNguon < 0 && Co(m, "mạng kín") && Co(m, "Nguồn nước…"), m.NutNguon + " " + Cb(m));
    }

    static void Cau(B b, string loai, int tang, double x, double y) { ChuTho c = new ChuTho(); c.Loai = loai; c.Tang = tang; c.X = x; c.Y = y; b.dq.Chu.Add(c); }
    static List<double> XNguon(MangOng m)     // x của nút nguồn và các nguồn thêm, tăng dần
    {
        List<double> r = new List<double>(); if (m.NutNguon < 0) return r; r.Add(Math.Round(m.Nut[m.NutNguon].X, 2));
        foreach (DoanMang d in m.Doan) if (d.Khoa == MangOng.KHOA_NGUON_AO) r.Add(Math.Round(m.Nut[d.Khac(m.NutNguon)].X, 2));
        r.Sort(); return r;
    }

    static void NguonChu(ThuKiem k)
    {
        // hai ống từ bơm song song ở cuối ống chính, đầu kia là họng tiếp nước
        Func<double, B> hai = delegate(double y2) { B c = HaiTruc(0); c.Ong(20, 0, 20, 3, 80); c.Ong(19.7, 0, 19.7, y2, 80); return c; };
        B b = hai(2.8); MangOng m = b.Mang();
        k.Dung("DT ba đầu hở như nhau, không có chữ ⇒ một nguồn, báo chọn lại", XNguon(m).Count == 1 && Co(m, "như nhau"), Cb(m));
        Cau(b, "tiep_nuoc", 0, -2, 0.5); m = b.Mang(); List<double> x = XNguon(m);
        k.Dung("DT loại họng tiếp nước ⇒ hai ống từ bơm sát nhau là hai nguồn, một câu báo", x.Count == 2 && x[0] == 19.7 && x[1] == 20 && m.CanhBao.FindAll(delegate(string c) { return c.Contains("hai trục cấp"); }).Count == 1 && Co(m, "tiếp nước") && !Co(m, "như nhau để"), Cb(m));
        b = hai(-2.8); Cau(b, "tiep_nuoc", 0, -2, 0.5); m = b.Mang();
        k.Dung("DT hai đầu hở sát nhau mà ngược hướng ⇒ vẫn một nguồn, báo chọn lại", XNguon(m).Count == 1 && Co(m, "như nhau"), Cb(m));
        b = HaiTruc(0); Cau(b, "bom", 0, 26, 1); m = b.Mang(); x = XNguon(m);
        k.Dung("DT đầu hở gần chữ bơm ⇒ nguồn, không hỏi lại", x.Count == 1 && x[0] == 20 && !Co(m, "như nhau"), Cb(m));
        b.dq.Chu[0].X = 35; m = b.Mang();
        k.Dung("DT chữ bơm cách > 10 m ⇒ không dùng", Co(m, "như nhau"), Cb(m));
        // chỉ còn đầu của họng tiếp nước: vẫn tính được, có báo
        b = new B(); b.Ong(0, 0, 20, 0, 80); b.Dau(20, 0); b.Ong(10, 0, 10, 4, 25); b.Dau(10, 4); Cau(b, "tiep_nuoc", 0, -1, 0); m = b.Mang(); x = XNguon(m);
        k.Dung("DT chỉ có đầu hở của họng tiếp nước ⇒ tạm lấy, có báo", x.Count == 1 && x[0] == 0 && Co(m, "họng tiếp nước") && Co(m, "tạm lấy"), Cb(m));
        // cỡ đọc từ câu "Trục đứng DN…" thắng cỡ ống nối
        b = new B(0, 4); foreach (int t in new int[] { 0, 1 }) { b.Ong(t, 0, 0, 9, 0, 100, "a"); b.Ong(t, 5, 0, 5, 3, 25, "n"); b.Dau(t, 5, 3); b.Dung(t, 9, 0, 0.09); } b.dq.OngDung[1].Dn = 65; m = b.Mang();
        DoanMang d = m.Doan.Find(delegate(DoanMang o) { return o.OngDung; });
        k.Dung("DT ống đứng có cỡ từ chữ ⇒ DN theo chữ", d != null && d.Dn == 65 && d.NguonDn == "chu" && !Co(m, "đoán theo ống nối"), d == null ? "-" : d.Dn + d.NguonDn);
    }

    static void TangRoi(ThuKiem k)
    {
        Func<double, int, B> hai = delegate(double x0, int dn)
        {
            B c = new B(0, 4); c.Ong(0, 0, 0, 20, 0, 100, "a"); c.Ong(0, 10, 0, 10, 4, 25, "n"); c.Dau(0, 10, 4); c.Dau(0, 20, 0); c.dq.Nguon = new double[] { 0, 0, 0 };
            c.Ong(1, x0, 1, 20, 1, 100, "a"); if (dn != 100) c.Ong(1, x0, 1, x0, 0, dn, "n"); c.Dau(1, 20, 1); foreach (int x in new int[] { 12, 16 }) { c.Ong(1, x, 1, x, 4, 25, "n"); c.Dau(1, x, 4); } return c;
        };
        B b = hai(1.5, 100); MangOng m = b.Mang(); DoanMang d = m.Doan.Find(delegate(DoanMang o) { return o.OngDung; });
        k.Dung("DT tầng không có ống đứng, đầu hở cách nguồn ≤ 3 m ⇒ tự nối + báo", d != null && d.Dn == 100 && Math.Abs(d.L - 4 - Kc(0, 0, 1.5, 1)) < 1e-9 && SoTp(m, LoaiNut.DauPhun) == 5 && m.SoThanhPhanRoi == 0 && Co(m, "tự nối"), Cb(m));
        b.Tu(1, 18, 1.2); m = b.Mang();
        k.Dung("DT tầng đó có cả tủ họng ⇒ vẫn nối, không thành mạch họng riêng", SoTp(m, LoaiNut.DauPhun) == 5 && SoTp(m, LoaiNut.Hong) == 1 && m.NutNguonHong.Count == 0, Cb(m));
        m = hai(6, 100).Mang();
        k.Dung("DT đầu hở cách nguồn > 3 m ⇒ không nối, một câu nêu tầng", SoTp(m, LoaiNut.DauPhun) == 2 && Co(m, "Tầng 2: 3 đầu phun chưa có đường cấp") && !Co(m, "Phần mạng"), Cb(m));
        m = hai(1.5, 25).Mang();
        k.Dung("DT đầu hở là ống nhỏ hơn hẳn ống chính của tầng ⇒ không coi là đường cấp", SoTp(m, LoaiNut.DauPhun) == 2 && Co(m, "chưa có đường cấp"), Cb(m));
        b = hai(1.5, 100); b.dq.Doan[2].X1 = 0.5; b.dq.Doan[2].X2 = 20; b.Dau(1, 0.5, 1); b.Dung(1, 2, 1, 0.09); b.dq.OngDung[0].Dn = 80; m = b.Mang(); d = m.Doan.Find(delegate(DoanMang o) { return o.OngDung; });
        k.Dung("DT ký hiệu ống đứng chỉ có ở tầng trên, nằm giữa ống ⇒ nối tại ký hiệu, cỡ của ký hiệu", d != null && d.Dn == 80 && SoTp(m, LoaiNut.DauPhun) == 6 && Co(m, "tự nối") && !Co(m, "chưa nối tầng"), Cb(m));
        // cụm rời cùng tầng: một dòng
        b = hai(1.5, 100); for (int i = 0; i < 6; i++) { b.Ong(0, 40, 5 * i, 44, 5 * i, 25, "n"); b.Dau(0, 40, 5 * i); if (i < 5) b.Dau(0, 44, 5 * i); } m = b.Mang();
        k.Dung("DT nhiều cụm rời ⇒ một dòng: tổng, số cụm, ≤ 4 cụm lớn nhất", m.CanhBao.FindAll(delegate(string c) { return c.Contains("Phần mạng không nối nguồn"); }).Count == 1 && Co(m, "11 đầu phun trong 6 cụm") && Co(m, "2 đầu (40; 0 Tầng 1)") && Co(m, "2 đầu (40; 15 Tầng 1)") && !Co(m, "(40; 20 Tầng 1)") && m.SoThanhPhanRoi == 6 && Co(m, "(m, từ gốc tầng): nối ống"), Cb(m));
        // đầu phun không nối ống: có toạ độ, tên tầng; tầng tên "1" đọc là "Tầng 1", tên "Tầng 2" không thành "tầng Tầng 2"
        b = hai(1.5, 100); b.Dau(1, 50, 7); b.Dau(0, 60, 8.5); b.dq.Tang[0].Ten = "1"; b.dq.Tang[1].CaoOng = double.NaN; m = b.Mang();
        k.Dung("DT đầu phun không nối ống ⇒ toạ độ + tên tầng", m.DauLe.Count == 2 && Co(m, "có vẽ, tại (50; 7 Tầng 2), (60; 8,5 Tầng 1) (m, từ gốc tầng)") && Co(m, "Tầng 2: chưa nhập cao độ") && !Cb(m).ToLower().Contains("tầng tầng"), Cb(m));
    }
}
