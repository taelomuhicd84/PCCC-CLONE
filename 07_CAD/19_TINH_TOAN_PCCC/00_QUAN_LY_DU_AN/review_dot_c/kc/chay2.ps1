param([string]$Ban = 'moi', [string]$Tep = 'Kc.cs')
$ErrorActionPreference = 'Stop'
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$W = 'C:\Users\HP\OneDrive\1_Claude\1_TKPCCC\07_CAD\.claude\worktrees\tinh-toan-pccc\07_CAD\19_TINH_TOAN_PCCC'
$S = $PSScriptRoot
if ($Ban -eq "cu") { $G = "$S\cu\07_CAD\19_TINH_TOAN_PCCC" } elseif ($Ban -eq "st") { $G = "$S\st\07_CAD\19_TINH_TOAN_PCCC" } else { $G = $W }
$nguon = @()
foreach ($d in @("$G\05_NEN_TANG_TINH\cad", "$G\10_THUY_LUC\cad")) {
  foreach ($f in Get-ChildItem "$d\*.cs") {
    if ((Get-Content -Raw -Encoding UTF8 $f.FullName) -match 'Autodesk') { continue }
    $nguon += $f.FullName
  }
}
$exe = "$S\kc_$Ban.exe"
& "$FW\csc.exe" /nologo /target:exe /platform:x64 /codepage:65001 /out:"$exe" /r:System.Core.dll /r:System.Drawing.dll "/r:$FW\System.Web.Extensions.dll" "$S\$Tep" $nguon
if ($LASTEXITCODE) { Write-Host "CO LOI BIEN DICH"; exit 1 }
$env:TKPCCC_TT_DIR = $W
[Console]::OutputEncoding = [Text.Encoding]::UTF8
& $exe $args
exit $LASTEXITCODE
