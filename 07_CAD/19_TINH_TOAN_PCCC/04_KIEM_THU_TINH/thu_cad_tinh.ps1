# Thu lenh CAD thuy luc + ac quy + hut khoi (PCCC_TT_*) trong accoreconsole - KE_HOACH_THUY_LUC muc 7.4, ca A-H; AQ = phep tinh 16; HK = phep tinh 13; TG = phep tinh 15; DN = phep tinh 19.
# Buoc: bien_dich_thu.ps1 (DLL thu, %TEMP%) -> csc ThuCadTinh.cs -> cac lan chay accoreconsole (.scr ASCII sinh o C:\TKPCCC_THU) -> doc dong [TKPCCC_TT] + KQ.json.
# Khong cham bundle, khong mo / dong AutoCAD dang chay. In "DAT <ca>" / "LOI <ca> (...)", cuoi "TAT CA DAT" hoac "CO n LOI" (exit 1).
# Chay: powershell -ExecutionPolicy Bypass -File thu_cad_tinh.ps1 [-Chi aq,n]      (file nay chi dung chu ASCII)
# -Chi: chi cac lan chay do; bo trong = tat ca, chia nhom chay cung luc. -Dll: thu muc DLL tien trinh me da dich.
param([string]$Chi = '', [string]$Dll = '')
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [Text.Encoding]::UTF8
$ACAD = if ($env:ACAD_DIR) { $env:ACAD_DIR } else { 'C:\Program Files\Autodesk\AutoCAD 2021' }
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$G19 = Split-Path -Parent $PSScriptRoot
# Thu muc tin cay cho NETLOAD, nhu chay_thu.ps1 (may ADMIN khong nap duoc DLL tu %TEMP%).
$T = Join-Path $(if ($env:TKPCCC_THU) { $env:TKPCCC_THU } else { 'C:\TKPCCC_THU' }) ('tkpccc_tt_cad_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory -Force $T | Out-Null
# accoreconsole sap thi dong bang "AutoCAD Error Report" tren man hinh nguoi dung.
Start-Process powershell -WindowStyle Hidden -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$PSScriptRoot\..\..\04_KIEM_THU\canh_may.ps1`" -Cha $PID -ThuMuc `"$T`" -ChiDongBang"
$script:loi = 0
$LUONG_MAX = 1500
$LUOT = 'a,c0,luu,aq,n,tg,mp,mp2,mpl,ta,at,at2', 'b,c,d,nd,ndb,p,mau,sd', 'k,khac,aqm,dn,hk,dr' # cac lan chay, moi phan tu mot tien trinh
$la = @($Chi -split ',' | Where-Object { $_ -and ($LUOT -join ',').Split(',') -notcontains $_ })
if ($la) { Write-Host "LOI   -Chi khong co lan chay: $($la -join ', ')"; exit 1 }

function Kiem([bool]$ok, [string]$ca, [string]$chi) {
  if ($ok) { Write-Host "DAT   $ca" } else { Write-Host "LOI   $ca ($chi)"; $script:loi++ }
}
function Gan([object]$thuc, [double]$mong, [double]$tol) {
  if ($null -eq $thuc) { return $false }
  return [math]::Abs([double]$thuc - $mong) -le $tol * [math]::Max(1, [math]::Abs($mong))
}

# ---- bien dich ----
if (-not $Dll) {
  $Dll = "$T\dll"
  $kq = & powershell -ExecutionPolicy Bypass -File "$PSScriptRoot\bien_dich_thu.ps1" -Ra $Dll
  $kq | Where-Object { $_ -notmatch 'warning CS' } | Write-Host
  if (-not ($kq -match '^OK ')) { Write-Host "CO LOI BIEN DICH (plugin)"; exit 1 }
  & "$FW\csc.exe" /nologo /target:library /platform:x64 /codepage:65001 /out:"$Dll\ThuCadTinh.dll" `
    "/r:$ACAD\acdbmgd.dll" "/r:$ACAD\accoremgd.dll" "/r:$Dll\TKPCCC.Cad.dll" "$PSScriptRoot\ThuCadTinh.cs"
  if ($LASTEXITCODE) { Write-Host "CO LOI BIEN DICH (ThuCadTinh.cs)"; exit 1 }
}

# ---- tat ca: moi nhom mot tien trinh, may it RAM thi it nhom cung luc ----
if (-not $Chi) {
  $tran = if ($env:TKPCCC_SONG) { [int]$env:TKPCCC_SONG } else { 3 } # may ADMIN dat 1: moi luc chi mot accoreconsole
  $song = [math]::Max(1, [math]::Min($tran, [math]::Floor(((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory / 1024 - 700) / 350)))
  $nhom = @(); $ra = @()
  foreach ($n in $LUOT) {
    while (@($nhom | Where-Object { -not $_.p.HasExited }).Count -ge $song) { Start-Sleep -Milliseconds 200 }
    $f = "$T\nhom_$($nhom.Count).txt"
    $p = Start-Process powershell -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`" -Chi $n -Dll `"$Dll`"" -NoNewWindow -PassThru -RedirectStandardOutput $f -RedirectStandardError "$f.loi"
    $null = $p.Handle # khong giu handle thi ExitCode rong
    $nhom += @{ p = $p; f = $f; n = $n }
  }
  foreach ($x in $nhom) {
    $x.p.WaitForExit()
    $d = @(Get-Content $x.f -Encoding UTF8) + @(Get-Content "$($x.f).loi" -Encoding UTF8)
    $d | Where-Object { $_ -notmatch '^(TAT CA DAT|CO \d+ LOI)$' } | Write-Host
    if ($x.p.ExitCode -ne 0 -or -not ($d -match '^TAT CA DAT$')) { $script:loi += [math]::Max(1, @($d -match '^LOI').Count) }
    $ra += $d
  }
  $can = @(Select-String -Path $PSCommandPath -Pattern "^\s*\`$d\d+ = Chay '").Count
  $co = @($ra -match '^(DAT|LOI) +(F )?\w+ .*(khong ngoai le|chi loi mong doi|accoreconsole)').Count
  Kiem ($co -eq $can) "du $can lan chay accoreconsole" "chay $co"
  if ($script:loi) { Write-Host "CO $($script:loi) LOI"; exit 1 }
  Write-Host "TAT CA DAT"
  exit 0
}
function Can([string]$ten) { return ($Chi -split ',') -contains $ten }

# TimDuLieu: nguon_vat_tu.txt cua DLL thu tro cay goc nen phai dat bien nay (PB cad N2)
$env:TKPCCC_TT_DIR = $G19
# File mau so do (MAU_SO_DO.dwg, .json) tao o thu muc thu, khong dung ban nguoi dung sua o 15_THU_VIEN_BLOCK
$env:TKPCCC_MAU_SD = "$T\mau_goc"

# K_T DN50 khi-nuoc doc tu JSON du lieu (khong viet cung tri so quy chuan)
$js = Get-Content -Raw -Encoding UTF8 "$G19\03_DU_LIEU_TINH\thuy_luc_7336.json" | ConvertFrom-Json
$KT50 = [double](@($js.b2 | Where-Object { $_.loai -eq 'khi_nuoc' -and $_.dn -eq 50 -and $_.mac_dinh })[0].kt)

function Chay([string]$ten, [string[]]$dong, [string]$mongLoi = '') {
  $scr = @('INSUNITS', '4', 'NETLOAD', "`"$Dll\TKPCCC.Cad.dll`"", 'NETLOAD', "`"$Dll\ThuCadTinh.dll`"",
    '_.SAVEAS', '2018', "`"$T\$ten.dwg`"") + $(if ($ten -like 'hk*' -or $ten -eq 'dn') { @('THU_TT_DUNG', 'GCEP') }) + $dong + @('_.QSAVE')
  ($scr -join "`r`n") + "`r`n" | Set-Content -Encoding ascii "$T\$ten.scr"
  $p = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\$ten.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru `
    -RedirectStandardOutput "$T\$ten.out.txt"
  $null = $p.Handle # khong giu handle thi ExitCode rong
  # Het kich ban ma con dau nhac thi accoreconsole keu bip lien tuc, moi tieng them mot luong taskhostw: 23/12 da lam sap may (12 giay an 2,4 GB) => dung som
  $han = (Get-Date).AddMinutes(5); $vi = ''
  while (-not $vi -and -not $p.WaitForExit(500)) {
    $luong = (Get-Process taskhostw -ErrorAction SilentlyContinue | ForEach-Object { $_.Threads.Count } | Measure-Object -Maximum).Maximum
    if ($luong -gt $LUONG_MAX) { $vi = "taskhostw $luong luong, kich ban thieu cau tra loi?" } elseif ((Get-Date) -gt $han) { $vi = 'qua 5 phut' }
  }
  if ($vi) { Stop-Process -Id $p.Id -Force; Write-Host "LOI   $ten (accoreconsole ${vi}: $T\$ten.out.txt)"; $script:loi++; return @() }
  $out = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\$ten.out.txt")) -replace "`0", '' -replace "\r?\n\[TKPCCC_TT\+\] ", ''
  $sai = @($out -split "`r?`n" | Where-Object { $_ -match '\[TKPCCC\] L.i: ' -or $_ -match '\[THU\] LOI' })
  if ($p.ExitCode -lt 0 -or $out -match 'FATAL ERROR') { $sai += "accoreconsole SAP giua chung, ma $($p.ExitCode): $T\$ten.out.txt" }
  if ($mongLoi) {
    $dung = @($sai | Where-Object { $_ -match $mongLoi })
    Kiem ($sai.Count -ge 1 -and $dung.Count -eq $sai.Count) "F $ten chi loi mong doi ($mongLoi)" ($sai -join ' | ')
  } else { Kiem ($sai.Count -eq 0) "F $ten khong ngoai le / loi lenh" ($sai -join ' | ') }
  return @($out -split "`r?`n" | Where-Object { $_ -match '\[(TKPCCC_TT|THU)\] ' } | ForEach-Object { $_.Substring($_.IndexOf('[')) })
}
# dong "[TKPCCC_TT] <viec> ..." (lenh plugin) / "[THU] <viec> ..." (DLL thu); dau phay giu mang 1 phan tu khi tra ve
function Dong([object[]]$ds, [string]$viec) { return ,@($ds | Where-Object { $_ -match "^\[TKPCCC_TT\] $viec " }) }
function DongThu([object[]]$ds, [string]$viec) { return ,@($ds | Where-Object { $_ -match "^\[THU\] $viec " }) }
function Kq([string]$d) { $d.Substring($d.IndexOf('{')) | ConvertFrom-Json }
function Truong([string]$d, [string]$k) { if ($d -match "(?:^| )$k=(\S+)") { $Matches[1] } else { $null } }

$moi1 = @('', '', '0', 'Khong', '', '')      # khung ca ban ve, cao san 0, cao ong 0, them tang, 2 nguon tu chon (con cau vung)
$giu = @('', '', '', '', '', '', '')          # 7 cau Enter = giu
$hai = @('-5000,-10000', '30000,10000', '0,0', '', '0', 'Co', '95000,-10000', '130000,10000', '100000,0', '3,6', '', 'Khong', '', '', '')

# ===== Lan 1: A (cay MAU), E (so do), G (doi vung), F =====
if (Can 'a') {
$d1 = Chay 'a' (@('THU_TT_DUNG', 'A', 'PCCC_TT_THUYLUC') + $moi1 + @('DaGiac', '-1000,-8000', '21000,-8000', '21000,7000', '-1000,7000', '') +
  @('PCCC_TT_SODOKG', '200000,0', 'THU_TT_DUNG', 'KIEMSODO', 'PCCC_TT_SODOKG', '200000,0', 'THU_TT_DUNG', 'KIEMSODO') +
  @('PCCC_TT_VUNG', 'DaGiac', '-1000,-8000', '1000,-8000', '1000,7000', '-1000,7000', '', 'PCCC_TT_THUYLUC') + $giu)
$q = Dong $d1 'QUET'; $k = Dong $d1 'KQ'; $sd = Dong $d1 'SODO'
Kiem ($q.Count -eq 2) "A/G so dong QUET = 2 (PCCC_TT_VUNG khong quet lai)" "co $($q.Count)"
if ($q.Count -ge 1) {
  Kiem ((Truong $q[0] 'dau') -eq '48' -and (Truong $q[0] 'hong') -eq '0' -and (Truong $q[0] 'thieu_dn') -eq '0') "A QUET dau=48 hong=0 thieu_dn=0" $q[0]
  Kiem ((Truong $q[0] 'ong_khac') -eq '1') "A QUET ong_khac=1 (PCCC_ONG_SPK dem, PCCC_ONG_LUON khong)" $q[0]
}
if ($k.Count -ge 1) {
  $a = Kq $k[0]
  Kiem (@($a.loi).Count -eq 0) "A KQ khong loi" (@($a.loi) -join '; ')
  Kiem (Gan $a.qct 155.522396 1e-5) "A KQ qct = 155,5224" "thuc=$($a.qct)"
  Kiem (Gan $a.pnguon 0.444462 1e-5) "A KQ pnguon = 0,444462" "thuc=$($a.pnguon)"
  Kiem ($null -eq $a.ap_hong) "A KQ ap_hong = null" "thuc=$($a.ap_hong)"
  Kiem ($a.ket_luan -in @('DAT', 'CANH_BAO', 'KHONG_DAT') -and $a.cach_giai -eq 'cay') "A KQ ket_luan + cach_giai cay" "$($a.ket_luan) $($a.cach_giai)"
} else { Kiem $false "A KQ" "khong co dong KQ" }
$h = Dong $d1 'HTML'
if ($h.Count -ge 1) {
  $f = $h[0].Substring($h[0].IndexOf('HTML ') + 5).Trim()
  $okH = (Test-Path $f) -and ((Get-Item $f).Length -gt 5000) -and ((Get-Content -Raw -Encoding UTF8 $f) -match 'TCVN 7336')
  Kiem $okH "A thuyet minh HTML > 5 kB, co 'TCVN 7336'" $f
} else { Kiem $false "A thuyet minh HTML" "khong co dong HTML" }
$fj = Join-Path $T 'TKPCCC_TinhToan\KQ.json'
if ((Test-Path $fj) -and $k.Count -ge 2) {
  $j = Get-Content -Raw -Encoding UTF8 $fj | ConvertFrom-Json
  Kiem ((Gan $j.qct (Kq $k[1]).qct 1e-12) -and ([IO.File]::ReadAllBytes($fj)[0] -eq 123)) "A KQ.json = dong KQ cuoi, UTF-8 khong BOM" $fj
} else { Kiem $false "A KQ.json" "khong co $fj" }
$ks = DongThu $d1 'SODO'
if ($sd.Count -eq 2 -and $ks.Count -eq 2) {
  $ve1 = [int](Truong $sd[0] 've')
  Kiem ($ve1 -gt 0 -and (Truong $sd[0] 'bang') -eq (Truong $ks[0] 'bang_hs') -and (Truong $ks[0] 'bang') -eq (Truong $ks[0] 'bang_hs') -and (Truong $sd[0] 'pa') -eq 'chinh') "E SODO ve>0, ve du bang ho so, pa=chinh" $sd[0]
  Kiem ([double](Truong $ks[0] 'xmin') -ge 200000 - 1e-6) "E moi entity so do nam ben phai x >= 200000" $ks[0]
  Kiem ([int](Truong $ks[0] 'n') -eq $ve1) "E so entity so do = ve (dem ca Table)" "$($ks[0]) ve=$ve1"
  Kiem ([int](Truong $sd[1] 'xoa') -eq $ve1) "E ve lai: xoa = ve lan truoc" $sd[1]
  Kiem ((Truong $ks[1] 'n') -eq (Truong $ks[0] 'n')) "E tong entity so do khong doi" "$($ks[0]) / $($ks[1])"
  Kiem ((Truong $ks[0] 'may') -eq '1' -and (Truong $ks[0] 'tieu_de') -eq '1') "E may khoanh vung tinh (cung kin) + tieu de" $ks[0]
} else { Kiem $false "E SODO" "dong SODO: $($sd.Count), KIEMSODO: $($ks.Count)" }
$v = Dong $d1 'VUNG'
Kiem ($v.Count -eq 1 -and (Truong $v[0] 'cach') -eq 'DaGiac') "G PCCC_TT_VUNG doi vung" ($v -join '; ')
if ($k.Count -ge 2) { $g = Kq $k[1]; Kiem ($g.hoat_dong -eq 6 -and @($g.loi).Count -eq 0) "G hoat_dong = 6 (hang I)" "thuc=$($g.hoat_dong) loi=$(@($g.loi) -join '; ')" }
else { Kiem $false "G KQ" "khong co dong KQ thu 2" }
}

# ===== Lan 2: B vong =====
if (Can 'b') {
$d2 = Chay 'b' (@('THU_TT_DUNG', 'B', 'PCCC_TT_THUYLUC') + $moi1 + @('') +
  @('THU_TT_DUNG', 'B2', 'PCCC_TT_THUYLUC', '-5000,-5000', '50000,20000', '0,0', '', '0', 'Co', '95000,-5000', '150000,20000', '100000,0', '3,6', '', 'Khong', '', '', '') +
  @('THU_TT_DUNG', 'B3', 'PCCC_TT_THUYLUC') + $moi1 + @(''))
$k = Dong $d2 'KQ'
if ($k.Count -eq 3) {
  $b = Kq $k[0]; $b2 = Kq $k[1]; $b3 = Kq $k[2]
  Kiem (@($b.loi).Count -eq 0 -and $b.so_khoi_vong -eq 1 -and $b.cach_giai -eq 'b212' -and $b.pnguon -gt $b.p1) "B vong don: so_khoi_vong 1, b212, pnguon > p1" "loi=$(@($b.loi) -join '; ') skv=$($b.so_khoi_vong) $($b.cach_giai) pn=$($b.pnguon) p1=$($b.p1)"
  Kiem (@($b2.loi).Count -eq 0) "B2 + vong tang khac khong mang vung: giai duoc" "loi=$(@($b2.loi) -join '; ') $($b2.cach_giai)"
  $kb3 = @($b3.khoi | Where-Object { $_.loai -eq 1 })
  Kiem (@($b3.loi).Count -eq 0 -and $b3.cach_giai -eq 'b212' -and $kb3.Count -ge 1) "B3 hang noi hai nhanh vong: b212, co khoi loai 1 (muc 4.3b)" "loi=$(@($b3.loi) -join '; ') $($b3.cach_giai) khoi=$(@($b3.khoi | ForEach-Object { $_.loai }) -join ',')"
} else { Kiem $false "B KQ" "co $($k.Count) dong KQ, mong 3" }
}

# ===== Lan 3: C1 (TT1 mot tang), C (hai tang), H (duong hop thoai), C2 (C + dau XData z=0, TL_Z_THAT Tuyet doi) =====
if (Can 'c') {
$d3 = Chay 'c' (@('THU_TT_DUNG', 'C1', 'PCCC_TT_THUYLUC') + $moi1 + @('') +
  @('PCCC_TT_VUNG', 'DaGiac', '-1000,-5000', '1000,-5000', '1000,5000', '-1000,5000', '', 'PCCC_TT_THUYLUC') + $giu +
  @('THU_TT_DUNG', 'C', 'PCCC_TT_THUYLUC') + $hai +
  @('THU_TT_DUNG', 'C', 'PCCC_TT_TANG', '-5000,-10000', '30000,10000', '0,0', 'PCCC_TT_TANG', '95000,-10000', '130000,10000', '100000,0',
    'THU_TT_DUNG', 'HOPTHOAI', 'PCCC_TT_THUYLUC', 'THU_TT_DUNG', 'TRANGTHAI') +
  @('THU_TT_DUNG', 'C2', 'PCCC_TT_THUYLUC') + $hai)
$k = Dong $d3 'KQ'; $q = Dong $d3 'QUET'; $tg = Dong $d3 'TANG'
if ($k.Count -eq 5 -and $q.Count -eq 5) {
  $c1 = Kq $k[0]; $c1g = Kq $k[1]; $c = Kq $k[2]; $hh = Kq $k[3]; $c2 = Kq $k[4]
  Kiem (Gan $c1g.pnguon 0.135091 1e-5) "C1 TT1 (vung bao 4 dau) pnguon = 0,135091 (tinh tay 10_THUY_LUC.md muc 7)" "thuc=$($c1g.pnguon)"
  Kiem ((Truong $q[2] 'tang') -eq '2' -and (Truong $q[2] 'ong_dung') -eq '1') "C QUET tang=2 ong_dung=1" $q[2]
  $mong = $c1.pnguon + 0.036 + $c.qct * $c.qct * 3.6 / (100 * $KT50)
  Kiem (@($c.loi).Count -eq 0 -and (Gan $c.pnguon $mong 1e-6)) "C pnguon - pnguon(mot tang) = 0,036 + Q^2*3,6/(100*K_T DN50)" "thuc=$($c.pnguon) mong=$mong loi=$(@($c.loi) -join '; ')"
  Kiem ($tg.Count -eq 2 -and $tg[0] -match 'chi=0 ' -and $tg[1] -match 'chi=1 ') "H PCCC_TT_TANG chi=0, chi=1" ($tg -join '; ')
  Kiem ((Truong $q[3] 'tang') -eq '2' -and (Gan $hh.pnguon $c.pnguon 1e-9) -and (Gan $hh.qct $c.qct 1e-9) -and (Gan $hh.pb $c.pb 1e-9)) "H duong hop thoai: QUET tang=2, KQ trung ca C" "pn $($hh.pnguon) / $($c.pnguon)"
  # XData z cua dau luon so voi SAN (KE_HOACH 4.2 buoc 1 + 4): TL_Z_THAT Tuyet doi khong ap => tam phun = san 3,6 m nhu C (ma cu: z = 0 tuyet doi, pnguon lech ~0,036)
  Kiem (@($c2.loi).Count -eq 0 -and (Gan $c2.pnguon $c.pnguon 1e-9) -and (Gan $c2.pb $c.pb 1e-9)) "C2 dau XData z=0 + TL_Z_THAT Tuyet doi: KQ trung ca C" "pn $($c2.pnguon) / $($c.pnguon) loi=$(@($c2.loi) -join '; ')"
} else { Kiem $false "C/H KQ" "co $($k.Count) dong KQ, $($q.Count) dong QUET (mong 5, 5)" }
$tt = DongThu $d3 'TRANGTHAI'
Kiem ($tt.Count -eq 1 -and $tt[0] -match 'TuHopThoai=False') "H sau lenh TuHopThoai = false" ($tt -join '; ')
}

# ===== Lan 3b: C0 dong lenh - tang 1 Enter (ca ban ve) roi Co them tang: phai dung lenh, khong quet =====
if (Can 'c0') {
$d5 = Chay 'c0' @('THU_TT_DUNG', 'C', 'PCCC_TT_THUYLUC', '', '', '0', 'Co', '95000,-10000', '130000,10000', '100000,0', '3,6', '', 'Khong', '', '', '') 'khung'
$q = Dong $d5 'QUET'; $k = Dong $d5 'KQ'
Kiem ($q.Count -eq 0 -and $k.Count -eq 0) "C0 tang 1 khong khung + them tang: dung lenh, khong QUET / KQ" "QUET $($q.Count), KQ $($k.Count)"
}

# ===== Lan 4: D gan XData =====
if (Can 'd') {
$d4 = Chay 'd' (@('THU_TT_DUNG', 'D', 'PCCC_TT_THUYLUC') + $moi1 + @('') +
  @('PCCC_TT_GAN', 'L', '', 'Dn', '65', 'PCCC_TT_THUYLUC') + $giu + @('PCCC_TT_GAN', 'L', '', 'Xoa', 'PCCC_TT_THUYLUC') + $giu)
$q = Dong $d4 'QUET'; $gn = Dong $d4 'GAN'
if ($q.Count -eq 3 -and $gn.Count -eq 2) {
  $t0 = [int](Truong $q[0] 'thieu_dn'); $t1 = [int](Truong $q[1] 'thieu_dn'); $t2 = [int](Truong $q[2] 'thieu_dn')
  Kiem ($t0 -ge 1 -and $t1 -eq $t0 - 1 -and $gn[0] -match 'n=1 dn=65') "D gan Dn 65: thieu_dn giam" "$t0 -> $t1; $($gn[0])"
  Kiem ($t2 -eq $t0 -and $gn[1] -match 'n=1 xoa') "D Xoa: tro lai" "$t0 -> $t2; $($gn[1])"
} else { Kiem $false "D" "co $($q.Count) dong QUET, $($gn.Count) dong GAN (mong 3, 2)" }
}

# ===== Lan 5: K doc tu chu (9.3 #9): nhan sat dau, ten block, ghi chu chung; sua K + PCCC_TT_GHIK -> quet lai doc XData =====
if (Can 'k') {
$d6 = Chay 'k' (@('THU_TT_DUNG', 'K', 'PCCC_TT_THUYLUC') + $moi1 + @('') + @('THU_TT_DUNG', 'KDAU', 'THU_TT_DUNG', 'SUAK', 'PCCC_TT_GHIK', 'PCCC_TT_THUYLUC') + $giu + @('THU_TT_DUNG', 'KDAU'))
$q = Dong $d6 'QUET'; $k = Dong $d6 'KQ'; $gk = Dong $d6 'GHIK'; $sk = DongThu $d6 'SUAK'
if ($q.Count -eq 2 -and $k.Count -eq 2) {
  $q0 = $q[0]; $q1 = $q[1]
  Kiem ((Truong $q0 'dau') -eq '8' -and (Truong $q0 'k_thuoc_tinh') -eq '2' -and (Truong $q0 'k_chu') -eq '2' -and (Truong $q0 'k_ten_block') -eq '1' -and (Truong $q0 'k_ghi_chu') -eq '3' -and (Truong $q0 'k_mac_dinh') -eq '0') "K QUET thuoc tinh 2, nhan 2, ten block 1, ghi chu chung 3 ('K2' khong la K)" $q0
  # K dang loi: 80, 115 l/(min.bar^0,5) chia 60.can(0,1); 5,6 gpm/psi^0,5 nhan 0,0630902/can(0,00689476)
  $k80 = 80 / 60 / [math]::Sqrt(0.1); $k115 = 115 / 60 / [math]::Sqrt(0.1); $k56 = 5.6 * 0.0630902 / [math]::Sqrt(0.00689476)
  $mong = [ordered]@{ '0.0,-1.5' = @('chu', $k80); '0.0,-4.5' = @('ten_block', $k115); '0.0,1.5' = @('ghi_chu', $k56); '0.0,4.5' = @('ghi_chu', $k56)
    '5.0,-1.5' = @('thuoc_tinh', $k80); '5.0,-4.5' = @('thuoc_tinh', $k115); '5.0,1.5' = @('chu', $k115); '2.6,1.5' = @('ghi_chu', $k56) }
  $kd = DongThu $d6 'KDAU'
  function SoK([object[]]$ds, [string]$ca) {
    foreach ($o in $mong.Keys) {
      $l = @($ds | Where-Object { (Truong $_ 'o') -eq $o })
      $dung = $l.Count -eq 1 -and (Truong $l[0] 'nguon') -eq $mong[$o][0] -and [math]::Abs([double](Truong $l[0] 'k') - $mong[$o][1]) -le 1e-6
      Kiem $dung "K $ca dau ($o): nguon $($mong[$o][0]), K = $([math]::Round($mong[$o][1], 6))" ($l -join '; ')
    }
  }
  Kiem ($kd.Count -eq 16) "K KDAU in 2 x 8 dau" "co $($kd.Count)"
  SoK @($kd | Select-Object -First 8) 'quet lan 1'
  Kiem (@((Kq $k[0]).loi).Count -eq 0) "K KQ khong loi" (@((Kq $k[0]).loi) -join '; ')
  Kiem ($sk.Count -eq 1 -and $sk[0] -match 'nguon_cu=chu knhap=1') "K SUAK dau nhan (Dau[0]) -> KNhap 1" ($sk -join '; ')
  Kiem ($gk.Count -eq 1 -and $gk[0] -match 'n=1 thieu=0 khoa=0') "K PCCC_TT_GHIK ghi 1 dau" ($gk -join '; ')
  Kiem ((Truong $q1 'k_xdata') -eq '1' -and (Truong $q1 'k_chu') -eq '1' -and (Truong $q1 'k_nhap') -eq '0' -and (Truong $q1 'k_ghi_chu') -eq '3') "K quet lai: dau da ghi doc XData k" $q1
  $mong['0.0,-1.5'] = @('xdata', 4.0)
  SoK @($kd | Select-Object -Last 8) 'sau GHIK, quet lai'
  Kiem (@((Kq $k[1]).loi).Count -eq 0) "K KQ sau ghi khong loi" (@((Kq $k[1]).loi) -join '; ')
} else { Kiem $false "K" "co $($q.Count) dong QUET, $($k.Count) dong KQ (mong 2, 2)" }
}

# ===== Lan 6: MText khung rong, PCCC_TT_GAN K (don vi co dau cach, chi dau phun nhan K, bo K sua tay), block la + Xoa =====
if (Can 'k') {
$d7 = Chay 'km' (@('THU_TT_DUNG', 'KM', 'PCCC_TT_THUYLUC') + $moi1 + @('') + @('THU_TT_DUNG', 'KDAU', 'THU_TT_DUNG', 'TRANGTHAI', 'THU_TT_DUNG', 'SUAK') +
  @('PCCC_TT_GAN', 'ALL', '', 'K', '80', '80 lpm', 'THU_TT_DUNG', 'TRANGTHAI', 'PCCC_TT_THUYLUC') + $giu +
  @('PCCC_TT_GAN', 'L', '', 'Xoa', 'PCCC_TT_GAN', 'ALL', '', 'K', '5,6 gpm', 'PCCC_TT_GAN', 'L', '', 'Xoa', 'PCCC_TT_THUYLUC') + $giu)
$q = Dong $d7 'QUET'; $gn = Dong $d7 'GAN'; $kd = DongThu $d7 'KDAU'; $tt = DongThu $d7 'TRANGTHAI'
if ($q.Count -eq 3 -and $gn.Count -eq 4 -and $tt.Count -eq 2) {
  Kiem ((Truong $q[0] 'dau') -eq '9' -and (Truong $q[0] 'hong') -eq '1' -and (Truong $q[0] 'k_chu') -eq '3' -and (Truong $q[0] 'k_ghi_chu') -eq '3') "KM QUET dau 9, tu 1, nhan 3, ghi chu chung 3" $q[0]
  $mong['0.0,-1.5'] = @('chu', $k80); $mong['2.6,1.5'] = @('chu', $k80); $mong['2.6,4.5'] = @('ghi_chu', $k56)
  SoK $kd 'KM (MText khung 2500 / 6400, thuoc tinh 5.600)'
  Kiem ((Truong $tt[0] 'k_sai') -eq '1') "KM thuoc tinh K = 5.600 ngoai mien: dem 1 K sai" $tt[0]
  Kiem ($gn[0] -match 'n=10 k=4\.21637\d*$') "KM PCCC_TT_GAN tat ca, K = '80' (tu choi) roi '80 lpm': 9 dau + 1 block la, khong tu, khong van, khong ong" $gn[0]
  Kiem ((Truong $tt[1] 'knhap') -eq '0') "KM gan K thi bo K sua tay cua dau do" $tt[1]
  Kiem ((Truong $q[1] 'dau') -eq '10' -and (Truong $q[1] 'hong') -eq '1' -and (Truong $q[1] 'k_xdata') -eq '10' -and (Truong $q[1] 'k_nhap') -eq '0') "KM quet lai: tu van la tu, moi dau lay XData" $q[1]
  Kiem ($gn[2] -match 'n=10 k=4\.25491\d*$') "KM K = '5,6 gpm'" $gn[2]
  Kiem ($gn[1] -match 'n=1 xoa' -and $gn[3] -match 'n=1 xoa' -and (Truong $q[2] 'dau') -eq '9' -and (Truong $q[2] 'k_xdata') -eq '9') "KM Xoa block la: khong con la dau phun" "$($gn[3]); $($q[2])"
} else { Kiem $false "KM" "co $($q.Count) dong QUET, $($gn.Count) dong GAN, $($tt.Count) dong TRANGTHAI (mong 3, 4, 2)" }
}

# ===== Lan 7: luu ten khac van la phien cu (B-11); dong roi mo lai (UserData trong): theo ten =====
if (Can 'luu') {
$d8 = Chay 'luu' (@('THU_TT_DUNG', 'K', 'PCCC_TT_THUYLUC') + $moi1 + @('') + @('THU_TT_DUNG', 'SUAK', '_.SAVEAS', '2018', "`"$T\luu2.dwg`"", 'PCCC_TT_THUYLUC') + $giu +
  @('THU_TT_DUNG', 'TRANGTHAI', '_.SAVEAS', '2018', "`"$T\luu3.dwg`"", 'PCCC_TT_GHIK', 'THU_TT_DUNG', 'SUAK', 'THU_TT_DUNG', 'DAUMAT', 'PCCC_TT_GHIK', 'PCCC_TT_THUYLUC') + $giu)
$q = Dong $d8 'QUET'; $gk = Dong $d8 'GHIK'; $tt = DongThu $d8 'TRANGTHAI'; $h = Dong $d8 'HTML'
if ($q.Count -eq 3 -and $gk.Count -eq 2 -and $tt.Count -eq 1) {
  Kiem ((Truong $q[1] 'k_nhap') -eq '1' -and (Truong $tt[0] 'ban_ve') -eq 'luu2.dwg') "LUU luu ten khac roi quet lai: giu K sua tay, phien theo ten moi" "$($q[1]); $($tt[0])"
  Kiem ($gk[0] -match 'n=1 ' -and $gk[1] -match 'n=1 ') "LUU PCCC_TT_GHIK chay ngay sau khi luu ten khac, va sau khi mo lai" ($gk -join '; ')
  Kiem ((Truong $q[2] 'k_xdata') -eq '1' -and (Truong $q[2] 'k_nhap') -eq '0') "LUU quet lai: K vua ghi la XData" $q[2]
} else { Kiem $false "LUU" "co $($q.Count) dong QUET, $($gk.Count) dong GHIK, $($tt.Count) dong TRANGTHAI (mong 3, 2, 1)" }
}
if (Can 'khac') {
$d9 = Chay 'khac' (@('THU_TT_DUNG', 'K', 'PCCC_TT_THUYLUC') + $moi1 + @('') + @('THU_TT_DUNG', 'SUAK', 'THU_TT_DUNG', 'DAUKHAC', 'PCCC_TT_GHIK')) 'thu.c b.n v. kh.c'
$gk = Dong $d9 'GHIK'
Kiem ($gk.Count -eq 0) "KHAC phien cua ban ve khac: PCCC_TT_GHIK khong ghi gi" ($gk -join '; ')
}

# ===== Lan 8: PCCC_TT_NGUON doi nguon ve giua ong chinh DN50 (10 m con 5 m) =====
if (Can 'n') {
$d10 = Chay 'n' (@('THU_TT_DUNG', 'C1', 'PCCC_TT_THUYLUC') + $moi1 + @('') + @('PCCC_TT_NGUON', '5000,0', '', '', 'PCCC_TT_THUYLUC') + $giu)
$k = Dong $d10 'KQ'; $ng = Dong $d10 'NGUON'
if ($k.Count -eq 2 -and $ng.Count -eq 1) {
  $n0 = Kq $k[0]; $n1 = Kq $k[1]
  Kiem ((Truong $ng[0] 'nguon') -eq '5.000,0.000@0' -and (Truong $ng[0] 'nguon_hong') -eq 'tu_chon') "N PCCC_TT_NGUON nhan diem" $ng[0]
  Kiem (@($n1.loi).Count -eq 0 -and (Gan $n1.qct $n0.qct 1e-9) -and (Gan ($n0.pnguon - $n1.pnguon) ($n0.qct * $n0.qct * 5 / (100 * $KT50)) 1e-6)) "N doi nguon: pnguon giam dung Q^2*5/(100*K_T DN50)" "$($n0.pnguon) -> $($n1.pnguon)"
} else { Kiem $false "N" "co $($k.Count) dong KQ, $($ng.Count) dong NGUON (mong 2, 1)" }
# nguon thu 2: PCCC_TT_THUYLUC hoi sau nguon da chi; Enter o PCCC_TT_NGUON giu ca hai; quet lai tu hop thoai (khung khong doi) giu ca hai
$d13 = Chay 'n2' (@('THU_TT_DUNG', 'C', 'PCCC_TT_THUYLUC') + $hai[0..11] + @('0,0', '5000,0', '', '', '') + @('THU_TT_DUNG', 'HOPTHOAI', 'PCCC_TT_THUYLUC', 'PCCC_TT_NGUON', '', ''))
$q = Dong $d13 'QUET'; $ng = Dong $d13 'NGUON'
Kiem ($q.Count -eq 2 -and (Truong $q[0] 'nguon_them') -eq '1' -and (Truong $q[1] 'nguon_them') -eq '1') "N2 nguon thu 2 giu khi quet lai tu hop thoai" ($q -join '; ')
Kiem ($ng.Count -eq 1 -and (Truong $ng[0] 'nguon') -eq '0.000,0.000@0' -and (Truong $ng[0] 'nguon_them') -eq '5.000,0.000@0') "N2 PCCC_TT_NGUON Enter giu ca hai nguon" ($ng -join '; ')
}

# ===== Lan 9: AQ phep tinh 16 (01_TRI_THUC_TINH/16_AC_QUY_BAO_CHAY.md muc 7): dong dien nho trong cai_dat.json, chua co dong tu -> thieu; du -> so; ve bang hai lan khong nhan doi =====
if ((Can 'aq') -or (Can 'aqm')) {
$env:TKPCCC_CAI_DAT = "$T\cai_dat.json"
'{ "aq_iq_BC_NHIET": "35", "aq_ia_BC_NHIET": "40", "aq_iq_BC_KHOI": "59", "aq_ia_BC_KHOI": "40", "aq_iq_BC_COI_DEN": "0", "aq_ia_BC_COI_DEN": "14,5", "aq_iq_BC_NUTAN": "0", "aq_ia_BC_NUTAN": "30", "aq_iq_BC_CHI_THI": "0", "aq_ia_BC_CHI_THI": "15", "aq_iq_BC_LA": "0", "aq_ia_BC_LA": "0" }' |
  Set-Content -Encoding ascii $env:TKPCCC_CAI_DAT
}
if (Can 'aq') {
$d11 = Chay 'aq' @('THU_TT_DUNG', 'AQ', 'PCCC_TT_ACQUY', '', 'PCCC_TT_ACQUY_BANG', 'THU_TT_DUNG', 'AQTU', 'PCCC_TT_ACQUY', '', '_.ZOOM', '_E', 'PCCC_TT_ACQUY', 'W', '-500,500', '100000,1500', '',
  'PCCC_TT_ACQUY', '', 'PCCC_TT_ACQUY_BANG', '0,-5000', '', 'PCCC_TT_ACQUY_BANG', '1000,-5000', '500', 'THU_TT_DUNG', 'KIEMAQ',
  'THU_TT_DUNG', 'AQTAY', '_.SAVEAS', '2018', "`"$T\aq2.dwg`"", 'PCCC_TT_ACQUY_BANG', '1000,-5000', '500', 'PCCC_TT_ACQUY', '',
  '_.SAVEAS', '2018', "`"$T\aq3.dwg`"", 'PCCC_TT_ACQUY', '')
$q = Dong $d11 'ACQUY'; $k = Dong $d11 'ACQUY_KQ'; $bg = Dong $d11 'ACQUY_BANG'; $kb = DongThu $d11 'KIEMAQ'
if ($q.Count -eq 6 -and $k.Count -eq 6 -and $bg.Count -eq 3 -and $kb.Count -eq 2) {
  Kiem ($q[0] -match 'thiet_bi=125 loai=5 tu=1 trung=1 la=1$') "AQ quet 125 thiet bi, 5 loai (ca ma go chu thuong), 1 tu, bo 1 copy de, bo dau phun, 1 ma la" $q[0]
  $k0 = Kq $k[0]; $k1 = Kq $k[1]; $k2 = Kq $k[2]
  Kiem (@($k0.loi).Count -eq 2 -and $null -eq $k0.c20_ah) "AQ chua nhap dong tu: bao thieu 2 so, khong ra so" $k[0]
  Kiem ((Gan $k1.iq_a 0.103481 1e-9) -and (Gan $k1.ia_a 4.081 1e-9) -and (Gan $k1.c20_ah 8.20568 1e-9) -and (Gan $k1.ic_a 0.133224 1e-6) -and (Gan $k1.ipse_a 0.236705 1e-6) -and $k1.ket_luan -eq 'Dat') "AQ so = vi du tinh tay" $k[1]
  Kiem ($q[2] -match 'thiet_bi=59 loai=1 tu=0' -and (Gan $k2.ia_a 2.46 1e-9)) "AQ quet cua so: chi 59 dau nhiet" "$($q[2]); $($k[2])"
  Kiem ($bg[0] -match 'bang=2 xoa=0$' -and $bg[1] -match 'bang=2 xoa=2$') "AQ ve lai: thay bang cu" ($bg -join '; ')
  $t1 = [double](Truong $kb[0] 'duoi'); $t2 = [double](Truong $kb[1] 'tren')
  Kiem ($kb[0] -match 'lop=PCCC_TT_BANG dong=9 x=1000 .* cao=500 le=0.5 .*THI.T B' -and $kb[1] -match 'lop=PCCC_TT_BANG dong=7 x=1000 ' -and $t2 -lt $t1) "AQ hai bang dat dung cho, khong de nhau, cao chu 500" ($kb -join '; ')
  Kiem ($bg[2] -match 'bang=2 xoa=2$') "AQ luu ten khac: van ve bang duoc" $bg[2]
  $k4 = Kq $k[4]
  Kiem ((Gan $k4.ia_a (4.081 + 6 * 0.04 + 0.1) 1e-9) -and (Gan $k4.iq_a (0.103481 + 6 * 0.000035 + 0.01) 1e-9)) "AQ luu ten khac roi quet lai: con so luong sua tay 65 va dong them tay" $k[4]
  Kiem ($k[5] -eq $k[4]) "AQ quet xong luu ten khac, quet lai ngay (khong qua ve bang): so y nguyen" $k[5]
} else { Kiem $false "AQ" "ACQUY $($q.Count), KQ $($k.Count), BANG $($bg.Count), KIEMAQ $($kb.Count) (mong 6, 6, 3, 2)" }
}
# ===== Lan 10: AQM ban ve theo met ma INSUNITS = 4 (mm): nut an cach nhau 0,3 m khong bi coi la copy de; doi ten tu: bang tu truoc con nguyen; ve bang khi dang o layout: tu choi, khong xoa gi =====
if (Can 'aqm') {
$d12 = Chay 'aqm' @('THU_TT_DUNG', 'AQM', 'PCCC_TT_ACQUY', '', 'THU_TT_DUNG', 'AQTU', 'PCCC_TT_ACQUY_BANG', '0,-5', '', 'THU_TT_DUNG', 'AQTEN', 'PCCC_TT_ACQUY_BANG', '0,-30', '', 'TILEMODE', '0', 'PCCC_TT_ACQUY_BANG', 'TILEMODE', '1', 'THU_TT_DUNG', 'KIEMAQ') 'layout'
$q = Dong $d12 'ACQUY'; $bg = Dong $d12 'ACQUY_BANG'; $kb = DongThu $d12 'KIEMAQ'
Kiem ($q.Count -eq 1 -and $q[0] -match 'thiet_bi=12 loai=2 tu=0 trung=0 la=0$') "AQM ban ve theo met, INSUNITS sai: dem du 11 nut an + 1 ma BC_ ngoai danh muc, khong bo cai nao" ($q -join '; ')
$chu = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\aqm.out.txt"))
Kiem ($chu -match ': 1 block l.ng s.u h.n 4 t.ng') "AQM thiet bi long qua sau: co bao" (@($chu -split "`r?`n") -match 'block l' -join ' | ')
Kiem ($bg.Count -eq 2 -and $bg[0] -match 'bang=2 xoa=0$' -and $bg[1] -match 'bang=2 xoa=0$' -and $kb.Count -eq 4 -and $kb[0] -match ' tren=-5 duoi=-8 cao=0.25 le=0.5 nen= ' -and $kb[1] -match ' nen= ' -and $kb[3] -match ' nen=255,199,206 ') "AQM hai tu hai bo bang, ve o layout bi tu choi, bon bang o model con nguyen, chu 0,25 m, dong ket luan: dat thi nen trang, khong dat thi nen mau that (in monochrome.ctb khong den)" "$($bg -join '; ') / $($kb -join '; ')"
}
$env:TKPCCC_CAI_DAT = $null
# ===== TG phep tinh 15: chon polyline, bam trong phong, hai vung; ve cach 0 va cach 1, ve lai thi thay; o sai, ban ve khac thi khong ve; ban ve met; vung khong ten =====
if (Can 'tg') {
$sanh = @('PCCC_TT_THONGGIO', 'Chon', 'W', '-500,-12500', '10500,-3500', '', '')                 # 6: Chon, W, hai goc, Enter xong chon, Enter xong vung
$u1 = @('PCCC_TT_THONGGIO', 'Chon', 'W', '29500,-12500', '34500,-8500', '', '')                 # 6: hai polyline khong co chu ten
$u2 = @('PCCC_TT_THONGGIO', 'Chon', 'W', '35500,-12500', '40500,-8500', '', '')                 # 6
$d41 = Chay 'tg' (@('OSMODE', '0', 'THU_TT_DUNG', 'GCEP', 'THU_TT_DUNG', 'TG', '_.ZOOM', '_E', 'THU_TT_DUNG', 'KIEMTG') + $sanh +
  @('PCCC_TT_THONGGIO', 'Chon', 'W', '-500,-12500', '17500,-3500', '', '') +                    # 6: hai polyline
  @('PCCC_TT_THONGGIO', '24000,6000', '', 'THU_TT_DUNG', 'KIEMTG') +                            # 2: bam trong KHO
  @('PCCC_TT_THONGGIO_BANG', '0,-30000', '', 'THU_TT_DUNG', 'KIEMTG', 'PCCC_TT_THONGGIO_BANG', '1000,-31000', '500', 'THU_TT_DUNG', 'KIEMTG') + # 2, 2
  $sanh + @('PCCC_TT_THONGGIO_BANG', '0,-100000', '', 'THU_TT_DUNG', 'TGNFPA') + $sanh + @('PCCC_TT_THONGGIO_BANG', '0,-150000', '', 'THU_TT_DUNG', 'KIEMTG') +
  @('THU_TT_DUNG', 'TGSAI', 'PCCC_TT_THONGGIO_BANG', 'PCCC_TT_THONGGIO', 'Chon', 'W', '11500,-12500', '17500,-7500', '', '', 'THU_TT_DUNG', 'KIEMTG') + # 0: o sai thi khong hoi diem; 6
  @('THU_TT_DUNG', 'TGDUNG', '_.SAVEAS', '2018', "`"$T\tg2.dwg`"", 'PCCC_TT_THONGGIO_BANG', '0,-200000', '', 'PCCC_TT_THONGGIO', '', '_.QSAVE') + # 2; 1: Enter ngay
  @('THU_TT_DUNG', 'TGKHAC', 'PCCC_TT_THONGGIO_BANG', 'THU_TT_DUNG', 'KIEMTG') +                # 0
  @('THU_TT_DUNG', 'TGM', '_.ZOOM', '_E', 'PCCC_TT_THONGGIO', '24,6', 'Chon', 'W', '-0.5,-12.5', '17.5,-3.5', '', '') + # 7
  @('PCCC_TT_THONGGIO_BANG', '0,-30', '', 'THU_TT_DUNG', 'KIEMTG', '_.SAVEAS', '2018', "`"$T\tg3.dwg`"") +
  @('THU_TT_DUNG', 'TG', '_.ZOOM', '_E', 'PCCC_TT_THONGGIO_BANG', '0,-30000', '') +             # 2: chua chon vung, so go tay
  $u1 + @('PCCC_TT_THONGGIO_BANG', '0,-60000', '') + $u2 + @('PCCC_TT_THONGGIO_BANG', '0,-90000', '') + $u1 + @('PCCC_TT_THONGGIO_BANG', '0,-120000', '') + # 2, 2, 2
  @('THU_TT_DUNG', 'TGTEN') + $u2 + @('THU_TT_DUNG', 'KIEMTG', '_.QUIT', '_Y')) 'khac\.dwg'
$v = Dong $d41 'THONGGIO'; $k = Dong $d41 'THONGGIO_KQ'; $bg = Dong $d41 'THONGGIO_BANG'; $h = Dong $d41 'HTML'
$kb = DongThu $d41 'KIEMTG'; $tg = @((DongThu $d41 'KIEMTGTONG') | ForEach-Object { [int]($_ -replace '^.* ', '') })
if ($v.Count -eq 11 -and $k.Count -eq 11 -and $bg.Count -eq 10 -and $h.Count -eq 10 -and $kb.Count -eq 16 -and $tg.Count -eq 9) {
  $ten = '\S\S\S\S TH\SNG T\SNG'; $hl = 'H\SNH LANG'
  Kiem ($v[0] -match "vung=1 a=80\.00 cach=0 ten=$ten`$" -and $v[2] -match 'vung=1 a=96\.00 cach=0 ten=KHO$') "TG chon polyline, bam trong phong: dung ten, dung dien tich" "$($v[0]); $($v[2])"
  Kiem ($v[1] -match "vung=2 a=100\.00 cach=0 ten=($ten \+ $hl|$hl \+ $ten)`$") "TG hai vung: cong dien tich, noi ten" $v[1]
  Kiem ($tg[1] -eq $tg[0]) "TG chon vung khong ve gi len ban ve" ($tg -join ',')
  $f = $h[0].Substring($h[0].IndexOf('HTML ') + 5).Trim()
  Kiem ((Test-Path $f) -and (Get-Item $f).Length -gt 5000) "TG khong giao dien: co THONGGIO_KQ va file HTML" $f
  $n0 = [int](Truong $bg[0] 'hinh')
  Kiem ($n0 -gt 10 -and $bg[0] -match 'cach=0 bang=1 .* xoa=0$' -and [int](Truong $bg[1] 'xoa') -eq $n0 + 1 -and $tg[2] -eq $tg[1] + $n0 + 1 -and $tg[3] -eq $tg[2]) "TG ve lai: thay ca bang lan hinh, khong chong" "$($bg[0]); $($bg[1]); $($tg -join ',')"
  Kiem ($kb[0] -match 'bang=1 dong=\d\d x=0 tren=-30000 cao=250 lop=PCCC_TT_BANG .* cach_cao=5 .* chu=250 lop_hinh=1 hong=0 thonggio=0\|KHO\|24\.2;6\.0$' -and $kb[1] -match ' x=1000 tren=-31000 cao=500 .* cach_cao=5 .* chu=500 ') "TG bang dung cho bam, hinh ben phai, cung co chu" "$($kb[0]); $($kb[1])"
  Kiem (@($kb -match ' hong=0 ').Count -eq 16) "TG khong o nao cua bang in ra ####" ($kb -join '; ')
  Kiem (@($kb | Where-Object { [math]::Abs([double](Truong $_ 'lech_cao')) -gt 1 -or [double](Truong $_ 'cach_cao') -ne 5 }).Count -eq 0) "TG hinh ngang mep tren bang, khong de bang" ($kb -join '; ')
  Kiem ($bg[2] -match 'cach=0 .* xoa=0$' -and $bg[3] -match 'cach=1 .* xoa=0$' -and $v[4] -match 'a=80\.00 cach=1 ' -and $kb[2] -match '=0\|KHO\|' -and $kb[3] -match "=0\|$ten\|" -and $kb[4] -match "=1\|$ten\|") "TG hai ten khu vuc, hai cach tinh: giu ca ba" "$($bg[2]); $($bg[3]); $($kb[2..4] -join '; ')"
  Kiem ($tg[5] -eq $tg[4] -and @((Kq $k[5]).loi).Count -ge 1 -and @((Kq $k[4]).loi).Count -eq 0) "TG o sai: khong ve gi, KQ neu loi, khong ghi HTML" "$($tg -join ','); $($k[5])"
  Kiem ($bg[4] -match 'cach=0 ' -and $kb[8] -match "=0\|$hl\|" -and $tg[6] -eq $tg[5] + [int](Truong $bg[4] 'hinh') + 1) "TG luu ten khac van ve duoc; phien cua ban ve khac: bao, khong ve" "$($bg[4]); $($tg -join ',')"
  Kiem ($v[6] -match 'vung=3 a=196\.00 cach=0 ' -and $kb[12] -match ' x=0 tren=-30 cao=0\.25 .* chu=0\.25 ') "TG ban ve met: dien tich, co chu theo met" "$($v[6]); $($kb[12])"
  $chu = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\tg.out.txt"))
  Kiem ($bg[6] -match ' xoa=0$' -and $bg[7] -match ' xoa=0$' -and $bg[8] -match ' xoa=0$' -and [int](Truong $bg[9] 'xoa') -eq [int](Truong $bg[7] 'hinh') + 1 -and $kb[13] -match 'bang=1 .* tren=-30000 .*=0\|[^|]+$' -and
    $kb[14] -match 'bang=1 .* tren=-120000 .*=0\|V\Sng 1\|32\.0;-10\.5$' -and $kb[15] -match 'bang=1 .* tren=-90000 .*=0\|V\Sng 1\|38\.0;-10\.5$') "TG hai vung khong ten: hai bang; ve lai cung vung thi thay; so go tay khoa theo ten" "$($bg[6..9] -join '; '); $($kb[13..15] -join '; ')"
  Kiem ([regex]::Matches($chu, 'thay b.ng v. h.nh c. c.a khu v.c "V.ng 1"').Count -eq 1 -and [regex]::Matches($chu, 'thay b.ng v. h.nh c. c.a khu v.c').Count -eq 2) "TG thay bang cu thi bao" 'so cau bao sai'
  Kiem ($v[9] -match 'ten=V\Sng 1$' -and $v[10] -match 'a=12\.00 .* ten=Kho t\Sm$' -and [regex]::Matches($chu, 'kh.ng c. ch. t.n trong b.n v.: t.m ..t t.n "V.ng 1"').Count -eq 3 -and $chu -match 'gi. t.n b.n .. g. "Kho t.m"') "TG ten go tay khong bi 'Vung 1' thay, co nhac dat ten" "$($v[9]); $($v[10])"
} else { Kiem $false "TG" "THONGGIO $($v.Count), KQ $($k.Count), BANG $($bg.Count), HTML $($h.Count), KIEMTG $($kb.Count), TONG $($tg.Count) (mong 11, 11, 10, 10, 16, 9)" }
}
# ===== Lan dn: phep tinh 19 (01_TRI_THUC_TINH/19_SUT_AP_DONG_CAT.md): so do mau ca\19_so_do_mau.txt dung thanh ban ve that; doc, do chieu dai, ve bang. So mong doi: bang mau (B2, THANG) =====
if (Can 'dn') {
$do = @('PCCC_TT_DIEN_L', 'ttbc', 'W', '-100,-10500', '30500,-4500', '')
$d39 = Chay 'dn' (@('OSMODE', '0', 'THU_TT_DUNG', 'DN', 'THU_TT_DUNG', 'DNSO', 'PCCC_TT_DIEN_L', 'PCCC_TT_DIEN', '', 'THU_TT_DUNG', 'KIEMDN', 'PCCC_TT_DIEN_BANG', 'THU_TT_DUNG', 'DNTUYEN', '_.ZOOM', '_E') + $do +   # chua co lo: tu choi; thieu L: tu choi ve
  @('THU_TT_DUNG', 'DNDOAN', 'PCCC_TT_DIEN_L', 'TTBC', 'L', '', 'Cong') + $do + @('Thay', 'PCCC_TT_DIEN_L', 'KHONG CO', 'THU_TT_DUNG', 'DNKHAC', 'THU_TT_DUNG', 'DNCHON', 'PCCC_TT_DIEN_L', 'L', '', 'PCCC_TT_DIEN_BANG', 'THU_TT_DUNG', 'DNTRA',
  'THU_TT_DUNG', 'DNDU', '_.ZOOM', '_E', 'PCCC_TT_DIEN', 'W', '-100,-10500', '30500,-4500', '', 'THU_TT_DUNG', 'KIEMDN', 'PCCC_TT_DIEN', '',
  'PCCC_TT_DIEN_BANG', '0,-30000', '', 'THU_TT_DUNG', 'KIEMDNB', 'PCCC_TT_DIEN_BANG', '1000,-30000', '2,5', 'THU_TT_DUNG', 'KIEMDNB', 'PCCC_TT_DIEN', '') +
  @('THU_TT_DUNG', 'DNDOAN', 'THU_TT_DUNG', 'DNCHON', 'PCCC_TT_DIEN_L', 'L', '', 'Thay', 'PCCC_TT_DIEN_L', 'TTBC', 'L', '', 'Thay') +                                    # do xong lo dang chon: go lai lenh phai hoi ten lo
  @('THU_TT_DUNG', 'DNKHAC', 'PCCC_TT_DIEN', '', '', 'THU_TT_DUNG', 'KIEMDN', 'PCCC_TT_DIEN', '', 'Bo', 'THU_TT_DUNG', 'KIEMDN') +                                     # quet o ban ve khac: hoi truoc khi bo so go tay
  @('THU_TT_DUNG', 'DN2', '_.MLINE', '0,-40000', '5000,-40000', '', 'PCCC_TT_DIEN', '', 'THU_TT_DUNG', 'KIEMDN')) 'b.n v. kh.c'
$q = Dong $d39 'DIEN'; $j = @(((Dong $d39 'DIEN_KQ' | ForEach-Object { $_.Substring('[TKPCCC_TT] DIEN_KQ '.Length) }) -join '') -split '(?=\{"lo":)' | Where-Object { $_ }); $l = Dong $d39 'DIEN_L'; $bg = Dong $d39 'DIEN_BANG'; $kd = DongThu $d39 'KIEMDN'; $kb = DongThu $d39 'KIEMDNB'; $lo = DongThu $d39 'DNLO'; $h = Dong $d39 'HTML'
if ($q.Count -eq 5 -and $j.Count -eq 5 -and $l.Count -eq 6 -and $bg.Count -eq 2 -and $kd.Count -eq 5 -and $kb.Count -eq 2) {
  Kiem ($q[0] -match 'lo=10 kva=2500 thieu=\d+ loi=0 ') "DN quet: 10 lo, may bien ap 2500 kVA" $q[0]
  Kiem ($kd[0] -match 'lo=10 mong=10 khop=10 sba=2500 ') "DN ten, kW, thiet bi, cap cua 10 lo dung nhu file mau (TCVN3, MText doi font, thuoc tinh, block long xoay va phong to, bo chu khong hien)" "$($kd[0]) $((DongThu $d39 'DNTHIEU') -join '; ') $($lo -join '; ')"
  Kiem (@($lo | Where-Object { $_ -match '\|TTBC\|T. TRUNG T.M B.O CH.Y\|0,093\|MCB\|2\|10\|16\|CU/CXV-FR\|2C\|2,5\|2,5\|2,5\|' }).Count -eq 5) "DN lo TTBC: ten 2 dong trong mot MText, 0,093 kW, MCB 2P 10A 16kA, 2C 2,5 + E 2,5" ($lo -join '; ')
  Kiem (($l | ForEach-Object { $_ -replace '^.*lo=' }) -join ';' -eq 'TTBC m=50;TTBC m=70;TTBC m=50;EX m=20;EX m=20;TTBC m=20') "DN do chieu dai: 30 + 20 = 50, cong 20 = 70, thay = 50; phien cua ban ve khac van do duoc; do xong lo dang chon thi lan sau hoi ten" ($l -join '; ')
  $o39 = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\dn.out.txt"))
  Kiem ($o39 -match 'Ch.a c. l. .i.n n.o' -and $o39 -match 'C.n thi.u s. li.u: ' -and $o39 -match 'Kh.ng c. l. "KHONG CO"' -and $o39 -match '50 m . 70 m') "DN chua co lo, thieu so lieu, sai ten lo: noi ro, khong lam gi" ''
  Kiem ($kd[1] -match 'lo=10 ' -and $o39 -match 'Kh.ng ..c ra l. .i.n n.o, s. li.u gi. nguy.n') "DN vung chon khong co so do: giu so lieu cu" $kd[1]
  $a = Kq $j[1]; $x = @{}; foreach ($i in $a.lo) { $x[$i.den] = $i }
  Kiem ($q[1] -match 'thieu=0 loi=0 ' -and @($a.lo).Count -eq 10) "DN quet lai: chieu dai da nhap con nguyen" $q[1]
  Kiem ((Gan $x['TD-UT'].p 0.507 1e-9) -and (Gan $x['TD-UT'].idm 2.88 0.005) -and (Gan $x['TD-UT'].du_v 5.51 0.002) -and (Gan $x['TTBC'].cong_don 2.69 0.002) -and (Gan $x['EX'].cong_don 3.32 0.002) -and (Gan $x['TTBC'].icp_k 21 0.02)) "DN so tinh = bang mau" $j[1]
  Kiem ($h.Count -eq 2 -and (Test-Path ($h[0] -replace '^\[TKPCCC_TT\] HTML '))) "DN thuyet minh HTML: chi ghi khi du so lieu" ($h -join '; ')
  Kiem ($bg[0] -match 'bang=1 xoa=0 lo=10 cot=41$' -and $bg[1] -match 'bang=1 xoa=1 lo=10 cot=41$') "DN ve lai: thay bang cu" ($bg -join '; ')
  Kiem ($kb[0] -match 'lop=PCCC_TT_BANG hang=16 cot=41 x=0 tren=-30000 cao=250 ' -and $kb[1] -match 'hang=16 cot=41 x=1000 tren=-30000 cao=2.5 ') "DN bang dat dung cho: 1 dong ten, 4 dong tieu de, 10 lo, 1 dong ghi chu" ($kb -join '; ')
  Kiem ($kb[0] -match ' xuong=0 ghi_chu=True sai=0\s*$' -and [int](Truong $kb[0] 'may') -gt 50 -and [int](Truong $kb[0] 'vang') -gt 0) "DN o gop, chu tung o dung nhu XuatDien.Bang; o may chon, o canh bao khac nen; chu khong tran o" $kb[0]
  $lt = @($lo | Where-Object { $_ -match '\|TTBC\|' })
  Kiem ($o39 -match 'Gi. nguy.n b.ng l. c.' -and $lt[2] -match '\|L=20\s*$' -and $kd[2] -match 'ban_ve=khac\.dwg' -and $lt[3] -match '\|L=\s*$' -and $kd[3] -match 'ban_ve=dn\.dwg') "DN quet o ban ve khac: hoi truoc, Enter = giu so go tay, Bo = lay ban ve moi" "$($lt[2]) / $($lt[3]) / $($kd[2]) / $($kd[3])"
  Kiem ($kd[4] -match 'lo=10 mong=10 khop=10 ' -and $o39 -match '1 ..i t..ng MLINE') "DN polyline kieu cu, co cap ghi bang MLEADER: doc du nhu LINE, TEXT; MLINE thi bao" "$($kd[4]) $((DongThu $d39 'DNTHIEU') -join '; ')"
  Kiem ($q[2] -match 'lo=10 kva=2500 thieu=0 ') "DN quet lai khi da co bang: khong doc chu trong bang" $q[2]
} else { Kiem $false "DN" "DIEN $($q.Count), KQ $($j.Count), L $($l.Count), BANG $($bg.Count), KIEMDN $($kd.Count), KIEMDNB $($kb.Count) (mong 5, 5, 6, 2, 5, 2)" }
}
# ===== Lan 11: ND nhan dang ban ve kieu nguoi dung (block vo nghia lech tam, lat, xoay; ong chinh layer 0; bang chu thich trong block); 'Nhan la' = bo roi quet lai =====
if (Can 'nd') {
$d13 = Chay 'nd' (@('THU_TT_DUNG', 'ND', 'PCCC_TT_THUYLUC') + $moi1 + @('') + @('THU_TT_DUNG', 'NDIN', 'THU_TT_DUNG', 'NDKHONG', 'PCCC_TT_THUYLUC') + $giu + @('THU_TT_DUNG', 'NDIN'))
$q = Dong $d13 'QUET'; $n = DongThu $d13 'ND'
if ($q.Count -eq 2 -and $n.Count -eq 14) {
  Kiem ((Truong $q[0] 'dau') -eq '12' -and (Truong $q[0] 'hong') -eq '1' -and (Truong $q[0] 'dau_le') -eq '0' -and (Truong $q[0] 'k_ghi_chu') -eq '12') "ND QUET 12 dau, 1 tu, 0 dau le, K theo bang chu thich trong block" $q[0]
  $vt = foreach ($i in 0..3) { foreach ($k in 1..3) { "$(3 * $k).000,$(3 * $i).000,1" } }
  Kiem ((($n[0] -replace '^.*dau=').Split(';') | Sort-Object) -join ';' -eq (($vt | Sort-Object) -join ';')) "ND tam hinh dung tren ong (lat, xoay), huong len theo chu thich" $n[0]
  Kiem ($n[1] -match 'tu=-10\.000,0\.200$') "ND tu: tam hinh, bo vong tam phu 40 m" $n[1]
  Kiem ($n[2] -match 'dung=-20\.000,0\.000,0\.078,DN100;-15\.000,0\.000,0\.000,DN65$') "ND ong dung '100': mot ky hieu, R = 0,078, co theo mui chi (cau tren, khong phai DN32 ben duoi); mui cham ong khong ky hieu: them ong dung DN65" $n[2]
  Kiem ($n[3] -match 'DN80@-0\.[0-3],5\.[2-6],1\.57' -and $n[3] -match 'DN25@1\.[2-6],0\.[0-3],0\.00' -and ($n[3] -split ';').Count -eq 3 -and $n[3] -notmatch 'DN65|DN100') "ND chu DN: tam va huong that cua MText khung rong, lay dong co DN" $n[3]
  Kiem ($n[4] -match 'nuoc=bom@-20\.5,0\.0;bom@-2[0-9]\.[0-9],-5\.[0-9];tiep_nuoc@-5\.0,-1\.0$') "ND cho nuoc vao tai dau mui / tam chu, hong tiep nuoc (MLeader), bo ten chi tiet" $n[4]
  Kiem ($n[5] -match '0\|240\|0:0' -and $n[5] -match 'DN25\|240\|0:25' -and $n[5] -match 'doan=6$') "ND 6 ong: ong chinh layer 0 cung mau, khong lay dam may" $n[5]
  Kiem ($n[6] -match 'K:ZZ_DAU=dau_len\*' -and $n[6] -match 'M:0\|240=ong\*' -and $n[6] -match 'K:ZZ_TU=tu\*') "ND danh sach kieu da nhan" $n[6]
  Kiem ((Truong $q[1] 'dau') -eq '0' -and $n[13] -match 'K:ZZ_DAU=khong!') "ND nguoi dung bo block ZZ_DAU roi quet lai: 0 dau" "$($q[1]); $($n[13])"
} else { Kiem $false "ND" "co $($q.Count) dong QUET, $($n.Count) dong ND (mong 2, 14)" }
}

# ===== Lan 11b: NDB nhan tren mat bang khong phai bang chu thich (ND-2), vong bao ve (ND-6), nhan DN co mui chi (ND-7), diem dat block (ND-11) =====
if (Can 'ndb') {
$d16 = Chay 'ndb' (@('THU_TT_DUNG', 'NDB', 'PCCC_TT_THUYLUC') + $moi1 + @('') + @('THU_TT_DUNG', 'NDIN'))
$q = Dong $d16 'QUET'; $n = DongThu $d16 'ND'
if ($q.Count -eq 1 -and $n.Count -eq 7) {
  $vt = @(); foreach ($y in 0, 3, 6, 9) { foreach ($x in 3, 6, 9) { $vt += "$x.000,$y.000,$(if ($y -eq 9) { 1 } else { 0 })" } }
  Kiem ((Truong $q[0] 'dau') -eq '12' -and (Truong $q[0] 'hong') -eq '1' -and (Truong $q[0] 'dau_le') -eq '0') "NDB QUET 12 dau, 1 tu, 0 dau le" $q[0]
  Kiem ((($n[0] -replace '^.*dau=').Split(';') | Sort-Object) -join ';' -eq (($vt | Sort-Object) -join ';')) "NDB dau phun dung cho: ky hieu lech lay diem chen, block MA_VT va block co vong bao ve lay tam hinh" $n[0]
  Kiem ($n[1] -match 'tu=60\.000,30\.000$') "NDB bang chu thich trong khung, mot dong tu + mot dong van: block mau la tu; nhan hong nuoc canh ZZ_VONG thi khong" $n[1]
  Kiem ($n[3] -match 'DN100@0\.0,-3\.0,NaN' -and $n[3] -match 'DN65@0\.0,7\.5,NaN' -and [regex]::Matches($n[3], 'DN(100|65)@').Count -eq 2 -and [regex]::Matches($n[3], 'DN32@').Count -eq 4) "NDB nhan DN co mui chi (MLeader, Leader) nam o dau mui, chu khong mui giu cho" $n[3]
  Kiem ($n[2] -match 'dung=0\.000,-6\.000,0\.100,DN80$') "NDB cau 'TRUC DUNG DN80' canh ky hieu, khong mui chi: co cua ky hieu ong dung" $n[2]
  Kiem ($n[6] -match 'ngoai=ONG THOAT NUOC@-20\.0,0\.0>-20\.0,5\.0;PCCC_ONG_SPK@-25\.0,0\.0>-25\.0,5\.0$') "NDB net he khac, net layer PCCC_ONG_SPK: con trong DoanNgoai, dung cho theo met" $n[6]
} else { Kiem $false "NDB" "co $($q.Count) dong QUET, $($n.Count) dong ND (mong 1, 7)" }
}

# ===== Lan 12: PCCC_TT_SODOBOM - ve, ve lai thay ban cu, quet lai khong nhan net so do la ong; chua co phien: bao va khong ve =====
if (Can 'p') {
$d14 = Chay 'p' (@('THU_TT_DUNG', 'A', 'PCCC_TT_THUYLUC') + $moi1 + @('DaGiac', '-1000,-8000', '21000,-8000', '21000,7000', '-1000,7000', '') +
  @('PCCC_TT_SODOBOM', '200000,0', 'PCCC_TT_SODOBOM', '0,-20000', 'PCCC_TT_THUYLUC') + $giu)
$q = Dong $d14 'QUET'; $k = Dong $d14 'KQ'; $sb = Dong $d14 'SODOBOM'
if ($q.Count -eq 2 -and $k.Count -eq 2 -and $sb.Count -eq 2) {
  $a = Kq $k[0]; $ve = [int](Truong $sb[0] 've')
  Kiem ($ve -gt 200 -and (Truong $sb[0] 'xoa') -eq '0' -and (Truong $sb[0] 'ra') -eq '2' -and [double](Truong $sb[0] 'q') -ge $a.qct -and [int](Truong $sb[0] 'dn_hut') -ge [int](Truong $sb[0] 'dn_day')) "P PCCC_TT_SODOBOM ve so do 2 truc (ca\A.json khai 2), Q bom >= Q_CT" $sb[0]
  Kiem ([int](Truong $sb[1] 'xoa') -eq $ve -and [int](Truong $sb[1] 've') -eq $ve) "P ve lai: xoa het ban cu, ve lai du" $sb[1]
  Kiem ($q[1] -eq $q[0] -and (Kq $k[1]).qct -eq $a.qct) "P quet lai co so do nam trong khung: khong nhan net so do" "$($q[0]) / $($q[1])"
} else { Kiem $false "P" "QUET $($q.Count), KQ $($k.Count), SODOBOM $($sb.Count) (mong 2, 2, 2)" }
$d15 = Chay 'p0' @('PCCC_TT_SODOBOM') 'ch.a c. phi.n'
Kiem ((Dong $d15 'SODOBOM').Count -eq 0) "P0 chua co phien: khong ve" ''
}

# ===== Lan 13: PCCC_MAUSODO - thay block, layer cua nguoi dung; ve so do bom theo mau; quet lai khong nhan net so do tren layer ong; tra ve goc; file mau khoa / hong =====
if (Can 'mau') {
$env:TKPCCC_MAU_SD = "$T\mau"
$d17 = Chay 'mau' (@('THU_TT_DUNG', 'A', 'PCCC_TT_THUYLUC') + $moi1 + @('DaGiac', '-1000,-8000', '21000,-8000', '21000,7000', '-1000,7000', '') +
  @('THU_TT_DUNG', 'MAUKHOI', 'PCCC_MAUSODO', 'Block', '', 'van giam sat', 'L', '', '', 'PCCC_MAUSODO', 'Layer', 'ong chinh', 'L', '', 'PCCC_TT_THUYLUC') + $giu +
  @('PCCC_TT_SODOBOM', '200000,0', 'THU_TT_DUNG', 'KIEMMAU', 'PCCC_TT_THUYLUC') + $giu +
  @('PCCC_MAUSODO', 'Mo', 'PCCC_MAUSODO', 'Goc', 'Layer', 'ONG_CHINH', 'PCCC_MAUSODO', 'Goc', 'Block', 'VAN_GIAM_SAT', 'PCCC_TT_SODOBOM', '200000,0', 'THU_TT_DUNG', 'KIEMMAU',
    'PCCC_MAUSODO', 'Goc', 'Tatca', 'Co', 'THU_TT_DUNG', 'MAUCU'))
$m = Dong $d17 'MAUSODO'; $q = Dong $d17 'QUET'; $sb = Dong $d17 'SODOBOM'; $km = DongThu $d17 'MAU'
if ($m.Count -eq 6 -and $q.Count -eq 3 -and $sb.Count -eq 2 -and $km.Count -eq 2) {
  Kiem ($m[0] -match 'block=VAN_GIAM_SAT ti_le=0\.009500 goc=0\.00 doi_tuong=1 bo=0 tu=ZZ_VAN(Regenerating model\.)?$') "MAU thay block: co 500 mm ve 4,75 mm" $m[0]
  Kiem ($m[1] -match 'layer=ONG_CHINH mau=4 day=50 doi_ten=1 kieu=Continuous ten=PCCC_ONG_DN50(Regenerating model\.)?$') "MAU thay layer: ten, mau, be day" $m[1]
  Kiem ([int](Truong $km[0] 'chen') -gt 0 -and (Truong $km[0] 'ruot') -eq '1' -and (Truong $km[0] 'rong') -eq '4.7500' -and [int](Truong $km[0] 'layer_moi') -gt 0 -and (Truong $km[0] 'layer_goc') -eq '0' -and $km[0] -match 'thay=\[VAN_GIAM_SAT\]') "MAU so do bom ve bang block, layer da thay; chi mot ky hieu khac goc" $km[0]
  Kiem ($q[2] -eq $q[1]) "MAU quet lai: net so do tren layer ong cua nguoi dung khong thanh ong" "$($q[1]) / $($q[2])"
  Kiem ([int](Truong $km[1] 'ruot') -gt 5 -and (Truong $km[1] 'layer_moi') -eq '0' -and [int](Truong $km[1] 'layer_goc') -gt 0 -and $km[1] -match 'thay=\[\]') "MAU tra ve goc: hinh, layer goc" $km[1]
  Kiem ((Test-Path "$T\mau\MAU_SO_DO.dwg") -and @(Get-ChildItem "$T\mau\MAU_SO_DO_cu_*.dwg", "$T\mau\MAU_SO_DO_cu_*.json").Count -eq 3 -and -not (Test-Path "$T\mau\MAU_SO_DO.json")) "MAU tra tat ca ve goc, ban plugin moi doi hinh goc: file cu cat theo ngay gio, file moi tao lai" ''
  $mc = DongThu $d17 'MAUCU'
  Kiem ($mc.Count -eq 1 -and $mc[0] -match 'thay=\[VAN_CONG\] dau=35 tu=1') "MAU ban plugin moi doi hinh goc: ky hieu, layer chua ai sua thi theo, cai nguoi dung sua thi giu" "$mc"
} else { Kiem $false "MAU" "MAUSODO $($m.Count), QUET $($q.Count), SODOBOM $($sb.Count), MAU $($km.Count) (mong 6, 3, 2, 2)" }
# file mau hong: ve bang hinh goc, khong ghi de file
Set-Content -Encoding ascii "$T\mau\MAU_SO_DO.dwg" 'hong'
$d18 = Chay 'mau2' (@('THU_TT_DUNG', 'A', 'PCCC_TT_THUYLUC') + $moi1 + @('DaGiac', '-1000,-8000', '21000,-8000', '21000,7000', '-1000,7000', '') + @('PCCC_TT_SODOBOM', '200000,0', 'THU_TT_DUNG', 'KIEMMAU'))
$km = DongThu $d18 'MAU'
Kiem ($km.Count -eq 1 -and [int](Truong $km[0] 'ruot') -gt 5 -and [int](Truong $km[0] 'layer_goc') -gt 0 -and (Get-Content "$T\mau\MAU_SO_DO.dwg") -eq 'hong') "MAU file mau hong: van ve bang hinh goc, khong ghi de" ($km -join '; ')
$env:TKPCCC_MAU_SD = "$T\mau_goc"
}
# ===== SD: mot lan goi ra ca hai so do: PCCC_TT_SDNL (mai theo keo), spec so_do_chua_chay (giat cap, ve lai dung cho cu), lai PCCC_TT_SDNL (ong phang) =====
if (Can 'sd') {
$cuTs = $env:TKPCCC_TT_THAMSO; $env:TKPCCC_TT_THAMSO = ''
[IO.File]::WriteAllText("$T\sd.json", '{"ops":[{"op":"so_do_chua_chay","cao_ong":4,"mai":"cap","z_noc":6,"buoc":4,"nhom":"2"}]}')
[IO.File]::WriteAllText("$T\sd_loi.json", '{"ops":[{"op":"so_do_chua_chay","mai":"keo"}]}')
$d19 = Chay 'sd' (@('THU_TT_DUNG', 'A', 'PCCC_TT_SDNL', '', '', '4', 'Khong', 'Keo', '', '5.5', '', 'PCCC_TT_MAI', 'Hien', 'PCCC_SPEC', "$T\sd.json", 'THU_TT_DUNG', 'KIEMSODO',
  'PCCC_SPEC', "$T\sd_loi.json", 'PCCC_TT_SDNL', '', '', '', '', 'Phang', '', 'PCCC_TT_MAI', 'An'))
$env:TKPCCC_TT_THAMSO = $cuTs
$s = Dong $d19 'SDNL'; $m = Dong $d19 'MAI'; $sb = Dong $d19 'SODOBOM'; $sk = Dong $d19 'SODO'
if ($s.Count -eq 3 -and $m.Count -eq 2 -and $sb.Count -eq 3 -and $sk.Count -eq 3) {
  Kiem (@($s | Where-Object { (Truong $_ 'dau') -ne '48' -or (Truong $_ 'tinh') -ne '1' -or [int](Truong $_ 've') -le 100 }).Count -eq 0) "SD ba lan deu quet du 48 dau, tinh duoc, ve hai so do" ($s -join ' / ')
  Kiem ((Truong $s[0] 'tai') -eq (Truong $s[1] 'tai') -and (Truong $s[1] 'tai') -eq (Truong $s[2] 'tai') -and [int](Truong $sk[1] 'xoa') -gt 0 -and [int](Truong $sb[2] 'xoa') -gt 0) "SD ve lai dung cho cu, thay hinh cu" ($s -join ' / ')
  Kiem ([double](Truong $s[1] 'ong') -gt [double](Truong $s[2] 'ong')) "SD mai giat cap dai ong hon ong phang" ($s -join ' / ')
  Kiem ([int](Truong $m[0] 'hien') -gt 40 -and [int](Truong $m[1] 'an') -eq [int](Truong $m[0] 'hien')) "SD hien, an chu cao do" ($m -join ' / ')
  Kiem ((Get-Content "$T\sd_loi.kq.json" -Raw -Encoding UTF8) -match '"loi":\[.*cao_ong') "SD spec thieu cao_ong: bao loi" ''
  $k = (Get-Content "$T\sd.kq.json" -Raw -Encoding UTF8 | ConvertFrom-Json).doc[0]
  Kiem ($k.op -eq 'so_do_chua_chay' -and $k.dau_phun -eq 48 -and $k.q_ls -gt 0 -and $k.h_m -gt 0 -and $k.be_m3 -gt 0 -and $k.bom.Count -eq 2) "SD ket qua spec cho AI: so dau, Q, H, be, cho dat" ($k | ConvertTo-Json -Compress)
} else { Kiem $false "SD" "SDNL $($s.Count), MAI $($m.Count), SODOBOM $($sb.Count), SODO $($sk.Count) (mong 3, 2, 3, 3)" }
# hai tang deu co dau phun, co tu; noc o xuong (tang 1, dau phun xa noc nhat 6,7 m): z_hien = 5, z_noc = 5 + 0,15 x 6,7 = 6,0
$h = '{"op":"so_do_chua_chay","khung":[[-5000,-10000],[30000,10000],[95000,-10000],[130000,10000]],"goc":[[0,0],[110000,0]],"cao_san":[0,8],"cao_ong":[5,3]'; $nx = '"noc":[[0,0],[19800,0]]'
$sp = [ordered]@{
  s1 = "$h,`"mai`":`"keo`",$nx,`"nhom`":`"2`"}"
  s2 = "$h,`"mai`":`"keo`",$nx,`"z_noc`":5.5,`"nguon`":[[19800,0]]}"
  s3 = "$h,`"z_noc`":4}"
  s4 = "$h,`"z_hien`":5}"
  s5 = "$h,`"so_tia`":-1}"
  s6 = ($h -replace '\[5,3\]', '7000') + '},' + ($h -replace '\[0,8\]', '[0,4500]') + "},$h,`"mai`":`"keo`",`"noc`":[[0,50000],[9,50000]]}"
  s7 = "$h,`"nhom`":`"2`"}"
  s8 = "$h,`"bo_phien`":true,`"mai`":`"cap`",$nx,`"nhom`":`"2`",`"nguon`":[[19800,0]]}"
  s8a = '{"op":"so_do_chua_chay","mai":"keo"}'
  s8b = "$h,`"nguon`":[[19800,0]]}"
  s9 = ($h -replace '-5000,', '-5001,') + ',"mai":"phang"}'
  s10 = '{"op":"mai","noc":[[0,0],[19800,0]],"z_noc":10,"z_hien":5},{"op":"mai","noc":[[19800,0],[0,0]],"z_noc":8,"z_hien":5}'
  s11 = "$h,`"mai`":`"keo`",`"noc`":[[0,-3350],[19800,-3350],[0,3350],[19800,3350]]}"
  s12 = '{"op":"so_do_chua_chay","khung":[[-5000,-10000],[30000,10000],[-5000,20000],[30000,40000]],"cao_ong":5,"mai":"keo","noc":[[0,30000],[19800,30000]],"z_noc":10}'
  s13 = '{"op":"so_do_chua_chay","khung":[[-5000,-10000],[30000,10000],[-5000,20000],[30000,40000]],"cao_ong":5,"mai":"keo","noc":[[0,0],[19800,0]],"z_noc":8}'
}
foreach ($x in $sp.Keys) { [IO.File]::WriteAllText("$T\sd2_$x.json", "{`"ops`":[$($sp[$x])]}") }
function GoiSpec([string]$x) { @('PCCC_SPEC', "$T\sd2_$x.json") }
# PCCC_TT_SDNL hai tang, bang tang giu: moi tang 4 Enter (khung, cao san, cao ong, them tang); mai Keo, tang 1, hien, noc, so tia, cho dat
$d22 = Chay 'sd2' (@('THU_TT_DUNG', 'SD2') + (GoiSpec 's1') + @('THU_TT_DUNG', 'LUUPA', 'PCCC_TT_SODOKG', '-500000,-500000') + (GoiSpec 's2') + (GoiSpec 's3') +
  @('PCCC_TT_SDNL', '', '', '', '', '', '', '', '', 'Keo', '1', '', '5.5', '', '') +
  @('_.ZOOM', '_E', '_.ERASE', '_W', '113000,-2000000', '9000000,2000000', '', 'THU_TT_DUNG', 'LUUPA', 'PCCC_TT_SODOKG', '200000,0') + (GoiSpec 's4') + (GoiSpec 's5') + (GoiSpec 's6') + @('PCCC_TT_MAI', 'Xoa') +
  @('THU_TT_DUNG', 'DAUKHAC') + (GoiSpec 's7') + (GoiSpec 's8') + @('THU_TT_DUNG', 'DAUKHAC') + (GoiSpec 's8a') + (GoiSpec 's8b') + @('_.-LAYER', '_LO', 'PCCC_TT_NOC', '') + (GoiSpec 's9') + (GoiSpec 's10') + (GoiSpec 's11') + @('PCCC_TT_MAI', 'Xoa') + (GoiSpec 's12') + (GoiSpec 's13') + @('PCCC_TT_MAI', 'Xoa'))
$s = Dong $d22 'SDNL'; $m = Dong $d22 'MAI'; $kq = @{}
foreach ($x in $sp.Keys) { if (Test-Path "$T\sd2_$x.kq.json") { $kq[$x] = Get-Content "$T\sd2_$x.kq.json" -Raw -Encoding UTF8 | ConvertFrom-Json } }
function Bao([string]$x, [string]$mau) { return @(@($kq[$x].doc)[0].canh_bao -match $mau).Count }
if ($s.Count -eq 12 -and $m.Count -eq 3 -and $kq.Count -eq 15) {
  $k = $kq['s1'].doc[0]
  Kiem ($k.q_ls -gt 0 -and $k.tu -eq 1 -and $k.ket_luan -and (Bao 's1' 'n.c t. l.y 6 m') -eq 1) "SD2 noc trong khung xuong: cao noc theo tang xuong, co ket luan" ($k | ConvertTo-Json -Compress)
  Kiem ((Bao 's1' 't. l.y 2 \(QCVN.*S2, S3') -eq 1 -and (Bao 's2' 't. l.y 2 \(QCVN') -eq 1) "SD2 so tia tu lay: lan nao cung bao" ($kq['s2'].doc[0].canh_bao -join ' | ')
  Kiem ((Bao 's1' 'TL_Z_BOM') -ge 1) "SD2 canh bao cua phep tinh vao ket qua spec" ($k.canh_bao -join ' | ')
  Kiem ((Truong $s[0] 'tai') -eq (Truong $s[1] 'tai') -and (Truong $s[1] 'tai') -eq (Truong $s[2] 'tai')) "SD2 co so do phuong an khac: van ve lai dung cho cu" ($s -join ' / ')
  Kiem ((Bao 's3' 'thi.u mai.*keo') -eq 1 -and (Bao 's3' '2 t.ng c. ..u phun.*T.ng 2') -eq 1) "SD2 thieu mai, thieu noc: hieu la keo, neu ten tang dat mai" ($kq['s3'].doc[0].canh_bao -join ' | ')
  Kiem ([Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\sd2.out.txt")) -match 'C.nh b.o: S. tia h.ng n..c t. l.y') "SD2 lenh go tay in canh bao" ''
  Kiem ([double](Truong $s[4] 'tai').Split(';')[0] -gt 200100) "SD2 khong co hinh cung phuong an: dat ben phai so do phuong an khac" $s[4]
  Kiem ($kq['s5'].doc[0].loi_tinh -and -not $kq['s5'].doc[0].bom -and (Bao 's5' '.. xo. s. .. nguy.n l. b.m') -eq 1) "SD2 khong tinh duoc: xoa so do bom cu" ($kq['s5'].doc[0] | ConvertTo-Json -Compress)
  Kiem (@($kq['s6'].loi).Count -eq 3 -and $kq['s6'].loi[0].ly_do -match 'cao_ong.*M.T' -and $kq['s6'].loi[1].ly_do -match 'cao_san.*M.T' -and $kq['s6'].loi[2].ly_do -match 'ngo.i khung') "SD2 cao do theo mm, noc ngoai khung: bao loi" ($kq['s6'].loi | ConvertTo-Json -Compress)
  Kiem ((Truong $m[0] 'xoa') -eq '2') "SD2 moi tang con mot noc: chay lai thay noc cu cua dung tang" $m[0]
  Kiem ($kq['s7'].loi[0].ly_do -match 'khac\.dwg.*bo_phien' -and $kq['s8'].ok -and $kq['s8a'].loi -and $kq['s8b'].ok) "SD2 phien ban ve khac co so nhap: dung, co bo_phien thi chay; chi co so cua spec (ca sau mot spec sai): chay" ($kq['s7'].loi + $kq['s8b'].loi | ConvertTo-Json -Compress)
  Kiem ($kq['s9'].ok -and (Bao 's9' 'ngu.n v. v.ng t.nh tr. v. t. ch.n') -eq 1) "SD2 layer noc khoa: van xoa duoc noc; doi khung: bao mat nguon" ($kq['s9'] | ConvertTo-Json -Compress -Depth 5)
  Kiem ($kq['s10'].ok -and $kq['s10'].xoa -eq 1) "SD2 thao tac mai cung hai diem: thay noc cu" ($kq['s10'] | ConvertTo-Json -Compress)
  Kiem ((Bao 's4' 'thi.u mai: b. qua z_hien') -eq 1) "SD2 z_hien ma thieu mai: bao bo qua" ($kq['s4'].doc[0].canh_bao -join ' | ')
  Kiem ((Bao 's11' 'n.c t. l.y 5,5 m') -eq 1 -and (Truong $m[1] 'xoa') -eq '2') "SD2 hai noc mot tang (nha hai nhip): be rong mai do toi noc gan nhat" ($kq['s11'].doc[0].canh_bao -join ' | ')
  Kiem ($kq['s12'].ok -and $kq['s13'].ok -and (Truong $m[2] 'xoa') -eq '1') "SD2 hai to mot tang: noc moi o to nay thay noc cu o to kia" $m[2]
} else { Kiem $false "SD2" "SDNL $($s.Count), MAI $($m.Count), kq $($kq.Count) (mong 12, 3, 15)" }
}
# ===== Lan 13: HK phep tinh 13. So sau dau # = so cau tra loi cua lenh; thieu mot cau la accoreconsole treo, moi cau hoi moi cua lenh phai them dung mot dong =====
if (Can 'hk') {
$canh = '05_NEN_TANG\cad', '07_KIEN_TRUC\cad', '09_PCCC\*\cad', '10_TIEN_ICH\cad', '15_THU_VIEN_BLOCK\cad', '15_THU_VIEN_BLOCK\*\cad', '19_TINH_TOAN_PCCC\*\cad' | ForEach-Object { "$(Split-Path -Parent $G19)\$_\*.cs" }
$ho = @($canh | ForEach-Object { if (Test-Path $_) { Select-String -Path $_ -Pattern '(?<!using \([^()]*)(new (IdMapping|ObjectIdCollection|ResultBuffer|DBObjectCollection)\b|\.DynamicBlockReferencePropertyCollection|\.GetXDataForApplication\()' } else { "khong co tep nao: $_" } })
Kiem ($ho.Count -eq 0) 'HK moi bo tham so block dong, IdMapping, ObjectIdCollection, ResultBuffer (ke ca XData doc ra), DBObjectCollection tao trong ma cad cua 05, 07, 09, 10, 15, 19 deu nam trong using' ($ho -join '; ')
$env:TKPCCC_ONG_GIO_DIR = "$T\ong_gio" # block nguoi dung thay: khong ghi vao 15_THU_VIEN_BLOCK cua repo
$d17 = Chay 'hk' (@('OSMODE', '0', 'THU_TT_DUNG', 'HK') +
  @('PCCC_TT_HUTKHOI', '3000,3000', '10000,6000', '24000,6000', '25000,3000', '', '29500,6000') + # 6: ham xe, loi thang (thanh lo), kho, kho lan hai (bo), Enter, quat
  @('PCCC_TT_HK_DEXUAT') +                                                                      # 0: chua co tuyen thi khong hoi
  @('PCCC_TT_HK_TUYEN', '') +                                                                   # 1: Enter = tuyen da co; co quat roi nen khong hoi quat
  @('PCCC_TT_HK_VE', '0,-5000', 'THU_TT_DUNG', 'KIEMHK') +                                      # 1: goc bang
  @('PCCC_TT_HK_VE', '', 'THU_TT_DUNG', 'KIEMHK') +                                             # 1: Enter = cho cu
  @('THU_TT_DUNG', 'HKKEO', 'THU_TT_DUNG', 'HKBANG', 'PCCC_TT_HK_VE', '', 'THU_TT_DUNG', 'KIEMHK') +                     # 1
  @('THU_TT_DUNG', 'HKNHAN', 'PCCC_TT_HK_VE', '', 'PCCC_TT_HK_VE', '', 'THU_TT_DUNG', 'KIEMHK') +                        # 1, 1
  @('THU_TT_DUNG', 'HKHO', 'PCCC_TT_HK_VE', '', 'THU_TT_DUNG', 'KIEMHK') +                      # 1
  @('THU_TT_DUNG', 'HKGAN', 'PCCC_TT_HK_VE', '', 'THU_TT_DUNG', 'KIEMHK') +                     # 1
  @('PCCC_TT_HK_DEXUAT', 'Khong') +                                                             # 1: da co tuyen; doc, ve lai nhu Quet lai tuyen, Enter
  @('PCCC_TT_HK_DEXUAT', 'Co', 'THU_TT_DUNG', 'KIEMHK', '_.ZOOM', '_E'))                        # 1; hk.dwg de lai du vung, tuyen, nhan, bang (in PNG)
$vu = Dong $d17 'HK_VUNG'; $ty = Dong $d17 'HK_TUYEN'; $ve = Dong $d17 'HK_VE'; $k = Dong $d17 'HUTKHOI_KQ'; $kb = DongThu $d17 'KIEMHK'
if ($vu.Count -eq 1 -and $ty.Count -eq 11 -and $ve.Count -eq 7 -and $k.Count -eq 12 -and $kb.Count -eq 7) {
  $q = @($k | ForEach-Object { Kq $_ })
  $chu = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\hk.out.txt"))
  Kiem ($vu[0] -match 'vung=2 lo=1 a=323\.04 quat=1$') "HK quet: 2 vung, loi thang thanh lo (240 - 12,96 + 96 m2), bam trung bo qua" $vu[0]
  Kiem ($chu -match 'V.ng 1: H.M XE, 227,04 m' -and $chu -match 'V.ng 2: KHO, 96,00 m') "HK ten phong theo chu trong phong, bo chu dien tich" (@($chu -split "`r?`n") -match 'V.ng \d: ' -join ' | ')
  Kiem ($q[0].q_tinh -eq 51201 -and $q[0].q_quat -eq 51201 -and $null -eq $q[0].h_can) "HK Q = 30.143 + 21.058 m3/h, chua co tuyen thi chua co cot ap" $k[0]
  Kiem ($ty[0] -match ' mieng=8 nhan=0 bo=0 loi=0$' -and @($q[1].loi).Count -eq 0 -and $q[1].h_can -gt 0) "HK de xuat: 7 mieng ham xe + 1 mieng kho (600 m2 mot mieng), dung cay khong loi, ra cot ap" "$($ty[0]); $($k[1])"
  Kiem ($ty[1] -eq $ty[0] -and $k[2] -eq $k[1] -and $k[3] -eq $k[1]) "HK quet lai tuyen da co, ve ket qua: ra y so cu" "$($k[2]); $($k[3])"
  $n = [int](Truong $ve[0] 'nhan')
  Kiem ($n -ge 12 -and (Truong $ve[0] 'bang') -eq '2' -and $kb[0] -match " mieng=8 quat=1 .* nhan=$($n + 1) tay=0 .* vong=0 bang=2 .* x=0 y=-5000 ") "HK ve ket qua: du nhan (khuc dai hon 10 m ghi lai co mot lan), hai bang dung cho bam" "$($ve[0]); $($kb[0])"
  Kiem ($kb[1] -eq $kb[0] -and (Truong $ve[1] 'xoa') -eq (Truong $kb[0] 'phu')) "HK ve lan hai: khong nhan doi thu gi" "$($kb[1]); $($ve[1])"
  Kiem ((Gan ([double](Truong $kb[2] 'dai') - [double](Truong $kb[1] 'dai')) 0.5 0.011) -and $q[5].h_can -gt $q[4].h_can) "HK keo dai ong cung mieng 0,5 m: L, H tang theo" "$($kb[2]); $($q[4].h_can) -> $($q[5].h_can)"
  Kiem ($kb[2] -match ' bang=2 .* x=1000 y=-7000 ') "HK doi bang roi ve lai: bang o cho moi" $kb[2]
  Kiem ($ty[6] -match ' nhan=1 ' -and $k[7] -eq $k[6] -and @($q[7].co) -contains '600x300' -and $kb[3] -match ' tay=1 .* chu=\|600x300 ') "HK sua nhan 600x300, ve hai lan: van 600x300" "$($ty[6]); $($k[7]); $($kb[3])"
  Kiem ($ty[7] -match ' loi=1$' -and @($q[8].loi).Count -ge 1 -and $kb[4] -match ' nhan=1 tay=1 .* vong=1 bang=0 ') "HK mieng roi khoi ong: vong do, khong ve bang sai, con nhan sua tay" "$($ty[7]); $($kb[4])"
  Kiem ($k[9] -eq $k[7] -and $kb[5] -eq $kb[3]) "HK gan lai mieng: het vong do, bang ve cho cu, so y cu" "$($k[9]); $($kb[5])"
  Kiem ($k[10] -eq $k[9] -and $chu -match 'Gi. tuy.n c.\.\s+\[TKPCCC\] \d+ ch. n.i .ng') "HK de xuat, tra loi Khong: giu tuyen dang co, luu y con nguyen" $k[10]
  Kiem ([regex]::Matches($chu, '\[TKPCCC\] .ng .i ngo.i v.ng 1,5 m').Count -eq 5) "HK luu y luc de xuat: quet lai, ve hai lan van con; keo tuyen thi het; de xuat lai thi co lai" "$([regex]::Matches($chu, '\[TKPCCC\] .ng .i ngo.i v.ng 1,5 m').Count) lan"
  Kiem ($ty[10] -eq $ty[0] -and $k[11] -eq $k[1] -and (Truong $kb[6] 'tuyen') -eq (Truong $kb[0] 'tuyen') -and $kb[6] -match ' tay=0 .* bang=2 .* x=1000 y=-7000 ') "HK de xuat lai: thay tuyen cu, so nhu lan dau, bang con cho" "$($ty[10]); $($kb[6])"
} else { Kiem $false "HK" "HK_VUNG $($vu.Count), HK_TUYEN $($ty.Count), HK_VE $($ve.Count), KQ $($k.Count), KIEMHK $($kb.Count) (mong 1, 11, 7, 12, 7)" }

# hk2: ca tang ham, tuyen nguoi dung tu ve tren layer khoa (LINE, ARC, polyline lat, block lech diem chen); roi chon polyline + vong tron lam vung
$d18 = Chay 'hk2' (@('OSMODE', '0', 'THU_TT_DUNG', 'HKHAM', '_.ZOOM', '_E') +
  @('PCCC_TT_HK_TUYEN', 'W', '-500,19500', '10900,23000', '', '10475,22682') +                  # 5: W, hai goc, Enter xong chon, quat
  @('PCCC_TT_HK_VE', '0,15000', 'THU_TT_DUNG', 'KIEMHK') +                                      # 1
  @('_.RECTANG', '20000,0', '30000,6000', '_.CIRCLE', '25000,3000', '1000', '_.ZOOM', '_E') +
  @('PCCC_TT_HUTKHOI', 'Chon', 'W', '19900,-100', '30100,6100', '', '', '31000,3000'))          # 7: Chon, W, hai goc, Enter xong chon, Enter xong vung, quat
$vu = Dong $d18 'HK_VUNG'; $ty = Dong $d18 'HK_TUYEN'; $ve = Dong $d18 'HK_VE'; $k = Dong $d18 'HUTKHOI_KQ'; $kb = DongThu $d18 'KIEMHK'
if ($vu.Count -eq 1 -and $ty.Count -eq 2 -and $ve.Count -eq 1 -and $k.Count -eq 3 -and $kb.Count -eq 1) {
  $a = Kq $k[0]
  Kiem ($ty[0] -match 'ong=3 mieng=3 nhan=0 bo=0 loi=0$') "HK2 nhan 3 net, 3 mieng (goc bo, polyline lat, block)" $ty[0]
  Kiem ((Gan $a.h_can 203.76404 1e-6) -and (Gan $a.xa_max 25.318 1e-4) -and (Gan $a.kw 0.277778 1e-5) -and $a.so_mieng -eq 3 -and $a.tam -eq 5 -and $a.ket_luan -eq 'Dat' -and @($a.loi).Count -eq 0) "HK2 cot ap = ca tang ham 203,764 Pa, xa dai nhat 25,318 m" $k[0]
  Kiem ($k[1] -eq $k[0] -and $ve[0] -match 'nhan=5 .*bang=2 ') "HK2 ve ket qua: y so cu, 5 nhan, 2 bang" "$($k[1]); $($ve[0])"
  Kiem ($kb[0] -match 'tuyen=3 mieng=3 quat=1 may=1 .* lop=HK_KHOA:256:khoa$') "HK2 net nguoi dung: chi them dau, layer, mau, khoa layer con nguyen" $kb[0]
  foreach ($v in @(@('HTML', 'TCVN 5687'), @('XLSX', ''))) {
    $h = Dong $d18 $v[0]; $f = if ($h.Count) { $h[0].Substring($h[0].IndexOf("$($v[0]) ") + 5).Trim() } else { '' }
    Kiem ($f -and (Test-Path $f) -and (Get-Item $f).Length -gt 5000 -and (-not $v[1] -or (Get-Content -Raw -Encoding UTF8 $f) -match $v[1])) "HK2 ghi file $($v[0])" "$f"
  }
  Kiem ($vu[0] -match 'vung=1 lo=1 a=56\.86 quat=1$' -and (Kq $k[2]).q_tinh -eq 21058) "HK2 chon polyline 60 m2 va vong tron ben trong: mot vung co lo, Q 21.058" "$($vu[0]); $($k[2])"
} else { Kiem $false "HK2" "HK_VUNG $($vu.Count), HK_TUYEN $($ty.Count), HK_VE $($ve.Count), KQ $($k.Count), KIEMHK $($kb.Count) (mong 1, 2, 1, 3, 1)" }

# hk3: quet thuy luc truoc va sau khi co tuyen hut khoi: so ong nuoc khong doi
$d19 = Chay 'hk3' (@('OSMODE', '0', 'THU_TT_DUNG', 'A', 'PCCC_TT_THUYLUC') + $moi1 + @('DaGiac', '-1000,-8000', '21000,-8000', '21000,7000', '-1000,7000', '') + # nhu ca p
  @('THU_TT_DUNG', 'HKHAM', '_.ZOOM', '_E', 'PCCC_TT_HK_TUYEN', 'W', '-500,19500', '10900,23000', '', '10475,22682') + # 5
  @('PCCC_TT_HK_VE', '0,50000', 'PCCC_TT_THUYLUC') + $giu)                                      # 1; 7
$qt = Dong $d19 'QUET'; $kt = Dong $d19 'KQ'; $ve = Dong $d19 'HK_VE'
Kiem ($qt.Count -eq 2 -and $kt.Count -eq 2 -and $ve.Count -eq 1 -and $ve[0] -match 'bang=2 ' -and $qt[1] -eq $qt[0] -and (Kq $kt[1]).qct -eq (Kq $kt[0]).qct) "HK3 thuy luc khong nhan tuyen hut khoi la ong nuoc" "$($qt -join ' / '); $($ve -join '')"

# hk4: mo lai file, doi ten he, quet nham thiet bi, sang ban ve khac: khong mat bang, khong lay nham so ma im
$d20 = Chay 'hk4' (@('OSMODE', '0', 'THU_TT_DUNG', 'HK') +
  @('PCCC_TT_HUTKHOI', '3000,3000', '10000,6000', '24000,6000', '', '29500,6000') +             # 5: ham xe, loi thang, kho, Enter, quat
  @('PCCC_TT_HK_DEXUAT') +                                                                      # 0: chua co tuyen
  @('PCCC_TT_HK_VE', '0,-5000', 'THU_TT_DUNG', 'KIEMHK') +                                      # 1
  @('THU_TT_DUNG', 'HKMOI', 'PCCC_TT_HK_TUYEN', '', 'PCCC_TT_HK_VE', '', 'THU_TT_DUNG', 'KIEMHK') +                      # 1, 1: phien trong, quat con trong ban ve
  @('THU_TT_DUNG', 'HKTEN1', 'PCCC_TT_HUTKHOI', '3000,3000', '24000,6000', '', '') +            # 4: ham xe, kho, Enter, Enter = quat da co
  @('THU_TT_DUNG', 'HKTEN2', 'PCCC_TT_HUTKHOI', '24000,6000', '', '29500,3000', 'THU_TT_DUNG', 'KIEMHK') +               # 3: kho, Enter, quat cua HK-02
  @('THU_TT_DUNG', 'HKTEN1', 'PCCC_TT_HK_TUYEN', '', 'PCCC_TT_HK_DEXUAT', 'THU_TT_DUNG', 'KIEMHK') +                     # 1, 0: vung la cua HK-02 nen de xuat dung truoc cau hoi
  @('THU_TT_DUNG', 'HKFONT', 'THU_TT_DUNG', 'HKKHAC', 'PCCC_TT_HK_TUYEN', '', 'PCCC_TT_HUTKHOI', '3000,3000', '24000,6000', '', '') +            # 4
  @('THU_TT_DUNG', 'HKHAM', 'THU_TT_DUNG', 'HKTEN3', 'THU_TT_DUNG', 'HKDAUBAO', 'THU_TT_DUNG', 'KIEMHK', '_.ZOOM', '_E') +
  @('PCCC_TT_HK_TUYEN', 'W', '-500,19500', '10900,23000', '', '10475,22682', 'THU_TT_DUNG', 'KIEMHK')) 'khac\.dwg.*T. ..ng t. v.ng'   # 5: W, hai goc, Enter xong chon, quat. Loi mong doi: Enter o ban ve khac co he trung ten
$vu = Dong $d20 'HK_VUNG'; $ty = Dong $d20 'HK_TUYEN'; $ve = Dong $d20 'HK_VE'; $kb = DongThu $d20 'KIEMHK'
if ($vu.Count -eq 4 -and $ty.Count -eq 6 -and $ve.Count -eq 2 -and $kb.Count -eq 6) {
  $chu = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\hk4.out.txt"))
  $dau = @($kb | ForEach-Object { $_ -replace ' dai=.*$', '' }) # dai tinh tu phien, phien doi thi khac
  Kiem ($kb[0] -match ' bang=2 ' -and $dau[1] -eq $dau[0] -and $ve[1] -match ' nhan=0 nut=0 bang=0 xoa=0$') "HK4 phien trong (mo lai file), quet lai tuyen va ve: nhan, bang cu con nguyen" "$($kb[0]); $($kb[1]); $($ve[1])"
  Kiem ($chu -match 'khi l.m h. HK-01 v.n d.ng cho HK-02, xem l.i: C.t .p qu.t ch.n') "HK4 quet cho he khac: nhac so go cua he truoc" 'khong co cau nhac'
  Kiem ($dau[3] -eq $dau[2] -and $chu -match 'gi. nguy.n: v.ng v. s. li.u .ang gi. l. c.a h. HK-02' -and $chu -match 'xu.t ...c tuy.n: v.ng v. s. li.u .ang gi. l. c.a h. HK-02') "HK4 ve lai he cu khi vung la cua he khac: khong ve de, khong de xuat, co bao" "$($kb[2]); $($kb[3])"
  Kiem ($chu -match '. b. s. li.u g. tay c.a khac\.dwg' -and $chu.LastIndexOf('khac.dwg') -lt $chu.LastIndexOf('HK_VUNG')) "HK4 sang ban ve khac: co bao bo so go tay, ten ban ve kia khong vao luu y (ho so)" 'khong co cau bao, hoac con sau dong HK_VUNG cuoi'
  Kiem ($chu -match 'V.ng 2: HANH LANG, 96,00 m' -and $chu -match 'font c. \(TCVN3\)') "HK4 ten phong VNI thanh HANH LANG, TCVN3 thi nhac" (@($chu -split "`r?`n") -match 'V.ng \d: ' -join ' | ')
  Kiem ($ty[5] -match 'ong=3 mieng=4 nhan=0 bo=2 ' -and $chu -match '2 lo.i block \(MIENG_B, MIENG_HUT\)') "HK4 bo thiet bi PCCC tren ong, nhac khi nhan hai loai block" $ty[5]
  Kiem ($chu -match 'chuy.n 1 ..i t..ng t. h. HK-09 sang HK-03' -and (Truong $kb[5] 'may') -eq (Truong $kb[4] 'may')) "HK4 lay net cua he khac: co bao, bo dau may (them quat, bot mot mieng)" "$($kb[4]); $($kb[5])"
} else { Kiem $false "HK4" "HK_VUNG $($vu.Count), HK_TUYEN $($ty.Count), HK_VE $($ve.Count), KIEMHK $($kb.Count) (mong 4, 6, 2, 6)" }

# hk5: ti le in 1/200, nhan nam cach tim ong hon 1 m: sua chu o nhan van duoc nhan
$d21 = Chay 'hk5' (@('OSMODE', '0', 'THU_TT_DUNG', 'HK', 'THU_TT_DUNG', 'HKTL') +
  @('PCCC_TT_HUTKHOI', '24000,6000', '', '29500,6000', 'THU_TT_DUNG', 'HKMIENG', 'PCCC_TT_HK_DEXUAT', 'PCCC_TT_HK_VE', '0,-9000') +                # 3: kho, Enter, quat; 0; 1
  @('THU_TT_DUNG', 'HKNHAN', 'PCCC_TT_HK_VE', '', 'PCCC_TT_HK_VE', '', 'THU_TT_DUNG', 'KIEMHK'))                         # 1, 1
$kb = DongThu $d21 'KIEMHK'; $k = Dong $d21 'HUTKHOI_KQ'
Kiem ($kb.Count -eq 1 -and $kb[0] -match ' tay=5 .* chu=(\|600x300){5} ' -and $k.Count -ge 2 -and @((Kq $k[-1]).co) -contains '600x300') "HK5 ti le 1/200: sua nhan in thanh 600x300 thi ca khuc thang nam doan doi theo, ve hai lan van giu" "$($kb -join ' / ')"

# hk6: hanh lang vong bi bo nhan vung cat thanh nhieu manh, bam het thi thanh mot vung co lo; hai phong cach nhau tuong 200 thi khong gop
# 170,87 = vong 20 x 2,001 x 2 + 2 x 4,998 x 2 (bo nhan vung cat lui 1 mm vao khoi) + hai phong 7,7 x 4,6
$d22 = Chay 'hk6' @('OSMODE', '0', 'THU_TT_DUNG', 'HKVONG', 'PCCC_TT_HUTKHOI', '6000,4500', '10000,1000', '10000,8000', '1000,4500', '19000,4500', '14000,4500', '10000,1000', '', '21500,4500')
$vu = Dong $d22 'HK_VUNG'; $chu = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\hk6.out.txt"))
Kiem ($vu.Count -eq 1 -and $vu[0] -match 'vung=3 lo=1 a=170\.87 ' -and $chu -match 'd.i kho.ng 50 m, r.ng kho.ng 2,0 m, gi.ng h.nh lang') "HK6 hanh lang vong 100 m2 gop mot vung, hai phong tach rieng, nhac giong hanh lang" "$($vu -join ' / ')"
Kiem ($chu -match 'V.ng 2 .. ch.n r.i, b. qua') "HK6 bam lai doan da gop: bo qua, khong tru" 'khong co cau bo qua'
Kiem ($chu -match 'V.ng 1: V. TR. .. XE M.Y, 35,42' -and $chu -match 'V.ng 2: V.ng 2, 100,03') "HK6 ten vung: lay cho de xe, khong lay chu thich" (@($chu -split "`r?`n") -match 'V.ng \d: ' -join ' | ')

# hk7: ong, phu kien bang block dong tren tuyen tang ham; keo Rong cua ong, thay co bang block tinh goc lech, tra ve mau, quat vong tron cua ban ve cu
# dai = (1398 + 300 qua mieng - 400) + (2682 - 800) + (1613 - 400) + 5004 + (2460 - 100 nua quat) = 11757; keo doan 1 len 600: chan co 600, con 300 => 11057
$d23 = Chay 'hk7' (@('OSMODE', '0', 'THU_TT_DUNG', 'HKHAM', '_.ZOOM', '_E') +
  @('PCCC_TT_HK_TUYEN', 'W', '-500,19500', '10900,23000', '', '10475,22682', 'THU_TT_DUNG', 'HKKHOI') +                  # 5
  @('THU_TT_DUNG', 'HKRONG600', 'PCCC_TT_HK_TUYEN', '', 'THU_TT_DUNG', 'HKKHOI', 'THU_TT_DUNG', 'KIEMHK') +              # 1: Enter = tuyen da co
  @('THU_TT_DUNG', 'HKRONG500', 'PCCC_TT_HK_TUYEN', '', 'THU_TT_DUNG', 'HKKHOI') +                                       # 1
  @('THU_TT_DUNG', 'HKTHAY', 'PCCC_TT_HK_VE', '', 'THU_TT_DUNG', 'HKKHOI') +                                             # 1: Enter = chua co bang thi khong ve
  @('THU_TT_DUNG', 'HKTRA', 'PCCC_TT_HK_VE', '', 'THU_TT_DUNG', 'HKKHOI') +                                              # 1
  @('THU_TT_DUNG', 'HKCU', 'PCCC_TT_HK_TUYEN', '', 'THU_TT_DUNG', 'HKKHOI'))                                             # 1
$kh = DongThu $d23 'HKKHOI'; $kb = DongThu $d23 'KIEMHK'; $k = Dong $d23 'HUTKHOI_KQ'; $cau = DongThu $d23 'HKCAU'
if ($kh.Count -eq 6 -and $kb.Count -eq 1 -and $k.Count -eq 6 -and $cau.Count -eq 1) {
  $q = @($k | ForEach-Object { Kq $_ })
  Kiem ((Gan $q[0].h_can 203.76404 1e-6) -and $kh[0] -match 'HKKHOI HK_CO=2,HK_ONG=5,HK_QUAT=1,HK_VAN=1 dai=11\.757 co=0\.998,19\.800,1\.798,22\.882$') "HK7 tu tim ong ra 5 ong, 2 co, van, quat dung cho, cot ap khong doi" "$($kh[0]); $($k[0])"
  Kiem (@($q[1].co) -contains '600x200' -and $q[1].h_can -ne $q[0].h_can -and $kh[1] -match 'HK_CO=2,HK_CON=1,HK_ONG=5,.* dai=11\.057 ' -and $kb[0] -match ' nhan=5 tay=1 .* chu=\|600x200 ') "HK7 keo Rong ong len 600 roi quet lai: co, H doi theo, them con, nhan thanh co sua tay" "$($kh[1]); $($k[1]); $($kb[0])"
  Kiem (@($q[2].co) -contains '500x200' -and @($q[2].co) -notcontains '600x200') "HK7 keo lai con 500: lan keo sau thang nhan 600 dang giu" $k[2]
  $khung = @($kh | ForEach-Object { $_ -replace '^.* dai=', '' })
  Kiem ($cau[0] -match 'CO_CUA_TOI.* Rong, Kieu:' -and $kh[3] -match 'HKKHOI CO_CUA_TOI=2,HK_CON=1,' -and $khung[3] -eq $khung[2] -and $k[3] -eq $k[2]) "HK7 thay co bang block tinh: khit khung co mau, so khong doi, bao thieu tham so" "$($cau[0]); $($kh[2]); $($kh[3])"
  Kiem ($kh[4] -eq $kh[2] -and $k[4] -eq $k[2] -and (Test-Path "$T\ong_gio\ONG_GIO_CUA_TOI.dwg") -and (Test-Path "$T\ong_gio\ong_gio.json")) "HK7 tra ve mau: co cu tro lai, file nam o thu muc rieng" $kh[4]
  Kiem ($kh[5] -eq $kh[4] -and $k[5] -eq $k[4]) "HK7 quat vong tron cua ban ve cu: van doc duoc, doi thanh block tai cho" "$($kh[5]); $($k[5])"
} else { Kiem $false "HK7" "HKKHOI $($kh.Count), KIEMHK $($kb.Count), KQ $($k.Count), HKCAU $($cau.Count) (mong 6, 1, 6, 1)" }

# hk8: nhu hk7 luc dau, ban ve don vi met
$d24 = Chay 'hk8' (@('OSMODE', '0', 'THU_TT_DUNG', 'HKHAMM', '_.ZOOM', '_E') +
  @('PCCC_TT_HK_TUYEN', 'W', '-0.5,19.5', '10.9,23', '', '10.475,22.682', 'THU_TT_DUNG', 'HKKHOI') +                      # 5
  @('THU_TT_DUNG', 'HKRONG600', 'PCCC_TT_HK_TUYEN', '', 'THU_TT_DUNG', 'HKKHOI'))                                        # 1
$kh8 = DongThu $d24 'HKKHOI'; $k8 = Dong $d24 'HUTKHOI_KQ'
Kiem ($kh8.Count -eq 2 -and $k8.Count -eq 2 -and $kh8[0] -eq $kh[0] -and $kh8[1] -eq $kh[1] -and $k8[0] -eq $k[0] -and $k8[1] -eq $k[1]) "HK8 ban ve don vi met: block, so nhu ban ve mm" "$($kh8 -join ' / '); $($k8 -join ' / ')"

# hk31: ban ve met, SCALE 1,5 lan ong doan 1 (400 thanh 600): nhu hk7 keo Rong len 600
$d31 = Chay 'hk31' (@('OSMODE', '0', 'THU_TT_DUNG', 'HKHAMM', '_.ZOOM', '_E') +
  @('PCCC_TT_HK_TUYEN', 'W', '-0.5,19.5', '10.9,23', '', '10.475,22.682') +                                               # 5
  @('THU_TT_DUNG', 'HKPHONG', 'PCCC_TT_HK_TUYEN', '', 'THU_TT_DUNG', 'HKKHOI'))                                          # 1
$kh31 = DongThu $d31 'HKKHOI'; $k31 = Dong $d31 'HUTKHOI_KQ'
Kiem ($kh31.Count -eq 1 -and $k31.Count -eq 2 -and $kh31[0] -eq $kh[1] -and $k31[1] -eq $k[1]) "HK31 SCALE ong 1,5 lan: doc dung co dang thay" "$($kh31 -join ' / '); $($k31 -join ' / ')"

# hk32: thay quat bang block tinh goc lech, ong vao quat di len (quat phai xoay 90 do): quet lai quat van o dau ong; block da thay quat thi khong duoc thay te
$gioCu = $env:TKPCCC_ONG_GIO_DIR; $env:TKPCCC_ONG_GIO_DIR = "$T\ong_gio32"
$d32 = Chay 'hk32' (@('OSMODE', '0', 'THU_TT_DUNG', 'HK', 'THU_TT_DUNG', 'HKTHAYQ', '_.ZOOM', '_E') +
  @('PCCC_TT_HUTKHOI', '24000,6000', '', '24200,12600', 'PCCC_TT_HK_DEXUAT') +                                           # 3: kho, Enter, quat; 0
  @('PCCC_TT_HK_TUYEN', '', 'PCCC_TT_HK_TUYEN', '', 'THU_TT_DUNG', 'HKTHAYTE')) 'QUAT_CUA_TOI.*HK_QUAT'                  # 1, 1
$env:TKPCCC_ONG_GIO_DIR = $gioCu
$k32 = Dong $d32 'HUTKHOI_KQ'
Kiem ($k32.Count -eq 4 -and (Kq $k32[1]).h_can -gt 0 -and $k32[2] -eq $k32[1] -and $k32[3] -eq $k32[1]) "HK32 quat la block goc lech, xoay 90 do: khong nhay khoi dau ong" ($k32 -join ' / ')

# hk33: ban ve co san block la ten HK_CO: van ve, co cau bao RENAME
$d33 = Chay 'hk33' (@('OSMODE', '0', 'THU_TT_DUNG', 'HKHAM', 'THU_TT_DUNG', 'HKLA', '_.ZOOM', '_E') +
  @('PCCC_TT_HK_TUYEN', 'W', '-500,19500', '10900,23000', '', '10475,22682'))                                            # 5
$k33 = Dong $d33 'HUTKHOI_KQ'; $chu = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\hk33.out.txt"))
Kiem ($k33.Count -eq 1 -and $k33[0] -eq $k[0] -and $chu -match 'Block HK_CO trong b.n v[\s\S]*RENAME') "HK33 block la ten HK_CO: so khong doi, co bao doi ten" ($k33 -join ' / ')

# hk34: gop hanh lang vong co hanh lang ngang (hai lo, 236 m2), co nhanh cut (mot lo, 196 m2) bang Region that: moi thu tu manh deu ra mot vung
$d34 = Chay 'hk34' @('OSMODE', '0', 'THU_TT_DUNG', 'HKGOP')
$g34 = DongThu $d34 'HKGOP'
Kiem ($g34.Count -eq 2 -and @($g34 -match ' thu_tu=120 hong=0$').Count -eq 2) "HK34 hanh lang vong co nhanh vao giua: moi thu tu gop ra mot vung" ($g34 -join ' / ')

# hk9: tu dong tu vung, mot cua so hai mat bang ra hai he; chay lai (Enter = cua so cu) va thao tac spec ra cung so
'{"ops":[{"op":"hut_khoi","cua_so":[-2000,-5000,62000,12000]}]}' | Set-Content -Encoding ascii "$T\hk9.json"
$d25 = Chay 'hk9' (@('OSMODE', '0', 'THU_TT_DUNG', 'HKTD', '_.ZOOM', '_E') +
  @('PCCC_TT_HK_TUDONG', '-2000,-5000', '62000,12000', 'THU_TT_DUNG', 'KIEMHK') +                 # 2: hai goc
  @('PCCC_TT_HK_TUDONG', '', 'THU_TT_DUNG', 'KIEMHK') +                                         # 1: Enter = cua so lan truoc
  @('PCCC_SPEC', "$T\hk9.json", 'THU_TT_DUNG', 'KIEMHK') +                                      # 1
  @('PCCC_TT_HK_THAYBLOCK', 'HK_CO', 'Mau') +                                                   # 2
  @('THU_TT_DUNG', 'HKRONG700', 'PCCC_TT_HK_TUDONG', '', 'THU_TT_DUNG', 'KIEMHK', '_.ZOOM', '_E')) # 1
$td = Dong $d25 'HK_TUDONG'; $kb = DongThu $d25 'KIEMHK'; $tb = Dong $d25 'HK_BLOCK'
if ($td.Count -eq 3 -and $kb.Count -eq 4 -and (Test-Path "$T\hk9.kq.json")) {
  function Gon9($o) { (@($o.he | Select-Object ten, q, h, kw, so_vung, so_mieng, co, ket_luan, canh_bao) + @($o.vung) + @($o.khong_hut) | ConvertTo-Json -Depth 6 -Compress) }
  $a = Kq $td[0]; $b = Kq $td[1]; $s = Get-Content -Raw -Encoding UTF8 "$T\hk9.kq.json" | ConvertFrom-Json; $c = @($s.doc)[0]
  Kiem ((@($a.he | ForEach-Object { $_.ten }) -join ',') -eq 'HK-T1-P,HK-T2-HL' -and @($a.he | Where-Object { $_.q -gt 0 -and $_.h -gt 0 -and $_.so_mieng -gt 0 }).Count -eq 2) "HK9 hai mat bang ra hai he, du Q, H, mieng" $td[0]
  Kiem (@($a.vung).Count -eq 2 -and (Gan $a.vung[0].a 200 0.01) -and (Gan $a.vung[1].a 100 0.03) -and @($a.khong_hut).Count -eq 2) "HK9 hanh lang vong mot vung 100 m2, hai phong ngu khong hut" ($a.vung | ConvertTo-Json -Compress)
  Kiem (@($a.he | Where-Object { (Test-Path $_.html) -and (Test-Path $_.xlsx) }).Count -eq 2) "HK9 moi he co thuyet minh, Excel" (@($a.he | ForEach-Object { $_.html }) -join ', ')
  Kiem ($kb[0] -match ' x=-2000 y=34\d\d\d ') "HK9 bang ne chu co san duoi cua so, ne nhan louver ben phai: len tren" $kb[0]
  Kiem ((Gon9 $b) -eq (Gon9 $a) -and $kb[1] -eq $kb[0]) "HK9 chay lai cung cua so: so y cu, khong nhan doi hinh" "$($kb[0]) / $($kb[1])"
  Kiem ($s.ok -and -not $s.loi -and (Gon9 $c) -eq (Gon9 $b) -and $kb[2] -eq $kb[0]) "HK9 spec hut_khoi ra cung so voi lenh" "$(Gon9 $c)"
  Kiem ($tb.Count -eq 1 -and $tb[0] -match 'vai=HK_CO ve_lai=2$') "HK9 tra ve mau: ve lai ca hai he" "$($tb -join '')"
  $d = Kq $td[2]; $sua = @(0, 1 | Where-Object { $d.he[$_].h -ne $a.he[$_].h })
  Kiem ($sua.Count -eq 1 -and $kb[3] -match ' tay=1 ' -and "$($d.he[$sua[0]].canh_bao)" -match 's.a tay' -and "$($d.he[1 - $sua[0]].canh_bao)" -notmatch 's.a tay') "HK9 keo Rong mot ong roi chay lai tu dong: he do giu co da sua, H doi theo; he kia nhu cu" "$($kb[3]); $($td[2])"
} else { Kiem $false "HK9" "HK_TUDONG $($td.Count), KIEMHK $($kb.Count) (mong 3, 4), kq.json $(Test-Path "$T\hk9.kq.json")" }

# KIEMHE: "<ten he>=quat/mieng/tuyen/phu/bang@x,y"; TONG = bang tong hop
function He([string]$d, [string]$ten) { if ($d -match " $([regex]::Escape($ten))=(\d+)/(\d+)/(\d+)/(\d+)/(\d+)(?:@(-?\d+),(-?\d+))?(?=[ @])") { $Matches[1..7] } else { @() } }
function Dem([string]$d, [string]$ten) { (He $d $ten | Select-Object -First 5) -join '/' }
function TenHe([string]$d) { @((Kq $d).he | ForEach-Object { $_.ten }) -join ',' }
$trai = @('-2000,-5000', '30000,12000'); $tren = @('-2000,75000', '30000,92000'); $ca = @('-2000,-5000', '62000,12000')
$TH = 'HK-TONG-HOP'

# hk10: COPY mat bang da co he len 80 m; quet ban sao, quet ban goc, quet trum ca hai
$d26 = Chay 'hk10' (@('OSMODE', '0', 'THU_TT_DUNG', 'HKTD', '_.ZOOM', '_E', 'PCCC_TT_HK_TUDONG') + $trai + @('THU_TT_DUNG', 'HKCOPY', '_.ZOOM', '_E', 'THU_TT_DUNG', 'KIEMHE') + # 2
  @('PCCC_TT_HK_TUDONG') + $tren + @('THU_TT_DUNG', 'KIEMHE') +                                 # 2: ban sao
  @('PCCC_TT_HK_TUDONG') + $trai + @('THU_TT_DUNG', 'KIEMHE') +                                 # 2: ban goc
  @('PCCC_TT_HK_TUDONG', '-2000,-5000', '30000,92000', 'THU_TT_DUNG', 'KIEMHE'))                # 2: trum ca hai
$td = Dong $d26 'HK_TUDONG'; $k = DongThu $d26 'KIEMHE'
if ($td.Count -eq 4 -and $k.Count -eq 4) {
  $goc = He $k[0] 'HK-T1-P'; $a = He $k[1] 'HK-T1-P'; $b = He $k[1] 'HK-T1-P-2'; $q = @($td | ForEach-Object { Kq $_ })
  Kiem ($goc[0] -eq '2' -and $goc[4] -eq '4' -and (TenHe $td[1]) -eq 'HK-T1-P-2' -and ($a -join ' ') -eq ($b[0..5] -join ' ') + " $($a[6])" -and $a[0] -eq '1' -and $a[4] -eq '2' -and [int]$b[6] - [int]$a[6] -eq 80000) "HK10 quet ban sao: doi ten rieng, ban goc con nguyen, hai he nhu nhau cach 80 m" "$($k[0]) / $($k[1])"
  Kiem ((Gan $q[1].he[0].h $q[0].he[0].h 1e-3) -and $q[1].he[0].q -eq $q[0].he[0].q -and "$($q[1].he[0].canh_bao)" -notmatch 's.a tay' -and "$($q[1].luu_y)" -match 'HK-T1-P-2') "HK10 ban sao: Q, H nhu ban goc, khong bi coi la sua tay, co cau bao doi ten" $td[1]
  Kiem ((TenHe $td[2]) -eq 'HK-T1-P' -and (Dem $k[2] 'HK-T1-P') -eq (Dem $k[1] 'HK-T1-P') -and (Dem $k[2] 'HK-T1-P-2') -eq (Dem $k[1] 'HK-T1-P-2') -and $q[2].he[0].h -eq $q[0].he[0].h) "HK10 quet lai ban goc: dung ten cu, khong them hinh" $k[2]
  Kiem ((TenHe $td[3]) -eq 'HK-T1-P,HK-T1-P-2' -and (He $k[3] 'HK-T1-P')[0] -eq '1' -and (He $k[3] 'HK-T1-P-2')[0] -eq '1' -and (He $k[3] $TH)[4] -eq '1') "HK10 cua so trum ca hai: hai he, mot bang tong hop" "$($td[3]); $($k[3])"
} else { Kiem $false "HK10" "HK_TUDONG $($td.Count), KIEMHE $($k.Count) (mong 4, 4)" }

# hk11: COPY roi quet trum ngay; hk12: COPY roi chay lai dung cua so cu (ban goc)
$d27 = Chay 'hk11' (@('OSMODE', '0', 'THU_TT_DUNG', 'HKTD', '_.ZOOM', '_E', 'PCCC_TT_HK_TUDONG') + $trai + @('THU_TT_DUNG', 'HKCOPY', '_.ZOOM', '_E') + # 2
  @('PCCC_TT_HK_TUDONG', '-2000,-5000', '30000,92000', 'THU_TT_DUNG', 'KIEMHE'))                # 2
$td = Dong $d27 'HK_TUDONG'; $k = DongThu $d27 'KIEMHE'
Kiem ($td.Count -eq 2 -and $k.Count -eq 1 -and (TenHe $td[1]) -eq 'HK-T1-P,HK-T1.2-P' -and @((Kq $td[1]).he | Where-Object { $_.h -gt 0 }).Count -eq 2 -and (Dem $k[0] 'HK-T1-P') -match '^1/.*/2$' -and (Dem $k[0] 'HK-T1-P') -eq (Dem $k[0] 'HK-T1.2-P')) "HK11 quet trum goc va ban sao trung ten: tach thanh hai he, deu co H" "$($td[-1]); $($k -join '')"
$d28 = Chay 'hk12' (@('OSMODE', '0', 'THU_TT_DUNG', 'HKTD', '_.ZOOM', '_E', 'PCCC_TT_HK_TUDONG') + $trai + @('THU_TT_DUNG', 'HKCOPY', '_.ZOOM', '_E') + # 2
  @('PCCC_TT_HK_TUDONG', '', 'THU_TT_DUNG', 'KIEMHE'))                                          # 1: Enter
$td = Dong $d28 'HK_TUDONG'; $k = DongThu $d28 'KIEMHE'
Kiem ($td.Count -eq 2 -and $k.Count -eq 1 -and (TenHe $td[1]) -eq 'HK-T1-P-2' -and (Kq $td[1]).he[0].h -eq (Kq $td[0]).he[0].h -and (Dem $k[0] 'HK-T1-P') -match '^1/.*/2$' -and (Dem $k[0] 'HK-T1-P') -eq (Dem $k[0] 'HK-T1-P-2') -and [int](He $k[0] 'HK-T1-P')[6] -gt 70000) "HK12 quet lai ban goc sau khi copy: ban goc doi ten, ban sao khong bi dung" "$($td[-1]); $($k -join '')"

# hk13: khong doc duoc ten mat bang, quet lai chi mat bang phai; bam lai hai goc lech 50 mm giu so go; sua Ten vung; dat cua spec; ban ve khac
'{"ops":[{"op":"hut_khoi","cua_so":[-2000,-5000,62000,12000],"dat":{"HK_LX":50,"HK_V":null,"HK_CAO":""}}]}' | Set-Content -Encoding ascii "$T\hk13.json"
Copy-Item "$T\hk13.json" "$T\hk13b.json"
$d29 = Chay 'hk13' (@('OSMODE', '0', 'THU_TT_DUNG', 'HKTD', 'THU_TT_DUNG', 'HKBOTEN', '_.ZOOM', '_E', 'PCCC_TT_HK_TUDONG') + $ca + @('THU_TT_DUNG', 'KIEMHE') + # 2
  @('PCCC_TT_HK_TUDONG', '38000,-5000', '62000,12000', 'THU_TT_DUNG', 'KIEMHE') +               # 2: chi mat bang phai
  @('PCCC_TT_HK_TUDONG') + $ca + @('THU_TT_DUNG', 'HKGO', 'THU_TT_DUNG', 'HKTEN3', 'PCCC_TT_HK_TUDONG', '-2050,-5050', '62050,12050', 'THU_TT_DUNG', 'KIEMHE') + # 2, 2
  @('PCCC_SPEC', "$T\hk13.json", 'PCCC_TT_HK_TUDONG', '') +                                     # 1, 1
  @('PCCC_TT_HK_VE', '', 'THU_TT_DUNG', 'HKTHEM', 'THU_TT_DUNG', 'HKGOTEN', 'PCCC_TT_HK_TUDONG', '', 'THU_TT_DUNG', 'KIEMHE') + # 1, 1
  @('THU_TT_DUNG', 'HKKHAC', 'PCCC_SPEC', "$T\hk13b.json", 'THU_TT_DUNG', 'KIEMHE'))            # 1
$td = Dong $d29 'HK_TUDONG'; $k = DongThu $d29 'KIEMHE'
if ($td.Count -eq 6 -and $k.Count -eq 5 -and (Test-Path "$T\hk13.kq.json") -and (Test-Path "$T\hk13b.kq.json")) {
  $chu = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\hk13.out.txt"))
  $q = @($td | ForEach-Object { Kq $_ }); $s = Get-Content -Raw -Encoding UTF8 "$T\hk13.kq.json" | ConvertFrom-Json; $sd = @($s.doc)[0]; $s2 = Get-Content -Raw -Encoding UTF8 "$T\hk13b.kq.json" | ConvertFrom-Json
  Kiem ((TenHe $td[0]) -eq 'HK-T1-P,HK-T2-HL' -and (TenHe $td[1]) -eq 'HK-T2-HL' -and (Dem $k[1] 'HK-T2-HL') -eq (Dem $k[0] 'HK-T2-HL') -and (Dem $k[1] 'HK-T1-P') -eq (Dem $k[0] 'HK-T1-P') -and $k[1] -notmatch 'HK-T1-HL') "HK13 chi quet mat bang phai: dung lai he dang nam o do, khong ve chong" "$($k[0]) / $($k[1])"
  $go = $q[3].he[0]
  Kiem ($go.h -gt $q[2].he[0].h -and "$($q[3].go)" -match 'HK-T1-P: HK_LX = 30' -and (He $k[2] $TH)[4] -eq '1' -and (Dem $k[2] 'HK-T1-P') -eq (Dem $k[0] 'HK-T1-P')) "HK13 sua o Ten he, bam lai hai goc lech 50 mm: so go con, mot bang tong hop, khong them hinh" "$($q[2].he[0].h) -> $($go.h); $($k[2])"
  Kiem ($s.ok -and $sd.he[0].h -gt $go.h -and "$($sd.go)" -match 'HK_LX = 50 \(dat\)' -and "$($sd.go)" -notmatch 'HK_V |HK_CAO') "HK13 spec dat: thang so go trong luot do, tri null va rong bo qua, ke o dang khac mac dinh" ($sd.go -join '; ')
  Kiem ($q[4].he[0].h -eq $go.h -and "$($q[4].go)" -notmatch 'dat\)') "HK13 luot sau: het dat, so nguoi dung go tro lai" "$($q[4].he[0].h); $($q[4].go -join '; ')"
  Kiem ($chu -match 'B.ng T.NG H.P H.T KH.I tr.n b.n v. c.n s. c. c.a HK-T1-P') "HK13 ve lai mot he bang lenh tay: nhac bang tong hop con so cu" 'khong co cau nhac'
  Kiem ((TenHe $td[5]) -eq 'HK-T2-HL' -and "$($q[5].khong_hut) $($q[5].vung | ForEach-Object { $_.ten })" -match 'NG. L.N' -and $k[3] -notmatch ' HK-T1-P=') "HK13 sua o Ten vung thanh phong ngu: xep loai theo ten do, he cu duoc go" "$($td[5]); $($k[3])"
  Kiem ("$($q[1].luu_y)" -match 'B.ng t.ng h.p m.i.*HK-T1-P' -and "$($q[5].luu_y)" -match 'xo. h. HK-T1-P .*= 30') "HK13 bang moi mat dong cua he ngoai cua so, he bi xoa con so go: deu bao" "$($q[1].luu_y -join ' | ') // $($q[5].luu_y -join ' | ')"
  Kiem ("$($q[5].luu_y)" -match 'd.ng \d+ v.ng c. s.n' -and "$($q[5].luu_y)" -match 'KHO S.CH') "HK13 vung co san: bao so vung, ten phong ngoai moi vung" ($q[5].luu_y -join ' | ')
  Kiem (-not $s2.ok -and "$($s2.loi[0].ly_do)" -match 'khac\.dwg' -and ($k[4] -replace ' phien=.*') -eq ($k[3] -replace ' phien=.*')) "HK13 phien giu so go cua ban ve khac: spec bao loi, khong ve" "$($s2.loi[0].ly_do)"
} else { Kiem $false "HK13" "HK_TUDONG $($td.Count), KIEMHE $($k.Count) (mong 6, 5)" }

# hk14: dung nhu Esc o he thu hai: ban ve (ca vung, layer) va phien nhu truoc luot
$d30 = Chay 'hk14' (@('OSMODE', '0', 'THU_TT_DUNG', 'HKTD', '_.ZOOM', '_E', 'THU_TT_DUNG', 'KIEMHE', 'THU_TT_DUNG', 'HKDUNG', 'PCCC_TT_HK_TUDONG') + $ca + @('THU_TT_DUNG', 'KIEMHE') + # 2
  @('THU_TT_DUNG', 'HKTHOI', 'PCCC_TT_HK_TUDONG') + $ca + @('THU_TT_DUNG', 'KIEMHE') +          # 2: chua xong luot nao nen chua co cua so cu
  @('THU_TT_DUNG', 'HKGO', 'THU_TT_DUNG', 'KIEMHE', 'THU_TT_DUNG', 'HKDUNG', 'PCCC_TT_HK_TUDONG', '', 'THU_TT_DUNG', 'KIEMHE') + # 1
  @('THU_TT_DUNG', 'HKTHOI', 'PCCC_TT_HK_TUDONG', '', 'THU_TT_DUNG', 'KIEMHE') +                # 1
  @('THU_TT_DUNG', 'HKTENTD', 'PCCC_TT_HK_TUYEN', '', 'THU_TT_DUNG', 'HKMOTD', 'THU_TT_DUNG', 'KIEMHE', 'PCCC_TT_HK_TUYEN', '', 'THU_TT_DUNG', 'KIEMHE') + # go Ten he kia, bam 3; chon lai he cu; bam 3
  @('THU_TT_DUNG', 'HKQUATXA', 'PCCC_TT_HK_DEXUAT', 'Khong', 'THU_TT_DUNG', 'KIEMHE')) 'Esc, b.n v. kh.ng ..i' # keo quat 40 m roi De xuat, giu tuyen cu
$td = Dong $d30 'HK_TUDONG'; $k = DongThu $d30 'KIEMHE'
$ph = @($k | ForEach-Object { $_ -replace '^.* phien=', '' })
Kiem ($td.Count -eq 2 -and $k.Count -eq 9 -and $k[1] -eq $k[0] -and $k[0] -match ' vung=0 ' -and (TenHe $td[0]) -eq 'HK-T1-P,HK-T2-HL') "HK14 Esc o he thu hai, ban ve trong: khong con vung, layer, he nao; chay lai duoc" ($k -join ' / ')
Kiem ($k.Count -eq 9 -and $ph[5] -match '^HK-T1-P:\d' -and $ph[6] -match '^HK-T1-P:NaN:' -and $ph[7] -eq $ph[5] -and "$(DongThu $d30 'MOHE')" -match 'l. c.a h. HK-T2-HL, b.m Qu.t l.i tuy.n r.i Enter') "HK14 go Ten he kia roi bam 3, chon lai he cu: chan, noi tuyen cua he nao; bam 3 thi dung lai" ((DongThu $d30 'MOHE') + $ph -join ' / ')
Kiem ($k.Count -eq 9 -and ($ph[8] -split ':')[1] -ne ($ph[5] -split ':')[1]) "HK14 keo quat roi De xuat, giu tuyen cu: so theo ban ve vua keo" ($ph -join ' / ')
Kiem ($k.Count -eq 9 -and $k[4] -eq $k[3] -and $k[3] -ne $k[2] -and "$((Kq $td[-1]).go)" -match 'HK-T1-P: HK_LX = 30') "HK14 Esc khi da co he: ban ve, so tren trang, so vua go y nhu truoc luot" ($k -join ' / ')
# hk16: hai cua so chom mep; he co san khong do phien nay ve; quat keo ra xa; ranh doi thi so go cua vung roi; phong doi loai thi he cu, so go di theo
'{"ops":[{"op":"hut_khoi","cua_so":[38000,-5000,62000,12000],"dat":{"HK_NHA":1}}]}' | Set-Content -Encoding ascii "$T\hk16.json"
Copy-Item "$T\hk16.json" "$T\hk16b.json"
$c1 = @('PCCC_TT_HK_TUDONG', '-2000,-5000', '39000,12000'); $c2 = @('PCCC_TT_HK_TUDONG', '38000,-5000', '62000,12000')
$d32 = Chay 'hk16' (@('OSMODE', '0', 'THU_TT_DUNG', 'HKTD', '_.ZOOM', '_E') + $c1 + $c2 + @('THU_TT_DUNG', 'KIEMHE') + # luot 0, 1; dem 0
  @('THU_TT_DUNG', 'HKQUEN', 'PCCC_SPEC', "$T\hk16.json", 'THU_TT_DUNG', 'KIEMHE') + $c2 + @('PCCC_SPEC', "$T\hk16b.json", 'THU_TT_DUNG', 'KIEMHE') + # luot 2; dem 1, 2
  $c1 + @('THU_TT_DUNG', 'HKQUATXA', '_.ZOOM', '_E') + $c1 + $c1 + @('THU_TT_DUNG', 'KIEMHE') + # luot 3, 4, 5; dem 3
  @('THU_TT_DUNG', 'HKGOTEN', 'THU_TT_DUNG', 'HKRANH') + $c1 + @('THU_TT_DUNG', 'HKGO', 'THU_TT_DUNG', 'HKGOKHO') + $c1 + @('THU_TT_DUNG', 'KIEMHE')) # luot 6, 7; dem 4
$td = Dong $d32 'HK_TUDONG'; $k = DongThu $d32 'KIEMHE'
if ($td.Count -eq 8 -and $k.Count -eq 5 -and (Test-Path "$T\hk16.kq.json") -and (Test-Path "$T\hk16b.kq.json")) {
  $q = @($td | ForEach-Object { Kq $_ }); $s = @((Get-Content -Raw -Encoding UTF8 "$T\hk16.kq.json" | ConvertFrom-Json).doc)[0]; $s2 = @((Get-Content -Raw -Encoding UTF8 "$T\hk16b.kq.json" | ConvertFrom-Json).doc)[0]
  Kiem ((He $k[0] $TH)[4] -eq '2' -and (He $k[0] 'HK-T1-P')[0] -eq '1' -and (He $k[0] 'HK-T2-HL')[0] -eq '1') "HK16 hai cua so chom mep 1 m: moi ben mot bang tong hop" $k[0]
  Kiem (@($s.he).Count -eq 0 -and "$($s.luu_y)" -match 'HK-T2-HL c. s.n tr.n b.n v.' -and (Dem $k[1] 'HK-T2-HL') -eq (Dem $k[0] 'HK-T2-HL') -and (He $k[1] $TH)[4] -eq '2') "HK16 he khong do phien nay ve: khong xoa, co bao" "$($k[1]); $($s.luu_y -join ' | ')"
  Kiem ((TenHe $td[2]) -eq 'HK-T2-HL' -and "$($s2.luu_y)" -match 'xo. h. HK-T2-HL' -and $k[2] -notmatch 'HK-T2-HL=' -and (He $k[2] $TH)[4] -eq '1') "HK16 he cua luot truoc het phai hut: xoa ca he lan bang tong hop" "$($k[2]); $($s2.luu_y -join ' | ')"
  $xa = He $k[3] 'HK-T1-P'
  Kiem ((TenHe $td[4]) -eq 'HK-T1-P' -and (TenHe $td[5]) -eq 'HK-T1-P' -and $xa[0] -eq '1' -and [int]$xa[6] -lt -25000 -and $k[3] -notmatch 'HK-T1-P-2' -and $q[5].he[0].h -eq $q[4].he[0].h -and $q[4].he[0].h -gt $q[3].he[0].h) "HK16 quat keo ra ngoai cua so tren 15 m: van la he do, giu quat" "$($k[3]); $($q[3].he[0].h) $($q[4].he[0].h) $($q[5].he[0].h)"
  Kiem ("$($q[6].luu_y)" -match '200 m. .*NG. L.N' -and (TenHe $td[6]) -eq 'HK-T1-P' -and (Gan $q[6].vung[0].a 170 0.01)) "HK16 keo ranh vung: ke so go bi bo" ($q[6].luu_y -join ' | ')
  Kiem ((TenHe $td[7]) -eq 'HK-T1-P' -and "$($q[7].go)" -match 'HK-T1-P: HK_LX = 30' -and $q[7].vung[0].ten -eq 'KHO' -and (He $k[4] 'HK-T1-P')[6] -eq $xa[6] -and $k[4] -notmatch 'HK-T1-K=') "HK16 phong doi loai: he cu, quat da keo, so da go di theo" "$($k[4]); $($q[7].go -join '; ')"
} else { Kiem $false "HK16" "HK_TUDONG $($td.Count), KIEMHE $($k.Count) (mong 8, 5)" }
# hk15: ten mat bang khong so tang, day tang, dau phun chi o mot phong, phong hai chu ten, cho de xe ten la, chu TCVN3
# so tang nha = 15: tang 3 len mai 13 x 3,6 + 2 = 48,8 m; tang dien hinh coi la tang 2: 14 x 3,6 + 2 = 52,4 m
# doc tu file kq.json: JSON o day dai, accoreconsole nuot dong nay trong log
'{"ops":[{"op":"hut_khoi","cua_so":[-2000,-5000,100000,12000]}]}' | Set-Content -Encoding ascii "$T\hk15.json"
$d31 = Chay 'hk15' @('OSMODE', '0', 'THU_TT_DUNG', 'HKTD2', '_.ZOOM', '_E', 'PCCC_SPEC', "$T\hk15.json")
$kq15 = $(if (Test-Path "$T\hk15.kq.json") { Get-Content -Raw -Encoding UTF8 "$T\hk15.kq.json" } else { '{}' }); $a = @(($kq15 | ConvertFrom-Json).doc)[0]
if ($a) {
  $luuY = "$($a.luu_y)"
  Kiem ((@($a.he | ForEach-Object { $_.ten }) -join ',') -eq 'HK-T1-P,HK-DIEN-HINH-P,HK-T3-G' -and @($a.he | Where-Object { $_.q -gt 0 -and $_.h -gt 0 -and $_.so_vung -eq 1 }).Count -eq 3) "HK15 mat bang khong so tang khong nhap vao tang co so" $kq15
  Kiem ($luuY -match 'DIEN-HINH: ' -and $luuY -match '3-15" .* 13 t.ng' -and "$($a.he[2].canh_bao)" -match '48,8 m' -and "$($a.he[1].canh_bao)" -match '52,4 m') "HK15 tang 3-15: ong dung theo tang 3 nha 15 tang, noi ro 13 tang" "$luuY / $($a.he[2].canh_bao)"
  $st = @($a.vung | Where-Object { $_.tang -eq 1 -and $_.hut -eq 1 })
  Kiem (@($a.khong_hut).Count -eq 1 -and $a.khong_hut[0] -match 'TR..NG$' -and $st.Count -eq 1 -and $st[0].dieu -match 'D\.2 g$') "HK15 chi phong co dau phun duoc mien D.3 a" $kq15
  Kiem ($st.Count -eq 1 -and $st[0].ten -match '^SI.U TH' -and $st[0].xem_lai -match 'S.NH ..N') "HK15 hai chu ten: lay chu phai hut, ke chu con lai" ($st | ConvertTo-Json -Compress)
  $xe = @($a.vung | Where-Object { $_.tang -eq 3 })
  Kiem ($xe.Count -eq 2 -and @($xe | Where-Object { $_.dieu -match 'D\.2 h$' -and $_.hut -eq 1 }).Count -eq 1 -and @($xe | Where-Object { $_.xem_lai -match 'TCVN3' }).Count -eq 1 -and $luuY -match 'TCVN3') "HK15 khu dau xe phai hut, chu TCVN3 co bao" ($xe | ConvertTo-Json -Compress)
  Kiem ($luuY -match 'T3: c. t.n [^:]*: KHO ') "HK15 ten nam ngoai moi vung thi co bao" $luuY
} else { Kiem $false "HK15" $kq15 }
# hk35: hanh lang ngang 2 m noi thang goc voi hanh lang vong, o mo khong cua: mot vung 110 m2, mot he; hk36: y vay, hai o mo co cua: vong va ngang de rieng
$d35 = Chay 'hk35' @('OSMODE', '0', 'THU_TT_DUNG', 'HKNGANG', '_.ZOOM', '_E', 'PCCC_TT_HK_TUDONG', '-2000,-5000', '22000,12000')   # 2: hai goc
$d36 = Chay 'hk36' @('OSMODE', '0', 'THU_TT_DUNG', 'HKNGANGC', '_.ZOOM', '_E', 'PCCC_TT_HK_TUDONG', '-2000,-5000', '22000,12000')
$d37 = Chay 'hk37' @('OSMODE', '0', 'THU_TT_DUNG', 'HKNGANGN', '_.ZOOM', '_E', 'PCCC_TT_HK_TUDONG', '-2000,-5000', '22000,12000')   # o mo chi co mot net chan ngang (cua cuon)
$t37 = @(Dong $d37 'HK_TUDONG' | ForEach-Object { Kq $_ })
Kiem ($t37.Count -eq 1 -and @(@($t37[0].vung) | Where-Object { Gan $_.a 100 0.003 }).Count -eq 1 -and @(@($t37[0].vung) | Where-Object { Gan $_.a 9.2 0.01 }).Count -eq 1 -and "$($t37[0].luu_y)" -match 'khe h.p . \S+; \S+: ' -and "$($t37[0].luu_y)" -notmatch '\D m. . \d') "HK37 o mo co mot net chan ngang: de rieng hai vung, co bao cho ngo" "$($d37 -join '')"
# hk38: dau trai hanh lang la cua thoat nan thi quat sang dau phai; tang 2 hai dau la cua so, cot det, giua mat ngoai co thang (47..53 m) thi quat o mat ngoai, cach thang 0,5 m;
# tang 3 chi con mang tuong 0,6 m thi quat quay canh thap 400 doc tuong
$d38 = Chay 'hk38' @('OSMODE', '0', 'THU_TT_DUNG', 'HKCUA', '_.ZOOM', '_E', 'PCCC_TT_HK_TUDONG', '-2000,-5000', '62000,12000', 'THU_TT_DUNG', 'KIEMHE',   # 2: hai goc
  'PCCC_TT_HK_TUDONG', '78000,-5000', '102000,12000', 'THU_TT_DUNG', 'KIEMHE',
  'THU_TT_DUNG', 'HKQUATT360', 'PCCC_TT_HK_TUYEN', '', 'THU_TT_DUNG', 'KIEMHE', 'THU_TT_DUNG', 'HKQUATT3-460', 'PCCC_TT_HK_DEXUAT', 'Khong', 'PCCC_TT_HK_TUYEN', '', 'THU_TT_DUNG', 'KIEMHE',
  'THU_TT_DUNG', 'HKQUATT3400', 'THU_TT_DUNG', 'HKQUATT3X200', 'PCCC_TT_HK_TUDONG', '', 'THU_TT_DUNG', 'KIEMHE',
  'THU_TT_DUNG', 'HKQUATT3-1500', 'PCCC_TT_HK_TUDONG', '', 'THU_TT_DUNG', 'KIEMHE', 'THU_TT_DUNG', 'HKQUATT3-100', 'PCCC_TT_HK_TUYEN', '')   # keo quat 60 mm, roi 400 mm ra khoi mang tuong; keo ra mat ngoai tuong 200 mm, roi 1,5 m doc tuong, chay lai tu dong. Tang 3 rieng: dong JSON ba he dai qua thi console nuot dong sau
$k = DongThu $d38 'KIEMHE'; $k38 = "$($k[0])"; $a = He $k38 'HK-T1-HL'; $b = He $k38 'HK-T2-HL'
Kiem ($a.Count -eq 7 -and [int]$a[5] -gt 19900 -and $b.Count -eq 7 -and [int]$b[6] -eq 0 -and (([int]$b[5] -ge 40450 -and [int]$b[5] -le 46550) -or ([int]$b[5] -ge 53450 -and [int]$b[5] -le 59550))) "HK38 quat ne cua thoat nan, cua so, cot det, thang ngoai nha" "$k38 $($d38 -join '')"
$k38 = "$($k[1])"; $c = He $k38 'HK-T3-HL'
Kiem ($c.Count -eq 7 -and [int]$c[5] -eq 100000 -and [Math]::Abs([int]$c[6] - 4300) -le 50 -and $k38 -match 'HK-T3-HL:400x1050(,|$)' -and $k38 -match 'HK-T2-HL:1050x400(,|$)') "HK38 mang tuong 0,6 m: quat quay canh 400 doc tuong; tuong rong thi khong quay" "$k38"
$q38 = Dong $d38 'HUTKHOI_KQ'
$out38 = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\hk38.out.txt"))
Kiem ($k.Count -eq 6 -and "$($k[2])" -match 'HK-T3-HL:400x1050(,|$)' -and "$($k[3])" -match 'HK-T3-HL:1050x400(,|$)' -and [regex]::Matches($out38, '\[TKPCCC\] Qu.t .. k.o kh.i m.ng t..ng').Count -eq 2 -and $q38.Count -eq 4 -and $q38[2] -eq $q38[1] -and (Kq $q38[1]).h_can -gt 0) "HK38 keo quat doc mang tuong: van quay dung; keo ra khoi mang: co nhac, bam De xuat roi tra loi Khong cung nhac va ra dung so cua Quet lai tuyen" "$($k -join ' ## ') $($q38 -join ' ## ')"
Kiem ($k.Count -eq 6 -and "$($k[4])" -match 'HK-T3-HL=\S+@100200,43\d\d ' -and "$($k[4])" -match 'HK-T3-HL:400x1050(,|$)' -and "$($k[5])" -match 'HK-T3-HL:1050x400(,|$)' -and [regex]::Matches($out38, 'm.y kh.ng th.y m.ng t..ng ngo.i ..c n.o').Count -ge 1) "HK38 keo quat lech khoi mat tuong 0,2 m roi chay lai: van do duoc mang tuong; keo toi cho khong co mang tuong: co nhac chua kiem" "$($k -join ' ## ')"
Kiem ([regex]::Matches($out38, '\[TKPCCC\] Lo.i nh. m.y l.y m.c ..nh').Count -eq 8 -and [regex]::Matches($out38, '\[TKPCCC\] Qu.t .. d.i kh.i ch. c.a l..t').Count -eq 1) "HK38 quet lai tuyen: luu y cua luot tu dong van con (4 luot tu dong, 3 lan quet lai, 1 lan tra loi Khong); quat khong gan tuong ma doi: co nhac" "$([regex]::Matches($out38, '\[TKPCCC\] Lo.i nh. m.y l.y m.c ..nh').Count)"
$t35 = Dong $d35 'HK_TUDONG'; $t36 = Dong $d36 'HK_TUDONG'
if ($t35.Count -eq 1 -and $t36.Count -eq 1) {
  $a = Kq $t35[0]; $b = Kq $t36[0]
  Kiem (@($a.vung).Count -eq 1 -and @($a.he).Count -eq 1 -and (Gan $a.vung[0].a 110 0.003) -and @($a.khong_hut).Count -eq 2 -and "$($a.luu_y)" -match 'm. kh.ng c. c.a, b.t \d+ v.ng') "HK35 hanh lang ngang qua o mo khong cua: mot vung 110 m2, mot he" $t35[0]
  Kiem (@(@($b.vung) | Where-Object { Gan $_.a 100 0.003 }).Count -eq 1 -and (@($b.vung).Count + @($b.khong_hut).Count) -eq 4) "HK36 o mo co cua hai canh: hanh lang vong 100 m2 va khuc ngang de rieng" $t36[0]
} else { Kiem $false "HK35, HK36" "HK_TUDONG $($t35.Count), $($t36.Count) (mong 1, 1)" }
}
# ===== mp: nen mo phong cua 14, 17, 18 (QuetPhongTinh.cs, VeMoPhong.cs): hai tang cua HKCUA, thiet bi, tia, ve hai lan, anh PNG =====
if (Can 'mp') {
$d39 = Chay 'mp' @('OSMODE', '0', 'THU_TT_DUNG', 'MP', '_.ZOOM', '_E', 'THU_TT_DUNG', 'KIEMMP', '_.ZOOM', '_E')
$ta = DongThu $d39 'MPTANG'; $ph = DongThu $d39 'MPPHONG'; $cu = DongThu $d39 'MPCUA'; $tb = DongThu $d39 'MPTB'; $ti = DongThu $d39 'MPTIA'; $t3 = DongThu $d39 'MPTIA3'; $ve = DongThu $d39 'MPVE'; $an = DongThu $d39 'MPPNG'
if ($ta.Count -eq 6 -and $t3.Count -eq 1 -and $ti.Count -eq 1 -and $ve.Count -eq 2 -and $an.Count -eq 1) {
  $p1 = @($ph | Select-Object -First 7); $p2 = @($ph | Select-Object -Skip 7)       # lan quet sau thieu KHO (vung bi xoa)
  $t1 = @($p1 | Where-Object { $_ -match 'MPPHONG T1 ' }); $t2 = @($p1 | Where-Object { $_ -match 'MPPHONG T2 ' })
  Kiem ($t1.Count -eq 3 -and @($t1 | Where-Object { $_ -match ' a=76\.00 hl=0 ho=0\.0 .*PH.NG NG. ' }).Count -eq 2 -and @($t1 | Where-Object { $_ -match ' a=40\.00 hl=1 ho=0\.0 .*H.NH LANG$' }).Count -eq 1) "MP quet tang 1: hai phong ngu 76 m2, hanh lang 40 m2, ranh tua het vao tuong" ($t1 -join ' | ')
  Kiem ($t2.Count -eq 2 -and @($t2 | Where-Object { $_ -match ' hl=1 ' }).Count -eq 1) "MP quet tang 2: hanh lang va phong ngu 3" ($t2 -join ' | ')
  Kiem (@($cu | Where-Object { $_ -match 'MPCUA T1 loai=Cua rong=1\.20 canh=0\.60 mo=-1 .*chac=1 x=-0\.10 y=5\.00$' }).Count -eq 2) "MP cua hai canh 1,2 m dau hanh lang, canh 0,6 m, mo ra ngoai" ($cu -join ' | ')
  $tb1 = @($tb | Select-Object -First 4)
  Kiem ($ta[0] -match ' tb=4$' -and @($tb1 | Where-Object { $_ -match 'ma=BC_KHOI x=5\.00 y=1\.50 .*ngo=0' }).Count -eq 1 -and @($tb1 | Where-Object { $_ -match 'ma=DEN_SUCO x=15\.00 y=8\.00 .*ngo=0' }).Count -eq 1) "MP thiet bi: block da gan ma lay cho hinh ve, den trong block long, ban copy de bo" ($tb1 -join ' | ')
  Kiem (@($tb1 | Where-Object { $_ -match 'x=2\.00 y=3\.90 .* ngo=1' }).Count -eq 1) "MP den giua tuong: co ngo" ($tb1 -join ' | ')
  Kiem ($ti[0] -match 'den=1 hl=True p1=False p2=False giam=0;40;40;40$') "MP tia: hanh lang thay, phong ngu qua mot tuong, ra ngoai qua cua co net tuong suot tinh nhu tuong" $ti[0]
  $p3 = @($p1 | Where-Object { $_ -match 'MPPHONG T3 ' }); $iH = -1; for ($i = 0; $i -lt $p3.Count; $i++) { if ($p3[$i] -match ' a=30\.00 .*PH.NG H.P$') { $iH = $i } }
  Kiem ($p3.Count -eq 2 -and $iH -ge 0 -and @($cu | Where-Object { $_ -match "MPCUA T3 loai=Cua rong=1\.00 canh=1\.00 mo=$iH .*chac=1 x=85\.10 y=2\.50$" }).Count -eq 2 -and $t3[0] -match 'giam=20;40$') "MP tang 3: cua 1 m giua hai phong, mo vao phong hop; tia qua cua 20, qua tuong 40" "$($p3 -join ' | ') $($cu -join ' | ') $($t3[0])"
  $n1 = [int](Truong $ve[0] 've')
  Kiem ($n1 -gt 5 -and [int](Truong $ve[0] 'n') -eq $n1 -and [int](Truong $ve[0] 'solid') -gt 50 -and (Truong $ve[0] 'thu_tu') -eq '0') "MP ve: mang mau nam duoi cung" $ve[0]
  $so = DongThu $d39 'MPSO'
  Kiem ($so.Count -eq 1 -and [int](Truong $so[0] 'so') -ge 1 -and [double](Truong $so[0] 'gan') -ge 500) "MP so tren duong muc sat nhau cach nhau tu hai lan cao chu" ($so -join '')
  Kiem ($so.Count -eq 1 -and (Truong $so[0] 'mau') -eq '7;') "MP chu giai mau 7, khong theo mau hien hanh" ($so -join '')
  Kiem ($so.Count -eq 1 -and (Truong $so[0] 'bang') -eq '256') "MP bang ket qua theo mau layer, khong theo mau hien hanh" ($so -join '')
  $x1 = [double]((Truong $ve[0] 'cg') -split ',')[0]; $x2 = [double]((Truong $ve[1] 'cg') -split ',')[0]
  Kiem ((Truong $ve[1] 'n') -eq (Truong $ve[0] 'n') -and (Truong $ve[1] 'solid') -eq (Truong $ve[0] 'solid') -and ($x2 - $x1) -eq 7000) "MP ve lai: thay ban cu, chu giai o cho nguoi dung da doi" "$($ve[0]) / $($ve[1])"
  $ly = DongThu $d39 'MPLUUY'
  Kiem (@($ly | Where-Object { $_ -match 'MPLUUY T1: 2 thi.t b. .*layer .*DEN DONG BANG, DEN TAT.*KH.NG T.NH' }).Count -eq 2) "MP den tren layer tat, layer dong bang: khong dem, co nhac ten layer" ($ly -join ' | ')
  Kiem ($p2.Count -eq 6 -and @($ly | Where-Object { $_ -match 'T3: .*KHO\. ' }).Count -eq 1) "MP xoa vung cua KHO roi quet lai: nhac phong co ten nam ngoai moi vung" ($ly -join ' | ')
  Kiem ((@($p1 | Where-Object { $_ -notmatch ' ten=KHO$' }) -join '|') -eq ($p2 -join '|') -and $ta[3].Replace(' tb=3', ' tb=4') -eq $ta[0]) "MP quet lai sau khi ve: ban do khong thanh tuong, thanh ten phong" "$($ta[3]) / $($ta[0])"
  $f = $an[0].Substring($an[0].IndexOf('MPPNG ') + 6).Trim()
  Kiem ((Test-Path $f) -and (Get-Item $f).Length -gt 20000) "MP anh PNG" $f
} else { Kiem $false "MP" "MPTANG $($ta.Count), MPTIA $($ti.Count), MPVE $($ve.Count), MPPNG $($an.Count) (mong 6, 1, 2, 1)" }
}
# ===== mp2: loi thang, hop kin giua ham; ban ghe; den lot vao cot; MINSERT; vung co canh cung; phong co ten ma khong co vung =====
if (Can 'mp2') {
$d40 = Chay 'mp2' @('OSMODE', '0', 'THU_TT_DUNG', 'MP2', '_.ZOOM', '_E', 'THU_TT_DUNG', 'KIEMMP2', 'THU_TT_DUNG', 'HK', '_.ZOOM', '_E', 'THU_TT_DUNG', 'KIEMMP3', '_.ZOOM', '_E')
$ta = DongThu $d40 'MPTANG'; $ph = DongThu $d40 'MPPHONG'; $tb = DongThu $d40 'MPTB'; $ti = DongThu $d40 'MPTIA2'; $ly = DongThu $d40 'MPLUUY'
if ($ta.Count -eq 3 -and $ti.Count -eq 1) {
  # 240 - 3,6 x 3,6 - 2 x 2 = 223,04
  Kiem (@($ph | Where-Object { $_ -match ' a=223\.04 .* lo=2 bo= ten=H.M XE$' }).Count -eq 1 -and @($ph | Where-Object { $_ -match ' a=12\.96 .* bo=\S+ ten=THANG B.$' }).Count -eq 2) "MP2 loi thang va hop kin la lo cua ham: 223,04 m2, buong thang van con" ($ph -join ' | ')
  Kiem ((Truong $ti[0] 'ngoai') -eq '-1' -and @($ly | Where-Object { $_ -match ' 4 m. .*15100,9100' }).Count -eq 1) "MP2 hop kin khong ranh: tru va nhac cho" "$($ti[0]) $($ly -join ' | ')"
  Kiem ((Truong $ti[0] 'ban') -eq 'False' -and (Truong $ti[0] 'ghe') -eq 'False' -and (Truong $ti[0] 'cot') -eq 'True' -and @($ly | Where-Object { $_ -match '0,6 . 1,2 m' }).Count -eq 1) "MP2 ban, ghe khong to khong chan tia, co nhac; cot co to van chan" "$($ti[0]) $($ly -join ' | ')"
  Kiem (@($tb | Where-Object { $_ -match ' x=5\.00 y=5\.72 xt=5\.00 yt=5\.65 phong=0 ' }).Count -eq 1) "MP2 den lot vao cot 20 mm: tinh o ngoai mat cot 5 cm" ($tb -join ' | ')
  $du = 0; foreach ($x in '16.00', '14.50') { foreach ($y in '2.00', '3.00', '4.00') { $du += @($tb | Where-Object { $_.Contains(" x=$x y=$y ") }).Count } }
  Kiem ($du -eq 6 -and $ta[0] -match ' tb=7$') "MP2 MINSERT 3 x 2 xoay 90 do: du 6 den" "$($ta[0]) $($tb -join ' | ')"
  # 5 x 6 + 8 tam giac trong nua vong tron r 2,5: 30 + 4 x 6,25 x sin(22,5 do) = 39,57
  Kiem (@($ph | Where-Object { $_ -match ' a=39\.57 .*PH.NG H.P$' }).Count -eq 1) "MP2 vung co canh cung: 39,57 m2" ($ph -join ' | ')
  Kiem (@($ly | Where-Object { $_ -match 'PH.NG NG. 2, V.N PH.NG, P\. K. TO.N, KHO\. ' -and $_ -cnotmatch 'H.P|T. L.|C.A' }).Count -eq 1) "MP2 phong co ten ma khong co vung: nhac du bon phong, khong nhac chu thich" ($ly -join ' | ')
  Kiem (@($ly | Where-Object { $_ -match 'm.y ch.a t.nh: H.M XE\. ' }).Count -eq 1) "MP2 ban ve HK chua co vung, quet lan dau: nhac HAM XE" ($ly -join ' | ')
} else { Kiem $false "MP2" "MPTANG $($ta.Count), MPTIA2 $($ti.Count) (mong 3, 1)" }
}
# ===== mpl: kien truc la mot block, tuyen thoat nan va chu ghi day ve roi (LocNetMp.cs) =====
if (Can 'mpl') {
$d40 = Chay 'mpl' @('OSMODE', '0', 'THU_TT_DUNG', 'MPL', '_.ZOOM', '_E', 'THU_TT_DUNG', 'KIEMMPL', 'THU_TT_DUNG', 'KIEMMPL', 'THU_TT_DUNG', 'MPL2', '_.ZOOM', '_E', 'THU_TT_DUNG', 'KIEMMPL2',
  'THU_TT_DUNG', 'MPX', 'PCCC_TT_DOROI', '998000,-2000', '1018000,8000')
$x = Dong $d40 'DOROI'
Kiem ($x.Count -eq 1 -and $x[0] -match 'mat_bang=1 phong=3 ') "MPX cua la block co XLINE (khong co hop bao): van quet du ba phong" ($x -join ' | ')
# chin nha cua MPL2: dong cua tung nha nam giua hai dong MPNHA
$nha = @{}; $i = 0; $dau = @(); foreach ($x in $d40) { if ($x -match '\[THU\] MPNHA (\d)') { $i = [int]$Matches[1]; $nha[$i] = @() } elseif ($i) { $nha[$i] += $x } else { $dau += $x } }
$ta = DongThu $dau 'MPTANG'; $ph = DongThu $dau 'MPPHONG'; $ly = DongThu $dau 'MPLUUY'
if ($ta.Count -eq 2) {
  $p1 = @($ph | Select-Object -First ($ph.Count / 2)); $p2 = @($ph | Select-Object -Last ($ph.Count / 2))
  Kiem ($p1.Count -eq 5 -and @($p1 | Where-Object { $_ -match ' a=40\.00 hl=1 .*ten=H.nh lang \d+$' }).Count -eq 1) "MPL tuyen thoat nan ve roi khong cat hanh lang: mot vung 40 m2" ($p1 -join ' | ')
  Kiem (@($p1 | Where-Object { $_ -match ' a=37\.62 hl=0 .*ten=(PH.NG H.P|KHO|V.N PH.NG)$' }).Count -eq 3 -and @($p1 | Where-Object { $_ -match ' a=37\.62 hl=0 .*ten=V.ng \d+$' }).Count -eq 1) "MPL ten phong doc trong block, chu ghi day khong thanh ten phong" ($p1 -join ' | ')
  Kiem (@($ly | Where-Object { $_ -match 'n.m trong block "MAT BANG KT" n.n \d+ n.t.*layer TUYEN THOAT NAN \d' }).Count -ge 1) "MPL nhac ten block, so net da bo, layer bi bo" ($ly -join ' | ')
  Kiem (($p1 -join '|') -eq ($p2 -join '|')) "MPL quet lai y nhu cu" "$($p2 -join ' | ')"
} else { Kiem $false "MPL" "MPTANG $($ta.Count) (mong 2)" }
if ($nha.Count -eq 9) {
  $p = @{}; $l = @{}; foreach ($i in 1..5 + 8) { $p[$i] = DongThu $nha[$i] 'MPPHONG'; $l[$i] = (DongThu $nha[$i] 'MPLUUY') -join ' | ' }
  Kiem (@($p[1] | Where-Object { $_ -match ' a=37\.62 .*(ten=PH.NG B.M|X..NG MAY|L2 - PH.NG H.P|ten=PHONG NGU 1)$' }).Count -eq 4) "MPL2 ten phong kem zone, cong suat, font VNI ve roi: con du bon ten" ($p[1] -join ' | ')
  Kiem ($p[1].Count -eq 5 -and @($p[1] | Where-Object { $_ -match ' a=40\.00 hl=1 .*ten=H.nh lang \d+$' }).Count -eq 1) "MPL2 ong tren layer ONG VACH TUONG khong thanh tuong, ZONE 3 khong thanh ten" ($p[1] -join ' | ')
  Kiem (@($p[2] | Where-Object { $_ -match ' a=37\.62 .*(ten=X..NG MAY|ten=KHO TH.NH PH.M - ZONE A|ten=PHONG HOP)$' }).Count -eq 3 -and @($p[2] | Where-Object { $_ -match ' a=37\.62 .*ten=V.ng \d+$' }).Count -eq 1) "MPL2 ten trong block: ten o dong hai, kem zone, font VNI; chu ghi day ve phong truc khong thanh ten" ($p[2] -join ' | ')
  Kiem ($l[2] -match 'TCVN3') "MPL2 chu font TCVN3: co nhac" $l[2]
  Kiem ($p[3].Count -eq 5 -and @($p[3] | Where-Object { $_ -match ' a=(37\.62|40\.00) ' }).Count -eq 5 -and $l[3] -notmatch 'trong block') "MPL2 kien truc ve roi, khung ten 500 net: khong an net nao" "$($p[3] -join ' | ') $($l[3])"
  Kiem ($p[4].Count -eq 5 -and $l[4] -match 'v. thang.*42\d\d\d\d,3\d\d\d') "MPL2 ve thang ngoai moi vung: nhac kem toa do" "$($p[4].Count) $($l[4])"
  Kiem (@($p[5] | Where-Object { $_ -match ' a=18\.81 ' }).Count -eq 1 -and @($p[5] | Where-Object { $_ -match ' a=4\.95 ' }).Count -eq 1) "MPL2 vach truot mot net tren layer cua: phong 18,81 m2 va buong 4,95 m2 rieng (tru be day vach)" ($p[5] -join ' | ')
  $p7 = DongThu $nha[7] 'MPPHONG'
  Kiem ($p7.Count -eq 4 -and @($p7 | Where-Object { $_ -match ' a=22\.80 .* may=1 .* ten=Bu.ng thang$' }).Count -eq 1) "MPL2 vung nguoi dung ve quanh thang, khong ghi ten: mang ten buong thang" ($p7 -join ' | ')
  $tia = DongThu $nha[6] 'MPTIA6'; Kiem (($tia -join ' ') -match 'tam_cap=False ve=False vach=True') "MPL2 bac thang la san: tia di qua tam cap, doc ve thang; vach giua hai ve van chan" "$($tia -join ' ') $((DongThu $nha[6] 'MPCUA') -join ' | ')"
  $tia = (DongThu $nha[8] 'MPTIA8') -join ' '; Kiem ($tia -match 'dau_ve=True vuong=True khuc=True bac=False') "MPL2 tuong khong to sat bac thang van chan tia: ngang dau ve, vuong goc mep ve, khuc vach 0,79 m giua ve; bac o kin canh do van cho qua" "$tia $((DongThu $nha[8] 'MPLUUY') -join ' | ')"
  Kiem ($tia -match 'ngan=False ke=False' -and $l[8] -match '2 kh.i k. b.c thang.* . 805565,1450; 805565,6800') "MPL2 khoi khong to day bang bac ngay dau ve, vung may tu nhan: coi la bac, nhac so khoi va toa do" "$tia $($l[8])"
  $tia = (DongThu $nha[7] 'MPTIA7') -join ' '; Kiem ($tia -match 'ngan=True') "MPL2 tuong day bang bac giua hai vung nguoi dung ve: van chan tia" "$tia $((DongThu $nha[7] 'MPLUUY') -join ' | ')"
  $p9 = DongThu $nha[9] 'MPPHONG'; $l9 = (DongThu $nha[9] 'MPLUUY') -join ' | '
  Kiem ($p9.Count -eq 1 -and $p9[0] -match ' a=28\.00 ' -and $p9[0] -notmatch 'Bu.ng thang' -and $l9 -match 'BU.NG THANG hay H.NH LANG') "MPL2 vung gom hanh lang va thang ho: khong goi la buong thang, co nhac ghi ten" "$($p9 -join ' | ') $l9"
} else { Kiem $false "MPL2" "MPNHA $($nha.Count) (mong 9)" }
}
# ===== ta: phep tinh 14 tang ap - bu khi: quet hai mat bang (tang 1, tang 2-10), quet lai sau khi sua tay, ve hai lan, bam bo khoang dem =====
if (Can 'ta') {
$d40 = Chay 'ta' @('OSMODE', '0', 'THU_TT_DUNG', 'TA', '_.ZOOM', '_E',
  'PCCC_TT_TANGAP', '-3000,-5000', '56000,11000', '', 'THU_TT_DUNG', 'KIEMTA',                                  # 1
  'THU_TT_DUNG', 'TASUA', 'PCCC_TT_TANGAP_VE', '80000,60000', '', 'PCCC_TT_TANGAP', '', '', 'THU_TT_DUNG', 'KIEMTA',  # 2: sua tay, ve, quet lai
  'PCCC_TT_TANGAP_VE', '80000,60000', '', 'PCCC_TT_TANGAP', '', '5000,1500', '', 'THU_TT_DUNG', 'KIEMTA',      # 3: ve lai, bam vao khoang dem de bo
  'PCCC_TT_HK_TUDONG', '-3000,-5000', '56000,11000', 'PCCC_TT_TANGAP', '', '', 'THU_TT_DUNG', 'KIEMTA')            # 4: co hut khoi o phep tinh 13 thi them he bu khi
$kt = DongThu $d40 'TAVE'; $h = DongThu $d40 'TAHE'; $c = DongThu $d40 'TACUA'; $kq = Dong $d40 'TANGAP_KQ'; $htm = Dong $d40 'HTML'
if ($kt.Count -eq 4 -and $kq.Count -eq 4 -and $htm.Count -eq 4 -and $h.Count -eq 9 -and $c.Count -eq 18) {
  $c1 = @($c[0..5]); $c2 = @($c[6..11])
  Kiem ($h[0] -match 'TAHE BuongThang .*ten=BU.NG THANG B.$' -and $h[1] -match 'TAHE KhoangDem .*ten=KHOANG ..M kieu=.*\(D\.10 b, h\)$') "TA hai he: buong thang va khoang dem chung thang may, buong thang (D.10 b, h), gieng khong lap rieng (D.10 a)" ($h[0..1] -join ' | ')
  Kiem (@($c1 | Where-Object { $_ -match 'BuongThang tang=1-10 loai=0 rong=1 cao=2,1 canh=1 mo=0 ' }).Count -eq 1) "TA cua thang - dem noi qua hai mat bang lech nhau: mot dong tang 1-10, mo vao" ($c1 -join ' | ')
  Kiem (@($c1 | Where-Object { $_ -match 'BuongThang tang=1 loai=1 rong=1,2 cao=2,1 canh=2 mo=1 ' }).Count -eq 1) "TA cua hai canh 1,2 m tang 1 ra ngoai troi, mo ra" ($c1 -join ' | ')
  Kiem (@($c1 | Where-Object { $_ -match 'KhoangDem tang=1-10 loai=0 rong=1 .*canh=1 mo=1 ' }).Count -eq 1 -and @($c1 | Where-Object { $_ -match 'KhoangDem tang=1 loai=0 rong=1 .*canh=1 mo=0 ' }).Count -eq 1 -and @($c1 | Where-Object { $_ -match 'KhoangDem tang=2-10 loai=0 rong=0,9 .*canh=1 mo=0 ' }).Count -eq 1 -and @($c1 | Where-Object { $_ -match 'KhoangDem tang=1-10 loai=2 rong=1,1 ' }).Count -eq 1) "TA khoang dem: cua sang thang, cua hanh lang 1 m tang 1 va 0,9 m tang 2-10, cua thang may 1,1 m" ($c1 -join ' | ')
  # Tay: Q1 = 1,3*(1*2,1 + 1,2*2,1) = 6,006; khe cua 1 m = 0,01*(2*(1+2,1))/5,6 = 0,011; Q2 = 1,5*0,83*(9*0,011)*can(30) = 0,6751 => 6,6811 m3/s
  $a = Kq $kq[0]
  Kiem ((Gan $a.he[0].qa_m3s 6.6811 1e-4) -and $a.he[0].so_tang -eq 10 -and @($a.loi).Count -eq 0) "TA luu luong buong thang cach A = 6,6811 m3/s, 10 tang" $kq[0]
  $k1 = @($c1 | ForEach-Object { Truong $_ 'khoa' }); $k2 = @($c2 | ForEach-Object { Truong $_ 'khoa' })
  Kiem (($k1 -join ';') -eq ($k2 -join ';') -and @($k1 | Select-Object -Unique).Count -ge 5 -and (Truong $h[0] 'khoa') -eq (Truong $h[2] 'khoa') -and @($c2 | Where-Object { $_ -match ' cao=2,2 ' }).Count -eq 1) "TA quet lai: khoa giu nguyen, o sua tay con, so do vua ve khong bi doc" "$($c1 -join ' | ') / $($c2 -join ' | ')"
  Kiem ((Truong $kt[0] 'n') -eq '0' -and [int](Truong $kt[1] 'n') -gt 100 -and [int](Truong $kt[1] 'bang') -ge 7 -and (Truong $kt[1] 'n') -eq (Truong $kt[2] 'n')) "TA ve lai: thay ban cu" ($kt -join ' | ')
  Kiem ($h[4] -match 'TAHE BuongThang ' -and $h[5] -match 'TAHE GiengThang ') "TA bam vao khoang dem: bo he do, gieng thang may thanh he rieng" ($h[4..5] -join ' | ')
  $b = @((Kq $kq[3]).he | Where-Object { $_.loai -eq 'BuKhi' })
  Kiem ($h[8] -match 'TAHE BuKhi khoa=BuKhi.13.\S' -and $b.Count -eq 1 -and $b[0].q_quat_m3h -gt 0) "TA he bu khi lay luu luong cua phep tinh 13" "$($h[8]) | $($kq[3])"
  $f = $htm[0].Substring($htm[0].IndexOf('HTML ') + 5).Trim()
  Kiem ((Test-Path $f) -and (Get-Item $f).Length -gt 20000) "TA thuyet minh HTML" $f
} else { Kiem $false "TA" "KIEMTA $($kt.Count), KQ $($kq.Count), HTML $($htm.Count), he $($h.Count), cua $($c.Count) (mong 4, 4, 4, 9, 18): $($h -join ' | ') $($c -join ' | ')" }
$d41 = Chay 'tak' @('OSMODE', '0', 'THU_TT_DUNG', 'TAK', '_.ZOOM', '_E', 'PCCC_TT_TANGAP', '-3000,-5000', '56000,11000', '', 'THU_TT_DUNG', 'KIEMTA')
$c = DongThu $d41 'TACUA'; $c = @($c | Where-Object { $_ -match 'BuongThang ' })
Kiem (@($c | Where-Object { $_ -match ' tang=1 loai=0 rong=1 ' }).Count -eq 1 -and @($c | Where-Object { $_ -match ' tang=2-10 loai=3 rong=1 ' }).Count -eq 1) "TA cua thang tu phong khong ten la cua vao, tu phong ky thuat la cua phong phu" ($c -join ' | ')
}
# tamb: thao tac spec tang_ap tren chinh hai mat bang do: tang ap hai tang, hut khoi, roi bu khi; goi lai thay dung cai no ve; cua so mot tang
if (Can 'ta') {
'{"ops":[{"op":"tang_ap","cua_so":[-3000,-5000,56000,11000]},{"op":"hut_khoi","cua_so":[-3000,-5000,56000,11000]},{"op":"tang_ap","cua_so":[-3000,-5000,56000,11000]},{"op":"doc","gi":"chu","l":"PCCC_TT_TA*","hop":[-60000,-60000,160000,60000]},{"op":"doc","gi":"chu","hop":[-60000,-60000,160000,60000]},{"op":"tang_ap","cua_so":[-3000,-5000,56000,11000]},{"op":"doc","gi":"chu","hop":[-60000,-60000,160000,60000]}]}' | Set-Content -Encoding ascii "$T\tamb1.json"
'{"ops":[{"op":"hut_khoi","cua_so":[-3000,-5000,56000,11000]},{"op":"doc","gi":"chu","hop":[-60000,-60000,160000,60000]},{"op":"tang_ap","cua_so":[-3000,-5000,56000,11000]},{"op":"tang_ap","cua_so":[-3000,-5000,20000,11000],"dat":{"TA_TANG":1}},{"op":"doc","gi":"chu","l":"PCCC_TT_TA*","hop":[-3000,-5000,20000,11000]}]}' | Set-Content -Encoding ascii "$T\tamb2.json"
'{"ops":[{"op":"tang_ap","cua_so":[-3000,-5000,56000,11000],"dat":{"TA_KHONGCO":1}}]}' | Set-Content -Encoding ascii "$T\tamb3.json"
$d42 = Chay 'tamb' @('OSMODE', '0', 'THU_TT_DUNG', 'TA', '_.ZOOM', '_E', 'PCCC_SPEC', "$T\tamb1.json", 'PCCC_SPEC', "$T\tamb2.json", 'PCCC_SPEC', "$T\tamb3.json")
if ((Test-Path "$T\tamb1.kq.json") -and (Test-Path "$T\tamb2.kq.json") -and (Test-Path "$T\tamb3.kq.json")) {
  $m1 = Get-Content -Raw -Encoding UTF8 "$T\tamb1.kq.json" | ConvertFrom-Json; $m2 = Get-Content -Raw -Encoding UTF8 "$T\tamb2.kq.json" | ConvertFrom-Json; $m3 = Get-Content -Raw -Encoding UTF8 "$T\tamb3.kq.json" | ConvertFrom-Json
  $t1 = @($m1.doc | Where-Object { $_.op -eq 'tang_ap' }); $t2 = @($m2.doc | Where-Object { $_.op -eq 'tang_ap' }); $c1 = @($m1.doc | Where-Object { $_.gi -eq 'chu' }); $c2 = @($m2.doc | Where-Object { $_.gi -eq 'chu' })
  function Dem($c, $mau) { @($c.ds | Where-Object { $_.t -match $mau }).Count }
  $mo = { param($x) "ve=$($x.ve) xoa=$($x.xoa) " + ($x.he | ConvertTo-Json -Depth 6 -Compress) + ' ' + ($x.luu_y -join ' / ') }
  Kiem ($m1.ok -and $m2.ok -and $t1.Count -eq 3 -and $t2.Count -eq 2) "TAMB goi spec chay het" "$($m1.loi | ConvertTo-Json -Compress) $($m2.loi | ConvertTo-Json -Compress)"
  $dm = @($t1[0].he | Where-Object { $_.loai -eq 'KhoangDem' })
  Kiem ($dm.Count -eq 1 -and @($dm[0].hinh | Where-Object { $_.tai }).Count -eq 2) "TAMB khoang dem: ve truc, mieng o ca hai mat bang" (& $mo $t1[0])
  if ($dm.Count -eq 1 -and @($dm[0].hinh).Count -eq 2) { $p0 = $dm[0].hinh[0].tai -split ','; $p1 = $dm[0].hinh[1].tai -split ','
    Kiem ([math]::Abs([double]$p1[0] - [double]$p0[0] - 40000) -lt 2 -and [math]::Abs([double]$p1[1] - [double]$p0[1] - 3000) -lt 2) "TAMB truc tang tren chong dung truc tang duoi (hai mat bang lech 40000, 3000)" "$p0 / $p1" }
  Kiem ((Dem $c1[0] '^MFD \d+x\d+ EI\d+$') -ge 2 -and (Dem $c1[0] '^20Pa~50Pa$') -eq 4) "TAMB he nhieu khoang dem: MFD tung tang (D.13 e), chu 20Pa~50Pa trong dem va buong thang" "$((@($c1[0].ds) | ForEach-Object { $_.t }) -join ' | ')"
  $bk = @($t1[1].he | Where-Object { $_.loai -eq 'BuKhi' })
  Kiem ($bk.Count -ge 1 -and $bk[0].q -gt 0 -and @($t1[0].he | Where-Object { $_.loai -eq 'BuKhi' }).Count -eq 0) "TAMB co he hut khoi thi them bu khi" (& $mo $t1[1])
  Kiem ($t1[2].xoa -eq $t1[1].ve -and $t1[2].ve -eq $t1[1].ve -and $c1[2].n -eq $c1[1].n) "TAMB goi lai: thay dung cai no ve, hut khoi con nguyen" "$($t1[1].ve) / $($t1[2].xoa) $($t1[2].ve), chu $($c1[1].n) $($c1[2].n)"
  Kiem ($c2[0].n -eq $c1[2].n -and $t2[0].xoa -eq $t1[2].ve) "TAMB goi lai hut_khoi: khong xoa net cua tang_ap" "chu $($c1[2].n) $($c2[0].n), xoa $($t2[0].xoa) / $($t1[2].ve)"
  Kiem ($t2[1].xoa -gt 0 -and $t2[1].xoa -lt $t2[0].ve -and @($t2[1].he | Where-Object { $_.loai -eq 'KhoangDem' -and @($_.hinh | Where-Object { $_.tai }).Count -eq 1 }).Count -eq 1 -and (Dem $c2[1] '^MFD') -eq @($t2[1].he | Where-Object { $_.loai -eq 'BuKhi' } | ForEach-Object { $_.hinh } | Where-Object { $_.truc }).Count) "TAMB cua so mot tang, he mot khoang dem: khong MFD tang ap, chi thay hinh trong cua so" "$((@($c2[1].ds) | ForEach-Object { $_.t }) -join ' | ') $(& $mo $t2[1])"
  Kiem (-not $m3.ok -and ($m3.loi | ConvertTo-Json -Compress) -match 'TA_KHONGCO') "TAMB ma o sai trong dat: bao loi" ($m3.loi | ConvertTo-Json -Compress)
} else { Kiem $false "TAMB" "khong co ket qua spec: $T\tamb.out.txt" }
# tamh: hut_khoi roi tang_ap MOT lan; ten to chu VNI duoi cua so; khong ten to; o truc chot tim; quat nam trong duong bao mai
$cs = '"cua_so":[-3000,-5000,56000,11000]'
('{"ops":[{"op":"hut_khoi",CS},{"op":"tang_ap",CS}]}').Replace('CS', $cs) | Set-Content -Encoding ascii "$T\tamh1.json"
$hk = '{"op":"hut_khoi","cua_so":[298000,-3000,322000,12000]},{"op":"tang_ap","cua_so":[298000,-3000,322000,12000]}]}'
('{"ops":[{"op":"tuong","p":[[299900,-100],[320100,-100],[320100,10100],[299900,10100]],"d":200,"kin":true},{"op":"chu","l":"CHU","p":[306000,5000],"t":"GARA","cao":300},' + $hk) | Set-Content -Encoding ascii "$T\tamh2.json"
('{"ops":[{"op":"chu","l":"CHU","p":[304000,-9000],"t":"MA\u00cbT BA\u00c8NG TA\u00c0NG HA\u00c0M","cao":500},' + $hk) | Set-Content -Encoding ascii "$T\tamh3.json"
# nha: tang 1 o goc x, mai o x + 20000; #n la hoanh do x + n
$nha = '{"ops":[{"op":"tuong","p":[[#-100,-100],[#14100,-100],[#14100,5300],[#-100,5300]],"d":200,"kin":true},{"op":"tuong","p":[[#3100,0],[#3100,5200]],"d":200},{"op":"tuong","p":[[#3200,3100],[#14000,3100]],"d":200},{"op":"tuong","p":[[#6300,0],[#6300,3000]],"d":200},' +
  '{"op":"cua","p":[#4700,3100],"w":1000,"ve":[#4700,4000]},{"op":"cua","p":[#3100,1500],"w":900,"ve":[#2000,1500]},{"op":"chu","l":"CHU","p":[#3500,1300],"t":"KHOANG \u0110\u1ec6M","cao":200},{"op":"chu","l":"CHU","p":[#7000,4000],"t":"H\u00c0NH LANG","cao":200},{"op":"chu","l":"CHU","p":[#9000,1200],"t":"PH\u00d2NG H\u1eccP","cao":200},' +
  '{"op":"chu","l":"CHU","p":[#3000,-4000],"t":"M\u1eb6T B\u1eb0NG T\u1ea6NG 1","cao":500},{"op":"tuong","p":[[#19900,-100],[#34100,-100],[#34100,5300],[#19900,5300]],"d":200,"kin":true},{"op":"tuong","p":[[#23100,0],[#23100,5200]],"d":200},THEM{"op":"cua","p":[#23100,2000],"w":900,"ve":[#24000,2000]},' +
  '{"op":"chu","l":"CHU","p":[#20300,600],"t":"BU\u1ed2NG THANG B\u1ed8","cao":200},{"op":"chu","l":"CHU","p":[#23000,-4000],"t":"M\u1eb6T B\u1eb0NG T\u1ea6NG M\u00c1I","cao":500},{"op":"net","l":"PCCC_VUNG","p":[[#20000,0],[#23000,0],[#23000,5200],[#20000,5200]],"kin":true},TRUC' +
  '{"op":"tang_ap","cua_so":[#-2500,-5000,#36000,8000],"truc":{"KHOANG \u0110\u1ec6M":[#5850,400]}},{"op":"tang_ap","cua_so":[#-2500,-5000,#36000,8000],"truc":{"KHOANG \u0110\u1ec6M":"tr\u1ee5c 1-A, l\u1ec7ch +5.850; +2.600"}},{"op":"tang_ap","cua_so":[#-2500,-5000,#36000,8000],"truc":{"KHOANG \u0110\u1ec6M":[#5300,-650]}}]}'
$luoi = (@(@(0, 'A'), @(2600, 'B'), @(5200, 'C')) | ForEach-Object { $y = $_; 0, 20000 | ForEach-Object { '{"op":"chu","l":"TRUC","p":[#' + ($_ - 1500) + ',' + $y[0] + '],"t":"' + $y[1] + '","cao":300,"can":"giua"},' } }) + (@(@(0, '1'), @(3100, '2'), @(14000, '3')) | ForEach-Object { $y = $_; 0, 20000 | ForEach-Object { '{"op":"chu","l":"TRUC","p":[#' + ($_ + $y[0]) + ',6500],"t":"' + $y[1] + '","cao":300,"can":"giua"},' } })
foreach ($r in @(@(4, 400000, ''), @(5, 450000, '{"op":"tuong","p":[[#28000,0],[#28000,5200]],"d":200},{"op":"tuong","p":[[#23200,4000],[#28000,4000]],"d":200},'))) {
  [regex]::Replace($nha.Replace('THEM', $r[2]).Replace('TRUC', ($luoi -join '')).Replace('"l":"",', '"l":"TRUC_CHU",'), '#(-?\d+)', { param($m) [string]($r[1] + [int]$m.Groups[1].Value) }) | Set-Content -Encoding ascii "$T\tamh$($r[0]).json" }
# tamh6: vung co san thieu buong thang, mai chi co luoi truc; tamh7: mot he hut hai phong deu co lam; tamh8: khoang dem ham goc nha, vung nguoi dung gop hai phong, doi hinh di cho khac, bu tu nhien o ham
'{"ops":[{"op":"tuong","p":[[499900,-100],[524100,-100],[524100,10100],[499900,10100]],"d":200,"kin":true},{"op":"tuong","p":[[503100,0],[503100,5400]],"d":200},{"op":"tuong","p":[[500000,5300],[503000,5300]],"d":200},{"op":"cua","p":[503100,1500],"w":900,"ve":[504000,1500]},{"op":"net","l":"THANG","p":[[500100,2300],[501300,2300]]},{"op":"net","l":"THANG","p":[[500100,2570],[501300,2570]]},{"op":"net","l":"THANG","p":[[500100,2840],[501300,2840]]},{"op":"net","l":"THANG","p":[[500100,3110],[501300,3110]]},{"op":"net","l":"THANG","p":[[500100,3380],[501300,3380]]},{"op":"net","l":"THANG","p":[[500100,3650],[501300,3650]]},{"op":"net","l":"THANG","p":[[500100,3920],[501300,3920]]},{"op":"net","l":"THANG","p":[[500100,4190],[501300,4190]]},{"op":"net","l":"THANG","p":[[500100,4460],[501300,4460]]},{"op":"net","l":"THANG","p":[[500100,4730],[501300,4730]]},{"op":"chu","l":"CHU","p":[501500,600],"t":"BU\u1ed2NG THANG B\u1ed8","cao":200,"can":"giua"},{"op":"chu","l":"CHU","p":[515000,2000],"t":"GARA","cao":300,"can":"giua"},{"op":"chu","l":"CHU","p":[512000,-4000],"t":"M\u1eb6T B\u1eb0NG T\u1ea6NG 1","cao":500,"can":"giua"},{"op":"chu","l":"CHU","p":[542000,-4000],"t":"M\u1eb6T B\u1eb0NG T\u1ea6NG M\u00c1I","cao":500,"can":"giua"},{"op":"net","l":"KT","p":[[505200,1000],[506700,1000],[506700,2500],[505200,2500]],"kin":true},{"op":"chu","l":"CHU","p":[505950,1750],"t":"H\u1ed8P KT","cao":200,"can":"giua"},{"op":"net","l":"PCCC_VUNG","p":[[503200,0],[524000,0],[524000,10000],[500000,10000],[500000,5400],[503200,5400]],"kin":true},{"op":"chu","l":"TRUC","p":[500000,12500],"t":"1","cao":300,"can":"giua"},{"op":"chu","l":"TRUC","p":[503100,12500],"t":"2","cao":300,"can":"giua"},{"op":"chu","l":"TRUC","p":[524000,12500],"t":"3","cao":300,"can":"giua"},{"op":"chu","l":"TRUC","p":[498500,0],"t":"A","cao":300,"can":"giua"},{"op":"chu","l":"TRUC","p":[498500,5200],"t":"B","cao":300,"can":"giua"},{"op":"chu","l":"TRUC","p":[498500,10000],"t":"C","cao":300,"can":"giua"},{"op":"chu","l":"TRUC","p":[530000,12500],"t":"1","cao":300,"can":"giua"},{"op":"chu","l":"TRUC","p":[533100,12500],"t":"2","cao":300,"can":"giua"},{"op":"chu","l":"TRUC","p":[554000,12500],"t":"3","cao":300,"can":"giua"},{"op":"chu","l":"TRUC","p":[528500,0],"t":"A","cao":300,"can":"giua"},{"op":"chu","l":"TRUC","p":[528500,5200],"t":"B","cao":300,"can":"giua"},{"op":"chu","l":"TRUC","p":[528500,10000],"t":"C","cao":300,"can":"giua"},{"op":"hut_khoi","cua_so":[497500,-5000,526500,13500]},{"op":"doc","gi":"dt","l":"PCCC_VUNG","hop":[497500,-5000,526500,13500]},{"op":"tang_ap","cua_so":[497500,-5000,557000,13500]},{"op":"doc","gi":"dt","l":"PCCC_VUNG","hop":[497500,-5000,526500,13500]}]}' | Set-Content -Encoding ascii "$T\tamh6.json"
'{"ops":[{"op":"tuong","p":[[699900,-100],[724100,-100],[724100,10100],[699900,10100]],"d":200,"kin":true},{"op":"tuong","p":[[712000,0],[712000,10000]],"d":200},{"op":"chu","l":"CHU","p":[705000,6000],"t":"GARA 1","cao":300},{"op":"chu","l":"CHU","p":[717000,6000],"t":"GARA 2","cao":300},{"op":"chu","l":"CHU","p":[712000,-4000],"t":"M\u1eb6T B\u1eb0NG T\u1ea6NG 1","cao":500},{"op":"cua","p":[712000,2000],"w":1000,"ve":[713000,2000]},{"op":"net","l":"PCCC_VUNG","p":[[700000,0],[711900,0],[711900,10000],[700000,10000]],"kin":true},{"op":"net","l":"PCCC_VUNG","p":[[712100,0],[724000,0],[724000,10000],[712100,10000]],"kin":true},{"op":"hut_khoi","cua_so":[697500,-5000,726500,13500]},{"op":"tang_ap","cua_so":[697500,-5000,726500,13500]}]}' | Set-Content -Encoding ascii "$T\tamh7.json"
'{"ops":[{"op":"tuong","p":[[799900,-100],[824100,-100],[824100,10100],[799900,10100]],"d":200,"kin":true},{"op":"tuong","p":[[803100,0],[803100,3100],[800000,3100]],"d":200},{"op":"tuong","p":[[818000,0],[818000,10000]],"d":200},{"op":"tuong","p":[[818100,5000],[824000,5000]],"d":200},{"op":"cua","p":[803100,1500],"w":900,"ve":[804000,1500]},{"op":"cua","p":[818000,2000],"w":900,"ve":[819000,2000]},{"op":"cua","p":[821000,5000],"w":900,"ve":[821000,6000]},{"op":"chu","l":"CHU","p":[800300,1300],"t":"KHOANG \u0110\u1ec6M","cao":200},{"op":"chu","l":"CHU","p":[809000,6000],"t":"GARA","cao":300},{"op":"chu","l":"CHU","p":[820000,1000],"t":"KHO 1","cao":300},{"op":"chu","l":"CHU","p":[820000,8000],"t":"KHO 2","cao":300},{"op":"chu","l":"CHU","p":[809000,-4000],"t":"M\u1eb6T B\u1eb0NG T\u1ea6NG H\u1ea6M 1","cao":500},{"op":"net","l":"PCCC_VUNG","p":[[800000,0],[803000,0],[803000,3000],[800000,3000]],"kin":true},{"op":"net","l":"PCCC_VUNG","p":[[803200,0],[817900,0],[817900,10000],[800000,10000],[800000,3200],[803200,3200]],"kin":true},{"op":"net","l":"PCCC_VUNG","p":[[818100,0],[824000,0],[824000,10000],[818100,10000]],"kin":true},{"op":"hut_khoi","cua_so":[797500,-5000,826500,13500]},{"op":"doc","gi":"dt","l":"PCCC_VUNG","hop":[797500,-5000,826500,13500]},{"op":"tang_ap","cua_so":[797500,-5000,826500,13500]},{"op":"doc","gi":"dt","l":"PCCC_VUNG","hop":[797500,-5000,826500,13500]},{"op":"sua","l":"PCCC_TT_TAMB_*","doi":[0,60000]},{"op":"tang_ap","cua_so":[797500,-5000,826500,13500]},{"op":"tang_ap","cua_so":[797500,-5000,826500,13500],"dat":{"TA_BUKIEU":"T\u1ef1 nhi\u00ean (l\u1ed7 m\u1edf)"}},{"op":"tang_ap","cua_so":[797500,-5000,826500,13500]}]}' | Set-Content -Encoding ascii "$T\tamh8.json"
# tamh9: gach nha tamh6, chon quat duoi cung chi cho lan nay; phien phai giu cho quat da ve de so do nguyen ly doc
'{"ops":[{"op":"tang_ap","cua_so":[497500,-5000,557000,13500],"dat":{"TA_QUAT":"D\u01b0\u1edbi c\u00f9ng"}}]}' | Set-Content -Encoding ascii "$T\tamh9.json"
$d43 = Chay 'tamh' (@('OSMODE', '0', 'THU_TT_DUNG', 'TA', '_.ZOOM', '_E') + @(1..9 | ForEach-Object { 'PCCC_SPEC'; "$T\tamh$_.json" }) + @('THU_TT_DUNG', 'KIEMTA'))
$th = @(1..8 | ForEach-Object { $f = "$T\tamh$_.kq.json"; if (Test-Path $f) { $j = Get-Content -Raw -Encoding UTF8 $f | ConvertFrom-Json; , @($j.doc | Where-Object { $_.op -eq 'tang_ap' }) } else { , @() } })
if ($t1.Count -eq 3 -and $th[0].Count -eq 1 -and $th[1].Count -eq 1 -and $th[2].Count -eq 1 -and $th[3].Count -eq 3 -and $th[4].Count -eq 3 -and $th[5].Count -eq 1 -and $th[6].Count -eq 1 -and $th[7].Count -eq 4) {
  $kieu = { param($x) (@($x.he | ForEach-Object { "$($_.loai):$(@($_.hinh | Where-Object { $_.tai -or $_.lam -or $_.truc }).Count)" }) | Sort-Object) -join ' ' }
  Kiem ((& $kieu $th[0][0]) -eq (& $kieu $t1[2])) "TAMH hut_khoi roi tang_ap mot lan: du he nhu goi tang_ap, hut_khoi, tang_ap" "$(& $kieu $th[0][0]) / $(& $kieu $t1[2])"
  $hoi = 'l\u00e0 t\u1ea7ng m\u1ea5y, t\u1ea7ng h\u1ea7m hay t\u1ea7ng n\u1ed5i\?'
  Kiem (($th[1][0].luu_y -join ' ') -match $hoi -and ($th[1][0].he | ConvertTo-Json -Depth 6) -notmatch '"lam"') "TAMH khong doc duoc ten to: hoi lai, khong khoet lam" (& $mo $th[1][0])
  Kiem (($th[2][0].luu_y -join ' ') -match 't\u1ea7ng h\u1ea7m, t\u01b0\u1eddng ngo\u00e0i gi\u00e1p \u0111\u1ea5t' -and ($th[2][0].luu_y -join ' ') -notmatch $hoi) "TAMH ten to chu VNI nam duoi cua so: nhan ra tang ham, bu bang quat" (& $mo $th[2][0])
  $k = @($th[3] | ForEach-Object { , @($_.he | Where-Object { $_.loai -eq 'KhoangDem' }) })
  Kiem ($k[0][0].hinh[0].tai -eq '405850,400' -and $k[0][0].hinh[0].truc_tai -match '^tr\u1ee5c 2-A, l\u1ec7ch \+2\.7\d\d; \+(39|40|41)\d$') "TAMH o truc la toa do: tim truc dung cho, in theo luoi truc" ($k[0] | ConvertTo-Json -Depth 6 -Compress)
  $q = "$($k[1][0].hinh[0].tai)" -split ','
  Kiem ($q.Count -eq 2 -and [math]::Abs([double]$q[0] - 405850) -lt 40 -and [math]::Abs([double]$q[1] - 2600) -lt 40) "TAMH o truc la chu theo luoi truc: dat trung cho" "$q"
  $q = "$($k[0][0].quat_tai)" -split ','
  Kiem ($q.Count -eq 2 -and [double]$q[0] -gt 423200 -and [double]$q[0] -lt 434000 -and [double]$q[1] -gt 0 -and [double]$q[1] -lt 5200) "TAMH quat, cua lay gio nam tren san mai" "$q $($th[3][0].luu_y -join ' / ')"
  Kiem ($k[2][0].hinh[0].tai -eq '405300,-650' -and -not $k[2][0].quat_tai -and ($th[3][2].luu_y -join ' ') -cmatch 'TR\u1ee4C NGO\u00c0I T\u01af\u1edcNG BAO') "TAMH truc ngoai nha: luon canh bao, khong ve quat ngoai duong bao mai" "$($k[2] | ConvertTo-Json -Depth 6 -Compress) $($th[3][2].luu_y -join ' / ')"
  $k = @($th[4][0].he | Where-Object { $_.loai -eq 'KhoangDem' })
  Kiem (-not $k[0].quat_tai -and ($th[4][0].luu_y -join ' ') -match 'trong \u0111\u01b0\u1eddng bao') "TAMH san mai khong du cho: khong ve quat ra ngoai, bao lai" ($k | ConvertTo-Json -Depth 6 -Compress)
  $v6 = @(6, 8 | ForEach-Object { $j = Get-Content -Raw -Encoding UTF8 "$T\tamh$_.kq.json" | ConvertFrom-Json; , @($j.doc | Where-Object { $_.gi -eq 'dt' } | ForEach-Object { (@($_.ds | ForEach-Object { $_.h }) | Sort-Object) -join ' ' }) })
  $t6 = @($th[5][0].he | Where-Object { $_.loai -eq 'BuongThang' })
  Kiem ($t6.Count -eq 1 -and $t6[0].hinh[0].tai -and $v6[0][0] -ne '' -and @($v6[0][0] -split ' ' | Where-Object { $v6[0][1] -split ' ' -notcontains $_ }).Count -eq 0) "TAMH vung co san thieu buong thang: them buong thang, goi mot lan la du, vung cu con nguyen" "$(& $mo $th[5][0]) $($v6[0] -join ' / ')"
  $q = "$($t6[0].quat_tai)" -split ','
  Kiem ($q.Count -eq 2 -and [double]$q[0] -gt 530000 -and [double]$q[0] -lt 554000 -and ($th[5][0].luu_y -join ' ') -match 'l\u01b0\u1edbi tr\u1ee5c tr\u00f9ng t\u00ean\.') "TAMH mai chi co luoi truc: canh theo truc trung ten, quat trong duong bao tang duoi" (& $mo $th[5][0])
  $k = @($th[5][0].do | Where-Object { $_.can -eq 5 -and $_.he -notmatch 'HK-' })
  Kiem ($k.Count -eq 1 -and $k[0].dat -and [double]($q[0]) -gt 536600) "TAMH cua lay gio gan cua xa khoi: keo dai ong cho du 5 m mep toi mep" ($th[5][0].do | ConvertTo-Json -Compress)
  $k = @($th[6][0].he | Where-Object { $_.loai -eq 'BuKhi' })
  Kiem ($k.Count -eq 1 -and @($k[0].hinh | Where-Object { $_.lam }).Count -eq 2 -and $k[0].bu -match '^T\u1ef1 nhi\u00ean' -and $k[0].a_lo -eq '0,91') "TAMH he hut hai phong deu bu bang lam: phien la bu tu nhien, dien tich lo cong ca hai" (& $mo $th[6][0])
  Kiem ($v6[1][0] -ne '' -and $v6[1][0] -eq $v6[1][1]) "TAMH vung nguoi dung gop hai phong: khong bi tach, khong bi thay" ($v6[1] -join ' / ')
  $k = @($th[7] | ForEach-Object { , @($_.he | Where-Object { $_.loai -eq 'KhoangDem' }) })
  Kiem ($k[0].Count -eq 1 -and -not $k[0][0].hinh[0].xa_ap -or ($th[7][0].luu_y -join ' ') -match 'van x\u1ea3 \u00e1p \u1edf .* x\u1ea3 v\u00e0o') "TAMH khoang dem ham: van xa ap khong dat len tuong giap dat" (& $mo $th[7][0])
  Kiem ($th[7][0].ve -gt 0 -and $th[7][1].xoa -eq 0 -and $th[7][2].xoa -eq $th[7][1].ve) "TAMH hinh da doi sang cho khac: goi lai khong xoa no" "$($th[7] | ForEach-Object { "$($_.ve)/$($_.xoa)" })"
  $k = @($th[7] | ForEach-Object { , @($_.he | Where-Object { $_.loai -eq 'BuKhi' }) })
  Kiem ($k[2].Count -eq 2 -and $k[2][0].hinh[0].chua_ve -and ($th[7][2].luu_y -join ' ') -match 'ch\u1ecdn b\u00f9 t\u1ef1 nhi\u00ean m\u00e0') "TAMH ham chon bu tu nhien: khong treo, bao dien tich lo can" (& $mo $th[7][2])
  Kiem ($k[3].Count -eq 2 -and $k[3][0].hinh[0].truc -and $k[3][0].q_quat -gt $k[3][0].q -and $k[3][0].h -gt 0) "TAMH luot sau ve lai bu bang quat, co luu luong, cot ap quat" (& $mo $th[7][3])
  $k = @((DongThu $d43 'TAHE') | Where-Object { $_ -match 'TAHE BuongThang ' })
  Kiem ($k.Count -eq 1 -and $k[0] -match ' quat=1 ') "TAMH dat quat duoi cung: phien giu cho quat da ve" ($k -join ' | ')
} else { Kiem $false "TAMH" "so lan tang_ap $(@($th | ForEach-Object { $_.Count }) -join ' '): $T\tamh.out.txt" }
}
# ===== dr: phep tinh 17 (QuetDr.cs, VeDr.cs, LenhDr.cs, BanDoDr.cs): quet, tinh, de xuat den, ve hai lan, quet lai =====
if (Can 'dr') {
$env:TKPCCC_CAI_DAT = "$T\cai_dat_dr.json"
'{ "dr_den_DEN_SUCO_phi": "100", "dr_den_DEN_SUCO_beta": "120" }' | Set-Content -Encoding ascii $env:TKPCCC_CAI_DAT
$d40 = Chay 'dr' @('OSMODE', '0', 'THU_TT_DUNG', 'DR', '_.ZOOM', '_E', 'PCCC_TT_DOROI', '-2000,-5000', '62000,12000', 'THU_TT_DUNG', 'KIEMDR', 'PCCC_TT_DOROI_VE', '', 'THU_TT_DUNG', 'KIEMDR',
  'PCCC_TT_DOROI_VE', '', 'THU_TT_DUNG', 'KIEMDR', 'PCCC_TT_DOROI', '', 'THU_TT_DUNG', 'KIEMDR')
$env:TKPCCC_CAI_DAT = $null
$q = Dong $d40 'DOROI'; $k = Dong $d40 'DOROI_KQ'; $dx = Dong $d40 'DOROI_DX'; $ve = Dong $d40 'DOROI_VE'; $ph = DongThu $d40 'DRPHONG'; $kd = DongThu $d40 'KIEMDR'; $y = DongThu $d40 'DRLUUY'; $ht = Dong $d40 'HTML'
if ($q.Count -eq 2 -and $k.Count -eq 2 -and $dx.Count -eq 1 -and $ve.Count -eq 2 -and $kd.Count -eq 4 -and $ht.Count -eq 2) {
  $p1 = @($ph | Select-Object -First 6); $a = Kq $k[0]; $b = Kq $dx[0]; $c = Kq $k[1]
  Kiem ($q[0] -match 'mat_bang=2 phong=6 den=2 bien=1 phuong_tien=1 nghi=2$') "DR quet 2 mat bang, 6 phong, 2 den, 1 bien, 1 binh, 2 ten block nghi la den" $q[0]
  # 2 den khan cap theo ten, 1 block co chu EXIT; so do thoat nan khong phai den
  $out = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\dr.out.txt")) -replace '\s+', ' '
  Kiem ($out -match '2 block "DEN KHAN CAP"[^;]*: c. th. l. DEN_SUCO; 1 block "AAA"[^.]*: c. th. l. DEN_EXIT\. ' -and $out -notmatch 'block "SDTN_1"') "DR nhac block giong den chua co ma, bo qua so do thoat nan" ($y -join ' | ')
  Kiem (@($p1 | Where-Object { $_ -match 'T1 loai=DuongThoatNan .* den=1 ngoai=0 bien=1 pt=0 ra=1 .* rong=2\.00 .*H.NH LANG$' }).Count -eq 1) "DR hanh lang: mot den, mot bien, rong 2 m, chi cua ra ngoai la loi ra" ($p1 -join ' | ')
  # Phong hop: goc (20; 0) toi cua (2,5; 3,9) = 17,9 m > 13 m => phai co den. Van phong: goc (10; 10) toi cua (1,5; 6,1) = 9,4 m; cua WC khong la loi ra
  Kiem (@($p1 | Where-Object { $_ -match 'loai=KhoangTrong dieu=5\.1\.1_f den=0 .* ra=1 dx=\d+ xa=1[78]\.\d .*PH.NG H.P$' }).Count -eq 1) "DR phong hop xa loi ra 17,9 m: phai xet" ($p1 -join ' | ')
  Kiem (@($p1 | Where-Object { $_ -match 'loai=PhuongTien .* pt=1 ra=1 .* xa=9\.\d .*V.N PH.NG$' }).Count -eq 1 -and @($p1 | Where-Object { $_ -match 'loai=KhongCan .*WC$' }).Count -eq 1) "DR van phong: cua WC khong la loi ra, co binh chua chay nen xet 5 lux; ten doc tu trong block kien truc; WC khong xet" ($p1 -join ' | ')
  Kiem (@($p1 | Where-Object { $_ -match 'T2 loai=DuongThoatNan .* den=0 ngoai=1 ' }).Count -eq 1) "DR hanh lang tang 2 nhan sang tu sanh qua o trong" ($p1 -join ' | ')
  # Tay: I0 = 100/pi = 31,831 cd, MF 0,8, H 2,5: trung binh doc tim 20 m = 0,1.I0.MF.H2.[10/(2.H2.106,25) + atan(4)/(2.H3)] = 0,1.25,4648.6,25.(0,0075294 + 0,0424262) = 0,7951; dau tim (9,99 m; dai 0,5 m)
  # nho nhat = 25,4648.6,25/(6,25 + 9,99^2 + 0,5^2)^2 = 159,155/106,300^2 = 0,0141 => 0,01
  $hl = @($a.phong | Where-Object { $_.ten -match '^T1.*H.NH LANG' })[0]
  Kiem ((Gan $hl.e_tb 0.79 1e-9) -and (Gan $hl.e_min 0.01 1e-9) -and $hl.muc -eq 'KhongDat' -and $a.ket_luan -eq 'KhongDat') "DR hanh lang mot den: trung binh 0,79 lux, nho nhat 0,01 lux, KHONG DAT" $k[0]
  Kiem (@($b.phong | Where-Object { $_.them -gt 0 }).Count -ge 3 -and @($b.phong | Where-Object { $_.ten -match 'H.NH LANG' -and $_.e_tb -ge 1 -and $_.e_min -ge 0.5 }).Count -eq 2) "DR de xuat den: hai hanh lang du sang" $dx[0]
  $n = [int](Truong $ve[0] 'den')
  Kiem ($n -eq (@($b.phong | ForEach-Object { $_.them }) | Measure-Object -Sum).Sum -and $ve[0] -match 'ban_do=2 .* xoa_den=0 bang=2$' -and $kd[1] -match "den=$(2 + $n) dau=$n bang=2 .* cg=64000,") "DR ve: 2 ban do, 2 bang, moi den de xuat mot block, chu giai nam ngoai mat bang" "$($ve[0]) / $($kd[1])"
  Kiem ($ve[1] -match "den=$n xoa_den=$n bang=2$" -and $kd[2] -eq $kd[1]) "DR ve lai: thay ban cu, khong chong den" "$($ve[1]) / $($kd[2]) / $($kd[1])"
  Kiem ($q[1] -match "phong=6 den=$(2 + $n) " -and $kd[3] -match "den=$(2 + $n) " -and @($c.phong | Where-Object { $m = $_; -not @($b.phong | Where-Object { $_.ten -eq $m.ten -and $_.muc -eq $m.muc -and $m.e_min -ge $_.e_min -and $m.e_min -le $_.e_min + 0.1 }) }).Count -eq 0) "DR quet lai (Enter = cua so cu): den da ve thanh den cua ban ve, cung ket luan; chi sang them chut it nho den phong ben qua o trong" "$($q[1]) / $($dx[0]) / $($k[1])"
  $f = $ht[0].Substring($ht[0].IndexOf('HTML ') + 5).Trim(); $w = $(if (Test-Path $f) { Get-Content -Raw -Encoding UTF8 $f } else { '' })
  Kiem ($w -match 'data:image/png;base64,' -and $w -match 'id="so-do"') "DR thuyet minh co ban do mau" $f
  Kiem (($w -replace '\s+', ' ') -match 'DEN KHAN CAP.{0,200}DEN_SUCO') "DR thuyet minh ghi ca block giong den chua tinh" $f
} else { Kiem $false "DR" "DOROI $($q.Count), KQ $($k.Count), DX $($dx.Count), VE $($ve.Count), KIEMDR $($kd.Count), HTML $($ht.Count) (mong 2, 2, 1, 2, 4, 2)" }
# dr2: ve lai khi nguoi dung da sua den, doi bang; quet it tang hon; nha thu hai cung ten TANG 1
'{ "dr_den_DEN_SUCO_phi": "100", "dr_den_DEN_SUCO_beta": "120" }' | Set-Content -Encoding ascii "$T\cai_dat_dr2.json"
$env:TKPCCC_CAI_DAT = "$T\cai_dat_dr2.json"
$v = @('PCCC_TT_DOROI_VE', '', 'THU_TT_DUNG', 'KIEMDR')
$d40 = Chay 'dr2' (@('OSMODE', '0', 'THU_TT_DUNG', 'DR2', '_.ZOOM', '_E', 'PCCC_TT_DOROI', '-2000,-5000', '62000,12000') + $v +
  @('THU_TT_DUNG', 'DRXOA', 'THU_TT_DUNG', 'KIEMDR', '_.UNDO', '2') + # xoa thu mot den roi tra lai
  @('THU_TT_DUNG', 'DRSUA') + $v + @('THU_TT_DUNG', 'DRBANG', 'PCCC_TT_DOROI', '') + $v + @('PCCC_TT_DOROI', '-2000,-5000', '30000,12000') + $v +
  @('PCCC_TT_DOROI', '98000,-5000', '122000,12000') + $v + @('PCCC_TT_DOROI', '-2000,-5000', '122000,12000') + $v) 'ch.a v. g.'
$env:TKPCCC_CAI_DAT = $null
$kd = DongThu $d40 'KIEMDR'; $dv = DongThu $d40 'DRVE'; $lc = DongThu $d40 'DRLECH'
if ($dv.Count -eq 7 -and $kd.Count -eq 7 -and $lc.Count -eq 7) {
  Kiem ($lc[0] -match 've=0 thuyet_minh=0$' -and $lc[1] -match 've=0 thuyet_minh=1$' -and $lc[2] -match 've=2 thuyet_minh=2$' -and $lc[6] -match 've=0 thuyet_minh=0$') "DR2 den da ve bi doi, chep, xoa ma chua quet lai: thuyet minh biet" ($lc -join ' | ')
  $kd = @($kd[0]) + $kd[2..6]; $dv = @($dv[0]) + $dv[2..6] # bo lan soi luc dang xoa thu
  $so = { param($s) [int](Truong $s 'den') }
  Kiem ((& $so $kd[1]) -eq (& $so $kd[0]) + 1 -and $dv[1] -eq $dv[0]) "DR2 den de xuat da doi, da chep: khong ve gi, giu den cua nguoi dung" "$($kd[0]) / $($kd[1])"
  $b0 = @((Truong $dv[0] 'bang') -split ',' | ForEach-Object { $c = $_ -split ';'; "$($c[0]);$([int]$c[1] + 30000)" })
  Kiem ((Truong $dv[2] 'so_bang') -eq '2' -and ((Truong $dv[2] 'bang') -split ',')[0] -eq $b0[0] -and (Truong $dv[2] 'cg') -eq (Truong $dv[0] 'cg')) "DR2 bang da doi: ve lai + Enter van o cho moi" "$($dv[0]) / $($dv[2])"
  Kiem ((Truong $dv[3] 'so_bang') -eq '2' -and (Truong $dv[3] 'so_nen') -eq '2') "DR2 quet lai rieng T1: bang cu co T1 bi thay, khong con hai ket qua" "$($dv[2]) / $($dv[3])"
  Kiem ((Truong $dv[4] 'so_bang') -eq '3' -and (Truong $dv[4] 'nen') -match '^0,' -and (Truong $dv[4] 'nen') -match ',100(,|$)') "DR2 nha B cung ten T1: ban do va bang nha A con" "$($dv[3]) / $($dv[4])"
  Kiem ((Truong $dv[5] 'so_bang') -eq '2' -and (Truong $dv[5] 'so_nen') -eq '3') "DR2 hai T1 trong mot cua so: moi nha mot ban do, bang gop thay bang le" "$($dv[4]) / $($dv[5])"
  Kiem (@(DongThu $d40 'DRLUUY' | Where-Object { $_ -match 'DEN KHAN CAP", layer "0", n.m trong block "CUM B".*INSERT' }).Count -ge 1) "DR2 den nam trong block khac: noi block nao, cach gan ma"
} else { Kiem $false "DR2" "DRVE $($dv.Count), KIEMDR $($kd.Count) (mong 7, 7)" }
}
# ===== at: phep tinh 18, quet - de xuat - ve - ve lai - quet lai (ThuCadTinh.cs CaAt): phong hop A 10 x 6 m co chuong, kho B 8 x 6 m co loa am tran, cua dong giua hai phong =====
if (Can 'at') {
$d40 = Chay 'at' @('OSMODE', '0', 'THU_TT_DUNG', 'AT', 'PCCC_TT_AMTHANH', '-2000,-5000', '20000,8000', 'THU_TT_DUNG', 'KIEMAT', 'THU_TT_DUNG', 'KIEMATCUA', 'THU_TT_DUNG', 'KIEMATDX',
  'PCCC_TT_AMTHANH_VE', '30000,6000', '', 'THU_TT_DUNG', 'KIEMAT', 'PCCC_TT_AMTHANH_VE', '30000,6000', '', 'THU_TT_DUNG', 'KIEMAT',
  'PCCC_TT_AMTHANH', '', 'THU_TT_DUNG', 'KIEMAT', 'PCCC_TT_AMTHANH_VE', '30000,6000', '', 'THU_TT_DUNG', 'KIEMAT')
$q = Dong $d40 'AMTHANH'; $k = Dong $d40 'AMTHANH_KQ'; $h = Dong $d40 'HTML'; $ph = DongThu $d40 'ATPHONG'; $ng = DongThu $d40 'ATNGUON'; $dx = DongThu $d40 'ATDX'; $cu = DongThu $d40 'ATCUA'; $ve = DongThu $d40 'ATVE'; $lv = Dong $d40 'AMTHANH_VE'
if ($q.Count -eq 2 -and $k.Count -eq 2 -and $h.Count -eq 2 -and $dx.Count -eq 2 -and $cu.Count -eq 1 -and $ve.Count -eq 5 -and $lv.Count -eq 3) {
  Kiem ($q[0] -match 'mat_bang=1 phong=2 thiet_bi=2$') "AT quet: 1 mat bang, 2 phong, 1 chuong (ban copy de bo) + 1 loa, den bao chay khong tinh la nguon am" $q[0]
  # luoi 0,25 m: A 40 x 24 = 960 tru 4 diem trong ky hieu to dac 0,5 x 0,5 (khong duoc chan am), B 32 x 24 = 768. Ten KHO B nam trong block kien truc, ZONE 1 khong phai ten phong
  Kiem ($ph[0] -match 'den=1 .*A$' -or $ph[1] -match 'den=1 .*A$') "AT phong A co den bao chay" ($ph[0..1] -join ' | ')
  Kiem (@($ph[0..1] | Where-Object { $_ -match 'diem=956 .* loai=DONG ' }).Count -eq 1 -and @($ph[0..1] | Where-Object { $_ -match 'diem=768 .* loai=KHO ' }).Count -eq 1) "AT diem do: A 956, B 768, ten KHO B doc trong block" ($ph[0..1] -join ' | ')
  Kiem (@($ng[0..1] | Where-Object { $_ -match 'ma=BC_CHUONG x=0\.05 y=3\.00 khoa=1 ' }).Count -eq 1) "AT chuong tren mat tuong keo vao phong 0,05 m, co handle" ($ng[0..1] -join ' | ')
  # Chuong 90 dB o 1 m, cao 2,5; do cao 1,5. Diem xa nhat (9,875; 0,125): r2 = 9,825^2 + 2,875^2 + 1 = 105,796 => 90 - 10 lg 105,796 = 69,755 => 69,7. Lon nhat ngay duoi chuong r = 1 => 90
  $a = Kq $k[0]; $pa = @($a.phong | Where-Object { $_.he -eq 'Coi' -and $_.so_tb -eq 1 }); $pb = @($a.phong | Where-Object { $_.he -eq 'Coi' -and $_.so_tb -eq 0 })
  Kiem ($pa.Count -eq 1 -and (Gan $pa[0].min 69.7 1e-6) -and (Gan $pa[0].max 90 1e-6) -and $pa[0].muc -eq 'Dat') "AT phong A: nho nhat 69,7, lon nhat 90 dBA, dat" $k[0]
  Kiem ($pb.Count -eq 1 -and $null -eq $pb[0].min -and $pb[0].muc -eq 'KhongDat') "AT kho B: cua dong, tuong chan het chuong, khong dat" $k[0]
  # Loa 90 dB 1 W 1 m, tran 3 m. Goc kho (10,325; 0,125) toi loa (14,2; 3): r2 = 3,875^2 + 2,875^2 + 1,5^2 = 25,531 => 90 - 14,071 = 75,929 => 75,9
  $lb = @($a.phong | Where-Object { $_.he -eq 'Loa' -and $_.so_tb -eq 1 })
  Kiem ($lb.Count -eq 1 -and (Gan $lb[0].min 75.9 1e-6)) "AT loa trong kho B: nho nhat 75,9 dBA" $k[0]
  # Cua 20 dB: chuong (0,05; 3) toi (14; 3) r2 = 13,95^2 + 1 = 195,6 => 90 - 22,914 - 20 = 47,09; toi (14; 5,5) tia cat tuong o y = 4,78 => khong nghe
  Kiem ($cu[0] -match 'thang=47\.09 lech=-vc$') "AT go suy giam cua 20 dB: qua cua 47,09 dBA, qua tuong khong nghe" $cu[0]
  Kiem ($dx[0] -match 'he=Coi them=1 .*khong=0 loi=0' -and $dx[1] -match 'he=Loa them=1 .*khong=0 loi=0') "AT de xuat: them 1 chuong cho kho, 1 loa cho phong hop" ($dx -join ' | ')
  Kiem ($ve[1] -match 'chuong=3 loa=2 dau=2 nen_COI=1 nen_LOA=1 bang=4 ' -and $ve[1] -match '18-COI-T1@PCCC_TT_AT_COIFalse' -and $ve[1] -match '18-LOA-T1@PCCC_TT_AT_LOATrue') "AT ve: 2 thiet bi de xuat, 2 ban do, 4 bang, layer ban do loa dong bang" $ve[1]
  Kiem ($ve[2] -eq $ve[1] -and $lv[1] -match 'xoa_de_xuat=2 ') "AT ve lai: thay, khong nhan doi" "$($ve[2]) / $($lv[1])"
  $b = Kq $k[1]
  Kiem ($q[1] -match 'phong=2 thiet_bi=4$' -and @($b.phong | Where-Object { $_.muc -ne 'Dat' }).Count -eq 0) "AT quet lai (Enter = cua so cu): block de xuat thanh thiet bi that, moi phong dat" "$($q[1]) $($k[1])"
  Kiem ($ve[4] -match 'chuong=3 loa=2 dau=2 nen_COI=1 nen_LOA=1 bang=4 ' -and $lv[2] -match 'de_xuat=0 xoa_de_xuat=0 ') "AT ve sau khi quet lai: khong xoa thiet bi da nhan" "$($ve[4]) / $($lv[2])"
  $o = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\at.out.txt")) -replace "`0", ''
  Kiem ([regex]::Matches($o, 'nghi l.*: FDS \[[^\]]*NUT NHAN KHAN\] \(2\); A\$C1 \(1\); A\$C2 \(1\)\. .*PCCC_GAN').Count -eq 2) "AT nhac block nghi la chuong, loa: theo layer, theo chu 6W, ky hieu ghep neu ten block ngoai cung; ban do vua ve khong bi nghi" (($o -split "`r?`n" | Where-Object { $_ -match 'PCCC_GAN' }) -join ' | ')
  $f = $h[0].Substring($h[0].IndexOf('HTML ') + 5).Trim()
  Kiem ((Test-Path $f) -and (Get-Content -Raw -Encoding UTF8 $f) -match 'data:image/png;base64,') "AT HTML co anh ban do" $f
} else { Kiem $false "AT" "AMTHANH $($q.Count), KQ $($k.Count), HTML $($h.Count), ATDX $($dx.Count), ATCUA $($cu.Count), ATVE $($ve.Count), VE $($lv.Count) (mong 2, 2, 2, 2, 1, 5, 3)" }
# ATU: nhu AT, them chuong va block nghi tren layer tat, dong bang; ve, ve, Undo, ve; go so rieng, xoa thiet bi, quet lai hai lan
$d42 = Chay 'atu' @('OSMODE', '0', 'THU_TT_DUNG', 'ATU', 'PCCC_TT_AMTHANH', '-2000,-5000', '20000,8000', 'THU_TT_DUNG', 'KIEMATDX',
  'PCCC_TT_AMTHANH_VE', '30000,6000', '', 'PCCC_TT_AMTHANH_VE', '30000,6000', '', '_.U', 'PCCC_TT_AMTHANH_VE', '30000,6000', '', 'THU_TT_DUNG', 'KIEMAT',
  'THU_TT_DUNG', 'KIEMATGO', 'THU_TT_DUNG', 'KIEMATXOA', 'PCCC_TT_AMTHANH', '', 'PCCC_TT_AMTHANH', '')
$q = Dong $d42 'AMTHANH'; $ve = DongThu $d42 'ATVE'; $lv = Dong $d42 'AMTHANH_VE'
$o = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\atu.out.txt")) -replace "`0", ''
if ($q.Count -eq 3 -and $ve.Count -eq 1 -and $lv.Count -eq 3) {
  Kiem ($q[0] -match 'phong=2 thiet_bi=2$' -and $o -match '2 thi.t b. n.m tr.n layer .ang t.t ho.c ..ng b.ng \(CHUONG CU BANG, CHUONG CU TAT\)') "ATU chuong tren layer tat, dong bang: khong dem, co bao" $q[0]
  Kiem ($o -match 'PCCC_GAN' -and $o -notmatch 'CHUONG CU \(\d+\)') "ATU block nghi tren layer tat, dong bang: khong nhac gan ma" (($o -split "`r?`n" | Where-Object { $_ -match 'PCCC_GAN' }) -join ' | ')
  Kiem ($lv[2] -match 'de_xuat=2 xoa_de_xuat=2 ' -and $ve[0] -match 'loa=2 dau=2 ') "ATU ve, ve, Undo, ve: moi cho mot block" "$($lv[2]) / $($ve[0])"
  Kiem ([regex]::Matches($o, 'thi.t b. c. s. ri.ng .. b. xo. kh.i b.n v.').Count -eq 1 -and $o -notmatch 'v.n ...c nh.') "ATU xoa thiet bi da go so rieng: nhac mot lan" (($o -split "`r?`n" | Where-Object { $_ -match ' ri.ng ' }) -join ' | ')
} else { Kiem $false "ATU" "AMTHANH $($q.Count), ATVE $($ve.Count), VE $($lv.Count) (mong 3, 1, 3)" }
}
# ===== at2: hai mat bang cung ten tang (bao chay o x = 0, loa o x = 40 m); nguoi dung chep, doi thiet bi de xuat roi ve lai =====
if (Can 'at2') {
$d41 = Chay 'at2' @('OSMODE', '0', 'THU_TT_DUNG', 'AT2', 'PCCC_TT_AMTHANH', '-2000,-5000', '20000,8000', 'THU_TT_DUNG', 'KIEMATDX', 'PCCC_TT_AMTHANH_VE', '90000,6000', '', 'THU_TT_DUNG', 'KIEMAT',
  'THU_TT_DUNG', 'KIEMATCHEP', 'PCCC_TT_AMTHANH_VE', '90000,6000', '', 'THU_TT_DUNG', 'KIEMAT', 'THU_TT_DUNG', 'KIEMATDOI', 'PCCC_TT_AMTHANH_VE',
  'PCCC_TT_AMTHANH', '', 'THU_TT_DUNG', 'KIEMAT', 'PCCC_TT_AMTHANH_VE', '90000,6000', '', 'THU_TT_DUNG', 'KIEMAT',
  'PCCC_TT_AMTHANH', '38000,-5000', '60000,8000', 'PCCC_TT_AMTHANH_VE', '90000,-20000', '', 'THU_TT_DUNG', 'KIEMAT') 'sau l.n v. tr..c'
$q = Dong $d41 'AMTHANH'; $k = Dong $d41 'AMTHANH_KQ'; $ve = DongThu $d41 'ATVE'; $lv = Dong $d41 'AMTHANH_VE'
if ($q.Count -eq 3 -and $k.Count -eq 3 -and $ve.Count -eq 5 -and $lv.Count -eq 4) {
  Kiem ($q[0] -match 'phong=2 thiet_bi=1$' -and $ve[0] -match 'chuong=3 .*dau=1 nen_COI=1 nen_LOA=0 ') "AT2 mat bang bao chay: 1 chuong (ATVE dem ca ban copy de), them 1, 1 ban do" "$($q[0]) / $($ve[0])"
  Kiem ($lv[1] -match 'de_xuat=1 xoa_de_xuat=1 ' -and $ve[1] -match 'chuong=4 .*dau=2 ') "AT2 chep them roi ve lai: thay cai cua plugin, giu ban nguoi dung chep" "$($lv[1]) / $($ve[1])"
  # doi roi ve ngay: lenh dung (loi mong doi o tren), khong xoa gi. Quet lai: 1 chuong goc + 1 da doi + 1 chep, khong con de xuat
  Kiem ($q[1] -match 'thiet_bi=3$' -and $ve[2] -match 'chuong=4 .*dau=2 ') "AT2 doi roi ve ma chua quet: khong dat ve cho cu; quet lai nhan ca ba" "$($q[1]) / $($ve[2])"
  Kiem ($lv[2] -match 'de_xuat=0 xoa_de_xuat=0 ' -and $ve[3] -match 'chuong=4 ') "AT2 ve sau khi quet lai: khong dung toi thiet bi" "$($lv[2]) / $($ve[3])"
  Kiem ($q[2] -match 'phong=2 thiet_bi=1$' -and $ve[4] -match 'nen_COI=1 nen_LOA=1 ' -and $ve[4] -match '18-COI-T1@' -and $ve[4] -match '18-LOA-T1@') "AT2 ve mat bang loa cung ten tang: ban do chuong cua mat bang kia con nguyen" "$($q[2]) / $($ve[4])"
} else { Kiem $false "AT2" "AMTHANH $($q.Count), KQ $($k.Count), ATVE $($ve.Count), VE $($lv.Count) (mong 3, 3, 5, 4)" }
}
Write-Host "Thu muc: $T"
if ($script:loi) { Write-Host "CO $($script:loi) LOI"; exit 1 }
Write-Host "TAT CA DAT"
exit 0
