# Ca thu bon thao tac tach tu lenh co san: tach_vung, thoat_nan, vong_bv, thuyet_minh. Chay le: chay_thu.ps1 -Chi tien_ich
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"
function TiGhi($ten, $ops, $goc = '0,0') { ('{"goc":[' + $goc + '],"ops":[' + ($ops -join ',') + ']}') | Set-Content -Encoding ascii "$T\$ten.json" }
# Goi spec can handle cua doi tuong vua ve: LISP ghi goi, @H = handle cua (entlast).
function TiGhiH($ten, $op) {
  $hai = $op.Replace('"', '\"') -split '@H'
  '(progn (setq fTi (open "{0}/{1}.json" "w")) (princ (strcat "{2}" (cdr (assoc 5 (entget (entlast)))) "{3}") fTi) (close fTi) (princ))' -f ($T -replace '\\', '/'), $ten, ('{\"ops\":[' + $hai[0]), ($hai[1] + ']}')
}
function TiSpec($ten) { 'PCCC_SPEC'; "$T\$ten.json" }
# Ket qua goi spec; thieu tep, thieu "doc" thi ca bao do chu khong ngat ca bo.
function TiKq($ten) { $kq = DocKq $ten; if (-not $kq) { $kq = [pscustomobject]@{ ok = $false } }; if (-not $kq.doc) { $kq | Add-Member doc @() -Force }; $kq }
function TiGan($x, $y, $ss = 0.06) { [Math]::Abs([double]$x - [double]$y) -le $ss }
function TiM2($kq, $i) { (@($kq.doc[$i].ds | ForEach-Object { $_.m2 }) -join '+') }
function TiLoi($kq, $i, $mau) { @($kq.loi | Where-Object { $_.i -eq $i -and $_.ly_do -match $mau }).Count -eq 1 }
# Vung chu U 30 x 20 m khoet 10 x 10 m giua canh tren: 500 m2.
function TiU([double]$x) { '[' + ((@(0, 0), @(30000, 0), @(30000, 20000), @(20000, 20000), @(20000, 10000), @(10000, 10000), @(10000, 20000), @(0, 20000) | ForEach-Object { "[$($x + $_[0]),$($_[1])]" }) -join ',') + ']' }

# Vung vong 20 x 12 m quanh loi 14 x 6 m = 156 m2: $cau 0 = canh noi trung nhau o goc, 1 = canh noi trung nhau o giua nhanh trai, 2 = khe 5 mm nhu NoiLo dung.
function TiV([double]$x, $cau) {
  $d = @((0, 0, 20000, 0, 20000, 12000, 0, 12000, 0, 0, 3000, 3000, 3000, 9000, 17000, 9000, 17000, 3000, 3000, 3000), (0, 6000, 0, 0, 20000, 0, 20000, 12000, 0, 12000, 0, 6000, 3000, 6000, 3000, 9000, 17000, 9000, 17000, 3000, 3000, 3000, 3000, 6000),
    (0, 0, 3000, 3000, 3000, 9000, 17000, 9000, 17000, 3000, 3005, 3000, 5, 0, 20000, 0, 20000, 12000, 0, 12000))[$cau]
  '{"op":"net","l":"PCCC_VUNG","kin":true,"p":[' + ((0..($d.Count / 2 - 1) | ForEach-Object { "[$($x + $d[2 * $_]),$($d[2 * $_ + 1])]" }) -join ',') + ']}'
}

# Khoang cach hai vach cua hatch dau tien, don vi ban ve (DXF 45, 46).
$tiVach = '(progn (setq eTi (entget (ssname (ssget "_X" (list (cons 0 "HATCH"))) 0))) (princ (strcat "\nVACH=" (rtos (distance (list 0 0) (list (cdr (assoc 45 eTi)) (cdr (assoc 46 eTi)))) 2 3) ";")) (princ))'

# --- tach_vung, ban ve mm
TiGhi 'ti_tach' @('{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[0,0],[0,10000],[20000,10000],[20000,0]]}',   # chieu kim dong ho
  '{"op":"tach_vung","p":[3000,3000],"qua":[[8000,-1000],[8000,11000]]}',
  ('{"op":"net","l":"PCCC_VUNG","kin":true,"p":' + (TiU 40000) + '}'),
  '{"op":"tach_vung","p":[41000,1000],"qua":[[39000,15000],[71000,15000]]}',
  ('{"op":"net","l":"PCCC_VUNG","kin":true,"p":' + (TiU 80000) + '}'),
  '{"op":"tach_vung","p":[81000,1000],"qua":[[79000,15000],[92000,15000]]}',
  '{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[120000,0],[130000,0],[130000,10000],[120000,10000]]}',
  '{"op":"tach_vung","p":[129000,9000],"qua":[[124000,0],[124000,3000],[120000,3000]]}',
  '{"op":"doc","gi":"vung"}')
