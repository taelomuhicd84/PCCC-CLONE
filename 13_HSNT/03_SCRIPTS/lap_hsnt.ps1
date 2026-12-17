# Lap bo ho so nghiem thu PCCC tu 2 file Excel + bo mau 01_MAU_BIEN_BAN.
# Dung: powershell -ExecutionPolicy Bypass -File lap_hsnt.ps1 -KhoiLuong <KHOI_LUONG.xlsx> -ThongTin <THONG_TIN_CONG_TRINH.xlsx> [-Ra <thu muc>]
# Mac dinh ra 12_KET_QUA\HSNT_<TEN_CT>\ (cay 1. ... 7. y mau). Bien ban / O&M cua he thong cong trinh khong co thi bo.
param(
  [Parameter(Mandatory = $true)][string]$KhoiLuong,
  [Parameter(Mandatory = $true)][string]$ThongTin,
  [string]$Ra = '',
  [string]$Mau = (Join-Path $PSScriptRoot '..\01_MAU_BIEN_BAN')
)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\hsnt_chung.ps1"
$Mau = [IO.Path]::GetFullPath($Mau)
$NFC = [Text.NormalizationForm]::FormC

# ---------- doc Excel ----------
function Doc-Sheet($x, [string]$file, [string]$sheet) {
  $wb = $x.Workbooks.Open([string]$file, 0, $true)
  try {
    $ws = $null
    foreach ($s in $wb.Worksheets) { if ($s.Name -eq $sheet) { $ws = $s } }
    if (-not $ws) { throw "File $file thieu sheet $sheet" }
    $v = $ws.UsedRange.Value2
    $nr = $v.GetLength(0); $nc = $v.GetLength(1)
    $dau = @(); for ($j = 1; $j -le $nc; $j++) { $dau += ([string]$v[1, $j]).Trim().ToUpper() }
    $ds = @()
    for ($i = 2; $i -le $nr; $i++) {
      $h = [ordered]@{}; $rong = $true
      for ($j = 1; $j -le $nc; $j++) {
        $o = $v[$i, $j]
        if ($o -is [string]) { $o = $o.Normalize($NFC).Trim() }
        if ($null -ne $o -and "$o" -ne '') { $rong = $false }
        $h[$dau[$j - 1]] = $o
      }
      if (-not $rong) { $ds += $h }
    }
    return $ds
  } finally { $wb.Close($false) }
}

function Doc-So($o) {
  # so kieu Viet Nam: "1.200" = 1200, "3,5" = 3.5 (nhu docSoVN)
  if ($null -eq $o) { return $null }
  if ($o -is [double]) { return $o }
  $s = ([string]$o).Trim()
  if ($s -eq '') { return $null }
  $s = $s.Replace('.', '').Replace(',', '.')
  $n = 0.0
  if ([double]::TryParse($s, [Globalization.NumberStyles]::Float, [Globalization.CultureInfo]::InvariantCulture, [ref]$n)) { return $n }
  throw "So luong khong doc duoc: '$o'"
}

function Viet-So([double]$n) {
  if ($n -eq [Math]::Floor($n)) { if ($n -lt 10) { return '{0:00}' -f $n }; return ([long]$n).ToString('#,##0', [Globalization.CultureInfo]'vi-VN') }
  return $n.ToString('0.##', [Globalization.CultureInfo]'vi-VN')
}

function Hoa-Dau([string]$s) { if ($s.Length -eq 0) { return $s }; return $s.Substring(0, 1).ToUpper() + $s.Substring(1) }
function Thuong-Dau([string]$s) {
  # "Dau bao chay" -> "dau bao chay", giu nguyen chu viet tat (DN50, ABC)
  if ($s.Length -lt 2 -or [char]::IsUpper($s[1])) { return $s }
  return $s.Substring(0, 1).ToLower() + $s.Substring(1)
}
function Noi-Va($ds) { $ds = @($ds); if ($ds.Count -le 1) { return ($ds -join '') }; return (($ds[0..($ds.Count - 2)]) -join ', ') + ' và ' + $ds[-1] }

