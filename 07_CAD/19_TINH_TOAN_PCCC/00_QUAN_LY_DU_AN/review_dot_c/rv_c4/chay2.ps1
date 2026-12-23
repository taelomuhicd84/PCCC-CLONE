# Bien dich bo nguon chi dinh (sau C4 = worktree, truoc C4 = truoc\cad5 + truoc\cad10) + ThuChung + file thu -> exe -> chay.
param([string]$Bo = 'sau', [string]$Tep = 'ThuSoSanh.cs')
$ErrorActionPreference = 'Stop'
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$G19 = 'C:\Users\HP\OneDrive\1_Claude\1_TKPCCC\07_CAD\.claude\worktrees\tinh-toan-pccc\07_CAD\19_TINH_TOAN_PCCC'
$GOC = $PSScriptRoot
if ($Bo -eq 'truoc') { $dsDir = @("$GOC\truoc\cad5", "$GOC\truoc\cad10") } else { $dsDir = @("$G19\05_NEN_TANG_TINH\cad", "$G19\10_THUY_LUC\cad") }
$nguon = @()
foreach ($thuMuc in $dsDir) {
  foreach ($f in Get-ChildItem "$thuMuc\*.cs") {
    if ((Get-Content -Raw -Encoding UTF8 $f.FullName) -match 'Autodesk') { continue }
    $nguon += $f.FullName
  }
}
$dsTep = @("$G19\04_KIEM_THU_TINH\ThuChung.cs", "$GOC\$Tep")
$exe = "$GOC\Rv_$Bo.exe"
& "$FW\csc.exe" /nologo /target:exe /platform:x64 /codepage:65001 /out:"$exe" /r:System.Core.dll /r:System.Drawing.dll "/r:$FW\System.Web.Extensions.dll" $nguon $dsTep
if ($LASTEXITCODE) { Write-Host "CO LOI BIEN DICH"; exit 1 }
$env:TKPCCC_TT_DIR = $G19
[Console]::OutputEncoding = [Text.Encoding]::UTF8
& $exe
exit $LASTEXITCODE
