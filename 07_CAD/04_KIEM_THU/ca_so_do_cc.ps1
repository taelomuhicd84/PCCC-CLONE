# Ca thu chua chay nuoc: so_do he spr (09_PCCC\04_SO_DO_NGUYEN_LY\cad\SoDoCcNuoc.cs, hinh 19_TINH_TOAN_PCCC\10_THUY_LUC\cad\HinhTang.cs), bang dau_phun (05_THONG_KE\cad\BangDauPhun.cs),
# khoanh khu tinh va cao do cua so_do_chua_chay (10_THUY_LUC\cad\KhoanhMb.cs, HinhMatBang.cs). Chay le: chay_thu.ps1 -Chi so_do_cc.
# Khong dat bien $t, $loi, $c, $f (de bien cua bo thu). Khoang cach, khong de chu cua hinh: thu o 19_TINH_TOAN_PCCC\04_KIEM_THU_TINH\Thu10_HinhTang.cs.
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"; $env:TKPCCC_TT_DIR = "$GOC\07_CAD\19_TINH_TOAN_PCCC"; $env:TKPCCC_MAU_SD = "$T\mau_sd"
Copy-Item "$GOC\03_DU_LIEU\bo_tri_chuong_exit.json" $T
function CcGhi($ten, $ops) { [IO.File]::WriteAllText("$T\$ten.json", '{"ops":[' + ($ops -join ',') + ']}') }
function CcGoi($ten) { 'PCCC_SPEC'; "$T\$ten.json" }
# Doi tuong layer PCCC_TT_SD* ra tep: KIEU|LAYER|ten block hoac chu|x,y;x,y...
function CcXuat($ten) {
  '(progn (setq fCc (open "' + ($T -replace '\\', '/') + "/$ten.txt" + '" "w") sCc (ssget "_X" (list (cons 8 "PCCC_TT_SD*"))) iCc 0) (if sCc (repeat (sslength sCc) (setq eCc (entget (ssname sCc iCc)) iCc (1+ iCc)) ' +
  '(princ (strcat (cdr (assoc 0 eCc)) "|" (cdr (assoc 8 eCc)) "|" (cond ((cdr (assoc 2 eCc))) ((cdr (assoc 1 eCc))) (T "")) "|") fCc) ' +
  '(foreach xCc eCc (if (= (car xCc) 10) (princ (strcat (rtos (cadr xCc) 2 4) "," (rtos (caddr xCc) 2 4) ";") fCc))) (princ "\n" fCc))) (close fCc) (princ))'
}
function CcDoc($ten) { if (Test-Path "$T\$ten.txt") { @(Get-Content "$T\$ten.txt" | ForEach-Object { $o = $_ -split '\|'; if ($o.Count -eq 4) {
    $chu = [regex]::Replace($o[2], '\\[uU]\+?([0-9A-Fa-f]{4})', { param($m) [string][char][Convert]::ToInt32($m.Groups[1].Value, 16) })
    [pscustomobject]@{ k = $o[0]; l = $o[1]; n = $chu; p = @($o[3].Trim(';') -split ';' | ForEach-Object { , @($_ -split ',' | ForEach-Object { [double]$_ }) }) } } }) } }