TiGhi 'ti_tach_loi' @('{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[0,50000],[20000,50000],[20000,60000],[0,60000]]}',
  '{"op":"tach_vung","p":[3000,53000],"qua":[[8000,49000],[8000,55000]]}',
  '{"op":"tach_vung","p":[3000,53000],"qua":[[30000,49000],[30000,61000]]}',
  '{"op":"tach_vung","p":[500000,53000],"qua":[[8000,49000],[8000,61000]]}',
  '{"op":"tach_vung","h":"FFFFF","qua":[[8000,49000],[8000,61000]]}',
  '{"op":"tach_vung","p":[3000,53000],"qua":[[8000,49000]]}',
  '{"op":"tach_vung","qua":[[8000,49000],[8000,61000]]}',
  '{"op":"tach_vung","p":[3000,53000],"qua":[[8000,49000],[8000,57000],[4000,57000],[4000,53000],[12000,53000],[12000,61000]]}',
  '{"op":"doc","gi":"vung","hop":[-1000,49000,21000,61000]}')
TiGhi 'ti_vong' @((TiV 0 0), '{"op":"tach_vung","p":[1500,6000],"qua":[[3000,-1000],[3000,13000]]}', (TiV 40000 1), '{"op":"tach_vung","p":[40500,5000],"qua":[[41500,-1000],[41500,13000]]}',
  (TiV 80000 2), '{"op":"tach_vung","p":[80500,6000],"qua":[[83000,-1000],[83000,13000]]}', (TiV 120000 2), '{"op":"tach_vung","p":[120500,6000],"qua":[[130000,-1000],[130000,13000]]}',
  (TiV 160000 1), '{"op":"tach_vung","p":[160500,5000],"qua":[[159000,6000],[181000,6000]]}', '{"op":"doc","gi":"vung"}')
TiGhi 'ti_vong_loi' @((TiV 0 0), '{"op":"tach_vung","p":[1500,6000],"qua":[[3000,-1000],[3000,3000]]}', '{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[40000,0],[60000,0],[60000,10000],[40000,10000]]}',
  '{"op":"tach_vung","p":[43000,3000],"qua":[[48000,-1000],[48000,12000],[62000,12000],[39000,3000]]}', '{"op":"tach_vung","p":[43000,3000],"qua":[[48000,-1000],[48000,11000],[61000,11000],[61000,5000],[39000,5000]]}',
  '{"op":"tach_vung","p":[43000,3000],"qua":[[39000,1050],[41050,-1000]]}', '{"op":"doc","gi":"vung"}',
  '{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[41000,1000],[45000,1000],[45000,5000],[41000,5000]]}', '{"op":"tach_vung","p":[42000,2000],"qua":[[43000,500],[43000,5500]]}') '5000000,3000000'
TiGhi 'ti_so_do' @('{"op":"dat","ma":"BC_KHOI","p":[[3000,-30000],[8000,-30000]]}', '{"op":"so_do","he":"bc","p":[100000,-60000],"toi_da":20,"tang":[{"cot":0,"dem":{"BC_KHOI":2}}]}', '{"op":"vong_bv","ma":"BC_KHOI","r":5}', '{"op":"dem"}')
$tiKb = @(TiSpec 'ti_tach') + @(TiSpec 'ti_tach_loi') + @('_.PLINE', '0,80000', '_W', '0', '0', '20000,80000', '20000,90000', '0,90000', '_C',
  (TiGhiH 'ti_tach_h' '{"op":"tach_vung","h":"@H","qua":[[5000,79000],[5000,91000]]},{"op":"doc","gi":"dt","l":"0","hop":[-1000,79000,21000,91000]}')) + @(TiSpec 'ti_tach_h') + @(
  '_.PLINE', '0,120000', '30000,120000', '30000,140000', '20000,140000', '20000,130000', '10000,130000', '10000,140000', '0,140000', '_C', 'PCCC_TACHVUNG', 'L', '5000,135000', '6000,135000',
  '_.PLINE', '0,160000', '0,170000', '20000,170000', '20000,160000', '_C', 'PCCC_TACHVUNG', 'L', '8000,159000', '8000,171000',
  '_.PLINE', '0,200000', '20000,200000', '20000,212000', '0,212000', '0,200000', '3000,203000', '3000,209000', '17000,209000', '17000,203000', '3000,203000', '_C', 'PCCC_TACHVUNG', 'L', '3000,199000', '3000,213000',
  '_.PLINE', '30000,235000', '30000,240000', '20000,240000', '20000,235000', '10000,235000', '10000,240000', '0,240000', '0,235000', '_C', 'PCCC_TACHVUNG', 'L', '15000,230000', '15000,245000',
  '_.ERASE', '_ALL', '') + @(TiSpec 'ti_vong') + @('_.ERASE', '_ALL', '') + @(TiSpec 'ti_vong_loi') + @('_.ERASE', '_ALL', '') + @(TiSpec 'ti_so_do')
