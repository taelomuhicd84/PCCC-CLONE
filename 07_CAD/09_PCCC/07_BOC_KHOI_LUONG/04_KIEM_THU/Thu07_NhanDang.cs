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
                { "kh so 4", Tb("DEN_EXIT_HUONG", true, 6, "EXIT") }, { "ĐẦU BÁO CHÁY", Tb("BC_KHOI|BC_NHIET", false, 10, "S", "H") }, { "kh so 5", Tb("BC_MODULE", true, 5, "MM", "FS") }, { "kh so 6", Tb("HVT_TU", false, 9) },
                { "kh so 7", Tb("SPR_DAU_?", true, 15, "M") }, { "kh so 8", Tb("-", true, 4) }, { "kh so 9", Tb("DEN_SUCO+DEN_EXIT", true, 14, "EM", "EXIT") },
                { "kh so 10", Tb("-", true, 5) }, { "kh so 10|21", Tb("BC_BEAM", true, 21) }, { "VAN MFD", Tb("VAN_MFD", true, 17) }, { "kh so 11", Tb("CHUA_CO_MA", true, 7) } };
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
            // tên ghi rõ là ống kèm cỡ thì là ống, dù có chữ trục, tường, đầu phun; ống luồn, ống gió, ống thoát nước không phải ống chữa cháy
            lop("ỐNG TRỤC ĐỨNG DN100", "", "ong", "ONG_DN100", 0.9); lop("ỐNG ĐẦU PHUN DN25", "", "ong", "ONG_DN25", 0.9); lop("ỐNG CẤP TỦ TƯỜNG D60", "", "ong", "ONG_DN50", 0.9); lop("TEXT ỐNG DN100", "", "bo", "", 0.9); lop("KÝ HIỆU ỐNG DN50", "", "bo", "", 0.9); lop("TDM COT", "", "bo", "", 0.9);
            lop("ỐNG LUỒN D20", "", "day", "ONG_LUON_D20", 0.85); lop("ỐNG LUỒN DÂY D25 BC", "", "day", "ONG_LUON_D25", 0.7); lop("ỐNG GIÓ D300", "", "ong_gio", "", 0.6); lop("ỐNG THOÁT NƯỚC D90", "", "", "", 0);
            lop("PRODUCTION LINE", "", "", "", 0); lop("BUỒNG THANG TĂNG ÁP", "", "", "", 0); lop("ỐNG GIÓ TĂNG ÁP BUỒNG THANG", "", "ong_gio", "ONG_GIO_TA", 0.6); lop("MAINDUCT", "", "ong_gio", "", 0.6); lop("TĂNG ÁP", "", "ong_gio", "ONG_GIO_TA", 0.6);
            // tên chỉ nói hệ: tạm lấy dây tín hiệu, vừa đủ ngưỡng 0,8 để được cộng; kiểu nét nói rõ hơn thì theo kiểu nét; ống không có cỡ thì mã rỗng
            foreach (string s in new[] { "BAOCHAY", "BAO CHAY", "bao_chay", "DAY BAO CHAY", "BÁO CHÁY", "FIRE ALARM", "FIRE_ALARM", "X$0$BAOCHAY", "1P - day BC", "DAY TIN HIEU", "PC - Bao chay", "000.BAO CHAY", "TH BAO CHAY" }) lop(s, "Continuous", "day", "DAY_BC_10", 0.8);
            k.Dung("layer BAOCHAY nói rõ là tạm lấy", n.Lop("BAOCHAY", 6, "").LyDo == "tên layer là dây báo cháy, không ghi loại, tạm lấy dây tín hiệu 2x1,0", n.Lop("BAOCHAY", 6, "").LyDo);
            lop("BAOCHAY", "TÍN_HIỆU", "day", "DAY_BC_10_FR", 0.9); lop("BAO CHAY", "NGUỒN", "day", "DAY_NGUON_15_FR", 0.9); lop("1P - day BC", "TÍN_HIỆU", "day", "DAY_BC_10_FR", 0.9); lop("1P - day BC", "NGUỒN", "day", "DAY_NGUON_15_FR", 0.9);
            // kiểu nét CAP FR chỉ nói chống cháy: dây gì thì theo tên layer. Cáp tín hiệu chung, cáp FR theo tên, thiết bị thì không tạm lấy
            lop("1P - day BC", "CAP FR", "day", "DAY_BC_10_FR", 0.8); lop("1P - DAY DC", "CAP FR", "day", "DAY_DEN_15_FR", 0.8); lop("DAY DC", "Continuous", "day", "DAY_DEN_15", 0.8); lop("1P - DAY DC", "DASHED2", "day", "DAY_DEN_15", 0.8);
            lop("CAP TIN HIEU CAMERA", "", "day", "", 0.5); lop("Fire alarm FR Cable", "", "day", "", 0.5); lop("1P - THIET BI BC", "", "thiet_bi", "", 0.9);
            lop("THIET BI BAO CHAY", "", "thiet_bi", "", 0.9);
            lop("Fire Pipe", "", "ong", "", 0.5); lop("FIRE", "", "ong", "", 0.5); lop("X|Fire", "", "ong", "", 0.5); lop("FIRE EXIT", "", "", "", 0);
            foreach (string s in new[] { "ONG GIO", "ONG-GIO", "Ong gio", "ONG_GIO", "ỐNG GIÓ" }) lop(s, "", "ong_gio", "", 0.6);
            lop("Thonggio", "", "", "", 0); // thông gió viết liền không phải ống gió

            Action<string, string, string, int, string, double> blk = delegate(string ten, string tt, string chu, int so, string ma, double chac)
            { GoiY g = n.Block(ten, tt, chu == "" ? new string[0] : chu.Split('/'), so); k.Dung("block " + ten + " [" + tt + "|" + chu + "|" + so + "]", g.Ma == ma && g.Chac == chac, Viet(g)); };
            blk("kh so 1", "", "S", 3, "BC_KHOI", 0.95); blk("X$0$kh so 1", "", "H/M", 4, "BC_NHIET", 0.95); blk("kh so 1", "", "", 3, "BC_KHOI", 0.5);
            blk("kh so 2", "", "H", 3, "BC_NHIET", 0.9); blk("ĐẦU BÁO CHÁY", "KHÓI", "S/H", 10, "BC_KHOI", 0.95); blk("ĐẦU BÁO CHÁY", "NHIỆT", "S/H", 10, "BC_NHIET", 0.95);
            blk("kh so 3", "", "", 13, "DEN_SUCO", 0.9); blk("KH SO 3", "", "M", 14, "DEN_SUCO", 0.9); blk("kh so 3", "", "", 15, "DEN_SUCO", 0.6); blk("kh so 3", "", "BOM", 14, "DEN_SUCO", 0.6);
            blk("kh so 3", "", "EXIT", 14, "DEN_EXIT", 0.7); blk("kh so 4", "", "EXIT", 6, "DEN_EXIT_HUONG", 0.9); blk("kh so 5", "", "MM/FS", 5, "BC_MODULE", 0.9); blk("kh so 6", "", "", 9, "HVT_TU", 0.6);
            blk("truc", "", "S", 2, "BC_KHOI", 0.7); blk("SMOKE", "", "S", 3, "BC_KHOI", 0.95); blk("SMOKE", "", "H", 3, "BC_NHIET", 0.9); blk("SMOKE", "", "", 3, "BC_KHOI", 0.85); blk("abc", "", "EXIT", 4, "DEN_EXIT", 0.9); blk("binh", "", "ABC/CO2", 200, "BINH_BOT", 0.9); blk("binh", "", "ABC/CO2/M", 200, "BINH_BOT", 0.9); blk("bang", "", "ABC/CO2/TIEU LENH", 18, "BINH_BOT", 0.7);
            // từ điển: đầu phun chưa rõ hướng trả nguyên mã, dưới ngưỡng; "-" không phải thiết bị, khác số nét thì là block khác; "A+B" đếm cả hai
            blk("kh so 7", "", "", 15, "SPR_DAU_?", 0.7); blk("X$0$kh so 7", "", "M", 16, "SPR_DAU_?", 0.7); blk("kh so 7", "", "", 95, "SPR_DAU_?", 0.6);
            blk("kh so 8", "", "", 4, "", 1); blk("kh so 8", "", "S", 4, "BC_KHOI", 0.7); blk("kh so 8", "", "", 40, "", 0); blk("kh so 9", "", "EM/EXIT", 14, "DEN_SUCO", 0.9);
            k.Chu("loại của SPR_DAU_?, \"-\", block rỗng, hình dán; mã đi kèm", n.Block("kh so 7", "", new string[0], 15).Loai + "|" + n.Block("kh so 8", "", new string[0], 4).Loai + "|" + n.Block("abc", "", new string[0], 0).Loai + "|"
                + n.Block("abc", "", new[] { "S", "ABC" }, 1500).Loai + "|" + n.Block("kh so 9", "", new[] { "EM", "EXIT" }, 14).Kem, "thiet_bi|bo|bo|bo|DEN_EXIT");
            // tên ngắn, viết tắt: chỉ xét cho tên block, không xét cho chữ trong bản vẽ
            foreach (string[] c in new[] { new[] { "BINH CC", "BINH_BOT" }, new[] { "BINH CHUA CHAY", "BINH_BOT" }, new[] { "EM LIGHT", "DEN_SUCO" }, new[] { "EMER", "DEN_SUCO" }, new[] { "EXIT LIGHT", "DEN_EXIT" }, new[] { "HEAT", "BC_NHIET" }, new[] { "BELL", "BC_CHUONG" },
                new[] { "MCP", "BC_NUTAN" }, new[] { "FHC", "HVT_TU" }, new[] { "TỦ CC", "HVT_TU" }, new[] { "TU PCCC", "HVT_TU" }, new[] { "VAN BD", "SPR_VAN_BD" }, new[] { "FS", "SPR_CTDC" }, new[] { "FLOW SW", "SPR_CTDC" }, new[] { "ALARM VALVE", "SPR_VAN_BD" }, new[] { "VAN 1 C", "HVT_VAN_1C" } })
                blk(c[0], "", "", 9, c[1], 0.85);
            blk("SPK", "", "", 9, "SPR_DAU_?", 0.7); blk("SPRINKLER HEAD", "", "", 9, "SPR_DAU_?", 0.7); blk("HONG CC", "", "", 9, "", 0.5); blk("EMBED", "", "", 9, "", 0); blk("SPRING", "", "", 9, "", 0); blk("FSD", "", "", 9, "", 0);
            k.Chu("ký hiệu bình đôi: mã đi kèm", n.Block("binh", "", "ABC/CO2".Split('/'), 200).Kem + "|" + n.Block("abc", "", new[] { "EXIT" }, 4).Kem, "BINH_CO2|");
            k.Dung("MONITOR VALVE không phải bình khí NITO", n.Block("MONITOR VALVE", "", new string[0], 9).Ma != "KHI_BINH" && n.Block("BINH NITO", "", new string[0], 9).Ma == "KHI_BINH", n.Block("MONITOR VALVE", "", new string[0], 9).Ma + "|" + n.Block("BINH NITO", "", new string[0], 9).Ma);
            blk("Nút nhấn khẩn", "", "", 20, "BC_NUTAN", 0.85); blk("CTLD bom diesel", "", "", 500, "NUOC_BOM_DIESEL", 0.5); blk("CT LAP DAU BEAM", "", "", 60, "BC_BEAM", 0.5); blk("_ArchTick", "", "", 1, "", 0); blk("KHỐI NHÀ A", "", "", 9, "", 0);

            // cùng tên, ruột khác hẳn: khoá "tên|số đối tượng"; tên nói đúng mã của từ điển thì số nét khác vẫn nhận; mã ngoài danh mục không được lọt ra
            blk("kh so 10", "", "", 5, "", 1); blk("kh so 10", "", "", 21, "BC_BEAM", 0.9); blk("VAN MFD", "500", "", 5, "VAN_MFD", 0.85); blk("kh so 11", "", "", 7, "", 0.5);
            // hệ gió, bơm; ngắt ống, mũi tên luồng gió: không đếm. "FD-DN50" là phễu thu sàn, "PUMP" chưa biết điện, diesel hay bù
            foreach (string[] c in new[] { new[] { "VCD 300x200", "VAN_VCD" }, new[] { "VCD1", "VAN_VCD" }, new[] { "FD", "VAN_FD" }, new[] { "MFD", "VAN_MFD" }, new[] { "SFD 400x200", "VAN_MFD" }, new[] { "NRD1", "VAN_GIO_1C" }, new[] { "NOI MEM ONG GIO", "NOI_MEM_GIO" }, new[] { "FLEXIBLE CONNECTION 2", "NOI_MEM_GIO" },
                new[] { "Flexible connector L", "KHOP_MEM" }, new[] { "LOUVER 400x200", "LOUVER" }, new[] { "SEF-1", "QUAT_HUT_KHOI" }, new[] { "JET FAN", "QUAT_HUT_KHOI" }, new[] { "PAF", "QUAT_TANG_AP" }, new[] { "SPF-01", "QUAT_TANG_AP" }, new[] { "TU DK QUAT HUT KHOI", "TU_QUAT" }, new[] { "TU DIEU KHIEN QUẠT", "TU_QUAT" },
                new[] { "FIRE PUMP", "NUOC_BOM_DIEN" }, new[] { "JOCKEY PUMP", "NUOC_BOM_BU" }, new[] { "TU DK BOM", "NUOC_TU_DK" }, new[] { "TỦ BƠM", "NUOC_TU_DK" }, new[] { "PUMP CONTROL PANEL", "NUOC_TU_DK" } })
                blk(c[0], "", "", 9, c[1], 0.85);
            // quạt hút, quạt thải không ghi KHÓI: không tự cộng; quạt vệ sinh, bếp: không phải thiết bị PCCC. Van gọi đúng tên của nó
            foreach (string s in new[] { "PUMP", "PUMP 1", "Bơm NM 50-200", "AXIAL FAN", "QUAT HUT", "QUẠT THẢI", "EAF-1" }) blk(s, "", "", 9, "", 0.5);
            foreach (string s in new[] { "QUẠT HÚT WC", "QUAT HUT MUI", "QUẠT THẢI BẾP" }) blk(s, "", "", 9, "", 0.9);
            foreach (string[] c in new[] { new[] { "QUẠT HÚT KHÓI", "QUAT_HUT_KHOI" }, new[] { "CEF 2", "QUAT_HUT_KHOI" }, new[] { "QUẠT HÚT KHỐI ĐẾ", "" }, new[] { "VAN GÓC", "HVT_VAN_GOC" }, new[] { "VAN CONG", "VAN_CONG" }, new[] { "VAN BI", "VAN_BI" }, new[] { "VAN CHẶN", "HVT_VAN_CHAN" } })
                blk(c[0], "", "", 9, c[1], c[1] == "" ? 0.5 : 0.85);
            blk("FD-DN50", "", "", 9, "", 0); blk("bom chim nuoc thai", "", "", 9, "", 0);
            // "TẦNG ÁP MÁI" không phải "tăng áp", cả ở tên quạt lẫn ở chữ cạnh ký hiệu quạt
            foreach (string[] c in new[] { new[] { "QUẠT HÚT KHÓI TẦNG ÁP MÁI", "QUAT_HUT_KHOI" }, new[] { "QUẠT TĂNG ÁP TẦNG ÁP MÁI", "QUAT_TANG_AP" }, new[] { "QUẠT TẦNG ÁP MÁI", "QUAT_?" } }) k.Chu("tên " + c[0], n.LuatTen(c[0]), c[1]);
            foreach (string[] c in new[] { new[] { "HÚT KHÓI TẦNG ÁP MÁI", "QUAT_HUT_KHOI" }, new[] { "TĂNG ÁP TẦNG ÁP MÁI", "QUAT_TANG_AP" }, new[] { "TẦNG ÁP MÁI", "" } })
                k.Chu("chữ cạnh quạt: " + c[0], n.LoaiTheoChu("QUAT_?", new DiemKl { X = 0, Y = 0, W = 1, H = 1 }, new List<ChuKl> { new ChuKl { X = 0, Y = 0.8, W = 1, H = 0.2, Chu = c[0] } }), c[1]);
            k.Chu("loại của ngắt ống, mũi tên, PUMP", n.Block("DUCT BREAK", "", new string[0], 1).Loai + "|" + n.Block("FLOW ARROW", "", new string[0], 2).Loai + "|" + n.Block("PUMP", "", new string[0], 3).Loai, "bo|bo|thiet_bi");

            Action<string, string, bool> tenTb = delegate(string chu, string ma, bool nhan) { GoiY g = n.TenThietBi(chu); k.Dung("tên " + chu, g.Ma == ma && (g.Loai == "thiet_bi") == nhan, Viet(g)); };
            tenTb("ÑAÀU PHUN SPRINKLER HÖÔÙNG LEÂN", "SPR_DAU_UP", true); tenTb("VAN GIÁM SÁT TRẠNG THÁI DN100", "SPR_VAN_OSY_DN100", true); tenTb("VAN GIÁM SÁT TRẠNG THÁI", "", true);
            tenTb("LOA ÂM TRẦN", "BC_LOA_TRAN", true); tenTb("ĐẦU PHUN FOAM", "FOAM_DAU", true); tenTb("ĐÈN BÁO VỊ TRÍ HỌNG NƯỚC", "DEN_FIRE", true); tenTb("ĐÈN CHỈ VỊ TRÍ TRỤ NƯỚC CHỮA CHÁY", "DEN_FIRE", true); tenTb("THIẾT BỊ CHỈ THỊ BÊN NGOÀI NHÀ (CHỮ FIRE)", "BC_CHI_THI_NGOAI", true); tenTb("TRỤ NƯỚC CHỮA CHÁY", "NUOC_TRU", true);
            foreach (string[] c in new[] { new[] { "VAN ĐIỆN TỪ", "VAN_DIEN_TU" }, new[] { "VAN CỔNG ĐỘNG CƠ ĐIỆN", "VAN_DONG_CO" }, new[] { "VAN CHẶN THƯỜNG ĐÓNG", "VAN_THUONG_DONG" }, new[] { "KÍNH QUAN SÁT DÒNG CHẢY", "KINH_QUAN_SAT" }, new[] { "RẮC CO DN50", "PK_RAC_CO" },
                new[] { "CÔN THU DN100x80", "PK_CON_THU" }, new[] { "BỒN NƯỚC MỒI", "NUOC_BON_MOI" }, new[] { "TỦ HIỂN THỊ TRẠNG THÁI BƠM", "NUOC_TU_HT" }, new[] { "HỌNG KHÔ DN65", "HVT_HONG_KHO" }, new[] { "VAN CHẶN LỬA ĐỘNG CƠ ĐIỆN", "VAN_MFD" }, new[] { "TỦ ĐIỀU KHIỂN BƠM", "NUOC_TU_DK" } }) tenTb(c[0], c[1], true);
            k.Chu("van gió động cơ, côn thu ống gió: không phải van, côn của ống nước", n.LuatTen("VAN GIO DONG CO") + "|" + n.LuatTen("CON THU ONG GIO"), "|");
            // phòng kho, vận chuyển, vân gỗ, ô kính: chữ bỏ dấu trùng HỌNG KHÔ, VAN, KÍNH QUAN SÁT
            foreach (string s in new[] { "PHONG_KHO", "CUA_PHONG_KHO", "THANG_VAN_CHUYEN_DONG_CO", "CUA_THEP_VAN_GO_THUONG_DONG", "O KINH QUAN SAT" }) blk(s, "", "", 9, "", 0);
            blk("BINH_KHI_N2_VAN_DIEN_TU", "", "", 9, "KHI_BINH", 0.85); blk("CUA CHONG CHAY CO KINH QUAN SAT", "", "", 9, "CUA_CC", 0.85);
            tenTb("KHỐI LƯỢNG THÉP", "", false); tenTb("FS", "", false); tenTb("EM", "", false);

            // đường kính ngoài: 42,4 ⇒ DN32; 114,3 ⇒ DN100; 76,1 ⇒ DN65. Ø16, D20, C10 là thép
            foreach (string[] c in new[] { new[] { "SP-DN80", "80" }, new[] { "STKD42", "32" }, new[] { "Þ114", "100" }, new[] { "%%C76", "65" }, new[] { "ỐNG D100", "100" }, new[] { "DN70", "65" }, new[] { "Þ16", "0" }, new[] { "D20", "0" }, new[] { "%%C10", "0" }, new[] { "DN1000", "0" }, new[] { "", "0" } })
                k.Chu("DN trong " + c[0], n.Dn(c[0]).ToString(), c[1]);

            Action<string, string> gio = delegate(string chu, string mong)
            { int w, h; string ei, loai, he = n.HeGio(chu, out loai); k.Chu("cỡ " + chu, n.CoGio(chu, out w, out h, out ei) ? w + "x" + h + "|" + ei + "|" + he + "|" + loai : "", mong); };
            gio("400X200 EI30", "400x200|EI30||ong"); gio("EAD 600x300 - EI60 (BOP+2800)", "600x300|EI60|thai|ong"); gio("PAG: 1200x600", "1200x600||tang_ap|mieng"); gio("SMFD 500×300", "500x300|||van"); gio("$GV400x200", "400x200|||ong"); gio("$H600x300", "600x300|||ong");
            foreach (string s in new[] { "CỘT 300x300", "KÈO I (750x1250)x250x8x14", "CỬA ĐI 900x2200mm", "TẤM THÉP 200x400x4MM", "130 X 91 = 1183 M2", "DN25" }) gio(s, "");

            // nhãn ống gió ghi kèm lưu lượng, vận tốc, cao độ vẫn là cỡ ống; thép hình, cột và nhãn quạt thì không
            gio("800x400 - 12000 m3/h", "800x400|||ong"); gio("800x400\n12000 m3/h", "800x400|||ong"); gio("800x400 (12000m³/h)", "800x400|||ong"); gio("800x400 L=12000 m3/h", "800x400|||ong"); gio("SEAD 800x400 Q=12.000m3/h", "800x400||hut_khoi|ong");
            gio("800x400 3500 l/s", "800x400|||ong"); gio("800x400 V=8m/s", "800x400|||ong"); gio("800x400 H=2800", "800x400|||ong"); gio("600x300 (H+2800)", "600x300|||ong"); gio("SAG 300x300 500 m3/h", "300x300||cap_bu|mieng");
            gio("ỐNG HÚT KHÓI TẦNG HẦM 1200x400", "1200x400|||ong"); gio("ỐNG GIÓ HẦM B1 1200x400", "1200x400|||ong"); gio("HẦM TỰ HOẠI 2000x1500", ""); gio("HẦM 2000x1500", "");
            foreach (string s in new[] { "H 400x200", "H-400x200x8x13", "H-400x200", "V 50x50", "L=100x100", "CỘT 300x300 H=3500", "QUẠT 600x600 12000 m3/h" }) gio(s, "");

            BangTenLayer(k, n);
            HoSoThat(k);
        }

        // tên layer hay gặp → kết quả đúng: số = ống chữa cháy DN đó, ong = ống chữa cháy chưa rõ cỡ, gio = ống gió, tang_ap = ống gió tăng áp, khong = không phải ống, dây PCCC
        const string TEN_LAYER = @"ỐNG DN25=25|ONG_DN40=40|DN65=65|SP-DN25=25|SPRINKLER D65=65|CC-D100=100|ỐNG CHỮA CHÁY DN100=100|CHỮA CHÁY D80=80|FIRE PIPE D100=100|FF-PIPE-DN100=100|ỐNG THÉP TRÁNG KẼM DN100=100|ONG PHI 90=80|ỐNG CẤP NƯỚC CHỮA CHÁY DN150=150|ỐNG HỌNG NƯỚC VÁCH TƯỜNG DN50=50|ỐNG CẤP HỌNG D65=65|TUYENONG D100=100|PCCC D100=100
