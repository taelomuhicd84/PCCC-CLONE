# Doc thong tin cong trinh tu PDF ban ve hoan cong (bia + khung ten) ra Excel thong tin (sheet CONG_TRINH, DON_VI) cho lap_hsnt.ps1.
# Dung: powershell -ExecutionPolicy Bypass -File doc_ban_ve.ps1 -BanVe <BVHC.pdf> -Ra <THONG_TIN.xlsx>
# Can pdftotext (Git for Windows co san: C:\Program Files\Git\ucrt64\bin hoac mingw64\bin). PDF scan (khong co chu) thi khong doc duoc.
param(
  [Parameter(Mandatory = $true)][string]$BanVe,
  [Parameter(Mandatory = $true)][string]$Ra
)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\hsnt_chung.ps1"

function Tim-PdfToText {
  $g = Get-Command pdftotext -ErrorAction SilentlyContinue
  if ($g) { return $g.Source }
  foreach ($p in 'C:\Program Files\Git\ucrt64\bin\pdftotext.exe', 'C:\Program Files\Git\mingw64\bin\pdftotext.exe') { if (Test-Path $p) { return $p } }
  throw 'Khong thay pdftotext (cai Git for Windows).'
}

function Doc-ChuPdf([string]$pdf) {
  # chep sang duong dan ASCII: pdftotext khong mo duoc duong dan co dau
  $tam = Join-Path $env:TEMP ('hsnt_bv_' + [guid]::NewGuid().ToString('N'))
  Copy-Item -LiteralPath $pdf "$tam.pdf"
  try {
    & (Tim-PdfToText) -raw -enc UTF-8 "$tam.pdf" "$tam.txt"
    if (-not (Test-Path "$tam.txt")) { throw "pdftotext khong doc duoc $pdf" }
    return [IO.File]::ReadAllText("$tam.txt", [Text.Encoding]::UTF8).Normalize([Text.NormalizationForm]::FormC).Replace("`r", '').Replace("`f", "`n")
  } finally { Remove-Item "$tam.pdf", "$tam.txt" -ErrorAction SilentlyContinue }
}

function Lay([string]$t, [string]$mau) { $m = [regex]::Match($t, $mau, 'Multiline'); if ($m.Success) { return $m.Groups[1].Value.Trim() }; return '' }

