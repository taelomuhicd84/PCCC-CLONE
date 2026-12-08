// Hạ tầng thử thuần của 19_TINH_TOAN_PCCC (biên dịch thành exe bởi thu_tinh_toan.ps1, KHÔNG vào DLL plugin).
// Mỗi file thử khai một lớp tên Thu* có "public static void Chay(ThuKiem k)"; Main gọi mọi lớp đó bằng phản chiếu (theo tên),
// in DAT / LOI từng ca, cuối "TAT CA DAT" hoặc "CO n LOI" (exit 1). Lớp phụ của file thử phải LỒNG trong lớp Thu* của file đó.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;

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