$tiRa = ChayKb 'ti_kb1' $tiKb
$tiQ = TiKq 'ti_tach'
Kiem ($tiQ.ok -and $tiQ.doc[0].gi -eq 'tach_vung' -and (TiM2 $tiQ 0) -eq '80+120' -and $tiQ.doc[0].m2_cu -eq 200) "tach_vung: vung 20 x 10 m ve cung chieu kim dong ho, cat x = 8 m ra $(TiM2 $tiQ 0) m2, phan ben trai net truoc"
Kiem ($tiQ.doc[1].n -eq 3 -and (@($tiQ.doc[1].ds.m2 | Sort-Object) -join '+') -eq '50+50+400' -and $tiQ.doc[1].m2_cu -eq 500) "tach_vung: net cat ca hai nhanh chu U ra 3 phan $(TiM2 $tiQ 1) m2"
Kiem ((TiM2 $tiQ 2) -eq '50+450') "tach_vung: net chi cat nhanh trai chu U, nhanh phai giu nguyen: $(TiM2 $tiQ 2) m2"
Kiem ((@($tiQ.doc[3].ds.m2 | Sort-Object) -join '+') -eq '12+88') "tach_vung: net gap khuc hai dau dung tren ranh ra $(TiM2 $tiQ 3) m2"
$tiV = @($tiQ.doc[4].ds)
Kiem ($tiQ.xoa -eq 4 -and $tiV.Count -eq 9 -and (TiGan ($tiV | Measure-Object m2 -Sum).Sum 1300) -and @($tiV | Where-Object { $_.h -eq @($tiQ.doc[0].ds)[0].h -and ($_.hop -join ',') -eq '0,0,8000,10000' }).Count -eq 1) 'tach_vung: 4 vung cu bi thay bang 9 vung layer PCCC_VUNG, tong 1300 m2, handle tra ve dung phan 0..8000'
$tiQ = TiKq 'ti_tach_loi'
Kiem ((TiLoi $tiQ 1 '\[8000,55000\]') -and (TiLoi $tiQ 2 'kh.ng c.t qua') -and (TiLoi $tiQ 3 'PCCC_VUNG') -and (TiLoi $tiQ 4 'FFFFF') -and (TiLoi $tiQ 5 '2 .i.m') -and (TiLoi $tiQ 6 '"h"') -and (TiLoi $tiQ 7 't. c.t') -and $tiQ.xoa -eq 0 -and $tiQ.ve -eq 1 -and (TiM2 $tiQ 0) -eq '200') 'tach_vung sai dau vao: net dung giua vung, net ngoai vung, diem ngoai vung, handle la, 1 diem, thieu vung, net tu cat deu bao loi rieng, vung cu con nguyen 200 m2'
$tiQ = TiKq 'ti_vong'
Kiem ($tiQ.ok -and (TiM2 $tiQ 0) -eq '36+120' -and $tiQ.doc[0].m2_cu -eq 156 -and (TiM2 $tiQ 1) -eq '18+138' -and (TiM2 $tiQ 4) -eq '78+78') "tach_vung vung vong co canh noi trung nhau: doc mep loi $(TiM2 $tiQ 0), cat ngang canh noi $(TiM2 $tiQ 1), cat doc canh noi $(TiM2 $tiQ 4) m2"
Kiem ((TiM2 $tiQ 2) -eq '36+120' -and (TiM2 $tiQ 3) -eq '78+78') "tach_vung vung vong noi bang khe 5 mm: khe khong lam thua manh, ra $(TiM2 $tiQ 2) va $(TiM2 $tiQ 3) m2"
Kiem ($tiQ.xoa -eq 5 -and @($tiQ.doc[5].ds).Count -eq 10 -and @($tiQ.doc[5].ds | Where-Object { ($_.hop -join ',') -eq '0,0,3000,12000' -and $_.m2 -eq 36 }).Count -eq 1) 'tach_vung vung vong: 5 vung cu thay bang 10 vung, nhanh trai dung cho 0..3000'
$tiQ = TiKq 'ti_vong_loi'
Kiem ((TiLoi $tiQ 1 'hai ch') -and (TiLoi $tiQ 3 't. c.t') -and (TiLoi $tiQ 4 't. c.t') -and (TiLoi $tiQ 5 '0,01') -and $tiQ.xoa -eq 1 -and (@($tiQ.doc[0].ds.m2 | Sort-Object) -join '+') -eq '156+200') 'tach_vung: vung vong moi cat mot nhanh, net tu cat qua hai lan di trong vung (2 kieu), manh duoi 0,01 m2 deu bao loi, vung cu con nguyen'
Kiem ((TiM2 $tiQ 1) -eq '8+8' -and @($tiQ.loi).Count -eq 4) 'tach_vung: p trong hai vung long nhau lay vung nho 16 m2; goi co "goc"'
$tiQ = TiKq 'ti_so_do'
Kiem ($tiQ.ok -and $tiQ.doc[0].n -eq 2 -and $tiQ.dem.BC_KHOI -eq 2) "vong_bv bo qua ky hieu tren so do nguyen ly: $($tiQ.doc[0].n) vong, dem $($tiQ.dem.BC_KHOI) dau"
Kiem ($tiRa -match 'PCCC_TACHVUNG vung=2 m2=36\+120\b') 'PCCC_TACHVUNG go tay: vung vong ve mot polyline, cat theo mep loi ra 36 + 120 m2'
Kiem ($tiRa -match 'PCCC_TACHVUNG vung=2 m2=50\+50\s') 'PCCC_TACHVUNG go tay: vung hai manh noi bang canh day 0 (ban cu de lai) tach roi duoc'
$tiQ = TiKq 'ti_tach_h'
Kiem ($tiQ.ok -and (TiM2 $tiQ 0) -eq '50+150' -and $tiQ.doc[1].n -eq 2) "tach_vung theo handle: giu layer 0 cua vung cu, ra $(TiM2 $tiQ 0) m2"
Kiem ($tiRa -match 'PCCC_TACHVUNG vung=3 m2=(50\+50\+400|50\+400\+50|400\+50\+50)\b') 'PCCC_TACHVUNG go tay: duong qua 2 diem keo dai het vung, chu U ra 3 vung'
Kiem ($tiRa -match 'PCCC_TACHVUNG vung=2 m2=80\+120\b') 'PCCC_TACHVUNG go tay: vung ve cung chieu kim dong ho van tach duoc 80 + 120 m2'

