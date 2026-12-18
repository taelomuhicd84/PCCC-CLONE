# Doi bo ho so nghiem thu goc (da lam xong cho 1 cong trinh) thanh bo mau co o {{...}}.
# Chay 1 lan khi doi mau goc:  powershell -ExecutionPolicy Bypass -File tao_mau.ps1 -Goc "<thu muc HSNT goc>"
# Ket qua: 13_HSNT\01_MAU_BIEN_BAN\<cung cay thu muc>\<cung ten>.docx. Quy tac: quy_tac_mau.json.
param(
  [string]$Goc,
  [string]$Ra = (Join-Path $PSScriptRoot '..\01_MAU_BIEN_BAN'),
  [string]$Loc = '',
  [string[]]$Bo = @(),
  [switch]$ChiNap
)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\hsnt_chung.ps1"
$QUYTAC = Get-Content -Raw -Encoding UTF8 (Join-Path $PSScriptRoot 'quy_tac_mau.json') | ConvertFrom-Json
$Ra = [IO.Path]::GetFullPath($Ra)

function Ap-Doan($doc) {
  $ds = Doc-Doan $doc
  # tu duoi len de xoa doan khong lam lech chi so phia tren
  for ($i = $ds.Count - 1; $i -ge 1; $i--) {
    foreach ($qr in $QUYTAC.doan) {
      if (Khop $ds[$i] $qr.bat_dau) {
        $p = $doc.Paragraphs.Item($i)
        if ($null -eq $qr.thanh) {
          # doan cuoi trong o bang khong xoa thang duoc: xoa chu roi xoa dau ket doan phia truoc
          try { $p.Range.Delete() | Out-Null }
          catch { $r = Than-Doan $p; $r.Text = ''; $doc.Range($r.Start - 1, $r.Start).Delete() | Out-Null }
        }
        else { (Than-Doan $p).Text = $qr.thanh }
        break
      }
    }
  }
}

function Ap-Khoi($doc) {
  foreach ($qr in $QUYTAC.khoi) {
    $ds = Doc-Doan $doc
    for ($i = 1; $i -lt $ds.Count; $i++) {
      if (-not (Khop $ds[$i] $qr.bat_dau)) { continue }
      $j = $i
      if ($qr.den_truoc) {
        $k = $i + 1
        while ($k -lt $ds.Count -and -not (Khop $ds[$k] $qr.den_truoc)) { $k++ }
        if ($k -ge $ds.Count) { Write-Warning "khoi '$($qr.bat_dau)': khong thay '$($qr.den_truoc)'"; break }
        $j = $k - 1
      }
      (Than-Doan $doc.Paragraphs.Item($j)).InsertAfter("{{/$($qr.he)}}")
      $doc.Paragraphs.Item($i).Range.InsertBefore("{{#$($qr.he)}}")
      break
    }
  }
}

function Ap-Bang($doc) {
  # bang thiet bi (co cot 'Mo ta thiet bi'): bang thu 1 -> {{BANG_IV}}, thu 2 -> {{BANG_V}}; lap_hsnt dung lai tu Excel khoi luong
  $ds = @()
  for ($i = 1; $i -le $doc.Tables.Count; $i++) {
    if ((Chuan-Hoa $doc.Tables.Item($i).Range.Text) -match ('M' + [char]0xF4 + ' t' + [char]0x1EA3)) { $ds += $i }
  }
  if ($ds.Count -lt 2) { return }
  foreach ($k in 1, 0) {
    $t = $doc.Tables.Item($ds[$k])
    $dau = $t.Range.Start
    $t.Delete()
    $doc.Range($dau, $dau).InsertBefore($(if ($k -eq 0) { "{{BANG_IV}}`r" } else { "{{BANG_V}}`r" }))
  }
}

function Ap-KyTen($doc) {
  if ($doc.Tables.Count -eq 0) { return }
  $t = $doc.Tables.Item($doc.Tables.Count)
  foreach ($c in $t.Range.Cells) {
    $u = (Chuan-Hoa $c.Range.Text).ToUpper()
    $x = $null
    if ($u -match 'CHỦ ĐẦU TƯ|CƠ QUAN/TỔ CHỨC') { $x = 'CDT' }
    elseif ($u -match 'THI CÔNG') { $x = 'TC' }
    elseif ($u -match 'GIÁM SÁT') { $x = 'GS' }
    if (-not $x) { continue }
    # them ten don vi ngay duoi dong tieu de cuoi cung co chu
    $ps = @($c.Range.Paragraphs)
    $cuoi = $null
    foreach ($p in $ps) { if ((Chuan-Hoa $p.Range.Text) -ne '') { $cuoi = $p } }
    (Than-Doan $cuoi).InsertAfter("`r{{$($x)_KY_DON_VI}}")
    # dem dong trong o cuoi o, them cho du 4 dong ky, roi ten nguoi ky in dam
    $ps = @($c.Range.Paragraphs)
    $trong = 0
    for ($k = $ps.Count - 1; $k -ge 0; $k--) { if ((Chuan-Hoa $ps[$k].Range.Text) -eq '') { $trong++ } else { break } }
    $r = Than-Doan $ps[$ps.Count - 1]
    $them = ("`r" * [Math]::Max(0, 4 - $trong)) + "`r{{$($x)_DAI_DIEN}}"
    $dau = $r.End
    $r.InsertAfter($them)
    $doc.Range($dau, $r.End).Font.Bold = 1
  }
}

if ($ChiNap) { return }
if (-not (Test-Path -LiteralPath $Goc)) { throw "Khong thay thu muc goc: $Goc" }
$w = Mo-Word
try {
  $ds = @(Get-ChildItem -LiteralPath $Goc -Recurse -File | Where-Object { $_.Extension -match '^\.docx?$' -and $_.Name -like "*$Loc*" })
  foreach ($fi in $ds) {
    $rel = $fi.FullName.Substring($Goc.TrimEnd('\').Length + 1)
    $thu = Split-Path $rel
    $oM = $thu -like '7.*'
    $dich = Join-Path (Join-Path $Ra $thu) ([IO.Path]::GetFileNameWithoutExtension($fi.Name) + '.docx')
    New-Item -ItemType Directory -Force (Split-Path $dich) | Out-Null
    Write-Host "..  $rel"
    $doc = $w.Documents.Open([string]$fi.FullName, $false, $true, $false)
    try {
      Dung-San $doc
      if ($Bo -notcontains 'doan') { Ap-Doan $doc }
      if (-not $oM) { if ($Bo -notcontains 'khoi') { Ap-Khoi $doc }; if ($Bo -notcontains 'bang') { Ap-Bang $doc } }
      foreach ($qr in $QUYTAC.thay) { Thay-Het $doc $qr[0] $qr[1] }
      foreach ($qr in $QUYTAC.thay_wildcard) { Thay-Het $doc $qr[0] $qr[1] $true }
      if (-not $oM -and $Bo -notcontains 'ky') { Ap-KyTen $doc }
      # [string]: Join-Path tra ve PSObject; dua thang vao COM thi SaveAs2 treo
      $doc.SaveAs2([string]$dich, 16); $doc.Close(0); $doc = $null
      Write-Host "OK  $rel"
    } finally { if ($null -ne $doc) { $doc.Close(0) } }
  }
} finally { $w.Quit() }
Get-ChildItem -LiteralPath $Goc -Directory | ForEach-Object {
  $d = Join-Path $Ra $_.Name
  New-Item -ItemType Directory -Force $d | Out-Null
  if (-not (Get-ChildItem -LiteralPath $d -File)) { New-Item -ItemType File -Force (Join-Path $d '.gitkeep') | Out-Null }
}
