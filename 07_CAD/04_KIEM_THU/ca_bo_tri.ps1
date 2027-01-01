# Ca thu thao tac spec "chuong_nut_den", "den_exit". Chay le: chay_thu.ps1 -Chi bo_tri. Khong dat bien $t, $loi, $c, $f (de bien cua bo thu).
# Mat bang dung bang tuong + cua + chu, vung bang rai_phong chi_vung. Toa do viet theo mm, nhan $k (ban ve met: 0.001):
#   A (x0 = 0): hanh lang 30 x 2 m giua hai day 6 phong, buong thang hai dau. L (x0 = 100000): hanh lang chu L, hai cua ra ngoai. H (x0 = 200000): phong 20 x 15 m hai cua ra ngoai.
#   D (x0 = 300000): hanh lang dai 70 m mot dau ra ngoai, mot dau cut. N (x0 = 400000): hanh lang chu T ra o dau than chu, phong 20 x 10 m hai cua ra hanh lang.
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
  (BtTuong 1 @((500000, 0), (500000, -2000), (520000, -2000), (520000, 0))), (BtTen 1 510000 -1000 'HANH LANG 2')) + @(0..11 | ForEach-Object { $y = 4000 + 280 * $_; "{`"op`":`"net`",`"l`":`"THANG`",`"p`":[[510100,$y],[511400,$y]]}" }))
function BtOp($op, $k, $h, $them) { "{`"op`":`"$op`",`"hop`":$(BtHop $k $h)$them}" }
BtGhi 'btr_khong_vung' @((BtOp 'chuong_nut_den' 1 $btHopA), (BtOp 'den_exit' 1 $btHopA), (BtOp 'den_exit' 1 $btHopA ',"loi_ra":[[4000,6000]]'), '{"op":"chuong_nut_den"}')
BtGhi 'btr_vung' @((BtVung 1 $btHopA), (BtVung 1 $btHopL), (BtVung 1 $btHopH), (BtVung 1 $btHopD), (BtVung 1 $btHopN), '{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[500100,100],[519900,100],[519900,1900],[500100,1900]]}', '{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[500100,-1900],[519900,-1900],[519900,-100],[500100,-100]]}', "{`"op`":`"dat`",`"ma`":`"BC_KHOI`",`"p`":$(BtP 1 $btDau)}")
BtGhi 'btr_b1' @((BtOp 'chuong_nut_den' 1 $btHopA), (BtOp 'den_exit' 1 $btHopL), (BtOp 'den_exit' 1 $btHopH), (BtOp 'den_exit' 1 $btHopD), (BtOp 'den_exit' 1 $btHopK), (BtOp 'chuong_nut_den' 1 $btHopK))
$btRaA = ',"loi_ra":[[4000,6000],[34000,6000]]'; $btRaL = ',"loi_ra":[[101000,0],[122000,19000]]'; $btRaH = ',"loi_ra":[[204000,0],[216000,0]]'; $btRaD = ',"loi_ra":[[300000,1000]]'; $btRaN = ',"loi_ra":[[410000,14000]]'
BtGhi 'btr_sai' @((BtOp 'chuong_nut_den' 1 $btHopA ',"loi_ra":[[19000,6000]]'), (BtOp 'den_exit' 1 $btHopA ',"loi_ra":[[4000,6000],[90000,0]]'), (BtOp 'chuong_nut_den' 1 $btHopA "$btRaA,`"ma`":`"BC_KHOI`""), (BtOp 'den_exit' 1 $btHopL "$btRaL,`"den`":{`"phi`":200}"))
BtGhi 'btr_cn' @((BtOp 'chuong_nut_den' 1 $btHopA $btRaA), (BtOp 'chuong_nut_den' 1 $btHopL $btRaL), (BtOp 'chuong_nut_den' 1 $btHopH $btRaH), (BtOp 'chuong_nut_den' 1 $btHopD $btRaD), (BtOp 'chuong_nut_den' 1 $btHopN $btRaN))
BtGhi 'btr_ex' @((BtOp 'den_exit' 1 $btHopA "$btRaA,`"so_do`":true"), (BtOp 'den_exit' 1 $btHopL $btRaL), (BtOp 'den_exit' 1 $btHopH $btRaH), (BtOp 'den_exit' 1 $btHopD $btRaD), (BtOp 'den_exit' 1 $btHopN $btRaN), '{"op":"dem"}')
BtGhi 'btr_lai' @((BtOp 'chuong_nut_den' 1 $btHopA $btRaA), (BtOp 'chuong_nut_den' 1 $btHopL $btRaL), (BtOp 'chuong_nut_den' 1 $btHopH $btRaH), (BtOp 'chuong_nut_den' 1 $btHopD $btRaD), (BtOp 'chuong_nut_den' 1 $btHopN $btRaN),
  (BtOp 'den_exit' 1 $btHopA "$btRaA,`"so_do`":true"), (BtOp 'den_exit' 1 $btHopL $btRaL), (BtOp 'den_exit' 1 $btHopH $btRaH), (BtOp 'den_exit' 1 $btHopD $btRaD), (BtOp 'den_exit' 1 $btHopN $btRaN), '{"op":"dem"}')
function BtAnh($ten, $h, $r) { BtGhi $ten @("{`"op`":`"anh`",`"hop`":$(BtHop 1 $h),`"rong`":$r}") }
BtAnh 'btr_anh1' @(-500, 3000, 20000, 12500) 2200; BtAnh 'btr_anh2' @(99000, -1000, 123000, 21000) 2200; BtAnh 'btr_anh3' @(199500, -700, 212000, 4000) 2000; BtAnh 'btr_anh4' @(3500, 4200, 12500, 8300) 2200
BtAnh 'btr_anh5' @(399000, -2500, 421000, 15000) 2200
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
$btRaw = ChayKb 'btr' (@(@('btr_nen', 'btr_khong_vung', 'btr_vung', 'btr_b1', 'btr_sai', 'btr_cn', 'btr_ex', 'btr_lai', 'btr_k', 'btr_anh1', 'btr_anh2', 'btr_anh3', 'btr_anh4', 'btr_anh5') | ForEach-Object { 'PCCC_SPEC'; "$T\$_.json" }) + $btLisp + '(btdoc)')

# Ban ve met, he dia chi, khoi to hop, chuong moi phong, EXIT moi phong, den su co theo do roi.
$btRaM = ',"loi_ra":[[4,6],[34,6]]'
BtGhi 'btm_nen' (@(BtNhaA 0.001))
BtGhi 'btm_vung' @((BtVung 0.001 $btHopA), "{`"op`":`"dat`",`"ma`":`"BC_KHOI_DC`",`"p`":$(BtP 0.001 $btDau)}")
BtGhi 'btm_cn' @((BtOp 'chuong_nut_den' 0.001 $btHopA "$btRaM,`"ma_chuong`":`"BC_TOHOP`",`"chuong_phong`":true"), (BtOp 'chuong_nut_den' 0.001 $btHopA "$btRaM,`"ma`":`"BC_TOHOP`",`"chuong_phong`":false,`"den_phong`":true"))
BtGhi 'btm_ex' @((BtOp 'den_exit' 0.001 $btHopA "$btRaM,`"moi_phong`":true,`"den`":{`"phi`":250,`"beta`":120,`"cao`":2.5}"), '{"op":"dem"}')
BtGhi 'btm_anh' @('{"op":"anh","hop":[-0.5,2.5,20,9.5],"rong":2200}')
[void](ChayKb 'btm' (@('INSUNITS', '6') + (@('btm_nen', 'btm_vung', 'btm_cn', 'btm_ex', 'btm_anh') | ForEach-Object { 'PCCC_SPEC'; "$T\$_.json" })))

# ---------- kiem ----------
function BtDo($kq, $i, $ma) { @($kq.doc[$i].dat | Where-Object { $_.ma -eq $ma -and -not $_.co_san }) }
# Dung $so cai, moi cai trung mot dong (x, y, goc) trong $cho, sai so $sai.
function BtDung($ds, $cho, $sai) {
  $ds = @($ds | Where-Object { $_ }); if ($ds.Count -ne $cho.Count) { return $false }
  foreach ($v in $cho) { if (-not @($ds | Where-Object { [Math]::Abs($_.p[0] - $v[0]) -le $sai -and [Math]::Abs($_.p[1] - $v[1]) -le $sai -and [Math]::Abs($_.goc - $v[2]) -lt 0.1 })) { return $false } }
  $true
}
function BtIn($ds) { ($ds | ForEach-Object { "$($_.p -join ',')/$($_.goc)" }) -join ' ' }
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
Kiem ($bSai.ve -eq 0 -and $bSai.loi.Count -eq 4 -and $bSai.loi[0].ly_do -match '19000,6000.*4000,6000' -and $bSai.loi[1].ly_do -match '90000,0.*hop' -and $bSai.loi[2].ly_do -match 'BC_TOHOP' -and $bSai.loi[3].ly_do -match 'den') 'bo_tri: loi_ra khong trung cua, ngoai hop, sai ma nut, den thieu goc chum deu bao loi'
# Nut lung cham mat tuong (mat tuong 6900 - nua ky hieu 184), coi cung tuong, sat ngay canh.
$nut = BtDo $bCn 0 'BC_NUTAN'; $coi = BtDo $bCn 0 'BC_COI_DEN'
Kiem ((BtDung $nut @((4528, 6716, 180), (33468, 6716, 180)) 15) -and (BtDung $coi @((5014, 6670, 180), (32971, 6670, 180)) 15)) "chuong_nut_den: hanh lang hai buong thang, moi loi ra mot nut + coi sat nhau tren tuong ($(BtIn $nut) | $(BtIn $coi))"
$nut = BtDo $bCn 1 'BC_NUTAN'
Kiem (BtDung $nut @((101716, 532, 90), (121468, 19716, 180)) 15) "chuong_nut_den: hanh lang chu L, nut xoay theo tuong ($(BtIn $nut))"
$nut = BtDo $bCn 2 'BC_NUTAN'
Kiem ($nut.Count -eq 2 -and @($nut | Where-Object { $_.p[1] -eq 284 -and [Math]::Abs([Math]::Min([Math]::Abs($_.p[0] - 204000), [Math]::Abs($_.p[0] - 216000)) - 1300) -le 30 }).Count -eq 2) "chuong_nut_den: phong lon hai cua, giua nut cach mep cua 0,5 m ($(BtIn $nut))"
$nut = @(BtDo $bCn 3 'BC_NUTAN' | Sort-Object { $_.p[0] })
Kiem ($nut.Count -eq 2 -and $nut[1].p[0] - $nut[0].p[0] -le 45000 -and 369900 - $nut[1].p[0] -le 45000 -and (BtDo $bCn 3 'BC_COI_DEN').Count -eq 2) "chuong_nut_den: hanh lang 70 m them dung mot nut, khong cho nao qua 45 m ($(BtIn $nut))"
$nut = @(BtDo $bCn 4 'BC_NUTAN')
Kiem ($nut.Count -eq 1 -and [Math]::Abs([Math]::Abs($nut[0].p[0] - 410000) - 800) -le 150 -and 13900 - $nut[0].p[1] -gt 0 -and 13900 - $nut[0].p[1] -le 1000) "chuong_nut_den: hanh lang chu T mot loi ra mot nut, phong lon van trong 45 m ($(BtIn (BtDo $bCn 4 'BC_NUTAN')))"
$ch = @(BtDo $bCn 0 'BC_CHUONG')
Kiem ($ch.Count -eq 1 -and $ch[0].p[0] -gt 9100 -and $ch[0].p[0] -lt 11050 -and $ch[0].p[1] -eq 7300) "chuong_nut_den: chi phong hat co chuong, trong phong, phia khong bi canh cua che ($(BtIn $ch))"
$den = BtDo $bCn 0 'BC_CHI_THI'; $daiTia = 0
foreach ($v in $btDau) { $g = $den | Where-Object { ($_.p[1] -lt 6000) -eq ($v[1] -lt 6000) } | Sort-Object { [Math]::Abs($_.p[0] - $v[0]) } | Select-Object -First 1; $daiTia += [Math]::Sqrt([Math]::Pow($g.p[0] - $v[0], 2) + [Math]::Pow($g.p[1] - $v[1], 2)) }
Kiem ($den.Count -eq 7 -and @($den | Where-Object { ($_.p[1] -eq 5260 -and $_.goc -eq 0) -or ($_.p[1] -eq 6740 -and $_.goc -eq 180) }).Count -eq 7 -and $bCn.doc[0].tia -eq 8 -and [Math]::Abs($bEx.dem.DAY_BC - $daiTia / 1000) -lt 0.02) "chuong_nut_den: 7 den bao phong tren tuong hanh lang, 8 net thang toi tung dau bao ($($bEx.dem.DAY_BC) m, tinh $([Math]::Round($daiTia / 1000, 2)))"
Kiem ((BtDung (BtDo $bEx 0 'DEN_EXIT') @((4300, 6000, 90), (33700, 6000, 90)) 2) -and (BtDung (BtDo $bEx 0 'DEN_EXIT_HUONG') @(, @(19000, 5220, 0)) 300) -and (BtDo $bEx 0 'DEN_SO_DO').Count -eq 2) "den_exit: EXIT giua hai cua thang, sat tuong; 30 m giua hai bien thi them mot bien o giua; so do canh moi loi ra"
$em = @(BtDo $bEx 0 'DEN_SUCO' | Sort-Object { $_.p[0] }); $xa = 0; for ($i = 1; $i -lt $em.Count; $i++) { $xa = [Math]::Max($xa, $em[$i].p[0] - $em[$i - 1].p[0]) }
Kiem ($em.Count -eq 5 -and $xa -le 8400 -and @($bEx.doc[0].canh_bao | Where-Object { $_ -match '5\.1\.2' }).Count -eq 1) "den_exit: den su co canh EXIT va doc hanh lang buoc 8 m, canh bao chua tinh do roi (xa nhat $xa)"
$hg = BtDo $bEx 3 'DEN_EXIT_HUONG' | Sort-Object { $_.p[0] }
Kiem ($hg.Count -eq 2 -and $hg[0].p[0] - 300300 -le 25000 -and $hg[1].p[0] - $hg[0].p[0] -le 25000 -and 369900 - $hg[1].p[0] -le 25000) "den_exit: hanh lang 70 m hai bien chi huong, khong khoang nao qua 25 m ($(BtIn $hg))"
Kiem ((BtDung (BtDo $bEx 2 'DEN_EXIT') @((204000, 300, 0), (216000, 300, 0)) 2) -and (BtDung (BtDo $bEx 4 'DEN_EXIT') @((410000, 13700, 0), (404000, -300, 0), (416000, -300, 0)) 2)) 'den_exit: phong hai loi ra co EXIT o moi cua, phia trong phong'
# Ma trong thuoc tinh van la DEN_EXIT_HUONG; bien the theo phia loi ra; mui ten lat, chu khong lat.
$kh = @(Get-Content "$T\btr_khoi.txt" -ErrorAction SilentlyContinue)
function BtKh($mau) { @($kh | Where-Object { $_ -match $mau }).Count }
# Bien cua chu T {x, y, phia mui ten}: nam o thanh ngang thi dung o ca hai nhanh deu thay, mui ten ve phia than chu T
$btT = @($kh | Where-Object { $_ -match '^CHEN DEN_EXIT_HUONG(_TRAI)? 4' } | ForEach-Object { $v = $_ -split ' '; $s = if ($v[1] -match '_TRAI$') { -1 } else { 1 }; , @([double]$v[2], [double]$v[3], ($s * [Math]::Cos([double]$v[4] * [Math]::PI / 180))) })
Kiem ((BtKh '^CHEN ') -eq 5 -and (BtKh '^CHEN .* DEN_EXIT_HUONG$') -eq 5 -and (BtKh '^CHEN DEN_EXIT_HUONG_HAI (18|19)\d{3} 5220 0 ') -eq 1 -and (BtKh '^CHEN DEN_EXIT_HUONG_TRAI 3\d{5} 1780 0 ') -eq 2 -and
  (BtKh '^CHEN DEN_EXIT_HUONG_TRAI 100220 1[89]\d{3} 90 ') -eq 1 -and $btT.Count -eq 1 -and $btT[0][1] -lt 2000 -and ($btT[0][0] - 410000) * $btT[0][2] -lt 0 -and $bEx.dem.DEN_EXIT_HUONG -eq 5) "den_exit: mui ten chi dung phia loi ra gan, deu dem la DEN_EXIT_HUONG ($(($kh | Where-Object { $_ -match '^CHEN' }) -join '; '))"
Kiem ((BtKh '^TEN DEN_EXIT_HUONG_TRAI -\d') -ge 1 -and (BtKh '^TEN DEN_EXIT_HUONG_TRAI \d') -eq 0 -and (BtKh '^TEN DEN_EXIT_HUONG_HAI -\d') -ge 1 -and (BtKh '^TEN DEN_EXIT_HUONG_HAI \d') -ge 1 -and (BtKh '^CHU DEN_EXIT_HUONG_(TRAI|HAI) \d+ 1$') -eq 2) "den_exit: bien the TRAI, HAI doi mui ten, chu giu chieu ($(($kh | Where-Object { $_ -match '^(TEN|CHU)' }) -join '; '))"
$de = 0; foreach ($i in 0..4) { $moi = @($bCn.doc[$i].dat) + @($bEx.doc[$i].dat); foreach ($a in 0..($moi.Count - 1)) { foreach ($b in 0..($moi.Count - 1)) { if ($a -lt $b -and [Math]::Sqrt([Math]::Pow($moi[$a].p[0] - $moi[$b].p[0], 2) + [Math]::Pow($moi[$a].p[1] - $moi[$b].p[1], 2)) -lt 400) { $de++ } } } }
Kiem ($de -eq 0) "bo_tri: khong cap thiet bi nao de nhau ($de cap)"
Kiem ($bLai.ve -eq 0 -and $bLai.loi.Count -eq 0 -and ($bLai.dem | ConvertTo-Json -Compress) -eq ($bEx.dem | ConvertTo-Json -Compress) -and $bLai.doc[0].co_san -eq 12) 'bo_tri: goi lai ca hai thao tac khong ve them gi'

$mC = DocKq 'btm_cn'; $mE = DocKq 'btm_ex'
Kiem ((BtDung (BtDo $mC 0 'BC_TOHOP') @((4.53, 6.7, 0), (33.47, 6.7, 0)) 0.02) -and (BtDo $mC 0 'BC_COI_DEN').Count -eq 0) "ban ve met, BC_TOHOP: mot khoi thay nut va coi ($(BtIn (BtDo $mC 0 'BC_TOHOP')))"
$ch = BtDo $mC 0 'BC_CHUONG_DC'; $ch3 = $ch | Where-Object { $_.ly_do -match 'PHONG HOP 3' }
Kiem ($ch.Count -eq 11 -and -not ($ch | Where-Object { $_.ly_do -match 'KHO' }) -and $ch3.p[0] -gt 16.95 -and @($ch | Where-Object { $_.p[0] % 5 -gt 1 }).Count -eq 1) "ban ve met, chuong_phong true: 11 phong tru kho, ban le ben trai thi chuong ben phai ($(BtIn $ch3))"
Kiem ((BtDo $mC 0 'BC_CHI_THI').Count -eq 0 -and @($mC.doc[0].canh_bao | Where-Object { $_ -match '5\.8\.2\.4\.3 e' }).Count -eq 1 -and (BtDo $mC 1 'BC_CHI_THI').Count -eq 7 -and $mC.doc[1].co_san -eq 2) 'he dia chi: khong dat den bao phong, den_phong true thi dat 7; to hop co san giu nguyen'
Kiem ((BtDo $mE 0 'DEN_EXIT').Count -eq 14 -and (BtDung (BtDo $mE 0 'DEN_EXIT_HUONG') @(, @(19, 5.22, 0)) 0.3)) "ban ve met, moi_phong: 14 EXIT; bien trong phong khong thay bien chi huong hanh lang ($(BtIn (BtDo $mE 0 'DEN_EXIT_HUONG')))"
$em = @(BtDo $mE 0 'DEN_SUCO' | Where-Object { $_.can_cu -match '5\.1\.2' })
Kiem ($em.Count -ge 1 -and $em.Count -lt 8 -and @($em | Where-Object { [Math]::Abs([Math]::Abs($_.p[1] - 6) - 0.7) -gt 0.01 }).Count -eq 0) "ban ve met, co thong so den: $($em.Count) den su co hanh lang theo do roi, sat tuong"
} catch { Kiem $false "bo_tri: $($_.Exception.Message) ($($_.InvocationInfo.ScriptLineNumber))" }
