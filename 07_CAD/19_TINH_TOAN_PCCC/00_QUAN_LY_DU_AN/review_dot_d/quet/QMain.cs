// Chay bo quet: <exe> <kieu> <hat dau> <hat cuoi> [them]; <exe> <ten ham> [tham so...] goi thang ham do. Bang kieu: ../../REVIEW_THUY_LUC.md muc 5; ca bo: quet_het.sh.
using T = Thu10_MangOng;
public static class QMain
{
    public static int Main(string[] a)
    {
        System.Console.OutputEncoding = new System.Text.UTF8Encoding(false);
        System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
        System.Reflection.MethodInfo ham = typeof(T).GetMethod(a[0], System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
        if (ham != null)
        {
            System.Reflection.ParameterInfo[] p = ham.GetParameters(); object[] ts = new object[p.Length];
            for (int i = 0; i < p.Length; i++) ts[i] = System.Convert.ChangeType(a[i + 1], p[i].ParameterType, System.Globalization.CultureInfo.InvariantCulture);
            ham.Invoke(null, ts); System.Console.WriteLine(sw.Elapsed.TotalSeconds.ToString("0.0") + " s"); return 0;
        }
        int tu = int.Parse(a[1]), den = int.Parse(a[2]); double them = a.Length > 3 ? double.Parse(a[3], System.Globalization.CultureInfo.InvariantCulture) : 0;
        switch (a[0])
        {
            case "1": T.Quet1(tu, den, (int)them); break;
            case "2": T.Quet2(tu, den); break;
            case "3": T.Quet3(tu, den); break;
            case "9": T.Quet9(tu, den, (int)them, int.Parse(a[4]), int.Parse(a[5]), int.Parse(a[6])); break;
            case "10": T.Quet10(tu, den); break;
            case "11": T.Quet11(); break;
            case "12": T.Quet12(tu, den, (int)them); break;
            case "14": T.Quet14(tu, den); break;
            case "15": T.Quet15(tu, den, them); break;
            case "16": T.Quet16(tu, den); break;
            case "20": T.Quet20(); break;
            case "nt": T.A_NhieuTang(tu, den, ""); break;
            case "ve": T.A_VeLai(tu, den, (int)them); break;
            case "nho": T.A_DeuNho(false, tu, den, (int)them, a.Length > 4); break;
            case "vnho": T.A_DeuNho(true, tu, den, (int)them, a.Length > 4); break;
            case "xoay": T.A_Xoay(tu, den, 2, them); break;
            case "lat": T.A_Lat(tu, den, (int)them, false); break;
            case "cat": T.A_Lat(tu, den, (int)them, true); break;
            case "t": T.ThoiGian(); break;
            case "k19": T.K19Ngau(tu, den); break;
            case "k19t": T.K19That(); break;
            case "gga": T.QuetGga(tu, den, (int)them, int.Parse(a[4])); break;
            default: System.Console.WriteLine("khong co kieu " + a[0]); return 1;
        }
        System.Console.WriteLine(sw.Elapsed.TotalSeconds.ToString("0.0") + " s");
        return 0;
    }
}
