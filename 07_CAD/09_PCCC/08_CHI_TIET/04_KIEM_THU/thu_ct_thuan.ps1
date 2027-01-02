# Thu LOI THUAN cua hang muc chi tiet lap dat (file cad\*.cs khong co chu Autodesk): khong can accoreconsole, chay khoang 1 giay. File nay chi dung chu ASCII.
#   /c/TKPCCC_THU/canh/Cong.exe -- powershell -NoProfile -ExecutionPolicy Bypass -File <...>/09_PCCC/08_CHI_TIET/04_KIEM_THU/thu_ct_thuan.ps1
# File thu: 04_KIEM_THU\Thu08_*.cs, moi file mot lop Thu08_* co "public static void Chay(ThuKiem k)" (ThuChung.cs cua 19_ goi bang phan chieu).
param([string]$Goc = '', [string]$Thu = $PSScriptRoot)
$ErrorActionPreference = 'Stop'; [Console]::OutputEncoding = [Text.Encoding]::UTF8
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
if (-not $Goc) { $Goc = (Resolve-Path "$PSScriptRoot\..\..\..\..").Path }
$G19 = "$Goc\07_CAD\19_TINH_TOAN_PCCC"
$cs = @(Get-ChildItem "$G19\05_NEN_TANG_TINH\cad\*.cs", "$G19\10_THUY_LUC\cad\*.cs", "$Goc\07_CAD\05_NEN_TANG\chung\HangDoi.cs", "$Goc\07_CAD\09_PCCC\08_CHI_TIET\cad\*.cs" -ErrorAction SilentlyContinue |
  Where-Object { (Get-Content -Raw -Encoding UTF8 $_.FullName) -notmatch 'Autodesk' } | ForEach-Object FullName)
$cs += "$G19\04_KIEM_THU_TINH\ThuChung.cs"; $cs += @(Get-ChildItem "$Thu\Thu08_*.cs" | ForEach-Object FullName)
$exe = Join-Path $env:TEMP ('tkpccc_ct_' + [guid]::NewGuid().ToString('N').Substring(0, 8) + '.exe')
& "$FW\csc.exe" /nologo /target:exe /platform:x64 /codepage:65001 /out:"$exe" /r:System.Core.dll /r:System.IO.Compression.dll /r:System.Drawing.dll "/r:$FW\System.Web.Extensions.dll" $cs
if ($LASTEXITCODE) { 'CO LOI BIEN DICH'; exit 1 }
$env:TKPCCC_TT_DIR = $G19; $env:TKPCCC_CT_GOC = $Goc
& $exe; $ma = $LASTEXITCODE
Remove-Item $exe
exit $ma
