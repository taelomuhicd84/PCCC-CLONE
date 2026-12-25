// Thử nhận dạng: layer, kiểu nét, block, tên thiết bị (Unicode, VNI), DN, cỡ ống gió. Từ điển block trong ca thử là tên bịa.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using TKPCCC.KhoiLuong;

namespace TKPCCC.TinhToan
{
    public static class Thu07_NhanDang
    {
        static object Tb(string ma, bool chac, int so, params string[] chu) { return new Dictionary<string, object> { { "ma", ma }, { "chac", chac }, { "so", so }, { "chu", chu.Cast<object>().ToArray() } }; }
        static string Viet(GoiY g) { return g.Loai + "/" + g.Ma + "/" + g.Chac + " " + g.LyDo; }
        static bool Chac(GoiY g) { return g.Chac >= GoiY.NGUONG; }

        public static NhanDangKl Mau()
        {
            BoDuLieu d = Thu07_DuLieu.Mau("");
            d.TuDienBlock = new Dictionary<string, object> {
                { "kh so 1", Tb("BC_KHOI|BC_NHIET", false, 3, "S", "H") }, { "kh so 2", Tb("BC_KHOI", true, 3) }, { "kh so 3", Tb("DEN_SUCO", true, 13, "M") },
                { "kh so 4", Tb("DEN_EXIT_HUONG", true, 6, "EXIT") }, { "ĐẦU BÁO CHÁY", Tb("BC_KHOI|BC_NHIET", false, 10, "S", "H") }, { "kh so 5", Tb("BC_MODULE", true, 5, "MM", "FS") }, { "kh so 6", Tb("HVT_TU", false, 9) } };
            return new NhanDangKl(d);
        }