# --- Vung co canh cong (mot cung; chu S hai cung bu nhau, dien tich dung 100 m2): lenh tay va spec deu tu choi, vung cu con du cung. BC_BEAM_DC rai nhu BC_BEAM.
TiGhi 'ti_beam' @('{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[100000,0],[130000,0],[130000,20000],[100000,20000]]}', '{"op":"rai_phong","ma":"BC_BEAM_DC","hop":[99000,-1000,131000,21000]}',
  '{"op":"rai","ma":"BC_BEAM_DC","hop":[100000,0,130000,20000]}', '{"op":"doc","gi":"dt","l":"PCCC_BC_TIA"}', '{"op":"dem"}')
$tiRa = ChayKb 'ti_kb5' (@('OSMODE', '0', '_.PLINE', '0,0', '10000,0', '_A', '10000,5000', '10000,10000', '_L', '0,10000', '_C', (TiGhiH 'ti_cong' '{"op":"tach_vung","h":"@H","qua":[[5000,-1000],[5000,11000]]}'),
  'PCCC_TACHVUNG', 'L', '5000,-1000', '5000,11000') + @(TiSpec 'ti_cong') + @('_.PLINE', '0,60000', '10000,60000', '_A', '10000,70000', '_L', '0,70000', '_C', 'PCCC_TACHVUNG', 'L', '5000,59000', '5000,71000',
  '(progn (setq nTi 0 sTi (ssget "_X" (list (cons 0 "LWPOLYLINE")))) (repeat (setq iTi (sslength sTi)) (foreach xTi (entget (ssname sTi (setq iTi (1- iTi)))) (if (and (= 42 (car xTi)) (/= 0.0 (cdr xTi))) (setq nTi (1+ nTi))))) (princ (strcat "\nCONG=" (itoa (sslength sTi)) "," (itoa nTi) ";")) (princ))') + @(TiSpec 'ti_beam'))