# ---------- he thong ----------
$CHUA_CHAY = @('VACH_TUONG', 'SPRINKLER', 'BOM')
function Co-He([string]$bt) {
  foreach ($h in $bt.Split('|')) {
    if ($h -eq 'CHUA_CHAY') { foreach ($c in $CHUA_CHAY) { if ($Co[$c]) { return $true } } }
    elseif ($Co[$h]) { return $true }
  }
  return $false
}
# ten file mau -> he thong can co (rong = luon lap)
$MAP = [ordered]@{
  '^1\.1 ' = 'DEN'; '^1\.2 ' = 'BAO_CHAY'; '^1\.3 ' = 'BINH'; '^1\.4 ' = 'VACH_TUONG'; '^1\.5 ' = 'SPRINKLER'; '^1\.6 ' = 'BOM'
  '^2\.1\.' = 'BAO_CHAY|DEN'; '^2\.2\.' = 'BINH'; '^2\.3\.' = 'CHUA_CHAY'
  'O&M for FA' = 'BAO_CHAY'; 'O&M for FF' = 'CHUA_CHAY'
}
function He-Cua-File([string]$ten) { foreach ($k in $MAP.Keys) { if ($ten -match $k) { return $MAP[$k] } }; return '' }

function Dong-He([string[]]$cac) { return @($KL | Where-Object { $cac -contains $_.HE_THONG }) }

function Gop-Ds([string[]]$cac) {
  # "03 dau bao chay nhiet, 83 dau bao chay khoi" - cong theo ten thiet bi, giu thu tu
  $tong = [ordered]@{}
  foreach ($r in (Dong-He $cac)) {
    if ($null -eq $r.SL) { continue }
    $k = [string]$r.TEN_THIET_BI
    if ($tong.Contains($k)) { $tong[$k] += $r.SL } else { $tong[$k] = $r.SL }
  }
  return (@($tong.Keys | ForEach-Object { (Viet-So $tong[$_]) + ' ' + (Thuong-Dau $_) }) -join ', ')
}

# ---------- Word ----------
function Xoa-Khoi($doc) {
  $bangDoi = @()
  for ($vong = 0; $vong -lt 500; $vong++) {
    $r = $doc.Content
    if (-not $r.Find.Execute('{{#', $true, $false, $false, $false, $false, $true, 0)) { break }
    $m = [regex]::Match([string]$doc.Range($r.Start, [Math]::Min($r.Start + 80, $doc.Content.End)).Text, '^\{\{#([A-Z_|]+)\}\}')
    if (-not $m.Success) { throw 'The khoi hong gan: ' + $doc.Range($r.Start, $r.Start + 40).Text }
    $ten = $m.Groups[1].Value
    $mo = $doc.Range($r.Start, $r.Start + $m.Length)
    $d = $doc.Range($mo.End, $doc.Content.End)
    if (-not $d.Find.Execute("{{/$ten}}", $true, $false, $false, $false, $false, $true, 0)) { throw "Thieu the dong {{/$ten}}" }
    $dong = $doc.Range($d.Start, $d.End)
    if (Co-He $ten) { $dong.Delete() | Out-Null; $mo.Delete() | Out-Null; continue }
    if ($mo.Information(12)) {
      # the trong bang: xoa ca dong
      $t = $mo.Tables.Item(1)
      $h1 = $mo.Cells.Item(1).RowIndex; $h2 = $dong.Cells.Item(1).RowIndex
      for ($h = $h2; $h -ge $h1; $h--) { $t.Rows.Item($h).Delete() }
      $bangDoi += $t
      continue
    }
    $cuoi = $dong.End
    # the dong cua khoi ngoai dinh lien sau (khoi long nhau) - xoa luon, khoi ngoai da xu ly truoc
    while ($true) {
      $sau = [string]$doc.Range($cuoi, [Math]::Min($cuoi + 60, $doc.Content.End)).Text
      $m2 = [regex]::Match($sau, '^\{\{/[A-Z_|]+\}\}')
      if (-not $m2.Success) { break }
      $cuoi += $m2.Length
    }
    if ([string]$doc.Range($cuoi, $cuoi + 1).Text -eq "`r") { $cuoi++ }
    $doc.Range($mo.Start, $cuoi).Delete() | Out-Null
  }
  foreach ($t in $bangDoi) {
    # danh lai STT cot 1
    $n = 0
    for ($h = 1; $h -le $t.Rows.Count; $h++) {
      $c = $t.Cell($h, 1).Range
      if ((Chuan-Hoa $c.Text) -match '^\d+$') { $n++; $c.MoveEnd(1, -1) | Out-Null; $c.Text = [string]$n }
    }
  }
}