        public static void Chay(ThuKiem k)
        {
            NhanDangKl n = Mau();
            Action<string, string, string, string, double> lop = delegate(string ten, string net, string loai, string ma, double chac)
            { GoiY g = n.Lop(ten, 1, net); k.Dung("layer " + ten + " [" + net + "]", g.Loai == loai && g.Ma == ma && g.Chac == chac, Viet(g)); };
            lop("$.1.FA-SMOKE", "HIDDEN", "day", "DAY_BC_10", 1); lop("$.1.ĐÈN BP", "HIDDEN", "day", "DAY_BC_10", 1); lop("X|$.2.9DN25", "", "ong", "ONG_DN25", 1);
            lop("PCCC_ONG_DN50", "", "ong", "ONG_DN50", 1); lop("PCCC_ONG_GIO_TA", "", "ong_gio", "ONG_GIO_TA", 1); lop("PCCC_BC", "", "thiet_bi", "", 1); lop("PCCC_VUNG_TEN", "", "bo", "", 1);
            lop("0", "TÍN_HIỆU", "day", "DAY_BC_10_FR", 0.9); lop("DAY TIN HIEU", "NGUỒN", "day", "DAY_NGUON_15_FR", 0.9); lop("0", "CAP FR", "day", "DAY_BC_10_FR", 0.7); lop("DIM", "Continuous", "bo", "", 0.9);
            lop("0", "Continuous", "", "", 0); lop("DN250", "", "linh_tinh", "", 0.9); lop("ONG DN250", "", "ong", "", 0.5); lop("ỐNG D114", "", "ong", "ONG_DN100", 0.9);
            lop("FF-PIPE SP", "", "ong", "", 0.5); lop("FF-PIPE SP", "NGUỒN", "ong", "", 0.5); lop("GIO THAI", "", "ong_gio", "ONG_GIO_HK", 0.6); lop("FA-SMOKE DETECTOR - AD", "", "day", "DAY_BC_10", 0.7);

            Action<string, string, string, int, string, double> blk = delegate(string ten, string tt, string chu, int so, string ma, double chac)
            { GoiY g = n.Block(ten, tt, chu == "" ? new string[0] : chu.Split('/'), so); k.Dung("block " + ten + " [" + tt + "|" + chu + "|" + so + "]", g.Ma == ma && g.Chac == chac, Viet(g)); };
            blk("kh so 1", "", "S", 3, "BC_KHOI", 0.95); blk("X$0$kh so 1", "", "H/M", 4, "BC_NHIET", 0.95); blk("kh so 1", "", "", 3, "BC_KHOI", 0.5);
            blk("kh so 2", "", "H", 3, "BC_NHIET", 0.9); blk("ĐẦU BÁO CHÁY", "KHÓI", "S/H", 10, "BC_KHOI", 0.95); blk("ĐẦU BÁO CHÁY", "NHIỆT", "S/H", 10, "BC_NHIET", 0.95);
            blk("kh so 3", "", "", 13, "DEN_SUCO", 0.9); blk("KH SO 3", "", "M", 14, "DEN_SUCO", 0.9); blk("kh so 3", "", "", 15, "DEN_SUCO", 0.6); blk("kh so 3", "", "BOM", 14, "DEN_SUCO", 0.6);
            blk("kh so 3", "", "EXIT", 14, "DEN_EXIT", 0.7); blk("kh so 4", "", "EXIT", 6, "DEN_EXIT_HUONG", 0.9); blk("kh so 5", "", "MM/FS", 5, "BC_MODULE", 0.9); blk("kh so 6", "", "", 9, "HVT_TU", 0.6);
            blk("truc", "", "S", 2, "BC_KHOI", 0.7); blk("SMOKE", "", "S", 3, "BC_KHOI", 0.9); blk("abc", "", "EXIT", 4, "DEN_EXIT", 0.9); blk("binh", "", "ABC/CO2", 200, "BINH_BOT", 0.7);
            k.Chu("ký hiệu bình đôi: mã đi kèm", n.Block("binh", "", "ABC/CO2".Split('/'), 200).Kem + "|" + n.Block("abc", "", new[] { "EXIT" }, 4).Kem, "BINH_CO2|");
            k.Dung("MONITOR VALVE không phải bình khí NITO", n.Block("MONITOR VALVE", "", new string[0], 9).Ma != "KHI_BINH" && n.Block("BINH NITO", "", new string[0], 9).Ma == "KHI_BINH", n.Block("MONITOR VALVE", "", new string[0], 9).Ma + "|" + n.Block("BINH NITO", "", new string[0], 9).Ma);
            blk("Nút nhấn khẩn", "", "", 20, "BC_NUTAN", 0.85); blk("CTLD bom diesel", "", "", 500, "NUOC_BOM_DIESEL", 0.5); blk("CT LAP DAU BEAM", "", "", 60, "BC_BEAM", 0.5); blk("_ArchTick", "", "", 1, "", 0); blk("KHỐI NHÀ A", "", "", 9, "", 0);

            Action<string, string, bool> tenTb = delegate(string chu, string ma, bool nhan) { GoiY g = n.TenThietBi(chu); k.Dung("tên " + chu, g.Ma == ma && (g.Loai == "thiet_bi") == nhan, Viet(g)); };
            tenTb("ÑAÀU PHUN SPRINKLER HÖÔÙNG LEÂN", "SPR_DAU_UP", true); tenTb("VAN GIÁM SÁT TRẠNG THÁI DN100", "SPR_VAN_OSY_DN100", true); tenTb("VAN GIÁM SÁT TRẠNG THÁI", "", true);
            tenTb("LOA ÂM TRẦN", "BC_LOA_TRAN", true); tenTb("ĐẦU PHUN FOAM", "", true); tenTb("KHỐI LƯỢNG THÉP", "", false);

            // đường kính ngoài: 42,4 ⇒ DN32; 114,3 ⇒ DN100; 76,1 ⇒ DN65. Ø16, D20, C10 là thép
            foreach (string[] c in new[] { new[] { "SP-DN80", "80" }, new[] { "STKD42", "32" }, new[] { "Þ114", "100" }, new[] { "%%C76", "65" }, new[] { "ỐNG D100", "100" }, new[] { "DN70", "65" }, new[] { "Þ16", "0" }, new[] { "D20", "0" }, new[] { "%%C10", "0" }, new[] { "DN1000", "0" }, new[] { "", "0" } })
                k.Chu("DN trong " + c[0], n.Dn(c[0]).ToString(), c[1]);

            Action<string, string> gio = delegate(string chu, string mong)
            { int w, h; string ei, loai, he = n.HeGio(chu, out loai); k.Chu("cỡ " + chu, n.CoGio(chu, out w, out h, out ei) ? w + "x" + h + "|" + ei + "|" + he + "|" + loai : "", mong); };
            gio("400X200 EI30", "400x200|EI30||ong"); gio("EAD 600x300 - EI60 (BOP+2800)", "600x300|EI60|thai|ong"); gio("PAG: 1200x600", "1200x600||tang_ap|mieng"); gio("SMFD 500×300", "500x300|||van");
            foreach (string s in new[] { "CỘT 300x300", "KÈO I (750x1250)x250x8x14", "CỬA ĐI 900x2200mm", "TẤM THÉP 200x400x4MM", "130 X 91 = 1183 M2", "DN25" }) gio(s, "");

            HoSoThat(k);
        }

