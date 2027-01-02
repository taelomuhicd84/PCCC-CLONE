# Ca thu thao tac spec "hong_nuoc", "duong_voi", "cum_van" va khoa "cuon" cua "vong_bv". Chay le: chay_thu.ps1 -Chi hong_nuoc. Khong dat bien $t, $loi, $c, $f (de bien cua bo thu).
# Mat bang dung bang tuong + cua + chu (mm, nhan $k: ban ve met 0.001), vung ve tay bang layer PCCC_VUNG. Ca thu tu do tam voi, khong dung so cua plugin; cho lech 1 m vi diem mau thua.
#   X (x0 = 0): gian trong 50 x 40 m + phong kin 4 x 4 m khong cua + HVT_TU trong bang ky hieu ngoai nha. C (x0 = 100000): gian 54 x 64 m, cot 0,5 m moi 9 m. R (x0 = 200000): gian 120 x 80 m khong cot.
#   V (x0 = 400000): gian 22 x 16 m (dung thang thi mot tu o cua la toi het), vach giua x = 11 m dai 14 m. G1, G2 (x0 = 450000, 500000): hanh lang gay goc, tu co san o dau. A1, A2 (x0 = 600000, 700000): nha nhieu phong hanh lang 30 m. P (x0 = 800000): hanh lang 4 x 2 m.
#   N (x0 = 850000): gian 20 x 12 m, vong ong DN100, nhanh DN25 chan truoc tu.
try {
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"; $env:TKPCCC_TT_DIR = "$GOC\07_CAD\19_TINH_TOAN_PCCC"
Copy-Item "$GOC\03_DU_LIEU\bo_tri_chuong_exit.json" $T
function HnP($k, $x0, $ds) { '[' + (($ds | ForEach-Object { "[$(($_[0] + $x0) * $k),$($_[1] * $k)]" }) -join ',') + ']' }
function HnTuong($k, $x0, $ds, $them) { "{`"op`":`"tuong`",`"d`":$(200 * $k),`"p`":$(HnP $k $x0 $ds)$them}" }
function HnCua($k, $x0, $x, $y, $w, $vx, $vy) { "{`"op`":`"cua`",`"p`":[$(($x + $x0) * $k),$($y * $k)],`"w`":$($w * $k),`"ve`":[$(($vx + $x0) * $k),$($vy * $k)],`"mo`":`"trai`"}" }
function HnTen($k, $x0, $x, $y, $ten) { "{`"op`":`"chu`",`"l`":`"TEN PHONG`",`"t`":`"$ten`",`"p`":[$(($x + $x0) * $k),$($y * $k)],`"cao`":$(250 * $k),`"can`":`"giua`"}" }
function HnNet($k, $x0, $l, $ds) { "{`"op`":`"net`",`"l`":`"$l`",`"kin`":true,`"p`":$(HnP $k $x0 $ds)}" }
function HnO($x1, $y1, $x2, $y2) { @(($x1, $y1), ($x2, $y1), ($x2, $y2), ($x1, $y2)) }
function HnGian($x0, $w, $h, $ten) { HnTuong 1 $x0 (HnO 0 0 $w $h) ',"kin":true'; HnNet 1 $x0 'PCCC_VUNG' (HnO 100 100 ($w - 100) ($h - 100)); HnTen 1 $x0 ($w / 2 + 2500) ($h / 2) $ten }
function HnDat($ma, $x, $y, $goc) { "{`"op`":`"dat`",`"ma`":`"$ma`",`"p`":[[$x,$y]],`"goc`":$goc}" }
function HnOng($dn, $x0, $ds) { "{`"op`":`"ong`",`"ma`":`"ONG_DN$dn`",`"p`":$(HnP 1 $x0 $ds)}" }
function HnOp($k, $h, $them) { "{`"op`":`"hong_nuoc`",`"hop`":[$(($h | ForEach-Object { $_ * $k }) -join ',')]$them}" }
function HnGhi($ten, $op) { "{`"ops`":[$($op -join ',')]}" | Set-Content -Encoding ascii "$T\$ten.json" }
function HnSpec($ds) { $ds | ForEach-Object { 'PCCC_SPEC'; "$T\$_.json" } }
function HnAnh($ten, $h, $r) { HnGhi $ten @("{`"op`":`"anh`",`"hop`":[$($h -join ',')],`"rong`":$r}") }
function HnXa($a, $b) { [Math]::Sqrt([Math]::Pow($a[0] - $b[0], 2) + [Math]::Pow($a[1] - $b[1], 2)) }
function HnBao($d, $mau) { @($d.canh_bao | Where-Object { $_ -match $mau }) }
function HnNhaA($k, $x0) {
  HnTuong $k $x0 @((0, 0), (38000, 0), (38000, 12000), (0, 12000)) ',"kin":true'
  HnTuong $k $x0 @((4000, 0), (4000, 12000)); HnTuong $k $x0 @((34000, 0), (34000, 12000)); HnTuong $k $x0 @((4000, 5000), (34000, 5000)); HnTuong $k $x0 @((4000, 7000), (34000, 7000))
  foreach ($i in 1..5) { $x = 4000 + 5000 * $i; HnTuong $k $x0 @(($x, 0), ($x, 5000)); HnTuong $k $x0 @(($x, 7000), ($x, 12000)) }
  foreach ($i in 0..5) {
    $x = 6500 + 5000 * $i; HnCua $k $x0 $x 7000 900 $x 9000; HnCua $k $x0 $x 5000 900 $x 3000; HnTen $k $x0 $x 10500 "VAN PHONG $($i + 1)"; HnTen $k $x0 $x 1500 "PHONG HOP $($i + 1)"
    HnNet $k $x0 'PCCC_VUNG' (HnO ($x - 2400) 7100 ($x + 2400) 11900); HnNet $k $x0 'PCCC_VUNG' (HnO ($x - 2400) 100 ($x + 2400) 4900)
  }
  HnNet $k $x0 'PCCC_VUNG' (HnO 4100 5100 33900 6900); HnNet $k $x0 'PCCC_VUNG' (HnO 100 100 3900 11900); HnNet $k $x0 'PCCC_VUNG' (HnO 34100 100 37900 11900)
  HnCua $k $x0 4000 6000 1000 2000 6000; HnCua $k $x0 34000 6000 1000 36000 6000; HnTen $k $x0 19000 6000 'HANH LANG'; HnTen $k $x0 2000 9000 'BUONG THANG BO 1'; HnTen $k $x0 36000 9000 'BUONG THANG BO 2'
}
function HnGoc($x0, $goc, $cao) { # hanh lang rong 2 m, goc trong cach dau trai $goc, nhanh len cao $cao
  $b = $goc + 2000; HnTuong 1 $x0 @((0, 0), ($b, 0), ($b, $cao), ($goc, $cao), ($goc, 2000), (0, 2000)) ',"kin":true'
  HnNet 1 $x0 'PCCC_VUNG' @((100, 100), (($b - 100), 100), (($b - 100), ($cao - 100)), (($goc + 100), ($cao - 100)), (($goc + 100), 1900), (100, 1900))
  HnCua 1 $x0 0 1000 1000 -2000 1000; HnTen 1 $x0 9000 1000 'HANH LANG'; HnDat 'HVT_TU' ($x0 + 700) 1772 180
}
function HnTo($x1, $y1, $x2, $y2) { # cot to dac (LISP): cot chi co net vien thi bo doc mat bang coi la do dac
  "(entmake '((0 . `"HATCH`") (100 . `"AcDbEntity`") (8 . `"COT`") (100 . `"AcDbHatch`") (10 0.0 0.0 0.0) (210 0.0 0.0 1.0) (2 . `"SOLID`") (70 . 1) (71 . 0) (91 . 1) (92 . 3) (72 . 0) (73 . 1) (93 . 4) (10 $x1.0 $y1.0 0.0) (10 $x2.0 $y1.0 0.0) (10 $x2.0 $y2.0 0.0) (10 $x1.0 $y2.0 0.0) (97 . 0) (75 . 0) (76 . 1) (98 . 1) (10 0.0 0.0 0.0)))" }
$hnH = @{ X = @(-2000, -6000, 58000, 42000); C = @(98000, -2000, 156000, 66000); R = @(198000, -2000, 322000, 82000); V = @(398000, -2000, 442000, 22000); G1 = @(447000, -3000, 477000, 9000); G2 = @(497000, -3000, 527000, 9000)
  A1 = @(599000, -1000, 639000, 13000); A2 = @(699000, -1000, 739000, 13000); P = @(798000, -1000, 805000, 3000); N = @(848000, -2000, 872000, 14000) }