$tiQ = TiKq 'ti_cong'
Kiem ([regex]::Matches($tiRa, '\[TKPCCC\] L.i: .*c.nh cong').Count -eq 2 -and $tiRa -notmatch 'PCCC_TACHVUNG vung=' -and $tiRa -match 'CONG=2,3;') "PCCC_TACHVUNG go tay: vung mot cung, vung chu S hai cung bu nhau deu bao canh cong, giu nguyen ($([regex]::Match($tiRa, 'CONG=\d+,\d+').Value))"
Kiem ((TiLoi $tiQ 0 'c.nh cong') -and $tiQ.xoa -eq 0) 'tach_vung: vung chu S hai cung bu nhau (dien tich khong lech) cung bao canh cong'
$tiQ = TiKq 'ti_beam'
Kiem ($tiQ.dem.BC_BEAM_DC -eq 2 -and @($tiQ.loi).Count -eq 1 -and (TiLoi $tiQ 2 'tia chi.u')) "BC_BEAM_DC lay tri so tia chieu nhu BC_BEAM: phong 30 x 20 m ra $($tiQ.dem.BC_BEAM_DC) tia, khong doi s; rai nhac dung PCCC_RAI"

# --- thoat_nan, vong_bv, ban ve mm
TiGhi 'ti_tn' @('{"op":"thoat_nan","p":[[0,0],[10000,0],[10000,2000],[0,2000]]}',
  '{"op":"net","l":"HANH_LANG","kin":true,"p":[[0,5000],[20000,5000],[20000,7000],[0,7000]]}',
  '{"op":"net","l":"HANH_LANG","kin":true,"p":[[18000,7000],[20000,7000],[20000,12000],[18000,12000]]}',
  '{"op":"net","l":"HANH_LANG","p":[[0,15000],[9000,15000],[9000,16000]]}',
  '{"op":"thoat_nan","l":"HANH_LANG"}', '{"op":"doc","gi":"dt","l":"PCCC_THOAT_NAN"}',
  '{"op":"thoat_nan","p":[[0,0],[10000,0]]}', '{"op":"thoat_nan","p":[[0,0],[10000,2000],[10000,0],[0,2000]]}', '{"op":"thoat_nan","l":"KHONG_CO"}',
  '{"op":"thoat_nan","l":"HANH_LANG","p":[[0,0],[10000,0],[10000,2000]]}', '{"op":"thoat_nan","h":["FFFFF"]}', '{"op":"doc","gi":"layer","l":"PCCC_THOAT_NAN"}',
  '{"op":"thoat_nan","l":"HANH_LANG","hop":"0,0,1,1"}', '{"op":"thoat_nan","l":"HANH_LANG","hop":[17000,6500,21000,13000]}')
TiGhi 'ti_vg' @('{"op":"dat","ma":"BC_KHOI","p":[[3000,30000],[8000,30000],[53000,30000]]}',
  '{"op":"vong_bv","ma":"BC_KHOI","r":3}', '{"op":"vong_bv","ma":"bc_khoi","r":4}', '{"op":"doc","gi":"dt","l":"PCCC_VUNGBV_BC_KHOI"}',
  '{"op":"vong_bv","ma":"BC_KHOI","r":5,"hop":[0,25000,5000,35000]}', '{"op":"doc","gi":"dt","l":"PCCC_VUNGBV_BC_KHOI"}',
  '{"op":"vong_bv","ma":"KHONG_CO","r":5}', '{"op":"vong_bv","ma":"BC_KHOI"}', '{"op":"vong_bv","ma":"HVT_TU","r":26}', '{"op":"vong_bv","ma":"ONG_DN50","r":5}',
  '{"op":"dat","ma":"HVT_TU","p":[30000,20000]}', '{"op":"vong_bv","ma":"HVT_TU","r":8}')
