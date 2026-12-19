// Thu10_Phien.cs — phiên thủy lực (PhienThuyLuc, mã THUẦN) của luồng hộp thoại: bảng tầng lệch lần quét, bảng PHƯƠNG ÁN theo PhuongAn hiện có,
// SuaTang / SuaDn ống đứng, SuaK (thẻ Đầu phun (K), 9.3 #9), giữ ô nhập khi quét lại cùng bản vẽ. Mỗi ca xoá trạng thái tĩnh của PhienThuyLuc trước khi chạy.
using System;
using System.Collections.Generic;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class Thu10_Phien
{
    public static void Chay(ThuKiem k)
    {
        BangPa(k);
        TangLech(k);
        SuaDungVaGiuNhap(k);
        SuaKPhien(k);
        MoHinhNoiBang(k);
        Xoa();
    }

    // mục 5.5: nhấp đoạn trên 3D ⇒ tô dòng bảng ĐOẠN — Net3.Ma (khoá nối) phải là nhãn KqDoan ("1-2"), Nhan giữ "DN.." để vẽ chữ (mục 5.2)
    static void MoHinhNoiBang(ThuKiem k)
    {
        Xoa();
        Mo("phien_a.dwg");
        KetQuaMang kq = PhienThuyLuc.Tinh();
        if (!k.Dung("P-3D tính không lỗi", kq.Loi.Count == 0, kq.Loi.Count > 0 ? kq.Loi[0] : "")) return;
        Dictionary<int, string> nhanDoan = new Dictionary<int, string>();
        foreach (KqDoan d in kq.Doan) if (d.Doan >= 0 && !nhanDoan.ContainsKey(d.Doan)) nhanDoan[d.Doan] = d.Nhan;
        MoHinh3D mh = PhienThuyLuc.MoHinh;
        HashSet<string> nhan = new HashSet<string>(nhanDoan.Values), ma = new HashSet<string>();
        string sai = ""; int soTinh = 0, soDn = 0;
        foreach (Net3 n in mh.Net)
        {
            if (!string.IsNullOrEmpty(n.Nhan)) { if (n.Nhan.StartsWith("DN")) soDn++; else sai += "Nhan '" + n.Nhan + "' | "; }
            if (!n.Dam) { if (n.Ma != "") sai += "ngoài phần tính Ma '" + n.Ma + "' | "; continue; } // Dam = đoạn thuộc phần tính
            soTinh++;
            if (!nhan.Contains(n.Ma)) sai += "Ma '" + n.Ma + "' | ";
            else ma.Add(n.Ma);
        }
        k.Dung("P-3D mọi đoạn phần tính có Ma = nhãn bảng ĐOẠN, Nhan rỗng hoặc DN..", soTinh == nhanDoan.Count && soTinh > 0 && soDn > 0 && sai == "",
            soTinh + " nét / " + nhanDoan.Count + " đoạn; " + soDn + " chữ DN; " + sai);
        k.Dung("P-3D tập Ma phủ hết đoạn phần tính", ma.Count == nhan.Count, ma.Count + " / " + nhan.Count);
        int coMa = 0;
        foreach (Net3 n in MoHinhThuyLuc.Tao(PhienThuyLuc.Mang, null, 0).Net) if (n.Ma != "") coMa++;
        k.Dung("P-3D mô hình chưa tính ⇒ mọi Ma rỗng", coMa == 0, coMa + " nét có Ma");
    }

    static void Xoa()
    {
        PhienThuyLuc.DuLieu = null; PhienThuyLuc.Mang = null; PhienThuyLuc.KetQua = null; PhienThuyLuc.DauVao = null; PhienThuyLuc.MoHinh = null;
        PhienThuyLuc.DsThamSo = null; PhienThuyLuc.BanVe = ""; PhienThuyLuc.TangNhap.Clear(); PhienThuyLuc.PhuongAn.Clear();
        PhienThuyLuc.VeBom = new List<DoanVeBom>(); PhienThuyLuc.HangOng = new Dictionary<int, HangB2>();
        PhienThuyLuc.TuHopThoai = false; PhienThuyLuc.TangDangChon = -1;
    }

    // 2 tầng (sàn 0 và 3,6, tim ống 0): tầng 1 ống nguồn + ống đứng OD1 DN50; tầng 2 nhánh 2 × 3 đầu
    static DuLieuQuet Dq(string banVe)
    {
        DuLieuQuet dq = new DuLieuQuet(); dq.BanVe = banVe;
        for (int i = 0; i < 2; i++)
        {
            TangQuet t = new TangQuet(); t.Chi = i; t.Ten = (i + 1).ToString(); t.CaoSan = 3.6 * i; t.CaoOng = 0; t.GocX = 0; t.GocY = 100 * i;
            t.Khung = new double[] { -10, 100 * i - 10, 20, 100 * i + 50 }; dq.Tang.Add(t);
        }
        int h = 0;
        Func<int, double, double, double, double, int, DoanTho> ong = delegate(int tg, double x1, double y1, double x2, double y2, int dn)
        {
            DoanTho d = new DoanTho(); d.Khoa = "O" + (++h) + "#0"; d.Tang = tg; d.X1 = x1; d.Y1 = y1; d.X2 = x2; d.Y2 = y2; d.Dn = dn; d.NguonDn = "xdata"; dq.Doan.Add(d); return d;
        };
        ong(0, -5, 0, 0, 0, 50);
        ong(1, 0, 0, 0, 2.7, 50); ong(1, 0, 0, 9, 0, 50); ong(1, 0, 2.7, 9, 2.7, 25);
        foreach (double y in new double[] { 0, 2.7 })
            foreach (double x in new double[] { 3, 6, 9 }) { DauTho d = new DauTho(); d.Handle = "D" + (++h); d.Tang = 1; d.X = x; d.Y = y; dq.Dau.Add(d); }
        for (int t = 0; t < 2; t++) { OngDungTho o = new OngDungTho(); o.Handle = "OD" + t; o.Ten = "OD1"; o.Tang = t; o.Dn = 50; dq.OngDung.Add(o); }
        dq.Nguon = new double[] { -5, 0, 0 };
        return dq;
    }

    static void DatSo(string ma, string gt)
    {
        ThamSo t = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, ma);
        if (t != null) { t.GiaTri = gt; t.Nguon = NguonSo.Nhap; }
        ThamSoTl.CapNhatTraBang(PhienThuyLuc.DsThamSo);
    }

    static void Mo(string banVe)
    {
        PhienThuyLuc.DatMoi(Dq(banVe));
        PhienThuyLuc.TangNhap.Clear();
        foreach (TangQuet t in PhienThuyLuc.DuLieu.Tang)
        {
            TangQuet c = new TangQuet(); c.Chi = t.Chi; c.Ten = t.Ten; c.GocX = t.GocX; c.GocY = t.GocY; c.CaoSan = t.CaoSan; c.CaoOng = t.CaoOng;
            c.Khung = (double[])t.Khung.Clone(); PhienThuyLuc.TangNhap.Add(c);
        }
        DatSo("TL_NHOM", "1");
    }

    static BangKq BangPaCua(KetQuaMang kq)
    {
        if (kq == null || kq.So == null) return null;
        foreach (BangKq b in kq.So.Bang) if (b.Ten == "PHƯƠNG ÁN") return b;
        return null;
    }

    static void BangPa(ThuKiem k)
    {
        Xoa();
        Mo("phien_a.dwg");
        KetQuaMang k1 = PhienThuyLuc.Tinh();
        if (!k.Dung("P-PA tính lần 1 không lỗi", k1.Loi.Count == 0, k1.Loi.Count > 0 ? k1.Loi[0] : "")) return;
        PhienThuyLuc.LuuPhuongAn("PA1");
        BangKq b = BangPaCua(PhienThuyLuc.KetQua);
        k.Dung("P-PA Lưu PA1 ⇒ bảng PHƯƠNG ÁN có trong KetQua.So (1 PA + dòng max)", b != null && b.Hang.Count == 2, b == null ? "không có bảng" : b.Hang.Count + " dòng");
        DatSo("TL_NHOM", "3");
        KetQuaMang k2 = PhienThuyLuc.Tinh();
        if (!k.Dung("P-PA tính lần 2 không lỗi", k2.Loi.Count == 0, k2.Loi.Count > 0 ? k2.Loi[0] : "")) return;
        PhienThuyLuc.LuuPhuongAn("PA2");
        b = BangPaCua(PhienThuyLuc.KetQua);
        double qMax = Math.Max(k1.Qbom, k2.Qbom), pMax = Math.Max(k1.PB, k2.PB);
        bool dung = b != null && b.Hang.Count == 3 && b.Hang[2][4] == SoVn.Viet(qMax, 2) && b.Hang[2][5] == SoVn.Viet(pMax, 3);
        k.Dung("P-PA Lưu PA2 ⇒ dòng 'Bơm chọn = max' = max Qbom, max PB của 2 PA", dung,
            b == null ? "không có bảng" : b.Hang.Count + " dòng; max " + b.Hang[b.Hang.Count - 1][4] + " / " + b.Hang[b.Hang.Count - 1][5] + " mong " + SoVn.Viet(qMax, 2) + " / " + SoVn.Viet(pMax, 3));
        int soBang = 0; foreach (BangKq x in PhienThuyLuc.KetQua.So.Bang) if (x.Ten == "PHƯƠNG ÁN") soBang++;
        k.Dung("P-PA chỉ một bảng PHƯƠNG ÁN", soBang == 1, soBang.ToString());
        PhienThuyLuc.XoaPhuongAn("PA1");
        b = BangPaCua(PhienThuyLuc.KetQua);
        k.Dung("P-PA Xoá PA1 ⇒ bảng còn PA2 + max", b != null && b.Hang.Count == 2 && b.Hang[0][0] == "PA2", b == null ? "không có bảng" : b.Hang.Count + " dòng");
        PhienThuyLuc.XoaPhuongAn("PA2");
        k.Dung("P-PA Xoá hết ⇒ không còn bảng PHƯƠNG ÁN", BangPaCua(PhienThuyLuc.KetQua) == null);
        // quét lại cùng bản vẽ: giữ PA + ô nhập; bản vẽ khác: xoá PA
        PhienThuyLuc.LuuPhuongAn("PA3");
        PhienThuyLuc.DatMoi(Dq("phien_a.dwg"));
        k.Dung("P-PA quét lại cùng bản vẽ: giữ PA + TL_NHOM", PhienThuyLuc.PhuongAn.Count == 1 && ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_NHOM").GiaTri == "3");
        PhienThuyLuc.DatMoi(Dq("phien_b.dwg"));
        k.Dung("P-PA bản vẽ khác: xoá PA", PhienThuyLuc.PhuongAn.Count == 0);
    }

    static void TangLech(ThuKiem k)
    {
        Xoa();
        Mo("phien_a.dwg");
        k.Dung("P-T bảng tầng khớp ⇒ không cần quét lại", !PhienThuyLuc.CanQuetLai());
        PhienThuyLuc.SuaTang(1, 7.2, 0);
        k.So("P-T SuaTang khớp ⇒ DuLieu tầng 2 sàn 7,2", PhienThuyLuc.DuLieu.Tang[1].CaoSan, 7.2, 1e-12);
        PhienThuyLuc.SuaTang(1, 3.6, 0);
        PhienThuyLuc.XoaTang(0);
        k.Dung("P-T xoá dòng ⇒ cần quét lại", PhienThuyLuc.CanQuetLai());
        PhienThuyLuc.SuaTang(0, 7.2, 0);
        k.Dung("P-T SuaTang khi lệch ⇒ không ghi đè tầng 1 đã quét", PhienThuyLuc.DuLieu.Tang[0].CaoSan == 0 && PhienThuyLuc.DuLieu.Tang[1].CaoSan == 3.6,
            PhienThuyLuc.DuLieu.Tang[0].CaoSan + " / " + PhienThuyLuc.DuLieu.Tang[1].CaoSan);
        KetQuaMang kq = PhienThuyLuc.Tinh();
        k.Dung("P-T Tính khi lệch ⇒ lỗi chặn 'quét lại'", kq.Loi.Count > 0 && kq.Loi[0].Contains("quét lại"), kq.Loi.Count > 0 ? kq.Loi[0] : "không lỗi");
        // ThieuTang dùng chung hộp thoại + lệnh: thiếu cao ống, thiếu sàn, nhiều tầng thiếu khung
        List<TangQuet> ds = new List<TangQuet>();
        TangQuet a = new TangQuet(); a.Ten = "1"; a.CaoSan = 0; a.CaoOng = 3; ds.Add(a);
        int iT;
        k.Dung("P-T ThieuTang 1 tầng không khung ⇒ đủ", PhienThuyLuc.ThieuTang(ds, out iT) == "" && iT == -1);
        a.Khung = new double[] { 0, 0, 1, 1 };
        TangQuet b = new TangQuet(); b.Ten = "2"; b.CaoSan = double.NaN; b.CaoOng = 3; b.Khung = new double[] { 0, 0, 1, 1 }; ds.Add(b);
        k.Dung("P-T ThieuTang thiếu sàn tầng 2", PhienThuyLuc.ThieuTang(ds, out iT).Contains("cao độ sàn") && iT == 1);
        b.CaoSan = 3.6; a.Khung = null;
        k.Dung("P-T ThieuTang 2 tầng, tầng 1 không khung", PhienThuyLuc.ThieuTang(ds, out iT).Contains("khung") && iT == 0);
    }

    static DauTho DauCua(string h) { foreach (DauTho d in PhienThuyLuc.DuLieu.Dau) if (d.Handle == h) return d; return null; }

    // SuaK: mọi đầu ⇒ "nhap" + KNhap + nút mạng mang K; giữ khi quét lại cùng bản vẽ; NaN trả K bản vẽ; DaGhiK ⇒ "xdata"; bản vẽ khác ⇒ xoá
    static void SuaKPhien(ThuKiem k)
    {
        Xoa();
        Mo("phien_a.dwg");
        KetQuaMang k1 = PhienThuyLuc.Tinh();
        if (!k.Dung("P-K tính không lỗi", k1.Loi.Count == 0, k1.Loi.Count > 0 ? k1.Loi[0] : "")) return;
        DauVaoMang dv0 = ThamSoTl.DocVao(PhienThuyLuc.DsThamSo, PhienThuyLuc.DuLieu, PhienThuyLuc.VeBom, PhienThuyLuc.HangOng, new List<string>());
        k.Dung("P-K đầu không K + TL_K mặc định ⇒ cảnh báo K mặc định", dv0.CanhBaoVao.Exists(c => c.Contains("lấy mặc định")));
        List<string> moi = new List<string>();
        foreach (DauTho d in PhienThuyLuc.DuLieu.Dau) moi.Add(d.Handle);
        double kMoi = Bang7336.DoiK(5.6, "gpm") / 2;
        PhienThuyLuc.SuaK(moi, kMoi);
        bool nhap = true;
        foreach (DauTho d in PhienThuyLuc.DuLieu.Dau) if (d.NguonK != "nhap" || d.K != kMoi) nhap = false;
        k.Dung("P-K SuaK mọi đầu ⇒ nhap, KNhap đủ, bỏ kết quả cũ", nhap && PhienThuyLuc.KNhap.Count == moi.Count && PhienThuyLuc.KetQua == null, PhienThuyLuc.KNhap.Count + " / " + moi.Count);
        bool nut = true; int soNut = 0;
        foreach (NutMang n in PhienThuyLuc.Mang.Nut) if (n.Loai == LoaiNut.DauPhun) { soNut++; if (n.K != kMoi) nut = false; }
        k.Dung("P-K mạng dựng lại mang K mới", nut && soNut == moi.Count, soNut + " nút đầu");
        DauVaoMang dv = ThamSoTl.DocVao(PhienThuyLuc.DsThamSo, PhienThuyLuc.DuLieu, PhienThuyLuc.VeBom, PhienThuyLuc.HangOng, new List<string>());
        k.Dung("P-K mọi đầu có K ⇒ không cảnh báo K mặc định", !dv.CanhBaoVao.Exists(c => c.Contains("lấy mặc định")));
        KetQuaMang k2 = PhienThuyLuc.Tinh();
        k.Dung("P-K K đổi ⇒ P nguồn đổi", k2.Loi.Count == 0 && Math.Abs(k2.PNguon - k1.PNguon) > 1e-6, k1.PNguon + " → " + k2.PNguon);
        PhienThuyLuc.DatMoi(Dq("phien_a.dwg"));
        nhap = true;
        foreach (DauTho d in PhienThuyLuc.DuLieu.Dau) if (d.NguonK != "nhap" || d.K != kMoi) nhap = false;
        k.Dung("P-K quét lại cùng bản vẽ ⇒ giữ K sửa", nhap);
        PhienThuyLuc.SuaK(new List<string> { moi[0] }, double.NaN);
        DauTho d0 = DauCua(moi[0]);
        k.Dung("P-K xoá ô ⇒ trả K bản vẽ (TL_K)", d0.NguonK == "" && double.IsNaN(d0.K) && !PhienThuyLuc.KNhap.ContainsKey(moi[0]), d0.NguonK + " " + d0.K);
        PhienThuyLuc.DaGhiK(new List<string> { moi[1] });
        DauTho d1 = DauCua(moi[1]);
        k.Dung("P-K DaGhiK ⇒ xdata, bỏ khỏi KNhap", d1.NguonK == "xdata" && d1.K == kMoi && !PhienThuyLuc.KNhap.ContainsKey(moi[1]) && PhienThuyLuc.KNhap.Count == moi.Count - 2);
        PhienThuyLuc.DatMoi(Dq("phien_b.dwg"));
        nhap = false;
        foreach (DauTho d in PhienThuyLuc.DuLieu.Dau) if (d.NguonK == "nhap") nhap = true;
        k.Dung("P-K bản vẽ khác ⇒ xoá K sửa", PhienThuyLuc.KNhap.Count == 0 && !nhap);
    }

    static void SuaDungVaGiuNhap(ThuKiem k)
    {
        Xoa();
        Mo("phien_a.dwg");
        KetQuaMang k1 = PhienThuyLuc.Tinh();
        if (!k.Dung("P-D tính không lỗi", k1.Loi.Count == 0, k1.Loi.Count > 0 ? k1.Loi[0] : "")) return;
        PhienThuyLuc.SuaDn("dung:OD1#0", 65);
        bool dn65 = true; int soDung = 0;
        foreach (DoanMang d in PhienThuyLuc.Mang.Doan) if (d.Khoa.StartsWith("dung:OD1#")) { soDung++; if (d.Dn != 65) dn65 = false; }
        k.Dung("P-D SuaDn khoá dung ⇒ mọi đoạn OD1 DN65", soDung > 0 && dn65 && PhienThuyLuc.KetQua == null, soDung + " đoạn");
        KetQuaMang k2 = PhienThuyLuc.Tinh();
        k.Dung("P-D ống đứng to hơn ⇒ P nguồn giảm", k2.Loi.Count == 0 && k2.PNguon < k1.PNguon, k1.PNguon + " → " + k2.PNguon);
    }
}
