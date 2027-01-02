# Lenh PCCC_NAPBLOCK (15_THU_VIEN_BLOCK\cad\NapBlock.cs): nap hang loat block vao PCCC_SUU_TAM.dwg. Chay le: chay_thu.ps1 -Chi nap_block. ASCII, CRLF.
# nguon_vat_tu.txt cua bo thu khong tro toi repo nen dich mac dinh la $T\PCCC_SUU_TAM.dwg, khong dung toi ban that.
@'
(defun nbl (ten mau lt lw) (entmake (list '(0 . "LAYER") '(100 . "AcDbSymbolTableRecord") '(100 . "AcDbLayerTableRecord") (cons 2 ten) '(70 . 0) (cons 62 mau) (cons 6 lt) (cons 370 lw))))
(defun nbk (ten co) (entmake (list '(0 . "BLOCK") (cons 2 ten) (cons 70 co) (list 10 nbx 0.0 0.0))))

(setq nbx 0.0)
(defun nbh () (entmake '((0 . "ENDBLK"))))
(defun nbd (x y u v lop them) (entmake (append (list '(0 . "LINE") (cons 8 lop) (list 10 x y 0.0) (list 11 u v 0.0)) them)))
(defun nbi (ten x y lop them) (entmake (append (list '(0 . "INSERT") (cons 8 lop) (cons 2 ten) (list 10 x y 0.0)) them)))
(defun nbs (ten phong rong) (entmake (list '(0 . "STYLE") '(100 . "AcDbSymbolTableRecord") '(100 . "AcDbTextStyleTableRecord") (cons 2 ten) '(70 . 0) '(40 . 0.0) (cons 41 rong) '(50 . 0.0) '(71 . 0) '(42 . 1.0) (cons 3 phong) '(4 . ""))))
(defun nbad (tag x y cao chu kieu lop) (entmake (list '(0 . "ATTDEF") (cons 8 lop) (list 10 x y 0.0) (cons 40 cao) (cons 1 chu) (cons 7 kieu) (cons 3 chu) (cons 2 tag) '(70 . 0))))
(defun nbchung ()
  (entmake '((0 . "LTYPE") (100 . "AcDbSymbolTableRecord") (100 . "AcDbLinetypeTableRecord") (2 . "NET_THU") (70 . 0) (3 . "thu") (72 . 65) (73 . 2) (40 . 15.0) (49 . 10.0) (74 . 0) (49 . -5.0) (74 . 0)))
  (nbl "L_DO" 1 "NET_THU" 50) (nbl "L_XANH" 5 "Continuous" -3) (nbl "L_TAT" -3 "Continuous" -3)
  (nbs "K_TCVN" "vntime.ttf" 1.0) (nbs "K_VNI" "vni-times.ttf" 0.8))
; Nguon A, inch: CON_CHUNG la 2 net ngang + 1 net layer tat + 1 net an, khoi vo danh la 1 net, CON_TT co thuoc tinh, CON_LAN tron net theo layer voi net ByBlock.
(defun nba ( / u)
  (nbchung)
  (nbk "CON_CHUNG" 0) (nbd 0. 0. 1. 0. "0" nil) (nbd 0. 1. 1. 1. "L_XANH" nil) (nbd 0. 0. 0. 1. "L_TAT" nil) (nbd 0. 50. 1. 50. "0" '((60 . 1))) (nbh)
  (nbk "*U" 1) (nbd 0. 0. 3. 0. "0" nil) (setq u (nbh))
  (nbk "CON_TT" 2) (nbd 0. 0. 1. 0. "0" nil) (nbad "SO" 0.5 0.5 0.2 "1" "K_TCVN" "L_XANH") (nbh)
  (setq nbx 100.0) (nbk "CON_LAN" 0) (nbd 100. 0. 101. 0. "0" nil) (nbd 100. 1. 101. 1. "0" '((62 . 0))) (nbh) (setq nbx 0.0)
  (nbk "KHOI_A" 2)
  (nbd 0. 0. 20. 0. "L_DO" nil) (nbd 20. 0. 20. 10. "0" nil) (nbd 20. 10. 0. 10. "L_XANH" '((62 . 3))) (nbd 0. 10. 0. 0. "L_DO" '((62 . 0)))
  (nbi "CON_CHUNG" 5. 5. "L_DO" nil) (nbi "CON_CHUNG" 8. 5. "0" '((62 . 4))) (nbi u 5. 8. "0" nil)
  (nbi "CON_TT" 12. 5. "L_DO" '((66 . 1)))
  (entmake '((0 . "ATTRIB") (8 . "L_XANH") (10 12.5 5.5 0.0) (40 . 0.2) (1 . "B\\U+00B8o") (2 . "SO") (7 . "K_TCVN") (70 . 0))) (entmake '((0 . "SEQEND") (8 . "L_DO")))
  (entmake '((0 . "TEXT") (8 . "L_DO") (10 10. 5. 0.) (11 10. 5. 0.) (40 . 1.0) (1 . "B\\U+00B8o ch\\U+00B8y") (7 . "K_TCVN") (72 . 1) (73 . 2)))
  (nbad "TEN" 1. 1. 0.5 "Kh\\U+00ADi" "K_TCVN" "L_DO")
  (nbh)
  (nbk "KHOI_LAN" 0) (nbd 0. 0. 1. 0. "0" nil) (nbi "CON_LAN" 0. 0. "L_DO" '((62 . 4))) (nbh)
  (nbk "RONG" 0) (nbh)
  (nbk "CHAM" 0) (entmake '((0 . "LWPOLYLINE") (100 . "AcDbEntity") (8 . "0") (100 . "AcDbPolyline") (90 . 2) (70 . 1) (43 . 0.5) (10 -0.0625 0.) (42 . 1.0) (10 0.0625 0.) (42 . 1.0))) (nbh)
  (nbk "CHI_CHU" 0) (entmake '((0 . "TEXT") (8 . "0") (10 0. 0. 0.) (40 . 1.0) (1 . "A"))) (nbh)
  (princ))
; Nguon B, met: CON_CHUNG cung ten ma la vong tron, khoi vo danh cung vay; chu VNI kieu hep 0.8.
(defun nbb ( / u)
  (nbchung)
  (nbk "CON_CHUNG" 0) (entmake '((0 . "CIRCLE") (8 . "L_XANH") (10 0. 0. 0.) (40 . 0.01))) (nbh)
  (nbk "*U" 1) (entmake '((0 . "CIRCLE") (8 . "0") (10 0. 0. 0.) (40 . 0.02))) (setq u (nbh))
  (nbk "KHOI_B" 0) (nbd 7. 3. 7.5 3. "L_DO" nil) (nbd 7.5 3. 7.5 3.25 "L_XANH" nil) (nbi "CON_CHUNG" 7.1 3.1 "0" nil) (nbi u 7.2 3.1 "0" nil)
  (entmake '((0 . "MTEXT") (100 . "AcDbEntity") (8 . "0") (100 . "AcDbMText") (10 7.1 3.2 0.) (40 . 0.02) (41 . 0.0) (71 . 1) (1 . "B\\U+00C1O CHA\\U+00D9Y {\\fArial|b1|i0|c163|p34;\\U+1EE6} {\\f.VnTime|b0|i0|c0|p18;ch\\U+00B8y}") (7 . "K_VNI")))
  (nbh) (princ))
; NBDO <block>: moi doi tuong mot dong, di ca vao khoi con: duong khoi; loai; layer; mau; kieu net; be day; an; diem 10; diem 11 (hoac ban kinh, cao chu); chu hoac ten; kieu chu
(defun nbso (p) (if p (strcat (rtos (car p) 2 2) "," (rtos (cadr p) 2 2)) "-"))
(defun nbdo (ten nhan / e g l n)
  (setvar "DIMZIN" 8) (setq e (entnext (tblobjname "BLOCK" ten)))
  (while e
    (setq g (entget e) l (cdr (assoc 0 g)) n (cdr (assoc 2 g)))
    (princ (strcat "\nNB;" nhan ";" l ";" (cdr (assoc 8 g)) ";" (if (assoc 420 g) "rgb" (itoa (cond ((cdr (assoc 62 g))) (256)))) ";" (cond ((cdr (assoc 6 g))) ("ByLayer")) ";" (itoa (cond ((cdr (assoc 370 g))) (-1))) ";" (itoa (cond ((cdr (assoc 60 g))) (0)))
      ";" (nbso (cdr (assoc 10 g))) ";" (cond ((= l "LINE") (nbso (cdr (assoc 11 g)))) ((assoc 40 g) (rtos (cdr (assoc 40 g)) 2 2)) ("-")) ";" (cond ((= l "INSERT") (vl-string-subst "" "$" n)) ((cdr (assoc 1 (reverse g)))) ("-")) ";" (cond ((cdr (assoc 7 (reverse g)))) ("-")) ";"))
    (if (= l "INSERT") (nbdo n (strcat nhan "/" (cond ((vl-string-search "$con$" n) (substr n (+ 6 (vl-string-search "$con$" n)))) ("vo_danh")))))
    (setq e (entnext e))))
(defun nbbang (loai / r s) (setq r (tblnext loai T) s "") (while r (setq s (strcat s (cdr (assoc 2 r)) ",")) (setq r (tblnext loai))) (princ (strcat "\n" loai "=" s "$")) (princ))
'@ | Set-Content -Encoding ascii "$T\nb.lsp"
$nbNap = '(load "' + ($T -replace '\\', '/') + '/nb.lsp")'
function NbDs($ten, $muc, $ra) { $nbG = @{ muc = @($muc) }; if ($ra) { $nbG.ra = $ra }; $nbG | ConvertTo-Json -Depth 6 -Compress | Set-Content -Encoding utf8 "$T\$ten.json" }
function NbMuc($ra, $so) { [regex]::Match($ra, "NAP $so [^\r\n]*").Value }
function NbDong($ra, $mau) { @([regex]::Matches($ra, 'NB;[^\r\n]*') | ForEach-Object Value | Where-Object { $_ -like $mau }).Count }

# KHOI_CT: block chu thich (annotative) lam o ti le 1:100, co thuoc tinh nhieu dong.
$null = ChayKb 'nb_a' @('INSUNITS', '1', $nbNap, '(nba)', 'DIMTXT', '1', '_.DIMLINEAR', '100,0', '110,0', '105,5', '_.RECTANG', '100,-2', '110,-1', '_.ZOOM', '_E', '-BLOCK', 'KHOI_KT', '100,-2', 'W', '95,-5', '115,10', '',
  'TEXTSTYLE', 'K_TCVN', 'CANNOSCALE', '1:100', '-ATTDEF', 'M', '', 'NHIEU', 'Nhap', 'B\U+00B8o', 'ch\U+00B8y', '', '900,40', 'H', '5', '990,5', '_.RECTANG', '900,0', '1000,50', '_.ZOOM', '_E', '-BLOCK', 'KHOI_CT', 'A', 'Y', 'N', '900,0', 'W', '800,-50', '1100,100', '')
$null = ChayKb 'nb_b' @('INSUNITS', '6', $nbNap, '(nbb)')
'khong phai dwg' | Set-Content -Encoding ascii "$T\nb_hong.dwg"
Copy-Item "$GOC\07_CAD\15_THU_VIEN_BLOCK\01_PCCC\PCCC_DONG.dwg" "$T\nb_dong.dwg"
$nbBam = { (Get-ChildItem "$T\nb_a.dwg", "$T\nb_b.dwg", "$T\nb_dong.dwg" | ForEach-Object { (Get-FileHash $_.FullName).Hash + $_.LastWriteTimeUtc.Ticks }) -join ',' }
$nbTruoc = & $nbBam
$nbDich = "$T\PCCC_SUU_TAM.dwg"
Remove-Item $nbDich -ErrorAction SilentlyContinue

NbDs 'nb_ds1' @(
  @{ tep = 'nb_a.dwg'; khoi = 'KHOI_A'; ten = 'THU_A'; ma = 'bc_khoi'; goc = 'giu' },                # 1 inch -> mm
  @{ tep = "$T\nb_b.dwg"; khoi = 'KHOI_B'; ten = 'THU_B'; goc = 'giua' },                            # 2 met -> mm
  @{ tep = 'nb_a.dwg'; khoi = 'KHOI_A'; ten = 'THU_A2'; rong = 1000; goc = 'duoi' },                 # 3
  @{ tep = 'nb_a.dwg'; khoi = 'KHOI_KT'; ten = 'THU_KT'; cao = 120; goc = @(110, -2) },              # 4 kich thuoc
  @{ tep = 'nb_dong.dwg'; khoi = 'DP_DAU_BAO'; ten = 'THU_DONG'; ma = 'BC_NHIET'; tl = 1 },          # 5 dong
  @{ tep = 'nb_dong.dwg'; khoi = 'DP_DAU_BAO'; ten = 'THU_DONG2'; rong = 77 },                       # 6 dong, doi co
  @{ tep = 'nb_a.dwg'; khoi = 'RONG'; ten = 'THU_RONG' }, @{ tep = 'nb_a.dwg'; khoi = 'CHI_CHU'; ten = 'THU_CHU' },  # 7, 8
  @{ tep = 'nb_a.dwg'; khoi = 'KHONG_CO'; ten = 'THU_KHONG' }, @{ tep = 'nb_a.dwg'; khoi = 'KHOI_A'; ten = 'a/b' },  # 9, 10
  @{ tep = 'nb_hong.dwg'; khoi = 'X'; ten = 'THU_HONG' }, @{ tep = 'nb_mat.dwg'; khoi = 'X'; ten = 'THU_MAT' },      # 11, 12
  @{ tep = 'nb_a.dwg'; khoi = 'KHOI_A'; ten = 'THU_MA'; ma = 'MA_LA' }, @{ tep = 'nb_a.dwg'; khoi = 'KHOI_A'; ten = 'thu_a' },  # 13, 14
  @{ tep = 'nb_a.dwg'; khoi = 'KHOI_A'; ten = 'BC_NHIET' }, @{ tep = 'nb_a.dwg'; khoi = 'KHOI_LAN'; ten = 'THU_LAN'; tl = 1 },  # 15, 16
  @{ tep = 'nb_a.dwg'; khoi = 'CHAM'; ten = 'THU_CHAM'; rong = 100 }, @{ tep = 'nb_a.dwg'; khoi = 'KHOI_CT'; ten = 'THU_CT'; rong = 200 },  # 17, 18
  @{ tep = 'nb|sai.dwg'; khoi = 'X'; ten = 'THU_SAI' })  # 19
$nb1 = ChayKb 'nb_1' @('PCCC_NAPBLOCK', "$T\nb_ds1.json")
Copy-Item $nbDich "$T\nb_lan1.dwg"
Kiem ($nb1 -match 'PCCC_NAPBLOCK nap=8 loi=11 -> ' -and (Test-Path $nbDich)) "nap_block: 8 block vao, 11 muc loi khong lam hong muc khac, dich mac dinh ($([regex]::Match($nb1, 'PCCC_NAPBLOCK nap[^\r\n]*').Value))"
$nbLoi = @{ 6 = 'block .*ng kh.*"tl":1'; 7 = 'r.*ng'; 8 = 'r.*ng'; 9 = 'KHONG_CO'; 10 = '"ten"'; 11 = 'nb_hong'; 12 = 'nb_mat'; 13 = 'MA_LA'; 14 = '"ten"'; 15 = 'PCCC_Blocks'; 19 = 'nb.sai' }
Kiem (@($nbLoi.Keys | Where-Object { (NbMuc $nb1 $_) -notmatch ": .*($($nbLoi[$_]))" }).Count -eq 0) "nap_block: moi muc loi co mot dong ly do"
Kiem ((NbMuc $nb1 1) -like '*" 508 x 254 mm, 13 n*BC_KHOI, 1 *' -and (NbMuc $nb1 2) -like '*" 500 x 250 mm, 5 n*' -and (NbMuc $nb1 3) -like '*" 1000 x 500 mm*' -and (NbMuc $nb1 4) -like '*x 120 mm*') "nap_block: dong bao co co mm, so net ($(NbMuc $nb1 1) | $(NbMuc $nb1 2) | $(NbMuc $nb1 4))"
Kiem ((NbMuc $nb1 16) -match '" 1 x 1 mm, 3 n.*CON_LAN' -and (NbMuc $nb1 1) -notmatch 'CON_') 'nap_block: khoi con tron hai kieu mau ma ban chen co mau rieng thi bao co the lech mau'

# Dem va boc theo ma ghi trong block
'{"ops":[{"op":"dem"},{"op":"boc"}]}' | Set-Content -Encoding ascii "$T\nb_dem.json"
$nbDo = @('ATTREQ', '0', 'ATTDIA', '0', $nbNap, '(nbbang "LAYER")', '-INSERT', "`"$nbDich`"", '0,0', '1', '1', '0', '_.ERASE', 'L', '', '(nbbang "LAYER")', '(nbbang "STYLE")', '(nbbang "BLOCK")')
$nb2 = ChayKb 'nb_2' ($nbDo + @('(nbdo "THU_A" "A")', '(nbdo "THU_B" "B")', '(nbdo "THU_A2" "A2")', '(nbdo "THU_KT" "KT")', '(nbdo "THU_DONG" "D")', '(nbdo "THU_CHAM" "C")', '(nbdo "THU_CT" "CT")',
  '-INSERT', 'THU_A', '1000,1000', '1', '1', '0', '-INSERT', 'THU_A', '3000,1000', '1', '1', '0', '-INSERT', 'THU_DONG', '5000,1000', '1', '1', '0', '-INSERT', 'THU_B', '7000,1000', '1', '1', '0',
  '(progn (princ (strcat "\nTL=" (rtos (cdr (assoc 41 (entget (entlast)))) 2 4) "$")) (princ))',
  '(progn (princ (strcat "\nDONG=" (if (assoc 360 (entget (cdr (assoc 330 (entget (tblobjname "BLOCK" "THU_DONG")))))) "co" "khong") "$")) (princ))', 'PCCC_SPEC', "$T\nb_dem.json",
  'CANNOSCALE', '1:100', '-INSERT', 'THU_CT', '_S', '1', '9000,1000', '0', '(progn (princ (strcat "\nTLCT=" (rtos (cdr (assoc 41 (entget (entlast)))) 2 4) "$")) (princ))'))
$nbLop = @([regex]::Matches($nb2, 'LAYER=([^$]*)\$') | ForEach-Object { $_.Groups[1].Value })
Kiem ($nbLop.Count -eq 2 -and $nbLop[0] -eq $nbLop[1]) "nap_block: chen ca thu vien vao ban ve trong khong sinh layer nao ($($nbLop -join ' -> '))"
Kiem ((NbDong $nb2 'NB;*') -gt 40 -and @([regex]::Matches($nb2, 'NB;[^;]*;[^;]*;([^;]*);') | Where-Object { $_.Groups[1].Value -ne '0' }).Count -eq 0) "nap_block: moi doi tuong, ca trong khoi con va thuoc tinh, o layer 0 ($(NbDong $nb2 'NB;*') doi tuong)"
# Mau, kieu net, be day cua tung net; 25.4 mm mot inch
Kiem ((NbDong $nb2 'NB;A;LINE;0;1;NET_THU;50;0;0,0;508,0;*') -eq 1 -and (NbDong $nb2 'NB;A;LINE;0;256;ByLayer;-1;0;508,0;508,254;*') -eq 1 -and (NbDong $nb2 'NB;A;LINE;0;3;Continuous;-3;0;508,254;0,254;*') -eq 1 -and (NbDong $nb2 'NB;A;LINE;0;0;NET_THU;50;0;0,254;0,0;*') -eq 1) 'nap_block: net theo layer mang dung mau, kieu net, be day cua layer; net layer 0, mau rieng, ByBlock giu nguyen; inch ra mm'
Kiem ((NbDong $nb2 'NB;A;INSERT;0;1;NET_THU;50;0;127,127;-;THU_A*CON_CHUNG;*') -eq 1 -and (NbDong $nb2 'NB;A;INSERT;0;256;ByLayer;-1;0;203.2,127;-;THU_A*CON_CHUNG;*') -eq 1 -and (NbDong $nb2 'NB;A/CON_CHUNG;LINE;0;0;ByBlock;-2;0;0,0;1,0;*') -eq 2 -and (NbDong $nb2 'NB;A/CON_CHUNG;LINE;0;5;Continuous;-3;0;0,1;1,1;*') -eq 2) 'nap_block: net layer 0 trong khoi con van theo layer cua ban chen khoi con'
Kiem ((NbDong $nb2 'NB;A/CON_CHUNG;LINE;0;3;Continuous;-3;0;0,0;0,1;*') -eq 2 -and (NbDong $nb2 'NB;A/CON_CHUNG;*') -eq 6) 'nap_block: net tren layer tat van lay, net an thi bo va khong lam lech co'
Kiem ((NbDong $nb2 'NB;A;ATTRIB;0;5;Continuous;-3;0;317.5,139.7;5.08;*') -eq 1) 'nap_block: thuoc tinh cua khoi con doi cho, doi co, doi mau cung khoi'
# Hai nguon cung co CON_CHUNG va khoi vo danh, khac hinh
Kiem ((NbDong $nb2 'NB;B/CON_CHUNG;CIRCLE;0;5;Continuous;-3;0;0,0;0.01;*') -eq 1 -and (NbDong $nb2 'NB;B/CON_CHUNG;*') -eq 1 -and (NbDong $nb2 'NB;B/vo_danh;CIRCLE;*') -eq 1 -and (NbDong $nb2 'NB;A/vo_danh;LINE;0;0;*;0,0;3,0;*') -eq 1 -and (NbDong $nb2 'NB;?/vo_danh;*') -eq 2) 'nap_block: khoi con, khoi vo danh trung ten khac hinh cua hai nguon khong de nhau'
Kiem ((NbDong $nb2 'NB;B;LINE;0;1;NET_THU;50;0;-250,-125;250,-125;*') -eq 1 -and $nb2 -match 'TL=1\$') 'nap_block: met ra mm, goc giua; don vi block la mm nen INSERT khong tu nhan'
Kiem ((NbDong $nb2 'NB;A2;LINE;0;1;NET_THU;50;0;-500,0;500,0;*') -eq 1) 'nap_block: rong = 1000, goc giua canh duoi'
Kiem ((NbDong $nb2 'NB;KT;DIMENSION;*') -eq 0 -and (NbDong $nb2 'NB;KT;MTEXT;*10.0*') -eq 1 -and (NbDong $nb2 'NB;KT;*') -ge 7) 'nap_block: kich thuoc thanh net va chu, doi co khong lam so do nhay'
Kiem ((NbMuc $nb1 17) -like '*" 100 x 100 mm, 1 n*' -and (NbDong $nb2 'NB;C;LWPOLYLINE;0;256;*;80;*') -eq 1) 'nap_block: co cua cham tron DONUT tinh ca be rong net'
Kiem ((NbMuc $nb1 18) -like '*" 200 x 100 mm, 1 n*' -and $nb2 -match 'TLCT=1\$') 'nap_block: block chu thich thanh block thuong, chen ra dung co mm o moi ti le ban ve'
# Chu
$nbV = { param($x) -join ($x -split ' ' | ForEach-Object { if ($_ -match '^[0-9A-F]{4}$') { [char][Convert]::ToInt32($_, 16) } else { $_ } }) }
$nbBao = & $nbV 'B 00E1 o'; $nbChay = & $nbV 'ch 00E1 y'
Kiem ((NbDong $nb2 "NB;A;TEXT;0;1;*;25.4;$nbBao $nbChay;PCCC_ARIAL;*") -eq 1 -and (NbDong $nb2 "NB;A;ATTRIB;*;$nbBao;PCCC_ARIAL;*") -eq 1 -and (NbDong $nb2 "NB;A;ATTDEF;0;1;*;$(& $nbV 'Kh 01B0 i');PCCC_ARIAL;*") -eq 1) 'nap_block: chu TCVN3 cua TEXT, ATTRIB, ATTDEF ra Unicode, kieu PCCC_ARIAL'
Kiem ((NbDong $nb2 "NB;B;MTEXT;*\W0.8;$(& $nbV 'B 00C1 O') $(& $nbV 'CH 00C1 Y') {\fArial|b1|i0|c0|p34;$(& $nbV '1EE6')} {\fArial|b0|i0|c0|p34;$nbChay};PCCC_ARIAL;*") -eq 1) 'nap_block: MTEXT lan VNI, Unicode, TCVN3: moi doan doi theo phong cua no, giu do hep va net dam'
Kiem ((NbDong $nb2 "NB;CT;ATTDEF;0;*;$nbBao\P$nbChay;PCCC_ARIAL;*") -eq 1) 'nap_block: thuoc tinh nhieu dong cung ra Unicode, kieu PCCC_ARIAL'
Kiem ([regex]::Match($nb2, 'STYLE=([^$]*)\$').Groups[1].Value -notmatch 'K_TCVN|K_VNI') "nap_block: khong keo theo kieu chu cu ($([regex]::Match($nb2, 'STYLE=([^$]*)\$').Groups[1].Value))"
$nbKq = DocKq 'nb_dem'; $nbBoc = @($nbKq.doc | Where-Object gi -eq 'boc')[0]
Kiem ($nbKq.dem.BC_KHOI -eq 2 -and $nbKq.dem.BC_NHIET -eq 1 -and @($nbKq.dem.PSObject.Properties).Count -eq 2 -and @($nbBoc.dong | Where-Object { $_.ma -eq 'BC_KHOI' -and $_.dung -eq 2 -and -not $_.may_doan }).Count -eq 1 -and @($nbBoc.dong | Where-Object { $_.ma -eq 'BC_NHIET' -and $_.dung -eq 1 }).Count -eq 1) "nap_block: dem va boc dung ma ghi trong block (dem=$($nbKq.dem | ConvertTo-Json -Compress))"
Kiem ($nb2 -match 'DONG=co\$' -and (NbMuc $nb1 5) -notmatch 'LAYER|layer') "nap_block: block dong van la block dong ($(NbMuc $nb1 5))"

# Nap lai y nguyen: khong nhan doi. Roi THU_A lay hinh khac (khong con khoi con) va them mot ban chen cua THU_A2 trong thu vien.
NbDs 'nb_ds2' @(@{ tep = 'nb_a.dwg'; khoi = 'KHOI_KT'; ten = 'thu_A'; tl = 1 }, @{ tep = 'nb_dong.dwg'; khoi = 'DP_DAU_BAO'; ten = 'THU_DONG'; ma = 'BC_KHOI'; tl = 1 })
$nbKhoi = { param($r) ([regex]::Match($r, 'BLOCK=([^$]*(?:\$(?:con|cu)\$[^$]*)*)\$').Groups[1].Value -split ',' | Where-Object { $_ -and $_ -notlike '*NAP*' } | Sort-Object) -join ',' }
$nb3 = ChayKb 'nb_3' (@('PCCC_NAPBLOCK', "$T\nb_ds1.json") + $nbDo)
Kiem ((& $nbKhoi $nb2) -like '*THU_A$con$CON_CHUNG*' -and (& $nbKhoi $nb3) -eq (& $nbKhoi $nb2) -and (NbMuc $nb3 1) -match 'thay') "nap_block: nap lan hai cung danh sach, so khoi trong thu vien khong doi ($((& $nbKhoi $nb3) -split ',' | Measure-Object | ForEach-Object Count) khoi)"
'{"ops":[{"op":"chen","ten":"THU_A","p":[0,0]},{"op":"chen","ten":"THU_KHONG_CO","p":[0,0]},{"op":"doc","gi":"thu_vien","t":"thu_a"},{"op":"dem"}]}' | Set-Content -Encoding ascii "$T\nb_chen.json"
$null = ChayKb 'nb_chen' @('INSUNITS', '4', 'PCCC_SPEC', "$T\nb_chen.json"); $nbC = DocKq 'nb_chen'; $nbTv = @($nbC.doc | Where-Object gi -eq 'thu_vien')[0]; $nbCh = @($nbC.doc | Where-Object gi -eq 'chen')[0]
Kiem ($nbCh.ma -eq 'BC_KHOI' -and $nbCh.l -ne '0' -and $nbC.dem.BC_KHOI -eq 1 -and @($nbTv.ds | Where-Object ten -eq 'THU_A').Count -eq 1 -and ($nbTv | ConvertTo-Json -Depth 6) -notmatch 'con\$' -and $nbC.loi.Count -eq 1 -and $nbC.loi[0].ly_do -notmatch 'con\$') "nap_block: chen lay block vua nap, dung ma va layer; danh sach thu vien khong hien khoi con ($($nbCh.ma), $($nbCh.l))"
$nb4 = ChayKb 'nb_4' (@('PCCC_NAPBLOCK', "$T\nb_ds2.json") + $nbDo + @('(nbdo "THU_A" "A")', '(nbdo "THU_A2" "A2")', '-INSERT', 'THU_DONG', '5000,1000', '1', '1', '0', 'PCCC_SPEC', "$T\nb_dem.json"))
$nbK4 = & $nbKhoi $nb4
Kiem ($nbK4 -notmatch 'THU_A\$con\$|\$cu\$' -and $nbK4 -like '*THU_A2$con$CON_CHUNG*' -and (NbDong $nb4 'NB;A;INSERT;*') -eq 0 -and (NbDong $nb4 'NB;A;MTEXT;*') -eq 1 -and (NbDong $nb4 'NB;A2/CON_CHUNG;*') -eq 6 -and (DocKq 'nb_dem').dem.BC_KHOI -eq 1) "nap_block: thay bang hinh khac thi khoi con cu bi don, block khac con nguyen ($nbK4)"

# Ban chen nam san trong tep dich (nguoi dung bay mau): thay hinh thi ban chen theo hinh moi.
$null = ChayKb 'nb_bay' @($nbNap, 'ATTREQ', '0', '(nba)', '-BLOCK', 'THU_X', '0,0', 'W', '-1,-1', '-2,-2', '', '(nbi "KHOI_A" 0. 0. "0" nil)')
NbDs 'nb_ds3' @(@{ tep = 'nb_b.dwg'; khoi = 'KHOI_B'; ten = 'KHOI_A' }) "$T\nb_bay.dwg"
$nb5 = ChayKb 'nb_5' @('PCCC_NAPBLOCK', "$T\nb_ds3.json", $nbNap, '-INSERT', "`"$T\nb_bay.dwg`"", '0,0', '1', '1', '0', '(nbdo "nb_bay" "M")', '(nbbang "BLOCK")')
Kiem ($nb5 -match 'nap=1 loi=0' -and (NbDong $nb5 'NB;M;INSERT;*;KHOI_A;*') -eq 1 -and $nb5 -match 'NB;M/vo_danh;CIRCLE|NB;M/[^;]*;MTEXT' -and $nb5 -notmatch 'BLOCK=[^\r\n]*\$cu\$') 'nap_block: ban chen co san trong tep dich chuyen sang hinh moi'

# Dich dang bi giu: bao ro, giu nguyen ban cu. Khong muc nao dat: khong ghi.
$nbCu = (Get-FileHash $nbDich).Hash
$nbGiu = [IO.File]::Open($nbDich, 'Open', 'Read', 'Read')
try { $nb6 = ChayKb 'nb_6' @('PCCC_NAPBLOCK', "$T\nb_ds1.json") } finally { $nbGiu.Close() }
NbDs 'nb_ds4' @(@{ tep = 'nb_mat.dwg'; khoi = 'X'; ten = 'THU_MAT' })
NbDs 'nb_ds5' @(@{ tep = 'nb_a.dwg'; khoi = 'KHOI_A'; ten = 'THU_A' }) "$T\nb_a.dwg"
$nb7 = ChayKb 'nb_7' @('PCCC_NAPBLOCK', "$T\nb_ds4.json", 'PCCC_NAPBLOCK', "$T\nb_ds5.json")
Kiem ($nb6 -match '\[TKPCCC\] L.i: .*PCCC_SUU_TAM' -and $nb6 -notmatch 'nap=' -and $nb7 -match 'nap=0 loi=1' -and $nb7 -match '"ra" tr' -and (Get-FileHash $nbDich).Hash -eq $nbCu) 'nap_block: dich dang bi giu, hoac khong muc nao dat, hoac dich la ban ve nguon: khong ghi gi'
Kiem ((& $nbBam) -eq $nbTruoc -and -not (Get-ChildItem "$T\*.tam.dwg") -and -not (Get-ChildItem "$env:TEMP\tkpccc_nap_*.dwg" -ErrorAction SilentlyContinue)) 'nap_block: ban ve nguon khong doi mot byte, khong de lai ban chep tam'

# Thu tu ve: WIPEOUT, HATCH dac ve SAU chu roi day xuong duoi bang thu tu ve (khoi chinh va khoi con) phai nam duoi that trong dinh nghia, sau khi chen sang ban ve khac. Kem MA_VT co san, phong ky hieu, kich thuoc o layer khoa, Xref, MINSERT.
@'
(defun nbst (ten / x n d) (setq n 0 x (entget (cdr (assoc 330 (entget (tblobjname "BLOCK" ten))))) d (cdr (assoc 360 x)))
  (if (and d (setq d (dictsearch d "ACAD_SORTENTS"))) (foreach y d (if (= 331 (car y)) (setq n (1+ n))))) (princ (strcat "\nST;" ten "=" (itoa n) ";")) (princ))
(defun nbch (x y chu) (entmake (list '(0 . "TEXT") '(8 . "0") (list 10 x y 0.0) '(40 . 20.0) (cons 1 chu))) (princ))
'@ | Add-Content -Encoding ascii "$T\nb.lsp"
$null = ChayKb 'nb_c' @($nbNap, '(nbchung)', 'OSMODE', '0', 'DIMTXT', '10', 'DIMSCALE', '1',
  '(nbch 10. 10. "TRONG")', '_.WIPEOUT', '0,0', '100,0', '100,50', '0,50', '_C', '_.ZOOM', '_W', '-50,-50', '1500,500', '-BLOCK', 'CHE_TRONG', '0,0', 'W', '-10,-10', '110,60', '',
  '-INSERT', 'CHE_TRONG', '200,0', '1', '1', '0', '(nbch 320. 10. "NGOAI")', '(nbad "TEN" 320. 60. 10. "T" "Standard" "0")', '_.WIPEOUT', '190,-10', '450,-10', '450,90', '190,90', '_C',
  '-BLOCK', 'CHE', '200,0', 'W', '180,-20', '460,100', '',
  '(nbch 510. 10. "DAC")', '_.PLINE', '500,0', '600,0', '600,50', '500,50', '_C', '_.-HATCH', '_P', '_S', '_S', 'L', '', '', '-BLOCK', 'CHE_DAC', '500,0', 'W', '490,-10', '610,60', '',
  '-LAYER', '_M', 'L_KHOA', '', '_.DIMLINEAR', '700,0', '800,0', '750,40', '-LAYER', '_S', '0', '', '_.WIPEOUT', '690,-10', '810,-10', '810,70', '690,70', '_C', '_.RECTANG', '700,-5', '800,0',
  '-BLOCK', 'KT_KHOA', '700,0', 'W', '680,-20', '820,80', '', '-LAYER', '_LO', 'L_KHOA', '',
  '(progn (nbs "K_KH" "symbol.ttf" 1.0) (nbk "SAN_MA" 0) (nbd 0. 0. 100. 0. "0" nil) (nbad "MA_VT" 0. 0. 10. "BC_NHIET" "Standard" "0") (entmake (list (quote (0 . "TEXT")) (quote (8 . "0")) (list 10 0. 0. 0.) (quote (40 . 10.0)) (quote (1 . "W")) (quote (7 . "K_KH")))) (nbh))',
  '(progn (nbk "DAY" 0) (entmake (list (quote (0 . "INSERT")) (quote (100 . "AcDbEntity")) (quote (8 . "0")) (quote (100 . "AcDbMInsertBlock")) (quote (2 . "CHE_TRONG")) (list 10 0. 0. 0.) (quote (70 . 4)) (quote (71 . 1)) (quote (44 . 500.0)))) (nbh))',
  '-XREF', '_A', "`"$T\nb_b.dwg`"", '1000,0', '1', '1', '0', '(progn (nbk "CO_XREF" 0) (nbd 0. 0. 9. 0. "0" nil) (nbi "nb_b" 0. 0. "0" nil) (nbh))',
  'NETLOAD', "`"$T\ThuBlockDong.dll`"", 'THU_THUTU', '(nbst "CHE")', '(nbst "CHE_TRONG")', '(nbst "CHE_DAC")', '(nbdo "CHE" "N")', '(nbdo "CHE_DAC" "ND")', '(nbdo "KT_KHOA" "NK")')
$nbC0 = DocRa 'nb_c'
function NbLoai($ra, $nhan) { @([regex]::Matches($ra, "NB;$nhan;([^;]*);") | ForEach-Object { $_.Groups[1].Value }) -join ',' }
NbDs 'nb_ds6' @(@{ tep = 'nb_c.dwg'; khoi = 'CHE'; ten = 'THU_CHE'; tl = 1 }, @{ tep = 'nb_c.dwg'; khoi = 'CHE_DAC'; ten = 'THU_DAC'; tl = 1 }, @{ tep = 'nb_c.dwg'; khoi = 'KT_KHOA'; ten = 'THU_KHOA'; tl = 1 },
  @{ tep = 'nb_c.dwg'; khoi = 'SAN_MA'; ten = 'THU_SAN'; ma = 'BC_KHOI'; tl = 1 }, @{ tep = 'nb_c.dwg'; khoi = 'DAY'; ten = 'THU_DAY'; rong = 1000 }, @{ tep = 'nb_c.dwg'; khoi = 'CO_XREF'; ten = 'THU_XREF'; tl = 1 })
'{"ops":[{"op":"chen","ten":"THU_CHE","p":[0,0]},{"op":"chen","ten":"THU_DAC","p":[1000,0]},{"op":"chen","ten":"THU_KHOA","p":[2000,0]},{"op":"chen","ten":"THU_SAN","p":[3000,0]}]}' | Set-Content -Encoding ascii "$T\nb_che.json"
$nb8 = ChayKb 'nb_8' @('PCCC_NAPBLOCK', "$T\nb_ds6.json")
$nb9 = ChayKb 'nb_9' @('PCCC_SPEC', "$T\nb_che.json", $nbNap, '(nbdo "THU_CHE" "W")', '(nbdo "THU_DAC" "H")', '(nbdo "THU_KHOA" "K")', '(nbdo "THU_SAN" "S")', '(nbst "THU_CHE")', '(nbst "THU_CHE$con$CHE_TRONG")', '(nbst "THU_DAC")')
Kiem ($nbC0 -match 'ST;CHE=[1-9]' -and $nbC0 -match 'ST;CHE_TRONG=[1-9]' -and $nbC0 -match 'ST;CHE_DAC=[1-9]' -and (NbLoai $nbC0 'N') -notlike 'WIPEOUT,*' -and (NbLoai $nbC0 'N/vo_danh') -eq 'TEXT,WIPEOUT' -and (NbLoai $nbC0 'ND') -notlike 'HATCH,*') "nap_block: nguon cua ca thu tu ve dung canh: net che tao sau chu, bang DRAWORDER day xuong ($(NbLoai $nbC0 'N') | $(NbLoai $nbC0 'N/vo_danh') | $(NbLoai $nbC0 'ND'))"
Kiem ((NbLoai $nb9 'W') -like 'WIPEOUT,*' -and (NbLoai $nb9 'W') -match 'TEXT' -and (NbLoai $nb9 'W') -match 'INSERT' -and $nb9 -match 'ST;THU_CHE=0') "nap_block: WIPEOUT da day xuong duoi thi chen ra van nam duoi chu, khoi con, thuoc tinh ($(NbLoai $nb9 'W'))"
Kiem ((NbLoai $nb9 'W/CHE_TRONG') -eq 'WIPEOUT,TEXT') "nap_block: trong khoi con cung giu thu tu ve ($(NbLoai $nb9 'W/CHE_TRONG'))"
Kiem ((NbLoai $nb9 'H') -like 'HATCH,*' -and (NbLoai $nb9 'H') -match 'TEXT') "nap_block: HATCH dac day xuong duoi van nam duoi chu ($(NbLoai $nb9 'H'))"
Kiem ((NbMuc $nb8 3) -like '*THU_KHOA" *mm,*' -and (NbLoai $nb9 'K') -notmatch 'DIMENSION' -and (NbLoai $nb9 'K') -match '^(LINE|SOLID|MTEXT|INSERT|,)+,WIPEOUT,LWPOLYLINE$') "nap_block: kich thuoc o layer khoa van no duoc, net no ra dung cho cu trong thu tu ve ($(NbLoai $nbC0 'NK') -> $(NbLoai $nb9 'K'); $(NbMuc $nb8 3))"
$nbSan = @((DocKq 'nb_che').doc | Where-Object ten -eq 'THU_SAN')[0]
Kiem ($nbSan.ma -eq 'BC_KHOI' -and $nbSan.l -ne '0' -and (NbDong $nb9 'NB;S;ATTDEF;*') -eq 1) "nap_block: nguon mang san MA_VT khac thi nhan ma cua danh sach, khong them thuoc tinh thu hai ($($nbSan.ma), $($nbSan.l))"
Kiem ((NbDong $nb9 'NB;S;TEXT;*;W;K_KH;*') -eq 1) 'nap_block: chu phong ky hieu giu phong, giu chu'
Kiem ($nb8 -match 'nap=4 loi=2' -and (NbMuc $nb8 5) -match 'MINSERT' -and (NbMuc $nb8 6) -match 'Xref') "nap_block: day MINSERT, Xref bi tu choi kem ly do ($(NbMuc $nb8 5) | $(NbMuc $nb8 6))"

# Lan truoc bi tat ngang, chi con ban .tam: dung lai, khong lap kho rong de len, khong xoa.
Move-Item $nbDich "$T\PCCC_SUU_TAM.tam.dwg"; $nbCu = (Get-FileHash "$T\PCCC_SUU_TAM.tam.dwg").Hash
$nb10 = ChayKb 'nb_10' @('PCCC_NAPBLOCK', "$T\nb_ds6.json")
Kiem ($nb10 -match '\[TKPCCC\] L.i: .*PCCC_SUU_TAM\.tam\.dwg' -and $nb10 -notmatch 'nap=' -and -not (Test-Path $nbDich) -and (Get-FileHash "$T\PCCC_SUU_TAM.tam.dwg").Hash -eq $nbCu) 'nap_block: mat kho ma con ban .tam.dwg thi dung va bao, khong de, khong xoa'
Remove-Item "$T\PCCC_SUU_TAM.tam.dwg"

# Nguon khong don vi, ve met: cao chu tuyet doi \H2.5; trong MTEXT doi theo co block, \H0.5x; va dau gach cheo that giu nguyen. Nap xong khong con nho don vi doan cua nguon da dong.
@'
using System.Collections; using System.Reflection; using Autodesk.AutoCAD.Runtime; using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;
public class NbNho { [CommandMethod("NB_NHO")] public void Nho() {
  IDictionary d = (IDictionary)typeof(TKPCCC.Lenh).GetField("doanUnitless", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
  AcApp.DocumentManager.MdiActiveDocument.Editor.WriteMessage("\nNHO=" + d.Count + ";"); } }
'@ | Set-Content -Encoding ascii "$T\NbNho.cs"
& "$FW\csc.exe" /nologo /target:library /platform:x64 /out:"$T\NbNho.dll" /r:"$env:ACAD_GOC\acdbmgd.dll" /r:"$env:ACAD_GOC\accoremgd.dll" /r:"$T\TKPCCC.Cad.dll" "$T\NbNho.cs"
$null = ChayKb 'nb_h' @('INSUNITS', '0', $nbNap, '(nbk "CAO_CHU" 0)', '(nbd 0. 0. 1. 0. "0" nil)',
  '(entmake (list (quote (0 . "MTEXT")) (quote (100 . "AcDbEntity")) (quote (8 . "0")) (quote (100 . "AcDbMText")) (list 10 0. 1. 0.) (quote (40 . 0.25)) (quote (41 . 0.0)) (quote (71 . 1)) (quote (1 . "AB {\\H2.5;CD} {\\H0.5x;EF} \\\\H9;"))))', '(nbh)',
  '(nbd 0. 0. 30. 20. "0" nil)', '_.ZOOM', '_E')
NbDs 'nb_ds7' @(@{ tep = 'nb_h.dwg'; khoi = 'CAO_CHU'; ten = 'THU_H1' }, @{ tep = 'nb_h.dwg'; khoi = 'CAO_CHU'; ten = 'THU_H2'; tl = 2 })
$nb11 = ChayKb 'nb_11' @('PCCC_NAPBLOCK', "$T\nb_ds7.json", 'NETLOAD', "`"$T\NbNho.dll`"", 'NB_NHO', $nbNap, '-INSERT', "`"$nbDich`"", '0,0', '1', '1', '0', '(nbdo "THU_H1" "H1")', '(nbdo "THU_H2" "H2")')
Kiem ((NbDong $nb11 'NB;H1;MTEXT;*;250;AB {\H2500;CD} {\H0.5x;EF} \\H9;*') -eq 1 -and (NbDong $nb11 'NB;H2;MTEXT;*;0.5;AB {\H5;CD} {\H0.5x;EF} \\H9;*') -eq 1) "nap_block: cao chu tuyet doi trong MTEXT doi theo co block, cao tuong doi giu nguyen ($([regex]::Match($nb11, 'NB;H1;MTEXT[^\r\n]*').Value))"
Kiem ($nb11 -match 'nap=2 loi=0' -and $nb11 -match 'NHO=0;') "nap_block: nguon khong don vi dong roi thi khong con trong bo nho doan don vi ($([regex]::Match($nb11, 'NHO=\d+').Value))"

# dung_thu_vien.ps1 -Ra: thu muc dang co du lieu cua nguoi khac thi dung, khong xoa; thu muc trong hoac cua chinh no thi dung lai. -Dll khong co that nen kich ban dung ngay sau buoc don thu muc, chua mo AutoCAD.
function NbDung($ra) {
  $null = Start-Process powershell -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$GOC\07_CAD\.claude\skills\tkpccc-cad-console\scripts\dung_thu_vien.ps1`" -Dll `"$T\khong_co`" -Ra `"$ra`"" -NoNewWindow -Wait -RedirectStandardOutput "$T\nb_dung.txt" -RedirectStandardError "$T\nb_dung.loi.txt"
  (Get-Content -Raw "$T\nb_dung.loi.txt") -replace '\s+', ' '
}
$null = New-Item -ItemType Directory "$T\nb_la\cu", "$T\nb_trong"; 'giu' | Set-Content "$T\nb_la\cu\cua_toi.txt"
$nbLa = NbDung "$T\nb_la"; $nbTr1 = NbDung "$T\nb_trong"; 'cu' | Set-Content "$T\nb_trong\cu\lan_truoc.txt"; $nbTr2 = NbDung "$T\nb_trong"
Kiem ((Test-Path "$T\nb_la\cu\cua_toi.txt") -and $nbLa -match 'dang co du lieu') 'dung_thu_vien.ps1: -Ra la thu muc dang co du lieu thi dung, bao loi, khong xoa gi'
Kiem ("$nbTr1$nbTr2" -notmatch 'dang co du lieu' -and $nbTr2 -match 'khong_co' -and (Test-Path "$T\nb_trong\moi") -and -not (Test-Path "$T\nb_trong\cu\lan_truoc.txt")) 'dung_thu_vien.ps1: -Ra la thu muc trong, hoac do chinh no tao lan truoc, thi don roi dung lai'