$hnRa = @{ X = '[[25000,0],[25000,40000]]'; C = '[[127000,0],[127000,64000]]'; R = '[[260000,0]]'; V = '[[405000,0]]'; G1 = '[[450000,1000]]'; G2 = '[[500000,1000]]'; A1 = '[[604000,6000],[634000,6000]]'; A2 = '[[704000,6000],[734000,6000]]'; P = '[[800000,1000]]'; N = '[[850000,6000]]' }
$hnThem = @{ X = ',"so_tia":2,"cuon":2'; C = ',"so_tia":2,"cuon":1'; R = ',"so_tia":2'; V = ',"so_tia":1'; G1 = ',"so_tia":1'; G2 = ',"so_tia":1'; A1 = ',"so_tia":1,"voi":true'; A2 = ',"so_tia":2'; P = ',"so_tia":2'; N = ',"so_tia":1' }
$hnTt = 'X', 'C', 'R', 'V', 'G1', 'G2', 'A1', 'A2', 'P', 'N'
$hnCot = @(foreach ($i in 1..5) { foreach ($j in 1..6) { $x = 100000 + 9000 * $i - 250; $y = 9000 * $j + 250; HnTo $x $y ($x + 500) ($y + 500) } })
$hnVong = @((3000, 3000), (17000, 3000), (17000, 9000), (3000, 9000), (3000, 3000))
HnGhi 'hn_nen' (@(HnGian 0 50000 40000 'XUONG') + @((HnCua 1 0 25000 0 1600 25000 -2000), (HnCua 1 0 25000 40000 1600 25000 42000), (HnDat 'HVT_TU' 5000 -4000 0),
    (HnTuong 1 0 (HnO 52000 0 56000 4000) ',"kin":true'), (HnNet 1 0 'PCCC_VUNG' (HnO 52100 100 55900 3900)), (HnTen 1 0 54000 2000 'KHO KIN')) +
  @(HnGian 100000 54000 64000 'XUONG COT') + @((HnCua 1 100000 27000 0 1600 27000 -2000), (HnCua 1 100000 27000 64000 1600 27000 66000)) +
  @(HnGian 200000 120000 80000 'KHO LON') + @(HnCua 1 200000 60000 0 1600 60000 -2000) +
  @(HnGian 400000 22000 16000 'XUONG VACH') + @((HnTuong 1 400000 @((11000, 0), (11000, 14000))), (HnCua 1 400000 5000 0 1200 5000 -2000)) +
  @(HnGoc 450000 21600 4000) + @(HnGoc 500000 19600 4900) + @(HnNhaA 1 600000) + @(HnNhaA 1 700000) +
  @(HnGian 800000 4000 2000 'HANH LANG') + @(HnCua 1 800000 0 1000 1000 -2000 1000) +
  @(HnGian 850000 20000 12000 'XUONG NHO') + @((HnCua 1 850000 0 6000 1000 -2000 6000), (HnDat 'HVT_TU' 860000 228 0), (HnOng 100 850000 $hnVong), (HnOng 25 850000 @((8500, 3000), (8500, 1500), (11000, 1500))), '{"op":"chu","l":"PCCC_NHAN","t":"DN25","p":[861500,1800],"cao":250,"can":"giua"}'))
