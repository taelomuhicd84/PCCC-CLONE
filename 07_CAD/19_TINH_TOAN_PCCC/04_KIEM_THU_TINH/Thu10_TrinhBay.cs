// Thử bảng hồ sơ + đổi tên nút (TrinhBayTl.DatTenNut, BANG_HO_SO) + thứ tự thuyết minh HTML, trên mạng tổng hợp.
using System;
using System.Collections.Generic;
using System.Globalization;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class Thu10_TrinhBay
{
    public static void Chay(ThuKiem k) { Cut(k); ApHang(k); Vong(k); Cung(k); HongRieng(k); ChiHong(k); NguonAo(k); Html(k); VungKhac(k); ApTheoBomChon(k); BeChiHong(k); DienTichThuc(k); BomBeChon(k); CanCuTheoBang(k); DauTrenVong(k); HongTrongNhanh(k); DuongQuyetDinh(k); TenHaiLan(k); HaiMachHong(k); NuocTaiNguon(k); }

    static int dem;
    static void Ong(DuLieuQuet q, double x1, double y1, double x2, double y2, int dn)
    {
        DoanTho d = new DoanTho(); d.Khoa = "H" + (++dem) + "#0"; d.X1 = x1; d.Y1 = y1; d.X2 = x2; d.Y2 = y2; d.Dn = dn; d.NguonDn = "xdata"; q.Doan.Add(d);
    }
    // nhánh đầu phun từ trục (x, 0) theo hướng u: các đầu cách trục y[i], ống nhỏ dần ra xa
    static void Nhanh(DuLieuQuet q, double x, int u, double[] y, int[] dn)
    {
        double y0 = 0;
        for (int i = 0; i < y.Length; i++)
        {
            Ong(q, x, u * y0, x, u * y[i], dn[i]);
            DauTho d = new DauTho(); d.Handle = "D" + (++dem); d.X = x; d.Y = u * y[i]; q.Dau.Add(d); y0 = y[i];
        }
    }
    // như tờ mẫu: nhánh I (A) hai phía 4 + 1 đầu, nhánh II (B), III (C) một phía; trục DN80
    static DuLieuQuet BaNhanh()
    {
        DuLieuQuet q = new DuLieuQuet(); TangQuet t = new TangQuet(); t.Ten = "1"; t.CaoOng = 6; q.Tang.Add(t);
        double[] y = { 1.1, 4.1, 7.1, 10.1 }; int[] dn = { 40, 32, 25, 25 };
        Nhanh(q, 9, 1, y, dn); Nhanh(q, 6, 1, y, dn); Nhanh(q, 3, 1, y, dn);
        Nhanh(q, 9, -1, new double[] { 2 }, new int[] { 25 });
        Ong(q, 9, 0, 6, 0, 80); Ong(q, 6, 0, 3, 0, 80);
        return q;
    }
    static DauVaoMang Dv()
    {
        DauVaoMang dv = new DauVaoMang();
        dv.Nhom = "2"; dv.I = 0.12; dv.Qmin = 10; dv.Smin = 60; dv.TPhut = 60; dv.LMax = 4; dv.KMacDinh = 6.0784; dv.Q1 = 1.2; dv.SoTruc = 2;
        dv.VeBom.Add(Ve(125, 51.5, false)); dv.VeBom.Add(Ve(125, 3.15, true));
        return dv;
    }
    static DoanVeBom Ve(int dn, double l, bool caQ) { DoanVeBom v = new DoanVeBom(); v.Dn = dn; v.L = l; v.CaQ = caQ; return v; }
    static HongTl Hong(bool rieng) { HongTl h = new HongTl(); h.Rieng = rieng; h.SoTia = 2; h.QTia = 2.6; h.PLang = 0.21; h.CaoTia = 12; h.CaoTiaMin = 6; return h; }
    static void Tu(DuLieuQuet q, double x, double y) { HongTho h = new HongTho(); h.Handle = "T" + (++dem); h.X = x; h.Y = y; q.Hong.Add(h); }

    static List<double[]> Khung(double x1, double y1, double x2, double y2) { return new List<double[]> { new double[] { x1, y1 }, new double[] { x2, y1 }, new double[] { x2, y2 }, new double[] { x1, y2 } }; }
    static KetQuaMang Tinh(DuLieuQuet q, DauVaoMang dv, out MangOng m, List<double[]> vung = null)
    {
        dv.CachVung = "DaGiac"; dv.DaGiac = vung ?? Khung(1, -3, 11, 11);
        m = DungDoThi.Dung(q, dv);
        KetQuaMang kq = GiaiMang.Giai(m, dv);
        if (kq.Loi.Count > 0) throw new Exception(kq.Loi[0]);
        TrinhBayTl.DatTenNut(m, kq); TrinhBayTl.DienSo(kq, m, dv, null);
        return kq;
    }
    static BangKq Bang(KetQuaMang kq, int i) { return kq.So.Bang.Find(delegate(BangKq b) { return b.Ten == TrinhBayTl.BANG_HO_SO[i]; }); }
    static string Cot(BangKq b, int c, string noi) { List<string> l = new List<string>(); foreach (string[] h in b.Hang) if (h.Length > c && (c > 0 || h[c] != "") && h.Length == b.Cot.Length) l.Add(h[c]); return string.Join(noi, l.ToArray()); }
    static string Het(BangKq b) { List<string> l = new List<string>(); foreach (string[] h in b.Hang) l.Add(string.Join("|", h)); return string.Join("\n", l.ToArray()); }
    static string DongQ1(KetQuaMang kq) { return string.Join("\n", new List<string>((string.Join("\n", kq.So.Bang.ConvertAll(x => Het(x)).ToArray()) + "\n" + string.Join("\n", kq.So.Buoc.ConvertAll(x => x.CongThuc + "|" + x.ThaySo + "|" + x.CanCu).ToArray())).Split('\n')).FindAll(x => x.Contains("q1")).ToArray()); }
    static string Gia(BangKq b, string ky) { foreach (string[] h in b.Hang) if (h[1] == ky) return h[2]; return ""; }
    static double So(string s) { return double.Parse(s.Replace(".", "").Replace(',', '.'), CultureInfo.InvariantCulture); }
    static double SauBang(string s, string ten) { foreach (string x in s.Split('\n')) if (x.StartsWith(ten + " = ")) return So(x.Substring(ten.Length + 3)); return double.NaN; }
    // ô mở đầu bằng "=" là công thức của Table trong AutoCAD: hiện "####"
    static bool Sach(KetQuaMang kq) { for (int i = 0; i < 4; i++) { string s = Het(Bang(kq, i)); if (s.Contains("NaN") || s.Contains("—") || s.Contains("[KBT") || s.Contains("|=") || s.StartsWith("=") || s.Contains("\n=")) return false; } return true; }

    static void Cut(ThuKiem k)
    {
        DuLieuQuet q = BaNhanh(); Ong(q, 3, 0, 0, 0, 100); q.Nguon = new double[] { 0, 0, 0 }; MangOng m;
        KetQuaMang kq = Tinh(q, Dv(), out m); BangKq b = Bang(kq, 1);
        k.Chu("TB đoạn theo khuôn hồ sơ", Cot(b, 1, " "), "1-2 2-3 3-4 4-A A-B B-C C-D D-E E-F");
        k.Chu("TB số La Mã của nhánh, ống cấp, về bơm", Cot(b, 0, " "), "I II III Ống cấp Về bơm");
        k.Chu("TB số đầu phun cộng dồn, cuối = N", Cot(b, 3, " "), "1 2 3 4 5 9 13 13 13");
        HashSet<string> ten = new HashSet<string>(); bool rieng = true, dongBo = true;
        foreach (KqNut n in kq.Nut) { rieng &= ten.Add(n.Nhan); dongBo &= m.Nut[n.Nut].Nhan == n.Nhan; }
        foreach (KqDoan d in kq.Doan) if (d.Doan >= 0) dongBo &= m.Doan[d.Doan].Nhan == d.Nhan && ten.Contains(d.Nhan.Split('-')[0]) && ten.Contains(d.Nhan.Split('-')[1]);
        k.Dung("TB tên nút không trùng; kq và mạng cùng một bộ tên", rieng && dongBo);
        k.Chu("TB đầu chủ đạo là nút 1", m.Nut[kq.DauChuDao].Nhan, "1");

        // áp nối tiếp qua từng dòng, P cuối = P_J; Q²·L/(100·K_T) tính lại từ số IN trên bảng
        double p = kq.P1; string loi = "";
        foreach (string[] h in b.Hang)
        {
            if (h.Length < b.Cot.Length) continue;
            string xa = h[1].Split('-')[0], gan = h[1].Split('-')[1]; double dp = SauBang(h[9], "P" + h[1]), Q = SauBang(h[2], "Q" + h[1]), dau = SauBang(h[9], "P" + xa);
            if (Math.Abs(dau - p) > 2e-5 || Math.Abs(dp - Q * Q * So(h[7]) / 100 / So(h[8])) > 3e-5) loi += h[1] + " ";
            p = dau + dp; double c = SauBang(h[9], "P" + gan); if (!double.IsNaN(c)) p = c;
        }
        k.Chu("TB áp nối tiếp, ΔP tính lại từ số in khớp", loi, "");
        k.SoTuyetDoi("TB P cuối bảng = P_J", p, kq.PJ, 1e-5);

        string s = Het(b); KqNut A = kq.Nut.Find(delegate(KqNut n) { return n.Nhan == "A"; }); double qI = kq.Doan.Find(delegate(KqDoan d) { return d.Nhan == "A-B"; }).Q;
        k.Chua("TB cân bằng nút A", s, "Cân bằng lưu lượng tại nút A: áp suất PA = " + SoVn.Viet(A.P, 5) + " MPa");
        k.Chua("TB nhánh I cộng phía bên kia", s, "phía bên kia"); k.Chua("TB đặc tính nhánh I", s, "Bp1 = QI²/PA = " + SoVn.Viet(qI * qI / A.P, 3));
        k.Chua("TB nhánh II", s, "Bp2"); k.Chua("TB nhánh III", s, "Bp3"); k.Dung("TB không có nhánh IV", !s.Contains("Bp4"));
        k.Chua("TB về bơm nửa Q", s, "½ Q (2 trục)"); k.Chua("TB ống góp cả Q", s, "cả Q");
        bool thongTin = true; int thuTu = 0;
        for (int i = 0; i < 4; i++) { if (kq.So.Bang[i].Ten == TrinhBayTl.BANG_HO_SO[i] && kq.So.Bang[i].HoSo) thuTu++; foreach (MucDat u in kq.So.Bang[i].MucHang) thongTin &= u == MucDat.ThongTin; }
        k.Dung("TB bốn bảng hồ sơ đứng đầu, đúng thứ tự, không tô màu", thuTu == 4 && thongTin); k.Dung("TB không ô rỗng / mã nội bộ", Sach(kq));
        k.Dung("TB K kèm gpm/psi^0,5", Het(Bang(kq, 0)).Contains("8 gpm/psi^0,5"), Het(Bang(kq, 0)));
        k.Chu("TB P_B", Gia(Bang(kq, 2), "P_B"), SoVn.Viet(kq.PB, 4));
        BomChon c1 = TrinhBayTl.ChonBom(kq, Dv()); k.Chua("TB bơm chọn", Het(Bang(kq, 2)), "Q = " + SoVn.VietGon(c1.Q, 2) + " l/s (" + SoVn.VietGon(c1.Q * 3.6, 2) + " m³/h); H = " + SoVn.VietGon(c1.H, 1) + " m");
        k.Chua("TB bể", Het(Bang(kq, 3)), SoVn.Viet(kq.WBe, 2));

        k.Chua("TB Q bơm = lớn hơn của Qtt, QBmin", Het(Bang(kq, 2)), "Trị số lớn hơn của Qtt, QBmin");
        kq.Qbom += 5; TrinhBayTl.DienSo(kq, m, Dv(), null); k.Chua("TB Q bơm lấy của vùng khác thì nói rõ", Het(Bang(kq, 2)), "Phương án vùng tính khác cần lưu lượng lớn hơn");

        // gọi lại: tên không đổi; câu so phương án đổi số nút theo
        DauVaoMang dv = Dv(); m = DungDoThi.Dung(q, dv); dv.CachVung = "DaGiac"; dv.DaGiac = new List<double[]> { new double[] { 1, -3 }, new double[] { 11, -3 }, new double[] { 11, 11 }, new double[] { 1, 11 } };
        kq = GiaiMang.Giai(m, dv); int nA = -1; foreach (NutMang n in m.Nut) if (Math.Abs(n.X - 9) + Math.Abs(n.Y) < 1e-6) nA = n.Id;
        kq.PhuongAnDauChuDao.Add("Nút n = nút " + m.Nut[nA].Nhan + ": PB = 0,3"); TrinhBayTl.DatTenNut(m, kq);
        k.Chu("TB câu so phương án theo tên mới", kq.PhuongAnDauChuDao[kq.PhuongAnDauChuDao.Count - 1], "Nút n = nút A: PB = 0,3");
        string t1 = string.Join(" ", kq.Nut.ConvertAll(delegate(KqNut n) { return n.Nhan; }).ToArray()) + string.Join(" ", kq.Doan.ConvertAll(delegate(KqDoan d) { return d.Nhan; }).ToArray());
        TrinhBayTl.DatTenNut(m, kq);
        k.Chu("TB đặt tên hai lần như một", string.Join(" ", kq.Nut.ConvertAll(delegate(KqNut n) { return n.Nhan; }).ToArray()) + string.Join(" ", kq.Doan.ConvertAll(delegate(KqDoan d) { return d.Nhan; }).ToArray()), t1);
    }

    // áp đầu chủ đạo dưới mức hãng: K7 chỉ q1 cần nhập; nhập đúng số ấy thì đạt
    static void ApHang(ThuKiem k)
    {
        DuLieuQuet q = BaNhanh(); Ong(q, 3, 0, 0, 0, 100); q.Nguon = new double[] { 0, 0, 0 }; MangOng m; DauVaoMang dv = Dv(); dv.PMinHang = 0.1;
        PhepKiem a = Tinh(q, dv, out m).So.Kiem.Find(x => x.Ten.StartsWith("K7 ")); System.Text.RegularExpressions.Match so = System.Text.RegularExpressions.Regex.Match(a.GiaTri, "q1 ≥ ([0-9,]+) l/s");
        k.Dung("TB K7 thiếu áp hãng ⇒ cảnh báo có q1 cần nhập", a.Muc == MucDat.CanhBao && so.Success, a.GiaTri);
        dv.Q1 = So(so.Groups[1].Value); PhepKiem b = Tinh(q, dv, out m).So.Kiem.Find(x => x.Ten.StartsWith("K7 "));
        k.Dung("TB K7 nhập q1 ấy ⇒ đạt", b.Muc == MucDat.Dat && !b.GiaTri.Contains("nhập q1"), b.GiaTri);
        // q1 do máy nâng: thuyết minh không được ghi là người thiết kế chọn
        string tay = DongQ1(Tinh(q, dv, out m)); dv.Q1May = true; string may = DongQ1(Tinh(q, dv, out m));
        k.Dung("TB q1 máy nâng ghi đúng nguồn, q1 nhập tay giữ câu cũ", tay.Contains("Người thiết kế chọn") && tay.Contains("người dùng nhập") && !may.Contains("Người thiết kế chọn") && !may.Contains("người dùng nhập") && !may.Contains("q1 nhập") && may.Contains("Áp suất tối thiểu 0,1 MPa của đầu phun"), may);
    }

    // trục cấp vào vòng, tủ họng chung mạch gần nguồn
    static void Vong(ThuKiem k)
    {
        DuLieuQuet q = BaNhanh(); MangOng m;
        Ong(q, 3, 0, 0, 0, 80); Ong(q, 0, 0, 0, 20, 100); Ong(q, 0, 20, -20, 20, 100); Ong(q, 0, 0, 0, -10, 100); Ong(q, 0, -10, -20, -10, 100); Ong(q, -20, -10, -20, 20, 100); Ong(q, -20, 5, -25, 5, 100);
        Ong(q, -22, 5, -22, 8, 50); Tu(q, -22, 8); q.Nguon = new double[] { -25, 5, 0 };
        DauVaoMang dv = Dv(); dv.Hong = Hong(false); KetQuaMang kq = Tinh(q, dv, out m); string s = Het(Bang(kq, 1)), r = Het(Bang(kq, 2));
        k.Chua("TB vòng chia 2", s, "Do mạng vòng nên lưu lượng chia 2"); k.Chua("TB hai nửa gặp lại", s, "Hai nửa vòng gặp nhau"); k.Chua("TB họng nhập trên đường cấp", s, "họng nước vách tường QVT = 5,200 l/s");
        string[] cd = Cot(Bang(kq, 1), 3, " ").Split(' '); k.Chu("TB vòng: đủ N đầu", cd[cd.Length - 1], kq.N.ToString());
        k.Chua("TB lăng, cuộn vòi", Het(Bang(kq, 0)), "P_LP + P_HR|0,2100 + 0,0162"); k.Chua("TB cột áp hai đường", r, "gồm lăng + cuộn vòi 0,2262 MPa"); k.Chua("TB đường quyết định", r, kq.HongThang ? "đường họng quyết định" : "đường đầu phun quyết định");
        k.Chu("TB không cộng áp lăng vào đường đầu phun", Gia(Bang(kq, 2), "P_B"), SoVn.Viet(Math.Max(kq.PBSp, kq.PBHong), 4)); k.Dung("TB vòng: không ô rỗng", Sach(kq));
        double v = 0; foreach (string[] h in Bang(kq, 3).Hang) if (h[0].StartsWith("I")) v += So(h[3]); k.SoTuyetDoi("TB bể = họng + ngoài + sprinkler", v, kq.WBe, 0.02);
    }

    // ba nhánh rẽ thẳng từ ống của vòng: đường chủ đạo đi hết cung tới nút n rồi quay lại trên chính cung đó khi đi nửa vòng
    static KetQuaMang TinhCung(int dnGiua, out MangOng m)
    {
        DuLieuQuet q = new DuLieuQuet(); TangQuet t = new TangQuet(); t.Ten = "1"; t.CaoOng = 6; q.Tang.Add(t); double[] y = { 1.1, 4.1, 7.1 }; int[] dn = { 40, 32, 25 };
        Nhanh(q, 9, 1, y, dn); Nhanh(q, 6, 1, new double[] { 1.1, 4.1, 7.1, 10.1 }, new int[] { 40, 32, 25, 25 }); Nhanh(q, 3, 1, y, dn); Ong(q, 9, 0, 6, 0, 80); Ong(q, 6, 0, 3, 0, dnGiua);
        Ong(q, 3, 0, -10, 0, 80); Ong(q, -10, 0, -10, -30, 80); Ong(q, -10, -30, 30, -30, 80); Ong(q, 30, -30, 30, 0, 65); Ong(q, 30, 0, 9, 0, 80); Ong(q, -5, -30, -5, -35, 80); q.Nguon = new double[] { -5, -35, 0 };
        return Tinh(q, Dv(), out m);
    }
    static void Cung(ThuKiem k)
    {
        MangOng m; KetQuaMang kq = TinhCung(80, out m); BangKq b = Bang(kq, 1); string[] cd = Cot(b, 3, " ").Split(' '); string s = Het(b);
        k.Dung("TB cung: có hai lần đi qua cùng nút", kq.CachGiai == "b212" && kq.Doan.Exists(delegate(KqDoan d) { return d.Nhan.EndsWith("/2"); }), kq.CachGiai);
        k.Chu("TB cung: đủ N đầu", cd[cd.Length - 1], kq.N.ToString()); k.Chua("TB cung: nước từ phía kia của ống chính không tính vào nhánh", s, "phía kia của ống chính");
        HashSet<string> chu = new HashSet<string>(); foreach (KqNut n in kq.Nut) if (char.IsLetter(n.Nhan[0])) chu.Add(n.Nhan);
        bool lien = true; for (int i = 0; i < chu.Count; i++) lien &= chu.Contains(((char)('A' + i)).ToString());
        k.Dung("TB cung: chữ cái liên tục", lien, string.Join(" ", new List<string>(chu).ToArray()));

        // cung đổi cỡ giữa chừng: bảng dừng ở nút đã qua, áp ở đó khác lần trước
        kq = TinhCung(65, out m); b = Bang(kq, 1); Dictionary<string, string> ap = new Dictionary<string, string>(); string lech = "";
        foreach (string[] h in b.Hang) foreach (string o in h) foreach (string x in o.Split('\n'))
                {
                    string[] c = x.Split(new string[] { " = " }, StringSplitOptions.None); string cu;
                    if (c.Length != 2 || c[0][0] != 'P' || c[0].Contains("-")) continue;
                    if (ap.TryGetValue(c[0], out cu) && cu != c[1]) lech += c[0] + ": " + cu + " / " + c[1] + "; "; ap[c[0]] = c[1];
                }
        k.Dung("TB cung: nút đi qua lần hai có dấu ', một tên một áp suất", lech == "" && Het(b).Contains("' = "), lech);
    }

    static void HongRieng(ThuKiem k)
    {
        DuLieuQuet q = BaNhanh(); Ong(q, 3, 0, 0, 0, 100); q.Nguon = new double[] { 0, 0, 0 }; MangOng m;
        Ong(q, 0, -20, 30, -20, 65); Tu(q, 30, -20); q.NguonHong = new double[] { 0, -20, 0 };
        DauVaoMang dv = Dv(); dv.Hong = Hong(true); KetQuaMang kq = Tinh(q, dv, out m);
        k.Dung("TB họng riêng có PB_VT", !double.IsNaN(kq.PBVt)); k.Chua("TB họng riêng: in PB_VT", Het(Bang(kq, 2)), SoVn.Viet(kq.PBVt, 4)); k.Dung("TB họng riêng: không ô rỗng", Sach(kq));
    }

    // mạng chỉ có tủ: kết quả dựng tay (bộ giải điền các số đường họng như khi họng quyết định)
    static void ChiHong(ThuKiem k)
    {
        MangOng m = new MangOng(); KetQuaMang kq = new KetQuaMang(); kq.ChiHong = true; kq.CachGiai = "cay";
        LoaiNut[] loai = { LoaiNut.Hong, LoaiNut.Thuong, LoaiNut.Nguon };
        for (int i = 0; i < 3; i++)
        {
            NutMang n = new NutMang(); n.Id = i; n.X = 10 * i; n.Z = 1.2; n.Loai = loai[i]; n.Handle = i == 0 ? "T9" : ""; m.Nut.Add(n);
            KqNut a = new KqNut(); a.Nut = i; a.Nhan = (i + 1).ToString(); a.Loai = loai[i]; a.Z = 1.2; a.P = 0.24 + 0.01 * i; kq.Nut.Add(a);
            if (i == 0) continue;
            DoanMang d = new DoanMang(); d.Id = i - 1; d.Tu = i - 1; d.Toi = i; d.Dn = i == 1 ? 50 : 65; d.L = 10; m.Doan.Add(d); m.Nut[i - 1].Ke.Add(i - 1); m.Nut[i].Ke.Add(i - 1);
            KqDoan c = new KqDoan(); c.Doan = i - 1; c.Nhan = i + "-" + (i + 1); c.Dn = d.Dn; c.D = 54; c.L = 10; c.Kt = 135; c.Q = 5.2; c.V = 2.27; c.DeltaP = 0.01; c.PDau = 0.23 + 0.01 * i; c.PCuoi = c.PDau + 0.01; kq.Doan.Add(c);
        }
        m.NutNguon = 2; kq.DauChuDao = -1; kq.TuHong = 0; kq.HongThang = true; kq.QVT = 5.2; kq.PVT = 0.24; kq.PNguon = kq.PJ = 0.26; kq.PDD1 = 0.02; kq.PCB = 0.004; kq.Z = 0.012; kq.PB = kq.PBVt = 0.276; kq.PB_m = 27.6; kq.Qbom = 5.2; kq.WBe = 18.72; kq.VMax = 2.27;
        kq.P1 = kq.Q1 = kq.K1 = kq.Stt = kq.Omega = kq.Itb = kq.Qct = kq.Qyc = kq.PBSp = double.NaN;
        DauVaoMang dv = new DauVaoMang(); dv.Hong = Hong(false);      // không chọn nhóm: TPhut để trống, bể theo 1 h của H.2.9
        TrinhBayTl.DatTenNut(m, kq); TrinhBayTl.DienSo(kq, m, dv, null);
        k.Chu("TB chỉ họng: tên đoạn", Bang(kq, 1) == null ? "" : Cot(Bang(kq, 1), 1, " "), "1-A A-B");
        string s = ThuyetMinhHtml.Tao(kq.So, null); int i0 = s.IndexOf("<body>", StringComparison.Ordinal);
        foreach (string x in new string[] { "NaN", "Lỗi chặn", "sprinkler", "đầu phun" }) { int j = s.IndexOf(x, i0, StringComparison.OrdinalIgnoreCase); k.Dung("TB chỉ họng: thuyết minh không có \"" + x + "\"", j < 0, j < 0 ? "" : s.Substring(Math.Max(0, j - 80), 120)); }
        k.Chu("TB chỉ họng: P_B", Gia(Bang(kq, 2), "P_B"), "0,2760"); k.Chua("TB chỉ họng: bể", Het(Bang(kq, 3)), "18,72");
    }

    // cạnh ảo nối chỗ nước vào thứ hai: đường chủ đạo dừng ở chỗ nước vào thật, không in cạnh ảo
    static void NguonAo(ThuKiem k)
    {
        DuLieuQuet q = BaNhanh(); Ong(q, 3, 0, 0, 0, 100); Ong(q, 0, 0, -0.5, 0, 100); q.Nguon = new double[] { -0.5, 0, 0 }; MangOng m; DauVaoMang dv = Dv();
        dv.CachVung = "DaGiac"; dv.DaGiac = new List<double[]> { new double[] { 1, -3 }, new double[] { 11, -3 }, new double[] { 11, 11 }, new double[] { 1, 11 } };
        m = DungDoThi.Dung(q, dv); foreach (DoanMang d in m.Doan) if (d.Tu == m.NutNguon || d.Toi == m.NutNguon) d.Khoa = MangOng.KHOA_NGUON_AO;
        KetQuaMang kq = GiaiMang.Giai(m, dv); TrinhBayTl.DatTenNut(m, kq); TrinhBayTl.DienSo(kq, m, dv, null);
        k.Chu("TB cạnh ảo không in", Cot(Bang(kq, 1), 1, " "), "1-2 2-3 3-4 4-A A-B B-C C-D D-E E-F");
        k.Chu("TB cạnh ảo không ở bảng ĐOẠN", kq.So.Bang.Find(delegate(BangKq b) { return b.Ten == "ĐOẠN"; }).Hang.Count.ToString(), kq.Doan.FindAll(delegate(KqDoan d) { return d.VeBom || m.Doan[d.Doan].Khoa != MangOng.KHOA_NGUON_AO; }).Count.ToString()); // bộ giải có thể đã bỏ sẵn dòng cạnh ảo
    }

    static BuocTinh Buoc(KetQuaMang kq, string dau) { return kq.So.Buoc.Find(delegate(BuocTinh b) { return b.Ten.StartsWith(dau); }); }
    static PhepKiem Kiem(KetQuaMang kq, string ma) { return kq.So.Kiem.Find(delegate(PhepKiem x) { return x.Ten.StartsWith(ma + " "); }); }

    // hai mạch họng rời ở hai tầng, tủ bất lợi ở tầng trên: phép thay số của tổn thất dọc đường phải ra đúng kết quả in bên cạnh (z_nguồn của đúng mạch có tủ đó)
    static void HaiMachHong(ThuKiem k)
    {
        foreach (bool dao in new bool[] { false, true })
        {
            DuLieuQuet q = new DuLieuQuet(); for (int i = 0; i < 2; i++) { TangQuet t = new TangQuet(); t.Chi = i; t.Ten = (i + 1).ToString(); t.CaoSan = 3.6 * i; t.CaoOng = 3; q.Tang.Add(t); }
            foreach (int i in dao ? new int[] { 1, 0 } : new int[] { 0, 1 })
            {
                double x = i == 0 ? 20 : 60, y = 30 * i; Ong(q, 0, y, x, y, 65); q.Doan[q.Doan.Count - 1].Tang = i; Tu(q, x, y); q.Hong[q.Hong.Count - 1].Tang = i;
            }
            DauVaoMang dv = new DauVaoMang(); dv.Hong = Hong(true); dv.ZBom = -3; dv.ZNuoc = -4; dv.VeBom.Add(Ve(100, 12, true));
            MangOng m = DungDoThi.Dung(q, dv); KetQuaMang kq = GiaiMang.Giai(m, dv); string g = dao ? " (vẽ ngược)" : "";
            if (!k.Dung("TB hai mạch họng hai tầng: giải được, tủ ở tầng trên" + g, kq.Loi.Count == 0 && m.NutNguonHong.Count == 2 && kq.TuHong >= 0 && m.Nut[kq.TuHong].Tang == 1, string.Join(" | ", kq.Loi.ToArray()) + " " + m.NutNguonHong.Count)) continue;
            TrinhBayTl.DatTenNut(m, kq); TrinhBayTl.DienSo(kq, m, dv, null); string s = kq.So.Buoc.Find(delegate(BuocTinh b) { return b.Ten == "Tổn thất dọc đường"; }).ThaySo;
            System.Text.RegularExpressions.Match c = System.Text.RegularExpressions.Regex.Match(s, @"^(\S+) − (\S+) − \((\S+) − (\S+)\)/100 = (-?[\d,]+)"); double[] v = new double[5]; for (int i = 0; c.Success && i < 5; i++) v[i] = So(c.Groups[i + 1].Value.Replace("−", "-"));
            k.Dung("TB hai mạch họng hai tầng: thay số ra đúng kết quả" + g, c.Success && Math.Abs(v[0] - v[1] - (v[2] - v[3]) / 100 - v[4]) < 2.1e-5, s);
        }
    }

    // nước vào mạng tại nguồn nhiều hơn đoạn cuối: vì họng của tủ ảo, hay vì có chỗ nước vào thứ hai
    static void NuocTaiNguon(ThuKiem k)
    {
        const string NHIEU = "Nước vào mạng ở nhiều chỗ";
        foreach (bool hai in new bool[] { false, true }) foreach (bool hong in new bool[] { false, true })
        {
            DuLieuQuet q = BaNhanh(); Ong(q, 3, 0, 0, 0, 100); q.Nguon = new double[] { 0, 0, 0 }; MangOng m; DauVaoMang dv = Dv(); if (hong) dv.Hong = Hong(false);
            if (hai) { Ong(q, 9, 0, 12, 0, 80); q.NguonThem.Add(new double[] { 12, 0, 0 }); }
            KetQuaMang kq = Tinh(q, dv, out m); string s = Het(Bang(kq, 1)), g = (hai ? ", hai chỗ nước vào" : ", một nguồn") + (hong ? ", tủ ảo" : ", không họng"); bool ao = m.Doan.Exists(delegate(DoanMang d) { return d.Khoa == MangOng.KHOA_NGUON_AO; });
            k.Dung("TB nước tại nguồn: dựng đúng" + g, ao == hai && (!hong || kq.TuHong < 0), ao + " " + kq.TuHong);
            k.Dung("TB nước tại nguồn: câu nhiều chỗ chỉ khi có nguồn thứ hai" + g, s.Contains(NHIEU) == hai, s);
            k.Dung("TB nước tại nguồn: QVT của tủ ảo" + g, s.Contains("QVT = 5,200 l/s (tủ ảo tại nguồn)") == hong && (!hong || s.Contains("ổng lưu lượng Q = " + SoVn.Viet(kq.QNguon, 3) + " l/s")), s);
        }
        // nguồn ở giữa ống chính, đầu phun hai phía: một chỗ nước vào
        DuLieuQuet qg = BaNhanh(); qg.Nguon = new double[] { 6, 0, 0 }; MangOng mg; KetQuaMang kg = Tinh(qg, Dv(), out mg); string sg = Het(Bang(kg, 1));
        k.Dung("TB nguồn ở giữa ống chính: không nói nước vào nhiều chỗ, vẫn ghi tổng Q", !sg.Contains(NHIEU) && sg.Contains("Nguồn còn cấp đường ống khác của mạng: tổng lưu lượng Q = " + SoVn.Viet(kg.QNguon, 3)), sg);
    }

    // vùng cho Q khác vùng cho PB, vùng gọn, vùng chưa so: các trường điền tay, không chờ bộ giải
    static void VungKhac(ThuKiem k)
    {
        DuLieuQuet q = BaNhanh(); Ong(q, 3, 0, 0, 0, 100); q.Nguon = new double[] { 0, 0, 0 }; MangOng m;
        DauVaoMang dv = Dv(); dv.Hong = Hong(false); dv.Hong.QThem = 1; dv.QNgoai = 10; dv.HBomChon = 60; Tu(q, 0, 0.5);
        KetQuaMang kq = Tinh(q, dv, out m); kq.VungQ = null; kq.VungGon = null; kq.VungChuaThu = 0; TrinhBayTl.DienSo(kq, m, dv, null);
        k.Dung("TB một vùng: không có K20, K21", Kiem(kq, "K20") == null && Kiem(kq, "K21") == null);
        k.Dung("TB một vùng: bước Q bơm không nói vùng khác", !Buoc(kq, "Lưu lượng bơm").ThaySo.Contains("lấy theo vùng"), Buoc(kq, "Lưu lượng bơm").ThaySo);

        // 30 + 5,2 = 35,2 > 10 + 5 ⇒ + 1 + 10 = 46,2 l/s; bể: 3,6·36,2 + 3,6·3·10 = 238,32 m³
        KetQuaMang v = new KetQuaMang(); v.N = 17; v.Stt = 81.5; v.Qct = 30; v.Qyc = 10; v.QVT = 5.2; v.PB = 0.3; v.Qbom = 46.2; v.NhanhQbom = "Q_CT + QVT";
        kq.VungQ = v; kq.Qbom = 46.2; kq.WBe = 238.32; TrinhBayTl.DienSo(kq, m, dv, null);
        BuocTinh b = Buoc(kq, "Lưu lượng bơm"); string ts = b.ThaySo;
        k.Chua("TB vùng cho Q: thay số của vùng đó, cộng ra Qbom", ts, "max(30,000 + 5,200; 10,000 + 5,000) + 1,000 + 10,000 = 46,200"); k.Chu("TB vùng cho Q: kết quả bước", b.KetQua, "46,200");
        k.Chua("TB vùng cho Q: nêu số đầu, Stt, Q_CT", ts, "17 đầu phun, Stt = 81,50 m², Q_CT = 30,000 l/s"); k.Chua("TB vùng cho Q: nêu cả vùng cho cột áp", ts, "cột áp PB lấy theo vùng " + kq.N + " đầu phun");
        k.Dung("TB vùng cho Q: đủ số thì không còn câu dự phòng", !ts.Contains("bơm lấy Qbom lớn hơn"), ts);
        k.Chua("TB vùng cho Q: bước bể nêu vùng", Buoc(kq, "Thể tích").ThaySo, "Qbom của vùng tính 17 đầu phun");
        BangKq r = Bang(kq, 2), be = Bang(kq, 3); k.Chu("TB vùng cho Q: Qtt, QBmin, QB cùng một vùng", Gia(r, "Qtt") + " " + Gia(r, "QBmin") + " " + Gia(r, "QB"), "35,200 15,000 46,200");
        k.Chua("TB vùng cho Q: bảng chọn bơm nêu vùng", Het(r), "17 đầu phun, Stt = 81,50 m²"); k.Dung("TB vùng cho Q: hồ sơ không ô rỗng / mã nội bộ", Sach(kq));
        double tong = 0; foreach (string[] h in be.Hang) if (h[0].StartsWith("I")) tong += So(h[3]); k.SoTuyetDoi("TB vùng cho Q: các dòng bể cộng ra W", tong, 238.32, 0.02); k.Chua("TB vùng cho Q: dòng sprinkler của vùng đó", Het(be), "Sprinkler (vùng tính 17 đầu phun)|30,00|");
        k.Chua("TB vùng cho Q: bảng TỔNG", Het(kq.So.Bang.Find(delegate(BangKq x) { return x.Ten == "TỔNG"; })), "phương án khác (17 đầu phun");
        v.Qct = 3; v.Qbom = 26; kq.Qbom = 26; v.NhanhQbom = "Q_yc + QHmin"; kq.NhanhQbom = "Q_CT + QVT"; TrinhBayTl.DienSo(kq, m, dv, null);
        k.Chua("TB vùng cho Q thắng ở Q_yc + QHmin: bể lấy họng theo QHmin của vùng đó", Het(Bang(kq, 3)), "Họng nước trong nhà|6,00|");

        KetQuaMang g = new KetQuaMang(); g.N = 11; g.Stt = 62; g.Qct = 15; g.PB = kq.PB + 0.05; g.Qbom = 27.5; kq.VungGon = g; TrinhBayTl.DienSo(kq, m, dv, null); PhepKiem p = Kiem(kq, "K20");
        k.Dung("TB K20 vùng gọn: cảnh báo, nêu PB, Qbom hai vùng, chỉ để đối chiếu", p != null && p.Muc == MucDat.CanhBao && p.GiaTri.Contains("PB " + SoVn.Viet(g.PB, 4)) && p.GiaTri.Contains("Qbom 27,500") && p.GiaTri.Contains("PB " + SoVn.Viet(kq.PB, 4)) && p.GiaTri.Contains("Qbom 26,000") && p.GiaTri.Contains("Chỉ để đối chiếu"), p == null ? "không có" : p.GiaTri);
        k.Chu("TB K20: cột áp bơm trong hồ sơ không đổi", Gia(Bang(kq, 2), "P_B"), SoVn.Viet(kq.PB, 4));
        kq.VungChuaThu = 35; TrinhBayTl.DienSo(kq, m, dv, null); p = Kiem(kq, "K21");
        k.Dung("TB K21 hết giới hạn số vùng: chỉ CẢNH BÁO, nêu số vùng và việc làm", p != null && p.Muc == MucDat.CanhBao && p.GiaTri.Contains("còn 35 vùng") && p.GiaTri.Contains("hết giới hạn") && p.GiaTri.Contains("đa giác") && kq.So.KetLuan() != MucDat.KhongDat, p == null ? "không có" : p.GiaTri);
        kq.VungLoi = 2; TrinhBayTl.DienSo(kq, m, dv, null); p = Kiem(kq, "K21"); kq.VungLoi = 0;
        k.Dung("TB K21 có vùng tính lỗi: KHÔNG ĐẠT", p != null && p.Muc == MucDat.KhongDat && p.GiaTri.Contains("còn 35 vùng") && p.GiaTri.Contains("2 vùng tính lỗi") && kq.So.KetLuan() == MucDat.KhongDat, p == null ? "không có" : p.GiaTri);
    }

    // áp lớn nhất theo H bơm chọn: các số điền tay như hợp đồng của KetQuaMang.HTinhMax
    static void ApTheoBomChon(ThuKiem k)
    {
        DuLieuQuet q = BaNhanh(); Ong(q, 3, 0, 0, 0, 100); Tu(q, 0, 0.5); q.Nguon = new double[] { 0, 0, 0 }; MangOng m; DauVaoMang dv = Dv(); dv.Hong = Hong(false); dv.HBomChon = 120;
        KetQuaMang kq = Tinh(q, dv, out m); NutMang tu = m.Nut.Find(delegate(NutMang n) { return n.Loai == LoaiNut.Hong; }), dau = m.Nut.Find(delegate(NutMang n) { return n.Loai == LoaiNut.DauPhun; });
        Action<double> dat = delegate(double h)
        {
            kq.HTinhMax = h; double p = (double.IsNaN(h) ? kq.PB : h) + kq.PH; kq.ApTuMax = p - (tu.Z - dv.ZBom) / 100; kq.ApDauMax = p - (dau.ZDau - dv.ZBom) / 100; kq.ApBoDieuKhien = p;
            kq.DsTuVuot = new List<string>(); if (kq.ApTuMax > 0.4) kq.DsTuVuot.Add(tu.Handle + ": " + SoVn.Viet(kq.ApTuMax, 4) + " MPa"); kq.DsDauVuot = new List<string>(); if (kq.ApDauMax > 1) kq.DsDauVuot.Add(dau.Handle + ": " + SoVn.Viet(kq.ApDauMax, 4) + " MPa");
            TrinhBayTl.DienSo(kq, m, dv, null);
        };
        dat(1.2); BuocTinh b = Buoc(kq, "Cận trên áp"); string cau = "theo H bơm chọn = 120 m, lớn hơn PB = " + SoVn.Viet(kq.PB, 4) + " MPa", thieu = "";
        k.Chua("TB P_max: P_bơm = max(PB; H bơm chọn)", b.ThaySo, "P_bơm = max(" + SoVn.Viet(kq.PB, 4) + "; 120/100) = 1,2000 (H người thiết kế chọn)");
        k.Chua("TB P_max: thay số tủ theo P_bơm", b.ThaySo, tu.Handle + " z_e = " + SoVn.VietGon(tu.Z, 3) + ": 1,2000 + "); k.Dung("TB P_max: tìm ra đầu, tủ", !b.ThaySo.Contains("—"), b.ThaySo);
        foreach (string ma in new string[] { "K6b", "K8", "K10", "K17" }) { PhepKiem p = Kiem(kq, ma); if (p == null || !p.GiaTri.Contains(cau) || p.Muc == MucDat.Dat) thieu += ma + " "; }
        k.Chu("TB K6b, K8, K10, K17 nói rõ theo H bơm chọn", thieu, "");
        BangKq t = kq.So.Bang.Find(delegate(BangKq x) { return x.Ten == "TỔNG"; }); foreach (string[] h in t.Hang) if ((h[1] == "P_max" || h[1] == "P_BĐK") && !h[4].Contains(cau)) thieu += h[1] + " "; k.Chu("TB bảng TỔNG: P_BĐK, P_max nói rõ theo H bơm chọn", thieu, "");
        k.Chu("TB PB giữ nguyên", Gia(t, "PB") + " " + Gia(Bang(kq, 2), "P_B"), SoVn.Viet(kq.PB, 4) + " " + SoVn.Viet(kq.PB, 4));
        dv.HBomChon = 35.25; dat(0.3525); b = Buoc(kq, "Cận trên áp"); k.Chua("TB P_max: H nhập hai số lẻ thì thay số ra đúng kết quả in", b.ThaySo, "; 35,25/100) = 0,3525"); k.Chua("TB K6b in H bơm chọn đủ hai số lẻ", Kiem(kq, "K6b").GiaTri, "theo H bơm chọn = 35,25 m"); dv.HBomChon = 120;
        foreach (double h in new double[] { double.NaN, kq.PB })
        {
            dat(h); b = Buoc(kq, "Cận trên áp"); string het = b.ThaySo + Kiem(kq, "K6b").GiaTri + Kiem(kq, "K8").GiaTri + Kiem(kq, "K10").GiaTri + Kiem(kq, "K17").GiaTri + Het(kq.So.Bang.Find(delegate(BangKq x) { return x.Ten == "TỔNG"; }));
            k.Dung("TB HTinhMax " + (double.IsNaN(h) ? "trống" : "= PB") + ": số theo PB, không nói H bơm chọn", !het.Contains("theo H bơm chọn") && !het.Contains("NaN") && !b.ThaySo.Contains("—") && b.ThaySo.Contains(" = " + SoVn.Viet(kq.PB, 4)), het);
        }
    }

    // bể của hệ chỉ có họng tính 1 h (H.2.9), không theo thời gian của nhóm nguy cơ. 2 tia × 2,6 l/s: 3,6·1·5,2 = 18,72 m³; thêm ngoài nhà 15 l/s × 3 h = 162 m³
    static void BeChiHong(ThuKiem k)
    {
        foreach (double phut in new double[] { double.NaN, 30 }) foreach (double ngoai in new double[] { 0, 15 })
            {
                DuLieuQuet q = new DuLieuQuet(); TangQuet t = new TangQuet(); t.Ten = "1"; t.CaoOng = 1.2; q.Tang.Add(t); MangOng m;
                Ong(q, 0, 0, 20, 0, 65); Ong(q, 20, 0, 20, 5, 50); Tu(q, 20, 5); q.Nguon = new double[] { 0, 0, 0 };
                DauVaoMang dv = Dv(); dv.TPhut = phut; dv.QNgoai = ngoai; dv.Hong = Hong(false); KetQuaMang kq = Tinh(q, dv, out m);
                string ca = "TB bể chỉ họng, t " + (double.IsNaN(phut) ? "trống" : "= 30") + ", ngoài nhà " + ngoai + ": "; BangKq b = Bang(kq, 3); double tong = 0;
                foreach (string[] h in b.Hang) if (h[0].StartsWith("I")) tong += h[3] == "—" ? double.NaN : So(h[3]);
                k.SoTuyetDoi(ca + "các dòng cộng ra tổng", tong, 18.72 + 162 * ngoai / 15, 0.011); k.Chu(ca + "dòng họng", b.Hang[0][1] + " " + b.Hang[0][2] + " " + b.Hang[0][3], "5,20 1 18,72");
                BuocTinh w = Buoc(kq, "Thể tích"); k.Dung(ca + "bước thay số 60 phút", kq.ChiHong && w.ThaySo.StartsWith("3,6·(60/60)·("), w.ThaySo);
            }
    }

    // diện tích thực khai (TL_STT_THUC): Q_yc theo diện tích đó, vùng tính phải phủ hết nó
    static void DienTichThuc(ThuKiem k)
    {
        DuLieuQuet q = BaNhanh(); Ong(q, 3, 0, 0, 0, 100); q.Nguon = new double[] { 0, 0, 0 }; MangOng m; DauVaoMang dv = Dv(); dv.Qmin = 30; dv.Smin = 200; dv.SttThuc = 100; dv.Q1 = 4;
        KetQuaMang kq = Tinh(q, dv, out m); BuocTinh b = Buoc(kq, "Lưu lượng yêu cầu");      // vùng 140 m² ≥ 100 m²; Q_yc = 30·100/200 = 15
        k.Chu("TB diện tích thực: thay số ra đúng Q_yc", b.ThaySo + " = " + b.KetQua, "30·100/200 = 15,000"); k.Dung("TB diện tích thực: nhãn nói diện tích khai", b.CongThuc.Contains("S_thực") && !b.CongThuc.Contains("mọi đầu"), b.CongThuc);
        k.Dung("TB diện tích thực: vùng 140 / 100 ⇒ K3 đạt", Kiem(kq, "K3").Muc == MucDat.Dat && Kiem(kq, "K3").GiaTri.StartsWith("140,00 / 100"), Kiem(kq, "K3").GiaTri);
        kq = Tinh(q, dv, out m, Khung(6.5, 0.5, 10.5, 11)); PhepKiem p = Kiem(kq, "K3");       // 4 × 10,5 = 42 m², 4 đầu, q1 = 4 ⇒ Q_CT ≥ 16 > 15
        k.Dung("TB diện tích thực: vùng 42 / 100 ⇒ chỉ K3 chặn", kq.N == 4 && Kiem(kq, "K1").Muc == MucDat.Dat && Kiem(kq, "K2").Muc == MucDat.Dat && p.Muc == MucDat.KhongDat && p.GiaTri.StartsWith("42,00 / 100"), kq.N + " đầu; " + p.Muc + ": " + p.GiaTri);
        dv.SttThuc = 150; kq = Tinh(q, dv, out m); k.Dung("TB diện tích thực: vùng đã gồm mọi đầu thì K3 không báo oan", Kiem(kq, "K3").Muc == MucDat.Dat, Kiem(kq, "K3").GiaTri);
        dv.SttThuc = double.NaN; kq = Tinh(q, dv, out m); b = Buoc(kq, "Lưu lượng yêu cầu"); k.Chu("TB không khai: vùng gồm mọi đầu, thay Stt", b.ThaySo + " = " + b.KetQua, "30·140/200 = 21,000"); k.Chua("TB không khai: nhãn cũ", b.CongThuc, "vùng gồm mọi đầu");
    }

    // số người dùng chọn nhỏ hơn yêu cầu ⇒ phép kiểm K22, K23, khung trên sơ đồ; số yêu cầu in ra luôn lớn hơn số chọn bị chê
    static void BomBeChon(ThuKiem k)
    {
        DuLieuQuet q = BaNhanh(); Ong(q, 3, 0, 0, 0, 100); q.Nguon = new double[] { 0, 0, 0 }; MangOng m; DauVaoMang dv = Dv(); KetQuaMang kq = Tinh(q, dv, out m);
        Func<string> khung = delegate { List<string> l = new List<string>(); foreach (ChuPhang c in SoDoKg.Dung(m, kq, dv, PhepChieu.TrucDoDeu(), 0, 0.25).Chu) if (c.Lop.EndsWith("THONG_SO_BOM")) l.Add(c.Chu); return string.Join("\n", l.ToArray()); };
        k.Dung("TB bơm, bể không nhập: không có K22, K23, khung không chê", Kiem(kq, "K22") == null && Kiem(kq, "K23") == null && !khung().Contains("KHÔNG ĐỦ"));
        kq.Qbom = 11.19474; kq.PB_m = 11.4383; kq.WBe = 20.15052; dv.QBomChon = 11.19; dv.HBomChon = 11.4; dv.VBeChon = 20.15; TrinhBayTl.DienSo(kq, m, dv, null);
        string canBom = "KHÔNG ĐỦ: cần Q ≥ 11,20 l/s, H ≥ 11,5 m", canBe = "KHÔNG ĐỦ: cần ≥ 20,16 m³";
        k.Chua("TB số yêu cầu của bơm in làm tròn lên", Het(Bang(kq, 2)), canBom); k.Chua("TB số yêu cầu của bể in làm tròn lên", Het(Bang(kq, 3)), canBe);
        PhepKiem b = Kiem(kq, "K22"), v = Kiem(kq, "K23");
        k.Dung("TB K22 bơm chọn thiếu ⇒ KHÔNG ĐẠT", b != null && b.Muc == MucDat.KhongDat && b.GiaTri.Contains(canBom), b == null ? "không có" : b.GiaTri); k.Dung("TB K23 bể chọn thiếu ⇒ KHÔNG ĐẠT", v != null && v.Muc == MucDat.KhongDat && v.GiaTri.Contains(canBe), v == null ? "không có" : v.GiaTri);
        string s = khung(); k.Chua("TB khung sơ đồ: bơm thiếu", s, "ĐỘNG CƠ ĐIỆN, LƯU LƯỢNG: Q = 11,19 l/s; H = 11,4 m.c.n (" + canBom + ")"); k.Chua("TB khung sơ đồ: bơm dự phòng thiếu", s, "DIESEL, LƯU LƯỢNG: Q = 11,19 l/s; H = 11,4 m.c.n (" + canBom + ")"); k.Chua("TB khung sơ đồ: bể thiếu", s, "V = 20,15 m³ (" + canBe + ")");
        dv.QBomChon = 11.2; dv.HBomChon = 11.5; dv.VBeChon = 20.16; TrinhBayTl.DienSo(kq, m, dv, null);
        k.Dung("TB nhập đúng số yêu cầu đã in ⇒ đủ", !(Het(Bang(kq, 2)) + Het(Bang(kq, 3)) + khung()).Contains("KHÔNG ĐỦ") && Kiem(kq, "K22") != null && Kiem(kq, "K22").Muc == MucDat.Dat && Kiem(kq, "K23").Muc == MucDat.Dat);
        dv.QBomChon = dv.HBomChon = dv.VBeChon = double.NaN; kq.Qbom = 30.0000005; TrinhBayTl.DienSo(kq, m, dv, null); k.Dung("TB bơm tự chọn không bị chê vì sai số làm tròn", TrinhBayTl.ChonBom(kq, dv).Q == 30 && !Het(Bang(kq, 2)).Contains("KHÔNG ĐỦ"));

        q = new DuLieuQuet(); TangQuet t = new TangQuet(); t.Ten = "1"; t.CaoOng = 1.2; q.Tang.Add(t); Ong(q, 0, 0, 20, 0, 65); Tu(q, 20, 0); q.Nguon = new double[] { 0, 0, 0 };
        dv = Dv(); dv.Hong = Hong(false); dv.QBomChon = 1; dv.VBeChon = 1; kq = Tinh(q, dv, out m);
        k.Dung("TB chỉ họng: vẫn còn K22, K23, kết luận KHÔNG ĐẠT", kq.ChiHong && Kiem(kq, "K22") != null && Kiem(kq, "K23") != null && kq.So.KetLuan() == MucDat.KhongDat);
    }

    // S, Qsp, QBmin dẫn đúng bảng đã tra: Bảng 3 khi phòng cao từ 10 m, Bảng 2 khi nhóm 5–7
    static void CanCuTheoBang(ThuKiem k)
    {
        DuLieuQuet q = BaNhanh(); Ong(q, 3, 0, 0, 0, 100); q.Nguon = new double[] { 0, 0, 0 }; MangOng m;
        foreach (string[] ca in new string[][] { new string[] { "2", "11", "", "Bảng 3", "" }, new string[] { "5", "", "1", "Bảng 2", "" }, new string[] { "2", "", "", "Bảng 1", "1,5" }, new string[] { "2", "11", "", "Bảng 3", "2,5" }, new string[] { "5", "13", "1", "Bảng 2", "" } })
        {
            DauVaoMang dv = Dv(); dv.Nhom = ca[0]; dv.CanCuBang = Bang7336.TraNhom(ca[0], ca[1] == "" ? double.NaN : So(ca[1]), ca[2] == "" ? double.NaN : So(ca[2])).CanCu + (ca[4] == "" ? "" : " × " + ca[4] + " (TCVN 7336:2021 Phụ lục A CHÚ THÍCH 4)"); KetQuaMang kq = Tinh(q, dv, out m); string sai = "";
            foreach (BangKq b in new BangKq[] { Bang(kq, 0), Bang(kq, 2) }) foreach (string[] h in b.Hang) if ((h[1] == "S" || h[1].StartsWith("Qsp") || h[1] == "QBmin") && !h[4].Contains(ca[3])) sai += h[1] + ": " + h[4] + "; ";
            string ten = "TB nhóm " + ca[0] + (ca[1] == "" ? "" : " cao " + ca[1] + " m") + (ca[4] == "" ? "" : " × " + ca[4]) + ": "; k.Chu(ten + "S, Qsp, QBmin dẫn " + ca[3], sai, "");
            // hệ số chỉ nhân vào i và Q (Phụ lục A CHÚ THÍCH 4, Bảng 2 CHÚ THÍCH 3): căn cứ của S không có hệ số, của i thì còn
            string s = Bang(kq, 0).Hang.Find(delegate(string[] h) { return h[1] == "S"; })[4], i = Bang(kq, 0).Hang.Find(delegate(string[] h) { return h[1] == "i"; })[4], k3 = Kiem(kq, "K3").CanCu;
            k.Dung(ten + "căn cứ của S không có hệ số nhân, i giữ nguyên", !s.Contains("×") && i == dv.CanCuBang, "S: " + s + "; i: " + i); k.Chu(ten + "K3 dẫn cùng bảng với S", k3, s);
        }
    }

    // sáu đầu phun nằm ngay trên ống vòng: chỗ hai nửa gặp nhau, nhánh I gồm cả hai nửa
    static void DauTrenVong(ThuKiem k)
    {
        DuLieuQuet q = new DuLieuQuet(); TangQuet t = new TangQuet(); t.Ten = "1"; t.CaoOng = 6; q.Tang.Add(t); MangOng m;
        Ong(q, 0, 0, 30, 0, 80); Ong(q, 30, 0, 30, 20, 80); Ong(q, 30, 20, 0, 20, 80); Ong(q, 0, 20, 0, 0, 80); Ong(q, 0, 10, -5, 10, 100); q.Nguon = new double[] { -5, 10, 0 };
        for (int i = 0; i < 6; i++) { DauTho d = new DauTho(); d.Handle = "V" + i; d.X = 5 + 4 * i; d.Y = 20; q.Dau.Add(d); }
        KetQuaMang kq = Tinh(q, Dv(), out m, Khung(3, 17, 27, 23)); string s = Het(Bang(kq, 1));
        System.Text.RegularExpressions.Match gap = System.Text.RegularExpressions.Regex.Match(s, @"Hai nửa vòng gặp nhau: Q = \S+ \+ \S+ = (\S+) l/s"), nh = System.Text.RegularExpressions.Regex.Match(s, @"Nhánh I: QI = .* = (\S+) l/s; đặc tính thủy lực Bp1 = QI²/P(\w+) = (\S+)");
        if (!k.Dung("TB đầu trên vòng: có chỗ hai nửa gặp nhau và nhánh I", gap.Success && nh.Success, s)) return;
        k.Chu("TB đầu trên vòng: QI gồm cả hai nửa", nh.Groups[1].Value, gap.Groups[1].Value);
        double qi = So(nh.Groups[1].Value), pa = So(System.Text.RegularExpressions.Regex.Match(s, "áp suất P" + nh.Groups[2].Value + " = (\\S+) MPa").Groups[1].Value); k.So("TB đầu trên vòng: Bp1 = QI²/PA", So(nh.Groups[3].Value), qi * qi / pa, 2e-3);
    }

    // tủ họng nước rẽ trong phần nước đã gom về nút: đặc tính Bp của nhánh chỉ tính nước của đầu phun, không gộp QVT
    static void HongTrongNhanh(ThuKiem k)
    {
        string loi = ""; int ca = 0, coKia = 0;
        // x, y chỗ rẽ và hướng ống tủ: nửa bên trái, cạnh dưới, bên phải, cạnh trên, ngay tại một đầu phun
        foreach (double[] r in new double[][] { new double[] { 0, 6, -1, 0 }, new double[] { 12, 0, 0, -1 }, new double[] { 30, 8, 1, 0 }, new double[] { 24, 20, 0, 1 }, new double[] { 2, 20, 0, 1 }, new double[] { 5, 20, 0, 1 }, new double[] { 9, 20, 0, 1 }, new double[] { 17, 20, 0, 1 } })
            foreach (double yNguon in new double[] { 3, 16 }) foreach (double pLang in new double[] { 0.02, 0.21 }) foreach (int lat in new int[] { 1, -1 }) foreach (bool giaiMang in new bool[] { false, true })
                        {
                            DuLieuQuet q = new DuLieuQuet(); TangQuet t = new TangQuet(); t.Ten = "1"; t.CaoOng = 6; q.Tang.Add(t); MangOng m; int l = lat;
                            Ong(q, 0, 0, l * 30, 0, 80); Ong(q, l * 30, 0, l * 30, 20, 80); Ong(q, l * 30, 20, 0, 20, 80); Ong(q, 0, 20, 0, 0, 80); Ong(q, 0, yNguon, l * -5, yNguon, 100); q.Nguon = new double[] { l * -5, yNguon, 0 };
                            for (int i = 0; i < 4; i++) { DauTho d = new DauTho(); d.Handle = "W" + i; d.X = l * (5 + 4 * i); d.Y = 20; q.Dau.Add(d); }
                            Ong(q, l * r[0], r[1], l * (r[0] + 3 * r[2]), r[1] + 3 * r[3], 50); Tu(q, l * (r[0] + 3 * r[2]), r[1] + 3 * r[3]);
                            DauVaoMang dv = Dv(); dv.LuonGiaiMang = giaiMang; dv.Hong = Hong(false); dv.Hong.PLang = pLang; KetQuaMang kq = Tinh(q, dv, out m, Khung(l > 0 ? 3 : -19, 17, l > 0 ? 19 : -3, 23)); string s = Het(Bang(kq, 1)), sai = SaiBp(s, "I", kq.Qct); ca++;
                            if (s.Contains("gồm QVT = 5,200 l/s họng nước")) coKia++; if (!s.Contains("Nhánh I: QI") || giaiMang && s.Contains("Nước từ đường ống khác")) sai = "";      // giải mạng: nước của đầu phun còn đi đường khác
                            if (sai != "" && loi.Length < 900) loi += "[rẽ " + r[0] + ";" + r[1] + ", nguồn " + yNguon + ", lăng " + pLang + ", lật " + lat + (giaiMang ? ", giải mạng" : "") + ": " + sai + "] ";
                        }
        k.Chu("TB tủ rẽ trên ống vòng: QI = nước của 4 đầu phun, Bp1 theo QI", loi, ""); k.Dung("TB tủ rẽ trên nửa vòng kia: câu gặp nhau nói rõ phần QVT", coKia > 0, coKia + " / " + ca + " ca");

        // tủ rẽ giữa nhánh II (x = 6, đoạn đầu nhánh to để nhánh I vẫn chủ đạo): QII chỉ là nước của 4 đầu trên nhánh
        DuLieuQuet b = BaNhanh(); Ong(b, 3, 0, 0, 0, 100); b.Nguon = new double[] { 0, 0, 0 }; Ong(b, 6, 0.6, 5, 0.6, 50); Tu(b, 5, 0.6); b.Doan.Find(delegate(DoanTho x) { return x.X1 == 6 && x.X2 == 6 && x.Y1 == 0; }).Dn = 80; MangOng mb; DauVaoMang db = Dv(); db.Hong = Hong(false); db.Hong.PLang = 0.02; KetQuaMang kb = Tinh(b, db, out mb);
        double q4 = 0; foreach (KqNut n in kb.Nut) if (n.QDau > 0 && Math.Abs(mb.Nut[n.Nut].X - 6) < 0.01) q4 += n.QDau; string sb = Het(Bang(kb, 1));
        k.Chu("TB tủ rẽ giữa nhánh II: QII = nước của 4 đầu phun", SaiBp(sb, "II", q4), ""); k.Chua("TB tủ rẽ giữa nhánh II: nói rõ QVT đi cùng nhánh", sb, "Lưu lượng họng nước vách tường QVT = 5,200 l/s");
    }

    // "" = câu "Nhánh n: Qn = …" in đúng q và Bp = Qn²/P của nút đó
    static string SaiBp(string s, string n, double q)
    {
        System.Text.RegularExpressions.Match x = System.Text.RegularExpressions.Regex.Match(s, @"Nhánh " + n + @"\b.*: Q" + n + @" = .* = (\S+) l/s; đặc tính thủy lực Bp\d = Q" + n + @"²/P(\w+) = (\S+)"); if (!x.Success) return "không có câu Nhánh " + n;
        double qi = So(x.Groups[1].Value), p = So(System.Text.RegularExpressions.Regex.Match(s, "áp suất P" + x.Groups[2].Value + " = (\\S+) MPa").Groups[1].Value), bp = So(x.Groups[3].Value);
        return Math.Abs(qi - q) > 1e-3 || Math.Abs(bp / (q * q / p) - 1) > 2e-3 ? "Q = " + SoVn.Viet(qi, 3) + " (đúng " + SoVn.Viet(q, 3) + "), Bp = " + SoVn.Viet(bp, 1) + " (đúng " + SoVn.Viet(q * q / p, 1) + ")" : "";
    }

    // đi hết bảng thủy lực theo số IN: áp nối tiếp từ dòng này sang dòng kia (kể cả câu ghi ở khối cân bằng); trả áp cuối
    static double ApCuoi(BangKq b, out double dau, out string loi)
    {
        double p = double.NaN; dau = double.NaN; loi = "";
        foreach (string[] h in b.Hang)
        {
            if (h.Length < b.Cot.Length)
            {
                foreach (string mau in new string[] { @"áp suất P\S+ = (\d+,\d{5}) MPa", @"đường họng P\S+ = (\d+,\d{5}) MPa" }) { System.Text.RegularExpressions.Match x = System.Text.RegularExpressions.Regex.Match(h[1], mau); if (x.Success) p = So(x.Groups[1].Value); }
                continue;
            }
            string xa = h[1].Split('-')[0], gan = h[1].Split('-')[1]; double d = SauBang(h[9], "P" + xa), dz = SauBang(h[9], "ΔZ"), c = SauBang(h[9], "P" + gan), tinh = d + SauBang(h[9], "P" + h[1]) + (double.IsNaN(dz) ? 0 : dz);
            if (double.IsNaN(p)) dau = d; else if (Math.Abs(d - p) > 2.1e-5) loi += "đầu " + h[1] + " " + SoVn.Viet(d - p, 5) + "; ";
            if (!double.IsNaN(c) && Math.Abs(c - tinh) > 4e-5) loi += "cuối " + h[1] + " " + SoVn.Viet(c - tinh, 5) + "; ";
            p = double.IsNaN(c) ? tinh : c;
        }
        return p;
    }

    // kieu 0: tủ trên ống cấp; 1: tủ rẽ trong vùng tính; 2: vòng, tủ trên ống cấp; 3: vòng, tủ rẽ từ một nửa; 4: không có tủ trên bản vẽ. dai: ống cấp dài thêm
    static DuLieuQuet MangHong(int kieu, double dai, double daiTu)
    {
        DuLieuQuet q = BaNhanh(); double x = -dai;
        Ong(q, 3, 0, x, 0, 80);
        if (kieu == 2 || kieu == 3) { Ong(q, x, 0, x, 20, 80); Ong(q, x, 20, x - 20, 20, 80); Ong(q, x, 0, x, -10, 80); Ong(q, x, -10, x - 20, -10, 80); Ong(q, x - 20, -10, x - 20, 20, 80); x -= 20; }
        double y = kieu == 2 || kieu == 3 ? 5 : 0; Ong(q, x, y, x - 10, y, 100); q.Nguon = new double[] { x - 10, y, 0 };
        if (kieu == 1) { Ong(q, 4.5, 0, 4.5, -daiTu, 50); Tu(q, 4.5, -daiTu); }
        else if (kieu == 3) { Ong(q, x + 10, 20, x + 10, 20 + daiTu, 50); Tu(q, x + 10, 20 + daiTu); }
        else if (kieu < 4) { Ong(q, x - 5, y, x - 5, y - daiTu, 50); Tu(q, x - 5, y - daiTu); }
        return q;
    }

    // họng chung mạch: bảng thủy lực đi theo đúng đường quyết định cột áp, áp cuối bảng = P_J đem cộng ra PB, câu "đường họng quyết định" chỉ in khi đúng vậy
    static void DuongQuyetDinh(ThuKiem k)
    {
        int ca = 0, sau0 = 0, sau1 = 0, trong = 0, nguoc = 0; string loi = "";
        Action<int, bool, double, int, double, double, bool> thu = delegate(int kieu, bool giaiMang, double q1, int soTia, double daiTu, double dai, bool veBom)
        {
            MangOng m; DauVaoMang dv = Dv(); dv.Q1 = q1; dv.LuonGiaiMang = giaiMang; dv.Hong = Hong(false); dv.Hong.SoTia = soTia; if (!veBom) dv.VeBom.Clear();
            DuLieuQuet q = MangHong(kieu == 5 ? 0 : kieu, dai, daiTu); if (kieu == 5) q.Tang[0].CaoOng = 20;
            KetQuaMang kq = Tinh(q, dv, out m, kieu == 5 ? Khung(7, 9, 11, 11) : null); BangKq b = Bang(kq, 1); string s = Het(b), l; double dau, cuoi = ApCuoi(b, out dau, out l); ca++;
            double pNg = kq.PJ; foreach (KqDoan d in kq.Doan) if (d.VeBom) pNg -= d.DeltaP; double lech = kq.PNguon - pNg;      // > 0: đường quyết định không phải đường có áp tại nguồn lớn hơn
            if (lech > 1e-4) { if (kq.HongThang) nguoc++; else if (veBom) sau1++; else sau0++; } if (!kq.HongThang && kq.DoiAp > 1e-4) trong++;
            if (Math.Abs(cuoi - kq.PJ) > 3e-5) l += "cuối bảng " + SoVn.Viet(cuoi, 5) + " khác P_J " + SoVn.Viet(kq.PJ, 5) + "; ";
            bool cau = s.Contains("Đường họng nước quyết định cột áp bơm"); if (cau && !kq.HongThang || !cau && kq.HongThang && lech > 1e-6) l += "câu đường quyết định sai; ";
            if (Math.Abs(dau - kq.P1) > 2e-5) l += "đầu bảng khác P1; "; if (!kq.HongThang && lech > 1e-4 && kieu < 4 && !s.Contains("so riêng ở bảng BƠM")) l += "không nói áp đường họng; ";
            if (l != "" && loi.Length < 900) loi += "[kiểu " + kieu + (giaiMang ? " giải mạng" : "") + ", q1 " + q1 + ", " + soTia + " tia, tủ " + daiTu + ", dài " + dai + (veBom ? ", về bơm" : "") + ": " + l + "] ";
        };
        foreach (bool veBom in new bool[] { false, true })
        {
            for (int kieu = 0; kieu < 5; kieu++) foreach (bool giaiMang in new bool[] { false, true }) foreach (double q1 in new double[] { 1.2, 2.4 }) foreach (double daiTu in new double[] { 3, 40 })
                            if (!giaiMang || kieu == 2 || kieu == 3) for (double dai = 10; dai <= 190; dai += 20) thu(kieu, giaiMang, q1, 1, daiTu, dai, veBom);
            for (double q1 = 1.5; q1 < 3; q1 += 0.02) thu(5, false, q1, 2, 60, 10, veBom);      // kiểu 5: một đầu phun, ống tủ dài, trần cao 20 m: đường họng áp thấp hơn mà thắng nhờ P_CB lớn hơn
        }
        k.Dung("TB đường quyết định: có đủ các dạng cần thử", sau0 > 0 && sau1 > 0 && trong > 0 && nguoc > 0, "ca " + ca + ": đầu phun quyết định mà áp họng lớn hơn, không / có về bơm " + sau0 + " / " + sau1 + "; tủ trong vùng " + trong + "; ngược lại " + nguoc);
        k.Chu("TB đường quyết định: bảng thủy lực theo đúng đường, áp cuối = P_J", loi, "");
    }

    // ống cấp gãy khúc cùng cỡ: các nút giữa không có tên chữ, gọi lại vẫn giữ số
    static void TenHaiLan(ThuKiem k)
    {
        DuLieuQuet q = BaNhanh(); MangOng m; Ong(q, 3, 0, 0, 0, 100); Ong(q, 0, 0, 0, -20, 100); Ong(q, 0, -20, -9, -20, 100); Ong(q, -9, -20, -9, -30, 100); q.Nguon = new double[] { -9, -30, 0 };
        DauVaoMang dv = Dv(); dv.CachVung = "DaGiac"; dv.DaGiac = Khung(1, -3, 7, 11); m = DungDoThi.Dung(q, dv); KetQuaMang kq = GiaiMang.Giai(m, dv);
        Func<string> ten = delegate { return string.Join(" ", kq.Nut.ConvertAll(delegate(KqNut n) { return n.Nut + ":" + n.Nhan; }).ToArray()); };
        TrinhBayTl.DatTenNut(m, kq); string t1 = ten(); TrinhBayTl.DatTenNut(m, kq); k.Chu("TB ống cấp gãy khúc: đặt tên hai lần như một", ten(), t1);
    }

    static void Html(ThuKiem k)
    {
        DuLieuQuet q = BaNhanh(); Ong(q, 3, 0, 0, 0, 100); q.Nguon = new double[] { 0, 0, 0 }; MangOng m; KetQuaMang kq = Tinh(q, Dv(), out m);
        kq.So.BanVe = @"C:\ho so\mb.dwg"; string s = ThuyetMinhHtml.Tao(kq.So, "- [C1] nguyên văn"); k.Dung("TB thuyết minh nộp: chỉ tên file bản vẽ", s.Contains("Bản vẽ: mb.dwg<br>")); int truoc = -1; string sai = "";
        foreach (string x in new string[] { "Công trình:", ">1. TÍNH TOÁN THÔNG SỐ", ">2. SƠ ĐỒ KHÔNG GIAN", ">3. BẢNG TÍNH THỦY LỰC", ">4. KẾT QUẢ TÍNH TOÁN VÀ CHỌN BƠM", ">5. THỂ TÍCH BỂ", "id=\"kiem-tra\"", "id=\"phu-luc-can-cu\"", "id=\"cac-buoc-tinh\"" })
        { int j = s.IndexOf(x, StringComparison.Ordinal); if (j <= truoc) sai += x + " "; truoc = j; }
        k.Chu("TB thuyết minh đúng thứ tự hồ sơ", sai, "");
        k.Chua("TB ô cân bằng trải hết các cột", s, "colspan=\"10\""); k.Chua("TB ô Nhánh gộp dòng", s, "rowspan=\"5\"");
    }
}