TiGhi 'ti_vg_loi' @('{"op":"vong_bv","ma":"BC_KHOI","r":5,"hop":"0,25000,5000,35000"}', '{"op":"vong_bv","ma":"BC_KHOI","r":5,"hop":{"x1":0}}', '{"op":"vong_bv","ma":"BC_KHOI","r":5,"hop":[0,25000,5000]}', '{"op":"vong_bv","ma":"BC_KHOI","r":"3,5"}',
  '{"op":"vong_bv","ma":"BC_KHOI","r":"5m"}', '{"op":"vong_bv","ma":"HVT_TU","r":26000}', '{"op":"net","l":"0","p":[["1,5",0],[9,9]]}', '{"op":"doc","gi":"dt","l":"PCCC_VUNGBV_BC_KHOI"}',
  '{"op":"xoa","hop":[2000,29000,4000,31000]}', '{"op":"vong_bv","ma":"BC_KHOI","r":5,"hop":[0,25000,5000,35000]}', '{"op":"doc","gi":"dt","l":"PCCC_VUNGBV_BC_KHOI"}')
TiGhi 'ti_vg_layout' @('{"op":"vong_bv","ma":"HVT_TU","r":"8.5"}')
$tiRa = ChayKb 'ti_kb2' (@('MEASUREMENT', '0') + @(TiSpec 'ti_tn') + @($tiVach) + @('_.PLINE', '30000,0', '35000,0', '35000,4000', '30000,4000', '_C', (TiGhiH 'ti_tn_h' '{"op":"thoat_nan","h":["@H"]}')) + @(TiSpec 'ti_tn_h') + @(TiSpec 'ti_vg') + @(TiSpec 'ti_vg_loi') + @('CTAB', 'Layout1') + @(TiSpec 'ti_vg_layout') + @('CTAB', 'Model'))
$tiQ = TiKq 'ti_tn'
$tiD = @($tiQ.doc[2].ds)
Kiem ($tiQ.doc[0].gi -eq 'thoat_nan' -and $tiQ.doc[0].n -eq 1 -and $tiQ.doc[0].m2 -eq 20 -and $tiQ.doc[1].n -eq 2 -and $tiQ.doc[1].m2 -eq 50) "thoat_nan: p da giac moi 20 m2; l lay 2 polyline kin, bo net ho, $($tiQ.doc[1].m2) m2"
Kiem (@($tiD | Where-Object { $_.loai -eq 'HATCH' }).Count -eq 3 -and @($tiD | Where-Object { $_.loai -eq 'HATCH' -and (TiGan $_.hop[0] 18000 1) -and (TiGan $_.hop[1] 7000 1) -and (TiGan $_.hop[2] 20000 1) -and (TiGan $_.hop[3] 12000 1) }).Count -eq 1 -and @($tiD | Where-Object { $_.loai -eq 'LWPOLYLINE' }).Count -eq 1) 'thoat_nan: 3 hatch dung cho tren PCCC_THOAT_NAN, them 1 ranh cho da giac moi'
Kiem ((TiLoi $tiQ 6 '3 .i.m') -and (TiLoi $tiQ 7 't. c.t') -and (TiLoi $tiQ 8 'KHONG_CO') -and (TiLoi $tiQ 9 '.ng m.t') -and (TiLoi $tiQ 10 'FFFFF') -and @($tiQ.doc[3].ds)[0].n -eq 4) 'thoat_nan sai dau vao: 2 diem, da giac tu cat, layer khong co, hai khoa mot luc, handle la deu bao loi, khong ve them'
Kiem ((TiLoi $tiQ 12 'm.ng 4 s') -and $tiQ.doc[4].n -eq 1 -and $tiQ.doc[4].m2 -eq 10) "thoat_nan l kem hop: chi to polyline nam tron trong hop, $($tiQ.doc[4].m2) m2; hop viet thanh chuoi thi bao loi"
Kiem ($tiRa -match 'VACH=600\.000;') 'thoat_nan: ban ve mm, MEASUREMENT 0 (acad.pat): vach cach 600 mm, khong to den dac'
$tiQ = TiKq 'ti_tn_h'
Kiem ($tiQ.ok -and $tiQ.ve -eq 1 -and $tiQ.doc[0].m2 -eq 20) 'thoat_nan theo handle: polyline 5 x 4 m ra 20 m2, chi them 1 hatch'
$tiQ = TiKq 'ti_vg'
Kiem ($tiQ.doc[0].gi -eq 'vong_bv' -and $tiQ.doc[0].n -eq 3 -and $tiQ.doc[0].thay -eq 0 -and $tiQ.doc[0].le -eq 1 -and $tiQ.doc[0].l -eq 'PCCC_VUNGBV_BC_KHOI') 'vong_bv: 3 dau bao ra 3 vong, 1 dau dung le'
$tiD = @($tiQ.doc[2].ds)
Kiem ($tiQ.doc[1].thay -eq 3 -and $tiD.Count -eq 3 -and @($tiD | Where-Object { $_.r -eq 4000 -and $_.loai -eq 'CIRCLE' }).Count -eq 3 -and ($tiD[0].c -join ',') -eq '3000,30000') 'vong_bv chay lai: thay 3 vong cu, con dung 3 vong R 4000 tai tam dau bao'
$tiD = @($tiQ.doc[4].ds)
Kiem ($tiQ.doc[3].n -eq 1 -and $tiQ.doc[3].thay -eq 1 -and $tiQ.doc[3].le -eq 0 -and $tiQ.xoa -eq 4 -and (@($tiD | ForEach-Object { $_.r } | Sort-Object) -join ',') -eq '4000,4000,5000') 'vong_bv co hop: chi thay vong trong hop, vong ngoai hop giu nguyen; dau ngoai hop van tinh la hang xom'
Kiem ((TiLoi $tiQ 6 'KHONG_CO') -and (TiLoi $tiQ 7 '"r"') -and (TiLoi $tiQ 8 'HVT_TU') -and (TiLoi $tiQ 9 'ONG_DN50') -and @($tiQ.loi).Count -eq 4) 'vong_bv sai dau vao: ma la, thieu r, khong co thiet bi, ma ong deu bao loi'
$tiQ = TiKq 'ti_vg_loi'
Kiem ((TiLoi $tiQ 0 'm.ng 4 s') -and (TiLoi $tiQ 1 'm.ng 4 s') -and (TiLoi $tiQ 2 'm.ng 4 s') -and (TiLoi $tiQ 3 '^"r".*"3,5"') -and (TiLoi $tiQ 4 '^"r".*"5m"') -and (TiLoi $tiQ 5 '26000 m .*M.T') -and (TiLoi $tiQ 6 '^"p".*"1,5"') -and @($tiQ.doc[0].ds).Count -eq 3) 'hop khong phai mang 4 so, so co dau phay hoac don vi, r 26000 (nham mm) deu bao loi neu ten khoa; 3 vong cu con nguyen'
Kiem ((TiLoi $tiQ 9 'xo. 1 v.ng c.') -and @($tiQ.doc[1].ds).Count -eq 2) 'vong_bv co hop ma thiet bi da xoa: bao loi, noi ro da xoa 1 vong cu, hai vong ngoai hop con nguyen'
$tiQ = TiKq 'ti_vg_layout'
Kiem ($tiQ.ok -and $tiQ.doc[0].n -eq 1 -and $tiQ.doc[0].thay -eq 1) 'vong_bv khi dang o tab Layout: van quet va ve trong Model'

