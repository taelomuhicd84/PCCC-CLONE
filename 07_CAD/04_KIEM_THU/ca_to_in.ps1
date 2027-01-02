# Ca thu thao tac to_in (moi tang moi he mot to, bia, danh muc: 09_PCCC\08_TO_IN\cad\ToIn.cs). Chay le: chay_thu.ps1 -Chi to_in
# Khong dat bien $t, $loi, $c, $f (de bien cua bo thu).
$tiGoc = "$GOC\07_CAD\09_PCCC\08_TO_IN"
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 "/out:$T\ThuToIn.exe" "$tiGoc\cad\ToInLoi.cs" "$tiGoc\04_KIEM_THU\ThuToIn.cs" "$GOC\07_CAD\19_TINH_TOAN_PCCC\05_NEN_TANG_TINH\cad\SoVn.cs"
foreach ($d in @(& "$T\ThuToIn.exe")) { $d; if ($d -match '^LOI') { $loi++ } }
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"; $env:TKPCCC_TT_DIR = "$GOC\07_CAD\19_TINH_TOAN_PCCC"
function TiGhi($ten, $ops) { [IO.File]::WriteAllText("$T\$ten.json", '{"ops":[' + ($ops -join ',') + ']}') }
function TiGoi($ten) { 'PCCC_SPEC'; "$T\$ten.json" }
# Moi net trong Model ra tep: handle|KIEU|layer|ten block hoac chu|x,y cua diem 10 dau|so dinh. $loc: bo net do to_in ve.
function TiXuat($ten) {
  '(progn (setq fTi (open "' + ($T -replace '\\', '/') + "/$ten.txt" + '" "w") sTi (ssget "_X" (list (cons 410 "Model"))) iTi 0) (repeat (sslength sTi) (setq eTi (entget (ssname sTi iTi) (list "TKPCCC_TO")) iTi (1+ iTi) xTi (cdr (assoc 10 eTi))) ' +
  '(princ (strcat (cdr (assoc 5 eTi)) "|" (cdr (assoc 0 eTi)) "|" (cdr (assoc 8 eTi)) "|" (cond ((cdr (assoc 1 eTi))) ((cdr (assoc 2 eTi))) (T "")) "|" (rtos (car xTi) 2 2) "," (rtos (cadr xTi) 2 2) "|" ' +
  '(cond ((cdr (assoc 1000 (cdr (cadr (assoc -3 eTi)))))) (T "")) "\n") fTi)) ' +
  '(setq bTi (tblnext "BLOCK" T) nTi 0) (while bTi (if (wcmatch (cdr (assoc 2 bTi)) "TKPCCC_NEN_*") (setq nTi (1+ nTi))) (setq bTi (tblnext "BLOCK"))) (princ (strcat "NEN|" (itoa nTi) "\n") fTi) (close fTi) (princ))'
}
function TiDoc($ten) { @(Get-Content "$T\$ten.txt" | Where-Object { $_ -notmatch '^NEN' } | ForEach-Object { $o = $_ -split '\|'; [pscustomobject]@{ h = $o[0]; k = $o[1]; l = $o[2]; n = $o[3]; p = $o[4]; d = $o[5] } }) }
function TiNen($ten) { [int]((Get-Content "$T\$ten.txt" | Where-Object { $_ -match '^NEN' }) -split '\|')[1] }
function TiNguoi($ds) { @($ds | Where-Object { $_.d -notmatch '^loai=(khung|nen|hinh)$' }) }
function TiGon($ds) { (@($ds | ForEach-Object { "$($_.h)|$($_.k)|$($_.p)" }) | Sort-Object) -join "`n" }
function TiU($s) { [regex]::Replace($s, '\\[uU]\+?([0-9A-Fa-f]{4})', { param($m) [string][char][Convert]::ToInt32($m.Groups[1].Value, 16) }) }

