# Ca thu so_do he gio (so do nguyen ly hut khoi, bu khi, tang ap: 09_PCCC\04_SO_DO_NGUYEN_LY\cad\SoDoGio.cs). Chay le: chay_thu.ps1 -Chi so_do_gio
# Khong dat bien $t, $loi, $c, $f (de bien cua bo thu).
Copy-Item "$GOC\03_DU_LIEU\bo_tri_chuong_exit.json" $T
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"; $env:TKPCCC_TT_DIR = "$GOC\07_CAD\19_TINH_TOAN_PCCC"
function GdU($s) { [regex]::Replace($s, '\\[uU]\+?([0-9A-Fa-f]{4})', { param($m) [string][char][Convert]::ToInt32($m.Groups[1].Value, 16) }) }
function GdGhi($ten, $ops) { [IO.File]::WriteAllText("$T\$ten.json", '{"ops":[' + ($ops -join ',') + ']}') }
function GdGoi($ten) { 'PCCC_SPEC'; "$T\$ten.json" }
function GdSd($x, $y, $tang, $quat, $them) { "{`"op`":`"so_do`",`"he`":`"gio`",`"p`":[$x,$y],`"tang`":$tang,`"quat`":[$($quat -join ',')]$them}" }
# Doi tuong PCCC_SODO* ra tep: KIEU|LAYER|ten block hoac chu|x,y;...|so cung|rong chu|cao chu|goc
function GdXuat($ten) {
  '(progn (setq fGd (open "' + ($T -replace '\\', '/') + "/$ten.txt" + '" "w") sGd (ssget "_X" (list (cons 8 "PCCC_SODO*"))) iGd 0) (if sGd (repeat (sslength sGd) (setq eGd (entget (ssname sGd iGd)) iGd (1+ iGd) kGd (cdr (assoc 0 eGd)) nGd 0) ' +
  '(princ (strcat kGd "|" (cdr (assoc 8 eGd)) "|" (cond ((cdr (assoc 2 eGd))) ((cdr (assoc 1 eGd))) (T "")) "|") fGd) ' +
  '(foreach xGd eGd (if (or (= (car xGd) 10) (and (= kGd "LINE") (= (car xGd) 11))) (princ (strcat (rtos (cadr xGd) 2 4) "," (rtos (caddr xGd) 2 4) ";") fGd)) (if (and (= (car xGd) 42) (= kGd "LWPOLYLINE") (> (abs (cdr xGd)) 0.9)) (setq nGd (1+ nGd)))) ' +
  '(setq bGd (if (= kGd "TEXT") (textbox eGd))) (princ (strcat "|" (itoa nGd) "|" (rtos (if bGd (car (cadr bGd)) 0.0) 2 3) "|" (rtos (if bGd (cdr (assoc 40 eGd)) 0.0) 2 3) "|" (rtos (cond ((cdr (assoc 50 eGd))) (T 0.0)) 2 4) "\n") fGd))) (close fGd) (princ))'
}
function GdDoc($ten) { if (Test-Path "$T\$ten.txt") { @(Get-Content "$T\$ten.txt" | ForEach-Object { $o = $_ -split '\|'; if ($o.Count -eq 8) {
    [pscustomobject]@{ k = $o[0]; l = $o[1]; n = (GdU $o[2]); cung = [int]$o[4]; rong = [double]$o[5]; cao = [double]$o[6]; goc = [double]$o[7]
      p = @($o[3].Trim(';') -split ';' | ForEach-Object { , @($_ -split ',' | ForEach-Object { [double]$_ }) }) } } }) } }
function GdKhoi($ds, $ma) { @($ds | Where-Object { $_.k -eq 'INSERT' -and $_.n -eq $ma }).Count }
function GdChu($ds, $mau) { @($ds | Where-Object { $_.k -eq 'TEXT' -and $_.n -match $mau }) }
function GdTrong($ds, $x1, $y1, $x2, $y2) { @($ds | Where-Object { $_.p[0][0] -ge $x1 -and $_.p[0][0] -lt $x2 -and $_.p[0][1] -ge $y1 -and $_.p[0][1] -lt $y2 }) }
# So cap day cat cheo nhau trong cung lop ($a doc, $b ngang); cho co cung nhay da tach doan nen khong tinh.
function GdCat($day, $dung) {
  $doan = { param($ds) foreach ($q in $ds) { for ($i = 0; $i + 1 -lt $q.p.Count; $i++) { , @($q.p[$i][0], $q.p[$i][1], $q.p[$i + 1][0], $q.p[$i + 1][1]) } } }
  $n = 0; $ngang = @(& $doan $day | Where-Object { [Math]::Abs($_[1] - $_[3]) -lt 1 -and [Math]::Abs($_[0] - $_[2]) -gt 270 }); $doc = @(& $doan $dung | Where-Object { [Math]::Abs($_[0] - $_[2]) -lt 1 })
  foreach ($a in $ngang) { foreach ($b in $doc) { if ($b[0] -gt [Math]::Min($a[0], $a[2]) + 1 -and $b[0] -lt [Math]::Max($a[0], $a[2]) - 1 -and $a[1] -gt [Math]::Min($b[1], $b[3]) + 1 -and $a[1] -lt [Math]::Max($b[1], $b[3]) - 1) { $n++ } } }
  $n
}
# Cac cap chu de len nhau (hop chu that, chu dung quay 90 do).
function GdDe($ds) {
  $hop = @($ds | Where-Object { $_.k -eq 'TEXT' } | ForEach-Object { $x = $_.p[0][0]; $y = $_.p[0][1]; if ($_.goc -gt 1) { , @(($x - $_.cao), $y, $x, ($y + $_.rong), $_.n) } else { , @($x, $y, ($x + $_.rong), ($y + $_.cao), $_.n) } })
  for ($i = 0; $i -lt $hop.Count; $i++) { for ($j = 0; $j -lt $i; $j++) { $a = $hop[$i]; $b = $hop[$j]; if ($a[0] -lt $b[2] -and $b[0] -lt $a[2] -and $a[1] -lt $b[3] -and $b[1] -lt $a[3]) { "$($a[4]) / $($b[4])" } } }
}
function GdLoi($kq) { "$(@($kq.loi | ForEach-Object { $_.ly_do }) -join ' | ') / $(@($kq.doc | ForEach-Object { $_.canh_bao }) -join ' | ')" }
function GdBao($kq, $i, $mau) { @(@($kq.doc)[$i].canh_bao | Where-Object { $_ -match $mau }).Count }

# --- hai tang, moi tang mot quat hut tren mai, lam bu khi; hai tang khong gop
$gdSo = '"q":20000,"pa":400,"ong":"800x400","nhanh":"800x200","mieng":"500x500","so_mieng":2'
$gdA = GdSd 0 0 '["T\u1ea6NG 1","T\u1ea6NG 2"]' @("{`"loai`":`"hut`",`"ten`":`"SEF-01`",`"tang`":[`"T\u1ea6NG 1`"],$gdSo}", "{`"loai`":`"hut`",`"ten`":`"SEF-02`",`"tang`":[`"T\u1ea6NG 2`"],$gdSo}", '{"loai":"lam","mieng":"1000x1200"}')
GdGhi 'gd_a' @('{"op":"dat","ma":"VAN_MFD","p":[[-9000,0]]}', $gdA, '{"op":"dem"}')
GdGhi 'gd_lai' @($gdA)
# --- muoi tang co ham: hut + bu hanh lang, ham quat rieng dat tai tang, ba he tang ap. Gop hang va khong gop.
$gdTang = '["T\u1ea6NG H\u1ea6M","T\u1ea6NG 1","T\u1ea6NG 2","T\u1ea6NG 3","T\u1ea6NG 4","T\u1ea6NG 5","T\u1ea6NG 6","T\u1ea6NG 7","T\u1ea6NG 8","T\u1ea6NG 9"]'
$gdNoi = '"tang":["T\u1ea6NG 1","T\u1ea6NG 2","T\u1ea6NG 3","T\u1ea6NG 4","T\u1ea6NG 5","T\u1ea6NG 6","T\u1ea6NG 7","T\u1ea6NG 8","T\u1ea6NG 9"]'
$gdXa = $gdSo + ',"xa_ap":"500x400"'
$gdQuat = @("{`"loai`":`"hut`",`"ten`":`"SEF-01`",$gdNoi,$gdSo}", "{`"loai`":`"bu`",`"ten`":`"SAF-01`",$gdNoi,$gdSo}", "{`"loai`":`"hut`",`"ten`":`"SEF-B1`",`"tang`":[`"T\u1ea6NG H\u1ea6M`"],`"dat`":`"T\u1ea6NG H\u1ea6M`",$gdSo}", '{"loai":"lam","tang":["T\u1ea6NG H\u1ea6M"],"mieng":"1500x600"}',
  "{`"loai`":`"dem_tm`",`"ten`":`"SPF-01`",$gdXa}", "{`"loai`":`"dem`",`"ten`":`"SPF-02`",$gdXa}", "{`"loai`":`"thang`",`"ten`":`"SPF-03`",$gdSo}")
