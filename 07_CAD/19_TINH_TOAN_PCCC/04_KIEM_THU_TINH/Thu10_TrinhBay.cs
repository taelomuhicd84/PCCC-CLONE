// Thử bảng hồ sơ + đổi tên nút (TrinhBayTl.DatTenNut, BANG_HO_SO) + thứ tự thuyết minh HTML, trên mạng tổng hợp.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class Thu10_TrinhBay
{
    public static void Chay(ThuKiem k) { Cut(k); ApHang(k); VeBom(k); BomThieu(k); BomLon(k); VungKhac(k); NhieuNguon(k); CaoTran(k); DauSoSanh(k); ThongSo(k); BeBom(k); XacNhan(k); Vong(k); Cung(k); HongRieng(k); ChiHong(k); NguonAo(k); Html(k); }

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

    static KetQuaMang Tinh(DuLieuQuet q, DauVaoMang dv, out MangOng m)
    {
        dv.CachVung = "DaGiac"; dv.DaGiac = new List<double[]> { new double[] { 1, -3 }, new double[] { 11, -3 }, new double[] { 11, 11 }, new double[] { 1, 11 } };
        m = DungDoThi.Dung(q, dv);
        KetQuaMang kq = GiaiMang.Giai(m, dv);
        if (kq.Loi.Count > 0) throw new Exception(kq.Loi[0]);
        TrinhBayTl.DatTenNut(m, kq); TrinhBayTl.DienSo(kq, m, dv, null);
        return kq;
    }
    static BangKq Bang(KetQuaMang kq, int i) { return kq.So.Bang.Find(delegate(BangKq b) { return b.Ten == TrinhBayTl.BANG_HO_SO[i]; }); }
    static string Cot(BangKq b, int c, string noi) { List<string> l = new List<string>(); foreach (string[] h in b.Hang) if (h.Length > c && (c > 0 || h[c] != "") && h.Length == b.Cot.Length) l.Add(h[c]); return string.Join(noi, l.ToArray()); }
    static string Het(BangKq b) { List<string> l = new List<string>(); foreach (string[] h in b.Hang) l.Add(string.Join("|", h)); return string.Join("\n", l.ToArray()); }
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
        k.Chu("TB P_B", Gia(Bang(kq, 2), "P_bơm"), SoVn.Viet(kq.PB, 4));
        BomChon c1 = TrinhBayTl.ChonBom(kq, Dv()); k.Chua("TB bơm chọn", Het(Bang(kq, 2)), "Q = " + SoVn.VietGon(c1.Q, 2) + " l/s (" + SoVn.VietGon(c1.Q * 3.6, 2) + " m³/h); H = " + SoVn.VietGon(c1.H, 1) + " m");
        k.Chua("TB bể", Het(Bang(kq, 3)), SoVn.Viet(kq.WBe, 2));

        k.Chua("TB Q bơm = lớn hơn của hai lưu lượng", Het(Bang(kq, 2)), "Q_bơm|" + SoVn.Viet(kq.Qbom, 3) + "|l/s|Trị số lớn hơn của hai lưu lượng trên");
        kq.Qbom += 5; TrinhBayTl.DienSo(kq, m, Dv(), null); k.Chua("TB Q bơm lấy của vùng khác thì nói rõ", Het(Bang(kq, 2)), "Khu vực khác cần lưu lượng lớn hơn");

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
        k.Dung("TB K7 thiếu áp hãng ⇒ KHÔNG ĐẠT, có q1 cần nhập", a.Muc == MucDat.KhongDat && a.GiaTri.Contains(" < ") && a.CanCu.Contains("B.1.9 gạch 4") && so.Success, a.GiaTri);
        dv.Q1 = So(so.Groups[1].Value); PhepKiem b = Tinh(q, dv, out m).So.Kiem.Find(x => x.Ten.StartsWith("K7 "));
        k.Dung("TB K7 nhập q1 ấy ⇒ đạt", b.Muc == MucDat.Dat && !b.GiaTri.Contains("nhập q1"), b.GiaTri);
    }

    static KetQuaMang TinhCut(DauVaoMang dv, out MangOng m) { DuLieuQuet q = BaNhanh(); Ong(q, 3, 0, 0, 0, 100); q.Nguon = new double[] { 0, 0, 0 }; return Tinh(q, dv, out m); }
    static PhepKiem Kiem(KetQuaMang kq, string ma) { return kq.So.Kiem.Find(x => x.Ten.StartsWith(ma + " ")); }
    static string In(PhepKiem p) { return p == null ? "(không có)" : p.Muc + ": " + p.GiaTri; }

    // ống về bơm bỏ trống: nói rõ P bơm chưa gồm đoạn này, kèm số mét đứng
    static void VeBom(ThuKiem k)
    {
        MangOng m; DauVaoMang dv = Dv(); KetQuaMang kq = TinhCut(dv, out m); PhepKiem p = Kiem(kq, "K22");
        k.Dung("TB K22 có ống về bơm ⇒ đạt, ghi ΣL, DN", p != null && p.Muc == MucDat.Dat && p.GiaTri == "ΣL = 54,65 m; DN125" && Het(Bang(kq, 2)).Contains(p.GiaTri), In(p));
        dv.VeBom.Clear(); kq = TinhCut(dv, out m); p = Kiem(kq, "K22");
        k.Dung("TB K22 trống ⇒ cảnh báo, ít nhất 6 m đứng", p != null && p.Muc == MucDat.CanhBao && p.GiaTri.Contains("CHƯA gồm") && p.GiaTri.Contains("ít nhất 6 m") && Het(Bang(kq, 2)).Contains("chưa nhập"), In(p));
    }

    // bơm / bể người dùng chọn nhỏ hơn cần: phép kiểm không đạt; tìm vùng bị cắt: không đạt
    static void BomThieu(ThuKiem k)
    {
        MangOng m; DauVaoMang dv = Dv(); KetQuaMang kq = TinhCut(dv, out m); PhepKiem p = Kiem(kq, "K21");
        k.Dung("TB K21 bơm tự chọn ⇒ đạt", p != null && p.Muc == MucDat.Dat && !p.GiaTri.Contains("<") && Kiem(kq, "K26") == null, In(p));
        foreach (int i in new int[] { 0, 1, 2 })
        {
            dv = Dv(); if (i == 0) dv.QBomChon = 1; else if (i == 1) dv.HBomChon = 2; else dv.VBeChon = 3; kq = TinhCut(dv, out m); p = Kiem(kq, "K21");
            k.Dung("TB K21 " + new string[] { "Q", "H", "bể" }[i] + " chọn nhỏ hơn cần ⇒ KHÔNG ĐẠT", p != null && p.Muc == MucDat.KhongDat && p.GiaTri.Split('<').Length == 2 && kq.So.KetLuan() == MucDat.KhongDat, In(p));
        }
        kq.VungChuaThu = 7; TrinhBayTl.DienSo(kq, m, dv, null); p = Kiem(kq, "K26"); k.Dung("TB K26 còn vùng chưa thử ⇒ KHÔNG ĐẠT", p != null && p.Muc == MucDat.KhongDat && p.GiaTri.Contains("7 khu vực"), In(p));
    }
    // áp lớn nhất theo cột áp bơm chọn: số do bộ giải ghi, bảng kiểm nói rõ theo H nào, không in handle
    static void BomLon(ThuKiem k)
    {
        MangOng m; DauVaoMang dv = Dv(); dv.HBomChon = 120; dv.Hong = Hong(false); DuLieuQuet q = BaNhanh(); Ong(q, 3, 0, 0, 0, 100); q.Nguon = new double[] { 0, 0, 0 }; Ong(q, 1, 0, 1, -3, 65); Tu(q, 1, -3);
        KetQuaMang kq = Tinh(q, dv, out m); string tu = m.Nut.Find(x => x.Loai == LoaiNut.Hong).Handle; List<string> dau = new List<string>(); foreach (NutMang n in m.Nut) if (n.Loai == LoaiNut.DauPhun) dau.Add(n.Handle);
        kq.HTinhMax = 1.2; kq.ApDauMax = 1.14; kq.ApTuMax = 1.188; kq.ApBoDieuKhien = 1.2; kq.DsTuVuot = new List<string> { tu + ": 1,1880 MPa" }; kq.DsDauVuot = new List<string> { dau[0] + ": 1,1000 MPa", dau[1] + ": 1,1400 MPa" };
        TrinhBayTl.DienSo(kq, m, dv, null); string sai = "";
        foreach (string ma in new string[] { "K6b", "K8", "K10", "K17" }) { PhepKiem p = Kiem(kq, ma); if (p == null || p.Muc == MucDat.Dat || !p.GiaTri.Contains("theo cột áp bơm chọn H = 120 m") || p.GiaTri.Contains(tu + ":") || p.GiaTri.Contains(dau[1])) sai += ma + " " + In(p) + " | "; }
        k.Chu("TB K6b, K8, K10, K17 theo cột áp bơm chọn, không in handle", sai, "");
        k.Chua("TB K6b đếm + số lớn nhất + tầng", Kiem(kq, "K6b").GiaTri, "2 đầu phun vượt, lớn nhất 1,140 MPa ở tầng 1");
        kq.HTinhMax = double.NaN; TrinhBayTl.DienSo(kq, m, dv, null); k.Dung("TB HTinhMax trống: không nhắc bơm chọn", !Kiem(kq, "K8").GiaTri.Contains("bơm chọn"), In(Kiem(kq, "K8")));
    }

    // Q bơm lấy của khu vực khác: nói ngay khu vực nào; khu vực gọn: thông tin khi bơm chọn đủ, cảnh báo khi không
    static void VungKhac(ThuKiem k)
    {
        MangOng m; DauVaoMang dv = Dv(); KetQuaMang kq = TinhCut(dv, out m); k.Dung("TB không có vùng gọn ⇒ không có K20", Kiem(kq, "K20") == null);
        KetQuaMang v = new KetQuaMang(); v.DauChuDao = kq.DauChuDao; v.N = 16; v.Stt = 98.2; v.Qct = kq.Qbom + 3; v.Qyc = 10; v.Qbom = v.Qct; v.PB = 0.1; v.PB_m = 10; v.NhanhQbom = "Q_CT + QVT";
        kq.VungQ = v; kq.Qbom = v.Qbom; TrinhBayTl.DienSo(kq, m, dv, null); string mong = "16 đầu phun ở tầng 1, Stt = 98,20 m²: đầu phun " + SoVn.Viet(v.Qct, 3) + " l/s";
        k.Chua("TB Q bơm: ghi vùng cho Q lớn nhất ở bảng", Het(Bang(kq, 2)), mong); k.Dung("TB Q bơm: ghi vùng ở bước tính", kq.So.Buoc.Exists(b => b.Ten == "Lưu lượng bơm" && b.ThaySo.Contains(mong)));
        kq.VungGon = v; TrinhBayTl.DienSo(kq, m, dv, null); PhepKiem p = Kiem(kq, "K20"); k.Dung("TB K20 bơm chọn đủ ⇒ thông tin", p != null && p.Muc == MucDat.ThongTin && p.GiaTri.Contains(mong), In(p));
        v.PB_m = 250; TrinhBayTl.DienSo(kq, m, dv, null); p = Kiem(kq, "K20"); k.Dung("TB K20 bơm chọn thiếu ⇒ cảnh báo, có Q, H cần", p.Muc == MucDat.CanhBao && p.GiaTri.Contains("H = 250,0 m"), In(p));
        v.PB = 2.5; v.PBMang = 0.02; TrinhBayTl.DienSo(kq, m, dv, null); p = Kiem(kq, "K20"); k.Dung("TB K20 có giải mạng: xét theo giải mạng, vẫn ghi số ½ Q", p.Muc == MucDat.ThongTin && p.GiaTri.Contains("H = 2,0 m theo giải mạng (chia ½ Q mỗi nửa vòng: 250,0 m)"), In(p));
    }

    // chiều cao phòng bỏ trống, đầu phun thấp xa trần: cảnh báo; hàng Z ghi hai cao độ
    static void CaoTran(ThuKiem k)
    {
        double[] cao = { double.NaN, 6.3, 6.4, 8, 5 }; MucDat[] mong = { MucDat.CanhBao, MucDat.Dat, MucDat.Dat, MucDat.CanhBao, MucDat.CanhBao }; string[] chu = { "dưới 10 m", "cách trần 0,3 m", "cách trần 0,4 m", "cách trần 2 m", "cao hơn trần 1 m" };
        for (int i = 0; i < cao.Length; i++)
        {
            MangOng m; DauVaoMang dv = Dv(); dv.CaoPhong = cao[i]; dv.ZBom = -3.2; KetQuaMang kq = TinhCut(dv, out m); PhepKiem p = Kiem(kq, "K23");
            k.Dung("TB K23 phòng cao " + cao[i] + ", đầu phun 6 m", p != null && p.Muc == mong[i] && p.GiaTri.Contains(chu[i]), In(p));
            if (i == 0) k.Chua("TB hàng Z ghi hai cao độ", Het(Bang(kq, 2)), "Chênh cao đầu phun (+6,00) với trục bơm (−3,20)|Z|");
        }
    }
    // dấu so sánh theo đúng kết quả; K1 hụt nói sửa ô nào; K5 theo tên đoạn của bảng; ống hút chưa nhập không ghi "đạt 2,8 m/s"
    static void DauSoSanh(ThuKiem k)
    {
        MangOng m; DauVaoMang dv = Dv(); dv.Qmin = 40; dv.I = 0.3; dv.Smin = 500; dv.OmegaMax = 1; dv.Hong = Hong(false); dv.Hong.QTia = 2; dv.Hong.CaoTia = 5; dv.Hong.SoTia = 2; dv.ApDungCt5 = false;
        KetQuaMang kq = TinhCut(dv, out m); kq.QctMang = 12.345; string sai = "";
        kq.Doan.Find(d => d.Nhan == "B-C").V = 11; TrinhBayTl.DienSo(kq, m, dv, null);
        foreach (string x in new string[] { "K1 <", "K2 <", "K3 <", "K4 >", "K9 <", "K15 <" }) { PhepKiem p = Kiem(kq, x.Split(' ')[0]); if (!p.GiaTri.Contains(" " + x.Split(' ')[1] + " ") || p.GiaTri.Contains("≥") || p.GiaTri.Contains("≤")) sai += x + ": " + In(p) + " | "; }
        k.Chu("TB dấu so sánh khi không đạt", sai, ""); PhepKiem k1 = Kiem(kq, "K1"), k5 = Kiem(kq, "K5"), k16 = Kiem(kq, "K16");
        k.Dung("TB K1 hụt: nói tăng q1, có số giải mạng", k1.Muc == MucDat.KhongDat && k1.GiaTri.Contains("tăng lưu lượng đầu chủ đạo q1") && k1.GiaTri.Contains("theo giải mạng 12,345"), In(k1));
        k.Dung("TB K5 tên đoạn của bảng, DN, tầng", k5.Muc == MucDat.KhongDat && k5.GiaTri.StartsWith("B-C (DN80, tầng 1): 11,00 m/s"), In(k5)); k.Dung("TB K5 chưa nhập ống hút: chỉ nêu DN cần", !k5.DieuKien.Contains("hút") && k5.GiaTri.Contains("ống hút chưa nhập, cần từ DN"), In(k5));
        k.Dung("TB K16 hai tia một tủ là giả thiết tính", k16.Muc == MucDat.ThongTin && k16.GiaTri.Contains("2 tủ khác nhau"), In(k16));
        dv = Dv(); dv.VeBom.Add(Ve(150, 2, true)); dv.VeBom[2].Hut = true; k5 = Kiem(TinhCut(dv, out m), "K5"); k.Dung("TB K5 có ống hút: kiểm 2,8 m/s", k5.DieuKien.Contains("ống hút ≤ 2,8") && !k5.GiaTri.Contains("chưa nhập"), In(k5));
    }

    // bảng thông số: căn cứ đúng Bảng 1 / 2 / 3, phép nhân hệ số viết rõ, K theo B.2.2 kèm nguồn, mô tả nhóm, các hàng điền tay
    static void ThongSo(ThuKiem k)
    {
        MangOng m; DauVaoMang dv = Dv(); dv.Nhom = "5"; dv.CaoPhong = 14; dv.CaoXep = 3; dv.I = 0.288; dv.Qmin = 54; dv.Smin = 90; dv.LMax = 3; dv.CanCuBang = Bang7336.TraNhom("5", 14, 3).CanCu;
        KetQuaMang kq = TinhCut(dv, out m); string s = "\n" + Het(Bang(kq, 0)) + "\n", r = Het(Bang(kq, 2));
        foreach (string x in new string[] { "|i|0,24 × 1,2 = 0,288|l/(s·m²)|TCVN 7336:2021 Bảng 2 CHÚ THÍCH 3\n", "|S|90|m²|TCVN 7336:2021 Bảng 1\n", "45 × 1,2 = 54|l/s|TCVN 7336:2021 Bảng 2 CHÚ THÍCH 3", "Phụ lục A: Kho chứa vật liệu không cháy trong bao bì dễ cháy. Kho vật liệu dễ cháy", "\nChiều cao phòng|H|14|m|",
            "\nChiều cao xếp hàng|h_x|3|m|", "|L_max|3|m|TCVN 7336:2021 Bảng 1\n", "|t|60|phút|TCVN 7336:2021 Bảng 1\n", "nhỏ hơn 50|(m·s)^0,5|TCVN 7336:2021 5.2.19", "Loại hệ sprinkler", "Nhiệt độ tác động", "Công năng, hàng hoá", "|K|0,6078\n(8 gpm/psi^0,5)|", "|P1 = (q1/(10·K))²|", "Số mặc định; đối chiếu",
            "|n ≥ S/Ω|" + Math.Ceiling(90 / kq.Omega - 1e-6) + "|cái|TCVN 7336:2021 B.3.2" }) k.Chua("TB thông số nhóm 5: " + x.Trim(), s, x);
        k.Chua("TB lưu lượng bơm nhỏ nhất dẫn Bảng 2", r, "54,000|l/s|TCVN 7336:2021 Bảng 2"); k.Dung("TB nhóm 5: không ô rỗng", Sach(kq));
        dv.I = 0.35; s = Het(Bang(TinhCut(dv, out m), 0)); k.Chua("TB i gõ tay: người thiết kế chọn, nêu số của bảng", s, "|i|0,35|l/(s·m²)|Người thiết kế chọn (Bảng 2: 0,288)");
        dv = Dv(); dv.CaoPhong = 13; ThongSoBang b3 = Bang7336.TraNhom("2", 13, double.NaN); dv.I = b3.I; dv.Qmin = b3.Q; dv.Smin = b3.S; dv.CanCuBang = b3.CanCu; s = Het(Bang(TinhCut(dv, out m), 0)) + "\n";
        k.Chua("TB phòng cao: S theo Bảng 3", s, "|S|" + SoVn.VietGon(b3.S, 2) + "|m²|TCVN 7336:2021 Bảng 3\n"); k.Chua("TB phòng cao: i theo Bảng 3", s, "|l/(s·m²)|TCVN 7336:2021 Bảng 3\n");
        dv = Dv(); dv.I = 0.18; dv.Qmin = 45; dv.Smin = 120; dv.CanCuBang = "TCVN 7336:2021 Bảng 1 × 1,5 (TCVN 7336:2021 Phụ lục A CHÚ THÍCH 4)"; kq = TinhCut(dv, out m); s = Het(Bang(kq, 0));
        k.Chua("TB tải trọng cháy nhóm 2 nhân 1,5", s, "|i|0,12 × 1,5 = 0,18|l/(s·m²)|TCVN 7336:2021 Bảng 1; Phụ lục A CHÚ THÍCH 4"); k.Chua("TB nhóm 2: danh sách dài không in trong bảng", s, "đối chiếu công năng với danh sách nhóm 2");
        k.Dung("TB nhóm 2: nguyên văn ở bước tính", kq.So.Buoc.Exists(x => x.Ten.StartsWith("Mô tả nhóm") && x.KetQua.Contains("Chợ, trung tâm thương mại, siêu thị, cửa hàng")));
        m.Nut[kq.DauChuDao].NguonK = "ghi_chu"; TrinhBayTl.DienSo(kq, m, dv, null); k.Chua("TB K đọc từ chữ trên bản vẽ ghi đúng nguồn", Het(Bang(kq, 0)), "Theo ghi chú chung (đoán) trên bản vẽ");
    }

    // bể đủ cho bơm đã chọn hút trong t; căn cứ bơm dự phòng, bù áp, số bể, cấp bù
    static void BeBom(ThuKiem k)
    {
        MangOng m; DauVaoMang dv = Dv(); dv.QBomChon = 59; KetQuaMang kq = TinhCut(dv, out m); BomChon c = TrinhBayTl.ChonBom(kq, dv); double can = kq.WBe + 3.6 * (59 - kq.Qbom);
        k.Dung("TB bể ≥ lượng bơm chọn hút trong 60 phút", c.VBe >= 59 * 3.6 - 1e-6 && c.VBe == Math.Ceiling(can - 1e-6), c.VBe + " / " + can); string v = Het(Bang(kq, 3)), r = Het(Bang(kq, 2));
        k.Chua("TB bảng bể ghi phần hút thêm", v, "Bơm chọn 59 l/s hút nhiều hơn số tính|" + SoVn.Viet(59 - kq.Qbom, 2) + "|1|"); k.Chua("TB một bể: 5.7.13", v, "5.7.13: đến 1.000 m³ được dùng một bể");
        k.Chua("TB cấp bù 24 h", v, "hạng A, B, C: ≥ " + SoVn.Viet(c.VBe / 24, 2) + " m³/h|" + SoVn.Viet(c.VBe / 86.4, 2) + "|24|"); k.Chua("TB cấp bù 36 h", v, "hạng D, E: ≥ " + SoVn.Viet(c.VBe / 36, 2) + " m³/h");
        foreach (string x in new string[] { "DP-01, động cơ diesel|01 máy", "H.3.1; TCVN 7336:2021 5.8.2", "ít nhất 40 lít: TCVN 7336:2021 5.7.4", "H.3.2", "ít nhất 02 ống" }) k.Chua("TB bảng bơm: " + x, r, x);
        dv.VBeChon = Math.Ceiling(kq.WBe); kq = TinhCut(dv, out m); PhepKiem p = Kiem(kq, "K21"); k.Dung("TB bể chọn đủ số tính nhưng bơm chọn hút cạn sớm ⇒ cảnh báo", p.Muc == MucDat.CanhBao && p.GiaTri.Contains("hút cạn bể"), In(p));
        dv.VBeChon = 1200; k.Chua("TB trên 1 000 m³: hai bể", Het(Bang(TinhCut(dv, out m), 3)), "ít nhất 2 bể");
    }
    // hai đường cấp 5.2.24; họng / nước ngoài nhà còn ở số mặc định: nhắc người thiết kế xác nhận
    static void XacNhan(ThuKiem k)
    {
        MangOng m; DauVaoMang dv = Dv(); KetQuaMang kq = TinhCut(dv, out m); PhepKiem p = Kiem(kq, "K24"); k.Dung("TB K24 hai trục cấp ⇒ đạt", p != null && p.Muc == MucDat.Dat, In(p));
        dv.SoTruc = 1; kq = TinhCut(dv, out m); p = Kiem(kq, "K24"); k.Dung("TB K24 một đường cấp ⇒ cảnh báo 5.2.24", p.Muc == MucDat.CanhBao && p.CanCu.EndsWith("5.2.24") && Kiem(kq, "K25") == null, In(p));
        List<ThamSo> ds = ThamSoTl.TaoMacDinh(null); TrinhBayTl.DienSo(kq, m, dv, ds); p = Kiem(kq, "K25"); k.Dung("TB K25 số mặc định ⇒ nhắc xác nhận cả hai", p != null && p.Muc == MucDat.CanhBao && p.GiaTri.Contains("Phụ lục B") && p.GiaTri.Contains("Bảng C.1"), In(p));
        k.Chua("TB bảng bể: họng chưa xác nhận", Het(Bang(kq, 3)), "Họng nước trong nhà|0,00||0,00|QCVN 10:2025/BCA 2.4.1, Phụ lục B: người thiết kế cần xác nhận");
        foreach (ThamSo t in ds) if (t.Ma == "TL_HONG_CO" || t.Ma == "TL_NGOAI_DIEN") t.Nguon = NguonSo.Nhap; TrinhBayTl.DienSo(kq, m, dv, ds); k.Dung("TB K25 người dùng đã chọn ⇒ thôi nhắc", Kiem(kq, "K25") == null);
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
        k.Chua("TB lăng, cuộn vòi", Het(Bang(kq, 0)), "P_VT = P_H7 + P_vòi|0,2100 + 0,0162"); k.Chua("TB cột áp hai đường", r, "gồm áp suất tại van họng 0,2262 MPa"); k.Chua("TB đường quyết định", r, kq.HongThang ? "đường họng quyết định" : "đường đầu phun quyết định");
        k.Chu("TB không cộng áp lăng vào đường đầu phun", Gia(Bang(kq, 2), "P_bơm"), SoVn.Viet(Math.Max(kq.PBSp, kq.PBHong), 4)); k.Dung("TB vòng: không ô rỗng", Sach(kq));
        double v = 0; foreach (string[] h in Bang(kq, 3).Hang) if (h[0].StartsWith("I")) v += So(h[3]); k.SoTuyetDoi("TB bể = họng + ngoài + sprinkler", v, kq.WBe, 0.02);
        ChuSach(k, "vòng + họng", kq);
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
        ChuSach(k, "cung", kq); k.Chu("TB cung: đủ N đầu", cd[cd.Length - 1], kq.N.ToString()); k.Chua("TB cung: nước từ phía kia của ống chính không tính vào nhánh", s, "phía kia của ống chính");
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
        k.Dung("TB cung: nút đi qua lần hai có dấu ', một tên một áp suất", lech == "" && Het(b).Contains("' = "), lech); ChuSach(k, "cung hai cỡ", kq);
    }

    // chữ nội bộ, ký hiệu hai nghĩa (PB của bơm / của nút B) không còn ở bước tính, phép kiểm, ghi chú, bảng TỔNG; nhánh nhập vào dẫn đúng đoạn ở bảng ĐOẠN
    static readonly Regex NOI_BO = new Regex(@"\bPB\b|\bPB_|Qbom|\bP_H\b|\bz_B\b|vùng tính|người dùng|plugin|\(TL_|\bCT\d|KE_HOACH|CHƯA CÓ|lõi web|\bhandle\b");
    static void ChuSach(ThuKiem k, string ten, KetQuaMang kq)
    {
        List<string> l = new List<string>(); foreach (string g in kq.So.GhiChu) l.Add(Regex.Replace(g, @" \(TL_\w+\)", "")); /* mã ô nhập trong câu của GiaiMang: ThuyetMinhHtml bỏ khi in */ BangKq doan = kq.So.Bang.Find(b => b.Ten == "ĐOẠN");
        foreach (BuocTinh b in kq.So.Buoc) l.AddRange(new string[] { b.Ten, b.CongThuc, b.KyHieu, b.ThaySo, b.KetQua, b.CanCu });
        foreach (PhepKiem p in kq.So.Kiem) l.AddRange(new string[] { p.Ten, p.DieuKien, p.GiaTri, p.CanCu });
        foreach (string[] h in kq.So.Bang.Find(b => b.Ten == "TỔNG").Hang) l.AddRange(h);
        for (int i = 0; i < 4; i++) l.Add(Het(Bang(kq, i)));
        string sai = ""; foreach (string s in l) if (s != null && NOI_BO.IsMatch(s) && !Regex.IsMatch(s, "^PB|\nPB")) sai += NOI_BO.Match(s).Value + " <- " + s.Substring(0, Math.Min(120, s.Length)) + "; ";
        k.Chu("TB chữ sạch: " + ten, sai, "");
        string s1 = Het(Bang(kq, 1)); sai = ""; foreach (Match x in Regex.Matches(s1, @"xem Phụ lục C, đoạn ([^);]+)\)")) foreach (string d in x.Groups[1].Value.Split(new string[] { ", " }, StringSplitOptions.None)) if (!doan.Hang.Exists(h => h[0] == d)) sai += d + " ";
        k.Dung("TB nhánh nhập vào dẫn đúng đoạn: " + ten, sai == "" && s1.Contains("xem Phụ lục C, đoạn ") == s1.Contains(" đầu phun; "), sai);
        k.Chu("TB dấu ' chỉ giải thích khi bảng có: " + ten, s1.Contains("(dấu '").ToString(), Regex.IsMatch(Cot(Bang(kq, 1), 1, " "), "'").ToString());
        foreach (string kt in Cot(Bang(kq, 1), 8, "\n").Split('\n')) if (!doan.Hang.Exists(h => h[4] == kt)) k.Loi("TB K_T in như bảng ĐOẠN: " + ten, kt);
    }
    static void NhieuNguon(ThuKiem k)
    {
        MangOng m; DauVaoMang dv = Dv(); KetQuaMang kq = TinhCut(dv, out m); ChuSach(k, "cụt", kq); k.Dung("TB một nguồn: không nói đường cấp khác", !Het(Bang(kq, 1)).Contains("ống góp"));
        double q = kq.QNguon; kq.QNguon = q + 5; TrinhBayTl.DienSo(kq, m, dv, null);
        k.Chua("TB nhiều nguồn: phần nước còn lại nhập ống góp", Het(Bang(kq, 1)), "Các đường cấp còn lại mang 5,000 l/s, nhập vào ống góp tại trạm bơm: tổng lưu lượng Q = " + SoVn.Viet(q, 3) + " + 5,000 = " + SoVn.Viet(q + 5, 3) + " l/s");
    }

    static void HongRieng(ThuKiem k)
    {
        DuLieuQuet q = BaNhanh(); Ong(q, 3, 0, 0, 0, 100); q.Nguon = new double[] { 0, 0, 0 }; MangOng m;
        Ong(q, 0, -20, 30, -20, 65); Tu(q, 30, -20); q.NguonHong = new double[] { 0, -20, 0 };
        DauVaoMang dv = Dv(); dv.Hong = Hong(true); KetQuaMang kq = Tinh(q, dv, out m);
        k.Dung("TB họng riêng có PB_VT", !double.IsNaN(kq.PBVt)); k.Chua("TB họng riêng: in PB_VT", Het(Bang(kq, 2)), SoVn.Viet(kq.PBVt, 4)); k.Dung("TB họng riêng: không ô rỗng", Sach(kq)); ChuSach(k, "họng riêng", kq);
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
        DauVaoMang dv = new DauVaoMang(); dv.Hong = Hong(false); dv.TPhut = 60;
        TrinhBayTl.DatTenNut(m, kq); TrinhBayTl.DienSo(kq, m, dv, null);
        k.Chu("TB chỉ họng: tên đoạn", Bang(kq, 1) == null ? "" : Cot(Bang(kq, 1), 1, " "), "1-A A-B");
        string s = ThuyetMinhHtml.Tao(kq.So, null); int i0 = s.IndexOf("<body>", StringComparison.Ordinal);
        foreach (string x in new string[] { "NaN", "Lỗi chặn", "sprinkler", "đầu phun" }) { int j = s.IndexOf(x, i0, StringComparison.OrdinalIgnoreCase); k.Dung("TB chỉ họng: thuyết minh không có \"" + x + "\"", j < 0, j < 0 ? "" : s.Substring(Math.Max(0, j - 80), 120)); }
        k.Chu("TB chỉ họng: P_B", Gia(Bang(kq, 2), "P_bơm"), "0,2760"); k.Chua("TB chỉ họng: bể", Het(Bang(kq, 3)), "18,72"); ChuSach(k, "chỉ họng", kq);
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
