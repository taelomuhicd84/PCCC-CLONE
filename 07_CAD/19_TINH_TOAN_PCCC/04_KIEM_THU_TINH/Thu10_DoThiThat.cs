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
        ChuDn(k); LanDn(k); LayerVaChu(k); NoiHo(k); OngVuot(k); TrucDung(k); HaiTo(k); KhopTo(k); Nguon(k); NguonChu(k); HaiTrucMotChu(k); DauTiepNuoc(k); TangRoi(k);
        LanTheoCuLy(k); NhanhCuoi(k); GocXien(k); ChuGiuaHaiOng(k); OngTrung(k); DauHoCoNhanh(k); MauQuaVan(k); HaiToRieng(k); KyHieuHaiTo(k); TuLungDoiLung(k); SuaDnTuNoi(k); KyHieuDoan(k); LanVaoNhanh(k); SoatNguon(k); DaoThuTu(k);
        SuaMotDoan(k); SuaDnGiuHinh(k); ChuHeKhac(k); ChuKhongOng(k); MuiNutTe(k); NhanhLanNguoc(k); NguonThieuCo(k); ChuDeuHaiOng(k); SuaNgauNhien(k);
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

    // hai khung của một tầng, gốc để ở góc dưới trái khung; rong2: bề rộng khung tờ họng (khung tờ sprinkler rộng 70 m)
    static void HaiKhung(B b, double rong2)
    {
        b.dq.Tang[0].Khung = new double[] { 0, 0, 70, 40 }; b.dq.Tang[1].Khung = new double[] { 100, 0, 100 + rong2, 40 }; b.dq.Tang[1].GocX = 100;
    }

    static void KhopTo(ThuKiem k)
    {
        Func<MangOng, string> ta = m => Co(m, "dời tờ này") + " " + Co(m, "chọn điểm gốc") + " " + m.NutNguonHong.Count;
        // hệ họng đi ống riêng dọc tường 60 × 30 m; ống chính sprinkler giữa nhà, nhánh vẽ một nét cắt ngang | ống sprinkler chữ L song song cách 0,8 m
        foreach (bool chuL in new bool[] { false, true })
            foreach (double rong2 in new double[] { 70, 70.05, 71 })
            {
                B b = new B(0, 0); b.dq.Nguon = new double[] { 0, chuL ? 0.8 : 15, 0 };
                if (chuL) { b.Ong(0, 0, 0.8, 59.2, 0.8, 100, "s"); b.Ong(0, 59.2, 0.8, 59.2, 30, 100, "s"); b.Dau(0, 59.2, 30); }
                else { b.Ong(0, 0, 15, 59, 15, 100, "s"); for (int x = 3; x < 60; x += 3) { b.Ong(0, x, 3, x, 27, 32, "n"); b.Dau(0, x, 3); b.Dau(0, x, 27); } }
                b.Ong(1, 0, 0, 60, 0, 80, "h"); b.Ong(1, 60, 0, 60, 30, 80, "h"); foreach (int x in new int[] { 10, 30, 50 }) { b.Ong(1, x, 0, x, 0.5, 50, "t"); b.Tu(1, x, 0.5); }
                HaiKhung(b, rong2); k.Chu("KT họng đi ống riêng" + (chuL ? " chữ L cách 0,8 m" : "") + ", khung rộng 70 và " + So(rong2) + " m ⇒ không dời" + (rong2 > 70.1 ? ", báo chọn gốc" : ""), MoiThuTu(b, ta), "False " + (rong2 > 70.1) + " 1");
            }
        // hai tờ vẽ cùng một mạng, tờ họng lệch (2; −1) m
        Func<B> cung = delegate
        {
            B b = new B(0, 0); b.dq.Nguon = new double[] { 0, 0, 0 }; b.Ong(0, 0, 0, 40, 0, 100, "s"); b.Ong(0, 40, 0, 40, 20, 100, "s"); foreach (int x in new int[] { 10, 20, 30 }) { b.Ong(0, x, 0, x, 9, 32, "n"); b.Dau(0, x, 9); }
            b.Ong(1, 2, -1, 42, -1, 100, "s"); b.Ong(1, 42, -1, 42, 19, 100, "s"); b.Ong(1, 17, -1, 17, -4, 50, "t"); b.Tu(1, 17, -4); HaiKhung(b, 71); return b;
        };
        B c = cung(); k.Chu("KT hai tờ vẽ cùng một mạng, khung khác cỡ ⇒ dời cho trùng", MoiThuTu(c, m => ta(m) + " " + Co(m, "dời tờ này (-2; 1) m") + " " + SoTp(m, LoaiNut.Hong)), "True False 0 True 1");
        c = cung(); HaiKhung(c, 70); k.Chu("KT hai tờ vẽ cùng một mạng, khung cùng cỡ mà nhà đặt lệch ⇒ dời cho trùng", MoiThuTu(c, ta), "True False 0");
        foreach (int t in new int[] { 0, 1 }) { c = cung(); c.dq.Tang[t].GocX += 3; k.Chu("KT người dùng đặt gốc riêng cho tờ " + (t + 1) + " ⇒ tin gốc đó, báo độ lệch", MoiThuTu(c, m => Co(m, "dời tờ này") + " " + Co(m, "nếu dời (-2; 1) m") + " " + Co(m, "điểm gốc đặt riêng")), "False True True"); }
        // tờ họng vẽ lại ống chính chung chỉ tới tủ cuối, một nét thẳng: chỗ trùng không chỉ ra một độ dời ⇒ không dời nhưng phải nhắc, kể cả khung cùng cỡ. Ống khác cỡ là ống họng đi riêng
        foreach (int dn in new int[] { 100, 80 })
        {
            c = new B(0, 0); c.dq.Nguon = new double[] { 0, 0, 0 }; c.Ong(0, 0, 0, 40, 0, 100, "s"); foreach (int x in new int[] { 10, 20, 30 }) { c.Ong(0, x, 0, x, 9, 32, "n"); c.Dau(0, x, 9); }
            c.Ong(1, 2, -1, 37, -1, dn, "h"); foreach (int x in new int[] { 9, 37 }) { c.Ong(1, x, -1, x, -3, 50, "t"); c.Tu(1, x, -3); } HaiKhung(c, 70);
            k.Chu("KT tờ họng vẽ ống chính một nét DN" + dn + ", khung cùng cỡ ⇒ " + (dn == 100 ? "nhắc chọn gốc" : "ống riêng, không nhắc"), MoiThuTu(c, m => Co(m, "dời tờ này") + " " + Co(m, "chọn điểm gốc")), "False " + (dn == 100));
        }
        // cụm van chỉ có ở tờ họng: dời tờ xong vẫn biết block nào là công tắc dòng chảy
        c = cung(); c.dq.Nguon = null; c.dq.UngVienNguon.Add(new double[] { 9, -1, 1, 1 }); c.dq.UngVienNguon.Add(new double[] { 10, -1, 1 });
        k.Chu("KT dời tờ có van báo động + công tắc dòng chảy ⇒ nguồn ở van", MoiThuTu(c, m => Co(m, "dời tờ này") + " " + Ng(m)), "True 8;0");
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
        k.Dung("DT mạng kín ⇒ không nguồn, báo mạng kín + nút Nguồn", m.NutNguon < 0 && Co(m, "mạng kín") && Co(m, "Nguồn…"), m.NutNguon + " " + Cb(m));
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

    static void HaiTrucMotChu(ThuKiem k)
    {
        Func<MangOng, string> ta = m => string.Join(" ", XNguon(m).ConvertAll(So).ToArray()) + ", hai trục " + Co(m, "hai trục cấp") + ", hoà " + Co(m, "như nhau để") + ", bỏ " + Co(m, "xa chữ chỉ chỗ bơm");
        // hai ống từ bơm sát nhau, một chữ "từ trạm bơm" gần một ống hơn: ống cạnh có thể là ống xả cặn
        foreach (double x in new double[] { 20, 19 }) { B b = HaiTruc(0); b.Ong(20, 0, 20, 3, 80); b.Ong(19.7, 0, 19.7, 2.8, 80); Cau(b, "bom", 0, x, 4); k.Chu("HT hai trục sát nhau, một chữ bơm ở x = " + So(x) + " ⇒ nguồn ở đầu gần chữ, báo đầu cạnh", MoiThuTu(b, ta), (x == 20 ? "20" : "19.7") + ", hai trục False, hoà False, bỏ True"); }
        // hai trục có ký hiệu ống đứng chắc chắn, ngược hướng
        B c = HaiTruc(0); c.Ong(20, 0, 20, 3, 80); c.Ong(19.7, 0, 19.7, -2.8, 80); Cau(c, "bom", 0, 22, 0.2); B d = HaiTruc(0); d.Ong(20, 0, 20, 3, 80); d.Ong(19.7, 0, 19.7, -2.8, 80); Cau(d, "bom", 0, 22, 0.2); d.Dung(0, 20, 3, 0.09); d.Dung(0, 19.7, -2.8, 0.09);
        k.Chu("HT hai ký hiệu ống đứng chắc chắn, một chữ bơm ⇒ một nguồn, báo đầu bỏ", MoiThuTu(d, ta), "20, hai trục False, hoà False, bỏ True");
        k.Chu("HT hai đầu ngược hướng, không ký hiệu ⇒ đầu gần chữ hơn, báo chỗ đầu bỏ", MoiThuTu(c, m => ta(m) + " " + m.CanhBao.Exists(s => s.Contains("xa chữ chỉ chỗ bơm") && s.Contains("(19,7; -2,8)"))), "20, hai trục False, hoà False, bỏ True True");
        // hai đầu cách nhau 3 m, chữ ở cạnh một đầu
        c = HaiTruc(0); c.Ong(20, 0, 20, 3, 80); c.Ong(17, 0, 17, 3, 80); Cau(c, "bom", 0, 20, 4); k.Chu("HT đầu xa chữ hơn 1 m ⇒ một nguồn, báo chỗ đầu bỏ", MoiThuTu(c, m => ta(m) + " " + m.CanhBao.Exists(s => s.Contains("xa chữ chỉ chỗ bơm") && s.Contains("(17; 3)"))), "20, hai trục False, hoà False, bỏ True True");
        // hai đầu ngược hướng cách đều chữ: không phân xử được, không theo thứ tự vẽ
        c = HaiTruc(0); c.Ong(20, 0, 20, 3, 80); c.Ong(20, 0, 20, -3, 80); Cau(c, "bom", 0, 24, 0); k.Chu("HT hai đầu cách đều chữ bơm ⇒ báo chọn lại", MoiThuTu(c, m => ta(m) + " " + Ng(m)), "20, hai trục False, hoà True, bỏ False 20;-3");
    }

    static void DauTiepNuoc(ThuKiem k)
    {
        Func<MangOng, string> ta = m => string.Join(" ", m.TiepNuoc.ConvertAll(i => So(m.Nut[i].X) + ";" + So(m.Nut[i].Y)).ToArray());
        Func<B> nha = delegate { B c = HaiTruc(0); c.Ong(20, 0, 20, 3, 80); Cau(c, "tiep_nuoc", 0, -2, 0.5); return c; };
        B b = nha(); k.Chu("TN nguồn tự chọn", MoiThuTu(b, ta), "0;0");
        b.dq.Nguon = new double[] { 20, 3, 0 }; k.Chu("TN bấm nguồn ⇒ vẫn thấy đầu họng tiếp nước", MoiThuTu(b, ta), "0;0");
        b.dq.NguonThem.Add(new double[] { 0, 0, 0 }); k.Chu("TN bấm nguồn thêm đúng đầu đó ⇒ là nguồn, không phải họng tiếp nước", MoiThuTu(b, ta), "");
        // sprinkler và họng hai mạch riêng, một chữ ở cuối ống họng; ống chính sprinkler cũng có đầu cụt trong 5 m
        b = new B(); b.Ong(0, 0, 40, 0, 100); foreach (int x in new int[] { 10, 20, 30 }) { b.Ong(x, 0, x, -6, 32); b.Dau(x, -6); } b.Ong(0, 3, 42, 3, 80); b.Ong(12, 3, 12, 5, 50); b.Tu(0, 12, 5); b.dq.Nguon = new double[] { 0, 0, 0 }; b.dq.NguonHong = new double[] { 0, 3, 0 };
        Cau(b, "tiep_nuoc", 0, 43, 3.2); k.Chu("TN hai mạch, một chữ ⇒ một họng tiếp nước", MoiThuTu(b, ta), "42;3"); Cau(b, "tiep_nuoc", 0, 40.5, -0.5); k.Chu("TN hai mạch, hai chữ ⇒ mỗi mạch một họng", MoiThuTu(b, m => { List<string> s = m.TiepNuoc.ConvertAll(i => So(m.Nut[i].X)); s.Sort(); return string.Join(" ", s.ToArray()); }), "40 42");
        b = new B(); b.Ong(0, 0, 20, 0, 80); b.Ong(20, -2, 20, 2, 80); b.Ong(10, 0, 10, 4, 25); b.Dau(10, 4); b.dq.Nguon = new double[] { 0, 0, 0 }; Cau(b, "tiep_nuoc", 0, 21, 0); k.Chu("TN chữ cách đều hai đầu ống ⇒ không theo thứ tự vẽ", MoiThuTu(b, ta), "20;-2");
        b = nha(); b.dq.UngVienNguon.Add(new double[] { 20, 2, 0 }); k.Chu("TN nguồn ở van báo động", MoiThuTu(b, ta), "0;0");
        b = nha(); b.dq.Nguon = new double[] { 0, 0, 0 }; k.Chu("TN bấm nguồn vào chính đầu đó", MoiThuTu(b, ta), "");
        // mạng chỉ có họng
        b = new B(); b.Ong(0, 0, 20, 0, 65); b.Tu(0, 10, 0.5); Cau(b, "tiep_nuoc", 0, -2, 0.5); b.dq.Nguon = new double[] { 20, 0, 0 }; k.Chu("TN mạng chỉ có họng, bấm nguồn", MoiThuTu(b, ta), "0;0");
        b.dq.Nguon = null; b.dq.NguonHong = new double[] { 20, 0, 0 }; k.Chu("TN mạng chỉ có họng, bấm nguồn họng", MoiThuTu(b, ta), "0;0");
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
        k.Dung("DT nhiều cụm rời ⇒ một dòng: tổng, số cụm, ≤ 4 cụm lớn nhất", m.CanhBao.FindAll(delegate(string c) { return c.Contains("Phần mạng không nối nguồn"); }).Count == 1 && Co(m, "11 đầu phun trong 6 cụm") && Co(m, "2 đầu (40; 0 Tầng 1)") && Co(m, "2 đầu (40; 15 Tầng 1)") && !Co(m, "(40; 20 Tầng 1)") && m.SoThanhPhanRoi == 6, Cb(m));
    }

    // mọi cách xếp thứ tự vẽ của ống và chữ (đảo ngược từng danh sách) phải ra cùng một câu tả
    static string MoiThuTu(B b, Func<MangOng, string> ta)
    {
        List<string> kq = new List<string>();
        for (int i = 0; i < 4; i++) { if (i > 0) b.dq.Doan.Reverse(); if (i == 2) b.dq.Chu.Reverse(); string s = ta(b.Mang()); if (!kq.Contains(s)) kq.Add(s); }
        b.dq.Chu.Reverse(); b.dq.Doan.Reverse(); return string.Join(" # ", kq.ToArray());
    }

    static void LanTheoCuLy(ThuKiem k)
    {
        // DT-1: quãng 20–40 cách chữ DN100 (x = 10) và chữ DN65 (x = 50) như nhau
        B b = new B(); b.Ong(0, 0, 60, 0, 0); foreach (int x in new int[] { 20, 40, 60 }) foreach (int y in new int[] { 4, -4 }) { b.Ong(x, 0, x, y, 40); b.Dau(x, y); }
        b.Chu(10, 0.3, 0, 100); b.Chu(50, 0.3, 0, 65); b.dq.Nguon = new double[] { 0, 0, 0 };
        k.Chu("DT-1 quãng cách đều hai chữ khác cỡ ⇒ cỡ nhỏ, báo toạ độ, không theo thứ tự vẽ", MoiThuTu(b, m => Dn(m, 5, 0) + "/" + Dn(m, 30, 0) + "/" + Dn(m, 55, 0) + " " + Co(m, "cách đều") + Co(m, "(30; 0)")), "100/65/65 TrueTrue");
        // nhiều nhánh sát một chữ: cự ly tính bằng m, không bằng số đoạn. Quãng 12–22 cách chữ DN65 (x = 26) 4 m, cách chữ DN100 (x = 5) 7 m
        b = new B(); b.Ong(0, 0, 30, 0, 0); foreach (double x in new double[] { 12, 22, 22.5, 23, 23.5 }) { b.Ong(x, 0, x, 4, 40); b.Dau(x, 4); } b.Chu(5, 0.3, 0, 100); b.Chu(26, 0.3, 0, 65);
        k.Chu("DT-1 lan theo độ dài ống, không theo số đoạn", MoiThuTu(b, m => Dn(m, 5, 0) + "/" + Dn(m, 17, 0) + "/" + Dn(m, 22.7, 0)), "100/65/65");
        // hai chữ khác cỡ cách đều cùng một quãng
        b = new B(); b.Ong(0, 0, 10, 0, 0); b.Chu(2, 0.3, 0, 100); b.Chu(8, 0.3, 0, 80);
        k.Chu("DT-1 hai chữ khác cỡ trên một quãng, cách ống như nhau ⇒ cỡ nhỏ, có báo", MoiThuTu(b, m => Dn(m, 5, 0) + " " + Co(m, "cách đều")), "80 True");
        // đoạn thiếu cỡ nằm giữa hai ống thẳng hàng khác kiểu nét, khác cỡ
        b = new B(); b.Ong(0, 0, 0, 10, 0, 0, "a"); b.Ong(0, 10, 0, 20, 0, 0, "b"); b.Ong(0, 20, 0, 30, 0, 0, "c"); foreach (int x in new int[] { 10, 20 }) { b.Ong(0, x, 0, x, 4, 25, "n"); b.Dau(x, 4); } b.Chu(5, 0.3, 0, 100); b.Chu(25, 0.3, 0, 65);
        k.Chu("DT-1 đoạn thiếu cỡ giữa hai ống khác cỡ ⇒ cỡ nhỏ, có báo", MoiThuTu(b, m => Dn(m, 15, 0) + " " + Co(m, "cách đều")), "65 True");
    }

    static void NhanhCuoi(ThuKiem k)
    {
        // DT-5: ống chính và nhánh cùng kiểu nét, nhánh cuối nối ở đúng đầu ống chính, không chữ
        B b = new B(); b.Ong(0, 0, 0, 40, 0, 0, "v|7|0"); b.Chu(2, 0.3, 0, 100); b.dq.Nguon = new double[] { 0, 0, 0 };
        for (int x = 4; x <= 40; x += 4) { b.Ong(0, x, 0, x, 14, 0, "v|7|0"); for (int i = 1; i < 5; i++) b.Dau(x, 3.5 * i); if (x < 40) b.Chu(x - 0.3, 1.5, DOC, 25); }
        k.Chu("DT-5 nhánh cuối nối ở đầu ống chính ⇒ cỡ của các nhánh, không phải cỡ ống chính", MoiThuTu(b, m => Dn(m, 38, 0) + " " + Dn(m, 36, 1) + " " + Dn(m, 40, 1) + "/" + Dn(m, 40, 13)), "100 25 25/25");
        // chiều ngược lại: nhánh cuối có chữ, quãng ống chính sát nó là một LINE riêng
        b = new B(); b.Ong(0, 0, 0, 36, 0, 0, "v|7|0"); b.Ong(0, 36, 0, 40, 0, 0, "v|7|0"); b.Chu(2, 0.3, 0, 100);
        for (int x = 4; x <= 40; x += 4) { b.Ong(0, x, 0, x, 6, 0, "v|7|0"); b.Dau(x, 3); b.Dau(x, 6); b.Chu(x - 0.3, 1.5, DOC, 25); }
        k.Chu("DT-5 cỡ nhánh cuối không lan ngược vào ống chính", MoiThuTu(b, m => Dn(m, 38, 0) + " " + Dn(m, 40, 1)), "100 25");
        // ống chính gấp L vẽ bằng LINE rời, cạnh sau song song các nhánh của cạnh trước
        b = new B(); b.Ong(0, 0, 0, 20, 0, 0, "v|7|0"); b.Ong(0, 20, 0, 20, 12, 0, "v|7|0"); b.Chu(2, 0.3, 0, 100); b.Dau(20, 12);
        foreach (int x in new int[] { 5, 10, 15 }) { b.Ong(0, x, 0, x, 6, 0, "v|7|0"); b.Dau(x, 6); b.Chu(x - 0.3, 1.5, DOC, 25); }
        foreach (int y in new int[] { 4, 8 }) { b.Ong(0, 20, y, 26, y, 0, "v|7|0"); b.Dau(26, y); b.Chu(23, y + 0.3, 0, 25); }
        k.Chu("DT-5 ống chính gấp L bằng LINE rời ⇒ cỡ vẫn lan qua góc", MoiThuTu(b, m => Dn(m, 18, 0) + "/" + Dn(m, 20, 2) + "/" + Dn(m, 20, 10) + " " + Co(m, "qua góc")), "100/100/100 False");
        // không có nhánh nào ghi cỡ để so: vẫn lan, nhưng phải báo chỗ
        b = new B(); b.Ong(0, 0, 0, 10, 0, 0, "v|7|0"); b.Ong(0, 10, 0, 10, 6, 0, "v|7|0"); b.Dau(10, 3); b.Dau(10, 6); b.Chu(2, 0.3, 0, 80);
        k.Chu("DT-5 cỡ lan qua góc sang nhánh chỉ có đầu phun ⇒ báo toạ độ", MoiThuTu(b, m => Dn(m, 10, 1) + "/" + Dn(m, 10, 5) + " " + Co(m, "qua góc") + Co(m, "(10; 0)")), "80/80 TrueTrue");
        // nhánh khác kiểu nét ống chính, cỡ ghi ở nhánh kề, không đủ đa số
        b = new B(); b.Ong(0, 0, 0, 12, 0, 100, "c|1|0"); foreach (int x in new int[] { 4, 8, 12 }) { b.Ong(0, x, 0, x, 6, 0, "n|2|0"); b.Dau(x, 6); } b.Chu(3.7, 1.5, DOC, 25); b.Chu(7.7, 1.5, DOC, 32);
        k.Chu("DT-5 nhánh cuối khác kiểu nét, các nhánh không cùng cỡ ⇒ thiếu DN để hỏi, không lấy cỡ ống chính", MoiThuTu(b, m => Dn(m, 4, 5) + "/" + Dn(m, 8, 5) + "/" + Dn(m, 12, 5)), "25/32/0");
    }

    // ống chính 40 m chữ DN chinh, nhánh mỗi 4 m xiên goc độ so với ống chính, có chữ DN nhanh, trừ nhánh cuối. noi: "" = nhánh cuối nối thẳng vào đầu ống chính; "mẩu" | "nét nhánh" | "nét chính" | "cung" = qua góc vát v (m)
    // là LINE rời | cạnh đầu của polyline nhánh | cạnh cuối của polyline ống chính | Arc
    static B OngXuongCa(double goc, string noi, double v, int chinh, int nhanh, int soDau)
    {
        B b = new B(); double ex = Math.Cos(goc * Math.PI / 180), ey = Math.Sin(goc * Math.PI / 180), dai = 3 * soDau; b.Chu(2, 0.3, 0, chinh); b.dq.Nguon = new double[] { 0, 0, 0 };
        b.Ong(0, 0, 0, 40 - v, 0, 0, "v|7|0").Khoa = "C#0"; if (noi != "") { DoanTho m = b.Ong(0, 40 - v, 0, 40 + v * ex, v * ey, 0, "v|7|0"); if (noi == "nét nhánh") m.Khoa = "N#0"; if (noi == "nét chính") m.Khoa = "C#1"; if (noi == "cung") m.LCung = 1.11 * Kc(m.X1, m.Y1, m.X2, m.Y2); }
        for (int x = 4; x <= 40; x += 4)
        {
            double y0 = x == 40 ? v : 0; DoanTho n = b.Ong(0, x + y0 * ex, y0 * ey, x + dai * ex, dai * ey, 0, "v|7|0"); if (x == 40) n.Khoa = "N#1";
            for (int i = 1; i <= soDau; i++) b.Dau(x + 3 * i * ex, 3 * i * ey); if (x < 40) b.Chu(x + 1.5 * ex - 0.3 * ey, 1.5 * ey + 0.3 * ex, goc * Math.PI / 180, nhanh);
        }
        return b;
    }

    static void GocXien(ThuKiem k)
    {
        // DT-5: góc nối không vuông, hoặc qua mẩu vát / cung ở góc. soDau = 1: số đoạn ống chính nhiều hơn số đoạn nhánh, luật đa số không được trả lại cỡ ống chính
        foreach (string noi in new string[] { "", "mẩu", "nét nhánh", "nét chính", "cung" })
        {
            string sai = "";
            foreach (int soDau in new int[] { 4, 1 })
                foreach (double goc in new double[] { 90, 60, 45, 120, 150 })
                    foreach (double v in noi == "" ? new double[] { 0 } : new double[] { 0.1, 0.5 })
                    {
                        double x = 40 + 2 * Math.Cos(goc * Math.PI / 180), y = 2 * Math.Sin(goc * Math.PI / 180);
                        string s = MoiThuTu(OngXuongCa(goc, noi, v, 100, 25, soDau), m => Dn(m, 39, 0) + "/" + DnGan(m, x, y) + " " + Co(m, "qua góc")); if (s != "100/25 False") sai += goc + " độ, " + soDau + " đầu, vát " + v + ": " + s + "; ";
                    }
            k.Chu("DT-5 nhánh cuối 45–150 độ" + (noi == "" ? "" : ", qua góc vát là " + noi) + " ⇒ cỡ các nhánh", sai, "");
        }
        // S-dt-5: nhánh nhỏ hơn ống chính một cấp
        foreach (int[] c in new int[][] { new int[] { 50, 40 }, new int[] { 65, 50 }, new int[] { 40, 32 } })
            foreach (int soDau in new int[] { 3, 1 })
                k.Chu("DT-5 ống chính DN" + c[0] + ", nhánh DN" + c[1] + " (kề cấp), " + soDau + " đầu ⇒ nhánh cuối theo nhánh", MoiThuTu(OngXuongCa(90, "", 0, c[0], c[1], soDau), m => Dn(m, 38, 0) + "/" + Dn(m, 40, 2) + " " + Co(m, "qua góc")), c[0] + "/" + c[1] + " False");
        // góc xiên mà không có nhánh nào để so ⇒ vẫn lan, báo chỗ
        B b = new B(); b.Ong(0, 0, 0, 10, 0, 0, "v|7|0"); b.Ong(0, 10, 0, 14, 4, 0, "v|7|0"); b.Dau(12, 2); b.Dau(14, 4); b.Chu(2, 0.3, 0, 80);
        k.Chu("DT-5 góc 45 độ, không có nhánh để so ⇒ báo toạ độ", MoiThuTu(b, m => Dn(m, 11, 1) + "/" + Dn(m, 13, 3) + " " + Co(m, "qua góc") + Co(m, "(10; 0)")), "80/80 TrueTrue");
        // ống chính né cột rồi đi tiếp cùng hướng: không phải góc, dù có ống khác cùng nét song song nhỏ hơn
        b = new B(); b.Ong(0, 0, 0, 20, 0, 0, "v|7|0"); b.Ong(0, 20, 0, 20.3, 0.3, 0, "v|7|0"); b.Ong(0, 20.3, 0.3, 30, 0.3, 0, "v|7|0"); b.Dau(25, 0.3); b.Dau(30, 0.3); b.Chu(2, 0.3, 0, 65); b.Ong(0, 10, 0, 10, -8, 0, "v|7|0"); b.Ong(0, 10, -8, 20, -8, 0, "v|7|0"); b.Dau(20, -8); b.Chu(15, -7.7, 0, 50);
        k.Chu("DT-5 ống chính né cột rồi đi tiếp cùng hướng ⇒ cỡ vẫn lan, không báo góc", MoiThuTu(b, m => Dn(m, 5, 0) + "/" + Dn(m, 20.15, 0.15) + "/" + Dn(m, 28, 0.3) + " " + Co(m, "(20; 0)")), "65/65/65 False");
    }
    static int DnGan(MangOng m, double x, double y)     // như Dn, nới 1 mm cho ống xiên
    {
        foreach (DoanMang d in m.Doan) { NutMang a = m.Nut[d.Tu], b = m.Nut[d.Toi]; if (!d.OngDung && Kc(a.X, a.Y, x, y) + Kc(b.X, b.Y, x, y) - Kc(a.X, a.Y, b.X, b.Y) < 1e-3) return d.Dn; } return -1;
    }

    static int DnVoi(B b, double ds, double x, double y) { DauVaoMang dv = DauVaoMang.MacDinhQuet(); dv.DsChuDn = ds; return Dn(DungDoThi.Dung(b.dq, dv), x, y); }

    static void ChuGiuaHaiOng(ThuKiem k)
    {
        // DT-10: ô "Dung sai chữ DN" phải có tác dụng
        B b = new B(); b.Ong(0, 0, 10, 0, 0); b.Chu(5, 1.2, 0, 50); int xa = DnVoi(b, 1.5, 5, 0), macDinh = DnVoi(b, 0.6, 5, 0); b.dq.Chu[0].Y = 0.8; int gan = DnVoi(b, 0.3, 5, 0), nhan = DnVoi(b, 0.6, 5, 0); b.dq.Chu[0].Y = 0.2; int khong = DnVoi(b, 0, 5, 0);
        k.Chu("DT-10 dung sai chữ DN 1,5 | 0,6 (chữ cách 1,2 m); 0,3 | 0,6 (0,8 m); 0 (0,2 m)", xa + "|" + macDinh + " " + gan + "|" + nhan + " " + khong, "50|0 0|50 0");
        b.dq.Chu[0].Y = 4.9; k.Dung("DT-10 dung sai 2 000 m ⇒ không nổ số ô lưới, cự ly nhận chặn ở 5 m", DnVoi(b, 2000, 5, 0) == 50);
        // DT-12a: chữ cách đều hai ống song song
        b = new B(); b.Ong(0, 0, 0, 10, 0, 0, "a"); b.Ong(0, 0, 0.6, 10, 0.6, 0, "b"); b.Chu(5, 0.3, 0, 100);
        k.Chu("DT-12a chữ cách đều hai ống song song ⇒ không gán, báo toạ độ", MoiThuTu(b, m => Dn(m, 5, 0) + "/" + Dn(m, 5, 0.6) + " " + Co(m, "giữa hai ống") + Co(m, "(5; 0,3)")), "0/0 TrueTrue");
        // DT-12b: DN ống đứng theo chữ gần nhất, chữ gần trục khác hơn thì bỏ
        b = new B(0, 3); for (int t = 0; t < 2; t++) foreach (double x in new double[] { 0, 1.2 }) { b.Dung(t, x, 0, 0.09); b.Ong(t, x, 0, x, -9, 0, "a" + x); }
        b.Chu(0.1, 0.4, 0, 100); b.Chu(0.9, 0.4, 0, 50);
        k.Chu("DT-12b chữ DN cạnh hai ống đứng ⇒ mỗi trục lấy chữ của nó", MoiThuTu(b, delegate(MangOng m) { List<string> ds = new List<string>(); foreach (DoanMang d in m.Doan) if (d.OngDung) ds.Add(So(m.Nut[d.Tu].X) + ":" + d.Dn); ds.Sort(StringComparer.Ordinal); return string.Join(" ", ds.ToArray()); }), "0:100 1.2:50");
        b.dq.Chu.Clear(); b.Chu(-1, 0, 0, 65); k.Dung("DT-12b chữ cách ống đứng đúng 1 m ⇒ vẫn nhận", b.Mang().Doan.Exists(delegate(DoanMang d) { return d.OngDung && d.Dn == 65; }));
        // DT-12c: ống dọc lệch 1e-6 m giữa hai quãng
        foreach (double e in new double[] { 1e-6, -1e-6 })
        {
            b = new B(); b.Ong(0, 0, 0, e, 3, 0, "a|1|0"); b.Ong(0, 0, 6, e, 3, 0, "a|1|0"); b.Chu(0.7, 3.1, DOC, 50); MangOng m = b.Mang();
            k.Dung("DT-12c ống dọc lệch " + e + " m ⇒ hai quãng vẫn là một ống", m.Doan.Count == 2 && m.Doan[0].Dn == 50 && m.Doan[1].Dn == 50, m.Doan[0].Dn + "/" + m.Doan[1].Dn);
        }
    }

    static void OngTrung(ThuKiem k)
    {
        // DT-7: H1, H2 trùng nhau, layer DN80, người dùng sửa H1 xuống DN65
        B b = new B(); DoanTho d = b.Ong(0, 0, 10, 0, 80); d.Dn = 65; d.NguonDn = "nhap"; d.DnGoc = 80; d.NguonDnGoc = "layer"; b.Ong(0, 0, 10, 0, 80); b.Dau(10, 0);
        k.Chu("DT-7 sửa DN một trong hai ống trùng xuống cỡ nhỏ ⇒ số sửa có tác dụng", MoiThuTu(b, m => m.Doan.Count + " " + m.Doan[0].Khoa + " DN" + m.Doan[0].Dn + " " + m.Doan[0].NguonDn), "1 H1#0 DN65 nhap");
        // nhánh DN25 gán XData vẽ đè ống chính layer DN100: vẫn là ống chính
        b = new B(); b.Ong(0, 0, 10, 0, 100); d = b.Ong(4, 0, 6, 0, 25); d.NguonDn = "xdata"; b.Ong(4, 0, 4, 3, 25); b.Dau(4, 3);
        k.Chu("DT-7 nhánh nhỏ gán XData vẽ đè ống chính ⇒ vẫn giữ ống lớn", MoiThuTu(b, m => Dn(m, 5, 0).ToString()), "100");
        // DT-8: ống chưa biết cỡ trùng ống DN100
        b = new B(); b.Ong(0, 0, 0, 10, 0, 0, "0"); b.Ong(0, 0, 10, 0, 100); b.Dau(10, 0);
        k.Chu("DT-8 ống không cỡ trùng ống DN100 ⇒ DN100, vẽ trước hay sau", MoiThuTu(b, m => m.Doan.Count + " DN" + m.Doan[0].Dn + " " + m.Doan[0].NguonDn), "1 DN100 layer");
        // ống chính chưa cỡ (cỡ đến từ chữ DN100), nhánh DN25 đè quãng 4–6
        b = new B(); b.Ong(0, 0, 0, 10, 0, 0, "c"); b.Ong(4, 0, 6, 0, 25); foreach (int x in new int[] { 4, 6 }) { b.Ong(x, 0, x, 3, 25); b.Dau(x, 3); } b.Chu(1.5, 0.3, 0, 100);
        k.Chu("DT-8 nhánh nhỏ đè ống chính lấy cỡ từ chữ ⇒ quãng đó theo ống chính", MoiThuTu(b, m => Dn(m, 2, 0) + "/" + Dn(m, 5, 0) + "/" + Dn(m, 8, 0)), "100/100/100");
        // ba ống đè nhau (không cỡ, DN25, DN100) theo sáu thứ tự
        List<string> kq = new List<string>();
        foreach (int[] t in new int[][] { new int[] { 0, 1, 2 }, new int[] { 0, 2, 1 }, new int[] { 1, 0, 2 }, new int[] { 1, 2, 0 }, new int[] { 2, 0, 1 }, new int[] { 2, 1, 0 } })
        {
            b = new B(); b.Ong(0, 0, 0, 10, 0, 0, "c"); b.Ong(0, 0, 10, 0, 25); b.Ong(0, 0, 10, 0, 100); b.Dau(10, 0); List<DoanTho> g = b.dq.Doan; b.dq.Doan = new List<DoanTho> { g[t[0]], g[t[1]], g[t[2]] };
            MangOng m = b.Mang(); string s = m.Doan.Count + " " + m.Doan[0].Khoa + " DN" + m.Doan[0].Dn; if (!kq.Contains(s)) kq.Add(s);
        }
        k.Chu("DT-8 ba ống đè nhau ⇒ một kết quả với mọi thứ tự", string.Join(" # ", kq.ToArray()), "1 H1#0 DN100");
    }

    static double TongL(MangOng m, int dn) { double l = 0; foreach (DoanMang d in m.Doan) if (d.Dn == dn) l += d.L; return Math.Round(l, 6); }

    static void DauHoCoNhanh(ThuKiem k)
    {
        // DT-2: ống chính ngắt 0,3 m tại van, hai nhánh dừng 0,15 m trước đúng hai đầu hở
        B b = new B(); b.Ong(0, 0, 4, 0, 50); b.Ong(4.3, 0, 10, 0, 50); b.Ong(4, 0.15, 4, 3, 25); b.Ong(4.3, -0.15, 4.3, -3, 25); b.Dau(4, 3); b.Dau(4.3, -3); b.Dau(10, 0); b.dq.Nguon = new double[] { 0, 0, 0 };
        k.Chu("DT-2 nối nhánh vào đầu hở rồi nối qua van ⇒ không đầu nào mất nước, độ dài đúng", MoiThuTu(b, m => SoTp(m, LoaiNut.DauPhun) + " " + m.SoThanhPhanRoi + " " + So(TongL(m, 50)) + " " + So(TongL(m, 25)) + " " + Co(m, "Tự nối 3 chỗ")), "3 0 10 6 True");
        // đầu hở của ống chính vừa có nhánh bám vào vừa hụt 0,15 m trước ống kia
        b = new B(); b.Ong(0, 0, 4, 0, 50); b.Ong(4.15, -5, 4.15, 5, 65); b.Ong(4, 0.15, 4, 3, 25); b.Dau(4, 3); b.Dau(4.15, 5); b.dq.Nguon = new double[] { 0, 0, 0 };
        k.Chu("DT-2 đầu hở có nhánh bám rồi kéo tới ống kia ⇒ nhánh vẫn nối", MoiThuTu(b, m => SoTp(m, LoaiNut.DauPhun) + " " + m.SoThanhPhanRoi + " " + So(TongL(m, 25))), "2 0 3");
    }

    static void MauQuaVan(ThuKiem k)
    {
        // S-dt-3: mẩu nối qua van không phải ống trên bản vẽ, không tính vào đa số cỡ
        foreach (bool ngat in new bool[] { false, true })
        {
            B b = new B(); if (ngat) { b.Ong(0, 0, 0, 8, 0, 0, "v|7|0"); b.Ong(0, 8.3, 0, 20, 0, 0, "v|7|0"); } else b.Ong(0, 0, 0, 20, 0, 0, "v|7|0"); b.Chu(14, 0.3, 0, 100); b.dq.Nguon = new double[] { 0, 0, 0 };
            foreach (int s in new int[] { 1, -1 }) { b.Ong(0, 12, 0, 12, 6 * s, 0, "v|7|0"); b.Dau(12, 3 * s); b.Dau(12, 6 * s); b.Chu(12.3, 1.5 * s, DOC, 40); } b.Ong(0, 20, 0, 20, -3, 0, "v|7|0"); b.Dau(20, -3); b.Chu(20.3, -1.5, DOC, 40);
            b.Ong(0, 16, 0, 16, 15, 0, "v|7|0"); for (int i = 1; i < 6; i++) b.Dau(16, 3 * i);
            k.Chu("DT-2 nhánh thiếu chữ theo đa số, ống chính " + (ngat ? "ngắt tại van" : "vẽ liền"), MoiThuTu(b, m => Dn(m, 8.1, 0) + "/" + Dn(m, 16, 1) + "/" + Dn(m, 16, 14)), "100/40/40");
        }
        B c = new B(); c.Ong(0, 0, 0, 8, 0, 0, "v|7|0"); c.Ong(0, 8.3, 0, 16, 0, 0, "v|7|0"); c.Chu(10, 0.3, 0, 100); c.dq.Nguon = new double[] { 0, 0, 0 };
        c.Ong(0, 12, 0, 12, -12, 0, "v|7|0"); for (int i = 1; i < 5; i++) c.Dau(12, -3 * i); c.Chu(12.3, -1.5, DOC, 40); c.Ong(0, 14, 0, 14, 3, 0, "v|7|0"); c.Dau(14, 3);
        k.Chu("DT-2 mẩu qua van không làm ống chính đủ đa số ⇒ nhánh vẫn thiếu DN để hỏi", MoiThuTu(c, m => Dn(m, 8.1, 0) + "/" + Dn(m, 12, -8) + "/" + Dn(m, 14, 2)), "100/40/0");
    }

    static void KyHieuHaiTo(ThuKiem k)
    {
        Func<B, int, double, B> sp = delegate(B c, int t, double y) { c.Ong(t, 0, y, 20, y, 100, "s|1|0"); foreach (int x in new int[] { 10, 13, 16 }) { c.Ong(t, x, y, x, y + 8, 32, "n|2|0"); foreach (int i in new int[] { 2, 5, 8 }) c.Dau(t, x, y + i); } return c; };
        Func<MangOng, string> noiTu = delegate(MangOng m)
        {
            List<string> ds = new List<string>(); foreach (DoanMang d in m.Doan) if (d.NhanhHong) { NutMang n = m.Nut[d.Tu].Loai == LoaiNut.Hong ? m.Nut[d.Toi] : m.Nut[d.Tu]; ds.Add(So(n.X) + ";" + So(n.Y)); }
            ds.Sort(StringComparer.Ordinal); return string.Join(" ", ds.ToArray()) + ", " + m.NutNguonHong.Count + " nguồn họng";
        };
        // S-dt-1: tờ sprinkler giữ ký hiệu tủ làm nền, ống họng chỉ ở tờ họng
        foreach (double xt in new double[] { 9.5, 9.2 })
        {
            B b = sp(new B(0, 0), 0, 0); b.Tu(0, xt, 6); b.Ong(1, 0, 0.6, 0, 6, 65, "h|3|0"); b.Ong(1, 0, 6, xt, 6, 65, "h|3|0"); b.Tu(1, xt, 6); b.dq.Nguon = new double[] { 0, 0, 0 }; b.dq.NguonHong = new double[] { 0, 0.6, 1 };
            k.Chu("DT-3 ký hiệu tủ có ở cả hai tờ, cách nhánh sprinkler " + So(10 - xt) + " m ⇒ vào ống họng tại tủ", MoiThuTu(b, noiTu), So(xt) + ";6 " + So(xt) + ";6, 1 nguồn họng");
        }
        // S-dt-2: hai tầng, mỗi tầng hai tờ, ký hiệu trục có ở cả bốn tờ; trục họng cạnh trục sprinkler, hoặc cạnh ống chính sprinkler
        foreach (int xh in new int[] { 0, 5 })
        {
            B b = new B(0, 4, 0, 4);
            for (int t = 0; t < 2; t++)
            {
                sp(b, t, 0); foreach (int u in new int[] { t, t + 2 }) { b.Dung(u, 0, 0, 0.09); b.Dung(u, xh, 0.25, 0.06); }
                b.Ong(t + 2, xh, 0.25, xh, 6, 65, "h|3|0"); b.Ong(t + 2, xh, 6, xh + 3, 6, 65, "h|3|0"); b.Tu(t + 2, xh + 3, 6.1);
            }
            b.dq.Nguon = new double[] { 0, 0, 0 }; b.dq.NguonHong = new double[] { xh, 0.25, 2 };
            k.Chu("DT-3 ký hiệu trục họng có ở cả hai tờ, cách ống sprinkler 0,25 m (x = " + xh + ")", MoiThuTu(b, m => string.Join(" ", CapDung(m).ToArray()) + ", " + noiTu(m) + " " + Co(m, "không chạm ống")), "0.25>0.25 0>0, " + (xh + 3) + ";6 " + (xh + 3) + ";6, 1 nguồn họng False");
        }
        // S-dt-4: ống họng rẽ từ ống chính chỉ vẽ ở tờ kia, vẽ hụt
        foreach (double ho in new double[] { 0.04, 0.1, 0.15, 0.25 })
        {
            B b = sp(new B(0, 0), 0, 0); b.Ong(1, 18, -ho, 18, -8, 50, "h|3|0"); b.Tu(1, 18, -8); b.dq.Nguon = new double[] { 0, 0, 0 };
            k.Chu("DT-3 ống họng dừng cách ống tờ kia " + ho + " m", MoiThuTu(b, m => SoTp(m, LoaiNut.Hong) + " " + Co(m, "của tờ khác") + Co(m, "(18; -" + ho.ToString().Replace('.', ',') + " ")), ho < 0.05 ? "1 FalseFalse" : ho < 0.2 ? "0 TrueTrue" : "0 FalseFalse");
        }
        B v = sp(new B(0, 0), 0, 0); v.Ong(1, 20.3, 0, 26, 0, 100, "s|1|0"); v.Tu(1, 26, 0.3); v.dq.Nguon = new double[] { 0, 0, 0 };
        k.Chu("DT-3 ống hai tờ thẳng hàng, hở 0,3 m ⇒ không nối, báo chỗ", MoiThuTu(v, m => SoTp(m, LoaiNut.Hong) + " " + Co(m, "của tờ khác") + Co(m, "(20")), "0 TrueTrue");
        v = sp(new B(0, 0), 0, 0); v.Ong(1, 0, 6, 9.85, 6, 65, "h|3|0"); v.Tu(1, 9.8, 6.2); v.dq.Nguon = new double[] { 0, 0, 0 };
        k.Chu("DT-3 ống họng hết tại tủ, cạnh nhánh tờ kia ⇒ không báo", MoiThuTu(v, m => noiTu(m) + " " + Co(m, "của tờ khác")), "9.85;6, 1 nguồn họng False");
    }

    static void HaiToRieng(ThuKiem k)
    {
        Func<bool, B> a = delegate(bool gop)
        {
            B c = new B(0, gop ? 0 : 0.2); c.Ong(0, 0, 0, 20, 0, 100, "s"); c.Ong(0, 10, 0, 10, 8, 32, "n"); c.Dau(0, 10, 4); c.Dau(0, 10, 8); c.dq.Nguon = new double[] { 0, 0, 0 }; c.dq.NguonHong = new double[] { 0, 5, 1 }; return c;
        };
        Func<MangOng, string> tu = delegate(MangOng m)
        {
            DoanMang d = m.Doan.Find(delegate(DoanMang o) { return o.NhanhHong; }); if (d == null) return "-"; NutMang n = m.Nut[d.Tu].Loai == LoaiNut.Hong ? m.Nut[d.Toi] : m.Nut[d.Tu];
            return So(n.X) + ";" + So(n.Y) + " " + m.NutNguonHong.Count + " " + SoTp(m, LoaiNut.Hong);
        };
        // DT-3a: tủ cách đầu ống họng 0,4 m, cách nhánh sprinkler của tờ kia 0,2 m
        foreach (bool gop in new bool[] { true, false })
        {
            B c = a(gop); c.Ong(1, 0, 5, 9.4, 5, 65, "h"); c.Tu(1, 9.8, 5);
            k.Chu("DT-3a tủ nối ống họng của tờ mình" + (gop ? "" : " (đối chứng: hai tầng)"), MoiThuTu(c, tu), "9.4;5 1 0");
            // DT-3b: ống họng dừng 0,15 m trước nhánh sprinkler của tờ kia
            c = a(gop); c.Ong(1, 0, 5, 9.85, 5, 65, "h"); c.Tu(1, 9.6, 5.5);
            k.Chu("DT-3b đầu ống họng sát ống tờ kia ⇒ không nối hở sang" + (gop ? "" : " (đối chứng: hai tầng)"), MoiThuTu(c, tu), "9.6;5 1 0");
            // DT-3c: chữ DN của mỗi tờ gần ống tờ kia hơn
            c = a(gop); c.dq.Doan.Clear(); c.Ong(0, 0, 0, 20, 0, 0, "s"); c.Ong(0, 10, 0, 10, -8, 32, "n"); c.dq.Dau.Clear(); c.Dau(0, 10, -8); c.Ong(1, 0, 0.6, 20, 0.6, 0, "h"); c.Chu(0, 5, 0.8, 0, 80); c.Chu(1, 5, 0.25, 0, 50);
            int t = gop ? 0 : 1; k.Chu("DT-3c chữ DN theo ống của tờ mình" + (gop ? "" : " (đối chứng: hai tầng)"), MoiThuTu(c, m => Dn(m, 0, 5, 0) + "/" + Dn(m, t, 5, 0.6)), "80/50");
        }
        // đầu phun cách nhánh của tờ mình 0,2 m, cách ống họng tờ kia 0,1 m
        B b = a(true); b.Dau(0, 14.2, 3); b.Ong(0, 14, 0, 14, 6, 32, "n"); b.Ong(1, 14.3, 2, 14.3, 9, 65, "h"); b.Tu(1, 14.3, 9);
        k.Chu("DT-3 đầu phun nối ống của tờ mình", MoiThuTu(b, m => SoTp(m, LoaiNut.DauPhun).ToString()), "3");
        b.dq.Hong.Clear(); k.Chu("DT-3 đầu phun nối ống của tờ mình, tờ kia chỉ có ống", MoiThuTu(b, m => SoTp(m, LoaiNut.DauPhun).ToString()), "3");
        // DT-4: ống họng riêng cách ống chính 0,45 m bị coi là ống vẽ lại: điểm nguồn họng đã bấm hết tác dụng thì phải nói
        b = new B(0, 0); b.Ong(0, 0, 0, 30, 0, 100, "s"); foreach (int x in new int[] { 10, 20 }) { b.Ong(0, x, 0, x, 4, 25, "n"); b.Dau(0, x, 4); } b.dq.Nguon = new double[] { 0, 0, 0 };
        b.Ong(1, 0, -0.45, 30, -0.45, 100, "h"); b.Ong(1, 30, -0.45, 30, -6, 65, "h"); b.Tu(1, 30, -6); b.dq.NguonHong = new double[] { 0, -0.45, 1 }; MangOng mg = b.Mang();
        k.Dung("DT-4 nguồn họng đã bấm rơi vào mạng sprinkler ⇒ báo, kèm toạ độ ống đã gộp", mg.NutNguonHong.Count == 0 && Co(mg, "nguồn họng đã chọn (0; -0,45") && Co(mg, "gộp 1 cạnh ống vẽ lại tại (15; -0,45"), Cb(mg));
        foreach (DoanTho d in b.dq.Doan) if (d.Tang == 1 && d.Y1 == -0.45) { d.Y1 = -0.46; if (d.Y2 == -0.45) d.Y2 = -0.46; } b.dq.NguonHong[1] = -0.46; mg = b.Mang();
        k.Dung("DT-4 nguồn họng có tác dụng ⇒ không báo", mg.NutNguonHong.Count == 1 && !Co(mg, "nguồn họng đã chọn"), mg.NutNguonHong.Count + " " + Cb(mg));
        // DT-9: tờ họng là tờ thứ 17 (chỉ số cách tờ sprinkler 16)
        foreach (int so in new int[] { 16, 17 })
        {
            double[] cao = new double[so]; for (int i = 0; i < so - 1; i++) cao[i] = 4 * i;
            b = new B(cao); int h = so - 1; b.Ong(0, 0, 0, 20, 0, 100, "s"); b.Ong(0, 10, 0, 10, 8, 50, "n"); b.Dau(0, 10, 8); b.dq.Nguon = new double[] { 0, 0, 0 }; b.Ong(h, 5, 4, 15, 4, 65, "h"); b.Tu(h, 15, 4.5); b.dq.NguonHong = new double[] { 5, 4, h };
            k.Chu("DT-9 bản vẽ " + so + " tờ, tờ họng cuối cắt ngang nhánh sprinkler ⇒ không nối", MoiThuTu(b, m => m.NutNguonHong.Count + " " + m.Nut.Exists(delegate(NutMang n) { return Kc(n.X, n.Y, 10, 4) < 1e-6; }) + " " + SoTp(m, LoaiNut.Hong)), "1 False 0");
        }
    }

    static void TuLungDoiLung(ThuKiem k)
    {
        // DT-11: hai tủ hai bên tường, mỗi tủ một ống cấp; đối chứng: ống cắt hai bên ký hiệu của MỘT tủ
        foreach (bool hai in new bool[] { true, false })
        {
            B b = new B(); b.Ong(0, 0, 0, 4.8, 0, 65, "h"); b.Ong(0, 5.2, 0, 10, 0, 65, "h"); if (hai) { b.Tu(0, 4.8, 0); b.Tu(0, 5.2, 0); } else b.Tu(0, 5, 0.1);
            b.Ong(0, 0, 0, 0, 8, 100, "c"); b.Ong(0, 10, 0, 10, 8, 100, "c"); b.Ong(0, 0, 8, 10, 8, 100, "c"); b.Ong(0, 5, 8, 5, 12, 100, "c"); b.Dau(5, 10); b.dq.Nguon = new double[] { 5, 12, 0 };
            k.Chu(hai ? "DT-11 hai tủ lưng đối lưng ⇒ không nối xuyên qua nhau" : "DT-11 ống cắt hai bên ký hiệu một tủ ⇒ vẫn nối", MoiThuTu(b, m => (Dn(m, 5, 0) > 0 || Dn(m, 4.9, 0) > 0) + " " + SoTp(m, LoaiNut.Hong) + " " + Co(m, "Tự nối")), hai ? "False 2 False" : "True 1 True");
        }
    }

    static void SuaDnTuNoi(ThuKiem k)
    {
        Func<bool, string, DuLieuQuet> dq = delegate(bool kyHieu, string ten)
        {
            B c = new B(0, 4, 8); c.dq.BanVe = "dt6.dwg"; c.Ong(0, 0, 0, 20, 0, 100, "a"); c.Dau(0, 20, 0); c.dq.Nguon = new double[] { 0, 0, 0 };
            for (int t = 1; t < 3; t++) { c.Ong(t, 1.5, 1, 20, 1, 100, "a"); c.Dau(t, 20, 1); c.dq.Tang[t].Ten = ten == "" ? "Tầng " + (t + 1) : ten; foreach (int x in new int[] { 12, 16 }) { c.Ong(t, x, 1, x, 4, 25, "n"); c.Dau(t, x, 4); } }
            if (kyHieu) c.Dung(1, 1.5, 1, 0.09); return c.dq;
        };
        Func<double, DoanMang> dung = z => PhienThuyLuc.Mang.Doan.Find(delegate(DoanMang d) { return d.OngDung && Math.Abs(Math.Max(PhienThuyLuc.Mang.Nut[d.Tu].Z, PhienThuyLuc.Mang.Nut[d.Toi].Z) - z - 2.5) < 1e-6; });
        Func<string> ta = delegate { DoanMang a = dung(4), b = dung(8); return (a == null ? "-" : a.Dn + a.NguonDn + PhienThuyLuc.DnDaSua(a.Khoa)) + " " + (b == null ? "-" : b.Dn + b.NguonDn + PhienThuyLuc.DnDaSua(b.Khoa)) + " " + SoTp(PhienThuyLuc.Mang, LoaiNut.DauPhun); };
        try
        {
            foreach (bool kyHieu in new bool[] { false, true })
                foreach (string ten in kyHieu ? new string[] { "" } : new string[] { "", "Tầng điển hình" })
                {
                    string ca = "DT-6, SDGD-4 ống đứng tự nối " + (kyHieu ? "có ký hiệu lẻ" : "không ký hiệu") + (ten == "" ? "" : ", hai tầng trùng tên") + ": ";
                    PhienThuyLuc.DnNhap.Clear(); PhienThuyLuc.DsThamSo = null; PhienThuyLuc.DatMoi(dq(kyHieu, ten)); string goc = ta();
                    k.Chu(ca + "chưa sửa ⇒ theo ống nối", goc, "100lanFalse 100lanFalse 7"); if (dung(4) == null) continue;
                    List<string> kq = new List<string>(); foreach (int dn in new int[] { 80, 65, 50, 150 }) { PhienThuyLuc.SuaDn(dung(4).Khoa, dn); kq.Add(ta()); if (dung(4) == null) break; }
                    k.Chu(ca + "sửa DN 80, 65, 50, 150 ⇒ đúng số, chỉ tầng đó", string.Join(" | ", kq.ToArray()), "80nhapTrue 100lanFalse 7 | 65nhapTrue 100lanFalse 7 | 50nhapTrue 100lanFalse 7 | 150nhapTrue 100lanFalse 7"); if (dung(4) == null) continue;
                    PhienThuyLuc.DatMoi(dq(kyHieu, ten)); k.Chu(ca + "quét lại ⇒ giữ", ta(), "150nhapTrue 100lanFalse 7");
                    PhienThuyLuc.SuaDn(dung(4).Khoa, 0); k.Dung(ca + "xoá sửa ⇒ như ban đầu", ta() == goc && PhienThuyLuc.DnNhap.Count == 0, ta());
                }
        }
        finally { PhienThuyLuc.DnNhap.Clear(); PhienThuyLuc.DsThamSo = null; PhienThuyLuc.DuLieu = null; PhienThuyLuc.Mang = null; PhienThuyLuc.MoHinh = null; PhienThuyLuc.KetQua = null; PhienThuyLuc.BanVe = ""; }
    }

    // ống chính DN100 y = 0 từ đầu hở (0; 0) tới đầu phun (20; 0), ba nhánh DN25; nhánh x = 18 không ghi cỡ, cuối nhánh (18; 6) có ký hiệu tròn
    static B NhaDoan(bool doan, string kyNhanh)
    {
        B b = new B(); b.Ong(0, 0, 0, 20, 0, 0, "v|7|0"); b.Chu(2, 0.3, 0, 100); b.Dau(20, 0); foreach (int x in new int[] { 5, 10, 15 }) { b.Ong(x, 0, x, 4, 25); b.Dau(x, 4); }
        b.Ong(0, 18, 0, 18, 6, 0, kyNhanh); b.Dau(18, 3); b.Dung(0, 18, 6, 0.1); b.dq.OngDung[0].MayDoan = doan; return b;
    }
    static string Ng(MangOng m) { return m.NutNguon < 0 ? "-" : So(m.Nut[m.NutNguon].X) + ";" + So(m.Nut[m.NutNguon].Y); }

    static void KyHieuDoan(ThuKiem k)
    {
        foreach (string ky in new string[] { "n|2|0", "v|7|0" })      // cỡ nhánh: không biết | DN100 theo đa số ống cùng kiểu nét
        {
            string ca = "DT-13 nhánh không ghi cỡ" + (ky[0] == 'v' ? ", máy lấy DN100 theo đa số" : "") + ", cuối nhánh có ký hiệu ";
            k.Chu(ca + "do máy đoán ⇒ nguồn ở đầu hở ống DN100, có câu báo", MoiThuTu(NhaDoan(true, ky), m => Ng(m) + " " + Dn(m, 18, 1) + " " + Co(m, "không lấy làm nguồn")), "0;0 " + (ky[0] == 'v' ? 100 : 0) + " True");
            k.Chu(ca + "chắc chắn ⇒ nguồn ở ký hiệu như cũ", MoiThuTu(NhaDoan(false, ky), m => Ng(m) + " " + Co(m, "không lấy làm nguồn")), "18;6 False");
        }
        // ống chính DN100 hai đầu hở: ký hiệu đoán vẫn phân xử khi hai đầu cùng cỡ; ống ở ký hiệu nhỏ hơn (DN80) thì thua
        foreach (int dn in new int[] { 100, 80 })
        {
            B b = new B(); b.Ong(0, 0, 10, 0, 100); b.Ong(10, 0, 20, 0, dn); foreach (int x in new int[] { 5, 10, 15 }) { b.Ong(x, 0, x, 4, 25); b.Dau(x, 4); } b.Dung(0, 20, 0, 0.1); b.dq.OngDung[0].MayDoan = true;
            k.Chu("DT-13 ký hiệu đoán ở đầu ống DN" + dn + ", đầu kia DN100", MoiThuTu(b, m => Ng(m) + " " + Co(m, "như nhau")), (dn == 100 ? "20;0" : "0;0") + " False");
        }
        // hai tầng: trục (18; 6) có ký hiệu ở cả hai; đầu hở (18; 8) cách trục 2 m. Một tầng chắc chắn ⇒ cả trục chắc chắn
        foreach (bool chac in new bool[] { true, false })
        {
            B b = new B(0, 4); b.dq.Doan = NhaDoan(true, "n|2|0").dq.Doan; b.Dau(20, 0); foreach (int x in new int[] { 5, 10, 15 }) b.Dau(x, 4); b.Chu(2, 0.3, 0, 100); b.Ong(0, 18, 6, 18, 8, 0, "n|2|0"); b.Ong(1, 18, 6, 10, 6, 0, "n|2|0"); b.Dau(1, 10, 6);
            for (int t = 0; t < 2; t++) { b.Dung(t, 18, 6, 0.1); b.dq.OngDung[t].MayDoan = t == 0 || !chac; }
            k.Chu("DT-13 trục hai tầng, " + (chac ? "ký hiệu tầng trên chắc chắn ⇒ giữ như cũ" : "cả hai ký hiệu do máy đoán ⇒ đầu hở ống to hơn"), MoiThuTu(b, Ng), chac ? "18;8" : "0;0");
        }
        // hai tờ một tầng: tờ sprinkler có vòng tròn đoán, tờ họng có ký hiệu chắc chắn cùng chỗ; đầu hở (21; 6) cách trục 3 m
        foreach (bool chac in new bool[] { true, false })
        {
            B b = new B(0, 0); b.dq.Doan = NhaDoan(true, "n|2|0").dq.Doan; b.Dau(20, 0); foreach (int x in new int[] { 5, 10, 15 }) b.Dau(x, 4); b.Chu(2, 0.3, 0, 100); b.Ong(1, 18, 6, 21, 6, 0, "h|3|0"); b.Dung(0, 18, 6, 0.1); b.Dung(1, 18, 6, 0.1); b.dq.OngDung[0].MayDoan = true; b.dq.OngDung[1].MayDoan = !chac;
            k.Chu("DT-13 hai tờ một tầng, ký hiệu tờ kia " + (chac ? "chắc chắn ⇒ giữ như cũ" : "cũng do đoán ⇒ đầu hở ống to hơn"), MoiThuTu(b, Ng) + " " + b.dq.OngDung[0].MayDoan, (chac ? "21;6" : "0;0") + " True");
        }
        // nối tầng: tầng 2 có đầu hở DN100 tại (2; 1,5). Ký hiệu cuối nhánh không ghi cỡ (2; 1) cách 0,5 m, nguồn DN100 (0; 0) cách 2,5 m; cao 4 m ⇒ ống đứng 4,5 m hoặc 6,5 m
        foreach (bool doan in new bool[] { true, false })
        {
            B b = new B(0, 4); b.Ong(0, 0, 0, 20, 0, 100, "a"); b.Dau(0, 20, 0); b.Ong(0, 2, 0, 2, 1, 0, "n|2|0"); b.Dung(0, 2, 1, 0.1); b.dq.OngDung[0].MayDoan = doan; b.dq.Nguon = new double[] { 0, 0, 0 }; b.Ong(1, 2, 1.5, 20, 1.5, 100, "a"); b.Dau(1, 20, 1.5);
            k.Chu("DT-13 tự nối tầng, ký hiệu cuối nhánh " + (doan ? "do máy đoán ⇒ nối từ nguồn DN100" : "chắc chắn ⇒ nối từ ký hiệu như cũ"), MoiThuTu(b, delegate(MangOng m) { DoanMang d = m.Doan.Find(delegate(DoanMang o) { return o.OngDung; }); return d == null ? "-" : So(d.L); }), doan ? "6.5" : "4.5");
        }
    }

    // ống chính 40 m chữ DN100, nhánh 12 m mỗi 4 m có chữ DN25, trừ nhánh cuối (40; 0)–(40; 12). lien: nhánh cuối chung polyline với ống chính, góc vát v (m); re > 0: đầu phun nhánh cuối nằm trên ống rẽ dài re
    static B NhaLan(bool lien, double v, double re)
    {
        B b = new B(); b.Chu(2, 0.3, 0, 100); b.dq.Nguon = new double[] { 0, 0, 0 }; string n = lien ? "C" : "N"; b.Ong(0, 0, 0, 40 - v, 0, 0, "v|7|0").Khoa = "C#0"; if (v > 0) b.Ong(0, 40 - v, 0, 40, v, 0, "v|7|0").Khoa = n + "#1"; b.Ong(0, 40, v, 40, 12, 0, "v|7|0").Khoa = n + "#2";
        for (int x = 4; x < 40; x += 4) { b.Ong(0, x, 0, x, 12, 0, "v|7|0"); b.Chu(x - 0.3, 1.5, DOC, 25); for (int y = 3; y <= 12; y += 3) b.Dau(x, y); }
        for (int y = 3; y <= 12; y += 3) { if (re > 0 && y < 12) b.Ong(0, 40, y, 40 + re, y, 0, "v|7|0"); b.Dau(y < 12 ? 40 + re : 40, y); }
        return b;
    }
    const string LAN = "Cỡ ống chính lan sang nhánh cuối";
    // các chỗ nêu trong câu báo lan vào nhánh cuối
    static string ChoLan(MangOng m) { string c = m.CanhBao.Find(delegate(string s) { return s.StartsWith(LAN); }); if (c == null) return "không báo"; int i = c.IndexOf('('), j = c.LastIndexOf(") —"); return i < 0 || j < i ? c : c.Substring(i, j + 1 - i); }

    static void LanVaoNhanh(ThuKiem k)
    {
        Func<MangOng, string> ta = m => Dn(m, 38, 0) + "/" + Dn(m, 40, 2) + "/" + Dn(m, 40, 11) + " " + ChoLan(m);
        k.Chu("DT-14 ống chính và nhánh cuối chung một polyline ⇒ không đổi cỡ, báo toạ độ góc", MoiThuTu(NhaLan(true, 0, 0), ta), "100/100/100 (40; 0)");
        k.Chu("DT-14 … góc vát 0,5 m ⇒ báo một chỗ", MoiThuTu(NhaLan(true, 0.5, 0), ta), "100/100/100 (39,5; 0)");
        foreach (double re in new double[] { 0.5, 1, 2 }) k.Chu("DT-14 nhánh cuối có ống rẽ " + re + " m tới đầu phun ⇒ không đổi cỡ, báo toạ độ góc", MoiThuTu(NhaLan(false, 0, re), ta), "100/100/100 (40; 0)");
        k.Chu("DT-14 cả hai kiểu cùng lúc", MoiThuTu(NhaLan(true, 0, 1), ta), "100/100/100 (40; 0)");
        // cuối ống chính là tê, polyline đi tiếp vào một nhánh; nhánh đối diện là LINE có chữ
        B b = NhaLan(true, 0, 0); b.Ong(0, 40, 0, 40, -6, 0, "v|7|0"); b.Dau(40, -6); b.Chu(39.7, -2, DOC, 25);
        k.Chu("DT-14 polyline rẽ vào nhánh ở tê cuối ống chính", MoiThuTu(b, ta), "100/100/100 (40; 0)");
        // nhánh cuối có chữ DN25: không báo; ống chính gấp L có nhánh 6 m ở cạnh sau, ống chính né cột: không phải nhánh
        b = NhaLan(true, 0, 0); b.Chu(38, 0.3, 0, 100); b.Chu(39.7, 1.5, DOC, 25); k.Chu("DT-14 nhánh cuối đã ghi cỡ ⇒ không báo", MoiThuTu(b, ta), "100/25/25 không báo");
        b = NhaLan(true, 0, 0); foreach (int y in new int[] { 4, 8 }) { b.Ong(0, 40, y, 46, y, 0, "v|7|0"); b.Dau(43, y); b.Dau(46, y); b.Chu(42, y + 0.3, 0, 25); } k.Chu("DT-14 ống chính gấp L có nhánh rẽ ra ở cạnh sau ⇒ không báo", MoiThuTu(b, ta), "100/100/100 không báo");
        b = new B(); b.Ong(0, 0, 0, 20, 0, 0, "v|7|0").Khoa = "C#0"; b.Ong(0, 20, 0, 20.3, 0.3, 0, "v|7|0").Khoa = "C#1"; b.Ong(0, 20.3, 0.3, 30, 0.3, 0, "v|7|0").Khoa = "C#2"; b.Dau(25, 0.3); b.Dau(30, 0.3); b.Chu(2, 0.3, 0, 65);
        k.Chu("DT-14 ống chính né cột trên một polyline ⇒ không báo", MoiThuTu(b, m => Dn(m, 28, 0.3) + " " + ChoLan(m)), "65 không báo");
        // tám nhà trên một tầng: nêu đủ tám chỗ
        b = new B(); for (int i = 0; i < 8; i++) { DuLieuQuet q = NhaLan(true, 0, 0).dq; foreach (DoanTho d in q.Doan) { d.Khoa = i + d.Khoa; d.Y1 += 50 * i; d.Y2 += 50 * i; b.dq.Doan.Add(d); } foreach (DauTho d in q.Dau) { d.Handle = i + d.Handle; d.Y += 50 * i; b.dq.Dau.Add(d); } foreach (ChuTho d in q.Chu) { d.Y += 50 * i; b.dq.Chu.Add(d); } }
        b.dq.Nguon = new double[] { 0, 0, 0 }; string cho = ChoLan(b.Mang()), thieu = ""; for (int i = 0; i < 8; i++) if (!cho.Contains("(40; " + 50 * i + ")")) thieu += 50 * i + " ";
        k.Chu("DT-14 tám chỗ ⇒ câu báo nêu đủ toạ độ tám chỗ", thieu, "");
    }

    // ---------- soát cuối 24/12: chọn nguồn, trục, nối tầng, gộp tờ, đầu phun trùng ----------
    static double Pb(B b)     // PB (MPa) với nhóm 2: 0,12 l/s.m2; 30 l/s; 120 m2
    {
        DauVaoMang dv = new DauVaoMang(); dv.Nhom = "Nhóm 2"; dv.I = 0.12; dv.Qmin = 30; dv.Smin = 120; dv.TPhut = 60; dv.LMax = 4; dv.KMacDinh = 5.6 * 0.0630902 / Math.Sqrt(0.00689476); dv.OmegaMax = 12;
        KetQuaMang kq = GiaiMang.Giai(DungDoThi.Dung(b.dq, dv), dv); return kq.Loi.Count > 0 ? double.NaN : kq.PB;
    }
    static void Sua(DoanTho d, int dn) { if (d.DnGoc < 0) { d.DnGoc = d.Dn; d.NguonDnGoc = d.NguonDn; } d.Dn = dn; d.NguonDn = "nhap"; }     // như PhienThuyLuc.ApDn
    static void Doan1(B b) { b.dq.OngDung[b.dq.OngDung.Count - 1].MayDoan = true; }
    static string Dung1(MangOng m) { DoanMang d = m.Doan.Find(delegate(DoanMang o) { return o.OngDung; }); if (d == null) return "-"; NutMang n = m.Nut[d.Tu].Tang == 0 ? m.Nut[d.Tu] : m.Nut[d.Toi]; return So(n.X) + ";" + So(n.Y) + " L=" + So(d.L) + " DN" + d.Dn; }

    // tầng 1: trục A DN100 ở (0; 0) và trục B DN65 do máy đoán ở (xB; 0), mỗi trục một tuyến riêng từ nguồn (−20; 0); tầng 2 cao hơn 4 m, ống chính bắt đầu tại (xB; 0), có ký hiệu hay không
    static B HaiTrucSat(double xB, bool kyHieu2)
    {
        B b = new B(0, 4); b.Ong(0, -20, 0, 0, 0, 100, "a"); b.Dung(0, 0, 0, 0.1); b.Ong(0, -20, 0, -20, -9, 65, "b"); b.Ong(0, -20, -9, xB, -9, 65, "b"); b.Ong(0, xB, -9, xB, 0, 65, "b"); b.Dung(0, xB, 0, 0.1); Doan1(b);
        b.dq.Nguon = new double[] { -20, 0, 0 }; b.Ong(1, xB, 0, xB, 20, 65, "c"); foreach (int y in new int[] { 8, 14, 20 }) b.Dau(1, xB, y); if (kyHieu2) { b.Dung(1, xB, 0, 0.1); Doan1(b); } return b;
    }

    // trục (0; −30) lên (0; 0) rồi rẽ thành ống chính tới (32 + du; 0), chung một polyline, chữ DN65 ở ống chính; 8 nhánh DN32 × 2 đầu; soDau đầu phun nằm trên đoạn trục
    static B TrucRoiChinh(double du, int soDau)
    {
        B b = new B(); b.Ong(0, 0, -30, 0, 0, 0, "v|7|0").Khoa = "C#0"; b.Ong(0, 0, 0, 32 + du, 0, 0, "v|7|0").Khoa = "C#1"; b.Chu(2, 0.3, 0, 65); b.Dung(0, 0, -30, 0.1); Doan1(b);
        for (int x = 4; x <= 32; x += 4) { b.Ong(x, 0, x, 6, 32); b.Dau(x, 3); b.Dau(x, 6); } for (int i = 1; i <= soDau; i++) b.Dau(0, -30 + 4 * i); return b;
    }

    static void SoatNguon(ThuKiem k)
    {
        // N-1: đầu ống tầng 2 nằm đúng tại trục nhỏ do máy đoán, cạnh trục to ⇒ ống đứng 4 + 0 = 4 m, từ trục nhỏ; N-7: hai trục cách 5 m cũng vậy
        foreach (double xB in new double[] { 0.4, 1, 2, 5 })
            foreach (bool ky in new bool[] { false, true }) if (!ky || xB == 0.4) k.Chu("N-1 hai trục cách " + So(xB) + " m, đầu ống tầng 2 đúng tại trục nhỏ" + (ky ? ", ký hiệu đoán ở cả hai tầng" : " do máy đoán") + " ⇒ nối trục nhỏ", MoiThuTu(HaiTrucSat(xB, ky), Dung1), So(xB) + ";0 L=4 DN65");
        // N-7: đầu ống tầng 2 lệch trục nhỏ 0,5 m; trục to cách 4,5 m là ngoài tầm nối ⇒ vẫn trục nhỏ, 4 + 0,5 m
        B b = HaiTrucSat(5, false); b.dq.Doan.Find(d => d.Tang == 1).Y1 = 0.5; k.Chu("N-7 trục to ngoài tầm nối ⇒ trục nhỏ do máy đoán không bị bỏ", MoiThuTu(b, Dung1), "5;0 L=4.5 DN65");
        // ký hiệu đoán lệch 0,5 m bị bỏ thì câu báo phải nêu chỗ đó
        b = new B(0, 4); b.Ong(0, 0, 0, 20, 0, 100, "a"); b.Dau(0, 20, 0); b.Ong(0, 2, 0, 2, 1, 0, "n|2|0"); b.Dung(0, 2, 1, 0.1); Doan1(b); b.dq.Nguon = new double[] { 0, 0, 0 }; b.Ong(1, 2, 1.5, 20, 1.5, 100, "a"); b.Dau(1, 20, 1.5);
        k.Chu("N-1 ký hiệu đoán gần hơn mà không dùng ⇒ câu báo nêu toạ độ", MoiThuTu(b, m => m.CanhBao.Exists(c => c.Contains("đã tự nối") && c.Contains("bỏ ký hiệu ống đứng do máy đoán") && c.Contains("(2; 1 Tầng 1)")) + ""), "True");

        // quet-3: sửa tay cỡ đoạn sát nguồn không được dời nguồn, không mất câu báo. Ống chính 24,5 m hai đoạn, cỡ đọc từ layer | chữ cạnh từng đoạn | chữ ở đoạn sau rồi lan
        foreach (string kieu in new string[] { "layer", "chữ", "lan" })
            foreach (int sau in new int[] { 80, 100 })
            {
                if (kieu == "lan" && sau == 80) continue;
                Func<B> nha = delegate
                {
                    B c = new B(); bool lay = kieu == "layer"; c.Ong(0, 0, 0, 10, 0, lay ? 100 : 0, "a|1|0"); c.Ong(0, 10, 0, 24.5, 0, lay ? sau : 0, "a|1|0"); if (kieu == "chữ") c.Chu(5, 0.3, 0, 100); if (!lay) c.Chu(20, 0.3, 0, sau);
                    for (int i = 0; i < 8; i++) { double x = 1.5 + 3 * i; c.Ong(x, 0, x, 12, 32); for (int j = 1; j <= 4; j++) c.Dau(x, 3 * j); } return c;
                };
                B g = nha(); string goc = Ng(g.Mang()) + " " + Co(g.Mang(), "như nhau"); k.Chu("quet-3 chưa sửa DN, cỡ theo " + kieu + ", đoạn sau DN" + sau, goc, "0;0 " + (sau == 100));
                foreach (int dn in new int[] { 80, 65, 150 })
                {
                    B c = nha(); Sua(c.dq.Doan[0], dn); B bam = nha(); Sua(bam.dq.Doan[0], dn); bam.dq.Nguon = new double[] { 0, 0, 0 };
                    k.Chu("quet-3 sửa đoạn sát nguồn còn DN" + dn + " (cỡ theo " + kieu + ", đoạn sau DN" + sau + ") ⇒ nguồn, câu báo như cũ", MoiThuTu(c, m => Ng(m) + " " + Co(m, "như nhau")), goc);
                    k.So("quet-3 … PB như khi bấm nguồn (0; 0)", Pb(c), Pb(bam), 1e-9);
                }
            }
        // sửa đoạn cuối nhánh mang cỡ đoán (cỡ ống chính lan vào) thành đúng DN100: nguồn vẫn ở đầu ống chính
        b = NhaDoan(true, "v|7|0"); Sua(b.dq.Doan.Find(d => d.X1 == 18), 100); k.Chu("quet-3 sửa cỡ nhánh có ký hiệu đoán ⇒ nguồn không dời", MoiThuTu(b, Ng), "0;0");
        // mạch họng riêng
        b = new B(); b.Ong(0, 0, 10, 0, 100); b.Ong(10, 0, 20, 0, 80); b.Tu(0, 5, 0.5); b.Tu(0, 15, 0.5); Sua(b.dq.Doan[0], 65); MangOng mh = b.Mang(); k.Chu("quet-3 mạch họng riêng: sửa đoạn đầu còn DN65 ⇒ nguồn họng vẫn (0; 0)", So(mh.Nut[mh.NutNguonHong[0]].X), "0");
        // tầng 2 không ký hiệu, đoạn đầu sửa DN100 còn DN65: vẫn là đường cấp của tầng, ống đứng 4 + 1,5 = 5,5 m
        b = new B(0, 4); b.Ong(0, 0, 0, 20, 0, 100, "a"); b.Dau(0, 20, 0); b.dq.Nguon = new double[] { 0, 0, 0 }; DoanTho dau2 = b.Ong(1, 1.5, 0, 6, 0, 100, "a"); b.Ong(1, 6, 0, 20, 0, 100, "a"); b.Dau(1, 20, 0); Sua(dau2, 65);
        k.Chu("quet-3 sửa cỡ đoạn đầu tầng 2 ⇒ vẫn nối tầng", MoiThuTu(b, m => Dung1(m) + " " + Co(m, "chưa có đường cấp")), "0;0 L=5.5 DN100 False");

        foreach (DoanTho d in b.dq.Doan) if (d.Tang == 1) { d.Dn = d.DnGoc = 0; d.NguonDn = ""; d.DnGoc = -1; } Sua(dau2, 100);
        k.Chu("quet-3 tầng 2 không ghi cỡ, nhập tay DN100 ⇒ ống đứng tự nối theo số nhập", MoiThuTu(b, Dung1), "0;0 L=5.5 DN100");

        // N-2: đuôi ống chính vẽ dư 0,3 m sau tê cuối, trục thật là ký hiệu do máy đoán
        foreach (int soDau in new int[] { 1, 6 })
        {
            b = TrucRoiChinh(0.3, soDau); k.Chu("N-2 đuôi ống vẽ dư 0,3 m, " + soDau + " đầu phun trên đoạn trục ⇒ nguồn ở ký hiệu đoán, câu báo nêu đuôi", MoiThuTu(b, m => Ng(m) + " " + m.CanhBao.Exists(c => c.Contains("vẽ dư") && c.Contains("(32,3; 0)"))), "0;-30 True");
            double pb = Pb(b); b.dq.Nguon = new double[] { 0, -30, 0 }; k.So("N-2 … PB như khi bấm nguồn (0; −30)", pb, Pb(b), 1e-9);
        }
        b = new B(); b.Ong(0, 0, 0, 20, 0, 0, "v|7|0"); b.Dung(0, 0, 0, 0.1); Doan1(b); foreach (int x in new int[] { 4, 8, 12, 16 }) { b.Ong(0, x, 0, x, x == 16 ? 9.5 : 9, 25, "v|7|0"); foreach (int y in new int[] { 3, 6, 9 }) b.Dau(x, y); }
        k.Chu("N-2 nhánh vẽ dư 0,5 m sau đầu phun cuối, ống chính không ghi cỡ ⇒ nguồn ở ký hiệu đoán", MoiThuTu(b, Ng), "0;0");
        // đầu cấp thật dài 0,4 m trước tê đầu tiên, DN100; ký hiệu đoán ở cuối nhánh DN25: không phải đuôi vẽ dư
        b = new B(); b.Ong(0, 0, 0, 12, 0, 100, "c"); b.Dau(12, 0); foreach (double x in new double[] { 0.4, 4, 8 }) { b.Ong(x, 0, x, 7, 25); b.Dau(x, 3); b.Dau(x, 6); } b.Dung(0, 8, 7, 0.1); Doan1(b);
        k.Chu("N-2 đầu cấp DN100 ngắn 0,4 m, ký hiệu đoán ở nhánh DN25 ⇒ nguồn vẫn ở DN100", MoiThuTu(b, Ng), "0;0");

        // N-8: trục (0; −30) và van xả (32,3; 0) đều là ký hiệu đoán ⇒ một nguồn, có câu báo hoà
        b = TrucRoiChinh(0.3, 0); b.Dung(0, 32.3, 0, 0.1); Doan1(b); k.Chu("N-8 hai đầu hở chỉ có ký hiệu đoán ⇒ một nguồn, báo chọn lại", MoiThuTu(b, m => Ng(m) + " " + XNguon(m).Count + " " + Co(m, "như nhau để làm nguồn")), "0;-30 1 True");
        double p1 = Pb(b); b.dq.Nguon = new double[] { 0, -30, 0 }; k.So("N-8 … PB như khi bấm nguồn (0; −30)", p1, Pb(b), 1e-9);
        b = new B(); b.Ong(0, 0, 10, 0, 100); b.Ong(10, 0, 20, 0, 80); foreach (int x in new int[] { 5, 10, 15 }) { b.Ong(x, 0, x, 4, 25); b.Dau(x, 4); } b.Dung(0, 0, 0, 0.1); Doan1(b); b.Dung(0, 20, 0, 0.1); Doan1(b);
        k.Chu("N-8 hai ký hiệu đoán DN100, DN80 ⇒ báo đầu không lấy", MoiThuTu(b, m => Ng(m) + " " + m.CanhBao.Exists(c => c.Contains("(20; 0)") && c.Contains("không lấy làm nguồn"))), "0;0 True");

        // N-9: đoạn từ trục tới ống chính có đầu phun không phải nhánh cuối; bấm nguồn cũng vậy
        b = TrucRoiChinh(0, 1); k.Chu("N-9 đoạn trục cấp có đầu phun ⇒ không báo lan sang nhánh cuối", MoiThuTu(b, m => Ng(m) + " " + ChoLan(m)), "0;-30 không báo");
        b.dq.Nguon = new double[] { 0, -30, 0 }; k.Chu("N-9 … khi bấm nguồn", MoiThuTu(b, m => Ng(m) + " " + ChoLan(m)), "0;-30 không báo");

        // N-10: mẩu cụt 0,5 m không đầu phun giữa nhánh cuối
        foreach (double y in new double[] { 1, 4.5, 7.5, 11 }) { b = NhaLan(true, 0, 0); b.Ong(0, 40, y, 40.5, y, 0, "v|7|0"); k.Chu("N-10 mẩu cụt 0,5 m ở y = " + So(y) + " của nhánh cuối ⇒ vẫn báo toạ độ góc", MoiThuTu(b, ChoLan), "(40; 0)"); }
        b = new B(); b.Chu(2, 0.3, 0, 100); b.Ong(0, 0, 0, 40, 0, 0, "v|7|0").Khoa = "C#0"; b.Ong(0, 40, 0, 40, 12, 0, "v|7|0").Khoa = "C#1"; b.Ong(0, 40, 6, 40.5, 6, 0, "v|7|0"); b.Ong(20, 0, 20, 4, 25); b.Dau(20, 4); b.dq.Nguon = new double[] { 0, 0, 0 };
        k.Chu("N-7 đoạn sau góc chỉ có mẩu cụt, không đầu phun ⇒ không phải nhánh cuối", MoiThuTu(b, ChoLan), "không báo");

        // N-11: chín nhà vẽ LINE rời, không nhánh nào ghi cỡ
        b = new B(); for (int i = 0; i < 9; i++) { DuLieuQuet q = NhaLan(false, 0, 0).dq; foreach (DoanTho d in q.Doan) { d.Khoa = i + d.Khoa; d.Y1 += 50 * i; d.Y2 += 50 * i; b.dq.Doan.Add(d); } foreach (DauTho d in q.Dau) { d.Handle = i + d.Handle; d.Y += 50 * i; b.dq.Dau.Add(d); } foreach (ChuTho d in q.Chu) if (d.Chu == "DN100") { d.Y += 50 * i; b.dq.Chu.Add(d); } }
        b.dq.Nguon = new double[] { 0, 0, 0 }; string cau = b.Mang().CanhBao.Find(c => c.Contains("qua góc")) ?? "", thieu = ""; for (int i = 0; i < 9; i++) if (!cau.Contains("(40; " + 50 * i + ")")) thieu += 50 * i + " ";
        k.Chu("N-11 chín góc ⇒ câu báo nêu đủ toạ độ chín góc", thieu, "");

        // quet-8: hai tầng, mỗi tầng tờ sprinkler + tờ tủ; cỡ, tên trục chỉ ghi ở tờ tủ
        Func<B> to = delegate { B c = new B(0, 4, 0, 4); c.dq.Nguon = new double[] { 10, 0, 0 }; for (int t = 0; t < 2; t++) { c.Ong(t, 0, 0, 20, 0, 100, "s"); c.Dau(t, 20, 0); c.Dung(t, 0, 0, 0.1); } for (int t = 2; t < 4; t++) { c.Ong(t, 0, 0, 0, 8, 100, "h"); c.Tu(t, 0, 8); c.Dung(t, 0, 0, 0.1); } return c; };
        Func<MangOng, string> trucTa = m => string.Join(" ", m.Doan.FindAll(d => d.OngDung).ConvertAll(d => "DN" + d.Dn + d.NguonDn).ToArray());
        b = to(); b.dq.OngDung[2].Dn = 65; k.Chu("quet-8 cỡ trục chỉ ở tờ tủ ⇒ vẫn dùng", trucTa(b.Mang()) + " " + b.dq.OngDung[0].Dn, "DN65chu 0");
        b.dq.OngDung[2].DnXd = true; k.Chu("quet-8 … cỡ ghi bằng XData", trucTa(b.Mang()), "DN65xdata");
        b.dq.OngDung[0].Dn = 100; k.Chu("quet-8 hai tờ ghi hai cỡ ⇒ cỡ của tờ sprinkler, có câu báo", trucTa(b.Mang()) + " " + b.Mang().CanhBao.Exists(c => c.Contains("DN100") && c.Contains("DN65") && c.Contains("(0; 0")), "DN100chu True");
        b = to(); for (int t = 0; t < 2; t++) { b.Ong(t, 0.4, 0, 0.4, -9, 100, "s2"); b.Dau(t, 0.4, -9); b.Dung(t, 0.4, 0, 0.1); } b.dq.OngDung[2].Dn = 65;
        k.Chu("quet-8 hai trục cách 0,4 m ⇒ cỡ chỉ sang trục trùng chỗ", string.Join(" ", b.Mang().Doan.FindAll(d => d.OngDung).ConvertAll(d => "DN" + d.Dn).ToArray()), "DN65 DN100");
        b = to(); b.dq.OngDung[2].Ten = b.dq.OngDung[3].Ten = "TĐ-1"; k.Dung("quet-8 tên trục ở tờ tủ của cả hai tầng ⇒ giữ tên", b.Mang().KyHieuDung.ContainsKey("dung:TĐ-1") && SoTp(b.Mang(), LoaiNut.DauPhun) == 2, Cb(b.Mang()));
        b.dq.OngDung[3].Ten = ""; k.Dung("quet-8 tên trục chỉ ở một tầng ⇒ hai tầng vẫn là một trục", trucTa(b.Mang()) == "DN100lan" && SoTp(b.Mang(), LoaiNut.DauPhun) == 2 && !Co(b.Mang(), "tự nối"), Cb(b.Mang()));

        // quet-10: mỗi loại một câu
        b = new B(); b.Ong(0, 0, 100, 0, 100); for (int i = 1; i <= 21; i++) { b.Dau(4 * i, 0); b.Dau(4 * i, 0); } MangOng mt = b.Mang();
        k.Chu("quet-10 21 cặp đầu phun trùng chỗ ⇒ một câu, có số lượng, toạ độ", mt.CanhBao.FindAll(c => c.Contains("trùng chỗ")).Count + " " + mt.CanhBao.Exists(c => c.StartsWith("21 ") && c.Contains("trùng chỗ") && c.Contains("(4; 0)")), "1 True");
        foreach (double z in new double[] { 0, 1 })
        {
            b = new B(); b.Ong(0, 0, 20, 0, 100); b.Dau(20, 0); for (int i = 1; i <= 5; i++) { DoanTho d = b.Ong(3 * i, 0, 3 * i, 4, 25); d.Z1 = d.Z2 = z; d.NguonZ = "z"; b.Dau(3 * i, 4); } mt = b.Mang(); string chu = z == 0 ? "≈ 0" : "không nối với ống chưa có Z";
            k.Chu("quet-10 năm ống Z = " + So(z) + " m ⇒ một câu, có số lượng, toạ độ", mt.CanhBao.FindAll(c => c.Contains(chu)).Count + " " + mt.CanhBao.Exists(c => c.StartsWith("5 ống") && c.Contains(chu) && c.Contains("(3; 2")), "1 True");
        }

        // N-7: các điều kiện chưa có ca giữ
        b = NhaLan(true, 0, 0); b.Ong(0, 40, 12, 40, 12.8, 0, "v|7|0").Khoa = "C#3"; b.dq.Nguon = null; b.Dung(0, 40, 12.8, 0.1); Doan1(b); k.Chu("N-7 ký hiệu đoán ở cuối nhánh cuối chung polyline, không ghi cỡ ⇒ nguồn ở đầu ống chính", MoiThuTu(b, Ng), "0;0");
        b = NhaLan(true, 0, 0); b.Ong(0, 40, 4.5, 40.8, 4.5, 0, "v|7|0").Khoa = "C#3"; b.dq.Nguon = null; b.Dung(0, 40.8, 4.5, 0.1); Doan1(b); k.Chu("N-10 ký hiệu đoán ở mẩu cụt giữa nhánh cuối không ghi cỡ ⇒ nguồn ở đầu ống chính", MoiThuTu(b, Ng), "0;0");
        b = NhaDoan(true, "n|2|0"); b.dq.OngDung[0].Ten = "TĐ-1"; k.Chu("N-7 ký hiệu đoán mà có tên trục ⇒ coi là chắc chắn", MoiThuTu(b, Ng), "18;6");
        b = NhaDoan(false, "n|2|0"); b.Dung(0, 18, 6, 0.1); Doan1(b); k.Chu("N-7 ký hiệu chắc chắn và ký hiệu đoán cùng một chỗ ⇒ chắc chắn", MoiThuTu(b, Ng), "18;6");
        foreach (bool xd in new bool[] { true, false }) { b = new B(); b.Ong(0, 0, 20, 0, 100); b.Dau(20, 0); b.Dung(0, 0, 0, 0.1); b.dq.OngDung[0].Dn = 65; b.dq.OngDung[0].DnXd = xd; k.Dung("N-7 cỡ trục nhỏ hơn ống nối, ghi bằng " + (xd ? "XData ⇒ không báo" : "mũi chỉ ⇒ báo"), Co(b.Mang(), "nhỏ hơn ống nối vào nó") == !xd, Cb(b.Mang())); }
        foreach (bool gop in new bool[] { true, false }) { b = gop ? new B(0, 0) : new B(); b.Ong(0, 0, 0, 20, 0, 100, "s"); b.Dau(0, 20, 0); int t = gop ? 1 : 0; b.Ong(t, 5, 6, 9, 6, 65, "h"); b.Tu(t, 9, 6.3); b.Dung(t, 10, 0.45, 0.1); b.dq.OngDung[0].Dn = 65; k.Dung("N-7 trục DN65 cạnh ống DN100 của " + (gop ? "tờ kia ⇒ không so cỡ" : "tờ mình ⇒ có so cỡ"), Co(b.Mang(), "nhỏ hơn ống nối vào nó") == !gop, Cb(b.Mang())); }
        b = new B(); b.Chu(2, 0.3, 0, 65); b.Ong(0, 0, 0, 12, 0, 0, "v|7|0").Khoa = "C#0"; b.Ong(0, 12, 0, 12, 9, 0, "v|7|0").Khoa = "C#1"; foreach (int x in new int[] { 3, 6, 9 }) { b.Dau(x, 0); b.Dau(12, x); } b.dq.Nguon = new double[] { 0, 0, 0 };
        k.Chu("N-7 một ống gấp góc, hai phía đều chỉ có đầu phun ⇒ không có ống chính nào lan sang", MoiThuTu(b, ChoLan), "không báo");
        b = NhaLan(true, 0, 0); b.Chu(39.7, 7.5, DOC, 100); k.Chu("N-7 nhánh cuối có chữ đúng cỡ ống chính ⇒ không báo", MoiThuTu(b, m => Dn(m, 40, 2) + " " + ChoLan(m)), "100 không báo");
        b = new B(); b.Ong(0, 0, 0, 10, 0, 0, "v|7|0"); b.Ong(0, 10, 0, 10, 6, 0, "v|7|0"); b.Ong(5, 0, 5, 4, 25); b.Dau(5, 4); b.Dau(10, 3); b.Dau(10, 6); b.Chu(2, 0.3, 0, 80); b.dq.Nguon = new double[] { 0, 0, 0 };
        k.Chu("N-7 góc đã nêu ở câu \"qua góc\" ⇒ không nêu lần hai", MoiThuTu(b, m => Co(m, "(10; 0)") + " " + ChoLan(m)), "True không báo");
    }

    // ---------- đảo thứ tự vẽ, đảo chiều ống, xoay, lật ----------
    static B NgauNhien(Random r)
    {
        bool haiTang = r.Next(3) == 0, toHong = r.Next(3) == 0; B b = haiTang ? (toHong ? new B(0, 4, 0) : new B(0, 4)) : toHong ? new B(0, 0) : new B();
        Func<double, bool> xs = p => r.NextDouble() < p; int[] CHINH = { 100, 80, 65, 50 }, NHANH = { 25, 25, 32, 40 };
        for (int t = 0; t < (haiTang ? 2 : 1); t++)
        {
            int n = 3 + r.Next(5); string kyC = "c|1|0", kyN = xs(0.5) ? kyC : "n|1|0"; double x0 = 0; int dnC = xs(0.7) ? 0 : 100;
            for (int i = 1; i <= n; i++)      // ống chính: LINE rời, có chỗ ngắt 0,3 m ngay sau chỗ rẽ
            {
                if (i < n && !xs(0.4)) continue;
                b.Ong(t, x0, 0, 4 * i, 0, dnC, kyC); if (xs(0.15)) b.Ong(t, x0, 0, 4 * i, 0, xs(0.5) ? 0 : 65, xs(0.5) ? kyC : "k|1|0");
                x0 = i < n && xs(0.4) ? 4 * i + 0.3 : 4 * i;
            }
            for (int i = 1; i <= n; i++) if (xs(0.4)) b.Chu(t, 4 * i - (xs(0.5) ? 2 : 1 + 2 * r.NextDouble()), 0.3, 0, CHINH[r.Next(4)]);
            for (int i = 1; i <= n; i++)
                foreach (int s in new int[] { 1, -1 })
                {
                    if (!xs(0.6)) continue;
                    int dau = 1 + r.Next(3), dn = xs(0.6) ? 0 : NHANH[r.Next(4)]; double y0 = xs(0.2) ? 0.15 : 0;
                    for (int j = 1; j <= dau; j++) { bool ho = xs(0.3); b.Dau(t, 4 * i, 3 * s * j); if (ho || j == dau) { b.Ong(t, 4 * i, s * y0, 4 * i, s * (3 * j - (ho ? 0.15 : 0)), dn, kyN); y0 = 3 * j + (ho ? 0.15 : 0); } }
                    if (xs(0.5)) b.Chu(t, 4 * i + 0.3, s * (xs(0.5) ? 1.5 : 1 + r.NextDouble()), DOC, NHANH[r.Next(4)]);
                }
            if (xs(0.4)) { double v = xs(0.5) ? 0 : 0.2, ex = xs(0.5) ? 0 : 0.5; if (v > 0) b.Ong(t, 4 * n, 0, 4 * n + v, -v, dnC, kyC); b.Ong(t, 4 * n + v, -v, 4 * n + v + 6 * ex, -v - 6 * Math.Sqrt(1 - ex * ex), 0, kyN); b.Dau(t, 4 * n + v + 6 * ex, -v - 6 * Math.Sqrt(1 - ex * ex)); }
            if (haiTang) b.Dung(t, 0, 0, 0.09);
        }
        if (toHong) { int h = b.dq.Tang.Count - 1; b.Ong(h, 0, 0.2, 13.7, 0.2, 100, "h|1|0"); b.Ong(h, 1.3, 0.2, 1.3, 5.1, 65, "h|1|0"); b.Ong(h, 1.3, 5.1, 9.7, 5.1, 65, "h|1|0"); b.Tu(h, 10.1, 5.17); b.Chu(h, 6, 5.5, 0, 65); if (xs(0.5)) b.Tu(0, 10.1, 5.2); if (xs(0.5)) { b.Dung(0, 1.3, 0.2, 0.06); b.Dung(h, 1.3, 0.2, 0.06); } }
        b.dq.Nguon = new double[] { 0, 0, 0 }; return b;
    }

    // bản vẽ khác của cùng một mạng: xáo mọi danh sách, đảo chiều ống, lật qua trục x rồi xoay goc, dời gốc
    static DuLieuQuet Bien(DuLieuQuet g, Random r, bool lat, double goc, double ox, double oy)
    {
        DuLieuQuet q = new DuLieuQuet(); q.Tang = g.Tang; int sy = lat ? -1 : 1; double c = Math.Cos(goc), s = Math.Sin(goc);
        Func<double, double, double> px = (x, y) => ox + c * x - s * sy * y, py = (x, y) => oy + s * x + c * sy * y;
        foreach (DoanTho d in g.Doan)
        {
            DoanTho e = new DoanTho(); e.Khoa = d.Khoa; e.Tang = d.Tang; e.Dn = d.Dn; e.NguonDn = d.NguonDn; e.Ky = d.Ky; e.Layer = d.Layer; bool dao = r.Next(2) == 0;
            e.X1 = dao ? px(d.X2, d.Y2) : px(d.X1, d.Y1); e.Y1 = dao ? py(d.X2, d.Y2) : py(d.X1, d.Y1); e.X2 = dao ? px(d.X1, d.Y1) : px(d.X2, d.Y2); e.Y2 = dao ? py(d.X1, d.Y1) : py(d.X2, d.Y2); q.Doan.Add(e);
        }
        foreach (DauTho d in g.Dau) { DauTho e = new DauTho(); e.Handle = d.Handle; e.Tang = d.Tang; e.X = px(d.X, d.Y); e.Y = py(d.X, d.Y); q.Dau.Add(e); }
        foreach (HongTho d in g.Hong) { HongTho e = new HongTho(); e.Handle = d.Handle; e.Tang = d.Tang; e.X = px(d.X, d.Y); e.Y = py(d.X, d.Y); q.Hong.Add(e); }
        foreach (OngDungTho d in g.OngDung) { OngDungTho e = new OngDungTho(); e.Handle = d.Handle; e.Tang = d.Tang; e.R = d.R; e.MayDoan = d.MayDoan; e.X = px(d.X, d.Y); e.Y = py(d.X, d.Y); q.OngDung.Add(e); }
        foreach (ChuTho d in g.Chu) { ChuTho e = new ChuTho(); e.Loai = d.Loai; e.Tang = d.Tang; e.Chu = d.Chu; e.Goc = goc + sy * d.Goc; e.X = px(d.X, d.Y); e.Y = py(d.X, d.Y); q.Chu.Add(e); }
        q.Nguon = new double[] { px(g.Nguon[0], g.Nguon[1]), py(g.Nguon[0], g.Nguon[1]), g.Nguon[2] };
        Xao(q.Doan, r); Xao(q.Dau, r); Xao(q.Hong, r); Xao(q.OngDung, r); Xao(q.Chu, r); return q;
    }
    static void Xao<T>(List<T> ds, Random r) { for (int i = ds.Count - 1; i > 0; i--) { int j = r.Next(i + 1); T t = ds[i]; ds[i] = ds[j]; ds[j] = t; } }

    // mỗi đoạn của a có đúng một đoạn của b cùng chỗ (px, py đưa toạ độ a sang b), cùng DN, nguồn DN, cùng loại hai nút; "" = như nhau
    static string Khac(MangOng a, MangOng b, bool lat, double goc, double ox, double oy)
    {
        double c = Math.Cos(goc), s = Math.Sin(goc); int sy = lat ? -1 : 1;
        Func<NutMang, NutMang, bool> cung = (p, q) => p.Tang == q.Tang && p.Loai == q.Loai && Math.Abs(p.Z - q.Z) < 1e-6 && Kc(ox + c * p.X - s * sy * p.Y, oy + s * p.X + c * sy * p.Y, q.X, q.Y) < 1e-4;
        if (a.Doan.Count != b.Doan.Count) return a.Doan.Count + " đoạn thành " + b.Doan.Count;
        if (a.DauLe.Count != b.DauLe.Count || a.SoThanhPhanRoi != b.SoThanhPhanRoi || a.NutNguonHong.Count != b.NutNguonHong.Count || a.CanhBao.Count != b.CanhBao.Count) return "lẻ, rời, nguồn họng, cảnh báo: " + Cb(a) + " THÀNH " + Cb(b);
        foreach (DoanMang d in a.Doan)
        {
            NutMang p = a.Nut[d.Tu], q = a.Nut[d.Toi];
            List<DoanMang> e = b.Doan.FindAll(delegate(DoanMang x) { return (cung(p, b.Nut[x.Tu]) && cung(q, b.Nut[x.Toi])) || (cung(p, b.Nut[x.Toi]) && cung(q, b.Nut[x.Tu])); });
            if (e.Count != 1 || e[0].Dn != d.Dn || e[0].NguonDn != d.NguonDn || Math.Abs(e[0].L - d.L) > 1e-6)
                return "(" + So(p.X) + ";" + So(p.Y) + ")-(" + So(q.X) + ";" + So(q.Y) + ") tầng " + p.Tang + " DN" + d.Dn + d.NguonDn + " thành " + (e.Count == 0 ? "không có" : "DN" + e[0].Dn + e[0].NguonDn);
        }
        return "";
    }

    static void DaoThuTu(ThuKiem k)
    {
        foreach (string kieu in new string[] { "đảo thứ tự vẽ, chiều ống", "xoay, lật, dời gốc" })
        {
            int loi = 0; string dau = "";
            for (int hat = 0; hat < 400; hat++)
            {
                Random r = new Random(hat); B b = NgauNhien(r); MangOng m = b.Mang(); bool xoay = kieu[0] == 'x';
                for (int i = 0; i < 3; i++)
                {
                    bool lat = xoay && i != 1; double goc = !xoay ? 0 : i == 0 ? Math.PI / 2 : i == 1 ? Math.PI / 4 : r.NextDouble() * 6, ox = xoay ? 100 * r.NextDouble() : 0, oy = xoay ? 100 * r.NextDouble() : 0;
                    string s = Khac(m, DungDoThi.Dung(Bien(b.dq, r, lat, goc, ox, oy), DauVaoMang.MacDinhQuet()), lat, goc, ox, oy);
                    if (s != "") { loi++; if (loi <= 3) dau += " | hạt " + hat + "." + i + ": " + s; }
                }
            }
            k.Dung("DT ngẫu nhiên 400 mạng × 3: " + kieu + " ⇒ cùng đồ thị, cùng DN", loi == 0, loi + " khác" + dau);
        }
    }

    // ---------- sửa DN tay / XData chỉ đổi đúng đoạn được sửa ----------
    static void Xd(DoanTho d, int dn) { d.Dn = dn; d.NguonDn = "xdata"; }
    static readonly double[] MOC = { 0, 5, 8, 11, 14, 17, 20 };
    static B ChinhRoi()     // ống chính 6 LINE rời từng tê, 6 nhánh layer DN32
    {
        B b = new B(); for (int i = 0; i < 6; i++) b.Ong(0, MOC[i], 0, MOC[i + 1], 0, 0, "c|1|0"); for (int i = 1; i < 7; i++) { b.Ong(0, MOC[i], 0, MOC[i], 6, 32, "n|3|0"); b.Dau(MOC[i], 3); b.Dau(MOC[i], 6); }
        b.dq.Nguon = new double[] { 0, 0, 0 }; return b;
    }
    static string DnChinh(MangOng m) { string s = ""; for (int i = 0; i < 6; i++) s += (i > 0 ? "/" : "") + Dn(m, 0.5 * (MOC[i] + MOC[i + 1]), 0); return s; }

    static void SuaMotDoan(ThuKiem k)
    {
        Func<MangOng, string> ta = m => DnChinh(m) + " " + Co(m, "đa số");
        B b = ChinhRoi(); b.Chu(2.5, 0.3, 0, 65); Sua(b.dq.Doan[0], 100);
        k.Chu("DT-15 sửa tay đoạn đang mang chữ DN65 thành 100 ⇒ năm đoạn kia giữ DN65", MoiThuTu(b, ta), "100/65/65/65/65/65 False");
        b = ChinhRoi(); b.Chu(2.5, 0.3, 0, 65); Xd(b.dq.Doan[0], 80);
        k.Chu("DT-15 XData 80 cho đoạn đang mang chữ DN65 ⇒ năm đoạn kia giữ DN65", MoiThuTu(b, ta), "80/65/65/65/65/65 False");
        // chữ DN65 cách đầu xa đoạn nó 2,5 m, chữ DN100 1,5 m ⇒ ranh giới ở x = 11
        b = ChinhRoi(); b.Chu(2.5, 0.3, 0, 65); b.Chu(18.5, 0.3, 0, 100); k.Chu("DT-15 hai chữ, chưa sửa", MoiThuTu(b, ta), "65/65/65/100/100/100 False");
        Sua(b.dq.Doan[0], 80); k.Chu("DT-15 hai chữ, sửa đoạn đầu thành 80 ⇒ chữ DN65 vẫn lan như trước", MoiThuTu(b, ta), "80/65/65/100/100/100 False");
        b = ChinhRoi(); b.Chu(2.5, 0.3, 0, 65); b.Chu(18.5, 0.3, 0, 100); Sua(b.dq.Doan[1], 125);
        k.Chu("DT-15 sửa đoạn không chữ nằm giữa đường lan ⇒ các đoạn sau như chưa sửa", MoiThuTu(b, ta), "65/125/65/100/100/100 False");
        b = ChinhRoi(); b.dq.Doan.RemoveAll(d => d.X1 == 20); b.dq.Dau.RemoveAll(d => d.X == 20); Sua(b.dq.Doan[0], 100); k.Chu("DT-15 bản vẽ không ghi cỡ ống chính, nhập một đoạn ⇒ đoạn thiếu vẫn lấy theo số nhập, có báo", MoiThuTu(b, ta), "100/100/100/100/100/100 True");
        // cỡ đoán ở nhánh cuối: sửa ống chính thì câu báo còn, sửa chính nhánh thì hết
        Func<MangOng, string> lan = m => Dn(m, 38, 0) + "/" + Dn(m, 40, 2) + "/" + Dn(m, 40, 11) + " " + ChoLan(m);
        b = NhaLan(true, 0, 0); Sua(b.dq.Doan[0], 65); k.Chu("DT-15 sửa ống chính, nhánh cuối chung polyline vẫn mang cỡ đoán ⇒ còn báo", MoiThuTu(b, lan), "65/100/100 (40; 0)");
        b = NhaLan(true, 0, 0); Sua(b.dq.Doan[1], 25); k.Chu("DT-15 nhập cỡ cho nhánh cuối ⇒ hết báo", MoiThuTu(b, lan), "100/25/25 không báo");
        b = new B(); b.Ong(0, 0, 0, 10, 0, 0, "v|7|0"); Sua(b.Ong(0, 10, 0, 10, 6, 0, "v|7|0"), 40); b.Dau(10, 3); b.Dau(10, 6); b.Chu(2, 0.3, 0, 80);
        k.Chu("DT-15 nhập cỡ cho nhánh qua góc ⇒ hết báo lan qua góc", MoiThuTu(b, m => Dn(m, 5, 0) + "/" + Dn(m, 10, 1) + " " + Co(m, "qua góc")), "80/40 False");
        // XData làm chữ của chính ống đó sang ống bên cạnh: không quyết được, phải báo
        b = new B(); Xd(b.Ong(0, 0, 0, 20, 0, 0, "a"), 65); b.Ong(0, 0, 0.6, 20, 0.6, 0, "b"); b.Chu(5, 0.2, 0, 100);
        k.Chu("DT-15 chữ DN100 sát ống XData DN65, máy gán cho ống cách xa hơn ⇒ báo toạ độ", MoiThuTu(b, m => Dn(m, 5, 0) + " " + Co(m, "XData") + Co(m, "(5; 0,2)")), "65 TrueTrue");
    }

    static void SuaDnGiuHinh(ThuKiem k)
    {
        // gộp tờ: tờ họng vẽ lại ống chính lệch 0,25 m, tủ rẽ từ đó
        B b = new B(0, 0); DoanTho d = b.Ong(0, 0, 0, 25, 0, 100, "s"); b.Ong(0, 10, 0, 10, 8, 32, "n"); b.Dau(0, 10, 4); b.Dau(0, 10, 8); b.Ong(1, 0, 0.25, 25, 0.25, 100, "h"); b.Ong(1, 15, 0.25, 15, -5, 50, "t"); b.Tu(1, 15, -5); b.dq.Nguon = new double[] { 0, 0, 0 };
        Func<MangOng, string> tu = m => Dn(m, 5, 0) + " " + SoTp(m, LoaiNut.Hong) + " " + m.NutNguonHong.Count;
        k.Chu("DT-16 hai tờ một tầng, chưa sửa", MoiThuTu(b, tu), "100 1 0"); Sua(d, 65); k.Chu("DT-16 sửa ống chính 100 thành 65 ⇒ hai tờ vẫn gộp, tủ vẫn chung mạng", MoiThuTu(b, tu), "65 1 0");
        // chữ thập: ống nối DN80 cắt ống DN100
        b = new B(); b.Ong(0, 0, 25, 0, 100); b.Ong(0, 10, 25, 10, 100); d = b.Ong(12, 0, 12, 20, 80); b.Dau(12, 20); foreach (int x in new int[] { 15, 18, 21 }) { b.Ong(x, 10, x, 14, 32); b.Dau(x, 14); } b.dq.Nguon = new double[] { 0, 0, 0 };
        Func<MangOng, string> thap = m => Dn(m, 12, 5) + " " + SoTp(m, LoaiNut.DauPhun) + " " + Co(m, "vượt qua");
        k.Chu("DT-16 ống nối DN80 cắt ống DN100, chưa sửa", MoiThuTu(b, thap), "80 4 False"); Sua(d, 50); k.Chu("DT-16 sửa ống nối 80 thành 50 ⇒ vẫn nối tại chỗ cắt", MoiThuTu(b, thap), "50 4 False");
        // chữ không nhảy sang ống bên cạnh
        b = new B(); d = b.Ong(0, 0, 0, 22, 0, 0, "a|1|0"); b.Ong(0, 0, 0.7, 22, 0.7, 0, "b|2|0"); b.Chu(6, 0.25, 0, 100); b.Chu(17, 0.9, 0, 50); foreach (int x in new int[] { 4, 8, 12 }) { b.Ong(0, x, 0.7, x, 6, 32, "n"); b.Dau(x, 6); }
        Func<MangOng, string> hai = m => Dn(m, 5, 0) + " " + Dn(m, 2, 0.7) + "/" + Dn(m, 10, 0.7) + "/" + Dn(m, 20, 0.7);
        k.Chu("DT-16 hai ống song song cách 0,7 m, chưa sửa", MoiThuTu(b, hai), "100 50/50/50"); Sua(d, 65); k.Chu("DT-16 sửa ống y = 0 ⇒ chữ DN100 của nó không sang ống y = 0,7", MoiThuTu(b, hai), "65 50/50/50");
        // trục DN125 hai tầng, tầng ba chỉ có ống xả DN32 lệch 0,1 m: sửa trục còn 40 không được ghép với ống xả
        b = new B(0, 3, 6); for (int t = 0; t < 3; t++) { b.Ong(t, 0, t == 2 ? 0.1 : 0, 5, t == 2 ? 0.1 : 0, t == 2 ? 32 : 125, "a" + t); b.Dung(t, 5, t == 2 ? 0.1 : 0, 0.09); b.dq.OngDung[t].Dn = t == 2 ? 32 : 125; }
        string goc = string.Join(" ", CapDung(b.Mang()).ToArray()); for (int t = 0; t < 2; t++) { b.dq.OngDung[t].DnGoc = 125; b.dq.OngDung[t].Dn = 40; }
        k.Chu("DT-16 sửa DN trục đứng ⇒ không ghép thêm với trục khác cỡ", goc + " | " + string.Join(" ", CapDung(b.Mang()).ToArray()), "0>0 | 0>0");
    }

    static void Ngoai(B b, int tang, double x1, double y1, double x2, double y2) { DoanTho d = b.Ong(tang, x1, y1, x2, y2, 0, "ngoai"); b.dq.Doan.Remove(d); b.dq.DoanNgoai.Add(d); }

    static void ChuHeKhac(ThuKiem k)
    {
        // ống chính y = 0 chữ DN65; ống hệ khác y = yo có chữ DN dn tại (12,5; yc)
        Func<double, double, int, B> nha = delegate(double yo, double yc, int dn) { B c = ChinhRoi(); c.Chu(2.5, 0.3, 0, 65); Ngoai(c, 0, 0, yo, 25, yo); c.Chu(12.5, yc, 0, dn); return c; };
        Func<MangOng, string> ta = m => DnChinh(m) + " " + Co(m, "hệ khác") + Co(m, "(12,5; -0,65)") + Co(m, "không gán cho ống nào");
        foreach (int dn in new int[] { 150, 80 }) k.Chu("DT-17 chữ DN" + dn + " của ống hệ khác sát ống đó hơn ⇒ không gán cho mạng, báo toạ độ", MoiThuTu(nha(-0.9, -0.65, dn), ta), "65/65/65/65/65/65 TrueTrueFalse");
        k.Chu("DT-17 chữ sát ống của mạng hơn ⇒ vẫn của mạng", MoiThuTu(nha(-0.9, -0.3, 50), ta), "65/65/50/50/50/50 FalseFalseFalse");
        k.Chu("DT-17 chữ cách đều ống mạng và ống hệ khác ⇒ không dùng, báo", MoiThuTu(nha(-0.6, -0.3, 150), m => DnChinh(m) + " " + Co(m, "giữa hai ống") + Co(m, "(12,5; -0,3)")), "65/65/65/65/65/65 TrueTrue");
        B b = nha(-0.9, -0.65, 150); b.dq.Chu[1].Goc = DOC; k.Chu("DT-17 chữ không song song với ống nào ⇒ báo không gán", MoiThuTu(b, ta), "65/65/65/65/65/65 FalseTrueTrue");
        // hai tờ một tầng: ống hệ khác và chữ của nó nằm ở tờ phụ
        b = new B(0, 0); b.Ong(0, 0, 0, 20, 0, 0, "s"); b.Dau(0, 20, 0); b.Chu(0, 3, 0.3, 0, 65); b.Ong(1, 0, 0, 20, 0, 0, "s"); Ngoai(b, 1, 0, -0.9, 20, -0.9); b.Chu(1, 12, -0.65, 0, 150); b.dq.Nguon = new double[] { 0, 0, 0 };
        k.Chu("DT-17 ống hệ khác ở tờ gộp vào ⇒ vẫn tranh được chữ", MoiThuTu(b, m => Dn(m, 5, 0) + " " + Co(m, "hệ khác")), "65 True");
        b.dq.DoanLa = b.dq.DoanNgoai; b.dq.DoanNgoai = new List<DoanTho>(); b.dq.Doan[0].X2 = 10; b.Ong(0, 10, 0, 20, 0, 0, "s"); k.Chu("DT-17 … nét lạ ở tờ gộp vào ⇒ chữ vẫn dùng, có báo toạ độ", MoiThuTu(b, m => Dn(m, 13, 0) + " " + Co(m, "nét lạ") + Co(m, "DN150 (12; -0,65")), "150 TrueTrue");
        // chữ của ống hệ khác đứng cạnh ống đứng: không thành cỡ trục
        b = new B(0, 3); for (int t = 0; t < 2; t++) { b.Dung(t, 0, 0, 0.09); b.Ong(t, 0, 0, 0, -9, 80, "a"); } Ngoai(b, 0, 0.6, 0.9, 9, 0.9); b.Chu(0.9, 0.4, 0, 150);
        k.Chu("DT-17 chữ của ống hệ khác cạnh ống đứng ⇒ trục không lấy", MoiThuTu(b, delegate(MangOng m) { DoanMang d = m.Doan.Find(delegate(DoanMang o) { return o.OngDung; }); return d.Dn + d.NguonDn; }), "80lan");
    }

    static void ChuKhongOng(ThuKiem k)
    {
        const string CAU = "không gán cho ống nào";
        // ống chính dọc x = 0, nhánh ngang; chữ DN65 cách ống 0,45 m viết ngang
        Func<double, B> doc = delegate(double goc) { B c = new B(); c.Ong(0, 0, 0, 0, 19, 0, "o|1|0"); for (int i = 0; i < 5; i++) { c.Ong(0, 0, 4 + 3.5 * i, 11, 4 + 3.5 * i, 32, "n"); c.Dau(11, 4 + 3.5 * i); } c.Chu(-0.3, 2, DOC, 100); c.Chu(-0.45, 9.2, goc, 65); c.dq.Nguon = new double[] { 0, 0, 0 }; return c; };
        Func<MangOng, string> ta = m => Dn(m, 0, 1) + "/" + Dn(m, 0, 18) + " " + Co(m, "1 chữ DN " + CAU) + Co(m, "DN65 (-0,45; 9,2)");
        k.Chu("DT-18 chữ viết dọc theo ống ⇒ nhận, không báo", MoiThuTu(doc(DOC), ta), "100/65 FalseFalse");
        k.Chu("DT-18 chữ viết ngang cạnh ống dọc ⇒ báo số chữ, cỡ, toạ độ", MoiThuTu(doc(0), ta), "100/100 TrueTrue");
        foreach (double y in new double[] { 0.9, 0.97, 1.9, 2.1 })
        {
            B b = ChinhRoi(); b.Chu(2.5, 0.3, 0, 100); b.Chu(9.5, -y, 0, 65);
            k.Chu("DT-18 chữ DN65 cách ống " + y + " m", MoiThuTu(b, m => Dn(m, 18, 0) + " " + Co(m, CAU)), y < 0.95 ? "65 False" : y < 2 ? "100 True" : "100 False");
        }
        B a = ChinhRoi(); a.Chu(2.5, 0.3, 0, 100); a.Chu(9.5, -1.2, 0, 100); k.Chu("DT-18 chữ không gán mà ống gần nhất đã đúng cỡ đó ⇒ không báo", MoiThuTu(a, m => Dn(m, 18, 0) + " " + Co(m, CAU)), "100 False");
        a = new B(); a.Ong(0, 0, 10, 0, 0); a.Ong(0, 1.8, 10, 1.8, 0); a.Chu(5, 0.9, 0, 50); k.Chu("DT-18 chữ cách 0,9 m giữa hai ống ⇒ không đoán, có báo", MoiThuTu(a, m => Dn(m, 5, 0) + "/" + Dn(m, 5, 1.8) + " " + (Co(m, CAU) || Co(m, "giữa hai ống"))), "0/0 True");
        a = new B(0, 3); for (int t = 0; t < 2; t++) { a.Dung(t, 0, 0, 0.09); a.Ong(t, 0, 0, 0, -9, 80, "a"); } a.Chu(0.5, 0.5, 0, 65);
        k.Chu("DT-18 chữ đã dùng làm cỡ ống đứng ⇒ không báo", MoiThuTu(a, m => m.Doan.Find(delegate(DoanMang o) { return o.OngDung; }).Dn + " " + Co(m, CAU)), "65 False");
    }

    static void MuiNutTe(ThuKiem k)
    {
        // chữ ở đầu mũi chỉ (không hướng) bắt đúng nút tê; ống chính và nhánh cùng kiểu nét, không cỡ ở layer. dai: ống chính đi quá nhánh cuối 1 m, hoặc hết đúng ở nhánh cuối
        Func<double, bool, bool, B> nha = delegate(double dai, bool chuNhanh, bool chuTe) { B c = new B(); c.Ong(0, 0, 0, dai, 0, 0, "v|7|0"); for (int i = 0; i < 7; i++) { double x = 3 + 3.5 * i; c.Ong(0, x, 0, x, 6, 0, "v|7|0"); c.Dau(x, 3); c.Dau(x, 6); if (chuNhanh && (chuTe || i != 1)) c.Chu(x, 4.1, double.NaN, 32); } c.dq.Nguon = new double[] { 0, 0, 0 }; return c; };
        Func<MangOng, string> ta = m => Dn(m, 1, 0) + "/" + Dn(m, 23, 0) + " " + Dn(m, 6.5, 1) + "/" + Dn(m, 24, 1) + " " + Co(m, "giữa hai ống") + Co(m, "chỗ ống rẽ");
        foreach (double dai in new double[] { 25, 24 }) { B b = nha(dai, true, true); b.Chu(6.5, 0, double.NaN, 100); k.Chu("DT-19 mũi DN100 vào nút tê, nhánh có chữ DN32 ⇒ của ống chính (ống chính " + dai + " m)", MoiThuTu(b, ta), "100/100 32/32 FalseFalse"); }
        B a = nha(25, true, true); a.dq.Chu.RemoveAll(c => c.X == 6.5); a.Chu(1.5, 0.3, 0, 100); a.Chu(6.5, 0, double.NaN, 32); k.Chu("DT-19 mũi DN32 vào nút tê, ống chính có chữ DN100 ⇒ của nhánh, có báo vì cũng có thể là chỗ ống chính đổi cỡ", MoiThuTu(a, ta), "100/100 32/32 FalseTrue");
        a = nha(25, false, false); a.Chu(6.5, 0, double.NaN, 100); k.Chu("DT-19 không ống nào có chữ riêng ⇒ vẫn không đoán, có báo", MoiThuTu(a, ta), "0/0 0/0 TrueFalse");
        a = nha(25, true, false); a.Chu(6.5, 0, double.NaN, 100); k.Chu("DT-19 nhánh tại nút tê không có chữ ⇒ không đoán, có báo", MoiThuTu(a, m => Dn(m, 6.5, 1) + " " + Co(m, "giữa hai ống")), "32 True");
    }

    static void NhanhLanNguoc(ThuKiem k)
    {
        const string NGUOC = "lan ngược sang ống chính";
        Func<MangOng, string> ta = m => Dn(m, 2, 0) + "/" + Dn(m, 22, 0) + "/" + Dn(m, 38, 0) + "/" + Dn(m, 40, 2) + "/" + Dn(m, 40, 11) + " " + ChoLan(m) + " " + Co(m, NGUOC);
        foreach (int dn in new int[] { 80, 50, 25 })
            foreach (double v in new double[] { 0, 0.5 })
                foreach (double y in new double[] { 1.5, 7.5 }) { B b = NhaLan(true, v, 0); b.Chu(39.7, y, DOC, dn); k.Chu("DT-20 nhánh cuối chung polyline ghi DN" + dn + " tại y = " + y + (v > 0 ? ", góc vát" : "") + " ⇒ ống chính giữ DN100", MoiThuTu(b, ta), "100/100/100/" + dn + "/" + dn + " không báo False"); }
        B a = NhaLan(true, 0, 0); a.Ong(0, 40, 0, 40, -6, 0, "v|7|0"); a.Dau(40, -6); a.Chu(39.7, -2, DOC, 25); a.Chu(39.7, 1.5, DOC, 50);
        k.Chu("DT-20 polyline rẽ vào nhánh ở tê cuối, nhánh ghi DN50 ⇒ ống chính giữ DN100", MoiThuTu(a, ta), "100/100/100/50/50 không báo False");
        a = NhaLan(true, 0, 1); a.Chu(39.7, 1.5, DOC, 50); k.Chu("DT-20 nhánh cuối có ống rẽ ngắn tới đầu phun", MoiThuTu(a, ta), "100/100/100/50/50 không báo False");
        // ống chính không ghi cỡ ở đâu: vẫn lan như cũ, nhưng phải báo chỗ
        a = NhaLan(true, 0, 0); a.dq.Chu.RemoveAll(c => c.Chu == "DN100"); a.Chu(39.7, 1.5, DOC, 65); k.Chu("DT-20 ống chính không ghi cỡ ⇒ lấy cỡ của cạnh sau, báo toạ độ góc", MoiThuTu(a, m => Dn(m, 2, 0) + "/" + Dn(m, 38, 0) + " " + Co(m, NGUOC) + Co(m, "(40; 0)")), "65/65 TrueTrue");
    }

    // bản vẽ không ghi cỡ ống cấp / ống chính, người dùng nhập ở thẻ Đoạn ống: nguồn, chỗ nối tầng chọn theo số nhập
    static void NguonThieuCo(ThuKiem k)
    {
        // ống cấp 60 m không ghi cỡ, nối vào ống chính layer DN80
        B b = new B(); Sua(b.Ong(0, 10, -60, 10, 0, 0, "cap|5|0"), 100); b.Ong(0, 1.5, 0, 24.5, 0, 80, "o|1|0");
        for (int i = 0; i < 8; i++) { double x = 1.5 + 3 * i; b.Ong(0, x, 0, x, 12, 32, "n|3|0"); for (int j = 1; j <= 4; j++) b.Dau(x, 3 * j); }
        k.Chu("DT-21 ống cấp không ghi cỡ, nhập DN100 ⇒ nguồn ở đầu ống cấp", MoiThuTu(b, Ng), "10;-60"); double tu = Pb(b); b.dq.Nguon = new double[] { 10, -60, 0 };
        k.So("DT-21 … PB tự chọn nguồn = PB bấm nguồn ở đầu ống cấp", tu, Pb(b), 1e-9); k.So("DT-21 … PB 32,889 m", tu, 0.32889, 1e-5);
        // hai tầng, ống chính tầng 2 không ghi cỡ, tầng nối tự động
        b = new B(0, 4); b.Ong(0, 0, 0, 20, 0, 100, "a"); b.Dau(0, 20, 0); b.dq.Nguon = new double[] { 0, 0, 0 }; Sua(b.Ong(1, 0.5, 0, 20, 0, 0, "c|1|0"), 100); b.Dau(1, 20, 0);
        b.Ong(1, 1.5, 0, 1.5, 2.2, 32, "n|3|0"); b.Dau(1, 1.5, 2); b.Ong(1, 8, 0, 8, 6, 32, "n|3|0"); b.Dau(1, 8, 3); b.Dau(1, 8, 6);
        k.Chu("DT-21 ống chính tầng 2 không ghi cỡ, nhập DN100 ⇒ ống đứng DN100 nối đầu ống chính, không nối cuối nhánh", MoiThuTu(b, m => { DoanMang d = m.Doan.Find(o => o.OngDung); return d == null ? "-" : "DN" + d.Dn + " L=" + So(d.L); }), "DN100 L=4.5"); k.So("DT-21 … PB 14,274 m", Pb(b), 0.14274, 1e-5);
    }

    // chữ cách đều hai ống mà ống lớn đã ghi hai cỡ: không dồn chữ sang ống chưa ghi cỡ rồi im lặng
    static void ChuDeuHaiOng(ThuKiem k)
    {
        foreach (bool lon in new bool[] { true, false })
        {
            B b = new B(); b.Ong(0, 0, 0, 25, 0, 0, "o|1|0"); b.dq.Nguon = new double[] { 0, 0, 0 };
            for (int i = 0; i < 8; i++) { double x = 3 + 2 * i; b.Ong(0, x, 0, x, 12, 0, "n" + i + "|3|0"); if (x != 17) b.Chu(x - 0.3, 4.1, DOC, 32); for (int j = 1; j <= 4; j++) b.Dau(x, 3 * j); }
            if (lon) b.Chu(1.5, 0.3, 0, 100); b.Chu(22, 0.3, 0, 65); b.Chu(17, 0, double.NaN, 100);
            k.Chu("DT-22 mũi DN100 vào nút tê, ống chính ghi " + (lon ? "DN100 và DN65" : "DN65") + ", nhánh không ghi ⇒ nhánh không thành DN100, báo toạ độ", MoiThuTu(b, m => (Dn(m, 17, 2) == 100) + " " + Co(m, "giữa hai ống") + Co(m, "DN100 (17; 0)")), "False TrueTrue");
        }
        // hai ống song song cách 0,6 m, chữ DN100 đứng giữa; ống dưới ghi DN100 và DN65, ống trên không ghi
        B c = new B(); c.Ong(0, 0, 0, 30, 0, 0, "o|1|0"); c.Ong(0, 10, 0, 10, 0.6, 0, "p|2|0"); c.Ong(0, 10, 0.6, 28, 0.6, 0, "p|2|0"); c.dq.Nguon = new double[] { 0, 0, 0 };
        for (int i = 0; i < 6; i++) { double x = 12 + 3 * i; c.Ong(0, x, 0.6, x, 12, 32, "n|3|0"); c.Ong(0, x, 0, x, -12, 32, "n|3|0"); for (int j = 1; j <= 4; j++) { c.Dau(x, 3 * j); c.Dau(x, -3 * j); } }
        c.Chu(2, -0.3, 0, 100); c.Chu(29, -0.3, 0, 65); c.Chu(20, 0.3, 0, 100);
        k.Chu("DT-22 chữ DN100 đứng giữa hai ống song song ⇒ ống trên không thành DN100, báo toạ độ", MoiThuTu(c, m => (Dn(m, 20.5, 0.6) == 100) + " " + Co(m, "giữa hai ống") + Co(m, "DN100 (20; 0,3)")), "False TrueTrue");
    }

    static void SuaNgauNhien(ThuKiem k)
    {
        // sửa tay một ống bất kỳ còn trong mạng ngẫu nhiên (thẻ Đoạn ống chỉ có các ống này): cùng số đoạn, đoạn khác đã có cỡ thì cỡ không đổi (ống đứng đoán theo ống nối thì được đổi theo)
        int loi = 0; string dau = "";
        for (int hat = 0; hat < 400; hat++)
        {
            Random r = new Random(hat); B b = NgauNhien(r); MangOng m = b.Mang(); List<DoanTho> co = b.dq.Doan.FindAll(o => m.Doan.Exists(x => x.Khoa == o.Khoa)); DoanTho d = co[r.Next(co.Count)]; int[] CO = { 25, 50, 80, 150 }; int dn = CO[r.Next(4)]; Sua(d, dn); MangOng s = b.Mang(); string sai = m.Doan.Count != s.Doan.Count ? "số đoạn " + m.Doan.Count + " thành " + s.Doan.Count : "";
            for (int i = 0; sai == "" && i < m.Doan.Count; i++) if (!m.Doan[i].OngDung && s.Doan[i].NguonDn != "nhap" && m.Doan[i].Dn > 0 && (m.Doan[i].Tu != s.Doan[i].Tu || m.Doan[i].Toi != s.Doan[i].Toi || m.Doan[i].Dn != s.Doan[i].Dn)) sai = "đoạn " + m.Doan[i].Khoa + " DN" + m.Doan[i].Dn + " thành DN" + s.Doan[i].Dn;
            if (sai != "" && ++loi <= 3) dau += " | hạt " + hat + " sửa " + d.Khoa + " thành " + dn + ": " + sai;
        }
        k.Dung("DT-15 ngẫu nhiên 400 mạng: sửa một ống ⇒ mọi đoạn khác giữ cỡ, giữ hình", loi == 0, loi + " khác" + dau);
    }
}
