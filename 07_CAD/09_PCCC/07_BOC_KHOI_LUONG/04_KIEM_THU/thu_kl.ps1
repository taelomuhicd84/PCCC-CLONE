# Thu BOC KHOI LUONG tren ban ve that trong accoreconsole: phien 1 ve ban thu, phien 2 mo lai (INSUNITS = inch nhung ve mm) roi boc. File nay chi dung chu ASCII.
# Chay (Git Bash, timeout 600000):
#   /c/TKPCCC_THU/canh/Cong.exe acad han=400 -- powershell -NoProfile -ExecutionPolicy Bypass -File <...>/09_PCCC/07_BOC_KHOI_LUONG/04_KIEM_THU/thu_kl.ps1
# -Goc: goc repo (trong = suy tu cho dat file); -Dll: thu muc da co TKPCCC.Cad.dll (chay_thu.ps1 goi -Dll $T de khoi dich lai).
# Moi so mong doi deu TINH TAY tu toa do ve o muc 3 (phep tinh ghi ngay canh), khong chep so may ra.
param([string]$Goc = '', [string]$Dll = '')
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [Text.Encoding]::UTF8
$ACAD = if ($env:ACAD_DIR) { $env:ACAD_DIR } else { 'C:\Program Files\Autodesk\AutoCAD 2021' }
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
if (-not $Goc) { $Goc = (Resolve-Path "$PSScriptRoot\..\..\..\..").Path }
$CAD = "$Goc\07_CAD"
$T = Join-Path $(if ($env:TKPCCC_THU) { $env:TKPCCC_THU } else { 'C:\TKPCCC_THU' }) ('tkpccc_kl_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory "$T\goc", "$T\rieng" | Out-Null
# accoreconsole sap thi dong bang "AutoCAD Error Report" tren man hinh nguoi dung.
Start-Process powershell -WindowStyle Hidden -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$Goc\07_CAD\04_KIEM_THU\canh_may.ps1`" -Cha $PID -ThuMuc `"$T`" -ChiDongBang"
$loi = 0
function Kiem($dk, $ten) { if ($dk) { "DAT   $ten" } else { "LOI   $ten"; $script:loi++ } }

# ---- 1. dich (hoac chep DLL co san) + DLL phu cua bo thu ----
if ($Dll) { Copy-Item "$Dll\TKPCCC.Cad.dll" $T }
else {
  $cs = @(Get-ChildItem "$CAD\??_*\cad\*.cs", "$CAD\??_*\??_*\cad\*.cs" | Where-Object { $_.FullName -notlike '*\20_Tinh_PCCC\*' } | ForEach-Object FullName)
  & "$FW\csc.exe" /nologo /target:library /platform:x64 /codepage:65001 /out:"$T\TKPCCC.Cad.dll" `
    /r:"$ACAD\acdbmgd.dll" /r:"$ACAD\accoremgd.dll" /r:"$FW\System.Web.Extensions.dll" /r:System.Core.dll /r:System.IO.Compression.dll /r:System.Management.dll `
    /r:System.Windows.Forms.dll /r:System.Drawing.dll $cs "$CAD\05_NEN_TANG\chung\HangDoi.cs"
  if ($LASTEXITCODE) { 'CO LOI BIEN DICH'; exit 1 }
}
& "$FW\csc.exe" /nologo /target:library /platform:x64 /codepage:65001 /out:"$T\ThuKl.dll" /r:"$ACAD\acdbmgd.dll" /r:"$ACAD\accoremgd.dll" /r:System.Core.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:"$T\TKPCCC.Cad.dll" "$PSScriptRoot\ThuKl.cs"
if ($LASTEXITCODE) { 'CO LOI BIEN DICH ThuKl.cs'; exit 1 }

# ---- 2. du lieu canh DLL, tach khoi may nguoi dung: thu vien, bang gan, cai dat deu nam trong $T ----
Copy-Item "$Goc\03_DU_LIEU\vat_tu.json", "$Goc\03_DU_LIEU\khoi_luong.json", "$Goc\03_DU_LIEU\khoang_cach_rai.json", "$Goc\03_DU_LIEU\ong_nhanh_dn.json", "$CAD\03_DU_LIEU_VE\ky_hieu\ky_hieu.json", "$CAD\15_THU_VIEN_BLOCK\01_PCCC\hinh_bc.json" $T
Copy-Item "$Goc\03_DU_LIEU\vat_tu.json" "$T\goc"
"$T\goc\vat_tu.json" | Set-Content -Encoding ascii "$T\nguon_vat_tu.txt"
'{}' | Set-Content -Encoding ascii "$T\cai_dat.json"
# duct1110 that cua nguoi dung co Distance1, Distance2; o day muon hinh dong HK_ONG doi ten thanh duct1110 nen khai lai ten tham so (thu luon phan khai block rieng)
'{"block_gio":[{"ten":"duct1110","ma":"ONG_GIO_HK","kieu":"ONG","dai":"Dai","rong":"Rong","cao":"chu"}]}' | Set-Content -Encoding ascii "$T\rieng\mau_cua_toi.json"
$env:TKPCCC_CAI_DAT = "$T\cai_dat.json"; $env:TKPCCC_MAU_SD = "$T\mau_goc"; $env:TKPCCC_CAD_HANG_DOI = "$T\hd"; $env:TKPCCC_MAU_RIENG = "$T\rieng"
$env:TKPCCC_TT_DIR = "$CAD\19_TINH_TOAN_PCCC"; $env:TKPCCC_URL = 'http://127.0.0.1:9'

# ---- 3. ban ve thu (mm) ----
# Khu A "TANG 1" = [0,0]-[40000,30000]; khu B "TANG 2-4" = [0,50000]-[40000,80000] (ba tang giong nhau); ngoai khu: bang ky hieu + net mau o x = 90000.
$ve = @'
{"ops":[
{"op":"net","l":"0","p":[[0,0],[40000,0],[40000,30000],[0,30000]],"kin":true},
{"op":"net","l":"0","p":[[0,50000],[40000,50000],[40000,80000],[0,80000]],"kin":true},
{"op":"chu","p":[1000,28500],"t":"TANG 1","cao":1000},
{"op":"chu","p":[1000,78500],"t":"TANG 2-4","cao":1000},
{"op":"dat","ma":"BC_TT","p":[[2000,15000]]},
{"op":"dat","ma":"BC_KHOI","p":[[10000,15000],[16000,15000],[10000,15000],[8000,65000],[13000,65000],[18000,65000],[23000,65000]]},
{"op":"dat","ma":"BC_NUTAN","p":[[22000,3000]]},
{"op":"dat","ma":"BC_NHIET","p":[[15000,25000]]},
{"op":"dat","ma":"BC_CHUONG","p":[[10000,9000]]},
{"op":"net","l":"$.1.FA-FR-SMOKE","p":[[5000,15000],[22000,15000],[22000,3000]]},
{"op":"net","l":"$.1.FA-FR-SMOKE","p":[[5000,65000],[25000,65000]]},
{"op":"net","l":"$.1.FA-SMOKE","p":[[5000,25000],[15000,25000]]},
{"op":"net","l":"$.1.FA-FR-BELL","p":[[2000,15000],[2000,9000],[10000,9000]]},
{"op":"net","l":"$.1.FA-BELL","p":[[12000,9000],[18000,9000]]},
{"op":"net","l":"$.2.3DN100","p":[[25000,20000],[35000,20000]]},
{"op":"net","l":"$.2.6DN50","p":[[30000,20000],[30000,26000]]},
{"op":"net","l":"$.2.6DN50","p":[[30000,60000],[34000,60000]]},
{"op":"net","l":"$.2.2DN125","p":[[5000,20000],[9000,20000],[9000,23000],[5000,23000]],"kin":true},
{"op":"net","l":"PCCC_ONG_DN25","p":[[30000,26000],[33000,26000]]},
{"op":"net","l":"PCCC_ONG_DN32","p":[[25000,5000],[32000,5000]]},
{"op":"dat","ma":"SPR_DAU_UP","p":[[31500,26000],[33000,26000]]},
{"op":"dat","ma":"SPR_VAN_OSY_DN100","p":[[27000,20000]]},
{"op":"dat","ma":"HVT_TU","p":[[35000,20000]]},
{"op":"dat","ma":"BINH_BOT","p":[[36000,5000],[38000,5000]]},
{"op":"dat","ma":"DEN_EXIT","p":[[18000,28000],[20000,28000]]},
{"op":"dat","ma":"DEN_SUCO","p":[[24000,28000]]},
{"op":"dat","ma":"QUAT_TANG_AP","p":[[38000,15000]]},
{"op":"chu","p":[90000,17000],"t":"BANG KY HIEU","cao":400},
{"op":"dat","ma":"BC_KHOI","p":[[90000,15000]]},{"op":"chu","p":[91500,14900],"t":"DAU BAO KHOI","cao":250},
{"op":"dat","ma":"BC_NHIET","p":[[90000,13500]]},{"op":"chu","p":[91500,13400],"t":"DAU BAO NHIET","cao":250},
{"op":"dat","ma":"BC_NUTAN","p":[[90000,12000]]},{"op":"chu","p":[91500,11900],"t":"NUT AN BAO CHAY","cao":250},
{"op":"dat","ma":"BC_CHUONG","p":[[90000,10500]]},{"op":"chu","p":[91500,10400],"t":"CHUONG BAO CHAY","cao":250},
{"op":"net","l":"$.1.FA-SMOKE","p":[[90000,3000],[95000,3000]]},
{"op":"net","l":"$.1.FA-FR-SMOKE","p":[[90000,2500],[95000,2500]]},
{"op":"net","l":"$.1.FA-BELL","p":[[90000,2000],[95000,2000]]},
{"op":"net","l":"$.1.FA-FR-BELL","p":[[90000,1500],[95000,1500]]},
{"op":"net","l":"$.2.6DN50","p":[[90000,1000],[95000,1000]]},
{"op":"net","l":"$.2.3DN100","p":[[90000,500],[95000,500]]},
{"op":"net","l":"CHUA CHAY","p":[[60000,60000],[68000,60000]]},
{"op":"net","l":"F-CABLE","p":[[60000,62000],[65000,62000]]},
{"op":"net","l":"TRUC","p":[[700000,-200000],[700000,700000],[-200000,700000]]},
{"op":"net","l":"CAP DIEN","p":[[60000,64000],[64000,64000]]},
{"op":"dat","ma":"BC_NUTAN","p":[[500000,500000]]}
]}
'@
# Dau phun nguoi dung ve bang block ten la, vong tron roi: nam ong DN65 dai 27 m (x 60000-87000), ngoai hai khu, y = 22000, 26000, 30000, 34000, 38000; ong y = 26000 ve hai lan (lan hai nguoc chieu).
# Cach nhau 3 m tu x = 61500: 5 DAU_LA tren y 22000 + 5 tren 26000; 8 vong tron R100 tren 30000; 8 SO_TT (tron co so) va 8 MUI_TEN tren 34000; 8 vong tron R120 co so o giua tren 38000.
$ong65 = @(22000, 26000, 30000, 34000, 38000 | ForEach-Object { "{`"op`":`"net`",`"l`":`"`$.2.5DN65`",`"p`":[[60000,$_],[87000,$_]]}" }) + '{"op":"net","l":"$.2.5DN65","p":[[87000,26000],[60000,26000]]}'
$them = $ong65 + '{"op":"chu","p":[60000,42000],"t":"DAU PHUN SPRINKLER HUONG LEN K=5.6","cao":300}'
foreach ($i in 0..7) { $x = 61500 + 3000 * $i; $them += "{`"op`":`"tron`",`"l`":`"0`",`"c`":[$x,30000],`"r`":100}", "{`"op`":`"tron`",`"l`":`"0`",`"c`":[$x,38000],`"r`":120}", "{`"op`":`"chu`",`"p`":[$($x - 40),37950],`"t`":`"$($i + 1)`",`"cao`":100}" }
# Chu "S" ve tay tren layer BAO CHAY: 8 net x 0,3 m = 2,4 m, trung binh duoi 2 m moi net. Ong chinh 30 m tren layer MAINX, 8 nhanh DN40 dai 2 m dau vao: khong co chu DN.
foreach ($i in 0..7) { $x = 62000 + 3000 * $i; $them += "{`"op`":`"net`",`"l`":`"BAO CHAY`",`"p`":[[$x,66000],[$($x + 300),66000]]}", "{`"op`":`"net`",`"l`":`"`$.2.7DN40`",`"p`":[[$x,50000],[$x,52000]]}" }
$them += '{"op":"net","l":"MAINX","p":[[60000,50000],[90000,50000]]}'
$ve = $ve.TrimEnd() -replace '\]\}$', (",`n" + ($them -join ",`n").Replace('$', '$$') + "`n]}")
$ve | Set-Content -Encoding ascii "$T\ve.json"
$g = "$CAD\15_THU_VIEN_BLOCK\02_ONG_GIO\ONG_GIO.dwg"
$hk = 'sodo=hutkhoi;hkphu=HK-1'
@("$g|HK_ONG|HK_ONG|26000|11000|PCCC_TT_HK_ONG|Rong=400;Dai=5000|$hk;khoi=HK_ONG;nut=1;co=400x200;tim=2.5",
  "||400x200|28000|11600|PCCC_TT_HK_NHAN||$hk;nut=1;co=400x200",
  "$g|HK_CO|HK_CO|33000|11000|PCCC_TT_HK_ONG|Rong=400;Kieu=Cong 90|$hk;khoi=HK_CO;nut=1",
  "$g|HK_VAN|HK_VAN|29000|11000|PCCC_TT_HK_VAN|Rong=400;Loai=MFD|$hk;khoi=HK_VAN;nut=1",
  "$g|HK_MIENG|HK_MIENG|35000|11000|PCCC_TT_HK_MIENG|Rong=500;Cao=500|sodo=hutkhoi;hk=mieng;hkten=HK-1;khoi=HK_MIENG;co=500x500",
  "$g|HK_QUAT|HK_QUAT|38000|11000|PCCC_TT_HK_MIENG|Rong=400;Cao=200|sodo=hutkhoi;hk=quat;hkten=HK-1;khoi=HK_QUAT;co=400x200",
  # khoi dung tu net: louver, te co vat lon (kich thuoc o dau so); khoi quat cua tang_ap la truc dung, khong phai quat
  "$g|HK_ONG|HK_LOUVER_600x300_100|20000|11000|PCCC_TT_HK_MIENG||$hk;khoi=LOUVER;co=600x300;so=Rong=600,Cao=300",
  "$g|HK_ONG|HK_TE_VAT_800x800x600|22000|11000|PCCC_TT_HK_ONG||$hk;khoi=HK_TE;nut=2;so=Rong1=800,Rong2=800,RongN=600,MatBang=1000000,Vach=2000",
  "||800x400|22000|11600|PCCC_TT_HK_NHAN||$hk;nut=2;co=800x400",
  "$g|HK_QUAT|HK_QUAT|24000|11000|PCCC_TT_HK_VAN|Rong=400;Cao=200|tamb=Buong thang;khoi=HK_QUAT",
  "$g|HK_ONG|duct1110|5000|2000|MVAC-EXH DUCT|Rong=600;Dai=2505|",
  "$g|HK_ONG|duct1110|7505|2000|MVAC-EXH DUCT|Rong=600;Dai=1000|",
  "||600x300 EI30|6500|2500|MVAC-TEXT||",
  "NET0|||70000|22000|`$.2.5DN65||") + @(0..4 | ForEach-Object { "x||DAU_LA|$(61500 + 3000 * $_)|22000|0||", "x||DAU_LA|$(61500 + 3000 * $_)|26000|0||" }) +
  @(0..7 | ForEach-Object { "x||SO_TT|$(61500 + 3000 * $_)|34000|0||", "x||MUI_TEN|$(63000 + 3000 * $_)|34000|0||" }) | Set-Content -Encoding ascii "$T\chen.txt"
$env:TKPCCC_THU_CHEN = "$T\chen.txt"

# ---- 4. goi boc ----
$khu = '[{"ten":"TANG 1","hop":[0,0,40000,30000],"cao_san":0,"cao_tuyen":3.2},{"ten":"TANG 2-4","hop":[0,50000,40000,80000],"cao_san":3.6,"cao_tuyen":3.2}]'
'{"ops":[{"op":"boc"}]}' | Set-Content -Encoding ascii "$T\b1.json"
('{"ops":[{"op":"boc","khu":' + $khu + ',"excel":true,"p":[0,-3000],"cao":250}]}') | Set-Content -Encoding ascii "$T\b2.json"
'{"ops":[{"op":"boc","hop":[-100,-100,40100,30100]}]}' | Set-Content -Encoding ascii "$T\b3.json"
'{"ops":[{"op":"boc","khu":[{"ten":"A"}]}]}' | Set-Content -Encoding ascii "$T\b4.json"
Copy-Item "$T\b3.json" "$T\b5.json"
'{"ops":[{"op":"boc","hop":[24000,18000,29000,22000]}]}' | Set-Content -Encoding ascii "$T\b6.json"
'{"ops":[{"op":"dat","ma":"BC_KHOI","p":[[12000,27000]]}]}' | Set-Content -Encoding ascii "$T\them.json"

function Chay($ten, $kb, $them) {
  ($kb -join "`r`n") + "`r`n" | Set-Content -Encoding ascii "$T\$ten.scr"
  $p = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "$them /s `"$T\$ten.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\$ten.out.txt"
  if (-not $p.WaitForExit(150000)) { Stop-Process -Id $p.Id -Force; "LOI   accoreconsole qua 150 giay (kich ban sai dau nhac?): $T\$ten.out.txt" | Out-Host; exit 1 }
  [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\$ten.out.txt")) -replace "`0", ''
}
$nap = @('NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'NETLOAD', "`"$T\ThuKl.dll`"")
$o1 = Chay 'kb1' (@('INSUNITS', '4') + $nap + @('_.SAVEAS', '2018', "`"$T\boc.dwg`"", 'PCCC_SPEC', "$T\ve.json",
  '-LAYER', 'S', '0', '', 'CIRCLE', '12000,3000', '150', '-BLOCK', 'DAU_KHACH', '12000,3000', 'L', '',
  '-INSERT', 'DAU_KHACH', '12000,3000', '1', '', '0', '-INSERT', 'DAU_KHACH', '14000,3000', '1', '', '0',
  '-LAYER', 'S', '$.2.2DN125', '', 'LINE', '50000,0', '56000,0', '', '-BLOCK', 'SO_DO_DAN', '50000,0', 'L', '', '-INSERT', 'SO_DO_DAN', '50000,0', '1', '', '0', '-LAYER', 'S', '0', '',
  'ZOOM', 'W', '49000,4000', '51000,6000', 'CIRCLE', '50000,5000', '150', 'LINE', '49850,5000', '50150,5000', '', '-BLOCK', 'DAU_LA', '50000,5000', 'W', '49700,4700', '50300,5300', '',
  'CIRCLE', '50000,5000', '150', '-TEXT', '49970,4950', '100', '0', '7', '-BLOCK', 'SO_TT', '50000,5000', 'W', '49700,4700', '50300,5300', '',
  'LINE', '49800,4900', '50200,5000', '49800,5100', 'C', '-BLOCK', 'MUI_TEN', '50000,5000', 'W', '49700,4700', '50300,5300', '',
  'THU_KL_CHEN', '-LAYER', 'F', 'PCCC_ONG_DN32', '', 'ZOOM', 'E', 'INSUNITS', '1', '_.QSAVE', '_.QUIT', '_Y')) ''
$o2 = Chay 'kb2' ($nap + @('PCCC_KHOILUONG', '', 'PCCC_SPEC', "$T\b1.json", 'THU_KL_CUASO', 'ZOOM', 'E',
  'PCCC_KHOILUONG', 'Khu', 'C', '-100,-100', '100,100', 'C', '-100,49900', '100,50100', '', '1; 0; 3,2', '3; 3,6; 3,2',
  'PCCC_KL_EXCEL', 'PCCC_KL_BANG', '60000,80000', '', 'PCCC_KL_BANG', '60000,80000', '250',
  'PCCC_SPEC', "$T\b2.json", 'PCCC_SPEC', "$T\b3.json", 'PCCC_SPEC', "$T\b4.json", 'TILEMODE', '0', 'PCCC_SPEC', "$T\b5.json", 'PCCC_KHOILUONG', '', 'TILEMODE', '1', '_.QSAVE', '_.QUIT', '_Y')) "/i `"$T\boc.dwg`""
# Phien 3: boc theo vung, go so, ve them, doi vung. Phien 4: mo lai ban ve da luu, so go con nguyen.
$va = @('PCCC_KHOILUONG', 'Chon', '-100,-100', '40100,30100', ''); $xem = @('THU_KL_XEM')
$o3 = Chay 'kb3' ($nap + @('OSMODE', '0', 'ZOOM', 'E') + $va + $xem + @('THU_KL_GO', 'PCCC_SPEC', "$T\them.json", 'PCCC_KL_EXCEL') + $xem +
  @('PCCC_KHOILUONG', 'Chon', '-150,-120', '40150,30150', '') + $xem + @('PCCC_KHOILUONG', 'Chon', '-100,49900', '40100,80100', '') + $xem + @('PCCC_KHOILUONG', 'Chon', '') + $xem +
  @('PCCC_KHOILUONG', 'Doituong', 'W', '9000,14000', '17000,16000', '') + $xem + $va + $xem + @('THU_KL_GO') + $xem + @('PCCC_SPEC', "$T\b6.json", '_.QSAVE', '_.QUIT', '_Y')) "/i `"$T\boc.dwg`""
$o4 = Chay 'kb4' ($nap + @('PCCC_KL_EXCEL') + $xem + @('THU_KL_CU', 'THU_KL_HONG', '_.QUIT', '_Y')) "/i `"$T\boc.dwg`""

# ---- 5. kiem ----
$napDll = @([regex]::Matches($o1 + $o2 + $o3 + $o4, 'plugin PCCC \(([^)]+)\)') | ForEach-Object { $_.Groups[1].Value })
Kiem ($napDll.Count -ge 2 -and @($napDll | Where-Object { $_ -ine "$T\TKPCCC.Cad.dll" }).Count -eq 0) 'DLL dang chay la ban vua dich'
$sai = @(($o1 + $o2 + $o3 + $o4) -split "`r?`n" | Where-Object { $_ -match '\[TKPCCC\] L|Unknown command|Invalid|Exception' })
Kiem ($sai.Count -eq 0) "khong lenh nao bao loi, kich ban khong lech dau nhac $($sai -join ' | ')"
Kiem ($o1 -notmatch '\n0 found') 'ban ve thu: chon du net de tao block DAU_LA, SO_TT, MUI_TEN'
Kiem ($o1 -match 'THU_KL_CHEN=40\$') 'ban ve thu: chen du 13 doi tuong ong gio, 1 net dai 0, 10 DAU_LA, 8 SO_TT, 8 MUI_TEN'
# phien.dwg: P1 [0,0]-[20000,10000] co 2 BC_KHOI, P2 [0,50000]-[40000,60000] co 5, hai duong bao khong co chu nen cung ten "Khu 1"; 3 nut an tren day 10 m; 1 block DAU_LA
'{"ops":[{"op":"net","l":"0","p":[[0,0],[20000,0],[20000,10000],[0,10000]],"kin":true},{"op":"net","l":"0","p":[[0,50000],[40000,50000],[40000,60000],[0,60000]],"kin":true},
{"op":"dat","ma":"BC_KHOI","p":[[5000,5000],[9000,5000],[5000,55000],[10000,55000],[15000,55000],[20000,55000],[25000,55000]]},{"op":"ong","ma":"DAY_BC_10","p":[[100000,0],[110000,0]]},{"op":"dat","ma":"BC_NUTAN","p":[[100000,0],[105000,0],[110000,0]]}]}' | Set-Content -Encoding ascii "$T\phien.json"
$vung = { param($a, $b) @('PCCC_KHOILUONG', 'Khu', 'C', $a, $b, '', '1; 0; 3,2') }
$o7 = Chay 'kb7' (@('INSUNITS', '4') + $nap + @('OSMODE', '0', '_.SAVEAS', '2018', "`"$T\phien.dwg`"", 'PCCC_SPEC', "$T\phien.json", '_.CIRCLE', '150000,0', '300', '_.-BLOCK', 'DAU_LA', '150000,0', 'L', '', '_.-INSERT', 'DAU_LA', '150000,0', '1', '1', '0', 'ZOOM', 'E') +
  (& $vung '-100,-100' '100,100') + @('THU_KL_PHIEN', 'go', 'THU_KL_PHIEN', 'xem') +
  (& $vung '-100,49900' '100,50100') + @('THU_KL_PHIEN', 'xem', 'PCCC_KL_EXCEL', 'THU_KL_PHIEN', 'xem', 'PCCC_KHOILUONG', '', 'THU_KL_PHIEN', 'cao', 'THU_KL_PHIEN', 'go', '_.QSAVE', '_.LINE', '0,-5000', '100,-5000', '', 'THU_KL_PHIEN', 'gan', '_.U', '_.U', '_.U', '_.U', 'THU_KL_PHIEN', 'xem', '_.QSAVE',
  '_.SAVEAS', '2018', "`"$T\phien_b.dwg`"", 'THU_KL_PHIEN', 'xem', '_.UCS', 'Z', '45', 'PCCC_KHOILUONG', 'Chon', '6000,-6000', '12000,-500', '', 'THU_KL_PHIEN', 'xem', '_.UCS', 'W', 'PCCC_KHOILUONG', '', 'PCCC_GAN', '150300,0', 'BC_NHIET', '', 'PCCC_KL_EXCEL', 'THU_KL_PHIEN', 'xem', '_.QUIT', '_Y'))
$o8 = Chay 'kb8' ($nap + @('PCCC_KL_EXCEL', 'THU_KL_PHIEN', 'xem', '_.QUIT', '_Y')) "/i `"$T\phien.dwg`""
# cot.dwg: ong ve lan tren layer cot mau 1: ba nhanh 10 m (moi nhanh 4 dau phun), ong chinh 6 + 20 m; cung nhom net con cot vuong 0,6 m va tuong 20 m; mau 3 la tuong 30 m
'{"ops":[{"op":"net","l":"TDM COT","p":[[0,0],[10000,0]]},{"op":"net","l":"TDM COT","p":[[0,3000],[10000,3000]]},{"op":"net","l":"TDM COT","p":[[0,6000],[10000,6000]]},{"op":"net","l":"TDM COT","p":[[0,0],[0,6000]]},{"op":"net","l":"TDM COT","p":[[0,6000],[0,26000]]},
{"op":"net","l":"TDM COT","p":[[12000,1000],[12600,1000],[12600,1600],[12000,1600]],"kin":true},{"op":"net","l":"TDM COT","p":[[-5000,-4000],[15000,-4000]]},{"op":"net","l":"TDM COT","p":[[-5000,-5000],[25000,-5000]]},
{"op":"dat","ma":"SPR_DAU_DOWN","p":[[1500,0],[4500,0],[7500,0],[9500,0],[1500,3000],[4500,3000],[7500,3000],[9500,3000],[1500,6000],[4500,6000],[7500,6000],[9500,6000]]},
{"op":"chu","p":[5500,250],"t":"DN25","cao":200},{"op":"chu","p":[5500,3250],"t":"DN25","cao":200},{"op":"chu","p":[5500,6250],"t":"DN25","cao":200},{"op":"chu","p":[-250,2500],"t":"DN65","cao":200,"goc":90},{"op":"chu","p":[-250,16000],"t":"DN65","cao":200,"goc":90}]}' | Set-Content -Encoding ascii "$T\cot.json"
'{"ops":[{"op":"boc"}]}' | Set-Content -Encoding ascii "$T\cot_boc.json"
$o9 = Chay 'kb9' (@('INSUNITS', '4') + $nap + @('_.SAVEAS', '2018', "`"$T\cot.dwg`"", 'PCCC_SPEC', "$T\cot.json", 'ZOOM', 'E', '_.CHPROP', 'C', '-6000,-4500', '16000,27000', '', '_C', '1', '', '_.CHPROP', 'C', '-6000,-5500', '26000,-4800', '', '_C', '3', '', 'PCCC_SPEC', "$T\cot_boc.json", '_.QUIT', '_Y'))
# khoi_lon.dwg: 2 BC_KHOI o [0,0]-[20000,10000], 5 BC_KHOI o [0,50000]-[40000,60000], tat ca nam trong MOT block NEN: doi vung thi so go cua vung cu phai bo
'{"ops":[{"op":"dat","ma":"BC_KHOI","p":[[5000,5000],[9000,5000],[5000,55000],[10000,55000],[15000,55000],[20000,55000],[25000,55000]]}]}' | Set-Content -Encoding ascii "$T\khoi_lon.json"
$p1 = @('PCCC_KHOILUONG', 'Chon', '-100,-100', '20100,10100', '')
$o11 = Chay 'kb11' (@('INSUNITS', '4') + $nap + @('OSMODE', '0', '_.SAVEAS', '2018', "`"$T\khoi_lon.dwg`"", 'PCCC_SPEC', "$T\khoi_lon.json", 'ZOOM', 'E', '_.-BLOCK', 'NEN', '0,0', 'W', '-3000,-3000', '45000,65000', '', '_.-INSERT', 'NEN', '0,0', '1', '1', '0', 'ZOOM', 'E',
  'PCCC_KHOILUONG', '', 'THU_KL_PHIEN', 'go', 'THU_KL_PHIEN', 'xem') + $p1 + @('THU_KL_PHIEN', 'xem', 'THU_KL_PHIEN', 'go') + $p1 + @('THU_KL_PHIEN', 'xem', 'PCCC_KHOILUONG', 'Chon', '-100,49900', '40100,60100', '', 'THU_KL_PHIEN', 'xem', '_.QUIT', '_Y'))
$o10 = Chay 'kb10' (@('INSUNITS', '4') + $nap + @('_.SAVEAS', '2018', "`"$T\doan.dwg`"", 'THU_KL_DOAN', '_.QUIT', '_Y'))
function DocKq($f) { if (Test-Path "$T\$f.kq.json") { Get-Content -Raw -Encoding UTF8 "$T\$f.kq.json" | ConvertFrom-Json } }
$q1 = DocKq 've'; Kiem ($q1.ok) "ban ve thu: goi ve khong loi $($q1.loi | ConvertTo-Json -Compress)"
$k1 = (DocKq 'b1').doc[0]; $k2 = (DocKq 'b2').doc[0]; $k3 = (DocKq 'b3').doc[0]; $k4 = DocKq 'b4'
function Tong($k, $ma, $cot = 'dung', $qc = '') {
  $t = 0.0; foreach ($d in @($k.dong | Where-Object { $_.ma -eq $ma -and "$($_.quy_cach)" -like "$qc*" })) { if ($null -ne $d.$cot) { $t += [double]$d.$cot } elseif ($cot -eq 'may') { $t += [double]$d.dung } }
  [Math]::Round($t, 3) }
function So($k, $ma, $mong, $sai, $phep, $cot = 'dung', $qc = '') { $c = Tong $k $ma $cot $qc; Kiem ([Math]::Abs($c - $mong) -le $sai) "$ma $qc $cot = $mong ($phep), may ra $c" }

'--- ca ban ve, khong chia khu (INSUNITS inch, ve mm) ---'
Kiem ($k1.don_vi -eq 'mm' -and [double]$k1.he_so -eq 0.001) "nhan ra ban ve mm du INSUNITS = 1, may ra $($k1.don_vi) $($k1.he_so)"
So $k1 'BC_KHOI' 6 0 'A 2 + B 4; bo 1 ban copy de, 1 o bang ky hieu'
So $k1 'BC_NHIET' 1 0 'bo 1 o bang ky hieu'
So $k1 'BC_NUTAN' 1 0 'bo 1 o bang ky hieu'
So $k1 'BC_CHUONG' 1 0 'bo 1 o bang ky hieu'
So $k1 'BC_TT' 1 0 'dem'
So $k1 'DAY_BC_10_FR' 49 0.01 '(22-5) + (15-3) = 29, + (25-5) = 20; bo net mau 5 m' 'may'
So $k1 'DAY_BC_10' 10 0.01 '15-5; bo net mau 5 m' 'may'
So $k1 'DAY_NGUON_15_FR' 14 0.01 '(15-9) + (10-2); bo net mau 5 m' 'may'
So $k1 'DAY_NGUON_15' 6 0.01 '18-12; bo net mau 5 m' 'may'
So $k1 'ONG_DN100' 10 0.01 '35-25; bo net mau 5 m'
So $k1 'ONG_DN50' 10 0.01 '(26-20) + (34-30); bo net mau 5 m'
So $k1 'ONG_DN40' 16 0.01 '8 nhanh x 2 m'
So $k1 'ONG_CHUA_RO' 38 0.01 'layer CHUA CHAY 8 + ong chinh MAINX 30'
So $k1 'ONG_CHUA_RO' 38 0.01 'khong nhan hao hut' 'dat'
So $k1 'DAY_CHUA_RO' 5 0.01 'layer F-CABLE'
Kiem (@($k1.dong | Where-Object { $_.ma -like '*_CHUA_RO' -and $_.may_doan -and $_.ten -match 'layer' }).Count -eq 3) 'moi layer chua ro mot dong, co ten layer, may doan'
Kiem (@($k1.canh_bao | Where-Object { $_ -match 'CAP DIEN 4 m' -and $_ -notmatch 'CHUA CHAY|F-CABLE' }).Count -eq 1) 'cap dien khong thanh dong: con cau bao 4 m'
Kiem (@($k1.canh_bao | Where-Object { $_ -match '2,4 m n' -and $_ -match 'BAO CHAY' }).Count -eq 1) 'net ngan layer BAO CHAY 8 x 0,3 khong cong, co cau bao'
Kiem (@($k1.canh_bao | Where-Object { $_ -match 'BC_NUTAN block' -and $_ -match '500.000' }).Count -eq 1) 'nut an nam le cach moi thu 400 m: bo, co cau bao'
So $k1 'ONG_DN125' 14 0.01 'mach vong kin 2 x (4 + 3); 6 m trong block SO_DO_DAN khong cong'
Kiem (@($k1.canh_bao | Where-Object { $_ -match 'SO_DO_DAN 6' }).Count -eq 1) 'co cau bao 6 m ong trong block SO_DO_DAN chua cong'
Kiem (@($k1.dong | Where-Object { $_.ma -eq 'ONG_DN125' -and $_.may_doan }).Count -eq 0) 'layer bo ten $. khong ghi la may doan'
So $k1 'ONG_DN25' 3 0.01 '33-30'
So $k1 'ONG_DN32' 0 0 'layer dong bang: khong dem'
So $k1 'SPR_DAU_UP' 20 0 'dem 2 + 10 block DAU_LA tren ong + 8 vong tron roi; huong len vi ban ve chi ghi HUONG LEN; so thu tu, mui ten khong tinh'
So $k1 'SPR_DAU_DOWN' 0 0 'khong co chu huong xuong'
Kiem (@($k1.dong | Where-Object { $_.ma -eq 'SPR_DAU_UP' -and $_.may_doan }).Count -eq 1) 'dau phun nhan theo vi tri ghi la may doan'
So $k1 'ONG_DN65' 135 0.01 '5 ong x 27 m; ong ve trung khit chi tinh mot lan' 'may'
Kiem (@($k1.canh_bao | Where-Object { $_ -match ' 1 n.t d.i 0 ' }).Count -eq 1) 'net dai 0 chi bo chinh no, co cau bao'
Kiem (@($k1.block_la | Where-Object { $_ -like 'SO_TT*: 8' -or $_ -like 'MUI_TEN*: 8' }).Count -eq 2) 'SO_TT, MUI_TEN van nam trong danh sach block la'
So $k1 'SPR_VAN_OSY_DN100' 1 0 'van tin hieu'
So $k1 'HVT_TU' 1 0 'dem'
So $k1 'HVT_VOI' 1 0 'suy ra 1 tu x 1 hong'
So $k1 'HVT_LANG' 1 0 'suy ra 1 tu x 1 hong'
So $k1 'BINH_BOT' 2 0 'dem'
So $k1 'BINH_KE' 1 0 'suy ra 2 x 0,5'
So $k1 'DEN_EXIT' 2 0 'dem'
So $k1 'DEN_SUCO' 1 0 'dem'
So $k1 'DEN_O_CAM' 3 0 'suy ra 2 + 1'
So $k1 'QUAT_TANG_AP' 1 0 'dem'
So $k1 'QUAT_HUT_KHOI' 1 0 'HK_QUAT'
So $k1 'NOI_MEM_GIO' 4 0 'suy ra 2 quat x 2'
So $k1 'MIENG_HUT' 1 0 'HK_MIENG'
So $k1 'VAN_OBD' 1 0 'suy ra tu mieng co chu OBD'
So $k1 'LOUVER' 1 0 'khoi dung tu net, dau khoi=LOUVER' 'dung' '600x300'
So $k1 'GIO_TE' 1 0 'khoi dung tu net, dau khoi=HK_TE'
So $k1 'GIO_TE' 2.8 0.001 '2 x 1 + 0,4 x 2' 'm2'
So $k1 'VAN_MFD' 1 0 'HK_VAN trang thai MFD'
So $k1 'ONG_GIO_HK' 5 0.01 'HK_ONG Dai 5000' 'dung' '400x200'
So $k1 'ONG_GIO_HK' 6 0.01 '2 x (0,4 + 0,2) x 5' 'm2' '400x200'
So $k1 'GIO_CO' 1 0 'HK_CO'
So $k1 'GIO_CO' 0.754 0.005 'pi x 0,4 x (0,4 + 0,2)' 'm2'
So $k1 'ONG_GIO_HK' 3.505 0.01 'duct1110: 2,505 + 1' 'dung' '600x300'
So $k1 'ONG_GIO_HK' 6.309 0.02 '2 x (0,6 + 0,3) x 3,505' 'm2' '600x300'
Kiem (@($k1.block_la | Where-Object { $_ -like 'DAU_KHACH*: 2' }).Count -eq 1) 'block DAU_KHACH chua gan ma duoc neu ten kem so luong 2'
Kiem ((Tong $k1 'BC_LUA') -eq 0) 'DAU_KHACH chua gan thi khong dem'
Kiem (@($k1.canh_bao).Count -gt 0) 'co cau canh bao (da loai bang ky hieu, net mau, layer dong bang; chua co cao tuyen)'

'--- ham cua so goi ---'
function Co($chu) { Kiem ($o2.Contains("KL_$chu`$")) $args[0] }
Co 'BLOCK_LA=2' 'KL_Phien: DAU_KHACH nam trong danh sach block chua gan, 2 cai'
Co 'GAN_SAI=True' 'KL_GanBlock tu choi ma la, ma ong'
Co 'GAN=True' 'KL_GanBlock ghi duoc bang gan rieng'
Co 'GIU_DOI_TUONG=True' 'KL_DuLieu giu doi tuong khi chinh plugin ghi file'
Co 'BOC_LAI=True' 'KL_BocLai quet lai'
Co 'BC_LUA=2' 'gan tay xong boc lai: DAU_KHACH thanh BC_LUA 2 cai'
Co 'CHOT=12' 'so go de 12 m con nguyen sau boc lai'
Co 'DAT_DN50=11' 'KL_TinhLai doi hao hut ong 10%: 10 x 1,1 = 11 m'
Co 'DUNG_DN100=1.95;3;0;' 'doi cao tuyen roi KL_TinhLai: 1 tu hong x (3,2 - 1,25) = 1,95; (4,25 - 1,25) = 3; bo cao tuyen thi 0'
Co 'GOI_WEB_BO=True' 'goi web bo dong chua ro co, nhac ten dong'
Co 'CANH_BAO_KHONG_LAP=True' 'tinh lai nhieu lan khong nhan doi canh bao'
Co 'CHON=1' 'KL_ChonVaPhong chon 1 ong DN100, bo handle la'
Co 'NHIN=30000,20000' 'khung nhin ve giua ong DN100: ((25+35)/2, 20)'
Co 'ANH=True' 'KL_AnhBlock ve duoc anh DAU_KHACH'
Co 'GUI_WEB=True' 'web tat: KL_GuiWeb bao ro, khong nem loi'
Co 'EXCEL=True' 'KL_XuatExcel ghi file canh ban ve'
Co 'EXCEL_DANG_MO=True' 'file dang mo: bao ro, phien con nguyen'
$gan = Get-Content -Raw -Encoding UTF8 "$T\rieng\mau_cua_toi.json" | ConvertFrom-Json
Kiem (@($gan.gan_block.PSObject.Properties | Where-Object { $_.Name -like 'DAU_KHACH|*' -and $_.Value -eq 'BC_LUA' }).Count -eq 1 -and @($gan.block_gio).Count -eq 1) 'mau_cua_toi.json co dong gan, block_gio khai truoc khong mat'

'--- chia khu, TANG 2-4 = 3 tang giong nhau (doc tu ten khu, goi khong ghi so_tang) ---'
So $k2 'BC_KHOI' 14 0 '2 + 4 x 3'
So $k2 'BC_LUA' 2 0 'gan tay'
$bk = @($k2.dong | Where-Object { $_.ma -eq 'BC_KHOI' })[0].khu
Kiem ($bk.'TANG 1' -eq 2 -and $bk.'TANG 2-4' -eq 12) 'cot khu: TANG 1 = 2, TANG 2-4 = 12'
So $k2 'DAY_BC_10_FR' 89 0.01 '29 + 20 x 3' 'may'
# TANG 1: nut an 2 x (3,2-1,4) = 3,6; chua dau 3 x 0,15 = 0,45; ve tu (5-2) + 0 = 3; xuong tu 3,2-1,5 = 1,7; chua o tu 0,15 => 8,90
# TANG 2-4 mot tang: chua dau 4 x 0,15 = 0,6; chenh san 3,6-0 = 3,6; xuong tu 1,7; chua o tu 0,15 => 6,05; ba tang 18,15. Sai so 0,3: tam khung ky hieu co the lech diem chen
So $k2 'DAY_BC_10_FR' 27.05 0.3 '8,90 + 18,15' 'them'
So $k2 'DAY_BC_10' 15 0.3 've tu 3 + 10 = 13; xuong tu 1,7; chua 0,15 x 2' 'them'
So $k2 'DAY_NGUON_15_FR' 3.4 0.05 'chuong 2 x (3,2-2,5) = 1,4; chua 0,15; day cham tu: xuong 1,7 + chua 0,15' 'them'
So $k2 'DAY_NGUON_15' 0 0 'khong toi tu, khong thiet bi' 'them'
So $k2 'DAY_BC_10_FR' 127.655 0.35 '(89 + 27,05) x 1,1' 'dat'
So $k2 'ONG_LUON' 164.45 1 'suy ra bang tong day: 116,05 + 25 + 17,4 + 6'
So $k2 'ONG_DN100' 1.95 0.01 '1 tu hong o TANG 1: 3,2 - 1,25' 'them'
So $k2 'ONG_DN50' 18 0.01 '6 + 4 x 3'
So $k2 'ONG_DN50' 21.6 0.01 '18 x 1,2' 'dat'
Kiem ($k2.excel -and (Test-Path $k2.excel) -and (Get-Item $k2.excel).Length -gt 1000 -and (Split-Path $k2.excel) -ieq $T) "Excel canh ban ve: $($k2.excel)"
Kiem ($o2.Contains('KL_EXCEL_CAT=0;True;False;False;1don gia 120000;2$')) 'xuat de: ban nguyen cua plugin khong cat; ban sua tay cat mot lan, xuat them hai lan van con; file la cung cat'
Kiem ($o2 -match '\[TKPCCC\] XLSX \S+boc_KHOI_LUONG\.xlsx') 'PCCC_KL_EXCEL in duong dan'
Kiem ($o2 -match 'KL_BANG dong=\d+ xoa=0' -and $o2 -match 'KL_BANG dong=\d+ xoa=1' -and (DocKq 'b2').xoa -eq 1) 've lai bang thi bang cu bi xoa, khong chong hai bang'
Kiem ($o2 -match 'Khu "TANG 2-4": 3 ') 'PCCC_KHOILUONG Khu: nhan 3 tang'

'--- hop, loi ---'
So $k3 'BC_KHOI' 2 0 'chi TANG 1; bang khoi luong da ve khong bi dem'
So $k3 'ONG_DN50' 6 0.01 'chi TANG 1'
$k5 = (DocKq 'b5').doc[0]
Kiem ((Tong $k5 'BC_KHOI') -eq 2 -and (Tong $k5 'ONG_DN50') -eq 6 -and @($k5.canh_bao | Where-Object { $_ -match 'layout' }).Count -eq 1) 'dang o the layout: thao tac boc van doc Model, co mot cau bao'
Kiem (([regex]::Matches($o2, '\[TKPCCC\] B\S+ v\S+ \S+ \S+ th\S+ layout')).Count -eq 1 -and ([regex]::Matches($o2, 'KHOI_LUONG don_vi=mm')).Count -ge 3) 'dang o the layout: PCCC_KHOILUONG van boc, in mot cau'
Kiem (-not $k4.ok -and @($k4.loi).Count -eq 1) 'khu thieu hop thi bao loi, khong boc bua'

So (DocKq 'b6').doc[0] 'ONG_DN100' 0 0 'hop cham ong nhung diem giua (30000, 20000) nam ngoai hop'
So (DocKq 'b6').doc[0] 'SPR_VAN_OSY_DN100' 1 0 'van o (27000, 20000) nam trong hop'

'--- vung boc, so go tay, cat trong ban ve (may dem BC_KHOI; dung; ghi chu; hao hut BC_NHIET; dat hang DN80 = 30 x 1,2; co cat; vung; bao bo so) ---'
function Xem($o, $n, $mong, $ten) { $m = [regex]::Match($o, "KL_XEM$n=([^`$]*)\`$").Groups[1].Value; Kiem ($m -eq $mong) "$ten`: $mong, may ra $m" }
Xem $o3 1 '2;2;False;0;0;False;khung;False' 'boc TANG 1 theo hai goc, chua go gi thi ban ve khong co phan cat'
Xem $o3 2 '3;9;True;5;36;True;khung;False' 've them 1 dau bao trong khung, PCCC_KL_EXCEL tu boc lai: may 2 + 1, so go con nguyen'
Xem $o3 3 '3;9;True;5;36;True;khung;False' 'bam lai hai goc lech 50 mm: van la vung cu, giu so go'
Xem $o3 4 '4;4;True;-1;36;True;khung;True' 'sang TANG 2-4: bo so 9, bao ten hang + so + don vi, giu ghi chu va dong them tay'
Xem $o3 5 '4;4;True;-1;36;True;khung;False' 'Enter ngay: dung vung lan truoc'
Xem $o3 6 '2;2;True;-1;36;True;chon3;False' 'chon tung doi tuong: ghi ro dang boc 3 doi tuong (2 cai chong nhau dem 1)'
Xem $o3 7 '3;3;True;5;36;True;khung;False' 'tro lai TANG 1: hao hut rieng cua BC_NHIET (vang o vung truoc) con nguyen'
Xem $o3 8 '3;9;True;5;36;True;khung;False' 'go lai o TANG 1 roi luu ban ve'
Xem $o4 1 '3;9;True;5;36;True;khung;False' 'mo lai ban ve, boc: dung vung, so go, ghi chu, hao hut, dong them tay con nguyen'
Kiem ($o4.Contains('KL_CU=False;True;False;True;False;33$')) 'dau bang gan: gan layer, bat o quet lai thi phien cu; doi quy uoc chi tinh lai, DN80 = 30 x 1,1 = 33'
Kiem ($o4.Contains('KL_KHOA=True$')) 'mau_cua_toi.json bi khoa luc doc: het khoa thi doc lai duoc'
Kiem ($o4.Contains('KL_HONG=True;7$')) 'phan cat bi hong: bo qua, co cau nhac, boc ca ban ve 6 + 1'

function XemP($o, $n, $mong, $ten) { $m = [regex]::Match($o, "KL_PHIEN$n=([^`$]*)\`$").Groups[1].Value; Kiem ($m -eq $mong) "$ten`: $mong, may ra $m" }
'--- khu trung ten, lenh U, Save As, UCS xoay, cao tuyen, PCCC_GAN (may; dung; cau bo so; cat so 9; du an; day them; BC_LUA; BC_NHIET) ---'
XemP $o7 1 '7;9;False;True;phien;0.45;0;0' 'khu P1: 2 trong khu + 5 ngoai khu, go 9'
XemP $o7 2 '7;7;True;False;phien;0.45;0;0' 'khu P2 cung ten "Khu 1": bo so 9 va noi ro'
XemP $o7 3 '7;7;True;False;phien;0.45;0;0' 'xuat Excel ngay sau do: cau ke so bi bo con nguyen'
XemP $o7 4 '7;9;False;False;phien;11.25;1;0' 'bon lenh U go phan cat; day: 3 nut x (3,2-1,4) x 2 + 0,45; gan DAU_LA = BC_LUA'
XemP $o7 5 '7;9;False;True;phien_b;11.25;1;0' 'QSAVE tu cat lai so 9; Save As thi du an theo ten moi'
XemP $o7 6 '1;1;True;False;phien_b;0;0;0' 'UCS xoay 45 do: (9000,5000) trong o, (5000,5000) chi nam trong hop bao'
XemP $o7 7 '7;7;False;False;phien_b;11.25;0;1' 'PCCC_GAN DAU_LA = BC_NHIET doi luon gan BC_LUA cua cua so'
XemP $o8 1 '7;9;False;True;phien;11.25;0;1' 'mo lai phien.dwg: con so 9 da go, con cao tuyen ca cong trinh 3,2'
XemP $o11 1 '7;9;False;True;khoi_lon;0;0;0' 'mat bang trong mot block lon: boc ca, go 9'
XemP $o11 2 '2;2;True;False;khoi_lon;0;0;0' 'doi sang vung co 2 cai: bo so 9 va noi ro'
XemP $o11 3 '2;9;False;True;khoi_lon;0;0;0' 'go 9 cho vung nay roi chon lai dung vung: con so 9'
XemP $o11 4 '5;5;True;False;khoi_lon;0;0;0' 'doi sang vung co 5 cai: bo so 9 va noi ro'

'--- may doan theo ten block, ten layer; gan layer ong gio; tat may doan ---'
$dt = 'BC_KHOI=2;BC_NHIET=1;BC_NUTAN=1;MIENG_HUT 400x200=1;NUOC_BOM_DIESEL=1;ONG_DN100=20;{0}PK_BIT DN100=2;QUAT_HUT_KHOI=1;SPR_VAN_OSY_DN100=1'
foreach ($d in @(@(1, ($dt -f ''), 'van lay co ong duoi no, bom va quat lay loai o chu ben canh, bang ky hieu dan thanh block khong dem'), @(2, ($dt -f 'ONG_GIO_HK 400x200=10;'), 'gan layer ABC: hai net 10 m la mot ong 400x200'), @(3, 'ONG_GIO_HK 400x200=10', 'tat may doan: chi con cai da gan'))) {
  $m = [regex]::Match($o10, "KL_DOAN$($d[0])=([^`$]*)\`$").Groups[1].Value; Kiem ($m -eq $d[1]) "$($d[2]): $($d[1]), may ra $m"
}

'--- ong ve lan tren layer cot, nhan theo dau phun ---'
$k9 = (DocKq 'cot_boc').doc[0]
So $k9 'SPR_DAU_DOWN' 12 0 '3 x 4'
So $k9 'ONG_DN25' 30 0.01 '3 x 10'
So $k9 'ONG_DN65' 26 0.01 '6 + 20'
Kiem (@($k9.canh_bao | Where-Object { $_ -like 'Layer TDM COT* 1: * 56 m * 12 *22,4 m*' }).Count -eq 1) "noi ro da nhan 56 m theo 12 dau phun, con 0,6 x 4 + 20 = 22,4 m chua dem"

'--- ong lan tren layer kien truc: khong keo theo tuong, truc; mau RGB; duong dan cua chu DN; ong chinh khong cong hai lan; to so do chi co ong; vung phong khong phai khung to ---'
function BocMon($ten, $lop, $ops, $kbThem = @()) {
  ('{"ops":[' + ($ops -join ',') + ']}').Replace('LOP', $lop) | Set-Content -Encoding ascii "$T\$ten.json"
  $o = Chay $ten (@('INSUNITS', '4') + $nap + @('OSMODE', '0', '_.SAVEAS', '2018', "`"$T\$ten.dwg`"", 'PCCC_SPEC', "$T\$ten.json", 'ZOOM', 'E') + $kbThem + @('THU_KL_MON', '_.QUIT', '_Y'))
  $script:mon = [regex]::Match($o, 'KL_MON=([^\r\n]*)\$').Groups[1].Value; $script:cb = @([regex]::Matches($o, 'KL_CB=([^\r\n]*)\$') | ForEach-Object { $_.Groups[1].Value })
  Kiem ($script:mon -and $o -notmatch 'Unknown command|Invalid|Exception|\[TKPCCC\] L') "$ten`: kich ban khong lech dau nhac"
}
function KiemMon($mong, $ten) { Kiem ($script:mon -eq $mong) "$ten`: $mong, may ra $($script:mon)" }
# ba nhanh 10 m (12 dau phun), ong chinh 6 m; noi tiep 20 m
$ong3 = @(0, 3000, 6000 | ForEach-Object { "{`"op`":`"net`",`"l`":`"LOP`",`"p`":[[0,$_],[10000,$_]]}"; "{`"op`":`"chu`",`"p`":[5500,$($_ + 250)],`"t`":`"DN25`",`"cao`":200}"; "{`"op`":`"dat`",`"ma`":`"SPR_DAU_DOWN`",`"p`":[[1500,$_],[4500,$_],[7500,$_],[9500,$_]]}" })
$ong3 += '{"op":"net","l":"LOP","p":[[0,0],[0,6000]]}', '{"op":"chu","p":[-250,1500],"t":"DN65","cao":200,"goc":90}'
$noi = '{"op":"net","l":"LOP","p":[[0,6000],[0,26000]]}', '{"op":"chu","p":[-250,16000],"t":"DN65","cao":200,"goc":90}'
# tuong cung layer: 11 vach 5 m + 2 x 60 m = 175 m, ong cap 5 m dung o mep tuong; 4 truc nha 10 m di qua 12 dau phun (layer TRUC da bi phien 4 gan "-")
$tuong = @(0..10 | ForEach-Object { "{`"op`":`"net`",`"l`":`"LOP`",`"p`":[[-5000,$(6000 * $_)],[-10000,$(6000 * $_)]]}" }) + '{"op":"net","l":"LOP","p":[[-5000,0],[-5000,60000]]}' + '{"op":"net","l":"LOP","p":[[-10000,0],[-10000,60000]]}' + '{"op":"net","l":"LOP","p":[[0,4000],[-5000,4000]]}'
$truc = @(1500, 4500, 7500, 9500 | ForEach-Object { "{`"op`":`"net`",`"l`":`"TRUC NHA`",`"p`":[[$_,-2000],[$_,8000]]}" })
BocMon 'tuong' 'TUONG' ($ong3 + $tuong + $truc)
Kiem ($mon -match '^ONG_DN25=35;ONG_DN65=6;' -and $mon -notmatch 'CHUA_RO') "ong lan voi tuong: DN25 3 x 10 + ong cap 5 m khong ghi co, DN65 6, khong co tuong, truc; may ra $mon"
Kiem (@($cb | Where-Object { $_ -match '^Layer TUONG: \S+ 41 m .* 30 m .* 12 .* 11 m .* 175 m ' }).Count -eq 1) 'bao tach: 41 m = 30 m co dau phun + 6 m ong chinh + 5 m ong cap; 175 m tuong khep o chua dem'
Kiem (@($cb | Where-Object { $_ -match '^Layer TRUC NHA: 40 m .* 12 ' }).Count -eq 1) 'bao 4 truc x 10 m di qua 12 dau phun da nam tren ong: khong dem'
# phu kien tinh tay: 12 te dau phun; 3 dau cut nhanh; goc (0,0) = co DN65 + con thu; te thu o (0,3), (0,6)
$mongCot = 'ONG_DN25=30;ONG_DN65=26;PK_BIT DN25=3;PK_CO90 DN65=1;PK_CON_THU DN65x25=1;PK_TE_THU DN25=12;PK_TE_THU DN65x25=2;SPR_DAU_DOWN=12'
BocMon 'cotrgb' 'TDM COT' ($ong3 + $noi) @('_.CHPROP', 'C', '-6000,-4500', '16000,27000', '', '_C', '_T', '255,0,0', ''); KiemMon $mongCot 'ong mau RGB: du co, phu kien nhu mau ByLayer'
BocMon 'conthu' 'TDM COT' ($ong3 + $noi + '{"op":"dat","ma":"PK_CON_THU","p":[[0,0]]}'); KiemMon $mongCot 'con thu ve bang block o cho doi co ong: van la mot cai, giu co suy tu ong'
BocMon 'conthu2' 'TDM COT' ($ong3 + $noi + '{"op":"dat","ma":"PK_CON_THU","p":[[0,0],[40000,0]]}'); KiemMon $mongCot.Replace('PK_CON_THU ', 'PK_CON_THU=1;PK_CON_THU ') 'con thu ve cho khac thi dem them'
$dan = @(@(3000, 0), @(3000, 3000), @(6000, 3000), @(3000, 6000) | ForEach-Object { "{`"op`":`"net`",`"l`":`"LOP`",`"p`":[[$($_[0]),$($_[1])],[$($_[0] + 800),$($_[1] + 1200)]]}" })
BocMon 'cotdan' 'TDM COT' ($ong3 + $noi + $dan) @('_.CHPROP', 'W', '2900,2900', '3900,4300', '', '_C', '3', ''); KiemMon $mongCot 'bon duong dan xien cua chu DN cham ong (mot cai mau khac): khong thanh te'
# ong chinh 10 m cung layer cot, hai nhanh DN25 dai 2 m o layer khac dau vao; chu DN80 la MTEXT khung rong 15 m (tam khung nam ngoai ong)
# 5 dau cut DN25, mot dau la nguon cap nen con 4 nut bit
$rieng = '{"op":"net","l":"LOP","p":[[0,40000],[10000,40000]]}', '{"op":"net","l":"$.2.9DN25","p":[[3000,40000],[3000,42000]]}', '{"op":"net","l":"$.2.9DN25","p":[[6000,40000],[6000,42000]]}'
BocMon 'cotmtext' 'TDM COT' ($ong3 + $rieng) @('_.-MTEXT', '4500,39800', '_H', '250', '_W', '15000', 'DN80', '')
KiemMon 'ONG_DN25=34;ONG_DN65=6;ONG_DN80=10;PK_BIT DN25=4;PK_BIT DN80=2;PK_CO90 DN65=2;PK_CON_THU DN65x25=2;PK_TE_THU DN25=12;PK_TE_THU DN65x25=1;PK_TE_THU DN80x25=2;SPR_DAU_DOWN=12' 'ong chinh nhan theo chu co dat doc than, chu MTEXT khung rong'
# ong chinh layer la 3 x 30 m, 9 nhanh DN40 dai 2 m; 6 dau phun chi co chu (khung rong) dat lech tim 10 mm
$chinh = @(0, 10000, 20000 | ForEach-Object { $y = $_; "{`"op`":`"net`",`"l`":`"MAINX`",`"p`":[[0,$y],[30000,$y]]}"; 5000, 15000, 25000 | ForEach-Object { "{`"op`":`"net`",`"l`":`"`$.2.7DN40`",`"p`":[[$_,$y],[$_,$($y + 2000)]]}" } })
$chen = @('-LAYER', 'S', '0', '', '-TEXT', '60000,0', '200', '0', 'DP', '-BLOCK', 'DAU_PHUN_HUONG_XUONG', '60000,0', 'L', '') + @(10, 10010, 20010 | ForEach-Object { '-INSERT', 'DAU_PHUN_HUONG_XUONG', "10000,$_", '1', '', '0', '-INSERT', 'DAU_PHUN_HUONG_XUONG', "20000,$_", '1', '', '0' })
BocMon 'chinh' '0' $chinh $chen
Kiem ($mon -match 'ONG_CHUA_RO MAINX=90(;|$)' -and $mon -match 'SPR_DAU_DOWN=6(;|$)' -and @($cb | Where-Object { $_ -match '^Layer MAINX' }).Count -eq 0) "ong chinh 3 x 30 = 90 m, khong nhan lai theo dau phun; may ra $mon"
# mat bang 20 m ong; to so do 30 + 15 + 30 = 75 m ong, khong ky hieu nao
$to = '{"op":"net","l":"KHUNG","p":[[X0,0],[X1,0],[X1,29700],[X0,29700]],"kin":true}'
BocMon 'kgian' '$.2.6DN50' @($to.Replace('X0', '0').Replace('X1', '42000'), $to.Replace('X0', '50000').Replace('X1', '92000'), '{"op":"chu","p":[24000,2500],"t":"MAT BANG CHUA CHAY TANG 1","cao":500}', '{"op":"chu","p":[70000,1500],"t":"SO DO KHONG GIAN","cao":400}', '{"op":"chu","p":[66000,4500],"t":"HE THONG CHUA CHAY","cao":600}',
  '{"op":"net","l":"LOP","p":[[55000,10000],[85000,10000],[85000,25000],[55000,25000]]}', '{"op":"net","l":"LOP","p":[[5000,10000],[25000,10000]]}')
Kiem (@($cb | Where-Object { $_ -match 'SO DO KHONG GIAN' }).Count -eq 1) "to so do chi co ong: dem hay bo deu phai noi ten to; may ra $mon"
# hai phong 6 x 4 m la vung do plugin ve, co cau ghi chu ngay tren mep phong 1
BocMon 'phong' 'PCCC_VUNG' @('{"op":"net","l":"LOP","p":[[0,0],[6000,0],[6000,4000],[0,4000]],"kin":true}', '{"op":"net","l":"LOP","p":[[7000,0],[13000,0],[13000,4000],[7000,4000]],"kin":true}', '{"op":"chu","p":[1500,4200],"t":"GHI CHU: TRAN GIA","cao":200}', '{"op":"chu","p":[2000,2600],"t":"PHONG HOP","cao":250}', '{"op":"chu","p":[2000,600],"t":"S=24M2","cao":250}', '{"op":"dat","ma":"BC_KHOI","p":[[1500,2000],[4500,2000],[8500,2000],[11500,2000]]}')
KiemMon 'BC_KHOI=4' 'vung phong do plugin ve khong phai o ghi chu: 2 + 2 dau bao'
"Thu muc thu: $T"
if ($loi) { "CO $loi LOI"; exit 1 } else { 'TAT CA DAT'; exit 0 }
