# Ca thu thao tac spec "chuong_nut_den", "den_exit". Chay le: chay_thu.ps1 -Chi bo_tri. Khong dat bien $t, $loi, $c, $f (de bien cua bo thu).
# Mat bang dung bang tuong + cua + chu, vung bang rai_phong chi_vung. Toa do viet theo mm, nhan $k (ban ve met: 0.001):
#   A (x0 = 0): hanh lang 30 x 2 m giua hai day 6 phong, buong thang hai dau. L (x0 = 100000): hanh lang chu L, hai cua ra ngoai. H (x0 = 200000): phong 20 x 15 m hai cua ra ngoai.
#   D (x0 = 300000): hanh lang dai 70 m mot dau ra ngoai, mot dau cut. N (x0 = 400000): hanh lang chu T ra o dau than chu, phong 20 x 10 m hai cua ra hanh lang.
#   G (x0 = 600000): hanh lang 16 x 2 m, 5 phong: cua bi chu vay quanh; dau bao dia chi; cua tren vach kinh, canh ve roi; phong hat cua hai canh; quay thong voi hanh lang. R (x0 = 700000): phong xoay 30 do.
#   S (x0 = 800000): phong hai cua ra ngoai cach nhau 4,5 m, cua dau giua vach kinh.
#   V (ban ve rieng btx): hanh lang 62 m voi cac phong mat kinh, tuong mot net, dau tuong hep, cho chat (chi tiet o doan dung hinh).
#   K (x0 = 500000): hanh lang 20 x 2 m mot cua ra ngoai, mot cua WC, mot cua buong co bac thang khong ten; canh do mot hanh lang rieng khong cua. Chi hai hanh lang co vung (ve tay).
try { # ket qua rong (thao tac hong) thi bao do o day, khong ngat ca bo thu
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"; $env:TKPCCC_TT_DIR = "$GOC\07_CAD\19_TINH_TOAN_PCCC"
Copy-Item "$GOC\03_DU_LIEU\bo_tri_chuong_exit.json" $T
function BtP($k, $ds) { '[' + (($ds | ForEach-Object { "[$($_[0] * $k),$($_[1] * $k)]" }) -join ',') + ']' }
function BtTuong($k, $ds, $them) { "{`"op`":`"tuong`",`"d`":$(200 * $k),`"p`":$(BtP $k $ds)$them}" }
function BtCua($k, $x, $y, $w, $vx, $vy, $mo) { "{`"op`":`"cua`",`"p`":[$($x * $k),$($y * $k)],`"w`":$($w * $k),`"ve`":[$($vx * $k),$($vy * $k)],`"mo`":`"$mo`"}" }
function BtTen($k, $x, $y, $ten) { "{`"op`":`"chu`",`"l`":`"TEN PHONG`",`"t`":`"$ten`",`"p`":[$($x * $k),$($y * $k)],`"cao`":$(250 * $k),`"can`":`"giua`"}" }
function BtHop($k, $h) { "[$($h[0] * $k),$($h[1] * $k),$($h[2] * $k),$($h[3] * $k)]" }
function BtVung($k, $h) { "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"chi_vung`":true,`"hop`":$(BtHop $k $h)}" }
function BtGhi($ten, $op) { "{`"ops`":[$($op -join ',')]}" | Set-Content -Encoding ascii "$T\$ten.json" }
$btHopA = @(-1000, -1000, 39000, 13000); $btHopL = @(99000, -1000, 123000, 21000); $btHopH = @(199000, -1000, 221000, 16000); $btHopD = @(299000, -1000, 371000, 3000); $btHopN = @(399000, -11000, 421000, 15000); $btHopK = @(499000, -3000, 521000, 9000)
function BtNhaA($k) {
  BtTuong $k @((0, 0), (38000, 0), (38000, 12000), (0, 12000)) ',"kin":true'
  BtTuong $k @((4000, 0), (4000, 12000)); BtTuong $k @((34000, 0), (34000, 12000)); BtTuong $k @((4000, 5000), (34000, 5000)); BtTuong $k @((4000, 7000), (34000, 7000))
  foreach ($i in 1..5) { $x = 4000 + 5000 * $i; BtTuong $k @(($x, 0), ($x, 5000)); BtTuong $k @(($x, 7000), ($x, 12000)) }
  $ten = 'VAN PHONG 1', 'PHONG HAT 2', 'VAN PHONG 3', 'KHO 4', 'VAN PHONG 5', 'VAN PHONG 6'
  foreach ($i in 0..5) {
    $x = 6500 + 5000 * $i
    BtCua $k $x 7000 900 $x 9000 'trai'; BtCua $k $x 5000 900 $x 3000 $(if ($i -eq 2) { 'trai' } else { 'phai' })
    BtTen $k $x 10500 $ten[$i]; BtTen $k $x 1500 "PHONG HOP $($i + 1)"
  }
  BtCua $k 4000 6000 1000 2000 6000 'trai'; BtCua $k 34000 6000 1000 36000 6000 'trai'
  BtTen $k 19000 6000 'HANH LANG'; BtTen $k 2000 9000 'BUONG THANG BO 1'; BtTen $k 36000 9000 'BUONG THANG BO 2'
}
$btDau = (0..5 | ForEach-Object { , @((6500 + 5000 * $_), 9300) }) + @(, @(5500, 3000)) + @(, @(7800, 3000))
BtGhi 'btr_nen' (@(BtNhaA 1) + @(
  (BtTuong 1 @((100000, 0), (102000, 0), (102000, 18000), (122000, 18000), (122000, 20000), (100000, 20000)) ',"kin":true'), (BtCua 1 101000 0 1000 101000 -2000 'trai'), (BtCua 1 122000 19000 1000 124000 19000 'trai'), (BtTen 1 112000 19000 'HANH LANG'),
  (BtTuong 1 @((200000, 0), (220000, 0), (220000, 15000), (200000, 15000)) ',"kin":true'), (BtCua 1 204000 0 1600 204000 -2000 'trai'), (BtCua 1 216000 0 1600 216000 -2000 'trai'), (BtTen 1 210000 7500 'HOI TRUONG'),
  (BtTuong 1 @((300000, 0), (370000, 0), (370000, 2000), (300000, 2000)) ',"kin":true'), (BtCua 1 300000 1000 1000 298000 1000 'trai'), (BtTen 1 335000 1000 'HANH LANG'),
  (BtTuong 1 @((400000, 0), (400000, 2000), (409000, 2000), (409000, 14000), (411000, 14000), (411000, 2000), (420000, 2000), (420000, 0)) ',"kin":true'), (BtTuong 1 @((400000, 0), (400000, -10000), (420000, -10000), (420000, 0))),
  (BtCua 1 410000 14000 1000 410000 16000 'trai'), (BtCua 1 404000 0 1200 404000 2000 'trai'), (BtCua 1 416000 0 1200 416000 2000 'trai'), (BtTen 1 405000 1000 'HANH LANG'), (BtTen 1 410000 -5000 'PHONG HOP LON'),
  (BtTuong 1 @((500000, 0), (520000, 0), (520000, 2000), (500000, 2000)) ',"kin":true'), (BtCua 1 500000 1000 1000 498000 1000 'trai'), (BtTen 1 507000 1000 'HANH LANG 1'),
  (BtTuong 1 @((503000, 2000), (503000, 5000), (506000, 5000), (506000, 2000))), (BtCua 1 504500 2000 800 504500 4000 'trai'), (BtTen 1 504500 4200 'WC'),
  (BtTuong 1 @((510000, 2000), (510000, 8000), (513000, 8000), (513000, 2000))), (BtCua 1 511500 2000 900 511500 4000 'trai'),
  (BtTuong 1 @((500000, 0), (500000, -2000), (520000, -2000), (520000, 0))), (BtTen 1 510000 -1000 'HANH LANG 2')) + @(@(112000, -2500), @(210000, -2500), @(335000, -2500), @(510000, -4500) | ForEach-Object { BtTen 1 $_[0] $_[1] 'MAT BANG TANG 1' }) + @(0..11 | ForEach-Object { $y = 4000 + 280 * $_; "{`"op`":`"net`",`"l`":`"THANG`",`"p`":[[510100,$y],[511400,$y]]}" }))
function BtOp($op, $k, $h, $them) { "{`"op`":`"$op`",`"hop`":$(BtHop $k $h)$them}" }
BtGhi 'btr_khong_vung' @((BtOp 'chuong_nut_den' 1 $btHopA), (BtOp 'den_exit' 1 $btHopA), (BtOp 'den_exit' 1 $btHopA ',"loi_ra":[[4000,6000]]'), '{"op":"chuong_nut_den"}')
BtGhi 'btr_vung' @((BtVung 1 $btHopA), (BtVung 1 $btHopL), (BtVung 1 $btHopH), (BtVung 1 $btHopD), (BtVung 1 $btHopN), '{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[500100,100],[519900,100],[519900,1900],[500100,1900]]}', '{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[500100,-1900],[519900,-1900],[519900,-100],[500100,-100]]}', "{`"op`":`"dat`",`"ma`":`"BC_KHOI`",`"p`":$(BtP 1 $btDau)}")
BtGhi 'btr_b1' @((BtOp 'chuong_nut_den' 1 $btHopA), (BtOp 'den_exit' 1 $btHopL), (BtOp 'den_exit' 1 $btHopH), (BtOp 'den_exit' 1 $btHopD), (BtOp 'den_exit' 1 $btHopK), (BtOp 'chuong_nut_den' 1 $btHopK))
$btRaA = ',"loi_ra":[[4000,6000],[34000,6000]]'; $btRaL = ',"loi_ra":[[101000,0],[122000,19000]]'; $btRaH = ',"loi_ra":[[204000,0],[216000,0]]'; $btRaD = ',"loi_ra":[[300000,1000]]'; $btRaN = ',"loi_ra":[[410000,14000]]'
BtGhi 'btr_sai' @((BtOp 'chuong_nut_den' 1 $btHopA ',"loi_ra":[[19000,6000]]'), (BtOp 'den_exit' 1 $btHopA ',"loi_ra":[[4000,6000],[90000,0]]'), (BtOp 'chuong_nut_den' 1 $btHopA "$btRaA,`"ma`":`"BC_KHOI`""), (BtOp 'den_exit' 1 $btHopL "$btRaL,`"den`":{`"phi`":200}"), (BtOp 'chuong_nut_den' 1 $btHopA "$btRaA,`"day`":`"DAY_SAI`""))
BtGhi 'btr_cn' @((BtOp 'chuong_nut_den' 1 $btHopA $btRaA), (BtOp 'chuong_nut_den' 1 $btHopL $btRaL), (BtOp 'chuong_nut_den' 1 $btHopH $btRaH), (BtOp 'chuong_nut_den' 1 $btHopD $btRaD), (BtOp 'chuong_nut_den' 1 $btHopN $btRaN))
BtGhi 'btr_ex' @((BtOp 'den_exit' 1 $btHopA "$btRaA,`"so_do`":true"), (BtOp 'den_exit' 1 $btHopL $btRaL), (BtOp 'den_exit' 1 $btHopH $btRaH), (BtOp 'den_exit' 1 $btHopD $btRaD), (BtOp 'den_exit' 1 $btHopN $btRaN), '{"op":"dem"}')
BtGhi 'btr_lai' @((BtOp 'chuong_nut_den' 1 $btHopA $btRaA), (BtOp 'chuong_nut_den' 1 $btHopL $btRaL), (BtOp 'chuong_nut_den' 1 $btHopH $btRaH), (BtOp 'chuong_nut_den' 1 $btHopD $btRaD), (BtOp 'chuong_nut_den' 1 $btHopN $btRaN),
  (BtOp 'den_exit' 1 $btHopA "$btRaA,`"so_do`":true"), (BtOp 'den_exit' 1 $btHopL $btRaL), (BtOp 'den_exit' 1 $btHopH $btRaH), (BtOp 'den_exit' 1 $btHopD $btRaD), (BtOp 'den_exit' 1 $btHopN $btRaN), '{"op":"dem"}')
function BtAnh($ten, $h, $r) { BtGhi $ten @("{`"op`":`"anh`",`"hop`":$(BtHop 1 $h),`"rong`":$r}") }
BtAnh 'btr_anh1' @(-500, 3000, 20000, 12500) 2200; BtAnh 'btr_anh2' @(99000, -1000, 123000, 21000) 2200; BtAnh 'btr_anh3' @(199500, -700, 212000, 4000) 2000; BtAnh 'btr_anh4' @(3500, 4200, 12500, 8300) 2200
BtAnh 'btr_anh5' @(399000, -2500, 421000, 15000) 2200
# Canh cua ve roi (LISP): ban le (x, y), ban kinh r, goc canh dong, chieu quet (1 = nguoc kim dong ho).
function BtCanhRoi($x, $y, $r, $dong, [int]$quet) {
  $mo = $dong + 90 * $quet; $g = $mo * [Math]::PI / 180; $a = @($(if ($quet -gt 0) { $dong, $mo } else { $mo, $dong })) | ForEach-Object { [Math]::Round($_ * [Math]::PI / 180, 9) }
  "(entmake '((0 . `"ARC`") (8 . `"CUA`") (10 $x.0 $y.0 0.0) (40 . $r.0) (50 . $($a[0])) (51 . $($a[1]))))"
  "(entmake '((0 . `"LINE`") (8 . `"CUA`") (10 $x.0 $y.0 0.0) (11 $([int]($x + $r * [Math]::Cos($g))).0 $([int]($y + $r * [Math]::Sin($g))).0 0.0)))"
}
function BtKinh($x1, $y1, $x2, $y2) { "{`"op`":`"net`",`"l`":`"KINH`",`"p`":[[$x1,$y1],[$x2,$y2]]}" }
function BtKin($ds) { "{`"op`":`"net`",`"l`":`"PCCC_VUNG`",`"kin`":true,`"p`":$(BtP 1 $ds)}" }
function BtO($x1, $y1, $x2, $y2) { BtKin @(($x1, $y1), ($x2, $y1), ($x2, $y2), ($x1, $y2)) }
function BtXoay($x, $y) { $r = [Math]::PI / 6; , @([Math]::Round(700000 + $x * [Math]::Cos($r) - $y * [Math]::Sin($r), 3), [Math]::Round($x * [Math]::Sin($r) + $y * [Math]::Cos($r), 3)) }
$btMa = 'BC_NUTAN', 'BC_NUTAN_DC', 'BC_COI_DEN', 'BC_CHUONG', 'BC_CHUONG_DC', 'BC_TOHOP', 'BC_TOHOP_DC', 'BC_CHI_THI', 'DEN_EXIT', 'DEN_EXIT_HUONG', 'DEN_SUCO'
BtGhi 'btr_co' (@(0..10 | ForEach-Object { "{`"op`":`"dat`",`"ma`":`"$($btMa[$_])`",`"p`":[[$(900000 + 2000 * $_),0]]}" }) + '{"op":"doc","gi":"dt","hop":[899000,-1000,921000,1000]}')
BtGhi 'btr_nen2' (@(
  (BtTuong 1 @((600000, 0), (620000, 0), (620000, 6000), (600000, 6000)) ',"kin":true'), (BtTuong 1 @((616000, 1900), (616000, 6000))), (BtTuong 1 @((600000, 2000), (608000, 2000))), (BtTuong 1 @((612000, 2000), (613400, 2000))), (BtTuong 1 @((614600, 2000), (616000, 2000))),
  (BtTuong 1 @((604000, 2000), (604000, 6000))), (BtTuong 1 @((608000, 2000), (608000, 6000))), (BtTuong 1 @((612000, 2000), (612000, 6000))), (BtKinh 608100 1900 611900 1900), (BtKinh 608100 2000 611900 2000),
  (BtCua 1 600000 1000 1000 598000 1000 'trai'), (BtCua 1 602000 2000 900 602000 4000 'trai'), (BtCua 1 606000 2000 900 606000 4000 'trai'),
  (BtTen 1 610000 1000 'HANH LANG'), (BtTen 1 602000 4800 'PHONG HOP 1'), (BtTen 1 606000 4800 'VAN PHONG 2'), (BtTen 1 610000 4800 'KE TOAN 3'), (BtTen 1 614000 4800 'PHONG HAT 4'), (BtCua 1 616000 4000 900 614000 4000 'trai'), (BtTen 1 618000 4800 'QUAY 5'),
  (BtO 600100 100 619900 1900), (BtO 616100 2000 619900 5900), (BtO 600100 2100 603900 5900), (BtO 604100 2100 607900 5900), (BtO 608100 2100 611900 5900), (BtO 612100 2100 615900 5900),
  '{"op":"dat","ma":"BC_KHOI","p":[[602000,4000],[610000,4000],[614000,4000],[618000,4000]]}', '{"op":"dat","ma":"BC_KHOI_DC","p":[[606000,4000]]}',
  (BtTuong 1 @((BtXoay 0 0), (BtXoay 12000 0), (BtXoay 12000 8000), (BtXoay 0 8000)) ',"kin":true'), (BtCua 1 (BtXoay 6000 0)[0] (BtXoay 6000 0)[1] 1000 (BtXoay 6000 -2000)[0] (BtXoay 6000 -2000)[1] 'trai'),
  (BtTen 1 (BtXoay 6000 5000)[0] (BtXoay 6000 5000)[1] 'HOI TRUONG'), (BtKin @((BtXoay 100 100), (BtXoay 11900 100), (BtXoay 11900 7900), (BtXoay 100 7900))),
  (BtTuong 1 @((806000, 0), (814000, 0), (814000, 8000), (800000, 8000), (800000, 5000))), (BtKinh 800000 0 806000 0), (BtKinh 800100 100 806000 100), (BtKinh 800000 0 800000 5000), (BtKinh 800100 100 800100 5000),
  (BtCua 1 807000 0 900 807000 -2000 'trai'), (BtTen 1 807000 5000 'HOI TRUONG 2'), (BtO 800100 100 813900 7900)) +
  @(600650, 600950, 601250, 602750, 603050, 603350, 603650 | ForEach-Object { "{`"op`":`"chu`",`"l`":`"GHI CHU`",`"t`":`"GC`",`"p`":[$_,1750],`"cao`":200,`"can`":`"giua`"}" }))
$btRoi = @(BtCanhRoi 609500 2000 900 0 1) + @(BtCanhRoi 613400 2100 600 0 1) + @(BtCanhRoi 614600 2100 600 180 -1) + @(BtCanhRoi 802000 0 1000 0 -1)
BtGhi 'btr_cn2' @((BtOp 'chuong_nut_den' 1 @(599000, -1000, 621000, 7000) ',"loi_ra":[[600000,1000]]'), (BtOp 'chuong_nut_den' 1 @(695000, -1000, 711500, 14000) ",`"loi_ra`":[[$((BtXoay 6000 0) -join ',')]]"),
  (BtOp 'chuong_nut_den' 1 @(799000, -1000, 815000, 9000) ',"loi_ra":[[802500,0],[807000,0]]'), (BtOp 'chuong_nut_den' 1 $btHopK ',"loi_ra":[[500000,1000]],"ma_chuong":"BC_TOHOP_DC"'))
BtAnh 'btr_anh6' @(599500, -500, 620500, 6500) 2400
BtGhi 'btr_k' @(, (BtOp 'den_exit' 1 $btHopK ',"loi_ra":[[500000,1000]]'))
# Ten block, goc, ma trong thuoc tinh cua bien chi huong; hoanh do dau mui ten (SOLID) trong dinh nghia tung bien the.
$btLisp = (@"
(defun btdoc (/ o s i e a) (setq o (open "$($T -replace '\\', '/')/btr_khoi.txt" "w") s (ssget "X" '((0 . "INSERT") (2 . "DEN_EXIT_HUONG*"))) i 0)
 (repeat (sslength s) (setq e (entget (ssname s i)) i (1+ i) a (entget (entnext (cdr (assoc -1 e)))))
 (write-line (strcat "CHEN " (cdr (assoc 2 e)) " " (rtos (cadr (assoc 10 e)) 2 0) " " (rtos (caddr (assoc 10 e)) 2 0) " " (rtos (* 180 (/ (cdr (assoc 50 e)) pi)) 2 0) " " (cdr (assoc 1 a))) o))
 (foreach b '("DEN_EXIT_HUONG" "DEN_EXIT_HUONG_TRAI" "DEN_EXIT_HUONG_HAI") (setq e (cdr (assoc -2 (tblsearch "BLOCK" b))))
 (while e (setq a (entget e)) (if (= (cdr (assoc 0 a)) "SOLID") (write-line (strcat "TEN " b " " (rtos (* (cadr (assoc 10 a)) (if (assoc 210 a) (cadddr (assoc 210 a)) 1)) 2 0)) o))
 (if (= (cdr (assoc 0 a)) "MTEXT") (write-line (strcat "CHU " b " " (rtos (cadr (assoc 10 a)) 2 0) " " (rtos (cadr (assoc 11 a)) 2 0)) o)) (setq e (entnext e)))) (close o) (princ))
"@) -replace '\r?\n', ''
$btRaw = ChayKb 'btr' (@(@('btr_nen', 'btr_khong_vung', 'btr_vung', 'btr_b1', 'btr_sai', 'btr_cn', 'btr_ex', 'btr_lai', 'btr_k', 'btr_anh1', 'btr_anh2', 'btr_anh3', 'btr_anh4', 'btr_anh5') | ForEach-Object { 'PCCC_SPEC'; "$T\$_.json" }) + $btLisp + '(btdoc)' + @('PCCC_SPEC', "$T\btr_co.json", 'PCCC_SPEC', "$T\btr_nen2.json") + $btRoi + @('PCCC_SPEC', "$T\btr_cn2.json", 'PCCC_SPEC', "$T\btr_anh6.json"))

# Ban ve met, he dia chi, khoi to hop, chuong moi phong, EXIT moi phong, den su co theo do roi.
$btRaM = ',"loi_ra":[[4,6],[34,6]]'
BtGhi 'btm_nen' (@(BtNhaA 0.001))
BtGhi 'btm_vung' @((BtVung 0.001 $btHopA), "{`"op`":`"dat`",`"ma`":`"BC_KHOI_DC`",`"p`":$(BtP 0.001 $btDau)}")
BtGhi 'btm_cn' @((BtOp 'chuong_nut_den' 0.001 $btHopA "$btRaM,`"ma_chuong`":`"BC_TOHOP`",`"chuong_phong`":true"), (BtOp 'chuong_nut_den' 0.001 $btHopA "$btRaM,`"ma`":`"BC_TOHOP`",`"chuong_phong`":false,`"den_phong`":true"))
BtGhi 'btm_ex' @((BtOp 'den_exit' 0.001 $btHopA "$btRaM,`"moi_phong`":true,`"den`":{`"phi`":250,`"beta`":120,`"cao`":2.5}"), '{"op":"dem"}')
BtGhi 'btm_anh' @('{"op":"anh","hop":[-0.5,2.5,20,9.5],"rong":2200}')
[void](ChayKb 'btm' (@('INSUNITS', '6') + (@('btm_nen', 'btm_vung', 'btm_cn', 'btm_ex', 'btm_anh') | ForEach-Object { 'PCCC_SPEC'; "$T\$_.json" })))

# ---------- nha V: dat theo canh cua that, kinh khong gan duoc, goi lai khong them ----------
# Hanh lang y 0..2000, cua ra x = 0. Phong (mat tuong y = 2000), canh cua that o $btxCua:
#   1 mat kinh 8,9 m mot canh sat dau trai; 2 cua + tam kinh 4 m khong canh; 3 chi co tam kinh khong canh, canh cua cua tuong ben mo ap doc tam kinh; 4 mat kinh, mot dau tuong day 200;
#   5 tuong mot net layer TUONG; 6, 7 hai cua sat nhau, chi cua 7 co den san; 8 canh cua co den chi thi ngoai nha; 9 thiet bi san hai ben, den phai ra 0,97 m;
#   10 cua giua mat kinh, tuong dac cach 1,2 m.
# Con lai: E hai hanh lang day dau bao: nut van sat cua, coi phai cach nut 2 m, 3 m. X hoi truong mat kinh mot canh o giua. O mat ho 9 m khong canh, loi ra khai o mot dau.
function BtPh($n, $a, $b) { (BtO $a 2100 $b 5900), (BtTen 1 (($a + $b) / 2) 5200 "KHO $n"), "{`"op`":`"dat`",`"ma`":`"BC_KHOI`",`"p`":[[$(($a + $b) / 2),4200]]}" }
function BtNgang($y, $ds) { foreach ($v in $ds) { BtTuong 1 @(($v[0], $y), ($v[1], $y)) } }
function BtMatKinh($a, $b) { (BtKinh $a 1950 $b 1950), (BtKinh $a 2050 $b 2050) }
$btxCua = @{ 1 = @(1100, 1950); 2 = @(10550, 11450); 3 = @(21000, 25900); 4 = @(29500, 30400); 5 = @(37000, 37900); 6 = @(44950, 45850); 7 = @(46250, 47150); 8 = @(52550, 53450); 9 = @(58550, 59450); 10 = @(64200, 65100) }
function BtHep([int]$x, $ds) {
  $p = @(450, 900, 1350, 1800, 2250, 2700, 3150 | ForEach-Object { , @(($x - 100 + $_), 350) }) + @($ds | ForEach-Object { , @(($x + $_), 1650) })
  (BtTuong 1 @(($x, 0), (($x + 20000), 0), (($x + 20000), 2000), ($x, 2000)) ',"kin":true'), (BtO ($x + 100) 100 ($x + 19900) 1900), (BtTen 1 ($x + 10000) 1000 'HANH LANG'), (BtCua 1 $x 1000 1000 ($x - 2000) 1000 'trai'), "{`"op`":`"dat`",`"ma`":`"BC_KHOI`",`"p`":$(BtP 1 $p)}"
}
BtGhi 'btx_nen' (@((BtTuong 1 @((0, 0), (70000, 0), (70000, 6000), (0, 6000)) ',"kin":true'), (BtO 100 100 69900 1900), (BtTen 1 32000 1000 'HANH LANG'), (BtCua 1 0 1000 1000 -2000 1000 'trai')) +
  @(10000, 20000, 26000, 34000, 42000, 46000, 50000, 56000, 62000 | ForEach-Object { BtTuong 1 @(($_, 2000), ($_, 6000)) }) +
  (BtPh 1 100 9900) + (BtPh 2 10100 19900) + (BtPh 3 20100 25900) + (BtPh 4 26100 33900) + (BtPh 5 34100 41900) + (BtPh 6 42100 45900) + (BtPh 7 46100 49900) + (BtPh 8 50100 55900) + (BtPh 9 56100 61900) + (BtPh 10 62100 69900) +
  (BtNgang 2000 @((0, 1000), (10000, 10550), (19000, 21000), (42000, 62000), (62000, 63000), (68000, 70000))) +
  (BtMatKinh 1000 9900) + (BtKinh 15000 2000 19000 2000) + (BtKinh 21000 2000 25900 2000) + (BtMatKinh 26100 28900) + (BtMatKinh 29100 29500) + (BtMatKinh 30400 33900) + (BtMatKinh 63000 68000) + (BtTuong 1 @((29000, 1900), (29000, 2600)) ',"vach":true') + (BtTuong 1 @((11450, 2000), (15000, 2000)) ',"vach":true') +
  @('{"op":"net","l":"TUONG","p":[[34000,1900],[37000,1900]]}', '{"op":"net","l":"TUONG","p":[[37900,1900],[42000,1900]]}') +
  @((BtCua 1 45400 2000 900 45400 4000 'trai'), (BtCua 1 46700 2000 900 46700 4000 'trai'), (BtCua 1 53000 2000 900 53000 4000 'trai'), (BtCua 1 59000 2000 900 59000 4000 'trai'),
  '{"op":"dat","ma":"BC_CHI_THI","p":[[46150,1740]]}', '{"op":"dat","ma":"BC_CHI_THI_NGOAI","p":[[53750,1740]]}', '{"op":"dat","ma":"BC_KHOI","p":[[58040,1740],[59960,1740]]}',
  ((BtHep 100000 @(1100, 1550, 2000)) + (BtHep 180000 @(1100, 1550, 2000, 2450, 2900, 3200)) -join ','),
  (BtTuong 1 @((139000, 0), (144000, 0), (144000, 8000), (130000, 8000), (130000, 0), (133500, 0))), '{"op":"net","l":"0","p":[[133500,0],[139000,0]]}', (BtO 130100 100 143900 7900), (BtTen 1 137000 5000 'HOI TRUONG'),
  (BtTuong 1 @((171000, 0), (174000, 0), (174000, 8000), (160000, 8000), (160000, 0), (162000, 0))), (BtO 160100 100 173900 7900), (BtTen 1 167000 5000 'HOI TRUONG 2')))
$btxRoi = @(BtCanhRoi 1100 2000 850 0 1) + @(BtCanhRoi 10550 2000 900 0 1) + @(BtCanhRoi 25900 2380 1000 90 1) + @(BtCanhRoi 29500 2000 900 0 1) + @(BtCanhRoi 37000 1900 900 0 1) + @(BtCanhRoi 64200 2000 900 0 1) + @(BtCanhRoi 135750 0 1000 0 -1)
$btxVe = @((BtOp 'chuong_nut_den' 1 @(-1000, -1000, 71000, 7000) ',"loi_ra":[[0,1000]]'), (BtOp 'chuong_nut_den' 1 @(99000, -1000, 121000, 3000) ',"loi_ra":[[100000,1000]]'),
  (BtOp 'chuong_nut_den' 1 @(129000, -3000, 145000, 9000) ',"loi_ra":[[136250,0]]'), (BtOp 'chuong_nut_den' 1 @(159000, -3000, 175000, 9000) ',"loi_ra":[[163500,0]]'),
  (BtOp 'chuong_nut_den' 1 @(179000, -1000, 201000, 3000) ',"loi_ra":[[180000,1000]]'))
BtGhi 'btx_ve' $btxVe; BtGhi 'btx_lai' $btxVe; BtAnh 'btx_anh1' @(-500, -300, 35000, 6300) 3000; BtAnh 'btx_anh2' @(34000, -300, 70500, 6300) 3000
# Hai hoi truong y het nhau, 20000 net gach; cai sau them 1500 cung roi khong phai cua
BtGhi 'btx_lon' @((BtTuong 1 @((0, 50000), (60000, 50000), (60000, 70000), (0, 70000)) ',"kin":true'), (BtO 100 50100 59900 69900), (BtTen 1 30000 60000 'HOI TRUONG'), (BtCua 1 0 60000 1000 -2000 60000 'trai'),
  (BtTuong 1 @((0, 150000), (60000, 150000), (60000, 170000), (0, 170000)) ',"kin":true'), (BtO 100 150100 59900 169900), (BtTen 1 30000 160000 'HOI TRUONG'), (BtCua 1 0 160000 1000 -2000 160000 'trai'))
BtGhi 'btx_lon1' @(, (BtOp 'chuong_nut_den' 1 @(-3000, 49000, 61000, 71000))); BtGhi 'btx_lon2' @(, (BtOp 'chuong_nut_den' 1 @(-3000, 149000, 61000, 171000)))
$btxLisp = @(50000, 150000 | ForEach-Object { "(progn (setq i 0) (repeat 20000 (setq x (+ 500.0 (* 2.9 i)) y (+ $($_ + 500).0 (* 20 (rem i 900)))) (entmake (list '(0 . `"LINE`") '(8 . `"GACH`") (list 10 x y 0.0) (list 11 (+ x 900.0) (+ y 300.0) 0.0))) (setq i (1+ i))))" }) +
  "(progn (setq i 0) (repeat 1500 (entmake (list '(0 . `"ARC`") '(8 . `"CAY`") (list 10 (+ 1000.0 (* 38 i)) (+ 151000.0 (* 600 (rem i 30))) 0.0) '(40 . 800.0) '(50 . 0.0) '(51 . 1.5708))) (setq i (1+ i))))"
[void](ChayKb 'btx' (@('PCCC_SPEC', "$T\btx_nen.json") + $btxRoi + @('btx_ve', 'btx_lai', 'btx_anh1', 'btx_anh2', 'btx_lon' | ForEach-Object { 'PCCC_SPEC'; "$T\$_.json" }) + $btxLisp + @('PCCC_SPEC', "$T\btx_lon1.json", 'PCCC_SPEC', "$T\btx_lon2.json")))
# Block nguoi dung thay mau: hinh dai, diem chen o goc; hanh lang 12 m, mot phong
'{"block_thay":{"BC_CHI_THI":"DEN_CUA_TOI","BC_NUTAN":"NUT_CUA_TOI"}}' | Set-Content -Encoding ascii "$T\rieng\mau_cua_toi.json"
BtGhi 'bty_nen' (@((BtTuong 1 @((0, 0), (12000, 0), (12000, 6000), (0, 6000)) ',"kin":true'), (BtTuong 1 @((0, 2000), (12000, 2000))), (BtO 100 100 11900 1900), (BtTen 1 9000 1000 'HANH LANG'), (BtCua 1 0 1000 1000 -2000 1000 'trai'), (BtCua 1 6000 2000 900 6000 4000 'trai')) + (BtPh 1 100 11900))
$btyVe = BtOp 'chuong_nut_den' 1 @(-3000, -1000, 13000, 7000) ',"loi_ra":[[0,1000]]'
BtGhi 'bty_ve' @($btyVe, '{"op":"doc","gi":"dt","hop":[150,50,11850,1950]}'); BtGhi 'bty_lai' @(, $btyVe)
$btyLisp = @('DEN_CUA_TOI', 'NUT_CUA_TOI' | ForEach-Object { "(progn (entmake '((0 . `"BLOCK`") (2 . `"$_`") (70 . 0) (10 0.0 0.0 0.0))) (entmake '((0 . `"LINE`") (8 . `"0`") (10 0.0 0.0 0.0) (11 900.0 0.0 0.0))) (entmake '((0 . `"LINE`") (8 . `"0`") (10 900.0 0.0 0.0) (11 900.0 300.0 0.0))) (entmake '((0 . `"LINE`") (8 . `"0`") (10 900.0 300.0 0.0) (11 0.0 300.0 0.0))) (entmake '((0 . `"LINE`") (8 . `"0`") (10 0.0 300.0 0.0) (11 0.0 0.0 0.0))) (entmake '((0 . `"ENDBLK`"))))" })
[void](ChayKb 'bty' ($btyLisp + @('bty_nen', 'bty_ve', 'bty_lai' | ForEach-Object { 'PCCC_SPEC'; "$T\$_.json" })))
Remove-Item "$T\rieng\mau_cua_toi.json"

# ---------- nha Z (btz): moi nha mot cho may tung dat sai, cach nhau 30 m. Hanh lang 20 x 2 m, cua ra x = 0, phong phia tren ----------
#   0 cua so ba net layer 0 hai ben canh cua; 1 cua so hai net o hai mat tuong, layer CUA; 2 kinh giua hai net khung; 3 tuong to hatch co net chay giua be day (van la tuong);
#   4, 5, 6 hanh lang thong sanh, tren ranh co net truc layer TRUC COT, net dut layer TUONG, net TUONG trong block chen o layer dong bang: deu khong phai tuong;
#   7 phong co cua canh 900 va tam mot net rong 2,8 m; 8 phong A chi co cua sang phong B; 9 loi ra o 2,8 m tren tuong to hatch, canh ve khong cung, ben canh la tam kinh co dinh 2 m; 10 cum canh 3,6 m trong o 4,7 m;
#   11 cua ra co san coi, chua co nut; 12 nut co san cach cua 3,7 m; 13 o trong 4,9 m canh cua ra, mot net lien layer TUONG ke ngang;
#   14 mot vung gop hanh lang va phong, giua la vach kinh mot net; 15 cua ra hanh lang cung buc tuong voi tam kinh mot net nen doc thanh mot o kinh, phong con cua sang phong ben; 16 hai phong chi co cua sang nhau; 17 cua so hai canh 600; 18 cua ra sanh vay kinh mot net. Rieng btz_lon: gian 200 x 100 m hai cua ra, giua gian khong voi toi tu tuong.
function BtzX([int]$n, $ds) { foreach ($v in $ds) { , @((30000 * $n + $v[0]), $v[1]) } }
function BtzNha([int]$n, $dac) {
  $x = 30000 * $n
  (BtTuong 1 (BtzX $n @((0, 0), (20000, 0), (20000, 6000), (0, 6000))) ',"kin":true'), (BtO ($x + 100) 100 ($x + 19900) 1900), (BtTen 1 ($x + 15000) 1000 'HANH LANG'), (BtCua 1 $x 1000 1000 ($x - 2000) 1000 'trai')
  BtNgang 2000 @(foreach ($v in $dac) { , @(($x + $v[0]), ($x + $v[1])) })
}
function BtzNet([int]$n, $lop, $ys, $ds) { foreach ($v in $ds) { foreach ($y in $ys) { "{`"op`":`"net`",`"l`":`"$lop`",`"p`":$(BtP 1 (BtzX $n @(($v[0], $y), ($v[1], $y))))}" } } }
function BtzSanh([int]$n) {
  $x = 30000 * $n
  (BtTuong 1 (BtzX $n @((0, 0), (20000, 0), (20000, 10000), (0, 10000))) ',"kin":true'), (BtO ($x + 100) 100 ($x + 19900) 2000), (BtO ($x + 100) 2000 ($x + 19900) 9900), (BtTen 1 ($x + 9000) 1000 'HANH LANG'), (BtTen 1 ($x + 10000) 7000 'SANH'), (BtCua 1 $x 1400 1000 ($x - 2000) 1400 'trai')
}
function BtzPh([int]$n, $ten, $a, $b) { (BtPh $ten (30000 * $n + $a) (30000 * $n + $b)) }
$btzHo = @(@(7550, 9550), @(10450, 12450)); $btzDac = @(@(0, 7550), @(12450, 20000)); $btzKin = , @(0, 20000)
BtGhi 'btz_nen' ((BtzNha 0 $btzDac) + (BtzNet 0 '0' @(1900, 2000, 2100) $btzHo) + (BtzPh 0 'Z0' 100 19900) + (BtzNha 1 $btzDac) + (BtzNet 1 'CUA' @(1900, 2100) $btzHo) + (BtzPh 1 'Z1' 100 19900) +
  (BtzNha 2 $btzDac) + (BtzNet 2 'KHUNG NHOM' @(1900, 2100) $btzHo) + (BtzNet 2 'KINH' @(, 2000) $btzHo) + (BtzPh 2 'Z2' 100 19900) +
  (BtzNha 3 @(@(0, 9550), @(10450, 20000))) + (BtzNet 3 '0' @(, 2000) @(@(0, 9550), @(10450, 20000))) + (BtzPh 3 'Z3' 100 19900) +
  (BtzSanh 4) + (BtzNet 4 'TRUC COT' @(, 2000) @(, @(-1000, 21000))) + (BtzSanh 5) + (BtzSanh 6) +
  (BtzNha 7 @(@(0, 1050), @(1950, 4500), @(7300, 20000))) + (BtzNet 7 'CUA SO' @(, 2000) @(, @(4500, 7300))) + (BtzPh 7 'Z7' 100 19900) +
  (BtzNha 8 $btzKin) + (BtTuong 1 (BtzX 8 @((6000, 2000), (6000, 6000)))) + (BtCua 1 246000 4500 900 248000 4500 'trai') + (BtCua 1 252000 2000 900 252000 4000 'trai') + (BtzPh 8 'Z8' 100 5900) + (BtzPh 8 'Z8B' 6100 19900) +
  @((BtTuong 1 (BtzX 9 @((6800, 0), (9000, 0)))), (BtTuong 1 (BtzX 9 @((11000, 0), (14000, 0), (14000, 8000), (0, 8000), (0, 0), (4000, 0)))), (BtO 270100 100 283900 7900), (BtTen 1 277000 5000 'HOI TRUONG'), (BtTen 1 277000 -2500 'MAT BANG TANG 1'), '{"op":"net","l":"CUA","p":[[274000,0],[274000,-900]]}') + (BtzNet 9 'KINH' @(, 0) @(@(4900, 6800), @(9000, 11000))) +
  (BtzNha 10 @(@(0, 1500), @(6200, 20000))) + (BtzNet 10 'KINH' @(, 2000) @(, @(5100, 6200))) + (BtzPh 10 'Z10' 100 19900) +
  (BtzNha 11 $btzKin) + '{"op":"dat","ma":"BC_COI_DEN","p":[[330600,290]]}' + (BtzNha 12 $btzKin) + '{"op":"dat","ma":"BC_NUTAN","p":[[363750,300]]}' + (BtzNha 13 @(, @(5000, 20000))) + (BtzNet 13 'TUONG' @(, 2000) @(, @(100, 5000))) + (BtzPh 13 'Z13' 100 19900) +
  @((BtTuong 1 (BtzX 14 @((0, 0), (20000, 0), (20000, 6000), (0, 6000))) ',"kin":true'), (BtO 420100 100 439900 5900), (BtTen 1 435000 1000 'HANH LANG'), (BtCua 1 420000 1400 1000 418000 1400 'trai')) + (BtzNet 14 'KINH' @(, 2000) @(, @(100, 19900))) +
  (BtzNha 15 @(@(0, 3500), @(5500, 20000))) + (BtzNet 15 'KINH' @(, 2000) @(, @(3500, 5500))) + (BtCua 1 451500 2000 900 451500 4000 'trai') + (BtTuong 1 (BtzX 15 @((6000, 2000), (6000, 6000)))) + (BtCua 1 456000 4500 900 458000 4500 'trai') + (BtCua 1 462000 2000 900 462000 4000 'trai') + (BtzPh 15 'Z15' 100 5900) + (BtzPh 15 'Z15B' 6100 19900) +
  (BtzNha 16 $btzKin) + (BtTuong 1 (BtzX 16 @((6000, 2000), (6000, 6000)))) + (BtCua 1 486000 4500 900 488000 4500 'trai') + (BtzPh 16 'Z16' 100 5900) + (BtzPh 16 'Z16B' 6100 19900) +
  @((BtTuong 1 (BtzX 17 @((5200, 0), (12000, 0), (12000, 8000), (0, 8000), (0, 0), (4000, 0)))), (BtO 510100 100 521900 7900), (BtTen 1 516000 5000 'HOI TRUONG'), (BtTen 1 516000 -2500 'MAT BANG TANG 1'), (BtCua 1 510000 4000 1000 508000 4000 'trai')) +
  @((BtTuong 1 (BtzX 18 @((0, 0), (12000, 0), (12000, 8000), (0, 8000))) ',"kin":true'), (BtO 540100 100 551900 7900), (BtTen 1 546000 5000 'HOI TRUONG'), (BtTen 1 546000 -2500 'MAT BANG TANG 1'), (BtCua 1 540000 4000 1000 538000 4000 'trai'), (BtCua 1 552000 4000 1000 550000 4000 'trai'), (BtKinh 552100 0 558000 0), (BtKinh 558000 0 558000 8000), (BtKinh 558000 8000 552100 8000)) +
  @((BtTuong 1 @((0, -150000), (200000, -150000), (200000, -50000), (0, -50000)) ',"kin":true'), (BtO 100 -149900 199900 -50100), (BtTen 1 100000 -100000 'XUONG'), (BtCua 1 100000 -150000 1200 100000 -152000 'trai'), (BtCua 1 100000 -50000 1200 100000 -48000 'trai')))
function BtzTo([int]$n, $a, $b, $y = 1900) { $x = 30000 * $n; "(entmake '((0 . `"HATCH`") (100 . `"AcDbEntity`") (8 . `"TUONG`") (100 . `"AcDbHatch`") (10 0.0 0.0 0.0) (210 0.0 0.0 1.0) (2 . `"SOLID`") (70 . 1) (71 . 0) (91 . 1) (92 . 3) (72 . 0) (73 . 1) (93 . 4) (10 $($x + $a).0 $y.0 0.0) (10 $($x + $b).0 $y.0 0.0) (10 $($x + $b).0 $($y + 200).0 0.0) (10 $($x + $a).0 $($y + 200).0 0.0) (97 . 0) (75 . 0) (76 . 1) (98 . 1) (10 0.0 0.0 0.0)))" }
$btzRoi = @(foreach ($n in 0..3) { BtCanhRoi (30000 * $n + 9550) 2000 900 0 1 }) + @(BtCanhRoi 211050 2000 900 0 1) + @(BtCanhRoi 301500 2000 900 0 1) + @(BtCanhRoi 303300 2000 900 180 -1) + @(BtCanhRoi 303300 2000 900 0 1) + @(BtCanhRoi 305100 2000 900 180 -1) + @(BtCanhRoi 514000 0 600 0 -1) + @(BtCanhRoi 515200 0 600 180 1) + @((BtzTo 3 0 9550), (BtzTo 3 10450 20000), (BtzTo 9 0 4000 -100), (BtzTo 9 6800 9000 -100), (BtzTo 9 11000 14000 -100),
  "(entmake '((0 . `"LTYPE`") (100 . `"AcDbSymbolTableRecord`") (100 . `"AcDbLinetypeTableRecord`") (2 . `"NETDUT`") (70 . 0) (3 . `"- -`") (72 . 65) (73 . 2) (40 . 300.0) (49 . 200.0) (74 . 0) (49 . -100.0) (74 . 0)))",
  "(entmake '((0 . `"LINE`") (8 . `"TUONG`") (6 . `"NETDUT`") (10 149000.0 2000.0 0.0) (11 171000.0 2000.0 0.0)))",
  "(entmake '((0 . `"LAYER`") (100 . `"AcDbSymbolTableRecord`") (100 . `"AcDbLayerTableRecord`") (2 . `"PA CU`") (70 . 1) (62 . 7) (6 . `"Continuous`")))",
  "(progn (entmake '((0 . `"BLOCK`") (2 . `"PA_CU`") (70 . 0) (10 0.0 0.0 0.0))) (entmake '((0 . `"LINE`") (8 . `"TUONG`") (10 0.0 0.0 0.0) (11 19800.0 0.0 0.0))) (entmake '((0 . `"ENDBLK`"))) (entmake '((0 . `"INSERT`") (8 . `"PA CU`") (2 . `"PA_CU`") (10 180100.0 2000.0 0.0))))")
function BtzHop([int]$n) { $x = 30000 * $n; @(($x - 2000), -3000, ($x + 21500), 11500) }
$btzVe = @(foreach ($n in 0..16) { BtOp 'chuong_nut_den' 1 (BtzHop $n) ",`"loi_ra`":[[$(30000 * $n + $(if ($n -eq 9) { 5400 } else { 0 })),$(if ($n -in 4, 5, 6, 14) { 1400 } elseif ($n -eq 9) { 0 } else { 1000 })]]" })
BtGhi 'btz_b1' @(foreach ($n in 9, 17, 18) { BtOp 'chuong_nut_den' 1 (BtzHop $n) }); BtGhi 'btz_ve' $btzVe; BtGhi 'btz_lai' $btzVe
$btzLon = BtOp 'chuong_nut_den' 1 @(-3000, -153000, 203000, -47000) ',"loi_ra":[[100000,-150000],[100000,-50000]]'; BtGhi 'btz_lon' @(, $btzLon); BtGhi 'btz_lon2' @(, $btzLon)
BtAnh 'btz_anh1' @(-1500, -500, 111500, 6500) 3000
[void](ChayKb 'btz' (@('PCCC_SPEC', "$T\btz_nen.json") + $btzRoi + @('btz_b1', 'btz_ve', 'btz_lai', 'btz_lon', 'btz_lon2', 'btz_anh1' | ForEach-Object { 'PCCC_SPEC'; "$T\$_.json" })))

# ---------- nha W (btw): cach nhau 30 m nhu nha Z. Nha 1 toi 4: sanh 12 x 8 m, cua ra o tuong duoi x = 3500, ben trai cua la kinh, ben phai co tuong toi x = 4400 ----------
#   0 cua so hai net, layer KINH cua xref ten co chu PCCC; 1, 2 ve thang net roi tu x = 4400, layer NET THAY cua xref ten co chu TUONG, COT; vung 1 chua thang ra, vung 2 trum ca thang;
#   3, 4 o thong tang x 4400..9000, y toi 3000: lan can hai net layer A-FLOR-HRAL, vung chua o do ra; lan can mot net, vung trum ca o;
#   5, 6 van phong 144 m2, goc x > 12000, y < 3500 la phong kinh mot net khong cua; nha 6 co san mot nut trong phong kinh; 7 hai loi ra cach 3,6 m, giua la vach kinh mot net;
#   8 phong chi co dau bao dia chi co san den o cua minh, cua phong dau bao thuong o ke ben; 9 mat kinh mot net co canh 900, dau kia la bon cay ve cung 1/4 layer 0
function BtwNet([int]$n, $lop, $ds) { "{`"op`":`"net`",`"l`":`"$lop`",`"p`":$(BtP 1 (BtzX $n $ds))}" }
function BtwSanh([int]$n, $vung) {
  $x = 30000 * $n
  (BtTuong 1 (BtzX $n @((3000, 0), (12000, 0), (12000, 8000), (0, 8000), (0, 0), (100, 0)))), (BtKinh ($x + 100) 0 ($x + 3000) 0), (BtCua 1 ($x + 3500) 0 900 ($x + 3500) -2000 'trai'), (BtKin (BtzX $n $vung)), (BtTen 1 ($x + 8000) 5000 'SANH')
}
function BtwVp([int]$n) {
  $x = 30000 * $n
  (BtTuong 1 (BtzX $n @((0, 0), (16000, 0), (16000, 9000), (0, 9000))) ',"kin":true'), (BtO ($x + 100) 100 ($x + 15900) 8900), (BtTen 1 ($x + 6000) 5000 'VAN PHONG'), (BtCua 1 $x 7000 1000 ($x - 2000) 7000 'trai'), (BtwNet $n 'KINH' @((12000, 100), (12000, 3500), (15900, 3500)))
}
$btwCa = @((100, 100), (11900, 100), (11900, 7900), (100, 7900))
BtGhi 'btw_nen' ((BtzNha 0 $btzDac) + (BtzNet 0 'NEN PCCC$0$KINH' @(1900, 2100) $btzHo) + (BtzPh 0 'W0' 100 19900) +
  (BtwSanh 1 @((100, 100), (4400, 100), (4400, 1300), (6640, 1300), (6640, 100), (11900, 100), (11900, 7900), (100, 7900))) + (BtwSanh 2 $btwCa) + @(foreach ($i in 0..8) { $u = 4400 + 280 * $i; BtwNet 1 'MB TUONG T1$0$NET THAY' @(($u, 100), ($u, 1300)); BtwNet 2 'MB COT T1$0$NET THAY' @(($u, 100), ($u, 1300)) }) +
  (BtwSanh 3 @((100, 100), (4400, 100), (4400, 3000), (9000, 3000), (9000, 100), (11900, 100), (11900, 7900), (100, 7900))) + @(foreach ($u in 0, 100) { BtwNet 3 'A-FLOR-HRAL' @(((4400 + $u), 100), ((4400 + $u), (3000 - $u)), ((9000 - $u), (3000 - $u)), ((9000 - $u), 100)) }) +
  (BtwSanh 4 $btwCa) + (BtwNet 4 'LAN CAN' @((4400, 100), (4400, 3000), (9000, 3000), (9000, 100))) + (BtwVp 5) + (BtwVp 6) + '{"op":"dat","ma":"BC_NUTAN","p":[[193000,300]]}' +
  @((BtTuong 1 (BtzX 7 @((0, 0), (11000, 0), (11000, 8000), (0, 8000))) ',"kin":true'), (BtO 210100 100 220900 7900), (BtTen 1 212500 5000 'PHONG KHAM'), (BtCua 1 213800 0 900 213800 -2000 'trai'), (BtCua 1 217400 0 900 217400 -2000 'phai'), (BtwNet 7 'KINH' @((5600, 100), (5600, 7900)))) +
  (BtzNha 8 $btzKin) + @((BtTuong 1 (BtzX 8 @((8000, 2000), (8000, 6000)))), (BtCua 1 247200 2000 900 247200 4000 'trai'), (BtCua 1 248800 2000 900 248800 4000 'phai'), (BtO 240100 2100 247900 5900), (BtTen 1 244000 5200 'KHO W8'), '{"op":"dat","ma":"BC_KHOI_DC","p":[[244000,4200]]}', '{"op":"dat","ma":"BC_CHI_THI","p":[[247930,1740]]}') + (BtzPh 8 'W8B' 8100 19900) +
  (BtzNha 9 @(@(0, 1000), @(6500, 20000))) + (BtzNet 9 'KINH' @(, 2000) @(@(1000, 1500), @(2400, 6500))) + (BtzPh 9 'W9' 100 19900))
$btwRoi = @(BtCanhRoi 9550 2000 900 0 1) + @(BtCanhRoi 271500 2000 900 0 1) + "(entmake '((0 . `"ARC`") (8 . `"0`") (10 276500.0 2100.0 0.0) (40 . 1000.0) (50 . 1.570796327) (51 . 3.141592654)))"
$btwRa = @{ 5 = '[150000,7000]'; 6 = '[180000,7000]'; 7 = '[213800,0],[217400,0]' }; foreach ($n in 1..4) { $btwRa[$n] = "[$(30000 * $n + 3500),0]" }; foreach ($n in 0, 8, 9) { $btwRa[$n] = "[$(30000 * $n),1000]" }
$btwVe = @(foreach ($n in 0..9) { BtOp 'chuong_nut_den' 1 (BtzHop $n) ",`"loi_ra`":[$($btwRa[$n])]" }); BtGhi 'btw_ve' $btwVe; BtGhi 'btw_lai' $btwVe; BtAnh 'btw_anh' @(28000, -1000, 222000, 9500) 4000
[void](ChayKb 'btw' (@('PCCC_SPEC', "$T\btw_nen.json") + $btwRoi + @('btw_ve', 'btw_lai', 'btw_anh' | ForEach-Object { 'PCCC_SPEC'; "$T\$_.json" })))

# ---------- kiem ----------
function BtDo($kq, $i, $ma) { @($kq.doc[$i].dat | Where-Object { $_.ma -eq $ma -and -not $_.co_san }) }
# Dung $so cai, moi cai trung mot dong (x, y, goc) trong $cho, sai so $sai.
function BtDung($ds, $cho, $sai) {
  $ds = @($ds | Where-Object { $_ }); if ($ds.Count -ne $cho.Count) { return $false }
  foreach ($v in $cho) { if (-not @($ds | Where-Object { [Math]::Abs($_.p[0] - $v[0]) -le $sai -and [Math]::Abs($_.p[1] - $v[1]) -le $sai -and [Math]::Abs($_.goc - $v[2]) -lt 0.1 })) { return $false } }
  $true
}
function BtIn($ds) { ($ds | ForEach-Object { "$($_.p -join ',')/$($_.goc)" }) -join ' ' }
# Hop net [x0, y0, x1, y1] cua tung ky hieu quanh diem chen, do tu block that: ve lai ky hieu thi ca thu van dung.
$btCo = @{}; foreach ($v in (DocKq 'btr_co').doc[0].ds) { $btCo[$v.ten] = @(($v.hop[0] - $v.p[0]), ($v.hop[1] - $v.p[1]), ($v.hop[2] - $v.p[0]), ($v.hop[3] - $v.p[1])) }
function BtHopDat($d, $k = 1) {
  $h = $btCo[$d.ma]; $g = $d.goc * [Math]::PI / 180; $x = @(); $y = @()
  foreach ($a in $h[0], $h[2]) { foreach ($b in $h[1], $h[3]) { $x += $d.p[0] + $k * ($a * [Math]::Cos($g) - $b * [Math]::Sin($g)); $y += $d.p[1] + $k * ($a * [Math]::Sin($g) + $b * [Math]::Cos($g)) } }
  ($x | Measure-Object -Minimum).Minimum; ($y | Measure-Object -Minimum).Minimum; ($x | Measure-Object -Maximum).Maximum; ($y | Measure-Object -Maximum).Maximum
}
# Canh so $i (0 trai, 1 duoi, 2 phai, 3 tren) cua ky hieu cham mat tuong $mat, lung tua tuong do.
function BtCham($d, $i, $mat, $k = 1) { [Math]::Abs((BtHopDat $d $k)[$i] - $mat) -le 3 * $k -and [Math]::Abs((($d.goc - (-90, 0, 90, 180)[$i]) % 360)) -lt 0.2 }
function BtTrong($v, $a, $b) { $v -ge $a -and $v -le $b }
$bKv = DocKq 'btr_khong_vung'; $b1 = DocKq 'btr_b1'; $bSai = DocKq 'btr_sai'; $bCn = DocKq 'btr_cn'; $bEx = DocKq 'btr_ex'; $bLai = DocKq 'btr_lai'
Kiem ($bKv.ve -eq 0 -and $bKv.loi.Count -eq 4 -and @($bKv.loi[0..2] | Where-Object { $_.ly_do -match 'PCCC_VUNG.*rai_phong' }).Count -eq 3 -and $bKv.loi[3].ly_do -match 'hop') 'bo_tri: chua co vung / thieu hop bao loi, khong tu ve vung'
$ra = $b1.doc[0].loi_ra; $ph = $b1.doc[0].phong
Kiem ($b1.ve -eq 0 -and $b1.loi.Count -eq 0 -and $ra.Count -eq 2 -and @($ra | Where-Object { $_.chac -and $_.p[1] -eq 6000 -and $_.p[0] -in 4000, 34000 }).Count -eq 2) 'bo_tri buoc 1: khong ve gi, hai cua buong thang la loi ra chac chan'
Kiem ($ph.Count -eq 12 -and ($ph | Where-Object ten -eq 'PHONG HAT 2').can_chuong -and -not ($ph | Where-Object ten -eq 'KHO 4').can_chuong -and ($ph | Where-Object ten -eq 'PHONG HOP 1').dau_bao -eq 2) 'bo_tri buoc 1: 12 phong kin co cua, phong hat can chuong, dem dung dau bao'
Kiem (@($b1.doc[1..3] | ForEach-Object { @($_.loi_ra | Where-Object { $_.chac }).Count }) -join ',' -eq '2,2,1') 'bo_tri buoc 1: cua ra ngoai nha cua hanh lang chu L, phong lon, hanh lang cut'
$rk = @($b1.doc[4].loi_ra); $wc = @($rk | Where-Object { $_.p[0] -eq 504500 }); $th = @($rk | Where-Object { $_.p[0] -eq 511500 })
Kiem ($rk.Count -eq 3 -and @($rk | Where-Object { $_.chac }).Count -eq 1 -and $wc.Count -eq 1 -and $wc[0].loai -match '^ch' -and $wc[0].ly_do -match '"WC"' -and $th.Count -eq 1 -and $th[0].loai -match '^bu' -and -not $th[0].chac) "bo_tri buoc 1: cua sang buong chua co vung bao chu WC, bac thang nhin thay ($(($rk | ForEach-Object { "$($_.p -join ',') $($_.chac)" }) -join '; '))"
$kk = (DocKq 'btr_k').doc[0]
Kiem (@($kk.dat | Where-Object { $_.ma -eq 'DEN_EXIT' }).Count -eq 1 -and @($kk.dat | Where-Object { $_.ma -eq 'DEN_EXIT_HUONG' }).Count -eq 0 -and @($kk.canh_bao | Where-Object { $_ -match 'HANH LANG 2.*loi_ra' }).Count -eq 1) 'den_exit: hanh lang khong noi toi loi ra nao thi canh bao, khong dat bien sai huong'
Kiem ($bSai.ve -eq 0 -and $bSai.loi.Count -eq 5 -and $bSai.loi[4].ly_do -match 'DAY_SAI' -and $bSai.loi[0].ly_do -match '19000,6000.*4000,6000' -and $bSai.loi[1].ly_do -match '90000,0.*hop' -and $bSai.loi[2].ly_do -match 'BC_TOHOP_DC' -and $bSai.loi[3].ly_do -match 'den') 'bo_tri: loi_ra khong trung cua, ngoai hop, sai ma nut, den thieu goc chum, sai ma day deu bao loi, khong ve gi'
# Lung ky hieu cham mat tuong, giua ky hieu cach cua khong qua 1 m (sat_cua), coi cung tuong, cach nut 50 mm.
$nut = BtDo $bCn 0 'BC_NUTAN'; $coi = BtDo $bCn 0 'BC_COI_DEN'
$nut = @($nut | Sort-Object { $_.p[0] }); $coi = @($coi | Sort-Object { $_.p[0] })
Kiem ($nut.Count -eq 2 -and $coi.Count -eq 2 -and @($nut + $coi | Where-Object { -not (BtCham $_ 3 6900) }).Count -eq 0 -and (BtTrong $nut[0].p[0] 4100 5000) -and (BtTrong $nut[1].p[0] 33000 33900) -and
  [Math]::Abs((BtHopDat $coi[0])[0] - (BtHopDat $nut[0])[2] - 50) -le 3 -and [Math]::Abs((BtHopDat $nut[1])[0] - (BtHopDat $coi[1])[2] - 50) -le 3) "chuong_nut_den: hanh lang hai buong thang, moi loi ra mot nut + coi sat nhau tren tuong ($(BtIn $nut) | $(BtIn $coi))"
$nut = BtDo $bCn 1 'BC_NUTAN'
Kiem ($nut.Count -eq 2 -and @($nut | Where-Object { (BtCham $_ 2 101900) -and (BtTrong $_.p[1] 100 1000) }).Count -eq 1 -and @($nut | Where-Object { (BtCham $_ 3 19900) -and (BtTrong $_.p[0] 121000 121900) }).Count -eq 1) "chuong_nut_den: hanh lang chu L, nut xoay theo tuong ($(BtIn $nut))"
$nut = BtDo $bCn 2 'BC_NUTAN'
Kiem ($nut.Count -eq 2 -and @($nut | Where-Object { (BtCham $_ 1 100) -and [Math]::Abs([Math]::Min([Math]::Abs($_.p[0] - 204000), [Math]::Abs($_.p[0] - 216000)) - 1300) -le 30 }).Count -eq 2) "chuong_nut_den: phong lon hai cua, giua nut cach mep cua 0,5 m ($(BtIn $nut))"
$nut = @(BtDo $bCn 3 'BC_NUTAN' | Sort-Object { $_.p[0] })
Kiem ($nut.Count -eq 2 -and $nut[1].p[0] - $nut[0].p[0] -le 45000 -and 369900 - $nut[1].p[0] -le 45000 -and @(BtDo $bCn 3 'BC_COI_DEN').Count -eq 2) "chuong_nut_den: hanh lang 70 m them dung mot nut, khong cho nao qua 45 m ($(BtIn $nut))"
$nut = @(BtDo $bCn 4 'BC_NUTAN')
Kiem ($nut.Count -eq 1 -and [Math]::Abs([Math]::Abs($nut[0].p[0] - 410000) - 800) -le 150 -and 13900 - $nut[0].p[1] -gt 0 -and 13900 - $nut[0].p[1] -le 1000) "chuong_nut_den: hanh lang chu T mot loi ra mot nut, phong lon van trong 45 m ($(BtIn (BtDo $bCn 4 'BC_NUTAN')))"
$ch = @(BtDo $bCn 0 'BC_CHUONG')
Kiem ($ch.Count -eq 1 -and $ch[0].p[0] -gt 9100 -and $ch[0].p[0] -lt 11050 -and (BtCham $ch[0] 1 7100)) "chuong_nut_den: chi phong hat co chuong, trong phong, phia khong bi canh cua che ($(BtIn $ch))"
$den = BtDo $bCn 0 'BC_CHI_THI'; $daiTia = 0
foreach ($v in $btDau) { $g = $den | Where-Object { ($_.p[1] -lt 6000) -eq ($v[1] -lt 6000) } | Sort-Object { [Math]::Abs($_.p[0] - $v[0]) } | Select-Object -First 1; $daiTia += [Math]::Sqrt([Math]::Pow($g.p[0] - $v[0], 2) + [Math]::Pow($g.p[1] - $v[1], 2)) }
Kiem ($den.Count -eq 7 -and @($den | Where-Object { (BtCham $_ 1 5100) -or (BtCham $_ 3 6900) }).Count -eq 7 -and $bCn.doc[0].tia -eq 8 -and [Math]::Abs($bEx.dem.DAY_BC - $daiTia / 1000) -lt 0.02) "chuong_nut_den: 7 den bao phong tren tuong hanh lang, 8 net thang toi tung dau bao ($($bEx.dem.DAY_BC) m, tinh $([Math]::Round($daiTia / 1000, 2)))"
# EXIT co chu: giu goc doc xuoi (90 chu khong -90), mat tuong la canh trai hoac phai cua hop
function BtMep($d, $i, $mat, $k = 1) { [Math]::Abs((BtHopDat $d $k)[$i] - $mat) -le 3 * $k }
$ex = @(BtDo $bEx 0 'DEN_EXIT' | Sort-Object { $_.p[0] }); $hg = @(BtDo $bEx 0 'DEN_EXIT_HUONG')
Kiem ($ex.Count -eq 2 -and (BtMep $ex[0] 0 4100) -and (BtMep $ex[1] 2 33900) -and @($ex | Where-Object { $_.p[1] -eq 6000 -and $_.goc -eq 90 }).Count -eq 2 -and $hg.Count -eq 1 -and (BtMep $hg[0] 1 5100) -and $hg[0].goc -eq 0 -and [Math]::Abs($hg[0].p[0] - 19000) -le 300 -and @(BtDo $bEx 0 'DEN_SO_DO').Count -eq 2) "den_exit: EXIT giua hai cua thang, sat tuong; 30 m giua hai bien thi them mot bien o giua; so do canh moi loi ra"
$em = @(BtDo $bEx 0 'DEN_SUCO' | Sort-Object { $_.p[0] }); $xa = 0; for ($i = 1; $i -lt $em.Count; $i++) { $xa = [Math]::Max($xa, $em[$i].p[0] - $em[$i - 1].p[0]) }
Kiem ($em.Count -eq 5 -and $xa -le 8400 -and @($bEx.doc[0].canh_bao | Where-Object { $_ -match '5\.1\.2' }).Count -eq 1) "den_exit: den su co canh EXIT va doc hanh lang buoc 8 m, canh bao chua tinh do roi (xa nhat $xa)"
$hg = BtDo $bEx 3 'DEN_EXIT_HUONG' | Sort-Object { $_.p[0] }
$hg = @($hg); $xa = [Math]::Max($hg[0].p[0] - 300300, 369900 - $hg[-1].p[0]); for ($i = 1; $i -lt $hg.Count; $i++) { $xa = [Math]::Max($xa, $hg[$i].p[0] - $hg[$i - 1].p[0]) }
Kiem ($hg.Count -in 2, 3 -and $xa -le 25000) "den_exit: hanh lang 70 m hai hoac ba bien chi huong, khong khoang nao qua 25 m ($(BtIn $hg))"
$ex = @(BtDo $bEx 2 'DEN_EXIT'); $exT = @(BtDo $bEx 4 'DEN_EXIT')
Kiem ($ex.Count -eq 2 -and @($ex | Where-Object { $_.p[0] -in 204000, 216000 -and $_.goc -eq 0 -and (BtMep $_ 1 100) }).Count -eq 2 -and $exT.Count -eq 3 -and @($exT | Where-Object { $_.goc -eq 0 -and (($_.p[0] -eq 410000 -and (BtMep $_ 3 13900)) -or ($_.p[0] -in 404000, 416000 -and (BtMep $_ 3 -100))) }).Count -eq 3) 'den_exit: phong hai loi ra co EXIT o moi cua, phia trong phong'
# Ma trong thuoc tinh van la DEN_EXIT_HUONG; bien the theo phia loi ra; mui ten lat, chu khong lat.
$kh = @(Get-Content "$T\btr_khoi.txt" -ErrorAction SilentlyContinue)
function BtKh($mau) { @($kh | Where-Object { $_ -match $mau }).Count }
# Bien mot huong {x, y, mui ten x, mui ten y}. Chu T: moi nhanh thanh ngang mot bien, mui ve phia than. Hanh lang cut: mui ve cua x = 300000.
# Chu L: mot bien quanh goc, tren nhanh doc thi chi xuong cua day, tren nhanh ngang qua goc thi chi sang cua phai (gan hon).
$btMui = @($kh | Where-Object { $_ -match '^CHEN DEN_EXIT_HUONG(_TRAI)? ' } | ForEach-Object { $v = $_ -split ' '; $s = if ($v[1] -match '_TRAI$') { -1 } else { 1 }; $g = [double]$v[4] * [Math]::PI / 180; , @([double]$v[2], [double]$v[3], ($s * [Math]::Cos($g)), ($s * [Math]::Sin($g))) })
$btL = @($btMui | Where-Object { $_[0] -lt 200000 }); $btD = @($btMui | Where-Object { $_[0] -gt 300000 -and $_[0] -lt 400000 }); $btT = @($btMui | Where-Object { $_[0] -gt 400000 })
Kiem ((BtKh '^CHEN ') -eq $btMui.Count + 1 -and (BtKh '^CHEN .* DEN_EXIT_HUONG$') -eq $btMui.Count + 1 -and $bEx.dem.DEN_EXIT_HUONG -eq $btMui.Count + 1 -and (BtKh '^CHEN DEN_EXIT_HUONG_HAI (18|19)\d{3} 5220 0 ') -eq 1 -and
  $btD.Count -eq $hg.Count -and @($btD | Where-Object { $_[2] -gt -0.99 }).Count -eq 0 -and $btL.Count -eq 1 -and $(if ($btL[0][0] -lt 102000) { $btL[0][3] -lt -0.99 } else { $btL[0][2] -gt 0.99 }) -and
  $btT.Count -eq 2 -and @($btT | Where-Object { $_[0] -lt 410000 }).Count -eq 1 -and @($btT | Where-Object { $_[1] -gt 2000 -or ($_[0] - 410000) * $_[2] -ge 0 }).Count -eq 0) "den_exit: mui ten chi dung phia loi ra gan, deu dem la DEN_EXIT_HUONG ($(($kh | Where-Object { $_ -match '^CHEN' }) -join '; '))"
Kiem ((BtKh '^TEN DEN_EXIT_HUONG_TRAI -\d') -ge 1 -and (BtKh '^TEN DEN_EXIT_HUONG_TRAI \d') -eq 0 -and (BtKh '^TEN DEN_EXIT_HUONG_HAI -\d') -ge 1 -and (BtKh '^TEN DEN_EXIT_HUONG_HAI \d') -ge 1 -and (BtKh '^CHU DEN_EXIT_HUONG_(TRAI|HAI) \d+ 1$') -eq 2) "den_exit: bien the TRAI, HAI doi mui ten, chu giu chieu ($(($kh | Where-Object { $_ -match '^(TEN|CHU)' }) -join '; '))"
$de = 0; foreach ($i in 0..4) { $moi = @($bCn.doc[$i].dat) + @($bEx.doc[$i].dat); foreach ($a in 0..($moi.Count - 1)) { foreach ($b in 0..($moi.Count - 1)) { if ($a -lt $b -and [Math]::Sqrt([Math]::Pow($moi[$a].p[0] - $moi[$b].p[0], 2) + [Math]::Pow($moi[$a].p[1] - $moi[$b].p[1], 2)) -lt 400) { $de++ } } } }
Kiem ($de -eq 0) "bo_tri: khong cap thiet bi nao de nhau ($de cap)"
Kiem ($bLai.ve -eq 0 -and $bLai.loi.Count -eq 0 -and ($bLai.dem | ConvertTo-Json -Compress) -eq ($bEx.dem | ConvertTo-Json -Compress) -and $bLai.doc[0].co_san -eq 12) 'bo_tri: goi lai ca hai thao tac khong ve them gi'

# ---------- nha G, R, S, K: cua kho ----------
$b2 = DocKq 'btr_cn2'; $den = @(BtDo $b2 0 'BC_CHI_THI'); $bao = @($b2.doc[0].canh_bao)
# Canh bao cua thiet bi $d ghi dung khoang cach tu chan ky hieu (tren mat tuong y = $yc) toi canh cua $a..$b, lech khong qua 20 mm
function BtBaoXa($bao, $d, $a, $b, $yc) {
  foreach ($v in $bao) { if ($v -match ('^' + $d.ma + ' \[' + ($d.p -join ',') + '\].*c.ch (\d+(,\d+)?) m ')) { return [Math]::Abs([double]($Matches[1] -replace ',', '.') * 1000 - [Math]::Max($a - $d.p[0], $d.p[0] - $b)) -le 20 } }
  $false
}
function BtDen($ten) { @($den | Where-Object { $_.ly_do -match $ten }) }
# Giua ky hieu toi o cua $a..$b tren duong y = $yc.
function BtToiCua($d, $a, $b, $yc) { $dx = [Math]::Max(0, [Math]::Max($a - $d.p[0], $d.p[0] - $b)); [Math]::Sqrt($dx * $dx + ($d.p[1] - $yc) * ($d.p[1] - $yc)) }
Kiem ($b2.loi.Count -eq 0 -and @(BtDo $b2 0 'BC_NUTAN_DC').Count -eq 1 -and @(BtDo $b2 0 'BC_NUTAN').Count -eq 0 -and @(BtDo $b2 0 'BC_CHUONG_DC').Count -eq 1) "chuong_nut_den: tang co dau bao dia chi, khong khai ma thi nut cung dia chi ($($b2.loi.ly_do))"
Kiem ($den.Count -eq 3 -and @(BtDen 'VAN PHONG 2').Count -eq 0 -and @($bao | Where-Object { $_ -match '^1 .*5\.8\.2\.4\.3 e' }).Count -eq 1) "den bao phong xet tung phong: phong dau bao thuong co den, phong dau bao dia chi thi khong ($(BtIn $den))"
Kiem (@(BtDen 'QUAY 5').Count -eq 0 -and @($bao | Where-Object { $_ -match '^QUAY 5.*5\.8\.2\.4\.3 a' }).Count -eq 1) "den bao phong: quay khong vach voi hanh lang, chi co cua cua phong ben, thi khong dat den trong phong ben ($(BtIn $den))"
$dd = @(BtDen 'PHONG HOP 1')
Kiem ($dd.Count -eq 1 -and (BtCham $dd[0] 3 1900) -and (BtToiCua $dd[0] 601550 602450 2000) -le 1000 -and @($bao | Where-Object { $_ -match "BC_CHI_THI \[$($dd[0].p -join ',')\].*`"GC`"" }).Count -eq 1) "den bao phong: canh cua day chu thi de len chu kem canh bao, khong doi ra xa ($(BtIn $dd))"
# Kinh (layer KINH) chan duong nhung khong gan duoc thiet bi: den sang mang tuong dac gan nhat, canh bao khoang cach tinh tu CANH cua
$dd = @(BtDen 'KE TOAN 3')
Kiem ($dd.Count -eq 1 -and (BtCham $dd[0] 3 1900) -and ($dd[0].p[0] -lt 608100 -or $dd[0].p[0] -gt 611900) -and (BtBaoXa $bao $dd[0] 609500 610400 1900)) "den bao phong: cua giua vach kinh, canh ve roi: den o tuong dac gan nhat, canh bao dung khoang cach toi canh cua ($(BtIn $dd) $(($bao | Where-Object { $_ -match 'KE TOAN' }) -join '; '))"
$ch = @(BtDo $b2 0 'BC_CHUONG_DC')
Kiem ($ch.Count -eq 1 -and (BtCham $ch[0] 1 2100) -and (BtTrong ([Math]::Abs($ch[0].p[0] - 614000)) 1200 1600)) "chuong phong hat cua hai canh: ngoai tam canh mo ca hai ben, van trong 1 m ($(BtIn $ch))"
# Phong xoay 30 do: dua ve truc cua phong roi kiem nhu phong thang
$nut = @(BtDo $b2 1 'BC_NUTAN'); $rX = [Math]::PI / 6
$nx = @($nut | ForEach-Object { [pscustomobject]@{ ma = $_.ma; goc = $_.goc - 30; p = @((($_.p[0] - 700000) * [Math]::Cos($rX) + $_.p[1] * [Math]::Sin($rX)), ($_.p[1] * [Math]::Cos($rX) - ($_.p[0] - 700000) * [Math]::Sin($rX))) } })
Kiem ($nx.Count -eq 1 -and (BtCham $nx[0] 1 100) -and (BtTrong ([Math]::Abs($nx[0].p[0] - 6000) - 500) 450 550) -and @(BtDo $b2 1 'BC_COI_DEN').Count -eq 1) "chuong_nut_den: phong xoay 30 do, nut ap tuong xien, cach cua 0,5 m ($(BtIn $nut))"
$nut = @(BtDo $b2 2 'BC_NUTAN' | Where-Object { $_.can_cu -match '5\.10\.1' })
Kiem ($nut.Count -eq 1 -and (BtCham $nut[0] 1 100) -and $nut[0].p[0] -gt 806000 -and (BtToiCua $nut[0] 806550 807450 0) -le 1000 -and @($b2.doc[2].canh_bao | Where-Object { $_ -match '^l.+ra .*\[802500,0\]' }).Count -eq 0) "chuong_nut_den: loi ra dau giua vach kinh khong gan nut len kinh, loi ra ke ben trong 5 m van duoc dat nut ($(BtIn $nut))"
# Hanh lang 2 khong thong voi loi ra: nguoi o do khong toi duoc nut ben kia nen phai co nut rieng (5.10.3), va khong con cau "chua kiem duoc khoang cach"
$toh = @(BtDo $b2 3 'BC_TOHOP_DC')
Kiem ($toh.Count -eq 2 -and @($toh | Where-Object { $_.can_cu -match '5\.10\.1' -and $_.p[1] -gt 0 }).Count -eq 1 -and @($toh | Where-Object { $_.can_cu -match '5\.10\.3' -and $_.p[1] -lt 0 }).Count -eq 1 -and
  @($b2.doc[3].dat | Where-Object { $_.ma -match '^BC_(NUTAN|COI|CHUONG)' }).Count -eq 0 -and @($b2.doc[3].canh_bao | Where-Object { $_ -match 'kho.ng c.ch gi' }).Count -eq 0) "chuong_nut_den: BC_TOHOP_DC thay ca nut va coi, hanh lang tach roi co mot khoi rieng ($(BtIn $toh))"

$mC = DocKq 'btm_cn'; $mE = DocKq 'btm_ex'
# BC_TOHOP la khoi hinh khong chu: lung tua tuong nhu nut va coi, goc 180 o tuong tren (chi ky hieu co chu moi lat cho doc xuoi)
$toh = @(BtDo $mC 0 'BC_TOHOP' | Sort-Object { $_.p[0] })
Kiem ($toh.Count -eq 2 -and @($toh | Where-Object { BtCham $_ 3 6.9 0.001 }).Count -eq 2 -and (BtTrong $toh[0].p[0] 4.1 5) -and (BtTrong $toh[1].p[0] 33 33.9) -and @(BtDo $mC 0 'BC_COI_DEN').Count -eq 0) "ban ve met, BC_TOHOP: mot khoi thay nut va coi ($(BtIn $toh))"
$ch = BtDo $mC 0 'BC_CHUONG_DC'; $ch3 = $ch | Where-Object { $_.ly_do -match 'PHONG HOP 3' }
Kiem ($ch.Count -eq 11 -and -not ($ch | Where-Object { $_.ly_do -match 'KHO' }) -and $ch3.p[0] -gt 16.95 -and @($ch | Where-Object { $_.p[0] % 5 -gt 1 }).Count -eq 1) "ban ve met, chuong_phong true: 11 phong tru kho, ban le ben trai thi chuong ben phai ($(BtIn $ch3))"
Kiem (@(BtDo $mC 0 'BC_CHI_THI').Count -eq 0 -and @($mC.doc[0].canh_bao | Where-Object { $_ -match '5\.8\.2\.4\.3 e' }).Count -eq 1 -and @(BtDo $mC 1 'BC_CHI_THI').Count -eq 7 -and $mC.doc[1].co_san -eq 2) 'he dia chi: khong dat den bao phong, den_phong true thi dat 7; to hop co san giu nguyen'
Kiem (@(BtDo $mE 0 'DEN_EXIT').Count -eq 14 -and (BtDung (BtDo $mE 0 'DEN_EXIT_HUONG') @(, @(19, 5.22, 0)) 0.3)) "ban ve met, moi_phong: 14 EXIT; bien trong phong khong thay bien chi huong hanh lang ($(BtIn (BtDo $mE 0 'DEN_EXIT_HUONG')))"
$em = @(BtDo $mE 0 'DEN_SUCO' | Where-Object { $_.can_cu -match '5\.1\.2' })
Kiem ($em.Count -ge 1 -and $em.Count -lt 8 -and @($em | Where-Object { -not ((BtMep $_ 1 5.1 0.001) -or (BtMep $_ 3 6.9 0.001)) }).Count -eq 0) "ban ve met, co thong so den: $($em.Count) den su co hanh lang theo do roi, sat tuong"
# ---------- nha V ----------
$bx = DocKq 'btx_ve'; $bxL = DocKq 'btx_lai'; $bao = @($bx.doc[0].canh_bao); $den = @(BtDo $bx 0 'BC_CHI_THI')
# Den moi cua phong so $n dung mot cai, cham mat tuong y = 1900; tra ve khoang cach toi canh cua, -1 = khong co hoac khong cham tuong
function BtXa([int]$n) { $d = @($den | Where-Object { $_.ly_do -match "KHO $n$" }); if ($d.Count -ne 1 -or -not (BtCham $d[0] 3 1900)) { return -1 }; [Math]::Max($btxCua[$n][0] - $d[0].p[0], $d[0].p[0] - $btxCua[$n][1]) }
function BtBao([int]$n) { @($bao | Where-Object { $_ -match "^KHO ${n}:" }).Count }
$xa = @{}; foreach ($n in 1..10) { $xa[$n] = BtXa $n }
$btxIn = "($((1..10 | ForEach-Object { "$_=$([Math]::Round($xa[$_]))" }) -join ' ')) $(($bao | Where-Object { $_ -match 'KHO|BC_CHI_THI' }) -join '; ')"
Kiem ($bx.loi.Count -eq 0 -and (BtTrong $xa[1] 0 1000) -and ($den | Where-Object { $_.ly_do -match 'KHO 1$' }).p[0] -lt 1000) "den bao phong: mat kinh 8,9 m mot canh, den o tuong dac sat canh that $btxIn"
Kiem ((BtTrong $xa[2] 0 1000) -and (BtBao 2) -eq 0) "den bao phong: phong co cua co canh va tam kinh lon khong canh thi theo cua co canh ($($xa[2]))"
Kiem ((BtTrong $xa[3] 0 1000) -and (BtBao 3) -eq 1) "den bao phong: o rong khong doc duoc canh nao thi canh bao; canh cua cua tuong ben mo ap doc o khong bi lay nham ($($xa[3]))"
Kiem ((BtTrong $xa[4] 0 1000) -and [Math]::Abs(($den | Where-Object { $_.ly_do -match 'KHO 4$' }).p[0] - 29000) -le 50) "den bao phong: dau tuong day 200 giua hai mat kinh van gan duoc, tam den nam tren dau tuong ($($xa[4]))"
Kiem ((BtTrong $xa[5] 0 1000)) "den bao phong: tuong ve mot net tren layer TUONG la cho gan duoc ($($xa[5]))"
Kiem ((BtTrong $xa[6] 0 1000) -and $xa[7] -eq -1 -and @($bx.doc[0].dat | Where-Object { $_.co_san -and $_.ly_do -match 'KHO 7$' }).Count -eq 1) "den bao phong: den co san la cua cua gan no nhat, phong ben canh van duoc dat den ($($xa[6]))"
Kiem ((BtTrong $xa[8] 0 1000)) "den bao phong: den chi thi ngoai nha BC_CHI_THI_NGOAI khong thay duoc den bao phong ($($xa[8]))"
$dd = @($den | Where-Object { $_.ly_do -match 'KHO 10$' })
Kiem ($dd.Count -eq 1 -and (BtCham $dd[0] 3 1900) -and ($dd[0].p[0] -lt 63000 -or $dd[0].p[0] -gt 68000) -and (BtBaoXa $bao $dd[0] 64200 65100 1900)) "den bao phong: cua giua mat kinh, den khong nam tren kinh, canh bao khoang cach tinh tu canh ($($xa[10]))"
$coi = @(BtDo $bx 1 'BC_COI_DEN'); $nut = @(BtDo $bx 1 'BC_NUTAN')
Kiem ($nut.Count -eq 1 -and $coi.Count -eq 1 -and $nut[0].p[0] -lt 101100 -and [Math]::Abs($coi[0].p[0] - $nut[0].p[0]) -gt 1700 -and (BtTrong $xa[9] 940 1000)) "chuong_nut_den: cho chat thi nut van sat cua, coi cach nut hon 1,7 m, den cach canh cua 0,94 toi 1 m (nen cho ca goi lai) ($(BtIn $nut) $(BtIn $coi) $($xa[9]))"
Kiem ($bxL.ve -eq 0 -and $bxL.loi.Count -eq 0 -and @($bxL.doc[0].canh_bao | Where-Object { $_ -match 'KHO 9' }).Count -eq 0 -and @(BtDo $bx 4 'BC_COI_DEN').Count -eq 1 -and @($bxL.doc[0].canh_bao | Where-Object { $_ -match "^BC_CHI_THI \[$($dd[0].p -join ',')\].*KHO 10 " }).Count -eq 1) "chuong_nut_den: cho chat, goi lai khong them thiet bi nao, den co san qua 1 m van bao (ve $($bxL.ve))"
$nut = @(BtDo $bx 2 'BC_NUTAN')
Kiem ($nut.Count -eq 1 -and (BtCham $nut[0] 1 100) -and ($nut[0].p[0] -lt 133500 -or $nut[0].p[0] -gt 139000) -and (BtBaoXa $bx.doc[2].canh_bao $nut[0] 135750 136750 100)) "chuong_nut_den: loi ra mot canh giua mat kinh mot net: nut o tuong dac, canh bao khoang cach tinh tu canh ($(BtIn $nut))"
$nut = @(BtDo $bx 3 'BC_NUTAN' | Where-Object { $_.can_cu -match '5\.10\.1' })
Kiem ($nut.Count -eq 1 -and (BtCham $nut[0] 1 100) -and $nut[0].p[0] -lt 162000 -and (BtBaoXa $bx.doc[3].canh_bao $nut[0] 163000 164000 100)) "chuong_nut_den: o 9 m khong canh, khoang cach tinh tu cua rong 1 m o diem loi_ra da khai ($(BtIn $nut))"
# ---------- nha Z ----------
$bz = DocKq 'btz_ve'; $bzL = DocKq 'btz_lai'; $bzN = DocKq 'btz_nen'
# Den cua phong Z$n (W$n): cham mat tuong y = 1900 trong mot doan tuong dac $dac, cach canh cua $a..$b khong qua 1 m, hoac co canh bao dung khoang cach.
function BtzDen([int]$n, $dac, $a, $b, $kq = $bz) {
  $x = 30000 * $n; $d = @(BtDo $kq $n 'BC_CHI_THI' | Where-Object { $_.ly_do -match "KHO [ZW]$n$" }); if ($d.Count -ne 1 -or -not (BtCham $d[0] 3 1900)) { return $false }
  $u = $d[0].p[0] - $x; @($dac | Where-Object { $u -gt $_[0] -and $u -lt $_[1] }).Count -eq 1 -and ((BtTrong ([Math]::Max($a - $u, $u - $b)) 0 1000) -or (BtBaoXa $kq.doc[$n].canh_bao $d[0] ($x + $a) ($x + $b) 1900))
}
function BtzIn([int]$n, $kq = $bz) { (@($kq.doc[$n].dat | ForEach-Object { "$($_.ma) $($_.p[0] - 30000 * $n),$($_.p[1])" }) + @($kq.doc[$n].canh_bao)) -join '; ' }
Kiem ($bzN.loi.Count -eq 0 -and $bz.loi.Count -eq 0 -and $bz.doc.Count -eq 17) "nha Z: dung hinh, dat du 17 nha ($($bzN.loi.ly_do) $($bz.loi.ly_do))"
Kiem (BtzDen 0 $btzDac 9550 10450) "den bao phong: cua so ba net tren layer 0 la kinh, den o tuong dac, canh bao dung khoang cach ($(BtzIn 0))"
Kiem (BtzDen 1 $btzDac 9550 10450) "den bao phong: cua so hai net o hai mat tuong tren layer CUA la kinh ($(BtzIn 1))"
Kiem (BtzDen 2 $btzDac 9550 10450) "den bao phong: kinh nam giua hai net khung o hai mat tuong van la kinh ($(BtzIn 2))"
Kiem ((BtzDen 3 @(@(0, 9550), @(10450, 20000)) 9550 10450) -and @($bz.doc[3].canh_bao | Where-Object { $_ -match '^BC_CHI_THI .*c.ch ' }).Count -eq 0) "den bao phong: tuong to hatch co net chay giua be day van gan duoc, den sat cua ($(BtzIn 3))"
foreach ($n in 4..6) {
  $dd = @(BtDo $bz $n 'BC_NUTAN') + @(BtDo $bz $n 'BC_COI_DEN'); $x = 30000 * $n
  Kiem ($dd.Count -ge 2 -and @($dd | Where-Object { -not ((BtCham $_ 1 100) -or (BtCham $_ 0 ($x + 100)) -or (BtCham $_ 2 ($x + 19900)) -or (BtCham $_ 3 9900)) }).Count -eq 0) "nut, coi: $('net truc layer TRUC COT', 'net dut layer TUONG', 'net trong block o layer dong bang' | Select-Object -Index ($n - 4)) tren ranh thong khong phai tuong ($(BtzIn $n))"
}
Kiem (BtzDen 7 @(@(0, 1050), @(1950, 4500), @(7300, 20000)) 1050 1950) "den bao phong: cua co canh 900 thang tam mot net rong 2,8 m ($(BtzIn 7))"
Kiem (@($bz.doc[8].canh_bao | Where-Object { $_ -match '^KHO Z8: gi.p l.i .i.*\[246000,4500\] sang KHO Z8B' }).Count -eq 1 -and @($bz.doc[8].canh_bao | Where-Object { $_ -match '^KHO Z8B: gi.p' }).Count -eq 0) "den bao phong: phong giap hanh lang ma chi doc duoc cua sang phong ben thi canh bao ($(BtzIn 8))"
$rz = @((DocKq 'btz_b1').doc[0].loi_ra)
Kiem ($rz.Count -eq 2 -and @($rz | Where-Object { $_.chac }).Count -eq 0) "bo_tri buoc 1: o khong doc duoc canh o tang tret thi chua chac la loi ra ($($rz.ly_do -join '; '))"
# Moi nut, coi tua mat tuong dac: tren, trai, phai, hoac mang tuong duoi ngoai hai tam kinh co dinh
$dd = @(BtDo $bz 9 'BC_NUTAN') + @(BtDo $bz 9 'BC_COI_DEN')
Kiem (@(BtDo $bz 9 'BC_NUTAN').Count -ge 1 -and @($dd | Where-Object { $u = $_.p[0] - 270000; -not ((BtCham $_ 0 270100) -or (BtCham $_ 2 283900) -or (BtCham $_ 3 7900) -or (BtCham $_ 1 100) -and ($u -lt 4000 -or (BtTrong $u 6800 9000) -or $u -gt 11000)) }).Count -eq 0 -and @($bz.doc[9].canh_bao | Where-Object { $_ -match '^l.i ra.*\[275400,0\].* 2,8 m.*kh.ng th.y c.nh.* 1,8 m' }).Count -eq 1) "nut an: loi ra o 2,8 m khong doc duoc canh thi canh bao kem khoang cach co the lech ($(BtzIn 9))"
Kiem (BtzDen 10 @(@(0, 1500), @(6200, 20000)) 1500 5100) "den bao phong: cum canh 3,6 m trong o 4,7 m, khoang cach do tu canh chu khong tu mep o ($(BtzIn 10))"
Kiem (@(BtDo $bz 11 'BC_NUTAN').Count -eq 1 -and @(BtDo $bz 11 'BC_COI_DEN').Count -eq 0 -and $bz.doc[11].co_san -eq 1) "nut an: cua ra co san coi thi chi them nut ($(BtzIn 11))"
Kiem (@(BtDo $bz 12 'BC_NUTAN').Count -eq 0 -and @($bz.doc[12].canh_bao | Where-Object { $_ -match '^BC_NUTAN \[363750,300\] c. s.n.*c.ch c.a 3,7\d? m' }).Count -eq 1) "nut an co san cach cua 3,7 m: giu, nhung canh bao khoang cach ($(BtzIn 12))"
Kiem (@(BtDo $bz 13 'BC_NUTAN').Count -eq 1 -and @(@(BtDo $bz 13 'BC_NUTAN') + @(BtDo $bz 13 'BC_COI_DEN') | Where-Object { (BtHopDat $_)[3] -gt 1500 -and $_.p[0] -lt 395000 }).Count -eq 0) "nut, coi: khong gan vao o trong 4,9 m du co net layer TUONG ke ngang ($(BtzIn 13))"
$dd = @(BtDo $bz 14 'BC_NUTAN') # phia kia vach khong co duong sang nut nay nen co nut rieng
Kiem (@($dd | Where-Object { $_.p[1] -lt 2000 -and $_.ly_do -match '^l.i ra' }).Count -eq 1 -and @($dd | Where-Object { $_.p[1] -gt 2000 -and $_.ly_do -match 'qu.ng ...ng' }).Count -eq 1 -and $dd.Count -eq 2 -and @(BtDo $bz 14 'BC_COI_DEN' | Where-Object { $_.p[1] -lt 2000 }).Count -eq 1 -and @($bz.doc[14].canh_bao | Where-Object { $_ -match '^n.t ..n ch.n ngang' }).Count -eq 1) "nut, coi: vung gop hai ben vach kinh mot net thi dat cung phia voi cua ra, phia kia co nut rieng kem canh bao vach ($(($dd | ForEach-Object ly_do) -join ' | '); $(BtzIn 14))"
Kiem (@(BtDo $bz 15 'BC_CHI_THI' | Where-Object { $_.ly_do -match 'KHO Z15$' }).Count -eq 0 -and @(BtDo $bz 15 'BC_CHI_THI' | Where-Object { $_.ly_do -match 'KHO Z15B$' }).Count -eq 1 -and @($bz.doc[15].canh_bao | Where-Object { $_ -match '^KHO Z15: kh.ng ch.c c.a ra l.i .i' }).Count -eq 1) "den bao phong: co o kinh ra hanh lang thi khong dat den o cua sang phong ben, chi canh bao ($(BtzIn 15))"
Kiem (@(BtDo $bz 16 'BC_CHI_THI').Count -eq 0 -and @($bz.doc[16].canh_bao | Where-Object { $_ -match '^KHO Z16B?: kh.ng ch.c c.a ra l.i .i' }).Count -eq 2) "den bao phong: hai phong chi co cua sang nhau thi khong dat den phong nay trong phong kia ($(BtzIn 16))"
$rz = @((DocKq 'btz_b1').doc[1].loi_ra); $cs = @($rz | Where-Object { $_.p[0] -eq 514600 })
Kiem ($cs.Count -eq 1 -and -not $cs[0].chac -and @($rz | Where-Object { $_.chac -and $_.p[0] -eq 510000 }).Count -eq 1) "bo_tri buoc 1: o hai canh 600 co the la cua so thi chua chac la loi ra, cua that van chac ($(($rz | ForEach-Object { "$($_.p -join ',') $($_.chac)" }) -join '; '))"
$rz = @((DocKq 'btz_b1').doc[2].loi_ra); $cs = @($rz | Where-Object { $_.p[0] -eq 552000 })
Kiem ($cs.Count -eq 1 -and -not $cs[0].chac -and @($rz | Where-Object { $_.chac -and $_.p[0] -eq 540000 }).Count -eq 1) "bo_tri buoc 1: cua mo ra sanh vay kinh mot net chua chac la ra ngoai nha ($(($rz | ForEach-Object { "$($_.p -join ',') $($_.chac)" }) -join '; '))"
# ---------- nha W ----------
$bw = DocKq 'btw_ve'; $bwL = DocKq 'btw_lai'; $bwN = DocKq 'btw_nen'
function BtwDs([int]$n) { @(BtDo $bw $n 'BC_NUTAN') + @(BtDo $bw $n 'BC_COI_DEN') }
function BtwBao([int]$n, $mau) { @($bw.doc[$n].canh_bao | Where-Object { $_ -match $mau }) }
Kiem ($bwN.loi.Count -eq 0 -and $bw.loi.Count -eq 0 -and $bw.doc.Count -eq 10 -and $bwL.ve -eq 0 -and $bwL.loi.Count -eq 0) "nha W: dung hinh, dat du 10 nha, goi lai khong them ($($bwN.loi.ly_do) $($bw.loi.ly_do) ve $($bwL.ve))"
Kiem (BtzDen 0 $btzDac 9550 10450 $bw) "den bao phong: layer KINH cua xref ten co chu PCCC van la kinh ($(BtzIn 0 $bw))"
Kiem (@(BtDo $bw 1 'BC_NUTAN').Count -eq 1 -and @(BtwDs 1 | Where-Object { -not (BtCham $_ 1 100) }).Count -eq 0) "nut, coi: net bac thang layer NET THAY cua xref ten co chu TUONG khong phai tuong ($(BtzIn 1 $bw))"
$nut = @(BtDo $bw 2 'BC_NUTAN')
Kiem ($nut.Count -eq 1 -and ((BtHopDat $nut[0])[2] -le 64400 -or (BtHopDat $nut[0])[0] -ge 66640)) "nut an: khong dat tren bac thang nam trong vung ($(BtzIn 2 $bw))"
Kiem (@(BtDo $bw 3 'BC_NUTAN').Count -eq 1 -and @(BtwDs 3 | Where-Object { -not ((BtCham $_ 0 90100) -or (BtCham $_ 1 100) -or (BtCham $_ 2 101900) -or (BtCham $_ 3 7900)) }).Count -eq 0) "nut, coi: lan can hai net layer A-FLOR-HRAL khong phai tuong ($(BtzIn 3 $bw))"
Kiem (@(BtDo $bw 4 'BC_NUTAN').Count -eq 1 -and @(BtwDs 4 | Where-Object { $h = BtHopDat $_; $h[2] -gt 124400 -and $h[0] -lt 129000 -and $h[1] -lt 3000 }).Count -eq 0 -and @(BtwBao 4 '^n.t .n .*BC_COI_DEN').Count -eq 1) "nut, coi: khong nam sau, khong vat ngang lan can mot net canh cua ra, het cho thi canh bao ($(BtzIn 4 $bw))"
$bao = @(BtwBao 5 'kh.ng c. ...ng t.i n.t n.o'); $v = if ($bao.Count -eq 1 -and $bao[0] -match '\[(\d+),(\d+)\]') { ([int]$Matches[1] - 150000), [int]$Matches[2] } else { 0, 0 }
Kiem (@(BtwDs 5).Count -eq 2 -and @(BtwDs 5 | Where-Object { $_.p[0] -gt 162000 -and $_.p[1] -lt 3500 }).Count -eq 0 -and $v[0] -gt 12000 -and $v[1] -lt 3500) "nut, coi: phong kinh mot net khong co duong ra thi khong them nut, canh bao kem toa do trong phong do ($(BtzIn 5 $bw))"
Kiem (@(BtwDs 6).Count -eq 2 -and @(BtwBao 6 '45 m').Count -eq 0) "nut, coi: phong kinh da co nut san thi khong canh bao thieu nut ($(BtzIn 6 $bw))"
$nut = @(BtDo $bw 7 'BC_NUTAN' | Sort-Object { $_.p[0] })
Kiem ($nut.Count -eq 2 -and $nut[0].p[0] -lt 215600 -and $nut[1].p[0] -gt 215600 -and @($nut | Where-Object { $_.can_cu -match '5\.10\.1' }).Count -eq 2) "nut an: hai loi ra gan nhau o hai ben vach kinh mot net, moi loi ra mot nut ($(BtzIn 7 $bw))"
Kiem (@(BtDo $bw 8 'BC_CHI_THI' | Where-Object { $_.ly_do -match 'KHO W8B$' }).Count -eq 1) "den bao phong: den co san o cua phong dau bao dia chi khong tinh cho phong ke ben ($(BtzIn 8 $bw))"
Kiem (BtzDen 9 @(@(0, 1000), @(6500, 20000)) 1500 2400 $bw) "den bao phong: cung khong co net canh o dau mat kinh khong phai cua ($(BtzIn 9 $bw))"
# Goi lai: khong them gi, thiet bi nao lan dau bao xa thi lan hai van bao
$mat = @(foreach ($v in @(@($bz, $bzL), @($bx, $bxL))) { foreach ($i in 0..($v[0].doc.Count - 1)) { foreach ($b in $v[0].doc[$i].canh_bao) { if ($b -match '^(BC_\w+ \[[-\d.,]+\]).* c.ch \d') { $m = $Matches[1]; if (-not @($v[1].doc[$i].canh_bao | Where-Object { $_.StartsWith($m) -and $_ -match ' c.ch (c.a |n.t )?\d' })) { $m } } } } })
Kiem ($bzL.ve -eq 0 -and $bzL.loi.Count -eq 0 -and $mat.Count -eq 0) "chuong_nut_den: goi lai khong them gi, khong mat canh bao khoang cach nao (ve $($bzL.ve), mat $($mat -join '; '))"
$z1 = DocKq 'btz_lon'; $z2 = DocKq 'btz_lon2'; $nut = @(BtDo $z1 0 'BC_NUTAN'); $gan = 1e9
foreach ($a in 0..($nut.Count - 1)) { foreach ($b in 0..($nut.Count - 1)) { if ($a -lt $b) { $gan = [Math]::Min($gan, [Math]::Sqrt([Math]::Pow($nut[$a].p[0] - $nut[$b].p[0], 2) + [Math]::Pow($nut[$a].p[1] - $nut[$b].p[1], 2))) } } }
Kiem ($nut.Count -ge 6 -and $gan -ge 4900 -and $z2.ve -eq 0 -and @($z1.doc[0].canh_bao | Where-Object { $_ -match '45 m.*XUONG, c.ch \d+(,\d)? m' }).Count -eq 1) "nut an gian 200 x 100 m: khong hai nut nao gan hon 5 m, goi lai khong them, canh bao cho khong voi toi kem khoang cach ($($nut.Count) nut, gan nhat $([Math]::Round($gan)), lan hai ve $($z2.ve); $($z1.doc[0].canh_bao -join '; '))"
Kiem ($z1.ms -gt 0 -and $z1.ms -lt 6000 -and $z2.ms -lt 6000) "nut an gian 200 x 100 m: khong loang ca tang cho tung cho thu ($($z1.ms) ms, goi lai $($z2.ms) ms)"
$ms1 = (DocKq 'btx_lon1').ms; $ms2 = (DocKq 'btx_lon2').ms
Kiem ($ms1 -gt 0 -and $ms2 -gt 0 -and $ms2 -lt 2 * $ms1 + 500) "bo_tri: 1500 cung roi khong phai cua khong lam cham viec doc mat bang ($ms1 ms, them cung $ms2 ms)"
$by = DocKq 'bty_ve'; $byL = DocKq 'bty_lai'; $ds = @($by.doc[1].ds)
$dd = @($ds | Where-Object { $_.ten -eq 'DEN_CUA_TOI' }); $nut = @($ds | Where-Object { $_.ten -eq 'NUT_CUA_TOI' })
Kiem ($dd.Count -eq 1 -and $nut.Count -eq 1 -and [Math]::Abs($dd[0].hop[3] - 1900) -le 3 -and $dd[0].hop[2] - $dd[0].hop[0] -gt 350 -and [Math]::Abs([Math]::Abs(($dd[0].hop[0] + $dd[0].hop[2]) / 2 - 6000) - 750) -le 100 -and
  [Math]::Min([Math]::Abs($nut[0].hop[3] - 1900), [Math]::Abs($nut[0].hop[1] - 100)) -le 3 -and $byL.ve -eq 0 -and $byL.doc[0].co_san -eq 3) "chuong_nut_den: block nguoi dung thay mau, diem chen o goc: lung van cham tuong, canh cua, goi lai khong them ($($dd[0].hop -join ',') | $($nut[0].hop -join ',') | ve $($byL.ve))"
} catch { Kiem $false "bo_tri: $($_.Exception.Message) ($($_.InvocationInfo.ScriptLineNumber))" }
