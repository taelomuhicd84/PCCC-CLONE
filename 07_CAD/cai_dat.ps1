# cai_dat.bat goi file nay khi du an nam tren Google Drive: chep mot goi plugin sang cho AutoCAD tu nap, thay cho lien ket. File chi dung chu ASCII.
# Ghi lai NOI DUNG tung file nen ban chep khong mang dau "tai tu Internet" (Zone.Identifier) cua .dll tren Google Drive.
#   cai_dat.ps1 <goi trong du an> <cho AutoCAD tu nap> [/lai | /go]     /lai: chi chep lai ban lay tu chinh du an nay; /go: cat ban do di
param([string]$Goc, [string]$Dich, [string]$Viec)
$ErrorActionPreference = 'Stop'
$nguon = foreach ($g in $Goc, $Dich) { if (Test-Path -LiteralPath "$g\Contents\nguon_vat_tu.txt") { [IO.File]::ReadAllText("$g\Contents\nguon_vat_tu.txt").Trim() } else { "khong ro ($g)" } }
# Build trong cay thu khac khong duoc de len ban nguoi dung dang dung. Noi cu khong con (doi ten, doi cho du an) thi ban chep theo ve day, nhu lien ket.
if ($Viec -and (Test-Path -LiteralPath $Dich) -and $nguon[0] -ne $nguon[1] -and ($nguon[1] -like 'khong ro*' -or (Test-Path -LiteralPath $nguon[1]))) { "[TKPCCC] `"$Dich`" la thu muc that, khong phai ban chep lay tu day: giu nguyen."; exit 0 }
$luc = Get-Date -Format yyMMdd_HHmmss

if ($Viec -eq '/go') {
  try {
    if (Test-Path -LiteralPath "$Dich\Contents\phim_tat.txt") { [IO.File]::WriteAllBytes("$Goc\Contents\phim_tat.txt", [IO.File]::ReadAllBytes("$Dich\Contents\phim_tat.txt")) }
    [IO.Directory]::Move($Dich, "$Dich.da_go_$luc")   # AutoCAD chi nap *.bundle; dang mo thi dung o day, ban chep con nguyen
    "[TKPCCC] Da go. Ban chep cat o `"$Dich.da_go_$luc`", khong can nua thi xoa tay."; exit 0
  } catch { "[TKPCCC] Khong go duoc `"$Dich`": $($_.Exception.Message)"; exit 1 }
}

if (Test-Path -LiteralPath $Dich) { Get-ChildItem -LiteralPath $Dich -Recurse -File | Where-Object { $_.Name -match '\.(cu\d+|moi)$' } | Remove-Item -Force -ErrorAction SilentlyContinue }
$n = 0; $loi = 0
# nguon_vat_tu.txt truoc het: dut giua chung thi lan sau van nhan ra ban chep cua minh ma chep not.
foreach ($f in Get-ChildItem -LiteralPath $Goc -Recurse -File | Sort-Object { $_.Name -ne 'nguon_vat_tu.txt' }) {
  $ten = $f.FullName.Substring($Goc.Length); $d = $Dich + $ten; $cu = "$d.cu$(Get-Random)"
  if ($ten -match '\.cu\d+$|\.log$|\\anh_block\\') { continue }   # ban cu cua build, nhat ky, anh xem truoc (plugin tu ve canh DLL, anh trong du an cu hon)
  $co = Test-Path -LiteralPath $d
  if ($co -and $f.Name -eq 'phim_tat.txt') { continue }   # phim tat nguoi dung dat trong AutoCAD
  try {
    $b = [IO.File]::ReadAllBytes($f.FullName)
    if (-not ($co -and [Linq.Enumerable]::SequenceEqual([byte[]]$b, [byte[]][IO.File]::ReadAllBytes($d)))) {
      # Co Archive: tat sau moi lan chep, Windows bat lai khi file bi ghi. Con bat = plugin da ghi vao day (mo AutoCAD luc Google Drive chua chay): cat rieng, khong xoa.
      if ($co -and $f.Extension -ne '.dll' -and ([IO.File]::GetAttributes($d) -band [IO.FileAttributes]::Archive)) { $cu = "$d.sua_$luc"; "[TKPCCC] $ten da sua trong AutoCAD: ban sua cat o $cu" }
      [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($d))
      [IO.File]::WriteAllBytes("$d.moi", $b)
      # AutoCAD dang mo giu DLL cu: khong ghi de duoc nhung doi ten duoc (nhu build.bat); mo lai AutoCAD thi nap ban moi.
      if ($co) { [IO.File]::Move($d, $cu) }
      [IO.File]::Move("$d.moi", $d); $n++
    }
    [IO.File]::SetAttributes($d, 'Normal')
  } catch {
    if ((Test-Path -LiteralPath $cu) -and -not (Test-Path -LiteralPath $d)) { [IO.File]::Move($cu, $d) }
    "[TKPCCC] Khong chep duoc $($ten): $($_.Exception.Message)"; $loi = 1
  }
}
"[TKPCCC] Ban chep `"$Dich`": $n file moi."
exit $loi