function Dat-O($t, $h, $c, [string]$s, [bool]$dam = $false, [int]$canh = 0) {
  $o = $t.Cell($h, $c).Range
  $o.Text = $s
  $o.Font.Bold = [int]$dam
  $o.ParagraphFormat.Alignment = $canh
}

function Dung-Bang($doc, [string]$khoa, [string]$he) {
  $r = $doc.Content
  if (-not $r.Find.Execute("{{$khoa}}", $true, $false, $false, $false, $false, $true, 0)) { return }
  $p = $r.Paragraphs.Item(1)
  $truoc = $p.Previous(1)
  $fName = if ($truoc) { $truoc.Range.Font.Name } else { 'Times New Roman' }
  $fSize = if ($truoc) { $truoc.Range.Font.Size } else { 13 }
  # cong cac dong cung vi tri + ten thiet bi (khoi luong ghi theo zone)
  $gop = [ordered]@{}
  foreach ($d in @(Dong-He @($he) | Where-Object { $null -ne $_.SL })) {
    $k = [string]$d.VI_TRI + '|' + [string]$d.TEN_THIET_BI
    if ($gop.Contains($k)) {
      $gop[$k].SL += $d.SL
      if ($d.GHI_CHU -and ([string]$gop[$k].GHI_CHU) -notlike "*$($d.GHI_CHU)*") { $gop[$k].GHI_CHU = (@($gop[$k].GHI_CHU, $d.GHI_CHU) | Where-Object { $_ }) -join '; ' }
    } else { $gop[$k] = @{ VI_TRI = $d.VI_TRI; TEN_THIET_BI = $d.TEN_THIET_BI; SL = $d.SL; GHI_CHU = $d.GHI_CHU } }
  }
  $dong = @($gop.Values)
  $kqV = $khoa -eq 'BANG_V'
  $dau = if ($kqV) { 2 } else { 1 }
  $nc = if ($kqV) { 7 } else { 5 }
  $o = Than-Doan $p
  $o.Text = ''
  $t = $doc.Tables.Add($o, $dau + [Math]::Max(1, $dong.Count), $nc)
  $t.Borders.Enable = 1
  $t.Range.Font.Name = $fName; $t.Range.Font.Size = $fSize; $t.Range.Font.Bold = 0
  $t.Range.ParagraphFormat.SpaceBefore = 0; $t.Range.ParagraphFormat.SpaceAfter = 0
  $t.Range.ParagraphFormat.LeftIndent = 0; $t.Range.ParagraphFormat.FirstLineIndent = 0
  $t.PreferredWidthType = 2; $t.PreferredWidth = 100
  $rong = if ($kqV) { @(7, 16, 37, 10, 8, 10, 12) } else { @(8, 18, 44, 10, 20) }
  for ($c = 1; $c -le $nc; $c++) { $t.Columns.Item($c).PreferredWidthType = 2; $t.Columns.Item($c).PreferredWidth = $rong[$c - 1] }
  $tieuDe = if ($kqV) { @('STT', 'Vị trí thử nghiệm', 'Mô tả thiết bị', 'Số lượng', 'Đánh giá', '', 'Ghi chú') } else { @('STT', 'Vị trí lắp đặt', 'Mô tả thiết bị', 'Số lượng', 'Ghi chú') }
  for ($c = 1; $c -le $nc; $c++) { Dat-O $t 1 $c $tieuDe[$c - 1] $true 1 }
  if ($kqV) { Dat-O $t 2 5 'Đạt' $true 1; Dat-O $t 2 6 'Không đạt' $true 1 }
  # du lieu, nhom theo vi tri
  $h = $dau; $stt = 0; $nhom = @()
  $viTriTruoc = $null
  foreach ($d in $dong) {
    $h++
    $vt = [string]$d.VI_TRI
    if ($vt -ne $viTriTruoc) { $stt++; $nhom += , @($h, $h, $stt, $vt); $viTriTruoc = $vt } else { $nhom[-1][1] = $h }
    Dat-O $t $h 3 ([string]$d.TEN_THIET_BI)
    Dat-O $t $h 4 (Viet-So $d.SL) $false 1
    if ($kqV) { Dat-O $t $h 5 'x' $false 1; Dat-O $t $h 7 ([string]$d.GHI_CHU) } else { Dat-O $t $h 5 ([string]$d.GHI_CHU) }
  }
  # gop o: nhom vi tri (tu duoi len), roi tieu de
  for ($k = $nhom.Count - 1; $k -ge 0; $k--) {
    $g = $nhom[$k]
    foreach ($c in 2, 1) {
      if ($g[1] -gt $g[0]) { $t.Cell($g[0], $c).Merge($t.Cell($g[1], $c)) }
      $v = if ($c -eq 1) { [string]$g[2] } else { $g[3] }
      Dat-O $t $g[0] $c $v $false 1
      $t.Cell($g[0], $c).VerticalAlignment = 1
    }
  }
  if ($kqV) {
    foreach ($c in 7, 4, 3, 2, 1) { $t.Cell(1, $c).Merge($t.Cell(2, $c)); $t.Cell(1, $c).VerticalAlignment = 1 }
    $t.Cell(1, 5).Merge($t.Cell(1, 6))
    Dat-O $t 1 5 'Đánh giá' $true 1
    foreach ($c in 1, 2, 3, 4) { Dat-O $t 1 $c $tieuDe[$c - 1] $true 1 }
    Dat-O $t 1 6 'Ghi chú' $true 1
  }
}