function CcKhoi($ds, $ten) { @($ds | Where-Object { $_.k -eq 'INSERT' -and $_.n -eq "PCCC_SD_$ten" }).Count }
function CcTrong($ds, $x1, $y1, $x2, $y2) { @($ds | Where-Object { $_.p[0][0] -gt $x1 -and $_.p[0][0] -lt $x2 -and $_.p[0][1] -gt $y1 -and $_.p[0][1] -lt $y2 }) }
function CcDat($ma, $ds) { "{`"op`":`"dat`",`"ma`":`"$ma`",`"p`":[" + (($ds | ForEach-Object { "[$($_[0]),$($_[1])]" }) -join ',') + ']}' }
function CcOng($dn, $ds) { "{`"op`":`"ong`",`"ma`":`"ONG_DN$dn`",`"p`":[" + (($ds | ForEach-Object { "[$($_[0]),$($_[1])]" }) -join ',') + ']}' }
# Mat bang mot tang 20 x 10 m o goc ($x; $y): $len dau len, $xuong dau xuong, $tu tu, vong DN80, $them [[ma, x, y]...]
function CcTang($x, $y, $len, $xuong, $tu, $them) {
  CcOng 80 @(@(($x + 1000), ($y + 1000)), @(($x + 19000), ($y + 1000)), @(($x + 19000), ($y + 9000)), @(($x + 1000), ($y + 9000)), @(($x + 1000), ($y + 1000)))
  CcDat 'SPR_DAU_UP' @(for ($i = 0; $i -lt $len; $i++) { , @(($x + 2000 + 1500 * $i), ($y + 3000)) })
  CcDat 'SPR_DAU_DOWN' @(for ($i = 0; $i -lt $xuong; $i++) { , @(($x + 2000 + 1500 * $i), ($y + 6000)) })
  if ($tu) { CcDat 'HVT_TU' @(for ($i = 0; $i -lt $tu; $i++) { , @(($x + 15000 + 1500 * $i), ($y + 6000)) }) }
  foreach ($m in $them) { CcDat $m[0] @(, @(($x + $m[1]), ($y + $m[2]))) }
}
function CcHop($x, $y) { "[$x,$y,$($x + 20000),$($y + 10000)]" }
function CcT($ten, $cot, $them) { "{`"ten`":`"$ten`",`"cot`":$cot$them}" }
function CcSd($x, $y, $tang, $them) { "{`"op`":`"so_do`",`"he`":`"spr`",`"p`":[$x,$y],`"tang`":[$($tang -join ',')]$them}" }
$ccBom = ',"truc":["ONG_DN100","ONG_DN100"],"bom":{"q":35,"h":50,"be":126}'
function CcLoi($kq) { "$(@($kq.loi | ForEach-Object { $_.ly_do }) -join ' | ') / $(@($kq.doc | ForEach-Object { $_.canh_bao }) -join ' | ')" }
function CcBao($kq, $i, $mau) { @(@($kq.doc)[$i].canh_bao | Where-Object { $_ -match $mau }).Count }

# --- tang: hai tang nhu nhau + mai, 2 truc, co bom; dem mat bang truoc = sau; goi lai dung cho thay dung cai cu, cho khac giu nguyen
CcGhi 'cc_tang' (@(CcTang 0 0 6 4 1) + @(CcTang 0 20000 6 4 1) + '{"op":"dem"}' + (CcSd 200000 0 @((CcT 'TANG 1' 0 ",`"hop`":$(CcHop 0 0)"), (CcT 'TANG 2' 4200 ",`"hop`":$(CcHop 0 20000)"), (CcT 'MAI' 8400)) $ccBom) + '{"op":"bang","loai":"dau_phun","p":[0,-5000]}')
CcGhi 'cc_lai' @((CcSd 200000 0 @((CcT 'TANG 1' 0 ",`"hop`":$(CcHop 0 0)"), (CcT 'TANG 2' 4200 ",`"hop`":$(CcHop 0 20000)"), (CcT 'MAI' 8400)) $ccBom), '{"op":"dem"}')
CcGhi 'cc_khac' @((CcSd 200000 200000 @((CcT 'T1' 0 ',"dem":{"HVT_TU":2}')) ',"truc":["ONG_DN65"]'))
# --- dem: ong di qua hai khung ke nhau tinh cho mot tang theo diem giua; hai tang chung khung; hai to cua mot tang; dau ngoai khung
CcGhi 'cc_dem' (@(CcTang 50000 0 3 0 1 @(, @('SPR_DAU_UP', 19000, -2000))) + @(CcTang 70000 0 2 0 1) + @(CcTang 90000 0 5 0 2) + (CcOng 125 @(@(72000, 500), @(132000, 500))) + (CcOng 150 @(@(55000, 500), @(58000, 500))) +
  (CcSd 400000 0 @((CcT 'A' 0 ",`"hop`":[$(CcHop 50000 0),$(CcHop 70000 0)]"), (CcT 'B' 3000 ",`"hop`":$(CcHop 90000 0)"), (CcT 'C' 6000 ",`"hop`":$(CcHop 90000 0)")) $ccBom))
# --- van bao dong: moi tang mot van = ve o tang; chi mot tang co = tram 1 bao dong + 1 van mot chieu; khong tang nao = tram 2 van bao dong
$ccVbd = { param($y, $a, $b) CcSd 600000 $y @((CcT 'T1' 0 ",`"dem`":{`"SPR_DAU_UP`":9$a}"), (CcT 'T2' 3000 ",`"dem`":{`"SPR_DAU_UP`":9$b}")) $ccBom }
CcGhi 'cc_van' @((& $ccVbd 0 ',"SPR_VAN_BD":1' ',"SPR_VAN_BD":1'), (& $ccVbd 200000 ',"SPR_VAN_BD":1' ''), (& $ccVbd 400000 '' ''))
# --- khong co so lieu bom; chi co tu; gioi han mot cum van bao dong
CcGhi 'cc_khac2' @((CcSd 800000 0 @((CcT 'T1' 0 ',"dem":{"SPR_DAU_UP":9}')) ',"truc":["ONG_DN100","ONG_DN100"]'), (CcSd 800000 200000 @((CcT 'T1' 0 ',"dem":{"HVT_TU":2}')) ',"truc":["ONG_DN65"],"bom":{"q":5,"h":40,"be":54}'), (CcSd 800000 400000 @((CcT 'T1' 0 ',"dem":{"SPR_DAU_UP":9}')) ',"truc":["ONG_DN100","ONG_DN100"],"bom":{"q":35,"h":50,"be":400,"du_phong":"dien","cho_be":"ngang","hang":"D","q_bu":1.5,"h_bu":63}'),
  (CcSd 800000 600000 @((CcT 'T1' 0 ',"dem":{"HVT_TU":4}'), (CcT 'T2' 3000 ',"dem":{"HVT_TU":4}')) ',"bom":{"q":10,"h":50,"be":1250,"dn_cap_be":80,"dn_tiep":100,"dn_thu":65}'))
# --- van tren mat bang: hai van cong kep van bao dong, van xa khi, dong ho ap, hong tiep nuoc ve dung cho, dung so
CcGhi 'cc_mb' (@(CcTang 0 60000 6 0 1 @(@('SPR_VAN_BD', 3000, 1000), @('SPR_VAN_OSY_DN80', 2000, 1000), @('SPR_VAN_OSY_DN80', 4000, 1000), @('SPR_VAN_XK', 9000, 3500), @('DH_AP', 9500, 3500), @('NUOC_TIEP', 1500, 500))) + (CcSd 1600000 0 @((CcT 'T1' 0 ",`"hop`":$(CcHop 0 60000)")) $ccBom))
$ccCum = { param($y, $ds) CcSd 1000000 $y @($i = 0; foreach ($d in $ds) { CcT "T$i" ($i * 3000) ",`"dem`":{$d}"; $i++ }) $ccBom }
CcGhi 'cc_cum' @((& $ccCum 0 @('"SPR_DAU_UP":801')), (& $ccCum 200000 @('"SPR_DAU_UP":801,"SPR_CTDC":1')), (& $ccCum 400000 @('"SPR_DAU_UP":1201,"SPR_CTDC":1')), (& $ccCum 600000 @('"SPR_DAU_UP":700,"SPR_VAN_BD":1', '"SPR_DAU_UP":700,"SPR_VAN_BD":1')))
# --- bang dau_phun: bac du phong, n_tinh, tong cac so_do dung truoc
$ccBang = @(foreach ($x in @(99, 0), @(100, 0), @(999, 0), @(1000, 0)) { ,$x })
foreach ($x in $ccBang) { CcGhi "cc_b$($x[0])" @((CcSd 1200000 (200000 * $ccBang.IndexOf($x)) @((CcT 'T1' 0 ",`"dem`":{`"SPR_DAU_UP`":$($x[0]),`"SPR_DRENCHER`":$($x[0])}")) $ccBom), "{`"op`":`"bang`",`"loai`":`"dau_phun`",`"p`":[0,$(-10000 - 5000 * $ccBang.IndexOf($x))]}") }
CcGhi 'cc_bn' @((CcSd 1400000 0 @((CcT 'T1' 0 ',"dem":{"SPR_DAU_UP":90,"SPR_DAU_DOWN":9}')) $ccBom), '{"op":"bang","loai":"dau_phun","p":[0,-40000],"n_tinh":12}', '{"op":"bang","loai":"dau_phun","p":[2000,-40200],"n_tinh":12}')
# --- dau vao sai: moi goi mot loi, khong ve
$ccSai = [ordered]@{
  truc3 = @('"truc".+3', (CcSd 0 300000 @((CcT 'T1' 0 ',"dem":{"SPR_DAU_UP":9}')) ',"truc":["ONG_DN100","ONG_DN100","ONG_DN100"]'))
  denhau = @('nhau', (CcSd 0 300000 @((CcT 'T1' 0 ",`"hop`":$(CcHop 0 0)"), (CcT 'T2' 3000 ',"hop":[10000,5000,40000,15000]')) $ccBom))
  mala = @('SPR_DAU_DWN', (CcSd 0 300000 @((CcT 'T1' 0 ',"dem":{"SPR_DAU_DWN":9}')) $ccBom))
  hang = @('"hang"', (CcSd 0 300000 @((CcT 'T1' 0 ',"dem":{"SPR_DAU_UP":9}')) ',"bom":{"q":35,"h":50,"be":126,"hang":"F"}'))
  dn = @('"dn_cap_be"', (CcSd 0 300000 @((CcT 'T1' 0 ',"dem":{"HVT_TU":2}')) ',"bom":{"q":10,"h":50,"be":54,"dn_cap_be":77}'))
  de = @('"p"', (CcSd 0 0 @((CcT 'T1' 0 ",`"hop`":$(CcHop 0 0)")) $ccBom))
}
foreach ($x in $ccSai.Keys) { CcGhi "cc_s_$x" @($ccSai[$x][1]) }
[void](ChayKb 'cckb1' ((CcGoi 'cc_tang') + (CcXuat 'cc_x1') + (CcGoi 'cc_khac') + (CcXuat 'cc_x2') + (CcGoi 'cc_lai') + (CcXuat 'cc_x3') + (CcGoi 'cc_dem') + (CcGoi 'cc_van') + (CcGoi 'cc_khac2') + (CcGoi 'cc_cum') + (CcGoi 'cc_mb') +
  @($ccBang | ForEach-Object { CcGoi "cc_b$($_[0])" }) + (CcGoi 'cc_bn') + @($ccSai.Keys | ForEach-Object { CcGoi "cc_s_$_" }) + (CcXuat 'cc_x4')))
$kCc = DocKq 'cc_tang'; $xCc = CcDoc 'cc_x1'; $ccD = @($kCc.doc)
Kiem ($kCc.ok -and $ccD[0].dau -eq 20 -and $ccD[0].tu -eq 2 -and $ccD[0].bom -eq 'spec' -and (CcKhoi $xCc 'CONG_TAC_DONG') -eq 5 -and (CcKhoi $xCc 'TU_1') -eq 3 -and (CcKhoi $xCc 'VAN_XA_KHI') -eq 4 -and (CcKhoi $xCc 'VAN_BAO_DONG') -eq 3 -and (CcKhoi $xCc 'VAN_GIAM_AP') -eq 3 -and (CcBao $kCc 0 'TANG 1: van gi.m s.t, c.ng t.c d.ng ch.y.+TANG 2: van gi.m s.t') -eq 1) `
  "so_do spr hai tang: 20 dau, 2 tu; 2 nhanh co cong tac dong chay moi tang, 2 van xa khi truc + 1 o ong gop, 2 van bao dong o tram (ca bang ky hieu) ($($ccD[0] | ConvertTo-Json -Compress -Depth 4) fs $(CcKhoi $xCc 'CONG_TAC_DONG') tu $(CcKhoi $xCc 'TU_1') xk $(CcKhoi $xCc 'VAN_XA_KHI') bd $(CcKhoi $xCc 'VAN_BAO_DONG')) $(CcLoi $kCc)"
Kiem ((@($xCc | Where-Object { $_.n -match '^\+4\.200$' }).Count -eq 1) -and @($xCc | Where-Object { $_.n -match 'H..NG L.N: 6$' }).Count -eq 2 -and @($xCc | Where-Object { $_.n -match 'H..NG XU.NG: 4$' }).Count -eq 2 -and @($xCc | Where-Object { $_.n -eq 'DN80' }).Count -eq 2 + 1) `
  "so_do spr: cao do, so dau len / xuong tung tang, co vong DN80 doc tu mat bang (them 1 DN80 cua hong lay nuoc tram bom) (DN80: $(@($xCc | Where-Object { $_.n -eq 'DN80' }).Count))"
$k2Cc = DocKq 'cc_lai'
Kiem ($kCc.dem.SPR_DAU_UP -eq 12 -and $k2Cc.dem.SPR_DAU_UP -eq 12 -and $k2Cc.dem.HVT_TU -eq 2 -and -not $k2Cc.dem.SPR_VAN_BD -and $k2Cc.dem.ONG_DN80 -eq $kCc.dem.ONG_DN80 -and @($k2Cc.dem.PSObject.Properties.Name | Where-Object { $_ -match 'DN100|DN50' }).Count -eq 0) `
  "so_do spr khong vao khoi luong: dem truoc $($kCc.dem | ConvertTo-Json -Compress), sau $($k2Cc.dem | ConvertTo-Json -Compress)"
$x2Cc = CcDoc 'cc_x2'; $x3Cc = CcDoc 'cc_x3'
Kiem ($k2Cc.ok -and $k2Cc.xoa -eq $xCc.Count -and $xCc.Count -gt 200 -and $x2Cc.Count -gt $xCc.Count + 30 -and $x3Cc.Count -eq $x2Cc.Count) "so_do spr goi lai dung p: thay dung hinh cu, so do o p khac giu nguyen ($($xCc.Count) / $($x2Cc.Count) / $($x3Cc.Count), xoa $($k2Cc.xoa))"
Kiem (@($kCc.doc)[1].thiet_ke.SPR_DAU_UP -eq 12 -and @($kCc.doc)[1].thiet_ke.SPR_DAU_DOWN -eq 8) "bang dau_phun sau so_do: tong cac tang ($($ccD[1] | ConvertTo-Json -Compress -Depth 4))"
$kCc = DocKq 'cc_dem'; $x4Cc = CcDoc 'cc_x4'; $ccV = CcTrong $x4Cc 390000 -100000 500000 100000
Kiem ($kCc.ok -and @($kCc.doc)[0].dau -eq 15 -and @($kCc.doc)[0].tu -eq 5 -and @($ccV | Where-Object { $_.n -match 'T. CH.A CH.Y: 1$' }).Count -eq 1 -and @($ccV | Where-Object { $_.n -match 'T. CH.A CH.Y: 2$' }).Count -eq 2 -and @($ccV | Where-Object { $_.n -eq 'DN125' }).Count -eq 2 -and @($ccV | Where-Object { $_.n -eq 'DN80' }).Count -eq 1 + 1 -and @($ccV | Where-Object { $_.n -eq 'DN150' }).Count -eq 0 -and (CcBao $kCc 0 'Ngo.i m.i khung.+ 13 SPR_DAU_UP, 8 SPR_DAU_DOWN, 2 HVT_TU') -eq 1) `
  "so_do spr khung: hai to mot tang cong dau (3 + 2), tu lay so lon nhat; hai tang chung khung deu 5 dau; dau ngoai khung co canh bao ($(@($kCc.doc)[0] | ConvertTo-Json -Compress -Depth 4)) $(CcLoi $kCc)"
$kCc = DocKq 'cc_van'; $ccV = @(0, 200000, 400000 | ForEach-Object { $v = CcTrong $x4Cc 560000 ($_ - 90000) 700000 ($_ + 100000); "$(CcKhoi $v 'VAN_BAO_DONG') $(CcKhoi $v 'CONG_TAC_DONG')" })
Kiem ($kCc.ok -and $ccV[0] -eq '3 0' -and $ccV[1] -eq '2 5' -and $ccV[2] -eq '3 5') "so_do spr van bao dong + cong tac dong chay, ca bang ky hieu: tung tang / mot van o tram / hai van o tram ($($ccV -join ', ')) $(CcLoi $kCc)"
$kCc = DocKq 'cc_khac2'; $ccV = CcTrong $x4Cc 760000 -90000 900000 100000; $ccW = CcTrong $x4Cc 760000 110000 900000 300000
Kiem ($kCc.ok -and @($kCc.doc)[0].bom -eq 'khong' -and (CcBao $kCc 0 'so_do_chua_chay') -eq 1 -and (CcKhoi $ccV 'BOM') -eq 0 -and (CcKhoi $ccW 'BOM') -gt 0) "so_do spr khong co so lieu bom: khong ve tram bom, co canh bao ($(CcKhoi $ccV 'BOM') / $(CcKhoi $ccW 'BOM') bom) $(CcLoi $kCc)"
Kiem (@($ccW | Where-Object { $_.n -match 'DAU_|VAN_BAO_DONG|CONG_TAC_DONG' -and $_.k -eq 'INSERT' }).Count -eq 0 -and (CcKhoi $ccW 'TU_1') -eq 3 -and (CcKhoi $ccW 'VAN_GIAM_AP') -eq 0) "so_do spr chi co tu: khong dau phun, khong van bao dong, khong cong tac dong chay; 2 tu + bang ky hieu"
$ccV = CcTrong $x4Cc 760000 310000 900000 500000; $q = @($kCc.doc)[1].tram; $r = @($kCc.doc)[2].tram
Kiem ($q.so_bom -eq 2 -and $q.dn_bu -eq 0 -and $q.gio_phuc_hoi -eq 24 -and (CcKhoi $ccW 'BOM') -eq 2 -and (CcKhoi $ccW 'BOM_BU') -eq 0 -and (CcKhoi $ccW 'BINH_TICH_AP') -eq 0 -and (CcKhoi $ccW 'RO_HUT') -eq 3) "so_do spr chi co tu: tram 2 bom, khong bu ap, khong binh tich ap ($($q | ConvertTo-Json -Compress))"
Kiem ($r.so_bom -eq 3 -and $r.du_phong -eq 'dien' -and $r.cho_be -eq 'ngang' -and $r.gio_phuc_hoi -eq 36 -and $r.dn_tiep -eq 80 -and $r.dn_bu -eq 50 -and (CcKhoi $ccV 'BOM_BU') -eq 1 -and (CcKhoi $ccV 'RO_HUT') -eq 0 -and @($ccV | Where-Object { $_.n -eq 'EP-02' }).Count -eq 2 -and @($ccV | Where-Object { $_.n -match 'DP-01|M.I N..C' }).Count -eq 0 -and @($ccV | Where-Object { $_.n -eq '1,5' -or $_.n -eq '63' }).Count -eq 2) "so_do spr bom du phong dong co dien, be ngang bom, hang D: EP-02, khong ro hut, khong moi, phuc hoi 36 gio ($($r | ConvertTo-Json -Compress))"
$ccV = CcTrong $x4Cc 760000 510000 900000 700000; $q = @($kCc.doc)[3].tram
Kiem (($q.dn_truc -join ' ') -eq '100' -and $q.dn_gop -eq 100 -and (CcBao $kCc 3 'Ch.a bi.t c. tr.c c.p.+DN100') -eq 1 -and @($ccV | Where-Object { $_.n -match '^DN(15|20|25|32)$' }).Count -eq 0) "so_do spr chi co tu, co bom, khong khai truc: truc DN100 kem canh bao, khong phai DN15 ($($q | ConvertTo-Json -Compress)) $(CcLoi $kCc)"
Kiem ($q.dn_cap_be -eq 80 -and $q.dn_tiep -eq 100 -and $q.dn_thu -eq 65 -and @($ccV | Where-Object { $_.n -match 'NG DN80$' }).Count -ge 2 -and (CcBao $kCc 3 '5\.7\.13') -eq 1) "so_do spr khai dn_cap_be, dn_tiep, dn_thu: len hinh; be 1250 m3 nhac chia hai be"
$kCc = DocKq 'cc_mb'; $ccV = CcTrong $x4Cc 1560000 -90000 1700000 100000
Kiem ($kCc.ok -and (CcKhoi $ccV 'VAN_BAO_DONG') -eq 2 -and (CcKhoi $ccV 'VAN_XA_KHI') -eq 3 -and (CcKhoi $ccV 'VAN_CONG') -eq 0 -and @($ccV | Where-Object { $_.n -match '^DN50 X' }).Count -eq 1) "so_do spr theo mat bang: 1 van bao dong, 1 van xa khi + 1 o ong gop (them bang ky hieu), khong van cong thuong, 1 ong xa cuoi vong (bd $(CcKhoi $ccV 'VAN_BAO_DONG') xk $(CcKhoi $ccV 'VAN_XA_KHI')) $(CcLoi $kCc)"
$kCc = DocKq 'cc_cum'; $ccV = @(0..3 | ForEach-Object { CcBao $kCc $_ 'M.t c.m van b.o ..ng' })
Kiem ($kCc.ok -and ($ccV -join ' ') -eq '1 0 1 0') "so_do spr qua so dau mot cum van bao dong: 801 co, 801 du cong tac dong chay khong, 1201 co, 2 x 700 moi tang mot van khong ($($ccV -join ' ')) $(CcLoi $kCc)"
$ccV = @($ccBang | ForEach-Object { $q = DocKq "cc_b$($_[0])"; @($q.doc)[1].du_phong.SPR_DAU_UP }); $ccW = @($ccBang | ForEach-Object { $q = DocKq "cc_b$($_[0])"; "$(@($q.doc)[1].du_phong.SPR_DRENCHER)$(CcBao $q 1 'n_tinh')$(CcBao $q 0 'SPR_DRENCHER')" }); $kCc = DocKq 'cc_bn'; $q = @($kCc.doc)[1].du_phong
Kiem (($ccV -join ' ') -eq '3 10 10 15' -and ($ccW -join ' ') -eq '111 211 211 311' -and (CcBao $kCc 1 'n_tinh') -eq 0 -and $q.SPR_DAU_UP -eq 22 -and $q.SPR_DAU_DOWN -eq 3) "bang dau_phun: du phong 99 / 100 / 999 / 1000 dau ($($ccV -join ' ')); 90 + 9 dau, 12 dau tinh: khong it hon 2 x 12, chia theo loai lam tron len ($($q | ConvertTo-Json -Compress)) $(CcLoi $kCc)"
$q = @($kCc.doc | Where-Object { $_.doi_cho }); Kiem ($q.Count -eq 1 -and $q[0].doi_cho[0] -gt 14000 -and $q[0].doi_cho[1] -eq -40200) "bang chen de len bang co san: doi sang phai, bao cho moi ($($q.doi_cho -join ','))"
foreach ($x in $ccSai.Keys) { $kCc = DocKq "cc_s_$x"; Kiem ($kCc -and $kCc.ve -eq 0 -and @($kCc.loi).Count -eq 1 -and $kCc.loi[0].ly_do -match $ccSai[$x][0]) "so_do spr sai ($x): bao mot loi, khong ve $(CcLoi $kCc)" }

# --- canh bao: moi so_do mot loai; h nho tu lay 12 x cao; xa "" = khong truc xa
$ccBt = ',"bom":{"q":10,"h":30,"be":54}'
CcGhi 'cc_bao' @((CcSd 1600000 0 @((CcT 'T1' 0 ',"dem":{"SPR_DAU_UP":9}'), (CcT 'T2' 3000 ',"hop":[1500000,0,1510000,10000]')) ',"truc":["ONG_DN100"],"h":1000,"xa":""'),
  (CcSd 1600000 200000 @(0..16 | ForEach-Object { CcT "T$_" ($_ * 3000) ',"dem":{"HVT_TU":2}' }) ",`"truc`":[`"ONG_DN80`",`"ONG_DN80`"]$ccBt"),
  (CcSd 1600000 400000 @((CcT 'T1' 0 ',"dem":{"HVT_TU":12}')) ",`"truc`":[`"ONG_DN80`",`"ONG_DN80`"]$ccBt"),
  (CcSd 1600000 600000 @((CcT 'T1' 0 ',"dem":{"SPR_DAU_UP":700,"SPR_CTDC":1}'), (CcT 'T2' 3000 ',"dem":{"SPR_DAU_UP":700,"SPR_CTDC":1,"SPR_VAN_BD":1}'), (CcT 'T3' 6000 ',"dem":{"SPR_DAU_UP":700,"SPR_CTDC":1,"SPR_VAN_BD":1}')) $ccBom),
  (CcSd 1600000 800000 @((CcT 'T1' 0 ',"dem":{"SPR_DAU_UP":1300,"SPR_CTDC":2,"SPR_VAN_BD":2}')) $ccBom),
  '{"op":"net","l":"KT_TUONG","p":[[1590000,990000],[1591000,990000]]}', (CcSd 1600000 1000000 @((CcT 'T1' 0 ',"dem":{"HVT_TU":1}')) ",`"truc`":[`"ONG_DN65`"]$ccBt"))
[void](ChayKb 'cckb5' ((CcGoi 'cc_bao') + (CcXuat 'cc_x5') + @('_.ZOOM', '_E', '(progn (setq sCp (ssget "_C" (list 1560000.0 370000.0) (list 1640000.0 450000.0))) (princ))', '_.COPY', '(eval sCp)', '', '0,0', '300000,0') + (CcGoi 'cc_bao') + (CcXuat 'cc_x6')))
$kCc = DocKq 'cc_bao'; $x5Cc = CcDoc 'cc_x5'; $x6Cc = CcDoc 'cc_x6'; $ccV = CcTrong $x5Cc 1560000 -90000 1640000 100000
$ccY = @($ccV | Where-Object { $_.n -match '^(.0\.000|\+3\.000)$' } | ForEach-Object { $_.p[0][1] } | Sort-Object)
Kiem ($kCc.ok -and (CcBao $kCc 0 '5\.2\.24') -eq 1 -and (CcBao $kCc 0 'Khung kh.ng c. .+T2') -eq 1 -and $ccY.Count -eq 2 -and [Math]::Abs($ccY[1] - $ccY[0] - 3000) -lt 1 -and @($ccV | Where-Object { $_.n -match 'H. GA' }).Count -eq 0) "so_do spr: mot truc, khung trong co canh bao; h 1000 tu lay 3000; xa rong khong ve truc xa ($($ccY -join ' ')) $(CcLoi $kCc)"
$ccV = CcTrong $x5Cc 1598000 399000 1640000 420000; $ccW = @($ccV | Where-Object { $_.n -eq 'PCCC_SD_VAN_XA_KHI' } | ForEach-Object { $_.p[0][1] })
Kiem ((CcBao $kCc 1 '17 t.ng') -eq 1 -and (CcKhoi $ccV 'VAN_KHOA') -eq 2 -and $ccW.Count -eq 2 -and $ccW[0] -eq $ccW[1] -and (CcBao $kCc 1 'H\.2\.17') -eq 0 -and (CcBao $kCc 2 'H\.2\.17.+T1: 6') -eq 1) "so_do spr chi co tu, hai truc: moi truc mot nhanh co van khoa, cung len mot tang; 12 tu: canh bao 6 tu mot nhanh; 17 tang canh bao chia vung (van khoa $(CcKhoi $ccV 'VAN_KHOA'), xa khi $($ccW -join ' ')) $(CcLoi $kCc)"
$ccV = CcTrong $x5Cc 1598000 799000 1640000 820000
Kiem ((CcBao $kCc 3 'T1: 0, T2: 1, T3: 1') -eq 1 -and (CcBao $kCc 3 'M.t c.m') -eq 0 -and (CcBao $kCc 3 '2100 .+ 2 van b.o ..ng') -eq 1 -and (CcBao $kCc 4 '1300 .+ 2 van b.o ..ng') -eq 1 -and (CcBao $kCc 4 'M.t c.m') -eq 0 -and (CcKhoi $ccV 'CONG_TAC_DONG') -ge 2) "so_do spr van bao dong khac so do: neu tung tang, khong khang dinh mot cum; tang co ca cong tac dong chay thi ve ca hai (cong tac $(CcKhoi $ccV 'CONG_TAC_DONG')) $(CcLoi $kCc)"
Kiem ((CcBao $kCc 5 '.. l.n \d+ ..i t..ng c. s.n') -eq 1 -and (CcBao $kCc 4 'c. s.n') -eq 0 -and (CcBao $kCc 2 'c. s.n') -eq 0) "so_do spr de len hinh co san: canh bao, chay lai dung cho cu thi khong (lan hai: $(CcBao $kCc 2 'c. s.n') / $(CcBao $kCc 4 'c. s.n') / $(CcBao $kCc 5 'c. s.n')) $(CcLoi $kCc)"
$ccV = (CcTrong $x5Cc 1560000 370000 1640000 450000).Count; $ccW = (CcTrong $x6Cc 1860000 370000 1940000 450000).Count
Kiem ($ccV -gt 200 -and $ccW -eq $ccV -and $x6Cc.Count -eq $x5Cc.Count + $ccV) "so_do spr goi lai: ban nguoi dung COPY ra cho khac con nguyen ($ccV / $ccW, tong $($x5Cc.Count) / $($x6Cc.Count))"

# --- block cua nguoi dung co goc dat cach hinh 60 m: thuoc khung chua hinh, khong theo diem chen
CcGhi 'cc_goc' @((CcSd 200000 0 @((CcT 'T1' 0 ',"hop":[50000,50000,70000,70000]')) $ccBom))
[void](ChayKb 'cckb4' (@('(progn (entmake (list (cons 0 "BLOCK") (cons 2 "SPR_DAU_UP") (cons 70 0) (list 10 0.0 0.0 0.0))) (entmake (list (cons 0 "CIRCLE") (cons 8 "0") (list 10 60000.0 60000.0 0.0) (cons 40 200.0))) (entmake (list (cons 0 "ENDBLK"))) (entmake (list (cons 0 "INSERT") (cons 2 "SPR_DAU_UP") (list 10 0.0 0.0 0.0))) (princ))') + (CcGoi 'cc_goc')))
$kCc = DocKq 'cc_goc'; Kiem ($kCc.ok -and @($kCc.doc)[0].dau -eq 1) "so_do spr: dau phun co goc block xa hinh van thuoc khung chua hinh $(CcLoi $kCc)"

# --- khoanh khu tinh tren mat bang + cao do + so_do dung so lieu phien: xuong 48 dau goc xa, ban ve mm va m; chay hai lan
function CcXuong($x, $y, $k) { # truc chinh DN100 y = 0, 8 nhanh DN50 dai 9 m hai ben, dau cach 3 x 3 m
  CcOng 100 @(@(($x - 3000 * $k), $y), @(($x + 21000 * $k), $y))
  for ($i = 0; $i -lt 8; $i++) { CcOng 50 @(@(($x + 3000 * $k * $i), ($y - 9000 * $k)), @(($x + 3000 * $k * $i), ($y + 9000 * $k))) }
  CcDat 'SPR_DAU_UP' @(for ($i = 0; $i -lt 8; $i++) { foreach ($j in -3, -2, -1, 1, 2, 3) { , @(($x + 3000 * $k * $i), ($y + 3000 * $k * $j)) } })
}
function CcMb($ten, $k) {
  $x = 2000000 * $k; $y = -1000000 * $k
  $sd = { param($ts) "{`"op`":`"so_do_chua_chay`",`"khung`":[[$($x - 5000 * $k),$($y - 11000 * $k)],[$($x + 25000 * $k),$($y + 11000 * $k)]],`"cao_san`":4.2,`"cao_ong`":5,`"nhom`":`"2`",`"tham_so`":{$ts}}" }
  CcGhi "${ten}1" (@(CcXuong $x $y $k) + (& $sd '"TL_SD_CAO_DO":"BOP"') + '{"op":"dem"}')
  CcGhi "${ten}2" @((& $sd '"TL_SD_CAO_DO":"Kh\u00f4ng","TL_SD_TI_LE":700' ), '{"op":"dem"}', (CcSd ($x + 500000 * $k) ($y + 900000 * $k) @((CcT 'T1' 0 ',"dem":{"SPR_DAU_UP":48}')) ''))
  if ($k -ne 1) { 'INSUNITS'; '6' }
  (CcGoi "${ten}1") + (CcXuat "${ten}_x1") + (CcGoi "${ten}2") + (CcXuat "${ten}_x2")
}
# nha thu hai cung ban ve ma khong khai "bom": lay so cua phien, co nhac; bang goi le dem ca ban ve, goi lai con mot bang; hong nuoc mach rieng
CcGhi 'cc_nha2' (@(CcTang 2300000 0 3 0 0) + (CcSd 2700000 2000000 @((CcT 'B' 0 ",`"hop`":$(CcHop 2300000 0)")) '') + "{`"op`":`"bang`",`"loai`":`"dau_phun`",`"hop`":$(CcHop 2300000 0),`"p`":[2700000,1500000]}")
foreach ($i in 1, 2) { CcGhi "cc_ca$i" @('{"op":"bang","loai":"dau_phun","p":[2700000,1400000]}') }
CcGhi 'cc_rieng' @('{"op":"so_do_chua_chay","khung":[[1995000,-1011000],[2025000,-989000]],"cao_san":4.2,"cao_ong":5,"nhom":"2","so_tia":1,"tham_so":{"TL_HONG_CO":"C\u00f3","TL_HONG_MACH":"Ri\u00eang"}}', (CcSd 2700000 2400000 @((CcT 'T1' 0 ',"dem":{"SPR_DAU_UP":48,"HVT_TU":2}')) ''))
# nhom 1, dau cach 3 x 3 m: q1 = 0,72 l/s chi co P1 0,029 MPa => may nang len du 0,05 MPa; goi lai nhom 2 thi tinh tu dau, khong giu so da nang
CcGhi 'cc_q1' @(foreach ($n in 1, 2) { "{`"op`":`"so_do_chua_chay`",`"khung`":[[1995000,-1011000],[2025000,-989000]],`"cao_san`":4.2,`"cao_ong`":5,`"nhom`":`"$n`"}" })
[void](ChayKb 'cckb2' ((CcMb 'cc_mm' 1) + (CcGoi 'cc_nha2') + (CcGoi 'cc_ca1') + (CcGoi 'cc_ca2') + (CcGoi 'cc_rieng') + (CcGoi 'cc_q1'))); [void](ChayKb 'cckb3' (CcMb 'cc_m' 0.001))
$kCc = DocKq 'cc_nha2'; $ccD = @($kCc.doc)
Kiem ($kCc.ok -and $ccD[0].bom -eq 'phien' -and $ccD[0].dau -eq 3 -and (CcBao $kCc 0 'S. li.u b.m.+khung kh.c') -eq 1 -and (CcBao $kCc 1 'khung kh.c.+n_tinh') -eq 1 -and (CcBao (DocKq 'cc_mm2') 1 'khung kh.c') -eq 0) "nha khac nha da tinh: so_do, bang dau_phun nhac so lieu bom, so dau tinh toan lay o khung khac $(CcLoi $kCc)"
$kCc = DocKq 'cc_ca1'; $k2Cc = DocKq 'cc_ca2'
Kiem ($kCc.ok -and $k2Cc.ok -and $kCc.xoa -eq 0 -and $k2Cc.xoa -eq 2 -and (CcBao $kCc 0 '..m c. b.n v.') -eq 1) "bang dau_phun goi le: nhac dem ca ban ve, goi lai dung p thi thay bang va tieu de cu (xoa $($kCc.xoa) / $($k2Cc.xoa)) $(CcLoi $kCc)"
$kCc = DocKq 'cc_rieng'; Kiem ($kCc.ok -and (CcBao $kCc 1 'm.ch ri.ng') -eq 1) "so_do spr khi phien tinh khai hong nuoc mach rieng: nhac sua tay $(CcLoi $kCc)"
$kCc = DocKq 'cc_q1'; Kiem ($kCc.ok -and (CcBao $kCc 0 'q1 = 0,95\d l/s r.i t.nh l.i') -eq 1 -and (CcBao $kCc 1 'TL_Q1') -eq 0) "dau chu dao duoi ap toi thieu: may nang q1, bao TL_Q1; lan sau du ap thi khong nang $(CcLoi $kCc)"
function CcTrongMay($dg, $x, $y) { $r = $false; for ($i = 0; $i -lt $dg.Count; $i++) { $a = $dg[$i]; $b = $dg[($i + 1) % $dg.Count]; if (($a[1] -gt $y) -ne ($b[1] -gt $y) -and $x -lt ($b[0] - $a[0]) * ($y - $a[1]) / ($b[1] - $a[1]) + $a[0]) { $r = -not $r } }; $r }
foreach ($m in @(, @('cc_mm', 1)) + @(, @('cc_m', 0.001))) {
  $ten = $m[0]; $k = $m[1]; $kCc = DocKq "${ten}1"; $k2Cc = DocKq "${ten}2"; $d1 = @($kCc.doc)[0]; $mb = CcTrong (CcDoc "${ten}_x1") (1990000 * $k) (-1020000 * $k) (2030000 * $k) (-980000 * $k); $mb2 = CcTrong (CcDoc "${ten}_x2") (1990000 * $k) (-1020000 * $k) (2030000 * $k) (-980000 * $k)
  $mayTo = @($mb2 | Where-Object { $_.k -eq 'LWPOLYLINE' -and $_.l -match 'VUNG$' }); $soTo = 0
  if ($mayTo.Count) { for ($i = 0; $i -lt 8; $i++) { foreach ($j in -3, -2, -1, 1, 2, 3) { if (CcTrongMay $mayTo[0].p ((2000000 + 3000 * $i) * $k) ((-1000000 + 3000 * $j) * $k)) { $soTo++ } } } }
  $may = @($mb | Where-Object { $_.k -eq 'LWPOLYLINE' -and $_.l -match 'VUNG$' } | Sort-Object { $_.p.Count } | Select-Object -Last 1)
  $so = 0; if ($may.Count) { for ($i = 0; $i -lt 8; $i++) { foreach ($j in -3, -2, -1, 1, 2, 3) { if (CcTrongMay $may[0].p ((2000000 + 3000 * $i) * $k) ((-1000000 + 3000 * $j) * $k)) { $so++ } } } }
  $chu = @($mb | Where-Object { $_.n -match '; (\d+) ' } | ForEach-Object { [int][regex]::Match($_.n, '; (\d+) ').Groups[1].Value })
  Kiem ($kCc.ok -and $so -gt 0 -and $chu.Count -eq 1 -and $chu[0] -eq $so -and $soTo -eq $so) "khoanh khu tinh ($ten): may trum dung $so dau (chu in to gap nhieu lan: $soTo), chu dan ghi $($chu -join ',') $(CcLoi $kCc)"
  $cd = $d1.dau_chu_dao; $ix = ($cd[0] / $k - 2000000) / 3000; $iy = ($cd[1] / $k + 1000000) / 3000
  Kiem ($cd.Count -eq 2 -and [Math]::Abs($ix - [Math]::Round($ix)) -lt 0.01 -and [Math]::Abs($iy) -gt 0.5 -and [Math]::Abs($iy) -lt 3.5 -and (CcTrongMay $may[0].p $cd[0] $cd[1])) "khoanh khu tinh ($ten): dau_chu_dao theo toa do ban ve, trung mot dau trong may ($($cd -join ','))"
  Kiem ($k2Cc.ok -and $mb.Count -gt 3 -and $mb2.Count -gt 3 -and $mb2.Count -le $mb.Count -and $k2Cc.dem.SPR_DAU_UP -eq 48 -and $k2Cc.dem.ONG_DN50 -eq $kCc.dem.ONG_DN50) "khoanh khu tinh ($ten) chay lai: thay hinh cu ($($mb.Count) / $($mb2.Count) doi tuong), khong vao khoi luong $(CcLoi $k2Cc)"
  $bop = @(CcDoc "${ten}_x1" | Where-Object { $_.n -match 'BOP|COP' } | ForEach-Object { $_.n } | Sort-Object -Unique); $bop2 = @(CcDoc "${ten}_x2" | Where-Object { $_.n -match 'BOP|COP' }).Count
  Kiem (@($bop | Where-Object { $_ -match '^DN100 BOP \+4\.94[0-9]$' }).Count -eq 1 -and $bop2 -eq 0) "cao do so do khong gian ($ten): BOP = cao tim ong so voi san tru nua duong kinh ngoai, tat thi khong ghi ($($bop -join ' / '); $bop2)"
  $ph = @($k2Cc.doc)[1]; Kiem ($ph.bom -eq 'phien' -and $ph.dau -eq 48 -and (CcKhoi (CcTrong (CcDoc "${ten}_x2") (2400000 * $k) (-200000 * $k) (2700000 * $k) (100000 * $k)) 'BOM') -gt 0 -and (CcKhoi (CcDoc "${ten}_x2") 'BOM') -eq (CcKhoi (CcTrong (CcDoc "${ten}_x2") (2400000 * $k) (-200000 * $k) (2700000 * $k) (100000 * $k)) 'BOM')) "so_do spr sau so_do_chua_chay ($ten): lay so lieu bom cua phien, chi con mot so do bom ($($ph | ConvertTo-Json -Compress -Depth 4))"
}