# Hai tang 30 x 15 m, ten va ti le duoi hinh; bao chay, chua chay, den; mot kich thuoc dinh vi dau bao; mot so do nam rieng; mot dau bao lac khong co ten mat bang.
$tiVe = New-Object System.Collections.ArrayList
foreach ($mb in @(0, '1'), @(60000, '2')) {
  $x = $mb[0]
  foreach ($q in @(0, 0, 30000, 15000), @(200, 200, 29800, 14800), @(10000, 200, 10200, 14800), @(0, 17000, 30000, 17000)) { [void]$tiVe.Add("{`"op`":`"net`",`"l`":`"TUONG`",`"kin`":true,`"p`":[[$($x + $q[0]),$($q[1])],[$($x + $q[2]),$($q[1])],[$($x + $q[2]),$($q[3])],[$($x + $q[0]),$($q[3])]]}") }
  foreach ($q in @(0, 15000), @(30000, 15000), @(0, 0), @(30000, 0)) { [void]$tiVe.Add("{`"op`":`"net`",`"l`":`"TRUC`",`"p`":[[$($x + $q[0]),$($q[1] - 900)],[$($x + $q[0]),$($q[1] + 2200)]]}") }
  [void]$tiVe.Add("{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$($x + 15000),-2600],`"t`":`"M\u1eb6T B\u1eb0NG KI\u1ebeN TR\u00daC T\u1ea6NG $($mb[1])`",`"cao`":500,`"can`":`"giua`"}")
  [void]$tiVe.Add("{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$($x + 15000),-3400],`"t`":`"T\u1ec8 L\u1ec6 1/100`",`"cao`":250,`"can`":`"giua`"}")
  [void]$tiVe.Add("{`"op`":`"dat`",`"ma`":`"BC_KHOI`",`"p`":[[$($x + 5000),4000],[$($x + 5000),11000],[$($x + 20000),4000]]}")
  [void]$tiVe.Add("{`"op`":`"ong`",`"ma`":`"DAY_BC`",`"p`":[[$($x + 5000),4000],[$($x + 5000),11000]]}")
  [void]$tiVe.Add("{`"op`":`"dat`",`"ma`":`"SPR_DAU_DOWN`",`"p`":[[$($x + 7000),6000],[$($x + 15000),6000]]}")
  [void]$tiVe.Add("{`"op`":`"ong`",`"ma`":`"ONG_DN25`",`"p`":[[$($x + 7000),6000],[$($x + 15000),6000]]}")
}
[void]$tiVe.Add('{"op":"dat","ma":"DEN_EXIT","p":[[9000,14000]]}'); [void]$tiVe.Add('{"op":"kt","l":"PCCC_KT","p1":[200,4000],"p2":[5000,4000],"cach":800}')
[void]$tiVe.Add('{"op":"net","l":"PCCC_SODO_BC","p":[[0,60000],[20000,60000],[20000,70000]]}'); [void]$tiVe.Add('{"op":"chu","l":"PCCC_SODO_BC","p":[2000,62000],"t":"T\u1ee6 B\u00c1O CH\u00c1Y","cao":250}')
[void]$tiVe.Add('{"op":"dat","ma":"BC_NHIET","p":[[130000,90000]]}'); [void]$tiVe.Add('{"op":"dem"}')
$tiCt = '"cong_trinh":{"ten":"C\u00d4NG TR\u00ccNH TH\u1eec","dia_chi":"\u0110\u1ecaA CH\u1ec8 TH\u1eec","chu_dau_tu":"CH\u1ee6 \u0110\u1ea6U T\u01af TH\u1eec","don_vi":"\u0110\u01a0N V\u1eca TH\u1eec","giam_doc":"A","chu_tri":"B","the_hien":"C","ngay":"01/2027"}'
$tiHinh = '"hinh":[{"he":"BC","ten":"S\u01a0 \u0110\u1ed2 NGUY\u00caN L\u00dd H\u1ec6 TH\u1ed0NG B\u00c1O CH\u00c1Y","hop":[-1000,59000,21000,71000]}]'
TiGhi 'ti_ve' $tiVe
TiGhi 'ti_1' @("{`"op`":`"to_in`",`"p`":[200000,0],$tiCt,$tiHinh}", '{"op":"dem"}')
TiGhi 'ti_lai' @('{"op":"to_in"}', '{"op":"dem"}')
TiGhi 'ti_de' @('{"op":"to_in","p":[-5000,20000]}', '{"op":"dem"}')
# to BC-01 co goc duoi trai (245360,-74250), ti le 1/100: anh ve them mot dau bao va mot dong chu ngay tren to
TiGhi 'ti_them' @('{"op":"dat","ma":"BC_KHOI","p":[[262000,-54000]]}', '{"op":"chu","l":"GHI CHU","p":[250000,-50000],"t":"GHI CHU CUA TOI","cao":300}')
TiGhi 'ti_ve_goc' @('{"op":"to_in","tra_ve":true}', '{"op":"dem"}')
TiGhi 'ti_sai' @('{"op":"to_in","he":["ABC"]}', '{"op":"to_in","hop":[500000,500000,510000,510000]}', '{"op":"to_in","kho":"A9"}')
[void](ChayKb 'tikb1' ((TiGoi 'ti_ve') + (TiXuat 'ti_x0') + (TiGoi 'ti_1') + (TiXuat 'ti_x1') + @('_.U') + (TiXuat 'ti_xu') + (TiGoi 'ti_1') + (TiXuat 'ti_x1') + (TiGoi 'ti_lai') + (TiXuat 'ti_x2') +
  (TiGoi 'ti_de') + (TiXuat 'ti_x3') + (TiGoi 'ti_sai') + (TiXuat 'ti_x4') + (TiGoi 'ti_them') + (TiXuat 'ti_x5') + (TiGoi 'ti_lai') + (TiXuat 'ti_x6') + (TiGoi 'ti_ve_goc') + (TiXuat 'ti_x7')))
$ti0 = TiDoc 'ti_x0'; $ti1 = TiDoc 'ti_x1'; $ti2 = TiDoc 'ti_x2'; $ti5 = TiDoc 'ti_x5'; $ti6 = TiDoc 'ti_x6'; $ti7 = TiDoc 'ti_x7'
$tk1 = DocKq 'ti_1'; $tkL = DocKq 'ti_lai'; $tk0 = DocKq 'ti_ve'; $tkV = DocKq 'ti_ve_goc'; $r1 = @($tk1.doc)[0]; $rL = @($tkL.doc)[0]
$tiCho = { param($ds) TiGon (TiNguoi $ds) }; $tiDem = { param($k) ($k.dem | ConvertTo-Json -Compress) }
Kiem ($tk1.ok -and (@($r1.to | ForEach-Object { $_.so }) -join ' ') -eq 'BC-01 BC-02 BC-03 CC-01 CC-02 EXEM-01') "to_in so to theo he, so do sau mat bang: $(@($r1.to | ForEach-Object { $_.so }) -join ' ') $($tk1.loi | ConvertTo-Json -Compress)"
$tiTen = @($r1.to | ForEach-Object { $_.ten })
Kiem ($tiTen[0] -eq (TiU 'M\u1eb6T B\u1eb0NG B\u00c1O CH\u00c1Y T\u1ea6NG 1') -and $tiTen[4] -eq (TiU 'M\u1eb6T B\u1eb0NG CH\u1eeeA CH\u00c1Y T\u1ea6NG 2')) "to_in ten to: $($tiTen[0]) / $($tiTen[4])"
Kiem ($r1.to[0].tl -eq 100 -and $r1.to[0].hop[0] -eq 245360 -and $r1.to[0].hop[1] -eq -74250) "to_in ti le tron nho nhat 1/100, cho to: $($r1.to[0].tl) $($r1.to[0].hop -join ',')"
Kiem ((TiGon $ti0) -eq (TiGon (TiDoc 'ti_xu'))) 'to_in mot lenh U tra ban ve y nhu truoc'
Kiem ((& $tiDem $tk0) -eq (& $tiDem $tk1) -and $tk0.dem.BC_KHOI -eq 6) "to_in dem thiet bi truoc = sau: $(& $tiDem $tk0) / $(& $tiDem $tk1)"
$tiH0 = @($ti0 | ForEach-Object { $_.h }); $tiH1 = @(TiNguoi $ti1 | ForEach-Object { $_.h })
Kiem ((($tiH0 | Sort-Object) -join ',') -eq (($tiH1 | Sort-Object) -join ',')) "to_in khong mat, khong them net nao cua nguoi dung: $($tiH0.Count) / $($tiH1.Count)"
$tiNen0 = TiGon @($ti0 | Where-Object { $_.l -in 'TUONG', 'TRUC', 'CHU' }); Kiem ($tiNen0 -eq (TiGon @($ti1 | Where-Object { $_.l -in 'TUONG', 'TRUC', 'CHU' }))) 'to_in nen kien truc goc nam nguyen cho cu'
Kiem ((TiNen 'ti_x1') -eq 2 -and @($ti1 | Where-Object { $_.d -eq 'loai=nen' }).Count -eq 5) "to_in nen chep mot khoi moi tang, moi to mot lan: $(TiNen 'ti_x1') khoi, $(@($ti1 | Where-Object { $_.d -eq 'loai=nen' }).Count) lan chen"
$tiKt = @($ti1 | Where-Object { $_.l -eq 'PCCC_KT' })[0]; Kiem ($tiKt.d -eq 'loai=chuyen') "to_in kich thuoc dinh vi dau bao di theo dau bao: $($tiKt.d)"
Kiem (($r1.canh_bao -join ' ') -match '129790,89790') "to_in bao thiet bi khong co ten mat bang: $($r1.canh_bao -join ' | ')"
Kiem ($tkL.ok -and $ti2.Count -eq $ti1.Count -and (TiNen 'ti_x2') -eq 2 -and (& $tiCho $ti1) -eq (& $tiCho $ti2)) "to_in goi lai khong tham so: khong nhan doi, thiet bi dung cho cu ($($ti1.Count) / $($ti2.Count) net, $(TiNen 'ti_x2') khoi nen) $($tkL.loi | ConvertTo-Json -Compress)"
$kDe = DocKq 'ti_de'; Kiem (-not $kDe.ok -and $kDe.loi[0].ly_do -match '"p":\[' -and (TiGon $ti2) -eq (TiGon (TiDoc 'ti_x3'))) "to_in loi giua chung (cho dat de net co san): bo ca luot, to cu con nguyen: $($kDe.loi[0].ly_do)"
$kSai = DocKq 'ti_sai'; Kiem (@($kSai.loi).Count -eq 3 -and (TiGon $ti2) -eq (TiGon (TiDoc 'ti_x4'))) "to_in dau vao sai: bao loi, ban ve khong doi: $(@($kSai.loi | ForEach-Object { $_.ly_do }) -join ' | ')"
$tiMoi = @($ti5 | Where-Object { $_.h -notin @($ti2 | ForEach-Object { $_.h }) })
Kiem ($tiMoi.Count -eq 2 -and $tkL.dem.BC_KHOI -eq 7 -and @($tiMoi | Where-Object { $m5 = $_; @($ti6 | Where-Object { $_.h -eq $m5.h -and $_.p -eq $m5.p }).Count -eq 1 }).Count -eq 2) "to_in goi lai giu dau bao, chu nguoi dung ve them tren to: $(@($tiMoi | ForEach-Object { $_.k + ' ' + $_.p }) -join '; '), dem $($tkL.dem.BC_KHOI)"
$tiVe7 = @($ti7 | Where-Object { $_.h -in @($tiMoi | ForEach-Object { $_.h }) }); Kiem ($tiVe7.Count -eq 2 -and @($tiVe7 | Where-Object { [double](($_.p -split ',')[0]) -gt 100000 }).Count -eq 0) "to_in tra_ve: net ve them tren to cung ve ban goc: $(@($tiVe7 | ForEach-Object { $_.p }) -join '; ')"
$ti7c = @($ti7 | Where-Object { $_.h -in $tiH0 }); Kiem ($tkV.ok -and (TiGon $ti7c) -eq (TiGon $ti0) -and $ti7.Count -eq $ti0.Count + 2 -and (TiNen 'ti_x7') -eq 0) "to_in tra_ve: thiet bi ve dung cho goc, to xoa het ($($ti7.Count) net, $(TiNen 'ti_x7') khoi nen)"

# Khung cua nguoi dung (A2, the TEN_BV, SO_BV, CONG_TY co chu san), chi he BC, dau so FA; goi lai khong tham so phai nho; trung ten; o dai qua khung.
$tiKhung = @('(entmake (list (cons 0 "BLOCK") (cons 2 "KHUNG_NHA") (cons 70 2) (list 10 0 0 0)))',
  '(entmake (list (cons 0 "LWPOLYLINE") (cons 100 "AcDbEntity") (cons 100 "AcDbPolyline") (cons 90 4) (cons 70 1) (list 10 0 0) (list 10 840 0) (list 10 840 594) (list 10 0 594)))',
  '(entmake (list (cons 0 "ATTDEF") (list 10 700 90 0) (cons 40 5) (cons 1 "") (cons 3 "ten") (cons 2 "TEN_BV") (cons 70 0)))', '(entmake (list (cons 0 "ATTDEF") (list 10 700 60 0) (cons 40 5) (cons 1 "") (cons 3 "so") (cons 2 "SO_BV") (cons 70 0)))',
  '(entmake (list (cons 0 "ATTDEF") (list 10 700 30 0) (cons 40 5) (cons 1 "CTY MAU") (cons 3 "don vi") (cons 2 "DON_VI") (cons 70 0)))', '(entmake (list (cons 0 "ENDBLK")))')
function TiThe($ten) {
  '(progn (setq fTi (open "' + ($T -replace '\\', '/') + "/$ten.txt" + '" "w") sTi (ssget "_X" (list (cons 2 "KHUNG_NHA"))) iTi 0) (repeat (if sTi (sslength sTi) 0) (setq eTi (entnext (ssname sTi iTi)) iTi (1+ iTi)) ' +
  '(while (= "ATTRIB" (cdr (assoc 0 (entget eTi)))) (princ (strcat (cdr (assoc 2 (entget eTi))) "=" (cdr (assoc 1 (entget eTi))) "|") fTi) (setq eTi (entnext eTi))) (princ "\n" fTi)) (close fTi) (princ))'
}
$tiHop = '"hop":[[-1000,-4000,31000,18000],[59000,-4000,91000,18000]]'
TiGhi 'ti_trung' @("{`"op`":`"to_in`",$tiHop,`"ten`":[`"T\u1ea6NG 1`",`"T\u1ea6NG 1`"]}")
TiGhi 'ti_khung' @("{`"op`":`"to_in`",`"khung`":`"KHUNG_NHA`",`"o_ve`":[20,20,690,580],`"he`":[`"BC`"],`"dau_so`":{`"BC`":`"FA`"},$tiHop,`"ten`":[`"T\u1ea6NG A`",`"T\u1ea6NG B`"]}", '{"op":"dem"}')
TiGhi 'ti_dai' @(('{"op":"to_in","khung":"TKPCCC_KHUNG_A3","cong_trinh":{"ten":"' + ('CONG TRINH CO TEN RAT DAI ' * 12) + '"}}'))
[void](ChayKb 'tikb2' ((TiGoi 'ti_ve') + (TiXuat 'ti_y0') + $tiKhung + (TiGoi 'ti_trung') + (TiXuat 'ti_y1') + (TiGoi 'ti_khung') + (TiThe 'ti_t1') + (TiGoi 'ti_lai') + (TiThe 'ti_t2') + (TiXuat 'ti_y2') + (TiGoi 'ti_dai')))
$kTr = DocKq 'ti_trung'; Kiem (-not $kTr.ok -and $kTr.loi[0].ly_do -match 'BC\|' -and (TiGon (TiDoc 'ti_y0')) -eq (TiGon (TiDoc 'ti_y1'))) "to_in hai tang trung ten: bao loi, khong ve: $($kTr.loi[0].ly_do)"
$tiT1 = @(Get-Content "$T\ti_t1.txt" | Sort-Object); $tiT2 = @(Get-Content "$T\ti_t2.txt" | Sort-Object); $kKh = DocKq 'ti_khung'
Kiem ($kKh.ok -and $tiT1.Count -eq 2 -and ($tiT1 -join ' ') -match 'SO_BV=FA-01\|DON_VI=CTY MAU' -and ($tiT1 -join ' ') -match 'SO_BV=FA-02' -and ($tiT1 -join ' ') -notmatch 'TEN_BV=\|') "to_in khung nguoi dung: dien ten, so; chu san cua khung con nguyen: $($tiT1 -join ' ') $($kKh.loi | ConvertTo-Json -Compress)"
Kiem (($tiT1 -join ' ') -eq ($tiT2 -join ' ') -and @(TiDoc 'ti_y2' | Where-Object { $_.n -match '^SPR' -and $_.d -eq '' }).Count -eq @(TiDoc 'ti_y0' | Where-Object { $_.n -match '^SPR' }).Count) "to_in goi lai nho khung, he, dau so da khai"
$kD = DocKq 'ti_dai'; Kiem ($kD.ok -and (@($kD.doc)[0].canh_bao -join ' ') -match (TiU 'd\u00e0i qu\u00e1 khung')) "to_in bao chu tran o khung ten"
