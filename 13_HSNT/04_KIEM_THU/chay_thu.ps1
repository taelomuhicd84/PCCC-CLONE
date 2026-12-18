# Kiem thu 13_HSNT: 2 ca (du he thong; bo SPRINKLER + BOM) + ca 3 khi truyen -BanVe <pdf hoan cong>. Can Word + Excel. Ket qua thu o %TEMP%\hsnt_thu.
param([string]$BanVe = '')
$ErrorActionPreference = 'Stop'
$goc = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$tmp = Join-Path $env:TEMP 'hsnt_thu'
Remove-Item -Recurse -Force $tmp -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force $tmp | Out-Null
$kl = Join-Path $goc '02_DU_LIEU_VAO\KHOI_LUONG_MAU.xlsx'
$tt = Join-Path $goc '02_DU_LIEU_VAO\THONG_TIN_CONG_TRINH_MAU.xlsx'
$loi = @()
function Kiem([bool]$dk, [string]$ten) { if ($dk) { Write-Host "  dat  $ten" } else { Write-Host "  LOI  $ten"; $script:loi += $ten } }

function Chay([string]$ra, [string]$klFile) {
  & (Join-Path $goc '03_SCRIPTS\lap_hsnt.ps1') -KhoiLuong $klFile -ThongTin $tt -Ra $ra
  $txt = Join-Path $ra '_txt'
  & (Join-Path $PSScriptRoot 'doc_chu.ps1') -Vao $ra -Ra $txt | Out-Null
  return $txt
}
function Co-File([string]$ra, [string]$mau) { return @(Get-ChildItem -LiteralPath $ra -Recurse -Filter *.docx | Where-Object { $_.Name -like $mau }).Count -gt 0 }
function Chu([string]$txt, [string]$mau) { return [IO.File]::ReadAllText((Get-ChildItem -LiteralPath $txt -Filter "*$mau*" | Select-Object -First 1).FullName, [Text.Encoding]::UTF8) }

Write-Host 'Ca 1: du he thong'
$ra1 = Join-Path $tmp 'ca1'
$txt1 = Chay $ra1 $kl
Kiem (@(Get-ChildItem -LiteralPath $ra1 -Directory | Where-Object { $_.Name -match '^[1-7]\. ' }).Count -eq 7) 'du 7 thu muc 1.-7.'
Kiem (@(Get-ChildItem -LiteralPath $ra1 -Recurse -Filter *.docx).Count -ge 16) 'du bien ban'
$tat = (Get-ChildItem -LiteralPath $txt1 -Filter *.txt | ForEach-Object { [IO.File]::ReadAllText($_.FullName, [Text.Encoding]::UTF8) }) -join "`n"
Kiem (-not $tat.Contains('{{')) 'khong con o {{...}}'
Kiem ($tat.Contains('CÔNG TY TNHH PCCC THI CÔNG MẪU') -and $tat.Contains('Lê Thị C')) 'ten don vi TC, nguoi GS vao bien ban'
$bc = Chu $txt1 '1.2 BB'
Kiem ($bc.Contains('Đầu báo nhiệt') -and $bc.Contains('Nút ấn') -and $bc.Contains('Nhà phụ trợ') -and -not $bc.Contains('Vòi DN50')) 'bang VLDV bao chay lay tu bang thong ke, nhom theo khu'
Kiem ((Chu $txt1 'Báo cáo KQ').Contains('- Nhà xưởng: Lắp đặt 02 đầu báo tia chiếu beam, 12 đầu báo khói')) 'cau theo khu'
Kiem (-not ($tat -match 'Trần Quốc Hải|Huy Hoàng|Kiến Phúc|1886')) 'khong sot du lieu mau goc'

Write-Host 'Ca 2: bo SPRINKLER + BOM'
$kl2 = Join-Path $tmp 'kl2.xlsx'
$x = New-Object -ComObject Excel.Application; $x.Visible = $false; $x.DisplayAlerts = $false
try {
  $wb = $x.Workbooks.Open([string]$kl)
  $ws = $wb.Worksheets.Item(1)
  for ($h = $ws.UsedRange.Rows.Count; $h -ge 2; $h--) { if ([string]$ws.Cells.Item($h, 3).Value2 -match 'SPRINKLER|^BƠM') { $ws.Rows.Item($h).Delete() | Out-Null } }
  $wb.SaveAs([string]$kl2, 51); $wb.Close($false)
} finally { $x.Quit() }
$ra2 = Join-Path $tmp 'ca2'
$txt2 = Chay $ra2 $kl2
Kiem (-not (Co-File $ra2 '1.5*') -and -not (Co-File $ra2 '1.6*')) 'khong co 1.5, 1.6'
Kiem ((Co-File $ra2 '2.3.*') -and (Co-File $ra2 '*O&M for FF*')) 'van co 2.3, O&M FF (con vach tuong)'
$bc2 = Chu $txt2 '2. BB Kiểm tra'
Kiem (-not $bc2.Contains('Trạm bơm')) 'BB kiem tra bo doan tram bom'

if ($BanVe) {
  Write-Host 'Ca 3: thong tin tu ban ve'
  $ra3 = Join-Path $tmp 'ca3'
  & (Join-Path $goc '03_SCRIPTS\lap_hsnt.ps1') -KhoiLuong $kl -BanVe $BanVe -Ra $ra3
  & (Join-Path $PSScriptRoot 'doc_chu.ps1') -Vao $ra3 -Ra (Join-Path $ra3 '_txt') | Out-Null
  $tat3 = (Get-ChildItem -LiteralPath (Join-Path $ra3 '_txt') -Filter *.txt | ForEach-Object { [IO.File]::ReadAllText($_.FullName, [Text.Encoding]::UTF8) }) -join "`n"
  Kiem (Test-Path -LiteralPath (Join-Path $ra3 'THONG_TIN_TU_BAN_VE.xlsx')) 'ghi THONG_TIN_TU_BAN_VE.xlsx'
  Kiem (-not $tat3.Contains('{{') -and -not $tat3.Contains('Công ty TNHH ABC')) 'dien du o tu ban ve'
}

if ($loi) { Write-Host "LOI: $($loi.Count)"; exit 1 } else { Write-Host 'Tat ca dat.' }