function Dien-O($doc) {
  $thieu = @()
  foreach ($st in $doc.StoryRanges) {
    $s = $st
    while ($s) {
      $r = $s.Duplicate
      for ($vong = 0; $vong -lt 2000; $vong++) {
        if (-not $r.Find.Execute('\{\{[A-Z0-9_]@\}\}', $false, $false, $true, $false, $false, $true, 0)) { break }
        $k = ([string]$r.Text).Trim('{', '}')
        if ($V.Contains($k)) { $r.Text = ([string]$V[$k]).Replace("`r`n", "`r").Replace("`n", "`r") } else { $thieu += $k }
        $r.Collapse(0)
      }
      $s = $s.NextStoryRange
    }
  }
  return $thieu
}

# ---------- chay ----------
foreach ($f in $KhoiLuong, $ThongTin) { if (-not (Test-Path -LiteralPath $f)) { throw "Khong thay file: $f" } }
$KhoiLuong = (Resolve-Path -LiteralPath $KhoiLuong).Path
$ThongTin = (Resolve-Path -LiteralPath $ThongTin).Path
$x = New-Object -ComObject Excel.Application
$x.Visible = $false; $x.DisplayAlerts = $false
try {
  $CT = Doc-Sheet $x $ThongTin 'CONG_TRINH'
  $DV = Doc-Sheet $x $ThongTin 'DON_VI'
  $KL = Doc-Sheet $x $KhoiLuong 'KHOI_LUONG'
} finally { $x.Quit() }

