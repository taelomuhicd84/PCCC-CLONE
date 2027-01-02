# Ca thu thao tac spec "day_bc" (07_CAD\09_PCCC\02_BAO_CHAY\cad\DayBc.cs). Chay le: chay_thu.ps1 -Chi day_bc. Khong dat bien $t, $loi, $c, $f (de bien cua bo thu).
# Mat bang: 3 phong 8 x 6 m + hanh lang 24,4 x 2,2 m (4 PCCC_VUNG cach nhau 0,2 m), tu BC_TT giua hanh lang. Toa do mm x $k (ban ve met: k = 0.001).
# Doi chieu chieu dai bang AutoLISP doc dinh polyline trong ban ve, khong dung so cua plugin.
try { # ket qua rong (thao tac hong) thi bao do o day, khong ngat ca bo thu
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"
function DayBcP($x0, $k, $ds) { '[' + (($ds | ForEach-Object { "[$(($x0 + $_[0]) * $k),$($_[1] * $k)]" }) -join ',') + ']' }
function DayBcHop($x0, $k, $h) { "[$(($x0 + $h[0]) * $k),$($h[1] * $k),$(($x0 + $h[2]) * $k),$($h[3] * $k)]" }
function DayBcTang($x0, $k, $tb) {
  $op = foreach ($v in @((0, 0, 8000, 6000), (8200, 0, 16200, 6000), (16400, 0, 24400, 6000), (0, 6200, 24400, 8400))) {
    "{`"op`":`"net`",`"l`":`"PCCC_VUNG`",`"kin`":true,`"p`":$(DayBcP $x0 $k @(($v[0], $v[1]), ($v[2], $v[1]), ($v[2], $v[3]), ($v[0], $v[3])))}" }
  foreach ($m in $tb) { $op += "{`"op`":`"dat`",`"ma`":`"$($m[0])`",`"p`":$(DayBcP $x0 $k $m[1])}" }
  $op -join ','
}
function DayBcDay($x0, $k, $hop, $them) { "{`"op`":`"day_bc`",`"hop`":$(DayBcHop $x0 $k $hop)$them}" }
function DayBcGhi($ten, $op) { "{`"ops`":[$op]}" | Set-Content -Encoding ascii "$T\$ten.json" }
# Dong "LOAI handle layer ten x,y x,y ..." cua moi polyline, block trong ban ve.
$dbLisp = (@'
(defun docday (o / s i e) (setq o (open o "w") s (ssget "X" '((0 . "LWPOLYLINE,INSERT"))) i 0)
 (if s (repeat (sslength s) (setq e (entget (ssname s i)) i (1+ i))
 (write-line (strcat (cdr (assoc 0 e)) " " (cdr (assoc 5 e)) " " (cdr (assoc 8 e)) " " (if (assoc 2 e) (cdr (assoc 2 e)) "-")
 (apply 'strcat (mapcar '(lambda (p) (if (= (car p) 10) (strcat " " (rtos (cadr p) 2 6) "," (rtos (caddr p) 2 6)) "")) e))) o))) (close o) (princ))
'@) -replace '\r?\n', ''
$dbDoc = { param($ten) "(docday `"$($T -replace '\\', '/')/$ten.txt`")" }
function DayBcDoc($ten) {
  if (-not (Test-Path "$T\$ten.txt")) { return }
  foreach ($d in Get-Content "$T\$ten.txt") {
    $x = $d -split ' '; $p = @($x[4..($x.Count - 1)] | ForEach-Object { $a = $_ -split ','; , @([double]$a[0], [double]$a[1]) })
    $dai = 0; $xeo = 0
    for ($i = 1; $i -lt $p.Count; $i++) { $dx = [Math]::Abs($p[$i][0] - $p[$i - 1][0]); $dy = [Math]::Abs($p[$i][1] - $p[$i - 1][1]); $dai += [Math]::Sqrt($dx * $dx + $dy * $dy); if ($dx -gt 1e-4 -and $dy -gt 1e-4) { $xeo++ } }
    [pscustomobject]@{ loai = $x[0]; h = $x[1]; lop = $x[2]; ten = $x[3]; p = $p; dai = $dai; xeo = $xeo; dong = $d }
  }
}
# Day / dien tro cua mot khung nha [x1, x2] x [y1, y2] (moi dinh nam trong khung).
function DayBcTrong($ds, $x1, $x2, $y1, $y2) { @($ds | Where-Object { -not @($_.p | Where-Object { $_[0] -lt $x1 -or $_[0] -gt $x2 -or $_[1] -lt $y1 -or $_[1] -gt $y2 }) }) }
function DayBcLop($ds, $lop) { @($ds | Where-Object { $_.loai -eq 'LWPOLYLINE' -and $_.lop -eq $lop }) }
function DayBcTong($ds) { [Math]::Round(($ds | Measure-Object dai -Sum).Sum, 4) }
function DayBcBang($a, $b, $sai) { [Math]::Abs($a - $b) -le $sai }
function DayBcQua($day, $diem) { @($diem | Where-Object { $d = $_; -not @($day | ForEach-Object { $_.p } | Where-Object { [Math]::Abs($_[0] - $d[0]) -lt 1e-4 -and [Math]::Abs($_[1] - $d[1]) -lt 1e-4 }) }).Count -eq 0 }

$dbThuong = @(@('BC_KHOI', @((2000, 3000), (6000, 3000), (6000, 7300), (10200, 3000), (14200, 3000), (18400, 3000), (22400, 3000), (18400, 7300))),
  @('BC_NUTAN', @((600, 7300), (23800, 7300))), @('BC_CHUONG', @((600, 7900), (23800, 7900))), @('BC_LOA_TRAN', @(, (4000, 1000))), @('BC_TT', @(, (12200, 7300))))
$dbDc = @(@('BC_KHOI', @((2000, 3000), (6000, 3000))), @('BC_KHOI_DC', @((10200, 3000), (14200, 3000), (18400, 3000), (22400, 3000), (6000, 7300), (18400, 7300))),
  @('BC_NUTAN_DC', @((600, 7300), (23800, 7300))), @('BC_CHUONG', @(, (600, 7900))), @('BC_CHUONG_DC', @(, (23800, 7900))),
  @('BC_ZM', @(, (4000, 7900))), @('BC_CM', @(, (3000, 7900))), @('BC_R2ML', @(, (20000, 7900))), @('BC_TT', @(, (12200, 7300))))
$dbZ1 = @(-100, -100, 8100, 8600); $dbZ2 = @(8150, -100, 24900, 8600); $dbCa = @(-100, -100, 24900, 8600)
$dbTu = ',"tu":[12200,7300]'
$dbHaiZone = (DayBcDay 0 1 $dbZ1 ($dbTu + ',"he":"thuong","ten":"ZONE A"')) + ',' + (DayBcDay 0 1 $dbZ2 ',"he":"thuong"')
DayBcGhi 'db1' "$(DayBcTang 0 1 $dbThuong),$(DayBcTang 200000 1 $dbThuong),$dbHaiZone,{`"op`":`"dem`"},{`"op`":`"anh`",`"hop`":[-800,-800,25200,9200],`"rong`":1600}"
DayBcGhi 'db2' "$dbHaiZone,$(DayBcDay 200000 1 $dbZ1 ',"tu":[212200,7300],"he":"thuong"')"
DayBcGhi 'db3' (DayBcDay 0 1 @(1000, 2000, 3000, 4000) "$dbTu,`"he`":`"thuong`"")
DayBcGhi 'db4' (@((DayBcDay 0 1 $dbZ2 ',"he":"xoay_vong"'), '{"op":"day_bc","he":"thuong","tu":[0,0]}', (DayBcDay 0 1 $dbZ1 ',"he":"thuong"'), (DayBcDay 0 1 @(50000, 0, 51000, 1000) $dbTu),
  (DayBcDay 0 1 $dbZ2 ',"he":"dia_chi"')) -join ',')
# Day ve tay (ong) qua dau bao: khong chong; nhom khong co PCCC_VUNG: co canh bao.
DayBcGhi 'db5' (@('{"op":"dat","ma":"BC_KHOI","p":[[400000,0],[404000,0]]}', '{"op":"ong","ma":"DAY_BC","p":[[400000,0],[404000,0]]}', '{"op":"day_bc","hop":[399000,-1000,405000,1000],"tu":[398000,0],"he":"thuong"}',
  '{"op":"dat","ma":"BC_KHOI","p":[[430000,0],[434000,3000]]}', '{"op":"day_bc","hop":[429000,-1000,435000,4000],"tu":[428000,0],"he":"thuong"}') -join ',')
DayBcGhi 'db6' "$(DayBcTang 600000 1 $dbDc),$(DayBcDay 600000 1 $dbCa ',"he":"dia_chi"'),{`"op`":`"anh`",`"hop`":[599200,-800,625200,9200],`"rong`":1600}"
DayBcGhi 'db7' (DayBcDay 600000 1 $dbCa ',"he":"dia_chi"')
# Day cua dau bao (454000, 3000) gay goc dung tai dau bao (450000, 3000) cua zone khac: noi zone kia thi khong duoc xoa day nay.
DayBcGhi 'db9' (@('{"op":"dat","ma":"BC_KHOI","p":[[450000,3000],[454000,3000]]}', '{"op":"day_bc","hop":[453000,2000,455000,4000],"tu":[450000,0],"he":"thuong"}',
  '{"op":"day_bc","hop":[449000,2000,451000,4000],"tu":[446000,3000],"he":"thuong"}') -join ',')
DayBcGhi 'db10' (DayBcDay 600000 1 $dbCa '') # bo "he": theo he lenh go tay vua dung (DiaChi)
# Ma dia chi moi (hon hop, tia chieu, lua, to hop), module I/O, cach ly: deu nam tren mach vong; he thuong nhan dau bao hon hop, khi gas.
$dbMoi = { param($y, $ds) (0..($ds.Count - 1) | ForEach-Object { "{`"op`":`"dat`",`"ma`":`"$($ds[$_])`",`"p`":[[$(800000 + 3000 * $_),$y]]}" }) -join ',' }
DayBcGhi 'db11' "$(& $dbMoi 0 @('BC_TT', 'BC_ISO', 'BC_HON_HOP_DC', 'BC_BEAM_DC', 'BC_LUA_DC', 'BC_TOHOP_DC', 'BC_R2ML', 'BC_IO')),{`"op`":`"day_bc`",`"hop`":[799000,-2000,823000,2000],`"he`":`"dia_chi`"},$(& $dbMoi 50000 @('BC_TT', 'BC_HON_HOP', 'BC_KHI_GAS', 'BC_HUT')),{`"op`":`"day_bc`",`"hop`":[799000,48000,823000,52000],`"he`":`"thuong`"}"
# "h": handle dau bao (430000, 0) tim bang ssget, kem mot handle khong co that.
$dbTim = "(progn (setq sDb (ssget `"X`" '((0 . `"INSERT`")(2 . `"BC_KHOI`")(-4 . `">,>,*`")(10 429000 -1000 0)(-4 . `"<,<,*`")(10 431000 1000 0))) oDb (open `"$($T -replace '\\', '/')/db8.json`" `"w`")) " +
  "(write-line (strcat `"{\`"ops\`":[{\`"op\`":\`"day_bc\`",\`"he\`":\`"thuong\`",\`"tu\`":[428000,0],\`"h\`":[\`"`" (cdr (assoc 5 (entget (ssname sDb 0)))) `"\`",\`"FFFFF1\`"]}]}`") oDb) (close oDb) (princ))"
$dbRa = ChayKb 'dbmm' @($dbLisp, 'PCCC_SPEC', "$T\db1.json", (& $dbDoc 'dbd1'), 'OSMODE', '0', '_.ZOOM', '_E',
  'PCCC_DAYBC', 'Thuong', 'W', '199900,-100', '208100,8600', '', '212200,7300', 'PCCC_DAYBC', 'Thuong', 'W', '208150,-100', '224900,8600', '',
  '_.COPY', 'W', '-1000,-1000', '25500,9000', '', '0,0', '0,100000', '_.ZOOM', '_E', (& $dbDoc 'dbd2'),
  'PCCC_SPEC', "$T\db2.json", (& $dbDoc 'dbd3'), 'PCCC_SPEC', "$T\db3.json", (& $dbDoc 'dbd4'), 'PCCC_SPEC', "$T\db4.json", (& $dbDoc 'dbd5'),
  'PCCC_SPEC', "$T\db5.json", (& $dbDoc 'dbd6'), 'PCCC_SPEC', "$T\db6.json", (& $dbDoc 'dbd7'), 'PCCC_SPEC', "$T\db7.json", (& $dbDoc 'dbd8'),
  $dbTim, 'PCCC_SPEC', "$T\db8.json", 'PCCC_SPEC', "$T\db9.json", (& $dbDoc 'dbd9'),
  '_.ZOOM', '_E', 'PCCC_DAYBC', 'DiaChi', 'W', '599900,-100', '624900,8600', '', 'PCCC_SPEC', "$T\db10.json", 'PCCC_SPEC', "$T\db11.json")
$TH = 'PCCC_DAY_BC_10'; $CH = 'PCCC_DAY_NGUON_15_FR'; $VG = 'PCCC_DAY_BC'

# --- He thuong, hai zone ---
$db1 = DocKq 'db1'; $dbA = @($db1.day_bc); $dbD1 = @(DayBcDoc 'dbd1')
Kiem ($db1 -and $db1.ok -and $dbA.Count -eq 2 -and $dbA[0].ten -eq 'ZONE A' -and $dbA[1].ten -eq 'ZONE 2' -and $dbA[0].mach.Count -eq 2 -and
  $dbA[0].mach[0].so -eq 4 -and $dbA[0].mach[0].dtcd -and $dbA[0].mach[1].so -eq 1 -and -not $dbA[0].mach[1].dtcd -and $dbA[1].mach[0].so -eq 6 -and $dbA[1].mach[0].dtcd -and $dbA[1].mach[1].so -eq 1) `
  "day_bc he thuong: zone A 3 dau bao + 1 nut, zone 2 5 dau bao + 1 nut, moi zone 1 chuong, dien tro chi o mach tin hieu ($($dbA | ConvertTo-Json -Compress -Depth 5))"
$dbTh = @(DayBcLop $dbD1 $TH); $dbCh = @(DayBcLop $dbD1 $CH)
Kiem ($dbTh.Count -eq 2 -and $dbCh.Count -eq 2 -and (DayBcBang (DayBcTong $dbTh) (1000 * ($dbA[0].mach[0].m + $dbA[1].mach[0].m)) 10) -and (DayBcBang (DayBcTong $dbCh) 24400 1) -and
  (DayBcBang (1000 * ($dbA[0].m + $dbA[1].m)) ((DayBcTong $dbTh) + (DayBcTong $dbCh)) 20) -and -not @($dbTh + $dbCh | Where-Object { $_.xeo })) `
  "day_bc: tong met = tong polyline doc lai (tin hieu $(DayBcTong $dbTh) mm, chuong $(DayBcTong $dbCh) = 2 x 12,2 m tinh tay), khong doan xeo"
Kiem ($dbTh.Count -eq 2 -and (DayBcBang $dbA[0].mach[0].m 25.8 0.01) -and (DayBcQua (DayBcTrong $dbTh 0 12201 0 9000) @((12200, 7300), (2000, 3000), (6000, 3000), (6000, 7300), (600, 7300))) -and
  (DayBcQua (DayBcTrong $dbTh 8200 24900 0 9000) @((12200, 7300), (10200, 3000), (14200, 3000), (18400, 3000), (22400, 3000), (18400, 7300), (23800, 7300)))) `
  "day_bc: day qua dung tam tung thiet bi va tu; zone A 25,3 + 0,5 m ra dien tro ($($dbA[0].mach[0].m))"
$dbDt = @($dbD1 | Where-Object { $_.ten -eq 'BC_DTCD' })
$dbXa = @(foreach ($q in @((2000, 3000), (22400, 3000))) { @($dbDt | Where-Object { DayBcBang ([Math]::Abs($_.p[0][0] - $q[0]) + [Math]::Abs($_.p[0][1] - $q[1])) 500 0.01 }).Count })
Kiem ($dbDt.Count -eq 2 -and "$dbXa" -eq '1 1' -and $db1.dem.BC_DTCD -eq 2) "day_bc: moi zone 1 BC_DTCD cach thiet bi XA TU NHAT 0,5 m ($($dbDt.dong -join ' | '))"
Kiem (@($dbA[0].khong_noi).Count -eq 1 -and $dbA[0].khong_noi[0].h -eq @($dbD1 | Where-Object { $_.ten -eq 'BC_LOA_TRAN' -and $_.p[0][0] -lt 9000 })[0].h -and $dbA[0].khong_noi[0].ly_do -match 'BC_LOA_TRAN' -and @($dbA[1].khong_noi).Count -eq 0) `
  "day_bc: loa trong vung chon bao o khong_noi dung handle ($($dbA[0].khong_noi | ConvertTo-Json -Compress))"
Kiem ($db1.dem.DAY_BC_10 -and (DayBcBang $db1.dem.DAY_BC_10 ($dbA[0].mach[0].m + $dbA[1].mach[0].m) 0.02) -and (DayBcBang $db1.dem.DAY_NGUON_15_FR 24.4 0.02)) "day_bc: dem ra cung so met day ($($db1.dem | ConvertTo-Json -Compress))"
# --- Lenh go tay cung loi: cung so met tren mat bang giong het ---
$dbLenh = @([regex]::Matches($dbRa, 'PCCC_DAYBC he=thuong tin_hieu=(\d+) m=([\d.]+) dtcd=1 chuong=1 m_chuong=12\.2 xeo=0 ne_loi=(\d+)'))
Kiem ($dbLenh.Count -eq 2 -and [double]$dbLenh[0].Groups[2].Value -eq $dbA[0].mach[0].m -and [double]$dbLenh[1].Groups[2].Value -eq $dbA[1].mach[0].m -and [int]$dbLenh[0].Groups[3].Value -eq $dbA[0].ne_loi) `
  "lenh PCCC_DAYBC tren mat bang giong het: cung so met nhu day_bc ($(@($dbLenh | ForEach-Object Value) -join ' | '))"
# --- Goi lai: thay day cu (ca day cua lenh go tay), khong dung ban chep tang khac ---
$db2 = DocKq 'db2'; $dbD2 = @(DayBcDoc 'dbd2'); $dbD3 = @(DayBcDoc 'dbd3')
$dbNet = { param($ds, $x1, $x2, $y1, $y2) @(DayBcTrong $ds $x1 $x2 $y1 $y2 | Where-Object { $_.ten -eq 'BC_DTCD' -or $_.lop -like 'PCCC_DAY*' }) }
$dbHinh = { param($ds) (@($ds | ForEach-Object { ($_.dong -split ' ', 3)[2] }) | Sort-Object) -join "`n" }
Kiem ($db2 -and $db2.ok -and $db2.xoa -eq 9 -and $db2.ve -eq 9 -and (& $dbHinh (& $dbNet $dbD2 -1000 26000 -1000 9000)) -eq (& $dbHinh (& $dbNet $dbD3 -1000 26000 -1000 9000)) -and
  (& $dbNet $dbD3 -1000 26000 -1000 9000).Count -eq 6 -and (& $dbNet $dbD3 199000 226000 -1000 9000).Count -eq 6) "day_bc goi lai: thay 6 doi tuong cua 2 zone + 3 cua lenh go tay, hinh y nhu cu, khong chong (ve $($db2.ve), xoa $($db2.xoa))"
$dbChep = & $dbNet $dbD2 -1000 26000 99000 109000
Kiem ($dbChep.Count -eq 6 -and (($dbChep.h | Sort-Object) -join ' ') -eq (((& $dbNet $dbD3 -1000 26000 99000 109000).h | Sort-Object) -join ' ')) 'day_bc goi lai: day o ban chep sang tang khac (cung dau) con nguyen'
# --- Chon lai mot dau bao: ca mach cu bi thay, 3 thiet bi kia bao mat day ---
$db3 = DocKq 'db3'; $dbD4 = @(DayBcDoc 'dbd4'); $dbMat = @(@($db3.day_bc)[0].khong_noi)
$dbCan = @($dbD3 | Where-Object { $_.ten -match '^BC_(KHOI|NUTAN)$' -and $_.p[0][0] -ge 0 -and $_.p[0][0] -lt 8100 -and $_.p[0][1] -ge 0 -and $_.p[0][1] -lt 9000 -and -not ($_.p[0][0] -eq 2000 -and $_.p[0][1] -eq 3000) }).h | Sort-Object
Kiem ($db3 -and $db3.xoa -eq 2 -and $dbMat.Count -eq 3 -and (($dbMat.h | Sort-Object) -join ' ') -eq ($dbCan -join ' ') -and (& $dbNet $dbD4 -1000 26000 -1000 9000).Count -eq 6 -and @($db3.day_bc)[0].m -eq 15) `
  "day_bc chon 1 dau bao: thay ca mach cu, bao dung 3 thiet bi mat day, 14,5 + 0,5 m ($($db3.day_bc | ConvertTo-Json -Compress -Depth 4))"
# --- Dau vao sai ---
$db4 = DocKq 'db4'; $dbLyDo = @($db4.loi | ForEach-Object ly_do)
Kiem ($dbLyDo.Count -eq 5 -and $db4.ve -eq 0 -and $db4.xoa -eq 0 -and $dbLyDo[0] -match '"thuong".*"dia_chi".*xoay_vong' -and $dbLyDo[1] -match '"hop".*"h".*"l"' -and $dbLyDo[2] -match '"tu" \[x,y\].*BC_TT' -and
  $dbLyDo[3] -match 'b\S+o ch\S+y' -and $dbLyDo[4] -match '^6 .*BC_ZM') "day_bc dau vao sai: he la, khong vung chon, thieu tu, vung trong, he dia chi thieu ZM ($($dbLyDo -join ' | '))"
Kiem ((& $dbHinh $dbD4) -eq (& $dbHinh @(DayBcDoc 'dbd5')) -and (($dbD4.h | Sort-Object) -join ' ') -eq ((@(DayBcDoc 'dbd5').h | Sort-Object) -join ' ')) 'day_bc loi giua chung (thieu ZM sau khi da xoa day cu): ban ve giu nguyen ca day cu'
$db5 = DocKq 'db5'; $dbD6 = @(DayBcDoc 'dbd6')
$dbTay = @($dbD6 | Where-Object { $_.loai -eq 'LWPOLYLINE' -and $_.p[0][0] -ge 399000 -and $_.p[0][0] -le 405000 })
Kiem ($db5 -and @($db5.loi).Count -eq 1 -and @($db5.loi)[0].i -eq 2 -and $dbTay.Count -eq 1 -and @($db5.loi)[0].ly_do -match "\b$($dbTay[0].h)\b") "day_bc gap day ve tay: bao loi kem handle, khong chong day ($(@($db5.loi)[0].ly_do))"
Kiem ($db5 -and @($db5.day_bc).Count -eq 1 -and @($db5.day_bc)[0].canh_bao -match 'PCCC_VUNG' -and $null -eq @($db5.day_bc)[0].ne_loi -and $dbA[0].canh_bao -eq $null) "day_bc khong co PCCC_VUNG: canh bao khong ne tuong ($(@($db5.day_bc)[0].canh_bao))"
# --- He dia chi ---
$db6 = DocKq 'db6'; $dbD7 = @(DayBcDoc 'dbd7'); $dbG = if ($db6) { @($db6.day_bc)[0] }
$dbNha = DayBcTrong $dbD7 599000 626000 -1000 9000; $dbV = @(DayBcLop $dbNha $VG); $dbMod = @{}; foreach ($x in $dbNha) { $dbMod[$x.ten] = $x.h }
Kiem ($dbG -and $db6.ok -and (@($dbG.mach | ForEach-Object { "$($_.ten):$($_.so):$($_.module):$($_.dtcd)" }) -join ' ') -eq 'VONG:11:3:False ZM1:2:0:True CM1:1:0:False R2ML1:1:0:False' -and
  $dbG.mach[1].h_module -eq $dbMod['BC_ZM'] -and $dbG.mach[2].h_module -eq $dbMod['BC_CM'] -and $dbG.mach[3].h_module -eq $dbMod['BC_R2ML'] -and @($dbG.khong_noi).Count -eq 0) `
  "day_bc he dia chi: vong 8 thiet bi + 3 module, ZM 2 dau thuong + dien tro, CM va R2ML moi cai 1 chuong, dung handle module ($($dbG.mach | ConvertTo-Json -Compress))"
$dbDinh = @($dbV | ForEach-Object { $_.p })
Kiem ($dbV.Count -eq 1 -and "$($dbDinh[0])" -eq '612200 7300' -and "$($dbDinh[-1])" -eq '612200 7300' -and (DayBcQua $dbV @((610200, 3000), (614200, 3000), (618400, 3000), (622400, 3000), (606000, 7300), (618400, 7300), (600600, 7300), (623800, 7300), (604000, 7900), (603000, 7900), (620000, 7900))) -and
  (DayBcBang $dbV[0].dai (1000 * $dbG.mach[0].m) 10)) "day_bc: mach vong la 1 polyline di tu tu qua du 11 thiet bi roi ve tu, $($dbV[0].dai) mm"
$dbTh7 = @(DayBcLop $dbNha $TH); $dbCh7 = @(DayBcLop $dbNha $CH)
Kiem ($dbTh7.Count -eq 1 -and (DayBcBang $dbTh7[0].dai (1000 * $dbG.mach[1].m) 10) -and (DayBcQua $dbTh7 @((604000, 7900), (602000, 3000), (606000, 3000))) -and (DayBcBang (DayBcTong $dbCh7) (1000 * ($dbG.mach[2].m + $dbG.mach[3].m)) 20) -and
  (DayBcQua $dbCh7 @((612200, 7300), (603000, 7900), (600600, 7900), (620000, 7900), (623800, 7900))) -and (DayBcBang (1000 * $dbG.m) ((DayBcTong $dbV) + (DayBcTong $dbTh7) + (DayBcTong $dbCh7)) 20) -and @($dbNha | Where-Object { $_.ten -eq 'BC_DTCD' }).Count -eq 1) `
  "day_bc he dia chi: nhanh ZM, CM, R2ML dung layer, tong $($dbG.m) m = tong polyline, 1 dien tro o nhanh ZM"
$db7 = DocKq 'db7'
Kiem ($db7 -and $db7.ok -and $db7.xoa -eq $db7.ve -and $db7.ve -eq (& $dbNet $dbNha 599000 626000 -1000 9000).Count -and (& $dbHinh (DayBcTrong @(DayBcDoc 'dbd8') 599000 626000 -1000 9000)) -eq (& $dbHinh $dbNha)) "day_bc he dia chi goi lai: thay du moi mach, hinh y nhu cu (ve $($db7.ve), xoa $($db7.xoa))"
$db10 = DocKq 'db10'; $dbLd = [regex]::Match($dbRa, 'PCCC_DAYBC he=dia_chi tin_hieu=10 m=([\d.]+) dtcd=1 chuong=2 m_chuong=([\d.]+) vong=11 m_vong=([\d.]+) xeo=0 ne_loi=\d+ \(t')
Kiem ($dbLd.Success -and "$($dbG.mach[1].m) $($dbG.mach[2].m + $dbG.mach[3].m) $($dbG.mach[0].m)" -eq "$([double]$dbLd.Groups[1].Value) $([double]$dbLd.Groups[2].Value) $([double]$dbLd.Groups[3].Value)") "lenh PCCC_DAYBC he dia chi: cung so met nhu day_bc ($($dbLd.Value))"
Kiem ($db10 -and $db10.ok -and @($db10.day_bc)[0].he -eq 'dia_chi' -and $db10.ve -eq 7 -and $db10.xoa -eq 14) "day_bc bo trong he: theo he lenh vua dung; thay ca day cua lenh lan cua lan goi truoc (ve $($db10.ve), xoa $($db10.xoa))"
$db8 = DocKq 'db8'
Kiem ($db8 -and $db8.ok -and @($db8.day_bc)[0].mach[0].so -eq 1 -and @($db8.day_bc)[0].m -eq 2.5 -and (@(@($db8.day_bc)[0].khong_noi.h) -contains 'FFFFF1') -and @(@($db8.day_bc)[0].khong_noi).Count -eq 2) `
  "day_bc chon bang h: 1 dau bao 2 + 0,5 m, handle khong co that va dau bao mat day deu bao ($($db8.day_bc | ConvertTo-Json -Compress -Depth 4))"
$db9 = DocKq 'db9'; $dbG9 = @(DayBcDoc 'dbd9' | Where-Object { $_.lop -eq $TH -and $_.p[0][0] -ge 445000 -and $_.p[0][0] -le 455000 })
Kiem ($db9 -and $db9.ok -and $db9.xoa -eq 0 -and $dbG9.Count -eq 2 -and (DayBcQua @($dbG9 | Where-Object { $_.p[0][1] -eq 0 }) @((450000, 3000), (454000, 3000))) -and @(@($db9.day_bc)[1].khong_noi).Count -eq 0) `
  "day_bc: day zone khac chi gay goc tai dau bao nay thi khong bi xoa (xoa $($db9.xoa); $($dbG9.dong -join ' | '))"
$db11 = DocKq 'db11'; $dbM = @($db11.day_bc)
Kiem ($db11 -and $db11.ok -and $dbM.Count -eq 2 -and (@($dbM[0].mach)[0].loai -eq 'vong') -and @($dbM[0].mach)[0].so -eq 7 -and @($dbM[1].mach)[0].so -eq 3 -and (@($dbM[0].khong_noi) + @($dbM[1].khong_noi)).Count -eq 0) `
  "day_bc nhan ma moi: mach vong 7 thiet bi (cach ly, hon hop, tia chieu, lua, to hop, R2ML, I/O), he thuong 3 dau bao ($(@($db11.loi)[0].ly_do) $($dbM | ConvertTo-Json -Compress -Depth 5))"
# --- Ban ve met: cung mat bang / 1000 ---
DayBcGhi 'dbm1' "$(DayBcTang 0 0.001 $dbThuong),$(DayBcDay 0 0.001 $dbZ1 ',"tu":[12.2,7.3],"he":"thuong"'),$(DayBcDay 0 0.001 $dbZ2 ',"he":"thuong"'),$(DayBcTang 100000 0.001 $dbDc),$(DayBcDay 100000 0.001 $dbCa ',"he":"dia_chi"')"
# Thiet bi lech hang duoi 0,3 m (gap tren ban ve that 02/01): day van chi di theo X, Y, khong noi xien.
$dbXienTb = @((5000, 160), (10000, 60), (15000, -120), (5000, -4000), (10000, -4150), (10130, -8000), (5000, 50160), (10000, 49900), (10100, 45000), (5000, 45120))
DayBcGhi 'dbx1' ("{`"op`":`"dat`",`"ma`":`"BC_TT`",`"p`":[[0,0],[0,50000]]},{`"op`":`"dat`",`"ma`":`"BC_KHOI`",`"p`":$(DayBcP 0 1 $dbXienTb[0..2])},{`"op`":`"dat`",`"ma`":`"BC_COI_DEN`",`"p`":$(DayBcP 0 1 $dbXienTb[3..5])}," +
  "{`"op`":`"dat`",`"ma`":`"BC_KHOI_DC`",`"p`":$(DayBcP 0 1 $dbXienTb[6..9])},{`"op`":`"day_bc`",`"hop`":[-1000,-9000,16000,1000],`"he`":`"thuong`"},{`"op`":`"day_bc`",`"hop`":[-1000,44000,16000,51000],`"he`":`"dia_chi`"},{`"op`":`"bang`",`"loai`":`"ky_hieu`",`"p`":[30000,0]}")
# Bang ky hieu: o net mau cua moi loai day mang mau layer cua no (pha bang ra chu roi doc mau).
$dbMauBang = '(progn (command "_.EXPLODE" (ssget "X" (list (cons 0 "ACAD_TABLE")))) (setq sm (ssget "X" (list (cons 0 "MTEXT,TEXT"))) im 0) (repeat (sslength sm) (setq em (entget (ssname sm im)) im (1+ im)) (if (not (wcmatch (cdr (assoc 1 em)) "*[A-Za-z0-9]*")) (princ (strcat "\nMAU_DAY " (itoa (cdr (cond ((assoc 62 em)) ((quote (62 . 256))))))))))) (princ))'
$dbRaX = ChayKb 'dbx' @($dbLisp, 'PCCC_SPEC', "$T\dbx1.json", (& $dbDoc 'dbdx'), $dbMauBang); $dbXien = @(DayBcDoc 'dbdx' | Where-Object loai -eq 'LWPOLYLINE')
$dbXienSot = @($dbXienTb | Where-Object { $dbXienD = $_; -not @($dbXien | Where-Object { @($_.p | Where-Object { [Math]::Abs($_[0] - $dbXienD[0]) -lt 1 -and [Math]::Abs($_[1] - $dbXienD[1]) -lt 1 }).Count }) })
Kiem (@((DocKq 'dbx1').loi | Where-Object { $_ }).Count -eq 0 -and $dbXien.Count -ge 3 -and $dbXienSot.Count -eq 0 -and -not @($dbXien | Where-Object { $_.xeo })) "day_bc: thiet bi lech hang 40 den 260 mm, day gay goc chu khong xien ($(@($dbXien | Where-Object { $_.xeo }).Count) net xien, $($dbXienSot.Count) thiet bi khong co day)"
$dbMau = @([regex]::Matches($dbRaX, 'MAU_DAY (\d+)') | ForEach-Object { $_.Groups[1].Value } | Sort-Object)
Kiem (($dbMau -join ',') -eq '1,5,6') "bang ky_hieu: net mau day vong, day tin hieu, day nguon mang mau layer 6, 1, 5 (doc ra $($dbMau -join ','))"

$dbRaM = ChayKb 'dbm' @('INSUNITS', '6', $dbLisp, 'PCCC_SPEC', "$T\dbm1.json", (& $dbDoc 'dbdm'))
$dbm = DocKq 'dbm1'; $dbDm = @(DayBcDoc 'dbdm')
Kiem ($dbm -and $dbm.ok -and $dbm.don_vi -eq 'm' -and (@($dbm.day_bc | ForEach-Object { $_.mach } | ForEach-Object { "$($_.ten) $($_.so) $($_.m)" }) -join '|') -eq (@(@($dbA) + $dbG | ForEach-Object { $_.mach } | ForEach-Object { "$($_.ten) $($_.so) $($_.m)" }) -join '|') -and
  (DayBcBang (DayBcTong @($dbDm | Where-Object { $_.lop -like 'PCCC_DAY*' })) (($dbm.day_bc | Measure-Object m -Sum).Sum) 0.05) -and
  @($dbDm | Where-Object { $_.ten -eq 'BC_DTCD' -and (DayBcBang ([Math]::Abs($_.p[0][0] - 2) + [Math]::Abs($_.p[0][1] - 3)) 0.5 0.0001) }).Count -eq 1) "day_bc ban ve met: moi mach cung so met nhu ban ve mm, dien tro cach dau bao xa nhat 0,5 ($($dbm.day_bc | ForEach-Object m))"
# --- Soat cheo 01/01: nhanh chuong, mach cu mo coi, net den bao phong, dien tro mo coi, LINE, block long, layer dong bang. Moi ca mot khung x rieng (cach nhau 20 m). ---
# x 0: sanh, van phong, dai tren quanh loi thang 4 x 5 m khong co vung (mat bang "Loi 5" cua chay_thu.ps1), 3 chuong, 2 dau bao.
DayBcGhi 'dbn1' (@('{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[0,0],[4000,0],[4000,3000],[0,3000]]}', '{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[4300,0],[14000,0],[14000,14000],[4300,14000]]}',
  '{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[0,8000],[4000,8000],[4000,14000],[0,14000]]}', '{"op":"net","l":"LOI_THANG","mau":8,"kin":true,"p":[[0,3000],[4000,8000],[4000,3000],[0,8000]]}',
  '{"op":"dat","ma":"BC_CHUONG","p":[[1400,11000],[3800,9000],[9000,12500]]}', '{"op":"dat","ma":"BC_KHOI","p":[[2000,12500],[9000,7000]]}', '{"op":"dat","ma":"BC_TT","p":[[1000,1500]]}',
  '{"op":"day_bc","hop":[-500,-500,14500,14500],"he":"thuong"}', '{"op":"anh","hop":[-800,-800,14800,14800],"rong":1400}',
  # x 100000: doi chuong roi goi lai. 120000 khong ten, 140000 co ten: doi ca thiet bi duy nhat. 150000: 2 chuong, doi 1, goi lai chi chuong do.
  '{"op":"dat","ma":"BC_KHOI","p":[[100000,0],[104000,0]]}', '{"op":"dat","ma":"BC_CHUONG","p":[[102000,3000]]}', '{"op":"day_bc","hop":[99000,-1000,106000,4000],"tu":[98000,0],"he":"thuong"}',
  '{"op":"sua","hop":[101000,2000,103000,4000],"doi":[1000,0]}', '{"op":"day_bc","hop":[99000,-1000,106000,4000],"tu":[98000,0],"he":"thuong"}',
  '{"op":"dat","ma":"BC_CHUONG","p":[[120000,0]]}', '{"op":"day_bc","hop":[119000,-1000,121000,1000],"tu":[118000,0],"he":"thuong"}',
  '{"op":"sua","hop":[119000,-1000,121000,1000],"doi":[0,3000]}', '{"op":"day_bc","hop":[119000,2000,121000,4000],"tu":[118000,0],"he":"thuong"}',
  '{"op":"dat","ma":"BC_CHUONG","p":[[140000,0]]}', '{"op":"day_bc","hop":[139000,-1000,141000,1000],"tu":[138000,0],"he":"thuong","ten":"Z9"}',
  '{"op":"sua","hop":[139000,-1000,141000,1000],"doi":[0,3000]}', '{"op":"day_bc","hop":[139000,2000,141000,4000],"tu":[138000,0],"he":"thuong","ten":"Z9"}',
  '{"op":"dat","ma":"BC_CHUONG","p":[[150000,0],[154000,0]]}', '{"op":"day_bc","hop":[149000,-1000,155000,1000],"tu":[148000,0],"he":"thuong"}',
  '{"op":"sua","hop":[153000,-1000,155000,1000],"doi":[0,3000]}', '{"op":"day_bc","hop":[153000,2000,155000,4000],"tu":[148000,0],"he":"thuong"}') -join ',')
# x 160000: net tia ve truoc day_bc, goi lai lan nua. 180000: net noi tay tu dau bao toi den BC_CHI_THI, den nam trong vung chon (ten vat tu cua den co chu "dau bao").
DayBcGhi 'dbn2' (@('{"op":"rai","ma":"BC_KHOI","hop":[160000,0,168000,6000],"s":4000}', '{"op":"tuyen","ma":"DAY_BC","kieu":"tia","den":[168000,-300]}',
  '{"op":"day_bc","hop":[159900,-1000,168100,6100],"tu":[172000,3000],"he":"thuong"}', '{"op":"day_bc","hop":[159900,-1000,168100,6100],"tu":[172000,3000],"he":"thuong"}',
  '{"op":"dat","ma":"BC_KHOI","p":[[180000,0]]}', '{"op":"dat","ma":"BC_CHI_THI","p":[[183000,2000]]}', '{"op":"net","l":"PCCC_DAY_BC","p":[[180000,0],[183000,2000]]}', '{"op":"day_bc","hop":[179000,-1000,184000,3000],"tu":[178000,0],"he":"thuong"}',
  # x 200000: xoa tay day, con dien tro cua day_bc. 220000: dien tro khong dau. 240000, 260000: LINE va polyline dung o mep ky hieu (ve o $dbLispN).
  '{"op":"dat","ma":"BC_KHOI","p":[[200000,0],[204000,0]]}', '{"op":"day_bc","hop":[199000,-1000,209000,1000],"tu":[198000,0],"he":"thuong"}', '{"op":"xoa","l":"PCCC_DAY*","hop":[197000,-1000,209000,1000]}',
  '{"op":"dat","ma":"BC_KHOI","p":[[208000,0]]}', '{"op":"day_bc","hop":[199000,-1000,209000,1000],"tu":[198000,0],"he":"thuong"}',
  '{"op":"dat","ma":"BC_KHOI","p":[[220000,0]]}', '{"op":"dat","ma":"BC_DTCD","p":[[220500,0]]}', '{"op":"dat","ma":"BC_KHOI","p":[[240000,0],[244000,0],[260000,0],[264000,0]]}',
  '{"op":"net","l":"PCCC_DAY_BC_10","p":[[260100,0],[263900,0]]}',
  # x 280000: 1 dau bao roi, phong mau co dau bao / co chuong, block chi boc quanh 1 chuong. 300000: dau bao tren layer dong bang. 320000: he thuong chon bang layer, co CM, 2 tu, to hop.
  '{"op":"dat","ma":"BC_KHOI","p":[[280000,0],[300000,0],[304000,0]]}', '{"op":"sua","hop":[303000,-1000,305000,1000],"l_moi":"TB_CU"}',
  '{"op":"dat","ma":"BC_KHOI","p":[[322000,0]]}', '{"op":"dat","ma":"BC_TOHOP","p":[[326000,0]]}', '{"op":"dat","ma":"BC_CM","p":[[328000,0]]}', '{"op":"dat","ma":"BC_TT","p":[[320000,0],[331000,0]]}',
  '{"op":"sua","hop":[319000,-1000,332000,1000],"l_moi":"TB_ZONE"}',
  # x 340000: hai vung cach nhau 4 m, khong co duong vong
  '{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[340000,0],[344000,0],[344000,4000],[340000,4000]]}', '{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[348000,0],[352000,0],[352000,4000],[348000,4000]]}',
  '{"op":"dat","ma":"BC_KHOI","p":[[342000,2000],[350000,2000]]}', '{"op":"day_bc","hop":[339000,-1000,353000,5000],"tu":[341000,1000],"he":"thuong"}') -join ',')
$dbLispN = (@"
(progn (entmake '((0 . "LINE") (8 . "PCCC_DAY_BC_10") (10 240000. 0. 0.) (11 244000. 0. 0.)))
 (foreach x '(("PHONG_A" "BC_KHOI" 4000.) ("PHONG_B" "BC_CHUONG" 4000.) ("BOC_C" "BC_CHUONG" nil))
 (entmake (list '(0 . "BLOCK") (cons 2 (car x)) '(70 . 0) '(10 0. 0. 0.)))
 (if (caddr x) (entmake (list '(0 . "LINE") '(8 . "0") '(10 0. 0. 0.) (list 11 (caddr x) (caddr x) 0.))))
 (entmake (list '(0 . "INSERT") '(8 . "0") (cons 2 (cadr x)) (if (caddr x) '(10 2000. 2000. 0.) '(10 0. 0. 0.)))) (entmake '((0 . "ENDBLK"))))
 (entmake '((0 . "INSERT") (8 . "0") (2 . "PHONG_A") (10 281000. 0. 0.))) (entmake '((0 . "INSERT") (8 . "0") (2 . "PHONG_B") (10 286000. 0. 0.)))
 (entmake '((0 . "INSERT") (8 . "0") (2 . "BOC_C") (10 291000. 0. 0.))) (princ))
"@) -replace '\r?\n', ''
DayBcGhi 'dbn3' (@('{"op":"day_bc","hop":[219000,-1000,221000,1000],"tu":[218000,0],"he":"thuong"}', '{"op":"day_bc","hop":[239000,-1000,245000,1000],"tu":[238000,0],"he":"thuong"}',
  '{"op":"day_bc","hop":[259000,-1000,265000,1000],"tu":[258000,0],"he":"thuong"}', '{"op":"day_bc","hop":[279000,-1000,292000,5000],"tu":[278000,0],"he":"thuong"}',
  '{"op":"day_bc","hop":[299000,-1000,305000,1000],"tu":[298000,0],"he":"thuong"}', '{"op":"day_bc","l":"TB_ZONE","he":"thuong"}') -join ',')
# 1050 dau bao dia chi mot hang: chi so dinh 4 chu so, mot chuoi XData khong duoc qua 255 ky tu; goi lai phai doc duoc dau.
$dbNhieu = '{"op":"day_bc","hop":[999000,-1000,2100000,1000],"tu":[998000,0],"he":"dia_chi"}'
DayBcGhi 'dbn4' ('{"op":"dat","ma":"BC_KHOI_DC","p":[' + ((0..1049 | ForEach-Object { "[$(1000000 + 1000 * $_),0]" }) -join ',') + "]},$dbNhieu,$dbNhieu")
$dbRaN = ChayKb 'dbn' @($dbLisp, 'PCCC_SPEC', "$T\dbn1.json", (& $dbDoc 'dbnd1'), 'PCCC_SPEC', "$T\dbn2.json", $dbLispN, '-LAYER', 'F', 'TB_CU', '', 'PCCC_SPEC', "$T\dbn3.json", (& $dbDoc 'dbnd3'), 'PCCC_SPEC', "$T\dbn4.json")
# Moi net day noi lien ve goc: dau net nam tren goc hoac tren mot net da noi.
function DayBcLien($net, $goc) {
  $tren = { param($n, $q) for ($i = 1; $i -lt $n.p.Count; $i++) { $a = $n.p[$i - 1]; $b = $n.p[$i]; if ($q[0] -ge [Math]::Min($a[0], $b[0]) - 0.001 -and $q[0] -le [Math]::Max($a[0], $b[0]) + 0.001 -and
    $q[1] -ge [Math]::Min($a[1], $b[1]) - 0.001 -and $q[1] -le [Math]::Max($a[1], $b[1]) + 0.001 -and [Math]::Abs(($b[0] - $a[0]) * ($q[1] - $a[1]) - ($b[1] - $a[1]) * ($q[0] - $a[0])) -lt 1) { return $true } }; $false }
  $noi = @($net | Where-Object { & $tren $_ $goc }); $con = @($net | Where-Object { $noi -notcontains $_ })
  do { $them = @($con | Where-Object { $d = $_; @($noi | Where-Object { & $tren $_ $d.p[0] }).Count }); $noi += $them; $con = @($con | Where-Object { $them -notcontains $_ }) } while ($them.Count)
  $con.Count -eq 0
}
$dbn1 = DocKq 'dbn1'; $dbn2 = DocKq 'dbn2'; $dbn3 = DocKq 'dbn3'; $dbn4 = DocKq 'dbn4'; $dbVe = @(DayBcDoc 'dbnd1'); $dbVe3 = @(DayBcDoc 'dbnd3'); $dbK = @($dbn1.day_bc); $dbK2 = @($dbn2.day_bc); $dbK3 = @($dbn3.day_bc)
$dbX = { param($ds, $x1, $x2) DayBcTrong $ds $x1 $x2 -2000 15000 }
$dbB = @(DayBcLop (& $dbX $dbVe -500 14500) $CH)
Kiem ($dbn1 -and $dbn1.ok -and $dbK[0].mach[1].so -eq 3 -and $dbB.Count -eq 3 -and $dbK[0].ne_loi -ge 1 -and (DayBcLien $dbB @(1000, 1500)) -and (DayBcQua $dbB @((1400, 11000), (3800, 9000), (9000, 12500))) -and (DayBcBang (DayBcTong $dbB) (1000 * $dbK[0].mach[1].m) 10) -and
  -not @($dbB | ForEach-Object { $_.p } | Where-Object { $_[0] -lt 3900 -and $_[1] -gt 3400 -and $_[1] -lt 7600 })) "day_bc 3 chuong quanh loi thang: moi nhanh re tu diem co day, khong cat loi ($($dbB.dong -join ' | '))"
$dbB = @(DayBcLop (& $dbX $dbVe 97000 107000) $CH)
Kiem ($dbB.Count -eq 1 -and (DayBcBang $dbB[0].dai (1000 * $dbK[2].mach[1].m) 10) -and (DayBcQua $dbB @(, (103000, 3000))) -and @(DayBcLop (& $dbX $dbVe 97000 107000) $TH).Count -eq 1 -and $null -ne $dbK[2].canh_bao -and $dbK[2].canh_bao -notmatch 'handle') `
  "day_bc doi chuong roi goi lai: day chuong cu (cung luot ve) duoc thay ($($dbB.dong -join ' | '))"
$dbB = @(DayBcLop (& $dbX $dbVe 117000 122000) $CH); $dbCu = @($dbB | Where-Object { -not (DayBcQua @($_) @(, (120000, 3000))) })
Kiem ($dbB.Count -eq 2 -and $dbCu.Count -eq 1 -and $dbK[4].canh_bao -match "\b$($dbCu[0].h)\b") "day_bc doi het thiet bi, khong ten zone: day cu bao o canh_bao kem handle ($($dbK[4].canh_bao))"
$dbB = @(DayBcLop (& $dbX $dbVe 137000 142000) $CH)
Kiem ($dbB.Count -eq 1 -and (DayBcQua $dbB @(, (140000, 3000))) -and $dbK[6].canh_bao -notmatch 'handle') "day_bc doi het thiet bi, cung ten zone: day cu duoc thay ($($dbB.dong -join ' | '))"
$dbB = @(DayBcLop (& $dbX $dbVe 147000 156000) $CH); $dbCu = @($dbB | Where-Object { DayBcQua @($_) @(, (154000, 0)) })
Kiem ($dbB.Count -eq 3 -and $dbCu.Count -eq 1 -and $dbK[8].canh_bao -match "\b$($dbCu[0].h)\b") "day_bc mach cu con chuong khac: khong xoa, bao nhanh toi cho khong con thiet bi ($($dbK[8].canh_bao))"
$dbB = & $dbX $dbVe3 157000 173000
Kiem ($dbn2 -and $dbn2.ok -and @(DayBcLop $dbB $VG).Count -eq 4 -and @(DayBcLop $dbB $TH).Count -eq 1 -and $dbK2[1].mach[0].so -eq 4 -and @(DayBcLop (& $dbX $dbVe3 177000 184000) $VG).Count -eq 1 -and @(DayBcLop (& $dbX $dbVe3 177000 184000) $TH).Count -eq 1 -and
  $dbK2[2].mach[0].so -eq 1 -and @($dbK2[2].khong_noi | Where-Object { $_ }).Count -eq 0) `
  "day_bc co net dau bao ra den bao phong (tia, net toi BC_CHI_THI): khong chan, khong xoa net den, khong noi day zone vao den, goi lai van vay ($(@($dbn2.loi)[0].ly_do))"
$dbB = @(& $dbX $dbVe3 197000 210000 | Where-Object { $_.ten -eq 'BC_DTCD' })
Kiem ($dbB.Count -eq 1 -and $dbB[0].p[0][0] -eq 208500) "day_bc: dien tro cu con lai sau khi xoa tay day duoc thay, zone van 1 dien tro ($($dbB.dong -join ' | '))"
$dbB = @($dbVe3 | Where-Object { $_.ten -eq 'BC_DTCD' -and $_.p[0][0] -eq 220500 }); $dbCu = @(DayBcLop (& $dbX $dbVe3 259000 265000) $TH); $dbLoiN = @($dbn3.loi)
Kiem ($dbLoiN.Count -eq 3 -and $dbB.Count -eq 1 -and $dbLoiN[0].i -eq 0 -and $dbLoiN[0].ly_do -match "\b$($dbB[0].h)\b") "day_bc gap dien tro khong dau canh thiet bi: bao handle ($($dbLoiN[0].ly_do))"
Kiem ($dbLoiN.Count -eq 3 -and $dbLoiN[1].i -eq 1 -and $dbLoiN[1].ly_do -match 'handle [0-9A-F]+\)' -and $dbLoiN[2].i -eq 2 -and $dbCu.Count -eq 1 -and $dbLoiN[2].ly_do -match "\b$($dbCu[0].h)\b") `
  "day_bc gap LINE, polyline dung o mep ky hieu: bao handle, khong chong day ($($dbLoiN[1].ly_do))"
$dbMat = @($dbK3[0].khong_noi)
Kiem ($dbK3.Count -eq 3 -and $dbMat.Count -eq 2 -and "$($dbMat.ly_do)" -match 'PHONG_A.*EXPLODE.*PHONG_B.*EXPLODE' -and (@($dbK3[0].mach | ForEach-Object { "$($_.ten):$($_.so)" }) -join ' ') -eq 'TIN_HIEU:1 CHUONG:1') `
  "day_bc block long: phong mau co dau bao / co chuong vao khong_noi, block boc quanh ky hieu chuong van la chuong ($($dbK3[0] | ConvertTo-Json -Compress -Depth 4))"
Kiem ($dbK3.Count -eq 3 -and $dbK3[1].mach[0].so -eq 1 -and @($dbK3[1].khong_noi).Count -eq 1 -and $dbK3[1].khong_noi[0].ly_do -match 'TB_CU') "day_bc: dau bao tren layer dong bang khong noi, bao ly do ($($dbK3[1].khong_noi | ConvertTo-Json -Compress))"
$dbMat = @($dbK3[2].khong_noi); $dbTb = @{}; foreach ($x in (& $dbX $dbVe3 319000 332000)) { $dbTb["$($x.ten) $($x.p[0][0])"] = $x.h }
Kiem ($dbK3.Count -eq 3 -and (@($dbK3[2].mach | ForEach-Object { "$($_.ten):$($_.so)" }) -join ' ') -eq 'TIN_HIEU:2 CHUONG:1' -and $dbMat.Count -eq 2 -and
  @($dbMat | Where-Object { $_.h -eq $dbTb['BC_CM 328000'] -and $_.ly_do -match 'module' }).Count -eq 1 -and @($dbMat | Where-Object { $_.ly_do -match '2 t\S+,' -and ($_.h -eq $dbTb['BC_TT 320000'] -or $_.h -eq $dbTb['BC_TT 331000']) }).Count -eq 1) `
  "day_bc chon bang l: to hop o ca mach tin hieu va mach chuong, CM cua he thuong va tu thu hai vao khong_noi ($($dbK3[2] | ConvertTo-Json -Compress -Depth 4))"
Kiem ($dbK2.Count -gt 0 -and $dbK2[-1].canh_bao -match '\d ..?o\S+n d\S+y ra ngo\S+i PCCC_VUNG') "day_bc: day ra ngoai PCCC_VUNG khong co duong vong thi canh bao ($($dbK2[-1].canh_bao))"
Kiem ($dbn4 -and $dbn4.ok -and @($dbn4.day_bc).Count -eq 2 -and @($dbn4.day_bc)[1].mach[0].so -eq 1050 -and $dbn4.xoa -eq 1) "day_bc mach vong 1050 dau bao goi lai: dau day doc duoc, thay dung 1 day ($(@($dbn4.loi)[0].ly_do))"
# --- Den chi thi ngoai nha BC_CHI_THI_NGOAI: dat duoc, he dia chi noi sau CM nhu coi; khong phai den bao phong nen day tay toi no van phai bao handle. ---
DayBcGhi 'dbng' (@('{"op":"dat","ma":"BC_TT","p":[[0,0]]}', '{"op":"dat","ma":"BC_KHOI_DC","p":[[3000,0]]}', '{"op":"dat","ma":"BC_CM","p":[[6000,0]]}', '{"op":"dat","ma":"BC_CHI_THI_NGOAI","p":[[9000,3000],[40000,0]]}',
  '{"op":"day_bc","hop":[-1000,-1000,10000,4000],"he":"dia_chi"}', '{"op":"net","l":"PCCC_DAY_BC_10","p":[[40200,0],[44000,0]]}', '{"op":"day_bc","hop":[39000,-1000,41000,1000],"tu":[38000,0],"he":"thuong"}', '{"op":"dem"}') -join ',')
$null = ChayKb 'dbngb' @($dbLisp, 'PCCC_SPEC', "$T\dbng.json", (& $dbDoc 'dbngd'))
$dbNg = DocKq 'dbng'; $dbB = @(DayBcDoc 'dbngd'); $dbNgM = @(@($dbNg.day_bc)[0].mach | Where-Object { $_ }); $dbNgD = @(DayBcLop $dbB $CH); $dbNgT = @(DayBcLop (DayBcTrong $dbB 39000 45000 -1000 1000) $TH)
Kiem ($dbNg.dem.BC_CHI_THI_NGOAI -eq 2 -and @($dbB | Where-Object { $_.ten -eq 'BC_CHI_THI_NGOAI' }).Count -eq 2) "dat BC_CHI_THI_NGOAI: 2 block, dem ra 2 ($($dbNg.dem | ConvertTo-Json -Compress))"
Kiem ((@($dbNgM | ForEach-Object { "$($_.ten):$($_.so)" }) -join ' ') -eq 'VONG:2 CM1:1' -and @(@($dbNg.day_bc)[0].khong_noi | Where-Object { $_ }).Count -eq 0 -and (DayBcQua $dbNgD @((0, 0), (6000, 0), (9000, 3000)))) `
  "day_bc dia chi: den chi thi ngoai nha noi sau CM ($($dbNgD.dong -join ' | ') $(@($dbNg.day_bc)[0] | ConvertTo-Json -Compress -Depth 4))"
Kiem ($dbNgT.Count -eq 1 -and @($dbNg.loi).Count -eq 1 -and $dbNg.loi[0].i -eq 6 -and $dbNg.loi[0].ly_do -match "\b$($dbNgT[0].h)\b") "day_bc gap day tay toi den chi thi ngoai nha: bao handle, khong chong day ($(@($dbNg.loi)[0].ly_do))"
# --- Soat cuoi moc bao chay dia chi 02/01: moi loi mot khung x rieng. ---
Copy-Item "$GOC\03_DU_LIEU\so_do_dia_chi.json" $T # toi_da_zm
$dbPhong = { param($x, $w, $h) "{`"op`":`"net`",`"l`":`"PCCC_VUNG`",`"kin`":true,`"p`":$(DayBcP $x 1 @((0, 0), ($w, 0), ($w, $h), (0, $h)))}" }
$dbDat = { param($ma, $x, $ds) "{`"op`":`"dat`",`"ma`":`"$ma`",`"p`":$(DayBcP $x 1 $ds)}" }
DayBcGhi 'dbr1' (@(
  # x 0: hai zone chia dung cho dau bao x = 6000; dau bao x = 12100 cua zone ben chi cham mep hop, diem noi o ngoai.
  (& $dbDat 'BC_KHOI' 0 @((2000, 0), (6000, 0), (10000, 0), (12100, 0))), '{"op":"day_bc","hop":[0,-1000,6000,1000],"tu":[0,0],"he":"thuong"}', '{"op":"day_bc","hop":[6000,-1000,12000,1000],"tu":[7000,3000],"he":"thuong"}',
  # x 30000: 3 ZM gom mot dai canh tu, 30 dau bao.
  (& $dbDat 'BC_TT' 30000 @(, (300, 1500))), (& $dbDat 'BC_ZM' 30000 @((600, 300), (1400, 300), (2200, 300))),
  (& $dbDat 'BC_KHOI' 30000 @(0..29 | ForEach-Object { , @((3000 + 3700 * ($_ % 10)), (2500 + 3000 * [Math]::Floor($_ / 10))) })), '{"op":"day_bc","hop":[29000,-1000,68000,10000],"he":"dia_chi"}',
  # x 100000: 2 CM, 1 R2ML mot hang voi tu, moi module 1 chuong.
  (& $dbDat 'BC_TT' 100000 @(, (0, 0))), (& $dbDat 'BC_CM' 100000 @((10000, 0), (20000, 0))), (& $dbDat 'BC_R2ML' 100000 @(, (30000, 0))), (& $dbDat 'BC_CHUONG' 100000 @((10000, 2000), (20000, 2000))),
  (& $dbDat 'BC_CHUONG_DC' 100000 @(, (30000, 2000))), '{"op":"day_bc","hop":[99000,-1000,132000,4000],"he":"dia_chi"}',
  # x 150000: nut an sat goc phong. 170000: dau bao cach tuong 200, day den tu ben phai lech 40 mm. 190000: o 600 x 600, khong huong nao du cho.
  (& $dbPhong 150000 8000 6000), (& $dbDat 'BC_KHOI' 150000 @(, (4000, 3000))), (& $dbDat 'BC_NUTAN' 150000 @(, (7930, 5930))), '{"op":"day_bc","hop":[149000,-1000,159000,7000],"tu":[150300,300],"he":"thuong"}',
  (& $dbPhong 170000 8000 6000), (& $dbDat 'BC_KHOI' 170000 @(, (3000, 200))), '{"op":"day_bc","hop":[169000,-1000,179000,7000],"tu":[176000,240],"he":"thuong"}',
  (& $dbPhong 190000 600 600), (& $dbDat 'BC_KHOI' 190000 @(, (300, 300))), '{"op":"day_bc","hop":[189000,-1000,192000,2000],"tu":[188000,300],"he":"thuong"}',
  # x 250000: hop dung module khong phai thiet bi cua mach vong.
  (& $dbDat 'BC_TT' 250000 @(, (0, 0))), (& $dbDat 'BC_HOP_MODULE' 250000 @(, (3000, 3000))), (& $dbDat 'BC_ZM' 250000 @(, (6000, 0))), (& $dbDat 'BC_CM' 250000 @(, (9000, 0))), (& $dbDat 'BC_NUTAN_DC' 250000 @(, (12000, 0))),
  '{"op":"day_bc","hop":[249000,-1000,263000,4000],"he":"dia_chi"}', (& $dbDat 'BC_KHOI' 220000 @((0, 0), (4000, 0)))) -join ',')
# x 220000: khoi khong ma co chu CHUONG, mot cai canh 5 m (ten ban ve), mot cai canh 0,4 m (ky hieu that).
$dbLispR = '(progn (foreach x (quote (("CHUONG_TO" 5000. 222000. -4000.) ("CHUONG_NHO" 400. 222000. 2000.))) (entmake (list (cons 0 "BLOCK") (cons 2 (car x)) (cons 70 0) (list 10 0. 0. 0.))) ' +
  '(entmake (list (cons 0 "LINE") (cons 8 "0") (list 10 0. 0. 0.) (list 11 (cadr x) 0. 0.))) (entmake (list (cons 0 "ENDBLK"))) (entmake (list (cons 0 "INSERT") (cons 8 "0") (cons 2 (car x)) (list 10 (caddr x) (cadddr x) 0.)))) (princ))'
DayBcGhi 'dbr2' '{"op":"day_bc","hop":[219000,-5000,229000,3000],"tu":[218000,0],"he":"thuong"}'
# San 150 x 100 m, 150 phong, moi vung 12 dinh.
$dbSan = foreach ($j in 0..9) { foreach ($i in 0..14) { $x = 1000000 + 10000 * $i; $y = 10000 * $j
  "{`"op`":`"net`",`"l`":`"PCCC_VUNG`",`"kin`":true,`"p`":[" + ((@((0, 0), (3000, 0), (6000, 0), (9800, 0), (9800, 3000), (9800, 6000), (9800, 9800), (6000, 9800), (3000, 9800), (0, 9800), (0, 6000), (0, 3000)) | ForEach-Object { "[$($x + $_[0]),$($y + $_[1])]" }) -join ',') + ']}'
  "{`"op`":`"dat`",`"ma`":`"BC_KHOI_DC`",`"p`":[[$($x + 4900),$($y + 4900)]]}" } }
DayBcGhi 'dbr3' ($dbSan -join ','); DayBcGhi 'dbr4' '{"op":"day_bc","hop":[999500,-500,1150500,100500],"tu":[1001000,1000],"he":"dia_chi"}'
$dbRaR = ChayKb 'dbr' @($dbLisp, 'PCCC_SPEC', "$T\dbr1.json", $dbLispR, 'PCCC_SPEC', "$T\dbr2.json", (& $dbDoc 'dbrd'), 'PCCC_SPEC', "$T\dbr3.json", 'PCCC_SPEC', "$T\dbr4.json", 'OSMODE', '0', '_.ZOOM', '_E',
  'PCCC_DAYBC', 'DiaChi', 'W', '29000,-1000', '68000,10000', '', 'PCCC_DAYBC', 'Thuong', 'W', '219000,-5000', '229000,3000', '', '218000,0')
$dbr1 = DocKq 'dbr1'; $dbR = @($dbr1.day_bc); $dbr2 = @((DocKq 'dbr2').day_bc)[0]; $dbr4 = DocKq 'dbr4'; $dbRd = @(DayBcDoc 'dbrd')
$dbHr = { param($ten, $x) @($dbRd | Where-Object { $_.ten -eq $ten -and $_.p[0][0] -eq $x })[0].h }
Kiem ($dbR.Count -eq 8 -and @($dbr1.loi | Where-Object { $_ }).Count -eq 0 -and $dbR[0].mach[0].so -eq 1 -and $dbR[1].mach[0].so -eq 1 -and @($dbR[0].khong_noi).Count -eq 1 -and @($dbR[1].khong_noi).Count -eq 1 -and $dbR[0].khong_noi[0].h -eq (& $dbHr 'BC_KHOI' 6000) -and
  $dbR[1].khong_noi[0].h -eq $dbR[0].khong_noi[0].h -and $dbR[0].khong_noi[0].ly_do -match '"hop"') "day_bc dau bao bi mep hop cat: ca hai zone bao o khong_noi, khong bao dau bao cua zone ben ($($dbR[0].khong_noi | ConvertTo-Json -Compress) $($dbR[1].khong_noi | ConvertTo-Json -Compress) $(@($dbr1.loi)[0].ly_do))"
$dbZmB = "ZM1 \(handle $(& $dbHr 'BC_ZM' 30600)\)[^;]*; ZM2 \(handle $(& $dbHr 'BC_ZM' 31400)\)[^;]*; ZM3 \(handle $(& $dbHr 'BC_ZM' 32200)\) \S+ 30 [^;]* 25:"
Kiem ($dbR.Count -eq 8 -and $dbR[2].canh_bao -match $dbZmB -and $dbR[7].canh_bao -match 'ZM1 \(handle') "day_bc 3 ZM gom mot dai: bao 2 ZM khong co thiet bi, 1 ZM qua 25 dau bao ($($dbR[2].canh_bao))"
Kiem ($dbRaR -match 'PCCC_DAYBC he=dia_chi [^\r\n]*canh_bao=ZM1 \(handle') 'lenh PCCC_DAYBC: cung canh bao ZM o cuoi dong'
$dbB = @(DayBcLop (DayBcTrong $dbRd 99000 132000 -1000 4000) $CH); $dbNgM = @($dbR[3].mach | Where-Object { $_.loai -eq 'chuong' })
Kiem ((@($dbNgM | ForEach-Object { "$($_.ten):$($_.so)" }) -join ' ') -eq 'CM1:1 CM2:1 R2ML1:1' -and (DayBcTong $dbB) -eq 36000 -and (DayBcBang (($dbNgM | Measure-Object m -Sum).Sum) 36 0.01) -and (DayBcLien $dbB @(100000, 0)) -and
  (DayBcQua $dbB @((110000, 0), (120000, 0), (130000, 0), (110000, 2000), (120000, 2000), (130000, 2000)))) "day_bc 2 CM + 1 R2ML mot hang: mot duong nguon chung 30 m + 3 nhanh 2 m, khong ve chong ($(DayBcTong $dbB) mm: $($dbB.dong -join ' | '))"
$dbDt = @(foreach ($x in 150000, 170000, 190000) { , @(DayBcTrong $dbRd ($x - 3000) ($x + 9000) -2000 8000 | Where-Object { $_.ten -eq 'BC_DTCD' } | ForEach-Object { $_.p[0] }) })
Kiem ($dbR.Count -eq 8 -and $dbDt[0][0] -gt 150000 -and $dbDt[0][0] -lt 158000 -and $dbDt[0][1] -gt 0 -and $dbDt[0][1] -lt 6000 -and ([Math]::Abs($dbDt[0][0] - 157930) + [Math]::Abs($dbDt[0][1] - 5930)) -eq 500 -and -not $dbR[4].canh_bao) "day_bc nut an sat goc phong: dien tro cuoi re vao trong vung, khong xuyen tuong ($($dbDt[0] -join ','))"
Kiem ("$($dbDt[1])" -eq '172500 200' -and -not $dbR[5].canh_bao) "day_bc dien tro cuoi khong quay lai nam canh day vua den ($($dbDt[1] -join ','))"
$dbB = @($dbr1.day_bc | Where-Object { $_.canh_bao -match '\(190800, 300\)' })
Kiem ("$($dbDt[2])" -eq '190800 300' -and $dbB.Count -eq 1) "day_bc het huong dat dien tro cuoi: giu cho cu, canh bao kem toa do ($($dbB.canh_bao))"
$dbB = @($dbr1.day_bc)[-1]
Kiem ($dbB.mach[0].so -eq 3 -and $dbB.mach[0].module -eq 2 -and @($dbB.khong_noi).Count -eq 1 -and $dbB.khong_noi[0].ly_do -match 'BC_HOP_MODULE') "day_bc hop dung module: khong vao mach vong, bao o khong_noi ($($dbB | ConvertTo-Json -Compress -Depth 4))"
Kiem ((@($dbr2.mach | ForEach-Object { "$($_.ten):$($_.so)" }) -join ' ') -eq 'TIN_HIEU:2 CHUONG:1' -and @($dbr2.khong_noi).Count -eq 1 -and $dbr2.khong_noi[0].h -eq (& $dbHr 'CHUONG_TO' 222000) -and $dbr2.khong_noi[0].ly_do -match '3 m.*CHUONG_TO') "day_bc khoi khong ma canh 5 m co chu CHUONG: khong noi, bao handle; ky hieu 0,4 m van noi ($($dbr2 | ConvertTo-Json -Compress -Depth 4))"
Kiem ($dbRaR -match 'PCCC_DAYBC he=thuong tin_hieu=2 [^\r\n]* chuong=1 [^\r\n]*khoi_to=1 ') 'lenh PCCC_DAYBC: dem khoi khong ma qua to'
Kiem ($dbr4.ok -and @($dbr4.day_bc)[0].mach[0].so -eq 150 -and $dbr4.ms -lt 10000) "day_bc san 150 vung 12 dinh duoi 10 giay ($($dbr4.ms) ms, $(@($dbr4.day_bc)[0].m) m, ne_loi $(@($dbr4.day_bc)[0].ne_loi))"
$dbAnh = @(@($db1.anh) + @($db6.anh) + @($dbn1.anh) | Where-Object { $_ })
Kiem ($dbAnh.Count -eq 3 -and @($dbAnh | Where-Object { -not (Test-Path $_) -or (DocAnh $_).mau -le 1 }).Count -eq 0) "anh day_bc: $($dbAnh -join ' ')"
} catch { Kiem $false "ca_day_bc dut giua chung, dong $($_.InvocationInfo.ScriptLineNumber): $_" }