|ỐNG ĐỨNG DN100=100|ỐNG TRỤC DN100 - TẦNG HẦM=100|ỐNG CỘT ÁP DN100=100|ỐNG DN100 CỐT +3.200=100|FIRE HYDRANT PIPE DN100=100|ỐNG CPVC SPRINKLER DN25=25|ỐNG CPVC DN25=25|ỐNG PPR CHỮA CHÁY D60=50|ỐNG CẤP NƯỚC TRỤ DN100=100|ỐNG CẤP NƯỚC SINH HOẠT VÀ CHỮA CHÁY DN100=100|ỐNG CHỮA CHÁY LỐI THOÁT NẠN DN65=65|ỐNG BƠM TĂNG ÁP DN65=65|FF-DRAIN DN50=50|ỐNG HÚT BƠM DN150=150|CHỮA CHÁY VÁCH TƯỜNG DN65=65
|ỐNG CHỮA CHÁY=ong|CHỮA CHÁY=ong|CẤP NƯỚC CHỮA CHÁY=ong|SPRINKLER PIPE=ong|FIRE HYDRANT=ong|CHỮA CHÁY VÁCH TƯỜNG=ong|ỐNG CHỮA CHÁY VÁCH TƯỜNG=ong|ỐNG HỌNG NƯỚC VÁCH TƯỜNG=ong|HỆ THỐNG CHỮA CHÁY VÁCH TƯỜNG=ong|ỐNG TRỤC CHỮA CHÁY=ong|TRỤC ĐỨNG CHỮA CHÁY=ong|TRỤC CẤP NƯỚC CHỮA CHÁY=ong|WALL HYDRANT PIPE=ong
|HỆ THỐNG PHÒNG CHÁY CHỮA CHÁY=ong|HỆ THỐNG TỰ ĐỘNG CHỮA CHÁY=ong|ỐNG CHỮA CHÁY PHÒNG BƠM=ong|ỐNG HÚT BỂ NƯỚC CHỮA CHÁY=ong|CHỮA CHÁY KHU VỰC 1=ong|FIRE FIGHTING PIPE=ong|FIRE FIGHTING=ong|ỐNG CC=ong|ỐNG CC VÁCH TƯỜNG=ong|DRENCHER=ong|SP-PIPE=ong
|BAN CÔNG D60=khong|MÓNG D60=khong|BÓNG ĐÈN D90=khong|GIÁ ĐỠ ỐNG DN100=khong|GIÁ ĐỠ ỐNG CHỮA CHÁY=khong|TY TREO ỐNG DN100=khong|LỖ CHỜ ỐNG DN100=khong|LAN CAN ỐNG THÉP D60=khong|BÌNH CO2=khong|BÌNH CHỮA CHÁY CO2=khong|FIRE FIGHTING PUMP ROOM=khong|FF-ĐƯỜNG BAO=khong|FIRE BOUNDARY=khong
|ỐNG THOÁT D90=khong|ỐNG THOÁT SÀN D90=khong|ỐNG THOÁT XÍ D114=khong|ỐNG THOÁT NƯỚC DN100=khong|ỐNG THÔNG HƠI D60=khong|ỐNG NƯỚC NGƯNG D34=khong|ỐNG CẤP NƯỚC D60=khong|ỐNG CẤP NƯỚC LẠNH D42=khong|ỐNG NƯỚC NÓNG D27=khong|CẤP NƯỚC SINH HOẠT DN50=khong|NƯỚC SINH HOẠT DN50=khong|ỐNG UPVC D90=khong|ỐNG PPR D60=khong|ỐNG GAS DN25=khong|ỐNG ĐỒNG D34=khong|ỐNG HÚT WC D100=khong|ỐNG HÚT MÙI D110=khong|ỐNG NƯỚC GIẢI NHIỆT DN150=khong|ỐNG LUỒN DN20=khong
|WASTE PIPE D90=khong|SOIL PIPE D114=khong|DRAINAGE PIPE D114=khong|VENT PIPE D60=khong|RAIN WATER PIPE D90=khong|COLD WATER PIPE DN50=khong|HOT WATER PIPE DN50=khong|DOMESTIC WATER PIPE DN50=khong|CHILLED WATER PIPE DN100=khong|CONDENSATE PIPE D34=khong|CỘT ỐNG THÉP D90=khong|CỘT ỐNG THÉP D114=khong|DETAIL PIPE DN50=khong|CENTER LINE PIPE DN100=khong
|ĐƯỜNG XE CHỮA CHÁY=khong|BÃI ĐỖ XE CHỮA CHÁY=khong|BỂ NƯỚC CHỮA CHÁY=khong|BỂ NƯỚC PCCC=khong|TRẠM BƠM CHỮA CHÁY=khong|PHÒNG BƠM CHỮA CHÁY=khong|THANG CHỮA CHÁY=khong|TỦ CHỮA CHÁY=khong|BÌNH CHỮA CHÁY=khong|KHU VỰC CHỮA CHÁY=khong|BÁN KÍNH CHỮA CHÁY=khong
|ỐNG GIÓ=gio|ỐNG GIÓ HÚT KHÓI=gio|HÚT KHÓI=gio|HÚT KHÓI HÀNH LANG=gio|HÚT KHÓI BUỒNG THANG=gio|ỐNG HÚT KHÓI D150=gio|ỐNG HÚT KHÓI D300=gio|GIÓ THẢI=gio|GIÓ TƯƠI=gio|SMOKE EXHAUST DUCT=gio|STAIR EXHAUST AIR=gio|M-HVAC-DUCT=gio|SEAD=gio|ỐNG GIÓ TẦNG ÁP MÁI=gio
|TĂNG ÁP=tang_ap|ỐNG TĂNG ÁP=tang_ap|ỐNG TĂNG ÁP D300=tang_ap|TĂNG ÁP CẦU THANG=tang_ap|TĂNG ÁP BUỒNG THANG=tang_ap|TĂNG ÁP THANG BỘ=tang_ap|TĂNG ÁP THANG MÁY=tang_ap|TĂNG ÁP BUỒNG ĐỆM=tang_ap|ỐNG TĂNG ÁP CẦU THANG=tang_ap|HỆ THỐNG TĂNG ÁP CẦU THANG=tang_ap|GIÓ TĂNG ÁP BUỒNG THANG N1=tang_ap|ỐNG GIÓ TĂNG ÁP BUỒNG THANG=tang_ap|TĂNG ÁP CẦU THANG - HÚT KHÓI HÀNH LANG=tang_ap
|BUỒNG THANG TĂNG ÁP=khong|CẦU THANG TĂNG ÁP=khong|BUỒNG ĐỆM TĂNG ÁP=khong|TẦNG ÁP MÁI=khong|MẶT BẰNG TẦNG ÁP MÁI=khong|TƯỜNG=khong|TƯỜNG NGĂN CHÁY=khong|VÁCH KÍNH=khong|TƯỜNG BỂ NƯỚC CHỮA CHÁY=khong|PCCC-TRUC=khong|TRỤC ĐỊNH VỊ=khong|CỘT=khong|CẦU THANG=khong|THANG MÁY=khong|CỬA CHỐNG CHÁY=khong|LỐI THOÁT NẠN=khong|A-WALL=khong|FURNITURE=khong|PRODUCTION LINE=khong
";
        const string TEN_VNI = @"OÁNG THOAÙT NÖÔÙC DN100=khong|OÁNG THOAÙT D90=khong|NÖÔÙC SINH HOAÏT DN50=khong|OÁNG LUOÀN DN20=khong|TAÊNG AÙP CAÀU THANG=tang_ap|BUOÀNG THANG TAÊNG AÙP=khong|TAÀNG AÙP MAÙI=khong|OÁNG CHÖÕA CHAÙY VAÙCH TÖÔØNG=ong|OÁNG CHÖÕA CHAÙY DN100=100|ÑÖÔØNG XE CHÖÕA CHAÙY=khong|OÁNG PPR CHÖÕA CHAÙY D60=50";

        // bảng mã TCVN3 (font .VnTime): chữ có dấu thường, theo thứ tự mã A8..FE
        const string DAU_UNI = "ăâêôơưđàảãáạằẳẵắặầẩẫấậèẻẽéẹềểễếệìỉĩíịòỏõóọồổỗốộờởỡớợùủũúụừửữứựỳỷỹýỵ";
        static string Tcvn3(string s)
        {
            List<char> ma = new List<char>();
            for (int i = 0xA8; i <= 0xFE; i++) if ((i < 0xAF || i > 0xB4) && i != 0xBA && (i < 0xBF || i > 0xC5) && i != 0xCD && (i < 0xD9 || i > 0xDB) && i != 0xE0 && i != 0xF0) ma.Add((char)i);
            return new string(s.ToLowerInvariant().Select(c => DAU_UNI.IndexOf(c) < 0 ? c : ma[DAU_UNI.IndexOf(c)]).ToArray());
        }

        static void BangTenLayer(ThuKiem k, NhanDangKl n)
        {
            foreach (string d in (TEN_LAYER + "|" + TEN_VNI).Replace("\r", "").Replace("\n", "").Split('|'))
            {
                string ten = d.Substring(0, d.LastIndexOf('=')), mong = d.Substring(d.LastIndexOf('=') + 1);
                // tên tiếng Việt thử thêm hai cách gõ: bỏ dấu, TCVN3. TCVN3 không có ký tự riêng nào ngoài "èng" thì không phân biệt được với Unicode, không thử
                List<string> cach = new List<string> { ten }; string t3 = Tcvn3(ten);
                if (!TEN_VNI.Contains(ten + "=") && ten.Any(c => DAU_UNI.IndexOf(char.ToLowerInvariant(c)) >= 0)) { cach.Add(ChuVn.BoDau(ten)); if (t3.Any(c => c >= 0xA8 && c <= 0xBE) || t3.StartsWith("èng ", StringComparison.Ordinal)) cach.Add(t3); }
                foreach (string s in cach)
                {
                    GoiY g = n.Lop(s, 7, ""); int dn;
                    string ra = g.Loai == "ong" ? (g.Ma == "" ? "ong" : g.Ma.Replace("ONG_DN", "")) : g.Loai == "ong_gio" ? (mong == "gio" && g.Ma != "ONG_GIO_TA" ? "gio" : g.Ma == "ONG_GIO_TA" ? "tang_ap" : "gio") : g.Loai == "day" ? "day" : "khong";
                    k.Dung("tên layer " + s + " (" + ten + ")", ra == mong && (!int.TryParse(mong, out dn) || g.Chac == 0.9), ra + ", đúng là " + mong + "; " + Viet(g));
                }
            }
            // tên giống ống mà bị loại thì phải có lý do để câu báo nói ra
            foreach (string s in new[] { "ỐNG THOÁT D90", "COLD WATER PIPE DN50", "ĐƯỜNG XE CHỮA CHÁY", "BUỒNG THANG TĂNG ÁP" }) k.Dung("layer " + s + ": loại thì có lý do", n.Lop(s, 7, "").LyDo != "");
            k.Chu("layer không liên quan thì không có lý do", n.Lop("NỘI THẤT", 7, "").LyDo, "");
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
            foreach (object[] c in ds("layer")) { GoiY g = n.Lop((string)c[0], 256, ""); if (g.Chac == GoiY.NGUONG && co((string)c[2]) == "") g.Ma = ""; /* mã tạm lấy */ if (g.Loai != (string)c[1] || (g.Loai == "ong_gio" ? g.Ma != "" && (string)c[2] == "" : g.Ma != co((string)c[2]))) loi.Add(c[0] + " ra " + Viet(g)); }
            xong("tên layer", loi, ds("layer").Count()); loi = new List<string>();
            // tên xuất từ Revit kèm tên hệ thống ở đuôi: mặt bích của hệ trụ nước không phải trụ nước; van điều biến (viết sai MODUNLATING) không phải module báo cháy
            foreach (string[] c in new[] { new[] { "M_Flange-Slip-on - Standard-V115-Hệ Thống Chữa Cháy Ngoài Nhà _Fire Hydrant System_", "" }, new[] { "FIRE HYDRANT DN100", "NUOC_TRU" }, new[] { "KVS Valve_Modunlating Valve - DN65", "" }, new[] { "MODUN ĐỊA CHỈ", "BC_MODULE" } })
                k.Chu("tên " + c[0], n.LuatTen(c[0]), c[1]);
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