# --- thuyet_minh, ban ve mm
TiGhi 'ti_tm0' @('{"op":"thuyet_minh","p":[0,0]}', '{"op":"ong","ma":"ONG_DN50","p":[[0,0],[5000,0]]}', '{"op":"thuyet_minh","p":[0,0]}')
TiGhi 'ti_tm' @('{"op":"dat","ma":"BC_KHOI","p":[0,0]}', '{"op":"dat","ma":"HVT_TU","p":[2000,0]}', '{"op":"dat","ma":"QUAT_HUT_KHOI","p":[4000,0]}',
  '{"op":"thuyet_minh","p":[0,-5000]}', '{"op":"thuyet_minh","p":[100000,-5000],"cao":100,"he":["KHI","BINH"]}', '{"op":"doc","gi":"dt","l":"PCCC_THUYET_MINH"}',
  '{"op":"thuyet_minh","p":[0,0],"he":["XYZ"]}', '{"op":"thuyet_minh","p":[0,0],"he":["KHOI"]}', '{"op":"thuyet_minh","he":["BC"]}', '{"op":"thuyet_minh","p":[0,0],"cao":0}', '{"op":"thuyet_minh","p":[0,0],"he":[]}',
  '{"op":"doc","gi":"layer","l":"PCCC_THUYET_MINH"}')
