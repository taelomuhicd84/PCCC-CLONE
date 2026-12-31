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

        static int SoQuyTac(string f)
        {
            return ((System.Collections.IDictionary)((System.Collections.Generic.Dictionary<string, object>)new System.Web.Script.Serialization.JavaScriptSerializer().DeserializeObject(File.ReadAllText(f)))["quy_tac"]).Count;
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

            k.Dung("hao hụt mặc định theo bảng của người dùng: ống 20, dây 10, ống luồn 10, cáp 5, tôn 0", d.BoHaoHut == BoDuLieu.BO_BANG && new[] { "HH_ONG", "HH_DAY", "HH_LUON_NHUA", "HH_LUON_KL", "HH_CAP", "HH_TON" }.Select(d.Tri).SequenceEqual(new double[] { 20, 10, 10, 10, 5, 0 }));
            k.Dung("mỗi số hao hụt ghi nguồn của cả hai bộ", d.QuyUoc.Where(q => q.Ma.StartsWith("HH_")).All(q => !double.IsNaN(q.DinhMuc) && q.Nguon != "" && q.NguonDm.Contains("TT 38/2026")) && d.QuyUoc.Where(q => !q.Ma.StartsWith("HH_")).All(q => double.IsNaN(q.DinhMuc)));

            string thu = Path.Combine(Path.GetTempPath(), "kl_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(thu);
            try
            {
                string f = Path.Combine(thu, "mau_cua_toi.json");
                BoDuLieu a = Mau(f);
                a.GanLop["TUYEN DAY|3|HIDDEN"] = "DAY_BC_10"; a.GanBlock["DAU BAO|"] = "BC_KHOI"; a.BlockThay["BC_KHOI"] = "Đầu khói của tôi";
                a.QuyUoc.First(q => q.Ma == "HH_DAY").Tri = 7.5; a.QuyTac.First(q => q.Ma == "SPR_NAP_CHUP").Bat = true;
                a.ThemBlockGio(new BlockGioKl { Ten = "ong gio cty", Ma = "ONG_GIO_BK", Dai = "L", Rong = "W" }); a.ThemBlockGio(new BlockGioKl { Ten = "te cty", Mau = "HK_TE" });
                a.LuuRieng();
                BoDuLieu b = Mau(f);
                k.Dung("ghi rồi đọc lại đúng", b.GanLop["tuyen day|3|hidden"] == "DAY_BC_10" && b.GanBlock["DAU BAO|"] == "BC_KHOI" && b.BlockThay["BC_KHOI"] == "Đầu khói của tôi" && b.Tri("HH_DAY") == 7.5
                    && b.QuyTac.First(q => q.Ma == "SPR_NAP_CHUP").Bat && b.BlockGio.Any(g => g.Ten == "ong gio cty" && g.Dai == "L") && b.BlockGio.Any(g => g.Ten == "duct1110"));
                k.Dung("block_gio: khoá mau ghi rồi đọc lại còn, dòng không khai mau thì rỗng", b.BlockGio.First(g => g.Ten == "te cty").Mau == "HK_TE" && b.BlockGio.First(g => g.Ten == "ong gio cty").Mau == "");
                k.Dung("sửa một số: bộ hao hụt là số bạn sửa", b.BoHaoHut == BoDuLieu.BO_SUA && BoDuLieu.TenBoHaoHut(b.BoHaoHut) == "Số bạn sửa");
                b.DatBoHaoHut(BoDuLieu.BO_DINH_MUC); b.LuuRieng(); b = Mau(f);
                k.Dung("chuyển bộ định mức, ghi, đọc lại: 0,5 / 1 / 2 / 0,5 / 1 / 0", b.BoHaoHut == BoDuLieu.BO_DINH_MUC && new[] { "HH_ONG", "HH_DAY", "HH_LUON_NHUA", "HH_LUON_KL", "HH_CAP", "HH_TON" }.Select(b.Tri).SequenceEqual(new double[] { 0.5, 1, 2, 0.5, 1, 0 }));
                b.DatBoHaoHut(BoDuLieu.BO_BANG);
                k.Dung("chuyển về bộ của người dùng, quy ước khác không đổi", b.BoHaoHut == BoDuLieu.BO_BANG && b.Tri("HH_ONG") == 20 && b.QuyUoc.All(q => q.Tri == q.Goc));
                k.Dung("chỉ ghi quy tắc bạn đổi (1 trong nhiều), không ghi trạng thái của quy tắc khác", SoQuyTac(f) == (d.QuyTac.First(q => q.Ma == "SPR_NAP_CHUP").Bat ? 0 : 1));

                // file riêng sửa tay, đúng cú pháp: null thì bỏ qua khoá đó, số trong chuỗi đọc kiểu Việt Nam (3,5 = 3.5; "10%" = 10), sai kiểu thì báo chứ không ném lỗi, không áp nửa chừng
                Func<string, BoDuLieu> doc = delegate(string js) { File.WriteAllText(f, js); try { return Mau(f); } catch (Exception ex) { return new BoDuLieu { LoiRieng = "NÉM " + ex.GetType().Name }; } };
                BoDuLieu e = doc("{\"gan_lop\":{\"X|7|Continuous\":null,\"Y\":\"ONG_DN50\"},\"gan_block\":{\"X\":null},\"block_thay\":{\"BC_KHOI\":\"KH1\"},\"quy_uoc\":{\"HH_DAY\":null},\"quy_tac\":{\"HVT_VOI\":null}}");
                k.Dung("giá trị null: bỏ khoá đó, phần còn lại vẫn áp; file cũ chưa có vân tay vẫn đọc: " + e.LoiRieng, e.LoiRieng == "" && e.GanLop.Count == 1 && e.GanLop["Y"] == "ONG_DN50" && e.GanBlock.Count == 0 && e.BlockThay["BC_KHOI"] == "KH1" && e.VanTayThay.Count == 0 && e.Tri("HH_DAY") == 10 && e.QuyTac.Select(q => q.Bat).SequenceEqual(d.QuyTac.Select(q => q.Bat)));
                e = doc("{\"quy_uoc\":{\"HH_DAY\":\"3,5\",\"HH_ONG\":\"10%\"}}"); k.Dung("số trong chuỗi: 3,5 và 10% " + e.LoiRieng, e.LoiRieng == "" && e.Tri("HH_DAY") == 3.5 && e.Tri("HH_ONG") == 10);
                foreach (string js in new[] { "{\"gan_lop\":{\"Y\":\"ONG_DN50\"},\"quy_uoc\":{\"HH_DAY\":\"mười\"}}", "{\"gan_lop\":{\"Y\":\"ONG_DN50\"},\"gan_block\":[1]}", "{\"gan_lop\":{\"Y\":\"ONG_DN50\"},\"quy_tac\":{\"HVT_VOI\":\"tắt\"}}", "{\"gan_lop\":{\"Y\":\"ONG_DN50\"},\"quy_uoc\":{\"HH_DAY\":[1]}}" })
                {
                    e = doc(js); bool giu = false; try { e.LuuRieng(); } catch (IOException) { giu = true; }
                    k.Dung("sai kiểu: báo tên file, không áp nửa chừng, không ghi đè: " + e.LoiRieng, e.LoiRieng.Contains("mau_cua_toi.json") && e.GanLop.Count == 0 && giu && File.ReadAllText(f) == js);
                }
                File.WriteAllText(f, "{ hỏng");
                BoDuLieu c = Mau(f); bool chan = false;
                try { c.LuuRieng(); } catch (IOException) { chan = true; }
                k.Dung("file riêng hỏng: báo lỗi, không ghi đè", c.LoiRieng != "" && chan && File.ReadAllText(f) == "{ hỏng");
            }
            finally { Directory.Delete(thu, true); }
        }
    }
}
