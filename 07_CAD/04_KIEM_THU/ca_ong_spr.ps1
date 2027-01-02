# Ca thu thao tac spec "tuyen" kieu "spr" (07_CAD\09_PCCC\03_CHUA_CHAY\cad\OngSpr.cs). Chay le: chay_thu.ps1 -Chi ong_spr. Khong dat bien $t, $loi, $c, $f (de bien cua bo thu).
# Moi mat bang mot khung x0 cach nhau 200 m. Do lai bang AutoLISP doc dinh polyline trong ban ve, khong dung so cua plugin. Ban ve met: k = 0.001.
try {
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"; $env:TKPCCC_TT_DIR = "$GOC\07_CAD\19_TINH_TOAN_PCCC"
function OsP($x0, $k, $ds) { '[' + (($ds | ForEach-Object { "[$(($x0 + $_[0]) * $k),$($_[1] * $k)]" }) -join ',') + ']' }
function OsVung($x0, $k, $v) { "{`"op`":`"net`",`"l`":`"PCCC_VUNG`",`"kin`":true,`"p`":$(OsP $x0 $k @(($v[0], $v[1]), ($v[2], $v[1]), ($v[2], $v[3]), ($v[0], $v[3])))}" }
function OsDat($x0, $k, $ma, $ds) { "{`"op`":`"dat`",`"ma`":`"$ma`",`"p`":$(OsP $x0 $k $ds)}" }
function OsChu($x0, $k, $x, $y, $chu) { "{`"op`":`"chu`",`"l`":`"KT_CHU`",`"p`":[$(($x0 + $x) * $k),$($y * $k)],`"cao`":$(250 * $k),`"t`":`"$chu`"}" }
function OsTuyen($x0, $k, $h, $nguon, $them) { "{`"op`":`"tuyen`",`"kieu`":`"spr`",`"hop`":[$(($x0 + $h[0]) * $k),$($h[1] * $k),$(($x0 + $h[2]) * $k),$($h[3] * $k)],`"nguon`":$(OsP $x0 $k $nguon)$them}" }
function OsGhi($ten, $op) { "{`"ops`":[$($op -join ',')]}" | Set-Content -Encoding ascii "$T\$ten.json" }
$HL = 'H\u00c0NH LANG'
$osLuoi = @(foreach ($i in 0..11) { foreach ($j in 0..9) { , @((1500 + 3000 * $i), (1500 + 3000 * $j)) } })
$osHX = @(-100, -100, 36100, 30100); $osNX = @((-2000, 12000), (-2000, 18000))
$osHP = @(-100, -100, 24500, 14700); $osNP = @(, (-1000, 7300))
$osDauHl = @((2000, 7300), (7000, 7300), (12200, 7300), (17400, 7300), (22400, 7300))
function OsPhong($x0, $k, $bo) {   # 6 phong 2 x 2 dau, hanh lang 24,4 x 2,2 m co hoc cua 1,2 x 0,5 m; $bo: bo phong dau tien
  $op = @(); $dau = @($osDauHl)
  foreach ($a in @((0, 0), (8200, 0), (16400, 0), (0, 8600), (8200, 8600), (16400, 8600))) {
    if ($bo -and $a[0] -eq 0 -and $a[1] -eq 0) { continue }
    $op += OsVung $x0 $k @($a[0], $a[1], ($a[0] + 8000), ($a[1] + 6000))
    foreach ($q in @((2000, 1500), (6000, 1500), (2000, 4500), (6000, 4500))) { $dau += , @(($a[0] + $q[0]), ($a[1] + $q[1])) } }
  $op += "{`"op`":`"net`",`"l`":`"PCCC_VUNG`",`"kin`":true,`"p`":$(OsP $x0 $k @((0, 6200), (24400, 6200), (24400, 8400), (13000, 8400), (13000, 8900), (11800, 8900), (11800, 8400), (0, 8400)))}"
  $op += OsChu $x0 $k 9500 6750 $HL; $op += OsDat $x0 $k 'SPR_DAU_DOWN' $dau
  $op
}
# Dong "LOAI handle layer ten|cao x,y ..." cua moi polyline, block, chu.
$osLisp = (@'
(defun docos (o / s i e) (setq o (open o "w") s (ssget "X" '((0 . "LWPOLYLINE,INSERT,MTEXT"))) i 0)
 (if s (repeat (sslength s) (setq e (entget (ssname s i)) i (1+ i))
 (write-line (strcat (cdr (assoc 0 e)) " " (cdr (assoc 5 e)) " " (cdr (assoc 8 e)) " " (cond ((assoc 2 e) (cdr (assoc 2 e))) ((assoc 40 e) (rtos (cdr (assoc 40 e)) 2 4)) (T "-"))
 (apply 'strcat (mapcar '(lambda (p) (if (= (car p) 10) (strcat " " (rtos (cadr p) 2 6) "," (rtos (caddr p) 2 6)) "")) e))) o))) (close o) (princ))
'@) -replace '\r?\n', ''
function OsLay($ten) { "(docos `"$($T -replace '\\', '/')/$ten.txt`")" }
function OsDoc($ten) {
  foreach ($d in Get-Content "$T\$ten.txt") {
    $x = $d -split ' '; $p = @($x[4..($x.Count - 1)] | ForEach-Object { $a = $_ -split ','; , @([double]$a[0], [double]$a[1]) }); $dai = 0; $xeo = 0
    for ($i = 1; $i -lt $p.Count; $i++) { $dx = [Math]::Abs($p[$i][0] - $p[$i - 1][0]); $dy = [Math]::Abs($p[$i][1] - $p[$i - 1][1]); $dai += [Math]::Sqrt($dx * $dx + $dy * $dy); if ($dx -gt 1e-3 -and $dy -gt 1e-3) { $xeo++ } }
    [pscustomobject]@{ loai = $x[0]; h = $x[1]; lop = $x[2]; ten = $x[3]; p = $p; dai = $dai; xeo = $xeo; dong = $d } } }
function OsKhung($ds, $x0, $h, $y0 = 0) { @($ds | Where-Object { $_.p[0][0] -ge $x0 + $h[0] -and $_.p[0][0] -le $x0 + $h[2] -and $_.p[0][1] -ge $y0 + $h[1] -and $_.p[0][1] -le $y0 + $h[3] }) }
function OsOng($ds, $lop = 'PCCC_ONG_DN*') { @($ds | Where-Object { $_.loai -eq 'LWPOLYLINE' -and $_.lop -like $lop }) }
function OsM($ds) { [Math]::Round(($ds | Measure-Object dai -Sum).Sum, 3) }
function OsGan($a, $b, $sai = 1) { [Math]::Abs($a - $b) -le $sai }
function OsNgangTai($ong, $y) { @($ong | Where-Object { (OsGan $_.p[0][1] $y) -and (OsGan $_.p[1][1] $y) }).Count }
function OsDocTai($ong, $x) { @($ong | Where-Object { (OsGan $_.p[0][0] $x) -and (OsGan $_.p[1][0] $x) }).Count }
# So dau phun khong nam o dau mut ong nao.
function OsHo($ong, $dau) { $mut = @{}; foreach ($o in $ong) { foreach ($q in $o.p) { $mut["$([Math]::Round($q[0])),$([Math]::Round($q[1]))"] = 1 } }; @($dau | Where-Object { -not $mut["$([Math]::Round($_.p[0][0])),$([Math]::Round($_.p[0][1]))"] }).Count }
function OsDau($ds) { @($ds | Where-Object { $_.loai -eq 'INSERT' -and $_.ten -like 'SPR_DAU_*' }) }

$osNoc = '{"op":"mai","kieu":"keo","noc":[[199500,12000],[236500,12000]],"z_noc":8,"z_hien":6}'
$osLan = @((OsVung 600000 1 @(0, 0, 36000, 30000)), (OsDat 600000 1 'SPR_DAU_UP' $osLuoi), (OsVung 600000 1 @(0, -2400, 17000, -200)), (OsChu 600000 1 6000 -1900 $HL), (OsVung 600000 1 @(0, -8600, 8000, -2600)), (OsVung 600000 1 @(8200, -8600, 17000, -2600)),
  (OsDat 600000 1 'SPR_DAU_DOWN' @((2000, -4000), (6000, -4000), (10500, -4000), (14500, -4000), (2000, -1300), (10500, -1300))), (OsDat 600000 1 'SPR_DRENCHER' @((12000, 29500), (15000, 29500))))
$osVanh = @((OsVung 1000000 1 @(0, 0, 24000, 14000)), (OsVung 1000000 1 @(2000, 2000, 11900, 12000)), (OsVung 1000000 1 @(12100, 2000, 22000, 12000)), (OsChu 1000000 1 9000 1300 $HL),
  (OsDat 1000000 1 'SPR_DAU_DOWN' @((4500, 4500), (9400, 4500), (4500, 9500), (9400, 9500), (14600, 4500), (19500, 4500), (14600, 9500), (19500, 9500), (3000, 1000), (12000, 1000), (21000, 1000), (3000, 13000), (12000, 13000), (21000, 13000))))
$osNho = @(foreach ($i in 0..3) { foreach ($j in 0..3) { , @((1500 + 3000 * $i + $(if ($j -eq 3) { 400 } else { 0 })), (1500 + 3000 * $j)) } })
$osThang = @(OsPhong 1400000 1 $true) + @((OsVung 1400000 1 @(0, 2800, 8000, 6000)), (OsChu 1400000 1 3000 3500 'THANG B\u1ed8'), (OsVung 1400000 1 @(0, -4000, 8000, 2600)), (OsDat 1400000 1 'SPR_DAU_DOWN' @((2000, -500), (6000, -500))))
OsGhi 'os1' (@((OsVung 0 1 @(0, 0, 36000, 30000)), (OsDat 0 1 'SPR_DAU_UP' $osLuoi), (OsTuyen 0 1 $osHX $osNX ',"cao_ong":6.8'),
  (OsVung 200000 1 @(0, 0, 36000, 30000)), (OsDat 200000 1 'SPR_DAU_UP' $osLuoi), $osNoc, (OsTuyen 200000 1 $osHX $osNX ''),
  (OsVung 400000 1 @(0, 0, 36000, 5900)), (OsVung 400000 1 @(0, 6100, 36000, 30000)), (OsDat 400000 1 'SPR_DAU_UP' $osLuoi), (OsTuyen 400000 1 $osHX $osNX '')) + $osLan +
  @(OsTuyen 600000 1 @(-100, -8700, 36100, 30100) $osNX '') + (OsPhong 800000 1) + @(OsTuyen 800000 1 $osHP $osNP ',"cao_ong":3') + $osVanh + @((OsTuyen 1000000 1 @(-100, -100, 24100, 14100) @(, (-3000, 7000)) ''),
  (OsDat 1200000 1 'SPR_DAU_UP' $osNho), (OsTuyen 1200000 1 @(0, 0, 13000, 12000) @(, (-4000, 6000)) '')) + $osThang + @(OsTuyen 1400000 1 @(-100, -4100, 24500, 14700) @(, (-3000, 7300)) '') +
  (OsPhong 1600000 1) + @(OsTuyen 1600000 1 $osHP @(, (-3000, 7300)) (',"truc":' + (OsP 1600000 1 @((500, 6600), (24000, 6600), (24000, 8000), (500, 8000), (500, 6600))) + ',"qua":' + (OsP 1600000 1 @(, (4000, 3000))))) +
  @('{"op":"anh","hop":[-4000,-1000,37000,31000],"rong":2000}', '{"op":"anh","hop":[797000,-1000,826000,16000],"rong":2000}'))
OsGhi 'os2' @('{"op":"so_do_chua_chay","cao_ong":6.8,"khung":[[-3000,-1000],[37000,31000]],"tai":[0,-300000]}', '{"op":"so_do_chua_chay","cao_ong":3,"khung":[[797000,-1000],[826000,16000]],"tai":[0,-600000]}')
OsGhi 'os3' @('{"op":"ong","ma":"ONG_DN50","p":[[12000,2000],[12000,10000]]}', '{"op":"cum_van","hop":[-3000,-1000,37000,31000],"nguon":[[-2000,12000],[-2000,18000]]}', (OsTuyen 0 1 $osHX $osNX ',"cao_ong":6.8'))
$osSai = @((OsTuyen 800000 1 $osHP @() ''), (OsTuyen 800000 1 $osHP @((-1000, 7300), (-1000, 7900), (-1000, 6700)) ''), (OsTuyen 800000 1 @(50000, 0, 60000, 9000) $osNP ''), (OsTuyen 800000 1 $osHP $osNP ',"dn":"BC_KHOI"'),
  (OsTuyen 800000 1 $osHP $osNP ',"truc":[[[800500,6600],[824000,6600]],[[800500,8000],[824000,8000]]]'), (OsTuyen 800000 1 $osHP $osNP ',"qua":[[790000,0]]'), (OsTuyen 800000 1 $osHP $osNP ',"qua":[[804000,3000],[804000,2000]]'), (OsTuyen 1800000 1 @(-5000, -5000, 20000, 20000) $osNP ''))
OsGhi 'os4' (@(OsDat 1800000 1 'SPR_DAU_UP' @(foreach ($i in 0..3) { foreach ($j in 0..3) { , @((3000 * $i - 1200 * $j), (1200 * $i + 3000 * $j)) } })))
OsGhi 'os5' $osSai
OsGhi 'osm' ((OsPhong 0 0.001) + @(OsTuyen 0 0.001 $osHP $osNP ',"cao_ong":3'))
$osRa = ChayKb 'osmm' @($osLisp, 'PCCC_SPEC', "$T\os1.json", (OsLay 'osd1'), 'PCCC_SPEC', "$T\os2.json", 'OSMODE', '0', '_.ZOOM', '_E',
  '_.COPY', 'W', '-3000,-1000', '37000,31000', '', '0,0', '0,100000', 'PCCC_SPEC', "$T\os3.json", (OsLay 'osd3'), 'PCCC_SPEC', "$T\os4.json", (OsLay 'osd4'), 'PCCC_SPEC', "$T\os5.json", (OsLay 'osd5'))
$osRa2 = ChayKb 'osmet' @('INSUNITS', '6', $osLisp, 'PCCC_SPEC', "$T\osm.json", (OsLay 'osdm'))

$os1 = DocKq 'os1'; $osK = @($os1.tuyen); $osA = @(OsDoc 'osd1')
Kiem ($os1 -and $os1.ok -and $osK.Count -eq 9) "tuyen spr: 9 mat bang deu ve, khong loi ($(($os1.loi | ForEach-Object { "$($_.i) $($_.ly_do)" }) -join '; '))"
# --- xuong: hai ong chinh + hai ong bien thanh vong ---
$osX = OsKhung $osA 0 @(-3000, -1000, 37000, 31000); $osXo = OsOng $osX; $osXc = OsOng $osX 'PCCC_ONG_DN100'
Kiem ($osK[0].loi -eq 'gian' -and $osK[0].vong -eq 1 -and $osK[0].nhanh -eq 48 -and $osK[0].chua_noi.Count -eq 0 -and (OsNgangTai $osXc 6000) -eq 1 -and (OsNgangTai $osXc 24000) -eq 1 -and (OsDocTai $osXc 1000) -eq 1 -and (OsDocTai $osXc 35000) -eq 1) 'xuong 12 x 10: ong chinh y = 6000, 24000, ong bien x = 1000, 35000, mot vong, 48 nhanh'
Kiem ((OsGan (OsM $osXc) 110000) -and (OsGan (OsM (OsOng $osX 'PCCC_ONG_DN32')) 36000) -and (OsGan (OsM (OsOng $osX 'PCCC_ONG_DN25')) 252000) -and $osK[0].m.DN100 -eq 110 -and $osK[0].m.DN32 -eq 36 -and $osK[0].m.DN25 -eq 252) 'xuong: DN100 110 m, DN32 36 m, DN25 252 m; so bao ra bang so do trong ban ve'
Kiem ((OsHo $osXo (OsDau $osX)) -eq 0 -and ($osXo | Measure-Object xeo -Sum).Sum -eq 0) 'xuong: 120 dau deu nam o mut ong, khong ong xeo'
Kiem (@($osX | Where-Object { $_.ten -eq 'NUOC_MUI_TEN' }).Count -ge 6 -and @($osX | Where-Object { $_.loai -eq 'MTEXT' -and $_.lop -eq 'PCCC_NHAN' -and $_.ten -eq '250.0000' }).Count -ge 120) 'xuong: mui ten tren nguon va moi ong chinh, moi nhip nhanh mot chu cao 250'
# --- noc ---
$osN = OsOng (OsKhung $osA 200000 $osHX); $osNc = OsOng $osN 'PCCC_ONG_DN100'
Kiem ((OsNgangTai $osNc 6000) -eq 1 -and (OsNgangTai $osNc 21000) -eq 1 -and @($osN | Where-Object { $_.lop -ne 'PCCC_ONG_DN100' -and ($_.p[0][1] - 12000) * ($_.p[1][1] - 12000) -lt 0 }).Count -eq 0 -and "$($osK[1].canh_bao)" -notmatch 'ph\u1eb3ng') 'noc y = 12000: moi mai mot ong chinh (6000, 21000), khong nhanh nao bac qua noc'
# --- tuong giua hai hang dau ---
$osV = @(OsOng (OsKhung $osA 400000 $osHX) 'PCCC_ONG_DN100' | Where-Object { [Math]::Abs($_.p[0][1] - $_.p[1][1]) -lt 1 } | ForEach-Object { $_.p[0][1] })
Kiem ($osV.Count -ge 2 -and @($osV | Where-Object { $_ -gt 5900 -and $_ -lt 6100 }).Count -eq 0 -and @($osV | Where-Object { $_ -gt 4700 -and $_ -lt 7300 }).Count -eq 1) "ong chinh khong nam trong tuong y = 5900..6100 ($($osV -join ', '))"
# --- xuong co hanh lang goc ---
Kiem ($osK[3].loi -eq 'gian' -and "$($osK[3].canh_bao)" -match 'h\u00e0nh lang' -and "$($osK[3].canh_bao)" -match '2 .*SPR_DRENCHER' -and $osK[3].dau -eq 126) 'xuong co hanh lang o goc: di nhu gian rong, noi ro ly do, dem 2 dau ho khong noi'
# --- phong + hanh lang ---
$osH = OsKhung $osA 800000 @(-2000, -1000, 25500, 15000); $osHo2 = OsOng $osH; $osHc = OsOng $osH 'PCCC_ONG_DN80'
$osHv = @($osHc | Where-Object { @($_.p | Where-Object { $_[0] -lt 800000 }).Count -eq 0 })
Kiem ($osK[4].loi -eq 'hanh_lang' -and $osK[4].vong -eq 1 -and $osHv.Count -eq 4 -and @($osHv | Where-Object { @($_.p | Where-Object { $_[1] -lt 6200 -or $_[1] -gt 8400 }).Count }).Count -eq 0 -and (OsGan (OsM $osHv) 50400)) 'phong: mot vong 4 canh nam gon trong hanh lang, bo hoc cua'
Kiem ((OsHo $osHo2 (OsDau $osH)) -eq 0 -and (OsDau $osH).Count -eq 29 -and $osK[4].nhanh -eq 17 -and ($osHo2 | Measure-Object xeo -Sum).Sum -eq 0) 'phong: 29 dau deu noi, 12 nhanh vao phong + 5 dau hanh lang, khong ong xeo'
Kiem ("$($osK[4].canh_bao)" -match '5\.2\.24' -and "$($osK[0].canh_bao)" -notmatch '5\.2\.24') 'mot nguon: nhac 02 duong cap; hai nguon thi khong nhac'
Kiem ($osK[5].loi -eq 'hanh_lang' -and $osK[5].vong -eq 1 -and $osK[5].ong_chinh.Count -eq 4 -and $osK[5].chua_noi.Count -eq 0) 'hanh lang vanh quanh hai phong: mot vong, du dau'
# --- khu nho ---
$osS = OsKhung $osA 1200000 @(-5000, -1000, 14000, 13000)
Kiem ($osK[6].vong -eq 0 -and $osK[6].ong_chinh.Count -eq 1 -and $osK[6].nhanh -eq 8 -and $osK[6].m.DN65 -gt 0 -and (OsHo (OsOng $osS) (OsDau $osS)) -eq 0 -and "$($osK[6].canh_bao)" -match 'PCCC_VUNG') 'khu 16 dau mot nguon: mot ong chinh cut DN65; dau lech cot 0,4 m re ngang vao 8 nhanh; nhac chua co vung'
# --- buong thang chan giua ---
$osB = OsOng (OsKhung $osA 1400000 @(-100, -4100, 24500, 14700))
Kiem ($osK[7].loi -eq 'hanh_lang' -and $osK[7].chua_noi.Count -eq 2 -and @($osB | Where-Object { $a = $_; $a.p[0][0] -lt 1408000 -and ([Math]::Min($a.p[0][1], $a.p[1][1]) -lt 5900) -and ([Math]::Max($a.p[0][1], $a.p[1][1]) -gt 2900) }).Count -eq 0) 'buong thang giua phong va hanh lang: khong ong nao di qua, 2 dau vao chua_noi'
# --- khai truc + qua ---
$osQ = OsOng (OsKhung $osA 1600000 @(-100, -100, 24500, 14700))
Kiem ($osK[8].loi -eq 'khai' -and $osK[8].vong -eq 1 -and $osK[8].chua_noi.Count -eq 0 -and $osK[8].ong_chinh.Count -eq 4 -and (OsDocTai $osQ 1604000) -ge 1 -and (OsDocTai @($osQ | Where-Object { $_.p[1][1] -lt 6500 }) 1602000) -eq 0) 'khai truc + qua: giu dung ong chinh, phong thu nhat ve ong gop x = 4000'
# --- so do thuy luc doc lai mang ---
$os2 = DocKq 'os2'; $osT1 = $os2.doc[0]; $osT2 = $os2.doc[1]
Kiem ($os2.ok -and $osT1.dau_phun -eq 120 -and $osT2.dau_phun -eq 29 -and (OsGan $osT1.ong_m ((OsM $osXo) / 1000) 0.5) -and (OsGan $osT2.ong_m ((OsM $osHo2) / 1000) 0.5) -and "$($osT1.canh_bao) $($osT2.canh_bao)" -notmatch 'n\u1ed1i \u1ed1ng|T\u1ef1 n\u1ed1i|ch\u1eef DN') "so_do_chua_chay doc du mang, khong dut noi, chu DN dung ong ($($osT1.canh_bao) $($osT2.canh_bao))"
# --- goi lai ---
$os3 = DocKq 'os3'; $osD3 = @(OsDoc 'osd3'); $osX3 = OsKhung $osD3 0 @(-3000, -1000, 37000, 31000); $osX4 = OsKhung $osD3 0 @(-3000, -1000, 37000, 31000) 100000
Kiem ($os3.ok -and $os3.tuyen[0].thay -gt 0 -and (OsOng $osX3).Count -eq $osXo.Count + 2 -and @(OsOng $osX3 'PCCC_ONG_DN50').Count -eq 2 -and (OsOng $osX4).Count -eq $osXo.Count -and @($osX4).Count -eq @($osX).Count -and @($osX3 | Where-Object loai -eq 'MTEXT').Count -le @($osX | Where-Object loai -eq 'MTEXT').Count + 4) 'goi lai: thay tron mang cu, giu ong ve tay, ong xa cua cum_van va tang chep sang cho khac'
Kiem ("$($os3.tuyen[0].canh_bao)" -match '\u1ed1ng c\u00f3 s\u1eb5n') 'ong ve tay cat ong moi: co canh bao'
Kiem ("$($os3.tuyen[0].canh_bao)" -match 'hong_nuoc.*cum_van' -and "$($osK[0].canh_bao)" -notmatch 'cum_van') 'goi lai khi da co cum van: nhac goi lai hong_nuoc, cum_van; chua co van thi khong nhac'
# --- sai dau vao ---
$os5 = DocKq 'os5'; $osTruoc = (OsDoc 'osd4' | ForEach-Object dong | Sort-Object) -join "`n"; $osSau = (OsDoc 'osd5' | ForEach-Object dong | Sort-Object) -join "`n"
Kiem ($os5.loi.Count -eq 8 -and $os5.ve -eq 0 -and $os5.xoa -eq 0 -and $osTruoc -eq $osSau -and $os5.loi[0].ly_do -match 'nguon' -and $os5.loi[2].ly_do -match 'SPR_DAU' -and $os5.loi[3].ly_do -match 'dn' -and $os5.loi[4].ly_do -match 'truc' -and $os5.loi[5].ly_do -match 'qua' -and $os5.loi[6].ly_do -match 'qua' -and $os5.loi[7].ly_do -match 'xi\u00ean') "dau vao sai: 8 loi, mang cu con nguyen ($(($os5.loi | ForEach-Object ly_do) -join '; '))"
# --- ban ve met ---
$osm = DocKq 'osm'; $osDm = @(OsDoc 'osdm')
Kiem ($osm.ok -and $osm.tuyen[0].m.DN80 -eq $osK[4].m.DN80 -and $osm.tuyen[0].m.DN25 -eq $osK[4].m.DN25 -and @($osDm | Where-Object { $_.lop -eq 'PCCC_NHAN' -and $_.ten -eq '0.2500' }).Count -ge 12 -and (OsGan (OsM (OsOng $osDm)) ((OsM $osHo2) / 1000) 0.01)) 'ban ve met: cung so met, chu cao 0,25'
# --- ca chuoi tren khung nhin xoay 90 do: dinh nghia SPR_DAU_DOWN cu khong ai dung, tuyen + cum_van + bang ky hieu + so do + boc ---
$osNg2 = @((-6000, 6900), (-6000, 7700)); $osHX2 = '[-6500,-100,24500,14700]'
OsGhi 'ox1' ((OsPhong 0 1) + @((OsTuyen 0 1 @(-6500, -100, 24500, 14700) $osNg2 ',"cao_ong":3'), "{`"op`":`"cum_van`",`"hop`":$osHX2,`"nguon`":$(OsP 0 1 $osNg2),`"kieu`":`"fs`"}", '{"op":"kt","l":"PCCC_KT","p1":[2000,1500],"p2":[2000,4500],"cach":500,"cao":250}',
  '{"op":"bang","loai":"ky_hieu","p":[60000,0]}', '{"op":"so_do_chua_chay","cao_ong":3,"khung":[[-6500,-1000],[26000,16000]],"nguon":[[-6000,6900],[-6000,7700]],"tai":[0,-300000]}', '{"op":"boc"}'))
OsGhi 'ox2' @("{`"op`":`"so_do`",`"he`":`"spr`",`"p`":[5000,-290000],`"truc`":[`"ONG_DN80`",`"ONG_DN80`"],`"tang`":[{`"ten`":`"T1`",`"cot`":0,`"hop`":$osHX2},{`"ten`":`"MAI`",`"cot`":3900}]}")
OsGhi 'ox3' @("{`"op`":`"cum_van`",`"hop`":$osHX2,`"nguon`":$(OsP 0 1 $osNg2)}", '{"op":"so_do_chua_chay","cao_ong":3,"khung":[[-6500,-1000],[26000,16000]],"nguon":[[-6000,6900],[-6000,7700]],"nhom":"2","tai":[0,-300000]}')
$osLispX = (@'
(defun nguoc (o / tw s i e v a n m d k b) (setq tw (getvar "VIEWTWIST") s (ssget "X" '((0 . "MTEXT") (8 . "PCCC_NHAN"))) i 0 n 0)
 (repeat (sslength s) (setq v (cdr (assoc 11 (entget (ssname s i)))) i (1+ i) a (+ tw (atan (cadr v) (car v)))) (if (or (< (cos a) -0.01) (and (< (abs (cos a)) 0.01) (< (sin a) 0))) (setq n (1+ n))))
 (setq d (ssget "X" '((0 . "DIMENSION"))) k (cdr (assoc 51 (entget (ssname d 0)))) m 0 b (cdr (assoc -2 (tblsearch "BLOCK" "SPR_DAU_DOWN"))))
 (while b (setq m (1+ m) b (entnext b))) (setq o (open o "w")) (write-line (strcat (itoa (sslength s)) " " (itoa n) " " (rtos tw 2 3) " " (if k (rtos k 2 3) "0") " " (itoa m)) o) (close o) (princ))
'@) -replace '\r?\n', ''
$osCu = '(progn (entmake ''((0 . "BLOCK") (2 . "SPR_DAU_DOWN") (70 . 2) (10 0. 0. 0.))) (entmake ''((0 . "LINE") (8 . "0") (10 0. 0. 0.) (11 9. 0. 0.))) (entmake ''((0 . "ATTDEF") (8 . "0") (10 0. 0. 0.) (40 . 1.) (1 . "SPR_DAU_DOWN") (3 . "MA_VT") (2 . "MA_VT") (70 . 3))) (entmake ''((0 . "ENDBLK"))) (princ))'
$osRaX = ChayKb 'osxoay' @($osCu, $osLisp, $osLispX, '_.UCS', '_Z', '90', '_.PLAN', '_C', '_.UCS', '_W', 'PCCC_SPEC', "$T\ox1.json", "(nguoc `"$($T -replace '\\', '/')/oxn.txt`")", 'PCCC_SPEC', "$T\ox2.json", 'PCCC_SPEC', "$T\ox3.json",
  '(foreach n ''("CONG_TAC_DONG" "VAN_BAO_DONG") (setq s (ssget "X" (list (cons 2 (strcat "PCCC_SD_" n))))) (princ (strcat "\n#" n "=" (itoa (if s (sslength s) 0)) "#")))', (OsLay 'osdx'))
$ox = DocKq 'ox1'; $oxn = (Get-Content "$T\oxn.txt") -split ' '; $oxb = @($ox.doc | Where-Object { $_.gi -eq 'boc' })[0].dong
function OsMon($ma) { ($oxb | Where-Object { $_.ma -eq $ma } | Measure-Object dung -Sum).Sum }
Kiem ($ox.ok -and $ox.loi.Count -eq 0 -and (OsMon 'SPR_CTDC') -eq 2 -and (OsMon 'SPR_DAU_DOWN') -eq 29 -and (OsMon 'SPR_VAN_OSY_DN80') -eq 2) "chuoi tuyen, cum_van, bang, boc: 2 FS, 2 van, 29 dau, khong dem bang ky hieu ($(OsMon 'SPR_CTDC') $(OsMon 'SPR_VAN_OSY_DN80') $(OsMon 'SPR_DAU_DOWN'); $($ox.loi.ly_do))"
$oxs = @($ox.doc | Where-Object { $_.op -eq 'so_do_chua_chay' })[0]; Kiem ($oxs.dau_phun -eq 29 -and "$($oxs.canh_bao)" -notmatch 'n\u1ed1i \u1ed1ng|T\u1ef1 n\u1ed1i|c\u1ee5t') "so_do_chua_chay nhan mang co cum van, khong dut noi ($($oxs.canh_bao))"
Kiem ([Math]::Abs([double]$oxn[2]) -gt 1 -and [int]$oxn[0] -gt 10 -and [int]$oxn[1] -eq 0 -and $oxn[3] -ne '0') "khung nhin xoay: $($oxn[0]) chu co ong, $($oxn[1]) chu lon nguoc, kich thuoc co huong ngang $($oxn[3])"
Kiem ([int]$oxn[4] -gt 4) "dinh nghia SPR_DAU_DOWN cu khong ai dung duoc thay bang hinh thu vien ($($oxn[4]) net)"
Kiem ((DocKq 'ox2').loi[0].ly_do -match '\u0111\u00e8') "so_do de len so do da ve: bao loi kem cho dat khac ($((DocKq 'ox2').loi[0].ly_do))"
Kiem ((DocKq 'ox3').ok -and "$osRaX" -match '#CONG_TAC_DONG=0#' -and "$osRaX" -match '#VAN_BAO_DONG=3#') "doi cum_van sang av: so do khong gian ve mot van bao dong (hai cai nua la o bang ky hieu cua hai so do), het cong tac dong chay ($([regex]::Matches("$osRaX", '#\w+=\d+#').Value); $((DocKq 'ox3').loi.ly_do))"
$osCd = @((DocKq 'ox3').doc | Where-Object { $_.op -eq 'so_do_chua_chay' })[0].dau_chu_dao; $osXa = @((DocKq 'ox3').doc | Where-Object { $_.op -eq 'cum_van' })[0].xa.p; $osDx = @(OsDoc 'osdx'); $osAp = @(foreach ($m in 'DH_AP', 'SPR_VAN_XK') { $osDx | Where-Object { $_.loai -eq 'INSERT' -and $_.ten -eq $m -and $_.p[0][0] -lt 26000 } | ForEach-Object { [Math]::Round([Math]::Sqrt([Math]::Pow($_.p[0][0] - $osCd[0], 2) + [Math]::Pow($_.p[0][1] - $osCd[1], 2))) } })
Kiem ($osCd -and $osAp.Count -eq 2 -and ($osAp | Measure-Object -Maximum).Maximum -lt 2600) "so_do_chua_chay: dong ho ap, van xa khi dat theo dau phun chu dao ($($osCd -join ','); cach $($osAp -join ' ') mm; dau xa nhat $($osXa -join ','))"
# --- soat 02/01: gian lech luoi, 3 hang mot nguon, 2 hang, hai mat bang khong ten, cot khong to, ong nguon ngan co cao_ong, MIRROR, net chep le ---
function OsLuoi($x, $n, $bx, $y, $m) { foreach ($i in 0..($n - 1)) { foreach ($j in 0..($m - 1)) { , @(($x + $bx * $i), ($y + 3000 * $j)) } } }
$osHN = @(-100, -100, 24100, 12100); $osNN = @((-1500, 5000), (-1500, 8000))
OsGhi 'os6' @((OsVung 0 1 @(0, 0, 36000, 12000)), (OsVung 0 1 @(0, 12200, 36000, 24200)), (OsDat 0 1 'SPR_DAU_UP' (OsLuoi 1500 12 3000 1500 4)), (OsDat 0 1 'SPR_DAU_UP' (OsLuoi 2000 11 3200 13700 4)), (OsTuyen 0 1 @(-100, -100, 36100, 24300) $osNX ''),
  (OsVung 200000 1 @(0, 0, 48000, 9000)), (OsDat 200000 1 'SPR_DAU_UP' (OsLuoi 1500 16 3000 1500 3)), (OsTuyen 200000 1 @(-100, -100, 48100, 9100) @(, (-4000, 4500)) ''),
  (OsVung 400000 1 @(0, 0, 45000, 6000)), (OsDat 400000 1 'SPR_DAU_UP' (OsLuoi 1500 15 3000 1500 2)), (OsTuyen 400000 1 @(-100, -100, 45100, 6100) @(, (-4000, 3000)) ''),
  (OsVung 600000 1 @(0, 0, 24000, 12000)), ((OsVung 600000 1 @(6000, 2800, 6400, 3200)) -replace 'PCCC_VUNG', 'KT_COT'), (OsDat 600000 1 'SPR_DAU_UP' (OsLuoi 1500 8 3000 1500 4)), (OsTuyen 600000 1 $osHN $osNN ',"cao_ong":3.2'),
  (OsVung 800000 1 @(0, 0, 21000, 12000)), (OsVung 800000 1 @(30000, 0, 51000, 12000)), (OsDat 800000 1 'SPR_DAU_UP' (OsLuoi 1500 7 3000 1500 4)), (OsDat 800000 1 'SPR_DAU_UP' (OsLuoi 31500 7 3000 1500 4)), (OsTuyen 800000 1 @(-100, -100, 51100, 12100) $osNN ''),
  (OsVung 1000000 1 @(0, 0, 24000, 12000)), (OsDat 1000000 1 'SPR_DAU_UP' (OsLuoi 1500 8 3000 1500 4)), (OsTuyen 1000000 1 $osHN @((3000, -3000), (6000, -3000)) ''),
  (OsVung 1200000 1 @(0, 0, 72000, 3000)), (OsDat 1200000 1 'SPR_DAU_UP' (OsLuoi 1500 24 3000 1500 1)), (OsTuyen 1200000 1 @(-100, -100, 72100, 3100) @(, (-4000, 1500)) ''),
  (OsVung 1400000 1 @(0, 0, 12000, 12000)), (OsDat 1400000 1 'SPR_DAU_UP' (OsLuoi 1500 4 3000 1500 4)), (OsTuyen 1400000 1 @(-100, -100, 12100, 12100) @(, (-4000, 6000)) (',"qua":' + (OsP 1400000 1 @(, (3000, 3000))))),
  (OsVung 1600000 1 @(0, 0, 24000, 28000)), (OsDat 1600000 1 'SPR_DAU_UP' (OsLuoi 1500 8 3000 1500 6)), (OsTuyen 1600000 1 @(-100, -100, 24100, 28100) @((-4000, 4000), (-4000, 8000)) ''),
  (OsVung 1800000 1 @(0, 0, 60000, 12000)), (OsDat 1800000 1 'SPR_DAU_UP' ((OsLuoi 1500 8 3000 1500 4) + (OsLuoi 25500 12 3000 6000 1))), (OsTuyen 1800000 1 @(-100, -100, 60100, 12100) @(, (-4000, 6000)) (',"truc":[' + (OsP 1800000 1 @((500, 3000), (23500, 3000), (23500, 9000), (500, 9000), (500, 3000))) + ',' + (OsP 1800000 1 @((23500, 6000), (59000, 6000))) + ']')),
  (OsVung 2000000 1 @(0, 0, 12500, 9000)), (OsDat 2000000 1 'SPR_DAU_UP' ((OsLuoi 1500 4 3000 1700 3) + @(, @(11700, 7700)))), (OsDat 2000000 1 'SPR_DAU_DOWN' @(, @(5000, 4700))), (OsTuyen 2000000 1 @(-100, -100, 12600, 9100) @(, (-4000, 1000)) (',"truc":[' + (OsP 2000000 1 @((500, 1000), (12000, 1000))) + ']')))
OsGhi 'os9' @(, (OsTuyen 1600000 1 @(-100, -100, 24100, 28100) @((-4000, 4000), (-4000, 8000)) ''))
OsGhi 'os7' @(, (OsTuyen 1000000 1 $osHN @((3000, -3000), (6000, -3000)) ''))
OsGhi 'os8' @(, (OsTuyen 1000000 1 @(24900, -100, 49100, 12100) @((46000, -3000), (43000, -3000)) ''))
$osRa3 = ChayKb 'osbac' @($osLisp, 'PCCC_SPEC', "$T\os6.json", 'OSMODE', '0', '_.ZOOM', '_E', '_.MIRROR', '_W', '998000,-4000', '1024200,13000', '', '1024500,0', '1024500,100', '_N',
  '(progn (setq s (ssget "X" (list (cons 2 "NUOC_MUI_TEN") (cons -4 ">=,*,*") (list 10 998000.0 0.0 0.0) (cons -4 "<=,*,*") (list 10 1024400.0 0.0 0.0)))) (command "_.COPY" (ssname s 0) "" "0,0" "700,1100") (princ))',
  '(progn (setq s (ssget "_W" ''(1606700.0 11300.0) ''(1608300.0 17000.0) ''((-3 ("TKPCCC_ONG_SPR"))))) (command "_.COPY" s "" "_D" "0,10000") (princ))',
  '(progn (setq s (ssget "_C" ''(1603900.0 2990.0) ''(1604100.0 3010.0) ''((8 . "PCCC_ONG_DN80")))) (command "_.OFFSET" "700" (list (ssname s 0) (list 1604000.0 3000.0 0.0)) (list 1604000.0 9000.0 0.0) "") (command "_.BREAK" (list (ssname s 0) (list 1604000.0 3000.0 0.0)) (list 1604600.0 3000.0 0.0)) (princ))',
  (OsLay 'osd6'), 'PCCC_SPEC', "$T\os7.json", (OsLay 'osd7'), 'PCCC_SPEC', "$T\os8.json", (OsLay 'osd8'), 'PCCC_SPEC', "$T\os9.json", (OsLay 'osd9'))
$os6 = DocKq 'os6'; $osB6 = @($os6.tuyen)
Kiem ($osB6[0].vong -eq 1 -and (@($osB6[0].ong_chinh | ForEach-Object { if ([Math]::Abs($_[0][1] - $_[1][1]) -lt 1) { $_[0][1] } } | Sort-Object) -join ',') -eq '6000,18200') "hai gian lech luoi: moi gian mot ong chinh ($($osB6[0].ong_chinh | ConvertTo-Json -Compress))"
Kiem ($osB6[1].vong -eq 1 -and $osB6[1].chua_noi.Count -eq 0 -and "$($osB6[1].canh_bao)" -notmatch 'c\u1ee5t') '3 hang 48 dau, mot nguon: khep vong'
Kiem ($osB6[2].vong -eq 0 -and "$($osB6[2].canh_bao)" -match 'c\u1ee5t g\u00e1nh 30 ') '2 hang 30 dau, mot nguon: ong cut, co canh bao so dau'
Kiem ("$($osB6[3].canh_bao)" -match 'kh\u00f4ng t\u00f4 \u0111\u1eb7c') 'ong chinh qua hinh co cot khong to: co canh bao'
$osD6 = @(OsDoc 'osd6'); Kiem (@(OsKhung $osD6 598000 @(0, 4000, 2400, 9000) | Where-Object loai -eq 'MTEXT').Count -eq 2) 'ong nguon 2,5 m co cao_ong: van ghi chu DN'
Kiem ($os6.loi.Count -eq 1 -and $os6.loi[0].ly_do -match 'c\u1ee5m v\u00f9ng' -and (OsOng (OsKhung $osD6 800000 @(-3000, -1000, 52000, 13000))).Count -eq 0) 'hai mat bang khong ten trong mot hop: bao loi, khong ve'
$osD7 = @(OsDoc 'osd7'); $osD8 = @(OsDoc 'osd8'); $osKG = @(-2000, -4000, 24400, 13000); $osKL = @(24600, -4000, 51000, 13000)
$osDem = { param($ds, $k) $v = @(OsKhung $ds 1000000 $k); "$((OsOng $v).Count) $(@($v | Where-Object ten -eq 'NUOC_MUI_TEN').Count) $(@($v | Where-Object loai -eq 'MTEXT').Count)" }
Kiem ((& $osDem $osD6 $osKL) -eq (& $osDem $osD7 $osKL) -and (& $osDem $osD7 $osKG) -eq (& $osDem $osD6 $osKG) -and "$((DocKq 'os7').tuyen[0].canh_bao)" -match '1 n\u00e9t ch\u00e9p l\u1ebb') "MIRROR nua nha roi goi lai nua goc: nua lat con nguyen, mui ten nguoi dung chep con nguyen ($(& $osDem $osD6 $osKL) / $(& $osDem $osD7 $osKL); $(& $osDem $osD6 $osKG) / $(& $osDem $osD7 $osKG))"
Kiem ((OsOng (OsKhung $osD8 1000000 $osKL)).Count -eq (OsOng (OsKhung $osD6 1000000 $osKL)).Count -and (DocKq 'os8').tuyen[0].thay -gt 60) 'goi lai o nua lat: thay tron mang lat, khong con ong cu'
Kiem ("$($osB6[5].canh_bao)" -match 'c\u1ee5t g\u00e1nh 24 ' -and "$($osB6[6].canh_bao)" -notmatch 'c\u1ee5t g\u00e1nh') "mot hang 24 dau nam tren ong chinh: bao 24; 16 dau co qua: khong bao ($($osB6[5].canh_bao) / $($osB6[6].canh_bao))"
Kiem ($osB6[8].vong -eq 1 -and $osB6[8].chua_noi.Count -eq 0 -and "$($osB6[8].canh_bao)" -match '\u0111o\u1ea1n \u1ed1ng ch\u00ednh c\u1ee5t g\u00e1nh 12 ') "mang vong co duoi cut 12 dau nam tren ong: dem du ($($osB6[8].vong) $($osB6[8].canh_bao -join ' | '))"
# 4 nhip dau nhanh + 1 chu ong chinh; nhanh thu 5 chi co mot dau, DN25 tu dau toi cuoi
$osCh = @(OsKhung $osD6 2000000 @(-100, 1100, 12600, 9100) | Where-Object { $_.loai -eq 'MTEXT' -and $_.lop -eq 'PCCC_NHAN' -and $_.p[0][1] -lt 1700 }).Count
Kiem ($osB6[9].nhanh -eq 5 -and $osCh -eq 5 -and "$($osB6[9].canh_bao)" -match '1 c\u1eb7p \u0111\u1ea7u phun c\u00e1ch nhau d\u01b0\u1edbi 1,5 m, g\u1ea7n nh\u1ea5t 1,2 m') "nhip dau nhanh 0,7 m ngan hon chu van co chu co ong; dem cap dau gan nhau, bo qua dau len canh dau xuong ($($osB6[9].nhanh) nhanh, $osCh chu; $($osB6[9].canh_bao -join ' | '))"
$osKC = @(-4500, -100, 24100, 28100); $osOc = OsOng (OsKhung $osD6 1600000 $osKC); $osOm = OsOng (OsKhung (OsDoc 'osd9') 1600000 $osKC)
Kiem ($osOc.Count -eq 59 -and $osOm.Count -eq 58 -and (OsM (OsOng $osOm 'PCCC_ONG_DN80')) -eq 100000 -and (OsM (OsOng $osOm 'PCCC_ONG_DN25')) -eq 102000 -and "$((DocKq 'os9').tuyen[0].canh_bao)" -match '8 n\u00e9t ch\u00e9p l\u1ebb') "COPY mot nhanh, OFFSET mot ong: con nguyen, co bao; manh BREAK: thay cung mang cu ($($osOc.Count) $($osOm.Count) $(OsM (OsOng $osOm 'PCCC_ONG_DN80')) $(OsM (OsOng $osOm 'PCCC_ONG_DN25')) $((DocKq 'os9').tuyen[0].canh_bao))"
} catch { Kiem $false "ong_spr: $($_.Exception.Message) (dong $($_.InvocationInfo.ScriptLineNumber))" }
