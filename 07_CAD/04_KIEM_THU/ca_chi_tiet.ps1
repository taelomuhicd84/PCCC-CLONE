# Ca thu chi_tiet (to chi tiet lap dat) va to ghi chu cua thuyet_minh: 09_PCCC\08_CHI_TIET. Chay le: chay_thu.ps1 -Chi chi_tiet
# Khong dat bien $t, $loi, $c, $f (de bien cua bo thu).
Copy-Item "$GOC\03_DU_LIEU\bo_tri_chuong_exit.json" $T
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"
function CtGhi($ten, $ops) { [IO.File]::WriteAllText("$T\$ten.json", '{"ops":[' + ($ops -join ',') + ']}') }
function CtGoi($ten) { 'PCCC_SPEC'; "$T\$ten.json" }
function CtLoi($kq, $i, $mau) { @($kq.loi | Where-Object { $_.i -eq $i -and $_.ly_do -match $mau }).Count -eq 1 }
function CtTong($d) { (@($d.ds) | Measure-Object n -Sum).Sum }
$ctThuan = @(& powershell -NoProfile -ExecutionPolicy Bypass -File "$GOC\07_CAD\09_PCCC\08_CHI_TIET\04_KIEM_THU\thu_ct_thuan.ps1"); $ctMa = $LASTEXITCODE; $ctThuan | Where-Object { $_ -match '^LOI' }
Kiem ($ctMa -eq 0 -and $ctThuan -match 'TAT CA DAT') "chi_tiet: loi thuan (hinh, tri so, chon hinh, chia to) $($ctThuan[-1])"

$ctLop = '{"op":"doc","gi":"layer","l":"PCCC_SODO_CT*"}'; $ctVe = '{"op":"chi_tiet","p":[0,-50000]}'
CtGhi 'ct_a' @('{"op":"chi_tiet","p":[0,0]}', '{"op":"chi_tiet","he":["XX"],"p":[0,0]}', '{"op":"chi_tiet","ds":["TU_BC","LA"],"p":[0,0]}', '{"op":"chi_tiet","ds":["TU_BC"],"he":["BC"],"p":[0,0]}',
  '{"op":"chi_tiet","he":["BC"],"so":{"nut":1.7},"p":[0,0]}', '{"op":"chi_tiet","he":["CC"],"so":{"cuon":3},"p":[0,0]}', '{"op":"chi_tiet","he":["BC"],"cao":0,"p":[0,0]}', '{"op":"chi_tiet","he":["BC"],"den":"x","p":[0,0]}', $ctLop)
CtGhi 'ct_b' @('{"op":"dat","ma":"BC_TT","p":[0,0]}', '{"op":"dat","ma":"BC_KHOI","p":[[3000,0],[6000,0]]}', '{"op":"dat","ma":"HVT_TU","p":[9000,0]}', '{"op":"ong","ma":"ONG_DN50","p":[[0,5000],[8000,5000]]}', $ctVe, '{"op":"dem"}', $ctLop)
CtGhi 'ct_lai' @($ctVe, $ctLop)
CtGhi 'ct_de' @('{"op":"chi_tiet","ds":["EXIT_CUA"],"p":[10000,-45000]}', '{"op":"chi_tiet","ds":["EXIT_CUA"],"p":[-1000,-1000]}')
CtGhi 'ct_gc' @('{"op":"thuyet_minh","to":true,"he":["BC","KHI"],"p":[0,-200000]}', '{"op":"doc","gi":"dt","l":"PCCC_THUYET_MINH"}')
CtGhi 'ct_gc2' @('{"op":"thuyet_minh","to":true,"he":["BC","KHI"],"p":[0,-200000]}', '{"op":"doc","gi":"dt","l":"PCCC_THUYET_MINH"}')
CtGhi 'ct_m' @('{"op":"chi_tiet","ds":["TU_CC","DEN_PHONG","SU_CO","HONG_TIEP"],"so":{"cuon":2},"p":[10,20]}', '{"op":"thuyet_minh","to":true,"he":["SPR"],"p":[100,20]}')
[void](ChayKb 'ctkb1' ((CtGoi 'ct_a') + (CtGoi 'ct_b') + (CtGoi 'ct_lai') + (CtGoi 'ct_de') + (CtGoi 'ct_gc') + (CtGoi 'ct_gc2')))
[void](ChayKb 'ctkb2' (@('INSUNITS', '6') + (CtGoi 'ct_m')))

