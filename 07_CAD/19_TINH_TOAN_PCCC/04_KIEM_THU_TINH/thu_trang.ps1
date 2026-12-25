# Thu trang giao dien cua cua so Tinh toan PCCC ngoai AutoCAD: file thuan + trang that (ui) + khung gia trang\KhungGia.cs -> exe -> moi trang mot tien trinh, chay cung luc (trang 10; 13; 16 + cua so; 14; 15; 17; 18; 19; doc duoc chu, thay duoc nut o moi trang), khoang 15 giay.
# Cua so nam tren desktop rieng, khong hien ra man hinh. In "DAT / LOI", cuoi "TAT CA DAT" hoac "CO n LOI" (exit 1).
# Chay: powershell -ExecutionPolicy Bypass -File thu_trang.ps1      (file nay chi dung chu ASCII); dat bien THU_ANH = thu muc thi ghi them anh trang 
param([string]$Phan = '')   # vd -Phan dr: chi mot trang (tl hk aq ta tg dr at dn xem)
$ErrorActionPreference = 'Stop'
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$G19 = Split-Path -Parent $PSScriptRoot
$nguon = @(Get-ChildItem "$G19\??_*\cad\*.cs" | Where-Object { (Get-Content -Raw -Encoding UTF8 $_.FullName) -notmatch 'Autodesk' } | ForEach-Object FullName)
$nguon += @(Get-ChildItem "$G19\??_*\ui\*.cs" | ForEach-Object FullName)
$nguon += "$(Split-Path -Parent $G19)\05_NEN_TANG\cad\CaiDat.cs", "$(Split-Path -Parent $G19)\05_NEN_TANG\ui\GiaoDien.cs"
$nguon += @(Get-ChildItem "$PSScriptRoot\trang\*.cs" | ForEach-Object FullName)
$T = Join-Path $env:TEMP ('tkpccc_tt_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory $T | Out-Null
& "$FW\csc.exe" /nologo /nowarn:1591,0067,0169 /target:exe /platform:x64 /codepage:65001 "/out:$T\ThuTrang.exe" /r:System.Core.dll /r:System.IO.Compression.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll "/r:$FW\System.Web.Extensions.dll" $nguon
if ($LASTEXITCODE) { Write-Host 'CO LOI BIEN DICH'; exit 1 }
$env:TKPCCC_TT_DIR = $G19
[Console]::OutputEncoding = [Text.Encoding]::UTF8
$loi = 0; $cacPhan = @(if ($Phan) { $Phan } else { 'tl', 'hk', 'aq', 'ta', 'tg', 'dr', 'at', 'dn', 'xem' })
$chay = foreach ($p in $cacPhan) {
  $env:TKPCCC_CAI_DAT = "$T\cai_dat_$p.json"   # khong ghi vao cai dat cua nguoi dung
  $x = Start-Process "$T\ThuTrang.exe" -ArgumentList $p -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\$p.txt" -RedirectStandardError "$T\$p.loi.txt"
  $null = $x.Handle # khong giu handle thi ExitCode rong
  $x
}
$chay = @($chay)
foreach ($i in 0..($cacPhan.Count - 1)) {
  $chay[$i].WaitForExit()
  $d = @(Get-Content "$T\$($cacPhan[$i]).txt", "$T\$($cacPhan[$i]).loi.txt" -Encoding UTF8)
  $d | Where-Object { $_ -notmatch '^(TAT CA DAT|CO \d+ LOI)$' } | Write-Host
  if ($chay[$i].ExitCode -ne 0 -or -not ($d -match '^TAT CA DAT$')) { $loi += [math]::Max(1, @($d -match '^LOI').Count) }
}
if ($loi) { Write-Host "CO $loi LOI"; exit 1 }
Write-Host 'TAT CA DAT'
exit 0
