# Kiem goi plugin vua dong (07_CAD\TKPCCC.bundle\Contents): DLL moi hon ma nguon, du lieu canh DLL y nhu repo, roi chay ca bo thu_cad_tinh tren CHINH DLL cua goi.
# Chay sau build.bat o cay chinh, AutoCAD dang mo van duoc: powershell -NoProfile -ExecutionPolicy Bypass -File thu_goi.ps1 -Goc <goc repo>   (ASCII only)
param([Parameter(Mandatory = $true)][string]$Goc)
$ErrorActionPreference = 'Stop'
$ACAD = if ($env:ACAD_DIR) { $env:ACAD_DIR } else { 'C:\Program Files\Autodesk\AutoCAD 2021' }
$C = "$Goc\07_CAD\TKPCCC.bundle\Contents"; $G19 = "$Goc\07_CAD\19_TINH_TOAN_PCCC"; $loi = 0
foreach ($x in @('TKPCCC.Cad.dll', 'cad'), @('TKPCCC.UI.dll', 'ui')) {
  $luc = (Get-Item "$C\$($x[0])").LastWriteTime
  $cu = @(Get-ChildItem "$Goc\07_CAD\??_*\$($x[1])\*.cs", "$Goc\07_CAD\??_*\??_*\$($x[1])\*.cs" | Where-Object { $_.FullName -notlike '*\20_Tinh_PCCC\*' -and $_.LastWriteTime -gt $luc })
  if ($cu) { "LOI   $($x[0]) ($luc) cu hon ma nguon: $($cu.Name -join ', ')"; $loi++ } else { "DAT   $($x[0]) $luc moi hon moi file ma" }
}
$lech = @(foreach ($d in '01_TRI_THUC_TINH', '03_DU_LIEU_TINH') { foreach ($f in Get-ChildItem "$G19\$d" -File) {
      $b = "$C\tinh_toan\$d\$($f.Name)"
      if (-not (Test-Path $b) -or (Get-FileHash $b).Hash -ne (Get-FileHash $f.FullName).Hash) { $f.Name } } })
if ($lech) { "LOI   du lieu trong goi khac repo: $($lech -join ', ')"; $loi++ } else { 'DAT   tri thuc + bang so trong goi y nhu repo' }
# Thu muc tin cay cho NETLOAD, nhu thu_cad_tinh.ps1 (may ADMIN khong nap duoc DLL tu %TEMP%).
$T = Join-Path $(if ($env:TKPCCC_THU) { $env:TKPCCC_THU } else { 'C:\TKPCCC_THU' }) ('tkpccc_goi_' + [guid]::NewGuid().ToString('N').Substring(0, 8)); New-Item -ItemType Directory -Force $T | Out-Null
Copy-Item "$C\TKPCCC.Cad.dll", "$C\*.json", "$C\*.dwg", "$C\nguon_vat_tu.txt" $T
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:library /platform:x64 /codepage:65001 "/out:$T\ThuCadTinh.dll" `
  "/r:$ACAD\acdbmgd.dll" "/r:$ACAD\accoremgd.dll" "/r:$T\TKPCCC.Cad.dll" "$G19\04_KIEM_THU_TINH\ThuCadTinh.cs"
if ($LASTEXITCODE) { 'LOI   DLL cua goi thieu ham cua ma nguon hien tai'; exit 1 }
$ra = @(& powershell -NoProfile -ExecutionPolicy Bypass -File "$G19\04_KIEM_THU_TINH\thu_cad_tinh.ps1" -Dll $T)
if ($LASTEXITCODE) { $loi++ }
$ra | Where-Object { $_ -match '^LOI|^CO |^TAT CA DAT' }
"DAT   $(@($ra -match '^DAT').Count) ca accoreconsole tren DLL cua goi"
if ($loi) { "GOI CO LOI ($loi)"; exit 1 }
'GOI DAT'