GdGhi 'gd_b' @((GdSd 0 100000 $gdTang $gdQuat ''), (GdSd 0 200000 $gdTang $gdQuat ',"gop":false'))
# --- he mot khoang dem; gieng thang; bu va hut dat quat ngay tai tang; quat mai x4, nap; thieu so; gara, phong
$gdKhac = @((GdSd 100000 0 '1' @("{`"loai`":`"dem`",`"ten`":`"A1`",`"xa_ap`":`"0`",$gdSo}", "{`"loai`":`"hut`",`"ten`":`"A2`",`"vung`":`"gara`",`"dat`":`"T1`",$gdSo}") ''),
  (GdSd 100000 100000 '4' @("{`"loai`":`"gieng`",`"ten`":`"B1`",$gdXa}", "{`"loai`":`"mai`",`"ten`":`"B2`",`"sl`":4,`"q`":30000,`"pa`":250}", '{"loai":"nap","ten":"B3","sl":2}') ''),
  (GdSd 100000 200000 '2' @('{"loai":"hut","ten":"C1","vung":"phong"}') ''), (GdSd 100000 300000 '2' @("{`"loai`":`"hut`",`"ten`":`"D1`",`"vung`":`"gara`",$gdSo}", "{`"loai`":`"bu`",`"ten`":`"D2`",`"vung`":`"gara`",$gdSo}") ''))
GdGhi 'gd_c' $gdKhac
# --- quat dat tai tang: bon vung khoi K1..K4 cung mot tang noi; gara ham hai khoang, ca hut lan bu dat quat tai ham, dem ham lay gio tai ham; dem thieu co van xa ap
$gdK = @(1..4 | ForEach-Object { "{`"loai`":`"hut`",`"ten`":`"K$_`",`"vung`":`"phong`",`"dat`":`"T1`",`"q`":20000,`"pa`":400,`"nhanh`":`"800x200`",`"mieng`":`"500x500`",`"so_mieng`":$($_ + 1)}" }) + @(1..4 | ForEach-Object { "{`"loai`":`"lam`",`"ten`":`"L$_`",`"mieng`":`"2500x1000`"}" })
$gdH = @(@('hut', 'H1', 'H\u1ea6M 1'), @('bu', 'H2', 'H\u1ea6M 1'), @('hut', 'H3', 'H\u1ea6M 2'), @('hut', 'H4', 'H\u1ea6M 2'), @('bu', 'H5', 'H\u1ea6M 2') | ForEach-Object { "{`"loai`":`"$($_[0])`",`"ten`":`"$($_[1])`",`"vung`":`"gara`",`"tang`":[`"$($_[2])`"],`"dat`":`"$($_[2])`",$gdSo}" }) + @("{`"loai`":`"dem_tm`",`"ten`":`"H6`",`"tang`":[`"H\u1ea6M 2`",`"H\u1ea6M 1`"],`"dat`":`"H\u1ea6M 2`",$gdXa}")
GdGhi 'gd_t' @((GdSd 300000 0 '1' $gdK ''), (GdSd 300000 100000 '["H\u1ea6M 2","H\u1ea6M 1","T\u1ea6NG 1"]' $gdH ''), (GdSd 300000 200000 '3' @("{`"loai`":`"dem`",`"ten`":`"E1`",$gdSo}") ''),
  (GdSd 300000 300000 '5' @("{`"loai`":`"gieng`",`"ten`":`"F1`",`"dat`":`"T1`",$gdXa}") ''),
  (GdSd 300000 400000 '1' @("{`"loai`":`"hut`",`"ten`":`"G1`",`"sl`":3,$gdSo}", "{`"loai`":`"hut`",`"ten`":`"G2`",`"vung`":`"phong`",$gdSo}", "{`"loai`":`"bu`",`"ten`":`"G3`",`"cua`":`"G2`",`"vung`":`"phong`",$gdSo}", '{"loai":"lam","ten":"G4","cua":"G9","dt":1.234}') ''),
  (GdSd 300000 500000 '["T\u1ea6NG 1","T\u1ea6NG 2"]' @("{`"loai`":`"thang`",`"ten`":`"I1`",`"tang`":[`"1`",`"2`",`"M\u00c1I`"],$gdSo}") ''))
