# Thao tac spec "chen" + doc gi:"thu_vien" (15_THU_VIEN_BLOCK\cad\ChenBlock.cs). Chay le: chay_thu.ps1 -Chi chen. ASCII, CRLF.
# Kho block rieng cua ca nay: $T\07_CAD\15_THU_VIEN_BLOCK (nguon_vat_tu.txt dang tro toi $T\goc), xoa o cuoi de cac ca khac doc ban canh DLL nhu cu.
$chKho = "$T\07_CAD\15_THU_VIEN_BLOCK"
New-Item -ItemType Directory "$chKho\01_PCCC", "$chKho\02_ONG_GIO" | Out-Null
Copy-Item "$GOC\07_CAD\15_THU_VIEN_BLOCK\01_PCCC\PCCC_Blocks.dwg", "$GOC\07_CAD\15_THU_VIEN_BLOCK\01_PCCC\PCCC_DONG.dwg", "$GOC\07_CAD\15_THU_VIEN_BLOCK\01_PCCC\block_alias.json" "$chKho\01_PCCC"
Copy-Item "$GOC\07_CAD\15_THU_VIEN_BLOCK\02_ONG_GIO\ONG_GIO.dwg" "$chKho\02_ONG_GIO"
# KH4: block con cua CHI_TIET_LONG duoc gan ma qua block_alias.json
$chAlias = Get-Content -Raw -Encoding UTF8 "$chKho\01_PCCC\block_alias.json" | ConvertFrom-Json
$chAlias | Add-Member 'KH4' 'BC_KHOI'; $chAlias | ConvertTo-Json | Set-Content -Encoding utf8 "$chKho\01_PCCC\block_alias.json"
function ChGoi($ten, $ops) { @{ ops = @($ops) } | ConvertTo-Json -Depth 8 -Compress | Set-Content -Encoding utf8 "$T\$ten.json" }
function ChLoi($kq, $i) { (@($kq.loi | Where-Object { $_.i -eq $i }) | ForEach-Object ly_do) -join '' }
# Ten khoa cua doi tuong JSON, theo thu tu ABC
function ChKhoa($x) { if ($x) { @($x.PSObject.Properties | ForEach-Object Name | Sort-Object) -join ',' } else { '' } }
# CHDO: moi INSERT mot dong: layer, diem, goc (do), ti le X Y, so net DANG HIEN, khung cac net do trong dinh nghia (mm), tong kiem theo toa do.
@'
(defun chso (v) (rtos v 2 3))
(defun chdo ( / ss i d b g k x0 y0 x1 y1 n p q)
  (setq ss (ssget "X" '((0 . "INSERT"))) i (if ss (sslength ss) 0))
  (while (> i 0)
    (setq i (1- i) d (entget (ssname ss i)) b (tblobjname "BLOCK" (cdr (assoc 2 d))) n 0 q 0.0 x0 1e9 y0 1e9 x1 -1e9 y1 -1e9)
    (while (setq b (entnext b))
      (setq g (entget b))
      (if (and (/= 1 (cdr (assoc 60 g))) (/= "ATTDEF" (cdr (assoc 0 g))))
        (progn (setq n (1+ n))
          (if (= "LINE" (cdr (assoc 0 g)))
            (foreach k '(10 11) (setq p (cdr (assoc k g)) q (+ q (* (car p) (cadr p)) (car p) (* 2 (cadr p))) x0 (min x0 (car p)) y0 (min y0 (cadr p)) x1 (max x1 (car p)) y1 (max y1 (cadr p))))))))
    (princ (strcat "\nCHDO;" (cdr (assoc 8 d)) ";" (chso (cadr (assoc 10 d))) ";" (chso (caddr (assoc 10 d))) ";" (chso (/ (* 180 (cdr (assoc 50 d))) pi)) ";" (rtos (cdr (assoc 41 d)) 2 6) ";" (rtos (cdr (assoc 42 d)) 2 6) ";" (itoa n) ";" (chso x0) ";" (chso y0) ";" (chso x1) ";" (chso y1) ";" (chso q) ";"))
    (setq k (ssname ss i))
    (if (= 1 (cdr (assoc 66 d)))
      (while (and (setq k (entnext k)) (= "ATTRIB" (cdr (assoc 0 (setq g (entget k))))))
        (princ (strcat "\nCHTT;" (cdr (assoc 2 g)) "=" (cdr (assoc 1 g)) ";")))))
  (princ))
'@ | Set-Content -Encoding ascii "$T\chdo.lsp"
$chNap = '(load "' + ($T -replace '\\', '/') + '/chdo.lsp")'
function ChDo($ra) { @([regex]::Matches($ra, 'CHDO;([^\r\n]*);') | ForEach-Object { , @($_.Groups[1].Value -split ';') }) }

# PCCC_SUU_TAM.dwg gia: khung ten co TAG, mot block trung ten BC_KHOI, va block dong mau Autodesk (co tham so gioi han tri).
$chMau = "$env:ACAD_GOC\Sample\en-us\Dynamic Blocks"
$null = ChayKb 'chkho' @('ATTDIA', '0', 'ATTREQ', '0', '-INSERT', "`"$chMau\Civil - Metric.dwg`"", '0,0', '1', '1', '0', '_.ERASE', 'L', '',
  '-INSERT', "`"$chMau\Architectural - Metric.dwg`"", '0,0', '1', '1', '0', '_.ERASE', 'L', '',
  '-ATTDEF', '', 'TEN_BV', 'Ten ban ve', 'CHUA DAT', '100,100', '50', '0', '-ATTDEF', '', 'TY_LE', 'Ty le', '1:100', '100,20', '50', '0', 'RECTANG', '0,0', '800,200', '_.ZOOM', '_W', '-100,-100', '1000,400',
  '-BLOCK', 'CHI_TIET_KHUNG', '0,0', 'W', '-10,-10', '900,300', '', 'RECTANG', '0,0', '55,55', '-BLOCK', 'BC_KHOI', '0,0', 'L', '',
  'RECTANG', '0,0', '90,30', '-BLOCK', 'KH', '0,0', 'L', '', 'RECTANG', '0,0', '40,40', '-BLOCK', 'KH2', '0,0', 'L', '', 'RECTANG', '0,0', '50,50', '-BLOCK', 'KH3', '0,0', 'L', '', 'RECTANG', '0,0', '50,50', '-BLOCK', 'KH4', '0,0', 'L', '',
  '-INSERT', 'KH', '300,0', '1', '1', '0', '-INSERT', 'KH2', '500,0', '1', '1', '0', '-INSERT', 'KH3', '600,0', '1', '1', '0', '-INSERT', 'KH4', '700,0', '1', '1', '0', '-BLOCK', 'CHI_TIET_LONG', '0,0', 'W', '-10,-10', '900,300', '')
Copy-Item "$T\chkho.dwg" "$chKho\01_PCCC\PCCC_SUU_TAM.dwg"

# --- doc thu vien ---
ChGoi 'chdoc' @(@{ op = 'doc'; gi = 'thu_vien'; tu = 'PCCC_DONG'; t = 'dp_' }, @{ op = 'doc'; gi = 'thu_vien'; tu = 'pccc_dong.dwg' }, @{ op = 'doc'; gi = 'thu_vien'; t = "$([char]0x0110)$([char]0x1EA6)U B$([char]0xC1)O kh$([char]0xF3)i" },
  @{ op = 'doc'; gi = 'thu_vien'; tu = 'ONG_GIO' }, @{ op = 'doc'; gi = 'thu_vien'; tu = 'PCCC_SUU_TAM' }, @{ op = 'doc'; gi = 'thu_vien' }, @{ op = 'doc'; gi = 'thu_vien'; t = 'dg_' })
$null = ChayKb 'chdocb' @('PCCC_SPEC', "$T\chdoc.json")
$chD = DocKq 'chdoc'
$chDong = @($chD.doc[0].ds) + @($chD.doc[6].ds)   # mot lan tra toi da 40 dong
$chTrang = @($chD.doc[0].ds | ForEach-Object { $chB = $_; if ($chB.trang_thai -is [array]) { $chB.trang_thai | ForEach-Object { "$($chB.ten)|$_=$($chB.ma)" } } else { $chB.trang_thai.PSObject.Properties | Where-Object { $_.MemberType -eq 'NoteProperty' } | ForEach-Object { "$($chB.ten)|$($_.Name)=$($_.Value)" } } } | Sort-Object)
$chMong = @($chAlias.PSObject.Properties | Where-Object { $_.Name -like 'DP_*|*' } | ForEach-Object { "$($_.Name)=$($_.Value)" }) + 'DP_CUA_NGAN_CHAY|1 canh=CUA_CC', 'DP_CUA_NGAN_CHAY|2 canh=CUA_CC' | Sort-Object
Kiem ($chD.ok -and $chD.doc[1].n -eq 42 -and $chD.doc[1].con -eq 2 -and @($chD.doc[1].con_ten).Count -eq 2 -and $chDong.Count -eq 42) "doc thu_vien: PCCC_DONG du 42 block, 40 dong day du + 2 ten o con_ten (n=$($chD.doc[1].n) con=$($chD.doc[1].con) gom=$($chDong.Count))"
Kiem ($chMong.Count -gt 90 -and ($chTrang -join ';') -eq ($chMong -join ';')) "doc thu_vien: trang thai va ma cua DP_* dung bang block_alias.json ($($chTrang.Count) / $($chMong.Count) trang thai)"
$chTim = @($chD.doc[2].ds | ForEach-Object ten)
Kiem ($chTim -contains 'DP_DAU_BAO' -and $chTim -contains 'BC_KHOI' -and $chTim -notcontains 'DP_DEN') "doc thu_vien t co dau, chu hoa: tim theo ten vat tu cua ma ($($chTim -join ','))"
$chOng = @($chD.doc[3].ds | Where-Object ten -eq 'HK_ONG')[0]; $chCo = @($chD.doc[3].ds | Where-Object ten -eq 'HK_CO')[0]
Kiem ($chD.doc[3].n -eq 9 -and "$($chOng.co)" -eq '1000 400' -and "$($chOng.so.Dai),$($chOng.so.Rong)" -eq '1000 (0..),400 (0..)' -and (@($chCo.trang_thai) -join ',') -eq 'Cong 90,Vat 90,Cong 45,Vat 45') "doc thu_vien ONG_GIO: 9 block, HK_ONG co 1000 x 400, tham so Dai Rong, HK_CO 4 trang thai (co=$($chOng.co))"
$chKhung = @($chD.doc[4].ds | Where-Object ten -eq 'CHI_TIET_KHUNG')[0]
Kiem ("$($chKhung.co)" -eq '800 200' -and (@($chKhung.tt | Sort-Object) -join ',') -eq 'TEN_BV,TY_LE') "doc thu_vien PCCC_SUU_TAM: co 800 x 200, hai TAG (co=$($chKhung.co) tt=$($chKhung.tt))"
$chGieng = @($chD.doc[4].ds | Where-Object ten -eq 'Manhole - Metric')[0]
Kiem ($chGieng.so.Radius -match '\(300\.\.6000 b') "doc thu_vien: khoang cho phep cua tham so (Radius $($chGieng.so.Radius))"
"doc thu vien: $($chD.ms) ms; co khoang: $(@($chD.doc[4].ds | Where-Object so | ForEach-Object { $_.ten + ' ' + ($_.so | ConvertTo-Json -Compress) }) -join ' ; ')"

# --- moi block cua PCCC_DONG.dwg o tung trang thai, dem, boc ---
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"
$chOps = @(); $chDem = @{}
foreach ($chB in ($chDong | Sort-Object ten)) {
  $chS = @(if (-not $chB.trang_thai) { '' } elseif ($chB.trang_thai -is [array]) { $chB.trang_thai } else { $chB.trang_thai.PSObject.Properties | ForEach-Object Name })
  foreach ($chX in $chS) {
    $chO = @{ op = 'chen'; ten = $chB.ten; p = @((($chOps.Count % 14) * 3000), ([int][Math]::Floor($chOps.Count / 14) * 3000)) }
    if ($chX) { $chO.trang_thai = $chX }
    $chOps += $chO
    $chM = $chAlias."$($chB.ten)|$chX"; if (-not $chM) { $chM = $chAlias."$($chB.ten)" }
    if ($chM) { $chDem[$chM] = 1 + $chDem[$chM] }
  } }
$chSo = $chOps.Count
ChGoi 'chhet' ($chOps + @{ op = 'dem' } + @{ op = 'anh'; rong = 1600 })
ChGoi 'chboc' @(@{ op = 'boc' })
$chRa = ChayKb 'chhetb' @($chNap, 'PCCC_SPEC', "$T\chhet.json", '(chdo)', 'PCCC_SPEC', "$T\chboc.json")
$chH = DocKq 'chhet'; $chC = ChDo $chRa
$chThuc = ChKhoa $chH.dem; $chSai = @($chDem.Keys | Where-Object { $chH.dem.$_ -ne $chDem[$_] })
Kiem ($chH.ok -and $chSo -gt 130 -and $chH.ve -eq $chSo -and $chC.Count -eq $chSo) "chen ca 42 block dong o moi trang thai: $($chH.ve) / $chSo, INSERT tren ban ve $($chC.Count) ($($chH.ms) ms; loi $($chH.loi | ConvertTo-Json -Compress))"
Kiem ($chSai.Count -eq 0 -and $chThuc -eq ((@($chDem.Keys) | Sort-Object) -join ',')) "dem ra dung ma theo trang thai cua block_alias.json ($($chDem.Count) ma; lech: $($chSai -join ','))"
# boc suy ra them vat tu (to hop chuong den nut...) nen so voi ban ve dat dung cac ma do bang thao tac dat.
$chVt = 0
ChGoi 'chdat' (@($chDem.Keys | ForEach-Object { $chM = $_; 1..$chDem[$chM] | ForEach-Object { $chVt++; @{ op = 'dat'; ma = $chM; p = @(($chVt * 3000), 0) } } }) + @{ op = 'boc' })
$null = ChayKb 'chdatb' @('PCCC_SPEC', "$T\chdat.json")
# cong theo ma: block dong tach dong theo chung loai
function ChBoc($kq) { @(@($kq.doc | Where-Object gi -eq 'boc')[0].dong | Group-Object ma | ForEach-Object { "$($_.Name)=$(($_.Group | Measure-Object dung -Sum).Sum)" } | Sort-Object) }
$chBa = ChBoc (DocKq 'chboc'); $chBb = ChBoc (DocKq 'chdat')
$chSaiB = @($chBb | Where-Object { $chBa -notcontains $_ })
Kiem ($chBb.Count -ge $chDem.Count -and $chSaiB.Count -eq 0) "boc: moi dong khoi luong bang ban ve dat cung ma bang block tinh ($($chBb.Count) dong; lech: $($chSaiB -join ','))"
# Trang thai cua DG_* khong co ma: bo net dang hien phai khac nhau giua cac trang thai cung block.
$chNet = @{}; for ($chVt = 0; $chVt -lt [Math]::Min($chSo, $chC.Count); $chVt++) { if ($chOps[$chVt].trang_thai) { $chNet["$($chOps[$chVt].ten)"] += @(, ($chC[$chVt][6..11] -join ' ')) } }
$chTrung = @($chNet.Keys | Where-Object { $_ -like 'DG_*' -and @($chNet[$_] | Select-Object -Unique).Count -ne $chNet[$_].Count })
Kiem ($chNet.Count -gt 15 -and $chTrung.Count -eq 0) "DG_*: moi trang thai hien bo net rieng (trung: $($chTrung -join ','))"
"Anh: $($chH.anh)"

# --- co, lat, xoay, thuoc tinh, layer, nhieu diem ---
ChGoi 'chco' @(
  @{ op = 'chen'; ten = 'HK_ONG'; p = @(1000, 2000); goc = 90; lat = $true; so = @{ Dai = 2500; Rong = 630 } },
  @{ op = 'chen'; ten = 'hk_con'; p = @(9000, 0); tl = 2; so = @{ Dai = 400; Rong1 = 500; Rong2 = 300 } },
  @{ op = 'chen'; ten = 'DG_ONG'; p = @(@(0, 9000), @(5000, 9000)); so = @{ Dai = 3000; Rong = 800 }; trang_thai = 'NEP c'; l = 'ONG_THU' },
  @{ op = 'chen'; ten = 'CHI_TIET_KHUNG'; p = @(20000, 0); tt = @{ ten_bv = "M$([char]0x1EB7)t b$([char]0x1EB1)ng"; TY_LE = '1:50' } },
  @{ op = 'chen'; ten = 'BC_NHIET'; p = @(30000, 0) }, @{ op = 'dat'; ma = 'BC_NHIET'; p = @(31000, 0) },
  @{ op = 'chen'; ten = 'DP_DAU_PHUN'; trang_thai = 'Gan tuong'; p = @(32000, 0) }, @{ op = 'dat'; ma = 'SPR_DAU_SIDE'; p = @(33000, 0) }, @{ op = 'dem' },
  @{ op = 'anh'; rong = 1280; hop = @(-1000, -1500, 22000, 11000) })
$chRa = ChayKb 'chcob' @($chNap, 'PCCC_SPEC', "$T\chco.json", '(chdo)')
$chH = DocKq 'chco'; $chC = ChDo $chRa
function ChMot($i) { if ($chC.Count -gt $i) { $chC[$i] -join ';' } else { '' } }
Kiem ($chH.ok -and $chH.ve -eq 9 -and $chC.Count -eq 9) "chen co, lat, xoay, thuoc tinh: 9 block (ve=$($chH.ve); loi $($chH.loi | ConvertTo-Json -Compress))"
Kiem ((ChMot 0) -like '0;1000.000;2000.000;90.000;1.000000;-1.000000;4;0.000;-315.000;2500.000;315.000;*') "HK_ONG Dai 2500 Rong 630, xoay 90, lat: $(ChMot 0)"
Kiem ((ChMot 1) -like '0;9000.000;0.000;0.000;2.000000;2.000000;4;0.000;-250.000;400.000;250.000;*') "HK_CON Dai 400, 500 -> 300, tl 2: $(ChMot 1)"
Kiem ((ChMot 2) -like 'ONG_THU;0.000;9000.000;*;-400.000;3020.000;400.000;*' -and (ChMot 3) -like 'ONG_THU;5000.000;9000.000;*;-400.000;3020.000;400.000;*') "DG_ONG hai diem, layer rieng, nep C (khong nho bich): $(ChMot 2)"
Kiem ("$($chH.hop[3])" -eq '9400') "hop chi tinh net dang hien: mep tren DG_ONG nep C la 9400, khong lay bich TDC dang an (hop=$($chH.hop))"
Kiem ($chRa -match "CHTT;TEN_BV=M$([char]0x1EB7)t b$([char]0x1EB1)ng;" -and $chRa -match 'CHTT;TY_LE=1:50;') 'dien thuoc tinh theo TAG, khong phan biet hoa thuong'
Kiem ($chC.Count -eq 9 -and $chC[5][0] -eq $chC[6][0] -and $chC[7][0] -eq $chC[8][0] -and $chC[5][0] -ne $chC[7][0] -and $chC[5][0] -ne '0' -and $chC[4][0] -eq '0') "khong ghi l: layer theo he cua ma nhu thao tac dat, khong co ma thi 0 ($($chC[5][0]), $($chC[7][0]))"
Kiem ($chH.dem.BC_NHIET -eq 2 -and $chH.dem.SPR_DAU_SIDE -eq 2) "dem chen chung voi dat: BC_NHIET=$($chH.dem.BC_NHIET) SPR_DAU_SIDE=$($chH.dem.SPR_DAU_SIDE)"
"Anh: $($chH.anh)"

# --- dau phun hai hinh: mat bang block theo ma, so do block <ma>_SD; MA_VT nhu nhau; mui ten chieu nuoc, truc ong dung khong dem ---
ChGoi 'chsd' @(@{ op = 'dat'; ma = 'SPR_DAU_UP'; p = @(0, 0) }, @{ op = 'dat'; ma = 'NUOC_MUI_TEN'; p = @(0, 2000) }, @{ op = 'dat'; ma = 'NUOC_TRUC_DUNG'; p = @(0, 4000) }, @{ op = 'dat'; ma = 'VAN_DIEN_TU'; p = @(0, 6000) },
  @{ op = 'so_do'; he = 'bc'; toi_da = 25; p = @(60000, 0); zone = @(@{ dem = @{ SPR_DAU_UP = 5; SPR_DAU_DOWN = 7; SPR_CTDC = 1 } }, @{ dem = @{ BC_KHOI = 3 } }) }, @{ op = 'dem' }, @{ op = 'boc' })
$chRa = ChayKb 'chsdb' @('PCCC_SPEC', "$T\chsd.json", 'PCCC_KYHIEU', '', '0,-20000', '', '(progn (setq ss (ssget "X" (list (cons 0 "INSERT") (cons 2 "SPR_DAU_*"))) i 0) (repeat (sslength ss) (setq e (ssname ss i) i (1+ i)) (princ (strcat "\nCHSD;" (cdr (assoc 2 (entget e))) "=" (cdr (assoc 1 (entget (entnext e)))) ";"))) (princ))')
$chH = DocKq 'chsd'; $chBa = ChBoc $chH
$chTen = (@([regex]::Matches($chRa, 'CHSD;(SPR_[^;]*);') | ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique) -join ',')
Kiem ($chH.ok -and $chTen -eq 'SPR_DAU_DOWN_SD=SPR_DAU_DOWN,SPR_DAU_UP_SD=SPR_DAU_UP,SPR_DAU_UP=SPR_DAU_UP') "dau phun tren so do lay hinh _SD, mat bang giu hinh nhin tu tren, MA_VT la ma goc ($chTen)"
Kiem ((ChKhoa $chH.dem) -eq 'SPR_DAU_UP,VAN_DIEN_TU' -and -not ($chBa -match 'MUI_TEN|TRUC_DUNG')) "mui ten chieu nuoc, truc ong dung khong vao khoi luong (dem: $(ChKhoa $chH.dem))"
$chKh = [regex]::Match($chRa, 'PCCC_KYHIEU dong=(\S+ \S+)').Groups[1].Value; Kiem ($chKh -match 'NUOC_MUI_TEN' -and $chKh -match 'NUOC_TRUC_DUNG') "bang ky hieu co dong truc ong dung, mui ten ($chKh)"

# --- trung ten: tu chon tep; ban ve da co dinh nghia thi giu ---
ChGoi 'chtu' @(@{ op = 'chen'; ten = 'BC_KHOI'; tu = 'PCCC_SUU_TAM'; p = @(0, 0) })
ChGoi 'chmd' @(@{ op = 'chen'; ten = 'BC_KHOI'; p = @(0, 0) })
ChGoi 'chsan' @(@{ op = 'chen'; ten = 'BC_NHIET'; p = @(1000, 0) })
$null = ChayKb 'chtub' @('PCCC_SPEC', "$T\chtu.json"); $null = ChayKb 'chmdb' @('PCCC_SPEC', "$T\chmd.json")
$null = ChayKb 'chsanb' @('LINE', '0,-9000', '30000,-9000', '', 'CIRCLE', '0,0', '77', '-BLOCK', 'BC_NHIET', '0,0', 'L', '', 'PCCC_SPEC', "$T\chsan.json")
$chA = DocKq 'chtu'; $chB = DocKq 'chmd'; $chS = DocKq 'chsan'
Kiem ("$($chA.hop)" -eq '0 0 55 55' -and $chA.doc[0].tep -eq 'PCCC_SUU_TAM.dwg' -and $chB.doc[0].tep -eq 'PCCC_Blocks.dwg' -and "$($chB.hop)" -ne '0 0 55 55') "trung ten: tu chon PCCC_SUU_TAM, bo trong thi PCCC_Blocks ($($chA.hop) | $($chB.hop))"
Kiem ("$($chS.hop)" -eq '923 -77 1077 77' -and $chS.doc[0].ma -eq 'BC_NHIET') "ban ve da co block cung ten: dung ban do, khong ghi de ($($chS.hop))"

# --- dau vao sai: bao loi kem tri hop le, khong chen gi, khong de lai dinh nghia ---
ChGoi 'chsai' @(
  @{ op = 'chen'; ten = 'DP_DAU_BOA'; p = @(0, 0) }, @{ op = 'chen'; ten = 'DP_DAU_BAO'; trang_thai = 'Khoii'; p = @(@(0, 0), @(1000, 0)) },
  @{ op = 'chen'; ten = 'HK_ONG'; so = @{ Dia = 100 }; p = @(0, 0) }, @{ op = 'chen'; ten = 'CHI_TIET_KHUNG'; tt = @{ TEN = 'x' }; p = @(0, 0) },
  @{ op = 'chen'; ten = 'BC_KHOI'; tu = 'KHO_LA'; p = @(0, 0) }, @{ op = 'chen'; ten = 'BC_KHOI'; tl = 0; p = @(0, 0) },
  @{ op = 'chen'; ten = 'HK_ONG'; so = @{ Dai = 'abc' }; p = @(0, 0) }, @{ op = 'chen'; ten = 'HK_ONG'; so = @{ Dai = -500 }; p = @(0, 0) },
  @{ op = 'chen'; ten = 'BC_KHOI' }, @{ op = 'chen'; p = @(0, 0) }, @{ op = 'chen'; ten = 'HK_ONG'; trang_thai = 'x'; p = @(0, 0) }, @{ op = 'chen'; ten = 'HK_ONG'; so = 5; p = @(0, 0) },
  @{ op = 'chen'; ten = 'Manhole - Metric'; so = @{ Radius = 150 }; p = @(0, 0) },
  @{ op = 'doc'; gi = 'layer' })
$chRa = ChayKb 'chsaib' @($chNap, 'PCCC_SPEC', "$T\chsai.json", '(chdo)', '(princ (strcat "\nCHCO=" (if (or (tblsearch "BLOCK" "DP_DAU_BAO") (tblsearch "BLOCK" "HK_ONG") (tblsearch "BLOCK" "CHI_TIET_KHUNG")) "co" "khong") "$"))')
$chH = DocKq 'chsai'
Kiem (@($chH.loi).Count -eq 13 -and $chH.ve -eq 0 -and @($chH.doc)[0].n -eq 0 -and (ChDo $chRa).Count -eq 0 -and $chRa -match 'CHCO=khong\$') "13 dau vao sai: 13 loi, khong chen gi, khong de lai dinh nghia (loi=$(@($chH.loi).Count) ve=$($chH.ve))"
Kiem ((ChLoi $chH 0) -match 'DP_DAU_BAO' -and (ChLoi $chH 1) -match 'Khoi\|Nhiet' -and (ChLoi $chH 2) -match 'Dai, Rong' -and (ChLoi $chH 3) -match 'TEN_BV' -and (ChLoi $chH 3) -match 'TY_LE' -and (ChLoi $chH 4) -match 'PCCC_DONG\.dwg' -and (ChLoi $chH 12) -match '300\.\.6000') 'ten, trang thai, tham so, TAG, tep sai: loi kem danh sach hop le'
"Loi mau: $(@($chH.loi | ForEach-Object { "$($_.i) $($_.ly_do)" }) -join "`n  ")"

# --- ban ve met ---
ChGoi 'chmet' @(@{ op = 'net'; l = '0'; p = @(@(0, 0), @(40, 0)) }, @{ op = 'chen'; ten = 'HK_ONG'; p = @(10, 5); so = @{ Dai = 2000; Rong = 500 } }, @{ op = 'chen'; ten = 'DP_DAU_BAO'; trang_thai = 'Nhiet'; p = @(20, 5) }, @{ op = 'dem' })
$chRa = ChayKb 'chmetb' @('INSUNITS', '6', $chNap, 'PCCC_SPEC', "$T\chmet.json", '(chdo)')
$chH = DocKq 'chmet'; $chC = ChDo $chRa
Kiem ($chH.ok -and $chH.don_vi -eq 'm' -and $chC.Count -eq 2 -and [Math]::Abs([double]$chC[0][4] - 0.001) -lt 1e-9 -and $chC[0][7] -eq '0.000' -and ([double]$chC[0][9] * [double]$chC[0][4]) -eq 2 -and ([double]$chC[0][10] * 2 * [double]$chC[0][4]) -eq 0.5 -and $chH.dem.BC_NHIET -eq 1) "ban ve met: ong 2 m x 0,5 m, dau bao dem dung ($(ChMot 0))"

ChGoi 'chmg' @(@{ op = 'net'; l = '0'; p = @(@(0, 0), @(40, 0)) }, @{ op = 'chen'; ten = 'Toilet - Metric'; p = @(5, 5); so = @{ Angle = 90 } }, @{ op = 'chen'; ten = 'Door - Metric'; p = @(10, 5); so = @{ 'Door Size' = 900; Hinge = 1 } },
  @{ op = 'chen'; ten = 'Door - Metric'; p = @(20, 5); so = @{ 'Door Size' = 870 } }, @{ op = 'doc'; gi = 'thu_vien'; tu = 'PCCC_SUU_TAM'; t = 'toilet' })
$null = ChayKb 'chmgb' @('INSUNITS', '6', 'PCCC_SPEC', "$T\chmg.json")
$chH = DocKq 'chmg'
Kiem ($chH.ve -eq 3 -and @($chH.loi).Count -eq 1 -and (ChLoi $chH 3) -match '600\|700\|750\|800\|900\|1000' -and $chH.doc[2].ds[0].so.Angle -match '\(0\.\.360\)') "ban ve met: goc theo do, lat Hinge, danh sach co tinh mm (ve=$($chH.ve) goc=$($chH.doc[2].ds[0].so.Angle -replace '[^0-9. ()]') loi: $((ChLoi $chH 3) -replace '[^ -~]'))"

# --- sau mot "chen" loi, cac thao tac khac cung goi van ve duoc; l rong, tri null trong so = bo trong ---
ChGoi 'chsau' @(@{ op = 'chen'; ten = 'DP_DAU_BAO'; trang_thai = 'Khoii'; p = @(0, 0) }, @{ op = 'net'; l = 'KHUNG'; p = @(@(0, 0), @(5000, 0)) }, @{ op = 'chu'; p = @(0, 500); t = 'A' }, @{ op = 'tron'; l = 'KHUNG'; c = @(0, 0); r = 50 },
  @{ op = 'ong'; ma = 'ONG_DN50'; p = @(@(0, 900), @(5000, 900)) }, @{ op = 'kt'; l = 'KHUNG'; p1 = @(0, 0); p2 = @(5000, 0); cach = 300 }, @{ op = 'doc'; gi = 'dt' })
ChGoi 'chrong' @(@{ op = 'chen'; ten = 'HK_ONG'; p = @(0, 0); l = ''; so = @{ Dai = 3000; Rong = $null } }, @{ op = 'chen'; ten = 'BC_KHOI'; p = @(1000, 0); l = '' }, @{ op = 'chen'; ten = 'BC_KHOI'; p = @(1000, 0) })
$null = ChayKb 'chsaub' @('PCCC_SPEC', "$T\chsau.json"); $null = ChayKb 'chrongb' @('PCCC_SPEC', "$T\chrong.json")
$chH = DocKq 'chsau'; $chA = DocKq 'chrong'; $chLoai = @(@($chH.doc)[0].ds | ForEach-Object loai | Sort-Object)
Kiem (@($chH.loi).Count -eq 1 -and $chH.loi[0].i -eq 0 -and $chH.ve -ge 5 -and @($chLoai -match 'LINE').Count -eq 2 -and @($chLoai -match 'TEXT').Count -eq 1 -and $chLoai -contains 'CIRCLE' -and $chLoai -contains 'DIMENSION') "sau mot chen loi: net, chu, tron, ong, kt van ve (ve=$($chH.ve) loi=$(@($chH.loi).Count) $($chLoai -join ','))"
Kiem ($chA.ok -and $chA.ve -eq 3 -and "$($chA.hop)" -like '0 -200 3000 200' -and $chA.doc[0].l -eq '0' -and $chA.doc[1].l -ne '0' -and $chA.doc[1].l -eq $chA.doc[2].l) "l rong = bo trong, tri null trong so = mac dinh 400 (hop=$($chA.hop) l=$($chA.doc[0].l), $($chA.doc[1].l); loi $($chA.loi | ConvertTo-Json -Compress))"

# --- block con trung ten: khac hinh (KH) hoac lech diem chen (KH3) thi chep ten khac; cung hinh (KH2), ma vat tu (BC_KHOI trong DP_DAU_BAO), da gan ma (KH4) thi dung chung ---
ChGoi 'chlong' @(@{ op = 'chen'; ten = 'CHI_TIET_LONG'; p = @(0, 0) })
ChGoi 'chlong2' @(@{ op = 'chen'; ten = 'DP_DAU_BAO'; trang_thai = 'Khoi'; p = @(0, 0) })
$chRa = ChayKb 'chlongb' @('LINE', '0,-9000', '30000,-9000', '', 'CIRCLE', '0,0', '10', '-BLOCK', 'KH4', '0,0', 'L', '', 'CIRCLE', '0,0', '77', '-BLOCK', 'KH', '0,0', 'L', '', 'RECTANG', '0,0', '40,40', '-BLOCK', 'KH2', '0,0', 'L', '', 'RECTANG', '0,0', '50,50', '-BLOCK', 'KH3', '50,50', 'L', '', 'CIRCLE', '0,0', '77', '-BLOCK', 'BC_KHOI', '0,0', 'L', '',
  'PCCC_SPEC', "$T\chlong.json", 'PCCC_SPEC', "$T\chlong2.json", '(setq b (tblnext "BLOCK" T))', '(while b (princ (strcat "\nCHBL;" (cdr (assoc 2 b)) ";")) (setq b (tblnext "BLOCK")))')
$chTen = @([regex]::Matches($chRa, 'CHBL;([^;\r\n]+);') | ForEach-Object { $_.Groups[1].Value }); $chH = DocKq 'chlong'
Kiem ("$($chH.hop)" -eq '300 -10 710 50' -and (@($chTen -match '^KH\d?_' -replace '_[0-9A-F]{8}$' | Sort-Object) -join ',') -eq 'KH,KH3') "block con trung ten khac hinh, lech diem chen: hien dung hinh thu vien (hop=$($chH.hop); $(@($chTen -like 'KH*') -join ','))"
Kiem ((DocKq 'chlong2').ve -eq 1 -and $chTen -contains 'BC_KHOI' -and @($chTen -match '^[A-Z]+_.*_[0-9A-F]{8}$').Count -eq 0) "block con la ma vat tu: dung chung block cua ban ve ($($chTen.Count) block)"

# --- ten la xref cua ban ve ---
Copy-Item "$T\chkho.dwg" "$T\CHI_TIET_KHUNG.dwg"
ChGoi 'chxref' @(@{ op = 'chen'; ten = 'CHI_TIET_KHUNG'; p = @(0, 0) })
$chRa = ChayKb 'chxrefb' @('-XREF', 'A', "`"$T\CHI_TIET_KHUNG.dwg`"", '0,0', '1', '1', '0', $chNap, 'PCCC_SPEC', "$T\chxref.json", '(chdo)')
$chH = DocKq 'chxref'
Kiem ($chH.ve -eq 0 -and (ChLoi $chH 0) -match 'xref' -and [regex]::Matches($chRa, 'CHDO;').Count -eq 1) "ten dang la xref: bao loi, khong chen them ban xref (ve=$($chH.ve) INSERT=$([regex]::Matches($chRa, 'CHDO;').Count))"

# --- block dong co MA_VT mac dinh (PCCC_THEMBLOCK) kem ma theo trang thai: chen, dem, boc cung ma ---
Copy-Item "$T\vat_tu.json" "$T\ch_vt.json"; Copy-Item "$T\goc\vat_tu.json" "$T\ch_vtg.json"
ChGoi 'chbinh' @(@{ op = 'chen'; ten = 'DP_BINH_CC'; trang_thai = 'Bot'; p = @(0, 0) })
$chRa = ChayKb 'chbinhb' @('PCCC_SPEC', "$T\chbinh.json", 'PCCC_THEMBLOCK', 'L', 'ch_binh', 'Binh thu', 'SPR', '')
$chAlias | Add-Member 'CH_BINH|CO2' 'BINH_CO2'; $chAlias | ConvertTo-Json | Set-Content -Encoding utf8 "$chKho\01_PCCC\block_alias.json"
ChGoi 'chmavt' @(@{ op = 'chen'; ten = 'CH_BINH'; trang_thai = 'CO2'; p = @(0, 0) }, @{ op = 'chen'; ten = 'CH_BINH'; trang_thai = 'Bot'; p = @(3000, 0) }, @{ op = 'chen'; ten = 'CH_BINH'; tt = @{ ma_vt = 'BINH_XE' }; p = @(6000, 0) }, @{ op = 'dem' }, @{ op = 'boc' })
$chRb = ChayKb 'chmavtb' @($chNap, 'PCCC_SPEC', "$T\chmavt.json", '(chdo)')
$chH = DocKq 'chmavt'; $chBa = ChBoc $chH
Kiem ($chRa -match 'PCCC_THEMBLOCK CH_BINH' -and (@($chH.doc | Where-Object gi -eq 'chen' | ForEach-Object ma) -join ',') -eq 'BINH_CO2,CH_BINH,BINH_XE' -and (ChKhoa $chH.dem) -eq 'BINH_CO2,BINH_XE,CH_BINH' -and $chBa -contains 'BINH_CO2=1' -and $chBa -contains 'CH_BINH=1' -and $chBa -contains 'BINH_XE=1') "MA_VT mac dinh + ma theo trang thai: chen, dem, boc cung ma (chen $(@($chH.doc | Where-Object gi -eq 'chen' | ForEach-Object ma) -join ','); dem $($chH.dem | ConvertTo-Json -Compress); boc $($chBa -join ','))"
Kiem (([regex]::Matches($chRb, 'CHTT;MA_VT=([^;]*);') | ForEach-Object { $_.Groups[1].Value } | Sort-Object) -join ',' -eq ',,BINH_XE') "ma theo trang thai: MA_VT trong that, tru khi tt ghi ro"
Move-Item -Force "$T\ch_vt.json" "$T\vat_tu.json"; Move-Item -Force "$T\ch_vtg.json" "$T\goc\vat_tu.json"

# --- tep thu vien hong: PCCC_DONG rong, PCCC_SUU_TAM cut nua: neu ten tep, tim tiep tep sau ---
[IO.File]::WriteAllBytes("$chKho\01_PCCC\PCCC_DONG.dwg", (New-Object byte[] 0))
$chByte = [IO.File]::ReadAllBytes("$T\chkho.dwg"); [IO.File]::WriteAllBytes("$chKho\01_PCCC\PCCC_SUU_TAM.dwg", $chByte[0..[int]($chByte.Length / 2)])
ChGoi 'chhong' @(@{ op = 'chen'; ten = 'HK_ONG'; p = @(0, 0) }, @{ op = 'chen'; ten = 'CHI_TIET_KHUNG'; p = @(0, 0) }, @{ op = 'chen'; ten = 'BC_KHOI'; p = @(5000, 0) },
  @{ op = 'doc'; gi = 'thu_vien'; tu = 'ONG_GIO' }, @{ op = 'doc'; gi = 'thu_vien'; tu = 'PCCC_SUU_TAM' }, @{ op = 'doc'; gi = 'thu_vien'; t = 'hk_' })
$null = ChayKb 'chhongb' @('PCCC_SPEC', "$T\chhong.json")
$chH = DocKq 'chhong'; $chHai = 'PCCC_DONG\.dwg.*PCCC_SUU_TAM\.dwg'
Kiem ($chH.ve -eq 2 -and @($chH.loi).Count -eq 2 -and $chH.doc[0].tep -eq 'ONG_GIO.dwg' -and $chH.doc[0].canh_bao -match $chHai -and -not $chH.doc[1].canh_bao -and $chH.doc[2].n -eq 9 -and $chH.doc[3].n -eq 9 -and $chH.doc[3].canh_bao -match $chHai) "hai tep thu vien hong: van chen, liet ke tu tep lanh, canh_bao neu ten tep (ve=$($chH.ve) $($chH.doc[0].canh_bao -replace '[^ -~]'))"
Kiem ((ChLoi $chH 1) -match $chHai -and (ChLoi $chH 4) -match 'PCCC_SUU_TAM\.dwg') "block khong thay, tep chon bi hong: loi neu ten tep hong ($((ChLoi $chH 4) -replace '[^ -~]'))"

# --- khong co repo (ban phat hanh): doc ban canh DLL ---
Remove-Item -Recurse "$T\07_CAD"
Copy-Item "$GOC\07_CAD\15_THU_VIEN_BLOCK\01_PCCC\PCCC_DONG.dwg" $T
ChGoi 'chdll' @(@{ op = 'chen'; ten = 'DP_BAN_KINH'; p = @(0, 0); so = @{ BanKinh = 15000 } })
$null = ChayKb 'chdllb' @('PCCC_SPEC', "$T\chdll.json")
$chH = DocKq 'chdll'
Kiem ($chH.ok -and "$($chH.hop)" -eq '-15000 -15000 15000 15000') "khong co thu muc repo: chen tu PCCC_DONG.dwg canh DLL, vong BanKinh 15 m ($($chH.hop) $($chH.loi | ConvertTo-Json -Compress))"
Remove-Item "$T\PCCC_DONG.dwg"
