# Ca thu so_do he bc_dc (so do nguyen ly bao chay dia chi, 09_PCCC\04_SO_DO_NGUYEN_LY\cad\SoDoDiaChi.cs). Chay le: chay_thu.ps1 -Chi so_do_dc
Copy-Item "$GOC\03_DU_LIEU\so_do_dia_chi.json" $T
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"
function DcSpec($ten) { 'PCCC_SPEC'; "$T\$ten.json" }
function DcGhi($ten, $ops) { [IO.File]::WriteAllText("$T\$ten.json", '{"ops":[' + ($ops -join ',') + ']}') }
function DcU($s) { [regex]::Replace($s, '\\u([0-9A-Fa-f]{4})', { param($m) [string][char][Convert]::ToInt32($m.Groups[1].Value, 16) }) }
# Doi tuong tren PCCC_SODO* ra tep: KIEU|LAYER|ten block hoac chu|goc xoay|x,y;x,y...|be rong net
function DcXuat($ten) {
  '(progn (setq fDc (open "' + ($T -replace '\\', '/') + "/$ten.txt" + '" "w") sDc (ssget "_X" (list (cons 8 "PCCC_SODO*"))) iDc 0) (repeat (sslength sDc) (setq eDc (entget (ssname sDc iDc)) iDc (1+ iDc)) ' +
  '(princ (strcat (cdr (assoc 0 eDc)) "|" (cdr (assoc 8 eDc)) "|" (cond ((cdr (assoc 2 eDc))) ((cdr (assoc 1 eDc))) (T "")) "|" (rtos (cond ((cdr (assoc 50 eDc))) (T 0.0)) 2 4) "|") fDc) ' +
  '(foreach xDc eDc (if (= (car xDc) 10) (princ (strcat (rtos (cadr xDc) 2 4) "," (rtos (caddr xDc) 2 4) ";") fDc))) ' +
  '(princ (strcat "|" (rtos (cond ((cdr (assoc 43 eDc))) (T 0.0)) 2 4) "\n") fDc)) (close fDc) (princ))'
}
function DcDoc($ten) {
  @(Get-Content "$T\$ten.txt" | ForEach-Object { $o = $_ -split '\|'; if ($o.Count -ge 6) { [pscustomobject]@{ k = $o[0]; l = $o[1]; n = $o[2..($o.Count - 4)] -join '|'; goc = [double]$o[-3]; w = [double]$o[-1]
    p = @($o[-2].Trim(';') -split ';' | ForEach-Object { , @($_ -split ',' | ForEach-Object { [double]$_ }) }) } } })
}
# So cap day cat cheo nhau (giua doan nay, giua doan kia): so do khong co net cau nen phai bang 0. Diem dau T, diem cuoi net khong tinh.
function DcCat($ds) {
  $doan = @(foreach ($q in $ds) { for ($i = 0; $i + 1 -lt $q.p.Count; $i++) { , @($q.p[$i][0], $q.p[$i][1], $q.p[$i + 1][0], $q.p[$i + 1][1]) } })
  $n = 0; $s = 1
  foreach ($a in ($doan | Where-Object { [Math]::Abs($_[1] - $_[3]) -lt 0.01 })) { foreach ($b in ($doan | Where-Object { [Math]::Abs($_[0] - $_[2]) -lt 0.01 })) {
    if ($b[0] -gt [Math]::Min($a[0], $a[2]) + $s -and $b[0] -lt [Math]::Max($a[0], $a[2]) - $s -and $a[1] -gt [Math]::Min($b[1], $b[3]) + $s -and $a[1] -lt [Math]::Max($b[1], $b[3]) - $s) { $n++ } } }
  $n
}
function DcKhoi($ds, $ma) { @($ds | Where-Object { $_.k -eq 'INSERT' -and $_.n -eq $ma }) }
function DcChu($ds, $chu) { @($ds | Where-Object { $_.k -eq 'MTEXT' -and $_.n -ceq $chu }) }

