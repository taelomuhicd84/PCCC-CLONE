# Thu phep tinh thuan cua 19_TINH_TOAN_PCCC ngoai AutoCAD: gom file thuan (khong chua chu Autodesk) + file thu -> csc exe -> chay.
# Chay: powershell -ExecutionPolicy Bypass -File thu_tinh_toan.ps1 [-PhepTinh 10] [-Chi SoVn,SoTinh] [-Thu Thu10_LoiTs]
#   -PhepTinh NN : file thuan cua 05_NEN_TANG_TINH\cad + NN_*\cad; thu: ThuChung + Thu05_* + ThuNN_*. Bo trong = moi hang muc.
#   -Chi a,b     : chi cac file thuan ten do (co/khong .cs) - tranh vap file dang viet do cua viec khac.
#   -Thu a,b     : chi cac file thu ten do (+ ThuChung, LUON kem Thu<NN>_CaMau.cs neu co).
# Exe o %TEMP%\tkpccc_tt_<guid>\ (khong nam duoi worktree, hai agent chay song song khong de nhau). Dat TKPCCC_TT_DIR = thu muc 19_.
# File nay chi dung chu ASCII (PowerShell 5.1).
param([string]$PhepTinh = '', [string[]]$Chi = @(), [string[]]$Thu = @())
$ErrorActionPreference = 'Stop'
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$G19 = Split-Path -Parent $PSScriptRoot
$KT = $PSScriptRoot

function Tach([string[]]$a) { @($a | ForEach-Object { $_ -split ',' } | ForEach-Object { $_.Trim() } | Where-Object { $_ } | ForEach-Object { [IO.Path]::GetFileNameWithoutExtension($_) }) }
$tenChi = Tach $Chi
$tenThu = Tach $Thu

# Thu muc cad cua cac hang muc
$thuMucCad = @("$G19\05_NEN_TANG_TINH\cad")
if ($PhepTinh -and $PhepTinh -ne '05') {
  $thuMucCad += @(Get-ChildItem -Directory "$G19\$($PhepTinh)_*" -ErrorAction SilentlyContinue | ForEach-Object { Join-Path $_.FullName 'cad' })
  if ($PhepTinh -eq '14') { $thuMucCad += "$G19\13_HUT_KHOI_BU_KHI\cad" }   # 14 goi CotApHk, BangCoHk, PhienHutKhoi cua 13
  if ($PhepTinh -eq '15') { $thuMucCad += @(Get-ChildItem -Directory "$G19\13_*" | ForEach-Object { Join-Path $_.FullName 'cad' }) } # 15 goi LuuLuongHk cua 13
} elseif (-not $PhepTinh) {
  $thuMucCad += @(Get-ChildItem -Directory "$G19\??_*" | Where-Object { $_.Name -match '^\d\d_' -and $_.Name -notmatch '^0[0-5]_' } | ForEach-Object { Join-Path $_.FullName 'cad' })
}
$nguon = @()
$loai = @()
foreach ($d in $thuMucCad) {
  if (-not (Test-Path $d)) { continue }
  foreach ($f in Get-ChildItem "$d\*.cs") {
    if ($tenChi.Count -and ($tenChi -notcontains $f.BaseName)) { continue }
    if ((Get-Content -Raw -Encoding UTF8 $f.FullName) -match 'Autodesk') { $loai += $f.Name; continue }
    $nguon += $f.FullName
  }
}
if ($tenChi.Count) {
  $co = @($nguon | ForEach-Object { [IO.Path]::GetFileNameWithoutExtension($_) })
  foreach ($t in $tenChi) { if (($co -notcontains $t) -and ($loai -notcontains "$t.cs")) { Write-Host "CANH BAO: khong thay file thuan $t.cs" } }
}
if ($loai.Count) { Write-Host ("Bo (chua chu Autodesk): " + ($loai -join ', ')) }

# File thu
$thu = @("$KT\ThuChung.cs")
if ($tenThu.Count) {
  foreach ($t in $tenThu) {
    $f = "$KT\$t.cs"
    if (Test-Path $f) { $thu += $f } else { Write-Host "CANH BAO: khong thay file thu $t.cs" }
  }
  $nn = @($tenThu | ForEach-Object { if ($_ -match '^Thu(\d\d)_') { $Matches[1] } } | Select-Object -Unique)
  if ($PhepTinh) { $nn += $PhepTinh }
  foreach ($n in ($nn | Select-Object -Unique)) { $f = "$KT\Thu$($n)_CaMau.cs"; if ((Test-Path $f) -and ($thu -notcontains $f)) { $thu += $f } }
} else {
  $thu += @(Get-ChildItem "$KT\Thu05_*.cs" -ErrorAction SilentlyContinue | ForEach-Object FullName)
  if ($PhepTinh -and $PhepTinh -ne '05') { $thu += @(Get-ChildItem "$KT\Thu$($PhepTinh)_*.cs" -ErrorAction SilentlyContinue | ForEach-Object FullName) }
  elseif (-not $PhepTinh) { $thu += @(Get-ChildItem "$KT\Thu[1-9]?_*.cs" -ErrorAction SilentlyContinue | ForEach-Object FullName) }
}
$thu = @($thu | Select-Object -Unique)
if ($thu -contains "$KT\Thu14_Quet.cs") { $nguon += "$G19\14_TANG_AP_BU_KHI\cad\QuetTa.cs" }   # Thu14_Quet.cs co kieu Autodesk gia, chay duoc phan quet ngoai AutoCAD
Write-Host ("Nguon: " + (($nguon | ForEach-Object { Split-Path -Leaf $_ }) -join ', '))
Write-Host ("Thu: " + (($thu | ForEach-Object { Split-Path -Leaf $_ }) -join ', '))

$T = Join-Path $env:TEMP ('tkpccc_tt_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory $T | Out-Null
$exe = "$T\ThuTinhToan.exe"
& "$FW\csc.exe" /nologo /target:exe /platform:x64 /codepage:65001 /out:"$exe" `
  /r:System.Core.dll /r:System.IO.Compression.dll /r:System.Drawing.dll "/r:$FW\System.Web.Extensions.dll" $nguon $thu
if ($LASTEXITCODE) { Write-Host "CO LOI BIEN DICH"; exit 1 }

$env:TKPCCC_TT_DIR = $G19
[Console]::OutputEncoding = [Text.Encoding]::UTF8
Push-Location $T
try { & $exe; $kq = $LASTEXITCODE } finally { Pop-Location }
Write-Host "exe: $exe"
exit $kq
