# Thu trang giao dien cua cua so Tinh toan PCCC ngoai AutoCAD: file thuan + trang that (ui) + khung gia trang\KhungGia.cs -> exe -> hai tien trinh cung luc (trang 10; trang 16 + cua so), khoang 15 giay.
# Cua so nam tren desktop rieng, khong hien ra man hinh. In "DAT / LOI", cuoi "TAT CA DAT" hoac "CO n LOI" (exit 1).
# Chay: powershell -ExecutionPolicy Bypass -File thu_trang.ps1      (file nay chi dung chu ASCII); dat bien THU_ANH = thu muc thi ghi them anh trang (aq.png, aq_nho.png)
$ErrorActionPreference = 'Stop'
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$G19 = Split-Path -Parent $PSScriptRoot
$nguon = @(Get-ChildItem "$G19\??_*\cad\*.cs" | Where-Object { (Get-Content -Raw -Encoding UTF8 $_.FullName) -notmatch 'Autodesk' } | ForEach-Object FullName)
$nguon += 'CuaSoTinhToan', 'CuaSoTroGiup', 'KhungXem3D', 'LuoiKetQua', 'LuoiThamSo' | ForEach-Object { "$G19\05_NEN_TANG_TINH\ui\$_.cs" }
$nguon += 'TrangThuyLuc', 'TrangTinhNhanh' | ForEach-Object { "$G19\10_THUY_LUC\ui\$_.cs" }
$nguon += "$G19\16_AC_QUY_BAO_CHAY\ui\TrangAcQuy.cs", "$(Split-Path -Parent $G19)\05_NEN_TANG\cad\CaiDat.cs"
$nguon += @(Get-ChildItem "$PSScriptRoot\trang\*.cs" | ForEach-Object FullName)
$T = Join-Path $env:TEMP ('tkpccc_tt_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory $T | Out-Null
& "$FW\csc.exe" /nologo /nowarn:1591 /target:exe /platform:x64 /codepage:65001 "/out:$T\ThuTrang.exe" /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll "/r:$FW\System.Web.Extensions.dll" $nguon
if ($LASTEXITCODE) { Write-Host 'CO LOI BIEN DICH'; exit 1 }
$env:TKPCCC_TT_DIR = $G19
[Console]::OutputEncoding = [Text.Encoding]::UTF8
$loi = 0
$chay = foreach ($p in 'tl', 'aq') {
  $env:TKPCCC_CAI_DAT = "$T\cai_dat_$p.json"   # khong ghi vao cai dat cua nguoi dung
  $x = Start-Process "$T\ThuTrang.exe" -ArgumentList $p -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\$p.txt" -RedirectStandardError "$T\$p.loi.txt"
  $null = $x.Handle # khong giu handle thi ExitCode rong
  $x
}
foreach ($i in 0, 1) {
  $chay[$i].WaitForExit()
  $d = @(Get-Content "$T\$(('tl', 'aq')[$i]).txt", "$T\$(('tl', 'aq')[$i]).loi.txt" -Encoding UTF8)
  $d | Where-Object { $_ -notmatch '^(TAT CA DAT|CO \d+ LOI)$' } | Write-Host
  if ($chay[$i].ExitCode -ne 0 -or -not ($d -match '^TAT CA DAT$')) { $loi += [math]::Max(1, @($d -match '^LOI').Count) }
}
if ($loi) { Write-Host "CO $loi LOI"; exit 1 }
Write-Host 'TAT CA DAT'
exit 0
