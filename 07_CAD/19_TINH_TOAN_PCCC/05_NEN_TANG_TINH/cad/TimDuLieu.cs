// Khung tính toán PCCC — tìm thư mục dữ liệu / tri thức của 19_TINH_TOAN_PCCC và đọc JSON. File THUẦN (System + System.Web.Extensions).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace TKPCCC.TinhToan
{
    public static class TimDuLieu
    {
        public const string BIEN_GOC = "TKPCCC_TT_DIR";
        const string TRI_THUC = "01_TRI_THUC_TINH", DU_LIEU = "03_DU_LIEU_TINH";
        static string nho;
        static bool daTim;

        /// Thư mục có 01_TRI_THUC_TINH hoặc 03_DU_LIEU_TINH; nhớ kết quả (gọi XoaNho để tìm lại).
        public static string ThuMucGoc()
        {
            if (daTim) return nho;
            string dll = null;
            try { dll = Path.GetDirectoryName(typeof(TimDuLieu).Assembly.Location); }
            catch (Exception) { }
            nho = ThuMucGoc(Environment.GetEnvironmentVariable(BIEN_GOC), dll);
            daTim = true;
            return nho;
        }

        /// Thuần, không nhớ: env → <dll>\tinh_toan → <repo>\07_CAD\19_TINH_TOAN_PCCC (repo = cha thư mục chứa vat_tu.json ghi trong
        /// <dll>\nguon_vat_tu.txt) → đi ngược từ thư mục DLL tìm "07_CAD\19_TINH_TOAN_PCCC". Không có ⇒ null.
        public static string ThuMucGoc(string env, string thuMucDll)
        {
            if (!string.IsNullOrEmpty(env) && HopLe(env.Trim().Trim('"'))) return ChuanHoa(env.Trim().Trim('"'));
            if (string.IsNullOrEmpty(thuMucDll)) return null;
            string g = Path.Combine(thuMucDll, "tinh_toan");
            if (HopLe(g)) return ChuanHoa(g);
            try
            {
                string f = Path.Combine(thuMucDll, "nguon_vat_tu.txt");
                if (File.Exists(f))
                {
                    string vt = File.ReadAllText(f, Encoding.UTF8).Trim().Trim('"');
                    if (vt.Length > 0)
                    {
                        string repo = Path.GetDirectoryName(Path.GetDirectoryName(Path.GetFullPath(vt)));
                        if (repo != null)
                        {
                            g = Path.Combine(repo, "07_CAD", "19_TINH_TOAN_PCCC");
                            if (HopLe(g)) return ChuanHoa(g);
                        }
                    }
                }
            }
            catch (Exception) { } // nguon_vat_tu.txt hỏng: tìm tiếp cách sau
            try
            {
                DirectoryInfo d = new DirectoryInfo(thuMucDll);
                while (d != null)
                {
                    g = Path.Combine(d.FullName, "07_CAD", "19_TINH_TOAN_PCCC");
                    if (HopLe(g)) return ChuanHoa(g);
                    if (string.Equals(d.Name, "07_CAD", StringComparison.OrdinalIgnoreCase))
                    {
                        g = Path.Combine(d.FullName, "19_TINH_TOAN_PCCC");
                        if (HopLe(g)) return ChuanHoa(g);
                    }
                    d = d.Parent;
                }
            }
            catch (Exception) { }
            return null;
        }

        static bool HopLe(string g)
        {
            try { return Directory.Exists(Path.Combine(g, TRI_THUC)) || Directory.Exists(Path.Combine(g, DU_LIEU)); }
            catch (Exception) { return false; }
        }

        static string ChuanHoa(string g) { return Path.GetFullPath(g).TrimEnd('\\', '/'); }

        public static void XoaNho() { nho = null; daTim = false; }

        public static string FileTriThuc(string ten) { return FileCon(TRI_THUC, ten); }
        public static string FileDuLieu(string ten) { return FileCon(DU_LIEU, ten); }

        static string FileCon(string thuMuc, string ten)
        {
            string g = ThuMucGoc();
            if (g == null || string.IsNullOrEmpty(ten)) return null;
            string f = Path.Combine(g, thuMuc, ten);
            return File.Exists(f) ? f : null;
        }

        /// Đọc UTF-8 (có hoặc không BOM). file null / không có ⇒ null.
        public static string DocChu(string file)
        {
            if (string.IsNullOrEmpty(file) || !File.Exists(file)) return null;
            return File.ReadAllText(file, Encoding.UTF8);
        }

        /// Câu báo dùng chung khi thiếu file dữ liệu (để người dùng biết đã tìm ở đâu).
        public static string MoTaCachTim()
        {
            return "đặt biến môi trường " + BIEN_GOC + " = thư mục 07_CAD\\19_TINH_TOAN_PCCC, hoặc chép thư mục đó thành \"tinh_toan\" cạnh TKPCCC.Cad.dll"
                + " (thư mục gốc đang dùng: " + (ThuMucGoc() ?? "không tìm thấy") + ")";
        }
    }

    public static class DocJson
    {
        static JavaScriptSerializer Moi()
        {
            JavaScriptSerializer js = new JavaScriptSerializer();
            js.MaxJsonLength = int.MaxValue;
            js.RecursionLimit = 1000;
            return js;
        }

        /// Đọc file JSON (UTF-8). Thiếu file / JSON hỏng ⇒ ném lỗi CÓ tên file + lý do để báo người dùng.
        public static object Doc(string file)
        {
            if (string.IsNullOrEmpty(file) || !File.Exists(file))
                throw new FileNotFoundException("Không có file dữ liệu " + (file ?? "(chưa tìm thấy)") + ": " + TimDuLieu.MoTaCachTim(), file);
            try { return DocChuoi(File.ReadAllText(file, Encoding.UTF8)); }
            catch (ArgumentException ex) { throw new InvalidDataException("File " + file + " không phải JSON hợp lệ: " + ex.Message, ex); }
        }

        public static object DocChuoi(string json) { return Moi().DeserializeObject(json ?? "null"); }

        public static string Viet(object o) { return Moi().Serialize(o); }

        public static Dictionary<string, object> Obj(object o) { return o as Dictionary<string, object>; }

        public static object[] Mang(object o)
        {
            object[] a = o as object[];
            if (a != null) return a;
            ArrayList al = o as ArrayList;
            return al != null ? al.ToArray() : null;
        }

        public static double So(object o)
        {
            if (o == null) return double.NaN;
            if (o is double) return (double)o;
            if (o is int) return (int)o;
            if (o is long) return (long)o;
            if (o is decimal) return (double)(decimal)o;
            if (o is float) return (float)o;
            string s = o as string;
            return s != null ? SoVn.DocSoNhap(s) : double.NaN;
        }

        public static string Chu(object o)
        {
            if (o == null) return "";
            if (o is double) return ((double)o).ToString("R", CultureInfo.InvariantCulture);
            if (o is decimal) return ((decimal)o).ToString(CultureInfo.InvariantCulture);
            return Convert.ToString(o, CultureInfo.InvariantCulture);
        }

        public static object Lay(Dictionary<string, object> d, string khoa)
        {
            object v;
            if (d == null || khoa == null || !d.TryGetValue(khoa, out v)) return null;
            return v;
        }
    }
}