# --- 1 tang, 1 loop; cung goi do ban ve met.
$dcMot = '"tang":[{"ten":"T1","loop":1,"dem":{"BC_KHOI_DC":12,"BC_NHIET_DC":4,"BC_NUTAN_DC":2,"BC_COI_DEN":2},"zm":[{"BC_NUTAN":2,"BC_NHIET":19}],"gs":{"Van gi\u00e1m s\u00e1t":1},"dk":{"Thang m\u00e1y":1,"Qu\u1ea1t t\u0103ng \u00e1p":2}}]'
DcGhi 'dc_1' @(('{"op":"so_do","he":"bc_dc","p":[1000,2000],"du_phong":1,' + $dcMot + '}'), '{"op":"anh","rong":1600}')
DcGhi 'dc_m' @(('{"op":"so_do","he":"bc_dc","p":[1,2],"du_phong":1,' + $dcMot + '}'))
# --- Nha 10 tang + ham + mai, 2 loop, du moi loai nhanh; TANG 5 co ca hai loop, TANG 6 trong, MAI khai truoc (xep lai theo cot). Mat bang: 3 dau khoi dia chi, 1 day loop 5 m.
$dcTang = @('{"ten":"M\u00c1I","cot":36000}', '{"ten":"T\u1ea6NG H\u1ea6M","cot":-3600,"loop":1,"dem":{"BC_COI_DEN":2,"BC_CHUONG":1,"BC_CM":2,"BC_NUTAN_DC":1,"DAY_LOOP":55.5,"BC_TT":1,"SPR_DAU_DOWN":40,"BC_MODULE":9},"zm":[{"BC_NHIET":12,"BC_KHOI_TRAN":1,"BC_NUTAN":2},{"BC_KHOI":25}],"gs":{"Van t\u00edn hi\u1ec7u \u0111i\u1ec7n":1,"H\u1ec7 kh\u00ed":2,"SPR_CTDC":1},"dk":{"MFD":6,"Qu\u1ea1t h\u00fat kh\u00f3i":2,"QU\u1ea0T T\u0102NG \u00c1P":5,"\u00c2m thanh":1,"T\u1ee7 \u0111i\u1ec7n t\u1ed5ng":1,"C\u1eeda cu\u1ed1n kho":1}}') +
  (1..4 | ForEach-Object { '{"ten":"T\u1ea6NG ' + $_ + '","cot":' + (3600 * ($_ - 1)) + ',"loop":1,"iso":2,"dem":{"BC_KHOI_DC":6,"BC_KHOI_TRAN":5,"BC_NUTAN_DC":1,"BC_COI_DEN":1},"gs":{"Van gi\u00e1m s\u00e1t":1}}' }) +
  @('{"ten":"T\u1ea6NG 5","cot":14400,"loop":1,"dem":{"BC_KHOI_DC":8,"BC_COI_DEN":1}}', '{"ten":"T\u1ea6NG 5","cot":14400,"loop":2,"dem":{"BC_NHIET_DC":9,"BC_NUTAN_DC":1},"dk":{"Thang m\u00e1y":2}}',
  '{"ten":"T\u1ea6NG 6","cot":18000}',
  '{"ten":"T\u1ea6NG 7","cot":21600,"loop":2,"dem":{"BC_KHOI_DC":7,"BC_CHUONG_DC":3,"BC_R2ML":1}}') +
  (8..10 | ForEach-Object { '{"ten":"T\u1ea6NG ' + $_ + '","cot":' + (3600 * ($_ - 1)) + ',"loop":2,"dem":{"BC_KHOI_DC":7,"BC_KHOI_TRAN":9,"BC_NHIET_DC":3,"BC_COI_DEN":2,"BC_NUTAN_DC":1},"gs":{"Van gi\u00e1m s\u00e1t":1}}' })