function Doc-BanVe([string]$pdf) {
  $T = Doc-ChuPdf $pdf
  if ($T.Trim().Length -lt 50) { throw "PDF khong co lop chu (ban scan?): $pdf" }
  $dong = @($T -split "\r?\n" | ForEach-Object { $_.Trim() })
  $kq = [ordered]@{}
  $kq.TEN_CT = Chu-Thuong (Lay $T '^CÔNG TRÌNH:[ \t]*(\S.*)$')
  $kq.DIA_DIEM = Chu-DiaChi (Lay $T '^ĐỊA ĐIỂM:[ \t]*(\S.*)$')
  $kq.TINH_TP = if ($kq.DIA_DIEM -match ',\s*([^,]+)$') { $Matches[1].Trim() } else { '' }

  # don vi: dong "VAI TRO: TEN" o bia; khong co thi lay khoi chu IN HOA ngay duoi tieu de vai tro (khung ten)
  $VAI = [ordered]@{
    CDT = '^CHỦ ĐẦU TƯ'
    TC  = '^ĐƠN VỊ THI CÔNG'
    GS  = '^ĐƠN VỊ (TƯ VẤN )?GIÁM SÁT'
    TK  = '^ĐƠN VỊ (TƯ VẤN )?THIẾT KẾ'
  }
  $dv = @{}
  foreach ($k in $VAI.Keys) {
    $dv[$k] = @{ TEN = ''; DIA_CHI = ''; DAI_DIEN = ''; CHUC_VU = '' }
    $m = [regex]::Match($T, $VAI[$k] + '[^:\r\n]*?(?:PCCC)?(?::[ \t]*|[ \t]+)(?<ten>CÔNG TY[^\r\n]+)$', 'Multiline')
    if ($m.Success) { $dv[$k].TEN = Chu-Ten $m.Groups['ten'].Value }
  }
  # khung ten: tieu de vai tro -> ten don vi (dong IN HOA) -> Dia chi -> chuc danh -> ho ten
  $cur = ''; $gom = @()
  for ($i = 0; $i -lt $dong.Count; $i++) {
    $l = $dong[$i]
    $vd = ''; foreach ($k in $VAI.Keys) { if ($l -match ($VAI[$k] + '( PCCC)?:?$')) { $vd = $k } }
    if ($vd) { $cur = $vd; $gom = @(); continue }
    if (-not $cur) { continue }
    if ($l.Length -gt 1 -and $l -ceq $l.ToUpper() -and $l -notmatch ':' -and $l -notmatch '^(GIÁM ĐỐC|PHÓ GIÁM ĐỐC|CHỦ TRÌ|CHỦ NHIỆM|KỸ THUẬT|TÊN|KÍ HIỆU|KÝ HIỆU|HẠNG MỤC|NGÀY|MỤC ĐÍCH|ĐỊA CHỈ)' -and $gom.Count -lt 4 -and -not $dv[$cur].DAI_DIEN) {
      if ($gom.Count -gt 0 -or $l -match '^CÔNG TY') { $gom += $l; $dv[$cur].TEN_KT = Chu-Ten ($gom -join ' ') }
      continue
    }
    if ($l -cmatch '^Địa chỉ:\s*(.+)$' -and -not $dv[$cur].DIA_CHI) { $dv[$cur].DIA_CHI = $Matches[1].Trim(); continue }
    $cv = [regex]::Match($l, '^(GIÁM ĐỐC|PHÓ GIÁM ĐỐC|CHỦ TRÌ|CHỦ NHIỆM|KỸ THUẬT)\s*:?\s*(.*)$')
    if ($cv.Success -and -not $dv[$cur].DAI_DIEN) {
      $ten = $cv.Groups[2].Value.Trim(); if (-not $ten -and $i + 1 -lt $dong.Count) { $ten = $dong[$i + 1] }
      if ($ten -ceq $ten.ToUpper() -and $ten -notmatch '[\d:]' -and $ten.Split(' ').Count -ge 2) { $dv[$cur].DAI_DIEN = Chu-Ten $ten; $dv[$cur].CHUC_VU = Chu-Thuong $cv.Groups[1].Value }
    }
  }
  foreach ($k in $VAI.Keys) { if (-not $dv[$k].TEN -and $dv[$k].TEN_KT) { $dv[$k].TEN = $dv[$k].TEN_KT } }
  if (-not $dv.CDT.DIA_CHI) { $dv.CDT.DIA_CHI = $kq.DIA_DIEM }

  # quy mo: bang tinh binh "Khu vuc | Muc nguy co | Phan bo | Dien tich san | SL"
  $khu = @()
  foreach ($m in [regex]::Matches($T, '(?m)^(.+?) (?:Thấp|Trung bình|Cao) \S+ ([\d.,]+)\s*m2 \d+ bình')) {
    $ten = Chu-Thuong $m.Groups[1].Value
    if (@($khu | Where-Object { $_[0] -eq $ten }).Count -eq 0) { $khu += , @($ten, $m.Groups[2].Value) }
  }
  $kq.QUY_MO = ''
  if ($khu.Count) {
    $ds = @(); for ($i = 0; $i -lt $khu.Count; $i++) {
      $s = ([double]::Parse($khu[$i][1].Replace(',', '.'), [Globalization.CultureInfo]::InvariantCulture)).ToString('#,##0.##', [Globalization.CultureInfo]'vi-VN')
      $ds += "- $($khu[$i][0]): diện tích sàn khoảng $s m2" + $(if ($i -eq $khu.Count - 1) { '.' } else { ';' })
    }
    $kq.QUY_MO = "Công trình $($kq.TEN_CT) gồm các khối nhà sau:`n" + ($ds -join "`n")
  }
  $v = Lay $T 'BỂ NƯỚC CHỮA CHÁY:?\s*([\d.,]+)\s*m'
  $kq.MO_TA_BE_NUOC = if ($v) { "khối tích chứa nước chữa cháy $v m3 dùng để cấp nước cho hệ thống chữa cháy." } else { '' }
  $dn = @([regex]::Matches($T, 'STK DN(\d+)') | ForEach-Object { [int]$_.Groups[1].Value } | Sort-Object -Descending)
  $kq.ONG_CHINH = if ($dn.Count) { "ống STK DN$($dn[0])" } else { '' }
  return @{ CT = $kq; DV = $dv }
}

