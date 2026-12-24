// VoAcad.cs: vo cua accoreconsole cho bo thu (chay_thu.ps1, thu_mcp.ps1, cong_vung.cjs bien dich ra <thu muc thu>\accoreconsole.exe). ASCII only, C# 5.
// Mo accoreconsole that (%ACAD_GOC%) voi dau vao khong bao gio het: kich ban het ma con dung o cho hoi diem thi no nam cho (script goi tat khi qua gio),
// khong doc EOF roi keu bip vo tan (moi tieng bip taskhostw giu mot luong; da lam sap may 23/12 va 24/12). Vo bi tat thi accoreconsole that tat theo (job).
using System; using System.Diagnostics; using System.Runtime.InteropServices;
class VoAcad
{
    [StructLayout(LayoutKind.Sequential)]
    struct Han { public long a, b; public uint co; public UIntPtr c, d; public uint e; public UIntPtr f; public uint g, h; public ulong i1, i2, i3, i4, i5, i6; public UIntPtr j, k, l, m; }
    [DllImport("kernel32")] static extern IntPtr CreateJobObjectW(IntPtr baoMat, IntPtr ten);
    [DllImport("kernel32")] static extern bool SetInformationJobObject(IntPtr job, int loai, ref Han han, int dai);
    [DllImport("kernel32")] static extern bool AssignProcessToJobObject(IntPtr job, IntPtr tienTrinh);

    static int Main()
    {
        string lenh = Environment.CommandLine; // giu nguyen dau ngoac kep cua tham so
        int k = lenh[0] == '"' ? lenh.IndexOf('"', 1) + 1 : (lenh + " ").IndexOf(' ');
        string goc = Environment.GetEnvironmentVariable("ACAD_GOC") ?? @"C:\Program Files\Autodesk\AutoCAD 2021";
        Process p = Process.Start(new ProcessStartInfo(goc + "\\accoreconsole.exe", lenh.Substring(k).Trim()) { UseShellExecute = false, RedirectStandardInput = true });
        IntPtr job = CreateJobObjectW(IntPtr.Zero, IntPtr.Zero);
        Han han = new Han { co = 0x2000 }; // JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE
        SetInformationJobObject(job, 9, ref han, Marshal.SizeOf(typeof(Han)));
        AssignProcessToJobObject(job, p.Handle);
        p.WaitForExit();
        return p.ExitCode;
    }
}
