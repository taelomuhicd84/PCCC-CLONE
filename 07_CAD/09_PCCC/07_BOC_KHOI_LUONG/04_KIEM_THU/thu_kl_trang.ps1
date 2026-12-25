# Thu cua so Boc khoi luong ngoai AutoCAD: file ui that + khung gia trang\KhungGiaKl.cs -> exe, chay tren desktop an. In "DAT / LOI", cuoi "TAT CA DAT" hoac "CO n LOI" (exit 1). File nay chi dung chu ASCII.
#   /c/TKPCCC_THU/canh/Cong.exe -- powershell -NoProfile -ExecutionPolicy Bypass -File <...>/07_BOC_KHOI_LUONG/04_KIEM_THU/thu_kl_trang.ps1 [-Anh <thu muc ghi PNG tung the>]
param([string]$Anh = '')
$ErrorActionPreference = 'Stop'; [Console]::OutputEncoding = [Text.Encoding]::UTF8
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$Goc = (Resolve-Path "$PSScriptRoot\..\..\..\..").Path; $CAD = "$Goc\07_CAD"; $H = "$CAD\09_PCCC\07_BOC_KHOI_LUONG"
$cs = @(Get-ChildItem "$CAD\19_TINH_TOAN_PCCC\05_NEN_TANG_TINH\cad\*.cs" | Where-Object { (Get-Content -Raw -Encoding UTF8 $_.FullName) -notmatch 'Autodesk' } | ForEach-Object FullName)
$cs += "$CAD\19_TINH_TOAN_PCCC\05_NEN_TANG_TINH\ui\CuaSoTinhToan.cs", "$CAD\05_NEN_TANG\ui\GiaoDien.cs", "$CAD\05_NEN_TANG\cad\CaiDat.cs", "$CAD\05_NEN_TANG\chung\HangDoi.cs", "$CAD\15_THU_VIEN_BLOCK\01_PCCC\ui\BangChonVatTu.cs", "$H\cad\KlKieu.cs", "$H\cad\KlDuLieu.cs", "$H\cad\KlTinh.cs", "$H\cad\KlXlsx.cs"
$cs += @(Get-ChildItem "$H\ui\*.cs", "$PSScriptRoot\trang\*.cs" | ForEach-Object FullName)
$T = Join-Path $env:TEMP ('tkpccc_kltr_' + [guid]::NewGuid().ToString('N').Substring(0, 8)); New-Item -ItemType Directory $T | Out-Null
& "$FW\csc.exe" /nologo /nowarn:1591,0067,0169 /target:exe /platform:x64 /codepage:65001 "/out:$T\ThuKlTrang.exe" /r:System.Core.dll /r:System.IO.Compression.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll "/r:$FW\System.Web.Extensions.dll" $cs
if ($LASTEXITCODE) { 'CO LOI BIEN DICH'; exit 1 }
if ($Anh) { New-Item -ItemType Directory -Force $Anh | Out-Null; $env:THU_ANH = (Resolve-Path $Anh).Path }
$env:TKPCCC_KL_GOC = $Goc; $env:TKPCCC_CAI_DAT = "$T\cai_dat.json"   # khong ghi vao cai dat cua nguoi dung
& "$T\ThuKlTrang.exe"; $ma = $LASTEXITCODE
Remove-Item -Recurse $T
exit $ma