GdGhi 'gd_m' @("{`"op`":`"so_do`",`"he`":`"gio`",`"p`":[10,20],`"tang`":[{`"ten`":`"T1`",`"cot`":0},{`"ten`":`"T2`",`"cot`":4200}],`"quat`":[{`"loai`":`"thang`",$gdSo}]}")
# --- dau vao sai: moi goi mot loi, khong ve
$gdSai = @(@('"tang":2,"quat":[{"loai":"hutt"}]', 'hutt'), @('"tang":2,"quat":[{"loai":"hut","ong":"800"}]', '800x400'), @('"tang":2,"quat":[{"loai":"hut","tang":["T\u1ea6NG 7"]}]', 'NG 7'), @('"quat":[{"loai":"hut"}]', '"tang"'),
  @('"tang":3,"quat":[{"loai":"hut","tang":["T1"],"dat":"T9"}]', 'T9'), @('"tang":2,"quat":[{"loai":"dem","xa_ap":"500"}]', 'xa_ap'), @('"tang":2,"quat":[{"loai":"dem","diem":"a"}]', '"diem"'), @('"tang":2,"quat":[{"loai":"hut","ten":"X"},{"loai":"bu","ten":"X"}]', 'X$'), @('"tang":["A","a"],"quat":[{"loai":"hut"}]', '"tang"'),
  @('"tang":2,"quat":[{"loai":"hut","vung":"kho"}]', '"vung"'), @('"tang":2', '"quat"'), @('"p":[2000,1000],"tang":2,"quat":[{"loai":"hut"}]', '"p"'))
GdGhi 'gd_sai' @($gdSai | ForEach-Object { '{"op":"so_do","he":"gio",' + $(if ($_[0] -match '^"p"') { '' } else { '"p":[900000,0],' }) + $_[0] + '}' })
[void](ChayKb 'gdkb1' ((GdGoi 'gd_a') + (GdXuat 'gd_x1') + (GdGoi 'gd_lai') + (GdXuat 'gd_x2') + (GdGoi 'gd_sai') + (GdXuat 'gd_x3') + (GdGoi 'gd_b') + (GdGoi 'gd_c') + (GdGoi 'gd_t') + (GdXuat 'gd_x4')))
[void](ChayKb 'gdkb2' (@('INSUNITS', '6') + (GdGoi 'gd_m') + (GdXuat 'gd_x5')))

