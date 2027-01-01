# Ca thu duong di, loi ra, bien chi huong cua "den_exit" (17_DO_ROI_SU_CO\cad\BoTriExit.cs, 05_NEN_TANG_TINH\cad\BoTriTuong.cs). Chay le: chay_thu.ps1 -Chi exit.
# Khong dat bien $t, $loi, $c, $f (de bien cua bo thu). Moi mat bang mot goc x0, toa do viet theo mm cua rieng no; bien kiem bang dieu kien (nhin thay, chi dung phia), khong khoa toa do.
#   L: hanh lang chu L, loi ra o tuong ben, cach goc 5 m. X: y nhu L, xoay 30 do. S: hanh lang mo vao sanh, hai vung rieng, cua o dau sanh. T: chu T ra o dau than.
#   H: hanh lang 24 m, cua trong hoc giua tuong. U: hanh lang chu U om hoi truong thong hai canh. Q: hai hanh lang chi noi qua hoi truong. K: hai hanh lang 40 m khong thong nhau.
#   M: mat kinh ho 8,4 m. B: hai tang, cua ra cho trong. P: phong hep khong ten, phong ten go phong TCVN3.
try {
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"; $env:TKPCCC_TT_DIR = "$GOC\07_CAD\19_TINH_TOAN_PCCC"
Copy-Item "$GOC\03_DU_LIEU\bo_tri_chuong_exit.json" $T
$exO = @{}; $exTuong = @{}  # ten mat bang -> {x0, goc}; cac doan tuong {x1, y1, x2, y2} de tinh tam nhin
function ExDat($ten, $x0, $goc) { $script:exTen = $ten; $exO[$ten] = @($x0, ($goc * [Math]::PI / 180)); $exTuong[$ten] = New-Object Collections.ArrayList }
function ExRa($ten, $x, $y) { $g = $exO[$ten]; , @([Math]::Round($g[0] + $x * [Math]::Cos($g[1]) - $y * [Math]::Sin($g[1]), 3), [Math]::Round($x * [Math]::Sin($g[1]) + $y * [Math]::Cos($g[1]), 3)) }
function ExVao($ten, $x, $y) { $g = $exO[$ten]; $x -= $g[0]; , @(($x * [Math]::Cos($g[1]) + $y * [Math]::Sin($g[1])), (-$x * [Math]::Sin($g[1]) + $y * [Math]::Cos($g[1]))) }
function ExP($x, $y) { $q = ExRa $exTen $x $y; "[$($q[0]),$($q[1])]" }
function ExDs($ds) { '[' + (($ds | ForEach-Object { ExP $_[0] $_[1] }) -join ',') + ']' }
function ExTuong($ds, [switch]$kin) {
  for ($i = 1; $i -lt $ds.Count + [int][bool]$kin; $i++) { $b = $ds[$i % $ds.Count]; [void]$exTuong[$exTen].Add(@($ds[$i - 1][0], $ds[$i - 1][1], $b[0], $b[1])) }
  "{`"op`":`"tuong`",`"d`":200,`"p`":$(ExDs $ds)$(if ($kin) { ',"kin":true' })}"
}
function ExCua($x, $y, $vx, $vy) { "{`"op`":`"cua`",`"p`":$(ExP $x $y),`"w`":1000,`"ve`":$(ExP $vx $vy),`"mo`":`"trai`"}" }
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
$exLisp = (@"
(defun exdoc (/ o s i e) (setq o (open "$($T -replace '\\', '/')/ex_khoi.txt" "w") s (ssget "X" '((0 . "INSERT") (2 . "DEN_EXIT_HUONG*"))) i 0)
 (if s (repeat (sslength s) (setq e (entget (ssname s i)) i (1+ i))
 (write-line (strcat (cdr (assoc 2 e)) " " (rtos (cadr (assoc 10 e)) 2 1) " " (rtos (caddr (assoc 10 e)) 2 1) " " (rtos (* 180 (/ (cdr (assoc 50 e)) pi)) 2 3)) o))) (close o) (princ))
"@) -replace '\r?\n', ''
[void](ChayKb 'ex' (@(@('ex_nen', 'ex_b1', 'ex_ve', 'ex_lai', 'ex_anh') | ForEach-Object { 'PCCC_SPEC'; "$T\$_.json" }) + $exLisp + '(exdoc)'))
# Ban ve rieng: block DEN_EXIT_HUONG thay bang hinh mot net lien rong bang bien, co chu.
$exKhoi = '(progn (entmake ''((0 . "BLOCK") (2 . "DEN_EXIT_HUONG") (70 . 0) (10 0.0 0.0 0.0))) (entmake ''((0 . "LWPOLYLINE") (100 . "AcDbEntity") (100 . "AcDbPolyline") (90 . 4) (70 . 1) (10 -200.0 -80.0) (10 200.0 0.0) (10 -200.0 80.0) (10 -150.0 0.0))) (entmake ''((0 . "TEXT") (10 -60.0 -20.0 0.0) (40 . 40.0) (1 . "EXIT"))) (entmake ''((0 . "ENDBLK"))) (princ))'
ExGhi 'exb_ve' @((ExOp 'K' $exHop.K (ExLoiRa 'K' $exCua.K)), '{"op":"dem"}')
[void](ChayKb 'exb' @('PCCC_LIB', 'Nap', $exKhoi, 'PCCC_SPEC', "$T\ex_nen.json", 'PCCC_SPEC', "$T\exb_ve.json"))

# ---------- kiem ----------
$exKq = DocKq 'ex_ve'; $exB1 = DocKq 'ex_b1'; $exLai = DocKq 'ex_lai'
$exBien = @{}; foreach ($k in $exThu) { $exBien[$k] = @() } # {x, y, mui ten x, y} theo toa do cua mat bang; mui ten 0, 0 = bien hai huong, EXIT tren cua
foreach ($d in Get-Content "$T\ex_khoi.txt") {
  $v = $d -split ' '; $ten = $exThu | Where-Object { [double]$v[1] -gt $exO[$_][0] - 30000 -and [double]$v[1] -lt $exO[$_][0] + 60000 } | Select-Object -First 1; if (-not $ten) { continue }
  $p = ExVao $ten ([double]$v[1]) ([double]$v[2]); $g = [double]$v[3] * [Math]::PI / 180 - $exO[$ten][1]; $s = if ($v[0] -match '_HAI$') { 0 } elseif ($v[0] -match '_TRAI$') { -1 } else { 1 }
  $exBien[$ten] += , @($p[0], $p[1], ($s * [Math]::Cos($g)), ($s * [Math]::Sin($g)))
}
function ExCua2($ten) { foreach ($d in @($exKq.doc[[array]::IndexOf($exThu, $ten)].dat | Where-Object { $_.ma -eq 'DEN_EXIT' })) { , (ExVao $ten $d.p[0] $d.p[1]) } }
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
function ExIn($ten) { ($exBien[$ten] | ForEach-Object { ($_ | ForEach-Object { [Math]::Round($_, 1) }) -join ',' }) -join ' | ' }
function ExDoc($tu, $den, $y) { for ($x = $tu; $x -le $den; $x += 1000) { , @($x, $y) } }
Kiem ($exKq -and $exKq.loi.Count -eq 0 -and $exKq.doc.Count -eq 10) "exit: chay het cac mat bang ($(($exKq.loi | ForEach-Object ly_do) -join '; '))"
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
Kiem ($exLai.ve -eq 0 -and $exLai.loi.Count -eq 0) "exit: goi lai khong ve them gi ($($exLai.ve))"
$g = DocKq 'exb_ve'
Kiem ($g.ve -eq 0 -and $g.loi.Count -eq 1 -and $g.loi[0].ly_do -match 'DEN_EXIT_HUONG.*DEN_EXIT_HUONG_(HAI|TRAI)') "exit: block thay mau khong tach duoc mui ten thi bao loi, khong ve bien chi sai ($(@($g.loi)[0].ly_do))"
} catch { Kiem $false "exit: $($_.Exception.Message) ($($_.InvocationInfo.ScriptLineNumber))" }