$bv = Doc-BanVe ([IO.Path]::GetFullPath($BanVe))
$ct = $bv.CT
$GHI = @{ TEN_CT = 'bìa bản vẽ'; DIA_DIEM = 'bìa bản vẽ'; TINH_TP = 'cuối địa điểm'; QUY_MO = 'bảng tính bình (diện tích sàn) - nên bổ sung số tầng, chiều cao'
  MO_TA_BE_NUOC = 'sơ đồ trạm bơm'; ONG_CHINH = 'ống STK lớn nhất trên bản vẽ'; NGAY_NT = 'CẦN ĐIỀN (dd/mm/yyyy), trống = để chấm ....' }
$hang = @(, @('KHOA', 'GIA_TRI', 'GHI_CHU'))
foreach ($k in 'TEN_CT', 'DIA_DIEM', 'TINH_TP') { $hang += , @($k, $ct[$k], $GHI[$k]) }
$hang += , @('NGAY_NT', '', $GHI.NGAY_NT)
$hang += , @('GIO_BD', '8h00', 'mặc định'); $hang += , @('GIO_KT', '11h30', 'mặc định'); $hang += , @('SO_PC18', '01/NT', 'mặc định')
foreach ($k in 'QUY_MO', 'MO_TA_BE_NUOC', 'ONG_CHINH') { $hang += , @($k, $ct[$k], $GHI[$k]) }
foreach ($k in 'TU_BAO_CHAY', 'MO_TA_BAO_CHAY', 'MO_TA_TRAM_BOM', 'MO_TA_CC_TRONG_NHA') { $hang += , @($k, '', 'trống = tự lập từ bảng thống kê thiết bị') }
$donVi = @(, @('VAI_TRO', 'TEN_DON_VI', 'DIA_CHI', 'DANH_XUNG', 'NGUOI_DAI_DIEN', 'CHUC_VU'))
foreach ($k in 'CDT', 'TC', 'GS', 'TK') { $d = $bv.DV[$k]; $donVi += , @($k, $d.TEN, $d.DIA_CHI, 'Ông', $d.DAI_DIEN, $d.CHUC_VU) }

$Ra = [IO.Path]::GetFullPath($Ra)
New-Item -ItemType Directory -Force ([IO.Path]::GetDirectoryName($Ra)) | Out-Null
$x = New-Object -ComObject Excel.Application
$x.Visible = $false; $x.DisplayAlerts = $false
try {
  $wb = $x.Workbooks.Add()
  while ($wb.Worksheets.Count -lt 2) { $wb.Worksheets.Add() | Out-Null }
  Ghi-Sheet $wb.Worksheets.Item(1) $hang 'CONG_TRINH'
  Ghi-Sheet $wb.Worksheets.Item(2) $donVi 'DON_VI'
  $wb.Worksheets.Item(1).Columns.Item(2).ColumnWidth = 90
  $wb.Worksheets.Item(1).Columns.Item(2).WrapText = $true
  if (Test-Path -LiteralPath $Ra) { Remove-Item -LiteralPath $Ra }
  $wb.SaveAs([string]$Ra, 51); $wb.Close($false)
} finally { $x.Quit() }
Write-Host "Thong tin tu ban ve -> $Ra"
foreach ($r in $hang | Select-Object -Skip 1) { if ($r[1]) { Write-Host ("  {0} = {1}" -f $r[0], ([string]$r[1]).Split("`n")[0]) } }
foreach ($r in $donVi | Select-Object -Skip 1) { Write-Host ("  {0}: {1} | {2} | {3} {4}" -f $r[0], $r[1], $r[2], $r[5], $r[4]) }