$tiRa = ChayKb 'ti_kb3' (@(TiSpec 'ti_tm0') + @('_.ERASE', '_ALL', '') + @(TiSpec 'ti_tm'))
$tiQ = TiKq 'ti_tm0'
Kiem ((TiLoi $tiQ 0 'BC, SPR, HVT') -and (TiLoi $tiQ 2 'ch.a c. thi.t b. .*BC, SPR, HVT') -and $tiQ.ve -eq 1) 'thuyet_minh khong ghi he tren ban ve trong, ban ve chi co ong: bao loi kem danh sach he co van mau'
$tiQ = TiKq 'ti_tm'
Kiem ($tiQ.doc[0].gi -eq 'thuyet_minh' -and ($tiQ.doc[0].he -join ',') -eq 'BC,HVT' -and $tiQ.doc[0].muc -eq 5 -and ($tiQ.doc[0].khong_mau -join ',') -eq 'KHOI') "thuyet_minh tu lay he theo thiet bi: $($tiQ.doc[0].he -join ','), $($tiQ.doc[0].muc) muc, khong co van mau: $($tiQ.doc[0].khong_mau -join ',')"
Kiem (($tiQ.doc[1].he -join ',') -eq 'BINH' -and $tiQ.doc[1].muc -eq 1 -and ($tiQ.doc[1].khong_mau -join ',') -eq 'KHI') 'thuyet_minh theo he ghi san: viet BINH, noi ro KHI khong co van mau'
$tiD = @($tiQ.doc[2].ds)
Kiem ($tiD.Count -eq 3 -and @($tiD | Where-Object { $_.loai -eq 'MTEXT' -and $_.t.Length -gt 50 }).Count -eq 3 -and ($tiD[0].p -join ',') -eq '0,-5000' -and ($tiD[1].p -join ',') -eq '23750,-5000' -and ($tiD[2].p -join ',') -eq '100000,-5000') 'thuyet_minh: 3 cot chu tren PCCC_THUYET_MINH, cot sau cach 95 lan cao chu (250 mm)'
Kiem ((TiLoi $tiQ 6 'XYZ') -and (TiLoi $tiQ 7 'KHOI') -and (TiLoi $tiQ 8 '"p"') -and (TiLoi $tiQ 9 '"cao"') -and (TiLoi $tiQ 10 '"he"') -and @($tiQ.doc[3].ds)[0].n -eq 3) 'thuyet_minh sai dau vao: he la, he khong co van mau, thieu p, cao 0, he rong deu bao loi, khong ve them'

# --- Ban ve don vi met: cung hinh, so do theo m.
TiGhi 'ti_m' @('{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[0,0],[20,0],[20,10],[0,10]]}', '{"op":"tach_vung","p":[3,3],"qua":[[8,-1],[8,11]]}',
  '{"op":"thoat_nan","p":[[0,15],[10,15],[10,17],[0,17]]}', '{"op":"dat","ma":"BC_KHOI","p":[[4,5],[14,5]]}', '{"op":"vong_bv","ma":"BC_KHOI","r":3}',
  '{"op":"doc","gi":"dt","l":"PCCC_VUNGBV_BC_KHOI"}', '{"op":"thuyet_minh","p":[30,10],"he":["HVT","BINH"]}', '{"op":"doc","gi":"dt","l":"PCCC_THUYET_MINH"}')
$tiRa = ChayKb 'ti_kb4' (@('INSUNITS', '6', 'MEASUREMENT', '1') + @(TiSpec 'ti_m') + @($tiVach))
$tiQ = TiKq 'ti_m'
Kiem ($tiQ.ok -and $tiQ.don_vi -eq 'm' -and (TiM2 $tiQ 0) -eq '80+120') "ban ve met: tach_vung ra $(TiM2 $tiQ 0) m2"
Kiem ($tiRa -match 'VACH=0\.600;' -and $tiQ.doc[1].m2 -eq 20 -and $tiQ.doc[2].n -eq 2 -and $tiQ.doc[2].le -eq 2 -and @($tiQ.doc[3].ds | Where-Object { $_.r -eq 3 }).Count -eq 2) 'ban ve met: thoat_nan 20 m2, vach cach 0,6 m (acadiso.pat), vong_bv ban kinh 3 don vi, 2 dau cach 10 m deu dung le'
Kiem (($tiQ.doc[4].he -join ',') -eq 'HVT,BINH' -and (TiGan (@(@($tiQ.doc[5].ds)[0].p)[0]) 30) -and (TiGan (@(@($tiQ.doc[5].ds)[1].p)[0]) 53.75)) 'ban ve met: thuyet_minh cao chu mac dinh 0,25, cot hai cach 23,75'
