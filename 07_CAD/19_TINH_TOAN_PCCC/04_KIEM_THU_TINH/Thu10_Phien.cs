// Thu10_Phien.cs — phiên thủy lực (PhienThuyLuc, mã THUẦN) của luồng hộp thoại: bảng tầng lệch lần quét, bảng PHƯƠNG ÁN theo PhuongAn hiện có,
// SuaTang / SuaDn (ống nằm, ống đứng, nhánh họng), SuaK (thẻ Đầu phun (K), 9.3 #9), giữ số nhập khi quét lại cùng bản vẽ hoặc lưu tên khác, bỏ khi PCCC_TT_GAN.
// Mỗi ca xoá trạng thái tĩnh của PhienThuyLuc trước khi chạy.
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
        SuaDnMoiLoai(k);
        SuaDnNhanhHong(k);
        SuaKPhien(k);
        TraKBanVe(k);
        QuetLaiVung(k);
        LuuTenKhac(k);
        GanBoSoNhap(k);
        BoKetQuaCu(k);
        NguonKVaoThuyetMinh(k);
        MoHinhNoiBang(k);
        NguonNhanQuetLai(k);
        ChiHong(k);
        BomChonVaDienTich(k);
        KieuSoDo(k);
        KChuThich(k);
        LuuSoNhap(k);
        GhiKRoiLui(k);
        Xoa();
    }

    static bool Co(List<string> ds, string con) { return ds.Exists(s => s.Contains(con)); }

    // hộp thoại quét lại không hỏi nguồn, vùng: khung không đổi thì giữ, đổi thì bỏ; nhãn "Nhận là" chỉ sống trong một bản vẽ
    static void NguonNhanQuetLai(ThuKiem k)
    {
        Xoa(); Mo("n.dwg");
        double[] ng = { -5, 0, 0 }, ng2 = { 0, 0, 0 };
        PhienThuyLuc.DatNguon(ng, null, new List<double[]> { ng2 });
        PhienThuyLuc.DatVung("DaGiac", new List<double[]> { new double[] { 0, 0 }, new double[] { 9, 0 }, new double[] { 9, 3 } }, 1);
        k.Dung("P-N nguồn thêm vào dữ liệu quét, DongQuet, KqJson", PhienThuyLuc.DuLieu.NguonThem.Count == 1 && PhienThuyLuc.DongQuet().Contains(" nguon_them=1 "), PhienThuyLuc.DongQuet());
        DuLieuQuet moi = Dq("n.dwg"); moi.Nguon = null;
        k.Dung("P-N quét lại cùng khung: giữ nguồn, nguồn thêm, vùng", PhienThuyLuc.GiuNguonVung(moi) && moi.Nguon == ng && moi.NguonThem.Count == 1 && moi.NguonThem[0] == ng2 && moi.CachVung == "DaGiac" && moi.DaGiac.Count == 3 && moi.TangVung == 1);
        PhienThuyLuc.TangNhap[1].GocX += 1;
        moi = Dq("n.dwg"); moi.Nguon = null;
        k.Dung("P-N đổi gốc tầng: bỏ nguồn, vùng và báo", !PhienThuyLuc.GiuNguonVung(moi) && moi.Nguon == null && moi.NguonThem.Count == 0 && moi.CachVung == "TuDong");
        PhienThuyLuc.DatNguon(null, null, new List<double[]> { ng2 });
        k.Dung("P-N nguồn tự chọn thì không có nguồn thêm", PhienThuyLuc.DuLieu.NguonThem.Count == 0);
        PhienThuyLuc.DatNhan("L:ONG", "ong");
        k.Dung("P-N cùng bản vẽ giữ nhãn", PhienThuyLuc.BatDauQuet(true) == PhienThuyLuc.DuLieu && PhienThuyLuc.Nhan.Count == 1 && PhienThuyLuc.DongQuet().Contains(" nhan=1 "));
        k.Dung("P-N bản vẽ khác xoá nhãn", PhienThuyLuc.BatDauQuet(false) == null && PhienThuyLuc.Nhan.Count == 0);
    }

    // bản vẽ chỉ có tủ: không hỏi số liệu sprinkler; không có gì thì vẫn hỏi và chỉ chỗ sửa
    static void ChiHong(ThuKiem k)
    {
        Xoa();
        DuLieuQuet dq = DqDn("h.dwg", true); dq.Dau.Clear();
        PhienThuyLuc.DatMoi(dq);
        DatSo("TL_HONG_SO_TIA", "2");
        List<string> loi = new List<string>();
        ThamSoTl.DocVao(PhienThuyLuc.DsThamSo, dq, null, null, loi);
        k.Dung("P-H chỉ có tủ: không thiếu số nào của sprinkler", loi.Count == 0, string.Join(" | ", loi.ToArray()));
        k.Dung("P-H chỉ có tủ: lưới không ô nào tô thiếu", !PhienThuyLuc.DsThamSo.Exists(t => t.Nguon == NguonSo.Thieu));
        k.Dung("P-H DongQuet chi_hong=1 + cảnh báo nêu thẻ Số quét được", PhienThuyLuc.DongQuet().Contains(" chi_hong=1 ") && dq.CanhBao[0].Contains("chỉ tính họng nước") && dq.CanhBao[0].Contains("Số quét được"));
        Xoa();
        DuLieuQuet trong = Dq("h2.dwg"); trong.Dau.Clear(); trong.Doan.Clear();
        PhienThuyLuc.DatMoi(trong);
        ThamSoTl.DocVao(PhienThuyLuc.DsThamSo, trong, null, null, loi = new List<string>());
        k.Dung("P-H quét trống: cảnh báo ống rồi tới đầu phun, vẫn hỏi nhóm nguy cơ", trong.CanhBao[0].StartsWith("Không nhận được ống") && trong.CanhBao[1].StartsWith("Không nhận được đầu phun, tủ") && Co(loi, "(TL_NHOM)"));
    }

    static void BomChonVaDienTich(ThuKiem k)
    {
        Xoa(); Mo("b.dwg");
        KetQuaMang kq = PhienThuyLuc.Tinh();
        k.Dung("P-B ô bơm trống: để ChonBom tự chọn, không cảnh báo", double.IsNaN(PhienThuyLuc.DauVao.QBomChon) && double.IsNaN(PhienThuyLuc.DauVao.VBeChon) && !Co(kq.CanhBao, "không đủ"));
        DatSo("TL_BOM_Q", "0,5"); DatSo("TL_BOM_H", "300"); DatSo("TL_BU_Q", "1"); DatSo("TL_BU_H", "90"); DatSo("TL_BE", "0,1");
        kq = PhienThuyLuc.Tinh();
        BomChon b = TrinhBayTl.ChonBom(kq, PhienThuyLuc.DauVao);
        k.Dung("P-B số chọn vào ChonBom", b.Q == 0.5 && b.H == 300 && b.QBu == 1 && b.HBu == 90 && b.VBe == 0.1);
        PhepKiem k21 = kq.So.Kiem.Find(p => p.Ten.StartsWith("K21")); k.Dung("P-B Q, bể nhỏ hơn tính ⇒ K21 không đạt; H đủ; không nhắc lại ở cảnh báo", k21.Muc == MucDat.KhongDat && k21.GiaTri.Contains("Q = 0,5") && k21.GiaTri.Contains("bể 0,1") && k21.GiaTri.Contains("H = 300,0 ≥") && !Co(kq.CanhBao, "không đủ"), k21.GiaTri + " | " + string.Join(" | ", kq.CanhBao.ToArray()));
        double s = PhienThuyLuc.DauVao.Smin;
        k.Dung("P-B diện tích thực trống = NaN", double.IsNaN(PhienThuyLuc.DauVao.SttThuc));
        DatSo("TL_STT_THUC", "24"); PhienThuyLuc.Tinh();
        k.So("P-B diện tích thực 24 m² vào DauVaoMang", PhienThuyLuc.DauVao.SttThuc, 24, 1e-12);
        DatSo("TL_STT_THUC", SoVn.VietGon(s + 1, 2)); PhienThuyLuc.Tinh();
        k.Dung("P-B diện tích thực ≥ S: bỏ qua + cảnh báo", double.IsNaN(PhienThuyLuc.DauVao.SttThuc) && Co(PhienThuyLuc.DauVao.CanhBaoVao, "TL_STT_THUC"));
    }

    static void KieuSoDo(ThuKiem k)
    {
        Xoa(); Mo("s.dwg");
        double u, v, u2, v2;
        PhienThuyLuc.PhepChieuSoDo().Chieu(1, 0, 0, out u, out v); PhepChieu.TrucDoDeu().Chieu(1, 0, 0, out u2, out v2);
        k.Dung("P-SD mặc định trục đo đều, chú thích ảnh theo kiểu", u == u2 && v == v2 && PhienThuyLuc.Tinh().So.ChuThichAnh.Contains("trục đo đều 30°/30°"));
        DatSo("TL_SD_KIEU", "Trục đo xiên (góc α, hệ số k)");
        PhienThuyLuc.PhepChieuSoDo().Chieu(1, 0, 0, out u, out v);
        k.Dung("P-SD trục đo xiên: x nằm ngang, chú thích có góc", Math.Abs(v) < 1e-9 && Math.Abs(u - 1) < 1e-9 && PhienThuyLuc.Tinh().So.ChuThichAnh.Contains("trục đo xiên góc 45°"));
        // hai tầng, ống tầng trên lùi 10 m theo y: trục đo đều chồng 7 m, trục đo xiên 45° × 0,5 chỉ chồng 0,54 m
        MangOng m = new MangOng();
        for (int t = 0; t < 2; t++)
        {
            TangQuet tq = new TangQuet(); tq.Chi = t; tq.CaoSan = 3 * t; m.Tang.Add(tq);
            for (int i = 0; i < 2; i++) { NutMang n = new NutMang(); n.X = 10 * i; n.Y = 10 - 10 * t; n.Z = 3 * t; n.Tang = t; m.Nut.Add(n); }
            DoanMang d = new DoanMang(); d.Tu = 2 * t; d.Toi = 2 * t + 1; m.Doan.Add(d);
        }
        PhienThuyLuc.Mang = m;
        double xien = PhienThuyLuc.DzTang(PhienThuyLuc.PhepChieuSoDo());
        DatSo("TL_SD_KIEU", ThamSoTl.SD_KIEU[0]);
        double deu = PhienThuyLuc.DzTang(PhienThuyLuc.PhepChieuSoDo());
        k.Dung("P-SD khoảng tách tầng theo phép chiếu đang chọn", deu > xien + 5, SoVn.VietGon(deu, 2) + " / " + SoVn.VietGon(xien, 2));
    }

    // chú thích chung "K = 8.0" là gpm/psi^0,5, thành trị số điền sẵn của TL_K (xoá trống ô cũng về số này)
    static void KChuThich(ThuKiem k)
    {
        Xoa();
        DuLieuQuet dq = Dq("k.dwg");
        ChuTho c = new ChuTho(); c.Tang = -1; c.Loai = "k_chung"; c.Chu = "ĐẦU PHUN SPRINKLER K = 8.0"; dq.Chu.Add(c);
        KGhiChu.Gan(dq); PhienThuyLuc.DatMoi(dq);
        ThamSo t = ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_K");
        k.Dung("P-K8 TL_K điền sẵn 8 gpm theo chú thích", t.GiaTri == "8" && t.GiaTriMacDinh == "8" && t.Nguon == NguonSo.BanVe, t.GiaTri + " " + t.Nguon);
        List<string> loi = new List<string>();
        k.So("P-K8 K dạng lõi", ThamSoTl.DocVao(PhienThuyLuc.DsThamSo, dq, null, null, loi).KMacDinh, Bang7336.DoiK(8, "gpm"), 1e-9);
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
        PhienThuyLuc.KNhap.Clear(); PhienThuyLuc.DnNhap.Clear(); PhienThuyLuc.DauBanVe = "";
        PhienThuyLuc.TuHopThoai = false; PhienThuyLuc.TangDangChon = -1; PhienThuyLuc.Nhan.Clear(); PhienThuyLuc.BanVeTang = "";
        foreach (string f in new string[] { "phien_a.dwg", "phien_b.dwg", "phien_moi.dwg", "n.dwg", "h.dwg", "v.dwg" }) System.IO.File.Delete(PhienThuyLuc.FileNhap(f)); // ca trước đã lưu số nhập
    }

    // ux8, an8, ux9, an3: số nhập theo bản vẽ, sống qua lần đóng AutoCAD và lần quét bản vẽ khác; khung của bản vẽ này không sang bản vẽ kia
    static void LuuSoNhap(ThuKiem k)
    {
        string dir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "tkpccc_so_nhap_" + Guid.NewGuid().ToString("N").Substring(0, 6)), a = System.IO.Path.Combine(dir, "a.dwg"), b = System.IO.Path.Combine(dir, "b.dwg"), bao;
        System.IO.Directory.CreateDirectory(dir);
        try
        {
            Xoa(); k.Dung("P-L bản vẽ chưa từng nhập: bảng tầng trống, không báo gì", PhienThuyLuc.DoiBanVe(a, out bao) && bao == "" && PhienThuyLuc.TangNhap.Count == 0, bao);
            Mo(DqDn(a, false)); DatSo("TL_NHOM", "3"); DatSo("TL_QMIN", "31,5");
            PhienThuyLuc.SuaK(new List<string> { PhienThuyLuc.DuLieu.Dau[0].Handle }, 5); PhienThuyLuc.SuaDn("P2#1", 32); PhienThuyLuc.DatNhan("L:ONG", "ong");
            DoanVeBom vb = new DoanVeBom(); vb.Dn = 100; vb.L = 12.5; vb.CaQ = true; PhienThuyLuc.VeBom.Add(vb); PhienThuyLuc.HangOng[100] = Bang7336.CacHangB2("han_dien", 100)[1];
            PhienThuyLuc.DatNguon(new double[] { -5, 0, 0 }, new double[] { 0, 0, 1 }, new List<double[]> { new double[] { 0, 0, 0 } });
            PhienThuyLuc.DatVung("DaGiac", new List<double[]> { new double[] { -1, -1 }, new double[] { 9.5, -1 }, new double[] { 9.5, 4 }, new double[] { -1, 4 } }, 1);
            KetQuaMang kq = PhienThuyLuc.Tinh(); if (!k.Dung("P-L tính không lỗi", kq.Loi.Count == 0, kq.Loi.Count > 0 ? kq.Loi[0] : "")) return;
            PhienThuyLuc.LuuPhuongAn("PA1"); double pb = kq.PB, q = kq.Qbom;
            k.Dung("P-L file nằm trong thư mục kết quả cạnh bản vẽ", PhienThuyLuc.FileNhap(a) == System.IO.Path.Combine(dir, "TKPCCC_TinhToan", "a.so_da_nhap.json") && System.IO.File.Exists(PhienThuyLuc.FileNhap(a)));

            Action<string> mo = delegate(string ca)
            {
                k.Dung(ca + ": mở lại bản vẽ, bảng tầng về và có báo", PhienThuyLuc.DoiBanVe(a, out bao) && bao.Contains("nạp lại") && PhienThuyLuc.TangNhap.Count == 2 && PhienThuyLuc.TangNhap[1].GocY == 100 && PhienThuyLuc.TangNhap[1].Khung[3] == 150 && PhienThuyLuc.TangNhap[1].CaoSan == 3.6, bao + PhienThuyLuc.TangNhap.Count);
                PhienThuyLuc.BatDauQuet(false); k.Dung(ca + ": nhãn Nhận là có trước khi quét", PhienThuyLuc.Nhan.Count == 1 && PhienThuyLuc.Nhan["l:ong"] == "ong", PhienThuyLuc.Nhan.Count.ToString());
                DuLieuQuet dq = DqDn(a, false); dq.Nguon = null; PhienThuyLuc.DatMoi(dq); KetQuaMang k2 = PhienThuyLuc.Tinh();
                k.Dung(ca + ": đủ K, DN, về bơm, hàng ống, phương án; tính ra đúng số cũ", SoNhap() == 5 && dq.Dau[0].K == 5 && MoiDn("P2#1", 32) && PhienThuyLuc.VeBom[0].CaQ && double.IsNaN(PhienThuyLuc.VeBom[0].KtGhiDe) && ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_QMIN").GiaTri == "31,5"
                    && dq.NguonThem.Count == 1 && dq.NguonHong != null && dq.CachVung == "DaGiac" && dq.DaGiac.Count == 4 && PhienThuyLuc.PhuongAn[0].Ten == "PA1" && PhienThuyLuc.PhuongAn[0].PB == pb && k2.PB == pb && k2.Qbom == q, SoNhap() + " " + dq.CachVung + " PB " + k2.PB + "/" + pb + (k2.Loi.Count > 0 ? k2.Loi[0] : ""));
                k.Dung(ca + ": bảng Số quét được nói đã dùng lại", Co(dq.CanhBao, "số nhập lần trước"));
            };
            Xoa(); mo("P-L đóng AutoCAD");

            PhienThuyLuc.BatDauQuet(false); PhienThuyLuc.DatMoi(DqDn(b, false)); Xoa(); PhienThuyLuc.DoiBanVe(b, out bao); DuLieuQuet db = DqDn(b, false); PhienThuyLuc.DatMoi(db); k.Dung("P-L lần trước chưa nhập gì: không nói đã dùng lại", !Co(db.CanhBao, "lần trước")); System.IO.File.Delete(PhienThuyLuc.FileNhap(b));
            Xoa(); mo("P-L mở lại lần nữa");
            // sang b.dwg mà chưa quét, quay lại; quét b rồi quay lại
            k.Dung("P-L sang bản vẽ khác: không còn khung của bản cũ", PhienThuyLuc.DoiBanVe(b, out bao) && bao == "" && PhienThuyLuc.TangNhap.Count == 0 && PhienThuyLuc.DuLieu.BanVe == a);
            PhienThuyLuc.ThemTang(); PhienThuyLuc.TangNhap[0].CaoOng = 3.3;
            PhienThuyLuc.BatDauQuet(false); k.Dung("P-L lệnh quét bản khác bị huỷ, quay lại: nhãn, tầng, kết quả còn", PhienThuyLuc.Nhan.Count == 0 && PhienThuyLuc.DoiBanVe(a, out bao) && bao == "" && PhienThuyLuc.TangNhap.Count == 2 && !PhienThuyLuc.CanQuetLai() && PhienThuyLuc.Nhan.Count == 1 && PhienThuyLuc.KetQua != null, PhienThuyLuc.Nhan.Count + " " + PhienThuyLuc.TangNhap.Count);
            k.Dung("P-L bảng tầng nhập dở của b còn", PhienThuyLuc.DoiBanVe(b, out bao) && PhienThuyLuc.TangNhap.Count == 1 && PhienThuyLuc.TangNhap[0].CaoOng == 3.3);
            PhienThuyLuc.BatDauQuet(false); PhienThuyLuc.DatMoi(DqDn(b, false)); k.Dung("P-L quét b: không số nào của a", SoNhap() == 0 && PhienThuyLuc.Nhan.Count == 0 && ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_NHOM").GiaTri == "", SoNhap().ToString());
            mo("P-L quét b rồi về a");

            System.IO.File.WriteAllText(PhienThuyLuc.FileNhap(a), "{ hỏng"); Xoa(); PhienThuyLuc.DoiBanVe(a, out bao); PhienThuyLuc.DatMoi(DqDn(a, false));
            k.Dung("P-L file hỏng: như bản vẽ mới, không lỗi", bao == "" && SoNhap() == 0 && PhienThuyLuc.Mang != null);
            string la = "{\"_tang\":[1,{\"goc\":\"x\"}],\"_k\":[2],\"_dn\":{\"a\":1,\"P2#1\":[\"x\",1]},\"_phuong_an\":[null,3],\"_ve_bom\":5,\"_nguon\":[1],\"TL_LA\":\"1\"}";
            System.IO.File.WriteAllText(PhienThuyLuc.FileNhap(a), la); Xoa(); PhienThuyLuc.DoiBanVe(a, out bao); PhienThuyLuc.DatMoi(DqDn(a, false)); k.Dung("P-L file sai kiểu: bỏ phần sai, không lỗi", SoNhap() == 0 && PhienThuyLuc.Mang != null, SoNhap().ToString());
            string g = System.IO.Path.Combine(dir, "khong_co", "TKPCCC_TinhToan"); System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(g)); System.IO.File.WriteAllText(g, ""); // chỗ thư mục là một file: không ghi được
            Xoa(); PhienThuyLuc.DatMoi(DqDn(System.IO.Path.Combine(dir, "khong_co", "c.dwg"), false)); k.Dung("P-L không ghi được: vẫn quét, tính bình thường", PhienThuyLuc.Mang != null);
        }
        finally { Xoa(); try { System.IO.Directory.Delete(dir, true); } catch (Exception) { } }
    }

    // an9: ghi K vào bản vẽ rồi Undo: lần quét sau không còn XData thì K sửa tay về lại, có báo; gán K khác thì không
    static void GhiKRoiLui(ThuKiem k)
    {
        Xoa(); Mo("phien_a.dwg");
        List<string> h = new List<string> { PhienThuyLuc.DuLieu.Dau[0].Handle, PhienThuyLuc.DuLieu.Dau[1].Handle };
        PhienThuyLuc.SuaK(h, 4); PhienThuyLuc.DaGhiK(h);
        DuLieuQuet dq = Dq("phien_a.dwg"); foreach (DauTho d in dq.Dau) if (h.Contains(d.Handle)) { d.K = 4; d.NguonK = "xdata"; }
        PhienThuyLuc.DatMoi(dq); k.Dung("P-U ghi K còn trong bản vẽ: không thành sửa tay", PhienThuyLuc.KNhap.Count == 0 && dq.CanhBao.Count == 0);
        PhienThuyLuc.BoNhap(new string[] { h[1] }, true, false);
        dq = Dq("phien_a.dwg"); PhienThuyLuc.DatMoi(dq);
        k.Dung("P-U lùi lệnh ghi: K sửa tay về lại, có báo; đầu đã gán lại bằng lệnh thì không", PhienThuyLuc.KNhap.Count == 1 && DauCua(h[0]).K == 4 && DauCua(h[0]).NguonK == "nhap" && double.IsNaN(DauCua(h[1]).K) && Co(dq.CanhBao, "1 đầu phun: K đã ghi"), PhienThuyLuc.KNhap.Count + " " + string.Join("|", dq.CanhBao.ToArray()));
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

    // Dq có ống 2, 4 là hai cạnh của một polyline "P2", hai ký hiệu ống đứng không tên; coTu: thêm tủ T1 cách ống nguồn 0,5 m
    static DuLieuQuet DqDn(string banVe, bool coTu)
    {
        DuLieuQuet dq = Dq(banVe);
        dq.Doan[1].Khoa = "P2#0"; dq.Doan[3].Khoa = "P2#1";
        foreach (OngDungTho o in dq.OngDung) { o.Ten = ""; o.DnXd = true; }
        if (coTu) { HongTho t = new HongTho(); t.Handle = "T1"; t.Tang = 0; t.X = -2.5; t.Y = 0.5; dq.Hong.Add(t); }
        return dq;
    }

    // quét lại giữ ô người dùng nhập, trừ cách chọn vùng: do lần quét quyết định
    static void QuetLaiVung(ThuKiem k)
    {
        Xoa();
        Mo("v.dwg"); DatSo("TL_VUNG", "Đa giác tự bấm"); DatSo("TL_SMIN", "77");
        PhienThuyLuc.DatMoi(Dq("v.dwg"));
        k.Dung("P-V quét lại: TL_VUNG theo lần quét, ô khác giữ", ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_VUNG").GiaTri == "Tự động (bất lợi nhất)" && ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_SMIN").GiaTri == "77",
            ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_VUNG").GiaTri + " " + ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_SMIN").GiaTri);
    }

    static void Mo(string banVe) { Mo(Dq(banVe)); }
    static void Mo(DuLieuQuet dq)
    {
        PhienThuyLuc.DatMoi(dq);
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
        // đổi nhóm mà quên Tính rồi lưu: dòng mới vẫn ghi nhóm đã tính, dòng lưu trước còn nguyên tên và số
        PhienThuyLuc.LuuPhuongAn("X1"); string nhomTinh = PhienThuyLuc.KetQua.Nhom;
        DatSo("TL_NHOM", "1"); PhienThuyLuc.LuuPhuongAn("X2");
        k.Dung("P-PA một kết quả lưu hai tên ⇒ hai dòng, cùng nhóm đã tính", PhienThuyLuc.PhuongAn.Count == 2 && PhienThuyLuc.PhuongAn[0].Ten == "X1" && PhienThuyLuc.PhuongAn[1].Ten == "X2"
            && nhomTinh == "3" && PhienThuyLuc.PhuongAn[1].Nhom == nhomTinh && PhienThuyLuc.PhuongAn[0].PB == k2.PB && PhienThuyLuc.PhuongAn[0].Qbom == k2.Qbom, PhienThuyLuc.PhuongAn.Count + " " + PhienThuyLuc.PhuongAn[0].Ten + " nhóm " + PhienThuyLuc.PhuongAn[0].Nhom);
        PhienThuyLuc.PhuongAn.Clear(); DatSo("TL_NHOM", "3");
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
        b.Ten = "Tầng 2"; k.Dung("P-T ThieuTang không lặp chữ tầng", PhienThuyLuc.ThieuTang(ds, out iT).StartsWith("Tầng 2 chưa có"), PhienThuyLuc.ThieuTang(ds, out iT));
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
        if (!k.Dung("P-K K mới tính không lỗi", k2.Loi.Count == 0, k2.Loi.Count > 0 ? k2.Loi[0] : "")) return;
        k.So("P-K trước khi đổi K: P nguồn = tính tay", k1.PNguon, PTay(Bang7336.DoiK(5.6, "gpm"), k1.Q1), 1e-9);
        k.So("P-K sau khi đổi K: P nguồn = tính tay với K mới", k2.PNguon, PTay(kMoi, k2.Q1), 1e-9);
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

    // P tại nguồn của Dq tính tay, 6 đầu đều hoạt động: hàng DN25 (y = 2,7) từ đầu xa nhất về T(0;0), hàng DN50 dò áp đầu xa cho áp tại T bằng nhau, rồi ống đứng 3,6 m + ống nguồn 5 m
    static double PTay(double kDau, double q1) { return PTay(kDau, q1, 25, 50, 3.6); }
    static double PTay(double kDau, double q1, int dnNhanh, int dnDung, double caoDung)
    {
        double k50 = Kt(50), q, qB, p = Hang(kDau, (q1 / kDau) * (q1 / kDau), Kt(dnNhanh), out q);
        p += q * q * 2.7 / (100 * k50);
        double lo = 0, hi = p;
        for (int i = 0; i < 200; i++) { double g = (lo + hi) / 2; if (Hang(kDau, g, k50, out qB) < p) lo = g; else hi = g; }
        Hang(kDau, lo, k50, out qB);
        return p + (q + qB) * (q + qB) * (caoDung / Kt(dnDung) + 5 / k50) / 100 + caoDung / 100;
    }
    // hàng 3 đầu cách 3 m tính từ đầu xa (áp p): áp tại gốc hàng, q = tổng lưu lượng
    static double Hang(double kDau, double p, double kt, out double q)
    {
        q = 0;
        for (int i = 0; i < 3; i++) { q += kDau * Math.Sqrt(p); p += q * q * 3 / (100 * kt); }
        return p;
    }
    static double Kt(int dn) { return Bang7336.OngMacDinh("khi_nuoc", dn).Kt; }

    // C3-7: K đoán phải thấy được trong kết quả (K11, bước P1, cảnh báo), hết khi người dùng nhập K
    static void NguonKVaoThuyetMinh(ThuKiem k)
    {
        Xoa();
        Mo("phien_a.dwg");
        double k80 = Bang7336.DoiK(80, "lpm_bar");
        string[] nguon = { "chu", "ten_block", "ghi_chu", "thuoc_tinh", "xdata", "thuoc_tinh" };
        List<string> moi = new List<string>();
        for (int i = 0; i < 6; i++) { DauTho d = PhienThuyLuc.DuLieu.Dau[i]; d.K = k80; d.NguonK = nguon[i]; moi.Add(d.Handle); }
        KetQuaMang kq = PhienThuyLuc.Tinh();
        if (!k.Dung("P-N tính không lỗi", kq.Loi.Count == 0, kq.Loi.Count > 0 ? kq.Loi[0] : "")) return;
        PhepKiem k11 = kq.So.Kiem.Find(c => c.Ten.StartsWith("K11"));
        k.Dung("P-N 3 đầu K đoán ⇒ K11 CẢNH BÁO, đếm đúng 3", k11.Muc == MucDat.CanhBao && k11.GiaTri.StartsWith("3 đầu"), k11.Muc + " " + k11.GiaTri);
        k.Dung("P-N cảnh báo K đoán vào kết quả, không báo K mặc định", kq.CanhBao.Exists(c => c.StartsWith("3 đầu phun lấy K đoán")) && !kq.CanhBao.Exists(c => c.Contains("lấy mặc định")), string.Join(" | ", kq.CanhBao.ToArray()));
        string nguonChuDao = PhienThuyLuc.DuLieu.Dau.Find(d => d.Handle == PhienThuyLuc.Mang.Nut[kq.DauChuDao].Handle).NguonK;
        k.Dung("P-N bước P1 ghi nguồn K của đầu chủ đạo", kq.So.Buoc.Exists(b => b.Ten == "Áp đầu chủ đạo" && b.CanCu.EndsWith("K đầu chủ đạo: " + KGhiChu.TenNguon(nguonChuDao))), KGhiChu.TenNguon(nguonChuDao));
        PhienThuyLuc.DuLieu.Dau[5].K = double.NaN; PhienThuyLuc.DuLieu.Dau[5].NguonK = "";
        kq = PhienThuyLuc.Tinh();
        k11 = kq.So.Kiem.Find(c => c.Ten.StartsWith("K11"));
        k.Dung("P-N vừa K mặc định vừa K đoán ⇒ K11 nêu cả hai", k11.Muc == MucDat.CanhBao && k11.GiaTri.Contains("K mặc định") && k11.GiaTri.Contains("3 đầu"), k11.GiaTri);
        PhienThuyLuc.SuaK(moi, k80);
        kq = PhienThuyLuc.Tinh();
        k11 = kq.So.Kiem.Find(c => c.Ten.StartsWith("K11"));
        k.Dung("P-N nhập K ở thẻ ⇒ K11 đạt, hết cảnh báo", k11.Muc == MucDat.Dat && !kq.CanhBao.Exists(c => c.Contains("K đoán") || c.Contains("lấy mặc định")), k11.GiaTri + " | " + string.Join(" | ", kq.CanhBao.ToArray()));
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
        PhienThuyLuc.DatMoi(Dq("phien_a.dwg"));
        k.Dung("P-D quét lại cùng bản vẽ ⇒ giữ DN65 của ống đứng có tên", MoiDn("dung:OD1#", 65));
    }

    static List<DoanMang> DoanCua(string dauKhoa) { return PhienThuyLuc.Mang.Doan.FindAll(d => d.Khoa.StartsWith(dauKhoa)); }
    static bool MoiDn(string dauKhoa, int dn) { List<DoanMang> ds = DoanCua(dauKhoa); return ds.Count > 0 && ds.TrueForAll(d => d.Dn == dn); }
    static string DnHien() { return string.Join(" ", PhienThuyLuc.Mang.Doan.ConvertAll(d => d.Khoa + "=" + d.Dn + d.NguonDn).ToArray()); }

    // B-11, B-12: DN sửa ở thẻ Đoạn ống có tác dụng đúng đoạn, giữ khi quét lại cùng bản vẽ, để trống ⇒ về DN của bản vẽ
    static void SuaDnMoiLoai(ThuKiem k)
    {
        Xoa();
        Mo(DqDn("phien_a.dwg", false));
        KetQuaMang kq = PhienThuyLuc.Tinh();
        if (!k.Dung("P-DN tính không lỗi", kq.Loi.Count == 0, kq.Loi.Count > 0 ? kq.Loi[0] : "")) return;
        double kDau = Bang7336.DoiK(5.6, "gpm"), q1 = kq.Q1;
        k.So("P-DN trước khi sửa: P nguồn = tính tay", kq.PNguon, PTay(kDau, q1), 1e-9);
        PhienThuyLuc.SuaDn("P2#1", 32);
        k.Dung("P-DN sửa một cạnh polyline ⇒ chỉ cạnh đó đổi, bỏ kết quả cũ", MoiDn("P2#1", 32) && MoiDn("P2#0", 50) && DoanCua("P2#1")[0].NguonDn == "nhap" && PhienThuyLuc.DnDaSua("P2#1")
            && !PhienThuyLuc.DnDaSua("P2#0") && PhienThuyLuc.KetQua == null, DnHien());
        k.So("P-DN nhánh DN32: P nguồn = tính tay", PhienThuyLuc.Tinh().PNguon, PTay(kDau, q1, 32, 50, 3.6), 1e-9);
        string dung = DoanCua("dung:")[0].Khoa;
        PhienThuyLuc.SuaDn(dung, 65);
        k.Dung("P-DN ống đứng không tên ⇒ cả trục DN65", MoiDn("dung:", 65) && DoanCua("dung:")[0].NguonDn == "nhap" && PhienThuyLuc.DnDaSua(dung), DnHien());
        k.So("P-DN ống đứng DN65: P nguồn = tính tay", PhienThuyLuc.Tinh().PNguon, PTay(kDau, q1, 32, 65, 3.6), 1e-9);
        PhienThuyLuc.DatMoi(DqDn("phien_a.dwg", false));
        k.Dung("P-DN quét lại cùng bản vẽ ⇒ bỏ kết quả cũ, giữ DN sửa tay", PhienThuyLuc.KetQua == null && MoiDn("P2#1", 32) && MoiDn("P2#0", 50) && MoiDn("dung:", 65), DnHien());
        k.So("P-DN sau khi quét lại: P nguồn = tính tay", PhienThuyLuc.Tinh().PNguon, PTay(kDau, q1, 32, 65, 3.6), 1e-9);
        PhienThuyLuc.SuaDn("P2#1", 40); PhienThuyLuc.SuaDn("P2#1", 0); PhienThuyLuc.SuaDn(DoanCua("dung:")[0].Khoa, 0);
        k.Dung("P-DN để trống ⇒ về DN + nguồn DN của bản vẽ dù đã sửa hai lần", MoiDn("P2#1", 25) && DoanCua("P2#1")[0].NguonDn == "xdata" && MoiDn("dung:", 50) && DoanCua("dung:")[0].NguonDn == "xdata"
            && PhienThuyLuc.DnNhap.Count == 0, DnHien());
        k.So("P-DN về DN bản vẽ: P nguồn như ban đầu", PhienThuyLuc.Tinh().PNguon, PTay(kDau, q1), 1e-9);
        PhienThuyLuc.SuaDn("P2#1", 32);
        DuLieuQuet dq = DqDn("phien_a.dwg", false);
        DoanTho them = new DoanTho(); them.Khoa = "P2#2"; them.Tang = 1; them.X1 = 9; them.Y1 = 2.7; them.X2 = 9; them.Y2 = 4; them.Dn = 25; dq.Doan.Add(them);
        PhienThuyLuc.DatMoi(dq);
        k.Dung("P-DN polyline đổi số cạnh ⇒ bỏ DN sửa tay và báo", PhienThuyLuc.DnNhap.Count == 0 && MoiDn("P2#1", 25) && dq.CanhBao.Exists(c => c.Contains("polyline đổi số cạnh")), DnHien() + " | " + string.Join(" | ", dq.CanhBao.ToArray()));
    }

    static void SuaDnNhanhHong(ThuKiem k)
    {
        Xoa();
        Mo(DqDn("phien_a.dwg", true)); DatSo("TL_HONG_SO_TIA", "1");
        KetQuaMang kq = PhienThuyLuc.Tinh();
        if (!k.Dung("P-DNH tính không lỗi", kq.Loi.Count == 0, kq.Loi.Count > 0 ? kq.Loi[0] : "")) return;
        k.Dung("P-DNH chưa sửa ⇒ DN nhánh họng theo TL_HONG_DN", MoiDn("hong:T1", 50) && DoanCua("hong:T1")[0].NguonDn == "hong", DnHien());
        PhienThuyLuc.SuaDn("hong:T1", 65); PhienThuyLuc.Tinh();
        k.Dung("P-DNH sửa DN nhánh họng ⇒ DN65, nguồn sửa tay", MoiDn("hong:T1", 65) && DoanCua("hong:T1")[0].NguonDn == "nhap", DnHien());
        PhienThuyLuc.DatMoi(DqDn("phien_a.dwg", true));
        k.Dung("P-DNH quét lại ⇒ giữ", MoiDn("hong:T1", 65), DnHien());
        PhienThuyLuc.SuaDn("hong:T1", 0);
        k.Dung("P-DNH để trống ⇒ theo TL_HONG_DN", MoiDn("hong:T1", 50) && DoanCua("hong:T1")[0].NguonDn == "hong", DnHien());
    }

    // xoá trống ô K ⇒ K, nguồn K của bản vẽ (không phải TL_K); K6 xét áp theo K riêng của đầu
    static void TraKBanVe(ThuKiem k)
    {
        Xoa();
        DuLieuQuet dq = Dq("phien_a.dwg"); double k80 = Bang7336.DoiK(80, "lpm_bar");
        dq.Dau[0].K = k80; dq.Dau[0].NguonK = "chu";
        Mo(dq);
        List<string> h0 = new List<string> { dq.Dau[0].Handle };
        PhienThuyLuc.SuaK(h0, 5); PhienThuyLuc.SuaK(h0, 6); PhienThuyLuc.SuaK(h0, double.NaN);
        k.Dung("P-KB đầu có nhãn K80, sửa hai lần rồi xoá trống ô ⇒ K80 của nhãn", dq.Dau[0].K == k80 && dq.Dau[0].NguonK == "chu" && PhienThuyLuc.KNhap.Count == 0, dq.Dau[0].NguonK + " " + dq.Dau[0].K);
        List<string> moi = dq.Dau.ConvertAll(d => d.Handle);
        PhienThuyLuc.SuaK(moi, 0.5);
        KetQuaMang kq = PhienThuyLuc.Tinh();
        if (!k.Dung("P-KB tính với K = 0,5 không lỗi", kq.Loi.Count == 0, kq.Loi.Count > 0 ? kq.Loi[0] : "")) return;
        PhepKiem k6 = kq.So.Kiem.Find(c => c.Ten.StartsWith("K6 "));
        double p1 = (kq.Q1 / 0.5) * (kq.Q1 / 0.5); // q1 = Ω·i không đổi theo K
        k.Dung("P-KB K6 dùng K riêng của đầu, không dùng TL_K", p1 > 1 && k6.Muc == MucDat.KhongDat && k6.GiaTri.Contains(": " + SoVn.VietGon(p1, 3) + " MPa"), k6.GiaTri + " mong " + p1);
    }

    static int SoNhap() { return PhienThuyLuc.KNhap.Count + PhienThuyLuc.DnNhap.Count + PhienThuyLuc.VeBom.Count + PhienThuyLuc.HangOng.Count + PhienThuyLuc.PhuongAn.Count; }

    // B-11: SAVEAS giữ mọi số nhập (DoiTen); bản vẽ khác thì không số nào đi theo
    static void LuuTenKhac(ThuKiem k)
    {
        Xoa();
        Mo(DqDn("phien_a.dwg", false));
        PhienThuyLuc.SuaK(new List<string> { PhienThuyLuc.DuLieu.Dau[0].Handle }, 5); PhienThuyLuc.SuaDn("P2#1", 32);
        DoanVeBom vb = new DoanVeBom(); vb.Dn = 50; vb.L = 100; PhienThuyLuc.VeBom.Add(vb);
        PhienThuyLuc.HangOng[50] = Bang7336.OngMacDinh("khi_nuoc", 50);
        KetQuaMang kq = PhienThuyLuc.Tinh();
        if (!k.Dung("P-TK tính không lỗi", kq.Loi.Count == 0, kq.Loi.Count > 0 ? kq.Loi[0] : "")) return;
        PhienThuyLuc.LuuPhuongAn("PA1");
        PhienThuyLuc.DoiTen("phien_moi.dwg", @"C:\kq_moi");
        k.Dung("P-TK lưu tên khác: phiên, kết quả, thư mục theo tên mới", PhienThuyLuc.BanVe == "phien_moi.dwg" && PhienThuyLuc.DuLieu.BanVe == "phien_moi.dwg" && PhienThuyLuc.KetQua == kq
            && kq.So.BanVe == "phien_moi.dwg" && PhienThuyLuc.ThuMucKq == @"C:\kq_moi");
        PhienThuyLuc.DatMoi(DqDn("phien_moi.dwg", false));
        k.Dung("P-TK quét lại sau khi lưu tên khác: giữ K, DN, Về bơm, hàng ống, phương án, nhóm", SoNhap() == 5 && PhienThuyLuc.DuLieu.Dau[0].K == 5 && MoiDn("P2#1", 32)
            && ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_NHOM").GiaTri == "1", SoNhap() + " " + DnHien());
        PhienThuyLuc.DatMoi(DqDn("phien_b.dwg", false));
        k.Dung("P-TK bản vẽ khác: không số nhập nào của bản vẽ cũ đi theo", SoNhap() == 0 && PhienThuyLuc.DuLieu.Dau[0].NguonK == "" && MoiDn("P2#1", 25)
            && ThamSoTl.Tim(PhienThuyLuc.DsThamSo, "TL_NHOM").GiaTri == "", SoNhap() + " " + DnHien());
    }

    // B-12: PCCC_TT_GAN ghi XData thì số sửa tay của đúng đối tượng đó nhường chỗ
    static void GanBoSoNhap(ThuKiem k)
    {
        Xoa();
        Mo(DqDn("phien_a.dwg", true));
        string dau = PhienThuyLuc.DuLieu.Dau[0].Handle, dung = DoanCua("dung:")[0].Khoa;
        PhienThuyLuc.SuaK(new List<string> { dau }, 5);
        PhienThuyLuc.SuaDn("P2#0", 65); PhienThuyLuc.SuaDn("P2#1", 32); PhienThuyLuc.SuaDn(dung, 65); PhienThuyLuc.SuaDn("hong:T1", 65);
        k.Dung("P-G trước khi gán: 1 K, 5 khoá DN (2 cạnh, 2 ký hiệu ống đứng, 1 tủ)", PhienThuyLuc.KNhap.Count == 1 && PhienThuyLuc.DnNhap.Count == 5, PhienThuyLuc.DnNhap.Count.ToString());
        k.Dung("P-G gán K cho ống ⇒ không bỏ số nào", PhienThuyLuc.BoNhap(new string[] { "P2", "T1", "OD0" }, true, false) == 0 && PhienThuyLuc.DnNhap.Count == 5);
        k.Dung("P-G gán DN một ký hiệu ống đứng ⇒ bỏ DN sửa tay cả trục", PhienThuyLuc.BoNhap(new string[] { "OD1" }, false, true) == 2 && PhienThuyLuc.DnNhap.Count == 3 && !PhienThuyLuc.DnDaSua(dung), PhienThuyLuc.DnNhap.Count.ToString());
        k.Dung("P-G gán DN polyline + tủ ⇒ bỏ mọi cạnh, đếm theo đối tượng", PhienThuyLuc.BoNhap(new string[] { "P2", "T1", "LẠ" }, false, true) == 2 && PhienThuyLuc.DnNhap.Count == 0, PhienThuyLuc.DnNhap.Count.ToString());
        k.Dung("P-G gán K đầu phun ⇒ bỏ K sửa tay", PhienThuyLuc.BoNhap(new string[] { dau }, true, false) == 1 && PhienThuyLuc.KNhap.Count == 0);
    }

    // đổi số liệu mà không quét lại thì kết quả cũ phải mất, số mới phải vào phép tính
    static void BoKetQuaCu(ThuKiem k)
    {
        Xoa();
        Mo("phien_a.dwg");
        KetQuaMang kq = PhienThuyLuc.Tinh();
        if (!k.Dung("P-KC tính không lỗi", kq.Loi.Count == 0, kq.Loi.Count > 0 ? kq.Loi[0] : "")) return;
        PhienThuyLuc.SuaTang(1, 7.2, 0);
        k.Dung("P-KC sửa cao độ tầng ⇒ bỏ kết quả cũ", PhienThuyLuc.KetQua == null);
        k.So("P-KC tầng 2 sàn 7,2 m: P nguồn = tính tay", PhienThuyLuc.Tinh().PNguon, PTay(Bang7336.DoiK(5.6, "gpm"), kq.Q1, 25, 50, 7.2), 1e-9);
        double[] ng = { -5, 0, 0 }, ngHong = { 0, 0, 1 };
        PhienThuyLuc.DatNguon(ng, ngHong);
        k.Dung("P-KC PCCC_TT_NGUON: nguồn sprinkler, nguồn mạch họng riêng vào số liệu, bỏ kết quả cũ", PhienThuyLuc.DuLieu.Nguon == ng && PhienThuyLuc.DuLieu.NguonHong == ngHong && PhienThuyLuc.KetQua == null);
    }
}
