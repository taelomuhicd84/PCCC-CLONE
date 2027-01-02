# Bien dich CA plugin cua worktree (TKPCCC.Cad.dll + TKPCCC.UI.dll, glob nhu build.bat: 07_CAD\??_*\cad, 07_CAD\??_*\??_*\cad, ui tuong tu,
# KE CA 05_NEN_TANG\chung\HangDoi.cs) ra %TEMP%\tkpccc_tt_<guid>\ - khong cham bundle, khong cai dat. Chep vat_tu.json, ong_nhanh_dn.json,
# ky_hieu.json, ghi nguon_vat_tu.txt (TimDuLieu tim 19_ qua file nay). In "OK <thu muc>" hoac "LOI ..." (exit 1).
# Chay: powershell -ExecutionPolicy Bypass -File bien_dich_thu.ps1      (file nay chi dung chu ASCII)
param([string]$Ra = '')
$ErrorActionPreference = 'Stop'
$ACAD = if ($env:ACAD_DIR) { $env:ACAD_DIR } else { 'C:\Program Files\Autodesk\AutoCAD 2021' }
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$CAD = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)   # ...\07_CAD
$GOC = Split-Path -Parent $CAD                                   # goc repo / worktree
if (-not (Test-Path "$ACAD\acdbmgd.dll")) { Write-Host "LOI: khong thay AutoCAD 2021 o $ACAD (dat ACAD_DIR)"; exit 1 }

$CS_CAD = @(Get-ChildItem "$CAD\??_*\cad\*.cs", "$CAD\??_*\??_*\cad\*.cs" -ErrorAction SilentlyContinue | Where-Object { $_.FullName -notlike "*\20_Tinh_PCCC\*" } | ForEach-Object FullName)
$CS_UI = @(Get-ChildItem "$CAD\??_*\ui\*.cs", "$CAD\??_*\??_*\ui\*.cs" -ErrorAction SilentlyContinue | Where-Object { $_.FullName -notlike "*\20_Tinh_PCCC\*" } | ForEach-Object FullName)
if (-not $CS_CAD.Count -or -not $CS_UI.Count) { Write-Host "LOI: khong gom duoc file cad / ui tu $CAD"; exit 1 }

$T = if ($Ra) { $Ra } else { Join-Path $env:TEMP ('tkpccc_tt_' + [guid]::NewGuid().ToString('N').Substring(0, 8)) }
New-Item -ItemType Directory -Force $T | Out-Null

& "$FW\csc.exe" /nologo /target:library /platform:x64 /codepage:65001 /out:"$T\TKPCCC.Cad.dll" `
  "/r:$ACAD\acdbmgd.dll" "/r:$ACAD\accoremgd.dll" "/r:$FW\System.Web.Extensions.dll" /r:System.Core.dll /r:System.IO.Compression.dll /r:System.Management.dll `
  /r:System.Windows.Forms.dll /r:System.Drawing.dll $CS_CAD "$CAD\05_NEN_TANG\chung\HangDoi.cs"
if ($LASTEXITCODE) { Write-Host "LOI: bien dich TKPCCC.Cad.dll"; exit 1 }

& "$FW\csc.exe" /nologo /target:library /platform:x64 /codepage:65001 /out:"$T\TKPCCC.UI.dll" `
  "/r:$ACAD\acdbmgd.dll" "/r:$ACAD\accoremgd.dll" "/r:$ACAD\acmgd.dll" "/r:$ACAD\AdWindows.dll" `
  "/r:$FW\WPF\PresentationCore.dll" "/r:$FW\WPF\WindowsBase.dll" "/r:$FW\System.Xaml.dll" `
  "/r:$FW\System.Web.Extensions.dll" /r:System.Core.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll "/r:$T\TKPCCC.Cad.dll" $CS_UI
if ($LASTEXITCODE) { Write-Host "LOI: bien dich TKPCCC.UI.dll"; exit 1 }

foreach ($f in @("$GOC\03_DU_LIEU\vat_tu.json", "$GOC\03_DU_LIEU\khoi_luong.json", "$GOC\03_DU_LIEU\bo_tri_chuong_exit.json", "$GOC\03_DU_LIEU\ong_nhanh_dn.json", "$CAD\03_DU_LIEU_VE\ky_hieu\ky_hieu.json")) {
  if (Test-Path $f) { Copy-Item -Force $f $T } else { Write-Host "CANH BAO: khong co $f" }
}
[IO.File]::WriteAllText("$T\nguon_vat_tu.txt", "$GOC\03_DU_LIEU\vat_tu.json`r`n", (New-Object Text.UTF8Encoding($false)))
Write-Host "OK $T"
exit 0
