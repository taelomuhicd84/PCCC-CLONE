# Thu block mau + layer mau cua boc khoi luong (PCCC_KL_BLOCK, PCCC_KL_LAYER) trong accoreconsole: doi ten, thay, tra ve, dem lai so khong doi.
#   /c/TKPCCC_THU/canh/Cong.exe acad -- powershell -NoProfile -ExecutionPolicy Bypass -File <...>/09_PCCC/07_BOC_KHOI_LUONG/04_KIEM_THU/thu_kl_mau.ps1
# -Dll: thu muc da co TKPCCC.Cad.dll (bo trong = dich ca plugin bang bien_dich_thu.ps1). Khong cham bundle, khong cham thu vien that. File nay chi dung chu ASCII.
param([string]$Dll = '')
$ErrorActionPreference = 'Stop'; [Console]::OutputEncoding = [Text.Encoding]::UTF8
$ACAD = if ($env:ACAD_DIR) { $env:ACAD_DIR } else { 'C:\Program Files\Autodesk\AutoCAD 2021' }
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$GOC = (Resolve-Path "$PSScriptRoot\..\..\..\..").Path; $CAD = "$GOC\07_CAD"
$T = Join-Path $(if ($env:TKPCCC_THU) { $env:TKPCCC_THU } else { 'C:\TKPCCC_THU' }) ('tkpccc_klmau_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory "$T\dll", "$T\rieng" | Out-Null
# accoreconsole sap thi dong bang "AutoCAD Error Report" tren man hinh nguoi dung.
Start-Process powershell -WindowStyle Hidden -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$GOC\07_CAD\04_KIEM_THU\canh_may.ps1`" -Cha $PID -ThuMuc `"$T`" -ChiDongBang"
$script:loi = 0
function Kiem([bool]$ok, [string]$ca, [string]$chi) { if ($ok) { "DAT   $ca" } else { "LOI   $ca ($chi)"; $script:loi++ } }

if ($Dll) { Copy-Item "$Dll\TKPCCC.Cad.dll" "$T\dll" }
else {
  $kq = & powershell -NoProfile -ExecutionPolicy Bypass -File "$CAD\19_TINH_TOAN_PCCC\04_KIEM_THU_TINH\bien_dich_thu.ps1" -Ra "$T\dll"
  if (-not ($kq -match '^OK ')) { $kq | Where-Object { $_ -notmatch 'warning CS' }; 'CO LOI BIEN DICH'; exit 1 }
}
& "$FW\csc.exe" /nologo /target:library /platform:x64 /codepage:65001 /out:"$T\dll\ThuKlMau.dll" "/r:$ACAD\acdbmgd.dll" "/r:$ACAD\accoremgd.dll" /r:System.Core.dll "/r:$FW\System.Web.Extensions.dll" "/r:$T\dll\TKPCCC.Cad.dll" "$PSScriptRoot\ThuKlMau.cs"
if ($LASTEXITCODE) { 'CO LOI BIEN DICH (ThuKlMau.cs)'; exit 1 }
Copy-Item "$GOC\03_DU_LIEU\vat_tu.json", "$GOC\03_DU_LIEU\khoi_luong.json", "$CAD\15_THU_VIEN_BLOCK\01_PCCC\PCCC_Blocks.dwg", "$CAD\15_THU_VIEN_BLOCK\01_PCCC\hinh_bc.json" "$T\dll" -Force
# nguon_vat_tu.txt tro ban chep: ThuMucBlockPccc = thu muc DLL, khong ghi thu vien cua repo
New-Item -ItemType Directory "$T\dll\goc" | Out-Null
"$T\dll\goc\vat_tu.json" | Set-Content -Encoding ascii "$T\dll\nguon_vat_tu.txt"
$env:TKPCCC_CAI_DAT = "$T\cai_dat.json"; '{}' | Set-Content -Encoding ascii $env:TKPCCC_CAI_DAT
$env:TKPCCC_MAU_RIENG = "$T\rieng"; $env:TKPCCC_TT_DIR = "$CAD\19_TINH_TOAN_PCCC"

function Chay([string]$ten, [string[]]$dong) {
  (@('INSUNITS', '4', 'NETLOAD', "`"$T\dll\TKPCCC.Cad.dll`"", 'NETLOAD', "`"$T\dll\ThuKlMau.dll`"", '_.SAVEAS', '2018', "`"$T\$ten.dwg`"") + $dong + @('_.QSAVE', '_.QUIT', '_Y')) -join "`r`n" | Set-Content -Encoding ascii "$T\$ten.scr"
  $p = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\$ten.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\$ten.out.txt"
  $null = $p.Handle
  if (-not $p.WaitForExit(240000)) { Stop-Process -Id $p.Id -Force; Write-Host "LOI   $ten qua 4 phut: $T\$ten.out.txt"; $script:loi++ }
  $o = (Get-Content -Raw -Encoding Unicode "$T\$ten.out.txt") -replace "`0", ''
  # accoreconsole nga dong dai o cot 80: noi lai cho de so
  return $o
}
function Thu([string]$viec) { return @('THU_KL', $viec) }
function Co([string]$ca, [string]$mau) { Kiem ($script:out -match $mau) $ca "khong thay: $mau" }
$F = "$T\dll\PCCC_Blocks.dwg"

# ===== Lan 1: block =====
# 3 dau khoi + 1 dau nhiet block mau; KH_CUA_TOI chu nhat 100x50 chen ti le 2 (thay 200) xoay 30 do, chua gan ma
$script:out = Chay 'block' (@('PCCC_LIB', 'Nap', 'PCCC_DAT', 'BC_KHOI', '1000,1000', '3000,1000', '5000,1000', '', 'PCCC_DAT', 'BC_NHIET', '1000,3000', '',
    'RECTANG', '20000,0', '20100,50', '-BLOCK', 'KH_CUA_TOI', '20050,25', 'L', '', '-INSERT', 'KH_CUA_TOI', '7000,1000', '2', '2', '30') +
  (Thu "bam~truoc~$F") + (Thu 'dem~A') + (Thu 'block~A') +
  @('PCCC_KL_BLOCK', 'Thay', 'BC_KHOI', 'L', '') + (Thu 'dem~B') + (Thu 'ds') +
  @('PCCC_KL_BLOCK', 'Thaybanve', 'BC_KHOI') + (Thu 'dem~C') + (Thu 'block~C') +
  @('PCCC_KL_BLOCK', 'Doiten', 'BC_KHOI', 'DAU KHOI MOI') + (Thu 'dem~D') + (Thu 'block~D') +
  # ban ve cu con ten cu: ve lai mot KH_CUA_TOI khong co MA_VT
  @('RECTANG', '20000,0', '20100,50', '-BLOCK', 'KH_CUA_TOI', '20050,25', 'L', '', '-INSERT', 'KH_CUA_TOI', '9000,1000', '1', '1', '0') + (Thu 'dem~E') +
  # tu choi: ten trung ma, block dang thay ma khac
  @('PCCC_KL_BLOCK', 'Doiten', 'BC_KHOI', 'BC_NHIET', 'PCCC_KL_BLOCK', 'Doiten', 'BC_NHIET', 'DAU KHOI MOI') +
  @('PCCC_KL_BLOCK', 'Trave', 'BC_KHOI') + (Thu 'dem~F') + @('PCCC_KL_BLOCK', 'Thaybanve', 'BC_KHOI') + (Thu 'dem~G') + (Thu 'block~G') +
  @('PCCC_KL_BLOCK', 'Doiten', 'BC_NHIET', 'NHIET MOI') + (Thu 'dem~H') + (Thu 'block~H') +
  # block dong: VAN CUA TOI (chep HK_VAN, 2 trang thai) thay mau VAN_OBD
  @('PCCC_DAT', 'VAN_OBD', '1000,9000', '') + (Thu "dong~$CAD\15_THU_VIEN_BLOCK\02_ONG_GIO\ONG_GIO.dwg~HK_VAN~VAN CUA TOI") + (Thu 'dem~I') +
  @('PCCC_KL_BLOCK', 'Thay', 'VAN_OBD', 'L', '') + (Thu 'dem~K') + @('PCCC_KL_BLOCK', 'Thaybanve', 'VAN_OBD') + (Thu 'dem~L') + (Thu 'block~L') +
  @('PCCC_KL_BLOCK', 'Trave', 'VAN_OBD', 'PCCC_KL_BLOCK', 'Thaybanve', 'VAN_OBD') + (Thu 'dem~M') + (Thu 'block~M') +
  @('PCCC_KL_BLOCK', 'Doiten', 'VAN_OBD', 'VAN OBD MOI') + (Thu 'ds') +
  # PCCC_DAT chen block cua nguoi dung, to bang block mau
  @('-INSERT', 'KH_CUA_TOI', '30000,1000', '2', '2', '30', 'PCCC_KL_BLOCK', 'Thay', 'BC_KHOI', 'L', '', 'PCCC_DAT', 'BC_KHOI', '32000,1000', '') + (Thu 'block~N') + (Thu "bam~sau~$F"))
Co 'A mau goc: 3 khoi, 1 nhiet, block la chua dem' 'A dem BC_KHOI=3 BC_NHIET=1[\r\n]'
Co 'B lay block thay mau: ban chen co san dem luon, 3 + 1' 'B dem BC_KHOI=4 BC_NHIET=1[\r\n]'
Co 'B anh xem truoc cua block thay' 'ds n=\d+ cua_toi=BC_KHOI:KH_CUA_TOI:True mau_du_anh=True'
Co 'C thay tren ban ve 3 cai' 'PCCC_KL_BLOCK n=3 BC_KHOI -> "KH_CUA_TOI"'
Co 'C dem khong doi' 'C dem BC_KHOI=4 BC_NHIET=1[\r\n]'
# co cua mau dang thay (khung net) phai giu nguyen sau khi thay: doc o buoc A
$coA = if ($script:out -match 'A block \[BC_KHOI\] p=3000,1000 goc=0 lop=(\S+) co=([\d.]+) ma=BC_KHOI') { $Matches[2] } else { 'khong doc duoc' }
Co "C giu diem, goc, layer, co dang thay ($coA)" ('C block \[KH_CUA_TOI\] p=3000,1000 goc=0 lop=PCCC_BC co=' + [regex]::Escape($coA) + ' ma=BC_KHOI tt=\d dong=False')
Co 'C ban chen cua nguoi dung khong bi dong toi' 'C block \[KH_CUA_TOI\] p=7000,1000 goc=30 lop=0 co=[\d.]+ ma= tt=0'
Co 'D doi ten: dem khong doi' 'D dem BC_KHOI=4 BC_NHIET=1[\r\n]'
Kiem (([regex]::Matches($script:out, 'D block \[DAU KHOI MOI\]')).Count -eq 4) 'D bon ban chen mang ten moi' ''
Co 'E ban ve cu con ten cu van dem (4 + 1)' 'E dem BC_KHOI=5 BC_NHIET=1[\r\n]'
Kiem (([regex]::Matches($script:out, '\[TKPCCC\] L.i: ')).Count -eq 2) 'E tu choi ten trung ma, ten dang thay ma khac (dung 2 loi)' ([regex]::Matches($script:out, '\[TKPCCC\] L.i: [^\r\n]*') -join ' | ')
Co 'F tra ve mau: dem khong doi' 'F dem BC_KHOI=5 BC_NHIET=1[\r\n]'
Co 'G doi het ve mau goc: 5 cai' 'PCCC_KL_BLOCK n=5 BC_KHOI -> "BC_KHOI"'
Co 'G dem khong doi' 'G dem BC_KHOI=5 BC_NHIET=1[\r\n]'
Co 'G hinh ve dung co cu' ('G block \[BC_KHOI\] p=3000,1000 goc=0 lop=PCCC_BC co=' + [regex]::Escape($coA) + ' ma=BC_KHOI')
Co 'H doi ten mau goc' 'H block \[NHIET MOI\] p=1000,3000 '
Co 'H dem khong doi' 'H dem BC_KHOI=5 BC_NHIET=1[\r\n]'
Co 'I block dong chua gan' 'I dem BC_KHOI=5 BC_NHIET=1 VAN_OBD=1[\r\n]'
Co 'K block dong thay mau: 1 + 2 trang thai' 'K dem BC_KHOI=5 BC_NHIET=1 VAN_OBD=3[\r\n]'
Co 'L ban chen mau thanh block dong' 'L block \[VAN CUA TOI\] p=1000,9000 goc=0 lop=PCCC_KHOI co=[\d.]+ ma=VAN_OBD tt=\d dong=True'
Co 'L dem khong doi' 'L dem BC_KHOI=5 BC_NHIET=1 VAN_OBD=3[\r\n]'
Kiem (([regex]::Matches($script:out, 'M block \[VAN_OBD\][^\r\n]* dong=False')).Count -eq 3) 'M block dong doi ve mau goc ca 3' ''
Co 'M dem khong doi' 'M dem BC_KHOI=5 BC_NHIET=1 VAN_OBD=3[\r\n]'
Co 'N PCCC_DAT chen block cua nguoi dung, co bang block mau' ('N block \[KH_CUA_TOI\] p=32000,1000 goc=0 lop=PCCC_BC co=' + [regex]::Escape($coA) + ' ma=BC_KHOI')
$b1 = if ($script:out -match 'truoc bam (\S+)') { $Matches[1] }; $b2 = if ($script:out -match 'sau bam (\S+)') { $Matches[1] }
Kiem ($b1 -and $b1 -eq $b2) 'PCCC_Blocks.dwg khong bi ghi' "$b1 / $b2"
Kiem (-not ($script:out -match '\[THU\] LOI|FATAL')) 'block: khong ngoai le' "$T\block.out.txt"

# ===== Lan 2: ban ve moi, chua co block cua nguoi dung: tu nap tu PCCC_CUA_TOI.dwg =====
$script:out = Chay 'moi' (@('PCCC_LIB', 'Nap', 'PCCC_DAT', 'BC_NHIET', '1000,3000', '5000,3000', '', 'PCCC_KL_BLOCK', 'Thaybanve', 'BC_NHIET') + (Thu 'dem~A') + (Thu 'block~A') +
  # Gan: block la KH2 = BC_CHUONG; Nhanhet: block ten "DAU_BAO_KHOI" may doan chac
  @('RECTANG', '20000,0', '20300,300', '-BLOCK', 'KH2', '20150,150', 'L', '', '-INSERT', 'KH2', '7000,1000', '1', '1', '0', 'PCCC_KL_BLOCK', 'Gan', 'L', '', 'BC_CHUONG') + (Thu 'dem~B') +
  @('RECTANG', '20000,0', '20300,300', '-BLOCK', 'DAU_BAO_KHOI', '20150,150', 'L', '', '-INSERT', 'DAU_BAO_KHOI', '9000,1000', '1', '1', '0', 'PCCC_KL_BLOCK', 'Nhanhet') + (Thu 'dem~C'))
Co 'ban ve moi: nap block tu thu vien rieng' 'A block \[NHIET MOI\] p=5000,3000 '
Co 'ban ve moi: dem 2' 'A dem BC_NHIET=2[\r\n]'
Co 'gan block la' 'B dem BC_CHUONG=1 BC_NHIET=2[\r\n]'
Co 'nhan het block may doan chac' 'C dem BC_CHUONG=1 BC_KHOI=1 BC_NHIET=2[\r\n]'

# ===== Lan 3: layer =====
# ong 10 m, day 5 m tren layer goc
$script:out = Chay 'lop' ((Thu 'caidat') + @('-LAYER', 'M', 'PCCC_ONG_DN25', '', 'PLINE', '0,0', '10000,0', '', '-LAYER', 'M', 'PCCC_DAY_BC_10', '', 'PLINE', '0,5000', '5000,5000', '', '-LAYER', 'M', 'PCCC_VUNG', '') +
  (Thu 'dem~A') + @('PCCC_KL_LAYER', 'Boten', '$.') + (Thu 'dem~B') + (Thu 'lop~B') +
  @('PCCC_KL_LAYER', 'Doiten', 'ONG_DN25', 'ONG NHANH') + (Thu 'dem~C') +
  @('-LAYER', 'M', '$.2.9DN25', '', 'PLINE', '0,7000', '3000,7000', '') + (Thu 'dem~D') + # ban ve cu con ten cu: 10 + 3
  @('PCCC_KL_LAYER', 'Doiten', 'ONG_DN25', '$.2.9DN25') + (Thu 'dem~E') +
  @('PCCC_KL_LAYER', 'Doiten', 'ONG_DN25', 'PCCC_VUNG', 'PCCC_KL_LAYER', 'Doiten', 'ONG_DN25', '$.1.FA-SMOKE') + # hai loi: layer phu, ten cua ma khac
  @('PCCC_KL_LAYER', 'Tao') + (Thu 'lop~F') + @('PCCC_KL_LAYER', 'Trave', '') + (Thu 'dem~G') + (Thu 'lop~G') +
  # gan layer la cho ma: 4 m
  @('-LAYER', 'M', 'TUYEN_LA', '', 'PLINE', '0,9000', '4000,9000', '') + (Thu 'dem~H') + @('PCCC_KL_LAYER', 'Gan', 'L', '', 'DAY_BC_10') + (Thu 'dem~I') +
  # layer la ten co DN: may doan chac, 6 m
  @('-LAYER', 'M', 'ONG-DN65', '', 'PLINE', '0,11000', '6000,11000', '') + (Thu 'dem~K') + @('PCCC_KL_LAYER', 'Nhanhet') + (Thu 'dem~L') +
  # PCCC_ONG ve len layer da doi ten, mau theo layer mau: 5 m DN32
  @('PCCC_KL_LAYER', 'Doiten', 'ONG_DN32', 'ONG 32 CUA TOI', 'PCCC_ONG', 'ONG_DN32', '0,20000', '5000,20000', '') + (Thu 'dem~M') + (Thu 'lop~M'))
Kiem (([regex]::Matches($script:out, '\[THU\] DUNG ')).Count -eq 16 -and $script:out -notmatch '\[THU\] SAI') 'bang layer: TenLop, MaLop, bang cu 5 cot, ghi hai lan cung gio, hai noi cung luu, duong dan, doi ten day (16 phep)' ([regex]::Matches($script:out, '\[THU\] SAI[^\r\n]*') -join ' | ')
Co 'A ten goc: 10 m ong, 5 m day' 'A dem DAY_BC_10=5 ONG_DN25=10[\r\n]'
Co 'B doi ca bo ten: dem khong doi' 'B dem DAY_BC_10=5 ONG_DN25=10[\r\n]'
Co 'B layer trong ban ve theo bo moi, mau 150' 'B lop \[\$\.2\.9DN25\] mau=150 net=Continuous'
Co 'B kieu net HIDDEN nap tu acadiso.lin' 'B lop \[\$\.1\.FA-SMOKE\] mau=1 net=HIDDEN'
Co 'C doi ten mot layer: dem khong doi' 'C dem DAY_BC_10=5 ONG_DN25=10[\r\n]'
Co 'D ban ve cu con ten cu van dem (10 + 3)' 'D dem DAY_BC_10=5 ONG_DN25=13[\r\n]'
Co 'E doi sang ten da co trong ban ve: gop' 'doi_ten=0 gop=1'
Co 'E gop xong dem khong doi' 'E dem DAY_BC_10=5 ONG_DN25=13[\r\n]'
Kiem (([regex]::Matches($script:out, '\[TKPCCC\] L.i: ')).Count -eq 2) 'tu choi layer phu va ten cua ma khac (dung 2 loi)' ([regex]::Matches($script:out, '\[TKPCCC\] L.i: [^\r\n]*') -join ' | ')
Co 'F tao bo layer mau' 'PCCC_KL_LAYER tao=\d+ co_san=2'
Co 'F noi ra kieu net khong co' 'PCCC_KL_LAYER tao=[^\r\n]*acadiso\.lin'
Co 'G tra ve ten goc: dem khong doi' 'G dem DAY_BC_10=5 ONG_DN25=13[\r\n]'
Co 'G layer ve ten goc' 'G lop \[PCCC_ONG_DN25\] mau=3 '
Co 'H layer la chua gan' 'H dem DAY_BC_10=5 ONG_DN25=13[\r\n]'
Co 'I gan layer la: 5 + 4' 'I dem DAY_BC_10=9 ONG_DN25=13[\r\n]'
Co 'K layer may doan: chua nhan thi lenh cu chua dem' 'K dem DAY_BC_10=9 ONG_DN25=13[\r\n]'
Co 'L nhan het layer may doan chac: them 6 m DN65' 'L dem DAY_BC_10=9 ONG_DN25=13 ONG_DN65=6[\r\n]'
Co 'M PCCC_ONG ve len layer da doi ten, dem dung 5 m' 'M dem DAY_BC_10=9 ONG_DN25=13 ONG_DN32=5 ONG_DN65=6[\r\n]'
Co 'M layer moi lay mau cua layer mau' 'M lop \[ONG 32 CUA TOI\] mau=3 '
Kiem (-not ($script:out -match '\[THU\] LOI|FATAL')) 'layer: khong ngoai le' "$T\lop.out.txt"

# ===== Lan 4: block A$C... co goc nam xa hinh =====
# Hinh 100x50, tam (20050,25); goc block (15000,0) => tam hinh cach goc 5050,25. Chen ti le 2 tai (7000,1000) => tam hinh o 7000 + 2x5050 = 17100, 1000 + 2x25 = 1050.
$script:out = Chay 'goc' (@('PCCC_LIB', 'Nap', 'PCCC_KL_BLOCK', 'Trave', 'BC_KHOI', 'PCCC_KL_BLOCK', 'Trave', 'BC_NHIET', 'PCCC_DAT', 'BC_KHOI', '1000,1000', '',
    'RECTANG', '20000,0', '20100,50', '-BLOCK', 'A$C0LECH', '15000,0', 'L', '', '-INSERT', 'A$C0LECH', '7000,1000', '2', '2', '0') +
  # mac dinh Co vi goc nam ngoai hinh
  @('PCCC_KL_BLOCK', 'Thay', 'BC_KHOI', 'L', '', '') + (Thu 'dem~A') + (Thu 'block~A') + @('PCCC_DAT', 'BC_KHOI', '3000,1000', '') + (Thu 'block~B') +
  @('PCCC_KL_BLOCK', 'Thaybanve', 'BC_KHOI') + (Thu 'dem~C') + (Thu 'block~C') +
  # goc o giua canh trai, con trong khung: mac dinh Khong, giu ten
  @('RECTANG', '20000,0', '20100,50', '-BLOCK', 'TREO_TUONG', '20000,25', 'L', '', '-INSERT', 'TREO_TUONG', '7000,5000', '1', '1', '0', 'PCCC_KL_BLOCK', 'Thay', 'BC_NHIET', 'L', '', '', 'PCCC_DAT', 'BC_NHIET', '9000,5000', '') + (Thu 'block~D') +
  # ngoai hinh ma tra loi Khong: lay nguyen; doi het tren ban ve thi hinh van khong nhay cho
  @('PCCC_DAT', 'BC_CHUONG', '1000,9000', '', 'RECTANG', '20000,0', '20100,50', '-BLOCK', 'A$C0XA', '15000,0', 'L', '', '-INSERT', 'A$C0XA', '7000,9000', '1', '1', '0', 'PCCC_KL_BLOCK', 'Thay', 'BC_CHUONG', 'L', '', 'Khong', 'PCCC_KL_BLOCK', 'Thaybanve', 'BC_CHUONG') + (Thu 'block~E'))
Co 'goc A: ban goc cua nguoi dung giu nguyen' 'A block \[A\$C0LECH\] p=7000,1000 [^\r\n]* tam=17100,1050 '
Co 'goc A: ban goc van dem la dau khoi (1 mau + 1 goc)' 'A dem BC_KHOI=2[\r\n]'
Co 'goc B: ky hieu ve ra nam dung diem dat' 'B block \[A\$C0LECH_GIUA\] p=3000,1000 [^\r\n]* ma=BC_KHOI [^\r\n]* tam=3000,1000 '
Co 'goc C: mau cu doi sang block moi tai cho' 'C block \[A\$C0LECH_GIUA\] p=1000,1000 [^\r\n]* tam=1000,1000 '
Co 'goc C: ban goc doi sang block moi, hinh khong nhay cho' 'C block \[A\$C0LECH_GIUA\] p=17100,1050 [^\r\n]* tam=17100,1050 '
Co 'goc C: dem du 3' 'C dem BC_KHOI=3[\r\n]'
Co 'goc D: goc o canh hinh thi giu nguyen block' 'D block \[TREO_TUONG\] p=9000,5000 '
# ky hieu BC_CHUONG ve lai 02/01: tam hinh cao hon diem chen 12,5 mm, khoi thay phai nam dung tam hinh cu
Co 'goc E: tra loi Khong thi giu ten, doi tren ban ve hinh van dung cho' 'E block \[A\$C0XA\] p=[^\r\n]* tam=1000,9012\.5 '
Kiem (-not ($script:out -match '\[THU\] LOI|FATAL|\[TKPCCC\] L.i: ')) 'goc: khong loi' "$T\goc.out.txt"

# ===== Lan 5: hai block cua nguoi dung cung chua block con ten CON, hinh khac nhau (100x100 va 100x20) =====
function Cha([string]$cha, [string]$goc2, [string]$ma) { @('PCCC_LIB', 'Nap', 'RECTANG', '20000,0', $goc2, '-BLOCK', 'CON', '20000,0', 'L', '', '-INSERT', 'CON', '20000,0', '1', '1', '0', '-BLOCK', $cha, '20050,10', 'L', '', '-INSERT', $cha, '7000,1000', '1', '1', '0', 'PCCC_KL_BLOCK', 'Thay', $ma, 'L', '') }
$script:out = Chay 'con1' ((Cha 'CHA1' '20100,100' 'BC_KHOI') + @('Khong') + (Thu 'dem~A'))
$script:out += Chay 'con2' ((Cha 'CHA2' '20100,20' 'BC_NHIET') + (Thu 'dem~A'))
# ban ve thu ba co san block CON khac nua (10x100): khong duoc lan vao ky hieu
$script:out += Chay 'con3' (@('PCCC_LIB', 'Nap', 'RECTANG', '20000,0', '20010,100', '-BLOCK', 'CON', '20000,0', 'L', '', 'PCCC_DAT', 'BC_KHOI', '1000,1000', '', 'PCCC_DAT', 'BC_NHIET', '3000,1000', '') + (Thu 'block~K'))
Co 'block con trung ten: CHA1 van la 100x100' 'K block \[CHA1\] p=1000,1000 [^\r\n]* cao/rong=1[\r\n]'
Co 'block con trung ten: CHA2 van la 100x20' 'K block \[CHA2\] p=3000,1000 [^\r\n]* cao/rong=0\.2[\r\n]'
Kiem (-not ($script:out -match '\[THU\] LOI|FATAL|\[TKPCCC\] L.i: ')) 'block con: khong loi' "$T\con1.out.txt"

# ===== Lan 6: goi gui web. Khu TANG 1 mot tang, TANG 2-3 hai tang giong nhau =====
# Dau khoi 3 + 2 x 2 = 7, go de 9. Day 10 m moi khu, cham 2 dau khoi: chua dau 2 x 0,15 = 0,3 => TANG 1 10,3; TANG 2-3 10,3 x 2 = 20,6; tong 30,9. Dau nhiet 1 o TANG 1, go de 5.
$script:out = Chay 'web' (@('PCCC_LIB', 'Nap', 'PCCC_DAT', 'BC_KHOI', '10000,15000', '20000,15000', '30000,15000', '10000,65000', '20000,65000', '', 'PCCC_DAT', 'BC_NHIET', '30000,5000', '',
    '-LAYER', 'M', 'PCCC_DAY_BC_10', '', 'PLINE', '10000,15000', '20000,15000', '', 'PLINE', '10000,65000', '20000,65000', '', '-LAYER', 'S', '0', '',
    'RECTANG', '0,0', '40000,30000', 'RECTANG', '0,50000', '40000,80000', '-TEXT', '1000,28500', '1000', '0', 'TANG 1', '-TEXT', '1000,78500', '1000', '0', 'TANG 2-3', 'ZOOM', 'E',
    'PCCC_KHOILUONG', 'Khu', 'C', '-100,-100', '100,100', 'C', '-100,49900', '100,50100', '', '1; 0; 3,2', '2; 3,6; 3,2') + (Thu 'web'))
Co 'web: gui duoc' 'web loi=\[\]'
Co 'web: so go de' 'web tong BC_KHOI=9[\r\n]'
Co 'web: go de hai khu thi vao cot chung' 'web khu \[cong trinh\] BC_KHOI=9[\r\n]'
Co 'web: go de dong chi co mot khu thi giu khu' 'web khu \[tang 1\] BC_NHIET=5[\r\n]'
Co 'web: day co phan cong them' 'web tong DAY_BC_10=30\.9[\r\n]'
Co 'web: day theo khu co phan cong them (TANG 1)' 'web khu \[tang 1\] DAY_BC_10=10\.3[\r\n]'
Co 'web: day theo khu co phan cong them (TANG 2-3)' 'web khu \[tang 2-3\] DAY_BC_10=20\.6[\r\n]'
Co 'web: dong khong co ma bi bo, tong khu bang tong ma' 'web co_dong_go_tay=False lech_khu=\[\]'
Co 'web: noi ten dong bi bo' 'web nhac=\[khong gui 1 dong [^\]]*: gia treo\.\]'
Co 'web: moi ma dung bang cot Dung' 'web lech_bang=\[\] so_ma='
Co 'lenh in bo hao hut dang dung' 'Hao h.t: Theo b.ng c.a b.n \('
Kiem (-not ($script:out -match '\[THU\] LOI|FATAL|\[TKPCCC\] L.i: ')) 'web: khong loi' "$T\web.out.txt"

# ===== Lan 7: gan, doi ten tu cua so. So mong doi nam trong ThuKlMau.cs (CaLop, CaBlock, CaHinh1..3) =====
function Ca([string]$ten, [string]$rieng, [int]$so, [string[]]$dong) {
  New-Item -ItemType Directory -Force "$T\$rieng" | Out-Null
  $env:TKPCCC_MAU_RIENG = "$T\$rieng"; $env:TKPCCC_CAI_DAT = "$T\$rieng\cai_dat.json"; if (-not (Test-Path $env:TKPCCC_CAI_DAT)) { '{}' | Set-Content -Encoding ascii $env:TKPCCC_CAI_DAT }
  $script:out = Chay $ten $dong
  foreach ($m in [regex]::Matches($script:out, '\[THU\] ca SAI ([^\r\n]*)')) { Kiem $false $m.Groups[1].Value "$T\$ten.out.txt" }
  $n = [regex]::Matches($script:out, '\[THU\] ca DUNG ').Count
  Kiem ($n -eq $so) "${ten}: $so phep dung" "$n / $so, $T\$ten.out.txt"
  Kiem (-not ($script:out -match '\[THU\] LOI|FATAL|\[TKPCCC\] L.i: ')) "${ten}: khong ngoai le" "$T\$ten.out.txt"
}
Ca 'ganlop' 'r_lop' 13 ((Thu 'ca~Lop') + @('PCCC_KL_LAYER', 'Nhanhet'))
Co 'Nhan het bo qua ma khong co trong danh muc' 'PCCC_KL_LAYER nhan=0'
Ca 'ganblock' 'r_block' 19 ((Thu 'ca~Block') + @('ZOOM', 'E', 'PCCC_KL_BLOCK', 'Gan', 'L', '', 'BC_LUA') + (Thu 'ca~Gan'))
Ca 'hinh1' 'r_hinh' 1 (Thu 'ca~Hinh1')
Ca 'hinh2' 'r_hinh' 5 (Thu 'ca~Hinh2')
Co 'G-T8 co cau nhac khac hinh' 'Ch. .: Block "KH1"'
Ca 'hinh3' 'r_hinh' 1 (Thu 'ca~Hinh3')
Ca 'hinh4' 'r_hinh' 3 (Thu 'ca~Hinh4')
"Log: $T"
if ($script:loi) { "CO $($script:loi) LOI"; exit 1 }
'TAT CA DAT'