DcGhi 'dc_10' @('{"op":"dat","ma":"BC_KHOI_DC","p":[[-9000,0],[-8000,0],[-7000,0]]}', '{"op":"ong","ma":"DAY_LOOP","p":[[-9000,0],[-4000,0]]}',
  ('{"op":"so_do","he":"bc_dc","p":[0,0],"du_phong":2,"nguon_phu":1,"ghi_chu":"CAPACITY CHECK","tang":[' + ($dcTang -join ',') + ']}'), '{"op":"dem"}', '{"op":"boc","hop":[-20000,-20000,90000,90000]}',
  '{"op":"doc","gi":"chu","l":"PCCC_SODO_TANG"}', '{"op":"anh","hop":[-500,-2000,70000,44500],"rong":1600}', '{"op":"anh","hop":[-500,-2000,31000,15000],"rong":1600}', '{"op":"anh","hop":[14000,20000,46000,44500],"rong":1600}',
  '{"op":"anh","hop":[28000,-1500,70000,13000],"rong":1600}')
# --- Dau vao sai: moi thao tac mot loi, khong ve gi.
$dcSai = @(@('"tang":[{"dem":{"BC_KHOI_DCC":3}}]', 'BC_KHOI_DCC'), @('"tang":[{"dem":{"BC_KHOI":3}}]', '"zm":\[\{"BC_KHOI":3\}\]'), @('"tang":[{"dem":{"BC_KHOI_DC":-3}}]', '-3'),
  @('"tang":[{"dem":{"BC_KHOI_DC":1.5}}]', '1\.5'), @('"tang":[{"zm":[{"BC_KHOI":20,"BC_NHIET":6}]}]', '26 '), @('"tang":[{"zm":[{"BC_KHOI_DC":2}]}]', 'BC_KHOI_DC'),
  @('"tang":[{"loop":1,"dem":{"BC_KHOI_DC":2}},{"loop":3,"dem":{"BC_KHOI_DC":2}}]', 'loop 2'), @('"tang":[{"loop":[1,2],"dem":{"BC_KHOI_DC":2}}]', '"ten"'), @('"tang":[{"ten":"A"}]', '"dem"'),
  @('"tang":[{"gs":{"VAN_LA":1}}]', 'VAN_LA'), @('"day":"DAY_LA","tang":[{"dem":{"BC_KHOI_DC":2}}]', 'DAY_LA'), @('"h":1000,"tang":[{"dem":{"BC_KHOI_DC":2}}]', '2700'),
  @('"tang":[{"dem":{"BC_KHOI_DC":2,"BC_TOHOP":1}}]', 'BC_NUTAN'), @('"du_phong":"x","tang":[{"dem":{"BC_KHOI_DC":2}}]', 'du_phong'))
DcGhi 'dc_sai' ($dcSai | ForEach-Object { '{"op":"so_do","he":"bc_dc",' + $_[0] + '}' })
# --- He cu: vi du so_do_bc.json (bo anh, dem).
Copy-Item "$GOC\07_CAD\01_TRI_THUC_VE\vi_du\so_do_bc.json" "$T\dc_bc.json"; Copy-Item "$GOC\07_CAD\01_TRI_THUC_VE\vi_du\so_do.json" "$T\dc_spr.json"

[void](ChayKb 'dckb1' ((DcSpec 'dc_1') + (DcXuat 'dc_1_x')))
[void](ChayKb 'dckbm' (@('INSUNITS', '6') + (DcSpec 'dc_m') + (DcXuat 'dc_m_x')))
[void](ChayKb 'dckb10' ((DcSpec 'dc_10') + (DcXuat 'dc_10_x')))
[void](ChayKb 'dckbsai' ((DcSpec 'dc_sai')))
[void](ChayKb 'dckbbc' ((DcSpec 'dc_bc') + (DcXuat 'dc_bc_x')))
[void](ChayKb 'dckbspr' ((DcSpec 'dc_spr') + (DcXuat 'dc_spr_x')))

