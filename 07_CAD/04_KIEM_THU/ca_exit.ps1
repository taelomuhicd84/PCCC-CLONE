# Ca thu duong di, loi ra, bien chi huong cua "den_exit" (17_DO_ROI_SU_CO\cad\BoTriExit.cs, 05_NEN_TANG_TINH\cad\BoTriTuong.cs). Chay le: chay_thu.ps1 -Chi exit.
# Khong dat bien $t, $loi, $c, $f (de bien cua bo thu). Moi mat bang mot goc x0, toa do viet theo mm cua rieng no; bien kiem bang dieu kien (nhin thay, chi dung phia), khong khoa toa do.
#   L: hanh lang chu L, loi ra o tuong ben, cach goc 5 m. X: y nhu L, xoay 30 do. S: hanh lang mo vao sanh, hai vung rieng, cua o dau sanh. T: chu T ra o dau than.
#   H: hanh lang 24 m, cua trong hoc giua tuong. U: hanh lang chu U om hoi truong thong hai canh. Q: hai hanh lang chi noi qua hoi truong. K: hai hanh lang 40 m khong thong nhau.
#   M: mat kinh ho 8,4 m. B: hai tang, cua ra cho trong. P: phong hep khong ten, phong ten go phong TCVN3.
# Ban ve ex2: N: nha 24 phong quanh 4 loi, hanh lang ve mot vung bao. R1, R2, R4, R12: hanh lang vong quanh 1, 2, 4, 12 loi (72 phong), vung do rai_phong nhan. V: hai hanh lang ngang, nhanh dung, sanh, 4 vung, giao diem hai tim nam ngoai ca hai vung.
#   Q2: nhu Q, moi hanh lang co loi ra rieng. H2: hanh lang 40 m, hoc nong 1 m. M2: so do canh mat kinh. C*: cua ban cong, nhieu cach ghi ten tang.
# Ban ve ex3: W0..W3: hai hanh lang song song ngan bang vach mot net (tuong, kinh hai net cach 12 mm, layer 0, lan can). G1: sanh va hanh lang ngan bang kinh mot net co o trong o dau trai. K5: o kinh mot net 5 m giua hai dau tuong.
#   D1: 12 cua ngan hanh lang, canh mo nam doc tuong. G2: hanh lang co hoc, cua ngan. Z1: cua ra dau hanh lang rong 1,2 m. HB: hanh lang ben, lan can, vung may nhan. X4: nga tu. R3: goi lai khi bo mot loi ra. T*: ten tang. P2: ten phong co chu THANG.
#   E1: tuong ngan dam vao giua cua ra. E2: cua ra canh bac tuong. E3: canh cua trong vach mot net ve bang net gay. E4: hanh lang dai, khe khuat hep giua hai bien. E5: cua ra mo vao khe giua hai buc tuong.
#   W4: nhu W0, layer TUONG cua xref ten co chu KE. BT: ve thang net roi rong hon cho mo ra hanh lang.
# Moi bien co mui ten, moi cho dung trong hanh lang deu kiem bang lop ExLoang o duoi: tu loang tren tuong, cua cua chinh mat bang thu, khong goi ham nao cua plugin.
try {
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"; $env:TKPCCC_TT_DIR = "$GOC\07_CAD\19_TINH_TOAN_PCCC"
Copy-Item "$GOC\03_DU_LIEU\bo_tri_chuong_exit.json" $T
$exO = @{}; $exTuong = @{}; $exCuaDs = @{}  # ten mat bang -> {x0, goc}; cac doan tuong {x1, y1, x2, y2}; cac cua {x, y, ve x, ve y}
function ExDat($ten, $x0, $goc) { $script:exTen = $ten; $exO[$ten] = @($x0, ($goc * [Math]::PI / 180)); $exTuong[$ten] = New-Object Collections.ArrayList; $exCuaDs[$ten] = New-Object Collections.ArrayList }
function ExRa($ten, $x, $y) { $g = $exO[$ten]; , @([Math]::Round($g[0] + $x * [Math]::Cos($g[1]) - $y * [Math]::Sin($g[1]), 3), [Math]::Round($x * [Math]::Sin($g[1]) + $y * [Math]::Cos($g[1]), 3)) }
function ExVao($ten, $x, $y) { $g = $exO[$ten]; $x -= $g[0]; , @(($x * [Math]::Cos($g[1]) + $y * [Math]::Sin($g[1])), (-$x * [Math]::Sin($g[1]) + $y * [Math]::Cos($g[1]))) }
function ExP($x, $y) { $q = ExRa $exTen $x $y; "[$($q[0]),$($q[1])]" }
function ExDs($ds) { '[' + (($ds | ForEach-Object { ExP $_[0] $_[1] }) -join ',') + ']' }
function ExTuong($ds, [switch]$kin) {
  for ($i = 1; $i -lt $ds.Count + [int][bool]$kin; $i++) { $b = $ds[$i % $ds.Count]; [void]$exTuong[$exTen].Add(@($ds[$i - 1][0], $ds[$i - 1][1], $b[0], $b[1])) }
  "{`"op`":`"tuong`",`"d`":200,`"p`":$(ExDs $ds)$(if ($kin) { ',"kin":true' })}"
}
function ExCua($x, $y, $vx, $vy) { [void]$exCuaDs[$exTen].Add(@($x, $y, $vx, $vy)); "{`"op`":`"cua`",`"p`":$(ExP $x $y),`"w`":1000,`"ve`":$(ExP $vx $vy),`"mo`":`"trai`"}" }
function ExChu($x, $y, $chu) { "{`"op`":`"chu`",`"l`":`"TEN PHONG`",`"t`":`"$chu`",`"p`":$(ExP $x $y),`"cao`":250,`"can`":`"giua`"}" }
function ExVung($ds) { "{`"op`":`"net`",`"l`":`"PCCC_VUNG`",`"kin`":true,`"p`":$(ExDs $ds)}" }
function ExHcn($x0, $y0, $x1, $y1) { , @(@($x0, $y0), @($x1, $y0), @($x1, $y1), @($x0, $y1)) }
function ExOp($ten, $h, $them) { "{`"op`":`"den_exit`",`"hop`":[$($exO[$ten][0] + $h[0]),$($h[1]),$($exO[$ten][0] + $h[2]),$($h[3])]$them}" }
function ExLoiRa($ten, $ds) { $script:exTen = $ten; ",`"loi_ra`":$(ExDs $ds)" }
function ExGhi($ten, $op) { "{`"ops`":[$($op -join ',')]}" | Set-Content -Encoding ascii "$T\$ten.json" }

function ExNhaL($ten, $x0, $goc) {
  ExDat $ten $x0 $goc
  ExTuong @(@(0, 0), @(2000, 0), @(2000, 18000), @(20000, 18000), @(20000, 20000), @(0, 20000)) -kin; ExCua 0 14000 -2000 14000; ExChu 10000 19000 'HANH LANG'
  ExVung @(@(100, 100), @(1900, 100), @(1900, 18100), @(19900, 18100), @(19900, 19900), @(100, 19900))
}
$exNen = @(ExNhaL 'L' 0 0) + @(ExNhaL 'X' 100000 30) + @(
  (ExDat 'S' 200000 0); (ExTuong @(@(18000, 0), @(0, 0), @(0, 2000), @(18000, 2000), @(18000, 5000), @(22000, 5000), @(22000, -1000), @(18000, -1000)) -kin)
  (ExCua 20000 5000 20000 7000); (ExChu 8000 1000 'HANH LANG'); (ExChu 20000 1500 'SANH THANG'); (ExVung (ExHcn 100 100 17900 1900)); (ExVung (ExHcn 18100 -900 21900 4900))
  (ExDat 'T' 300000 0); (ExTuong @(@(0, 0), @(0, 2000), @(9000, 2000), @(9000, 14000), @(11000, 14000), @(11000, 2000), @(20000, 2000), @(20000, 0)) -kin); (ExCua 10000 14000 10000 16000); (ExChu 5000 1000 'HANH LANG')
  (ExVung @(@(100, 100), @(19900, 100), @(19900, 1900), @(10900, 1900), @(10900, 13900), @(9100, 13900), @(9100, 1900), @(100, 1900)))
  (ExDat 'H' 400000 0); (ExTuong @(@(0, 0), @(24000, 0), @(24000, 2000), @(13000, 2000), @(13000, 4000), @(11000, 4000), @(11000, 2000), @(0, 2000)) -kin); (ExCua 12000 4000 12000 6000); (ExChu 5000 1000 'HANH LANG')
  (ExVung @(@(100, 100), @(23900, 100), @(23900, 1900), @(12900, 1900), @(12900, 3900), @(11100, 3900), @(11100, 1900), @(100, 1900)))
  (ExDat 'U' 500000 0); (ExTuong @(@(0, 0), @(20000, 0), @(20000, 30000), @(0, 30000)) -kin); (ExTuong @(@(2000, 0), @(2000, 28000), @(18000, 28000), @(18000, 0))); (ExCua 19000 0 19000 -2000); (ExCua 2000 13000 4000 13000); (ExCua 18000 13000 16000 13000)
  (ExChu 10000 29000 'HANH LANG'); (ExChu 10000 15000 'HOI TRUONG'); (ExVung @(@(100, 100), @(1900, 100), @(1900, 28100), @(18100, 28100), @(18100, 100), @(19900, 100), @(19900, 29900), @(100, 29900))); (ExVung (ExHcn 2100 100 17900 27900))
  (ExDat 'Q' 600000 0); (ExTuong @(@(0, 0), @(14000, 0), @(14000, 20000), @(0, 20000)) -kin); (ExTuong @(@(2000, 0), @(2000, 20000))); (ExTuong @(@(12000, 0), @(12000, 20000))); (ExCua 13000 0 13000 -2000); (ExCua 2000 10000 4000 10000); (ExCua 12000 10000 10000 10000)
  (ExChu 1000 15000 'HANH LANG 1'); (ExChu 13000 15000 'HANH LANG 2'); (ExChu 7000 15000 'HOI TRUONG'); (ExVung (ExHcn 100 100 1900 19900)); (ExVung (ExHcn 2100 100 11900 19900)); (ExVung (ExHcn 12100 100 13900 19900))
  (ExDat 'K' 700000 0); (ExTuong (ExHcn 0 0 40000 2000) -kin); (ExTuong (ExHcn 0 5000 40000 7000) -kin); (ExCua 0 1000 -2000 1000); (ExCua 40000 1000 42000 1000); (ExCua 0 6000 -2000 6000); (ExCua 40000 6000 42000 6000)
  (ExChu 20000 1000 'HANH LANG 1'); (ExChu 20000 6000 'HANH LANG 2'); (ExVung (ExHcn 100 100 39900 1900)); (ExVung (ExHcn 100 5100 39900 6900))
  (ExDat 'M' 800000 0); (ExTuong @(@(0, 800), @(0, 0), @(5000, 0), @(5000, 10000), @(0, 10000), @(0, 9200))); (ExChu 2500 5000 'SHOWROOM'); (ExVung (ExHcn 100 100 4900 9900))
  (ExDat 'B' 900000 0); (ExTuong (ExHcn 0 0 20000 2000) -kin); (ExCua 0 1000 -2000 1000); (ExChu 10000 1000 'HANH LANG'); (ExVung (ExHcn 100 100 19900 1900)); (ExChu 10000 -2500 'MAT BANG TANG 1')
  (ExTuong (ExHcn 40000 0 60000 2000) -kin); (ExCua 60000 1000 62000 1000); (ExChu 50000 1000 'HANH LANG'); (ExVung (ExHcn 40100 100 59900 1900)); (ExChu 50000 -2500 'MAT BANG TANG 2')
  (ExDat 'P' 1000000 0); (ExTuong (ExHcn 0 0 20000 2000) -kin); (ExCua 0 1000 -2000 1000); (ExChu 10000 1000 'HANH LANG'); (ExVung (ExHcn 100 100 19900 1900))
  (ExTuong @(@(5000, 2000), @(5000, 11000), @(7900, 11000), @(7900, 2000))); (ExCua 6450 2000 6450 4000); (ExVung (ExHcn 5100 2100 7800 10900))
  (ExTuong @(@(10000, 2000), @(10000, 8000), @(16000, 8000), @(16000, 2000))); (ExCua 13000 2000 13000 4000); (ExVung (ExHcn 10100 2100 15900 7900)); (ExChu 13000 5000 'Ph\u00dfng h\u00b8t 1'))
ExGhi 'ex_nen' $exNen
$exHop = @{ L = @(-1500, -1500, 21500, 21500); X = @(-11500, -1500, 19000, 29000); S = @(-1500, -2500, 23500, 6500); T = @(-1500, -1500, 21500, 15500); H = @(-1500, -1500, 25500, 5500); U = @(-1500, -1500, 21500, 31500); Q = @(-1500, -1500, 15500, 21500)
  K = @(-1500, -1500, 41500, 8500); M = @(-1500, -1500, 6500, 11500); B = @(-1500, -4000, 61500, 3500); P = @(-1500, -1500, 21500, 12500) }
$exCua = @{ L = @(, @(0, 14000)); X = @(, @(0, 14000)); S = @(, @(20000, 5000)); T = @(, @(10000, 14000)); H = @(, @(12000, 4000)); U = @(, @(19000, 0)); Q = @(, @(13000, 0)); K = @(@(0, 1000), @(40000, 1000), @(0, 6000), @(40000, 6000)); M = @(, @(0, 2600)); P = @(, @(0, 1000)) }
$exThu = 'L', 'X', 'S', 'T', 'H', 'U', 'Q', 'K', 'M'
$exPhong = ',"la_phong":[[1006000,7000]]'
ExGhi 'ex_b1' @((ExOp 'B' $exHop.B), (ExOp 'P' $exHop.P), (ExOp 'P' $exHop.P $exPhong), (ExOp 'P' $exHop.P ',"la_phong":[[1010000,1000]]'), (ExOp 'P' $exHop.P ',"la_phong":[[1018000,9000]]'))
$exVe = @($exThu | ForEach-Object { ExOp $_ $exHop[$_] (ExLoiRa $_ $exCua[$_]) }) + @(ExOp 'P' $exHop.P "$(ExLoiRa 'P' $exCua.P)$exPhong")
ExGhi 'ex_ve' $exVe; ExGhi 'ex_lai' $exVe
ExGhi 'ex_anh' @($exThu | ForEach-Object { $h = $exHop[$_]; $x = $exO[$_][0]; "{`"op`":`"anh`",`"hop`":[$($x + $h[0]),$($h[1]),$($x + $h[2]),$($h[3])],`"rong`":1600}" })
# Ten block, diem chen, goc cua tung bien chi huong
function ExLisp($tep) { (@"
(defun exdoc (/ o s i e) (setq o (open "$($T -replace '\\', '/')/$tep" "w") s (ssget "X" '((0 . "INSERT") (2 . "DEN_EXIT_HUONG*"))) i 0)
 (if s (repeat (sslength s) (setq e (entget (ssname s i)) i (1+ i))
 (write-line (strcat (cdr (assoc 2 e)) " " (rtos (cadr (assoc 10 e)) 2 1) " " (rtos (caddr (assoc 10 e)) 2 1) " " (rtos (* 180 (/ (cdr (assoc 50 e)) pi)) 2 3)) o))) (close o) (princ))
"@) -replace '\r?\n', '' }
[void](ChayKb 'ex' (@(@('ex_nen', 'ex_b1', 'ex_ve', 'ex_lai', 'ex_anh') | ForEach-Object { 'PCCC_SPEC'; "$T\$_.json" }) + (ExLisp 'ex_khoi.txt') + '(exdoc)'))
# Ban ve rieng: block DEN_EXIT_HUONG thay bang hinh mot net lien rong bang bien, co chu.
$exKhoi = '(progn (entmake ''((0 . "BLOCK") (2 . "DEN_EXIT_HUONG") (70 . 0) (10 0.0 0.0 0.0))) (entmake ''((0 . "LWPOLYLINE") (100 . "AcDbEntity") (100 . "AcDbPolyline") (90 . 4) (70 . 1) (10 -200.0 -80.0) (10 200.0 0.0) (10 -200.0 80.0) (10 -150.0 0.0))) (entmake ''((0 . "TEXT") (10 -60.0 -20.0 0.0) (40 . 40.0) (1 . "EXIT"))) (entmake ''((0 . "ENDBLK"))) (princ))'
ExGhi 'exb_ve' @((ExOp 'K' $exHop.K (ExLoiRa 'K' $exCua.K)), '{"op":"dem"}')
[void](ChayKb 'exb' @('PCCC_LIB', 'Nap', $exKhoi, 'PCCC_SPEC', "$T\ex_nen.json", 'PCCC_SPEC', "$T\exb_ve.json"))

function ExNhaLoi($ten, $x0, $bx, $by, [switch]$mayNhan) { # bx x by loi 18 x 14 m, moi loi 6 phong, hanh lang 2 m vong quanh tung loi, hai loi ra o hai tuong dau hoi
  ExDat $ten $x0 0; $lx = $bx * 20000 + 2000; $ly = $by * 16000 + 2000
  ExTuong (ExHcn 0 0 $lx $ly) -kin; if (-not $mayNhan) { ExVung (ExHcn 100 100 ($lx - 100) ($ly - 100)) }
  foreach ($i in 0..($bx - 1)) { foreach ($j in 0..($by - 1)) {
    $a = 2000 + 20000 * $i; $b = 2000 + 16000 * $j; ExTuong (ExHcn $a $b ($a + 18000) ($b + 14000)) -kin; ExTuong @(@($a, ($b + 7000)), @(($a + 18000), ($b + 7000)))
    foreach ($k in 1, 2) { ExTuong @(@(($a + 6000 * $k), $b), @(($a + 6000 * $k), ($b + 14000))) }
    foreach ($k in 0..2) { foreach ($tr in 0, 1) {
      $x = $a + 6000 * $k; $y = $b + 7000 * $tr; ExChu ($x + 3000) ($y + 3500) "P.$($i + 1)$($j + 1)$($k * 2 + $tr + 1)"; if (-not $mayNhan) { ExVung (ExHcn ($x + 100) ($y + 100) ($x + 5900) ($y + 6900)) }
      if ($tr) { ExCua ($x + 1500) ($b + 14000) ($x + 1500) ($b + 12000) } else { ExCua ($x + 1500) $b ($x + 1500) ($b + 2000) }
    } }
  } }
  ExChu ($lx / 2) 1000 'HANH LANG'; ExCua 0 9000 -2000 9000; ExCua $lx ($ly - 9000) ($lx + 2000) ($ly - 9000)
  $exHop[$ten] = @(-2500, -2500, ($lx + 2500), ($ly + 2500)); $exCua[$ten] = @(@(0, 9000), @($lx, ($ly - 9000)))
}
$exHop += @{ V = @(-1500, -1500, 26500, 11500); Q2 = @(-1500, -3500, 15500, 43500); H2 = @(-1500, -1500, 41500, 6500); M2 = @(-1500, -1500, 9500, 15500) }
$exCua += @{ V = @(, @(21100, 4900)); Q2 = @(@(13000, 0), @(1000, 40000)); H2 = @(, @(12000, 3000)); M2 = @(, @(0, 3000)) }
$exNen2 = @(ExNhaLoi 'R1' 0 1 1 -mayNhan) + @(ExNhaLoi 'R2' 100000 2 1 -mayNhan) + @(ExNhaLoi 'R4' 200000 2 2 -mayNhan) + @(ExNhaLoi 'N' 300000 2 2) + @(ExNhaLoi 'R12' 1200000 4 3 -mayNhan) + @(
  (ExDat 'V' 400000 0); (ExTuong @(@(-100, -100), @(19300, -100), @(19300, 1900), @(21100, 1900), @(21100, 7900), @(24600, 7900), @(24600, 9900), @(-100, 9900)) -kin); (ExTuong @(@(2000, 1900), @(17900, 1900), @(17900, 7900), @(2000, 7900)) -kin); (ExTuong @(@(19300, 7900), @(21100, 7900)))
  (ExVung (ExHcn 0 0 19200 1800)); (ExVung (ExHcn 0 8000 24500 9800)); (ExVung (ExHcn 0 1800 1900 8000)); (ExVung @(@(19200, 2000), @(21000, 2000), @(21000, 7800), @(19200, 7800), @(19200, 8000), @(18000, 8000), @(18000, 1800), @(19200, 1800))); (ExCua 21100 4900 23100 4900); (ExChu 10000 900 'HANH LANG')
  (ExDat 'Q2' 500000 0); (ExTuong (ExHcn 0 0 14000 40000) -kin); (ExTuong @(@(2000, 0), @(2000, 40000))); (ExTuong @(@(12000, 0), @(12000, 40000))); (ExCua 13000 0 13000 -2000); (ExCua 1000 40000 1000 42000); (ExCua 2000 5000 4000 5000); (ExCua 12000 5000 10000 5000)
  (ExChu 1000 20000 'HANH LANG 1'); (ExChu 13000 20000 'HANH LANG 2'); (ExChu 7000 20000 'HOI TRUONG'); (ExVung (ExHcn 100 100 1900 39900)); (ExVung (ExHcn 2100 100 11900 39900)); (ExVung (ExHcn 12100 100 13900 39900))
  (ExDat 'H2' 600000 0); (ExTuong @(@(0, 0), @(40000, 0), @(40000, 2000), @(12900, 2000), @(12900, 3000), @(11100, 3000), @(11100, 2000), @(0, 2000)) -kin); (ExCua 12000 3000 12000 5000); (ExChu 5000 1000 'HANH LANG')
  (ExVung @(@(100, 100), @(39900, 100), @(39900, 1900), @(12800, 1900), @(12800, 2900), @(11200, 2900), @(11200, 1900), @(100, 1900)))
  (ExDat 'M2' 700000 0); (ExTuong @(@(0, 1600), @(0, 0), @(8000, 0), @(8000, 14000), @(0, 14000), @(0, 10000))); (ExChu 4000 7000 'SHOWROOM'); (ExVung (ExHcn 100 100 7900 13900)))
$exTang = @('', 'MAT BANG TANG DIEN HINH', 'MAT BANG LUNG', 'MAT BANG SAN THUONG', 'TANG 3', 'MAT BANG TANG 1', 'MAT BANG TANG TRET')
$exB2 = @(foreach ($i in 0..6) {
  $k = "C$i"; $exNen2 += @((ExDat $k (800000 + 50000 * $i) 0); (ExTuong (ExHcn 0 0 12000 8000) -kin); (ExTuong @(@(6000, 0), @(6000, 8000))); (ExCua 6000 4000 4000 4000); (ExCua 3000 0 3000 -2000); (ExChu 3000 5000 'PHONG NGU'); (ExChu 9000 5000 'SANH'); (ExVung (ExHcn 100 100 5900 7900)); (ExVung (ExHcn 6100 100 11900 7900)))
  if ($exTang[$i]) { $exNen2 += ExChu 6000 -5000 $exTang[$i] }
  ExOp $k @(-1500, -6500, 13500, 9500) })
ExGhi 'ex2_nen' $exNen2; ExGhi 'ex2_b1' $exB2
ExGhi 'ex2_vung' @('R1', 'R2', 'R4', 'R12' | ForEach-Object { ExOp $_ $exHop[$_] ',"ma":"BC_KHOI","chi_vung":true' } | ForEach-Object { $_ -replace '"den_exit"', '"rai_phong"' })
$exThu2 = 'R1', 'R2', 'R4', 'V', 'Q2', 'H2', 'M2'
ExGhi 'ex2_ve' @($exThu2 | ForEach-Object { ExOp $_ $exHop[$_] "$(ExLoiRa $_ $exCua[$_])$(if ($_ -eq 'M2') { ',"so_do":true' })" }); foreach ($k in 'N', 'R12') { ExGhi "ex2_$k" @(, (ExOp $k $exHop[$k] (ExLoiRa $k $exCua[$k]))) }
ExGhi 'ex2_anh' @($exThu2 + 'N', 'R12' | ForEach-Object { $h = $exHop[$_]; $x = $exO[$_][0]; "{`"op`":`"anh`",`"hop`":[$($x + $h[0]),$($h[1]),$($x + $h[2]),$($h[3])],`"rong`":1600}" })
[void](ChayKb 'ex2' (@(@('ex2_nen', 'ex2_vung', 'ex2_b1', 'ex2_ve', 'ex2_N', 'ex2_R12', 'ex2_anh') | ForEach-Object { 'PCCC_SPEC'; "$T\$_.json" }) + (ExLisp 'ex2_khoi.txt') + '(exdoc)'))

function ExVach($ds) { for ($i = 1; $i -lt $ds.Count; $i++) { [void]$exTuong[$exTen].Add(@($ds[$i - 1][0], $ds[$i - 1][1], $ds[$i][0], $ds[$i][1])) } } # chi cho phep kiem doc lap, khong ve
function ExNet($l, $ds) { "{`"op`":`"net`",`"l`":`"$l`",`"p`":$(ExDs $ds)}" }
$exNen3 = @()
foreach ($i in 0..4) {
  $k = "W$i"; $exNen3 += @((ExDat $k $(if ($i -eq 4) { 2760000 } else { 120000 * $i }) 0); (ExTuong @(@(0, -10000), @(2000, -10000), @(2000, 0), @(24000, 0), @(24000, 4000), @(6000, 4000), @(6000, 2000), @(0, 2000)) -kin); (ExVach @(@(6000, 2000), @(24000, 2000)))
    (ExVung @(@(100, -9900), @(1900, -9900), @(1900, 100), @(23900, 100), @(23900, 2000), @(6100, 2000), @(6000, 1900), @(100, 1900))); (ExVung (ExHcn 6100 2000 23900 3900)); (ExCua 0 -8000 -2000 -8000); (ExCua 24000 3000 26000 3000); (ExChu 12000 1000 'HANH LANG'); (ExChu 12000 3000 'SANH'))
  $exNen3 += switch ($i) { 0 { ExNet 'TUONG' @(@(6100, 2000), @(23900, 2000)) } 1 { ExNet 'KINH' @(@(6100, 1994), @(23900, 1994)); ExNet 'KINH' @(@(6100, 2006), @(23900, 2006)) } 2 { ExNet '0' @(@(6100, 2000), @(23900, 2000)) } 3 { ExNet 'LAN CAN' @(@(6100, 2000), @(23900, 2000)) } 4 { ExNet 'KT-THIET KE$0$TUONG' @(@(6100, 2000), @(23900, 2000)) } }
  $exHop[$k] = @(-2500, -12500, 26500, 6500); $exCua[$k] = @(@(0, -8000), @(24000, 3000))
}
$exHop += @{ G1 = @(-2500, -2500, 22500, 10500); K5 = @(-2500, -2500, 22500, 10500); D1 = @(-2500, -2500, 26500, 4500); Z1 = @(-2500, -2500, 14500, 3700); HB = @(-6500, -5000, 62500, 9500); X4 = @(-2500, -2500, 42500, 26500); R3 = @(-2500, -2500, 32500, 14500); G2 = @(-15700, -3550, 3875, 15075); P2 = @(-2500, -2500, 32500, 10500) }
$exCua += @{ G1 = @(, @(20000, 5000)); K5 = @(, @(20000, 5000)); D1 = @(@(0, 875), @(24000, 875)); G2 = @(@(-11250, -1050), @(-13200, 7808)); HB = @(@(0, -1200), @(56000, -1200)); X4 = @(@(0, 10000), @(40000, 10000)); R3 = @(@(0, 1500), @(30000, 1500)) }
$exVachD1 = @(0..11 | ForEach-Object { 3000 + 1500 * $_ + 600 * ($_ % 2) })
$exNen3 += @(
  (ExDat 'G1' 480000 0); (ExTuong (ExHcn 0 0 20000 8000) -kin); (ExVach @(@(0, 2000), @(1500, 2000))); (ExVach @(@(2500, 2000), @(20000, 2000))); (ExNet 'KINH' @(@(100, 2000), @(1500, 2000))); (ExNet 'KINH' @(@(2500, 2000), @(19900, 2000)))
  (ExVung (ExHcn 100 100 19900 2000)); (ExVung (ExHcn 100 2000 19900 7900)); (ExCua 20000 5000 22000 5000); (ExChu 10000 1000 'HANH LANG'); (ExChu 10000 5000 'SANH')
  (ExDat 'K5' 600000 0); (ExTuong (ExHcn 0 0 20000 8000) -kin); (ExTuong @(@(0, 2000), @(12000, 2000))); (ExTuong @(@(17000, 2000), @(20000, 2000))); (ExVach @(@(12000, 2000), @(17000, 2000))); (ExNet 'KINH' @(@(12000, 2000), @(17000, 2000))); (ExCua 2000 2000 2000 4000)
  (ExVung (ExHcn 100 100 19900 1900)); (ExVung (ExHcn 100 2100 19900 7900)); (ExCua 20000 5000 22000 5000); (ExChu 10000 1000 'HANH LANG'); (ExChu 10000 5000 'SANH')
  (ExDat 'D1' 720000 0); (ExTuong (ExHcn 0 0 24000 1750) -kin); (ExVung (ExHcn 100 100 23900 1650)); (ExCua 0 875 -2000 875); (ExCua 24000 875 26000 875); (ExChu 2200 875 'HANH LANG')
  (0..11 | ForEach-Object { $x = $exVachD1[$_]; $v = if ($_ % 2) { -2000 } else { 2000 }; ExTuong @(@($x, 0), @($x, 1750)); ExCua $x 875 ($x + $v) 875 })
  (ExDat 'Z1' 840000 0); (ExTuong (ExHcn -100 -100 12100 1300) -kin); (ExVung (ExHcn 0 0 12000 1200)); (ExCua 12100 600 14000 600); (ExChu 5000 600 'HANH LANG')
  (ExDat 'HB' 960000 0); (ExTuong (ExHcn 0 0 56000 7000) -kin); (1..6 | ForEach-Object { ExTuong @(@((8000 * $_), 0), @((8000 * $_), 7000)) }); (0..6 | ForEach-Object { ExCua (8000 * $_ + 1500) 0 (8000 * $_ + 1500) 2000; ExChu (8000 * $_ + 4000) 4500 "PHONG HOC $($_ + 1)" })
  (-4000, 56000 | ForEach-Object { $x = $_; ExTuong (ExHcn $x -2400 ($x + 4000) 7000) -kin; ExChu ($x + 2000) 2000 'THANG BO'; 0..9 | ForEach-Object { ExNet 'THANG' @(@(($x + 300), (3000 + 300 * $_)), @(($x + 3700), (3000 + 300 * $_))) } })
  (ExCua 0 -1200 -2000 -1200); (ExCua 56000 -1200 58000 -1200); (ExVach @(@(0, -2350), @(56000, -2350))); (ExNet 'LAN CAN' @(@(100, -2400), @(55900, -2400))); (ExNet 'LAN CAN' @(@(100, -2300), @(55900, -2300))); (ExChu 14000 -1200 'HANH LANG')
  (ExDat 'X4' 1080000 0); (ExTuong @(@(0, 9000), @(11000, 9000), @(11000, 0), @(13000, 0), @(13000, 9000), @(40000, 9000), @(40000, 11000), @(13000, 11000), @(13000, 24000), @(11000, 24000), @(11000, 11000), @(0, 11000)) -kin); (ExCua 0 10000 -2000 10000); (ExCua 40000 10000 42000 10000); (ExChu 25000 10000 'HANH LANG')
  (ExVung @(@(100, 9100), @(11100, 9100), @(11100, 100), @(12900, 100), @(12900, 9100), @(39900, 9100), @(39900, 10900), @(12900, 10900), @(12900, 23900), @(11100, 23900), @(11100, 10900), @(100, 10900)))
  (ExDat 'R3' 1200000 0); (ExTuong @(@(0, 0), @(2000, 0), @(2000, 10000), @(28000, 10000), @(28000, 0), @(30000, 0), @(30000, 12000), @(0, 12000)) -kin); (ExCua 0 1500 -2000 1500); (ExCua 30000 1500 32000 1500); (ExChu 15000 11000 'HANH LANG')
  (ExVung @(@(100, 100), @(1900, 100), @(1900, 10100), @(28100, 10100), @(28100, 100), @(29900, 100), @(29900, 11900), @(100, 11900)))
  (ExDat 'G2' 2040000 0); (ExTuong @(@(1375, -1050), @(-1375, -1050), @(-1375, 9725), @(-10300, 9725), @(-10300, 8000), @(-9300, 8000), @(-9300, 5450), @(-10300, 5450), @(-10300, -1050), @(-12200, -1050), @(-12200, 6500), @(-13200, 6500), @(-13200, 8750), @(-12200, 8750), @(-12200, 11575), @(-9450, 11575), @(-9450, 12575), @(-8050, 12575), @(-8050, 11575), @(1375, 11575)) -kin)
  (ExVung @(@(1275, 9825), @(-12100, 9825), @(-12100, 11475), @(-9350, 11475), @(-9350, 12475), @(-8150, 12475), @(-8150, 11475), @(1275, 11475))); (ExVung (ExHcn -1275 -950 1275 9725)); (ExVung @(@(-9400, 5550), @(-10400, 5550), @(-10400, -950), @(-12100, -950), @(-12100, 6600), @(-13100, 6600), @(-13100, 8650), @(-12100, 8650), @(-12100, 9725), @(-10400, 9725), @(-10400, 7900), @(-9400, 7900)))
  (ExCua -11250 -1050 -11250 -3050); (ExCua -13200 7808 -15200 7808); (ExTuong @(@(-10300, 4387.5), @(-12200, 4387.5))); (ExCua -11250 4387.5 -11250 6387.5); (ExChu -5412 10650 'HANH LANG'); (ExChu 0 4387 'HANH LANG'); (ExChu -11250 3000 'HANH LANG')
  (ExDat 'P2' 1320000 0); (ExTuong (ExHcn 0 0 30000 8000) -kin); (ExTuong @(@(0, 2000), @(30000, 2000))); (ExVung (ExHcn 100 100 29900 1900)); (ExChu 15000 1000 'HANH LANG'); (ExChu 15000 -2000 'MAT BANG TANG 3'))
$exPhongThang = 'KHO GAM CAU THANG', 'WC DUOI THANG BO', 'THANG BO TRANG TRI', 'CAU THANG', 'THANG BO N1'
foreach ($i in 0..4) { $x = 6000 * $i; if ($i) { $exNen3 += ExTuong @(@($x, 2000), @($x, 8000)) }; $exNen3 += @((ExVung (ExHcn ($x + 100) 2100 ($x + 5900) 7900)); (ExCua ($x + 3000) 2000 ($x + 3000) 4000); (ExChu ($x + 3000) 6000 $exPhongThang[$i])) }
$exHop += @{ E1 = @(0, -3400, 16250, 10350); E2 = @(0, -3375, 13725, 26300); E3 = @(-2500, -2500, 22500, 10500); E4 = @(-2500, -3125, 32050, 18900); E5 = @(-3500, -3600, 14500, 10300); BT = @(-2500, -12500, 23000, 7500) }
$exCua += @{ E1 = @(@(11950, 3609), @(2500, 0)); E2 = @(@(5993, 16050), @(11225, 3514)); E3 = @(, @(20000, 5000)); E4 = @(@(11350, 9642), @(3219, -625), @(25398, 16400)); E5 = @(, @(1450, 2027)); BT = @(, @(0, 1200)) }
$exNen3 += @(
  (ExDat 'E1' 2160000 0); (ExTuong @(@(13750, -900), @(2500, -900), @(2500, 900), @(11950, 900), @(11950, 6350), @(2500, 6350), @(2500, 7850), @(13750, 7850)) -kin); (ExVung (ExHcn 2600 -800 13650 800)); (ExVung (ExHcn 2600 6450 13650 7750)); (ExVung (ExHcn 12050 800 13650 6450))
  (ExCua 11950 3609 9950 3609); (ExCua 2500 0 500 0); (ExTuong @(@(13750, 3625), @(11950, 3625))); ((ExCua 12850 3625 12850 5625) -replace '"w":1000', '"w":900'); (ExChu 8125 0 'HANH LANG'); (ExChu 8125 7100 'HANH LANG'); (ExChu 12850 2500 'HANH LANG')
  (ExDat 'E2' 2280000 0); (ExTuong @(@(10425, -875), @(10425, 1400), @(11025, 1400), @(11025, 2150), @(11225, 2150), @(11225, 4550), @(10425, 4550), @(10425, 5750), @(11225, 5750), @(11225, 7600), @(10425, 7600), @(10425, 11050), @(8225, 11050), @(8225, 875), @(4150, 875), @(4150, 14550), @(10425, 14550), @(10425, 23800), @(8225, 23800), @(8225, 16050), @(4150, 16050), @(4150, 23800), @(2500, 23800), @(2500, -875)) -kin)
  (ExVung @(@(10325, -775), @(10325, 1500), @(10925, 1500), @(10925, 2250), @(11125, 2250), @(11125, 4450), @(10325, 4450), @(10325, 5850), @(11125, 5850), @(11125, 7500), @(10325, 7500), @(10325, 10950), @(8325, 10950), @(8325, -775)))
  (ExVung (ExHcn 8325 14650 10325 23700)); (ExVung (ExHcn 2600 -775 4050 23700)); (ExVung (ExHcn 4050 -775 8325 775)); (ExVung (ExHcn 4050 14650 8325 15950)); (ExCua 5993 16050 5993 18050); ((ExCua 11225 3514 13225 3514) -replace '"w":1000', '"w":800')
  (ExTuong @(@(6188, -875), @(6188, 875))); ((ExCua 6188 0 4188 0) -replace '"w":1000', '"w":900'); (ExChu 9325 5088 'HANH LANG'); (ExChu 9325 19175 'HANH LANG'); (ExChu 3325 11462 'HANH LANG'); (ExChu 5200 0 'HANH LANG'); (ExChu 6188 15300 'HANH LANG')
  (ExDat 'E3' 2400000 0); (ExTuong (ExHcn 0 0 20000 8000) -kin); (ExVach @(@(0, 2000), @(20000, 2000))); [void]$exCuaDs.E3.Add(@(2000, 2000, 2000, 4000)); (ExNet 'KINH' @(@(100, 2000), @(1500, 2000))); (ExNet 'KINH' @(@(2500, 2000), @(19900, 2000)))
  (ExNet 'CUA' @(@(1500, 2000), @(1500, 2900))); (ExNet 'CUA' @(@(2500, 2000), @(2380, 2480), @(2130, 2770), @(1500, 2900))); (ExVung (ExHcn 100 100 19900 2000)); (ExVung (ExHcn 100 2000 19900 7900)); (ExCua 20000 5000 22000 5000); (ExChu 10000 1000 'HANH LANG'); (ExChu 10000 5000 'SANH')
  (ExDat 'E4' 2520000 0); (ExTuong @(@(29550, -625), @(28150, -625), @(28150, 14900), @(11350, 14900), @(11350, -625), @(0, -625), @(0, 625), @(10050, 625), @(10050, 16400), @(29550, 16400)) -kin)
  (ExVung (ExHcn 100 -525 11250 525)); (ExVung (ExHcn 10150 15000 29450 16300)); (ExVung (ExHcn 28250 -525 29450 15000)); (ExVung (ExHcn 10150 525 11250 15000)); (ExCua 11350 9642 13350 9642); (ExCua 3219 -625 3219 -2625); (ExCua 25398 16400 25398 18400)
  (ExChu 5650 0 'HANH LANG'); (ExChu 19800 15650 'HANH LANG'); (ExChu 28850 7238 'HANH LANG'); (ExChu 10700 7762 'HANH LANG')
  (ExDat 'E5' 2640000 0); (ExTuong @(@(-1025, -1100), @(12050, -1100), @(12050, 1100), @(3900, 1100), @(3900, 3100), @(1450, 3100), @(1450, 1100), @(1025, 1100), @(1025, 7850), @(-1025, 7850)) -kin); (ExVung @(@(-925, -1000), @(11950, -1000), @(11950, 1000), @(3800, 1000), @(3800, 3000), @(1550, 3000), @(1550, 1000), @(-925, 1000)))
  (ExVung (ExHcn -925 1000 925 7750)); ((ExCua 1450 2027 -550 2027) -replace '"w":1000', '"w":800'); (ExTuong @(@(-1025, 4475), @(1025, 4475))); ((ExCua 0 4475 0 6475) -replace '"w":1000', '"w":900'); (ExChu 7500 0 'HANH LANG'); (ExChu 0 2800 'HANH LANG'); (ExChu 0 6200 'HANH LANG')
  (ExDat 'BT' 2880000 0); (ExTuong @(@(18000, 2400), @(0, 2400), @(0, 0), @(18000, 0), @(18000, -10000), @(20000, -10000), @(20000, 2400))); (ExVung @(@(100, 100), @(18100, 100), @(18100, -9900), @(19900, -9900), @(19900, 2400), @(18100, 2400), @(18100, 2300), @(100, 2300)))
  (ExCua 0 1200 -2000 1200); (ExChu 8000 1200 'HANH LANG'); (0..9 | ForEach-Object { ExNet 'THANG' @(@(17150, (2400 + 270 * $_)), @(20850, (2400 + 270 * $_))) }))
# to cuoi khong ten, nam canh to TANG 1
$exTang3 = 'MAT BANG LUNG TANG 1', 'MAT BANG TANG 1 TANG 2', 'MAT BANG TANG 1/2', 'MAT BANG BAN CONG TANG 1', 'MAT BANG KY THUAT TANG 1', 'MAT BANG TANG 1 (TANG LUNG)', 'MAT BANG TANG 1', ''
$exB3 = @((ExOp 'P2' $exHop.P2), (ExOp 'Z1' $exHop.Z1)) + @(foreach ($i in 0..7) {
  $k = "T$i"; $exNen3 += @((ExDat $k (1440000 + 60000 * $i - $(if ($i -eq 7) { 44000 } else { 0 })) 0); (ExTuong (ExHcn 0 0 12000 2000) -kin); (ExVung (ExHcn 100 100 11900 1900)); (ExCua 12000 1000 14000 1000); (ExChu 6000 1000 'HANH LANG')); if ($exTang3[$i]) { $exNen3 += ExChu 6000 -3000 $exTang3[$i] }
  ExOp $k @(-1000, -4000, 14800, 3000) })
ExGhi 'ex3_nen' $exNen3; ExGhi 'ex3_b1' $exB3; ExGhi 'ex3_vung' @((ExOp 'HB' $exHop.HB ',"ma":"BC_KHOI","chi_vung":true') -replace '"den_exit"', '"rai_phong"')
$exThu3 = 'W0', 'W1', 'W2', 'W3', 'G1', 'K5', 'D1', 'HB', 'X4', 'R3', 'G2', 'E1', 'E2', 'E3', 'E4', 'E5', 'W4', 'BT'
$exVe3 = @($exThu3 | ForEach-Object { ExOp $_ $exHop[$_] (ExLoiRa $_ $exCua[$_]) }); ExGhi 'ex3_ve' $exVe3; ExGhi 'ex3_lai' $exVe3; ExGhi 'ex3_bo' @(ExOp 'R3' $exHop.R3 (ExLoiRa 'R3' @(, @(0, 1500))))
ExGhi 'ex3_nut' @((ExOp 'HB' $exHop.HB (ExLoiRa 'HB' @(, @(0, -1200)))) -replace '"den_exit"', '"chuong_nut_den"')
ExGhi 'ex3_anh' @($exThu3 | ForEach-Object { $h = $exHop[$_]; $x = $exO[$_][0]; "{`"op`":`"anh`",`"hop`":[$($x + $h[0]),$($h[1]),$($x + $h[2]),$($h[3])],`"rong`":1600}" })
[void](ChayKb 'ex3' (@(@('ex3_nen', 'ex3_vung', 'ex3_b1', 'ex3_ve') | ForEach-Object { 'PCCC_SPEC'; "$T\$_.json" }) + (ExLisp 'ex3_khoi.txt') + '(exdoc)' + @(@('ex3_lai', 'ex3_bo', 'ex3_anh', 'ex3_nut') | ForEach-Object { 'PCCC_SPEC'; "$T\$_.json" })))

# ---------- kiem ----------
Add-Type -TypeDefinition @'
using System; using System.Collections.Generic; using System.Globalization;
// mm. Di duoc moi cho khong cat tim tuong; cat tuong trong be rong mot cua thi cong 1e6, nen noi nao duoi 1e6 la di het trong hanh lang.
public class ExLoang {
  // Cach 450, khong nang len 700: hanh lang 2 m chi con mot hang diem sat giua, nhin bien tren tuong qua xien nen bao khuat oan (mat bang N)
  public double Buoc = 500, Cach = 450, ToiDa = 1e6, Goc = 0.05; // luoi cho dung, cach tim tuong it nhat, quang duong xa nhat con xet (1e6 = khong qua cua nao), sin goc nhin xien nhat
  const int O = 200; const double PHAT = 1e6; readonly double[] w, c; double x0, y0; int nx, ny; readonly double[] d;
  public ExLoang(double[] tuong, double[] cua, double[] ra) {
    w = tuong; c = cua; x0 = y0 = 1e18; double x1 = -1e18, y1 = -1e18;
    for (int i = 0; i < w.Length; i += 2) { x0 = Math.Min(x0, w[i]); x1 = Math.Max(x1, w[i]); y0 = Math.Min(y0, w[i + 1]); y1 = Math.Max(y1, w[i + 1]); }
    x0 += 37; y0 += 41; nx = (int)((x1 - x0) / O) + 1; ny = (int)((y1 - y0) / O) + 1; d = new double[nx * ny]; for (int i = 0; i < d.Length; i++) d[i] = 1e18;
    SortedSet<KeyValuePair<double, int>> q = new SortedSet<KeyValuePair<double, int>>(Comparer<KeyValuePair<double, int>>.Create((a, b) => a.Key != b.Key ? a.Key.CompareTo(b.Key) : a.Value.CompareTo(b.Value)));
    for (int k = 0; k < d.Length; k++) for (int r = 0; r < ra.Length; r += 2) { double m = Dai(X(k) - ra[r], Y(k) - ra[r + 1]); if (m < 400 && m < d[k] && Qua(ra[r], ra[r + 1], X(k), Y(k)) == 0) { d[k] = m; q.Add(new KeyValuePair<double, int>(m, k)); } }
    while (q.Count > 0) {
      KeyValuePair<double, int> t = q.Min; q.Remove(t); int k = t.Value, i = k % nx, j = k / nx;
      for (int a = Math.Max(0, i - 1); a <= Math.Min(nx - 1, i + 1); a++) for (int b = Math.Max(0, j - 1); b <= Math.Min(ny - 1, j + 1); b++) {
        int s = b * nx + a; double v = t.Key + Dai(a - i, b - j) * O; if (v >= d[s]) continue;
        v += Qua(X(k), Y(k), X(s), Y(s)); if (v >= d[s]) continue;
        if (d[s] < 1e18) q.Remove(new KeyValuePair<double, int>(d[s], s)); d[s] = v; q.Add(new KeyValuePair<double, int>(v, s));
      }
    }
  }
  double X(int k) { return x0 + (k % nx + 0.5) * O; } double Y(int k) { return y0 + (k / nx + 0.5) * O; }
  static double Dai(double x, double y) { return Math.Sqrt(x * x + y * y); }
  // 0 = khong cat tuong, PHAT = qua cua, 1e18 = tuong chan
  double Qua(double ax, double ay, double bx, double by) {
    double kq = 0;
    for (int i = 0; i < w.Length; i += 4) {
      double dx = bx - ax, dy = by - ay, ex = w[i + 2] - w[i], ey = w[i + 3] - w[i + 1], m = dx * ey - dy * ex; if (Math.Abs(m) < 1e-9) continue;
      double t = ((w[i] - ax) * ey - (w[i + 1] - ay) * ex) / m, u = ((w[i] - ax) * dy - (w[i + 1] - ay) * dx) / m; if (t < 0 || t > 1 || u < 0 || u > 1) continue;
      bool cua = false; for (int k = 0; k < c.Length; k += 2) if (Dai(ax + t * dx - c[k], ay + t * dy - c[k + 1]) < 450) cua = true;
      if (!cua) return 1e18; kq = PHAT;
    }
    return kq;
  }
  public double D(double x, double y) { int i = (int)Math.Floor((x - x0) / O), j = (int)Math.Floor((y - y0) / O); return i < 0 || j < 0 || i >= nx || j >= ny ? 1e18 : d[j * nx + i]; }
  // Cho (x, y) cach mat tuong sau lung bien EXIT (ex, ey) bao xa: tuong gan bien nhat, day 200
  double Truoc(double x, double y, double ex, double ey) {
    double gan = 1e18, kq = 0;
    for (int i = 0; i < w.Length; i += 4) { double dx = w[i + 2] - w[i], dy = w[i + 3] - w[i + 1], l = Dai(dx, dy), t = Math.Max(0, Math.Min(1, ((ex - w[i]) * dx + (ey - w[i + 1]) * dy) / (l * l))), d = Dai(w[i] + t * dx - ex, w[i + 1] + t * dy - ey); if (d < gan) { gan = d; kq = Math.Abs((x - w[i]) * dy - (y - w[i + 1]) * dx) / l - 100; } }
    return kq;
  }
  // Huong tu tuong sau lung bien ra hanh lang; null = bien khong dua vao tuong nao
  double[] Mat(double[] b, int i) { foreach (int s in new int[] { 1, -1 }) { double nx1 = -b[i + 5] * s, ny1 = b[i + 4] * s; if (Qua(b[i], b[i + 1], b[i] - nx1 * 450, b[i + 1] - ny1 * 450) > 0 && Qua(b[i], b[i + 1], b[i] + nx1 * 500, b[i + 1] + ny1 * 500) == 0) return new double[] { nx1, ny1 }; } return null; }
  // Mui ten: di 1 m, 2 m tu chan bien ma khong gan loi ra hon. Bien hai huong: di 5 m ve phia nao cung phai gan hon, vi hai phia lech nhau khong qua 3 m
  public string Sai(double[] b) {
    string kq = "";
    for (int i = 0; i < b.Length; i += 6) {
      double[] n = Mat(b, i); bool hai = b[i + 2] == 0 && b[i + 3] == 0, dung = n != null;
      foreach (double m in hai ? new double[] { 5000, -5000 } : new double[] { 1000, 2000 }) {
        if (!dung) break; double x = b[i] + n[0] * 400, y = b[i + 1] + n[1] * 400, u = x + b[i + 4] * m * (hai ? 1 : Chieu(b, i)), v = y + b[i + 5] * m * (hai ? 1 : Chieu(b, i)); dung = Qua(x, y, u, v) < 1e18 && D(u, v) < D(x, y) - 400;
      }
      if (!dung) kq += " [" + Math.Round(b[i]) + "," + Math.Round(b[i + 1]) + "]";
    }
    return kq;
  }
  static int Chieu(double[] b, int i) { return b[i + 2] * b[i + 4] + b[i + 3] * b[i + 5] > 0 ? 1 : -1; }
  // Cho dung trong hanh lang (cach tim tuong tu Cach mm) khong thay bien nao chi dung duong trong 25 m, cung khong co canh bao trong 6 m. b: bien chi huong, e: EXIT tren cua, n: cho canh bao neu
  public string Khuat(double[] b, double[] e, double[] n) {
    List<double[]> thay = new List<double[]>(), mat = new List<double[]>(); string kq = ""; int so = 0;
    for (double x = x0; x < x0 + nx * O; x += Buoc) for (double y = y0; y < y0 + ny * O; y += Buoc) {
      if (D(x, y) >= ToiDa) continue; bool sat = false;
      for (int i = 0; i < w.Length; i += 4) { double ex = w[i + 2] - w[i], ey = w[i + 3] - w[i + 1], t = Math.Max(0, Math.Min(1, ((x - w[i]) * ex + (y - w[i + 1]) * ey) / (ex * ex + ey * ey))); if (Dai(w[i] + t * ex - x, w[i + 1] + t * ey - y) < Cach) { sat = true; break; } }
      if (sat) continue; so++; bool co = false;
      for (int i = 0; i < e.Length && !co; i += 2) { double l = Dai(e[i] - x, e[i + 1] - y); co = l <= 25000 && Qua(x, y, e[i], e[i + 1]) == 0 && (l < 300 || Truoc(x, y, e[i], e[i + 1]) / l >= Goc); }
      for (int i = 0; i < b.Length && !co; i += 6) {
        double l = Dai(b[i] - x, b[i + 1] - y); double[] m = Mat(b, i) ?? new double[] { 0, 0 }; if (l > 25500 || ((x - b[i]) * m[0] + (y - b[i + 1]) * m[1]) / l < Goc || Qua(x, y, b[i] + m[0] * 50, b[i + 1] + m[1] * 50) != 0) continue;
        co = true; // mui ten tro nguoc ve phia nguoi dung thi tu cho dung di ve phia do phai gan loi ra hon
        foreach (int s in new int[] { 1, -1 }) { double ux = b[i + 4] * s, uy = b[i + 5] * s; if (ux * b[i + 2] + uy * b[i + 3] < 0 || l < 1200 || ((b[i] - x) * ux + (b[i + 1] - y) * uy) / l > -0.5) continue; co &= Qua(x, y, x + ux * 1000, y + uy * 1000) == 0 && D(x + ux * 1000, y + uy * 1000) < D(x, y) - 200; }
      }
      (co ? thay : mat).Add(new double[] { x, y });
    }
    foreach (double[] p in mat) {
      bool bo = thay.Exists(q => Dai(q[0] - p[0], q[1] - p[1]) <= 1600 && Qua(p[0], p[1], q[0], q[1]) == 0); for (int i = 0; i < n.Length; i += 2) bo |= Dai(n[i] - p[0], n[i + 1] - p[1]) <= 6000;
      if (!bo) kq += " [" + Math.Round(p[0]) + "," + Math.Round(p[1]) + "]";
    }
    return so == 0 ? "khong co diem mau nao" : kq;
  }
}
'@
$exKq = DocKq 'ex_ve'; $exB1 = DocKq 'ex_b1'; $exKq3 = DocKq 'ex3_ve'; $exLai = DocKq 'ex_lai'; $exKq2 = DocKq 'ex2_ve'; $exN = DocKq 'ex2_N'; $exR = DocKq 'ex2_R12'
$exDoc = @{}; foreach ($k in $exThu) { $exDoc[$k] = @($exKq.doc)[[array]::IndexOf($exThu, $k)] }; foreach ($k in $exThu2) { $exDoc[$k] = @($exKq2.doc)[[array]::IndexOf($exThu2, $k)] }; foreach ($k in $exThu3) { $exDoc[$k] = @($exKq3.doc)[[array]::IndexOf($exThu3, $k)] }; $exDoc.N = @($exN.doc)[0]; $exDoc.R12 = @($exR.doc)[0]
$exBien = @{} # {x, y, mui ten x, y, phuong doc bien x, y} theo toa do cua mat bang; mui ten 0, 0 = bien hai huong
function ExDocBien($tep, $ds) {
  foreach ($k in $ds) { $exBien[$k] = @() }
  foreach ($d in Get-Content "$T\$tep") {
    $v = $d -split ' '; $ten = $ds | Where-Object { [double]$v[1] -gt $exO[$_][0] - 30000 -and [double]$v[1] -lt $exO[$_][0] + 90000 } | Select-Object -First 1; if (-not $ten) { continue }
    $p = ExVao $ten ([double]$v[1]) ([double]$v[2]); $g = [double]$v[3] * [Math]::PI / 180 - $exO[$ten][1]; $s = if ($v[0] -match '_HAI$') { 0 } elseif ($v[0] -match '_TRAI$') { -1 } else { 1 }
    $exBien[$ten] += , @($p[0], $p[1], ($s * [Math]::Cos($g)), ($s * [Math]::Sin($g)), [Math]::Cos($g), [Math]::Sin($g))
  }
}
ExDocBien 'ex_khoi.txt' $exThu; ExDocBien 'ex2_khoi.txt' ($exThu2 + 'N', 'R12'); ExDocBien 'ex3_khoi.txt' $exThu3
function ExCua2($ten) { foreach ($d in @($exDoc[$ten].dat | Where-Object { $_.ma -eq 'DEN_EXIT' })) { , (ExVao $ten $d.p[0] $d.p[1]) } }
# Nguoi dung o (x, y) thay bien b: doan noi khong cat tim tuong nao.
function ExThayBien($ten, $x, $y, $b) {
  foreach ($w in $exTuong[$ten]) {
    $d1 = ($b[0] - $x) * ($w[1] - $y) - ($b[1] - $y) * ($w[0] - $x); $d2 = ($b[0] - $x) * ($w[3] - $y) - ($b[1] - $y) * ($w[2] - $x)
    $d3 = ($w[2] - $w[0]) * ($y - $w[1]) - ($w[3] - $w[1]) * ($x - $w[0]); $d4 = ($w[2] - $w[0]) * ($b[1] - $w[1]) - ($w[3] - $w[1]) * ($b[0] - $w[0])
    if (($d1 -gt 0) -ne ($d2 -gt 0) -and ($d3 -gt 0) -ne ($d4 -gt 0)) { return $false }
  }
  $true
}
# So cho dung trong $ds khong thay bien nao
function ExKhuat($ten, $ds) { $bs = @($exBien[$ten]) + @(ExCua2 $ten); @($ds | Where-Object { $q = $_; -not @($bs | Where-Object { ExThayBien $ten $q[0] $q[1] $_ }) }).Count }
function ExIn($ten) { ($exBien[$ten] | ForEach-Object { ($_[0..3] | ForEach-Object { [Math]::Round($_, 1) }) -join ',' }) -join ' | ' }
function ExDoc($tu, $den, $y) { for ($x = $tu; $x -le $den; $x += 1000) { , @($x, $y) } }
Kiem ($exKq -and $exKq.loi.Count -eq 0 -and $exKq.doc.Count -eq 10) "exit: chay het cac mat bang ($(($exKq.loi | ForEach-Object ly_do) -join '; '))"
Kiem ($exKq2 -and $exKq2.loi.Count -eq 0 -and $exKq2.doc.Count -eq 7 -and $exN.loi.Count -eq 0 -and $exR -and $exR.loi.Count -eq 0) "exit: chay het cac mat bang cua ban ve ex2 ($((@($exKq2.loi) + @($exN.loi) + @($exR.loi) | ForEach-Object ly_do) -join '; '))"
foreach ($k in 'L', 'X', 'S', 'T', 'H', 'U', 'Q', 'K', 'R1', 'R2', 'R4', 'R12', 'N', 'V', 'Q2', 'H2', 'W0', 'W1', 'W2', 'W3', 'G1', 'K5', 'HB', 'X4', 'R3', 'E1', 'E3', 'E4', 'E5', 'W4') {
  $ra = @($exCua[$k] | ForEach-Object { $r = $_; $q = @($exCuaDs[$k] | Where-Object { $_[0] -eq $r[0] -and $_[1] -eq $r[1] })[0]; $m = [Math]::Sqrt([Math]::Pow($q[2] - $q[0], 2) + [Math]::Pow($q[3] - $q[1], 2)); ($q[0] - ($q[2] - $q[0]) * 400 / $m); ($q[1] - ($q[3] - $q[1]) * 400 / $m) })
  if ($k -eq 'E1') { $ra += 12350, 3800 } # nguoi phia tren tuong ngan ra qua nua cua phia minh
  $lo = New-Object ExLoang -ArgumentList @([double[]]@($exTuong[$k] | ForEach-Object { $_ }), [double[]]@($exCuaDs[$k] | ForEach-Object { $_[0]; $_[1] }), [double[]]$ra)
  if ($k -match '^E') { $lo.Buoc = 200; $lo.Goc = 0.07; $lo.Cach = 550 }; if ($k -eq 'E3') { $lo.ToiDa = 1e7 } # E3: cua nam giua hai vung hanh lang
  $bs = [double[]]@($exBien[$k] | ForEach-Object { $_ }); $bao = @($exDoc[$k].canh_bao | Where-Object { $_ -match 'kh.ng nh.n th.y bi' } | ForEach-Object { [regex]::Matches($_, '\[(-?[\d.]+),(-?[\d.]+)\]') } | ForEach-Object { ExVao $k ([double]$_.Groups[1].Value) ([double]$_.Groups[2].Value) | ForEach-Object { $_ } })
  $sai = $lo.Sai($bs); $khuat = $lo.Khuat($bs, [double[]]@(ExCua2 $k | ForEach-Object { $_ }), [double[]]$bao)
  Kiem (@($exBien[$k]).Count -ge 1 -and $sai -eq '') "exit $k`: di 1 toi 2 m theo moi mui ten deu gan loi ra hon ($(@($exBien[$k]).Count) bien; sai:$sai)"
  Kiem ($khuat -eq '') "exit $k`: moi cho trong hanh lang thay bien chi dung duong, khong thi co canh bao gan do ($($bao.Count / 2) cho canh bao; sot:$khuat)"
}
Kiem ($exDoc.N -and $exN.ms -le 10000) "exit: 24 phong, hanh lang mot vung bao, khong qua 10 giay ($($exN.ms) ms)"
Kiem ($exDoc.R12 -and $exR.ms -le 25000) "exit: 72 phong, vung may nhan, khong qua 25 giay ($($exR.ms) ms)"
Kiem (@($exDoc.Q2.canh_bao | Where-Object { $_ -match 'HOI TRUONG' }).Count -eq 0) 'exit: moi hanh lang co loi ra rieng thi khong canh bao di xuyen hoi truong'
$g = @($exDoc.M2.dat | Where-Object { $_.ma -eq 'DEN_SO_DO' } | ForEach-Object { , (ExVao 'M2' $_.p[0] $_.p[1]) })
Kiem ($g.Count -eq 1 -and [Math]::Sqrt([Math]::Pow($g[0][0], 2) + [Math]::Pow($g[0][1] - 3000, 2)) -le 3000 -and $g[0][1] -lt 1600) "exit: loi ra trong mat kinh 8,4 m, so do nam tren mang tuong gan cua da khai ($($g[0] -join ','))"
$g = @((DocKq 'ex2_b1').doc); $ng = @($g | ForEach-Object { , @($_.loi_ra | Where-Object { $_.p[1] -eq 0 }) })
Kiem ($g.Count -eq 7 -and @($ng | Where-Object { $_.Count -ne 1 }).Count -eq 0 -and (($ng | ForEach-Object { [int]$_[0].chac }) -join '') -eq '0000001') "exit buoc 1: chi tang chac la TRET thi cua ra cho trong moi chac; khong ten, DIEN HINH, LUNG, SAN THUONG, TANG 3, TANG 1 khi to khac co TRET deu khong ($(($ng | ForEach-Object { [int]$_[0].chac }) -join ''))"
Kiem ((($g | ForEach-Object { @($_.canh_bao | Where-Object { $_ -match 'kh.ng .*t.n t.ng' }).Count }) -join '') -eq '1111100') "exit buoc 1: khong doc duoc so tang thi co canh bao ($(($g | ForEach-Object { @($_.canh_bao | Where-Object { $_ -match 'kh.ng .*t.n t.ng' }).Count }) -join ''))"
foreach ($k in 'L', 'X') {
  $g = @($exBien[$k] | Where-Object { $_[1] -gt 15500 -and $_[0] -lt 5000 })
  Kiem ($g.Count -ge 1 -and @($g | Where-Object { $_[1] -gt 17000 -and $_[0] -lt 2000 -and $_[3] -gt -0.99 }).Count -eq 0 -and @($g | Where-Object { $_[0] -gt 2000 -and $_[2] -gt -0.99 }).Count -eq 0 -and (ExKhuat $k (ExDoc 1000 19000 19000)) -eq 0) "exit $k`: loi ra o tuong ben, bien o goc chi xuong phia cua, khong chi vao dau cut ($(ExIn $k))"
}
Kiem ($exBien.S.Count -ge 1 -and @($exBien.S | Where-Object { $_[0] -gt 18000 -and $_[3] -lt 0.99 }).Count -eq 0 -and (ExKhuat 'S' (ExDoc 1000 17000 1000)) -eq 0) "exit: hanh lang mo vao sanh la vung khac, trong hanh lang thay bien chi ve cua o dau sanh ($(ExIn 'S'))"
Kiem ($exBien.T.Count -ge 1 -and (ExKhuat 'T' (@(ExDoc 1000 19000 1000) + @(, @(16000, 300)) + @(, @(4000, 300)))) -eq 0 -and @($exBien.T | Where-Object { $_[1] -lt 2000 -and ($_[0] - 10000) * $_[2] -ge 0 }).Count -eq 0) "exit: nga ba chu T, dung o ca hai nhanh deu thay bien, mui ten chi ve than chu T ($(ExIn 'T'))"
Kiem ($exBien.H.Count -ge 1 -and (ExKhuat 'H' (ExDoc 1000 23000 1000)) -eq 0 -and @($exBien.H | Where-Object { $_[1] -lt 2000 -and ($_[0] - 12000) * $_[2] -ge 0 }).Count -eq 0) "exit: cua trong hoc, doc hanh lang cho nao cung thay bien, mui ten chi ve hoc ($(ExIn 'H'))"
$g = @($exBien.U | Where-Object { $_[0] -lt 2000 })
Kiem ($g.Count -ge 2 -and @($g | Where-Object { $_[1] -lt 27500 -and $_[3] -lt 0.99 -or $_[1] -ge 27500 -and $_[2] -lt 0.99 }).Count -eq 0 -and @($exKq.doc[5].canh_bao | Where-Object { $_ -match 'HOI TRUONG' }).Count -eq 0) "exit: hanh lang chu U, mui ten theo hanh lang, khong di tat qua hoi truong ($(ExIn 'U'))"
$g = @($exBien.Q | Where-Object { $_[0] -lt 2000 })
Kiem (@($exKq.doc[6].canh_bao | Where-Object { $_ -match 'HOI TRUONG.*kho' }).Count -eq 1 -and $g.Count -ge 1 -and @($g | Where-Object { ($_[1] - 10000) * $_[3] -ge 0 }).Count -eq 0) "exit: chi con loi xuyen hoi truong thi van chi ve cua hoi truong, kem canh bao ($(ExIn 'Q'))"
$xa = 0; foreach ($y in 1000, 6000) { $g = @(@($exBien.K) + @(ExCua2 'K') | Where-Object { [Math]::Abs($_[1] - $y) -lt 1000 } | ForEach-Object { $_[0] } | Sort-Object); for ($i = 1; $i -lt $g.Count; $i++) { $xa = [Math]::Max($xa, $g[$i] - $g[$i - 1]) } }
Kiem ($exBien.K.Count -eq 2 -and $xa -le 25000) "exit: hai hanh lang khong thong nhau, moi hanh lang van chia khe 25 m (khe lon nhat $xa)"
$g = @(ExCua2 'M'); $den = @($exKq.doc[8].dat | Where-Object { $_.ma -eq 'DEN_SUCO' } | ForEach-Object { , (ExVao 'M' $_.p[0] $_.p[1]) })
Kiem ($g.Count -eq 1 -and [Math]::Abs($g[0][1] - 2600) -le 50 -and $den.Count -ge 1 -and [Math]::Abs($den[0][1] - 2600) -le 1000 -and @($exKq.doc[8].canh_bao | Where-Object { $_ -match '^loi_ra \[800000,2600\].* 2,4 m' }).Count -eq 1) "exit: cua trong mat kinh 8,4 m, EXIT nam dung diem da khai, co canh bao ($($g[0] -join ','))"
$g = @($exB1.doc[0].loi_ra); $t1 = @($g | Where-Object { $_.p[0] -eq 900000 }); $t2 = @($g | Where-Object { $_.p[0] -eq 960000 })
Kiem ($g.Count -eq 2 -and $t1[0].chac -and $t1[0].tang -eq 'T1' -and $t2[0].tang -eq 'T2' -and -not $t2[0].chac -and $t2[0].ly_do -match 'ban c') "exit buoc 1: cua ra cho trong o tang 2 khong chac (ban cong), o tang 1 la loi ra ($(($g | ForEach-Object { "$($_.tang) $($_.chac)" }) -join '; '))"
$g = @($exB1.doc[1].hanh_lang_doan)
Kiem ($g.Count -eq 1 -and $g[0].m2 -gt 20 -and @($exB1.doc[1].canh_bao | Where-Object { $_ -match 'la_phong' }).Count -eq 1 -and @($exB1.doc[2].hanh_lang_doan).Count -eq 0 -and $exB1.doc[2].phong.Count -eq $exB1.doc[1].phong.Count + 1) 'exit buoc 1: liet ke vung may doan la hanh lang theo hinh; khai la_phong thi thanh phong'
Kiem ($exB1.loi.Count -eq 2 -and $exB1.loi[0].ly_do -match '1010000,1000.*HANH LANG' -and $exB1.loi[1].ly_do -match '1018000,9000' -and @($exKq.doc[9].dat | Where-Object { $_.p[1] -gt 2000 }).Count -eq 0) 'exit: la_phong tro vao hanh lang co ten, ngoai moi vung thi bao loi; khong rai den hanh lang vao phong da khai'
Kiem (@($exB1.doc[1].canh_bao | Where-Object { $_ -match 'TCVN3' }).Count -eq 1) 'exit buoc 1: ten phong go phong TCVN3 khong doc duoc thi co canh bao'
Kiem ($exKq3 -and $exKq3.loi.Count -eq 0 -and $exKq3.doc.Count -eq 18) "exit: chay het cac mat bang cua ban ve ex3 ($(($exKq3.loi | ForEach-Object ly_do) -join '; '))"
Kiem (@(0..4 | Where-Object { -not @($exDoc[$exThu3[$_]].canh_bao -match 'n.t ..n ch.n ngang').Count }).Count -eq 0 -and @($exDoc.X4.canh_bao -match 'n.t ..n').Count -eq 0) 'exit: vach mot net ngan hanh lang thi canh bao kem toa do, khong co vach do thi khong canh bao'
Kiem (@($exDoc.K5.canh_bao -match '^. ch. c. n.t ..n.*\[614500,2000\]').Count -eq 1) 'exit: o kinh mot net khong co canh cua thi la vach, co canh bao kem toa do'
$g = @($exDoc.E2.dat | ForEach-Object { $q = ExVao 'E2' $_.p[0] $_.p[1]; $xa = ($exTuong.E2 | ForEach-Object { $ex = $_[2] - $_[0]; $ey = $_[3] - $_[1]; $u = [Math]::Max(0.0, [Math]::Min(1.0, (($q[0] - $_[0]) * $ex + ($q[1] - $_[1]) * $ey) / ($ex * $ex + $ey * $ey))); [Math]::Sqrt([Math]::Pow($_[0] + $u * $ex - $q[0], 2) + [Math]::Pow($_[1] + $u * $ey - $q[1], 2)) } | Measure-Object -Minimum).Minimum; if ($xa -gt 400) { "$($_.ma) $($q -join ',') cach tim tuong $([int]$xa)" } })
Kiem ($exDoc.E2.dat.Count -ge 6 -and $g.Count -eq 0) "exit: cua ra canh bac tuong, bien va den van tua mat tuong ($($g -join '; '))"
$g = @($exDoc.BT.dat | ForEach-Object { $q = ExVao 'BT' $_.p[0] $_.p[1]; if ($q[0] -gt 17150 -and $q[1] -gt 1900) { "$($_.ma) $($q -join ',')" } })
Kiem ($exBien.BT.Count -ge 1 -and $exDoc.BT.dat.Count -ge 6 -and $g.Count -eq 0) "exit: khong gan bien, den len mep bac thang ($($g -join '; '))"
$g = @((DocKq 'ex3_nut').doc[0].dat | Where-Object { $_.ma -eq 'BC_NUTAN' } | ForEach-Object { $_.p[0] - $exO.HB[0] } | Sort-Object); $xa = 56000 - $g[-1]; for ($i = 1; $i -lt $g.Count; $i++) { $xa = [Math]::Max($xa, $g[$i] - $g[$i - 1]) }
Kiem ($g.Count -eq 2 -and $xa -le 45000) "nut an: hanh lang ben 56 m mot loi ra van xet cu ly 45 m, them mot nut ($($g -join ', '))"
$g = @(ExCua2 'E5'); Kiem ($g.Count -eq 1 -and [Math]::Abs($g[0][0] - 1450) -le 400 -and [Math]::Abs($g[0][1] - 2027) -le 100) "exit: cua ra mo vao khe giua hai buc tuong, EXIT nam tren dung cua do ($($g[0] -join ','))"
$g = @($exDoc.D1.dat | ForEach-Object { $q = ExVao 'D1' $_.p[0] $_.p[1]; if ($q[0] -gt 500 -and $q[0] -lt 23500 -and $q[1] -gt 350 -and $q[1] -lt 1400) { "$($_.ma) $($q -join ',')" } })
Kiem ($exDoc.D1.dat.Count -ge 6 -and $g.Count -eq 0) "exit: khong gan thiet bi len canh cua dang mo ($($g -join '; '))"
$g = @((DocKq 'ex3_b1').doc); $ng = @($g[1].loi_ra | Where-Object { [Math]::Abs($_.p[0] - 852100) -lt 200 -and [Math]::Abs($_.p[1] - 600) -lt 200 })
Kiem ($g.Count -eq 10 -and $ng.Count -eq 1) "exit buoc 1: cua ra cach tuong ben 0,15 m van nhan duoc ($(($g[1].loi_ra | ForEach-Object { $_.p -join ',' }) -join '; '))"
$ng = (0..4 | ForEach-Object { $x = 1323000 + 6000 * $_; $q = @($g[0].loi_ra | Where-Object { [Math]::Abs($_.p[0] - $x) -lt 600 }); if (-not $q.Count) { '-' } else { [int]$q[0].chac } }) -join ''
Kiem ($ng -eq '--011') "exit buoc 1: kho, WC o gam thang khong phai loi ra; thang trang tri chua chac; CAU THANG, THANG BO N1 chac ($ng)"
$ng = (2..9 | ForEach-Object { if (@($g[$_].loi_ra).Count -eq 1) { [int]$g[$_].loi_ra[0].chac } else { '?' } }) -join ''
Kiem ($ng -eq '00000010') "exit buoc 1: LUNG, BAN CONG, KY THUAT, hai tang, to khong ten canh to TANG 1 deu khong chac la tang tret ($ng)"
$g = DocKq 'ex3_lai'; Kiem ($g.ve -eq 0 -and $g.loi.Count -eq 0) "exit: ban ve ex3 goi lai khong ve them gi ($($g.ve))"
$g = @((DocKq 'ex3_bo').doc)[0]
Kiem (@($g.canh_bao -match 'm.i t.n kh.ng g.n th.m l.i ra.*\[12\d+,\d+\]').Count -eq 1 -and @($g.canh_bao -match 'EXIT c. s.n kh.ng n.m . l.i ra.*\[12297\d\d,1500\]').Count -eq 1) "exit: bo mot loi ra roi goi lai thi bien cu chi ve cua da bo co canh bao kem toa do ($($g.canh_bao -join ' | '))"
Kiem ($exLai.ve -eq 0 -and $exLai.loi.Count -eq 0) "exit: goi lai khong ve them gi ($($exLai.ve))"
$g = DocKq 'exb_ve'
Kiem ($g.ve -eq 0 -and $g.loi.Count -eq 1 -and $g.loi[0].ly_do -match 'DEN_EXIT_HUONG.*DEN_EXIT_HUONG_(HAI|TRAI)') "exit: block thay mau khong tach duoc mui ten thi bao loi, khong ve bien chi sai ($(@($g.loi)[0].ly_do))"
} catch { Kiem $false "exit: $($_.Exception.Message) ($($_.InvocationInfo.ScriptLineNumber))" }