$V = @{}
foreach ($r in $CT) { if ($r.KHOA) { $V[([string]$r.KHOA).Trim()] = if ($null -eq $r.GIA_TRI) { '' } else { [string]$r.GIA_TRI } } }
foreach ($k in 'TEN_CT', 'DIA_DIEM', 'NGAY_NT') { if (-not $V[$k]) { throw "Sheet CONG_TRINH thieu khoa $k" } }
foreach ($k in 'TINH_TP', 'GIO_BD', 'GIO_KT', 'SO_PC18', 'QUY_MO', 'TU_BAO_CHAY', 'MO_TA_BAO_CHAY', 'MO_TA_TRAM_BOM', 'MO_TA_BE_NUOC', 'MO_TA_CC_TRONG_NHA', 'ONG_CHINH') { if (-not $V.Contains($k)) { $V[$k] = '' } }
$ngay = $null
$nt = ($CT | Where-Object { $_.KHOA -eq 'NGAY_NT' }).GIA_TRI
if ($nt -is [double]) { $ngay = [DateTime]::FromOADate($nt) }
else { $ngay = [DateTime]::ParseExact(([string]$nt).Trim(), [string[]]@('d/M/yyyy', 'dd/MM/yyyy', 'd-M-yyyy'), [Globalization.CultureInfo]::InvariantCulture, 0) }
$V['NGAY'] = $ngay.ToString('dd'); $V['THANG'] = $ngay.ToString('MM'); $V['NAM'] = $ngay.ToString('yyyy')
$g = [regex]::Match($V['GIO_BD'], '^(\d+)\s*h\s*(\d*)$')
$V['GIO_BD_CHU'] = if ($g.Success) { $g.Groups[1].Value + ' giờ ' + $(if ($g.Groups[2].Value) { $g.Groups[2].Value } else { '00' }) + ' phút' } else { $V['GIO_BD'] }
$V['TEN_CT_HOA'] = $V['TEN_CT'].ToUpper(); $V['DIA_DIEM_HOA'] = $V['DIA_DIEM'].ToUpper()

$vai = @{}
foreach ($r in $DV) { if ($r.VAI_TRO) { $vai[([string]$r.VAI_TRO).Trim().ToUpper()] = $r } }
foreach ($k in 'CDT', 'TC', 'GS') { if (-not $vai[$k]) { throw "Sheet DON_VI thieu dong VAI_TRO = $k" } }
if (-not $vai['TK'] -or -not $vai['TK'].TEN_DON_VI) { $vai['TK'] = $vai['TC'] }
foreach ($k in 'CDT', 'TC', 'GS', 'TK') {
  $r = $vai[$k]
  $xung = if ($r.DANH_XUNG) { [string]$r.DANH_XUNG } else { 'Ông' }
  $dd = [string]$r.NGUOI_DAI_DIEN
  $ten = if ($r.TEN_DON_VI) { [string]$r.TEN_DON_VI } else { "$xung $dd" }
  $V["$($k)_TEN"] = $ten; $V["$($k)_TEN_HOA"] = $ten.ToUpper()
  $V["$($k)_XUNG"] = $xung; $V["$($k)_DAI_DIEN"] = $dd
  $V["$($k)_CHUC_VU"] = if ($r.CHUC_VU) { [string]$r.CHUC_VU } elseif ($k -eq 'CDT') { 'Chủ đầu tư' } else { '' }
  $V["$($k)_DIA_CHI"] = [string]$r.DIA_CHI
  $V["$($k)_KY_DON_VI"] = if ($r.TEN_DON_VI) { ([string]$r.TEN_DON_VI).ToUpper() } else { '' }
}

$HE = 'BAO_CHAY', 'DEN', 'BINH', 'VACH_TUONG', 'SPRINKLER', 'BOM'
foreach ($r in $KL) {
  $r.HE_THONG = ([string]$r.HE_THONG).Trim().ToUpper()
  if ($HE -notcontains $r.HE_THONG) { throw "HE_THONG la: '$($r.HE_THONG)' (dung: $($HE -join ', '))" }
  $r.SL = Doc-So $r.SO_LUONG
}
$Co = @{}
foreach ($h in $HE) { $Co[$h] = @($KL | Where-Object { $_.HE_THONG -eq $h -and $_.SL -gt 0 }).Count -gt 0 }

$V['DS_BAO_CHAY'] = Gop-Ds @('BAO_CHAY'); $V['DS_DEN'] = Gop-Ds @('DEN'); $V['DS_BINH'] = Gop-Ds @('BINH'); $V['DS_CHUA_CHAY'] = Gop-Ds $CHUA_CHAY
# cau zone: moi zone 1 dong
$zone = [ordered]@{}
foreach ($r in (Dong-He @('BAO_CHAY'))) {
  $z = ([string]$r.ZONE).Trim(); if ($z -eq '') { continue }
  if (-not $zone.Contains($z)) { $zone[$z] = @{ lap = @(); khac = @() } }
  if ($null -ne $r.SL) { $zone[$z].lap += (Viet-So $r.SL) + ' ' + (Thuong-Dau ([string]$r.TEN_THIET_BI)) } else { $zone[$z].khac += [string]$r.TEN_THIET_BI }
}
$V['DS_ZONE'] = (@($zone.Keys | ForEach-Object {
      $p = @(); if ($zone[$_].lap.Count) { $p += 'Lắp đặt ' + ($zone[$_].lap -join ', ') }; $p += $zone[$_].khac
      "- Zone ${_}: " + ($p -join '; ') + '.'
    }) -join "`n")