$dc1 = DocKq 'dc_1'; $dx1 = DcDoc 'dc_1_x'; $dq1 = @($dc1.doc)[0]
Kiem ($dc1.ok -and $dq1.so_loop -eq 2 -and $dq1.dia_chi.'LOOP 1' -eq 24 -and $dq1.module.cm -eq 1 -and $dq1.module.zm -eq 1 -and $dq1.module.giam_sat -eq 1 -and $dq1.module.dieu_khien -eq 3 -and $dq1.thiet_bi.BC_NHIET -eq 19) `
  "so_do bc_dc 1 tang: 18 thiet bi dia chi + 6 module = 24 dia chi LOOP 1, tu 2 loop ($($dc1.loi | ConvertTo-Json -Compress -Depth 4) $($dq1 | ConvertTo-Json -Compress -Depth 4))"
Kiem (@($dq1.nhac).Count -eq 1 -and $dq1.nhac -match '"iso"' -and (DcKhoi $dx1 'BC_ISO').Count -eq 0) "so_do bc_dc khong khai iso: khong ve bo cach ly, tra mot dong nhac ($($dq1.nhac))"
# Thu tu tren vong: CM, nut, GS, ZM, khoi, nhiet, DK, DK (block dau tien cua moi ma la tren vong; bang ky hieu o ben phai cung).
$dcVong = @($dx1 | Where-Object { $_.k -eq 'INSERT' -and $_.n -in 'BC_CM', 'BC_NUTAN_DC', 'BC_MODULE', 'BC_ZM', 'BC_KHOI_DC', 'BC_NHIET_DC' } | Sort-Object { $_.p[0][0] } | Select-Object -First 8)
Kiem ((@($dcVong.n) -join ' ') -eq 'BC_CM BC_NUTAN_DC BC_MODULE BC_ZM BC_KHOI_DC BC_NHIET_DC BC_MODULE BC_MODULE') "so_do bc_dc thu tu tren vong: CM, nut, GS, ZM, khoi, nhiet, DK ($(@($dcVong.n) -join ' '))"
$dcLp = @($dx1 | Where-Object { $_.l -eq 'PCCC_SODO_DAY_LOOP' }); $dc24 = @($dx1 | Where-Object { $_.l -eq 'PCCC_SODO_DAY_NGUON_FR' })
$dcKhoi = @(DcKhoi $dx1 'BC_KHOI_DC' | Sort-Object { $_.p[0][0] })[0]; $dcSl = @(DcChu $dx1 '12' | Sort-Object { [Math]::Abs($_.p[0][0] - $dcKhoi.p[0][0]) })[0]
Kiem ([Math]::Abs($dcSl.p[0][0] - $dcKhoi.p[0][0]) -lt 60 -and $dcSl.p[0][1] -gt $dcKhoi.p[0][1] + 200 -and $dcSl.p[0][1] -lt $dcKhoi.p[0][1] + 400) "so_do bc_dc so luong ngay phia tren ky hieu: khoi $($dcKhoi.p[0] -join ',') chu 12 $($dcSl.p[0] -join ',')"
Kiem ($dcLp.Count -ge 11 -and @($dcLp | Where-Object { $_.w -ne 0 }).Count -eq 0 -and $dc24.Count -ge 5 -and @($dc24 | Where-Object { $_.w -lt 30 -and $_.p.Count -gt 1 -and ([Math]::Abs($_.p[0][1] - $_.p[1][1]) -gt 1) }).Count -eq 0) "so_do bc_dc nguon 24 V net dam ($($dc24.Count) net), loop net manh ($($dcLp.Count) net)"
# 24 V dau T vao CM va hai module dieu khien, khong vao GS, ZM.
$dcDay = ($dc24 | ForEach-Object { $_.p } | ForEach-Object { $_[1] } | Measure-Object -Minimum).Minimum
$dcCoT = @($dcVong | Where-Object { $m = $_; @($dc24 | Where-Object { $_.p.Count -eq 2 -and [Math]::Abs($_.p[0][0] - $_.p[1][0]) -lt 1 -and [Math]::Abs($_.p[0][0] - $m.p[0][0]) -lt 200 }).Count -eq 1 })
Kiem ((@($dcCoT.n) -join ' ') -eq 'BC_CM BC_MODULE BC_MODULE' -and $dcCoT[1].p[0][0] -gt $dcKhoi.p[0][0]) "so_do bc_dc nguon 24 V dau T vao CM + 2 module dieu khien, khong vao GS, ZM ($(@($dcCoT.n) -join ' '))"
$dcR = @(DcKhoi $dx1 'BC_DTCD' | Sort-Object { $_.p[0][0] })[0]; $dcN = @(DcKhoi $dx1 'BC_NUTAN' | Sort-Object { $_.p[0][0] })[0]; $dcH = @(DcKhoi $dx1 'BC_NHIET' | Sort-Object { $_.p[0][0] })[0]
Kiem ($dcH.p[0][0] -lt $dcN.p[0][0] -and $dcN.p[0][0] -lt $dcR.p[0][0] -and $dcR.p[0][1] -lt $dcKhoi.p[0][1] - 500) "so_do bc_dc nhanh ZM keo xuong: dau bao, nut, dien tro cuoi day cuoi nhanh"
Kiem ((DcCat @($dcLp + $dc24 + @($dx1 | Where-Object { $_.l -eq 'PCCC_SODO_DAY_TH' }))) -eq 0) 'so_do bc_dc 1 tang: khong day nao cat nhau'
Kiem ($dc1.hop[0] -ge 999 -and $dc1.hop[0] -lt 1100) "so_do bc_dc p = dau trai vach san duoi cung ($($dc1.hop -join ', '))"

$dcm = DocKq 'dc_m'; $dxm = DcDoc 'dc_m_x'
$dcLech = @(0..3 | ForEach-Object { [Math]::Abs($dcm.hop[$_] * 1000 - $dc1.hop[$_]) } | Measure-Object -Maximum).Maximum
Kiem ($dcm.ok -and $dcm.don_vi -eq 'm' -and $dcm.ve -eq $dc1.ve -and $dxm.Count -eq $dx1.Count -and $dcLech -lt 60) "so_do bc_dc ban ve met: cung so doi tuong, hop bang 1/1000 ban mm (ve $($dcm.ve) / $($dc1.ve), lech $dcLech mm)"

$dc10 = DocKq 'dc_10'; $dx10 = DcDoc 'dc_10_x'; $dq10 = @($dc10.doc)[0]
# LOOP 1: ham (nut 1 + CM 2 + ZM 2 + GS 4 + DK 16 = 25) + 4 tang x (6 + 5 + 1 + CM 1 + GS 1 = 14) + tang 5 (8 + CM 1 = 9) = 90. LOOP 2: tang 5 (9 + 1 + DK 2 = 12) + tang 7 (7 + 3 + 1 = 11) + 3 x (7 + 9 + 3 + 1 + 1 + 1 = 22) = 89.
Kiem ($dc10.ok -and $dq10.so_loop -eq 4 -and $dq10.dia_chi.'LOOP 1' -eq 90 -and $dq10.dia_chi.'LOOP 2' -eq 89 -and $dq10.thiet_bi.BC_ISO -eq 8 -and $dq10.thiet_bi.BC_KHOI_TRAN -eq 48 -and $dq10.module.cm -eq 10 -and $dq10.module.dieu_khien -eq 18 -and $dq10.thiet_bi.SPR_CTDC -eq 1) `
  "so_do bc_dc 10 tang 2 loop: 90 + 89 dia chi, tu 4 loop ($($dc10.loi | ConvertTo-Json -Compress -Depth 4) $($dq10 | ConvertTo-Json -Compress -Depth 4))"
