// Thử đọc dữ liệu: khoi_luong.json khớp vat_tu.json, phần người dùng sửa ghi ra đọc lại đúng, file riêng hỏng thì không bị ghi đè.
using System;
using System.IO;
using System.Linq;
using TKPCCC.KhoiLuong;

namespace TKPCCC.TinhToan
{
    public static class Thu07_DuLieu
    {
        public static BoDuLieu Mau(string rieng)
        {
            string g = Path.Combine(Environment.GetEnvironmentVariable("TKPCCC_KL_GOC"), "03_DU_LIEU");
            return BoDuLieu.Doc(Path.Combine(g, "vat_tu.json"), Path.Combine(g, "khoi_luong.json"), rieng);
        }

        public static void Chay(ThuKiem k)
        {
            BoDuLieu d = Mau("");
            k.Dung("mọi mã có mục có thật", d.VatTu.Values.All(v => d.Muc.Any(m => m.Ma == v.Muc)));
            k.Dung("mã cũ còn đủ", new[] { "BC_TT", "BC_KHOI", "SPR_DAU_UP", "HVT_TU", "NUOC_BOM_DIEN", "DAY_BC_10_FR", "DAY_NGUON_15", "ONG_DN100", "HS_NGHIEM_THU" }.All(m => d.Tim(m) != null));
            k.Dung("bốn loại dây tách chống cháy", d.Tim("DAY_BC_10").ChongChay == false && d.Tim("DAY_BC_10_FR").ChongChay == true && d.Tim("DAY_NGUON_15").ChongChay == false && d.Tim("DAY_NGUON_15_FR").ChongChay == true);
            k.Dung("mọi dây, cáp có cờ chống cháy", d.VatTu.Values.Where(v => v.Nhom == "day_tin_hieu" || v.Nhom == "day_nguon" || v.Nhom == "cap").All(v => v.ChongChay.HasValue));
            string sai = string.Join(", ", d.QuyTac.SelectMany(q => q.Tu.Keys.Concat(new[] { q.Ra, q.Thay, q.CanCo })).Where(m => m != "" && (m.StartsWith("nhom:") ? !d.VatTu.Values.Any(v => v.Nhom == m.Substring(5)) : d.Tim(m) == null)).ToArray());
            k.Dung("quy tắc trỏ mã, nhóm có thật: " + sai, sai == "");
            k.Dung("quy tắc trỏ quy ước có thật", d.QuyTac.SelectMany(q => new[] { q.Nhan, q.Chia }).Where(m => m != "").All(m => d.QuyUoc.Any(q => q.Ma == m)));
            k.Dung("gộp / tách trỏ mã có thật", d.GopTach.All(g => d.Tim(g.MaGop) != null && g.MaTach.Count > 0 && g.MaTach.All(m => d.Tim(m) != null)));
            k.Dung("mỗi mã tuyến một layer mẫu, tên không trùng", d.VatTu.Values.Where(v => v.Loai == "tuyen").All(v => d.LopMau.Count(l => l.Ma == v.Ma) == 1) && d.LopMau.Select(l => l.Ten).Distinct().Count() == d.LopMau.Count);
            k.Dung("bộ tên $. có layer của người dùng", d.LopMau.First(l => l.Ma == "DAY_BC_10_FR").BoTen["$."].StartsWith("$.1.FA-FR-SMOKE|") && d.LopMau.First(l => l.Ma == "ONG_DN25").BoTen["$."].StartsWith("$.2.9DN25|"));

            string thu = Path.Combine(Path.GetTempPath(), "kl_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(thu);
            try
            {
                string f = Path.Combine(thu, "mau_cua_toi.json");
                BoDuLieu a = Mau(f);
                a.GanLop["TUYEN DAY|3|HIDDEN"] = "DAY_BC_10"; a.GanBlock["DAU BAO|"] = "BC_KHOI"; a.BlockThay["BC_KHOI"] = "Đầu khói của tôi";
                a.QuyUoc.First(q => q.Ma == "HH_DAY").Tri = 7.5; a.QuyTac.First(q => q.Ma == "SPR_NAP_CHUP").Bat = true;
                a.ThemBlockGio(new BlockGioKl { Ten = "ong gio cty", Ma = "ONG_GIO_BK", Dai = "L", Rong = "W" });
                a.LuuRieng();
                BoDuLieu b = Mau(f);
                k.Dung("ghi rồi đọc lại đúng", b.GanLop["tuyen day|3|hidden"] == "DAY_BC_10" && b.GanBlock["DAU BAO|"] == "BC_KHOI" && b.BlockThay["BC_KHOI"] == "Đầu khói của tôi" && b.Tri("HH_DAY") == 7.5
                    && b.QuyTac.First(q => q.Ma == "SPR_NAP_CHUP").Bat && b.BlockGio.Any(g => g.Ten == "ong gio cty" && g.Dai == "L") && b.BlockGio.Any(g => g.Ten == "duct1110"));
                File.WriteAllText(f, "{ hỏng");
                BoDuLieu c = Mau(f); bool chan = false;
                try { c.LuuRieng(); } catch (IOException) { chan = true; }
                k.Dung("file riêng hỏng: báo lỗi, không ghi đè", c.LoiRieng != "" && chan && File.ReadAllText(f) == "{ hỏng");
            }
            finally { Directory.Delete(thu, true); }
        }
    }
}