$hm = @(); if ($Co.VACH_TUONG) { $hm += 'hệ thống họng nước chữa cháy trong nhà' }; if ($Co.SPRINKLER) { $hm += 'hệ thống chữa cháy tự động sprinkler' }; if ($Co.BOM) { $hm += 'trạm bơm chữa cháy' }
$V['HM_CHUA_CHAY'] = Noi-Va $hm; $V['HM_CHUA_CHAY_C'] = Hoa-Dau $V['HM_CHUA_CHAY']
$hm = @(); if ($Co.BAO_CHAY) { $hm += 'hệ thống báo cháy tự động' }; if ($Co.DEN) { $hm += 'đèn exit, đèn chiếu sáng sự cố' }
$V['HM_BAO_CHAY_DEN_C'] = Hoa-Dau ($hm -join ' và ')
$gp = @(); if ($Co.BAO_CHAY) { $gp += 'Thiết kế hệ thống báo cháy' }; if ($Co.VACH_TUONG -or $Co.SPRINKLER) { $gp += 'Hệ thống chữa cháy bằng nước' }
if ($Co.BINH) { $gp += 'Bình chữa cháy, dụng cụ phá dỡ thô sơ' }; if ($Co.DEN) { $gp += 'Hệ thống đèn chiếu sáng sự cố và chỉ dẫn thoát nạn' }
$gp += 'Hệ thống điện phục vụ phòng cháy và chữa cháy cho toàn công trình'
$V['GIAI_PHAP_HT'] = $gp -join '; '

if (-not $Ra) {
  $an = ($V['TEN_CT'] -replace '[\\/:*?"<>|]', '').Trim()
  $Ra = Join-Path $PSScriptRoot "..\..\12_KET_QUA\HSNT_$an"
}
$Ra = [IO.Path]::GetFullPath($Ra)
Write-Host "He thong co: $(@($HE | Where-Object { $Co[$_] }) -join ', ')"
Write-Host "Ra: $Ra"

$bao = @()
$w = Mo-Word
try {
  foreach ($thu in @(Get-ChildItem -LiteralPath $Mau -Directory | Sort-Object Name)) {
    New-Item -ItemType Directory -Force ([string](Join-Path $Ra $thu.Name)) | Out-Null
    foreach ($fi in @(Get-ChildItem -LiteralPath $thu.FullName -File -Filter *.docx)) {
      $he = He-Cua-File $fi.Name
      if ($he -and -not (Co-He $he)) { Write-Host "bo  $($thu.Name)\$($fi.Name) (khong co $he)"; continue }
      $dich = [string](Join-Path (Join-Path $Ra $thu.Name) $fi.Name)
      $doc = $w.Documents.Open([string]$fi.FullName, $false, $true, $false)
      try {
        Xoa-Khoi $doc
        if ($fi.Name -match '^1\.\d ') { Dung-Bang $doc 'BANG_V' $he; Dung-Bang $doc 'BANG_IV' $he }
        $thieu = Dien-O $doc
        $doc.SaveAs2($dich, 16)
        if ($thieu) { $bao += "$($thu.Name)\$($fi.Name): thieu o $((@($thieu) | Sort-Object -Unique) -join ', ')" }
        Write-Host "OK  $($thu.Name)\$($fi.Name)"
      } finally { $doc.Close(0) }
    }
  }
} finally { $w.Quit() }
if ($bao) { Write-Warning ("Con o chua dien:`n" + ($bao -join "`n")) } else { Write-Host 'Khong con o {{...}} chua dien.' }