Kiem ((@($dq10.bo_qua) -join ' ') -eq 'BC_TT DAY_LOOP SPR_DAU_DOWN' -and @($dq10.nhac).Count -eq 1 -and $dq10.nhac -match '9 BC_MODULE.* 20 ') "so_do bc_dc dem chep tu mat bang: bo qua day, tu, ma he khac; lech so module thi nhac ($($dq10.bo_qua -join ' ') / $($dq10.nhac))"
Kiem ((DcKhoi $dx10 'BC_ISO').Count -eq 5 -and (DcKhoi $dx10 'BC_CM').Count -eq 10 -and (DcKhoi $dx10 'BC_ZM').Count -eq 3 -and (DcKhoi $dx10 'BC_R2ML').Count -eq 2 -and (DcKhoi $dx10 'BC_CHUONG_DC').Count -eq 2 -and (DcKhoi $dx10 'BC_NGUON_PHU').Count -eq 2 -and @($dx10 | Where-Object { $_.k -eq 'SOLID' }).Count -eq 22) `
  "so_do bc_dc 10 tang: moi loai mot ky hieu moi vong + mot dong bang ky hieu, hop ky thuat 10 tang co thiet bi (ISO $((DcKhoi $dx10 'BC_ISO').Count) CM $((DcKhoi $dx10 'BC_CM').Count) ZM $((DcKhoi $dx10 'BC_ZM').Count) R2ML $((DcKhoi $dx10 'BC_R2ML').Count) SOLID $(@($dx10 | Where-Object { $_.k -eq 'SOLID' }).Count))"
Kiem ((DcChu $dx10 'LOOP 1').Count -eq 7 -and (DcChu $dx10 'LOOP 2').Count -eq 6) "so_do bc_dc nhan LOOP n: 6 + 5 vong, moi loop them mot nhan o tu ($((DcChu $dx10 'LOOP 1').Count), $((DcChu $dx10 'LOOP 2').Count))"
$dcT = @(@($dc10.doc)[2].ds); $dcCao = @($dcT | ForEach-Object { $_.p[1] })
Kiem ($dcT.Count -eq 12 -and $dcT[0].t -like '*-3.600' -and $dcT[11].t -like '*+36.000' -and @(1..11 | Where-Object { $dcCao[$_] -le $dcCao[$_ - 1] }).Count -eq 0) "so_do bc_dc tang xep tu duoi len, ten + cao do ($(@($dcT.t).Count) ten: $($dcCao -join ', '))"
$dcCoDay = @($dx10 | Where-Object { $_.l -like 'PCCC_SODO_DAY*' }); $dcCatN = DcCat $dcCoDay
Kiem ($dcCoDay.Count -gt 100 -and $dcCatN -eq 0) "so_do bc_dc 10 tang, tang 5 hai loop: khong day nao cat nhau ($($dcCoDay.Count) net, $dcCatN cho cat)"
# Truc loop 1 dung o tang 5, loop 2 len tang 10; 24 V len tang 10.
$dcTr = @($dcCoDay | Where-Object { $_.p.Count -eq 3 -and $_.p[0][0] -eq $_.p[0][0] -and $_.p[2][1] -gt $_.p[1][1] + 6000 } | Sort-Object { $_.p[1][0] })
Kiem ($dcTr.Count -eq 5 -and $dcTr[0].p[2][1] -eq $dcTr[1].p[2][1] -and $dcTr[2].p[2][1] -lt $dcTr[0].p[2][1] - 10000 -and $dcTr[4].l -eq 'PCCC_SODO_DAY_NGUON_FR' -and $dcTr[4].p[2][1] -eq $dcTr[0].p[2][1]) "so_do bc_dc truc dung: loop 2 (di, ve) ben trai len tang 10, loop 1 len tang 5, 24 V canh loop ($(@($dcTr | ForEach-Object { '' + $_.p[1][0] + ':' + $_.p[2][1] }) -join ' '))"
Kiem ((DcChu $dx10 'FAF').Count -eq 2 -and (DcChu $dx10 'VA').Count -eq 9 -and (DcChu $dx10 'LIFT').Count -eq 2 -and (DcKhoi $dx10 'SPR_CTDC').Count -eq 2) "so_do bc_dc thiet bi ngoai: chu viet tat theo so_do_dia_chi.json (khong phan biet hoa thuong, ten goi khac), ma danh muc ra ky hieu"
Kiem ($dc10.dem.BC_KHOI_DC -eq 3 -and $dc10.dem.DAY_LOOP -eq 5 -and @($dc10.dem.PSObject.Properties).Count -eq 2) "so_do bc_dc khong dem trung mat bang: dem chi 3 dau khoi + 5 m day loop ($($dc10.dem | ConvertTo-Json -Compress))"
$dcBoc = @($dc10.doc)[1]
Kiem ($dcBoc.mon -eq 4 -and @($dcBoc.dong | Where-Object { $_.ma -eq 'BC_KHOI_DC' -and $_.dung -eq 3 }).Count -eq 1 -and @($dcBoc.dong | Where-Object { $_.ma -in 'BC_CM', 'BC_ZM', 'BC_R2ML', 'BC_ISO', 'BC_COI_DEN' }).Count -eq 0) "so_do bc_dc khong vao boc: chi 4 mon cua mat bang (mon $($dcBoc.mon), ma $(@($dcBoc.dong.ma) -join ' '))"
Kiem (@($dx10 | Where-Object { $_.l -notlike 'PCCC_SODO*' }).Count -eq 0 -and $dx10.Count -eq $dc10.ve - 4) "so_do bc_dc moi doi tuong nam tren PCCC_SODO* (ve $($dc10.ve) gom 4 cua mat bang, tren PCCC_SODO* $($dx10.Count))"
foreach ($a in @($dc1.anh) + @($dc10.anh)) { "  anh: $a" }
Kiem (@($dc1.anh).Count -eq 1 -and (DocAnh $dc1.anh[0]).mau -gt 1) 'so_do bc_dc anh co hinh'

$dcs = DocKq 'dc_sai'
$dcHong = @(0..($dcSai.Count - 1) | Where-Object { $i = $_; @($dcs.loi | Where-Object { $_.i -eq $i -and $_.ly_do -match $dcSai[$i][1] }).Count -ne 1 })
Kiem ($dcs.ve -eq 0 -and @($dcs.loi).Count -eq $dcSai.Count -and $dcHong.Count -eq 0) "so_do bc_dc $($dcSai.Count) dau vao sai: bao dung loi, khong ve (ve $($dcs.ve), sai o $($dcHong -join ',')) $($dcs.loi | ConvertTo-Json -Compress)"

$dcb = DocKq 'dc_bc'; $dcp = DocKq 'dc_spr'
function DcVan($ten) { $h = [Security.Cryptography.MD5]::Create().ComputeHash([Text.Encoding]::UTF8.GetBytes((@(Get-Content "$T\$ten.txt") -join "`n"))); ($h | ForEach-Object { $_.ToString('x2') }) -join '' }
# So voi ma truoc khi them bc_dc (02/01): moi doi tuong, moi dinh y het (van tay cua tep xuat); van tay khong ghi vao ca vi doi theo hinh block thu vien.
"  he cu: van tay bc $(DcVan 'dc_bc_x'), spr $(DcVan 'dc_spr_x')"
$dxb = DcDoc 'dc_bc_x'; $dxp = DcDoc 'dc_spr_x'
$dcCu = "$($dcb.ve) $($dxb.Count) $(@($dxb | Where-Object { $_.k -eq 'INSERT' }).Count) $(@($dxb | Where-Object { $_.k -eq 'MTEXT' }).Count) / $($dcp.ve) $($dxp.Count) $(@($dxp | Where-Object { $_.k -eq 'INSERT' }).Count) $(@($dxp | Where-Object { $_.k -eq 'MTEXT' }).Count)"
Kiem ($dcCu -eq '376 376 56 153 / 48 48 10 17') "so_do he bc, spr cu khong doi: ve, doi tuong, block, chu ($dcCu)"