$ctQ = DocKq 'ct_a'
Kiem ((CtLoi $ctQ 0 'BC, CC, DEN') -and (CtLoi $ctQ 1 'XX') -and (CtLoi $ctQ 2 'LA;.*TU_BC') -and (CtLoi $ctQ 3 '"ds"') -and (CtLoi $ctQ 4 '5\.10\.4') -and (CtLoi $ctQ 5 'cuon') -and (CtLoi $ctQ 6 '"cao"') -and (CtLoi $ctQ 7 'tren_cua') -and -not (CtTong $ctQ.doc[0])) "chi_tiet dau vao sai: ban ve trong, he la, hinh la, ca he lan ds, nut 1,7 m, 3 cuon, cao 0 deu bao loi, khong ve ($(@($ctQ.loi).Count) loi)"
$ctQ = DocKq 'ct_b'; $ctD = @($ctQ.doc)[0]; $ctN = CtTong $ctQ.doc[1]
Kiem ($ctQ.ok -and @($ctD.to).Count -eq 2 -and ($ctD.to[0].hinh -join ',') -eq 'TU_BC,DAU_BAO' -and ($ctD.to[1].hinh -join ',') -eq 'TU_CC,TREO_ONG,XUYEN_SAN,XUYEN_TUONG,HONG_TIEP' -and @($ctD.canh_bao | Where-Object { $_ -match 'NUOC_TIEP' }).Count -eq 1) "chi_tiet tu chon hinh theo thiet bi co tren ban ve ($(@($ctD.to | ForEach-Object { $_.hinh -join ',' }) -join ' / '))"
Kiem (($ctD.to[0].hop -join ',') -eq '0,-50000,34500,-36500' -and ($ctD.to[1].hop -join ',') -eq '45000,-50000,79500,-23000' -and $ctD.to[0].ten -match '^CHI TI.T L.P') "chi_tiet tra hop, ten tung to cho to_in ($(@($ctD.to | ForEach-Object { $_.hop -join ',' }) -join ' / '))"
Kiem ($ctN -gt 500 -and $ctQ.dem.BC_TT -eq 1 -and $ctQ.dem.BC_KHOI -eq 2 -and $ctQ.dem.HVT_TU -eq 1 -and @($ctQ.dem.PSObject.Properties).Count -eq 4) "chi_tiet khong vao khoi luong: dem chi con thiet bi that ($($ctQ.dem | ConvertTo-Json -Compress))"
$ctQ = DocKq 'ct_lai'; Kiem ($ctQ.ok -and $ctQ.xoa -eq $ctN -and (CtTong $ctQ.doc[1]) -eq $ctN) "chi_tiet goi lai cung p: thay dung hinh cu ($ctN, xoa $($ctQ.xoa))"
$ctQ = DocKq 'ct_de'; Kiem ((CtLoi $ctQ 0 '"p"') -and @($ctQ.doc[0].canh_bao | Where-Object { $_ -match '"p":\[9\d{4}' }).Count -eq 1) 'chi_tiet de len to da ve: bao loi, chi cho trong; de len thiet bi: canh bao'
$ctQ = DocKq 'ct_gc'; $ctG = $ctQ.doc[0]; $ctC = @($ctQ.doc[1].ds)
Kiem ($ctQ.ok -and @($ctG.to).Count -eq 2 -and $ctC.Count -ge 3 -and ($ctG.khong_mau -join ',') -eq 'KHI' -and ($ctG.to[1].hop -join ',') -eq '45000,-200000,79500,-173000') "thuyet_minh to: bao chay ra 2 to A3, ngat cot ($($ctC.Count) cot, $(@($ctG.to | ForEach-Object { $_.hop -join ',' }) -join ' / '))"
$ctH = @($ctC | Where-Object { $_.hop -and ($_.hop[1] -lt -200000 -or $_.hop[3] -gt -173000) }); Kiem ($ctC.Count -and @($ctC | Where-Object { $_.hop }).Count -eq $ctC.Count -and $ctH.Count -eq 0) "thuyet_minh to: moi cot nam gon trong to ($($ctC[0].hop -join ','))"
$ctQ = DocKq 'ct_gc2'; Kiem ($ctQ.ok -and $ctQ.xoa -gt 0 -and @($ctQ.doc[1].ds).Count -eq $ctC.Count) 'thuyet_minh to goi lai: thay dung cot cu'
$ctQ = DocKq 'ct_m'; Kiem ($ctQ.ok -and $ctQ.don_vi -eq 'm' -and ($ctQ.doc[0].to[0].hop -join ',') -eq '10,20,44.5,47' -and ($ctQ.doc[1].to[0].hop -join ',') -eq '100,20,134.5,47') "ban ve met: to 34,5 x 27 m ($($ctQ.doc[0].to[0].hop -join ','); $($ctQ.doc[1].to[0].hop -join ','))"