$kGd = DocKq 'gd_a'; $xGd = GdDoc 'gd_x1'; $dGd = @($kGd.doc)[0]; $capGd = @($xGd | Where-Object { $_.l -eq 'PCCC_SODO_CAP_QUAT' -and $_.k -eq 'LWPOLYLINE' -and $_.p.Count -gt 3 })
Kiem ($kGd.ok -and $dGd.quat -eq 2 -and $dGd.mfd -eq 2 -and $dGd.mieng -eq 6 -and (GdKhoi $xGd 'VAN_MFD') -eq 2 -and (GdKhoi $xGd 'QUAT_HUT_KHOI') -eq 2 -and (GdKhoi $xGd 'TU_QUAT') -eq 1 -and (GdKhoi $xGd 'BC_TT') -eq 1 -and (GdKhoi $xGd 'NUT_KHOI') -eq 1) "so_do gio hai tang: 2 quat hut, 2 MFD, tu quat, tin hieu tu bao chay, nut tay ($($dGd | ConvertTo-Json -Compress)) $(GdLoi $kGd)"
$sanGd = @($xGd | Where-Object { $_.l -eq 'PCCC_SODO_GIO_TANG' -and $_.k -eq 'LINE' -and $_.p[0][0] -eq 0 } | ForEach-Object { $_.p[0][1] } | Sort-Object); $tenGd = @(GdChu $xGd '^(T.NG \d|M.I)$' | Sort-Object { $_.p[0][1] })
Kiem (($sanGd -join ' ') -eq '0 4200 8400' -and $tenGd.Count -eq 3 -and @(0..2 | Where-Object { $tenGd[$_].cao -eq 350 -and $tenGd[$_].p[0][1] -gt $sanGd[$_] -and $tenGd[$_].p[0][1] -lt $sanGd[$_] + 400 -and $tenGd[$_].p[0][0] -lt 300 }).Count -eq 3) "so_do gio: vach san cach deu 42 mm giay, ten tang 3,5 mm o dau trai, tren vach ($($sanGd -join ' '))"
Kiem ($capGd.Count -eq 2 -and (GdCat $capGd $capGd) -eq 0 -and @($capGd | Where-Object { [Math]::Abs($_.p[-1][1] - 3400) -lt 1 }).Count -eq 2 -and (GdBao $kGd 0 'MFD.+ch. ng..i d.ng ch.t') -eq 1) "so_do gio: moi quat mot cap rieng ve tu, khong cat nhau; day MFD khong ve, co bao ($($capGd.Count) cap, cat $(GdCat $capGd $capGd))"
Kiem ($kGd.dem.VAN_MFD -eq 1 -and -not $kGd.dem.QUAT_HUT_KHOI) "so_do gio khong vao khoi luong: dem con 1 van dat tren mat bang ($($kGd.dem | ConvertTo-Json -Compress))"
$k2Gd = DocKq 'gd_lai'; $x2Gd = GdDoc 'gd_x2'
Kiem ($k2Gd.ok -and $k2Gd.xoa -eq $xGd.Count -and $x2Gd.Count -eq $xGd.Count -and $xGd.Count -gt 100) "so_do gio goi lai dung p: thay dung hinh cu, ca block ($($xGd.Count) / $($x2Gd.Count), xoa $($k2Gd.xoa))"
$lamGd = @(GdChu $xGd 'LAM B'); Kiem ($lamGd.Count -eq 2 -and $lamGd[0].p[0][1] % 4200 -lt 1400 -and @(GdChu $xGd '^1000x1200$').Count -eq 2) "so_do gio: lam bu khi moi tang, o phan thap cua tuong"
$kGd = DocKq 'gd_b'; $x4Gd = GdDoc 'gd_x4'; $vGd = GdTrong $x4Gd -100 90000 90000 130000; $wGd = GdTrong $x4Gd -100 190000 90000 260000; $dGd = @($kGd.doc)
Kiem ($kGd.ok -and $dGd[0].tang.Count -eq 2 -and $dGd[0].tang[1] -match '^T.NG 1 ..N 9$' -and $dGd[0].mfd -eq 38 -and $dGd[0].mieng -eq $dGd[1].mieng -and $dGd[0].xa_ap -eq 20 -and (GdKhoi $vGd 'VAN_MFD') -eq 6 -and $dGd[1].tang.Count -eq 10 -and $dGd[1].mfd -eq 9 + 9 + 10 + 10 -and (GdKhoi $wGd 'VAN_MFD') -eq 38) "so_do gio muoi tang: gop tang giong nhau mot hang ma van dem MFD, mieng, van xa ap theo tang that; khong gop thi moi nhanh tang mot MFD, buong thang va ham dat quat tai cho khong MFD ($($dGd[0].tang -join ', '); $($dGd[1].mfd)) $(GdLoi $kGd)"
Kiem (@(GdChu $wGd '^EI120$').Count -eq 10 -and @(GdChu $wGd '^EI60$').Count -eq 10 -and @(GdChu $wGd '^EI30$').Count -eq 18 -and @(GdChu $wGd '^800x200 EI120$').Count -eq 10 -and @(GdChu $wGd '^800x200 EI60$').Count -eq 10 -and @(GdChu $wGd '^800x400 EI45$').Count -ge 8 -and @(GdChu $wGd '^800x400 EI30$').Count -ge 15) "so_do gio EI: dem thang may chua chay 120, dem buong thang 60, truc hut hanh lang 45, nhanh va truc cap 30 (D.9 b, c; D.13 b, d)"
Kiem ($dGd[1].xa_ap -eq 20 -and (GdKhoi $wGd 'VAN_XA_AP') -eq 20 -and @(GdChu $wGd '^500x400$').Count -eq 20 -and @(GdChu $wGd '^20Pa~50Pa$').Count -eq 30) "so_do gio: moi khoang dem mot van xa ap co co, trong long buong ghi 20Pa~50Pa (D.11) ($($dGd[1].xa_ap))"
$capGd = @($wGd | Where-Object { $_.l -eq 'PCCC_SODO_CAP_QUAT' -and $_.k -eq 'LWPOLYLINE' -and $_.p.Count -gt 3 }); $ongGd = @($wGd | Where-Object { $_.l -match 'GIO_(HUT|CAP)$' -and $_.k -eq 'LWPOLYLINE' })
Kiem ($capGd.Count -eq 6 -and (GdCat $capGd $capGd) -eq 0 -and ($capGd | Measure-Object cung -Sum).Sum -ge 1 -and (GdCat $capGd $ongGd) -eq 0) "so_do gio: 6 cap long nhau khong cat; cap quat ham cat ong dung nao cung co cung nhay ($(($capGd | Measure-Object cung -Sum).Sum) cung, cat $(GdCat $capGd $ongGd))"
foreach ($q in @('hai tang', $xGd), @('gop', $vGd), @('muoi tang', $wGd), @('khac', (GdTrong $x4Gd 99000 -10000 190000 400000))) { $deGd = @(GdDe $q[1]); Kiem (@(GdChu $q[1] '.').Count -gt 20 -and $deGd.Count -eq 0) "so_do gio ($($q[0])): khong chu nao de len nhau ($($deGd.Count): $(($deGd | Select-Object -First 4) -join '; '))" }
Kiem (@($wGd | Where-Object { $_.k -eq 'TEXT' -and ($_.cao -lt 130 -or $_.cao -gt 190) -and $_.cao -notin 250, 350, 500 }).Count -eq 0) "so_do gio: chu nhan 1,8 den 1,9 mm tren giay"
$kGd = DocKq 'gd_c'; $dGd = @($kGd.doc)
Kiem ($kGd.ok -and $dGd[0].mfd -eq 0 -and $dGd[0].quat -eq 2) "so_do gio: he mot khoang dem khong can van (D.13 e), quat dat tai tang khong truc dung thi khong MFD $(GdLoi $kGd)"
$vGd = GdTrong $x4Gd 99000 90000 190000 140000
Kiem ($dGd[1].quat -eq 5 -and $dGd[1].mfd -eq 0 -and $dGd[1].mieng -eq 2 -and $dGd[1].xa_ap -eq 1 -and $dGd[0].xa_ap -eq 0 -and $dGd[1].tang.Count -eq 2 -and (GdKhoi $vGd 'CUA_TROI') -eq 1 -and @(GdChu $vGd '^x4$').Count -eq 1 -and @(GdChu $vGd '^x2$').Count -eq 1) "so_do gio: gieng thang may thoi o dinh, quat gan mai x4, nap x2 ($($dGd[1] | ConvertTo-Json -Compress))"
$vGd = GdTrong $x4Gd 99000 190000 190000 240000; $wGd = GdTrong $x4Gd 99000 290000 190000 340000
Kiem ((GdBao $kGd 2 '^Ch.a c. s.*C1: Q, Pa, .*ong.*nhanh.*mieng.*so_mieng') -eq 1 -and @(GdChu $vGd '^\.\.\. m').Count -eq 1 -and @(GdChu $vGd '^\.\.\. Pa$').Count -eq 1 -and @(GdChu $vGd '^\.\.\. EI30$').Count -eq 2 -and @(GdChu $vGd '^SEAG \.\.\.').Count -eq 2 -and (GdBao $kGd 2 'D\.14\.5') -eq 1) "so_do gio thieu so: ghi ... dung cho, bao thieu gi, nhac bu khi (D.14.5) $(@($dGd[2].canh_bao) -join ' | ')"
Kiem (@(GdChu $vGd '^EI45$').Count -eq 2 -and @(GdChu $vGd '^\.\.\. EI45$').Count -eq 1 -and @(GdChu $wGd '^800x400 EI60$').Count -ge 1 -and @(GdChu $wGd '^800x200 EI60$').Count -ge 4 -and @(GdChu $wGd '^800x200 EI30$').Count -eq 0 -and @(GdChu $wGd '^EI60$').Count -eq 2 -and @(GdChu $wGd '^EI30$').Count -eq 2 -and (GdBao $kGd 3 'D\.14\.5') -eq 0) "so_do gio EI: phong truc 45 van 45; gara ong hut, ong bu 60, van hut 60, van bu 30"
$kGd = DocKq 'gd_t'; $dGd = @($kGd.doc); $vGd = GdTrong $x4Gd 299000 -10000 390000 40000; $wGd = GdTrong $x4Gd 299000 90000 390000 140000; $eGd = GdTrong $x4Gd 299000 190000 390000 240000
$quGd = @($vGd | Where-Object { $_.k -eq 'INSERT' -and $_.n -eq 'QUAT_HUT_KHOI' } | ForEach-Object { $_.p[0][0] } | Sort-Object)
Kiem ($kGd.ok -and $dGd[0].quat -eq 4 -and $dGd[0].mfd -eq 0 -and $quGd.Count -eq 4 -and @(1..3 | Where-Object { $quGd[$_] - $quGd[$_ - 1] -lt 8000 }).Count -eq 0 -and (GdKhoi $vGd 'LOUVER') -eq 8 -and @(GdChu $vGd '^LOUVER \+$').Count -eq 4 -and @(GdChu $vGd '^c/w I').Count -eq 0) "so_do gio bon vung khoi mot tang: du bon quat, khong chong, moi quat thoi qua louver o tuong ngoai ($($quGd -join ' ')) $(GdLoi $kGd)"
Kiem (@(GdChu $vGd '^SEAG 500x500').Count -eq 13 -and @(GdChu $vGd '5 MI').Count -eq 1 -and $dGd[0].mieng -eq 18) "so_do gio: ve du mieng toi 4, hon thi ghi so mieng ($($dGd[0].mieng))"
$nhaGd = @($wGd | Where-Object { $_.l -eq 'PCCC_SODO_GIO_NHA' -and $_.p.Count -eq 2 -and [Math]::Abs($_.p[0][0] - $_.p[1][0]) -lt 1 } | ForEach-Object { $_.p[0][0] } | Sort-Object); $datGd = 100000 + 2 * 4200
$raGd = @($wGd | Where-Object { $_.k -eq 'LWPOLYLINE' -and $_.l -match 'GIO_(HUT|CAP)$' -and @($_.p | Where-Object { $_[1] -gt $datGd + 500 }).Count -gt 0 }); $lenGd = @($raGd | Where-Object { $_.p.Count -gt 4 -and ($_.p[-1][0] -gt $nhaGd[-1] + 300 -or $_.p[-1][0] -lt $nhaGd[0] - 300) })
Kiem ($nhaGd.Count -eq 4 -and $lenGd.Count -eq 6 -and @($lenGd | Where-Object { $_.l -match 'HUT' -and $_.p[-1][0] -gt $nhaGd[-1] }).Count -eq 3 -and @(GdChu $wGd 'c/w I' | Where-Object { $_.p[0][1] -gt $datGd + 800 -and ($_.p[0][0] -gt $nhaGd[-1] -or $_.p[0][0] -lt $nhaGd[0]) }).Count -eq 6 -and @(GdChu $wGd '^C.T ..T$' | Where-Object { $_.p[0][1] -gt $datGd }).Count -eq 1) "so_do gio quat dat tai ham: ong qua tuong ngoai len tren cot dat, dau co luoi chan ($($nhaGd -join ' '); $($lenGd.Count) ong)"
Kiem ((GdCat $lenGd $lenGd) -eq 0) "so_do gio: sau ong ra ngoai nha cua quat ham khong cat nhau ($(GdCat $lenGd $lenGd))"
foreach ($q in @('bon vung khoi', $vGd), @('quat ham', $wGd)) { $deGd = @(GdDe $q[1]); Kiem (@(GdChu $q[1] '.').Count -gt 20 -and $deGd.Count -eq 0) "so_do gio ($($q[0])): khong chu nao de len nhau ($($deGd.Count): $(($deGd | Select-Object -First 4) -join '; '))" }
Kiem ($dGd[2].xa_ap -eq 3 -and @(GdChu $eGd 'X. .P$').Count -eq 1 -and (GdBao $kGd 2 'E1: .*xa_ap') -eq 1 -and @(GdChu $eGd '^20Pa~50Pa$').Count -eq 1) "so_do gio dem chua co co van xa ap: van van ve, ghi ..., bao thieu ($(@($dGd[2].canh_bao) -join ' | '))"
$vGd = GdTrong $x4Gd 299000 290000 399000 340000; $yGd = { param($ds, $ma) @($ds | Where-Object { $_.k -eq 'INSERT' -and $_.n -eq $ma } | ForEach-Object { [Math]::Floor(($_.p[0][1] % 100000) / 4200) }) }
Kiem ($dGd[3].mfd -eq 0 -and $dGd[3].xa_ap -eq 1 -and $dGd[3].mieng -eq 2 -and (& $yGd $vGd 'QUAT_TANG_AP')[0] -eq 0 -and (& $yGd $vGd 'VAN_XA_AP')[0] -gt 0 -and @(GdChu $vGd '^2 x SAG 500x500$' | Where-Object { $_.p[0][1] -lt 304200 }).Count -eq 1) "so_do gio gieng thang quat dat duoi cung: thoi o chan, xa ap o dinh ($($dGd[3] | ConvertTo-Json -Compress))"
$vGd = GdTrong $x4Gd 299000 390000 399000 440000; $wGd = GdTrong $x4Gd 299000 490000 399000 540000
Kiem ((GdBao $kGd 4 'D\.14\.5') -eq 1 -and (GdBao $kGd 4 'h.t: G1\. .*D\.14\.5') -eq 1 -and (GdBao $kGd 4 'G4\. .*D\.1\.6') -eq 1 -and @(GdChu $vGd '^H.T KH.I H.NH LANG$').Count -eq 1 -and @(GdChu $vGd '^H.T KH.I, B. KH. PH.NG$').Count -eq 1) "so_do gio hai he hut mot tang, mot he co bu: nhac dung he thieu (D.14.5), bu khong co hut (D.1.6), cot bu theo he hut cua no ($(@($dGd[4].canh_bao) -join ' | '))"
Kiem (@(GdChu $vGd ' 1,24 m').Count -eq 1 -and @(GdChu $vGd 'CH.Y G1 x3$').Count -eq 1) "so_do gio: dien tich lam lam tron len, nhan cap ghi so quat"
Kiem ($dGd[5].mieng -eq 4 -and $dGd[5].tang.Count -eq 2 -and (GdKhoi $wGd 'QUAT_TANG_AP') -eq 1) "so_do gio buong thang co cua ra mai: mai la vach tren cung, khong bao loi $(GdLoi $kGd)"
# --- khung GHI CHU: tri so di dung dieu khoan, dong nao chi hien khi co thu do
$gaGd = @(GdChu $xGd '^\d+\. '); $gcGd = @(GdChu (GdTrong $x4Gd -100 190000 90000 260000) '^\d+\. '); $gpGd = @(GdChu (GdTrong $x4Gd 99000 190000 190000 240000) '^\d+\. ')
Kiem (@(GdChu $gaGd ' 1,5 m \(QCVN 06:2022/BXD, D\.13 f\)').Count -eq 1 -and @(GdChu $gaGd ' 6 m/s \(D\.14\.5 a\)').Count -eq 1 -and @(GdChu $gcGd ' 5 m \(QCVN 06:2022/BXD, D\.13 c\)').Count -eq 1 -and @(GdChu $gcGd ' 20 Pa .* 50 Pa \(QCVN 06:2022/BXD, D\.11\)').Count -eq 1 -and @(GdChu $gpGd 'D\.13|D\.14|D\.11|SAG').Count -eq 0 -and $gpGd.Count -ge 6) "so_do gio GHI CHU: 1,5 m D.13 f; 6 m/s D.14.5 a; 5 m D.13 c; 20 den 50 Pa D.11; so do chi co hut thi khong co dong cua he cap"
$kGd = DocKq 'gd_sai'; $x3Gd = GdDoc 'gd_x3'
Kiem (@($kGd.loi).Count -eq $gdSai.Count -and $x3Gd.Count -eq $x2Gd.Count -and @(0..($gdSai.Count - 1) | Where-Object { $kGd.loi[$_].ly_do -notmatch $gdSai[$_][1] }).Count -eq 0) "so_do gio dau vao sai: $($gdSai.Count) goi, moi goi mot loi dung cho, khong ve gi ($(@($kGd.loi | ForEach-Object { $_.ly_do }) -join ' | '))"
$kGd = DocKq 'gd_m'; $xGd = GdDoc 'gd_x5'; $sanGd = @($xGd | Where-Object { $_.l -eq 'PCCC_SODO_GIO_TANG' -and $_.k -eq 'LINE' -and $_.p[0][0] -eq 10 } | ForEach-Object { $_.p[0][1] } | Sort-Object)
Kiem ($kGd.ok -and ($sanGd -join ' ') -eq '20 24.2 28.4' -and @(GdChu $xGd '^\+4\.200$').Count -eq 1 -and (GdKhoi $xGd 'VAN_MFD') -eq 0) "so_do gio ban ve met: cung co tren giay, cao do ghi khi khai ($($sanGd -join ' ')) $(GdLoi $kGd)"

