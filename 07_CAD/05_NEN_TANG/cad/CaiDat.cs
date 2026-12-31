// Cài đặt người dùng dùng chung giữa plugin (TKPCCC.Cad.dll) và palette (TKPCCC.UI.dll, GiaoDien.cs gọi lại lớp này); bot chat, YouTube biên dịch kèm file này:
// %APPDATA%\TKPCCC\cai_dat.json, JSON phẳng khoá -> chuỗi. Biến môi trường TKPCCC_CAI_DAT trỏ file khác (bộ test).
// Người dùng 16/11: bảng layer dây báo cháy / ống chữa cháy thêm, xoá được (trang Cài đặt); chọn dây cho từng loại thiết bị (trang Báo cháy);
// chọn kiểu dim và cách dim tự động sau khi rải (trang Cài đặt).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace TKPCCC
{
    public static class CaiDat
    {
        public static string FileCaiDat
        {
            get
            {
                string e = Environment.GetEnvironmentVariable("TKPCCC_CAI_DAT");
                if (!string.IsNullOrEmpty(e)) return e;
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TKPCCC", "cai_dat.json");
            }
        }

        /// Mỗi lúc một nơi đụng vào file: palette, bot chat chạy nền, YouTube, AutoCAD thứ hai đều dùng chung nó. Chờ quá 2 giây (nơi kia treo) thì cứ làm.
        /// Tên chốt theo đường dẫn file: bộ thử dùng file riêng thì không bắt AutoCAD đang mở phải chờ. Đổi cách đặt tên phải thay cả ba DLL một lượt.
        static Dictionary<string, string> Giu(Func<Dictionary<string, string>> viec)
        {
            Mutex chot = null; bool giu = false;
            try
            {
                try { chot = new Mutex(false, "TKPCCC " + FileCaiDat.ToLowerInvariant().Replace('\\', '/')); giu = chot.WaitOne(2000); }
                catch (AbandonedMutexException) { giu = true; } // nơi giữ trước bị tắt giữa chừng: chốt về tay mình
                catch (System.Exception) { } // AutoCAD kia chạy quyền quản trị thì không mở được chốt của nó: vẫn làm
                return viec();
            }
            finally { if (giu) chot.ReleaseMutex(); if (chot != null) chot.Dispose(); }
        }

        /// Chưa có file: bảng rỗng. Có mà không đọc được: báo lỗi.
        static Dictionary<string, string> DocFile()
        {
            Dictionary<string, string> d = new Dictionary<string, string>();
            if (File.Exists(FileCaiDat))
                foreach (Match m in Regex.Matches(File.ReadAllText(FileCaiDat, Encoding.UTF8), "\"([A-Za-z_0-9]+)\"\\s*:\\s*\"([^\"\\\\]*(?:\\\\\\\\[^\"\\\\]*)*)\""))
                    d[m.Groups[1].Value] = m.Groups[2].Value.Replace("\\\\", "\\");
            return d;
        }

        public static Dictionary<string, string> DocTatCa()
        {
            try { return Giu(DocFile); }
            catch (System.Exception) { return new Dictionary<string, string>(); } // file hỏng: dùng mặc định
        }

        public static string Doc(string khoa, string macDinh)
        {
            string v;
            return DocTatCa().TryGetValue(khoa, out v) && v != "" ? v : macDinh;
        }

        /// Ghi một khoá, giữ các khoá khác (giá trị bỏ dấu ", dấu \ ghi thành \\ để JSON luôn hợp lệ).
        public static void Luu(string khoa, string giaTri)
        {
            try
            {
                Giu(delegate
                {
                    Dictionary<string, string> d = DocFile(); // không đọc được thì thôi ghi: ghi từ bảng rỗng là mất mọi khoá khác
                    d[khoa] = (giaTri ?? "").Replace("\"", "");
                    List<string> dong = new List<string>();
                    foreach (KeyValuePair<string, string> p in d) dong.Add("  \"" + p.Key + "\": \"" + p.Value.Replace("\\", "\\\\") + "\"");
                    Directory.CreateDirectory(Path.GetDirectoryName(FileCaiDat));
                    File.WriteAllText(FileCaiDat, "{\r\n" + string.Join(",\r\n", dong) + "\r\n}\r\n", new UTF8Encoding(false));
                    return d;
                });
                lopDau = null; // hai lần ghi trong một nhịp đồng hồ có cùng giờ ghi: lần tra sau phải đọc lại bảng layer
            }
            catch (System.Exception) { } // không ghi được: giá trị vẫn dùng trong phiên này nếu nơi gọi giữ lại
        }

        // ---------- Bảng layer dây, ống: khoá "lop_day" = các dòng "ten|mau|net|nhom|ghi_chu|ma" nối bằng ";" ----------
        // ma: mã vật tư loại tuyen, hoặc "he:<hệ>" cho layer ký hiệu thiết bị; bảng cũ 5 cột thì lấy phần sau PCCC_. Nhiều dòng cùng mã: vẽ theo dòng đầu, đếm mọi dòng.
        public static readonly string[][] LOP_MAC_DINH = {
            new[] { "PCCC_DAY_BC_10", "1", "Continuous", "BC", "Tín hiệu đầu báo, nút ấn thường", "DAY_BC_10" },
            new[] { "PCCC_DAY_BC", "6", "Continuous", "BC", "Mạch vòng địa chỉ (module, đầu báo, nút ấn địa chỉ)", "DAY_BC" },
            new[] { "PCCC_DAY_NGUON_15_FR", "5", "Continuous", "BC", "Nguồn chuông, còi đèn", "DAY_NGUON_15_FR" },
            new[] { "PCCC_ONG_DN100", "1", "Continuous", "CC", "Ống chính chữa cháy", "ONG_DN100" },
            new[] { "PCCC_ONG_DN50", "1", "Continuous", "CC", "Ống nhánh họng vách tường", "ONG_DN50" },
            new[] { "PCCC_ONG_DN25", "3", "Continuous", "CC", "Ống nhánh sprinkler", "ONG_DN25" },
        };

        public static List<string[]> LopDay() { return TachLop(Doc("lop_day", "")); }

        static List<string[]> TachLop(string s)
        {
            if (s == "") return LOP_MAC_DINH.Select(x => (string[])x.Clone()).ToList();
            List<string[]> kq = new List<string[]>();
            foreach (string dong in s.Split(';'))
            {
                string[] f = dong.Split('|');
                if (f.Length < 1 || f[0].Trim() == "") continue;
                string[] r = new string[6];
                for (int i = 0; i < 6; i++) r[i] = i < f.Length ? f[i].Trim() : "";
                if (r[1] == "") r[1] = "7";
                if (r[2] == "") r[2] = "Continuous";
                if (r[3] == "") r[3] = "BC";
                if (r[5] == "" && r[0].StartsWith("PCCC_", StringComparison.OrdinalIgnoreCase)) r[5] = r[0].Substring(5);
                kq.Add(r);
            }
            return kq;
        }

        /// Trang Báo cháy lưu dây theo TÊN layer nên dây đã chọn phải đi theo dòng của nó. doi: mọi dòng lấy từ bảng cũ {tên cũ, tên mới}, kể cả dòng không đổi tên; null = cùng tên là cùng dòng.
        /// Dòng mất, hoặc đổi cả tên lẫn mã: sang dòng còn đúng mã cũ (tên cũ trước, rồi dòng mới thêm). Không còn mã đó: theo dòng đổi tên; dòng đã xoá thì về layer gốc PCCC_<mã> (dòng không ghi mã: layer mặc định của vai trò), giữ tên đã xoá thì dây không được đếm.
        public static void LuuLopDay(IEnumerable<string[]> ds, IEnumerable<string[]> doi = null)
        {
            Func<string, string> sach = x => (x ?? "").Replace("\"", "").Replace(";", ",").Replace("|", "/").Trim();
            List<string[]> cu = LopDay();
            string[] day = VAI_TRO.Select(v => doi == null ? Doc("day_" + v[0], DayVaiTro(v[0])) : DayVaiTro(v[0])).ToArray(); // layer đang vẽ, kể cả vai trò chưa lưu lần nào; thẻ Layer (doi null) đã đổi khoá trước khi gọi
            string s = string.Join(";", ds.Where(r => r.Length > 0 && (r[0] ?? "").Trim() != "").Select(r => string.Join("|", Enumerable.Range(0, 6).Select(i => i < r.Length ? sach(r[i]) : ""))));
            Luu("lop_day", s);
            if (Doc("lop_day", "") != s) return; // chưa ghi được: đừng đổi dây đã chọn
            List<string[]> moi = TachLop(s);
            for (int k = 0; k < day.Length; k++)
            {
                string l = day[k], khoa = "day_" + VAI_TRO[k][0];
                string[] c = cu.FirstOrDefault(r => Cung(r[0], l));
                if (c == null) continue;
                Func<string[], bool> cungMa = r => r[5] != "" && Cung(BoHe(r[5]), BoHe(c[5]));
                string n = (doi ?? moi.Select(r => new[] { r[0], r[0] })).Where(x => Cung(x[0], l)).Select(x => sach(x[1])).FirstOrDefault();
                if (n == null || !Cung(n, l) && !moi.Any(r => Cung(r[0], n) && cungMa(r)))
                    n = moi.Where(cungMa).OrderBy(r => Cung(r[0], l) ? 0 : cu.Any(x => Cung(x[0], r[0])) ? 2 : 1).Select(r => r[0]).FirstOrDefault() ?? n ?? TenLop(c[5] != "" ? c[5] : VAI_TRO[k][2].Substring(5));
                if (n != Doc(khoa, "")) Luu(khoa, n);
            }
        }

        static bool Cung(string a, string b) { return a.Equals(b, StringComparison.OrdinalIgnoreCase); }

        static Dictionary<string, string> lopTheoMa, maTheoLop; static string lopDau; // bảng layer đã đọc, tra cho từng nét; dấu = đường dẫn + giờ ghi file

        static void DocBangLop()
        {
            string f = FileCaiDat, dau = f + "|" + File.GetLastWriteTimeUtc(f).Ticks;
            if (dau == lopDau) return;
            Dictionary<string, string> a = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase), b = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string[] r in LopDay())
            {
                if (r[5] == "") continue;
                string ma = BoHe(r[5]);
                if (!a.ContainsKey(ma)) a[ma] = r[0];
                if (!b.ContainsKey(r[0])) b[r[0]] = r[5];
            }
            lopTheoMa = a; maTheoLop = b; lopDau = dau;
        }
        /// Mã trong bảng layer bỏ chữ "he:" của layer ký hiệu thiết bị.
        public static string BoHe(string ma) { return ma.StartsWith("he:", StringComparison.OrdinalIgnoreCase) ? ma.Substring(3) : ma; }

        /// Layer để vẽ mã tuyến hoặc hệ thiết bị ("BC" hay "he:BC"): dòng đầu của mã trong bảng layer, chưa khai thì PCCC_<mã>.
        public static string TenLop(string ma)
        {
            string t;
            DocBangLop();
            return lopTheoMa.TryGetValue(BoHe(ma), out t) ? t : "PCCC_" + BoHe(ma);
        }

        /// Mã của layer theo bảng layer ("he:BC" = layer ký hiệu thiết bị); layer không có trong bảng thì null, kể cả layer tên PCCC_<mã>.
        public static string MaLop(string lop)
        {
            string m;
            DocBangLop();
            return maTheoLop.TryGetValue(lop, out m) ? m : null;
        }

        /// Layer do plugin vẽ: PCCC_… hoặc tên người dùng đổi trong bảng layer. Nhận vùng, hút khói không đọc nó như nét kiến trúc.
        public static bool LopPlugin(string lop) { return lop.StartsWith("PCCC_", StringComparison.OrdinalIgnoreCase) || MaLop(lop) != null; }

        // ---------- Dây theo vai trò thiết bị (trang Báo cháy): khoá "day_<vai trò>" = tên layer trong bảng ----------
        // { khoá, nhãn, layer mặc định }
        public static readonly string[][] VAI_TRO = {
            new[] { "dau_bao_thuong", "Đầu báo thường", "PCCC_DAY_BC_10" },
            new[] { "nut_nhan_thuong", "Nút nhấn thường", "PCCC_DAY_BC_10" },
            new[] { "dau_bao_dc", "Đầu báo địa chỉ", "PCCC_DAY_BC" },
            new[] { "nut_nhan_dc", "Nút nhấn địa chỉ", "PCCC_DAY_BC" },
            new[] { "zm", "Module ZM", "PCCC_DAY_BC" },
            new[] { "cm", "Module CM", "PCCC_DAY_BC" },
            new[] { "r2ml", "Module R2ML", "PCCC_DAY_BC" },
            new[] { "ngoai_vi", "Module ngoại vi khác", "PCCC_DAY_BC" },
            new[] { "chuong", "Chuông (dây nguồn)", "PCCC_DAY_NGUON_15_FR" },
        };

        public static string DayVaiTro(string vaiTro)
        {
            string[] r = VAI_TRO.FirstOrDefault(x => x[0] == vaiTro);
            string l = Doc("day_" + vaiTro, r != null ? r[2] : "PCCC_DAY_BC");
            return MaLop(l) == null && l.StartsWith("PCCC_", StringComparison.OrdinalIgnoreCase) ? TenLop(l.Substring(5)) : l; // layer mẫu đã đổi tên: theo tên mới
        }

        // ---------- Dim sau khi rải: kiểu dim (DimStyle, "" = hiện hành), cách dim, layer ----------
        public const string DIM_CHUOI = "chuoi", DIM_CHUOI_CHEO = "chuoi_cheo", DIM_KHONG = "khong";
        public static string DimKieu() { return Doc("dim_kieu", ""); }
        public static string DimDang() { string d = Doc("dim_dang", DIM_CHUOI); return d == DIM_CHUOI_CHEO || d == DIM_KHONG ? d : DIM_CHUOI; }
        public static string DimLop() { return Doc("dim_lop", "PCCC_KT"); }
    }
}
