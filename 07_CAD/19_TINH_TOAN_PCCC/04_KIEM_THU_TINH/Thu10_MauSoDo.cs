// Thu10_MauSoDo.cs — mẫu block, layer của sơ đồ chữa cháy (MauSd): khớp tên gõ, co cỡ, ánh xạ layer JSON, bảng layer gốc khớp hai sơ đồ. Phần DWG: thu_cad_tinh.ps1 lần 13.
using System;
using System.Collections.Generic;
using System.IO;
using TKPCCC.TinhToan;
using TKPCCC.TinhToan.ThuyLuc;

public class Thu10_MauSoDo
{
    public static void Chay(ThuKiem k)
    {
        // ----- khớp tên -----
        List<KeyValuePair<string, string>> kh = MauSd.DsKhoi(), ln = MauSd.DsLoai();
        Func<string, List<KeyValuePair<string, string>>, string> tim = (s, ds) => string.Join(",", MauSd.Tim(s, ds).ToArray());
        k.Chu("MSD gõ khoá", tim("van_giam_sat", kh), "VAN_GIAM_SAT");
        k.Chu("MSD gõ tên không dấu, đúng cả tên thì không lẫn van cổng OS&Y", tim("van cong", kh), "VAN_CONG");
        k.Chu("MSD gõ tên có dấu", tim("Van một chiều", kh), "VAN_1_CHIEU");
        k.Chu("MSD gõ thiếu, còn một tên", tim("tich ap", kh), "BINH_TICH_AP");
        k.Dung("MSD gõ chung chung: trả mọi tên khớp", MauSd.Tim("tiep nuoc", kh).Count == 2, tim("tiep nuoc", kh));
        k.Dung("MSD Enter, chữ lạ: không khớp", MauSd.Tim("  ", kh).Count == 0 && MauSd.Tim("cua so", kh).Count == 0);
        k.Chu("MSD loại nét không dấu", tim("ong chinh", ln) + " " + tim("chu dn", ln) + " " + tim("Bể nước", ln), "ONG_CHINH CHU_DN BE_NUOC");
        HashSet<string> ten = new HashSet<string>(); bool trong = false; foreach (KeyValuePair<string, string> p in kh) { trong |= p.Value.Trim() == ""; ten.Add(p.Value); }
        k.Dung("MSD mọi ký hiệu có tên, không trùng", !trong && ten.Count == kh.Count && kh.Count == KyHieuSd.Goc.Count, ten.Count + "/" + kh.Count);

        // ----- co cỡ -----
        KhoiSd van = KyHieuSd.Goc["VAN_CONG"], tu = KyHieuSd.Goc["TU_1"], nguoi = new KhoiSd(); NetPhang n = new NetPhang(); n.Kin = true;
        foreach (double[] d in new double[][] { new double[] { -250, -100, 0 }, new double[] { 250, -100, 0 }, new double[] { 250, 100, 0 }, new double[] { -250, 100, 0 } }) n.Dinh.Add(d);
        nguoi.Net.Add(n);
        double[] nam = MauSd.HopQuay(nguoi, 0), dung = MauSd.HopQuay(nguoi, Math.PI / 2);
        k.So("MSD van trên ống: co theo chiều dài", MauSd.TiLeCo(van, nam), 2 * van.Nua / 500, 1e-9);
        k.So("MSD quay 90° thì chiều dài là bề kia", MauSd.TiLeCo(van, dung), 2 * van.Nua / 200, 1e-9);
        k.So("MSD tủ: co theo chiều cao", MauSd.TiLeCo(tu, nam), (tu.Hop[3] - tu.Hop[1]) / 200, 1e-9);
        k.Dung("MSD hình nằm ngang một nét: co theo bề rộng; không có nét: 0", MauSd.TiLeCo(tu, new double[] { 0, 0, 100, 0 }) > 0 && MauSd.TiLeCo(van, new double[4]) == 0);
        KhoiSd tron = new KhoiSd(); NetPhang t = new NetPhang(); t.Kin = true; t.Dinh.Add(new double[] { -50, 0, 1 }); t.Dinh.Add(new double[] { 50, 0, 1 }); tron.Net.Add(t); double[] ht = MauSd.HopQuay(tron, 0.3);
        k.So("MSD vòng tròn: hộp bao tính cả cung", ht[3] - ht[1], 100, 0.03);
        k.Dung("MSD so hình: chính nó giống, lệch 0,001 hay thêm nét thì khác", MauSd.Giong(nguoi, nguoi) && !MauSd.Giong(nguoi, tron) && !MauSd.Giong(van, tu) && KhacNho(nguoi));

        // ----- ánh xạ layer -----
        string f = Path.Combine(Path.GetTempPath(), "mau_so_do_" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            k.Dung("MSD chưa có file: ánh xạ rỗng", MauSd.DocAnhXa(f).Count == 0);
            Dictionary<string, string> ax = new Dictionary<string, string>(); ax["ONG_CHINH"] = "ỐNG \"SPR\""; ax["LOAI_LA"] = "X"; ax["VAN"] = " "; MauSd.GhiAnhXa(f, ax); MauSd.AnhXa = MauSd.DocAnhXa(f);
            k.Dung("MSD ghi rồi đọc: giữ tên có dấu, bỏ loại lạ và tên trống", MauSd.AnhXa.Count == 1 && MauSd.AnhXa["ONG_CHINH"] == ax["ONG_CHINH"]);
            k.Chu("MSD tên layer vẽ", MauSd.TenLop("PCCC_TT_SD_ONG_DN65") + "|" + MauSd.TenLop("PCCC_TT_SD_BOM_ONG") + "|" + MauSd.TenLop("PCCC_TT_SD_ONG_DN50") + "|" + MauSd.TenLop("PCCC_TT_NOC"), ax["ONG_CHINH"] + "|" + ax["ONG_CHINH"] + "|PCCC_TT_SD_ONG_DN50|PCCC_TT_NOC");
            File.WriteAllText(f, "{\"lop\":"); bool nem = false; try { MauSd.DocAnhXa(f); } catch (InvalidDataException) { nem = true; }
            k.Dung("MSD JSON hỏng: ném lỗi có tên file", nem);
        }
        finally { MauSd.AnhXa.Clear(); File.Delete(f); }
        k.Dung("MSD layer 0, xref, layer riêng của plugin không làm tên thay", !MauSd.DungTen("0") && !MauSd.DungTen("KT|TUONG") && !MauSd.DungTen("pccc_tt_noc") && MauSd.DungTen("PCCC_ONG_DN50") && MauSd.DungTen("ONG NUOC"));

        // ----- bảng layer gốc khớp thứ hai sơ đồ vẽ ra (ONG_VE_BOM nét theo ống vẽ đầu tiên, bỏ qua bề dày) -----
        Dictionary<string, LopPhang> goc = new Dictionary<string, LopPhang>(); int soLop = 0; foreach (LoaiNet l in MauSd.Loai) foreach (KeyValuePair<string, LopPhang> p in l.Lop) { goc[p.Key] = p.Value; soLop++; }
        k.Dung("MSD mỗi layer gốc thuộc một loại nét", goc.Count == soLop);
        SoLieuBom sb = new SoLieuBom(); sb.Bom = new BomChon(); List<string> lech = new List<string>();
        foreach (HinhPhang h in new HinhPhang[] { HinhBom.Tao(sb), SoDoKg.Dung(Mang(), null, new DauVaoMang(), PhepChieu.TrucDoDeu(), 0, 0.25) })
        {
            foreach (KeyValuePair<string, LopPhang> p in h.Lop)
            {
                LopPhang g; if (!goc.TryGetValue(p.Key, out g)) lech.Add(p.Key + " thiếu trong bảng");
                else if (g.Mau != p.Value.Mau || g.Dut != p.Value.Dut || (g.Net != p.Value.Net && !p.Key.EndsWith("ONG_VE_BOM"))) lech.Add(p.Key + " " + p.Value.Mau + ":" + p.Value.Net + ":" + p.Value.Dut);
            }
            foreach (KhoiPhang b in h.Khoi) if (!goc.ContainsKey(MauSd.LopKhoi(b.Ten))) lech.Add("layer mẫu của " + b.Ten);
        }
        k.Dung("MSD bảng layer gốc khớp layer hai sơ đồ đang vẽ", lech.Count == 0, string.Join("; ", lech.ToArray()));

        // ----- hình người dùng thay: ảnh PNG vẽ theo -----
        HinhPhang mot = new HinhPhang(); mot.Lop[""] = new LopPhang(); KhoiPhang q = new KhoiPhang(); q.Ten = "VAN_CONG"; mot.Khoi.Add(q);
        string truoc = Convert.ToBase64String(VeGdi.Png(mot, 200, 200)); nguoi.Ten = "VAN_CONG"; KyHieuSd.TinhHop(nguoi); KyHieuSd.Thay["VAN_CONG"] = nguoi; string sau = Convert.ToBase64String(VeGdi.Png(mot, 200, 200)); KyHieuSd.Thay.Clear();
        k.Dung("MSD ảnh theo hình đã thay, bỏ thay thì về hình gốc", sau != truoc && Convert.ToBase64String(VeGdi.Png(mot, 200, 200)) == truoc);
    }