HnGhi 'hn_nut' @("{`"op`":`"chuong_nut_den`",`"hop`":[$($hnH.A1 -join ',')],`"loi_ra`":$($hnRa.A1)}", "{`"op`":`"chuong_nut_den`",`"hop`":[$($hnH.A2 -join ',')],`"loi_ra`":$($hnRa.A2)}")
HnGhi 'hn_b1' @((HnOp 1 $hnH.X ''), '{"op":"dem"}'); HnGhi 'hn_thieu' @((HnOp 1 $hnH.X ",`"loi_ra`":$($hnRa.X)"), (HnOp 1 $hnH.X ",`"loi_ra`":$($hnRa.X),`"so_tia`":1,`"cuon`":3"))
$hnVe = @($hnTt | ForEach-Object { HnOp 1 $hnH[$_] ",`"loi_ra`":$($hnRa[$_])$($hnThem[$_])" })
HnGhi 'hn_ve' ($hnVe + '{"op":"dem"}'); HnGhi 'hn_lai' ($hnVe + '{"op":"dem"}' + '{"op":"doc","gi":"dt","l":"PCCC_VUNGBV_VOI","cat":true,"hop":[599000,-1000,639000,13000]}'); HnGhi 'hn_mot' @((HnOp 1 $hnH.N ",`"loi_ra`":$($hnRa.N),`"so_tia`":1"), '{"op":"dem"}')
# Vong: nha chu L x0 = 900000, tang khac cach 10 m ben phai; vong_bv goi o Layout van ve trong Model
HnGhi 'hn_vong0' @((HnNet 1 900000 'PCCC_VUNG' @((0, 0), (30000, 0), (30000, 10000), (10000, 10000), (10000, 30000), (0, 30000))), (HnNet 1 900000 'PCCC_VUNG' (HnO 40000 0 60000 30000)), (HnDat 'HVT_TU' 903000 228 0), (HnDat 'HVT_TU' 945000 228 0))
$hnHv = '"hop":[899000,-1000,931000,31000]'; $hnDoc = "{`"op`":`"doc`",`"gi`":`"dt`",`"l`":`"PCCC_VUNGBV_HVT_TU`",`"cat`":true,`"hop`":[860000,-50000,1000000,50000]}"
HnGhi 'hn_vong1' @("{`"op`":`"vong_bv`",`"ma`":`"HVT_TU`",`"cuon`":1,$hnHv}", '{"op":"vong_bv","ma":"HVT_TU","cuon":1,"hop":[939000,-1000,961000,31000]}', $hnDoc)
HnGhi 'hn_vong2' @("{`"op`":`"vong_bv`",`"ma`":`"HVT_TU`",`"cuon`":1,$hnHv}"); HnGhi 'hn_vong3' @($hnDoc, "{`"op`":`"vong_bv`",`"ma`":`"HVT_TU`",`"cuon`":2,$hnHv}", $hnDoc)
HnGhi 'hn_vong4' @("{`"op`":`"vong_bv`",`"ma`":`"HVT_TU`",`"cuon`":1,`"r`":20,$hnHv}", '{"op":"vong_bv","ma":"HVT_TU","cuon":1}', "{`"op`":`"vong_bv`",`"ma`":`"BC_KHOI`",`"cuon`":1,$hnHv}", "{`"op`":`"vong_bv`",`"ma`":`"HVT_TU`",`"r`":26,$hnHv}", $hnDoc)
$hnVoi = '{"op":"duong_voi","p":[[1100000,0],[1110040,0],[1110040,10040],[1120080,10040]]}'; HnGhi 'hn_voi' @($hnVoi, $hnVoi, '{"op":"doc","gi":"chu","l":"PCCC_VUNGBV_VOI","hop":[1095000,-5000,1135000,15000]}', '{"op":"doc","gi":"dt","l":"PCCC_VUNGBV_VOI","cat":true,"hop":[1095000,-5000,1135000,15000]}')
# Cot dac giua tu va ong chinh: nhanh di sat mat cot, khong xuyen cot
HnGhi 'hn_cot' (@(HnGian 1200000 20000 12000 'XUONG COT NHO') + @((HnCua 1 1200000 0 6000 1000 -2000 6000), (HnDat 'HVT_TU' 1210000 228 0), (HnOng 100 1200000 @((3000, 3000), (17000, 3000), (17000, 9000), (3000, 9000), (3000, 3000))), '{"op":"hong_nuoc","hop":[1198000,-2000,1222000,14000],"loi_ra":[[1200000,6000]],"so_tia":1}'))
HnGhi 'hn_q' (@(HnGian 1400000 20000 12000 'XUONG NHO') + @((HnCua 1 1400000 0 6000 1000 -2000 6000), (HnDat 'HVT_TU' 1410000 228 0), (HnOng 100 1400000 $hnVong), (HnOng 25 1400000 @((8000, 300), (12000, 300))),
    (HnOp 1 @(1398000, -2000, 1422000, 14000) ',"loi_ra":[[1400000,6000]],"so_tia":1,"voi":true'), '{"op":"doc","gi":"dt","l":"PCCC_VUNGBV_VOI","hop":[1398000,-2000,1422000,14000]}',
    (HnOp 1 @(1398000, -2000, 1422000, 14000) ',"loi_ra":[[1400000,6000]],"so_tia":1'), '{"op":"doc","gi":"dt","l":"PCCC_VUNGBV_VOI","hop":[1398000,-2000,1422000,14000]}'))
function HnChep($y) { "{`"op`":`"vong_bv`",`"ma`":`"HVT_TU`",`"cuon`":1,`"hop`":[1299000,$($y - 1000),1331000,$($y + 11000)]}", "{`"op`":`"duong_voi`",`"p`":[[1296000,$($y - 4000)],[1309000,$($y - 4000)],[1309000,$($y - 1000)]]}" }
function HnChepDoc($y) { "{`"op`":`"doc`",`"gi`":`"dt`",`"l`":`"PCCC_VUNGBV*`",`"cat`":true,`"hop`":[1280000,$($y - 30000),1350000,$($y + 30000)]}" }
HnGhi 'hn_c0' (@((HnNet 1 1300000 'PCCC_VUNG' (HnO 0 0 30000 10000)), (HnDat 'HVT_TU' 1303000 228 0)) + @(HnChep 0) + @(HnChepDoc 0))
HnGhi 'hn_c1' (@(HnChep 70000) + @(HnChepDoc 70000) + @(HnChep 0) + @((HnChepDoc 0), (HnChepDoc 70000)))
# Tu dat tay de len ong chinh, sai huong: ap vao tuong, co nhanh DN50 va chu DN50
HnGhi 'hn_ap' (@(HnGian 1500000 20000 12000 'XUONG AP TUONG') + @((HnCua 1 1500000 0 6000 1000 -2000 6000), (HnOng 125 1500000 @((3000, 560), (17000, 560), (17000, 9000), (3000, 9000), (3000, 560))), (HnDat 'HVT_TU' 1510000 500 90), '{"op":"hong_nuoc","hop":[1498000,-2000,1522000,14000],"loi_ra":[[1500000,6000]],"so_tia":1,"cuon":1}', '{"op":"doc","gi":"chu","hop":[1498000,-2000,1522000,14000]}', '{"op":"doc","gi":"dt","l":"PCCC_*","hop":[1509000,-300,1511000,1000]}'))
# Bay tu tren mot vong DN100, tu thu bay dat canh cot co hai net dam chay qua (x0 = 1850000): ap vao mat cot; khoa mot doan mat 7 tu thi nhac, them hai van chia vong thi thoi
$hnDoan = '{"op":"hong_nuoc","hop":[1848000,-2000,1892000,14000],"loi_ra":[[1850000,6000]],"so_tia":1}'
HnGhi 'hn_doan' (@(HnGian 1850000 40000 12000 'XUONG NHIEU TU') + @((HnCua 1 1850000 0 6000 1000 -2000 6000), (HnOng 100 1850000 @((3000, 3000), (37000, 3000), (37000, 9000), (3000, 9000), (3000, 3000))), '{"op":"net","l":"NET_LA","p":[[1859850,100],[1859850,11900]]}', '{"op":"net","l":"NET_LA","p":[[1860150,100],[1860150,11900]]}') +
  @(1856000, 1866000, 1876000 | ForEach-Object { HnDat 'HVT_TU' $_ 228 0; HnDat 'HVT_TU' $_ 11772 180 }) + @((HnDat 'HVT_TU' 1860038 5469 0), $hnDoan, (HnDat 'SPR_VAN_OSY_DN100' 1853000 6000 90), (HnDat 'SPR_VAN_OSY_DN100' 1887000 6000 90), $hnDoan))
# Tu sat tuong buong thang: S (x0 = 1600000) ong chinh o ngoai, ba dong chu chan loi thang; T (x0 = 1700000) ong chinh chi co trong buong thang; U (x0 = 1750000) hai tu thang hang, goi hai lan
function HnThang($x0, $ong) { HnTuong 1 $x0 (HnO 0 0 20000 12000) ',"kin":true'; HnTuong 1 $x0 @((8000, 0), (8000, 5000), (12000, 5000), (12000, 0)); HnNet 1 $x0 'PCCC_VUNG' @((100, 100), (7900, 100), (7900, 5100), (12100, 5100), (12100, 100), (19900, 100), (19900, 11900), (100, 11900)); HnNet 1 $x0 'PCCC_VUNG' (HnO 8100 100 11900 4900)
  HnTen 1 $x0 9800 1500 'BUONG THANG BO 1'; HnTen 1 $x0 5000 9000 'XUONG'; HnCua 1 $x0 0 6000 1000 -2000 6000; HnCua 1 $x0 10000 5000 900 10000 4000; HnDat 'HVT_TU' ($x0 + 12228) 3000 -90; HnOng 100 $x0 $ong }
function HnGhiChu($x, $y, $t, $can) { "{`"op`":`"chu`",`"l`":`"GHICHU`",`"t`":`"$t`",`"p`":[$x,$y],`"cao`":250$can}" }
HnGhi 'hn_thang' (@(HnThang 1600000 @((3000, 6000), (17000, 6000))) + @(3700, 4300, 4900 | ForEach-Object { HnGhiChu 1612120 $_ 'GHI CHU CHAN LOI DI THANG' '' }) + @(HnThang 1700000 @((8500, 2500), (11500, 2500))) +
  @(HnThang 1750000 @((3000, 6000), (17000, 6000)) | ForEach-Object { if ($_ -match 'HVT_TU') { HnDat 'HVT_TU' 1762228 2400 -90 }; $_ }) + @(HnGhiChu 1762500 4300 'GHI CHU CHAN LOI BEN' '') +
  @(1600000, 1700000, 1750000, 1750000 | ForEach-Object { "{`"op`":`"hong_nuoc`",`"hop`":[$($_ - 2000),-2000,$($_ + 22000),14000],`"loi_ra`":[[$_,6000]],`"so_tia`":1}" }))
# Nhanh ngan hon chu, ong chinh DN65: chu DN50 khong duoc lam bo tinh doi co ong chinh (L: x0 = 1800000)
HnGhi 'hn_ngan' (@(HnGian 1800000 40000 12000 'HANH LANG') + @((HnCua 1 1800000 0 6000 1200 -2000 6000), (HnOng 65 1800000 @((-3000, 900), (36000, 900))), (HnDat 'HVT_TU' 1808000 228 0), (HnDat 'HVT_TU' 1820000 228 0), (HnDat 'HVT_TU' 1832000 228 0), '{"op":"hong_nuoc","hop":[1794000,-3000,1842000,14000],"loi_ra":[[1800000,6000]],"so_tia":1}',
    '{"op":"doc","gi":"chu","l":"PCCC_NHAN","hop":[1794000,-3000,1842000,14000]}', '{"op":"so_do_chua_chay","cao_ong":3,"khung":[[1794000,-3000],[1842000,14000]],"nguon":[[1797000,900]],"so_tia":1,"nhom":"1","tai":[1800000,-300000]}', '{"op":"doc","gi":"chu","l":"PCCC_TT_SD_CHU_DN","cat":true,"hop":[1700000,-420000,2100000,-200000]}'))
HnAnh 'hn_anh4' @(1804000, -1000, 1824000, 5000) 1600; HnAnh 'hn_anh5' @(1606000, -500, 1620000, 7500) 1400
HnAnh 'hn_anh1' @(-1000, -6000, 57000, 41000) 2200; HnAnh 'hn_anh2' @(699500, -500, 738500, 12500) 2400; HnAnh 'hn_anh3' @(98000, -2000, 156000, 66000) 2200
[void](ChayKb 'hnx' ($hnCot + @((HnTo 1209750 1200 1210250 1700), (HnTo 1859850 5800 1860150 6200)) + (HnSpec @('hn_nen', 'hn_nut', 'hn_b1', 'hn_thieu', 'hn_ve', 'hn_lai', 'hn_mot', 'hn_vong0', 'hn_vong1')) + @('TILEMODE', '0') + (HnSpec @('hn_vong2')) + @('TILEMODE', '1') + (HnSpec @('hn_cot', 'hn_q', 'hn_ap', 'hn_c0')) + @('OSMODE', '0', 'COPYMODE', '1', '_.ZOOM', '_E', '_.COPY', '_W', '1295000,-6000', '1332000,12000', '', '0,0', '0,70000') + (HnSpec @('hn_c1', 'hn_vong3', 'hn_vong4', 'hn_voi', 'hn_thang', 'hn_ngan', 'hn_doan', 'hn_anh4', 'hn_anh5', 'hn_anh1', 'hn_anh2', 'hn_anh3'))))
$hn = DocKq 'hn_nen'; $v = DocKq 'hn_ve'; $l = DocKq 'hn_lai'; Kiem ($hn.loi.Count -eq 0 -and (DocKq 'hn_nut').loi.Count -eq 0 -and $v.loi.Count -eq 0 -and $v.doc.Count -eq 10) "hong_nuoc: dung hinh va dat du 10 mat bang ($($hn.loi.ly_do) $($v.loi.ly_do))"
$hnD = @{}; foreach ($i in 0..9) { $hnD[$hnTt[$i]] = $v.doc[$i] }
function HnTu($ten) { , @($hnD[$ten].dat | Where-Object { $_.ma -eq 'HVT_TU' } | ForEach-Object { , @([double]$_.p[0], [double]$_.p[1]) }) }
function HnThieu($ten, $x0, $w, $h, $tam, $can) { # so diem luoi 2 m co duoi $can tu trong tam, do theo duong thang
  $tu = HnTu $ten; $n = 0; for ($x = 500; $x -lt $w; $x += 2000) { for ($y = 500; $y -lt $h; $y += 2000) { if (@($tu | Where-Object { (HnXa $_ @(($x + $x0), $y)) -le $tam }).Count -lt $can) { $n++ } } }; $n }
$n = HnThieu 'X' 0 50000 40000 45200 2; Kiem ($n -eq 0 -and (HnTu 'X').Count -ge 2 -and (HnTu 'X').Count -le 5 -and $hnD.X.chua_phu.Count -eq 0 -and $hnD.X.tam_m -eq 44.2) "hong_nuoc gian 50 x 40 m, 2 tia, 2 cuon: moi diem co 2 tu trong tam, khong qua 5 tu ($((HnTu 'X').Count) tu, $n diem thieu)"
$n = HnThieu 'C' 100000 54000 64000 25200 2; $cot = @((HnTu 'C') | Where-Object { $_[0] -gt 102000 -and $_[0] -lt 152000 -and $_[1] -gt 2000 -and $_[1] -lt 62000 })
Kiem ($n -eq 0 -and $cot.Count -ge 1 -and $hnD.C.chua_phu.Count -eq 0) "hong_nuoc gian 54 x 64 m co cot: du 2 tu moi diem, co tu o mat cot ($((HnTu 'C').Count) tu, $($cot.Count) o cot, $n diem thieu)"
$sai = @($cot | Where-Object { $p = $_; $dx = [Math]::Abs((($p[0] - 100000 + 4500) % 9000) - 4500); $dy = [Math]::Abs((($p[1] - 500 + 4500) % 9000) - 4500); -not (($dx -lt 400 -and $dy -lt 300) -or ($dy -lt 400 -and $dx -lt 300)) }); Kiem ($sai.Count -eq 0) "hong_nuoc: tu o cot ap sat mat cot ($($sai | ForEach-Object { $_ -join ',' }))"
Kiem ((HnTu 'R').Count -le 24 -and $hnD.R.chua_phu.Count -ge 1 -and $hnD.R.chua_phu[0].phan_tram -gt 5 -and (HnBao $hnD.R 'chua_phu.*"cuon":2').Count -eq 1) "hong_nuoc gian 120 x 80 m khong cot: khong nhoi tu, bao cho chua phu va goi y 2 cuon ($((HnTu 'R').Count) tu, $($hnD.R.chua_phu[0].phan_tram) %)"
# Vach: duong di phai vong qua dau vach (11 m, 14 m)
$tu = HnTu 'V'; $n = 0; for ($x = 500; $x -lt 22000; $x += 1000) { for ($y = 500; $y -lt 16000; $y += 1000) { $p = @(($x + 400000), $y); $ok = $false; foreach ($a in $tu) { $cheo = ($a[0] -lt 411000) -ne ($p[0] -lt 411000); $d = if ($cheo) { (HnXa $a @(411000, 14000)) + (HnXa @(411000, 14000) $p) } else { HnXa $a $p }; if ($d -le 25200) { $ok = $true } }; if (-not $ok) { $n++ } } }
Kiem ($n -eq 0 -and $tu.Count -ge 2) "hong_nuoc: vach chan thi do theo duong di, khong do thang qua vach ($($tu.Count) tu, $n diem thieu)"
Kiem (($hnD.G1.chua_phu.Count + $hnD.G1.dat.Count) -ge 2) "hong_nuoc: tia nuoc khong be goc, cho khuat sau goc 21 m khong duoc coi la toi ($($hnD.G1.dat.Count) tu)"
Kiem ($hnD.G2.chua_phu.Count -eq 0 -and $hnD.G2.dat.Count -eq 1) "hong_nuoc: qua goc o 19 m roi tia nuoc ban thang toi thi mot tu la du ($($hnD.G2.dat.Count) tu)"
$tu = HnTu 'A1'; Kiem ($tu.Count -eq 2 -and @($tu | Where-Object { $_[1] -lt 5000 -or $_[1] -gt 7000 }).Count -eq 0 -and $hnD.A1.chua_phu.Count -eq 0) "hong_nuoc nha nhieu phong, 1 tia: 2 tu o hanh lang ($($tu.Count))"
$tu = HnTu 'A2'; $gan = 1e9; for ($i = 0; $i -lt $tu.Count; $i++) { for ($j = 0; $j -lt $i; $j++) { $gan = [Math]::Min($gan, (HnXa $tu[$i] $tu[$j])) } }
Kiem ($tu.Count -ge 3 -and $tu.Count -le 4 -and @($tu | Where-Object { $_[1] -lt 5000 -or $_[1] -gt 7000 }).Count -eq 0 -and $gan -ge 4900 -and $hnD.A2.chua_phu.Count -eq 0) "hong_nuoc nha nhieu phong, 2 tia: 3 toi 4 tu o hanh lang, khong sat nhau ($($tu.Count) tu, gan nhat $([int]$gan))"
$nut = @((DocKq 'hn_nut').doc[1].dat | Where-Object { $_.ma -eq 'BC_NUTAN' }); $n = @($nut | Where-Object { $q = $_.p; @($tu | Where-Object { (HnXa $_ $q) -le 1500 -and [Math]::Abs($_[1] - $q[1]) -lt 300 }).Count -ge 1 }).Count; Kiem ($nut.Count -ge 2 -and $n -ge 2) "hong_nuoc: o loi ra tu dat canh nut an ($n tren $($nut.Count) nut)"
Kiem ((HnBao $hnD.A2 'xuy.n ph.ng').Count -le 1 -and (HnBao $hnD.A2 '^HVT_TU .*..').Count -eq 0) "hong_nuoc: khong moi phong mot dong canh bao di xuyen, tu khong de gi ($($hnD.A2.canh_bao.Count) canh bao)"
$tu = HnTu 'P'; $d = if ($tu.Count -eq 2) { HnXa $tu[0] $tu[1] } else { 0 }; Kiem ($tu.Count -eq 2 -and $d -ge 509 -and $d -lt 700 -and (HnBao $hnD.P 'hai .ng ..ng').Count -eq 1) "hong_nuoc hanh lang 4 m, 2 tia: hai tu canh nhau khong de nhau, nhac hai ong dung ($($tu.Count) tu, cach $([int]$d))"
$o = @($hnD.N.ong); $vg = if ($o.Count) { $q = $o[0].noi; ([Math]::Abs($q[1] - 3000) -lt 1 -and $q[0] -ge 853000 -and $q[0] -le 867000) } else { $false }
Kiem ($o.Count -eq $hnD.N.dat.Count -and $vg -and $o[0].dn -eq 50 -and ($o[0].noi[0] -lt 858450 -or $o[0].noi[0] -gt 861050) -and [Math]::Abs($o[0].noi[0] - 861500) -gt 400 -and (HnBao $hnD.N 'c.t ngang').Count -eq 0) "hong_nuoc: nhanh DN50 noi vong DN100, ne nhanh DN25 chan truoc tu, ne chu ($($o.Count) nhanh, noi $($o[0].noi -join ','))"
$o = (DocKq 'hn_cot').doc[0].ong; Kiem (@($o).Count -ge 1 -and $o[0].noi[1] -eq 3000 -and [Math]::Abs($o[0].noi[0] - 1210000) -gt 270 -and [Math]::Abs($o[0].noi[0] - 1210000) -lt 1100) "hong_nuoc: cot chan giua tu va ong thi nhanh di canh cot (noi $($o[0].noi -join ','); $((DocKq 'hn_cot').loi.ly_do))"
$a = DocKq 'hn_ap'; $p = @($a.doc[0].dat | Where-Object { $_.ma -eq 'HVT_TU' })[0]; $q = @($a.doc[2].ds | Where-Object { $_.loai -eq 'INSERT' -and $_.ten -eq 'HVT_TU' }); $o = @($a.doc[0].ong); $n = @($a.doc[1].ds | Where-Object { $_.t -eq 'DN50' }).Count
Kiem ($a.loi.Count -eq 0 -and [Math]::Abs($p.p[1] - 228) -lt 40 -and $q.Count -eq 1 -and [Math]::Abs([Math]::Sin([double]$q[0].goc * [Math]::PI / 180)) -lt 0.01 -and $o.Count -ge 1 -and $o[0].dn -eq 50 -and $n -ge 1 -and (HnBao $a.doc[0] 'b.ng dat').Count -eq 1) "hong_nuoc: tu dat tay de ong chinh thi ap lai vao tuong, co nhanh DN50 ghi co ($($p.p -join ',') goc $($q.goc), $($o.Count) nhanh, $n chu; $($a.loi.ly_do) $($a.doc[0].canh_bao -join ' | '))"
$a = DocKq 'hn_doan'; $p = @($a.doc[0].dat | Where-Object { [Math]::Abs($_.p[0] - 1860000) -lt 800 }); Kiem ($a.loi.Count -eq 0 -and $p.Count -eq 1 -and [Math]::Abs($p[0].p[0] - 1860000) -lt 5 -and [Math]::Abs($p[0].p[1] - 5672) -lt 40) "hong_nuoc: tu dat canh cot thi ap vao giua mat cot, khong dua net dam ($($p[0].p -join ','); $($a.loi.ly_do))"
Kiem ((HnBao $a.doc[0] '7 t\u1ee7 m\u1ea5t n\u01b0\u1edbc.*H\.2\.17').Count -eq 1 -and (HnBao $a.doc[1] 'H\.2\.17').Count -eq 0) "hong_nuoc: mot doan ong ganh 7 tu thi nhac them van, chia vong bang hai van thi thoi ($((HnBao $a.doc[0] 'H\.2\.17') -join ''); $((HnBao $a.doc[1] 'H\.2\.17') -join ''))"
$a = DocKq 'hn_thang'; $o = @($a.doc[0].ong | Where-Object { $_.tu[0] -eq 1612228 }); Kiem ($a.loi.Count -eq 0 -and $o.Count -eq 1 -and $o[0].noi[0] -gt 1612000) "hong_nuoc: nhanh tu cham chu chu khong xuyen tuong buong thang (noi $($o[0].noi -join ','); $($a.loi.ly_do))"
$o = @($a.doc[1].ong | Where-Object { $_.tu[0] -eq 1712228 }); Kiem ($o.Count -eq 0 -and (HnBao $a.doc[1] '\[1712228,3000\].*bu.ng thang').Count -eq 1) "hong_nuoc: ong chinh nam trong buong thang thi khong ve nhanh, bao toa do tu ($($o.Count) nhanh)"
$n = @(foreach ($i in 2, 3) { $q = @($a.doc[$i].ong); $q.Count; @($q | Where-Object { $_.tu[1] -eq 2400 -and [Math]::Abs($_.noi[0] - 1762228) -lt 300 }).Count }); Kiem (($n -join ' ') -eq '2 0 2 0') "hong_nuoc: nhanh khong di xuyen tu ben canh, goi lai van du nhanh cho moi tu (nhanh, xuyen tu: $($n -join ' '))"
$a = DocKq 'hn_ngan'; $n = @($a.doc[1].ds | Where-Object { $_.t -eq 'DN50' }).Count; $o = @($a.doc[3].ds | Where-Object { $_.t -match '^DN65' }).Count
Kiem ($a.loi.Count -eq 0 -and @($a.doc[0].ong).Count -eq 3 -and $n -eq 3 -and $o -ge 1 -and (HnBao $a.doc[2] 'layer DN65').Count -eq 0) "hong_nuoc: nhanh 0,5 m vao ong DN65 co ghi DN50 ma tinh xong ong chinh van DN65 ($n chu DN50, $o chu DN65 tren so do; $($a.loi.ly_do))"
Kiem ((HnBao $hnD.X 'DN65').Count -eq 1 -and $hnD.X.ong.Count -eq 0) "hong_nuoc: chua co ong du co thi khong ve nhanh, nhac goi lai"
$tong = $hnD.A1.duong_voi | ForEach-Object { [Math]::Abs(($_.doan | Measure-Object -Sum).Sum - $_.tong) }; Kiem (@($hnD.A1.duong_voi).Count -eq 2 -and @($tong | Where-Object { $_ -gt 0.01 }).Count -eq 0 -and @($hnD.A1.duong_voi | Where-Object { $_.tong -gt 24.4 }).Count -eq 0) "hong_nuoc voi: moi tu mot duong trai voi, tong bang tong cac doan, khong qua tam"
$moi = @(foreach ($i in 0..9) { @($l.doc[$i].dat | Where-Object { -not $_.co_san }).Count }); Kiem ($l.loi.Count -eq 0 -and ($moi | Measure-Object -Sum).Sum -eq 0 -and $l.ve -eq $l.xoa -and ($l.dem | ConvertTo-Json) -eq ($v.dem | ConvertTo-Json)) "hong_nuoc: goi lai khong them tu, khong them net (tu moi $($moi -join ' '), ve $($l.ve), xoa $($l.xoa))"
$m1 = DocKq 'hn_mot'; Kiem ($m1.loi.Count -eq 0 -and ($m1.dem | ConvertTo-Json) -eq ($v.dem | ConvertTo-Json) -and $m1.xoa -eq 2) "hong_nuoc: goi lai mot tang chi thay net cua tang do (xoa $($m1.xoa))"
$b1 = DocKq 'hn_b1'; Kiem ($b1.ve -eq 0 -and $b1.doc[0].buoc -eq 1 -and $b1.doc[0].loi_ra.Count -ge 2 -and (HnBao $b1.doc[0] 'so_tia').Count -eq 1) "hong_nuoc: thieu loi_ra thi chi tra loi ra, khong ve (ve $($b1.ve))"
$b2 = DocKq 'hn_thieu'; Kiem ($b2.ve -eq 0 -and $b2.loi.Count -eq 2 -and $b2.loi[0].ly_do -match 'H\.5.*H\.6' -and $b2.loi[1].ly_do -match 'cuon') "hong_nuoc: thieu so_tia, cuon sai thi bao loi, khong ve ($($b2.loi.ly_do))"
Kiem ((HnBao $hnD.X 'KHO KIN').Count -eq 1 -and $hnD.X.co_san -eq 0) "hong_nuoc: phong kin duoc canh bao; HVT_TU trong bang ky hieu khong tinh la tu"
# Vong R
$g1 = DocKq 'hn_vong1'; $g3 = DocKq 'hn_vong3'; $g4 = DocKq 'hn_vong4'
function HnCung($ds) { @($ds | Where-Object { $_.loai -eq 'ARC' }) }
function HnVongSai($cung, [int]$r) { # cung sai ban kinh, hoac co diem ngoai nha qua 0,7 m; nha L va nha ben (40-60 m) deu o x0 = 900000
  $n = 0; foreach ($a in $cung) { if ([Math]::Abs($a.r - $r) -gt 1) { $n++; continue }; $tr = $a.c[0] -lt 935000; $g1 = [double]$a.goc[0]; $g2 = [double]$a.goc[1]; if ($g2 -lt $g1) { $g2 += 360 }
    for ($g = $g1; $g -le $g2; $g += 1) { $x = $a.c[0] + $r * [Math]::Cos($g * [Math]::PI / 180) - 900000; $y = $a.c[1] + $r * [Math]::Sin($g * [Math]::PI / 180); $e = 700
      $trong = if ($tr) { $x -ge -$e -and $y -ge -$e -and (($x -le 30000 + $e -and $y -le 10000 + $e) -or ($x -le 10000 + $e -and $y -le 30000 + $e)) } else { $x -ge 40000 - $e -and $x -le 60000 + $e -and $y -ge -$e -and $y -le 30000 + $e }; if (-not $trong) { $n++; break } } }; $n }
$c1 = HnCung $g1.doc[2].ds; $c2 = HnCung $g3.doc[0].ds; $c3 = HnCung $g3.doc[2].ds
Kiem ($g1.loi.Count -eq 0 -and $c1.Count -ge 3 -and (HnVongSai $c1 20000) -eq 0 -and $g1.doc[0].r -eq 20) "vong_bv cuon 1: cung R 20 m chi o trong nha minh, khong sang tang ben ($($c1.Count) cung, $(HnVongSai $c1 20000) sai)"
$bk = @($g1.doc[2].ds | Where-Object { $_.loai -eq 'LINE' }); Kiem ($bk.Count -ge 1 -and @($bk | Where-Object { [Math]::Abs($_.p[0][0] - $_.p[1][0]) -lt 1 -or [Math]::Abs($_.p[0][1] - $_.p[1][1]) -lt 1 }).Count -eq 0) "vong_bv cuon: ban kinh khong nam ngang, dung nen khong che nhanh ong vao tu ($($bk.Count) ban kinh)"
Kiem ((DocKq 'hn_vong2').loi.Count -eq 0 -and $g3.doc[0].n -eq $g1.doc[2].n -and $c2.Count -eq $c1.Count) "vong_bv cuon: goi lai (dang o Layout) thay dung cai cu trong Model, tang ben con nguyen ($($g1.doc[2].n) net, goi lai $($g3.doc[0].n))"
$moi = @($c3 | Where-Object { $_.c[0] -lt 935000 }); Kiem ($g3.doc[1].r -eq 40 -and (HnVongSai $moi 40000) -eq 0 -and @($c3 | Where-Object { $_.c[0] -lt 935000 -and [Math]::Abs($_.r - 20000) -lt 1 }).Count -eq 0) "vong_bv cuon 2: R 40 m, het cung 20 m cu ($($moi.Count) cung)"
Kiem ($g4.loi.Count -eq 3 -and $g4.ve -eq 1 -and @($g4.doc[1].ds | Where-Object { $_.hop[2] -lt 935000 -and $_.loai -ne 'CIRCLE' }).Count -eq 0) "vong_bv: cuon kem r, thieu hop, sai ma thi bao loi; doi sang r thi ve vong tron nhu cu, het cung ($($g4.loi.Count) loi, ve $($g4.ve))"
# Duong voi
$w = DocKq 'hn_voi'; $chu = @($w.doc[2].ds | ForEach-Object { $_.t }); Kiem ($w.loi.Count -eq 0 -and $w.doc[0].tong -eq 30 -and @($chu | Where-Object { $_ -eq '10,0' }).Count -eq 3 -and @($chu | Where-Object { $_ -match '= 30,0 m$' }).Count -eq 1) "duong_voi: tong la tong cac so da ghi 10,0 x 3 = 30,0; goi lai thay duong cu ($($chu -join ' | '))"

# --- Ban ve met: nha A 2 tia
HnGhi 'hnm_nen' (HnNhaA 0.001 0); HnGhi 'hnm_ve' @((HnOp 0.001 @(-1000, -1000, 39000, 13000) ',"loi_ra":[[4,6],[34,6]],"so_tia":2'), '{"op":"vong_bv","ma":"HVT_TU","cuon":1,"hop":[-1,-1,39,13]}', '{"op":"doc","gi":"dt","l":"PCCC_VUNGBV_HVT_TU","cat":true,"hop":[-50,-50,90,60]}')
[void](ChayKb 'hnm' (@('INSUNITS', '6') + (HnSpec @('hnm_nen', 'hnm_ve')))); $m1 = DocKq 'hnm_ve'; $n = @($m1.doc[0].dat).Count
Kiem ($m1.loi.Count -eq 0 -and $n -ge 3 -and $n -le 4 -and @($m1.doc[0].dat | Where-Object { $_.p[1] -lt 5 -or $_.p[1] -gt 7 }).Count -eq 0 -and @(HnCung $m1.doc[2].ds | Where-Object { [Math]::Abs($_.r - 20) -gt 0.01 }).Count -eq 0) "hong_nuoc, vong_bv ban ve met: nhu ban ve mm ($n tu; $($m1.loi.ly_do))"

# --- Cum van: W1 (x0 = 0) vong DN80, nguon 1 chay +x, nguon 2 chay -x; W2 (x0 = 100000) ong DN100 mot nguon, nhanh tu noi truoc cum; W3 (x0 = 200000) ong qua ngan
$hnVong = @((5000, 0), (45000, 0), (45000, 20000), (5000, 20000), (5000, 0))
function CvNguon($dn) { HnOng $dn 0 @((0, 10000), (5000, 10000)); HnOng $dn 0 @((50000, 10000), (45000, 10000)) }
$cvNhanh = @(foreach ($i in 0..8) { $x = 8000 + 4000 * $i; HnOng 25 0 @(($x, 0), ($x, 9000)); "{`"op`":`"dat`",`"ma`":`"SPR_DAU_UP`",`"p`":[[$x,3000],[$x,6000],[$x,9000]]}" })
$cvW1 = '"hop":[-8000,-3000,58000,23000]'; $cv = "{`"op`":`"cum_van`",$cvW1,`"nguon`":[[0,10000],[50000,10000]],`"tiep_nuoc`":[53000,15000]"; $cvDoc = '{"op":"dem"}'
HnGhi 'cv_nen' (@(HnOng 80 0 $hnVong) + @(CvNguon 80) + $cvNhanh + @((HnOng 100 100000 @((0, 0), (6000, 0), (6000, 10000))), (HnOng 50 100000 @((500, 0), (500, 2000))), (HnOng 100 200000 @((0, 0), (1200, 0), (1200, 5000))), (HnOng 100 200000 @((1200, 0), (1200, -5000)))))
HnGhi 'cv_av' @("$cv}", $cvDoc, '{"op":"doc","gi":"dt","l":"PCCC_ONG_DN80","cat":true,"hop":[-8000,-3000,58000,23000]}'); HnGhi 'cv_lai' @("$cv}", $cvDoc); HnGhi 'cv_mai' @('{"op":"mai","noc":[[12000,-1000],[12000,21000]],"z_noc":9,"z_hien":6}', "$cv}", $cvDoc)
HnGhi 'cv_dn' (@('{"op":"xoa","l":"PCCC_ONG_DN80*","hop":[-8000,-3000,58000,23000]}') + @(HnOng 100 0 $hnVong) + @(CvNguon 100) + @("$cv}", $cvDoc)); HnGhi 'cv_fs' @("$cv,`"kieu`":`"fs`"}", $cvDoc)
HnGhi 'cv_loi' @('{"op":"cum_van","hop":[199000,-6000,210000,6000],"nguon":[[200000,0]]}', '{"op":"cum_van","hop":[-8000,-3000,58000,23000],"nguon":[[-2000,10000]]}', '{"op":"cum_van","hop":[-8000,-3000,58000,23000]}', $cvDoc)
HnGhi 'cv_truoc' @('{"op":"cum_van","hop":[98000,-2000,108000,11000],"nguon":[[100000,0]]}'); HnGhi 'cv_tay' @((HnOng 100 300000 @((0, 0), (4000, 0), (4000, -11000))), (HnOng 100 300000 @((4000, -11000), (24000, -11000))), (HnDat 'SPR_VAN_OSY_DN100' 304000 -6000 -90), (HnDat 'SPR_VAN_BD' 303939 -6700 180), (HnDat 'SPR_VAN_OSY_DN100' 304000 -8200 -90),
    '{"op":"cum_van","hop":[297000,-20000,327000,3000],"nguon":[[300000,0]],"tiep_nuoc":[301500,-3000]}', '{"op":"doc","gi":"dt","l":"PCCC_ONG_DN100","cat":true,"hop":[297000,-20000,327000,3000]}')
HnGhi 'cv_cho' @('{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[-500,5000],[4900,5000],[4900,15000],[-500,15000]]}', "$cv}", '{"op":"doc","gi":"chu","hop":[-8000,-3000,58000,23000]}')
# W4 (x0 = 400000): nguon sat mep tren cua hop nen chu roi ra ngoai hop, hai ben cum van day chu; ban chep o duoi 60 m
$cvW4 = { param([double]$y) "{`"op`":`"cum_van`",`"hop`":[389000,$($y - 15500),416000,$($y + 100)],`"nguon`":[[400000,$y]]}" }; $cvD4 = { param([double]$y) "{`"op`":`"doc`",`"gi`":`"dt`",`"l`":`"PCCC_*`",`"cat`":true,`"hop`":[380000,$($y - 25000),425000,$($y + 8000)]}" }
HnGhi 'cv_w4' (@((HnOng 100 400000 @((0, 0), (0, -15000))), (HnOng 100 400000 @((-10000, -15000), (15000, -15000)))) + @(foreach ($i in 0..13) { foreach ($x in 397400, 402600) { HnGhiChu $x (-200 - 400 * $i) 'GHI CHU KET CAU' ',"can":"giua"' } }) +
  @((& $cvW4 0), (& $cvD4 0), '{"op":"doc","gi":"dt","l":"GHICHU","cat":true,"hop":[380000,-25000,425000,8000]}', (& $cvW4 0), (& $cvD4 0)))
HnGhi 'cv_w4c' @((& $cvW4 0), (& $cvD4 -60000), (& $cvW4 -60000), (& $cvD4 -60000), (& $cvD4 0)); HnAnh 'cv_anh3' @(392000, -17500, 412000, 4000) 1600
HnAnh 'cv_anh' @(-1000, -2000, 56000, 22000) 2400; HnAnh 'cv_anh2' @(-500, 8000, 5500, 12000) 1600
[void](ChayKb 'hnv' ((HnSpec @('cv_nen', 'cv_av', 'cv_anh', 'cv_anh2', 'cv_lai', 'cv_mai', 'cv_dn', 'cv_fs', 'cv_loi', 'cv_truoc', 'cv_tay', 'cv_cho', 'cv_w4', 'cv_anh3')) + @('OSMODE', '0', 'COPYMODE', '1', '_.ZOOM', '_E', '_.COPY', '_W', '380000,-25000', '425000,8000', '', '0,0', '0,-60000') + (HnSpec @('cv_w4c'))))
function CvMa($d, $ma) { @($d.dat | Where-Object { $_.ma -like $ma }) }
$a = DocKq 'cv_av'; $d = $a.doc[0]; $trai = @($d.dat | Where-Object { $_.p[0] -lt 5000 -and $_.p[0] -gt 0 } | Sort-Object { $_.p[0] } | ForEach-Object ma); $phai = @($d.dat | Where-Object { $_.p[0] -gt 45000 -and $_.p[0] -lt 50000 -and [Math]::Abs($_.p[1] - 10000) -lt 5 } | Sort-Object { -$_.p[0] })
Kiem ($a.loi.Count -eq 0 -and ($trai -join ' ') -eq 'SPR_VAN_OSY_DN80 SPR_VAN_BD SPR_VAN_OSY_DN80' -and (@($phai | ForEach-Object ma) -join ' ') -eq 'SPR_VAN_OSY_DN80 HVT_VAN_1C') "cum_van av: duong 1 van cong, van bao dong, van cong; duong 2 van cong, van mot chieu, theo chieu nuoc ($($trai -join ' ') / $(@($phai | ForEach-Object ma) -join ' '); $($a.loi.ly_do))"
$g1 = (CvMa $d 'SPR_VAN_BD')[0].goc; $g2 = [Math]::Abs($phai[1].goc); Kiem ($g1 -eq -90 -and $g2 -eq 180) "cum_van: van bao dong, van mot chieu xoay theo chieu nuoc (goc $g1, $g2)"
$n = @(CvMa $d 'NUOC_TIEP').Count; Kiem ($n -eq 1 -and @(CvMa $d 'HVT_VAN_1C').Count -eq 2 -and $a.dem.ONG_DN80 -gt 130) "cum_van: hong tiep nuoc co nhanh cung co ong va van mot chieu"
$xk = @(CvMa $d 'SPR_VAN_XK'); $ap = @(CvMa $d 'DH_AP'); Kiem ($d.xa.p[0] -eq 24000 -and $d.xa.p[1] -eq 9000 -and $xk.Count -eq 1 -and $ap.Count -eq 1 -and (HnXa $xk[0].p $d.xa.p) -lt 1600 -and (HnXa $ap[0].p $d.xa.p) -lt 1600) "cum_van: dong ho ap, van xa khi o dau phun xa nhat theo duong ong ($($d.xa.p -join ','), $($d.xa.m) m)"
$xc = $d.ong_xa; Kiem (@(CvMa $d 'HVT_VAN_CHAN').Count -eq 1 -and $xc[0] -ge 20000 -and $xc[0] -le 30000 -and $xc[1] -eq 0 -and $a.dem.ONG_DN50 -gt 2.5 -and $a.dem.ONG_DN50 -lt 4) "cum_van: ong xa DN50 co van chan o cho xa nguon nhat cua vong ong ($($xc -join ','), $($a.dem.ONG_DN50) m ca 2 m ong W2)"
$e = DocKq 'cv_lai'; Kiem ($e.loi.Count -eq 0 -and $e.ve -eq $e.xoa -and ($e.dem | ConvertTo-Json) -eq ($a.dem | ConvertTo-Json)) "cum_van: goi lai khong them gi (ve $($e.ve), xoa $($e.xoa))"
$e = DocKq 'cv_mai'; $cao = @(CvMa $e.doc[0] 'SPR_VAN_XK'); Kiem ($e.loi.Count -eq 0 -and $cao.Count -eq 2 -and @($cao | Where-Object { [Math]::Abs($_.p[0] - 12000) -lt 1100 }).Count -eq 1 -and (HnBao $e.doc[0] 'n.c m.i').Count -eq 0) "cum_van: co noc mai thi van xa khi o ong cao nhat ($(@($cao | ForEach-Object { $_.p -join ',' }) -join ' '))"
$e = DocKq 'cv_dn'; Kiem ($e.loi.Count -eq 0 -and -not $e.dem.SPR_VAN_OSY_DN80 -and $e.dem.SPR_VAN_OSY_DN100 -eq 3) "cum_van: doi co ong roi goi lai thi van doi theo ($($e.dem.SPR_VAN_OSY_DN100) van DN100; $($e.loi.ly_do))"
$e = DocKq 'cv_fs'; Kiem ($e.loi.Count -eq 0 -and $e.dem.SPR_VAN_OSY_DN100 -eq 2 -and $e.dem.SPR_CTDC -eq 2 -and -not $e.dem.SPR_VAN_BD -and $e.dem.HVT_VAN_1C -eq 1) "cum_van fs: moi duong van cong va cong tac dong chay, het van bao dong cu"
$n = ($e.dem | ConvertTo-Json); $e = DocKq 'cv_loi'; Kiem ($e.ve -eq 0 -and $e.xoa -eq 0 -and $e.loi.Count -eq 3 -and $e.loi[0].ly_do -match '\[200000,0\]' -and $e.loi[1].ly_do -match '\[-2000,10000\]' -and ($e.dem | ConvertTo-Json) -eq $n) "cum_van: ong qua ngan, nguon khong trung dau ong, thieu nguon thi bao loi kem toa do, ban ve con nguyen ($($e.loi.ly_do -join ' | '))"
$e = DocKq 'cv_cho'; $n = @($e.doc[1].ds | Where-Object { $_.t -match '^C.M VAN PCCC$' }).Count; Kiem ($e.loi.Count -eq 0 -and (HnBao $e.doc[0] '5\.6\.1, 5\.6\.2').Count -eq 1 -and (HnBao $e.doc[0] '5\.6\.1, 5\.6\.3').Count -eq 1 -and (HnBao $e.doc[0] 'ra ngo.i nh.').Count -eq 0 -and $n -eq 2) "cum_van: cum trong khu duoc bao ve nhac 5.6.1, 5.6.2, cum ngoai khu nhac 5.6.3; hai may, hai chu ($n; $($e.loi.ly_do))"
Kiem ((HnBao (DocKq 'cv_av').doc[0] '5\.6\.').Count -eq 0) "cum_van: chua ve PCCC_VUNG nao thi khong nhac cho dat cum van"
$e = DocKq 'cv_w4'; $chu = @(@($e.doc[1].ds) + @($e.doc[2].ds) | Where-Object { $_.loai -match 'TEXT' }); $dan = @($e.doc[1].ds | Where-Object { $_.l -eq 'PCCC_NHAN' -and $_.loai -eq 'LWPOLYLINE' -and $_.p.Count -eq 2 }); $n = 0
foreach ($z in $dan) { foreach ($c in $chu) { $h = $c.hop; if (@(0..95 | Where-Object { $x = $z.p[0][0] + ($z.p[1][0] - $z.p[0][0]) * $_ / 100; $y = $z.p[0][1] + ($z.p[1][1] - $z.p[0][1]) * $_ / 100; $x -gt $h[0] -and $x -lt $h[2] -and $y -gt $h[1] -and $y -lt $h[3] }).Count) { $n++ } } }
Kiem ($e.loi.Count -eq 0 -and $dan.Count -ge 1 -and $chu.Count -ge 30 -and $n -eq 0) "cum_van: duong dan cua chu khong gach qua chu nao ($($dan.Count) duong dan, $($chu.Count) chu, $n lan gach; $($e.loi.ly_do))"
$q = DocKq 'cv_w4c'; $n = $e.doc[1].n; Kiem ($q.loi.Count -eq 0 -and $n -gt 5 -and $e.doc[4].n -eq $n -and $q.doc[1].n -eq $n -and $q.doc[3].n -eq $n -and $q.doc[4].n -eq $n) "cum_van: chu nam ngoai hop, goi lai khong them net, ban chep con nguyen ($n net; goi lai $($e.doc[4].n); ban chep $($q.doc[1].n), goi lai o ban chep $($q.doc[3].n), goc $($q.doc[4].n); $($q.loi.ly_do))"
$e = DocKq 'cv_truoc'; Kiem ($e.loi.Count -eq 0 -and (HnBao $e.doc[0] '\[100500,0\].*H\.2\.15').Count -eq 1 -and (HnBao $e.doc[0] '5\.2\.24').Count -eq 1 -and (HnBao $e.doc[0] 'H\.2\.13').Count -eq 1 -and $null -eq $e.doc[0].xa) "cum_van: canh bao tu noi truoc cum, mot nguon, thieu hong tiep nuoc, mang khong dau phun ($($e.loi.ly_do))"
# --- Phep kiem siet: cho noi, chieu van, thu tu van, duong voi khong xuyen tuong, ban kinh trong nha
function CvTiep($ds, $h) { # nhanh hong tiep nuoc: diem dau o gan hong $h, diem cuoi la cho noi
  foreach ($o in $ds) { if ($o.p.Count -lt 2) { continue }; $p = @($o.p | ForEach-Object { , @([double]$_[0], [double]$_[1]) }); if ((HnXa $p[0] $h) -lt 1500) { return , $p }; if ((HnXa $p[-1] $h) -lt 1500) { [array]::Reverse($p); return , $p } }; , @() }
$p = CvTiep $a.doc[1].ds @(53000, 15000); $cuoi = if ($p.Count) { $p[-1] } else { @(0, 0) }; $van = ($phai | ForEach-Object { $_.p[0] } | Measure-Object -Minimum).Minimum
Kiem ($p.Count -ge 2 -and -not ([Math]::Abs($cuoi[1] - 10000) -lt 50 -and $cuoi[0] -gt $van)) "cum_van: hong tiep nuoc noi vao SAU cum van (noi $($cuoi -join ','), van cuoi x $van)"
$mc = @(CvMa $d 'HVT_VAN_1C' | Where-Object { [Math]::Abs($_.p[1] - 10000) -gt 5 -or $_.p[0] -gt 50000 })[0]; $lech = 999
for ($i = 0; $i + 1 -lt $p.Count; $i++) { $u = $p[$i]; $w = $p[$i + 1]; $q = @([double]$mc.p[0], [double]$mc.p[1]); if ([Math]::Abs((HnXa $u $q) + (HnXa $q $w) - (HnXa $u $w)) -lt 2) { $lech = [Math]::Abs((([Math]::Atan2($w[1] - $u[1], $w[0] - $u[0]) * 180 / [Math]::PI - $mc.goc) % 360 + 540) % 360 - 180) } }
Kiem ($lech -lt 1) "cum_van: van mot chieu cua hong tiep nuoc xuoi chieu nuoc vao mang (lech $lech do)"
$e = DocKq 'cv_fs'; $tt = @($e.doc[0].dat | Where-Object { [Math]::Abs($_.p[1] - 10000) -lt 5 }); $t1 = @($tt | Where-Object { $_.p[0] -lt 5000 } | Sort-Object { $_.p[0] } | ForEach-Object ma) -join ' '; $t2 = @($tt | Where-Object { $_.p[0] -gt 45000 } | Sort-Object { -$_.p[0] } | ForEach-Object ma) -join ' '
Kiem ($t1 -eq 'SPR_VAN_OSY_DN100 SPR_CTDC' -and $t2 -eq $t1) "cum_van fs: van cong truoc, cong tac dong chay sau, theo chieu nuoc ($t1 / $t2)"
function HnXuyen($p, $x0) { # so lan duong voi cat tuong nha A ngoai lo cua
  $n = 0; for ($i = 0; $i + 1 -lt $p.Count; $i++) { $x1 = $p[$i][0] - $x0; $y1 = $p[$i][1]; $x2 = $p[$i + 1][0] - $x0; $y2 = $p[$i + 1][1]
    foreach ($y in 5000, 7000) { if (($y1 - $y) * ($y2 - $y) -lt 0) { $x = $x1 + ($x2 - $x1) * ($y - $y1) / ($y2 - $y1); if ($x -gt 4000 -and $x -lt 34000 -and [Math]::Abs((($x - 4000) % 5000) - 2500) -gt 450) { $n++ } } }
    foreach ($x in 4000, 9000, 14000, 19000, 24000, 29000, 34000) { if (($x1 - $x) * ($x2 - $x) -lt 0) { $y = $y1 + ($y2 - $y1) * ($x - $x1) / ($x2 - $x1); if (($x -eq 4000 -or $x -eq 34000) -and [Math]::Abs($y - 6000) -gt 500 -or $x -ne 4000 -and $x -ne 34000 -and ($y -lt 5000 -or $y -gt 7000)) { $n++ } } } }; $n }
$o = @($l.doc[10].ds | Where-Object { $_.loai -eq 'LWPOLYLINE' }); $n = ($o | ForEach-Object { HnXuyen $_.p 600000 } | Measure-Object -Sum).Sum; Kiem ($o.Count -ge 2 -and $n -eq 0) "hong_nuoc voi: duong trai voi qua cua, khong xuyen tuong ($($o.Count) net, $n lan xuyen)"
function HnNgoai($ds) { @($ds | Where-Object { $_.loai -eq 'LINE' -and $_.p[0][0] -lt 935000 } | ForEach-Object { $_.p } | Where-Object { $x = $_[0] - 900000; $y = $_[1]; -not ($x -ge -700 -and $y -ge -700 -and (($x -le 30700 -and $y -le 10700) -or ($x -le 10700 -and $y -le 30700))) }).Count }
$v1 = HnNgoai (DocKq 'hn_vong1').doc[2].ds; $v3 = HnNgoai (DocKq 'hn_vong3').doc[2].ds; Kiem ($v1 -eq 0) "vong_bv cuon 1: duong ban kinh nam trong nha ($v1 dau ngoai)"; Kiem ($v3 -eq 0) "vong_bv cuon 2: ca tang nam trong R thi duong ban kinh dung o mep nha ($v3 dau ngoai)"
$q = DocKq 'hn_q'; Kiem ($q.loi.Count -eq 0 -and @($q.doc[0].ong).Count -eq @($q.doc[0].dat).Count -and @($q.doc[0].ong).Count -ge 1) "hong_nuoc: ong DN25 di ngang qua tu khong tinh la da noi, van ve nhanh ($(@($q.doc[0].ong).Count) nhanh, $(@($q.doc[0].dat).Count) tu)"
Kiem ($q.doc[1].n -ge 3 -and $q.doc[3].n -eq $q.doc[1].n) "hong_nuoc: goi lai khong ghi voi thi duong voi cu duoc ve lai ($($q.doc[1].n) net, sau $($q.doc[3].n))"
$q = DocKq 'hn_c0'; $n0 = $q.doc[2].n; $q = DocKq 'hn_c1'; Kiem ($n0 -ge 7 -and $q.loi.Count -eq 0 -and $q.doc[2].n -eq $n0 -and $q.doc[5].n -eq $n0 -and $q.doc[6].n -eq $n0) "vong_bv, duong_voi: tang chep (COPY) goi lai thi thay net cua dung tang do ($n0 net; ban chep $($q.doc[2].n), sau khi goi tang goc: goc $($q.doc[5].n), chep $($q.doc[6].n))"
$q = DocKq 'cv_tay'; $p = CvTiep $q.doc[1].ds @(301500, -3000); $cuoi = if ($p.Count) { $p[-1] } else { @(0, 0) }; Kiem ($q.loi.Count -eq 0 -and $cuoi[1] -lt -8200) "cum_van: van dat tay o doan ong sau co, hong tiep nuoc van noi SAU van cuoi (noi $($cuoi -join ','); $($q.loi.ly_do))"
} catch { Kiem $false "hong_nuoc: $($_.Exception.Message) ($($_.InvocationInfo.ScriptLineNumber))" }
