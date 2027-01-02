# Ca thu thao tac spec "binh", "duong_thoat". Chay le: chay_thu.ps1 -Chi binh. Khong dat bien $t, $loi, $c, $f (de bien cua bo thu).
# Mat bang dung bang tuong + cua + chu (mm), vung ve tay bang layer PCCC_VUNG.
#   A (x0 = 0): nha 38 x 12 m, hanh lang giua rong 2 m, 12 phong, hai buong thang. B (x0 = 100000): hai gian 16 x 10 m ngan nhau khong co cua thong, moi gian mot cua ra ngoai. C (x0 = 200000): gian 50 x 40 m, cot 0,5 m moi 9 m.
try {
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"; $env:TKPCCC_TT_DIR = "$GOC\07_CAD\19_TINH_TOAN_PCCC"
Copy-Item "$GOC\03_DU_LIEU\bo_tri_chuong_exit.json" $T
function BiP($x0, $ds) { '[' + (($ds | ForEach-Object { "[$($_[0] + $x0),$($_[1])]" }) -join ',') + ']' }
function BiTuong($x0, $ds, $them) { "{`"op`":`"tuong`",`"d`":200,`"p`":$(BiP $x0 $ds)$them}" }
function BiCua($x0, $x, $y, $w, $vx, $vy) { "{`"op`":`"cua`",`"p`":[$($x + $x0),$y],`"w`":$w,`"ve`":[$($vx + $x0),$vy],`"mo`":`"trai`"}" }
function BiTen($x0, $x, $y, $ten) { "{`"op`":`"chu`",`"l`":`"TEN PHONG`",`"t`":`"$ten`",`"p`":[$($x + $x0),$y],`"cao`":250,`"can`":`"giua`"}" }
function BiO($x1, $y1, $x2, $y2) { @(($x1, $y1), ($x2, $y1), ($x2, $y2), ($x1, $y2)) }
function BiVung($x0, $x1, $y1, $x2, $y2) { "{`"op`":`"net`",`"l`":`"PCCC_VUNG`",`"kin`":true,`"p`":$(BiP $x0 (BiO $x1 $y1 $x2 $y2))}" }
function BiGhi($ten, $op) { "{`"ops`":[$($op -join ',')]}" | Set-Content -Encoding ascii "$T\$ten.json" }
function BiTo($x1, $y1, $x2, $y2) { "(entmake '((0 . `"HATCH`") (100 . `"AcDbEntity`") (8 . `"COT`") (100 . `"AcDbHatch`") (10 0.0 0.0 0.0) (210 0.0 0.0 1.0) (2 . `"SOLID`") (70 . 1) (71 . 0) (91 . 1) (92 . 3) (72 . 0) (73 . 1) (93 . 4) (10 $x1.0 $y1.0 0.0) (10 $x2.0 $y1.0 0.0) (10 $x2.0 $y2.0 0.0) (10 $x1.0 $y2.0 0.0) (97 . 0) (75 . 0) (76 . 1) (98 . 1) (10 0.0 0.0 0.0)))" }
function BiOp($op, $h, $ra, $them) { $r = ''; if ($ra) { $r = ',"loi_ra":' + $ra }; '{"op":"' + $op + '","hop":[' + ($h -join ',') + ']' + $r + $them + '}' }
function BiLop($d, $l) { $x = @($d.doc | ForEach-Object { $_.ds } | Where-Object { $_.l -eq $l }); if ($x.Count) { ($x | Measure-Object n -Sum).Sum } else { 0 } }
function BiBao($d, $mau) { @($d.canh_bao | Where-Object { $_ -match $mau }).Count -gt 0 }
$biA = @(-1000, -1000, 39000, 13000); $biB = @(99000, -3000, 133000, 11000); $biC = @(198000, -3000, 252000, 43000)
$biRa = '[[4000,6000],[34000,6000]]'; $biRb = '[[108000,0],[124000,0]]'; $biRc = '[[225000,0],[225000,40000]]'
$biNen = @((BiTuong 0 (BiO 0 0 38000 12000) ',"kin":true'), (BiTuong 0 @((4000, 0), (4000, 12000))), (BiTuong 0 @((34000, 0), (34000, 12000))), (BiTuong 0 @((4000, 5000), (34000, 5000))), (BiTuong 0 @((4000, 7000), (34000, 7000))))
foreach ($i in 1..5) { $x = 4000 + 5000 * $i; $biNen += BiTuong 0 @(($x, 0), ($x, 5000)); $biNen += BiTuong 0 @(($x, 7000), ($x, 12000)) }
foreach ($i in 0..5) { $x = 6500 + 5000 * $i; $biNen += @((BiCua 0 $x 7000 900 $x 9000), (BiCua 0 $x 5000 900 $x 3000), (BiTen 0 $x 10500 "VAN PHONG $($i + 1)"), (BiTen 0 $x 1500 "PHONG HOP $($i + 1)"), (BiVung 0 ($x - 2400) 7100 ($x + 2400) 11900), (BiVung 0 ($x - 2400) 100 ($x + 2400) 4900)) }
$biNen += @((BiVung 0 4100 5100 33900 6900), (BiVung 0 100 100 3900 11900), (BiVung 0 34100 100 37900 11900), (BiCua 0 4000 6000 1000 2000 6000), (BiCua 0 34000 6000 1000 36000 6000), (BiTen 0 19000 6000 'HANH LANG'), (BiTen 0 2000 9000 'BUONG THANG BO 1'), (BiTen 0 36000 9000 'BUONG THANG BO 2'))
$biNen += @((BiTuong 100000 (BiO 0 0 32000 10000) ',"kin":true'), (BiTuong 100000 @((16000, 0), (16000, 10000))), (BiVung 100000 100 100 15900 9900), (BiVung 100000 16100 100 31900 9900), (BiCua 100000 8000 0 1200 8000 -2000), (BiCua 100000 24000 0 1200 24000 -2000), (BiTen 100000 8000 5000 'CUA HANG 1'), (BiTen 100000 24000 5000 'CUA HANG 2'))
$biNen += @((BiTuong 200000 (BiO 0 0 50000 40000) ',"kin":true'), (BiVung 200000 100 100 49900 39900), (BiCua 200000 25000 0 1600 25000 -2000), (BiCua 200000 25000 40000 1600 25000 42000), (BiTen 200000 22000 20000 'KHO HANG'), (BiTuong 200000 (BiO 12000 2000 15000 5000) ',"kin":true'))
$biCot = @(foreach ($i in 1..4) { foreach ($j in 1..3) { $x = 200000 + 10000 * $i - 250; $y = 10000 * $j - 250; BiTo $x $y ($x + 500) ($y + 500) } })
$biMa = '{"op":"dem"}'; $biLopA = "{`"op`":`"doc`",`"gi`":`"layer`",`"hop`":[-1000,-20000,60000,13000]}"
BiGhi 'bi_nen' $biNen; BiGhi 'bi_b1' @((BiOp 'binh' $biA), (BiOp 'duong_thoat' $biA))
BiGhi 'bi_thieu' @((BiOp 'binh' $biA $biRa), (BiOp 'binh' $biA $biRa ',"muc":"vua"'))
BiGhi 'bi_a' @((BiOp 'binh' $biA $biRa ',"muc":"trung_binh","loai":"ABC_CO2","p":[0,-3000]'), $biMa, $biLopA)
BiGhi 'bi_a2' @((BiOp 'binh' $biA $biRa ',"muc":"trung_binh","loai":"ABC_CO2"'), $biMa, $biLopA)
BiGhi 'bi_a3' @((BiOp 'binh' $biA $biRa ',"muc":"trung_binh","du_tru":10,"khu":[{"p":[31500,10000],"muc":"cao"}],"mat_na":10,"pha_do":[6000,6000]'), $biMa)
BiGhi 'bi_bc' @((BiOp 'binh' $biB $biRb ',"muc":"trung_binh"'), (BiOp 'binh' $biC $biRc ',"muc":"cao"'), (BiOp 'binh' $biC $biRc ',"muc":"thap"'))
BiGhi 'bi_san' @((BiOp 'binh' $biB $biRb ',"muc":"trung_binh"'), '{"op":"dat","ma":"BINH_BOT","p":[[101000,500],[101500,500]]}', (BiOp 'binh' $biB $biRb ',"muc":"trung_binh"'), $biMa)
$biTn = "{`"op`":`"doc`",`"gi`":`"layer`",`"l`":`"PCCC_THOAT_NAN`",`"hop`":[-1000,-1000,39000,13000]}"
BiGhi 'bi_t1' @('{"op":"thoat_nan","p":[[4100,5100],[33900,5100],[33900,6900],[4100,6900]]}', (BiOp 'duong_thoat' $biA $biRa ',"tu":"cua","gioi_han":10'), $biTn, (BiOp 'duong_thoat' $biA $biRa ',"tu":"cua"'), $biTn)
BiGhi 'bi_t2' @((BiOp 'duong_thoat' $biA $biRa), (BiOp 'duong_thoat' $biC $biRc ',"dai":1200'), '{"op":"doc","gi":"layer","l":"PCCC_THOAT_NAN","hop":[198000,-3000,252000,43000]}')
BiGhi 'bi_anh' @('{"op":"anh","hop":[-1000,-16000,39000,13000],"rong":2400}', '{"op":"anh","hop":[198000,-3000,252000,43000],"rong":2000}')
$biRa0 = ChayKb 'binh' ($biCot + @(foreach ($s in 'bi_nen', 'bi_b1', 'bi_thieu', 'bi_a', 'bi_a2', 'bi_a3', 'bi_bc', 'bi_san', 'bi_t1', 'bi_t2', 'bi_anh') { 'PCCC_SPEC'; "$T\$s.json" }))

$b1 = DocKq 'bi_b1'; Kiem ($b1.ok -and $b1.ve -eq 0 -and @($b1.doc).Count -eq 2 -and $b1.doc[0].buoc -eq 1 -and @($b1.doc[0].loi_ra).Count -eq 2 -and (BiBao $b1.doc[0] '3\.12') -and $b1.doc[1].op -eq 'duong_thoat') "binh, duong_thoat buoc 1: chi tra loi ra, khong ve, nhac khai muc nguy hiem"
$b2 = DocKq 'bi_thieu'; Kiem (@($b2.loi).Count -eq 2 -and $b2.ve -eq 0 -and $b2.loi[0].ly_do -match '3\.12' -and $b2.loi[1].ly_do -match 'trung_binh') 'binh chua khai muc, khai sai muc: bao loi, khong tu doan'
$ba = DocKq 'bi_a'; $da = $ba.doc[0]; $ga = $da.tang[0]
# 12 phong 4,8 x 4,8 + hanh lang 29,8 x 1,8 = 330,1 m2; 330,1 / 150 = 2,2 len 3 binh, ke doi len 4
Kiem ($ba.ok -and $ga.tinh -eq 3 -and $ga.bo_tri -eq 4 -and $ga.ke -eq 2 -and $ba.dem.BINH_BOT -eq 2 -and $ba.dem.BINH_CO2 -eq 2 -and $ba.dem.BINH_NQ -eq 2 -and [Math]::Abs($ga.muc[0].m2 - 330.1) -lt 0.5) "binh nha A muc trung binh: tinh 3, ve 4 binh 2 ke, moi ke mot tieu lenh ($($ga.tinh) / $($ga.bo_tri) / $($ba.dem.BINH_NQ))"
Kiem (@($da.dat | Where-Object { $_.p[1] -gt 5000 -and $_.p[1] -lt 7000 }).Count -eq 2 -and [Math]::Abs($da.dat[0].p[0] - $da.dat[1].p[0]) -gt 15000 -and @($da.dat | Where-Object { [Math]::Min([Math]::Abs($_.p[0] - 4000), [Math]::Abs($_.p[0] - 34000)) -gt 3000 }).Count -eq 0) "binh: ke tren hanh lang, canh hai loi ra, khong tap trung mot cho ($($da.dat[0].p -join ','); $($da.dat[1].p -join ','))"
Kiem ((BiLop $ba 'PCCC_BANG') -eq 2 -and $ga.muc[0].xa_nhat_m -le 20) "binh: co bang thong ke, quang duong xa nhat $($ga.muc[0].xa_nhat_m) m trong 20 m"
$bb = DocKq 'bi_a2'; Kiem ($bb.ok -and $bb.dem.BINH_BOT -eq 2 -and $bb.dem.BINH_CO2 -eq 2 -and $bb.dem.BINH_NQ -eq 2 -and (BiLop $bb 'PCCC_BANG') -eq 2 -and (BiLop $bb 'PCCC_BINH') -eq (BiLop $ba 'PCCC_BINH')) "binh goi lai khong ghi p: thay hinh cu, bang o cho cu ($($bb.dem.BINH_BOT), bang $(BiLop $bb 'PCCC_BANG'))"
$bd = DocKq 'bi_a3'; $gd = $bd.doc[0].tang[0]; $cao = @($gd.muc | Where-Object { $_.muc -eq 'cao' })
# phong 23,04 m2 muc cao: 307,1 / 150 + 23,0 / 100 = 2,28 len 3; du tru 10 % len 1; 4 binh
Kiem ($bd.ok -and @($gd.muc).Count -eq 2 -and [Math]::Abs($cao[0].m2 - 23) -lt 0.3 -and $cao[0].xa_nhat_m -le 15 -and $gd.tinh -eq 3 -and $gd.du_tru -eq 1 -and $gd.bo_tri -eq 4) "binh hai muc trong mot tang, du tru 10 %: 3 + 1 = 4 binh, phong muc cao trong 15 m ($($cao[0].xa_nhat_m))"
Kiem ($bd.dem.DC_TU -eq 2) "binh: tu pha do tai diem da chi, tu mat na ($($bd.dem.DC_TU))"
$be = DocKq 'bi_bc'; $mk = $be.doc[1].tang[0].muc[0].m2; Kiem ([Math]::Abs($mk - 1982) -lt 1 -and (BiBao $be.doc[1] 'khai "dt"')) "binh: o net kin khong co vung rieng giua kho van la san, khong tru khoi dien tich tinh binh ($mk m2)"
$bx = @($be.doc[0].dat | ForEach-Object { $_.p[0] })
Kiem ($be.doc[0].tang[0].tinh -eq 4 -and @($bx | Where-Object { $_ -lt 116000 }).Count -eq 1 -and @($bx | Where-Object { $_ -gt 116000 }).Count -eq 1) "binh hai gian ngan nhau tinh rieng: moi gian 2 binh, khong gop 2,08 len 3 ($($be.doc[0].tang[0].tinh))"
$bc = $be.doc[1].tang[0]; Kiem ($bc.muc[0].gioi_han_m -eq 15 -and $bc.muc[0].xa_nhat_m -le 15 -and -not $be.doc[1].chua_phu -and $bc.bo_tri -ge 20) "binh kho 2000 m2 muc cao: ke o cot giua gian, xa nhat $($bc.muc[0].xa_nhat_m) m trong 15 m, $($bc.bo_tri) binh"
Kiem ((BiBao $be.doc[2] '3\.12') -and $be.doc[2].tang[0].muc[0].dinh_muc -eq 300 -and $be.doc[2].tang[0].bo_tri -lt $bc.bo_tri) 'binh: phong ten kho ma khai muc thap thi nhac xem lai'
$bs = DocKq 'bi_san'; Kiem ($bs.doc[1].co_san -eq 2 -and $bs.doc[1].tang[0].bo_tri -eq 4 -and @($bs.doc[1].dat | Where-Object { -not $_.co_san }).Count -eq 1) "binh ky su da dat thi giu va tinh vao so: gian 1 co san 2, chi them gian 2 ($($bs.doc[1].tang[0].bo_tri))"
$bt = DocKq 'bi_t1'; $th = @($bt.doc | Where-Object { $_.op -eq 'duong_thoat' }); $tl = @($bt.doc | Where-Object { $_.gi -eq 'layer' })
# cua xa nhat cua moi loi ra: cua phong thu ba, cach 12,5 m doc hanh lang, tu cua vao tim hanh lang 1 m
Kiem ($bt.ok -and @($th[0].tuyen).Count -eq 2 -and @($th[0].tuyen | Where-Object { [Math]::Abs($_.l_m - 13.5) -gt 0.4 }).Count -eq 0 -and (BiBao $th[0] 'qu')) "duong_thoat tu cua phong: di giua hanh lang, L = $($th[0].tuyen[0].l_m), $($th[0].tuyen[1].l_m) m (can 13,5); qua gioi han thi bao"
Kiem (@($tl).Count -eq 2 -and $tl[0].ds[0].n -eq $tl[1].ds[0].n -and $tl[0].ds[0].n -gt 20) "duong_thoat goi lai: thay dung hinh cu, hatch thoat_nan con nguyen ($($tl[0].ds[0].n) / $($tl[1].ds[0].n))"
$bu = DocKq 'bi_t2'; $tx = @($bu.doc[0].tuyen); Kiem ($bu.ok -and @($tx | Where-Object { $_.l_m -gt 16 -and $_.l_m -lt 21 }).Count -eq 2 -and @($tx | Where-Object { $_.xa_nhat }).Count -eq 1) "duong_thoat tu cho xa nhat trong phong: L = $($tx[0].l_m), $($tx[1].l_m) m, dai hon tu cua"
Kiem (@($bu.doc[1].tuyen).Count -eq 2 -and $bu.doc[2].ds[0].n -ge 12) "duong_thoat dai 1200 o xuong: hai tuyen, hai net mep, mui ten rong ($($bu.doc[2].ds[0].n) net)"
$ban = DocKq 'bi_anh'; Kiem (@($ban.anh).Count -eq 2) "anh ca binh: $($ban.anh -join ' ; ')"
} catch { "LOI   ca binh dung giua chung: $_"; $script:loi++ }
