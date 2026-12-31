# Thu luoi layer o trang Cai dat (BangChinh.cs) va o chon day o trang Bao chay (BangBoTri.cs) KHONG can AutoCAD: boc nguyen van hai doan ma do, chay tren desktop an.
# Chay: powershell -ExecutionPolicy Bypass -File 07_CAD\04_KIEM_THU\thu_trang_cai_dat.ps1  -> phai ra TAT CA DAT (vai giay; chay_thu.ps1 goi). Chi dung chu ASCII.
$ErrorActionPreference = 'Stop'
$CAD = Split-Path $PSScriptRoot
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$T = Join-Path $env:TEMP ('tkpccc_tcd_' + [Guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory $T | Out-Null
function Doan($tep, $mau) {
  $m = [regex]::Match([IO.File]::ReadAllText("$CAD\$tep").Replace("`r", ''), $mau)
  if (-not $m.Success) { throw "$tep khong con doan: $mau" }
  $m.Value
}
$luoi = (Doan '05_NEN_TANG\ui\BangChinh.cs' '(?sm)^        static Control BangLopDay\(\).*?^        \}') -replace '^        static', '        public static'
$BC = '09_PCCC\02_BAO_CHAY\ui\BangBoTri.cs'
$truong = Doan $BC '(?m)^        readonly List<KeyValuePair<string, ComboBox>> chonDay .*\n.* dangNap;.*$'
$dung = Doan $BC '(?s)            TableLayoutPanel bang = new TableLayoutPanel\(\);.*?VisibleChanged \+= delegate \{ if \(Visible\) NapChonDay\(\); \};'
$nap = Doan $BC '(?sm)^        void NapChonDay\(\).*?^        \}'
$oChon = Doan $BC '(?sm)^        class OKhongLan : ComboBox.*?^        \}'
[IO.File]::WriteAllText("$T\Doan.cs", @"
using System; using System.Collections.Generic; using System.Drawing; using System.Linq; using System.Windows.Forms;
namespace TKPCCC
{
    public static class LuoiThat
    {
$luoi
    }
    public class TrangDay : UserControl
    {
$oChon
        public List<KeyValuePair<string, ComboBox>> Chon { get { return chonDay; } }
$truong
        public TrangDay()
        {
            Control f = this;
$dung
        }
$nap
    }
}
"@)
& "$FW\csc.exe" /nologo /platform:x64 /codepage:65001 "/out:$T\ThuTrangCaiDat.exe" /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll "$PSScriptRoot\ThuTrangCaiDat.cs" "$T\Doan.cs" "$CAD\05_NEN_TANG\cad\CaiDat.cs"
if ($LASTEXITCODE) { 'CO LOI BIEN DICH'; exit 1 }
$env:TKPCCC_CAI_DAT = "$T\cai_dat.json"   # khong ghi vao cai dat cua nguoi dung
& "$T\ThuTrangCaiDat.exe"; $ma = $LASTEXITCODE
Remove-Item -Recurse -Force $T -ErrorAction SilentlyContinue
exit $ma
