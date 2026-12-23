// Hạ tầng thử thuần của 19_TINH_TOAN_PCCC (biên dịch thành exe bởi thu_tinh_toan.ps1, KHÔNG vào DLL plugin).
// Mỗi file thử khai một lớp tên Thu* có "public static void Chay(ThuKiem k)"; Main gọi mọi lớp đó bằng phản chiếu (theo tên),
// in DAT / LOI từng ca, cuối "TAT CA DAT" hoặc "CO n LOI" (exit 1). Lớp phụ của file thử phải LỒNG trong lớp Thu* của file đó.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace TKPCCC.TinhToan
{
    public class ThuKiem
    {
        public int SoDat, SoLoi;
        public string Lop = "";   // lớp Thu* đang chạy (in kèm khi lỗi)

        public void Dat(string ca) { SoDat++; Console.WriteLine("DAT   " + ca); }
        public void Loi(string ca, string ghiChu)
        {
            SoLoi++;
            Console.WriteLine("LOI   " + ca + (string.IsNullOrEmpty(ghiChu) ? "" : " (" + ghiChu + ")"));
        }

        /// Điều kiện đúng ⇒ DAT, sai ⇒ LOI kèm ghi chú.
        public bool Dung(string ca, bool dk) { return Dung(ca, dk, ""); }
        public bool Dung(string ca, bool dk, string ghiChu)
        {
            if (dk) Dat(ca); else Loi(ca, ghiChu);
            return dk;
        }

        /// Sai số tương đối: |thực − mong| ≤ tol·max(1, |mong|). Hai NaN coi là bằng nhau.
        public bool So(string ca, double thuc, double mong, double tol)
        {
            bool ok = (double.IsNaN(thuc) && double.IsNaN(mong))
                || (!double.IsNaN(thuc) && Math.Abs(thuc - mong) <= tol * Math.Max(1, Math.Abs(mong)));
            return Dung(ca, ok, "thuc=" + In(thuc) + ", mong=" + In(mong) + ", tol=" + In(tol));
        }
        public bool Gan(string ca, double thuc, double mong, double tol) { return So(ca, thuc, mong, tol); }

        /// Sai số tuyệt đối |thực − mong| ≤ tol.
        public bool SoTuyetDoi(string ca, double thuc, double mong, double tol)
        {
            bool ok = !double.IsNaN(thuc) && Math.Abs(thuc - mong) <= tol;
            return Dung(ca, ok, "thuc=" + In(thuc) + ", mong=" + In(mong) + ", tol=" + In(tol));
        }

        public bool Chu(string ca, string thuc, string mong)
        {
            return Dung(ca, string.Equals(thuc, mong, StringComparison.Ordinal), "thuc=\"" + thuc + "\", mong=\"" + mong + "\"");
        }

        /// Chuỗi thực chứa chuỗi con.
        public bool Chua(string ca, string thuc, string con)
        {
            bool ok = thuc != null && con != null && thuc.IndexOf(con, StringComparison.Ordinal) >= 0;
            return Dung(ca, ok, "khong thay \"" + con + "\" trong \"" + CatNgan(thuc) + "\"");
        }

        /// Hàm phải ném ngoại lệ (kiểm báo lỗi ở biên dữ liệu).
        public bool Nem(string ca, Action viec)
        {
            try { viec(); }
            catch (Exception) { Dat(ca); return true; }
            Loi(ca, "khong nem ngoai le");
            return false;
        }

        /// Mọi ô số của danh sách có miền: không có thì NgoaiMien trả "", chữ gõ sai thành "thiếu" hoặc bị bỏ im lặng.
        public void CoMien(string ca, List<ThamSo> ds)
        {
            List<string> thieu = new List<string>();
            foreach (ThamSo t in ds)
                if (t.LuaChon == null && t.Kiem == null && !t.ChiDoc && double.IsNaN(t.Min) && double.IsNaN(t.Max) && (!string.IsNullOrEmpty(t.DonVi) || !double.IsNaN(t.So()))) thieu.Add(t.Ma);
            Dung(ca + " mọi ô số có miền (" + ds.Count + " tham số)", thieu.Count == 0 && ds.Count > 0, string.Join(", ", thieu.ToArray()));
        }

        /// Mọi "nguyen_van" của JSON 03_DU_LIEU_TINH phải có NGUYÊN ở dòng ghi trong "nguon" (<đường dẫn từ gốc repo>:<dòng[,dòng]>), ít nhất itNhat chuỗi.
        public void NguyenVan(string ca, object json, int itNhat)
        {
            string goc19 = TimDuLieu.ThuMucGoc(); // gốc repo = <19_TINH_TOAN_PCCC>\..\..
            string goc = goc19 == null ? null : Directory.GetParent(Directory.GetParent(goc19).FullName).FullName;
            if (!Dung(ca + " gốc repo có 01_TRI_THUC", goc != null && Directory.Exists(Path.Combine(goc, "01_TRI_THUC")))) return;
            int dem = 0; List<string> loi = new List<string>();
            DuyetNguyenVan(json, "", goc, new Dictionary<string, string[]>(), ref dem, loi);
            Dung(ca + " mọi nguyen_van có NGUYÊN ở dòng nguon (" + dem + " chuỗi)", loi.Count == 0 && dem >= itNhat,
                loi.Count + " lỗi: " + string.Join(" || ", loi.GetRange(0, Math.Min(5, loi.Count)).ToArray()));
        }

        static void DuyetNguyenVan(object o, string duong, string goc, Dictionary<string, string[]> nho, ref int dem, List<string> loi)
        {
            Dictionary<string, object> d = DocJson.Obj(o);
            if (d != null)
            {
                object nv = DocJson.Lay(d, "nguyen_van");
                string ng = DocJson.Chu(DocJson.Lay(d, "nguon"));
                Match m = Regex.Match(ng, @"^([^:]+\.md):([\d,\-\s]+)\z");
                if (nv != null && m.Success)
                {
                    string file = Path.Combine(goc, m.Groups[1].Value.Replace('/', Path.DirectorySeparatorChar));
                    string[] dong;
                    if (!nho.TryGetValue(file, out dong))
                    {
                        dong = File.Exists(file) ? Regex.Split(File.ReadAllText(file, System.Text.Encoding.UTF8), "\r?\n") : null;
                        nho[file] = dong;
                    }
                    List<string> cho = new List<string>();
                    if (dong != null)
                        foreach (string p in m.Groups[2].Value.Split(','))
                        {
                            string[] ab = p.Trim().Split('-');
                            int a = int.Parse(ab[0]), b = ab.Length > 1 ? int.Parse(ab[1]) : a;
                            for (int x = a; x <= b; x++) if (x >= 1 && x <= dong.Length) cho.Add(dong[x - 1]);
                        }
                    object[] ds = DocJson.Mang(nv);
                    if (ds == null) ds = new object[] { nv };
                    foreach (object s in ds)
                    {
                        dem++;
                        string chu = DocJson.Chu(s);
                        if (!cho.Contains(chu)) loi.Add(duong + " \"" + (chu.Length > 60 ? chu.Substring(0, 60) : chu) + "\" không có ở " + ng);
                    }
                }
                foreach (KeyValuePair<string, object> kv in d) DuyetNguyenVan(kv.Value, duong + "." + kv.Key, goc, nho, ref dem, loi);
                return;
            }
            object[] mg = DocJson.Mang(o);
            if (mg != null) for (int i = 0; i < mg.Length; i++) DuyetNguyenVan(mg[i], duong + "[" + i + "]", goc, nho, ref dem, loi);
        }

        public static string In(double x) { return x.ToString("R", CultureInfo.InvariantCulture); }
        static string CatNgan(string s) { return s == null ? "null" : (s.Length > 200 ? s.Substring(0, 200) + "..." : s); }
    }

    public static class ThuChung
    {
        public static int Main(string[] args)
        {
            try { Console.OutputEncoding = new UTF8Encoding(false); } catch (Exception) { }
            ThuKiem k = new ThuKiem();
            List<Type> lop = new List<Type>();
            foreach (Type t in typeof(ThuChung).Assembly.GetTypes())
            {
                if (t.IsNested || !t.Name.StartsWith("Thu") || t == typeof(ThuKiem) || t == typeof(ThuChung)) continue;
                MethodInfo m = t.GetMethod("Chay", BindingFlags.Public | BindingFlags.Static, null, new Type[] { typeof(ThuKiem) }, null);
                if (m != null) lop.Add(t);
            }
            lop.Sort(delegate(Type a, Type b) { return string.CompareOrdinal(a.Name, b.Name); });
            if (lop.Count == 0) k.Loi("khong co lop Thu* nao co Chay(ThuKiem)", "");
            foreach (Type t in lop)
            {
                Console.WriteLine("--- " + t.Name);
                k.Lop = t.Name;
                try { t.GetMethod("Chay", new Type[] { typeof(ThuKiem) }).Invoke(null, new object[] { k }); }
                catch (TargetInvocationException ex) { k.Loi(t.Name + " nem ngoai le", (ex.InnerException ?? ex).ToString()); }
                catch (Exception ex) { k.Loi(t.Name + " nem ngoai le", ex.ToString()); }
            }
            Console.WriteLine(k.SoLoi == 0 ? "TAT CA DAT (" + k.SoDat + " ca)" : "CO " + k.SoLoi + " LOI (" + k.SoDat + " dat)");
            return k.SoLoi == 0 ? 0 : 1;
        }
    }
}