    static bool KhacNho(KhoiSd a)
    {
        KhoiSd b = new KhoiSd(); NetPhang n = new NetPhang(); n.Kin = true; foreach (double[] d in a.Net[0].Dinh) n.Dinh.Add((double[])d.Clone()); b.Net.Add(n);
        if (!MauSd.Giong(a, b)) return false;
        n.Dinh[2][0] += 0.001; return !MauSd.Giong(a, b);
    }

    // hai tầng, ống chính DN100, nhánh DN25 + một đoạn thiếu DN, ba đầu phun, một tủ
    static MangOng Mang()
    {
        DuLieuQuet q = new DuLieuQuet();
        for (int i = 0; i < 2; i++) { TangQuet t = new TangQuet(); t.Chi = i; t.Ten = "Tầng " + (i + 1); t.CaoSan = 4 * i; t.CaoOng = 3; q.Tang.Add(t); OngDungTho o = new OngDungTho(); o.Handle = "R" + i; o.Tang = i; o.X = 20; o.Ten = "OD1"; o.Dn = 100; q.OngDung.Add(o); }
        Action<int, double, double, double, double, int> ong = (t, x1, y1, x2, y2, dn) => { DoanTho d = new DoanTho(); d.Khoa = "H" + q.Doan.Count + "#0"; d.Tang = t; d.X1 = x1; d.Y1 = y1; d.X2 = x2; d.Y2 = y2; d.Dn = dn; d.NguonDn = dn > 0 ? "xdata" : ""; q.Doan.Add(d); };
        ong(0, 0, 0, 20, 0, 100); ong(1, 20, 0, 20, 12, 100);
        for (int i = 1; i <= 3; i++) { ong(1, 20, 3 * i, 26, 3 * i, i == 3 ? 0 : 25); DauTho d = new DauTho(); d.Handle = "D" + i; d.Tang = 1; d.X = 26; d.Y = 3 * i; d.Huong = i - 1; q.Dau.Add(d); }
        q.Nguon = new double[] { 0, 0, 0 };
        return DungDoThi.Dung(q, new DauVaoMang());
    }
}