# --- khong khai quat: lay so cua phep tinh 13 (hut_khoi) va 14 (PCCC_TT_TANGAP) da chay tren ban ve; khai ten thi so khai de len
# Mat bang tang 1, tang 2-10 nhu ca TA cua thu_cad_tinh.ps1: thang bo, khoang dem, thang may, hanh lang; tuong hai net, cua dung op cua.
$gdOps = New-Object System.Collections.ArrayList
function GdNet($a, $b, $x2, $y2) { [void]$gdOps.Add("{`"op`":`"net`",`"l`":`"TUONG`",`"p`":[[$a,$b],[$x2,$y2]]}") }
foreach ($mb in @(0, 0, '1'), @(40000, 3000, '2-10'), @(80000, 0, 'M\u00c1I')) {
  if ($mb[0] -eq 80000) { GdGhi 'gd_mb' @($gdOps) }
  $x0 = $mb[0]; $y0 = $mb[1]; $cuaGd = @(@(3000, 1000, 3200, 2000), @(4000, 3000, 5000, 3200), @(6200, 1000, 6400, 2100), @(10000, 3000, 11000, 3200)); if ($x0 -eq 0) { $cuaGd += , @(-200, 3500, 0, 4700) }
  foreach ($q in @(0, 0, 3000, 5200), @(3200, 0, 6200, 3000), @(6400, 0, 8400, 3000), @(3200, 3200, 14000, 5200), @(8600, 0, 14000, 3000), @(-200, -200, 14200, 5400)) {
    foreach ($s in @($q[0], $q[1], $q[2], $q[1]), @($q[0], $q[3], $q[2], $q[3]), @($q[0], $q[1], $q[0], $q[3]), @($q[2], $q[1], $q[2], $q[3])) {
      $u = if ($s[1] -eq $s[3]) { 0 } else { 1 }; $z = $s[1 - $u]; $dauGd = $s[$u]
      foreach ($h in @($cuaGd | Where-Object { $_[3 - $u] - $_[1 - $u] -eq 200 -and $z -ge $_[1 - $u] -and $z -le $_[3 - $u] -and $_[$u] -ge $s[$u] -and $_[$u + 2] -le $s[$u + 2] } | Sort-Object { $_[$u] })) {
        if ($u) { GdNet ($x0 + $z) ($y0 + $dauGd) ($x0 + $z) ($y0 + $h[1]) } else { GdNet ($x0 + $dauGd) ($y0 + $z) ($x0 + $h[0]) ($y0 + $z) }; $dauGd = $h[$u + 2] }
      if ($u) { GdNet ($x0 + $z) ($y0 + $dauGd) ($x0 + $z) ($y0 + $s[3]) } else { GdNet ($x0 + $dauGd) ($y0 + $z) ($x0 + $s[2]) ($y0 + $z) }
    }
  }
  foreach ($h in $cuaGd) { if ($h[2] - $h[0] -eq 200) { GdNet ($x0 + $h[0]) ($y0 + $h[1]) ($x0 + $h[2]) ($y0 + $h[1]); GdNet ($x0 + $h[0]) ($y0 + $h[3]) ($x0 + $h[2]) ($y0 + $h[3]) } else { GdNet ($x0 + $h[0]) ($y0 + $h[1]) ($x0 + $h[0]) ($y0 + $h[3]); GdNet ($x0 + $h[2]) ($y0 + $h[1]) ($x0 + $h[2]) ($y0 + $h[3]) } }
  for ($i = 0; $i -lt 10; $i++) { [void]$gdOps.Add("{`"op`":`"net`",`"l`":`"0`",`"p`":[[$($x0 + 100),$($y0 + 2300 + 270 * $i)],[$($x0 + 1300),$($y0 + 2300 + 270 * $i)]]}") }
  foreach ($s in @(300, 600, 'BU\u1ed2NG THANG B\u1ed8', 150), @(3500, 1300, 'KHOANG \u0110\u1ec6M', 200), @(6500, 1500, 'THANG M\u00c1Y', 200), @(7000, 4000, 'H\u00c0NH LANG', 200)) { [void]$gdOps.Add("{`"op`":`"chu`",`"l`":`"0`",`"p`":[$($x0 + $s[0]),$($y0 + $s[1])],`"t`":`"$($s[2])`",`"cao`":$($s[3])}") }
  [void]$gdOps.Add("{`"op`":`"chu`",`"l`":`"0`",`"p`":[$($x0 + 3000),-4000],`"t`":`"M\u1eb6T B\u1eb0NG T\u1ea6NG $($mb[2])`",`"cao`":500}")
}
$gdHkOp = '{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[200000,0],[220000,0],[220000,15000],[200000,15000]]},{"op":"chu","l":"TEN","p":[205000,7000],"t":"H\u1ed8I TR\u01af\u1edcNG T\u1ea6NG 3","cao":300},{"op":"hut_khoi","cua_so":[198000,-2000,222000,17000],"dat":{"HK_TANG":3,"HK_NT_CAO":3.5}}'
GdGhi 'gd_hk' @($gdHkOp)
GdGhi 'gd_ph' @('{"op":"so_do","he":"gio","p":[300000,0]}', '{"op":"so_do","he":"gio","p":[400000,0],"quat":[{"ten":"HK-T1-P","q":77000}]}')
$rGd = ChayKb 'gdkb3' (@('OSMODE', '0') + (GdGoi 'gd_mb') + (GdGoi 'gd_hk') + @('_.ZOOM', '_E', 'PCCC_TT_TANGAP', '-3000,-5000', '56000,11000', '') + (GdGoi 'gd_ph') + (GdXuat 'gd_x6'))
$hGd = @((DocKq 'gd_hk').doc)[0].he[0]; $kGd = DocKq 'gd_ph'; $x6Gd = GdDoc 'gd_x6'; $vGd = GdTrong $x6Gd 299000 -20000 399000 60000; $wGd = GdTrong $x6Gd 399000 -20000 499000 60000; $dGd = @($kGd.doc)
$soGd = { param($ds, $x) @(GdChu $ds ('^' + ([string]$x -replace '(\d)(?=(\d{3})+$)', '$1.') + ' m')).Count }
Kiem ($kGd.ok -and $dGd[0].nguon -eq 'phien' -and $hGd.q -gt 0 -and (& $soGd $vGd $hGd.q) -ge 1 -and $dGd[0].quat -ge 3 -and (GdKhoi $vGd 'QUAT_TANG_AP') -eq 1 -and (GdKhoi $vGd 'QUAT_BU_KHI') -eq 1 -and @(GdChu $vGd '^QU.T B. KH. HK-T1-P$').Count -eq 1 -and (GdBao $kGd 0 'D\.14\.5') -eq 0 -and (GdBao $kGd 0 'ph.p t.nh 14 ch.a t.nh') -eq 1 -and @(GdChu $vGd ('^' + $hGd.co + ' EI30$')).Count -ge 1) "so_do gio khong khai quat: lay he cua phep tinh 13, 14 (hut q=$($hGd.q) co=$($hGd.co); $($dGd[0] | ConvertTo-Json -Compress)) $(GdLoi $kGd)"
Kiem ($dGd[1].nguon -eq 'spec, phien' -and $dGd[1].quat -eq 1 -and (& $soGd $wGd 77000) -eq 1 -and @(GdChu $wGd ('^' + $hGd.co)).Count -ge 1) "so_do gio khai ten he: so khai de len so da tinh, phan con lai lay o phep tinh ($($dGd[1] | ConvertTo-Json -Compress))"
# --- nhieu tang di qua hut_khoi, tang_ap: ham gara, tang 1, tang 2-10, mai (phong ten "HANH LANG" khong ghi tang); roi hai phong khac co va hanh lang khong ten o tang 3
function GdVung([int]$x, [int]$y, [int]$w, [int]$h) { "{`"op`":`"net`",`"l`":`"PCCC_VUNG`",`"kin`":true,`"p`":[[$x,$y],[$($x + $w),$y],[$($x + $w),$($y + $h)],[$x,$($y + $h)]]}" }
function GdTen($x, $y, $chu, $cao) { "{`"op`":`"chu`",`"l`":`"0`",`"p`":[$x,$y],`"t`":`"$chu`",`"cao`":$cao}" }
GdGhi 'gd_nt' (@($gdOps) + @((GdVung -60000 0 40000 20000), (GdTen -45000 9000 'GARA XE \u00d4 T\u00d4' 300), (GdTen -45000 -4000 'M\u1eb6T B\u1eb0NG T\u1ea6NG H\u1ea6M 1' 500), '{"op":"hut_khoi","cua_so":[-64000,-6000,98000,22000],"dat":{"HK_TANG":10}}',
  '{"op":"tang_ap","cua_so":[-64000,-6000,98000,22000],"dat":{"TA_VO":3}}', '{"op":"so_do","he":"gio","p":[200000,0]}', '{"op":"so_do","he":"gio","p":[200000,100000],"quat":[{"ten":"HK-HAM1-G"},{"ten":"B\u00f9 kh\u00ed HK-HAM1-G"},{"ten":"HK-T1-HL"},{"ten":"KHOANG \u0110\u1ec6M"}]}'))
GdGhi 'gd_kc' @((GdVung 0 0 25000 15000), (GdTen 9000 7000 'PH\u00d2NG H\u1eccP 1' 300), (GdVung 25200 0 12000 8000), (GdTen 29000 4000 'PH\u00d2NG H\u1eccP 2' 300), (GdTen 12000 -4000 'M\u1eb6T B\u1eb0NG T\u1ea6NG 1' 500), (GdVung 100000 0 40000 2400), (GdTen 115000 -4000 'M\u1eb6T B\u1eb0NG T\u1ea6NG 3' 500),
  '{"op":"hut_khoi","cua_so":[-4000,-6000,150000,22000],"dat":{"HK_TANG":10}}', '{"op":"so_do","he":"gio","p":[200000,0]}')
[void](ChayKb 'gdkb4' ((GdGoi 'gd_nt') + (GdXuat 'gd_x7'))); [void](ChayKb 'gdkb5' ((GdGoi 'gd_kc') + (GdXuat 'gd_x8')))
$kGd = DocKq 'gd_nt'; $dGd = @($kGd.doc | Where-Object { $_.op -eq 'so_do' }); $x7Gd = GdDoc 'gd_x7'; $vGd = GdTrong $x7Gd 199000 -20000 299000 60000; $wGd = GdTrong $x7Gd 199000 90000 299000 160000
Kiem ($kGd.ok -and $dGd[0].tang.Count -eq 5 -and $dGd[0].tang[0] -match '^H.M 1$' -and $dGd[0].tang[1] -match '^T.NG 1$' -and $dGd[0].tang[2] -match '^T.NG 2$' -and @(GdChu $vGd '^QU.T H.T KH.I HK-T1-HL$' | Where-Object { [Math]::Floor($_.p[0][1] / 4200) -eq 1 }).Count -eq 1 -and @(GdChu $vGd '^QU.T H.T KH.I HK-T2-HL$' | Where-Object { [Math]::Floor($_.p[0][1] / 4200) -eq 2 }).Count -eq 1) "so_do gio lay so nhieu tang: tang cua he theo ten mat bang, quat o tuong ngoai nam dung tang, khong len mai ($($dGd[0].tang -join ', ')) $(GdLoi $kGd)"
Kiem ((GdKhoi $vGd 'VAN_MFD') -eq 4 + 1 + 1 + 1 + 1 + 1 -and (& $yGd $vGd 'QUAT_HUT_KHOI' | Where-Object { $_ -ge 5 } | Measure-Object).Count -eq 1 -and @($dGd[0].canh_bao | Where-Object { $_ -match '^HK-T2-HL.*T.NG 10' }).Count -eq 1) "so_do gio lay so: he quat o tuong khong MFD nhu mat bang; mat bang dung cho nhieu tang thi bao ($(GdKhoi $vGd 'VAN_MFD') MFD)"
$hamGd = @($wGd | Where-Object { $_.p[0][1] -lt 104200 -and $_.p[0][1] -gt 100000 })
Kiem (@(GdChu $hamGd '\d EI60$').Count -ge 5 -and @(GdChu $hamGd '\d EI(30|45)$').Count -eq 0 -and @(GdChu $vGd '^H.T KH.I, B. KH. GARA$').Count -eq 1 -and @(GdChu $vGd '^H.T KH.I, B. KH. H.NH LANG$').Count -eq 1) "so_do gio lay so: ong bu gara EI 60 nhu ong hut (D.13 b), gara va hanh lang hai cot"
Kiem ($dGd[1].tang.Count -eq 3 -and @($dGd[1].canh_bao | Where-Object { $_ -match 'h.t: HK-T1-HL\. .*D\.14\.5' }).Count -eq 1) "so_do gio lay so: khoang dem mang ca tang MAI van ve, he hut khong khai bu thi nhac dung ten ($($dGd[1].tang -join ', '))"
$trGd = @(@($kGd.doc | Where-Object { $_.op -eq 'tang_ap' })[0].he | Where-Object { $_.loai -eq 'KhoangDem' })[0].truc
Kiem ($trGd -and $trGd -ne '200x200' -and @(GdChu $vGd "^$trGd EI120$").Count -ge 1 -and @($dGd[0].canh_bao | Where-Object { $_ -match "^KHOANG .*: m.t b.ng kh.c s. t.nh l.i.*ong $trGd" }).Count -eq 1) "so_do gio lay so: tang_ap chay voi dat thi ghi co truc nhu mat bang, co bao ($trGd)"
$kGd = DocKq 'gd_kc'; $dGd = @($kGd.doc | Where-Object { $_.op -eq 'so_do' }); $x8Gd = GdDoc 'gd_x8'; $coGd = @(GdChu $x8Gd '^SEAG ' | Where-Object { $_.p[0][1] -lt 4200 } | ForEach-Object { $_.n } | Sort-Object -Unique)
Kiem ($kGd.ok -and ($dGd[0].tang -join ',') -match '^T.NG 1,T.NG 3$' -and $coGd.Count -eq 2 -and @($dGd[0].canh_bao | Where-Object { $_ -match '^HK-T1-P .*\d+ x \d+x\d+, \d+ x \d+x\d+' }).Count -eq 1) "so_do gio lay so: hanh lang khong ten o tang 3 khong thanh tang 1-3; he hai phong ghi du hai co mieng ($($dGd[0].tang -join ', '); $($coGd -join ', ')) $(GdLoi $kGd)"
