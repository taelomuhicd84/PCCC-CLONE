# Thu trang giao dien cua cua so Tinh toan PCCC ngoai AutoCAD: file thuan + trang that (ui) + khung gia trang\KhungGia.cs -> exe -> chay (khoang 20 giay).
# Cua so nam tren desktop rieng, khong hien ra man hinh. In "DAT / LOI", cuoi "TAT CA DAT" hoac "CO n LOI" (exit 1).
# Chay: powershell -ExecutionPolicy Bypass -File thu_trang.ps1      (file nay chi dung chu ASCII)
$ErrorActionPreference = 'Stop'
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$G19 = Split-Path -Parent $PSScriptRoot
$nguon = @(Get-ChildItem "$G19\??_*\cad\*.cs" | Where-Object { (Get-Content -Raw -Encoding UTF8 $_.FullName) -notmatch 'Autodesk' } | ForEach-Object FullName)
$nguon += 'CuaSoTroGiup', 'KhungXem3D', 'LuoiKetQua', 'LuoiThamSo' | ForEach-Object { "$G19\05_NEN_TANG_TINH\ui\$_.cs" }
$nguon += 'TrangThuyLuc', 'TrangTinhNhanh' | ForEach-Object { "$G19\10_THUY_LUC\ui\$_.cs" }
$nguon += "$G19\16_AC_QUY_BAO_CHAY\ui\TrangAcQuy.cs", "$(Split-Path -Parent $G19)\05_NEN_TANG\cad\CaiDat.cs"
$nguon += @(Get-ChildItem "$PSScriptRoot\trang\*.cs" | ForEach-Object FullName)
$T = Join-Path $env:TEMP ('tkpccc_tt_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory $T | Out-Null
& "$FW\csc.exe" /nologo /nowarn:1591 /target:exe /platform:x64 /codepage:65001 "/out:$T\ThuTrang.exe" /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll "/r:$FW\System.Web.Extensions.dll" $nguon
if ($LASTEXITCODE) { Write-Host 'CO LOI BIEN DICH'; exit 1 }
$env:TKPCCC_TT_DIR = $G19
$env:TKPCCC_CAI_DAT = "$T\cai_dat.json"   # khong ghi vao cai dat cua nguoi dung
[Console]::OutputEncoding = [Text.Encoding]::UTF8
Push-Location $T
try { & "$T\ThuTrang.exe"; $kq = $LASTEXITCODE } finally { Pop-Location }
exit $kq