        // bộ thử rút từ hồ sơ mẫu người dùng gửi: chỉ có trên máy làm, máy khác bỏ qua
        static void HoSoThat(ThuKiem k)
        {
            string f = @"C:\TKPCCC_THU\Temp\bkl\banve\tong_hop.json";
            if (!File.Exists(f)) { Console.WriteLine("      (khong co " + f + ": bo qua bo thu ho so that)"); return; }
            Dictionary<string, object> thu = (Dictionary<string, object>)((Dictionary<string, object>)new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.DeserializeObject(File.ReadAllText(f, Encoding.UTF8)))["thu"];
            BoDuLieu d = Thu07_DuLieu.Mau(""); NhanDangKl n = new NhanDangKl(d);
            Func<string, IEnumerable<object[]>> ds = khoa => ((object[])thu[khoa]).Cast<object[]>();
            // mã có "?" hoặc ngoài danh mục: hàm trả Ma rỗng (riêng ống gió được đoán hệ theo tên)
            Func<string, string> co = ma => ma != "" && d.Tim(ma) != null ? ma : "";
            Action<string, List<string>, int> xong = delegate(string ca, List<string> sai, int so) { k.Dung("hồ sơ thật, " + so + " " + ca, sai.Count == 0 && so > 0, string.Join("; ", sai.ToArray())); };

            List<string> loi = new List<string>();
            foreach (object[] c in ds("layer")) { GoiY g = n.Lop((string)c[0], 256, ""); if (g.Loai != (string)c[1] || (g.Loai == "ong_gio" ? g.Ma != "" && (string)c[2] == "" : g.Ma != co((string)c[2]))) loi.Add(c[0] + " ra " + Viet(g)); }
            xong("tên layer", loi, ds("layer").Count()); loi = new List<string>();
            foreach (object[] c in ds("chu_thiet_bi")) { string ma = (string)c[1]; if (n.LuatTen((string)c[0]) != ma) loi.Add(c[0] + " ra " + n.LuatTen((string)c[0])); GoiY g = n.TenThietBi((string)c[0]); if (co(ma) != "" && g.Ma != ma) loi.Add(c[0] + " ra " + Viet(g)); }
            xong("tên thiết bị", loi, ds("chu_thiet_bi").Count()); loi = new List<string>();
            foreach (object[] c in ds("chu_dn")) if (n.Dn((string)c[0]) != Convert.ToInt32(c[1] ?? 0)) loi.Add(c[0] + " ra " + n.Dn((string)c[0]));
            xong("chữ DN", loi, ds("chu_dn").Count()); loi = new List<string>();
            foreach (object[] c in ds("chu_gio"))
            {
                Dictionary<string, object> m = c[1] as Dictionary<string, object>; int w, h; string ei, loai, he = n.HeGio((string)c[0], out loai); bool la = n.CoGio((string)c[0], out w, out h, out ei);
                if (la != (m != null) || (la && (w != (int)m["rong"] || h != (int)m["cao"] || he != (string)m["he"] || loai != (string)m["loai"] || ei != ((int)m["ei"] == 0 ? "" : "EI" + m["ei"])))) loi.Add((string)c[0]);
            }
            xong("cỡ ống gió", loi, ds("chu_gio").Count());
        }
    }
}
