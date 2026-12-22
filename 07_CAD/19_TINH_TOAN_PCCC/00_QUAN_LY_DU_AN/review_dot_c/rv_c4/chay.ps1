param([string]$Ban = 'moi', [string]$Def = '')
$ErrorActionPreference = 'Stop'
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$W = 'C:\Users\HP\OneDrive\1_Claude\1_TKPCCC\07_CAD\.claude\worktrees\tinh-toan-pccc\07_CAD\19_TINH_TOAN_PCCC'
$S = $PSScriptRoot
if ($Ban -eq 'cu') { $G = "$S\old\07_CAD\19_TINH_TOAN_PCCC" } else { $G = $W }
$nguon = @()
foreach ($d in @("$G\05_NEN_TANG_TINH\cad", "$G\10_THUY_LUC\cad")) {
  foreach ($f in Get-ChildItem "$d\*.cs") {
    if ((Get-Content -Raw -Encoding UTF8 $f.FullName) -match 'Autodesk') { continue }
    if ($Ban -eq 'brute' -and $f.Name -eq 'GiaiMang.cs') { $nguon += "$S\brute\GiaiMang.cs"; continue }
    $nguon += $f.FullName
  }
}
$exe = "$S\rv_$Ban.exe"
$defs = @()
if ($Ban -ne 'cu') { $defs += 'MOI' }
if ($Def) { $defs += $Def }
$dArg = if ($defs.Count) { '/define:' + ($defs -join ';') } else { '/define:X' }
& "$FW\csc.exe" /nologo /target:exe /platform:x64 /codepage:65001 /out:"$exe" $dArg /r:System.Core.dll "$S\ThuRv.cs" $nguon
if ($LASTEXITCODE) { Write-Host "CO LOI BIEN DICH"; exit 1 }
$env:TKPCCC_TT_DIR = $W
[Console]::OutputEncoding = [Text.Encoding]::UTF8
& $exe $args
exit $LASTEXITCODE
